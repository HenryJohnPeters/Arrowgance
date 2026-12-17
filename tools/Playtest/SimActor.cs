using System;
using System.Collections.Generic;
using System.Numerics;
using ArrowDynamics.Core;
using Box2DSharp.Collision.Shapes;
using Box2DSharp.Dynamics;
using Box2DSharp.Dynamics.Contacts;

namespace ArrowDynamics.Playtest
{
    /// <summary>Tags an actor's hit volume (Game/Actors/ActorRig.cs ActorPart).</summary>
    public sealed class ActorPart { public SimActor actor; public BodyPart part; public bool shield; }

    /// <summary>Transcribed from Game/Actors/Actor.cs.</summary>
    public sealed class SimActor
    {
        private enum State { Idle, Patrol, Sleep, Sit, March, Sentry, Busy, Alarmed, Caged, Freed, Down, Dead }

        public ActorDef def;
        public ActorInfo info;
        public Sim sim;
        public Body body;       // kinematic, standing
        public Body rag;        // dynamic, knocked down / dead
        public float hp, maxHp;
        private bool _haltedAtLedge;
        private State _state, _home;
        private float _speed, _dir = -1f, _stateTime, _turnTimer, _marchDelay, _airTime;
        private Body _ground; private Vector2 _groundLast;
        private SimPiece _cage; private Vector2 _cageLocal;
        private Cause _lastCause; private float _lastCauseTime = -99f;
        private float _burning, _burnTick, _lastBigHit = -99f, _downSince, _restTime;
        private int _phasesFired;
        private bool _alarmed, _frozen;
        public float patrolMin, patrolMax;

        public bool Alive => _state != State.Dead;
        public bool Freed { get; private set; }
        public bool Caged => _state == State.Caged;
        public bool Ragdolled => rag != null;
        public bool Escaped { get; private set; }
        public Cause LastCause => sim.time - _lastCauseTime < 8f ? _lastCause : Cause.None;
        public float Health01 => maxHp > 0f ? Math.Clamp(hp / maxHp, 0f, 1f) : 0f;
        public Vector2 Position => rag != null ? rag.GetPosition() - new Vector2(0f, 0.4f) : _cage != null ? _cage.Position + _cageLocal : body.GetPosition();
        public float Height => (info.rig == Rig.Quadruped ? 1.1f : info.rig == Rig.Single ? 0.6f : 1.8f) * info.scale;
        public Vector2 Centre => Position + new Vector2(0f, Height * 0.55f);
        public bool Busy => _state == State.Down || _burning > 0f || (_state == State.Dead && rag != null && sim.time - _downSince < 5f && rag.IsAwake && rag.LinearVelocity.LengthSquared() > 0.7f);

        public static SimActor Create(Sim sim, ActorDef d)
        {
            var info = ActorCatalog.Get(d.kind);
            if (info == null) return null;
            var a = new SimActor { def = d, info = info, sim = sim, hp = d.hp > 0f ? d.hp : info.hp, _speed = d.speed > 0f ? d.speed : info.speed };
            a.maxHp = a.hp;
            a.patrolMin = d.patrolMin; a.patrolMax = d.patrolMax;
            a._dir = d.faceLeft ? -1f : 1f;
            a.body = sim.world.CreateBody(new BodyDef { BodyType = BodyType.KinematicBody, Position = Sim.V(d.pos), Awake = true, AllowSleep = false });
            a.body.UserData = a;
            a.BuildHitboxes();
            switch (d.behaviour)
            {
                case Behaviour.Patrol: a._state = State.Patrol; break;
                case Behaviour.Sleep: a._state = State.Sleep; break;
                case Behaviour.Sit: a._state = State.Sit; break;
                case Behaviour.March: a._state = State.March; a._marchDelay = d.delay; a._dir = d.exitX >= d.pos.x ? 1f : -1f; break;
                case Behaviour.Sentry: a._state = State.Sentry; break;
                case Behaviour.Busy: a._state = State.Busy; break;
                default: a._state = State.Idle; break;
            }
            a._home = a._state;
            var carrier = sim.FindPiece(d.on);
            if (carrier != null && carrier.Has(PieceFlags.Cage))
            {
                a._cage = carrier;
                a._cageLocal = Sim.V(d.pos) - carrier.Position;
                a._state = State.Caged;
                carrier.occupants.Add(a);
                a.body.IsEnabled = false;
            }
            return a;
        }

