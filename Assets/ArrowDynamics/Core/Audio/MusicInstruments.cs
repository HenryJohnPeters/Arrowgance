using System;

namespace ArrowDynamics.Core
{
    /// <summary>A sound source for the sequencer. Instances are created per render and may cache per-instance data.</summary>
    internal abstract class Inst
    {
        public double Release = 0.1;

        /// <summary>Upper bound on the samples <see cref="Play"/> writes for a note held for <paramref name="len"/> samples.</summary>
        public virtual int Length(int len, double midi, int sr) => len + (int)(Release * sr) + 2;

        /// <summary>Writes (overwrites) one note into o[0..]; returns the number of samples written.</summary>
        public abstract int Play(float[] o, int len, double midi, float vel, float bend, AudioRng r, int sr);
    }

    /// <summary>
    /// Subtractive voice: unison saw/pulse/triangle/sine (or additive drawbars), sub octave, drive, state-variable filter with
    /// envelope, key tracking and LFO, ADSR amp, delayed vibrato, pitch scoop, tremolo and a breath-noise path for winds.
    /// </summary>
    internal sealed class Synth : Inst
    {
        public float Saw, Pulse, Tri, Sine, Sub;
        public double Pw = 0.5;
        public double[] Bars;
        public int Unison = 1;
        public double Detune = 0.12;
        public double A = 0.005, D = 0.3, S = 0.7;
        public double Cutoff = 2000, KeyTrack = 0.5, EnvAmt, FDecay = 0.25, Q = 0.7, VelCut = 0.4;
        public double LfoRate, LfoDepth;
        public double VibRate = 5.2, VibDepth, VibDelay = 0.25;
        public double Scoop, ScoopTime = 0.05;
        public double Breath, BreathTune = 1.0, BreathQ = 2.0, Chiff;
        public double TremRate, TremDepth;
        public double Drive;
        public bool BandPass;

        /// <summary>PolyBLEP residual for a unit step at phase 0.</summary>
        private static float Blep(float t, float dt)
        {
            if (t < dt) { t /= dt; return t + t - t * t - 1f; }
            if (t > 1f - dt) { t = (t - 1f) / dt; return t * t + t + t + 1f; }
            return 0f;
        }

