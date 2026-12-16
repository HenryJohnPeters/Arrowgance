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
            // The timber sits low enough that the long arrow to the altar clears it without a hairpin climb.
            m.Block(Mat.Stone, 102.5f, 18, 103.5f, 29);
            m.Block(Mat.Stone, 112.5f, 18, 113.5f, 29);
            var beam = m.Box(Mat.Wood, 108, 29, 11, 0.6f).Static().Flammable().Hp(30);
            var c2 = m.Prop("bone_cage", 108, 29 - 3 - 2.4f).Dynamic();
            m.Rope(beam, 108, 29, c2, 108, c2.Top);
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
            // A gas pod in the roof between them: pop it and both stalactites come down, so one arrow does it.
            m.Prop("gas_pod", 191.5f, 30 - 1.2f);
            m.Prop("campfire", 203.5f, 8);

            // Focus at (95, 25.5): at the foot of the climb out of the lava passage, for the steer up over the timber.
            m.Focus(40, 32).Focus(84, 20).Focus(95, 25.5f).Focus(118, 28).Focus(150, 16).Focus(170, 16);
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
            // The vine posts stand beside the path, not across it (solid, they stopped the envoy dead).
            m.Backdrop(Mat.Stone, 82.6f, 30, 84, 30, 84, 35, 82.6f, 35);
            m.Backdrop(Mat.Stone, 116, 30, 117.4f, 30, 117.4f, 35, 116, 35);
            const float l = 84, r = 116, y = 30, gap = 0.25f;
            const int planks = 8;
            float w = (r - l - gap * 2f) / planks;
            PieceRef prev = null, first = null;
            for (int i = 0; i < planks; i++)
            {
                float cx = l + gap + w * (i + 0.5f);
                var p = m.Box(Mat.Wood, cx, y - 0.25f, w - 0.06f, 0.25f).Flammable().Hp(18);
                if (prev != null) m.Hinge(prev, p, cx - w * 0.5f, y - 0.125f).Latched(); // rigid deck (see SetPieces.RopeBridge)
                else first = p;
                prev = p;
            }
            m.Rope(null, 83.3f, 35, first, first.Left + 0.1f, y - 0.05f);
            m.Rope(null, 116.7f, 35, prev, prev.Right - 0.1f, y - 0.05f);
            m.Prop("torch", 81.6f, 30);
            m.Prop("torch", 118.4f, 30);

            // The envoy and his escort, walking in from Grok's side. At the arch they have arrived.
            m.Target("pre_shaman", 181, 30).March(64, 0, 1.6f).Bark("Father says: give Grok everything. Father also says: please.");
            m.Target("pre_brute", 185, 30).March(64, 0.4f, 1.6f);
            m.Target("pre_spearman", 189, 30).March(64, 0.8f, 1.6f);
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
            /// <summary>Mission 17 — the egg cavern. Five stolen eggs on ledges in a nesting cave, and not long before they hatch.</summary>
        public static MissionDef EggTimer()
        {
            var m = new MissionBuilder("Egg Timer", MissionType.Sabotage)
                .Summary("Grok has stolen five giant eggs and means to raise what hatches as war-beasts. They hatch soon.")
                .Size(220, 64).Archer(8, 20).Quiver(5).Time(TimeOfDay.Dawn).TimeLimit(100)
                .Brief("client", "Grok's men robbed the great nests on the cliffs. Five eggs, each the size of a child, kept warm in the deep cave.")
                .Brief("hero", "What's in them?")
                .Brief("client", "Something with teeth that will grow up thinking Grok is its mother. They crack before the sun is high.")
                .Brief("hero", "Then I'll crack them first.")
                .Outro("client", "No eggs. Grok will have to raise his army the usual way, which takes longer and involves Grok.")
                .Hint("Eggs shatter and the arrow flies on: line two up. The last lies low under the hanging rock at the back. Mind the clock.");

            var g = new float[] { -10, 20, 26, 20, 32, 10, 230, 10 };
            m.Ground(g);
            m.Ceiling(-10, 70, 56, 70, 58, 26, 70, 28, 100, 36, 140, 46, 170, 40, 184, 34, 186, 16, 196, 16, 198, 30, 230, 30);
            // Rock pillars with nests on top, each taller than the last.
            m.Block(Mat.Stone, 76, 10, 86, 14);
            m.Block(Mat.Stone, 103, 10, 113, 24);
            m.Block(Mat.Stone, 133, 10, 146, 38);

            m.Prop("dino_egg", 81, 14).Objective();
            m.Prop("dino_egg", 107.4f, 24).Objective();
            m.Prop("dino_egg", 108.6f, 24).Objective();
            m.Prop("dino_egg", 138.5f, 38).Objective();
            m.Prop("gas_pod", 142.6f, 38);
            m.Prop("dino_egg", 191.5f, 10).Objective();

            m.Guard("pre_caveman", 93, 10).Sit().Bark("Egg warm. Egg big. Egg... moved?");
            m.Guard("pre_spearman", 124, 10).Patrol(118, 130);
            m.Guard("pre_sabretooth", 164, 10).Sleep();
            m.Guard("pre_caveman", 178, 10).Busy();
            m.Prop("campfire", 96.6f, 10);
            m.Prop("stalactite", 178, 37.6f - 2.2f);

            m.Boost(52, 26).Boost(158, 39);
            m.Focus(70, 22).Focus(120, 30).Focus(160, 40).Focus(176, 22).Focus(184, 13);
            m.Coins(36, 24, 52, 26, 3);
            m.Relic(146.5f, 43.4f);

            m.Decor("nest", 81, 14, 0.8f).Decor("nest", 108, 24, 1.1f).Decor("nest", 139, 38, 0.9f).Decor("nest", 191.5f, 10, 0.8f)
             .Decor("cave_painting", 124, 16, 1.4f, -2).Decor("crystals", 100, 10, 0.8f).Decor("bones", 150, 10).Decor("skull_pile", 170, 10)
             .Decor("cycad", 12, 20, 1.1f, -2).Decor("fern", 22, 20).Decor("mushrooms", 206, 10).Decor("crystals", 214, 10, 0.7f, -2);
            m.Wildlife("pterosaur", 30, 50, 4).Wildlife("lizard", 90, 10, 2).Wildlife("dragonfly", 18, 23, 2);

            m.Optional(OptKind.ArrowsAtMost, 3).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 18 — Grok's winter fort on the glacier. A log gate, a hide hall under the ice, a meat store on stilts.</summary>
        public static MissionDef WinterQuarters()
        {
            var m = new MissionBuilder("Winter Quarters", MissionType.Siege)
                .Summary("Grok winters in a fort on the glacier: a log gate, a great hall under the ice, and a meat store on stilts.")
                .Size(260, 64).Archer(8, 22).Quiver(6).Time(TimeOfDay.Dawn).Weather(Weather.Snow)
                .Brief("client", "Grok's winter fort. He keeps his meat there, his warriors there, and his opinion of himself there.")
                .Brief("hero", "Gate, hall, store.")
                .Brief("client", "Burn the hall, the store goes hungry. Break the gate, the cold gets in. Do all three and Grok will have to visit me.")
                .Brief("hero", "The wind's behind us off the ice.")
                .Brief("client", "The ice has always been on my side. It has never said so.")
                .Outro("client", "Grok's fort is a hole in the snow. He will call his war-chiefs together to be cross about it.")
                .Hint("The tailwind carries arrows far. A boulder hangs over the gate from the ice arch. Light up at the bonfire and fly in under the overhang.");

            var g = new float[] { -10, 22, 30, 22, 36, 16, 60, 14, 112, 14, 116, 18, 270, 18 };
            m.Ground(g);
            m.Wind(34, 23, 150, 58, 5, 0);   // above the ice-block wall: ice has no grip in a gale
            // The ice arch over the gate, and the overhang the hall and store shelter under.
            m.Solid(Mat.Ice, 117, 34, 132, 34, 133, 37, 116, 37);
            m.Solid(Mat.Ice, 176, 30, 240, 30, 252, 18, 270, 18, 270, 56, 210, 52, 186, 44);

            // The gate, its watch-fire, and the ice-block wall beside it.
            m.Box(Mat.Wood, 124, 18, 1.2f, 5.5f).Static().Flammable().Objective().Hp(50);
            m.Stack("ice_block", 121.6f, 18, 3);
            m.Prop("campfire", 117.6f, 18);
            m.Fire(116.4f, 18, 118.8f, 22.4f);
            m.Hang("boulder_large", 124, 34, 1);

            // The courtyard bonfire.
            m.Prop("campfire", 160, 18);
            m.Fire(158.6f, 18, 161.4f, 23);
            m.Prop("hide_tent", 148, 18);

            // The great hall and the meat store, under the ice.
            m.Box(Mat.Cloth, 200, 18, 12, 5).Static().Flammable().Objective().Hp(60);
            var tops = m.Scaffold(226, 18, 4, 2);
            m.Prop("meat_rack", 226, tops[1]).Objective();
            m.Prop("ice_block", 214, 18);
            m.Prop("ice_block", 215.5f, 18);

            m.Guard("pre_brute", 140, 18).Sentry();
            m.Guard("pre_spearman", 176, 18).Patrol(166, 186);
            m.Guard("pre_caveman", 210, 18).Sit().Bark("Inside warm. Outside cold. Grok say this is called 'strategy'.");
            m.Guard("pre_shaman", 236, 18).Busy();

            m.Boost(52, 42);
            m.Focus(100, 36).Focus(150, 26).Focus(178, 25).Focus(214, 26);
            m.Coins(60, 44, 90, 42, 4);
            m.Relic(125, 38.4f);

            m.Decor("standing_stone", 16, 22, 1f, -2).Decor("rock_small", 44, At(g, 44)).Decor("bones", 80, 14).Decor("crystals", 104, 14, 0.8f, -2)
             .Decor("skull_pile", 130, 18).Decor("bones", 168, 18, 0.8f).Decor("crystals", 192, 18, 0.7f).Decor("giant_ribcage", 244, 18, 0.9f, -2)
             .Decor("crystals", 254, 20, 1f, -2).Decor("bush", 26, 22, 0.8f);
            m.Wildlife("pterosaur", 90, 50, 2).Wildlife("lizard", 150, 18, 1);

            m.Optional(OptKind.ArrowsAtMost, 4).Optional(OptKind.AllHostiles);
            return m.Build();
        }

        /// <summary>Mission 19 — the war council on the volcano's flank. Three chiefs, three ways for the mountain to object.</summary>
        public static MissionDef CouncilOfWar()
        {
            var m = new MissionBuilder("Council of War", MissionType.Assassination)
                .Summary("Grok's three war-chiefs are meeting on the volcano's flank to plan the end of Oona. End the meeting.")
                .Size(300, 72).Archer(8, 40).Quiver(5).Time(TimeOfDay.Dusk).Weather(Weather.Embers)
                .Brief("client", "Grok's war-chiefs are holding council on the mountain. The agenda is me.")
                .Brief("hero", "How many?")
                .Brief("client", "Three. The big one sits by the council fire. The bone-reader is at the gas vents. The captain stands on the spit in the fire lake, behind his shield, because he is clever.")
                .Brief("hero", "Clever people stand under rocks too.")
                .Outro("client", "No council. Grok has nobody left to tell him he is right. He will have to come and say it himself.")
                .Hint("Rock on the tower, gas by the vents, rock over the spit. Ride the heat off the fire lake to reach the captain, or go round behind him.");

            var g = new float[] { -10, 40, 24, 40, 30, 32, 44, 26, 110, 24, 114, 18, 118, 16, 186, 16, 190, 8, 194, 3, 262, 3, 266, 10, 290, 22, 310, 22 };
            m.Ground(g);
            m.Lava(194, 3, 262, 6);
            m.Tar(122, 15, 146, 17);

            // The council fire under a balanced slab on a rock tower.
            m.Solid(Mat.Stone, 92, 24, 92, 36, 100, 36, 101, 24);
            m.Prop("rock_slab", 90.8f, 36).Precarious();
            m.Prop("campfire", 85.4f, At(g, 85.4f));
            m.Target("pre_brute", 90.4f, At(g, 90.4f)).Sit().Bark("Council say: hit Oona. Council always say that. Good council.");
            m.Guard("pre_caveman", 80, At(g, 80)).Sit();

            // The vents: a shelf of rock over a field of gas pods, the bone-reader in the middle.
            m.Solid(Mat.Stone, 150, 24, 186, 24, 190, 30, 160, 32, 146, 28);
            m.Prop("gas_pod", 151, 16);
            m.Prop("gas_pod", 154.6f, 16);
            m.Prop("gas_pod", 158.2f, 16);
            m.Prop("gas_pod", 161.8f, 16);
            m.Prop("gas_pod", 168.6f, 16);
            m.Target("pre_shaman", 165.2f, 16).Busy().Bark("The smoke says victory. The smoke also says cough.");
            m.Guard("pre_spearman", 176, 16).Patrol(172, 182);

            // The fire lake: heat rising off it, a spit of rock, the captain behind his shield, a loose rock overhead.
            m.Wind(188, 8, 196, 62, 0, 24);
            m.Block(Mat.Stone, 236, 3, 256, 12);
            m.Target("pre_spearman", 246, 12).Sentry().Shield().Bark("Shield good. Shield very good. Shield covers... most.");
            m.Solid(Mat.Stone, 244, 30, 262, 30, 300, 40, 300, 46, 250, 38);
            m.Prop("boulder_large", 247, 30 - 3).Precarious();

            m.Boost(48, 54).Boost(120, 36).Boost(192, 50);
            m.Focus(70, 30).Focus(140, 20).Focus(192, 30).Focus(220, 40).Focus(266, 20);
            m.Coins(192, 36, 192, 44, 3);
            m.Coins(205, 48, 225, 44, 3);
            m.Relic(192, 66);

            m.Decor("cycad", 12, 40, 1.2f, -2).Decor("standing_stone", 64, At(g, 64), 1f, -2).Decor("skull_pile", 96, 36).Decor("bones", 74, At(g, 74))
             .Decor("geyser", 156.4f, 16, 0.7f, -2).Decor("crystals", 180, 16, 0.8f).Decor("skull_pile", 252, 12, 0.7f).Decor("rock_small", 270, At(g, 270))
             .Decor("cycad", 296, 22, 1f, -2).Decor("fern", 34, At(g, 34)).Decor("geyser", 192, 3, 1.2f, -1).Decor("cave_painting", 170, 18, 1f, -2);
            m.Wildlife("pterosaur", 140, 56, 3).Wildlife("lizard", 60, At(g, 60), 1).Wildlife("dragonfly", 110, 30, 2);

            m.Optional(OptKind.Headshots, 1).Optional(OptKind.ArrowsAtMost, 4);
            return m.Build();
        }

        /// <summary>Mission 20 — Chief Grok in the caldera. A rock on a vine, spikes in the arch, logs on the slope; lava when he loses his temper.</summary>
        public static MissionDef UnreasonableDemands()
        {
            var m = new MissionBuilder("Unreasonable Demands", MissionType.Boss)
                .Summary("Chief Grok the Unreasonable is waiting in the caldera. He has invented fire, lava and you on fire, in that order.")
                .Size(210, 72).Archer(22, 34).Quiver(8).Time(TimeOfDay.Dusk).Weather(Weather.Embers)
                .Brief("client", "Grok has come down from the mountain to his throne in the fire-pit. He says he will make one demand and then eat you.")
                .Brief("GROK", "GROK DEMAND EVERYTHING. THEN GROK EAT SMALL MAN. THEN GROK DEMAND MORE.")
                .Brief("hero", "He's wrapped in bone from neck to knee.")
                .Brief("client", "There is a rock on a vine over his throne, spikes in the arch, and logs on the slope he had cut for his own fires. He is not a planner.")
                .Brief("hero", "Then we'll do the planning for him.")
                .Outro("client", "Grok is gone. Nobody has ever made the mountain listen to them before. It did not enjoy it either.")
                .Outro("hero", "That's your list done, then.")
                .Hint("Arrows glance off his bone plate; his arms and legs are bare. Drop the rock, the spikes and the logs on him. He floods the floor when cross.");
            m.BossName("Chief Grok the Unreasonable");

            var g = new float[] { -10, 34, 26, 34, 32, 22, 36, 12, 38, 4, 50, 4, 52, 10, 84, 10, 88, 14, 110, 14, 116, 10, 150, 10, 170, 20, 190, 30, 220, 32 };
            m.Ground(g);
            m.Lava(38, 4, 50, 7);
            // A natural basalt arch over the throne: nothing lobbed comes down on him, only things dropped.
            m.Solid(Mat.Stone, 80, 40, 120, 40, 123, 44, 77, 44);
            m.Backdrop(Mat.Stone, 88, 14, 88, 22, 110, 22, 110, 14);

            // Big hit one: the rock on a vine over the throne.
            var rock = m.Hang("boulder_large", 99, 40, 6);
            // Big hit two: spikes in the arch.
            m.Prop("stalactite", 92, 40 - 2.2f);
            m.Prop("stalactite", 106, 40 - 2.2f);
            m.Prop("gas_pod", 113, 40 - 1.2f);
            // Big hit three: Grok's firewood, tied off on the slope above the right-hand floor.
            var g2 = g;
            // Placed touching, where they settle (tools/Playtest settle).
            var log1 = m.Prop("log", 171.78f, Roll(g2, 171.78f, 0.6f)).Rot(5);
            m.Prop("log", 172.85f, Roll(g2, 172.85f, 0.6f)).Rot(5);
            m.Prop("log", 173.92f, Roll(g2, 173.92f, 0.6f)).Rot(5);
            // Tied off uphill: the logs lean downhill on the lowest one, and the rope holds it back.
            m.Block(Mat.Stone, 177.4f, At(g, 177.4f) - 1, 178.4f, At(g, 178.4f) + 2.6f);
            m.Rope(177.9f, At(g, 177.9f) + 2.2f, log1);

            // What changes when he loses his temper.
            var lavaLeft = m.Lava(52.5f, 10, 84, 11.2f).Off();
            var lavaRight = m.Lava(117, 10, 150, 11.2f).Off();
            var shield = m.Prop("rock_slab", 84, 22).Rot(90).Path(4f, LoopMode.PingPong, 84, 30).Dwell(0.6f).Stopped();
            var eruption = m.Wind(52, 12, 70, 50, 0, 16).Off();

            m.Boss("pre_chief", 99, 14).Patrol(90, 108)
                .Bark("GROK INVENT FIRE. GROK INVENT YOU ON FIRE.")
                .Phase(0.7f, "GROK INVENT LAVA. NOBODY STAND ON FLOOR.",
                    Act.Do(lavaLeft, Verb.Enable), Act.Do(shield, Verb.Start))
                .Phase(0.45f, "SMALL MAN STILL HERE. GROK UNREASONABLE ABOUT THIS.",
                    Act.Do(lavaRight, Verb.Enable), Act.Do(eruption, Verb.Enable))
                .Phase(0.2f, "GROK NOT FINISHED. GROK NEVER FINISHED.",
                    Act.Do(shield, Verb.Stop), Act.Do(eruption, Verb.Disable));

            m.Guard("pre_shaman", 62, 10).Busy().Bark("The bones said this would go well. The bones have been wrong before.");
            m.Guard("pre_spearman", 130, 10).Patrol(122, 144);
            m.Guard("pre_brute", 146, 10).Sentry();

            m.Boost(30, 40).Boost(54, 30);
            m.Focus(44, 30).Focus(64, 24).Focus(124, 30).Focus(150, 36).Focus(160, 26);
            m.Coins(40, 37, 52, 34, 3);
            m.Relic(100, 45.6f);

            m.Decor("standing_stone", 16, 34, 1.1f, -2).Decor("skull_pile", 22, 34).Decor("giant_ribcage", 99, 14, 1.1f, -2).Decor("skull_pile", 92.5f, 14, 0.8f)
             .Decor("bones", 104, 14).Decor("cave_painting", 99, 26, 1.4f, -2).Decor("geyser", 60, 10, 1f, -1).Decor("bones", 138, 10)
             .Decor("crystals", 80, 10, 0.8f).Decor("cycad", 200, 31, 1.1f, -2).Decor("skull_pile", 182, At(g, 182), 0.9f).Decor("rope_coil", 165, At(g, 165));
            m.Wildlife("pterosaur", 100, 62, 3).Wildlife("lizard", 20, 34, 1).Wildlife("dragonfly", 120, 24, 2);

            m.Optional(OptKind.ArrowsAtMost, 6).Optional(OptKind.EnvironmentKills, 2);
            return m.Build();
        }
    }
}