        private void AddBox(BodyPart part, float w, float h, Vector2 offset, bool shield = false)
        {
            var s = new PolygonShape(); s.SetAsBox(w / 2, h / 2, offset, 0f);
            Add(s, part, shield);
        }

        private void Add(Box2DSharp.Collision.Shapes.Shape s, BodyPart part, bool shield)
        {
            var f = new Filter(); f.CategoryBits = Cat.Actor; f.MaskBits = Cat.Piece;
            body.CreateFixture(new FixtureDef { Shape = s, Filter = f, UserData = new ActorPart { actor = this, part = part, shield = shield }, Friction = 0.6f });
        }

        public const float FootGap = 0.04f; // Game/Actors/Actor.cs
        private void BuildHitboxes()
        {
            float s = info.scale;
            if (info.rig == Rig.Humanoid)
            {
                AddBox(BodyPart.Limb, 0.42f * s, 0.78f * s - FootGap, new Vector2(0f, 0.39f * s + FootGap * 0.5f));
                AddBox(BodyPart.Torso, 0.5f * s, 0.56f * s, new Vector2(0f, 1.05f * s));
                Add(new CircleShape { Radius = 0.27f * s, Position = new Vector2(0f, 1.55f * s) }, BodyPart.Head, false);
                if (def.shield) AddBox(BodyPart.Torso, 0.16f * s, 1.15f * s, new Vector2((def.faceLeft ? -1f : 1f) * 0.46f * s, 1.1f * s), true);
            }
            else if (info.rig == Rig.Quadruped)
            {
                float f = def.faceLeft ? -1f : 1f;
                AddBox(BodyPart.Limb, 1.2f * s, 0.55f * s - FootGap, new Vector2(0f, 0.28f * s + FootGap * 0.5f));
                AddBox(BodyPart.Torso, 1.4f * s, 0.6f * s, new Vector2(0f, 0.8f * s));
                Add(new CircleShape { Radius = 0.3f * s, Position = new Vector2(f * 0.95f * s, 0.95f * s) }, BodyPart.Head, false);
            }
            else Add(new CircleShape { Radius = 0.5f * s, Position = Vector2.Zero }, BodyPart.Torso, false);
        }

        public bool IsArmoured(BodyPart part) => part == BodyPart.Head ? info.helmet : part == BodyPart.Torso && info.armour;

        public bool Overlaps(Box2DSharp.Collision.AABB box)
        {
            var p = Position; float hw = (info.rig == Rig.Quadruped ? 0.8f : 0.3f) * info.scale;
            return p.X + hw > box.LowerBound.X && p.X - hw < box.UpperBound.X && p.Y + Height > box.LowerBound.Y && p.Y < box.UpperBound.Y;
        }

        // ------------------------------------------------------------------ behaviour
        public void Alert(Vector2 from)
        {
            if (!Alive || _state == State.Caged || _state == State.Down || _state == State.Freed || _alarmed) return;
            if (_state == State.Sleep && Vector2.Distance(from, Position) > 4f) return;
            _alarmed = true;
            if (_state == State.March) { _marchDelay = 0f; return; }
            if (_state == State.Patrol || info.flying) return;
            _state = State.Alarmed; _stateTime = 0f; _turnTimer = sim.rng.Range(0.4f, 1.2f);
            _dir = Position.X >= from.X ? 1f : -1f;
        }

