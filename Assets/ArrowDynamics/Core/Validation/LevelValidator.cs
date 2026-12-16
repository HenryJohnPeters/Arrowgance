using System.Linq;
using System;
using System.Collections.Generic;

namespace ArrowDynamics.Core
{
    public sealed class ValidationReport
    {
        public readonly List<string> errors = new List<string>();
        public readonly List<string> warnings = new List<string>();
        public bool Ok => errors.Count == 0;
        public void Error(string msg) => errors.Add(msg);
        public void Warn(string msg) => warnings.Add(msg);
    }

    /// <summary>
    /// Static checks on mission data. Runs in the editor test suite, in the command-line level
    /// tool and (cheaply, errors only) in development builds when a mission loads. The aim is that
    /// a level which passes can be loaded, is completable in principle and has no dangling wiring.
    /// </summary>
    public static class LevelValidator
    {
        public static readonly string[] KnownTutorials = { "aim", "focus", "ropes", "specials" };



        public static ValidationReport Validate(MissionDef m, EraDef era)
        {
            var r = new ValidationReport();
            try { Run(m, era, r); }
            catch (Exception e) { r.Error("Validator crashed: " + e.GetType().Name + ": " + e.Message); }
            return r;
        }

        private static void Run(MissionDef m, EraDef era, ValidationReport r)
        {
            // ---------------------------------------------------------------- text
            if (string.IsNullOrEmpty(m.title)) r.Error("Missing title.");
            else if (m.title.Length > 40) r.Error("Title longer than 40 characters.");
            if (string.IsNullOrEmpty(m.summary)) r.Error("Missing summary.");
            else if (m.summary.Length > 120) r.Error("Summary longer than 120 characters.");
            if (m.brief.Count < 2) r.Error("Briefing needs at least 2 lines.");
            if (m.brief.Count > 6) r.Error("Briefing longer than 6 lines; keep the storytelling light.");
            if (m.outro.Count < 1) r.Error("Needs at least 1 outro line.");
            if (m.outro.Count > 3) r.Error("Outro longer than 3 lines.");
            foreach (var l in m.brief) CheckLine(l, r);
            foreach (var l in m.outro) CheckLine(l, r);
            if (string.IsNullOrEmpty(m.hint)) r.Error("Missing hint.");
            else if (m.hint.Length > 140) r.Error("Hint longer than 140 characters.");
            if (m.tutorial != null && Array.IndexOf(KnownTutorials, m.tutorial) < 0) r.Error("Unknown tutorial '" + m.tutorial + "'.");

            // ---------------------------------------------------------------- frame
            if (m.size.x < 60f || m.size.x > 420f) r.Error("Level width " + m.size.x + " outside 60..420.");
            if (m.size.y < 28f || m.size.y > 110f) r.Error("Level height " + m.size.y + " outside 28..110.");
            if (m.quiver < 1 || m.quiver > 8) r.Error("Quiver " + m.quiver + " outside 1..8.");
            if (m.wind.Length > 9f) r.Error("Global wind stronger than 9 m/s² makes aiming miserable.");
            if (m.timeLimit < 0f || (m.timeLimit > 0f && m.timeLimit < 20f)) r.Error("Time limit must be 0 or at least 20 seconds.");

            // ---------------------------------------------------------------- terrain
            var solids = new List<V2[]>();
            if (m.terrain.Count == 0) r.Error("No terrain.");
            for (int i = 0; i < m.terrain.Count; i++)
            {
                var t = m.terrain[i];
                if (t.pts == null || t.pts.Length < 3) { r.Error("Terrain #" + i + " has fewer than 3 points."); continue; }
                if (!Geometry.IsSimple(t.pts)) r.Error("Terrain #" + i + " self-intersects (first point " + t.pts[0] + ").");
                if (Math.Abs(Geometry.SignedArea(t.pts)) < 0.05f) r.Error("Terrain #" + i + " has no area.");
                if (!t.backdrop) solids.Add(t.pts);
            }

            bool InSolid(V2 p)
            {
                for (int i = 0; i < solids.Count; i++) if (Geometry.PointInPoly(p, solids[i])) return true;
                return false;
            }

            bool InBounds(V2 p, float margin = 0f) => p.x >= -margin && p.x <= m.size.x + margin && p.y >= -margin && p.y <= m.size.y + margin;

            // ---------------------------------------------------------------- ids
            var ids = new Dictionary<string, string>();
            void AddId(string id, string what)
            {
                if (string.IsNullOrEmpty(id)) { r.Error(what + " has an empty id."); return; }
                if (ids.ContainsKey(id)) r.Error("Duplicate id '" + id + "' (" + what + " and " + ids[id] + ").");
                else ids[id] = what;
            }
            var pieces = new Dictionary<string, PieceDef>();
            foreach (var p in m.pieces) { AddId(p.id, "piece"); if (!string.IsNullOrEmpty(p.id)) pieces[p.id] = p; }
            foreach (var x in m.ropes) AddId(x.id, "rope");
            foreach (var x in m.hinges) AddId(x.id, "hinge");
            foreach (var x in m.zones) AddId(x.id, "zone");
            foreach (var x in m.switches) AddId(x.id, "switch");
            foreach (var x in m.actors) AddId(x.id, "actor");

            void NeedPiece(string id, string what)
            {
                if (!string.IsNullOrEmpty(id) && !pieces.ContainsKey(id)) r.Error(what + " refers to unknown piece '" + id + "'.");
            }

            // ---------------------------------------------------------------- archer
            if (!InBounds(m.archer)) r.Error("Archer is outside the level.");
            if (InSolid(m.archer + new V2(0f, 0.9f))) r.Error("Archer is buried in terrain.");
            if (!InSolid(m.archer + new V2(0f, -0.5f)) && !PieceBelow(m, m.archer, 0.6f)) r.Error("Archer at " + m.archer + " is not standing on anything.");
            int clear = 0;
            foreach (float ang in new[] { 5f, 25f, 45f, 65f, 85f })
            {
                bool ok = true;
                V2 origin = m.archer + new V2(0f, 1.4f);
                for (float d = 1f; d <= 6f && ok; d += 0.5f) if (InSolid(origin + V2.FromAngle(ang, d))) ok = false;
                if (ok) clear++;
            }
            if (clear < 2) r.Error("Archer has no room to shoot: fewer than two clear launch angles within 6 m.");

            // ---------------------------------------------------------------- pieces
            var attached = new HashSet<string>();
            foreach (var x in m.ropes) { if (!string.IsNullOrEmpty(x.pieceA)) attached.Add(x.pieceA); if (!string.IsNullOrEmpty(x.pieceB)) attached.Add(x.pieceB); }
            foreach (var x in m.hinges) { attached.Add(x.pieceA); if (!string.IsNullOrEmpty(x.pieceB)) attached.Add(x.pieceB); }
            int destructible = 0;
            foreach (var p in m.pieces)
            {
                string what = "Piece '" + p.id + "'" + (p.skin != null ? " (" + p.skin + ")" : "");
                if (p.skin != null)
                {
                    var info = PropCatalog.Get(p.skin);
                    if (info == null) r.Error(what + " uses an unknown skin.");
                    else if (info.era != "" && era != null && info.era != era.id) r.Error(what + " belongs to era '" + info.era + "', not '" + era.id + "'.");
                }
                if (!InBounds(p.pos, 2f)) r.Error(what + " is outside the level at " + p.pos + ".");
                if (p.shape == Shape.Box && (p.size.x < 0.1f || p.size.y < 0.1f)) r.Error(what + " is thinner than 0.1 m.");
                if (p.shape == Shape.Circle && p.radius < 0.1f) r.Error(what + " has a radius under 0.1 m.");
                if (p.shape == Shape.Poly && (p.pts == null || p.pts.Length < 3 || p.pts.Length > 8)) r.Error(what + " polygon needs 3..8 points.");
                if (p.body != BodyKind.Static && InSolid(p.pos) && !p.Has(PieceFlags.Ghost)) r.Error(what + " is a moving body whose centre is inside terrain at " + p.pos + ".");
                if (p.hp > 0f) destructible++;
                NeedPiece(p.on, what + " .On()");
                if (p.on == p.id) r.Error(what + " rides on itself.");
                if (p.Has(PieceFlags.Objective) && p.hp <= 0f) r.Error(what + " is an objective but indestructible (hp 0).");
                if (p.Has(PieceFlags.Objective) && p.Has(PieceFlags.Protected)) r.Error(what + " is both Objective and Protected.");
                if (p.body == BodyKind.Dynamic && string.IsNullOrEmpty(p.on) && !attached.Contains(p.id) && !Supported(m, p, solids))
                    r.Warn(what + " at " + p.pos + " is dynamic with nothing under it: it will fall when the level starts.");
            }

            // Bodies that start overlapping are shoved apart violently by the solver on the first step.
            var hinged = new HashSet<string>();
            foreach (var x in m.hinges) if (!string.IsNullOrEmpty(x.pieceB)) { hinged.Add(x.pieceA + "|" + x.pieceB); hinged.Add(x.pieceB + "|" + x.pieceA); }
            for (int i = 0; i < m.pieces.Count; i++)
            {
                var a = m.pieces[i];
                if (a.Has(PieceFlags.Ghost)) continue;
                Geometry.Bounds(Geometry.Outline(a), out var amin, out var amax);
                if (a.body == BodyKind.Dynamic)
                {
                    const float inset = 0.12f;
                    // Round pieces are probed on the circle itself: their bounding-box corners poke into a slope they rest on.
                    var probes = a.shape == Shape.Circle
                        ? new[] { a.pos + V2.FromAngle(45f, a.radius * 0.75f), a.pos + V2.FromAngle(135f, a.radius * 0.75f), a.pos + V2.FromAngle(225f, a.radius * 0.75f), a.pos + V2.FromAngle(315f, a.radius * 0.75f), a.pos + new V2(0f, -a.radius * 0.75f) }
                        : new[] { new V2(amin.x + inset, amin.y + inset), new V2(amax.x - inset, amin.y + inset), new V2(amin.x + inset, amax.y - inset), new V2(amax.x - inset, amax.y - inset) };
                    if (Math.Abs(a.rot) < 1f || a.shape == Shape.Circle)
                        foreach (var q in probes)
                            if (InSolid(q)) { r.Error("Piece '" + a.id + "' (" + (a.skin ?? a.mat.ToString()) + ") at " + a.pos + " overlaps terrain near " + q + "."); break; }
                }
                else
                {
                    // A fixed piece sunk wholly inside rock or a wall can never be seen or hit.
                    var c = (amin + amax) * 0.5f;
                    var corners = new[] { c, new V2(amin.x + 0.05f, amin.y + 0.05f), new V2(amax.x - 0.05f, amin.y + 0.05f), new V2(amin.x + 0.05f, amax.y - 0.05f), new V2(amax.x - 0.05f, amax.y - 0.05f) };
                    if (corners.All(InSolid))
                        r.Error("Piece '" + a.id + "' (" + (a.skin ?? a.mat.ToString()) + ") at " + a.pos + " is buried inside terrain: nothing can reach it.");
                }
                for (int j = i + 1; j < m.pieces.Count; j++)
                {
                    var b = m.pieces[j];
                    if (b.Has(PieceFlags.Ghost)) continue;
                    if (a.body != BodyKind.Dynamic && b.body != BodyKind.Dynamic) continue;
                    if (hinged.Contains(a.id + "|" + b.id) || a.on == b.id || b.on == a.id) continue;
                    const float tol = 0.06f;
                    // Two balls resting against each other on a slope have overlapping boxes but don't touch: measure the circles.
                    if (a.shape == Shape.Circle && b.shape == Shape.Circle)
                    {
                        if (V2.Distance(a.pos, b.pos) < a.radius + b.radius - tol)
                            r.Error("Pieces '" + a.id + "' (" + (a.skin ?? a.mat.ToString()) + ") and '" + b.id + "' (" + (b.skin ?? b.mat.ToString()) + ") overlap near " + a.pos + "; they will burst apart when the level starts.");
                        continue;
                    }
                    if (Math.Abs(a.rot) > 1f || Math.Abs(b.rot) > 1f) continue;
                    Geometry.Bounds(Geometry.Outline(b), out var bmin, out var bmax);
                    if (amin.x < bmax.x - tol && amax.x > bmin.x + tol && amin.y < bmax.y - tol && amax.y > bmin.y + tol)
                        r.Error("Pieces '" + a.id + "' (" + (a.skin ?? a.mat.ToString()) + ") and '" + b.id + "' (" + (b.skin ?? b.mat.ToString()) + ") overlap near " + a.pos + "; they will burst apart when the level starts.");
                }
            }

            // Open flames light flammables within reach on their own (Game/World/Piece.cs SpreadFire, reach 0.35).
            foreach (var f in m.pieces)
            {
                // Loose (dynamic) flames only spread once knocked over; fixed ones burn from the start.
                if (!f.Has(PieceFlags.Igniter) || f.body == BodyKind.Dynamic) continue;
                float reach = (f.shape == Shape.Circle ? f.radius : Math.Max(f.size.x, f.size.y) * 0.5f) + 0.35f;
                foreach (var o in m.pieces)
                {
                    if (o == f || !o.Has(PieceFlags.Flammable)) continue;
                    Geometry.Bounds(Geometry.Outline(o), out var omin, out var omax);
                    float dx = Math.Max(Math.Max(omin.x - f.pos.x, 0f), f.pos.x - omax.x);
                    float dy = Math.Max(Math.Max(omin.y - f.pos.y, 0f), f.pos.y - omax.y);
                    if (dx * dx + dy * dy < reach * reach)
                        r.Error("Flame '" + f.id + "' (" + (f.skin ?? f.mat.ToString()) + ") at " + f.pos + " will set fire to '" + o.id + "' (" + (o.skin ?? o.mat.ToString()) + ") by itself: keep flammables " + reach.ToString("0.00") + " m from its centre.");
                }
            }

            // ---------------------------------------------------------------- ropes, hinges, movers
            foreach (var x in m.ropes)
            {
                NeedPiece(x.pieceA, "Rope '" + x.id + "'");
                NeedPiece(x.pieceB, "Rope '" + x.id + "'");
                if (string.IsNullOrEmpty(x.pieceA) && string.IsNullOrEmpty(x.pieceB)) r.Error("Rope '" + x.id + "' is attached to nothing at either end.");
                float len = V2.Distance(x.a, x.b);
                if (len < 0.3f || len > 45f) r.Error("Rope '" + x.id + "' length " + len.ToString("0.0") + " outside 0.3..45.");
                if (x.slack < 0f || x.slack > 0.5f) r.Error("Rope '" + x.id + "' slack outside 0..0.5.");
                CheckAnchor(x.pieceA, x.a, pieces, "Rope '" + x.id + "' end A", r);
                CheckAnchor(x.pieceB, x.b, pieces, "Rope '" + x.id + "' end B", r);
            }
            foreach (var x in m.hinges)
            {
                if (string.IsNullOrEmpty(x.pieceA)) r.Error("Hinge '" + x.id + "' has no piece.");
                NeedPiece(x.pieceA, "Hinge '" + x.id + "'");
                NeedPiece(x.pieceB, "Hinge '" + x.id + "'");
                CheckAnchor(x.pieceA, x.anchor, pieces, "Hinge '" + x.id + "'", r);
                if (pieces.TryGetValue(x.pieceA ?? "", out var hp) && hp.body == BodyKind.Static) r.Error("Hinge '" + x.id + "' is on a static piece; make it dynamic.");
                if (x.useLimits && x.minAngle > x.maxAngle) r.Error("Hinge '" + x.id + "' limits are inverted.");
            }
            var moverIds = new HashSet<string>();
            foreach (var x in m.movers)
            {
                NeedPiece(x.pieceId, "Mover");
                if (!moverIds.Add(x.pieceId ?? "")) r.Error("Piece '" + x.pieceId + "' has two movers.");
                if (x.path == null || x.path.Length < 2) r.Error("Mover '" + x.pieceId + "' needs at least 2 path points.");
                else foreach (var pt in x.path) if (!InBounds(pt, 30f)) r.Error("Mover '" + x.pieceId + "' path point " + pt + " is far outside the level.");
                if (x.speed <= 0f || x.speed > 40f) r.Error("Mover '" + x.pieceId + "' speed outside 0..40.");
                if (pieces.TryGetValue(x.pieceId ?? "", out var mp) && mp.body != BodyKind.Kinematic) r.Error("Mover piece '" + x.pieceId + "' must be kinematic.");
            }
            foreach (var p in m.pieces)
                if (p.body == BodyKind.Kinematic && !moverIds.Contains(p.id) && string.IsNullOrEmpty(p.on))
                    r.Warn("Piece '" + p.id + "' (" + p.skin + ") is kinematic but has no Path(); it will just sit there.");

            // ---------------------------------------------------------------- zones
            foreach (var z in m.zones)
            {
                if (z.size.x < 0.2f || z.size.y < 0.2f) r.Error("Zone '" + z.id + "' is smaller than 0.2 m.");
                if (!InBounds(z.pos, 4f)) r.Error("Zone '" + z.id + "' is outside the level.");
                if (z.onTime < 0f || z.offTime < 0f) r.Error("Zone '" + z.id + "' has negative blink times.");
                if ((z.onTime > 0f) != (z.offTime > 0f)) r.Error("Zone '" + z.id + "' needs both on and off times to blink.");
                if (z.kind == ZoneKind.Portal)
                {
                    bool found = false;
                    foreach (var o in m.zones) if (o.id == z.link && o.kind == ZoneKind.Portal && o != z) found = true;
                    if (!found) r.Error("Portal '" + z.id + "' has no partner.");
                    if (InSolid(z.pos)) r.Error("Portal '" + z.id + "' is inside terrain.");
                }
                if ((z.kind == ZoneKind.Wind || z.kind == ZoneKind.Conveyor) && z.force.Length < 0.1f) r.Error("Zone '" + z.id + "' has no force.");
                if (z.kind == ZoneKind.Wind && z.force.Length > 40f) r.Error("Wind zone '" + z.id + "' force above 40.");
                if (z.kind == ZoneKind.Gravity && (z.strength < -2f || z.strength > 3f)) r.Error("Gravity zone '" + z.id + "' scale outside -2..3.");
            }

            // ---------------------------------------------------------------- switches & wiring
            void CheckActions(ActionDef[] actions, string what)
            {
                if (actions == null) return;
                foreach (var a in actions)
                {
                    if (string.IsNullOrEmpty(a.target) || !ids.ContainsKey(a.target)) { r.Error(what + " targets unknown id '" + a.target + "'."); continue; }
                    string kind = ids[a.target];
                    if (a.delay < 0f || a.delay > 30f) r.Error(what + " action delay outside 0..30.");
                    bool ok;
                    switch (a.verb)
                    {
                        case Verb.Toggle: case Verb.Enable: case Verb.Disable: ok = kind == "zone" || kind == "piece" || kind == "switch"; break;
                        case Verb.Start: case Verb.Stop: ok = kind == "piece"; break;
                        case Verb.Break: ok = kind == "piece" || kind == "rope" || kind == "hinge"; break;
                        case Verb.Release: ok = kind == "hinge" || kind == "piece" || kind == "rope"; break;
                        case Verb.Detonate: case Verb.Ignite: ok = kind == "piece"; break;
                        case Verb.Alert: ok = kind == "actor"; break;
                        default: ok = true; break;
                    }
                    if (!ok) r.Error(what + ": verb " + a.verb + " makes no sense on a " + kind + " ('" + a.target + "').");
                    if ((a.verb == Verb.Start || a.verb == Verb.Stop) && !moverIds.Contains(a.target)) r.Error(what + ": '" + a.target + "' has no Path() to start or stop.");
                }
            }
            foreach (var s in m.switches)
            {
                string what = "Switch '" + s.id + "'";
                if (!InBounds(s.pos)) r.Error(what + " is outside the level.");
                if (InSolid(s.pos + new V2(0f, 0.4f))) r.Error(what + " is buried in terrain at " + s.pos + ".");
                if (s.actions.Length == 0 && !s.objective) r.Error(what + " does nothing.");
                NeedPiece(s.on, what + " .On()");
                CheckActions(s.actions, what);
            }

            // ---------------------------------------------------------------- actors
            int bosses = 0, marching = 0, quadTargets = 0;
            foreach (var a in m.actors)
            {
                string what = "Actor '" + a.id + "' (" + a.kind + ")";
                var info = ActorCatalog.Get(a.kind);
                if (info == null) { r.Error(what + " is an unknown kind."); continue; }
                if (info.era != "" && era != null && info.era != era.id) r.Error(what + " belongs to era '" + info.era + "', not '" + era.id + "'.");
                if (a.kind == "hero") r.Error("The hero cannot be placed as an actor.");
                if (!InBounds(a.pos)) r.Error(what + " is outside the level at " + a.pos + ".");
                float height = 1.8f * info.scale * (info.rig == Rig.Quadruped ? 0.6f : 1f);
                if (InSolid(a.pos + new V2(0f, height * 0.5f))) r.Error(what + " is inside terrain at " + a.pos + ".");
                NeedPiece(a.on, what + " .On()");
                if (a.role == ActorRole.Boss) bosses++;
                if (a.behaviour == Behaviour.March) marching++;
                if (info.rig == Rig.Quadruped && (a.role == ActorRole.Target || a.role == ActorRole.Boss)) quadTargets++;
                if ((a.role == ActorRole.Civilian || a.role == ActorRole.Hostage) && info.points > 0 && !info.machine)
                    r.Warn(what + " is a hostile archetype used as a " + a.role + ".");
                if (a.phases != null)
                {
                    if (a.role != ActorRole.Boss) r.Error(what + " has phases but is not a Boss.");
                    foreach (var ph in a.phases)
                    {
                        if (ph.hpFraction <= 0f || ph.hpFraction >= 1f) r.Error(what + " phase fraction must be between 0 and 1.");
                        CheckActions(ph.actions, what + " phase");
                    }
                }
                if (!info.flying && string.IsNullOrEmpty(a.on))
                {
                    if (!InSolid(a.pos + new V2(0f, -0.08f)) && !InSolid(a.pos + new V2(0f, -0.2f)) && !InSolid(a.pos + new V2(0f, -0.45f)) && !PieceBelow(m, a.pos, 0.6f))
                        r.Error(what + " at " + a.pos + " is not standing on anything (nearest surface must be within 0.45 m below the feet).");
                    if (InSolid(a.pos + new V2(0f, 0.3f))) r.Error(what + " has its feet sunk into terrain at " + a.pos + ".");
                }
                if (!info.flying)
                {
                    // Feet inside a prop: the actor snaps up onto it and kicks it on the first frame.
                    var shin = a.pos + new V2(0f, 0.3f);
                    foreach (var p in m.pieces)
                    {
                        if (p.Has(PieceFlags.Ghost) || p.Has(PieceFlags.Cage) || p.id == a.on) continue;
                        Geometry.Bounds(Geometry.Outline(p), out var pmin, out var pmax);
                        if (shin.x > pmin.x + 0.05f && shin.x < pmax.x - 0.05f && shin.y > pmin.y && shin.y < pmax.y)
                        { r.Error(what + " at " + a.pos + " stands inside '" + p.id + "' (" + (p.skin ?? p.mat.ToString()) + ")."); break; }
                    }
                }
                if (!string.IsNullOrEmpty(a.on) && pieces.TryGetValue(a.on, out var carrier))
                {
                    float dx = Math.Abs(a.pos.x - carrier.pos.x);
                    if (dx > carrier.size.x * 0.5f + 0.3f) r.Error(what + " is not above the piece it rides ('" + a.on + "').");
                }
                if (string.IsNullOrEmpty(a.on))
                    foreach (var p in m.pieces)
                    {
                        if (p.Has(PieceFlags.Ghost) || p.Has(PieceFlags.Cage)) continue;
                        Geometry.Bounds(Geometry.Outline(p), out var pmin, out var pmax);
                        var mid = a.pos + new V2(0f, height * 0.5f);
                        if (mid.x > pmin.x && mid.x < pmax.x && mid.y > pmin.y && mid.y < pmax.y) { r.Error(what + " at " + a.pos + " is standing inside piece '" + p.id + "' (" + (p.skin ?? p.mat.ToString()) + ")."); break; }
                    }
                if (a.behaviour == Behaviour.Patrol)
                {
                    if (a.patrolMax - a.patrolMin < 1f) r.Error(what + " patrol range is under 1 m.");
                    if (a.pos.x < a.patrolMin - 0.5f || a.pos.x > a.patrolMax + 0.5f) r.Error(what + " starts outside its patrol range.");
                    if (string.IsNullOrEmpty(a.on) && !info.flying)
                        for (float x = a.patrolMin; x <= a.patrolMax; x += 1f)
                        {
                            var p = new V2(x, a.pos.y);
                            if (!InSolid(p + new V2(0f, -0.8f)) && !PieceBelow(m, p, 0.9f)) { r.Error(what + " patrol leaves solid ground near x=" + x.ToString("0.0") + "."); break; }
                            if (InSolid(p + new V2(0f, 0.9f))) { r.Error(what + " patrol walks into terrain near x=" + x.ToString("0.0") + "."); break; }
                        }
                }
                if (a.behaviour == Behaviour.March && (a.exitX < -5f || a.exitX > m.size.x + 5f)) r.Error(what + " march exit is far outside the level.");
                if (a.bark != null && a.bark.Length > 90) r.Error(what + " bark longer than 90 characters.");
            }

            // ---------------------------------------------------------------- pickups, decor, wildlife
            int relics = 0, otherPickups = 0;
            foreach (var p in m.pickups)
            {
                if (p.kind == PickupKind.Relic) relics++; else otherPickups++;
                if (!InBounds(p.pos)) r.Error(p.kind + " pickup is outside the level at " + p.pos + ".");
                if (InSolid(p.pos)) r.Error(p.kind + " pickup is inside terrain at " + p.pos + ".");
            }
            if (relics != 1) r.Error("A mission needs exactly one Relic (found " + relics + ").");
            foreach (var d in m.decor)
            {
                var info = PropCatalog.GetDecor(d.skin);
                if (info == null) { r.Error("Unknown decor skin '" + d.skin + "'."); continue; }
                if (info.era != "" && era != null && info.era != era.id) r.Error("Decor '" + d.skin + "' belongs to era '" + info.era + "'.");
                if (d.scale < 0.3f || d.scale > 3f) r.Error("Decor '" + d.skin + "' scale outside 0.3..3.");
            }
            // Floating, buried or unsupported scenery (normally corrected by DecorRules.Settle at build time).
            foreach (var problem in DecorRules.Problems(m)) r.Error(problem);
            if (era != null)
                foreach (var w in m.wildlife)
                    if (Array.IndexOf(era.wildlife, w.kind) < 0) r.Error("Wildlife '" + w.kind + "' is not listed for era '" + era.id + "'.");

            // ---------------------------------------------------------------- objectives
            int targets = m.CountActors(ActorRole.Target), hostages = m.CountActors(ActorRole.Hostage);
            int guards = m.CountActors(ActorRole.Guard), civilians = m.CountActors(ActorRole.Civilian);
            int objPieces = m.CountObjectivePieces(), objSwitches = m.CountObjectiveSwitches();
            int hostiles = targets + guards + bosses;
            if (targets + bosses + hostages + objPieces + objSwitches == 0) r.Error("Nothing to do: no targets, boss, captives or objectives.");
            switch (m.type)
            {
                case MissionType.Assassination: if (targets == 0) r.Error("Assassination needs at least one Target."); break;
                case MissionType.Rescue: if (hostages == 0) r.Error("Rescue needs at least one Hostage."); break;
                case MissionType.Ambush: if (marching == 0 && m.timeLimit <= 0f) r.Error("Ambush needs a marching Target or a time limit."); break;
                case MissionType.Siege: if (objPieces == 0) r.Error("Siege needs at least one Objective piece."); break;
                case MissionType.Sabotage: if (objPieces + objSwitches == 0) r.Error("Sabotage needs an Objective piece or switch."); break;
                case MissionType.Hunt: if (quadTargets == 0) r.Error("Hunt needs a four-legged Target."); break;
                case MissionType.Boss: if (bosses != 1) r.Error("Boss mission needs exactly one Boss (found " + bosses + ")."); break;
            }
            if (m.type != MissionType.Boss && bosses > 0) r.Error("Only Boss missions may contain a Boss.");

            if (m.optionals.Count != 2) r.Error("A mission needs exactly 2 optional objectives (found " + m.optionals.Count + ").");
            else if (m.optionals[0].kind == m.optionals[1].kind) r.Error("The two optional objectives are the same kind.");
            foreach (var o in m.optionals)
            {
                string what = "Optional " + o.kind + "(" + o.n + ")";
                switch (o.kind)
                {
                    case OptKind.ArrowsAtMost: if (o.n < 1 || o.n >= m.quiver) r.Error(what + ": n must be at least 1 and below the quiver (" + m.quiver + ")."); break;
                    case OptKind.NoCivilianHarm: if (civilians + hostages == 0) r.Error(what + ": there are no civilians or hostages."); break;
                    case OptKind.Headshots: if (o.n < 1 || o.n > hostiles) r.Error(what + ": n outside 1.." + hostiles + "."); break;
                    case OptKind.MultiKill: if (o.n < 2 || o.n > hostiles) r.Error(what + ": n outside 2.." + hostiles + "."); break;
                    case OptKind.ChainReaction: if (o.n < 2 || o.n > 6) r.Error(what + ": n outside 2..6."); break;
                    case OptKind.Distance: if (o.n < 30 || o.n > m.size.x * 3f) r.Error(what + ": n outside 30.." + (int)(m.size.x * 3f) + "."); break;
                    case OptKind.TimeUnder: if (o.n < 15) r.Error(what + ": under 15 seconds is not reasonable."); break;
                    case OptKind.FindRelic: break;
                    case OptKind.NoFocus: break;
                    case OptKind.RicochetKills: if (o.n < 1 || o.n > hostiles) r.Error(what + ": n outside 1.." + hostiles + "."); break;
                    case OptKind.DestroyPieces: if (o.n < 1 || o.n > destructible) r.Error(what + ": only " + destructible + " destructible pieces exist."); break;
                    case OptKind.EnvironmentKills: if (o.n < 1 || o.n > hostiles) r.Error(what + ": n outside 1.." + hostiles + "."); break;
                    case OptKind.AllHostiles: if (guards == 0) r.Error(what + ": there are no optional guards, so this is automatic."); break;
                    case OptKind.Score: if (o.n < 500) r.Error(what + ": n below 500."); break;
                    case OptKind.StandardOnly: break;
                    case OptKind.CutRopes: if (o.n < 1 || o.n > m.ropes.Count) r.Error(what + ": only " + m.ropes.Count + " ropes exist."); break;
                    case OptKind.Pickups: if (o.n < 1 || o.n > otherPickups + relics) r.Error(what + ": only " + (otherPickups + relics) + " pickups exist."); break;
                    case OptKind.SpareGuards: if (guards == 0) r.Error(what + ": there are no guards to spare."); break;
                }
            }

            // ---------------------------------------------------------------- reachability
            CheckReachability(m, solids, r);

            // ---------------------------------------------------------------- richness (warnings)
            int interactive = m.ropes.Count + m.hinges.Count + m.movers.Count + m.zones.Count + m.switches.Count;
            foreach (var p in m.pieces) if (p.Has(PieceFlags.Explosive) || p.Has(PieceFlags.Precarious) || p.Has(PieceFlags.Igniter)) interactive++;
            if (interactive < 2 && m.tutorial == null) r.Warn("Only " + interactive + " interactive elements; consider adding ropes, explosives, switches or zones.");
            if (m.decor.Count < 3) r.Warn("Fewer than 3 decor items; the level will look bare.");
            if (m.wildlife.Count == 0) r.Warn("No wildlife.");
        }

