using System.Collections.Generic;

namespace ArrowDynamics.Core
{
    /// <summary>
    /// A named, pre-balanced physics prop. The skin name doubles as the sprite name
    /// (Resources/Art/Props/&lt;skin&gt;.png, drawn at 100 px per unit) so level data, art and
    /// runtime all agree on dimensions.
    /// </summary>
    public sealed class PropInfo
    {
        public string skin;
        /// <summary>"" = available in every era, otherwise an era id.</summary>
        public string era;
        public Shape shape;
        public V2 size;
        public float radius;
        public Mat mat;
        public float hp;
        public BodyKind body;
        public PieceFlags flags;
        public float density;
        public float blastRadius;
        /// <summary>One-line designer note, also surfaced in the level tool.</summary>
        public string note;
    }

    /// <summary>Purely visual scenery sprite (Resources/Art/Decor/&lt;skin&gt;.png).</summary>
    public sealed class DecorInfo
    {
        public string skin;
        public string era;
        public V2 size;
    }

    public static class PropCatalog
    {
        private static readonly Dictionary<string, PropInfo> Props = new Dictionary<string, PropInfo>();
        private static readonly Dictionary<string, DecorInfo> Decors = new Dictionary<string, DecorInfo>();
        private static readonly List<PropInfo> PropList = new List<PropInfo>();
        private static readonly List<DecorInfo> DecorList = new List<DecorInfo>();

        public static IReadOnlyList<PropInfo> AllProps => PropList;
        public static IReadOnlyList<DecorInfo> AllDecor => DecorList;

        public static PropInfo Get(string skin) => skin != null && Props.TryGetValue(skin, out var p) ? p : null;
        public static DecorInfo GetDecor(string skin) => skin != null && Decors.TryGetValue(skin, out var d) ? d : null;

        private const PieceFlags F = PieceFlags.Flammable;
        private const PieceFlags X = PieceFlags.Explosive;
        private const PieceFlags Fr = PieceFlags.Fragile;
        private const PieceFlags Hz = PieceFlags.Hazard;
        private const PieceFlags Ig = PieceFlags.Igniter;
        private const PieceFlags Pr = PieceFlags.Precarious;
        private const PieceFlags Hv = PieceFlags.Heavy;
        private const PieceFlags El = PieceFlags.Electrified;
        private const PieceFlags Cg = PieceFlags.Cage;
        private const PieceFlags Cr = PieceFlags.Cryo;
        private const BodyKind Dyn = BodyKind.Dynamic;
        private const BodyKind Sta = BodyKind.Static;

        /// <summary>Registers a box prop. Public so future era packs can add their own props.</summary>
        public static void Box(string era, string skin, float w, float h, Mat mat, float hp, BodyKind body, PieceFlags flags = PieceFlags.None, string note = "", float density = 0f, float blast = 0f)
        {
            Add(new PropInfo { skin = skin, era = era, shape = Shape.Box, size = new V2(w, h), mat = mat, hp = hp, body = body, flags = flags, note = note, density = density, blastRadius = blast });
        }

        /// <summary>Registers a circular prop.</summary>
        public static void Ball(string era, string skin, float r, Mat mat, float hp, BodyKind body, PieceFlags flags = PieceFlags.None, string note = "", float density = 0f, float blast = 0f)
        {
            Add(new PropInfo { skin = skin, era = era, shape = Shape.Circle, radius = r, size = new V2(r * 2f, r * 2f), mat = mat, hp = hp, body = body, flags = flags, note = note, density = density, blastRadius = blast });
        }

        public static void Decor(string era, string skin, float w, float h)
        {
            var d = new DecorInfo { skin = skin, era = era, size = new V2(w, h) };
            Decors[skin] = d;
            DecorList.Add(d);
        }

        private static void Add(PropInfo p)
        {
            Props[p.skin] = p;
            PropList.Add(p);
        }

