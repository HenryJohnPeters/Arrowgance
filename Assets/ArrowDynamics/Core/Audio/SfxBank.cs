using System;

namespace ArrowDynamics.Core
{
    /// <summary>Every sound effect in the game. Order and names are referenced by game code: append only.</summary>
    public enum Sfx
    {
        BowDraw, BowRelease, ArrowLoop, ImpactWood, ImpactStone, ImpactMetal, ImpactFlesh, ImpactDirt, ImpactCloth,
        GlassShatter, Ricochet, RopeSnap, ChainSnap, Explosion, ExplosionBig, Ignite, FireLoop, WoodBreak, StoneBreak,
        MetalBreak, IceBreak, Thud, Clang, Bell, Splash, Zap, Freeze, LaserHum, LaserBurn, Portal, FocusIn, FocusOut,
        FocusEmpty, FocusLoop, PickupFocus, PickupCoin, PickupRelic, PickupBoost, Lever, Gong, Grunt, GruntHeavy,
        RobotDeath, BeastRoar, BeastDeath, Alarm, Cheer, UiClick, UiBack, UiOpen, UiBuy, UiDenied, UiEquip, Star,
        ScoreTick, ComboSting, Countdown, PortalOpen, Whoosh, Crumble, WindLoop
    }

    /// <summary>
    /// Procedural sound effects: every clip is synthesised from oscillators, filtered noise and modal resonators.
    /// Pure functions of (sfx, variant): safe to call from any thread, several at once.
    /// </summary>
    public static partial class SfxBank
    {
        public const int SampleRate = 44100;
        private const double SR = SampleRate;
        private const double Tau = AudioDsp.Tau;

        /// <summary>How many distinct variants exist (1..4).</summary>
        public static int Variants(Sfx sfx)
        {
            switch (sfx)
            {
                case Sfx.ImpactWood:
                case Sfx.ImpactStone:
                case Sfx.ImpactMetal:
                case Sfx.ImpactFlesh:
                case Sfx.WoodBreak:
                case Sfx.Grunt:
                    return 4;
                case Sfx.BowRelease:
                case Sfx.ImpactDirt:
                case Sfx.ImpactCloth:
                case Sfx.GlassShatter:
                case Sfx.Ricochet:
                case Sfx.RopeSnap:
                case Sfx.ChainSnap:
                case Sfx.Explosion:
                case Sfx.StoneBreak:
                case Sfx.MetalBreak:
                case Sfx.IceBreak:
                case Sfx.Thud:
                case Sfx.Clang:
                case Sfx.Splash:
                case Sfx.Zap:
                case Sfx.GruntHeavy:
                case Sfx.BeastRoar:
                case Sfx.PickupCoin:
                case Sfx.Star:
                case Sfx.ComboSting:
                    return 3;
                case Sfx.BowDraw:
                case Sfx.ExplosionBig:
                case Sfx.Ignite:
                case Sfx.Bell:
                case Sfx.Freeze:
                case Sfx.LaserBurn:
                case Sfx.Portal:
                case Sfx.Lever:
                case Sfx.RobotDeath:
                case Sfx.BeastDeath:
                case Sfx.Alarm:
                case Sfx.Cheer:
                case Sfx.ScoreTick:
                case Sfx.Countdown:
                case Sfx.Whoosh:
                case Sfx.Crumble:
                    return 2;
                default:
                    return 1;
            }
        }

        /// <summary>True for seamless loops.</summary>
        public static bool IsLoop(Sfx sfx)
        {
            return sfx == Sfx.ArrowLoop || sfx == Sfx.FireLoop || sfx == Sfx.LaserHum || sfx == Sfx.FocusLoop || sfx == Sfx.WindLoop;
        }

