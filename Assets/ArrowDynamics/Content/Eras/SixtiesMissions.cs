using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Criminal Sixties — London, 1966. Twenty contracts for Detective Inspector Hale, who feeds the
    /// hero the Marsh firm one rung at a time and files each result as an accident.
    ///   1–5   SixtiesStreets   one signature idea each
    ///   6–12  SixtiesFirm      combinations and moving parts (Cold Snap arrows unlock after 5)
    ///   13–16 SixtiesHeights   long flights, interiors, timing
    ///   17–19 SixtiesLate      the wharf, the radio fort, the car park
    ///   20    SixtiesLate      Ronnie 'The Ledger' Marsh
    /// </summary>
    public static class SixtiesMissions
    {
        public static MissionDef[] All() => new[]
        {
            SixtiesStreets.DoorPolicy(),
            SixtiesStreets.ASafePairOfHands(),
            SixtiesStreets.GoodsInwards(),
            SixtiesStreets.BewareOfThePrincess(),
            SixtiesStreets.CurrentAffairs(),
            SixtiesFirm.RunningHot(),
            SixtiesFirm.ToppingOut(),
            SixtiesFirm.LastOrders(),
            SixtiesFirm.MirrorSignalManoeuvre(),
            SixtiesFirm.GoingToTheDogs(),
            SixtiesFirm.HookLineAndInformer(),
            SixtiesFirm.TunnelVision(),
            SixtiesHeights.UpOnTheTiles(),
            SixtiesHeights.DifficultSecondAlbum(),
            SixtiesHeights.BreakingEven(),
            SixtiesHeights.StreetsInTheSky(),
            SixtiesLate.DockLeave(),
            SixtiesLate.DeadAir(),
            SixtiesLate.PayAndDisplay(),
            SixtiesLate.ClosingTheBooks(),
        };
    }
}
