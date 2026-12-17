using System;
using System.Collections.Generic;
using System.Numerics;
using ArrowDynamics.Core;
using Box2DSharp.Dynamics;

namespace ArrowDynamics.Playtest
{
    public static class PieceExt
    {
        public static Cause CurrentCause(this SimPiece p, Sim s) => s.time - p.causeTime < CauseWindow.For(p.Dynamic) ? p.cause : Cause.None;
    }

    // Transcribed from Game/World/Piece.cs and Game/World/Contraptions.cs (Rope, Explosion).
    public sealed partial class Sim
    {
        public void NoteCause(SimPiece p, Cause c)
        {
            if (!c.IsPlayer) return;
            p.cause = time - p.causeTime < CauseWindow.For(p.Dynamic) ? Cause.Prefer(p.cause, c) : c;
            p.causeTime = time;
        }

        public void Wake(SimPiece p)
        {
            if (!p.Dynamic) return;
            p.body.IsAwake = true;
            // And whatever rests on it. Box2D wakes a sleeper when a contact it rests on stops touching.
            // In the game the props have touched since the level loaded (LevelBuild steps, then sleeps
            // them), but here they are made asleep and their contacts never register as touching: a
            // released trapdoor would swing away and leave its load hanging in the air.
            foreach (var c in world.ContactManager.ContactList)
            {
                Body a = c.FixtureA.Body, b = c.FixtureB.Body;
                if (a == p.body && b.BodyType == BodyType.DynamicBody) b.IsAwake = true;
                else if (b == p.body && a.BodyType == BodyType.DynamicBody) a.IsAwake = true;
            }
        }

        private static float Resistance(Mat m, DamageKind k) => m switch
        {
            Mat.Stone => k == DamageKind.Arrow ? 0.25f : k == DamageKind.Fire ? 0f : 1f,
            Mat.Metal => k == DamageKind.Arrow ? 0.2f : k == DamageKind.Fire ? 0f : 0.8f,
            Mat.Wood => k == DamageKind.Fire ? 1.4f : 1f,
            Mat.Ice => k == DamageKind.Fire ? 2.5f : 1f,
            _ => 1f,
        };

        public void DamagePiece(SimPiece p, Hit hit)
        {
            if (p.destroyed) return;
            NoteCause(p, hit.cause);
            Wake(p);
            if (p.Has(PieceFlags.Precarious) && !p.dropped && (hit.kind == DamageKind.Arrow || hit.kind == DamageKind.Blast || hit.kind == DamageKind.Crush)) Drop(p, hit.cause);
            if (hit.kind == DamageKind.Frost) { Freeze(p, 6f); if (p.Has(PieceFlags.Explosive)) return; }
            if (p.Has(PieceFlags.Explosive))
            {
                bool sets = hit.kind == DamageKind.Arrow || hit.kind == DamageKind.Blast || hit.kind == DamageKind.Fire || hit.kind == DamageKind.Shock || (hit.kind == DamageKind.Crush && hit.amount > 12f);
                if (sets && !p.frozen) { LightFuse(p, hit.cause, hit.kind == DamageKind.Blast ? rng.Range(0.08f, 0.22f) : 0.05f); return; }
            }
            if ((hit.kind == DamageKind.Fire || hit.arrow == ArrowType.Fire) && p.Has(PieceFlags.Flammable)) Ignite(p, hit.cause);
            if (p.Has(PieceFlags.Fragile) && hit.amount > 0.5f && hit.kind != DamageKind.Fire) { Break(p, hit.cause); return; }
            if (p.Dynamic && hit.impulse > 0f && hit.dir.LengthSquared() > 1e-6f)
                p.body.ApplyLinearImpulse(Vector2.Normalize(hit.dir) * hit.impulse, hit.point, true);
            if (p.maxHp <= 0f) return;
            p.hp -= hit.amount * Resistance(p.def.mat, hit.kind);
            if (p.hp <= 0f) Break(p, hit.cause);
        }

