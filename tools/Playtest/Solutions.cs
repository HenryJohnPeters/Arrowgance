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
    /// &lt;mission&gt;.opt1.json and .opt2.json: a win that meets that optional, where the main one does
    /// not. Optionals add up across runs (Profile.CompleteMission), so between them every star is shown
    /// to be there for the taking.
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
        private static string OptFile(string id, int k) => Path.Combine(Dir, $"{id}.opt{k}.json");

        public static Solution LoadFile(string f) => File.Exists(f) ? System.Text.Json.JsonSerializer.Deserialize<Solution>(File.ReadAllText(f), Json) : null;

        public static void Save(Solution s, string file = null)
        {
            Directory.CreateDirectory(Dir);
            File.WriteAllText(file ?? Path.Combine(Dir, s.mission + ".json"), System.Text.Json.JsonSerializer.Serialize(s, Json) + "\n");
        }

        /// <summary>
        /// A win that meets an optional the recorded win misses is kept beside it, as &lt;mission&gt;.optN.json
        /// (fewer arrows replace more). Returns which optionals it was kept for.
        /// </summary>
        public static string OfferOptional(MissionResult r, EraDef era)
        {
            if (!r.solved || r.solution == null || r.solution.Count == 0) return "";
            var kit = Play.Kit;
            var main = Load(r.def.id) != null ? Verify(r.def, era, null, false) : null;
            Play.Kit = kit;
            string kept = "";
            for (int k = 1; k <= 2; k++)
            {
                bool met = k == 1 ? r.opt1 : r.opt2;
                if (!met || (main != null && main.solved && (k == 1 ? main.opt1 : main.opt2))) continue;
                var old = LoadFile(OptFile(r.def.id, k));
                if (old != null && old.arrows <= r.shots) continue;
                Save(new Solution { mission = r.def.id, stars = r.stars, arrows = r.shots, shots = r.solution, by = "bot", kit = Play.Kit.name, note = $"meets optional {k}" + (Play.Kit.name == "base" ? "" : "; " + Play.Kit.summary) }, OptFile(r.def.id, k));
                kept += k;
            }
            return kept;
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

        private static ShotPlan Copy(ShotPlan p) => p.Clone();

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

        /// <summary>
        /// Replays the recorded win from a fresh level, then (with optionals) each optional's own run:
        /// the stars are those the player can collect between them.
        /// </summary>
        public static MissionResult Verify(MissionDef def, EraDef era, string file = null, bool optionals = true)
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
            if (file != null || !optionals) return res;
            for (int k = 1; k <= 2 && k <= def.optionals.Count; k++)
            {
                if (!File.Exists(OptFile(def.id, k))) continue;
                var o = Verify(def, era, OptFile(def.id, k), false);
                bool met = o.solved && (k == 1 ? o.opt1 : o.opt2);
                if (!met) res.optIssues.Add($"optional {k} ({Objectives.Describe(def.optionals[k - 1])}): its recorded run {(o.solved ? "wins without it" : "no longer wins")}");
                else res.plans.Add($"optional {k} ({Objectives.Describe(def.optionals[k - 1])}) in its own run: {o.shots} arrows; " + string.Join("; ", o.plans));
                if (k == 1) res.opt1 |= met; else res.opt2 |= met;
            }
            Play.Kit = Kit.For(sol.kit ?? "base", def);
            if (res.solved) res.stars = 1 + (res.opt1 ? 1 : 0) + (res.opt2 ? 1 : 0);
            return res;
        }
    }
}
