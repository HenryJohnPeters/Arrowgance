using System;

namespace ArrowDynamics.Core
{
    /// <summary>
    /// Engine-independent 2D vector. The Core assembly never references UnityEngine so that
    /// gameplay rules, content and tooling can be compiled and tested outside the editor.
    /// </summary>
    [Serializable]
    public struct V2 : IEquatable<V2>
    {
        public float x;
        public float y;

        public V2(float x, float y) { this.x = x; this.y = y; }

        public static readonly V2 Zero = new V2(0f, 0f);
        public static readonly V2 One = new V2(1f, 1f);
        public static readonly V2 Up = new V2(0f, 1f);
        public static readonly V2 Right = new V2(1f, 0f);

        public float Length => (float)Math.Sqrt(x * x + y * y);
        public float SqrLength => x * x + y * y;

        public V2 Normalized
        {
            get
            {
                float l = Length;
                return l > 1e-6f ? new V2(x / l, y / l) : Zero;
            }
        }

        /// <summary>Counter-clockwise perpendicular.</summary>
        public V2 Perp => new V2(-y, x);

        /// <summary>Heading in degrees, 0 = +x, counter-clockwise positive.</summary>
        public float AngleDeg => (float)(Math.Atan2(y, x) * (180.0 / Math.PI));

        public static V2 FromAngle(float degrees, float length = 1f)
        {
            double r = degrees * (Math.PI / 180.0);
            return new V2((float)Math.Cos(r) * length, (float)Math.Sin(r) * length);
        }

        public V2 Rotated(float degrees)
        {
            double r = degrees * (Math.PI / 180.0);
            float c = (float)Math.Cos(r), s = (float)Math.Sin(r);
            return new V2(x * c - y * s, x * s + y * c);
        }

        public static float Dot(V2 a, V2 b) => a.x * b.x + a.y * b.y;
        public static float Cross(V2 a, V2 b) => a.x * b.y - a.y * b.x;
        public static float Distance(V2 a, V2 b) => (a - b).Length;
        public static V2 Lerp(V2 a, V2 b, float t) => new V2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);

        /// <summary>Reflects <paramref name="v"/> about a surface with the given unit normal.</summary>
        public static V2 Reflect(V2 v, V2 normal) => v - normal * (2f * Dot(v, normal));

        public static V2 operator +(V2 a, V2 b) => new V2(a.x + b.x, a.y + b.y);
        public static V2 operator -(V2 a, V2 b) => new V2(a.x - b.x, a.y - b.y);
        public static V2 operator -(V2 a) => new V2(-a.x, -a.y);
        public static V2 operator *(V2 a, float k) => new V2(a.x * k, a.y * k);
        public static V2 operator *(float k, V2 a) => new V2(a.x * k, a.y * k);
        public static V2 operator /(V2 a, float k) => new V2(a.x / k, a.y / k);
        public static bool operator ==(V2 a, V2 b) => a.x == b.x && a.y == b.y;
        public static bool operator !=(V2 a, V2 b) => !(a == b);

        public bool Equals(V2 other) => this == other;
        public override bool Equals(object obj) => obj is V2 o && this == o;
        public override int GetHashCode() => x.GetHashCode() * 397 ^ y.GetHashCode();
        public override string ToString() => "(" + x.ToString("0.##") + ", " + y.ToString("0.##") + ")";
    }

    public static class MathX
    {
        public const float Deg2Rad = (float)(Math.PI / 180.0);
        public const float Rad2Deg = (float)(180.0 / Math.PI);

        public static float Clamp(float v, float lo, float hi) => v < lo ? lo : (v > hi ? hi : v);
        public static float Clamp01(float v) => v < 0f ? 0f : (v > 1f ? 1f : v);
        public static int Clamp(int v, int lo, int hi) => v < lo ? lo : (v > hi ? hi : v);
        public static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t);
        public static float InverseLerp(float a, float b, float v) => Math.Abs(b - a) < 1e-6f ? 0f : Clamp01((v - a) / (b - a));
        public static float Abs(float v) => v < 0f ? -v : v;
        public static float Sign(float v) => v < 0f ? -1f : 1f;
        public static float Min(float a, float b) => a < b ? a : b;
        public static float Max(float a, float b) => a > b ? a : b;
        public static float Sqrt(float v) => (float)Math.Sqrt(v);
        public static float Sin(float rad) => (float)Math.Sin(rad);
        public static float Cos(float rad) => (float)Math.Cos(rad);

        /// <summary>Shortest signed difference from angle a to angle b, in degrees (-180, 180].</summary>
        public static float DeltaAngle(float a, float b)
        {
            float d = (b - a) % 360f;
            if (d > 180f) d -= 360f;
            if (d <= -180f) d += 360f;
            return d;
        }

        public static float MoveTowards(float current, float target, float maxDelta)
        {
            if (Math.Abs(target - current) <= maxDelta) return target;
            return current + Math.Sign(target - current) * maxDelta;
        }

        /// <summary>Hermite smoothstep on a clamped 0..1 input.</summary>
        public static float Smooth(float t)
        {
            t = Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        /// <summary>Frame-rate independent exponential approach factor.</summary>
        public static float Damp(float rate, float dt) => 1f - (float)Math.Exp(-rate * dt);
    }

    /// <summary>
    /// Small deterministic PRNG (xorshift32). Deterministic seeding keeps daily challenges identical
    /// across devices and keeps procedural audio/art reproducible between sessions.
    /// </summary>
    public sealed class Rng
    {
        private uint _s;

        public Rng(int seed) { _s = (uint)seed; if (_s == 0) _s = 0x9E3779B9u; Next(); Next(); }

        public static int HashSeed(string text)
        {
            unchecked
            {
                uint h = 2166136261u;
                for (int i = 0; i < text.Length; i++) { h ^= text[i]; h *= 16777619u; }
                return (int)h;
            }
        }

        public uint Next()
        {
            _s ^= _s << 13; _s ^= _s >> 17; _s ^= _s << 5;
            return _s;
        }

        /// <summary>Uniform in [0, 1).</summary>
        public float Value => (Next() & 0xFFFFFF) / 16777216f;

        public float Range(float lo, float hi) => lo + (hi - lo) * Value;

        /// <summary>Uniform integer in [lo, hiExclusive).</summary>
        public int Range(int lo, int hiExclusive) => hiExclusive <= lo ? lo : lo + (int)(Next() % (uint)(hiExclusive - lo));

        public bool Chance(float p) => Value < p;
        public T Pick<T>(T[] items) => items[Range(0, items.Length)];
    }
}
