using System;

namespace ArrowDynamics.Core
{
    /// <summary>A rendered piece of music: interleaved samples, ready to loop end-to-start without a seam.</summary>
    public sealed class MusicTrack
    {
        public float[] samples;
        public int sampleRate;
        public int channels;
        public float bpm;
        public float seconds;
    }

    /// <summary>
    /// The soundtrack, composed as data for a small tracker-style synthesiser (see MusicEngine). Eight original pieces share one
    /// hero motif (rise a fifth, step down 4-3-2), stated plainly in "menu" and recast in each era's idiom. Every call renders
    /// from scratch with no shared mutable state, so tracks may render concurrently on worker threads.
    /// </summary>
    public static partial class MusicBank
    {
        public static readonly string[] Tracks = { "menu", "medieval", "prehistoric", "roman", "west", "sixties", "future", "egypt" };

        /// <summary>Renders a seamless stereo loop. intense = the boss arrangement (faster, heavier). Unknown ids fall back to "menu".</summary>
        public static MusicTrack Render(string id, bool intense = false, int sampleRate = 32000)
        {
            if (sampleRate < 8000) sampleRate = 8000;
            if (sampleRate > 96000) sampleRate = 96000;
            Song s = Build(id ?? "menu", intense, sampleRate);
            float[] o = s.Render();
            return new MusicTrack
            {
                samples = o,
                sampleRate = sampleRate,
                channels = 2,
                bpm = (float)s.Bpm,
                seconds = o.Length / 2f / sampleRate
            };
        }

        /// <summary>Diagnostics hook for the offline analysis tool.</summary>
        internal static Song BuildSong(string id, bool intense, int sr) => Build(id, intense, sr);

        private static Song Build(string id, bool intense, int sr)
        {
            uint seed = Hash(id) ^ (intense ? 0x5bd1e995u : 0u);
            switch (id)
            {
                case "medieval": return Medieval(sr, seed, intense);
                case "prehistoric": return Prehistoric(sr, seed, intense);
                case "roman": return Roman(sr, seed, intense);
                case "west": return West(sr, seed, intense);
                case "sixties": return Sixties(sr, seed, intense);
                case "future": return Future(sr, seed, intense);
                case "egypt": return Egypt(sr, seed, intense);
                default: return Menu(sr, seed, intense);
            }
        }

        private static uint Hash(string s)
        {
            uint h = 2166136261u;
            unchecked
            {
                for (int i = 0; i < s.Length; i++) { h ^= s[i]; h *= 16777619u; }
            }
            return h;
        }

        // ------------------------------------------------------------------ instrument presets (fresh instances every call)

        private static Pluck Lute() => new Pluck
        {
            Bright = 0.5, Decay = 1.3, DecayKey = 0.45, Damp = 0.45, Pick = 0.21, BodyHz = 210, BodyDb = 5, Body2Hz = 2300, Body2Db = 2,
            Release = 0.15, MaxSec = 2.0
        };

        private static Pluck Twang() => new Pluck
        {
            Bright = 0.85, Decay = 2.0, DecayKey = 0.35, Damp = 0.3, Pick = 0.12, PickupComb = 0.19, BodyHz = 1700, BodyDb = 4,
            Release = 0.12, MaxSec = 2.2, Gain = 0.8
        };

        private static Pluck Pluck2() => new Pluck
        {
            Bright = 0.7, Decay = 1.1, DecayKey = 0.4, Damp = 0.38, Pick = 0.17, BodyHz = 380, BodyDb = 3, Body2Hz = 3000, Body2Db = 2,
            Release = 0.1, MaxSec = 1.6, Gain = 0.9
        };

        private static Pluck Pizz() => new Pluck
        {
            Bright = 0.35, Decay = 0.45, DecayKey = 0.3, Damp = 0.5, Pick = 0.3, BodyHz = 280, BodyDb = 4, Release = 0.06, MaxSec = 0.9
        };

        private static Pluck Upright() => new Pluck
        {
            Bright = 0.3, Decay = 1.6, DecayKey = 0.2, Damp = 0.5, Pick = 0.22, BodyHz = 95, BodyQ = 1.0, BodyDb = 5, Release = 0.07,
            MaxSec = 1.6, Gain = 1.3
        };

        // angular harp: gut strings left to ring into each other, a small bright soundbox
        private static Pluck Harp() => new Pluck
        {
            Bright = 0.62, Decay = 2.4, DecayKey = 0.5, Damp = 0.32, Pick = 0.14, BodyHz = 450, BodyDb = 3, Body2Hz = 2400, Body2Db = 2,
            Release = 0.7, MaxSec = 2.6, Gain = 0.9
        };

