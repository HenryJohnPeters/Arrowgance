using System;
using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    /// <summary>Rule changes layered on a mission (daily challenge twists).</summary>
    public sealed class MissionRules
    {
        public float gravityScale = 1f;
        public Vector2 extraWind;
        public float regenScale = 1f;
        public float focusScale = 1f;
        public float speedScale = 1f;
        public int quiverOverride;
        public bool standardOnly;
        public float timeLimit;

        public static MissionRules From(DailyChallenge c)
        {
            if (c == null) return new MissionRules();
            return new MissionRules
            {
                gravityScale = c.gravityScale, extraWind = c.extraWind.V(), regenScale = c.regenScale, focusScale = c.focusScale,
                speedScale = c.speedScale, quiverOverride = c.quiverOverride, standardOnly = c.standardOnly, timeLimit = c.timeLimit,
            };
        }
    }

    /// <summary>
    /// The live form of a MissionDef: owns every object in the world, the wiring between them,
    /// objective state, and the bookkeeping the scoring system needs.
    /// </summary>
    public sealed partial class Level : MonoBehaviour
    {
        public MissionDef def;
        public EraDef era;
        public MissionRules rules;
        public ScoreKeeper score;

        public readonly List<Piece> pieces = new List<Piece>();
        public readonly List<Rope> ropes = new List<Rope>();
        public readonly List<Zone> zones = new List<Zone>();
        public readonly List<Actor> actors = new List<Actor>();
        /// <summary>Recent breaks, blasts and cuts by the player, for crediting the deaths they lead to.</summary>
        public readonly Aftershocks aftershocks = new Aftershocks();
        public readonly List<SwitchObj> switches = new List<SwitchObj>();
        public readonly List<Pickup> pickups = new List<Pickup>();
        public readonly List<Critter> critters = new List<Critter>();
        private readonly Dictionary<string, Piece> _pieceById = new Dictionary<string, Piece>();
        private readonly Dictionary<string, IActuatable> _actuators = new Dictionary<string, IActuatable>();
        private readonly Dictionary<Zone, Cause> _zoneCauses = new Dictionary<Zone, Cause>();

        private struct Pending { public float at; public ActionDef action; public Cause cause; }
        private readonly List<Pending> _pending = new List<Pending>();

        public bool Ready { get; private set; }
        public Rect Bounds { get; private set; }
        public Vector2 ArcherFeet => def.archer.V();

        // Objective state.
        public int targetsLeft, captivesLeft, objectivesLeft, targetsTotal, captivesTotal, objectivesTotal;
        public bool failed;
        public string failReason;
        public Actor boss;
        public event Action ObjectivesChanged;
        public event Action<Actor, string> Barked;
        public event Action<string> BossTaunt;

        /// <summary>Game time until which something is still obviously going on (fuses, fires, delayed actions).</summary>
        private float _activeUntil;
        private float _calmSince;

        public bool Complete => !failed && targetsLeft <= 0 && captivesLeft <= 0 && objectivesLeft <= 0;

        /// <summary>Where the latest objective was settled (a mark down, a captive freed, a target destroyed), for the kill-cam.</summary>
        public Vector2 DecisivePos { get; private set; }
        /// <summary>The character involved in <see cref="DecisivePos"/>, if there was one.</summary>
        public Actor DecisiveActor { get; private set; }
        public float DecisiveTime { get; private set; } = -99f;

        private void NoteDecisive(Vector2 at, Actor actor)
        {
            DecisivePos = at;
            DecisiveActor = actor;
            DecisiveTime = Time.unscaledTime;
        }

        public Piece FindPiece(string id) => !string.IsNullOrEmpty(id) && _pieceById.TryGetValue(id, out var p) ? p : null;

        // ------------------------------------------------------------------ wiring
        public void RunActions(ActionDef[] actions, Cause cause)
        {
            if (actions == null) return;
            foreach (var a in actions)
            {
                if (a.delay <= 0f) Execute(a, cause);
                else { _pending.Add(new Pending { at = Time.time + a.delay, action = a, cause = cause }); NoteActivity(a.delay + 1.5f); }
            }
        }

        private void Execute(ActionDef a, Cause cause)
        {
            if (a.target != null && _actuators.TryGetValue(a.target, out var t) && t != null)
            {
                try { t.Actuate(a.verb, cause); }
                catch (Exception e) { Debug.LogError("[Level] Action " + a.verb + " on '" + a.target + "' failed: " + e); }
            }
            NoteActivity(2f);
        }

        /// <summary>Generic Release on a plain piece: cut whatever ropes hold it and unpin its hinges.</summary>
        public void ReleasePiece(Piece p, Cause cause)
        {
            foreach (var r in ropes) if (!r.cut && r.Attaches(p)) r.Cut(cause, (r.EndA + r.EndB) * 0.5f, false);
            p.Wake();
        }

        public void NoteZoneCause(Zone z, Cause c) { if (c.IsPlayer) _zoneCauses[z] = c; }
        public Cause ZoneCause(Zone z) => _zoneCauses.TryGetValue(z, out var c) ? c.Next() : Cause.None;

        // ------------------------------------------------------------------ activity / calm detection
        public void NoteActivity(float seconds) => _activeUntil = Mathf.Max(_activeUntil, Time.time + seconds);

        /// <summary>
        /// True once nothing is moving or about to happen: used to decide when a shot's
        /// consequences have finished playing out.
        /// </summary>
        public bool IsCalm(float forSeconds)
        {
            return Time.time - _calmSince >= forSeconds;
        }

        private bool AnythingHappening()
        {
            if (Time.time < _activeUntil || _pending.Count > 0) return true;
            for (int i = 0; i < pieces.Count; i++)
            {
                var p = pieces[i];
                if (p.destroyed || p.rb == null || p.rb.bodyType != RigidbodyType2D.Dynamic || !p.rb.simulated) continue;
                if (p.burning && p.maxHp > 0f) return true;
                if (p.rb.IsAwake() && p.rb.linearVelocity.sqrMagnitude > 0.5f && Bounds.Contains(p.rb.position)) return true;
            }
            for (int i = 0; i < actors.Count; i++) if (actors[i].Busy) return true;
            return false;
        }

        // ------------------------------------------------------------------ noise
        /// <summary>Something loud happened: living actors within earshot react.</summary>
        public void NoteNoise(Vector2 pos, float radius)
        {
            for (int i = 0; i < actors.Count; i++)
            {
                var a = actors[i];
                if (a.Alive && Vector2.Distance(a.Position, pos) <= radius) a.Alert(pos);
            }
            for (int i = 0; i < critters.Count; i++)
                if (critters[i] != null && Vector2.Distance(critters[i].transform.position, pos) <= radius + 6f) critters[i].Startle(pos);
        }

        // ------------------------------------------------------------------ notifications
        public void OnActorDown(Actor a, Hit hit, bool headshot)
        {
            var info = a.Info;
            score.OnKill(new KillInfo
            {
                basePoints = info.points, role = a.def.role, headshot = headshot, kind = hit.kind, cause = hit.cause,
                worldPos = (a.Position + Vector2.up * 1.6f).C(), name = info.name,
            });
            switch (a.def.role)
            {
                case ActorRole.Target: case ActorRole.Boss:
                    targetsLeft = Mathf.Max(0, targetsLeft - 1);
                    NoteDecisive(a.Centre, a);
                    break;
                case ActorRole.Hostage:
                    Fail("A captive was lost.");
                    break;
            }
            NoteNoise(a.Position, 12f);
            NoteActivity(1.5f);
            if (targetsLeft == 0) FreeUnboundCaptives();
            ObjectivesChanged?.Invoke();
        }

        private void FreeUnboundCaptives()
        {
            foreach (var a in actors)
                if (a.def.role == ActorRole.Hostage && a.Alive && !a.Freed && !a.Caged) a.SetFree();
        }

        public void OnCaptiveFreed(Actor a)
        {
            captivesLeft = Mathf.Max(0, captivesLeft - 1);
            NoteDecisive(a.Centre, a);
            score.OnHostageFreed((a.Position + Vector2.up * 1.6f).C());
            Game.Audio.PlayAt(Sfx.Cheer, a.Position, 0.9f);
            Game.Fx.Play(FxType.Stars, a.Position + Vector2.up * 1.6f, 1f, default, new Color(0.6f, 0.9f, 1f));
            ObjectivesChanged?.Invoke();
        }

        public void OnActorEscaped(Actor a)
        {
            if (a.def.role == ActorRole.Target || a.def.role == ActorRole.Boss) Fail(a.Info.name + " got away.");
        }

        public void OnPieceDestroyed(Piece p, Cause cause)
        {
            aftershocks.Note(p.Position.C(), p.Extent, cause, Time.time);
            // Whoever stood on it lost their footing to the shot that broke it.
            if (cause.IsPlayer && p.rb != null) foreach (var a in actors) if (a != null && a.Ground == p.rb) a.Credit(cause.Next());
            score.OnPieceDestroyed(cause, p.Position.C(), p.Has(PieceFlags.Objective));
            if (p.Has(PieceFlags.Objective)) { objectivesLeft = Mathf.Max(0, objectivesLeft - 1); NoteDecisive(p.Position, null); ObjectivesChanged?.Invoke(); }
            if (p.Has(PieceFlags.Protected)) Fail("Something that had to survive did not.");
            // Whatever it was holding up is now loose.
            foreach (var r in ropes) if (!r.cut && r.Attaches(p)) r.Cut(cause, p.Position, false);
            WakeAround(p.Position, p.Extent + 1.5f, cause);
            NoteActivity(1.5f);
        }

        public void OnRopeCut(Rope r, Cause cause, Vector2 point) => score.OnRopeCut(cause, point.C());
        public void OnExplosion(Vector2 pos, float radius, Cause cause) { score.OnExplosion(cause, pos.C()); aftershocks.Note(pos.C(), radius, cause, Time.time); WakeAround(pos, radius * 1.6f); }

        public void OnSwitchTriggered(SwitchObj s, Cause cause)
        {
            score.OnSwitch(((Vector2)s.transform.position).C(), s.def.objective);
            if (s.def.objective) { objectivesLeft = Mathf.Max(0, objectivesLeft - 1); NoteDecisive(s.transform.position, null); ObjectivesChanged?.Invoke(); }
        }

        public void Bark(Actor a, string line) => Barked?.Invoke(a, line);
        public void Taunt(string line) => BossTaunt?.Invoke(line);

        public void Fail(string reason)
        {
            if (failed || Complete) return;
            failed = true;
            failReason = reason;
            ObjectivesChanged?.Invoke();
        }

        private static readonly Collider2D[] WakeBuf = new Collider2D[48];

        public void WakeAround(Vector2 pos, float radius) => WakeAround(pos, radius, Cause.None);

        /// <summary>
        /// Wakes what was resting near <paramref name="pos"/>. Loose pieces at or above it were held up
        /// by what just went, so they carry the shot's credit: knock out a wedge and the column that
        /// falls is the player's doing.
        /// </summary>
        public void WakeAround(Vector2 pos, float radius, Cause credit)
        {
            int n = Physics2D.OverlapCircle(pos, radius, new ContactFilter2D { useLayerMask = true, layerMask = Layers.PieceMask | Layers.RagdollMask, useTriggers = false }, WakeBuf);
            for (int i = 0; i < n; i++)
            {
                var rb = WakeBuf[i] != null ? WakeBuf[i].attachedRigidbody : null;
                if (rb == null || rb.bodyType != RigidbodyType2D.Dynamic) continue;
                rb.simulated = true; rb.WakeUp();
                if (credit.IsPlayer && rb.position.y > pos.y - 0.2f) CreditLoad(rb, credit.Next());
            }
        }

        private static readonly Collider2D[] LoadBuf = new Collider2D[24];
        private readonly List<Collider2D> _loadCols = new List<Collider2D>();
        private readonly HashSet<Rigidbody2D> _loadSeen = new HashSet<Rigidbody2D>();
        private readonly Queue<Rigidbody2D> _loadQueue = new Queue<Rigidbody2D>();

        private Bounds BodyBounds(Rigidbody2D rb)
        {
            _loadCols.Clear();
            rb.GetAttachedColliders(_loadCols);
            var b = new Bounds(rb.position, Vector3.zero);
            for (int i = 0; i < _loadCols.Count; i++) if (!_loadCols[i].isTrigger) { if (i == 0) b = _loadCols[i].bounds; else b.Encapsulate(_loadCols[i].bounds); }
            return b;
        }

        /// <summary>
        /// Credits a released piece and the loose pieces stacked on it, up the load path. Found by
        /// bounds, not contacts: a stack that has slept since the level loaded reports none.
        /// </summary>
        /// <summary>Credits a released piece, what rests on it and what is hinged to it.</summary>
        /// <summary>Credits the cargo and passengers of a vehicle the player set going (or stopped dead).</summary>
        public void CreditRiders(Piece vehicle, Cause c)
        {
            if (!c.IsPlayer || vehicle == null) return;
            var next = c.Next();
            foreach (var q in pieces) if (q != null && q != vehicle && !q.destroyed && q.def.on == vehicle.def.id) q.NoteCause(next);
            foreach (var a in actors) if (a != null && a.Alive && ((vehicle.rb != null && a.Ground == vehicle.rb) || a.def.on == vehicle.def.id)) a.Credit(next);
        }

        public void CreditLoad(Piece p, Cause c) { if (c.IsPlayer && p != null && p.rb != null && p.rb.bodyType == RigidbodyType2D.Dynamic) CreditLoad(p.rb, c); }

        private void CreditLoad(Rigidbody2D root, Cause c)
        {
            _loadSeen.Clear(); _loadQueue.Clear();
            _loadSeen.Add(root); _loadQueue.Enqueue(root);
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = Layers.PieceMask, useTriggers = false };
            while (_loadQueue.Count > 0 && _loadSeen.Count < 24)
            {
                var rb = _loadQueue.Dequeue();
                var piece = rb.GetComponent<Piece>();
                if (piece != null && !piece.destroyed)
                {
                    piece.NoteCause(c);
                    // A bridge or a trapdoor falls as one: follow the hinges.
                    foreach (var h in def.hinges)
                    {
                        string other = h.pieceA == piece.def.id ? h.pieceB : h.pieceB == piece.def.id ? h.pieceA : null;
                        var op = FindPiece(other);
                        if (op != null && !op.destroyed && op.rb != null && op.rb.bodyType == RigidbodyType2D.Dynamic && _loadSeen.Add(op.rb)) _loadQueue.Enqueue(op.rb);
                    }
                }
                var bb = BodyBounds(rb);
                Vector2 pad = new Vector2(0.12f, 0.12f);
                int n = Physics2D.OverlapArea((Vector2)bb.min - pad, (Vector2)bb.max + pad, filter, LoadBuf);
                for (int i = 0; i < n; i++)
                {
                    var o = LoadBuf[i] != null ? LoadBuf[i].attachedRigidbody : null;
                    if (o == null || o.bodyType != RigidbodyType2D.Dynamic || _loadSeen.Contains(o) || o.GetComponent<Piece>() == null) continue;
                    if (BodyBounds(o).min.y < bb.min.y + 0.1f) continue;   // alongside or below: not its load
                    _loadSeen.Add(o); _loadQueue.Enqueue(o);
                }
            }
        }

        // ------------------------------------------------------------------ ropes and fire helpers
        public void CutRopesNear(Vector2 pos, float radius, Cause cause)
        {
            foreach (var r in ropes) if (!r.cut && r.DistanceTo(pos) <= radius) r.Cut(cause, pos);
        }

        public void BurnRopes(Piece p, Cause cause)
        {
            foreach (var r in ropes) if (!r.cut && r.Attaches(p)) r.Scorch(0.5f, cause);
        }

        public void QuenchFires(Vector2 pos, float radius)
        {
            foreach (var p in pieces) if (p.burning && Vector2.Distance(p.Position, pos) <= radius) p.Extinguish();
        }

        /// <summary>A temporary patch of burning oil.</summary>
        public void SpawnFirePool(Vector2 pos, float width, float seconds, Cause cause)
        {
            var d = new ZoneDef { id = "~fire" + zones.Count, kind = ZoneKind.Fire, pos = new V2(pos.x, pos.y + 0.6f), size = new V2(width, 1.2f), active = true };
            var z = Zone.Create(d, this, _dynamicRoot);
            zones.Add(z);
            NoteZoneCause(z, cause);
            NoteActivity(seconds);
            Game.Audio.PlayAt(Sfx.Ignite, pos, 1f, 0.8f);
            Destroy(z.gameObject, seconds);
            Runner.After(seconds, () => zones.Remove(z), false);
        }

        // ------------------------------------------------------------------ arrow environment
        public ZoneSample SampleZones(Vector2 p)
        {
            var s = new ZoneSample { gravityScale = rules.gravityScale, dragScale = 1f, wind = def.wind.V() + rules.extraWind };
            for (int i = 0; i < zones.Count; i++) if (zones[i] != null) zones[i].Sample(p, ref s);
            return s;
        }

        /// <summary>The first active laser or barrier the segment passes through, if any.</summary>
        public Zone BeamCrossed(Vector2 a, Vector2 b)
        {
            for (int i = 0; i < zones.Count; i++)
            {
                var z = zones[i];
                if (z == null || !z.active) continue;
                if ((z.def.kind == ZoneKind.Laser || z.def.kind == ZoneKind.Barrier || z.def.kind == ZoneKind.Portal) && z.Crosses(a, b)) return z;
            }
            return null;
        }

        // ------------------------------------------------------------------ frame update
        private void Update()
        {
            if (!Ready) return;
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                if (Time.time < _pending[i].at) continue;
                var p = _pending[i];
                _pending.RemoveAt(i);
                Execute(p.action, p.cause);
            }
            if (AnythingHappening()) _calmSince = Time.time;
            UpdateStreaming();
        }

        /// <summary>Stops everything and removes the level from the scene.</summary>
        public void Teardown()
        {
            Ready = false;
            _pending.Clear();
            Game.Fx.Clear();
            Destroy(gameObject);
        }
    }
}
