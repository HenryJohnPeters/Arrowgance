using System;
using System.Collections;
using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// Navigation between everything the player sees: splash, menus, briefing, mission, results,
    /// era transitions. Exactly one top-level screen is open at a time; modals sit above it.
    /// </summary>
    public sealed class GameFlow : MonoBehaviour
    {
        private UiScreen _screen;
        private Hud _hud;
        private bool _busy;

        public MissionDef LastMission { get; private set; }
        public DailyChallenge LastDaily { get; private set; }

        private IEnumerator Start()
        {
            UiKit.Init();
            yield return null;
            Show<SplashScreen>();
        }

        public T Show<T>() where T : UiScreen
        {
            if (_screen != null) _screen.Close();
            var s = UiScreen.Open<T>();
            _screen = s;
            return s;
        }

        // ------------------------------------------------------------------ menus
        public void MainMenu()
        {
            Game.Audio.PlayMusic("menu");
            Show<MainMenuScreen>();
        }

        public void Timeline(string eraId = null)
        {
            Game.Audio.PlayMusic("menu");
            var t = Show<TimelineScreen>();
            t.Select(eraId ?? (Game.Profile.Frontier()?.eraId ?? EraCatalog.All[0].id));
        }

        public void Armoury(Action back = null) { var a = Show<ArmouryScreen>(); a.back = back ?? MainMenu; }
        public void Settings(Action back = null) { var s = Show<SettingsScreen>(); s.back = back ?? MainMenu; }
        public void Achievements() => Show<AchievementsScreen>();
        public void Shop(Action back = null) { var s = Show<ShopScreen>(); s.back = back ?? MainMenu; }
        public void Daily() => Show<DailyScreen>();

        /// <summary>The Royal Warrant offer. Pass the contract that led here so the pitch can name it.</summary>
        public void Warrant(Action back = null, MissionDef mission = null)
        {
            WarrantScreen.PendingMission = mission;
            var w = Show<WarrantScreen>();
            w.back = back ?? MainMenu;
        }

        /// <summary>"Continue": the furthest mission the player can play, via its card.</summary>
        public void Continue()
        {
            var m = Game.Profile.Frontier();
            if (m == null) { Timeline(); return; }
            Timeline(m.eraId);
            MissionCard.Open(m, null);
        }

        // ------------------------------------------------------------------ missions
        /// <summary>From the mission card: plays any unseen era arrival, the briefing, then loads.</summary>
        public void Begin(MissionDef m, DailyChallenge daily)
        {
            if (_busy) return;
            if (daily == null && Game.Profile.RequiresPremium(m)) { Warrant(() => Timeline(m.eraId), m); return; }
            _busy = true;
            StartCoroutine(BeginRoutine(m, daily));
        }

        private IEnumerator BeginRoutine(MissionDef m, DailyChallenge daily)
        {
            var profile = Game.Profile;
            var era = EraCatalog.Get(m.eraId);
            Game.Audio.Preload(era.id, m.type == MissionType.Boss);

            string arrivalFlag = "arrived:" + era.id;
            if (daily == null && !profile.HasFlag(arrivalFlag) && era.arrival.Count > 0)
            {
                profile.SetFlag(arrivalFlag);
                bool first = EraCatalog.IndexOf(era.id) == 0;
                yield return PortalRoutine(era, first);
                yield return Talk(era, era.arrival);
            }

            // Briefings play on first attempt; afterwards they are a tap away on the card.
            if (daily == null && !profile.IsCompleted(m.id) && profile.Record(m.id) == null && m.brief.Count > 0)
                yield return Talk(era, m.brief);

            yield return LoadMission(m, daily);
            _busy = false;
        }

        private IEnumerator LoadMission(MissionDef m, DailyChallenge daily)
        {
            LastMission = m;
            LastDaily = daily;
            var loading = Show<LoadingScreen>();
            loading.Setup(m, daily);
            if (Game.Session != null) Game.Session.Teardown();
            yield return null;
            var session = MissionSession.Start(m, daily);
            while (session.State == Phase.Loading)
            {
                loading.Progress = session.LoadProgress;
                yield return null;
            }
            loading.Close(0.4f);
            _screen = null;
            _hud = UiScreen.Open<Hud>();
            _hud.Bind(session);
            session.Finished += won => StartCoroutine(Finished(session, won));
        }

        public void Retry()
        {
            if (LastMission == null) { MainMenu(); return; }
            CloseHud();
            StartCoroutine(LoadMission(LastMission, LastDaily));
        }

        public void Quit(Action then = null)
        {
            var s = Game.Session;
            if (s != null)
            {
                if (s.State != Phase.Won && s.Score.stats.arrowsFired > 0) Game.Profile.RecordAttempt(s.Mission, s.Score.stats);
                s.Teardown();
            }
            CloseHud();
            Game.Save.Flush();
            (then ?? (() => Timeline(LastMission?.eraId)))();
        }

        private void CloseHud()
        {
            if (_hud != null) { _hud.Close(0.1f); _hud = null; }
        }

        private IEnumerator Finished(MissionSession s, bool won)
        {
            var profile = Game.Profile;
            var era = s.Era;
            if (!won)
            {
                profile.RecordAttempt(s.Mission, s.Score.stats);
                Game.Save.Flush();
                var r = UiScreen.Open<ResultsScreen>();
                r.Setup(s, null);
                _screen = r;
                yield break;
            }

            RewardSummary reward = s.Daily != null ? null : profile.CompleteMission(s.Mission, s.Score.stats);
            if (s.Daily != null)
            {
                bool first = !DailyChallenge.IsDoneToday(profile, s.Daily.day);
                reward = profile.CompleteMission(s.Mission, s.Score.stats, first);
                if (first) DailyChallenge.MarkDone(profile, s.Daily.day);
            }
            Game.Save.Flush();

            if (s.Mission.outro.Count > 0 && reward.firstClear && s.Daily == null)
            {
                CloseHud();
                yield return Talk(era, s.Mission.outro);
            }
            var results = UiScreen.Open<ResultsScreen>();
            results.Setup(s, reward);
            _screen = results;
        }

        /// <summary>After the results of a first boss clear: the departure scene and the portal.</summary>
        public void EraComplete(EraDef era, string nextEraId)
        {
            StartCoroutine(EraCompleteRoutine(era, nextEraId));
        }

        private IEnumerator EraCompleteRoutine(EraDef era, string nextEraId)
        {
            Quit(() => { });
            if (era.departure.Count > 0) yield return Talk(era, era.departure);
            Game.Audio.Sting("era_complete");
            var next = EraCatalog.Get(nextEraId);
            if (next == null && era.Premium)
            {
                // The last premium era so far: back to the timeline; the credits belong to the launch story.
                Timeline(era.id);
                yield break;
            }
            if (next == null)
            {
                // The last era: roll the credits.
                var c = Show<CreditsScreen>();
                c.finale = true;
                yield break;
            }
            Game.Profile.SetFlag("arrived:" + next.id);
            yield return PortalRoutine(next, false);
            yield return Talk(next, next.arrival);
            Timeline(next.id);
        }

        // ------------------------------------------------------------------ cutscenes
        public IEnumerator Talk(EraDef era, List<LineDef> lines)
        {
            if (lines == null || lines.Count == 0) yield break;
            var d = UiScreen.Open<DialogueScreen>(UiKit.Top);
            d.Play(era, lines);
            while (d != null && !d.Done) yield return null;
        }

        public IEnumerator PortalRoutine(EraDef era, bool firstEver)
        {
            var p = UiScreen.Open<PortalScreen>(UiKit.Top);
            p.Play(era, firstEver);
            while (p != null && !p.Done) yield return null;
        }

        private void Update()
        {
            // Android back button / Escape: back out of whatever is open.
            if (!Input.GetKeyDown(KeyCode.Escape)) return;
            if (Game.Session != null && _hud != null) { _hud.TogglePause(); return; }
            if (_screen is MainMenuScreen) UiKit.Confirm("Leave?", "The past will still be here when you get back. Probably.", "Quit", Application.Quit, BtnStyle.Red);
            else if (_screen != null && !(_screen is SplashScreen)) MainMenu();
        }
    }
}
