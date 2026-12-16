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
            RomanActOne.SuspendedSentence(),
            RomanActTwo.RankAndFile(),
            RomanActTwo.LaunchParty(),
            RomanActTwo.FirstPastThePost(),
            RomanActTwo.HardLabour(),
            RomanActTwo.SacredTrust(),
            RomanActTwo.HouseRules(),
            RomanActTwo.TheCornLaws(),
        };
    }
}