        /// <summary>FixedUpdate: decide where the kinematic body goes this step.</summary>
        public void PreStep()
        {
            if (!Alive || rag != null || _state == State.Caged || Escaped) return;
            const float dt = Sim.Dt;
            _stateTime += dt;
            Vector2 pos = body.GetPosition();
            float move = 0f;
            switch (_state)
            {
                case State.Patrol:
                    move = _speed * (_alarmed ? 1.6f : 1f);
                    if (pos.X <= patrolMin) _dir = 1f; else if (pos.X >= patrolMax) _dir = -1f;
                    break;
                case State.March:
                    if (_marchDelay > 0f) { _marchDelay -= dt; break; }
                    move = _speed * (_alarmed ? 1.8f : 1f);
                    _dir = def.exitX >= pos.X ? 1f : -1f;
                    if (MathF.Abs(pos.X - def.exitX) < 0.6f) { Escape(); return; }
                    break;
                case State.Alarmed:
                    if (def.role == ActorRole.Civilian) break;
                    if (Riding) break; // mirror of Actor: holds on to its vehicle
                    move = _speed * 1.7f;
                    _turnTimer -= dt;
                    if (_turnTimer <= 0f) { _turnTimer = sim.rng.Range(0.5f, 1.6f); _dir = -_dir; }
                    break;
                case State.Freed:
                    if (_stateTime > 0.9f) { move = 3.4f; _dir = -1f; }
                    if (pos.X < -4f || pos.X < sim.def.archer.x - 6f) { Escaped = true; body.IsEnabled = false; return; }
                    break;
            }

            Vector2 target = pos;
            if (info.flying)
            {
                target.X += _dir * move * dt;
                body.SetLinearVelocity((target - pos) / dt);
                return;
            }
            if (_ground != null && _ground.IsEnabled)
            {
                Vector2 gp = _ground.GetPosition();
                target += gp - _groundLast;
                _groundLast = gp;
            }
            if (move > 0f)
            {
                var probe = target + new Vector2(0f, 0.5f * info.scale);
                var wall = sim.RayFirst(probe, probe + new Vector2(_dir * (0.6f * info.scale + 0.2f), 0f), Cat.World);
                var ledgeFrom = target + new Vector2(_dir * 0.7f, 0.6f);
                var ledgeNear = target + new Vector2(_dir * 0.3f, 0.6f);
                bool ledge = sim.RayFirst(ledgeFrom, ledgeFrom - new Vector2(0f, 2.2f), Cat.World | Cat.Piece) == null
                          && sim.RayFirst(ledgeNear, ledgeNear - new Vector2(0f, 2.2f), Cat.World | Cat.Piece) == null;
                bool roaming = _state != State.March && _state != State.Freed;
                bool prop = false, harm = false;
                float reach = (info.rig == Rig.Quadruped ? 1.3f : 0.6f) * info.scale + 0.2f;
                foreach (float ph in new[] { 0.3f, 0.8f })
                {
                    var eye = target + new Vector2(0f, ph * info.scale);
                    foreach (var h in sim.RayAll(eye, eye + new Vector2(_dir * reach, 0f), Cat.Piece))
                    {
                        if (h.f.IsSensor || h.f.Body == _ground) continue;
                        prop = true;
                        if (h.f.UserData is SimPiece hp && (hp.Has(PieceFlags.Hazard) || hp.Has(PieceFlags.Electrified))) harm = true;
                    }
                }
                if (!roaming) prop = false;
                // Mirror of Actor: fire and lava ahead are a wall (already in them, keep going).
                var feet = sim.SampleZones(target + new Vector2(0f, 0.5f));
                var ahead = sim.SampleZones(target + new Vector2(_dir * (0.6f * info.scale + 0.3f), 0.5f));
                bool burns = (ahead.fire || ahead.lava) && !(feet.fire || feet.lava);
                if (wall != null || prop || ((ledge || burns) && roaming))
                {
                    if (Bot.Verbose && Sim.TraceCollisions) sim.log.Add($"{sim.time:0.00}s {def.kind} turns at ({target.X:0.0},{target.Y:0.0}): {(wall != null ? "wall " + (wall.Value.f.UserData?.GetType().Name ?? "?") : "")}{(prop ? "prop " : "")}{(ledge ? "ledge" : "")}{(burns ? "fire" : "")}");
                    _dir = -_dir;
                    if (_state == State.Patrol) { if (_dir > 0f) patrolMin = target.X; else patrolMax = target.X; }
                }
                else if (ledge || harm || burns)
                {
                    // Mirror of Actor: marchers and the freed wait at a drop or spikes rather than walk on.
                    if (!_haltedAtLedge) sim.log.Add($"{sim.time:0.00}s {def.kind} halts at a {(ledge ? "drop" : burns ? "fire" : "hazard")} ({target.X:0.0},{target.Y:0.0})");
                    _haltedAtLedge = true;
                }
                else
                {
                    _haltedAtLedge = false;
                    float tar = sim.SampleZones(target + new Vector2(0f, 0.3f)).tar ? 0.1f : 1f;
                    target.X += _dir * move * dt * tar;
                }
            }
            // Stay on the ground; if it has gone, fall.
            var hit = Footing(target);
            if (hit != null)
            {
                target.Y = MoveTowards(target.Y, hit.Value.point.Y, 6f * dt);
                _airTime = 0f;
                var gb = hit.Value.body;
                if (gb != _ground) { _ground = gb; _groundLast = gb.GetPosition(); }
                // Mirror of Actor: ground the player set moving carries the shot to whoever stands on it.
                if (gb.BodyType == BodyType.DynamicBody && gb.LinearVelocity.LengthSquared() > 0.25f && gb.UserData is SimPiece gpc && gpc.CurrentCause(sim).IsPlayer)
                    NoteCause(gpc.CurrentCause(sim).Next());
                if (gb.BodyType == BodyType.DynamicBody && (gb.LinearVelocity.LengthSquared() > 9f || MathF.Abs(gb.AngularVelocity) > 120f * MathF.PI / 180f) && Impact.Upends(gb.Mass, info.scale))
                {
                    if (gb.UserData is SimPiece gp2) NoteCause(gp2.CurrentCause(sim));
                    KnockDown(gb.LinearVelocity);
                    return;
                }
            }
            else
            {
                _airTime += dt;
                if (_airTime > 0.12f)
                {
                    // Thrown from whatever it stood on: that is how it fell, and whoever upset it gets the credit.
                    if (_ground?.UserData is SimPiece gp3) NoteCause(gp3.CurrentCause(sim));
                    KnockDown(_ground != null ? _ground.LinearVelocity : Vector2.Zero); return;
                }
            }
            body.SetLinearVelocity((target - pos) / dt);
        }

