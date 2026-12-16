using System;
using System.Collections.Generic;

namespace ArrowDynamics.Core
{
    /// <summary>
    /// Fluent authoring API for missions. Conventions, all in world metres (+x right, +y up):
    ///   * Terrain (Ground, Ceiling, Solid, Block, Platform, Wall) is static and indestructible.
    ///   * Pieces (Prop, Box, Ball) are placed by BOTTOM-CENTRE: Prop("crate", 20, 4) rests on a
    ///     floor at y = 4 with its centre at x = 20.
    ///   * Actors are placed by their feet.
    ///   * Zones are given as two corners (x0, y0, x1, y1).
    /// Every fluent call returns a small handle so wiring reads naturally:
    ///   var keg = m.Prop("powder_keg", 40, 6);
    ///   m.Lever(12, 5).Does(keg, Verb.Detonate);
    /// </summary>
    public sealed partial class MissionBuilder
    {
        public readonly MissionDef def = new MissionDef();
        private int _auto;

        public MissionBuilder(string title, MissionType type)
        {
            def.title = title;
            def.type = type;
        }

        private string NextId(string prefix) => prefix + (++_auto);

        // ------------------------------------------------------------------ meta
        public MissionBuilder Summary(string text) { def.summary = text; return this; }
        public MissionBuilder Brief(string who, string text) { def.brief.Add(new LineDef { who = who, text = text }); return this; }
        public MissionBuilder Outro(string who, string text) { def.outro.Add(new LineDef { who = who, text = text }); return this; }
        public MissionBuilder Hint(string text) { def.hint = text; return this; }
        public MissionBuilder Tutorial(string id) { def.tutorial = id; return this; }
        public MissionBuilder Size(float w, float h) { def.size = new V2(w, h); return this; }
        public MissionBuilder Archer(float x, float y) { def.archer = new V2(x, y); return this; }
        public MissionBuilder Quiver(int arrows) { def.quiver = arrows; return this; }
        public MissionBuilder Wind(float x, float y) { def.wind = new V2(x, y); return this; }
        public MissionBuilder Time(TimeOfDay t) { def.time = t; return this; }
        public MissionBuilder Weather(Weather w) { def.weather = w; return this; }
        public MissionBuilder TimeLimit(float seconds) { def.timeLimit = seconds; return this; }
        public MissionBuilder BossName(string name) { def.bossName = name; return this; }

        public MissionBuilder Optional(OptKind kind, int n = 0)
        {
            def.optionals.Add(new OptionalDef { kind = kind, n = n });
            return this;
        }

        // ------------------------------------------------------------------ terrain
        private static V2[] Pts(float[] xy)
        {
            if (xy.Length < 2 || (xy.Length & 1) != 0) throw new ArgumentException("Coordinate list must be x,y pairs.");
            var pts = new V2[xy.Length / 2];
            for (int i = 0; i < pts.Length; i++) pts[i] = new V2(xy[i * 2], xy[i * 2 + 1]);
            return pts;
        }

        /// <summary>
        /// Ground surface as a left-to-right polyline (x never decreases; repeat an x for a cliff).
        /// Everything beneath it is solid.
        /// </summary>
        public MissionBuilder Ground(params float[] xy) => Ground(Mat.Dirt, xy);

        public MissionBuilder Ground(Mat mat, params float[] xy)
        {
            var s = Pts(xy);
            var pts = new V2[s.Length + 2];
            Array.Copy(s, pts, s.Length);
            pts[s.Length] = new V2(s[s.Length - 1].x, -8f);
            pts[s.Length + 1] = new V2(s[0].x, -8f);
            def.terrain.Add(new TerrainDef { pts = pts, mat = mat });
            return this;
        }

        /// <summary>Cave roof as a left-to-right polyline; everything above it is solid rock.</summary>
        public MissionBuilder Ceiling(params float[] xy) => Ceiling(Mat.Stone, xy);

        public MissionBuilder Ceiling(Mat mat, params float[] xy)
        {
            var s = Pts(xy);
            float top = def.size.y + 8f;
            var pts = new V2[s.Length + 2];
            Array.Copy(s, pts, s.Length);
            pts[s.Length] = new V2(s[s.Length - 1].x, top);
            pts[s.Length + 1] = new V2(s[0].x, top);
            def.terrain.Add(new TerrainDef { pts = pts, mat = mat });
            return this;
        }