        private static void CheckLine(LineDef l, ValidationReport r)
        {
            if (string.IsNullOrEmpty(l.who)) r.Error("Dialogue line with no speaker.");
            if (string.IsNullOrEmpty(l.text)) r.Error("Empty dialogue line.");
            else if (l.text.Length > 200) r.Error("Dialogue line over 200 characters: \"" + l.text.Substring(0, 30) + "...\"");
        }

        private static void CheckAnchor(string pieceId, V2 anchor, Dictionary<string, PieceDef> pieces, string what, ValidationReport r)
        {
            if (string.IsNullOrEmpty(pieceId) || !pieces.TryGetValue(pieceId, out var p)) return;
            Geometry.Bounds(Geometry.Outline(p), out var min, out var max);
            const float tol = 0.6f;
            if (anchor.x < min.x - tol || anchor.x > max.x + tol || anchor.y < min.y - tol || anchor.y > max.y + tol)
                r.Error(what + " anchor " + anchor + " is not on piece '" + pieceId + "' (bounds " + min + ".." + max + ").");
        }

        /// <summary>Is there a piece whose top surface lies within <paramref name="drop"/> below the point?</summary>
        private static bool PieceBelow(MissionDef m, V2 feet, float drop)
        {
            foreach (var p in m.pieces)
            {
                if (p.Has(PieceFlags.Ghost)) continue;
                Geometry.Bounds(Geometry.Outline(p), out var min, out var max);
                if (feet.x >= min.x - 0.05f && feet.x <= max.x + 0.05f && max.y <= feet.y + 0.15f && max.y >= feet.y - drop) return true;
            }
            return false;
        }

