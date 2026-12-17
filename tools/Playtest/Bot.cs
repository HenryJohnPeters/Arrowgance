using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using ArrowDynamics.Core;

namespace ArrowDynamics.Playtest
{
    /// <summary>One shot as a player would take it: wait, draw, loose, optionally steer in slow motion.</summary>
    public sealed class ShotPlan
    {
        public float wait = 1.5f;      // seconds of world time spent aiming first
        public float angle, draw;
        public Vector2? steerGoal;     // homing target while focusing
        public float steerStart;       // flight time at which to start holding
        public List<Vector2> route;    // or: waypoints to thread, from steerStart on
        internal int leg;              // flight state: next waypoint
        public string why = "";
        public bool lever;             // aimed at a mechanism, not a target: worth timing
        public float skip;             // seconds of aftermath before pressing "Next arrow" (0: wait for calm)
        /// <summary>A fresh copy (route included) that can be nudged or fired without touching this one.</summary>
        public ShotPlan Clone()
        {
            var c = (ShotPlan)MemberwiseClone();
            c.route = route != null ? new List<Vector2>(route) : null;
            c.leg = 0;
            return c;
        }

        public override string ToString() => $"{angle:0.0}° draw {draw:0.00}"
            + (route != null ? $" route {route.Count} legs@{steerStart:0.00}s via " + string.Join(" ", route.Select(w => $"({w.X:0},{w.Y:0})")) : steerGoal != null ? $" steer→({steerGoal.Value.X:0.0},{steerGoal.Value.Y:0.0})@{steerStart:0.00}s" : "")
            + (wait > 1.6f ? $" after {wait:0.0}s" : "") + (skip > 0f ? $" next arrow at +{skip:0.0}s" : "") + (why.Length > 0 ? " [" + why + "]" : "");
    }

    public static class Play
    {
        /// <summary>What the archer brings: set per mission (see Kit).</summary>
        public static Kit Kit = Kit.Base;
        public static ArrowStats BaseStats => Kit.stats;
        public static int Quiver(MissionDef def) => def.quiver + Kit.extraArrows;

        public static void StepFor(Sim s, float seconds) { int n = (int)(seconds / Sim.Dt); for (int i = 0; i < n && !s.failed; i++) s.Step(); }

        public static Vector2 Muzzle(Sim s, float angle) => Sim.V(s.def.archer) + new Vector2(0.15f, 1.3f) + Dir(angle) * 0.9f;
        public static Vector2 Dir(float deg) => new Vector2(MathF.Cos(deg * MathF.PI / 180f), MathF.Sin(deg * MathF.PI / 180f));

        /// <summary>Steering input the way a player would drag: towards the goal, held only while off course.</summary>
        public static FlightInput Steer(SimArrow a, ShotPlan p, ref bool holding)
        {
            var input = new FlightInput();
            if ((p.steerGoal == null && p.route == null) || a.flight.flightTime < p.steerStart || a.flight.focusLocked) { holding = false; return input; }
            Vector2 to;
            float tight = 1f;
            if (p.route != null)
            {
                // Pure pursuit: aim at a point a little ahead of us along the route.
                var pos = a.Position;
                int bestSeg = p.leg; float bestD = float.MaxValue, bestT = 0f;
                for (int i = p.leg; i < p.route.Count - 1 && i < p.leg + 3; i++)
                {
                    var s0 = p.route[i]; var seg = p.route[i + 1] - s0; float len2 = MathF.Max(seg.LengthSquared(), 1e-4f);
                    float t = Math.Clamp(Vector2.Dot(pos - s0, seg) / len2, 0f, 1f);
                    float d = Vector2.Distance(pos, s0 + seg * t);
                    if (d < bestD) { bestD = d; bestSeg = i; bestT = t; }
                }
                p.leg = bestSeg;
                float look = Math.Clamp(a.flight.Speed * 0.15f, 2.5f, 6f);
                int k = bestSeg; float tt = bestT; Vector2 aim = pos;
                while (true)
                {
                    var s0 = p.route[k]; var s1 = p.route[k + 1]; float len = Vector2.Distance(s0, s1);
                    float remain = len * (1f - tt);
                    if (look <= remain || k + 2 >= p.route.Count) { aim = Vector2.Lerp(s0, s1, Math.Min(1f, tt + look / MathF.Max(len, 1e-3f))); break; }
                    look -= remain; k++; tt = 0f;
                }
                to = aim - pos;
                tight = 0.6f;
                // Focus is scarce: a player lets the arrow fly while its own arc keeps to the way,
                // and holds only to make a turn.
                if (!holding && Stays(a, p)) return input;
            }
            else to = p.steerGoal.Value - a.Position;
            if (to.LengthSquared() < 0.25f) { holding = false; return input; }
            float want = MathF.Atan2(to.Y, to.X) * 180f / MathF.PI;
            float delta = MathX.DeltaAngle(a.flight.HeadingDeg, want);
            if (MathF.Abs(delta) > 6f * tight) holding = true; else if (MathF.Abs(delta) < 1.5f * tight) holding = false;
            if (!holding) return input;
            input.hold = true;
            input.steer = Sim.C(Vector2.Normalize(to));
            return input;
        }

        private static float DistToRoute(Vector2 q, ShotPlan p)
        {
            float best = float.MaxValue;
            for (int i = p.leg; i < p.route.Count - 1 && i < p.leg + 3; i++)
                best = MathF.Min(best, Geometry.DistToSegment(Sim.C(q), Sim.C(p.route[i]), Sim.C(p.route[i + 1])));
            return best;
        }

