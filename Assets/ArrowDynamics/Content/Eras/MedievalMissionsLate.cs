using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Medieval missions 15–20: long flights, interiors, timing, several jobs at once, and finally
    /// Baron Blackthorne, who was under B all along.
    /// </summary>
    public static partial class MedievalMissions
    {
        /// <summary>
        /// Mission 15 — the abbey. A knight in sanctuary kneels at the crossing under the bell tower,
        /// on the crypt's trapdoor. In at a belfry louvre to cut the bell rope, or the length of the
        /// nave to the sacristy lever. His steward reads in the gallery behind the rose window.
        /// </summary>
        public static MissionDef RingingEndorsement()
        {
            var m = new MissionBuilder("Ringing Endorsement", MissionType.Assassination)
                .Summary("Sir Piers Pike has claimed sanctuary in St Wendreda's. Sanctuary, Pemberton notes, is a roof and not a promise.")
                .Size(200, 60).Archer(10, 12).Quiver(5).Time(TimeOfDay.Dusk)
                .Brief("client", "P. Sir Piers Pike. I skipped him last month because P is also me, and I lost my nerve over the paperwork.")
                .Brief("hero", "He's in an abbey.")
                .Brief("client", "He is praying at the crossing, under the great bell, with his steward upstairs counting Blackthorne's money. Do not shoot any monks. They are on my side, for now.")
                .Brief("hero", "The bell hangs on a rope in the tower and the crossing floor is a trapdoor to the crypt. It's a very candid building.")
                .Outro("hero", "Sir Piers met the bell. The abbot has rung it since, carefully, and called it a judgement. He sent Pemberton the bill for the floor.")
                .Hint("The bell rope is inside the tower: fly in through a louvre. The crypt lever is at the east end of the nave, past the rood screen.");

            m.Ground(-10, 12, 26, 12, 32, 8, 121, 8, 121, 0, 127, 0, 127, 8, 210, 8);

            // West front: a door, a glazed rose window, a parapet.
            m.Block(Mat.Stone, 80, 10.8f, 82, 19.6f);
            m.Block(Mat.Stone, 80, 22, 82, 30);
            m.Prop("glass_pane", 81, 19.6f);
            m.Guard("med_archer", 81, 32).Bark("Sanctuary! It's sanctuary! There's a sign!");

            // The nave, roofed except at the crossing, where the tower rises.
            m.Block(Mat.Stone, 79, 30, 120, 32);
            m.Block(Mat.Stone, 128, 30, 171, 32);
            m.Block(Mat.Stone, 168, 8, 170, 30);
            m.Backdrop(Mat.Stone, 82, 8, 82, 30, 168, 30, 168, 8);
            m.Block(Mat.Wood, 109.7f, 8, 110.3f, 15);                       // rood screen

            // The crossing tower: louvres both sides, the great bell on its rope, a spire.
            m.Block(Mat.Stone, 119, 32, 120, 44);
            m.Block(Mat.Stone, 119, 47.5f, 120, 50);
            m.Block(Mat.Stone, 128, 32, 129, 44);
            m.Block(Mat.Stone, 128, 47.5f, 129, 50);
            m.Block(Mat.Stone, 118.6f, 50, 129.4f, 51);
            m.Solid(Mat.Stone, 118.6f, 51, 124, 56, 129.4f, 51);
            m.Backdrop(Mat.Stone, 120, 32, 120, 50, 128, 50, 128, 32);
            m.Hang("bell", 124, 49.5f, 6);

            // The crypt under the crossing, and the trapdoor over it.
            m.Prop("spikes", 122.6f, 0);
            m.Prop("spikes", 125.2f, 0);
            var crypt = m.Trapdoor(121, 127, 8);
            m.Target("med_knight", 124, 8).Sit().Bark("Sanctuary! I have sanctuary! I paid for it!");

            // Altar, candles and the sacristy lever behind them.
            m.Block(Mat.Stone, 130, 8, 133, 9.2f);
            m.Prop("torch", 131.5f, 9.2f);
            m.Lever(164.5f, 8).Does(crypt, Verb.Release);

            // The gallery: the steward with the money, his candle and his ledgers.
            m.Platform(Mat.Stone, 140, 168, 20, 0.6f);
            m.Target("med_noble", 156, 20).Bark("Nine hundred and... who let the arrow in?");
            m.Prop("crate", 152.6f, 20);
            m.Prop("crate", 152.6f, 21);
            m.Prop("barrel", 160, 20);
            m.Prop("torch", 167.4f, 21);

            // Sir Piers's men, and the brothers.
            m.Guard("med_guard", 96, 8).Patrol(85, 107);
            m.Guard("med_guard", 116, 8).Sentry();
            m.Civilian("med_monk", 102, 8).Sit();
            m.Civilian("med_monk", 138, 8).Sit().Bark("Brother, was that the bell?");
            m.Civilian("med_monk", 52, 8).Busy();
            m.Civilian("med_monk", 62, 8).Patrol(56, 70).Bark("We don't take sides. We take donations.");

            m.Focus(36, 22).Boost(56, 30);
            m.Coins(66, 34, 110, 45, 5).Focus(92, 40);                     // up along the roof to the louvre
            m.Coins(70, 21, 78, 21, 2);                                    // or in through the rose window
            m.Coins(84, 10, 104, 16, 3).Boost(112, 17.5f).Focus(140, 13);  // or in at the door, over the screen, down the nave
            m.Relic(121.4f, 35);                                           // up the tower shaft, from inside

            m.Decor("stained_glass", 150, 12, 1.1f, -2).Decor("stained_glass", 96, 18, 1f, -2).Decor("banner", 116, 22, 1f, -1).Decor("throne", 135, 8, 0.8f, -1)
             .Decor("well", 46, 8, 0.9f, -1).Decor("oak_tree", 18, 12, 1.1f, -2).Decor("oak_tree", 186, 8, 1.2f, -2).Decor("bones", 124, 0.5f)
             .Decor("bush", 66, 8).Decor("grass_tuft", 40, 8).Decor("cart", 176, 8, 1f, -1).Decor("bones", 196, 8).Decor("castle_window", 160, 24, 0.8f, -2);
            m.Wildlife("crow", 124, 58, 4).Wildlife("chicken", 58, 8, 3).Wildlife("rabbit", 192, 8, 2);

            m.Optional(OptKind.EnvironmentKills, 1).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>
        /// Mission 16 — the dungeon. Up the castle drain from the river (a steering tunnel), or down the
        /// air shaft from the bailey to the jailer's lever. Two cages hang over the floor; a third
        /// stands on a latched trapdoor over the lower cell.
        /// </summary>
        public static MissionDef CellDivision()
        {
            var m = new MissionBuilder("Cell Division", MissionType.Rescue)
                .Summary("Lord Quarrendon holds three of Pemberton's reeves in his dungeon for 'arrears'. Fetch them out by the drains.")
                .Size(220, 56).Archer(10, 14).Quiver(5).Time(TimeOfDay.Night)
                .Brief("client", "Quarrendon has locked up three of my reeves for collecting rent in his villages. Which, technically, they were.")
                .Brief("hero", "His dungeon's inside the rock. One way in from the bailey, one from the river.")
                .Brief("client", "The river way is the castle drain. I am told it is perfectly navigable if you are an arrow, or a rat.")
                .Brief("hero", "Two cages on ropes, one on a trapdoor, and a jailer's lever under the air shaft that drops the lot. Quarrendon kept the instructions simple.")
                .Outro("hero", "Three reeves, slightly bent, walked out of Quarrendon's dungeon and asked to be paid for the week. Pemberton docked them for the cages.")
                .Hint("Cages break open when dropped. The drain from the river leads up into the dungeon; the air shaft in the bailey falls straight onto the jailer's lever.");

            m.Ground(-10, 14, 18, 14, 20, 6, 56, 6, 58, 10, 74, 13, 88, 16, 170, 16, 170, 30, 230, 30);
            m.Water(20, 6, 57, 9.6f);

            // The rock over the drain and the dungeon, split by the air shaft.
            m.Solid(Mat.Stone, 58, 14.6f, 74, 17.6f, 88, 20.6f, 90, 26, 130, 26, 130, 30, 58, 30);
            m.Solid(Mat.Stone, 133, 26, 170, 26, 170, 30, 133, 30);
            m.Backdrop(Mat.Stone, 88, 16, 88, 26, 170, 26, 170, 16);

            // Quarrendon's curtain wall on the cliff top, and the well-house over the shaft.
            m.Block(Mat.Stone, 62, 30, 66, 41);
            m.Block(Mat.Stone, 62, 41, 63, 42.4f);
            m.Block(Mat.Stone, 65, 41, 66, 42.4f);
            m.Block(Mat.Wood, 129, 34.6f, 134, 35.2f);
            m.Backdrop(Mat.Wood, 129, 30, 129, 34.6f, 129.4f, 34.6f, 129.4f, 30);
            m.Backdrop(Mat.Wood, 133.6f, 30, 133.6f, 34.6f, 134, 34.6f, 134, 30);
            m.Guard("med_archer", 64, 41).Bark("Something's in the drain! Something with feathers!");
            m.Guard("med_guard", 110, 30).Patrol(90, 126);
            m.Block(Mat.Stone, 180, 30, 196, 46);                          // the keep
            m.Guard("med_noble", 188, 46).Bark("They owe me rent! Well, their master does!");

            // Cages one and two, on ropes from the dungeon roof.
            var cageA = m.Hang("cage", 104, 26, 2);
            m.Captive("med_peasant", cageA).Bark("I'd like it noted I was only counting.");
            var cageB = m.Hang("cage", 116, 26, 2);
            m.Captive("med_peasant", cageB);

            // Cage three, on a latched trapdoor over the lower cell.
            m.Block(Mat.Stone, 138, 16, 142, 20);
            m.Block(Mat.Stone, 148, 16, 152, 20);
            var drop = m.Trapdoor(142, 148, 20);
            var cageC = m.Prop("cage", 145, 20);
            m.Captive("med_peasant", cageC).Bark("Is that the drains? Is someone coming up the drains?");

            // The jailer's lever, straight under the air shaft.
            m.Lever(131.5f, 16).Does(cageA.rope, Verb.Release).Does(cageB.rope, Verb.Release).Does(drop, Verb.Release);

            m.Guard("med_guard", 112, 16).Patrol(94, 128).Bark("Who's rattling? Stop rattling.");
            m.Guard("med_knight", 160, 16).Sentry();
            m.Prop("torch", 89, 21);
            m.Prop("torch", 136, 22);
            m.Prop("barrel", 165, 16);
            m.Prop("crate", 166.2f, 16);
            m.Prop("weapon_rack", 155, 16);

            m.Focus(30, 13).Coins(36, 12.5f, 54, 12, 4);                  // low over the river
            m.Boost(62, 12.6f).Coins(66, 13.8f, 84, 17.6f, 4).Focus(80, 16.8f);   // up the drain
            m.Coins(94, 20, 112, 20, 3);                                   // through the dungeon, between the cage ropes
            m.Boost(44, 40).Focus(80, 44).Coins(110, 40, 131.5f, 33, 4);   // or over the wall and down the shaft
            m.Relic(168, 24.8f);                                           // the far corner of the dungeon, past the knight

            m.Decor("bones", 98, 16).Decor("bones", 146, 16.2f).Decor("rope_coil", 126, 16).Decor("shield_wall", 158, 19, 1f, -1)
             .Decor("castle_window", 188, 36, 1f, 1).Decor("banner", 64, 34, 1f, 1).Decor("well", 131.5f, 30, 0.8f, -2).Decor("oak_tree", 12, 14, 1.1f, -2)
             .Decor("bush", 4, 14).Decor("rock_small", 50, 6).Decor("oak_tree", 206, 30, 1.2f, -2).Decor("cart", 150, 30, 1f, -1).Decor("tent", 214, 30, 0.9f, -2);
            m.Wildlife("crow", 120, 36, 3).Wildlife("rabbit", 8, 14, 1).Wildlife("chicken", 150, 30, 3);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }

        /// <summary>
        /// Mission 17 — the barge. Blackthorne's silver comes downriver on a barge with Sir Roland in
        /// plate at the bow and powder at the stern. A crane on the wharf, a raised portcullis on the
        /// town water-gate (with its own lever), and a clock.
        /// </summary>
        public static MissionDef BargePole()
        {
            var m = new MissionBuilder("Barge Pole", MissionType.Ambush)
                .Summary("Sir Roland Rudge brings Blackthorne's pay chest down the Rudd by barge. It is not to reach the castle landing.")
                .Size(280, 50).Archer(10, 16).Quiver(6).Time(TimeOfDay.Dawn).Weather(Weather.Fog).TimeLimit(64)
                .Brief("client", "R. Sir Roland Rudge. He is bringing Blackthorne's pay chest down the river. Without it, Blackthorne's men go unpaid.")
                .Brief("hero", "And unpaid men go home.")
                .Brief("client", "Unpaid men go to whoever is paying. I am considering it. Roland rides at the bow in full plate and sits on the powder like a hen.")
                .Brief("hero", "The wharf crane is over the channel. The water-gate has its portcullis up. The barge takes about a minute to pass the lot.")
                .Outro("hero", "The Rudd has Blackthorne's pay chest now, and Sir Roland to mind it. Pemberton has bought a long pole and a short boat.")
                .Hint("The barge comes to you. Drop the crane's weight or the water-gate portcullis as Sir Roland passes under. The powder is at the stern.");

            m.Ground(-10, 16, 18, 16, 20, 0, 290, 0);
            m.Water(20, 0, 290, 6.2f);

            // The barge: Sir Roland at the bow, his men amidships, the powder at the stern.
            var barge = m.Box(Mat.Wood, 250, 5.4f, 10, 1.2f).Unbreakable().Path(3.5f, LoopMode.Once, 22, 6);
            m.Target("med_knight", 246.5f, 6.6f).On(barge).Bark("Steady. Steady. Who's steering?");
            m.Target("med_archer", 250.6f, 6.6f).On(barge);
            m.Target("med_guard", 252.2f, 6.6f).On(barge).Bark("I told him. I said, don't sit on the powder.");
            m.Prop("hay_bale", 248.6f, 6.6f).On(barge);
            m.Prop("powder_keg", 253.4f, 6.6f).On(barge);
            m.Prop("powder_keg", 254.4f, 6.6f).On(barge);

            // The bridge upriver, with Blackthorne's men keeping watch.
            m.Block(Mat.Stone, 194, 13, 210, 14.5f);
            m.Backdrop(Mat.Stone, 194, 0, 194, 13, 196, 13, 196, 0);
            m.Backdrop(Mat.Stone, 208, 0, 208, 13, 210, 13, 210, 0);
            m.Guard("med_archer", 200, 14.5f);
            m.Guard("med_guard", 205, 14.5f).Patrol(197, 208);

            // The wharf crane, its weight slung over the channel.
            m.Backdrop(Mat.Wood, 133.6f, 0, 133.6f, 19, 134.4f, 19, 134.4f, 0);
            m.Block(Mat.Wood, 132, 19, 146, 19.6f);
            m.Hang("weight", 142, 19, 6);
            m.Civilian("med_peasant", 128, 7).Busy();
            m.Platform(Mat.Wood, 122, 132, 7, 0.6f);                       // the wharf landing stage

            // The town water-gate: wall over the river, portcullis drawn up on the downstream face.
            m.Block(Mat.Stone, 66, 13, 72, 30);
            m.Block(Mat.Stone, 66, 30, 67, 31.4f);
            m.Block(Mat.Wood, 72, 19, 76, 19.6f);
            var gate = m.Hang("portcullis", 73.8f, 19, 4);
            m.Lever(70.5f, 30).Does(gate.rope, Verb.Release);
            m.Guard("med_guard", 68.4f, 30).Sentry().Bark("Gate's up for the barge. Gate stays up for the barge.");
            m.Prop("torch", 72.4f, 14);

            m.Focus(32, 22).Boost(40, 26);
            m.Coins(50, 30, 66, 33, 3);                                    // up to the gatehouse lever
            m.Coins(78, 18, 92, 15, 3).Boost(96, 16).Focus(116, 20);       // or on downriver for the crane
            m.Coins(124, 21, 138, 21, 3);
            m.Boost(160, 20).Focus(184, 18);
            m.Relic(202, 12.2f);                                           // under the far bridge

            m.Decor("oak_tree", 12, 16, 1.2f, -2).Decor("oak_tree", 100, 4, 1.4f, -2).Decor("oak_tree", 170, 4, 1.3f, -2).Decor("oak_tree", 236, 4, 1.4f, -2)
             .Decor("banner", 69, 22, 1f, 1).Decor("castle_window", 69, 16, 0.8f, 1).Decor("rope_coil", 124, 7.6f).Decor("cart", 126, 7.6f, 0.8f, -1)
             .Decor("tent", 262, 4, 1f, -2).Decor("bush", 2, 16).Decor("banner", 202, 14.5f, 0.8f, -1).Decor("well", 156, 4, 0.8f, -2);
            m.Wildlife("crow", 140, 24, 4).Wildlife("chicken", 126, 7.6f, 2).Wildlife("rabbit", 6, 16, 1);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }
    }
}