        public void Drop(SimPiece p, Cause cause)
        {
            if (p.dropped || p.carrier != null) return;
            p.dropped = true;
            NoteCause(p, cause.IsPlayer ? cause.Next() : cause);
            var b = p.body;
            Defer(() => { if (!p.destroyed) { b.BodyType = BodyType.DynamicBody; b.IsBullet = true; b.IsAwake = true; } });
            log.Add($"{time:0.0}s precarious {p.def.skin ?? p.def.mat.ToString()} drops");
        }

        public void Ignite(SimPiece p, Cause cause)
        {
            if (p.destroyed || p.burning || p.frozen || !p.Has(PieceFlags.Flammable)) return;
            p.burning = true; p.burnTime = 0f; p.spreadTimer = 0.6f;
            NoteCause(p, cause);
            NoteActivity(3f);
            if (p.Has(PieceFlags.Explosive)) LightFuse(p, cause, rng.Range(0.6f, 1.2f));
        }

        public void Extinguish(SimPiece p) { p.burning = false; }

        public void Freeze(SimPiece p, float seconds)
        {
            Extinguish(p);
            p.frozen = true; p.frozenUntil = time + seconds; p.fuse = -1f;
            if (p.mover != null) p.mover.pausedUntil = MathF.Max(p.mover.pausedUntil, time + seconds);
            if (p.maxHp > 0f) p.hp = MathF.Min(p.hp, p.maxHp * 0.5f);
        }

        private void LightFuse(SimPiece p, Cause cause, float seconds)
        {
            if (p.fuse >= 0f && p.fuse <= seconds) return;
            p.fuse = seconds; p.fuseCause = cause;
            NoteActivity(seconds + 2f);
        }

        private void StepPiece(SimPiece p)
        {
            if (p.destroyed) return;
            if (p.frozen && time > p.frozenUntil) p.frozen = false;
            if (p.fuse >= 0f)
            {
                p.fuse -= Dt;
                if (p.fuse <= 0f) { Detonate(p, p.fuseCause); return; }
            }
            if (p.Dynamic && p.body.GetPosition().Y < -30f) { p.destroyed = true; p.body.IsEnabled = false; return; }
            if (p.burning)
            {
                p.burnTime += Dt;
                NoteActivity(1.5f);
                if (p.maxHp > 0f)
                {
                    p.hp -= 6f * Dt * (p.def.mat == Mat.Cloth ? 2f : 1f);
                    if (p.hp <= 0f) { Break(p, p.CurrentCause(this)); return; }
                }
                else if (p.burnTime > 9f) Extinguish(p);
                p.spreadTimer -= Dt;
                if (p.spreadTimer <= 0f) { p.spreadTimer = 0.5f; SpreadFire(p, 1.2f); }
            }
            else if (p.Has(PieceFlags.Igniter) && (!p.Dynamic || Upset(p)))
            {
                p.spreadTimer -= Dt;
                if (p.spreadTimer <= 0f) { p.spreadTimer = 0.4f; SpreadFire(p, 0.35f); }
            }
        }

        private static bool Upset(SimPiece p)
        {
            if (!p.upset && (Vector2.Distance(p.Position, V(p.def.pos)) > 0.4f || MathF.Abs(MathX.DeltaAngle((p.carrier != null ? p.carrier.body : p.body).GetAngle() * 180f / MathF.PI, p.def.rot)) > 30f)) p.upset = true;
            return p.upset;
        }

