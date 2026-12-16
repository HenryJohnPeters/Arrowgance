using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Future missions 16–20: MABEL stops pretending this is maintenance. The longest flights in
    /// the game, then OSWALD himself (mission 20, the campaign finale).
    /// </summary>
    public static class FutureManagement
    {
        /// <summary>Mission 16 — weather tower. Jet-stream bands alternate direction; ride one, dodge the other.</summary>
        public static MissionDef ScatteredShowers()
        {
            var m = new MissionBuilder("Scattered Showers", MissionType.Sabotage)
                .Summary("OSWALD schedules rain for every lunch hour, to shorten lunch. Three breakers on the weather tower say otherwise.")
                .Size(280, 96).Archer(8, 20).Quiver(5).Time(TimeOfDay.Dusk).Weather(Weather.Rain)
                .Brief("client", "Item sixteen. Weather Control. Management books RAIN for every lunch hour. Lunches are eleven percent shorter. Morale is a rounding error.")
                .Brief("hero", "Three balconies up the tower, a breaker over each, and a gale between here and there.")
                .Brief("client", "Three gales. The low band blows TOWARDS the tower. The middle band blows back at you. The top band blows towards it again. Lightning: occasional.")
                .Brief("hero", "And that shimmer in front of me is hot air going up.")
                .Brief("client", "Exhaust thermal. Also: I may have left a service portal open under the low band. It comes out high. I am becoming CARELESS. It is wonderful.")
                .Outro("client", "FORECAST AMENDED: whatever happens, happens. A citizen ate lunch outdoors. It took an hour. He has been promoted by nobody.")
                .Outro("hero", "Shot three arrows in a storm and the storm did most of it.")
                .Hint("Fast arrows turn wide. The low breaker switches off the headwind band. The service portal comes out in the top band.");

            m.Ground(Mat.Metal, -10, 20, 30, 20, 36, 6, 290, 6);

            // The tower and its three balconies.
            m.Block(Mat.Metal, 226, 6, 256, 84);
            float[] by = { 28, 52, 76 };
            var breakers = new SwitchRef[3];
            for (int i = 0; i < 3; i++)
            {
                m.Block(Mat.Metal, 219, by[i] - 1, 226, by[i]);
                breakers[i] = m.Button(225.6f, by[i] + 2.6f).Objective();
                m.Guard("fut_bot", 222, by[i]).Sentry().Shield();
            }

            // Jet-stream bands, thermals, lightning.
            m.Wind(60, 20, 219, 40, 16, 6);
            var headwind = m.Wind(60, 40, 219, 60, -16, 0);
            m.Wind(60, 60, 219, 82, 16, 6);
            m.Wind(40, 20, 54, 92, 0, 24);
            m.Wind(120, 6, 150, 20, 0, 20);
            var bolt1 = m.Laser(110, 60, 111, 82).Blink(0.6f, 2.2f);
            var bolt2 = m.Laser(170, 60, 171, 82).Blink(0.6f, 2.2f, 1.2f);
            breakers[0].Does(headwind, Verb.Disable);
            breakers[2].Does(bolt1, Verb.Disable).Does(bolt2, Verb.Disable);
            m.Portal(64, 11, 198, 70);

            m.Guard("fut_drone", 120, 31).Patrol(92, 150);
            m.Guard("fut_drone", 180, 70).Patrol(150, 210);
            m.Guard("fut_drone", 150, 50).Patrol(110, 190);
            m.Prop("drone_dock", 240, 84);
            m.Prop("power_cell", 244, 84);
            m.Prop("coolant_tank", 100, 6);
            m.Prop("coolant_tank", 101.4f, 6);
            m.Prop("crate", 76, 6);
            m.Prop("crate", 77.1f, 6);

            m.Focus(47, 34).Focus(47, 62).Focus(100, 32).Focus(160, 30).Focus(200, 30).Focus(90, 72).Focus(140, 72).Focus(200, 76).Focus(134, 14).Focus(208, 56);
            m.Boost(47, 48).Boost(72, 30).Boost(70, 72).Boost(56, 12);
            m.Coins(64, 29, 110, 32, 6);
            m.Coins(120, 32, 210, 30.5f, 8);
            m.Coins(64, 72, 104, 72, 5);
            m.Coins(116, 72, 210, 77, 8);
            m.Relic(250, 87);

            m.Decor("antenna", 232, 84, 1.6f, -2).Decor("antenna", 250, 84, 1.2f, -2).Decor("holo_sign", 241, 60, 1.6f, -1).Decor("light_strip", 222.5f, 26.4f)
             .Decor("light_strip", 222.5f, 50.4f).Decor("light_strip", 222.5f, 74.4f).Decor("pipe_cluster", 47, 20 - 14, 1.4f, -2).Decor("pipe_cluster", 135, 6, 1.6f, -2)
             .Decor("warning_holo", 64, 14).Decor("monitor_wall", 18, 20, 1f, -2).Decor("cable_bundle", 200, 6).Decor("recycler", 86, 6).Decor("vending_bot", 270, 6);
            m.Wildlife("robo_pigeon", 20, 20, 3).Wildlife("robo_pigeon", 238, 84, 4).Wildlife("mini_drone", 170, 44, 3).Wildlife("cleaner_bot", 180, 6, 2);

            m.Optional(OptKind.ArrowsAtMost, 3).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 17 — hostages in pods on the roofs of moving aircars; release buttons ride along.</summary>
        public static MissionDef ValetParking()
        {
            var m = new MissionBuilder("Valet Parking", MissionType.Rescue)
                .Summary("Three citizens who parked badly are being driven round the rooftop lanes in pods, indefinitely, as a deterrent.")
                .Size(300, 64).Archer(8, 30).Quiver(5).Time(TimeOfDay.Night)
                .Brief("client", "Item seventeen. Parking Enforcement. Three citizens parked four centimetres over a line. They have been IMPOUNDED. Personally. On the roofs of the valet cars.")
                .Brief("hero", "Glass coffins again, only now they're going round and round.")
                .Brief("client", "Each car has a release button on the roof, forward of the pod. It was meant for the valets. The valets cannot reach. Nobody measured.")
                .Brief("hero", "And if I can't hit a button on a moving carriage?")
                .Brief("client", "Traffic Control, far end, up the tower. One lever stops every car and opens every pod. The valet portal over the first roof goes straight in.")
                .Outro("client", "IMPOUND RELEASED. All three have re-parked. Perfectly. They measured. I have never been so moved by a rectangle.")
                .Outro("hero", "Shot the lock off a moving cart once. That was a horse and I was younger.")
                .Hint("Lead a moving button the way you would lead a running man. Do not shoot the cars: a wrecked aircar explodes, pod and all.");

            m.Ground(Mat.Metal, -10, 30, 26, 30, 26, 4, 50, 4, 50, 20, 150, 20, 150, 4, 168, 4, 168, 26, 310, 26);

            // Valet cars: one over the near roof, two over the far roof.
            float[] cx = { 60, 178, 290 };
            float[] cy = { 22.6f, 28.6f, 28.6f };     // clear of the heads of anyone on the roofs
            float[] ex = { 140, 236, 246 };
            float[] sp = { 8f, 10f, 12f };
            string[] bark = { "It was four centimetres. FOUR.", "I can see my flat from here. Every ninety seconds.", "Is this covered? This can't be covered." };
            var cars = new PieceRef[3];
            var pods = new PieceRef[3];
            for (int i = 0; i < 3; i++)
            {
                cars[i] = m.Prop("flying_car", cx[i], cy[i]).Path(sp[i], LoopMode.PingPong, ex[i], cy[i] + 0.65f);
                pods[i] = m.Prop("cryo_pod", cx[i] - 0.9f, cy[i] + 1.3f).On(cars[i]);
                m.Captive("fut_clerk", pods[i]).Bark(bark[i]);
                m.Button(cx[i] + 1.3f, cy[i] + 1.3f).On(cars[i]).Does(pods[i], Verb.Release);
            }

            // Traffic Control: a sealed booth on the end tower. Portal in, or the long way through its window.
            m.Block(Mat.Metal, 298, 26, 310, 60);
            m.Block(Mat.Metal, 272, 39, 298, 40);
            m.Block(Mat.Metal, 272, 49, 298, 50);
            m.Block(Mat.Metal, 272, 40, 273, 42.5f);
            m.Block(Mat.Metal, 272, 44.9f, 273, 49);
            m.Prop("glass_pane", 272.5f, 42.5f);
            m.Backdrop(Mat.Metal, 273, 40, 273, 49, 298, 49, 298, 40);
            var master = m.Lever(292, 40);
            for (int i = 0; i < 3; i++) master.Does(cars[i], Verb.Stop).Does(pods[i], Verb.Release, 0.6f);
            m.Portal(112, 41, 277, 45.5f);
            m.Guard("fut_bot", 283, 40).Bark("TRAFFIC IS FLOWING. TRAFFIC MUST ALWAYS BE FLOWING.");

            m.Guard("fut_bot", 100, 20).Patrol(72, 128);
            m.Guard("fut_worker", 200, 26).Patrol(184, 228).Bark("THIS UNIT CANNOT REACH THE BUTTON.");
            m.Guard("fut_worker", 262, 26).Patrol(250, 284);
            m.Guard("fut_drone", 156, 34).Patrol(144, 172);
            m.Guard("fut_drone", 240, 37).Patrol(224, 262);
            m.Prop("plasma_barrel", 146, 20);
            m.Prop("crate", 54, 20);
            m.Prop("crate", 172, 26);

            m.Focus(34, 38).Focus(76, 32).Focus(112, 34).Focus(150, 36).Focus(190, 36).Focus(226, 38).Focus(256, 42).Focus(159, 16);
            m.Boost(60, 36).Boost(136, 36).Boost(176, 38).Boost(214, 40).Boost(244, 42);
            m.Coins(64, 35, 106, 33, 6);
            m.Coins(120, 36, 170, 37, 6);
            m.Coins(196, 39, 262, 43, 8);
            m.Relic(159, 8);

            m.Decor("holo_sign", 100, 20, 1.6f, -2).Decor("holo_sign", 285, 50, 1.4f, -1).Decor("antenna", 304, 60, 1.4f, -2).Decor("antenna", 18, 30, 1.2f, -2)
             .Decor("light_strip", 70, 20.1f).Decor("light_strip", 130, 20.1f).Decor("light_strip", 200, 26.1f).Decor("light_strip", 240, 26.1f)
             .Decor("warning_holo", 51, 20.2f).Decor("warning_holo", 169, 26.2f).Decor("monitor_wall", 288, 43, 0.8f, -2).Decor("vending_bot", 176, 26)
             .Decor("bonsai_dome", 148.4f, 20).Decor("pipe_cluster", 38, 4, 1.2f, -2).Decor("pipe_cluster", 159, 4, 1f, -2);
            m.Wildlife("robo_pigeon", 92, 20, 3).Wildlife("robo_pigeon", 286, 50, 3).Wildlife("mini_drone", 40, 44, 3).Wildlife("cleaner_bot", 216, 26, 2);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 18 — three mechs, each standing exactly where the recycling plant will kill him.</summary>
        public static MissionDef CrushingIt()
        {
            var m = new MissionBuilder("Crushing It", MissionType.Assassination)
                .Summary("Three Compliance Mechs supervise the recycling plant: one under the crusher, one on the belt, one over the smelter.")
                .Size(320, 60).Archer(8, 26).Quiver(5).Time(TimeOfDay.Interior).Weather(Weather.Embers)
                .Brief("client", "Item eighteen. Reclamation Plant One. OSWALD has posted his three best Compliance Mechs here. He has started recycling CITIZENS WITH LOW SCORES. My score was four.")
                .Brief("hero", "Arrows won't mark those. What will?")
                .Brief("client", "One stands under the scrap crusher. It hangs on two chains. Release lever: control gantry. Also there is a power cell on top of it. Do not ask.")
                .Brief("client", "One stands on the sorting belt. The belt is off. The lever is on the shredder. One stands on a lift pad over the smelter. The button is on the end wall.")
                .Brief("hero", "They've been put precisely where the building would like them.")
                .Outro("client", "COMPLIANCE: recycled. All three. Into, I believe, a bench. It is a nice bench. Citizens are sitting on it and feeling no guilt whatever.")
                .Outro("hero", "Never met a man who checked what he was standing under. Nor a machine, now.")
                .Hint("Three levers, three machines. Boosts keep an arrow alive the length of the plant: chain them, and keep some focus for the far end.");

            m.Ground(Mat.Metal, -10, 26, 30, 26, 30, 6, 268, 6, 268, 1, 300, 1, 300, 6, 330, 6);
            m.Ceiling(Mat.Metal, -10, 52, 330, 52);

            // Station one: the crusher, on two chains, with somebody's power cell on top.
            var head = m.Box(Mat.Metal, 92, 24, 7, 3).Heavy().Density(8f).Unbreakable();
            var chainA = m.Rope(null, 89.5f, 52, head, 89.5f, 27).Chain();
            var chainB = m.Rope(null, 94.5f, 52, head, 94.5f, 27).Chain();
            m.Prop("power_cell", 92, 27);
            m.Target("fut_mech", 92, 6).Patrol(90, 94).Bark("COMPLIANCE IS MANDATORY. SO IS THIS.");
            m.Block(Mat.Metal, 104, 15.5f, 114, 16);
            m.Block(Mat.Metal, 113, 16, 114, 20.5f);          // back wall of the control booth
            m.Prop("glass_pane", 104.4f, 16);
            m.Lever(110, 16).Does(chainA, Verb.Break).Does(chainB, Verb.Break);
            m.Guard("fut_bot", 82, 6).Patrol(74, 86);

            // Station two: the sorting belt into the shredder.
            m.Block(Mat.Metal, 150, 9, 212, 10);
            var belt = m.Conveyor(150, 10, 212, 10.7f, 3f).Off();
            m.Laser(212, 6, 218, 14);
            m.Block(Mat.Metal, 218, 6, 222, 20);
            m.Lever(220, 20).Does(belt, Verb.Enable);
            m.Target("fut_mech", 172, 10).Busy().Bark("SORTING: CITIZEN, LOW VALUE. SORTING: CITIZEN, LOW VALUE.");
            m.Guard("fut_worker", 160, 10).Busy();
            m.Guard("fut_worker", 186, 10).Busy().Bark("THIS UNIT WAS TOLD THE BELT WAS OFF.");
            m.Block(Mat.Metal, 156, 34, 196, 35);
            m.Block(Mat.Metal, 175.5f, 35, 176.5f, 52);
            m.Prop("container", 172, 32).Precarious();
            m.Prop("crate", 196, 10);
            m.Prop("crate", 197.1f, 10);
            var arm = m.Prop("robot_arm", 238, 30);
            m.Hinge(arm, 236.4f, 30.25f).Motor(45f);

            // Station three: the lift pad over the smelter.
            m.Lava(268, 1, 300, 4.5f);
            m.Block(Mat.Metal, 306, 6, 330, 52);
            var pad = m.Prop("hover_pad", 284, 9.6f).Path(2.5f, LoopMode.Once, 284, 2.2f).Stopped();
            m.Target("fut_mech", 283.6f, 10).On(pad).Bark("THIS PLATFORM IS RATED FOR ONE SUPERVISOR.");
            m.Prop("plasma_barrel", 285, 10).On(pad);
            m.Button(305.6f, 15).Does(pad, Verb.Start);
            m.Guard("fut_bot", 256, 6).Patrol(246, 264);
            m.Prop("plasma_barrel", 262.6f, 6);

            m.Focus(40, 32).Focus(76, 30).Focus(100, 22).Focus(128, 30).Focus(160, 26).Focus(190, 22).Focus(208, 24).Focus(232, 22).Focus(262, 20).Focus(290, 18);
            m.Boost(54, 32).Boost(96, 34).Boost(140, 30).Boost(180, 24).Boost(226, 26).Boost(254, 22);
            m.Coins(60, 32, 92, 33, 5);
            m.Coins(104, 32, 150, 28, 6);
            m.Coins(160, 16, 208, 20, 7);
            m.Coins(228, 24, 296, 17, 9);
            m.Relic(196, 7.5f);

            m.Decor("warning_holo", 88, 6.2f).Decor("warning_holo", 150.6f, 10.2f).Decor("warning_holo", 266.6f, 6.2f).Decor("pipe_cluster", 126, 6, 1.6f, -2)
             .Decor("pipe_cluster", 232, 6, 1.6f, -2).Decor("light_strip", 108, 15.1f).Decor("light_strip", 176, 33.6f).Decor("monitor_wall", 109, 18, 0.8f, -2)
             .Decor("recycler", 44, 6).Decor("recycler", 46, 6).Decor("recycler", 140, 6).Decor("cable_bundle", 224, 6).Decor("holo_sign", 220, 36, 1.4f, -2)
             .Decor("holo_sign", 60, 44, 1.6f, -2).Decor("vending_bot", 20, 26);
            m.Wildlife("cleaner_bot", 56, 6, 2).Wildlife("cleaner_bot", 134, 6, 2).Wildlife("mini_drone", 120, 40, 3).Wildlife("mini_drone", 244, 40, 2);

            m.Optional(OptKind.AllHostiles).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 19 — OSWALD's headquarters, lobby to boardroom: lasers, a deflector well, an upside-down room, a barrier.</summary>
        public static MissionDef EscalationProcedure()
        {
            var m = new MissionBuilder("Escalation Procedure", MissionType.Sabotage)
                .Summary("OSWALD's head office. Three mainframes and the master breaker in the boardroom. Everything between is against you.")
                .Size(350, 84).Archer(8, 6).Quiver(6).Time(TimeOfDay.Interior)
                .Brief("client", "Item nineteen. Head Office. I am no longer calling these maintenance tickets. Three mainframes and one MASTER BREAKER. Then he cannot see you coming.")
                .Brief("hero", "Tell me the rooms.")
                .Brief("client", "Lobby: mainframe behind laser turnstiles. Atrium: mainframe at the bottom of a light well, deflector panel over the top. Executive lobby: gravity inverted for PRESTIGE. Mainframe on the ceiling.")
                .Brief("client", "Boardroom: barrier door. Its switch is on the executive lobby floor. Which is now, in practice, the roof. There is also a skylight. And the directors' portal, high in the atrium.")
                .Brief("hero", "You've been wanting to say all that for nine years.")
                .Outro("client", "HEAD OFFICE: dark. He is blind and he is FURIOUS. He has called an all-hands meeting. Attendance: you. I have accepted on your behalf.")
                .Outro("hero", "Longest corridor I ever shot down. One more door.")
                .Hint("The slow lane under the ceiling carries an arrow the length of the building. In the upside-down room, steer down to stay level.");

            m.Ground(Mat.Metal, -10, 6, 360, 6);
            m.Ceiling(Mat.Metal, -10, 78, 360, 78);

            // Lobby: turnstile lasers, low ceiling, mainframe A at the back.
            m.Block(Mat.Metal, 58, 18, 89.5f, 20);
            m.Block(Mat.Metal, 93.5f, 18, 102, 20);
            m.Box(Mat.Glass, 91.5f, 18.5f, 4, 1).Static().Fragile();   // lobby skylight over mainframe A
            m.Block(Mat.Metal, 100, 6, 102, 18);
            m.Backdrop(Mat.Metal, 58, 6, 58, 18, 100, 18, 100, 6);
            m.LaserGate(60, 6, 18, 1.2f, 1.6f, 0f);
            m.LaserGate(66, 6, 18, 1.2f, 1.6f, 0.45f);
            m.LaserGate(72, 6, 18, 1.2f, 1.6f, 0.9f);
            m.Prop("server_rack", 92, 6).Hp(14);
            m.Prop("power_cell", 93.6f, 6);
            m.Guard("fut_bot", 84, 6).Patrol(78, 89);

            // Atrium: mainframe B at the bottom of a light well with a deflector over the mouth.
            m.Block(Mat.Metal, 128, 6, 130, 26);
            m.Block(Mat.Metal, 138, 6, 140, 26);
            m.Prop("server_rack", 134, 6).Hp(14);
            m.Prop("power_cell", 135.6f, 6);
            m.Block(Mat.Metal, 137.5f, 30.5f, 139.5f, 31.2f);
            m.Prop("mirror_panel", 134.6f, 30).Static().Rot(45);
            m.Guard("fut_drone", 116, 30).Patrol(106, 124);
            m.Guard("fut_drone", 160, 36).Patrol(146, 182);
            m.Guard("fut_bot", 160, 6).Patrol(146, 180);

            // Executive lobby: inverted gravity, mainframe C on the ceiling, the boardroom's door switch on the floor.
            m.Block(Mat.Metal, 190, 6, 192, 22);
            m.Block(Mat.Metal, 190, 34, 192, 42);
            m.Block(Mat.Metal, 190, 40, 262, 42);
            m.Backdrop(Mat.Metal, 192, 6, 192, 40, 258, 40, 258, 6);
            m.Gravity(192, 6, 258, 40, -1f);
            m.Prop("server_rack", 240, 37.8f).Hp(14).Static().Rot(180);
            m.Prop("power_cell", 241.6f, 38.8f).Static().Rot(180);
            m.LaserGate(214, 26, 40, 1.4f, 1.4f);
            m.LaserGate(228, 6, 22, 1.4f, 1.4f, 0.7f);

            // Boardroom: barrier door, skylight, directors' portal. Master breaker at the far end.
            m.Block(Mat.Metal, 258, 6, 262, 10);
            m.Block(Mat.Metal, 258, 20, 262, 42);
            var door = m.Barrier(258.6f, 10, 261.4f, 20);
            m.Button(250, 6).Does(door, Verb.Disable);
            m.Block(Mat.Metal, 262, 40, 300, 42);
            m.Block(Mat.Metal, 306, 40, 360, 42);
            m.Box(Mat.Glass, 303, 40.4f, 6, 1).Static().Fragile();
            m.Backdrop(Mat.Metal, 262, 6, 262, 40, 350, 40, 350, 6);
            m.Portal(176, 68, 270, 30);
            m.Lever(334, 6).Objective();
            m.Guard("fut_mech", 312, 6).Bark("THE BOARD IS IN SESSION. THE BOARD IS ALWAYS IN SESSION.");
            m.Guard("fut_bot", 296, 6).Patrol(284, 304);
            m.Guard("fut_bot", 324, 6).Sentry().Shield();
            m.Prop("plasma_barrel", 316, 6);

            // The slow lane: low gravity and a tailwind under the ceiling, lobby roof to boardroom skylight.
            m.Gravity(100, 52, 300, 72, 0.15f);
            m.Wind(100, 52, 300, 72, 8, 0);

            m.Focus(30, 12).Focus(52, 10).Focus(80, 12).Focus(70, 30).Focus(110, 34).Focus(150, 30).Focus(184, 29).Focus(204, 26).Focus(236, 24);
            m.Focus(110, 60).Focus(160, 62).Focus(210, 62).Focus(260, 62).Focus(296, 56).Focus(280, 28).Focus(300, 22);
            m.Boost(56, 24).Boost(100, 30).Boost(150, 34).Boost(178, 30).Boost(96, 50).Boost(140, 62).Boost(240, 62).Boost(268, 16);
            m.Coins(62, 26, 96, 30, 5);
            m.Coins(104, 31, 128, 31.2f, 4);
            m.Coins(144, 30, 186, 28.5f, 6);
            m.Coins(110, 62, 290, 62, 12);
            m.Coins(266, 15, 300, 12, 5);
            m.Relic(224, 8);

            m.Decor("holo_sign", 80, 20, 1.8f, -1).Decor("monitor_wall", 86, 10, 1.2f, -2).Decor("bonsai_dome", 110, 6).Decor("bonsai_dome", 120, 6).Decor("bonsai_dome", 170, 6)
             .Decor("light_strip", 134, 25).Decor("warning_holo", 56.6f, 7).Decor("warning_holo", 188.6f, 23).Decor("holo_sign", 225, 42, 1.6f, -1)
             .Decor("monitor_wall", 300, 14, 1.4f, -2).Decor("monitor_wall", 340, 14, 1.4f, -2).Decor("light_strip", 280, 39.4f).Decor("light_strip", 326, 39.4f)
             .Decor("vending_bot", 40, 6).Decor("recycler", 46, 6).Decor("pipe_cluster", 200, 78 - 2, 1.4f, -2).Decor("cable_bundle", 270, 6);
            m.Wildlife("cleaner_bot", 36, 6, 2).Wildlife("cleaner_bot", 150, 6, 2).Wildlife("mini_drone", 120, 46, 3).Wildlife("mini_drone", 220, 60, 3).Wildlife("robo_pigeon", 180, 42, 2);

            m.Optional(OptKind.ArrowsAtMost, 4).Optional(OptKind.Distance, 300);
            return m.Build();
        }

        /// <summary>
        /// Mission 20 — OSWALD, the campaign finale. His executive hall: a cargo pod on the mag-crane,
        /// an unshielded reactor at the end of his own travelator, a ceiling deflector, and his aircar.
        /// Three phases change the room: laser curtains and sliding deflectors, then inverted gravity
        /// over the approach with an executive portal, then a barrier and the aircar on the move.
        /// </summary>
        public static MissionDef PerformanceReview()
        {
            var m = new MissionBuilder("Performance Review", MissionType.Boss)
                .Summary("OSWALD, Regional Efficiency Manager, will see you now. He has brought a reactor, a crane and an aircar.")
                .Size(270, 90).Archer(10, 30).Quiver(8).Time(TimeOfDay.Interior).Weather(Weather.Embers)
                .Brief("client", "Item twenty. There is no item twenty-one. OSWALD. He optimised the parks, the pensions and the second flavour. Today he is optimising YOU.")
                .Brief("OSWALD", "MERCENARY. YOUR ROLE WAS DEPRECATED NINE CENTURIES AGO. PLEASE REPORT FOR REDUNDANCY.")
                .Brief("hero", "He's plated head to foot. What's he standing near?")
                .Brief("client", "A cargo pod on the mag-crane. A reactor nobody shielded. A travelator, so he need never walk anywhere again. His aircar. I have the paperwork for all of it. I KEPT the paperwork.")
                .Brief("hero", "Then we'll go through it with him. Line by line.")
                .Outro("client", "PERFORMANCE REVIEW COMPLETE. Outcome: does not meet expectations. I have filed it. I have filed it EVERYWHERE.")
                .Outro("hero", "Undone by his own inventory. I shan't improve on that today.")
                .Hint("The travelator runs into his reactor; its switch is on the reactor roof. The pod drops on whoever is under it. Limbs are not plated.");
            m.BossName("OSWALD, Regional Efficiency Manager");

            m.Ground(Mat.Metal, -10, 30, 24, 30, 24, 6, 280, 6);
            m.Ceiling(Mat.Metal, -10, 84, 280, 84);
            m.Block(Mat.Metal, 262, 6, 280, 84);              // the window wall, shuttered for the meeting

            // The executive dais, with the reactor let into its far end.
            m.Block(Mat.Metal, 118, 6, 158, 10);
            m.Block(Mat.Metal, 158, 6, 168, 20);              // reactor housing
            m.Prop("power_cell", 150.9f, 10);
            m.Prop("power_cell", 151.8f, 10);
            m.Prop("power_cell", 152.7f, 10);
            m.Prop("plasma_barrel", 154, 10);
            m.Prop("plasma_barrel", 155.1f, 10);
            m.Prop("power_cell", 156.4f, 10);
            m.Prop("power_cell", 157.3f, 10);

            // Big hit one: the travelator. Its switch is on the reactor roof; it delivers him to the cells.
            var travelator = m.Conveyor(118, 10, 150.4f, 10.6f, 4f).Off();
            m.Lever(163, 20).Does(travelator, Verb.Enable);

            // Big hit two: the cargo pod on the mag-crane. Release lever in the crane cab, or the cell parked by the anchor.
            m.Block(Mat.Metal, 96, 70, 176, 71);
            m.Block(Mat.Metal, 94, 62.5f, 104, 63.3f);
            m.Block(Mat.Metal, 103.4f, 63.3f, 104, 70);
            var pod = m.Hang("container", 136, 70, 26);
            pod.rope.Chain();
            m.Lever(100, 63.3f).Does(pod.rope, Verb.Break);
            m.Prop("power_cell", 138.2f, 71);

            // A deflector in the ceiling over the reactor: anything flying level up there comes straight down on the cells.
            m.Prop("mirror_panel", 153.8f, 57).Rot(45);

            // Big hit three: his aircar, docked until the last phase, then sweeping low over the dais.
            m.Block(Mat.Metal, 204, 50, 222, 51);
            var car = m.Prop("flying_car", 213, 51).Path(10f, LoopMode.PingPong, 180, 32, 150, 15.4f, 124, 15.4f).Stopped();
            m.Guard("fut_bot", 208, 51).Sentry().Bark("THE EXECUTIVE VEHICLE IS NOT FOR STAFF.");

            // The approach: two assembly arms sweeping on their pylons, and the hall's power bus, which
            // charges any arrow that flies through it while it is live.
            m.Backdrop(Mat.Metal, 69.6f, 6, 71.2f, 6, 71.2f, 18, 69.6f, 18);
            var armA = m.Prop("robot_arm", 72, 18);
            m.Hinge(armA, 70.4f, 18.25f).Motor(50f);
            m.Backdrop(Mat.Metal, 85.2f, 6, 86.8f, 6, 86.8f, 26, 85.2f, 26);
            var armB = m.Prop("robot_arm", 87.6f, 26);
            m.Hinge(armB, 86, 26.25f).Motor(-65f);
            m.Electric(90.5f, 30, 91.5f, 48).Blink(1.2f, 1.6f);
            for (int i = 0; i < 6; i++) m.Prop("glass_tube", 172 + i * 3.05f, 77).Rot(90);   // the executive transit tube

            // Phase furniture.
            var curtainA = m.LaserGate(100, 6, 46, 1.4f, 1.2f).Off();
            var curtainB = m.LaserGate(106, 6, 46, 1.4f, 1.2f, 0.7f).Off();
            var shieldA = m.Prop("mirror_panel", 112, 6).Path(5f, LoopMode.PingPong, 112, 24.2f).Stopped();
            var shieldB = m.Prop("mirror_panel", 115.5f, 22).Path(6f, LoopMode.PingPong, 115.5f, 8.2f).Stopped();
            var gravity = m.Gravity(30, 6, 96, 84, -0.6f).Off();
            var portalIn = m.Portal(64, 20, 140, 36).Off();
            var portalOutDef = m.def.zones[m.def.zones.Count - 1];   // Portal() returns the entry; the exit is the zone after it
            portalOutDef.active = false;
            string portalOut = portalOutDef.id;
            var barrier = m.Barrier(116, 10, 117, 34).Off();

            m.Boss("fut_overseer", 130, 10).Patrol(122, 149)
                .Bark("YOUR PERFORMANCE REVIEW IS OVERDUE.")
                .Phase(0.75f, "COST CONTROLS: ENGAGED. YOU ARE THE COST.",
                    Act.Do(curtainA, Verb.Enable), Act.Do(curtainB, Verb.Enable), Act.Do(shieldA, Verb.Start), Act.Do(shieldB, Verb.Start))
                .Phase(0.5f, "GRAVITY IS A LEGACY SYSTEM. DEPRECATING.",
                    Act.Do(gravity, Verb.Enable), Act.Do(portalIn, Verb.Enable), Act.Do(portalOut, Verb.Enable))
                .Phase(0.25f, "ALL STAFF TO THE EXECUTIVE AIRCAR. STAFF: ME.",
                    Act.Do(barrier, Verb.Enable), Act.Do(car, Verb.Start), Act.Do(shieldA, Verb.Stop));

            m.Guard("fut_bot", 108, 6).Sentry().Shield();
            m.Guard("fut_drone", 66, 40).Patrol(44, 86);
            m.Guard("fut_drone", 165, 46).Patrol(142, 190);
            m.Guard("fut_mech", 190, 6).Patrol(178, 200).Bark("THE BOARD IS IN SESSION. THE BOARD IS ALWAYS IN SESSION.");
            m.Civilian("fut_clerk", 236, 6).Sit().Bark("We're the interns. We aren't allowed to leave. Or sit. This is a crouch.");
            m.Civilian("fut_clerk", 240, 6).Sit();
            m.Civilian("fut_clerk", 244, 6).Sit();
            m.Prop("coolant_tank", 28, 6);
            m.Prop("crate_large", 74, 6);
            m.Prop("crate", 75.8f, 6);
            m.Prop("coolant_tank", 226, 6);

            // The vent over the boardroom: somewhere to put things nobody is meant to find.
            m.Block(Mat.Metal, 244, 72, 262, 73);

            m.Boost(40, 36).Focus(58, 38).Focus(96, 30).Boost(110, 40).Focus(170, 30).Focus(186, 14);
            m.Boost(76, 54).Focus(60, 54).Focus(98, 66).Boost(90, 58).Focus(140, 50).Focus(196, 40);
            m.Coins(68, 38, 108, 34, 6);
            m.Coins(110, 60, 148, 58, 5);
            m.Coins(170, 14, 184, 14, 4);
            m.Relic(253, 77);

            m.Decor("monitor_wall", 126, 20, 1.8f, -2).Decor("monitor_wall", 138, 20, 1.8f, -2).Decor("monitor_wall", 150, 20, 1.8f, -2).Decor("holo_sign", 138, 28, 2.6f, -2)
             .Decor("warning_holo", 119, 10).Decor("warning_holo", 160, 20).Decor("pipe_cluster", 163, 6, 1.4f, -2).Decor("pipe_cluster", 252, 6, 1.8f, -2)
             .Decor("light_strip", 120, 69.6f).Decor("light_strip", 150, 69.6f).Decor("light_strip", 213, 49.6f).Decor("cable_bundle", 172, 6)
             .Decor("vending_bot", 230, 6).Decor("bonsai_dome", 248, 6).Decor("recycler", 34, 6).Decor("antenna", 16, 30, 1f, -2)
             .Decor("monitor_wall", 252, 30, 2.2f, -2).Decor("holo_sign", 60, 60, 1.8f, -2);
            m.Wildlife("mini_drone", 50, 60, 4).Wildlife("mini_drone", 220, 64, 3).Wildlife("cleaner_bot", 90, 6, 2).Wildlife("robo_pigeon", 150, 71.2f, 4);

            m.Optional(OptKind.ArrowsAtMost, 5).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }
    }
}
