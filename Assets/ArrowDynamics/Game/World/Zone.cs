using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    /// <summary>What the air is doing to an arrow at a point: the sum of every active zone there.</summary>
    public struct ZoneSample
    {
        public float gravityScale;
        public float dragScale;
        public Vector2 wind;
        public bool water, lava, laser, fire, tar, electric, barrier;
        public Zone portal;
        public Zone blocker;
    }

    /// <summary>
    /// A rectangular region with rules: wind, water, lava, lasers, odd gravity, portals and so on.
    /// Bodies are affected through trigger callbacks; the arrow samples zones directly.
    /// </summary>
    public sealed class Zone : MonoBehaviour, IActuatable
    {
        public ZoneDef def;
        public Level level;
        public bool active;
        public Zone partner;

        private Rect _rect;
        private SpriteRenderer _body, _top, _glow;
        private float _clock, _fxTimer, _hum;
        private bool _switchedOn;
        private float _portalCooldown;

        public Rect Rect => _rect;
        public Vector2 Centre => _rect.center;

        public static Zone Create(ZoneDef d, Level level, Transform parent)
        {
            var go = parent.Child("zone:" + d.kind);
            go.transform.position = d.pos.V3();
            go.layer = Layers.Zone;
            var z = go.AddComponent<Zone>();
            z.def = d;
            z.level = level;
            z._rect = new Rect(d.pos.x - d.size.x * 0.5f, d.pos.y - d.size.y * 0.5f, d.size.x, d.size.y);
            z._switchedOn = d.active;
            z._clock = d.phase;

            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = d.size.V();
            // A kinematic body lets the zone report overlaps with other kinematic things (living actors).
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.useFullKinematicContacts = true;

            z.BuildVisual();
            z.Refresh();
            return z;
        }

        private SpriteRenderer Quad(string name, Color colour, int order, bool additive = false)
        {
            var sr = transform.Child(name).AddComponent<SpriteRenderer>();
            sr.sprite = SpriteBank.WhiteSprite;
            sr.transform.localScale = new Vector3(def.size.x, def.size.y, 1f);
            sr.color = colour;
            sr.sortingOrder = order;
            if (additive) sr.sharedMaterial = SpriteBank.AdditiveMaterial;
            return sr;
        }

        private SpriteRenderer Strip(string tex, Color colour, int order)
        {
            var sr = transform.Child("top").AddComponent<SpriteRenderer>();
            SpriteBank.Tex("Fx/" + tex, 256, 32, true);
            sr.sprite = SpriteBank.Get("Fx/" + tex, 0.5f, 0.5f, SpriteBank.PPU, 256, 32);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(def.size.x, 0.32f);
            sr.transform.localPosition = new Vector3(0f, def.size.y * 0.5f - 0.06f, 0f);
            sr.color = colour;
            sr.sortingOrder = order;
            return sr;
        }

        private void BuildVisual()
        {
            switch (def.kind)
            {
                case ZoneKind.Water:
                    _body = Quad("body", new Color(0.18f, 0.5f, 0.85f, 0.5f), Sort.ZoneFront);
                    _top = Strip("water_top", new Color(0.8f, 0.95f, 1f, 0.9f), Sort.ZoneFront + 1);
                    break;
                case ZoneKind.Lava:
                    _body = Quad("body", new Color(1f, 0.38f, 0.08f, 0.95f), Sort.ZoneFront);
                    _top = Strip("lava_top", new Color(1f, 0.85f, 0.4f, 1f), Sort.ZoneFront + 1);
                    _glow = level.AddGlow(transform, new Vector2(0f, def.size.y * 0.5f), Mathf.Max(def.size.x, 4f) * 1.3f, new Color(1f, 0.45f, 0.1f, 0.45f)).GetComponent<SpriteRenderer>();
                    break;
                case ZoneKind.Laser:
                    _body = Quad("body", new Color(1f, 0.15f, 0.3f, 0.85f), Sort.ZoneFront, true);
                    {
                        // The beam texture's bright core runs along its height: stand it along the zone's long axis.
                        _body.sprite = SpriteBank.Get("Fx/laser", 0.5f, 0.5f, SpriteBank.PPU, 32, 32);
                        bool vertical = def.size.y >= def.size.x;
                        float len = vertical ? def.size.y : def.size.x, thick = vertical ? def.size.x : def.size.y;
                        _body.transform.localRotation = vertical ? Quaternion.identity : U.Rot(90f);
                        _body.transform.localScale = new Vector3(thick * 2.2f / 0.32f, len / 0.32f, 1f);
                    }
                    _glow = Quad("halo", new Color(1f, 0.2f, 0.35f, 0.25f), Sort.ZoneFront - 1, true);
                    _glow.transform.localScale = new Vector3(def.size.x + 0.9f, def.size.y + 0.3f, 1f);
                    break;
                case ZoneKind.Barrier:
                    _body = Quad("body", new Color(0.3f, 0.9f, 1f, 0.35f), Sort.ZoneFront, true);
                    break;
                case ZoneKind.Electric:
                    _body = Quad("body", new Color(0.6f, 0.9f, 1f, 0.16f), Sort.ZoneFront, true);
                    break;
                case ZoneKind.Fire:
                    _body = Quad("body", new Color(1f, 0.5f, 0.1f, 0.18f), Sort.ZoneBack, true);
                    int flames = Mathf.Clamp(Mathf.RoundToInt(def.size.x / 1.1f), 1, 14);
                    for (int i = 0; i < flames; i++)
                    {
                        float x = flames == 1 ? 0f : Mathf.Lerp(-def.size.x * 0.5f + 0.4f, def.size.x * 0.5f - 0.4f, i / (float)(flames - 1));
                        Flame.Attach(transform, new Vector2(x, -def.size.y * 0.5f), 1.1f, i % 3 == 0 ? level : null);
                    }
                    break;
                case ZoneKind.Tar:
                    _body = Quad("body", new Color(0.07f, 0.05f, 0.04f, 0.94f), Sort.ZoneFront);
                    break;
                case ZoneKind.Gravity:
                    _body = Quad("body", def.strength < 0f ? new Color(0.9f, 0.5f, 1f, 0.12f) : new Color(0.45f, 1f, 0.75f, 0.1f), Sort.ZoneBack, true);
                    break;
                case ZoneKind.Wind:
                    _body = Quad("body", new Color(1f, 1f, 1f, 0.035f), Sort.ZoneBack);
                    break;
                case ZoneKind.Conveyor:
                    _body = Quad("body", new Color(0.25f, 0.27f, 0.3f, 0.9f), Sort.Piece - 2);
                    break;
                case ZoneKind.Portal:
                    _body = transform.Child("swirl").AddComponent<SpriteRenderer>();
                    _body.sprite = SpriteBank.Get("Fx/portal", 0.5f, 0.5f, SpriteBank.PPU, 256, 256);
                    float s = def.size.y / 2.56f;
                    _body.transform.localScale = new Vector3(s * 0.55f, s, 1f);
                    _body.color = new Color(0.75f, 0.6f, 1f, 0.95f);
                    _body.sortingOrder = Sort.ZoneFront;
                    level.AddGlow(transform, Vector2.zero, def.size.y * 1.6f, new Color(0.6f, 0.4f, 1f, 0.4f));
                    break;
            }
        }

        public bool Contains(Vector2 p) => _rect.Contains(p);

        /// <summary>Does the segment a→b pass through the zone? Thin zones need this; a fast arrow can step right over them.</summary>
        public bool Crosses(Vector2 a, Vector2 b)
        {
            if (_rect.Contains(a) || _rect.Contains(b)) return true;
            Vector2 d = b - a;
            float t0 = 0f, t1 = 1f;
            for (int axis = 0; axis < 2; axis++)
            {
                float o = axis == 0 ? a.x : a.y, dd = axis == 0 ? d.x : d.y;
                float lo = axis == 0 ? _rect.xMin : _rect.yMin, hi = axis == 0 ? _rect.xMax : _rect.yMax;
                if (Mathf.Abs(dd) < 1e-6f) { if (o < lo || o > hi) return false; continue; }
                float ta = (lo - o) / dd, tb = (hi - o) / dd;
                if (ta > tb) { float tmp = ta; ta = tb; tb = tmp; }
                t0 = Mathf.Max(t0, ta); t1 = Mathf.Min(t1, tb);
                if (t0 > t1) return false;
            }
            return true;
        }

        private void Refresh()
        {
            bool on = _switchedOn;
            if (on && def.onTime > 0f && def.offTime > 0f)
            {
                float cycle = def.onTime + def.offTime;
                float t = Mathf.Repeat(_clock, cycle);
                on = t < def.onTime;
            }
            if (on != active)
            {
                active = on;
                if (def.kind == ZoneKind.Laser && level != null && level.Ready && Game.Cam.IsVisible(_rect.center, 3f))
                    Game.Audio.PlayAt(Sfx.LaserHum, _rect.center, on ? 0.25f : 0.1f, on ? 1f : 0.7f);
            }
            float a = active ? 1f : (def.kind == ZoneKind.Laser || def.kind == ZoneKind.Barrier || def.kind == ZoneKind.Electric ? 0.06f : 0.25f);
            if (_body != null && def.kind != ZoneKind.Portal)
            {
                Color c = _body.color;
                float baseA = def.kind == ZoneKind.Laser ? 0.85f : def.kind == ZoneKind.Barrier ? 0.35f : def.kind == ZoneKind.Electric ? 0.16f : c.a;
                if (def.kind == ZoneKind.Laser || def.kind == ZoneKind.Barrier || def.kind == ZoneKind.Electric) _body.color = c.WithA(baseA * a);
                else _body.enabled = active || def.kind == ZoneKind.Water || def.kind == ZoneKind.Lava ? active : true;
            }
            if (_top != null) _top.enabled = active;
            if (_glow != null) _glow.enabled = active;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _clock += dt;
            if (_portalCooldown > 0f) _portalCooldown -= dt;
            Refresh();
            if (!active || !Game.Cam.IsVisible(_rect.center, Mathf.Max(_rect.width, _rect.height))) return;

            // Animated dressing.
            if (_top != null) _top.transform.localPosition = new Vector3(Mathf.Sin(_clock * 1.3f) * 0.12f, def.size.y * 0.5f - 0.06f + Mathf.Sin(_clock * 2.1f) * 0.03f, 0f);
            if (def.kind == ZoneKind.Portal && _body != null) _body.transform.Rotate(0f, 0f, 160f * dt);
            if (def.kind == ZoneKind.Laser && _body != null) _body.color = _body.color.WithA(0.7f + 0.15f * Mathf.Sin(_clock * 40f));

            _fxTimer -= dt;
            if (_fxTimer > 0f) return;
            Vector2 rnd = new Vector2(Random.Range(_rect.xMin, _rect.xMax), Random.Range(_rect.yMin, _rect.yMax));
            switch (def.kind)
            {
                case ZoneKind.Lava:
                    _fxTimer = 0.25f;
                    Game.Fx.Play(FxType.Embers, new Vector2(rnd.x, _rect.yMax), 1.4f, default, new Color(1f, 0.6f, 0.2f));
                    break;
                case ZoneKind.Wind:
                    _fxTimer = 0.12f;
                    Game.Fx.Play(FxType.Sparks, rnd, 0.12f, def.force.V(), new Color(1f, 1f, 1f, 0.35f));
                    break;
                case ZoneKind.Electric:
                    _fxTimer = 0.18f;
                    Game.Fx.Play(FxType.Zap, rnd, 1f, new Vector2(Random.Range(-1.2f, 1.2f), Random.Range(-1.2f, 1.2f)), new Color(0.7f, 0.95f, 1f, 0.9f));
                    break;
                case ZoneKind.Gravity:
                    _fxTimer = 0.3f;
                    Game.Fx.Play(FxType.Embers, rnd, 0.5f, default, def.strength < 0f ? new Color(0.9f, 0.6f, 1f) : new Color(0.6f, 1f, 0.85f));
                    break;
                case ZoneKind.Water:
                    _fxTimer = 1.2f;
                    break;
                default:
                    _fxTimer = 0.5f;
                    break;
            }
        }

        /// <summary>Adds this zone's influence on an arrow at a point.</summary>
        public void Sample(Vector2 p, ref ZoneSample s)
        {
            if (!active || !_rect.Contains(p)) return;
            switch (def.kind)
            {
                case ZoneKind.Wind: s.wind += def.force.V(); break;
                case ZoneKind.Water: s.water = true; s.dragScale = Mathf.Max(s.dragScale, 60f); s.wind += def.force.V() * 0.5f; s.gravityScale *= 0.35f; break;
                case ZoneKind.Lava: s.lava = true; break;
                case ZoneKind.Laser: s.laser = true; break;
                case ZoneKind.Fire: s.fire = true; break;
                case ZoneKind.Tar: s.tar = true; break;
                case ZoneKind.Electric: s.electric = true; break;
                case ZoneKind.Gravity: s.gravityScale *= def.strength; break;
                case ZoneKind.Barrier: s.barrier = true; s.blocker = this; break;
                case ZoneKind.Portal: if (partner != null && _portalCooldown <= 0f) s.portal = this; break;
            }
        }

        /// <summary>Marks both ends of a portal as used so the arrow is not bounced straight back.</summary>
        public void UsePortal()
        {
            _portalCooldown = 0.4f;
            if (partner != null) partner._portalCooldown = 0.4f;
            Game.Audio.PlayAt(Sfx.Portal, _rect.center, 0.9f);
            Game.Fx.Play(FxType.Ring, _rect.center, 2f, default, new Color(0.7f, 0.5f, 1f, 0.9f));
            if (partner != null) Game.Fx.Play(FxType.Ring, partner._rect.center, 2f, default, new Color(0.7f, 0.5f, 1f, 0.9f));
        }

        // ------------------------------------------------------------------ bodies
        private void OnTriggerStay2D(Collider2D other)
        {
            if (!active) return;
            var rb = other.attachedRigidbody;
            if (rb == null) return;
            float dt = Time.fixedDeltaTime;
            bool dynamic = rb.bodyType == RigidbodyType2D.Dynamic;

            var actor = other.GetComponentInParent<Actor>();
            // A knocked-down actor's bones live under the ragdoll root, not the actor: find it through the relay.
            if (actor == null) { var relay = other.GetComponent<RagdollRelay>(); if (relay != null) actor = relay.actor; }
            var piece = actor == null ? other.GetComponentInParent<Piece>() : null;
            // Zones act on loose props only, once their centre is inside, and leave a sleeping one where the level put it
            // (as in the playtest sim). A barge or a lift keeps its own course: the river put out a burning barge every
            // step. And a zone's own body is awake for its first second, so it would wake and push every prop resting
            // against its edge: a powder barrel at a trestle's foot, its lid touching the gulch wind, slid two metres away.
            if (piece != null && (!dynamic || !rb.IsAwake() || !_rect.Contains(rb.worldCenterOfMass))) return;
            // Every hitbox and every bone reports its own stay: hurt each actor once per physics step.
            bool hurt = false;
            if (actor != null && (!_touched.TryGetValue(actor, out float last) || last != Time.fixedTime)) { _touched[actor] = Time.fixedTime; hurt = true; }

            switch (def.kind)
            {
                case ZoneKind.Wind:
                    if (dynamic && rb.mass < 4f) rb.AddForce(def.force.V() * rb.mass * 0.6f);
                    break;

                case ZoneKind.Water:
                    if (piece != null && piece.burning) piece.Extinguish();
                    if (hurt)
                    {
                        actor.Extinguish();
                        if (actor.Alive && def.size.y >= 1.5f && actor.Position.y + 0.9f < _rect.yMax)
                            actor.Damage(new Hit { amount = 999f, kind = DamageKind.Drown, cause = actor.LastCause.IsPlayer ? actor.LastCause : level.ZoneCause(this), point = actor.Position, dir = Vector2.up });
                    }
                    if (dynamic)
                    {
                        float depth = Mathf.Clamp01((_rect.yMax - rb.worldCenterOfMass.y) / 1.2f);
                        float density = piece != null ? (piece.def.density > 0f ? piece.def.density : Impact.Density(piece.def.mat)) : 1.05f;
                        float lift = Mathf.Clamp(1.25f / Mathf.Max(0.3f, density), 0f, 1.6f);
                        rb.AddForce(Vector2.up * Balance.Gravity * rb.mass * lift * depth);
                        rb.AddForce(def.force.V() * rb.mass * 0.8f);
                        rb.linearVelocity *= 1f - Mathf.Clamp01(2.2f * dt);
                        rb.angularVelocity *= 1f - Mathf.Clamp01(2.5f * dt);
                        if (_hum <= 0f && Mathf.Abs(rb.linearVelocity.y) > 3f && rb.worldCenterOfMass.y > _rect.yMax - 0.6f)
                        {
                            _hum = 0.3f;
                            Game.Fx.Play(FxType.Splash, new Vector2(rb.worldCenterOfMass.x, _rect.yMax), Mathf.Clamp(rb.mass * 0.3f, 0.6f, 2f));
                            Game.Audio.PlayAt(Sfx.Splash, rb.worldCenterOfMass, Mathf.Clamp01(rb.mass * 0.2f + 0.3f));
                        }
                    }
                    break;

                case ZoneKind.Lava:
                    if (actor != null) { if (hurt) actor.Damage(new Hit { amount = 999f, kind = DamageKind.Fire, cause = actor.LastCause.IsPlayer ? actor.LastCause : level.ZoneCause(this), point = actor.Position, dir = Vector2.up }); }
                    else if (piece != null)
                    {
                        if (piece.Has(PieceFlags.Flammable)) piece.Ignite(piece.CurrentCause);
                        if (piece.Has(PieceFlags.Explosive)) piece.Damage(new Hit { amount = 20f, kind = DamageKind.Fire, cause = piece.CurrentCause, point = piece.Position, dir = Vector2.up });
                        if (dynamic) { rb.linearVelocity *= 1f - Mathf.Clamp01(4f * dt); rb.AddForce(Vector2.up * Balance.Gravity * rb.mass * 0.7f); }
                    }
                    break;

                case ZoneKind.Laser:
                case ZoneKind.Electric:
                    if (actor != null) { if (hurt) actor.Damage(new Hit { amount = 60f * dt * 10f, kind = DamageKind.Shock, cause = actor.LastCause.IsPlayer ? actor.LastCause : level.ZoneCause(this), point = actor.Position + Vector2.up, dir = Vector2.up }); }
                    else if (piece != null && (piece.Has(PieceFlags.Explosive) || piece.Has(PieceFlags.Fragile)))
                        piece.Damage(new Hit { amount = 10f, kind = DamageKind.Shock, cause = piece.CurrentCause.IsPlayer ? piece.CurrentCause : level.ZoneCause(this), point = piece.Position, dir = Vector2.up });
                    break;

                case ZoneKind.Fire:
                    if (actor != null) { if (hurt) actor.Damage(new Hit { amount = 30f * dt, kind = DamageKind.Fire, cause = actor.LastCause.IsPlayer ? actor.LastCause : level.ZoneCause(this), point = actor.Position, dir = Vector2.up }); }
                    else if (piece != null)
                    {
                        if (piece.Has(PieceFlags.Flammable)) piece.Ignite(piece.CurrentCause.IsPlayer ? piece.CurrentCause : level.ZoneCause(this));
                        if (piece.Has(PieceFlags.Explosive)) piece.Damage(new Hit { amount = 5f, kind = DamageKind.Fire, cause = piece.CurrentCause.IsPlayer ? piece.CurrentCause : level.ZoneCause(this), point = piece.Position, dir = Vector2.up });
                    }
                    break;

                case ZoneKind.Gravity:
                    if (dynamic) rb.AddForce(Vector2.up * Balance.Gravity * rb.mass * rb.gravityScale * (1f - def.strength));
                    break;

                case ZoneKind.Tar:
                    if (dynamic) { rb.linearVelocity *= 1f - Mathf.Clamp01(6f * dt); rb.angularVelocity *= 1f - Mathf.Clamp01(6f * dt); }
                    break;

                case ZoneKind.Conveyor:
                    if (dynamic) rb.AddForce(new Vector2((def.force.x - rb.linearVelocity.x) * rb.mass * 5f, 0f));
                    break;
            }
        }

        private readonly System.Collections.Generic.Dictionary<Actor, float> _touched = new System.Collections.Generic.Dictionary<Actor, float>();

        private void FixedUpdate()
        {
            if (_hum > 0f) _hum -= Time.fixedDeltaTime;
            if (_touched.Count > 32) _touched.Clear();
        }

        public void Actuate(Verb verb, Cause cause)
        {
            bool was = _switchedOn;
            if (verb == Verb.Enable || verb == Verb.Start) _switchedOn = true;
            else if (verb == Verb.Disable || verb == Verb.Stop || verb == Verb.Break) _switchedOn = false;
            else if (verb == Verb.Toggle) _switchedOn = !_switchedOn;
            if (was != _switchedOn)
            {
                level.NoteZoneCause(this, cause);
                level.NoteActivity(2f);
                if (_switchedOn && def.kind == ZoneKind.Water) Game.Audio.PlayAt(Sfx.Splash, _rect.center, 1f, 0.7f);
            }
            Refresh();
        }
    }
}