        /// <summary>Arbitrary solid polygon (closed automatically, any winding, must not self-intersect).</summary>
        public MissionBuilder Solid(Mat mat, params float[] xy)
        {
            def.terrain.Add(new TerrainDef { pts = Pts(xy), mat = mat });
            return this;
        }

        /// <summary>Non-solid painted polygon: building interiors, distant cave walls.</summary>
        public MissionBuilder Backdrop(Mat mat, params float[] xy)
        {
            def.terrain.Add(new TerrainDef { pts = Pts(xy), mat = mat, backdrop = true });
            return this;
        }

        /// <summary>Solid axis-aligned rectangle from corner (x0, y0) to corner (x1, y1).</summary>
        public MissionBuilder Block(Mat mat, float x0, float y0, float x1, float y1)
        {
            float l = Math.Min(x0, x1), r = Math.Max(x0, x1), b = Math.Min(y0, y1), t = Math.Max(y0, y1);
            def.terrain.Add(new TerrainDef { pts = new[] { new V2(l, b), new V2(l, t), new V2(r, t), new V2(r, b) }, mat = mat });
            return this;
        }

        /// <summary>Static ledge spanning x0..x1 whose walkable top is at <paramref name="yTop"/>.</summary>
        public MissionBuilder Platform(Mat mat, float x0, float x1, float yTop, float thickness = 0.5f)
            => Block(mat, x0, yTop - thickness, x1, yTop);

        /// <summary>Static vertical wall centred on x, from y0 up to y1.</summary>
        public MissionBuilder Wall(Mat mat, float x, float y0, float y1, float thickness = 1f)
            => Block(mat, x - thickness * 0.5f, y0, x + thickness * 0.5f, y1);

        // ------------------------------------------------------------------ pieces
        /// <summary>A catalogue prop resting at (x, baseY).</summary>
        public PieceRef Prop(string skin, float x, float baseY)
        {
            var info = PropCatalog.Get(skin);
            if (info == null) throw new ArgumentException("Unknown prop skin '" + skin + "'. See PropCatalog.");
            var p = new PieceDef
            {
                id = NextId("p"), skin = skin, shape = info.shape, size = info.size, radius = info.radius,
                mat = info.mat, hp = info.hp, body = info.body, flags = info.flags, density = info.density,
                blastRadius = info.blastRadius,
            };
            p.pos = new V2(x, baseY + (info.shape == Shape.Circle ? info.radius : info.size.y * 0.5f));
            def.pieces.Add(p);
            return new PieceRef(this, p);
        }

        /// <summary>A plain material box resting at (x, baseY). Dynamic by default.</summary>
        public PieceRef Box(Mat mat, float x, float baseY, float w, float h)
        {
            var p = new PieceDef { id = NextId("p"), shape = Shape.Box, size = new V2(w, h), mat = mat, body = BodyKind.Dynamic, pos = new V2(x, baseY + h * 0.5f), hp = DefaultHp(mat, w * h) };
            def.pieces.Add(p);
            return new PieceRef(this, p);
        }

        /// <summary>A plain material ball resting at (x, baseY). Dynamic by default.</summary>
        public PieceRef Ball(Mat mat, float x, float baseY, float radius)
        {
            var p = new PieceDef { id = NextId("p"), shape = Shape.Circle, radius = radius, size = new V2(radius * 2f, radius * 2f), mat = mat, body = BodyKind.Dynamic, pos = new V2(x, baseY + radius), hp = DefaultHp(mat, radius * radius * 3.14f) };
            def.pieces.Add(p);
            return new PieceRef(this, p);
        }

