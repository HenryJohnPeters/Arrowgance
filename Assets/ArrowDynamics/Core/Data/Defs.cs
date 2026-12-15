using System;
using System.Collections.Generic;

namespace ArrowDynamics.Core
{
    // ---------------------------------------------------------------------------------------------
    //  Mission data model.
    //  A MissionDef is a complete, engine-independent description of a level: geometry, physics
    //  pieces, ropes, joints, movers, zones, switches, actors and objectives. Missions are authored
    //  in C# through MissionBuilder (see Dsl/) and turned into live objects by the Game assembly.
    //  All coordinates are world units (metres), +x right, +y up, origin at the level's bottom-left.
    // ---------------------------------------------------------------------------------------------

    public enum Mat { Wood, Stone, Metal, Glass, Dirt, Flesh, Cloth, Ice, Bone, Crystal }

    public enum Shape { Box, Circle, Poly }

    public enum BodyKind { Static, Dynamic, Kinematic }

    [Flags]
    public enum PieceFlags
    {
        None = 0,
        /// <summary>Can catch fire, burns down over time and spreads to flammable neighbours.</summary>
        Flammable = 1 << 0,
        /// <summary>Detonates when damaged, burnt or shocked.</summary>
        Explosive = 1 << 1,
        /// <summary>Shatters on any arrow hit or firm knock; arrows pass through.</summary>
        Fragile = 1 << 2,
        /// <summary>Lethal to actors on contact (spikes, blades, hot coals).</summary>
        Hazard = 1 << 3,
        /// <summary>Must be destroyed to complete the mission.</summary>
        Objective = 1 << 4,
        /// <summary>Open flame: ignites flammables that touch it and arrows that fly through it.</summary>
        Igniter = 1 << 5,
        /// <summary>Static until struck or shaken by a nearby blast, then falls (stalactites, loose masonry).</summary>
        Precarious = 1 << 6,
        /// <summary>Arrows and actors ignore it; purely visual physics (cloth, foliage).</summary>
        Ghost = 1 << 7,
        /// <summary>Extra crushing damage when it lands on something.</summary>
        Heavy = 1 << 8,
        /// <summary>Electrified: shocks actors in contact and charges arrows that touch it.</summary>
        Electrified = 1 << 9,
        /// <summary>Holds hostages. Occupants are released, unharmed, when it breaks or is opened.</summary>
        Cage = 1 << 10,
        /// <summary>Must survive: mission fails if it is destroyed (hostage wagons, priceless vases).</summary>
        Protected = 1 << 11,
        /// <summary>Releases a frost burst when destroyed (coolant tanks).</summary>
        Cryo = 1 << 12,
    }

    [Serializable]
    public sealed class TerrainDef
    {
        /// <summary>Closed simple polygon, any winding.</summary>
        public V2[] pts;
        public Mat mat = Mat.Dirt;
        /// <summary>Optional visual override; defaults to the era's terrain skin for the material.</summary>
        public string skin;
        /// <summary>Drawn but not solid (distant cave walls, building interiors).</summary>
        public bool backdrop;
    }

    [Serializable]
    public sealed class PieceDef
    {
        public string id;
        /// <summary>Catalogue skin (see PropCatalog) or null for a plain material-textured shape.</summary>
        public string skin;
        public Shape shape = Shape.Box;
        public V2 pos;
        public float rot;
        public V2 size = V2.One;
        public float radius = 0.5f;
        public V2[] pts;
        public BodyKind body = BodyKind.Static;
        public Mat mat = Mat.Wood;
        /// <summary>Hit points; 0 means indestructible.</summary>
        public float hp;
        /// <summary>Mass per square unit; 0 uses the material default.</summary>
        public float density;
        public PieceFlags flags;
        /// <summary>Blast radius for explosive pieces; 0 uses the default.</summary>
        public float blastRadius;
        /// <summary>Id of a piece this one rides on (carried by its mover).</summary>
        public string on;
        /// <summary>-1 behind actors, 0 normal, 1 in front.</summary>
        public int layer;

        public bool Has(PieceFlags f) => (flags & f) != 0;
    }

