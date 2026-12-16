using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>
    /// Era 7, the first of The Extended Warranty: Pyramid Schemes (the Nile, 1250 BC). Client:
    /// Khentet, Overseer of Royal Works, nineteen years into one pyramid and now in a feud with the
    /// Treasury. Signature mechanics: sliding casing blocks, sand and sluices, bronze sun-mirrors,
    /// loose colossal stonework and things hung from builders' cranes.
    /// </summary>
    public static class EgyptMissions
    {
        public static MissionDef[] All() => new[]
        {
            EgyptArrivals.SiteVisit(),                //  1 Assassination  a block on the quarry lip
            EgyptArrivals.Counterweight(),            //  2 Rescue         cage on a shaduf over the Nile
            EgyptArrivals.MirrorImage(),              //  3 Assassination  bronze sun-mirrors
            EgyptArrivals.BuildingRegulations(),      //  4 Siege          granaries on bad foundations
            EgyptArrivals.FeedingTime(),              //  5 Hunt           sacred crocodile, loose obelisk
            EgyptWorks.ChainOfCommand(),              //  6 Assassination  three steps of the pyramid
            EgyptWorks.AvenueOfOpportunity(),         //  7 Ambush         sphinx heads over the avenue
            EgyptWorks.SealedBid(),                   //  8 Rescue         tomb doors opened by weight
            EgyptWorks.PaperTrail(),                  //  9 Sabotage       three papyrus stores, fire
            EgyptWorks.RampUp(),                      // 10 Siege          timber cribs under the ramp
            EgyptRiver.SeasonalAdjustment(),          // 11 Sabotage       three dykes, three sluices
            EgyptRiver.HeadOfState(),                 // 12 Assassination  colossus head, sun-mirror
            EgyptRiver.SandTimer(),                   // 13 Rescue         time limit, ropes and a pin
            EgyptRiver.CashFlow(),                    // 14 Ambush         gold barge under the cliffs
            EgyptRiver.PestControl(),                 // 15 Hunt           counterweight and trapdoor
            EgyptTemple.MonumentalError(),            // 16 Sabotage       three obelisks: ledge, wedge, rope
            EgyptTemple.LapOfHonour(),                // 17 Assassination  chariot on a fixed course
            EgyptTemple.SmokeAndMirrors(),            // 18 Sabotage       the oracle's three jars
            EgyptTemple.InspectionDay(),              // 19 Siege          oil, fire and a capstone
            EgyptFinale.FinalRestingPlace(),          // 20 Boss           Vizier Merenkau
        };
    }
}
