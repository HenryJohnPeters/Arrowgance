using System.Collections;
using ArrowDynamics.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// End of a contract. On success: stars land one by one, the score counts up, coins are paid,
    /// unlocks and honours are announced, and the best shot can be watched or shared. On failure:
    /// the reason, the hint, and a way straight back in.
    /// </summary>
    public sealed class ResultsScreen : UiScreen
    {
        private MissionSession _s;
        private RewardSummary _r;

        protected override void Build() { }

        public void Setup(MissionSession s, RewardSummary reward)
        {
            _s = s;
            _r = reward;
            UiKit.Dim(Root, 0.55f);
            if (reward == null) BuildFailure();
            else StartCoroutine(BuildSuccess());
        }

        private void BuildFailure()
        {
            var panel = UiKit.Frame(Root, "panel", 32).RT().At(0.5f, 0.5f, 0f, 0f, 1300f, 760f);
            UiKit.Keyline(panel, 12f, 0.22f);
            UiKit.Pop(panel);
            UiKit.Shudder(panel);
            UiKit.Overline(panel, _s.Mission.title, 22, UiKit.Soft, TextAnchor.MiddleCenter).RT().At(0.5f, 1f, 0f, -48f, 1100f, 34f);
            UiKit.Title(panel, "Contract Failed", 76, UiKit.Coral).RT().At(0.5f, 1f, 0f, -80f, 1100f, 100f);
            UiKit.ArrowRule(panel, 240f, UiKit.Coral.WithA(0.7f)).RT().At(0.5f, 1f, 0f, -186f, 240f, 16f);
            UiKit.Txt(panel, _s.FailReason, 40, UiKit.Cream, Font3.Bold).RT().At(0.5f, 1f, 0f, -214f, 1100f, 60f);
            UiKit.Txt(panel, "<i>" + _s.Mission.hint + "</i>", 32, UiKit.Soft, Font3.Body).RT().At(0.5f, 1f, 0f, -290f, 1000f, 130f);

            bool canContinue = _s.FailReason == "Out of arrows." && !_s.ContinueUsed && Game.Ads.CanOfferRewarded;
            if (canContinue)
            {
                // Warrant holders are restocked by the Crown; everyone else watches an advert.
                UiKit.Btn(panel, "Two more arrows", BtnStyle.Gold, () =>
                    Game.Ads.ShowRewarded("continue", ok =>
                    {
                        if (!ok) return;
                        Close(0.15f);
                        _s.GrantArrows(2);
                    }), Game.Ads.RewardIsFree ? "icon_crown" : "icon_ad", 36).RT().At(0.5f, 0f, 0f, 200f, 560f, 120f);
            }
            UiKit.Btn(panel, "Try again", BtnStyle.Gold, () => { Close(0.1f); Game.Flow.Retry(); }, "icon_retry", 40).RT().At(0.5f, 0f, -300f, 50f, 380f, 130f);
            UiKit.Btn(panel, "Armoury", BtnStyle.Wood, () => { Game.Flow.Quit(() => Game.Flow.Armoury(() => Game.Flow.Timeline(_s.Mission.eraId))); Close(0.1f); }, "icon_bow", 36).RT().At(0.5f, 0f, 100f, 50f, 340f, 130f);
            UiKit.IconBtn(panel, "icon_home", () => { Close(0.1f); Game.Flow.Quit(); }, 130f).RT().At(0.5f, 0f, 400f, 50f, 130f, 130f);
        }

        private IEnumerator BuildSuccess()
        {
            var st = _s.Score.stats;
            var m = _s.Mission;
            var panel = UiKit.Frame(Root, "panel", 32).RT().At(0.5f, 0.5f, 0f, 0f, 1600f, 920f);
            UiKit.Keyline(panel);
            UiKit.Pop(panel);
            UiKit.Overline(panel, m.title, 22, UiKit.Gold, TextAnchor.MiddleCenter).RT().At(0.5f, 1f, 0f, -40f, 1300f, 34f);
            UiKit.Title(panel, _s.Daily != null ? "Daily Contract Fulfilled" : "Contract Fulfilled", 68).RT().At(0.5f, 1f, 0f, -72f, 1300f, 90f);
            UiKit.ArrowRule(panel, 240f).RT().At(0.5f, 1f, 0f, -168f, 240f, 16f);

            // Stars.
            var stars = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                stars[i] = UiKit.Icon(panel, "icon_star_empty", 150f);
                stars[i].RT().At(0.5f, 1f, (i - 1) * 170f, -196f - (i == 1 ? 0f : 24f), 150f, 150f);
            }
            // The optional objectives, each with a small star that fills when it is earned.
            var optRows = new Text[2];
            var optStars = new Image[2];
            for (int i = 0; i < m.optionals.Count && i < 2; i++)
            {
                optStars[i] = UiKit.Icon(panel, "icon_star_empty", 34f);
                optStars[i].RT().At(0f, 1f, 80f, -392f - i * 52f, 34f, 34f);
                optRows[i] = UiKit.Txt(panel, Objectives.Describe(m.optionals[i]), 28, UiKit.Soft, Font3.Body, TextAnchor.MiddleLeft);
                optRows[i].RT().At(0f, 1f, 128f, -386f - i * 52f, 680f, 46f);
            }

            // Score and stats.
            var score = UiKit.Txt(panel, "0", 84, UiKit.Cream, Font3.Title, TextAnchor.MiddleRight, true);
            score.RT().At(1f, 1f, -80f, -386f, 640f, 100f);
            Text newBest = null;
            if (_r.newBest && _r.firstClear == false)
            {
                newBest = UiKit.Overline(panel, "New best", 24, UiKit.Gold, TextAnchor.MiddleRight);
                newBest.RT().At(1f, 1f, -84f, -482f, 400f, 36f);
                newBest.gameObject.SetActive(false);
            }
            // Labels in the secondary tone, figures in full cream.
            string B(string v) => "<color=#F4EFE4><b>" + v + "</b></color>";
            string stats =
                "Arrows used  " + B(st.arrowsFired.ToString()) + "      Eliminations  " + B(st.kills.ToString()) + "      Headshots  " + B(st.headshots.ToString()) + "\n" +
                "Longest shot  " + B((int)st.longestShot + " m") + "      Best chain  " + B(st.bestChain.ToString()) + "      Time  " + B(U.TimeText(st.time)) +
                (st.relicFound ? "      " + B("Relic found") : "");
            UiKit.Txt(panel, stats, 28, UiKit.Soft, Font3.Body).RT().At(0.5f, 0f, 0f, 262f, 1460f, 96f).GetComponent<Text>().lineSpacing = 1.2f;

            // Coins.
            var coinRow = UiKit.Rect(panel, "coins").At(0.5f, 0f, 0f, 190f, 900f, 60f);
            UiKit.Icon(coinRow, "icon_coin", 56f).RT().At(0f, 0.5f, 0f, 0f, 56f, 56f);
            var coins = UiKit.Txt(coinRow, "+0", 44, UiKit.Cream, Font3.Bold, TextAnchor.MiddleLeft);
            coins.RT().Fill(70f, 0f, 0f, 0f);

            // Buttons.
            var buttons = UiKit.Rect(panel, "buttons").At(0.5f, 0f, 0f, 40f, 1500f, 130f);
            var next = EraCatalog.NextMission(m);
            bool replay = _s.Recorder != null && _s.Recorder.HasReplay;
            // Secondary actions from the left, 20 apart; the way on sits alone at the right.
            float x = 0f;
            void Left(Button b, float w) { b.RT().At(0f, 0.5f, x, 0f, w, 120f); x += w + 20f; }
            if (replay) Left(UiKit.Btn(buttons, "Replay", BtnStyle.Wood, () => ReplayViewer.Open(_s.Recorder.Best), "icon_replay", 32), 280f);
            Left(UiKit.Btn(buttons, "Retry", BtnStyle.Wood, () => { Close(0.1f); Game.Flow.Retry(); }, "icon_retry", 32), 260f);
            Left(UiKit.Btn(buttons, "Armoury", BtnStyle.Wood, () => { Close(0.1f); Game.Flow.Quit(() => Game.Flow.Armoury(() => Game.Flow.Timeline(m.eraId))); }, "icon_bow", 32), 300f);
            Left(UiKit.IconBtn(buttons, "icon_home", () => { Close(0.1f); Game.Flow.Quit(); }, 120f), 120f);
            Button nextBtn = null;
            if (_r.eraCompleted && _s.Daily == null)
            {
                var era = _s.Era;
                nextBtn = UiKit.Btn(buttons, _r.nextEraId != null ? "Through the portal" : "The end?", BtnStyle.Gold, () => { Close(0.1f); Game.Flow.EraComplete(era, _r.nextEraId); }, "icon_next", 32);
            }
            else if (next != null && _s.Daily == null && Game.Profile.RequiresPremium(next))
                // The free game ends here for this era: the next step is the warrant, named after the contract it opens.
                nextBtn = UiKit.Btn(buttons, "Next contract", BtnStyle.Gold, () => { Close(0.1f); Game.Flow.Quit(() => Game.Flow.Warrant(() => Game.Flow.Timeline(next.eraId), next)); }, "icon_crown", 32);
            else if (next != null && _s.Daily == null)
                nextBtn = UiKit.Btn(buttons, "Next contract", BtnStyle.Gold, () => { Close(0.1f); Game.Flow.Quit(() => { Game.Flow.Timeline(next.eraId); MissionCard.Open(next, null); }); }, "icon_next", 32);
            if (nextBtn != null) nextBtn.RT().At(1f, 0.5f, 0f, 0f, 380f, 120f);

            // Animate.
            yield return new WaitForSecondsRealtime(0.35f);
            bool[] got = { true, _r.opt1, _r.opt2 };
            for (int i = 0; i < 3; i++)
            {
                if (i > 0 && optRows[i - 1] != null && got[i]) { optStars[i - 1].sprite = SpriteBank.Ui("icon_star"); optRows[i - 1].color = UiKit.Cream; }
                if (!got[i]) continue;
                stars[i].sprite = SpriteBank.Ui("icon_star");
                var rt = stars[i].RT();
                Runner.Tween(0.35f, k => { if (rt != null) rt.localScale = Vector3.one * Mathf.LerpUnclamped(2.2f, 1f, Runner.EaseOutBack(k)); }, null, false);
                // Each star lands with a bloom and a scatter of sparkles; the third lands biggest.
                bool last = i == 2;
                Runner.After(0.16f, () =>
                {
                    if (rt == null || panel == null) return;
                    // Stars hang from the panel's top edge by their own top edge; the burst wants the panel-centre offset of the star's middle.
                    Vector2 centre = rt.anchoredPosition + new Vector2(0f, panel.rect.height * 0.5f - rt.sizeDelta.y * 0.5f);
                    var burst = UiKit.Burst(panel, centre, UiKit.Gold, last ? 12 : 8, last ? 220f : 170f);
                    if (burst != null) burst.SetSiblingIndex(rt.GetSiblingIndex()); // bloom behind the star, not over it
                    UiKit.Shudder(panel, last ? 10f : 5f, 0.25f);
                });
                Game.Audio.Play(Sfx.Star, 0.9f, 1f, 0f, i);
                Haptics.Play(Haptic.Medium);
                yield return new WaitForSecondsRealtime(0.4f);
            }
            yield return UiKit.CountUp(score, 0, st.score, 1.1f);
            UiKit.Pop(score.RT(), 0.3f);
            if (newBest != null)
            {
                newBest.gameObject.SetActive(true);
                UiKit.Pop(newBest.RT(), 0.35f);
            }
            yield return UiKit.CountUp(coins, 0, _r.TotalCoins, 0.6f, "+");
            if (_r.TotalCoins > 0) UiKit.Pop(coinRow, 0.3f);

            if (_r.coinsFromWarrant > 0)
            {
                var chip = UiKit.Frame(coinRow, "chip", 28, UiKit.Gold.WithA(0.14f)).RT().At(1f, 0.5f, 0f, 0f, 300f, 64f);
                UiKit.Icon(chip, "icon_crown", 36f, UiKit.Gold).RT().At(0f, 0.5f, 18f, 0f, 36f, 36f);
                UiKit.Txt(chip, "×2 Royal Warrant", 26, UiKit.Gold, Font3.Bold, TextAnchor.MiddleLeft).RT().Fill(66f, 0f, 12f, 0f);
                UiKit.Pop(chip);
            }
            else if (_r.TotalCoins > 0 && Game.Ads.CanOfferRewarded && !Game.Ads.RewardIsFree && _s.Daily == null)
            {
                Button dbl = null;
                dbl = UiKit.Btn(coinRow, "Double it", BtnStyle.Dark, () =>
                    Game.Ads.ShowRewarded("double_coins", ok =>
                    {
                        if (!ok || dbl == null) return;
                        Game.Profile.AddCoins(_r.TotalCoins);
                        Game.Save.Flush();
                        coins.text = "+" + (_r.TotalCoins * 2).ToString("N0");
                        Game.Audio.Play(Sfx.PickupCoin);
                        Destroy(dbl.gameObject);
                    }), "icon_ad", 28);
                dbl.RT().At(1f, 0.5f, 0f, 0f, 280f, 80f);
            }

            foreach (var u in _r.unlocks)
            {
                Game.Audio.Play(Sfx.PickupRelic);
                yield return Announce("Unlocked", Balance.UnlockName(u), UnlockIcon(u));
            }
            foreach (var a in _r.achievements)
            {
                Game.Audio.Play(Sfx.Star, 1f, 1f, 0f, 2);
                yield return Announce("Honour: " + a.name, a.desc + "  (+" + a.reward + " coins)", "icon_trophy");
            }
            if (_r.newRelic) UiKit.Toast("Relic found. Its previous owner will not be needing it.", "icon_relic");

            // Interstitials only ever come between contracts, never in the middle of one.
            Game.Ads.MaybeInterstitial("between_missions", null);
        }

        private static string UnlockIcon(string u)
        {
            if (u.StartsWith("arrow:")) return "icon_arrow_" + u.Substring(6);
            if (u.StartsWith("bow:")) return "icon_bow";
            if (u.StartsWith("outfit:")) return "icon_outfit";
            return "icon_trail";
        }

        private IEnumerator Announce(string title, string body, string icon)
        {
            bool done = false;
            var m = UiKit.Modal(title, body, ("Splendid", BtnStyle.Gold, () => done = true));
            // A medallion across the panel's top edge.
            var crest = UiKit.ModalCrest(m, 148f);
            var ring = UiKit.Disc(crest, 148f, UiKit.Gold).RT().At(0.5f, 0.5f, 0f, 0f, 148f, 148f);
            var plate = UiKit.Disc(ring, 140f, U.Hex("161D2A")).RT().At(0.5f, 0.5f, 0f, 0f, 140f, 140f);
            bool glyph = UiKit.IsGlyph(icon);
            float size = glyph ? 72f : 104f;
            UiKit.Icon(plate, icon, size, glyph ? UiKit.Gold : (Color?)null).RT().At(0.5f, 0.5f, 0f, 0f, size, size);
            while (!done && m != null) yield return null;
        }
    }

    /// <summary>Plays a captured shot as a flipbook, with sharing.</summary>
    public sealed class ReplayViewer : MonoBehaviour
    {
        private ReplayClip _clip;
        private Texture2D _tex;
        private RawImage _img;
        private float _t;

        public static void Open(ReplayClip clip)
        {
            if (clip == null) return;
            var root = UiKit.Rect(UiKit.Top, "replay");
            UiKit.Dim(root, 0.9f);
            var v = root.gameObject.AddComponent<ReplayViewer>();
            v._clip = clip;
            v._tex = new Texture2D(clip.width, clip.height, TextureFormat.RGB565, false) { filterMode = FilterMode.Bilinear };
            var frame = UiKit.Frame(root, "panel_dark", 32).RT().At(0.5f, 0.55f, 0f, 0f, 1500f, 1500f * clip.height / clip.width + 40f);
            v._img = UiKit.Rect(frame, "view").gameObject.AddComponent<RawImage>();
            v._img.RT().Fill(20f, 20f, 20f, 20f);
            v._img.texture = v._tex;
            UiKit.Title(root, "Replay", 56).RT().At(0.5f, 1f, 0f, -20f, 800f, 80f);
            UiKit.Btn(root, "Share", BtnStyle.Gold, () => v.Share(), "icon_share", 36).RT().At(0.5f, 0f, 220f, 30f, 360f, 110f);
            UiKit.Btn(root, "Close", BtnStyle.Wood, () => Destroy(root.gameObject), "icon_cross", 36).RT().At(0.5f, 0f, -220f, 30f, 360f, 110f);
        }

        private void Update()
        {
            if (_clip == null || _clip.frames.Count == 0) return;
            _t += Time.unscaledDeltaTime;
            int i = (int)(_t * _clip.fps) % (_clip.frames.Count + _clip.fps / 2);
            if (i >= _clip.frames.Count) i = _clip.frames.Count - 1; // hold the last frame briefly before looping
            _tex.SetPixelData(_clip.frames[i], 0);
            _tex.Apply(false);
        }

        private void Share()
        {
            var veil = UiKit.Veil("Developing the film…");
            ReplayRecorder.ExportGif(_clip, path =>
            {
                if (veil != null) Destroy(veil);
                if (path == null) { UiKit.Toast("Could not save the replay.", "icon_cross"); return; }
                Game.Profile.AddStat(Stat.ReplaysShared, 1);
                var newly = new System.Collections.Generic.List<AchievementInfo>();
                Achievements.Evaluate(Game.Profile, newly);
                foreach (var a in newly) { Game.Profile.AddCoins(a.reward); UiKit.Toast("Honour: " + a.name, "icon_trophy"); }
                Game.Save.Flush();
                string text = "\"" + _clip.missionTitle + "\" — Arrow Dynamics: Hood Behaviour. Fire recklessly. Steer responsibly.";
                if (!ShareService.ShareImage(path, "image/gif", text)) UiKit.Toast("Replay saved to " + path, "icon_check", 4f);
            });
        }

        private void OnDestroy()
        {
            if (_tex != null) Destroy(_tex);
        }
    }
}
