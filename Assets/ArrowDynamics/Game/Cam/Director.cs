using System;
using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    public enum CaptionKind { Chapter, Cast, Boss, Verdict }

    /// <summary>One piece of on-screen titling the director asks the HUD to set.</summary>
    public struct Caption
    {
        public CaptionKind kind;
        /// <summary>Small letter-spaced line above the title ("MEDIEVAL · CONTRACT 3", "TARGET").</summary>
        public string kicker;
        public string title;
        /// <summary>Optional line under the title: an objective, an epithet, a quote.</summary>
        public string line;
        public float seconds;
        /// <summary>Verdicts only: fulfilled (gold) or failed (red).</summary>
        public bool good;
        /// <summary>Chapter titles only: set low in the frame, under a raised subject, rather than in the sky.</summary>
        public bool low;
    }

    /// <summary>
    /// The mission's film director. It runs the moments where the game should feel like a film:
    /// the establishing shot and cast introductions, the slow-motion final shot, the kill-cam,
    /// boss turns and the closing frame. It asks the camera for framings, the clock for slow
    /// motion and the mixer for muffling, and tells the HUD when to step aside for letterbox bars
    /// and titles. Ordinary play is never interrupted: it acts only when a shot decides the contract,
    /// and every directed moment is short or skippable.
    /// </summary>
    public sealed class Director : MonoBehaviour
    {
        private enum Mode { None, Intro, FinalShot, KillCam, Beat, Verdict }

        private struct Shot
        {
            public Vector2 pos;
            public float size, push, hold;
            public Actor actor;
            /// <summary>Frame the subject above centre, leaving the lower third for its card.</summary>
            public bool raise;
            public bool boss, hasCaption;
            public Caption caption;
        }

        /// <summary>How far ahead (in game seconds of flight) the final shot is spotted.</summary>
        private const float Lookahead = 0.2f;
        private const float BarsSeconds = 0.4f;

        private MissionSession _s;
        private Mode _mode;
        private float _modeTime, _until;

        // Intro.
        private readonly List<Shot> _shots = new List<Shot>();
        private int _shot;
        private float _shotTime;
        private bool _returning;
        private float _returnTime, _returnLength, _returnFromSize;
        private Vector2 _returnFrom;

        // Subjects of directed moments.
        private Actor _subject;
        private ArrowController _finalArrow;
        private Vector2 _at;
        private float _fromSize, _tilt;
        private bool _won, _killUsed, _released;

        // Eased outputs.
        private float _bars, _hud = 1f, _cinema;

        // Captions on screen, kept so a HUD that binds late still gets them.
        private readonly List<(Caption c, float until)> _live = new List<(Caption, float)>();
        private Action<Caption> _onCaption;
        private Action<bool> _onCut;

        /// <summary>0..1 eased: how far the letterbox bars are in.</summary>
        public float Bars01 => _bars * _bars * (3f - 2f * _bars);
        /// <summary>0..1: how visible the HUD's gauges and buttons should be.</summary>
        public float Hud01 => _hud;
        /// <summary>True while the director owns the camera.</summary>
        public bool Directing => _mode != Mode.None;
        public bool InIntro => _mode == Mode.Intro;
        /// <summary>How long the closing frame holds before the results.</summary>
        public float VerdictSeconds => _won ? 2.5f : 1.9f;

        public void Bind(MissionSession s) => _s = s;

        /// <summary>
        /// The HUD subscribes here; captions already on screen are re-sent with their remaining time.
        /// <paramref name="onCut"/> gets true when every caption should go, false when only shot captions should.
        /// </summary>
        public void Attach(Action<Caption> onCaption, Action<bool> onCut)
        {
            _onCaption = onCaption;
            _onCut = onCut;
            float now = Time.unscaledTime;
            foreach (var (c, until) in _live)
            {
                if (until <= now + 0.3f) continue;
                var copy = c;
                copy.seconds = until - now;
                onCaption?.Invoke(copy);
            }
        }

        public void Detach() { _onCaption = null; _onCut = null; }

        private void Show(Caption c)
        {
            _live.Add((c, Time.unscaledTime + c.seconds));
            _onCaption?.Invoke(c);
        }

        private void Enter(Mode m)
        {
            _mode = m;
            _modeTime = 0f;
            _released = false;
        }

        // ------------------------------------------------------------------ intro
        /// <summary>
        /// Plans the opening. A first visit gets the full sequence: a wide establishing shot under the
        /// contract's title, then each mark introduced in close-up, then the long pan home to the
        /// archer. Retries and dailies get one look at the mark and the pan.
        /// </summary>
        public void BeginIntro(bool full)
        {
            _shots.Clear();
            var level = _s.Level;
            var m = _s.Mission;
            bool boss = m.type == MissionType.Boss;
            var cast = new List<Shot>();

            foreach (var a in level.actors) if (a.def.role == ActorRole.Boss && a.Alive) cast.Add(CastShot(a, true));
            var marks = new List<Actor>();
            foreach (var a in level.actors) if (a.def.role == ActorRole.Target && a.Alive) marks.Add(a);
            marks.Sort((x, y) => x.Position.x.CompareTo(y.Position.x));
            for (int i = 0; i < marks.Count && cast.Count < (boss ? 1 : 2); i++) cast.Add(CastShot(marks[i], false));
            if (marks.Count > 2 && !boss && cast.Count > 0)
            {
                // A crowd of marks: say so on the last card rather than parading them all.
                var last = cast[cast.Count - 1];
                last.caption.kicker = "TARGETS";
                last.caption.line = "and " + (marks.Count - cast.Count) + " more";
                cast[cast.Count - 1] = last;
            }
            foreach (var a in level.actors)
                if (a.def.role == ActorRole.Hostage && a.Alive) { cast.Add(CastShot(a, false)); break; }
            if (cast.Count == 0)
            {
                foreach (var p in level.pieces)
                {
                    if (!p.Has(PieceFlags.Objective) || p.destroyed) continue;
                    var sh = new Shot { pos = p.Position, size = Mathf.Clamp(p.Extent * 2.2f + 3.5f, 5f, 8f), push = 1.08f, hold = 1.6f, hasCaption = true, raise = true };
                    sh.caption = new Caption { kind = CaptionKind.Cast, kicker = "OBJECTIVE", title = Pretty(p.def.skin), line = Objectives.DescribePrimary(m) };
                    cast.Add(sh);
                    break;
                }
            }

            var chapter = new Caption
            {
                kind = CaptionKind.Chapter,
                kicker = _s.Daily != null ? "DAILY CONTRACT" : _s.Era.name.ToUpperInvariant() + "   ·   CONTRACT " + (m.index + 1),
                title = m.title,
                line = Objectives.DescribePrimary(m),
            };

            if (full)
            {
                // Establishing: everything that matters in one wide frame, drifting slowly in.
                Vector2 min = level.ArcherFeet, max = level.ArcherFeet;
                foreach (var c in cast) { min = Vector2.Min(min, c.pos); max = Vector2.Max(max, c.pos); }
                if (cast.Count == 0) { Vector2 f = FallbackPoint(); min = Vector2.Min(min, f); max = Vector2.Max(max, f); }
                float aspect = Game.Cam.Cam.aspect;
                float size = Mathf.Clamp(Mathf.Max((max.x - min.x + 12f) * 0.5f / aspect, (max.y - min.y + 8f) * 0.5f), 10.5f, 15f);
                var est = new Shot { pos = (min + max) * 0.5f + Vector2.up * 2.5f, size = size, push = 1.07f, hold = 2.5f, hasCaption = true };
                chapter.seconds = est.hold - 0.1f;
                est.caption = chapter;
                _shots.Add(est);
                foreach (var c in cast) _shots.Add(c);
            }
            else
            {
                Shot look = cast.Count > 0 ? cast[0] : new Shot { pos = FallbackPoint(), size = 9f, push = 1.05f, raise = true };
                look.hold = look.boss ? 1.6f : 1.1f;
                look.size = Mathf.Max(look.size, 6.5f);
                // The title stays up through the pan home, as a reminder of the job.
                chapter.seconds = 2.8f;
                chapter.low = true;
                look.caption = chapter;
                look.hasCaption = true;
                _shots.Add(look);
            }

            _shot = -1;
            _returning = false;
            Enter(Mode.Intro);
            NextShot();
            _bars = 1f; // the film starts letterboxed rather than closing in on the first frame
            _hud = 0f;
        }

        private Shot CastShot(Actor a, bool boss)
        {
            var info = a.Info;
            string name = info.name, epithet = null;
            int comma = name.IndexOf(", ", StringComparison.Ordinal);
            if (comma > 0) { epithet = name.Substring(comma + 2); name = name.Substring(0, comma); }
            string quote = info.barks != null && info.barks.Length > 0 ? "“" + info.barks[0] + "”" : null;
            string kicker = boss ? "BOSS" : a.def.role == ActorRole.Hostage ? "CAPTIVE" : "TARGET";
            return new Shot
            {
                pos = a.Centre,
                actor = a,
                raise = true,
                boss = boss,
                size = Mathf.Clamp(3.6f + 1.9f * info.scale, 5f, 7.5f),
                push = 1.1f,
                hold = boss ? 2.5f : 1.5f,
                hasCaption = true,
                caption = new Caption { kind = boss ? CaptionKind.Boss : CaptionKind.Cast, kicker = kicker, title = name, line = epithet ?? quote },
            };
        }

        private Vector2 FallbackPoint()
        {
            var level = _s.Level;
            foreach (var p in level.pieces) if (p.Has(PieceFlags.Objective)) return p.Position;
            foreach (var sw in level.switches) if (sw.def.objective) return sw.transform.position;
            return new Vector2(level.Bounds.xMax * 0.7f, level.ArcherFeet.y + 6f);
        }

        private static string Pretty(string skin)
        {
            if (string.IsNullOrEmpty(skin)) return "The objective";
            string s = skin.Replace('_', ' ');
            return char.ToUpperInvariant(s[0]) + s.Substring(1);
        }

        private void NextShot()
        {
            _shot++;
            _shotTime = 0f;
            CutCaptions(false);
            if (_shot >= _shots.Count) { BeginReturn(); return; }
            var sh = _shots[_shot];
            // A cut, not a glide: each shot is its own frame.
            Game.Cam.Snap(ShotPos(sh), sh.size * sh.push);
            if (sh.hasCaption)
            {
                var c = sh.caption;
                if (c.seconds <= 0f) c.seconds = sh.hold - 0.15f;
                Show(c);
            }
            if (sh.actor != null)
            {
                // Introductions play a touch slow, like a held breath.
                Game.Clock.SlowFor(sh.boss ? 0.3f : 0.45f, sh.hold);
                if (sh.boss)
                {
                    Game.Audio.Sting("boss_intro", 0.9f);
                    Game.Audio.PlayAt(sh.actor.Info.machine ? Sfx.RobotDeath : Sfx.BeastRoar, sh.actor.Position, 0.7f, 0.75f);
                    Game.Cam.Punch(0.6f);
                    Game.Cam.Shake(0.25f, sh.actor.Position);
                }
                else Game.Audio.Play(Sfx.Whoosh, 0.35f, 0.8f);
            }
        }

        private static Vector2 ShotPos(Shot sh)
        {
            Vector2 p = sh.actor != null ? sh.actor.Centre + Vector2.up * 0.25f : sh.pos;
            // The camera sits below a raised subject, so it reads in the upper half above its title.
            return sh.raise ? p - Vector2.up * (sh.size * 0.2f) : p;
        }

        private void BeginReturn()
        {
            _returning = true;
            _returnTime = 0f;
            _returnFrom = Game.Cam.Position;
            _returnFromSize = Game.Cam.Size;
            Vector2 home = _s.AimFraming(out _);
            _returnLength = Mathf.Clamp(Vector2.Distance(_returnFrom, home) / 26f, 1.2f, 3f);
            Game.Clock.ClearSlow();
        }

        /// <summary>Tap during the opening: straight to the bow.</summary>
        public void SkipIntro()
        {
            if (_mode != Mode.Intro) return;
            Game.Clock.ClearSlow();
            CutCaptions(false);
            Game.Cam.Want(_s.AimFraming(out float size), size, 0.3f);
            Enter(Mode.None);
        }

        private void TickIntro(float dt)
        {
            if (!_returning)
            {
                _shotTime += dt;
                var sh = _shots[_shot];
                float k = Mathf.Clamp01(_shotTime / Mathf.Max(0.1f, sh.hold));
                float ease = 1f - (1f - k) * (1f - k);
                Game.Cam.Want(ShotPos(sh), sh.size * Mathf.Lerp(sh.push, 1f, ease), 0.08f);
                if (_shotTime >= sh.hold) NextShot();
                return;
            }
            _returnTime += dt;
            float r = Mathf.Clamp01(_returnTime / _returnLength);
            float s = r * r * (3f - 2f * r);
            Vector2 home = _s.AimFraming(out float homeSize);
            Game.Cam.Want(Vector2.Lerp(_returnFrom, home, s), Mathf.Lerp(_returnFromSize, homeSize, s), 0.2f);
            if (r >= 1f) Enter(Mode.None);
        }

        // ------------------------------------------------------------------ final shot and kill-cam
        /// <summary>
        /// Called every frame of flight. When the arrow is a moment from striking the last mark, the
        /// world drops into bullet time and the camera rides the arrow in.
        /// </summary>
        public void WatchFlight(ArrowController arrow)
        {
            // Once per arrow: a glancing blow should not get a second run-up.
            if (arrow == null || arrow == _finalArrow || !arrow.Flying) return;
            if (_mode != Mode.None && _mode != Mode.Beat) return;
            var level = _s.Level;
            if (level.failed || level.targetsLeft != 1 || level.captivesLeft > 0 || level.objectivesLeft > 0) return;
            Vector2 v = arrow.Velocity;
            float speed = v.magnitude;
            if (speed < 8f) return;
            var hit = Physics2D.Raycast(arrow.Position, v / speed, speed * Lookahead, Layers.ActorMask | Layers.WorldMask | Layers.PieceMask);
            if (hit.collider == null || hit.collider.gameObject.layer != Layers.Actor) return;
            var part = hit.collider.GetComponent<ActorPart>();
            if (part == null || part.shield) return;
            var actor = part.actor;
            if (actor == null || !actor.Alive) return;
            bool finisher = actor.def.role == ActorRole.Target || (actor.def.role == ActorRole.Boss && actor.Health01 <= 0.3f);
            if (!finisher) return;

            _finalArrow = arrow;
            _subject = actor;
            Enter(Mode.FinalShot);
            _until = Time.unscaledTime + 1.5f;
            _tilt = v.x >= 0f ? -3f : 3f;
            Game.Clock.SlowFor(0.15f, 1.2f);
            Game.Audio.Play(Sfx.Whoosh, 0.8f, 0.7f);
            Haptics.Play(Haptic.Light);
        }

        private void TickFinalShot()
        {
            var arrow = _s.Arrow;
            if (arrow != null && arrow.Flying)
            {
                Vector2 v = arrow.Velocity;
                Vector2 dir = v.sqrMagnitude > 0.01f ? v.normalized : Vector2.right;
                // Ride just behind and above the arrow, with the mark in the leading space.
                Game.Cam.Want(arrow.Position + dir * 1.8f + Vector2.up * 0.4f, 4.6f, 0.06f);
            }
            else if (_subject != null) Game.Cam.Want(_subject.Centre, 5f, 0.12f);
            if (Time.unscaledTime > _until) Enter(Mode.None);
        }

        /// <summary>The contract has just been decided: hold on the moment it happened.</summary>
        public void KillCam(Vector2 at, Actor victim)
        {
            if (_killUsed || _mode == Mode.Verdict || _mode == Mode.Intro) return;
            _killUsed = true;
            _subject = victim;
            _at = at;
            if (_mode != Mode.FinalShot) _tilt = Game.Cam.Position.x < at.x ? -2f : 2f;
            Enter(Mode.KillCam);
            _until = Time.unscaledTime + 1.7f;
            _fromSize = victim != null ? Mathf.Clamp(3.4f + 1.8f * victim.Info.scale, 4.8f, 7f) : 6.5f;
            Game.Clock.SlowFor(0.2f, 1.1f);
            Game.Cam.Punch(0.8f);
            Haptics.Play(Haptic.Heavy);
        }

        private Vector2 SubjectPos => _subject != null ? _subject.Centre : _at;

        private void TickKillCam()
        {
            float k = Mathf.Clamp01(_modeTime / 1.7f);
            // Close on the fall, then ease back a little to let it breathe.
            Game.Cam.Want(SubjectPos, _fromSize * Mathf.Lerp(1f, 1.22f, k * k), _modeTime < 0.2f ? 0.08f : 0.18f);
            if (Time.unscaledTime > _until) Enter(Mode.None);
        }

        /// <summary>A boss changing phase: a beat of slow motion and a hard look at them.</summary>
        public void Beat(Actor boss)
        {
            if (boss == null) return;
            Game.Cam.Punch(0.6f);
            if (_mode != Mode.None && _mode != Mode.Beat) return;
            _subject = boss;
            _tilt = Game.Cam.Position.x < boss.Position.x ? 2.5f : -2.5f;
            Enter(Mode.Beat);
            _until = Time.unscaledTime + 1.4f;
            Game.Clock.SlowFor(0.35f, 0.8f);
        }

        private void TickBeat()
        {
            if (!_s.ArrowActive && _subject != null) Game.Cam.Want(_subject.Centre + Vector2.up * 0.5f, 7f, 0.2f);
            if (Time.unscaledTime > _until) Enter(Mode.None);
        }

        // ------------------------------------------------------------------ verdict
        /// <summary>The closing frame before the results: a title over the last thing that mattered.</summary>
        public void Verdict(bool won, Vector2 at, string reason)
        {
            bool fromKill = _mode == Mode.KillCam || _mode == Mode.FinalShot;
            if (!fromKill) { _subject = null; _at = at; }
            _won = won;
            _fromSize = Game.Cam.Size;
            if (!won) _tilt = 0f;
            Enter(Mode.Verdict);
            CutCaptions(true);
            Show(new Caption
            {
                kind = CaptionKind.Verdict,
                kicker = _s.Mission.title.ToUpperInvariant(),
                title = won ? "Contract fulfilled" : "Contract failed",
                line = won ? null : reason,
                good = won,
                seconds = VerdictSeconds + 0.4f,
            });
        }

        private void TickVerdict()
        {
            if (_released) return;
            float k = Mathf.Clamp01(_modeTime / VerdictSeconds);
            float ease = k * k * (3f - 2f * k);
            // Won: a slow push in. Lost: the camera steps back from it.
            float size = _won ? _fromSize * Mathf.Lerp(1f, 0.9f, ease) : _fromSize * Mathf.Lerp(1f, 1.18f, ease);
            Game.Cam.Want(SubjectPos, size, 0.3f);
        }

        /// <summary>The results are up: bars away, camera free.</summary>
        public void Release()
        {
            _released = true;
            CutCaptions(true);
        }

        /// <summary>Play resumes (a rewarded continue after a loss).</summary>
        public void Resume()
        {
            Enter(Mode.None);
            _tilt = 0f;
            CutCaptions(true);
        }

        private void CutCaptions(bool all)
        {
            float now = Time.unscaledTime;
            // The chapter title outlives a skip; everything else goes with its shot.
            _live.RemoveAll(x => x.until <= now || all || x.c.kind != CaptionKind.Chapter);
            _onCut?.Invoke(all);
        }

        // ------------------------------------------------------------------ per frame
        /// <summary>Called by the session at the end of its update, so directed framings win.</summary>
        public void Tick(float dt)
        {
            _modeTime += dt;
            switch (_mode)
            {
                case Mode.Intro: TickIntro(dt); break;
                case Mode.FinalShot: TickFinalShot(); break;
                case Mode.KillCam: TickKillCam(); break;
                case Mode.Beat: TickBeat(); break;
                case Mode.Verdict: TickVerdict(); break;
            }

            var st = _s.State;
            bool ended = st == Phase.Won || st == Phase.Lost;
            float bars = 0f, hud = 1f, cinema = 0f, tilt = 0f, sway = 0f;
            switch (_mode)
            {
                case Mode.Intro:
                    bars = _returning ? 0f : 1f;
                    hud = _returning && _returnTime > _returnLength * 0.5f ? 1f : 0f;
                    cinema = _returning ? 0f : 0.2f;
                    sway = 1f;
                    break;
                case Mode.FinalShot: bars = 1f; hud = 0f; cinema = 0.8f; tilt = _tilt; break;
                case Mode.KillCam: bars = 1f; hud = 0f; cinema = 0.65f; tilt = _tilt * 0.7f; sway = 0.5f; break;
                case Mode.Beat: bars = 1f; cinema = 0.4f; tilt = _tilt; break;
                case Mode.Verdict: bars = _released ? 0f : 1f; hud = 0f; cinema = _won ? 0f : 0.35f; tilt = _won ? _tilt * 0.4f : 0f; sway = 1f; break;
            }
            if (ended) hud = 0f;
            _bars = Mathf.MoveTowards(_bars, bars, dt / BarsSeconds);
            _hud = Mathf.MoveTowards(_hud, hud, dt / (hud > _hud ? 0.45f : 0.2f));
            _cinema = Mathf.MoveTowards(_cinema, cinema, dt / 0.3f);
            Game.Audio.SetCinema(_cinema);
            Game.Cam.Tilt(tilt);
            Game.Cam.Sway(sway);
        }

        private void OnDestroy()
        {
            if (Game.Audio != null) Game.Audio.SetCinema(0f);
            if (Game.Cam != null) Game.Cam.ResetCinema();
        }
    }
}
