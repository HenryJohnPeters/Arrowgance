using System;
using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Small helpers shared by the Wild West missions. Nothing here adds mechanics: it only wraps
    /// builder calls that the era repeats (pit props, water towers, rolling stock, carts on slopes).
    /// </summary>
    internal static class WestKit
    {
        /// <summary>
        /// Hit points for timber that is meant to go to ONE standard arrow at base stats. A base
        /// arrow does 12 × speed/30 damage: about 13.6 at full draw, 8 once it has slowed to 20 m/s
        /// and never less than 5.4. Catalogue pit props (22) and beams (30) would need two or three
        /// hits, so anything a mission calls "shoot it out" is set to this instead.
        /// </summary>
        public const float Brittle = 5f;

        /// <summary>A pit prop that one arrow will knock out.</summary>
        public static PieceRef PitProp(MissionBuilder m, float x, float baseY)
            => m.Prop("mine_support", x, baseY).Hp(Brittle);

        /// <summary>
        /// A rock slab resting on two brittle pit props that stand at <paramref name="propY"/>.
        /// Shoot either prop and the slab comes down. Returns the slab.
        /// </summary>
        public static PieceRef PropSlab(MissionBuilder m, float x, float propY, float width, float thickness = 1.2f)
        {
            PitProp(m, x - width * 0.5f + 0.4f, propY);
            PitProp(m, x + width * 0.5f - 0.4f, propY);
            return m.Box(Mat.Stone, x, propY + 3f, width, thickness).Heavy();
        }

        /// <summary>A long pit prop (5.5 m) for high galleries: still one arrow's work.</summary>
        public static PieceRef TallProp(MissionBuilder m, float x, float baseY)
            => m.Box(Mat.Wood, x, baseY, 0.5f, 5.5f).Skin("mine_support").Hp(Brittle).Flammable();

        /// <summary>
        /// A derelict timber frame (the stock Scaffold) with every upright rotten enough to go to one
        /// arrow. Returns the walkable y of each floor.
        /// </summary>
        public static float[] Rotten(MissionBuilder m, float x, float baseY, float width, int floors)
        {
            int first = m.def.pieces.Count;
            var tops = m.Scaffold(x, baseY, width, floors);
            for (int i = first; i < m.def.pieces.Count; i++)
                if (m.def.pieces[i].skin == "beam") m.def.pieces[i].hp = Brittle;
            return tops;
        }

        /// <summary>The stock water tower with its two legs weakened so one arrow takes a leg out.</summary>
        public static PieceRef Tower(MissionBuilder m, float x, float baseY)
        {
            int first = m.def.pieces.Count;
            var tank = m.WaterTower(x, baseY);
            for (int i = first; i < m.def.pieces.Count; i++)
                if (m.def.pieces[i].skin == "beam") m.def.pieces[i].hp = Brittle;
            return tank;
        }

        /// <summary>A railway carriage standing on rails at <paramref name="railY"/>.</summary>
        public static PieceRef Car(MissionBuilder m, float x, float railY) => m.Prop("train_car", x, railY);

        /// <summary>A low flat wagon (8 × 1 m, with end stakes) for carrying cargo in the open.</summary>
        public static PieceRef Flatcar(MissionBuilder m, float x, float railY)
        {
            var deck = m.Box(Mat.Wood, x, railY, 8f, 1f).Unbreakable().Kinematic();
            // End stakes keep the cargo aboard when the train pulls away or brakes.
            m.Box(Mat.Wood, x - 3.85f, railY + 1f, 0.3f, 0.6f).Static().Unbreakable().On(deck);
            m.Box(Mat.Wood, x + 3.85f, railY + 1f, 0.3f, 0.6f).Static().Unbreakable().On(deck);
            return deck;
        }

        /// <summary>Sends a rake of cars the same distance along the rails so they stay coupled.</summary>
        public static void Roll(float speed, LoopMode mode, float dx, params PieceRef[] cars)
        {
            foreach (var c in cars) c.Path(speed, mode, c.X + dx, c.Y);
        }

        /// <summary>
        /// An ore cart parked on a slope and held by a rope to an anchor uphill. (x, surfaceY) is the
        /// point on the slope under the middle of the cart; slopeDeg is the slope's angle (negative
        /// when it runs downhill to the right). Cut the rope and it rolls.
        /// </summary>
        public static PieceRef CartOnSlope(MissionBuilder m, float x, float surfaceY, float slopeDeg, float anchorX, float anchorY)
        {
            var cart = m.Prop("mine_cart", x, surfaceY).Rot(slopeDeg);
            float r = slopeDeg * (float)Math.PI / 180f;
            float lift = cart.def.size.y * 0.5f + 0.08f;
            cart.def.pos = new V2(x - (float)Math.Sin(r) * lift, surfaceY + (float)Math.Cos(r) * lift);
            cart.rope = m.Rope(null, anchorX, anchorY, cart, cart.X, cart.Y);
            return cart;
        }

        /// <summary>A loose rock lodged in a cliff face: hangs there until an arrow or a blast frees it.</summary>
        public static PieceRef LooseRock(MissionBuilder m, float x, float baseY, bool large = false)
            => m.Prop(large ? "boulder_large" : "boulder", x, baseY).Precarious();
    }
}