        static PropCatalog()
        {
            // ---------------------------------------------------------------- shared, every era
            Box("", "crate", 1.0f, 1.0f, Mat.Wood, 25, Dyn, F, "Stackable wooden crate.");
            Box("", "crate_large", 1.6f, 1.6f, Mat.Wood, 45, Dyn, F, "Big crate; decent cover.");
            Box("", "barrel", 0.9f, 1.2f, Mat.Wood, 30, Dyn, F, "Plain barrel. Rolls if tipped.");
            Box("", "plank", 3.0f, 0.3f, Mat.Wood, 15, Dyn, F, "Thin plank: shelves, ramps, bridges.");
            Box("", "beam", 0.4f, 3.0f, Mat.Wood, 30, Dyn, F, "Upright timber support. Shoot it out to collapse what it holds.");
            Box("", "stone_block", 1.2f, 1.2f, Mat.Stone, 90, Dyn, Hv, "Dressed stone block.");
            Box("", "stone_slab", 3.0f, 0.5f, Mat.Stone, 70, Dyn, Hv, "Stone lintel / floor slab.");
            Ball("", "boulder", 0.9f, Mat.Stone, 0, Dyn, Hv, "Rolling boulder. Indestructible and unkind.");
            Ball("", "boulder_large", 1.5f, Mat.Stone, 0, Dyn, Hv, "Very large boulder.");
            Box("", "cage", 2.0f, 2.4f, Mat.Metal, 40, Dyn, Cg, "Hanging cage. Breaks open when dropped; occupants walk free.");
            Box("", "sack", 1.0f, 0.8f, Mat.Cloth, 15, Dyn, F, "Grain sack. Soft; arrows stick.");
            Box("", "torch", 0.3f, 1.0f, Mat.Wood, 0, Sta, Ig | PieceFlags.Ghost, "Wall torch. Arrows that pass through the flame catch fire.");
            Box("", "spikes", 2.0f, 0.5f, Mat.Metal, 0, Sta, Hz, "Spike strip. Lethal to anyone dropped on it.");
            Box("", "glass_pane", 0.2f, 2.4f, Mat.Glass, 5, Sta, Fr, "Window pane. Shatters; arrow keeps going.");
            Box("", "weight", 1.2f, 1.0f, Mat.Metal, 0, Dyn, Hv, "Counterweight. Heavy and indestructible.", 12f);
            Box("", "ladder", 0.8f, 3.0f, Mat.Wood, 15, Sta, F | PieceFlags.Ghost, "Ladder (visual, burns).");

            // ---------------------------------------------------------------- medieval
            Box("medieval", "chandelier", 2.6f, 1.2f, Mat.Metal, 0, Dyn, Hv | Ig, "Iron chandelier. Hang it from a rope over someone important.", 6f);
            Box("medieval", "powder_keg", 0.9f, 1.1f, Mat.Wood, 8, Dyn, X | F, "Black powder. Goes off when struck or burnt.", 0f, 4.5f);
            Box("medieval", "portcullis", 3.0f, 4.0f, Mat.Metal, 0, Dyn, Hv | Hz, "Iron portcullis. Drop it via its chain or a lever.", 8f);
            Box("medieval", "drawbridge", 7.0f, 0.5f, Mat.Wood, 0, Dyn, PieceFlags.None, "Drawbridge deck. Hinge one end, rope the other.", 2f);
            Box("medieval", "hay_bale", 1.4f, 1.0f, Mat.Cloth, 20, Dyn, F, "Hay. Burns enthusiastically.");
            Box("medieval", "cauldron", 1.4f, 1.1f, Mat.Metal, 20, Dyn, X | Ig | Hv, "Cauldron of boiling oil: bursts into a pool of fire.", 4f, 3.2f);
            Box("medieval", "bell", 1.6f, 1.6f, Mat.Metal, 0, Dyn, Hv, "Church bell. Extremely heavy; rings when hit.", 14f);
            Box("medieval", "catapult_arm", 5.0f, 0.4f, Mat.Wood, 0, Dyn, PieceFlags.None, "Catapult arm. Hinge near one end, latch it, load the cup.", 1.5f);
            Box("medieval", "market_stall", 2.6f, 2.2f, Mat.Wood, 30, Dyn, F, "Market stall. Collapses agreeably.");
            Box("medieval", "weapon_rack", 1.8f, 1.6f, Mat.Wood, 20, Dyn, F | Hz, "Rack of polearms. Bad to fall on.");
            Box("medieval", "gate", 0.6f, 4.0f, Mat.Wood, 80, Sta, F | PieceFlags.Objective, "Reinforced gate. A siege objective.");
            Box("medieval", "siege_tower_wall", 0.6f, 3.0f, Mat.Wood, 40, Dyn, F, "Siege tower plank wall.");

            // ---------------------------------------------------------------- prehistoric
            Box("prehistoric", "stalactite", 0.8f, 2.2f, Mat.Stone, 30, Sta, Pr | Hv | Hz, "Hanging rock spike. Falls when hit or shaken.", 5f);
            Ball("prehistoric", "log", 0.6f, Mat.Wood, 40, Dyn, F | Hv, "Rolling log trap.", 2.5f);
            Box("prehistoric", "bone_cage", 2.0f, 2.4f, Mat.Bone, 25, Dyn, Cg, "Cage of lashed ribs.");
            Ball("prehistoric", "gas_pod", 0.6f, Mat.Flesh, 4, Sta, X, "Volcanic gas pod. Pops violently.", 0f, 3.8f);
            Ball("prehistoric", "dino_egg", 0.5f, Mat.Bone, 6, Dyn, Fr, "Enormous egg. Fragile. Somebody wants it.");
            Box("prehistoric", "totem", 1.0f, 1.4f, Mat.Wood, 35, Dyn, F, "Carved totem segment. Stack three for a pole.");
            Box("prehistoric", "tusk_spikes", 2.0f, 0.7f, Mat.Bone, 0, Sta, Hz, "Sharpened tusks set in the ground.");
            Box("prehistoric", "campfire", 1.2f, 0.6f, Mat.Wood, 0, Sta, Ig | PieceFlags.Ghost, "Camp fire. Ignites arrows and anything flammable nearby.");
            Box("prehistoric", "hide_tent", 2.6f, 2.2f, Mat.Cloth, 20, Sta, F, "Hide tent. Burns.");
            Box("prehistoric", "rock_slab", 3.2f, 0.6f, Mat.Stone, 0, Dyn, Hv, "Balanced slab of rock.", 4f);
            Box("prehistoric", "meat_rack", 1.8f, 1.8f, Mat.Wood, 20, Dyn, F, "Drying rack. A supply objective.");
            Box("prehistoric", "ice_block", 1.4f, 1.4f, Mat.Ice, 30, Dyn, Hv, "Block of glacier ice. Slippery, shatters.");

            // ---------------------------------------------------------------- roman
            Box("roman", "column_seg", 1.1f, 1.6f, Mat.Stone, 60, Dyn, Hv, "Column drum. Stack them, then knock the bottom one out.", 3.5f);
            Box("roman", "column_cap", 1.6f, 0.5f, Mat.Stone, 60, Dyn, Hv, "Column capital / architrave piece.", 3.5f);
            Box("roman", "statue", 1.0f, 2.8f, Mat.Stone, 50, Dyn, Hv | Fr, "Marble emperor. Top-heavy.", 4f);
            Box("roman", "amphora", 0.6f, 0.9f, Mat.Stone, 4, Dyn, Fr, "Wine amphora. Smashes.");
            Box("roman", "oil_amphora", 0.6f, 0.9f, Mat.Stone, 4, Dyn, Fr | X | F, "Lamp-oil amphora. Smashes into a fireball.", 0f, 2.8f);
            Box("roman", "brazier", 0.9f, 1.2f, Mat.Metal, 25, Dyn, Ig, "Bronze brazier. Tip it onto something flammable.");
            Box("roman", "chariot", 3.0f, 1.5f, Mat.Wood, 45, BodyKind.Kinematic, F, "Racing chariot. Give it a mover path.");
            Box("roman", "awning", 3.2f, 0.3f, Mat.Cloth, 10, Sta, F, "Cloth awning. Flammable shade.");
            Box("roman", "scaffold", 3.2f, 0.3f, Mat.Wood, 15, Dyn, F, "Scaffold board.");
            Box("roman", "lion_cage", 3.0f, 2.2f, Mat.Metal, 35, Dyn, Cg, "Beast cage. Whatever is inside comes out when it breaks.");
            Box("roman", "sluice_gate", 0.5f, 3.0f, Mat.Wood, 30, Sta, PieceFlags.None, "Aqueduct sluice. Break it to release the water zone wired behind it.");
            Box("roman", "trident_rack", 1.8f, 1.6f, Mat.Wood, 20, Dyn, Hz, "Rack of tridents.");

            // ---------------------------------------------------------------- wild west
            Box("west", "dynamite", 0.8f, 0.7f, Mat.Wood, 5, Dyn, X | F, "Crate of dynamite. Large blast.", 0f, 5.5f);
            Box("west", "tnt_barrel", 0.9f, 1.2f, Mat.Wood, 8, Dyn, X | F, "Blasting powder barrel.", 0f, 4.5f);
            Box("west", "mine_cart", 2.0f, 1.2f, Mat.Metal, 0, Dyn, Hv, "Ore cart. Rolls downhill and through people.", 5f);
            Box("west", "water_tank", 3.2f, 2.6f, Mat.Wood, 60, Dyn, Hv, "Water tower tank. Shoot out its legs.", 3f);
            Box("west", "saloon_sign", 3.0f, 1.0f, Mat.Wood, 20, Dyn, F | Hv, "Hanging saloon sign.", 3f);
            Box("west", "whiskey_barrel", 0.9f, 1.2f, Mat.Wood, 12, Dyn, X | F, "Whiskey. Burns hot, small blast.", 0f, 2.6f);
            Box("west", "oil_lamp", 0.4f, 0.6f, Mat.Glass, 3, Dyn, Fr | Ig | F, "Oil lamp. Smash it to start a fire.");
            Box("west", "wagon", 3.4f, 1.6f, Mat.Wood, 50, Dyn, F, "Covered wagon.");
            Box("west", "train_car", 8.0f, 3.0f, Mat.Wood, 0, BodyKind.Kinematic, PieceFlags.None, "Railway carriage. Give it a mover path; stand people on the roof.");
            Box("west", "piano", 2.4f, 1.6f, Mat.Wood, 40, Dyn, Hv | F, "Upright piano. Traditionally suspended above someone.", 5f);
            Box("west", "cactus", 1.0f, 2.2f, Mat.Flesh, 20, Sta, Hz, "Saguaro. Prickly.");
            Box("west", "mine_support", 0.4f, 3.0f, Mat.Wood, 22, Dyn, F, "Pit prop. The only thing holding the roof up.");

            // ---------------------------------------------------------------- sixties
            Ball("sixties", "wrecking_ball", 1.2f, Mat.Metal, 0, Dyn, Hv, "Wrecking ball. Hang from a chain; set it swinging.", 16f);
            Box("sixties", "girder", 5.0f, 0.4f, Mat.Metal, 0, Dyn, Hv, "Steel I-beam.", 6f);
            Box("sixties", "car", 3.8f, 1.4f, Mat.Metal, 50, Dyn, X | Hv, "Saloon car with a full tank. Explodes when wrecked.", 3f, 4.2f);
            Box("sixties", "oil_drum", 0.9f, 1.2f, Mat.Metal, 10, Dyn, X, "Fuel drum.", 0f, 4.2f);
            Box("sixties", "neon_sign", 3.0f, 1.2f, Mat.Glass, 10, Dyn, Fr | El, "Neon sign. Live; shocks whoever it lands on.");
            Ball("sixties", "disco_ball", 0.8f, Mat.Glass, 12, Dyn, Fr | Hv, "Mirror ball. Heavy, shatters spectacularly.", 6f);
            Box("sixties", "safe", 1.4f, 1.4f, Mat.Metal, 0, Dyn, Hv, "Cast-iron safe. The classic.", 18f);
            Box("sixties", "scaffold_board", 3.2f, 0.3f, Mat.Wood, 15, Dyn, F, "Scaffold board.");
            Box("sixties", "speaker_stack", 1.4f, 2.4f, Mat.Wood, 30, Dyn, Hv | El, "Speaker stack. Loud, heavy, live.");
            Box("sixties", "phone_box", 1.1f, 2.6f, Mat.Metal, 40, Dyn, Fr, "Red telephone box.");
            Box("sixties", "cement_hopper", 2.2f, 2.0f, Mat.Metal, 0, Dyn, Hv, "Hopper full of wet cement.", 10f);
            Box("sixties", "bar_shelf", 2.6f, 1.6f, Mat.Glass, 8, Dyn, Fr | F, "Shelf of spirits. Flammable.");

            // ---------------------------------------------------------------- future
            Box("future", "power_cell", 0.8f, 1.2f, Mat.Metal, 10, Dyn, X | El, "Unstable power cell. Electric blast.", 0f, 4.5f);
            Box("future", "coolant_tank", 1.2f, 1.8f, Mat.Metal, 15, Dyn, Cr | Fr, "Coolant tank. Bursts into a freezing cloud.", 0f, 4f);
            Box("future", "container", 3.2f, 2.0f, Mat.Metal, 0, Dyn, Hv, "Cargo pod. Hang from a mag-crane cable.", 8f);
            Box("future", "hover_pad", 3.0f, 0.4f, Mat.Metal, 0, BodyKind.Kinematic, PieceFlags.None, "Hover platform. Give it a mover path.");
            Box("future", "glass_tube", 1.0f, 3.0f, Mat.Glass, 6, Sta, Fr, "Transit tube section.");
            Box("future", "server_rack", 1.0f, 2.2f, Mat.Metal, 25, Dyn, El | PieceFlags.Objective, "Server rack. A sabotage objective.");
            Box("future", "drone_dock", 1.6f, 0.6f, Mat.Metal, 30, Sta, PieceFlags.None, "Drone charging dock.");
            Box("future", "robot_arm", 3.6f, 0.5f, Mat.Metal, 0, Dyn, Hv, "Assembly arm. Hinge and motorise it.", 4f);
            Box("future", "flying_car", 3.8f, 1.3f, Mat.Metal, 45, BodyKind.Kinematic, X, "Aircar. Give it a mover path. Explodes when wrecked.", 0f, 4f);
            Box("future", "mirror_panel", 0.3f, 2.4f, Mat.Crystal, 0, Sta, PieceFlags.None, "Deflector panel: arrows always ricochet off it cleanly.");
            Box("future", "plasma_barrel", 0.9f, 1.2f, Mat.Metal, 8, Dyn, X, "Plasma canister. Very large blast.", 0f, 5.5f);
            Box("future", "cryo_pod", 1.4f, 2.6f, Mat.Glass, 20, Dyn, Cg | Fr, "Cryo pod. Holds one unwilling occupant.");

            // ---------------------------------------------------------------- egypt (premium: The Extended Warranty)
            Box("egypt", "casing_block", 2.0f, 1.2f, Mat.Stone, 0, Dyn, Hv, "Limestone casing block. Slides down ramps and through whoever is at the bottom.", 3.5f);
            Ball("egypt", "log_roller", 0.3f, Mat.Wood, 25, Dyn, F, "Timber roller. Lay them under a block and it rolls.");
            Box("egypt", "obelisk", 1.0f, 6.0f, Mat.Stone, 80, Dyn, Hv, "Granite obelisk. Top-heavy: topple it, or make it Precarious.", 3f);
            Box("egypt", "sphinx_head", 1.4f, 1.4f, Mat.Stone, 0, Dyn, Hv, "Loose sphinx head. Make it Precarious on its plinth.", 4f);
            Box("egypt", "colossus_head", 2.4f, 2.6f, Mat.Stone, 0, Dyn, Hv, "Colossal statue head. Precarious on its shoulders, fatal underneath.", 4f);
            Box("egypt", "bronze_mirror", 0.3f, 2.4f, Mat.Crystal, 0, Sta, PieceFlags.None, "Polished bronze sun-mirror: arrows always ricochet cleanly.");
            Box("egypt", "shaduf_arm", 6.0f, 0.3f, Mat.Wood, 0, Dyn, PieceFlags.None, "Shaduf sweep. Hinge it near the counterweight end; hang a bucket or cage from the long end.", 1.5f);
            Box("egypt", "oil_jar", 0.6f, 0.9f, Mat.Stone, 4, Dyn, Fr | X | F, "Jar of lamp oil. Smashes into a fireball.", 0f, 2.8f);
            Box("egypt", "grain_jar", 0.6f, 0.9f, Mat.Stone, 4, Dyn, Fr, "Storage jar. Smashes.");
            Box("egypt", "papyrus_shelf", 1.6f, 1.8f, Mat.Wood, 20, Dyn, F, "Shelves of papyrus rolls. Burns fast; a sabotage objective.");
            Box("egypt", "granary", 2.4f, 3.0f, Mat.Stone, 60, Dyn, Hv, "Mudbrick granary bin. A siege objective.", 2f);
            Box("egypt", "fire_bowl", 0.9f, 1.1f, Mat.Metal, 25, Dyn, Ig, "Bronze fire bowl on a tripod. Lights arrows; tip it onto something flammable.");
            Box("egypt", "war_chariot", 2.8f, 1.5f, Mat.Wood, 40, BodyKind.Kinematic, F, "Chariot. Give it a mover path; the driver rides on it.");
            Box("egypt", "nile_barge", 7.0f, 1.2f, Mat.Wood, 0, BodyKind.Kinematic, F, "Nile barge. Give it a mover path; stand people on deck.");
            Box("egypt", "sand_hopper", 1.8f, 1.8f, Mat.Wood, 25, Dyn, Hv, "Hopper full of sand. Heavy: hang it, or prop it over someone.", 6f);
            Box("egypt", "capstone", 2.0f, 1.4f, Mat.Metal, 0, Dyn, Hv, "Gilded capstone. Sacred, extremely heavy and indestructible.", 10f);
            Box("egypt", "sarcophagus", 2.2f, 1.0f, Mat.Stone, 0, Dyn, Hv, "Stone sarcophagus, lid and all.", 5f);
            Box("egypt", "spear_rack", 1.8f, 1.6f, Mat.Wood, 20, Dyn, F | Hz, "Rack of spears. Bad to fall on.");
            Box("egypt", "dyke_sluice", 0.5f, 3.0f, Mat.Wood, 30, Sta, PieceFlags.None, "Sluice board in an earth dyke. Break it to release the water wired behind it.");
            Box("egypt", "pharaoh_statue", 1.2f, 3.2f, Mat.Stone, 50, Dyn, Hv | Fr, "Statue of the Pharaoh. Top-heavy.", 4f);
            Box("egypt", "reed_bundle", 1.4f, 0.8f, Mat.Cloth, 15, Dyn, F, "Dried reeds. Burns enthusiastically.");
            Box("egypt", "mudbrick_pier", 0.6f, 3.0f, Mat.Stone, 7, Dyn, PieceFlags.None, "Mudbrick pier. Two good hits and what it holds comes down.");

            // ---------------------------------------------------------------- scenery
            Decor("", "bush", 2.0f, 1.2f); Decor("", "rock_small", 1.2f, 0.8f); Decor("", "grass_tuft", 1.0f, 0.6f);
            Decor("", "rope_coil", 0.8f, 0.5f); Decor("", "bones", 1.2f, 0.5f);
            Decor("", "gallows", 3.0f, 4.5f); // one timber gallows serves medieval and west

            Decor("medieval", "banner", 1.0f, 3.0f); Decor("medieval", "oak_tree", 5.0f, 7.0f); Decor("medieval", "tent", 3.6f, 3.0f);
            Decor("medieval", "well", 2.0f, 2.4f); Decor("medieval", "cart", 3.0f, 1.8f);
            Decor("medieval", "castle_window", 1.2f, 2.0f); Decor("medieval", "shield_wall", 1.0f, 1.2f); Decor("medieval", "throne", 1.6f, 2.8f);
            Decor("medieval", "stained_glass", 2.0f, 3.6f);

            Decor("prehistoric", "fern", 2.2f, 1.8f); Decor("prehistoric", "giant_ribcage", 5.0f, 3.2f); Decor("prehistoric", "cave_painting", 2.6f, 1.8f);
            Decor("prehistoric", "cycad", 3.6f, 5.0f); Decor("prehistoric", "skull_pile", 1.6f, 1.0f); Decor("prehistoric", "geyser", 1.4f, 3.0f);
            Decor("prehistoric", "nest", 2.2f, 1.0f); Decor("prehistoric", "standing_stone", 1.4f, 3.4f); Decor("prehistoric", "crystals", 1.6f, 1.6f);
            Decor("prehistoric", "mushrooms", 1.4f, 1.2f);

            Decor("roman", "cypress", 1.8f, 6.0f); Decor("roman", "laurel_banner", 1.0f, 3.0f); Decor("roman", "fountain", 3.0f, 2.4f);
            Decor("roman", "arch", 5.0f, 5.5f); Decor("roman", "bust", 0.9f, 1.4f); Decor("roman", "market_cart", 3.0f, 1.8f);
            Decor("roman", "eagle_standard", 0.9f, 3.6f); Decor("roman", "vine_trellis", 3.0f, 2.6f); Decor("roman", "mosaic", 2.4f, 1.8f);
            Decor("roman", "torch_stand", 0.6f, 2.2f);

            Decor("west", "tumbleweed", 1.2f, 1.2f); Decor("west", "wanted_poster", 0.8f, 1.1f); Decor("west", "hitching_post", 2.4f, 1.2f);
            Decor("west", "windmill", 2.6f, 6.0f); Decor("west", "saloon_doors", 1.8f, 1.6f); Decor("west", "cow_skull", 1.0f, 0.8f);
            Decor("west", "rail_signal", 0.8f, 3.4f); Decor("west", "barrel_cactus", 0.9f, 0.9f);
            Decor("west", "trough", 2.2f, 0.9f);

            Decor("sixties", "street_lamp", 0.8f, 4.6f); Decor("sixties", "pillar_box", 0.8f, 1.6f); Decor("sixties", "scooter", 1.8f, 1.2f);
            Decor("sixties", "billboard", 5.0f, 3.0f); Decor("sixties", "jukebox", 1.2f, 1.8f); Decor("sixties", "bar_stool", 0.6f, 1.1f);
            Decor("sixties", "traffic_cone", 0.5f, 0.7f); Decor("sixties", "crane", 6.0f, 9.0f); Decor("sixties", "dustbin", 0.8f, 1.1f);
            Decor("sixties", "palm_pot", 1.0f, 2.0f);

            Decor("future", "holo_sign", 2.6f, 1.6f); Decor("future", "antenna", 0.8f, 4.5f); Decor("future", "vending_bot", 1.2f, 2.0f);
            Decor("future", "pipe_cluster", 3.0f, 2.0f); Decor("future", "light_strip", 3.0f, 0.3f); Decor("future", "bonsai_dome", 1.4f, 1.6f);
            Decor("future", "warning_holo", 1.2f, 1.2f); Decor("future", "cable_bundle", 2.4f, 1.0f); Decor("future", "monitor_wall", 3.2f, 2.0f);
            Decor("future", "recycler", 1.2f, 1.4f);

            Decor("egypt", "palm_tree", 3.0f, 6.5f); Decor("egypt", "papyrus_reeds", 2.0f, 1.8f); Decor("egypt", "hieroglyphs", 2.4f, 1.8f);
            Decor("egypt", "sphinx_statue", 4.2f, 2.6f); Decor("egypt", "lotus_column", 1.4f, 6.0f); Decor("egypt", "pottery", 1.4f, 1.0f);
            Decor("egypt", "canopic_jars", 1.0f, 0.8f); Decor("egypt", "obelisk_small", 0.9f, 4.0f); Decor("egypt", "sun_banner", 1.0f, 3.0f);
            Decor("egypt", "mud_hut", 3.4f, 2.8f); Decor("egypt", "brick_stack", 1.6f, 0.8f);
        }
    }
}