        public override int Play(float[] o, int len, double midi, float vel, float bend, AudioRng r, int sr)
        {
            int rel = (int)(Release * sr) + 1;
            int n = len + rel;
            double f0 = AudioDsp.MidiHz(midi);
            int u1 = Unison < 1 ? 1 : Unison;
            var ph = new float[u1];
            var mul = new float[u1];
            for (int u = 0; u < u1; u++)
            {
                ph[u] = r.Next();
                double sp = u1 == 1 ? 0 : 2.0 * u / (u1 - 1) - 1;
                mul[u] = (float)Math.Pow(2, Detune * 0.5 * sp / 12);
            }
            float uni = (float)(1.0 / Math.Sqrt(u1));
            double subPh = 0;
            var svf = new Svf();
            Svf bsv = null;
            if (Breath > 0 || Chiff > 0)
            {
                bsv = new Svf();
                bsv.Set(sr, Math.Min(f0 * BreathTune, sr * 0.4), BreathQ);
            }
            int attN = Math.Max(1, (int)(A * sr));
            double dMul = Math.Exp(-4.0 / Math.Max(1, D * sr));
            double rMul = Math.Exp(-6.9 / rel);
            double cMul = Math.Exp(-1.0 / (0.03 * sr));
            float env = 0, sus = (float)S, dm = (float)dMul, rm = (float)rMul;
            double chiff = Chiff;
            double keyF = Math.Pow(f0 / 261.6, KeyTrack);
            double velF = 1 - VelCut + VelCut * vel;
            double dt = f0 / sr;
            double tremPh = r.Next(), lfoPh = r.Next();
            float trem = 1f;
            int maxBar = Bars == null ? 0 : Math.Min(Bars.Length, (int)(sr * 0.45 / f0));
            float fsaw = Saw, fpulse = Pulse, ftri = Tri, fsine = Sine, fsub = Sub, drive = (float)Drive;
            for (int i = 0; i < n; i++)
            {
                if ((i & 15) == 0)
                {
                    double t = (double)i / sr;
                    double semis = 0;
                    if (Scoop != 0) semis -= Scoop * Math.Exp(-t / ScoopTime);
                    if (bend != 0 && t < 0.16) { double u = 1 - t / 0.16; semis += bend * u * u; }
                    if (VibDepth > 0 && t > VibDelay) semis += VibDepth * Math.Min(1, (t - VibDelay) / 0.35) * Math.Sin(AudioDsp.Tau * VibRate * t);
                    dt = f0 * (semis == 0 ? 1 : Math.Pow(2, semis / 12)) / sr;
                    double fc = Cutoff * keyF * velF * (1 + EnvAmt * Math.Exp(-t / FDecay));
                    if (LfoDepth > 0) fc *= 1 + LfoDepth * Math.Sin(AudioDsp.Tau * (LfoRate * t + lfoPh));
                    svf.Set(sr, fc, Q);
                    if (TremDepth > 0) trem = (float)(1 - TremDepth * (0.5 + 0.5 * Math.Sin(AudioDsp.Tau * (TremRate * t + tremPh))));
                }
                float x = 0, fdt = (float)dt, pw = (float)Pw;
                for (int u = 0; u < u1; u++)
                {
                    float d = fdt * mul[u];
                    float p = ph[u] + d;
                    if (p >= 1f) p -= 1f;
                    ph[u] = p;
                    if (fsaw != 0) x += fsaw * (p + p - 1f - Blep(p, d));
                    if (fpulse != 0)
                    {
                        float p2 = p + pw;
                        if (p2 >= 1f) p2 -= 1f;
                        x += fpulse * (p - p2 - Blep(p, d) + Blep(p2, d));
                    }
                    if (ftri != 0) x += ftri * (p < 0.5f ? 4f * p - 1f : 3f - 4f * p);
                    if (fsine != 0) x += fsine * AudioDsp.SinW(p);
                }
                x *= uni;
                if (maxBar > 0)
                {
                    double p = ph[0];
                    for (int h = 0; h < maxBar; h++)
                    {
                        double lv = Bars[h];
                        if (lv == 0) continue;
                        double q = p * (h + 1);
                        q -= Math.Floor(q);
                        x += (float)lv * AudioDsp.SinW(q);
                    }
                }
                if (fsub != 0)
                {
                    subPh += dt * 0.5;
                    if (subPh >= 1) subPh -= 1;
                    x += fsub * AudioDsp.SinW(subPh);
                }
                if (drive > 0) x = AudioDsp.Sat(x * drive);
                svf.Tick(x);
                float y = BandPass ? svf.Band : svf.Low;
                if (i < len)
                {
                    if (i < attN) env += (1f - env) / (attN - i);
                    else env = sus + (env - sus) * dm;
                }
                else env *= rm;
                if (bsv != null)
                {
                    bsv.Tick(r.Bip());
                    y += (float)((Breath + chiff) * bsv.Band);
                    chiff *= cMul;
                }
                o[i] = y * env * vel * trem;
            }
            return n;
        }
    }

    /// <summary>Karplus-Strong plucked string with tuned fractional delay, pick-position excitation, optional pickup comb and body.</summary>
    internal sealed class Pluck : Inst
    {
        public double Bright = 0.5, Decay = 1.5, DecayKey = 0.5, Damp = 0.5, Pick = 0.15, PickupComb;
        public double BodyHz, BodyQ = 1.2, BodyDb = 4;
        public double Body2Hz, Body2Db = 3;
        public double MaxSec = 2.5;
        public double Gain = 1.0;

        public override int Length(int len, double midi, int sr) => Math.Min(len + (int)(Release * sr), (int)(MaxSec * sr)) + 2;

