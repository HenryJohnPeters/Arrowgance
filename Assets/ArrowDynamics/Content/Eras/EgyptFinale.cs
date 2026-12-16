using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Pyramid Schemes mission 20 — Vizier Merenkau dedicates his own pyramid. Three big hits (two
    /// sand hoppers on the cranes, the cistern over the causeway, the gilded capstone over his
    /// front door) and phases that open the sand chutes, drag out his statue and lower the capstone.
    /// </summary>
    public static class EgyptFinale
    {
        public static MissionDef FinalRestingPlace()
        {
            var m = new MissionBuilder("Final Resting Place", MissionType.Boss)
                .Summary("Vizier Merenkau is dedicating his own pyramid today, under a gilded capstone he charged to Khentet.")
                .Size(150, 56).Archer(9, 30).Quiver(8).Time(TimeOfDay.Dusk).Weather(Weather.Dust)
                .Brief("client", "The Vizier's pyramid is finished. Mine is not. He is dedicating his tomb this evening, from the top of it, and the Treasury is invited.")
                .Brief("Vizier Merenkau", "An archer, at my dedication. Khentet always did cut corners.")
                .Brief("hero", "He's in bronze from the neck down. What's above him?")
                .Brief("client", "Two hoppers of sand on the cranes, a cistern over the causeway, and my capstone. He had it gilded. It hangs over his own front door.")
                .Brief("hero", "Then he can be buried under his own budget.")
                .Outro("hero", "The Vizier has been interred, slightly ahead of schedule, under a capstone somebody else paid for.")
                .Outro("client", "The Treasury has approved my pyramid. They said it would be a shame to waste the capstone.")
                .Hint("Arrows glance off his bronze; his legs are bare. Drop a hopper, flood the causeway or cut the capstone loose as he walks under.");
            m.BossName("Vizier Merenkau");

            m.Ground(-10, 30, 10.5f, 30, 10.5f, 6, 38, 6, 38, 2, 54, 2, 54, 6, 160, 6);

            // The pyramid summit: three steps up to the burial chamber.
            m.Block(Mat.Stone, 92, 6, 160, 12);
            m.Block(Mat.Stone, 102, 12, 160, 18);
            m.Block(Mat.Stone, 112, 18, 160, 24);
            m.Backdrop(Mat.Stone, 126, 24, 126, 30, 142, 30, 142, 24);

            // Big hit one: a hopper of sand on the first crane.
            EgyptKit.Crane(m, 35, 30, 6, 19);
            m.Hang("sand_hopper", 30, 19, 1.4f);

            // Big hit two: the cistern on its arch. Strike the sluice and a surge goes over the causeway
            // and drains through it: one wave, so one big hit, not a drowning.
            m.Platform(Mat.Wood, 38, 54, 6, 1f);
            var flood = m.Water(38, 2, 54, 8.5f).Off();
            m.Backdrop(Mat.Stone, 56, 6, 56, 9.5f, 56.6f, 9.5f, 56.6f, 6);
            m.Backdrop(Mat.Stone, 59.4f, 6, 59.4f, 9.5f, 60, 9.5f, 60, 6);
            m.Block(Mat.Stone, 56, 9.5f, 60, 12);
            m.Block(Mat.Stone, 59.5f, 12, 60, 15);
            var cistern = m.Water(56.5f, 12, 59.5f, 14.5f);
            EgyptKit.Sluice(m, 56.25f, 12, flood).Does(cistern, Verb.Disable).Does(flood, Verb.Disable, 1f);

            // Big hit three: a second hopper on the second crane.
            EgyptKit.Crane(m, 76, 70, 6, 17);
            m.Hang("sand_hopper", 70, 17, 1.4f);

            // Big hit four: the gilded capstone, on the summit crane over the door.
            EgyptKit.Crane(m, 95, 88, 12, 23);
            var capstone = m.Hang("capstone", 88, 23, 2f);

            // Phase furniture: sand off the summit, and the Vizier's statue on its sledge.
            var sand = m.Wind(60, 26, 160, 56, -3, 0).Off();
            var statue = m.Prop("pharaoh_statue", 80, 6).Unflag(PieceFlags.Fragile).Path(2.5f, LoopMode.PingPong, 62, 7.6f).Stopped();

            m.Boss("egy_vizier", 64, 6).Patrol(22, 90)
                .Bark("I have built a pyramid. You have built a grudge.")
                .Phase(0.7f, "Open the sand chutes. I want him buried by sundown.",
                    Act.Do(sand, Verb.Enable))
                .Phase(0.45f, "Bring my statue. I shall stand behind myself.",
                    Act.Do(statue, Verb.Start))
                .Phase(0.2f, "Lower the capstone. Gently. It goes on the tomb, not on me.",
                    Act.Do(capstone.rope, Verb.Break, 1.5f));

            // The summit: the Vizier's people, and the Treasury come to watch.
            m.Guard("egy_bodyguard", 98, 12).Sentry();
            m.Guard("egy_priest", 106, 18).Sit().Bark("We embalm at sunset. Whoever is ready.");
            m.Guard("egy_medjay", 120, 24).Patrol(116, 124);
            m.Civilian("egy_scribe", 146, 24).Sit().Bark("The Treasury notes the capstone is gilded. The Treasury notes who paid.");
            m.Civilian("egy_scribe", 150, 24).Sit();
            m.Civilian("egy_labourer", 4, 30).Sit();

            m.Boost(48, 40);
            m.Focus(34, 30).Focus(76, 30).Focus(60, 22);
            m.Coins(26, 24, 36, 26, 3);
            m.Coins(64, 26, 76, 26, 3);
            m.Relic(134, 25.2f);

            m.Decor("palm_tree", 1.5f, 30, 1f, -2).Decor("obelisk_small", 154, 24, 1f, -2).Decor("sun_banner", 96, 12, 1f, -1).Decor("hieroglyphs", 134, 26, 1.2f, -1)
             .Decor("lotus_column", 16, 6, 1f, -2).Decor("sphinx_statue", 114, 24, 0.8f, -2).Decor("canopic_jars", 138, 24).Decor("brick_stack", 62, 6)
             .Decor("pottery", 6.5f, 30).Decor("mud_hut", 84, 6, 1f, -2);
            m.Wildlife("ibis", 16, 6, 3).Wildlife("scarab", 106, 18, 2).Wildlife("desert_cat", 156, 24);

            m.Optional(OptKind.ArrowsAtMost, 6).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }
    }
}
