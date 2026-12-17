using System;
using System.Collections.Generic;
using System.Numerics;
using ArrowDynamics.Core;
using Box2DSharp.Collision.Shapes;
using Shape = ArrowDynamics.Core.Shape;
using Box2DSharp.Dynamics;
using Box2DSharp.Dynamics.Contacts;
using Box2DSharp.Dynamics.Joints;

namespace ArrowDynamics.Playtest
{
    // ---------------------------------------------------------------------------------------------
    //  Headless mirror of the Unity runtime (Assets/ArrowDynamics/Game) on Box2D, the engine Unity's
    //  Physics2D wraps. Every rule here is transcribed from the runtime class named in its comment,
    //  and all numbers come from Core (Impact, Balance, ScoreKeeper), so the playtest exercises the
    //  same rules the game ships. Cosmetics (sprites, sound, particles) are omitted.
    // ---------------------------------------------------------------------------------------------

    public static class Cat
    {
        public const ushort World = 1, Piece = 2, Actor = 4, Ragdoll = 8, Sensor = 16;
    }

    public sealed class SimPiece
    {
        public PieceDef def;
        public Body body;
        public SimPiece carrier;       // rider fixtures live on the carrier's body
        public Vector2 localOffset;
        public float hp, maxHp;
        public bool destroyed, burning, frozen, dropped, upset;
        public Cause cause; public float causeTime = -99f;
        public float burnTime, spreadTimer, fuse = -1f, frozenUntil, lastThud;
        public Cause fuseCause;
        public readonly List<SimActor> occupants = new List<SimActor>();
        public SimMover mover;
        public float area;

        public bool Has(PieceFlags f) => def.Has(f);
        public float Extent => def.shape == Shape.Circle ? def.radius : MathF.Max(def.size.x, def.size.y) * 0.5f;
        public float Density => def.density > 0f ? def.density : Impact.Density(def.mat);
        public float Mass => body != null && body.BodyType == BodyType.DynamicBody && carrier == null ? body.Mass : area * Density;
        public Vector2 Position => carrier != null ? carrier.body.GetWorldPoint(localOffset) : body.GetPosition();
        public bool Dynamic => carrier == null && body != null && body.BodyType == BodyType.DynamicBody;
    }

    public sealed class SimRope
    {
        public RopeDef def;
        public SimPiece a, b;
        public Vector2 localA, localB;   // in the piece's body space, or world if no piece
        public Joint joint;
        public bool cut;
        public float burn;
        public Vector2 EndA(Sim s) => Point(a, localA);
        public Vector2 EndB(Sim s) => Point(b, localB);
        private static Vector2 Point(SimPiece p, Vector2 local) => p == null ? local : p.carrier != null ? p.carrier.body.GetWorldPoint(local) : p.body.GetWorldPoint(local);
    }

    public sealed class SimHinge { public HingeDef def; public Joint hinge, latch; public SimPiece a; }

    public sealed class SimMover
    {
        public MoverDef def; public SimPiece piece; public bool running, done;
        public int target = 1, dir = 1; public float wait, pausedUntil, v, wakeTimer; public Vector2 velocity; public bool cargo;
    }

    public sealed class SimZone
    {
        public ZoneDef def; public float x0, y0, x1, y1; public bool active, switchedOn; public float clock, portalCooldown, expires = -1f;
        public SimZone partner; public Cause cause;
        public bool Contains(Vector2 p) => p.X >= x0 && p.X <= x1 && p.Y >= y0 && p.Y <= y1;
        public Vector2 Centre => new Vector2((x0 + x1) * 0.5f, (y0 + y1) * 0.5f);
    }

    public sealed class SimSwitch
    {
        public SwitchDef def; public bool used, locked; public float cooldown; public SimPiece carrier; public Vector2 local;
        public float hw, hh, oy;
        public Vector2 Position => carrier != null ? carrier.body.GetWorldPoint(local) : local;
        public bool ArrowTriggers => def.kind != SwitchKind.PressurePlate;
        public bool StopsArrow => def.kind == SwitchKind.Lever || def.kind == SwitchKind.Button;
    }

    public sealed class SimPickup { public PickupDef def; public bool taken; public float Radius => def.kind == PickupKind.Coin ? 1.1f : 1.4f; }

    /// <summary>One live mission.</summary>
    public sealed partial class Sim : IContactListener, IRayCastCallback
    {
        public const float Dt = 1f / 60f;

        public readonly MissionDef def;
        public readonly EraDef era;
        public readonly World world;
        public readonly ScoreKeeper score = new ScoreKeeper();
        public readonly Rng rng;
        public float time;

        public readonly List<SimPiece> pieces = new List<SimPiece>();
        public readonly List<SimRope> ropes = new List<SimRope>();
        public readonly Aftershocks aftershocks = new Aftershocks();
        public readonly List<SimHinge> hinges = new List<SimHinge>();
        public readonly List<SimMover> movers = new List<SimMover>();
        public readonly List<SimZone> zones = new List<SimZone>();
        public readonly List<SimSwitch> switches = new List<SimSwitch>();
        public readonly List<SimActor> actors = new List<SimActor>();
        public readonly List<SimPickup> pickups = new List<SimPickup>();
        private readonly Dictionary<string, SimPiece> _pieceById = new Dictionary<string, SimPiece>();
        private readonly Dictionary<string, object> _actuators = new Dictionary<string, object>();
        private readonly List<(float at, ActionDef action, Cause cause)> _pending = new List<(float, ActionDef, Cause)>();
        private readonly List<Action> _deferred = new List<Action>();
        private readonly List<V2[]> _terrain = new List<V2[]>();

