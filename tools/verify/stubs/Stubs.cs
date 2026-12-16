// Signature-only stand-ins used by the compile check while content and audio are being written.
using ArrowDynamics.Core;

namespace ArrowDynamics.Core
{
    public enum Sfx
    {
        BowDraw, BowRelease, ArrowLoop, ImpactWood, ImpactStone, ImpactMetal, ImpactFlesh, ImpactDirt, ImpactCloth,
        GlassShatter, Ricochet, RopeSnap, ChainSnap, Explosion, ExplosionBig, Ignite, FireLoop, WoodBreak, StoneBreak,
        MetalBreak, IceBreak, Thud, Clang, Bell, Splash, Zap, Freeze, LaserHum, LaserBurn, Portal, FocusIn, FocusOut,
        FocusEmpty, FocusLoop, PickupFocus, PickupCoin, PickupRelic, PickupBoost, Lever, Gong, Grunt, GruntHeavy,
        RobotDeath, BeastRoar, BeastDeath, Alarm, Cheer, UiClick, UiBack, UiOpen, UiBuy, UiDenied, UiEquip, Star,
        ScoreTick, ComboSting, Countdown, PortalOpen, Whoosh, Crumble, WindLoop
    }
    public static class SfxBank
    {
        public const int SampleRate = 44100;
        public static float[] Render(Sfx sfx, int variant = 0) => new float[64];
        public static int Variants(Sfx sfx) => 1;
        public static bool IsLoop(Sfx sfx) => false;
    }
    public sealed class MusicTrack { public float[] samples; public int sampleRate; public int channels; public float bpm; public float seconds; }
    public static class MusicBank
    {
        public static readonly string[] Tracks = { "menu", "medieval", "prehistoric", "roman", "west", "sixties", "future", "egypt" };
        public static MusicTrack Render(string id, bool intense = false, int sampleRate = 32000) => new MusicTrack { samples = new float[64], sampleRate = sampleRate, channels = 2, bpm = 100, seconds = 1 };
        public static float[] RenderSting(string id) => new float[64];
    }
    public static class Wav { public static byte[] Encode(float[] samples, int sampleRate, int channels) => new byte[0]; }
}

namespace ArrowDynamics.Content
{
    public static class ContentRegistry
    {
        public static void EnsureLoaded()
        {
            EraCatalog.Register(EraDefs.Medieval()); EraCatalog.Register(EraDefs.Prehistoric()); EraCatalog.Register(EraDefs.Roman());
            EraCatalog.Register(EraDefs.West()); EraCatalog.Register(EraDefs.Sixties()); EraCatalog.Register(EraDefs.Future());
        }
    }
}
