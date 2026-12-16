using System;
using System.Collections;
using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArrowDynamics.Game
{
    public enum Font3 { Title, Body, Bold }
    public enum BtnStyle { Gold, Wood, Red, Dark }

    /// <summary>
    /// Code-built uGUI: one landscape canvas scaled from a 1920×1080 reference, a safe-area root,
    /// and helpers so screens read as layout rather than boilerplate. Theme: an illuminated
    /// contract ledger — parchment, ink and tarnished gold.
    /// </summary>
    public static class UiKit
    {
        public static readonly Color Ink = U.Hex("2A1B12");
        public static readonly Color Parchment = U.Hex("F3E6C8");
        public static readonly Color Cream = U.Hex("F4EFE4");
        public static readonly Color Gold = U.Hex("E8C060");
        public static readonly Color Red = U.Hex("C8352C");
        public static readonly Color Muted = U.Hex("8A7A62");
        public static readonly Color Good = U.Hex("6FBF5A");
        public static readonly Color Night = U.Hex("101624", 0.92f);

        public static Canvas Canvas { get; private set; }
        /// <summary>Full-screen root (for backdrops that should reach under notches).</summary>
        public static RectTransform Full { get; private set; }
        /// <summary>Safe-area root: put interactive things here.</summary>
        public static RectTransform Root { get; private set; }
        /// <summary>Top layer for modals, toasts and veils.</summary>
        public static RectTransform Top { get; private set; }

        private static readonly Dictionary<Font3, Font> Fonts = new Dictionary<Font3, Font>();
        private static Rect _lastSafe;

        public static void Init()
        {
            if (Canvas != null) return;
            var go = new GameObject("UI");
            UnityEngine.Object.DontDestroyOnLoad(go);
            Canvas = go.AddComponent<Canvas>();
            Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            Canvas.sortingOrder = 10;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f;
            go.AddComponent<GraphicRaycaster>();

            if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                UnityEngine.Object.DontDestroyOnLoad(es);
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            Full = Rect(go.transform, "Full");
            Root = Rect(go.transform, "Safe");
            Top = Rect(go.transform, "Top");
            go.AddComponent<SafeAreaWatcher>();
            ApplySafeArea();
        }

        internal static void ApplySafeArea()
        {
            var safe = Screen.safeArea;
            if (safe == _lastSafe || Screen.width <= 0 || Screen.height <= 0) return;
            _lastSafe = safe;
            Root.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
            Root.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
            Root.offsetMin = Root.offsetMax = Vector2.zero;
        }

        public static Font Font(Font3 f)
        {
            if (Fonts.TryGetValue(f, out var font) && font != null) return font;
            string name = f == Font3.Title ? "Fonts/Almendra-Bold" : f == Font3.Bold ? "Fonts/AlegreyaSans-ExtraBold" : "Fonts/AlegreyaSans-Medium";
            font = Resources.Load<Font>(name);
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Fonts[f] = font;
            return font;
        }

        // ------------------------------------------------------------------ layout
        public static RectTransform Rect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        /// <summary>Anchors at a normalised point of the parent with the same pivot, then offsets and sizes in reference pixels.</summary>
        public static RectTransform At(this RectTransform rt, float ax, float ay, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(ax, ay);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        /// <summary>Stretches to the parent with insets (left, bottom, right, top).</summary>
        public static RectTransform Fill(this RectTransform rt, float l = 0f, float b = 0f, float r = 0f, float t = 0f)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t);
            return rt;
        }

        public static RectTransform RT(this Component c) => (RectTransform)c.transform;

        // ------------------------------------------------------------------ primitives
        public static Image Img(Transform parent, Sprite sprite, Color? colour = null, string name = "img")
        {
            var rt = Rect(parent, name);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = colour ?? Color.white;
            img.preserveAspect = sprite != null;
            img.raycastTarget = false;
            return img;
        }

        public static Image Icon(Transform parent, string icon, float size, Color? colour = null)
        {
            var img = Img(parent, SpriteBank.Ui(icon), colour, icon);
            img.RT().sizeDelta = new Vector2(size, size);
            return img;
        }

        public static Image Block(Transform parent, Color colour, string name = "block")
        {
            var img = Img(parent, SpriteBank.WhiteSprite, colour, name);
            img.preserveAspect = false;
            return img;
        }

        /// <summary>9-sliced frame from the UI theme.</summary>
        public static Image Frame(Transform parent, string sprite = "panel", int border = 32, Color? colour = null)
        {
            var img = Img(parent, SpriteBank.UiSliced(sprite, border), colour, sprite);
            img.type = Image.Type.Sliced;
            img.preserveAspect = false;
            img.pixelsPerUnitMultiplier = 1f;
            return img;
        }

        public static Text Txt(Transform parent, string s, int size, Color colour, Font3 font = Font3.Body, TextAnchor align = TextAnchor.MiddleCenter, bool shadow = false)
        {
            var rt = Rect(parent, "text");
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font(font);
            t.text = s;
            t.fontSize = size;
            t.color = colour;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.supportRichText = true;
            t.lineSpacing = 1.05f;
            if (shadow)
            {
                var sh = rt.gameObject.AddComponent<Shadow>();
                sh.effectColor = new Color(0f, 0f, 0f, 0.55f);
                sh.effectDistance = new Vector2(2f, -3f);
            }
            return t;
        }

        /// <summary>A text with the house outline, for titles over busy art.</summary>
        public static Text Title(Transform parent, string s, int size, Color? colour = null)
        {
            var t = Txt(parent, s, size, colour ?? Gold, Font3.Title, TextAnchor.MiddleCenter);
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = Ink;
            o.effectDistance = new Vector2(3f, -3f);
            var sh = t.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.5f);
            sh.effectDistance = new Vector2(4f, -6f);
            return t;
        }

        // ------------------------------------------------------------------ controls
        public static Button Btn(Transform parent, string label, BtnStyle style, Action onClick, string icon = null, int fontSize = 40)
        {
            string sprite = style == BtnStyle.Gold ? "button_gold" : style == BtnStyle.Red ? "button_red" : style == BtnStyle.Dark ? "button_dark" : "button";
            var bg = Frame(parent, sprite, 32);
            bg.raycastTarget = true;
            bg.name = "btn:" + label;
            var b = bg.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            bg.gameObject.AddComponent<PressFx>();
            Color ink = style == BtnStyle.Gold ? Ink : Cream;
            if (!string.IsNullOrEmpty(label))
            {
                var t = Txt(bg.transform, label, fontSize, ink, Font3.Bold);
                t.RT().Fill(icon != null ? 70f : 16f, 8f, 16f, 8f);
                t.resizeTextForBestFit = true;
                t.resizeTextMinSize = 18;
                t.resizeTextMaxSize = fontSize;
                t.horizontalOverflow = HorizontalWrapMode.Wrap;
            }
            if (icon != null)
            {
                var ic = Icon(bg.transform, icon, 64f);
                if (string.IsNullOrEmpty(label)) ic.RT().At(0.5f, 0.5f, 0f, 2f, 64f, 64f);
                else ic.RT().At(0f, 0.5f, 18f, 2f, 56f, 56f);
            }
            b.onClick.AddListener(() =>
            {
                Game.Audio.Play(style == BtnStyle.Red || label == "Back" ? Sfx.UiBack : Sfx.UiClick, 0.7f);
                Haptics.Play(Haptic.Light);
                onClick?.Invoke();
            });
            return b;
        }

        public static Button IconBtn(Transform parent, string icon, Action onClick, float size = 110f, BtnStyle style = BtnStyle.Dark)
        {
            var b = Btn(parent, null, style, onClick, icon);
            b.RT().sizeDelta = new Vector2(size, size);
            var ic = b.transform.Find(icon);
            if (ic != null) ((RectTransform)ic).sizeDelta = new Vector2(size * 0.62f, size * 0.62f);
            return b;
        }

        public static void SetLabel(this Button b, string s)
        {
            var t = b.GetComponentInChildren<Text>();
            if (t != null) t.text = s;
        }

        public static void SetEnabled(this Button b, bool on)
        {
            b.interactable = on;
            var cg = b.gameObject.Ensure<CanvasGroup>();
            cg.alpha = on ? 1f : 0.45f;
        }

        /// <summary>Horizontal bar: returns the fill image (fillAmount 0..1).</summary>
        public static Image Bar(Transform parent, Color fill)
        {
            var bg = Frame(parent, "bar_bg", 14);
            var f = Img(bg.transform, SpriteBank.UiSliced("bar_fill", 14, 64, 32), fill, "fill");
            f.type = Image.Type.Filled;
            f.fillMethod = Image.FillMethod.Horizontal;
            f.preserveAspect = false;
            f.RT().Fill(4f, 4f, 4f, 4f);
            return f;
        }

        public static Slider Slider(Transform parent, float value, Action<float> changed)
        {
            var root = Rect(parent, "slider");
            var bg = Frame(root, "bar_bg", 14);
            bg.RT().Fill(0f, 18f, 0f, 18f);
            var fillArea = Rect(root, "fillArea");
            fillArea.Fill(6f, 22f, 6f, 22f);
            var fill = Img(fillArea, SpriteBank.UiSliced("bar_fill", 14, 64, 32), Gold, "fill");
            fill.type = Image.Type.Sliced;
            fill.preserveAspect = false;
            var handleArea = Rect(root, "handleArea");
            handleArea.Fill(20f, 0f, 20f, 0f);
            var handle = Img(handleArea, SpriteBank.Ui("icon_focus"), Color.white, "handle");
            handle.RT().sizeDelta = new Vector2(56f, 0f);
            handle.raycastTarget = true;
            var s = root.gameObject.AddComponent<Slider>();
            s.fillRect = fill.RT();
            s.handleRect = handle.RT();
            s.targetGraphic = handle;
            s.minValue = 0f; s.maxValue = 1f;
            s.value = value;
            s.onValueChanged.AddListener(v => changed?.Invoke(v));
            return s;
        }

        /// <summary>A labelled on/off switch drawn as a button that flips its own text.</summary>
        public static Button Toggle(Transform parent, string label, bool value, Action<bool> changed)
        {
            bool state = value;
            Button b = null;
            b = Btn(parent, "", value ? BtnStyle.Gold : BtnStyle.Dark, () =>
            {
                state = !state;
                b.SetLabel(label + (state ? ":  On" : ":  Off"));
                var img = b.GetComponent<Image>();
                img.sprite = SpriteBank.UiSliced(state ? "button_gold" : "button_dark", 32);
                b.GetComponentInChildren<Text>().color = state ? Ink : Cream;
                changed?.Invoke(state);
            }, null, 34);
            b.SetLabel(label + (value ? ":  On" : ":  Off"));
            return b;
        }

        public static ScrollRect Scroll(Transform parent, bool horizontal, out RectTransform content)
        {
            var root = Rect(parent, "scroll");
            root.gameObject.AddComponent<RectMask2D>();
            var hit = root.gameObject.AddComponent<Image>();
            hit.color = new Color(0f, 0f, 0f, 0f);
            var sr = root.gameObject.AddComponent<ScrollRect>();
            content = Rect(root, "content");
            if (horizontal) { content.anchorMin = new Vector2(0f, 0f); content.anchorMax = new Vector2(0f, 1f); content.pivot = new Vector2(0f, 0.5f); }
            else { content.anchorMin = new Vector2(0f, 1f); content.anchorMax = new Vector2(1f, 1f); content.pivot = new Vector2(0.5f, 1f); }
            content.offsetMin = content.offsetMax = Vector2.zero;
            sr.content = content;
            sr.horizontal = horizontal;
            sr.vertical = !horizontal;
            sr.movementType = ScrollRect.MovementType.Elastic;
            sr.scrollSensitivity = 40f;
            sr.decelerationRate = 0.12f;
            return sr;
        }

        // ------------------------------------------------------------------ overlays
        public static Image Dim(Transform parent, float alpha = 0.7f)
        {
            var d = Block(parent, new Color(0.03f, 0.03f, 0.06f, alpha), "dim");
            d.RT().Fill(-400f, -400f, -400f, -400f);
            d.raycastTarget = true;
            return d;
        }

        /// <summary>Blocking full-screen message (advert placeholders, long saves).</summary>
        public static GameObject Veil(string label)
        {
            if (Top == null) return null;
            var root = Rect(Top, "veil");
            Dim(root, 0.92f);
            var t = Txt(root, label, 40, Cream, Font3.Body);
            t.RT().At(0.5f, 0.5f, 0f, 0f, 1200f, 200f);
            return root.gameObject;
        }

        private static RectTransform _toast;

        public static void Toast(string text, string icon = null, float seconds = 2.4f)
        {
            if (Top == null) return;
            if (_toast != null) UnityEngine.Object.Destroy(_toast.gameObject);
            var f = Frame(Top, "panel_dark", 32);
            _toast = f.RT().At(0.5f, 1f, 0f, -40f, 900f, 110f);
            var t = Txt(f.transform, text, 34, Cream, Font3.Bold);
            t.RT().Fill(icon != null ? 110f : 30f, 10f, 30f, 10f);
            if (icon != null) Icon(f.transform, icon, 72f).RT().At(0f, 0.5f, 26f, 0f, 72f, 72f);
            var cg = f.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            var rt = _toast;
            Runner.Tween(0.25f, k => { if (rt != null) { cg.alpha = k; rt.anchoredPosition = new Vector2(0f, -40f + (1f - k) * 120f); } });
            Runner.After(seconds, () => { if (rt != null) Runner.Tween(0.3f, k => { if (rt != null) cg.alpha = 1f - k; }, () => { if (rt != null) UnityEngine.Object.Destroy(rt.gameObject); }); });
        }

        /// <summary>A parchment dialog with a title, body and a row of buttons. Returns its root so callers can add content.</summary>
        public static RectTransform Modal(string title, string body, params (string label, BtnStyle style, Action action)[] buttons)
        {
            var root = Rect(Top, "modal:" + title);
            Dim(root, 0.65f);
            var panel = Frame(root, "panel", 32).RT().At(0.5f, 0.5f, 0f, 0f, 1100f, body != null && body.Length > 120 ? 640f : 520f);
            Pop(panel);
            var t = Title(panel, title, 64);
            t.RT().At(0.5f, 1f, 0f, -40f, 1000f, 90f);
            if (body != null)
            {
                var b = Txt(panel, body, 36, Ink, Font3.Body);
                b.RT().Fill(70f, 150f, 70f, 140f);
            }
            float w = Mathf.Min(420f, 980f / Mathf.Max(1, buttons.Length) - 20f);
            for (int i = 0; i < buttons.Length; i++)
            {
                var (label, style, action) = buttons[i];
                float x = (i - (buttons.Length - 1) * 0.5f) * (w + 24f);
                var btn = Btn(panel, label, style, () => { UnityEngine.Object.Destroy(root.gameObject); action?.Invoke(); });
                btn.RT().At(0.5f, 0f, x, 40f, w, 110f);
            }
            Game.Audio.Play(Sfx.UiOpen, 0.6f);
            return root;
        }

        public static void Confirm(string title, string body, string yes, Action onYes, BtnStyle yesStyle = BtnStyle.Gold)
        {
            Modal(title, body, ("Cancel", BtnStyle.Wood, null), (yes, yesStyle, onYes));
        }

        // ------------------------------------------------------------------ motion
        public static void Pop(RectTransform rt, float seconds = 0.28f)
        {
            rt.localScale = Vector3.one * 0.85f;
            Runner.Tween(seconds, k => { if (rt != null) rt.localScale = Vector3.one * Mathf.LerpUnclamped(0.85f, 1f, Runner.EaseOutBack(k)); }, null, false);
        }

        /// <summary>
        /// A celebratory UI burst: a soft glow that blooms and fades, and a ring of small sparkles
        /// thrown outwards. Everything is destroyed when it finishes.
        /// </summary>
        public static RectTransform Burst(RectTransform parent, Vector2 at, Color colour, int sparkles = 8, float radius = 160f)
        {
            if (parent == null) return null;
            var root = Rect(parent, "burst");
            root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f);
            root.anchoredPosition = at;
            root.sizeDelta = Vector2.zero;
            var glow = Img(root, SpriteBank.Fx("glow", 256), colour.WithA(0.75f), "glow");
            glow.RT().sizeDelta = new Vector2(radius * 1.6f, radius * 1.6f);
            var bits = new RectTransform[sparkles];
            var dirs = new Vector2[sparkles];
            for (int i = 0; i < sparkles; i++)
            {
                float a = (i / (float)sparkles) * 360f + UnityEngine.Random.Range(-14f, 14f);
                dirs[i] = U.Dir(a) * radius * UnityEngine.Random.Range(0.75f, 1.15f);
                var b = Img(root, SpriteBank.Fx("star", 64), Color.Lerp(colour, Color.white, 0.45f), "spark");
                bits[i] = b.RT();
                float s = UnityEngine.Random.Range(26f, 42f);
                bits[i].sizeDelta = new Vector2(s, s);
                bits[i].localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 90f));
            }
            var g = glow.RT();
            Runner.Tween(0.6f, k =>
            {
                if (root == null) return;
                float e = 1f - (1f - k) * (1f - k) * (1f - k);
                g.localScale = Vector3.one * Mathf.Lerp(0.4f, 1.3f, e);
                glow.color = colour.WithA(0.75f * (1f - k));
                for (int i = 0; i < bits.Length; i++)
                {
                    bits[i].anchoredPosition = dirs[i] * e;
                    bits[i].localScale = Vector3.one * Mathf.Lerp(1.2f, 0.2f, k);
                }
            }, () => { if (root != null) UnityEngine.Object.Destroy(root.gameObject); }, false);
            return root;
        }

        /// <summary>
        /// Slides each child of <paramref name="container"/> in from <paramref name="offset"/> in turn,
        /// so a menu assembles itself instead of appearing all at once.
        /// </summary>
        public static void StaggerIn(RectTransform container, Vector2 offset, float step = 0.05f, float seconds = 0.35f)
        {
            if (container == null) return;
            for (int i = 0; i < container.childCount; i++)
            {
                var rt = container.GetChild(i) as RectTransform;
                if (rt == null) continue;
                Vector2 home = rt.anchoredPosition;
                rt.anchoredPosition = home + offset;
                var cg = rt.gameObject.Ensure<CanvasGroup>();
                float startAlpha = cg.alpha;
                cg.alpha = 0f;
                Runner.After(i * step, () => Runner.Tween(seconds, k =>
                {
                    if (rt == null) return;
                    float e = 1f - (1f - k) * (1f - k) * (1f - k);
                    rt.anchoredPosition = home + offset * (1f - e);
                    cg.alpha = startAlpha * Mathf.Clamp01(k * 2f);
                }, null, false));
            }
        }

        /// <summary>A short horizontal shudder (a door slammed on the contract).</summary>
        public static void Shudder(RectTransform rt, float pixels = 18f, float seconds = 0.4f)
        {
            if (rt == null) return;
            Vector2 home = rt.anchoredPosition;
            Runner.Tween(seconds, k => { if (rt != null) rt.anchoredPosition = home + new Vector2(Mathf.Sin(k * 38f) * pixels * (1f - k), 0f); }, () => { if (rt != null) rt.anchoredPosition = home; }, false);
        }

        public static void FadeIn(CanvasGroup cg, float seconds = 0.25f)
        {
            cg.alpha = 0f;
            Runner.Tween(seconds, k => { if (cg != null) cg.alpha = k; });
        }

        public static IEnumerator CountUp(Text t, int from, int to, float seconds, string prefix = "", string suffix = "")
        {
            float time = 0f;
            int lastShown = from;
            while (time < seconds)
            {
                time += Time.unscaledDeltaTime;
                int v = (int)Mathf.Lerp(from, to, 1f - Mathf.Pow(1f - Mathf.Clamp01(time / seconds), 3f));
                if (t == null) yield break;
                t.text = prefix + v.ToString("N0") + suffix;
                if (v - lastShown > Mathf.Max(1, (to - from) / 25)) { lastShown = v; Game.Audio.Play(Sfx.ScoreTick, 0.35f); }
                yield return null;
            }
            if (t != null) t.text = prefix + to.ToString("N0") + suffix;
        }

        /// <summary>Vertical gradient texture (bottom → top colours) for backdrops.</summary>
        public static Texture2D Gradient(Color bottom, Color middle, Color top)
        {
            var tex = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int y = 0; y < 64; y++)
            {
                float k = y / 63f;
                tex.SetPixel(0, y, k < 0.5f ? Color.Lerp(bottom, middle, k * 2f) : Color.Lerp(middle, top, (k - 0.5f) * 2f));
            }
            tex.Apply();
            return tex;
        }
    }

    /// <summary>
    /// Squash on press, spring back on release. The squash is applied on top of whatever scale
    /// the button already has (selection highlights, pulses, pop-ins), and the component goes
    /// idle once settled, so a screen full of buttons costs nothing per frame.
    /// </summary>
    public sealed class PressFx : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private float _target = 1f, _scale = 1f;
        private Vector3 _base = Vector3.one, _applied;
        private bool _settled = true, _hasApplied;
        private Selectable _selectable;

        private void Awake() => _selectable = GetComponent<Selectable>();

        public void OnPointerDown(PointerEventData e)
        {
            if (_selectable != null && !_selectable.interactable) return;
            _target = 0.92f;
            _settled = false;
        }

        public void OnPointerUp(PointerEventData e) => _target = 1f;
        public void OnPointerExit(PointerEventData e) => _target = 1f;

        private void OnDisable()
        {
            if (_settled) return;
            if (_hasApplied) transform.localScale = _base;
            _scale = _target = 1f; _settled = true; _hasApplied = false;
        }

        // LateUpdate, so tweens and pulses that wrote the scale this frame are respected.
        private void LateUpdate()
        {
            if (_settled) return;
            Vector3 now = transform.localScale;
            if (!_hasApplied || now != _applied) _base = now;
            _scale = Mathf.Lerp(_scale, _target, U.Damp(26f, Time.unscaledDeltaTime));
            if (_target >= 1f && _scale > 0.998f)
            {
                _scale = 1f;
                transform.localScale = _base;
                _settled = true;
                _hasApplied = false;
                return;
            }
            _applied = _base * _scale;
            transform.localScale = _applied;
            _hasApplied = true;
        }
    }

    public sealed class SafeAreaWatcher : MonoBehaviour
    {
        private void Update() => UiKit.ApplySafeArea();
    }

    /// <summary>Base for full screens: a root with a canvas group, faded in and out.</summary>
    public abstract class UiScreen : MonoBehaviour
    {
        public RectTransform Root { get; private set; }
        protected CanvasGroup Group { get; private set; }

        public static T Open<T>(RectTransform parent = null) where T : UiScreen
        {
            var rt = UiKit.Rect(parent != null ? parent : UiKit.Root, typeof(T).Name);
            var s = rt.gameObject.AddComponent<T>();
            s.Root = rt;
            s.Group = rt.gameObject.AddComponent<CanvasGroup>();
            s.Build();
            UiKit.FadeIn(s.Group, 0.22f);
            // Screens settle into place rather than appearing flat.
            rt.localScale = Vector3.one * 1.025f;
            Runner.Tween(0.3f, k => { if (rt != null) rt.localScale = Vector3.one * Mathf.Lerp(1.025f, 1f, 1f - (1f - k) * (1f - k)); }, null, false);
            return s;
        }

        protected abstract void Build();

        public virtual void Close(float seconds = 0.18f)
        {
            if (this == null) return;
            Group.blocksRaycasts = false;
            var go = gameObject;
            var g = Group;
            Runner.Tween(seconds, k => { if (g != null) g.alpha = 1f - k; }, () => { if (go != null) Destroy(go); });
        }

        /// <summary>Standard header: back button, title, coin purse.</summary>
        protected Text Header(string title, Action back, bool showCoins = true)
        {
            if (back != null) UiKit.IconBtn(Root, "icon_back", back, 110f).RT().At(0f, 1f, 30f, -24f, 110f, 110f);
            var t = UiKit.Title(Root, title, 72);
            t.RT().At(0.5f, 1f, 0f, -24f, 1100f, 110f);
            if (showCoins) CoinPurse.Create(Root).At(1f, 1f, -30f, -30f, 320f, 96f);
            return t;
        }
    }

    /// <summary>Live coin balance display.</summary>
    public sealed class CoinPurse : MonoBehaviour
    {
        private Text _t;
        private long _shown = -1;

        public static RectTransform Create(Transform parent)
        {
            var f = UiKit.Frame(parent, "chip", 28, new Color(0.1f, 0.08f, 0.06f, 0.85f));
            var c = f.gameObject.AddComponent<CoinPurse>();
            UiKit.Icon(f.transform, "icon_coin", 70f).RT().At(0f, 0.5f, 14f, 0f, 70f, 70f);
            c._t = UiKit.Txt(f.transform, "", 40, UiKit.Gold, Font3.Bold, TextAnchor.MiddleRight);
            c._t.RT().Fill(90f, 0f, 26f, 0f);
            return f.RT();
        }

        private void Update()
        {
            long v = Game.Profile.data.coins;
            if (v == _shown) return;
            _shown = _shown < 0 ? v : (long)Mathf.MoveTowards(_shown, v, Mathf.Max(1f, Mathf.Abs(v - _shown) * 8f * Time.unscaledDeltaTime));
            _t.text = U.Money(_shown);
        }
    }
}
