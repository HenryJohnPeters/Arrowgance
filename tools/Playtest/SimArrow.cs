using System;
using System.Collections.Generic;
using System.Numerics;
using ArrowDynamics.Core;
using Box2DSharp.Dynamics;

namespace ArrowDynamics.Playtest
{
    public enum ArrowEnd { Flying, Stuck, Dropped, Burned, Lost, Expired, Exploded, Sunk }

    /// <summary>What the arrow touched, for the bot's planning.</summary>
    public struct Touch { public string kind; public object what; public Vector2 at; public float t; public bool burning; }

    /// <summary>Transcribed from Game/Arrow/ArrowController.cs.</summary>
    public sealed class SimArrow
    {
        private float _probePortalUntil = -1f;
        public readonly ArrowFlight flight = new ArrowFlight();
        public ArrowType type;
        public ArrowEnd end = ArrowEnd.Flying;
        public bool onFire, charged;
        public Cause baseCause;
        public readonly List<Touch> touches = new List<Touch>();
        public readonly List<Vector2> path = new List<Vector2>();
        private readonly HashSet<Fixture> _ignored = new HashSet<Fixture>();
        private const float WalkInReach = 0.25f;   // ArrowController.WalkInReach
        private readonly Sim _s; public Sim World => _s;
        public bool Flying => end == ArrowEnd.Flying;
        public Vector2 Position => Sim.V(flight.pos);
        /// <summary>Planning mode: nothing in the world is changed; the arrow stops at its first contact.</summary>
        public bool dryRun;

        public SimArrow(Sim s, ArrowType t, Vector2 origin, Vector2 dir, float speed, ArrowStats stats, Cause cause)
        {
            _s = s; type = t; baseCause = cause;
            flight.Launch(Sim.C(origin), Sim.C(dir), speed, stats, 1f);
            onFire = t == ArrowType.Fire;
            path.Add(origin);
        }

        private Cause Now() { var c = baseCause; c.ricochet = flight.ricochets > 0; c.distance = flight.distance; return c; }

        public void Tick(float dt, float realDt, FlightInput input)
        {
            if (!Flying) return;
            Vector2 before = Position;
            var zs = _s.SampleZones(before);
            flight.gravityScale = zs.gravityScale; flight.dragScale = zs.dragScale; flight.windAccel = Sim.C(zs.wind);
            if (zs.lava) { Finish(ArrowEnd.Burned); return; }
            if (zs.tar) { Finish(ArrowEnd.Sunk); return; }
            if (zs.fire && !onFire && type != ArrowType.Frost) { onFire = true; touches.Add(new Touch { kind = "lit", at = before, t = flight.flightTime }); }
            if (zs.electric) charged = true;
            if (zs.water)
            {
                if (onFire && type != ArrowType.Fire) onFire = false;
                if (flight.Speed < 3.5f) { Finish(ArrowEnd.Sunk); return; }
            }
            flight.Step(dt, realDt, input);
            if (!flight.alive) { Finish(ArrowEnd.Expired); return; }
            Sweep(before);
            if (!Flying) return;
            path.Add(Position);
            var p = Position;
            if (p.Y < -14f || p.X < -40f || p.X > _s.def.size.x + 40f || p.Y > _s.def.size.y + 120f) Finish(ArrowEnd.Lost);
        }

