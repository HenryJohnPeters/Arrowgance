using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;
using Behaviour = ArrowDynamics.Core.Behaviour;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// A character in the level: target, guard, bystander, captive, beast or boss. Alive, it is a
    /// kinematic puppet with a tiny state machine; knocked off its feet or killed, its limbs become
    /// a jointed ragdoll and physics takes over.
    /// </summary>
    public sealed class Actor : MonoBehaviour, IDamageable, IActuatable
    {
        private enum State { Idle, Patrol, Sleep, Sit, March, Sentry, Busy, Alarmed, Caged, Freed, Down, Dead }

        public ActorDef def;
        public Level level;
        public ActorInfo Info { get; private set; }
        public ActorRig rig;
        public float hp, maxHp;

        private Rigidbody2D _rb;
        private readonly List<Collider2D> _hitboxes = new List<Collider2D>();
        private State _state, _homeState;
        private float _speed, _dir = -1f;
        private float _stateTime, _turnTimer;
        private float _marchDelay;
        private Rigidbody2D _ground;
        private Vector2 _groundLast;
        private float _airTime;
        private Piece _cage;
        private bool _barked;
        private Cause _lastCause;
        private float _lastCauseTime = -99f;
        private float _burning, _burnTick;
        private float _lastBigHit = -99f;
        private float _flash;
        private int _phasesFired;
        private Color _tint = Color.white;
        private bool _frozen;
        private GameObject _flame;
        private GameObject _marker;

        // Ragdoll.
        private Transform _ragRoot;
        private Rigidbody2D _ragTorso;
        private float _downSince, _peakImpact;
        private bool _ragdolled;

        public bool Alive => _state != State.Dead;
        public bool Freed { get; private set; }
        public bool Caged => _state == State.Caged;
        public bool IsHostile => def.role == ActorRole.Target || def.role == ActorRole.Guard || def.role == ActorRole.Boss;
        public Vector2 Position => _ragdolled && _ragTorso != null ? _ragTorso.position - Vector2.up * 0.4f : (Vector2)transform.position;
        public Vector2 Centre => Position + Vector2.up * (rig != null ? rig.height * Info.scale * 0.55f : 0.9f);
        public Cause LastCause => Time.time - _lastCauseTime < 8f ? _lastCause : Cause.None;
        /// <summary>Still visibly doing something the shot should wait for.</summary>
        public bool Busy => (_state == State.Down) || _burning > 0f || (_state == State.Dead && _ragTorso != null && Time.time - _downSince < 5f && _ragTorso.IsAwake() && _ragTorso.linearVelocity.sqrMagnitude > 0.7f);
        public float Health01 => maxHp > 0f ? Mathf.Clamp01(hp / maxHp) : 0f;

        // ------------------------------------------------------------------ construction
        public static Actor Create(ActorDef d, Level level, Transform parent)
        {
            var info = ActorCatalog.Get(d.kind);
            if (info == null) { Debug.LogWarning("[Actor] Unknown kind " + d.kind); return null; }
            var go = parent.Child("actor:" + d.kind);
            go.transform.position = d.pos.V3();
            go.layer = Layers.Actor;
            var a = go.AddComponent<Actor>();
            a.def = d;
            a.level = level;
            a.Info = info;
            a.hp = a.maxHp = d.hp > 0f ? d.hp : info.hp;
            a._speed = d.speed > 0f ? d.speed : info.speed;

            a._rb = go.AddComponent<Rigidbody2D>();
            a._rb.bodyType = RigidbodyType2D.Kinematic;
            a._rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            a._rb.useFullKinematicContacts = true;

            int order = Sort.Actor + (level.actors.Count % 10) * 12;
            a.rig = new ActorRig(go.transform, d.kind, info.rig, info.scale, order, d.shield);
            a.rig.Face(d.faceLeft);
            a._dir = d.faceLeft ? -1f : 1f;
            a.BuildHitboxes();

            switch (d.behaviour)
            {
                case Behaviour.Patrol: a._state = State.Patrol; break;
                case Behaviour.Sleep: a._state = State.Sleep; break;
                case Behaviour.Sit: a._state = State.Sit; break;
                case Behaviour.March: a._state = State.March; a._marchDelay = d.delay; a._dir = d.exitX >= d.pos.x ? 1f : -1f; a.rig.Face(a._dir < 0f); break;
                case Behaviour.Sentry: a._state = State.Sentry; break;
                case Behaviour.Busy: a._state = State.Busy; break;
                default: a._state = State.Idle; break;
            }
            a._homeState = a._state;

            var carrier = level.FindPiece(d.on);
            if (carrier != null && carrier.Has(PieceFlags.Cage))
            {
                a._cage = carrier;
                a._state = State.Caged;
                carrier.AddOccupant(a);
                go.transform.SetParent(carrier.transform, true);
                a._rb.simulated = false;
            }

            if (d.role == ActorRole.Target || d.role == ActorRole.Boss || d.role == ActorRole.Hostage)
            {
                // A small bobbing chevron so objectives read at a glance, even zoomed out.
                a._marker = go.transform.Child("marker");
                var sr = a._marker.AddComponent<SpriteRenderer>();
                sr.sprite = SpriteBank.Fx("target_marker", 64);
                sr.color = d.role == ActorRole.Hostage ? new Color(0.4f, 0.85f, 1f, 0.95f) : d.role == ActorRole.Boss ? new Color(1f, 0.3f, 0.75f, 0.95f) : new Color(1f, 0.3f, 0.25f, 0.95f);
                sr.sortingOrder = Sort.Fx + 2;
            }
            a.rig.Animate(a.PoseFor(), 0.016f, 0f);
            return a;
        }

        private void AddHitbox(BodyPart part, Vector2 size, Vector2 offset, bool circle, bool shield = false)
        {
            var go = transform.Child(shield ? "hit:shield" : "hit:" + part);
            go.layer = Layers.Actor;
            go.transform.localPosition = offset;
            Collider2D c;
            if (circle) { var cc = go.AddComponent<CircleCollider2D>(); cc.radius = size.x; c = cc; }
            else { var bc = go.AddComponent<BoxCollider2D>(); bc.size = size; c = bc; }
            var tag = go.AddComponent<ActorPart>();
            tag.actor = this; tag.part = part; tag.shield = shield;
            _hitboxes.Add(c);
        }

        /// <summary>Clearance between an actor's feet and its ground (more than two contact skins).</summary>
        public const float FootGap = 0.04f;

        private void BuildHitboxes()
        {
            float s = Info.scale;
            // Feet stop FootGap short of the ground: a kinematic body that touches the dynamic
            // platform it stands on shoves it down every step, and the ground-follow keeps it pushing.
            if (Info.rig == Rig.Humanoid)
            {
                AddHitbox(BodyPart.Limb, new Vector2(0.42f * s, 0.78f * s - FootGap), new Vector2(0f, 0.39f * s + FootGap * 0.5f), false);
                AddHitbox(BodyPart.Torso, new Vector2(0.5f * s, 0.56f * s), new Vector2(0f, 1.05f * s), false);
                AddHitbox(BodyPart.Head, new Vector2(0.27f * s, 0f), new Vector2(0f, 1.55f * s), true);
                if (def.shield) AddHitbox(BodyPart.Torso, new Vector2(0.16f * s, 1.15f * s), new Vector2((def.faceLeft ? -1f : 1f) * 0.46f * s, 1.1f * s), false, true);
            }
            else if (Info.rig == Rig.Quadruped)
            {
                float f = def.faceLeft ? -1f : 1f;
                AddHitbox(BodyPart.Limb, new Vector2(1.2f * s, 0.55f * s - FootGap), new Vector2(0f, 0.28f * s + FootGap * 0.5f), false);
                AddHitbox(BodyPart.Torso, new Vector2(1.4f * s, 0.6f * s), new Vector2(0f, 0.8f * s), false);
                AddHitbox(BodyPart.Head, new Vector2(0.3f * s, 0f), new Vector2(f * 0.95f * s, 0.95f * s), true);
            }
            else
            {
                AddHitbox(BodyPart.Torso, new Vector2(0.5f * s, 0f), Vector2.zero, true);
            }
        }

        public bool IsArmoured(BodyPart part) => part == BodyPart.Head ? Info.helmet : part == BodyPart.Torso && Info.armour;

        /// <summary>The limb an arrow embedded at this point should ride on.</summary>
        public Transform PartNear(Vector2 point)
        {
            Transform best = rig.torso.t;
            float bestD = float.MaxValue;
            foreach (var b in rig.bones)
            {
                if (b.colliderSize == Vector2.zero) continue;
                float d = ((Vector2)b.t.position - point).sqrMagnitude;
                if (d < bestD) { bestD = d; best = b.t; }
            }
            return best;
        }

        // ------------------------------------------------------------------ behaviour
        private Pose PoseFor()
        {
            switch (_state)
            {
                case State.Patrol: return Pose.Walk;
                case State.March: return _marchDelay > 0f ? Pose.Idle : (_alarmed ? Pose.Run : Pose.Walk);
                case State.Sleep: return Pose.Sleep;
                case State.Sit: return Pose.Sit;
                case State.Sentry: return Pose.Sentry;
                case State.Busy: return Pose.Busy;
                case State.Alarmed: return def.role == ActorRole.Civilian || Riding ? Pose.Cower : (_burning > 0f ? Pose.Panic : Pose.Run);
                case State.Freed: return _stateTime < 0.9f ? Pose.Cheer : Pose.Run;
                default: return Pose.Idle;
            }
        }

        private bool _alarmed;

        /// <summary>Something alarming happened nearby.</summary>
        public void Alert(Vector2 from)
        {
            if (!Alive || _state == State.Caged || _state == State.Down || _state == State.Freed || _alarmed) return;
            if (_state == State.Sleep && Vector2.Distance(from, Position) > 4f) return;
            _alarmed = true;
            if (!_barked && (def.bark != null || (Info.barks.Length > 0 && Random.value < 0.4f)))
            {
                _barked = true;
                level.Bark(this, def.bark ?? Info.barks[Random.Range(0, Info.barks.Length)]);
            }
            if (Game.Cam.IsVisible(Position, 2f)) Game.Audio.PlayAt(Info.rig == Rig.Quadruped ? Sfx.BeastRoar : Sfx.Alarm, Position, 0.5f);
            if (_state == State.March) { _marchDelay = 0f; return; }
            if (_state == State.Patrol) return; // patrols keep their beat, only faster
            if (Info.flying) return;
            _state = State.Alarmed;
            _stateTime = 0f;
            _turnTimer = Random.Range(0.4f, 1.2f);
            _dir = Position.x >= from.x ? 1f : -1f;
        }

        private void FixedUpdate()
        {
            if (!Alive || _ragdolled || _state == State.Caged) return;
            float dt = Time.fixedDeltaTime;
            Vector2 pos = _rb.position;
            float move = 0f;

            switch (_state)
            {
                case State.Patrol:
                    move = _speed * (_alarmed ? 1.6f : 1f);
                    if (pos.x <= def.patrolMin) _dir = 1f; else if (pos.x >= def.patrolMax) _dir = -1f;
                    break;
                case State.March:
                    if (_marchDelay > 0f) { _marchDelay -= dt; break; }
                    move = _speed * (_alarmed ? 1.8f : 1f);
                    _dir = def.exitX >= pos.x ? 1f : -1f;
                    if (Mathf.Abs(pos.x - def.exitX) < 0.6f) { Escape(); return; }
                    break;
                case State.Alarmed:
                    if (def.role == ActorRole.Civilian) break; // cowers on the spot
                    if (Riding) break;                         // holds on: pacing a moving roof walks off the front of it
                    move = _speed * 1.7f;
                    _turnTimer -= dt;
                    if (_turnTimer <= 0f) { _turnTimer = Random.Range(0.5f, 1.6f); _dir = -_dir; }
                    break;
                case State.Freed:
                    if (_stateTime > 0.9f) { move = 3.4f; _dir = -1f; }
                    if (pos.x < -4f || pos.x < level.ArcherFeet.x - 6f) { gameObject.SetActive(false); return; }
                    break;
            }

            if (Info.flying)
            {
                pos.x += _dir * move * dt;
                _rb.MovePosition(pos);
                rig.Face(_dir < 0f);
                return;
            }

            // Ride whatever we are standing on.
            if (_ground != null)
            {
                Vector2 gp = _ground.position;
                pos += gp - _groundLast;
                _groundLast = gp;
            }

            if (move > 0f)
            {
                // Walls and ledges turn us round rather than walking into them or off them.
                Vector2 probe = pos + new Vector2(0f, 0.5f * Info.scale);
                var wall = Physics2D.Raycast(probe, new Vector2(_dir, 0f), 0.6f * Info.scale + 0.2f, Layers.WorldMask);
                // Two probes 0.4 m apart, so a seam (a trapdoor's gap, a rope bridge's end) isn't a cliff.
                bool ledge = !GroundBelow(pos + new Vector2(_dir * 0.7f, 0.6f), 2.2f)
                          && !GroundBelow(pos + new Vector2(_dir * 0.3f, 0.6f), 2.2f);
                // Patrols turn at props too, rather than bulldozing barrels and walking into live
                // power cells. Marchers and the freed keep going: their route is the objective.
                bool roaming = _state != State.March && _state != State.Freed;
                bool prop = false, harm = false;
                // Look as far ahead as the body reaches (a hound's head is well forward) at knee and chest height.
                float reach = (Info.rig == Rig.Quadruped ? 1.3f : 0.6f) * Info.scale + 0.2f;
                foreach (float h in PropProbeHeights)
                {
                    int n = Physics2D.Raycast(pos + new Vector2(0f, h * Info.scale), new Vector2(_dir, 0f), PropFilter, PropHits, reach);
                    for (int i = 0; i < n; i++)
                    {
                        if (PropHits[i].rigidbody == _ground && PropHits[i].rigidbody != null) continue;
                        prop = true;
                        var hp = PropHits[i].collider.GetComponentInParent<Piece>();
                        if (hp != null && (hp.Has(PieceFlags.Hazard) || hp.Has(PieceFlags.Electrified))) harm = true;
                    }
                }
                if (!roaming) prop = false;
                // Fire and lava ahead are a wall to anyone with sense (already in them, keep going to get out).
                var feet = level.SampleZones(pos + new Vector2(0f, 0.5f));
                var ahead = level.SampleZones(pos + new Vector2(_dir * (0.6f * Info.scale + 0.3f), 0.5f));
                bool burns = (ahead.fire || ahead.lava) && !(feet.fire || feet.lava);
                if (wall.collider != null || prop || ((ledge || burns) && roaming))
                {
                    _dir = -_dir;
                    if (_state == State.Patrol) { if (_dir > 0f) def.patrolMin = pos.x; else def.patrolMax = pos.x; }
                }
                // Marchers and the freed keep to their route, but nobody walks off a cliff or onto spikes
                // on purpose: with the bridge gone, or the portcullis down, they wait.
                else if (ledge || harm || burns) { }
                else pos.x += _dir * move * dt * TerrainSpeed(pos);
                rig.Face(_dir < 0f);
            }

            // Stay on the ground; if it has gone, fall.
            if (Footing(pos, out var hit))
            {
                pos.y = Mathf.MoveTowards(pos.y, hit.point.y, 6f * dt);
                _airTime = 0f;
                var grb = hit.rigidbody;
                if (grb != _ground) { _ground = grb; if (grb != null) _groundLast = grb.position; }
                // Ground the player set moving (a tipped plank, a dropped bridge) carries the shot to
                // whoever is still standing on it, wherever they end up.
                if (grb != null && grb.bodyType == RigidbodyType2D.Dynamic && grb.linearVelocity.sqrMagnitude > 0.25f && grb.TryGetComponent<Piece>(out var gpc) && gpc.CurrentCause.IsPlayer)
                    NoteCause(gpc.CurrentCause.Next());
                // Standing on something that is itself tumbling is as good as falling.
                if (grb != null && grb.bodyType == RigidbodyType2D.Dynamic && (grb.linearVelocity.sqrMagnitude > 9f || Mathf.Abs(grb.angularVelocity) > 120f) && Impact.Upends(grb.mass, Info.scale))
                {
                    var p = grb.GetComponent<Piece>();
                    NoteCause(p != null ? p.CurrentCause : Cause.None);
                    KnockDown(grb.linearVelocity);
                    return;
                }
            }
            else
            {
                _airTime += dt;
                if (_airTime > 0.12f)
                {
                    // Thrown from whatever it stood on: that is how it fell, and whoever upset it gets the credit.
                    var gp = _ground != null ? _ground.GetComponent<Piece>() : null;
                    if (gp != null) NoteCause(gp.CurrentCause);
                    KnockDown(_ground != null ? _ground.linearVelocity : Vector2.zero); return;
                }
            }
            _rb.MovePosition(pos);
        }

        private static readonly RaycastHit2D[] PropHits = new RaycastHit2D[4];

        // Ground is solid. Ghost props (a campfire, a wall torch, the hare on a dog track) are triggers, and queries
        // see triggers: standing on them, guards walked over campfires and two greyhounds rode the hare round the
        // track, half a metre up, clean over the live puddle meant for them.
        private static readonly ContactFilter2D GroundFilter = new ContactFilter2D { useLayerMask = true, layerMask = Layers.GroundMask, useTriggers = false };
        private static readonly RaycastHit2D[] GroundHits = new RaycastHit2D[8];

        private static RaycastHit2D GroundBelow(Vector2 from, float distance)
        {
            int n = Physics2D.Raycast(from, Vector2.down, GroundFilter, GroundHits, distance);
            RaycastHit2D best = default;
            for (int i = 0; i < n; i++) if (best.collider == null || GroundHits[i].distance < best.distance) best = GroundHits[i];
            return best;
        }
        private static readonly float[] PropProbeHeights = { 0.3f, 0.8f };
        private static readonly ContactFilter2D PropFilter = new ContactFilter2D { useLayerMask = true, layerMask = Layers.PieceMask, useTriggers = false };

        private float TerrainSpeed(Vector2 pos)
        {
            var s = level.SampleZones(pos + Vector2.up * 0.3f);
            return s.tar ? 0.1f : 1f;
        }

        private void Update()
        {
            if (!Alive) { UpdateDead(); return; }
            float dt = Time.deltaTime;
            _stateTime += dt;

            if (_flash > 0f)
            {
                _flash -= dt * 5f;
                rig.Tint(Color.Lerp(_tint, Color.white, Mathf.Clamp01(_flash)));
            }
            if (_marker != null)
            {
                float top = rig.height * Info.scale + 0.7f;
                _marker.transform.localPosition = new Vector3(0f, top + Mathf.Sin(Time.time * 4f) * 0.12f, 0f);
                _marker.transform.rotation = Quaternion.identity;
            }

            if (_burning > 0f)
            {
                _burning -= dt;
                _burnTick -= dt;
                if (_burnTick <= 0f)
                {
                    _burnTick = 0.25f;
                    Damage(new Hit { amount = Info.machine ? 0.8f : 2.4f, kind = DamageKind.Fire, cause = LastCause, point = Centre, dir = Vector2.up });
                    if (!Alive) return;
                }
                if (_burning <= 0f) Extinguish();
            }

            if (_state == State.Down) { UpdateDown(); return; }
            if (_ragdolled) return;
            float speed = 0f;
            if (_state == State.Patrol || (_state == State.March && _marchDelay <= 0f) || (_state == State.Alarmed && def.role != ActorRole.Civilian) || (_state == State.Freed && _stateTime > 0.9f)) speed = _speed * (_alarmed ? 1.6f : 1f);
            rig.Animate(PoseFor(), dt, speed);
        }

        private void Escape()
        {
            level.OnActorEscaped(this);
            _state = State.Dead;
            gameObject.SetActive(false);
        }

        // ------------------------------------------------------------------ captives
        public void ReleaseFromCage(Vector2 from)
        {
            if (_state != State.Caged) return;
            transform.SetParent(level.transform.Find("Actors"), true);
            transform.rotation = Quaternion.identity;
            transform.localScale = Vector3.one;
            // Set them down on whatever is below.
            Vector2 p = transform.position;
            var hit = Physics2D.Raycast(p + Vector2.up * 0.5f, Vector2.down, 30f, Layers.WorldMask);
            if (hit.collider != null) p.y = hit.point.y;
            transform.position = p;
            _rb.simulated = true;
            _rb.position = p;
            _cage = null;
            if (def.role == ActorRole.Hostage) { SetFree(); return; }
            // Anything else let out of a cage (a lion, say) is loose, angry and still fair game.
            _state = _homeState == State.Caged ? State.Alarmed : _homeState;
            _alarmed = true;
            _stateTime = 0f;
            Game.Audio.PlayAt(Info.rig == Rig.Quadruped ? Sfx.BeastRoar : Sfx.Alarm, Position, 0.9f);
        }

        public void SetFree()
        {
            if (Freed || !Alive) return;
            Freed = true;
            _state = State.Freed;
            _stateTime = 0f;
            if (_marker != null) _marker.SetActive(false);
            foreach (var c in _hitboxes) c.enabled = false; // out of harm's way from here on
            level.OnCaptiveFreed(this);
        }

        /// <summary>What the actor is standing on, if it is a body.</summary>
        public Rigidbody2D Ground => _ground;
        /// <summary>Standing on the vehicle it was placed on (a car, a cart, a lift).</summary>
        private bool Riding => def.on != null && _ground != null && _ground.TryGetComponent<Piece>(out var gp) && gp.def.id == def.on;

        /// <summary>Something the player did will be how this actor dies, if it dies soon.</summary>
        public void Credit(Cause c) => NoteCause(c);

        // ------------------------------------------------------------------ damage
        private void NoteCause(Cause c)
        {
            if (!c.IsPlayer) return;
            _lastCause = c;
            _lastCauseTime = Time.time;
        }

        public void Extinguish()
        {
            _burning = 0f;
            if (_flame != null) { Destroy(_flame); _flame = null; }
        }

        public void Damage(Hit hit)
        {
            if (!Alive || Freed) return;
            if (_state == State.Caged && hit.kind != DamageKind.Fire && hit.kind != DamageKind.Drown) return; // the cage takes it
            NoteCause(hit.cause);
            if (!hit.cause.IsPlayer) hit.cause = LastCause;
            if (!hit.cause.IsPlayer && level != null) hit.cause = level.aftershocks.Near(Position.C(), Time.time);
            float amount = hit.amount;

            switch (hit.kind)
            {
                case DamageKind.Fire:
                    if (Info.machine) amount *= 0.3f;
                    if (_burning <= 0f && amount > 0f && hit.amount < 500f)
                    {
                        _burning = 4f; _burnTick = 0.25f;
                        if (_flame == null && rig.torso != null) _flame = Flame.Attach(rig.torso.t, new Vector2(0f, 0.3f), 0.8f, null);
                        Alert(Position - Vector2.right * _dir);
                    }
                    break;
                case DamageKind.Crush:
                    if (Info.armour) amount *= 0.7f;
                    break;
                case DamageKind.Frost:
                    if (maxHp <= 45f) amount = 999f;
                    break;
            }

            // Bosses shrug off any single catastrophe: each big hit takes at most a third of their health.
            if (def.role == ActorRole.Boss && hit.kind != DamageKind.Arrow)
            {
                if (amount > maxHp * 0.12f)
                {
                    if (Time.time - _lastBigHit < 1f) return;
                    _lastBigHit = Time.time;
                    amount = Mathf.Min(amount, maxHp * 0.35f);
                }
            }

            if (amount <= 0f && hit.impulse <= 0f) return;
            hp -= amount;
            _flash = 1f;

            if (hp <= 0f) { Die(hit); return; }

            if (amount > 0.5f)
            {
                Alert(hit.point - hit.dir);
                if (hit.kind == DamageKind.Arrow) Game.Audio.PlayAt(IsArmoured(hit.part) ? Sfx.Clang : Sfx.ImpactFlesh, hit.point, 0.7f);
            }
            CheckPhases(hit.cause);

            // A hard shove takes ordinary people off their feet.
            if (def.role != ActorRole.Boss && !Info.flying && (hit.kind == DamageKind.Blast || hit.kind == DamageKind.Crush) && hit.impulse > Impact.KnockdownImpulse(Info.scale))
                KnockDown(hit.dir.normalized * Mathf.Min(hit.impulse, 16f));
        }

        private void CheckPhases(Cause cause)
        {
            if (def.phases == null) return;
            float f = Health01;
            for (int i = 0; i < def.phases.Length; i++)
            {
                if ((_phasesFired & (1 << i)) != 0 || f > def.phases[i].hpFraction) continue;
                _phasesFired |= 1 << i;
                if (!string.IsNullOrEmpty(def.phases[i].taunt)) level.Taunt(def.phases[i].taunt);
                level.RunActions(def.phases[i].actions, cause);
                Game.Audio.PlayAt(Info.machine ? Sfx.RobotDeath : Sfx.BeastRoar, Position, 0.8f, 0.7f);
                Game.Cam.Shake(0.5f, Position);
                if (def.role == ActorRole.Boss && Game.Session != null && Game.Session.Director != null) Game.Session.Director.Beat(this);
            }
        }

        private void Die(Hit hit)
        {
            if (!Alive) return;
            bool headshot = hit.kind == DamageKind.Arrow && hit.part == BodyPart.Head;
            _state = State.Dead;
            _downSince = Time.time;
            hp = 0f;
            if (_marker != null) _marker.SetActive(false);
            Extinguish();

            _frozen = hit.kind == DamageKind.Frost || hit.arrow == ArrowType.Frost;
            if (_frozen) { _tint = new Color(0.6f, 0.85f, 1f); Game.Fx.Play(FxType.FrostBurst, Centre, 1f); Game.Audio.PlayAt(Sfx.Freeze, Position, 0.8f); }
            else if (hit.kind == DamageKind.Fire) _tint = new Color(0.35f, 0.3f, 0.28f);
            rig.Tint(_tint);

            Sfx voice = Info.machine ? Sfx.RobotDeath : Info.rig == Rig.Quadruped ? Sfx.BeastDeath : (Info.scale > 1.15f ? Sfx.GruntHeavy : Sfx.Grunt);
            Game.Audio.PlayAt(voice, Position, 0.9f, Mathf.Lerp(1.15f, 0.85f, Mathf.InverseLerp(0.9f, 1.4f, Info.scale)));
            Game.Fx.Play(Info.machine ? FxType.Sparks : FxType.Puff, Centre, 1.2f, Vector2.up, new Color(1f, 0.9f, 0.5f));

            Vector2 push = hit.dir.sqrMagnitude > 0.001f ? hit.dir.normalized * Mathf.Clamp(hit.impulse > 0f ? hit.impulse : 6f, 3f, 18f) : Vector2.up * 3f;
            if (hit.kind == DamageKind.Drown) { Game.Fx.Play(FxType.Splash, Position, 1.5f); push = Vector2.zero; }
            if (!_ragdolled) Ragdoll(push + Vector2.up * 2f, hit.point);
            else if (_ragTorso != null) _ragTorso.AddForceAtPosition(push * _ragTorso.mass, hit.point, ForceMode2D.Impulse);

            level.OnActorDown(this, hit, headshot);

            if (Info.deathBlast > 0f && !_frozen)
            {
                Cause c = hit.cause;
                float r = Info.deathBlast;
                level.NoteActivity(1.2f);
                Runner.After(0.35f, () => { if (this != null && level != null && level.Ready) Explosion.Do(level, Position + Vector2.up * 0.6f, r, c, Info.machine ? DamageKind.Shock : DamageKind.Blast); }, false);
            }
        }

        // ------------------------------------------------------------------ ragdoll
        /// <summary>Off their feet but not necessarily dead: falls, heavy shoves, collapsing floors.</summary>
        /// <summary>
        /// Ground under the body. Normally straight down from the middle; but where both feet find
        /// ground well above that (a bridge's end gap, a trapdoor's edge) the body spans the seam
        /// and stands on the feet. One foot on something higher is a step, not a seam.
        /// </summary>
        private bool Footing(Vector2 pos, out RaycastHit2D hit)
        {
            hit = Down(pos + new Vector2(0f, 0.9f));
            bool mid = hit.collider != null && hit.point.y > pos.y - 1.1f;
            float foot = 0.25f * Info.scale;
            var l = Down(pos + new Vector2(-foot, 0.9f));
            var r = Down(pos + new Vector2(foot, 0.9f));
            float floor = mid ? hit.point.y + 0.3f : pos.y - 1.1f;
            if (l.collider != null && r.collider != null && l.point.y > floor && r.point.y > floor)
            {
                hit = l.point.y >= r.point.y ? l : r;
                return true;
            }
            return mid;
        }

        /// <summary>
        /// First ground straight down. A rider stays on its own vehicle: another one passing in the
        /// same lane is not somewhere to stand, or it would carry the rider off with it.
        /// </summary>
        private RaycastHit2D Down(Vector2 from)
        {
            var vehicle = def.on != null && level != null ? level.FindPiece(def.on) : null;
            if (vehicle == null || vehicle.destroyed || vehicle.mover == null)
                return GroundBelow(from, 2.4f);
            foreach (var h in Physics2D.RaycastAll(from, Vector2.down, 2.4f, Layers.GroundMask))
            {
                if (h.collider.isTrigger) continue;
                var p = h.collider.GetComponentInParent<Piece>();
                if (p != null && p != vehicle && p.mover != null) continue;
                return h;
            }
            return default;
        }

        public void KnockDown(Vector2 velocity)
        {
            // Knocked off its feet just after, and right beside, something the player did: that is why.
            if (!LastCause.IsPlayer && level != null) NoteCause(level.aftershocks.Near(Position.C(), Time.time));
            if (!Alive || _ragdolled || Info.flying || _state == State.Caged) return;
            _state = State.Down;
            _downSince = Time.time;
            _peakImpact = 0f;
            Ragdoll(velocity, Centre);
        }

        private void Ragdoll(Vector2 velocity, Vector2 at)
        {
            _ragdolled = true;
            _rb.simulated = false;
            foreach (var c in _hitboxes) c.enabled = false;
            Vector2 inherit = _ground != null ? _ground.linearVelocity : Vector2.zero;

            _ragRoot = level.transform.Find("Dynamic").Child("ragdoll:" + def.kind).transform;
            var bodies = new Dictionary<Transform, Rigidbody2D>();
            float s = Info.scale;

            // Detach every bone, keeping its world pose, then give each one a body.
            foreach (var b in rig.bones) if (b.colliderSize != Vector2.zero) b.t.SetParent(_ragRoot, true);
            foreach (var b in rig.bones)
            {
                if (b.colliderSize == Vector2.zero) continue;
                var go = b.t.gameObject;
                go.layer = Layers.Ragdoll;
                var rb = go.AddComponent<Rigidbody2D>();
                rb.mass = Mathf.Max(0.2f, b.mass * s * s);
                rb.linearDamping = 0.05f;
                rb.angularDamping = _frozen ? 6f : 0.6f;
                rb.collisionDetectionMode = b.isTorso ? CollisionDetectionMode2D.Continuous : CollisionDetectionMode2D.Discrete;
                rb.interpolation = RigidbodyInterpolation2D.Interpolate;
                var box = go.AddComponent<BoxCollider2D>();
                box.size = b.colliderSize;
                box.offset = b.colliderOffset;
                rb.linearVelocity = inherit + velocity * (b.isTorso ? 1f : 0.8f) + Random.insideUnitCircle * 0.6f;
                rb.angularVelocity = Random.Range(-140f, 140f);
                bodies[b.t] = rb;
                if (b.isTorso)
                {
                    _ragTorso = rb;
                    var relay = go.AddComponent<RagdollRelay>();
                    relay.actor = this;
                }
            }
            foreach (var b in rig.bones)
            {
                if (b.colliderSize == Vector2.zero || b.isTorso) continue;
                // Joint to the nearest ancestor that has a body (the bone's original parent chain).
                Transform p = b.parent;
                Rigidbody2D parentBody = null;
                while (p != null && !bodies.TryGetValue(p, out parentBody)) p = p == rig.body ? rig.torso.t : p.parent;
                if (parentBody == null) continue;
                var joint = b.t.gameObject.AddComponent<HingeJoint2D>();
                joint.connectedBody = parentBody;
                joint.autoConfigureConnectedAnchor = false;
                joint.anchor = Vector2.zero;
                joint.connectedAnchor = parentBody.transform.InverseTransformPoint(b.t.position);
                joint.enableCollision = false;
                if (b.limit > 0f || _frozen)
                {
                    float lim = _frozen ? 4f : b.limit;
                    joint.limits = new JointAngleLimits2D { min = -lim, max = lim };
                    joint.useLimits = true;
                }
            }
            if (_ragTorso != null && velocity.sqrMagnitude > 0.01f) _ragTorso.AddForceAtPosition(velocity * _ragTorso.mass * 0.5f, at, ForceMode2D.Impulse);
        }

        /// <summary>Collision report from the ragdoll's torso.</summary>
        internal void RagdollHit(Collision2D c)
        {
            // How the other body came at us. Read the blow, not the rebound: see Strike.
            Vector2 rel = Strike.Relative(c);
            float speed = rel.magnitude;
            Vector2 dir = speed > 0.01f ? rel / speed : Vector2.down;
            var piece = c.collider.GetComponentInParent<Piece>();
            if (speed > 4f && Time.time - _lastThud > 0.2f)
            {
                _lastThud = Time.time;
                Game.Audio.PlayAt(Sfx.Thud, c.GetContact(0).point, Mathf.Clamp01(speed / 14f) * 0.6f, 1.3f);
                if (speed > 7f) Game.Fx.Play(FxType.Dust, c.GetContact(0).point, 1f);
            }
            if (_state != State.Down) return;
            _peakImpact = Mathf.Max(_peakImpact, speed);

            if (piece != null && piece.Has(PieceFlags.Hazard))
            {
                Damage(new Hit { amount = 999f, kind = DamageKind.Hazard, cause = Cause.Prefer(LastCause, piece.CurrentCause), point = c.GetContact(0).point, dir = Vector2.down });
                return;
            }
            if (piece != null && piece.rb != null && piece.rb.bodyType == RigidbodyType2D.Dynamic)
            {
                float crush = Impact.CrushDamage(speed, piece.Mass, piece.Has(PieceFlags.Heavy));
                if (crush > 0f)
                {
                    Cause pc = piece.CurrentCause;
                    Damage(new Hit { amount = crush, kind = DamageKind.Crush, cause = pc.IsPlayer ? pc.Next() : LastCause, point = c.GetContact(0).point, dir = dir });
                }
                return;
            }
            if (speed > Impact.FallSafeSpeed)
            {
                float dmg = (speed - Impact.FallSafeSpeed) * Impact.FallDamagePerSpeed;
                Cause cause = LastCause;
                Damage(new Hit { amount = dmg, kind = DamageKind.Fall, cause = cause.IsPlayer ? cause.Next() : cause, point = c.GetContact(0).point, dir = Vector2.down });
            }
        }

        private float _lastThud;

        private void UpdateDown()
        {
            if (_ragTorso == null) return;
            if (_ragTorso.position.y < -10f) { Damage(new Hit { amount = 999f, kind = DamageKind.Fall, cause = LastCause, point = _ragTorso.position, dir = Vector2.down }); return; }
            // Once they have come to rest, survivors pick themselves up.
            bool still = _ragTorso.linearVelocity.sqrMagnitude < 0.3f && Mathf.Abs(_ragTorso.angularVelocity) < 40f;
            if (!still) { _restTime = 0f; return; }
            _restTime += Time.deltaTime;
            if (_restTime > 0.9f && Time.time - _downSince > 1.4f) GetUp();
        }

        private float _restTime;

        private void GetUp()
        {
            Vector2 p = _ragTorso.position;
            var hit = GroundBelow(p + Vector2.up * 0.6f, 4f);
            if (hit.collider == null) { _restTime = 0f; return; }

            foreach (var b in rig.bones)
            {
                if (b.colliderSize == Vector2.zero) continue;
                foreach (var j in b.t.GetComponents<Joint2D>()) Destroy(j);
                var col = b.t.GetComponent<BoxCollider2D>(); if (col != null) Destroy(col);
                var relay = b.t.GetComponent<RagdollRelay>(); if (relay != null) Destroy(relay);
                var rb = b.t.GetComponent<Rigidbody2D>(); if (rb != null) Destroy(rb);
                b.t.gameObject.layer = Layers.Actor;
            }
            transform.position = new Vector3(p.x, hit.point.y, 0f);
            _rb.position = transform.position;
            rig.Rebind();
            rig.Face(_dir < 0f);
            if (_ragRoot != null) Destroy(_ragRoot.gameObject);
            _ragRoot = null; _ragTorso = null;
            _ragdolled = false;
            _rb.simulated = true;
            foreach (var c in _hitboxes) c.enabled = true;
            _ground = null; _airTime = 0f;
            _state = _homeState == State.March ? State.March : State.Alarmed;
            _alarmed = true;
            _stateTime = 0f;
        }

        private void UpdateDead()
        {
            if (_ragTorso != null && _ragTorso.position.y < -14f && _ragRoot != null) _ragRoot.gameObject.SetActive(false);
        }

        // ------------------------------------------------------------------ collisions while standing
        private void OnCollisionEnter2D(Collision2D c)
        {
            if (!Alive || _ragdolled) return;
            var piece = c.collider.GetComponentInParent<Piece>();
            if (piece == null || piece.rb == null) return;
            // Whatever we are standing on or riding is not attacking us.
            if (piece.rb == _ground || (def.on != null && piece.def.id == def.on)) return;
            // Riding a vehicle on rails: other vehicles pass in their own lane, as they do on screen.
            if (_ground != null && _ground.bodyType == RigidbodyType2D.Kinematic && piece.rb.bodyType == RigidbodyType2D.Kinematic) return;
            Vector2 rel = Strike.Relative(c);
            float speed = rel.magnitude;
            Vector2 point = c.contactCount > 0 ? c.GetContact(0).point : (Vector2)Centre;
            Cause pc = piece.CurrentCause;
            Cause cause = pc.IsPlayer ? pc.Next() : LastCause;

            if (piece.Has(PieceFlags.Hazard) && speed > 1.5f)
            {
                Damage(new Hit { amount = 999f, kind = DamageKind.Hazard, cause = cause, point = point, dir = rel.normalized, impulse = 4f });
                return;
            }
            if (piece.Has(PieceFlags.Electrified) && speed > 2f)
            {
                Damage(new Hit { amount = Info.machine ? 45f : 20f, kind = DamageKind.Shock, cause = cause, point = point, dir = Vector2.up });
                if (!Alive) return;
            }
            // Only things coming at us count: brushing past a resting crate is not an attack. We are
            // kinematic, so the solver has already stopped the piece dead against us by now: judge
            // it by the speed it arrived at, not what is left of it.
            Vector2 pv = piece.StrikeVelocity;
            if (pv.magnitude < 2.2f) return;
            float crush = Impact.CrushDamage(pv.magnitude, piece.Mass, piece.Has(PieceFlags.Heavy));
            if (crush <= 0f) return;
            Damage(new Hit { amount = crush, kind = DamageKind.Crush, cause = cause, point = point, dir = pv.normalized, impulse = Mathf.Min(pv.magnitude, 12f) });

            // Survivors let the object carry on past rather than balancing it on their head.
            if (Alive && !_ragdolled && piece.col != null)
            {
                foreach (var h in _hitboxes) Physics2D.IgnoreCollision(h, piece.col, true);
                var pcol = piece.col;
                Runner.After(1.5f, () => { if (this != null && pcol != null) foreach (var h in _hitboxes) if (h != null) Physics2D.IgnoreCollision(h, pcol, false); }, false);
            }
        }

        public void Actuate(Verb verb, Cause cause)
        {
            if (verb == Verb.Alert) { if (_state == State.Sleep) _state = State.Idle; Alert(Position + Vector2.right); }
            else if (verb == Verb.Release && _state == State.Caged) ReleaseFromCage(Position);
        }
    }

    /// <summary>Forwards a ragdoll torso's collisions to its actor.</summary>
    public sealed class RagdollRelay : MonoBehaviour
    {
        public Actor actor;
        private Rigidbody2D _rb;

        /// <summary>The torso's velocity going into the physics step just taken (see <see cref="Strike"/>).</summary>
        public Vector2 StepVelocity { get; private set; }

        private void FixedUpdate()
        {
            if (_rb == null) _rb = GetComponent<Rigidbody2D>();
            if (_rb != null) StepVelocity = _rb.linearVelocity;
        }

        private void OnCollisionEnter2D(Collision2D c) { if (actor != null && c.contactCount > 0) actor.RagdollHit(c); }
    }
}
