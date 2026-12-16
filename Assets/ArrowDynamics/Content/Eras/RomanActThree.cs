using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Roman missions 13–19: long flights, interiors, timing and several objectives at once.
    /// Cautus works his way up the Champion's faction (patron, beasts, secretary, school, arch,
    /// arena machinery, paymaster) and grows steadily less comfortable about it.
    /// </summary>
    public static class RomanActThree
    {
        /// <summary>
        /// A rope bridge slung between two posts rather than two ground anchors, so the end ropes
        /// are long diagonals an arrow can actually find. Deck walkable at <paramref name="y"/>.
        /// </summary>
        private static RopeRef[] PostBridge(MissionBuilder m, float x0, float x1, float y, int planks, float postTop)
        {
            float gap = 0.25f;
            float w = (x1 - x0 - gap * 2f) / planks;
            PieceRef prev = null, first = null;
            for (int i = 0; i < planks; i++)
            {
                float cx = x0 + gap + w * (i + 0.5f);
                var p = m.Box(Mat.Wood, cx, y - 0.25f, w - 0.06f, 0.25f).Flammable().Hp(18);
                if (prev != null) m.Hinge(prev, p, cx - w * 0.5f, y - 0.125f).Latched(); // rigid deck (see SetPieces.RopeBridge)
                else first = p;
                prev = p;
            }
            // Posts beside the road, not across it: solid, they stopped walkers at the bridgehead.
            m.Backdrop(Mat.Wood, x0 - 1.2f, y, x0 - 0.6f, y, x0 - 0.6f, postTop, x0 - 1.2f, postTop);
            m.Backdrop(Mat.Wood, x1 + 0.6f, y, x1 + 1.2f, y, x1 + 1.2f, postTop, x1 + 0.6f, postTop);
            var a = m.Rope(null, x0 - 0.9f, postTop, first, first.Left + 0.1f, y - 0.05f);
            var b = m.Rope(null, x1 + 0.9f, postTop, prev, prev.Right - 0.1f, y - 0.05f);
            return new[] { a, b };
        }

        /// <summary>Mission 13 — the aqueduct. A sluice in a long covered channel, a tank under the arches, a lever at the far end.</summary>
        public static MissionDef ConduitUnbecoming()
        {
            var m = new MissionBuilder("Conduit Unbecoming", MissionType.Sabotage)
                .Summary("Senator Opulentus has tapped the public aqueduct for his baths. Undo his plumbing in three places.")
                .Size(220, 64).Archer(8, 32).Quiver(5).Time(TimeOfDay.Day)
                .Brief("client", "Senator Opulentus, who pays the Champion's wages, has tapped the public aqueduct for his private baths. The fountains are dry and the mob blames the nearest senator.")
                .Brief("client", "Frequently me. Three things divert the water: a sluice inside the covered channel, a header tank under the arches, and a lever in the castellum at the far end.")
                .Brief("hero", "Break all three and the water goes back to the fountains.")
                .Brief("client", "Where the mob will drink it and be told, discreetly, whom to thank. Also the Champion has asked after my health. Twice. Nobody asks twice.")
                .Outro("hero", "The fountains are running again. A man at the bottom of the hill thanked me for the weather.")
                .Hint("The covered channel is long and low: go in at the mouth and steer, or drop through the hatch. The wind over the arches carries a high shot.");

            m.Ground(-10, 32, 18, 32, 30, 6, 178, 6, 186, 16, 230, 16);

            // The arcade: an end pier, the channel deck (broken where the private branch drops away), its piers.
            m.Block(Mat.Stone, 38, 6, 40.6f, 27);
            m.Block(Mat.Stone, 38, 27, 126, 28.5f);
            m.Block(Mat.Stone, 136, 27, 206, 28.5f);
            foreach (float x in new[] { 50f, 68f, 86f, 104f, 122f, 140f, 158f, 176f })
                m.Block(Mat.Stone, x - 1.3f, 6, x + 1.3f, 27);
            m.Water(38, 28.5f, 126, 29.5f);
            m.Water(136, 28.5f, 200, 29.5f);

            // The covered run, with one inspection hatch. The sluice is deep inside it.
            m.Block(Mat.Stone, 64, 33, 86, 34.2f);
            m.Block(Mat.Stone, 90, 33, 120, 34.2f);
            m.Prop("sluice_gate", 112, 28.5f).Hp(RomanKit.Brittle).Objective();
            m.Guard("rom_legionary", 100, 34.2f).Patrol(91.5f, 118).Shield().Bark("Nobody goes down the hatch. Nobody fits.");

            // The header tank in the arch bay, staging over it with the plumbers' brazier, lamp oil beside it.
            m.Box(Mat.Wood, 131, 6, 3.2f, 2.4f).Objective().Flammable().Hp(40);
            var deck = RomanKit.Staging(m, 131, 6, 4.4f, 1, true);
            m.Prop("brazier", 131, deck[0]);
            m.Prop("oil_amphora", 134.1f, 6);
            m.Prop("oil_amphora", 134.8f, 6);
            m.Prop("torch", 123.6f, 11);
            m.Guard("rom_gladiator", 126, 6).Patrol(124.5f, 128).Bark("It's a tank. What would anyone want with a tank?");

            // The castellum: the channel runs in under a parapet; the diversion lever is at the back.
            m.Block(Mat.Stone, 186, 16, 206, 27);
            m.Block(Mat.Stone, 206, 16, 207.4f, 31);
            m.Block(Mat.Stone, 186, 34, 208, 35.2f);
            m.Block(Mat.Stone, 186, 32, 187, 34);
            m.Backdrop(Mat.Stone, 187, 28.5f, 187, 34, 206, 34, 206, 28.5f);
            var fountain = m.Water(146, 6, 166, 6.9f).Off();
            m.Lever(203, 28.5f).Objective().Does(fountain, Verb.Enable, 2f);
            m.Guard("rom_auxiliary", 197, 35.2f).Bark("Water's not my department. The roof is.");

            // The public fountain, dry, and the people waiting at it.
            m.Civilian("rom_citizen", 151, 6).Sit().Bark("Three days dry. They say it's the heat.");
            m.Civilian("rom_citizen", 156, 6).Busy();
            m.Civilian("rom_citizen", 161, 6).Sit();

            // The valley wind, strongest over the arches.
            m.Wind(40, 38, 200, 64, 7, 2);

            m.Boost(60, 55.5f);
            m.Focus(76, 31.2f);
            m.Focus(88, 40);
            m.Focus(162, 36);
            m.Coins(67, 31, 84, 31, 4);
            m.Coins(144, 40, 180, 32, 4);
            m.Relic(210, 32.5f);

            m.Decor("cypress", 4, 32, 1.1f, -2).Decor("bust", 12, 32).Decor("fountain", 156, 6, 1f, -1).Decor("vine_trellis", 168, 6, 1f, -2)
             .Decor("market_cart", 98, 6, 1f, -1).Decor("rope_coil", 96, 34.2f).Decor("laurel_banner", 196, 28.5f, 1f, -1).Decor("torch_stand", 211, 16)
             .Decor("cypress", 218, 16, 1.1f, -2).Decor("eagle_standard", 202, 35.2f).Decor("rock_small", 26, 14).Decor("grass_tuft", 60, 6);
            m.Wildlife("dove", 110, 40, 3).Wildlife("goat", 214, 16, 2).Wildlife("dove", 156, 9, 2);

            m.Optional(OptKind.Distance, 180).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 14 — the catacombs. One lion asleep under a hung slab, one on its beat in the den below.</summary>
        public static MissionDef PrideBeforeAFall()
        {
            var m = new MissionBuilder("Pride Before a Fall", MissionType.Hunt)
                .Summary("The Champion stables two arena lions in the old catacombs. Cautus would rather they never saw an arena.")
                .Size(230, 64).Archer(8, 40).Quiver(6).Time(TimeOfDay.Dusk)
                .Brief("client", "This morning I received a lion's tooth in a small cedar box. There was no note. The Champion does not write; he has people.")
                .Brief("client", "Two of his lions are stabled in the old catacombs on the Via Latina, waiting for the games. I would prefer they waited indefinitely.")
                .Brief("hero", "One upper gallery, one lower, a shaft between and two light wells from the hill.")
                .Brief("hero", "Lions take three arrows, or one well-placed stone. The catacomb builders left plenty of stone.")
                .Outro("hero", "Two lions, two stones. The gravediggers carried on digging. They've seen worse come through.")
                .Hint("Lions shrug off body shots; heads and heavy things work. The light wells drop straight into the galleries.");

            m.Ground(-10, 40, 30, 40, 34, 26, 100, 26, 100, 13, 160, 13, 166, 9, 240, 9);

            // The hill, the upper gallery's roof, the slab between the galleries, and the den's end wall.
            m.Block(Mat.Stone, 40, 32, 84, 48);
            m.Block(Mat.Stone, 88, 32, 160, 48);
            m.Block(Mat.Stone, 100, 18, 146, 26);
            m.Block(Mat.Stone, 150, 18, 184, 26);
            m.Block(Mat.Stone, 160, 26, 184, 48);
            m.Block(Mat.Stone, 188, 18, 240, 48);
            m.Block(Mat.Stone, 224, 9, 240, 18);

            // Upper gallery: a torch at the mouth, lion one asleep under the first light well and a sarcophagus slab hung in it.
            m.Prop("torch", 44, 29.5f);
            m.Hang("stone_slab", 86, 48, 12.5f);
            m.Target("rom_lion", 86, 26).Sleep();
            m.Platform(Mat.Stone, 90, 94, 29, 0.4f);                  // a loculus shelf of lamp oil beside him
            m.Prop("oil_amphora", 91.3f, 29);
            m.Prop("oil_amphora", 92.0f, 29);
            m.Prop("oil_amphora", 92.7f, 29);
            m.Guard("rom_gladiator", 136, 26).Sentry().Bark("I feed them. I don't argue with them.");
            m.Guard("rom_auxiliary", 154, 26).Sleep();                // the night keeper, in the dead end past the shaft

            // Lower gallery: the gravediggers at the quiet end; the den, a hoisted block, lamp oil where the lion turns.
            m.Civilian("rom_citizen", 108, 13).Sit().Bark("We dig. We don't ask what for.");
            m.Civilian("rom_citizen", 113, 13).Busy();
            m.Target("rom_lion", 196, 9).Patrol(178, 212);
            m.Hang("stone_block", 196, 18, 0.6f);
            m.Prop("torch", 170, 14.5f);
            m.Prop("oil_amphora", 213.6f, 9);
            m.Prop("oil_amphora", 214.3f, 9);
            m.Prop("oil_amphora", 215.0f, 9);
            m.Guard("rom_gladiator", 220, 9).Sentry().Bark("Who let the light in?");
            m.Prop("crate", 217.2f, 9);

            m.Boost(52, 57);
            m.Focus(86, 52);
            m.Focus(186, 52);
            m.Focus(120, 29);
            m.Coins(50, 29, 76, 29, 4);
            m.Coins(186, 44, 186, 24, 4);
            m.Relic(158, 28);

            m.Decor("cypress", 4, 40, 1.1f, -2).Decor("cypress", 120, 48, 1f, -2).Decor("cypress", 206, 48, 1.2f, -2).Decor("bones", 60, 26)
             .Decor("bones", 140, 13).Decor("bust", 70, 26, 1f, -2).Decor("mosaic", 122, 28, 1f, -2).Decor("mosaic", 200, 11, 1.2f, -2)
             .Decor("torch_stand", 104, 13).Decor("rope_coil", 147, 26).Decor("bones", 196, 9).Decor("arch", 18, 40, 0.9f, -2).Decor("bush", 150, 48);
            m.Wildlife("dove", 60, 50, 3).Wildlife("goat", 140, 48, 2).Wildlife("dove", 210, 50, 2);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 15 — the Appian Way. A secretary walks to Capua with the wrong letters; a tomb, a cutting, a bridge, a post-house.</summary>
        public static MissionDef ReturnToSender()
        {
            var m = new MissionBuilder("Return to Sender", MissionType.Ambush)
                .Summary("The Champion's secretary walks to Capua with eleven letters in Cautus's hand. He is not to arrive.")
                .Size(200, 56).Archer(8, 30).Quiver(5).Time(TimeOfDay.Dawn).Weather(Weather.Fog)
                .Brief("client", "The Champion's secretary leaves for Capua at dawn with eleven letters in my hand. I did not write them. The hand, I concede, is mine.")
                .Brief("hero", "On foot, down the Appian Way, between two shields.")
                .Brief("client", "He must not arrive. The letters must not arrive. Nothing must happen that anyone could describe as an ambush.")
                .Brief("hero", "A tomb arch, a cutting through the hill, a rope bridge, a post-house. Something on that road will happen to him.")
                .Outro("hero", "He went into the river with his satchel. The ink will have run long before Capua.")
                .Outro("client", "I have had my seal recut. Purely as a precaution. And my cook replaced. And my locks.")
                .Hint("He walks steadily and runs once alarmed. Let him reach the trap before you spring it. The cutting is roofed: steer under it.");

            m.Ground(-10, 30, 16, 30, 24, 8, 112, 8, 112, 1, 132, 1, 132, 8, 210, 8);
            m.Water(112, 1, 132, 3.6f);

            // The secretary and his escort, walking for the post-house at the far end.
            m.Target("rom_senator", 34, 8).March(190, 4, 1.3f).Bark("I'm a secretary. I just carry things.");
            m.Guard("rom_legionary", 29, 8).March(190, 4, 1.3f).Shield();
            m.Guard("rom_legionary", 40, 8).March(190, 4, 1.3f).Shield().Bark("Keep up, scribbler.");

            // A tomb arch over the road with a bronze of the deceased teetering on its cornice.
            m.Backdrop(Mat.Stone, 44, 8, 44, 13, 45.5f, 13, 45.5f, 8);
            m.Backdrop(Mat.Stone, 52.5f, 8, 52.5f, 13, 54, 13, 54, 8);
            m.Block(Mat.Stone, 44, 13, 54, 14.5f);
            RomanKit.LooseBronze(m, 54, 14.5f, 1);
            m.Civilian("rom_citizen", 48, 14.5f).Sit().Bark("I'm visiting my uncle. He's in the wall.");

            // The cutting: a roofed stretch of road with a loose block in its ceiling.
            m.Solid(Mat.Stone, 76, 12, 76, 16, 84, 24, 92, 24, 100, 16, 100, 12);
            m.Prop("stone_block", 88, 10.8f).Precarious();
            m.Prop("torch", 78, 10.4f);

            // The rope bridge over the stream, slung from two posts.
            PostBridge(m, 112, 132, 8, 7, 13.5f);

            // The post-house: a portico roof with lamp-oil amphorae hung under it, a lookout on top.
            m.Backdrop(Mat.Stone, 152, 8, 152, 12, 153, 12, 153, 8);
            m.Backdrop(Mat.Stone, 164, 8, 164, 12, 165, 12, 165, 8);
            m.Backdrop(Mat.Stone, 176, 8, 176, 12, 177, 12, 177, 8);
            m.Block(Mat.Stone, 150, 12, 179, 13);
            m.Hang("oil_amphora", 158, 12, 0.6f);
            m.Hang("oil_amphora", 170, 12, 0.6f);
            m.Guard("rom_auxiliary", 165, 13).Bark("Rider from the city! No. Walker.");
            m.Civilian("rom_citizen", 198, 8).Sit().Bark("Horses are extra.");

            m.Boost(51, 52.5f);
            m.Focus(70, 18);
            m.Focus(80, 10);
            m.Focus(122, 20);
            m.Coins(102, 14, 110, 11, 3);
            m.Coins(138, 16, 148, 11, 3);
            m.Relic(122, 5.2f);

            m.Decor("cypress", 20, 8, 1.2f, -2).Decor("cypress", 62, 8, 1.2f, -2).Decor("cypress", 70, 8, 1f, -2).Decor("cypress", 140, 8, 1.2f, -2)
             .Decor("bust", 49.5f, 14.5f).Decor("arch", 4, 30, 0.8f, -2).Decor("market_cart", 192, 8, 1f, -1).Decor("eagle_standard", 156, 8)
             .Decor("torch_stand", 146, 8).Decor("rock_small", 104, 8).Decor("rope_coil", 109.5f, 8).Decor("grass_tuft", 58, 8).Decor("vine_trellis", 185, 8, 1f, -2);
            m.Wildlife("dove", 49, 18, 2).Wildlife("goat", 104, 8, 3).Wildlife("dove", 168, 15, 3);

            m.Optional(OptKind.EnvironmentKills, 1).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 16 — the ludus. Two of Cautus's household in the cells, his nephew in a beast cage over the practice sand.</summary>
        public static MissionDef SchoolOfHardKnocks()
        {
            var m = new MissionBuilder("School of Hard Knocks", MissionType.Rescue)
                .Summary("The Champion's school has taken Cautus's cook, his secretary and his nephew. Remove three instructors.")
                .Size(200, 56).Archer(8, 30).Quiver(5).Time(TimeOfDay.Day).Weather(Weather.Dust)
                .Brief("client", "The Champion's gladiatorial school has acquired my cook, my secretary and my nephew. Nobody sold them. They were simply acquired.")
                .Brief("client", "It is a message. I have read it. I should now like to reply.")
                .Brief("hero", "A drill master on a balcony, the lanista upstairs in the cell block, and a beast-master under a cage on the practice sand.")
                .Brief("client", "The cage holds my nephew, who has always wanted to be a gladiator. Do try not to encourage him.")
                .Outro("hero", "Drill master, lanista, beast-master. The cook asked whether I'd eaten. The nephew asked whether I was hiring.")
                .Hint("The balcony stands on rotten timber over a rack of tridents. A cage dropped onto sand breaks open. The lanista keeps to his room.");

            m.Ground(-10, 30, 20, 30, 20, 6, 210, 6);

            // The ludus wall and its lookout.
            m.Block(Mat.Stone, 30, 6, 32, 14);
            m.Guard("rom_auxiliary", 31, 14).Bark("Visitors by appointment.");

            // The yard: the drill master on rotten staging over the trident rack; the pupils sparring.
            var floors = RomanKit.Staging(m, 60, 6, 3.6f, 2, true);
            m.Prop("trident_rack", 60, 6);
            m.Target("rom_gladiator", 60.5f, floors[1]).Bark("Again! Slower! No, faster!");
            m.Guard("rom_gladiator", 74, 6).Busy();
            m.Guard("rom_gladiator", 77, 6).Busy();
            m.Box(Mat.Wood, 84, 6, 0.4f, 2f).Static().Hp(20);         // the palus, hacked half through
            m.Prop("trident_rack", 46, 6);
            m.Prop("brazier", 90, 6);

            // The cell block: the hostages below, the lanista above under a hoisted block of practice stone.
            var storeys = m.Building(Mat.Stone, 100, 140, 6, 2, 6f);
            m.Hostage("rom_citizen", 130, storeys[0]).Sit().Bark("I was told there would be a kitchen.");
            m.Hostage("rom_citizen", 134, storeys[0]).Sit();
            m.Guard("rom_legionary", 96, 6).Sentry().Shield();
            m.Hang("stone_block", 118, 17.5f, 1.4f);
            m.Target("rom_senator", 118, storeys[1]).Bark("Everything here is for sale. Except, apparently, you.");
            m.Prop("crate", 136, storeys[1]);
            m.Prop("crate", 137.1f, storeys[1]);
            m.Prop("torch", 103, 15);
            m.Platform(Mat.Stone, 100, 140, 18.5f, 0.5f);
            m.Block(Mat.Stone, 100, 18.5f, 101, 20);                  // roof parapet

            // The practice sand: a gantry with the nephew's cage, the beast-master pacing beneath it.
            m.Backdrop(Mat.Wood, 154, 6, 154, 19.6f, 155, 19.6f, 155, 6);
            m.Block(Mat.Wood, 154, 19, 172, 19.6f);
            var cage = m.Hang("lion_cage", 164, 19, 2.6f);
            m.Captive("rom_citizen", cage).Bark("Uncle says I'm not to enjoy this.");
            m.Target("rom_gladiator", 164, 6).Patrol(160, 168).Bark("Nobody touches the boy. He's booked.");
            m.Block(Mat.Stone, 180, 6, 182, 10);                      // arena barrier
            m.Prop("amphora", 178.6f, 6);
            m.Civilian("rom_citizen", 190, 6).Busy().Bark("I just rake the sand.");

            m.Boost(51, 52);
            m.Focus(96, 22);
            m.Focus(150, 26);
            m.Coins(70, 26, 92, 17, 4);
            m.Coins(140, 30, 160, 24, 3);
            m.Relic(163, 21.5f);

            m.Decor("eagle_standard", 37, 6).Decor("laurel_banner", 120, 14, 1f, -1).Decor("bust", 110, 12).Decor("mosaic", 122, 8, 1f, -2)
             .Decor("torch_stand", 92.5f, 6).Decor("arch", 192, 6, 1f, -2).Decor("cypress", 14, 30, 1f, -2).Decor("rope_coil", 158, 6)
             .Decor("rock_small", 170, 6).Decor("market_cart", 196, 6, 0.9f, -1);
            m.Wildlife("dove", 120, 22, 3).Wildlife("dove", 60, 16, 2).Wildlife("goat", 198, 6, 1);

            m.Optional(OptKind.ArrowsAtMost, 3).Optional(OptKind.EnvironmentKills, 3);
            return m.Build();
        }

        /// <summary>Mission 17 — a triumphal arch for the Champion, still on its timber centring; his statue waits in a shed.</summary>
        public static MissionDef ArchRivals()
        {
            var m = new MissionBuilder("Arch Rivals", MissionType.Siege)
                .Summary("The faction is raising a triumphal arch to the Champion. Burn its centring and break his statue before the unveiling.")
                .Size(230, 60).Archer(8, 26).Quiver(5).Time(TimeOfDay.Night)
                .Brief("client", "The faction is raising a triumphal arch in the Forum to commemorate the Champion's forty-first victory, which was over a man with a net.")
                .Brief("client", "The stones stand on a timber centring until the mortar sets. The statue for the top is waiting in the sculptor's shed. The unveiling is at dawn.")
                .Brief("hero", "Take the timber out and the arch comes down by itself. The statue is marble. Marble is not a problem.")
                .Brief("client", "I have been asked to give a short speech at the unveiling. I should so much prefer to give a short speech at the clearing-up.")
                .Outro("hero", "The arch is a heap and the Champion's face is in eleven pieces. Somebody will call it a ruin and charge admission.")
                .Hint("Centring is timber: light its end, or the oil on the far pier. The shed roof is only cloth; its door is round the back.");

            m.Ground(-10, 26, 18, 26, 26, 6, 240, 6);

            // The arch: two piers, the timber centring between them, the voussoirs resting on it.
            m.Block(Mat.Stone, 80, 6, 86, 14);
            m.Block(Mat.Stone, 104, 6, 110, 14);
            m.Box(Mat.Wood, 95, 14, 20, 1.5f).Static().Objective().Flammable().Hp(40);
            for (int i = 0; i < 15; i++) m.Prop("stone_block", 85.6f + i * 1.25f, 15.5f);
            m.Prop("oil_amphora", 106.3f, 14);                        // the masons' lamp oil, on the far pier
            m.Prop("oil_amphora", 107.0f, 14);
            m.Prop("oil_amphora", 107.7f, 14);
            m.Prop("brazier", 109.4f, 14);
            m.Backdrop(Mat.Wood, 73.8f, 6, 73.8f, 10, 74.2f, 10, 74.2f, 6);
            m.Prop("torch", 74, 10);                                  // the watchman's torch, low on its post
            m.Guard("rom_legionary", 90, 6).Sentry().Shield().Bark("Nobody walks under the arch till it's dedicated.");
            m.Guard("rom_legionary", 99, 6).Sentry().Shield();

            // An honorific column on a wedge, leaning towards the arch, with the night watch beneath.
            float cap = RomanKit.WedgedColumn(m, 124, 6, 3, -1);
            RomanKit.Bronze(m, 124, cap);
            m.Guard("rom_gladiator", 117, 6).Patrol(113, 120);

            // The sculptor's shed: a solid front, a cloth roof, a door at the back. The statue inside.
            m.Block(Mat.Stone, 140, 6, 141, 12.3f);
            m.Block(Mat.Stone, 159, 9, 160, 12.3f);
            foreach (float x in new[] { 142.6f, 145.8f, 149f, 152.2f, 155.4f, 158.6f }) m.Prop("awning", x, 12);
            m.Prop("statue", 150, 6).Objective();
            m.Civilian("rom_citizen", 145, 6).Sleep().Bark("It isn't finished. The nose is provisional.");
            m.Prop("crate", 154.5f, 6);
            m.Guard("rom_auxiliary", 175, 6).Patrol(168, 185);

            // Workmen asleep on the far side of the square.
            m.Civilian("rom_citizen", 196, 6).Sleep();
            m.Civilian("rom_citizen", 199, 6).Sleep();
            m.Prop("brazier", 202.5f, 6);

            m.Boost(51, 47.5f);
            m.Focus(95, 24);
            m.Focus(166, 10);
            m.Coins(66, 13, 82, 15, 4);
            m.Coins(170, 16, 166, 8, 3);
            m.Relic(157.5f, 7.4f);

            m.Decor("arch", 40, 6, 1.2f, -2).Decor("eagle_standard", 76, 6).Decor("laurel_banner", 95, 6, 1f, -1).Decor("torch_stand", 112, 6)
             .Decor("bust", 132, 6).Decor("mosaic", 150, 8.5f, 1f, -2).Decor("market_cart", 190, 6, 1f, -1).Decor("cypress", 214, 6, 1.2f, -2)
             .Decor("rope_coil", 164, 6).Decor("cypress", 10, 26, 1f, -2).Decor("fountain", 58, 6, 1f, -1).Decor("torch_stand", 205, 6);
            m.Wildlife("dove", 95, 19, 3).Wildlife("dove", 200, 8, 2).Wildlife("goat", 222, 6, 1);

            m.Optional(OptKind.ChainReaction, 3).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 18 — the hypogeum under the arena. Three lift capstans, reached down the lift shafts between lifts.</summary>
        public static MissionDef OutOfOrder()
        {
            var m = new MissionBuilder("Out of Order", MissionType.Sabotage)
                .Summary("Tomorrow the Champion rises through the arena floor on a lift. Break the three capstans that would raise him.")
                .Size(210, 64).Archer(8, 40).Quiver(5).Time(TimeOfDay.Dusk)
                .Brief("client", "Tomorrow the Champion fights his forty-second bout. He enters, as he always enters, on a lift through a trapdoor in the sand, to applause.")
                .Brief("client", "I should like him to enter on foot, through a door, to bemusement. The lifts are wound from below by three capstans.")
                .Brief("hero", "The trapdoors are open while the lifts are down. In between, it's a lid.")
                .Brief("client", "The men at the capstans are slaves and blameless. That is not sentiment. Blameless men make poor witnesses.")
                .Outro("hero", "Three capstans in pieces. The lifts will go up when someone carries them up.")
                .Outro("client", "So he will have to walk out and meet you. I have arranged a seat. Not near you.")
                .Hint("Wait for a lift to sink before you drop an arrow down its shaft, then turn under the floor. The ramp on the left goes in as well.");

            m.Ground(-10, 40, 18, 40, 28, 6, 220, 6);

            // The arena floor, broken by three lift shafts, and the stands on the right.
            m.Block(Mat.Stone, 30, 28, 56, 30);
            m.Block(Mat.Stone, 60, 28, 96, 30);
            m.Block(Mat.Stone, 100, 28, 136, 30);
            m.Block(Mat.Stone, 140, 28, 176, 30);
            m.Block(Mat.Stone, 176, 6, 220, 40);

            // Arches under the floor: walls that hang to 14 m, leaving low passages between the bays.
            m.Block(Mat.Stone, 40, 14, 41, 28);
            m.Block(Mat.Stone, 84, 14, 85, 28);
            m.Block(Mat.Stone, 124, 14, 125, 28);
            m.Block(Mat.Stone, 164, 14, 165, 28);

            // The lifts, each on its own cycle.
            m.Box(Mat.Wood, 58, 6.6f, 3.4f, 0.4f).Unbreakable().Path(5f, LoopMode.PingPong, 58, 29.8f).Dwell(2.5f);
            var lift2 = m.Box(Mat.Wood, 98, 29.6f, 3.4f, 0.4f).Unbreakable().Path(5f, LoopMode.PingPong, 98, 6.8f).Dwell(2.5f);
            m.Prop("lion_cage", 98, 30).On(lift2);
            m.Box(Mat.Wood, 138, 17.8f, 3.4f, 0.4f).Unbreakable().Path(4f, LoopMode.PingPong, 138, 29.8f, 138, 6.8f).Dwell(2f);

            // The capstans, with the men who turn them.
            m.Box(Mat.Wood, 70, 6, 1.6f, 1.4f).Objective().Flammable().Hp(RomanKit.Brittle);
            m.Box(Mat.Wood, 110, 6, 1.6f, 1.4f).Objective().Flammable().Hp(RomanKit.Brittle);
            m.Box(Mat.Wood, 150, 6, 1.6f, 1.4f).Objective().Flammable().Hp(RomanKit.Brittle);
            m.Civilian("rom_citizen", 72.6f, 6).Busy().Bark("Round and round. Mind the lion.");
            m.Civilian("rom_citizen", 113, 6).Busy();
            m.Civilian("rom_citizen", 152.6f, 6).Busy();
            m.Civilian("rom_citizen", 154.3f, 6).Busy();

            // Handlers below, a weight on the hoist over one of them; gladiators drilling on the sand above.
            m.Guard("rom_gladiator", 118, 6).Patrol(115.5f, 122).Bark("Who's down here without a lamp?");
            m.Hang("weight", 119, 28, 3);
            m.Guard("rom_legionary", 158, 6).Sentry().Shield();
            m.Guard("rom_auxiliary", 44, 30).Patrol(32, 54);
            m.Guard("rom_gladiator", 76, 30).Busy();
            m.Guard("rom_gladiator", 79, 30).Busy();
            m.Prop("torch", 50, 20);
            m.Prop("torch", 92, 20);
            m.Prop("torch", 130, 20);
            m.Prop("oil_amphora", 158.6f + 2.4f, 6);
            m.Prop("oil_amphora", 161.7f, 6);
            m.Prop("crate", 172, 6);
            m.Prop("crate", 173.1f, 6);

            m.Boost(51, 62.5f);
            m.Focus(58, 36);
            m.Focus(98, 36);
            m.Focus(138, 36);
            m.Focus(34, 12);
            m.Coins(100, 26, 108, 10, 3);
            m.Coins(60, 10, 66, 8, 3);
            m.Relic(170, 24);

            m.Decor("eagle_standard", 186, 40).Decor("laurel_banner", 180, 32, 1f, -1).Decor("bust", 192, 40).Decor("torch_stand", 36, 30)
             .Decor("rope_coil", 77, 6).Decor("bones", 104, 6).Decor("mosaic", 120, 8, 1f, -2).Decor("arch", 196, 40, 1f, -2)
             .Decor("cypress", 4, 40, 1f, -2).Decor("torch_stand", 66, 30).Decor("rock_small", 140, 6);
            m.Wildlife("dove", 80, 36, 4).Wildlife("dove", 200, 44, 3).Wildlife("goat", 12, 40, 1);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.ArrowsAtMost, 4);
            return m.Build();
        }

        /// <summary>Mission 19 — the Forum at night. The faction's patron on the Rostra; its treasurer in a temple portico.</summary>
        public static MissionDef ClosingRemarks()
        {
            var m = new MissionBuilder("Closing Remarks", MissionType.Assassination)
                .Summary("Opulentus speaks from the Rostra tonight while his treasurer counts the takings. Neither is to finish.")
                .Size(230, 56).Archer(8, 24).Quiver(5).Time(TimeOfDay.Night)
                .Brief("client", "Senator Opulentus addresses the people from the Rostra tonight on the subject of my character. He has notes.")
                .Brief("client", "His treasurer meanwhile counts the faction's takings in the portico of Saturn and will leave with them when the speech ends.")
                .Brief("hero", "Shields either side of the speaker. A crowd in front. A column behind him on a wedge.")
                .Brief("client", "The crowd are voters. I have counted them. I should like the number to stay the same.")
                .Outro("hero", "The speech ended early. The crowd applauded the column. The treasurer will not be leaving with anything.")
                .Outro("client", "Which leaves only the Champion. He has sent word. He would like to meet you in person. I declined on your behalf; he accepted on his.")
                .Hint("Shields face you; come down from above. The treasurer sits deep in the portico: fly in under the roof. He leaves when the speech does.");

            m.Ground(-10, 24, 16, 24, 28, 6, 146, 6, 148, 9, 188, 9, 191, 6, 240, 6);

            // The crowd, and the Rostra with the speaker between two shields and a column on a wedge behind him.
            m.Civilian("rom_citizen", 88, 6).Sit().Bark("He's very good. I don't believe a word.");
            m.Civilian("rom_citizen", 91.5f, 6);
            m.Civilian("rom_citizen", 95, 6).Busy();
            m.Civilian("rom_citizen", 98.5f, 6);
            m.Civilian("rom_citizen", 102, 6).Sit();
            m.Block(Mat.Stone, 108, 6, 128, 11);
            m.Target("rom_senator", 118, 11).Bark("Friends. Voters. Creditors.");
            m.Guard("rom_legionary", 114.5f, 11).Sentry().Shield();
            m.Guard("rom_legionary", 121.5f, 11).Sentry().Shield();
            float cap = RomanKit.WedgedColumn(m, 125.5f, 11, 3, -1);
            RomanKit.Bronze(m, 125.5f, cap);
            m.Prop("brazier", 110, 11);

            // The portico of Saturn: a deep roof on painted columns, the treasurer at his table, a lamp-oil jar hung over it.
            m.Block(Mat.Stone, 148, 17, 190, 18.5f);
            foreach (float x in new[] { 151f, 159f, 167f, 175f, 183f })
                m.Backdrop(Mat.Stone, x - 0.6f, 9, x - 0.6f, 17, x + 0.6f, 17, x + 0.6f, 9);
            m.Target("rom_senator", 171, 9).March(232, 45, 1.1f).Bark("Seven thousand and... who's that?");
            m.Hang("oil_amphora", 171, 17, 3.5f);
            // His takings, stacked behind him (in front, he walked into them when he left).
            m.Prop("crate", 166.5f, 9);
            m.Prop("crate", 167.6f, 9);
            m.Prop("crate", 167.05f, 10);
            m.Civilian("rom_citizen", 160, 9).Sit().Bark("I keep the temple. I don't keep count.");
            m.Guard("rom_legionary", 150.5f, 9).Sentry().Shield();
            m.Guard("rom_auxiliary", 180, 18.5f).Patrol(160, 188);

            m.Boost(51, 46.5f);
            m.Focus(100, 22);
            m.Focus(142, 14);
            m.Coins(60, 30, 84, 24, 4);
            m.Coins(132, 16, 146, 13, 3);
            m.Relic(188.5f, 15.6f);

            m.Decor("arch", 66, 6, 1.3f, -2).Decor("eagle_standard", 106, 6).Decor("laurel_banner", 118, 6.5f, 1f, 1).Decor("torch_stand", 84, 6)
             .Decor("bust", 135, 6).Decor("mosaic", 168, 11, 1.2f, -2).Decor("torch_stand", 146, 6).Decor("cypress", 210, 6, 1.2f, -2)
             .Decor("fountain", 202, 6, 1f, -1).Decor("bust", 12, 24).Decor("laurel_banner", 158, 14, 1f, -1).Decor("market_cart", 222, 6, 1f, -1);
            m.Wildlife("dove", 120, 22, 3).Wildlife("dove", 170, 19, 3).Wildlife("goat", 226, 6, 1);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.EnvironmentKills, 2);
            return m.Build();
        }
    }
}
