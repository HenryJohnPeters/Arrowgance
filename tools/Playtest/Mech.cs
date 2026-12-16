using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using ArrowDynamics.Core;

namespace ArrowDynamics.Playtest
{
    /// <summary>
    /// Mechanism audit: pulls every lever a level offers, perfectly, one at a time, and records what
    /// each achieves. A contraption that does nothing when triggered by a flawless shot is a level
    /// bug, whatever the bot's aim.
    /// </summary>
    public static class Mech
    {
        private sealed class Trigger { public string label; public Action<Sim> pull; }

        public static void Audit(MissionDef def, EraDef era, MissionResult res)
        {
            var probe = new Sim(def, era);
            var triggers = new List<Trigger>();
            var cause = new Cause { shot = 1 };
            string Name(SimPiece p) => (p.def.skin ?? p.def.mat.ToString()) + $" {p.def.id} ({p.def.pos.x:0.#},{p.def.pos.y:0.#})";
            for (int i = 0; i < probe.ropes.Count; i++)
            {
                int k = i; var r = probe.ropes[i];
                triggers.Add(new Trigger { label = $"cut rope {r.def.id}", pull = s => { var rr = s.ropes[k]; if (!rr.cut) s.CutRope(rr, cause, (rr.EndA(s) + rr.EndB(s)) * 0.5f, true); } });
            }
            for (int i = 0; i < probe.pieces.Count; i++)
            {
                int k = i; var p = probe.pieces[i];
                if (p.Has(PieceFlags.Ghost)) continue;
                if (p.Has(PieceFlags.Explosive)) triggers.Add(new Trigger { label = "detonate " + Name(p), pull = s => s.Detonate(s.pieces[k], cause) });
                else if (p.Has(PieceFlags.Precarious)) triggers.Add(new Trigger { label = "drop " + Name(p), pull = s => s.Drop(s.pieces[k], cause) });
                else if (p.occupants.Count > 0 || (p.maxHp > 0f && Bot.WeakSupport(probe, p))) triggers.Add(new Trigger { label = "break " + Name(p), pull = s => s.Break(s.pieces[k], cause) });
                else if (p.Has(PieceFlags.Flammable) && !p.Has(PieceFlags.Objective) && probe.actors.Any(a => Vector2.Distance(a.Position, p.Position) < 4f))
                    triggers.Add(new Trigger { label = "ignite " + Name(p), pull = s => s.Ignite(s.pieces[k], cause) });
            }
            for (int i = 0; i < probe.switches.Count; i++)
            {
                int k = i; var sw = probe.switches[i];
                if (sw.def.kind == SwitchKind.PressurePlate) continue;
                triggers.Add(new Trigger { label = $"switch {sw.def.kind} {sw.def.id}", pull = s => s.TriggerSwitch(s.switches[k], cause) });
            }

            int useful = 0;
            foreach (var t in triggers)
            {
                // Moving targets and trains are not in place at once: try the lever at several moments.
                string best = null; int bestScore = -1; float bestAt = 0f;
                foreach (float at in new[] { 1f, 5f, 12f, 25f })
                {
                    var bs = new Sim(def, era);
                    Play.StepFor(bs, at); Play.Aftermath(bs);
                    var b = Snap(bs);
                    var s = new Sim(def, era);
                    Play.StepFor(s, at);
                    if (s.failed || s.Complete) continue;
                    t.pull(s);
                    Play.Aftermath(s);
                    var a = Snap(s);
                    var bits = new List<string>();
                    int score = 0;
                    if (a.targets < b.targets) { bits.Add($"targets −{b.targets - a.targets}"); score += 10 * (b.targets - a.targets); }
                    if (a.objectives < b.objectives) { bits.Add($"objectives −{b.objectives - a.objectives}"); score += 10 * (b.objectives - a.objectives); }
                    if (a.captives < b.captives) { bits.Add($"captives freed {b.captives - a.captives}"); score += 10 * (b.captives - a.captives); }
                    if (a.guards < b.guards) { bits.Add($"guards −{b.guards - a.guards}"); score += b.guards - a.guards; }
                    if (a.civilians < b.civilians) { bits.Add($"CIVILIANS −{b.civilians - a.civilians}"); score -= 5; }
                    if (s.failed) { bits.Add("FAILS: " + s.failReason); score -= 20; }
                    if (s.Complete) { bits.Add("COMPLETES"); score += 50; }
                    int loose = s.log.Count(l => l.Contains(" down (") && l.Contains("not the player")) - bs.log.Count(l => l.Contains(" down (") && l.Contains("not the player"));
                    if (bits.Count > 0 && loose > 0)
                    {
                        bits.Add($"{loose} kill(s) NOT credited to the shot");
                        if (Bot.Verbose) { Console.WriteLine($"== {def.id} {t.label} at {at}s"); foreach (var l in s.log) Console.WriteLine("   " + l); }
                    }
                    if (score > bestScore || best == null) { bestScore = score; best = bits.Count == 0 ? "nothing" : string.Join(", ", bits); bestAt = at; }
                }
                if (best == null) continue;
                if (best != "nothing" && bestScore > 0) useful++;
                res.plans.Add($"{t.label} → {best}{(best != "nothing" ? $" (at {bestAt:0} s)" : "")}");
            }
            res.shots = useful; res.quiver = triggers.Count;
            res.solved = triggers.Count > 0;
        }

        private struct Snapshot { public int targets, objectives, captives, guards, civilians, kills; }

        private static Snapshot Snap(Sim s) => new Snapshot
        {
            targets = s.targetsLeft, objectives = s.objectivesLeft, captives = s.captivesLeft,
            guards = s.actors.Count(a => a.Alive && a.def.role == ActorRole.Guard),
            civilians = s.actors.Count(a => a.Alive && a.def.role == ActorRole.Civilian),
            kills = s.actors.Count(a => !a.Alive),
        };
    }
}