        public override int Play(float[] o, int len, double midi, float vel, float bend, AudioRng r, int sr)
        {
            int n = Length(len, midi, sr) - 2;
            double f = AudioDsp.MidiHz(midi);
            double period = sr / f;
            double s = AudioDsp.Clamp(Damp, 0.05, 0.5);
            int d = Math.Max(2, (int)Math.Floor(period - s - 0.1));
            double frac = period - s - d;
            float c = (float)((1 - frac) / (1 + frac));
            var line = new float[d];
            float lp = 0, a = (float)(0.08 + 0.9 * Bright * (0.45 + 0.55 * vel));
            for (int i = 0; i < d; i++) { lp += (r.Bip() - lp) * a; line[i] = lp; }
            int pk = (int)(Pick * d);
            if (pk > 0) for (int i = d - 1; i >= pk; i--) line[i] -= line[i - pk];
            double mean = 0;
            for (int i = 0; i < d; i++) mean += line[i];
            float m = (float)(mean / d), pmax = 1e-6f;
            for (int i = 0; i < d; i++) { line[i] -= m; pmax = Math.Max(pmax, Math.Abs(line[i])); }
            float norm = vel / pmax;
            for (int i = 0; i < d; i++) line[i] *= norm;
            double t60 = Decay * Math.Pow(220.0 / f, DecayKey);
            float g = (float)Math.Pow(10, -3 / (t60 * f));
            float gr = (float)Math.Pow(10, -3 / (Math.Max(0.02, Release) * f));
            float fs = (float)s, f1 = 1 - fs;
            int pc = PickupComb > 0 ? Math.Max(1, (int)(PickupComb * period)) : 0;
            var hist = pc > 0 ? new float[pc] : null;
            int hi = 0;
            var body = BodyHz > 0 ? Biquad.Peak(sr, BodyHz, BodyQ, BodyDb) : null;
            var body2 = Body2Hz > 0 ? Biquad.Peak(sr, Body2Hz, 1.0, Body2Db) : null;
            float prev = 0, apx = 0, apy = 0, gain = (float)Gain;
            int idx = 0;
            int fade = Math.Min(n / 2, sr / 200);
            for (int i = 0; i < n; i++)
            {
                float x = line[idx];
                float y = f1 * x + fs * prev;
                prev = x;
                float ap = c * y + apx - c * apy;
                apx = y;
                apy = ap;
                line[idx] = ap * (i < len ? g : gr);
                if (++idx >= d) idx = 0;
                float outv = x;
                if (hist != null)
                {
                    float old = hist[hi];
                    hist[hi] = x;
                    if (++hi >= pc) hi = 0;
                    outv = x - 0.8f * old;
                }
                if (body != null) outv = body.Tick(outv);
                if (body2 != null) outv = body2.Tick(outv);
                if (i > n - fade) outv *= (float)(n - i) / fade;
                o[i] = outv * gain;
            }
            return n;
        }
    }

    /// <summary>Two-operator FM voice (bells, vibraphone, glockenspiel, e-piano) with decaying index and optional tremolo.</summary>
    internal sealed class Fm : Inst
    {
        public double Ratio = 1, Index = 1, IndexDecay = 0.4, IndexSustain, Attack = 0.002, Decay = 1.0, Sustain, TremRate, TremDepth;
        public double Detune;   // Hz offset of a second carrier for gentle beating
        public double MaxSec = 3.0;

        public override int Length(int len, double midi, int sr)
        {
            int nat = Sustain > 0 ? len : (int)(Math.Min(len / (double)sr, Decay * 6) * sr);
            return Math.Min(nat + (int)(Release * sr), (int)(MaxSec * sr)) + 2;
        }

        public override int Play(float[] o, int len, double midi, float vel, float bend, AudioRng r, int sr)
        {
            int n = Length(len, midi, sr) - 2;
            double fc = AudioDsp.MidiHz(midi), fm = fc * Ratio;
            double pc = r.Next(), pm = r.Next(), p2 = r.Next(), tp = r.Next();
            double dc = fc / sr, dm = fm / sr, d2 = (fc + Detune) / sr;
            int att = Math.Max(1, (int)(Attack * sr));
            int hold = Math.Min(len, n);
            double eMul = Math.Exp(-1.0 / (Decay * sr)), iMul = Math.Exp(-1.0 / (IndexDecay * sr));
            int rel = Math.Max(1, (int)(Release * sr));
            double rMul = Math.Exp(-6.9 / rel);
            double e = 1, ie = 1, relEnv = 1;
            double idx0 = Index * (0.6 + 0.4 * vel) / AudioDsp.Tau;
            float trem = 1f;
            int fade = Math.Min(n / 2, sr / 200);
            for (int i = 0; i < n; i++)
            {
                if (TremDepth > 0 && (i & 15) == 0)
                    trem = (float)(1 - TremDepth * (0.5 + 0.5 * Math.Sin(AudioDsp.Tau * (TremRate * i / sr + tp))));
                pm += dm; if (pm >= 1) pm -= 1;
                pc += dc; if (pc >= 1) pc -= 1;
                double ix = idx0 * (IndexSustain + (1 - IndexSustain) * ie);
                double arg = pc + ix * AudioDsp.SinW(pm);
                arg -= Math.Floor(arg);
                double y = AudioDsp.SinW(arg);
                if (Detune != 0)
                {
                    p2 += d2; if (p2 >= 1) p2 -= 1;
                    double a2 = p2 + ix * AudioDsp.SinW(pm);
                    a2 -= Math.Floor(a2);
                    y = 0.5 * (y + AudioDsp.SinW(a2));
                }
                double env = Sustain + (1 - Sustain) * e;
                if (i < att) env *= (double)i / att;
                if (i >= hold) { relEnv *= rMul; env *= relEnv; }
                if (i > n - fade) env *= (double)(n - i) / fade;
                o[i] = (float)(y * env * vel) * trem;
                e *= eMul;
                ie *= iMul;
            }
            return n;
        }
    }

