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
                .Hint("Dropped cages break open. The river drain climbs into the dungeon; the bailey air shaft falls straight onto the jailer's lever.");

            m.Ground(-10, 14, 18, 14, 20, 6, 56, 6, 58, 10, 74, 13, 88, 16, 142, 16, 142, 13, 148, 13, 148, 16, 170, 16, 170, 30, 230, 30);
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

            // Cage three, on a latched trapdoor over the lower cell. The cell is sunk below the floor so
            // the leaf swings clear and the cage falls far enough to burst; it sits a hair into the leaf
            // so it wakes when the leaf goes.
            m.Block(Mat.Stone, 138, 16, 142, 20);
            m.Block(Mat.Stone, 148, 16, 152, 20);
            var drop = m.Trapdoor(142, 148, 20);
            var cageC = m.Prop("cage", 145, 19.99f);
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

            m.Decor("bones", 98, 16).Decor("bones", 146, 13.2f).Decor("rope_coil", 126, 16).Decor("shield_wall", 158, 19, 1f, -1)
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
            m.Civilian("med_peasant", 4, 16).Busy().Bark("I was fishing. I'm not now, am I.");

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
             .Decor("banner", 69, 22, 1f, 1).Decor("castle_window", 69, 16, 0.8f, 1).Decor("rope_coil", 14, 16).Decor("cart", 126, 4, 0.8f, -2)
             .Decor("tent", 262, 4, 1f, -2).Decor("bush", 2, 16).Decor("banner", 202, 14.5f, 0.8f, -1).Decor("well", 156, 4, 0.8f, -2);
            m.Wildlife("crow", 140, 24, 4).Wildlife("chicken", 2, 16, 2).Wildlife("rabbit", 6, 16, 1);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>
        /// Mission 18 — Blackthorne's outer castle, three gates deep. The barbican gate under a cauldron
        /// of oil; the gatehouse gate behind its own powder, reached low on the bailey tailwind; the inner
        /// gate up on the motte beside a torch, reached high through the headwind or through the opened
        /// gatehouse.
        /// </summary>
        public static MissionDef HostileTakeover()
        {
            var m = new MissionBuilder("Hostile Takeover", MissionType.Siege)
                .Summary("Sir Simon Stoat holds Stoatsford for Blackthorne: three gates, one behind the other. Pemberton wants all three open.")
                .Size(280, 64).Archer(10, 16).Quiver(6).Time(TimeOfDay.Day)
                .Brief("client", "S. Sir Simon Stoat, who holds Stoatsford for Blackthorne. It is the last castle between me and him.")
                .Brief("hero", "Barbican, gatehouse, inner gate. Three doors.")
                .Brief("client", "My levies will do the rest. They are very good at rest. Open the gates and I shall take the castle into my care.")
                .Brief("hero", "The wind's against anything high and behind anything low along the bailey. Oil over the first gate, powder by the second, a torch beside the third.")
                .Outro("hero", "Stoatsford is open on all three sides that matter. Pemberton's levies walked in and asked where lunch was. Sir Simon has gone to Blackthorne.")
                .Hint("Low along the bailey the wind helps; above the walls it fights you. Clear the gatehouse and the low road goes all the way to the motte.");

            m.Ground(-10, 8, 122, 8, 122, 2, 134, 2, 134, 8, 180, 8, 198, 22, 310, 22);

            // Pemberton's lines: the archer's platform, a torch, a catapult nobody can work.
            m.Platform(Mat.Wood, 4, 16, 16, 0.6f);
            m.Backdrop(Mat.Wood, 5, 8, 5, 15.4f, 5.4f, 15.4f, 5.4f, 8);
            m.Backdrop(Mat.Wood, 14.6f, 8, 14.6f, 15.4f, 15, 15.4f, 15, 8);
            m.Block(Mat.Wood, 21.8f, 8, 22.2f, 15.6f);
            m.Prop("torch", 22, 15.6f);
            var arm = m.Catapult(34, 8, true, out var shot);
            m.Lever(36.6f, 8).Does(arm, Verb.Release);

            // Gate one: the barbican, with the oil hung out over the gate on a ledge.
            m.Block(Mat.Stone, 64, 12.6f, 76, 20);
            m.Block(Mat.Stone, 64, 20, 65, 21.4f);
            m.Block(Mat.Stone, 75, 20, 76, 21.4f);
            m.Block(Mat.Stone, 62.4f, 12.6f, 64, 13.1f);
            m.Prop("cauldron", 63.3f, 13.1f);
            m.Prop("gate", 64.4f, 8).Hp(60);
            m.Guard("med_archer", 68, 20).Bark("Stoatsford does not open. Ever. It's in the deeds.");
            m.Guard("med_archer", 72, 20);

            // The outer bailey, with the wind blowing down it towards the moat.
            m.Wind(78, 8, 122, 13, 7, 0);
            m.Guard("med_guard", 96, 8).Patrol(80, 112);
            m.Prop("hay_bale", 100, 8);
            m.Prop("hay_bale", 101.5f, 8);
            m.Prop("barrel", 104, 8);
            m.Prop("torch", 76.4f, 10);

            // Gate two: moat, drawbridge, gatehouse, and the defenders' powder in the passage.
            m.Water(122, 2, 134, 6.4f);
            m.Drawbridge(134, 8, -12, 133.4f, 20);
            m.Block(Mat.Stone, 134, 12.6f, 146, 24);
            m.Block(Mat.Stone, 134, 24, 135, 25.4f);
            m.Prop("powder_keg", 138.4f, 8);
            m.Prop("powder_keg", 139.4f, 8);
            m.Prop("gate", 141, 8).Hp(60);
            m.Guard("med_knight", 140, 24).Sentry();
            m.Guard("med_archer", 144, 24);

            // The battlement wind.
            m.Wind(60, 22, 150, 40, -9, 0);

            // Inner bailey, the motte, and gate three beside its torch.
            m.Civilian("med_peasant", 156, 8).Busy().Bark("We're pressed men. We'd like to be unpressed.");
            m.Civilian("med_peasant", 162, 8).Busy();
            m.Guard("med_guard", 170, 8).Patrol(166, 178);
            m.Block(Mat.Stone, 204, 26.6f, 216, 40);
            m.Block(Mat.Stone, 216, 22, 240, 44);
            m.Prop("gate", 204.6f, 22).Hp(60);
            m.Prop("torch", 203.4f, 25.6f);
            m.Prop("hay_bale", 201.4f, 22);
            m.Guard("med_noble", 228, 44).Bark("Pemberton? Pemberton can't afford a siege!");
            m.Guard("med_archer", 210, 40);

            m.Focus(30, 20).Coins(40, 13, 58, 10.5f, 4);                   // gate one, flat and low
            m.Boost(80, 10.5f).Coins(90, 10, 120, 10, 4).Focus(110, 11);   // gate two, low along the bailey
            m.Boost(50, 30).Coins(70, 36, 130, 36, 5).Focus(100, 38);      // the high road, into the wind
            m.Boost(156, 30).Focus(172, 31).Boost(186, 29).Coins(190, 28, 200, 26.4f, 3);
            m.Relic(140, 31);                                              // over the gatehouse, in the teeth of the wind

            m.Decor("tent", 26, 8, 1f, -2).Decor("tent", 44, 8, 1.1f, -2).Decor("banner", 70, 14, 1f, 1).Decor("banner", 140, 16, 1f, 1)
             .Decor("castle_window", 228, 32, 1f, 1).Decor("shield_wall", 210, 31, 1f, 1).Decor("well", 160, 8, 0.9f, -1).Decor("cart", 88, 8, 1f, -1)
             .Decor("oak_tree", 250, 22, 1.2f, -2).Decor("oak_tree", 270, 22, 1.3f, -2).Decor("grass_tuft", 52, 8).Decor("rope_coil", 38, 8).Decor("bush", 190, 15.5f);
            m.Wildlife("crow", 140, 44, 4).Wildlife("chicken", 100, 8, 3).Wildlife("rabbit", 260, 22, 2);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.Distance, 150);
            return m.Build();
        }

        /// <summary>
        /// Mission 19 — the night before. Blackthorne's battery has three catapults loaded with powder for
        /// Pemberton's manor. Burst each charge in its cup: one in the open behind a palisade, one under a
        /// mantlet roof behind an earth bank, one in a stone emplacement with an arrow slit. Or ring the
        /// battery's firing gong and let them all go early.
        /// </summary>
        public static MissionDef EarlyRelease()
        {
            var m = new MissionBuilder("Early Release", MissionType.Sabotage)
                .Summary("Blackthorne's catapults are loaded with powder and aimed at Pemberton's roof. They fire at dawn. Tonight they shouldn't.")
                .Size(260, 60).Archer(10, 20).Quiver(6).Time(TimeOfDay.Night)
                .Brief("client", "Blackthorne has noticed me. He has three catapults on Gibbet Ridge, loaded with powder, all pointed at my roof.")
                .Brief("hero", "After the last few weeks I'd have done the same.")
                .Brief("client", "That is not the kind of thing I pay you to say. Sir Tancred works the battery. He fires at dawn, on the gong.")
                .Brief("hero", "One in the open, one in a pit under a timber roof, one behind stone with a slit for a window. And a gong that tells all three to let go.")
                .Outro("hero", "The powder went off in the cups and the gong rang for nobody. Pemberton's roof is intact. The bow hummed so loudly the crows left.")
                .Hint("Hit each powder keg in its catapult cup. The middle one hides under a roof behind an earth bank; the last one behind an arrow slit.");

            m.Ground(-10, 20, 30, 20, 40, 12, 125, 12, 128, 8, 145, 8, 148, 12, 270, 12);

            // Catapult one: in the open behind a wicker palisade.
            m.Block(Mat.Wood, 71.6f, 12, 72.4f, 17.5f);
            var armA = m.Catapult(84, 12, true, out var shotA);
            m.def.pieces.Remove(shotA.def);
            m.Prop("powder_keg", 80.8f, 14.6f).Objective();
            m.Guard("med_guard", 76, 12).Patrol(74, 78);
            m.Guard("med_archer", 90, 12).Bark("Who's out there? Is that Pemberton? Is that Pemberton's man?");

            // Catapult two: in a pit, behind an earth bank, under a timber mantlet.
            m.Solid(Mat.Dirt, 118, 12, 121, 15, 126, 15, 126, 12);
            m.Block(Mat.Wood, 124, 17, 150, 17.6f);
            var armB = m.Catapult(137, 8, true, out var shotB);
            m.def.pieces.Remove(shotB.def);
            m.Prop("powder_keg", 133.8f, 10.6f).Objective();
            m.Guard("med_guard", 141.5f, 8).Patrol(139.5f, 144);
            m.Prop("torch", 129.4f, 8);

            // Catapult three: in a stone emplacement with one arrow slit facing the archer.
            m.Block(Mat.Stone, 196, 12, 198, 17.5f);
            m.Block(Mat.Stone, 196, 19.5f, 198, 24);
            m.Block(Mat.Stone, 196, 24, 216, 25.5f);
            m.Block(Mat.Stone, 214, 12, 216, 21.5f);
            m.Backdrop(Mat.Stone, 198, 12, 198, 24, 214, 24, 214, 12);
            var armC = m.Catapult(205, 12, true, out var shotC);
            m.def.pieces.Remove(shotC.def);
            m.Prop("powder_keg", 201.8f, 14.6f).Objective();
            m.Guard("med_guard", 210, 12).Sit();

            // The firing gong, and Sir Tancred beside it.
            m.Backdrop(Mat.Wood, 166, 12, 166, 21, 166.4f, 21, 166.4f, 12);
            m.Backdrop(Mat.Wood, 173.6f, 12, 173.6f, 21, 174, 21, 174, 12);
            m.Block(Mat.Wood, 166, 21, 174, 21.5f);
            m.Gong(170, 17).Does(armA, Verb.Release).Does(armB, Verb.Release, 0.6f).Does(armC, Verb.Release, 1.2f);
            m.Guard("med_noble", 177, 12).Bark("Not yet! Dawn! It says dawn on the order!");
            m.Guard("med_knight", 186, 12).Sentry();

            // The battery's stores and the command tent beyond.
            m.Prop("crate", 100, 12);
            m.Prop("crate", 101.1f, 12);
            m.Prop("crate", 100.5f, 13);
            m.Prop("hay_bale", 156, 12);
            m.Prop("barrel", 230, 12);
            m.Prop("torch", 106, 12);
            m.Prop("torch", 236, 12);

            m.Focus(30, 25).Coins(50, 23, 74, 20, 4);                       // over the palisade to catapult one
            m.Boost(92, 20).Coins(100, 18.5f, 118, 16, 4).Focus(110, 18);       // through the slot under the mantlet
            m.Boost(150, 24).Focus(160, 26).Coins(162, 22, 168, 18.5f, 3);  // the gong
            m.Boost(180, 22).Coins(186, 20, 195, 18.5f, 3);                 // the arrow slit
            m.Relic(147, 13.6f);                                            // at the back of the mantlet pit

            m.Decor("tent", 226, 12, 1.2f, -2).Decor("tent", 244, 12, 1f, -2).Decor("banner", 236, 15, 1f, -1).Decor("banner", 206, 20, 0.9f, -1)
             .Decor("shield_wall", 72, 14, 0.9f, 1).Decor("cart", 96, 12, 1f, -1).Decor("rope_coil", 140, 8).Decor("oak_tree", 16, 20, 1.2f, -2)
             .Decor("bones", 112, 12).Decor("rock_small", 50, 14.5f).Decor("bush", 154, 12).Decor("well", 252, 12, 0.9f, -1);
            m.Wildlife("crow", 120, 30, 5).Wildlife("rabbit", 24, 20, 2).Wildlife("chicken", 240, 12, 2);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>
        /// Mission 20 — Baron Blackthorne in his great hall. Big hits: the great chandelier, the cauldron
        /// of pitch on the hoist, the dais portcullis; at 40% his men throw the gallery powder down. Phases
        /// slide a mantlet across the floor, light the hearth, and blow the shutters in. Finish on the limbs.
        /// </summary>
        public static MissionDef FiledUnderB()
        {
            var m = new MissionBuilder("Filed Under B", MissionType.Boss)
                .Summary("Baron Aldous Blackthorne. Plate, sixty years of grudges and a hall full of heavy things. The last name on the list.")
                .Size(212, 46).Archer(10, 14).Quiver(8).Time(TimeOfDay.Interior)
                .Brief("client", "B. Baron Aldous Blackthorne. He was always under B. I have been... keeping him for last.")
                .Brief("hero", "You were frightened of him.")
                .Brief("client", "I was prioritising. Every name on my list answered to him. The bishop, the sheriff, most of the river. Now he answers to you.")
                .Brief("Blackthorne", "Pemberton has sent a man with a stick. How very Pemberton.")
                .Brief("hero", "Plate everywhere but the arms and legs. Over his floor: a chandelier, a cauldron of pitch and a portcullis. He decorates like a man who is never visited.")
                .Outro("client", "Blackthorne, struck off. That concludes the list. I have started another. It is shorter, and you are not on it yet.")
                .Outro("hero", "Under his own ironmongery, in his own hall. The bow has not stopped humming. If anything it has an opinion.")
                .Hint("Ropes over his floor drop the chandelier, the pitch and the portcullis. Time each for his walk. Arms and legs take arrows.");

            m.Ground(-10, 14, 22, 14, 24, 8, 220, 8);
            m.Ceiling(-10, 40, 220, 40);
            m.Backdrop(Mat.Stone, 24, 8, 24, 40, 206, 40, 206, 8);
            m.Block(Mat.Stone, 206, 8, 212, 40);

            // Stone arches across the hall, hanging from the roof.
            m.Block(Mat.Stone, 70, 31, 72, 40);
            m.Block(Mat.Stone, 134, 31, 136, 40);

            // The hearth (lit in phase one) and the servants beside it.
            m.Block(Mat.Stone, 37, 13, 47, 13.6f);
            var hearth = m.Fire(39, 8, 45, 10.5f).Off();
            m.Civilian("med_peasant", 50, 8).Sit().Bark("We only serve. We don't take sides. We take cover.");
            m.Civilian("med_monk", 53, 8).Sit();

            // Big hits: the great chandelier, the pitch cauldron on its hoist, the dais portcullis.
            m.Hang("chandelier", 124, 40, 10);
            m.Hang("cauldron", 146, 40, 12);
            m.Hang("portcullis", 164, 40, 18);

            // The dais, the fixed gallery, and the powder gallery latched on its hinge.
            m.Block(Mat.Stone, 170, 8, 206, 10);
            m.Platform(Mat.Stone, 176, 206, 22, 0.6f);
            var powderGallery = m.Box(Mat.Wood, 171, 21.6f, 10, 0.4f).Unbreakable();
            var latch = m.Hinge(powderGallery, 176, 21.8f).Limits(-95, 95).Latched();
            m.Prop("powder_keg", 168.6f, 22);
            m.Prop("powder_keg", 169.7f, 22);
            m.Guard("med_archer", 192, 22).Bark("For the Baron! Mostly for the wages!");
            m.Guard("med_archer", 200, 22);
            m.Guard("med_knight", 186, 10).Sentry();

            // The mantlet his men slide across in phase one, and the guards on the floor.
            var mantlet = m.Box(Mat.Wood, 100, 8, 0.6f, 4.2f).Unbreakable().Path(4, LoopMode.PingPong, 108, 10.1f).Stopped();
            m.Guard("med_guard", 90, 8).Patrol(78, 98);
            m.Guard("med_guard", 112, 8).Patrol(110, 118);

            // In phase three the shutters blow in: a wind across the upper hall.
            var draught = m.Wind(24, 22, 206, 40, -7, 0).Off();

            m.Boss("med_baron", 140, 8).Patrol(114, 168)
                .Bark("I have been shot at by better men than you.")
                .Phase(0.7f, "Close ranks. Light the hearth. Let him see what he is about to lose.",
                    Act.Do(mantlet, Verb.Start), Act.Do(hearth, Verb.Enable))
                .Phase(0.4f, "Throw down the powder! Down, you fools! Not on me!",
                    Act.Do(latch, Verb.Release))
                .Phase(0.15f, "Open the shutters. Blackthorne does not die in the dark.",
                    Act.Do(draught, Verb.Enable), Act.Do(mantlet, Verb.Stop));

            m.Prop("torch", 62, 14);
            m.Prop("torch", 150, 15);
            m.Prop("barrel", 196, 10);
            m.Prop("crate", 180, 10);
            m.Prop("crate", 180, 11);

            m.Focus(30, 22).Focus(60, 26).Focus(96, 30).Focus(150, 26).Focus(110, 14);
            m.Boost(44, 24).Boost(88, 22).Boost(130, 18);
            m.Coins(40, 26, 66, 29, 4);                                    // up towards the chandelier rope
            m.Coins(78, 30, 120, 34, 4);
            m.Coins(84, 12, 108, 13, 4);                                   // low, past the mantlet
            m.Relic(204, 24.6f);                                           // behind the gallery crossbowmen

            m.Decor("throne", 194, 10, 1.1f, -1).Decor("banner", 180, 26, 1.2f, -1).Decor("banner", 100, 26, 1.2f, -1).Decor("banner", 160, 26, 1.2f, -1)
             .Decor("stained_glass", 120, 16, 1.2f, -2).Decor("stained_glass", 60, 16, 1.2f, -2).Decor("shield_wall", 84, 14, 1f, -1).Decor("shield_wall", 150, 18, 1f, -1)
             .Decor("castle_window", 30, 24, 1f, -2).Decor("castle_window", 200, 30, 1f, -2).Decor("rope_coil", 172, 10).Decor("bones", 56, 8);
            m.Wildlife("crow", 100, 36, 3).Wildlife("chicken", 46, 8, 2);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.ArrowsAtMost, 6);
            return m.Build();
        }
    }
}