    [Serializable]
    public sealed class RopeDef
    {
        public string id;
        /// <summary>Piece ids; null/empty means the anchor is fixed to the world.</summary>
        public string pieceA;
        public string pieceB;
        /// <summary>World-space anchor points at build time.</summary>
        public V2 a;
        public V2 b;
        /// <summary>Extra length as a fraction of the anchor distance (0 = taut).</summary>
        public float slack;
        /// <summary>Metal chain: only explosive, piercing or very fast arrows sever it.</summary>
        public bool chain;
    }

    [Serializable]
    public sealed class HingeDef
    {
        public string id;
        public string pieceA;
        /// <summary>Null/empty hinges pieceA to the world.</summary>
        public string pieceB;
        public V2 anchor;
        public bool useLimits;
        public float minAngle;
        public float maxAngle;
        /// <summary>Degrees per second; 0 = free swinging.</summary>
        public float motorSpeed;
        /// <summary>Held rigid until a Release action (catapult latches, trapdoors, drawbridges).</summary>
        public bool latched;
        /// <summary>Force at which the joint snaps; 0 = unbreakable.</summary>
        public float breakForce;
    }

    public enum LoopMode { PingPong, Loop, Once }

    [Serializable]
    public sealed class MoverDef
    {
        /// <summary>Kinematic piece that follows the path. The piece id is also the actuation target.</summary>
        public string pieceId;
        /// <summary>World positions of the piece centre; the first point should be the piece's position.</summary>
        public V2[] path;
        public float speed = 3f;
        public LoopMode mode = LoopMode.PingPong;
        public bool startActive = true;
        /// <summary>Seconds to wait at each end of the path.</summary>
        public float dwell;
    }

    public enum ZoneKind
    {
        /// <summary>Pushes arrows and light bodies along <see cref="ZoneDef.force"/>.</summary>
        Wind,
        /// <summary>Heavy drag, buoyancy and a current along <see cref="ZoneDef.force"/>; puts out fire.</summary>
        Water,
        /// <summary>Kills actors, burns arrows up, ignites flammables.</summary>
        Lava,
        /// <summary>Destroys arrows and kills actors while active. Usually blinks or is wired to a switch.</summary>
        Laser,
        /// <summary>Gravity multiplied by <see cref="ZoneDef.strength"/> inside (0.2 = floaty, -0.5 = inverted).</summary>
        Gravity,
        /// <summary>Burning area: ignites arrows and flammables.</summary>
        Fire,
        /// <summary>Teleports arrows to the zone named by <see cref="ZoneDef.link"/>, preserving velocity.</summary>
        Portal,
        /// <summary>Sticky drag for arrows and actors (tar, mud).</summary>
        Tar,
        /// <summary>Shocks actors and charges arrows while active.</summary>
        Electric,
        /// <summary>Conveyor: pushes resting bodies and walking actors along <see cref="ZoneDef.force"/>.</summary>
        Conveyor,
        /// <summary>Solid to arrows only while active (force fields, energy shields).</summary>
        Barrier,
    }

    [Serializable]
    public sealed class ZoneDef
    {
        public string id;
        public ZoneKind kind;
        /// <summary>Centre of the rectangle.</summary>
        public V2 pos;
        public V2 size = V2.One;
        public V2 force;
        public float strength = 1f;
        public bool active = true;
        /// <summary>Blink cycle in seconds; both 0 = steady.</summary>
        public float onTime;
        public float offTime;
        public float phase;
        public string link;
    }

    public enum SwitchKind { Lever, Button, PressurePlate, Gong, Tripwire }

    public enum Verb
    {
        Toggle, Enable, Disable,
        /// <summary>Destroy the target piece / cut the target rope / snap the target hinge.</summary>
        Break,
        /// <summary>Unlatch a hinge, free a cage's occupants, drop a held piece.</summary>
        Release,
        Start, Stop,
        Detonate, Ignite,
        /// <summary>Wake a sleeping actor or send idle actors into their alert routine.</summary>
        Alert,
    }

    [Serializable]
    public sealed class ActionDef
    {
        public string target;
        public Verb verb;
        public float delay;
    }

