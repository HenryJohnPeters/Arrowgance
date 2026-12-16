using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Small helpers shared by the Roman missions. Nothing here adds mechanics: it only wraps
    /// builder calls the era repeats (wedged columns, lintels, loose bronzes, sluices, masts).
    /// </summary>
    internal static class RomanKit
    {
        /// <summary>
        /// Hit points for anything meant to go to ONE standard arrow at base stats. A base arrow
        /// does 12 × speed/30 damage (13.6 at full draw, about 8 once it has slowed to 20 m/s), so
        /// catalogue beams (30), sluice gates (30) and column drums (60) need help.
        /// </summary>
        public const float Brittle = 8f;

        /// <summary>Height of the split plinth a wedged column stands on.</summary>
        public const float Plinth = 1f;

        /// <summary>Height of a wedged column of <paramref name="drums"/> drums, plinth and capital included.</summary>
        public static float ColumnHeight(int drums) => Plinth + drums * 1.6f + 0.5f;

        /// <summary>
        /// A classical column standing on a split plinth: a sound sliver of stone on one side and a
        /// brittle timber wedge on the other (<paramref name="side"/> -1 = wedge on the left, +1 = on
        /// the right). Break or burn the wedge and the bottom drum has nothing under most of it, so
        /// the whole column topples TOWARDS the wedge side. This is the era's "knock out the bottom
        /// drum" made dependable: a drum that is simply destroyed lets the rest drop straight down
        /// and stay standing; a column robbed of its wedge cannot. Returns the top of the capital.
        /// </summary>
        public static float WedgedColumn(MissionBuilder m, float x, float baseY, int drums, int side, out PieceRef wedge)
        {
            float s = side < 0 ? -1f : 1f;
            // Sound stone under the far 0.4 m of the drum; the wedge under the near 0.7 m.
            m.Block(Mat.Stone, x - s * 0.55f, baseY, x - s * 0.15f, baseY + Plinth);
            wedge = m.Box(Mat.Wood, x + s * 0.2f, baseY, 0.7f, Plinth).Static().Hp(Brittle).Flammable();
            var segs = m.Stack("column_seg", x, baseY + Plinth, drums);
            return m.Prop("column_cap", x, segs[drums - 1].Top).Top;
        }

        public static float WedgedColumn(MissionBuilder m, float x, float baseY, int drums, int side)
            => WedgedColumn(m, x, baseY, drums, side, out _);

        /// <summary>A stone architrave spanning x0..x1 with its underside at <paramref name="y"/>. Heavy.</summary>
        public static PieceRef Lintel(MissionBuilder m, float x0, float x1, float y, float thickness = 0.6f)
            => m.Box(Mat.Stone, (x0 + x1) * 0.5f, y, x1 - x0, thickness).Heavy().Unbreakable();

        /// <summary>
        /// A bronze statue: the catalogue statue without Fragile, so it survives being dropped and
        /// lands as one heavy piece instead of shattering on the way.
        /// </summary>
        public static PieceRef Bronze(MissionBuilder m, float x, float baseY)
            => m.Prop("statue", x, baseY).Unflag(PieceFlags.Fragile).Unbreakable();

        /// <summary>
        /// A bronze perched half off a ledge whose free edge is at <paramref name="edgeX"/>. It is
        /// Precarious: static until an arrow strikes it or a blast shakes it, then it tips off the
        /// edge (<paramref name="side"/> -1 = falls to the left of the edge, +1 = to the right).
        /// </summary>
        public static PieceRef LooseBronze(MissionBuilder m, float edgeX, float ledgeY, int side)
            => Bronze(m, edgeX + (side < 0 ? -0.25f : 0.25f), ledgeY).Precarious();

        /// <summary>A catalogue beam that one arrow will knock out.</summary>
        public static PieceRef RottenBeam(MissionBuilder m, float x, float baseY)
            => m.Prop("beam", x, baseY).Hp(Brittle);

        /// <summary>
        /// A static timber bracket, shelf or chock that goes to one arrow (or any flame). Whatever
        /// rests on it falls when it does.
        /// </summary>
        public static PieceRef Chock(MissionBuilder m, float x, float baseY, float w, float h)
            => m.Box(Mat.Wood, x, baseY, w, h).Static().Hp(Brittle).Flammable();

        /// <summary>
        /// An aqueduct sluice: the catalogue gate, made brittle, with a strike-plate (a Button) on its
        /// face. Hitting the plate breaks the gate and turns on the water zone behind it. Returns the
        /// button so further consequences can be chained on.
        /// </summary>
        public static SwitchRef Sluice(MissionBuilder m, float x, float baseY, ZoneRef water, float plateDx = -0.45f)
        {
            var gate = m.Prop("sluice_gate", x, baseY).Hp(Brittle);
            return m.Button(x + plateDx, baseY + 1.2f).Does(gate, Verb.Break).Does(water, Verb.Enable);
        }

        /// <summary>
        /// Builders' staging: pairs of upright beams carrying scaffold boards, like the stock
        /// Scaffold() but with the uprights set 0.25 m in from the board ends (the stock one puts
        /// their edge exactly on the validator's support probe, which then warns on a rounding error)
        /// and, if <paramref name="rotten"/>, uprights that go to a single arrow. Returns the
        /// walkable y of each floor.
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
                m.Box(Mat.Wood, x, y, width, 0.3f).Skin("scaffold").Flammable();
                y += 0.3f;
                tops[f] = y;
            }
            return tops;
        }

        /// <summary>A velarium mast or yard: a long heavy timber, dynamic, for hanging on ropes.</summary>
        public static PieceRef Mast(MissionBuilder m, float x, float baseY, float length, float thickness = 0.5f)
            => m.Box(Mat.Wood, x, baseY, length, thickness).Heavy().Unbreakable().Density(3f);
    }
}
