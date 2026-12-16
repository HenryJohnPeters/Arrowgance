using System;
using System.Collections;
using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    public sealed partial class Level
    {
        private Transform _terrainRoot, _pieceRoot, _zoneRoot, _actorRoot, _decorRoot, _dynamicRoot;
        private static readonly Dictionary<string, Material> TerrainMats = new Dictionary<string, Material>();
        public Scenery scenery;

        public static Level Create(MissionDef def, EraDef era, MissionRules rules, ScoreKeeper score)
        {
            var go = new GameObject("Level:" + def.id);
            var level = go.AddComponent<Level>();
            level.def = def;
            level.era = era;
            level.rules = rules ?? new MissionRules();
            level.score = score;
            level.Bounds = new Rect(0f, 0f, def.size.x, def.size.y);
            level._terrainRoot = go.transform.Child("Terrain").transform;
            level._pieceRoot = go.transform.Child("Pieces").transform;
            level._zoneRoot = go.transform.Child("Zones").transform;
            level._actorRoot = go.transform.Child("Actors").transform;
            level._decorRoot = go.transform.Child("Decor").transform;
            level._dynamicRoot = go.transform.Child("Dynamic").transform;
            return level;
        }

        /// <summary>
        /// Builds the level over several frames (so the loading veil can animate and no single
        /// frame stalls), reporting 0..1 progress.
        /// </summary>
        public IEnumerator Build(Action<float> progress)
        {
            float sliceStart = Time.realtimeSinceStartup;
            bool Slice()
            {
                if (Time.realtimeSinceStartup - sliceStart < 0.012f) return false;
                sliceStart = Time.realtimeSinceStartup;
                return true;
            }

            scenery = Scenery.Create(this, transform);
            progress?.Invoke(0.08f);
            yield return null;

            foreach (var t in def.terrain)
            {
                BuildTerrain(t);
                if (Slice()) yield return null;
            }
            progress?.Invoke(0.3f);

            foreach (var d in def.pieces)
            {
                var p = Piece.Create(d, this, _pieceRoot);
                pieces.Add(p);
                if (!string.IsNullOrEmpty(d.id)) { _pieceById[d.id] = p; _actuators[d.id] = p; }
                if (Slice()) yield return null;
            }
            foreach (var m in def.movers)
            {
                var p = FindPiece(m.pieceId);
                if (p != null && p.rb != null) Mover.Create(m, p);
            }
            // Riders: rigid things bolted to a carrier become part of it; loose things just sit on it.
            foreach (var p in pieces)
            {
                var carrier = FindPiece(p.def.on);
                if (carrier != null && carrier.mover != null && p.def.body == BodyKind.Dynamic) carrier.mover.cargo = true;
                if (carrier == null || p.def.body == BodyKind.Dynamic) continue;
                if (p.rb != null) { Destroy(p.rb); p.rb = null; }
                p.transform.SetParent(carrier.transform, true);
            }
            progress?.Invoke(0.5f);
            yield return null;

            foreach (var d in def.ropes)
            {
                var r = Rope.Create(d, this, _pieceRoot);
                ropes.Add(r);
                _actuators[d.id] = r;
            }
            foreach (var d in def.hinges) _actuators[d.id] = new HingeLink(d, this);

            var zoneById = new Dictionary<string, Zone>();
            foreach (var d in def.zones)
            {
                var z = Zone.Create(d, this, _zoneRoot);
                zones.Add(z);
                zoneById[d.id] = z;
                _actuators[d.id] = z;
            }
            foreach (var z in zones) if (!string.IsNullOrEmpty(z.def.link) && zoneById.TryGetValue(z.def.link, out var other)) z.partner = other;

            foreach (var d in def.switches)
            {
                var s = SwitchObj.Create(d, this, _pieceRoot);
                switches.Add(s);
                _actuators[d.id] = s;
                var carrier = FindPiece(d.on);
                if (carrier != null) s.transform.SetParent(carrier.transform, true);
                if (d.objective) objectivesTotal++;
            }
            progress?.Invoke(0.62f);
            yield return null;

            foreach (var d in def.actors)
            {
                var a = Actor.Create(d, this, _actorRoot);
                if (a == null) continue;
                actors.Add(a);
                _actuators[d.id] = a;
                if (d.role == ActorRole.Target || d.role == ActorRole.Boss) targetsTotal++;
                if (d.role == ActorRole.Hostage) captivesTotal++;
                if (d.role == ActorRole.Boss) boss = a;
                if (Slice()) yield return null;
            }
            foreach (var p in pieces) if (p.Has(PieceFlags.Objective)) objectivesTotal++;
            targetsLeft = targetsTotal; captivesLeft = captivesTotal; objectivesLeft = objectivesTotal;
            progress?.Invoke(0.8f);
            yield return null;

            foreach (var d in def.pickups) pickups.Add(Pickup.Create(d, this, _decorRoot));
            foreach (var d in def.decor)
            {
                BuildDecor(d);
                if (Slice()) yield return null;
            }
            foreach (var d in def.wildlife)
                for (int i = 0; i < Mathf.Clamp(d.count, 1, 8); i++) critters.Add(Critter.Create(d, i, this, _decorRoot));
            progress?.Invoke(0.95f);
            yield return null;

            Physics2D.SyncTransforms();
            _calmSince = Time.time;
            _activeUntil = Time.time + 0.6f;
            Ready = true;
            UpdateStreaming(true);
            progress?.Invoke(1f);
        }

        // ------------------------------------------------------------------ terrain
        private const float Tile = 2.56f;

        private Material TerrainMaterial(string texPath, int w, int h)
        {
            if (TerrainMats.TryGetValue(texPath, out var m) && m != null) return m;
            m = new Material(SpriteBank.SpriteMaterial) { mainTexture = SpriteBank.Tex(texPath, w, h, true), name = texPath };
            TerrainMats[texPath] = m;
            return m;
        }

        private string TerrainTexture(Mat mat)
        {
            if (mat == Mat.Dirt) return "Tiles/terrain_" + era.id;
            if (mat == Mat.Stone) return "Tiles/rock_" + era.id;
            return "Tiles/" + mat.ToString().ToLowerInvariant();
        }

        private void BuildTerrain(TerrainDef t)
        {
            if (t.pts == null || t.pts.Length < 3) return;
            var go = _terrainRoot.Child(t.backdrop ? "backdrop" : "terrain");
            go.layer = Layers.World;

            var verts = new Vector3[t.pts.Length];
            var uvs = new Vector2[t.pts.Length];
            var colours = new Color[t.pts.Length];
            Color tint = t.backdrop ? new Color(0.5f, 0.5f, 0.56f, 1f) : Color.white;
            for (int i = 0; i < verts.Length; i++)
            {
                verts[i] = new Vector3(t.pts[i].x, t.pts[i].y, 0f);
                uvs[i] = new Vector2(t.pts[i].x / Tile, t.pts[i].y / Tile);
                colours[i] = tint;
            }
            var mesh = new Mesh { name = "terrain" };
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.colors = colours;
            mesh.triangles = Triangulator.Triangulate(t.pts);
            mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = TerrainMaterial(TerrainTexture(t.mat), 256, 256);
            mr.sortingOrder = t.backdrop ? Sort.Backdrop : Sort.Backdrop + 30;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;

            if (t.backdrop) return;

            go.AddComponent<TerrainTag>().mat = t.mat;
            var poly = go.AddComponent<PolygonCollider2D>();
            var pts = new Vector2[t.pts.Length];
            for (int i = 0; i < pts.Length; i++) pts[i] = t.pts[i].V();
            poly.points = pts;

            AddOutline(go.transform, t.pts, Sort.Backdrop + 31, 0.09f, true);
            if (t.mat == Mat.Dirt) BuildSurfaceStrip(t);
        }

        /// <summary>Grass / sand / kerb strip along every upward-facing edge of a ground polygon.</summary>
        private void BuildSurfaceStrip(TerrainDef t)
        {
            bool ccw = Geometry.SignedArea(t.pts) > 0f;
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            const float height = 0.64f, lift = 0.14f;
            float run = 0f;
            int n = t.pts.Length;
            for (int i = 0; i < n; i++)
            {
                Vector2 a = t.pts[i].V(), b = t.pts[(i + 1) % n].V();
                Vector2 e = b - a;
                float len = e.magnitude;
                if (len < 0.05f) continue;
                Vector2 normal = ccw ? new Vector2(e.y, -e.x) / len : new Vector2(-e.y, e.x) / len;
                if (normal.y < 0.4f) { run += len; continue; }
                // Skip the parts of the polygon that are below or outside the playable frame.
                if (Mathf.Max(a.y, b.y) < -1f) { run += len; continue; }
                int v = verts.Count;
                Vector2 up = normal * lift, down = -normal * (height - lift);
                verts.Add(a + up); verts.Add(b + up); verts.Add(b + down); verts.Add(a + down);
                float u0 = run / Tile, u1 = (run + len) / Tile;
                uvs.Add(new Vector2(u0, 1f)); uvs.Add(new Vector2(u1, 1f)); uvs.Add(new Vector2(u1, 0f)); uvs.Add(new Vector2(u0, 0f));
                bool leftToRight = b.x >= a.x;
                if (leftToRight) { tris.Add(v); tris.Add(v + 1); tris.Add(v + 2); tris.Add(v); tris.Add(v + 2); tris.Add(v + 3); }
                else { tris.Add(v); tris.Add(v + 2); tris.Add(v + 1); tris.Add(v); tris.Add(v + 3); tris.Add(v + 2); }
                run += len;
            }
            if (verts.Count == 0) return;
            var go = _terrainRoot.Child("surface");
            var mesh = new Mesh { name = "surface" };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = TerrainMaterial("Tiles/terrain_" + era.id + "_top", 256, 64);
            mr.sortingOrder = Sort.Terrain;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        private static Material _lineMat;

        /// <summary>The dark outline every solid shape gets, matching the outline baked into sprite art.</summary>
        public void AddOutline(Transform parent, V2[] pts, int order, float width = 0.06f, bool world = false)
        {
            if (pts == null || pts.Length < 2) return;
            if (_lineMat == null) _lineMat = new Material(SpriteBank.SpriteMaterial) { mainTexture = SpriteBank.White, name = "outline" };
            var lr = parent.Child("outline").AddComponent<LineRenderer>();
            lr.sharedMaterial = _lineMat;
            lr.useWorldSpace = world;
            lr.loop = true;
            lr.positionCount = pts.Length;
            for (int i = 0; i < pts.Length; i++) lr.SetPosition(i, new Vector3(pts[i].x, pts[i].y, 0f));
            lr.startWidth = lr.endWidth = width;
            lr.startColor = lr.endColor = new Color(0.165f, 0.106f, 0.07f, 1f);
            lr.numCornerVertices = 2;
            lr.sortingOrder = order;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        /// <summary>An additive light pool. These read as light sources once the scene is tinted for dusk or night.</summary>
        public GameObject AddGlow(Transform parent, Vector2 localPos, float size, Color colour)
        {
            var go = parent.Child("glow");
            go.transform.localPosition = localPos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteBank.Get("Fx/glow", 0.5f, 0.5f, SpriteBank.PPU, 256, 256);
            sr.sharedMaterial = SpriteBank.AdditiveMaterial;
            float boost = scenery != null ? scenery.GlowBoost : 1f;
            sr.color = colour.WithA(Mathf.Clamp01(colour.a * boost));
            sr.sortingOrder = Sort.Overlay + 5;
            float s = size / 2.56f;
            // Keep the pool round even when the parent is squashed.
            Vector3 ps = parent.lossyScale;
            go.transform.localScale = new Vector3(s / Mathf.Max(0.01f, Mathf.Abs(ps.x)), s / Mathf.Max(0.01f, Mathf.Abs(ps.y)), 1f);
            return go;
        }

        private void BuildDecor(DecorDef d)
        {
            var go = _decorRoot.Child("decor:" + d.skin);
            go.transform.position = d.pos.V3();
            go.transform.rotation = U.Rot(d.rot);
            go.transform.localScale = new Vector3(d.flip ? -d.scale : d.scale, d.scale, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteBank.Decor(d.skin);
            sr.sortingOrder = d.layer <= -2 ? Sort.DecorFar : d.layer < 0 ? Sort.DecorBack : Sort.DecorFront;
            if (d.layer <= -2) sr.color = Color.Lerp(Color.white, U.Hex(era.haze), 0.35f);
            var info = PropCatalog.GetDecor(d.skin);
            float half = info != null ? info.size.x * d.scale * 0.5f : 2f;
            if (d.skin == "banner" || d.skin == "laurel_banner" || d.skin == "bush" || d.skin == "fern" || d.skin == "grass_tuft" || d.skin == "cypress" || d.skin == "oak_tree" || d.skin == "cycad" || d.skin == "palm_pot")
                go.AddComponent<Sway>().amount = d.skin.Contains("banner") ? 4f : 1.6f;
            if (d.skin == "holo_sign" || d.skin == "warning_holo" || d.skin == "light_strip" || d.skin == "monitor_wall" || d.skin == "street_lamp" || d.skin == "torch_stand" || d.skin == "jukebox")
                AddGlow(go.transform, Vector2.zero, Mathf.Max(3f, half * 3f), U.Hex(era.accent, 0.3f));
            RegisterStreamed(go, d.pos.x, half + 2f);
        }

        // ------------------------------------------------------------------ debris
        private Pool<Debris> _debrisPool;
        private int _debrisLive;

        public void SpawnDebris(Piece p, Vector2 vel)
        {
            if (_debrisPool == null) _debrisPool = new Pool<Debris>(() => Debris.Make(this), _dynamicRoot, 12);
            float area = p.def.shape == Shape.Circle ? p.def.radius * p.def.radius * 3.14f : p.def.size.x * p.def.size.y;
            int n = Mathf.Clamp(Mathf.RoundToInt(area * 3f) + 2, 3, 8);
            Color colour = p.DebrisColour();
            string sprite = p.def.mat == Mat.Wood ? "splinter" : p.def.mat == Mat.Glass || p.def.mat == Mat.Ice || p.def.mat == Mat.Crystal ? "shard" : "chunk";
            for (int i = 0; i < n && _debrisLive < Quality.MaxDebris; i++)
            {
                var d = _debrisPool.Get();
                Vector2 off = new Vector2(UnityEngine.Random.Range(-0.5f, 0.5f) * p.def.size.x, UnityEngine.Random.Range(-0.5f, 0.5f) * p.def.size.y);
                d.Launch(p.Position + (Vector2)(p.transform.rotation * off), vel + UnityEngine.Random.insideUnitCircle * 4f + Vector2.up * 2f, sprite, colour, UnityEngine.Random.Range(0.25f, 0.55f) * Mathf.Clamp(Mathf.Sqrt(area), 0.7f, 1.6f));
                _debrisLive++;
            }
        }

        internal void ReturnDebris(Debris d)
        {
            _debrisLive = Mathf.Max(0, _debrisLive - 1);
            _debrisPool.Return(d);
        }

        // ------------------------------------------------------------------ streaming and physics culling
        private struct Streamed { public GameObject go; public float x, half; public bool on; }
        private readonly List<Streamed> _streamed = new List<Streamed>();
        private readonly List<Vector2> _interest = new List<Vector2>();
        private float _streamTimer;

        /// <summary>Registers a purely visual object to be switched off while far from the camera.</summary>
        public void RegisterStreamed(GameObject go, float x, float half)
        {
            _streamed.Add(new Streamed { go = go, x = x, half = half, on = true });
        }

        /// <summary>Re-evaluates streaming and culling immediately (after a teleport, say).</summary>
        public void RefreshStreaming() => UpdateStreaming(true);

        private bool NearActor(Vector2 pos, float extent)
        {
            for (int i = 0; i < actors.Count; i++)
            {
                var a = actors[i];
                if (a == null || !a.Alive) continue;
                if ((a.Position - pos).sqrMagnitude < (extent + 4f) * (extent + 4f)) return true;
            }
            return false;
        }

        private void UpdateStreaming(bool force = false)
        {
            _streamTimer -= Time.unscaledDeltaTime;
            if (!force && _streamTimer > 0f) return;
            _streamTimer = 0.3f;
            var cam = Game.Cam;
            float cx = cam.Position.x, view = cam.HalfWidth * 1.4f + 10f;
            for (int i = 0; i < _streamed.Count; i++)
            {
                var s = _streamed[i];
                if (s.go == null) continue;
                bool want = Mathf.Abs(s.x - cx) < view + s.half;
                if (want != s.on) { s.go.SetActive(want); s.on = want; _streamed[i] = s; }
            }

            // Physics culling: resting bodies far from the camera, the arrow and anything in motion
            // are taken out of the simulation until something interesting comes near them.
            _interest.Clear();
            _interest.Add(cam.Position);
            if (Game.Session != null && Game.Session.ArrowActive) _interest.Add(Game.Session.ArrowPosition);
            for (int i = 0; i < pieces.Count && _interest.Count < 14; i++)
            {
                var p = pieces[i];
                if (p.destroyed || p.rb == null || !p.rb.simulated) continue;
                if (p.rb.bodyType == RigidbodyType2D.Kinematic || (p.rb.IsAwake() && p.rb.linearVelocity.sqrMagnitude > 1f)) _interest.Add(p.rb.position);
            }
            const float near = 46f;
            for (int i = 0; i < pieces.Count; i++)
            {
                var p = pieces[i];
                if (p.destroyed || p.rb == null || p.rb.bodyType != RigidbodyType2D.Dynamic) continue;
                bool close = false;
                Vector2 pos = p.transform.position;
                for (int k = 0; k < _interest.Count && !close; k++) close = (pos - _interest[k]).sqrMagnitude < near * near;
                if (close) { if (!p.rb.simulated) p.rb.simulated = true; }
                // Never cull anything a character might be standing on or leaning against.
                else if (p.rb.simulated && p.rb.IsSleeping() && !p.burning && !NearActor(pos, p.Extent)) p.rb.simulated = false;
            }
        }
    }

    /// <summary>A short-lived cosmetic fragment. Collides only with the world.</summary>
    public sealed class Debris : MonoBehaviour
    {
        private Level _level;
        private SpriteRenderer _sr;
        private Rigidbody2D _rb;
        private float _born, _life;
        private Color _colour;

        public static Debris Make(Level level)
        {
            var go = new GameObject("debris") { layer = Layers.Debris };
            var d = go.AddComponent<Debris>();
            d._level = level;
            d._sr = go.AddComponent<SpriteRenderer>();
            d._sr.sortingOrder = Sort.Piece + 20;
            d._rb = go.AddComponent<Rigidbody2D>();
            d._rb.gravityScale = 1f;
            d._rb.angularDamping = 0.4f;
            var c = go.AddComponent<CircleCollider2D>();
            c.radius = 0.12f;
            return d;
        }

        public void Launch(Vector2 pos, Vector2 vel, string sprite, Color colour, float size)
        {
            transform.position = pos;
            transform.rotation = U.Rot(UnityEngine.Random.Range(0f, 360f));
            _sr.sprite = SpriteBank.Fx(sprite, 40);
            float s = size / 0.4f;
            transform.localScale = new Vector3(s, s, 1f);
            _colour = colour;
            _sr.color = colour;
            _rb.linearVelocity = vel;
            _rb.angularVelocity = UnityEngine.Random.Range(-500f, 500f);
            _born = Time.time;
            _life = UnityEngine.Random.Range(2.5f, 4.5f);
        }

        private void Update()
        {
            float k = (Time.time - _born) / _life;
            if (k >= 1f || transform.position.y < -12f) { _level.ReturnDebris(this); return; }
            if (k > 0.7f) _sr.color = _colour.WithA(1f - (k - 0.7f) / 0.3f);
        }
    }

    /// <summary>Gentle wind sway for banners and foliage.</summary>
    public sealed class Sway : MonoBehaviour
    {
        public float amount = 2f;
        private float _phase, _base;

        private void Awake() { _phase = UnityEngine.Random.value * 10f; _base = transform.eulerAngles.z; }

        private void Update()
        {
            transform.rotation = U.Rot(_base + Mathf.Sin(Time.time * 1.3f + _phase) * amount + Mathf.Sin(Time.time * 2.9f + _phase) * amount * 0.3f);
        }
    }
}
