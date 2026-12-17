using System.Collections.Generic;

namespace ArrowDynamics.Core
{
    public enum Rig
    {
        /// <summary>Head, torso, two-part arms and legs. Sheet layout: see docs/ART_PIPELINE.md.</summary>
        Humanoid,
        /// <summary>Body, head, four legs, tail.</summary>
        Quadruped,
        /// <summary>One rigid sprite (drones, turrets).</summary>
        Single,
    }

    /// <summary>
    /// Character archetype. The id doubles as the sprite sheet name
    /// (Resources/Art/Actors/&lt;id&gt;.png).
    /// </summary>
    public sealed class ActorInfo
    {
        public string id;
        public string era;
        public string name;
        public Rig rig = Rig.Humanoid;
        /// <summary>1 = a 1.8 m tall person.</summary>
        public float scale = 1f;
        public float hp = 10f;
        /// <summary>Head is armoured: standard arrows glance off unless fast or piercing.</summary>
        public bool helmet;
        /// <summary>Torso is armoured.</summary>
        public bool armour;
        public float speed = 1.6f;
        /// <summary>Base score for eliminating one.</summary>
        public int points = 100;
        public bool flying;
        /// <summary>Machine: immune to fire panic, weak to shock, sparks instead of puffs.</summary>
        public bool machine;
        /// <summary>Blast radius on death (dynamite vests, unstable robots); 0 = none.</summary>
        public float deathBlast;
        public string[] barks = new string[0];
    }

    public static class ActorCatalog
    {
        private static readonly Dictionary<string, ActorInfo> Map = new Dictionary<string, ActorInfo>();
        private static readonly List<ActorInfo> List = new List<ActorInfo>();

        public static IReadOnlyList<ActorInfo> All => List;
        public static ActorInfo Get(string id) => id != null && Map.TryGetValue(id, out var a) ? a : null;

        /// <summary>Public so future era packs can register their own cast.</summary>
        public static ActorInfo Add(ActorInfo a)
        {
            Map[a.id] = a;
            List.Add(a);
            return a;
        }

        private static void H(string era, string id, string name, float hp, int points, bool helmet = false, bool armour = false, float scale = 1f, float speed = 1.6f, params string[] barks)
        {
            Add(new ActorInfo { era = era, id = id, name = name, hp = hp, points = points, helmet = helmet, armour = armour, scale = scale, speed = speed, barks = barks });
        }

        private static void Q(string era, string id, string name, float hp, int points, float scale, float speed, bool machine = false)
        {
            Add(new ActorInfo { era = era, id = id, name = name, rig = Rig.Quadruped, hp = hp, points = points, scale = scale, speed = speed, machine = machine });
        }