        /// <summary>Mono samples in -1..1 at <see cref="SampleRate"/>. Deterministic for a given (sfx, variant); variants wrap.</summary>
        public static float[] Render(Sfx sfx, int variant = 0)
        {
            int vars = Variants(sfx);
            int v = ((variant % vars) + vars) % vars;
            var r = new AudioRng((uint)((int)sfx * 7919 + v * 104729 + 17));
            float[] o;
            float peak = 0.8f;
            switch (sfx)
            {
                case Sfx.BowDraw: o = BowDraw(r, v); peak = 0.5f; break;
                case Sfx.BowRelease: o = BowRelease(r, v); peak = 0.8f; break;
                case Sfx.ArrowLoop: o = ArrowLoop(r); peak = 0.45f; break;
                case Sfx.ImpactWood: o = ImpactWood(r, v); peak = 0.85f; break;
                case Sfx.ImpactStone: o = ImpactStone(r, v); peak = 0.8f; break;
                case Sfx.ImpactMetal: o = ImpactMetal(r, v); peak = 0.75f; break;
                case Sfx.ImpactFlesh: o = ImpactFlesh(r, v); peak = 0.85f; break;
                case Sfx.ImpactDirt: o = ImpactDirt(r, v); peak = 0.75f; break;
                case Sfx.ImpactCloth: o = ImpactCloth(r, v); peak = 0.6f; break;
                case Sfx.GlassShatter: o = GlassShatter(r, v); peak = 0.85f; break;
                case Sfx.Ricochet: o = Ricochet(r, v); peak = 0.7f; break;
                case Sfx.RopeSnap: o = RopeSnap(r, v); peak = 0.8f; break;
                case Sfx.ChainSnap: o = ChainSnap(r, v); peak = 0.8f; break;
                case Sfx.Explosion: o = Explosion(r, v, false); peak = 0.95f; break;
                case Sfx.ExplosionBig: o = Explosion(r, v, true); peak = 0.97f; break;
                case Sfx.Ignite: o = Ignite(r, v); peak = 0.7f; break;
                case Sfx.FireLoop: o = FireLoop(r); peak = 0.6f; break;
                case Sfx.WoodBreak: o = WoodBreak(r, v); peak = 0.9f; break;
                case Sfx.StoneBreak: o = StoneBreak(r, v); peak = 0.9f; break;
                case Sfx.MetalBreak: o = MetalBreak(r, v); peak = 0.85f; break;
                case Sfx.IceBreak: o = IceBreak(r, v); peak = 0.8f; break;
                case Sfx.Thud: o = Thud(r, v); peak = 0.9f; break;
                case Sfx.Clang: o = Clang(r, v); peak = 0.8f; break;
                case Sfx.Bell: o = Bell(r, v); peak = 0.75f; break;
                case Sfx.Splash: o = Splash(r, v); peak = 0.8f; break;
                case Sfx.Zap: o = Zap(r, v); peak = 0.7f; break;
                case Sfx.Freeze: o = Freeze(r, v); peak = 0.65f; break;
                case Sfx.LaserHum: o = LaserHum(r); peak = 0.45f; break;
                case Sfx.LaserBurn: o = LaserBurn(r, v); peak = 0.6f; break;
                case Sfx.Portal: o = Portal(r, v); peak = 0.75f; break;
                case Sfx.FocusIn: o = Focus(r, true); peak = 0.8f; break;
                case Sfx.FocusOut: o = Focus(r, false); peak = 0.7f; break;
                case Sfx.FocusEmpty: o = FocusEmpty(r); peak = 0.55f; break;
                case Sfx.FocusLoop: o = FocusLoop(r); peak = 0.5f; break;
                case Sfx.PickupFocus: o = PickupFocus(r); peak = 0.65f; break;
                case Sfx.PickupCoin: o = PickupCoin(r, v); peak = 0.6f; break;
                case Sfx.PickupRelic: o = PickupRelic(r); peak = 0.7f; break;
                case Sfx.PickupBoost: o = PickupBoost(r); peak = 0.65f; break;
                case Sfx.Lever: o = Lever(r, v); peak = 0.8f; break;
                case Sfx.Gong: o = Gong(r); peak = 0.85f; break;
                case Sfx.Grunt: o = Grunt(r, v); peak = 0.8f; break;
                case Sfx.GruntHeavy: o = GruntHeavy(r, v); peak = 0.85f; break;
                case Sfx.RobotDeath: o = RobotDeath(r, v); peak = 0.6f; break;
                case Sfx.BeastRoar: o = BeastRoar(r, v); peak = 0.9f; break;
                case Sfx.BeastDeath: o = BeastDeath(r, v); peak = 0.85f; break;
                case Sfx.Alarm: o = Alarm(r, v); peak = 0.7f; break;
                case Sfx.Cheer: o = Cheer(r, v); peak = 0.7f; break;
                case Sfx.UiClick: o = UiClick(r); peak = 0.5f; break;
                case Sfx.UiBack: o = UiBack(r); peak = 0.5f; break;
                case Sfx.UiOpen: o = UiOpen(r); peak = 0.5f; break;
                case Sfx.UiBuy: o = UiBuy(r); peak = 0.65f; break;
                case Sfx.UiDenied: o = UiDenied(r); peak = 0.5f; break;
                case Sfx.UiEquip: o = UiEquip(r); peak = 0.55f; break;
                case Sfx.Star: o = Star(r, v); peak = 0.7f; break;
                case Sfx.ScoreTick: o = ScoreTick(r, v); peak = 0.4f; break;
                case Sfx.ComboSting: o = ComboSting(r, v); peak = 0.75f; break;
                case Sfx.Countdown: o = Countdown(r, v); peak = 0.6f; break;
                case Sfx.PortalOpen: o = PortalOpen(r); peak = 0.85f; break;
                case Sfx.Whoosh: o = Whoosh(r, v); peak = 0.6f; break;
                case Sfx.Crumble: o = Crumble(r, v); peak = 0.9f; break;
                case Sfx.WindLoop: o = WindLoop(r); peak = 0.5f; break;
                default: throw new ArgumentOutOfRangeException(nameof(sfx));
            }
            if (IsLoop(sfx)) FinishLoop(o, peak);
            else o = Finish(o, peak);
            return o;
        }

