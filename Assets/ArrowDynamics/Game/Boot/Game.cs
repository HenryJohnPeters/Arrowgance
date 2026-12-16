using System;
using ArrowDynamics.Content;
using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// Composition root. The game needs no scene wiring: this object is created before the first
    /// scene loads, owns every service and survives for the life of the process. The single scene
    /// in the build is an empty stage.
    /// </summary>
    public sealed class Game : MonoBehaviour
    {
        public static Game I { get; private set; }
        public static SaveService Save { get; private set; }
        public static Profile Profile => Save.Profile;
        public static AudioService Audio { get; private set; }
        public static AdsService Ads { get; private set; }
        public static StoreService Store { get; private set; }
        public static FxSystem Fx { get; private set; }
        public static TimeControl Clock { get; private set; }
        public static CameraRig Cam { get; private set; }
        public static GameFlow Flow { get; private set; }
        /// <summary>The mission in progress, or null in menus.</summary>
        public static MissionSession Session { get; internal set; }
        public static Level Level => Session != null ? Session.Level : null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            // Keeps "enter play mode without domain reload" working in the editor.
            I = null; Save = null; Audio = null; Ads = null; Store = null; Fx = null; Clock = null; Cam = null; Flow = null; Session = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Boot()
        {
            if (I != null) return;
            var go = new GameObject("Game");
            DontDestroyOnLoad(go);
            go.AddComponent<Game>();
        }

        private void Awake()
        {
            I = this;
#if ARROW_PREMIUM_EDITION
            // The paid listing: the full game from the first launch, and no advert SDK at all.
            Profile.PremiumEdition = true;
#endif
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Input.multiTouchEnabled = false;
            Physics2D.gravity = new Vector2(0f, -Balance.Gravity);
            Physics2D.queriesStartInColliders = false;
            Physics2D.queriesHitTriggers = true;
            Physics2D.velocityIterations = 8;
            Physics2D.positionIterations = 4;
            Layers.Configure();

            ContentRegistry.EnsureLoaded();

            Save = new SaveService();
            Save.Load();
            if (Profile.PremiumEdition && !Profile.data.premium) { Profile.GrantProduct(Balance.ProductPremium); Save.Flush(); }
            Ads = new AdsService();
            Store = new StoreService();
            // One quiet line after each interstitial: the way out exists.
            Ads.InterstitialClosed += () => UiKit.Toast("The Royal Warrant ends adverts for good.", "icon_crown", 3f);

            Clock = gameObject.AddComponent<TimeControl>();
            Audio = transform.Child("Audio").AddComponent<AudioService>();
            Fx = transform.Child("Fx").AddComponent<FxSystem>();
            Cam = CameraRig.Create(transform);
            Flow = gameObject.AddComponent<GameFlow>();

            ApplySettings();
            Audio.Begin();
        }

        /// <summary>Pushes the saved settings into the services that honour them.</summary>
        public static void ApplySettings()
        {
            var s = Profile.data.settings;
            Audio.ApplySettings(s);
            Haptics.Enabled = s.haptics;
            Quality.Apply(s.quality);
        }

        private void Update()
        {
            Save.Tick();
            Profile.data.playSeconds += Time.unscaledDeltaTime;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                Save?.Flush();
                if (Session != null) Session.AutoPause();
            }
        }

        private void OnApplicationFocus(bool focus)
        {
            if (!focus) Save?.Flush();
        }

        private void OnApplicationQuit() => Save?.Flush();
    }

    /// <summary>Three performance tiers selected in settings.</summary>
    public static class Quality
    {
        public static int Tier { get; private set; } = 1;
        /// <summary>Multiplier on cosmetic particle counts.</summary>
        public static float Particles => Tier == 0 ? 0.45f : Tier == 1 ? 0.8f : 1f;
        /// <summary>Cap on simultaneously simulated debris fragments.</summary>
        public static int MaxDebris => Tier == 0 ? 24 : Tier == 1 ? 60 : 110;
        public static bool Weather => Tier > 0;

        public static void Apply(int tier)
        {
            Tier = Mathf.Clamp(tier, 0, 2);
            Application.targetFrameRate = Tier == 0 ? 30 : 60;
        }
    }

    /// <summary>
    /// Owns Time.timeScale. Several things want to bend time (focus, hit-stop, kill-cam, pause);
    /// each sets its own request and the slowest one wins, eased so transitions feel like the
    /// world taking a breath rather than a switch being flipped.
    /// </summary>
    public sealed class TimeControl : MonoBehaviour
    {
        public const float FixedStep = 1f / 60f;

        private bool _focus;
        private float _slowScale = 1f, _slowUntil;
        private float _stopUntil;
        private float _current = 1f;

        public bool Paused { get; private set; }
        /// <summary>0..1 how deep into focus slow motion the clock currently is (for audio and visuals).</summary>
        public float Focus01 { get; private set; }

        private void Awake() => Time.fixedDeltaTime = FixedStep;

        public void SetFocus(bool on) => _focus = on;

        /// <summary>A few frames of near-freeze on a heavy impact.</summary>
        public void HitStop(float realSeconds) => _stopUntil = Mathf.Max(_stopUntil, Time.unscaledTime + realSeconds);

        /// <summary>Holds the world at <paramref name="scale"/> for a moment (kill-cam, big explosions).</summary>
        public void SlowFor(float scale, float realSeconds)
        {
            _slowScale = Mathf.Min(scale, Time.unscaledTime < _slowUntil ? _slowScale : 1f);
            _slowUntil = Mathf.Max(_slowUntil, Time.unscaledTime + realSeconds);
        }

        /// <summary>Ends any held slow motion now (a skipped intro must not leave the player aiming in it).</summary>
        public void ClearSlow() => _slowUntil = 0f;

        public void SetPaused(bool paused)
        {
            Paused = paused;
            if (paused) { Time.timeScale = 0f; }
        }

        /// <summary>Back to ordinary time (between missions).</summary>
        public void ResetAll()
        {
            _focus = false; _slowUntil = 0f; _stopUntil = 0f; _current = 1f; Paused = false; Focus01 = 0f;
            Time.timeScale = 1f;
            Time.fixedDeltaTime = FixedStep;
        }

        private void Update()
        {
            if (Paused) { Time.timeScale = 0f; return; }
            float now = Time.unscaledTime, dt = Time.unscaledDeltaTime;
            float target = 1f;
            if (_focus) target = Balance.FocusTimeScale;
            if (now < _slowUntil) target = Mathf.Min(target, _slowScale);
            bool stopped = now < _stopUntil;

            float rate = target < _current ? 1f / Balance.FocusEaseIn : 1f / Balance.FocusEaseOut;
            _current = Mathf.MoveTowards(_current, target, rate * dt * (1f - Balance.FocusTimeScale));
            float scale = stopped ? 0.02f : _current;
            Time.timeScale = scale;
            // Scale the physics step with time so slow motion stays smooth instead of stepping.
            Time.fixedDeltaTime = FixedStep * Mathf.Max(0.05f, scale);

            float focusTarget = _focus ? 1f : 0f;
            Focus01 = Mathf.MoveTowards(Focus01, focusTarget, dt / (_focus ? Balance.FocusEaseIn : Balance.FocusEaseOut));
            if (Game.Audio != null) Game.Audio.SetFocus(Focus01);
        }
    }
}
