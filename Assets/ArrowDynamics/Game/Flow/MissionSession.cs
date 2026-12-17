using System;
using System.Collections;
using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArrowDynamics.Game
{
    /// <summary>One-finger input shared by mouse and touch, with "did this gesture start on the UI?" tracking.</summary>
    public static class Pointer
    {
        public static bool Down, Held, Up, StartedOnUi;
        public static Vector2 Pos, DownPos;
        public static float DownTime;

        public static void Poll()
        {
            Down = Up = false;
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                Pos = t.position;
                if (t.phase == TouchPhase.Began) { Down = true; Held = true; Begin(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(t.fingerId)); }
                else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) { Up = Held; Held = false; }
            }
            else
            {
                if (Input.mousePresent) Pos = Input.mousePosition;
                if (Input.GetMouseButtonDown(0)) { Down = true; Held = true; Begin(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()); }
                else if (Input.GetMouseButtonUp(0)) { Up = Held; Held = false; }
                else if (Held && !Input.GetMouseButton(0)) { Up = true; Held = false; }
            }
        }

        private static void Begin(bool overUi)
        {
            StartedOnUi = overUi;
            DownPos = Pos;
            DownTime = Time.unscaledTime;
        }

        public static void Reset() { Down = Held = Up = false; StartedOnUi = false; }
    }

    public enum Phase { Loading, Intro, Aiming, Flying, Aftermath, Won, Lost }

    /// <summary>
    /// Runs one attempt at one mission: builds the level, takes the player through
    /// aim → flight → aftermath for each arrow, watches the objectives and the clock, and hands a
    /// result back to the flow.
    /// </summary>
    public sealed class MissionSession : MonoBehaviour
    {
        public Level Level { get; private set; }
        public MissionDef Mission { get; private set; }
        public EraDef Era { get; private set; }
        public DailyChallenge Daily { get; private set; }
        public MissionRules Rules { get; private set; }
        public ScoreKeeper Score { get; private set; }
        public Archer Archer { get; private set; }
        public Phase State { get; private set; } = Phase.Loading;
        public ReplayRecorder Recorder { get; private set; }
        /// <summary>Directs the cinematic moments: intro, final shot, kill-cam, closing frame.</summary>
        public Director Director { get; private set; }

        public readonly List<ArrowType> Quiver = new List<ArrowType>();
        public ArrowType Selected { get; private set; }
        public ArrowController Arrow { get; private set; }
        private readonly List<ArrowController> _extras = new List<ArrowController>();

        public float Elapsed { get; private set; }
        public float TimeLimit { get; private set; }
        public float TimeLeft => TimeLimit > 0f ? Mathf.Max(0f, TimeLimit - Elapsed) : 0f;
        public bool Paused { get; private set; }
        public bool Scouting { get; private set; }
        public string FailReason { get; private set; }
        public float LoadProgress { get; private set; }
        public bool ContinueUsed { get; private set; }
        public int ShotsFired => Score.stats.arrowsFired;

        public bool ArrowActive => Arrow != null && Arrow.Flying;
        public Vector2 ArrowPosition => Arrow != null ? Arrow.Position : (Vector2)Level.ArcherFeet;
        public float Focus01 => Arrow != null && Arrow.Flying ? Arrow.flight.Focus01 : 1f;
        public bool FocusLocked => Arrow != null && Arrow.Flying && Arrow.flight.focusLocked;
        /// <summary>True while a finger is held down steering the arrow in flight.</summary>
        public bool Steering => State == Phase.Flying && _steering && Pointer.Held && !Paused;
        /// <summary>Screen point where the current steering hold began.</summary>
        public Vector2 SteerOrigin => _steerOrigin;
        /// <summary>Screen distance that gives full steering deflection.</summary>
        public static float SteerRadius => Screen.height * 0.11f;

        public event Action StateChanged;
        public event Action QuiverChanged;
        public event Action<bool> Finished;
        /// <summary>Tutorial and HUD prompts: (key, on/off).</summary>
        public event Action<string, bool> Prompt;

        private float _phaseTime;
        private Vector2 _steerOrigin;
        /// <summary>Steer input after smoothing out thumb tremor (see Balance.SteerSmoothing).</summary>
        private Vector2 _steerSmooth;
        private bool _steering;
        private Vector2 _poi;
        private float _poiUntil;
        private Vector2 _scoutPos;
        private bool _splitUsed;
        private float _wonAt = -1f;
        private bool _sawFocusPrompt, _focusPromptOpen;
        private float _lastCountdown = 99f;
        private AudioService.LoopHandle _whistle, _focusLoop;
        private int _shotScoreStart;
        private bool _finishedRaised;

        public static MissionSession Start(MissionDef mission, DailyChallenge daily)
        {
            var go = new GameObject("Session");
            var s = go.AddComponent<MissionSession>();
            s.Mission = mission;
            s.Era = EraCatalog.Get(mission.eraId);
            s.Daily = daily;
            s.Rules = MissionRules.From(daily);
            s.Score = new ScoreKeeper();
            Game.Session = s;
            s.StartCoroutine(s.Load());
            return s;
        }

        private IEnumerator Load()
        {
            var profile = Game.Profile;
            Game.Clock.ResetAll();
            Pointer.Reset();
            SpriteBank.PackEra(Era, "hero_" + profile.data.outfit);
            yield return null;

            Level = Level.Create(Mission, Era, Rules, Score);
            yield return Level.Build(p => LoadProgress = p);

            Archer = Archer.Create(Level, profile);
            Recorder = gameObject.AddComponent<ReplayRecorder>();
            Recorder.Bind(Level);

            Quiver.Clear();
            var loadout = profile.BuildQuiver(Mission, Rules.quiverOverride);
            if (Rules.standardOnly) for (int i = 0; i < loadout.Count; i++) loadout[i] = ArrowType.Standard;
            Quiver.AddRange(loadout);
            Selected = ArrowType.Standard;
            if (!Quiver.Contains(Selected) && Quiver.Count > 0) Selected = Quiver[0];
            Archer.SetNocked(Selected, Quiver.Count > 0);
            TimeLimit = Rules.timeLimit > 0f ? Rules.timeLimit : Mission.timeLimit;

            Score.Scored += OnScored;
            Level.ObjectivesChanged += OnObjectives;

            Game.Cam.SetBounds(Level.Bounds);
            bool boss = Mission.type == MissionType.Boss;
            Game.Audio.PlayMusic(Era.id, boss);
            _whistle = Game.Audio.StartLoop(Sfx.ArrowLoop, 0f);
            _focusLoop = Game.Audio.StartLoop(Sfx.FocusLoop, 0f);

            // Opening titles: the full sequence on a first visit, a quick look at the mark on a retry.
            Director = gameObject.AddComponent<Director>();
            Director.Bind(this);
            Director.BeginIntro(Daily == null && profile.Record(Mission.id) == null);
            SetState(Phase.Intro);
        }

        /// <summary>Where the camera sits while aiming: the archer on the left third, looking down the shot.</summary>
        internal Vector2 AimFraming(out float size)
        {
            size = CameraRig.BaseSize + Archer.Draw01 * 2.2f;
            float hw = size * Game.Cam.Cam.aspect;
            Vector2 look = U.Dir(Archer.AimAngle) * (2f + Archer.Draw01 * 5f);
            return (Vector2)Level.ArcherFeet + new Vector2(hw * 0.55f, 3.2f) + look;
        }

        private void SetState(Phase p)
        {
            State = p;
            _phaseTime = 0f;
            StateChanged?.Invoke();
        }

        // ------------------------------------------------------------------ HUD-facing controls
        public int Count(ArrowType t)
        {
            int n = 0;
            for (int i = 0; i < Quiver.Count; i++) if (Quiver[i] == t) n++;
            return n;
        }

        public void Select(ArrowType t)
        {
            if (State != Phase.Aiming || Count(t) == 0) return;
            Selected = t;
            Archer.SetNocked(t, true);
            Game.Audio.Play(Sfx.UiEquip, 0.6f);
            QuiverChanged?.Invoke();
        }

        public void SetScouting(bool on)
        {
            if (State != Phase.Aiming) on = false;
            Scouting = on;
            _scoutPos = Game.Cam.Position;
            if (on) Archer.CancelAim();
        }

        public void SetPaused(bool paused)
        {
            if (State == Phase.Loading || State == Phase.Won || State == Phase.Lost) paused = false;
            Paused = paused;
            Game.Clock.SetPaused(paused);
            Game.Audio.SetFocus(paused ? 0.6f : 0f);
            if (!paused) Pointer.Reset();
        }

        /// <summary>The app went to the background mid-mission.</summary>
        public void AutoPause()
        {
            if (State == Phase.Aiming || State == Phase.Flying || State == Phase.Aftermath) { SetPaused(true); StateChanged?.Invoke(); }
        }

        /// <summary>Ends the wait after a shot at once (the "next arrow" button).</summary>
        public void SkipAftermath()
        {
            if (State == Phase.Aftermath && _phaseTime > 0.6f) _phaseTime = 999f;
        }

        /// <summary>Rewarded continue: a couple more arrows after running dry.</summary>
        public void GrantArrows(int n)
        {
            ContinueUsed = true;
            for (int i = 0; i < n; i++) Quiver.Add(ArrowType.Standard);
            Selected = ArrowType.Standard;
            Archer.SetNocked(Selected, true);
            FailReason = null;
            _finishedRaised = false;
            Director.Resume();
            QuiverChanged?.Invoke();
            SetState(Phase.Aiming);
        }

        // ------------------------------------------------------------------ main loop
        private void Update()
        {
            if (State == Phase.Loading || Level == null) return;
            Pointer.Poll();
            if (Paused) return;
            float dt = Time.deltaTime, real = Time.unscaledDeltaTime;
            _phaseTime += real;

            switch (State)
            {
                case Phase.Intro: TickIntro(); break;
                case Phase.Aiming: TickAiming(dt); break;
                case Phase.Flying: TickFlying(dt, real); break;
                case Phase.Aftermath: TickAftermath(dt, real); break;
                case Phase.Won: case Phase.Lost: TickEnded(); break;
            }
            UpdateLoops();
            // Last, so a directed framing overrides the ordinary one this frame.
            Director.Tick(real);
        }

        private void TickClock(float dt)
        {
            Elapsed += dt;
            if (TimeLimit <= 0f) return;
            float left = TimeLeft;
            if (left <= 10f && Mathf.Floor(left) < Mathf.Floor(_lastCountdown)) Game.Audio.Play(Sfx.Countdown, 0.7f);
            _lastCountdown = left;
            if (left <= 0f && !Level.Complete) Level.Fail("Out of time.");
        }

        private void TickIntro()
        {
            bool skip = Pointer.Down && !Pointer.StartedOnUi && _phaseTime > 0.4f;
            if (skip) Director.SkipIntro();
            if (!Director.InIntro)
            {
                Pointer.Reset();
                SetState(Phase.Aiming);
                if (Mission.tutorial == "aim") Prompt?.Invoke("aim", true);
                if (Mission.tutorial == "ropes") Prompt?.Invoke("ropes", true);
                // The first time a special arrow is packed, point at the quiver.
                if (Mission.tutorial == null && !Game.Profile.HasFlag("tut:specials") && Quiver.Exists(t => t != ArrowType.Standard))
                {
                    Game.Profile.SetFlag("tut:specials");
                    Prompt?.Invoke("specials", true);
                    Runner.After(4f, () => Prompt?.Invoke("specials", false));
                }
            }
        }

        private void TickAiming(float dt)
        {
            TickClock(dt);
            if (Level.failed) { Lose(Level.failReason); return; }
            if (Level.Complete) { Win(); return; }

            if (Scouting)
            {
                if (Pointer.Held && !Pointer.StartedOnUi)
                {
                    Vector2 a = Game.Cam.ScreenToWorld(Pointer.Pos), b = Game.Cam.ScreenToWorld(Pointer.Pos - (Vector2)(Input.touchCount > 0 ? Input.GetTouch(0).deltaPosition : (Vector2)Input.mousePositionDelta));
                    _scoutPos += b - a;
                    _scoutPos.x = Mathf.Clamp(_scoutPos.x, Level.Bounds.xMin, Level.Bounds.xMax);
                    _scoutPos.y = Mathf.Clamp(_scoutPos.y, Level.Bounds.yMin, Level.Bounds.yMax);
                }
                Game.Cam.Want(_scoutPos, 12.5f, 0.1f);
                return;
            }

            if (Pointer.Down && !Pointer.StartedOnUi && Quiver.Count > 0) Archer.BeginAim(Pointer.Pos);
            if (Archer.Aiming)
            {
                Archer.UpdateAim(Pointer.Pos);
                if (Pointer.Up || !Pointer.Held)
                {
                    if (Archer.Release(out var origin, out var dir, out float speed)) Fire(origin, dir, speed);
                }
            }
            Vector2 frame = AimFraming(out float size);
            Game.Cam.Want(frame, size, 0.3f);
        }

        private void Fire(Vector2 origin, Vector2 dir, float speed)
        {
            ArrowType type = Selected;
            Quiver.Remove(type);
            Prompt?.Invoke("aim", false);
            Prompt?.Invoke("ropes", false);
            var cause = Score.BeginShot(type);
            _shotScoreStart = Score.stats.score;
            _extras.Clear();
            _splitUsed = false;
            _steering = false;
            Recorder.BeginShot();
            Arrow = ArrowController.Spawn(Level, type, origin, dir, speed, Archer.Stats, cause, Balance.Trail(Game.Profile.data.trail));
            Recorder.Track(Arrow.transform);
            Archer.SetNocked(type, false);
            Level.NoteActivity(0.5f);
            QuiverChanged?.Invoke();
            SetState(Phase.Flying);
        }

        private void TickFlying(float dt, float real)
        {
            TickClock(dt);
            var flight = Arrow.flight;
            var input = new FlightInput();
            var settings = Game.Profile.data.settings;

            if (Pointer.Down && !Pointer.StartedOnUi) { _steerOrigin = Pointer.Pos; _steering = true; _steerSmooth = Vector2.zero; }
            if (_steering && Pointer.Held)
            {
                input.hold = true;
                float reach = SteerRadius / Mathf.Max(0.25f, settings.steerSensitivity);
                Vector2 off = Pointer.Pos - _steerOrigin;
                // The stick floats: dragged past its ring, the centre follows the thumb, so reversing
                // a turn answers at once instead of after the thumb has come all the way back.
                if (off.magnitude > reach)
                {
                    _steerOrigin = Pointer.Pos - off.normalized * reach;
                    off = Pointer.Pos - _steerOrigin;
                }
                Vector2 d = Vector2.ClampMagnitude(off / reach, 1f);
                if (settings.invertSteer) d.y = -d.y;
                _steerSmooth = Vector2.Lerp(_steerSmooth, d, 1f - Mathf.Exp(-real / Balance.SteerSmoothing));
                input.steer = _steerSmooth.C();
            }
            if (Pointer.Up && _steering)
            {
                // A quick tap, rather than a hold, splits a Splitter.
                bool tap = Time.unscaledTime - Pointer.DownTime < 0.2f && (Pointer.Pos - Pointer.DownPos).magnitude < Screen.height * 0.03f;
                if (tap && Arrow.type == ArrowType.Split && !_splitUsed)
                {
                    var extra = Arrow.Split(Balance.Trail(Game.Profile.data.trail));
                    if (extra != null) { _splitUsed = true; foreach (var e in extra) { _extras.Add(e); Recorder.Track(e.transform); } }
                }
                _steering = false;
            }

            // First-flight tutorial: hold the moment until the player tries holding.
            if (Mission.tutorial == "focus" && !_sawFocusPrompt && flight.flightTime > 0.45f)
            {
                _sawFocusPrompt = true; _focusPromptOpen = true;
                Prompt?.Invoke("focus", true);
            }
            if (_focusPromptOpen)
            {
                Game.Clock.SlowFor(0.03f, 0.2f);
                if (input.hold && flight.focusUsed > 0.25f) { _focusPromptOpen = false; Prompt?.Invoke("focus", false); }
            }

            bool wasLocked = flight.focusLocked, wasFocusing = flight.focusing;
            Arrow.Tick(dt, real, input);
            foreach (var e in _extras) e.Tick(dt, real, default);

            if (flight.focusing) Score.NoteFocus(real);
            if (flight.focusing != wasFocusing) { Game.Audio.Play(flight.focusing ? Sfx.FocusIn : Sfx.FocusOut, 0.7f); if (flight.focusing) Haptics.Play(Haptic.Light); }
            if (flight.focusLocked && !wasLocked) { Game.Audio.Play(Sfx.FocusEmpty, 0.8f); Haptics.Play(Haptic.Failure); }
            Game.Clock.SetFocus(Arrow.Flying && flight.focusing);

            if (Arrow.Flying)
            {
                Vector2 v = Arrow.Velocity;
                float speed = v.magnitude;
                Vector2 lead = Vector2.ClampMagnitude(v * 0.32f, 9f);
                float size = Mathf.Lerp(9.5f, 13.5f, Mathf.InverseLerp(12f, 50f, speed)) * (flight.focusing ? 0.86f : 1f);
                Game.Cam.Want(Arrow.Position + lead, size, flight.focusing ? 0.1f : 0.16f);
                Director.WatchFlight(Arrow);
            }
            else
            {
                bool anyFlying = false;
                foreach (var e in _extras) if (e.Flying) { anyFlying = true; Game.Cam.Want(e.Position, 11f, 0.2f); break; }
                if (!anyFlying) EndShot();
            }
        }

        private void EndShot()
        {
            Game.Clock.SetFocus(false);
            if (_focusPromptOpen) { _focusPromptOpen = false; Prompt?.Invoke("focus", false); }
            float dist = Arrow.flight.distance;
            foreach (var e in _extras) dist = Mathf.Max(dist, e.flight.distance);
            Score.EndShot(dist);
            _poi = Arrow.Position;
            _poiUntil = Time.unscaledTime + 1.2f;
            SetState(Phase.Aftermath);
        }

        private void TickAftermath(float dt, float real)
        {
            TickClock(dt);
            Vector2 focus = Time.unscaledTime < _poiUntil ? _poi : (Arrow != null ? Arrow.Position : _poi);
            Game.Cam.Want(focus, 11f, 0.35f);

            // Wait for the consequences to finish playing out, within reason.
            bool calm = Level.IsCalm(Level.Complete ? 0.5f : 0.9f);
            bool minimum = _phaseTime > 0.9f;
            bool timeout = _phaseTime > 14f;
            if (!(minimum && (calm || timeout))) return;

            Recorder.EndShot(Score.stats.score - _shotScoreStart);

            if (Level.failed) { Lose(Level.failReason); return; }
            if (Level.Complete) { Win(); return; }
            if (Quiver.Count == 0) { Lose("Out of arrows."); return; }

            if (!Quiver.Contains(Selected)) Selected = Quiver[0];
            Archer.SetNocked(Selected, true);
            QuiverChanged?.Invoke();
            SetState(Phase.Aiming);
        }

        private void Win()
        {
            if (State == Phase.Won) return;
            Score.Finish(Quiver.Count, Elapsed);
            _wonAt = Time.unscaledTime;
            Game.Clock.SlowFor(0.4f, 0.8f);
            // A shower of gold over the last thing that mattered.
            Vector2 at = Time.unscaledTime < _poiUntil + 2f ? _poi : Game.Cam.Position;
            Game.Fx.Play(FxType.Stars, at + Vector2.up * 0.8f, 2.2f, default, new Color(1f, 0.85f, 0.35f));
            Game.Fx.Play(FxType.Ring, at, 2.6f, default, new Color(1f, 0.92f, 0.6f, 0.7f));
            Game.Cam.Punch(0.7f);
            Director.Verdict(true, at, null);
            Game.Audio.PlayMusic(null);
            Game.Audio.Sting("victory");
            Haptics.Play(Haptic.Success);
            SetState(Phase.Won);
        }

        private void Lose(string reason)
        {
            if (State == Phase.Lost) return;
            FailReason = string.IsNullOrEmpty(reason) ? "The contract fell through." : reason;
            Score.stats.arrowsLeft = Quiver.Count;
            Score.stats.time = Elapsed;
            Director.Verdict(false, Time.unscaledTime < _poiUntil ? _poi : Game.Cam.Position, FailReason);
            Game.Audio.Sting("defeat", 0.8f);
            Haptics.Play(Haptic.Failure);
            SetState(Phase.Lost);
        }

        private void TickEnded()
        {
            Game.Cam.Want(Time.unscaledTime < _poiUntil ? _poi : Game.Cam.Position, 11f, 0.5f);
            if (_finishedRaised || _phaseTime < Director.VerdictSeconds) return;
            _finishedRaised = true;
            Director.Release();
            Finished?.Invoke(State == Phase.Won);
        }

        private void OnScored(ScoreEvent e)
        {
            if (e.worldPos.x != 0f || e.worldPos.y != 0f)
            {
                if (e.tier >= 1 || Time.unscaledTime > _poiUntil) { _poi = e.worldPos.V(); _poiUntil = Time.unscaledTime + 1.6f; }
            }
            if (e.tier >= 2) { Game.Clock.SlowFor(0.3f, 0.45f); Game.Audio.Play(Sfx.ComboSting, 0.8f, 1f, 0f, 2); Haptics.Play(Haptic.Heavy); }
            else if (e.tier == 1) { Game.Audio.Play(Sfx.ComboSting, 0.6f, 1f, 0f, 0); }
        }

        private void OnObjectives()
        {
            // The last target dropping gets the kill-cam.
            if (!Level.Complete || State == Phase.Won) return;
            bool fresh = Time.unscaledTime - Level.DecisiveTime < 0.5f;
            Director.KillCam(fresh ? Level.DecisivePos : (Time.unscaledTime < _poiUntil ? _poi : ArrowPosition), fresh ? Level.DecisiveActor : null);
        }

        private void UpdateLoops()
        {
            bool flying = State == Phase.Flying && Arrow != null && Arrow.Flying;
            float speed = flying ? Arrow.flight.Speed : 0f;
            if (_whistle != null)
            {
                _whistle.volume = flying ? Mathf.Clamp01(speed / 45f) * 0.45f : 0f;
                _whistle.pitch = 0.7f + speed / 60f;
            }
            if (_focusLoop != null) _focusLoop.volume = Game.Clock.Focus01 * 0.5f;
        }

        /// <summary>Removes the level and everything belonging to this attempt.</summary>
        public void Teardown()
        {
            Game.Audio.StopLoop(_whistle);
            Game.Audio.StopLoop(_focusLoop);
            Game.Clock.ResetAll();
            Game.Cam.ClearBounds();
            if (Score != null) Score.Scored -= OnScored;
            if (Level != null) { Level.ObjectivesChanged -= OnObjectives; Level.Teardown(); }
            if (Game.Session == this) Game.Session = null;
            Destroy(gameObject);
        }
    }
}
