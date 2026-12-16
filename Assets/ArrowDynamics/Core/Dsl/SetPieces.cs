using System;
using System.Collections.Generic;

namespace ArrowDynamics.Core
{
    /// <summary>
    /// Composite contraptions built from primitives. They exist so levels read as intent
    /// ("hang a piano here") and so the fiddly joint geometry is written, and fixed, once.
    /// </summary>
    public sealed partial class MissionBuilder
    {
        /// <summary>
        /// Suspends a catalogue prop from a fixed point by a single rope. The prop's top sits
        /// <paramref name="drop"/> metres below (x, anchorY). Cut the rope (returned as .rope) to drop it.
        /// </summary>
        public PieceRef Hang(string skin, float x, float anchorY, float drop)
        {
            var info = PropCatalog.Get(skin);
            if (info == null) throw new ArgumentException("Unknown prop skin '" + skin + "'.");
            float h = info.shape == Shape.Circle ? info.radius * 2f : info.size.y;
            var p = Prop(skin, x, anchorY - drop - h).Dynamic();
            p.rope = Rope(x, anchorY, p);
            return p;
        }

        /// <summary>
        /// Suspends a wide prop from two ropes so it hangs level. Cutting one swings it; cutting
        /// both drops it. Returns the piece; the two rope handles come back through the out params.
        /// </summary>
        public PieceRef Hang2(string skin, float x, float anchorY, float drop, out RopeRef left, out RopeRef right)
        {
            var info = PropCatalog.Get(skin);
            if (info == null) throw new ArgumentException("Unknown prop skin '" + skin + "'.");
            var p = Prop(skin, x, anchorY - drop - info.size.y).Dynamic();
            float inset = info.size.x * 0.4f;
            left = Rope(null, x - inset, anchorY, p, x - inset, p.Top);
            right = Rope(null, x + inset, anchorY, p, x + inset, p.Top);
            p.rope = left;
            return p;
        }

        /// <summary>Suspends a plain box by one rope.</summary>
        public PieceRef HangBox(Mat mat, float x, float anchorY, float drop, float w, float h)
        {
            var p = Box(mat, x, anchorY - drop - h, w, h);
            p.rope = Rope(x, anchorY, p);
            return p;
        }

        /// <summary>A vertical stack of identical props. Returns them bottom to top.</summary>
        public PieceRef[] Stack(string skin, float x, float baseY, int count)
        {
            var list = new PieceRef[count];
            float y = baseY;
            for (int i = 0; i < count; i++)
            {
                list[i] = Prop(skin, x, y);
                y = list[i].Top;
            }
            return list;
        }

        /// <summary>A pyramid of props, <paramref name="baseCount"/> wide at the bottom.</summary>
        public List<PieceRef> Pyramid(string skin, float x, float baseY, int baseCount)
        {
            var info = PropCatalog.Get(skin);
            if (info == null) throw new ArgumentException("Unknown prop skin '" + skin + "'.");
            var list = new List<PieceRef>();
            float w = info.size.x + 0.04f, y = baseY;
            for (int row = baseCount; row >= 1; row--)
            {
                float start = x - (row - 1) * w * 0.5f;
                PieceRef last = null;
                for (int i = 0; i < row; i++) { last = Prop(skin, start + i * w, y); list.Add(last); }
                y = last.Top;
            }
            return list;
        }

        /// <summary>
        /// A classical column: <paramref name="drums"/> column_seg pieces topped with a column_cap.
        /// Knock out the bottom drum and the rest comes down. Returns the top y.
        /// </summary>
        public float Column(float x, float baseY, int drums)
        {
            var segs = Stack("column_seg", x, baseY, drums);
            return Prop("column_cap", x, segs[drums - 1].Top).Top;
        }

