using System;
using System.Collections.Generic;

namespace ArrowDynamics.Core
{
    public sealed class AchievementInfo
    {
        public string id;
        public string name;
        public string desc;
        public string stat;
        public double threshold;
        public int reward;
    }

    public static class Achievements
    {
        private static AchievementInfo A(string id, string name, string desc, string stat, double threshold, int reward)
            => new AchievementInfo { id = id, name = name, desc = desc, stat = stat, threshold = threshold, reward = reward };

        public static readonly AchievementInfo[] All =
        {
            A("first_blood", "Gainfully Employed", "Complete your first contract.", Stat.MissionsCompleted, 1, 100),
            A("contracts_25", "Repeat Business", "Complete 25 contracts.", Stat.MissionsCompleted, 25, 300),
            A("contracts_120", "Fully Booked", "Complete 120 contracts.", Stat.MissionsCompleted, 120, 1500),
            A("kills_50", "Occupational Statistics", "Eliminate 50 hostiles.", Stat.Kills, 50, 200),
            A("kills_500", "A Body of Work", "Eliminate 500 hostiles.", Stat.Kills, 500, 1000),
            A("headshots_25", "Mind Over Matter", "Land 25 headshots.", Stat.Headshots, 25, 300),
            A("headshots_150", "Phrenologist", "Land 150 headshots.", Stat.Headshots, 150, 1000),
            A("ricochet_1", "Meant To Do That", "Eliminate someone off a ricochet.", Stat.RicochetKills, 1, 150),
            A("ricochet_30", "Angles", "30 ricochet eliminations.", Stat.RicochetKills, 30, 800),
            A("env_10", "Hands-Off Management", "Let the scenery handle 10 eliminations.", Stat.EnvironmentKills, 10, 200),
            A("env_100", "Health and Safety Nightmare", "Let the scenery handle 100 eliminations.", Stat.EnvironmentKills, 100, 1000),
            A("multi_3", "Hat-trick", "Three eliminations with a single arrow.", Stat.BestMultiKill, 3, 300),
            A("multi_5", "Economies of Scale", "Five eliminations with a single arrow.", Stat.BestMultiKill, 5, 1000),
            A("chain_3", "One Thing Led To Another", "Cause a three-link chain reaction.", Stat.BestChain, 3, 300),
            A("chain_5", "Rube Goldberg, Esq.", "Cause a five-link chain reaction.", Stat.BestChain, 5, 1200),
            A("long_100", "Postal Service", "Fly a single arrow 100 metres.", Stat.LongestShot, 100, 200),
            A("long_300", "Airmail", "Fly a single arrow 300 metres.", Stat.LongestShot, 300, 800),
            A("ropes_50", "Loose Ends", "Sever 50 ropes.", Stat.RopesCut, 50, 400),
            A("booms_40", "Subtlety", "Set off 40 explosions.", Stat.Explosions, 40, 400),
            A("smashed_300", "Breakages Must Be Paid For", "Destroy 300 objects.", Stat.PiecesDestroyed, 300, 600),
            A("rescued_20", "Reluctant Hero", "Free 20 captives.", Stat.HostagesFreed, 20, 500),
            A("one_arrow_10", "Thrift", "Complete 10 contracts with a single arrow.", Stat.OneArrowClears, 10, 600),
            A("no_focus_10", "Old-Fashioned", "Complete 10 contracts without slowing time.", Stat.NoFocusClears, 10, 600),
            A("perfect_30", "Attention To Detail", "Earn three stars on 30 contracts.", Stat.PerfectRuns, 30, 1000),
            A("stars_180", "Half The Sky", "Earn 180 stars.", Stat.TotalStars, 180, 1000),
            A("stars_360", "Completionist. Seek Help.", "Earn 360 stars.", Stat.TotalStars, 360, 5000),
            A("relics_20", "Light Fingers", "Find 20 relics.", Stat.Relics, 20, 600),
            A("relics_120", "Curator", "Find 120 relics.", Stat.Relics, 120, 3000),
            A("bosses_1", "Regime Change", "Defeat your first era boss.", Stat.BossesDefeated, 1, 400),
            A("bosses_6", "Historically Significant", "Defeat six era bosses.", Stat.BossesDefeated, 6, 3000),
            A("boss_egypt", "Ahead of Schedule", "Entomb Vizier Merenkau.", Stat.BossOf("egypt"), 1, 1000),
            A("dailies_7", "Regular", "Complete 7 daily contracts.", Stat.DailiesCompleted, 7, 700),
            A("focus_600", "Time Well Spent", "Spend 10 minutes in slow motion.", Stat.FocusSeconds, 600, 400),
            A("distance_42195", "Marathon", "Fly arrows a total of 42,195 metres.", Stat.Distance, 42195, 1000),
            A("share_1", "Look What I Did", "Share a replay.", Stat.ReplaysShared, 1, 200),
        };