        public int targetsLeft, captivesLeft, objectivesLeft, targetsTotal, captivesTotal, objectivesTotal;
        public bool failed; public string failReason;
        public SimActor boss;
        private float _activeUntil, _calmSince;
        public readonly List<string> log = new List<string>();
        public bool Complete => !failed && targetsLeft <= 0 && captivesLeft <= 0 && objectivesLeft <= 0;

        /// <summary>Rule twists (daily challenges); the playtest uses defaults.</summary>
        public float gravityScale = 1f;

        public SimPiece FindPiece(string id) => id != null && _pieceById.TryGetValue(id, out var p) ? p : null;

        public Sim(MissionDef m, EraDef e, int seed = 1)
        {
            def = m; era = e;
            rng = new Rng(seed);
            world = new World(new Vector2(0f, -Balance.Gravity));
            world.AllowSleep = true;
            world.ContinuousPhysics = true;
            world.SetContactListener(this);
            Build();
        }

        // ------------------------------------------------------------------ construction (Game/World/LevelBuild.cs)
        private static Filter MakeFilter(ushort cat)
        {
            ushort mask = cat switch
            {
                Cat.World => (ushort)(Cat.Piece | Cat.Ragdoll),
                Cat.Piece => (ushort)(Cat.World | Cat.Piece | Cat.Actor | Cat.Ragdoll),
                Cat.Actor => Cat.Piece,
                Cat.Ragdoll => (ushort)(Cat.World | Cat.Piece),
                _ => 0,
            };
            var f = new Filter(); f.CategoryBits = cat; f.MaskBits = mask; return f;
        }

        private void Build()
        {
            var groundDef = new BodyDef { BodyType = BodyType.StaticBody };
            var ground = world.CreateBody(groundDef);
            ground.UserData = "terrain";
            foreach (var t in def.terrain)
            {
                if (t.backdrop || t.pts == null || t.pts.Length < 3) continue;
                _terrain.Add(t.pts);
                int[] tris = Triangulator.Triangulate(t.pts);
                for (int i = 0; i + 2 < tris.Length; i += 3)
                {
                    var a = t.pts[tris[i]]; var b = t.pts[tris[i + 1]]; var c = t.pts[tris[i + 2]];
                    if (MathF.Abs(V2.Cross(b - a, c - a)) < 1e-4f) continue;
                    var shape = new PolygonShape();
                    shape.Set(new[] { V(a), V(b), V(c) }, 3);
                    ground.CreateFixture(new FixtureDef { Shape = shape, Friction = 0.6f, Filter = MakeFilter(Cat.World), UserData = t });
                }
            }

            foreach (var d in def.pieces)
            {
                var p = new SimPiece { def = d, hp = d.hp, maxHp = d.hp };
                p.area = d.shape == Shape.Circle ? MathF.PI * d.radius * d.radius : d.size.x * d.size.y;
                pieces.Add(p);
                if (!string.IsNullOrEmpty(d.id)) { _pieceById[d.id] = p; _actuators[d.id] = p; }
            }
            // Riders that are not dynamic become part of their carrier (runtime parents them).
            foreach (var p in pieces)
            {
                var carrier = FindPiece(p.def.on);
                bool rider = carrier != null && p.def.body != BodyKind.Dynamic && carrier != p;
                if (rider) continue;
                CreateBody(p);
            }
            foreach (var p in pieces)
            {
                var carrier = FindPiece(p.def.on);
                if (carrier == null || p.def.body == BodyKind.Dynamic || carrier == p || p.body != null) continue;
                while (carrier.carrier != null) carrier = carrier.carrier;
                if (carrier.body == null) CreateBody(carrier);
                p.carrier = carrier;
                p.body = carrier.body;
                p.localOffset = carrier.body.GetLocalPoint(V(p.def.pos));
                AddShape(p, carrier.body, p.localOffset, Deg(p.def.rot) - carrier.body.GetAngle());
            }
            foreach (var m in def.movers)
            {
                var p = FindPiece(m.pieceId);
                if (p?.body == null) continue;
                var mv = new SimMover { def = m, piece = p, running = m.startActive, cargo = def.pieces.Exists(q => q.on == p.def.id && q.body == BodyKind.Dynamic) };
                p.mover = mv;
                movers.Add(mv);
            }
            foreach (var r in def.ropes) MakeRope(r);
            foreach (var h in def.hinges) MakeHinge(h);

            var byId = new Dictionary<string, SimZone>();
            foreach (var z in def.zones)
            {
                var sz = new SimZone { def = z, x0 = z.pos.x - z.size.x / 2, x1 = z.pos.x + z.size.x / 2, y0 = z.pos.y - z.size.y / 2, y1 = z.pos.y + z.size.y / 2, switchedOn = z.active, clock = z.phase };
                zones.Add(sz); byId[z.id] = sz; _actuators[z.id] = sz;
                RefreshZone(sz);
            }
            foreach (var z in zones) if (z.def.link != null && byId.TryGetValue(z.def.link, out var o)) z.partner = o;

            foreach (var s in def.switches)
            {
                var sw = new SimSwitch { def = s, carrier = FindPiece(s.on) };
                switch (s.kind)
                {
                    case SwitchKind.Lever: sw.hw = 0.55f; sw.hh = 0.65f; sw.oy = 0.6f; break;
                    case SwitchKind.Button: sw.hw = 0.4f; sw.hh = 0.4f; break;
                    case SwitchKind.PressurePlate: sw.hw = 0.75f; sw.hh = 0.25f; sw.oy = 0.3f; break;
                    case SwitchKind.Gong: sw.hw = 0.55f; sw.hh = 0.65f; break;
                    default: sw.hw = 0.15f; sw.hh = 1f; sw.oy = 1f; break;
                }
                if (sw.carrier?.body != null) sw.local = sw.carrier.body.GetLocalPoint(V(s.pos)); else sw.local = V(s.pos);
                switches.Add(sw); _actuators[s.id] = sw;
                if (s.objective) objectivesTotal++;
            }
            foreach (var a in def.actors)
            {
                var sa = SimActor.Create(this, a);
                if (sa == null) continue;
                actors.Add(sa); _actuators[a.id] = sa;
                if (a.role == ActorRole.Target || a.role == ActorRole.Boss) targetsTotal++;
                if (a.role == ActorRole.Hostage) captivesTotal++;
                if (a.role == ActorRole.Boss) boss = sa;
            }
            foreach (var p in pieces) if (p.Has(PieceFlags.Objective)) objectivesTotal++;
            targetsLeft = targetsTotal; captivesLeft = captivesTotal; objectivesLeft = objectivesTotal;
            foreach (var pk in def.pickups) pickups.Add(new SimPickup { def = pk });
            _activeUntil = 0.6f;
        }

