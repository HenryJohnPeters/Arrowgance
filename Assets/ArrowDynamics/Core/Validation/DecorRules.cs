using System;
using System.Collections.Generic;

namespace ArrowDynamics.Core
{
    /// <summary>
    /// Where scenery may sit. Shared by the validator (which reports breaches) and by
    /// <see cref="Settle"/>, which runs when a mission is built and snaps decor into place the way
    /// a level editor's "drop to surface" would: free-standing pieces come to rest on whatever is
    /// below them, buried ones are lifted out, wall-mounted ones move to the nearest wall, and
    /// anything with nowhere sensible to go is removed.
    /// </summary>
    public static class DecorRules
    {
        /// <summary>Flat against a wall: needs a wall, backdrop or fixed structure behind it.</summary>
        public static readonly string[] WallMounted =
        {
            "banner", "laurel_banner", "castle_window", "stained_glass", "shield_wall", "cave_painting", "mosaic",
            "wanted_poster", "light_strip", "monitor_wall", "hieroglyphs", "sun_banner",
        };

        /// <summary>Hung from above: fine under a ceiling, beam or ledge as well as on a wall.</summary>
        private static readonly string[] MayHang = { "banner", "laurel_banner", "light_strip", "monitor_wall", "sun_banner" };

        /// <summary>Projections: drawn floating, so they need no footing.</summary>
        private static readonly string[] Floating = { "warning_holo" };

        public enum Problem { None, OpenAir, NoFooting, Buried }

        private sealed class Scene
        {
            public readonly List<V2[]> solids = new List<V2[]>();
            public readonly List<Mat> solidMats = new List<Mat>();
            public readonly List<V2[]> backdrops = new List<V2[]>();
            public readonly List<(V2 min, V2 max, bool fixedBody)> pieces = new List<(V2, V2, bool)>();

            public Scene(MissionDef m)
            {
                foreach (var t in m.terrain)
                {
                    if (t.pts == null || t.pts.Length < 3) continue;
                    (t.backdrop ? backdrops : solids).Add(t.pts);
                    if (!t.backdrop) solidMats.Add(t.mat);
                }
                foreach (var p in m.pieces)
                {
                    if (p.Has(PieceFlags.Ghost)) continue;
                    Geometry.Bounds(Geometry.Outline(p), out var mn, out var mx);
                    pieces.Add((mn, mx, p.body != BodyKind.Dynamic));
                }
            }

            public bool Solid(V2 p)
            {
                for (int i = 0; i < solids.Count; i++) if (Geometry.PointInPoly(p, solids[i])) return true;
                return false;
            }

            /// <summary>Inside the earth itself (as opposed to built walls and rock faces).</summary>
            public bool InEarth(V2 p)
            {
                for (int i = 0; i < solids.Count; i++) if (solidMats[i] == Mat.Dirt && Geometry.PointInPoly(p, solids[i])) return true;
                return false;
            }

            /// <summary>Something a picture could hang on: terrain, a backdrop, or a fixed piece.</summary>
            public bool Behind(V2 p)
            {
                if (Solid(p)) return true;
                for (int i = 0; i < backdrops.Count; i++) if (Geometry.PointInPoly(p, backdrops[i])) return true;
                foreach (var (mn, mx, fixedBody) in pieces)
                    if (fixedBody && p.x >= mn.x && p.x <= mx.x && p.y >= mn.y && p.y <= mx.y) return true;
                return false;
            }

            /// <summary>Highest walkable surface at or below <paramref name="y"/> in column x, within <paramref name="depth"/>.</summary>
            public float? SurfaceBelow(float x, float y, float depth)
            {
                float? best = null;
                // Terrain: walk down to the first solid point, then refine to its top edge.
                for (float d = 0f; d <= depth; d += 0.1f)
                {
                    if (!Solid(new V2(x, y - d))) continue;
                    float lo = y - d, hi = y - d + 0.1f;
                    for (int i = 0; i < 8; i++) { float mid = (lo + hi) * 0.5f; if (Solid(new V2(x, mid))) lo = mid; else hi = mid; }
                    best = lo;
                    break;
                }
                foreach (var (mn, mx, _) in pieces)
                    if (x >= mn.x && x <= mx.x && mx.y <= y + 0.05f && mx.y >= y - depth && (best == null || mx.y > best.Value)) best = mx.y;
                return best;
            }
        }

        private static bool Is(string skin, string[] list) => Array.IndexOf(list, skin) >= 0;

        private static void Extents(DecorDef d, out float hw, out float hh)
        {
            var info = PropCatalog.GetDecor(d.skin);
            hw = (info != null ? info.size.x : 1f) * d.scale * 0.5f;
            hh = (info != null ? info.size.y : 1f) * d.scale * 0.5f;
        }

