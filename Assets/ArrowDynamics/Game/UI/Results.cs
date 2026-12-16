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
            UiKit.Pop(panel);
            UiKit.Shudder(panel);
            UiKit.Title(panel, "Contract Failed", 80, UiKit.Red).RT().At(0.5f, 1f, 0f, -40f, 1100f, 110f);
            UiKit.Txt(panel, _s.FailReason, 46, UiKit.Ink, Font3.Bold).RT().At(0.5f, 1f, 0f, -170f, 1100f, 70f);
            UiKit.Txt(panel, "<i>" + _s.Mission.hint + "</i>", 34, UiKit.Ink.WithA(0.8f), Font3.Body).RT().At(0.5f, 1f, 0f, -270f, 1100f, 140f);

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
            UiKit.IconBtn(panel, "icon_home", () => { Close(0.1f); Game.Flow.Quit(); }, 130f, BtnStyle.Red).RT().At(0.5f, 0f, 400f, 50f, 130f, 130f);
        }

        private IEnumerator BuildSuccess()
        {
            var st = _s.Score.stats;
            var m = _s.Mission;
            var panel = UiKit.Frame(Root, "panel", 32).RT().At(0.5f, 0.5f, 0f, 0f, 1600f, 920f);
            UiKit.Pop(panel);
            UiKit.Title(panel, _s.Daily != null ? "Daily Contract Fulfilled" : "Contract Fulfilled", 72).RT().At(0.5f, 1f, 0f, -30f, 1300f, 100f);
            UiKit.Txt(panel, m.title, 36, UiKit.Ink.WithA(0.75f), Font3.Title).RT().At(0.5f, 1f, 0f, -120f, 1300f, 50f);

            // Stars.
            var stars = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                stars[i] = UiKit.Icon(panel, "icon_star_empty", 150f);
                stars[i].RT().At(0.5f, 1f, (i - 1) * 170f, -180f - (i == 1 ? 0f : 24f), 150f, 150f);
            }
            var optRows = new Text[2];
            for (int i = 0; i < m.optionals.Count && i < 2; i++)
            {
                optRows[i] = UiKit.Txt(panel, "☆  " + Objectives.Describe(m.optionals[i]), 30, UiKit.Ink.WithA(0.55f), Font3.Body, TextAnchor.MiddleLeft);
                optRows[i].RT().At(0f, 1f, 80f, -370f - i * 48f, 700f, 46f);
            }

            // Score and stats.
            var score = UiKit.Title(panel, "0", 84, UiKit.Ink);
            score.RT().At(1f, 1f, -80f, -370f, 640f, 100f).GetComponent<Text>().alignment = TextAnchor.MiddleRight;
            Text newBest = null;
            if (_r.newBest && _r.firstClear == false)
            {
                newBest = UiKit.Txt(panel, "New best!", 34, UiKit.Red, Font3.Bold, TextAnchor.MiddleRight);
                newBest.RT().At(1f, 1f, -80f, -460f, 400f, 44f);
                newBest.gameObject.SetActive(false);
            }
            string stats =
                "Arrows used  <b>" + st.arrowsFired + "</b>      Eliminations  <b>" + st.kills + "</b>      Headshots  <b>" + st.headshots + "</b>\n" +
                "Longest shot  <b>" + (int)st.longestShot + " m</b>      Best chain  <b>" + st.bestChain + "</b>      Time  <b>" + U.TimeText(st.time) + "</b>" +
                (st.relicFound ? "      <b>Relic found</b>" : "");
            UiKit.Txt(panel, stats, 30, UiKit.Ink, Font3.Body).RT().At(0.5f, 0f, 0f, 260f, 1460f, 100f);

            // Coins.
            var coinRow = UiKit.Rect(panel, "coins").At(0.5f, 0f, 0f, 190f, 900f, 60f);
            UiKit.Icon(coinRow, "icon_coin", 56f).RT().At(0f, 0.5f, 0f, 0f, 56f, 56f);
            var coins = UiKit.Txt(coinRow, "+0", 44, UiKit.Ink, Font3.Bold, TextAnchor.MiddleLeft);
            coins.RT().Fill(70f, 0f, 0f, 0f);

            // Buttons.
            var buttons = UiKit.Rect(panel, "buttons").At(0.5f, 0f, 0f, 40f, 1500f, 130f);
            var next = EraCatalog.NextMission(m);
            bool replay = _s.Recorder != null && _s.Recorder.HasReplay;
            float x = -600f;
            if (replay) { UiKit.Btn(buttons, "Replay", BtnStyle.Wood, () => ReplayViewer.Open(_s.Recorder.Best), "icon_replay", 32).RT().At(0.5f, 0.5f, x, 0f, 280f, 120f); x += 300f; }
            UiKit.Btn(buttons, "Retry", BtnStyle.Wood, () => { Close(0.1f); Game.Flow.Retry(); }, "icon_retry", 32).RT().At(0.5f, 0.5f, x, 0f, 260f, 120f); x += 280f;
            UiKit.Btn(buttons, "Armoury", BtnStyle.Wood, () => { Close(0.1f); Game.Flow.Quit(() => Game.Flow.Armoury(() => Game.Flow.Timeline(m.eraId))); }, "icon_bow", 32).RT().At(0.5f, 0.5f, x, 0f, 300f, 120f); x += 320f;
            UiKit.IconBtn(buttons, "icon_home", () => { Close(0.1f); Game.Flow.Quit(); }, 120f).RT().At(0.5f, 0.5f, x - 80f, 0f, 120f, 120f);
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
                if (i > 0 && optRows[i - 1] != null && got[i]) { optRows[i - 1].text = "★  " + Objectives.Describe(m.optionals[i - 1]); optRows[i - 1].color = UiKit.Ink; }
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
                newBest.gameObject.AddComponent<Pulse>().amount = 0.05f;
            }
            yield return UiKit.CountUp(coins, 0, _r.TotalCoins, 0.6f, "+");
            if (_r.TotalCoins > 0) UiKit.Pop(coinRow, 0.3f);

            if (_r.coinsFromWarrant > 0)
            {
                var chip = UiKit.Frame(coinRow, "chip", 28, new Color(0.1f, 0.08f, 0.06f, 0.85f)).RT().At(1f, 0.5f, 0f, 0f, 300f, 70f);
                UiKit.Icon(chip, "icon_crown", 52f).RT().At(0f, 0.5f, 10f, 0f, 52f, 52f);
                UiKit.Txt(chip, "×2 Royal Warrant", 26, UiKit.Gold, Font3.Bold, TextAnchor.MiddleLeft).RT().Fill(70f, 0f, 10f, 0f);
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
            UiKit.Icon(m.GetChild(1), icon, 140f).RT().At(0.5f, 1f, 0f, 90f, 140f, 140f);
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
