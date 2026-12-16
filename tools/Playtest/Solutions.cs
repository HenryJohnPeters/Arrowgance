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
