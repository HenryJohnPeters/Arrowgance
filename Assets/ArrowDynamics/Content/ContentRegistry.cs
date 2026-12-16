using ArrowDynamics.Core;

namespace ArrowDynamics.Content
{
    /// <summary>Registers every shipped era with the catalogue. Idempotent.</summary>
    public static class ContentRegistry
    {
        private static bool _loaded;

        public static void EnsureLoaded()
        {
            if (_loaded) return;
            _loaded = true;
            Add(EraDefs.Medieval(), MedievalMissions.All);
            Add(EraDefs.Prehistoric(), PrehistoricMissions.All);
            Add(EraDefs.Roman(), RomanMissions.All);
            Add(EraDefs.West(), WestMissions.All);
            Add(EraDefs.Sixties(), SixtiesMissions.All);
            Add(EraDefs.Future(), FutureMissions.All);
            Add(EraDefs.Egypt(), EgyptMissions.All);
        }

        private static void Add(EraDef era, System.Func<MissionDef[]> build)
        {
            era.build = build;
            EraCatalog.Register(era);
        }
    }
}