        /// <summary>
        /// Does the unsteered arc keep to the route for the next half second: clear of walls and
        /// within a couple of metres of the way? A player only holds to make a turn.
        /// </summary>
        private static bool Stays(SimArrow a, ShotPlan p)
        {
            var pos = a.Position; var v = Sim.V(a.flight.vel);
            var acc = new Vector2(0f, -Balance.Gravity * a.flight.gravityScale) + Sim.V(a.flight.windAccel);
            bool last = p.leg + 2 >= p.route.Count;
            float corridor = last ? 0.8f : 2.5f;
            if (DistToRoute(pos, p) > corridor) return false;
            for (int k = 1; k <= 10; k++)
            {
                float t = k * 0.05f;
                var q = pos + v * t + 0.5f * acc * t * t;
                if (DistToRoute(q, p) > corridor) return false;
                var solid = a.World.SolidAt(q);
                if (solid != null && !(solid is SimActor) && !(solid is ActorPart)) return false;
            }
            return true;
        }

        /// <summary>Fires and resolves a shot, including the aftermath (MissionSession: aim → flight → aftermath).</summary>
        public static SimArrow Fire(Sim s, ShotPlan p, ArrowType type = ArrowType.Standard)
        {
            StepFor(s, p.wait);
            if (s.failed || s.Complete) return null;
            var cause = s.score.BeginShot(type);
            var stats = BaseStats;
            var a = new SimArrow(s, type, Muzzle(s, p.angle), Dir(p.angle), ArrowFlight.LaunchSpeed(p.draw, stats.maxLaunchSpeed), stats, cause);
            s.NoteActivity(0.5f);
            bool holding = false;
            p.leg = 0;
            int guard = 0;
            while (a.Flying && guard++ < 4000)
            {
                var input = Steer(a, p, ref holding);
                bool focusing = input.hold && !a.flight.focusLocked && a.flight.focus > 0f;
                float real = focusing ? Sim.Dt / Balance.FocusTimeScale : Sim.Dt;
                a.Tick(Sim.Dt, real, input);
                if (a.flight.focusing) s.score.NoteFocus(real);
                s.Step();
            }
            s.score.EndShot(a.flight.distance);
            // MissionSession.SkipAftermath: the button does nothing in the first 0.6 s.
            Aftermath(s, p.skip > 0f ? MathF.Max(0.6f, p.skip) : 14f);
            return a;
        }

        public static void Aftermath(Sim s, float cap = 14f)
        {
            float start = s.time;
            while (true)
            {
                s.Step();
                float t = s.time - start;
                if (t > cap) break;
                if (t > 0.9f && s.IsCalm(s.Complete ? 0.5f : 0.9f)) break;
            }
        }

        /// <summary>Dry run: where does this shot first touch the world, without changing it.</summary>
        public static SimArrow Probe(Sim s, ShotPlan p)
        {
            var a = new SimArrow(s, ArrowType.Standard, Muzzle(s, p.angle), Dir(p.angle), ArrowFlight.LaunchSpeed(p.draw, BaseStats.maxLaunchSpeed), BaseStats, new Cause { shot = 99 }) { dryRun = true };
            bool holding = false;
            p.leg = 0;
            for (int i = 0; i < 900 && a.Flying; i++)
            {
                var input = Steer(a, p, ref holding);
                bool focusing = input.hold && !a.flight.focusLocked && a.flight.focus > 0f;
                a.Tick(Sim.Dt, focusing ? Sim.Dt / Balance.FocusTimeScale : Sim.Dt, input);
            }
            return a;
        }
    }

    public sealed class MissionResult
    {
        public MissionDef def;
        public bool solved, failed;
        public string failReason;
        public int shots, quiver, stars, score;
        public float time;
        public bool opt1, opt2;
        public readonly List<string> plans = new List<string>();
        public readonly List<string> log = new List<string>();
        public readonly List<string> idleIssues = new List<string>();
        public readonly List<string> unstable = new List<string>();
        public readonly List<string> optIssues = new List<string>();
        public int targetsLeft, objectivesLeft, captivesLeft;
        public double seconds;
        public string error;
        public List<ShotPlan> solution;
    }

    /// <summary>The automated player.</summary>
    public sealed class Bot
    {
        private readonly MissionDef _def;
        private readonly EraDef _era;
        private readonly List<ShotPlan> _committed = new List<ShotPlan>();
        private readonly Dictionary<string, int> _fails = new Dictionary<string, int>();
        public int candidatesPerShot = 6;
        public static bool Verbose;
        /// <summary>
        /// --want 1, 2 or 12: play for the mission's first and/or second optional as well as the win.
        /// Optionals add up across runs, so each one only has to be met in some winning run.
        /// </summary>
        public static string Want = "";
        private readonly List<OptionalDef> _want = new List<OptionalDef>();
        private readonly int _cap;

        public Bot(MissionDef def, EraDef era)
        {
            _def = def; _era = era;
            foreach (char c in Want) { int i = c - '1'; if (i >= 0 && i < def.optionals.Count) _want.Add(def.optionals[i]); }
            _cap = Play.Quiver(def);
            foreach (var o in _want) if (o.kind == OptKind.ArrowsAtMost) _cap = Math.Min(_cap, o.n);
        }

        private bool Wants(OptKind k) => _want.Any(o => o.kind == k);

        private static readonly float[] Waits = { 1.5f, 5f, 10f, 17f, 26f };
        private static readonly float[] DeepWaits = { 1.5f, 3f, 5f, 7.5f, 10f, 13f, 17f, 21f, 26f, 32f, 40f };
        /// <summary>--deep: more candidates, more moments, longer lever sweeps. Slow; for one mission at a time.</summary>
        public static bool Deep;

        /// <summary>A shot at something that acts on the world when struck, rather than at a target.</summary>
        private static bool IsLever(ShotPlan p) => p.lever;
        private static string GoalKey(string why) => why.Replace(" (steered)", "").Replace(" (routed)", "").Replace(" (lit)", "").Replace(" (portal)", "").Replace(" (timed)", "");

        private Sim Replay(List<ShotPlan> shots)
        {
            var s = new Sim(_def, _era);
            foreach (var p in shots) { Play.Fire(s, p); if (s.failed || s.Complete) break; }
            return s;
        }

