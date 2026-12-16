using ArrowDynamics.Core;
using static ArrowDynamics.Content.PrehistoricKit;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Prehistoric missions 5-12. Two mechanics at a time: the first proper tunnel, a hill path
    /// with logs at the top, geyser updrafts, an ice cave, a pit trap, tar pits, the bone yard
    /// and a flint quarry held up by timber.
    /// </summary>
    public static class PrehistoricMiddle
    {
        /// <summary>Mission 5 — the first proper tunnel. A shaman at the bottom of a lava tube, and a smoke-hole over his fire.</summary>
        public static MissionDef BadOmen()
        {
            var m = new MissionBuilder("Bad Omen", MissionType.Assassination)
                .Summary("Grok's shaman has read the bones and declared you a bad omen. He reads them at the bottom of a lava tube.")
                .Size(140, 56).Archer(8, 30).Quiver(4).Time(TimeOfDay.Dusk).Weather(Weather.Ash)
                .Brief("client", "Grok's shaman threw the bones last night. They said you are a bad omen and should be eaten.")
                .Brief("hero", "Bones say a lot of things.")
                .Brief("client", "These ones say it to a hundred men with clubs. He lives at the bottom of the old lava tube.")
                .Brief("hero", "Then the arrow goes down the tube. I go down nothing.")
                .Brief("client", "There is also the smoke-hole above his fire. He keeps a fire. He has never thought to keep a lid.")
                .Outro("hero", "The bones were right about an omen. Less so about whose.")
                .Hint("Hold to slow time and steer round the bends. The smoke-hole drops straight to his fire if you turn the arrow down in time.");

            // Archer's ledge, then the tube floor: down a slope, down a shaft, along the bottom into the chamber.
            var g = new float[] { -10, 30, 22, 30, 27, 25, 34, 22, 50, 17.5f, 54, 12, 56, 6, 60, 4, 78, 4, 81, 5, 112, 5, 116, 8, 150, 8 };
            m.Ground(g);
            // The hill over the tube, cut by the smoke-hole at x 91-94. A crystal pocket above the first bend.
            m.Solid(Mat.Stone, 33, 27.5f, 53, 22, 55, 24.5f, 58, 24.5f, 59, 17, 61, 10, 64, 8.5f, 78, 8.5f, 82, 14, 86, 16, 91, 16,
                91, 33, 80, 37, 66, 41, 50, 42, 38, 38, 33, 32);
            m.Solid(Mat.Stone, 94, 16, 104, 16, 110, 14, 114, 11, 117, 7, 150, 7, 150, 26, 130, 30, 110, 33, 96, 33);
            m.Backdrop(Mat.Stone, 80, 5, 80, 14, 86, 16, 104, 16, 110, 14, 114, 11, 114, 5);

            // The chamber. Fire under the smoke-hole, the shaman beside it, a loose spike over his head.
            m.Prop("campfire", 92.5f, 5);
            m.Target("pre_shaman", 97, 5).Sit().Bark("The bones say... the bones are on fire.");
            m.Prop("stalactite", 97, 16 - 2.2f);
            m.Prop("stalactite", 107, 16 - 2.2f);
            // A gas pod in the roof: pop it and the blast shakes the spike above the shaman loose.
            m.Prop("gas_pod", 102, 16 - 1.2f);
            m.Guard("pre_caveman", 86, 5).Sit().Bark("Ugh. Smoke in eye.");
            m.Guard("pre_caveman", 107, 5).Busy();
            m.Prop("hide_tent", 110.6f, 5);

            m.Coins(38, 24.2f, 48, 21.2f, 3);
            m.Coins(65, 6.3f, 76, 6.3f, 3);
            m.Focus(51, 19.6f).Focus(70, 6.3f).Focus(92.5f, 37);
            m.Relic(56.5f, 23.3f);

            m.Decor("cycad", 14, 30, 1.1f, -2).Decor("fern", 24, At(g, 24)).Decor("standing_stone", 60, 41.2f, 0.9f, -1).Decor("crystals", 55.6f, 22.5f, 0.6f)
             .Decor("mushrooms", 72, 4).Decor("cave_painting", 104, 8.5f, 1.1f, -2).Decor("skull_pile", 100, 5).Decor("bones", 89, 5)
             .Decor("fern", 120, 31.4f, 0.9f, -2).Decor("cycad", 132, 29.5f, 1f, -2).Decor("rock_small", 44, At(g, 44));
            m.Wildlife("pterosaur", 70, 50, 2).Wildlife("dragonfly", 28, 31, 3).Wildlife("lizard", 102, 33.2f, 1);

            m.Optional(OptKind.Distance, 70).Optional(OptKind.ChainReaction, 2);
            return m.Build();
        }

        /// <summary>Mission 6 — a hill path, a tunnel through the knoll and two logs on a vine at the top.</summary>
        public static MissionDef TributeAct()
        {
            var m = new MissionBuilder("Tribute Act", MissionType.Ambush)
                .Summary("Grok's tribute-takers are walking Oona's winter stores home up the hill path. There are logs at the top.")
                .Size(140, 56).Archer(8, 26).Quiver(5).Time(TimeOfDay.Day)
                .Brief("client", "Grok's men came for tribute. They took the winter stores and the good knife, and now they are walking home.")
                .Brief("hero", "Three of them, uphill, carrying everything you own.")
                .Brief("client", "My nephew cut logs for the top of that path last summer. He never finished bringing them down.")
                .Brief("hero", "Then we'll finish it for him. Before they reach the top.")
                .Outro("client", "The stores are back. Most of them are flatter than when they left.")
                .Hint("They run once alarmed. The logs' vine is past the arc's reach: fly through the Boost high on a steep shot to get there.");

            var g = new float[] { -10, 26, 15, 26, 18, 16, 22, 8, 26, 6, 36, 9, 40, 9, 56, 13.5f, 60, 13.5f, 76, 18, 80, 18, 94, 22, 100, 22, 124, 31, 150, 31 };
            m.Ground(g);
            // The knoll: the path runs through it, out of reach of anything that isn't steered.
            m.Solid(Mat.Stone, 41, 13.5f, 58, 17.8f, 61, 21, 54, 26, 46, 25.5f, 39, 19);
            m.Backdrop(Mat.Stone, 41, At(g, 41), 41, 13.5f, 58, 17.8f, 58, At(g, 58));

            // The tribute-takers, starting at the foot of the path. Over the landing at x 97 they are home.
            m.Target("pre_caveman", 51, At(g, 51)).March(97, 0).Bark("Heavy. Heavy is good. Heavy is ours now.");
            m.Target("pre_caveman", 47.6f, At(g, 47.6f)).March(97, 0.5f);
            m.Target("pre_spearman", 44.2f, At(g, 44.2f)).March(97, 1f);
            m.Guard("pre_spearman", 50, 25.75f).Sentry();

            // The logs: a log and a boulder on the top slope, tied off to a standing stone.
            var log = m.Prop("log", 108, Roll(g, 108, 0.6f));
            var rock = m.Prop("boulder", 113.5f, Roll(g, 113.5f, 0.9f)).Rot(6); // rotation only quiets the box-corner probe; it is round
            m.Block(Mat.Stone, 119, At(g, 119) - 1, 120.4f, At(g, 119) + 4);
            m.Rope(119, At(g, 119) + 3.4f, log);
            m.Rope(119, At(g, 119) + 3.7f, rock);
            m.Prop("hide_tent", 136, 31);
            m.Prop("campfire", 131, 31);

            m.Boost(44, 46).Boost(72, 43);
            m.Coins(52, 46.2f, 64, 45, 3);
            m.Focus(96, 38);
            m.Relic(50, 14.6f);

            m.Decor("cycad", 4, 26, 1.1f, -2).Decor("bush", 12, 26).Decor("nest", 50.6f, 25.6f, 0.8f).Decor("fern", 66, At(g, 66))
             .Decor("standing_stone", 88, At(g, 88), 0.8f, -2).Decor("grass_tuft", 30, At(g, 30)).Decor("skull_pile", 127, At(g, 127))
             .Decor("cycad", 144, 31, 1f, -2).Decor("rock_small", 102, At(g, 102)).Decor("fern", 112, At(g, 112), 0.8f, -2);
            m.Wildlife("pterosaur", 60, 40, 3).Wildlife("lizard", 70, At(g, 70), 1).Wildlife("dragonfly", 32, 10, 3);

            m.Optional(OptKind.MultiKill, 2).Optional(OptKind.TimeUnder, 45);
            return m.Build();
        }

        /// <summary>Mission 7 — geyser updrafts. Three signal totems on cliff shelves the plain arc cannot reach.</summary>
        public static MissionDef MixedSignals()
        {
            var m = new MissionBuilder("Mixed Signals", MissionType.Sabotage)
                .Summary("Grok's signal totems watch the geyser cliffs. Burn all three before they report you. Ride the steam.")
                .Size(150, 64).Archer(8, 6).Quiver(5).Time(TimeOfDay.Dawn).Weather(Weather.Fog)
                .Brief("client", "Grok has carved totems on the steam cliffs. His people light fires by them and pass messages along the valley.")
                .Brief("hero", "What sort of messages?")
                .Brief("client", "Mostly 'Oona is weak'. Lately, 'Oona has a god'. I would like the next message to be smoke.")
                .Brief("hero", "The shelves are well out of range.")
                .Brief("client", "The ground breathes up there. Hot breath. It lifts things. Mostly birds. Sometimes my patience.")
                .Outro("client", "No signal from the cliffs. Grok will assume the worst. For once he will be right.")
                .Hint("Steer up into a geyser's column and it carries the arrow high. Pass the arrow through flame first. Gas pods burst into fire too.");

            m.Ground(-10, 6, 96, 6, 100, 7, 160, 7);
            // The cliff, with two shelves cut into its face and the summit on top.
            m.Solid(Mat.Stone, 97, 4, 97, 18, 108, 18, 108, 23.5f, 96, 23.5f, 96, 32, 109, 32, 109, 38, 95, 38, 95, 46, 160, 46, 160, 4);

            // A burning gas vent low on the flats: thread it and the arrow is alight.
            m.Fire(27, 6, 30, 13);
            // Geysers: a steady fumarole, and a proper one that erupts on a timer.
            m.Wind(44, 6, 48, 36, 0, 27);
            m.Wind(84, 6, 88, 58, 0, 30).Blink(3f, 2f);

            // Shelf A.
            var a = m.Stack("totem", 104, 18, 3);
            a[2].Objective();
            m.Prop("campfire", 99.6f, 18);
            m.Prop("gas_pod", 102, 23.5f - 1.2f);
            // Shelf B.
            var b = m.Stack("totem", 105.5f, 32, 3);
            b[2].Objective();
            m.Prop("campfire", 101, 32);
            m.Prop("gas_pod", 103, 38 - 1.2f);
            m.Guard("pre_caveman", 97.6f, 32).Sit().Bark("Fire say... nothing. Fire never say anything.");
            // The summit.
            var c = m.Stack("totem", 121, 46, 3);
            c[2].Objective();
            m.Prop("campfire", 116.5f, 46);
            m.Prop("hide_tent", 136, 46);
            m.Guard("pre_spearman", 130, 46).Patrol(124, 144);

            m.Focus(46, 20).Focus(46, 33).Focus(86, 30).Focus(86, 50);
            m.Coins(30, 9.5f, 40, 11, 3);
            m.Coins(55, 38, 75, 41, 3);
            m.Relic(86, 61);

            m.Decor("geyser", 46, 6, 1.2f).Decor("geyser", 86, 6, 1.6f).Decor("rock_small", 28.5f, 6).Decor("crystals", 60, 6)
             .Decor("fern", 16, 6).Decor("bones", 70, 6).Decor("nest", 92, 46, 0.9f).Decor("standing_stone", 150, 46, 1f, -2)
             .Decor("skull_pile", 112, 46).Decor("mushrooms", 106.6f, 32).Decor("cycad", 140, 46, 1.1f, -2).Decor("geyser", 66, 6, 0.8f, -2)
             .Decor("bush", 56, 6).Decor("fern", 78, 6, 0.9f).Decor("rock_small", 92, 6).Decor("giant_ribcage", 36, 6, 0.7f, -2);
            m.Wildlife("pterosaur", 110, 54, 4).Wildlife("dragonfly", 20, 8, 3).Wildlife("lizard", 74, 6, 1);

            m.Optional(OptKind.ArrowsAtMost, 3).Optional(OptKind.Pickups, 4);
            return m.Build();
        }

        /// <summary>Mission 8 — an ice cave. A window of clear ice, a crevasse from above, and three of Oona's people inside.</summary>
        public static MissionDef ColdStorage()
        {
            var m = new MissionBuilder("Cold Storage", MissionType.Rescue)
                .Summary("Grok keeps his meat in the glacier. Lately he has started keeping Oona's gatherers there too.")
                .Size(150, 56).Archer(8, 12).Quiver(5).Time(TimeOfDay.Dawn).Weather(Weather.Snow)
                .Brief("client", "Three of my gatherers went for ice. Grok's hunters keep their larder in that glacier. Now they keep my gatherers.")
                .Brief("hero", "Alive?")
                .Brief("client", "For now. One is hung up with the meat. Two are tied by the fire. The hunters are discussing which is fattest.")
                .Brief("hero", "There's a window in the ice. And a crack in the top.")
                .Outro("client", "All three home and arguing about who was nearly eaten first. Thank you. I think.")
                .Hint("Clear ice shatters and lets the arrow through. Then steer up: the cage and the meat hang on short vines.");

            m.Ground(-10, 12, 30, 12, 40, 8, 160, 8);
            // The glacier front, with a window of clear ice, the larder behind it and a crevasse from the top.
            m.Block(Mat.Ice, 66, 6, 69, 12);
            m.Box(Mat.Ice, 67.5f, 12, 3, 3.5f).Static().Fragile().Hp(8);
            m.Solid(Mat.Ice, 66, 15.5f, 69, 15.5f, 69, 22, 100, 22, 99.5f, 28, 96, 28, 96, 31.5f, 99, 31.5f, 98, 41, 84, 40, 70, 36, 64, 30);
            m.Solid(Mat.Ice, 103, 22, 114, 22, 117, 18, 118, 6, 160, 6, 160, 34, 130, 38, 101.5f, 41);
            m.Backdrop(Mat.Ice, 69, 8, 69, 22, 117, 22, 117, 8);

            m.Prop("campfire", 83, 8);
            m.Target("pre_caveman", 86, 8).Sit().Bark("Fat one first. Fat one has most... potential.");
            m.Prop("stalactite", 86, 22 - 2.2f);
            m.Target("pre_spearman", 94, 8).Patrol(89, 99);
            var cage = m.Hang("bone_cage", 92, 22, 3);
            m.Captive("pre_gatherer", cage);
            m.Target("pre_brute", 108, 8).Sleep();
            m.Hang("ice_block", 108, 22, 2.5f);
            m.Hostage("pre_gatherer", 112.2f, 8).Sit().Bark("I am not fat. I am well stocked.");
            m.Hostage("pre_gatherer", 114.2f, 8).Sit();
            m.Prop("ice_block", 75, 8);
            m.Prop("ice_block", 76.5f, 8);
            m.Prop("ice_block", 75.7f, 9.4f);

            m.Coins(30, 18, 56, 16, 4);
            m.Focus(62, 14).Focus(99.8f, 44).Focus(78, 14);
            m.Relic(97.6f, 29.8f);

            m.Decor("standing_stone", 20, 12, 1f, -2).Decor("rock_small", 34, At(new float[] { -10, 12, 30, 12, 40, 8 }, 34)).Decor("bush", 50, 8, 0.8f)
             .Decor("crystals", 71, 8).Decor("crystals", 115.6f, 8, 0.7f).Decor("giant_ribcage", 100, 8, 0.8f, -2).Decor("bones", 90, 8)
             .Decor("skull_pile", 79, 8).Decor("crystals", 130, 36.6f, 1.2f, -1).Decor("bones", 120, 35.6f)
             .Decor("rock_small", 52, 8).Decor("bones", 58, 8, 0.8f);
            m.Wildlife("pterosaur", 70, 48, 2).Wildlife("lizard", 81, 8, 1);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.Headshots, 1);
            return m.Build();
        }
    }
}
