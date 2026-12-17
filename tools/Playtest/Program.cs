using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using ArrowDynamics.Content;
using ArrowDynamics.Core;

namespace ArrowDynamics.Playtest
{
    public static class Program
    {
        //   dotnet tools/Playtest/bin/Release/net8.0/Playtest.dll <play|idle|mech|...> [all|Era|missionId ...] [flags]
        //   Every command and flag: docs/PLAYTEST.md.
        public static int Main(string[] args)
        {
            ContentRegistry.EnsureLoaded();
            Bot.Verbose = args.Contains("--verbose");
            Record = args.Contains("--record");
            Bot.Deep = args.Contains("--deep");
            Bot.Want = Arg(args, "--want") ?? "";
            KitName = Arg(args, "--kit") ?? "base";
            Sim.TraceCollisions = args.Contains("--trace"); if (args.Contains("--trace")) Idle.TraceFrames = 90;
            string cmd = args.Length > 0 ? args[0] : "play";
            if (cmd == "reach")
            {
                // How far away are the things a player must hit, against how far a plain arrow flies?
                int beyond = 0, total = 0;
                foreach (var m in Select(args.Skip(1).Where(a => !a.StartsWith("--")).ToArray()))
                {
                    var s = new Sim(m, EraCatalog.Get(m.eraId));
                    float reach = 0f;
                    for (float ang = 0f; ang <= 80f; ang += 2f)
                    {
                        var a = Play.Probe(s, new ShotPlan { angle = ang, draw = 1f });
                        if (a.path.Count > 0) reach = MathF.Max(reach, a.path[^1].X - m.archer.x);
                    }
                    var pts = m.actors.Where(a => a.role == ActorRole.Target || a.role == ActorRole.Boss || a.role == ActorRole.Hostage).Select(a => a.pos.x)
                        .Concat(m.pieces.Where(p => p.Has(PieceFlags.Objective)).Select(p => p.pos.x)).Select(x => x - m.archer.x).ToList();
                    float far = pts.Count > 0 ? pts.Max() : 0f, near = pts.Count > 0 ? pts.Min() : 0f;
                    int over = pts.Count(d => d > reach);
                    beyond += over; total += pts.Count;
                    Console.WriteLine($"{m.id,-15} reach {reach,5:0} m   goals {near,4:0}..{far,4:0} m   beyond plain reach: {over}/{pts.Count}   boosts {m.pickups.Count(p => p.kind == PickupKind.Boost)}");
                }
                Console.WriteLine($"TOTAL beyond plain reach: {beyond}/{total}");
                return 0;
            }
            if (cmd == "fly")
            {
                // fly <mission> <angle> <draw> <steerStart> x y [x y ...]: trace a routed shot.
                var m = Select(new[] { args[1] })[0];
                var s = new Sim(m, EraCatalog.Get(m.eraId));
                var n = args.Skip(2).Where(a => !a.StartsWith("--")).Select(float.Parse).ToArray();
                var route = new List<Vector2>();
                for (int i = 3; i + 1 < n.Length; i += 2) route.Add(new Vector2(n[i], n[i + 1]));
                var p = new ShotPlan { angle = n[0], draw = n[1], steerStart = n[2], route = route.Count >= 2 ? route : null, steerGoal = route.Count == 1 ? route[0] : null };
                Play.StepFor(s, 1.5f);
                var a = new SimArrow(s, ArrowType.Standard, Play.Muzzle(s, p.angle), Play.Dir(p.angle), ArrowFlight.LaunchSpeed(p.draw, Play.BaseStats.maxLaunchSpeed), Play.BaseStats, new Cause { shot = 99 }) { dryRun = true };
                bool holding = false; int k = 0;
                while (a.Flying && k++ < 2000)
                {
                    var input = Play.Steer(a, p, ref holding);
                    bool focusing = input.hold && !a.flight.focusLocked && a.flight.focus > 0f;
                    a.Tick(Sim.Dt, focusing ? Sim.Dt / Balance.FocusTimeScale : Sim.Dt, input);
                    if (k % 3 == 0 || !a.Flying) Console.WriteLine($"t {a.flight.flightTime:0.00} pos ({a.Position.X:0.0},{a.Position.Y:0.0}) v {a.flight.Speed:0.0} hdg {a.flight.HeadingDeg:0} hold {input.hold} focus {a.flight.focus:0.00} leg {p.leg}");
                }
                foreach (var t in a.touches) Console.WriteLine($"touch {t.kind} at ({t.at.X:0.0},{t.at.Y:0.0})");
                return 0;
            }
            if (cmd == "pull")
            {
                // pull <mission> <trigger label part> [--at seconds] [--then seconds]
                var m = Select(new[] { args[1] })[0];
                Mech.Pull(m, EraCatalog.Get(m.eraId), args[2], float.Parse(Arg(args, "--at") ?? "1"), float.Parse(Arg(args, "--then") ?? "0"));
                return 0;
            }
            if (cmd == "break")
            {
                // break <mission> <x> <y>: destroy the piece nearest a point, as a perfect arrow would, and watch.
                var m = Select(new[] { args[1] })[0];
                var s = new Sim(m, EraCatalog.Get(m.eraId));
                var at = new Vector2(float.Parse(args[2]), float.Parse(args[3]));
                Play.StepFor(s, 1f);
                var victim = s.pieces.Where(p => !p.destroyed).OrderBy(p => Vector2.Distance(p.Position, at)).First();
                Console.WriteLine($"breaking {victim.def.id} {victim.def.skin ?? victim.def.mat.ToString()} at ({victim.Position.X:0.0},{victim.Position.Y:0.0})");
                s.Break(victim, new Cause { shot = 1 });
                Play.Aftermath(s);
                foreach (var p in s.pieces.Where(p => !p.destroyed && Vector2.Distance(p.Position, Sim.V(p.def.pos)) > 0.3f))
                    Console.WriteLine($"   moved {p.def.id} {p.def.skin ?? p.def.mat.ToString()}: ({p.def.pos.x:0.0},{p.def.pos.y:0.0}) → ({p.Position.X:0.0},{p.Position.Y:0.0}) rot {(p.carrier == null && p.body != null ? p.body.GetAngle() * 57.3f : 0f):0}° cause {p.cause.shot}+{p.cause.links}");
                foreach (var act in s.actors) Console.WriteLine($"   actor {act.def.kind} {(act.Alive ? $"alive hp {act.hp:0}" : "DEAD")} at ({act.Position.X:0.0},{act.Position.Y:0.0})");
                Console.WriteLine(string.Join("\n", s.log));
                return 0;
            }
            if (cmd == "shot")
            {
                // shot <mission> <angle> <draw> [<angle> <draw> ...]: fire plain shots and watch what moves.
                var m = Select(new[] { args[1] })[0];
                var s = new Sim(m, EraCatalog.Get(m.eraId));
                var nums = args.Skip(2).Where(a => !a.StartsWith("--") && a != Arg(args, "--wait")).Select(float.Parse).ToArray();
                for (int i = 0; i + 1 < nums.Length; i += 2)
                {
                    var a = Play.Fire(s, new ShotPlan { angle = nums[i], draw = nums[i + 1], wait = float.Parse(Arg(args, "--wait") ?? "1.5") });
                    Console.WriteLine($"shot {nums[i]}° {nums[i + 1]}: {(a == null ? "not fired" : string.Join(", ", a.touches.Select(t => $"{t.kind} {(t.what is SimPiece tp ? tp.def.skin ?? tp.def.mat.ToString() : t.what is SimActor ta ? ta.def.kind : "")} ({t.at.X:0.0},{t.at.Y:0.0})")))}");
                    foreach (var p in s.pieces.Where(p => !p.destroyed && Vector2.Distance(p.Position, Sim.V(p.def.pos)) > 0.3f))
                        Console.WriteLine($"   moved {p.def.id} {p.def.skin ?? p.def.mat.ToString()}: ({p.def.pos.x:0.0},{p.def.pos.y:0.0}) → ({p.Position.X:0.0},{p.Position.Y:0.0}) rot {(p.carrier == null && p.body != null ? p.body.GetAngle() * 57.3f : 0f):0}° cause {p.cause.shot}+{p.cause.links}");
                    foreach (var act in s.actors) Console.WriteLine($"   actor {act.def.kind} {(act.Alive ? $"alive hp {act.hp:0}" : "DEAD")} at ({act.Position.X:0.0},{act.Position.Y:0.0})");
                }
                Console.WriteLine(string.Join("\n", s.log));
                Console.WriteLine(s.Complete ? "COMPLETE" : s.failed ? "FAILED " + s.failReason : "not complete");
                return 0;
            }
            if (cmd == "try")
            {
                // try <mission> <solution.json>: replay a hand-written shot script and show what it does.
                var m = Select(new[] { args[1] })[0];
                var r = Solutions.Verify(m, EraCatalog.Get(m.eraId), args[2]);
                Console.WriteLine(Line(r, "play"));
                foreach (var p in r.plans) Console.WriteLine("  " + p);
                foreach (var l in r.log) Console.WriteLine("   " + l);
                Console.WriteLine($"left: targets {r.targetsLeft}, objectives {r.objectivesLeft}, captives {r.captivesLeft}");
                if (r.solved) Console.WriteLine($"optional 1 ({(m.optionals.Count > 0 ? Objectives.Describe(m.optionals[0]) : "-")}): {(r.opt1 ? "met" : "missed")}; optional 2 ({(m.optionals.Count > 1 ? Objectives.Describe(m.optionals[1]) : "-")}): {(r.opt2 ? "met" : "missed")}");
                return r.solved ? 0 : 1;
            }
            if (cmd == "robust")
            {
                // robust <mission ...> [--file f.json]: nudge each recorded shot and count the wins.
                string file = Arg(args, "--file");
                foreach (var m in Select(args.Skip(1).Where(a => !a.StartsWith("--") && a != file).ToArray()))
                {
                    var sol = file != null ? Solutions.LoadFile(file) : Solutions.Load(m.id);
                    if (sol == null) { Console.WriteLine($"{m.id}: no recorded solution"); continue; }
                    var era = EraCatalog.Get(m.eraId);
                    if (!Solutions.Wins(m, era, sol)) { Console.WriteLine($"{m.id}: the recorded shots do not win"); continue; }
                    var lines = Solutions.Robust(m, era, sol, out int w, out int t);
                    Console.WriteLine($"{m.id}: {w}/{t} nudged shots still win ({100 * w / Math.Max(1, t)}%)");
                    foreach (var l in lines) Console.WriteLine("  " + l);
                }
                return 0;
            }
            if (cmd == "settle")
            {
                // settle <mission>: wake everything, let it come to rest, and print where loose pieces end
                // up, so a level can place them there in the first place.
                foreach (var m in Select(args.Skip(1).Where(a => !a.StartsWith("--")).ToArray()))
                {
                    var s = new Sim(m, EraCatalog.Get(m.eraId));
                    foreach (var p in s.pieces) if (p.Dynamic) p.body.IsAwake = true;
                    var start = s.pieces.Where(p => p.Dynamic).ToDictionary(p => p, p => p.body.GetPosition());
                    Play.StepFor(s, 6f);
                    foreach (var (p, p0) in start)
                    {
                        if (p.destroyed) { Console.WriteLine($"{m.id} {p.def.id} {p.def.skin ?? p.def.mat.ToString()} broke"); continue; }
                        var q = p.body.GetPosition();
                        if (Vector2.Distance(q, p0) < 0.1f) continue;
                        Console.WriteLine($"{m.id} {p.def.id} {p.def.skin ?? p.def.mat.ToString()} def ({p.def.pos.x:0.00},{p.def.pos.y:0.00}) body ({p0.X:0.00},{p0.Y:0.00}) → ({q.X:0.00},{q.Y:0.00}) rot {p.body.GetAngle() * 57.2958f:0.0}°, moved {Vector2.Distance(q, p0):0.00} m");
                    }
                }
                return 0;
            }
            if (cmd == "fan")
            {
                // Where plain shots land: furthest reach per draw, and what each first touches.
                foreach (var m in Select(args.Skip(1).Where(a => !a.StartsWith("--")).ToArray()))
                {
                    var s = new Sim(m, EraCatalog.Get(m.eraId));
                    foreach (float draw in new[] { 0.5f, 0.8f, 1f })
                    {
                        float best = 0f; string what = "";
                        for (float ang = -10f; ang <= 85f; ang += 1f)
                        {
                            var a = Play.Probe(s, new ShotPlan { angle = ang, draw = draw });
                            float x = a.path.Count > 0 ? a.path[^1].X : 0f;
                            if (x > best) { best = x; what = $"{ang}° → {(a.touches.Count > 0 ? a.touches[0].kind : "none")} at ({a.path[^1].X:0},{a.path[^1].Y:0})"; }
                        }
                        Console.WriteLine($"{m.id} draw {draw}: furthest x {best:0} ({what})");
                    }
                }
                return 0;
            }
            string outDir = Arg(args, "--out") ?? "playtest-out";
            string report = Arg(args, "--report");
            var missions = Select(args.Skip(1).Where(a => !a.StartsWith("--") && a != outDir && a != report && a != Bot.Want).ToArray());
            Directory.CreateDirectory(outDir);
            var results = new ConcurrentDictionary<string, MissionResult>();
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int done = 0;

            // Box2DSharp keeps shared static state, so worlds cannot be stepped on parallel threads.
            // Several missions run as shards in child processes instead, merged here.
            string shard = Arg(args, "--shard");
            int shards = Math.Min(Environment.ProcessorCount, missions.Count);
            if (shard == null && shards > 1 && !args.Contains("--serial"))
            {
                string tmp = Path.Combine(outDir, ".shards");
                Directory.CreateDirectory(tmp);
                var self = System.Reflection.Assembly.GetEntryAssembly().Location;
                var procs = new List<System.Diagnostics.Process>();
                for (int k = 0; k < shards; k++)
                {
                    var psi = new System.Diagnostics.ProcessStartInfo("dotnet") { RedirectStandardOutput = true, UseShellExecute = false };
                    psi.ArgumentList.Add(self);
                    foreach (var a in args) if (a != "--report" && a != report) psi.ArgumentList.Add(a);
                    psi.ArgumentList.Add("--shard"); psi.ArgumentList.Add($"{k}/{shards}");
                    psi.ArgumentList.Add("--json"); psi.ArgumentList.Add(tmp);
                    var pr = System.Diagnostics.Process.Start(psi);
                    pr.OutputDataReceived += (_, e) =>
                    {
                        if (e.Data == null || !e.Data.StartsWith("[")) return;
                        int n = System.Threading.Interlocked.Increment(ref done);
                        lock (Console.Out) Console.WriteLine($"[{n}/{missions.Count}]" + e.Data.Substring(e.Data.IndexOf(']') + 1));
                    };
                    pr.BeginOutputReadLine();
                    procs.Add(pr);
                }
                foreach (var pr in procs) pr.WaitForExit();
                foreach (var m in missions)
                {
                    string f = Path.Combine(tmp, m.id + ".json");
                    var r = File.Exists(f) ? System.Text.Json.JsonSerializer.Deserialize<MissionResult>(File.ReadAllText(f), Json) : new MissionResult { error = "shard produced no result" };
                    r.def = m;
                    results[m.id] = r;
                }
                Directory.Delete(tmp, true);
            }
            else
            {
                var mine = missions;
                if (shard != null)
                {
                    int k = int.Parse(shard.Split('/')[0]), n = int.Parse(shard.Split('/')[1]);
                    mine = missions.Where((m, i) => i % n == k).ToList();
                }
                string json = Arg(args, "--json");
                foreach (var m in mine) Run(m, cmd, outDir, json, results, ref done, missions.Count);
                if (shard != null) return 0;
            }
            var ordered = missions.Select(m => results[m.id]).ToList();
            string summary = Summary(ordered, cmd, sw.Elapsed);
            Console.WriteLine();
            Console.WriteLine(summary.Split("\n## Missions")[0]);
            if (report != null) File.WriteAllText(report, summary);
            // --strict (for CI): a level that misbehaves untouched, or a crash, fails the run.
            // "Disturbed" settling is reported but tolerated: see docs/PLAYTEST.md.
            // With verify, a mission whose recorded win no longer wins (or has none) fails too.
            // So does a recorded optional run that no longer meets its optional.
            bool Bad(MissionResult r) => r.error != null || r.idleIssues.Count > 0 || (cmd == "verify" && (!r.solved || r.optIssues.Count > 0));
            if (args.Contains("--strict") && ordered.Any(Bad))
            {
                foreach (var r in ordered.Where(Bad))
                    Console.Error.WriteLine($"{r.def.id}: {r.error ?? (r.idleIssues.Count > 0 ? string.Join("; ", r.idleIssues) : !r.solved ? r.failReason : string.Join("; ", r.optIssues))}");
                return 1;
            }
            return 0;
        }