        private float Progress(Sim s)
        {
            float v = (s.targetsTotal - s.targetsLeft) * 100f + (s.objectivesTotal - s.objectivesLeft) * 100f + (s.captivesTotal - s.captivesLeft) * 100f;
            if (s.boss != null && s.boss.Alive) v += (1f - s.boss.Health01) * 90f;
            // Wear on what still stands: an objective half burnt, a target half dead.
            foreach (var p in s.pieces) if (!p.destroyed && p.Has(PieceFlags.Objective) && p.maxHp > 0f) v += (1f - Math.Clamp(p.hp / p.maxHp, 0f, 1f)) * 50f;
            foreach (var a in s.actors) if (a.Alive && a.def.role == ActorRole.Target) v += (1f - a.Health01) * 50f;
            v -= s.score.stats.civiliansHarmed * 150f;
            if (s.failed) v -= 1000f;
            if (s.Complete) v += _want.Count == 0 || WantMet(s) ? 500f : _cap > s.score.stats.arrowsFired ? -250f : 300f;
            return v + WantBonus(s);
        }

        private bool WantMet(Sim s) => _want.All(o => Objectives.Met(o, s.score.stats, _def));

        /// <summary>Headway on the optionals being played for: each one counts like a kill, up to what it asks.</summary>
        private float WantBonus(Sim s)
        {
            var st = s.score.stats; float b = 0f;
            foreach (var o in _want)
                switch (o.kind)
                {
                    case OptKind.EnvironmentKills: b += 130f * Math.Min(st.environmentKills, o.n); break;
                    case OptKind.Headshots: b += 130f * Math.Min(st.headshots, o.n); break;
                    case OptKind.RicochetKills: b += 130f * Math.Min(st.ricochetKills, o.n); break;
                    case OptKind.MultiKill: b += 90f * Math.Min(st.bestMultiKill, o.n); break;
                    case OptKind.ChainReaction: b += 90f * Math.Min(st.bestChain, o.n); break;
                    case OptKind.CutRopes: b += 60f * Math.Min(st.ropesCut, o.n); break;
                    case OptKind.Pickups: b += 60f * Math.Min(st.pickups, o.n); break;
                    case OptKind.DestroyPieces: b += 20f * Math.Min(st.piecesDestroyed, o.n); break;
                    case OptKind.AllHostiles: b += 100f * Math.Min(st.kills, _def.CountHostiles()); break;
                    case OptKind.FindRelic: if (st.relicFound) b += 150f; break;
                    case OptKind.Distance: b += 150f * Math.Min(1f, st.longestShot / Math.Max(1, o.n)); break;
                    case OptKind.NoCivilianHarm: b -= 400f * st.civiliansHarmed; break;
                    case OptKind.SpareGuards: b -= 400f * st.guardKills; break;
                }
            return b;
        }

        // ------------------------------------------------------------------ goals
        private sealed class Goal { public Vector2 at; public object what; public float weight; public string label; }