        /// <summary>A convex polygon piece. Points are world-space; the piece origin is their centroid.</summary>
        public PieceRef Poly(Mat mat, params float[] xy)
        {
            var w = Pts(xy);
            V2 c = V2.Zero;
            for (int i = 0; i < w.Length; i++) c += w[i];
            c = c / w.Length;
            var local = new V2[w.Length];
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            for (int i = 0; i < w.Length; i++)
            {
                local[i] = w[i] - c;
                minX = Math.Min(minX, local[i].x); maxX = Math.Max(maxX, local[i].x);
                minY = Math.Min(minY, local[i].y); maxY = Math.Max(maxY, local[i].y);
            }
            var p = new PieceDef { id = NextId("p"), shape = Shape.Poly, pts = local, size = new V2(maxX - minX, maxY - minY), mat = mat, body = BodyKind.Dynamic, pos = c, hp = DefaultHp(mat, (maxX - minX) * (maxY - minY) * 0.5f) };
            def.pieces.Add(p);
            return new PieceRef(this, p);
        }

        private static float DefaultHp(Mat mat, float area)
        {
            switch (mat)
            {
                case Mat.Glass: return 5f;
                case Mat.Cloth: return 12f;
                case Mat.Wood: return 12f + area * 12f;
                case Mat.Bone: return 12f + area * 10f;
                case Mat.Ice: return 10f + area * 10f;
                case Mat.Stone: return 40f + area * 30f;
                default: return 0f; // metal, crystal, dirt: indestructible unless Hp() says otherwise
            }
        }

        // ------------------------------------------------------------------ ropes & hinges
        /// <summary>Rope from a fixed world point to the top-centre of a piece.</summary>
        public RopeRef Rope(float ax, float ay, PieceRef to)
            => Rope(null, ax, ay, to, to.def.pos.x, to.Top);

        /// <summary>Rope between two anchors. Pass null for a piece to fix that end to the world.</summary>
        public RopeRef Rope(PieceRef a, float ax, float ay, PieceRef b, float bx, float by)
        {
            var r = new RopeDef { id = NextId("r"), pieceA = a?.def.id, pieceB = b?.def.id, a = new V2(ax, ay), b = new V2(bx, by) };
            def.ropes.Add(r);
            return new RopeRef(r);
        }

        /// <summary>Pins a piece to the world at a point; it swings freely about it.</summary>
        public HingeRef Hinge(PieceRef piece, float x, float y)
        {
            var h = new HingeDef { id = NextId("h"), pieceA = piece.def.id, anchor = new V2(x, y) };
            if (piece.def.body == BodyKind.Static) piece.def.body = BodyKind.Dynamic;
            def.hinges.Add(h);
            return new HingeRef(h);
        }

        /// <summary>Hinges two pieces together at a point.</summary>
        public HingeRef Hinge(PieceRef a, PieceRef b, float x, float y)
        {
            var h = new HingeDef { id = NextId("h"), pieceA = a.def.id, pieceB = b.def.id, anchor = new V2(x, y) };
            def.hinges.Add(h);
            return new HingeRef(h);
        }

        // ------------------------------------------------------------------ zones
        private ZoneRef Zone(ZoneKind kind, float x0, float y0, float x1, float y1)
        {
            var z = new ZoneDef
            {
                id = NextId("z"), kind = kind,
                pos = new V2((x0 + x1) * 0.5f, (y0 + y1) * 0.5f),
                size = new V2(Math.Abs(x1 - x0), Math.Abs(y1 - y0)),
            };
            def.zones.Add(z);
            return new ZoneRef(z);
        }

        /// <summary>Wind / fan / updraft. (fx, fy) is acceleration in m/s²; 6–14 is noticeable to strong.</summary>
        public ZoneRef Wind(float x0, float y0, float x1, float y1, float fx, float fy)
        { var z = Zone(ZoneKind.Wind, x0, y0, x1, y1); z.def.force = new V2(fx, fy); return z; }

        /// <summary>Water with an optional horizontal current (m/s²).</summary>
        public ZoneRef Water(float x0, float y0, float x1, float y1, float current = 0f)
        { var z = Zone(ZoneKind.Water, x0, y0, x1, y1); z.def.force = new V2(current, 0f); return z; }

        public ZoneRef Lava(float x0, float y0, float x1, float y1) => Zone(ZoneKind.Lava, x0, y0, x1, y1);
        public ZoneRef Laser(float x0, float y0, float x1, float y1) => Zone(ZoneKind.Laser, x0, y0, x1, y1);
        public ZoneRef Fire(float x0, float y0, float x1, float y1) => Zone(ZoneKind.Fire, x0, y0, x1, y1);
        public ZoneRef Tar(float x0, float y0, float x1, float y1) => Zone(ZoneKind.Tar, x0, y0, x1, y1);
        public ZoneRef Electric(float x0, float y0, float x1, float y1) => Zone(ZoneKind.Electric, x0, y0, x1, y1);
        public ZoneRef Barrier(float x0, float y0, float x1, float y1) => Zone(ZoneKind.Barrier, x0, y0, x1, y1);

