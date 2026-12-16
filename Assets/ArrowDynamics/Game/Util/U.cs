using System;
using System.Collections;
using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    /// <summary>Physics layers. Indices are used directly so nothing depends on TagManager names.</summary>
    public static class Layers
    {
        public const int World = 8;     // terrain and static structure
        public const int Piece = 9;     // props, movers
        public const int Actor = 10;    // living characters (kinematic)
        public const int Ragdoll = 11;  // fallen characters
        public const int Debris = 12;   // cosmetic fragments
        public const int Zone = 13;     // trigger volumes
        public const int Sensor = 14;   // switches, pickups
        public const int Hero = 15;

        public const int WorldMask = 1 << World;
        public const int PieceMask = 1 << Piece;
        public const int ActorMask = 1 << Actor;
        public const int RagdollMask = 1 << Ragdoll;
        public const int SensorMask = 1 << Sensor;
        /// <summary>Everything an arrow can strike.</summary>
        public const int ArrowMask = WorldMask | PieceMask | ActorMask | SensorMask;
        /// <summary>Everything that counts as footing.</summary>
        public const int GroundMask = WorldMask | PieceMask;
        /// <summary>Everything a blast or zone can touch.</summary>
        public const int BodyMask = PieceMask | ActorMask | RagdollMask | SensorMask;

        private static bool _configured;

        public static void Configure()
        {
            if (_configured) return;
            _configured = true;
            int[] all = { World, Piece, Actor, Ragdoll, Debris, Zone, Sensor, Hero };
            // Start from "nothing collides", then allow the pairs the simulation needs.
            foreach (int a in all) foreach (int b in all) Physics2D.IgnoreLayerCollision(a, b, true);
            Allow(World, Piece); Allow(World, Ragdoll); Allow(World, Debris);
            Allow(Piece, Piece); Allow(Piece, Actor); Allow(Piece, Ragdoll);
            Allow(Zone, Piece); Allow(Zone, Ragdoll); Allow(Zone, Actor);
            Allow(Sensor, Piece); Allow(Sensor, Ragdoll); Allow(Sensor, Actor);
        }

        private static void Allow(int a, int b) => Physics2D.IgnoreLayerCollision(a, b, false);
    }

    /// <summary>Sorting orders within the single default sorting layer.</summary>
    public static class Sort
    {
        public const int Sky = -1000;
        public const int Far = -900;
        public const int Mid = -800;
        public const int Near = -700;
        public const int DecorFar = -300;
        public const int Backdrop = -250;
        public const int DecorBack = -200;
        public const int PieceBack = -100;
        public const int ZoneBack = -60;
        public const int Rope = -40;
        public const int Piece = 0;
        public const int Actor = 100;
        public const int Hero = 150;
        public const int Arrow = 200;
        public const int Terrain = 250;
        public const int PieceFront = 300;
        public const int DecorFront = 350;
        public const int ZoneFront = 380;
        public const int Fx = 400;
        public const int Weather = 450;
        public const int Overlay = 500;
    }

    public static class U
    {
        public static Vector2 V(this V2 v) => new Vector2(v.x, v.y);
        public static Vector3 V3(this V2 v, float z = 0f) => new Vector3(v.x, v.y, z);
        public static V2 C(this Vector2 v) => new V2(v.x, v.y);
        public static V2 C(this Vector3 v) => new V2(v.x, v.y);

        public static Color Hex(string hex, float alpha = 1f)
        {
            if (string.IsNullOrEmpty(hex)) return Color.magenta;
            if (hex[0] == '#') hex = hex.Substring(1);
            if (hex.Length < 6) return Color.magenta;
            try
            {
                int r = Convert.ToInt32(hex.Substring(0, 2), 16), g = Convert.ToInt32(hex.Substring(2, 2), 16), b = Convert.ToInt32(hex.Substring(4, 2), 16);
                return new Color(r / 255f, g / 255f, b / 255f, alpha);
            }
            catch (FormatException) { return Color.magenta; }
        }

        public static Color WithA(this Color c, float a) => new Color(c.r, c.g, c.b, a);
        public static Color Mul(this Color c, float k) => new Color(c.r * k, c.g * k, c.b * k, c.a);

        public static Color MatColour(Mat m)
        {
            switch (m)
            {
                case Mat.Wood: return Hex("A8733C");
                case Mat.Stone: return Hex("8D8A82");
                case Mat.Metal: return Hex("6E7F93");
                case Mat.Glass: return Hex("A8E0EE", 0.75f);
                case Mat.Dirt: return Hex("6B5438");
                case Mat.Flesh: return Hex("D9A07A");
                case Mat.Cloth: return Hex("C9B78A");
                case Mat.Ice: return Hex("C4ECFF", 0.9f);
                case Mat.Bone: return Hex("E8DFC4");
                default: return Hex("C38CFF");
            }
        }

        public static T Ensure<T>(this GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            return c != null ? c : go.AddComponent<T>();
        }

        public static GameObject Child(this Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go;
        }

        public static void SetLayerRecursive(this GameObject go, int layer)
        {
            go.layer = layer;
            var t = go.transform;
            for (int i = 0; i < t.childCount; i++) t.GetChild(i).gameObject.SetLayerRecursive(layer);
        }

        public static float Angle(Vector2 v) => Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
        public static Vector2 Dir(float degrees) => new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));
        public static Quaternion Rot(float degrees) => Quaternion.Euler(0f, 0f, degrees);

        /// <summary>Frame-rate independent smoothing factor for Lerp(current, target, k).</summary>
        public static float Damp(float rate, float dt) => 1f - Mathf.Exp(-rate * dt);

        public static string Money(long v) => v.ToString("N0");

        public static string TimeText(float seconds)
        {
            int s = Mathf.Max(0, Mathf.CeilToInt(seconds));
            return (s / 60) + ":" + (s % 60).ToString("00");
        }
    }

    /// <summary>
    /// Coroutine host and tiny tween helpers. Everything UI-side animates in unscaled time so
    /// menus and popups keep moving while the world is in slow motion or paused.
    /// </summary>
    public sealed class Runner : MonoBehaviour
    {
        private static Runner _i;

        public static Runner I
        {
            get
            {
                if (_i == null)
                {
                    var go = new GameObject("Runner");
                    DontDestroyOnLoad(go);
                    _i = go.AddComponent<Runner>();
                }
                return _i;
            }
        }

        public static Coroutine Run(IEnumerator routine) => I.StartCoroutine(routine);
        public static void Stop(Coroutine c) { if (c != null && _i != null) _i.StopCoroutine(c); }

        /// <summary>Calls <paramref name="step"/> with an eased 0..1 over the duration (unscaled time).</summary>
        public static Coroutine Tween(float seconds, Action<float> step, Action done = null, bool smooth = true)
            => Run(TweenRoutine(seconds, step, done, smooth));

        private static IEnumerator TweenRoutine(float seconds, Action<float> step, Action done, bool smooth)
        {
            float t = 0f;
            while (t < seconds)
            {
                t += Time.unscaledDeltaTime;
                float k = seconds <= 0f ? 1f : Mathf.Clamp01(t / seconds);
                step(smooth ? k * k * (3f - 2f * k) : k);
                yield return null;
            }
            step(1f);
            done?.Invoke();
        }

        public static Coroutine After(float seconds, Action action, bool unscaled = true) => Run(AfterRoutine(seconds, action, unscaled));

        private static IEnumerator AfterRoutine(float seconds, Action action, bool unscaled)
        {
            if (unscaled) yield return new WaitForSecondsRealtime(seconds);
            else yield return new WaitForSeconds(seconds);
            action();
        }

        public static float EaseOutBack(float t)
        {
            const float c1 = 1.70158f, c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
        }
    }

    /// <summary>Minimal component pool: deactivate to return, reactivate to reuse.</summary>
    public sealed class Pool<T> where T : Component
    {
        private readonly Stack<T> _free = new Stack<T>();
        private readonly Func<T> _create;
        private readonly Transform _root;
        public int Created { get; private set; }

        public Pool(Func<T> create, Transform root, int prewarm = 0)
        {
            _create = create;
            _root = root;
            for (int i = 0; i < prewarm; i++) Return(Make());
        }

        private T Make()
        {
            var c = _create();
            c.transform.SetParent(_root, false);
            Created++;
            return c;
        }

        public T Get()
        {
            while (_free.Count > 0)
            {
                var c = _free.Pop();
                if (c != null) { c.gameObject.SetActive(true); return c; }
            }
            var made = Make();
            made.gameObject.SetActive(true);
            return made;
        }

        public void Return(T c)
        {
            if (c == null) return;
            c.gameObject.SetActive(false);
            if (c.transform.parent != _root) c.transform.SetParent(_root, false);
            _free.Push(c);
        }
    }
}
