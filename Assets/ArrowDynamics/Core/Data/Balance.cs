using System.Collections.Generic;

namespace ArrowDynamics.Core
{
    public enum ArrowType { Standard, Fire, Split, Pierce, Explosive, Frost, Shock }

    public enum UpgradeTrack { Quiver, Power, Penetration, Steering, FocusCapacity, FocusRegen, SpecialSlots }

    public sealed class ArrowTypeInfo
    {
        public ArrowType type;
        public string id;
        public string name;
        public string desc;
        /// <summary>Hex colour used for the head, trail and UI chip.</summary>
        public string colour;
    }

    public sealed class UpgradeInfo
    {
        public UpgradeTrack track;
        public string name;
        public string desc;
        /// <summary>values[0] is the starting value; values[n] is the value at level n.</summary>
        public float[] values;
        /// <summary>costs[n] is the coin price of going from level n to n + 1.</summary>
        public int[] costs;
        public string unit;

        public int MaxLevel => values.Length - 1;
    }

    public sealed class BowInfo
    {
        public string id;
        public string name;
        public string desc;
        public string perk;
        /// <summary>Era whose boss awards it; "" = owned from the start.</summary>
        public string era;
        public float power = 1f;
        public float steering = 1f;
        public float focus = 1f;
        public float regen = 1f;
        public float penetration = 1f;
        /// <summary>Extra arrows in the quiver.</summary>
        public int quiver;
        /// <summary>Granted by the Royal Warrant rather than by an era boss.</summary>
        public bool premium;
    }

    public sealed class OutfitInfo
    {
        public string id;
        public string name;
        public string desc;
        public int cost;
        /// <summary>Sold only through the cosmetic bundle rather than for coins.</summary>
        public bool premium;
        /// <summary>Awarded by play (relics, eras) instead of bought.</summary>
        public string earnedBy;
    }

    public sealed class TrailInfo
    {
        public string id;
        public string name;
        public string colour;
        public string colour2;
        public int cost;
        public bool premium;
        /// <summary>Awarded by play (an era reward) instead of bought.</summary>
        public string earnedBy;
    }

    public sealed class ProductInfo
    {
        public string id;
        public string name;
        public string desc;
        /// <summary>Fallback display price when the store has not supplied a localised one.</summary>
        public string price;
        public bool consumable;
        public int coins;
        /// <summary>One-line selling points shown on the product card, best first.</summary>
        public string[] perks;
    }

    /// <summary>One line of the Royal Warrant's pitch: what you get, and what the free game does instead.</summary>
    public sealed class PremiumPerk
    {
        public string icon;
        public string title;
        public string detail;
        /// <summary>What the free game offers in the same spot, for the side-by-side comparison.</summary>
        public string free;
    }

    /// <summary>All tunable numbers live here so balancing never means hunting through gameplay code.</summary>
    public static class Balance
    {
        // ------------------------------------------------------------------ flight
        public const float Gravity = 13.5f;
        public const float MinLaunchSpeed = 14f;
        /// <summary>Aerodynamic drag, per (m/s) of speed per second.</summary>
        public const float Drag = 0.003f;
        /// <summary>Fraction of speed bled per radian turned.</summary>
        public const float TurnBleed = 0.055f;
        /// <summary>Below this speed the fletching stops biting and steering fades out.</summary>
        public const float StallSpeed = 7f;
        public const float MaxSpeed = 70f;
        /// <summary>Game-time scale while focusing.</summary>
        public const float FocusTimeScale = 0.2f;
        /// <summary>Focus must recover to this fraction after being emptied before it can be used again.</summary>
        public const float FocusRearm = 0.2f;
        /// <summary>Seconds of real time for the time scale to ease in and out.</summary>
        public const float FocusEaseIn = 0.12f;
        public const float FocusEaseOut = 0.22f;
        /// <summary>Steer input (1 = the edge of the thumb ring) below which the drag is ignored as a resting thumb.</summary>
        public const float SteerDeadZone = 0.08f;
        /// <summary>Steer input that gives the full turn rate. Well inside the ring, so a short drag steers firmly.</summary>
        public const float SteerFullDeflection = 0.45f;
        /// <summary>Real seconds over which the thumb's steer input is smoothed, so a wavering thumb does not wobble the arrow.</summary>
        public const float SteerSmoothing = 0.05f;
        /// <summary>Hard cap on one arrow's flight, in game seconds, so nothing circles forever.</summary>
        public const float MaxFlightTime = 40f;
        /// <summary>Full draw distance in screen-height fractions.</summary>
        public const float FullDraw = 0.28f;

