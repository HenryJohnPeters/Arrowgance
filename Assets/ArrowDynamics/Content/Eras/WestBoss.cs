using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Wild West mission 20: 'Gentleman' Jeb Calloway on the roof of his private train, which shuttles
    /// between a water stop and a rock cutting and halts under something heavy at each end.
    /// </summary>
    internal static class WestBoss
    {
        /// <summary>
        /// Mission 20 — the private train. Big hits: the water-stop tank, the loose rock in the cutting,
        /// the powder flatcar coupled behind his car. He has no helmet: headshots finish the job.
        /// Phases send a handcar of gunmen along the high siding, then vent steam over both halts.
        /// </summary>
        public static MissionDef EndOfTheLine()
        {
            var m = new MissionBuilder("End of the Line", MissionType.Boss)
                .Summary("'Gentleman' Jeb Calloway is leaving the Territory by private train. He has not settled his account.")
                .Size(250, 60).Archer(10, 26).Quiver(8).Time(TimeOfDay.Day).Weather(Weather.Dust)
                .Brief("client", "Calloway is selling up. His private train runs the cut-off between my water stop and Hangman's Cutting while his luggage is loaded.")
                .Brief("hero", "He is standing on the roof.")
                .Brief("client", "He always rides on the roof. A gentleman should be seen to own the view. The car is plated, and so is he, below the hat.")
                .Brief("Calloway", "Madam, your man appears to be pointing a stick at my railroad.")
                .Brief("hero", "It stops under the water tank and under that rock. Trains are creatures of habit. So am I.")
                .Outro("hero", "Calloway kept to his timetable to the last. The train went on without him and has made no complaint.")
                .Outro("client", "I have bought his railroad from the receivers for a dollar. I offered fifty cents. They were in no position to argue.")
                .Hint("The train halts under the water tank and under the cutting's loose rock. Drop both on him, mind the powder car, then aim high.");
            m.BossName("'Gentleman' Jeb Calloway");

            // Mesa for the archer, the line along the valley floor, and the cliff at Hangman's Cutting.
            m.Ground(-10, 26, 26, 26, 38, 8, 206, 8, 206, 46, 260, 46);

            // The cutting: an overhang above the right-hand halt, with a fissure running up into it.
            m.Block(Mat.Stone, 166, 22, 186, 34);
            m.Block(Mat.Stone, 188, 22, 206, 34);
            m.Block(Mat.Stone, 186, 30, 188, 34);
            m.Backdrop(Mat.Stone, 200, 8, 200, 22, 206, 22, 206, 8);

            // Big hit one: the water-stop tank, hung over the left-hand halt.
            m.Block(Mat.Wood, 52, 22, 66, 23);
            m.Backdrop(Mat.Wood, 52, 8, 52, 22, 53, 22, 53, 8);
            m.Backdrop(Mat.Wood, 65, 8, 65, 22, 66, 22, 66, 8);
            var tank = m.Hang("water_tank", 59, 22, 1);

            // Big hit two: loose rock over the right-hand halt (and a smaller one over the guards' van).
            WestKit.LooseRock(m, 179, 19, true);
            WestKit.LooseRock(m, 170, 20.2f);

            // The train, left to right at the water stop: guards' van, Calloway's car, powder flat, engine.
            // Seven metres a second, 120 m each way, three seconds at each halt.
            var van = WestKit.Car(m, 50, 8);
            var saloon = WestKit.Car(m, 59, 8);
            var flat = WestKit.Flatcar(m, 68, 8);
            var engine = WestKit.Car(m, 77, 8);
            WestKit.Roll(7, LoopMode.PingPong, 120, van, saloon, flat, engine);
            foreach (var car in new[] { van, saloon, flat, engine }) car.Dwell(3);

            m.Guard("west_outlaw", 47.6f, 11).On(van).Bark("Mr Calloway don't hold with arrows.");
            m.Guard("west_gunslinger", 52, 11).On(van).Sit();

            // Big hit three: the powder flat coupled right behind his car.
            m.Prop("dynamite", 65, 9).On(flat);
            m.Prop("tnt_barrel", 66.3f, 9).Hp(5).On(flat);
            m.Prop("crate", 70, 9).On(flat);
            m.Prop("crate", 71.1f, 9).On(flat);

            m.Civilian("west_miner", 78, 11).On(engine).Sit().Bark("I just drive her, mister. I don't own a single wheel.");

            // Phase one: the handcar on the high siding, with two guns and a barrel of powder.
            m.Platform(Mat.Wood, 94, 158, 21, 0.6f);
            m.Backdrop(Mat.Wood, 95, 8, 95, 20.4f, 96, 20.4f, 96, 8);
            m.Backdrop(Mat.Wood, 156, 8, 156, 20.4f, 157, 20.4f, 157, 8);
            var handcar = m.Box(Mat.Wood, 100, 21, 4, 0.8f).Unbreakable().Path(6, LoopMode.PingPong, 152, 21.4f).Dwell(1).Stopped();
            m.Guard("west_gunslinger", 98.6f, 21.8f).On(handcar).Bark("Pump, Earl. Pump like you're paid.");
            m.Prop("tnt_barrel", 100.3f, 21.8f).Hp(5).On(handcar);
            m.Guard("west_outlaw", 101.6f, 21.8f).On(handcar);

            // Phase two: the engine blows down at both halts, and steam rises over each.
            var steamWest = m.Wind(54, 13.6f, 64, 18.2f, 0, 14).Off();
            var steamEast = m.Wind(174, 13.6f, 184, 18.8f, 0, 14).Off();

            m.Boss("west_baron", 60.4f, 11).On(saloon)
                .Bark("Fine morning for it. Mine, naturally.")
                .Phase(0.7f, "Mr Pike. The handcar, if you please, and look lively.",
                    Act.Do(handcar, Verb.Start))
                .Phase(0.4f, "Blow her down, boys. Let the gentleman shoot through steam.",
                    Act.Do(steamWest, Verb.Enable), Act.Do(steamEast, Verb.Enable));

            // The water stop platform.
            m.Civilian("west_miner", 40.6f, 8).Sit().Bark("Next train ain't till Tuesday. Maybe longer now.");
            m.Prop("crate", 43, 8);
            m.Prop("barrel", 44.2f, 8);
            m.Prop("cactus", 230, 46);

            m.Boost(40, 30).Focus(82, 27).Focus(118, 26).Boost(148, 25).Focus(162, 18).Boost(30, 34);
            m.Coins(100, 25, 150, 25, 6);
            m.Relic(187, 27);                                     // up the fissure in the cutting roof

            m.Decor("windmill", 30, 26, 1.3f, -2).Decor("rail_signal", 46, 8).Decor("rail_signal", 210, 46).Decor("wanted_poster", 52.5f, 12, 1f, 1)
             .Decor("trough", 36, 26).Decor("barrel_cactus", 18, 26).Decor("cow_skull", 88, 8).Decor("tumbleweed", 130, 8)
             .Decor("bones", 160, 8).Decor("hitching_post", 90, 8).Decor("bush", 220, 46).Decor("rock_small", 240, 46).Decor("rope_coil", 64, 23);
            m.Wildlife("vulture", 120, 40, 4).Wildlife("vulture", 190, 50, 2).Wildlife("armadillo", 110, 8, 1).Wildlife("rattlesnake", 225, 46, 1);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.Headshots, 3);
            return m.Build();
        }
    }
}