        public static Vector2 V(V2 v) => new Vector2(v.x, v.y);
        public static V2 C(Vector2 v) => new V2(v.X, v.Y);
        public static float Deg(float d) => d * MathF.PI / 180f;

        private static float Friction(Mat m) => m switch { Mat.Ice => 0.06f, Mat.Metal => 0.45f, Mat.Stone => 0.7f, Mat.Cloth => 0.9f, Mat.Glass => 0.3f, _ => 0.62f };
        private static float Bounce(Mat m) => m switch { Mat.Ice => 0.1f, Mat.Metal => 0.12f, Mat.Stone => 0.05f, Mat.Cloth => 0f, Mat.Glass => 0.1f, _ => 0.08f };

        private void CreateBody(SimPiece p)
        {
            var d = p.def;
            bool needsBody = d.body != BodyKind.Static || d.Has(PieceFlags.Precarious);
            var bd = new BodyDef
            {
                Position = V(d.pos), Angle = Deg(d.rot),
                BodyType = !needsBody ? BodyType.StaticBody : d.body == BodyKind.Dynamic ? BodyType.DynamicBody : d.body == BodyKind.Kinematic ? BodyType.KinematicBody : BodyType.StaticBody,
                LinearDamping = 0.02f, AngularDamping = 0.25f,
                Bullet = d.Has(PieceFlags.Heavy) || d.shape == Shape.Circle,
                Awake = false, // RigidbodySleepMode2D.StartAsleep
            };
            p.body = world.CreateBody(bd);
            p.body.UserData = p;
            AddShape(p, p.body, Vector2.Zero, 0f);
        }

        private void AddShape(SimPiece p, Body body, Vector2 offset, float angle)
        {
            var d = p.def;
            Box2DSharp.Collision.Shapes.Shape shape;
            if (d.shape == Shape.Circle) shape = new CircleShape { Radius = d.radius, Position = offset };
            else if (d.shape == Shape.Poly && d.pts != null && d.pts.Length >= 3)
            {
                var poly = new PolygonShape();
                var vs = new Vector2[d.pts.Length];
                for (int i = 0; i < vs.Length; i++) vs[i] = offset + Rotate(V(d.pts[i]), angle);
                poly.Set(vs, vs.Length);
                shape = poly;
            }
            else
            {
                var poly = new PolygonShape();
                poly.SetAsBox(MathF.Max(0.025f, d.size.x / 2 - 0.01f), MathF.Max(0.025f, d.size.y / 2 - 0.01f), offset, angle);
                shape = poly;
            }
            body.CreateFixture(new FixtureDef
            {
                Shape = shape, Density = p.Density, Friction = Friction(d.mat), Restitution = Bounce(d.mat),
                IsSensor = d.Has(PieceFlags.Ghost), Filter = MakeFilter(Cat.Piece), UserData = p,
            });
        }

        public static Vector2 Rotate(Vector2 v, float rad) { float c = MathF.Cos(rad), s = MathF.Sin(rad); return new Vector2(v.X * c - v.Y * s, v.X * s + v.Y * c); }

        private void MakeRope(RopeDef d)
        {
            var r = new SimRope { def = d, a = FindPiece(d.pieceA), b = FindPiece(d.pieceB) };
            r.localA = r.a != null ? r.a.body.GetLocalPoint(V(d.a)) : V(d.a);
            r.localB = r.b != null ? r.b.body.GetLocalPoint(V(d.b)) : V(d.b);
            float len = V2.Distance(d.a, d.b) * (1f + d.slack);
            bool aMoves = r.a != null && r.a.Dynamic, bMoves = r.b != null && r.b.Dynamic;
            if (aMoves || bMoves)
            {
                // Rope.Create: a max-distance joint hosted on the moving end.
                var host = bMoves ? r.b.body : r.a.body;
                var other = bMoves ? r.a?.body : r.b?.body;
                var jd = new DistanceJointDef();
                jd.BodyA = host;
                jd.LocalAnchorA = bMoves ? r.localB : r.localA;
                if (other != null) { jd.BodyB = other; jd.LocalAnchorB = bMoves ? r.localA : r.localB; }
                else
                {
                    var anchorBody = world.CreateBody(new BodyDef { BodyType = BodyType.StaticBody, Position = bMoves ? V(d.a) : V(d.b) });
                    jd.BodyB = anchorBody; jd.LocalAnchorB = Vector2.Zero;
                }
                jd.Length = len; jd.MinLength = 0f; jd.MaxLength = len; jd.Stiffness = 0f; jd.Damping = 0f;
                jd.CollideConnected = true;
                r.joint = world.CreateJoint(jd);
            }
            ropes.Add(r); _actuators[d.id] = r;
        }

