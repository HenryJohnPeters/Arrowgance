using System;
using System.Collections.Generic;

namespace ArrowDynamics.Core
{
    /// <summary>
    /// Why something happened. Every damaging event carries one, and each hand-off (arrow cuts
    /// rope, rope drops chandelier, chandelier lands on knight) adds a link. That is how the game
    /// tells a direct hit from an environmental kill from a five-link chain reaction.
    /// </summary>
    public struct Cause
    {
        /// <summary>Shot number within the mission (1-based); 0 = nothing to do with the player.</summary>
        public int shot;
        /// <summary>0 = the arrow itself, 1 = something the arrow set off, and so on.</summary>
        public int links;
        /// <summary>The arrow had ricocheted at least once before starting this chain.</summary>
        public bool ricochet;
        /// <summary>Flight distance of the arrow when the chain began.</summary>
        public float distance;

        public static readonly Cause None = new Cause();
        public bool IsPlayer => shot > 0;
        public Cause Next() => new Cause { shot = shot, links = links + 1, ricochet = ricochet, distance = distance };

        /// <summary>The more interesting of two causes: player-caused beats ambient, longer chains beat shorter.</summary>
        public static Cause Prefer(Cause a, Cause b)
        {
            if (a.IsPlayer != b.IsPlayer) return a.IsPlayer ? a : b;
            return a.links >= b.links ? a : b;
        }
    }

    public enum DamageKind { Arrow, Crush, Blast, Fire, Fall, Shock, Frost, Hazard, Drown }

    public sealed class MissionStats
    {
        public int arrowsFired;
        public int arrowsLeft;
        public int kills;            // hostile eliminations
        public int guardKills;
        public int headshots;
        public int ricochetKills;
        public int environmentKills;
        public int bestMultiKill;
        public int bestChain;
        public float longestShot;
        public float totalDistance;
        public int piecesDestroyed;
        public int ropesCut;
        public int explosions;
        public int pickups;
        public bool relicFound;
        public int civiliansHarmed;
        public int hostagesFreed;
        public bool usedFocus;
        public bool usedSpecial;
        public float focusSeconds;
        public float time;
        public int score;
        public bool bossDefeated;
    }

    public struct ScoreEvent
    {
        public string label;
        public int points;
        public V2 worldPos;
        /// <summary>0 normal, 1 good, 2 spectacular. Drives popup size, sound and haptics.</summary>
        public int tier;
    }

    public struct KillInfo
    {
        public int basePoints;
        public ActorRole role;
        public bool headshot;
        public DamageKind kind;
        public Cause cause;
        public V2 worldPos;
        public string name;
    }

    /// <summary>Turns what happened during a mission into points, labels and statistics.</summary>
    public sealed class ScoreKeeper
    {
        public readonly MissionStats stats = new MissionStats();
        public event Action<ScoreEvent> Scored;

        private int _shot;
        private int _killsThisShot;
        private bool _focusThisShot;
        private ArrowType _typeThisShot;

        public int CurrentShot => _shot;

        public Cause BeginShot(ArrowType type)
        {
            _shot++;
            _killsThisShot = 0;
            _focusThisShot = false;
            _typeThisShot = type;
            stats.arrowsFired++;
            if (type != ArrowType.Standard) stats.usedSpecial = true;
            return new Cause { shot = _shot, links = 0 };
        }

        public void NoteFocus(float realSeconds)
        {
            if (realSeconds <= 0f) return;
            _focusThisShot = true;
            stats.usedFocus = true;
            stats.focusSeconds += realSeconds;
        }

        public void EndShot(float distance)
        {
            stats.totalDistance += distance;
            if (distance > stats.longestShot) stats.longestShot = distance;
        }

        private void Emit(string label, int points, V2 pos, int tier)
        {
            stats.score += points;
            if (stats.score < 0) stats.score = 0;
            Scored?.Invoke(new ScoreEvent { label = label, points = points, worldPos = pos, tier = tier });
        }

