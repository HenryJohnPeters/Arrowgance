using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Roman mission 20 — Brutus Magnanimus in the Colosseum. Three big hits (the velarium yard,
    /// the imperial column, the oil at the Gate of Life) and phases that loose a lion, raise a
    /// wind through the awnings and send a chariot round the sand.
    /// </summary>
    public static class RomanFinale
    {
        public static MissionDef ThumbsDown()
        {
            var m = new MissionBuilder("Thumbs Down", MissionType.Boss)
                .Summary("Brutus Magnanimus, forty-one victories, plate from crown to knee. Fifty thousand people have paid to watch.")
                .Size(240, 64).Archer(8, 30).Quiver(8).Time(TimeOfDay.Day).Weather(Weather.Dust)
                .Brief("client", "The Champion has issued a challenge, publicly, by herald, with my name in it twice. I have accepted on your behalf. Publicly. It seemed safer than declining.")
                .Brief("Brutus Magnanimus", "Forty-one victories. A barbarian with a stick will make a tidy forty-two.")
                .Brief("hero", "He's plated from crown to knee. What's above him and what's beside him?")
                .Brief("client", "The velarium yard on its cables. The emperor's column, on a wedge, as everything in this city seems to be. Lamp oil at the Gate of Life. And whatever the editor sends in after.")
                .Brief("hero", "Then he can fight the building. I'll see to his knees.")
                .Outro("hero", "The crowd turned their thumbs down before I'd lowered the bow. They're a fickle audience. I've played to worse.")
                .Outro("client", "Officially he slipped. I have forty witnesses, a magistrate and a mosaic already commissioned. You are not in the mosaic.")
                .Hint("Arrows glance off his plate; his legs are bare. Drop the yard, topple the column or fire the oil when he walks into it.");
            m.BossName("Brutus Magnanimus");

            m.Ground(-10, 30, 24, 30, 24, 6, 230, 6, 230, 24, 250, 24);
            m.Block(Mat.Stone, 214, 12, 230, 24);                    // the Gate of Death, a tunnel under the far stands

            // Big hit one: the velarium yard, slung on two cables high over the middle of the sand.
            var yard = RomanKit.Mast(m, 120, 28, 12, 0.6f);
            m.Rope(null, 115, 46, yard, 115, yard.Top);
            m.Rope(null, 125, 46, yard, 125, yard.Top);

            // Big hit two: the emperor's column by the imperial box, wedged on the arena side.
            float cap = RomanKit.WedgedColumn(m, 34, 6, 3, 1);
            RomanKit.Bronze(m, 34, cap);

            // Big hit three: lamp oil stacked at the Gate of Life, where he turns on his walk.
            m.Prop("oil_amphora", 184.2f, 6);
            m.Prop("oil_amphora", 184.9f, 6);
            m.Prop("oil_amphora", 185.6f, 6);
            m.Prop("oil_amphora", 186.3f, 6);
            m.Prop("brazier", 189, 6);
            m.Prop("torch", 26, 18);

            // Phase furniture: a beast cage by the gate, the awning gusts, a chariot in the stable.
            var cage = m.Prop("lion_cage", 28.5f, 6);
            m.Guard("rom_lion", 28.5f, 6.15f).On(cage);
            var gust = m.Wind(26, 14, 214, 64, -6, 1).Off();
            var chariot = m.Prop("chariot", 222, 6).Path(12f, LoopMode.PingPong, 48, 6.75f).Dwell(1f).Stopped();
            m.Guard("rom_auxiliary", 222, 7.5f).On(chariot).Bark("Make way for the Champion's chariot.");

            m.Boss("rom_champion", 120, 6).Patrol(38, 182)
                .Bark("Forty-one victories. You shall be a footnote.")
                .Phase(0.7f, "The crowd wants beasts. Editor! Open the cage.",
                    Act.Do(cage, Verb.Release, 1f))
                .Phase(0.45f, "Draw the awnings. Let him shoot into the wind.",
                    Act.Do(gust, Verb.Enable))
                .Phase(0.2f, "My chariot. I shall finish this from the chariot.",
                    Act.Do(chariot, Verb.Start));

            // The stands: spectators on the far podium, an archer of the guard among them.
            m.Guard("rom_auxiliary", 217, 24).Bark("Is he allowed to do that?");
            m.Civilian("rom_citizen", 224, 24).Sit().Bark("Forty-one wins and he's losing to a man in a hood.");
            m.Civilian("rom_citizen", 228, 24).Sit();
            m.Civilian("rom_citizen", 235, 24).Busy();
            m.Civilian("rom_citizen", 18, 30).Sit().Bark("I'm the editor. I simply organise things.");
            m.Prop("crate", 226, 6);
            m.Prop("crate", 227.1f, 6);

            m.Boost(51, 52.5f).Boost(100, 42).Boost(150, 34);
            m.Focus(80, 40).Focus(120, 36).Focus(160, 30).Focus(60, 20).Focus(190, 20);
            m.Coins(104, 44, 136, 44, 5);
            m.Coins(40, 16, 56, 12, 3);
            m.Relic(120, 52);

            // The ground-floor arcade behind the sand (it used to float at the height of the stands).
            m.Decor("arch", 60, 6, 1.3f, -1).Decor("arch", 100, 6, 1.3f, -1).Decor("arch", 140, 6, 1.3f, -1).Decor("arch", 180, 6, 1.3f, -1)
             .Decor("laurel_banner", 23, 22, 1f, 1).Decor("eagle_standard", 4, 30).Decor("eagle_standard", 239, 24).Decor("bust", 12, 30)
             .Decor("torch_stand", 232, 24).Decor("mosaic", 120, 8, 1.4f, -2).Decor("bones", 90, 6).Decor("laurel_banner", 222, 14, 1f, -1)
             .Decor("rope_coil", 150, 6).Decor("bones", 170, 6);
            m.Wildlife("dove", 120, 48, 5).Wildlife("dove", 230, 28, 3).Wildlife("seagull", 60, 56, 2);

            m.Optional(OptKind.ArrowsAtMost, 6).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }
    }
}