    [Serializable]
    public sealed class SwitchDef
    {
        public string id;
        public SwitchKind kind;
        public V2 pos;
        public float rot;
        public ActionDef[] actions = new ActionDef[0];
        public bool oneShot = true;
        /// <summary>Must be triggered to complete the mission (sabotage objectives).</summary>
        public bool objective;
        public string on;
    }

    public enum ActorRole
    {
        /// <summary>Must be eliminated.</summary>
        Target,
        /// <summary>Hostile but optional.</summary>
        Guard,
        /// <summary>Innocent bystander; harming them costs score and optional objectives.</summary>
        Civilian,
        /// <summary>Must be freed and must survive.</summary>
        Hostage,
        /// <summary>Multi-phase target with a health bar.</summary>
        Boss,
    }

    public enum Behaviour
    {
        Idle,
        /// <summary>Walks between patrolMin and patrolMax.</summary>
        Patrol,
        /// <summary>Unaware until alerted; alert radius is tiny.</summary>
        Sleep,
        Sit,
        /// <summary>Walks towards exitX and escapes if it gets there (ambush missions).</summary>
        March,
        /// <summary>Stands guard and raises a shield towards the archer.</summary>
        Sentry,
        /// <summary>Works at something: hammering, shovelling, dancing. Purely visual variety.</summary>
        Busy,
    }

    [Serializable]
    public sealed class BossPhaseDef
    {
        /// <summary>Triggers when boss health drops to this fraction or below.</summary>
        public float hpFraction;
        public ActionDef[] actions = new ActionDef[0];
        public string taunt;
    }

    [Serializable]
    public sealed class ActorDef
    {
        public string id;
        /// <summary>Archetype id from ActorCatalog, e.g. "med_knight".</summary>
        public string kind;
        /// <summary>Feet position.</summary>
        public V2 pos;
        public ActorRole role = ActorRole.Target;
        public bool faceLeft = true;
        public Behaviour behaviour = Behaviour.Idle;
        public float patrolMin;
        public float patrolMax;
        public float exitX;
        /// <summary>Walk speed; 0 uses the archetype default.</summary>
        public float speed;
        /// <summary>Seconds before a March begins.</summary>
        public float delay;
        /// <summary>Piece the actor stands on / is caged in (carried along with it).</summary>
        public string on;
        public bool shield;
        /// <summary>Hit point override; 0 uses the archetype default.</summary>
        public float hp;
        /// <summary>Line barked when first alerted. Optional.</summary>
        public string bark;
        public BossPhaseDef[] phases;
    }

    public enum PickupKind
    {
        /// <summary>Refills slow-motion focus when the arrow flies through it.</summary>
        Focus,
        Coin,
        /// <summary>One hidden collectible per mission.</summary>
        Relic,
        /// <summary>Gives the arrow a burst of speed.</summary>
        Boost,
    }

    [Serializable]
    public sealed class PickupDef
    {
        public PickupKind kind;
        public V2 pos;
    }

    [Serializable]
    public sealed class DecorDef
    {
        public string skin;
        public V2 pos;
        public float scale = 1f;
        public float rot;
        /// <summary>-2 far background, -1 behind actors, 1 foreground.</summary>
        public int layer = -1;
        public bool flip;
    }

    [Serializable]
    public sealed class WildlifeDef
    {
        /// <summary>Wildlife kind from the era definition, e.g. "crow".</summary>
        public string kind;
        public V2 pos;
        public int count = 1;
    }

    public enum MissionType { Assassination, Rescue, Ambush, Siege, Hunt, Sabotage, Boss }

    public enum TimeOfDay { Dawn, Day, Dusk, Night, Interior }

    public enum Weather { Clear, Rain, Snow, Ash, Dust, Fog, Embers }