    /// <summary>Struck tuned membrane or bar: a bank of decaying resonators excited by a short mallet burst (timpani, toms, marimba-like).</summary>
    internal sealed class Membrane : Inst
    {
        public double[] Ratios = { 1.0, 1.504, 1.742, 2.0, 2.245, 2.494 };
        public double[] Amps = { 1.0, 0.6, 0.45, 0.35, 0.25, 0.18 };
        public double[] Decays = { 1.0, 0.7, 0.55, 0.45, 0.35, 0.3 };
        public double Decay = 1.4, MalletMs = 2.5, Thump = 0.3, ThumpHz = 300, Glide = 0;
        public double MaxSec = 3.0;

        public override int Length(int len, double midi, int sr) => (int)(Math.Min(MaxSec, Decay * 1.3) * sr) + 2;

        public override int Play(float[] o, int len, double midi, float vel, float bend, AudioRng r, int sr)
        {
            int n = Length(len, midi, sr) - 2;
            Array.Clear(o, 0, n);
            double f0 = AudioDsp.MidiHz(midi);
            int en = Math.Max(2, (int)(MalletMs * 0.001 * sr));
            var ex = new float[en];
            float lp = 0;
            for (int i = 0; i < en; i++)
            {
                lp += (r.Bip() - lp) * 0.35f;
                ex[i] = lp * (float)(Math.Sin(Math.PI * (i + 0.5) / en)) * 3f / (float)Math.Sqrt(en);
            }
            for (int k = 0; k < Ratios.Length; k++)
            {
                double fk = f0 * Ratios[k];
                if (fk > sr * 0.45) continue;
                double td = Decay * Decays[k];
                double rr = Math.Pow(10.0, -3.0 / (td * sr));
                double w = AudioDsp.Tau * fk / sr;
                float c1 = (float)(2 * rr * Math.Cos(w)), c2 = (float)(-rr * rr);
                float g = (float)(Amps[k] * vel * Math.Sin(w) * 6);
                int m = Math.Min(n, (int)(td * sr * 1.25) + en);
                float y1 = 0, y2 = 0;
                for (int i = 0; i < m; i++)
                {
                    float y = c1 * y1 + c2 * y2;
                    if (i < en) y += ex[i] * g;
                    y2 = y1; y1 = y;
                    o[i] += y;
                }
            }
            if (Thump > 0)
            {
                double ph = 0, e = vel * Thump;
                double em = Math.Exp(-1.0 / (0.06 * sr));
                for (int i = 0; i < Math.Min(n, sr / 4); i++)
                {
                    double t = (double)i / sr;
                    ph += (ThumpHz * 0.5 + ThumpHz * 0.5 * Math.Exp(-t / 0.02)) / sr;
                    if (ph >= 1) ph -= 1;
                    o[i] += (float)(AudioDsp.SinW(ph) * e);
                    e *= em;
                }
            }
            int fade = Math.Min(n / 2, sr / 100);
            for (int i = n - fade; i < n; i++) o[i] *= (float)(n - i) / fade;
            return n;
        }
    }

    internal enum Dk
    {
        Kick, Snare, SnareMil, BrushTap, BrushSwish, Rim, HatC, HatO, HatPedal, Ride, Crash, Clap, Shaker, Tamb,
        FrameLow, FrameHigh, BigDrum, LogDrum, Bones, BlockHi, BlockLo, EKick, ESnare, EHat, EHatO, Glitch, BassDrum
    }

    /// <summary>Unpitched percussion: each hit is synthesised once per render (three variants) and then mixed by copy.</summary>
    internal sealed class Kit : Inst
    {
        private readonly Dk _kind;
        private readonly double _tune;
        private float[][] _cache;
        private int _next;

        public Kit(Dk kind, double tune = 1.0) { _kind = kind; _tune = tune; }

        public Dk Kind => _kind;

        private void Ensure(AudioRng r, int sr)
        {
            if (_cache != null) return;
            _cache = new float[3][];
            for (int v = 0; v < 3; v++)
            {
                var rv = new AudioRng(r.NextU() + (uint)v * 977u);
                _cache[v] = DrumSynth.Make(_kind, rv, sr, _tune * (1 + 0.012 * (v - 1)), v);
            }
        }