        private List<Goal> Goals(Sim s)
        {
            var goals = new List<Goal>();
            var targets = s.actors.Where(a => a.Alive && !a.Escaped && (a.def.role == ActorRole.Target || a.def.role == ActorRole.Boss)).ToList();
            var captives = s.actors.Where(a => a.Alive && a.def.role == ActorRole.Hostage && !a.Freed).ToList();
            var guards = s.actors.Where(a => a.Alive && !a.Escaped && a.def.role == ActorRole.Guard).ToList();
            // Played for an optional that wants guards dead too: they are targets, and what falls on them counts.
            bool huntGuards = Wants(OptKind.AllHostiles) || Wants(OptKind.MultiKill) || Wants(OptKind.ChainReaction) || (Wants(OptKind.EnvironmentKills) && !Wants(OptKind.SpareGuards));
            // Played for kills by the world: shoot what falls, burns and blows up, not the people.
            float direct = Wants(OptKind.EnvironmentKills) || Wants(OptKind.ChainReaction) ? 0.3f : 1f;
            foreach (var a in huntGuards ? targets.Concat(guards) : targets)
            {
                float sc = a.info.scale, w = (a.def.role == ActorRole.Guard ? 0.9f : 1f) * direct;
                if (a.info.rig == Rig.Humanoid)
                {
                    goals.Add(new Goal { at = a.Position + new Vector2(0, 1.55f * sc), what = a, weight = 100 * w, label = a.def.kind + " head" });
                    goals.Add(new Goal { at = a.Position + new Vector2(0, 1.05f * sc), what = a, weight = 70 * w, label = a.def.kind + " body" });
                }
                else goals.Add(new Goal { at = a.Centre, what = a, weight = 80 * w, label = a.def.kind });
            }
            if (Wants(OptKind.FindRelic))
                foreach (var pk in s.pickups.Where(p => !p.taken && p.def.kind == PickupKind.Relic))
                    goals.Add(new Goal { at = Sim.V(pk.def.pos), what = pk, weight = 120, label = "relic" });
            if (huntGuards) targets = targets.Concat(guards).ToList();
            bool Threatens(Vector2 p, float r) => targets.Any(t => Vector2.Distance(t.Centre, p) < r) || s.pieces.Any(o => !o.destroyed && o.Has(PieceFlags.Objective) && Vector2.Distance(o.Position, p) < r);
            foreach (var r in s.ropes)
            {
                if (r.cut || r.def.chain) continue;
                var load = r.a != null && r.a.Dynamic ? r.a : r.b != null && r.b.Dynamic ? r.b : null;
                if (load == null && !Wants(OptKind.CutRopes)) continue;
                if (load == null)
                {
                    goals.Add(new Goal { at = Vector2.Lerp(r.EndB(s), r.EndA(s), 0.5f), what = r, weight = 95, label = "rope " + r.def.id });
                    continue;
                }
                var lp = load.Position;
                bool overTarget = targets.Any(t => MathF.Abs(t.Position.X - lp.X) < 3.5f && t.Position.Y < lp.Y) || s.pieces.Any(o => !o.destroyed && o.Has(PieceFlags.Objective) && MathF.Abs(o.Position.X - lp.X) < 3.5f && o.Position.Y < lp.Y);
                bool cage = load.occupants.Count > 0;
                // Several points along the rope: the low end is often the reachable one.
                foreach (float k in new[] { 0.5f, 0.2f, 0.8f })
                {
                    var at = Vector2.Lerp(r.EndB(s), r.EndA(s), k);
                    goals.Add(new Goal { at = at, what = r, weight = (cage ? 90 : overTarget ? 85 : Wants(OptKind.CutRopes) ? 95 : 25) - (k == 0.5f ? 0 : 1), label = "rope " + r.def.id + (cage ? " (cage)" : overTarget ? " (over target)" : "") });
                }
            }
            foreach (var p in s.pieces)
            {
                if (p.destroyed) continue;
                float rad = p.def.blastRadius > 0f ? p.def.blastRadius : 4f;
                if (p.Has(PieceFlags.Explosive)) goals.Add(new Goal { at = p.Position, what = p, weight = Threatens(p.Position, rad * 1.1f) ? 90 : Wants(OptKind.ChainReaction) ? 70 : 20, label = (p.def.skin ?? "explosive") });
                else if (p.Has(PieceFlags.Objective)) goals.Add(new Goal { at = p.Position, what = p, weight = 75, label = "objective " + (p.def.skin ?? p.def.mat.ToString()) });
                else if (p.Has(PieceFlags.Precarious) && !p.dropped && targets.Any(t => MathF.Abs(t.Position.X - p.Position.X) < 3f && t.Position.Y < p.Position.Y)) goals.Add(new Goal { at = p.Position, what = p, weight = 80, label = "precarious " + p.def.skin });
                // Uphill of something: it will roll there.
                else if (p.Has(PieceFlags.Precarious) && !p.dropped && p.def.shape == Shape.Circle && targets.Any(t => MathF.Abs(t.Position.X - p.Position.X) < 45f && t.Position.Y < p.Position.Y - 1f)) goals.Add(new Goal { at = p.Position, what = p, weight = 60 + p.Extent * 5f, label = "precarious " + p.def.skin + " (uphill)" });
                else if (p.occupants.Count > 0) goals.Add(new Goal { at = p.Position, what = p, weight = 50, label = "cage" });
                else if (p.Has(PieceFlags.Flammable) && Threatens(p.Position, 2.5f)) goals.Add(new Goal { at = p.Position, what = p, weight = 35, label = "flammable " + p.def.skin });
                else if (p.Dynamic && p.maxHp > 0f && targets.Any(t => MathF.Abs(t.Position.X - p.Position.X) < 2f && t.Position.Y < p.Position.Y - 1.5f)) goals.Add(new Goal { at = p.Position, what = p, weight = 40, label = "support/load " + p.def.skin });
                else if (WeakSupport(s, p) && targets.Any(t => Vector2.Distance(t.Position, p.Position) < 10f)) goals.Add(new Goal { at = p.Position, what = p, weight = 55, label = "weak support " + (p.def.skin ?? p.def.mat.ToString()) });
            }
            foreach (var sw in s.switches)
            {
                if (sw.def.kind == SwitchKind.PressurePlate || sw.locked || (sw.used && sw.def.oneShot)) continue;
                goals.Add(new Goal { at = sw.Position + new Vector2(0, sw.oy), what = sw, weight = sw.def.objective ? 100 : 60, label = "switch " + sw.def.kind });
            }
            return goals.OrderByDescending(g => g.weight).Take(24).ToList();
        }

        /// <summary>A breakable piece with something loose resting on it: a wedge, a prop, a rotten beam.</summary>
        internal static bool WeakSupport(Sim s, SimPiece p)
        {
            if (p.maxHp <= 0f || p.maxHp > 12f || p.def.shape == Shape.Circle) return false;
            var pc = p.Position; float top = pc.Y + p.def.size.y * 0.5f;
            foreach (var q in s.pieces)
            {
                if (q == p || q.destroyed || !q.Dynamic || q.def.shape == Shape.Circle) continue;
                var qc = q.Position;
                float gap = qc.Y - q.def.size.y * 0.5f - top;
                if (gap > -0.3f && gap < 0.6f && MathF.Abs(qc.X - pc.X) < (p.def.size.x + q.def.size.x) * 0.5f) return true;
            }
            return false;
        }

        private static bool TouchMatches(SimArrow a, Goal g)
        {
            if (g.what is SimPickup) return a.touches.Any(t => t.kind == "pickup" && t.what == g.what);
            foreach (var t in a.touches)
            {
                if (t.kind == "pickup" || t.kind == "lit" || t.kind == "portal") continue;
                if (t.what == g.what) return true;
                if (t.kind == "actor" && g.what is SimActor) return false;
                return false;
            }
            return false;
        }