        private void MakeHinge(HingeDef d)
        {
            var h = new SimHinge { def = d, a = FindPiece(d.pieceA) };
            hinges.Add(h); _actuators[d.id] = h;
            if (h.a?.body == null || h.a.carrier != null) return;
            if (h.a.body.BodyType == BodyType.StaticBody) h.a.body.BodyType = BodyType.DynamicBody;
            var b = FindPiece(d.pieceB);
            Body other = b?.body != null && b.carrier == null ? b.body : world.CreateBody(new BodyDef { BodyType = BodyType.StaticBody, Position = V(d.anchor) });
            var jd = new RevoluteJointDef();
            jd.Initialize(h.a.body, other, V(d.anchor));
            jd.CollideConnected = false;
            if (d.useLimits) { jd.EnableLimit = true; jd.LowerAngle = Deg(d.minAngle); jd.UpperAngle = Deg(d.maxAngle); }
            if (MathF.Abs(d.motorSpeed) > 0.01f) { jd.EnableMotor = true; jd.MotorSpeed = Deg(d.motorSpeed); jd.MaxMotorTorque = 100000f; }
            h.hinge = world.CreateJoint(jd);
            if (d.latched)
            {
                var wd = new WeldJointDef();
                wd.Initialize(h.a.body, other, V(d.anchor));
                h.latch = world.CreateJoint(wd);
            }
        }

        // ------------------------------------------------------------------ wiring (Level.RunActions)
        public void RunActions(ActionDef[] actions, Cause cause)
        {
            if (actions == null) return;
            foreach (var a in actions)
            {
                if (a.delay <= 0f) Execute(a, cause);
                else { _pending.Add((time + a.delay, a, cause)); NoteActivity(a.delay + 1.5f); }
            }
        }

        private void Execute(ActionDef a, Cause cause)
        {
            if (a.target != null && _actuators.TryGetValue(a.target, out var t))
            {
                switch (t)
                {
                    case SimPiece p: ActuatePiece(p, a.verb, cause); break;
                    case SimRope r: if (a.verb == Verb.Break || a.verb == Verb.Release) CutRope(r, cause, (r.EndA(this) + r.EndB(this)) * 0.5f, false); break;
                    case SimHinge h: ActuateHinge(h, a.verb, cause); break;
                    case SimZone z: ActuateZone(z, a.verb, cause); break;
                    case SimSwitch s: if (a.verb == Verb.Disable) s.locked = true; else if (a.verb == Verb.Enable) s.locked = false; else if (a.verb == Verb.Toggle) TriggerSwitch(s, cause); break;
                    case SimActor ac: ac.Actuate(a.verb); break;
                }
            }
            NoteActivity(2f);
        }

        private void ActuateHinge(SimHinge h, Verb verb, Cause cause)
        {
            if (h.a == null) return;
            if ((verb == Verb.Release || verb == Verb.Toggle || verb == Verb.Enable) && h.latch != null)
            {
                Defer(() => { if (h.latch != null) { world.DestroyJoint(h.latch); h.latch = null; } });
                NoteCause(h.a, cause); Wake(h.a); NoteActivity(3f);
                if (cause.IsPlayer) CreditLoad(h.a, cause.Next()); // mirror of HingeJoint.Actuate
            }
            else if (verb == Verb.Break)
            {
                Defer(() => { if (h.latch != null) world.DestroyJoint(h.latch); if (h.hinge != null) world.DestroyJoint(h.hinge); h.latch = h.hinge = null; });
                NoteCause(h.a, cause); Wake(h.a); NoteActivity(3f);
            }
        }

        private void ActuateZone(SimZone z, Verb verb, Cause cause)
        {
            bool was = z.switchedOn;
            if (verb == Verb.Enable || verb == Verb.Start) z.switchedOn = true;
            else if (verb == Verb.Disable || verb == Verb.Stop || verb == Verb.Break) z.switchedOn = false;
            else if (verb == Verb.Toggle) z.switchedOn = !z.switchedOn;
            if (was != z.switchedOn) { if (cause.IsPlayer) z.cause = cause; NoteActivity(2f); }
            RefreshZone(z);
        }

        public Cause ZoneCause(SimZone z) => z.cause.IsPlayer ? z.cause.Next() : Cause.None;

        // ------------------------------------------------------------------ bookkeeping
        public void NoteActivity(float seconds) => _activeUntil = MathF.Max(_activeUntil, time + seconds);
        public bool IsCalm(float forSeconds) => time - _calmSince >= forSeconds;
        public void Defer(Action a) => _deferred.Add(a);

        public void Fail(string reason)
        {
            if (failed || Complete) return;
            failed = true; failReason = reason;
            log.Add($"{time:0.0}s FAIL {reason}");
        }

        public bool InTerrain(Vector2 p)
        {
            var q = C(p);
            for (int i = 0; i < _terrain.Count; i++) if (Geometry.PointInPoly(q, _terrain[i])) return true;
            return false;
        }

        // ------------------------------------------------------------------ queries
        private readonly List<(Fixture f, Vector2 point, Vector2 normal, float frac)> _hits = new List<(Fixture, Vector2, Vector2, float)>();
        private ushort _rayMask;
        private V2 _rayFrom;

        public float RayCastCallback(Fixture fixture, in Vector2 point, in Vector2 normal, float fraction)
        {
            if ((fixture.Filter.CategoryBits & _rayMask) == 0) return -1f;
            // The runtime has one collider per terrain polygon and queriesStartInColliders off, so a ray
            // that starts inside a block of terrain ignores it. Here the block is triangles: without this,
            // the ray hits the seams inside it (a rider passing a stone pier found ground on its diagonal).
            if (fixture.UserData is TerrainDef t && Geometry.PointInPoly(_rayFrom, t.pts)) return -1f;
            _hits.Add((fixture, point, normal, fraction));
            return 1f;
        }