        // ------------------------------------------------------------------ scoring
        public const int HeadshotBonus = 150;
        public const int RicochetBonus = 200;
        public const int EnvironmentBonus = 150;
        public const int LongShotPerMetre = 4;
        public const float LongShotMinMetres = 40f;
        public const int PieceDestroyed = 20;
        public const int RopeCut = 40;
        public const int ExplosionBonus = 60;
        public const int ChainLinkBonus = 120;
        public const int UnusedArrowBonus = 400;
        public const int HostageBonus = 500;
        public const int RelicBonus = 300;
        public const int CivilianPenalty = 400;
        public const int CoinsPerPickup = 15;
        public const int NoFocusKillBonus = 80;
        /// <summary>Multi-kill multipliers by kills on one arrow (index = kills, capped at the last entry).</summary>
        public static readonly float[] MultiKill = { 1f, 1f, 1.5f, 2f, 2.6f, 3.2f, 4f };

        // ------------------------------------------------------------------ economy
        /// <summary>Coins earned per point of score.</summary>
        public const float CoinsPerScore = 0.04f;
        public const int CoinsPerNewStar = 60;
        public const int CoinsPerRelic = 150;
        public const int CoinsFirstClear = 100;
        public const int CoinsBossClear = 600;
        public const int DailyReward = 350;
        public const int RewardedAdCoins = 150;
        public const float RewardedAdMultiplier = 2f;
        public const int StartingCoins = 0;
        /// <summary>Missions between interstitial opportunities for players who have not removed ads.</summary>
        public const int InterstitialEvery = 4;

        // ------------------------------------------------------------------ the Royal Warrant (full game)
        /// <summary>Eras open to every player. Later eras need the Royal Warrant beyond their opening contracts.</summary>
        public const int FreeEras = 2;
        /// <summary>Opening contracts of each warrant era that anyone may play, so the era can be tasted first.</summary>
        public const int TasterContracts = 3;
        /// <summary>Contract coin payouts are multiplied by this for warrant holders (free players double by advert).</summary>
        public const float PremiumCoinMultiplier = 2f;
        /// <summary>Paid once, the first time the warrant is granted to a save.</summary>
        public const int PremiumWelcomeCoins = 5000;
        /// <summary>Coins a warrant holder may collect once per UTC day from the Armoury, in place of the advert offer.</summary>
        public const int PremiumDailyStipend = 300;

        public static readonly ArrowTypeInfo[] Arrows =
        {
            new ArrowTypeInfo { type = ArrowType.Standard, id = "standard", name = "Bodkin", colour = "E8E2D0", desc = "Honest ash and iron. Does exactly what it is told, which is the problem." },
            new ArrowTypeInfo { type = ArrowType.Fire, id = "fire", name = "Fire Arrow", colour = "FF8A2A", desc = "Sets light to wood, cloth, hay and tempers. Lights fuses from a distance." },
            new ArrowTypeInfo { type = ArrowType.Split, id = "split", name = "Splitter", colour = "B8E060", desc = "Tap while focusing to split into three. You steer the middle one; the others do as they please." },
            new ArrowTypeInfo { type = ArrowType.Pierce, id = "pierce", name = "Pilum Tip", colour = "C8D4E8", desc = "Goes through armour, timber and the queue behind it. Severs chains." },
            new ArrowTypeInfo { type = ArrowType.Explosive, id = "explosive", name = "Persuader", colour = "FF4A3A", desc = "A stick of dynamite with ambitions. Detonates on impact." },
            new ArrowTypeInfo { type = ArrowType.Frost, id = "frost", name = "Cold Snap", colour = "7AD8FF", desc = "Freezes whatever it hits solid. Stops machinery, quenches fire, makes people brittle." },
            new ArrowTypeInfo { type = ArrowType.Shock, id = "shock", name = "Livewire", colour = "FFE84A", desc = "Arcs between nearby metal and anyone standing too close to it. Robots hate it." },
        };