        /// <summary>Mirror of Actor.Footing: the middle, unless both feet span a seam over higher ground.</summary>
        private (Vector2 point, Body body)? Footing(Vector2 pos)
        {
            var from = pos + new Vector2(0f, 0.9f);
            var h = FirstGround(from, from - new Vector2(0f, 2.4f));
            bool mid = h != null && h.Value.point.Y > pos.Y - 1.1f;
            float foot = 0.25f * info.scale;
            var lf = pos + new Vector2(-foot, 0.9f); var rf = pos + new Vector2(foot, 0.9f);
            var l = FirstGround(lf, lf - new Vector2(0f, 2.4f));
            var r = FirstGround(rf, rf - new Vector2(0f, 2.4f));
            float floor = mid ? h.Value.point.Y + 0.3f : pos.Y - 1.1f;
            if (l != null && r != null && l.Value.point.Y > floor && r.Value.point.Y > floor)
                return l.Value.point.Y >= r.Value.point.Y ? l : r;
            return mid ? h : null;
        }

        private (Vector2 point, Body body)? FirstGround(Vector2 a, Vector2 b)
        {
            // Mirror of Actor.Down: a rider stays on its own vehicle, not one passing in its lane.
            var vehicle = def.on != null ? sim.FindPiece(def.on) : null;
            if (vehicle != null && (vehicle.destroyed || vehicle.mover == null)) vehicle = null;
            foreach (var h in sim.RayAll(a, b, Cat.World | Cat.Piece))
            {
                if (h.f.IsSensor) continue;
                if (vehicle != null && h.f.UserData is SimPiece hp && hp != vehicle && hp.mover != null) continue;
                return (h.point, h.f.Body);
            }
            return null;
        }

        private static float MoveTowards(float c, float t, float d) => MathF.Abs(t - c) <= d ? t : c + MathF.Sign(t - c) * d;