        /// <summary>Gravity multiplier inside the area: 0.2 floaty, 0 weightless, negative inverted.</summary>
        public ZoneRef Gravity(float x0, float y0, float x1, float y1, float scale)
        { var z = Zone(ZoneKind.Gravity, x0, y0, x1, y1); z.def.strength = scale; return z; }

        /// <summary>Conveyor surface pushing things along x at the given speed (m/s).</summary>
        public ZoneRef Conveyor(float x0, float y0, float x1, float y1, float speed)
        { var z = Zone(ZoneKind.Conveyor, x0, y0, x1, y1); z.def.force = new V2(speed, 0f); return z; }

        /// <summary>A linked pair of portals, each 1.2 × 3 m, centred on the given points. Returns the entry.</summary>
        public ZoneRef Portal(float ax, float ay, float bx, float by)
        {
            var a = Zone(ZoneKind.Portal, ax - 0.6f, ay - 1.5f, ax + 0.6f, ay + 1.5f);
            var b = Zone(ZoneKind.Portal, bx - 0.6f, by - 1.5f, bx + 0.6f, by + 1.5f);
            a.def.link = b.def.id;
            b.def.link = a.def.id;
            return a;
        }

        /// <summary>A handle on a zone created earlier, by id (e.g. a portal's exit: <c>entry.def.link</c>).</summary>
        public ZoneRef ZoneById(string id)
        {
            foreach (var z in def.zones) if (z.id == id) return new ZoneRef(z);
            throw new ArgumentException("No zone with id '" + id + "'.");
        }

        // ------------------------------------------------------------------ switches
        private SwitchRef Switch(SwitchKind kind, float x, float y)
        {
            var s = new SwitchDef { id = NextId("s"), kind = kind, pos = new V2(x, y) };
            def.switches.Add(s);
            return new SwitchRef(s);
        }

        /// <summary>Lever: flips when an arrow hits it. (x, y) is its base.</summary>
        public SwitchRef Lever(float x, float y) => Switch(SwitchKind.Lever, x, y);
        /// <summary>Wall button: pressed by an arrow or anything that bumps it.</summary>
        public SwitchRef Button(float x, float y) => Switch(SwitchKind.Button, x, y);
        /// <summary>Floor plate: triggered by weight landing on it (bodies or actors).</summary>
        public SwitchRef Plate(float x, float y) => Switch(SwitchKind.PressurePlate, x, y);
        /// <summary>Round hanging target: rings when shot.</summary>
        public SwitchRef Gong(float x, float y) => Switch(SwitchKind.Gong, x, y);
        /// <summary>Tripwire: triggered by an arrow or body passing through a 0.3 × 2 m gap at (x, y).</summary>
        public SwitchRef Tripwire(float x, float y) => Switch(SwitchKind.Tripwire, x, y);

        // ------------------------------------------------------------------ actors
        private ActorRef Actor(string kind, float x, float y, ActorRole role)
        {
            if (ActorCatalog.Get(kind) == null) throw new ArgumentException("Unknown actor kind '" + kind + "'. See ActorCatalog.");
            var a = new ActorDef { id = NextId("a"), kind = kind, pos = new V2(x, y), role = role, faceLeft = x > def.archer.x };
            def.actors.Add(a);
            return new ActorRef(a);
        }

        /// <summary>Must be eliminated.</summary>
        public ActorRef Target(string kind, float x, float y) => Actor(kind, x, y, ActorRole.Target);
        /// <summary>Hostile, optional.</summary>
        public ActorRef Guard(string kind, float x, float y) => Actor(kind, x, y, ActorRole.Guard);
        /// <summary>Bystander. Harming them is penalised.</summary>
        public ActorRef Civilian(string kind, float x, float y) => Actor(kind, x, y, ActorRole.Civilian);
        /// <summary>Captive: must be freed (open their cage, or clear every target) and must survive.</summary>
        public ActorRef Hostage(string kind, float x, float y) => Actor(kind, x, y, ActorRole.Hostage);
        public ActorRef Boss(string kind, float x, float y)
        {
            var a = Actor(kind, x, y, ActorRole.Boss);
            if (def.bossName == null) def.bossName = ActorCatalog.Get(kind).name;
            return a;
        }

