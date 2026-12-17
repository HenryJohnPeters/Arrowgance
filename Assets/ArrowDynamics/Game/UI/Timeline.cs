using System;
using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// The interactive timeline: eras as seals strung along a line through history, and the
    /// selected era's twenty contracts laid out as a winding trail of wax-sealed nodes. The launch
    /// campaign and the premium eras (The Extended Warranty) are two tracks, one shown at a time.
    /// </summary>
    public sealed class TimelineScreen : UiScreen
    {
        private RectTransform _eraRow, _page;
        private string _era;
        private bool? _premiumTrack;
        private Backdrop _backdrop;
        private readonly Dictionary<string, RectTransform> _seals = new Dictionary<string, RectTransform>();

        protected override void Build()
        {
            _page = UiKit.Rect(Root, "page");
            Header("Timeline", () => Game.Flow.MainMenu());
            _eraRow = UiKit.Rect(Root, "eras").At(0.5f, 1f, 0f, -132f, 1700f, 170f);
        }

        /// <summary>The seals of one track, plus the button that switches to the other track.</summary>
        private void BuildRow(bool premium)
        {
            _premiumTrack = premium;
            _seals.Clear();
            foreach (Transform c in _eraRow) Destroy(c.gameObject);
            var eras = new List<EraDef>();
            bool anyPremium = false;
            foreach (var e in EraCatalog.All)
            {
                if (e.Premium) anyPremium = true;
                if (e.Premium == premium) eras.Add(e);
            }
            // Seals share the left of the row; the track switch sits at the right end.
            const float span = 1200f, centre = -190f;
            if (anyPremium)
            {
                var sw = premium
                    ? UiKit.Btn(_eraRow, "Campaign", BtnStyle.Wood, () => Select(Landing(false)), "icon_back", 30)
                    : UiKit.Btn(_eraRow, "Extended Warranty", BtnStyle.Wood, () => Select(Landing(true)), "icon_warranty", 26);
                sw.RT().At(0.5f, 0.5f, 710f, 0f, 300f, 110f);
            }
            float width = anyPremium ? span : 1600f, mid = anyPremium ? centre : 0f;
            var line = UiKit.Block(_eraRow, UiKit.Cream.WithA(0.28f), "line");
            line.RT().At(0.5f, 0.5f, mid, 0f, width, 3f);
            line.transform.SetAsFirstSibling();
            for (int i = 0; i < eras.Count; i++)
            {
                var era = eras[i];
                float x = eras.Count == 1 ? mid : mid + (i - (eras.Count - 1) * 0.5f) * (width / (eras.Count - 1));
                bool open = Game.Profile.IsEraUnlocked(era);
                var b = UiKit.Btn(_eraRow, null, BtnStyle.Dark, () => Select(era.id));
                // Seals stand on their own rather than on a button plate.
                var img = b.GetComponent<Image>();
                img.type = Image.Type.Simple;
                img.sprite = SpriteBank.Ui("era_" + era.id, 256);
                img.preserveAspect = true;
                img.color = open ? Color.white : new Color(0.35f, 0.35f, 0.4f);
                b.targetGraphic = img;
                var rt = b.RT().At(0.5f, 0.5f, x, 0f, 140f, 140f);
                if (!open) UiKit.Icon(rt, "icon_lock", 52f, UiKit.Cream).RT().At(0.5f, 0.5f, 0f, 0f, 52f, 52f);
                if (!Game.Profile.IsPremium && Profile.IsWarrantEra(era)) WarrantUi.Badge(rt, 56f, 4f);
                _seals[era.id] = rt;
            }
        }

        /// <summary>Where switching to a track lands: its furthest open era, else its first.</summary>
        private static string Landing(bool premium)
        {
            var p = Game.Profile;
            EraDef first = null, best = null;
            foreach (var e in EraCatalog.All)
            {
                if (e.Premium != premium) continue;
                if (first == null) first = e;
                if (p.IsEraUnlocked(e)) best = e;
            }
            return (best ?? first ?? EraCatalog.All[0]).id;
        }

        public void Select(string eraId)
        {
            var era = EraCatalog.Get(eraId) ?? EraCatalog.All[0];
            if (_era == era.id) return;
            bool first = _era == null;
            _era = era.id;
            // Switching track (or the first visit) builds a fresh row of seals: those snap to size, the rest ease.
            bool rebuilt = _premiumTrack != era.Premium;
            if (rebuilt) BuildRow(era.Premium);
            foreach (var kv in _seals)
            {
                var rt = kv.Value;
                float to = kv.Key == era.id ? 1.25f : 0.9f;
                if (first || rebuilt) { rt.localScale = Vector3.one * to; continue; }
                float from = rt.localScale.x;
                Runner.Tween(0.3f, k => { if (rt != null) rt.localScale = Vector3.one * Mathf.LerpUnclamped(from, to, Runner.EaseOutBack(k)); }, null, false);
            }
            foreach (Transform c in _page) Destroy(c.gameObject);
            _backdrop = Backdrop.Create(_page, era, 0.25f);
            _page.SetAsFirstSibling();
            Game.Audio.Play(Sfx.Whoosh, 0.4f);
            BuildPage(era);
            if (!first)
            {
                // The new era's page slides up into place as it fades in.
                var cg = _page.gameObject.Ensure<CanvasGroup>();
                var page = _page;
                UiKit.FadeIn(cg, 0.22f);
                Runner.Tween(0.3f, k => { if (page != null) page.anchoredPosition = new Vector2(0f, Mathf.Lerp(-40f, 0f, 1f - (1f - k) * (1f - k))); }, null, false);
            }
        }

        private void BuildPage(EraDef era)
        {
            var profile = Game.Profile;
            bool open = profile.IsEraUnlocked(era);
            var info = UiKit.Rect(_page, "info").At(0f, 1f, 60f, -340f, 560f, 640f);
            var card = UiKit.Frame(info, "panel", 32);
            card.RT().Fill();
            UiKit.Overline(info, era.period, 22, UiKit.Gold, TextAnchor.MiddleCenter).RT().At(0.5f, 1f, 0f, -34f, 520f, 34f);
            UiKit.Title(info, era.name, 52).RT().At(0.5f, 1f, 0f, -66f, 520f, 72f);
            var portrait = UiKit.Img(info, SpriteBank.Ui("portrait_" + era.id, 256), Color.white, "client");
            portrait.RT().At(0.5f, 1f, 0f, -152f, 196f, 196f);
            UiKit.Txt(info, era.client, 30, UiKit.Cream, Font3.Bold).RT().At(0.5f, 1f, 0f, -358f, 500f, 40f);
            UiKit.Txt(info, era.clientTitle, 26, UiKit.Soft, Font3.Body).RT().At(0.5f, 1f, 0f, -396f, 500f, 36f);
            int stars = profile.EraStars(era), max = era.Missions.Length * 3;
            int relics = 0;
            foreach (var m in era.Missions) if (profile.Record(m.id)?.relic == true) relics++;
            UiKit.Block(info, UiKit.Cream.WithA(0.1f), "rule").RT().At(0.5f, 0f, 0f, 176f, 460f, 2f);
            UiKit.Stats(UiKit.Rect(info, "stats").At(0.5f, 0f, 0f, 118f, 520f, 48f), 28, UiKit.Cream, TextAnchor.MiddleCenter,
                ("icon_star", stars + " / " + max), ("icon_relic", relics + " / " + era.Missions.Length));
            if (era.rewardBow != null)
                UiKit.Txt(info, "Defeat the boss to claim\n<color=#EDC265><b>" + Balance.Bow(era.rewardBow).name + "</b></color>", 26, UiKit.Soft, Font3.Body).RT().At(0.5f, 0f, 0f, 30f, 520f, 76f);
            if (profile.HasFlag("arrived:" + era.id))
                // Beside the client: hear their opening scene again.
                UiKit.IconBtn(info, "icon_replay", () => Game.Flow.StartCoroutine(Game.Flow.Talk(era, era.arrival)), 72f).RT().At(0.5f, 1f, 156f, -214f, 72f, 72f);
            if (!profile.IsPremium && Profile.IsWarrantEra(era))
            {
                string label = "Contracts " + (Balance.TasterContracts + 1) + "–" + era.Missions.Length + ": Royal Warrant";
                UiKit.Btn(_page, label, BtnStyle.Gold, () => Game.Flow.Warrant(() => Game.Flow.Timeline(era.id)), "icon_crown", 28).RT().At(0f, 0f, 60f, 8f, 560f, 84f);
            }

            if (!profile.Owns(era))
            {
                // A premium era the player has not bought: the offer, never a dead end.
                var offer = Balance.Product(Balance.ProductWarranty);
                var panel = UiKit.Frame(_page, "panel_dark", 32).RT().At(0.5f, 0.42f, 300f, 0f, 1000f, 420f);
                UiKit.Icon(panel, "icon_warranty", 120f).RT().At(0.5f, 1f, 0f, -24f, 120f, 120f);
                UiKit.Title(panel, offer.name, 52).RT().At(0.5f, 1f, 0f, -146f, 900f, 70f);
                UiKit.Txt(panel, "The bow came with one previous owner. This is the small print.\n" + offer.desc, 32, UiKit.Cream, Font3.Body).RT().Fill(40f, 120f, 40f, 216f);
                UiKit.Btn(panel, Game.Store.Available ? Game.Store.Price(offer.id) : "Tailor & Trader", BtnStyle.Gold,
                    () => Game.Flow.Shop(() => Game.Flow.Timeline(era.id)), "icon_shop", 34).RT().At(0.5f, 0f, 0f, 24f, 380f, 90f);
                return;
            }

            if (!open)
            {
                var prev = EraCatalog.Previous(era) ?? EraCatalog.FirstLaunchEra;
                var lockPanel = UiKit.Frame(_page, "panel_dark", 32).RT().At(0.5f, 0.42f, 300f, 0f, 1000f, 360f);
                UiKit.Icon(lockPanel, "icon_lock", 88f, UiKit.Soft).RT().At(0.5f, 1f, 0f, -48f, 88f, 88f);
                UiKit.Txt(lockPanel, "The bow has not brought you here yet.\nDefeat the boss of <b>" + prev.name + "</b> to open the portal.", 36, UiKit.Cream, Font3.Body).RT().Fill(40f, 30f, 40f, 160f);
                return;
            }

            // Twenty contracts along a gentle S-curve: four rows of five, alternating direction, kept clear
            // of the seals above.
            var grid = UiKit.Rect(_page, "trail").At(1f, 0f, -60f, 40f, 1180f, 740f);
            var ms = era.Missions;
            Vector2 Pos(int i)
            {
                int row = i / 5, col = i % 5;
                if ((row & 1) == 1) col = 4 - col;
                return new Vector2(-470f + col * 235f, 290f - row * 186f);
            }
            for (int i = 0; i + 1 < ms.Length; i++)
            {
                Vector2 a = Pos(i), b = Pos(i + 1);
                var seg = UiKit.Block(grid, profile.IsCompleted(ms[i].id) ? UiKit.Gold.WithA(0.9f) : UiKit.Cream.WithA(0.3f), "path");
                var rt = seg.RT().At(0.5f, 0.5f, (a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f, Vector2.Distance(a, b), 4f);
                rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg);
            }
            for (int i = 0; i < ms.Length; i++) Node(grid, ms[i], Pos(i));
        }

        private void Node(RectTransform parent, MissionDef m, Vector2 pos)
        {
            var profile = Game.Profile;
            bool unlocked = profile.IsMissionUnlocked(m);
            bool sealedByWarrant = profile.RequiresPremium(m);
            var rec = profile.Record(m.id);
            bool boss = m.type == MissionType.Boss;
            // Gold marks the one to play next; finished contracts are slate, locked ones glass.
            bool done = rec != null && rec.completed, next = unlocked && !sealedByWarrant && !done;
            var b = UiKit.Btn(parent, null, next ? BtnStyle.Gold : done ? BtnStyle.Wood : BtnStyle.Dark, () =>
            {
                if (sealedByWarrant) Game.Flow.Warrant(() => Game.Flow.Timeline(m.eraId), m);
                else if (unlocked) MissionCard.Open(m, null);
                else UiKit.Toast("Finish the previous contract first.", "icon_lock");
            });
            float size = boss ? 170f : 140f;
            var rt = b.RT().At(0.5f, 0.5f, pos.x, pos.y, size, size);
            UiKit.Txt(rt, m.index.ToString(), boss ? 56 : 46, next ? UiKit.Ink : UiKit.Cream, Font3.Title).RT().At(0.5f, 0.5f, 0f, 14f, 120f, 70f);
            if (sealedByWarrant)
            {
                // Beyond the taster: the crown says what opens it, whether or not progression has reached it yet.
                UiKit.Icon(rt, unlocked ? "icon_crown" : "icon_lock", 44f, unlocked ? UiKit.Gold : UiKit.Soft).RT().At(0.5f, 0.5f, 0f, -32f, 44f, 44f);
                if (!unlocked) WarrantUi.Badge(rt, 40f, 4f);
                if (unlocked) rt.gameObject.AddComponent<Pulse>().amount = 0.06f;
                return;
            }
            if (!unlocked) { UiKit.Icon(rt, "icon_lock", 44f, UiKit.Soft).RT().At(0.5f, 0.5f, 0f, -32f, 44f, 44f); return; }
            // The contract type on a small dark disc at the corner, legible on gold and slate alike.
            var tag = UiKit.Disc(rt, 52f, UiKit.Night).RT().At(0f, 1f, -10f, 10f, 52f, 52f);
            UiKit.Icon(tag, "icon_type_" + m.type.ToString().ToLowerInvariant(), 30f, UiKit.Cream).RT().At(0.5f, 0.5f, 0f, 0f, 30f, 30f);
            int stars = rec != null ? rec.Stars : 0;
            for (int s = 0; s < 3; s++) UiKit.Icon(rt, s < stars ? "icon_star" : "icon_star_empty", 38f).RT().At(0.5f, 0f, (s - 1) * 38f, -18f, 40f, 40f);
            if (rec != null && rec.relic) UiKit.Icon(rt, "icon_relic", 40f).RT().At(1f, 1f, 8f, 8f, 44f, 44f);
            if (next) rt.gameObject.AddComponent<Pulse>().amount = 0.035f; // the next contract breathes, gently
        }
    }

    public sealed class Pulse : MonoBehaviour
    {
        public float amount = 0.05f, speed = 3f;
        private void Update() => transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * speed) * amount);
    }

    /// <summary>The contract: who, what, the two optional objectives, best score, and what to pack.</summary>
    public static class MissionCard
    {
        public static void Open(MissionDef m, DailyChallenge daily)
        {
            var profile = Game.Profile;
            if (daily == null && profile.RequiresPremium(m)) { Game.Flow.Warrant(() => Game.Flow.Timeline(m.eraId), m); return; }
            var era = EraCatalog.Get(m.eraId);
            var rec = profile.Record(m.id);
            var root = UiKit.Rect(UiKit.Top, "card:" + m.id);
            UiKit.Dim(root, 0.65f);
            var panel = UiKit.Frame(root, "panel", 32).RT().At(0.5f, 0.5f, 0f, 0f, 1500f, 900f);
            UiKit.Keyline(panel);
            UiKit.Pop(panel);
            void Close() => UnityEngine.Object.Destroy(root.gameObject);
            UiKit.IconBtn(panel, "icon_cross", Close, 80f).RT().At(1f, 1f, -28f, -28f, 80f, 80f);

            var type = UiKit.Disc(panel, 96f, UiKit.Gold.WithA(0.14f)).RT().At(0f, 1f, 44f, -44f, 96f, 96f);
            UiKit.Icon(type, "icon_type_" + m.type.ToString().ToLowerInvariant(), 56f, UiKit.Gold).RT().At(0.5f, 0.5f, 0f, 0f, 56f, 56f);
            string sub = daily != null ? "Daily contract  ·  " + daily.title : era.name + "  ·  " + Objectives.TypeName(m.type) + "  ·  Contract " + m.index;
            UiKit.Overline(panel, sub, 22, UiKit.Gold).RT().At(0f, 1f, 166f, -46f, 1100f, 34f);
            UiKit.Title(panel, m.title, 60).RT().At(0f, 1f, 164f, -78f, 1100f, 80f).GetComponent<Text>().alignment = TextAnchor.MiddleLeft;

            var portrait = UiKit.Img(panel, SpriteBank.Ui("portrait_" + era.id, 256), Color.white, "client");
            portrait.RT().At(0f, 1f, 40f, -180f, 220f, 220f);
            string summary = daily != null ? daily.desc + "\n\n" + m.summary : m.summary;
            UiKit.Txt(panel, "<i>“" + summary + "”</i>", 32, UiKit.Cream.WithA(0.86f), Font3.Body, TextAnchor.UpperLeft).RT().At(0f, 1f, 290f, -184f, 700f, 226f);
            if (m.brief.Count > 0)
                UiKit.Btn(panel, "Briefing", BtnStyle.Wood, () => Game.Flow.StartCoroutine(Game.Flow.Talk(era, m.brief)), "icon_info", 30).RT().At(0f, 1f, 290f, -400f, 260f, 80f);

            // Objectives.
            var obj = UiKit.Rect(panel, "objectives").At(1f, 1f, -40f, -170f, 440f, 380f);
            UiKit.Overline(obj, "Contract", 22, UiKit.Gold).RT().At(0f, 1f, 0f, -6f, 440f, 32f);
            UiKit.Txt(obj, Objectives.DescribePrimary(m), 30, UiKit.Cream, Font3.Bold, TextAnchor.UpperLeft).RT().At(0f, 1f, 0f, -48f, 440f, 80f);
            UiKit.Overline(obj, "For extra stars", 22, UiKit.Gold).RT().At(0f, 1f, 0f, -146f, 440f, 32f);
            for (int i = 0; i < m.optionals.Count; i++)
            {
                bool got = rec != null && (i == 0 ? rec.opt1 : rec.opt2);
                UiKit.Icon(obj, got ? "icon_star" : "icon_star_empty", 46f).RT().At(0f, 1f, 0f, -196f - i * 70f, 46f, 46f);
                UiKit.Txt(obj, Objectives.Describe(m.optionals[i]), 28, UiKit.Cream, Font3.Body, TextAnchor.MiddleLeft).RT().At(0f, 1f, 60f, -192f - i * 70f, 380f, 56f);
            }
            if (rec != null && rec.completed)
                UiKit.Txt(obj, "Best " + rec.bestScore.ToString("N0") + (rec.relic ? "  ·  relic found" : ""), 26, UiKit.Soft, Font3.Bold, TextAnchor.UpperLeft).RT().At(0f, 1f, 0f, -350f, 440f, 40f);

            // Loadout.
            var load = UiKit.Frame(panel, "panel_dark", 32).RT().At(0f, 0f, 40f, 40f, 1100f, 230f);
            int quiver = daily != null && daily.quiverOverride > 0 ? daily.quiverOverride : profile.QuiverSize(m);
            UiKit.Icon(load, "icon_quiver", 60f, UiKit.Gold).RT().At(0f, 1f, 28f, -24f, 60f, 60f);
            UiKit.Txt(load, quiver + " arrows", 34, UiKit.Cream, Font3.Bold, TextAnchor.MiddleLeft).RT().At(0f, 1f, 104f, -26f, 300f, 54f);
            UiKit.Txt(load, Balance.Bow(profile.data.bow).name, 28, UiKit.Gold, Font3.Body, TextAnchor.MiddleLeft).RT().At(0f, 1f, 104f, -76f, 380f, 44f);
            var slots = UiKit.Rect(load, "slots").At(1f, 0.5f, -24f, 0f, 660f, 170f);
            bool purist = daily != null && daily.standardOnly;
            BuildSlots(slots, purist);
            UiKit.Btn(load, "Armoury", BtnStyle.Wood, () => { Close(); Game.Flow.Armoury(() => { Game.Flow.Timeline(m.eraId); Open(m, daily); }); }, "icon_bow", 30).RT().At(0f, 0f, 24f, 20f, 300f, 84f);

            UiKit.Btn(panel, "Accept", BtnStyle.Gold, () => { Close(); Game.Flow.Begin(m, daily); }, "icon_play", 54).RT().At(1f, 0f, -40f, 50f, 300f, 200f);
            Game.Audio.Play(Sfx.UiOpen, 0.6f);
        }

        /// <summary>Special-arrow slots: tap a slot to cycle through the arrows you own.</summary>
        private static void BuildSlots(RectTransform parent, bool purist)
        {
            foreach (Transform c in parent) UnityEngine.Object.Destroy(c.gameObject);
            var profile = Game.Profile;
            int slots = profile.SpecialSlots;
            var owned = new List<string>();
            foreach (var a in Balance.Arrows) if (a.type != ArrowType.Standard && profile.IsUnlocked("arrow:" + a.id)) owned.Add(a.id);
            if (purist || owned.Count == 0)
            {
                UiKit.Txt(parent, purist ? "Standard arrows only today." : "Special arrows are earned as you progress through the eras.", 28, UiKit.Cream.WithA(0.8f), Font3.Body).RT().Fill();
                return;
            }
            for (int i = 0; i < 4; i++)
            {
                int slot = i;
                bool open = i < slots;
                string current = i < profile.data.loadout.Count ? profile.data.loadout[i] : null;
                var b = UiKit.Btn(parent, null, open ? BtnStyle.Wood : BtnStyle.Dark, () =>
                {
                    if (!open) { UiKit.Toast("Buy a bigger bandolier in the Armoury.", "icon_up_slots"); return; }
                    var lo = new List<string>(profile.data.loadout);
                    while (lo.Count <= slot) lo.Add(null);
                    int idx = lo[slot] == null ? 0 : owned.IndexOf(lo[slot]) + 1;
                    lo[slot] = idx < owned.Count ? owned[idx] : null;
                    lo.RemoveAll(x => x == null);
                    profile.SetLoadout(lo);
                    Game.Audio.Play(Sfx.UiEquip, 0.6f);
                    BuildSlots(parent, false);
                });
                var rt = b.RT().At(0f, 0.5f, i * 165f, 0f, 150f, 150f);
                if (!open) UiKit.Icon(rt, "icon_lock", 48f, UiKit.Soft).RT().At(0.5f, 0.5f, 0f, 0f, 48f, 48f);
                else if (current != null)
                {
                    UiKit.Icon(rt, "icon_arrow_" + current, 90f).RT().At(0.5f, 0.5f, 0f, 10f, 90f, 90f);
                    UiKit.Txt(rt, Balance.Arrow(current).name, 20, UiKit.Cream, Font3.Bold).RT().At(0.5f, 0f, 0f, 6f, 140f, 30f);
                }
                else UiKit.Txt(rt, "+", 64, UiKit.Soft, Font3.Body).RT().Fill();
            }
        }
    }

    public sealed class DailyScreen : UiScreen
    {
        protected override void Build()
        {
            var profile = Game.Profile;
            int day = DailyChallenge.DayNumber(DateTime.UtcNow);
            var c = DailyChallenge.For(day, profile);
            Backdrop.Create(Root, c != null ? EraCatalog.Get(c.mission.eraId) : EraCatalog.All[0], 0.4f);
            Header("Daily Contract", () => Game.Flow.MainMenu());
            var panel = UiKit.Frame(Root, "panel", 32).RT().At(0.5f, 0.45f, 0f, 0f, 1300f, 720f);
            UiKit.Keyline(panel);
            if (c == null)
            {
                UiKit.Txt(panel, "Daily contracts open once you have completed your first.", 38, UiKit.Cream).RT().Fill(60f, 60f, 60f, 60f);
                return;
            }
            bool done = DailyChallenge.IsDoneToday(profile, day);
            var badge = UiKit.Disc(panel, 120f, UiKit.Gold.WithA(0.14f)).RT().At(0f, 1f, 56f, -56f, 120f, 120f);
            UiKit.Icon(badge, "icon_daily", 64f, UiKit.Gold).RT().At(0.5f, 0.5f, 0f, 0f, 64f, 64f);
            UiKit.Overline(panel, "Today's contract", 22, UiKit.Gold).RT().At(0f, 1f, 210f, -60f, 1000f, 34f);
            UiKit.Title(panel, c.title, 64).RT().At(0f, 1f, 208f, -92f, 1000f, 84f).GetComponent<Text>().alignment = TextAnchor.MiddleLeft;
            UiKit.Txt(panel, c.desc, 32, UiKit.Soft, Font3.Body, TextAnchor.UpperLeft).RT().At(0f, 1f, 210f, -186f, 1000f, 90f);
            UiKit.Block(panel, UiKit.Cream.WithA(0.1f), "rule").RT().At(0.5f, 1f, 0f, -296f, 1180f, 2f);
            UiKit.Txt(panel, "Contract  <b>" + c.mission.title + "</b>  ·  " + EraCatalog.Get(c.mission.eraId).name, 32, UiKit.Cream, Font3.Body, TextAnchor.UpperLeft).RT().At(0f, 1f, 60f, -322f, 1180f, 50f);
            UiKit.Stats(UiKit.Rect(panel, "stats").At(0f, 1f, 60f, -392f, 1180f, 48f), 28, UiKit.Cream, TextAnchor.MiddleLeft,
                ("icon_coin", "+" + Balance.DailyReward + " on your first clear"),
                ("icon_daily", profile.data.dailyStreak + " day" + (profile.data.dailyStreak == 1 ? "" : "s") + " streak"),
                ("icon_trophy", "Best " + profile.data.dailyBestScore.ToString("N0")));
            var left = DateTime.UtcNow.Date.AddDays(1) - DateTime.UtcNow;
            UiKit.Txt(panel, (done ? "Done for today.  " : "") + "New contract in " + left.Hours + "h " + left.Minutes + "m", 28, done ? UiKit.Gold : UiKit.Soft, Font3.Bold, TextAnchor.MiddleLeft).RT().At(0f, 0f, 60f, 70f, 700f, 50f);
            UiKit.Btn(panel, done ? "Play again" : "Accept", BtnStyle.Gold, () => MissionCard.Open(c.mission, c), "icon_play", 48).RT().At(1f, 0f, -50f, 40f, 400f, 140f);
        }
    }

    public sealed class AchievementsScreen : UiScreen
    {
        protected override void Build()
        {
            var profile = Game.Profile;
            Backdrop.Create(Root, EraCatalog.All[0], 0.55f);
            Header("Records", () => Game.Flow.MainMenu());

            var stats = UiKit.Frame(Root, "panel", 32).RT().At(0f, 0f, 50f, 50f, 560f, 820f);
            UiKit.Overline(stats, "Service record", 22, UiKit.Gold).RT().At(0f, 1f, 40f, -40f, 480f, 34f);
            string Row(string k, string v) => "<color=#F4EFE4><b>" + v + "</b></color>  " + k + "\n";
            string s =
                Row("contracts completed", profile.GetStat(Stat.MissionsCompleted).ToString("N0")) +
                Row("stars", profile.TotalStars + " / " + profile.OwnedMissionCount * 3) +
                Row("relics", profile.RelicCount + " / " + profile.OwnedMissionCount) +
                Row("eliminations", profile.GetStat(Stat.Kills).ToString("N0")) +
                Row("headshots", profile.GetStat(Stat.Headshots).ToString("N0")) +
                Row("left to the scenery", profile.GetStat(Stat.EnvironmentKills).ToString("N0")) +
                Row("ricochet eliminations", profile.GetStat(Stat.RicochetKills).ToString("N0")) +
                Row("best multi-kill", profile.GetStat(Stat.BestMultiKill).ToString("N0")) +
                Row("longest chain reaction", profile.GetStat(Stat.BestChain).ToString("N0")) +
                Row("m longest shot", profile.GetStat(Stat.LongestShot).ToString("N0")) +
                Row("km flown by arrows", (profile.GetStat(Stat.Distance) / 1000.0).ToString("N1")) +
                Row("minutes in slow motion", (profile.GetStat(Stat.FocusSeconds) / 60.0).ToString("N1")) +
                Row("ropes severed", profile.GetStat(Stat.RopesCut).ToString("N0")) +
                Row("explosions", profile.GetStat(Stat.Explosions).ToString("N0")) +
                Row("captives freed", profile.GetStat(Stat.HostagesFreed).ToString("N0")) +
                Row("regrettable bystanders", profile.GetStat(Stat.CiviliansHarmed).ToString("N0"));
            UiKit.Txt(stats, s, 28, UiKit.Soft, Font3.Body, TextAnchor.UpperLeft).RT().Fill(40f, 30f, 30f, 96f).GetComponent<Text>().lineSpacing = 1.18f;

            var sr = UiKit.Scroll(Root, false, out var content);
            sr.RT().At(1f, 0f, -50f, 50f, 1180f, 820f);
            float y = 0f;
            int earned = 0;
            foreach (var a in Achievements.All)
            {
                bool got = profile.data.achievements.Contains(a.id);
                if (got) earned++;
                var row = UiKit.Frame(content, got ? "button" : "panel_dark", 32).RT();
                row.anchorMin = new Vector2(0f, 1f); row.anchorMax = new Vector2(1f, 1f); row.pivot = new Vector2(0.5f, 1f);
                row.anchoredPosition = new Vector2(0f, -y); row.sizeDelta = new Vector2(0f, 130f);
                var disc = UiKit.Disc(row, 84f, got ? UiKit.Gold.WithA(0.16f) : UiKit.Cream.WithA(0.06f)).RT().At(0f, 0.5f, 26f, 0f, 84f, 84f);
                UiKit.Icon(disc, got ? "icon_trophy" : "icon_lock", 46f, got ? UiKit.Gold : UiKit.Soft).RT().At(0.5f, 0.5f, 0f, 0f, 46f, 46f);
                UiKit.Txt(row, a.name, 34, UiKit.Cream, Font3.Title, TextAnchor.MiddleLeft).RT().At(0f, 1f, 134f, -16f, 760f, 50f);
                UiKit.Txt(row, a.desc, 26, UiKit.Soft, Font3.Body, TextAnchor.MiddleLeft).RT().At(0f, 0f, 134f, 16f, 760f, 46f);
                var bar = UiKit.Bar(row, got ? UiKit.Good : UiKit.Gold);
                bar.transform.parent.RT().At(1f, 0.5f, -32f, -16f, 200f, 14f);
                bar.fillAmount = Achievements.Progress(profile, a);
                var reward = UiKit.Rect(row, "reward").At(1f, 0.5f, -32f, 20f, 200f, 40f);
                UiKit.Stats(reward, 26, got ? UiKit.Soft : UiKit.Gold, TextAnchor.MiddleRight, ("icon_coin", "+" + a.reward));
                y += 140f;
            }
            content.sizeDelta = new Vector2(0f, y);
            UiKit.Stats(UiKit.Rect(Root, "honours").At(1f, 1f, -372f, -44f, 400f, 60f), 30, UiKit.Cream, TextAnchor.MiddleRight, ("icon_trophy", earned + " / " + Achievements.All.Length + " honours"));
        }
    }
}
