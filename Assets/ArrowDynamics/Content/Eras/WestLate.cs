using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Wild West missions 13–19: long flights and several things to do at once. The ghost town,
    /// the flooded stope, the canyon road, the rails at dawn, the dam, the telegraph and the depot.
    /// </summary>
    internal static class WestLate
    {
        /// <summary>Mission 13 — the ghost town. Every building is rotten: shoot an upright and the floors above arrive.</summary>
        public static MissionDef DeadQuiet()
        {
            var m = new MissionBuilder("Dead Quiet", MissionType.Assassination)
                .Summary("Calloway's hired killer and his crew are lying low in a town the silver left behind. Leave it emptier.")
                .Size(240, 56).Archer(8, 14).Quiver(5).Time(TimeOfDay.Night).Weather(Weather.Fog).Wind(2, 0)
                .Brief("client", "Calloway has sent for a man called the Deacon. He is waiting in Perdition, which was a town until the silver ran out. He is waiting for you.")
                .Brief("hero", "Then he has seen me coming.")
                .Brief("client", "He has seen a man with a pistol coming. Nobody has explained you to him. The whole town is rotten timber; I would not lean on it.")
                .Brief("hero", "A lookout, two card players, a man made of dynamite and a preacher on the top floor. And not one sound post between them.")
                .Outro("hero", "Perdition is quiet again. Flatter, too. The Deacon had a last word ready. The hotel got in first.")
                .Hint("The frames are rotten: one arrow through any upright brings down every floor above it. The wind is behind you.");

            m.Ground(-10, 14, 20, 14, 34, 6, 190, 6, 230, 26, 250, 26);

            // The lookout's tower.
            float[] t1 = WestKit.Rotten(m, 66, 6, 7, 3);
            m.Target("west_gunslinger", 66, t1[2]).Bark("Somethin' moved on the ridge. Somethin' with feathers on.");

            // The old assay office: sealed, but for one window.
            m.Block(Mat.Wood, 94, 6, 94.6f, 7.8f);
            m.Prop("glass_pane", 94.3f, 7.8f);
            m.Block(Mat.Wood, 94, 10.2f, 94.6f, 12);
            m.Block(Mat.Wood, 94, 11.4f, 104, 12);
            m.Block(Mat.Wood, 103.4f, 6, 104, 12);
            m.Backdrop(Mat.Wood, 94.6f, 6, 94.6f, 11.4f, 103.4f, 11.4f, 103.4f, 6);
            m.Prop("crate", 99, 6);
            m.Prop("barrel", 100.2f, 6);

            // The saloon frame: card players on the top deck, Dan wandering about underneath.
            float[] t2 = WestKit.Rotten(m, 124, 6, 10, 2);
            m.Target("west_outlaw", 122, t2[1]).Sit();
            m.Target("west_outlaw", 126, t2[1]).Sit().Bark("Deal me out. I got a feelin'.");
            m.Guard("west_bomber", 124, 6).Patrol(121, 127);

            // The hotel: the Deacon on the top floor, whiskey in the lobby, and an ore cart up the hill behind.
            float[] t3 = WestKit.Rotten(m, 160, 6, 8, 3);
            m.Target("west_heavy", 160, t3[2]).Bark("I have buried faster men than you, pilgrim.");
            m.Prop("whiskey_barrel", 157.6f, 6).Hp(5);
            m.Prop("whiskey_barrel", 158.6f, 6).Hp(5);
            WestKit.CartOnSlope(m, 206, 14, 26.57f, 211.5f, 19.5f);

            m.Coins(34, 22, 58, 20, 5);
            m.Boost(44, 25).Focus(88, 20).Boost(108, 19).Focus(142, 21);
            m.Relic(101, 8.6f);                                   // inside the assay office, through the window

            m.Decor("gallows", 84, 6).Decor("wanted_poster", 93.6f, 8.4f, 1f, 1).Decor("tumbleweed", 76, 6).Decor("tumbleweed", 140, 6)
             .Decor("cow_skull", 110, 6).Decor("bones", 146, 6).Decor("hitching_post", 114, 6).Decor("windmill", 178, 6, 1.3f, -2)
             .Decor("trough", 134, 6).Decor("saloon_doors", 119.6f, 6, 1f, 1).Decor("bush", 12, 14).Decor("rock_small", 222, 22);
            m.Wildlife("vulture", 160, 22, 3).Wildlife("rattlesnake", 104, 6, 2).Wildlife("armadillo", 48, 6, 1);

            m.Optional(OptKind.EnvironmentKills, 3).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 14 — the flooded stope. Two grizzlies, a rope bridge over a sump, an incline with a cart on it.</summary>
        public static MissionDef ClaimJumper()
        {
            var m = new MissionBuilder("Claim Jumper", MissionType.Hunt)
                .Summary("Mrs Thorne bought a silver mine cheap. It came with two grizzlies and a great deal of water.")
                .Size(250, 70).Archer(8, 40).Quiver(5).Time(TimeOfDay.Interior)
                .Brief("client", "I have acquired the Lucky Strike from Calloway's receivers at four cents on the dollar. I now understand the price.")
                .Brief("hero", "Two of them this time.")
                .Brief("client", "A sow on the bridge over the sump and a boar on the far bench. The sump is forty feet of water. The roof is the usual.")
                .Brief("hero", "The bridge is rope and there is a powder barrel at the end of it. You people cannot leave the stuff alone.")
                .Outro("hero", "The Lucky Strike is vacant. One tenant left by the sump and one under the ceiling. I have asked not to be sent a third.")
                .Hint("Whatever falls in the sump stays there. Break the bridge under one bear; drop the roof, a rock or the ore cart on the other.");

            // Hillside, a short adit, then the stope: middle bench, sump, far bench, and an incline climbing away.
            m.Ground(-10, 40, 80, 40, 80, 24, 124, 24, 124, 6, 140, 6, 140, 24, 200, 24, 240, 40, 260, 40);
            m.Ceiling(40, 47, 70, 47, 70, 60, 160, 60, 200, 36, 240, 52, 260, 52);
            m.Water(124, 6, 140, 16);

            // The sow, on the bridge. Powder at the near end, a loose rock in the roof above.
            m.RopeBridge(124, 140, 24, 5);
            m.Target("west_bear", 132, 24).Patrol(126, 138);
            m.Prop("tnt_barrel", 122.4f, 24).Hp(5);
            WestKit.LooseRock(m, 132, 57, true);
            m.Hang("oil_lamp", 106, 60, 30);

            // The boar, on the far bench, pacing under a long propped slab (inside the props, so he
            // never shoulders them over himself); a loose rock past the slab; the cart on the incline.
            m.Target("west_bear", 175, 24).Patrol(168, 182);
            WestKit.TallProp(m, 164.75f, 24);
            WestKit.TallProp(m, 185.25f, 24);
            m.Box(Mat.Stone, 175, 29.5f, 21, 1.2f).Heavy();
            WestKit.LooseRock(m, 190, 40.2f);
            WestKit.CartOnSlope(m, 226, 34.4f, 21.8f, 231.5f, 48.4f);

            // The prospectors' abandoned camp on the middle bench.
            m.Prop("crate", 92, 24);
            m.Prop("crate", 93.1f, 24);
            m.Prop("barrel", 96, 24);
            m.Prop("sack", 99, 24);
            m.Prop("mine_cart", 86, 24);

            m.Coins(42, 43.5f, 66, 43.5f, 5);
            m.Boost(56, 44).Focus(96, 42).Focus(150, 40).Boost(112, 36);
            m.Relic(246, 45);                                     // at the head of the incline, past the cart

            m.Decor("rail_signal", 34, 40).Decor("bush", 16, 40).Decor("barrel_cactus", 26, 40).Decor("bones", 104, 24)
             .Decor("bones", 160, 24).Decor("cow_skull", 184, 24).Decor("rope_coil", 118, 24).Decor("rock_small", 146, 24)
             .Decor("rock_small", 110, 24).Decor("wanted_poster", 39.4f, 42, 1f, 1);
            m.Wildlife("vulture", 20, 50, 2).Wildlife("rattlesnake", 90, 24, 1).Wildlife("armadillo", 12, 40, 1);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 15 — the canyon road. A bagman and his escort walking out of the territory behind a powder coach.</summary>
        public static MissionDef StageFright()
        {
            var m = new MissionBuilder("Stage Fright", MissionType.Ambush)
                .Summary("Calloway's bagman is walking the county's deeds out through Coffin Canyon. He must not reach the pass.")
                .Size(280, 64).Archer(8, 40).Quiver(5).Time(TimeOfDay.Day).Weather(Weather.Dust)
                .Brief("client", "Calloway is moving the deeds to Santa Fe. His bagman has them sewn in his coat and is leaving by Coffin Canyon with two guns, a coach and Dan.")
                .Brief("hero", "On foot?")
                .Brief("client", "The coach is full of blasting powder for the pass. Nobody will sit on it. I would count that as the first sensible decision in this Territory.")
                .Brief("hero", "A rock arch, a rope bridge, a cliff that is mostly loose. It is as if the road wished them ill.")
                .Outro("hero", "The deeds are at the bottom of Coffin Canyon with the coat and most of the bagman. Mrs Thorne asked if they were legible.")
                .Hint("They run once alarmed, so make the first arrow count. Rocks hang under the arch and the cliff; the bridge has two ropes.");

            m.Ground(-10, 40, 24, 40, 36, 12, 138, 12, 138, 1, 154, 1, 154, 12, 290, 12);

            // Rock arch over the road, with loose keystones.
            m.Block(Mat.Stone, 92, 26, 112, 31);
            m.Backdrop(Mat.Stone, 92, 12, 92, 26, 95, 26, 95, 12);
            m.Backdrop(Mat.Stone, 109, 12, 109, 26, 112, 26, 112, 12);
            WestKit.LooseRock(m, 98, 24.2f);
            WestKit.LooseRock(m, 106, 24.2f);

            // Rope bridge over the ravine.
            m.RopeBridge(138, 154, 12, 5);

            // The overhanging cliff past the bridge.
            m.Block(Mat.Stone, 186, 27, 216, 44);
            m.Backdrop(Mat.Stone, 210, 12, 210, 27, 216, 27, 216, 12);
            WestKit.LooseRock(m, 191, 24, true);
            WestKit.LooseRock(m, 199, 25.2f);
            WestKit.LooseRock(m, 206, 24, true);

            // The pass: a wind funnel.
            m.Wind(236, 12, 266, 44, -10, 0);

            // The party walks ahead of the powder coach at its pace until they have a reason to run.
            // (Behind it, they walked into its cargo when it parked at the bridge.)
            var coach = m.Prop("wagon", 72, 12).Path(1.6f, LoopMode.Once, 131, 12.8f);
            m.Prop("tnt_barrel", 71.4f, 13.6f).Hp(5).On(coach);
            m.Prop("tnt_barrel", 72.6f, 13.6f).Hp(5).On(coach);
            m.Target("west_gunslinger", 83, 12).March(274, 0, 1.6f).Bark("Arrow! That's an arrow! Run, you fools!");
            m.Target("west_heavy", 80.5f, 12).March(274, 0, 1.6f).Bark("The coat stays on.");
            m.Guard("west_bomber", 78, 12).March(274, 0, 1.6f);
            m.Target("west_gunslinger", 75.5f, 12).March(274, 0, 1.6f);

            m.Coins(30, 36, 58, 22, 6);
            m.Boost(64, 30).Focus(104, 20).Boost(126, 22).Focus(166, 22).Boost(178, 20).Focus(224, 22);
            m.Relic(146, 2.6f);                                   // the bottom of the ravine, under the bridge

            m.Decor("bush", 14, 40).Decor("barrel_cactus", 20, 40).Decor("rock_small", 44, 12).Decor("cow_skull", 58, 12)
             .Decor("bones", 120, 12).Decor("tumbleweed", 164, 12).Decor("barrel_cactus", 172, 12).Decor("rock_small", 226, 12)
             .Decor("rail_signal", 268, 12).Decor("bush", 254, 12).Decor("rope_coil", 136, 12).Decor("bones", 144, 1);
            m.Wildlife("vulture", 150, 36, 4).Wildlife("rattlesnake", 160, 12, 2).Wildlife("armadillo", 50, 12, 1);

            m.Optional(OptKind.MultiKill, 2).Optional(OptKind.EnvironmentKills, 2);
            return m.Build();
        }

        /// <summary>Mission 16 — the rails at dawn. Three homesteaders roped to the line, four captors, and a train for a clock.</summary>
        public static MissionDef TiedUpAtPresent()
        {
            var m = new MissionBuilder("Tied Up at Present", MissionType.Rescue)
                .Summary("Three homesteaders are roped to Calloway's main line and the dawn freight is on time. Clear their captors.")
                .Size(300, 54).Archer(8, 16).Quiver(5).Time(TimeOfDay.Dawn).TimeLimit(38)
                .Brief("client", "The Hadleys would not sell their well, so Calloway's men have tied all three to his main line. The dawn freight does not stop. I checked the timetable.")
                .Brief("hero", "Four captors. One is on a trolley, one is up a hut on stilts, one is wearing a stove and one is Dan.")
                .Brief("client", "Dan walks right up to the Hadleys and back. Choose your moment or I lose three accounts.")
                .Brief("hero", "At home we simply hanged people. It was slower but nobody needed a timetable.")
                .Outro("hero", "The Hadleys are loose and the freight went through on time, over nothing in particular. Mr Hadley offered me his well. I declined.")
                .Hint("Clear all four captors before the freight arrives. Never shoot Dan near the track: wait until he walks back towards the hut.");

            m.Ground(-10, 16, 18, 16, 30, 6, 310, 6);

            // The trolley on its siding.
            var trolley = m.Box(Mat.Wood, 50, 6, 4, 0.8f).Unbreakable().Path(4, LoopMode.PingPong, 76, 6.4f).Dwell(1);
            m.Target("west_outlaw", 50, 6.8f).On(trolley).Bark("Can't hit what's movin', feather-boy.");
            m.Prop("crate", 51.4f, 6.8f).On(trolley);

            // The signal hut: a deck on two long props, an iron shutter facing the archer.
            WestKit.TallProp(m, 87.75f, 6);
            WestKit.TallProp(m, 92.25f, 6);
            m.Box(Mat.Wood, 90, 11.5f, 5, 0.4f).Flammable();
            m.Box(Mat.Metal, 88.2f, 11.9f, 0.3f, 2.4f).Unbreakable();
            m.Target("west_gunslinger", 90.4f, 11.9f).Bark("Freight's on time. You ain't.");

            // Dan, who walks from the hut to the Hadleys and back.
            m.Target("west_bomber", 104, 6).Patrol(98, 117);

            // The man in the stove, under the signal weight, and the Hadleys.
            m.Block(Mat.Wood, 110, 20, 124, 21);
            m.Backdrop(Mat.Wood, 110, 6, 110, 20, 111, 20, 111, 6);
            m.Backdrop(Mat.Wood, 123, 6, 123, 20, 124, 20, 124, 6);
            m.Hang("weight", 116.4f, 20, 6);
            m.Target("west_heavy", 116.4f, 6);
            m.Hostage("west_miner", 118.6f, 6).Sit().Bark("Not near us! Shoot him over yonder!");
            m.Hostage("west_miner", 120.2f, 6).Sit();
            m.Hostage("west_miner", 121.8f, 6).Sit();

            // The dawn freight: four metres a second, from the far end of the level.
            var f1 = WestKit.Car(m, 276, 6);
            var f2 = WestKit.Car(m, 285, 6);
            var f3 = WestKit.Car(m, 294, 6);
            WestKit.Roll(4, LoopMode.Once, -148, f1, f2, f3);
            m.Guard("west_outlaw", 276, 9).On(f1);
            m.Guard("west_outlaw", 286, 9).On(f2).Sit();

            m.Prop("barrel", 96, 6);
            m.Prop("crate", 84.6f, 6);

            m.Coins(30, 14, 46, 10, 4);
            m.Focus(64, 14).Focus(102, 16).Boost(140, 14).Focus(200, 14);
            m.Relic(90, 8.6f);                                    // under the signal hut, between its props

            m.Decor("rail_signal", 126, 6).Decor("rail_signal", 46, 6).Decor("rope_coil", 119.4f, 6, 1f, 1).Decor("barrel_cactus", 36, 6)
             .Decor("tumbleweed", 150, 6).Decor("cow_skull", 170, 6).Decor("bush", 190, 6).Decor("rock_small", 214, 6)
             .Decor("windmill", 236, 6, 1.3f, -2).Decor("bush", 12, 16).Decor("barrel_cactus", 254, 6).Decor("rail_signal", 264, 6);
            m.Wildlife("vulture", 120, 26, 3).Wildlife("armadillo", 160, 6, 1).Wildlife("rattlesnake", 40, 6, 1);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.Headshots, 2);
            return m.Build();
        }

        /// <summary>Mission 17 — the dam. Three sluice wheels: on the crest, behind a screen on the face, and up the outlet.</summary>
        public static MissionDef DamAndBlast()
        {
            var m = new MissionBuilder("Dam and Blast", MissionType.Sabotage)
                .Summary("Calloway has dammed Thorne Creek and camped his men in the dry bed. Open all three sluices.")
                .Size(260, 64).Archer(8, 44).Quiver(5).Time(TimeOfDay.Dusk).Weather(Weather.Rain)
                .Brief("client", "Calloway has put a dam across Thorne Creek. It is my creek. It has my late husband's name on it, and it is supposed to have water in it.")
                .Brief("hero", "Three sluice wheels. One on the crest, one on the face behind a screen, one up the outlet behind a man with a shield.")
                .Brief("client", "Turn any of them and the creek comes back, through his camp. Turn all three and it stays back.")
                .Brief("hero", "It is raining in a desert and I am to flood a valley with an arrow. I have stopped asking what day it is.")
                .Outro("hero", "Thorne Creek is a creek again. The camp has gone downstream to complain. Mrs Thorne watched the water for some time and said nothing about stock.")
                .Hint("Any wheel floods the camp, and water stops arrows: think about which wheel to turn last. The outlet wheel sits just above the flood.");

            m.Ground(-10, 44, 20, 44, 34, 8, 180, 8, 180, 30, 270, 30);

            // The dam: outlet tunnel at the base ending in a raised chamber, catwalk on the dry face, reservoir behind.
            m.Block(Mat.Stone, 170, 12.5f, 180, 40);
            m.Block(Mat.Stone, 176, 8, 180, 12.5f);
            m.Block(Mat.Stone, 172, 8, 176, 10.6f);
            m.Water(180, 30, 270, 37);
            m.Platform(Mat.Wood, 158, 170, 26, 1f);
            m.Block(Mat.Wood, 158, 26, 158.6f, 30.5f);

            // The flood: off until a wheel is turned.
            var flood = m.Water(34, 8, 170, 10.5f, -3).Off().Id("flood");
            m.Lever(176, 40).Objective().Does(flood, Verb.Enable);
            m.Lever(166, 26).Objective().Does(flood, Verb.Enable);
            m.Lever(174, 10.6f).Objective().Does(flood, Verb.Enable);

            m.Guard("west_bomber", 174, 40).Patrol(171, 179);
            m.Guard("west_gunslinger", 162, 26).Bark("He's on the rim! With a... what is that?");
            m.Guard("west_heavy", 168.6f, 8).Shield();
            WestKit.LooseRock(m, 168.9f, 15.5f);

            // The camp in the creek bed.
            m.Guard("west_outlaw", 120, 8).Patrol(112, 128);
            m.Guard("west_outlaw", 140, 8).Sit();
            m.Guard("west_heavy", 152, 8);
            m.Prop("wagon", 132, 8);
            m.Prop("tnt_barrel", 149.6f, 8).Hp(5);
            m.Prop("tnt_barrel", 150.6f, 8).Hp(5);
            m.Prop("crate_large", 144, 8);
            m.Prop("crate", 100, 8);
            m.Prop("crate", 101.1f, 8);
            m.Prop("barrel", 108, 8);

            // A rowing boat on the reservoir.
            m.Box(Mat.Wood, 200, 36.6f, 4, 0.9f).Static();

            m.Coins(34, 46, 60, 44, 4);
            m.Boost(46, 47).Focus(86, 42).Boost(122, 40).Focus(150, 36);
            m.Relic(200, 39.2f);                                  // over the boat, behind the dam

            m.Decor("bush", 12, 44).Decor("barrel_cactus", 18, 44).Decor("rock_small", 60, 8).Decor("bones", 74, 8)
             .Decor("cow_skull", 90, 8).Decor("hitching_post", 126, 8).Decor("trough", 136, 8).Decor("rope_coil", 160, 26)
             .Decor("rock_small", 116, 8).Decor("tumbleweed", 82, 8).Decor("rail_signal", 178.6f, 40);
            m.Wildlife("vulture", 150, 50, 3).Wildlife("rattlesnake", 66, 8, 1).Wildlife("armadillo", 96, 8, 1);

            m.Optional(OptKind.AllHostiles).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 18 — the telegraph. Four relays on a line that runs over two canyons: fly the wire, or work the pole switches.</summary>
        public static MissionDef WireFraud()
        {
            var m = new MissionBuilder("Wire Fraud", MissionType.Sabotage)
                .Summary("Calloway's private telegraph is calling in every gun west of Santa Fe. Break all four relays.")
                .Size(330, 72).Archer(10, 30).Quiver(5).Time(TimeOfDay.Day).Weather(Weather.Dust)
                .Brief("client", "Calloway has stopped sending lawyers and started sending telegrams. Every hired gun in three territories is being offered a ticket here.")
                .Brief("hero", "He shouts down a wire and men hear it in another country. And you people stared at my bow.")
                .Brief("client", "Four glass relays keep that line alive. Break them. There is a knife switch at the foot of each relay pole if you would rather not fly the wire.")
                .Brief("hero", "I would rather fly the wire.")
                .Outro("hero", "The wire is quiet. Somewhere a great many gunmen are waiting for a second telegram. I find that restful.")
                .Hint("Glass relays shatter and the arrow flies on: one arrow can take several. Winds rise in the first canyon and fall in the second.");

            m.Ground(-10, 30, 56, 30, 62, 8, 88, 8, 88, 2.5f, 91, 2.5f, 91, 8, 104, 8, 110, 26, 168, 26, 174, 6, 226, 6, 232, 34, 340, 34);

            // Nine poles. Every pole carries the wire; poles 2, 4, 6 and 8 carry a tall glass relay
            // (1.6 m), so an arrow riding the wire a little high or low still takes it.
            float[] px = { 40, 75, 116, 150, 185, 218, 240, 270, 300 };
            float[] pBase = { 30, 8, 26, 26, 6, 6, 34, 34, 34 };
            float[] pTop = { 40, 40, 40, 40, 42, 44, 46, 46, 46 };
            var heads = new PieceRef[px.Length];
            for (int i = 0; i < px.Length; i++)
            {
                m.Block(Mat.Wood, px[i] - 0.3f, pBase[i], px[i] + 0.3f, pTop[i]);
                bool relay = i % 2 == 1;
                heads[i] = relay
                    ? m.Box(Mat.Glass, px[i], pTop[i], 0.9f, 1.6f).Static().Fragile().Hp(3).Objective()
                    : m.Box(Mat.Wood, px[i], pTop[i], 1.4f, 0.3f).Static().Hp(5);
                if (i > 0) m.Rope(heads[i - 1], heads[i - 1].X, heads[i - 1].Y, heads[i], heads[i].X, heads[i].Y).Slack(0.03f);
            }

            // The low road: a knife switch at the foot of each relay pole.
            m.Lever(76.4f, 8).Does(heads[1], Verb.Break);
            m.Lever(152.6f, 26).Does(heads[3], Verb.Break);
            m.Platform(Mat.Stone, 218.4f, 221, 7.8f, 0.8f);      // a dry footing for the knife switch, above the creek
            m.Lever(219.6f, 7.8f).Does(heads[5], Verb.Break);
            m.Lever(272.6f, 34).Does(heads[7], Verb.Break);

            // Canyon weather.
            m.Wind(62, 8, 104, 62, 0, 9);
            m.Wind(174, 7.2f, 226, 62, 0, -9);
            m.Wind(232, 34, 330, 62, -6, 0);
            m.Water(174, 5, 226, 7.2f, 2);

            // Calloway's linemen.
            m.Platform(Mat.Wood, 145.6f, 149.7f, 36, 1f);
            m.Guard("west_outlaw", 147.6f, 36).Bark("Wire's hummin'. No, that ain't the wire.");
            m.Guard("west_gunslinger", 156, 26);
            m.Prop("crate", 158.5f, 26);
            m.Prop("barrel", 159.7f, 26);
            m.Guard("west_bomber", 262, 34).Patrol(256, 268);
            m.Guard("west_heavy", 296, 34);

            // The telegraph office at the end of the line.
            m.Building(Mat.Wood, 304, 320, 34, 1, 5f);
            m.Backdrop(Mat.Wood, 304.6f, 34, 304.6f, 38.5f, 319.4f, 38.5f, 319.4f, 34);
            m.Civilian("west_miner", 312, 34).Sit().Bark("I only work the key! I don't read 'em!");
            m.Prop("crate", 316, 34);
            m.Prop("oil_lamp", 316, 35);

            m.Coins(44, 41.5f, 70, 41.5f, 5);
            m.Coins(190, 44.5f, 214, 45.5f, 4);
            // A Boost before each relay; Focus after the first two, right behind relay 3 for the climb
            // into the mesa headwind, and on the run-in to relay 4.
            m.Boost(58, 42).Focus(96, 42).Boost(132, 42).Focus(168, 43).Boost(201, 45).Focus(224, 45).Boost(255, 48).Focus(263, 47);
            m.Relic(89.5f, 4);                                    // down a slot in the floor of the first canyon

            m.Decor("bush", 22, 30).Decor("barrel_cactus", 30, 30).Decor("rock_small", 70, 8).Decor("bones", 98, 8)
             .Decor("cow_skull", 126, 26).Decor("tumbleweed", 138, 26).Decor("rock_small", 196, 7.2f).Decor("bush", 246, 34)
             .Decor("wanted_poster", 304.8f, 36, 1f, 1).Decor("hitching_post", 290, 34).Decor("rail_signal", 324, 34).Decor("barrel_cactus", 282, 34);
            m.Wildlife("vulture", 90, 52, 4).Wildlife("vulture", 200, 54, 3).Wildlife("rattlesnake", 120, 26, 1).Wildlife("armadillo", 250, 34, 1);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.CutRopes, 4);
            return m.Build();
        }

        /// <summary>Mission 19 — the depot. Powder up two flights of steps, three stockpiles, and two gaps a hanging crate can fill.</summary>
        public static MissionDef EverythingMustGo()
        {
            var m = new MissionBuilder("Everything Must Go", MissionType.Siege)
                .Summary("Calloway's depot is three terraces of stock with powder stacked up the steps between. Clearance sale.")
                .Size(240, 66).Archer(10, 30).Quiver(5).Time(TimeOfDay.Night).Weather(Weather.Embers)
                .Brief("client", "Calloway's depot. Everything he has not yet sold this Territory is on those three terraces. I intend to be the only shop in it by morning.")
                .Brief("hero", "There is a powder barrel on every step.")
                .Brief("client", "It saves carrying. There are two gaps in the line, each with a crate of dynamite on a hoist above it. I should not need to draw you a picture.")
                .Brief("hero", "You have drawn me a picture. It is on the back of an invoice.")
                .Outro("hero", "The depot has been marked down to nothing. It burned in order, bottom to top, like a ledger.")
                .Outro("client", "He has one asset left. It has wheels, and he is on it.")
                .Hint("Powder sets off powder within a few metres. Cut a hoist rope and its crate fills the gap below; one arrow can cut both.");

            // Hill for the archer, lower yard, steps, middle terrace, steps, upper terrace.
            m.Ground(-10, 30, 22, 30, 34, 6,
                100, 6, 100, 8, 102.2f, 8, 102.2f, 10, 104.4f, 10, 104.4f, 12, 106.6f, 12, 106.6f, 14, 108.8f, 14, 108.8f, 16, 111, 16, 111, 18, 113.2f, 18, 113.2f, 20,
                148, 20, 148, 22, 150.2f, 22, 150.2f, 24, 152.4f, 24, 152.4f, 26, 154.6f, 26, 154.6f, 28, 156.8f, 28, 156.8f, 30, 159, 30, 159, 32, 161.2f, 32, 161.2f, 34,
                250, 34);

            // Lower yard: stockpile one, and the powder line to the first steps.
            m.Prop("crate_large", 90, 6).Hp(20).Objective();
            m.Prop("crate", 88.2f, 6);
            m.Prop("crate", 90, 7.6f);
            Powder(m, 92.4f, 6);
            Powder(m, 95.4f, 6);
            Powder(m, 98.4f, 6);
            for (int i = 0; i < 6; i++) Powder(m, 101.1f + i * 2.2f, 8 + i * 2);

            // Middle terrace: the line, a gap under the first hoist, stockpile two, the line again.
            Powder(m, 115.3f, 20);
            Powder(m, 118.4f, 20);
            m.Block(Mat.Wood, 117, 31, 127, 32);
            m.Backdrop(Mat.Wood, 117, 20, 117, 31, 117.8f, 31, 117.8f, 20);
            m.Backdrop(Mat.Wood, 126.2f, 20, 126.2f, 31, 127, 31, 127, 20);
            m.Hang("dynamite", 122, 31, 5);
            Powder(m, 125.6f, 20);
            Powder(m, 128.4f, 20);
            m.Prop("crate_large", 131, 20).Hp(20).Objective();
            m.Prop("crate", 131, 21.6f);
            Powder(m, 133.6f, 20);
            Powder(m, 137, 20);
            Powder(m, 140.4f, 20);
            Powder(m, 143.8f, 20);
            Powder(m, 146.8f, 20);
            for (int i = 0; i < 6; i++) Powder(m, 149.1f + i * 2.2f, 22 + i * 2);

            // Upper terrace: the line, a gap under the second hoist, stockpile three.
            Powder(m, 163.3f, 34);
            Powder(m, 166.4f, 34);
            m.Block(Mat.Wood, 165, 45, 175, 46);
            m.Backdrop(Mat.Wood, 165, 34, 165, 45, 165.8f, 45, 165.8f, 34);
            m.Backdrop(Mat.Wood, 174.2f, 34, 174.2f, 45, 175, 45, 175, 34);
            m.Hang("dynamite", 170, 45, 5);
            Powder(m, 173.6f, 34);
            Powder(m, 176.6f, 34);
            m.Prop("crate_large", 179.2f, 34).Hp(20).Objective();
            m.Prop("crate", 179.2f, 35.6f);
            Powder(m, 181.6f, 34);

            // Staff.
            m.Guard("west_heavy", 70, 6);
            m.Guard("west_heavy", 72.4f, 6).Bark("Boss said watch the stock. Stock's fine.");
            m.Guard("west_bomber", 76, 6).Patrol(74, 86);
            m.Prop("torch", 68, 6);
            m.Guard("west_outlaw", 52, 6).Patrol(44, 64);
            m.Guard("west_gunslinger", 138.6f, 20).Bark("Who's sellin' tickets to this?");
            m.Guard("west_outlaw", 186, 34).Patrol(184, 196);
            m.Guard("west_heavy", 200, 34);

            // The dispatch office at the top, sealed but for a window.
            m.Block(Mat.Wood, 210, 34, 210.6f, 35.8f);
            m.Prop("glass_pane", 210.3f, 35.8f);
            m.Block(Mat.Wood, 210, 38.2f, 210.6f, 40);
            m.Block(Mat.Wood, 210, 39.4f, 224, 40);
            m.Block(Mat.Wood, 223.4f, 34, 224, 40);
            m.Backdrop(Mat.Wood, 210.6f, 34, 210.6f, 39.4f, 223.4f, 39.4f, 223.4f, 34);
            m.Prop("crate", 218, 34);
            m.Prop("sack", 219.4f, 34);

            m.Coins(30, 34, 60, 32, 5);
            m.Boost(48, 34).Focus(84, 30).Boost(104, 30).Focus(136, 34).Boost(146, 38).Focus(190, 42);
            m.Relic(220, 37);                                     // inside the dispatch office, through the window

            m.Decor("rail_signal", 40, 6).Decor("hitching_post", 58, 6).Decor("trough", 80, 6).Decor("wanted_poster", 209.6f, 36.4f, 1f, 1)
             .Decor("rope_coil", 120, 20).Decor("rope_coil", 168, 34).Decor("windmill", 232, 34, 1.3f, -2).Decor("bush", 14, 30)
             .Decor("barrel_cactus", 20, 30).Decor("cow_skull", 46, 6).Decor("rail_signal", 204, 34).Decor("tumbleweed", 228, 34);
            m.Wildlife("vulture", 130, 50, 3).Wildlife("rattlesnake", 38, 6, 1).Wildlife("armadillo", 62, 6, 1);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.ChainReaction, 6);
            return m.Build();
        }

        /// <summary>A blasting-powder barrel that any arrow, however tired, will set off.</summary>
        private static PieceRef Powder(MissionBuilder m, float x, float baseY) => m.Prop("tnt_barrel", x, baseY).Hp(5);
    }
}