        private static readonly System.Text.Json.JsonSerializerOptions Json = new System.Text.Json.JsonSerializerOptions { IncludeFields = true, PreferredObjectCreationHandling = System.Text.Json.Serialization.JsonObjectCreationHandling.Populate };

        private static void Run(MissionDef m, string cmd, string outDir, string json, ConcurrentDictionary<string, MissionResult> results, ref int done, int total)
        {
            {
                var era = EraCatalog.Get(m.eraId);
                MissionResult r;
                try
                {
                    if (cmd == "mech") { r = new MissionResult { def = m }; Mech.Audit(m, era, r); }
                    else if (cmd == "verify") r = Solutions.Verify(m, era);
                    else
                    {
                        Play.Kit = Kit.For(KitName, m);
                        r = cmd == "idle" ? new MissionResult { def = m } : new Bot(m, era).Run();
                        Idle.Check(m, era, r);
                    }
                }
                catch (Exception e) { r = new MissionResult { def = m, error = e.GetType().Name + ": " + e.Message + "\n" + e.StackTrace }; }
                results[m.id] = r;
                if (cmd == "play" && Record && Solutions.Offer(r)) r.plans.Add("(recorded as the mission's solution)");
                if (cmd == "play" && Record && Bot.Want != "" && Solutions.OfferOptional(r, era) is var kept && kept != "") r.plans.Add($"(recorded as the run for optional {string.Join(" and ", kept.ToCharArray())})");
                File.WriteAllText(Path.Combine(outDir, m.id + ".txt"), Detail(r));
                if (json != null)
                {
                    var def = r.def; r.def = null;
                    File.WriteAllText(Path.Combine(json, m.id + ".json"), System.Text.Json.JsonSerializer.Serialize(r, Json));
                    r.def = def;
                }
                int n = System.Threading.Interlocked.Increment(ref done);
                lock (Console.Out) Console.WriteLine($"[{n}/{total}] {Line(r, cmd)}");
            }
        }