        /// <summary>
        /// Collapsible timber scaffold: pairs of upright beams carrying plank floors. Shoot or burn
        /// the uprights and everything above comes down. Returns the walkable y of each floor.
        /// </summary>
        public float[] Scaffold(float x, float baseY, float width, int floors, string beamSkin = "beam", Mat deckMat = Mat.Wood)
        {
            var tops = new float[floors];
            float y = baseY;
            float beamH = PropCatalog.Get(beamSkin).size.y;
            for (int f = 0; f < floors; f++)
            {
                Prop(beamSkin, x - width * 0.5f + 0.3f, y);
                Prop(beamSkin, x + width * 0.5f - 0.3f, y);
                y += beamH;
                var deck = Box(deckMat, x, y, width, 0.3f);
                if (deckMat == Mat.Wood) deck.Flammable();
                y += 0.3f;
                tops[f] = y;
            }
            return tops;
        }

        /// <summary>
        /// Rope bridge of latched planks between two fixed points at height y. Each end hangs from
        /// a rope; cut either and the deck swings down. Returns the end ropes.
        /// </summary>
        public RopeRef[] RopeBridge(float x0, float x1, float y, int planks = 5)
        {
            float l = Math.Min(x0, x1), r = Math.Max(x0, x1);
            float gap = 0.25f;
            float w = (r - l - gap * 2f) / planks;
            PieceRef prev = null, first = null;
            for (int i = 0; i < planks; i++)
            {
                float cx = l + gap + w * (i + 0.5f);
                var p = Box(Mat.Wood, cx, y - 0.25f, w - 0.06f, 0.25f).Flammable().Hp(18);
                // Latched: a straight chain of free hinges cannot carry its own weight and would sag
                // metres the moment anything woke it. Latched, the deck is rigid until a plank breaks
                // or burns (its joints go with it) or an end rope is cut and it swings down whole.
                if (prev != null) Hinge(prev, p, cx - w * 0.5f, y - 0.125f).Latched();
                else first = p;
                prev = p;
            }
            var a = Rope(null, l, y, first, first.Left + 0.1f, y - 0.05f);
            var b = Rope(null, r, y, prev, prev.Right - 0.1f, y - 0.05f);
            return new[] { a, b };
        }

        /// <summary>
        /// Drawbridge deck hinged at (hingeX, y) and extending <paramref name="length"/> to the right
        /// (negative length = to the left), held level by a chain to (chainX, chainY). Cut the chain
        /// to drop it. Returns the deck; .rope is the chain.
        /// </summary>
        public PieceRef Drawbridge(float hingeX, float y, float length, float chainX, float chainY)
        {
            float cx = hingeX + length * 0.5f;
            var deck = Box(Mat.Wood, cx, y - 0.5f, Math.Abs(length), 0.5f).Skin("drawbridge").Unbreakable().Density(2f);
            Hinge(deck, hingeX, y - 0.25f).Limits(-88f, 88f);
            deck.rope = Rope(null, chainX, chainY, deck, hingeX + length * 0.92f, y).Chain();
            return deck;
        }

        /// <summary>
        /// Trapdoor spanning x0..x1 at height y, hinged on the left and latched shut. Send its
        /// hinge (returned) a Release to drop whoever is standing on it.
        /// </summary>
        public HingeRef Trapdoor(float x0, float x1, float y, Mat mat = Mat.Wood)
        {
            float l = Math.Min(x0, x1), r = Math.Max(x0, x1);
            var door = Box(mat, (l + r) * 0.5f, y - 0.3f, r - l - 0.1f, 0.3f).Unbreakable();
            return Hinge(door, l + 0.1f, y - 0.15f).Limits(-95f, 95f).Latched();
        }

        /// <summary>A plank balanced on a pivot. Drop something on one end to launch the other.</summary>
        public PieceRef Seesaw(float x, float baseY, float length = 6f)
        {
            Block(Mat.Stone, x - 0.3f, baseY, x + 0.3f, baseY + 0.8f);
            var plank = Box(Mat.Wood, x, baseY + 0.8f, length, 0.3f).Unbreakable().Density(1.2f);
            Hinge(plank, x, baseY + 0.95f).Limits(-28f, 28f);
            return plank;
        }