        public static readonly UpgradeInfo[] Upgrades =
        {
            new UpgradeInfo { track = UpgradeTrack.Quiver, name = "Quiver", unit = " extra", desc = "More arrows per contract. Quantity has a quality all its own.",
                values = new[] { 0f, 1f, 2f, 3f, 4f }, costs = new[] { 400, 1100, 2600, 5200 } },
            new UpgradeInfo { track = UpgradeTrack.Power, name = "Draw Weight", unit = " m/s", desc = "Faster arrows fly further, hit harder and forgive less.",
                values = new[] { 34f, 36f, 38f, 40f, 42f, 44f, 46f }, costs = new[] { 250, 500, 900, 1500, 2400, 3800 } },
            new UpgradeInfo { track = UpgradeTrack.Penetration, name = "Arrowheads", unit = "", desc = "Punch through more armour, timber and bystanders before stopping.",
                values = new[] { 1f, 1.3f, 1.6f, 1.9f, 2.2f, 2.5f }, costs = new[] { 350, 750, 1400, 2400, 4000 } },
            new UpgradeInfo { track = UpgradeTrack.Steering, name = "Fletching", unit = " deg/s", desc = "Tighter turns in flight. The feathers know things.",
                values = new[] { 120f, 135f, 150f, 165f, 180f, 195f, 210f }, costs = new[] { 250, 500, 900, 1500, 2400, 3800 } },
            new UpgradeInfo { track = UpgradeTrack.FocusCapacity, name = "Focus", unit = " s", desc = "How long the bow will hold time's attention.",
                values = new[] { 4.8f, 5.8f, 7.0f, 8.2f, 9.6f, 11.0f, 12.4f }, costs = new[] { 300, 600, 1100, 1800, 2800, 4200 } },
            // Regeneration scales with capacity, so the bar refills at the same pace as a share of itself.
            new UpgradeInfo { track = UpgradeTrack.FocusRegen, name = "Composure", unit = " /s", desc = "How quickly focus returns during normal flight.",
                values = new[] { 0.44f, 0.56f, 0.68f, 0.82f, 0.96f, 1.12f, 1.28f }, costs = new[] { 300, 600, 1100, 1800, 2800, 4200 } },
            new UpgradeInfo { track = UpgradeTrack.SpecialSlots, name = "Bandolier", unit = " special", desc = "How many special arrows you may pack per contract.",
                values = new[] { 1f, 2f, 3f, 4f }, costs = new[] { 900, 2400, 5500 } },
        };