        /// <summary>Update: burning, zones, getting up.</summary>
        public void PostStep()
        {
            if (!Alive || Escaped) return;
            const float dt = Sim.Dt;
            if (_burning > 0f)
            {
                _burning -= dt; _burnTick -= dt;
                if (_burnTick <= 0f)
                {
                    _burnTick = 0.25f;
                    Damage(new Hit { amount = info.machine ? 0.8f : 2.4f, kind = DamageKind.Fire, cause = LastCause, point = Centre, dir = Vector2.UnitY });
                    if (!Alive) return;
                }
            }
            if (_state != State.Caged && !Freed) ApplyZones(dt);
            if (!Alive) return;
            if (_state == State.Down) UpdateDown();
        }

        private void ApplyZones(float dt)
        {
            var p = Position;
            foreach (var z in sim.zones)
            {
                if (!z.active) continue;
                if (!z.Contains(p + new Vector2(0f, 0.3f))) continue;
                switch (z.def.kind)
                {
                    case ZoneKind.Water:
                        _burning = 0f;
                        if (z.def.size.y >= 1.5f && p.Y + 0.9f < z.y1) Damage(new Hit { amount = 999f, kind = DamageKind.Drown, cause = LastCause.IsPlayer ? LastCause : sim.ZoneCause(z), point = p, dir = Vector2.UnitY });
                        break;
                    case ZoneKind.Lava: Damage(new Hit { amount = 999f, kind = DamageKind.Fire, cause = LastCause.IsPlayer ? LastCause : sim.ZoneCause(z), point = p, dir = Vector2.UnitY }); break;
                    case ZoneKind.Laser: case ZoneKind.Electric:
                        Damage(new Hit { amount = 60f * dt * 10f, kind = DamageKind.Shock, cause = LastCause.IsPlayer ? LastCause : sim.ZoneCause(z), point = p + Vector2.UnitY, dir = Vector2.UnitY }); break;
                    case ZoneKind.Fire:
                        Damage(new Hit { amount = 30f * dt, kind = DamageKind.Fire, cause = LastCause.IsPlayer ? LastCause : sim.ZoneCause(z), point = p, dir = Vector2.UnitY }); break;
                }
                if (!Alive) return;
            }
        }

        private void Escape()
        {
            Escaped = true;
            sim.log.Add($"{sim.time:0.0}s {def.kind} ({def.role}) reached the exit");
            sim.OnActorEscaped(this);
            _state = State.Dead;
            body.IsEnabled = false;
        }

        public void ReleaseFromCage(Vector2 from)
        {
            if (_state != State.Caged) return;
            Vector2 p = Position;
            var hit = sim.RayFirst(p + new Vector2(0f, 0.5f), p - new Vector2(0f, 30f), Cat.World);
            if (hit != null) p.Y = hit.Value.point.Y;
            _cage = null;
            var b = body;
            sim.Defer(() => { b.SetTransform(p, 0f); b.IsEnabled = true; });
            if (def.role == ActorRole.Hostage) { SetFree(); return; }
            _state = _home == State.Caged ? State.Alarmed : _home;
            _alarmed = true; _stateTime = 0f;
        }

        public void SetFree()
        {
            if (Freed || !Alive) return;
            Freed = true; _state = State.Freed; _stateTime = 0f;
            var b = body; sim.Defer(() => b.IsEnabled = false); // out of harm's way from here on
            sim.OnCaptiveFreed(this);
        }

        public void Actuate(Verb verb)
        {
            if (verb == Verb.Alert) { if (_state == State.Sleep) _state = State.Idle; Alert(Position + Vector2.UnitX); }
            else if (verb == Verb.Release && _state == State.Caged) ReleaseFromCage(Position);
        }

        // ------------------------------------------------------------------ damage
        private void NoteCause(Cause c) { if (!c.IsPlayer) return; _lastCause = c; _lastCauseTime = sim.time; }
        public void Credit(Cause c) => NoteCause(c);
        public Body Ground => _ground;
        private bool Riding => def.on != null && _ground?.UserData is SimPiece gp && gp.def.id == def.on;