        // ------------------------------------------------------------------ building blocks

        private static float[] Buf(double sec) => new float[Math.Max(64, (int)(sec * SR))];

        private static double Pv(int v, double k)
        {
            switch (v & 3)
            {
                case 1: return 1.0 + 0.07 * k;
                case 2: return 1.0 - 0.06 * k;
                case 3: return 1.0 + 0.13 * k;
                default: return 1.0;
            }
        }

        /// <summary>
        /// Swept oscillator. wave: 0 sine, 1 triangle, 2 square, 3 saw. Pitch glides f0 to f1 (exponentially, shaped by curve).
        /// Envelope: linear attack, then exponential decay with time constant dec (dec &lt;= 0 holds), short fade at the end.
        /// </summary>
        private static void Tone(float[] o, double t0, double dur, double f0, double f1, double amp, double att, double dec,
            int wave = 0, double curve = 1.0, double vibHz = 0, double vibDepth = 0, double glide = 0)
        {
            int s = (int)(t0 * SR), n = (int)(dur * SR);
            if (s < 0) s = 0;
            if (s + n > o.Length) n = o.Length - s;
            if (n <= 0) return;
            if (wave != 0 && att < 0.0006) att = 0.0006;
            double ph = wave == 1 ? 0.25 : 0.0;
            double lr = Math.Log(f1 / f0);
            // the pitch glide spans the whole note unless a shorter glide time is given (then it holds f1)
            int gn = glide > 0 ? Math.Max(1, Math.Min(n, (int)(glide * SR))) : n;
            double fmul = Math.Exp(lr / gn), f = f0;
            // end fade: at least 4 ms and one and a half periods of the final pitch, so low tones never stop with a click
            int fade = Math.Min(n / 2, (int)Math.Max(0.004 * SR, 1.5 * SR / Math.Min(f0, f1)));
            int attN = (int)(att * SR);
            double e = 1.0, emul = dec > 0 ? Math.Exp(-1.0 / (dec * SR)) : 1.0;
            for (int i = 0; i < n; i++)
            {
                double fi;
                if (curve == 1.0) { fi = f; if (i < gn) f *= fmul; }
                else fi = f0 * Math.Exp(lr * Math.Pow(Math.Min(1.0, (double)i / gn), curve));
                if (vibHz > 0) fi *= 1.0 + vibDepth * AudioDsp.Sin(vibHz * i / SR);
                double dt = fi / SR;
                ph += dt;
                if (ph >= 1.0) ph -= 1.0;
                float w;
                switch (wave)
                {
                    case 1: w = AudioDsp.Tri(ph); break;
                    case 2: w = AudioDsp.Pulse(ph, dt, 0.5) * 2f; break;
                    case 3: w = AudioDsp.Saw(ph, dt); break;
                    default: w = AudioDsp.SinW(ph); break;
                }
                double env;
                if (i < attN) env = (double)i / attN;
                else { env = e; e *= emul; }
                if (i > n - fade) env *= (double)(n - i) / fade;
                o[s + i] += (float)(w * env * amp);
            }
        }

