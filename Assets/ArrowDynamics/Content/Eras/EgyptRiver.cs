using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Pyramid Schemes missions 11–15: water, sand and the river. Three dykes over the Treasury's
    /// quarry, a colossus with a loose head, a tomb on a time limit, the gold barge under the cliff
    /// temples and two crocodiles in the irrigation channels.
    /// </summary>
    public static class EgyptRiver
    {
        /// <summary>Mission 11 — three quarry pits, each behind an earth dyke with a sluice board. Open all three.</summary>
        public static MissionDef SeasonalAdjustment()
        {
            var m = new MissionBuilder("Seasonal Adjustment", MissionType.Sabotage)
                .Summary("The Treasury has dug three quarry pits below the reservoirs. The flood is due. Bring it forward.")
                .Size(110, 40).Archer(8, 14).Quiver(4).Time(TimeOfDay.Day)
                .Brief("client", "The Treasury has opened three quarry pits of its own, below the reservoirs, each behind a dyke with a sluice in it.")
                .Brief("hero", "Below the reservoirs. On purpose.")
                .Brief("client", "The inundation comes every year. The Treasury has decided that this year it will not. I have decided it should be early.")
                .Brief("hero", "Strike plate on each sluice, down in each pit. Three shots into three holes.")
                .Outro("hero", "Three pits, three ponds. The ibises have moved in already. The Treasury will be invoicing them by morning.")
                .Hint("A sluice opens when its strike plate is hit. The plate is low on the board, down in the pit.");

            m.Ground(-10, 14, 20, 14, 24, 6, 28, 6, 28, 2, 36, 2, 36, 7, 38, 7, 38, 2, 44, 2, 44, 6, 48, 6, 48, 2, 56, 2, 56, 7, 58, 7, 58, 2,
                     64, 2, 64, 6, 68, 6, 68, 2, 76, 2, 76, 7, 78, 7, 78, 2, 84, 2, 84, 6, 120, 6);

            // Each pit: the reservoir beyond its dyke, a flood waiting to be let in, and a sluice board.
            float[] pits = { 28, 48, 68 };
            for (int i = 0; i < 3; i++)
            {
                float x0 = pits[i];
                m.Water(x0 + 10, 2, x0 + 16, 6.5f);
                var flood = m.Water(x0, 2, x0 + 8, 6.5f).Off();
                EgyptKit.Sluice(m, x0 + 7.75f, 2, flood).Objective();
            }

            m.Guard("egy_medjay", 31, 2).Busy();
            m.Guard("egy_overseer", 51, 2).Patrol(49.5f, 53.5f).Bark("Dry as a ledger. Dig.");
            m.Guard("egy_medjay", 71, 2).Sit();
            m.Guard("egy_medjay", 46, 6).Sentry();
            m.Civilian("egy_labourer", 95, 6).Patrol(90, 100).Bark("The flood's always late. This year it's early. Nobody tells me anything.");
            m.Prop("grain_jar", 25.5f, 6);

            m.Focus(40, 18);
            m.Coins(30, 10, 34, 8, 3);
            m.Coins(50, 12, 54, 9, 3);
            m.Coins(70, 13, 74, 10, 3);
            m.Relic(105, 7.2f);

            m.Decor("palm_tree", 4, 14, 1f, -2).Decor("papyrus_reeds", 41, 6, 1f, -1).Decor("papyrus_reeds", 61, 6, 1f, -1).Decor("papyrus_reeds", 81, 6, 1f, -1)
             .Decor("mud_hut", 98, 6, 1f, -2).Decor("palm_tree", 90, 6, 1.1f, -2).Decor("brick_stack", 66, 6);
            m.Wildlife("ibis", 88, 6, 3).Wildlife("ibis", 102, 6, 2).Wildlife("scarab", 14, 14, 2);

            m.Optional(OptKind.EnvironmentKills, 3).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 12 — a colossus whose head was fitted in a hurry, over a priest in a covered shrine.</summary>
        public static MissionDef HeadOfState()
        {
            var m = new MissionBuilder("Head of State", MissionType.Assassination)
                .Summary("A Treasury priest prays in a covered shrine at the feet of a colossus whose head was fitted in a hurry.")
                .Size(110, 46).Archer(8, 10).Quiver(4).Time(TimeOfDay.Day)
                .Brief("client", "The Treasury's high priest prays every morning in a covered shrine at the feet of the new colossus. He prays for my audit.")
                .Brief("hero", "Covered from me, then.")
                .Brief("client", "Covered from above by a timber roof. The colossus's head was put on in a week, to be ready for a festival. I was not consulted.")
                .Brief("hero", "His crook's in the way from here. I'll go over it, or off the sun-mirror behind his ear.")
                .Brief("client", "His deputy keeps the temple's lamp oil on the balcony across the court. You may as well.")
                .Outro("hero", "The head came off at the second attempt. The first attempt was the festival.")
                .Hint("The colossus's head sits half off its shoulders. Its raised crook guards it from the front, not from above or behind.");

            m.Ground(-10, 10, 20, 10, 24, 6, 120, 6);

            // The colossus: legs, kilt and torso in solid stone. Its great crook is planted upright at
            // the shrine's door, between the face and anyone shooting from the road.
            m.Block(Mat.Stone, 57, 6, 59, 13);
            m.Block(Mat.Stone, 65, 6, 67, 13);
            m.Block(Mat.Stone, 57, 13, 67, 20);
            m.Block(Mat.Stone, 51, 9.3f, 52, 23);
            EgyptKit.Loose(m, "colossus_head", 57, 20, -1, 0.4f);
            m.Backdrop(Mat.Wood, 61.3f, 20, 61.3f, 22.3f, 61.6f, 22.3f, 61.6f, 20);
            EgyptKit.Mirror(m, 60.4f, 23.4f, 20);

            // The shrine at its feet: a screen at the front and a timber roof.
            m.Block(Mat.Stone, 51.4f, 6, 52, 9.3f);
            m.Box(Mat.Wood, 54.5f, 9.3f, 5f, 0.4f).Static().Hp(12).Flammable();
            m.Target("egy_priest", 55.2f, 6).Busy().Bark("Let the books of Khentet be opened, and found wanting.");
            m.Prop("fire_bowl", 53, 6);

            // The deputy's balcony across the court, and the temple's lamp oil.
            m.Block(Mat.Stone, 82, 6, 83, 12);
            m.Platform(Mat.Stone, 82, 90, 12.5f, 1f);
            m.Target("egy_priest", 87, 12.5f).Patrol(86, 89).Bark("Four jars of oil. Three on the books.");
            m.Prop("oil_jar", 84, 12.5f);
            m.Prop("oil_jar", 84.7f, 12.5f);

            m.Guard("egy_medjay", 71, 6).Patrol(69, 76);
            m.Guard("egy_bodyguard", 79, 6).Sentry();
            m.Civilian("egy_labourer", 36, 6).Patrol(30, 42).Bark("Festival's over. Head's still up. That's a first.");

            m.Focus(44, 24);
            m.Coins(46, 28, 54, 30, 3);
            m.Coins(70, 18, 80, 20, 3);
            m.Relic(88.5f, 7.2f);

            m.Decor("palm_tree", 4, 10, 1f, -2).Decor("lotus_column", 74, 6, 1f, -2).Decor("lotus_column", 96, 6, 1f, -2).Decor("sun_banner", 82.5f, 12, 1f, -1)
             .Decor("hieroglyphs", 62, 15, 1.2f, -2).Decor("canopic_jars", 92, 6).Decor("sphinx_statue", 104, 6, 1f, -2).Decor("pottery", 27, 6);
            m.Wildlife("ibis", 40, 6, 3).Wildlife("desert_cat", 95, 6).Wildlife("scarab", 14, 10, 2);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }

        /// <summary>Mission 13 — three masons in a tomb filling with sand: two ropes and a pin, against the clock.</summary>
        public static MissionDef SandTimer()
        {
            var m = new MissionBuilder("Sand Timer", MissionType.Rescue)
                .Summary("Three masons are locked in a tomb as the sand comes in. Two hang on ropes; the third needs a pin knocked out.")
                .Size(100, 40).Archer(8, 8).Quiver(5).Time(TimeOfDay.Interior).TimeLimit(55)
                .Brief("client", "The Treasury has had three of my masons hung in cages in the old tomb, and opened the sand chutes. Sand fills a tomb in about a minute.")
                .Brief("hero", "That seems quick.")
                .Brief("client", "It was designed by my masons. They are very good. Two cages hang in the open halls. The third is sealed in, with a pin in the floor that opens it.")
                .Brief("hero", "And the pin's under the skylight, with a sun-mirror on the roof. Your masons think of everything.")
                .Outro("hero", "Three masons out with sand in their ears. They want to know who designed the chutes. I didn't have the heart.")
                .Hint("Cages burst open when they drop three metres onto stone. The sun-mirror over the skylight turns an arrow straight down.");

            m.Ground(-10, 8, 20, 8, 24, 4, 110, 4);

            // The tomb's halls: an open bay, a bay behind a screen with a slot in it, a sealed bay with a skylight.
            m.Block(Mat.Stone, 30, 16, 70, 17);
            m.Block(Mat.Stone, 72, 16, 93, 17);
            m.Block(Mat.Stone, 92, 4, 93, 16);
            m.Block(Mat.Stone, 44, 4, 45, 13);
            m.Block(Mat.Stone, 44, 14.6f, 45, 16);
            m.Block(Mat.Stone, 61, 4, 62, 16);
            m.Backdrop(Mat.Stone, 30, 4, 30, 16, 92, 16, 92, 4);

            var cage1 = m.Hang("cage", 38, 16, 3.6f);
            m.Captive("egy_labourer", cage1).Bark("I'd like to formally withdraw from this tomb.");
            var cage2 = m.Hang("cage", 53, 16, 3.2f);
            m.Captive("egy_labourer", cage2).Bark("Is that sand? That's sand.");

            m.Backdrop(Mat.Wood, 72.2f, 17, 72.2f, 17.6f, 72.5f, 17.6f, 72.5f, 17);
            EgyptKit.Mirror(m, 71, 18.6f, 40);
            var cage3 = m.Prop("cage", 82, 4);
            m.Captive("egy_labourer", cage3).Bark("The pin. Under the skylight. I built it, I know.");
            m.Button(71.4f, 4.4f).Does(cage3, Verb.Release);
            m.Button(72.3f, 4.4f).Does(cage3, Verb.Release);

            m.Guard("egy_priest", 33, 4).Sentry().Bark("The tomb is sealed by order. The order is sealed too.");
            m.Guard("egy_medjay", 87, 4).Patrol(85, 90);
            m.Prop("sarcophagus", 57, 4);

            m.Focus(40, 20);
            m.Coins(32, 12, 36, 14, 3);
            m.Coins(64, 20, 70, 21, 3);
            m.Relic(90.5f, 5.2f);

            m.Decor("hieroglyphs", 37, 8, 1f, -2).Decor("hieroglyphs", 53, 8, 1f, -2).Decor("hieroglyphs", 78, 9, 1.2f, -2).Decor("sun_banner", 31, 16, 1f, -1)
             .Decor("canopic_jars", 59, 4).Decor("palm_tree", 4, 8, 1f, -2).Decor("pottery", 26, 4);
            m.Wildlife("scarab", 48, 4, 3).Wildlife("desert_cat", 14, 8);

            m.Optional(OptKind.ArrowsAtMost, 3).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 14 — the gold barge down the river, under a statue, a hopper and a jetty of lamp oil.</summary>
        public static MissionDef CashFlow()
        {
            var m = new MissionBuilder("Cash Flow", MissionType.Ambush)
                .Summary("The Treasury's gold barge sails past the cliff temples at noon. Its paymaster and his overseer are on deck.")
                .Size(150, 46).Archer(8, 22).Quiver(4).Time(TimeOfDay.Day).TimeLimit(45)
                .Brief("client", "The Treasury pays its men from a gold barge that comes downriver at noon. Its paymaster and his overseer ride on deck, counting.")
                .Brief("hero", "And under the cliff temples on the way.")
                .Brief("client", "A statue of the Pharaoh on a ledge, not well secured. A hopper of sand on a rope bridge. A jetty where the temples keep their lamp oil.")
                .Brief("hero", "Three chances before it's out of range. Plenty.")
                .Outro("hero", "The barge came out the other side of the gorge with its gold and no paymaster. It'll be a quiet payday. Quieter.")
                .Hint("Things that fall from the cliffs land on the deck if they're timed. Once the barge is past the jetty it's gone.");

            m.Ground(-10, 22, 18, 22, 21, 2, 160, 2);
            m.Water(21, 2, 160, 6);

            // The barge, its paymaster, his overseer and a guard.
            var barge = m.Prop("nile_barge", 28, 5.4f).Path(2.6f, LoopMode.Once, 150, 6);
            m.Target("egy_scribe", 26, barge.Top).On(barge).Bark("Forty, forty-one, one for me, forty-two.");
            m.Target("egy_overseer", 30, barge.Top).On(barge).Bark("I saw that.");
            m.Guard("egy_medjay", 31.2f, barge.Top).On(barge);
            m.Prop("grain_jar", 24.8f, barge.Top).On(barge);

            // A ledge on the cliff with a statue of the Pharaoh at its very edge.
            m.Backdrop(Mat.Stone, 44, 17, 44, 30, 52, 30, 52, 17);
            m.Block(Mat.Stone, 44, 17, 52, 18);
            EgyptKit.Loose(m, "pharaoh_statue", 52, 18, 1, 0.35f);

            // A rope bridge between two crags, with a hopper hung under it.
            m.Block(Mat.Stone, 62, 16, 65, 30);
            m.Block(Mat.Stone, 75, 16, 78, 30);
            m.Block(Mat.Wood, 65, 15.6f, 75, 16);
            m.Hang("sand_hopper", 70, 15.6f, 2f);

            // The temples' jetty and its lamp oil.
            m.Block(Mat.Stone, 92, 2, 93, 10);
            m.Platform(Mat.Wood, 88, 93, 10, 0.4f);
            m.Prop("oil_jar", 90.4f, 10);
            m.Prop("oil_jar", 91.1f, 10);
            m.Prop("oil_jar", 90.75f, 10.9f);
            m.Civilian("egy_labourer", 76.5f, 30).Sit().Bark("The oil's for the gods. The gods aren't fussy.");

            m.Focus(40, 30);
            m.Coins(54, 25, 60, 23, 3);
            m.Coins(80, 20, 88, 16, 3);
            m.Relic(48, 19.2f);

            m.Decor("palm_tree", 4, 22, 1f, -2).Decor("sun_banner", 47, 18, 1f, -1).Decor("hieroglyphs", 48, 22, 1.2f, -2).Decor("papyrus_reeds", 100, 2, 1f, -1)
             .Decor("obelisk_small", 62.5f, 30, 0.8f, -2).Decor("lotus_column", 108, 2, 1f, -2).Decor("palm_tree", 128, 2, 1.1f, -2);
            m.Wildlife("ibis", 46, 18, 2).Wildlife("ibis", 63.5f, 30, 2).Wildlife("scarab", 12, 22, 2);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }

        /// <summary>Mission 15 — two crocodiles on the channel banks: a shaduf's counterweight and a trapdoor over spikes.</summary>
        public static MissionDef PestControl()
        {
            var m = new MissionBuilder("Pest Control", MissionType.Hunt)
                .Summary("Two of Sobek's Darling's relatives have moved into Khentet's irrigation channels, and into her labourers.")
                .Size(110, 40).Archer(8, 10).Quiver(5).Time(TimeOfDay.Dawn)
                .Brief("client", "Two crocodiles have moved into my irrigation channels. The temple says they are sacred. My labourers say they are hungry.")
                .Brief("hero", "Both statements can be true.")
                .Brief("client", "One basks beneath a shaduf. The other walks the same way every morning, over the old trap the Treasury dug for my donkeys.")
                .Brief("hero", "A counterweight and a trapdoor. Your fields are better armed than your guards.")
                .Outro("hero", "Two crocodiles, no labourers eaten. The temple says they've been called home. Home is a pit and a heavy stone.")
                .Hint("Cut the shaduf's counterweight down onto one. Pull the trapdoor's pin when the other is standing on it.");

            m.Ground(-10, 10, 18, 10, 22, 6, 40, 6, 40, 3, 46, 3, 46, 6, 56, 6, 56, 1, 60, 1, 60, 6, 72, 6, 72, 3, 78, 3, 78, 6, 120, 6);
            m.Water(40, 3, 46, 5.6f);
            m.Water(72, 3, 78, 5.6f);

            // The first: a bank, a shaduf over it, and a stone on the shaduf's short end.
            m.Target("egy_croc", 33, 6).Patrol(29, 37);
            m.Backdrop(Mat.Wood, 37.6f, 6, 37.6f, 12.6f, 38.4f, 12.6f, 38.4f, 6);
            m.Box(Mat.Wood, 37.5f, 12.6f, 9f, 0.3f).Skin("shaduf_arm").Static();
            var stone = m.Prop("weight", 33.8f, 9.4f);
            m.Rope(null, 33.8f, 12.6f, stone, 33.8f, stone.Top);

            // The second: the middle bank and the Treasury's trap.
            m.Target("egy_croc", 62, 6).Patrol(53, 67);
            m.Prop("spikes", 58, 1);
            var door = m.Trapdoor(56, 60, 6);
            m.Block(Mat.Stone, 68.4f, 6, 69, 8.6f);
            m.Lever(68.2f, 6.6f).Does(door, Verb.Release);

            m.Civilian("egy_labourer", 88, 6).Patrol(84, 94).Bark("I'm not going near the water. I'm not going near the fields. I'm here.");
            m.Civilian("egy_labourer", 26, 6).Sit().Bark("It had my lunch. Then it had my brother's.");
            m.Prop("grain_jar", 98, 6);
            m.Prop("grain_jar", 98.7f, 6);
            m.Prop("reed_bundle", 50, 6);

            m.Focus(46, 18);
            m.Coins(30, 14, 36, 12, 3);
            m.Coins(56, 12, 62, 14, 3);
            m.Relic(58, 2.4f);

            m.Decor("palm_tree", 4, 10, 1f, -2).Decor("papyrus_reeds", 43, 6, 1f, -1).Decor("papyrus_reeds", 75, 6, 1f, -1).Decor("mud_hut", 92, 6, 1f, -2)
             .Decor("palm_tree", 104, 6, 1.1f, -2).Decor("pottery", 23, 6).Decor("brick_stack", 82, 6);
            m.Wildlife("ibis", 82, 6, 3).Wildlife("ibis", 100, 6, 2).Wildlife("scarab", 14, 10, 2);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }
    }
}
