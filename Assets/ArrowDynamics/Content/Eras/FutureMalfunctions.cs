using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Future missions 6–10: two mechanics at a time and the first moving parts.
    /// Mission 6 is the showcase for the newly unlocked shock arrows (and must not need them).
    /// </summary>
    public static class FutureMalfunctions
    {
        /// <summary>Mission 6 — five robots on one metal hatch. Lever, loose cargo pod, cells, or Livewire.</summary>
        public static MissionDef GroupDynamics()
        {
            var m = new MissionBuilder("Group Dynamics", MissionType.Assassination)
                .Summary("Five units hold a team huddle on a maintenance hatch, twenty metres up. They have been aligning since March.")
                .Size(170, 54).Archer(8, 6).Quiver(4).Time(TimeOfDay.Interior).Weather(Weather.Embers)
                .Brief("client", "Item six. The Alignment Team. Five units. They meet on Gantry Two to agree what the last meeting decided. Nothing has been repaired since March.")
                .Brief("hero", "Five of them and I've four arrows.")
                .Brief("client", "OBSERVATION. They are all standing on one conductive hatch. Your new arrows are conductive. I am not suggesting anything.")
                .Brief("hero", "And if I'd rather not?")
                .Brief("client", "The hatch has a release lever behind the laser. The cargo pod above them has a faulty clamp. I am still not suggesting anything.")
                .Outro("client", "MEETING ADJOURNED. Minutes: they fell. Actions arising: none. It was the most productive session on record.")
                .Outro("hero", "Never stand anywhere with a hinge. I learned that from a baron.")
                .Hint("Five targets, four arrows. Something here has to take several at once: the hatch lever, the loose pod, the cells at each end.");

            m.Ground(Mat.Metal, -10, 6, 180, 6);
            m.Ceiling(Mat.Metal, -10, 46, 180, 46);

            // Gantry Two: cantilevered from the service wall, with a two-leaf hatch over the drop.
            m.Block(Mat.Metal, 126, 6, 130, 46);
            m.Platform(Mat.Metal, 98, 126, 22);
            m.Block(Mat.Metal, 80, 6, 82, 22);
            m.Block(Mat.Metal, 89.4f, 6, 89.9f, 21.7f);
            var leafA = m.Trapdoor(82, 90, 22, Mat.Metal);
            var leafB = m.Trapdoor(90, 98, 22, Mat.Metal);

            m.Target("fut_worker", 83.4f, 22).Bark("LET US TAKE THAT OFFLINE.");
            m.Target("fut_bot", 88.8f, 22).Bark("PLEASE REMAIN CALM AND ALIGNED.");
            m.Target("fut_worker", 90.2f, 22).Busy();
            m.Target("fut_worker", 91.6f, 22).Bark("ERROR: NOT IN JOB DESCRIPTION.");
            m.Target("fut_bot", 96.8f, 22);
            m.Prop("power_cell", 81, 22);
            m.Prop("power_cell", 99, 22);
            m.Prop("container", 90.2f, 31).Precarious();

            // Hatch control: on the gantry, under the duct, behind a blinking laser.
            m.Block(Mat.Metal, 104, 27, 126, 28);
            m.LaserGate(104.5f, 22, 27, 1.3f, 1.5f);
            m.Lever(120, 22).Does(leafA, Verb.Release).Does(leafB, Verb.Release, 0.2f);

            m.Guard("fut_bot", 108, 6).Patrol(100, 122);
            m.Guard("fut_drone", 66, 31).Patrol(58, 76);
            m.Prop("coolant_tank", 112, 6);
            m.Prop("crate_large", 96, 6);
            m.Prop("crate", 94.4f, 6);
            m.Prop("barrel", 70, 6);

            m.Focus(44, 22).Focus(70, 27.5f).Focus(100, 25).Focus(112, 24.5f);
            m.Boost(60, 26);
            m.Coins(62, 27, 78, 26, 4);
            m.Coins(100, 25.5f, 116, 24.5f, 4);
            m.Relic(122, 31);

            m.Decor("pipe_cluster", 128, 46 - 2, 1f, -2).Decor("warning_holo", 81, 23.3f).Decor("light_strip", 112, 26.5f)
             .Decor("monitor_wall", 123, 23, 0.8f, -2).Decor("holo_sign", 90, 36, 1f, -2).Decor("cable_bundle", 86, 6)
             .Decor("recycler", 30, 6).Decor("pipe_cluster", 44, 6, 1.2f, -2).Decor("light_strip", 40, 45.4f).Decor("light_strip", 100, 45.4f)
             .Decor("vending_bot", 140, 6);
            m.Wildlife("cleaner_bot", 50, 6, 2).Wildlife("mini_drone", 40, 30, 3);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.EnvironmentKills, 4);
            return m.Build();
        }

        /// <summary>Mission 7 — auditors marching across a glass sky-bridge. The floor is negotiable.</summary>
        public static MissionDef TransparentMotives()
        {
            var m = new MissionBuilder("Transparent Motives", MissionType.Ambush)
                .Summary("Three auditors are walking the glass sky-bridge to OSWALD's tower. It is a long way down and they have the figures.")
                .Size(200, 62).Archer(8, 26).Quiver(4).Time(TimeOfDay.Dusk).Weather(Weather.Rain)
                .Brief("client", "Item seven. Auditors. Three. They are carrying this quarter's figures to OSWALD. If he reads them he will optimise the hospital.")
                .Brief("hero", "They're crossing on a glass bridge.")
                .Brief("client", "Management wanted TRANSPARENCY. It is forty metres of windowpane over a street. I advised against it. In writing.")
                .Brief("hero", "Once they're under that canopy on the far side I've nothing but a doorway to shoot through.")
                .Outro("client", "AUDIT INCOMPLETE. The figures are all over Brunel Street. A cleaner bot is eating them. I am so proud of it.")
                .Outro("hero", "A glass bridge. Even the Romans would have asked a question or two.")
                .Hint("Glass shatters under an arrow, a blast or a falling pod. They run once alarmed, so make the first shot the important one.");

            m.Ground(Mat.Metal, -10, 26, 28, 26, 28, 2, 58, 2, 58, 30, 88, 30, 88, 2, 128, 2, 128, 30, 210, 30);

            // Forty metres of glass in eight panes.
            for (int i = 0; i < 8; i++) m.Box(Mat.Glass, 90.5f + 5 * i, 29.6f, 4.96f, 0.4f).Static();
            // Charging points on brackets over the walkway: above head height, so the auditors pass under.
            foreach (float x in new[] { 98f, 118f })
            {
                m.Backdrop(Mat.Metal, x - 0.1f, 30, x + 0.1f, 30, x + 0.1f, 32.2f, x - 0.1f, 32.2f);
                m.Block(Mat.Metal, x - 0.7f, 32.2f, x + 0.7f, 32.7f);
                m.Prop("power_cell", x, 32.7f);
            }

            // Stairwell hut they start in: closed towards the archer, open towards the bridge.
            m.Block(Mat.Metal, 58, 30, 59, 35.5f);
            m.Block(Mat.Metal, 58, 34.5f, 78, 35.5f);
            m.Target("fut_bot", 68, 30).March(190, 3f).Bark("QUARTERLY FIGURES IN TRANSIT. STAND CLEAR.");
            m.Target("fut_worker", 65, 30).March(190, 3.8f);
            m.Target("fut_worker", 62, 30).March(190, 4.6f).Bark("ERROR: VERTIGO NOT IN JOB DESCRIPTION.");

            // Advertising blimp with a cargo pod slung under it, mid-span.
            m.Prop("hover_pad", 108, 44).Static();
            var pod = m.Prop("container", 108, 35);
            pod.rope = m.Rope(108, 44, pod);

            // Tower-side canopy: once they are under it, only the doorway is left.
            m.Block(Mat.Metal, 130, 34.5f, 182, 35.5f);
            m.Backdrop(Mat.Metal, 130, 30, 130, 34.5f, 182, 34.5f, 182, 30);
            var door = m.Laser(130.4f, 30, 130.8f, 34.5f).Off();
            m.Lever(138, 35.5f).Does(door, Verb.Enable);
            m.Block(Mat.Metal, 151.2f, 32.2f, 152.8f, 32.7f);   // a shelf under the canopy, over their heads
            m.Prop("plasma_barrel", 152, 32.7f);
            m.Guard("fut_drone", 108, 28).Patrol(90, 126);
            m.Guard("fut_bot", 170, 30).Sentry();

            // Sky-lane traffic over the lot.
            m.Prop("flying_car", 40, 48).Path(11f, LoopMode.PingPong, 176, 48.65f);
            m.Prop("flying_car", 170, 54).Path(8f, LoopMode.PingPong, 46, 54.65f);

            m.Focus(40, 36).Focus(82, 36).Focus(112, 33).Focus(122, 25);
            m.Boost(66, 38);
            m.Coins(70, 37, 90, 34, 4);
            m.Coins(96, 26, 120, 26, 5);
            m.Relic(120, 8);

            m.Decor("antenna", 20, 26, 1.2f, -2).Decor("holo_sign", 68, 35.5f, 1.2f, -2).Decor("holo_sign", 150, 35.5f, 1.3f, -1)
             .Decor("warning_holo", 88.6f, 30.1f).Decor("warning_holo", 127.4f, 30.1f).Decor("light_strip", 150, 34).Decor("light_strip", 166, 34)
             .Decor("bonsai_dome", 60, 30).Decor("vending_bot", 176, 30).Decor("antenna", 196, 30, 1.4f, -2).Decor("pipe_cluster", 44, 2, 1.2f, -2)
             .Decor("pipe_cluster", 100, 2, 1.2f, -2);
            m.Wildlife("robo_pigeon", 72, 35.6f, 3).Wildlife("robo_pigeon", 150, 35.6f, 3).Wildlife("cleaner_bot", 110, 2, 2).Wildlife("mini_drone", 34, 40, 2);

            m.Optional(OptKind.MultiKill, 2).Optional(OptKind.EnvironmentKills, 2);
            return m.Build();
        }

        /// <summary>Mission 8 — pods on trapdoors over a running belt that feeds the reclaimer. Order matters.</summary>
        public static MissionDef ShelfLife()
        {
            var m = new MissionBuilder("Shelf Life", MissionType.Rescue)
                .Summary("Three late payers are shelved in cryo pods above the reclamation belt. The DISPENSE lever is very easy to reach.")
                .Size(165, 52).Archer(8, 6).Quiver(5).Time(TimeOfDay.Interior).Weather(Weather.Fog)
                .Brief("client", "Item eight. Cold Storage. Three citizens. Late library returns. Management has classed them as STOCK.")
                .Brief("hero", "Three glass coffins on a shelf, a lever marked DISPENSE, and a belt underneath running into something red.")
                .Brief("client", "The red thing is RECLAMATION. Please stop the belt before you dispense. The stop button is at the far end. Beside the red thing.")
                .Brief("hero", "Or I open them one at a time where they stand.")
                .Brief("client", "Each pod has its own release. Nobody uses them. The DISPENSE lever is so much bigger.")
                .Outro("client", "STOCK DISCREPANCY: three. I have written them off as breakages. They are borrowing a book on the way out. I have waived the fine.")
                .Outro("hero", "Largest lever in the room and it's the one you mustn't pull. That's a city in a sentence.")
                .Hint("DISPENSE drops every pod onto the belt. Stop the belt first, or open each pod with its own small lever. Arrows go through glass.");

            m.Ground(Mat.Metal, -10, 6, 175, 6);
            m.Ceiling(Mat.Metal, -10, 44, 175, 44);

            // Reclaimer housing on the right carries the shelf and the belt.
            m.Block(Mat.Metal, 134, 6, 175, 44);
            m.Block(Mat.Metal, 70, 21, 84, 22);
            m.Block(Mat.Metal, 87, 21, 100, 22);
            m.Block(Mat.Metal, 103, 21, 116, 22);
            m.Block(Mat.Metal, 119, 21, 134, 22);
            m.Block(Mat.Metal, 72, 15.5f, 134, 16.5f);
            var belt = m.Conveyor(72, 16.5f, 134, 17.2f, 2.5f);
            m.Laser(128, 16.5f, 134, 19.2f);
            m.Button(133.6f, 19.6f).Does(belt, Verb.Disable);

            float[] px = { 85.5f, 101.5f, 117.5f };
            string[] bark = { "It was one day overdue. One.", "I'd like it noted I was in the middle of chapter nine.", "Is it still Thursday?" };
            var dispense = m.Lever(72, 22);
            for (int i = 0; i < 3; i++)
            {
                var hatch = m.Trapdoor(px[i] - 1.5f, px[i] + 1.5f, 22, Mat.Metal);
                var pod = m.Prop("cryo_pod", px[i], 22);
                m.Captive("fut_clerk", pod).Bark(bark[i]);
                m.Lever(px[i] - 2.6f, 22).Does(pod, Verb.Release);
                dispense.Does(hatch, Verb.Release, i * 1.5f);
            }

            m.Guard("fut_bot", 109, 22).Patrol(104.5f, 113);
            m.Guard("fut_mech", 127, 22).Bark("STOCK MUST NOT LEAVE THE SHELF. STOCK MUST NOT HAVE OPINIONS.");
            m.Guard("fut_drone", 96, 30).Patrol(78, 124);
            m.Prop("coolant_tank", 76, 22);
            m.Prop("coolant_tank", 77.4f, 22);
            m.Prop("coolant_tank", 93, 6);
            m.Prop("coolant_tank", 94.4f, 6);
            m.Prop("crate", 110, 6);
            m.Prop("crate", 111.1f, 6);

            m.Focus(58, 19).Focus(92, 19).Focus(116, 19.6f).Focus(64, 27).Focus(98, 27);
            m.Boost(76, 19);
            m.Coins(78, 19.2f, 126, 20, 7);
            m.Coins(80, 27, 112, 26, 5);
            m.Relic(131, 8);

            m.Decor("warning_holo", 72, 23.4f).Decor("warning_holo", 130, 20).Decor("light_strip", 92, 20.7f).Decor("light_strip", 110, 20.7f)
             .Decor("pipe_cluster", 66, 6, 1f, -2).Decor("monitor_wall", 124, 24, 0.8f, -2).Decor("holo_sign", 100, 36, 1.2f, -2)
             .Decor("cable_bundle", 60, 6).Decor("recycler", 122, 6).Decor("pipe_cluster", 34, 6, 1.2f, -2).Decor("vending_bot", 22, 6);
            m.Wildlife("cleaner_bot", 46, 6, 2).Wildlife("mini_drone", 50, 30, 2);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 9 — two server halls: one behind a laser corridor, one sealed (portal, barrier or skylight).</summary>
        public static MissionDef ServerNotFound()
        {
            var m = new MissionBuilder("Server Not Found", MissionType.Sabotage)
                .Summary("OSWALD keeps every citizen's efficiency score in two server halls. Six racks. One hall has no way in. Officially.")
                .Size(200, 54).Archer(8, 6).Quiver(4).Time(TimeOfDay.Interior)
                .Brief("client", "Item nine. The Efficiency Ledger. Every citizen has a score. Mine is four. I maintain the ENTIRE CITY. Four.")
                .Brief("hero", "Two vaults. The near one has three red curtains in the passage. The far one has a blue door.")
                .Brief("client", "The blue door is a barrier. Its switch is inside the first hall. The far hall also has a service portal. And a skylight. Security was the lowest bidder.")
                .Brief("hero", "And the boxes of lightning between the racks?")
                .Brief("client", "Backup power. Unshielded. I DID FILE A REPORT.")
                .Outro("client", "LEDGER NOT FOUND. Everyone's score is now 'undefined'. Mine too. Undefined is higher than four. I checked.")
                .Outro("hero", "They wrote everyone down and then lost the book. Some things don't change.")
                .Hint("A power cell between racks takes the row with it. The lasers ripple in sequence: follow the gap through.");

            m.Ground(Mat.Metal, -10, 6, 210, 6);
            m.Ceiling(Mat.Metal, -10, 46, 210, 46);

            // Hall A: laser corridor in, skylight above, the barrier switch on the back wall.
            m.Block(Mat.Metal, 62, 11, 78, 21);
            m.Block(Mat.Metal, 78, 20, 96, 21);
            m.Block(Mat.Metal, 99, 20, 104, 21);
            m.Block(Mat.Metal, 102.5f, 6, 104, 21);
            m.Backdrop(Mat.Metal, 78, 6, 78, 20, 102.5f, 20, 102.5f, 6);
            m.Box(Mat.Glass, 97.5f, 20.2f, 3, 0.6f).Static();
            m.LaserGate(66, 6, 11, 1.2f, 1.6f, 0f);
            m.LaserGate(70, 6, 11, 1.2f, 1.6f, 0.4f);
            m.LaserGate(74, 6, 11, 1.2f, 1.6f, 0.8f);
            m.Prop("server_rack", 86, 6).Hp(14);
            m.Prop("power_cell", 87.5f, 6);
            m.Prop("server_rack", 89, 6).Hp(14);
            m.Prop("power_cell", 90.5f, 6);
            m.Prop("server_rack", 92, 6).Hp(14);
            m.Guard("fut_bot", 98, 6).Patrol(95, 101);

            // Hall B: barrier door, service portal, skylight.
            m.Block(Mat.Metal, 134, 11, 135.5f, 21);
            m.Block(Mat.Metal, 134, 20, 156, 21);
            m.Block(Mat.Metal, 160, 20, 166, 21);
            m.Block(Mat.Metal, 164.5f, 6, 166, 21);
            m.Backdrop(Mat.Metal, 135.5f, 6, 135.5f, 20, 164.5f, 20, 164.5f, 6);
            m.Box(Mat.Glass, 158, 20.2f, 4, 0.6f).Static();
            var door = m.Barrier(134.2f, 6, 135.3f, 11);
            m.Button(102.1f, 12).Does(door, Verb.Disable);
            m.Portal(40, 20, 138.5f, 15);
            m.Prop("server_rack", 146, 6).Hp(14);
            m.Prop("power_cell", 147.5f, 6);
            m.Prop("server_rack", 149, 6).Hp(14);
            m.Prop("power_cell", 150.5f, 6);
            m.Prop("server_rack", 152, 6).Hp(14);
            m.Guard("fut_bot", 158, 6).Patrol(155, 162);

            // The plaza between.
            m.Guard("fut_drone", 118, 15).Patrol(108, 130);
            m.Guard("fut_bot", 120, 6).Patrol(110, 128);
            m.Prop("coolant_tank", 114, 6);
            m.Prop("coolant_tank", 115.4f, 6);
            m.Prop("coolant_tank", 124, 6);

            m.Focus(30, 17).Focus(56, 9).Focus(82, 12).Focus(84, 27).Focus(124, 26).Focus(142, 13).Focus(160, 27);
            m.Boost(64, 29).Boost(108, 27).Boost(140, 27);
            m.Coins(58, 8.5f, 76, 8.5f, 5);
            m.Coins(70, 27, 96, 25, 5);
            m.Coins(112, 26, 152, 25, 6);
            m.Relic(174, 9);

            m.Decor("monitor_wall", 82, 13, 1f, -2).Decor("monitor_wall", 142, 13, 1f, -2).Decor("light_strip", 90, 19.4f).Decor("light_strip", 150, 19.4f)
             .Decor("warning_holo", 60.6f, 7).Decor("warning_holo", 132.6f, 7).Decor("cable_bundle", 94, 6).Decor("cable_bundle", 154, 6)
             .Decor("holo_sign", 70, 21, 1.2f, -1).Decor("holo_sign", 145, 21, 1.2f, -1).Decor("pipe_cluster", 186, 6, 1.3f, -2)
             .Decor("vending_bot", 28, 6).Decor("recycler", 180, 6);
            m.Wildlife("cleaner_bot", 44, 6, 2).Wildlife("mini_drone", 116, 30, 3);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.FindRelic);
            return m.Build();
        }

        /// <summary>Mission 10 — a vertical farm. The vent shaft is the lift; each deck has a tank at the far end.</summary>
        public static MissionDef GrowthTargets()
        {
            var m = new MissionBuilder("Growth Targets", MissionType.Siege)
                .Summary("The vertical farm feeds the district on one grey paste. Four nutrient tanks, four decks, one draughty vent shaft.")
                .Size(160, 104).Archer(8, 6).Quiver(5).Time(TimeOfDay.Dusk)
                .Brief("client", "Item ten. Agri-Tower Six. It grows one crop. NUTRIENT PASTE, GREY. There was a second flavour. It was optimised.")
                .Brief("hero", "Four floors of it. I can't shoot upstairs.")
                .Brief("client", "The central vent blows upward at gale force. There is a deflector panel at the bottom. Arrows that hit it go UP. I have watched the pigeons.")
                .Brief("hero", "And from the top?")
                .Brief("client", "The service portal by the entrance comes out above the roof. Then you would be going DOWN. Into the wind. I am only a maintenance system.")
                .Outro("client", "PASTE PRODUCTION HALTED. The gardeners have planted a tomato. Nobody has authorised it. Nobody is going to.")
                .Outro("hero", "I've eaten siege rations that tried harder.")
                .Hint("Bounce off the panel and ride the vent up, then turn out onto a deck. The top tank stands on glass, directly over the one below.");

            m.Ground(Mat.Metal, -10, 6, 170, 6);

            // Tower shell: open ground floor on the west, four decks, central vent 85..95.
            m.Block(Mat.Metal, 134.5f, 6, 136, 95);
            m.Block(Mat.Metal, 44, 23, 45.5f, 95);
            float[] deck = { 24, 42, 60, 78 };
            for (int i = 0; i < 4; i++)
            {
                m.Block(Mat.Metal, 44, deck[i] - 1, 85, deck[i]);
                if (i < 3) m.Block(Mat.Metal, 95, deck[i] - 1, 134.5f, deck[i]);
            }
            m.Block(Mat.Metal, 95, 77, 126, 78);
            m.Block(Mat.Metal, 130, 77, 134.5f, 78);
            m.Box(Mat.Glass, 128, 77, 4, 1).Static();
            m.Block(Mat.Metal, 44, 94, 85, 95);
            m.Block(Mat.Metal, 95, 94, 136, 95);
            m.Backdrop(Mat.Metal, 45.5f, 6, 45.5f, 94, 134.5f, 94, 134.5f, 6);
            m.Wind(85, 6, 95, 97, 0, 24);
            m.Block(Mat.Metal, 89, 6, 91, 7.6f);
            m.Prop("mirror_panel", 90, 7.6f).Rot(-45);
            m.Portal(32, 17, 70, 99.5f);

            m.Prop("coolant_tank", 128, 24).Objective();
            m.Prop("coolant_tank", 52, 42).Objective();
            m.Prop("coolant_tank", 128, 60).Objective();
            m.Prop("coolant_tank", 128, 78).Objective();

            m.Guard("fut_worker", 112, 24).Busy().Bark("THIS UNIT IS ON ITS BREAK.");
            m.Guard("fut_worker", 66, 42).Busy();
            m.Guard("fut_worker", 62, 60).Busy();
            m.Guard("fut_drone", 90, 51).Patrol(86.5f, 93.5f);
            m.Guard("fut_drone", 110, 86).Patrol(100, 124);
            m.Civilian("fut_clerk", 108, 60).Sit().Bark("It's paste again. It's always paste.");
            m.Civilian("fut_clerk", 111, 60).Sit();
            m.Prop("crate", 60, 6);
            m.Prop("crate", 61.1f, 6);
            m.Prop("crate", 60.5f, 7);
            m.Prop("barrel", 112, 6);
            m.Prop("plasma_barrel", 104, 78);

            m.Focus(60, 13).Focus(90, 17).Focus(90, 34).Focus(90, 52).Focus(90, 70).Focus(90, 88);
            m.Focus(110, 28).Focus(72, 46).Focus(110, 64).Focus(110, 82).Focus(52, 99);
            m.Boost(72, 9).Boost(100, 27).Boost(80, 45).Boost(100, 63).Boost(100, 81);
            m.Coins(98, 27, 122, 26, 5);
            m.Coins(82, 45, 58, 44, 5);
            m.Coins(98, 63, 122, 62, 5);
            m.Relic(120, 98.5f);

            m.Decor("bonsai_dome", 70, 24).Decor("bonsai_dome", 76, 24).Decor("bonsai_dome", 102, 42).Decor("bonsai_dome", 118, 42).Decor("bonsai_dome", 124, 42)
             .Decor("bonsai_dome", 74, 60).Decor("bonsai_dome", 56, 78).Decor("bonsai_dome", 70, 78).Decor("light_strip", 64, 40.6f).Decor("light_strip", 114, 58.6f)
             .Decor("light_strip", 64, 76.6f).Decor("pipe_cluster", 132, 6, 1f, -2).Decor("pipe_cluster", 48, 60, 1f, -2).Decor("holo_sign", 40, 26, 1.3f, -2)
             .Decor("antenna", 60, 95, 1.2f, -2).Decor("antenna", 130, 95, 1.2f, -2).Decor("vending_bot", 100, 6).Decor("recycler", 24, 6);
            m.Wildlife("robo_pigeon", 88, 10, 3).Wildlife("robo_pigeon", 76, 95, 3).Wildlife("cleaner_bot", 104, 24, 1).Wildlife("mini_drone", 24, 30, 2);

            m.Optional(OptKind.ArrowsAtMost, 3).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }
    }
}