        /// <summary>Filtered noise burst. mode: 0 white, 1 low-pass, 2 high-pass, 3 band-pass; cutoff sweeps fc0 to fc1.</summary>
        private static void Noise(float[] o, AudioRng r, double t0, double dur, double amp, double att, double dec,
            int mode, double fc0 = 1000, double fc1 = -1, double q = 0.707)
        {
            int s = (int)(t0 * SR), n = (int)(dur * SR);
            if (s < 0) s = 0;
            if (s + n > o.Length) n = o.Length - s;
            if (n <= 0) return;
            if (fc1 <= 0) fc1 = fc0;
            var svf = new Svf();
            double lr = Math.Log(fc1 / fc0);
            int fade = Math.Min(n / 2, (int)(0.004 * SR));
            int attN = (int)(att * SR);
            double e = 1.0, emul = dec > 0 ? Math.Exp(-1.0 / (dec * SR)) : 1.0;
            bool sweep = Math.Abs(lr) > 1e-6;
            svf.Set(SR, fc0, q);
            for (int i = 0; i < n; i++)
            {
                if (sweep && (i & 31) == 0) svf.Set(SR, fc0 * Math.Exp(lr * i / n), q);
                float x = r.Bip();
                if (mode != 0)
                {
                    svf.Tick(x);
                    x = mode == 1 ? svf.Low : (mode == 2 ? svf.High : svf.Band);
                }
                double env;
                if (i < attN) env = (double)i / attN;
                else { env = e; e *= emul; }
                if (i > n - fade) env *= (double)(n - i) / fade;
                o[s + i] += (float)(x * env * amp);
            }
        }

        /// <summary>Short band-passed noise grain.</summary>
        private static void Click(float[] o, AudioRng r, double t0, double amp, double fc, double q, double dec)
        {
            Noise(o, r, t0, dec * 7 + 0.002, amp, 0.0003, dec, 3, fc, fc, q);
        }

