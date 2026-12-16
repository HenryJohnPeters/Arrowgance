using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Pyramid Schemes missions 6–10: the royal works. Overseers on the pyramid's steps, an avenue of
    /// sphinxes with loose heads, two sealed tombs opened by weight, three papyrus stores and the
    /// Treasury's timber ramp.
    /// </summary>
    public static class EgyptWorks
    {
        /// <summary>Mission 6 — three overseers on three steps of the pyramid: a loose block, a hopper, the summit's lamp oil.</summary>
        public static MissionDef ChainOfCommand()
        {
            var m = new MissionBuilder("Chain of Command", MissionType.Assassination)
                .Summary("Three Treasury overseers stand on three steps of Khentet's pyramid, each one higher than the last.")
                .Size(110, 48).Archer(8, 14).Quiver(4).Time(TimeOfDay.Day)
                .Brief("client", "The Treasury has sent three overseers to my pyramid. They stand on its steps in order of seniority, highest at the top.")
                .Brief("hero", "That's a very tidy arrangement.")
                .Brief("client", "Above the junior, a block not yet set. Above the middle one, a hopper of sand on a crane. At the summit, the lamp oil for the night shift.")
                .Brief("hero", "One each, then. Bottom to top, or top to bottom.")
                .Brief("client", "Top to bottom is customary. In the Treasury it is the only direction anything travels.")
                .Outro("hero", "Junior, middle, senior. The pyramid is under new management. It's the same management.")
                .Hint("A block that overhangs a step drops when struck. Lamp oil goes up in a fireball that reaches a good way.");

            m.Ground(-10, 14, 22, 14, 28, 5, 120, 5);

            // The pyramid's face: steps four metres tall and six deep, rising to the right.
            m.Block(Mat.Stone, 44, 5, 112, 9);
            m.Block(Mat.Stone, 50, 9, 112, 13);
            m.Block(Mat.Stone, 56, 13, 112, 17);
            m.Block(Mat.Stone, 62, 17, 112, 21);
            m.Block(Mat.Stone, 68, 21, 112, 25);

            // The junior, at the foot, under a casing block left hanging over the first step.
            EgyptKit.Loose(m, "casing_block", 44, 9, -1);
            m.Target("egy_overseer", 43, 5).Busy().Bark("Lower. No, higher. No.");

            // The middle one, on the third step, under the hopper.
            EgyptKit.Crane(m, 64, 58, 21, 25);
            m.Hang("sand_hopper", 59, 25, 1f);
            m.Target("egy_overseer", 59, 17).Busy().Bark("Sand goes up, pyramid goes up. It's not complicated.");

            // The senior, at the summit, beside the night shift's lamp oil.
            m.Prop("oil_jar", 72.4f, 25);
            m.Prop("oil_jar", 73.1f, 25);
            m.Prop("oil_jar", 72.75f, 25.9f);
            m.Target("egy_overseer", 74.6f, 25).Busy().Bark("From up here, you can see every mistake. Mostly his.");
            m.Guard("egy_medjay", 84, 25).Patrol(82, 90);

            m.Guard("egy_medjay", 53, 13).Patrol(51, 55);
            m.Civilian("egy_labourer", 35, 5).Patrol(32, 38).Bark("Up and down. Up and down.");
            m.Civilian("egy_labourer", 47, 9).Busy();
            m.Prop("log_roller", 48.6f, 9);
            m.Prop("log_roller", 49.4f, 9);

            m.Focus(40, 26);
            m.Coins(46, 20, 56, 26, 4);
            m.Coins(64, 30, 72, 32, 3);
            m.Relic(66.5f, 22.2f);

            m.Decor("palm_tree", 4, 14, 1f, -2).Decor("palm_tree", 33, 5, 1.1f, -2).Decor("brick_stack", 39, 5).Decor("obelisk_small", 98, 25, 1f, -2)
             .Decor("sun_banner", 79, 25, 1f, -1).Decor("pottery", 60.5f, 21).Decor("mud_hut", 16, 14, 1f, -1);
            m.Wildlife("ibis", 30, 5, 3).Wildlife("desert_cat", 96, 25).Wildlife("scarab", 12, 14, 2);

            m.Optional(OptKind.EnvironmentKills, 3).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 7 — an avenue of sphinxes on gateways, their heads not quite fixed. Drop one on each overseer.</summary>
        public static MissionDef AvenueOfOpportunity()
        {
            var m = new MissionBuilder("Avenue of Opportunity", MissionType.Ambush)
                .Summary("Two overseers are walking the gold for Khentet's capstone to the Treasury, under an avenue of sphinxes.")
                .Size(140, 44).Archer(8, 12).Quiver(4).Time(TimeOfDay.Dusk)
                .Brief("client", "The gold for my capstone has been reassigned. Two Treasury overseers are walking it down the processional avenue as we speak.")
                .Brief("hero", "Under the sphinxes.")
                .Brief("client", "Under three gateways of sphinxes, yes. The heads were carved separately and set on by a contractor the Treasury chose. On price.")
                .Brief("hero", "Then they're about to find out what they paid for.")
                .Outro("hero", "Two heads came off, two overseers went down, and the gold is sitting in the road. Somebody should probably pick that up.")
                .Hint("The sphinx heads sit half off their gateways. Strike one as someone walks beneath it.");

            m.Ground(-10, 12, 20, 12, 26, 6, 150, 6);

            // Three gateways across the avenue, each with a sphinx whose head overhangs the near side.
            foreach (float x in new[] { 48f, 66f, 84f })
            {
                m.Backdrop(Mat.Stone, x - 2f, 6, x - 2f, 11, x - 1.2f, 11, x - 1.2f, 6);
                m.Backdrop(Mat.Stone, x + 1.2f, 6, x + 1.2f, 11, x + 2f, 11, x + 2f, 6);
                m.Block(Mat.Stone, x - 2.2f, 11, x + 2.2f, 12);
                EgyptKit.Loose(m, "sphinx_head", x - 2.2f, 12, -1);
                m.Decor("sphinx_statue", x + 0.9f, 12, 0.7f, -1);
            }

            // The procession: two overseers with the gold, an escort, and the Vizier's man at the back.
            m.Guard("egy_medjay", 38, 6).March(132, 0f);
            m.Target("egy_overseer", 34, 6).March(132, 0f).Bark("Left, right. Left. Gold.");
            m.Target("egy_overseer", 30, 6).March(132, 3f).Bark("Don't look up. It only encourages them.");
            m.Guard("egy_bodyguard", 27, 6).March(132, 5f);

            m.Civilian("egy_labourer", 57, 6).Sit().Bark("Gold for the Treasury. Bread for the rest of us. In theory.");
            m.Civilian("egy_scribe", 75.5f, 6).Sit();
            m.Prop("oil_jar", 66.6f, 12);
            m.Prop("oil_jar", 67.3f, 12);

            m.Focus(40, 22);
            m.Coins(52, 18, 60, 20, 3);
            m.Coins(70, 18, 80, 20, 3);
            m.Relic(118, 7.2f);

            m.Decor("palm_tree", 4, 12, 1f, -2).Decor("obelisk_small", 30, 6, 1f, -2).Decor("palm_tree", 100, 6, 1.1f, -2).Decor("lotus_column", 112, 6, 1f, -2)
             .Decor("pottery", 96, 6).Decor("mud_hut", 125, 6, 1f, -2).Decor("papyrus_reeds", 22, 9, 1f, -1);
            m.Wildlife("ibis", 92, 6, 3).Wildlife("desert_cat", 15, 12).Wildlife("scarab", 108, 6, 2);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 8 — two masons sealed in two tombs. The doors open by weight; provide some.</summary>
        public static MissionDef SealedBid()
        {
            var m = new MissionBuilder("Sealed Bid", MissionType.Rescue)
                .Summary("The Treasury has sealed two of Khentet's masons in two tombs. The doors open by weight on a plate.")
                .Size(110, 40).Archer(8, 10).Quiver(4).Time(TimeOfDay.Day)
                .Brief("client", "Two of my masons put in a tender for the Vizier's tomb. The Treasury accepted it by sealing them inside two of their own.")
                .Brief("hero", "How do the doors open?")
                .Brief("client", "By weight. A plate in front of each tomb. The priests stand on it when they want in. They do not want in.")
                .Brief("hero", "There's a hopper of sand over one plate and a sphinx losing its head over the other. Somebody built this for me.")
                .Outro("hero", "Two doors down, two masons out, both already arguing about the tender. I think they've learnt nothing. Good.")
                .Hint("A pressure plate needs weight on it. Anything heavy will do, if it lands there.");

            m.Ground(-10, 10, 18, 10, 22, 6, 120, 6);

            // Tomb one, with the hopper over its plate.
            m.Block(Mat.Stone, 40, 12, 52, 13);
            m.Block(Mat.Stone, 51, 6, 52, 12);
            m.Backdrop(Mat.Stone, 41, 6, 41, 12, 51, 12, 51, 6);
            var doorA = m.Box(Mat.Stone, 40.5f, 6, 1f, 6f).Unbreakable().Path(1.5f, LoopMode.Once, 40.5f, 2.95f).Stopped();
            var cageA = m.Prop("cage", 46, 6);
            m.Captive("egy_labourer", cageA).Bark("I quoted for the whole tomb. I didn't mean from the inside.");
            EgyptKit.Crane(m, 29.5f, 34.5f, 6, 13);
            m.Hang("sand_hopper", 33, 13, 1.5f);
            m.Plate(33, 6).Does(doorA, Verb.Start).Does(cageA, Verb.Release);

            // Tomb two, with a sphinx on a pedestal over its plate.
            m.Block(Mat.Stone, 70, 12, 82, 13);
            m.Block(Mat.Stone, 81, 6, 82, 12);
            m.Backdrop(Mat.Stone, 71, 6, 71, 12, 81, 12, 81, 6);
            var doorB = m.Box(Mat.Stone, 70.5f, 6, 1f, 6f).Unbreakable().Path(1.5f, LoopMode.Once, 70.5f, 2.95f).Stopped();
            var cageB = m.Prop("cage", 76, 6);
            m.Captive("egy_labourer", cageB).Bark("Tell my wife the quote stands.");
            m.Block(Mat.Stone, 63, 6, 66, 10);
            EgyptKit.Loose(m, "sphinx_head", 63, 10, -1, 1f);
            m.Plate(62.2f, 6).Does(doorB, Verb.Start).Does(cageB, Verb.Release);

            m.Guard("egy_medjay", 57, 6).Patrol(54, 59);
            m.Guard("egy_medjay", 76, 13).Sentry();
            m.Guard("egy_priest", 92, 6).Sit().Bark("Sealed is sealed. That is the whole point of sealing.");
            m.Prop("oil_jar", 96, 6);
            m.Prop("oil_jar", 96.7f, 6);
            m.Prop("fire_bowl", 98.2f, 6);

            m.Focus(46, 20);
            m.Coins(30, 16, 38, 18, 3);
            m.Coins(56, 14, 64, 16, 3);
            m.Relic(85.5f, 7.2f);

            m.Decor("palm_tree", 4, 10, 1f, -2).Decor("hieroglyphs", 46, 8.5f, 1f, -2).Decor("hieroglyphs", 76, 8.5f, 1f, -2).Decor("canopic_jars", 54.5f, 6)
             .Decor("sphinx_statue", 100, 6, 0.8f, -2).Decor("obelisk_small", 106, 6, 1f, -2).Decor("pottery", 25, 6);
            m.Wildlife("ibis", 104, 6, 3).Wildlife("scarab", 14, 10, 2).Wildlife("desert_cat", 88, 6);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 9 — three papyrus stores: one by the lamp oil, one through a lit window, one under a hanging lamp.</summary>
        public static MissionDef PaperTrail()
        {
            var m = new MissionBuilder("Paper Trail", MissionType.Sabotage)
                .Summary("The Treasury's case against Khentet is written down, in triplicate, in three papyrus stores.")
                .Size(110, 44).Archer(8, 10).Quiver(4).Time(TimeOfDay.Night)
                .Brief("client", "The Treasury has drawn up its case against me. It runs to several hundred rolls, kept in three places in case of accidents.")
                .Brief("hero", "What sort of accidents?")
                .Brief("client", "Lamp oil at the market stall. A torch at the scriptorium window. A lamp on a rope at the quay. Papyrus is very dry.")
                .Brief("hero", "So it's a fire hazard in triplicate.")
                .Outro("hero", "Three stores, one bonfire, no case. The scribes have started again from memory. Their memories are worse than their records.")
                .Hint("Arrows that pass through a torch catch fire. A lamp that falls lights whatever it lands in.");

            m.Ground(-10, 10, 20, 10, 24, 6, 120, 6);
            m.Block(Mat.Stone, 25.6f, 6, 26.4f, 12);
            m.Prop("torch", 26, 12);

            // Store one: the market stall, beside the lamp oil.
            m.Prop("papyrus_shelf", 38, 6).Objective();
            m.Prop("oil_jar", 35.6f, 6);
            m.Prop("oil_jar", 36.3f, 6);
            m.Guard("egy_medjay", 46, 6).Patrol(44, 48);

            // Store two: the scriptorium, through its window, past the torch beside it.
            m.Block(Mat.Stone, 52, 6, 53, 9.5f);
            m.Block(Mat.Stone, 52, 11.5f, 53, 15);
            m.Block(Mat.Stone, 53, 14, 66, 15);
            m.Block(Mat.Stone, 65, 6, 66, 14);
            m.Backdrop(Mat.Stone, 53, 6, 53, 14, 65, 14, 65, 6);
            m.Prop("torch", 51.4f, 10);
            m.Block(Mat.Stone, 56, 6, 60, 7.5f);
            m.Prop("papyrus_shelf", 58, 7.5f).Objective();
            m.Guard("egy_scribe", 62.5f, 6).Sleep();

            // Store three: the quay, under the lamp on its arm.
            m.Backdrop(Mat.Wood, 91.7f, 6, 91.7f, 12.5f, 92.3f, 12.5f, 92.3f, 6);
            m.Block(Mat.Wood, 87.6f, 12, 92.3f, 12.5f);
            m.Hang("fire_bowl", 88, 12, 1.2f);
            m.Prop("reed_bundle", 88.2f, 6);
            m.Prop("papyrus_shelf", 90.6f, 6).Objective();
            m.Guard("egy_medjay", 98, 6).Patrol(96, 101);

            m.Focus(44, 20);
            m.Coins(30, 16, 46, 16, 4);
            m.Coins(70, 14, 84, 15, 4);
            m.Relic(63.5f, 13);

            m.Decor("palm_tree", 4, 10, 1f, -2).Decor("mud_hut", 30, 6, 1f, -2).Decor("hieroglyphs", 59, 11, 1f, -2).Decor("pottery", 41.5f, 6)
             .Decor("papyrus_reeds", 104, 6, 1f, -1).Decor("palm_tree", 77, 6, 1.1f, -2).Decor("canopic_jars", 63.5f, 6);
            m.Wildlife("desert_cat", 72, 6).Wildlife("scarab", 14, 10, 2).Wildlife("ibis", 106, 6, 2);

            m.Optional(OptKind.ChainReaction, 2).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 10 — the Treasury's ramp: three timber cribs, three ways to bring them down.</summary>
        public static MissionDef RampUp()
        {
            var m = new MissionBuilder("Ramp Up", MissionType.Siege)
                .Summary("The Treasury is building a ramp to Khentet's summit to set its own capstone. It stands on three timber cribs.")
                .Size(110, 44).Archer(8, 8).Quiver(5).Time(TimeOfDay.Dawn)
                .Brief("client", "The Treasury is building a ramp up the side of my pyramid. It intends to set its own capstone on my summit, with its own name on it.")
                .Brief("hero", "What's the ramp made of?")
                .Brief("client", "Timber cribs, filled with rubble and optimism. The first stands by the lamp oil, the second under a fire bowl, the third under a block on the crane.")
                .Brief("hero", "Fire, fire and a block. I'll start with whichever is nearest.")
                .Outro("hero", "Three cribs, no ramp. The Treasury's capstone is still at the bottom. It'll have to be carried up by hand, by the Treasury.")
                .Hint("Timber burns. A fire bowl that falls sets light to what it lands on. Cut a rope and the block on it falls.");

            m.Ground(-10, 8, 22, 8, 26, 5, 120, 5);
            m.Block(Mat.Stone, 88, 5, 120, 22);                     // the pyramid's flank

            // Crib one, one storey, beside the lamp oil.
            m.Box(Mat.Wood, 50, 5, 2.4f, 3f).Objective().Flammable().Hp(24);
            m.Prop("oil_jar", 47.6f, 5);
            m.Prop("oil_jar", 48.3f, 5);

            // Crib two, beside the night watch's fire bowl, which stands on a post and leans its way.
            m.Box(Mat.Wood, 62, 5, 2.4f, 3f).Objective().Flammable().Hp(24);
            m.Block(Mat.Stone, 58.6f, 5, 59.6f, 10);
            EgyptKit.Loose(m, "fire_bowl", 59.6f, 10, 1, 0.3f);
            m.Prop("reed_bundle", 64.2f, 5);

            // Crib three, under the block on the crane.
            m.Box(Mat.Wood, 72, 5, 2.4f, 3f).Objective().Flammable().Hp(24);
            EgyptKit.Crane(m, 77, 71, 5, 14);
            m.Hang("casing_block", 72, 14, 1f);

            m.Guard("egy_medjay", 55, 5).Patrol(53, 58);
            m.Guard("egy_overseer", 67, 5).Patrol(66, 68.5f).Bark("Higher. The capstone wants a view.");
            m.Civilian("egy_labourer", 36, 5).Patrol(33, 40).Bark("I just carry the rubble.");
            m.Civilian("egy_labourer", 84.5f, 5).Busy();
            m.Prop("capstone", 100, 22);
            m.Prop("log_roller", 92.5f, 22);

            m.Focus(56, 22);
            m.Coins(44, 14, 52, 16, 3);
            m.Coins(64, 18, 70, 19, 3);
            m.Relic(86.5f, 6.2f);

            m.Decor("palm_tree", 4, 8, 1f, -2).Decor("brick_stack", 30, 5).Decor("mud_hut", 15, 8, 1f, -1).Decor("sun_banner", 96, 22, 1f, -1)
             .Decor("pottery", 42, 5).Decor("obelisk_small", 108, 22, 1f, -2).Decor("brick_stack", 80.5f, 5);
            m.Wildlife("ibis", 40, 5, 3).Wildlife("scarab", 12, 8, 2).Wildlife("desert_cat", 104, 22);

            m.Optional(OptKind.ArrowsAtMost, 3).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }
    }
}
