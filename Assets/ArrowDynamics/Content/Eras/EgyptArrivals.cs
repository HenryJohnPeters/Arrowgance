using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Pyramid Schemes missions 1–5: one signature mechanic each (a block on the quarry lip, a cage
    /// on a shaduf, bronze sun-mirrors, granaries on bad scaffolding, a loose obelisk over a
    /// crocodile). Mission 5 awards the Sandstorm trail.
    /// </summary>
    public static class EgyptArrivals
    {
        /// <summary>Mission 1 — a casing block on the quarry lip, held by one rope, over the overseer at the face.</summary>
        public static MissionDef SiteVisit()
        {
            var m = new MissionBuilder("Site Visit", MissionType.Assassination)
                .Summary("Two Treasury overseers have taken Khentet's best quarry face. A block on the lip above is held by one rope.")
                .Size(100, 40).Archer(8, 9).Quiver(4).Time(TimeOfDay.Day)
                .Brief("client", "Two overseers from the Treasury have taken my best quarry face. They have a papyrus that says they may. I have nineteen years that say otherwise.")
                .Brief("hero", "And you'd like them to stop quarrying.")
                .Brief("client", "There is a casing block on the lip above them, held by one rope, and another on the crane. Both ropes are old. I have reported them twice.")
                .Brief("hero", "Third time lucky.")
                .Outro("hero", "Two ropes, two blocks, no Treasury. The blocks are unharmed. They make them to last here.")
                .Hint("Ropes part to any arrow. Whatever they were holding up finds its own way down.");

            // Dune for the archer, the quarry floor, the worked face and the plateau above it.
            m.Ground(-10, 9, 18, 9, 23, 3, 58, 3, 58, 14, 110, 14);

            // The block on the lip: more of it over the drop than not, kept there by a rope to a stake.
            var block = m.Prop("casing_block", 57.5f, 14);
            m.Rope(null, 63, 15.1f, block, 58.4f, 15.1f);
            m.Box(Mat.Wood, 63.2f, 14, 0.3f, 1.4f).Static().Unbreakable();
            m.Target("egy_overseer", 56.6f, 3).Busy().Bark("Cut deeper. The Treasury pays by the cubit.");

            // The quarry crane, and the second overseer having his lunch under its load.
            EgyptKit.Crane(m, 32, 38.5f, 3, 11.4f);
            m.Hang("casing_block", 36.5f, 11.4f, 1.5f);
            m.Target("egy_overseer", 36.5f, 3).Sit().Bark("Nobody lifts anything until I've finished this fig.");

            m.Guard("egy_medjay", 45, 3).Patrol(41, 50);
            m.Civilian("egy_labourer", 27, 3).Patrol(25, 29).Bark("Nineteen years. Same pyramid.");
            m.Civilian("egy_labourer", 74, 14).Busy();
            m.Prop("log_roller", 68, 14);
            m.Prop("log_roller", 69, 14);
            m.Prop("casing_block", 78, 14);
            m.Prop("grain_jar", 30.4f, 3);
            m.Prop("grain_jar", 31.1f, 3);

            m.Focus(44, 18);
            m.Coins(40, 14, 52, 17, 4);
            m.Coins(64, 19, 76, 18, 3);
            m.Relic(25, 4.2f);

            m.Decor("palm_tree", 4, 9, 1f, -2).Decor("mud_hut", 84, 14, 1f, -1).Decor("brick_stack", 48, 3).Decor("obelisk_small", 92, 14, 1f, -2)
             .Decor("pottery", 66, 14).Decor("palm_tree", 97, 14, 1.1f, -2).Decor("brick_stack", 71.5f, 14).Decor("papyrus_reeds", 12, 9, 1f, -1);
            m.Wildlife("ibis", 47, 3, 3).Wildlife("desert_cat", 88, 14).Wildlife("scarab", 12, 9, 2);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }

        /// <summary>Mission 2 — a cage on a shaduf over the Nile. Drop it on the ferry, or take the shaduf's stone away.</summary>
        public static MissionDef Counterweight()
        {
            var m = new MissionBuilder("Counterweight", MissionType.Rescue)
                .Summary("Khentet's surveyor hangs in a cage on a shaduf over the Nile. Land him on the ferry or the bank, not in the river.")
                .Size(110, 40).Archer(8, 9).Quiver(4).Time(TimeOfDay.Dawn)
                .Brief("client", "My surveyor, Ankhu, measured the flood marks honestly. The Treasury has put him in a cage on the end of a shaduf, over the river, to reconsider.")
                .Brief("hero", "Cut him down and he goes in the Nile.")
                .Brief("client", "The ferry passes under him. Also, a shaduf is only a long stick and a heavy stone. Take away the stone and the stick puts its end down.")
                .Brief("hero", "Ferry or stone. Either way he lands on something that isn't river.")
                .Outro("hero", "He came out of the cage measuring. Apparently the bank is a cubit lower than the Treasury says.")
                .Hint("A cage bursts open if it drops three metres onto something solid. The river keeps anything that falls into it.");

            m.Ground(-10, 9, 38, 9, 42, 1, 82.5f, 1, 82.5f, 8, 120, 8);
            m.Water(40, 1, 82.5f, 5.5f);

            // The shaduf: a post on the far bank, a long sweep out over the water, the surveyor's cage on
            // the long end and a stone on the short end. The short end rests on a trestle.
            m.Backdrop(Mat.Wood, 86.6f, 8, 86.6f, 17.6f, 87.4f, 17.6f, 87.4f, 8);
            m.Block(Mat.Wood, 87.6f, 8, 88f, 16.85f);
            var arm = m.Box(Mat.Wood, 84.75f, 16.85f, 9f, 0.3f).Skin("shaduf_arm").Unbreakable();
            m.Hinge(arm, 87, 17).Limits(-100, 100);
            var stone = m.Prop("weight", 88.9f, 14.3f).Density(75);
            m.Rope(arm, 88.9f, 16.85f, stone, 88.9f, stone.Top);
            var cage = m.Prop("cage", 80.6f, 14.05f).Dynamic();
            m.Rope(arm, 80.6f, 16.85f, cage, 80.6f, cage.Top);
            m.Captive("egy_scribe", cage).Bark("I measured the flood. Now it is measuring me.");

            // The ferry, back and forth beneath him, with a guard on deck.
            var ferry = m.Prop("nile_barge", 60, 4.9f).Path(2.5f, LoopMode.PingPong, 78.5f, 5.5f).Dwell(2f);
            m.Guard("egy_medjay", 57.5f, ferry.Top).On(ferry);
            m.Prop("grain_jar", 62.5f, ferry.Top).On(ferry);

            m.Guard("egy_medjay", 95, 8).Patrol(92, 99);
            m.Guard("egy_overseer", 104, 8).Sit();
            m.Civilian("egy_labourer", 30, 9).Sit().Bark("Twenty years I've fished here. First time I've seen a scribe go up.");
            m.Prop("reed_bundle", 33, 9);
            m.Prop("grain_jar", 100, 8);
            m.Prop("grain_jar", 100.7f, 8);

            m.Focus(62, 18);
            m.Coins(66, 12, 76, 14, 4);
            m.Coins(48, 10, 56, 8, 3);
            m.Relic(106.5f, 9);

            m.Decor("palm_tree", 6, 9, 1f, -2).Decor("papyrus_reeds", 39, 9, 1.1f, -1).Decor("papyrus_reeds", 84.5f, 8, 1f, -1).Decor("mud_hut", 98, 8, 1f, -2)
             .Decor("palm_tree", 110, 8, 1.2f, -2).Decor("pottery", 24, 9).Decor("palm_tree", 20, 9, 0.9f, -2);
            m.Wildlife("ibis", 23, 9, 3).Wildlife("ibis", 92, 8, 2).Wildlife("scarab", 14, 9, 2);

            m.Optional(OptKind.ArrowsAtMost, 1).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 3 — a sealed hall, a light well and bronze mirrors. Shoot the sun's route in.</summary>
        public static MissionDef MirrorImage()
        {
            var m = new MissionBuilder("Mirror Image", MissionType.Assassination)
                .Summary("Two priests are auditing Khentet's offerings in a sealed temple. The sun gets in by mirror. So can an arrow.")
                .Size(100, 44).Archer(8, 12).Quiver(4).Time(TimeOfDay.Day)
                .Brief("client", "Two priests of the Treasury are auditing my temple offerings. One works in the sealed hall, by mirror light. The other prays in the court behind.")
                .Brief("hero", "No doors, no windows.")
                .Brief("client", "The hall is lit through a well in the roof. A bronze mirror above it turns the sun down the shaft, and a second at the bottom turns it along the floor.")
                .Brief("hero", "So anything the sun can do, I can do with a pointed stick.")
                .Outro("hero", "Down the well, along the floor, into the audit. The light was very good for it.")
                .Hint("Bronze mirrors always turn an arrow away. Two mirrors at the same tilt send it on in the direction it started.");

            m.Ground(-10, 12, 16, 12, 22, 6, 110, 6);

            // The temple: a solid pylon, a roofed hall with a light well, then an open court.
            m.Block(Mat.Stone, 40, 6, 43, 16);
            m.Block(Mat.Stone, 43, 14, 49, 15);
            m.Block(Mat.Stone, 51, 14, 76, 15);
            m.Block(Mat.Stone, 76, 6, 77.5f, 15);
            m.Backdrop(Mat.Stone, 43, 6, 43, 14, 76, 14, 76, 6);

            // The sun's route: a mirror over the well, another at its foot.
            m.Backdrop(Mat.Wood, 51, 15, 51, 17.6f, 51.3f, 17.6f, 51.3f, 15);
            EgyptKit.Mirror(m, 50, 18.3f, 40);
            m.Backdrop(Mat.Wood, 50.15f, 6, 50.15f, 6.6f, 50.45f, 6.6f, 50.45f, 6);
            EgyptKit.Mirror(m, 50.3f, 7.3f, 45);
            m.Target("egy_priest", 56, 6).Busy().Bark("Seven geese short. Write that down.");
            m.Guard("egy_medjay", 67, 6).Patrol(63, 73);
            m.Civilian("egy_scribe", 72, 6).Sit().Bark("Seven geese. Yes.");

            // The court behind, with the sun mast over the offering table.
            m.Backdrop(Mat.Wood, 83.3f, 6, 83.3f, 16.6f, 83.6f, 16.6f, 83.6f, 6);
            EgyptKit.Mirror(m, 83, 17.5f, 45);
            m.Target("egy_priest", 83.4f, 6).Busy().Bark("The gods see everything. I see the receipts.");
            m.Block(Mat.Stone, 98, 6, 99.5f, 11);
            m.Prop("fire_bowl", 88, 6);
            m.Prop("grain_jar", 91, 6);
            m.Prop("grain_jar", 91.7f, 6);

            m.Guard("egy_medjay", 32, 6).Patrol(26, 38);
            m.Prop("oil_jar", 36.5f, 6);
            m.Prop("oil_jar", 37.2f, 6);

            m.Focus(30, 22);
            m.Coins(55, 22, 74, 23, 4);
            m.Coins(86, 12, 94, 14, 3);
            m.Relic(96.5f, 7.2f);

            m.Decor("palm_tree", 4, 12, 1f, -2).Decor("sphinx_statue", 30, 6, 1f, -1).Decor("hieroglyphs", 60, 10, 1f, -2).Decor("lotus_column", 46, 6, 1f, -2)
             .Decor("lotus_column", 70, 6, 1f, -2).Decor("sun_banner", 41.5f, 16, 1f, -1).Decor("canopic_jars", 94, 6).Decor("obelisk_small", 105, 6, 1f, -2);
            m.Wildlife("ibis", 93, 6, 3).Wildlife("desert_cat", 25, 6).Wildlife("scarab", 13, 12, 2);

            m.Optional(OptKind.RicochetKills, 2).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }

        /// <summary>Mission 4 — three granaries: on rotten staging, on mudbrick piers, under a sand hopper.</summary>
        public static MissionDef BuildingRegulations()
        {
            var m = new MissionBuilder("Building Regulations", MissionType.Siege)
                .Summary("The Treasury has built three granaries out of Khentet's bread allowance. None of them has planning permission.")
                .Size(110, 42).Archer(8, 8).Quiver(5).Time(TimeOfDay.Day)
                .Brief("client", "The Treasury has built three granaries with the money for my workers' bread. One stands on scaffolding, one on two piers, one under a hopper of sand.")
                .Brief("hero", "That sounds like three planning objections.")
                .Brief("client", "I have raised them in writing. Writing has a long turnaround. Granaries that fall over have a short one.")
                .Brief("hero", "Rotten uprights, soft brick, old rope. Your builders could have done better.")
                .Brief("client", "My builders did not build them. That is rather the point.")
                .Outro("hero", "Three granaries, three heaps of grain. The workers have started a queue. That's efficient, for a Treasury project.")
                .Hint("Rotten uprights go to one arrow. Mudbrick needs two. A rope needs one, and whatever it holds needs none.");

            m.Ground(-10, 8, 20, 8, 24, 5, 120, 5);

            // Granary one: two floors of rotten staging.
            float[] floors = EgyptKit.Staging(m, 40, 5, 4, 2, rotten: true);
            m.Prop("granary", 40, floors[1]).Objective().Hp(20);
            m.Guard("egy_medjay", 52, 5).Patrol(51, 54);

            // Granary two: on a slab over two mudbrick piers.
            m.Prop("mudbrick_pier", 58.3f, 5);
            m.Prop("mudbrick_pier", 61.7f, 5);
            var slab = m.Box(Mat.Stone, 60, 8, 4.4f, 0.4f).Unbreakable();
            m.Prop("granary", 60, slab.Top).Objective().Hp(20);
            m.Prop("oil_jar", 66.5f, 5);
            m.Prop("oil_jar", 67.2f, 5);
            m.Prop("fire_bowl", 68.6f, 5);

            // Granary three: under a hopper of sand on the crane.
            EgyptKit.Crane(m, 79, 75, 5, 13.5f);
            m.Hang("sand_hopper", 75, 13.5f, 1.4f);
            m.Prop("granary", 75, 5).Objective().Hp(20);
            m.Guard("egy_medjay", 88, 5).Sentry();
            m.Guard("egy_overseer", 98.5f, 5).Sit().Bark("Every grain is counted. Twice, for safety.");

            m.Civilian("egy_labourer", 30, 5).Sit().Bark("Bread's late again.");
            m.Prop("sack", 95, 5);
            m.Prop("sack", 96.1f, 5);
            m.Prop("sack", 95.5f, 5.8f);
            m.Prop("reed_bundle", 26.5f, 5);

            m.Focus(52, 20);
            m.Coins(36, 16, 44, 18, 3);
            m.Coins(56, 14, 66, 15, 4);
            m.Coins(70, 17, 77, 16, 3);
            m.Relic(100.5f, 6.2f);

            m.Decor("palm_tree", 4, 8, 1f, -2).Decor("mud_hut", 15, 8, 1f, -1).Decor("brick_stack", 33, 5).Decor("pottery", 56, 5)
             .Decor("palm_tree", 92, 5, 1.1f, -2).Decor("mud_hut", 104, 5, 1f, -2).Decor("brick_stack", 92, 5);
            m.Wildlife("ibis", 26, 5, 2).Wildlife("scarab", 50, 5, 2).Wildlife("desert_cat", 98, 5);

            m.Optional(OptKind.ArrowsAtMost, 4).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 5 — the temple crocodile, a pool, and an obelisk leaning over its basking ground.</summary>
        public static MissionDef FeedingTime()
        {
            var m = new MissionBuilder("Feeding Time", MissionType.Hunt)
                .Summary("Sobek's Darling has eaten four tax collectors, only one of them the Vizier's. An obelisk leans over its sunbathing spot.")
                .Size(110, 44).Archer(8, 10).Quiver(4).Time(TimeOfDay.Dusk)
                .Brief("client", "The Vizier keeps a sacred crocodile in the temple pool. Sobek's Darling. It has eaten four tax collectors, only one of them the Vizier's.")
                .Brief("hero", "You'd like it to eat a fifth?")
                .Brief("client", "I would like it to eat nothing further. It has developed a taste for administrators, and I am, on paper, an administrator.")
                .Brief("hero", "There's an obelisk leaning over where it suns itself. Somebody should have a word about that.")
                .Outro("hero", "One obelisk, laid flat. Sobek's Darling is now Sobek's Memory. The ibises seem pleased. Ibises always seem pleased.")
                .Outro("client", "The temple sends feathers dyed the colour of the khamsin, in thanks. They leave a trail like a sandstorm. I am told that is a compliment.")
                .Hint("Big animals shrug off a single arrow. Aim for the head, or find something tall and loose.");

            // Archer's knoll, the temple pool, the basking court and the plinth beyond.
            m.Ground(-10, 10, 18, 10, 22, 6, 44, 6, 46, 2, 62, 2, 64, 6, 120, 6);
            m.Water(44, 2, 64, 5.4f);

            m.Target("egy_croc", 75, 6).Patrol(72, 79);
            m.Block(Mat.Stone, 80, 6, 83, 9);
            EgyptKit.Loose(m, "obelisk", 80, 9, -1);

            // The keeper's balcony: he feeds it from up there, and intends to keep doing so.
            m.Block(Mat.Stone, 88, 6, 89, 11);
            m.Platform(Mat.Stone, 88, 94, 11.5f, 0.5f);
            m.Civilian("egy_labourer", 91, 11.5f).Busy().Bark("Only the Vizier's men. That's the rule. It can't read.");
            m.Civilian("egy_labourer", 34, 6).Patrol(30, 38).Bark("I don't go near the water. Nobody goes near the water.");

            m.Prop("fire_bowl", 67, 6);
            m.Prop("reed_bundle", 85, 6);
            m.Prop("grain_jar", 98, 6);
            m.Prop("grain_jar", 98.7f, 6);

            m.Focus(54, 18);
            m.Coins(66, 14, 78, 16, 4);
            m.Coins(48, 8, 60, 8, 3);
            m.Relic(91, 7.2f);

            m.Decor("palm_tree", 4, 10, 1f, -2).Decor("papyrus_reeds", 45, 6, 1f, -1).Decor("papyrus_reeds", 63, 6, 1f, -1).Decor("lotus_column", 70, 6, 1f, -2)
             .Decor("sphinx_statue", 102, 6, 1f, -2).Decor("sun_banner", 88.5f, 11, 1f, -1).Decor("canopic_jars", 84, 9).Decor("palm_tree", 26, 6, 1f, -2);
            m.Wildlife("ibis", 66, 6, 4).Wildlife("ibis", 106, 6, 2).Wildlife("scarab", 14, 10, 2);

            m.Optional(OptKind.ArrowsAtMost, 1).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }
    }
}
