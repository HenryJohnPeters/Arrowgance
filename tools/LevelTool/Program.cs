using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ArrowDynamics.Core;
using ArrowDynamics.Content;

namespace ArrowDynamics.Tools
{
    public static class Program
    {
        private static readonly string[] EraClasses = { "Medieval", "Prehistoric", "Roman", "West", "Sixties", "Future", "Egypt" };

        public static int Main(string[] args)
        {
            string cmd = args.Length > 0 ? args[0] : "validate";
            LoadEras();
            switch (cmd)
            {
                case "validate": return Validate(args.Contains("--quiet"));
                case "render": Render(args.Length > 1 ? args[1] : "out", args.Length > 2 ? int.Parse(args[2]) : 0); return 0;
                case "catalog": Catalog(); return 0;
                case "stats": Stats(); return 0;
                case "shots": Shots(); return 0;
                case "export": Export(args.Length > 1 ? args[1] : "out"); return 0;
                case "decor": return DecorReport();
                default:
                    Console.WriteLine("usage: LevelTool validate [--quiet] | render <dir> [missionIndex] | catalog | stats | shots");
                    return 2;
            }
        }

        /// <summary>Registers whichever era mission classes were compiled in (see -p:Era=).</summary>
        private static void LoadEras()
        {
            var asm = Assembly.GetExecutingAssembly();
            foreach (string name in EraClasses)
            {
                var type = asm.GetType("ArrowDynamics.Content." + name + "Missions");
                if (type == null) continue;
                var era = (EraDef)typeof(EraDefs).GetMethod(name).Invoke(null, null);
                var all = type.GetMethod("All");
                era.build = () => (MissionDef[])all.Invoke(null, null);
                EraCatalog.Register(era);
            }
        }

        private static int Validate(bool quiet)
        {
            int errors = 0, warnings = 0, missions = 0;
            foreach (var era in EraCatalog.All)
            {
                MissionDef[] ms;
                try { ms = era.Missions; }
                catch (Exception e)
                {
                    var inner = e.InnerException ?? e;
                    Console.WriteLine("[" + era.id + "] FAILED TO BUILD: " + inner.GetType().Name + ": " + inner.Message);
                    Console.WriteLine(inner.StackTrace?.Split('\n').FirstOrDefault(l => l.Contains("Missions")) ?? "");
                    errors++;
                    continue;
                }
                Console.WriteLine("== " + era.name + ": " + ms.Length + " missions");
                var titles = new HashSet<string>();
                var types = new Dictionary<MissionType, int>();
                foreach (var m in ms)
                {
                    missions++;
                    var rep = LevelValidator.Validate(m, era);
                    if (!titles.Add(m.title ?? "")) rep.Error("Duplicate title within the era.");
                    types[m.type] = types.TryGetValue(m.type, out int c) ? c + 1 : 1;
                    errors += rep.errors.Count;
                    warnings += rep.warnings.Count;
                    if (rep.errors.Count > 0 || (!quiet && rep.warnings.Count > 0))
                    {
                        Console.WriteLine("  " + m.id + " \"" + m.title + "\"");
                        foreach (var e in rep.errors) Console.WriteLine("    ERROR  " + e);
                        if (!quiet) foreach (var w in rep.warnings) Console.WriteLine("    warn   " + w);
                    }
                }
                if (ms.Length != 20) { Console.WriteLine("  ERROR  era has " + ms.Length + " missions, expected 20."); errors++; }
                else
                {
                    if (ms[19].type != MissionType.Boss) { Console.WriteLine("  ERROR  mission 20 must be the Boss."); errors++; }
                    foreach (MissionType t in Enum.GetValues(typeof(MissionType)))
                        if (!types.ContainsKey(t)) { Console.WriteLine("  ERROR  era has no " + t + " mission."); errors++; }
                }
                Console.WriteLine("  types: " + string.Join(", ", types.Select(kv => kv.Key + "×" + kv.Value)));
            }
            Console.WriteLine();
            Console.WriteLine(missions + " missions, " + errors + " errors, " + warnings + " warnings.");
            return errors == 0 ? 0 : 1;
        }

        private static void Render(string dir, int only)
        {
            Directory.CreateDirectory(dir);
            foreach (var era in EraCatalog.All)
                foreach (var m in era.Missions)
                {
                    if (only > 0 && m.index != only) continue;
                    string path = Path.Combine(dir, m.id + ".svg");
                    File.WriteAllText(path, LevelSvg.Render(m, era));
                    Console.WriteLine(path);
                }
        }

        private static void Catalog()
        {
            Console.WriteLine("PROPS (skin, era, size, material, hp, body, flags) — note");
            foreach (var p in PropCatalog.AllProps)
                Console.WriteLine("  " + p.skin.PadRight(18) + (p.era == "" ? "any" : p.era).PadRight(12) + (p.shape == Shape.Circle ? "r=" + p.radius : p.size.x + "x" + p.size.y).PadRight(9) + p.mat.ToString().PadRight(8) + ("hp" + p.hp).PadRight(7) + p.body.ToString().PadRight(10) + p.flags + " — " + p.note);
            Console.WriteLine("DECOR (skin, era, size)");
            foreach (var d in PropCatalog.AllDecor) Console.WriteLine("  " + d.skin.PadRight(18) + (d.era == "" ? "any" : d.era).PadRight(12) + d.size.x + "x" + d.size.y);
            Console.WriteLine("ACTORS (kind, era, rig, scale, hp, helmet, armour, points) — name");
            foreach (var a in ActorCatalog.All)
                Console.WriteLine("  " + a.id.PadRight(16) + (a.era == "" ? "any" : a.era).PadRight(12) + a.rig.ToString().PadRight(10) + a.scale.ToString("0.00").PadRight(6) + ("hp" + a.hp).PadRight(7) + (a.helmet ? "helmet " : "       ") + (a.armour ? "armour " : "       ") + a.points.ToString().PadRight(6) + "— " + a.name);
        }

