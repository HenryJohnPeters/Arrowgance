using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using ArrowDynamics.Core;

namespace ArrowDynamics.Tools
{
    /// <summary>
    /// Draws a mission as an annotated SVG blueprint so level layouts can be reviewed without
    /// opening Unity. Not a rendering of the game; a schematic of what is where and wired to what.
    /// </summary>
    public static class LevelSvg
    {
        private const float S = 12f; // pixels per metre

        private static string F(float v) => v.ToString("0.#", CultureInfo.InvariantCulture);

        private static string MatColour(Mat m)
        {
            switch (m)
            {
                case Mat.Wood: return "#a9773f";
                case Mat.Stone: return "#8a8a8a";
                case Mat.Metal: return "#5c6f85";
                case Mat.Glass: return "#a8e4f0";
                case Mat.Dirt: return "#6b5438";
                case Mat.Flesh: return "#d9a07a";
                case Mat.Cloth: return "#c9b78a";
                case Mat.Ice: return "#bfe9ff";
                case Mat.Bone: return "#e8dfc4";
                default: return "#c38cff";
            }
        }

        public static string Render(MissionDef m, EraDef era)
        {
            float W = m.size.x, H = m.size.y;
            const float pad = 4f;
            var sb = new StringBuilder();
            float pxW = (W + pad * 2) * S, pxH = (H + pad * 2) * S + 60;

            float X(float x) => (x + pad) * S;
            float Y(float y) => (H - y + pad) * S + 60;

            sb.Append("<svg xmlns='http://www.w3.org/2000/svg' width='" + F(pxW) + "' height='" + F(pxH) + "' viewBox='0 0 " + F(pxW) + " " + F(pxH) + "' font-family='DejaVu Sans, sans-serif'>\n");
            sb.Append("<rect width='100%' height='100%' fill='#101820'/>\n");
            sb.Append("<rect x='" + F(X(0)) + "' y='" + F(Y(H)) + "' width='" + F(W * S) + "' height='" + F(H * S) + "' fill='#" + (era != null ? era.skyMid : "88b8e0") + "' opacity='0.55'/>\n");

            // Header.
            sb.Append("<text x='10' y='22' fill='#fff' font-size='18' font-weight='bold'>" + Esc(m.id + "  " + m.title + "  [" + m.type + "]") + "</text>\n");
            sb.Append("<text x='10' y='42' fill='#cde' font-size='13'>" + Esc(F(W) + "×" + F(H) + " m · quiver " + m.quiver + " · " + m.time + "/" + m.weather + (m.wind.Length > 0 ? " · wind " + m.wind : "") + (m.timeLimit > 0 ? " · limit " + F(m.timeLimit) + "s" : "") + " · opt: " + (m.optionals.Count > 0 ? Objectives.Describe(m.optionals[0]) : "-") + " / " + (m.optionals.Count > 1 ? Objectives.Describe(m.optionals[1]) : "-")) + "</text>\n");

            // Grid.
            for (int gx = 0; gx <= W; gx += 5)
            {
                bool major = gx % 10 == 0;
                sb.Append("<line x1='" + F(X(gx)) + "' y1='" + F(Y(0)) + "' x2='" + F(X(gx)) + "' y2='" + F(Y(H)) + "' stroke='#fff' stroke-opacity='" + (major ? "0.22" : "0.08") + "'/>\n");
                if (major) sb.Append("<text x='" + F(X(gx) + 2) + "' y='" + F(Y(H) - 3) + "' fill='#fff' font-size='10' opacity='0.7'>" + gx + "</text>\n");
            }
            for (int gy = 0; gy <= H; gy += 5)
            {
                bool major = gy % 10 == 0;
                sb.Append("<line x1='" + F(X(0)) + "' y1='" + F(Y(gy)) + "' x2='" + F(X(W)) + "' y2='" + F(Y(gy)) + "' stroke='#fff' stroke-opacity='" + (major ? "0.22" : "0.08") + "'/>\n");
                if (major) sb.Append("<text x='" + F(X(0) - 22) + "' y='" + F(Y(gy) + 3) + "' fill='#fff' font-size='10' opacity='0.7'>" + gy + "</text>\n");
            }

            // Terrain (clipped to the frame plus padding).
            sb.Append("<clipPath id='frame'><rect x='" + F(X(-pad)) + "' y='" + F(Y(H + pad)) + "' width='" + F((W + pad * 2) * S) + "' height='" + F((H + pad * 2) * S) + "'/></clipPath>\n<g clip-path='url(#frame)'>\n");
            foreach (var t in m.terrain)
            {
                sb.Append("<polygon points='");
                foreach (var p in t.pts) sb.Append(F(X(p.x)) + "," + F(Y(p.y)) + " ");
                sb.Append("' fill='" + MatColour(t.mat) + "' " + (t.backdrop ? "opacity='0.35' stroke-dasharray='4 3'" : "opacity='0.95'") + " stroke='#000' stroke-width='1'/>\n");
            }

            // Zones.
            foreach (var z in m.zones)
            {
                string c;
                switch (z.kind)
                {
                    case ZoneKind.Water: c = "#2a7fff"; break;
                    case ZoneKind.Lava: c = "#ff5a1a"; break;
                    case ZoneKind.Laser: c = "#ff1a4a"; break;
                    case ZoneKind.Wind: c = "#d0ffff"; break;
                    case ZoneKind.Fire: c = "#ffae1a"; break;
                    case ZoneKind.Portal: c = "#b04aff"; break;
                    case ZoneKind.Gravity: c = "#7affc0"; break;
                    case ZoneKind.Tar: c = "#221a10"; break;
                    case ZoneKind.Electric: c = "#fff04a"; break;
                    case ZoneKind.Conveyor: c = "#b0b0b0"; break;
                    default: c = "#4affff"; break;
                }
                sb.Append("<rect x='" + F(X(z.pos.x - z.size.x / 2)) + "' y='" + F(Y(z.pos.y + z.size.y / 2)) + "' width='" + F(z.size.x * S) + "' height='" + F(z.size.y * S) + "' fill='" + c + "' fill-opacity='" + (z.active ? "0.35" : "0.12") + "' stroke='" + c + "' stroke-width='1.5' stroke-dasharray='" + (z.onTime > 0 ? "6 4" : "none") + "'/>\n");
                string label = z.kind.ToString() + (z.force.Length > 0 ? " " + z.force : "") + (z.kind == ZoneKind.Gravity ? " x" + F(z.strength) : "") + (z.onTime > 0 ? " blink " + F(z.onTime) + "/" + F(z.offTime) : "") + (z.active ? "" : " OFF");
                sb.Append("<text x='" + F(X(z.pos.x - z.size.x / 2) + 2) + "' y='" + F(Y(z.pos.y + z.size.y / 2) + 11) + "' fill='#fff' font-size='9'>" + Esc(label) + "</text>\n");
                if (z.kind == ZoneKind.Portal && z.link != null)
                    foreach (var o in m.zones) if (o.id == z.link && string.CompareOrdinal(z.id, o.id) < 0)
                        sb.Append("<line x1='" + F(X(z.pos.x)) + "' y1='" + F(Y(z.pos.y)) + "' x2='" + F(X(o.pos.x)) + "' y2='" + F(Y(o.pos.y)) + "' stroke='#b04aff' stroke-dasharray='3 5'/>\n");
            }

            // Mover paths.
            var pieceById = new Dictionary<string, PieceDef>();
            foreach (var p in m.pieces) pieceById[p.id] = p;
            foreach (var mv in m.movers)
            {
                if (mv.path == null) continue;
                sb.Append("<polyline points='");
                foreach (var p in mv.path) sb.Append(F(X(p.x)) + "," + F(Y(p.y)) + " ");
                sb.Append("' fill='none' stroke='#ffe14a' stroke-width='1.5' stroke-dasharray='8 5'/>\n");
                var last = mv.path[mv.path.Length - 1];
                sb.Append("<text x='" + F(X(last.x) + 3) + "' y='" + F(Y(last.y) - 3) + "' fill='#ffe14a' font-size='9'>" + mv.mode + " " + F(mv.speed) + "m/s" + (mv.startActive ? "" : " STOPPED") + "</text>\n");
            }

            // Pieces.
            foreach (var p in m.pieces)
            {
                var o = Geometry.Outline(p);
                string stroke = p.Has(PieceFlags.Objective) ? "#ff3ad0" : p.Has(PieceFlags.Explosive) ? "#ff3a1a" : p.body == BodyKind.Static ? "#000" : p.body == BodyKind.Kinematic ? "#ffe14a" : "#fff";
                if (p.shape == Shape.Circle)
                    sb.Append("<circle cx='" + F(X(p.pos.x)) + "' cy='" + F(Y(p.pos.y)) + "' r='" + F(p.radius * S) + "' fill='" + MatColour(p.mat) + "' stroke='" + stroke + "' stroke-width='1.5'/>\n");
                else
                {
                    sb.Append("<polygon points='");
                    foreach (var q in o) sb.Append(F(X(q.x)) + "," + F(Y(q.y)) + " ");
                    sb.Append("' fill='" + MatColour(p.mat) + "' stroke='" + stroke + "' stroke-width='1.5'" + (p.Has(PieceFlags.Ghost) ? " opacity='0.5'" : "") + "/>\n");
                }
                string tag = (p.skin ?? p.mat.ToString().ToLowerInvariant()) + FlagTag(p);
                sb.Append("<text x='" + F(X(p.pos.x)) + "' y='" + F(Y(p.pos.y) + 3) + "' fill='#000' font-size='8' text-anchor='middle'>" + Esc(tag) + "</text>\n");
            }

            // Ropes and hinges.
            foreach (var r in m.ropes)
            {
                sb.Append("<line x1='" + F(X(r.a.x)) + "' y1='" + F(Y(r.a.y)) + "' x2='" + F(X(r.b.x)) + "' y2='" + F(Y(r.b.y)) + "' stroke='" + (r.chain ? "#c0c8d0" : "#e8c070") + "' stroke-width='" + (r.chain ? "3" : "2") + "'" + (r.chain ? " stroke-dasharray='3 2'" : "") + "/>\n");
                if (string.IsNullOrEmpty(r.pieceA)) sb.Append("<circle cx='" + F(X(r.a.x)) + "' cy='" + F(Y(r.a.y)) + "' r='3' fill='#fff'/>\n");
                if (string.IsNullOrEmpty(r.pieceB)) sb.Append("<circle cx='" + F(X(r.b.x)) + "' cy='" + F(Y(r.b.y)) + "' r='3' fill='#fff'/>\n");
            }
            foreach (var h in m.hinges)
                sb.Append("<circle cx='" + F(X(h.anchor.x)) + "' cy='" + F(Y(h.anchor.y)) + "' r='4' fill='" + (h.latched ? "#ff4a4a" : "#4aff8a") + "' stroke='#000'/>\n");

            // Switch wiring.
            var anchors = new Dictionary<string, V2>();
            foreach (var p in m.pieces) anchors[p.id] = p.pos;
            foreach (var z in m.zones) anchors[z.id] = z.pos;
            foreach (var r in m.ropes) anchors[r.id] = (r.a + r.b) * 0.5f;
            foreach (var h in m.hinges) anchors[h.id] = h.anchor;
            foreach (var a in m.actors) anchors[a.id] = a.pos + new V2(0, 1);
            foreach (var s in m.switches) anchors[s.id] = s.pos;
            foreach (var s in m.switches)
            {
                foreach (var a in s.actions)
                    if (a.target != null && anchors.TryGetValue(a.target, out var tp))
                    {
                        sb.Append("<line x1='" + F(X(s.pos.x)) + "' y1='" + F(Y(s.pos.y + 0.5f)) + "' x2='" + F(X(tp.x)) + "' y2='" + F(Y(tp.y)) + "' stroke='#4affea' stroke-width='1' stroke-dasharray='2 4'/>\n");
                        sb.Append("<text x='" + F((X(s.pos.x) + X(tp.x)) / 2) + "' y='" + F((Y(s.pos.y) + Y(tp.y)) / 2) + "' fill='#4affea' font-size='8'>" + a.verb + (a.delay > 0 ? "+" + F(a.delay) + "s" : "") + "</text>\n");
                    }
                sb.Append("<rect x='" + F(X(s.pos.x) - 5) + "' y='" + F(Y(s.pos.y + 1f)) + "' width='10' height='" + F(1f * S) + "' fill='#4affea' stroke='" + (s.objective ? "#ff3ad0" : "#000") + "' stroke-width='" + (s.objective ? "2.5" : "1") + "'/>\n");
                sb.Append("<text x='" + F(X(s.pos.x)) + "' y='" + F(Y(s.pos.y + 1.2f)) + "' fill='#4affea' font-size='8' text-anchor='middle'>" + s.kind + "</text>\n");
            }

            // Actors.
            foreach (var a in m.actors)
            {
                var info = ActorCatalog.Get(a.kind);
                float sc = info != null ? info.scale : 1f;
                bool quad = info != null && info.rig == Rig.Quadruped;
                float h = (quad ? 1.1f : 1.8f) * sc, w = (quad ? 1.8f : 0.7f) * sc;
                string c;
                switch (a.role)
                {
                    case ActorRole.Target: c = "#ff3030"; break;
                    case ActorRole.Boss: c = "#ff00a0"; break;
                    case ActorRole.Guard: c = "#ff9a30"; break;
                    case ActorRole.Hostage: c = "#30d0ff"; break;
                    default: c = "#60e060"; break;
                }
                sb.Append("<rect x='" + F(X(a.pos.x - w / 2)) + "' y='" + F(Y(a.pos.y + h)) + "' width='" + F(w * S) + "' height='" + F(h * S) + "' rx='3' fill='" + c + "' stroke='#000' stroke-width='1.2'/>\n");
                if (!quad) sb.Append("<circle cx='" + F(X(a.pos.x)) + "' cy='" + F(Y(a.pos.y + h - 0.22f * sc)) + "' r='" + F(0.22f * sc * S) + "' fill='#fff' stroke='#000'/>\n");
                string tag = a.kind + " " + a.role.ToString().Substring(0, 1) + (a.behaviour != Behaviour.Idle ? "/" + a.behaviour : "") + (a.shield ? "/shield" : "");
                sb.Append("<text x='" + F(X(a.pos.x)) + "' y='" + F(Y(a.pos.y + h) - 3) + "' fill='#fff' font-size='8' text-anchor='middle'>" + Esc(tag) + "</text>\n");
                if (a.behaviour == Behaviour.Patrol)
                    sb.Append("<line x1='" + F(X(a.patrolMin)) + "' y1='" + F(Y(a.pos.y) + 3) + "' x2='" + F(X(a.patrolMax)) + "' y2='" + F(Y(a.pos.y) + 3) + "' stroke='" + c + "' stroke-width='2'/>\n");
                if (a.behaviour == Behaviour.March)
                    sb.Append("<line x1='" + F(X(a.pos.x)) + "' y1='" + F(Y(a.pos.y) + 3) + "' x2='" + F(X(a.exitX)) + "' y2='" + F(Y(a.pos.y) + 3) + "' stroke='" + c + "' stroke-width='2' stroke-dasharray='6 3'/>\n");
            }

            // Pickups.
            foreach (var p in m.pickups)
            {
                string c = p.kind == PickupKind.Relic ? "#ff3ad0" : p.kind == PickupKind.Focus ? "#4ad0ff" : p.kind == PickupKind.Boost ? "#4aff6a" : "#ffd84a";
                sb.Append("<circle cx='" + F(X(p.pos.x)) + "' cy='" + F(Y(p.pos.y)) + "' r='" + (p.kind == PickupKind.Relic ? "6" : "4") + "' fill='" + c + "' stroke='#000'/>\n");
                if (p.kind != PickupKind.Coin) sb.Append("<text x='" + F(X(p.pos.x) + 7) + "' y='" + F(Y(p.pos.y) + 3) + "' fill='" + c + "' font-size='8'>" + p.kind + "</text>\n");
            }

            // Decor (outline only).
            foreach (var d in m.decor)
            {
                var info = PropCatalog.GetDecor(d.skin);
                if (info == null) continue;
                float w = info.size.x * d.scale, h = info.size.y * d.scale;
                sb.Append("<rect x='" + F(X(d.pos.x - w / 2)) + "' y='" + F(Y(d.pos.y + h / 2)) + "' width='" + F(w * S) + "' height='" + F(h * S) + "' fill='none' stroke='#9fdf9f' stroke-opacity='0.6' stroke-dasharray='2 2'/>\n");
                sb.Append("<text x='" + F(X(d.pos.x)) + "' y='" + F(Y(d.pos.y)) + "' fill='#9fdf9f' font-size='7' text-anchor='middle' opacity='0.8'>" + Esc(d.skin) + "</text>\n");
            }

            // Archer with a reference ballistic arc at full base power, 45 and 20 degrees.
            sb.Append("<rect x='" + F(X(m.archer.x - 0.35f)) + "' y='" + F(Y(m.archer.y + 1.8f)) + "' width='" + F(0.7f * S) + "' height='" + F(1.8f * S) + "' rx='3' fill='#38e038' stroke='#000' stroke-width='1.5'/>\n");
            sb.Append("<text x='" + F(X(m.archer.x)) + "' y='" + F(Y(m.archer.y + 1.8f) - 4) + "' fill='#38e038' font-size='10' text-anchor='middle' font-weight='bold'>ARCHER</text>\n");
            var buf = new V2[90];
            foreach (float ang in new[] { 20f, 45f })
            {
                ArrowFlight.Predict(m.archer + new V2(0.5f, 1.4f), V2.FromAngle(ang, ArrowStats.Default.maxLaunchSpeed), m.wind, 0.08f, buf);
                sb.Append("<polyline points='");
                foreach (var p in buf) { if (p.y < -2) break; sb.Append(F(X(p.x)) + "," + F(Y(p.y)) + " "); }
                sb.Append("' fill='none' stroke='#38e038' stroke-opacity='0.5' stroke-width='1' stroke-dasharray='3 3'/>\n");
            }

            sb.Append("</g>\n</svg>\n");
            return sb.ToString();
        }

        private static string FlagTag(PieceDef p)
        {
            var s = new StringBuilder();
            if (p.Has(PieceFlags.Explosive)) s.Append(" X");
            if (p.Has(PieceFlags.Objective)) s.Append(" OBJ");
            if (p.Has(PieceFlags.Precarious)) s.Append(" ?");
            if (p.Has(PieceFlags.Igniter)) s.Append(" ~");
            if (p.Has(PieceFlags.Hazard)) s.Append(" !");
            if (p.Has(PieceFlags.Protected)) s.Append(" PROT");
            return s.ToString();
        }

        private static string Esc(string s) => (s ?? "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&#39;");
    }
}