        private static float Mathf(float a, float b, float t) => a + (b - a) * t;

        private static bool Supported(MissionDef m, PieceDef p, List<V2[]> solids)
        {
            Geometry.Bounds(Geometry.Outline(p), out var min, out var max);
            // Sample across the whole underside: wide decks often rest on legs set in from their ends.
            for (int k = 0; k <= 8; k++)
            {
                float x = Mathf(min.x + 0.1f, max.x - 0.1f, k / 8f);
                var probe = new V2(x, min.y - 0.35f);
                for (int i = 0; i < solids.Count; i++) if (Geometry.PointInPoly(probe, solids[i])) return true;
                foreach (var o in m.pieces)
                {
                    if (o == p || o.Has(PieceFlags.Ghost)) continue;
                    Geometry.Bounds(Geometry.Outline(o), out var omin, out var omax);
                    if (x >= omin.x && x <= omax.x && omax.y <= min.y + 0.2f && omax.y >= min.y - 0.4f) return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Flood-fills open air on a half-metre grid from the archer and checks every required
        /// thing can be reached without passing through terrain or indestructible static pieces.
        /// </summary>
        private static void CheckReachability(MissionDef m, List<V2[]> solids, ValidationReport r)
        {
            const float cell = 0.5f;
            int w = (int)Math.Ceiling(m.size.x / cell) + 1, h = (int)Math.Ceiling(m.size.y / cell) + 1;
            if (w * h > 800000) return;
            var blocked = new bool[w * h];

            // Rasterise terrain by scanline per polygon bounding box.
            foreach (var poly in solids)
            {
                Geometry.Bounds(poly, out var min, out var max);
                int x0 = Math.Max(0, (int)(min.x / cell)), x1 = Math.Min(w - 1, (int)(max.x / cell) + 1);
                int y0 = Math.Max(0, (int)(min.y / cell)), y1 = Math.Min(h - 1, (int)(max.y / cell) + 1);
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                        if (!blocked[y * w + x] && Geometry.PointInPoly(new V2((x + 0.5f) * cell, (y + 0.5f) * cell), poly)) blocked[y * w + x] = true;
            }
            // Indestructible static pieces also block.
            foreach (var p in m.pieces)
            {
                if (p.body != BodyKind.Static || p.hp > 0f || p.Has(PieceFlags.Ghost) || p.Has(PieceFlags.Fragile) || p.Has(PieceFlags.Precarious)) continue;
                var o = Geometry.Outline(p);
                Geometry.Bounds(o, out var min, out var max);
                int x0 = Math.Max(0, (int)(min.x / cell)), x1 = Math.Min(w - 1, (int)(max.x / cell) + 1);
                int y0 = Math.Max(0, (int)(min.y / cell)), y1 = Math.Min(h - 1, (int)(max.y / cell) + 1);
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                        if (Geometry.PointInPoly(new V2((x + 0.5f) * cell, (y + 0.5f) * cell), o)) blocked[y * w + x] = true;
            }

            var seen = new bool[w * h];
            var queue = new Queue<int>();
            int sx = MathX.Clamp((int)(m.archer.x / cell), 0, w - 1), sy = MathX.Clamp((int)((m.archer.y + 1.4f) / cell), 0, h - 1);
            if (blocked[sy * w + sx]) return; // already reported as buried
            seen[sy * w + sx] = true;
            queue.Enqueue(sy * w + sx);
            while (queue.Count > 0)
            {
                int c = queue.Dequeue();
                int cx = c % w, cy = c / w;
                for (int d = 0; d < 4; d++)
                {
                    int nx = cx + (d == 0 ? 1 : d == 1 ? -1 : 0), ny = cy + (d == 2 ? 1 : d == 3 ? -1 : 0);
                    if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                    int n = ny * w + nx;
                    if (seen[n] || blocked[n]) continue;
                    seen[n] = true;
                    queue.Enqueue(n);
                }
            }

            bool Reach(V2 p)
            {
                int px = (int)(p.x / cell), py = (int)(p.y / cell);
                for (int dy = -3; dy <= 3; dy++)
                    for (int dx = -3; dx <= 3; dx++)
                    {
                        int x = px + dx, y = py + dy;
                        if (x >= 0 && y >= 0 && x < w && y < h && seen[y * w + x]) return true;
                    }
                return false;
            }

            foreach (var a in m.actors)
            {
                if (a.role == ActorRole.Civilian || a.role == ActorRole.Guard) continue;
                if (!Reach(a.pos + new V2(0f, 1f))) r.Error("Actor '" + a.id + "' (" + a.kind + ", " + a.role + ") at " + a.pos + " is sealed off: no open-air route from the archer.");
            }
            foreach (var p in m.pieces)
                if (p.Has(PieceFlags.Objective) && !Reach(p.pos)) r.Error("Objective piece '" + p.id + "' at " + p.pos + " is sealed off from the archer.");
            foreach (var s in m.switches)
                if (!Reach(s.pos + new V2(0f, 0.5f))) r.Error("Switch '" + s.id + "' at " + s.pos + " is sealed off from the archer.");
            foreach (var p in m.pickups)
                if (!Reach(p.pos)) r.Error(p.kind + " pickup at " + p.pos + " is sealed off from the archer.");
        }
    }
}
