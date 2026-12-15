using System;
using System.Collections.Generic;

namespace ArrowDynamics.Core
{
    public static class Geometry
    {
        public static float SignedArea(V2[] poly)
        {
            float a = 0f;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
                a += (poly[j].x * poly[i].y) - (poly[i].x * poly[j].y);
            return a * 0.5f;
        }

        public static bool PointInPoly(V2 p, V2[] poly)
        {
            bool inside = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            {
                if ((poly[i].y > p.y) != (poly[j].y > p.y) &&
                    p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x)
                    inside = !inside;
            }
            return inside;
        }

        /// <summary>
        /// Intersection of segment a→b with segment c→d. <paramref name="t"/> is the fraction along a→b.
        /// </summary>
        public static bool SegSeg(V2 a, V2 b, V2 c, V2 d, out float t)
        {
            t = 0f;
            V2 r = b - a, s = d - c;
            float den = V2.Cross(r, s);
            if (Math.Abs(den) < 1e-9f) return false;
            float u = V2.Cross(c - a, r) / den;
            t = V2.Cross(c - a, s) / den;
            return t >= 0f && t <= 1f && u >= 0f && u <= 1f;
        }

        /// <summary>Strict crossing test that ignores shared endpoints; used for simplicity checks.</summary>
        private static bool ProperCross(V2 a, V2 b, V2 c, V2 d)
        {
            float d1 = V2.Cross(b - a, c - a), d2 = V2.Cross(b - a, d - a);
            float d3 = V2.Cross(d - c, a - c), d4 = V2.Cross(d - c, b - c);
            return ((d1 > 1e-6f && d2 < -1e-6f) || (d1 < -1e-6f && d2 > 1e-6f)) &&
                   ((d3 > 1e-6f && d4 < -1e-6f) || (d3 < -1e-6f && d4 > 1e-6f));
        }

        public static bool IsSimple(V2[] poly)
        {
            int n = poly.Length;
            for (int i = 0; i < n; i++)
            {
                V2 a = poly[i], b = poly[(i + 1) % n];
                for (int j = i + 2; j < n; j++)
                {
                    if (i == 0 && j == n - 1) continue;
                    if (ProperCross(a, b, poly[j], poly[(j + 1) % n])) return false;
                }
            }
            return true;
        }

        /// <summary>First hit of segment a→b against a polygon's edges, as a fraction along a→b.</summary>
        public static bool SegPoly(V2 a, V2 b, V2[] poly, out float t, out V2 normal)
        {
            t = float.MaxValue;
            normal = V2.Up;
            bool hit = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            {
                if (SegSeg(a, b, poly[j], poly[i], out float tt) && tt < t)
                {
                    t = tt;
                    V2 e = (poly[i] - poly[j]).Normalized;
                    normal = e.Perp;
                    if (V2.Dot(normal, b - a) > 0f) normal = -normal;
                    hit = true;
                }
            }
            return hit;
        }

        public static float DistToSegment(V2 p, V2 a, V2 b)
        {
            V2 ab = b - a;
            float len2 = ab.SqrLength;
            if (len2 < 1e-9f) return V2.Distance(p, a);
            float t = MathX.Clamp01(V2.Dot(p - a, ab) / len2);
            return V2.Distance(p, a + ab * t);
        }

        /// <summary>World-space corners of a piece's collision outline (circles become octagons).</summary>
        public static V2[] Outline(PieceDef p)
        {
            V2[] local;
            if (p.shape == Shape.Circle)
            {
                local = new V2[8];
                for (int i = 0; i < 8; i++) local[i] = V2.FromAngle(i * 45f, p.radius);
            }
            else if (p.shape == Shape.Poly && p.pts != null)
            {
                local = p.pts;
            }
            else
            {
                float hx = p.size.x * 0.5f, hy = p.size.y * 0.5f;
                local = new[] { new V2(-hx, -hy), new V2(-hx, hy), new V2(hx, hy), new V2(hx, -hy) };
            }
            var world = new V2[local.Length];
            for (int i = 0; i < local.Length; i++) world[i] = p.pos + local[i].Rotated(p.rot);
            return world;
        }

        public static void Bounds(V2[] pts, out V2 min, out V2 max)
        {
            min = new V2(float.MaxValue, float.MaxValue);
            max = new V2(float.MinValue, float.MinValue);
            for (int i = 0; i < pts.Length; i++)
            {
                if (pts[i].x < min.x) min.x = pts[i].x;
                if (pts[i].y < min.y) min.y = pts[i].y;
                if (pts[i].x > max.x) max.x = pts[i].x;
                if (pts[i].y > max.y) max.y = pts[i].y;
            }
        }
    }

    /// <summary>Ear-clipping triangulation for simple polygons (terrain meshes).</summary>
    public static class Triangulator
    {
        /// <summary>Returns triangle indices into <paramref name="poly"/>, wound clockwise (Unity front faces).</summary>
        public static int[] Triangulate(V2[] poly)
        {
            int n = poly.Length;
            var result = new List<int>(Math.Max(0, (n - 2) * 3));
            if (n < 3) return result.ToArray();

            var idx = new List<int>(n);
            bool ccw = Geometry.SignedArea(poly) > 0f;
            if (ccw) for (int i = 0; i < n; i++) idx.Add(i);
            else for (int i = n - 1; i >= 0; i--) idx.Add(i);
            // idx is now counter-clockwise.

            int guard = n * n + 16;
            while (idx.Count > 3 && guard-- > 0)
            {
                bool clipped = false;
                for (int i = 0; i < idx.Count; i++)
                {
                    int ia = idx[(i + idx.Count - 1) % idx.Count], ib = idx[i], ic = idx[(i + 1) % idx.Count];
                    V2 a = poly[ia], b = poly[ib], c = poly[ic];
                    if (V2.Cross(b - a, c - b) <= 1e-7f) continue; // reflex or degenerate
                    bool contains = false;
                    for (int k = 0; k < idx.Count && !contains; k++)
                    {
                        int ip = idx[k];
                        if (ip == ia || ip == ib || ip == ic) continue;
                        contains = InTriangle(poly[ip], a, b, c);
                    }
                    if (contains) continue;
                    result.Add(ia); result.Add(ic); result.Add(ib); // clockwise
                    idx.RemoveAt(i);
                    clipped = true;
                    break;
                }
                if (!clipped)
                {
                    // Numerically stuck (collinear run): drop the flattest vertex and carry on.
                    int flat = 0; float best = float.MaxValue;
                    for (int i = 0; i < idx.Count; i++)
                    {
                        V2 a = poly[idx[(i + idx.Count - 1) % idx.Count]], b = poly[idx[i]], c = poly[idx[(i + 1) % idx.Count]];
                        float cr = Math.Abs(V2.Cross(b - a, c - b));
                        if (cr < best) { best = cr; flat = i; }
                    }
                    idx.RemoveAt(flat);
                }
            }
            if (idx.Count == 3) { result.Add(idx[0]); result.Add(idx[2]); result.Add(idx[1]); }
            return result.ToArray();
        }

        private static bool InTriangle(V2 p, V2 a, V2 b, V2 c)
        {
            float d1 = V2.Cross(b - a, p - a), d2 = V2.Cross(c - b, p - b), d3 = V2.Cross(a - c, p - c);
            bool neg = d1 < -1e-7f || d2 < -1e-7f || d3 < -1e-7f;
            bool pos = d1 > 1e-7f || d2 > 1e-7f || d3 > 1e-7f;
            return !(neg && pos);
        }
    }
}