        // ------------------------------------------------------------------ planning
        private List<ShotPlan> Candidates(Sim s, float wait)
        {
            var goals = Goals(s);
            var fan = new List<(ShotPlan plan, SimArrow arrow)>();
            for (float ang = -25f; ang <= 88f; ang += 1.5f)
                foreach (float draw in new[] { 0.35f, 0.5f, 0.65f, 0.8f, 0.9f, 1f })
                {
                    var p = new ShotPlan { angle = ang, draw = draw, wait = wait };
                    fan.Add((p, Play.Probe(s, p)));
                }
            var picks = new List<(ShotPlan plan, float value)>();
            Router router = null;
            // Goals already shot at for nothing drop down the list, so the next arrow tries something else.
            foreach (var g in goals) if (_fails.TryGetValue(g.label, out int n)) g.weight -= 35f * n;
            goals = goals.OrderByDescending(g => g.weight).ToList();
            foreach (var g in goals)
            {
                // Flammable goals: through the fire first, then onto the goal.
                if (g.what is SimPiece gp && gp.Has(PieceFlags.Flammable) && !gp.burning) Lit(s, g, fan, wait, ref router, picks);
                // Through a portal first, then steered from the far side.
                if (!picks.Any(x => x.plan.why.StartsWith(g.label))) Portalled(s, g, fan, wait, ref router, picks);
                // Direct, unsteered hits on this goal.
                var direct = fan.Where(f => TouchMatches(f.arrow, g)).ToList();
                if (direct.Count > 0 && !picks.Any(x => x.plan.why == g.label))
                {
                    // Closest to the aim point, and hard: a feeble lob barely scratches anything.
                    var best = direct.OrderBy(f => MathF.Abs(f.plan.angle - 30f) * 0.01f + Vector2.Distance(f.arrow.touches[0].at, g.at) + (1f - f.plan.draw) * 4f).First();
                    picks.Add((new ShotPlan { angle = best.plan.angle, draw = best.plan.draw, wait = wait, why = g.label }, g.weight + 10));
                    continue;
                }
                // Steered: start from the arcs that pass closest, home in during slow motion.
                if (picks.Any(x => x.plan.why.StartsWith(g.label))) continue;
                var near = fan.Select(f => (f, d: MinDist(f.arrow, g.at, out float tAt))).Where(x => x.d < 30f).OrderBy(x => x.d).Take(10);
                foreach (var (f, d) in near)
                {
                    MinDist(f.arrow, g.at, out float tClose);
                    // Start homing at several points along the arc: early for open sky, late to
                    // clear a lintel or a roof edge first.
                    foreach (float frac in new[] { 0.35f, 0.6f, 0.8f, 0.92f })
                    {
                        var p = new ShotPlan { angle = f.plan.angle, draw = f.plan.draw, wait = wait, steerGoal = g.at, steerStart = MathF.Max(0.12f, tClose * frac), why = g.label + " (steered)" };
                        var a = Play.Probe(s, p);
                        if (TouchMatches(a, g)) { picks.Add((p, g.weight)); goto nextGoal; }
                    }
                }
                // Routed: plan a way round the obstacles and thread it in slow motion.
                if (Routed(s, g, fan, wait, ref router, picks)) goto nextGoal;
                if (Verbose) Console.WriteLine($"      goal {g.label} at ({g.at.X:0.0},{g.at.Y:0.0}): no hit; closest arc {(near.Any() ? near.First().d : -1):0.00} m");
                nextGoal:;
            }
            // Levers: whatever acts on the world when struck (ropes, switches, rocks, kegs), not a target.
            foreach (var (plan, _) in picks)
            {
                string key = GoalKey(plan.why);
                var g = goals.FirstOrDefault(x => x.label == key);
                plan.lever = g != null && !(g.what is SimActor) && !(g.what is SimPiece op && op.Has(PieceFlags.Objective));
            }
            // One candidate per goal object, best first.
            var cands = picks.OrderByDescending(x => x.value).GroupBy(x => GoalKey(x.plan.why)).Select(g => g.First().plan).Take(candidatesPerShot).ToList();
            // Played for a long shot: the arcs that fly furthest, and a few plain long ones.
            if (Wants(OptKind.Distance))
            {
                foreach (var f in fan.OrderByDescending(f => f.arrow.flight.distance).Take(3)) cands.Add(new ShotPlan { angle = f.plan.angle, draw = f.plan.draw, wait = wait, why = "long shot" });
                foreach (float ang in new[] { 5f, 30f, 45f, 55f }) cands.Add(new ShotPlan { angle = ang, draw = 1f, wait = wait, why = "long shot" });
            }
            return cands;
        }

        /// <summary>Arcs that pass through a flame, steered (or routed) from there onto a flammable goal.</summary>
        private void Lit(Sim s, Goal g, List<(ShotPlan plan, SimArrow arrow)> fan, float wait, ref Router router, List<(ShotPlan plan, float value)> picks)
        {
            string why = g.label + " (lit)";
            if (picks.Any(x => x.plan.why == why)) return;
            var lit = fan.Select(f => (f, t: f.arrow.touches.FirstOrDefault(t => t.kind == "lit")))
                         .Where(x => x.t.kind != null && x.t.t < FirstContact(x.f.arrow) + Sim.Dt)
                         .Select(x => (x.f, x.t, d: MinDist(x.f.arrow, g.at, out _))).OrderBy(x => x.d).Take(8).ToList();
            foreach (var (f, t, d) in lit)
            {
                MinDist(f.arrow, g.at, out float tClose);
                foreach (float k in new[] { 0.05f, 0.4f, 0.7f })
                {
                    float start = t.t + 0.05f + MathF.Max(0f, tClose - t.t) * k;
                    var p = new ShotPlan { angle = f.plan.angle, draw = f.plan.draw, wait = wait, steerGoal = g.at, steerStart = start, why = why };
                    var a = Play.Probe(s, p);
                    if (TouchMatches(a, g) && a.touches.First(x => x.what == g.what).burning) { picks.Add((p, g.weight + 8)); return; }
                }
            }
            // Routed from the flame.
            router ??= new Router(s);
            foreach (var (f, t, d) in lit.Take(3))
            {
                var legs = router.Route(t.at, g.at, g.what);
                if (legs == null || legs.Count < 2) continue;
                var p = new ShotPlan { angle = f.plan.angle, draw = f.plan.draw, wait = wait, route = legs, steerStart = t.t + 0.05f, why = why };
                var a = Play.Probe(s, p);
                if (TouchMatches(a, g) && a.touches.First(x => x.what == g.what).burning) { picks.Add((p, g.weight + 6)); return; }
            }
        }

