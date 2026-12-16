using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Sixties missions 13–19: the long ones. Rooftops in a crosswind, a recording studio, a casino,
    /// the tower-block site, a wharf at dusk, the forgers' warehouse and Marsh's car park. Long
    /// flights are laid with Boost and Focus pickups; anything that needs a killing blow at range
    /// either has one on the way in or can be done by cutting, dropping or switching instead.
    /// </summary>
    public static class SixtiesHeights
    {
        /// <summary>Mission 13 — four rooftops. A headwind at roof level, a tailwind above it, updraughts in the alleys.</summary>
        public static MissionDef UpOnTheTiles()
        {
            var m = new MissionBuilder("Up on the Tiles", MissionType.Assassination)
                .Summary("Three of Marsh's men are spread over four rooftops and a fire escape. The wind is against you. Mostly.")
                .Size(250, 72).Archer(14, 30).Quiver(4).Time(TimeOfDay.Night).Weather(Weather.Rain).Wind(-2, 0)
                .Brief("client", "Marsh keeps his paperwork in the air. Look-out by the pigeon loft, minder on the fire escape, bookkeeper in the glasshouse at the far end.")
                .Brief("hero", "That is the better part of two hundred yards. Into the wind.")
                .Brief("client", "It blows the other way higher up. So the pigeon men tell me.")
                .Brief("hero", "Then I shall take advice from the pigeons.")
                .Outro("client", "Slipped on wet slates, all three. Shocking weather.")
                .Outro("hero", "The pigeons were right. I do not intend to make a habit of saying so.")
                .Hint("Down among the chimneys the wind is in your face. Above the rooftops it is at your back, and the alleys blow upwards.");

            m.Ground(Mat.Stone, -10, 2, 260, 2);
            m.Block(Mat.Stone, -10, 2, 30, 30);
            m.Block(Mat.Stone, 44, 2, 92, 24);
            m.Block(Mat.Stone, 106, 2, 160, 36);
            m.Block(Mat.Stone, 176, 2, 260, 22);
            m.Block(Mat.Stone, 2, 30, 4, 34);

            m.Wind(30, 2, 44, 46, 0, 10);                     // alley updraught
            m.Wind(92, 2, 99, 40, 0, -8);                     // the fire-escape alley pulls down
            m.Wind(160, 2, 176, 48, 0, 10);
            m.Wind(30, 48, 250, 72, 9, 0);                    // the high road

            // Roof two: pigeon loft, look-out in its lee, a chimney. He stands four metres clear of
            // the loft: hidden from a flat shot, but a lob over the loft can be steered down onto him.
            m.Block(Mat.Wood, 62, 24, 68, 28);
            m.Target("six_goon", 72f, 24).Bark("Nobody comes up here but the birds.");
            m.Block(Mat.Stone, 84, 24, 86, 29);
            m.Prop("crate", 76, 24);
            m.Prop("barrel", 78, 24);

            // Fire escape on the tall block, a safe on the roof davit above the lower landing.
            m.Platform(Mat.Metal, 99, 106, 16, 0.5f);
            m.Platform(Mat.Metal, 99, 106, 22, 0.5f);
            m.Block(Mat.Metal, 99, 36.5f, 108, 37.1f);
            m.Prop("ladder", 104.9f, 16);
            m.Prop("ladder", 104.9f, 19);
            m.Hang("safe", 102.5f, 36.5f, 6.5f);
            m.Target("six_enforcer", 102.5f, 22).Bark("Lovely night for it.");

            // Roof three: a sign gantry and two men who are not on the list.
            m.Block(Mat.Stone, 150, 36, 152, 41);
            m.Block(Mat.Metal, 126, 45, 144, 45.6f);
            m.Block(Mat.Metal, 143.4f, 36, 144, 45);
            m.Hang("neon_sign", 134, 45, 5);
            m.Guard("six_goon", 134, 36);
            m.Guard("six_goon", 138, 36).Patrol(129, 142);
            m.Stack("crate", 120, 36, 2);

            // Roof four: the glasshouse.
            m.Prop("glass_pane", 196.1f, 22);
            m.Prop("glass_pane", 211.9f, 22);
            m.Platform(Mat.Metal, 196, 202.7f, 25, 0.4f);
            m.Platform(Mat.Metal, 205.3f, 212, 25, 0.4f);
            m.Prop("glass_pane", 204, 23.6f).Rot(90);
            m.Target("six_driver", 204, 22).Sit().Bark("Carry the one...");
            m.Box(Mat.Wood, 206.6f, 22, 2, 1).Static().Hp(20).Flammable();
            m.Prop("oil_drum", 201.5f, 22);
            m.Guard("six_goon", 186, 22).Patrol(180, 193);
            m.Guard("six_enforcer", 220, 22);
            m.Stack("crate", 228, 22, 2);
            m.Prop("barrel", 230, 22);

            m.Coins(20, 36, 30, 40, 3);
            m.Coins(34, 44, 42, 50, 3);
            m.Boost(56, 52);
            m.Coins(66, 53, 90, 53, 4);
            m.Focus(100, 54);
            m.Coins(110, 53, 130, 53, 4);
            m.Boost(140, 54);
            m.Focus(168, 44);
            m.Coins(176, 40, 196, 30, 5);
            m.Focus(90, 32);
            m.Relic(96, 6);

            m.Decor("billboard", 52, 24, 1.2f, -2).Decor("billboard", 240, 22, 1.2f, -2).Decor("dustbin", 20, 30).Decor("rope_coil", 110, 36)
             .Decor("palm_pot", 209.5f, 22).Decor("bar_stool", 200, 22).Decor("street_lamp", 37, 2).Decor("street_lamp", 168, 2)
             .Decor("dustbin", 95, 2).Decor("pillar_box", 40, 2).Decor("crane", 236, 22, 2f, -2);
            m.Wildlife("pigeon", 65, 28.3f, 6).Wildlife("pigeon", 135, 46, 4).Wildlife("pigeon", 3, 34.2f, 2).Wildlife("alley_cat", 85, 29, 1).Wildlife("rat", 170, 2, 2);

            m.Optional(OptKind.Distance, 180).Optional(OptKind.EnvironmentKills, 2);
            return m.Build();
        }

        /// <summary>Mission 14 — the recording studio. Three master tapes: one behind glass, one on a trapdoor, one under a record press.</summary>
        public static MissionDef DifficultSecondAlbum()
        {
            var m = new MissionBuilder("Difficult Second Album", MissionType.Sabotage)
                .Summary("Marsh launders money through a record label. The masters for its next three singles are in the building.")
                .Size(210, 40).Archer(8, 5).Quiver(4).Time(TimeOfDay.Interior)
                .Brief("client", "Kipper Records. Every week the firm's money goes in dirty and comes out as royalties. No tapes, no royalties.")
                .Brief("client", "One master in the control room, one in the library upstairs, one under the press out the back.")
                .Brief("hero", "I have heard the group through the wall. I will be doing this one for nothing.")
                .Brief("client", "That's the spirit. Mind the musicians, Robin. Being dreadful isn't an offence. I checked.")
                .Outro("hero", "The tapes are gone. The band, I regret to say, remember how it goes.")
                .Outro("client", "Fire in the tape store. Tragic loss to music.")
                .Hint("Tape snaps at a touch. The library reel sits on a hatch with a lever below it; the press only opens for a moment.");

            m.Ground(Mat.Stone, -10, 5, 220, 5);
            m.Ceiling(Mat.Stone, -10, 28, 220, 28);
            m.Block(Mat.Stone, 26, 10, 27, 28);               // loading-bay wall, door below
            // Upper floor (the library) over the live room and control room; open gallery edge at 150.
            m.Block(Mat.Stone, 27, 17, 68, 18);
            m.Block(Mat.Stone, 72, 17, 96, 18);
            m.Block(Mat.Stone, 100, 17, 150, 18);
            m.Block(Mat.Stone, 205, 5, 220, 28);

            // Live room: the band, their speakers, and a pillar with the echo-chamber hatch lever on it.
            m.Prop("speaker_stack", 42, 5);
            m.Prop("speaker_stack", 66, 5);
            m.Civilian("six_civilian", 48, 5).Busy();
            m.Civilian("six_civilian", 54, 5).Busy().Bark("From the top. With feeling this time.");
            m.Civilian("six_civilian", 60, 5).Busy();
            m.Block(Mat.Stone, 84, 5, 85, 11);
            var hatch = m.Trapdoor(68, 72, 18);
            m.Lever(84.5f, 11).Does(hatch, Verb.Release);

            // Library: reel B sits on the hatch.
            m.Box(Mat.Cloth, 70, 18, 1.2f, 0.8f).Hp(5).Fragile().Flammable().Objective();
            m.Guard("six_goon", 82, 18).Patrol(75, 94);
            m.Stack("crate", 40, 18, 3);
            m.Stack("crate", 41.1f, 18, 2);
            m.Stack("crate", 56, 18, 2);
            m.Stack("crate", 120, 18, 3);
            m.Prop("barrel", 122, 18);
            m.Stack("crate", 140, 18, 2);

            // Control room on a raised floor behind double glass. Reel A is on the desk.
            m.Block(Mat.Stone, 104, 5, 150, 7);
            m.Block(Mat.Stone, 104, 9.4f, 105.4f, 17);
            m.Block(Mat.Stone, 131, 10, 132, 17);
            m.Prop("glass_pane", 104.3f, 7);
            m.Prop("glass_pane", 105.1f, 7);
            m.Box(Mat.Metal, 111.5f, 7, 1, 1.3f).Explosive(3.5f).Hp(8);   // valve amplifier, running hot
            m.Box(Mat.Wood, 114.2f, 7, 4, 1).Static().Hp(40);
            m.Box(Mat.Cloth, 114.2f, 8, 1.2f, 0.8f).Hp(5).Fragile().Flammable().Objective();
            m.Civilian("six_civilian", 118.6f, 7).Sit().Bark("Bit more treble on the tambourine.");
            m.Guard("six_enforcer", 127, 7);
            m.Hang("neon_sign", 127, 17, 3.5f);
            m.Lever(148.5f, 7).Does("press", Verb.Toggle).Repeatable();

            // Pressing room: the stamper for the third single lies on the press bed, under the head.
            m.Block(Mat.Metal, 170, 5, 176, 6.2f);
            m.Block(Mat.Metal, 169.4f, 6.2f, 170, 9);
            m.Block(Mat.Metal, 176, 6.2f, 176.6f, 9);
            m.Box(Mat.Cloth, 173, 6.2f, 1.2f, 0.5f).Hp(5).Fragile().Objective();
            m.Box(Mat.Metal, 173, 7.2f, 5, 2).Id("press").Path(5, LoopMode.PingPong, 173, 14.2f).Dwell(0.8f);
            m.Guard("six_goon", 160, 5).Patrol(154, 166);
            m.Guard("six_hardhat", 183, 5).Busy();
            m.Pyramid("crate", 194, 5, 3);
            m.Stack("crate", 200, 5, 2);
            m.Prop("barrel", 188, 5);

            m.Prop("crate", 16, 5);
            m.Prop("crate", 17.1f, 5);
            m.Prop("barrel", 20, 5);

            m.Coins(30, 8, 40, 9, 3);
            m.Coins(72, 9.5f, 82, 11.3f, 3);
            m.Focus(98, 16.2f);
            m.Boost(96, 8.4f);
            m.Coins(92, 20, 78, 21, 3);
            m.Focus(138, 12);
            m.Coins(152, 12, 164, 12, 4);
            m.Focus(150, 22);
            m.Relic(31, 20);

            m.Decor("jukebox", 30, 5).Decor("bar_stool", 51, 5).Decor("bar_stool", 121, 7).Decor("palm_pot", 90, 5)
             .Decor("billboard", 76, 9, 0.8f, -2).Decor("billboard", 136, 20, 0.8f, -2).Decor("dustbin", 12, 5).Decor("rope_coil", 180, 5)
             .Decor("palm_pot", 146, 7).Decor("jukebox", 108, 18).Decor("dustbin", 203, 5);
            m.Wildlife("rat", 196, 5, 2).Wildlife("alley_cat", 18, 6, 1).Wildlife("pigeon", 6, 5, 2);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 15 — the casino. A croupier used as cover, a cashier locked in her own cage, a safe halfway through the ceiling.</summary>
        public static MissionDef BreakingEven()
        {
            var m = new MissionBuilder("Breaking Even", MissionType.Rescue)
                .Summary("Marsh's men are emptying the Golden Guinea. The cashier is locked in her own cage; a croupier is their cover.")
                .Size(230, 46).Archer(8, 5).Quiver(5).Time(TimeOfDay.Interior)
                .Brief("client", "The Golden Guinea, Mayfair. Marsh has decided to buy it. With the owner's own money, tonight, at gunpoint.")
                .Brief("client", "Cashier's locked in her own cage upstairs. Croupier's on the floor with a gun in his ear. The cage release is in the manager's office.")
                .Brief("hero", "The man with the gun is standing in front of the man without one.")
                .Brief("client", "Then don't shoot through him, Robin. I've seen what your arrows do to a queue.")
                .Outro("hero", "Both alive. The house, I am told, always wins. Tonight it broke even.")
                .Outro("client", "A safe fell through a ceiling. I'm calling it woodworm.")
                .Hint("A level arrow passes through the gunman into the croupier. Come down on him instead. Upstairs, two ropes hang in one line.");

            m.Ground(Mat.Stone, -10, 5, 240, 5);
            m.Ceiling(Mat.Stone, -10, 27, 240, 27);
            m.Block(Mat.Stone, 24, 10, 25, 27);               // entrance wall, door below
            // Upper floor: atrium at the entrance, the hoist hole, the lift shaft.
            m.Block(Mat.Stone, 40, 15, 92, 16);
            m.Block(Mat.Stone, 98, 15, 132, 16);
            m.Block(Mat.Stone, 138, 15, 240, 16);
            m.Block(Mat.Stone, 59, 21, 60, 27);               // gallery partition, hanging from the ceiling
            m.Block(Mat.Stone, 110, 19.5f, 111, 22);          // counting room wall: door below, window above
            m.Block(Mat.Stone, 110, 24.4f, 111, 27);
            m.Prop("glass_pane", 110.5f, 22);
            m.Block(Mat.Stone, 210, 5, 240, 27);

            // Gaming floor.
            m.Box(Mat.Metal, 31, 5, 1, 2).Static();
            m.Box(Mat.Metal, 32.4f, 5, 1, 2).Static();
            m.Box(Mat.Wood, 48, 5, 4, 1).Static().Hp(40);
            m.Box(Mat.Wood, 78, 5, 4, 1).Static().Hp(40);
            m.Civilian("six_civilian", 44.8f, 5).Sit();
            m.Civilian("six_civilian", 51.4f, 5).Sit();
            m.Civilian("six_civilian", 82, 5).Sit();
            m.Target("six_goon", 62, 5).Bark("Nobody move. Especially you.");
            m.Hostage("six_civilian", 65.6f, 5).Bark("No more bets, please.");

            // The safe, on its way out through the floor, and the man waiting for it.
            m.Hang("safe", 95, 27, 6);
            m.Target("six_enforcer", 95, 5).Bark("Steady. Steady. That's my foot's favourite spot.");

            // The cash lift and the man riding it, under the shaft's counterweight.
            m.Block(Mat.Stone, 131, 8.5f, 132, 15);
            m.Block(Mat.Stone, 138, 5, 139, 15);
            var lift = m.Box(Mat.Metal, 135, 5, 5.6f, 0.4f).Path(4, LoopMode.PingPong, 135, 16.2f).Dwell(2f);
            m.Target("six_driver", 135, 5.4f).On(lift).Bark("Going up. Going down. Make your mind up.");
            m.Hang("weight", 135, 27, 4);

            // Upstairs: the cashier's cage and the manager's office behind glass.
            m.Guard("six_goon", 150, 16).Patrol(144, 160);
            var cashier = m.Prop("cage", 170, 16);
            m.Captive("six_civilian", cashier).Bark("We close at two. It's gone two.");
            m.Guard("six_enforcer", 180, 16);
            m.Block(Mat.Stone, 189.5f, 18.4f, 190.5f, 27);
            m.Prop("glass_pane", 190, 16);
            m.Lever(200, 16).Does(cashier, Verb.Release);
            m.Prop("safe", 205, 16);
            m.Stack("crate", 120, 16, 2);
            m.Prop("sack", 122, 16);
            m.Prop("sack", 123.1f, 16);

            // Back of house, ground floor.
            m.Box(Mat.Wood, 152, 5, 4, 1).Static().Hp(40);
            m.Civilian("six_civilian", 156, 5).Sit();
            m.Guard("six_goon", 168, 5).Patrol(161, 178);
            m.Box(Mat.Wood, 192, 5, 8, 1.3f).Static().Hp(60);
            m.Platform(Mat.Wood, 198, 204, 9, 0.4f);
            m.Prop("bar_shelf", 201, 9);

            m.Coins(27, 9, 34, 13, 3);
            m.Focus(36, 14.5f);
            m.Boost(48, 19.5f);
            m.Coins(64, 19.5f, 88, 22.5f, 5);
            m.Focus(86, 23.4f);
            m.Focus(122, 23.4f);
            m.Boost(146, 23);
            m.Coins(154, 22, 184, 18, 5);
            m.Boost(110, 8.4f);
            m.Coins(100, 8.4f, 124, 7.6f, 4);
            m.Relic(62, 25);

            m.Decor("palm_pot", 28, 5).Decor("palm_pot", 39, 5).Decor("bar_stool", 46, 5).Decor("bar_stool", 76, 5)
             .Decor("jukebox", 88, 5).Decor("bar_stool", 190, 5, 1f, 1).Decor("bar_stool", 194, 5, 1f, 1).Decor("palm_pot", 166, 16)
             .Decor("billboard", 14, 9, 0.8f, -2).Decor("palm_pot", 208, 5).Decor("jukebox", 142, 5);
            m.Wildlife("rat", 206, 5, 2).Wildlife("alley_cat", 4, 5, 1);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 16 — the tower-block site. A wrecking ball on a chain tied back with rope, a hopper on the crane, a generator indoors.</summary>
        public static MissionDef StreetsInTheSky()
        {
            var m = new MissionBuilder("Streets in the Sky", MissionType.Siege)
                .Summary("Marsh Point is half built and wholly crooked. Three things on site keep the money moving. Remove them.")
                .Size(230, 80).Archer(12, 28).Quiver(5).Time(TimeOfDay.Dawn).Weather(Weather.Fog)
                .Brief("client", "Marsh Point again. The council paid for a tower. Marsh built a third of one and kept the change.")
                .Brief("client", "Site office at the bottom, sales office on the top deck, and a generator on the first floor that runs the lot. I'd like a pause in construction.")
                .Brief("hero", "There is a very large iron ball on a chain. Somebody has tied it back with string.")
                .Brief("client", "Demolition contractor. Also Marsh. He does like to keep it in the family.")
                .Outro("hero", "The ball did most of it. I merely gave it permission.")
                .Outro("client", "High winds. In fog. Don't write that down. I'll write that down.")
                .Hint("The chain will not cut; the tie-back will. The hopper's rope is high above the top deck. The generator hides behind a shield.");

            m.Ground(Mat.Dirt, -10, 5, 240, 5);
            m.Block(Mat.Stone, -10, 5, 22, 28);               // the old tenement: the archer's roof
            m.Block(Mat.Wood, 44, 5, 45, 24);                 // hoarding

            // Demolition crane: boom leaning in from the right, ball drawn back and tied to a ground anchor.
            m.Solid(Mat.Metal, 99, 5, 101, 5, 85, 41, 83, 41);
            var ball = m.Prop("wrecking_ball", 63.2f, 12.9f).Dynamic();
            m.Rope(null, 84, 40.5f, ball, 63.2f, 15.3f).Chain();
            m.Rope(null, 50, 6, ball, 63.2f, 15.3f);
            m.Box(Mat.Wood, 83.5f, 5, 6, 3).Static().Hp(60).Flammable().Objective();   // site office
            m.Fire(56.8f, 5, 58.2f, 6.6f);                    // night watchman's brazier

            // The tower: three slabs, core wall at the back, a stair hole in the second floor.
            m.Platform(Mat.Stone, 120, 180, 16, 1f);
            m.Platform(Mat.Stone, 120, 162, 27, 1f);
            m.Platform(Mat.Stone, 168, 180, 27, 1f);
            m.Platform(Mat.Stone, 120, 180, 38, 1f);
            m.Block(Mat.Stone, 178, 5, 180, 38);

            // Site hoist on the open face, with a screen panel and a passenger.
            var hoist = m.Box(Mat.Metal, 116.5f, 5, 5, 0.4f).Path(5, LoopMode.PingPong, 116.5f, 38.2f).Dwell(1.5f);
            m.Box(Mat.Metal, 114.3f, 5.4f, 0.4f, 3).On(hoist);
            m.Guard("six_hardhat", 117, 5.4f).On(hoist);

            // First floor: the generator behind a man with a shield.
            m.Box(Mat.Metal, 165, 16, 2, 1.4f).Hp(10).Explosive(4.5f).Objective();
            m.Guard("six_enforcer", 161, 16).Sentry().Shield().Bark("Nothing to see. Move along the sky.");
            m.Stack("sack", 140, 16, 3);
            m.Stack("sack", 141.1f, 16, 2);
            m.Prop("barrel", 172, 16);
            m.Guard("six_goon", 146, 27).Patrol(130, 158);
            m.Stack("crate", 136, 27, 2);
            m.Prop("girder", 150, 27);

            // Top deck: the sales office under the tower crane's hopper; a welder's flame nearby.
            m.Block(Mat.Metal, 126, 58, 190, 59);
            m.Block(Mat.Metal, 184, 5, 186, 58);
            m.Box(Mat.Wood, 150, 38, 4, 2.6f).Static().Hp(50).Flammable().Objective();
            m.Hang("cement_hopper", 150, 58, 9);
            m.Fire(141, 38, 142.4f, 39.8f);
            m.Guard("six_goon", 157, 38).Busy();
            m.Prop("girder", 168, 38);
            m.Prop("girder", 168, 38.4f);

            m.Prop("crate_large", 106, 5);
            m.Stack("crate", 108, 5, 2);
            m.Prop("girder", 196, 5);
            m.Prop("oil_drum", 200, 5);
            m.Prop("cement_hopper", 208, 5);

            m.Coins(24, 30, 40, 28, 4);
            m.Coins(47, 22, 56, 14, 4);
            m.Boost(60, 36);
            m.Focus(90, 46);
            m.Boost(112, 52);
            m.Coins(120, 54, 144, 54, 5);
            m.Focus(132, 46);
            m.Boost(112, 22);
            m.Coins(124, 21, 150, 20, 5);
            m.Focus(165, 32);
            m.Relic(175, 29);

            m.Decor("crane", 204, 5, 3f, -2).Decor("billboard", 44.5f, 24, 1.2f, -2).Decor("traffic_cone", 48, 5).Decor("traffic_cone", 76, 5)
             .Decor("dustbin", 90, 5).Decor("rope_coil", 51, 5).Decor("rock_small", 70, 5).Decor("rope_coil", 126, 38)
             .Decor("dustbin", 4, 28).Decor("bush", 222, 5).Decor("traffic_cone", 122, 16);
            m.Wildlife("pigeon", 150, 59.3f, 5).Wildlife("pigeon", 8, 28, 3).Wildlife("rat", 107, 5, 2).Wildlife("alley_cat", 16, 28, 1);

            m.Optional(OptKind.CutRopes, 2).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }
    }
}