        public void Damage(Hit hit)
        {
            if (!Alive || Freed || Escaped) return;
            if (_state == State.Caged && hit.kind != DamageKind.Fire && hit.kind != DamageKind.Drown) return;
            NoteCause(hit.cause);
            if (!hit.cause.IsPlayer) hit.cause = LastCause;
            if (!hit.cause.IsPlayer) hit.cause = sim.aftershocks.Near(Sim.C(Position), sim.time);
            float amount = hit.amount;
            switch (hit.kind)
            {
                case DamageKind.Fire:
                    if (info.machine) amount *= 0.3f;
                    if (_burning <= 0f && amount > 0f && hit.amount < 500f) { _burning = 4f; _burnTick = 0.25f; Alert(Position - new Vector2(_dir, 0f)); }
                    break;
                case DamageKind.Crush: if (info.armour) amount *= 0.7f; break;
                case DamageKind.Frost: if (maxHp <= 45f) amount = 999f; break;
            }
            if (def.role == ActorRole.Boss && hit.kind != DamageKind.Arrow && amount > maxHp * 0.12f)
            {
                if (sim.time - _lastBigHit < 1f) return;
                _lastBigHit = sim.time;
                amount = MathF.Min(amount, maxHp * 0.35f);
            }
            if (amount <= 0f && hit.impulse <= 0f) return;
            if (Bot.Verbose && Sim.TraceCollisions) sim.log.Add($"{sim.time:0.00}s {def.kind} takes {amount:0.0} {hit.kind} (hp {hp:0} → {hp - amount:0}) impulse {hit.impulse:0.0} state {_state}");
            hp -= amount;
            if (hp <= 0f) { Die(hit); return; }
            if (amount > 0.5f) Alert(hit.point - hit.dir);
            CheckPhases(hit.cause);
            if (def.role != ActorRole.Boss && !info.flying && (hit.kind == DamageKind.Blast || hit.kind == DamageKind.Crush) && hit.impulse > Impact.KnockdownImpulse(info.scale))
                KnockDown(Vector2.Normalize(hit.dir) * MathF.Min(hit.impulse, 16f));
        }

        private void CheckPhases(Cause cause)
        {
            if (def.phases == null) return;
            float f = Health01;
            for (int i = 0; i < def.phases.Length; i++)
            {
                if ((_phasesFired & (1 << i)) != 0 || f > def.phases[i].hpFraction) continue;
                _phasesFired |= 1 << i;
                if (!string.IsNullOrEmpty(def.phases[i].taunt)) sim.Taunt(def.phases[i].taunt);
                sim.log.Add($"{sim.time:0.0}s boss phase {i + 1} ({def.phases[i].hpFraction:0.00})");
                sim.RunActions(def.phases[i].actions, cause);
            }
        }

        private void Die(Hit hit)
        {
            if (!Alive) return;
            bool headshot = hit.kind == DamageKind.Arrow && hit.part == BodyPart.Head;
            _state = State.Dead; _downSince = sim.time; hp = 0f; _burning = 0f;
            _frozen = hit.kind == DamageKind.Frost || hit.arrow == ArrowType.Frost;
            Vector2 push = hit.dir.LengthSquared() > 1e-3f ? Vector2.Normalize(hit.dir) * Math.Clamp(hit.impulse > 0f ? hit.impulse : 6f, 3f, 18f) : new Vector2(0, 3f);
            if (hit.kind == DamageKind.Drown) push = Vector2.Zero;
            if (rag == null) Ragdoll(push + new Vector2(0, 2f));
            sim.OnActorDown(this, hit, headshot);
            if (info.deathBlast > 0f && !_frozen)
            {
                Cause c = hit.cause; float r = info.deathBlast;
                sim.NoteActivity(1.2f);
                sim.After(0.35f, () => sim.Explode(Position + new Vector2(0, 0.6f), r, c, info.machine ? DamageKind.Shock : DamageKind.Blast));
            }
        }