        private void SpreadFire(SimPiece p, float reach)
        {
            Cause next = p.CurrentCause(this).IsPlayer ? p.CurrentCause(this).Next() : p.CurrentCause(this);
            var pos = p.Position;
            var seen = new HashSet<object>();
            foreach (var f in Overlap(pos, p.Extent + reach, Cat.Piece | Cat.Actor | Cat.Ragdoll))
            {
                if (DistanceToFixture(f, pos) > p.Extent + reach) continue;
                if (f.UserData is SimPiece o && o != p && seen.Add(o))
                {
                    if ((o.Has(PieceFlags.Flammable) && !o.burning && p.burnTime > 0.8f) || (p.Has(PieceFlags.Igniter) && o.Has(PieceFlags.Flammable))) Ignite(o, next);
                    else if (o.Has(PieceFlags.Explosive) && p.burning && p.burnTime > 0.5f) DamagePiece(o, new Hit { amount = 5f, kind = DamageKind.Fire, cause = next, point = o.Position, dir = Vector2.UnitY });
                }
                else if (Sim.ActorOf(f) is SimActor a && p.burning && seen.Add(a))
                    a.Damage(new Hit { amount = 6f, kind = DamageKind.Fire, cause = next, point = a.Position, dir = Vector2.UnitY });
            }
            if (p.burning && p.burnTime > 1.6f) foreach (var r in ropes) if (!r.cut && (r.a == p || r.b == p)) ScorchRope(r, 0.5f, next);
        }

        public void Detonate(SimPiece p, Cause cause)
        {
            if (p.destroyed) return;
            Cause c = Cause.Prefer(cause, p.CurrentCause(this));
            Vector2 pos = p.Position;
            float radius = p.def.blastRadius > 0f ? p.def.blastRadius : 4f;
            bool electric = p.Has(PieceFlags.Electrified);
            bool fire = p.Has(PieceFlags.Igniter) || p.def.skin == "oil_amphora" || p.def.skin == "oil_jar" || p.def.skin == "whiskey_barrel" || p.def.skin == "cauldron";
            Vanish(p, c);
            Explode(pos, radius, c, electric ? DamageKind.Shock : DamageKind.Blast, 1f, fire);
        }

        public void Break(SimPiece p, Cause cause)
        {
            if (p.destroyed) return;
            if (p.Has(PieceFlags.Explosive) && !p.frozen) { Detonate(p, cause); return; }
            Cause c = Cause.Prefer(cause, p.CurrentCause(this));
            Vector2 pos = p.Position;
            if (!c.IsPlayer) c = aftershocks.Near(C(pos), time); // mirror of Piece.Break
            Vanish(p, c);
            if (p.Has(PieceFlags.Cryo)) Frost(pos, p.def.blastRadius > 0f ? p.def.blastRadius : 4f, c);
            if (p.Has(PieceFlags.Electrified)) Shock(pos, 3.2f, c);
            if (p.Has(PieceFlags.Igniter) && !p.Has(PieceFlags.Ghost)) SpawnFirePool(pos + new Vector2(0f, -p.def.size.y * 0.4f), MathF.Max(2.4f, p.def.size.x * 1.6f), 5f, c);
        }

        private void Vanish(SimPiece p, Cause cause)
        {
            NoteCause(p, cause);
            aftershocks.Note(C(p.Position), p.Extent, cause, time);
            // Whoever stood on it lost their footing to the shot that broke it.
            if (cause.IsPlayer && p.body != null && p.carrier == null) foreach (var a in actors) if (a.Ground == p.body) a.Credit(cause.Next());
            p.destroyed = true; p.burning = false; p.fuse = -1f;
            log.Add($"{time:0.0}s {(p.Has(PieceFlags.Objective) ? "OBJECTIVE " : "")}{p.def.skin ?? p.def.mat.ToString()} destroyed{(cause.IsPlayer ? " (shot " + cause.shot + " +" + cause.links + ")" : "")}");
            Vector2 pos = p.Position;
            foreach (var a in p.occupants) a.ReleaseFromCage(pos);
            p.occupants.Clear();
            score.OnPieceDestroyed(cause, C(pos), p.Has(PieceFlags.Objective));
            if (p.Has(PieceFlags.Objective)) objectivesLeft = Math.Max(0, objectivesLeft - 1);
            if (p.Has(PieceFlags.Protected)) Fail("Something that had to survive did not.");
            foreach (var r in ropes) if (!r.cut && (r.a == p || r.b == p)) CutRope(r, cause, pos, false);
            // Remove the collision: riders' fixtures leave the carrier; bodies are disabled.
            if (p.carrier != null)
            {
                var body = p.carrier.body;
                Defer(() => { foreach (var f in new List<Box2DSharp.Dynamics.Fixture>(body.FixtureList)) if (f.UserData == p) body.DestroyFixture(f); });
            }
            else { var b = p.body; Defer(() => { b.IsEnabled = false; }); }
            WakeAround(pos, p.Extent + 1.5f, cause);
            NoteActivity(1.5f);
        }

