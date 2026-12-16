using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// Everything drawn over a mission. Kept deliberately sparse while aiming and flying: the
    /// quiver, the focus meter, objectives, and the score popping up where things happen.
    /// </summary>
    public sealed class Hud : UiScreen
    {
        private MissionSession _s;
        private Text _objectives, _timer, _score;
        private RectTransform _quiver, _focusRoot, _bossRoot, _promptRoot, _popups, _pauseRoot;
        private Image _focusFill, _bossFill;
        private Text _bossName;
        private Button _scout, _next, _pause;
        private int _scoreShown;
        private readonly List<(RectTransform rt, Actor a, float until)> _barks = new List<(RectTransform, Actor, float)>();
        private float _focusShown = 1f;
        private bool _left;

        // Feedback state.
        private RectTransform _objChip, _timerRt, _scoreRt;
        private Image _objChipImg, _bossLag;
        private int _objDone = -1, _lastSecond = -1, _scoreTarget;
        private float _scorePunch, _objFlash, _bossLagHold, _bossHp = 1f;
        private ArrowType _lastSelected = (ArrowType)(-1);
        private string _scoutLabel;
        private static readonly Color ChipColour = new Color(0.08f, 0.07f, 0.06f, 0.75f);
        private static readonly Color FocusBlue = new Color(0.45f, 0.85f, 1f);

        // Touch indicators: the slingshot pull while aiming, the thumbstick while steering.
        private RectTransform _gesture, _aimAnchor, _aimReach, _aimKnob, _aimBand, _steerRing, _steerKnob;
        private Image _aimKnobImg, _aimBandImg, _aimReachImg, _steerKnobImg, _steerRingImg;
        private Text _aimLabel;
        private int _aimPct = -1;
        private bool _aimCancel;

        protected override void Build()
        {
            _left = Game.Profile.data.settings.leftHanded;
            _gesture = UiKit.Rect(Root, "gesture");
            _gesture.gameObject.AddComponent<Canvas>(); // redrawn every frame while a finger is down
            BuildGestures();
            _popups = UiKit.Rect(Root, "popups");
            // Popups and speech bubbles move every frame: a nested canvas keeps that from re-batching the rest of the HUD.
            _popups.gameObject.AddComponent<Canvas>();
            _pause = UiKit.IconBtn(Root, "icon_pause", TogglePause, 104f);
            _pause.RT().At(0f, 1f, 24f, -20f, 104f, 104f);

            _objChipImg = UiKit.Frame(Root, "chip", 28, ChipColour);
            var obj = _objChip = _objChipImg.RT().At(0.5f, 1f, 0f, -20f, 760f, 84f);
            _objectives = UiKit.Txt(obj, "", 34, UiKit.Cream, Font3.Bold);
            _objectives.RT().Fill(24f, 0f, 24f, 0f);
            _timer = UiKit.Txt(Root, "", 40, UiKit.Gold, Font3.Bold);
            _timerRt = _timer.RT().At(0.5f, 1f, 0f, -110f, 300f, 60f);
            _timerRt.pivot = new Vector2(0.5f, 0.5f);
            _timerRt.anchoredPosition = new Vector2(0f, -140f);

            _score = UiKit.Txt(Root, "0", 54, UiKit.Cream, Font3.Title, TextAnchor.MiddleRight, true);
            _scoreRt = _score.RT().At(1f, 1f, -34f, -22f, 500f, 80f);
            _scoreRt.pivot = new Vector2(1f, 0.5f);
            _scoreRt.anchoredPosition = new Vector2(-34f, -62f);

            _quiver = UiKit.Rect(Root, "quiver").At(_left ? 1f : 0f, 0f, _left ? -24f : 24f, 24f, 700f, 130f);

            _focusRoot = UiKit.Rect(Root, "focus").At(0.5f, 0f, 0f, 36f, 640f, 70f);
            UiKit.Icon(_focusRoot, "icon_focus", 70f).RT().At(0f, 0.5f, -10f, 0f, 70f, 70f);
            _focusFill = UiKit.Bar(_focusRoot, new Color(0.45f, 0.85f, 1f));
            _focusFill.transform.parent.RT().Fill(70f, 18f, 0f, 18f);

            _bossRoot = UiKit.Rect(Root, "boss").At(0.5f, 1f, 0f, -180f, 900f, 90f);
            _bossName = UiKit.Txt(_bossRoot, "", 34, UiKit.Cream, Font3.Title, TextAnchor.MiddleCenter, true);
            _bossName.RT().At(0.5f, 1f, 0f, 0f, 900f, 44f);
            _bossFill = UiKit.Bar(_bossRoot, UiKit.Red);
            _bossFill.transform.parent.RT().At(0.5f, 0f, 0f, 0f, 860f, 36f);
            // A pale chip trails the health bar so each hit shows how much it took.
            _bossLag = UiKit.Img(_bossFill.transform.parent, _bossFill.sprite, new Color(1f, 0.92f, 0.75f, 0.9f), "lag");
            _bossLag.type = Image.Type.Filled;
            _bossLag.fillMethod = Image.FillMethod.Horizontal;
            _bossLag.preserveAspect = false;
            _bossLag.RT().Fill(4f, 4f, 4f, 4f);
            _bossLag.transform.SetSiblingIndex(0);
            _bossLag.fillAmount = _bossFill.fillAmount = 1f;
            _bossRoot.gameObject.SetActive(false);

            _scout = UiKit.Btn(Root, "Look", BtnStyle.Dark, ToggleScout, "icon_info", 30);
            _scout.RT().At(_left ? 0f : 1f, 0f, _left ? 24f : -24f, 24f, 220f, 100f);
            _next = UiKit.Btn(Root, "Next arrow", BtnStyle.Dark, () => _s?.SkipAftermath(), "icon_next", 30);
            _next.RT().At(_left ? 0f : 1f, 0f, _left ? 24f : -24f, 24f, 320f, 100f);

            _promptRoot = UiKit.Rect(Root, "prompt").At(0.5f, 0.62f, 0f, 0f, 1200f, 150f);
            _promptRoot.gameObject.SetActive(false);
        }

        private void BuildGestures()
        {
            var ring = SpriteBank.Fx("ring", 256);
            var dot = SpriteBank.Fx("dot", 64);
            var white = SpriteBank.WhiteSprite;

            _aimReachImg = UiKit.Img(_gesture, ring, UiKit.Cream.WithA(0.14f), "reach");
            _aimReach = _aimReachImg.RT();
            _aimBandImg = UiKit.Img(_gesture, white, UiKit.Cream.WithA(0.4f), "band");
            _aimBandImg.preserveAspect = false;
            _aimBand = _aimBandImg.RT();
            _aimBand.pivot = new Vector2(0f, 0.5f);
            _aimAnchor = UiKit.Img(_gesture, ring, UiKit.Cream.WithA(0.6f), "anchor").RT();
            _aimAnchor.sizeDelta = new Vector2(96f, 96f);
            _aimKnobImg = UiKit.Img(_gesture, dot, UiKit.Cream.WithA(0.85f), "knob");
            _aimKnob = _aimKnobImg.RT();
            _aimKnob.sizeDelta = new Vector2(64f, 64f);
            _aimLabel = UiKit.Txt(_gesture, "", 30, UiKit.Cream, Font3.Bold, TextAnchor.MiddleCenter, true);
            _aimLabel.RT().sizeDelta = new Vector2(420f, 50f);

            _steerRingImg = UiKit.Img(_gesture, ring, FocusBlue.WithA(0.35f), "steerRing");
            _steerRing = _steerRingImg.RT();
            _steerKnobImg = UiKit.Img(_gesture, dot, FocusBlue.WithA(0.8f), "steerKnob");
            _steerKnob = _steerKnobImg.RT();
            _steerKnob.sizeDelta = new Vector2(84f, 84f);
            ShowAim(false);
            ShowSteer(false);
        }

        private void ShowAim(bool on)
        {
            if (_aimAnchor.gameObject.activeSelf == on) return;
            _aimReach.gameObject.SetActive(on); _aimBand.gameObject.SetActive(on); _aimAnchor.gameObject.SetActive(on);
            _aimKnob.gameObject.SetActive(on); _aimLabel.gameObject.SetActive(on);
            _aimPct = -1;
        }

        private void ShowSteer(bool on)
        {
            if (_steerRing.gameObject.activeSelf == on) return;
            _steerRing.gameObject.SetActive(on); _steerKnob.gameObject.SetActive(on);
        }

        /// <summary>Screen pixels to this HUD's reference units.</summary>
        private static float ScreenToUnits(float px) => px / Mathf.Max(0.01f, UiKit.Canvas.scaleFactor);

        private Vector2 LocalOf(Vector2 screen)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_gesture, screen, null, out var local);
            return local;
        }

        private static void Centre(RectTransform rt, Vector2 local)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = local;
        }

        private void UpdateGestures()
        {
            var archer = _s.Archer;
            bool aiming = _s.State == Phase.Aiming && archer != null && archer.Aiming && !_s.Paused;
            ShowAim(aiming);
            if (aiming)
            {
                Vector2 a = LocalOf(archer.PullStart), b = LocalOf(Pointer.Pos);
                bool drawn = archer.Drawn, full = archer.Draw01 >= 0.999f;
                float reach = ScreenToUnits(Balance.FullDraw * Screen.height) * 2f;
                Centre(_aimAnchor, a);
                Centre(_aimReach, a);
                _aimReach.sizeDelta = new Vector2(reach, reach);
                Centre(_aimKnob, b);
                Vector2 d = b - a;
                Centre(_aimBand, a);
                _aimBand.sizeDelta = new Vector2(d.magnitude, full ? 8f : 5f);
                _aimBand.localRotation = Quaternion.Euler(0f, 0f, U.Angle(d));
                Color tone = !drawn ? UiKit.Muted : full ? UiKit.Gold : UiKit.Cream;
                float pulse = full ? 1f + Mathf.Sin(Time.unscaledTime * 14f) * 0.12f : 1f;
                _aimKnob.localScale = new Vector3(pulse, pulse, 1f);
                _aimKnobImg.color = tone.WithA(0.9f);
                _aimBandImg.color = tone.WithA(drawn ? 0.45f : 0.25f);
                _aimReachImg.color = (full ? UiKit.Gold : UiKit.Cream).WithA(full ? 0.35f : 0.14f);
                // The label sits on the side of the anchor away from the finger, so the thumb never hides it.
                Vector2 away = d.sqrMagnitude > 1f ? -d.normalized : Vector2.up;
                Centre(_aimLabel.rectTransform, a + away * 90f + Vector2.up * 10f);
                int pct = Mathf.RoundToInt(archer.Draw01 * 100f);
                if (pct != _aimPct || drawn == _aimCancel)
                {
                    _aimPct = pct;
                    _aimCancel = !drawn;
                    _aimLabel.text = drawn ? (full ? "Full draw" : pct + "%") : "Release to cancel";
                    _aimLabel.color = drawn ? (full ? UiKit.Gold : UiKit.Cream) : UiKit.Cream.WithA(0.7f);
                }
            }

            bool steering = _s.Steering;
            ShowSteer(steering);
            if (steering)
            {
                // Full deflection comes sooner at higher sensitivity; the ring shows where it is.
                float radius = ScreenToUnits(MissionSession.SteerRadius / Mathf.Max(0.25f, Game.Profile.data.settings.steerSensitivity));
                Vector2 o = LocalOf(_s.SteerOrigin), p = LocalOf(Pointer.Pos);
                Vector2 off = Vector2.ClampMagnitude(p - o, radius);
                Centre(_steerRing, o);
                _steerRing.sizeDelta = new Vector2(radius * 2f, radius * 2f);
                Centre(_steerKnob, o + off);
                Color c = _s.FocusLocked ? UiKit.Red : FocusBlue;
                _steerRingImg.color = c.WithA(0.3f);
                _steerKnobImg.color = c.WithA(0.85f);
            }
        }

        public void Bind(MissionSession s)
        {
            _s = s;
            s.StateChanged += OnState;
            s.QuiverChanged += BuildQuiver;
            s.Prompt += OnPrompt;
            s.Score.Scored += OnScored;
            s.Level.Barked += OnBark;
            s.Level.BossTaunt += OnTaunt;
            s.Level.ObjectivesChanged += UpdateObjectives;
            if (s.Level.boss != null) { _bossRoot.gameObject.SetActive(true); _bossName.text = s.Level.boss.Info.name; }
            BuildQuiver();
            UpdateObjectives();
            BuildWind();
            OnState();
            TitleCard();
        }

        private void OnDestroy()
        {
            if (_s == null) return;
            _s.StateChanged -= OnState;
            _s.QuiverChanged -= BuildQuiver;
            _s.Prompt -= OnPrompt;
            if (_s.Score != null) _s.Score.Scored -= OnScored;
            if (_s.Level != null) { _s.Level.Barked -= OnBark; _s.Level.BossTaunt -= OnTaunt; _s.Level.ObjectivesChanged -= UpdateObjectives; }
        }

        private void TitleCard()
        {
            var card = UiKit.Rect(Root, "titlecard").At(0.5f, 0.66f, 0f, 0f, 1600f, 220f);
            var cg = card.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            UiKit.Title(card, _s.Mission.title, 92).RT().At(0.5f, 1f, 0f, 0f, 1600f, 120f);
            UiKit.Txt(card, Objectives.DescribePrimary(_s.Mission), 40, UiKit.Cream, Font3.Bold, TextAnchor.MiddleCenter, true).RT().At(0.5f, 0f, 0f, 20f, 1500f, 70f);
            cg.alpha = 0f;
            Runner.Tween(0.4f, k => { if (cg != null) cg.alpha = k; });
            Runner.After(2.6f, () => Runner.Tween(0.6f, k => { if (cg != null) cg.alpha = 1f - k; }, () => { if (card != null) Destroy(card.gameObject); }));
        }

        // ------------------------------------------------------------------ state
        private void OnState()
        {
            if (_s == null) return;
            var st = _s.State;
            bool playing = st == Phase.Aiming || st == Phase.Flying || st == Phase.Aftermath;
            _quiver.gameObject.SetActive(st == Phase.Aiming || st == Phase.Intro);
            _focusRoot.gameObject.SetActive(st == Phase.Flying);
            _scout.gameObject.SetActive(st == Phase.Aiming);
            _next.gameObject.SetActive(false);
            _pause.gameObject.SetActive(playing || st == Phase.Intro);
            if (st != Phase.Aiming && _s.Scouting) _s.SetScouting(false);
            if (_s.Paused && _pauseRoot == null) ShowPause();
        }

        private void BuildQuiver()
        {
            foreach (Transform c in _quiver) Destroy(c.gameObject);
            if (_s == null) return;
            var types = new List<ArrowType>();
            foreach (var t in _s.Quiver) if (!types.Contains(t)) types.Add(t);
            types.Sort();
            float x = 0f;
            foreach (var t in types)
            {
                var type = t;
                bool sel = _s.Selected == t;
                var b = UiKit.Btn(_quiver, null, sel ? BtnStyle.Gold : BtnStyle.Dark, () => _s.Select(type));
                b.RT().At(_left ? 1f : 0f, 0.5f, _left ? -x : x, 0f, sel ? 130f : 112f, sel ? 130f : 112f);
                if (sel && _lastSelected != t) UiKit.Pop(b.RT(), 0.25f);
                UiKit.Icon(b.transform, "icon_arrow_" + Balance.Arrow(t).id, 80f).RT().At(0.5f, 0.5f, 0f, 6f, sel ? 86f : 72f, sel ? 86f : 72f);
                UiKit.Txt(b.transform, "×" + _s.Count(t), 30, sel ? UiKit.Ink : UiKit.Cream, Font3.Bold, TextAnchor.LowerRight).RT().Fill(0f, 6f, 12f, 0f);
                x += (sel ? 130f : 112f) + 14f;
            }
            if (types.Count == 0) UiKit.Txt(_quiver, "Quiver empty", 34, UiKit.Red, Font3.Bold, _left ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft).RT().Fill();
            else if (_s.Quiver.Count == 1)
            {
                // Make the last arrow feel like the last arrow.
                var warn = UiKit.Txt(_quiver, "Last arrow", 32, U.Hex("FF7A6E"), Font3.Bold, _left ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft, true);
                var wr = warn.RT().At(_left ? 1f : 0f, 0.5f, _left ? -(x + 6f) : x + 6f, 0f, 260f, 60f);
                wr.gameObject.AddComponent<Pulse>().amount = 0.06f;
            }
            _lastSelected = _s.Selected;
        }

        /// <summary>A small vane under the score showing the level's prevailing wind.</summary>
        private void BuildWind()
        {
            Vector2 w = _s.Mission.wind.V() + _s.Rules.extraWind;
            if (w.magnitude < 0.5f) return;
            var chip = UiKit.Frame(Root, "chip", 28, new Color(0.08f, 0.07f, 0.06f, 0.7f)).RT().At(1f, 1f, -34f, -110f, 230f, 70f);
            var arrow = UiKit.Img(chip, SpriteBank.Get("Gear/arrow_standard", 0.5f, 0.5f, 100f, 128, 32), UiKit.Cream, "vane");
            arrow.RT().At(0f, 0.5f, 60f, 0f, 96f, 24f);
            arrow.RT().localRotation = Quaternion.Euler(0f, 0f, U.Angle(w));
            string strength = w.magnitude < 3f ? "Breeze" : w.magnitude < 6f ? "Wind" : "Gale";
            UiKit.Txt(chip, strength, 28, UiKit.Cream, Font3.Bold, TextAnchor.MiddleRight).RT().Fill(110f, 0f, 20f, 0f);
        }

        private void UpdateObjectives()
        {
            if (_s == null || _s.Level == null) return;
            var l = _s.Level;
            var parts = new List<string>(3);
            if (l.targetsTotal > 0) parts.Add((l.targetsTotal - l.targetsLeft) + "/" + l.targetsTotal + (l.boss != null && l.targetsTotal == 1 ? " boss" : " targets"));
            if (l.captivesTotal > 0) parts.Add((l.captivesTotal - l.captivesLeft) + "/" + l.captivesTotal + " freed");
            if (l.objectivesTotal > 0) parts.Add((l.objectivesTotal - l.objectivesLeft) + "/" + l.objectivesTotal + " objectives");
            _objectives.text = string.Join("   ·   ", parts.ToArray());

            // Celebrate progress: the chip pops and glows green for a moment.
            int done = (l.targetsTotal - l.targetsLeft) + (l.captivesTotal - l.captivesLeft) + (l.objectivesTotal - l.objectivesLeft);
            if (_objDone >= 0 && done > _objDone)
            {
                _objFlash = 1f;
                UiKit.Pop(_objChip, 0.32f);
                Game.Audio.Play(Sfx.UiEquip, 0.5f, 1.25f);
            }
            _objDone = done;
        }

        // ------------------------------------------------------------------ per frame
        private void Update()
        {
            if (_s == null) return;
            float rdt = Time.unscaledDeltaTime;
            int target = _s.Score.stats.score;
            if (target != _scoreTarget)
            {
                // Each new award gives the score a punch as it starts counting up.
                if (target > _scoreTarget) _scorePunch = 1f;
                _scoreTarget = target;
            }
            if (_scoreShown != target)
            {
                _scoreShown = (int)Mathf.MoveTowards(_scoreShown, target, Mathf.Max(1f, Mathf.Abs(target - _scoreShown) * 10f * rdt));
                _score.text = _scoreShown.ToString("N0");
            }
            if (_scorePunch > 0f)
            {
                _scorePunch = Mathf.MoveTowards(_scorePunch, 0f, rdt * 4f);
                float k = 1f + 0.18f * _scorePunch * _scorePunch;
                _scoreRt.localScale = new Vector3(k, k, 1f);
                _score.color = Color.Lerp(UiKit.Cream, UiKit.Gold, _scorePunch);
            }
            if (_s.TimeLimit > 0f)
            {
                float left = _s.TimeLeft;
                int second = Mathf.CeilToInt(left);
                if (second != _lastSecond)
                {
                    _lastSecond = second;
                    _timer.text = U.TimeText(left);
                    // The last ten seconds each land with a thump.
                    if (left < 10f && left > 0f) UiKit.Pop(_timerRt, 0.3f);
                }
                Color tc = left < 10f ? Color.Lerp(UiKit.Red, UiKit.Cream, Mathf.PingPong(Time.unscaledTime * 3f, 1f)) : UiKit.Gold;
                if (_timer.color != tc) _timer.color = tc;
            }
            else if (_lastSecond != -1) { _lastSecond = -1; _timer.text = ""; }

            if (_s.State == Phase.Flying)
            {
                _focusShown = Mathf.Lerp(_focusShown, _s.Focus01, U.Damp(14f, rdt));
                _focusFill.fillAmount = _focusShown;
                Color fc = FocusBlue;
                if (_s.FocusLocked) fc = Color.Lerp(UiKit.Red, new Color(0.6f, 0.3f, 0.3f), Mathf.PingPong(Time.unscaledTime * 4f, 1f));
                else if (_focusShown < 0.25f) fc = Color.Lerp(FocusBlue, UiKit.Gold, Mathf.PingPong(Time.unscaledTime * 5f, 1f)); // running low
                _focusFill.color = fc;
            }
            if (_objFlash > 0f)
            {
                _objFlash = Mathf.MoveTowards(_objFlash, 0f, rdt * 1.6f);
                _objChipImg.color = Color.Lerp(ChipColour, new Color(0.22f, 0.5f, 0.18f, 0.9f), _objFlash);
            }
            UpdateGestures();
            if (_s.State == Phase.Aftermath)
            {
                // Offer to skip the wait once the shot has had a moment to land.
                bool show = _s.ShotsFired > 0 && Time.unscaledTime > _aftermathFrom + 1.5f;
                if (show != _next.gameObject.activeSelf) _next.gameObject.SetActive(show);
            }
            else _aftermathFrom = Time.unscaledTime;

            if (_s.Level.boss != null)
            {
                float hp = _s.Level.boss.Health01;
                if (hp < _bossHp - 0.0001f) _bossLagHold = 0.6f;
                _bossHp = hp;
                _bossFill.fillAmount = Mathf.Lerp(_bossFill.fillAmount, hp, U.Damp(14f, rdt));
                _bossLagHold -= rdt;
                if (_bossLagHold <= 0f) _bossLag.fillAmount = Mathf.MoveTowards(_bossLag.fillAmount, _bossFill.fillAmount, rdt * 0.6f);
                if (_bossLag.fillAmount < _bossFill.fillAmount) _bossLag.fillAmount = _bossFill.fillAmount;
            }
            string scout = _s.Scouting ? "Back" : "Look";
            if (!ReferenceEquals(scout, _scoutLabel)) { _scoutLabel = scout; _scout.SetLabel(scout); }

            for (int i = _barks.Count - 1; i >= 0; i--)
            {
                var (rt, actor, until) = _barks[i];
                if (rt == null || actor == null || Time.unscaledTime > until) { if (rt != null) Destroy(rt.gameObject); _barks.RemoveAt(i); continue; }
                Place(rt, actor.Position + Vector2.up * (actor.rig.height * actor.Info.scale + 1.2f));
            }
        }

        private float _aftermathFrom;

        private bool Place(RectTransform rt, Vector2 world)
        {
            Vector2 screen = Game.Cam.WorldToScreen(world);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(Root, screen, null, out var local);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = local;
            return screen.x > -100 && screen.x < Screen.width + 100 && screen.y > -100 && screen.y < Screen.height + 100;
        }

        // ------------------------------------------------------------------ events
        private void OnScored(ScoreEvent e)
        {
            if (e.points == 0) return;
            bool world = e.worldPos.x != 0f || e.worldPos.y != 0f;
            var rt = UiKit.Rect(_popups, "popup");
            rt.sizeDelta = new Vector2(900f, 120f);
            int size = e.tier >= 2 ? 52 : e.tier == 1 ? 42 : 32;
            Color c = e.points < 0 ? UiKit.Red : e.tier >= 2 ? new Color(1f, 0.85f, 0.35f) : e.tier == 1 ? UiKit.Gold : UiKit.Cream;
            var t = UiKit.Title(rt, (e.points > 0 ? "+" : "") + e.points.ToString("N0") + "\n<size=" + (size * 0.62f).ToString("0") + ">" + e.label + "</size>", size, c);
            t.RT().Fill();
            if (world) Place(rt, e.worldPos.V());
            else rt.At(0.5f, 0.6f, 0f, 0f, 900f, 120f);
            Vector2 start = rt.anchoredPosition;
            rt.localScale = Vector3.one * 0.6f;
            var cg = rt.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            Runner.Tween(1.5f, k =>
            {
                if (rt == null) return;
                rt.anchoredPosition = start + new Vector2(0f, 120f * k);
                rt.localScale = Vector3.one * (k < 0.15f ? Mathf.Lerp(0.6f, 1.15f, k / 0.15f) : Mathf.Lerp(1.15f, 1f, (k - 0.15f) * 4f));
                cg.alpha = k > 0.7f ? 1f - (k - 0.7f) / 0.3f : 1f;
            }, () => { if (rt != null) Destroy(rt.gameObject); }, false);
        }

        private void OnBark(Actor a, string line)
        {
            if (a == null || !Game.Cam.IsVisible(a.Position, 2f) || _barks.Count >= 3) return;
            var bubble = UiKit.Frame(_popups, "tooltip", 20);
            var rt = bubble.RT();
            rt.sizeDelta = new Vector2(Mathf.Clamp(line.Length * 17f + 60f, 220f, 620f), line.Length > 34 ? 130f : 90f);
            UiKit.Txt(rt, line, 28, UiKit.Ink, Font3.Body).RT().Fill(18f, 8f, 18f, 8f);
            UiKit.Pop(rt, 0.2f);
            _barks.Add((rt, a, Time.unscaledTime + 2.8f));
        }

        private void OnTaunt(string line)
        {
            var banner = UiKit.Frame(Root, "panel_dark", 32).RT().At(0.5f, 1f, 0f, -290f, 1300f, 120f);
            UiKit.Txt(banner, "<b>" + (_s.Level.boss != null ? _s.Level.boss.Info.name : "") + ":</b> “" + line + "”", 34, UiKit.Cream, Font3.Body).RT().Fill(30f, 6f, 30f, 6f);
            UiKit.Pop(banner);
            Runner.After(3.4f, () => { if (banner != null) Destroy(banner.gameObject); });
        }

        private void OnPrompt(string key, bool on)
        {
            foreach (Transform c in _promptRoot) Destroy(c.gameObject);
            _promptRoot.gameObject.SetActive(on);
            if (!on) return;
            string text;
            switch (key)
            {
                case "aim": text = "Drag back anywhere to draw · release to loose"; break;
                case "focus": text = "<b>Hold</b> the screen to slow time\n<b>Drag</b> to steer · <b>let go</b> to carry on"; break;
                case "ropes": text = "Ropes can be cut · look up"; break;
                case "specials": text = "Special arrows are in your quiver · tap one to nock it"; break;
                default: text = key; break;
            }
            var f = UiKit.Frame(_promptRoot, "panel_dark", 32);
            f.RT().Fill();
            UiKit.Txt(f.transform, text, 42, UiKit.Cream, Font3.Bold).RT().Fill(30f, 10f, 30f, 10f);
            var chevron = UiKit.Img(_promptRoot, SpriteBank.Fx("target_marker", 64), UiKit.Gold, "chevron");
            chevron.RT().At(0.5f, 0f, 0f, -70f, 70f, 70f);
            chevron.gameObject.AddComponent<Pulse>().amount = 0.15f;
            UiKit.Pop(_promptRoot);
        }

        // ------------------------------------------------------------------ controls
        private void ToggleScout()
        {
            if (_s == null) return;
            _s.SetScouting(!_s.Scouting);
        }

        public void TogglePause()
        {
            if (_s == null) return;
            if (_pauseRoot != null) { Resume(); return; }
            if (_s.State == Phase.Won || _s.State == Phase.Lost || _s.State == Phase.Loading) return;
            _s.SetPaused(true);
            ShowPause();
        }

        private void Resume()
        {
            if (_pauseRoot != null) Destroy(_pauseRoot.gameObject);
            _pauseRoot = null;
            _s.SetPaused(false);
        }

        private void ShowPause()
        {
            if (_pauseRoot != null) return;
            _pauseRoot = UiKit.Rect(Root, "pause");
            UiKit.Dim(_pauseRoot, 0.7f);
            var panel = UiKit.Frame(_pauseRoot, "panel", 32).RT().At(0.5f, 0.5f, 0f, 0f, 1200f, 800f);
            UiKit.Pop(panel);
            UiKit.Title(panel, "Paused", 76).RT().At(0.5f, 1f, 0f, -30f, 900f, 100f);
            var m = _s.Mission;
            string opts = "";
            foreach (var o in m.optionals) opts += "☆ " + Objectives.Describe(o) + "\n";
            UiKit.Txt(panel, "<b>" + m.title + "</b>\n" + Objectives.DescribePrimary(m) + "\n\n" + opts + "\n<i>" + m.hint + "</i>", 32, UiKit.Ink, Font3.Body, TextAnchor.UpperCenter).RT().Fill(70f, 220f, 70f, 140f);
            UiKit.Btn(panel, "Resume", BtnStyle.Gold, Resume, "icon_play", 40).RT().At(0.5f, 0f, -380f, 50f, 340f, 130f);
            UiKit.Btn(panel, "Restart", BtnStyle.Wood, () => { Resume(); Game.Flow.Retry(); }, "icon_retry", 36).RT().At(0.5f, 0f, 0f, 50f, 340f, 130f);
            UiKit.Btn(panel, "Leave", BtnStyle.Red, () => { Resume(); Game.Flow.Quit(); }, "icon_home", 36).RT().At(0.5f, 0f, 380f, 50f, 340f, 130f);
            UiKit.IconBtn(panel, "icon_settings", () => UiKit.Modal("Sound", null, ("Music " + (Game.Profile.data.settings.music > 0f ? "off" : "on"), BtnStyle.Wood, () => { var st = Game.Profile.data.settings; st.music = st.music > 0f ? 0f : 0.7f; Game.ApplySettings(); }), ("Effects " + (Game.Profile.data.settings.sfx > 0f ? "off" : "on"), BtnStyle.Wood, () => { var st = Game.Profile.data.settings; st.sfx = st.sfx > 0f ? 0f : 0.9f; Game.ApplySettings(); })), 90f).RT().At(1f, 1f, -24f, -24f, 90f, 90f);
        }
    }
}
