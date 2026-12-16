using System;

namespace ArrowDynamics.Core
{
    /// <summary>Tiny deterministic PRNG for audio synthesis (xorshift32). One instance per rendered sound: never shared between threads.</summary>
    internal sealed class AudioRng
    {
        private uint _s;

        public AudioRng(uint seed)
        {
            unchecked { _s = seed * 2654435761u + 0x9E3779B9u; }
            if (_s == 0) _s = 0x1234567u;
            NextU(); NextU(); NextU();
        }

        public uint NextU()
        {
            _s ^= _s << 13; _s ^= _s >> 17; _s ^= _s << 5;
            return _s;
        }

        /// <summary>Uniform in [0,1).</summary>
        public float Next() => (NextU() >> 8) * (1f / 16777216f);

        /// <summary>Uniform in [-1,1).</summary>
        public float Bip() => (NextU() >> 8) * (2f / 16777216f) - 1f;

        public double Range(double a, double b) => a + (b - a) * Next();

        public int Int(int n) => n <= 1 ? 0 : (int)(NextU() % (uint)n);
    }

    /// <summary>Shared DSP primitives for the runtime synthesiser. Stateless apart from an immutable sine table.</summary>
    internal static class AudioDsp
    {
        public const double Tau = 6.283185307179586;
        private const int SinSize = 4096;
        private static readonly float[] SinTab = BuildSin();

        private static float[] BuildSin()
        {
            var t = new float[SinSize + 2];
            for (int i = 0; i < t.Length; i++) t[i] = (float)Math.Sin(Tau * i / SinSize);
            return t;
        }

        /// <summary>sin(2*pi*ph) for ph already wrapped into [0,1).</summary>
        public static float SinW(double ph)
        {
            double x = ph * SinSize;
            int i = (int)x;
            float f = (float)(x - i);
            float a = SinTab[i];
            return a + (SinTab[i + 1] - a) * f;
        }

        /// <summary>sin(2*pi*cycles) for any phase measured in cycles.</summary>
        public static float Sin(double cycles)
        {
            cycles -= Math.Floor(cycles);
            return SinW(cycles);
        }

        public static double MidiHz(double midi) => 440.0 * Math.Pow(2.0, (midi - 69.0) / 12.0);

        /// <summary>PolyBLEP residual for a discontinuity at phase 0; t in [0,1), dt = phase increment.</summary>
        public static float PolyBlep(double t, double dt)
        {
            if (t < dt) { t /= dt; return (float)(t + t - t * t - 1.0); }
            if (t > 1.0 - dt) { t = (t - 1.0) / dt; return (float)(t * t + t + t + 1.0); }
            return 0f;
        }

        /// <summary>Band-limited sawtooth sample (-1..1) at wrapped phase t.</summary>
        public static float Saw(double t, double dt) => (float)(2.0 * t - 1.0) - PolyBlep(t, dt);

        /// <summary>Band-limited pulse with the given width, zero mean.</summary>
        public static float Pulse(double t, double dt, double width)
        {
            double t2 = t + width;
            if (t2 >= 1.0) t2 -= 1.0;
            return (Saw(t, dt) - Saw(t2, dt)) * 0.5f;
        }

        public static float Tri(double t) => (float)(t < 0.5 ? 4.0 * t - 1.0 : 3.0 - 4.0 * t);

        /// <summary>Cheap tanh-like saturator, exactly bounded to -1..1.</summary>
        public static float Sat(float x)
        {
            if (x > 3f) return 1f;
            if (x < -3f) return -1f;
            float x2 = x * x;
            return x * (27f + x2) / (27f + 9f * x2);
        }

        /// <summary>Soft limiter: linear below the knee, then a tanh shoulder that never exceeds <paramref name="ceiling"/>.</summary>
        public static float SoftLimit(float x, float knee, float ceiling)
        {
            float a = x < 0 ? -x : x;
            if (a <= knee) return x;
            float span = ceiling - knee;
            float y = knee + span * (float)Math.Tanh((a - knee) / span);
            return x < 0 ? -y : y;
        }

        public static double Clamp(double v, double lo, double hi) => v < lo ? lo : (v > hi ? hi : v);

        public static double Smooth01(double x)
        {
            if (x <= 0) return 0;
            if (x >= 1) return 1;
            return x * x * (3 - 2 * x);
        }