        /// <summary>Level.WakeAround: loose pieces at or above a broken support inherit the shot's credit.</summary>
        public void WakeAround(Vector2 pos, float radius, Cause credit = default)
        {
            foreach (var f in Overlap(pos, radius, Cat.Piece | Cat.Ragdoll))
            {
                if (f.Body.BodyType != BodyType.DynamicBody) continue;
                f.Body.IsAwake = true;
                if (credit.IsPlayer && f.Body.GetPosition().Y > pos.Y - 0.2f && f.UserData is SimPiece q && !q.destroyed) CreditLoad(f.Body, credit.Next());
            }
        }

        private static Box2DSharp.Collision.AABB Bounds(Body b)
        {
            bool any = false; Box2DSharp.Collision.AABB box = default;
            foreach (var f in b.FixtureList) { var bb = f.GetAABB(0); if (!any) { box = bb; any = true; } else box.Combine(bb); }
            return box;
        }

        /// <summary>
        /// Level.CreditLoad: a released piece and the loose pieces stacked on it, up the load path.
        /// Found by bounds, not contacts: a stack that has slept since the level loaded has none.
        /// </summary>
        public void CreditLoad(SimPiece p, Cause c) { if (c.IsPlayer && p != null && p.Dynamic) CreditLoad(p.body, c); }

        private void CreditLoad(Body root, Cause c)
        {
            var seen = new HashSet<Body> { root };
            var queue = new Queue<Body>(); queue.Enqueue(root);
            while (queue.Count > 0 && seen.Count < 24)
            {
                var b = queue.Dequeue();
                foreach (var f in b.FixtureList)
                {
                    if (!(f.UserData is SimPiece q) || q.destroyed) continue;
                    NoteCause(q, c);
                    if (TraceCollisions) log.Add($"{time:0.00}s credit {q.def.id} {q.def.skin ?? q.def.mat.ToString()}");
                    // A bridge or a trapdoor falls as one: follow the hinges.
                    foreach (var h in def.hinges)
                    {
                        string other = h.pieceA == q.def.id ? h.pieceB : h.pieceB == q.def.id ? h.pieceA : null;
                        var op = other != null ? FindPiece(other) : null;
                        if (op != null && !op.destroyed && op.Dynamic && seen.Add(op.body)) queue.Enqueue(op.body);
                    }
                }
                var bb = Bounds(b);
                var query = new OverlapQuery { mask = Cat.Piece };
                world.QueryAABB(query, new Box2DSharp.Collision.AABB { LowerBound = bb.LowerBound - new Vector2(0.12f), UpperBound = bb.UpperBound + new Vector2(0.12f) });
                foreach (var f in query.found)
                {
                    var o = f.Body;
                    if (f.IsSensor || o.BodyType != BodyType.DynamicBody || seen.Contains(o) || !(f.UserData is SimPiece)) continue;
                    if (Bounds(o).LowerBound.Y < bb.LowerBound.Y + 0.1f) continue;   // alongside or below: not its load
                    seen.Add(o); queue.Enqueue(o);
                }
            }
        }