        private static bool Record;

        private static string KitName = "base";
        private static string Arg(string[] a, string k) { int i = Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }

        private static List<MissionDef> Select(string[] sel)
        {
            var all = EraCatalog.All.SelectMany(e => e.Missions).ToList();
            if (sel.Length == 0 || sel.Contains("all")) return all;
            return all.Where(m => sel.Any(s => string.Equals(s, m.eraId, StringComparison.OrdinalIgnoreCase) || s == m.id)).ToList();
        }

        private static string Line(MissionResult r, string cmd)
        {
            if (r.error != null) return $"{r.def.id} ERROR {r.error.Split('\n')[0]}";
            string idle = (r.idleIssues.Count > 0 ? $" idle:{r.idleIssues.Count}" : "") + (r.unstable.Count > 0 ? $" unstable:{r.unstable.Count}" : "");
            if (cmd == "idle") return $"{r.def.id}{idle}";
            if (cmd == "mech") return $"{r.def.id} {r.shots}/{r.quiver} mechanisms do something";
            return $"{r.def.id} {(r.solved ? "SOLVED" : "unsolved")} {r.shots}/{r.quiver} arrows {(r.solved ? r.stars + "★" : "(" + r.failReason + ")")} {r.seconds:0}s{idle}  \"{r.def.title}\"";
        }