        /// <summary>Every fixture the segment crosses, nearest first.</summary>
        public List<(Fixture f, Vector2 point, Vector2 normal, float frac)> RayAll(Vector2 a, Vector2 b, ushort mask)
        {
            _hits.Clear();
            _rayMask = mask;
            _rayFrom = C(a);
            if (Vector2.DistanceSquared(a, b) < 1e-8f) return _hits;
            world.RayCast(this, a, b);
            _hits.Sort((x, y) => x.frac.CompareTo(y.frac));
            return _hits;
        }

        public (Fixture f, Vector2 point, float frac)? RayFirst(Vector2 a, Vector2 b, ushort mask, bool includeSensors = false)
        {
            var all = RayAll(a, b, mask);
            foreach (var h in all) if (includeSensors || !h.f.IsSensor) return (h.f, h.point, h.frac);
            return null;
        }

        private class OverlapQuery : IQueryCallback
        {
            public readonly List<Fixture> found = new List<Fixture>();
            public ushort mask;
            public bool QueryCallback(Fixture fixture) { if ((fixture.Filter.CategoryBits & mask) != 0) found.Add(fixture); return true; }
        }

        public List<Fixture> Overlap(Vector2 centre, float radius, ushort mask)
        {
            var q = new OverlapQuery { mask = mask };
            var box = new Box2DSharp.Collision.AABB { LowerBound = centre - new Vector2(radius), UpperBound = centre + new Vector2(radius) };
            world.QueryAABB(q, box);
            return q.found;
        }

        /// <summary>The solid thing (terrain, piece, actor part) at a point, or null for open air.</summary>
        public object SolidAt(Vector2 p)
        {
            foreach (var f in Overlap(p, 0.01f, Cat.World | Cat.Piece | Cat.Actor))
                if (!f.IsSensor && f.TestPoint(p)) return f.UserData ?? f;
            return null;
        }

        public static float DistanceToFixture(Fixture f, Vector2 p)
        {
            var aabb = f.GetAABB(0);
            float dx = MathF.Max(MathF.Max(aabb.LowerBound.X - p.X, 0f), p.X - aabb.UpperBound.X);
            float dy = MathF.Max(MathF.Max(aabb.LowerBound.Y - p.Y, 0f), p.Y - aabb.UpperBound.Y);
            return MathF.Sqrt(dx * dx + dy * dy);
        }

        // ------------------------------------------------------------------ contacts
        public void BeginContact(Contact contact)
        {
            var fa = contact.FixtureA; var fb = contact.FixtureB;
            if (fa.IsSensor || fb.IsSensor) { SensorContact(fa, fb); return; }
            contact.GetWorldManifold(out var wm);
            Vector2 point = contact.Manifold.PointCount > 0 ? wm.Points[0] : (fa.Body.GetPosition() + fb.Body.GetPosition()) * 0.5f;
            Vector2 rel = fa.Body.GetLinearVelocityFromWorldPoint(point) - fb.Body.GetLinearVelocityFromWorldPoint(point);
            float speed = rel.Length();
            // Kinematic movers report their mover velocity (Mover.Velocity), as the runtime does.
            Vector2? normal = contact.Manifold.PointCount > 0 ? wm.Normal : (Vector2?)null;
            OnHit(fa, fb, speed, rel, point, normal);
            OnHit(fb, fa, speed, -rel, point, normal);
        }

        private void OnHit(Fixture self, Fixture other, float speed, Vector2 rel, Vector2 point, Vector2? normal)
        {
            switch (self.UserData)
            {
                case SimPiece p: PieceCollision(p, other, normal.HasValue ? MathF.Abs(Vector2.Dot(rel, normal.Value)) : speed, point); break;
                case SimActor a when self.Body == a.rag: a.RagdollHit(other, speed, rel, point); break;
                case ActorPart ap: ap.actor.StandingHit(other, point); break;
            }
        }

        private void SensorContact(Fixture fa, Fixture fb) { }

        public void EndContact(Contact contact) { }
        public void PreSolve(Contact contact, in Box2DSharp.Collision.Collider.Manifold oldManifold)
        {
            if (_ignore.Count == 0) return;
            var ba = contact.FixtureA.Body; var bb = contact.FixtureB.Body;
            object ua = contact.FixtureA.UserData, ub = contact.FixtureB.UserData;
            foreach (var (body, piece, until) in _ignore)
            {
                if (time > until) continue;
                if ((ba == body && ub == piece) || (bb == body && ua == piece)) { contact.SetEnabled(false); return; }
            }
        }

        private readonly List<(Body body, SimPiece piece, float until)> _ignore = new List<(Body, SimPiece, float)>();

        /// <summary>Whether a piece is carrying on past this character (Physics2D.IgnoreCollision in the runtime).</summary>
        public bool Ignoring(Body body, SimPiece piece)
        {
            foreach (var (b, p, until) in _ignore) if (b == body && p == piece && time <= until) return true;
            return false;
        }

        /// <summary>Lets a piece carry on past a character it has just hit (Actor.OnCollisionEnter2D).</summary>
        public void IgnorePair(Body body, SimPiece piece, float seconds)
        {
            _ignore.RemoveAll(x => x.until < time);
            _ignore.Add((body, piece, time + seconds));
        }

        private readonly List<(float at, Action action)> _timers = new List<(float, Action)>();
        public void After(float seconds, Action a) => _timers.Add((time + seconds, a));