        /// <summary>A captive locked inside a cage piece; they ride with it and walk free when it breaks.</summary>
        public ActorRef Captive(string kind, PieceRef cage)
        {
            var a = Actor(kind, cage.def.pos.x, cage.def.pos.y - cage.def.size.y * 0.5f + 0.15f, ActorRole.Hostage);
            a.def.on = cage.def.id;
            a.def.behaviour = Behaviour.Idle;
            return a;
        }

        // ------------------------------------------------------------------ pickups, scenery
        public MissionBuilder Focus(float x, float y) { def.pickups.Add(new PickupDef { kind = PickupKind.Focus, pos = new V2(x, y) }); return this; }
        public MissionBuilder Coin(float x, float y) { def.pickups.Add(new PickupDef { kind = PickupKind.Coin, pos = new V2(x, y) }); return this; }
        public MissionBuilder Boost(float x, float y) { def.pickups.Add(new PickupDef { kind = PickupKind.Boost, pos = new V2(x, y) }); return this; }
        /// <summary>The mission's hidden collectible. Exactly one per mission.</summary>
        public MissionBuilder Relic(float x, float y) { def.pickups.Add(new PickupDef { kind = PickupKind.Relic, pos = new V2(x, y) }); return this; }

        /// <summary>A trail of coins along a line: breadcrumbs towards an interesting flight path.</summary>
        public MissionBuilder Coins(float x0, float y0, float x1, float y1, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float t = count == 1 ? 0.5f : i / (float)(count - 1);
                Coin(x0 + (x1 - x0) * t, y0 + (y1 - y0) * t);
            }
            return this;
        }

        /// <summary>Scenery sprite resting at (x, baseY). layer: -2 far, -1 behind actors, 1 foreground.</summary>
        public MissionBuilder Decor(string skin, float x, float baseY, float scale = 1f, int layer = -1, bool flip = false)
        {
            var info = PropCatalog.GetDecor(skin);
            if (info == null) throw new ArgumentException("Unknown decor skin '" + skin + "'. See PropCatalog.");
            def.decor.Add(new DecorDef { skin = skin, pos = new V2(x, baseY + info.size.y * scale * 0.5f), scale = scale, layer = layer, flip = flip });
            return this;
        }

        /// <summary>Ambient creatures that startle when things get loud.</summary>
        public MissionBuilder Wildlife(string kind, float x, float y, int count = 1)
        {
            def.wildlife.Add(new WildlifeDef { kind = kind, pos = new V2(x, y), count = count });
            return this;
        }

        /// <summary>
        /// Snap scenery into place when building (see DecorRules.Settle). Tools switch it off to
        /// report what the authored data got wrong.
        /// </summary>
        public static bool AutoSettleDecor = true;