        public static readonly BowInfo[] Bows =
        {
            new BowInfo { id = "yew", era = "", name = "The Old Yew", desc = "Found in a barrow, humming. Came with no instructions and one previous owner, deceased.", perk = "No strong opinions." },
            new BowInfo { id = "warbow", era = "medieval", name = "Blackthorne's Warbow", desc = "Liberated from the Baron's hall. He was no longer using it.", perk = "+10% power, +10% penetration", power = 1.10f, penetration = 1.10f },
            new BowInfo { id = "bonebow", era = "prehistoric", name = "Mammoth-Rib Recurve", desc = "Strung with sinew by someone who had not invented the wheel but had invented grudges.", perk = "+20% focus, +1 arrow", focus = 1.2f, quiver = 1 },
            new BowInfo { id = "legion", era = "roman", name = "Legion Composite", desc = "Standard issue, built to regulation, signed for in triplicate.", perk = "+18% steering, +10% penetration", steering = 1.18f, penetration = 1.10f },
            new BowInfo { id = "repeater", era = "west", name = "Calloway Repeater", desc = "A lever-action bow. Nobody is sure why it works. Nobody has asked twice.", perk = "+2 arrows, -6% power", quiver = 2, power = 0.94f },
            new BowInfo { id = "carnaby", era = "sixties", name = "The Carnaby", desc = "Fibreglass, paisley, and frankly loud. Swings like a pendulum do.", perk = "+30% composure, +10% steering", regen = 1.3f, steering = 1.10f },
            new BowInfo { id = "sovereign", era = "", premium = true, name = "The Sovereign", desc = "Commissioned for a monarch who never drew it, gilded by a jeweller who never stopped. It came with the Royal Warrant and a strongly worded receipt.", perk = "+12% power, steering and focus, +1 arrow", power = 1.12f, steering = 1.12f, focus = 1.12f, quiver = 1 },
            new BowInfo { id = "magrail", era = "future", name = "Mag-Rail Longbow", desc = "Technically a particle accelerator. It has been told it is a bow and is being very brave about it.", perk = "+16% power, +20% focus, +20% penetration", power = 1.16f, focus = 1.2f, penetration = 1.2f },
            // Premium-era bows are sidegrades: better at one thing, worse at another, never better than the Mag-Rail overall.
            new BowInfo { id = "overseer", era = "egypt", name = "The Overseer's Composite", desc = "Horn, sinew and gold leaf, signed off by three scribes and a priest.", perk = "+30% focus, -8% power", focus = 1.3f, power = 0.92f },
        };

        public static readonly OutfitInfo[] Outfits =
        {
            new OutfitInfo { id = "leathers", name = "Working Leathers", cost = 0, desc = "Practical, anonymous, and only slightly singed." },
            new OutfitInfo { id = "forester", name = "Forester's Green", cost = 1500, desc = "For blending into woodland. Less effective in a nightclub." },
            new OutfitInfo { id = "herald", name = "Herald's Tabard", cost = 3000, desc = "Announces your arrival. Somewhat defeats the purpose." },
            new OutfitInfo { id = "blackguard", name = "Blackguard Mail", cost = 5000, desc = "Menacing at any point in history." },
            new OutfitInfo { id = "motley", name = "Fool's Motley", cost = 4000, desc = "Nobody suspects the jester. Nobody respects him either." },
            new OutfitInfo { id = "relic_hunter", name = "Reliquarian's Cloak", cost = 0, earnedBy = "Find 40 relics", desc = "Stitched from the wrappings of things that should have stayed buried." },
            new OutfitInfo { id = "plague", name = "Plague Doctor", premium = true, desc = "Beak, hat, lenses. Excellent for avoiding conversation." },
            new OutfitInfo { id = "champion", name = "Tourney Champion", premium = true, desc = "Gilded plate from a tournament you did not, strictly, enter." },
        };

        public static readonly TrailInfo[] Trails =
        {
            new TrailInfo { id = "plain", name = "Plain Fletching", colour = "FFFFFF", colour2 = "C8D8E8", cost = 0 },
            new TrailInfo { id = "ember", name = "Ember", colour = "FFB040", colour2 = "FF4A20", cost = 800 },
            new TrailInfo { id = "verdant", name = "Verdant", colour = "A0F080", colour2 = "208A50", cost = 800 },
            new TrailInfo { id = "royal", name = "Royal Purple", colour = "D8A0FF", colour2 = "6030C0", cost = 1600 },
            new TrailInfo { id = "chrono", name = "Chronal", colour = "80F0FF", colour2 = "2060FF", cost = 2600 },
            new TrailInfo { id = "aurum", name = "Gilded", colour = "FFF0A0", colour2 = "E0A020", premium = true },
            new TrailInfo { id = "spectral", name = "Spectral", colour = "F0F0FF", colour2 = "40FFC0", premium = true },
            new TrailInfo { id = "sandstorm", name = "Sandstorm", colour = "F6DC94", colour2 = "B8742E", earnedBy = "Pyramid Schemes, contract 5" },
        };