        private void Sweep(Vector2 from)
        {
            for (int iter = 0; iter < 6 && Flying; iter++)
            {
                Vector2 to = Position, seg = to - from;
                float len = seg.Length();
                if (len < 1e-4f) return;
                Vector2 dir = seg / len;

                // Nearest collider (pieces incl. ghosts, terrain, standing actors).
                float bestT = 2f; Fixture bestF = null; Vector2 bestP = default, bestN = default;
                foreach (var h in _s.RayAll(from, to, Cat.World | Cat.Piece | Cat.Actor))
                {
                    if (_ignored.Contains(h.f)) continue;
                    if (h.frac < bestT) { bestT = h.frac; bestF = h.f; bestP = h.point; bestN = h.normal; }
                    break;
                }
                // ArrowController.Sweep: someone who walked over the point this step starts from.
                if (iter == 0)
                    foreach (var h in _s.RayAll(from - dir * WalkInReach, from, Cat.Actor))
                    {
                        if (_ignored.Contains(h.f)) continue;
                        bestT = 0f; bestF = h.f; bestP = h.point; bestN = h.normal;
                        break;
                    }
                // Switches (trigger volumes; Game/World/Contraptions.cs SwitchObj).
                SimSwitch sw = null; float swT = 2f;
                foreach (var s in _s.switches)
                {
                    if (s.def.kind == SwitchKind.PressurePlate) continue;
                    var c = s.Position + new Vector2(0f, s.oy);
                    if (EntryT(c.X - s.hw, c.Y - s.hh, c.X + s.hw, c.Y + s.hh, from, to, out float st) && st < swT && !_ignoredSwitches.Contains(s)) { swT = st; sw = s; }
                }
                // Ropes.
                SimRope rope = null; float ropeT = 2f;
                foreach (var r in _s.ropes)
                    if (!r.cut && Geometry.SegSeg(Sim.C(from), Sim.C(to), Sim.C(r.EndA(_s)), Sim.C(r.EndB(_s)), out float rt) && rt < ropeT) { ropeT = rt; rope = r; }
                // Beams.
                SimZone beam = null; float beamT = 2f;
                foreach (var z in _s.zones)
                {
                    if (!z.active) continue;
                    var k = z.def.kind;
                    if (k != ZoneKind.Laser && k != ZoneKind.Barrier && k != ZoneKind.Portal) continue;
                    if (k == ZoneKind.Portal && (z.partner == null || (dryRun ? flight.flightTime < _probePortalUntil : z.portalCooldown > 0f))) continue;
                    if (EntryT(z.x0, z.y0, z.x1, z.y1, from, to, out float zt) && zt < beamT) { beamT = zt; beam = z; }
                }

                float first = MathF.Min(MathF.Min(bestT, swT), MathF.Min(ropeT, beamT));
                Pickups(from, first <= 1f ? Vector2.Lerp(from, to, first) : to);
                if (first > 1f) return;

                if (ropeT <= first)
                {
                    Vector2 at = Vector2.Lerp(from, to, ropeT);
                    touches.Add(new Touch { kind = "rope", what = rope, at = at, t = flight.flightTime });
                    bool cuts = !rope.def.chain || type == ArrowType.Pierce || type == ArrowType.Explosive || flight.Speed >= 40f;
                    if (dryRun) { Finish(ArrowEnd.Stuck); return; }
                    if (cuts) { _s.CutRope(rope, Now(), at, true); flight.vel = flight.vel * 0.97f; from = at + dir * 0.02f; continue; }
                    Vector2 along = Vector2.Normalize(rope.EndB(_s) - rope.EndA(_s)); Vector2 nrm = new Vector2(-along.Y, along.X);
                    if (Vector2.Dot(nrm, dir) > 0f) nrm = -nrm;
                    Bounce(at, nrm, 0.7f); return;
                }
                if (beamT <= first)
                {
                    Vector2 at = Vector2.Lerp(from, to, beamT);
                    if (beam.def.kind == ZoneKind.Laser) { flight.pos = Sim.C(at); touches.Add(new Touch { kind = "laser", what = beam, at = at, t = flight.flightTime }); Finish(ArrowEnd.Burned); return; }
                    if (beam.def.kind == ZoneKind.Portal)
                    {
                        Vector2 offset = at - beam.Centre;
                        // A planning probe must not leave the real portal cooling down for the next probe.
                        if (dryRun) _probePortalUntil = flight.flightTime + 0.4f;
                        else { beam.portalCooldown = 0.4f; beam.partner.portalCooldown = 0.4f; }
                        flight.pos = Sim.C(beam.partner.Centre + new Vector2(0f, Math.Clamp(offset.Y, -1.2f, 1.2f)) + dir * 1.1f);
                        touches.Add(new Touch { kind = "portal", what = beam, at = at, t = flight.flightTime });
                        return;
                    }
                    Bounce(at, FaceNormal(beam, at, dir), 0.9f); return;
                }
                if (swT <= first)
                {
                    Vector2 at = Vector2.Lerp(from, to, swT);
                    touches.Add(new Touch { kind = "switch", what = sw, at = at, t = flight.flightTime });
                    if (dryRun) { Finish(ArrowEnd.Stuck); return; }
                    _ignoredSwitches.Add(sw);
                    _s.TriggerSwitch(sw, Now());
                    if (!sw.StopsArrow) { from = at; continue; }
                    Stick(at, dir); return;
                }
                if (!Resolve(bestF, bestP, bestN, dir, ref from)) return;
            }
        }

        private readonly HashSet<SimSwitch> _ignoredSwitches = new HashSet<SimSwitch>();