        /// <summary>Bank of decaying resonators struck by an impulse (excMs = 0) or a short noise burst. t60 in seconds per mode.</summary>
        private static void Modes(float[] o, AudioRng r, double t0, double amp, double excMs, double[] f, double[] a, double[] t60,
            double fScale = 1.0, double decScale = 1.0)
        {
            int s = (int)(t0 * SR);
            if (s < 0) s = 0;
            if (s >= o.Length) return;
            int en = Math.Max(1, (int)(excMs * SR / 1000.0));
            var e = new float[en];
            if (en == 1) e[0] = 1f;
            else
            {
                float norm = (float)(2.83 / Math.Sqrt(en));
                for (int i = 0; i < en; i++) e[i] = r.Bip() * norm * (float)(0.5 - 0.5 * Math.Cos(Tau * (i + 0.5) / en));
            }
            for (int k = 0; k < f.Length; k++)
            {
                double fk = f[k] * fScale;
                if (fk >= SR * 0.45 || fk < 15) continue;
                double td = t60[k < t60.Length ? k : t60.Length - 1] * decScale;
                double rr = Math.Pow(10.0, -3.0 / (td * SR));
                double w = Tau * fk / SR;
                float c1 = (float)(2 * rr * Math.Cos(w)), c2 = (float)(-rr * rr);
                float g = (float)(a[k < a.Length ? k : a.Length - 1] * amp * Math.Sin(w));
                int n = Math.Min(o.Length - s, (int)(td * SR * 1.2) + en);
                float y1 = 0, y2 = 0;
                for (int i = 0; i < n; i++)
                {
                    float y = c1 * y1 + c2 * y2;
                    if (i < en) y += e[i] * g;
                    y2 = y1; y1 = y;
                    o[s + i] += y;
                }
            }
        }

        /// <summary>Plucked/stretched-string twang: harmonic series whose upper partials die first, with a pitch glide.</summary>
        private static void Twang(float[] o, AudioRng r, double t0, double dur, double f0, double f1, double amp, int harmonics,
            double decay, double hfDamp)
        {
            int s = (int)(t0 * SR), n = (int)(dur * SR);
            if (s + n > o.Length) n = o.Length - s;
            if (n <= 0) return;
            double lr = Math.Log(f1 / f0);
            int fade = Math.Min(n / 2, (int)(0.004 * SR));
            int attN = (int)(0.001 * SR);
            for (int k = 1; k <= harmonics; k++)
            {
                if (k * Math.Max(f0, f1) > SR * 0.45) break;
                double ph = r.Next();
                double e = 1.0, emul = Math.Exp(-(1.0 + hfDamp * (k - 1)) / (decay * SR));
                double a = amp / k;
                for (int i = 0; i < n; i++)
                {
                    double f = f0 * Math.Exp(lr * Math.Min(1.0, i / (0.35 * n)));
                    ph += k * f / SR;
                    if (ph >= 1.0) ph -= Math.Floor(ph);
                    double env = e;
                    e *= emul;
                    if (i < attN) env *= (double)i / attN;
                    if (i > n - fade) env *= (double)(n - i) / fade;
                    o[s + i] += (float)(AudioDsp.SinW(ph) * env * a);
                }
            }
        }

        /// <summary>Bright bell-like ping: fundamental plus quickly decaying upper partials.</summary>
        private static void Ping(float[] o, double t0, double f, double amp, double dec, double bright = 1.0)
        {
            double dur = dec * 6 + 0.01;
            Tone(o, t0, dur, f, f, amp, 0.002, dec);
            Tone(o, t0, dur * 0.7, f * 2, f * 2, amp * 0.35 * bright, 0.002, dec * 0.6);
            Tone(o, t0, dur * 0.5, f * 3.01, f * 3.01, amp * 0.16 * bright, 0.001, dec * 0.35);
            if (f * 4.2 < 12000) Tone(o, t0, dur * 0.3, f * 4.2, f * 4.2, amp * 0.08 * bright, 0.001, dec * 0.2);
        }

        private static double Key(double[] keys, double u)
        {
            if (keys.Length == 1) return keys[0];
            double x = AudioDsp.Clamp(u, 0, 1) * (keys.Length - 1);
            int i = (int)x;
            if (i >= keys.Length - 1) return keys[keys.Length - 1];
            return keys[i] + (keys[i + 1] - keys[i]) * (x - i);
        }

