using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Sixties missions 17–20: Hale takes the firm apart from the edges in. A wharf at dusk, the
    /// firm's pirate radio fort, the getaway fleet in Marsh's own car park, then Ronnie himself in
    /// the penthouse club on top of Marsh Point.
    /// </summary>
    public static class SixtiesLate
    {
        /// <summary>Mission 17 — the quay. Three men walk away from the archer over a lifting bridge, under a crane load, past a pub sign.</summary>
        public static MissionDef DockLeave()
        {
            var m = new MissionBuilder("Dock Leave", MissionType.Ambush)
                .Summary("Three of Marsh's men walk the shipping papers from the boat to the van. The quay has a lifting bridge.")
                .Size(230, 50).Archer(10, 20).Quiver(4).Time(TimeOfDay.Dusk).Weather(Weather.Fog)
                .Brief("client", "Marsh has a boat in from Rotterdam. Three of his lot walk the papers from the ship to the van. Every Tuesday, regular as rent.")
                .Brief("hero", "Along the quay, over the lock, past the sheds. Walking away from me.")
                .Brief("client", "The lock has a lifting bridge. Lever's in the keeper's hut, and the keeper's in the pub. There's also a crane with a brand-new motor on the hook.")
                .Brief("hero", "A great deal of this river is held up by rope.")
                .Outro("client", "Fell in the lock. Happens to dockers all the time. The sober ones, mostly.")
                .Outro("hero", "The bridge went back down by itself. Nobody on the quay noticed it had been up.")
                .Hint("The bridge lever is in the hut on stilts. Its window is low and far off: fly flat. They walk away from you, so the first shot matters.");

            m.Ground(Mat.Stone, -10, 6, 108, 6, 108, 0, 126, 0, 126, 6, 240, 6);
            m.Block(Mat.Stone, -10, 6, 22, 20);               // bonded warehouse: the archer's roof
            m.Water(108, 0, 126, 4.6f);                       // the lock: deep enough to keep anyone who falls in

            // The coaster they come off (painted behind the quay), with a mast worth climbing.
            m.Backdrop(Mat.Metal, 34, 6, 36, 13, 80, 13, 78, 6);
            m.Backdrop(Mat.Metal, 64, 13, 64, 19, 75, 19, 75, 13);
            m.Backdrop(Mat.Metal, 52, 13, 52.4f, 13, 52.4f, 30, 52, 30);

            // Dock crane: legs behind the quay, jib overhead, a new saloon on the hook.
            m.Backdrop(Mat.Metal, 97, 6, 98.4f, 6, 98.4f, 28, 97, 28);
            m.Backdrop(Mat.Metal, 101, 6, 102.4f, 6, 102.4f, 28, 101, 28);
            m.Block(Mat.Metal, 78, 28, 104, 29);
            m.Block(Mat.Metal, 97, 29, 103, 32);              // driver's cab
            m.Hang("car", 88, 28, 10);

            // The lifting bridge over the lock: two steel leaves, latched, hinged at the quay walls.
            var leafL = m.Box(Mat.Metal, 112.5f, 5.7f, 8.9f, 0.3f).Unbreakable();
            var hingeL = m.Hinge(leafL, 108.1f, 5.85f).Limits(-95f, 95f).Latched();
            var leafR = m.Box(Mat.Metal, 121.5f, 5.7f, 8.9f, 0.3f).Unbreakable();
            var hingeR = m.Hinge(leafR, 125.9f, 5.85f).Limits(-95f, 95f).Latched();

            // Keeper's hut on stilts over the far quay wall. One small window towards the archer.
            m.Backdrop(Mat.Wood, 127.5f, 6, 128.2f, 6, 128.2f, 11, 127.5f, 11);
            m.Backdrop(Mat.Wood, 132.8f, 6, 133.5f, 6, 133.5f, 11, 132.8f, 11);
            m.Platform(Mat.Wood, 127, 134, 11.5f, 0.5f);
            m.Block(Mat.Wood, 127, 11.5f, 127.5f, 13);
            m.Prop("glass_pane", 127.25f, 13);
            m.Block(Mat.Wood, 127, 15.4f, 127.5f, 16.5f);
            m.Block(Mat.Wood, 133.5f, 11.5f, 134, 16.5f);
            m.Block(Mat.Wood, 126.5f, 16.5f, 134.5f, 17);
            m.Backdrop(Mat.Wood, 127.5f, 11.5f, 127.5f, 16.5f, 133.5f, 16.5f, 133.5f, 11.5f);
            m.Lever(131.5f, 11.5f).Does(hingeL, Verb.Release).Does(hingeR, Verb.Release);

            // Transit shed: a fuel loft just above head height, roof over the lot.
            m.Backdrop(Mat.Metal, 140, 6, 140, 16, 176, 16, 176, 6);
            m.Block(Mat.Metal, 138, 16, 178, 17);
            m.Platform(Mat.Wood, 149, 157, 9.2f, 0.4f);
            m.Prop("oil_drum", 150.5f, 9.2f);
            m.Prop("oil_drum", 151.6f, 9.2f);
            m.Prop("oil_drum", 155.4f, 9.2f);
            m.Guard("six_goon", 160, 17).Patrol(144, 172).Bark("Fog's so thick you could stand a spoon in it.");

            // The Anchor: its sign hangs from a bracket over the pavement.
            m.Backdrop(Mat.Stone, 182, 6, 182, 19, 202, 19, 202, 6);
            m.Block(Mat.Metal, 176, 15.4f, 186, 16);
            m.Hang("neon_sign", 180, 15.4f, 3.6f);
            m.Civilian("six_civilian", 193, 6).Sit().Bark("Is that the lock keeper's bridge doing that?");
            m.Civilian("six_civilian", 196.5f, 6).Sit();

            // The van, its driver, and the walkers. Marsh's men leave the gangway in single file.
            m.Prop("car", 214, 6);
            m.Guard("six_driver", 218.5f, 6).Busy().Bark("Get a move on, I'm on a meter.");
            m.Target("six_enforcer", 67, 6).March(209, 4f).Bark("Nobody stops on the bridge. Nobody.");
            m.Target("six_goon", 64.5f, 6).March(209, 4f).Bark("Was that a splash?");
            m.Target("six_goon", 62, 6).March(209, 4f);
            m.Guard("six_goon", 28, 6).Sentry().Bark("Customs? At this hour?");

            m.Prop("crate", 40, 6);
            m.Prop("crate", 41.1f, 6);
            m.Prop("crate", 40.5f, 7);
            m.Prop("barrel", 44.6f, 6);                         // with the crates, off the walkers' line
            m.Prop("crate_large", 226, 6);

            m.Coins(36, 17, 74, 15, 5);
            m.Focus(82, 14);
            m.Boost(98, 14);
            m.Coins(106, 14.5f, 122, 14.2f, 4);
            m.Focus(148, 22);
            m.Boost(160, 21);
            m.Coins(166, 19.5f, 177, 17.6f, 3);
            m.Relic(52.2f, 31.5f);

            m.Decor("crane", 60, 6, 2.4f, -2).Decor("street_lamp", 104.5f, 6, 1f, -2).Decor("street_lamp", 137, 6, 1f, -2).Decor("street_lamp", 205, 6, 1f, -2)
             .Decor("rope_coil", 70, 6).Decor("rope_coil", 92, 6).Decor("traffic_cone", 106.5f, 6).Decor("traffic_cone", 127, 6)
             .Decor("billboard", 158, 17, 1.2f, -2).Decor("pillar_box", 187, 6).Decor("dustbin", 179, 6).Decor("scooter", 200, 6, 1f, 1)
             .Decor("dustbin", 16, 20);
            m.Wildlife("pigeon", 152, 17.2f, 5).Wildlife("pigeon", 52, 30.2f, 2).Wildlife("rat", 34, 6, 2).Wildlife("alley_cat", 190, 6, 1);

            m.Optional(OptKind.EnvironmentKills, 3).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 18 — the sea fort. Three towers on legs in a gale: a breaker, a valve rack and an aerial.</summary>
        public static MissionDef DeadAir()
        {
            var m = new MissionBuilder("Dead Air", MissionType.Sabotage)
                .Summary("Marsh fixes races through a pirate radio station on an old sea fort. Breaker, valves, aerial. Off the air.")
                .Size(220, 60).Archer(10, 22).Quiver(5).Time(TimeOfDay.Night).Weather(Weather.Rain).Wind(-2, 0)
                .Brief("client", "Radio Kipper. Pop records from an old army fort in the estuary, and between records, the racing results.")
                .Brief("client", "The wrong results. Marsh's bookmakers know which horse to back by which song comes after. I want it off the air.")
                .Brief("hero", "Three towers on stilts, in a gale, in the dark.")
                .Brief("client", "Breaker in the generator tower, valves in the studio, aerial on the third. And Robin: the disc jockey is a civilian. However he sounds.")
                .Outro("client", "Storm damage. The Post Office sends its condolences.")
                .Outro("hero", "It went very quiet out there. I could hear the sea. I had not missed it.")
                .Hint("The generator has a fuel hatch underneath, the studio a skylight. High up, the gale is against you; beside the mast the air goes up.");

            m.Ground(Mat.Stone, -10, 0, 230, 0);
            m.Water(20, 0, 220, 5, -1.5f);
            m.Block(Mat.Stone, -10, 0, 20, 22);               // the old gun platform: the archer's perch

            // Weather: a headwind over the forts, and an updraught up the face of the mast tower.
            m.Wind(26, 36, 150, 60, -9, 0);
            m.Wind(151, 17, 159, 56, 0, 18);

            // Tower A, the generator room. Door at the back, fuel hatch in the floor at the front.
            m.Block(Mat.Stone, 65, 0, 66.2f, 15);
            m.Block(Mat.Stone, 76.8f, 0, 78, 15);
            m.Block(Mat.Stone, 59.5f, 15, 61.2f, 16);
            m.Block(Mat.Stone, 63.7f, 15, 80, 16);
            m.Block(Mat.Stone, 59.5f, 16, 60.1f, 26);
            m.Block(Mat.Stone, 79.4f, 18.6f, 80, 26);
            m.Block(Mat.Stone, 59, 26, 80.5f, 27);
            m.Backdrop(Mat.Stone, 60.1f, 16, 60.1f, 26, 79.4f, 26, 79.4f, 16);
            m.Prop("oil_drum", 64.6f, 16);
            m.Box(Mat.Metal, 70, 16, 2.6f, 1.6f).Static();   // the generator
            m.Lever(77, 16).Objective();
            m.Guard("six_hardhat", 70, 27).Busy().Bark("Aerial's fine. It's the weather that's wrong.");

            // Walkway A–B.
            m.RopeBridge(80, 110, 16, 7);
            m.Guard("six_goon", 95, 16).Patrol(84, 106);

            // Tower B, the studio. Window to the front, skylight over the valve rack, back door.
            m.Block(Mat.Stone, 113, 0, 114.2f, 15);
            m.Block(Mat.Stone, 125.8f, 0, 127, 15);
            m.Block(Mat.Stone, 110, 15, 130, 16);
            m.Block(Mat.Stone, 110, 16, 110.6f, 19);
            m.Prop("glass_pane", 110.3f, 19);
            m.Block(Mat.Stone, 110, 21.4f, 110.6f, 26);
            m.Block(Mat.Stone, 129.4f, 18.6f, 130, 26);
            m.Block(Mat.Stone, 109.5f, 26, 123.5f, 27);
            m.Box(Mat.Glass, 125.25f, 26, 3.5f, 1).Static().Fragile();
            m.Block(Mat.Stone, 127, 26, 130.5f, 27);
            m.Backdrop(Mat.Stone, 110.6f, 16, 110.6f, 26, 129.4f, 26, 129.4f, 16);
            m.Box(Mat.Wood, 115.5f, 16, 2.4f, 1).Static().Hp(30); // turntable desk
            m.Civilian("six_civilian", 113.2f, 16).Sit().Bark("And that was the weather. Which is, frankly, on fire.");
            m.Civilian("six_civilian", 117.7f, 16).Sit();
            m.Guard("six_enforcer", 120.5f, 16).Bark("Request line's closed.");
            m.Box(Mat.Glass, 125.5f, 16, 1.4f, 2.4f).Hp(5).Fragile().Objective();   // transmitter valves
            m.Prop("oil_drum", 128.3f, 16);

            // Walkway B–C.
            m.RopeBridge(130, 160, 16, 7);
            m.Guard("six_goon", 145, 16).Patrol(134, 156);

            // Tower C, the mast. The aerial coil sits on a platform at the very top.
            m.Block(Mat.Stone, 163, 0, 164.2f, 15);
            m.Block(Mat.Stone, 175.8f, 0, 177, 15);
            m.Block(Mat.Stone, 160, 15, 180, 16);
            m.Block(Mat.Metal, 169.4f, 16, 170.6f, 44);
            m.Block(Mat.Metal, 167.5f, 44, 172.5f, 44.6f);
            m.Box(Mat.Glass, 170, 44.6f, 1, 1.4f).Hp(5).Fragile().Objective();      // aerial tuning coil
            m.Guard("six_goon", 165, 16).Patrol(161, 168);
            m.Prop("crate", 174, 16);
            m.Prop("crate", 175.1f, 16);
            m.Prop("barrel", 178, 16);

            m.Boost(44, 30);
            m.Focus(66, 31);
            m.Coins(80, 31, 106, 31, 4);
            m.Boost(98, 31);
            m.Focus(128, 31);
            m.Coins(134, 29, 148, 26, 3);
            m.Focus(155, 28);
            m.Focus(155, 42);
            m.Coins(159, 47, 166, 46.5f, 3);
            m.Focus(62.5f, 17.5f);                         // just inside the fuel hatch: focus for the turn onto the breaker
            m.Coins(52, 12, 58, 11, 3);
            m.Relic(62.5f, 12.5f);

            m.Decor("street_lamp", 16, 22).Decor("rock_small", 4, 22).Decor("billboard", 120, 27, 0.8f, -2).Decor("dustbin", 63, 27)
             .Decor("jukebox", 122.5f, 16).Decor("bar_stool", 119, 16).Decor("rope_coil", 166.5f, 16).Decor("street_lamp", 79, 27, 0.8f, -2)
             .Decor("street_lamp", 161, 16, 0.8f, -2).Decor("rope_coil", 75, 27);
            m.Wildlife("pigeon", 170, 44.8f, 4).Wildlife("pigeon", 72, 27.2f, 3).Wildlife("rat", 6, 22, 2).Wildlife("rat", 74, 16, 1);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 19 — the multi-storey. Three getaway cars: deep in the first deck, under the roof carport, and riding the car lift.</summary>
        public static MissionDef PayAndDisplay()
        {
            var m = new MissionBuilder("Pay and Display", MissionType.Sabotage)
                .Summary("Ronnie Marsh keeps three getaway cars in his own car park. See to it that he has to take the bus.")
                .Size(250, 62).Archer(12, 33).Quiver(4).Time(TimeOfDay.Night).Weather(Weather.Rain)
                .Brief("client", "Marsh Point car park. Ronnie keeps three motors there for when he has to leave in a hurry. I'd like him to have to, and not be able.")
                .Brief("client", "One at the back of the first deck. One on the roof under the guv'nor's carport. One going up and down in the car lift like a yo-yo.")
                .Brief("hero", "They burst when shot.")
                .Brief("client", "They're full of petrol, sunshine. Mind the courting couple on the second deck. They've nowhere else to go, poor things.")
                .Outro("client", "Three cars in one night. Joyriders. Very joyful ones.")
                .Outro("hero", "Tomorrow he will have nowhere to run to. I expect he'll make a speech about it.")
                .Hint("Each deck is a long, flat corridor. The lift stops beside two of the cars, and a car that goes up takes its neighbours with it.");

            m.Ground(Mat.Stone, -10, 5, 260, 5);
            m.Block(Mat.Stone, -10, 5, 22, 33);               // office block across the road

            // Decks: first (13), second (21), third (29), roof (37). Open sides, low parapets.
            float[] deck = { 13, 21, 29, 37 };
            foreach (float y in deck)
            {
                m.Block(Mat.Stone, 64, y - 0.8f, 200, y);
                m.Block(Mat.Stone, 64, y, 64.8f, y + 1.1f);
            }
            m.Block(Mat.Stone, 64, 5, 64.8f, 6.1f);
            foreach (float x in new float[] { 100, 140, 180 })
                m.Backdrop(Mat.Stone, x, 5, x + 0.9f, 5, x + 0.9f, 36.2f, x, 36.2f);
            m.Backdrop(Mat.Stone, 150, 5, 175, 12.2f, 175, 13, 150, 5.8f);
            m.Backdrop(Mat.Stone, 150, 13, 175, 20.2f, 175, 21, 150, 13.8f);
            m.Backdrop(Mat.Stone, 150, 21, 175, 28.2f, 175, 29, 150, 21.8f);
            m.Backdrop(Mat.Stone, 150, 29, 175, 36.2f, 175, 37, 150, 29.8f);

            // The car lift: a shaft open at the top, a door at every deck, a car on the platform.
            float[] storeyTop = { 12.2f, 20.2f, 28.2f, 36.2f };
            float[] storeyFloor = { 5, 13, 21, 29 };
            for (int i = 0; i < 4; i++) m.Block(Mat.Stone, 199.5f, storeyFloor[i] + 4.2f, 200, storeyTop[i]);
            m.Block(Mat.Stone, 207, 5, 208, 41);
            var lift = m.Box(Mat.Metal, 203.5f, 5, 6.4f, 0.4f).Path(3.5f, LoopMode.PingPong, 203.5f, 37.2f).Dwell(2.5f);
            m.Prop("car", 203.5f, 5.4f).On(lift).Objective();

            // Car A at the back of the first deck, beside the lift door.
            m.Prop("car", 197.4f, 13).Objective();
            m.Guard("six_goon", 168, 13).Patrol(150, 186).Bark("Nobody parks here. That's the point of here.");

            // Second deck: the couple and somebody else's car. Do not shoot somebody else's car.
            m.Prop("car", 118, 21);
            m.Civilian("six_civilian", 122, 21).Bark("Did you hear something?");
            m.Civilian("six_civilian", 123.2f, 21).Bark("Only my heart.");
            m.Guard("six_goon", 96, 29).Patrol(80, 128);

            // Roof: the guv'nor's carport and its minder.
            m.Block(Mat.Stone, 186, 41.5f, 200, 42.3f);
            m.Backdrop(Mat.Stone, 186, 37, 186.6f, 37, 186.6f, 41.5f, 186, 41.5f);
            m.Prop("car", 197.4f, 37).Objective();
            m.Guard("six_enforcer", 190, 37).Sentry().Bark("He said wash it. I've washed it twice.");
            m.Wind(60, 40, 200, 60, 7, 0);                    // the wind off the river, over the roof

            // Ground floor: the attendant's kiosk and the firm's driver, waiting for the lift.
            m.Backdrop(Mat.Wood, 68, 5, 68, 8.4f, 74, 8.4f, 74, 5);
            m.Civilian("six_civilian", 71, 5).Sit().Bark("No change given.");
            m.Guard("six_driver", 193, 5).Busy();
            m.Prop("oil_drum", 186, 5);
            m.Stack("crate", 110, 5, 2);

            m.Coins(30, 30, 58, 17, 5);
            m.Focus(66, 16.5f);
            m.Coins(76, 16.5f, 120, 16.5f, 5);
            m.Focus(112, 17);
            m.Boost(128, 16.5f);
            m.Coins(134, 16.5f, 188, 15.5f, 6);
            m.Focus(160, 17.5f);
            m.Boost(48, 46);
            m.Focus(96, 50);
            m.Coins(110, 49, 170, 45, 5);
            m.Focus(178, 43.5f);
            m.Coins(181, 40, 190, 39.4f, 3);
            m.Focus(203.5f, 50);
            m.Relic(226, 8);

            m.Decor("billboard", 132, 37, 1.4f, -2).Decor("street_lamp", 18, 33).Decor("street_lamp", 150, 37, 1f, -2).Decor("street_lamp", 44, 5, 1f, -2)
             .Decor("traffic_cone", 84, 13).Decor("traffic_cone", 86, 13).Decor("scooter", 90, 5).Decor("pillar_box", 40, 5)
             .Decor("dustbin", 214, 5).Decor("dustbin", 215.2f, 5).Decor("traffic_cone", 160, 29).Decor("dustbin", 4, 33);
            m.Wildlife("pigeon", 132, 37.2f, 5).Wildlife("pigeon", 8, 33, 2).Wildlife("rat", 220, 5, 2).Wildlife("alley_cat", 230, 5, 1);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>
        /// Mission 20 — Ronnie Marsh. The penthouse club on top of Marsh Point: a mirror ball, the
        /// ledger safe, a dance floor wired to the mains and a girder on the tower crane over the
        /// skylight. Phases drop the steel shutters over the glass front, then set fire to the bar.
        /// </summary>
        public static MissionDef ClosingTheBooks()
        {
            var m = new MissionBuilder("Closing the Books", MissionType.Boss)
                .Summary("Ronnie 'The Ledger' Marsh, in the penthouse club on top of his own tower. No cars, no paper, no exits.")
                .Size(240, 72).Archer(12, 40).Quiver(6).Time(TimeOfDay.Night).Weather(Weather.Rain)
                .Brief("client", "That's the lot, Robin. No books, no cars, no radio. Ronnie's in the penthouse club on Marsh Point, with the shutters up and the bar open.")
                .Brief("RONNIE", "I know you're out there, sunshine. I've got your name written down. In pencil, for now.")
                .Brief("hero", "He wears the same vest as his doormen. What's in the room?")
                .Brief("client", "A mirror ball. His ledger safe on the hoist. A dance floor he had wired to the mains for the lights. And a crane outside the skylight, because he never pays a builder to leave.")
                .Outro("client", "Ronnie Marsh. Natural causes. Everything in that club was trying to kill him; I'm calling that natural.")
                .Outro("hero", "He kept his accounts very neatly. Somebody else can read them.")
                .Hint("His head is not armoured. The floor lever is in the DJ booth. When the front shutters close, come in through the skylight or round the back.");
            m.BossName("Ronnie 'The Ledger' Marsh");

            m.Ground(Mat.Stone, -10, 0, 250, 0);
            m.Block(Mat.Stone, -10, 0, 26, 40);               // the office block next door
            m.Block(Mat.Stone, 70, 0, 250, 30);               // Marsh Point, the floors he rents out

            // The club: glass front, ceiling with a skylight over the dance floor, a service door at the back.
            for (int i = 0; i < 4; i++) m.Prop("glass_pane", 70.3f, 30 + i * 2.4f);
            m.Block(Mat.Stone, 70, 39.6f, 70.6f, 44);
            m.Block(Mat.Stone, 70, 44, 116, 45);
            m.Box(Mat.Glass, 120, 44, 8, 1).Static().Fragile();
            m.Block(Mat.Stone, 124, 44, 220, 45);
            m.Block(Mat.Stone, 219, 33.6f, 220, 44);
            m.Block(Mat.Stone, 70, 45, 70.6f, 46.2f);         // roof parapet
            m.Backdrop(Mat.Stone, 70.6f, 30, 70.6f, 44, 219, 44, 219, 30);

            // Steel shutters, wound up above the glass until Ronnie wants them.
            m.Block(Mat.Metal, 68.4f, 55.4f, 70.6f, 56.2f);
            var shutter = m.Box(Mat.Metal, 69.3f, 45.5f, 0.6f, 9.6f).Unbreakable().Path(5f, LoopMode.Once, 69.3f, 34.8f).Stopped();

            // The bar: Marsh's own barman, a shelf of spirits, a fire waiting to happen.
            var counter = m.Box(Mat.Wood, 80, 30, 6, 1.2f).Static().Hp(40).Flammable();
            m.Platform(Mat.Wood, 77, 83, 34.5f, 0.3f);
            var shelf = m.Prop("bar_shelf", 80, 34.5f).Static();
            var barFire = m.Fire(72, 30, 90, 33.5f).Off();
            m.Guard("six_goon", 75, 30).Busy().Bark("Last orders. For you, anyway.");
            m.Hang("neon_sign", 89, 44, 1);

            // The dance floor, the mirror ball, the safe on the hoist.
            var floor = m.Electric(96, 30, 126, 30.6f).Off();
            m.Hang("disco_ball", 106, 44, 2.5f);
            m.Hang("safe", 134, 44, 2);
            m.Prop("speaker_stack", 93, 30);
            m.Prop("speaker_stack", 147, 30);

            // The DJ booth on the mezzanine, with the floor switch. It throws the mains for a moment.
            m.Platform(Mat.Metal, 150, 166, 36, 0.5f);
            m.Lever(163, 36).Does(floor, Verb.Enable).Does(floor, Verb.Disable, 1.5f);
            m.Guard("six_enforcer", 156, 36).Bark("Requests are a pound. For you, three.");
            m.Box(Mat.Wood, 158, 30, 3, 1).Static().Hp(30).Flammable();
            m.Guard("six_goon", 154, 30).Sit();
            m.Civilian("six_civilian", 170, 30).Busy().Bark("We're the band. We're only the band.");
            m.Civilian("six_civilian", 173, 30).Busy();

            // His office: desk, minder, and a dog called Princess, the third of the name.
            m.Block(Mat.Stone, 180, 36, 181, 44);
            m.Box(Mat.Wood, 196, 30, 3.2f, 1.1f).Static().Hp(30).Flammable();
            m.Guard("six_goon", 190, 30).Patrol(184, 212);
            var princess = m.Guard("six_dog", 206, 30).Sleep();

            // On the roof: the tower crane he never sent back, with a girder over the skylight.
            m.Backdrop(Mat.Metal, 205, 45, 207, 45, 207, 66, 205, 66);
            m.Block(Mat.Metal, 100, 66, 212, 67);
            m.Block(Mat.Metal, 202, 61, 210, 66);             // crane cab
            m.Hang("girder", 120, 66, 10);
            m.Guard("six_hardhat", 170, 45).Patrol(150, 196).Bark("Overtime's double after midnight. Arrows are extra.");

            m.Boss("six_boss", 112, 30).Patrol(102, 140)
                .Bark("Nobody audits me, sunshine.")
                .Phase(0.7f, "Shutters. Nobody leaves till I've had my say.",
                    Act.Do(shutter, Verb.Start))
                .Phase(0.4f, "Torch the bar. It's insured. Princess! Walkies!",
                    Act.Do(barFire, Verb.Enable), Act.Do(shelf, Verb.Ignite), Act.Do(counter, Verb.Ignite), Act.Do(princess, Verb.Alert));

            m.Prop("oil_drum", 230, 30);
            m.Prop("crate", 233, 30);
            m.Prop("crate", 234.1f, 30);

            m.Coins(30, 41, 64, 37.5f, 5);
            m.Focus(58, 38);
            m.Boost(76, 37.5f);
            m.Coins(84, 38.5f, 96, 37.5f, 3);
            m.Boost(44, 52);
            m.Focus(86, 56);
            m.Coins(98, 58, 114, 58, 4);
            m.Focus(120, 50);
            m.Boost(196, 54);
            m.Focus(226, 40);
            m.Coins(214, 36, 226, 33, 3);
            m.Relic(101, 69);

            m.Decor("crane", 206, 45, 2.4f, -2).Decor("billboard", 150, 45, 1.4f, -2).Decor("street_lamp", 20, 40).Decor("jukebox", 88, 30)
             .Decor("bar_stool", 73, 30).Decor("bar_stool", 84.5f, 30).Decor("palm_pot", 95, 30).Decor("palm_pot", 145, 30)
             .Decor("bar_stool", 157, 36).Decor("palm_pot", 186, 30).Decor("dustbin", 236, 30).Decor("billboard", 40, 0, 2f, -2);
            m.Wildlife("pigeon", 150, 67.2f, 5).Wildlife("pigeon", 6, 40, 2).Wildlife("rat", 214, 30, 2).Wildlife("alley_cat", 238, 30, 1);

            m.Optional(OptKind.Headshots, 1).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }
    }
}