        // oud: fretless, plectrum near the bridge, deep round body
        private static Pluck Oud() => new Pluck
        {
            Bright = 0.5, Decay = 1.4, DecayKey = 0.4, Damp = 0.42, Pick = 0.1, BodyHz = 150, BodyQ = 1.0, BodyDb = 5, Body2Hz = 1250,
            Body2Db = 3, Release = 0.1, MaxSec = 1.8, Gain = 1.1
        };

        private static Synth Clarinet() => new Synth
        {
            Pulse = 0.75f, Sine = 0.35f, Cutoff = 1300, KeyTrack = 0.7, EnvAmt = 0.5, FDecay = 0.15, Q = 0.8,
            A = 0.025, D = 0.6, S = 0.85, Release = 0.09, VibDepth = 0.07, VibRate = 5.0, VibDelay = 0.3, Breath = 0.35, BreathTune = 3
        };

        private static Synth Bassoon() => new Synth
        {
            Saw = 0.6f, Pulse = 0.5f, Pw = 0.3, Cutoff = 620, KeyTrack = 0.6, EnvAmt = 0.9, FDecay = 0.07, Q = 1.3,
            A = 0.012, D = 0.16, S = 0.55, Release = 0.05, Breath = 0.2, BreathTune = 4
        };

        private static Synth Brass(double cutoff = 650) => new Synth
        {
            Saw = 1f, Unison = 2, Detune = 0.08, Cutoff = cutoff, KeyTrack = 0.8, EnvAmt = 1.6, FDecay = 0.22, Q = 0.9, VelCut = 0.6,
            A = 0.035, D = 0.5, S = 0.8, Release = 0.13, Scoop = 0.5, ScoopTime = 0.035, Drive = 1.3, VibDepth = 0.06, VibDelay = 0.35
        };

        private static Synth Strings(double cutoff = 1500) => new Synth
        {
            Saw = 1f, Unison = 3, Detune = 0.18, Cutoff = cutoff, KeyTrack = 0.3, Q = 0.7, A = 0.35, D = 1.0, S = 0.9, Release = 0.5,
            VibDepth = 0.05, VibRate = 5.4, VibDelay = 0.2
        };

        private static Synth LowStrings() => new Synth
        {
            Saw = 1f, Unison = 2, Detune = 0.1, Cutoff = 480, KeyTrack = 0.3, Q = 0.8, A = 0.09, D = 0.6, S = 0.85, Release = 0.2
        };

        private static Synth Recorder() => new Synth
        {
            Sine = 0.75f, Tri = 0.45f, Cutoff = 2800, KeyTrack = 0.5, A = 0.03, D = 0.4, S = 0.85, Release = 0.07,
            VibDepth = 0.1, VibRate = 5.0, VibDelay = 0.3, Breath = 0.55, BreathTune = 2.0, BreathQ = 1.6, Chiff = 2.0
        };

        private static Synth Flute() => new Synth
        {
            Sine = 0.85f, Tri = 0.12f, Cutoff = 2400, KeyTrack = 0.3, A = 0.07, D = 0.5, S = 0.85, Release = 0.16,
            VibDepth = 0.16, VibRate = 4.5, VibDelay = 0.35, Breath = 1.2, BreathTune = 1.0, BreathQ = 2.4, Chiff = 3.0,
            Scoop = 0.3, ScoopTime = 0.06
        };

        // ney: end-blown reed flute - more air than tone, a slow wide vibrato, slides into every note, a faint reedy edge
        private static Synth Ney() => new Synth
        {
            Sine = 0.7f, Tri = 0.3f, Pulse = 0.1f, Pw = 0.2, Cutoff = 1900, KeyTrack = 0.4, A = 0.08, D = 0.5, S = 0.85, Release = 0.2,
            VibDepth = 0.18, VibRate = 4.4, VibDelay = 0.4, Breath = 1.5, BreathTune = 1.0, BreathQ = 1.7, Chiff = 1.5,
            Scoop = 0.35, ScoopTime = 0.07
        };

        private static Synth Drone() => new Synth
        {
            Saw = 0.6f, Tri = 0.5f, Unison = 2, Detune = 0.05, Cutoff = 420, KeyTrack = 0, Q = 1.8, LfoRate = 0.13, LfoDepth = 0.5,
            A = 1.2, D = 1, S = 1, Release = 1.6
        };

        private static Synth Harmonica() => new Synth
        {
            Pulse = 0.7f, Pw = 0.28, Saw = 0.35f, Cutoff = 1250, KeyTrack = 0.4, Q = 2.0, EnvAmt = 0.4, FDecay = 0.12,
            A = 0.03, D = 0.35, S = 0.85, Release = 0.07, TremRate = 5.3, TremDepth = 0.2, VibDepth = 0.05, Breath = 0.6, BreathTune = 2.5
        };

