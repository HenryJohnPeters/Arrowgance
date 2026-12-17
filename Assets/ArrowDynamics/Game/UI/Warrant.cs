using System;
using ArrowDynamics.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// The Royal Warrant: the full game, sold once. This screen is the whole pitch: what the warrant opens
    /// and pays, side by side with what the free game does in the same place, one price, and restore.
    /// It is reached from the main menu card, the shop, a sealed contract, the Sovereign in the Armoury,
    /// and the "next contract" that lies beyond the free game.
    /// </summary>
    public sealed class WarrantScreen : UiScreen
    {
        public Action back;
        /// <summary>The contract that brought the player here, if any: named in the headline and offered after purchase.</summary>
        public static MissionDef PendingMission;
        private MissionDef _mission;
        private bool _subscribed, _busy;

        protected override void Build()
        {
            if (_mission == null) { _mission = PendingMission; PendingMission = null; }
            if (!_subscribed) { Game.Store.Changed += Rebuild; _subscribed = true; }
            var profile = Game.Profile;
            var store = Game.Store;
            bool owned = profile.IsPremium;

            var frontier = profile.Frontier();
            var era = _mission != null ? EraCatalog.Get(_mission.eraId) : EraCatalog.Get(frontier?.eraId ?? EraCatalog.All[0].id) ?? EraCatalog.All[0];
            Backdrop.Create(Root, era, 0.62f);
            Header("The Royal Warrant", () => (back ?? Game.Flow.MainMenu)());

            // ---------------------------------------------------------------- the charter (left)
            var charter = UiKit.Frame(Root, "panel", 32).RT().At(0f, 0f, 40f, 40f, 560f, 830f);
            UiKit.Keyline(charter);
            UiKit.Img(charter, SpriteBank.Get("Fx/glow", 0.5f, 0.5f, 100f, 256, 256), UiKit.Gold.WithA(0.16f), "glow").RT().At(0.5f, 1f, 0f, 50f, 360f, 360f);
            UiKit.Seal(charter, 150f).RT().At(0.5f, 1f, 0f, -34f, 150f, 150f);
            UiKit.Overline(charter, "Royal Warrant", 22, UiKit.Gold, TextAnchor.MiddleCenter).RT().At(0.5f, 1f, 0f, -190f, 520f, 34f);
            UiKit.Title(charter, owned ? "Sealed" : "The Full Game", 58).RT().At(0.5f, 1f, 0f, -222f, 520f, 76f);
            string oath = owned
                ? "<i>By order of the Crown, the bearer may go anywhere in history, uninterrupted.</i>\n\nThank you, Your Grace."
                : "<i>By order of the Crown, the bearer may go anywhere in history, uninterrupted.</i>";
            UiKit.Txt(charter, oath, 26, UiKit.Soft, Font3.Body).RT().At(0.5f, 1f, 0f, -306f, 470f, owned ? 170f : 110f);
            if (!owned)
            {
                UiKit.Txt(charter, Headline(profile), 28, UiKit.Gold, Font3.Bold).RT().At(0.5f, 1f, 0f, -420f, 480f, 120f);
            }
            // The Sovereign lies across the foot of the charter, its label beneath.
            var stand = UiKit.Rect(charter, "sovereign").At(0.5f, 0f, 0f, 146f, 220f, 80f);
            var bow = UiKit.Img(stand, SpriteBank.Get("Gear/bow_sovereign", 0.5f, 0.5f, 100f, 64, 192), Color.white, "bow");
            bow.RT().At(0.5f, 0.5f, 0f, 0f, 64f, 192f);
            bow.RT().localRotation = Quaternion.Euler(0f, 0f, -90f);
            UiKit.Txt(charter, "<color=#F4EFE4><b>The Sovereign</b></color>\nwarrant holders only", 26, UiKit.Soft, Font3.Body).RT().At(0.5f, 0f, 0f, 36f, 440f, 90f);

            // ---------------------------------------------------------------- the perks (right)
            var table = UiKit.Frame(Root, "panel_dark", 32).RT().At(1f, 0f, -40f, 40f, 1240f, 830f);
            UiKit.Overline(table, "With the warrant", 20, UiKit.Gold).RT().At(0f, 1f, 130f, -26f, 600f, 34f);
            UiKit.Overline(table, "Free game", 20, UiKit.Cream.WithA(0.45f), TextAnchor.MiddleRight).RT().At(1f, 1f, -40f, -26f, 300f, 34f);
            var perks = Balance.PremiumPerks;
            for (int i = 0; i < perks.Length; i++)
            {
                var perk = perks[i];
                float y = -70f - i * 68f;
                if (i > 0) UiKit.Block(table, UiKit.Cream.WithA(0.07f), "rule").RT().At(0.5f, 1f, 0f, y + 3f, 1160f, 2f);
                string icon = owned ? "icon_check" : perk.icon;
                bool glyph = UiKit.IsGlyph(icon);
                float size = glyph ? 44f : 52f;   // centred on the same point either way
                UiKit.Icon(table, icon, size, glyph ? UiKit.Gold : (Color?)null).RT().At(0f, 1f, 78f - size * 0.5f, y - 31f + size * 0.5f, size, size);
                UiKit.Txt(table, perk.title, 28, UiKit.Cream, Font3.Bold, TextAnchor.MiddleLeft).RT().At(0f, 1f, 130f, y, 760f, 36f);
                UiKit.Txt(table, perk.detail, 22, UiKit.Soft, Font3.Body, TextAnchor.MiddleLeft).RT().At(0f, 1f, 130f, y - 34f, 790f, 28f);
                UiKit.Txt(table, perk.free, 22, UiKit.Cream.WithA(0.45f), Font3.Body, TextAnchor.MiddleRight).RT().At(1f, 1f, -40f, y - 8f, 280f, 50f);
            }

            // ---------------------------------------------------------------- the price
            var foot = UiKit.Rect(table, "buy").At(0.5f, 0f, 0f, 20f, 1180f, 170f);
            if (owned)
            {
                UiKit.Txt(foot, "Every era is open, adverts are gone and your payouts are doubled.\nThe Sovereign waits in the Armoury.", 30, UiKit.Cream, Font3.Body, TextAnchor.MiddleLeft).RT().At(0f, 0.5f, 20f, 0f, 760f, 120f);
                UiKit.Btn(foot, "Armoury", BtnStyle.Gold, () => Game.Flow.Armoury(() => Game.Flow.Warrant(back)), "icon_bow", 40).RT().At(1f, 0.5f, -10f, 0f, 380f, 120f);
                return;
            }

            bool available = store.Available;
            string price = store.Price(Balance.ProductPremium);
            var buy = UiKit.Btn(foot, available ? "Seal it  ·  " + price : "Store unavailable", BtnStyle.Gold, Buy, "icon_crown", 46);
            buy.RT().At(1f, 0.5f, -10f, 14f, 520f, 124f);
            if (!available || _busy) buy.SetEnabled(false);

            string small = "One payment. No subscription. Yours for good, on every device you restore it to.";
            int saving = store.PremiumSavingPercent();
            if (saving > 0) small = "<b>Save " + saving + "%</b> on ad removal and the wardrobe bought separately, and " + Math.Max(0, EraCatalog.LaunchEraCount - Balance.FreeEras) + " more eras on top.\n" + small;
            if (!available) small = "The Crown's clerks cannot be reached just now. Check your connection and try again.";
            UiKit.Txt(foot, small, 20, UiKit.Soft, Font3.Body, TextAnchor.UpperLeft).RT().At(0f, 1f, 20f, -4f, 622f, 100f);
            var restore = UiKit.Btn(foot, "Restore purchases", BtnStyle.Dark, Restore, "icon_replay", 24);
            restore.RT().At(0f, 0f, 20f, -4f, 330f, 60f);
            if (!available || _busy) restore.SetEnabled(false);
        }

        /// <summary>What the player is missing right now, in their own terms.</summary>
        private string Headline(Profile profile)
        {
            if (_mission != null && profile.RequiresPremium(_mission))
            {
                var era = EraCatalog.Get(_mission.eraId);
                return "“" + _mission.title + "” and " + (profile.ContractsBehindWarrant() - 1) + " more contracts are waiting beyond " + era?.name + "'s border.";
            }
            int waiting = profile.ContractsBehindWarrant();
            return waiting > 0 ? waiting + " contracts, " + (EraCatalog.LaunchEraCount - Balance.FreeEras) + " eras and their bosses are waiting behind the seal." : "";
        }

        private void Buy()
        {
            if (_busy) return;
            _busy = true;
            var veil = UiKit.Veil("Sealing the warrant…");
            Game.Store.Purchase(Balance.ProductPremium, ok =>
            {
                _busy = false;
                if (veil != null) Destroy(veil);
                if (!ok) { UiKit.Toast("The purchase did not go through. You have not been charged.", "icon_cross", 3f); Rebuild(); return; }
                Celebrate(_mission);
            });
        }

        private void Restore()
        {
            if (_busy) return;
            _busy = true;
            var veil = UiKit.Veil("Consulting the royal archives…");
            Game.Store.Restore(ok =>
            {
                _busy = false;
                if (veil != null) Destroy(veil);
                if (Game.Profile.IsPremium) Celebrate(_mission);
                else { UiKit.Toast(ok ? "No warrant found for this account." : "Could not reach the store.", "icon_info", 3f); Rebuild(); }
            });
        }

        private void Celebrate(MissionDef mission)
        {
            Game.Audio.Play(Sfx.UiBuy);
            Game.Audio.Play(Sfx.Star, 1f, 1f, 0f, 2);
            Haptics.Play(Haptic.Success);
            string body = "Every era is open. Adverts are gone for good. Every payout is doubled.\n\n" +
                          Balance.PremiumWelcomeCoins.ToString("N0") + " coins are in your purse, and the Sovereign is waiting in the Armoury.";
            var then = back ?? Game.Flow.MainMenu;
            RectTransform modal;
            if (mission != null && Game.Profile.CanPlay(mission))
            {
                var m = mission;
                modal = UiKit.Modal("Sealed!", body, ("Armoury", BtnStyle.Wood, () => Game.Flow.Armoury(() => { Game.Flow.Timeline(m.eraId); MissionCard.Open(m, null); })),
                    ("Play “" + m.title + "”", BtnStyle.Gold, () => { Game.Flow.Timeline(m.eraId); MissionCard.Open(m, null); }));
            }
            else modal = UiKit.Modal("Sealed!", body, ("Armoury", BtnStyle.Wood, () => Game.Flow.Armoury(then)), ("Splendid", BtnStyle.Gold, () => then()));
            UiKit.Seal(UiKit.ModalCrest(modal, 150f), 150f).RT().At(0.5f, 0.5f, 0f, 0f, 150f, 150f);
            Rebuild();
        }

        private void Rebuild()
        {
            if (this == null || Root == null) return;
            foreach (Transform c in Root) Destroy(c.gameObject);
            Build();
        }

        private void OnDestroy()
        {
            if (_subscribed && Game.Store != null) Game.Store.Changed -= Rebuild;
        }
    }

    /// <summary>Small pieces of the Royal Warrant that appear on other screens.</summary>
    public static class WarrantUi
    {
        /// <summary>The warrant's wax seal, in the corner of something that the warrant opens.</summary>
        public static Image Badge(Transform parent, float size, float inset = 8f)
        {
            float d = Mathf.Round(size * 0.92f);
            var b = UiKit.Seal(parent, d);
            b.name = "warrant";
            b.RT().At(1f, 1f, inset, inset, d, d);
            return b;
        }

        /// <summary>
        /// The main menu's warrant card: the offer for free players; for holders, a seal and the daily stipend.
        /// </summary>
        public static void MenuCard(RectTransform parent)
        {
            var profile = Game.Profile;
            if (profile.IsPremium)
            {
                int today = DailyChallenge.DayNumber(DateTime.UtcNow);
                if (profile.CanClaimStipend(today))
                {
                    Button stipend = null;
                    stipend = UiKit.Btn(parent, "Royal stipend  +" + Balance.PremiumDailyStipend, BtnStyle.Gold, () =>
                    {
                        if (Game.Profile.ClaimStipend(today) <= 0) return;
                        Game.Audio.Play(Sfx.PickupCoin);
                        Haptics.Play(Haptic.Success);
                        Game.Save.Flush();
                        if (stipend != null) UnityEngine.Object.Destroy(stipend.gameObject);
                        UiKit.Toast("The Crown pays its own. Come back tomorrow.", "icon_crown");
                    }, "icon_crown", 32);
                    stipend.RT().At(1f, 0.5f, -40f, 80f, 470f, 100f);
                }
                else
                {
                    var held = UiKit.Frame(parent, "button_dark", 32).RT().At(1f, 0.5f, -40f, 80f, 340f, 80f);
                    UiKit.Seal(held, 60f).RT().At(0f, 0.5f, 12f, 0f, 60f, 60f);
                    UiKit.Overline(held, "Royal Warrant", 22, UiKit.Gold).RT().Fill(84f, 0f, 16f, 0f);
                }
                return;
            }

            var card = UiKit.Frame(parent, "panel", 32).RT().At(1f, 0.5f, -40f, 60f, 580f, 300f);
            UiKit.Keyline(card, 10f, 0.22f);
            UiKit.Seal(card, 104f).RT().At(0f, 1f, 22f, -22f, 104f, 104f);
            UiKit.Overline(card, "Royal Warrant", 20, UiKit.Gold).RT().At(0f, 1f, 140f, -34f, 410f, 30f);
            UiKit.Title(card, "The full game", 42).RT().At(0f, 1f, 138f, -60f, 420f, 60f).GetComponent<Text>().alignment = TextAnchor.MiddleLeft;
            UiKit.Txt(card, "All " + EraCatalog.LaunchEraCount + " eras, no adverts, double coins and a royal bow.", 24, UiKit.Soft, Font3.Body, TextAnchor.UpperLeft).RT().At(0f, 1f, 32f, -138f, 516f, 64f);
            var go = UiKit.Btn(card, "Unlock  ·  " + Game.Store.Price(Balance.ProductPremium), BtnStyle.Gold, () => Game.Flow.Warrant(Game.Flow.MainMenu), "icon_crown", 32);
            go.RT().At(0.5f, 0f, 0f, 26f, 516f, 84f);
        }
    }
}
