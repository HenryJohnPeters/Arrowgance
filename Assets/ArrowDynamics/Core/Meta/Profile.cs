using System;
using System.Collections.Generic;

namespace ArrowDynamics.Core
{
    // ---------------------------------------------------------------------------------------------
    //  Persistent player data. SaveData is a plain serialisable object graph (lists and fields
    //  only, so it round-trips through any JSON serialiser); Profile wraps it with the rules.
    // ---------------------------------------------------------------------------------------------

    [Serializable]
    public sealed class MissionRecord
    {
        public string id;
        public bool completed;
        public bool opt1;
        public bool opt2;
        public bool relic;
        public int bestScore;
        public float bestTime;
        public int plays;

        public int Stars => (completed ? 1 : 0) + (completed && opt1 ? 1 : 0) + (completed && opt2 ? 1 : 0);
    }

    [Serializable]
    public sealed class StatEntry
    {
        public string key;
        public double value;
    }

    [Serializable]
    public sealed class SettingsData
    {
        public float music = 0.7f;
        public float sfx = 0.9f;
        public bool haptics = true;
        public bool leftHanded;
        /// <summary>0 battery saver, 1 balanced, 2 high.</summary>
        public int quality = 1;
        public bool reduceFlashes;
        public bool invertSteer;
        public bool showTrajectory = true;
        public float steerSensitivity = 1f;
    }

    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 2;

