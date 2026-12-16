using System;
using ArrowDynamics.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ArrowDynamics.Game
{
    /// <summary>Upgrades, bows, arrows, outfits and trails. Reachable from the menu, the mission card and results.</summary>
    public sealed class ArmouryScreen : UiScreen
    {
        public Action back;
        private RectTransform _body;
        private int _tab;
        private readonly Button[] _tabs = new Button[5];
        private static readonly string[] TabNames = { "Upgrades", "Bows", "Arrows", "Outfits", "Trails" };
        private static readonly string[] TabIcons = { "icon_up_power", "icon_bow", "icon_arrow_standard", "icon_outfit", "icon_trail" };

        protected override void Build()
        {
            var era = EraCatalog.Get(Game.Profile.Frontier()?.eraId ?? EraCatalog.All[0].id) ?? EraCatalog.All[0];
            Backdrop.Create(Root, era, 0.55f);
            Header("Armoury", () => (back ?? Game.Flow.MainMenu)());
            for (int i = 0; i < TabNames.Length; i++)
            {
                int t = i;
                _tabs[i] = UiKit.Btn(Root, TabNames[i], BtnStyle.Wood, () => ShowTab(t), TabIcons[i], 32);
                _tabs[i].RT().At(0f, 1f, 40f, -170f - i * 130f, 330f, 116f);
            }
            if (Game.Ads.CanOfferRewarded)
                UiKit.Btn(Root, "+" + Balance.RewardedAdCoins + " coins", BtnStyle.Dark, () =>
                    Game.Ads.ShowRewarded("armoury_coins", ok => { if (ok) { Game.Profile.AddCoins(Balance.RewardedAdCoins); Game.Audio.Play(Sfx.PickupCoin); Game.Save.Flush(); } }), "icon_ad", 30)
                    .RT().At(0f, 0f, 40f, 40f, 330f, 100f);
            _body = UiKit.Frame(Root, "panel", 32).RT().At(1f, 0f, -40f, 40f, 1460f, 860f);
            ShowTab(0);
        }

        private void ShowTab(int t)
        {
            _tab = t;
            for (int i = 0; i < _tabs.Length; i++)
            {
                var img = _tabs[i].GetComponent<Image>();
                img.sprite = SpriteBank.UiSliced(i == t ? "button_gold" : "button", 32);
                _tabs[i].GetComponentInChildren<Text>().color = i == t ? UiKit.Ink : UiKit.Cream;
            }
            foreach (Transform c in _body) Destroy(c.gameObject);
            switch (t)
            {
                case 0: Upgrades(); break;
                case 1: Bows(); break;
                case 2: Arrows(); break;
                case 3: Outfits(); break;
                default: Trails(); break;
            }
        }

        private void Refresh() => ShowTab(_tab);

        private static string Num(float v, string unit) => (Mathf.Abs(v - Mathf.Round(v)) < 0.01f ? ((int)Mathf.Round(v)).ToString() : v.ToString("0.0#")) + unit;

        private void Upgrades()
        {
            var p = Game.Profile;
            var ups = Balance.Upgrades;
            for (int i = 0; i < ups.Length; i++)
            {
                var u = ups[i];
                int lvl = p.UpgradeLevel(u.track), cost = p.UpgradeCost(u.track);
                int col = i % 2, row = i / 2;
                var card = UiKit.Frame(_body, "panel_dark", 32).RT().At(0f, 1f, 30f + col * 705f, -30f - row * 205f, 690f, 190f);
                UiKit.Icon(card, IconFor(u.track), 100f).RT().At(0f, 0.5f, 20f, 0f, 100f, 100f);
                UiKit.Txt(card, u.name, 38, UiKit.Gold, Font3.Title, TextAnchor.MiddleLeft).RT().At(0f, 1f, 140f, -14f, 330f, 52f);
                UiKit.Txt(card, u.desc, 22, UiKit.Cream.WithA(0.8f), Font3.Body, TextAnchor.UpperLeft).RT().At(0f, 1f, 140f, -68f, 330f, 70f);
                // Level pips.
                for (int k = 0; k < u.MaxLevel; k++)
                    UiKit.Block(card, k < lvl ? UiKit.Gold : UiKit.Cream.WithA(0.2f), "pip").RT().At(0f, 0f, 140f + k * 34f, 20f, 26f, 14f);
                string now = Num(u.values[lvl], u.unit);
                string next = lvl < u.MaxLevel ? "  →  " + Num(u.values[lvl + 1], u.unit) : "  (max)";
                UiKit.Txt(card, now + next, 26, UiKit.Cream, Font3.Bold, TextAnchor.MiddleRight).RT().At(1f, 1f, -20f, -14f, 220f, 40f);
                if (cost >= 0)
                {
                    var track = u.track;
                    var b = UiKit.Btn(card, cost.ToString("N0"), p.CanAfford(cost) ? BtnStyle.Gold : BtnStyle.Wood, () =>
                    {
                        if (Game.Profile.BuyUpgrade(track)) { Game.Audio.Play(Sfx.UiBuy); Haptics.Play(Haptic.Success); Game.Save.Flush(); Refresh(); }
                        else { Game.Audio.Play(Sfx.UiDenied); UiKit.Toast("Not enough coin. Contracts pay; so do relics.", "icon_coin"); }
                    }, "icon_coin", 32);
                    b.RT().At(1f, 0f, -16f, 16f, 200f, 86f);
                }
            }
        }

        private static string IconFor(UpgradeTrack t)
        {
            switch (t)
            {
                case UpgradeTrack.Quiver: return "icon_up_quiver";
                case UpgradeTrack.Power: return "icon_up_power";
                case UpgradeTrack.Penetration: return "icon_up_penetration";
                case UpgradeTrack.Steering: return "icon_up_steering";
                case UpgradeTrack.FocusCapacity: return "icon_up_focus";
                case UpgradeTrack.FocusRegen: return "icon_up_regen";
                default: return "icon_up_slots";
            }
        }

        private void Bows()
        {
            var p = Game.Profile;
            for (int i = 0; i < Balance.Bows.Length; i++)
            {
                var b = Balance.Bows[i];
                bool owned = p.IsUnlocked("bow:" + b.id), equipped = p.data.bow == b.id;
                var card = UiKit.Frame(_body, owned ? "panel_dark" : "panel_dark", 32, owned ? Color.white : new Color(0.6f, 0.6f, 0.6f)).RT().At(0f, 1f, 30f + (i % 4) * 352f, -30f - (i / 4) * 400f, 335f, 385f);
                var art = UiKit.Img(card, SpriteBank.Get("Gear/bow_" + b.id, 0.5f, 0.5f, 100f, 64, 192), owned ? Color.white : new Color(0.1f, 0.1f, 0.12f), "bow");
                art.RT().At(0.5f, 1f, 0f, -20f, 64f, 192f);
                art.RT().localRotation = Quaternion.Euler(0f, 0f, -20f);
                UiKit.Txt(card, b.name, 28, UiKit.Gold, Font3.Title).RT().At(0.5f, 1f, 0f, -220f, 320f, 44f);
                var from = EraCatalog.Get(b.era);
                string where = from == null ? "" : (from.Premium && !p.Owns(from) ? "The Extended Warranty: " : "") + "Defeat the boss of " + from.name;
                UiKit.Txt(card, owned ? b.perk : where, 22, UiKit.Cream.WithA(0.85f), Font3.Body).RT().At(0.5f, 1f, 0f, -262f, 310f, 56f);
                if (owned)
                {
                    var id = b.id;
                    var btn = UiKit.Btn(card, equipped ? "Equipped" : "Equip", equipped ? BtnStyle.Gold : BtnStyle.Wood, () => { p.Equip("bow:" + id); Game.Audio.Play(Sfx.UiEquip); Refresh(); }, null, 28);
                    btn.RT().At(0.5f, 0f, 0f, 16f, 260f, 70f);
                    if (equipped) btn.interactable = false;
                    var info = b;
                    UiKit.IconBtn(card, "icon_info", () => UiKit.Modal(info.name, info.desc + "\n\n<b>" + info.perk + "</b>", ("Close", BtnStyle.Gold, null)), 64f).RT().At(1f, 1f, -10f, -10f, 64f, 64f);
                }
            }
        }

        private void Arrows()
        {
            var p = Game.Profile;
            UiKit.Txt(_body, "Specials are packed per contract on the mission card. You carry " + p.SpecialSlots + " of them (Bandolier upgrade for more).", 28, UiKit.Ink, Font3.Body, TextAnchor.MiddleLeft).RT().At(0f, 1f, 40f, -20f, 1380f, 60f);
            for (int i = 0; i < Balance.Arrows.Length; i++)
            {
                var a = Balance.Arrows[i];
                bool owned = p.IsUnlocked("arrow:" + a.id);
                var card = UiKit.Frame(_body, "panel_dark", 32).RT().At(0f, 1f, 30f + (i % 2) * 705f, -100f - (i / 2) * 185f, 690f, 172f);
                UiKit.Icon(card, "icon_arrow_" + a.id, 110f, owned ? Color.white : new Color(0.25f, 0.25f, 0.3f)).RT().At(0f, 0.5f, 16f, 0f, 110f, 110f);
                UiKit.Txt(card, a.name, 36, owned ? U.Hex(a.colour) : UiKit.Muted, Font3.Title, TextAnchor.MiddleLeft).RT().At(0f, 1f, 140f, -12f, 520f, 50f);
                UiKit.Txt(card, owned ? a.desc : "Locked. " + WhereFrom(a.id), 24, UiKit.Cream.WithA(0.85f), Font3.Body, TextAnchor.UpperLeft).RT().At(0f, 1f, 140f, -64f, 530f, 100f);
            }
        }

        private static string WhereFrom(string arrowId)
        {
            foreach (var era in EraCatalog.All)
                foreach (var kv in era.rewards)
                    if (kv.Value == "arrow:" + arrowId) return "Earned in " + era.name + ", contract " + kv.Key + ".";
            return "";
        }

        private void Outfits()
        {
            var p = Game.Profile;
            for (int i = 0; i < Balance.Outfits.Length; i++)
            {
                var o = Balance.Outfits[i];
                string uid = "outfit:" + o.id;
                bool owned = p.IsUnlocked(uid), equipped = p.data.outfit == o.id;
                var card = UiKit.Frame(_body, "panel_dark", 32).RT().At(0f, 1f, 30f + (i % 4) * 352f, -30f - (i / 4) * 400f, 335f, 385f);
                // Portrait: the outfit's head cell from its character sheet.
                var head = UiKit.Img(card, SpriteBank.Cell("Actors/hero_" + o.id, 0, 0, 192, 192, 96, 150, 100f, 512, 256), Color.white, "head");
                head.RT().At(0.5f, 1f, 0f, -10f, 170f, 170f);
                var torso = UiKit.Img(card, SpriteBank.Cell("Actors/hero_" + o.id, 192, 0, 128, 128, 64, 82, 100f, 512, 256), Color.white, "torso");
                torso.RT().At(0.5f, 1f, 0f, -150f, 110f, 110f);
                torso.transform.SetAsFirstSibling();
                UiKit.Txt(card, o.name, 28, UiKit.Gold, Font3.Title).RT().At(0.5f, 1f, 0f, -262f, 320f, 44f);
                Button btn;
                if (owned) btn = UiKit.Btn(card, equipped ? "Wearing" : "Wear", equipped ? BtnStyle.Gold : BtnStyle.Wood, () => { p.Equip(uid); Game.Audio.Play(Sfx.UiEquip); Refresh(); }, null, 28);
                else if (o.premium) btn = UiKit.Btn(card, "Wardrobe", BtnStyle.Dark, () => Game.Flow.Shop(() => Game.Flow.Armoury(back)), "icon_shop", 26);
                else if (o.earnedBy != null) { btn = UiKit.Btn(card, o.earnedBy, BtnStyle.Dark, null, "icon_lock", 22); btn.interactable = false; }
                else btn = UiKit.Btn(card, o.cost.ToString("N0"), p.CanAfford(o.cost) ? BtnStyle.Gold : BtnStyle.Wood, () => Buy(uid), "icon_coin", 30);
                btn.RT().At(0.5f, 0f, 0f, 16f, 290f, 70f);
                if (equipped) btn.interactable = false;
                var info = o;
                UiKit.IconBtn(card, "icon_info", () => UiKit.Modal(info.name, info.desc, ("Close", BtnStyle.Gold, null)), 64f).RT().At(1f, 1f, -10f, -10f, 64f, 64f);
            }
        }

        private void Trails()
        {
            var p = Game.Profile;
            for (int i = 0; i < Balance.Trails.Length; i++)
            {
                var t = Balance.Trails[i];
                string uid = "trail:" + t.id;
                bool owned = p.IsUnlocked(uid), equipped = p.data.trail == t.id;
                var card = UiKit.Frame(_body, "panel_dark", 32).RT().At(0f, 1f, 30f + (i % 4) * 352f, -30f - (i / 4) * 400f, 335f, 385f);
                var swatch = UiKit.Img(card, SpriteBank.Get("Fx/trail", 0.5f, 0.5f, 100f, 128, 16), U.Hex(t.colour), "trail");
                swatch.RT().At(0.5f, 1f, 0f, -90f, 280f, 50f);
                swatch.preserveAspect = false;
                var swatch2 = UiKit.Img(card, SpriteBank.Get("Fx/trail", 0.5f, 0.5f, 100f, 128, 16), U.Hex(t.colour2), "trail2");
                swatch2.RT().At(0.5f, 1f, 0f, -150f, 220f, 30f);
                swatch2.preserveAspect = false;
                UiKit.Txt(card, t.name, 30, UiKit.Gold, Font3.Title).RT().At(0.5f, 1f, 0f, -230f, 320f, 44f);
                Button btn;
                if (owned) btn = UiKit.Btn(card, equipped ? "Fitted" : "Fit", equipped ? BtnStyle.Gold : BtnStyle.Wood, () => { p.Equip(uid); Game.Audio.Play(Sfx.UiEquip); Refresh(); }, null, 28);
                else if (t.premium) btn = UiKit.Btn(card, "Wardrobe", BtnStyle.Dark, () => Game.Flow.Shop(() => Game.Flow.Armoury(back)), "icon_shop", 26);
                else if (t.earnedBy != null) { btn = UiKit.Btn(card, t.earnedBy, BtnStyle.Dark, null, "icon_lock", 20); btn.interactable = false; }
                else btn = UiKit.Btn(card, t.cost.ToString("N0"), p.CanAfford(t.cost) ? BtnStyle.Gold : BtnStyle.Wood, () => Buy(uid), "icon_coin", 30);
                btn.RT().At(0.5f, 0f, 0f, 16f, 290f, 70f);
                if (equipped) btn.interactable = false;
            }
        }

        private void Buy(string uid)
        {
            if (Game.Profile.BuyCosmetic(uid)) { Game.Audio.Play(Sfx.UiBuy); Haptics.Play(Haptic.Success); Game.Profile.Equip(uid); Game.Save.Flush(); Refresh(); }
            else { Game.Audio.Play(Sfx.UiDenied); UiKit.Toast("Not enough coin.", "icon_coin"); }
        }
    }

    /// <summary>Real-money items: The Extended Warranty, the advert-free upgrade, the cosmetic wardrobe and coin purses.</summary>
    public sealed class ShopScreen : UiScreen
    {
        public Action back;

        protected override void Build()
        {
            Backdrop.Create(Root, EraCatalog.All[Mathf.Min(4, EraCatalog.All.Count - 1)], 0.55f);
            Header("Tailor & Trader", () => (back ?? Game.Flow.MainMenu)());
            var store = Game.Store;
            if (!store.Available)
            {
                UiKit.Frame(Root, "panel", 32).RT().At(0.5f, 0.45f, 0f, 0f, 1100f, 360f);
                UiKit.Txt(Root, "The trader is not taking orders at the moment.\nPlease check your connection and try again later.", 40, UiKit.Ink).RT().At(0.5f, 0.45f, 0f, 0f, 1000f, 300f);
                return;
            }
            // Top row: the one-off purchases (parchment). Bottom row: coin purses (dark).
            var products = Balance.Products;
            int bigIndex = 0, smallIndex = 0;
            for (int i = 0; i < products.Length; i++)
            {
                var pr = products[i];
                bool owned = Game.Profile.OwnsProduct(pr.id);
                bool big = !pr.consumable;
                var card = UiKit.Frame(Root, big ? "panel" : "panel_dark", 32).RT();
                if (big) card.At(0.5f, 1f, (bigIndex++ - 1) * 590f, -160f, 570f, 420f);
                else card.At(0.5f, 0f, (smallIndex++ - 1) * 590f, 60f, 560f, 330f);
                Color ink = big ? UiKit.Ink : UiKit.Cream;
                string icon = pr.id == Balance.ProductWarranty ? "icon_warranty" : pr.id == Balance.ProductRemoveAds ? "icon_ad" : pr.id == Balance.ProductWardrobe ? "icon_outfit" : "icon_coin";
                UiKit.Icon(card, icon, 110f).RT().At(0f, 1f, 30f, -30f, 110f, 110f);
                UiKit.Txt(card, pr.name, big ? 40 : 38, big ? UiKit.Red : UiKit.Gold, Font3.Title, TextAnchor.MiddleLeft).RT().At(0f, 1f, 160f, -40f, 380f, 70f);
                UiKit.Txt(card, pr.desc, 28, ink, Font3.Body, TextAnchor.UpperLeft).RT().At(0f, 1f, big ? 30f : 160f, big ? -150f : -120f, big ? 510f : 370f, big ? 150f : 140f);
                string id = pr.id;
                var b = UiKit.Btn(card, owned ? "Owned" : store.Price(id), owned ? BtnStyle.Dark : BtnStyle.Gold, () =>
                {
                    var veil = UiKit.Veil("Contacting the trader…");
                    store.Purchase(id, ok =>
                    {
                        if (veil != null) Destroy(veil);
                        if (ok) { Game.Audio.Play(Sfx.UiBuy); Haptics.Play(Haptic.Success); UiKit.Toast("Thank you kindly.", "icon_check"); Game.Flow.Shop(back); }
                        else UiKit.Toast("The purchase did not go through.", "icon_cross");
                    });
                }, null, 36);
                b.RT().At(1f, 0f, -30f, 26f, 280f, 96f);
                if (owned) b.interactable = false;
            }
            UiKit.Btn(Root, "Restore purchases", BtnStyle.Dark, () =>
            {
                var veil = UiKit.Veil("Restoring…");
                store.Restore(ok => { if (veil != null) Destroy(veil); UiKit.Toast(ok ? "Purchases restored." : "Nothing to restore.", ok ? "icon_check" : "icon_info"); });
            }, "icon_replay", 28).RT().At(1f, 1f, -380f, -30f, 380f, 90f);
        }
    }

    public sealed class SettingsScreen : UiScreen
    {
        public Action back;

        protected override void Build()
        {
            var s = Game.Profile.data.settings;
            Backdrop.Create(Root, EraCatalog.All[0], 0.6f);
            Header("Settings", () => { Game.Save.Flush(); (back ?? Game.Flow.MainMenu)(); }, false);
            var panel = UiKit.Frame(Root, "panel", 32).RT().At(0.5f, 0f, 0f, 40f, 1700f, 860f);

            void Label(string t, float x, float y) => UiKit.Txt(panel, t, 36, UiKit.Ink, Font3.Bold, TextAnchor.MiddleLeft).RT().At(0f, 1f, x, y, 360f, 60f);
            Label("Music", 60f, -50f);
            UiKit.Slider(panel, s.music, v => { s.music = v; Game.ApplySettings(); }).RT().At(0f, 1f, 340f, -40f, 440f, 80f);
            Label("Effects", 60f, -150f);
            UiKit.Slider(panel, s.sfx, v => { s.sfx = v; Game.ApplySettings(); Game.Audio.Play(Sfx.UiClick, 0.6f); }).RT().At(0f, 1f, 340f, -140f, 440f, 80f);
            Label("Steering", 60f, -250f);
            UiKit.Slider(panel, Mathf.InverseLerp(0.5f, 2f, s.steerSensitivity), v => { s.steerSensitivity = Mathf.Lerp(0.5f, 2f, v); Game.Save.MarkDirty(); }).RT().At(0f, 1f, 340f, -240f, 440f, 80f);

            string[] tiers = { "Battery saver", "Balanced", "Spectacular" };
            Label("Quality", 60f, -350f);
            for (int i = 0; i < 3; i++)
            {
                int tier = i;
                var b = UiKit.Btn(panel, tiers[i], s.quality == i ? BtnStyle.Gold : BtnStyle.Wood, () => { s.quality = tier; Game.ApplySettings(); Game.Flow.Settings(back); }, null, 26);
                b.RT().At(0f, 1f, 340f + i * 150f, -340f, 144f, 80f);
            }

            float x2 = 900f;
            UiKit.Toggle(panel, "Haptics", s.haptics, v => { s.haptics = v; Game.ApplySettings(); Haptics.Play(Haptic.Medium); }).RT().At(0f, 1f, x2, -40f, 340f, 90f);
            UiKit.Toggle(panel, "Aim guide", s.showTrajectory, v => { s.showTrajectory = v; Game.Save.MarkDirty(); }).RT().At(0f, 1f, x2 + 360f, -40f, 340f, 90f);
            UiKit.Toggle(panel, "Invert steer", s.invertSteer, v => { s.invertSteer = v; Game.Save.MarkDirty(); }).RT().At(0f, 1f, x2, -150f, 340f, 90f);
            UiKit.Toggle(panel, "Left-handed", s.leftHanded, v => { s.leftHanded = v; Game.Save.MarkDirty(); }).RT().At(0f, 1f, x2 + 360f, -150f, 340f, 90f);
            UiKit.Toggle(panel, "Calmer effects", s.reduceFlashes, v => { s.reduceFlashes = v; Game.Save.MarkDirty(); }).RT().At(0f, 1f, x2, -260f, 340f, 90f);

            UiKit.Btn(panel, "Replay tutorial", BtnStyle.Wood, () => { Game.Save.Flush(); MissionCard.Open(EraCatalog.All[0].Missions[0], null); }, "icon_info", 30).RT().At(0f, 0f, 60f, 40f, 400f, 100f);
            UiKit.Btn(panel, "Credits", BtnStyle.Wood, () => Game.Flow.Show<CreditsScreen>(), "icon_trophy", 30).RT().At(0f, 0f, 480f, 40f, 300f, 100f);
            UiKit.Btn(panel, "Restore purchases", BtnStyle.Wood, () => Game.Store.Restore(ok => UiKit.Toast(ok ? "Purchases restored." : "Nothing to restore.")), "icon_shop", 28).RT().At(0f, 0f, 800f, 40f, 400f, 100f);
            UiKit.Btn(panel, "Erase progress", BtnStyle.Red, () =>
                UiKit.Confirm("Erase everything?", "Every contract, coin, upgrade and relic will be forgotten. Purchases can be restored afterwards. This cannot be undone.", "Erase", () =>
                {
                    Game.Save.Wipe();
                    Game.ApplySettings();
                    Game.Flow.MainMenu();
                }, BtnStyle.Red), "icon_cross", 28).RT().At(1f, 0f, -60f, 40f, 400f, 100f);
            UiKit.Txt(panel, "v" + Application.version + "  ·  progress saved on this device", 24, UiKit.Ink.WithA(0.6f), Font3.Body, TextAnchor.MiddleRight).RT().At(1f, 0f, -60f, 150f, 800f, 40f);
        }
    }
}
