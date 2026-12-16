using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Medieval missions 1–3: the interactive onboarding. Each teaches exactly one idea
    /// (aim, focus-and-steer, ropes) inside a real contract rather than a separate tutorial mode.
    /// </summary>
    public static class MedievalOnboarding
    {
        /// <summary>Mission 1 — drag, release. Two stationary guards on open ground.</summary>
        public static MissionDef AModestProposal()
        {
            var m = new MissionBuilder("A Modest Proposal", MissionType.Assassination)
                .Summary("Two of Lord Ashby's toll collectors have been collecting from the wrong lord.")
                .Size(90, 40).Archer(8, 6).Quiver(4).Time(TimeOfDay.Day).Tutorial("aim")
                .Brief("client", "Ashby's men are taxing my road. I'd like the road to stop having them on it.")
                .Brief("hero", "Two men, open ground, no wind. I've had harder breakfasts.")
                .Brief("client", "Then you won't mind that I'm paying accordingly.")
                .Outro("hero", "Road's clear. The bow hummed the whole time. I'm choosing not to think about it.")
                .Hint("Drag back anywhere on the screen to draw. Longer drag, faster arrow.");

            m.Ground(-10, 6, 20, 6, 30, 7, 44, 7, 52, 9, 70, 9, 78, 8, 100, 8);

            // Toll post: a little stall with a crate pile for the second man to stand beside.
            m.Target("med_guard", 38, 7).Bark("Toll's tuppence. Fourpence if you argue.");
            m.Target("med_guard", 62, 9).Busy();
            m.Prop("market_stall", 58, 9);
            m.Prop("crate", 65, 9);
            m.Prop("crate", 66.1f, 9);
            m.Prop("crate", 65.5f, 10);
            m.Prop("barrel", 34, 7);
            m.Civilian("med_peasant", 84, 8).Patrol(80, 88);

            m.Coins(18, 12, 30, 15, 4);
            m.Relic(84, 15);
            m.Focus(48, 16);

            m.Decor("oak_tree", 14, 6, 1.1f, -2).Decor("oak_tree", 82, 8, 0.9f, -2).Decor("cart", 46, 7).Decor("banner", 56.4f, 9)
             .Decor("bush", 24, 6.4f).Decor("grass_tuft", 31, 7).Decor("grass_tuft", 68, 9).Decor("well", 70, 9, 1f, -1);
            m.Wildlife("crow", 46, 9, 3).Wildlife("rabbit", 26, 7, 2).Wildlife("chicken", 60, 9, 3);

            m.Optional(OptKind.ArrowsAtMost, 2).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }

        /// <summary>Mission 2 — hold to slow time, drag to steer. The target is behind a wall.</summary>
        public static MissionDef SteeringCommittee()
        {
            var m = new MissionBuilder("Steering Committee", MissionType.Assassination)
                .Summary("A tax assessor is hiding behind a curtain wall. Walls are, it turns out, negotiable.")
                .Size(100, 46).Archer(8, 6).Quiver(4).Time(TimeOfDay.Dawn).Tutorial("focus")
                .Brief("client", "The assessor has shut himself in the old bailey. Nine feet of stone between you and him.")
                .Brief("hero", "The bow does a thing when I hold my breath. Everything slows. The arrow... listens.")
                .Brief("client", "I don't need to understand it. I need it pointed at an accountant.")
                .Outro("hero", "Over the wall and down. I steered an arrow. I'm going to need a sit-down.")
                .Hint("In flight, hold to slow time and drag towards where you want the arrow to go. Focus drains while you hold.");

            m.Ground(-10, 6, 36, 6, 40, 7, 110, 7);
            // Curtain wall with a walkway, and a low inner wall making a courtyard pocket.
            m.Block(Mat.Stone, 46, 7, 49, 19);
            m.Block(Mat.Stone, 45.5f, 19, 49.5f, 20);
            m.Block(Mat.Stone, 78, 7, 80, 13);

            m.Target("med_noble", 60, 7).Bark("You can't shoot me, I'm doing the accounts!");
            m.Guard("med_guard", 47.5f, 20).Sentry();
            m.Guard("med_guard", 70, 7).Patrol(64, 76);

            m.Prop("crate_large", 54, 7);
            m.Prop("barrel", 56, 7);
            m.Prop("hay_bale", 73, 7);
            m.Prop("hay_bale", 74.5f, 7);
            m.Prop("torch", 50.4f, 11);

            m.Focus(40, 22).Focus(52, 24);
            m.Coins(42, 21, 56, 21, 5);
            m.Relic(90, 10);

            m.Decor("banner", 47.5f, 12, 1f, 1).Decor("oak_tree", 20, 6, 1.2f, -2).Decor("tent", 88, 7, 1f, -1).Decor("shield_wall", 48.9f, 9)
             .Decor("bush", 30, 6).Decor("cart", 66, 7, 1f, -1).Decor("grass_tuft", 12, 6);
            m.Wildlife("crow", 47, 21, 2).Wildlife("chicken", 62, 7, 2);

            m.Optional(OptKind.ArrowsAtMost, 1).Optional(OptKind.SpareGuards);
            return m.Build();
        }

        /// <summary>Mission 3 — the environment is a weapon. An armoured knight under a chandelier.</summary>
        public static MissionDef TheChandelierClause()
        {
            var m = new MissionBuilder("The Chandelier Clause", MissionType.Assassination)
                .Summary("Sir Garrick dines in full plate. Your arrows will bounce. The ironmongery overhead will not.")
                .Size(100, 44).Archer(8, 6).Quiver(4).Time(TimeOfDay.Dusk).Tutorial("ropes")
                .Brief("client", "Sir Garrick wears his armour to dinner. To bed, they say. Arrows simply ring off him.")
                .Brief("hero", "Then I shan't shoot him. I'll shoot the thing holding up the thing above him.")
                .Brief("client", "Is that covered under the same fee?")
                .Outro("hero", "Dropped a chandelier on a knight. My old fencing master would be appalled. He's also dead, so.")
                .Hint("Ropes can be cut. Look for what is hanging over your target.");

            m.Ground(-10, 6, 34, 6, 38, 7, 110, 7);
            // Great hall: open archway on the left, tall roof, dais at the back.
            m.Block(Mat.Stone, 44, 13, 46, 19.8f);       // front wall above the arch...
            m.Block(Mat.Stone, 44, 22.6f, 46, 26);       // ...with a glazed window to shoot through
            m.Block(Mat.Stone, 44, 25, 86, 27);          // roof
            m.Block(Mat.Stone, 84, 7, 86, 26);           // back wall
            m.Platform(Mat.Stone, 70, 84, 8.5f, 1.5f);   // dais
            m.Backdrop(Mat.Stone, 46, 7, 46, 25, 84, 25, 84, 7);

            var chandelier = m.Hang("chandelier", 62, 25, 9);
            m.Target("med_knight", 62, 7).Bark("Who ordered the draught?");
            m.Guard("med_guard", 76, 8.5f);
            m.Civilian("med_monk", 80, 8.5f).Sit();

            // A second, optional toy: a keg under the high table.
            m.Prop("powder_keg", 74, 8.5f);
            m.Box(Mat.Wood, 68, 7, 5, 0.3f).Static().Hp(20).Flammable(); // bench
            m.Prop("torch", 46.6f, 15);
            m.Prop("torch", 83.4f, 15);
            m.Prop("glass_pane", 45, 20);

            m.Focus(36, 20);
            m.Coins(50, 16, 58, 18, 3);
            m.Relic(82, 22);

            m.Decor("stained_glass", 78, 14, 1f, -2).Decor("banner", 54, 19, 1f, -1).Decor("banner", 70, 19, 1f, -1).Decor("throne", 81, 8.5f, 0.9f, -1)
             .Decor("oak_tree", 22, 6, 1.1f, -2).Decor("shield_wall", 58, 14, 1f, -2).Decor("bush", 32, 6);
            m.Wildlife("crow", 60, 28, 3).Wildlife("rabbit", 24, 6, 1);

            m.Optional(OptKind.EnvironmentKills, 1).Optional(OptKind.NoCivilianHarm);
            return m.Build();
        }
    }
}