        // ------------------------------------------------------------------ ragdoll (single rigid body standing in for the jointed rig)
        public void KnockDown(Vector2 velocity)
        {
            if (!LastCause.IsPlayer) NoteCause(sim.aftershocks.Near(Sim.C(Position), sim.time));
            if (!Alive || rag != null || info.flying || _state == State.Caged) return;
            if (Bot.Verbose && Sim.TraceCollisions) sim.log.Add($"{sim.time:0.00}s {def.kind} knocked down v=({velocity.X:0.0},{velocity.Y:0.0}) lastCause {LastCause.shot} ground {(_ground?.UserData as SimPiece)?.def.skin ?? (_ground?.UserData as SimPiece)?.def.mat.ToString() ?? "-"} {(_ground?.UserData as SimPiece)?.CurrentCause(sim).shot}\n{Environment.StackTrace.Split('\n')[2]}");
            _state = State.Down; _downSince = sim.time; _restTime = 0f;
            Ragdoll(velocity);
        }

        private void Ragdoll(Vector2 velocity)
        {
            if (rag != null || _state == State.Caged && _cage != null) return;
            Vector2 inherit = _ground != null && _ground.IsEnabled ? _ground.LinearVelocity : Vector2.Zero;
            Vector2 start = Centre;
            float s = info.scale;
            var b = body;
            var bd = new BodyDef { BodyType = BodyType.DynamicBody, Position = start, LinearVelocity = inherit + velocity, AngularVelocity = sim.rng.Range(-2f, 2f), Bullet = true, LinearDamping = 0.05f, AngularDamping = _frozen ? 6f : 0.6f };
            sim.Defer(() =>
            {
                b.IsEnabled = false;
                rag = sim.world.CreateBody(bd);
                rag.UserData = this;
                var shape = new PolygonShape();
                if (info.rig == Rig.Quadruped) shape.SetAsBox(0.8f * s, 0.4f * s);
                else if (info.rig == Rig.Single) shape.SetAsBox(0.4f * s, 0.3f * s);
                else shape.SetAsBox(0.24f * s, 0.85f * s);
                var f = new Filter(); f.CategoryBits = Cat.Ragdoll; f.MaskBits = Cat.World | Cat.Piece;
                // Mass close to the jointed rig's total (sum of bone masses × scale²).
                float area = shape.Vertices[2].X * shape.Vertices[2].Y * 4f;
                float mass = (info.rig == Rig.Quadruped ? 16f : 7.5f) * s * s;
                rag.CreateFixture(new FixtureDef { Shape = shape, Density = mass / MathF.Max(0.05f, area), Friction = 0.7f, Filter = f, UserData = this });
            });
            if (_state != State.Dead) _state = State.Down;
        }


        public void RagdollHit(Fixture other, float speed, Vector2 rel, Vector2 point)
        {
            if (_state != State.Down) return;
            var piece = other.UserData as SimPiece;
            if (piece != null && piece.Has(PieceFlags.Hazard))
            {
                Damage(new Hit { amount = 999f, kind = DamageKind.Hazard, cause = Cause.Prefer(LastCause, piece.CurrentCause(sim)), point = point, dir = -Vector2.UnitY });
                return;
            }
            if (piece != null && piece.Dynamic)
            {
                float crush = Impact.CrushDamage(speed, piece.Mass, piece.Has(PieceFlags.Heavy));
                if (crush > 0f)
                {
                    var pc = piece.CurrentCause(sim);
                    Damage(new Hit { amount = crush, kind = DamageKind.Crush, cause = pc.IsPlayer ? pc.Next() : LastCause, point = point, dir = rel.LengthSquared() > 1e-4f ? -Vector2.Normalize(rel) : Vector2.UnitY });
                }
                return;
            }
            if (speed > Impact.FallSafeSpeed)
            {
                float dmg = (speed - Impact.FallSafeSpeed) * Impact.FallDamagePerSpeed;
                var c = LastCause;
                Damage(new Hit { amount = dmg, kind = DamageKind.Fall, cause = c.IsPlayer ? c.Next() : c, point = point, dir = -Vector2.UnitY });
            }
        }

