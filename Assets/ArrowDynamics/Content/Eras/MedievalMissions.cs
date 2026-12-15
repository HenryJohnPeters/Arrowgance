using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    public static class MedievalMissions
    {
        public static MissionDef[] All() => new[]
        {
            MedievalOnboarding.AModestProposal(),
            MedievalOnboarding.SteeringCommittee(),
            MedievalOnboarding.TheChandelierClause(),
        };
    }
}