    /// <summary>Optional objectives. Each mission has exactly two; each is worth one star.</summary>
    public enum OptKind
    {
        /// <summary>Complete using at most N arrows.</summary>
        ArrowsAtMost,
        /// <summary>No civilians (or hostages) harmed.</summary>
        NoCivilianHarm,
        /// <summary>At least N headshots.</summary>
        Headshots,
        /// <summary>Eliminate at least N enemies with a single arrow.</summary>
        MultiKill,
        /// <summary>Trigger a chain reaction at least N links long.</summary>
        ChainReaction,
        /// <summary>A single arrow travels at least N metres before its final impact.</summary>
        Distance,
        /// <summary>Complete within N seconds.</summary>
        TimeUnder,
        /// <summary>Find the hidden relic.</summary>
        FindRelic,
        /// <summary>Complete without using slow motion.</summary>
        NoFocus,
        /// <summary>At least N eliminations after a ricochet.</summary>
        RicochetKills,
        /// <summary>Destroy at least N objects.</summary>
        DestroyPieces,
        /// <summary>At least N eliminations caused by the environment rather than a direct hit.</summary>
        EnvironmentKills,
        /// <summary>Eliminate every hostile, including optional guards.</summary>
        AllHostiles,
        /// <summary>Score at least N points.</summary>
        Score,
        /// <summary>Complete using only standard arrows.</summary>
        StandardOnly,
        /// <summary>Sever at least N ropes or chains.</summary>
        CutRopes,
        /// <summary>Collect at least N pickups in flight.</summary>
        Pickups,
        /// <summary>Eliminate no optional guards (ghost run).</summary>
        SpareGuards,
    }

    [Serializable]
    public sealed class OptionalDef
    {
        public OptKind kind;
        public int n;
    }

    [Serializable]
    public sealed class LineDef
    {
        /// <summary>Speaker key: "hero", "client", "narrator" or a free-form character name.</summary>
        public string who;
        public string text;
    }

    [Serializable]
    public sealed class MissionDef
    {
        /// <summary>Stable save key, e.g. "medieval_07". Never change after release.</summary>
        public string id;
        public string eraId;
        /// <summary>1-based position within the era.</summary>
        public int index;
        public string title;
        public MissionType type;
        /// <summary>One-line contract summary shown on the mission card.</summary>
        public string summary;
        public List<LineDef> brief = new List<LineDef>();
        public List<LineDef> outro = new List<LineDef>();
        /// <summary>Loading / pause-screen tip.</summary>
        public string hint;
        /// <summary>Scripted onboarding sequence id, or null.</summary>
        public string tutorial;

        public V2 size = new V2(120f, 48f);
        /// <summary>Feet position of the archer.</summary>
        public V2 archer = new V2(6f, 4f);
        /// <summary>Arrows issued before quiver upgrades.</summary>
        public int quiver = 3;
        public V2 wind;
        /// <summary>Seconds; 0 = untimed.</summary>
        public float timeLimit;
        public TimeOfDay time = TimeOfDay.Day;
        public Weather weather = Weather.Clear;
        public string bossName;

        public List<TerrainDef> terrain = new List<TerrainDef>();
        public List<PieceDef> pieces = new List<PieceDef>();
        public List<RopeDef> ropes = new List<RopeDef>();
        public List<HingeDef> hinges = new List<HingeDef>();
        public List<MoverDef> movers = new List<MoverDef>();
        public List<ZoneDef> zones = new List<ZoneDef>();
        public List<SwitchDef> switches = new List<SwitchDef>();
        public List<ActorDef> actors = new List<ActorDef>();
        public List<PickupDef> pickups = new List<PickupDef>();
        public List<DecorDef> decor = new List<DecorDef>();
        public List<WildlifeDef> wildlife = new List<WildlifeDef>();
        public List<OptionalDef> optionals = new List<OptionalDef>();

        public int CountActors(ActorRole role)
        {
            int n = 0;
            for (int i = 0; i < actors.Count; i++) if (actors[i].role == role) n++;
            return n;
        }

        public int CountObjectivePieces()
        {
            int n = 0;
            for (int i = 0; i < pieces.Count; i++) if (pieces[i].Has(PieceFlags.Objective)) n++;
            return n;
        }

        public int CountObjectiveSwitches()
        {
            int n = 0;
            for (int i = 0; i < switches.Count; i++) if (switches[i].objective) n++;
            return n;
        }

        public int CountHostiles() => CountActors(ActorRole.Target) + CountActors(ActorRole.Guard) + CountActors(ActorRole.Boss);
    }
}