        public MissionDef Build()
        {
            if (AutoSettleDecor) DecorRules.Settle(def);
            return def;
        }
    }

    // ------------------------------------------------------------------------------------ handles

    public sealed class PieceRef
    {
        private readonly MissionBuilder _m;
        public readonly PieceDef def;
        /// <summary>The rope created by a Hang() set piece, if any.</summary>
        public RopeRef rope;

        internal PieceRef(MissionBuilder m, PieceDef d) { _m = m; def = d; }

        public static implicit operator string(PieceRef r) => r.def.id;

        public float X => def.pos.x;
        public float Y => def.pos.y;
        public float Top => def.pos.y + (def.shape == Shape.Circle ? def.radius : def.size.y * 0.5f);
        public float Bottom => def.pos.y - (def.shape == Shape.Circle ? def.radius : def.size.y * 0.5f);
        public float Left => def.pos.x - def.size.x * 0.5f;
        public float Right => def.pos.x + def.size.x * 0.5f;

        public PieceRef Id(string id) { def.id = id; return this; }
        public PieceRef Static() { def.body = BodyKind.Static; return this; }
        public PieceRef Dynamic() { def.body = BodyKind.Dynamic; return this; }
        public PieceRef Kinematic() { def.body = BodyKind.Kinematic; return this; }
        public PieceRef Hp(float hp) { def.hp = hp; return this; }
        public PieceRef Unbreakable() { def.hp = 0f; return this; }
        public PieceRef Density(float d) { def.density = d; return this; }
        public PieceRef Rot(float degrees) { def.rot = degrees; return this; }
        public PieceRef Skin(string skin) { def.skin = skin; return this; }
        public PieceRef Layer(int layer) { def.layer = layer; return this; }
        public PieceRef Flag(PieceFlags f) { def.flags |= f; return this; }
        public PieceRef Unflag(PieceFlags f) { def.flags &= ~f; return this; }
        public PieceRef Objective() => Flag(PieceFlags.Objective);
        public PieceRef Protected() => Flag(PieceFlags.Protected);
        public PieceRef Flammable() => Flag(PieceFlags.Flammable);
        public PieceRef Fragile() => Flag(PieceFlags.Fragile);
        public PieceRef Heavy() => Flag(PieceFlags.Heavy);
        public PieceRef Hazard() => Flag(PieceFlags.Hazard);
        public PieceRef Precarious() { def.body = BodyKind.Static; return Flag(PieceFlags.Precarious); }
        public PieceRef Explosive(float radius = 4f) { def.blastRadius = radius; return Flag(PieceFlags.Explosive); }

        /// <summary>Carried by another piece (usually one with a Path).</summary>
        public PieceRef On(PieceRef carrier) { def.on = carrier.def.id; return this; }

        /// <summary>
        /// Makes this a kinematic mover visiting the given world points (piece centres) after its
        /// starting position.
        /// </summary>
        public PieceRef Path(float speed, LoopMode mode, params float[] xy)
        {
            def.body = BodyKind.Kinematic;
            var pts = new List<V2> { def.pos };
            for (int i = 0; i + 1 < xy.Length; i += 2) pts.Add(new V2(xy[i], xy[i + 1]));
            _m.def.movers.RemoveAll(mv => mv.pieceId == def.id);
            _m.def.movers.Add(new MoverDef { pieceId = def.id, path = pts.ToArray(), speed = speed, mode = mode });
            return this;
        }

        private MoverDef Mover()
        {
            foreach (var mv in _m.def.movers) if (mv.pieceId == def.id) return mv;
            throw new InvalidOperationException("Call Path() before configuring the mover.");
        }

        /// <summary>Mover waits for a Start / Toggle action.</summary>
        public PieceRef Stopped() { Mover().startActive = false; return this; }
        public PieceRef Dwell(float seconds) { Mover().dwell = seconds; return this; }
    }

    public sealed class RopeRef
    {
        public readonly RopeDef def;
        internal RopeRef(RopeDef d) { def = d; }
        public static implicit operator string(RopeRef r) => r.def.id;
        public RopeRef Id(string id) { def.id = id; return this; }
        public RopeRef Chain() { def.chain = true; return this; }
        public RopeRef Slack(float fraction) { def.slack = fraction; return this; }
    }

    public sealed class HingeRef
    {
        public readonly HingeDef def;
        internal HingeRef(HingeDef d) { def = d; }
        public static implicit operator string(HingeRef r) => r.def.id;
        public HingeRef Id(string id) { def.id = id; return this; }
        /// <remarks>
        /// The engine measures a hinge's angle from the piece to what it hangs on, which runs
        /// opposite to the piece's own rotation. A one-sided range is easy to get backwards and
        /// then silently pins the piece: keep ranges symmetric unless the piece must be stopped
        /// on one side, and check one-sided ranges with tools/Playtest (mech or pull).
        /// </remarks>
        public HingeRef Limits(float minDeg, float maxDeg) { def.useLimits = true; def.minAngle = minDeg; def.maxAngle = maxDeg; return this; }
        public HingeRef Motor(float degPerSecond) { def.motorSpeed = degPerSecond; return this; }
        /// <summary>Held rigid until something sends it a Release.</summary>
        public HingeRef Latched() { def.latched = true; return this; }
        public HingeRef Breakable(float force = 400f) { def.breakForce = force; return this; }
    }

    public sealed class ZoneRef
    {
        public readonly ZoneDef def;
        internal ZoneRef(ZoneDef d) { def = d; }
        public static implicit operator string(ZoneRef r) => r.def.id;
        public ZoneRef Id(string id) { def.id = id; return this; }
        /// <summary>Starts inactive; wire a switch to Enable / Toggle it.</summary>
        public ZoneRef Off() { def.active = false; return this; }
        /// <summary>Cycles on and off. Phase (seconds) offsets it against its neighbours.</summary>
        public ZoneRef Blink(float on, float off, float phase = 0f) { def.onTime = on; def.offTime = off; def.phase = phase; return this; }
        public ZoneRef Strength(float s) { def.strength = s; return this; }
    }

    public sealed class SwitchRef
    {
        public readonly SwitchDef def;
        internal SwitchRef(SwitchDef d) { def = d; }
        public static implicit operator string(SwitchRef r) => r.def.id;
        public SwitchRef Id(string id) { def.id = id; return this; }

        /// <summary>Adds an action. <paramref name="target"/> is any handle or id.</summary>
        public SwitchRef Does(string target, Verb verb, float delay = 0f)
        {
            var list = new List<ActionDef>(def.actions) { new ActionDef { target = target, verb = verb, delay = delay } };
            def.actions = list.ToArray();
            return this;
        }

        /// <summary>Can be triggered again and again (default is once).</summary>
        public SwitchRef Repeatable() { def.oneShot = false; return this; }
        /// <summary>Triggering it is a mission objective.</summary>
        public SwitchRef Objective() { def.objective = true; return this; }
        public SwitchRef Rot(float degrees) { def.rot = degrees; return this; }
        public SwitchRef On(PieceRef carrier) { def.on = carrier.def.id; return this; }
    }

    public sealed class ActorRef
    {
        public readonly ActorDef def;
        internal ActorRef(ActorDef d) { def = d; }
        public static implicit operator string(ActorRef r) => r.def.id;
        public ActorRef Id(string id) { def.id = id; return this; }
        public ActorRef FaceRight() { def.faceLeft = false; return this; }
        public ActorRef FaceLeft() { def.faceLeft = true; return this; }
        public ActorRef Patrol(float minX, float maxX) { def.behaviour = Behaviour.Patrol; def.patrolMin = Math.Min(minX, maxX); def.patrolMax = Math.Max(minX, maxX); return this; }
        public ActorRef Sleep() { def.behaviour = Behaviour.Sleep; return this; }
        public ActorRef Sit() { def.behaviour = Behaviour.Sit; return this; }
        public ActorRef Sentry() { def.behaviour = Behaviour.Sentry; return this; }
        public ActorRef Busy() { def.behaviour = Behaviour.Busy; return this; }
        /// <summary>Walks to exitX and escapes (mission failure for a Target) unless stopped.</summary>
        public ActorRef March(float exitX, float delay = 0f, float speed = 0f) { def.behaviour = Behaviour.March; def.exitX = exitX; def.delay = delay; def.speed = speed; return this; }
        public ActorRef Speed(float s) { def.speed = s; return this; }
        public ActorRef Shield() { def.shield = true; return this; }
        public ActorRef Hp(float hp) { def.hp = hp; return this; }
        public ActorRef Bark(string line) { def.bark = line; return this; }
        /// <summary>Stands on / rides a piece (train roofs, hover pads, scaffolds).</summary>
        public ActorRef On(PieceRef carrier) { def.on = carrier.def.id; return this; }

        /// <summary>Boss phase: when health falls to the fraction, say the taunt and fire the actions.</summary>
        public ActorRef Phase(float hpFraction, string taunt, params ActionDef[] actions)
        {
            var list = new List<BossPhaseDef>(def.phases ?? new BossPhaseDef[0]) { new BossPhaseDef { hpFraction = hpFraction, taunt = taunt, actions = actions ?? new ActionDef[0] } };
            def.phases = list.ToArray();
            return this;
        }
    }

    /// <summary>Shorthand for building actions outside a switch (boss phases).</summary>
    public static class Act
    {
        public static ActionDef Do(string target, Verb verb, float delay = 0f) => new ActionDef { target = target, verb = verb, delay = delay };
    }
}