        public static SimActor ActorOf(Fixture f) => f.UserData is ActorPart ap ? ap.actor : f.UserData as SimActor;
        public void PostSolve(Contact contact, in ContactImpulse impulse) { }

        // ------------------------------------------------------------------ the main step
        public void Step()
        {
            time += Dt;
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                if (time < _pending[i].at) continue;
                var p = _pending[i]; _pending.RemoveAt(i);
                Execute(p.action, p.cause);
            }
            for (int i = _timers.Count - 1; i >= 0; i--)
            {
                if (time < _timers[i].at) continue;
                var t = _timers[i]; _timers.RemoveAt(i);
                t.action();
            }
            foreach (var mv in movers) StepMover(mv);
            foreach (var z in zones) { z.clock += Dt; if (z.portalCooldown > 0f) z.portalCooldown -= Dt; RefreshZone(z); }
            for (int i = zones.Count - 1; i >= 0; i--) if (zones[i].expires > 0f && time > zones[i].expires) zones.RemoveAt(i);
            ApplyZonesToBodies();
            foreach (var a in actors) a.PreStep();
            world.Step(Dt, 8, 4);
            RunDeferred();
            for (int i = 0; i < pieces.Count; i++) StepPiece(pieces[i]);
            foreach (var s in switches) if (s.cooldown > 0f) s.cooldown -= Dt;
            PlateChecks();
            MoverActorContacts();
            foreach (var a in actors) a.PostStep();
            RunDeferred();
            if (AnythingHappening()) _calmSince = time;
            // MissionSession.TickClock: the clock runs from the first aim, through flight and aftermath.
            if (def.timeLimit > 0f && time >= def.timeLimit && !Complete) Fail("Out of time.");
        }

        private void RunDeferred()
        {
            for (int guard = 0; guard < 8 && _deferred.Count > 0; guard++)
            {
                var list = _deferred.ToArray();
                _deferred.Clear();
                foreach (var a in list) a();
            }
        }

        private bool AnythingHappening()
        {
            if (time < _activeUntil || _pending.Count > 0 || _timers.Count > 0) return true;
            foreach (var p in pieces)
            {
                if (p.destroyed || !p.Dynamic) continue;
                if (p.burning && p.maxHp > 0f) return true;
                var pos = p.body.GetPosition();
                if (p.body.IsAwake && p.body.LinearVelocity.LengthSquared() > 0.5f && pos.X > -5 && pos.X < def.size.x + 5 && pos.Y > -5) return true;
            }
            foreach (var a in actors) if (a.Busy) return true;
            return false;
        }

        // ------------------------------------------------------------------ movers (Game/World/Contraptions.cs Mover)
        private void StepMover(SimMover mv)
        {
            mv.velocity = Vector2.Zero;
            var body = mv.piece.body;
            if (!mv.running || mv.done || mv.def.path == null || mv.def.path.Length < 2 || time < mv.pausedUntil) { body.SetLinearVelocity(Vector2.Zero); mv.v = 0f; return; }
            if (mv.wait > 0f) { mv.wait -= Dt; body.SetLinearVelocity(Vector2.Zero); return; }
            Vector2 pos = body.GetPosition(), goal = V(mv.def.path[mv.target]);
            Vector2 to = goal - pos;
            bool stops = MoverMotion.StopsAt(mv.def, mv.target, mv.dir);
            if (mv.v == 0f || (mv.wakeTimer -= Dt) <= 0f) { mv.wakeTimer = 0.5f; WakeCargo(mv); }
            mv.v = MoverMotion.NextSpeed(mv.v, mv.def.speed, stops ? to.Length() : float.MaxValue, Dt, mv.cargo);
            float step = mv.v * Dt;
            if (to.Length() <= step)
            {
                body.SetLinearVelocity(to / Dt);
                mv.velocity = to / Dt;
                if (stops) mv.v = 0f;
                Advance(mv);
            }
            else
            {
                mv.velocity = Vector2.Normalize(to) * mv.v;
                body.SetLinearVelocity(mv.velocity);
            }
            body.IsAwake = true;
        }

        private void WakeCargo(SimMover mv)
        {
            var body = mv.piece.body;
            bool any = false; Box2DSharp.Collision.AABB box = default;
            foreach (var f in body.FixtureList) { var bb = f.GetAABB(0); if (!any) { box = bb; any = true; } else box.Combine(bb); }
            if (!any) return;
            var lo = box.LowerBound - new Vector2(0.1f, 0f); var hi = box.UpperBound + new Vector2(0.1f, 3f);
            foreach (var p in pieces)
            {
                if (!p.Dynamic || p.destroyed || p.body.IsAwake) continue;
                var q = p.body.GetPosition();
                if (q.X >= lo.X && q.X <= hi.X && q.Y >= lo.Y && q.Y <= hi.Y) p.body.IsAwake = true;
            }
        }

        private void Advance(SimMover mv)
        {
            mv.wait = mv.def.dwell;
            int n = mv.def.path.Length;
            switch (mv.def.mode)
            {
                case LoopMode.Loop:
                    mv.target++;
                    if (mv.target >= n) { mv.piece.body.SetTransform(V(mv.def.path[0]), mv.piece.body.GetAngle()); mv.target = 1; }
                    break;
                case LoopMode.Once:
                    if (mv.target >= n - 1) mv.done = true; else mv.target++;
                    break;
                default:
                    if (mv.target + mv.dir >= n || mv.target + mv.dir < 0) mv.dir = -mv.dir;
                    mv.target += mv.dir;
                    break;
            }
        }