        /// <summary>
        /// Builds every mission WITHOUT the decor settle pass and reports what it would fix, then
        /// confirms the settled data has no remaining problems.
        /// </summary>
        private static int DecorReport()
        {
            int raw = 0, left = 0, dropped = 0, lifted = 0, moved = 0, removed = 0, total = 0;
            MissionBuilder.AutoSettleDecor = false;
            foreach (var era in EraCatalog.All)
            {
                var type = Assembly.GetExecutingAssembly().GetType("ArrowDynamics.Content." + char.ToUpper(era.id[0]) + era.id.Substring(1) + "Missions");
                var ms = type != null ? (MissionDef[])type.GetMethod("All").Invoke(null, null) : era.Missions;
                for (int i = 0; i < ms.Length; i++)
                {
                    var m = ms[i];
                    total += m.decor.Count;
                    var before = DecorRules.Problems(m);
                    raw += before.Count;
                    var rep = DecorRules.Settle(m);
                    dropped += rep.dropped; lifted += rep.lifted; moved += rep.moved; removed += rep.removed;
                    var after = DecorRules.Problems(m);
                    left += after.Count;
                    if (before.Count > 0) Console.WriteLine(era.id + "_" + (i + 1).ToString("00") + ": " + before.Count + " fixed (" + rep.dropped + " dropped, " + rep.lifted + " lifted, " + rep.moved + " moved to a wall, " + rep.removed + " removed)" + (after.Count > 0 ? ", " + after.Count + " LEFT" : ""));
                }
            }
            MissionBuilder.AutoSettleDecor = true;
            Console.WriteLine();
            Console.WriteLine(total + " decor items; " + raw + " misplaced as authored: " + dropped + " dropped to the ground, " + lifted + " lifted out of terrain, " + moved + " moved onto a wall, " + removed + " removed. Remaining problems: " + left + ".");
            return left == 0 ? 0 : 1;
        }

        /// <summary>Writes each mission (plus its era palette and the catalogue facts a renderer needs) as JSON.</summary>
        private static void Export(string dir)
        {
            Directory.CreateDirectory(dir);
            var opts = new System.Text.Json.JsonSerializerOptions { IncludeFields = true, WriteIndented = false };
            opts.Converters.Add(new V2Json());
            opts.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
            foreach (var era in EraCatalog.All)
                foreach (var m in era.Missions)
                {
                    var actors = new List<object>();
                    foreach (var a in m.actors)
                    {
                        var info = ActorCatalog.Get(a.kind);
                        actors.Add(new { a.id, a.kind, x = a.pos.x, y = a.pos.y, role = a.role.ToString(), a.faceLeft, behaviour = a.behaviour.ToString(), a.shield, a.on, rig = info.rig.ToString(), info.scale, info.flying });
                    }
                    var doc = new
                    {
                        mission = m,
                        era = new { era.id, era.name, era.skyTop, era.skyMid, era.skyLow, era.haze, era.accent },
                        actors,
                        time = m.time.ToString(),
                        weather = m.weather.ToString(),
                    };
                    File.WriteAllText(Path.Combine(dir, m.id + ".json"), System.Text.Json.JsonSerializer.Serialize(doc, opts));
                }
            Console.WriteLine("exported to " + dir);
        }

        private static void Shots()
        {
            Console.WriteLine("Unsteered base-stat arcs vs terrain only. 'plain' = objectives a plain arc reaches directly.");
            foreach (var era in EraCatalog.All)
            {
                int total = 0, direct = 0;
                foreach (var m in era.Missions)
                {
                    var r = ShotSolver.Solve(m);
                    total += r.objectives; direct += r.direct;
                    Console.WriteLine(m.id.PadRight(15) + ("plain " + r.direct + "/" + r.objectives).PadRight(12) + ("max range " + (int)r.bestRange + "m").PadRight(16) + (r.steerOnly.Count > 0 ? "steer: " + string.Join(", ", r.steerOnly) : ""));
                }
                Console.WriteLine("== " + era.name + ": " + direct + "/" + total + " objectives reachable without steering (" + (total == 0 ? 0 : direct * 100 / total) + "%)");
            }
        }

        private static void Stats()
        {
            foreach (var era in EraCatalog.All)
                foreach (var m in era.Missions)
                    Console.WriteLine(m.id + " " + m.type.ToString().PadRight(14) + (int)m.size.x + "x" + (int)m.size.y + " q" + m.quiver + " actors=" + m.actors.Count + " pieces=" + m.pieces.Count + " ropes=" + m.ropes.Count + " zones=" + m.zones.Count + " switches=" + m.switches.Count + " movers=" + m.movers.Count + "  \"" + m.title + "\"");
        }
    }

    /// <summary>Vectors as plain {x, y}: the struct's computed properties would recurse forever.</summary>
    internal sealed class V2Json : System.Text.Json.Serialization.JsonConverter<V2>
    {
        public override V2 Read(ref System.Text.Json.Utf8JsonReader r, Type t, System.Text.Json.JsonSerializerOptions o) => throw new NotSupportedException();
        public override void Write(System.Text.Json.Utf8JsonWriter w, V2 v, System.Text.Json.JsonSerializerOptions o)
        {
            w.WriteStartObject(); w.WriteNumber("x", Math.Round(v.x, 3)); w.WriteNumber("y", Math.Round(v.y, 3)); w.WriteEndObject();
        }
    }
}
