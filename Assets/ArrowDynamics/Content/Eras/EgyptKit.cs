using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Small helpers shared by the Pyramid Schemes missions. Nothing here adds mechanics: it wraps
    /// builder calls the era repeats (brittle chocks, rotten staging, loose stonework, dyke sluices,
    /// timber cranes). Kept separate from RomanKit so the level tool can build this era on its own.
    /// </summary>
    internal static class EgyptKit
    {
        /// <summary>
        /// Hit points for anything meant to go to ONE standard arrow at base stats. A base arrow does
        /// 14 × speed/28 (about 17 at full draw, about 9 once it has slowed to 18 m/s).
        /// </summary>
        public const float Brittle = 8f;

        /// <summary>
        /// A static timber chock, bracket or prop that goes to one arrow (or any flame). Whatever rests
        /// on it falls when it does.
        /// </summary>
        public static PieceRef Chock(MissionBuilder m, float x, float baseY, float w, float h)
            => m.Box(Mat.Wood, x, baseY, w, h).Static().Hp(Brittle).Flammable();

        /// <summary>
        /// Builders' staging: pairs of upright beams carrying scaffold boards, the uprights set 0.25 m in
        /// from the board ends. If <paramref name="rotten"/>, the uprights go to a single arrow. Returns
        /// the walkable y of each floor.
        /// </summary>
        public static float[] Staging(MissionBuilder m, float x, float baseY, float width, int floors, bool rotten = false)
        {
            var tops = new float[floors];
            float y = baseY;
            for (int f = 0; f < floors; f++)
            {
                var a = m.Prop("beam", x - width * 0.5f + 0.25f, y);
                var b = m.Prop("beam", x + width * 0.5f - 0.25f, y);
                if (rotten) { a.Hp(Brittle); b.Hp(Brittle); }
                y += 3f;
                m.Box(Mat.Wood, x, y, width, 0.3f).Flammable();
                y += 0.3f;
                tops[f] = y;
            }
            return tops;
        }

        /// <summary>
        /// A tall stone piece (obelisk, statue, colossal head) set on a ledge whose free edge is at
        /// <paramref name="edgeX"/>, its middle <paramref name="overhang"/> metres past the edge
        /// (<paramref name="side"/> -1 = past the edge to the left, +1 = to the right). It is
        /// Precarious: static until an arrow strikes it or a blast shakes it, then it topples off
        /// the edge that way.
        /// </summary>
        public static PieceRef Loose(MissionBuilder m, string skin, float edgeX, float ledgeY, int side, float overhang = 0.3f)
            => m.Prop(skin, edgeX + (side < 0 ? -overhang : overhang), ledgeY).Precarious();

        /// <summary>
        /// A sluice board in an earth dyke, made brittle, with a strike-plate (a Button) on its face.
        /// Hitting the plate breaks the board and turns on the water zone behind it. Returns the
        /// button so further consequences can be chained on.
        /// </summary>
        public static SwitchRef Sluice(MissionBuilder m, float x, float baseY, ZoneRef water, float plateDx = -0.4f)
        {
            var gate = m.Prop("dyke_sluice", x, baseY).Hp(Brittle);
            return m.Button(x + plateDx, baseY + 1.2f).Does(gate, Verb.Break).Does(water, Verb.Enable);
        }

        /// <summary>
        /// A timber builders' crane: a post painted behind the play plane at <paramref name="postX"/>
        /// and a solid jib from the post to <paramref name="jibX"/>, its underside at
        /// <paramref name="y"/>. Hang things from the jib with Hang/HangBox.
        /// </summary>
        public static void Crane(MissionBuilder m, float postX, float jibX, float groundY, float y)
        {
            m.Backdrop(Mat.Wood, postX - 0.3f, groundY, postX - 0.3f, y + 0.5f, postX + 0.3f, y + 0.5f, postX + 0.3f, groundY);
            m.Block(Mat.Wood, System.Math.Min(postX, jibX) - 0.3f, y, System.Math.Max(postX, jibX) + 0.3f, y + 0.5f);
        }

        /// <summary>A stone lintel or roof slab spanning x0..x1 with its underside at y. Heavy, unbreakable.</summary>
        public static PieceRef Lintel(MissionBuilder m, float x0, float x1, float y, float thickness = 0.6f)
            => m.Box(Mat.Stone, (x0 + x1) * 0.5f, y, x1 - x0, thickness).Heavy().Unbreakable();

        /// <summary>A bronze sun-mirror at (x, y) centre, tilted <paramref name="degrees"/> (45 = "\", -45 = "/").</summary>
        public static PieceRef Mirror(MissionBuilder m, float x, float centreY, float degrees)
            => m.Prop("bronze_mirror", x, centreY - 1.2f).Rot(degrees);
    }
}
