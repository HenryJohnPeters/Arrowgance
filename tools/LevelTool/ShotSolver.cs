using System;
using System.Collections.Generic;
using ArrowDynamics.Core;

namespace ArrowDynamics.Tools
{
    /// <summary>
    /// Balancing aid: fires a fan of unsteered, base-stat arrows from the archer using the real
    /// flight model, against terrain only, and reports which objectives a plain arc can reach.
    /// Indirect solutions (ropes, explosives) count when the arc reaches the thing that sets them off.
    /// </summary>
    public static class ShotSolver
    {
        public struct Report
        {
            public int objectives, direct;
            public float bestRange;
            public List<string> steerOnly;
        }

        public static Report Solve(MissionDef m)
        {
            var solids = new List<V2[]>();
            foreach (var t in m.terrain) if (!t.backdrop) solids.Add(t.pts);
            var stats = ArrowStats.Default;
            V2 origin = m.archer + new V2(0.5f, 1.4f);

            // Points that matter: targets, boss, captives' cages, objective pieces/switches, and anything wired.
            var goals = new List<(string name, V2 p, float r)>();
            foreach (var a in m.actors)
                if (a.role == ActorRole.Target || a.role == ActorRole.Boss) goals.Add((a.kind, a.pos + new V2(0f, 1.1f), 0.6f));
            foreach (var p in m.pieces)
                if (p.Has(PieceFlags.Objective) || (p.Has(PieceFlags.Cage) && m.actors.Exists(a => a.on == p.id))) goals.Add((p.skin ?? "piece", p.pos, Math.Max(0.5f, Math.Min(p.size.x, p.size.y) * 0.5f)));
            foreach (var s in m.switches) if (s.objective) goals.Add(("switch", s.pos + new V2(0f, 0.5f), 0.6f));

            // Triggers that can complete a goal indirectly: ropes, explosives, levers.
            var triggers = new List<(V2 a, V2 b)>();
            foreach (var r in m.ropes) if (!r.chain) triggers.Add((r.a, r.b));
            foreach (var p in m.pieces) if (p.Has(PieceFlags.Explosive) || p.Has(PieceFlags.Precarious)) triggers.Add((p.pos, p.pos));
            foreach (var s in m.switches) if (s.kind != SwitchKind.PressurePlate) triggers.Add((s.pos + new V2(0f, 0.5f), s.pos + new V2(0f, 0.5f)));

            var reached = new bool[goals.Count];
            bool anyTrigger = false;
            float bestRange = 0f;
            var path = new List<V2>(600);
            for (float ang = -30f; ang <= 88f; ang += 1f)
                for (float draw = 0.3f; draw <= 1.001f; draw += 0.1f)
                {
                    var f = new ArrowFlight();
                    f.Launch(origin, V2.FromAngle(ang), ArrowFlight.LaunchSpeed(draw, stats.maxLaunchSpeed), stats);
                    f.windAccel = m.wind;
                    path.Clear();
                    V2 prev = f.pos;
                    for (int step = 0; step < 900 && f.alive; step++)
                    {
                        f.Step(1f / 60f, 1f / 60f, default);
                        f.windAccel = m.wind;
                        bool hit = false;
                        foreach (var poly in solids) if (Geometry.SegPoly(prev, f.pos, poly, out _, out _)) { hit = true; break; }
                        if (f.pos.x < -5f || f.pos.x > m.size.x + 5f || f.pos.y < -5f) hit = true;
                        for (int g = 0; g < goals.Count; g++)
                            if (!reached[g] && Geometry.DistToSegment(goals[g].p, prev, f.pos) <= goals[g].r) reached[g] = true;
                        foreach (var t in triggers)
                            if (Geometry.DistToSegment(t.a, prev, f.pos) < 0.7f || (t.a != t.b && Geometry.SegSeg(prev, f.pos, t.a, t.b, out _))) anyTrigger = true;
                        prev = f.pos;
                        if (hit) break;
                    }
                    bestRange = Math.Max(bestRange, f.pos.x - origin.x);
                }

            var rep = new Report { objectives = goals.Count, bestRange = bestRange, steerOnly = new List<string>() };
            for (int g = 0; g < goals.Count; g++) { if (reached[g]) rep.direct++; else rep.steerOnly.Add(goals[g].name); }
            if (anyTrigger) rep.steerOnly.Add("(a trigger is reachable)");
            return rep;
        }
    }
}