        public const string ProductPremium = "arrowdynamics.royalwarrant";
        public const string ProductRemoveAds = "arrowdynamics.removeads";
        public const string ProductWardrobe = "arrowdynamics.wardrobe";
        public const string ProductWarranty = "arrowdynamics.warranty";
        /// <summary>Unlock id granted by The Extended Warranty; premium eras name it as their EraDef.pack.</summary>
        public const string PackWarranty = "pack:warranty";

        /// <summary>Everything the Royal Warrant grants, in the order the offer lists it.</summary>
        public static readonly PremiumPerk[] PremiumPerks =
        {
            new PremiumPerk { icon = "icon_trophy", title = "The whole of history", detail = "All 6 eras and all 120 contracts, bosses and endings included.", free = FreeEras + " eras, plus a taste of the rest" },
            new PremiumPerk { icon = "icon_ad", title = "No adverts. Ever.", detail = "Never another interstitial between contracts.", free = "Adverts between contracts" },
            new PremiumPerk { icon = "icon_coin", title = "Double coins, every contract", detail = "Every payout doubled automatically. No advert to watch.", free = "Watch an advert each time" },
            new PremiumPerk { icon = "icon_bow", title = "The Sovereign", detail = "An exclusive gilded bow: +12% power, steering and focus, and an extra arrow.", free = "Not available" },
            new PremiumPerk { icon = "icon_outfit", title = "The Patron's Wardrobe", detail = "Plague Doctor and Tourney Champion outfits, Gilded and Spectral trails.", free = "Sold separately" },
            new PremiumPerk { icon = "icon_coin", title = PremiumWelcomeCoins.ToString("N0") + " coin welcome purse", detail = "Spend it in the Armoury the moment the seal is dry.", free = "—" },
            new PremiumPerk { icon = "icon_daily", title = "A royal stipend", detail = PremiumDailyStipend.ToString("N0") + " free coins to collect every day.", free = "Watch adverts for coins" },
            new PremiumPerk { icon = "icon_quiver", title = "Two more arrows, on the house", detail = "Run dry mid-contract and the Crown restocks you. No advert.", free = "Watch an advert" },
        };

        public static readonly ProductInfo[] Products =
        {
            new ProductInfo { id = ProductPremium, name = "The Royal Warrant", price = "£4.99",
                desc = "The full game. Every era, no adverts, double coins and a royal bow. One payment, yours for good.",
                perks = new[] { "All 6 eras · 120 contracts", "No adverts, ever", "Double coins on every contract", "Exclusive bow: The Sovereign", "The Patron's Wardrobe included", PremiumWelcomeCoins.ToString("N0") + " coins + a daily stipend" } },
            // Sold on its own: the Royal Warrant is the launch campaign; premium eras are this pack.
            new ProductInfo { id = ProductWarranty, name = "The Extended Warranty", price = "£4.99", desc = "More of history, twenty contracts an era, starting with Pyramid Schemes on the Nile." },
            new ProductInfo { id = ProductRemoveAds, name = "Uninterrupted Service", price = "£2.99", desc = "Removes interstitial adverts for good. Optional rewarded adverts stay optional." },
            new ProductInfo { id = ProductWardrobe, name = "The Patron's Wardrobe", price = "£3.99", desc = "Plague Doctor and Tourney Champion outfits, plus the Gilded and Spectral arrow trails." },
            new ProductInfo { id = "arrowdynamics.coins.purse", name = "A Modest Purse", price = "£0.99", consumable = true, coins = 2500, desc = "2,500 coins. Ask no questions." },
            new ProductInfo { id = "arrowdynamics.coins.chest", name = "A Strongbox", price = "£3.99", consumable = true, coins = 12000, desc = "12,000 coins. Slightly warm." },
            new ProductInfo { id = "arrowdynamics.coins.hoard", name = "A Baron's Ransom", price = "£8.99", consumable = true, coins = 32000, desc = "32,000 coins. The Baron will not be needing it." },
        };

