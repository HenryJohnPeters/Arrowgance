using System;
using System.Collections.Generic;
using System.Linq;
using ArrowDynamics.Core;

namespace ArrowDynamics.Playtest
{
    /// <summary>
    /// What the archer brings to a mission. "base" is a fresh profile: no upgrades, the Old Yew.
    /// "fair" is what a player who cleared every earlier mission could have bought with the coins
    /// those missions pay (about 300 a mission, plus a boss bonus), spread across the tracks
    /// cheapest level first, with the bow the previous era's boss awards. Standard arrows only.
    /// </summary>
    public sealed class Kit
    {
        public string name = "base";
        public ArrowStats stats = ArrowStats.Default;
        public int extraArrows;
        public string summary = "base stats";

        /// <summary>Coins a player has earned on reaching this mission, all earlier ones cleared.</summary>
        public const int CoinsPerMission = 300, CoinsPerEra = 20 * CoinsPerMission + 600;

        public static Kit Base => new Kit();

        public static Kit For(string name, MissionDef m) => name == "fair" ? Fair(m) : Base;

        public static Kit Fair(MissionDef m)
        {
            int era = Math.Max(0, EraCatalog.IndexOf(m.eraId));
            int coins = era * CoinsPerEra + Math.Max(0, m.index - 1) * CoinsPerMission;
            var tracks = new[] { UpgradeTrack.Steering, UpgradeTrack.FocusCapacity, UpgradeTrack.Power, UpgradeTrack.Quiver, UpgradeTrack.FocusRegen, UpgradeTrack.Penetration };
            var level = tracks.ToDictionary(t => t, t => 0);
            while (true)
            {
                var next = tracks.Where(t => level[t] < Balance.Upgrade(t).costs.Length)
                                 .OrderBy(t => Balance.Upgrade(t).costs[level[t]]).FirstOrDefault(t => Balance.Upgrade(t).costs[level[t]] <= coins);
                if (!tracks.Any(t => level[t] < Balance.Upgrade(t).costs.Length && Balance.Upgrade(t).costs[level[t]] <= coins)) break;
                coins -= Balance.Upgrade(next).costs[level[next]];
                level[next]++;
            }
            float V(UpgradeTrack t) => Balance.Upgrade(t).values[level[t]];
            var bow = era > 0 ? Balance.Bows.FirstOrDefault(b => b.era == EraCatalog.All[era - 1].id) ?? Balance.Bows[0] : Balance.Bows[0];
            return new Kit
            {
                name = "fair",
                stats = new ArrowStats
                {
                    maxLaunchSpeed = V(UpgradeTrack.Power) * bow.power,
                    turnRate = V(UpgradeTrack.Steering) * bow.steering,
                    focusCapacity = V(UpgradeTrack.FocusCapacity) * bow.focus,
                    focusRegen = V(UpgradeTrack.FocusRegen) * bow.regen,
                    penetration = V(UpgradeTrack.Penetration) * bow.penetration,
                },
                extraArrows = (int)V(UpgradeTrack.Quiver) + bow.quiver,
                summary = $"{bow.name}; " + string.Join(", ", tracks.Where(t => level[t] > 0).Select(t => $"{Balance.Upgrade(t).name} {level[t]}")),
            };
        }
    }
}
