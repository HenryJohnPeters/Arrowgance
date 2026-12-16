using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Future missions 11–15: the city's infrastructure. Bigger spaces, longer flights, timing,
    /// and gravity that has stopped taking instructions.
    /// </summary>
    public static class FutureNetwork
    {
        /// <summary>Mission 11 — three kennel tiers, three hounds, three different accidents.</summary>
        public static MissionDef Fetch()
        {
            var m = new MissionBuilder("Fetch", MissionType.Hunt)
                .Summary("The K-9000 kennel block: three tiers, three hounds, and a building that was wired by the lowest bidder.")
                .Size(210, 56).Archer(8, 20).Quiver(5).Time(TimeOfDay.Night).Weather(Weather.Rain)
                .Brief("client", "Item eleven. The kennels. Three K-9000 units remain. Management has set them to RETRIEVE ALL. They do not know what 'all' excludes.")
                .Brief("hero", "One to a floor. I can see the top one from here. The others are a long way back.")
                .Brief("client", "Ground tier: charging floor, switch on the back wall. Middle tier: wash-cycle laser, lever at the back, service portal out front.")
                .Brief("hero", "And the top?")
                .Brief("client", "The top tier has a gravity plate. It was fitted UPSIDE DOWN. There is a lever. I would stand well back.")
                .Outro("client", "RETRIEVAL CANCELLED. The postman has asked me to pass on his thanks. He typed it. With the hand they brought back.")
                .Outro("hero", "Watched a dog fall upwards today. I'll be honest, it's gone to the top of the list.")
                .Hint("Each tier has a way to do the whole floor at once. Boosts carry an arrow the length of the ground tier; the portal skips the middle one.");

            m.Ground(Mat.Metal, -10, 20, 20, 20, 20, 6, 220, 6);

            // Kennel block: three open-fronted tiers against a back wall.
            m.Block(Mat.Metal, 80, 17, 170, 18);
            m.Block(Mat.Metal, 80, 29, 170, 30);
            m.Block(Mat.Metal, 80, 41.5f, 170, 42.5f);
            m.Block(Mat.Metal, 169, 6, 170.5f, 42.5f);
            m.Backdrop(Mat.Metal, 80, 6, 80, 41.5f, 169, 41.5f, 169, 6);

            // Ground tier: electrified charging floor.
            m.Target("fut_hound", 120, 6).Patrol(86, 164);
            var strip = m.Electric(108, 6, 150, 6.9f).Off();
            m.Button(168.6f, 9).Does(strip, Verb.Enable);
            m.Guard("fut_worker", 96, 6).Busy().Bark("THIS UNIT DOES NOT DO WALKS.");

            // Middle tier: the wash cycle.
            m.Target("fut_hound", 130, 18).Patrol(86, 160);
            var wash = m.Laser(84, 18.2f, 162, 19.3f).Off();
            m.Lever(166, 18).Does(wash, Verb.Enable);
            m.Portal(44, 29, 150, 25);

            // Top tier: live lighting grid on the ceiling, gravity plate fitted the wrong way up.
            m.Target("fut_hound", 130, 30).Patrol(100, 160);
            m.Electric(84, 39.6f, 168, 41.5f);
            var plate = m.Gravity(84, 30, 168, 39.6f, -1f).Off();
            m.Lever(86, 30).Does(plate, Verb.Enable);
            m.Prop("power_cell", 98.4f, 30);
            m.Prop("power_cell", 161.6f, 30);
            m.Prop("container", 130, 37.6f).Precarious();

            m.Guard("fut_drone", 68, 25).Patrol(58, 78);
            m.Civilian("fut_clerk", 42, 6).Bark("I only came to ask about my parcel.");
            m.Prop("crate_large", 50, 6);
            m.Prop("crate", 51.6f, 6);
            m.Prop("coolant_tank", 176, 6);

            m.Focus(36, 26).Focus(84, 12).Focus(140, 10.5f).Focus(112, 24).Focus(150, 35).Focus(90, 47);
            m.Boost(58, 13).Boost(108, 11.5f).Boost(74, 36).Boost(120, 46);
            m.Coins(62, 13, 104, 11.5f, 6);
            m.Coins(112, 11, 160, 10, 6);
            m.Coins(152, 24.5f, 164, 20.5f, 4);
            m.Relic(160, 45.5f);

            m.Decor("warning_holo", 81, 30.2f).Decor("warning_holo", 81, 18.2f).Decor("light_strip", 110, 41).Decor("light_strip", 140, 41)
             .Decor("holo_sign", 125, 42.5f, 1.4f, -1).Decor("pipe_cluster", 185, 6, 1.3f, -2).Decor("antenna", 168, 42.5f, 1.2f, -2)
             .Decor("monitor_wall", 166, 21, 0.8f, -2).Decor("cable_bundle", 130, 6).Decor("recycler", 30, 6).Decor("vending_bot", 12, 20, 1f, -2)
             .Decor("light_strip", 124, 16.6f);
            m.Wildlife("robo_pigeon", 120, 42.6f, 4).Wildlife("cleaner_bot", 60, 6, 2).Wildlife("mini_drone", 30, 34, 2);

            m.Optional(OptKind.EnvironmentKills, 3).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 12 — the target rides the orbital-lift car up and down past everything that can kill him.</summary>
        public static MissionDef GoingUp()
        {
            var m = new MissionBuilder("Going Up", MissionType.Assassination)
                .Summary("A Compliance Mech and two aides ride the orbital-lift car all night, so nobody else can leave the planet.")
                .Size(170, 84).Archer(10, 30).Quiver(4).Time(TimeOfDay.Night)
                .Brief("client", "Item twelve. The orbital lift. A Compliance Mech has been riding it since Monday. Up. Down. Up. While it is occupied, nobody leaves.")
                .Brief("hero", "Plate head to foot. I'll not get an arrow into that.")
                .Brief("client", "CORRECT. However. There is a maintenance laser across the shaft. It is off. The button is on the rail, halfway up.")
                .Brief("client", "There is also a counterweight pod at the top with a failing clamp. And he has brought his own power cell. I do not know why. Nobody does.")
                .Brief("hero", "He stops at the top for a count of three. That'll do.")
                .Outro("client", "LIFT AVAILABLE. Nine hundred citizens have booked a holiday. They have never had one. They keep asking me what you DO on it.")
                .Outro("hero", "Up and down all day, getting nowhere. I've served under men like that.")
                .Hint("The updraft beside the shaft will carry an arrow to the top. The car waits three seconds at each end.");

            m.Ground(Mat.Metal, -10, 30, 60, 30, 60, 6, 180, 6);

            // Guide rail and head-beam; the car runs up the open side.
            m.Block(Mat.Metal, 113.5f, 6, 115.5f, 72);
            m.Block(Mat.Metal, 100, 70, 115.5f, 72);
            m.Block(Mat.Metal, 101, 6, 111, 9.7f);
            var car = m.Box(Mat.Metal, 106, 9.75f, 5, 0.5f).Unbreakable().Path(5f, LoopMode.PingPong, 106, 56).Dwell(3f);
            m.Target("fut_mech", 106.8f, 10.25f).On(car).Bark("THIS LIFT IS RESERVED. THIS LIFT WILL ALWAYS BE RESERVED.");
            m.Target("fut_worker", 105.3f, 10.25f).On(car);
            m.Target("fut_worker", 108.2f, 10.25f).On(car).Bark("GOING UP. GOING DOWN. GOING UP.");
            m.Prop("power_cell", 104.1f, 10.25f).On(car);

            m.Prop("container", 106, 67.9f).Precarious();
            var ring = m.Laser(100, 33, 113.5f, 33.6f).Off();
            m.Button(113.1f, 40).Does(ring, Verb.Enable);
            m.Wind(78, 30, 90, 74, 0, 20);

            m.Guard("fut_drone", 90, 26).Patrol(78, 98);
            m.Guard("fut_drone", 92, 63).Patrol(84, 98);
            m.Guard("fut_bot", 130, 6).Patrol(120, 142);
            m.Civilian("fut_clerk", 72, 6).Bark("I've had my bags packed since Monday.");
            m.Civilian("fut_clerk", 75, 6);
            m.Civilian("fut_clerk", 78, 6).Sit();
            m.Prop("crate", 84, 6);
            m.Prop("crate", 85.1f, 6);
            m.Prop("coolant_tank", 136, 6);

            m.Focus(40, 44).Focus(70, 46).Focus(84, 40).Focus(84, 58).Focus(96, 68).Focus(96, 42);
            m.Boost(56, 46).Boost(84, 50);
            m.Coins(60, 46, 80, 44, 4);
            m.Coins(84, 44, 84, 64, 5);
            m.Coins(92, 41, 110, 40.5f, 4);
            m.Relic(108, 75);

            m.Decor("antenna", 114.5f, 72, 1.5f, -2).Decor("holo_sign", 106, 72, 1.3f, -1).Decor("warning_holo", 100, 9.8f).Decor("light_strip", 106, 69.5f)
             .Decor("monitor_wall", 66, 6, 1f, -2).Decor("vending_bot", 90, 6).Decor("bonsai_dome", 30, 30).Decor("antenna", 44, 30, 1.2f, -2)
             .Decor("pipe_cluster", 150, 6, 1.3f, -2).Decor("recycler", 124, 6).Decor("light_strip", 50, 30.1f);
            m.Wildlife("robo_pigeon", 108, 72, 3).Wildlife("robo_pigeon", 24, 30, 2).Wildlife("cleaner_bot", 96, 6, 1).Wildlife("mini_drone", 140, 30, 3);

            m.Optional(OptKind.MultiKill, 3).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 13 — the zero-gravity atrium. Arrows fly dead straight, then fall upwards.</summary>
        public static MissionDef WeightlessExpectations()
        {
            var m = new MissionBuilder("Weightless Expectations", MissionType.Sabotage)
                .Summary("The Wellness Atrium has no gravity in the middle and the wrong gravity at the top. Three regulators keep it that way.")
                .Size(240, 82).Archer(10, 6).Quiver(5).Time(TimeOfDay.Interior)
                .Brief("client", "Item thirteen. The Wellness Atrium. Management switched off the gravity to reduce FALLS. Falls are down. Drifting-away is up nine thousand percent.")
                .Brief("hero", "So an arrow in there just... goes. Straight.")
                .Brief("client", "In the lower half. In the upper half gravity is ON, pointing at the ceiling. An installer was in a hurry. He is still up there.")
                .Brief("hero", "Three regulators. One behind that floating garden, one in a hole in the roof, one behind a blue door at the far end.")
                .Brief("client", "The door's switch is under the second garden. There is also a service portal up by the roof. I cannot stress enough how little of this was planned.")
                .Outro("client", "GRAVITY RESTORED. Forty citizens have landed. Thirty-nine are fine. One is the installer. He has a great deal to say.")
                .Outro("hero", "Shot straight for the first time in my life and I didn't care for it.")
                .Hint("No gravity below, upside-down gravity above. Use the panels: in a room where arrows fly straight, a bank shot is just geometry.");

            m.Ground(Mat.Metal, -10, 6, 250, 6);
            m.Ceiling(Mat.Metal, -10, 40, 30, 40, 50, 62, 90, 72, 98, 72, 98, 77, 106, 77, 106, 72, 160, 72, 200, 62, 216, 40, 250, 40);
            m.Gravity(46, 6, 204, 46, 0f);
            m.Gravity(46, 46, 204, 78, -0.8f);

            // Regulator one: on the first floating garden, behind its parapet. A panel hangs beyond it.
            m.Block(Mat.Metal, 84, 22, 96, 26);
            m.Block(Mat.Metal, 84, 26, 85, 30);
            m.Prop("server_rack", 93, 26).Hp(12).Static().Fragile();
            m.Block(Mat.Metal, 103.5f, 26.9f, 104.5f, 28.4f);
            m.Prop("mirror_panel", 104, 28.4f).Rot(8);

            // Regulator two: bolted to the ceiling in an alcove, with a blinking beam across the mouth.
            m.Block(Mat.Metal, 124, 60, 125, 72);
            m.Block(Mat.Metal, 135, 60, 136, 72);
            m.Prop("server_rack", 130, 69.8f).Hp(12).Static().Fragile().Rot(180);
            m.Laser(125, 59, 135, 59.5f).Blink(1.5f, 2.5f, 0.6f);

            // Regulator three: end chamber behind a barrier. Switch under the second garden; portal by the roof.
            m.Block(Mat.Metal, 150, 30, 166, 33);
            m.Block(Mat.Metal, 199, 30, 202, 66);
            var door = m.Barrier(199.5f, 6, 201.5f, 30);
            m.Button(158, 28.9f).Does(door, Verb.Disable);
            m.Portal(182, 58, 208, 28);
            m.Prop("server_rack", 212, 6).Hp(12);
            m.Prop("power_cell", 213.6f, 6);
            m.Guard("fut_bot", 224, 6).Patrol(218, 232);

            // Things in the way.
            m.Block(Mat.Metal, 60, 34, 70, 37);
            m.Block(Mat.Metal, 110, 12, 122, 15);
            m.Block(Mat.Metal, 172, 40, 184, 43);
            m.LaserGate(138, 6, 30, 1.4f, 1.4f);
            m.Guard("fut_drone", 78, 18).Patrol(58, 108);
            m.Guard("fut_drone", 142, 41).Patrol(116, 156);
            m.Guard("fut_drone", 176, 16).Patrol(146, 194);
            m.Civilian("fut_clerk", 64, 37).Sit().Bark("Don't mind me. I've been up here since the upgrade.");
            m.Civilian("fut_clerk", 116, 15).Sit();
            m.Prop("mirror_panel", 190, 20).Static().Rot(-30);
            m.Prop("mirror_panel", 146, 52).Static().Rot(60);

            m.Focus(40, 16).Focus(74, 28).Focus(110, 32).Focus(124, 49.5f).Focus(150, 24).Focus(173, 49.5f).Focus(190, 12).Focus(206, 20).Focus(210, 29);
            m.Boost(60, 24).Boost(128, 40).Boost(170, 28);
            m.Coins(50, 16, 80, 31, 5);
            m.Coins(100, 34, 126, 52, 5);
            m.Coins(160, 26, 196, 14, 5);
            m.Relic(102, 75);

            m.Decor("bonsai_dome", 88, 26).Decor("bonsai_dome", 62, 37).Decor("bonsai_dome", 68, 37).Decor("bonsai_dome", 113, 15).Decor("bonsai_dome", 120, 15)
             .Decor("bonsai_dome", 154, 33).Decor("bonsai_dome", 162, 33).Decor("bonsai_dome", 178, 43).Decor("holo_sign", 30, 30, 1.4f, -2)
             .Decor("light_strip", 130, 60.5f).Decor("warning_holo", 198, 8).Decor("monitor_wall", 226, 12, 1f, -2).Decor("vending_bot", 28, 6)
             .Decor("pipe_cluster", 236, 6, 1.2f, -2).Decor("recycler", 20, 6);
            m.Wildlife("mini_drone", 100, 44, 4).Wildlife("robo_pigeon", 140, 70, 3).Wildlife("cleaner_bot", 36, 6, 1).Wildlife("mini_drone", 180, 30, 2);

            m.Optional(OptKind.Distance, 240).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 14 — the targets have a 140 m head start. The express tube is faster than they are.</summary>
        public static MissionDef RailReplacementService()
        {
            var m = new MissionBuilder("Rail Replacement Service", MissionType.Ambush)
                .Summary("Three executive units are walking to the last pod out, with a long head start. The express tube overhead is quicker.")
                .Size(300, 56).Archer(8, 6).Quiver(5).Time(TimeOfDay.Interior)
                .Brief("client", "Item fourteen. Three executive units are leaving with the pension fund. The last pod departs from Gate Nine. They are WALKING. They cancelled the trains.")
                .Brief("hero", "They're a furlong off already. I can't shoot that far.")
                .Brief("client", "The pneumatic express tube runs the whole concourse. Tailwind: considerable. Gravity inside: negligible. It was built for parcels.")
                .Brief("hero", "So I post it.")
                .Brief("client", "There is a glass inspection hatch halfway, above where they start. At the far end: a pod on a chain, a ticket laser, and a plasma canister somebody hung up as a COUNTERWEIGHT.")
                .Outro("client", "DEPARTURE CANCELLED. The pension fund has been returned. It was eleven credits. Management had optimised it.")
                .Outro("hero", "Fastest arrow I ever loosed, and I spent most of it indoors.")
                .Hint("The tube makes an arrow very fast, and a very fast arrow goes through plate. Time the lasers, or drop out early through the glass.");

            m.Ground(Mat.Metal, -10, 6, 310, 6);
            m.Ceiling(Mat.Metal, -10, 46, 310, 46);

            // Express tube: flared mouth, glass hatch at 146..154, open end over the gate.
            m.Block(Mat.Metal, 44, 25, 146, 26);
            m.Box(Mat.Glass, 150, 25, 8, 1).Static();
            m.Block(Mat.Metal, 154, 25, 236, 26);
            m.Block(Mat.Metal, 54, 31, 236, 32);
            m.Block(Mat.Metal, 100, 32, 101, 46);
            m.Block(Mat.Metal, 180, 32, 181, 46);
            m.Wind(46, 26, 236, 31, 16, 0);
            m.Gravity(46, 26, 236, 31, 0.1f);
            m.LaserGate(112, 26, 31, 1.2f, 1.6f);
            m.LaserGate(198, 26, 31, 1.2f, 1.6f, 0.7f);
            m.Guard("fut_drone", 176, 18).Patrol(160, 196);

            m.Target("fut_bot", 162, 6).March(292, 3f).Bark("THE FUND IS SAFE. THE FUND IS LEAVING.");
            m.Target("fut_worker", 156, 6).March(292, 3.6f);
            m.Target("fut_bot", 150, 6).March(292, 4.2f).Bark("PLEASE DO NOT RUN ON THE CONCOURSE. EXCEPT US.");

            // Gate Nine: departure board with the chain release, pod on the chain, ticket laser, hanging canister.
            m.Block(Mat.Metal, 246, 30, 260, 32);
            m.Block(Mat.Metal, 252.5f, 32, 253.5f, 46);
            var pod = m.Hang("container", 268, 46, 26);
            pod.rope.Chain();
            m.Lever(250, 32).Does(pod.rope, Verb.Break);
            m.Block(Mat.Metal, 274, 12, 286, 13.5f);
            m.Block(Mat.Metal, 279.5f, 13.5f, 280.5f, 46);
            var gate = m.Laser(279.8f, 6, 280.2f, 12).Off();
            m.Button(273.6f, 12.2f).Does(gate, Verb.Enable);
            m.Hang("plasma_barrel", 224, 25, 14.8f);

            // Mezzanine café for people whose trains were cancelled.
            m.Block(Mat.Metal, 200, 14, 216, 15);
            m.Block(Mat.Metal, 207.5f, 15, 208.5f, 25);
            m.Civilian("fut_clerk", 203, 15).Sit().Bark("Replacement service, they said. It's a walk. The replacement is a walk.");
            m.Civilian("fut_clerk", 212, 15).Sit();
            m.Civilian("fut_clerk", 120, 6);
            m.Guard("fut_drone", 250, 20).Patrol(238, 264);

            m.Focus(30, 18).Focus(62, 28.5f).Focus(104, 28.5f).Focus(140, 28.5f).Focus(190, 28.5f).Focus(232, 28.5f).Focus(250, 22).Focus(176, 16);
            m.Boost(48, 27).Boost(244, 26).Boost(212, 38);
            m.Coins(66, 28.5f, 98, 28.5f, 5);
            m.Coins(118, 28.5f, 142, 28.5f, 4);
            m.Coins(156, 22, 172, 12, 4);
            m.Coins(238, 27, 266, 14, 5);
            m.Relic(226, 37);

            m.Decor("holo_sign", 256, 32, 1.4f, -1).Decor("holo_sign", 283, 13.5f, 1.2f, -1).Decor("warning_holo", 150, 26.2f).Decor("light_strip", 80, 24.6f)
             .Decor("light_strip", 120, 24.6f).Decor("light_strip", 190, 24.6f).Decor("vending_bot", 206, 15).Decor("bonsai_dome", 214, 15)
             .Decor("monitor_wall", 100, 8, 1.2f, -2).Decor("monitor_wall", 232, 8, 1.2f, -2).Decor("recycler", 60, 6).Decor("vending_bot", 24, 6)
             .Decor("pipe_cluster", 292, 6, 1.3f, -2).Decor("cable_bundle", 44.6f, 26);
            m.Wildlife("cleaner_bot", 90, 6, 2).Wildlife("cleaner_bot", 240, 6, 1).Wildlife("mini_drone", 70, 16, 3).Wildlife("robo_pigeon", 130, 32, 3);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.MultiKill, 2);
            return m.Build();
        }

        /// <summary>Mission 15 — a drone hive: three galleries, two shafts, four queen docks, drones that go bang.</summary>
        public static MissionDef HiveMentality()
        {
            var m = new MissionBuilder("Hive Mentality", MissionType.Siege)
                .Summary("Every patrol drone in the district is issued from four queen docks in one hive. Each dock has a spare power cell.")
                .Size(250, 72).Archer(8, 36).Quiver(6).Time(TimeOfDay.Night).Weather(Weather.Fog)
                .Brief("client", "Item fifteen. The Hive. Drones are issued from four queen docks. Management orders two hundred a day. The sky is FULL. Pigeons have filed a complaint.")
                .Brief("hero", "Three tunnels, one above the other. Lasers on two of the doors.")
                .Brief("client", "Lower and upper galleries open towards you. The middle one opens at the back. Two shafts join them. One comes out through the roof.")
                .Brief("hero", "And every one of those buzzing things bursts when it's hit.")
                .Brief("client", "Small blast. But each dock has a spare cell next to it. Small blasts are very PERSUASIVE to a spare cell.")
                .Outro("client", "HIVE OFFLINE. The sky is empty. A citizen has looked up, voluntarily, for the first time in his life. He said 'oh'.")
                .Outro("hero", "Smoked out a wasps' nest once for a prior. Same job. Better view.")
                .Hint("Keep the arrow level in the galleries: small corrections, often. A drone popped beside a power cell does the rest for you.");

            m.Ground(Mat.Metal, -10, 36, 22, 36, 22, 6, 260, 6);

            // The comb: galleries at 10..16, 24..30, 38..44; shaft one 118..124, shaft two 156..162.
            m.Block(Mat.Metal, 70, 6, 190, 10);
            m.Block(Mat.Metal, 184, 10, 190, 16);
            m.Block(Mat.Metal, 70, 16, 118, 24);
            m.Block(Mat.Metal, 124, 16, 190, 24);
            m.Block(Mat.Metal, 70, 24, 76, 30);
            m.Block(Mat.Metal, 70, 30, 118, 38);
            m.Block(Mat.Metal, 124, 30, 156, 38);
            m.Block(Mat.Metal, 162, 30, 190, 38);
            m.Block(Mat.Metal, 184, 38, 190, 44);
            m.Block(Mat.Metal, 70, 44, 156, 52);
            m.Block(Mat.Metal, 162, 44, 190, 52);
            m.LaserGate(72, 10, 16, 1.3f, 1.5f);
            m.LaserGate(72, 38, 44, 1.3f, 1.5f, 0.7f);
            m.Electric(118, 16, 124, 24);

            // Queen docks, each with its spare cell.
            m.Prop("drone_dock", 180, 10).Objective().Hp(10);
            m.Prop("power_cell", 178.2f, 10);
            m.Prop("drone_dock", 80, 24).Objective().Hp(10);
            m.Prop("power_cell", 81.8f, 24);
            m.Prop("drone_dock", 180, 38).Objective().Hp(10);
            m.Prop("power_cell", 178.2f, 38);
            m.Prop("drone_dock", 176, 24).Objective().Hp(10);
            m.Prop("power_cell", 174.2f, 24);
            m.Prop("plasma_barrel", 136, 24);

            m.Guard("fut_drone", 140, 13).Patrol(96, 176);
            m.Guard("fut_drone", 100, 27).Patrol(84, 116);
            m.Guard("fut_drone", 160, 27).Patrol(140, 172);
            m.Guard("fut_drone", 120, 41).Patrol(84, 176);
            m.Guard("fut_drone", 130, 58).Patrol(96, 180);
            m.Guard("fut_drone", 210, 27).Patrol(196, 232);

            m.Focus(44, 42).Focus(84, 13).Focus(121, 13).Focus(150, 13).Focus(84, 41).Focus(121, 41).Focus(150, 41);
            m.Focus(121, 27).Focus(96, 27).Focus(100, 57).Focus(159, 56).Focus(159, 34).Focus(204, 34);
            m.Boost(100, 13).Boost(160, 13).Boost(100, 41).Boost(140, 41).Boost(124, 57).Boost(148, 27);
            m.Coins(76, 13, 116, 13, 6);
            m.Coins(126, 13, 172, 13, 6);
            m.Coins(76, 41, 116, 41, 6);
            m.Coins(110, 57, 152, 56, 5);
            m.Relic(121, 20);

            m.Decor("antenna", 80, 52, 1.4f, -2).Decor("antenna", 176, 52, 1.2f, -2).Decor("holo_sign", 110, 52, 1.4f, -1).Decor("warning_holo", 68.6f, 10.2f)
             .Decor("warning_holo", 68.6f, 38.2f).Decor("light_strip", 100, 15.4f).Decor("light_strip", 150, 15.4f).Decor("light_strip", 100, 43.4f)
             .Decor("light_strip", 150, 29.4f).Decor("pipe_cluster", 210, 6, 1.4f, -2).Decor("cable_bundle", 196, 6).Decor("recycler", 40, 6)
             .Decor("pipe_cluster", 14, 36, 1f, -2);
            m.Wildlife("mini_drone", 60, 30, 5).Wildlife("mini_drone", 200, 48, 5).Wildlife("robo_pigeon", 16, 36, 2).Wildlife("cleaner_bot", 220, 6, 1);

            m.Optional(OptKind.EnvironmentKills, 3).Optional(OptKind.ArrowsAtMost, 4);
            return m.Build();
        }
    }
}