        /// <summary>
        /// Cartoon voice: a buzzy glottal source with a pitch contour pushed through three gliding formant band-passes.
        /// pitch and f1..f3 are evenly spaced keyframes across the duration.
        /// </summary>
        private static void Vox(float[] o, AudioRng r, double t0, double dur, double[] pitch, double[] f1, double[] f2, double[] f3,
            double amp, double att, double rel, double breath, double rough = 0, double roughHz = 30, double tract = 1.0)
        {
            int s = (int)(t0 * SR), n = (int)(dur * SR);
            if (s + n > o.Length) n = o.Length - s;
            if (n <= 0) return;
            var a = new Svf(); var b = new Svf(); var c = new Svf();
            double ph = 0, rph = r.Next(), jit = 0, jitTarget = 0;
            float tilt = 0, body = 0;
            int attN = Math.Max(1, (int)(att * SR)), relN = Math.Max(1, (int)(rel * SR));
            for (int i = 0; i < n; i++)
            {
                double u = (double)i / n;
                if ((i & 31) == 0)
                {
                    a.Set(SR, Key(f1, u) * tract, 5.0);
                    b.Set(SR, Key(f2, u) * tract, 8.0);
                    c.Set(SR, Key(f3, u) * tract, 9.0);
                }
                if ((i & 255) == 0) jitTarget = r.Bip() * 0.02;
                jit += (jitTarget - jit) * 0.01;
                double f = Key(pitch, u) * (1.0 + jit);
                double dt = f / SR;
                ph += dt;
                if (ph >= 1.0) ph -= 1.0;
                float src = AudioDsp.Saw(ph, dt);
                tilt += (src - tilt) * 0.11f;                    // ~ -6 dB/oct above 800 Hz: softer, more vocal
                float x = tilt + r.Bip() * (float)breath;
                if (rough > 0)
                {
                    rph += roughHz * (1.0 + jit * 6) / SR;
                    if (rph >= 1.0) rph -= 1.0;
                    x *= (float)(1.0 - rough * (0.5 + 0.5 * AudioDsp.SinW(rph)));
                }
                body += (x - body) * 0.04f;
                float y = a.BP(x) + 0.7f * b.BP(x) + 0.35f * c.BP(x) + 0.25f * body;
                double env = 1.0;
                if (i < attN) env = (double)i / attN;
                if (i > n - relN) env *= (double)(n - i) / relN;
                o[s + i] += (float)(y * env * amp);
            }
        }

        private static void Mix(float[] o, float[] src, double t0, double gain)
        {
            int s = (int)(t0 * SR);
            float g = (float)gain;
            for (int i = 0; i < src.Length && s + i < o.Length; i++) o[s + i] += src[i] * g;
        }

        private static void LowPassAll(float[] o, double fc)
        {
            Biquad.LowPass(SR, fc, 0.707).Process(o);
        }

        private static void Drive(float[] o, double gain)
        {
            float p = AudioDsp.Peak(o);
            if (p <= 0) return;
            float g = (float)(gain / p);
            for (int i = 0; i < o.Length; i++) o[i] = AudioDsp.Sat(o[i] * g);
        }

        /// <summary>Sample-rate and bit-depth reduction.</summary>
        private static void Crush(float[] o, int hold, int levels)
        {
            float held = 0;
            for (int i = 0; i < o.Length; i++)
            {
                if (i % hold == 0) held = (float)Math.Round(o[i] * levels) / levels;
                o[i] = held;
            }
        }

        /// <summary>Small diffuse room tail mixed into the buffer in place (the buffer must already include room for the tail).</summary>
        private static void Room(float[] o, double mix, double feedback)
        {
            int[] combLen = { 1117, 1291, 1493, 1657 };
            int[] apLen = { 347, 113 };
            var combs = new float[4][];
            var store = new float[4];
            var ci = new int[4];
            for (int k = 0; k < 4; k++) combs[k] = new float[combLen[k]];
            var aps = new float[2][];
            var ai = new int[2];
            for (int k = 0; k < 2; k++) aps[k] = new float[apLen[k]];
            float fb = (float)feedback, m = (float)mix;
            for (int i = 0; i < o.Length; i++)
            {
                float x = o[i] * 0.25f, w = 0;
                for (int k = 0; k < 4; k++)
                {
                    float[] cb = combs[k];
                    float y = cb[ci[k]];
                    store[k] = y * 0.7f + store[k] * 0.3f;
                    cb[ci[k]] = x + store[k] * fb;
                    if (++ci[k] >= cb.Length) ci[k] = 0;
                    w += y;
                }
                for (int k = 0; k < 2; k++)
                {
                    float[] ab = aps[k];
                    float bo = ab[ai[k]];
                    float y = bo - w;
                    ab[ai[k]] = w + bo * 0.5f;
                    if (++ai[k] >= ab.Length) ai[k] = 0;
                    w = y;
                }
                o[i] += w * m;
            }
        }