        /// <summary>Raised-cosine fades at both ends of a buffer (in place).</summary>
        public static void FadeEdges(float[] o, int fadeIn, int fadeOut)
        {
            int n = o.Length;
            if (fadeIn > n) fadeIn = n;
            if (fadeOut > n) fadeOut = n;
            for (int i = 0; i < fadeIn; i++) o[i] *= (float)(0.5 - 0.5 * Math.Cos(Math.PI * i / fadeIn));
            for (int i = 0; i < fadeOut; i++) o[n - 1 - i] *= (float)(0.5 - 0.5 * Math.Cos(Math.PI * i / fadeOut));
        }

        public static float Peak(float[] o)
        {
            float p = 0;
            for (int i = 0; i < o.Length; i++) { float a = o[i] < 0 ? -o[i] : o[i]; if (a > p) p = a; }
            return p;
        }

        public static void Scale(float[] o, float g)
        {
            for (int i = 0; i < o.Length; i++) o[i] *= g;
        }

        /// <summary>
        /// Re-times a note so its pitch bends: positive <paramref name="startSemis"/> starts sharp, negative flat, gliding to true pitch
        /// over <paramref name="glideSec"/>; <paramref name="endSemis"/> then drifts the pitch away again over the rest of the note.
        /// </summary>
        public static float[] Bend(float[] src, int sr, double startSemis, double glideSec, double endSemis, double endStartSec)
        {
            int n = src.Length;
            var o = new float[n + (int)(sr * 0.05)];
            double pos = 0;
            int glideN = Math.Max(1, (int)(glideSec * sr));
            int endStart = (int)(endStartSec * sr);
            double endSpan = Math.Max(1, n - endStart);
            int i = 0;
            for (; i < o.Length; i++)
            {
                int ip = (int)pos;
                if (ip >= n - 2) break;
                float f = (float)(pos - ip);
                float y0 = ip > 0 ? src[ip - 1] : 0f, y1 = src[ip], y2 = src[ip + 1], y3 = src[ip + 2];
                float c1 = 0.5f * (y2 - y0);
                float c2 = y0 - 2.5f * y1 + 2f * y2 - 0.5f * y3;
                float c3 = 0.5f * (y3 - y0) + 1.5f * (y1 - y2);
                o[i] = ((c3 * f + c2) * f + c1) * f + y1;
                double semis = 0;
                if (i < glideN) { double u = 1.0 - (double)i / glideN; semis += startSemis * u * u; }
                if (endSemis != 0 && pos > endStart) { double u = (pos - endStart) / endSpan; semis += endSemis * u * u; }
                pos += semis == 0 ? 1.0 : Math.Pow(2.0, semis / 12.0);
            }
            if (i < o.Length) Array.Resize(ref o, Math.Max(i, 1));
            FadeEdges(o, 0, Math.Min(o.Length, sr / 200));
            return o;
        }
    }

    /// <summary>RBJ biquad, transposed direct form II.</summary>
    internal sealed class Biquad
    {
        private float _b0 = 1, _b1, _b2, _a1, _a2, _z1, _z2;

        public static Biquad LowPass(double sr, double fc, double q) { var b = new Biquad(); b.SetLowPass(sr, fc, q); return b; }
        public static Biquad HighPass(double sr, double fc, double q) { var b = new Biquad(); b.SetHighPass(sr, fc, q); return b; }
        public static Biquad BandPass(double sr, double fc, double q) { var b = new Biquad(); b.SetBandPass(sr, fc, q); return b; }
        public static Biquad Peak(double sr, double fc, double q, double db) { var b = new Biquad(); b.SetPeak(sr, fc, q, db); return b; }
        public static Biquad HighShelf(double sr, double fc, double db) { var b = new Biquad(); b.SetHighShelf(sr, fc, db); return b; }
        public static Biquad LowShelf(double sr, double fc, double db) { var b = new Biquad(); b.SetLowShelf(sr, fc, db); return b; }

        private static double W(double sr, double fc) => AudioDsp.Tau * AudioDsp.Clamp(fc, 5, sr * 0.47) / sr;

        private void Set(double b0, double b1, double b2, double a0, double a1, double a2)
        {
            double inv = 1.0 / a0;
            _b0 = (float)(b0 * inv); _b1 = (float)(b1 * inv); _b2 = (float)(b2 * inv);
            _a1 = (float)(a1 * inv); _a2 = (float)(a2 * inv);
        }