        private static Problem Check(Scene s, DecorDef d)
        {
            Extents(d, out float hw, out float hh);
            if (Is(d.skin, Floating) || Math.Abs(d.rot) > 20f) return Problem.None;
            if (Is(d.skin, WallMounted))
            {
                int behind = 0;
                foreach (var f in Probes) if (s.Behind(d.pos + new V2(f.x * hw, f.y * hh))) behind++;
                if (s.InEarth(d.pos)) return Problem.OpenAir;
                // On a rock or wall face it must be drawn in front of the terrain, not on the far layer behind it.
                if (d.layer <= -2 && s.Solid(d.pos)) return Problem.OpenAir;
                if (behind == Probes.Length) return Problem.None;
                if (Is(d.skin, MayHang))
                    for (float dy = 0f; dy <= 0.5f; dy += 0.1f)
                        if (s.Behind(new V2(d.pos.x, d.pos.y + hh + dy))) return Problem.None;
                return Problem.OpenAir;
            }
            float baseY = d.pos.y - hh;
            float? best = null;
            foreach (float fx in new[] { -0.3f, 0f, 0.3f })
            {
                var sy = s.SurfaceBelow(d.pos.x + fx * hw * 2f, baseY + 0.3f, 0.9f);
                if (sy != null && (best == null || sy.Value > best.Value)) best = sy;
            }
            if (best == null) return Problem.NoFooting;
            // Free-standing scenery may sink a little into the ground (grass covers it) but not vanish into it.
            if (d.layer > -2 && s.Solid(new V2(d.pos.x, baseY + Math.Min(hh, 0.9f)))) return Problem.Buried;
            return Problem.None;
        }

        private static readonly V2[] Probes = { new V2(0f, 0f), new V2(-0.6f, -0.6f), new V2(0.6f, -0.6f), new V2(-0.6f, 0.6f), new V2(0.6f, 0.6f) };

        /// <summary>Reports every piece of scenery that floats, hangs in open air or is buried.</summary>
        public static List<string> Problems(MissionDef m)
        {
            var s = new Scene(m);
            var list = new List<string>();
            foreach (var d in m.decor)
            {
                if (PropCatalog.GetDecor(d.skin) == null) continue;
                Extents(d, out _, out float hh);
                string at = "Decor '" + d.skin + "' at (" + d.pos.x.ToString("0.#") + ", " + (d.pos.y - hh).ToString("0.#") + ")";
                switch (Check(s, d))
                {
                    case Problem.OpenAir: list.Add(at + " is wall-mounted but hangs in open air."); break;
                    case Problem.NoFooting: list.Add(at + " stands on nothing."); break;
                    case Problem.Buried: list.Add(at + " is buried in terrain."); break;
                }
            }
            return list;
        }

        /// <summary>Result of settling one mission, for tooling.</summary>
        public struct SettleReport { public int dropped, lifted, moved, removed; }

        /// <summary>Snaps every misplaced piece of scenery into a sensible place (see class summary).</summary>
        public static SettleReport Settle(MissionDef m)
        {
            var rep = new SettleReport();
            var s = new Scene(m);
            for (int i = m.decor.Count - 1; i >= 0; i--)
            {
                var d = m.decor[i];
                if (PropCatalog.GetDecor(d.skin) == null) continue;
                var problem = Check(s, d);
                if (problem == Problem.None) continue;
                Extents(d, out float hw, out float hh);
                bool fixedIt = false;

                if (problem == Problem.NoFooting)
                {
                    // Come to rest on the highest support under the middle of the piece.
                    float baseY = d.pos.y - hh;
                    float? best = null;
                    foreach (float fx in new[] { -0.25f, 0f, 0.25f })
                    {
                        var sy = s.SurfaceBelow(d.pos.x + fx * hw * 2f, baseY, 40f);
                        if (sy != null && (best == null || sy.Value > best.Value)) best = sy;
                    }
                    if (best != null) { d.pos.y = best.Value - 0.05f + hh; fixedIt = Check(s, d) == Problem.None; if (fixedIt) rep.dropped++; }
                }
                else if (problem == Problem.Buried)
                {
                    for (float up = 0.25f; up <= 12f && !fixedIt; up += 0.25f)
                    {
                        float baseY = d.pos.y - hh + up;
                        if (s.Solid(new V2(d.pos.x, baseY + 0.3f))) continue;
                        var sy = s.SurfaceBelow(d.pos.x, baseY + 0.2f, 0.6f);
                        if (sy == null) continue;
                        float old = d.pos.y;
                        d.pos.y = sy.Value - 0.05f + hh;
                        fixedIt = Check(s, d) == Problem.None;
                        if (!fixedIt) d.pos.y = old;
                    }
                    if (fixedIt) rep.lifted++;
                }
                else
                {
                    // A picture on a rock face only needs bringing forward a layer.
                    if (d.layer <= -2) { d.layer = -1; if (Check(s, d) == Problem.None) { rep.moved++; continue; } }
                    // Otherwise: the nearest spot within a few metres with a wall (or a ceiling to hang from) behind it.
                    V2 origin = d.pos;
                    float bestDist = float.MaxValue; V2 bestPos = origin;
                    for (float dx = -12f; dx <= 12f; dx += 0.5f)
                        for (float dy = -12f; dy <= 12f; dy += 0.5f)
                        {
                            float dist = dx * dx + dy * dy * 1.5f;
                            if (dist >= bestDist) continue;
                            d.pos = origin + new V2(dx, dy);
                            if (Check(s, d) == Problem.None && !s.InEarth(d.pos)) { bestDist = dist; bestPos = d.pos; }
                        }
                    d.pos = bestPos;
                    fixedIt = bestDist < float.MaxValue;
                    if (fixedIt) rep.moved++;
                }

                if (!fixedIt) { m.decor.RemoveAt(i); rep.removed++; }
            }
            return rep;
        }
    }
}
