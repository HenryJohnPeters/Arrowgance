using UnityEngine;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// The one camera. It is always chasing a "wanted" framing (position + zoom) with critically
    /// damped smoothing, so every mode change (aim, flight, focus, aftermath, replay) is a glide
    /// rather than a cut. Shake uses a trauma model so several impacts add up without jitter.
    /// </summary>
    public sealed class CameraRig : MonoBehaviour
    {
        public const float BaseSize = 9f;

        public Camera Cam { get; private set; }
        private Vector2 _pos, _vel;
        private float _size = BaseSize, _sizeVel;
        private Vector2 _wantPos;
        private float _wantSize = BaseSize;
        private float _smooth = 0.22f;
        private float _trauma;
        private Rect _bounds;
        private bool _hasBounds;
        private Vector2 _shakeOffset;
        private float _roll;
        private float _punch;
        private float _tilt, _tiltWant, _tiltVel;
        private float _sway, _swayWant;

        public Vector2 Position => _pos;
        public float Size => _size;
        public float HalfHeight => _size;
        public float HalfWidth => _size * Cam.aspect;

        public static CameraRig Create(Transform parent)
        {
            var go = new GameObject("MainCamera") { tag = "MainCamera" };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(0f, 0f, -10f);
            var rig = go.AddComponent<CameraRig>();
            rig.Cam = go.AddComponent<Camera>();
            rig.Cam.orthographic = true;
            rig.Cam.orthographicSize = BaseSize;
            rig.Cam.clearFlags = CameraClearFlags.SolidColor;
            rig.Cam.backgroundColor = new Color(0.06f, 0.07f, 0.1f);
            rig.Cam.nearClipPlane = 0.1f;
            rig.Cam.farClipPlane = 50f;
            rig.Cam.allowHDR = false;
            rig.Cam.allowMSAA = false;
            rig.Cam.useOcclusionCulling = false;
            go.AddComponent<AudioListener>();
            return rig;
        }

        public void SetBounds(Rect level)
        {
            _bounds = level;
            _hasBounds = true;
        }

        public void ClearBounds() => _hasBounds = false;

        /// <summary>Jump straight to a framing (level start, scene changes).</summary>
        public void Snap(Vector2 pos, float size)
        {
            _wantPos = pos; _wantSize = size;
            _pos = Clamp(pos, size); _size = size;
            _vel = Vector2.zero; _sizeVel = 0f;
            Apply();
        }

        /// <summary>Ask for a framing; the camera eases there. Smaller <paramref name="smoothTime"/> is snappier.</summary>
        public void Want(Vector2 pos, float size, float smoothTime = 0.22f)
        {
            _wantPos = pos;
            _wantSize = size;
            _smooth = smoothTime;
        }

        /// <summary>Adds screen shake, scaled down with distance from the centre of view.</summary>
        public void Shake(float amount, Vector2 at)
        {
            float dist = Vector2.Distance(at, _pos);
            float falloff = Mathf.Clamp01(1.4f - dist / (HalfWidth * 2f));
            if (Game.Profile != null && Game.Profile.data.settings.reduceFlashes) falloff *= 0.35f;
            _trauma = Mathf.Clamp01(_trauma + amount * falloff);
        }

        /// <summary>
        /// A momentary zoom-in that springs back (a kill, a blast): impact you feel rather than see.
        /// <paramref name="amount"/> is 0..1.
        /// </summary>
        public void Punch(float amount)
        {
            if (Game.Profile != null && Game.Profile.data.settings.reduceFlashes) amount *= 0.4f;
            _punch = Mathf.Clamp01(Mathf.Max(_punch, amount));
        }

        /// <summary>
        /// A held Dutch angle in degrees (kill-cam, boss turns). The camera eases into it and back
        /// out when asked for 0. Kept to a few degrees: enough to unsettle, never enough to disorient.
        /// </summary>
        public void Tilt(float degrees)
        {
            if (Game.Profile != null && Game.Profile.data.settings.reduceFlashes) degrees *= 0.5f;
            _tiltWant = Mathf.Clamp(degrees, -6f, 6f);
        }

        /// <summary>Hand-held drift for held shots, 0..1. Slow and small: a camera operator breathing.</summary>
        public void Sway(float amount) => _swayWant = Mathf.Clamp01(amount);

        /// <summary>Drops any held tilt and drift at once (between missions).</summary>
        public void ResetCinema()
        {
            _tilt = _tiltWant = _tiltVel = 0f;
            _sway = _swayWant = 0f;
        }

        public bool IsVisible(Vector2 p, float margin = 0f)
        {
            return Mathf.Abs(p.x - _pos.x) < HalfWidth + margin && Mathf.Abs(p.y - _pos.y) < HalfHeight + margin;
        }

        public Vector2 ScreenToWorld(Vector2 screen) => Cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 10f));
        public Vector2 WorldToScreen(Vector2 world) => Cam.WorldToScreenPoint(world);

        private Vector2 Clamp(Vector2 p, float size)
        {
            if (!_hasBounds) return p;
            float hw = size * Cam.aspect, hh = size;
            // Let the view run a little past the level edges so the archer is not glued to the bezel.
            const float pad = 3f;
            float minX = _bounds.xMin - pad + hw, maxX = _bounds.xMax + pad - hw;
            float minY = _bounds.yMin - 1.5f + hh, maxY = _bounds.yMax + 14f - hh;
            p.x = minX > maxX ? _bounds.center.x : Mathf.Clamp(p.x, minX, maxX);
            p.y = minY > maxY ? (minY + maxY) * 0.5f : Mathf.Clamp(p.y, minY, maxY);
            return p;
        }

        private void LateUpdate()
        {
            float dt = Time.unscaledDeltaTime;
            if (dt > 0.1f) dt = 0.1f;
            _size = Mathf.SmoothDamp(_size, _wantSize, ref _sizeVel, _smooth * 1.4f, 200f, dt);
            Vector2 target = Clamp(_wantPos, _size);
            _pos = Vector2.SmoothDamp(_pos, target, ref _vel, _smooth, 400f, dt);
            _pos = Clamp(_pos, _size);

            if (_trauma > 0f)
            {
                float t = Time.unscaledTime * 28f;
                float power = _trauma * _trauma;
                _shakeOffset = new Vector2(Mathf.PerlinNoise(t, 0.3f) - 0.5f, Mathf.PerlinNoise(0.7f, t) - 0.5f) * (power * 1.6f);
                _roll = (Mathf.PerlinNoise(t, t * 0.5f) - 0.5f) * power * 4f;
                _trauma = Mathf.Max(0f, _trauma - dt * 1.7f);
            }
            else { _shakeOffset = Vector2.zero; _roll = 0f; }
            _punch = Mathf.MoveTowards(_punch, 0f, dt * 3.2f);
            _tilt = Mathf.SmoothDamp(_tilt, _tiltWant, ref _tiltVel, 0.35f, 40f, dt);
            _sway = Mathf.MoveTowards(_sway, _swayWant, dt * 0.8f);
            if (_sway > 0.001f)
            {
                // Two slow, unrelated noise channels so the drift never visibly loops.
                float t = Time.unscaledTime * 0.32f, amp = _sway * _size * 0.012f;
                _shakeOffset += new Vector2(Mathf.PerlinNoise(t, 3.7f) - 0.5f, Mathf.PerlinNoise(8.1f, t * 0.8f) - 0.5f) * (amp * 2f);
            }
            Apply();
        }

        private void Apply()
        {
            Cam.orthographicSize = _size * (1f - 0.045f * _punch * (2f - _punch));
            transform.position = new Vector3(_pos.x + _shakeOffset.x, _pos.y + _shakeOffset.y, -10f);
            transform.rotation = Quaternion.Euler(0f, 0f, _roll + _tilt);
        }
    }
}
