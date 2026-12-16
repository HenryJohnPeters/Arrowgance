using System;
using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Era 2: "Prehistoric Problems". Twenty contracts for Oona, the only person for ten thousand
    /// years in either direction who speaks in full sentences. Missions 1-4 live in
    /// PrehistoricEarly, 5-12 in PrehistoricMiddle, 13-20 in PrehistoricLate.
    /// </summary>
    public static class PrehistoricMissions
    {
        public static MissionDef[] All() => new[]
        {
            PrehistoricEarly.OverheadCosts(),
            PrehistoricEarly.WellDone(),
            PrehistoricEarly.AMammothUndertaking(),
            PrehistoricEarly.BranchOffice(),
            PrehistoricMiddle.BadOmen(),
            PrehistoricMiddle.TributeAct(),
            PrehistoricMiddle.MixedSignals(),
            PrehistoricMiddle.ColdStorage(),
            PrehistoricMiddle.Catnap(),
            PrehistoricMiddle.StakeHolders(),
            PrehistoricMiddle.BoneIdle(),
            PrehistoricMiddle.QuarryRights(),
            PrehistoricLate.PeckingOrder(),
            PrehistoricLate.HotUnderTheCollar(),
            PrehistoricLate.BurningBridges(),
            PrehistoricLate.FireDrill(),
            PrehistoricLate.EggTimer(),
            PrehistoricLate.WinterQuarters(),
            PrehistoricLate.CouncilOfWar(),
            PrehistoricLate.UnreasonableDemands(),
        };
    }

    /// <summary>Small authoring helpers shared by the prehistoric mission files.</summary>
    internal static class PrehistoricKit
    {
        /// <summary>Height of an x,y polyline (as passed to Ground / Ceiling) at the given x.</summary>
        public static float At(float[] xy, float x)
        {
            for (int i = 0; i + 3 < xy.Length; i += 2)
            {
                float x0 = xy[i], y0 = xy[i + 1], x1 = xy[i + 2], y1 = xy[i + 3];
                if (x1 <= x0) continue; // cliff step
                if (x >= x0 && x <= x1) return y0 + (y1 - y0) * (x - x0) / (x1 - x0);
            }
            return x < xy[0] ? xy[1] : xy[xy.Length - 1];
        }

        /// <summary>
        /// Base height for a round piece of radius r resting on a sloping polyline at x, lifted
        /// just enough that the circle touches the slope instead of sinking into it.
        /// </summary>
        public static float Roll(float[] xy, float x, float r)
        {
            float dy = At(xy, x + 0.25f) - At(xy, x - 0.25f);
            float cos = 0.5f / (float)Math.Sqrt(0.25f + dy * dy);
            return At(xy, x) + r / cos - r + 0.02f;
        }
    }
}