        public override int Length(int len, double midi, int sr)
        {
            int m = 0;
            if (_cache == null) return sr * 3;
            for (int v = 0; v < 3; v++) m = Math.Max(m, _cache[v].Length);
            return m;
        }

        public override int Play(float[] o, int len, double midi, float vel, float bend, AudioRng r, int sr)
        {
            Ensure(r, sr);
            int v = (_next + r.Int(2)) % 3;
            _next = v + 1;
            var s = _cache[v];
            float g = vel * vel * 1.15f;
            for (int i = 0; i < s.Length; i++) o[i] = s[i] * g;
            return s.Length;
        }
    }

    /// <summary>Pure drum synthesis functions.</summary>
    internal static class DrumSynth
    {
        public static float[] Make(Dk k, AudioRng r, int sr, double tune, int variant)
        {
            float[] o;
            switch (k)
            {
                case Dk.Kick:
                    o = Buf(sr, 0.5);
                    Sweep(o, sr, 0, 95 * tune, 46 * tune, 0.035, 0.9, 0.002, 0.22);
                    Noise(o, r, sr, 0, 0.012, 0.25, 0.0005, 0.004, 1, 2200, 0.7);
                    break;
                case Dk.BassDrum:   // concert bass drum: big, soft, booming
                    o = Buf(sr, 1.0);
                    Sweep(o, sr, 0, 70 * tune, 48 * tune, 0.06, 1.0, 0.004, 0.42);
                    Modal(o, r, sr, 0, 0.45, 3.0, new[] { 78 * tune, 121 * tune, 166 * tune }, new[] { 1.0, 0.5, 0.3 }, new[] { 0.5, 0.35, 0.25 });
                    Noise(o, r, sr, 0, 0.08, 0.25, 0.002, 0.025, 1, 500, 0.7);
                    break;
                case Dk.Snare:
                    o = Buf(sr, 0.35);
                    Sweep(o, sr, 0, 240 * tune, 185 * tune, 0.02, 0.5, 0.001, 0.06);
                    Noise(o, r, sr, 0, 0.3, 0.55, 0.0008, 0.09, 3, 3200 * tune, 0.8);
                    Noise(o, r, sr, 0, 0.2, 0.25, 0.0008, 0.05, 2, 6000, 0.7);
                    break;
                case Dk.SnareMil:  // field drum: tighter, rattling snares
                    o = Buf(sr, 0.45);
                    Sweep(o, sr, 0, 260 * tune, 205 * tune, 0.02, 0.4, 0.001, 0.07);
                    Noise(o, r, sr, 0, 0.42, 0.7, 0.0008, 0.13, 3, 2700 * tune, 1.1);
                    Noise(o, r, sr, 0, 0.3, 0.22, 0.0008, 0.08, 2, 5000, 0.7);
                    break;
                case Dk.BrushTap:
                    o = Buf(sr, 0.22);
                    Noise(o, r, sr, 0, 0.2, 0.7, 0.002, 0.05, 3, 3600 * tune, 0.6);
                    Sweep(o, sr, 0, 210, 190, 0.02, 0.12, 0.002, 0.04);
                    break;
                case Dk.BrushSwish:
                    o = Buf(sr, 0.35);
                    Noise(o, r, sr, 0, 0.32, 0.6, 0.07, 0.08, 3, 3000 * tune, 0.5);
                    break;
                case Dk.Rim:
                    o = Buf(sr, 0.12);
                    Modal(o, r, sr, 0, 0.6, 0.3, new[] { 1650 * tune, 2830 * tune, 4100 * tune }, new[] { 1.0, 0.6, 0.3 }, new[] { 0.045, 0.03, 0.02 });
                    Noise(o, r, sr, 0, 0.02, 0.35, 0.0003, 0.004, 3, 3200, 1.0);
                    break;
                case Dk.HatC:
                    o = Buf(sr, 0.12);
                    Metal(o, r, sr, 1.0 * tune, 0.8, 0.032, 8200, 6500);
                    Noise(o, r, sr, 0, 0.08, 0.25, 0.0005, 0.02, 2, 8000, 0.7);
                    break;
                case Dk.HatO:
                    o = Buf(sr, 0.55);
                    Metal(o, r, sr, 1.0 * tune, 0.75, 0.2, 8000, 6000);
                    Noise(o, r, sr, 0, 0.5, 0.2, 0.002, 0.15, 2, 7500, 0.7);
                    break;
                case Dk.HatPedal:
                    o = Buf(sr, 0.1);
                    Metal(o, r, sr, 1.0 * tune, 0.5, 0.022, 7000, 5500);
                    break;
                case Dk.Ride:
                    o = Buf(sr, 1.4);
                    Metal(o, r, sr, 1.17 * tune, 0.42, 0.55, 5200, 3600);
                    Modal(o, r, sr, 0, 0.18, 0.3, new[] { 2350 * tune, 3410 * tune, 5170 * tune }, new[] { 1.0, 0.7, 0.4 }, new[] { 0.7, 0.5, 0.3 });
                    Noise(o, r, sr, 0, 0.03, 0.2, 0.0003, 0.006, 3, 6000, 1.2);
                    break;
                case Dk.Crash:
                    o = Buf(sr, 2.2);
                    Metal(o, r, sr, 0.93 * tune, 0.6, 0.9, 6000, 3000);
                    Noise(o, r, sr, 0, 2.0, 0.35, 0.002, 0.7, 3, 6500, 0.5);
                    break;
                case Dk.Clap:
                    o = Buf(sr, 0.3);
                    for (int i = 0; i < 3; i++) Noise(o, r, sr, 0.009 * i, 0.02, 0.6, 0.0005, 0.006, 3, 1300 * tune, 1.4);
                    Noise(o, r, sr, 0.027, 0.25, 0.55, 0.001, 0.06, 3, 1250 * tune, 1.2);
                    break;
                case Dk.Shaker:
                    o = Buf(sr, 0.12);
                    Noise(o, r, sr, 0, 0.1, 0.6, 0.014, 0.025, 2, 5200 * tune, 0.7);
                    break;
                case Dk.Tamb:
                    o = Buf(sr, 0.35);
                    Metal(o, r, sr, 1.9 * tune, 0.5, 0.12, 7400, 5000);
                    Noise(o, r, sr, 0, 0.3, 0.35, 0.001, 0.09, 3, 7000, 1.0);
                    break;
                case Dk.FrameLow:   // "doum": low skin
                    o = Buf(sr, 0.6);
                    Modal(o, r, sr, 0, 0.9, 2.5, new[] { 98 * tune, 156 * tune, 212 * tune, 260 * tune }, new[] { 1.0, 0.5, 0.3, 0.15 },
                        new[] { 0.38, 0.22, 0.14, 0.1 });
                    Noise(o, r, sr, 0, 0.05, 0.3, 0.001, 0.015, 1, 700, 0.7);
                    break;
                case Dk.FrameHigh:  // "tek": rim of the frame
                    o = Buf(sr, 0.2);
                    Modal(o, r, sr, 0, 0.6, 0.8, new[] { 520 * tune, 1130 * tune, 2290 * tune }, new[] { 1.0, 0.6, 0.35 }, new[] { 0.06, 0.04, 0.025 });
                    Noise(o, r, sr, 0, 0.04, 0.4, 0.0004, 0.008, 3, 2600, 1.0);
                    break;
                case Dk.BigDrum:    // huge hide drum
                    o = Buf(sr, 1.4);
                    Sweep(o, sr, 0, 78 * tune, 41 * tune, 0.07, 1.0, 0.004, 0.55);
                    Modal(o, r, sr, 0, 0.5, 4.0, new[] { 64 * tune, 101 * tune, 139 * tune, 171 * tune }, new[] { 1.0, 0.55, 0.3, 0.2 },
                        new[] { 0.7, 0.45, 0.3, 0.2 });
                    Noise(o, r, sr, 0, 0.12, 0.35, 0.003, 0.035, 1, 420, 0.7);
                    break;
                case Dk.LogDrum:    // hollow log
                    o = Buf(sr, 0.5);
                    Modal(o, r, sr, 0, 0.9, 1.5, new[] { 182 * tune, 398 * tune, 655 * tune }, new[] { 1.0, 0.55, 0.3 }, new[] { 0.22, 0.12, 0.07 });
                    Noise(o, r, sr, 0, 0.02, 0.3, 0.0004, 0.005, 3, 1400, 1.0);
                    break;
                case Dk.Bones:      // two bones clacked: a double click
                    o = Buf(sr, 0.12);
                    for (int i = 0; i < 2; i++)
                    {
                        double t0 = i * (0.011 + 0.004 * variant);
                        Modal(o, r, sr, t0, i == 0 ? 0.8 : 0.5, 0.2, new[] { 2150 * tune, 3460 * tune, 5020 * tune },
                            new[] { 1.0, 0.6, 0.3 }, new[] { 0.03, 0.02, 0.012 });
                        Noise(o, r, sr, t0, 0.01, 0.25, 0.0002, 0.002, 3, 4000, 1.0);
                    }
                    break;
                case Dk.BlockHi:
                    o = Buf(sr, 0.18);
                    Modal(o, r, sr, 0, 0.9, 0.3, new[] { 1180 * tune, 2950 * tune }, new[] { 1.0, 0.35 }, new[] { 0.07, 0.035 });
                    Noise(o, r, sr, 0, 0.01, 0.15, 0.0002, 0.002, 3, 3000, 1.0);
                    break;
                case Dk.BlockLo:
                    o = Buf(sr, 0.2);
                    Modal(o, r, sr, 0, 0.9, 0.35, new[] { 830 * tune, 2120 * tune }, new[] { 1.0, 0.35 }, new[] { 0.08, 0.04 });
                    Noise(o, r, sr, 0, 0.01, 0.15, 0.0002, 0.002, 3, 2400, 1.0);
                    break;
                case Dk.EKick:
                    o = Buf(sr, 0.45);
                    Sweep(o, sr, 0, 150 * tune, 47 * tune, 0.028, 1.0, 0.001, 0.26);
                    Noise(o, r, sr, 0, 0.006, 0.18, 0.0002, 0.002, 2, 3000, 0.7);
                    for (int i = 0; i < o.Length; i++) o[i] = AudioDsp.Sat(o[i] * 1.6f) * 0.8f;
                    break;
                case Dk.ESnare:
                    o = Buf(sr, 0.3);
                    Sweep(o, sr, 0, 230 * tune, 180 * tune, 0.015, 0.45, 0.0005, 0.045);
                    Noise(o, r, sr, 0, 0.25, 0.5, 0.0005, 0.07, 2, 2200, 0.8);
                    for (int i = 0; i < 3; i++) Noise(o, r, sr, 0.007 * i, 0.015, 0.35, 0.0003, 0.005, 3, 1500, 1.3);
                    break;
                case Dk.EHat:
                    o = Buf(sr, 0.08);
                    Noise(o, r, sr, 0, 0.07, 0.6, 0.0003, 0.016, 2, 8500, 0.8);
                    Metal(o, r, sr, 1.35 * tune, 0.25, 0.014, 9000, 7000);
                    break;
                case Dk.EHatO:
                    o = Buf(sr, 0.4);
                    Noise(o, r, sr, 0, 0.35, 0.5, 0.002, 0.11, 2, 8000, 0.8);
                    Metal(o, r, sr, 1.35 * tune, 0.25, 0.1, 9000, 7000);
                    break;
                case Dk.Glitch:     // computer hiccup: a few bit-crushed square chirps
                    {
                        o = Buf(sr, 0.16);
                        double t = 0;
                        int blips = 3 + variant;
                        for (int b = 0; b < blips; b++)
                        {
                            double f = 300 + 2400 * r.Next();
                            double dur = 0.008 + 0.014 * r.Next();
                            int s0 = (int)(t * sr), nn = (int)(dur * sr);
                            double ph = 0;
                            for (int i = 0; i < nn && s0 + i < o.Length; i++)
                            {
                                ph += f * (1 - 0.5 * i / nn) / sr;
                                if (ph >= 1) ph -= 1;
                                float env = Math.Min(1f, Math.Min(i, nn - i) / 24f);
                                o[s0 + i] += (ph < 0.5 ? 0.5f : -0.5f) * env;
                            }
                            t += dur + 0.004 * r.Next();
                        }
                        float held = 0;
                        for (int i = 0; i < o.Length; i++)
                        {
                            if (i % 4 == 0) held = (float)Math.Round(o[i] * 6) / 6;
                            o[i] = held;
                        }
                        var lp = Biquad.LowPass(sr, 6000, 0.7);
                        lp.Process(o);
                        break;
                    }
                default: throw new ArgumentOutOfRangeException(nameof(k));
            }
            float p = AudioDsp.Peak(o);
            if (p > 0) AudioDsp.Scale(o, 0.9f / p);
            AudioDsp.FadeEdges(o, 0, Math.Min(o.Length, sr / 200));
            return o;
        }

