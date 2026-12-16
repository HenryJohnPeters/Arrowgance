using ArrowDynamics.Core;
using static ArrowDynamics.Content.PrehistoricKit;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Prehistoric missions 13-20. Long flights and several objectives at once: the bird cliffs,
    /// the lava caves, a rope bridge, the volcano's chimney, the egg cavern, Grok's winter fort,
    /// his heir, and finally Grok himself in the caldera.
    /// </summary>
    public static class PrehistoricLate
    {
        /// <summary>Mission 13 — the bird cliffs. War-totems slung over a cleft on vines, a sea-cliff updraft to get there.</summary>
        public static MissionDef PeckingOrder()
        {
            var m = new MissionBuilder("Pecking Order", MissionType.Siege)
                .Summary("Grok has built an eyrie on the bird cliffs and hung his war-totems over the cleft. Bring them down.")
                .Size(220, 70).Archer(8, 28).Quiver(5).Time(TimeOfDay.Day)
                .Brief("client", "Grok has moved his war-totems to the bird cliffs. He hangs them over the cleft, where the sky-lizards nest.")
                .Brief("hero", "Why there?")
                .Brief("client", "Because nobody can reach them. He is very pleased with himself. He has carved his own face on the third one.")
                .Brief("hero", "The wind comes up that cliff like a chimney.")
                .Brief("client", "Then let it carry you. Figuratively. Do not jump. We have a word for people who jump. It is 'Thag'.")
                .Outro("client", "Three totems at the bottom of the cleft. The birds have already started nesting in Grok's face.")
                .Hint("Steer into the sea-cliff updraft and ride it up. Each platform hangs on two vines. The loose rock on the far rim helps.");

            var g = new float[] { -10, 28, 22, 28, 28, 20, 34, 10, 38, 4, 42, 1, 84, 1, 88, 6, 230, 6 };
            m.Ground(g);
            m.Water(36, 1, 88, 5);
            // The cliff: a sea cave at the waterline, the front block, the cleft, and the far rim sloping into it.
            m.Solid(Mat.Stone, 92, 9.5f, 92, 46, 138, 46, 138, 4, 101, 4, 101, 9.5f);
            var rim = new float[] { 152, 44, 160, 46 };
            m.Solid(Mat.Stone, 152, 4, 152, 44, 160, 46, 230, 46, 230, 4);

            // The sea-cliff updraft.
            m.Wind(84, 5, 91, 62, 0, 26);

            // Two hanging platforms in the cleft, each with a war-totem; a lookout on the upper one.
            var p1 = m.Box(Mat.Wood, 145, 36, 10.6f, 0.4f).Flammable();
            m.Rope(null, 138, 39.5f, p1, 140.2f, 36.4f);
            m.Rope(null, 152, 39.5f, p1, 149.8f, 36.4f);
            m.Prop("totem", 144.4f, 36.4f).Hp(25).Objective();
            m.Guard("pre_caveman", 147.6f, 36.4f).Sit().Bark("Up high. Grok say up high is safe. Grok not up high.");
            var p2 = m.Box(Mat.Wood, 145, 22, 10.6f, 0.4f).Flammable();
            m.Rope(null, 138, 25.5f, p2, 140.2f, 22.4f);
            m.Rope(null, 152, 25.5f, p2, 149.8f, 22.4f);
            m.Prop("totem", 145.6f, 22.4f).Hp(25).Objective();
            // The loose rock on the far rim: off it goes, through both platforms.
            m.Prop("boulder_large", 156, Roll(rim, 156, 1.5f)).Precarious();

            // The far top: Grok's own totem by the signal fire.
            m.Prop("campfire", 168, 46);
            m.Fire(166.6f, 46, 169.4f, 50.5f);
            var t3 = m.Stack("totem", 173.5f, 46, 3);
            t3[2].Objective();
            m.Prop("hide_tent", 188, 46);
            m.Guard("pre_brute", 196, 46).Sentry();
            m.Guard("pre_spearman", 118, 46).Patrol(104, 132);

            m.Focus(87.5f, 26).Focus(87.5f, 46).Focus(145, 52).Focus(160, 54);
            m.Boost(110, 58);
            m.Coins(87.5f, 32, 87.5f, 40, 3);
            m.Coins(118, 58, 136, 55, 3);
            m.Relic(97.5f, 7.6f);

            m.Decor("cycad", 10, 28, 1.1f, -2).Decor("fern", 18, 28).Decor("grass_tuft", 24, At(g, 24)).Decor("rock_small", 40, 1.6f)
             .Decor("nest", 96, 46, 0.9f).Decor("nest", 126, 46, 1f).Decor("nest", 214, 46, 0.8f).Decor("crystals", 99.5f, 6, 0.6f)
             .Decor("standing_stone", 206, 46, 1f, -2).Decor("skull_pile", 180, 46).Decor("bones", 145, 6, 1f).Decor("cycad", 224, 46, 1f, -2);
            m.Wildlife("pterosaur", 140, 58, 4).Wildlife("pterosaur", 60, 40, 2).Wildlife("dragonfly", 20, 30, 2).Wildlife("lizard", 110, 46, 1);

            m.Optional(OptKind.CutRopes, 3).Optional(OptKind.EnvironmentKills, 1);
            return m.Build();
        }

        /// <summary>Mission 14 — the lava caves. Three captives in three chambers, the deepest on Grok's altar.</summary>
        public static MissionDef HotUnderTheCollar()
        {
            var m = new MissionBuilder("Hot Under the Collar", MissionType.Rescue)
                .Summary("Grok's fire-priest has taken three gatherers into the lava caves. He means to give them to the mountain.")
                .Size(230, 64).Archer(8, 30).Quiver(6).Time(TimeOfDay.Interior).Weather(Weather.Embers)
                .Brief("client", "Grok's fire-priest has taken three of my people into the burning caves. He says the mountain is hungry.")
                .Brief("hero", "Is it?")
                .Brief("client", "It is a mountain. But the priest is very persuasive, and he has a large friend with a club.")
                .Brief("hero", "One cage in the first cave. One in the second. And the last on the altar.")
                .Brief("client", "The cave goes down and down. Your arrow will like it more than you would.")
                .Outro("client", "All three out, and only one of them singed. The mountain will have to make do with the priest.")
                .Hint("The second cage hangs from a timber: cut the vine or burn the timber. The last gatherer walks free when both captors are down.");

            var g = new float[] { -10, 30, 18, 30, 24, 26, 44, 24, 50, 22, 74, 22, 77, 16, 78, 13, 90, 13, 92, 16, 94, 18, 120, 18, 124, 10,
                150, 10, 166, 8, 206, 8, 208, 4, 222, 4, 240, 4 };
            m.Ground(g);
            m.Ceiling(-10, 58, 30, 52, 44, 38, 60, 38, 74, 34, 78, 25, 90, 24, 94, 34, 110, 40, 140, 36, 150, 24, 164, 16, 168, 24, 180, 30, 210, 30, 222, 26, 240, 26);
            m.Lava(78, 13, 90, 16);
            m.Lava(208, 4, 222, 6);

            // First cave: a cage on the roof, two guards underneath.
            var c1 = m.Hang("bone_cage", 60, 38, 4);
            m.Captive("pre_gatherer", c1);
            m.Guard("pre_spearman", 54, 22).Patrol(51, 57);
            m.Guard("pre_caveman", 68, 22).Sit().Bark("Cage go up. Cage go down. Cage never go away.");

            // Second cave: a timber between two rock posts, a cage on a vine from it, and a fire-pit beside.
            m.Block(Mat.Stone, 102.5f, 18, 103.5f, 31);
            m.Block(Mat.Stone, 112.5f, 18, 113.5f, 31);
            var beam = m.Box(Mat.Wood, 108, 31, 11, 0.6f).Static().Flammable().Hp(30);
            var c2 = m.Prop("bone_cage", 108, 31 - 3 - 2.4f).Dynamic();
            m.Rope(beam, 108, 31, c2, 108, c2.Top);
            m.Captive("pre_gatherer", c2);
            m.Prop("campfire", 97, 18);
            m.Fire(95.6f, 18, 98.4f, 23);
            m.Guard("pre_brute", 117, 18).Sleep();
            m.Guard("pre_spearman", 136, 10).Patrol(128, 146);

            // The altar cave: the priest, his executioner, and the third gatherer between them.
            m.Target("pre_shaman", 186, 8).Busy().Bark("The mountain asks. The mountain receives. The mountain does not do refunds.");
            m.Target("pre_brute", 197, 8).Sentry();
            m.Hostage("pre_gatherer", 191.5f, 8).Sit().Bark("I am very stringy. Everybody says so.");
            m.Prop("stalactite", 186, 30 - 2.2f);
            m.Prop("stalactite", 197, 30 - 2.2f);
            m.Prop("gas_pod", 200.6f, 30 - 1.2f);
            m.Prop("campfire", 203.5f, 8);

            m.Focus(40, 32).Focus(84, 20).Focus(118, 28).Focus(150, 16).Focus(170, 16);
            m.Boost(70, 28).Boost(146, 18);
            m.Coins(30, 34, 46, 30, 3);
            m.Coins(152, 15, 164, 12.5f, 3);
            m.Relic(125, 37);

            m.Decor("cave_painting", 36, 25.6f, 1.2f, -2).Decor("mushrooms", 46, At(g, 46)).Decor("skull_pile", 62, 22).Decor("crystals", 72, 22, 0.8f)
             .Decor("bones", 100, 18).Decor("crystals", 121, 14, 0.7f, -2).Decor("skull_pile", 140, 10).Decor("standing_stone", 178, 8, 0.9f, -2)
             .Decor("bones", 182, 8).Decor("skull_pile", 202, 8, 0.8f).Decor("cave_painting", 193, 14, 1.4f, -2).Decor("mushrooms", 158, At(g, 158));
            m.Wildlife("lizard", 60, 22, 2).Wildlife("lizard", 140, 10, 1).Wildlife("dragonfly", 20, 34, 2);

            m.Optional(OptKind.NoCivilianHarm).Optional(OptKind.Pickups, 6);
            return m.Build();
        }

        /// <summary>Mission 15 — the rope bridge. Grok's envoy and escort walk to Oona's border across a gorge.</summary>
        public static MissionDef BurningBridges()
        {
            var m = new MissionBuilder("Burning Bridges", MissionType.Ambush)
                .Summary("Grok's envoy is walking to Oona's border to deliver an ultimatum. Between them is one rope bridge.")
                .Size(240, 64).Archer(8, 44).Quiver(5).Time(TimeOfDay.Dusk)
                .Brief("client", "Grok is sending an envoy with an ultimatum. His son, with his largest friend and a man with a spear.")
                .Brief("hero", "What does the ultimatum say?")
                .Brief("client", "'Give Grok everything.' It is the same one as last year. I would rather not hear it again.")
                .Brief("hero", "They cross the gorge on the rope bridge.")
                .Brief("client", "We built that bridge. I am prepared to make a sacrifice.")
                .Outro("client", "No envoy, no ultimatum, no bridge. That is what we call diplomacy here.")
                .Hint("The near vine hides under the stone arch: come in low and level. Torches at each end light arrows. The far path runs under loose spikes.");

            var g = new float[] { -10, 44, 20, 44, 26, 34, 34, 30, 84, 30, 85.5f, 4, 114.5f, 4, 116, 30, 250, 30 };
            m.Ground(g);
            m.Water(85.5f, 4, 114.5f, 6);
            // Oona's gate: a stone arch over the near bridgehead. Past it, the envoy has arrived.
            m.Solid(Mat.Stone, 60, 30, 60, 40.5f, 88, 40.5f, 88, 36.5f, 63, 36.5f, 63, 30);
            // The far path runs through a rock knoll with loose spikes in its roof.
            m.Solid(Mat.Stone, 146, 39, 176, 39, 179, 44, 162, 48.5f, 143, 44);
            m.Backdrop(Mat.Stone, 146, 30, 146, 39, 176, 39, 176, 30);
            m.Prop("stalactite", 155, 39 - 2.2f);
            m.Prop("stalactite", 161, 39 - 2.2f);
            m.Prop("stalactite", 167, 39 - 2.2f);

            // The bridge: eight hinged planks, a vine from each end up to a stone post.
            m.Block(Mat.Stone, 82.6f, 30, 84, 35);
            m.Block(Mat.Stone, 116, 30, 117.4f, 35);
            const float l = 84, r = 116, y = 30, gap = 0.25f;
            const int planks = 8;
            float w = (r - l - gap * 2f) / planks;
            PieceRef prev = null, first = null;
            for (int i = 0; i < planks; i++)
            {
                float cx = l + gap + w * (i + 0.5f);
                var p = m.Box(Mat.Wood, cx, y - 0.25f, w - 0.06f, 0.25f).Flammable().Hp(18);
                if (prev != null) m.Hinge(prev, p, cx - w * 0.5f, y - 0.125f);
                else first = p;
                prev = p;
            }
            m.Rope(null, 83.3f, 35, first, first.Left + 0.1f, y - 0.05f);
            m.Rope(null, 116.7f, 35, prev, prev.Right - 0.1f, y - 0.05f);
            m.Prop("torch", 81.6f, 30);
            m.Prop("torch", 118.4f, 30);

            // The envoy and his escort, walking in from Grok's side. At the arch they have arrived.
            m.Target("pre_shaman", 204, 30).March(64, 0, 1.3f).Bark("Father says: give Grok everything. Father also says: please.");
            m.Target("pre_brute", 208, 30).March(64, 0.4f, 1.3f);
            m.Target("pre_spearman", 212, 30).March(64, 0.8f, 1.3f);
            m.Guard("pre_caveman", 162, 48.5f).Sit();
            m.Prop("hide_tent", 228, 30);
            m.Prop("campfire", 222, 30);

            m.Boost(48, 56).Boost(96, 52);
            m.Focus(66, 34).Focus(132, 44).Focus(150, 34);
            m.Coins(70, 56, 90, 54, 3);
            m.Relic(100, 9);

            m.Decor("cycad", 10, 44, 1.2f, -2).Decor("fern", 16, 44).Decor("standing_stone", 46, 30, 1f, -1).Decor("skull_pile", 74, 30, 0.8f)
             .Decor("rope_coil", 80, 30).Decor("fern", 100, 4, 0.8f, -2).Decor("rock_small", 108, 4).Decor("rope_coil", 120, 30)
             .Decor("bones", 140, 30).Decor("cave_painting", 160, 32, 1f, -2).Decor("cycad", 190, 30, 1.2f, -2).Decor("fern", 214, 30)
             .Decor("standing_stone", 234, 30, 0.9f, -2).Decor("nest", 156, 46.1f, 0.6f, -1);
            m.Wildlife("pterosaur", 100, 52, 3).Wildlife("dragonfly", 100, 8, 3).Wildlife("lizard", 130, 30, 1);

            m.Optional(OptKind.EnvironmentKills, 3).Optional(OptKind.ArrowsAtMost, 2);
            return m.Build();
        }

        /// <summary>Mission 16 — the volcano's chimney. Weave down past the baffles, along the bottom, into the Firekeeper's chamber.</summary>
        public static MissionDef FireDrill()
        {
            var m = new MissionBuilder("Fire Drill", MissionType.Assassination)
                .Summary("Grok's Firekeeper tends the eternal flame deep in the volcano. The only way down is the chimney. Or the other chimney.")
                .Size(200, 84).Archer(8, 60).Quiver(4).Time(TimeOfDay.Dusk).Weather(Weather.Ash)
                .Brief("client", "Grok's fire comes from the Firekeeper. He lives at the bottom of the mountain and lends it out at a price.")
                .Brief("hero", "What price?")
                .Brief("client", "Loyalty. Meat. Daughters, occasionally. Without him, Grok's people would have to rub sticks together like us.")
                .Brief("hero", "The chimney's full of ledges. And there's steam.")
                .Brief("client", "The steam comes and goes. Like the Firekeeper's daughters.")
                .Outro("hero", "The Firekeeper's out. The fire isn't. It'll manage without him.")
                .Hint("Weave down past the ledges and wait out the steam. The fumarole further on drops straight to the tunnel, if you can reach it.");

            var g = new float[] { -10, 60, 26, 60, 28, 10, 120, 10, 122, 8, 140, 8, 141, 4, 151, 4, 152, 8, 180, 8, 184, 66, 210, 66 };
            m.Ground(g);
            // The mountain: the shaft at x 28-50, the fumarole at x 98-101, the chamber at x 120-183.
            m.Solid(Mat.Stone, 50, 16, 50, 64, 98, 64, 98, 16);
            m.Solid(Mat.Stone, 101, 16, 101, 38, 104, 38, 104, 41, 101, 41, 101, 64, 186, 64, 186, 20, 180, 30, 170, 36, 140, 36, 126, 30, 120, 16);
            // Ledges in the shaft, alternating sides.
            m.Block(Mat.Stone, 24, 49, 43, 51);
            m.Block(Mat.Stone, 35, 39, 52, 41);
            m.Block(Mat.Stone, 24, 29, 43, 31);
            // Steam through the second gap, on and off.
            m.Wind(28.2f, 31, 35, 49, 0, 30).Blink(2f, 2.5f);
            m.Prop("gas_pod", 40, 41);
            m.Prop("gas_pod", 37, 31);
            m.Backdrop(Mat.Stone, 28, 10, 28, 64, 50, 64, 50, 10);
            m.Backdrop(Mat.Stone, 120, 8, 120, 16, 126, 30, 140, 36, 170, 36, 180, 30, 183, 20, 183, 8);

            // The chamber: the dais, the eternal flame, the Firekeeper, his minders.
            m.Block(Mat.Stone, 159, 8, 169, 10);
            m.Prop("campfire", 166.5f, 10);
            m.Fire(165.2f, 10, 167.8f, 15.5f);
            m.Target("pre_shaman", 162.5f, 10).Busy().Bark("Fire is lent. Fire is not given. Fire is definitely not returned.");
            m.Prop("stalactite", 162.5f, 36 - 2.2f);
            m.Prop("gas_pod", 159, 36 - 1.2f);
            m.Lava(141, 4, 151, 6.5f);
            m.Guard("pre_brute", 132, 8).Sentry();
            m.Guard("pre_brute", 176, 8).Sleep();
            m.Guard("pre_caveman", 155, 8).Busy();

            m.Focus(46, 54).Focus(40, 46).Focus(38, 34).Focus(46, 22).Focus(70, 13).Focus(110, 13).Focus(99.5f, 30);
            m.Boost(48, 68).Boost(78, 68);
            m.Coins(30, 54, 42, 54, 3);
            m.Coins(80, 13, 92, 13, 3);
            m.Relic(102.5f, 39.5f);

            m.Decor("standing_stone", 14, 60, 1f, -2).Decor("skull_pile", 20, 60).Decor("geyser", 31.6f, 31, 1f, -1).Decor("crystals", 60, 10, 0.8f)
             .Decor("mushrooms", 90, 10).Decor("cave_painting", 150, 18, 1.3f, -2).Decor("skull_pile", 172, 8).Decor("bones", 128, 8)
             .Decor("crystals", 182, 8, 0.7f).Decor("rock_small", 140, 64).Decor("geyser", 99.5f, 64, 0.8f, -2).Decor("bones", 60, 64);
            m.Wildlife("pterosaur", 60, 70, 2).Wildlife("lizard", 70, 64, 1).Wildlife("dragonfly", 16, 62, 2);

            m.Optional(OptKind.Distance, 120).Optional(OptKind.ChainReaction, 2);
            return m.Build();
        }
    }
}
