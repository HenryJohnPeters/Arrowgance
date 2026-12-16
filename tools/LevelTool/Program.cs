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
        private static readonly string[] EraClasses = { "Medieval", "Prehistoric", "Roman", "West", "Sixties", "Future" };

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
}