        /// <summary>One-shot post: DC/rumble high-pass, trim silent tail, edge fades, peak normalise.</summary>
        private static float[] Finish(float[] o, float peak)
        {
            Biquad.HighPass(SR, 28, 0.707).Process(o);
            float p = AudioDsp.Peak(o);
            if (p > 0)
            {
                int last = o.Length - 1;
                float thr = p * 0.0015f;
                while (last > 256 && Math.Abs(o[last]) < thr) last--;
                int keep = Math.Min(o.Length, last + (int)(0.012 * SR));
                if (keep < o.Length) Array.Resize(ref o, keep);
            }
            // end fade proportional to the clip (8-40 ms): a short clip that is still sounding ends softly instead of chopping
            int fadeOut = (int)(AudioDsp.Clamp(o.Length * 0.12, 0.008 * SR, 0.04 * SR));
            AudioDsp.FadeEdges(o, (int)(0.0004 * SR), fadeOut);
            p = AudioDsp.Peak(o);
            if (p > 0) AudioDsp.Scale(o, peak / p);
            return o;
        }

        /// <summary>Loop post: remove DC (keeps periodicity), peak normalise. No fades.</summary>
        private static void FinishLoop(float[] o, float peak)
        {
            double mean = 0;
            for (int i = 0; i < o.Length; i++) mean += o[i];
            float m = (float)(mean / o.Length);
            for (int i = 0; i < o.Length; i++) o[i] -= m;
            float p = AudioDsp.Peak(o);
            if (p > 0) AudioDsp.Scale(o, peak / p);
        }

        /// <summary>
        /// Seamlessly looping filtered noise: periodic white noise is run twice round a (possibly modulated, periodic) filter and the
        /// second lap kept, so the filter state at the end matches the start. mode: 1 LP, 2 HP, 3 BP. Output RMS is normalised to 1.
        /// </summary>
        private static float[] LoopNoise(AudioRng r, int n, int mode, Func<double, double> fcOfU, double q)
        {
            var white = new float[n];
            for (int i = 0; i < n; i++) white[i] = r.Bip();
            var o = new float[n];
            var svf = new Svf();
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < n; i++)
                {
                    if ((i & 31) == 0) svf.Set(SR, fcOfU((double)i / n), q);
                    svf.Tick(white[i]);
                    o[i] = mode == 1 ? svf.Low : (mode == 2 ? svf.High : svf.Band);
                }
            }
            double sum = 0;
            for (int i = 0; i < n; i++) sum += o[i] * o[i];
            float g = (float)(1.0 / Math.Sqrt(sum / n + 1e-12));
            for (int i = 0; i < n; i++) o[i] *= g;
            return o;
        }

        /// <summary>Exactly periodic sine layer: an integer number of cycles in the loop.</summary>
        private static void LoopSine(float[] o, int cycles, double amp, double phase = 0)
        {
            int n = o.Length;
            for (int i = 0; i < n; i++)
            {
                double ph = ((long)cycles * i % n) / (double)n + phase;
                o[i] += (float)(amp * AudioDsp.Sin(ph));
            }
        }

        /// <summary>Periodic LFO value (cycles per loop) at loop position u.</summary>
        private static double Lfo(double u, int cycles, double phase) => Math.Sin(Tau * (cycles * u + phase));
    }
}