        /// <summary>Box2D reports no kinematic–kinematic contacts; Unity's full kinematic contacts do. Emulate for movers vs living actors.</summary>
        private readonly HashSet<(SimPiece, SimActor)> _moverTouch = new HashSet<(SimPiece, SimActor)>();
        private void MoverActorContacts()
        {
            foreach (var mv in movers)
            {
                if (mv.velocity.LengthSquared() < 0.01f || mv.piece.Has(PieceFlags.Ghost)) continue; // ghosts are triggers
                var body = mv.piece.body;
                foreach (var f in body.FixtureList)
                {
                    var box = f.GetAABB(0);
                    foreach (var a in actors)
                    {
                        if (!a.Alive || a.Ragdolled || a.Caged) continue;
                        var key = (mv.piece, a);
                        bool overlap = a.Overlaps(box);
                        if (overlap && !_moverTouch.Contains(key)) { _moverTouch.Add(key); a.StandingHitByMover(mv.piece, mv.velocity); }
                        else if (!overlap) _moverTouch.Remove(key);
                    }
                }
            }
        }

        // ------------------------------------------------------------------ zones (Game/World/Zone.cs)
        private void RefreshZone(SimZone z)
        {
            bool on = z.switchedOn;
            if (on && z.def.onTime > 0f && z.def.offTime > 0f)
            {
                float cycle = z.def.onTime + z.def.offTime;
                on = (z.clock % cycle + cycle) % cycle < z.def.onTime;
            }
            z.active = on;
        }

        public struct ZoneSample { public float gravityScale, dragScale; public Vector2 wind; public bool water, lava, laser, fire, tar, electric, barrier; }

        public ZoneSample SampleZones(Vector2 p)
        {
            var s = new ZoneSample { gravityScale = gravityScale, dragScale = 1f, wind = V(def.wind) };
            foreach (var z in zones)
            {
                if (!z.active || !z.Contains(p)) continue;
                switch (z.def.kind)
                {
                    case ZoneKind.Wind: s.wind += V(z.def.force); break;
                    case ZoneKind.Water: s.water = true; s.dragScale = MathF.Max(s.dragScale, 60f); s.wind += V(z.def.force) * 0.5f; s.gravityScale *= 0.35f; break;
                    case ZoneKind.Lava: s.lava = true; break;
                    case ZoneKind.Laser: s.laser = true; break;
                    case ZoneKind.Fire: s.fire = true; break;
                    case ZoneKind.Tar: s.tar = true; break;
                    case ZoneKind.Electric: s.electric = true; break;
                    case ZoneKind.Gravity: s.gravityScale *= z.def.strength; break;
                    case ZoneKind.Barrier: s.barrier = true; break;
                }
            }
            return s;
        }

        private void ApplyZonesToBodies()
        {
            foreach (var z in zones)
            {
                if (!z.active) continue;
                foreach (var p in pieces)
                {
                    // A sleeping prop is left alone, and a prop is in the zone when its centre is (Zone.OnTriggerStay2D).
                    if (p.destroyed || !p.Dynamic || !p.body.IsAwake) continue;
                    var pos = p.body.GetWorldCenter();
                    if (!z.Contains(pos)) continue;
                    var b = p.body; float m = b.Mass;
                    switch (z.def.kind)
                    {
                        case ZoneKind.Wind: if (m < 4f) b.ApplyForceToCenter(V(z.def.force) * m * 0.6f, true); break;
                        case ZoneKind.Water:
                            if (p.burning) Extinguish(p);
                            float depth = Math.Clamp((z.y1 - pos.Y) / 1.2f, 0f, 1f);
                            float lift = Math.Clamp(1.25f / MathF.Max(0.3f, p.Density), 0f, 1.6f);
                            b.ApplyForceToCenter(new Vector2(0f, Balance.Gravity * m * lift * depth) + V(z.def.force) * m * 0.8f, true);
                            b.SetLinearVelocity(b.LinearVelocity * (1f - Math.Clamp(2.2f * Dt, 0f, 1f)));
                            b.SetAngularVelocity(b.AngularVelocity * (1f - Math.Clamp(2.5f * Dt, 0f, 1f)));
                            break;
                        case ZoneKind.Lava:
                            if (p.Has(PieceFlags.Flammable)) Ignite(p, p.CurrentCause(this));
                            if (p.Has(PieceFlags.Explosive)) DamagePiece(p, new Hit { amount = 20f, kind = DamageKind.Fire, cause = p.CurrentCause(this), point = pos, dir = Vector2.UnitY });
                            b.SetLinearVelocity(b.LinearVelocity * (1f - Math.Clamp(4f * Dt, 0f, 1f)));
                            b.ApplyForceToCenter(new Vector2(0f, Balance.Gravity * m * 0.7f), true);
                            break;
                        case ZoneKind.Laser: case ZoneKind.Electric:
                            if (p.Has(PieceFlags.Explosive) || p.Has(PieceFlags.Fragile)) DamagePiece(p, new Hit { amount = 10f, kind = DamageKind.Shock, cause = p.CurrentCause(this).IsPlayer ? p.CurrentCause(this) : ZoneCause(z), point = pos, dir = Vector2.UnitY });
                            break;
                        case ZoneKind.Fire:
                            var fc = p.CurrentCause(this).IsPlayer ? p.CurrentCause(this) : ZoneCause(z);
                            if (p.Has(PieceFlags.Flammable)) Ignite(p, fc);
                            if (p.Has(PieceFlags.Explosive)) DamagePiece(p, new Hit { amount = 5f, kind = DamageKind.Fire, cause = fc, point = pos, dir = Vector2.UnitY });
                            break;
                        case ZoneKind.Gravity: b.ApplyForceToCenter(new Vector2(0f, Balance.Gravity * m * (1f - z.def.strength)), true); break;
                        case ZoneKind.Tar: b.SetLinearVelocity(b.LinearVelocity * (1f - Math.Clamp(6f * Dt, 0f, 1f))); break;
                        case ZoneKind.Conveyor: b.ApplyForceToCenter(new Vector2((z.def.force.x - b.LinearVelocity.X) * m * 5f, 0f), true); break;
                    }
                }
            }
        }