        public static bool TraceCollisions;
        private void PieceCollision(SimPiece p, Fixture otherFix, float speed, Vector2 point)
        {
            if (p.destroyed || speed < 1.2f) return;
            var other = otherFix.UserData as SimPiece;
            var myBody = p.carrier != null ? p.carrier.body : p.body;
            if (myBody != null && myBody.BodyType == BodyType.KinematicBody && otherFix.Body.BodyType == BodyType.KinematicBody) return;
            if (Bot.Verbose && TraceCollisions && speed > 2f) log.Add($"{time:0.00}s hit {p.def.skin ?? p.def.mat.ToString()}@({p.def.pos.x:0},{p.def.pos.y:0}) by {(other != null ? (other.def.skin ?? other.def.mat.ToString()) + "@(" + other.def.pos.x.ToString("0") + "," + other.def.pos.y.ToString("0") + ")" : otherFix.UserData is SimActor ta ? ta.def.kind + (ta.Alive ? "" : " (down)") + (ta.LastCause.IsPlayer ? " shot " + ta.LastCause.shot : " no cause") : otherFix.UserData?.GetType().Name ?? otherFix.Body.BodyType.ToString())} v{speed:0.0}");
            if (other != null && other != p)
            {
                var oc = other.CurrentCause(this);
                if (oc.IsPlayer && speed > 2f)
                {
                    bool fresh = !p.CurrentCause(this).IsPlayer;
                    NoteCause(p, oc);
                    if (fresh) CreditLoad(p, oc);
                }
            }
            else if (other == null && speed > 2f && otherFix.UserData is SimActor ra && ra.LastCause.IsPlayer)
            {
                // A body flung by the player's shot carries it too.
                bool fresh = !p.CurrentCause(this).IsPlayer;
                NoteCause(p, ra.LastCause.Next());
                if (fresh) CreditLoad(p, ra.LastCause.Next());
            }
            if (p.Has(PieceFlags.Precarious) && !p.dropped && speed > 2f) Drop(p, other != null ? other.CurrentCause(this) : Cause.None);
            float otherMass = other != null ? other.Mass : (otherFix.Body.BodyType == BodyType.DynamicBody ? otherFix.Body.Mass : 50f);
            float knock = Impact.CrushDamage(speed, MathF.Min(otherMass, p.Mass + 6f), other != null && other.Has(PieceFlags.Heavy));
            if (knock > 0f)
            {
                Cause cause = p.CurrentCause(this);
                if (other != null && other.CurrentCause(this).IsPlayer) cause = Cause.Prefer(cause, other.CurrentCause(this).Next());
                if (p.Has(PieceFlags.Fragile) && speed > 3f) { Break(p, cause); return; }
                if (p.Has(PieceFlags.Cage) && speed > 6.5f) { Break(p, cause); return; }
                if (p.Has(PieceFlags.Explosive) && knock > 14f) { LightFuse(p, cause, 0.05f); return; }
                if (p.maxHp > 0f && knock > 4f)
                {
                    p.hp -= knock * 0.5f;
                    if (p.hp <= 0f) { Break(p, cause); return; }
                }
            }
            if (speed > 3f && time - p.lastThud > 0.25f) { p.lastThud = time; NoteNoise(point, 6f + MathF.Min(6f, speed * 0.5f)); }
        }

        private void ActuatePiece(SimPiece p, Verb verb, Cause cause)
        {
            if (p.destroyed) return;
            switch (verb)
            {
                case Verb.Break: Break(p, cause); break;
                case Verb.Release:
                    if (p.Has(PieceFlags.Cage) && p.occupants.Count > 0) { foreach (var a in p.occupants) a.ReleaseFromCage(p.Position); p.occupants.Clear(); }
                    else if (p.Has(PieceFlags.Precarious)) Drop(p, cause);
                    else { foreach (var r in ropes) if (!r.cut && (r.a == p || r.b == p)) CutRope(r, cause, (r.EndA(this) + r.EndB(this)) * 0.5f, false); Wake(p); }
                    break;
                case Verb.Detonate: if (p.Has(PieceFlags.Explosive)) LightFuse(p, cause, 0.05f); else Break(p, cause); break;
                case Verb.Ignite: Ignite(p, cause); break;
                case Verb.Start: if (p.mover != null) p.mover.running = true; break;
                case Verb.Stop: if (p.mover != null) p.mover.running = false; break;
                case Verb.Toggle: case Verb.Enable: case Verb.Disable:
                    if (p.mover != null) p.mover.running = verb == Verb.Toggle ? !p.mover.running : verb == Verb.Enable;
                    break;
            }
            NoteCause(p, cause);
            // Mirror of Level.CreditRiders: whoever sets a vehicle going answers for its cargo and passengers.
            if (p.mover != null && verb != Verb.Stop && cause.IsPlayer)
            {
                var next = cause.Next();
                foreach (var q in pieces) if (q != p && !q.destroyed && q.def.on == p.def.id) NoteCause(q, next);
                foreach (var a in actors) if (a.Alive && ((p.body != null && a.Ground == p.body) || a.def.on == p.def.id)) a.Credit(next);
            }
        }