        public void OnKill(KillInfo k)
        {
            if (k.role == ActorRole.Civilian || k.role == ActorRole.Hostage)
            {
                stats.civiliansHarmed++;
                Emit(k.role == ActorRole.Hostage ? "Hostage lost" : "Bystander", -Balance.CivilianPenalty, k.worldPos, 0);
                return;
            }

            stats.kills++;
            if (k.role == ActorRole.Guard) stats.guardKills++;
            if (k.role == ActorRole.Boss) stats.bossDefeated = true;

            bool player = k.cause.IsPlayer;
            bool sameShot = player && k.cause.shot == _shot;
            if (sameShot) _killsThisShot++;
            int multi = sameShot ? _killsThisShot : 1;
            if (multi > stats.bestMultiKill) stats.bestMultiKill = multi;

            float mul = Balance.MultiKill[Math.Min(multi, Balance.MultiKill.Length - 1)];
            int pts = (int)(k.basePoints * mul);
            int tier = 0;
            var label = new List<string>(4);

            bool direct = player && k.cause.links == 0 && k.kind == DamageKind.Arrow;
            if (direct && k.headshot)
            {
                stats.headshots++;
                pts += Balance.HeadshotBonus;
                label.Add("Headshot");
                tier = 1;
            }
            if (player && k.cause.ricochet)
            {
                stats.ricochetKills++;
                pts += Balance.RicochetBonus;
                label.Add("Ricochet");
                tier = Math.Max(tier, 1);
            }
            if (player && !direct)
            {
                stats.environmentKills++;
                pts += Balance.EnvironmentBonus;
                int links = Math.Max(1, k.cause.links);
                if (links > stats.bestChain) stats.bestChain = links;
                if (links >= 2)
                {
                    pts += Balance.ChainLinkBonus * (links - 1);
                    label.Add("Chain x" + links);
                    tier = 2;
                }
                else label.Add(EnvLabel(k.kind));
            }
            if (direct && k.cause.distance >= Balance.LongShotMinMetres)
            {
                pts += (int)(k.cause.distance * Balance.LongShotPerMetre);
                label.Add("Long shot " + (int)k.cause.distance + "m");
                tier = Math.Max(tier, 1);
            }
            if (direct && sameShot && !_focusThisShot)
            {
                pts += Balance.NoFocusKillBonus;
                label.Add("Unassisted");
            }
            if (multi >= 2)
            {
                label.Add(MultiLabel(multi));
                tier = Math.Max(tier, multi >= 3 ? 2 : 1);
            }
            if (label.Count == 0) label.Add(k.role == ActorRole.Boss ? "Contract fulfilled" : "Eliminated");

            Emit(string.Join(" · ", label.ToArray()), pts, k.worldPos, tier);
        }

        private static string EnvLabel(DamageKind kind)
        {
            switch (kind)
            {
                case DamageKind.Crush: return "Flattened";
                case DamageKind.Blast: return "Blown up";
                case DamageKind.Fire: return "Well done";
                case DamageKind.Fall: return "Gravity";
                case DamageKind.Shock: return "Shocking";
                case DamageKind.Frost: return "Cold case";
                case DamageKind.Hazard: return "Occupational hazard";
                case DamageKind.Drown: return "Man overboard";
                default: return "Indirect";
            }
        }

        private static string MultiLabel(int n)
        {
            switch (n)
            {
                case 2: return "Two for one";
                case 3: return "Hat-trick";
                case 4: return "Four-fold";
                case 5: return "Kebab";
                default: return "Statistically unlikely x" + n;
            }
        }

        public void OnPieceDestroyed(Cause cause, V2 pos, bool objective)
        {
            if (!cause.IsPlayer) return;
            stats.piecesDestroyed++;
            if (cause.links > stats.bestChain) stats.bestChain = cause.links;
            Emit(objective ? "Objective destroyed" : "Smash", objective ? 250 : Balance.PieceDestroyed, pos, objective ? 1 : 0);
        }

        public void OnRopeCut(Cause cause, V2 pos)
        {
            if (!cause.IsPlayer) return;
            stats.ropesCut++;
            Emit(cause.links == 0 ? "Snip" : "Severed", Balance.RopeCut, pos, 0);
        }

        public void OnExplosion(Cause cause, V2 pos)
        {
            if (!cause.IsPlayer) return;
            stats.explosions++;
            if (cause.links > stats.bestChain) stats.bestChain = cause.links;
            Emit("Boom", Balance.ExplosionBonus, pos, 1);
        }

        public void OnHostageFreed(V2 pos)
        {
            stats.hostagesFreed++;
            Emit("Rescued", Balance.HostageBonus, pos, 1);
        }

        public void OnPickup(PickupKind kind, V2 pos)
        {
            stats.pickups++;
            if (kind == PickupKind.Relic)
            {
                stats.relicFound = true;
                Emit("Relic", Balance.RelicBonus, pos, 2);
            }
            else if (kind == PickupKind.Coin) Emit("Coin", 50, pos, 0);
        }

        public void OnSwitch(V2 pos, bool objective)
        {
            if (objective) Emit("Sabotaged", 250, pos, 1);
        }

        /// <summary>Applies end-of-mission bonuses. Call once, on success.</summary>
        public void Finish(int arrowsLeft, float time)
        {
            stats.arrowsLeft = arrowsLeft;
            stats.time = time;
            if (arrowsLeft > 0) Emit("Arrows to spare x" + arrowsLeft, arrowsLeft * Balance.UnusedArrowBonus, V2.Zero, 0);
        }
    }