        /// <summary>Arcs that go through a portal, steered (or routed) from the far side onto the goal.</summary>
        private void Portalled(Sim s, Goal g, List<(ShotPlan plan, SimArrow arrow)> fan, float wait, ref Router router, List<(ShotPlan plan, float value)> picks)
        {
            string why = g.label + " (portal)";
            var through = fan.Select(f => (f, t: f.arrow.touches.FirstOrDefault(t => t.kind == "portal")))
                             .Where(x => x.t.kind != null && x.t.t < FirstContact(x.f.arrow) + Sim.Dt)
                             .GroupBy(x => x.t.what).SelectMany(gr => gr.OrderBy(x => MathF.Abs(x.f.plan.draw - 0.9f)).Take(3)).ToList();
            foreach (var (f, t) in through)
            {
                var exit = ((SimZone)t.what).partner.Centre;
                foreach (float k in new[] { 0.02f, 0.15f })
                {
                    var p = new ShotPlan { angle = f.plan.angle, draw = f.plan.draw, wait = wait, steerGoal = g.at, steerStart = t.t + k, why = why };
                    if (TouchMatches(Play.Probe(s, p), g)) { picks.Add((p, g.weight)); return; }
                }
                router ??= new Router(s);
                var legs = router.Route(exit, g.at, g.what);
                if (legs == null || legs.Count < 2) continue;
                var q = new ShotPlan { angle = f.plan.angle, draw = f.plan.draw, wait = wait, route = legs, steerStart = t.t + 0.02f, why = why };
                if (TouchMatches(Play.Probe(s, q), g)) { picks.Add((q, g.weight - 2)); return; }
            }
        }

        private bool Routed(Sim s, Goal g, List<(ShotPlan plan, SimArrow arrow)> fan, float wait, ref Router router, List<(ShotPlan plan, float value)> picks)
        {
            if (picks.Any(x => x.plan.why.StartsWith(g.label))) return true;
            router ??= new Router(s);
            var start = Sim.V(s.def.archer) + new Vector2(0.15f, 1.3f);
            var legs = router.Route(start, g.at, g.what);
            if (legs == null || legs.Count < 2) { if (Verbose) Console.WriteLine($"      goal {g.label}: no route"); return false; }
            // The route, a point every metre, with the distance along it.
            var dense = new List<(Vector2 p, float s, int leg)>();
            float acc = 0f;
            for (int i = 1; i < legs.Count; i++)
            {
                float len = Vector2.Distance(legs[i - 1], legs[i]);
                int n = Math.Max(1, (int)len);
                for (int k = 0; k < n; k++) dense.Add((Vector2.Lerp(legs[i - 1], legs[i], k / (float)n), acc + len * k / n, i));
                acc += len;
            }
            dense.Add((legs[^1], acc, legs.Count - 1));
            // Which plain arcs join the route furthest along it?
            var joins = new List<(ShotPlan plan, int at, float t, SimArrow arc)>();
            foreach (var f in fan)
            {
                float clean = FirstContact(f.arrow);
                for (int i = dense.Count - 1; i >= 1; i--)
                    if (MinDist(f.arrow, dense[i].p, out float t, clean) < 0.9f) { joins.Add((f.plan, i, t, f.arrow)); break; }
            }
            var tries = joins.OrderByDescending(j => j.at).ThenBy(j => MathF.Abs(j.plan.draw - 0.9f)).Take(4).ToList();
            // Fallback: loose straight down the first leg at full draw and steer from the bow.
            Vector2 first = legs[1] - legs[0];
            tries.Add((new ShotPlan { angle = MathF.Atan2(first.Y, first.X) * 180f / MathF.PI + 4f, draw = 1f }, 0, 0f, null));
            foreach (var (plan, at, t, arc) in tries)
            {
                foreach (float early in new[] { 0.85f, 0.6f })
                {
                    float steerAt = MathF.Max(0.05f, t * early);
                    // From where the arrow is when the hold begins, to the join, then the rest of the way.
                    var rest = new List<Vector2>();
                    if (arc != null) rest.Add(arc.path[Math.Min(arc.path.Count - 1, (int)(steerAt / Sim.Dt))]);
                    if (rest.Count == 0 || Vector2.Distance(rest[^1], dense[at].p) > 0.3f) rest.Add(dense[at].p);
                    for (int i = dense[at].leg; i < legs.Count; i++) if (Vector2.Distance(legs[i], rest[^1]) > 0.3f) rest.Add(legs[i]);
                    if (rest.Count < 2) continue;
                    var p = new ShotPlan { angle = plan.angle, draw = plan.draw, wait = wait, route = rest, steerStart = steerAt, why = g.label + " (routed)" };
                    var a = Play.Probe(s, p);
                    if (Verbose)
                    {
                        var hit = a.touches.FirstOrDefault(t => t.kind != "pickup" && t.kind != "lit" && t.kind != "portal");
                        string what = hit.kind == null ? "nothing" : hit.kind + (hit.what is SimPiece hp ? " " + (hp.def.skin ?? hp.def.mat.ToString()) : hit.what is SimActor ha ? " " + ha.def.kind : "") + $" at ({hit.at.X:0.0},{hit.at.Y:0.0})";
                        Console.WriteLine($"      route try {p} → {what}");
                    }
                    if (TouchMatches(a, g)) { picks.Add((p, g.weight - 3)); return true; }
                }
            }
            return false;
        }

        /// <summary>Flight time of the arrow's first real contact: past it, the arc is a ricochet, not a plan.</summary>
        private static float FirstContact(SimArrow a)
        {
            foreach (var t in a.touches) if (t.kind != "pickup" && t.kind != "lit" && t.kind != "portal") return t.t;
            return float.MaxValue;
        }

        private static float MinDist(SimArrow a, Vector2 p, out float atTime, float until = float.MaxValue)
        {
            float best = float.MaxValue; atTime = 0f;
            for (int i = 1; i < a.path.Count && i * Sim.Dt <= until + Sim.Dt; i++)
            {
                float d = Geometry.DistToSegment(Sim.C(p), Sim.C(a.path[i - 1]), Sim.C(a.path[i]));
                if (d < best) { best = d; atTime = i * Sim.Dt; }
            }
            return best;
        }

