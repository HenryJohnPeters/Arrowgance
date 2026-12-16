using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// The mercenary: draws, aims and looses. Aiming is slingshot-style: drag back anywhere on the
    /// screen, the arrow leaves in the opposite direction, and the length of the drag is the draw.
    /// </summary>
    public sealed class Archer : MonoBehaviour
    {
        private const int Dots = 16;
        private const float MinDraw = 0.12f;

        public ActorRig rig;
        public bool Aiming { get; private set; }
        public float Draw01 { get; private set; }
        public float AimAngle { get; private set; } = 25f;

        private Level _level;
        private Transform _bow, _nocked;
        private SpriteRenderer _nockedSr;
        private LineRenderer _string;
        private readonly SpriteRenderer[] _dots = new SpriteRenderer[Dots];
        private readonly V2[] _path = new V2[Dots + 1];
        private Vector2 _pullStart;
        private float _shownDraw, _restAngle = 25f;
        private int _lastTick;
        private float _recoil;
        private ArrowStats _stats;
        private bool _showGuide = true;
        private ArrowType _nockedType;
        private bool _hasArrow = true;

        public static Archer Create(Level level, Profile profile)
        {
            var go = new GameObject("Archer") { layer = Layers.Hero };
            go.transform.SetParent(level.transform, false);
            go.transform.position = level.ArcherFeet;
            var a = go.AddComponent<Archer>();
            a._level = level;
            a._stats = profile.ArrowStats();
            a._stats.maxLaunchSpeed *= level.rules.speedScale;
            a._stats.focusCapacity *= level.rules.focusScale;
            a._showGuide = profile.data.settings.showTrajectory;
            a.rig = new ActorRig(go.transform, "hero_" + profile.data.outfit, Rig.Humanoid, 1f, Sort.Hero, false);
            a.rig.Face(false);
            a.BuildBow(profile.data.bow);
            a.BuildGuide();
            a.rig.Animate(Pose.Aim, 0.016f, 0f, a._restAngle, 0f);
            return a;
        }

        public ArrowStats Stats => _stats;

        private void BuildBow(string bowId)
        {
            var hand = rig.armFarL.t;
            _bow = hand.Child("bow").transform;
            _bow.localPosition = new Vector3(0f, -0.30f, 0f);
            _bow.localRotation = U.Rot(-90f);
            var sr = _bow.gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteBank.Get("Gear/bow_" + bowId, 36f / 64f, 0.5f, SpriteBank.PPU, 64, 192);
            sr.sortingOrder = Sort.Hero - 6;

            _string = _bow.Child("string").AddComponent<LineRenderer>();
            _string.sharedMaterial = new Material(SpriteBank.SpriteMaterial) { mainTexture = SpriteBank.White };
            _string.useWorldSpace = false;
            _string.positionCount = 3;
            _string.startWidth = _string.endWidth = 0.025f;
            _string.startColor = _string.endColor = new Color(0.95f, 0.92f, 0.85f);
            _string.sortingOrder = Sort.Hero - 5;

            _nocked = _bow.Child("nocked").transform;
            _nockedSr = _nocked.gameObject.AddComponent<SpriteRenderer>();
            _nockedSr.sortingOrder = Sort.Hero - 4;
            SetNocked(ArrowType.Standard, true);
            PoseString(0f);
        }

        private void BuildGuide()
        {
            var root = transform.Child("guide").transform;
            for (int i = 0; i < Dots; i++)
            {
                var sr = root.Child("dot").AddComponent<SpriteRenderer>();
                sr.sprite = SpriteBank.Fx("dot", 64);
                sr.sortingOrder = Sort.Fx + 1;
                sr.enabled = false;
                _dots[i] = sr;
            }
        }

        public void SetNocked(ArrowType type, bool hasArrow)
        {
            _nockedType = type;
            _hasArrow = hasArrow;
            _nockedSr.sprite = SpriteBank.Get("Gear/arrow_" + Balance.Arrow(type).id, 6f / 128f, 0.5f, SpriteBank.PPU, 128, 32);
            _nockedSr.enabled = hasArrow;
        }

        private void PoseString(float draw)
        {
            const float tipX = -0.2f, tipY = 0.88f;
            float nockX = tipX - draw * 0.5f;
            _string.SetPosition(0, new Vector3(tipX, tipY, 0f));
            _string.SetPosition(1, new Vector3(nockX, 0f, 0f));
            _string.SetPosition(2, new Vector3(tipX, -tipY, 0f));
            _nocked.localPosition = new Vector3(nockX, 0f, 0f);
        }

        /// <summary>World position an arrow leaves from.</summary>
        public Vector2 Muzzle => (Vector2)transform.position + new Vector2(0.15f, 1.3f) + U.Dir(AimAngle) * 0.9f;

        // ------------------------------------------------------------------ input
        public void BeginAim(Vector2 screen)
        {
            if (!_hasArrow) return;
            Aiming = true;
            _pullStart = screen;
            Draw01 = 0f;
            _lastTick = 0;
        }

        public void UpdateAim(Vector2 screen)
        {
            if (!Aiming) return;
            Vector2 pull = _pullStart - screen;
            float full = Balance.FullDraw * Screen.height;
            Draw01 = Mathf.Clamp01(pull.magnitude / Mathf.Max(1f, full));
            if (pull.magnitude > full * 0.06f)
            {
                float ang = U.Angle(pull);
                // The archer faces right; aim is kept in the forward hemisphere.
                if (ang > 90f) ang = Mathf.Min(ang, 180f) > 135f ? -75f : 88f;
                AimAngle = Mathf.Clamp(ang, -75f, 88f);
            }
            int tick = Mathf.FloorToInt(Draw01 * 4f);
            if (tick != _lastTick)
            {
                if (tick > _lastTick) { Haptics.Play(tick >= 4 ? Haptic.Medium : Haptic.Light); if (tick == 1) Game.Audio.Play(Sfx.BowDraw, 0.6f); }
                _lastTick = tick;
            }
        }

        public void CancelAim()
        {
            Aiming = false;
            Draw01 = 0f;
        }

        /// <summary>Releases the string. Returns false (and relaxes) if the draw was too short to count.</summary>
        public bool Release(out Vector2 origin, out Vector2 dir, out float speed)
        {
            origin = Muzzle;
            dir = U.Dir(AimAngle);
            speed = ArrowFlight.LaunchSpeed(Draw01, _stats.maxLaunchSpeed);
            bool ok = Aiming && Draw01 >= MinDraw && _hasArrow;
            Aiming = false;
            if (ok)
            {
                _recoil = 1f;
                _restAngle = AimAngle;
                Game.Audio.Play(Sfx.BowRelease, 0.6f + Draw01 * 0.4f, 0.9f + Draw01 * 0.25f);
                Haptics.Play(Haptic.Medium);
            }
            Draw01 = 0f;
            return ok;
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            _shownDraw = Aiming ? Draw01 : Mathf.MoveTowards(_shownDraw, 0f, dt * 12f);
            if (Aiming) _shownDraw = Draw01;
            _recoil = Mathf.MoveTowards(_recoil, 0f, dt * 4f);
            float angle = Aiming ? AimAngle : _restAngle;
            // The string twangs forward past rest for a moment after a shot.
            float twang = _recoil > 0f ? -Mathf.Sin(_recoil * 22f) * 0.12f * _recoil : 0f;
            rig.Animate(Pose.Aim, dt, 0f, angle, _shownDraw);
            PoseString(_shownDraw + twang);
            UpdateGuide();
        }

        private void UpdateGuide()
        {
            bool show = Aiming && Draw01 >= MinDraw && _showGuide;
            if (!show)
            {
                for (int i = 0; i < Dots; i++) _dots[i].enabled = false;
                return;
            }
            float speed = ArrowFlight.LaunchSpeed(Draw01, _stats.maxLaunchSpeed);
            Vector2 wind = _level.def.wind.V() + _level.rules.extraWind;
            ArrowFlight.Predict(Muzzle.C(), (U.Dir(AimAngle) * speed).C(), wind.C(), 0.06f, _path);
            Color c = U.Hex(Balance.Arrow(_nockedType).colour);
            for (int i = 0; i < Dots; i++)
            {
                var sr = _dots[i];
                float t = i / (float)(Dots - 1);
                sr.enabled = true;
                sr.transform.position = _path[i + 1].V3();
                float s = Mathf.Lerp(0.34f, 0.12f, t);
                sr.transform.localScale = new Vector3(s, s, 1f);
                sr.color = c.WithA(Mathf.Lerp(0.9f, 0.05f, t));
            }
        }
    }
}
