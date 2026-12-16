using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ArrowDynamics.Core;

namespace ArrowDynamics.Playtest
{
    /// <summary>A recorded win: the shots, in order, with the waits between them.</summary>
    public sealed class Solution
    {
        public string mission;
        public int stars, arrows;
        public string by = "bot";          // "bot" or "hand": who found it
        public string note;
        public string kit = "base";        // what the archer brought: see Kit
        public List<ShotPlan> shots = new List<ShotPlan>();
    }

    /// <summary>
    /// tools/Playtest/solutions/&lt;mission&gt;.json: one known way to win every mission. `play --record`
    /// saves the bot's wins (keeping whichever has more stars, then fewer arrows); `verify` replays
    /// them all, so a level change that breaks the way through fails the build.
    /// </summary>
    public static class Solutions
    {
        private static readonly System.Text.Json.JsonSerializerOptions Json = new System.Text.Json.JsonSerializerOptions { IncludeFields = true, WriteIndented = true };

        public static string Dir
        {
            get
            {
                var d = new DirectoryInfo(AppContext.BaseDirectory);
                while (d != null && !File.Exists(Path.Combine(d.FullName, "Playtest.csproj"))) d = d.Parent;
                return Path.Combine(d?.FullName ?? ".", "solutions");
            }
        }

        public static Solution Load(string id) => LoadFile(Path.Combine(Dir, id + ".json"));

        public static Solution LoadFile(string f) => File.Exists(f) ? System.Text.Json.JsonSerializer.Deserialize<Solution>(File.ReadAllText(f), Json) : null;

        public static void Save(Solution s)
        {
            Directory.CreateDirectory(Dir);
            File.WriteAllText(Path.Combine(Dir, s.mission + ".json"), System.Text.Json.JsonSerializer.Serialize(s, Json) + "\n");
        }

        /// <summary>Keeps the better of the recorded win and this one. Hand-found wins are only replaced by better ones.</summary>
        public static bool Offer(MissionResult r)
        {
            if (!r.solved || r.solution == null || r.solution.Count == 0) return false;
            var old = Load(r.def.id);
            if (old != null && (old.stars > r.stars || (old.stars == r.stars && old.arrows <= r.shots))) return false;
            // A win at base stats beats one that needed upgrades.
            if (old != null && old.kit == "base" && Play.Kit.name != "base") return false;
            if (old != null && old.kit != "base" && Play.Kit.name == "base") old = null;
            Save(new Solution { mission = r.def.id, stars = r.stars, arrows = r.shots, shots = r.solution, by = "bot", kit = Play.Kit.name, note = Play.Kit.name == "base" ? null : Play.Kit.summary });
            return true;
        }

        /// <summary>Does this shot script win from a fresh level?</summary>
        public static bool Wins(MissionDef def, EraDef era, Solution sol)
        {
            Play.Kit = Kit.For(sol.kit ?? "base", def);
            var s = new Sim(def, era);
            foreach (var p in sol.shots) { if (s.failed || s.Complete) break; Play.Fire(s, p); }
            return s.Complete && !s.failed;
        }

        private static ShotPlan Copy(ShotPlan p) => new ShotPlan { wait = p.wait, angle = p.angle, draw = p.draw, steerGoal = p.steerGoal, steerStart = p.steerStart, route = p.route != null ? new List<System.Numerics.Vector2>(p.route) : null, why = p.why, lever = p.lever };

        /// <summary>
        /// How forgiving is each shot? Each one in turn is loosed a little off (aim, draw, timing,
        /// when the steering starts) with the rest as recorded. A person's thumb is not a protractor:
        /// a shot that only wins dead on is a shot most players will miss.
        /// </summary>
        public static List<string> Robust(MissionDef def, EraDef era, Solution sol, out int wins, out int total)
        {
            var lines = new List<string>(); wins = 0; total = 0;
            for (int i = 0; i < sol.shots.Count; i++)
            {
                var o = sol.shots[i];
                var tries = new List<(string label, Action<ShotPlan> nudge)>();
                foreach (float d in new[] { -2f, -1f, -0.5f, 0.5f, 1f, 2f }) tries.Add(($"angle {d:+0.0;-0.0}°", p => p.angle += d));
                foreach (float d in new[] { -0.03f, 0.03f }) tries.Add(($"draw {d:+0.00;-0.00}", p => p.draw = Math.Clamp(p.draw + d, 0.1f, 1f)));
                foreach (float d in new[] { -0.25f, 0.25f, 0.5f }) if (o.wait + d >= 0.05f) tries.Add(($"wait {d:+0.00;-0.00}s", p => p.wait += d));
                if (o.route != null || o.steerGoal != null)
                    foreach (float d in new[] { -0.15f, 0.15f }) if (o.steerStart + d >= 0f) tries.Add(($"steer {d:+0.00;-0.00}s", p => p.steerStart += d));
                int w = 0; var fails = new List<string>();
                foreach (var (label, nudge) in tries)
                {
                    var alt = new Solution { mission = sol.mission, kit = sol.kit, shots = sol.shots.Select(Copy).ToList() };
                    nudge(alt.shots[i]);
                    if (Wins(def, era, alt)) w++; else fails.Add(label);
                }
                wins += w; total += tries.Count;
                lines.Add($"shot {i + 1}: {w}/{tries.Count} nudges still win" + (fails.Count > 0 ? "; fails at " + string.Join(", ", fails) : ""));
            }
            return lines;
        }

        /// <summary>Replays the recorded win from a fresh level.</summary>
        public static MissionResult Verify(MissionDef def, EraDef era, string file = null)
        {
            var sol = file != null ? LoadFile(file) : Load(def.id);
            Play.Kit = Kit.For(sol?.kit ?? "base", def);
            var res = new MissionResult { def = def, quiver = Play.Quiver(def) };
            if (sol == null) { res.failReason = "no recorded solution"; return res; }
            if (sol.shots.Count > Play.Quiver(def)) { res.failReason = $"solution needs {sol.shots.Count} arrows, quiver holds {Play.Quiver(def)}"; return res; }
            var s = new Sim(def, era);
            int used = 0;
            foreach (var p in sol.shots)
            {
                if (s.failed || s.Complete) break;
                Play.Fire(s, p); used++;
                res.plans.Add($"shot {used}: {p}");
            }
            Bot.Grade(s, def, res, used);
            if (!res.solved && res.failReason == "out of arrows") res.failReason = "the recorded shots no longer win";
            if (res.solved && res.stars < sol.stars) res.plans.Add($"(recorded with {sol.stars}★, now {res.stars}★)");
            res.log.AddRange(s.log);
            return res;
        }
    }
}
