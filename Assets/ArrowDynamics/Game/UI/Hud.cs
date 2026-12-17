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
        private static readonly Color ChipColour = UiKit.Glass;
        private static readonly Color FocusBlue = new Color(0.45f, 0.85f, 1f);

        // Touch indicators: the slingshot pull while aiming, the thumbstick while steering.
        private RectTransform _gesture, _aimAnchor, _aimReach, _aimKnob, _aimBand, _steerRing, _steerKnob;
        private Image _aimKnobImg, _aimBandImg, _aimReachImg, _steerKnobImg, _steerRingImg;
        private Text _aimLabel;
        private int _aimPct = -1;
        private bool _aimCancel;

        // Cinema: letterbox bars and titles live on the full-screen layer so the bars reach under
        // notches; the gauges and buttons sit in one group so the director can fade them away.
        private RectTransform _chrome, _cine, _barTop, _barBottom, _captions;
        private CanvasGroup _chromeGroup, _pauseGroup, _cineGroup;
        private Text _skipHint;
        private float _barsShown = -1f, _hudShown = -1f;
        private readonly List<(RectTransform rt, CaptionKind kind)> _caps = new List<(RectTransform, CaptionKind)>();
        private const float BarFraction = 0.105f;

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
            _pauseGroup = _pause.gameObject.AddComponent<CanvasGroup>();
            _chrome = UiKit.Rect(Root, "chrome");
            _chromeGroup = _chrome.gameObject.AddComponent<CanvasGroup>();
            BuildCinema();

            _objChipImg = UiKit.Frame(_chrome, "chip", 28, ChipColour);
            var obj = _objChip = _objChipImg.RT().At(0.5f, 1f, 0f, -20f, 760f, 84f);
            _objectives = UiKit.Txt(obj, "", 34, UiKit.Cream, Font3.Bold);
            _objectives.RT().Fill(24f, 0f, 24f, 0f);
            _timer = UiKit.Txt(_chrome, "", 40, UiKit.Gold, Font3.Bold);
            _timerRt = _timer.RT().At(0.5f, 1f, 0f, -110f, 300f, 60f);
            _timerRt.pivot = new Vector2(0.5f, 0.5f);
            _timerRt.anchoredPosition = new Vector2(0f, -140f);

            _score = UiKit.Txt(_chrome, "0", 54, UiKit.Cream, Font3.Title, TextAnchor.MiddleRight, true);
            _scoreRt = _score.RT().At(1f, 1f, -34f, -22f, 500f, 80f);
            _scoreRt.pivot = new Vector2(1f, 0.5f);
            _scoreRt.anchoredPosition = new Vector2(-34f, -62f);

            _quiver = UiKit.Rect(_chrome, "quiver").At(_left ? 1f : 0f, 0f, _left ? -24f : 24f, 24f, 700f, 130f);

            _focusRoot = UiKit.Rect(_chrome, "focus").At(0.5f, 0f, 0f, 36f, 640f, 70f);
            UiKit.Icon(_focusRoot, "icon_focus", 70f).RT().At(0f, 0.5f, -10f, 0f, 70f, 70f);
            _focusFill = UiKit.Bar(_focusRoot, new Color(0.45f, 0.85f, 1f));
            _focusFill.transform.parent.RT().Fill(70f, 18f, 0f, 18f);

            _bossRoot = UiKit.Rect(_chrome, "boss").At(0.5f, 1f, 0f, -180f, 900f, 90f);
            _bossName = UiKit.Txt(_bossRoot, "", 34, UiKit.Cream, Font3.Title, TextAnchor.MiddleCenter, true);
            _bossName.RT().At(0.5f, 1f, 0f, 0f, 900f, 44f);
            _bossFill = UiKit.Bar(_bossRoot, UiKit.Coral);
            _bossFill.transform.parent.RT().At(0.5f, 0f, 0f, 4f, 860f, 26f);
            // A pale capsule trails the health bar so each hit shows how much it took.
            _bossLag = UiKit.BarFill(_bossFill.transform.parent, new Color(1f, 0.92f, 0.8f, 0.85f), "lag");
            _bossLag.transform.SetSiblingIndex(0);
            _bossLag.fillAmount = _bossFill.fillAmount = 1f;
            _bossRoot.gameObject.SetActive(false);

            _scout = UiKit.Btn(_chrome, "Look", BtnStyle.Dark, ToggleScout, "icon_info", 30);
            _scout.RT().At(_left ? 0f : 1f, 0f, _left ? 24f : -24f, 24f, 220f, 100f);
            _next = UiKit.Btn(_chrome, "Next arrow", BtnStyle.Dark, () => _s?.SkipAftermath(), "icon_next", 30);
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
            s.Director.Attach(ShowCaption, CutCaptions);
            UpdateCinema();
        }

        private void OnDestroy()
        {
            if (_cine != null) Destroy(_cine.gameObject);
            if (_s == null) return;
            if (_s.Director != null) _s.Director.Detach();
            _s.StateChanged -= OnState;
            _s.QuiverChanged -= BuildQuiver;
            _s.Prompt -= OnPrompt;
            if (_s.Score != null) _s.Score.Scored -= OnScored;
            if (_s.Level != null) { _s.Level.Barked -= OnBark; _s.Level.BossTaunt -= OnTaunt; _s.Level.ObjectivesChanged -= UpdateObjectives; }
        }

        // ------------------------------------------------------------------ cinema
        private void BuildCinema()
        {
            _cine = UiKit.Rect(UiKit.Full, "cinema");
            // Its own canvas: the bars move while the rest of the HUD sits still.
            _cine.gameObject.AddComponent<Canvas>();
            _cineGroup = _cine.gameObject.AddComponent<CanvasGroup>();
            _cineGroup.blocksRaycasts = false;
            _barTop = UiKit.Block(_cine, Color.black, "barTop").RT();
            _barTop.anchorMin = new Vector2(0f, 1f); _barTop.anchorMax = Vector2.one; _barTop.pivot = new Vector2(0.5f, 1f);
            _barBottom = UiKit.Block(_cine, Color.black, "barBottom").RT();
            _barBottom.anchorMin = Vector2.zero; _barBottom.anchorMax = new Vector2(1f, 0f); _barBottom.pivot = new Vector2(0.5f, 0f);
            _barTop.anchoredPosition = _barBottom.anchoredPosition = Vector2.zero;

            // Titles keep to the safe area even though the bars do not.
            _captions = UiKit.Rect(_cine, "captions");
            _captions.anchorMin = UiKit.Root.anchorMin;
            _captions.anchorMax = UiKit.Root.anchorMax;
            _captions.offsetMin = _captions.offsetMax = Vector2.zero;
            _skipHint = UiKit.Txt(_captions, "Tap to skip", 26, UiKit.Cream.WithA(0.55f), Font3.Bold, TextAnchor.MiddleRight);
            _skipHint.RT().At(1f, 0f, -40f, 30f, 360f, 50f);
        }

        private void UpdateCinema()
        {
            var d = _s.Director;
            if (d == null) return;
            float bars = d.Bars01;
            if (!Mathf.Approximately(bars, _barsShown))
            {
                _barsShown = bars;
                float h = UiKit.Full.rect.height * BarFraction * bars;
                _barTop.sizeDelta = _barBottom.sizeDelta = new Vector2(0f, h);
                bool on = bars > 0.001f;
                if (_barTop.gameObject.activeSelf != on) { _barTop.gameObject.SetActive(on); _barBottom.gameObject.SetActive(on); }
            }
            float hud = d.Hud01;
            if (!Mathf.Approximately(hud, _hudShown))
            {
                _hudShown = hud;
                _chromeGroup.alpha = hud;
                _chromeGroup.interactable = _chromeGroup.blocksRaycasts = hud > 0.6f;
                _pauseGroup.alpha = Mathf.Lerp(0.4f, 1f, hud);
            }
            // Follow the screen's own open and close fades.
            if (!Mathf.Approximately(_cineGroup.alpha, Group.alpha)) _cineGroup.alpha = Group.alpha;
            bool hint = d.InIntro && bars > 0.5f;
            if (_skipHint.gameObject.activeSelf != hint) _skipHint.gameObject.SetActive(hint);
        }

        /// <summary>Letter-spaced capitals for kickers, the way film titles set them.</summary>
        private static string Spaced(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new System.Text.StringBuilder(s.Length * 2);
            foreach (char ch in s)
            {
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(ch);
            }
            return sb.ToString();
        }

        private void ShowCaption(Caption c)
        {
            if (_captions == null) return;
            RectTransform rt;
            switch (c.kind)
            {
                case CaptionKind.Cast: rt = CastCard(c); break;
                case CaptionKind.Boss: rt = BossCard(c); break;
                case CaptionKind.Verdict: rt = VerdictCard(c); break;
                default: rt = ChapterCard(c); break;
            }
            _caps.Add((rt, c.kind));
            float life = Mathf.Max(0.6f, c.seconds);
            Runner.After(life, () => FadeCaption(rt, 0.45f));
        }

        private void FadeCaption(RectTransform rt, float seconds)
        {
            if (rt == null) return;
            var cg = rt.GetComponent<CanvasGroup>();
            float from = cg != null ? cg.alpha : 1f;
            for (int i = _caps.Count - 1; i >= 0; i--) if (_caps[i].rt == rt) _caps.RemoveAt(i);
            Runner.Tween(seconds, k => { if (cg != null) cg.alpha = from * (1f - k); }, () => { if (rt != null) Destroy(rt.gameObject); });
        }

        private void CutCaptions(bool all)
        {
            for (int i = _caps.Count - 1; i >= 0; i--)
                if (all || _caps[i].kind != CaptionKind.Chapter) FadeCaption(_caps[i].rt, 0.2f);
        }

        /// <summary>Big titles shrink to stay on one line rather than wrap into the line below.</summary>
        private static Text OneLine(Text t, int min)
        {
            t.resizeTextForBestFit = true;
            t.resizeTextMaxSize = t.fontSize;
            t.resizeTextMinSize = min;
            return t;
        }

        private static CanvasGroup Faded(RectTransform rt)
        {
            var cg = rt.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            cg.alpha = 0f;
            return cg;
        }

        /// <summary>Gold rules either side of a kicker, drawn outwards.</summary>
        private static void Rules(RectTransform parent, Text kicker, float y, Color colour, float length = 170f)
        {
            float half = Mathf.Min(kicker.preferredWidth, 1200f) * 0.5f + 28f;
            for (int side = -1; side <= 1; side += 2)
            {
                var rule = UiKit.Block(parent, colour, "rule").RT();
                rule.anchorMin = rule.anchorMax = new Vector2(0.5f, 1f);
                rule.pivot = new Vector2(side < 0 ? 1f : 0f, 0.5f);
                rule.anchoredPosition = new Vector2(side * half, y);
                rule.sizeDelta = new Vector2(0f, 3f);
                Runner.Tween(0.7f, k => { if (rule != null) rule.sizeDelta = new Vector2(length * k, 3f); }, null, false);
            }
        }

        private RectTransform ChapterCard(Caption c)
        {
            // Over an establishing shot the title sits in the sky; under a close-up, below the subject.
            var rt = c.low ? UiKit.Rect(_captions, "chapter").At(0.5f, 0f, 0f, 150f, 1700f, 250f)
                           : UiKit.Rect(_captions, "chapter").At(0.5f, 1f, 0f, -170f, 1700f, 250f);
            var cg = Faded(rt);
            var kicker = UiKit.Txt(rt, Spaced(c.kicker), 28, UiKit.Gold, Font3.Bold, TextAnchor.MiddleCenter, true);
            kicker.RT().At(0.5f, 1f, 0f, 0f, 1500f, 40f);
            kicker.horizontalOverflow = HorizontalWrapMode.Overflow;
            Rules(rt, kicker, -20f, UiKit.Gold.WithA(0.85f));
            var title = OneLine(UiKit.CineTitle(rt, c.title, 96, UiKit.Cream), 56);
            var tr = title.RT().At(0.5f, 1f, 0f, -48f, 1600f, 120f);
            if (!string.IsNullOrEmpty(c.line))
                UiKit.Txt(rt, c.line, 36, UiKit.Cream, Font3.Bold, TextAnchor.MiddleCenter, true).RT().At(0.5f, 1f, 0f, -172f, 1500f, 60f);
            // Fade up, while the title settles slowly from a touch too large: the way film titles land.
            Runner.Tween(0.6f, k => { if (cg != null) cg.alpha = k; });
            Runner.Tween(1.6f, k => { if (tr != null) tr.localScale = Vector3.one * Mathf.Lerp(1.06f, 1f, 1f - (1f - k) * (1f - k)); }, null, false);
            return rt;
        }

        private RectTransform CastCard(Caption c)
        {
            var rt = UiKit.Rect(_captions, "cast").At(0f, 0f, 100f, 150f, 1100f, 210f);
            var cg = Faded(rt);
            var bar = UiKit.Block(rt, UiKit.Gold, "bar").RT();
            bar.anchorMin = bar.anchorMax = bar.pivot = new Vector2(0f, 0f);
            bar.anchoredPosition = new Vector2(0f, 10f);
            bar.sizeDelta = new Vector2(7f, 0f);
            var kicker = UiKit.Txt(rt, Spaced(c.kicker), 26, UiKit.Gold, Font3.Bold, TextAnchor.MiddleLeft, true);
            kicker.RT().At(0f, 1f, 34f, 0f, 1000f, 36f);
            var title = UiKit.CineTitle(rt, c.title, 70, UiKit.Cream);
            title.alignment = TextAnchor.MiddleLeft;
            title.horizontalOverflow = HorizontalWrapMode.Overflow;
            title.RT().At(0f, 1f, 30f, -38f, 1060f, 92f);
            if (!string.IsNullOrEmpty(c.line))
            {
                var line = UiKit.Txt(rt, c.line, 32, UiKit.Cream.WithA(0.85f), Font3.Body, TextAnchor.MiddleLeft, true);
                line.fontStyle = FontStyle.Italic;
                line.RT().At(0f, 1f, 34f, -136f, 1060f, 50f);
            }
            // The rule rises, then the name slides in off it.
            Runner.Tween(0.25f, k => { if (bar != null) bar.sizeDelta = new Vector2(7f, 180f * k); }, null, false);
            Runner.Tween(0.45f, k =>
            {
                if (rt == null) return;
                float e = 1f - (1f - k) * (1f - k) * (1f - k);
                rt.anchoredPosition = new Vector2(Mathf.Lerp(40f, 100f, e), 150f);
                cg.alpha = Mathf.Clamp01(k * 1.6f);
            }, null, false);
            return rt;
        }

        private RectTransform BossCard(Caption c)
        {
            Color red = U.Hex("FF6A5A");
            var rt = UiKit.Rect(_captions, "boss").At(0.5f, 0f, 0f, 160f, 1800f, 300f);
            var cg = Faded(rt);
            var kicker = UiKit.Txt(rt, Spaced(c.kicker), 34, red, Font3.Bold, TextAnchor.MiddleCenter, true);
            kicker.RT().At(0.5f, 1f, 0f, 0f, 1200f, 46f);
            kicker.horizontalOverflow = HorizontalWrapMode.Overflow;
            Rules(rt, kicker, -23f, red.WithA(0.9f), 240f);
            var name = OneLine(UiKit.CineTitle(rt, c.title, 124, UiKit.Cream), 64);
            var nr = name.RT().At(0.5f, 1f, 0f, -56f, 1600f, 150f);
            if (!string.IsNullOrEmpty(c.line))
                UiKit.Txt(rt, c.line, 40, UiKit.Gold, Font3.Bold, TextAnchor.MiddleCenter, true).RT().At(0.5f, 1f, 0f, -216f, 1700f, 60f);
            // The name slams down, the card shudders, embers fly off it.
            Runner.Tween(0.22f, k =>
            {
                if (nr == null) return;
                nr.localScale = Vector3.one * Mathf.Lerp(1.4f, 1f, k * k);
                cg.alpha = Mathf.Clamp01(k * 2f);
            }, () =>
            {
                if (rt == null) return;
                UiKit.Shudder(rt, 12f, 0.35f);
                UiKit.Burst(rt, new Vector2(0f, rt.rect.height * 0.5f - 131f), new Color(1f, 0.45f, 0.25f), 12, 300f);
            }, false);
            return rt;
        }

        private RectTransform VerdictCard(Caption c)
        {
            Color tone = c.good ? UiKit.Gold : U.Hex("FF6A5A");
            var rt = UiKit.Rect(_captions, "verdict").At(0.5f, 0.5f, 0f, 30f, 1800f, 300f);
            var cg = Faded(rt);
            var kicker = UiKit.Txt(rt, Spaced(c.kicker), 28, UiKit.Cream.WithA(0.9f), Font3.Bold, TextAnchor.MiddleCenter, true);
            kicker.RT().At(0.5f, 1f, 0f, 0f, 1600f, 40f);
            kicker.horizontalOverflow = HorizontalWrapMode.Overflow;
            Rules(rt, kicker, -20f, tone.WithA(0.85f), 200f);
            var title = OneLine(UiKit.CineTitle(rt, c.title, 128, tone), 64);
            var tr = title.RT().At(0.5f, 1f, 0f, -52f, 1600f, 150f);
            if (!string.IsNullOrEmpty(c.line))
                UiKit.Txt(rt, c.line, 40, UiKit.Cream, Font3.Body, TextAnchor.MiddleCenter, true).RT().At(0.5f, 1f, 0f, -214f, 1600f, 60f);
            // Stamped onto the frame.
            Runner.Tween(0.26f, k =>
            {
                if (tr == null) return;
                tr.localScale = Vector3.one * Mathf.LerpUnclamped(1.5f, 1f, Runner.EaseOutBack(k));
                cg.alpha = Mathf.Clamp01(k * 2.5f);
            }, () =>
            {
                if (rt == null) return;
                Game.Audio.Play(Sfx.Thud, 0.7f, c.good ? 1f : 0.8f);
                if (c.good) UiKit.Burst(rt, new Vector2(0f, rt.rect.height * 0.5f - 127f), UiKit.Gold, 14, 340f);
                else UiKit.Shudder(rt, 16f, 0.4f);
            }, false);
            return rt;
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
            if (types.Count == 0) UiKit.Txt(_quiver, "Quiver empty", 34, UiKit.Coral, Font3.Bold, _left ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft).RT().Fill();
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
            var chip = UiKit.Frame(_chrome, "chip", 28, UiKit.Glass).RT().At(1f, 1f, -34f, -110f, 230f, 64f);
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
                Color tc = left < 10f ? Color.Lerp(UiKit.Coral, UiKit.Cream, Mathf.PingPong(Time.unscaledTime * 3f, 1f)) : UiKit.Gold;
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
            UpdateCinema();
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
            Color c = e.points < 0 ? UiKit.Coral : e.tier >= 2 ? new Color(1f, 0.85f, 0.35f) : e.tier == 1 ? UiKit.Gold : UiKit.Cream;
            var t = UiKit.CineTitle(rt, (e.points > 0 ? "+" : "") + e.points.ToString("N0") + "\n<size=" + (size * 0.62f).ToString("0") + ">" + e.label + "</size>", size, c);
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
            UiKit.Keyline(panel);
            UiKit.Pop(panel);
            var m = _s.Mission;
            UiKit.Overline(panel, m.title, 22, UiKit.Gold, TextAnchor.MiddleCenter).RT().At(0.5f, 1f, 0f, -44f, 1000f, 34f);
            UiKit.Title(panel, "Paused", 68).RT().At(0.5f, 1f, 0f, -74f, 900f, 90f);
            UiKit.ArrowRule(panel, 220f).RT().At(0.5f, 1f, 0f, -168f, 220f, 220f / 15f);
            // The brief, left-aligned on one measure: the contract, then the stars still to earn.
            const float x = 170f, w = 860f;
            UiKit.Overline(panel, "Contract", 20, UiKit.Gold).RT().At(0f, 1f, x, -210f, w, 30f);
            UiKit.Txt(panel, Objectives.DescribePrimary(m), 30, UiKit.Cream, Font3.Bold, TextAnchor.UpperLeft).RT().At(0f, 1f, x, -246f, w, 76f);
            if (m.optionals.Count > 0) UiKit.Overline(panel, "For extra stars", 20, UiKit.Gold).RT().At(0f, 1f, x, -332f, w, 30f);
            for (int i = 0; i < m.optionals.Count; i++)
            {
                UiKit.Icon(panel, "icon_star_empty", 32f).RT().At(0f, 1f, x, -372f - i * 50f, 32f, 32f);
                UiKit.Txt(panel, Objectives.Describe(m.optionals[i]), 28, UiKit.Soft, Font3.Body, TextAnchor.MiddleLeft).RT().At(0f, 1f, x + 46f, -366f - i * 50f, w - 46f, 44f);
            }
            if (!string.IsNullOrEmpty(m.hint))
                UiKit.Txt(panel, "<i>" + m.hint + "</i>", 26, UiKit.Soft, Font3.Body, TextAnchor.MiddleCenter).RT().At(0.5f, 0f, 0f, 178f, 1000f, 80f);
            UiKit.Btn(panel, "Resume", BtnStyle.Gold, Resume, "icon_play", 40).RT().At(0.5f, 0f, -370f, 48f, 330f, 110f);
            UiKit.Btn(panel, "Restart", BtnStyle.Wood, () => { Resume(); Game.Flow.Retry(); }, "icon_retry", 36).RT().At(0.5f, 0f, 0f, 48f, 330f, 110f);
            UiKit.Btn(panel, "Leave", BtnStyle.Dark, () => { Resume(); Game.Flow.Quit(); }, "icon_home", 36).RT().At(0.5f, 0f, 370f, 48f, 330f, 110f);
            UiKit.IconBtn(panel, "icon_settings", () => UiKit.Modal("Sound", null, ("Music " + (Game.Profile.data.settings.music > 0f ? "off" : "on"), BtnStyle.Wood, () => { var st = Game.Profile.data.settings; st.music = st.music > 0f ? 0f : 0.7f; Game.ApplySettings(); }), ("Effects " + (Game.Profile.data.settings.sfx > 0f ? "off" : "on"), BtnStyle.Wood, () => { var st = Game.Profile.data.settings; st.sfx = st.sfx > 0f ? 0f : 0.9f; Game.ApplySettings(); })), 80f).RT().At(1f, 1f, -28f, -28f, 80f, 80f);
        }
    }
}