        static ActorCatalog()
        {
            // The mercenary himself (cosmetic outfits share one rig; see Balance.Outfits).
            H("", "hero", "The Mercenary", 10, 0);

            // ------------------------------------------------------------------ medieval
            H("medieval", "med_peasant", "Peasant", 10, 0, false, false, 0.95f, 1.4f, "Run!", "Archer!");
            H("medieval", "med_guard", "Man-at-Arms", 10, 100, false, false, 1f, 1.6f, "Archer! Up there!", "Raise the alarm!");
            H("medieval", "med_archer", "Crossbowman", 10, 120, false, false, 1f, 1.5f, "Crossbows, up!");
            H("medieval", "med_knight", "Knight", 20, 200, true, true, 1.08f, 1.2f, "Face me, coward.", "Arrows won't help you.");
            H("medieval", "med_noble", "Noble", 10, 150, false, false, 1f, 1.3f, "Guards! To me!", "Do you know who I am?");
            H("medieval", "med_monk", "Friar", 10, 0, false, false, 1f, 1.2f, "Lord preserve us.");
            H("medieval", "med_baron", "Baron Aldous Blackthorne", 60, 1500, true, true, 1.3f, 1.0f, "I have been shot at by better men than you.", "Is this the best Varley can afford?");
            Q("medieval", "med_boar", "The Beast of Little Dribbling", 45, 600, 1.4f, 3.2f);

            // ------------------------------------------------------------------ prehistoric
            H("prehistoric", "pre_caveman", "Clubman", 12, 100, false, false, 1.02f, 1.6f);
            H("prehistoric", "pre_spearman", "Spear-Thrower", 10, 120, false, false, 1f, 1.7f);
            H("prehistoric", "pre_brute", "Brute", 30, 220, false, true, 1.25f, 1.1f);
            H("prehistoric", "pre_shaman", "Shaman", 10, 180, true, false, 1f, 1.2f, "The bones warned me of you.");
            H("prehistoric", "pre_gatherer", "Gatherer", 10, 0, false, false, 0.95f, 1.5f);
            H("prehistoric", "pre_chief", "Chief Grok the Unreasonable", 70, 1500, true, true, 1.35f, 1.0f, "Come down and face me.", "Oona's god bleeds like anyone.");
            Q("prehistoric", "pre_mammoth", "Mammoth", 120, 900, 2.6f, 1.6f);
            Q("prehistoric", "pre_sabretooth", "Sabre-tooth", 40, 500, 1.3f, 3.6f);

            // ------------------------------------------------------------------ roman
            H("roman", "rom_legionary", "Legionary", 14, 120, true, true, 1f, 1.5f, "Shields up!", "Archer, on the left!");
            H("roman", "rom_gladiator", "Gladiator", 18, 160, true, false, 1.08f, 1.7f, "Come down here and fight.");
            H("roman", "rom_auxiliary", "Auxiliary Archer", 10, 120, false, false, 1f, 1.6f, "Archer! Return fire!");
            H("roman", "rom_senator", "Senator", 10, 200, false, false, 1f, 1.1f, "Call the guard!", "You'll hang for this.");
            H("roman", "rom_citizen", "Citizen", 10, 0, false, false, 0.97f, 1.4f, "Run!", "Get down!");
            H("roman", "rom_champion", "Brutus Magnanimus", 75, 1500, true, true, 1.32f, 1.1f, "Forty-one victories. You'll be a footnote.", "The crowd will not miss you.");
            Q("roman", "rom_lion", "Arena Lion", 40, 500, 1.35f, 3.4f);

            // ------------------------------------------------------------------ wild west
            H("west", "west_outlaw", "Outlaw", 10, 100, false, false, 1f, 1.6f, "Up on the ridge!", "Get down!");
            H("west", "west_gunslinger", "Gunslinger", 12, 150, false, false, 1.02f, 1.5f, "You're a long way from home, stranger.");
            Add(new ActorInfo { era = "west", id = "west_bomber", name = "Dynamite Dan", hp = 10, points = 180, deathBlast = 3.5f, speed = 1.3f, barks = new[] { "Don't shoot! I'm carrying dynamite!" } });
            H("west", "west_heavy", "Hired Muscle", 26, 200, false, true, 1.2f, 1.2f, "Nobody gets past me.");
            H("west", "west_miner", "Prospector", 10, 0, false, false, 0.95f, 1.3f, "Don't shoot! I just dig.");
            H("west", "west_baron", "'Gentleman' Jeb Calloway", 70, 1500, false, true, 1.25f, 1.1f, "Sir, you are trespassing on my railroad.", "I own this town, and everyone in it.");
            Q("west", "west_bear", "Grizzly", 70, 700, 1.7f, 2.6f);

            // ------------------------------------------------------------------ sixties
            H("sixties", "six_goon", "Heavy", 10, 100, false, false, 1f, 1.6f, "Oi! Up there!", "Get him!");
            H("sixties", "six_enforcer", "Enforcer", 24, 200, false, true, 1.2f, 1.3f, "Mr Marsh sends his regards.");
            H("sixties", "six_driver", "Getaway Driver", 10, 140, false, false, 1f, 1.5f, "Start the car!", "Get in, get in!");
            H("sixties", "six_hardhat", "Site Foreman", 12, 140, true, false, 1.02f, 1.4f, "Get off my site!");
            H("sixties", "six_civilian", "Clubgoer", 10, 0, false, false, 0.98f, 1.5f, "Somebody call the police!", "Is this part of the act?");
            H("sixties", "six_boss", "Ronnie 'The Ledger' Marsh", 70, 1500, false, true, 1.25f, 1.1f, "Nobody audits me.", "I've buried better-dressed men than you.");
            Q("sixties", "six_dog", "Guard Dog 'Princess'", 22, 300, 0.9f, 4.0f);

            // ------------------------------------------------------------------ future
            Add(new ActorInfo { era = "future", id = "fut_bot", name = "Security Unit", hp = 16, points = 120, armour = true, machine = true, speed = 1.5f, barks = new[] { "Please remain calm and stationary.", "Projectile detected." } });
            Add(new ActorInfo { era = "future", id = "fut_worker", name = "Assembly Unit", hp = 10, points = 100, machine = true, speed = 1.4f, barks = new[] { "Hazard detected. Stopping work." } });
            Add(new ActorInfo { era = "future", id = "fut_mech", name = "Compliance Mech", hp = 40, points = 260, helmet = true, armour = true, machine = true, scale = 1.35f, speed = 1.0f, deathBlast = 3f, barks = new[] { "Compliance is mandatory." } });
            Add(new ActorInfo { era = "future", id = "fut_drone", name = "Patrol Drone", rig = Rig.Single, hp = 8, points = 150, machine = true, flying = true, speed = 3f, deathBlast = 1.8f, scale = 1f });
            H("future", "fut_clerk", "Citizen", 10, 0, false, false, 0.97f, 1.4f, "Somebody call security!", "Is that... wood?");
            Add(new ActorInfo { era = "future", id = "fut_overseer", name = "OSWALD, Regional Efficiency Manager", hp = 90, points = 2000, helmet = true, armour = true, machine = true, scale = 1.5f, speed = 0.9f, deathBlast = 4f, barks = new[] { "Your performance review is overdue.", "Archery was made obsolete nine centuries ago." } });
            Q("future", "fut_hound", "K-9000", 26, 320, 0.95f, 4.2f, true);

            // ------------------------------------------------------------------ egypt (premium)
            H("egypt", "egy_labourer", "Labourer", 10, 0, false, false, 0.97f, 1.4f, "Get down!", "I only carry the stones.");
            H("egypt", "egy_medjay", "Medjay Guard", 12, 120, false, false, 1f, 1.6f, "Halt, in the name of the Vizier!", "Archer on the wall!");
            H("egypt", "egy_archer", "Temple Archer", 10, 120, false, false, 1f, 1.5f, "Archer! Return fire!");
            H("egypt", "egy_overseer", "Overseer", 12, 150, false, false, 1.03f, 1.4f, "Back to work!", "Find that archer!");
            H("egypt", "egy_priest", "Priest", 10, 180, false, false, 1f, 1.2f, "The gods see this.", "Sacrilege!");
            H("egypt", "egy_scribe", "Scribe", 10, 0, false, false, 0.95f, 1.3f, "Guards!");
            H("egypt", "egy_bodyguard", "Vizier's Bodyguard", 22, 220, true, true, 1.1f, 1.2f, "Protect the Vizier!", "The Vizier is not receiving visitors.");
            H("egypt", "egy_vizier", "Vizier Merenkau", 70, 1500, true, true, 1.3f, 1.0f, "I have built a pyramid. You have built a grudge.", "The Pharaoh need never know.");
            Q("egypt", "egy_croc", "Nile Crocodile", 45, 550, 1.4f, 2.4f);
        }
    }
}