        public int version = CurrentVersion;
        public long coins = Balance.StartingCoins;
        public List<MissionRecord> missions = new List<MissionRecord>();
        public int[] upgrades = new int[7];
        public List<string> unlocks = new List<string>();
        public string bow = "yew";
        public string outfit = "leathers";
        public string trail = "plain";
        /// <summary>Special arrow ids packed for the next mission, in quiver order.</summary>
        public List<string> loadout = new List<string>();
        public SettingsData settings = new SettingsData();
        public List<StatEntry> stats = new List<StatEntry>();
        public List<string> achievements = new List<string>();
        /// <summary>One-off flags: era arrival scenes seen, tutorials finished, and so on.</summary>
        public List<string> flags = new List<string>();
        public int dailyLastDay;
        public int dailyStreak;
        public int dailyBestScore;
        public bool removeAds;
        /// <summary>The Royal Warrant: the full game. Cached here so it works offline; restored from the store.</summary>
        public bool premium;
        /// <summary>UTC day number on which the warrant holder last collected the daily stipend.</summary>
        public int stipendDay;
        public int missionsSinceAd;
        public long lastSavedTicks;
        public double playSeconds;
    }

    public sealed class RewardSummary
    {
        public int stars;
        public int newStars;
        public int coinsFromScore;
        public int coinsFromStars;
        public int coinsFromBonus;
        /// <summary>Extra coins paid because the player holds the Royal Warrant (included in TotalCoins).</summary>
        public int coinsFromWarrant;
        public bool firstClear;
        public bool newBest;
        public bool newRelic;
        public bool eraCompleted;
        public string nextEraId;
        public bool opt1;
        public bool opt2;
        public readonly List<string> unlocks = new List<string>();
        public readonly List<AchievementInfo> achievements = new List<AchievementInfo>();
        public int TotalCoins => coinsFromScore + coinsFromStars + coinsFromBonus + coinsFromWarrant;
    }

    public sealed class Profile
    {
        /// <summary>
        /// Set at boot by a paid "Premium Edition" build (scripting define ARROW_PREMIUM_EDITION): every
        /// save is treated as holding the Royal Warrant and no advert SDK is ever started.
        /// </summary>
        public static bool PremiumEdition;

        public SaveData data;
        private readonly Dictionary<string, MissionRecord> _records = new Dictionary<string, MissionRecord>();
        private readonly Dictionary<string, StatEntry> _stats = new Dictionary<string, StatEntry>();
        private readonly HashSet<string> _unlocks = new HashSet<string>();
        private readonly HashSet<string> _flags = new HashSet<string>();

        /// <summary>Raised after any change that should be persisted.</summary>
        public event Action Changed;

        public Profile(SaveData save = null)
        {
            data = Sanitise(save ?? new SaveData());
            Reindex();
        }

        /// <summary>Repairs anything a truncated, hand-edited or older-version save might be missing.</summary>
        public static SaveData Sanitise(SaveData d)
        {
            if (d.missions == null) d.missions = new List<MissionRecord>();
            if (d.unlocks == null) d.unlocks = new List<string>();
            if (d.loadout == null) d.loadout = new List<string>();
            if (d.settings == null) d.settings = new SettingsData();
            if (d.stats == null) d.stats = new List<StatEntry>();
            if (d.achievements == null) d.achievements = new List<string>();
            if (d.flags == null) d.flags = new List<string>();
            int tracks = Balance.Upgrades.Length;
            if (d.upgrades == null || d.upgrades.Length != tracks)
            {
                var up = new int[tracks];
                if (d.upgrades != null) Array.Copy(d.upgrades, up, Math.Min(tracks, d.upgrades.Length));
                d.upgrades = up;
            }
            for (int i = 0; i < tracks; i++) d.upgrades[i] = MathX.Clamp(d.upgrades[i], 0, Balance.Upgrades[i].MaxLevel);
            if (d.coins < 0) d.coins = 0;
            d.missions.RemoveAll(r => r == null || string.IsNullOrEmpty(r.id));
            d.stats.RemoveAll(s => s == null || string.IsNullOrEmpty(s.key));
            d.settings.music = MathX.Clamp01(d.settings.music);
            d.settings.sfx = MathX.Clamp01(d.settings.sfx);
            d.settings.quality = MathX.Clamp(d.settings.quality, 0, 2);
            if (d.settings.steerSensitivity < 0.4f || d.settings.steerSensitivity > 2.5f) d.settings.steerSensitivity = 1f;

            // v1 -> v2: steering sensitivity and trajectory guide were added; defaults above cover them.
            if (d.version < 2) { d.settings.showTrajectory = true; }
            d.version = SaveData.CurrentVersion;

            if (string.IsNullOrEmpty(d.bow)) d.bow = "yew";
            if (string.IsNullOrEmpty(d.outfit)) d.outfit = "leathers";
            if (string.IsNullOrEmpty(d.trail)) d.trail = "plain";
            return d;
        }

        private void Reindex()
        {
            _records.Clear(); _stats.Clear(); _unlocks.Clear(); _flags.Clear();
            foreach (var r in data.missions) _records[r.id] = r;
            foreach (var s in data.stats) _stats[s.key] = s;
            foreach (var u in data.unlocks) _unlocks.Add(u);
            foreach (var f in data.flags) _flags.Add(f);
            // Things everyone owns.
            _unlocks.Add("arrow:standard"); _unlocks.Add("bow:yew"); _unlocks.Add("outfit:leathers"); _unlocks.Add("trail:plain");
            if (!IsUnlocked("bow:" + data.bow)) data.bow = "yew";
            if (!IsUnlocked("outfit:" + data.outfit)) data.outfit = "leathers";
            if (!IsUnlocked("trail:" + data.trail)) data.trail = "plain";
            data.loadout.RemoveAll(a => Balance.Arrow(a) == null || !IsUnlocked("arrow:" + a));
        }

        private void Touch() => Changed?.Invoke();

        // ------------------------------------------------------------------ records & gating
        public MissionRecord Record(string missionId)
        {
            return missionId != null && _records.TryGetValue(missionId, out var r) ? r : null;
        }

        private MissionRecord RecordOrCreate(string missionId)
        {
            if (!_records.TryGetValue(missionId, out var r))
            {
                r = new MissionRecord { id = missionId };
                _records[missionId] = r;
                data.missions.Add(r);
            }
            return r;
        }

        public int Stars(string missionId) => Record(missionId)?.Stars ?? 0;
        public bool IsCompleted(string missionId) => Record(missionId)?.completed ?? false;

        public int TotalStars
        {
            get { int n = 0; foreach (var r in data.missions) n += r.Stars; return n; }
        }

        public int EraStars(EraDef era)
        {
            int n = 0;
            foreach (var m in era.Missions) n += Stars(m.id);
            return n;
        }

        public int EraCompleted(EraDef era)
        {
            int n = 0;
            foreach (var m in era.Missions) if (IsCompleted(m.id)) n++;
            return n;
        }

        public int RelicCount
        {
            get { int n = 0; foreach (var r in data.missions) if (r.relic) n++; return n; }
        }

        /// <summary>True for launch eras, and for premium eras once their pack has been bought.</summary>
        public bool Owns(EraDef era) => era != null && (era.pack == null || IsUnlocked(era.pack));

        /// <summary>The era's final boss has been beaten (an era with no missions counts as beaten).</summary>
        public bool IsEraBeaten(EraDef era)
        {
            var ms = era.Missions;
            return ms.Length == 0 || IsCompleted(ms[ms.Length - 1].id);
        }

        /// <summary>
        /// An era opens when the boss of the era before it on its track has been defeated. Premium eras must
        /// also be owned; the first of them opens once the first launch era is beaten, so the player has
        /// learnt to aim and steer, and each later one when the premium era before it falls.
        /// </summary>
        public bool IsEraUnlocked(EraDef era)
        {
            if (era == null || !Owns(era)) return false;
            var prev = EraCatalog.Previous(era);
            if (prev != null) return IsEraBeaten(prev);
            if (!era.Premium) return true;
            var first = EraCatalog.FirstLaunchEra;
            return first == null || IsEraBeaten(first);
        }

        /// <summary>Contracts in every era the player owns: the denominator for stars and relics.</summary>
        public int OwnedMissionCount
        {
            get
            {
                int n = 0;
                foreach (var era in EraCatalog.All) if (Owns(era)) n += era.Missions.Length;
                return n;
            }
        }

        public bool IsMissionUnlocked(MissionDef m)
        {
            var era = EraCatalog.Get(m.eraId);
            if (era == null || !IsEraUnlocked(era)) return false;
            if (m.index <= 1) return true;
            return IsCompleted(era.Missions[m.index - 2].id);
        }

        // ------------------------------------------------------------------ the Royal Warrant
        /// <summary>True when this player has the full game, by purchase or because this is the paid edition.</summary>
        public bool IsPremium => data.premium || PremiumEdition;

        /// <summary>No interstitials: the Royal Warrant or the older ad-free purchase.</summary>
        public bool AdsRemoved => IsPremium || data.removeAds;

        /// <summary>
        /// True for launch eras beyond the free ones, whose later contracts need the Royal Warrant. Premium eras
        /// are never warrant eras: they are sold whole as their own pack (The Extended Warranty).
        /// </summary>
        public static bool IsWarrantEra(EraDef era) => era != null && !era.Premium && EraCatalog.IndexOf(era.id) >= Balance.FreeEras;

        /// <summary>
        /// True when this contract is part of the full game and the player does not hold the warrant. The
        /// opening contracts of every era stay free as a taster, and a contract already completed is never
        /// taken away (daily contracts only ever use completed ones, so they are never gated).
        /// </summary>
        public bool RequiresPremium(MissionDef m)
        {
            if (m == null || IsPremium) return false;
            if (!IsWarrantEra(EraCatalog.Get(m.eraId))) return false;
            if (m.index <= Balance.TasterContracts) return false;
            return !IsCompleted(m.id);
        }

        /// <summary>Progression allows it and the player's edition includes it.</summary>
        public bool CanPlay(MissionDef m) => IsMissionUnlocked(m) && !RequiresPremium(m);

        /// <summary>Contracts the warrant would open right now for this player (for the offer's headline).</summary>
        public int ContractsBehindWarrant()
        {
            int n = 0;
            foreach (var era in EraCatalog.All)
                foreach (var m in era.Missions)
                    if (RequiresPremium(m)) n++;
            return n;
        }

        public bool CanClaimStipend(int utcDay) => IsPremium && data.stipendDay != utcDay;

        /// <summary>Pays the warrant holder's daily stipend once per UTC day. Returns the coins paid (0 if not due).</summary>
        public int ClaimStipend(int utcDay)
        {
            if (!CanClaimStipend(utcDay)) return 0;
            data.stipendDay = utcDay;
            AddCoins(Balance.PremiumDailyStipend);
            return Balance.PremiumDailyStipend;
        }

        /// <summary>
        /// Grants everything the Royal Warrant includes. Safe to call any number of times (stores re-deliver
        /// non-consumables on restore and at start-up); the welcome purse is paid only the first time.
        /// </summary>
        private void GrantPremium()
        {
            if (!data.premium)
            {
                data.premium = true;
                data.coins += Balance.PremiumWelcomeCoins;
                AddStat(Stat.CoinsEarned, Balance.PremiumWelcomeCoins);
            }
            GrantWardrobe();
            foreach (var b in Balance.Bows) if (b.premium) Unlock("bow:" + b.id);
        }

        private void GrantWardrobe()
        {
            foreach (var o in Balance.Outfits) if (o.premium) Unlock("outfit:" + o.id);
            foreach (var t in Balance.Trails) if (t.premium) Unlock("trail:" + t.id);
        }

        /// <summary>True if the player already owns what a product grants (non-consumables only).</summary>
        public bool OwnsProduct(string productId)
        {
            if (productId == Balance.ProductPremium) return IsPremium;
            if (productId == Balance.ProductRemoveAds) return AdsRemoved;
            if (productId == Balance.ProductWarranty) return IsUnlocked(Balance.PackWarranty);
            if (productId == Balance.ProductWardrobe)
            {
                foreach (var o in Balance.Outfits) if (o.premium && !IsUnlocked("outfit:" + o.id)) return false;
                foreach (var t in Balance.Trails) if (t.premium && !IsUnlocked("trail:" + t.id)) return false;
                return true;
            }
            return false;
        }

        /// <summary>The furthest mission the player can currently start: where "Continue" goes.</summary>
        public MissionDef Frontier()
        {
            MissionDef last = null;
            foreach (var era in EraCatalog.All)
            {
                // Skip rather than stop: premium eras sit after the launch campaign but open independently of it.
                if (!IsEraUnlocked(era)) continue;
                foreach (var m in era.Missions)
                {
                    last = m;
                    if (!IsCompleted(m.id)) return m;
                }
            }
            return last;
        }

        // ------------------------------------------------------------------ unlocks, equipment
        public bool IsUnlocked(string unlockId) => _unlocks.Contains(unlockId);

        public bool Unlock(string unlockId)
        {
            if (string.IsNullOrEmpty(unlockId) || !_unlocks.Add(unlockId)) return false;
            data.unlocks.Add(unlockId);
            Touch();
            return true;
        }

        public bool HasFlag(string flag) => _flags.Contains(flag);

        public void SetFlag(string flag)
        {
            if (_flags.Add(flag)) { data.flags.Add(flag); Touch(); }
        }

        public bool Equip(string unlockId)
        {
            if (!IsUnlocked(unlockId)) return false;
            int c = unlockId.IndexOf(':');
            string kind = unlockId.Substring(0, c), id = unlockId.Substring(c + 1);
            if (kind == "bow") data.bow = id;
            else if (kind == "outfit") data.outfit = id;
            else if (kind == "trail") data.trail = id;
            else return false;
            Touch();
            return true;
        }

        public bool CanAfford(int cost) => data.coins >= cost;

        public void AddCoins(int amount)
        {
            data.coins = Math.Max(0, data.coins + amount);
            if (amount > 0) AddStat(Stat.CoinsEarned, amount);
            Touch();
        }

        /// <summary>Buys a coin-priced outfit or trail. Returns false if unaffordable, premium or already owned.</summary>
        public bool BuyCosmetic(string unlockId)
        {
            if (IsUnlocked(unlockId)) return false;
            int cost;
            if (unlockId.StartsWith("outfit:"))
            {
                var o = Balance.Outfit(unlockId.Substring(7));
                if (o.premium || o.earnedBy != null || "outfit:" + o.id != unlockId) return false;
                cost = o.cost;
            }
            else if (unlockId.StartsWith("trail:"))
            {
                var t = Balance.Trail(unlockId.Substring(6));
                if (t.premium || t.earnedBy != null || "trail:" + t.id != unlockId) return false;
                cost = t.cost;
            }
            else return false;
            if (!CanAfford(cost)) return false;
            data.coins -= cost;
            Unlock(unlockId);
            return true;
        }

        public void GrantProduct(string productId)
        {
            if (productId == Balance.ProductPremium) GrantPremium();
            else if (productId == Balance.ProductRemoveAds) data.removeAds = true;
            else if (productId == Balance.ProductWarranty) Unlock(Balance.PackWarranty);
            else if (productId == Balance.ProductWardrobe) GrantWardrobe();
            else
            {
                var p = Balance.Product(productId);
                if (p != null && p.coins > 0) data.coins += p.coins;
            }
            Touch();
        }

        // ------------------------------------------------------------------ upgrades
        public int UpgradeLevel(UpgradeTrack t) => data.upgrades[(int)t];
        public float UpgradeValue(UpgradeTrack t) => Balance.Upgrade(t).values[UpgradeLevel(t)];

        /// <summary>Cost of the next level, or -1 when maxed.</summary>
        public int UpgradeCost(UpgradeTrack t)
        {
            var u = Balance.Upgrade(t);
            int lvl = UpgradeLevel(t);
            return lvl >= u.MaxLevel ? -1 : u.costs[lvl];
        }

        public bool BuyUpgrade(UpgradeTrack t)
        {
            int cost = UpgradeCost(t);
            if (cost < 0 || !CanAfford(cost)) return false;
            data.coins -= cost;
            data.upgrades[(int)t]++;
            AddStat(Stat.UpgradesBought, 1);
            Touch();
            return true;
        }

        public ArrowStats ArrowStats()
        {
            var bow = Balance.Bow(data.bow);
            return new ArrowStats
            {
                maxLaunchSpeed = UpgradeValue(UpgradeTrack.Power) * bow.power,
                turnRate = UpgradeValue(UpgradeTrack.Steering) * bow.steering,
                focusCapacity = UpgradeValue(UpgradeTrack.FocusCapacity) * bow.focus,
                focusRegen = UpgradeValue(UpgradeTrack.FocusRegen) * bow.regen,
                penetration = UpgradeValue(UpgradeTrack.Penetration) * bow.penetration,
            };
        }

        public int QuiverSize(MissionDef m) => m.quiver + (int)UpgradeValue(UpgradeTrack.Quiver) + Balance.Bow(data.bow).quiver;
        public int SpecialSlots => (int)UpgradeValue(UpgradeTrack.SpecialSlots);

        public List<ArrowType> UnlockedArrows()
        {
            var list = new List<ArrowType>();
            foreach (var a in Balance.Arrows) if (IsUnlocked("arrow:" + a.id)) list.Add(a.type);
            return list;
        }

        /// <summary>Replaces the packed special arrows, trimmed to what is owned and what fits.</summary>
        public void SetLoadout(List<string> arrowIds)
        {
            data.loadout.Clear();
            foreach (var id in arrowIds)
            {
                if (data.loadout.Count >= SpecialSlots) break;
                if (id != "standard" && Balance.Arrow(id) != null && IsUnlocked("arrow:" + id)) data.loadout.Add(id);
            }
            Touch();
        }

        /// <summary>
        /// The quiver for a mission, in firing order: standard arrows first, packed specials last,
        /// so a special is never the only way to open a level.
        /// </summary>
        public List<ArrowType> BuildQuiver(MissionDef m, int sizeOverride = 0)
        {
            int size = sizeOverride > 0 ? sizeOverride : QuiverSize(m);
            var q = new List<ArrowType>(size);
            int specials = Math.Min(Math.Min(data.loadout.Count, SpecialSlots), Math.Max(0, size - 1));
            for (int i = 0; i < size - specials; i++) q.Add(ArrowType.Standard);
            for (int i = 0; i < specials; i++) q.Add(Balance.Arrow(data.loadout[i]).type);
            return q;
        }

        // ------------------------------------------------------------------ statistics
        public double GetStat(string key) => _stats.TryGetValue(key, out var s) ? s.value : 0;

        public void AddStat(string key, double amount)
        {
            if (!_stats.TryGetValue(key, out var s)) { s = new StatEntry { key = key }; _stats[key] = s; data.stats.Add(s); }
            s.value += amount;
        }

        public void MaxStat(string key, double value)
        {
            if (!_stats.TryGetValue(key, out var s)) { s = new StatEntry { key = key }; _stats[key] = s; data.stats.Add(s); }
            if (value > s.value) s.value = value;
        }

        // ------------------------------------------------------------------ results
        /// <summary>
        /// Banks a successful mission: stars, best score, coins, unlocks, statistics, achievements.
        /// </summary>
        public RewardSummary CompleteMission(MissionDef m, MissionStats s, bool daily = false)
        {
            var sum = new RewardSummary();
            var rec = RecordOrCreate(m.id);
            int before = rec.Stars;
            sum.firstClear = !rec.completed;
            sum.opt1 = m.optionals.Count > 0 && Objectives.Met(m.optionals[0], s, m);
            sum.opt2 = m.optionals.Count > 1 && Objectives.Met(m.optionals[1], s, m);
            sum.stars = 1 + (sum.opt1 ? 1 : 0) + (sum.opt2 ? 1 : 0);

            rec.plays++;
            rec.completed = true;
            rec.opt1 |= sum.opt1;
            rec.opt2 |= sum.opt2;
            if (s.score > rec.bestScore) { rec.bestScore = s.score; sum.newBest = true; }
            if (rec.bestTime <= 0f || s.time < rec.bestTime) rec.bestTime = s.time;
            if (s.relicFound && !rec.relic) { rec.relic = true; sum.newRelic = true; }
            sum.newStars = rec.Stars - before;

            sum.coinsFromScore = (int)(s.score * Balance.CoinsPerScore);
            sum.coinsFromStars = sum.newStars * Balance.CoinsPerNewStar;
            if (sum.firstClear) sum.coinsFromBonus += m.type == MissionType.Boss ? Balance.CoinsBossClear : Balance.CoinsFirstClear;
            if (sum.newRelic) sum.coinsFromBonus += Balance.CoinsPerRelic;

            var era = EraCatalog.Get(m.eraId);
            if (era != null && sum.firstClear)
            {
                if (era.rewards.TryGetValue(m.index, out var reward) && Unlock(reward)) sum.unlocks.Add(reward);
                if (m.index == era.Missions.Length)
                {
                    sum.eraCompleted = true;
                    var next = EraCatalog.Next(era.id);
                    sum.nextEraId = next?.id;
                    if (!string.IsNullOrEmpty(era.rewardBow) && Unlock("bow:" + era.rewardBow)) sum.unlocks.Add("bow:" + era.rewardBow);
                    AddStat(Stat.BossesDefeated, 1);
                    AddStat(Stat.BossOf(era.id), 1);
                }
            }
            if (RelicCount >= 40 && Unlock("outfit:relic_hunter")) sum.unlocks.Add("outfit:relic_hunter");

            if (daily)
            {
                sum.coinsFromBonus += Balance.DailyReward;
                AddStat(Stat.DailiesCompleted, 1);
                if (s.score > data.dailyBestScore) data.dailyBestScore = s.score;
            }
            // The warrant doubles the same payout a free player can double by watching an advert.
            if (IsPremium)
                sum.coinsFromWarrant = (int)((sum.coinsFromScore + sum.coinsFromStars + sum.coinsFromBonus) * (Balance.PremiumCoinMultiplier - 1f));

            data.coins += sum.TotalCoins;
            AddStat(Stat.CoinsEarned, sum.TotalCoins);
            data.missionsSinceAd++;

            AddStat(Stat.MissionsCompleted, 1);
            AddStat(Stat.Kills, s.kills);
            AddStat(Stat.Headshots, s.headshots);
            AddStat(Stat.RicochetKills, s.ricochetKills);
            AddStat(Stat.EnvironmentKills, s.environmentKills);
            AddStat(Stat.RopesCut, s.ropesCut);
            AddStat(Stat.PiecesDestroyed, s.piecesDestroyed);
            AddStat(Stat.Explosions, s.explosions);
            AddStat(Stat.ArrowsFired, s.arrowsFired);
            AddStat(Stat.Distance, s.totalDistance);
            AddStat(Stat.FocusSeconds, s.focusSeconds);
            AddStat(Stat.HostagesFreed, s.hostagesFreed);
            AddStat(Stat.CiviliansHarmed, s.civiliansHarmed);
            MaxStat(Stat.BestMultiKill, s.bestMultiKill);
            MaxStat(Stat.BestChain, s.bestChain);
            MaxStat(Stat.LongestShot, s.longestShot);
            MaxStat(Stat.BestScore, s.score);
            if (sum.stars == 3) AddStat(Stat.PerfectRuns, 1);
            if (s.arrowsFired == 1) AddStat(Stat.OneArrowClears, 1);
            if (!s.usedFocus) AddStat(Stat.NoFocusClears, 1);
            MaxStat(Stat.TotalStars, TotalStars);
            MaxStat(Stat.Relics, RelicCount);

            Achievements.Evaluate(this, sum.achievements);
            foreach (var a in sum.achievements) data.coins += a.reward;

            Touch();
            return sum;
        }

        /// <summary>Records a failed or abandoned attempt (statistics only).</summary>
        public void RecordAttempt(MissionDef m, MissionStats s)
        {
            RecordOrCreate(m.id).plays++;
            AddStat(Stat.ArrowsFired, s.arrowsFired);
            AddStat(Stat.Kills, s.kills);
            AddStat(Stat.Distance, s.totalDistance);
            AddStat(Stat.MissionsFailed, 1);
            Touch();
        }

        public bool ShouldShowInterstitial()
        {
            return !AdsRemoved && data.missionsSinceAd >= Balance.InterstitialEvery;
        }

        public void InterstitialShown() { data.missionsSinceAd = 0; Touch(); }
    }

    public static class Stat
    {
        public const string MissionsCompleted = "missions";
        public const string MissionsFailed = "fails";
        public const string Kills = "kills";
        public const string Headshots = "headshots";
        public const string RicochetKills = "ricochet";
        public const string EnvironmentKills = "env";
        public const string RopesCut = "ropes";
        public const string PiecesDestroyed = "smashed";
        public const string Explosions = "booms";
        public const string ArrowsFired = "arrows";
        public const string Distance = "distance";
        public const string FocusSeconds = "focus";
        public const string HostagesFreed = "rescued";
        public const string CiviliansHarmed = "oops";
        public const string BestMultiKill = "multi";
        public const string BestChain = "chain";
        public const string LongestShot = "longshot";
        public const string BestScore = "bestscore";
        public const string PerfectRuns = "perfect";
        public const string OneArrowClears = "onearrow";
        public const string NoFocusClears = "nofocus";
        public const string TotalStars = "stars";
        public const string Relics = "relics";
        public const string BossesDefeated = "bosses";
        public const string DailiesCompleted = "dailies";
        public const string CoinsEarned = "coins";
        public const string UpgradesBought = "upgrades";
        public const string ReplaysShared = "shares";
        /// <summary>Set to 1 when the named era's final boss is first beaten.</summary>
        public static string BossOf(string eraId) => "boss:" + eraId;
    }
}