        // ------------------------------------------------------------------ ropes
        public void CutRope(SimRope r, Cause cause, Vector2 point, bool scored)
        {
            if (r.cut) return;
            r.cut = true;
            var j = r.joint; r.joint = null;
            if (j != null) Defer(() => world.DestroyJoint(j));
            Cause next = cause.IsPlayer ? cause.Next() : cause;
            if (r.a != null) { NoteCause(r.a, next); Wake(r.a); CreditLoad(r.a, next); }
            if (r.b != null) { NoteCause(r.b, next); Wake(r.b); CreditLoad(r.b, next); }
            log.Add($"{time:0.0}s {(r.def.chain ? "chain" : "rope")} {r.def.id} cut{(cause.IsPlayer ? " (shot " + cause.shot + ")" : "")}");
            aftershocks.Note(C(point), 3f, cause, time);
            if (scored) score.OnRopeCut(cause, C(point));
            NoteActivity(2.5f);
        }

        private void ScorchRope(SimRope r, float dt, Cause cause)
        {
            if (r.cut || r.def.chain) return;
            r.burn += dt;
            if (r.burn > 1.2f) CutRope(r, cause, (r.EndA(this) + r.EndB(this)) * 0.5f, false);
        }

        public void CutRopesNear(Vector2 pos, float radius, Cause cause)
        {
            foreach (var r in ropes)
                if (!r.cut && Geometry.DistToSegment(C(pos), C(r.EndA(this)), C(r.EndB(this))) <= radius) CutRope(r, cause, pos, true);
        }

        public void QuenchFires(Vector2 pos, float radius)
        {
            foreach (var p in pieces) if (p.burning && Vector2.Distance(p.Position, pos) <= radius) Extinguish(p);
        }