    public static class Objectives
    {
        public static bool Met(OptionalDef o, MissionStats s, MissionDef m)
        {
            switch (o.kind)
            {
                case OptKind.ArrowsAtMost: return s.arrowsFired <= o.n;
                case OptKind.NoCivilianHarm: return s.civiliansHarmed == 0;
                case OptKind.Headshots: return s.headshots >= o.n;
                case OptKind.MultiKill: return s.bestMultiKill >= o.n;
                case OptKind.ChainReaction: return s.bestChain >= o.n;
                case OptKind.Distance: return s.longestShot >= o.n;
                case OptKind.TimeUnder: return s.time <= o.n;
                case OptKind.FindRelic: return s.relicFound;
                case OptKind.NoFocus: return !s.usedFocus;
                case OptKind.RicochetKills: return s.ricochetKills >= o.n;
                case OptKind.DestroyPieces: return s.piecesDestroyed >= o.n;
                case OptKind.EnvironmentKills: return s.environmentKills >= o.n;
                case OptKind.AllHostiles: return s.kills >= m.CountHostiles();
                case OptKind.Score: return s.score >= o.n;
                case OptKind.StandardOnly: return !s.usedSpecial;
                case OptKind.CutRopes: return s.ropesCut >= o.n;
                case OptKind.Pickups: return s.pickups >= o.n;
                case OptKind.SpareGuards: return s.guardKills == 0;
                default: return false;
            }
        }

        public static string Describe(OptionalDef o)
        {
            switch (o.kind)
            {
                case OptKind.ArrowsAtMost: return o.n == 1 ? "Use a single arrow" : "Use no more than " + o.n + " arrows";
                case OptKind.NoCivilianHarm: return "Harm no bystanders";
                case OptKind.Headshots: return o.n == 1 ? "Land a headshot" : "Land " + o.n + " headshots";
                case OptKind.MultiKill: return "Eliminate " + o.n + " with one arrow";
                case OptKind.ChainReaction: return "Set off a " + o.n + "-link chain reaction";
                case OptKind.Distance: return "Fly an arrow " + o.n + " metres";
                case OptKind.TimeUnder: return "Finish within " + o.n + " seconds";
                case OptKind.FindRelic: return "Find the hidden relic";
                case OptKind.NoFocus: return "Never slow time";
                case OptKind.RicochetKills: return o.n == 1 ? "Eliminate someone off a ricochet" : o.n + " ricochet eliminations";
                case OptKind.DestroyPieces: return "Destroy " + o.n + " objects";
                case OptKind.EnvironmentKills: return o.n == 1 ? "Let the scenery do one" : "Let the scenery do " + o.n;
                case OptKind.AllHostiles: return "Leave no hostile standing";
                case OptKind.Score: return "Score " + o.n.ToString("N0");
                case OptKind.StandardOnly: return "Use only standard arrows";
                case OptKind.CutRopes: return o.n == 1 ? "Sever a rope" : "Sever " + o.n + " ropes";
                case OptKind.Pickups: return "Collect " + o.n + " pickups in flight";
                case OptKind.SpareGuards: return "Spare every guard";
                default: return o.kind.ToString();
            }
        }

        /// <summary>The primary objective as shown on the mission card.</summary>
        public static string DescribePrimary(MissionDef m)
        {
            int targets = m.CountActors(ActorRole.Target);
            int hostages = m.CountActors(ActorRole.Hostage);
            int pieces = m.CountObjectivePieces() + m.CountObjectiveSwitches();
            var parts = new List<string>(3);
            if (m.CountActors(ActorRole.Boss) > 0) parts.Add("Defeat " + (m.bossName ?? "the boss"));
            if (targets > 0) parts.Add(targets == 1 ? "Eliminate the target" : "Eliminate " + targets + " targets");
            if (hostages > 0) parts.Add(hostages == 1 ? "Free the captive" : "Free " + hostages + " captives");
            if (pieces > 0) parts.Add(m.type == MissionType.Siege ? (pieces == 1 ? "Bring it down" : "Destroy " + pieces + " structures") : (pieces == 1 ? "Sabotage the objective" : "Sabotage " + pieces + " objectives"));
            if (parts.Count == 0) parts.Add("Complete the contract");
            return string.Join(", ", parts.ToArray());
        }

        public static string TypeName(MissionType t)
        {
            switch (t)
            {
                case MissionType.Assassination: return "Assassination";
                case MissionType.Rescue: return "Rescue";
                case MissionType.Ambush: return "Ambush";
                case MissionType.Siege: return "Siege";
                case MissionType.Hunt: return "Monster Hunt";
                case MissionType.Sabotage: return "Sabotage";
                default: return "Boss";
            }
        }
    }
}
