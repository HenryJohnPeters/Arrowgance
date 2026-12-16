using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Pyramid Schemes missions 16–19: the Vizier's monuments. Three obelisks with his name on, the
    /// master of chariots on his lap of honour, the oracle's three tricks and the Vizier's tomb on
    /// inspection day.
    /// </summary>
    public static class EgyptTemple
    {
        /// <summary>Mission 16 — three obelisks with the Vizier's name on: on a ledge, on a wedge, on a rope.</summary>
        public static MissionDef MonumentalError()
        {
            var m = new MissionBuilder("Monumental Error", MissionType.Sabotage)
                .Summary("The Vizier has carved his own name on three obelisks meant for the Pharaoh. They need taking down a peg.")
                .Size(120, 44).Archer(8, 10).Quiver(4).Time(TimeOfDay.Day)
                .Brief("client", "Three obelisks, meant for the Pharaoh, paid for out of my budget. The Vizier has had his own name carved on all three.")
                .Brief("hero", "Granite. Arrows won't do much.")
                .Brief("client", "Granite breaks when it falls far enough. One stands too near its ledge. One is propped on a timber shore. One is still going up the ramp, on a rope.")
                .Brief("hero", "Then they all fall the same way. Down.")
                .Outro("hero", "Three obelisks, nine pieces, no names left on any of them. The masons say they can reuse the stone. They're very keen.")
                .Hint("Obelisks break when they fall off something. Strike the loose one, break the shore under the second, cut the rope holding the third.");

            m.Ground(-10, 10, 20, 10, 24, 6, 130, 6);

            // One: on a plinth, too near the edge.
            m.Block(Mat.Stone, 40, 6, 44, 9);
            EgyptKit.Loose(m, "obelisk", 44, 9, 1).Objective().Hp(14);

            // Two: on its plinth, half on the stone and half on a timber shore. The shore holds the heavy side.
            m.Block(Mat.Stone, 64.15f, 6, 67, 10);
            EgyptKit.Chock(m, 63.8f, 6, 0.6f, 4f);
            m.Prop("obelisk", 64, 10).Objective().Hp(14);

            // Three: half raised at the top of the earth ramp, leaning out over the end, held by one rope.
            m.Solid(Mat.Dirt, 75, 6, 79, 9, 87.5f, 9, 87.5f, 6);
            var three = m.Prop("obelisk", 86, 9).Rot(-20).Objective().Hp(14);
            m.Box(Mat.Wood, 80, 9, 0.3f, 1.2f).Static().Unbreakable();
            m.Rope(null, 80, 10, three, 86.8f, 14.7f);

            m.Guard("egy_medjay", 53, 6).Patrol(51, 56);
            m.Guard("egy_overseer", 73, 6).Sit().Bark("Raise it, then. Raise it like you mean it.");
            m.Guard("egy_bodyguard", 101, 6).Sentry();
            m.Civilian("egy_labourer", 108, 6).Busy().Bark("I carved all three. He spelled his own name wrong on the second.");
            m.Civilian("egy_labourer", 30, 6).Sit();
            m.Prop("log_roller", 69.6f, 6);
            m.Prop("log_roller", 70.5f, 6);

            m.Focus(46, 20);
            m.Coins(42, 18, 48, 20, 3);
            m.Coins(66, 16, 74, 16, 3);
            m.Relic(115, 7.2f);

            m.Decor("palm_tree", 4, 10, 1f, -2).Decor("brick_stack", 34, 6).Decor("sun_banner", 42, 9, 1f, -1).Decor("hieroglyphs", 96, 6, 1f, -2)
             .Decor("pottery", 58, 6).Decor("palm_tree", 112, 6, 1.1f, -2).Decor("mud_hut", 15, 10, 1f, -1);
            m.Wildlife("ibis", 26, 6, 3).Wildlife("scarab", 13, 10, 2).Wildlife("desert_cat", 96, 6);

            m.Optional(OptKind.ArrowsAtMost, 3).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 17 — the master of chariots, back and forth on the track: a hopper, a statue, the oil at the turn.</summary>
        public static MissionDef LapOfHonour()
        {
            var m = new MissionBuilder("Lap of Honour", MissionType.Assassination)
                .Summary("The Vizier's master of chariots is taking a lap of honour. He has never been beaten. He has never been aimed at, either.")
                .Size(140, 44).Archer(8, 14).Quiver(4).Time(TimeOfDay.Dusk)
                .Brief("client", "The Vizier's master of chariots drives the course every evening. It was laid on my stoneyard. My stone is the course.")
                .Brief("hero", "Moving target, and armoured.")
                .Brief("client", "He passes under a gantry with a hopper of sand on it, under a gateway with a Pharaoh on top, and turns at a post where the lamp oil is kept.")
                .Brief("hero", "So I don't need to hit him. I need to be early for him.")
                .Outro("hero", "He took the lap of honour at speed. He's still lying where it finished. The horses have gone home on their own.")
                .Hint("Lead a moving target. A hopper takes a second to land; the statue less. At the turn he stops beside the lamp oil.");

            m.Ground(-10, 14, 20, 14, 26, 6, 150, 6);

            var chariot = m.Prop("war_chariot", 36, 6).Path(8f, LoopMode.PingPong, 119, 6.75f).Dwell(1.5f);
            m.Target("egy_bodyguard", 36.4f, chariot.Top).On(chariot).Bark("Clear the course. Clear it again.");

            // The gantry and its hopper.
            EgyptKit.Crane(m, 52, 58, 6, 17);
            m.Hang("sand_hopper", 56, 17, 1.4f);

            // The gateway and its Pharaoh.
            m.Backdrop(Mat.Stone, 81, 6, 81, 13, 82, 13, 82, 6);
            m.Backdrop(Mat.Stone, 87, 6, 87, 13, 88, 13, 88, 6);
            m.Block(Mat.Stone, 80.6f, 13, 88.4f, 14);
            EgyptKit.Loose(m, "pharaoh_statue", 80.6f, 14, -1, 0.35f);

            // The turning post and the lamp oil kept beside it.
            m.Block(Mat.Stone, 123.5f, 6, 124.5f, 10);
            m.Prop("oil_jar", 121.2f, 6);
            m.Prop("oil_jar", 121.9f, 6);
            m.Prop("oil_jar", 122.6f, 6);

            // The stand: spectators on a gallery over the course.
            m.Backdrop(Mat.Stone, 96, 6, 96, 11, 97, 11, 97, 6);
            m.Backdrop(Mat.Stone, 109, 6, 109, 11, 110, 11, 110, 6);
            m.Platform(Mat.Stone, 96, 110, 12, 1f);
            m.Civilian("egy_scribe", 100, 12).Sit().Bark("He's never lost. He's never let anyone else race, but he's never lost.");
            m.Civilian("egy_labourer", 104, 12).Sit();
            m.Guard("egy_medjay", 108, 12).Sentry();
            m.Guard("egy_medjay", 30, 6).Patrol(28, 33);

            m.Focus(60, 22);
            m.Coins(50, 18, 58, 20, 3);
            m.Coins(78, 18, 88, 18, 3);
            m.Relic(126.5f, 7.2f);

            m.Decor("palm_tree", 4, 14, 1f, -2).Decor("obelisk_small", 124, 10, 0.7f, -1).Decor("sun_banner", 84.5f, 14, 1f, -1).Decor("lotus_column", 70, 6, 1f, -2)
             .Decor("mud_hut", 135, 6, 1f, -2).Decor("palm_tree", 117, 6, 1.1f, -2).Decor("pottery", 23, 8);
            m.Wildlife("ibis", 132, 6, 3).Wildlife("scarab", 12, 14, 2).Wildlife("desert_cat", 106, 12);

            m.Optional(OptKind.EnvironmentKills, 1).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }

        /// <summary>Mission 18 — the oracle's three tricks: a jar that speaks, an altar that lights itself, a god who weeps.</summary>
        public static MissionDef SmokeAndMirrors()
        {
            var m = new MissionBuilder("Smoke and Mirrors", MissionType.Sabotage)
                .Summary("The Vizier's oracle has three miracles: a statue that speaks, an altar that lights itself and a god who weeps.")
                .Size(110, 46).Archer(8, 10).Quiver(4).Time(TimeOfDay.Night)
                .Brief("client", "The Vizier's oracle has announced that the gods disapprove of me. The gods speak through a statue. The statue speaks through a priest with a jar.")
                .Brief("hero", "And the altar that lights itself?")
                .Brief("client", "A jar of lamp oil under it and a boy with a taper. The weeping god has a water jar in his head and a hole in each eye.")
                .Brief("hero", "So three jars. Through the statue's mouth, off the oracle's own mirror, and into the god's head from above.")
                .Outro("hero", "The statue fell silent, the altar went out and the god stopped crying. The worshippers have decided that's a miracle. It's hard to argue.")
                .Hint("The speaking jar sits level with the statue's mouth. The mirror over the altar turns an arrow down. The god's jar is open to the sky.");

            m.Ground(-10, 10, 20, 10, 24, 6, 120, 6);

            // Trick one: the speaking statue, its jar in a chamber behind the mouth.
            m.Block(Mat.Stone, 46, 6, 52, 15);
            m.Block(Mat.Stone, 46, 15, 46.6f, 16.2f);
            m.Block(Mat.Stone, 46, 16.8f, 46.6f, 18);
            m.Block(Mat.Stone, 46, 18, 52, 18.6f);
            m.Block(Mat.Stone, 51.4f, 15, 52, 18);
            m.Block(Mat.Stone, 48.4f, 15, 49.6f, 15.8f);
            m.Prop("grain_jar", 49, 15.8f).Objective();
            m.Backdrop(Mat.Stone, 46.6f, 15, 46.6f, 18, 51.4f, 18, 51.4f, 15);

            // Trick two: the altar's oil, behind a screen, under the oracle's own mirror.
            m.Block(Mat.Stone, 62.5f, 6, 63.1f, 11);
            m.Block(Mat.Stone, 65.4f, 6, 69, 7.6f);
            m.Prop("oil_jar", 66.2f, 7.6f).Objective();
            m.Prop("fire_bowl", 68.2f, 7.6f);
            m.Backdrop(Mat.Wood, 65.2f, 7.6f, 65.2f, 14.2f, 65.5f, 14.2f, 65.5f, 7.6f);
            EgyptKit.Mirror(m, 64.6f, 15.2f, 40);

            // Trick three: the weeping god, with his water jar open to the sky behind a lip.
            m.Block(Mat.Stone, 72, 6, 76, 13);
            m.Block(Mat.Stone, 72, 13, 72.5f, 14.4f);
            m.Block(Mat.Stone, 75.5f, 13, 76, 14.4f);
            m.Prop("grain_jar", 74, 13).Objective();

            m.Guard("egy_priest", 57, 6).Sit().Bark("The gods have spoken. They sound a lot like me, which is a coincidence.");
            m.Guard("egy_medjay", 80, 6).Patrol(78, 83);
            m.Guard("egy_medjay", 90, 6).Sentry();
            m.Civilian("egy_labourer", 32, 6).Sit().Bark("Every night it cries. Every morning the offerings are gone. Very sad.");
            m.Civilian("egy_scribe", 36, 6).Sit();
            m.Civilian("egy_labourer", 98, 6).Busy();

            m.Focus(40, 22);
            m.Coins(52, 22, 60, 22, 3);
            m.Coins(68, 20, 74, 18, 3);
            m.Relic(87, 7.2f);

            m.Decor("palm_tree", 4, 10, 1f, -2).Decor("lotus_column", 42, 6, 1f, -2).Decor("lotus_column", 70.5f, 6, 1f, -2).Decor("hieroglyphs", 49, 10, 1f, -1)
             .Decor("canopic_jars", 60, 6).Decor("sphinx_statue", 104, 6, 1f, -2).Decor("sun_banner", 87, 6, 1f, -2);
            m.Wildlife("desert_cat", 94, 6).Wildlife("scarab", 13, 10, 2).Wildlife("ibis", 110, 6, 2);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 19 — the Vizier's tomb on inspection day: a false casing, a false door and the real gate.</summary>
        public static MissionDef InspectionDay()
        {
            var m = new MissionBuilder("Inspection Day", MissionType.Siege)
                .Summary("The Vizier's tomb is being inspected before he moves in. Its false casing, false door and real gate should fail.")
                .Size(120, 46).Archer(8, 18).Quiver(5).Time(TimeOfDay.Day)
                .Brief("client", "The Vizier's tomb is finished. Today the priests inspect it, and tomorrow they sign it off, and then it is his for eternity.")
                .Brief("hero", "Unless it fails inspection.")
                .Brief("client", "A false casing stone by the causeway, with lamp oil stacked against it. A false door in the chapel, which is cedar painted to look like granite. And the real gate.")
                .Brief("hero", "With my capstone hung on the crane over it. You did say you wanted it back.")
                .Outro("hero", "Casing cracked, door burnt, gate flattened by a capstone. The inspectors have written a report. It's mostly adjectives.")
                .Hint("Lamp oil cracks stone. Cedar burns. The capstone on the crane will go through anything beneath it.");

            m.Ground(-10, 18, 10, 18, 17, 6, 130, 6);

            // The false casing stone, with lamp oil stacked against it.
            m.Prop("casing_block", 40, 6).Objective().Hp(12);
            m.Prop("oil_jar", 37.9f, 6);
            m.Prop("oil_jar", 38.6f, 6);

            // The chapel and its false door: cedar painted as granite, with a torch at the jamb.
            m.Block(Mat.Stone, 56, 6, 60, 7);
            m.Block(Mat.Stone, 59, 7, 60, 14);
            m.Block(Mat.Stone, 55.5f, 13, 62, 14);
            m.Box(Mat.Wood, 58.5f, 7, 1f, 4f).Static().Objective().Flammable().Hp(40);
            m.Prop("torch", 56.4f, 10.4f);

            // The tomb face, the gate in its recess, and the capstone on its crane.
            m.Block(Mat.Stone, 75.2f, 10, 130, 18);
            m.Block(Mat.Stone, 79, 6, 130, 10);
            m.Backdrop(Mat.Stone, 75.2f, 6, 75.2f, 10, 79, 10, 79, 6);
            m.Box(Mat.Stone, 74, 6, 1.2f, 4f).Objective().Hp(20);
            EgyptKit.Crane(m, 79, 74, 18, 21);
            m.Hang("capstone", 74, 21, 1f);

            m.Guard("egy_bodyguard", 69, 6).Sentry();
            m.Guard("egy_medjay", 47, 6).Patrol(44, 51);
            m.Guard("egy_priest", 92, 18).Sit().Bark("Item: one gate. Satisfactory. Item: one capstone. Overhead.");
            m.Guard("egy_priest", 64, 6).Busy().Bark("The door is granite. I have tapped it. It sounded like granite.");
            m.Civilian("egy_labourer", 100, 18).Busy();

            m.Focus(50, 22);
            m.Coins(36, 14, 44, 16, 3);
            m.Coins(62, 20, 70, 22, 3);
            m.Relic(77, 7.2f);

            m.Decor("palm_tree", 2, 18, 1f, -2).Decor("sphinx_statue", 26, 6, 0.9f, -2).Decor("hieroglyphs", 96, 12, 1.4f, -2).Decor("sun_banner", 110, 18, 1f, -1)
             .Decor("obelisk_small", 118, 18, 1f, -2).Decor("pottery", 52, 6).Decor("lotus_column", 71, 6, 1f, -2);
            m.Wildlife("ibis", 30, 6, 3).Wildlife("scarab", 5, 18, 2).Wildlife("desert_cat", 106, 18);

            m.Optional(OptKind.ArrowsAtMost, 3).Optional(OptKind.ChainReaction, 2);
            return m.Build();
        }
    }
}