        /// <summary>
        /// A loaded catapult facing right (or left). The arm is latched; Release the returned hinge
        /// (wire it to a lever) and the counterweight flings the payload. The payload is returned
        /// through <paramref name="payload"/> so it can be swapped or flagged.
        /// </summary>
        public HingeRef Catapult(float x, float baseY, bool facingRight, out PieceRef payload)
        {
            float dir = facingRight ? 1f : -1f;
            // Frame.
            Block(Mat.Wood, x - 0.25f, baseY, x + 0.25f, baseY + 2.2f);
            // Arm: long end carries the payload behind the pivot, short end carries the weight in front.
            var arm = Box(Mat.Wood, x - dir * 1.2f, baseY + 2.2f, 5f, 0.4f).Skin("catapult_arm").Unbreakable().Density(1.2f);
            var hinge = Hinge(arm, x, baseY + 2.4f).Limits(-75f, 75f).Latched();
            var weight = Prop("weight", x + dir * 1.0f, baseY + 2.6f).Density(26f);
            Hinge(arm, weight, x + dir * 1.0f, baseY + 2.6f);
            payload = Prop("boulder", x - dir * 3.2f, baseY + 2.6f);
            return hinge;
        }

        /// <summary>
        /// A static multi-storey building shell from x0 to x1: outer walls, a floor slab per storey
        /// and a roof. Each storey gets a doorway (2.6 m tall) on the side facing the archer unless
        /// <paramref name="sealedFront"/> is set, in which case arrows must find a window. Returns
        /// the walkable y of each storey.
        /// </summary>
        public float[] Building(Mat mat, float x0, float x1, float baseY, int storeys, float storeyHeight = 4f, bool sealedFront = false, bool sealedBack = true)
        {
            float l = Math.Min(x0, x1), r = Math.Max(x0, x1);
            const float t = 0.6f;
            var floors = new float[storeys];
            for (int s = 0; s < storeys; s++)
            {
                float fy = baseY + s * storeyHeight;
                floors[s] = fy;
                float top = fy + storeyHeight;
                // Front (left) wall with doorway.
                if (sealedFront) Block(mat, l, fy, l + t, top);
                else Block(mat, l, fy + 2.6f, l + t, top);
                // Back (right) wall.
                if (sealedBack) Block(mat, r - t, fy, r, top);
                else Block(mat, r - t, fy + 2.6f, r, top);
                // Ceiling slab / next floor.
                Block(mat, l, top - 0.5f, r, top);
            }
            return floors;
        }

        /// <summary>
        /// A water tower: tank on four timber legs. Take out the legs and it comes down on
        /// whatever is underneath. Returns the tank.
        /// </summary>
        public PieceRef WaterTower(float x, float baseY)
        {
            Prop("beam", x - 1.2f, baseY);
            Prop("beam", x + 1.2f, baseY);
            var deck = Box(Mat.Wood, x, baseY + 3f, 3.4f, 0.3f).Flammable();
            return Prop("water_tank", x, deck.Top);
        }

        /// <summary>A row of hanging stalactites along a cave roof. Returns them left to right.</summary>
        public PieceRef[] Stalactites(float x0, float x1, float roofY, int count)
        {
            var list = new PieceRef[count];
            for (int i = 0; i < count; i++)
            {
                float t = count == 1 ? 0.5f : i / (float)(count - 1);
                list[i] = Prop("stalactite", x0 + (x1 - x0) * t, roofY - 2.2f);
            }
            return list;
        }

        /// <summary>
        /// A laser gate: a vertical beam between y0 and y1 at x, blinking unless wired to a switch.
        /// </summary>
        public ZoneRef LaserGate(float x, float y0, float y1, float on = 1.4f, float off = 1.2f, float phase = 0f)
        {
            return Laser(x - 0.2f, y0, x + 0.2f, y1).Blink(on, off, phase);
        }

        /// <summary>Flat ground across the whole level at height y. The quickest way to start.</summary>
        public MissionBuilder FlatGround(float y, Mat mat = Mat.Dirt)
        {
            return Ground(mat, -10f, y, def.size.x + 10f, y);
        }
    }
}
