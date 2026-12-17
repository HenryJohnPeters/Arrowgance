using System;
using System.Collections;
using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArrowDynamics.Game
{
    /// <summary>Title: menu headings. Body/Bold: running text and labels. Display: the calligraphic face of in-game title cards.</summary>
    public enum Font3 { Title, Body, Bold, Display }
    /// <summary>Gold: the one thing to do. Wood (a slate plate, named for the old theme): a secondary action. Dark: glass, quiet, off or not available. Red: destructive.</summary>
    public enum BtnStyle { Gold, Wood, Red, Dark }
    public enum Edge { Left, Right, Top, Bottom }

    /// <summary>
    /// Code-built uGUI: one landscape canvas scaled from a 1920×1080 reference, a safe-area root,
    /// and helpers so screens read as layout rather than boilerplate. Theme: dark glass over the
    /// painted eras: slate surfaces with hairline edges, flat gold for the action that matters, cream
    /// type in one family, and single-colour glyphs tinted to whatever they sit on.
    /// </summary>
    public static class UiKit
    {
        /// <summary>Dark text, for gold buttons and paper bubbles.</summary>
        public static readonly Color Ink = U.Hex("1F170F");
        /// <summary>Primary text on glass.</summary>
        public static readonly Color Cream = U.Hex("F4EFE4");
        /// <summary>Secondary text on glass.</summary>
        public static readonly Color Soft = U.Hex("F4EFE4", 0.66f);
        public static readonly Color Gold = U.Hex("EDC265");
        public static readonly Color Red = U.Hex("C9483B");
        /// <summary>Warnings and failures written on glass (the button red is too dark to read there).</summary>
        public static readonly Color Coral = U.Hex("F47C6C");
        public static readonly Color Muted = U.Hex("8E97A8");
        public static readonly Color Good = U.Hex("6FBF5A");
        public static readonly Color Night = U.Hex("101624", 0.92f);
        /// <summary>Tint for chips that float over gameplay or art.</summary>
        public static readonly Color Glass = new Color(0.035f, 0.05f, 0.08f, 0.78f);
        private static readonly Color Shade = new Color(0.02f, 0.03f, 0.055f, 1f);

        public static Canvas Canvas { get; private set; }
        /// <summary>Full-screen root (for backdrops that should reach under notches).</summary>
        public static RectTransform Full { get; private set; }
        /// <summary>Safe-area root: put interactive things here.</summary>
        public static RectTransform Root { get; private set; }
        /// <summary>Top layer for modals, toasts and veils.</summary>
        public static RectTransform Top { get; private set; }

        private static readonly Dictionary<Font3, Font> Fonts = new Dictionary<Font3, Font>();
        private static Rect _lastSafe;

        /// <summary>
        /// Icons drawn as flat white glyphs (tools/art/ui_glyphs.cjs). They are tinted to match the text
        /// beside them; every other icon is illustrated and keeps its own colours.
        /// </summary>
        private static readonly HashSet<string> Glyphs = new HashSet<string>
        {
            "icon_play", "icon_pause", "icon_back", "icon_next", "icon_retry", "icon_replay", "icon_home",
            "icon_settings", "icon_share", "icon_shop", "icon_info", "icon_check", "icon_cross", "icon_lock",
            "icon_music", "icon_sound", "icon_vibrate", "icon_daily", "icon_trophy", "icon_bow", "icon_outfit",
            "icon_trail", "icon_ad", "icon_quiver", "icon_upgrade", "icon_timeline", "icon_crown",
        };

        public static bool IsGlyph(string icon) => icon != null && (Glyphs.Contains(icon) || icon.StartsWith("icon_type_", StringComparison.Ordinal));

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
            string name = f == Font3.Display ? "Fonts/Almendra-Bold" : f == Font3.Body ? "Fonts/AlegreyaSans-Medium" : "Fonts/AlegreyaSans-ExtraBold";
            font = Resources.Load<Font>(name);
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Fonts[f] = font;
            return font;
        }

        /// <summary>
        /// Letter-spaced capitals for small overlines. Alegreya Sans's ordinary space (0.145 em) is the
        /// tracking; its thin and hair spaces are over 0.4 em, far too loose. Words sit three spaces apart.
        /// </summary>
        public static string Caps(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new System.Text.StringBuilder(s.Length * 2);
            foreach (char ch in s.ToUpperInvariant())
            {
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(ch);
            }
            return sb.ToString();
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

        /// <summary>An icon. Glyphs are white unless given a colour (a tint); illustrated icons should be left untinted.</summary>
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

        /// <summary>The logical (reference-pixel) size each frame's file is drawn at a multiple of.</summary>
        private static Vector2Int FrameSize(string sprite)
        {
            if (sprite == "chip" || sprite == "tooltip") return new Vector2Int(64, 64);
            if (sprite == "bar_bg" || sprite == "bar_fill") return new Vector2Int(64, 32);
            return new Vector2Int(96, 96);
        }

        public static Sprite Sliced(string sprite, int border)
        {
            var size = FrameSize(sprite);
            return SpriteBank.UiSliced(sprite, border, size.x, size.y);
        }

        private static string ButtonSprite(BtnStyle style) => style == BtnStyle.Gold ? "button_gold" : style == BtnStyle.Red ? "button_red" : style == BtnStyle.Dark ? "button_dark" : "button";
        private static Color LabelColour(BtnStyle style) => style == BtnStyle.Gold ? Ink : Cream;

        /// <summary>9-sliced frame from the UI theme.</summary>
        public static Image Frame(Transform parent, string sprite = "panel", int border = 32, Color? colour = null)
        {
            var img = Img(parent, Sliced(sprite, border), colour, sprite);
            img.type = Image.Type.Sliced;
            img.preserveAspect = false;
            img.pixelsPerUnitMultiplier = 1f;
            return img;
        }

        /// <summary>
        /// A crisp filled circle of any size: the chip frame (corner radius = its 28 px border) with the
        /// corners scaled up to the radius. Badges, icon plates and switch knobs.
        /// </summary>
        public static Image Disc(Transform parent, float size, Color colour, string name = "disc")
        {
            var img = Frame(parent, "chip", 28, colour);
            img.name = name;
            img.pixelsPerUnitMultiplier = 56f / size;
            img.RT().sizeDelta = new Vector2(size, size);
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
                sh.effectColor = new Color(0f, 0f, 0f, 0.45f);
                sh.effectDistance = new Vector2(0f, -2f);
            }
            return t;
        }

        /// <summary>A small letter-spaced capital line above a heading or a group ("CONTRACT", "FOR EXTRA STARS").</summary>
        public static Text Overline(Transform parent, string s, int size, Color? colour = null, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var t = Txt(parent, Caps(s), size, colour ?? Gold, Font3.Bold, align);
            t.horizontalOverflow = HorizontalWrapMode.Overflow; // never break a word at its letter spacing
            return t;
        }

        /// <summary>
        /// A heading in the storybook face (Almendra), cream unless told otherwise, with a soft drop so it
        /// holds over art. Headings name things (screens, contracts, eras, verdicts); labels, buttons and
        /// figures stay in the sans. A long name shrinks to fit its box rather than wrapping.
        /// </summary>
        public static Text Title(Transform parent, string s, int size, Color? colour = null)
        {
            var t = Txt(parent, s, size, colour ?? Cream, Font3.Display, TextAnchor.MiddleCenter);
            t.lineSpacing = 0.95f;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = Mathf.RoundToInt(size * 0.6f);
            t.resizeTextMaxSize = size;
            var sh = t.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.35f);
            sh.effectDistance = new Vector2(0f, -3f);
            return t;
        }

        /// <summary>
        /// A gold hairline set <paramref name="inset"/> pixels inside a panel: the mark of a document
        /// (a contract, a charter, a summons). Call it straight after making the panel so it sits under the contents.
        /// </summary>
        public static Image Keyline(RectTransform panel, float inset = 12f, float alpha = 0.3f)
        {
            var k = Frame(panel, "keyline", 32, Gold.WithA(alpha));
            k.RT().Fill(inset, inset, inset, inset);
            return k;
        }

        /// <summary>The logo's arrow in miniature, centred under a heading. 15:1, so a 240 wide rule is 16 tall.</summary>
        public static Image ArrowRule(Transform parent, float width, Color? colour = null)
        {
            var img = Img(parent, SpriteBank.Get("UI/rule_arrow", 0.5f, 0.5f, SpriteBank.PPU, 720, 48), colour ?? Gold.WithA(0.85f), "rule_arrow");
            img.RT().sizeDelta = new Vector2(width, width / 15f);
            return img;
        }

        /// <summary>The Royal Warrant's wax seal (drawn in colour; never tinted).</summary>
        public static Image Seal(Transform parent, float size)
        {
            var img = Img(parent, SpriteBank.Ui("seal", 256), Color.white, "seal");
            img.RT().sizeDelta = new Vector2(size, size);
            return img;
        }

        /// <summary>The calligraphic title of in-game cards (chapter, cast, boss, verdict, the portal): outlined to sit on the scene.</summary>
        public static Text CineTitle(Transform parent, string s, int size, Color? colour = null)
        {
            var t = Txt(parent, s, size, colour ?? Gold, Font3.Display, TextAnchor.MiddleCenter);
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = U.Hex("2A1B12");
            o.effectDistance = new Vector2(3f, -3f);
            var sh = t.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.5f);
            sh.effectDistance = new Vector2(4f, -6f);
            return t;
        }

        /// <summary>
        /// Icon-and-figure pairs in a row, split by hairlines: stars, relics, coins. The fonts have no star
        /// character, so counts always pair with the drawn icons. Lays out inside <paramref name="rt"/>;
        /// add a ContentSizeFitter to it to make the row hug its contents.
        /// </summary>
        public static RectTransform Stats(RectTransform rt, int size, Color colour, TextAnchor align, params (string icon, string text)[] items)
        {
            var row = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = Mathf.Round(size * 0.3f);
            row.childAlignment = align;
            row.childControlWidth = true; row.childControlHeight = false;
            row.childForceExpandWidth = false; row.childForceExpandHeight = false;
            float ic = Mathf.Round(size * 1.3f);
            for (int i = 0; i < items.Length; i++)
            {
                if (i > 0)
                {
                    var gap = Rect(rt, "rule");
                    gap.sizeDelta = new Vector2(0f, size);
                    gap.gameObject.AddComponent<LayoutElement>().preferredWidth = Mathf.Round(size * 0.8f);
                    Block(gap, colour.WithA(colour.a * 0.22f)).RT().At(0.5f, 0.5f, 0f, 0f, 2f, size * 1.1f);
                }
                Icon(rt, items[i].icon, ic, IsGlyph(items[i].icon) ? colour : (Color?)null).gameObject.AddComponent<LayoutElement>().preferredWidth = ic;
                var t = Txt(rt, items[i].text, size, colour, Font3.Bold, TextAnchor.MiddleLeft);
                t.horizontalOverflow = HorizontalWrapMode.Overflow;
                t.RT().sizeDelta = new Vector2(0f, size * 1.5f);
            }
            return rt;
        }

        // ------------------------------------------------------------------ controls
        public static Button Btn(Transform parent, string label, BtnStyle style, Action onClick, string icon = null, int fontSize = 40)
        {
            var bg = Frame(parent, ButtonSprite(style), 32);
            bg.raycastTarget = true;
            bg.name = "btn:" + label;
            var b = bg.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            bg.gameObject.AddComponent<PressFx>();
            Color ink = LabelColour(style);
            if (!string.IsNullOrEmpty(label))
            {
                var t = Txt(bg.transform, label, fontSize, ink, Font3.Bold);
                t.RT().Fill(icon != null ? 74f : 20f, 6f, 20f, 6f);
                t.resizeTextForBestFit = true;
                t.resizeTextMinSize = 18;
                t.resizeTextMaxSize = fontSize;
                t.horizontalOverflow = HorizontalWrapMode.Wrap;
            }
            if (icon != null)
            {
                var ic = Icon(bg.transform, icon, 48f, IsGlyph(icon) ? ink : (Color?)null);
                if (string.IsNullOrEmpty(label)) ic.RT().At(0.5f, 0.5f, 0f, 0f, 56f, 56f);
                else ic.RT().At(0f, 0.5f, 22f, 0f, 46f, 46f);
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
            if (ic != null) ((RectTransform)ic).sizeDelta = new Vector2(size * 0.5f, size * 0.5f);
            return b;
        }

        /// <summary>
        /// A square destination tile: glyph above, label below. The main menu's row of places.
        /// </summary>
        public static Button Tile(Transform parent, string label, string icon, Action onClick, BtnStyle style = BtnStyle.Wood)
        {
            var b = Btn(parent, label, style, onClick, null, 28);
            var t = b.transform.Find("text").RT();
            t.anchorMin = new Vector2(0f, 0f); t.anchorMax = new Vector2(1f, 0f); t.pivot = new Vector2(0.5f, 0f);
            t.offsetMin = new Vector2(8f, 14f); t.offsetMax = new Vector2(-8f, 52f);
            Icon(b.transform, icon, 50f, IsGlyph(icon) ? LabelColour(style) : (Color?)null).RT().At(0.5f, 1f, 0f, -20f, 50f, 50f);
            return b;
        }

        /// <summary>Re-skins a button made by <see cref="Btn"/>: frame, label colour and glyph tint (tabs, toggles).</summary>
        public static void Restyle(this Button b, BtnStyle style)
        {
            b.GetComponent<Image>().sprite = Sliced(ButtonSprite(style), 32);
            Color ink = LabelColour(style);
            foreach (Transform c in b.transform)
            {
                if (c.name == "text" && c.TryGetComponent<Text>(out var t)) t.color = ink;
                else if (IsGlyph(c.name) && c.TryGetComponent<Image>(out var i)) i.color = ink;
            }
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

        /// <summary>Horizontal meter: returns the fill image; set its fillAmount (0..1) to move it.</summary>
        public static Image Bar(Transform parent, Color fill)
        {
            var bg = Frame(parent, "bar_bg", 14);
            return BarFill(bg.transform, fill);
        }

        /// <summary>
        /// A capsule that fills its track from the left. Its width follows <see cref="Image.fillAmount"/>,
        /// so the rounded ends survive at any level (a Filled image would cut the right end flat).
        /// </summary>
        public static Image BarFill(Transform track, Color fill, string name = "fill")
        {
            var f = Frame(track, "bar_fill", 14, fill);
            f.name = name;
            f.RT().Fill(3f, 3f, 3f, 3f);
            f.fillAmount = 0f;
            f.gameObject.AddComponent<FillWidth>();
            return f;
        }

        /// <summary>Stretches across the parent, inset at the ends, as a band of fixed height through its middle.</summary>
        private static void MiddleBand(RectTransform rt, float inset, float height)
        {
            rt.anchorMin = new Vector2(0f, 0.5f); rt.anchorMax = new Vector2(1f, 0.5f);
            rt.offsetMin = new Vector2(inset, -height * 0.5f); rt.offsetMax = new Vector2(-inset, height * 0.5f);
        }

        public static Slider Slider(Transform parent, float value, Action<float> changed)
        {
            // Track and knob are fixed sizes centred on the row, so the slider reads the same at any height
            // (the height is only the touch target).
            var root = Rect(parent, "slider");
            var bg = Frame(root, "bar_bg", 14);
            MiddleBand(bg.RT(), 0f, 16f);
            var fillArea = Rect(root, "fillArea");
            MiddleBand(fillArea, 3f, 10f);
            var fill = Frame(fillArea, "bar_fill", 14, Gold);
            fill.name = "fill";
            // Slider stretches the handle across its area's height, so the area is the knob's height.
            var handleArea = Rect(root, "handleArea");
            MiddleBand(handleArea, 20f, 40f);
            var handle = Disc(handleArea, 40f, Cream, "handle");
            handle.RT().sizeDelta = new Vector2(40f, 0f);
            handle.raycastTarget = true;
            var s = root.gameObject.AddComponent<Slider>();
            s.fillRect = fill.RT();
            s.handleRect = handle.RT();
            s.targetGraphic = handle;
            s.transition = Selectable.Transition.None;
            s.minValue = 0f; s.maxValue = 1f;
            s.value = value;
            s.onValueChanged.AddListener(v => changed?.Invoke(v));
            return s;
        }

        private static readonly Color SwitchOff = new Color(1f, 1f, 1f, 0.16f);

        /// <summary>A labelled on/off row: the label on the left, a sliding switch on the right.</summary>
        public static Button Toggle(Transform parent, string label, bool value, Action<bool> changed)
        {
            const float on = -5f, off = -45f;   // the knob's x from the track's right edge
            bool state = value;
            Image track = null;
            RectTransform knob = null;
            var b = Btn(parent, label, BtnStyle.Dark, () =>
            {
                state = !state;
                track.color = state ? Gold : SwitchOff;
                float from = knob.anchoredPosition.x, to = state ? on : off;
                var k = knob;
                Runner.Tween(0.16f, t => { if (k != null) k.anchoredPosition = new Vector2(Mathf.Lerp(from, to, t), 0f); });
                changed?.Invoke(state);
            }, null, 32);
            var text = b.transform.Find("text").GetComponent<Text>();
            text.alignment = TextAnchor.MiddleLeft;
            text.RT().Fill(28f, 6f, 124f, 6f);
            track = Frame(b.transform, "chip", 28, state ? Gold : SwitchOff);
            track.RT().At(1f, 0.5f, -22f, 0f, 88f, 48f);
            knob = Disc(track.transform, 38f, Color.white, "knob").RT();
            knob.anchorMin = knob.anchorMax = knob.pivot = new Vector2(1f, 0.5f);
            knob.sizeDelta = new Vector2(38f, 38f);
            knob.anchoredPosition = new Vector2(state ? on : off, 0f);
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
            var d = Block(parent, Shade.WithA(alpha), "dim");
            d.RT().Fill(-400f, -400f, -400f, -400f);
            d.raycastTarget = true;
            return d;
        }

        private static Texture2D _rampX, _rampY;

        /// <summary>A soft alpha ramp, opaque at u (or v) = 0 and clear at 1.</summary>
        private static Texture2D Ramp(bool vertical)
        {
            var cached = vertical ? _rampY : _rampX;
            if (cached != null) return cached;
            const int n = 64;
            var tex = new Texture2D(vertical ? 1 : n, vertical ? n : 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int i = 0; i < n; i++)
            {
                float k = i / (n - 1f);
                var c = new Color(1f, 1f, 1f, 1f - k * k * (3f - 2f * k));
                if (vertical) tex.SetPixel(0, i, c); else tex.SetPixel(i, 0, c);
            }
            tex.Apply();
            if (vertical) _rampY = tex; else _rampX = tex;
            return tex;
        }

        /// <summary>
        /// A dark gradient laid along one edge of the screen, so type and buttons sit on calm ground
        /// over busy art. Full strength at the safe-area edge (and past it, under notches), clear
        /// <paramref name="extent"/> pixels in.
        /// </summary>
        public static RawImage Scrim(Transform parent, Edge edge, float extent, float alpha)
        {
            var rt = Rect(parent, "scrim:" + edge);
            var img = rt.gameObject.AddComponent<RawImage>();
            img.raycastTarget = false;
            img.color = Shade.WithA(alpha);
            const float past = 300f;
            float span = (extent + past) / extent, lead = -past / extent;
            img.texture = Ramp(edge == Edge.Top || edge == Edge.Bottom);
            switch (edge)
            {
                case Edge.Left:
                    rt.anchorMin = new Vector2(0f, 0f); rt.anchorMax = new Vector2(0f, 1f);
                    rt.offsetMin = new Vector2(-past, -past); rt.offsetMax = new Vector2(extent, past);
                    img.uvRect = new Rect(lead, 0f, span, 1f);
                    break;
                case Edge.Right:
                    rt.anchorMin = new Vector2(1f, 0f); rt.anchorMax = new Vector2(1f, 1f);
                    rt.offsetMin = new Vector2(-extent, -past); rt.offsetMax = new Vector2(past, past);
                    img.uvRect = new Rect(1f, 0f, -span, 1f);
                    break;
                case Edge.Bottom:
                    rt.anchorMin = new Vector2(0f, 0f); rt.anchorMax = new Vector2(1f, 0f);
                    rt.offsetMin = new Vector2(-past, -past); rt.offsetMax = new Vector2(past, extent);
                    img.uvRect = new Rect(0f, lead, 1f, span);
                    break;
                default:
                    rt.anchorMin = new Vector2(0f, 1f); rt.anchorMax = new Vector2(1f, 1f);
                    rt.offsetMin = new Vector2(-past, -extent); rt.offsetMax = new Vector2(past, past);
                    img.uvRect = new Rect(0f, 1f, 1f, -span);
                    break;
            }
            return img;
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
            _toast = f.RT().At(0.5f, 1f, 0f, -36f, 900f, 100f);
            var t = Txt(f.transform, text, 32, Cream, Font3.Bold);
            t.RT().Fill(icon != null ? 100f : 30f, 8f, 30f, 8f);
            if (icon != null) Icon(f.transform, icon, 52f, icon == "icon_crown" ? Gold : (Color?)null).RT().At(0f, 0.5f, 30f, 0f, 52f, 52f);
            var cg = f.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            var rt = _toast;
            Runner.Tween(0.25f, k => { if (rt != null) { cg.alpha = k; rt.anchoredPosition = new Vector2(0f, -36f + (1f - k) * 120f); } });
            Runner.After(seconds, () => { if (rt != null) Runner.Tween(0.3f, k => { if (rt != null) cg.alpha = 1f - k; }, () => { if (rt != null) UnityEngine.Object.Destroy(rt.gameObject); }); });
        }

        /// <summary>A glass dialog with a title, body and a row of buttons. Returns its root so callers can add content (the panel is child 1).</summary>
        public static RectTransform Modal(string title, string body, params (string label, BtnStyle style, Action action)[] buttons)
        {
            var root = Rect(Top, "modal:" + title);
            Dim(root, 0.6f);
            // Tall enough for the words: nothing but buttons, a line or two, a paragraph.
            float height = body == null ? 400f : body.Length > 120 ? 640f : body.Length > 50 ? 520f : 460f;
            var panel = Frame(root, "panel", 32).RT().At(0.5f, 0.5f, 0f, 0f, 1100f, height);
            Keyline(panel);
            Pop(panel);
            var t = Title(panel, title, 56);
            t.name = "title";
            t.RT().At(0.5f, 1f, 0f, -44f, 1000f, 80f);
            ArrowRule(panel, 220f).RT().At(0.5f, 1f, 0f, -128f, 220f, 220f / 15f);
            if (body != null)
            {
                var b = Txt(panel, body, 34, Soft, Font3.Body);
                b.name = "body";
                b.RT().Fill(80f, 150f, 80f, 150f);
            }
            float w = Mathf.Min(400f, 960f / Mathf.Max(1, buttons.Length) - 20f);
            for (int i = 0; i < buttons.Length; i++)
            {
                var (label, style, action) = buttons[i];
                float x = (i - (buttons.Length - 1) * 0.5f) * (w + 24f);
                var btn = Btn(panel, label, style, () => { UnityEngine.Object.Destroy(root.gameObject); action?.Invoke(); }, null, 36);
                btn.RT().At(0.5f, 0f, x, 44f, w, 96f);
            }
            Game.Audio.Play(Sfx.UiOpen, 0.6f);
            return root;
        }

        /// <summary>
        /// Room for a crest across the top edge of a <see cref="Modal"/> (a medallion, the wax seal): the
        /// title, rule and body step down past its lower half. Returns the crest's box, centred on the edge.
        /// </summary>
        public static RectTransform ModalCrest(RectTransform modal, float size)
        {
            var panel = (RectTransform)modal.GetChild(1);
            float drop = size * 0.5f - 34f;
            foreach (string part in new[] { "title", "rule_arrow" })
                if (panel.Find(part) is RectTransform c) c.anchoredPosition += new Vector2(0f, -drop);
            if (panel.Find("body") is RectTransform b) b.offsetMax += new Vector2(0f, -drop);
            return Rect(panel, "crest").At(0.5f, 1f, 0f, size * 0.5f, size, size);
        }

        public static void Confirm(string title, string body, string yes, Action onYes, BtnStyle yesStyle = BtnStyle.Gold)
        {
            Modal(title, body, ("Cancel", BtnStyle.Wood, null), (yes, yesStyle, onYes));
        }

        // ------------------------------------------------------------------ motion
        public static void Pop(RectTransform rt, float seconds = 0.28f)
        {
            rt.localScale = Vector3.one * 0.92f;
            Runner.Tween(seconds, k => { if (rt != null) rt.localScale = Vector3.one * Mathf.LerpUnclamped(0.92f, 1f, Runner.EaseOutBack(k)); }, null, false);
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
            _target = 0.95f;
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

    /// <summary>
    /// Keeps a sliced meter fill as wide as its <see cref="Image.fillAmount"/> says, within its parent
    /// track (inset 3 px), and hides it when empty. Idle while the amount is unchanged.
    /// </summary>
    public sealed class FillWidth : MonoBehaviour
    {
        private const float Inset = 3f;
        private Image _img;
        private float _shown = -1f;

        private void Awake() => _img = GetComponent<Image>();

        private void LateUpdate()
        {
            float k = _img.fillAmount;
            if (Mathf.Approximately(k, _shown)) return;
            _shown = k;
            var rt = (RectTransform)transform;
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(k, 1f);
            rt.offsetMin = new Vector2(Inset, Inset);
            rt.offsetMax = new Vector2(Inset - 2f * Inset * k, -Inset);
            _img.enabled = k > 0.001f;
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

        /// <summary>Standard header over a shaded top edge: back button, the title beside it, coin purse on the right.</summary>
        protected Text Header(string title, Action back, bool showCoins = true)
        {
            UiKit.Scrim(Root, Edge.Top, 260f, 0.6f);
            if (back != null) UiKit.IconBtn(Root, "icon_back", back, 92f).RT().At(0f, 1f, 36f, -30f, 92f, 92f);
            var t = UiKit.Title(Root, title, 60);
            t.alignment = TextAnchor.MiddleLeft;
            t.RT().At(0f, 1f, back != null ? 156f : 48f, -30f, 1000f, 92f);
            if (showCoins) CoinPurse.Create(Root).At(1f, 1f, -36f, -32f, 300f, 88f);
            return t;
        }
    }

    /// <summary>Live coin balance display: a glass pill with the coin and the count.</summary>
    public sealed class CoinPurse : MonoBehaviour
    {
        private Text _t;
        private long _shown = -1;

        public static RectTransform Create(Transform parent)
        {
            var f = UiKit.Frame(parent, "button_dark", 32);
            var c = f.gameObject.AddComponent<CoinPurse>();
            UiKit.Icon(f.transform, "icon_coin", 52f).RT().At(0f, 0.5f, 18f, 0f, 52f, 52f);
            c._t = UiKit.Txt(f.transform, "", 36, UiKit.Cream, Font3.Bold, TextAnchor.MiddleRight);
            c._t.RT().Fill(84f, 0f, 28f, 0f);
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