        private static bool EntryT(float x0, float y0, float x1, float y1, Vector2 a, Vector2 b, out float t)
        {
            t = 0f;
            if (a.X >= x0 && a.X <= x1 && a.Y >= y0 && a.Y <= y1) return true;
            Vector2 d = b - a; float t0 = 0f, t1 = 1f;
            for (int axis = 0; axis < 2; axis++)
            {
                float o = axis == 0 ? a.X : a.Y, dd = axis == 0 ? d.X : d.Y, lo = axis == 0 ? x0 : y0, hi = axis == 0 ? x1 : y1;
                if (MathF.Abs(dd) < 1e-6f) { if (o < lo || o > hi) return false; continue; }
                float ta = (lo - o) / dd, tb = (hi - o) / dd;
                if (ta > tb) (ta, tb) = (tb, ta);
                t0 = MathF.Max(t0, ta); t1 = MathF.Min(t1, tb);
                if (t0 > t1) return false;
            }
            t = t0; return true;
        }

        private static Vector2 FaceNormal(SimZone z, Vector2 at, Vector2 dir)
        {
            float dl = MathF.Abs(at.X - z.x0), dr = MathF.Abs(at.X - z.x1), db = MathF.Abs(at.Y - z.y0), dt = MathF.Abs(at.Y - z.y1);
            float m = MathF.Min(MathF.Min(dl, dr), MathF.Min(db, dt));
            Vector2 n = m == dl ? -Vector2.UnitX : m == dr ? Vector2.UnitX : m == db ? -Vector2.UnitY : Vector2.UnitY;
            return Vector2.Dot(n, dir) > 0f ? -n : n;
        }

        private void Pickups(Vector2 a, Vector2 b)
        {
            foreach (var p in _s.pickups)
            {
                if (p.taken || Geometry.DistToSegment(p.def.pos, Sim.C(a), Sim.C(b)) > p.Radius) continue;
                if (dryRun) { touches.Add(new Touch { kind = "pickup", what = p, at = Sim.V(p.def.pos), t = flight.flightTime }); continue; }
                p.taken = true;
                _s.score.OnPickup(p.def.kind, p.def.pos);
                if (p.def.kind == PickupKind.Focus) flight.AddFocus(0.5f);
                else if (p.def.kind == PickupKind.Boost) flight.Boost(12f);
            }
        }

        private void Bounce(Vector2 at, Vector2 normal, float keep)
        {
            flight.vel = V2.Reflect(flight.vel, Sim.C(normal)) * keep;
            flight.pos = Sim.C(at + normal * 0.04f);
            flight.ricochets++;
            _ignored.Clear(); _ignoredSwitches.Clear();
        }

