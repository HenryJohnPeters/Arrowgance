using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Future missions 1–5: one new piece of malfunctioning technology per contract
    /// (lasers, portals, deflector panels, hover pads, mag-cranes). Shock arrows unlock after 5.
    /// </summary>
    public static class FutureArrivals
    {
        /// <summary>Mission 1 — blinking laser gate. Thread it on the off-beat or dive through the skylight.</summary>
        public static MissionDef PenaltyFare()
        {
            var m = new MissionBuilder("Penalty Fare", MissionType.Assassination)
                .Summary("Two ticket inspection units have fined the same commuter nine hundred times. They stand behind a laser.")
                .Size(130, 44).Archer(8, 6).Quiver(4).Time(TimeOfDay.Night).Weather(Weather.Rain)
                .Brief("client", "HELLO. Item one. Platform Nine. Two inspection units are stuck in a loop. They have fined one man nine hundred times.")
                .Brief("hero", "There's a curtain of red light across the way in. It keeps going out.")
                .Brief("client", "That is a security laser. It is supposed to stay on. Management bought the cheap ones.")
                .Brief("hero", "Then I'll go in when it blinks.")
                .Outro("client", "INSPECTION SUSPENDED. The commuter has been refunded. He is crying. I believe it is the good kind.")
                .Outro("hero", "A doorway that kills you. We made do with doormen.")
                .Hint("A lit laser burns arrows. Hold to slow time and slip through on the off-beat, or find another way in.");

            m.Ground(Mat.Metal, -10, 6, 36, 6, 40, 8, 140, 8);

            // Platform canopy: laser across the front, sealed back, a glass skylight over the power cell.
            m.Block(Mat.Metal, 50, 13.5f, 51, 21);
            m.Block(Mat.Metal, 50, 20, 76.5f, 21);
            m.Block(Mat.Metal, 79.5f, 20, 104, 21);
            m.Block(Mat.Metal, 103, 8, 104, 21);
            m.Backdrop(Mat.Metal, 51, 8, 51, 20, 103, 20, 103, 8);
            m.Box(Mat.Glass, 78, 20.2f, 3, 0.4f).Static();
            m.LaserGate(50.5f, 8, 13.5f, 1.6f, 1.4f);

            m.Target("fut_worker", 75.6f, 8).Bark("TICKET. TICKET. TICKET.");
            m.Target("fut_worker", 80.4f, 8).Busy().Bark("PENALTY FARE ISSUED. PENALTY FARE ISSUED.");
            m.Prop("power_cell", 78, 8);
            m.Guard("fut_bot", 92, 8).Patrol(87, 100);
            m.Prop("coolant_tank", 85, 8);
            m.Prop("crate", 97, 8);
            m.Prop("crate", 98.1f, 8);
            m.Prop("crate", 97.5f, 9);

            // The commuter and a fellow sufferer, waiting below the platform.
            m.Civilian("fut_clerk", 24, 6).Sit().Bark("I have a season ticket. I have HAD a season ticket.");
            m.Civilian("fut_clerk", 30, 6);

            m.Focus(44, 13).Focus(68, 25);
            m.Coins(54, 10.8f, 68, 10.2f, 4);
            m.Coins(56, 26, 74, 24.5f, 4);
            m.Relic(112, 11);

            m.Decor("holo_sign", 60, 21, 1f, -1).Decor("light_strip", 64, 19.4f).Decor("light_strip", 92, 19.4f)
             .Decor("vending_bot", 100.5f, 8).Decor("bonsai_dome", 44, 8).Decor("warning_holo", 48, 8.4f)
             .Decor("antenna", 98, 21, 1f, -2).Decor("recycler", 18, 6).Decor("monitor_wall", 90, 13, 1f, -2)
             .Decor("pipe_cluster", 120, 8, 1f, -2).Decor("light_strip", 12, 6.2f);
            m.Wildlife("robo_pigeon", 62, 21.4f, 3).Wildlife("cleaner_bot", 32, 6, 1).Wildlife("mini_drone", 22, 18, 2);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 2 — portals. The booth is sealed; the service portal is not.</summary>
        public static MissionDef PleaseHold()
        {
            var m = new MissionBuilder("Please Hold", MissionType.Rescue)
                .Summary("A citizen queried his bill and was placed on hold. In a cryo pod. In a sealed booth. Since Tuesday.")
                .Size(125, 44).Archer(8, 6).Quiver(3).Time(TimeOfDay.Interior)
                .Brief("client", "Item two. A customer has been ON HOLD in Booth Four since Tuesday. The booth has no door. This was a saving.")
                .Brief("hero", "No door. How did they put him in?")
                .Brief("client", "The service portal. The purple one. What goes in comes out inside, at the same speed. PLEASE DO NOT PUT YOUR ARM IN IT.")
                .Brief("hero", "And the lever by his feet lets him out. Mind the glass, then.")
                .Outro("client", "YOUR CALL HAS BEEN ANSWERED. He would like to speak to a manager. I have told him to join the queue.")
                .Outro("hero", "Shot an arrow into one hole and it came out of another. I'd rather not know where it was in between.")
                .Hint("Portals keep an arrow's speed and direction. Fire into one and be ready to steer the moment it comes out of the other.");

            m.Ground(Mat.Metal, -10, 6, 135, 6);
            m.Ceiling(Mat.Metal, -10, 38, 135, 38);

            // Booth Four: sealed, apart from the portal and one small window round the back.
            m.Block(Mat.Metal, 66, 6, 67.5f, 20);
            m.Block(Mat.Metal, 66, 19, 90, 20);
            m.Block(Mat.Metal, 88.5f, 6, 90, 9);
            m.Block(Mat.Metal, 88.5f, 11.4f, 90, 20);
            m.Backdrop(Mat.Metal, 67.5f, 6, 67.5f, 19, 88.5f, 19, 88.5f, 6);
            m.Prop("glass_pane", 89.25f, 9);

            var pod = m.Prop("cryo_pod", 76, 6);
            m.Captive("fut_clerk", pod).Bark("Is that... wood? Never mind. Yes. Hello.");
            m.Lever(83, 6).Does(pod, Verb.Release);
            m.Portal(48, 12, 69.6f, 13.5f);
            m.Prop("crate", 86.6f, 6);

            m.Guard("fut_bot", 56, 6).Patrol(50, 62).Bark("YOUR CALL IS IMPORTANT TO US.");
            m.Prop("power_cell", 64.6f, 6);
            m.Civilian("fut_clerk", 28, 6);
            m.Civilian("fut_clerk", 31.5f, 6).Bark("I'm next. I've been next since March.");

            m.Focus(40, 11.5f).Focus(58, 28).Focus(98, 17).Focus(72, 14);
            m.Coins(66, 27, 90, 24, 4);
            m.Coins(98, 14, 92, 10.4f, 3);
            m.Relic(86.5f, 17);

            m.Decor("holo_sign", 78, 20, 1.2f, -1).Decor("monitor_wall", 72, 13, 0.9f, -2).Decor("light_strip", 78, 18.6f)
             .Decor("vending_bot", 20, 6).Decor("warning_holo", 48, 14).Decor("cable_bundle", 104, 6)
             .Decor("pipe_cluster", 112, 6, 1.2f, -2).Decor("bonsai_dome", 36, 6).Decor("light_strip", 20, 37.4f).Decor("light_strip", 60, 37.4f)
             .Decor("monitor_wall", 108, 12, 1f, -2);
            m.Wildlife("cleaner_bot", 40, 6, 2).Wildlife("mini_drone", 22, 24, 2);

            m.Optional(OptKind.ArrowsAtMost, 1).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 3 — deflector panels. Both targets face the wrong way for a straight shot.</summary>
        public static MissionDef ReflectivePractice()
        {
            var m = new MissionBuilder("Reflective Practice", MissionType.Assassination)
                .Summary("Two Wellbeing Officers enforce mandatory calm on a rooftop. Neither can be reached from the front.")
                .Size(150, 48).Archer(10, 10).Quiver(4).Time(TimeOfDay.Dusk)
                .Brief("client", "Item three. Wellbeing Officers. They enforce MANDATORY CALM. Eleven citizens have been calmed into hospital.")
                .Brief("hero", "One's in a shelter with its back to me. The other's behind a shield.")
                .Brief("client", "Note the deflector panels. They were installed to bounce sunlight onto the bonsai. They bounce everything.")
                .Brief("hero", "So I miss on purpose and let the wall apologise.")
                .Outro("client", "CALM IS NOW OPTIONAL. Several citizens have raised their voices. One laughed. I have not reported it.")
                .Outro("hero", "Never been thanked for missing before.")
                .Hint("Deflector panels bounce an arrow cleanly and cost it almost nothing. A U-turn costs most of your focus.");

            m.Ground(Mat.Metal, -10, 10, 30, 10, 30, 2, 44, 2, 44, 10, 160, 10);

            // Calm shelter: wall towards the archer, open at the back, a tilted panel beyond it.
            m.Block(Mat.Metal, 88, 10, 89, 15.2f);
            m.Block(Mat.Metal, 88, 14.2f, 99, 15.2f);
            m.Target("fut_worker", 92.5f, 10).Bark("YOU SEEM TENSE. TENSION IS A FINEABLE STATE.");
            m.Prop("power_cell", 94.7f, 10);
            m.Block(Mat.Metal, 105.4f, 10, 106.6f, 11.3f);
            m.Prop("mirror_panel", 106, 11.3f).Rot(-14);

            // Shield-bearer on the open roof with an upright panel behind him.
            m.Target("fut_worker", 128, 10).Sentry().Shield().Bark("PLEASE LOWER YOUR HEART RATE.");
            m.Block(Mat.Metal, 135.4f, 10, 136.6f, 10.7f);
            m.Prop("mirror_panel", 136, 10.7f);
            // A third opinion: the air-quality sensor slung from the mast above him.
            m.Block(Mat.Metal, 139, 10, 140, 23);
            m.Block(Mat.Metal, 126, 22, 140, 23);
            m.Hang("container", 128, 22, 5);

            m.Guard("fut_bot", 64, 10).Patrol(56, 78);
            m.Guard("fut_drone", 104, 20).Patrol(96, 122);
            m.Civilian("fut_clerk", 118, 10).Sit().Bark("I am calm. I am extremely calm. Please write that down.");
            m.Prop("coolant_tank", 80, 10);
            m.Prop("crate", 52, 10);
            m.Prop("crate", 53.1f, 10);

            m.Focus(64, 24).Focus(100, 21).Focus(122, 17);
            m.Coins(88, 19, 104, 14, 4);
            m.Coins(120, 14.5f, 132, 12.8f, 3);
            m.Relic(37, 4);

            m.Decor("bonsai_dome", 97, 10).Decor("bonsai_dome", 112, 10).Decor("bonsai_dome", 142, 10).Decor("holo_sign", 92, 15.2f, 1f, -1)
             .Decor("antenna", 22, 10, 1f, -2).Decor("antenna", 139.5f, 23, 1f, -2).Decor("light_strip", 70, 10.1f)
             .Decor("vending_bot", 48, 10).Decor("warning_holo", 32, 10.2f).Decor("pipe_cluster", 37, 2, 1f, -2);
            m.Wildlife("robo_pigeon", 92, 15.6f, 3).Wildlife("robo_pigeon", 24, 10, 2).Wildlife("cleaner_bot", 124, 10, 1);

            m.Optional(OptKind.RicochetKills, 1).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }

        /// <summary>Mission 4 — hover pads shuttle power cells over three shielded monitors. Timing, or steering.</summary>
        public static MissionDef SomeAssemblyRequired()
        {
            var m = new MissionBuilder("Some Assembly Required", MissionType.Siege)
                .Summary("Three productivity monitors dock the line's pay by the second. Live power cells drift past them all day.")
                .Size(150, 46).Archer(8, 6).Quiver(5).Time(TimeOfDay.Interior).Weather(Weather.Embers)
                .Brief("client", "Item four. Assembly Line C. Three productivity monitors. They deduct wages for BLINKING. The staff are robots. They do not blink. They are still in debt.")
                .Brief("hero", "Each one's sat in a bubble of blue light. And there are boxes of lightning drifting over them on trays.")
                .Brief("client", "Power cells. Unshielded. Management removed the shielding to save weight. I filed a report. It was recycled.")
                .Outro("client", "MONITORING ENDED. Line C has stopped for a tea break. Line C does not drink tea. They are just standing there, enjoying it.")
                .Outro("hero", "Somebody hangs a keg over their own counting-house and calls it progress.")
                .Hint("Shields stop arrows, not explosions. Hit a power cell as its tray passes over a monitor, or find the shield lever.");

            m.Ground(Mat.Metal, -10, 6, 160, 6);
            m.Ceiling(Mat.Metal, -10, 38, 93, 38, 93, 43, 99, 43, 99, 38, 160, 38);

            // Three stations: monitor under an energy shield (stops arrows, not blasts), a tray of
            // power cells shuttling over the top. The shield master lever is on the far catwalk.
            float[] sx = { 64, 92, 120 };
            float[] speed = { 4f, 5f, 6f };
            var shields = new ZoneRef[3];
            for (int i = 0; i < 3; i++)
            {
                float x = sx[i];
                m.Block(Mat.Metal, x - 1, 6, x + 1, 10);
                m.Block(Mat.Metal, x - 4, 10, x + 4, 11);
                m.Prop("server_rack", x + 0.5f, 11).Hp(12).Fragile();
                shields[i] = m.Barrier(x - 1, 11, x + 2, 13.6f);
                var pad = m.Prop("hover_pad", x - 10, 13.8f).Path(speed[i], LoopMode.PingPong, x + 10, 14f);
                m.Prop("power_cell", x - 10, 14.2f).On(pad);
            }
            m.Platform(Mat.Metal, 134, 146, 25);
            m.Lever(140, 25).Does(shields[0], Verb.Disable).Does(shields[1], Verb.Disable).Does(shields[2], Verb.Disable);

            m.Guard("fut_worker", 66.8f, 11).Busy();
            m.Guard("fut_worker", 122.8f, 11).Busy().Bark("ERROR: NOT IN JOB DESCRIPTION.");
            m.Guard("fut_bot", 106, 6).Patrol(101, 111);
            var pod = m.Hang("container", 106, 38, 13);
            m.Prop("robot_arm", 78, 27).Static().Rot(-35);
            m.Prop("robot_arm", 128, 31).Static().Rot(35);
            m.Prop("crate", 76, 6);
            m.Prop("crate", 77.1f, 6);
            m.Prop("barrel", 132, 6);

            m.Focus(40, 17).Focus(78, 21).Focus(110, 21).Focus(126, 28);
            m.Boost(50, 21).Boost(96, 22).Boost(86, 29);
            m.Coins(56, 12, 62, 12.4f, 3);
            m.Coins(98, 22, 114, 17, 4);
            m.Relic(96, 41);

            m.Decor("pipe_cluster", 30, 6, 1.2f, -2).Decor("pipe_cluster", 146, 6, 1f, -2).Decor("monitor_wall", 50, 6, 1f, -2)
             .Decor("warning_holo", 60, 11).Decor("warning_holo", 88, 11).Decor("warning_holo", 116, 11)
             .Decor("light_strip", 64, 37.4f).Decor("light_strip", 120, 37.4f).Decor("cable_bundle", 86, 6).Decor("recycler", 20, 6);
            m.Wildlife("cleaner_bot", 36, 6, 2).Wildlife("mini_drone", 48, 26, 2);

            m.Optional(OptKind.DestroyPieces, 5).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 5 — a freight yard, two K-9000s on patrol and three cargo pods overhead.</summary>
        public static MissionDef Walkies()
        {
            var m = new MissionBuilder("Walkies", MissionType.Hunt)
                .Summary("Two K-9000 guard hounds run the freight yard. They have retrieved eleven couriers. Nobody asked them to.")
                .Size(165, 48).Archer(8, 6).Quiver(5).Time(TimeOfDay.Night).Weather(Weather.Fog)
                .Brief("client", "Item five. Freight Yard Two. K-9000 units. Fast. Loyal. They FETCH. Last week they fetched a postman. Most of him.")
                .Brief("hero", "Two iron dogs running laps under a crane. One pod on a rope, one on a chain, one just stuck to the beam.")
                .Brief("client", "The chain has a release button on the far pylon. The floor has a charging strip. It is off. The lever is on top of the gantry.")
                .Brief("hero", "You've thought about this.")
                .Brief("client", "I have had NINE YEARS and no hobbies.")
                .Outro("client", "FETCH DISABLED. As a gesture I have unlocked the armoury. LIVEWIRE arrows. They arc between metal things. This city is metal things.")
                .Outro("hero", "Good dogs, by their own lights. Wrong master.")
                .Hint("Rope cuts with any arrow. Chain does not: look for its release. A pod takes a second to fall, so lead the hound.");

            m.Ground(Mat.Metal, -10, 6, 133, 6, 133, 1, 143, 1, 143, 6, 175, 6);
            m.Block(Mat.Metal, 133, 5, 139.5f, 6);

            // Yard fence, cantilever gantry on the far pylon.
            m.Block(Mat.Metal, 46, 6, 47, 11);
            m.Block(Mat.Metal, 129, 6, 131, 26);
            m.Block(Mat.Metal, 54, 24, 131, 26);

            var pod1 = m.Hang("container", 72, 24, 8);
            var pod2 = m.Hang("container", 92, 24, 8);
            pod2.rope.Chain();
            m.Prop("container", 112, 22).Precarious();

            m.Target("fut_hound", 60, 6).Patrol(54, 126);
            m.Target("fut_hound", 120, 6).Patrol(54, 126);
            var strip = m.Electric(98, 6, 106, 6.9f).Off();
            m.Lever(119, 26).Does(strip, Verb.Enable);
            m.Button(128.6f, 15).Does(pod2.rope, Verb.Break);
            m.Prop("power_cell", 52.6f, 6);
            m.Prop("power_cell", 127.4f, 6);
            m.Guard("fut_drone", 82, 20.5f).Patrol(62, 104);

            m.Civilian("fut_clerk", 152, 6).Sit().Bark("They're friendly, they said. Bring treats, they said.");
            m.Prop("container", 158, 6);
            m.Prop("crate", 148, 6);

            m.Focus(40, 20).Focus(84, 30).Focus(104, 13).Focus(114, 31);
            m.Boost(62, 30);
            m.Coins(66, 29, 110, 29, 6);
            m.Coins(110, 12, 126, 15, 4);
            m.Relic(135.5f, 3);

            m.Decor("warning_holo", 47, 11).Decor("holo_sign", 90, 26, 1f, -1).Decor("antenna", 130, 26, 1f, -2)
             .Decor("light_strip", 72, 23.6f).Decor("light_strip", 112, 26.1f).Decor("pipe_cluster", 30, 6, 1f, -2)
             .Decor("recycler", 150, 6).Decor("cable_bundle", 102, 6, 1f, 1).Decor("monitor_wall", 160, 9, 0.8f, -2).Decor("vending_bot", 24, 6);
            m.Wildlife("robo_pigeon", 100, 26, 4).Wildlife("mini_drone", 36, 22, 2).Wildlife("cleaner_bot", 146, 6, 1);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }
    }
}