        public void SetLowPass(double sr, double fc, double q)
        {
            double w = W(sr, fc), c = Math.Cos(w), al = Math.Sin(w) / (2 * q);
            Set((1 - c) / 2, 1 - c, (1 - c) / 2, 1 + al, -2 * c, 1 - al);
        }

        public void SetHighPass(double sr, double fc, double q)
        {
            double w = W(sr, fc), c = Math.Cos(w), al = Math.Sin(w) / (2 * q);
            Set((1 + c) / 2, -(1 + c), (1 + c) / 2, 1 + al, -2 * c, 1 - al);
        }

        /// <summary>Constant 0 dB peak gain band-pass.</summary>
        public void SetBandPass(double sr, double fc, double q)
        {
            double w = W(sr, fc), c = Math.Cos(w), al = Math.Sin(w) / (2 * q);
            Set(al, 0, -al, 1 + al, -2 * c, 1 - al);
        }

        public void SetPeak(double sr, double fc, double q, double db)
        {
            double w = W(sr, fc), c = Math.Cos(w), al = Math.Sin(w) / (2 * q), a = Math.Pow(10, db / 40);
            Set(1 + al * a, -2 * c, 1 - al * a, 1 + al / a, -2 * c, 1 - al / a);
        }

        public void SetHighShelf(double sr, double fc, double db)
        {
            double w = W(sr, fc), c = Math.Cos(w), a = Math.Pow(10, db / 40);
            double al = Math.Sin(w) / 2 * Math.Sqrt(2), sq = 2 * Math.Sqrt(a) * al;
            Set(a * ((a + 1) + (a - 1) * c + sq), -2 * a * ((a - 1) + (a + 1) * c), a * ((a + 1) + (a - 1) * c - sq),
                (a + 1) - (a - 1) * c + sq, 2 * ((a - 1) - (a + 1) * c), (a + 1) - (a - 1) * c - sq);
        }

        public void SetLowShelf(double sr, double fc, double db)
        {
            double w = W(sr, fc), c = Math.Cos(w), a = Math.Pow(10, db / 40);
            double al = Math.Sin(w) / 2 * Math.Sqrt(2), sq = 2 * Math.Sqrt(a) * al;
            Set(a * ((a + 1) - (a - 1) * c + sq), 2 * a * ((a - 1) - (a + 1) * c), a * ((a + 1) - (a - 1) * c - sq),
                (a + 1) + (a - 1) * c + sq, -2 * ((a - 1) + (a + 1) * c), (a + 1) + (a - 1) * c - sq);
        }

        public float Tick(float x)
        {
            float y = _b0 * x + _z1;
            _z1 = _b1 * x - _a1 * y + _z2;
            _z2 = _b2 * x - _a2 * y;
            return y;
        }

        public void Reset() { _z1 = 0; _z2 = 0; }

        public void Process(float[] o)
        {
            for (int i = 0; i < o.Length; i++) o[i] = Tick(o[i]);
        }
    }

    /// <summary>Trapezoidal state-variable filter (Simper). Stable under fast cutoff modulation.</summary>
    internal sealed class Svf
    {
        private float _a1, _a2, _a3, _k, _ic1, _ic2;
        public float Low, Band, High;

        public void Set(double sr, double fc, double q)
        {
            double g = Math.Tan(Math.PI * AudioDsp.Clamp(fc, 10, sr * 0.46) / sr);
            double k = 1.0 / q;
            double a1 = 1.0 / (1.0 + g * (g + k));
            _k = (float)k; _a1 = (float)a1; _a2 = (float)(g * a1); _a3 = (float)(g * g * a1);
        }

        public void Tick(float x)
        {
            float v3 = x - _ic2;
            float v1 = _a1 * _ic1 + _a2 * v3;
            float v2 = _ic2 + _a2 * _ic1 + _a3 * v3;
            _ic1 = 2f * v1 - _ic1;
            _ic2 = 2f * v2 - _ic2;
            Low = v2;
            Band = v1 * _k;      // unity gain at the centre frequency
            High = x - _k * v1 - v2;
        }

        public float LP(float x) { Tick(x); return Low; }
        public float BP(float x) { Tick(x); return Band; }
        public float HP(float x) { Tick(x); return High; }
    }
}
