using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArrowDynamics.Content;
using ArrowDynamics.Core;

namespace ArrowDynamics.Playtest
{
    public static class Program
    {
        //   dotnet tools/Playtest/bin/Playtest.dll play [all|Era|missionId ...] [--out dir] [--report file] [--parallel]
        //   dotnet tools/Playtest/bin/Playtest.dll idle [all|Era]
        public static int Main(string[] args)
        {
            ContentRegistry.EnsureLoaded();
            Bot.Verbose = args.Contains("--verbose");
            Sim.TraceCollisions = args.Contains("--trace"); if (args.Contains("--trace")) Idle.TraceFrames = 90;
            string cmd = args.Length > 0 ? args[0] : "play";
            string outDir = Arg(args, "--out") ?? "playtest-out";
            string report = Arg(args, "--report");
            var missions = Select(args.Skip(1).Where(a => !a.StartsWith("--") && a != outDir && a != report).ToArray());
            Directory.CreateDirectory(outDir);
            var results = new ConcurrentDictionary<string, MissionResult>();
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int done = 0;
            // Box2DSharp keeps shared, unsynchronised state (contact pools), so simulations running on
            // several threads at once occasionally corrupt each other and throw from inside the solver.
            // Run one mission at a time unless asked otherwise; --parallel is faster but can report false errors.
            int threads = args.Contains("--parallel") ? Environment.ProcessorCount : 1;
            Parallel.ForEach(missions, new ParallelOptions { MaxDegreeOfParallelism = threads }, m =>
            {
                var era = EraCatalog.Get(m.eraId);
                MissionResult r;
                try
                {
                    r = cmd == "idle" ? new MissionResult { def = m } : new Bot(m, era).Run();
                    Idle.Check(m, era, r);
                }
                catch (Exception e) { r = new MissionResult { def = m, error = e.GetType().Name + ": " + e.Message + "\n" + e.StackTrace }; }
                results[m.id] = r;
                File.WriteAllText(Path.Combine(outDir, m.id + ".txt"), Detail(r));
                int n = System.Threading.Interlocked.Increment(ref done);
                lock (Console.Out) Console.WriteLine($"[{n}/{missions.Count}] {Line(r, cmd)}");
            });
            var ordered = missions.Select(m => results[m.id]).ToList();
            string summary = Summary(ordered, cmd, sw.Elapsed);
            Console.WriteLine();
            Console.WriteLine(summary.Split("\n## Missions")[0]);
            if (report != null) File.WriteAllText(report, summary);
            return 0;
        }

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
            return $"{r.def.id} {(r.solved ? "SOLVED" : "unsolved")} {r.shots}/{r.quiver} arrows {(r.solved ? r.stars + "★" : "(" + r.failReason + ")")} {r.seconds:0}s{idle}  \"{r.def.title}\"";
        }

        private static string Detail(MissionResult r)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"{r.def.id} \"{r.def.title}\" [{r.def.type}] quiver {r.def.quiver}");
            if (r.error != null) { sb.AppendLine("ERROR " + r.error); return sb.ToString(); }
            sb.AppendLine(r.solved ? $"SOLVED in {r.shots} arrows, {r.time:0.0}s game time, score {r.score}, {r.stars} stars (opt1 {r.opt1}, opt2 {r.opt2})" : $"NOT SOLVED: {r.failReason}; left targets {r.targetsLeft}, objectives {r.objectivesLeft}, captives {r.captivesLeft}");
            foreach (var p in r.plans) sb.AppendLine("  " + p);
            sb.AppendLine("events:"); foreach (var l in r.log) sb.AppendLine("  " + l);
            if (r.idleIssues.Count > 0) { sb.AppendLine("idle issues:"); foreach (var l in r.idleIssues) sb.AppendLine("  " + l); }
            if (r.unstable.Count > 0) { sb.AppendLine("unstable when disturbed:"); foreach (var l in r.unstable) sb.AppendLine("  " + l); }
            return sb.ToString();
        }

        private static string Summary(List<MissionResult> rs, string cmd, TimeSpan took)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Playtest report");
            sb.AppendLine();
            sb.AppendLine($"Generated by `tools/Playtest` ({cmd}) in {took.TotalMinutes:0.0} min. Headless Box2D simulation of the runtime rules; automated player at base stats with standard arrows only.");
            sb.AppendLine();
            if (cmd != "idle")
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
                if (cmd != "idle") sb.AppendLine(r.solved ? $"- Solved with {r.shots}/{r.quiver} arrows, {r.stars}★" : $"- **Not solved**: {r.failReason} (targets left {r.targetsLeft}, objectives left {r.objectivesLeft}, captives left {r.captivesLeft})");
                foreach (var p in r.plans) sb.AppendLine("  - " + p);
                foreach (var l in r.idleIssues) sb.AppendLine("- idle: " + l);
                foreach (var l in r.unstable) sb.AppendLine("- disturbed: " + l);
            }
            return sb.ToString();
        }
    }
}
