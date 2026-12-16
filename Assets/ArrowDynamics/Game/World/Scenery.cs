using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// Everything behind and over the playfield: a sky gradient built from the era's colours, sun
    /// or moon, drifting clouds, three parallax silhouette layers, weather, and a tint pass that
    /// turns the same level into dawn, dusk, night or a lamp-lit interior.
    /// </summary>
    public sealed class Scenery : MonoBehaviour
    {
        private Level _level;
        private Transform _sky, _sun;
        private Transform[] _layers = new Transform[3];
        private readonly float[] _parallax = { 0.93f, 0.82f, 0.62f };
        private Transform[] _clouds;
        private float[] _cloudSpeed;
        private SpriteRenderer _tint, _vignette, _focusTint;
        private SpriteRenderer[] _overlays;
        private float _vignetteAlpha, _sunScale;
        private ParticleSystem _weather;
        private float _layerBaseY;

        /// <summary>Glows are brighter when the scene is dark.</summary>
        public float GlowBoost { get; private set; } = 1f;

        public static Scenery Create(Level level, Transform parent)
        {
            var go = parent.Child("Scenery");
            var s = go.AddComponent<Scenery>();
            s._level = level;
            s.Build();
            return s;
        }

        private void Build()
        {
            var era = _level.era;
            var def = _level.def;
            Color top = U.Hex(era.skyTop), mid = U.Hex(era.skyMid), low = U.Hex(era.skyLow), haze = U.Hex(era.haze);
            Color layerTint = Color.white, overlay = new Color(0f, 0f, 0f, 0f);
            float sunY = 0.72f;
            Color sunColour = new Color(1f, 0.96f, 0.8f, 0.9f);
            bool moon = false;

            switch (def.time)
            {
                case TimeOfDay.Dawn:
                    top = Color.Lerp(top, new Color(0.35f, 0.3f, 0.55f), 0.5f); mid = Color.Lerp(mid, new Color(1f, 0.7f, 0.6f), 0.5f); low = Color.Lerp(low, new Color(1f, 0.85f, 0.6f), 0.5f);
                    layerTint = new Color(0.9f, 0.82f, 0.9f); overlay = new Color(1f, 0.6f, 0.5f, 0.08f); sunY = 0.3f; sunColour = new Color(1f, 0.8f, 0.6f, 0.9f); GlowBoost = 1.3f;
                    break;
                case TimeOfDay.Dusk:
                    top = Color.Lerp(top, new Color(0.2f, 0.14f, 0.4f), 0.65f); mid = Color.Lerp(mid, new Color(0.95f, 0.45f, 0.3f), 0.6f); low = Color.Lerp(low, new Color(1f, 0.72f, 0.3f), 0.6f);
                    layerTint = new Color(0.72f, 0.6f, 0.7f); overlay = new Color(0.35f, 0.12f, 0.3f, 0.2f); sunY = 0.22f; sunColour = new Color(1f, 0.55f, 0.3f, 0.95f); GlowBoost = 1.8f;
                    break;
                case TimeOfDay.Night:
                    top = Color.Lerp(top, new Color(0.02f, 0.03f, 0.1f), 0.85f); mid = Color.Lerp(mid, new Color(0.07f, 0.1f, 0.25f), 0.8f); low = Color.Lerp(low, new Color(0.16f, 0.2f, 0.4f), 0.75f);
                    layerTint = new Color(0.4f, 0.45f, 0.62f); overlay = new Color(0.04f, 0.06f, 0.2f, 0.4f); sunY = 0.78f; sunColour = new Color(0.85f, 0.9f, 1f, 0.9f); moon = true; GlowBoost = 2.6f;
                    break;
                case TimeOfDay.Interior:
                    top = Color.Lerp(top, new Color(0.05f, 0.04f, 0.05f), 0.8f); mid = Color.Lerp(mid, new Color(0.1f, 0.08f, 0.08f), 0.75f); low = Color.Lerp(low, new Color(0.18f, 0.13f, 0.1f), 0.7f);
                    layerTint = new Color(0.3f, 0.28f, 0.3f); overlay = new Color(0.08f, 0.05f, 0.02f, 0.3f); sunY = -1f; GlowBoost = 2.4f;
                    break;
            }
            if (def.weather == Weather.Rain || def.weather == Weather.Fog || def.weather == Weather.Ash)
            {
                top = Color.Lerp(top, new Color(0.35f, 0.37f, 0.4f), 0.45f); mid = Color.Lerp(mid, new Color(0.5f, 0.52f, 0.55f), 0.45f);
                layerTint = Color.Lerp(layerTint, new Color(0.6f, 0.62f, 0.66f), 0.4f); sunY = -1f;
            }

            // Sky: a three-stop vertical gradient on one quad pair that follows the camera.
            _sky = transform.Child("sky").transform;
            var mesh = new Mesh { name = "sky" };
            mesh.vertices = new[] { new Vector3(-1, -1), new Vector3(1, -1), new Vector3(-1, 0), new Vector3(1, 0), new Vector3(-1, 1), new Vector3(1, 1) };
            mesh.colors = new[] { low, low, mid, mid, top, top };
            mesh.uv = new Vector2[6];
            mesh.triangles = new[] { 0, 2, 1, 1, 2, 3, 2, 4, 3, 3, 4, 5 };
            _sky.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = _sky.gameObject.AddComponent<MeshRenderer>();
            mr.sharedMaterial = new Material(SpriteBank.SpriteMaterial) { mainTexture = SpriteBank.White };
            mr.sortingOrder = Sort.Sky;

            if (sunY > 0f)
            {
                _sun = transform.Child("sun").transform;
                var sr = _sun.gameObject.AddComponent<SpriteRenderer>();
                sr.sprite = SpriteBank.Get("Fx/glow", 0.5f, 0.5f, SpriteBank.PPU, 256, 256);
                sr.sharedMaterial = SpriteBank.AdditiveMaterial;
                sr.color = sunColour;
                sr.sortingOrder = Sort.Sky + 1;
                _sunScale = moon ? 2.2f : 3.4f;
                _sun.localScale = Vector3.one * _sunScale;
                var core = _sun.Child("core").AddComponent<SpriteRenderer>();
                core.sprite = SpriteBank.Get("Fx/dot", 0.5f, 0.5f, SpriteBank.PPU, 64, 64);
                core.color = moon ? new Color(0.95f, 0.97f, 1f, 1f) : new Color(1f, 0.98f, 0.9f, 1f);
                core.sortingOrder = Sort.Sky + 2;
                core.transform.localScale = Vector3.one * (moon ? 1.1f : 1.5f);
                _sunHeight = sunY;
            }

            // Clouds.
            int cloudCount = def.time == TimeOfDay.Interior ? 0 : (def.weather == Weather.Clear ? 4 : 7);
            _clouds = new Transform[cloudCount];
            _cloudSpeed = new float[cloudCount];
            var rng = new Rng(Rng.HashSeed(def.id ?? def.title ?? "x"));
            for (int i = 0; i < cloudCount; i++)
            {
                var c = transform.Child("cloud").AddComponent<SpriteRenderer>();
                c.sprite = SpriteBank.Get("Fx/cloud_" + (1 + i % 2), 0.5f, 0.5f, SpriteBank.PPU, 512, 192);
                c.sortingOrder = Sort.Sky + 3;
                Color cc = def.time == TimeOfDay.Night ? new Color(0.3f, 0.34f, 0.5f, 0.5f) : Color.Lerp(Color.white, low, 0.25f).WithA(def.weather == Weather.Clear ? 0.75f : 0.9f);
                c.color = cc;
                float s = rng.Range(1.2f, 2.6f);
                c.transform.localScale = new Vector3(s, s, 1f);
                c.transform.position = new Vector3(rng.Range(-20f, def.size.x + 20f), rng.Range(def.size.y * 0.45f, def.size.y * 0.95f), 0f);
                _clouds[i] = c.transform;
                _cloudSpeed[i] = rng.Range(0.15f, 0.6f) * (def.wind.x < 0f ? -1f : 1f);
            }

            // Parallax silhouettes.
            string[] names = { "far", "mid", "near" };
            float[] heights = { 30f, 24f, 16f };
            for (int i = 0; i < 3; i++)
            {
                var sr = transform.Child("bg_" + names[i]).AddComponent<SpriteRenderer>();
                string path = "Backgrounds/" + era.id + "_" + names[i];
                SpriteBank.Tex(path, 512, 192, true);
                sr.sprite = SpriteBank.Get(path, 0.5f, 0f, SpriteBank.PPU, 512, 192);
                sr.drawMode = SpriteDrawMode.Tiled;
                float scale = heights[i] / (sr.sprite.rect.height / SpriteBank.PPU);
                sr.size = new Vector2((def.size.x + 240f) / scale, sr.sprite.rect.height / SpriteBank.PPU);
                sr.transform.localScale = new Vector3(scale, scale, 1f);
                sr.sortingOrder = Sort.Far + i * 100;
                Color lt = i == 0 ? Color.Lerp(layerTint, haze, 0.35f) : layerTint.Mul(1f - i * 0.06f);
                lt.a = 1f;
                sr.color = lt;
                _layers[i] = sr.transform;
            }
            _layerBaseY = -2f;

            // Scene tint and vignette ride on the camera.
            _tint = Overlay("tint", SpriteBank.WhiteSprite, overlay, Sort.Overlay);
            _focusTint = Overlay("focus", SpriteBank.WhiteSprite, new Color(0.1f, 0.25f, 0.5f, 0f), Sort.Overlay + 1);
            _vignetteAlpha = def.time == TimeOfDay.Day ? 0.35f : 0.6f;
            _vignette = Overlay("vignette", SpriteBank.Get("Fx/vignette", 0.5f, 0.5f, SpriteBank.PPU, 512, 512), new Color(0f, 0f, 0f, _vignetteAlpha), Sort.Overlay + 2);
            _overlays = new[] { _tint, _focusTint, _vignette };
            // A fully transparent full-screen quad still costs a screen of blended fill on a phone GPU.
            _tint.enabled = overlay.a > 0.004f;
            _focusTint.enabled = false;

            BuildWeather(def.weather);
        }

        private float _sunHeight;

        private SpriteRenderer Overlay(string name, Sprite sprite, Color colour, int order)
        {
            var sr = transform.Child(name).AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = colour;
            sr.sortingOrder = order;
            return sr;
        }

        private void BuildWeather(Weather w)
        {
            if (w == Weather.Clear || !Quality.Weather) return;
            var go = transform.Child("weather");
            _weather = go.AddComponent<ParticleSystem>();
            _weather.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = _weather.main;
            main.loop = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 600;
            var em = _weather.emission;
            var sh = _weather.shape;
            sh.shapeType = ParticleSystemShapeType.Box;
            sh.scale = new Vector3(90f, 1f, 1f);
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sortingOrder = Sort.Weather;
            string tex = "dot"; bool additive = false;
            switch (w)
            {
                case Weather.Rain:
                    tex = "rain"; main.startSpeed = 26f; main.startLifetime = 1.6f; main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.5f);
                    main.startColor = new Color(0.8f, 0.88f, 1f, 0.5f); em.rateOverTime = 260f * Quality.Particles;
                    go.transform.rotation = Quaternion.Euler(0f, 0f, 188f); r.renderMode = ParticleSystemRenderMode.Stretch; r.lengthScale = 3f; r.velocityScale = 0.02f;
                    break;
                case Weather.Snow:
                    tex = "snow"; main.startSpeed = 2.4f; main.startLifetime = 14f; main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.24f);
                    main.startColor = new Color(1f, 1f, 1f, 0.9f); em.rateOverTime = 50f * Quality.Particles; go.transform.rotation = Quaternion.Euler(0f, 0f, 180f);
                    AddDrift();
                    break;
                case Weather.Ash:
                    tex = "ash"; main.startSpeed = 1.6f; main.startLifetime = 16f; main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
                    main.startColor = new Color(0.3f, 0.28f, 0.28f, 0.8f); em.rateOverTime = 40f * Quality.Particles; go.transform.rotation = Quaternion.Euler(0f, 0f, 180f);
                    AddDrift();
                    break;
                case Weather.Embers:
                    tex = "ember"; additive = true; main.startSpeed = 2.2f; main.startLifetime = 9f; main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
                    main.startColor = new Color(1f, 0.6f, 0.2f, 0.9f); em.rateOverTime = 26f * Quality.Particles; _emitFromBelow = true;
                    AddDrift();
                    break;
                case Weather.Dust:
                    tex = "smoke"; main.startSpeed = 5f; main.startLifetime = 8f; main.startSize = new ParticleSystem.MinMaxCurve(2f, 5f);
                    main.startColor = new Color(0.85f, 0.7f, 0.5f, 0.1f); em.rateOverTime = 6f * Quality.Particles; go.transform.rotation = Quaternion.Euler(0f, 0f, -90f);
                    sh.scale = new Vector3(40f, 1f, 1f); _emitFromSide = true;
                    break;
                case Weather.Fog:
                    tex = "smoke"; main.startSpeed = 0.8f; main.startLifetime = 14f; main.startSize = new ParticleSystem.MinMaxCurve(6f, 12f);
                    main.startColor = new Color(0.85f, 0.88f, 0.92f, 0.09f); em.rateOverTime = 5f * Quality.Particles; go.transform.rotation = Quaternion.Euler(0f, 0f, -90f);
                    sh.scale = new Vector3(40f, 1f, 1f); _emitFromSide = true;
                    break;
            }
            var col = _weather.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(1f, 0.8f), new GradientAlphaKey(0f, 1f) });
            col.color = new ParticleSystem.MinMaxGradient(g);
            r.sharedMaterial = new Material(additive ? SpriteBank.AdditiveMaterial : SpriteBank.SpriteMaterial) { mainTexture = SpriteBank.Tex("Fx/" + tex, 32, 32) };
            _weather.Play();
        }

        private bool _emitFromBelow, _emitFromSide;

        private void AddDrift()
        {
            var noise = _weather.noise;
            noise.enabled = true;
            noise.strength = 0.6f;
            noise.frequency = 0.25f;
        }

        private void LateUpdate()
        {
            var cam = Game.Cam;
            Vector2 c = cam.Position;
            float hw = cam.HalfWidth, hh = cam.HalfHeight;

            _sky.position = new Vector3(c.x, c.y, 0f);
            _sky.localScale = new Vector3(hw + 1f, hh + 1f, 1f);
            if (_sun != null) _sun.position = new Vector3(c.x + hw * 0.45f - (c.x - _level.def.size.x * 0.5f) * 0.02f, c.y + hh * (_sunHeight * 2f - 1f) - (c.y - _level.def.size.y * 0.3f) * 0.05f, 0f);

            for (int i = 0; i < 3; i++)
            {
                if (_layers[i] == null) continue;
                // Each layer trails the camera by its parallax factor, anchored to the bottom of the level.
                float x = c.x * _parallax[i] + _level.def.size.x * 0.5f * (1f - _parallax[i]);
                float y = _layerBaseY + (c.y - 9f) * _parallax[i] * 0.85f;
                _layers[i].position = new Vector3(x, y, 0f);
            }
            for (int i = 0; i < _clouds.Length; i++)
            {
                var p = _clouds[i].position;
                p.x += _cloudSpeed[i] * Time.deltaTime;
                float span = _level.def.size.x + 80f;
                if (p.x > _level.def.size.x + 40f) p.x -= span; else if (p.x < -40f) p.x += span;
                _clouds[i].position = p;
            }

            float focus = Game.Clock.Focus01;
            _focusTint.enabled = focus > 0.01f;
            // Overlays ride the real camera (shake, tilt and all) so their edges never show.
            var camT = cam.transform;
            Vector3 cp = camT.position;
            for (int i = 0; i < _overlays.Length; i++)
            {
                var o = _overlays[i];
                if (o == null || !o.enabled) continue;
                o.transform.SetPositionAndRotation(new Vector3(cp.x, cp.y, 0f), camT.rotation);
                float unitsW = o.sprite.rect.width / o.sprite.pixelsPerUnit, unitsH = o.sprite.rect.height / o.sprite.pixelsPerUnit;
                o.transform.localScale = new Vector3((hw * 2f + 0.5f) / unitsW, (hh * 2f + 0.5f) / unitsH, 1f);
            }
            if (_focusTint.enabled) _focusTint.color = new Color(0.08f, 0.2f, 0.45f, 0.16f * focus);
            // Focus narrows the world: the vignette closes in as time slows, and a directed moment
            // (letterboxed) closes it a little further.
            var session = Game.Session;
            float cinema = session != null && session.Director != null ? session.Director.Bars01 : 0f;
            _vignette.color = new Color(0f, 0f, 0f, Mathf.Min(0.85f, _vignetteAlpha + 0.28f * focus + 0.12f * cinema));
            if (_sun != null)
            {
                // The sun (or moon) breathes very slightly, so a still sky never looks frozen.
                float breathe = 1f + Mathf.Sin(Time.unscaledTime * 0.7f) * 0.035f;
                _sun.localScale = new Vector3(_sunScale * breathe, _sunScale * breathe, 1f);
            }
            if (_weather != null)
            {
                if (_emitFromBelow) _weather.transform.position = new Vector3(c.x, c.y - hh - 2f, 0f);
                else if (_emitFromSide) _weather.transform.position = new Vector3(c.x - hw - 6f, c.y, 0f);
                else _weather.transform.position = new Vector3(c.x, c.y + hh + 3f, 0f);
            }
        }
    }

    /// <summary>A collectable the arrow flies through.</summary>
    public sealed class Pickup : MonoBehaviour
    {
        public PickupDef def;
        public bool taken;
        private Level _level;
        private Vector3 _base;
        private float _phase;

        public static Pickup Create(PickupDef d, Level level, Transform parent)
        {
            var go = parent.Child("pickup:" + d.kind);
            go.transform.position = d.pos.V3();
            var p = go.AddComponent<Pickup>();
            p.def = d;
            p._level = level;
            p._base = go.transform.position;
            p._phase = d.pos.x * 0.7f;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteBank.Fx("pickup_" + d.kind.ToString().ToLowerInvariant(), 64);
            sr.sortingOrder = Sort.Fx - 20;
            float s = d.kind == PickupKind.Relic ? 1.5f : d.kind == PickupKind.Coin ? 0.9f : 1.2f;
            go.transform.localScale = new Vector3(s, s, 1f);
            level.AddGlow(go.transform, Vector2.zero, d.kind == PickupKind.Relic ? 3.2f : 2f, Colour(d.kind).WithA(0.4f));
            return p;
        }

        public static Color Colour(PickupKind k)
        {
            switch (k)
            {
                case PickupKind.Focus: return new Color(0.4f, 0.8f, 1f);
                case PickupKind.Relic: return new Color(0.85f, 0.45f, 1f);
                case PickupKind.Boost: return new Color(0.45f, 1f, 0.5f);
                default: return new Color(1f, 0.85f, 0.3f);
            }
        }

        public float Radius => def.kind == PickupKind.Coin ? 1.1f : 1.4f;

        private void Update()
        {
            transform.position = _base + new Vector3(0f, Mathf.Sin(Time.time * 2.2f + _phase) * 0.15f, 0f);
            if (def.kind != PickupKind.Coin) transform.rotation = U.Rot(Mathf.Sin(Time.time * 1.4f + _phase) * 8f);
        }

        public void Take()
        {
            if (taken) return;
            taken = true;
            Game.Fx.Play(FxType.Pickup, transform.position, 1f, default, Colour(def.kind));
            Sfx s = def.kind == PickupKind.Focus ? Sfx.PickupFocus : def.kind == PickupKind.Relic ? Sfx.PickupRelic : def.kind == PickupKind.Boost ? Sfx.PickupBoost : Sfx.PickupCoin;
            Game.Audio.PlayAt(s, transform.position, 0.9f);
            _level.score.OnPickup(def.kind, ((Vector2)transform.position).C());
            gameObject.SetActive(false);
        }
    }

    /// <summary>Ambient wildlife: birds that take off, small things that scurry. No physics.</summary>
    public sealed class Critter : MonoBehaviour
    {
        private static readonly System.Collections.Generic.HashSet<string> Flyers = new System.Collections.Generic.HashSet<string>
            { "crow", "pterosaur", "dragonfly", "dove", "seagull", "vulture", "pigeon", "mini_drone", "robo_pigeon" };

        private SpriteRenderer _sr;
        private Sprite[] _frames = new Sprite[2];
        private bool _flyer, _fleeing, _airborne;
        private Vector2 _home, _vel;
        private float _t, _hop, _dir = 1f, _range;
        private Level _level;

        public static Critter Create(WildlifeDef d, int index, Level level, Transform parent)
        {
            var go = parent.Child("critter:" + d.kind);
            var c = go.AddComponent<Critter>();
            c._level = level;
            c._flyer = Flyers.Contains(d.kind);
            var rng = new Rng(Rng.HashSeed(d.kind) + index * 977 + (int)(d.pos.x * 13f));
            c._home = d.pos.V() + new Vector2(rng.Range(-2.5f, 2.5f) * Mathf.Min(index, 1) + index * rng.Range(-1.2f, 1.2f), c._flyer && index > 0 ? rng.Range(0f, 1.5f) : 0f);
            go.transform.position = c._home;
            c._sr = go.AddComponent<SpriteRenderer>();
            // Dragonflies, drones, vultures and pterosaurs are airborne from the start; other birds perch.
            c._airborne = d.kind == "dragonfly" || d.kind == "mini_drone" || d.kind == "vulture" || d.kind == "pterosaur";
            // Pivot at the feet for anything standing or perched, at the body for things in the air.
            int pivotY = !c._flyer ? 60 : c._airborne ? 32 : 50;
            for (int i = 0; i < 2; i++) c._frames[i] = SpriteBank.Cell("Wildlife/" + d.kind, i * 64, 0, 64, 64, 32, pivotY, SpriteBank.PPU, 128, 64);
            c._sr.sprite = c._frames[0];
            c._sr.sortingOrder = Sort.Actor - 10;
            c._t = rng.Range(0f, 5f);
            c._range = rng.Range(1f, 3f);
            c._dir = rng.Chance(0.5f) ? 1f : -1f;
            level.RegisterStreamed(go, d.pos.x, 30f);
            return c;
        }

        public void Startle(Vector2 from)
        {
            if (_fleeing) return;
            _fleeing = true;
            float away = transform.position.x >= from.x ? 1f : -1f;
            _dir = away;
            _vel = _flyer ? new Vector2(away * Random.Range(4f, 8f), Random.Range(5f, 9f)) : new Vector2(away * Random.Range(5f, 8f), 0f);
            if (_flyer && Game.Cam.IsVisible(transform.position, 2f)) Game.Fx.Play(FxType.Leaves, transform.position, 0.5f, default, new Color(0.3f, 0.3f, 0.32f));
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _t += dt;
            Vector3 p = transform.position;
            if (_fleeing)
            {
                p += (Vector3)(_vel * dt);
                if (_flyer) _vel.y += 2f * dt;
                _sr.sprite = _frames[(int)(_t * 12f) % 2];
                if (p.y > _level.def.size.y + 20f || p.x < -30f || p.x > _level.def.size.x + 30f) { gameObject.SetActive(false); return; }
            }
            else if (_airborne)
            {
                p.x = _home.x + Mathf.Sin(_t * 0.5f) * _range * 3f;
                p.y = _home.y + Mathf.Sin(_t * 1.3f) * 0.8f;
                _dir = Mathf.Cos(_t * 0.5f) >= 0f ? 1f : -1f;
                _sr.sprite = _frames[(int)(_t * 9f) % 2];
            }
            else if (_flyer)
            {
                // Perched: the odd head-bob, nothing more.
                _sr.sprite = _frames[Mathf.Repeat(_t, 3f) < 0.15f ? 1 : 0];
            }
            else
            {
                // Ground critters potter back and forth in little hops.
                _hop -= dt;
                if (_hop <= 0f) { _hop = Random.Range(0.6f, 2.2f); if (Mathf.Abs(p.x - _home.x) > _range) _dir = p.x > _home.x ? -1f : 1f; else if (Random.value < 0.3f) _dir = -_dir; }
                bool moving = _hop < 0.35f;
                if (moving) p.x += _dir * 2.2f * dt;
                p.y = _home.y + (moving ? Mathf.Abs(Mathf.Sin(_hop * 9f)) * 0.18f : 0f);
                _sr.sprite = _frames[moving ? 1 : 0];
            }
            transform.position = p;
            _sr.flipX = _dir < 0f;
        }
    }
}
