using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Era 4: Arizona Territory, 1881. Twenty contracts for Mrs Abigail Thorne.
    /// The missions themselves live in WestEarly (1–5), WestMid (6–12), WestLate (13–19) and
    /// WestBoss (20); WestKit holds the shared helpers.
    /// </summary>
    public static class WestMissions
    {
        public static MissionDef[] All() => new[]
        {
            WestEarly.AStickToAGunfight(),
            WestEarly.LiquidAssets(),
            WestEarly.TallDrinkOfWater(),
            WestEarly.GrinAndBearIt(),
            WestEarly.TheFuseIsMightier(),
            WestMid.APersuasiveArgument(),
            WestMid.MindTheGap(),
            WestMid.NightMail(),
            WestMid.BarTab(),
            WestMid.DeepPockets(),
            WestMid.BeefWithTheManagement(),
            WestMid.CrossPurposes(),
        };
    }
}