        private static float[] Buf(int sr, double sec) => new float[Math.Max(16, (int)(sec * sr))];

        /// <summary>Sine with an exponential pitch drop (kick/tom body).</summary>
        private static void Sweep(float[] o, int sr, double t0, double fStart, double fEnd, double fTau, double amp, double att, double decay)
        {
            int s = (int)(t0 * sr);
            double ph = 0.25, e = amp;
            double em = Math.Exp(-1.0 / (decay * sr));
            int an = Math.Max(1, (int)(att * sr));
            for (int i = 0; s + i < o.Length; i++)
            {
                double t = (double)i / sr;
                double f = fEnd + (fStart - fEnd) * Math.Exp(-t / fTau);
                ph += f / sr;
                if (ph >= 1) ph -= 1;
                double a = i < an ? (double)i / an : 1;
                o[s + i] += (float)(AudioDsp.SinW(ph) * e * a);
                e *= em;
            }
        }

        /// <summary>Filtered noise: mode 1 LP, 2 HP, 3 BP.</summary>
        private static void Noise(float[] o, AudioRng r, int sr, double t0, double dur, double amp, double att, double decay, int mode, double fc, double q)
        {
            int s = (int)(t0 * sr), n = Math.Min(o.Length - s, (int)(dur * sr));
            var f = new Svf();
            f.Set(sr, Math.Min(fc, sr * 0.45), q);
            int an = Math.Max(1, (int)(att * sr));
            double e = amp, em = Math.Exp(-1.0 / (decay * sr));
            int fade = Math.Min(n / 2, sr / 500);
            for (int i = 0; i < n; i++)
            {
                f.Tick(r.Bip());
                float x = mode == 1 ? f.Low : (mode == 2 ? f.High : f.Band);
                double a = i < an ? (double)i / an : 1;
                if (i > n - fade) a *= (double)(n - i) / fade;
                o[s + i] += (float)(x * e * a);
                e *= em;
            }
        }