        /// <summary>The end-of-mission screen: solved, stars, what is left.</summary>
        public static void Grade(Sim current, MissionDef def, MissionResult res, int arrowsUsed)
        {
            if (current.Complete) current.score.Finish(Play.Quiver(def) - arrowsUsed, current.time);
            res.solved = current.Complete;
            res.failed = current.failed;
            res.failReason = current.failed ? current.failReason : current.Complete ? null : "out of arrows";
            res.shots = arrowsUsed;
            res.time = current.time;
            res.score = current.score.stats.score;
            res.targetsLeft = current.targetsLeft; res.objectivesLeft = current.objectivesLeft; res.captivesLeft = current.captivesLeft;
            if (res.solved)
            {
                res.opt1 = def.optionals.Count > 0 && Objectives.Met(def.optionals[0], current.score.stats, def);
                res.opt2 = def.optionals.Count > 1 && Objectives.Met(def.optionals[1], current.score.stats, def);
                res.stars = 1 + (res.opt1 ? 1 : 0) + (res.opt2 ? 1 : 0);
            }
        }

        public MissionResult Run()
        {
            var res = new MissionResult { def = _def, quiver = Play.Quiver(_def) };
            var sw = System.Diagnostics.Stopwatch.StartNew();
            Sim current = new Sim(_def, _era);
            int stalls = 0;
            for (int shot = 0; shot < _cap; shot++)
            {
                float baseValue = Progress(current);
                ShotPlan bestPlan = null; float bestValue = float.MinValue; Sim bestSim = null;
                var levers = new List<ShotPlan>();
                void Try(ShotPlan c)
                {
                    var trial = Replay(_committed);
                    Play.Fire(trial, c);
                    float v = Progress(trial) - baseValue - (c.steerGoal != null || c.route != null ? 2f : 0f) - (c.wait > 2f ? 3f + c.wait * 0.05f : 0f);
                    if (Verbose) Console.WriteLine($"    cand {c} → {v:0}");
                    if (v > bestValue) { bestValue = v; bestPlan = c; bestSim = trial; }
                }
                // A player waits for the moment: first now, then later and later while nothing good offers.
                if (Deep) candidatesPerShot = 12;
                foreach (float wait in Deep ? DeepWaits : Waits)
                {
                    if (bestValue >= 100f) break; // a real result: no need to wait longer
                    // Plan against the world as it will be when the shot is loosed.
                    var planning = Replay(_committed);
                    Play.StepFor(planning, wait);
                    if (planning.failed || planning.Complete) break;
                    var cands = Candidates(planning, wait);
                    if (Verbose) Console.WriteLine($"  shot {shot + 1} wait {wait}: goals [{string.Join(", ", Goals(planning).Select(g => g.label + ":" + g.weight))}]");
                    foreach (var c in cands)
                    {
                        Try(c);
                        if (IsLever(c) && !levers.Any(l => l.why == c.why)) levers.Add(c);
                    }
                }
                // Levers, ropes and loose rocks do their work when something is under them: the
                // same aim, loosed at each moment of the next forty-odd seconds.
                if (bestValue < 100f)
                    foreach (var l in levers.Take(Deep ? 10 : 5))
                        for (float wait = 2f; wait <= (Deep ? 70f : 46f) && bestValue < 100f; wait += Deep ? 1f : 1.5f)
                            { var t = l.Clone(); t.wait = wait; t.why = l.why + " (timed)"; t.lever = true; Try(t); }
                if (bestPlan == null)
                {
                    // Nothing hits anything useful: loose the flattest long shot and see what the world does.
                    bestPlan = new ShotPlan { angle = 20f, draw = 1f, why = "no viable shot found" };
                    bestSim = Replay(_committed); Play.Fire(bestSim, bestPlan);
                    bestValue = Progress(bestSim) - baseValue;
                }
                _committed.Add(bestPlan);
                if (bestValue <= 0f)
                {
                    string key = GoalKey(bestPlan.why);
                    _fails[key] = _fails.TryGetValue(key, out int f) ? f + 1 : 1;
                }
                current = bestSim;
                res.plans.Add($"shot {shot + 1}: {bestPlan}  → Δ{bestValue:0}");
                if (current.Complete || current.failed) break;
                stalls = bestValue <= 0f ? stalls + 1 : 0;
            }
            Grade(current, _def, res, _committed.Count);
            if (res.solved) res.solution = new List<ShotPlan>(_committed);
            res.log.AddRange(current.log);
            res.seconds = sw.Elapsed.TotalSeconds;
            return res;
        }
    }

    /// <summary>Checks a level does not break before the player touches it.</summary>
    public static class Idle
    {
        /// <summary>Cargo placed on a moving vehicle is meant to travel with it.</summary>
        public static int TraceFrames = 20;
        private static bool OnMover(Sim s, SimPiece p) => !string.IsNullOrEmpty(p.def.on) && s.pieces.Any(c => c.def.id == p.def.on && c.mover != null);

