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
            var crown = UiKit.Icon(charter, "icon_crown", 170f);
            crown.RT().At(0.5f, 1f, 0f, -24f, 170f, 170f);
            if (!owned) crown.gameObject.AddComponent<Pulse>().amount = 0.04f;
            UiKit.Title(charter, owned ? "Sealed" : "The Full Game", 62, owned ? UiKit.Gold : UiKit.Red).RT().At(0.5f, 1f, 0f, -200f, 520f, 80f);
            string oath = owned
                ? "<i>By order of the Crown, the bearer may go anywhere in history, uninterrupted.</i>\n\nThank you, Your Grace."
                : "<i>By order of the Crown, the bearer may go anywhere in history, uninterrupted.</i>";
            UiKit.Txt(charter, oath, 28, UiKit.Ink, Font3.Body).RT().At(0.5f, 1f, 0f, -290f, 480f, owned ? 170f : 110f);
            if (!owned)
            {
                UiKit.Txt(charter, Headline(profile), 30, UiKit.Red, Font3.Bold).RT().At(0.5f, 1f, 0f, -410f, 500f, 120f);
            }
            var bow = UiKit.Img(charter, SpriteBank.Get("Gear/bow_sovereign", 0.5f, 0.5f, 100f, 64, 192), Color.white, "sovereign");
            bow.RT().At(0.5f, 0f, -150f, 40f, 64f, 192f);
            bow.RT().localRotation = Quaternion.Euler(0f, 0f, -62f);
            UiKit.Txt(charter, "<b>The Sovereign</b>\nwarrant holders only", 26, UiKit.Ink, Font3.Body, TextAnchor.MiddleLeft).RT().At(0.5f, 0f, 80f, 70f, 300f, 110f);

            // ---------------------------------------------------------------- the perks (right)
            var table = UiKit.Frame(Root, "panel_dark", 32).RT().At(1f, 0f, -40f, 40f, 1240f, 830f);
            UiKit.Txt(table, "Royal Warrant", 30, UiKit.Gold, Font3.Title, TextAnchor.MiddleLeft).RT().At(0f, 1f, 130f, -18f, 600f, 50f);
            UiKit.Txt(table, "Free game", 26, UiKit.Muted, Font3.Bold, TextAnchor.MiddleRight).RT().At(1f, 1f, -40f, -18f, 300f, 50f);
            var perks = Balance.PremiumPerks;
            for (int i = 0; i < perks.Length; i++)
            {
                var perk = perks[i];
                float y = -76f - i * 76f;
                if (i % 2 == 0) UiKit.Block(table, new Color(1f, 1f, 1f, 0.04f), "stripe").RT().At(0.5f, 1f, 0f, y + 4f, 1180f, 76f);
                UiKit.Icon(table, owned ? "icon_check" : perk.icon, 56f).RT().At(0f, 1f, 50f, y - 6f, 56f, 56f);
                UiKit.Txt(table, perk.title, 30, UiKit.Gold, Font3.Bold, TextAnchor.MiddleLeft).RT().At(0f, 1f, 130f, y, 760f, 38f);
                UiKit.Txt(table, perk.detail, 22, UiKit.Cream.WithA(0.85f), Font3.Body, TextAnchor.MiddleLeft).RT().At(0f, 1f, 130f, y - 36f, 790f, 32f);
                UiKit.Txt(table, perk.free, 22, UiKit.Muted, Font3.Body, TextAnchor.MiddleRight).RT().At(1f, 1f, -40f, y - 12f, 280f, 50f);
            }

            // ---------------------------------------------------------------- the price
            var foot = UiKit.Rect(table, "buy").At(0.5f, 0f, 0f, 24f, 1180f, 140f);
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
            else buy.gameObject.AddComponent<Pulse>().amount = 0.025f;

            string small = "One payment. No subscription. Yours for good, on every device you restore it to.";
            int saving = store.PremiumSavingPercent();
            if (saving > 0) small = "<b>Save " + saving + "%</b> on ad removal and the wardrobe bought separately, and " + Math.Max(0, EraCatalog.LaunchEraCount - Balance.FreeEras) + " more eras on top.\n" + small;
            if (!available) small = "The Crown's clerks cannot be reached just now. Check your connection and try again.";
            UiKit.Txt(foot, small, 24, UiKit.Cream.WithA(0.9f), Font3.Body, TextAnchor.MiddleLeft).RT().At(0f, 0.5f, 20f, 20f, 620f, 110f);
            var restore = UiKit.Btn(foot, "Restore purchases", BtnStyle.Dark, Restore, "icon_replay", 24);
            restore.RT().At(0f, 0f, 20f, -14f, 330f, 64f);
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
            if (mission != null && Game.Profile.CanPlay(mission))
            {
                var m = mission;
                UiKit.Modal("Sealed!", body, ("Armoury", BtnStyle.Wood, () => Game.Flow.Armoury(() => { Game.Flow.Timeline(m.eraId); MissionCard.Open(m, null); })),
                    ("Play “" + m.title + "”", BtnStyle.Gold, () => { Game.Flow.Timeline(m.eraId); MissionCard.Open(m, null); }));
            }
            else UiKit.Modal("Sealed!", body, ("Armoury", BtnStyle.Wood, () => Game.Flow.Armoury(then)), ("Splendid", BtnStyle.Gold, () => then()));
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
        /// <summary>A crown in the corner of something that the warrant opens.</summary>
        public static Image Badge(Transform parent, float size, float inset = 8f)
        {
            var b = UiKit.Icon(parent, "icon_crown", size);
            b.RT().At(1f, 1f, inset, inset, size, size);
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
                    stipend.RT().At(1f, 0.5f, -40f, 80f, 470f, 110f);
                    stipend.gameObject.AddComponent<Pulse>().amount = 0.03f;
                }
                else
                {
                    var seal = UiKit.Frame(parent, "chip", 28, new Color(0.1f, 0.08f, 0.06f, 0.85f)).RT().At(1f, 0.5f, -40f, 80f, 360f, 90f);
                    UiKit.Icon(seal, "icon_crown", 64f).RT().At(0f, 0.5f, 14f, 0f, 64f, 64f);
                    UiKit.Txt(seal, "Royal Warrant", 30, UiKit.Gold, Font3.Title, TextAnchor.MiddleLeft).RT().Fill(90f, 0f, 16f, 0f);
                }
                return;
            }

            var card = UiKit.Frame(parent, "panel", 32).RT().At(1f, 0.5f, -40f, 60f, 620f, 330f);
            var crown = UiKit.Icon(card, "icon_crown", 120f);
            crown.RT().At(0f, 1f, 20f, -16f, 120f, 120f);
            crown.gameObject.AddComponent<Pulse>().amount = 0.05f;
            UiKit.Title(card, "The Royal Warrant", 46, UiKit.Gold).RT().At(0f, 1f, 150f, -22f, 450f, 64f).GetComponent<Text>().alignment = TextAnchor.MiddleLeft;
            UiKit.Txt(card, "The full game: all " + EraCatalog.LaunchEraCount + " eras, no adverts, double coins and a royal bow.", 26, UiKit.Ink, Font3.Body, TextAnchor.UpperLeft).RT().At(0f, 1f, 152f, -92f, 440f, 90f);
            var go = UiKit.Btn(card, "Unlock the full game  ·  " + Game.Store.Price(Balance.ProductPremium), BtnStyle.Gold, () => Game.Flow.Warrant(Game.Flow.MainMenu), "icon_crown", 34);
            go.RT().At(0.5f, 0f, 0f, 26f, 570f, 104f);
        }
    }
}