        private static string Detail(MissionResult r)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"{r.def.id} \"{r.def.title}\" [{r.def.type}] quiver {r.def.quiver}" + (Play.Kit.name != "base" ? $" (+{Play.Kit.extraArrows}), kit {Play.Kit.name}: {Play.Kit.summary}" : ""));
            if (r.error != null) { sb.AppendLine("ERROR " + r.error); return sb.ToString(); }
            sb.AppendLine(r.solved ? $"SOLVED in {r.shots} arrows, {r.time:0.0}s game time, score {r.score}, {r.stars} stars (opt1 {r.opt1}, opt2 {r.opt2})" : $"NOT SOLVED: {r.failReason}; left targets {r.targetsLeft}, objectives {r.objectivesLeft}, captives {r.captivesLeft}");
            foreach (var p in r.plans) sb.AppendLine("  " + p);
            sb.AppendLine("events:"); foreach (var l in r.log) sb.AppendLine("  " + l);
            if (r.idleIssues.Count > 0) { sb.AppendLine("idle issues:"); foreach (var l in r.idleIssues) sb.AppendLine("  " + l); }
            if (r.unstable.Count > 0) { sb.AppendLine("unstable when disturbed:"); foreach (var l in r.unstable) sb.AppendLine("  " + l); }
            if (r.optIssues.Count > 0) { sb.AppendLine("optional runs:"); foreach (var l in r.optIssues) sb.AppendLine("  " + l); }
            return sb.ToString();
        }

        private static string Summary(List<MissionResult> rs, string cmd, TimeSpan took)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Playtest report");
            sb.AppendLine();
            sb.AppendLine($"Generated by `tools/Playtest` ({cmd}) in {took.TotalMinutes:0.0} min. Headless Box2D simulation of the runtime rules; automated player at base stats with standard arrows only.");
            sb.AppendLine();
            if (cmd == "mech")
            {
                sb.AppendLine($"Every rope cut, loose rock dropped, explosive set off, weak support broken, cage opened and switch thrown, one at a time, perfectly, at the best moment in the first minute (1.5 s steps). {rs.Sum(r => r.shots)} of {rs.Sum(r => r.quiver)} do something.");
            }
            else if (cmd != "idle")
            {
                int solved = rs.Count(r => r.solved), stars = rs.Sum(r => r.stars);
                sb.AppendLine($"**Solved {solved} / {rs.Count}** · stars {stars} / {rs.Count * 3} · idle problems in {rs.Count(r => r.idleIssues.Count > 0)} missions · unstable setups in {rs.Count(r => r.unstable.Count > 0)} missions · errors {rs.Count(r => r.error != null)}");
                sb.AppendLine();
                sb.AppendLine("| Era | Solved | Avg arrows used | Stars |");
                sb.AppendLine("|---|---|---|---|");
                foreach (var g in rs.GroupBy(r => r.def.eraId))
                {
                    var s = g.Where(r => r.solved).ToList();
                    sb.AppendLine($"| {g.Key} | {s.Count}/{g.Count()} | {(s.Count > 0 ? s.Average(r => r.shots).ToString("0.0") : "-")} | {g.Sum(r => r.stars)}/{g.Count() * 3} |");
                }
            }
            sb.AppendLine();
            sb.AppendLine("## Missions");
            sb.AppendLine();
            foreach (var r in rs)
            {
                sb.AppendLine($"### {r.def.id} {r.def.title}");
                if (r.error != null) { sb.AppendLine("- **ERROR** " + r.error.Split('\n')[0]); continue; }
                if (cmd != "idle" && cmd != "mech") sb.AppendLine(r.solved ? $"- Solved with {r.shots}/{r.quiver} arrows, {r.stars}★" : $"- **Not solved**: {r.failReason} (targets left {r.targetsLeft}, objectives left {r.objectivesLeft}, captives left {r.captivesLeft})");
                foreach (var p in r.plans) sb.AppendLine("  - " + p);
                foreach (var l in r.idleIssues) sb.AppendLine("- idle: " + l);
                foreach (var l in r.unstable) sb.AppendLine("- disturbed: " + l);
                foreach (var l in r.optIssues) sb.AppendLine("- **optional run broken**: " + l);
            }
            return sb.ToString();
        }
    }
}
