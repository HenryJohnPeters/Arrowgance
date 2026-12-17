using System.Collections;
using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// A living painted backdrop for menus: the era's sky gradient and its three parallax layers
    /// drifting slowly, with the odd arrow streaking across.
    /// </summary>
    public sealed class Backdrop : MonoBehaviour
    {
        private RawImage[] _layers = new RawImage[3];
        private readonly float[] _speed = { 0.004f, 0.009f, 0.018f };
        private float _nextStreak = 2f;

        public static Backdrop Create(Transform parent, EraDef era, float dim = 0f)
        {
            var root = UiKit.Rect(parent, "backdrop");
            root.Fill(-300f, -300f, -300f, -300f); // reach under notches and past the safe area
            var b = root.gameObject.AddComponent<Backdrop>();
            var sky = root.gameObject.AddComponent<RawImage>();
            sky.texture = UiKit.Gradient(U.Hex(era.skyLow), U.Hex(era.skyMid), U.Hex(era.skyTop));
            sky.raycastTarget = false;
            string[] names = { "far", "mid", "near" };
            float[] heights = { 0.62f, 0.5f, 0.36f };
            for (int i = 0; i < 3; i++)
            {
                var rt = UiKit.Rect(root, names[i]);
                rt.anchorMin = new Vector2(0f, 0f); rt.anchorMax = new Vector2(1f, heights[i]);
                rt.offsetMin = rt.offsetMax = Vector2.zero;
                var img = rt.gameObject.AddComponent<RawImage>();
                img.texture = SpriteBank.Tex("Backgrounds/" + era.id + "_" + names[i], 512, 192, true);
                img.raycastTarget = false;
                Color c = i == 0 ? Color.Lerp(Color.white, U.Hex(era.haze), 0.3f) : Color.white.Mul(1f - i * 0.05f);
                c.a = 1f;
                img.color = c;
                b._layers[i] = img;
            }
            if (dim > 0f) UiKit.Block(root, new Color(0.02f, 0.02f, 0.05f, dim), "dim").RT().Fill();
            b.Layout();
            return b;
        }

        private void Layout()
        {
            for (int i = 0; i < 3; i++)
            {
                var img = _layers[i];
                var rt = img.rectTransform;
                float aspect = img.texture.width / (float)img.texture.height;
                float w = rt.rect.width, h = Mathf.Max(1f, rt.rect.height);
                img.uvRect = new Rect(img.uvRect.x, 0f, Mathf.Max(0.2f, w / (h * aspect)), 1f);
            }
        }

        private void Update()
        {
            for (int i = 0; i < 3; i++)
            {
                var r = _layers[i].uvRect;
                r.x += _speed[i] * Time.unscaledDeltaTime;
                if (r.width < 0.21f) Layout();
                _layers[i].uvRect = r;
            }
            _nextStreak -= Time.unscaledDeltaTime;
            if (_nextStreak <= 0f)
            {
                _nextStreak = Random.Range(3f, 7f);
                var img = UiKit.Img(transform, SpriteBank.Get("Gear/arrow_standard", 0.5f, 0.5f, 100f, 128, 32), Color.white, "streak");
                var rt = img.RT().At(0f, 0.5f, -200f, Random.Range(-80f, 380f), 128f, 32f);
                float rise = Random.Range(-120f, 160f);
                rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(rise, 2600f) * Mathf.Rad2Deg);
                Runner.Tween(1.4f, k => { if (rt != null) rt.anchoredPosition = new Vector2(-200f + k * 2600f, rt.anchoredPosition.y + rise * Time.unscaledDeltaTime / 1.4f); }, () => { if (rt != null) Destroy(rt.gameObject); }, false);
            }
        }
    }

    public sealed class SplashScreen : UiScreen
    {
        private Image _bar;
        private Text _prompt;
        private float _t;
        private bool _ready;

        protected override void Build()
        {
            UiKit.Block(UiKit.Rect(Root, "bg").Fill(-400f, -400f, -400f, -400f), U.Hex("0E1220")).RT().Fill();
            var glow = UiKit.Img(Root, SpriteBank.Get("Fx/glow", 0.5f, 0.5f, 100f, 256, 256), new Color(1f, 0.78f, 0.4f, 0.16f), "glow");
            glow.RT().At(0.5f, 0.55f, 0f, 0f, 1500f, 1500f);
            var logo = UiKit.Img(Root, SpriteBank.Ui("logo", 1024), Color.white, "logo");
            logo.RT().At(0.5f, 0.58f, 0f, 0f, 1000f, 500f);
            var cg = logo.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            var arrow = UiKit.Img(Root, SpriteBank.Ui("splash_arrow", 512), Color.white, "arrow");
            var art = arrow.RT().At(0.5f, 0.58f, -1600f, 120f, 512f, 128f);
            Game.Audio.Play(Sfx.Whoosh, 0.8f);
            Runner.Tween(0.6f, k => { if (art != null) art.anchoredPosition = new Vector2(Mathf.Lerp(-1600f, 1600f, k), 120f - Mathf.Sin(k * Mathf.PI) * 160f); }, () => { if (art != null) Destroy(art.gameObject); }, false);
            Runner.After(0.35f, () => Runner.Tween(0.7f, k => { if (cg != null) { cg.alpha = k; logo.RT().localScale = Vector3.one * Mathf.LerpUnclamped(1.15f, 1f, Runner.EaseOutBack(k)); } }));

            var tag = UiKit.Overline(Root, "Fire recklessly.  Steer responsibly.", 26, UiKit.Soft, TextAnchor.MiddleCenter);
            tag.RT().At(0.5f, 0.25f, 0f, 0f, 1400f, 60f);
            _bar = UiKit.Bar(Root, UiKit.Gold);
            _bar.transform.parent.RT().At(0.5f, 0.15f, 0f, 0f, 520f, 20f);
            _bar.fillAmount = 0f;
            _prompt = UiKit.Txt(Root, "", 30, UiKit.Soft, Font3.Bold);
            _prompt.RT().At(0.5f, 0.08f, 0f, 0f, 1200f, 50f);

            if (Game.Save.RecoveredFromCorruption)
                UiKit.Modal("A Small Mishap", "Your saved progress could not be read and has been started afresh. We are terribly sorry. The bow is unrepentant.", ("Understood", BtnStyle.Gold, null));
        }

        private void Update()
        {
            _t += Time.unscaledDeltaTime;
            float p = Game.Audio.Progress;
            _bar.fillAmount = Mathf.MoveTowards(_bar.fillAmount, p, Time.unscaledDeltaTime * 1.5f);
            if (!_ready && Game.Audio.Ready && _t > 2.2f)
            {
                _ready = true;
                _bar.transform.parent.gameObject.SetActive(false);
                _prompt.text = "Tap to begin";
            }
            if (_ready) _prompt.color = UiKit.Cream.WithA(0.55f + 0.45f * Mathf.Sin(_t * 3f));
            else _prompt.text = p < 0.99f ? "Tuning the orchestra…" : "Sharpening arrows…";
            if (_ready && (Input.GetMouseButtonDown(0) || Input.touchCount > 0 || _t > 9f)) Game.Flow.MainMenu();
        }
    }

    public sealed class MainMenuScreen : UiScreen
    {
        // The logo's wordmark and the button column share one measure, set from the bottom-left so
        // the group keeps its proportions on any safe area.
        private const float Left = 96f, Measure = 656f, ColumnBottom = 110f;

        protected override void Build()
        {
            var profile = Game.Profile;
            var frontier = profile.Frontier();
            var era = frontier != null ? EraCatalog.Get(frontier.eraId) : EraCatalog.All[0];
            Backdrop.Create(Root, era);
            // Calm ground under the column and along the bottom; the era's art stays bright on the right.
            UiKit.Scrim(Root, Edge.Left, 1180f, 0.85f);
            UiKit.Scrim(Root, Edge.Bottom, 240f, 0.5f);

            // The wordmark fills 840 of the logo's 1024 px, centred: scale the box so it spans the measure.
            float logoW = Measure * 1024f / 840f;
            var logo = UiKit.Img(Root, SpriteBank.Ui("logo", 1024), Color.white, "logo");
            logo.RT().At(0f, 0f, Left - (logoW - Measure) * 0.5f, ColumnBottom + 398f, logoW, logoW * 0.5f);

            UiKit.IconBtn(Root, "icon_settings", () => Game.Flow.Settings(), 88f).RT().At(1f, 1f, -352f, -32f, 88f, 88f);
            CoinPurse.Create(Root).At(1f, 1f, -36f, -32f, 300f, 88f);

            var col = UiKit.Rect(Root, "buttons").At(0f, 0f, Left, ColumnBottom, Measure, 380f);
            ContinueButton(col, profile, frontier, era).RT().At(0.5f, 1f, 0f, 0f, Measure, 132f);

            const float gap = 16f;
            float tileW = (Measure - gap * 3f) / 4f;
            UiKit.Tile(col, "Timeline", "icon_timeline", () => Game.Flow.Timeline()).RT().At(0f, 1f, 0f, -148f, tileW, 132f);
            UiKit.Tile(col, "Armoury", "icon_bow", () => Game.Flow.Armoury()).RT().At(0f, 1f, (tileW + gap), -148f, tileW, 132f);
            var daily = UiKit.Tile(col, "Daily", "icon_daily", () => Game.Flow.Daily());
            daily.RT().At(0f, 1f, (tileW + gap) * 2f, -148f, tileW, 132f);
            int today = DailyChallenge.DayNumber(System.DateTime.UtcNow);
            if (DailyChallenge.For(today, profile) == null) daily.SetEnabled(false);
            else if (!DailyChallenge.IsDoneToday(profile, today)) Badge(daily.transform);
            UiKit.Tile(col, "Records", "icon_trophy", () => Game.Flow.Achievements()).RT().At(0f, 1f, (tileW + gap) * 3f, -148f, tileW, 132f);
            var shop = UiKit.Btn(col, "Tailor & Trader", BtnStyle.Dark, () => Game.Flow.Shop(), "icon_shop", 30);
            shop.RT().At(0.5f, 1f, 0f, -296f, Measure, 84f);
            // A second pane of the same glass under the label, so the scenery behind (a spire, a cross) cannot read as part of it.
            var pane = UiKit.Frame(shop.transform, "button_dark", 32);
            pane.RT().Fill();
            pane.transform.SetAsFirstSibling();
            UiKit.StaggerIn(col, new Vector2(-60f, 0f), 0.045f);
            UiKit.FadeIn(logo.gameObject.AddComponent<CanvasGroup>(), 0.5f);

            WarrantUi.MenuCard(Root);
            Progress(profile);
            UiKit.Overline(Root, "Fire recklessly.  Steer responsibly.", 22, UiKit.Cream.WithA(0.72f), TextAnchor.MiddleRight)
                .RT().At(1f, 0f, -44f, 118f, 1000f, 36f);
        }

        /// <summary>The gold button: a disc with the play glyph, "Continue", and where that leads underneath.</summary>
        private static Button ContinueButton(RectTransform col, Profile profile, MissionDef frontier, EraDef era)
        {
            string cont = frontier == null || profile.data.missions.Count == 0 ? "Begin" : "Continue";
            var c = UiKit.Btn(col, cont, BtnStyle.Gold, () => Game.Flow.Continue(), null, 46);
            UiKit.Disc(c.transform, 76f, UiKit.Ink.WithA(0.12f)).RT().At(0f, 0.5f, 28f, 0f, 76f, 76f);
            UiKit.Icon(c.transform, "icon_play", 34f, UiKit.Ink).RT().At(0f, 0.5f, 52f, 0f, 34f, 34f);
            var title = c.transform.Find("text").GetComponent<Text>();
            title.alignment = TextAnchor.MiddleLeft;
            if (frontier == null) { title.RT().Fill(128f, 0f, 24f, 0f); return c; }
            title.RT().Fill(128f, 54f, 24f, 14f);
            string where = era.name + "  ·  " + frontier.index + ". " + frontier.title;
            if (profile.RequiresPremium(frontier)) where = "Next: " + frontier.title + "  ·  Royal Warrant";
            UiKit.Txt(c.transform, where, 24, UiKit.Ink.WithA(0.72f), Font3.Body, TextAnchor.MiddleLeft).RT().Fill(130f, 22f, 24f, 78f);
            return c;
        }

        /// <summary>Bottom right: stars and relics on a glass pill that sizes itself to its numbers.</summary>
        private void Progress(Profile profile)
        {
            var chip = UiKit.Frame(Root, "button_dark", 32).RT().At(1f, 0f, -36f, 40f, 300f, 64f);
            UiKit.Stats(chip, 28, UiKit.Cream, TextAnchor.MiddleCenter,
                ("icon_star", profile.TotalStars + " / " + profile.OwnedMissionCount * 3),
                ("icon_relic", profile.RelicCount + " relics"));
            chip.GetComponent<HorizontalLayoutGroup>().padding = new RectOffset(22, 26, 0, 0);
            chip.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        /// <summary>A small notification dot in a button's corner.</summary>
        public static void Badge(Transform t)
        {
            UiKit.Disc(t, 22f, UiKit.Coral, "badge").RT().At(1f, 1f, -14f, -14f, 22f, 22f);
        }
    }

    public sealed class LoadingScreen : UiScreen
    {
        public float Progress;
        private Image _bar;
        private Text _tip;

        protected override void Build() { }

        public void Setup(MissionDef m, DailyChallenge daily)
        {
            var era = EraCatalog.Get(m.eraId);
            Backdrop.Create(Root, era, 0.45f);
            UiKit.Scrim(Root, Edge.Bottom, 420f, 0.6f);
            UiKit.Img(Root, SpriteBank.Ui("era_" + era.id, 256), Color.white, "seal").RT().At(0.5f, 0.68f, 0f, 0f, 180f, 180f);
            UiKit.Overline(Root, daily != null ? "Daily contract  ·  " + daily.title : era.name + "  ·  Contract " + m.index + " of " + era.Missions.Length, 24, UiKit.Gold, TextAnchor.MiddleCenter)
                .RT().At(0.5f, 0.53f, 0f, 0f, 1500f, 40f);
            UiKit.Title(Root, m.title, 80).RT().At(0.5f, 0.45f, 0f, 0f, 1600f, 110f);
            _bar = UiKit.Bar(Root, UiKit.Gold);
            _bar.transform.parent.RT().At(0.5f, 0.31f, 0f, 0f, 520f, 20f);
            _bar.fillAmount = 0f;
            _tip = UiKit.Txt(Root, m.hint ?? "", 32, UiKit.Soft, Font3.Body, TextAnchor.MiddleCenter, true);
            _tip.RT().At(0.5f, 0.15f, 0f, 0f, 1400f, 120f);
        }

        private void Update()
        {
            if (_bar != null) _bar.fillAmount = Mathf.MoveTowards(_bar.fillAmount, Progress, Time.unscaledDeltaTime * 3f);
        }
    }

    /// <summary>Portrait, name and a typed-out line; tap to finish the line, tap again for the next.</summary>
    public sealed class DialogueScreen : UiScreen
    {
        public bool Done { get; private set; }
        private EraDef _era;
        private List<LineDef> _lines;
        private int _i = -1;
        private Image _portrait;
        private Text _name, _text;
        private string _full;
        private float _shown;
        private RectTransform _panel;

        protected override void Build()
        {
            var dim = UiKit.Dim(Root, 0.45f);
            var skip = UiKit.Btn(Root, "Skip", BtnStyle.Dark, Finish, "icon_next", 30);
            skip.RT().At(1f, 1f, -32f, -32f, 200f, 84f);
            _panel = UiKit.Frame(Root, "panel", 32).RT().At(0.5f, 0f, 0f, 40f, 1700f, 330f);
            var frame = UiKit.Frame(_panel, "panel_dark", 32);
            frame.RT().At(0f, 0.5f, 30f, 0f, 270f, 270f);
            _portrait = UiKit.Img(frame.transform, null, Color.white, "portrait");
            _portrait.RT().Fill(12f, 12f, 12f, 12f);
            _name = UiKit.Txt(_panel, "", 42, UiKit.Gold, Font3.Display, TextAnchor.UpperLeft);
            _name.RT().Fill(340f, 230f, 40f, 34f);
            _text = UiKit.Txt(_panel, "", 40, UiKit.Cream, Font3.Body, TextAnchor.UpperLeft);
            _text.RT().Fill(340f, 30f, 80f, 104f);
            UiKit.Icon(_panel, "icon_next", 36f, UiKit.Soft).RT().At(1f, 0f, -34f, 30f, 36f, 36f);
            var hit = dim.gameObject.AddComponent<Button>();
            hit.transition = Selectable.Transition.None;
            hit.onClick.AddListener(Advance);
            var hit2 = _panel.gameObject.AddComponent<Button>();
            hit2.transition = Selectable.Transition.None;
            hit2.onClick.AddListener(Advance);
            _panel.GetComponent<Image>().raycastTarget = true;
        }

        public void Play(EraDef era, List<LineDef> lines)
        {
            _era = era;
            _lines = lines;
            Next();
        }

        private void Next()
        {
            _i++;
            if (_lines == null || _i >= _lines.Count) { Finish(); return; }
            var l = _lines[_i];
            string who = l.who;
            string portrait, name;
            switch (who)
            {
                case "hero": portrait = "portrait_hero"; name = "The Mercenary"; break;
                case "narrator": portrait = "portrait_narrator"; name = ""; break;
                case "client": portrait = "portrait_" + _era.id; name = _era.client; break;
                default: portrait = "portrait_narrator"; name = who; break;
            }
            _portrait.sprite = SpriteBank.Ui(portrait, 256);
            _name.text = name;
            _text.fontStyle = who == "narrator" ? FontStyle.Italic : FontStyle.Normal;
            _full = l.text;
            _shown = 0f;
            _text.text = "";
            Game.Audio.Play(Sfx.UiOpen, 0.35f, who == "hero" ? 0.8f : 1.1f);
        }

        private void Advance()
        {
            if (_full != null && _shown < _full.Length) { _shown = _full.Length; _text.text = _full; return; }
            Next();
        }

        private void Update()
        {
            if (_full == null || _shown >= _full.Length) return;
            _shown = Mathf.Min(_full.Length, _shown + Time.unscaledDeltaTime * 55f);
            _text.text = _full.Substring(0, (int)_shown);
        }

        private void Finish()
        {
            if (Done) return;
            Done = true;
            Close(0.2f);
        }
    }

    /// <summary>The time portal: the bow tears a hole in history and the era card appears.</summary>
    public sealed class PortalScreen : UiScreen
    {
        public bool Done { get; private set; }

        protected override void Build() { }

        public void Play(EraDef era, bool firstEver) => StartCoroutine(Run(era, firstEver));

        private IEnumerator Run(EraDef era, bool firstEver)
        {
            var bg = UiKit.Block(Root, U.Hex("05060C"), "void");
            bg.RT().Fill(-400f, -400f, -400f, -400f);
            bg.raycastTarget = true;
            var portal = UiKit.Img(Root, SpriteBank.Ui("portal", 512), Color.white, "portal");
            var prt = portal.RT().At(0.5f, 0.5f, 0f, 0f, 700f, 700f);
            var flash = UiKit.Block(Root, Color.white, "flash");
            flash.RT().Fill(-400f, -400f, -400f, -400f);
            flash.color = new Color(1f, 1f, 1f, 0f);
            Game.Audio.Play(Sfx.PortalOpen, 1f);
            Haptics.Play(Haptic.Heavy);
            float t = 0f;
            while (t < 2.2f)
            {
                t += Time.unscaledDeltaTime;
                float k = t / 2.2f;
                prt.localRotation = Quaternion.Euler(0f, 0f, -t * 220f * (1f + k * 2f));
                prt.localScale = Vector3.one * Mathf.Lerp(0.05f, 3.2f, k * k);
                flash.color = new Color(1f, 1f, 1f, Mathf.Clamp01((k - 0.75f) * 4f));
                yield return null;
            }
            Destroy(portal.gameObject);
            Backdrop.Create(Root, era, 0.2f).transform.SetSiblingIndex(1);
            var seal = UiKit.Img(Root, SpriteBank.Ui("era_" + era.id, 256), Color.white, "seal");
            seal.RT().At(0.5f, 0.62f, 0f, 0f, 260f, 260f);
            UiKit.CineTitle(Root, era.name, 110).RT().At(0.5f, 0.42f, 0f, 0f, 1700f, 140f);
            UiKit.Txt(Root, era.period, 44, UiKit.Cream, Font3.Display, TextAnchor.MiddleCenter, true).RT().At(0.5f, 0.31f, 0f, 0f, 1400f, 70f);
            UiKit.Txt(Root, era.tagline, 36, UiKit.Cream.WithA(0.85f), Font3.Body, TextAnchor.MiddleCenter, true).RT().At(0.5f, 0.24f, 0f, 0f, 1400f, 60f);
            flash.transform.SetAsLastSibling();
            Game.Audio.PlayMusic(era.id);
            t = 0f;
            while (t < 0.6f) { t += Time.unscaledDeltaTime; flash.color = new Color(1f, 1f, 1f, 1f - t / 0.6f); yield return null; }
            t = 0f;
            while (t < 2.6f && !(t > 0.8f && (Input.GetMouseButtonDown(0) || Input.touchCount > 0))) { t += Time.unscaledDeltaTime; yield return null; }
            Done = true;
            Close(0.4f);
        }
    }

    public sealed class CreditsScreen : UiScreen
    {
        public bool finale;
        private RectTransform _roll;
        private Text _text;
        private float _end;

        protected override void Build()
        {
            Backdrop.Create(Root, EraCatalog.LastLaunchEra, 0.55f);
            UiKit.Scrim(Root, Edge.Top, 220f, 0.55f);
            // The roll hangs from its top edge, which starts just below the screen, and rises: the logo
            // first, then the names with their roles in gold.
            _roll = UiKit.Rect(Root, "roll");
            _roll.anchorMin = _roll.anchorMax = new Vector2(0.5f, 0f);
            _roll.pivot = new Vector2(0.5f, 1f);
            _roll.sizeDelta = new Vector2(1400f, 2600f);
            _roll.anchoredPosition = new Vector2(0f, -20f);
            UiKit.Img(_roll, SpriteBank.Ui("logo", 1024), Color.white, "logo").RT().At(0.5f, 1f, 0f, 0f, 840f, 420f);
            UiKit.IconBtn(Root, "icon_back", () => Game.Flow.MainMenu(), 92f).RT().At(0f, 1f, 36f, -30f, 92f, 92f);
            Game.Audio.PlayMusic("menu");
        }

        // The words wait for Start: the flow sets finale after the screen opens.
        private void Start()
        {
            string text =
                "A game about a man, a bow, and several thousand years of poor decisions.\n\n\n" +
                "<color=#EDC265>Design, code, levels, art, music and sound</color>\nmade with code, by an unusually patient studio\n\n" +
                "<color=#EDC265>Fonts</color>\nAlmendra by Ana Sanfelippo\nAlegreya Sans by Huerta Tipográfica\n(SIL Open Font License)\n\n" +
                "<color=#EDC265>Engine</color>\nUnity\n\n\n" +
                (finale ? "The mercenary lowered his bow.\nFor once, it was quiet.\n\nIt did not stay that way.\n\n\n" : "") +
                "Thank you for playing.\n\nFire recklessly.\nSteer responsibly.";
            _text = UiKit.Txt(_roll, text, 40, UiKit.Cream, Font3.Body, TextAnchor.UpperCenter, true);
            _text.RT().Fill(0f, 0f, 0f, 470f);
            _text.lineSpacing = 1.15f;
        }

        private void Update()
        {
            _roll.anchoredPosition += new Vector2(0f, 70f * Time.unscaledDeltaTime);
            // Done once the last line has cleared the top of the screen.
            if (_text == null) return;
            if (_end <= 0f) _end = 1200f + 470f + _text.preferredHeight;
            if (_roll.anchoredPosition.y > _end) Game.Flow.MainMenu();
        }
    }
}
