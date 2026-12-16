using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Sixties missions 1–5: Soho and the river. One signature idea each — live neon, a safe on a
    /// rope, oil-drum chains, the scrapyard crane, the live rail — before the era starts combining them.
    /// </summary>
    public static class SixtiesStreets
    {
        /// <summary>Mission 1 — live neon. An armoured doorman under the club's sign, behind a canopy fascia.</summary>
        public static MissionDef DoorPolicy()
        {
            var m = new MissionBuilder("Door Policy", MissionType.Assassination)
                .Summary("Two Marsh collectors work the door of the Velvet Kipper. One of them wears a steel vest to do it.")
                .Size(120, 44).Archer(8, 5).Quiver(4).Time(TimeOfDay.Dusk)
                .Brief("client", "Marsh takes a cut of every door in Soho. Those two collect it. The big one wears a steel vest under the dinner jacket.")
                .Brief("hero", "Then I shan't trouble the vest. That sign over his head hangs by one rope.")
                .Brief("client", "It's also live, sunshine. And mind the queue. Their only crime is the dancing.")
                .Outro("hero", "He lit up like a saint's day. The music carried on. Nobody inside could tell the difference.")
                .Outro("client", "Electrical fault. I'll have the form typed up.")
                .Hint("The neon sign is live. Slip in under the canopy's fascia, then climb to cut the rope behind it.");

            m.Ground(Mat.Stone, -10, 5, 130, 5);
            // The club: a blank brick front, a canopy over the pavement and a deep fascia board
            // hanging from the canopy's leading edge. Nothing unsteered gets in under it and stays high.
            m.Block(Mat.Stone, 72, 5, 98, 20);
            m.Block(Mat.Metal, 56, 13, 72, 13.6f);
            m.Block(Mat.Metal, 56, 9.6f, 56.8f, 13);

            var sign = m.Hang("neon_sign", 64, 13, 2.2f);
            m.Target("six_enforcer", 64, 5).Bark("Members only. And you're not dressed for it.");
            m.Prop("oil_drum", 65.6f, 5);                     // paraffin for the heaters, tucked behind him

            // The second collector leans on the firm's motor, with the queue right behind him.
            m.Prop("car", 40.5f, 5);
            m.Target("six_goon", 45, 5).Busy();
            m.Civilian("six_civilian", 49, 5).Busy();
            m.Civilian("six_civilian", 50.6f, 5);
            m.Civilian("six_civilian", 52.2f, 5).Busy();
            m.Prop("phone_box", 30, 5);
            m.Prop("crate", 100.5f, 5);
            m.Prop("crate", 101.6f, 5);
            m.Prop("barrel", 112, 5);

            m.Coins(20, 11, 32, 12, 4);
            m.Coins(58.5f, 8.4f, 62.5f, 10.6f, 3);
            m.Focus(66, 23);
            m.Coins(74, 22, 92, 22, 4);
            m.Relic(106, 8);

            m.Decor("street_lamp", 24, 5).Decor("street_lamp", 54, 5, 1f, -2).Decor("pillar_box", 34, 5).Decor("scooter", 47, 5, 1f, 1)
             .Decor("billboard", 85, 20, 1.2f, -2).Decor("palm_pot", 70.6f, 5).Decor("dustbin", 103.5f, 5).Decor("dustbin", 104.6f, 5)
             .Decor("traffic_cone", 37, 5).Decor("street_lamp", 114, 5, 1f, -2);
            m.Wildlife("pigeon", 85, 20.5f, 4).Wildlife("alley_cat", 108, 5, 1).Wildlife("rat", 102, 5, 2);

            m.Optional(OptKind.EnvironmentKills, 1).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 2 — the safe on a rope, hanging in front of the window of the man who owns it.</summary>
        public static MissionDef ASafePairOfHands()
        {
            var m = new MissionBuilder("A Safe Pair of Hands", MissionType.Assassination)
                .Summary("Marsh's loan book lives above a pawnshop. Its keeper is upstairs; his minder is under the safe.")
                .Size(130, 48).Archer(8, 5).Quiver(3).Time(TimeOfDay.Night).Weather(Weather.Rain)
                .Brief("client", "Lenny Pike keeps Marsh's loan book over the pawnshop on Cutler Row. His minder's downstairs, watching a new safe go up.")
                .Brief("hero", "On a rope. Over his own head.")
                .Brief("client", "They're villains, Robin, not engineers.")
                .Brief("hero", "And the window is behind the safe. Remove one and the view improves.")
                .Outro("client", "Pavement subsidence. Happens all the time. Don't look at me like that.")
                .Outro("hero", "One rope, two debts settled. The tea afterwards was adequate.")
                .Hint("Duck under the hanging signboard, then climb. A rope cut high enough leaves the arrow level with the window.");

            m.Ground(Mat.Stone, -10, 5, 140, 5);
            // Pawnshop: shuttered ground floor, office above with one front window and a skylight.
            m.Block(Mat.Stone, 78, 5, 106, 12);
            m.Block(Mat.Stone, 78, 12, 78.6f, 13);
            m.Block(Mat.Stone, 78, 15.6f, 78.6f, 19);
            m.Block(Mat.Stone, 105.4f, 12, 106, 19);
            m.Block(Mat.Stone, 78, 19, 90, 20);
            m.Block(Mat.Stone, 93, 19, 106, 20);
            m.Block(Mat.Stone, 78, 20, 79, 23.6f);
            // Hoist beam and the three-ball signboard hanging off its end: a wall that starts at 12 m.
            m.Block(Mat.Metal, 65.5f, 23, 78, 23.6f);
            m.Block(Mat.Wood, 65.5f, 12, 66.3f, 23);
            m.Backdrop(Mat.Stone, 78.6f, 12, 78.6f, 19, 105.4f, 19, 105.4f, 12);

            m.Hang("safe", 72, 23, 8);
            m.Target("six_enforcer", 72, 5).Bark("Left a bit. Your other left.");
            m.Prop("glass_pane", 78.3f, 13);
            m.Prop("glass_pane", 91.5f, 18.3f).Rot(90);       // skylight

            m.Box(Mat.Wood, 85, 12, 2.4f, 1f).Static().Hp(20).Flammable(); // desk
            m.Target("six_goon", 87.5f, 12).Busy().Bark("That's coming out of somebody's interest.");
            m.Stack("crate", 102.5f, 12, 2);
            m.Prop("crate", 101.3f, 12);
            m.Prop("barrel", 97, 12);

            // The firm's driver, bored, by the car. Entirely optional.
            m.Prop("car", 61.5f, 5);
            m.Guard("six_driver", 57.5f, 5).Busy();
            m.Prop("crate_large", 110, 5);

            m.Coins(52, 9.5f, 58, 10.5f, 3);
            m.Boost(62.5f, 10.6f);
            m.Coins(67.5f, 12.4f, 70.5f, 14.6f, 3);
            m.Focus(60, 27);
            m.Coins(70, 27, 86, 24, 4);
            m.Relic(69, 20.5f);

            m.Decor("street_lamp", 30, 5).Decor("street_lamp", 52, 5, 1f, -2).Decor("pillar_box", 44, 5).Decor("dustbin", 76.4f, 5)
             .Decor("billboard", 99, 20, 1f, -2).Decor("scooter", 36, 5).Decor("traffic_cone", 69, 5).Decor("traffic_cone", 75, 5)
             .Decor("palm_pot", 95, 12).Decor("rope_coil", 74, 5);
            m.Wildlife("pigeon", 84, 20.5f, 3).Wildlife("alley_cat", 40, 5, 1).Wildlife("rat", 112, 5, 2);

            m.Optional(OptKind.ArrowsAtMost, 1).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 3 — oil drums. A dockside shed of contraband, one chain on the floor and one crate upstairs.</summary>
        public static MissionDef GoodsInwards()
        {
            var m = new MissionBuilder("Goods Inwards", MissionType.Siege)
                .Summary("Three crates of Marsh's untaxed cigarettes sit in a shed on Gallions Wharf, among his fuel drums.")
                .Size(140, 46).Archer(8, 5).Quiver(4).Time(TimeOfDay.Night).Weather(Weather.Fog)
                .Brief("client", "Shed nine. Three crates of cigarettes that never met a customs man. I want them gone before they become evidence I have to count.")
                .Brief("hero", "He stores them beside his fuel.")
                .Brief("client", "Marsh hates paying for two sheds. Two on the floor, one up on the mezzanine. The watchman's fire is still lit, if you want it.")
                .Outro("hero", "The shed has a skylight now. Most of the roof, in fact.")
                .Outro("client", "Spontaneous combustion. Tobacco's a filthy habit.")
                .Hint("One drum sets off its neighbours. The mezzanine crate needs an arrow that comes in low and climbs.");

            m.Ground(Mat.Stone, -10, 5, 126, 5, 126, 1, 150, 1);
            m.Water(126, 1, 150, 4);
            // Shed nine: door 6 m high, skylight, mezzanine across the back two thirds.
            m.Block(Mat.Metal, 58, 11, 59, 21);
            m.Block(Mat.Metal, 58, 21, 76.7f, 22);
            m.Block(Mat.Metal, 79.3f, 21, 118, 22);
            m.Block(Mat.Metal, 117, 5, 118, 21);
            m.Platform(Mat.Wood, 90, 117, 13, 1f);
            m.Backdrop(Mat.Metal, 59, 5, 59, 21, 117, 21, 117, 5);
            m.Prop("glass_pane", 78, 20.3f).Rot(90);

            // Floor: crate A by the door, a run of drums, crate C under the skylight.
            m.Prop("crate_large", 64.5f, 5).Objective();
            m.Prop("oil_drum", 66.3f, 5);
            m.Prop("oil_drum", 68.7f, 5);
            m.Prop("oil_drum", 71.1f, 5);
            m.Prop("oil_drum", 73.5f, 5);
            m.Prop("oil_drum", 75.9f, 5);
            m.Prop("crate_large", 77.9f, 5).Objective();
            m.Prop("oil_drum", 79.9f, 5);
            // An engine block on a hoist, directly over the middle drum.
            m.Hang("weight", 71.1f, 21, 7);

            // Mezzanine: crate B between two drums.
            m.Prop("oil_drum", 100.3f, 13);
            m.Prop("crate_large", 102, 13).Objective();
            m.Prop("oil_drum", 103.7f, 13);
            m.Guard("six_goon", 110, 13).Patrol(106, 115).Bark("Who left the door open?");
            m.Guard("six_goon", 88, 5).Patrol(83, 96);

            // Ordinary stock.
            m.Stack("crate", 93, 5, 3);
            m.Pyramid("crate", 106, 5, 3);
            m.Prop("barrel", 99, 5);
            m.Prop("barrel", 100.1f, 5);
            m.Stack("crate", 113.5f, 13, 2);
            m.Prop("sack", 95, 13);
            m.Prop("sack", 96.1f, 13);
            m.Prop("crate", 52, 5);
            m.Prop("crate", 53.1f, 5);

            // The watchman's brazier outside the door: fly through it for a fire arrow.
            m.Fire(48.4f, 5, 49.8f, 7);

            m.Coins(30, 10, 44, 10, 4);
            m.Coins(60.5f, 10.4f, 68.5f, 13.6f, 3);
            m.Boost(84, 14.6f);
            m.Focus(70, 26);
            m.Coins(76, 27, 78, 23, 3);
            m.Relic(112, 9);

            m.Decor("dustbin", 49.1f, 5).Decor("crane", 132, 5, 2.2f, -2).Decor("street_lamp", 36, 5).Decor("rope_coil", 56, 5)
             .Decor("billboard", 88, 22, 1f, -2).Decor("traffic_cone", 61, 5).Decor("rope_coil", 121, 5).Decor("dustbin", 120, 5)
             .Decor("street_lamp", 123, 5, 1f, -2);
            m.Wildlife("rat", 96, 5, 3).Wildlife("pigeon", 90, 22.5f, 4).Wildlife("alley_cat", 54, 7, 1);

            m.Optional(OptKind.ChainReaction, 3).Optional(OptKind.ArrowsAtMost, 1);
            return m.Build();
        }

        /// <summary>Mission 4 — the hunt. A guard dog doing lengths of a scrapyard shed under a car on a rope.</summary>
        public static MissionDef BewareOfThePrincess()
        {
            var m = new MissionBuilder("Beware of the Princess", MissionType.Hunt)
                .Summary("Marsh's scrapyard is guarded by a dog called Princess. Hale's last three constables call her other things.")
                .Size(150, 46).Archer(8, 5).Quiver(4).Time(TimeOfDay.Dusk)
                .Brief("client", "Marsh's ledgers go into that yard and come out as cubes. I can't get a man past the dog. Her name is Princess.")
                .Brief("hero", "I have faced boars, lions and a bear. I should still like to do this from here.")
                .Brief("client", "Sensible. She runs the crusher shed end to end. There's a saloon car on the crane rope she passes under.")
                .Outro("hero", "I am not proud of it. I am, however, intact.")
                .Outro("client", "Crushed by falling scrap. In a scrapyard. Even I believe that one.")
                .Hint("She is fast, so lead her. Come in under the shed roof and cut the rope a moment before she arrives.");

            m.Ground(Mat.Dirt, -10, 5, 160, 5);
            m.Block(Mat.Metal, 40, 5, 40.6f, 10.5f);          // corrugated fence
            // Crusher shed: a wall of car cubes each end, tin roof on the far one, open slot on the near side.
            m.Block(Mat.Metal, 50, 5, 56, 12);
            m.Block(Mat.Metal, 98, 5, 104, 17.6f);
            m.Block(Mat.Metal, 60, 17, 98, 17.6f);
            // More scrap beyond, with a gap worth a look.
            m.Block(Mat.Metal, 116, 5, 122, 11);
            m.Block(Mat.Metal, 128, 5, 136, 14);

            m.Hang("car", 72, 17, 5);
            m.Hang("weight", 88, 17, 6);
            m.Target("six_dog", 76, 5).Patrol(58, 96);
            m.Prop("oil_drum", 57, 5);                        // where she turns
            m.Guard("six_goon", 93.5f, 5).Sleep().Bark("Princess? Who's a good... oh.");

            m.Stack("crate", 44, 5, 2);
            m.Prop("barrel", 46, 5);
            m.Prop("crate_large", 110, 5);
            m.Prop("barrel", 112, 5);
            m.Prop("oil_drum", 124, 5);
            m.Prop("crate", 140, 5);
            m.Prop("crate", 141.1f, 5);

            m.Coins(44, 16, 54, 15, 4);
            m.Focus(57.5f, 14.5f);
            m.Coins(62, 14.5f, 68, 14.5f, 3);
            m.Coins(78, 14, 84, 14, 3);
            m.Coins(106, 20, 118, 14, 4);
            m.Relic(125, 7.5f);

            m.Decor("crane", 82, 17.6f, 2f, -2).Decor("dustbin", 36, 5).Decor("traffic_cone", 42.5f, 5).Decor("rope_coil", 48, 5)
             .Decor("billboard", 20, 5, 1f, -2).Decor("scooter", 26, 5).Decor("rock_small", 108, 5).Decor("bones", 66, 5)
             .Decor("bush", 146, 5).Decor("street_lamp", 38, 5, 1f, -2);
            m.Wildlife("rat", 62, 5, 3).Wildlife("pigeon", 53, 12, 3).Wildlife("alley_cat", 119, 11, 1);

            m.Optional(OptKind.EnvironmentKills, 1).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 5 — the live rail. Couriers on a plank slung over the tracks of a station that was never switched off.</summary>
        public static MissionDef CurrentAffairs()
        {
            var m = new MissionBuilder("Current Affairs", MissionType.Assassination)
                .Summary("Marsh's couriers cross a disused tube station on a plank slung over rails that are still live.")
                .Size(124, 34).Archer(8, 8).Quiver(3).Time(TimeOfDay.Interior)
                .Brief("client", "Fenner Street. Closed since the war, officially. Marsh's couriers use it nightly. Nobody ever switched the current off.")
                .Brief("hero", "They cross the rails on a plank hung from the roof.")
                .Brief("client", "With the week's takings and a man in a steel vest. I'd call that poor planning.")
                .Brief("hero", "I'd call it an opening.")
                .Outro("client", "Trespassers on the line. The posters do warn you.")
                .Outro("hero", "There was a man with a guitar by the stairs. I left him alone. It was a near thing.")
                .Hint("Nothing unsteered clears the arch and stays level. Fly under it, flatten out, and part either rope.");

            m.Ground(Mat.Stone, -10, 8, 60, 8, 60, 2, 70, 2, 70, 8, 134, 8);
            m.Ceiling(Mat.Stone, -10, 22, 26, 22, 30, 21, 106, 21, 110, 15, 134, 15);
            m.Block(Mat.Stone, 40, 12, 42, 22);               // arch between the ticket hall and the platforms
            m.Electric(60, 2, 70, 2.8f);

            // The walkway: one rigid deck on a rope bridle from a single roof hook.
            var deck = m.Box(Mat.Wood, 65, 7.7f, 9.6f, 0.3f);
            m.Rope(null, 65, 20.8f, deck, 62, 8);
            m.Rope(null, 65, 20.8f, deck, 68, 8);
            m.Target("six_enforcer", 65.6f, 8).Bark("Don't look down. Don't look at me either.");
            m.Target("six_goon", 67.7f, 8).Bark("It hums. Why does it hum?");

            // Far platform: a look-out, a leak, and the old traction switch on the signal cabin.
            m.Block(Mat.Stone, 96, 8, 99, 12);
            m.Guard("six_goon", 82, 8).Patrol(76, 88);
            var puddle = m.Electric(77, 8, 87, 8.5f).Off();
            m.Lever(97.5f, 12).Does(puddle, Verb.Enable);

            m.Civilian("six_civilian", 27, 8).Busy().Bark("Any requests?");
            m.Prop("crate", 52, 8);
            m.Prop("crate", 53.1f, 8);
            m.Prop("crate", 52.5f, 9);
            m.Prop("barrel", 91, 8);
            m.Stack("crate", 104, 8, 2);
            m.Prop("sack", 73, 8);

            m.Coins(30, 10.5f, 38, 11, 3);
            m.Coins(44, 11, 56, 10.6f, 4);
            m.Focus(50, 15);
            m.Coins(74, 12, 92, 13.5f, 4);
            m.Relic(66, 5.2f);

            m.Decor("billboard", 16, 11, 1f, -2).Decor("billboard", 84, 12, 1f, -2).Decor("dustbin", 34, 8).Decor("traffic_cone", 58.6f, 8)
             .Decor("traffic_cone", 71.4f, 8).Decor("rope_coil", 55, 8).Decor("bones", 63, 2).Decor("bar_stool", 26, 8)
             .Decor("dustbin", 107, 8).Decor("street_lamp", 46, 8, 1f, -2);
            m.Wildlife("rat", 64, 2.2f, 3).Wildlife("rat", 102, 8, 2).Wildlife("pigeon", 48, 8, 2);

            m.Optional(OptKind.MultiKill, 2).Optional(OptKind.AllHostiles);
            return m.Build();
        }
    }
}
