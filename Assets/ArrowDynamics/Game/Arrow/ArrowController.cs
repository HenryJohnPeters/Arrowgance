using System;
using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    /// <summary>Tags a terrain collider with its material so impacts know what they hit.</summary>
    public sealed class TerrainTag : MonoBehaviour
    {
        public Mat mat;
    }

    public enum ArrowEnd { Flying, Stuck, Dropped, Burned, Lost, Expired, Exploded, Sunk }

    /// <summary>
    /// One arrow in the world. The flight itself is the engine-independent ArrowFlight model; this
    /// class sweeps the path between steps against ropes, zones, pickups and colliders (so nothing
    /// can be tunnelled through at any speed), resolves each impact through Core.Impact, and
    /// applies the special behaviour of each arrow type.
    /// </summary>
    public sealed class ArrowController : MonoBehaviour
    {
        public readonly ArrowFlight flight = new ArrowFlight();
        public ArrowType type;
        public Level level;
        public bool steerable = true;
        public ArrowEnd end = ArrowEnd.Flying;
        public bool onFire, charged;
        public Action<ArrowController> Ended;
        public Action<ArrowController, Actor> HitActor;

        private Cause _baseCause;
        private SpriteRenderer _sr;
        private TrailRenderer _trail;
        private SpriteRenderer _aura;
        private GameObject _flame;
        private float _wobble, _wobbleT, _stuckAngle;
        private float _endTime;
        private bool _split;
        private float _emberTimer;
        private readonly HashSet<Collider2D> _ignored = new HashSet<Collider2D>();
        private static readonly RaycastHit2D[] Hits = new RaycastHit2D[16];
        /// <summary>How far back along its path the arrow looks for someone who walked into it.</summary>
        private const float WalkInReach = 0.25f;
        private static Material _trailMat;

        public bool Flying => end == ArrowEnd.Flying;
        public Vector2 Position => flight.pos.V();
        public Vector2 Velocity => flight.vel.V();
        public float TimeSinceEnd => Flying ? 0f : Time.time - _endTime;

        public static ArrowController Spawn(Level level, ArrowType type, Vector2 origin, Vector2 dir, float speed, ArrowStats stats, Cause cause, TrailInfo trail, float focus01 = 1f)
        {
            var go = new GameObject("arrow:" + type);
            go.transform.SetParent(level.transform.Find("Dynamic"), false);
            var a = go.AddComponent<ArrowController>();
            a.level = level;
            a.type = type;
            a._baseCause = cause;
            a.flight.Launch(origin.C(), dir.C(), speed, stats, focus01);
            a.flight.regenScale = level.rules.regenScale;
            a.BuildVisual(trail);
            a.onFire = type == ArrowType.Fire;
            if (a.onFire) a.SetAlight();
            a.Place();
            return a;
        }

        private void BuildVisual(TrailInfo trail)
        {
            _sr = gameObject.AddComponent<SpriteRenderer>();
            _sr.sprite = SpriteBank.Get("Gear/arrow_" + Balance.Arrow(type).id, 124f / 128f, 0.5f, SpriteBank.PPU, 128, 32);
            _sr.sortingOrder = Sort.Arrow;

            _trail = transform.Child("trail").AddComponent<TrailRenderer>();
            _trail.transform.localPosition = new Vector3(-1.1f, 0f, 0f);
            if (_trailMat == null) _trailMat = new Material(SpriteBank.AdditiveMaterial) { mainTexture = SpriteBank.Tex("Fx/trail", 128, 16), name = "trail" };
            _trail.sharedMaterial = _trailMat;
            _trail.time = 0.32f;
            _trail.minVertexDistance = 0.15f;
            _trail.startWidth = 0.22f;
            _trail.endWidth = 0f;
            _trail.sortingOrder = Sort.Arrow - 1;
            Color c1 = U.Hex(trail != null ? trail.colour : "FFFFFF"), c2 = U.Hex(trail != null ? trail.colour2 : "C8D8E8");
            if (type != ArrowType.Standard) { c1 = U.Hex(Balance.Arrow(type).colour); c2 = Color.Lerp(c1, c2, 0.5f); }
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(c1, 0f), new GradientColorKey(c2, 1f) }, new[] { new GradientAlphaKey(0.85f, 0f), new GradientAlphaKey(0f, 1f) });
            _trail.colorGradient = g;

            _aura = transform.Child("aura").AddComponent<SpriteRenderer>();
            _aura.sprite = SpriteBank.Get("Fx/glow", 0.5f, 0.5f, SpriteBank.PPU, 256, 256);
            _aura.sharedMaterial = SpriteBank.AdditiveMaterial;
            _aura.sortingOrder = Sort.Overlay + 6;
            _aura.color = new Color(0.5f, 0.8f, 1f, 0f);
            _aura.transform.localPosition = new Vector3(-0.3f, 0f, 0f);
        }

        private void SetAlight()
        {
            onFire = true;
            if (_flame == null) _flame = Flame.Attach(transform, new Vector2(-0.1f, 0f), 0.45f, level);
        }

        private Cause CauseNow()
        {
            var c = _baseCause;
            c.ricochet = flight.ricochets > 0;
            c.distance = flight.distance;
            return c;
        }

        private void Place()
        {
            transform.position = flight.pos.V3();
            if (flight.vel.SqrLength > 0.01f) transform.rotation = U.Rot(flight.HeadingDeg);
        }

        // ------------------------------------------------------------------ per-frame step
        public void Tick(float dt, float realDt, FlightInput input)
        {
            if (!Flying) return;
            if (dt <= 0f) return;

            Vector2 before = Position;
            var zone = level.SampleZones(before);
            flight.gravityScale = zone.gravityScale;
            flight.dragScale = zone.dragScale;
            flight.windAccel = zone.wind.C();
            if (zone.lava) { Game.Fx.Play(FxType.FireBurst, before, 1f); Game.Audio.PlayAt(Sfx.LaserBurn, before, 0.8f); Finish(ArrowEnd.Burned); return; }
            if (zone.tar) { Game.Fx.Play(FxType.Dust, before, 0.8f, default, Color.black); Game.Audio.PlayAt(Sfx.ImpactDirt, before, 0.8f, 0.6f); Finish(ArrowEnd.Sunk); return; }
            if (zone.fire && !onFire && type != ArrowType.Frost) { SetAlight(); Game.Audio.PlayAt(Sfx.Ignite, before, 0.6f); }
            if (zone.electric && !charged) { charged = true; Game.Fx.Play(FxType.Sparks, before, 1f, Vector2.up, new Color(0.7f, 0.95f, 1f)); Game.Audio.PlayAt(Sfx.Zap, before, 0.4f, 1.5f); }
            if (zone.water)
            {
                if (onFire && type != ArrowType.Fire) { onFire = false; if (_flame != null) { Destroy(_flame); _flame = null; } }
                if (type == ArrowType.Frost) { Explosion.Frost(level, before, 3f, CauseNow()); Finish(ArrowEnd.Exploded); return; }
                if (flight.Speed < 3.5f) { Finish(ArrowEnd.Sunk); return; }
            }

            if (!steerable) input = default;
            flight.Step(dt, realDt, input);
            if (!flight.alive) { Finish(ArrowEnd.Expired); return; }

            Sweep(before);
            if (!Flying) return;

            Place();
            UpdateDressing(realDt);

            var b = level.Bounds;
            Vector2 p = Position;
            if (p.y < -14f || p.x < b.xMin - 40f || p.x > b.xMax + 40f || p.y > b.yMax + 120f) Finish(ArrowEnd.Lost);
        }

        private void UpdateDressing(float realDt)
        {
            float focus = flight.focusing ? 1f : 0f;
            Color c = _aura.color;
            c.a = Mathf.MoveTowards(c.a, focus * 0.55f, realDt * 4f);
            _aura.color = c;
            _aura.transform.localScale = Vector3.one * (1.2f + Mathf.Sin(Time.unscaledTime * 9f) * 0.08f);
            _trail.time = Mathf.Lerp(0.32f, 0.7f, focus);

            if (charged || type == ArrowType.Shock || type == ArrowType.Frost)
            {
                _emberTimer -= Time.deltaTime;
                if (_emberTimer <= 0f)
                {
                    _emberTimer = 0.08f;
                    if (type == ArrowType.Frost) Game.Fx.Play(FxType.Embers, Position, 0.4f, default, new Color(0.7f, 0.92f, 1f));
                    else Game.Fx.Play(FxType.Sparks, Position, 0.2f, -Velocity.normalized, new Color(1f, 0.95f, 0.5f));
                }
            }
        }

        // ------------------------------------------------------------------ swept collision
        private void Sweep(Vector2 from)
        {
            // Several things can happen along one step (through a window, off a wall, into a keg).
            for (int iter = 0; iter < 6 && Flying; iter++)
            {
                Vector2 to = Position;
                Vector2 seg = to - from;
                float len = seg.magnitude;
                if (len < 1e-4f) return;
                Vector2 dir = seg / len;

                // Nearest solid hit.
                float bestT = 2f;
                RaycastHit2D bestHit = default;
                int n = Physics2D.Raycast(from, dir, new ContactFilter2D { useLayerMask = true, layerMask = Layers.ArrowMask, useTriggers = true }, Hits, len);
                for (int i = 0; i < n; i++)
                {
                    var h = Hits[i];
                    if (h.collider == null || _ignored.Contains(h.collider)) continue;
                    float t = h.distance / len;
                    if (t < bestT) { bestT = t; bestHit = h; }
                }
                // Someone walking into the arrow can step over the point this step starts from, and a
                // ray that starts inside a collider does not see it (queriesStartInColliders is off).
                // The last stretch behind the arrow was clear a frame ago: whoever is in it now walked in.
                if (iter == 0)
                {
                    int walkIn = Physics2D.Raycast(from - dir * WalkInReach, dir, new ContactFilter2D { useLayerMask = true, layerMask = Layers.ActorMask }, Hits, WalkInReach);
                    for (int i = 0; i < walkIn; i++)
                    {
                        var h = Hits[i];
                        if (h.collider == null || _ignored.Contains(h.collider)) continue;
                        bestT = 0f; bestHit = h; break;
                    }
                }

                // Nearest rope.
                Rope rope = null; float ropeT = 2f;
                for (int i = 0; i < level.ropes.Count; i++)
                    if (level.ropes[i].Intersects(from, to, out float rt) && rt < ropeT) { ropeT = rt; rope = level.ropes[i]; }

                // Nearest beam (laser, barrier, portal).
                Zone beam = null; float beamT = 2f;
                for (int i = 0; i < level.zones.Count; i++)
                {
                    var z = level.zones[i];
                    if (z == null || !z.active) continue;
                    var k = z.def.kind;
                    if (k != ZoneKind.Laser && k != ZoneKind.Barrier && k != ZoneKind.Portal) continue;
                    if (k == ZoneKind.Portal && (z.partner == null || !z.Crosses(from, to))) continue;
                    if (EntryT(z.Rect, from, to, out float zt) && zt < beamT) { beamT = zt; beam = z; }
                }

                float first = Mathf.Min(bestT, Mathf.Min(ropeT, beamT));
                CollectPickups(from, first <= 1f ? Vector2.Lerp(from, to, first) : to);
                if (first > 1f) return;

                if (ropeT <= first)
                {
                    Vector2 at = Vector2.Lerp(from, to, ropeT);
                    bool cuts = !rope.def.chain || type == ArrowType.Pierce || type == ArrowType.Explosive || flight.Speed >= 40f;
                    if (cuts)
                    {
                        rope.Cut(CauseNow(), at);
                        Haptics.Play(Haptic.Light);
                        flight.vel = flight.vel * 0.97f;
                        from = at + dir * 0.02f;
                        continue;
                    }
                    // A chain it cannot cut turns the arrow aside.
                    Vector2 along = (rope.EndB - rope.EndA).normalized;
                    Vector2 normal = new Vector2(-along.y, along.x);
                    if (Vector2.Dot(normal, dir) > 0f) normal = -normal;
                    Game.Audio.PlayAt(Sfx.Clang, at, 0.7f, 1.3f);
                    Game.Fx.Play(FxType.Sparks, at, 1f, normal);
                    Bounce(at, normal, 0.7f);
                    return;
                }

                if (beamT <= first)
                {
                    Vector2 at = Vector2.Lerp(from, to, beamT);
                    if (beam.def.kind == ZoneKind.Laser)
                    {
                        flight.pos = at.C();
                        Game.Fx.Play(FxType.Sparks, at, 1.5f, -dir, new Color(1f, 0.4f, 0.4f));
                        Game.Audio.PlayAt(Sfx.LaserBurn, at, 0.9f);
                        Haptics.Play(Haptic.Medium);
                        Finish(ArrowEnd.Burned);
                        return;
                    }
                    if (beam.def.kind == ZoneKind.Portal)
                    {
                        // Step through: same offset from the centre, same velocity, on the far side.
                        Vector2 offset = at - beam.Centre;
                        beam.UsePortal();
                        Vector2 exit = beam.partner.Centre + new Vector2(0f, Mathf.Clamp(offset.y, -1.2f, 1.2f)) + dir * 1.1f;
                        flight.pos = exit.C();
                        _trail.Clear();
                        level.RefreshStreaming();
                        Place();
                        return;
                    }
                    // Barrier: a clean elastic deflection off its face.
                    Vector2 bn = FaceNormal(beam.Rect, at, dir);
                    Game.Audio.PlayAt(Sfx.Zap, at, 0.6f, 1.4f);
                    Game.Fx.Play(FxType.Ring, at, 0.8f, default, new Color(0.4f, 0.95f, 1f, 0.9f));
                    Bounce(at, bn, 0.9f);
                    return;
                }

                if (!ResolveHit(bestHit, dir, ref from)) return;
            }
        }

        private static bool EntryT(Rect r, Vector2 a, Vector2 b, out float t)
        {
            t = 0f;
            if (r.Contains(a)) return true;
            Vector2 d = b - a;
            float t0 = 0f, t1 = 1f;
            for (int axis = 0; axis < 2; axis++)
            {
                float o = axis == 0 ? a.x : a.y, dd = axis == 0 ? d.x : d.y;
                float lo = axis == 0 ? r.xMin : r.yMin, hi = axis == 0 ? r.xMax : r.yMax;
                if (Mathf.Abs(dd) < 1e-6f) { if (o < lo || o > hi) return false; continue; }
                float ta = (lo - o) / dd, tb = (hi - o) / dd;
                if (ta > tb) { float tmp = ta; ta = tb; tb = tmp; }
                t0 = Mathf.Max(t0, ta); t1 = Mathf.Min(t1, tb);
                if (t0 > t1) return false;
            }
            t = t0;
            return true;
        }

        private static Vector2 FaceNormal(Rect r, Vector2 at, Vector2 dir)
        {
            float dl = Mathf.Abs(at.x - r.xMin), dr = Mathf.Abs(at.x - r.xMax), db = Mathf.Abs(at.y - r.yMin), dt = Mathf.Abs(at.y - r.yMax);
            float m = Mathf.Min(Mathf.Min(dl, dr), Mathf.Min(db, dt));
            Vector2 n = m == dl ? Vector2.left : m == dr ? Vector2.right : m == db ? Vector2.down : Vector2.up;
            return Vector2.Dot(n, dir) > 0f ? -n : n;
        }

        private void CollectPickups(Vector2 a, Vector2 b)
        {
            for (int i = 0; i < level.pickups.Count; i++)
            {
                var p = level.pickups[i];
                if (p.taken) continue;
                if (Geometry.DistToSegment(((Vector2)p.transform.position).C(), a.C(), b.C()) > p.Radius) continue;
                p.Take();
                Haptics.Play(Haptic.Light);
                if (p.def.kind == PickupKind.Focus) flight.AddFocus(0.5f);
                else if (p.def.kind == PickupKind.Boost) { flight.Boost(12f); Game.Fx.Play(FxType.Ring, p.transform.position, 1.5f, default, new Color(0.5f, 1f, 0.6f, 0.9f)); }
            }
        }

        private void Bounce(Vector2 at, Vector2 normal, float keep)
        {
            flight.vel = V2.Reflect(flight.vel, normal.C()) * keep;
            flight.pos = (at + normal * 0.04f).C();
            flight.ricochets++;
            _ignored.Clear();
            Haptics.Play(Haptic.Light);
            Place();
        }

        /// <summary>Handles one collider hit. Returns true if the arrow carries on along this step.</summary>
        private bool ResolveHit(RaycastHit2D hit, Vector2 dir, ref Vector2 from)
        {
            Vector2 point = hit.point;
            Vector2 normal = hit.normal.sqrMagnitude > 0.01f ? hit.normal : -dir;
            float speed = flight.Speed;
            float graze = Mathf.Asin(Mathf.Clamp01(Mathf.Abs(Vector2.Dot(dir, normal)))) * Mathf.Rad2Deg;
            Cause cause = CauseNow();

            // Switches.
            var sw = hit.collider.GetComponent<SwitchObj>();
            if (sw != null)
            {
                _ignored.Add(hit.collider);
                if (!sw.ArrowTriggers) { from = point; return true; }
                sw.Trigger(cause);
                Haptics.Play(Haptic.Medium);
                if (!sw.StopsArrow) { from = point; return true; }
                StickInto(sw.transform, point, dir, Mat.Wood);
                return false;
            }

            // Characters.
            var part = hit.collider.GetComponent<ActorPart>();
            if (part != null && part.actor != null)
            {
                var actor = part.actor;
                if (part.shield)
                {
                    var so = Impact.OnSurface(Mat.Metal, speed, graze, 0.2f, type, flight.stats.penetration, false, false);
                    if (type == ArrowType.Explosive) { Detonate(point); return false; }
                    if (so.kind != ImpactKind.Pierce)
                    {
                        Game.Audio.PlayAt(Sfx.Clang, point, 0.9f);
                        Game.Fx.Play(FxType.Impact, point, 1f, normal, null, Mat.Metal);
                        actor.Alert(point - dir);
                        if (so.kind == ImpactKind.Ricochet) { Bounce(point, normal, so.speedFactor); return false; }
                        DropDead(point, normal);
                        return false;
                    }
                    flight.vel = flight.vel * so.speedFactor;
                    _ignored.Add(hit.collider);
                    from = point;
                    return true;
                }

                bool armoured = actor.IsArmoured(part.part);
                var o = Impact.OnActor(part.part, armoured, actor.Info.machine, speed, graze, type, flight.stats.penetration);
                var h = new Hit { amount = o.damage, kind = DamageKind.Arrow, cause = cause, point = point, dir = dir, impulse = Mathf.Clamp(speed * 0.3f, 3f, 14f), arrow = type, part = part.part };
                bool wasAlive = actor.Alive;
                Transform limb = actor.PartNear(point);
                actor.Damage(h);
                HitActor?.Invoke(this, actor);
                ApplyElemental(actor, null, point, cause);
                if (type == ArrowType.Explosive) { Detonate(point); return false; }

                Game.Fx.Play(FxType.Impact, point, 1f, -dir, null, armoured && o.kind != ImpactKind.Pierce && o.kind != ImpactKind.Stick ? Mat.Metal : Mat.Flesh);
                if (wasAlive && !actor.Alive) { Game.Clock.HitStop(0.045f); Game.Cam.Punch(actor.def.role == ActorRole.Boss ? 1f : 0.55f); Haptics.Play(Haptic.Heavy); }
                else Haptics.Play(Haptic.Medium);

                switch (o.kind)
                {
                    case ImpactKind.Pierce:
                        Game.Audio.PlayAt(Sfx.ImpactFlesh, point, 0.9f);
                        flight.vel = flight.vel * o.speedFactor;
                        foreach (var c in actor.GetComponentsInChildren<Collider2D>()) _ignored.Add(c);
                        from = point;
                        return true;
                    case ImpactKind.Ricochet:
                        Game.Audio.PlayAt(Sfx.Clang, point, 0.9f);
                        Bounce(point, normal, o.speedFactor);
                        return false;
                    case ImpactKind.Deflect:
                        Game.Audio.PlayAt(Sfx.Clang, point, 0.8f, 0.9f);
                        DropDead(point, normal);
                        return false;
                    default:
                        Game.Audio.PlayAt(Sfx.ImpactFlesh, point, 1f);
                        StickInto(limb, point, dir, Mat.Flesh);
                        return false;
                }
            }

            // Props.
            var piece = hit.collider.GetComponentInParent<Piece>();
            if (piece != null)
            {
                if (piece.Has(PieceFlags.Ghost))
                {
                    _ignored.Add(hit.collider);
                    if (piece.Has(PieceFlags.Igniter) && !onFire && type != ArrowType.Frost) { SetAlight(); Game.Audio.PlayAt(Sfx.Ignite, point, 0.6f); Haptics.Play(Haptic.Light); }
                    from = point;
                    return true;
                }
                if (piece.Has(PieceFlags.Igniter) && !onFire && type != ArrowType.Frost) SetAlight();
                if (piece.Has(PieceFlags.Electrified)) charged = true;

                float thick = Thickness(hit.collider, point, dir, piece);
                bool immovable = piece.maxHp <= 0f && (piece.rb == null || piece.rb.bodyType != RigidbodyType2D.Dynamic) && piece.def.mat != Mat.Cloth;
                var o = Impact.OnSurface(piece.def.mat, speed, graze, thick, type, flight.stats.penetration, piece.Has(PieceFlags.Fragile), immovable && piece.def.mat != Mat.Wood);
                float mass = Mathf.Min(piece.Mass, 6f);
                piece.Damage(new Hit { amount = o.damage, kind = DamageKind.Arrow, cause = cause, point = point, dir = dir, impulse = speed * 0.06f * mass, arrow = onFire ? ArrowType.Fire : type });
                ApplyElemental(null, piece, point, cause);
                if (type == ArrowType.Explosive) { Detonate(point); return false; }

                ImpactFeedback(piece.def.mat, point, normal, o.kind);
                switch (o.kind)
                {
                    case ImpactKind.Shatter:
                    case ImpactKind.Pierce:
                        flight.vel = flight.vel * o.speedFactor;
                        _ignored.Add(hit.collider);
                        from = point;
                        return true;
                    case ImpactKind.Ricochet:
                        Bounce(point, normal, o.speedFactor);
                        return false;
                    case ImpactKind.Deflect:
                        DropDead(point, normal);
                        return false;
                    default:
                        if (piece.destroyed) { flight.vel = flight.vel * 0.6f; _ignored.Add(hit.collider); from = point; return true; }
                        StickInto(piece.transform, point, dir, piece.def.mat);
                        return false;
                }
            }

            // Terrain.
            var tag = hit.collider.GetComponent<TerrainTag>();
            Mat mat = tag != null ? tag.mat : Mat.Stone;
            var outcome = Impact.OnSurface(mat, speed, graze, 10f, type, flight.stats.penetration, false, true);
            if (type == ArrowType.Explosive) { Detonate(point); return false; }
            ImpactFeedback(mat, point, normal, outcome.kind);
            ApplyElemental(null, null, point, cause);
            level.NoteNoise(point, 5f);
            if (outcome.kind == ImpactKind.Ricochet) { Bounce(point, normal, outcome.speedFactor); return false; }
            if (outcome.kind == ImpactKind.Deflect) { DropDead(point, normal); return false; }
            StickInto(hit.collider.transform, point, dir, mat);
            return false;
        }

        private void ImpactFeedback(Mat mat, Vector2 point, Vector2 normal, ImpactKind kind)
        {
            Sfx s;
            switch (mat)
            {
                case Mat.Wood: case Mat.Bone: s = Sfx.ImpactWood; break;
                case Mat.Stone: case Mat.Ice: s = Sfx.ImpactStone; break;
                case Mat.Metal: case Mat.Crystal: s = Sfx.ImpactMetal; break;
                case Mat.Dirt: s = Sfx.ImpactDirt; break;
                case Mat.Cloth: s = Sfx.ImpactCloth; break;
                case Mat.Glass: s = Sfx.GlassShatter; break;
                default: s = Sfx.ImpactFlesh; break;
            }
            if (kind == ImpactKind.Ricochet) s = Sfx.Ricochet;
            Game.Audio.PlayAt(s, point, 0.9f);
            Game.Fx.Play(FxType.Impact, point, 1f, normal, null, mat);
            Haptics.Play(kind == ImpactKind.Stick ? Haptic.Medium : Haptic.Light);
        }

        /// <summary>How much of the collider lies ahead along the arrow's path.</summary>
        private static float Thickness(Collider2D col, Vector2 point, Vector2 dir, Piece piece)
        {
            const float probe = 8f;
            int n = Physics2D.Raycast(point + dir * probe, -dir, new ContactFilter2D { useLayerMask = true, layerMask = Layers.PieceMask, useTriggers = true }, Hits, probe);
            for (int i = 0; i < n; i++) if (Hits[i].collider == col) return Mathf.Max(0.05f, probe - Hits[i].distance);
            return Mathf.Min(piece.def.size.x, piece.def.size.y);
        }

        private void ApplyElemental(Actor actor, Piece piece, Vector2 point, Cause cause)
        {
            Cause next = cause.IsPlayer ? cause.Next() : cause;
            if (onFire)
            {
                if (actor != null && actor.Alive) actor.Damage(new Hit { amount = 1f, kind = DamageKind.Fire, cause = cause, point = point, dir = Vector2.up });
                if (piece != null && !piece.destroyed) piece.Ignite(cause);
                Game.Fx.Play(FxType.FireBurst, point, 0.7f);
            }
            if (type == ArrowType.Frost)
            {
                if (actor != null && actor.Alive) actor.Damage(new Hit { amount = 40f, kind = DamageKind.Frost, cause = cause, point = point, dir = Vector2.up, arrow = ArrowType.Frost });
                if (piece != null && !piece.destroyed) piece.Freeze(6f);
                level.QuenchFires(point, 2.5f);
                Game.Fx.Play(FxType.FrostBurst, point, 1f);
                Game.Audio.PlayAt(Sfx.Freeze, point, 0.8f);
            }
            if (type == ArrowType.Shock || charged)
            {
                charged = false;
                Explosion.Shock(level, point, type == ArrowType.Shock ? 4.5f : 3f, next);
            }
        }

        // ------------------------------------------------------------------ endings
        private void Detonate(Vector2 point)
        {
            flight.pos = point.C();
            Explosion.Do(level, point, 3.6f, CauseNow());
            Finish(ArrowEnd.Exploded);
        }

        private void StickInto(Transform target, Vector2 point, Vector2 dir, Mat mat)
        {
            float impact = flight.Speed;
            flight.pos = (point + dir * (mat == Mat.Flesh ? 0.3f : 0.18f)).C();
            flight.vel = (dir * 0.01f).C();
            transform.position = flight.pos.V3();
            transform.rotation = U.Rot(U.Angle(dir));
            if (target != null) transform.SetParent(target, true);
            _stuckAngle = transform.localEulerAngles.z;
            // Harder hits bite deeper and shiver more (in degrees either side of the rest angle).
            _wobble = Mathf.Clamp(impact * 0.16f, 3f, 9f);
            _wobbleT = 0f;
            if (mat != Mat.Flesh) Game.Cam.Shake(Mathf.Clamp(impact / 220f, 0.05f, 0.22f), point);
            _sr.sortingOrder = Sort.Actor + 200;
            Finish(ArrowEnd.Stuck);
        }

        /// <summary>Bounced off without the energy to go anywhere: the arrow clatters away as debris.</summary>
        private void DropDead(Vector2 point, Vector2 normal)
        {
            flight.pos = (point + normal * 0.05f).C();
            Place();
            var rb = gameObject.AddComponent<Rigidbody2D>();
            gameObject.layer = Layers.Debris;
            var box = gameObject.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1.1f, 0.08f);
            box.offset = new Vector2(-0.6f, 0f);
            rb.linearVelocity = (Vector2)(V2.Reflect(flight.vel, normal.C()) * 0.25f).V() + Vector2.up * 2f;
            rb.angularVelocity = UnityEngine.Random.Range(-500f, 500f);
            Finish(ArrowEnd.Dropped);
        }

        private void Finish(ArrowEnd how)
        {
            if (!Flying) return;
            end = how;
            _endTime = Time.time;
            flight.alive = false;
            flight.focusing = false;
            if (_trail != null) _trail.emitting = false;
            if (_aura != null) _aura.enabled = false;
            if (how == ArrowEnd.Burned || how == ArrowEnd.Exploded || how == ArrowEnd.Lost || how == ArrowEnd.Sunk || how == ArrowEnd.Expired)
            {
                _sr.enabled = false;
                if (_flame != null) _flame.SetActive(false);
            }
            Ended?.Invoke(this);
        }

        private void Update()
        {
            if (end != ArrowEnd.Stuck || _wobble <= 0f) return;
            // The shaft shivers about the point that bit, dying away in about half a second.
            float dt = Time.deltaTime;
            _wobbleT += dt;
            _wobble *= Mathf.Exp(-7f * dt);
            if (_wobble < 0.1f) { _wobble = 0f; transform.localRotation = U.Rot(_stuckAngle); return; }
            transform.localRotation = U.Rot(_stuckAngle + Mathf.Sin(_wobbleT * 48f) * _wobble);
        }

        /// <summary>Splitter arrows: fan out two extra unsteered arrows. Returns them (or null if not applicable).</summary>
        public List<ArrowController> Split(TrailInfo trail)
        {
            if (!Flying || _split || type != ArrowType.Split) return null;
            _split = true;
            var list = new List<ArrowController>(2);
            foreach (float off in new[] { 11f, -11f })
            {
                Vector2 d = U.Dir(flight.HeadingDeg + off);
                var a = Spawn(level, ArrowType.Split, Position + d * 0.3f, d, flight.Speed, flight.stats, _baseCause, trail, 0f);
                a.steerable = false;
                a._split = true;
                a.flight.distance = flight.distance;
                a.flight.ricochets = flight.ricochets;
                list.Add(a);
            }
            Game.Fx.Play(FxType.Stars, Position, 0.6f, default, U.Hex(Balance.Arrow(ArrowType.Split).colour));
            Game.Audio.PlayAt(Sfx.Whoosh, Position, 0.8f, 1.5f);
            return list;
        }
    }
}
