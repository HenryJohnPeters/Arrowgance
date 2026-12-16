using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    public static class RomanMissions
    {
        public static MissionDef[] All() => new[]
        {
            RomanActOne.PillarOfTheCommunity(),
            RomanActOne.MidnightOil(),
            RomanActOne.TakingTheWaters(),
            RomanActOne.CatAmongTheDoves(),
            RomanActOne.HungJury(),
            RomanActTwo.RankAndFile(),
            RomanActTwo.LaunchParty(),
            RomanActTwo.FirstPastThePost(),
            RomanActTwo.HardLabour(),
            RomanActTwo.SacredTrust(),
            RomanActTwo.HouseRules(),
            RomanActTwo.TheCornLaws(),
            RomanActThree.ConduitUnbecoming(),
            RomanActThree.PrideBeforeAFall(),
            RomanActThree.ReturnToSender(),
            RomanActThree.SchoolOfHardKnocks(),
            RomanActThree.ArchRivals(),
            RomanActThree.OutOfOrder(),
            RomanActThree.ClosingRemarks(),
            RomanFinale.ThumbsDown(),
        };
    }
}
