using System;
using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    public enum FxType
    {
        Impact, Shatter, Explosion, Puff, Sparks, Smoke, Splash, FireBurst, FrostBurst, Zap, Ring, Flash,
        Dust, RopeFray, Pickup, Embers, Stars, Leaves
    }

    /// <summary>One cosmetic effect request. Everything visual goes through this so replays can re-issue it.</summary>
    public struct FxEvent
    {
        public FxType type;
        public Vector2 pos;
        public Vector2 dir;
        public float size;
        public Color colour;
        public Mat mat;
        /// <summary>Game time at which it was issued (filled in by the system).</summary>
        public float time;
    }

    /// <summary>
    /// Pooled visual effects: one shared particle system per texture (bursts are emitted into it
    /// rather than spawning objects), plus small pools of flash, ring and lightning sprites.
    /// </summary>
    public sealed class FxSystem : MonoBehaviour
    {
        private enum P { Dot, Spark, Smoke, Splinter, Shard, Chunk, Ember, Star, Leaf, Feather, Count }

        private ParticleSystem[] _ps;
        private Pool<SpriteRenderer> _flashes, _rings;
        private Pool<LineRenderer> _bolts;
        private readonly List<Timed> _timed = new List<Timed>();
        private readonly System.Random _rng = new System.Random(7);

        private struct Timed { public Component c; public float born, life; public float size; public Color colour; public int kind; }

        /// <summary>Replay recorder hook: receives every effect as it is issued.</summary>
        public Action<FxEvent> Recorder;
        /// <summary>When true (during replay playback) effects are not forwarded to the recorder.</summary>
        public bool Replaying;

        private void Awake()
        {
            _ps = new ParticleSystem[(int)P.Count];
            Make(P.Dot, "dot", 64, 64, 0.5f, 0f, false, 500);
            Make(P.Spark, "spark", 64, 16, 1.2f, 0f, true, 400, stretch: true);
            Make(P.Smoke, "smoke", 128, 128, -0.12f, 1.2f, false, 300, grow: true);
            Make(P.Splinter, "splinter", 48, 16, 1.4f, 0.2f, false, 300);
            Make(P.Shard, "shard", 40, 40, 1.4f, 0.1f, false, 300);
            Make(P.Chunk, "chunk", 40, 40, 1.6f, 0.1f, false, 300);
            Make(P.Ember, "ember", 24, 24, -0.25f, 0.6f, true, 400);
            Make(P.Star, "star", 64, 64, 0.2f, 1.5f, false, 200);
            Make(P.Leaf, "leaf", 32, 32, 0.25f, 1.6f, false, 200);
            Make(P.Feather, "feather", 48, 20, 0.2f, 1.8f, false, 120);

            _flashes = new Pool<SpriteRenderer>(() => MakeSprite("flash", "glow", 256, true), transform, 6);
            _rings = new Pool<SpriteRenderer>(() => MakeSprite("ring", "ring", 256, true), transform, 4);
            _bolts = new Pool<LineRenderer>(MakeBolt, transform, 4);
        }

        private void Make(P id, string tex, int w, int h, float gravity, float damping, bool additive, int max, bool stretch = false, bool grow = false)
        {
            var go = transform.Child("ps_" + tex);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = max;
            main.gravityModifier = gravity;
            main.startLifetime = 1f;
            main.startSpeed = 0f;
            main.scalingMode = ParticleSystemScalingMode.Local;
            var em = ps.emission; em.enabled = false;
            var sh = ps.shape; sh.enabled = false;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.55f), new GradientAlphaKey(0f, 1f) });
            col.color = new ParticleSystem.MinMaxGradient(g);

            if (grow)
            {
                var sol = ps.sizeOverLifetime;
                sol.enabled = true;
                sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.45f), new Keyframe(1f, 1.6f)));
            }
            if (damping > 0f)
            {
                var lim = ps.limitVelocityOverLifetime;
                lim.enabled = true;
                lim.dampen = Mathf.Clamp01(damping * 0.08f);
                lim.limit = 0.5f;
            }

            var r = go.GetComponent<ParticleSystemRenderer>();
            var mat = new Material(additive ? SpriteBank.AdditiveMaterial : SpriteBank.SpriteMaterial) { mainTexture = SpriteBank.Tex("Fx/" + tex, w, h) };
            r.sharedMaterial = mat;
            r.sortingOrder = Sort.Fx;
            if (stretch)
            {
                r.renderMode = ParticleSystemRenderMode.Stretch;
                r.velocityScale = 0.03f;
                r.lengthScale = 1.2f;
            }
            ps.Play();
            _ps[(int)id] = ps;
        }

        private SpriteRenderer MakeSprite(string name, string tex, int size, bool additive)
        {
            var sr = new GameObject(name).AddComponent<SpriteRenderer>();
            sr.sprite = SpriteBank.Get("Fx/" + tex, 0.5f, 0.5f, SpriteBank.PPU, size, size);
            sr.sharedMaterial = additive ? SpriteBank.AdditiveMaterial : SpriteBank.SpriteMaterial;
            sr.sortingOrder = Sort.Overlay + 10;
            return sr;
        }

        private Material _boltMat;

        private LineRenderer MakeBolt()
        {
            var lr = new GameObject("bolt").AddComponent<LineRenderer>();
            if (_boltMat == null) _boltMat = new Material(SpriteBank.AdditiveMaterial) { mainTexture = SpriteBank.Tex("Fx/bolt", 128, 32), name = "bolt" };
            lr.sharedMaterial = _boltMat;
            lr.useWorldSpace = true;
            lr.numCapVertices = 2;
            lr.sortingOrder = Sort.Overlay + 12;
            lr.textureMode = LineTextureMode.Stretch;
            return lr;
        }

        private float R(float lo, float hi) => lo + (hi - lo) * (float)_rng.NextDouble();

        private void Burst(P id, Vector2 pos, int count, Color colour, float speedMin, float speedMax, float sizeMin, float sizeMax, float lifeMin, float lifeMax, Vector2 bias, float spreadDeg = 180f, float spin = 0f)
        {
            count = Mathf.Max(1, Mathf.RoundToInt(count * Quality.Particles));
            var ps = _ps[(int)id];
            float baseAngle = bias.sqrMagnitude > 0.0001f ? U.Angle(bias) : 90f;
            var ep = new ParticleSystem.EmitParams();
            for (int i = 0; i < count; i++)
            {
                float a = baseAngle + R(-spreadDeg, spreadDeg);
                ep.position = new Vector3(pos.x + R(-0.08f, 0.08f), pos.y + R(-0.08f, 0.08f), 0f);
                ep.velocity = U.Dir(a) * R(speedMin, speedMax);
                ep.startSize = R(sizeMin, sizeMax);
                ep.startLifetime = R(lifeMin, lifeMax);
                ep.startColor = colour;
                ep.rotation = R(0f, 360f);
                ep.angularVelocity = spin > 0f ? R(-spin, spin) : 0f;
                ps.Emit(ep, 1);
            }
        }

        // ------------------------------------------------------------------ public API
        public void Play(FxType type, Vector2 pos, float size = 1f, Vector2 dir = default, Color? colour = null, Mat mat = Mat.Wood)
        {
            Emit(new FxEvent { type = type, pos = pos, size = size, dir = dir, colour = colour ?? Color.white, mat = mat });
        }

        public void Emit(FxEvent e)
        {
            e.time = Time.time;
            if (!Replaying) Recorder?.Invoke(e);
            switch (e.type)
            {
                case FxType.Impact: DoImpact(e); break;
                case FxType.Shatter: DoShatter(e); break;
                case FxType.Explosion: DoExplosion(e); break;
                case FxType.Puff:
                    Burst(P.Smoke, e.pos, 7, new Color(1f, 1f, 1f, 0.85f), 0.6f, 2.2f, 0.5f, 1.1f, 0.4f, 0.8f, Vector2.up);
                    Burst(P.Star, e.pos + Vector2.up * 0.6f, 5, new Color(1f, 0.9f, 0.4f), 2f, 4.5f, 0.18f, 0.34f, 0.5f, 0.9f, Vector2.up, 110f, 240f);
                    break;
                case FxType.Sparks: Burst(P.Spark, e.pos, Mathf.RoundToInt(10 * e.size), e.colour, 4f, 12f, 0.1f, 0.22f, 0.18f, 0.45f, e.dir, 70f); break;
                case FxType.Smoke: Burst(P.Smoke, e.pos, Mathf.RoundToInt(4 * e.size), e.colour.WithA(0.6f), 0.3f, 1.2f, 0.7f * e.size, 1.5f * e.size, 0.8f, 1.8f, Vector2.up, 50f); break;
                case FxType.Splash:
                    Burst(P.Dot, e.pos, Mathf.RoundToInt(16 * e.size), new Color(0.75f, 0.9f, 1f, 0.9f), 3f, 8f * e.size, 0.08f, 0.2f, 0.4f, 0.9f, Vector2.up, 55f);
                    Ring(e.pos, 1.5f * e.size, new Color(0.8f, 0.95f, 1f, 0.5f), 0.4f);
                    break;
                case FxType.FireBurst:
                    Burst(P.Ember, e.pos, Mathf.RoundToInt(12 * e.size), new Color(1f, 0.6f, 0.2f), 1f, 4f, 0.08f, 0.2f, 0.5f, 1.3f, Vector2.up, 120f);
                    Flash(e.pos, 2.2f * e.size, new Color(1f, 0.55f, 0.15f, 0.7f), 0.3f);
                    break;
                case FxType.FrostBurst:
                    Burst(P.Shard, e.pos, Mathf.RoundToInt(14 * e.size), new Color(0.75f, 0.93f, 1f), 2f, 7f, 0.1f, 0.26f, 0.5f, 1.1f, Vector2.up, 180f, 300f);
                    Burst(P.Smoke, e.pos, 6, new Color(0.8f, 0.95f, 1f, 0.5f), 0.3f, 1.6f, 0.8f, 1.6f, 0.7f, 1.4f, Vector2.up);
                    Flash(e.pos, 3f * e.size, new Color(0.6f, 0.9f, 1f, 0.6f), 0.35f);
                    break;
                case FxType.Zap: Bolt(e.pos, e.pos + e.dir, e.colour); Burst(P.Spark, e.pos + e.dir, 6, e.colour, 3f, 9f, 0.08f, 0.18f, 0.12f, 0.3f, Vector2.up); break;
                case FxType.Ring: Ring(e.pos, e.size, e.colour, 0.45f); break;
                case FxType.Flash: Flash(e.pos, e.size, e.colour, 0.25f); break;
                case FxType.Dust: Burst(P.Smoke, e.pos, Mathf.RoundToInt(5 * e.size), new Color(0.75f, 0.68f, 0.56f, 0.55f), 0.4f, 2f, 0.4f, 1f, 0.5f, 1.1f, Vector2.up, 85f); break;
                case FxType.RopeFray: Burst(P.Splinter, e.pos, 6, new Color(0.85f, 0.72f, 0.45f), 1f, 4f, 0.1f, 0.2f, 0.3f, 0.7f, Vector2.up, 180f, 500f); break;
                case FxType.Pickup:
                    Burst(P.Star, e.pos, 7, e.colour, 2f, 5f, 0.14f, 0.3f, 0.35f, 0.7f, Vector2.up, 180f, 300f);
                    Flash(e.pos, 2f, e.colour.WithA(0.7f), 0.3f);
                    break;
                case FxType.Embers: Burst(P.Ember, e.pos, Mathf.RoundToInt(3 * e.size), e.colour, 0.3f, 1.5f, 0.06f, 0.14f, 0.6f, 1.6f, Vector2.up, 40f); break;
                case FxType.Stars: Burst(P.Star, e.pos, Mathf.RoundToInt(8 * e.size), e.colour, 2f, 6f, 0.16f, 0.36f, 0.5f, 1f, Vector2.up, 180f, 300f); break;
                case FxType.Leaves: Burst(P.Leaf, e.pos, Mathf.RoundToInt(6 * e.size), e.colour, 0.6f, 2.6f, 0.14f, 0.26f, 0.9f, 1.8f, Vector2.up, 180f, 200f); break;
            }
        }

        private void DoImpact(FxEvent e)
        {
            Vector2 n = e.dir.sqrMagnitude > 0.001f ? e.dir.normalized : Vector2.up;
            switch (e.mat)
            {
                case Mat.Wood: Burst(P.Splinter, e.pos, 6, new Color(0.78f, 0.6f, 0.36f), 2f, 6f, 0.1f, 0.24f, 0.3f, 0.7f, n, 60f, 600f); break;
                case Mat.Stone: Burst(P.Chunk, e.pos, 5, new Color(0.7f, 0.68f, 0.64f), 2f, 6f, 0.08f, 0.18f, 0.3f, 0.6f, n, 60f, 500f); Burst(P.Spark, e.pos, 4, new Color(1f, 0.9f, 0.6f), 4f, 10f, 0.08f, 0.16f, 0.1f, 0.25f, n, 50f); break;
                case Mat.Metal: case Mat.Crystal: Burst(P.Spark, e.pos, 12, new Color(1f, 0.92f, 0.6f), 5f, 14f, 0.08f, 0.2f, 0.12f, 0.35f, n, 55f); Flash(e.pos, 1.2f, new Color(1f, 0.95f, 0.7f, 0.6f), 0.12f); break;
                case Mat.Dirt: Burst(P.Smoke, e.pos, 4, new Color(0.6f, 0.5f, 0.38f, 0.6f), 0.5f, 2f, 0.3f, 0.7f, 0.4f, 0.8f, n, 60f); Burst(P.Chunk, e.pos, 4, new Color(0.45f, 0.36f, 0.26f), 1.5f, 4f, 0.06f, 0.14f, 0.3f, 0.6f, n, 60f, 400f); break;
                case Mat.Flesh: Burst(P.Star, e.pos, 4, new Color(1f, 0.95f, 0.6f), 2f, 5f, 0.16f, 0.3f, 0.3f, 0.6f, n, 80f, 300f); break;
                case Mat.Cloth: Burst(P.Feather, e.pos, 5, new Color(0.9f, 0.86f, 0.74f), 1f, 3f, 0.2f, 0.36f, 0.7f, 1.4f, n, 100f, 200f); break;
                case Mat.Ice: Burst(P.Shard, e.pos, 6, new Color(0.8f, 0.95f, 1f), 2f, 6f, 0.08f, 0.2f, 0.3f, 0.7f, n, 70f, 400f); break;
                case Mat.Bone: Burst(P.Chunk, e.pos, 5, new Color(0.92f, 0.88f, 0.76f), 2f, 5f, 0.08f, 0.18f, 0.3f, 0.6f, n, 70f, 400f); break;
                default: Burst(P.Shard, e.pos, 6, new Color(0.8f, 0.95f, 1f, 0.9f), 2f, 6f, 0.08f, 0.2f, 0.3f, 0.7f, n, 70f, 400f); break;
            }
        }

        private void DoShatter(FxEvent e)
        {
            int n = Mathf.Clamp(Mathf.RoundToInt(8 * e.size), 4, 26);
            Color c = e.colour;
            switch (e.mat)
            {
                case Mat.Wood: Burst(P.Splinter, e.pos, n, c, 2f, 8f, 0.14f, 0.36f, 0.5f, 1.2f, Vector2.up, 180f, 600f); break;
                case Mat.Glass: case Mat.Ice: case Mat.Crystal: Burst(P.Shard, e.pos, n + 6, c, 2f, 9f, 0.1f, 0.3f, 0.5f, 1.2f, Vector2.up, 180f, 600f); break;
                case Mat.Cloth: Burst(P.Feather, e.pos, n, c, 1f, 4f, 0.2f, 0.4f, 0.8f, 1.6f, Vector2.up, 180f, 200f); break;
                default: Burst(P.Chunk, e.pos, n, c, 2f, 8f, 0.12f, 0.34f, 0.5f, 1.2f, Vector2.up, 180f, 500f); break;
            }
            Burst(P.Smoke, e.pos, 3, new Color(0.8f, 0.76f, 0.7f, 0.5f), 0.4f, 1.6f, 0.5f * e.size, 1.1f * e.size, 0.5f, 1f, Vector2.up);
        }

        private void DoExplosion(FxEvent e)
        {
            float r = Mathf.Max(1f, e.size);
            Color hot = e.colour.a > 0f && e.colour != Color.white ? e.colour : new Color(1f, 0.62f, 0.2f);
            Flash(e.pos, r * 2.6f, new Color(1f, 0.92f, 0.7f, 1f), 0.16f);
            Flash(e.pos, r * 1.8f, hot.WithA(0.9f), 0.38f);
            Ring(e.pos, r * 1.25f, new Color(1f, 0.95f, 0.85f, 0.8f), 0.35f);
            Burst(P.Dot, e.pos, 14, hot, 2f, r * 4.5f, 0.3f, 0.75f, 0.2f, 0.5f, Vector2.up);
            Burst(P.Ember, e.pos, 20, new Color(1f, 0.7f, 0.25f), 3f, r * 5f, 0.08f, 0.2f, 0.5f, 1.4f, Vector2.up);
            Burst(P.Spark, e.pos, 14, new Color(1f, 0.9f, 0.6f), 6f, r * 7f, 0.1f, 0.24f, 0.2f, 0.5f, Vector2.up);
            Burst(P.Smoke, e.pos, 9, new Color(0.25f, 0.22f, 0.2f, 0.75f), 0.6f, r * 1.4f, r * 0.4f, r * 0.8f, 0.9f, 2f, Vector2.up);
        }

        private void Flash(Vector2 pos, float size, Color c, float life)
        {
            var sr = _flashes.Get();
            sr.transform.position = pos;
            _timed.Add(new Timed { c = sr, born = Time.time, life = life, size = size, colour = c, kind = 0 });
            Apply(_timed[_timed.Count - 1], 0f);
        }

        private void Ring(Vector2 pos, float radius, Color c, float life)
        {
            var sr = _rings.Get();
            sr.transform.position = pos;
            _timed.Add(new Timed { c = sr, born = Time.time, life = life, size = radius, colour = c, kind = 1 });
            Apply(_timed[_timed.Count - 1], 0f);
        }

        private void Bolt(Vector2 a, Vector2 b, Color c)
        {
            var lr = _bolts.Get();
            const int n = 8;
            lr.positionCount = n;
            Vector2 d = b - a, perp = new Vector2(-d.y, d.x).normalized;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)(n - 1);
                float jitter = i == 0 || i == n - 1 ? 0f : R(-0.35f, 0.35f);
                lr.SetPosition(i, a + d * t + perp * jitter);
            }
            lr.startWidth = 0.3f; lr.endWidth = 0.2f;
            _timed.Add(new Timed { c = lr, born = Time.time, life = 0.16f, size = 1f, colour = c, kind = 2 });
            Apply(_timed[_timed.Count - 1], 0f);
        }

        private static void Apply(Timed t, float k)
        {
            if (t.kind == 2)
            {
                var lr = (LineRenderer)t.c;
                Color c = t.colour.WithA(t.colour.a * (1f - k));
                lr.startColor = c; lr.endColor = c;
                return;
            }
            var sr = (SpriteRenderer)t.c;
            float scale = t.kind == 0 ? t.size / 2.56f * Mathf.Lerp(0.7f, 1.15f, k) : t.size * 2f / 2.56f * Mathf.Lerp(0.25f, 1f, 1f - (1f - k) * (1f - k));
            sr.transform.localScale = new Vector3(scale, scale, 1f);
            sr.color = t.colour.WithA(t.colour.a * (1f - k));
        }

        private void LateUpdate()
        {
            float now = Time.time;
            for (int i = _timed.Count - 1; i >= 0; i--)
            {
                var t = _timed[i];
                float k = t.life <= 0f ? 1f : (now - t.born) / t.life;
                if (k >= 1f || t.c == null)
                {
                    if (t.c != null)
                    {
                        if (t.kind == 0) _flashes.Return((SpriteRenderer)t.c);
                        else if (t.kind == 1) _rings.Return((SpriteRenderer)t.c);
                        else _bolts.Return((LineRenderer)t.c);
                    }
                    _timed.RemoveAt(i);
                    continue;
                }
                Apply(t, Mathf.Clamp01(k));
            }
        }

        /// <summary>Removes every live particle and sprite (between missions).</summary>
        public void Clear()
        {
            foreach (var ps in _ps) if (ps != null) ps.Clear();
            for (int i = _timed.Count - 1; i >= 0; i--)
            {
                var t = _timed[i];
                if (t.c == null) continue;
                if (t.kind == 0) _flashes.Return((SpriteRenderer)t.c);
                else if (t.kind == 1) _rings.Return((SpriteRenderer)t.c);
                else _bolts.Return((LineRenderer)t.c);
            }
            _timed.Clear();
        }
    }
}