        private bool Resolve(Fixture f, Vector2 point, Vector2 normal, Vector2 dir, ref Vector2 from)
        {
            if (normal.LengthSquared() < 0.01f) normal = -dir;
            float speed = flight.Speed;
            float graze = MathF.Asin(Math.Clamp(MathF.Abs(Vector2.Dot(dir, normal)), 0f, 1f)) * 180f / MathF.PI;
            Cause cause = Now();

            if (f.UserData is ActorPart part)
            {
                var actor = part.actor;
                touches.Add(new Touch { kind = part.shield ? "shield" : "actor", what = actor, at = point, t = flight.flightTime });
                if (dryRun) { Finish(ArrowEnd.Stuck); return false; }
                if (part.shield)
                {
                    var so = Impact.OnSurface(Mat.Metal, speed, graze, 0.2f, type, flight.stats.penetration, false, false);
                    if (type == ArrowType.Explosive) { Detonate(point); return false; }
                    if (so.kind != ImpactKind.Pierce)
                    {
                        actor.Alert(point - dir);
                        if (so.kind == ImpactKind.Ricochet) { Bounce(point, normal, so.speedFactor); return false; }
                        Finish(ArrowEnd.Dropped); return false;
                    }
                    flight.vel = flight.vel * so.speedFactor; _ignored.Add(f); from = point; return true;
                }
                bool armoured = actor.IsArmoured(part.part);
                var o = Impact.OnActor(part.part, armoured, actor.info.machine, speed, graze, type, flight.stats.penetration);
                actor.Damage(new Hit { amount = o.damage, kind = DamageKind.Arrow, cause = cause, point = point, dir = dir, impulse = Math.Clamp(speed * 0.3f, 3f, 14f), arrow = type, part = part.part });
                Elemental(actor, null, point, cause);
                if (type == ArrowType.Explosive) { Detonate(point); return false; }
                switch (o.kind)
                {
                    case ImpactKind.Pierce:
                        flight.vel = flight.vel * o.speedFactor;
                        foreach (var fx in actor.body.FixtureList) _ignored.Add(fx);
                        from = point; return true;
                    case ImpactKind.Ricochet: Bounce(point, normal, o.speedFactor); return false;
                    case ImpactKind.Deflect: Finish(ArrowEnd.Dropped); return false;
                    default: Stick(point, dir); return false;
                }
            }

            if (f.UserData is SimPiece piece)
            {
                if (piece.Has(PieceFlags.Ghost))
                {
                    _ignored.Add(f);
                    if (piece.Has(PieceFlags.Igniter) && !onFire && type != ArrowType.Frost) { onFire = true; touches.Add(new Touch { kind = "lit", what = piece, at = point, t = flight.flightTime }); }
                    from = point; return true;
                }
                touches.Add(new Touch { kind = "piece", what = piece, at = point, t = flight.flightTime, burning = onFire });
                if (dryRun) { Finish(ArrowEnd.Stuck); return false; }
                if (piece.Has(PieceFlags.Igniter) && !onFire && type != ArrowType.Frost) onFire = true;
                if (piece.Has(PieceFlags.Electrified)) charged = true;
                float thick = Thickness(f, point, dir, piece);
                bool immovable = piece.maxHp <= 0f && !piece.Dynamic && piece.def.mat != Mat.Cloth;
                var o = Impact.OnSurface(piece.def.mat, speed, graze, thick, type, flight.stats.penetration, piece.Has(PieceFlags.Fragile), immovable && piece.def.mat != Mat.Wood);
                _s.DamagePiece(piece, new Hit { amount = o.damage, kind = DamageKind.Arrow, cause = cause, point = point, dir = dir, impulse = speed * 0.06f * MathF.Min(piece.Mass, 6f), arrow = onFire ? ArrowType.Fire : type });
                Elemental(null, piece, point, cause);
                if (type == ArrowType.Explosive) { Detonate(point); return false; }
                switch (o.kind)
                {
                    case ImpactKind.Shatter: case ImpactKind.Pierce: flight.vel = flight.vel * o.speedFactor; _ignored.Add(f); from = point; return true;
                    case ImpactKind.Ricochet: Bounce(point, normal, o.speedFactor); return false;
                    case ImpactKind.Deflect: Finish(ArrowEnd.Dropped); return false;
                    default:
                        if (piece.destroyed) { flight.vel = flight.vel * 0.6f; _ignored.Add(f); from = point; return true; }
                        Stick(point, dir); return false;
                }
            }

            // Terrain.
            var td = f.UserData as TerrainDef;
            Mat mat = td != null ? td.mat : Mat.Stone;
            touches.Add(new Touch { kind = "terrain", what = td, at = point, t = flight.flightTime });
            if (dryRun) { Finish(ArrowEnd.Stuck); return false; }
            var outcome = Impact.OnSurface(mat, speed, graze, 10f, type, flight.stats.penetration, false, true);
            if (type == ArrowType.Explosive) { Detonate(point); return false; }
            Elemental(null, null, point, cause);
            _s.NoteNoise(point, 5f);
            if (outcome.kind == ImpactKind.Ricochet) { Bounce(point, normal, outcome.speedFactor); return false; }
            if (outcome.kind == ImpactKind.Deflect) { Finish(ArrowEnd.Dropped); return false; }
            Stick(point, dir); return false;
        }

        private float Thickness(Fixture f, Vector2 point, Vector2 dir, SimPiece piece)
        {
            const float probe = 8f;
            foreach (var h in _s.RayAll(point + dir * probe, point, Cat.Piece))
                if (h.f == f) return MathF.Max(0.05f, probe * (1f - h.frac));
            return MathF.Min(piece.def.size.x, piece.def.size.y);
        }

        private void Elemental(SimActor actor, SimPiece piece, Vector2 point, Cause cause)
        {
            Cause next = cause.IsPlayer ? cause.Next() : cause;
            if (onFire)
            {
                if (actor != null && actor.Alive) actor.Damage(new Hit { amount = 1f, kind = DamageKind.Fire, cause = cause, point = point, dir = Vector2.UnitY });
                if (piece != null && !piece.destroyed) _s.Ignite(piece, cause);
            }
            if (type == ArrowType.Frost)
            {
                if (actor != null && actor.Alive) actor.Damage(new Hit { amount = 40f, kind = DamageKind.Frost, cause = cause, point = point, dir = Vector2.UnitY, arrow = ArrowType.Frost });
                if (piece != null && !piece.destroyed) _s.Freeze(piece, 6f);
                _s.QuenchFires(point, 2.5f);
            }
            if (type == ArrowType.Shock || charged) { charged = false; _s.Shock(point, type == ArrowType.Shock ? 4.5f : 3f, next); }
        }

        private void Detonate(Vector2 point) { flight.pos = Sim.C(point); _s.Explode(point, 3.6f, Now()); Finish(ArrowEnd.Exploded); }
        private void Stick(Vector2 point, Vector2 dir) { flight.pos = Sim.C(point); Finish(ArrowEnd.Stuck); }

        private void Finish(ArrowEnd how)
        {
            if (!Flying) return;
            end = how; flight.alive = false;
            path.Add(Position);
        }
    }
}