        public static void Check(MissionDef def, EraDef era, MissionResult res)
        {
            // 1. As built, for 8 seconds (bodies start asleep, as in the runtime).
            var s = new Sim(def, era);
            var start = s.pieces.Where(p => p.Dynamic).ToDictionary(p => p, p => p.body.GetPosition());
            if (Bot.Verbose && Sim.TraceCollisions)
                for (int i = 0; i < TraceFrames; i++)
                {
                    Play.StepFor(s, 1f / 60f);
                    if (i % 6 != 5) continue;
                    foreach (var p in s.pieces) if (p.body != null && p.carrier == null && !p.destroyed && (p.body.LinearVelocity.Length() > 0.3f || (i == 11 && p.Dynamic)))
                        Console.WriteLine($"    t{s.time:0.000} {p.def.skin ?? p.def.mat.ToString()}@({p.def.pos.x:0.0},{p.def.pos.y:0.0}) v=({p.body.LinearVelocity.X:0.00},{p.body.LinearVelocity.Y:0.00}) awake={p.body.IsAwake} pos=({p.body.GetPosition().X:0.00},{p.body.GetPosition().Y:0.00})");
                    foreach (var a in s.actors) if (a.body.LinearVelocity.Length() > 0.01f) Console.WriteLine($"    t{s.time:0.000} actor {a.def.kind} v=({a.body.LinearVelocity.X:0.00},{a.body.LinearVelocity.Y:0.00}) pos=({a.body.GetPosition().X:0.00},{a.body.GetPosition().Y:0.00})");
                }
            Play.StepFor(s, 8f);
            foreach (var a in s.actors)
            {
                if (a.def.behaviour == Behaviour.March) continue;
                if (!a.Alive) res.idleIssues.Add($"{a.def.kind} ({a.def.role}) died before the player did anything");
                else if (a.Ragdolled) res.idleIssues.Add($"{a.def.kind} ({a.def.role}) was knocked down before the player did anything");
            }
            foreach (var p in s.pieces)
            {
                if (p.destroyed && p.Has(PieceFlags.Objective)) res.idleIssues.Add($"objective {p.def.skin ?? p.def.mat.ToString()} destroyed by itself");
                else if (p.destroyed) res.idleIssues.Add($"{p.def.skin ?? p.def.mat.ToString()} at ({p.def.pos.x:0},{p.def.pos.y:0}) destroyed by itself");
                else if (start.TryGetValue(p, out var p0) && p.Dynamic && Vector2.Distance(p.body.GetPosition(), p0) > 0.75f && p.mover == null && !OnMover(s, p))
                    res.idleIssues.Add($"{p.def.skin ?? p.def.mat.ToString()} at ({p.def.pos.x:0},{p.def.pos.y:0}) moved {Vector2.Distance(p.body.GetPosition(), p0):0.0} m by itself");
            }
            if (s.failed) res.idleIssues.Add("mission failed by itself after " + s.time.ToString("0.0") + " s: " + s.failReason);
            foreach (var line in s.log) if (line.Contains("EXPLOSION")) res.idleIssues.Add("explosion with no player input: " + line);
            if (Bot.Verbose) foreach (var line in s.log) Console.WriteLine("    idle log: " + line);

            // 2. Everything woken at once: what collapses as soon as it is nudged?
            var w = new Sim(def, era);
            foreach (var p in w.pieces) if (p.Dynamic) p.body.IsAwake = true;
            var start2 = w.pieces.Where(p => p.Dynamic).ToDictionary(p => p, p => p.body.GetPosition());
            Play.StepFor(w, 3f);
            foreach (var p in w.pieces)
            {
                if (!start2.TryGetValue(p, out var p0) || p.mover != null || (OnMover(w, p) && !p.destroyed)) continue;
                if (w.hinges.Any(h => h.a == p && h.def.motorSpeed != 0f) && !p.destroyed) continue; // driven by a motor
                bool hanging = w.ropes.Any(r => r.a == p || r.b == p) || w.hinges.Any(h => h.a == p);
                float moved = p.destroyed ? 99f : Vector2.Distance(p.body.GetPosition(), p0);
                if (moved > (hanging ? 1.5f : 0.6f)) res.unstable.Add($"{p.def.skin ?? p.def.mat.ToString()} at ({p.def.pos.x:0.0},{p.def.pos.y:0.0}) {(p.destroyed ? "broke" : "moved " + moved.ToString("0.0") + " m")} once disturbed");
            }
            foreach (var a in w.actors) if (a.def.behaviour != Behaviour.March && !a.Alive) res.unstable.Add($"{a.def.kind} ({a.def.role}) died once the scene was disturbed");

            // 3. Marches, left alone for up to three minutes: every route should be walkable, with no
            //    wall across it and no drop in it, and nobody should die on the way.
            if (s.actors.Any(a => a.def.behaviour == Behaviour.March))
            {
                var mr = new Sim(def, era);
                var props0 = mr.pieces.Where(p => p.Dynamic && p.def.skin != null).ToDictionary(p => p, p => p.body.GetPosition());
                for (float t = 0f; t < 180f && !mr.failed && !mr.Complete; t += 1f) Play.StepFor(mr, 1f);
                foreach (var kv in props0)
                {
                    if (kv.Key.mover != null || kv.Key.carrier != null || kv.Key.def.on != null || w.hinges.Any(h => h.def.pieceA == kv.Key.def.id) || w.ropes.Any(r => r.def.pieceA == kv.Key.def.id || r.def.pieceB == kv.Key.def.id)) continue;
                    float moved = kv.Key.destroyed ? 99f : Vector2.Distance(kv.Key.body.GetPosition(), kv.Value);
                    if (moved > 1f && !res.idleIssues.Any(l => l.Contains($"({kv.Key.def.pos.x:0},{kv.Key.def.pos.y:0})")))
                        res.idleIssues.Add($"{kv.Key.def.skin} at ({kv.Key.def.pos.x:0.0},{kv.Key.def.pos.y:0.0}) {(kv.Key.destroyed ? "broken" : "shoved " + moved.ToString("0.0") + " m")} by the march: it is in the way");
                }
                if (Bot.Verbose) foreach (var line in mr.log) Console.WriteLine("    march log: " + line);
                foreach (var line in mr.log.Where(l => l.Contains("halts at a ")).Take(3)) res.idleIssues.Add("march route is blocked: " + line);
                foreach (var a in mr.actors.Where(a => a.def.behaviour == Behaviour.March))
                {
                    if (a.Escaped) continue;
                    if (!a.Alive) res.idleIssues.Add($"marching {a.def.kind} ({a.def.role}) died on the way, untouched");
                    else if (!mr.failed && !mr.Complete && Math.Abs(a.Position.X - a.def.exitX) > 2f)
                        res.idleIssues.Add($"marching {a.def.kind} ({a.def.role}) stuck at ({a.Position.X:0.0},{a.Position.Y:0.0}) after {mr.time:0} s, short of {a.def.exitX:0}");
                }
            }
        }
    }
}