        public void SpawnFirePool(Vector2 pos, float width, float seconds, Cause cause)
        {
            var d = new ZoneDef { id = "~fire" + zones.Count, kind = ZoneKind.Fire, pos = new V2(pos.X, pos.Y + 0.6f), size = new V2(width, 1.2f), active = true };
            var z = new SimZone { def = d, x0 = pos.X - width / 2, x1 = pos.X + width / 2, y0 = pos.Y, y1 = pos.Y + 1.2f, switchedOn = true, active = true, expires = time + seconds };
            if (cause.IsPlayer) z.cause = cause;
            zones.Add(z);
            NoteActivity(seconds);
        }

        // ------------------------------------------------------------------ switches
        public void TriggerSwitch(SimSwitch s, Cause cause)
        {
            if (s.locked || (s.used && s.def.oneShot) || s.cooldown > 0f) return;
            s.used = true; s.cooldown = 0.6f;
            log.Add($"{time:0.0}s switch {s.def.kind} {s.def.id}");
            RunActions(s.def.actions, cause.IsPlayer ? cause.Next() : cause);
            score.OnSwitch(C(s.Position), s.def.objective);
            if (s.def.objective) objectivesLeft = Math.Max(0, objectivesLeft - 1);
        }

        private void PlateChecks()
        {
            foreach (var s in switches)
            {
                if (s.def.kind != SwitchKind.PressurePlate && s.def.kind != SwitchKind.Tripwire && s.def.kind != SwitchKind.Button) continue;
                var c = s.Position + new Vector2(0f, s.oy);
                foreach (var f in Overlap(c, MathF.Max(s.hw, s.hh), Cat.Piece | Cat.Ragdoll | Cat.Actor))
                {
                    var b = f.Body;
                    if (b.BodyType == BodyType.StaticBody || f.IsSensor) continue;
                    if (s.carrier != null && b == s.carrier.body) continue;
                    var bb = f.GetAABB(0);
                    if (bb.UpperBound.X < c.X - s.hw || bb.LowerBound.X > c.X + s.hw || bb.UpperBound.Y < c.Y - s.hh || bb.LowerBound.Y > c.Y + s.hh) continue;
                    if (s.def.kind == SwitchKind.PressurePlate && b.BodyType == BodyType.DynamicBody && b.Mass < 0.4f) continue;
                    Vector2 carried = s.carrier != null ? (s.carrier.mover != null ? s.carrier.mover.velocity : s.carrier.body.LinearVelocity) : Vector2.Zero;
                    Vector2 bv = f.UserData is SimPiece mp && mp.mover != null ? mp.mover.velocity : ActorOf(f) is SimActor ma && ma.rag == null ? ma.body.LinearVelocity : b.LinearVelocity;
                    if (s.def.kind == SwitchKind.Button && (bv - carried).Length() < 1.5f) continue;
                    Cause cause = f.UserData is SimPiece p ? p.CurrentCause(this) : ActorOf(f) is SimActor a ? a.LastCause : Cause.None;
                    TriggerSwitch(s, cause);
                    break;
                }
            }
        }

        // ------------------------------------------------------------------ notifications (Level.cs)
        public void OnActorDown(SimActor a, Hit hit, bool headshot)
        {
            var info = a.info;
            score.OnKill(new KillInfo { basePoints = info.points, role = a.def.role, headshot = headshot, kind = hit.kind, cause = hit.cause, worldPos = C(a.Position + new Vector2(0, 1.6f)), name = info.name });
            log.Add($"{time:0.0}s {a.def.role} {a.def.kind} down ({hit.kind}{(hit.cause.IsPlayer ? ", shot " + hit.cause.shot + " +" + hit.cause.links : ", not the player")})");
            if (a.def.role == ActorRole.Target || a.def.role == ActorRole.Boss) targetsLeft = Math.Max(0, targetsLeft - 1);
            if (a.def.role == ActorRole.Hostage) Fail("A captive was lost.");
            NoteNoise(a.Position, 12f);
            NoteActivity(1.5f);
            if (targetsLeft == 0) foreach (var h in actors) if (h.def.role == ActorRole.Hostage && h.Alive && !h.Freed && !h.Caged) h.SetFree();
        }

        public void OnCaptiveFreed(SimActor a)
        {
            captivesLeft = Math.Max(0, captivesLeft - 1);
            score.OnHostageFreed(C(a.Position));
            log.Add($"{time:0.0}s captive {a.def.kind} freed");
        }

        public void OnActorEscaped(SimActor a)
        {
            if (a.def.role == ActorRole.Target || a.def.role == ActorRole.Boss) Fail(a.info.name + " got away.");
        }

        public void NoteNoise(Vector2 pos, float radius)
        {
            foreach (var a in actors) if (a.Alive && Vector2.Distance(a.Position, pos) <= radius) a.Alert(pos);
        }

        public void Taunt(string s) => log.Add($"{time:0.0}s boss: {s}");
    }

    /// <summary>A damaging event (Game/World/Piece.cs Hit).</summary>
    public struct Hit
    {
        public float amount; public DamageKind kind; public Cause cause; public Vector2 point, dir; public float impulse; public ArrowType arrow; public BodyPart part;
    }
}