        private static Synth Organ() => new Synth
        {
            Bars = new[] { 0.8, 0.55, 0.42, 0.25, 0.0, 0.14, 0.0, 0.1 }, Cutoff = 3800, KeyTrack = 0.2, A = 0.006, D = 1, S = 1,
            Release = 0.05, TremRate = 6.2, TremDepth = 0.16, Drive = 1.15
        };

        private static Synth Arp() => new Synth
        {
            Pulse = 0.8f, Pw = 0.35, Saw = 0.3f, Cutoff = 650, KeyTrack = 0.5, EnvAmt = 4.0, FDecay = 0.09, Q = 1.6,
            A = 0.002, D = 0.2, S = 0.15, Release = 0.08
        };

        private static Synth SawPad() => new Synth
        {
            Saw = 1f, Unison = 3, Detune = 0.22, Cutoff = 1000, KeyTrack = 0.2, LfoRate = 0.09, LfoDepth = 0.3, Q = 0.8,
            A = 0.6, D = 1, S = 0.9, Release = 0.9
        };

        private static Synth SubBass() => new Synth
        {
            Sine = 1f, Tri = 0.25f, Cutoff = 380, KeyTrack = 0, A = 0.006, D = 0.3, S = 0.9, Release = 0.06, Drive = 1.2
        };

        private static Synth Lead() => new Synth
        {
            Saw = 0.7f, Pulse = 0.4f, Pw = 0.4, Unison = 2, Detune = 0.1, Cutoff = 1500, KeyTrack = 0.5, EnvAmt = 1.4, FDecay = 0.2, Q = 1.0,
            A = 0.01, D = 0.3, S = 0.75, Release = 0.16, VibDepth = 0.12, VibDelay = 0.25, VibRate = 5.5
        };

        private static Fm Vibes() => new Fm
        {
            Ratio = 4.0, Index = 0.9, IndexDecay = 0.1, Decay = 0.9, TremRate = 5.2, TremDepth = 0.3, Release = 0.3, Attack = 0.0015
        };

        private static Fm Glock() => new Fm { Ratio = 3.5, Index = 1.1, IndexDecay = 0.07, Decay = 0.55, Release = 0.35, Attack = 0.001 };

        private static Fm Bell() => new Fm { Ratio = 1.4, Index = 2.2, IndexDecay = 0.5, Decay = 1.4, Release = 0.6, Attack = 0.001, MaxSec = 4 };

        private static Membrane Timpani() => new Membrane { Decay = 1.5, Thump = 0.25, ThumpHz = 150 };

        // ------------------------------------------------------------------ stings

        /// <summary>Mono 44.1 kHz one-shot: "victory", "defeat", "era_complete", "boss_intro".</summary>
        public static float[] RenderSting(string id)
        {
            const int sr = SfxBank.SampleRate;
            Song s;
            switch (id)
            {
                case "defeat": s = StingDefeat(sr); break;
                case "era_complete": s = StingEraComplete(sr); break;
                case "boss_intro": s = StingBoss(sr); break;
                default: s = StingVictory(sr); break;
            }
            float[] st = s.Render();
            int n = st.Length / 2;
            var o = new float[n];
            for (int i = 0; i < n; i++) o[i] = 0.5f * (st[2 * i] + st[2 * i + 1]);
            float p = AudioDsp.Peak(o);
            int last = n - 1;
            float thr = p * 0.004f;
            while (last > sr / 2 && Math.Abs(o[last]) < thr) last--;
            int keep = Math.Min(n, last + sr / 20);
            if (keep < n) Array.Resize(ref o, keep);
            AudioDsp.FadeEdges(o, 32, Math.Min(keep / 4, sr * 3 / 10));
            p = AudioDsp.Peak(o);
            if (p > 0) AudioDsp.Scale(o, 0.85f / p);
            return o;
        }

        private static Song OneShot(int sr, uint seed, double bpm, int spb, int bpb, int bars, double tail)
        {
            return new Song(sr, seed, bpm, spb, bpb, bars) { Loop = false, TailSec = tail, TargetRms = 0.18, Humanize = 0.003 };
        }

        // Victory: the hero motif as a bright fanfare in Bb, landing on a held chord with a glockenspiel sparkle (~4 s).
        private static Song StingVictory(int sr)
        {
            var s = OneShot(sr, 11, 132, 4, 4, 2, 1.4);
            s.Prog("Bb Eb | Bb");
            var tpt = s.Add(Brass(900), -15, 0.1, 0.15, 0.3, 70);
            tpt.N("F4:2 Bb4:3 F5:3 Eb5:1 D5:1 C5:2 D5:2 F5:2 | Bb5:10! .:6 |");
            var horn = s.Add(Brass(500), -21, -0.25, 0.1, 0.3, 60);
            horn.Voices = 3;
            horn.N(".:2 x:6 x:8 | x:10! .:6 |");
            var low = s.Add(LowStrings(), -21, 0, 0, 0.2, 40);
            low.N(".:2 1:6 1:8 | 1:10 .:6 |");
            var timp = s.Add(Timpani(), -19, 0, 0, 0.2, 41);
            timp.N(".:2 F2:6 Bb1:4 F2:2 F2:2* | Bb1:10! .:6 |");
            var gl = s.Add(Glock(), -23, 0.4, 0.3, 0.3, 84);
            gl.At(1).N("Bb5:2 D6:2 F6:2 Bb6:10 |");
            var cym = s.Add(new Kit(Dk.Crash), -30, -0.2, 0, 0.3);
            cym.At(1).D("X............... |");
            return s;
        }