        /// <summary>Unlocks anything newly earned and appends it to <paramref name="newly"/>.</summary>
        public static void Evaluate(Profile p, List<AchievementInfo> newly)
        {
            foreach (var a in All)
            {
                if (p.data.achievements.Contains(a.id)) continue;
                if (p.GetStat(a.stat) >= a.threshold)
                {
                    p.data.achievements.Add(a.id);
                    newly?.Add(a);
                }
            }
        }

        public static float Progress(Profile p, AchievementInfo a)
            => p.data.achievements.Contains(a.id) ? 1f : MathX.Clamp01((float)(p.GetStat(a.stat) / a.threshold));
    }

    public enum DailyModifier { Gale, Featherweight, HeavyAir, LeanQuiver, Purist, Unblinking, Hasty, Overcharged }

    public sealed class DailyChallenge
    {
        public int day;
        public MissionDef mission;
        public DailyModifier modifier;
        public string title;
        public string desc;

        // Runtime rule changes.
        public float gravityScale = 1f;
        public V2 extraWind;
        public int quiverOverride;
        public float regenScale = 1f;
        public float focusScale = 1f;
        public bool standardOnly;
        public float timeLimit;
        public float speedScale = 1f;

        /// <summary>Days since 1 Jan 2020 (UTC) — stable across devices and time zones.</summary>
        public static int DayNumber(DateTime utcNow) => (int)(utcNow.Date - new DateTime(2020, 1, 1)).TotalDays;

        /// <summary>
        /// Deterministically picks today's contract from missions the player has already beaten
        /// (so the daily never spoils or gates the campaign), plus a rule twist.
        /// </summary>
        public static DailyChallenge For(int day, Profile profile)
        {
            var pool = new List<MissionDef>();
            foreach (var era in EraCatalog.All)
            {
                if (!profile.Owns(era)) continue; // a refunded or unrestored pack never comes back as a daily
                foreach (var m in era.Missions)
                    if (profile.IsCompleted(m.id) && m.tutorial == null) pool.Add(m);
            }
            if (pool.Count == 0) return null;

            var rng = new Rng(day * 7919 + 17);
            var c = new DailyChallenge { day = day, mission = pool[rng.Range(0, pool.Count)] };
            var mods = (DailyModifier[])Enum.GetValues(typeof(DailyModifier));
            c.modifier = mods[rng.Range(0, mods.Length)];
            switch (c.modifier)
            {
                case DailyModifier.Gale:
                    c.extraWind = new V2(rng.Chance(0.5f) ? -5f : 5f, 0f);
                    c.title = "Gale Warning"; c.desc = "A stiff " + (c.extraWind.x < 0 ? "headwind" : "tailwind") + " across the whole level."; break;
                case DailyModifier.Featherweight:
                    c.gravityScale = 0.55f; c.title = "Featherweight"; c.desc = "Gravity is having an off day."; break;
                case DailyModifier.HeavyAir:
                    c.gravityScale = 1.5f; c.title = "Leaden Skies"; c.desc = "Everything falls faster. Especially arrows."; break;
                case DailyModifier.LeanQuiver:
                    c.quiverOverride = Math.Max(1, c.mission.quiver - 1); c.title = "Lean Quiver"; c.desc = "Fewer arrows, and your upgrades stay at home."; break;
                case DailyModifier.Purist:
                    c.standardOnly = true; c.title = "Purist"; c.desc = "Standard arrows only."; break;
                case DailyModifier.Unblinking:
                    c.regenScale = 0f; c.focusScale = 1.6f; c.title = "Unblinking"; c.desc = "Extra focus, but it does not come back."; break;
                case DailyModifier.Hasty:
                    c.timeLimit = 60f; c.title = "Against the Clock"; c.desc = "Sixty seconds. The client has a train to catch."; break;
                default:
                    c.speedScale = 1.25f; c.title = "Overcharged"; c.desc = "The bow is in a mood. Arrows launch 25% faster."; break;
            }
            return c;
        }

        public static bool IsDoneToday(Profile p, int day) => p.data.dailyLastDay == day;

        public static void MarkDone(Profile p, int day)
        {
            p.data.dailyStreak = p.data.dailyLastDay == day - 1 ? p.data.dailyStreak + 1 : 1;
            p.data.dailyLastDay = day;
        }
    }
}
