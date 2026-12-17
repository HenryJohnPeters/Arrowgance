using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// A rope or chain. Physically it is a single max-distance joint (rock solid, however heavy
    /// the load); visually a sagging line; and to an arrow it is a line segment that can be cut.
    /// </summary>
    public sealed class Rope : MonoBehaviour, IActuatable
    {
        public RopeDef def;
        public Level level;
        public Piece a, b;
        public bool cut;

        private Rigidbody2D _ra, _rb;
        private Vector2 _localA, _localB;
        private DistanceJoint2D _joint;
        private LineRenderer _line;
        private float _length;
        private float _burn;
        private float _cutTime;
        private Vector2 _cutPoint;
        private LineRenderer _stub;
        private const int Points = 10;
        private Vector2 _drawnA = new Vector2(float.NaN, float.NaN), _drawnB;

        public Vector2 EndA => _ra != null ? (Vector2)_ra.transform.TransformPoint(_localA) : (a != null ? (Vector2)a.transform.TransformPoint(_localA) : _localA);
        public Vector2 EndB => _rb != null ? (Vector2)_rb.transform.TransformPoint(_localB) : (b != null ? (Vector2)b.transform.TransformPoint(_localB) : _localB);

        public static Rope Create(RopeDef d, Level level, Transform parent)
        {
            var go = parent.Child("rope:" + d.id);
            var r = go.AddComponent<Rope>();
            r.def = d;
            r.level = level;
            r.a = level.FindPiece(d.pieceA);
            r.b = level.FindPiece(d.pieceB);
            r._ra = r.a != null ? r.a.rb : null;
            r._rb = r.b != null ? r.b.rb : null;
            r._localA = r.a != null ? (Vector2)r.a.transform.InverseTransformPoint(d.a.V()) : d.a.V();
            r._localB = r.b != null ? (Vector2)r.b.transform.InverseTransformPoint(d.b.V()) : d.b.V();
            r._length = Vector2.Distance(d.a.V(), d.b.V()) * (1f + d.slack);

            // The joint lives on whichever end can move.
            bool aMoves = r._ra != null && r._ra.bodyType == RigidbodyType2D.Dynamic;
            bool bMoves = r._rb != null && r._rb.bodyType == RigidbodyType2D.Dynamic;
            if (aMoves || bMoves)
            {
                var host = bMoves ? r._rb : r._ra;
                var other = bMoves ? r._ra : r._rb;
                var j = host.gameObject.AddComponent<DistanceJoint2D>();
                j.autoConfigureConnectedAnchor = false;
                j.autoConfigureDistance = false;
                j.anchor = bMoves ? r._localB : r._localA;
                if (other != null) { j.connectedBody = other; j.connectedAnchor = bMoves ? r._localA : r._localB; }
                else j.connectedAnchor = bMoves ? r.EndA : r.EndB;
                j.distance = r._length;
                j.maxDistanceOnly = true;
                j.enableCollision = true;
                r._joint = j;
            }

            r._line = MakeLine(go, d.chain);
            r.Redraw();
            return r;
        }

        private static LineRenderer MakeLine(GameObject go, bool chain)
        {
            var lr = go.AddComponent<LineRenderer>();
            var tex = SpriteBank.Tex(chain ? "Fx/chain" : "Fx/rope", 64, 16, true);
            lr.sharedMaterial = RopeMaterial(tex, chain);
            lr.textureMode = LineTextureMode.Tile;
            lr.alignment = LineAlignment.TransformZ;
            lr.useWorldSpace = true;
            lr.positionCount = Points;
            float w = chain ? 0.2f : 0.13f;
            lr.startWidth = w; lr.endWidth = w;
            lr.sortingOrder = Sort.Rope;
            lr.numCapVertices = 2;
            lr.startColor = lr.endColor = Color.white;
            return lr;
        }

        private static readonly Dictionary<Texture, Material> Mats = new Dictionary<Texture, Material>();

        private static Material RopeMaterial(Texture2D tex, bool chain)
        {
            if (!Mats.TryGetValue(tex, out var m) || m == null)
            {
                m = new Material(SpriteBank.SpriteMaterial) { mainTexture = tex, name = chain ? "chain" : "rope" };
                // Tile mode repeats U once per world unit; keep one 4:1 tile as long as four line widths.
                m.mainTextureScale = new Vector2(chain ? 1f / 0.8f : 1f / 0.52f, 1f);
                Mats[tex] = m;
            }
            return m;
        }

        private void Redraw()
        {
            Vector2 pa = EndA, pb = EndB;
            _drawnA = pa; _drawnB = pb;
            float dist = Vector2.Distance(pa, pb);
            float sag = dist < _length ? Mathf.Sqrt(Mathf.Max(0f, _length * _length - dist * dist)) * 0.35f : 0f;
            for (int i = 0; i < Points; i++)
            {
                float t = i / (float)(Points - 1);
                Vector2 p = Vector2.Lerp(pa, pb, t);
                p.y -= Mathf.Sin(t * Mathf.PI) * sag;
                _line.SetPosition(i, p);
            }
        }

        private void LateUpdate()
        {
            if (!cut)
            {
                // A rope at rest keeps the line it has: rebuilding every line mesh every frame adds up on a phone.
                Vector2 pa = EndA, pb = EndB;
                if ((pa - _drawnA).sqrMagnitude < 1e-6f && (pb - _drawnB).sqrMagnitude < 1e-6f) return;
                Redraw();
                return;
            }
            // After a cut the two halves whip back towards their anchors and hang.
            float k = Mathf.Clamp01((Time.time - _cutTime) / 0.35f);
            float ease = 1f - (1f - k) * (1f - k);
            DrawHalf(_line, EndA, _cutPoint, ease, a == null);
            if (_stub != null) DrawHalf(_stub, EndB, _cutPoint, ease, b == null);
        }

        private void DrawHalf(LineRenderer lr, Vector2 anchor, Vector2 tip, float k, bool fixedAnchor)
        {
            float len = Vector2.Distance(anchor, tip);
            // The loose end swings down to hang below a fixed anchor, or trails behind a falling load.
            Vector2 rest = fixedAnchor ? anchor + Vector2.down * len * 0.9f : anchor + Vector2.up * len * 0.35f;
            Vector2 end = Vector2.Lerp(tip, rest, k);
            for (int i = 0; i < Points; i++)
            {
                float t = i / (float)(Points - 1);
                Vector2 p = Vector2.Lerp(anchor, end, t);
                p.x += Mathf.Sin(t * Mathf.PI) * Mathf.Sin(Time.time * 6f + len) * 0.12f * (1f - k * 0.6f);
                lr.SetPosition(i, p);
            }
        }

        /// <summary>Does the segment p0→p1 cross the rope? Returns the fraction along the segment.</summary>
        public bool Intersects(Vector2 p0, Vector2 p1, out float t)
        {
            t = 0f;
            if (cut) return false;
            return Geometry.SegSeg(p0.C(), p1.C(), EndA.C(), EndB.C(), out t);
        }

        public float DistanceTo(Vector2 p) => cut ? float.MaxValue : Geometry.DistToSegment(p.C(), EndA.C(), EndB.C());

        public void Cut(Cause cause, Vector2 point, bool scored = true)
        {
            if (cut) return;
            cut = true;
            _cutTime = Time.time;
            _cutPoint = point;
            if (_joint != null) { Destroy(_joint); _joint = null; }

            var stubGo = transform.Child("stub");
            _stub = MakeLine(stubGo, def.chain);

            Cause next = cause.IsPlayer ? cause.Next() : cause;
            if (a != null) { a.NoteCause(next); a.Wake(); level.CreditLoad(a, next); }
            if (b != null) { b.NoteCause(next); b.Wake(); level.CreditLoad(b, next); }

            Game.Audio.PlayAt(def.chain ? Sfx.ChainSnap : Sfx.RopeSnap, point, 0.9f);
            Game.Fx.Play(def.chain ? FxType.Sparks : FxType.RopeFray, point, 1f, Vector2.up, new Color(1f, 0.9f, 0.6f));
            level.aftershocks.Note(point.C(), 3f, cause, Time.time);
            if (scored) level.OnRopeCut(this, cause, point);
            level.NoteActivity(2.5f);
        }

        /// <summary>Called while an attached piece burns.</summary>
        public void Scorch(float dt, Cause cause)
        {
            if (cut || def.chain) return;
            _burn += dt;
            if (_burn > 1.2f) Cut(cause, (EndA + EndB) * 0.5f, false);
        }

        public bool Attaches(Piece p) => p != null && (a == p || b == p);

        public void Actuate(Verb verb, Cause cause)
        {
            if (verb == Verb.Break || verb == Verb.Release) Cut(cause, (EndA + EndB) * 0.5f, false);
        }
    }

    /// <summary>A pin joint between a piece and the world or another piece, optionally latched or motorised.</summary>
    public sealed class HingeLink : IActuatable
    {
        public HingeDef def;
        private readonly HingeJoint2D _hinge;
        private FixedJoint2D _latch;
        private readonly Piece _a;
        private readonly Level _level;

        public HingeLink(HingeDef d, Level level)
        {
            def = d;
            _level = level;
            _a = level.FindPiece(d.pieceA);
            var b = level.FindPiece(d.pieceB);
            if (_a == null || _a.rb == null) return;

            _hinge = _a.gameObject.AddComponent<HingeJoint2D>();
            _hinge.autoConfigureConnectedAnchor = false;
            _hinge.anchor = _a.transform.InverseTransformPoint(d.anchor.V());
            if (b != null && b.rb != null) { _hinge.connectedBody = b.rb; _hinge.connectedAnchor = b.transform.InverseTransformPoint(d.anchor.V()); }
            else _hinge.connectedAnchor = d.anchor.V();
            // Pinned to the world, the joint's other body is the static one that holds all the terrain: with collision
            // off, the leaf swung through the floor of a lock and hung straight down, so the men crossing waited at
            // the edge instead of walking onto it and sliding in. Only a piece it hinges on is left out.
            _hinge.enableCollision = b == null || b.rb == null;
            if (d.useLimits)
            {
                _hinge.limits = new JointAngleLimits2D { min = d.minAngle, max = d.maxAngle };
                _hinge.useLimits = true;
            }
            if (Mathf.Abs(d.motorSpeed) > 0.01f)
            {
                _hinge.motor = new JointMotor2D { motorSpeed = d.motorSpeed, maxMotorTorque = 100000f };
                _hinge.useMotor = true;
            }
            if (d.breakForce > 0f) _hinge.breakForce = d.breakForce;

            if (d.latched)
            {
                _latch = _a.gameObject.AddComponent<FixedJoint2D>();
                if (b != null && b.rb != null) _latch.connectedBody = b.rb;
                _latch.enableCollision = false;
            }
        }

        public void Actuate(Verb verb, Cause cause)
        {
            if (_a == null) return;
            if (verb == Verb.Release || verb == Verb.Toggle || verb == Verb.Enable)
            {
                if (_latch != null)
                {
                    Object.Destroy(_latch);
                    _latch = null;
                    _a.NoteCause(cause);
                    _a.Wake();
                    // Whatever rests on the leaf (a cage, a keg) falls to the same shot.
                    if (cause.IsPlayer) _level.CreditLoad(_a, cause.Next());
                    Game.Audio.PlayAt(Sfx.Lever, _a.Position, 0.8f, 0.8f);
                    _level.NoteActivity(3f);
                }
            }
            else if (verb == Verb.Break)
            {
                if (_latch != null) { Object.Destroy(_latch); _latch = null; }
                if (_hinge != null) Object.Destroy(_hinge);
                _a.NoteCause(cause);
                _a.Wake();
                _level.NoteActivity(3f);
            }
        }
    }

    /// <summary>Drives a kinematic piece along a path: trains, chariots, lifts, hover pads.</summary>
    public sealed class Mover : MonoBehaviour
    {
        public MoverDef def;
        public bool running;
        /// <summary>Loose (dynamic) pieces ride on this vehicle: start and stop gently.</summary>
        public bool cargo;
        public Vector2 Velocity { get; private set; }

        private Rigidbody2D _rb;
        private int _target = 1, _dir = 1;
        private float _wait, _pausedUntil, _v;
        private bool _done;

        public static Mover Create(MoverDef d, Piece piece)
        {
            var m = piece.gameObject.AddComponent<Mover>();
            m.def = d;
            m.running = d.startActive;
            m._rb = piece.rb;
            piece.mover = m;
            return m;
        }

        public void Pause(float seconds) => _pausedUntil = Mathf.Max(_pausedUntil, Time.time + seconds);

        private void FixedUpdate()
        {
            Velocity = Vector2.zero;
            if (!running || _done || _rb == null || def.path == null || def.path.Length < 2 || Time.time < _pausedUntil) { _v = 0f; return; }
            if (_wait > 0f) { _wait -= Time.fixedDeltaTime; return; }

            Vector2 pos = _rb.position, goal = def.path[_target].V();
            Vector2 to = goal - pos;
            bool stops = MoverMotion.StopsAt(def, _target, _dir);
            // Wake the cargo as we pull away (and now and then on the move): a sleeping crate is not
            // carried by friction, the vehicle would slide out from under it.
            if (_v == 0f || (_wakeTimer -= Time.fixedDeltaTime) <= 0f) { _wakeTimer = 0.5f; WakeCargo(); }
            _v = MoverMotion.NextSpeed(_v, def.speed, stops ? to.magnitude : float.MaxValue, Time.fixedDeltaTime, cargo);
            float step = _v * Time.fixedDeltaTime;
            if (to.magnitude <= step)
            {
                _rb.MovePosition(goal);
                Velocity = to / Mathf.Max(Time.fixedDeltaTime, 1e-5f);
                if (stops) _v = 0f;
                Advance();
            }
            else
            {
                Velocity = to.normalized * _v;
                _rb.MovePosition(pos + to.normalized * step);
            }
        }

        private float _wakeTimer;
        private static readonly Collider2D[] Cargo = new Collider2D[32];

        private void WakeCargo()
        {
            Bounds b = default; bool any = false;
            foreach (var c in GetComponentsInChildren<Collider2D>()) { if (!any) { b = c.bounds; any = true; } else b.Encapsulate(c.bounds); }
            if (!any) return;
            Vector2 size = new Vector2(b.size.x + 0.2f, b.size.y + 3f);
            Vector2 centre = new Vector2(b.center.x, b.center.y + 1.5f);
            int n = Physics2D.OverlapBox(centre, size, 0f, new ContactFilter2D { useLayerMask = true, layerMask = Layers.PieceMask, useTriggers = false }, Cargo);
            for (int i = 0; i < n; i++)
            {
                var r = Cargo[i] != null ? Cargo[i].attachedRigidbody : null;
                if (r != null && r.bodyType == RigidbodyType2D.Dynamic && r.IsSleeping()) r.WakeUp();
            }
        }

        private void Advance()
        {
            _wait = def.dwell;
            int n = def.path.Length;
            switch (def.mode)
            {
                case LoopMode.Loop:
                    _target++;
                    if (_target >= n)
                    {
                        // Jump back to the start: a train leaving one side re-enters from the other.
                        _rb.position = def.path[0].V();
                        _target = 1;
                    }
                    break;
                case LoopMode.Once:
                    if (_target >= n - 1) _done = true; else _target++;
                    break;
                default:
                    if (_target + _dir >= n || _target + _dir < 0) _dir = -_dir;
                    _target += _dir;
                    break;
            }
        }
    }

    /// <summary>Something an arrow, a body or a footstep can trigger, wired to a list of actions.</summary>
    public sealed class SwitchObj : MonoBehaviour, IActuatable
    {
        public SwitchDef def;
        public Level level;
        public bool used;
        public bool locked;

        private Transform _arm;
        private SpriteRenderer _sr;
        private float _flip;
        private float _cooldown;

        public static SwitchObj Create(SwitchDef d, Level level, Transform parent)
        {
            var go = parent.Child("switch:" + d.kind);
            go.transform.position = d.pos.V3();
            go.transform.rotation = U.Rot(d.rot);
            go.layer = Layers.Sensor;
            var s = go.AddComponent<SwitchObj>();
            s.def = d;
            s.level = level;

            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            s._sr = go.AddComponent<SpriteRenderer>();
            s._sr.sortingOrder = Sort.Piece + 5;
            switch (d.kind)
            {
                case SwitchKind.Lever:
                    s._sr.sprite = SpriteBank.Get("Props/sw_lever_base", 0.5f, 0f, SpriteBank.PPU, 80, 40);
                    var arm = go.transform.Child("arm");
                    arm.transform.localPosition = new Vector3(0f, 0.2f, 0f);
                    arm.transform.localRotation = U.Rot(30f);
                    var asr = arm.AddComponent<SpriteRenderer>();
                    asr.sprite = SpriteBank.Get("Props/sw_lever_arm", 0.5f, 0f, SpriteBank.PPU, 24, 90);
                    asr.sortingOrder = Sort.Piece + 4;
                    s._arm = arm.transform;
                    box.size = new Vector2(1.1f, 1.3f); box.offset = new Vector2(0f, 0.6f);
                    break;
                case SwitchKind.Button:
                    s._sr.sprite = SpriteBank.Get("Props/sw_button", 0.5f, 0.5f, SpriteBank.PPU, 50, 50);
                    box.size = new Vector2(0.8f, 0.8f);
                    break;
                case SwitchKind.PressurePlate:
                    s._sr.sprite = SpriteBank.Get("Props/sw_plate", 0.5f, 0f, SpriteBank.PPU, 160, 24);
                    box.size = new Vector2(1.5f, 0.5f); box.offset = new Vector2(0f, 0.3f);
                    break;
                case SwitchKind.Gong:
                    s._sr.sprite = SpriteBank.Get("Props/sw_gong", 0.5f, 0.5f, SpriteBank.PPU, 110, 130);
                    box.size = new Vector2(1.1f, 1.3f);
                    break;
                default:
                    s._sr.sprite = SpriteBank.Get("Props/sw_tripwire", 0.5f, 0f, SpriteBank.PPU, 30, 200);
                    box.size = new Vector2(0.3f, 2f); box.offset = new Vector2(0f, 1f);
                    break;
            }
            if (d.objective) level.AddGlow(go.transform, new Vector2(0f, 0.5f), 2.4f, new Color(1f, 0.3f, 0.8f, 0.3f));
            return s;
        }

        /// <summary>Does this kind respond to being shot?</summary>
        public bool ArrowTriggers => def.kind != SwitchKind.PressurePlate;
        /// <summary>Does an arrow stop here (lever, gong, button) or carry on (tripwire)?</summary>
        public bool StopsArrow => def.kind == SwitchKind.Lever || def.kind == SwitchKind.Button;

        public void Trigger(Cause cause)
        {
            if (locked || (used && def.oneShot) || _cooldown > 0f) return;
            used = true;
            _cooldown = 0.6f;
            _flip = 1f - _flip;
            Vector2 pos = transform.position;
            Game.Audio.PlayAt(def.kind == SwitchKind.Gong ? Sfx.Gong : Sfx.Lever, pos, 0.9f);
            Game.Fx.Play(FxType.Sparks, pos + Vector2.up * 0.5f, 0.6f, Vector2.up, new Color(1f, 0.9f, 0.5f));
            if (_sr != null && def.kind != SwitchKind.Lever) _sr.color = new Color(0.75f, 1f, 0.75f);
            level.RunActions(def.actions, cause.IsPlayer ? cause.Next() : cause);
            level.OnSwitchTriggered(this, cause);
        }

        private void Update()
        {
            if (_cooldown > 0f) _cooldown -= Time.deltaTime;
            if (_arm != null)
            {
                float want = _flip > 0.5f ? -30f : 30f;
                _arm.localRotation = Quaternion.Lerp(_arm.localRotation, U.Rot(want), U.Damp(16f, Time.deltaTime));
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (def.kind != SwitchKind.PressurePlate && def.kind != SwitchKind.Tripwire && def.kind != SwitchKind.Button) return;
            var rb = other.attachedRigidbody;
            if (rb == null) return;
            if (def.kind == SwitchKind.PressurePlate && rb.bodyType == RigidbodyType2D.Dynamic && rb.mass < 0.4f) return;
            var piece = other.GetComponentInParent<Piece>();
            // A button on a moving vehicle is pressed by things moving relative to the vehicle, not by its cargo.
            var carrier = GetComponentInParent<Piece>();
            Vector2 carried = carrier != null && carrier.mover != null ? carrier.mover.Velocity : Vector2.zero;
            Vector2 v = piece != null && piece.mover != null ? piece.mover.Velocity : rb.linearVelocity;
            if (def.kind == SwitchKind.Button && (v - carried).magnitude < 1.5f) return;
            var actor = other.GetComponentInParent<Actor>();
            Cause cause = piece != null ? piece.CurrentCause : actor != null ? actor.LastCause : Cause.None;
            Trigger(cause);
        }

        public void Actuate(Verb verb, Cause cause)
        {
            if (verb == Verb.Disable) locked = true;
            else if (verb == Verb.Enable) locked = false;
            else if (verb == Verb.Toggle) Trigger(cause);
        }
    }

    public static class Explosion
    {
        // Blasts can set off other blasts from inside their own loops (a coolant tank breaking in
        // an explosion, say), so each query gets its own result array and visited set.
        private static Collider2D[] Query(Vector2 pos, float radius, int mask = Layers.BodyMask)
        {
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = mask, useTriggers = true };
            var list = new List<Collider2D>(32);
            Physics2D.OverlapCircle(pos, radius, filter, list);
            return list.ToArray();
        }

        /// <summary>A blast: damage with falloff, shove, ignition, rope cutting, loosened rocks, noise.</summary>
        public static void Do(Level level, Vector2 pos, float radius, Cause cause, DamageKind kind = DamageKind.Blast, float power = 1f, bool incendiary = true)
        {
            // Set off by nobody in particular, right after the player broke or blew up something close by: theirs.
            if (!cause.IsPlayer && level != null) cause = level.aftershocks.Near(pos.C(), Time.time);
            Cause next = cause.IsPlayer ? cause.Next() : cause;
            Game.Fx.Play(FxType.Explosion, pos, radius, default, kind == DamageKind.Shock ? new Color(0.5f, 0.9f, 1f) : new Color(1f, 0.62f, 0.2f));
            Game.Audio.PlayAt(radius >= 5f ? Sfx.ExplosionBig : Sfx.Explosion, pos, 1f);
            Game.Cam.Shake(Mathf.Clamp(radius / 5f, 0.4f, 1.2f), pos);
            if (Game.Cam.IsVisible(pos, radius)) Game.Cam.Punch(Mathf.Clamp(radius / 6f, 0.35f, 1f));
            Game.Clock.HitStop(0.05f);
            Haptics.Play(Haptic.Heavy);
            level.OnExplosion(pos, radius, cause);
            level.NoteNoise(pos, radius * 4f);
            level.NoteActivity(3f);

            float reach = radius * 1.5f;
            var Buf = Query(pos, reach);
            var Seen = new HashSet<Object>();
            for (int i = 0; i < Buf.Length; i++)
            {
                var c = Buf[i];
                if (c == null) continue;
                Vector2 closest = c.ClosestPoint(pos);
                float dist = Vector2.Distance(closest, pos);
                Vector2 dir = ((Vector2)c.bounds.center - pos);
                dir = dir.sqrMagnitude < 0.0001f ? Vector2.up : dir.normalized;
                dir = (dir + Vector2.up * 0.35f).normalized;

                // Solid ground between the blast and the victim soaks up most of it.
                float shelter = 1f;
                var wall = Physics2D.Linecast(pos, c.bounds.center, Layers.WorldMask);
                if (wall.collider != null && wall.distance < dist - 0.3f) shelter = 0.2f;

                float dmg = Impact.BlastDamage(dist, radius, 60f * power) * shelter;
                float shove = Mathf.Clamp01(1f - dist / reach) * 14f * power * shelter;

                var actor = c.GetComponentInParent<Actor>();
                if (actor != null)
                {
                    if (Seen.Add(actor) && (dmg > 0f || shove > 2f))
                        actor.Damage(new Hit { amount = dmg, kind = kind, cause = next, point = closest, dir = dir, impulse = shove });
                    else if (c.attachedRigidbody != null && c.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic)
                        c.attachedRigidbody.AddForce(dir * shove * 0.5f, ForceMode2D.Impulse);
                    continue;
                }
                var piece = c.GetComponentInParent<Piece>();
                if (piece != null && Seen.Add(piece))
                {
                    // Shaken loose, it falls from where it hung (see Piece.Damage).
                    bool loosened = piece.Hanging;
                    if (loosened) piece.Drop(cause);
                    piece.Damage(new Hit { amount = dmg, kind = kind, cause = next, point = closest, dir = dir, impulse = loosened ? 0f : shove * Mathf.Min(piece.Mass, 12f) });
                    if (incendiary && dist < radius * 0.75f && piece.Has(PieceFlags.Flammable) && !piece.destroyed) piece.Ignite(next);
                    continue;
                }
                var sw = c.GetComponent<SwitchObj>();
                if (sw != null && dist < radius && sw.ArrowTriggers && Seen.Add(sw)) sw.Trigger(cause);
            }
            level.CutRopesNear(pos, radius * 0.7f, cause);
        }

        /// <summary>Coolant burst: freezes instead of burning.</summary>
        public static void Frost(Level level, Vector2 pos, float radius, Cause cause)
        {
            Cause next = cause.IsPlayer ? cause.Next() : cause;
            Game.Fx.Play(FxType.FrostBurst, pos, radius);
            Game.Fx.Play(FxType.Ring, pos, radius, default, new Color(0.7f, 0.95f, 1f, 0.8f));
            Game.Audio.PlayAt(Sfx.Freeze, pos, 1f);
            level.NoteActivity(2f);
            var Buf = Query(pos, radius);
            var Seen = new HashSet<Object>();
            for (int i = 0; i < Buf.Length; i++)
            {
                var c = Buf[i];
                if (c == null) continue;
                var actor = c.GetComponentInParent<Actor>();
                if (actor != null) { if (Seen.Add(actor)) actor.Damage(new Hit { amount = 40f, kind = DamageKind.Frost, cause = next, point = actor.Position, dir = Vector2.up }); continue; }
                var piece = c.GetComponentInParent<Piece>();
                if (piece != null && Seen.Add(piece)) piece.Freeze(7f);
            }
            level.QuenchFires(pos, radius);
        }

        /// <summary>Electrical discharge: arcs to everyone nearby and to anyone touching nearby metal.</summary>
        public static void Shock(Level level, Vector2 pos, float radius, Cause cause)
        {
            Cause next = cause.IsPlayer ? cause.Next() : cause;
            Game.Audio.PlayAt(Sfx.Zap, pos, 1f);
            Game.Fx.Play(FxType.Flash, pos, radius * 2f, default, new Color(0.6f, 0.9f, 1f, 0.7f));
            level.NoteActivity(1.5f);
            var Buf = Query(pos, radius);
            var Seen = new HashSet<Object>();
            int arcs = 0;
            var metal = new List<Piece>();
            for (int i = 0; i < Buf.Length; i++)
            {
                var c = Buf[i];
                if (c == null) continue;
                var actor = c.GetComponentInParent<Actor>();
                if (actor != null)
                {
                    if (Seen.Add(actor) && arcs < 6) { arcs++; Zap(pos, actor, next); }
                    continue;
                }
                var piece = c.GetComponentInParent<Piece>();
                if (piece != null && Seen.Add(piece))
                {
                    if (piece.def.mat == Mat.Metal) metal.Add(piece);
                    if (piece.Has(PieceFlags.Explosive)) piece.Damage(new Hit { amount = 10f, kind = DamageKind.Shock, cause = next, point = piece.Position, dir = Vector2.up });
                }
            }
            // Conduction: anyone standing on or beside charged metal gets it too.
            foreach (var m in metal)
            {
                Game.Fx.Play(FxType.Zap, pos, 1f, m.Position - pos, new Color(0.6f, 0.9f, 1f));
                var near = Query(m.Position, m.Extent + 1.2f, Layers.ActorMask);
                for (int i = 0; i < near.Length; i++)
                {
                    var actor = near[i] != null ? near[i].GetComponentInParent<Actor>() : null;
                    if (actor != null && Seen.Add(actor)) Zap(m.Position, actor, next);
                }
            }
        }

        private static void Zap(Vector2 from, Actor actor, Cause cause)
        {
            Vector2 to = actor.Position + Vector2.up * 0.9f;
            Game.Fx.Play(FxType.Zap, from, 1f, to - from, new Color(0.7f, 0.95f, 1f));
            actor.Damage(new Hit { amount = actor.Info.machine ? 45f : 16f, kind = DamageKind.Shock, cause = cause, point = to, dir = Vector2.up, impulse = 3f });
        }
    }
}
