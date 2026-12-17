using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    /// <summary>A damaging event delivered to something in the world.</summary>
    public struct Hit
    {
        public float amount;
        public DamageKind kind;
        public Cause cause;
        public Vector2 point;
        /// <summary>Direction the force travels in.</summary>
        public Vector2 dir;
        public float impulse;
        public ArrowType arrow;
        public BodyPart part;
    }

    public interface IDamageable
    {
        bool Alive { get; }
        Vector2 Position { get; }
        void Damage(Hit hit);
    }

    public interface IActuatable
    {
        void Actuate(Verb verb, Cause cause);
    }

    /// <summary>
    /// How hard two bodies met, for the collision callbacks that deal damage. Unity reports a
    /// contact after the solver has resolved it, so it cannot be judged from the bodies' velocities
    /// then. Collision2D.relativeVelocity is the closing velocity for most contacts, but between two
    /// continuous bodies it can come back already resolved too: a 7 m/s chandelier landing on a keg
    /// or a fallen body reads under 1 m/s. What each body carried into the step is always the blow,
    /// so this takes whichever of the two is harder. The headless playtest reads Box2D's
    /// BeginContact, before the solver, so both agree.
    /// </summary>
    public static class Strike
    {
        /// <summary>Velocity a body carried into the physics step just taken.</summary>
        public static Vector2 Carried(Rigidbody2D rb)
        {
            if (rb == null) return Vector2.zero;
            if (rb.TryGetComponent<Piece>(out var p)) return p.StrikeVelocity;
            if (rb.TryGetComponent<RagdollRelay>(out var r)) return r.StepVelocity;
            return rb.linearVelocity;
        }

        /// <summary>The other body's velocity relative to this one as they met (theirs minus ours).</summary>
        public static Vector2 Relative(Collision2D c)
        {
            // In a callback c.rigidbody is the other body and c.otherRigidbody is this one.
            Vector2 carried = Carried(c.rigidbody) - Carried(c.otherRigidbody);
            return carried.sqrMagnitude > c.relativeVelocity.sqrMagnitude ? carried : c.relativeVelocity;
        }

        /// <summary>Closing speed along the contact normal: sliding past is not an impact.</summary>
        public static float NormalSpeed(Collision2D c)
        {
            if (c.contactCount == 0) return Relative(c).magnitude;
            Vector2 n = c.GetContact(0).normal;
            Vector2 carried = Carried(c.rigidbody) - Carried(c.otherRigidbody);
            return Mathf.Max(Mathf.Abs(Vector2.Dot(c.relativeVelocity, n)), Mathf.Abs(Vector2.Dot(carried, n)));
        }
    }

    /// <summary>
    /// A physical prop: crate, chandelier, powder keg, train carriage. Handles its own hit points,
    /// burning, detonation, breaking, crush hand-offs and the "why did this happen" bookkeeping
    /// that turns a falling object into a scored chain reaction.
    /// </summary>
    public sealed class Piece : MonoBehaviour, IDamageable, IActuatable
    {
        private static readonly Dictionary<Mat, PhysicsMaterial2D> PhysMats = new Dictionary<Mat, PhysicsMaterial2D>();
        private static readonly Collider2D[] Overlap = new Collider2D[24];

        public PieceDef def;
        public Level level;
        public Rigidbody2D rb;
        public Collider2D col;
        public SpriteRenderer sr;
        public Mover mover;
        public float hp;
        public float maxHp;
        public bool destroyed;
        public bool burning;
        public bool frozen;

        private Cause _cause;
        private float _causeTime = -99f;
        private float _burnTime, _spreadTimer, _fuse = -1f;
        private Cause _fuseCause;
        private bool _dropped;
        private float _lastThud;
        private GameObject _flame, _glow;
        private Color _baseColour = Color.white;
        private float _frozenUntil;
        private Vector2 _stepVelocity;
        private readonly List<Actor> _occupants = new List<Actor>();

        public bool Alive => !destroyed;
        public Vector2 Position => transform.position;
        public bool Has(PieceFlags f) => def.Has(f);
        public float Extent => def.shape == Shape.Circle ? def.radius : Mathf.Max(def.size.x, def.size.y) * 0.5f;
        public float Mass => rb != null && rb.bodyType == RigidbodyType2D.Dynamic ? rb.mass : Area * Density;
        private float Area => def.shape == Shape.Circle ? Mathf.PI * def.radius * def.radius : def.size.x * def.size.y;
        private float Density => def.density > 0f ? def.density : Impact.Density(def.mat);

        /// <summary>The player-attributable reason this piece last did anything, if recent enough to matter.</summary>
        public Cause CurrentCause => Time.time - _causeTime < CauseWindow.For(Loose) ? _cause : Cause.None;
        private bool Loose => rb != null && rb.bodyType == RigidbodyType2D.Dynamic;
        /// <summary>Precarious and still where the level put it.</summary>
        public bool Hanging => Has(PieceFlags.Precarious) && !_dropped;

        public void NoteCause(Cause c)
        {
            if (!c.IsPlayer) return;
            _cause = Time.time - _causeTime < CauseWindow.For(Loose) ? Cause.Prefer(_cause, c) : c;
            _causeTime = Time.time;
        }

        /// <summary>
        /// The velocity this piece strikes with: a vehicle's own, otherwise what it carried into the
        /// physics step. Read in a collision callback, rb.linearVelocity is already the rebound,
        /// because the solver has stopped the piece against what it hit. A chandelier landing on a
        /// guard reads as resting on their head. See <see cref="Strike"/>.
        /// </summary>
        public Vector2 StrikeVelocity => mover != null ? mover.Velocity : Loose ? _stepVelocity : rb != null ? rb.linearVelocity : Vector2.zero;

        // Runs before each physics step.
        private void FixedUpdate()
        {
            if (rb != null) _stepVelocity = rb.linearVelocity;
        }

        // ------------------------------------------------------------------ construction
        public static Piece Create(PieceDef d, Level level, Transform parent)
        {
            var go = new GameObject(string.IsNullOrEmpty(d.skin) ? "piece:" + d.mat : "piece:" + d.skin);
            go.transform.SetParent(parent, false);
            go.transform.position = d.pos.V3();
            go.transform.rotation = U.Rot(d.rot);
            go.layer = Layers.Piece;
            var p = go.AddComponent<Piece>();
            p.def = d;
            p.level = level;
            p.hp = p.maxHp = d.hp;

            // Visual.
            p.sr = go.AddComponent<SpriteRenderer>();
            p.sr.sortingOrder = d.layer < 0 ? Sort.PieceBack : d.layer > 0 ? Sort.PieceFront : Sort.Piece;
            if (!string.IsNullOrEmpty(d.skin))
            {
                p.sr.sprite = SpriteBank.Prop(d.skin);
            }
            else
            {
                // Plain material shape: the material tile, drawn tiled to the piece's size.
                var tex = SpriteBank.Tex("Tiles/" + d.mat.ToString().ToLowerInvariant(), 256, 256, true);
                p.sr.sprite = SpriteBank.Get("Tiles/" + d.mat.ToString().ToLowerInvariant(), 0.5f, 0.5f, SpriteBank.PPU, 256, 256);
                p.sr.drawMode = SpriteDrawMode.Tiled;
                p.sr.size = d.shape == Shape.Circle ? new Vector2(d.radius * 2f, d.radius * 2f) : d.size.V();
                if (tex == null) p.sr.color = U.MatColour(d.mat);
                level.AddOutline(go.transform, Geometry.Outline(new PieceDef { shape = d.shape, size = d.size, radius = d.radius, pts = d.pts }), p.sr.sortingOrder + 1);
            }
            if (d.mat == Mat.Glass && string.IsNullOrEmpty(d.skin)) p.sr.color = new Color(1f, 1f, 1f, 0.7f);
            p._baseColour = p.sr.color;

            // Collider.
            if (d.shape == Shape.Circle)
            {
                var c = go.AddComponent<CircleCollider2D>();
                c.radius = d.radius;
                p.col = c;
            }
            else if (d.shape == Shape.Poly && d.pts != null && d.pts.Length >= 3)
            {
                var c = go.AddComponent<PolygonCollider2D>();
                var pts = new Vector2[d.pts.Length];
                for (int i = 0; i < pts.Length; i++) pts[i] = d.pts[i].V();
                c.points = pts;
                p.col = c;
            }
            else
            {
                var c = go.AddComponent<BoxCollider2D>();
                c.size = new Vector2(Mathf.Max(0.05f, d.size.x - 0.02f), Mathf.Max(0.05f, d.size.y - 0.02f));
                p.col = c;
            }
            p.col.sharedMaterial = PhysMat(d.mat);
            if (d.Has(PieceFlags.Ghost)) p.col.isTrigger = true;

            // Body.
            bool needsBody = d.body != BodyKind.Static || d.Has(PieceFlags.Precarious);
            if (needsBody)
            {
                p.rb = go.AddComponent<Rigidbody2D>();
                p.rb.bodyType = d.body == BodyKind.Dynamic ? RigidbodyType2D.Dynamic : d.body == BodyKind.Kinematic ? RigidbodyType2D.Kinematic : RigidbodyType2D.Static;
                p.rb.useAutoMass = true;
                p.col.density = p.Density;
                p.rb.collisionDetectionMode = d.Has(PieceFlags.Heavy) || d.shape == Shape.Circle ? CollisionDetectionMode2D.Continuous : CollisionDetectionMode2D.Discrete;
                p.rb.interpolation = RigidbodyInterpolation2D.Interpolate;
                p.rb.linearDamping = 0.02f;
                p.rb.angularDamping = 0.25f;
                p.rb.sleepMode = RigidbodySleepMode2D.StartAsleep;
                if (d.body == BodyKind.Kinematic) p.rb.useFullKinematicContacts = true;
            }

            if (d.Has(PieceFlags.Igniter)) p.AddFlame(true);
            if (d.Has(PieceFlags.Electrified)) p._glow = level.AddGlow(go.transform, Vector2.zero, p.Extent * 2.4f, new Color(0.5f, 0.9f, 1f, 0.35f));
            if (d.Has(PieceFlags.Explosive)) level.AddGlow(go.transform, Vector2.zero, p.Extent * 1.8f, new Color(1f, 0.35f, 0.15f, 0.16f));
            return p;
        }

        private static PhysicsMaterial2D PhysMat(Mat m)
        {
            if (PhysMats.TryGetValue(m, out var pm) && pm != null) return pm;
            pm = new PhysicsMaterial2D("mat:" + m);
            switch (m)
            {
                case Mat.Ice: pm.friction = 0.06f; pm.bounciness = 0.1f; break;
                case Mat.Metal: pm.friction = 0.45f; pm.bounciness = 0.12f; break;
                case Mat.Stone: pm.friction = 0.7f; pm.bounciness = 0.05f; break;
                case Mat.Cloth: pm.friction = 0.9f; pm.bounciness = 0f; break;
                case Mat.Glass: pm.friction = 0.3f; pm.bounciness = 0.1f; break;
                default: pm.friction = 0.62f; pm.bounciness = 0.08f; break;
            }
            PhysMats[m] = pm;
            return pm;
        }

        public void AddOccupant(Actor a) => _occupants.Add(a);

        // ------------------------------------------------------------------ damage
        public void Damage(Hit hit)
        {
            if (destroyed) return;
            NoteCause(hit.cause);
            Wake();

            // A hit that knocks a precarious piece loose drops it from where it hangs, as in the playtest sim: its
            // force went into breaking it free. Thrown along with the blast that freed it, a stalactite landed nine
            // metres past the shaman standing under it.
            bool loosened = Hanging && (hit.kind == DamageKind.Arrow || hit.kind == DamageKind.Blast || hit.kind == DamageKind.Crush);
            if (loosened) Drop(hit.cause);

            if (hit.kind == DamageKind.Frost) { Freeze(6f); if (Has(PieceFlags.Explosive)) return; }

            if (Has(PieceFlags.Explosive))
            {
                bool sets = hit.kind == DamageKind.Arrow || hit.kind == DamageKind.Blast || hit.kind == DamageKind.Fire || hit.kind == DamageKind.Shock || (hit.kind == DamageKind.Crush && hit.amount > 12f);
                if (sets && !frozen) { LightFuse(hit.cause, hit.kind == DamageKind.Blast ? Random.Range(0.08f, 0.22f) : 0.05f); return; }
            }

            if ((hit.kind == DamageKind.Fire || hit.arrow == ArrowType.Fire) && Has(PieceFlags.Flammable)) Ignite(hit.cause);

            if (Has(PieceFlags.Fragile) && hit.amount > 0.5f && hit.kind != DamageKind.Fire) { Break(hit.cause, hit.dir); return; }

            if (!loosened && rb != null && rb.bodyType == RigidbodyType2D.Dynamic && hit.impulse > 0f)
                rb.AddForceAtPosition(hit.dir.normalized * hit.impulse, hit.point, ForceMode2D.Impulse);

            if (maxHp <= 0f) return;
            hp -= hit.amount * Resistance(hit.kind);
            if (hp <= 0f) Break(hit.cause, hit.dir);
            else if (hit.amount > 2f) Flicker();
        }

        private float Resistance(DamageKind k)
        {
            switch (def.mat)
            {
                case Mat.Stone: return k == DamageKind.Arrow ? 0.25f : k == DamageKind.Fire ? 0f : 1f;
                case Mat.Metal: return k == DamageKind.Arrow ? 0.2f : k == DamageKind.Fire ? 0f : 0.8f;
                case Mat.Wood: return k == DamageKind.Fire ? 1.4f : 1f;
                case Mat.Ice: return k == DamageKind.Fire ? 2.5f : 1f;
                default: return 1f;
            }
        }

        private void Flicker()
        {
            if (sr == null) return;
            sr.color = Color.Lerp(_baseColour, Color.white, 0.6f);
            Invoke(nameof(RestoreColour), 0.06f);
        }

        private void RestoreColour()
        {
            if (sr != null) sr.color = frozen ? new Color(0.65f, 0.88f, 1f, _baseColour.a) : burning ? Color.Lerp(_baseColour, new Color(0.25f, 0.2f, 0.18f), Mathf.Clamp01(_burnTime / 5f)) : _baseColour;
        }

        public void Wake()
        {
            if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic) { rb.simulated = true; rb.WakeUp(); }
        }

        /// <summary>Precarious pieces let go and fall.</summary>
        public void Drop(Cause cause)
        {
            if (_dropped || rb == null) return;
            _dropped = true;
            NoteCause(cause.IsPlayer ? cause.Next() : cause);
            rb.bodyType = RigidbodyType2D.Dynamic;
            // A static or kinematic body ignores the density Create gave its collider: set it again now that it can
            // fall, or a large stone boulder drops at the weight of water and only bruises whoever it rolls into.
            rb.useAutoMass = true;
            if (col != null) col.density = Density;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.WakeUp();
            Game.Fx.Play(FxType.Dust, transform.position + Vector3.up * def.size.y * 0.5f, 1.2f);
            Game.Audio.PlayAt(Sfx.Crumble, transform.position, 0.5f, 1.3f);
        }

        // ------------------------------------------------------------------ fire
        private void AddFlame(bool permanent)
        {
            if (_flame != null) return;
            float w = Mathf.Max(0.5f, def.shape == Shape.Circle ? def.radius * 1.6f : def.size.x * 0.9f);
            // Built-in flames (torches, braziers, candles) are small and steady; only things that catch fire blaze across their width.
            if (permanent) w = Mathf.Min(w, 0.7f);
            Vector2 top = new Vector2(0f, (def.shape == Shape.Circle ? def.radius : def.size.y * 0.5f) * (permanent ? 0.7f : 0.5f));
            _flame = Flame.Attach(transform, top, Mathf.Clamp(w, 0.5f, 2.4f), level);
        }

        public void Ignite(Cause cause)
        {
            if (destroyed || burning || frozen || !Has(PieceFlags.Flammable)) return;
            burning = true;
            _burnTime = 0f;
            _spreadTimer = 0.6f;
            NoteCause(cause);
            AddFlame(false);
            Game.Audio.PlayAt(Sfx.Ignite, transform.position, 0.7f);
            Game.Fx.Play(FxType.FireBurst, transform.position, 0.8f);
            level.NoteActivity(3f);
            if (Has(PieceFlags.Explosive)) LightFuse(cause, Random.Range(0.6f, 1.2f));
        }

        public void Extinguish()
        {
            if (!burning) return;
            burning = false;
            if (_flame != null && !Has(PieceFlags.Igniter)) { Destroy(_flame); _flame = null; }
            Game.Fx.Play(FxType.Smoke, transform.position, 1f, default, new Color(0.9f, 0.9f, 0.9f));
            RestoreColour();
        }

        /// <summary>Frost: puts fires out, stops movers, makes the piece brittle for a while.</summary>
        public void Freeze(float seconds)
        {
            Extinguish();
            frozen = true;
            _frozenUntil = Time.time + seconds;
            _fuse = -1f;
            if (mover != null) mover.Pause(seconds);
            if (maxHp > 0f) hp = Mathf.Min(hp, maxHp * 0.5f);
            Game.Fx.Play(FxType.FrostBurst, transform.position, Mathf.Clamp(Extent, 0.6f, 2f));
            RestoreColour();
        }

        private void LightFuse(Cause cause, float seconds)
        {
            if (_fuse >= 0f && _fuse <= seconds) return;
            _fuse = seconds;
            _fuseCause = cause;
            level.NoteActivity(seconds + 2f);
        }

        private void Update()
        {
            if (destroyed) return;
            float dt = Time.deltaTime;

            if (frozen && Time.time > _frozenUntil) { frozen = false; RestoreColour(); }

            if (_fuse >= 0f)
            {
                _fuse -= dt;
                if (Random.value < dt * 30f) Game.Fx.Play(FxType.Sparks, transform.position + Vector3.up * def.size.y * 0.5f, 0.3f, Vector2.up, new Color(1f, 0.85f, 0.4f));
                if (_fuse <= 0f) { Detonate(_fuseCause); return; }
            }

            if (burning)
            {
                _burnTime += dt;
                level.NoteActivity(1.5f);
                if (maxHp > 0f)
                {
                    hp -= 6f * dt * (def.mat == Mat.Cloth ? 2f : 1f);
                    if (sr != null) sr.color = Color.Lerp(_baseColour, new Color(0.25f, 0.2f, 0.18f, _baseColour.a), Mathf.Clamp01(_burnTime / 5f));
                    if (hp <= 0f) { Break(CurrentCause, Vector2.up); return; }
                }
                else if (_burnTime > 9f) Extinguish();

                _spreadTimer -= dt;
                if (_spreadTimer <= 0f)
                {
                    _spreadTimer = 0.5f;
                    SpreadFire();
                }
            }
            else if (Has(PieceFlags.Igniter) && (rb == null || rb.bodyType != RigidbodyType2D.Dynamic || Upset()))
            {
                // Open flames light flammables resting against them. A loose flame (brazier, lamp,
                // cauldron) stands safely where it was put until something knocks it over or moves it.
                _spreadTimer -= dt;
                if (_spreadTimer <= 0f) { _spreadTimer = 0.4f; SpreadFire(0.35f); }
            }
        }

        private bool _upset;

        /// <summary>True once this piece has been tipped past 30 degrees or shifted 0.4 m from where it was placed.</summary>
        private bool Upset()
        {
            if (!_upset && (Vector2.Distance(transform.position, def.pos.V()) > 0.4f || Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.z, def.rot)) > 30f)) _upset = true;
            return _upset;
        }

        private void SpreadFire(float reach = 1.2f)
        {
            Cause next = CurrentCause.IsPlayer ? CurrentCause.Next() : CurrentCause;
            int n = Physics2D.OverlapCircle(transform.position, Extent + reach, new ContactFilter2D { useLayerMask = true, layerMask = Layers.BodyMask, useTriggers = true }, Overlap);
            for (int i = 0; i < n; i++)
            {
                var c = Overlap[i];
                if (c == null || c == col) continue;
                var other = c.GetComponentInParent<Piece>();
                if (other != null && other != this)
                {
                    if (other.Has(PieceFlags.Flammable) && !other.burning && _burnTime > 0.8f || Has(PieceFlags.Igniter) && other.Has(PieceFlags.Flammable)) other.Ignite(next);
                    else if (other.Has(PieceFlags.Explosive) && burning && _burnTime > 0.5f) other.Damage(new Hit { amount = 5f, kind = DamageKind.Fire, cause = next, point = other.Position, dir = Vector2.up });
                    continue;
                }
                var actor = c.GetComponentInParent<Actor>();
                if (actor != null && burning) actor.Damage(new Hit { amount = 6f, kind = DamageKind.Fire, cause = next, point = actor.Position, dir = Vector2.up });
            }
            if (burning && _burnTime > 1.6f) level.BurnRopes(this, next);
        }

        // ------------------------------------------------------------------ detonation and breaking
        public void Detonate(Cause cause)
        {
            if (destroyed) return;
            Cause c = Cause.Prefer(cause, CurrentCause);
            Vector2 pos = transform.position;
            float radius = def.blastRadius > 0f ? def.blastRadius : 4f;
            bool electric = Has(PieceFlags.Electrified);
            bool fire = Has(PieceFlags.Igniter) || def.skin == "oil_amphora" || def.skin == "oil_jar" || def.skin == "whiskey_barrel" || def.skin == "cauldron";
            Vanish(c, false);
            Explosion.Do(level, pos, radius, c, electric ? DamageKind.Shock : DamageKind.Blast, 1f, fire);
        }

        public void Break(Cause cause, Vector2 dir)
        {
            if (destroyed) return;
            if (Has(PieceFlags.Explosive) && !frozen) { Detonate(cause); return; }
            Cause c = Cause.Prefer(cause, CurrentCause);
            Vector2 pos = transform.position;
            // Broken by nobody in particular, right after the player broke something close by: theirs.
            if (!c.IsPlayer) c = level.aftershocks.Near(pos.C(), Time.time);
            Vanish(c, true);

            if (Has(PieceFlags.Cryo)) Explosion.Frost(level, pos, def.blastRadius > 0f ? def.blastRadius : 4f, c);
            if (Has(PieceFlags.Electrified)) Explosion.Shock(level, pos, 3.2f, c);
            if (Has(PieceFlags.Igniter) && !Has(PieceFlags.Ghost)) level.SpawnFirePool(pos + Vector2.down * def.size.y * 0.4f, Mathf.Max(2.4f, def.size.x * 1.6f), 5f, c);
        }

        private void Vanish(Cause cause, bool debris)
        {
            NoteCause(cause);
            destroyed = true;
            burning = false;
            _fuse = -1f;
            Vector2 pos = transform.position;
            Vector2 vel = rb != null ? rb.linearVelocity : Vector2.zero;

            Sfx sound;
            switch (def.mat)
            {
                case Mat.Glass: case Mat.Crystal: sound = Sfx.GlassShatter; break;
                case Mat.Stone: case Mat.Bone: sound = Sfx.StoneBreak; break;
                case Mat.Metal: sound = Sfx.MetalBreak; break;
                case Mat.Ice: sound = Sfx.IceBreak; break;
                default: sound = Sfx.WoodBreak; break;
            }
            Game.Audio.PlayAt(sound, pos, Mathf.Clamp01(0.5f + Area * 0.2f));
            Game.Fx.Play(FxType.Shatter, pos, Mathf.Clamp(Area, 0.6f, 3f), default, DebrisColour(), def.mat);
            if (debris) level.SpawnDebris(this, vel);

            // Free anyone caged inside, unharmed.
            if (_occupants.Count > 0)
            {
                foreach (var a in _occupants) if (a != null) a.ReleaseFromCage(pos);
                _occupants.Clear();
            }
            level.OnPieceDestroyed(this, cause);
            gameObject.SetActive(false);
        }

        public Color DebrisColour()
        {
            Color c = U.MatColour(def.mat);
            c.a = 1f;
            return burning ? Color.Lerp(c, Color.black, 0.5f) : c;
        }

        // ------------------------------------------------------------------ collisions
        private void OnCollisionEnter2D(Collision2D c)
        {
            if (destroyed) return;
            // Closing speed along the contact normal: sliding along something (a crate on a moving
            // flatcar, a barrel on a slope) is not an impact.
            float speed = Strike.NormalSpeed(c);
            if (speed < 1.2f) return;

            var other = c.collider.GetComponentInParent<Piece>();
            Vector2 point = c.contactCount > 0 ? c.GetContact(0).point : (Vector2)transform.position;
            // Two kinematic bodies (vehicles on rails, riders, lifts) pass through each other: no impact.
            var body = rb != null ? rb : GetComponentInParent<Rigidbody2D>();
            if (body != null && body.bodyType == RigidbodyType2D.Kinematic && c.rigidbody != null && c.rigidbody.bodyType == RigidbodyType2D.Kinematic) return;

            // Hand the cause along: whatever was set in motion by the player passes that on to what it hits.
            if (other != null && other != this)
            {
                Cause oc = other.CurrentCause;
                if (oc.IsPlayer && speed > 2f)
                {
                    // Freshly set going: so is everything stacked on it.
                    bool fresh = !CurrentCause.IsPlayer;
                    NoteCause(oc);
                    if (fresh) level.CreditLoad(this, oc);
                }
            }
            else if (other == null && speed > 2f)
            {
                // A body flung by the player's shot carries it too.
                var relay = c.collider.GetComponent<RagdollRelay>();
                if (relay != null && relay.actor != null && relay.actor.LastCause.IsPlayer)
                {
                    bool fresh = !CurrentCause.IsPlayer;
                    var rc = relay.actor.LastCause.Next();
                    NoteCause(rc);
                    if (fresh) level.CreditLoad(this, rc);
                }
            }

            if (Has(PieceFlags.Precarious) && !_dropped && speed > 2f) Drop(other != null ? other.CurrentCause : Cause.None);

            // The ground, and a body nothing can shove (a character on their feet is kinematic, with
            // Unity's placeholder mass of 1), stop a piece dead: a weakened scaffold that drops onto a
            // guard breaks on him.
            float otherMass = other != null ? other.Mass : (c.rigidbody != null && c.rigidbody.bodyType == RigidbodyType2D.Dynamic ? c.rigidbody.mass : 50f);
            float knock = Impact.CrushDamage(speed, Mathf.Min(otherMass, Mass + 6f), other != null && other.Has(PieceFlags.Heavy));
            if (knock > 0f)
            {
                Cause cause = CurrentCause;
                if (other != null && other.CurrentCause.IsPlayer) cause = Cause.Prefer(cause, other.CurrentCause.Next());
                if (Has(PieceFlags.Fragile) && speed > 3f) { Break(cause, c.relativeVelocity); return; }
                if (Has(PieceFlags.Cage) && speed > 6.5f) { Break(cause, c.relativeVelocity); return; }
                if (Has(PieceFlags.Explosive) && knock > 14f) { LightFuse(cause, 0.05f); return; }
                if (maxHp > 0f && knock > 4f)
                {
                    hp -= knock * 0.5f;
                    if (hp <= 0f) { Break(cause, c.relativeVelocity); return; }
                }
            }

            // Landing sounds and dust, rate limited per piece.
            if (speed > 3f && Time.time - _lastThud > 0.25f)
            {
                _lastThud = Time.time;
                float vol = Mathf.Clamp01((speed - 2f) / 12f) * Mathf.Clamp(Mass / 6f, 0.3f, 1f);
                Sfx s = def.skin == "bell" ? Sfx.Bell : def.mat == Mat.Metal ? Sfx.Clang : Has(PieceFlags.Heavy) || Mass > 4f ? Sfx.Thud : def.mat == Mat.Wood ? Sfx.ImpactWood : Sfx.ImpactStone;
                Game.Audio.PlayAt(s, point, vol);
                if (vol > 0.25f) Game.Fx.Play(FxType.Dust, point, Mathf.Clamp(vol * 2f, 0.5f, 2f));
                if (vol > 0.6f && Mass > 8f) { Game.Cam.Shake(Mathf.Clamp01(vol) * 0.5f, point); Haptics.Play(Haptic.Medium); }
                level.NoteNoise(point, 6f + vol * 6f);
            }
        }

        // ------------------------------------------------------------------ wiring
        public void Actuate(Verb verb, Cause cause)
        {
            if (destroyed) return;
            switch (verb)
            {
                case Verb.Break: Break(cause, Vector2.down); break;
                case Verb.Release:
                    if (Has(PieceFlags.Cage) && _occupants.Count > 0)
                    {
                        foreach (var a in _occupants) if (a != null) a.ReleaseFromCage(transform.position);
                        _occupants.Clear();
                        Game.Audio.PlayAt(Sfx.MetalBreak, transform.position, 0.5f, 1.4f);
                    }
                    else if (Has(PieceFlags.Precarious)) Drop(cause);
                    else level.ReleasePiece(this, cause);
                    break;
                case Verb.Detonate: if (Has(PieceFlags.Explosive)) LightFuse(cause, 0.05f); else Break(cause, Vector2.up); break;
                case Verb.Ignite: Ignite(cause); break;
                case Verb.Start: if (mover != null) mover.running = true; break;
                case Verb.Stop: if (mover != null) mover.running = false; break;
                case Verb.Toggle: case Verb.Enable: case Verb.Disable:
                    if (mover != null) mover.running = verb == Verb.Toggle ? !mover.running : verb == Verb.Enable;
                    break;
            }
            NoteCause(cause);
            // Whoever sets a vehicle going answers for what it carries off: riders thrown, cargo spilled.
            if (mover != null && verb != Verb.Stop) level.CreditRiders(this, cause);
        }
    }

    /// <summary>A small animated flame with a glow, attached to torches and anything alight.</summary>
    public sealed class Flame : MonoBehaviour
    {
        private SpriteRenderer _sr;
        private Sprite[] _frames;
        private float _t, _ember;
        private float _phase;

        public static GameObject Attach(Transform parent, Vector2 localPos, float width, Level level)
        {
            var go = parent.Child("flame");
            go.transform.localPosition = localPos;
            var f = go.AddComponent<Flame>();
            f._sr = go.AddComponent<SpriteRenderer>();
            f._sr.sortingOrder = Sort.Fx - 5;
            f._frames = new Sprite[3];
            for (int i = 0; i < 3; i++) f._frames[i] = SpriteBank.Cell("Fx/flame", i * 64, 0, 64, 96, 32, 90, SpriteBank.PPU, 192, 96);
            f._sr.sprite = f._frames[0];
            float s = width / 0.64f;
            go.transform.localScale = new Vector3(s, s, 1f);
            f._phase = Random.value * 10f;
            if (level != null) level.AddGlow(go.transform, new Vector2(0f, 0.3f), 4.5f, new Color(1f, 0.6f, 0.2f, 0.4f));
            return go;
        }

        private void Update()
        {
            _t += Time.deltaTime * 11f;
            _sr.sprite = _frames[(int)(_t + _phase) % 3];
            _sr.flipX = ((int)((_t + _phase) / 3f) & 1) == 1;
            transform.rotation = Quaternion.identity; // flames point up however the prop tumbles
            _ember -= Time.deltaTime;
            if (_ember <= 0f)
            {
                _ember = Random.Range(0.25f, 0.6f);
                Game.Fx.Play(FxType.Embers, transform.position + Vector3.up * 0.3f, 1f, default, new Color(1f, 0.65f, 0.25f));
            }
        }
    }
}