        // ------------------------------------------------------------------ explosions (Contraptions.cs Explosion)
        public void Explode(Vector2 pos, float radius, Cause cause, DamageKind kind = DamageKind.Blast, float power = 1f, bool incendiary = true)
        {
            if (!cause.IsPlayer) cause = aftershocks.Near(C(pos), time); // mirror of Explosion.Do
            Cause next = cause.IsPlayer ? cause.Next() : cause;
            log.Add($"{time:0.0}s EXPLOSION r{radius:0.0} at ({pos.X:0},{pos.Y:0}){(cause.IsPlayer ? " shot " + cause.shot + " +" + cause.links : "")}");
            score.OnExplosion(cause, C(pos));
            aftershocks.Note(C(pos), radius, cause, time);
            WakeAround(pos, radius * 1.6f);
            NoteNoise(pos, radius * 4f);
            NoteActivity(3f);
            float reach = radius * 1.5f;
            var seen = new HashSet<object>();
            foreach (var f in Overlap(pos, reach, Cat.Piece | Cat.Actor | Cat.Ragdoll))
            {
                float dist = DistanceToFixture(f, pos);
                if (dist > reach) continue;
                var centre = f.GetAABB(0).GetCenter();
                Vector2 dir = centre - pos;
                dir = dir.LengthSquared() < 1e-4f ? Vector2.UnitY : Vector2.Normalize(dir);
                dir = Vector2.Normalize(dir + new Vector2(0f, 0.35f));
                float shelter = 1f;
                var wall = RayFirst(pos, centre, Cat.World);
                if (wall != null && wall.Value.frac * Vector2.Distance(pos, centre) < dist - 0.3f) shelter = 0.2f;
                float dmg = Impact.BlastDamage(dist, radius, 60f * power) * shelter;
                float shove = Math.Clamp(1f - dist / reach, 0f, 1f) * 14f * power * shelter;
                if (ActorOf(f) is SimActor a)
                {
                    if (seen.Add(a) && (dmg > 0f || shove > 2f)) a.Damage(new Hit { amount = dmg, kind = kind, cause = next, point = centre, dir = dir, impulse = shove });
                    else if (f.Body.BodyType == BodyType.DynamicBody) f.Body.ApplyLinearImpulseToCenter(dir * shove * 0.5f * f.Body.Mass, true);
                    continue;
                }
                if (f.UserData is SimPiece p && seen.Add(p))
                {
                    if (p.Has(PieceFlags.Precarious)) Drop(p, cause);
                    DamagePiece(p, new Hit { amount = dmg, kind = kind, cause = next, point = centre, dir = dir, impulse = shove * MathF.Min(p.Mass, 12f) });
                    if (incendiary && dist < radius * 0.75f && p.Has(PieceFlags.Flammable) && !p.destroyed) Ignite(p, next);
                }
            }
            foreach (var s in switches)
                if (s.ArrowTriggers && Vector2.Distance(s.Position, pos) < radius) TriggerSwitch(s, cause);
            CutRopesNear(pos, radius * 0.7f, cause);
        }

        public void Frost(Vector2 pos, float radius, Cause cause)
        {
            Cause next = cause.IsPlayer ? cause.Next() : cause;
            NoteActivity(2f);
            var seen = new HashSet<object>();
            foreach (var f in Overlap(pos, radius, Cat.Piece | Cat.Actor | Cat.Ragdoll))
            {
                if (DistanceToFixture(f, pos) > radius) continue;
                if (ActorOf(f) is SimActor a) { if (seen.Add(a)) a.Damage(new Hit { amount = 40f, kind = DamageKind.Frost, cause = next, point = a.Position, dir = Vector2.UnitY }); }
                else if (f.UserData is SimPiece p && seen.Add(p)) Freeze(p, 7f);
            }
            QuenchFires(pos, radius);
        }

        public void Shock(Vector2 pos, float radius, Cause cause)
        {
            Cause next = cause.IsPlayer ? cause.Next() : cause;
            NoteActivity(1.5f);
            var seen = new HashSet<object>();
            var metal = new List<SimPiece>();
            int arcs = 0;
            foreach (var f in Overlap(pos, radius, Cat.Piece | Cat.Actor | Cat.Ragdoll))
            {
                if (DistanceToFixture(f, pos) > radius) continue;
                if (ActorOf(f) is SimActor a) { if (seen.Add(a) && arcs < 6) { arcs++; Zap(a, next); } continue; }
                if (f.UserData is SimPiece p && seen.Add(p))
                {
                    if (p.def.mat == Mat.Metal) metal.Add(p);
                    if (p.Has(PieceFlags.Explosive)) DamagePiece(p, new Hit { amount = 10f, kind = DamageKind.Shock, cause = next, point = p.Position, dir = Vector2.UnitY });
                }
            }
            foreach (var m in metal)
                foreach (var f in Overlap(m.Position, m.Extent + 1.2f, Cat.Actor))
                    if (ActorOf(f) is SimActor a && seen.Add(a)) Zap(a, next);
        }

        private void Zap(SimActor a, Cause cause) => a.Damage(new Hit { amount = a.info.machine ? 45f : 16f, kind = DamageKind.Shock, cause = cause, point = a.Position + new Vector2(0, 0.9f), dir = Vector2.UnitY, impulse = 3f });
    }
}