        private void UpdateDown()
        {
            if (rag == null) return;
            if (rag.GetPosition().Y < -10f) { Damage(new Hit { amount = 999f, kind = DamageKind.Fall, cause = LastCause, point = rag.GetPosition(), dir = -Vector2.UnitY }); return; }
            bool still = rag.LinearVelocity.LengthSquared() < 0.3f && MathF.Abs(rag.AngularVelocity) < 0.7f;
            if (!still) { _restTime = 0f; return; }
            _restTime += Sim.Dt;
            if (_restTime > 0.9f && sim.time - _downSince > 1.4f) GetUp();
        }

        private void GetUp()
        {
            Vector2 p = rag.GetPosition();
            var hit = sim.RayFirst(p + new Vector2(0f, 0.6f), p - new Vector2(0f, 4f), Cat.World | Cat.Piece);
            if (hit == null) { _restTime = 0f; return; }
            var r = rag; var b = body; var at = new Vector2(p.X, hit.Value.point.Y);
            rag = null;
            sim.Defer(() => { sim.world.DestroyBody(r); b.SetTransform(at, 0f); b.IsEnabled = true; });
            _ground = null; _airTime = 0f;
            _state = _home == State.March ? State.March : State.Alarmed;
            _alarmed = true; _stateTime = 0f;
        }

        // ------------------------------------------------------------------ collisions while standing (Actor.OnCollisionEnter2D)
        public void StandingHit(Fixture other, Vector2 point)
        {
            if (!Alive || rag != null) return;
            if (!(other.UserData is SimPiece piece) || piece.body == null) return;
            if (piece.body == _ground || (def.on != null && piece.def.id == def.on)) return;
            if (_ground != null && _ground.BodyType == BodyType.KinematicBody && piece.body.BodyType == BodyType.KinematicBody) return;
            // A piece carrying on past us after a hit we survived touches no hitbox, not just the one it struck.
            if (sim.Ignoring(body, piece)) return;
            // BeginContact runs before the solver, so this is the speed the piece arrives at. Unity
            // reports contacts after solving, so the runtime reads it from Piece.StrikeVelocity (see Strike).
            Vector2 pv = piece.mover != null ? piece.mover.velocity : piece.body.LinearVelocity;
            HitBy(piece, pv, point);
        }

        public void StandingHitByMover(SimPiece piece, Vector2 velocity)
        {
            if (piece.body == _ground || (def.on != null && piece.def.id == def.on)) return;
            if (_ground != null && _ground.BodyType == BodyType.KinematicBody && piece.body.BodyType == BodyType.KinematicBody) return;
            HitBy(piece, velocity, Centre);
        }

        private void HitBy(SimPiece piece, Vector2 pv, Vector2 point)
        {
            if (Bot.Verbose && Sim.TraceCollisions) sim.log.Add($"{sim.time:0.00}s {def.kind} hit by {piece.def.skin ?? piece.def.mat.ToString()}@({piece.def.pos.x:0},{piece.def.pos.y:0}) pv=({pv.X:0.0},{pv.Y:0.0}) dyn={piece.Dynamic}");
            var pc = piece.CurrentCause(sim);
            Cause cause = pc.IsPlayer ? pc.Next() : LastCause;
            float speed = (pv - body.LinearVelocity).Length();
            if (piece.Has(PieceFlags.Hazard) && speed > 1.5f) { Damage(new Hit { amount = 999f, kind = DamageKind.Hazard, cause = cause, point = point, dir = Vector2.UnitY, impulse = 4f }); return; }
            if (piece.Has(PieceFlags.Electrified) && speed > 2f) { Damage(new Hit { amount = info.machine ? 45f : 20f, kind = DamageKind.Shock, cause = cause, point = point, dir = Vector2.UnitY }); if (!Alive) return; }
            if (pv.Length() < 2.2f) return;
            float crush = Impact.CrushDamage(pv.Length(), piece.Mass, piece.Has(PieceFlags.Heavy));
            if (crush <= 0f) return;
            Damage(new Hit { amount = crush, kind = DamageKind.Crush, cause = cause, point = point, dir = Vector2.Normalize(pv), impulse = MathF.Min(pv.Length(), 12f) });
            if (Alive && rag == null) sim.IgnorePair(body, piece, 1.5f);
        }
    }
}
