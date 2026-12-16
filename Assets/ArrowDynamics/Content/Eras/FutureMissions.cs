using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Era 6: Future Imperfect (New Croydon, 2491). Client: MABEL, a maintenance AI working her way
    /// down a list. Signature mechanics: blinking lasers, portals, gravity zones, conveyors,
    /// deflector panels and things on mag-cranes. Shock arrows unlock after mission 5.
    /// </summary>
    public static class FutureMissions
    {
        public static MissionDef[] All() => new[]
        {
            FutureArrivals.PenaltyFare(),             //  1 Assassination  lasers
            FutureArrivals.PleaseHold(),              //  2 Rescue         portals
            FutureArrivals.ReflectivePractice(),      //  3 Assassination  deflector panels
            FutureArrivals.SomeAssemblyRequired(),    //  4 Siege          movers carrying explosives
            FutureArrivals.Walkies(),                 //  5 Hunt           mag-cranes, electric floor
            FutureMalfunctions.GroupDynamics(),       //  6 Assassination  hatch full of robots (shock showcase)
            FutureMalfunctions.TransparentMotives(),  //  7 Ambush         glass sky-bridge
            FutureMalfunctions.ShelfLife(),           //  8 Rescue         trapdoors over a conveyor
            FutureMalfunctions.ServerNotFound(),      //  9 Sabotage       laser corridor, barrier, portal
            FutureMalfunctions.GrowthTargets(),       // 10 Siege          vertical farm, updraft shaft
            FutureNetwork.Fetch(),                    // 11 Hunt           three kennel tiers
            FutureNetwork.GoingUp(),                  // 12 Assassination  target on a lift car
            FutureNetwork.WeightlessExpectations(),   // 13 Sabotage       zero-gravity atrium
            FutureNetwork.RailReplacementService(),   // 14 Ambush         express tube overtakes the targets
            FutureNetwork.HiveMentality(),            // 15 Siege          drone hive galleries
            FutureManagement.ScatteredShowers(),      // 16 Sabotage       weather tower, jet-stream bands
            FutureManagement.ValetParking(),          // 17 Rescue         pods on moving aircars
            FutureManagement.CrushingIt(),            // 18 Assassination  three mechs, three machines
            FutureManagement.EscalationProcedure(),   // 19 Sabotage       head office, lobby to boardroom
            FutureManagement.PerformanceReview(),     // 20 Boss           OSWALD
        };
    }
}