        /// <summary>
        /// The products the Royal Warrant makes redundant, so the offer can show (with real store prices)
        /// what the same things would cost bought one by one.
        /// </summary>
        public static readonly string[] PremiumIncludes = { ProductRemoveAds, ProductWardrobe };

        private static readonly Dictionary<string, object> Index = BuildIndex();

        private static Dictionary<string, object> BuildIndex()
        {
            var d = new Dictionary<string, object>();
            foreach (var a in Arrows) d["arrow:" + a.id] = a;
            foreach (var b in Bows) d["bow:" + b.id] = b;
            foreach (var o in Outfits) d["outfit:" + o.id] = o;
            foreach (var t in Trails) d["trail:" + t.id] = t;
            foreach (var p in Products) d["product:" + p.id] = p;
            // Owning the pack reads as owning the product, so UnlockName and IsKnownUnlock understand it.
            d[PackWarranty] = d["product:" + ProductWarranty];
            return d;
        }

        public static ArrowTypeInfo Arrow(ArrowType t) => Arrows[(int)t];
        public static ArrowTypeInfo Arrow(string id) => Index.TryGetValue("arrow:" + id, out var o) ? (ArrowTypeInfo)o : null;
        public static BowInfo Bow(string id) => Index.TryGetValue("bow:" + id, out var o) ? (BowInfo)o : Bows[0];
        public static OutfitInfo Outfit(string id) => Index.TryGetValue("outfit:" + id, out var o) ? (OutfitInfo)o : Outfits[0];
        public static TrailInfo Trail(string id) => Index.TryGetValue("trail:" + id, out var o) ? (TrailInfo)o : Trails[0];
        public static ProductInfo Product(string id) => Index.TryGetValue("product:" + id, out var o) ? (ProductInfo)o : null;
        public static UpgradeInfo Upgrade(UpgradeTrack t) => Upgrades[(int)t];

        /// <summary>
        /// Human-readable name for an unlock id as used in EraDef.rewards
        /// ("arrow:fire", "bow:warbow", "outfit:herald", "trail:ember").
        /// </summary>
        public static string UnlockName(string unlockId)
        {
            if (unlockId == null || !Index.TryGetValue(unlockId, out var o)) return unlockId ?? "";
            switch (o)
            {
                case ArrowTypeInfo a: return a.name;
                case BowInfo b: return b.name;
                case OutfitInfo f: return f.name;
                case TrailInfo t: return t.name;
                case ProductInfo p: return p.name;
                default: return unlockId;
            }
        }

        public static bool IsKnownUnlock(string unlockId) => unlockId != null && Index.ContainsKey(unlockId);
    }

    /// <summary>The resolved numbers one arrow flies with, after bow and upgrades.</summary>
    public struct ArrowStats
    {
        public float maxLaunchSpeed;
        public float turnRate;
        public float focusCapacity;
        public float focusRegen;
        public float penetration;

        public static ArrowStats Default => new ArrowStats
        {
            maxLaunchSpeed = Balance.Upgrade(UpgradeTrack.Power).values[0],
            turnRate = Balance.Upgrade(UpgradeTrack.Steering).values[0],
            focusCapacity = Balance.Upgrade(UpgradeTrack.FocusCapacity).values[0],
            focusRegen = Balance.Upgrade(UpgradeTrack.FocusRegen).values[0],
            penetration = Balance.Upgrade(UpgradeTrack.Penetration).values[0],
        };
    }
}
