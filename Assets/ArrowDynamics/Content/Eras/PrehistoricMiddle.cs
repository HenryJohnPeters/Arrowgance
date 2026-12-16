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
            m.Box(Mat.Ice, 67.5f, 12, 3, 4.5f).Static().Fragile().Hp(8);
            m.Solid(Mat.Ice, 66, 16.5f, 69, 16.5f, 69, 22, 100, 22, 99.5f, 28, 96, 28, 96, 31.5f, 99, 31.5f, 98, 41, 84, 40, 70, 36, 64, 30);
            m.Solid(Mat.Ice, 103, 22, 114, 22, 117, 18, 118, 6, 160, 6, 160, 34, 130, 38, 101.5f, 41);
            m.Backdrop(Mat.Ice, 69, 8, 69, 22, 117, 22, 117, 8);

            m.Prop("campfire", 83, 8);
            m.Target("pre_caveman", 86, 8).Sit().Bark("Fat one first. Fat one has most... potential.");
            m.Prop("stalactite", 86, 22 - 2.2f);
            // He turns under the cage (x 91), so a dropped cage has a fair chance of meeting him.
            m.Target("pre_spearman", 94, 8).Patrol(91, 97);
            var cage = m.Hang("bone_cage", 92, 22, 3);
            m.Captive("pre_gatherer", cage);
            m.Target("pre_brute", 108, 8).Sleep();
            m.Hang("ice_block", 108, 22, 3.5f);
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
            /// <summary>Mission 9 — a pit trap under a sleeping sabre-tooth, and a very large rock behind the hill.</summary>
        public static MissionDef Catnap()
        {
            var m = new MissionBuilder("Catnap", MissionType.Hunt)
                .Summary("A sabre-tooth is asleep in the long den, on top of a pit Grok's hunters dug and then lost their nerve about.")
                .Size(160, 56).Archer(8, 14).Quiver(4).Time(TimeOfDay.Dusk)
                .Brief("client", "A sabre-tooth has taken the long den. It ate one of Grok's hunters, which I applaud, and two of mine, which I do not.")
                .Brief("hero", "Where is it now?")
                .Brief("client", "Asleep. On the hunters' pit. They dug it, baited it, and then nobody wanted to be the one to pull the peg.")
                .Brief("hero", "I'll pull it from here.")
                .Outro("hero", "One cat, in its own pit. Grok's hunters can have the credit. They did the digging.")
                .Hint("The peg by the pit drops the lid. Or wake the big rock behind the hill: take the Boost on a steep shot and it rolls down the den.");

            var g = new float[] { -10, 14, 24, 14, 30, 6, 84, 6, 84, 1.5f, 88, 1.5f, 88, 6, 110, 11, 114, 11.5f, 126, 15, 134, 15, 140, 10, 170, 10 };
            m.Ground(g);
            // The hill and the long den through it: low mouth facing the archer, back door uphill.
            m.Solid(Mat.Stone, 61, 10, 66, 11.5f, 80, 12, 92, 12.5f, 104, 15, 112, 16.5f, 114, 21, 108, 30, 90, 34, 72, 31, 62, 23, 59, 15);
            m.Backdrop(Mat.Stone, 61, 6, 61, 10, 66, 11.5f, 80, 12, 92, 12.5f, 104, 15, 112, 16.5f, 112, 11.4f, 88, 6);
            // A spire with a nest on it, past the back door.
            m.Solid(Mat.Stone, 146, 10, 146.4f, 26, 148.6f, 26.4f, 149, 10);

            // The pit: a hide lid on a pin, sharpened tusks underneath, and the cat on top.
            var lid = m.Trapdoor(84, 88, 6);
            m.Prop("tusk_spikes", 85, 1.5f);
            m.Prop("tusk_spikes", 87, 1.5f);
            m.Target("pre_sabretooth", 86, 6).Sleep();
            m.Block(Mat.Stone, 79.4f, 6, 81.4f, 7);
            m.Lever(80.4f, 7).Does(lid, Verb.Release);

            // The back door: a great rock on the slope above it.
            m.Prop("boulder_large", 122, Roll(g, 122, 1.5f)).Precarious();

            m.Guard("pre_spearman", 80, 32.35f).Sit().Bark("Not my turn. Was never my turn.");
            m.Guard("pre_caveman", 132.6f, 15).Busy();
            m.Prop("hide_tent", 129, 15);

            m.Boost(48, 35).Boost(78, 40);
            m.Focus(66, 9).Focus(100, 36);
            m.Coins(36, 10.5f, 56, 8.5f, 4);
            m.Relic(147.5f, 28.2f);

            m.Decor("cycad", 14, 14, 1.1f, -2).Decor("fern", 40, 6).Decor("giant_ribcage", 47, 6, 0.8f, -2).Decor("skull_pile", 75, 6)
             .Decor("bones", 86.4f, 6, 0.8f).Decor("cave_painting", 70, 7.2f, 0.9f, -2).Decor("mushrooms", 100, At(g, 100))
             .Decor("nest", 147.5f, 26.4f, 0.9f).Decor("fern", 128, 15, 0.8f, -2).Decor("cycad", 156, 10, 1f, -2).Decor("rock_small", 33, 6);
            m.Wildlife("pterosaur", 140, 40, 3).Wildlife("lizard", 36, 6, 1).Wildlife("dragonfly", 52, 9, 3);

            m.Optional(OptKind.EnvironmentKills, 1).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 10 — tar pits. A stockade on an island of tar, gas bubbles at its foot and a war lodge under the cliff.</summary>
        public static MissionDef StakeHolders()
        {
            var m = new MissionBuilder("Stake Holders", MissionType.Siege)
                .Summary("Grok has built a stockade on the tar pits and a war lodge under the cliff behind it. Take down both.")
                .Size(170, 56).Archer(8, 22).Quiver(5).Time(TimeOfDay.Dusk).Weather(Weather.Embers)
                .Brief("client", "Grok has built a wall. Of sticks. On an island in the tar. Behind it is his war lodge, where he plans things.")
                .Brief("hero", "What things?")
                .Brief("client", "Mostly me, on fire. He has very few ideas, but he has them over and over.")
                .Brief("hero", "The tar bubbles. Does it do that often?")
                .Brief("client", "It burps. Loudly. Sometimes the burps catch fire. We do not camp near it, which tells you about Grok.")
                .Outro("client", "No wall, no lodge. Grok will have to plan in the open, where I can hear him.")
                .Hint("Tar swallows arrows. The gas bubbles burst and set the wall alight. Light the arrow at his bonfire, then fly flat under the cliff.");

            var g = new float[] { -10, 22, 24, 22, 30, 12, 34, 6, 38, 3, 42, 2, 86, 2, 90, 8, 190, 8 };
            m.Ground(g);
            m.Tar(36, 2, 88, 7);
            // The cliff, with the overhang the war lodge shelters under.
            m.Solid(Mat.Stone, 116, 19, 118, 17, 148, 17, 150, 6, 180, 6, 180, 46, 160, 46, 148, 34, 132, 26, 120, 22);

            // Gas bubbles on the tar, the last right at the foot of the stockade wall. A burning seep further out.
            m.Prop("gas_pod", 82.2f, 7);
            m.Prop("gas_pod", 85.6f, 7);
            m.Prop("gas_pod", 89, 6.6f);
            m.Fire(54, 7, 57, 12);

            // The stockade wall.
            m.Box(Mat.Wood, 92.5f, 8, 1, 4.5f).Static().Flammable().Objective().Hp(70);
            m.Prop("tusk_spikes", 95.6f, 8);

            // The camp: bonfire, tents, his warriors.
            m.Prop("campfire", 108, 8);
            m.Fire(106.6f, 8, 109.4f, 13);
            m.Prop("hide_tent", 100.4f, 8);
            m.Prop("meat_rack", 114, 8);
            m.Guard("pre_spearman", 104, 8).Patrol(103, 105.5f);
            m.Guard("pre_caveman", 111, 8).Sit().Bark("Fire warm. Wall strong. Grok clever. Ugh.");
            m.Guard("pre_brute", 122, 8).Sentry();
            m.Prop("stalactite", 122, 17 - 2.2f);

            // The war lodge, under the overhang.
            m.Box(Mat.Cloth, 136, 8, 6, 3.6f).Static().Flammable().Objective().Hp(45);
            m.Prop("totem", 141.6f, 8);
            m.Prop("totem", 141.6f, 9.4f);

            m.Focus(104, 22).Focus(116, 12.5f).Focus(128, 13);
            m.Coins(40, 30, 70, 30, 4);
            m.Relic(127, 25.6f);

            m.Decor("cycad", 12, 22, 1.1f, -2).Decor("fern", 20, 22).Decor("bones", 60, 2, 0.8f).Decor("skull_pile", 48, 2, 0.8f)
             .Decor("giant_ribcage", 72, 2, 0.9f, -2).Decor("rock_small", 55.5f, 6.4f, 0.8f).Decor("cave_painting", 162, 11, 1.2f, -2)
             .Decor("standing_stone", 146, 8, 0.8f, -1).Decor("mushrooms", 126, 8).Decor("cycad", 165, 46, 1f, -2).Decor("bush", 28, At(g, 28), 0.8f);
            m.Wildlife("pterosaur", 90, 40, 3).Wildlife("dragonfly", 50, 9, 4).Wildlife("lizard", 155, 8, 1);

            m.Optional(OptKind.ChainReaction, 3).Optional(OptKind.Distance, 100);
            return m.Build();
        }

        /// <summary>Mission 11 — the bone yard cave. A champion lounging on a slab over lava, held up by one sinew rope.</summary>
        public static MissionDef BoneIdle()
        {
            var m = new MissionBuilder("Bone Idle", MissionType.Assassination)
                .Summary("Grok's champion lounges in the mammoth graveyard on a slab over a lava pit. The slab hangs on one rope.")
                .Size(170, 56).Archer(8, 20).Quiver(4).Time(TimeOfDay.Dusk).Weather(Weather.Embers)
                .Brief("client", "Grok's champion has not worked since the thaw. He lies on a slab in the bone cave and has things brought to him.")
                .Brief("hero", "What things?")
                .Brief("client", "Meat. Women. Other people's meat. The slab hangs over the fire pit on a single rope, so he feels dangerous.")
                .Brief("hero", "He'll feel it shortly.")
                .Outro("hero", "He's gone in the pit. Nobody will miss the work he did.")
                .Hint("Come in low under the ribs, then turn up to the rope. His head is bare, if you'd rather not trouble the slab.");

            var g = new float[] { -10, 20, 30, 20, 36, 10, 100, 10, 102, 4, 116, 4, 118, 10, 160, 10, 166, 16, 180, 16 };
            m.Ground(g);
            // The bone cave: a low mouth, a tall vault over the pit, a nook in the back.
            m.Solid(Mat.Stone, 66, 22, 80, 23, 96, 24, 108, 25.5f, 122, 25, 136, 23.7f, 137, 27, 141, 27, 142, 22.6f, 150, 20, 156, 14, 158, 9,
                180, 9, 180, 46, 120, 44, 90, 40, 70, 34, 62, 26);
            m.Backdrop(Mat.Stone, 66, 10, 66, 22, 96, 24, 122, 25, 150, 20, 156, 14, 156, 10);
            // Mammoth ribs hanging from the vault near the mouth: an arrow has to come in beneath them.
            m.Box(Mat.Bone, 71, 15.8f, 0.6f, 6.8f).Static().Rot(-8);
            m.Box(Mat.Bone, 75.5f, 16.2f, 0.6f, 6.6f).Static().Rot(-6);
            m.Box(Mat.Bone, 80, 16.6f, 0.6f, 6.2f).Static().Rot(-4);
            m.Lava(102, 4, 116, 7);

            // The slab, pinned to the far rim and held level by one rope to the vault.
            var slab = m.Box(Mat.Stone, 110, 11, 14, 0.6f).Unbreakable().Density(2f);
            m.Hinge(slab, 116.7f, 11.3f).Limits(-95, 95);
            m.Rope(null, 103.8f, 24.9f, slab, 103.6f, 11.6f);
            m.Target("pre_brute", 109.5f, 11.6f).Sit().Bark("Bring meat. Bring more meat. Bring... rope looks fine.");
            m.Prop("stalactite", 109.5f, 25.4f - 2.2f);

            m.Guard("pre_spearman", 82, 10).Patrol(76, 92);
            m.Guard("pre_caveman", 97, 10).Sit();
            m.Guard("pre_shaman", 126, 10).Busy().Bark("The bones say he should get up. The bones are ignored.");
            m.Prop("campfire", 122, 10);

            m.Focus(60, 18).Focus(90, 13).Focus(100, 20);
            m.Coins(40, 24, 58, 20, 4);
            m.Relic(139, 25.4f);

            m.Decor("giant_ribcage", 88, 10, 1.3f, -2).Decor("giant_ribcage", 136, 10, 1f, -2).Decor("skull_pile", 94, 10).Decor("bones", 74, 10)
             .Decor("bones", 130, 10).Decor("skull_pile", 112, 11.6f, 0.7f).Decor("cave_painting", 146, 12, 1f, -2).Decor("cycad", 14, 20, 1.1f, -2)
             .Decor("fern", 24, 20).Decor("standing_stone", 50, 10, 0.9f, -2).Decor("crystals", 152, 10, 0.8f);
            m.Wildlife("pterosaur", 40, 44, 2).Wildlife("lizard", 60, 10, 2).Wildlife("dragonfly", 30, 22, 2);

            m.Optional(OptKind.SpareGuards).Optional(OptKind.Headshots, 1);
            return m.Build();
        }

        /// <summary>Mission 12 — the flint quarry. Three timber props in a sloping gallery, fire-pits to light the way, a sledge on the move.</summary>
        public static MissionDef QuarryRights()
        {
            var m = new MissionBuilder("Quarry Rights", MissionType.Sabotage)
                .Summary("Grok's spearheads come from one flint gallery, propped up by three timbers. The hill would like it back.")
                .Size(190, 56).Archer(8, 26).Quiver(5).Time(TimeOfDay.Day).Weather(Weather.Ash)
                .Brief("client", "Every spear Grok owns has a point from his flint gallery. The roof is held up with three tree trunks and hope.")
                .Brief("hero", "Take the trunks away and the hope goes with them.")
                .Brief("client", "His diggers light the way with fire-pits. They think fire makes the hill friendly.")
                .Brief("hero", "It'll make the timber friendly. To me.")
                .Outro("client", "The gallery is closed. Grok will have to throw sharpened sticks, like an animal.")
                .Hint("Each prop blocks the gallery until it burns. Fly through a fire-pit's flame on the way in; arrows alone take two to a prop.");

            var g = new float[] { -10, 26, 22, 26, 28, 20, 44, 18, 52, 17.5f, 92, 12.5f, 132, 8.5f, 170, 5, 200, 5 };
            m.Ground(g);
            // The hill and its gallery: the roof sags to the props at x 80, 112 and 146.
            m.Solid(Mat.Stone, 52, 23.5f, 64, 22.5f, 76, 21, 79, 17.2f, 81, 17.2f, 84, 20, 100, 18.5f, 110, 16.4f, 111, 14.2f, 113, 14.2f,
                116, 16, 132, 15, 144, 12.6f, 145, 10.7f, 147, 10.7f, 150, 12.5f, 162, 11.5f, 170, 11.5f, 176, 14, 176, 5, 200, 5,
                200, 46, 160, 42, 130, 40, 100, 38, 76, 36, 58, 30);
            m.Backdrop(Mat.Stone, 52, 17.5f, 52, 23.5f, 76, 21, 100, 18.5f, 132, 15, 162, 11.5f, 170, 11.5f, 170, 5, 132, 8.5f, 92, 12.5f);

            // The props.
            var p1 = m.Prop("beam", 80, At(g, 80));
            var p2 = m.Prop("beam", 112, At(g, 112));
            var p3 = m.Prop("beam", 146, At(g, 146));
            // Wedged under the roof: fixed in place (on the slope a free 0.4 m post topples at a nudge). They still burn.
            p1.Objective().Static(); p2.Objective().Static(); p3.Objective().Static();

            // Fire-pits on rock steps before each prop, flames tall enough to fly through.
            m.Block(Mat.Stone, 68, At(g, 70) - 1, 72, At(g, 70) + 1.2f);
            m.Prop("campfire", 70, At(g, 70) + 1.2f);
            m.Fire(68.6f, At(g, 70) + 1.2f, 71.4f, At(g, 70) + 4.4f);
            m.Block(Mat.Stone, 98, At(g, 100) - 1, 102, At(g, 100) + 0.8f);
            m.Prop("campfire", 100, At(g, 100) + 0.8f);
            m.Fire(98.6f, At(g, 100) + 0.8f, 101.4f, At(g, 100) + 3.8f);
            // The deep prop has a gas pocket in the roof beside it instead.
            m.Prop("gas_pod", 143.6f, 13.2f - 1.2f);

            // The flint sledge, hauled up and down the gallery mouth by diggers who never look up.
            var sledge = m.Box(Mat.Wood, 40, At(g, 40) + 0.05f, 3, 0.6f).Path(3.5f, LoopMode.PingPong, 58, At(g, 58) + 0.35f).Dwell(1.2f);
            m.Prop("stone_block", 40, sledge.Top).On(sledge);

            m.Guard("pre_caveman", 90, At(g, 90)).Busy().Bark("Hit rock. Rock hit back. Fair.");
            m.Guard("pre_caveman", 124, At(g, 124)).Busy();
            m.Guard("pre_shaman", 158, At(g, 158)).Sit().Bark("The hill is angry. The hill is always angry. Dig.");
            m.Prop("stalactite", 124, 15.6f - 2.2f);

            m.Focus(66, 19).Focus(96, 16).Focus(128, 12).Focus(140, 10.5f);
            m.Boost(60, 20);
            m.Coins(30, 32, 46, 29, 4);
            m.Relic(173, 7);

            m.Decor("cycad", 12, 26, 1.1f, -2).Decor("fern", 34, At(g, 34)).Decor("rock_small", 48, At(g, 48)).Decor("crystals", 86, At(g, 86), 0.8f)
             .Decor("skull_pile", 106, At(g, 106), 0.8f).Decor("cave_painting", 120, 11, 1f, -2).Decor("crystals", 152, At(g, 152), 0.7f)
             .Decor("mushrooms", 166, 5).Decor("standing_stone", 100, 38, 1f, -2).Decor("cycad", 150, 42.6f, 1f, -2).Decor("bones", 60, At(g, 60));
            m.Wildlife("pterosaur", 80, 48, 3).Wildlife("lizard", 130, 40.4f, 1).Wildlife("dragonfly", 26, 24, 2);

            m.Optional(OptKind.ArrowsAtMost, 3).Optional(OptKind.EnvironmentKills, 1);
            return m.Build();
        }
    }
}