        // Defeat: the motif turned upside down and deflated - a wry bassoon sigh, a sagging blue note, a final pizzicato plunk (~4.5 s).
        private static Song StingDefeat(int sr)
        {
            var s = OneShot(sr, 12, 112, 4, 4, 2, 1.2);
            s.Prog("Gm Eb | Cm D7");
            var bsn = s.Add(Bassoon(), -16, 0.0, 0.15, 0.3, 52);
            bsn.N("D4:4 G3:6 A3:2 Bb3:2 A3:2 | Ab3:4~ G3:4 F#3:4 .:4 |");
            var cl = s.Add(Clarinet(), -21, 0.2, 0.15, 0.3, 62);
            cl.N(".:8 Eb4:4 D4:4 | C4:6' .:10 |");
            var str = s.Add(Strings(1000), -24, -0.2, 0, 0.35, 58);
            str.N("x:8 x:8 | x:8 x:4 .:4 |");
            var pz = s.Add(Pizz(), -19, 0, 0, 0.2, 43);
            pz.N("G2:4 .:4 Eb2:4 .:4 | C2:4 .:4 D2:2 .:2 G1:4! |");
            return s;
        }

        // Era complete: a broader, grander statement of the motif - strings, horns, timpani roll and bells (~6 s).
        private static Song StingEraComplete(int sr)
        {
            var s = OneShot(sr, 13, 108, 4, 4, 3, 1.8);
            s.Prog("Eb F | Bb _ _ F | Bb");
            var tpt = s.Add(Brass(850), -15, 0.1, 0.12, 0.35, 70);
            tpt.N(".:14 F4:2 | Bb4:4 F5:6 Eb5:2 D5:2 C5:2 | D5:2 F5:2 Bb5:8! .:4 |");
            var horn = s.Add(Brass(480), -21, -0.3, 0.1, 0.35, 60);
            horn.Voices = 3;
            horn.N("x:8 x:8 | x:8 x:8 | x:12! .:4 |");
            var str = s.Add(Strings(1700), -23, 0.3, 0.05, 0.4, 67);
            str.N("x:8 x:8 | x:8 x:8 | x:12 .:4 |");
            var low = s.Add(LowStrings(), -21, 0, 0, 0.25, 40);
            low.N("1:8 1:8 | 1:8 1:8 | 1:12 .:4 |");
            var timp = s.Add(Timpani(), -19, 0, 0, 0.25, 41);
            timp.N("Eb2:8 F2:8 | Bb1:4 .:4 F2:8* | Bb1:12! .:4 |");
            var bell = s.Add(Bell(), -22, 0.35, 0.25, 0.4, 82);
            bell.At(2).N("Bb5:2 F6:2 Bb6:12 |");
            var cym = s.Add(new Kit(Dk.Crash), -30, -0.2, 0, 0.3);
            cym.At(2).D("X............... |");
            return s;
        }

        // Boss intro (3/4): low brass swelling over a timpani roll, then a hit and the motif snarled in C minor (~4.5 s).
        private static Song StingBoss(int sr)
        {
            var s = OneShot(sr, 14, 100, 4, 3, 2, 1.6);
            s.Prog("Ab7 | Cm");
            var low = s.Add(Brass(380), -19, -0.15, 0, 0.35, 48);
            low.Voices = 3;
            low.N("x:12 | x:10! .:2 |");
            var tbn = s.Add(Brass(520), -15, 0.15, 0.1, 0.35, 55);
            tbn.N(".:4 G2:4 Ab2:4 | C3:2 G3:3 F3:1 Eb3:1 D3:1 C3:4! |");
            var timp = s.Add(Timpani(), -17, 0, 0, 0.25, 36);
            timp.N("C2:12* | C2:4! .:4 G1:2 C2:2! |");
            var bd = s.Add(new Kit(Dk.BassDrum), -17, 0, 0, 0.3);
            bd.At(1).D("X.......x.X. |");
            var cym = s.Add(new Kit(Dk.Crash, 0.8), -28, 0.2, 0, 0.35);
            cym.At(1).D("X........... |");
            return s;
        }
    }
}
