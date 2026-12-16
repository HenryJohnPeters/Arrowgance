using ArrowDynamics.Core;
using static ArrowDynamics.Content.PrehistoricKit;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Prehistoric missions 1-4. One idea each: stalactites, fire, rolling boulders, vines and
    /// cages. The first proper tunnel and the rest follow in PrehistoricMiddle.
    /// </summary>
    public static class PrehistoricEarly
    {
        /// <summary>Mission 1 — stalactites. Three squatters under a rock shelter with a bad roof.</summary>
        public static MissionDef OverheadCosts()
        {
            var m = new MissionBuilder("Overhead Costs", MissionType.Assassination)
                .Summary("Grok's fire-wardens are squatting in Oona's best cave. The roof is in poor repair. Encourage it.")
                .Size(110, 44).Archer(8, 6).Quiver(4).Time(TimeOfDay.Dusk)
                .Brief("client", "Grok's fire-wardens have taken the dry cave. My people are sleeping in the wet one.")
                .Brief("hero", "Three men under a roof of loose rock. Someone should have a word with the landlord.")
                .Brief("client", "The large one wears a mammoth's kneecaps on his chest. Your twigs will not trouble him.")
                .Brief("hero", "Then I'll trouble the ceiling.")
                .Outro("hero", "The cave is vacant. Structurally, it was always going to be somebody's problem.")
                .Hint("Stalactites fall when struck. Arrows glance off hide armour; a tonne of rock does not.");

            var g = new float[] { -10, 6, 28, 6, 38, 8, 97, 8, 97, 31, 120, 33 };
            m.Ground(g);
            // A fallen rock across the mouth: flat shots stop here, so the arrow has to come in over it.
            m.Solid(Mat.Stone, 47.5f, 8, 48.5f, 12, 51, 12.6f, 52.5f, 8);
            // The shelter roof, open to the sky on top.
            m.Solid(Mat.Stone, 49, 22, 55, 20, 93, 20, 99, 20, 99, 27, 82, 25.5f, 66, 27.5f, 53, 26.5f);
            m.Backdrop(Mat.Stone, 55, 8, 55, 20, 97, 20, 97, 8);

            m.Stalactites(60, 88, 20, 5); // x = 60, 67, 74, 81, 88

            m.Prop("campfire", 64.6f, 8);
            m.Target("pre_caveman", 67, 8).Sit().Bark("Ugh. Roof make noise.");
            m.Target("pre_brute", 74, 8).Bark("ROCK NOT SCARE ME. Rock is friend.");
            m.Target("pre_spearman", 84, 8).Patrol(79, 89);

            m.Prop("crate", 57, 8);
            m.Prop("crate", 58.1f, 8);
            m.Prop("sack", 57.5f, 9);
            m.Prop("hide_tent", 93, 8);

            m.Coins(22, 12, 40, 17.5f, 4);
            m.Focus(45, 18);
            m.Relic(95.5f, 28.4f);

            m.Decor("cycad", 16, 6, 1.1f, -2).Decor("fern", 25, 6).Decor("fern", 43, 8).Decor("standing_stone", 33, At(g, 33), 1f, -1)
             .Decor("cave_painting", 86, 12, 1.2f, -2).Decor("skull_pile", 61, 8).Decor("bones", 71, 8).Decor("mushrooms", 95.6f, 8)
             .Decor("cycad", 104, At(g, 104), 0.9f, -2).Decor("rock_small", 30, At(g, 30));
            m.Wildlife("pterosaur", 40, 36, 2).Wildlife("lizard", 60, 27.2f, 1).Wildlife("dragonfly", 22, 9, 3);

            m.Optional(OptKind.EnvironmentKills, 2).Optional(OptKind.ArrowsAtMost, 3);
            return m.Build();
        }

        /// <summary>Mission 2 — fire. Three meat racks, and a bonfire on the way to light the arrow.</summary>
        public static MissionDef WellDone()
        {
            var m = new MissionBuilder("Well Done", MissionType.Sabotage)
                .Summary("Grok's hunters dry their meat on Oona's ridge. Arrows do not burn. Arrows that have been through a fire do.")
                .Size(120, 46).Archer(8, 6).Quiver(4).Time(TimeOfDay.Day)
                .Brief("client", "Grok's hunters are drying a winter of meat on my ridge. I would like it to be a hungry winter.")
                .Brief("hero", "Three racks. I'm an archer, not a cook.")
                .Brief("client", "There is a bonfire on the spur. Put the stick through the fire, then put the fire on the meat.")
                .Brief("hero", "You've thought about this more than I'm comfortable with.")
                .Outro("hero", "Supper's ruined. Nobody thanked me, but then nobody here has a word for it.")
                .Hint("An arrow flown through open flame stays alight. Burning racks set fire to close neighbours.");

            var g = new float[] { -10, 6, 24, 6, 32, 8, 36, 8, 36, 14, 44, 14, 44, 9, 56, 9, 60, 11, 77, 11, 77, 17, 106, 17, 118, 25, 130, 26 };
            m.Ground(g);

            // The bonfire on its spur: a tall flame to thread on the way out.
            m.Prop("campfire", 40, 14);
            m.Fire(38.4f, 14.3f, 41.6f, 19.5f);

            // Rack A hides behind a windbreak at the foot of the upper terrace, with a loose boulder lodged above it.
            m.Solid(Mat.Stone, 63, 11, 63.4f, 15.2f, 65.4f, 15.4f, 66, 11);
            m.Prop("meat_rack", 75.4f, 11).Objective();
            m.Prop("boulder", 75.5f, 16.6f).Precarious();
            m.Guard("pre_caveman", 69.5f, 11).Busy().Bark("Meat mine. Smoke... not mine?");

            // Racks B and C stand shoulder to shoulder on the upper terrace: one fire does for both.
            m.Prop("meat_rack", 90, 17).Objective();
            m.Prop("meat_rack", 92.6f, 17).Objective();
            m.Guard("pre_spearman", 83, 17).Patrol(80, 86);

            // A log held on the back slope by a vine. Cut it and the log tours the terrace.
            var log = m.Prop("log", 114.5f, Roll(g, 114.5f, 0.6f)).Rot(8);
            m.Rope(117.6f, 25.6f, log);

            m.Coins(20, 12, 36, 18.5f, 4);
            m.Focus(52, 19);
            m.Relic(47, 10.6f);

            m.Decor("cycad", 14, 6, 1f, -2).Decor("fern", 28, At(g, 28)).Decor("standing_stone", 42.6f, 14, 0.8f, -1).Decor("bones", 71, 11)
             .Decor("skull_pile", 97, 17).Decor("fern", 103, 17).Decor("cycad", 124, At(g, 124), 1.1f, -2).Decor("rock_small", 58, At(g, 58))
             .Decor("giant_ribcage", 50, 9, 0.8f, -2).Decor("grass_tuft", 86, 17);
            m.Wildlife("pterosaur", 60, 34, 3).Wildlife("lizard", 50, 9, 2).Wildlife("dragonfly", 30, 10, 2);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 3 — rolling boulders. A mammoth in a gully and a very large rock uphill of it.</summary>
        public static MissionDef AMammothUndertaking()
        {
            var m = new MissionBuilder("A Mammoth Undertaking", MissionType.Hunt)
                .Summary("A bull mammoth has moved into the tribe's only gully. It is not open to persuasion.")
                .Size(130, 50).Archer(8, 16).Quiver(5).Time(TimeOfDay.Dawn).Weather(Weather.Fog)
                .Brief("client", "There is a mammoth in the gully. The gully is where we keep the water.")
                .Brief("hero", "I've brought down boar. That is a boar the size of a chapel.")
                .Brief("client", "Arrows annoy it. I have watched. But there is a great rock on the far hill, and very little holding it there.")
                .Brief("hero", "I'm beginning to see how your people have lasted this long.")
                .Outro("hero", "One mammoth, flattened. Feeds the tribe for a month. I'd have settled for a pie.")
                .Hint("Big animals shrug off arrows. Find something heavy uphill of them. Head shots count triple, if you insist.");

            var g = new float[] { -10, 16, 16, 16, 22, 14, 30, 6, 36, 4, 74, 4, 80, 7, 92, 19, 96, 21, 128, 21, 140, 22 };
            m.Ground(g);

            m.Target("pre_mammoth", 56, 4).Patrol(42, 68);

            // The great rock, perched where the far slope breaks. One touch and the gully is swept end to end.
            m.Prop("boulder_large", 93.2f, Roll(g, 93.2f, 1.5f)).Precarious();
            // A smaller one near at hand: an easy hit that hurts, but does not finish the job.
            m.Ball(Mat.Stone, 23.6f, Roll(g, 23.6f, 0.6f), 0.6f).Heavy().Unbreakable().Precarious();

            // The hunters who were supposed to be dealing with this.
            m.Guard("pre_caveman", 104, 21).Busy();
            m.Guard("pre_spearman", 111, 21).Sentry();
            m.Prop("campfire", 107.5f, 21);
            m.Prop("hide_tent", 118, 21);
            m.Prop("meat_rack", 123, 21);

            m.Boost(50, 34);
            m.Coins(22, 26, 44, 34, 4);
            m.Focus(70, 26);
            m.Relic(33.5f, 6.4f);

            m.Decor("cycad", 3, 16, 1.1f, -2).Decor("fern", 14, 16).Decor("giant_ribcage", 60, 4, 1.2f, -2).Decor("bones", 47, 4)
             .Decor("fern", 71, 4).Decor("rock_small", 39, 4).Decor("standing_stone", 100, 21, 1f, -2).Decor("skull_pile", 114, 21)
             .Decor("grass_tuft", 66, 4).Decor("cycad", 127, 21, 0.9f, -2);
            m.Wildlife("pterosaur", 70, 40, 3).Wildlife("dragonfly", 50, 7, 4).Wildlife("lizard", 98, 21, 1);

            m.Optional(OptKind.EnvironmentKills, 1).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }

        /// <summary>Mission 4 — vines and cages. Two gatherers hanging in the canopy, each vine tucked behind a bole.</summary>
        public static MissionDef BranchOffice()
        {
            var m = new MissionBuilder("Branch Office", MissionType.Rescue)
                .Summary("Two of Oona's gatherers hang in bone cages from the tall trees. Cut them down. Gently is optional.")
                .Size(135, 56).Archer(8, 6).Quiver(4).Time(TimeOfDay.Day).Weather(Weather.Rain)
                .Brief("client", "Grok's people took two of my gatherers and hung them in the tall trees. To ripen, I assume.")
                .Brief("hero", "Cages on vines. Cut the vine, the cage comes down, the cage breaks.")
                .Brief("client", "And the gatherer?")
                .Brief("hero", "Lands on the cage. Broadly.")
                .Outro("client", "Both alive. One is complaining about the landing. That is how I know he is well.")
                .Hint("Any arrow that crosses a vine cuts it. A cage dropped three metres or more breaks open. Mind who is underneath.");

            m.Ground(-10, 6, 30, 6, 40, 7, 145, 7);

            // Trunks are scenery; the boughs and boles are what an arrow has to get round.
            m.Backdrop(Mat.Wood, 39.5f, 7, 40.5f, 26, 45.5f, 26, 46.5f, 7);
            m.Backdrop(Mat.Wood, 87, 7, 88, 31, 93, 31, 94, 7);
            m.Block(Mat.Wood, 34, 26, 62, 27.5f);      // first bough
            m.Block(Mat.Wood, 47, 16.5f, 51, 26);      // bole hiding vine A
            m.Block(Mat.Wood, 66, 13, 78, 14.2f);      // lookout bough
            m.Block(Mat.Wood, 72, 31, 100, 32.5f);     // high bough
            m.Block(Mat.Wood, 76, 22, 79.5f, 31);      // bole hiding vine B

            var cageA = m.Hang("bone_cage", 56, 26, 5);
            m.Captive("pre_gatherer", cageA);
            var cageB = m.Hang("bone_cage", 84, 31, 4.5f);
            m.Captive("pre_gatherer", cageB);

            m.Guard("pre_caveman", 57, 7).Patrol(52, 62).Bark("Ugh. Sky drip.");
            m.Guard("pre_spearman", 72, 14.2f).Sentry();
            m.Guard("pre_brute", 84, 7).Sleep();

            // The stake both vines are tied off to, behind a windbreak at the back of the camp.
            m.Block(Mat.Stone, 95, 7, 96.5f, 11);
            m.Lever(100, 7).Does(cageA.rope, Verb.Release).Does(cageB.rope, Verb.Release);
            m.Prop("campfire", 104, 7);
            m.Prop("hide_tent", 109, 7);

            m.Coins(24, 13, 44, 15.5f, 4);
            m.Focus(64, 18).Focus(88, 16);
            m.Relic(58, 28.8f);

            m.Decor("cycad", 18, 6, 1.3f, -2).Decor("fern", 27, 6).Decor("fern", 49, 7).Decor("nest", 58, 27.5f).Decor("mushrooms", 43, 7)
             .Decor("cycad", 118, 7, 1.4f, -2).Decor("fern", 91, 7).Decor("bones", 80, 7).Decor("fern", 90, 32.5f, 0.8f).Decor("rope_coil", 101, 7)
             .Decor("cycad", 128, 7, 1f, -2);
            m.Wildlife("dragonfly", 30, 12, 4).Wildlife("lizard", 70, 14.2f, 1).Wildlife("pterosaur", 50, 46, 2);

            m.Optional(OptKind.ArrowsAtMost, 1).Optional(OptKind.EnvironmentKills, 1);
            return m.Build();
        }
    }
}