        /// <summary>Resonator bank excited by a short noise burst.</summary>
        private static void Modal(float[] o, AudioRng r, int sr, double t0, double amp, double excMs, double[] f, double[] a, double[] t60)
        {
            int s = (int)(t0 * sr);
            int en = Math.Max(1, (int)(excMs * 0.001 * sr));
            var ex = new float[en];
            if (en == 1) ex[0] = 1;
            else for (int i = 0; i < en; i++) ex[i] = r.Bip() * (float)(Math.Sin(Math.PI * (i + 0.5) / en) * 2.5 / Math.Sqrt(en));
            for (int k = 0; k < f.Length; k++)
            {
                if (f[k] > sr * 0.45) continue;
                double rr = Math.Pow(10.0, -3.0 / (t60[k] * sr));
                double w = AudioDsp.Tau * f[k] / sr;
                float c1 = (float)(2 * rr * Math.Cos(w)), c2 = (float)(-rr * rr), g = (float)(a[k] * amp * Math.Sin(w));
                float y1 = 0, y2 = 0;
                int n = Math.Min(o.Length - s, (int)(t60[k] * sr * 1.2) + en);
                for (int i = 0; i < n; i++)
                {
                    float y = c1 * y1 + c2 * y2;
                    if (i < en) y += ex[i] * g;
                    y2 = y1; y1 = y;
                    o[s + i] += y;
                }
            }
        }

