using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Sixties missions 6–12: the firm's businesses. Two mechanics at a time and things that move —
    /// a getaway car, a building site, the club itself, a convoy, the dog track, a dock crane and
    /// a tunnel under a bank. Mission 6 is the showcase for the Cold Snap arrows unlocked after 5.
    /// </summary>
    public static class SixtiesFirm
    {
        /// <summary>Mission 6 — a fast car worth freezing and a burning doorway worth quenching. Neither is compulsory.</summary>
        public static MissionDef RunningHot()
        {
            var m = new MissionBuilder("Running Hot", MissionType.Rescue)
                .Summary("Marsh's torch crew has a witness in a burning lock-up and a driver who will not sit still.")
                .Size(170, 48).Archer(10, 5).Quiver(4).Time(TimeOfDay.Dusk)
                .Brief("client", "Tanner's Mews. Marsh's torch crew is burning out a lock-up, and my only witness is tied to a chair at the back of it.")
                .Brief("client", "Their driver is doing lengths of the mews to keep the engine warm. He stops at each end. Briefly.")
                .Brief("hero", "The door is on fire. The floor, I take it, is next.")
                .Brief("client", "Soaked in paraffin. So use the window. Or that box I sent round from the cold-store raid. 'Arrows, frozen, assorted.'")
                .Outro("hero", "The witness is singed, but talking. The driver stopped in the end.")
                .Outro("client", "Faulty heater. And an engine fell on a man. Separate incidents.")
                .Hint("An arrow through the burning door comes out alight, and the floor is soaked. The window is cleaner. Cold is cleaner still.");

            m.Ground(Mat.Stone, -10, 5, 180, 5);

            // The getaway car shuttles the mews. Far end is under the garage's engine hoist.
            var car = m.Prop("car", 50, 5).Path(12, LoopMode.PingPong, 90, 5.7f).Dwell(1.2f);
            m.Target("six_driver", 50, 6.4f).On(car).Bark("Come on, come on, come on.");
            m.Block(Mat.Metal, 84, 15, 100, 15.8f);           // forecourt canopy
            m.Hang("weight", 90, 15, 3.4f);

            // The lock-up: door (alight), a front window above it, a skylight.
            m.Block(Mat.Stone, 100, 8.6f, 101, 10.4f);
            m.Block(Mat.Stone, 100, 12.8f, 101, 15);
            m.Block(Mat.Stone, 100, 15, 112.2f, 15.8f);
            m.Block(Mat.Stone, 114.8f, 15, 142, 15.8f);
            m.Block(Mat.Stone, 141, 5, 142, 15);
            m.Backdrop(Mat.Stone, 101, 5, 101, 15, 141, 15, 141, 5);
            m.Prop("glass_pane", 100.5f, 10.4f);
            m.Prop("glass_pane", 113.5f, 14.2f).Rot(90);
            m.Fire(99.4f, 5, 102, 8.6f);

            // Paraffin-soaked boards: one fire arrow in the floor and the whole room goes.
            m.Box(Mat.Wood, 109.6f, 5, 11.2f, 0.2f).Static().Flammable().Hp(30);
            m.Box(Mat.Wood, 121, 5, 11.2f, 0.2f).Static().Flammable().Hp(30);
            m.Box(Mat.Wood, 132.4f, 5, 11.2f, 0.2f).Static().Flammable().Hp(30);

            m.Target("six_goon", 106, 5.2f).Busy().Bark("Smells like a chip shop in here.");
            m.Target("six_goon", 122, 5.2f).Patrol(117, 126);
            m.Hostage("six_civilian", 136, 5.2f).Sit().Bark("I never saw nothing. I'll say so twice.");
            m.Prop("oil_drum", 108.4f, 5.2f);                 // the paraffin. Tempting. Don't.
            m.Prop("crate", 111.5f, 5.2f);
            m.Prop("sack", 129, 5.2f);
            m.Prop("barrel", 131, 5.2f);
            m.Prop("crate", 139, 5.2f - 0.2f);

            m.Prop("phone_box", 150, 5);
            m.Stack("crate", 156, 5, 2);
            m.Prop("barrel", 158, 5);
            m.Prop("crate", 30, 5);
            m.Prop("crate", 31.1f, 5);

            m.Coins(24, 11, 38, 12, 4);
            m.Coins(60, 11.6f, 74, 11.6f, 4);
            m.Boost(80, 11.6f);
            m.Focus(70, 24);
            m.Coins(84, 22, 106, 19.5f, 5);
            m.Focus(113.5f, 18.5f);
            m.Relic(134, 13.2f);

            m.Decor("street_lamp", 22, 5).Decor("street_lamp", 68, 5, 1f, -2).Decor("scooter", 36, 5).Decor("dustbin", 96, 5)
             .Decor("dustbin", 97.2f, 5).Decor("billboard", 126, 15.8f, 1f, -2).Decor("pillar_box", 44, 5).Decor("traffic_cone", 86, 5)
             .Decor("traffic_cone", 94, 5).Decor("rope_coil", 146, 5).Decor("street_lamp", 162, 5, 1f, -2);
            m.Wildlife("alley_cat", 152, 7.6f, 1).Wildlife("pigeon", 120, 16, 4).Wildlife("rat", 144, 5, 2);

            m.Optional(OptKind.EnvironmentKills, 1).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }

        /// <summary>Mission 7 — the building site. A girder on one chain and one rope, a hopper on the crane, a scaffold on a drum.</summary>
        public static MissionDef ToppingOut()
        {
            var m = new MissionBuilder("Topping Out", MissionType.Assassination)
                .Summary("Marsh's site foreman signs for concrete that never arrives. He and his two minders are on the frame.")
                .Size(190, 64).Archer(10, 6).Quiver(4).Time(TimeOfDay.Dawn).Weather(Weather.Fog)
                .Brief("client", "Marsh Point. Twenty storeys, when it's done. The foreman bills the council for ten times the concrete and Marsh pockets nine.")
                .Brief("hero", "Hard hat on the upper floor. Steel vest on the lower. One idler on the scaffold.")
                .Brief("client", "That girder's on a chain, before you get ideas.")
                .Brief("hero", "One end is. The other end is on rope.")
                .Outro("hero", "I have seen cathedrals go up with more care. And come down with less noise.")
                .Outro("client", "Three industrial accidents before breakfast. The union will be livid.")
                .Hint("Chains shrug off plain arrows; ropes do not. Cut the girder's rope end and it swings. The hopper's rope is a long way up.");

            m.Ground(Mat.Dirt, -10, 6, 200, 6);
            m.Block(Mat.Wood, 44, 6, 44.6f, 13);              // site hoarding

            // Scaffold tower at the near face, standing next to a fuel drum.
            // (Built by hand: SetPieces.Scaffold puts its uprights flush with the deck ends, which the
            // validator's support probe misreads as unsupported.)
            m.Prop("beam", 64.5f, 6);
            m.Prop("beam", 67.5f, 6);
            m.Prop("scaffold_board", 66, 9).Hp(30);
            m.Prop("beam", 64.5f, 9.3f);
            m.Prop("beam", 67.5f, 9.3f);
            m.Prop("scaffold_board", 66, 12.3f).Hp(30);
            m.Target("six_goon", 66, 12.6f).Bark("Tea break's whenever I say it is.");
            m.Prop("oil_drum", 65.4f, 6);

            // The frame: two steel floors, open at the near side, a core wall at the back.
            m.Platform(Mat.Metal, 74, 112, 14, 0.6f);
            m.Platform(Mat.Metal, 82, 112, 22, 1f);
            m.Block(Mat.Stone, 111, 6, 112, 26);

            // Girder slung under the upper floor: chain at the near end, rope at the far end.
            var girder = m.Prop("girder", 91, 18).Dynamic();
            m.Rope(null, 89, 21, girder, 89, 18.4f).Chain();
            m.Rope(null, 93, 21, girder, 93, 18.4f);
            m.Target("six_enforcer", 91.2f, 14).Bark("Nothing falls on this site unless I say.");
            m.Prop("oil_drum", 92.8f, 14);

            // Tower crane with a full hopper over the foreman.
            m.Block(Mat.Metal, 58, 40, 134, 41);
            m.Block(Mat.Metal, 124, 6, 126, 40);
            m.Block(Mat.Stone, 130, 38, 134, 40);
            m.Hang("cement_hopper", 98, 40, 10);
            m.Target("six_hardhat", 98, 22).Busy().Bark("It's all in the paperwork.");
            m.Guard("six_goon", 87, 22).Patrol(83.5f, 93);

            // Yard.
            m.Guard("six_hardhat", 138, 6).Patrol(130, 146);
            m.Block(Mat.Stone, 150, 6, 154, 8);
            m.Block(Mat.Wood, 162, 6, 176, 10.5f);
            m.Prop("girder", 116, 6);
            m.Prop("girder", 116, 6.4f);
            m.Prop("crate_large", 80, 6);
            m.Prop("barrel", 104, 14);
            m.Stack("crate", 107, 14, 2);
            m.Prop("sack", 106, 22);
            m.Prop("sack", 107.1f, 22);
            m.Prop("oil_drum", 158, 6);

            m.Coins(30, 22, 40, 28, 4);
            m.Focus(48, 31);
            m.Boost(64, 33);
            m.Coins(72, 33, 90, 33, 5);
            m.Coins(70, 17, 84, 19, 4);
            m.Focus(110, 44);
            m.Relic(129, 43.5f);

            m.Decor("crane", 178, 10.5f, 2.4f, -2).Decor("traffic_cone", 46.5f, 6).Decor("traffic_cone", 72, 6).Decor("billboard", 38, 6, 1.2f, -2)
             .Decor("dustbin", 160, 6).Decor("rope_coil", 76, 6).Decor("rock_small", 120, 6).Decor("bush", 186, 6)
             .Decor("rope_coil", 102, 22).Decor("street_lamp", 28, 6, 1f, -2);
            m.Wildlife("pigeon", 100, 41, 5).Wildlife("rat", 152, 8, 2).Wildlife("alley_cat", 168, 10.5f, 1);

            m.Optional(OptKind.EnvironmentKills, 3).Optional(OptKind.Headshots, 1);
            return m.Build();
        }

        /// <summary>Mission 8 — inside the club. Three shelves of bootleg gin: bar, balcony, backstage. A lot of bystanders.</summary>
        public static MissionDef LastOrders()
        {
            var m = new MissionBuilder("Last Orders", MissionType.Sabotage)
                .Summary("The Velvet Kipper sells Marsh's bathtub gin at champagne prices. Three shelves of it. Smash the lot.")
                .Size(160, 30).Archer(8, 5).Quiver(4).Time(TimeOfDay.Interior)
                .Brief("client", "Marsh brews his gin in a bath in Deptford and pours it as French. Three shelves: the bar, the balcony, backstage.")
                .Brief("hero", "You want me to shoot bottles.")
                .Brief("client", "I want his margins shot, sunshine. The dancers are civilians. So, regrettably, is the band.")
                .Brief("hero", "I have heard the band.")
                .Outro("hero", "The band played through all of it. I could not say whether they noticed.")
                .Outro("client", "Breakages. Clubs have breakages.")
                .Hint("Glass does not stop an arrow. Line up a shelf with whatever is behind it, and leave the mirror ball where it is.");

            m.Ground(Mat.Stone, -10, 5, 170, 5);
            m.Ceiling(Mat.Stone, -10, 19, 170, 19);
            m.Block(Mat.Stone, 28, 9, 29, 19);                // foyer wall, door below

            // The bar.
            m.Box(Mat.Wood, 42, 5, 10, 1.3f).Static().Hp(60);
            m.Platform(Mat.Wood, 40.5f, 45.5f, 9, 0.4f);
            m.Prop("bar_shelf", 43, 9).Objective();
            m.Civilian("six_civilian", 36, 5).Sit();
            m.Civilian("six_civilian", 48.6f, 5);

            // Balcony: glass balustrade, the VIP end with its own shelf and its own sign.
            m.Platform(Mat.Wood, 58, 96, 13, 1f);
            m.Block(Mat.Stone, 96, 12, 97, 19);
            m.Prop("glass_pane", 58.3f, 13);
            m.Prop("glass_pane", 84, 13);
            m.Guard("six_goon", 72, 13).Patrol(64, 82);
            m.Prop("bar_shelf", 89, 13).Objective();
            m.Guard("six_enforcer", 91.6f, 13).Bark("Private party.");
            m.Hang("neon_sign", 90.5f, 19, 2.2f);

            // Dance floor under the balcony, and the mirror ball over the one man not dancing.
            m.Hang("disco_ball", 74, 12, 1.2f);
            m.Guard("six_goon", 74, 5);
            m.Civilian("six_civilian", 66, 5).Busy();
            m.Civilian("six_civilian", 69.5f, 5).Busy();
            m.Civilian("six_civilian", 78.5f, 5).Busy();
            m.Civilian("six_civilian", 84, 5).Busy();

            // Stage, band, speakers, and the stage door.
            m.Block(Mat.Wood, 104, 5, 128, 7.5f);
            m.Prop("speaker_stack", 106.5f, 7.5f);
            m.Prop("speaker_stack", 122, 7.5f);
            m.Civilian("six_civilian", 112, 7.5f).Busy();
            m.Civilian("six_civilian", 116, 7.5f).Busy().Bark("This next one's a slow one.");
            m.Hang("neon_sign", 116, 19, 5);
            m.Block(Mat.Stone, 128, 5, 170, 7.5f);
            m.Block(Mat.Stone, 130, 11.5f, 131, 19);
            m.Block(Mat.Stone, 149, 7.5f, 170, 19);

            // Backstage: the stock room.
            m.Guard("six_goon", 136, 7.5f).Busy();
            m.Prop("oil_drum", 141.6f, 7.5f);
            m.Prop("bar_shelf", 144, 7.5f).Objective();
            m.Stack("crate", 133, 7.5f, 2);
            m.Prop("crate", 139, 7.5f);

            m.Coins(31, 8, 39, 9.6f, 3);
            m.Focus(51, 11.5f);
            m.Coins(60, 15.5f, 80, 15.5f, 5);
            m.Coins(98, 10.5f, 104, 10.5f, 3);
            m.Boost(100, 13);
            m.Focus(124, 12.5f);
            m.Relic(147.4f, 8.5f);

            m.Decor("jukebox", 32, 5).Decor("bar_stool", 36.8f, 5).Decor("bar_stool", 39.5f, 5, 1f, 1).Decor("bar_stool", 47.6f, 5, 1f, 1)
             .Decor("palm_pot", 56, 5).Decor("palm_pot", 94, 13).Decor("jukebox", 100, 5).Decor("bar_stool", 86, 13)
             .Decor("palm_pot", 20, 5).Decor("billboard", 14, 8, 0.8f, -2).Decor("rope_coil", 146.5f, 7.5f);
            m.Wildlife("rat", 138, 7.5f, 2).Wildlife("alley_cat", 16, 5, 1);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }

        /// <summary>Mission 9 — the convoy. Two cars crawl towards the archer for half a minute, under everything the roadworks left hanging.</summary>
        public static MissionDef MirrorSignalManoeuvre()
        {
            var m = new MissionBuilder("Mirror, Signal, Manoeuvre", MissionType.Ambush)
                .Summary("Friday's takings leave the East End in two cars. They pass under a crane, a girder and a bridge. Once.")
                .Size(220, 56).Archer(12, 20).Quiver(5).Time(TimeOfDay.Dusk).Weather(Weather.Rain).TimeLimit(33)
                .Brief("client", "Friday's takings, two cars, down the Ferry Road at roadworks pace. Half a minute from the gate, then they're in traffic and gone.")
                .Brief("hero", "They are driving towards me. Most people have the sense to go the other way.")
                .Brief("client", "There's roadworks. A crane with a full hopper, a girder on a rope and a railway bridge to hide under. Whatever happens, it was the weather.")
                .Outro("client", "Freak weather. Very localised.")
                .Outro("hero", "That is two horseless carriages now. It does not become more natural.")
                .Hint("Things take a second to fall and the cars do not wait. Cut early. The men in the second car stand in a line.");

            m.Ground(Mat.Stone, -10, 5, 230, 5);
            // Signal gantry for the archer.
            m.Block(Mat.Stone, 2, 5, 8, 19);
            m.Platform(Mat.Metal, 2, 24, 20, 1f);

            // Roadworks pace: 5 m/s, bumper to bumper.
            var lead = m.Prop("car", 200, 5).Path(5, LoopMode.Once, 36, 5.7f);
            var tail = m.Prop("car", 212, 5).Path(5, LoopMode.Once, 48, 5.7f);
            m.Target("six_enforcer", 200, 6.4f).On(lead).Bark("Put your foot down.");
            m.Target("six_driver", 211.2f, 6.4f).On(tail);
            m.Target("six_goon", 212.8f, 6.4f).On(tail).Bark("Is that a bloke with a bow?");

            // Crane jib with a full hopper, then a girder on a single sling. (The masts are
            // scenery: nothing solid may stand on the road the cars drive along.)
            m.Block(Mat.Metal, 128, 22, 152, 23);
            m.Hang("cement_hopper", 140, 22, 6);
            m.Block(Mat.Metal, 100, 20, 118, 21);
            m.Hang("girder", 109, 20, 8);

            // Railway bridge: four seconds out of sight.
            m.Block(Mat.Stone, 66, 9.6f, 88, 15);
            // Cafe sign on a bracket, the last thing they pass under.
            m.Block(Mat.Metal, 48, 16, 60, 16.6f);
            m.Hang("neon_sign", 54, 16, 5);

            m.Prop("phone_box", 28, 5);
            m.Prop("oil_drum", 215.6f, 5);
            m.Prop("oil_drum", 216.7f, 5);
            m.Prop("crate_large", 218.6f, 5);

            m.Coins(30, 24, 48, 26, 4);
            m.Focus(62, 26);
            m.Coins(90, 15, 98, 17, 3);
            m.Boost(94, 24);
            m.Focus(120, 24);
            m.Coins(124, 19, 134, 17.5f, 4);
            m.Coins(160, 12, 190, 9, 5);
            m.Relic(77, 9);

            m.Decor("street_lamp", 44, 5, 1f, -2).Decor("street_lamp", 96, 5, 1f, -2).Decor("street_lamp", 124, 5, 1f, -2).Decor("street_lamp", 180, 5, 1f, -2)
             .Decor("traffic_cone", 126, 5).Decor("traffic_cone", 132, 5).Decor("traffic_cone", 150, 5).Decor("billboard", 77, 15, 1.4f, -2)
             .Decor("pillar_box", 62, 5).Decor("dustbin", 91, 5).Decor("crane", 158, 5, 2.6f, -2).Decor("scooter", 104, 5, 1f, -2)
             .Decor("crane", 120, 5, 2.2f, -2).Decor("traffic_cone", 112, 5);
            m.Wildlife("pigeon", 76, 15.4f, 5).Wildlife("pigeon", 108, 21.4f, 3).Wildlife("alley_cat", 6, 20, 1).Wildlife("rat", 217, 5, 2);

            m.Optional(OptKind.MultiKill, 2).Optional(OptKind.Distance, 120);
            return m.Build();
        }
        /// <summary>Mission 10 — the dog track. Two dogs on the straight, a tote cable in a puddle and a switch at the back of the stand.</summary>
        public static MissionDef GoingToTheDogs()
        {
            var m = new MissionBuilder("Going to the Dogs", MissionType.Hunt)
                .Summary("Marsh has replaced his dog. Twice. Both are called Princess and both are loose on the track.")
                .Size(170, 44).Archer(8, 5).Quiver(4).Time(TimeOfDay.Night).Weather(Weather.Fog)
                .Brief("client", "Marsh fixes the eight-fifteen at Plaistow Park. His new dogs see to anyone who looks in the kennels. Both called Princess. No imagination.")
                .Brief("hero", "There are two of her.")
                .Brief("client", "Steady, Robin. The tote board's cable has been lying in a puddle for a month. The switch is in the booth at the back of the stand.")
                .Brief("hero", "Then I shall throw it from here. A long way from here.")
                .Outro("client", "Two dogs struck by lightning. In fog. I'll think of something.")
                .Outro("hero", "Let the record show I did not go within a furlong of either.")
                .Hint("The switch in the tote booth makes the puddle live. It is a long, level flight under the stand roof, through the glass.");

            m.Ground(Mat.Dirt, -10, 5, 180, 5);
            m.Block(Mat.Metal, 30, 5, 30.6f, 9.5f);           // perimeter fence

            // The straight: floodlight gantry, the tote board on a rope, a lamp housing on another.
            m.Block(Mat.Metal, 62, 19, 100, 19.8f);
            m.Hang("neon_sign", 78, 19, 9);
            m.Hang("weight", 94, 19, 8);
            var puddle = m.Electric(83, 5, 90, 5.6f).Off();
            m.Target("six_dog", 62, 5).Patrol(46, 102);
            m.Target("six_dog", 96, 5).Patrol(50, 104);
            // The hare. Purely for show; arrows ignore it.
            m.Box(Mat.Cloth, 46, 5.2f, 0.7f, 0.4f).Flag(PieceFlags.Ghost).Path(13, LoopMode.PingPong, 104, 5.4f);
            m.Prop("oil_drum", 105.6f, 5);                    // generator fuel, where the far dog turns

            // Grandstand: two tiers under a cantilever roof, tote booth at the back behind glass.
            m.Block(Mat.Stone, 108, 5, 153, 9);
            m.Block(Mat.Stone, 132, 9, 153, 13);
            m.Block(Mat.Stone, 152, 13, 153, 21);
            m.Block(Mat.Metal, 106, 20, 153, 21);
            m.Platform(Mat.Wood, 143, 152, 16.4f, 0.4f);
            m.Prop("glass_pane", 143.2f, 13);
            m.Lever(148.5f, 13).Does(puddle, Verb.Enable);
            m.Civilian("six_civilian", 114, 9);
            m.Civilian("six_civilian", 118, 9).Busy();
            m.Civilian("six_civilian", 125, 9);
            m.Civilian("six_civilian", 135, 13).Busy();
            m.Civilian("six_civilian", 139, 13);
            m.Guard("six_goon", 129, 9).Bark("Evens on the one with the teeth.");

            m.Stack("crate", 39, 5, 2);
            m.Prop("crate_large", 41.2f, 5);
            m.Prop("barrel", 34, 5);
            m.Prop("crate", 160, 5);
            m.Prop("barrel", 162, 5);

            m.Coins(34, 14, 50, 17, 4);
            m.Focus(60, 21.5f);
            m.Coins(68, 15, 76, 15, 3);
            m.Boost(100, 16.5f);
            m.Focus(112, 17);
            m.Coins(118, 16.5f, 138, 15, 5);
            m.Relic(149, 18.4f);

            m.Decor("street_lamp", 44, 5, 1.6f, -2).Decor("street_lamp", 104, 5, 1.6f, -2).Decor("billboard", 128, 21, 1.4f, -2).Decor("dustbin", 109.5f, 9)
             .Decor("bar_stool", 121, 9).Decor("bar_stool", 137, 13).Decor("traffic_cone", 45, 5).Decor("bush", 20, 5)
             .Decor("rope_coil", 36, 5).Decor("pillar_box", 157, 5).Decor("dustbin", 164, 5);
            m.Wildlife("pigeon", 80, 20, 4).Wildlife("rat", 42, 6.6f, 2).Wildlife("alley_cat", 30.3f, 9.5f, 1);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.EnvironmentKills, 2);
            return m.Build();
        }

        /// <summary>Mission 11 — the dock crane. A caged informant over the Thames and a barge that drifts in and out from under him.</summary>
        public static MissionDef HookLineAndInformer()
        {
            var m = new MissionBuilder("Hook, Line and Informer", MissionType.Rescue)
                .Summary("Hale's informant hangs in a cage from a dock crane, over the Thames, above a barge that will not keep still.")
                .Size(190, 60).Archer(10, 10).Quiver(5).Time(TimeOfDay.Night).Weather(Weather.Fog)
                .Brief("client", "Pelican Stairs. My informant, Dennis, is in a cage on that crane. Marsh calls it 'having a word'.")
                .Brief("client", "There's a lighter swinging about underneath on a tug line. Drop him on that and he walks. Drop him in the river and I'm short one Dennis.")
                .Brief("hero", "Can he swim?")
                .Brief("client", "In a cage, sunshine, nobody can. The tug's telegraph is on the quay, if you want the barge to hold still.")
                .Outro("hero", "Dennis says thank you. At length. He has not yet stopped.")
                .Outro("client", "Crane malfunction. They're very old cranes.")
                .Hint("The rope is only reachable through the crane's legs. Cut it when the barge is under the cage, or stop the barge first.");

            m.Ground(Mat.Stone, -10, 10, 96, 10, 96, 2, 200, 2);
            m.Water(96, 2, 200, 7.5f);

            // Portal crane: the tower stands on legs, so there is a 7 m opening under it. The jib
            // roofs over everything beyond.
            m.Block(Mat.Metal, 70, 17, 74, 34);
            m.Block(Mat.Metal, 62, 34, 132, 35.5f);
            var cage = m.Hang("cage", 112, 34, 14);
            m.Captive("six_civilian", cage).Bark("I can explain. Not to them. To you.");

            // The lighter, on a slow tug line. Under the cage roughly half the time.
            var barge = m.Box(Mat.Wood, 103.2f, 7.2f, 14, 1.6f).Unbreakable().Path(4, LoopMode.PingPong, 131, 8f).Dwell(1f);
            m.Guard("six_goon", 99.5f, 8.8f).On(barge);
            m.Guard("six_enforcer", 107, 8.8f).On(barge).Bark("Mind the paintwork.");
            m.Prop("crate", 101.5f, 8.8f).On(barge);
            m.Lever(91, 10).Does(barge, Verb.Toggle).Repeatable();

            m.Guard("six_goon", 84, 10).Patrol(77, 89);
            m.Stack("crate", 50, 10, 3);
            m.Prop("crate_large", 52, 10);
            m.Prop("barrel", 54, 10);
            m.Prop("oil_drum", 58, 10);
            m.Prop("crate", 30, 10);
            m.Prop("crate", 31.1f, 10);
            m.Prop("sack", 32.3f, 10);
            m.Prop("weight", 94, 10);

            m.Coins(36, 13.5f, 64, 14.5f, 5);
            m.Focus(78, 15.5f);
            m.Coins(84, 16.5f, 104, 20.5f, 5);
            m.Focus(52, 34);
            m.Coins(60, 38, 68, 38, 3);
            m.Coins(136, 30, 128, 24, 3);
            m.Relic(72, 38);

            m.Decor("crane", 160, 7.5f, 3f, -2).Decor("street_lamp", 24, 10).Decor("street_lamp", 66, 10, 1f, -2).Decor("rope_coil", 92.5f, 10)
             .Decor("rope_coil", 44, 10).Decor("dustbin", 40, 10).Decor("billboard", 16, 10, 1.2f, -2).Decor("rock_small", 95, 10)
             .Decor("traffic_cone", 76, 10).Decor("crane", 40, 10, 2f, -2);
            m.Wildlife("pigeon", 96, 35.8f, 5).Wildlife("rat", 51, 10, 3).Wildlife("alley_cat", 53, 11.6f, 1);

            m.Optional(OptKind.AllHostiles).Optional(OptKind.StandardOnly);
            return m.Build();
        }

        /// <summary>Mission 12 — the bank job. A steered flight down the firm's tunnel to take out the three props holding it up.</summary>
        public static MissionDef TunnelVision()
        {
            var m = new MissionBuilder("Tunnel Vision", MissionType.Siege)
                .Summary("Marsh's crew has dug from a baker's cellar to a bank vault. Three pit props hold the tunnel up.")
                .Size(200, 44).Archer(8, 24).Quiver(4).Time(TimeOfDay.Interior)
                .Brief("client", "The baker's on Threadgate Lane has been 'closed for refurbishment' since March. The bank next door has started to hear scraping.")
                .Brief("client", "They've propped the tunnel in three places. Take the props and London clay does the rest. I'd like the vault to stay a vault.")
                .Brief("hero", "They have stacked the generator fuel beside each prop.")
                .Brief("client", "It's a long tunnel. Nobody wanted to carry it far.")
                .Outro("client", "Subsidence. I'm running out of ways to spell it.")
                .Outro("hero", "The bank is untouched. I gather that is the remarkable part.")
                .Hint("Stay off the floor and take the bends early. The diggers' brazier at the tunnel mouth will light an arrow that passes through it.");

            // Cellar, then the tunnel: down to a landing, down again, a long level, then up in two
            // steps to the vault. Five metres floor to roof all the way.
            m.Ground(Mat.Dirt, -10, 24, 32, 24, 44, 20.5f, 58, 20.5f, 82, 12, 118, 12, 130, 15, 140, 15, 152, 18, 186, 18, 186, 36, 210, 36);
            m.Ceiling(Mat.Dirt, -10, 32, 30, 32, 30, 29, 44, 25.5f, 58, 25.5f, 82, 17, 118, 17, 130, 20, 140, 20, 152, 23, 152, 32, 210, 32);
            m.Fire(35, 23, 36.4f, 24.5f);

            // Prop one, on the landing.
            m.Prop("oil_drum", 50.3f, 20.5f);
            m.Prop("beam", 51, 20.5f).Static().Objective();
            m.Prop("oil_drum", 51.7f, 20.5f);
            m.Guard("six_goon", 55, 20.5f).Busy();
            // Prop two, on the level, with a loose lump of the Central line overhead.
            m.Prop("oil_drum", 103.3f, 12);
            m.Prop("beam", 104, 12).Static().Objective();
            m.Prop("oil_drum", 104.7f, 12);
            m.Prop("stone_block", 107.5f, 15.8f).Precarious();
            m.Guard("six_goon", 107.5f, 12).Busy().Bark("Did you hear a whistle?");
            m.Guard("six_hardhat", 94, 12).Patrol(88, 99);
            // Prop three, on the upper landing.
            m.Prop("oil_drum", 134.3f, 15);
            m.Prop("beam", 135, 15).Static().Objective();
            m.Prop("oil_drum", 135.7f, 15);
            m.Prop("stone_block", 137.6f, 18.8f).Precarious();
            m.Guard("six_enforcer", 137.6f, 15);

            // The vault: a safe halfway to the winch, a man with a stethoscope, a man with a shield.
            m.Hang("safe", 164, 32, 3);
            m.Guard("six_enforcer", 164, 18).Sentry().Shield();
            m.Guard("six_driver", 172, 18).Busy().Bark("Nearly. Nearly. Shut up, nearly.");
            m.Stack("safe", 178, 18, 2);
            m.Prop("safe", 180, 18);
            m.Stack("crate", 158, 18, 2);

            // Cellar clutter.
            m.Stack("sack", 20, 24, 3);
            m.Prop("barrel", 23, 24);
            m.Prop("crate", 25, 24);

            m.Coins(22, 27, 30, 26.6f, 3);
            m.Coins(38, 24.6f, 44, 23, 3);
            m.Focus(60, 23);
            m.Boost(74, 17.3f);
            m.Coins(86, 15, 98, 15, 4);
            m.Focus(112, 15.6f);
            m.Boost(122, 16);
            m.Coins(142, 18.5f, 150, 20.5f, 3);
            m.Relic(183, 20);

            m.Decor("rope_coil", 28, 24).Decor("dustbin", 14, 24).Decor("bar_stool", 4, 24).Decor("rock_small", 46, 20.5f)
             .Decor("rock_small", 90, 12).Decor("rock_small", 114, 12).Decor("bones", 126, 14).Decor("rope_coil", 141, 15)
             .Decor("rock_small", 60, 20).Decor("traffic_cone", 153.5f, 18);
            m.Wildlife("rat", 48, 20.5f, 3).Wildlife("rat", 110, 12, 4).Wildlife("rat", 160, 18, 2);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.Pickups, 5);
            return m.Build();
        }
    }
}