        /// <summary>Six inharmonic band-limited squares through band- and high-pass: cymbal/hat metal.</summary>
        private static void Metal(float[] o, AudioRng r, int sr, double scale, double amp, double decay, double bp, double hp)
        {
            double[] fr = { 205.3, 304.4, 369.6, 522.7, 540.0, 800.0 };
            var ph = new double[6];
            for (int k = 0; k < 6; k++) ph[k] = r.Next();
            var b = Biquad.BandPass(sr, Math.Min(bp, sr * 0.44), 0.9);
            var h = Biquad.HighPass(sr, Math.Min(hp, sr * 0.42), 0.7);
            double e = amp, em = Math.Exp(-1.0 / (decay * sr));
            int an = Math.Max(1, sr / 2000);
            for (int i = 0; i < o.Length; i++)
            {
                float x = 0;
                for (int k = 0; k < 6; k++)
                {
                    double d = fr[k] * scale * 1.7 / sr;
                    double p = ph[k] + d;
                    if (p >= 1) p -= 1;
                    ph[k] = p;
                    x += AudioDsp.Pulse(p, d, 0.5);
                }
                float y = h.Tick(b.Tick(x * 0.4f));
                double a = i < an ? (double)i / an : 1;
                o[i] += (float)(y * e * a);
                e *= em;
            }
        }
    }
}
