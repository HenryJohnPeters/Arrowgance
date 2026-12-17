using System.Collections.Generic;
using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// Loads art by name from Resources/Art, slices character sheets by the fixed layouts in
    /// docs/ART_PIPELINE.md and packs each era's sprites into runtime atlases so a level draws in a
    /// handful of batches. Anything missing is replaced by a generated placeholder (and logged
    /// once) so a missing file never breaks a level.
    /// </summary>
    public static class SpriteBank
    {
        public const float PPU = 100f;
        private const int MaxAtlas = 4096;

        private struct Packed { public Texture2D atlas; public Rect px; }

        private static readonly Dictionary<string, Texture2D> Textures = new Dictionary<string, Texture2D>();
        private static readonly Dictionary<string, Packed> Atlas = new Dictionary<string, Packed>();
        private static readonly Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
        private static readonly HashSet<string> Missing = new HashSet<string>();
        private static readonly List<Texture2D> AtlasTextures = new List<Texture2D>();
        private static string _packedEra;
        private static Material _spriteMat, _additiveMat;
        private static Texture2D _white;

        // ------------------------------------------------------------------ materials
        /// <summary>The engine's built-in sprite material (always present in builds).</summary>
        public static Material SpriteMaterial
        {
            get
            {
                if (_spriteMat == null)
                {
                    var go = new GameObject("~mat");
                    _spriteMat = go.AddComponent<SpriteRenderer>().sharedMaterial;
                    Object.Destroy(go);
                }
                return _spriteMat;
            }
        }

        /// <summary>Additive material for glows and energy; falls back to normal blending if the shader is unavailable.</summary>
        public static Material AdditiveMaterial
        {
            get
            {
                if (_additiveMat == null)
                {
                    var shader = Resources.Load<Shader>("Shaders/ArrowAdditive");
                    _additiveMat = shader != null && shader.isSupported ? new Material(shader) : new Material(SpriteMaterial);
                    _additiveMat.name = "ArrowAdditive";
                }
                return _additiveMat;
            }
        }

        public static Texture2D White
        {
            get
            {
                if (_white == null)
                {
                    _white = new Texture2D(4, 4, TextureFormat.RGBA32, false) { name = "white" };
                    var px = new Color32[16];
                    for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 255);
                    _white.SetPixels32(px);
                    _white.Apply(false, true);
                }
                return _white;
            }
        }

        public static Sprite WhiteSprite => Cached("~white", () => Sprite.Create(White, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f, 0, SpriteMeshType.FullRect));

        // ------------------------------------------------------------------ textures
        /// <summary>
        /// A standalone texture (tiles, backgrounds, particles). <paramref name="w"/> and
        /// <paramref name="h"/> size the placeholder if the file is missing.
        /// </summary>
        public static Texture2D Tex(string path, int w = 64, int h = 64, bool repeat = false)
        {
            if (Textures.TryGetValue(path, out var t) && t != null) return t;
            t = Resources.Load<Texture2D>("Art/" + path);
            if (t == null)
            {
                if (Missing.Add(path)) Debug.LogWarning("[Art] Missing texture Art/" + path + " — using a placeholder.");
                t = Placeholder(path, w, h);
            }
            if (repeat)
            {
                t.wrapMode = TextureWrapMode.Repeat;
                // Parallax skylines scroll sideways only. Wrapping them vertically lets filtering pull
                // the dark ground row into the top edge, which shows as a hairline across the sky.
                if (path.StartsWith("Backgrounds/", System.StringComparison.Ordinal)) t.wrapModeV = TextureWrapMode.Clamp;
            }
            Textures[path] = t;
            return t;
        }

        public static bool Exists(string path)
        {
            if (Atlas.ContainsKey(path)) return true;
            if (Textures.TryGetValue(path, out var t) && t != null) return !Missing.Contains(path);
            return Resources.Load<Texture2D>("Art/" + path) != null;
        }

        private static Texture2D Placeholder(string path, int w, int h)
        {
            w = Mathf.Clamp(w, 4, 1024); h = Mathf.Clamp(h, 4, 1024);
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "placeholder:" + path, filterMode = FilterMode.Bilinear };
            var rng = new Rng(Rng.HashSeed(path));
            var body = Color.HSVToRGB(rng.Value, 0.35f, 0.75f);
            var edge = new Color32(42, 27, 18, 255);
            var px = new Color32[w * h];
            Color32 b32 = body;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    bool border = x < 3 || y < 3 || x >= w - 3 || y >= h - 3;
                    bool cross = Mathf.Abs(x * h - y * w) < Mathf.Max(w, h) * 1.5f;
                    px[y * w + x] = border || cross ? edge : b32;
                }
            t.SetPixels32(px);
            t.Apply(false, false);
            return t;
        }

        // ------------------------------------------------------------------ sprites
        private static Sprite Cached(string key, System.Func<Sprite> make)
        {
            if (Sprites.TryGetValue(key, out var s) && s != null) return s;
            s = make();
            Sprites[key] = s;
            return s;
        }

        /// <summary>Whole-image sprite with a normalised pivot (default centre).</summary>
        public static Sprite Get(string path, float pivotX = 0.5f, float pivotY = 0.5f, float ppu = PPU, int placeholderW = 64, int placeholderH = 64)
        {
            string key = path + "|" + pivotX + "|" + pivotY + "|" + ppu;
            return Cached(key, () =>
            {
                if (Atlas.TryGetValue(path, out var p))
                    return Make(p.atlas, p.px, new Vector2(pivotX, pivotY), ppu, path);
                var t = Tex(path, placeholderW, placeholderH);
                return Make(t, new Rect(0, 0, t.width, t.height), new Vector2(pivotX, pivotY), ppu, path);
            });
        }

        /// <summary>
        /// Sub-sprite cut from a sheet. The cell and pivot are in pixels from the sheet's TOP-LEFT,
        /// exactly as tabulated in the art spec.
        /// </summary>
        public static Sprite Cell(string path, int x, int y, int w, int h, float pivotX, float pivotY, float ppu, int sheetW, int sheetH)
        {
            string key = path + "#" + x + "," + y + "," + w + "," + h + "|" + pivotX + "," + pivotY + "|" + ppu;
            return Cached(key, () =>
            {
                Texture2D tex; float ox = 0f, oy = 0f; int th;
                if (Atlas.TryGetValue(path, out var p)) { tex = p.atlas; ox = p.px.x; oy = p.px.y; th = Mathf.RoundToInt(p.px.height); }
                else { tex = Tex(path, sheetW, sheetH); th = tex.height; }
                // Guard against a sheet of the wrong size: clamp the cell into the image.
                int tw = Atlas.ContainsKey(path) ? Mathf.RoundToInt(p.px.width) : tex.width;
                int cx = Mathf.Clamp(x, 0, Mathf.Max(0, tw - 1)), cy = Mathf.Clamp(y, 0, Mathf.Max(0, th - 1));
                int cw = Mathf.Clamp(w, 1, tw - cx), ch = Mathf.Clamp(h, 1, th - cy);
                var rect = new Rect(ox + cx, oy + (th - cy - ch), cw, ch);
                var pivot = new Vector2(Mathf.Clamp01((pivotX - (cx - x)) / cw), Mathf.Clamp01(1f - (pivotY - (cy - y)) / ch));
                return Make(tex, rect, pivot, ppu, path + "#" + x + "," + y);
            });
        }

        private static Sprite Make(Texture2D tex, Rect rect, Vector2 pivot, float ppu, string name)
        {
            var s = Sprite.Create(tex, rect, pivot, ppu, 0, SpriteMeshType.FullRect);
            s.name = name;
            return s;
        }

        // ------------------------------------------------------------------ runtime atlases
        /// <summary>
        /// Packs everything one era needs (shared + era props and decor, its cast, wildlife, gear)
        /// into atlases. Called while the loading veil is up. Safe to call repeatedly.
        /// </summary>
        public static void PackEra(EraDef era, string heroSheet)
        {
            if (era == null || _packedEra == era.id + "|" + heroSheet) return;
            ReleaseAtlases();
            _packedEra = era.id + "|" + heroSheet;

            var main = new List<string>();
            var scenery = new List<string>();
            foreach (var p in PropCatalog.AllProps) if (p.era == "" || p.era == era.id) main.Add("Props/" + p.skin);
            foreach (string s in new[] { "sw_lever_base", "sw_lever_arm", "sw_button", "sw_plate", "sw_gong", "sw_tripwire" }) main.Add("Props/" + s);
            foreach (var a in ActorCatalog.All) if (a.era == era.id) main.Add("Actors/" + a.id);
            main.Add("Actors/" + heroSheet);
            foreach (var w in era.wildlife) main.Add("Wildlife/" + w);
            foreach (var b in Balance.Bows) main.Add("Gear/bow_" + b.id);
            foreach (var a in Balance.Arrows) main.Add("Gear/arrow_" + a.id);
            foreach (string s in new[] { "pickup_focus", "pickup_coin", "pickup_relic", "pickup_boost", "target_marker", "glow", "portal", "flame", "rope", "chain" }) main.Add("Fx/" + s);
            foreach (var d in PropCatalog.AllDecor) if (d.era == "" || d.era == era.id) scenery.Add("Decor/" + d.skin);

            Pack(main, "atlas:" + era.id + ":main");
            Pack(scenery, "atlas:" + era.id + ":scenery");
        }

        private static void Pack(List<string> paths, string name)
        {
            var sources = new List<Texture2D>();
            var names = new List<string>();
            long area = 0;
            foreach (string path in paths)
            {
                var t = Resources.Load<Texture2D>("Art/" + path);
                // Rope and chain tile along their length, so they must stay standalone.
                if (t == null || !t.isReadable || path == "Fx/rope" || path == "Fx/chain") continue;
                sources.Add(t);
                names.Add(path);
                area += (long)(t.width + 4) * (t.height + 4);
            }
            if (sources.Count < 2 || area > (long)MaxAtlas * MaxAtlas * 0.85f) return;

            var atlas = new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = name, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            Rect[] uv = atlas.PackTextures(sources.ToArray(), 2, MaxAtlas, false);
            if (uv == null || uv.Length != sources.Count) { Object.Destroy(atlas); return; }

            // PackTextures silently shrinks textures that do not fit; if that happened, keep the originals.
            for (int i = 0; i < uv.Length; i++)
            {
                if (Mathf.Abs(uv[i].width * atlas.width - sources[i].width) > 1.5f) { Object.Destroy(atlas); return; }
            }
            for (int i = 0; i < uv.Length; i++)
            {
                var px = new Rect(Mathf.Round(uv[i].x * atlas.width), Mathf.Round(uv[i].y * atlas.height), sources[i].width, sources[i].height);
                Atlas[names[i]] = new Packed { atlas = atlas, px = px };
            }
            atlas.Apply(false, true);
            AtlasTextures.Add(atlas);
            // Sprites already cut from the standalone copies (menus) would be left pointing at an
            // unloaded texture: drop them so they are rebuilt from the atlas on next use.
            var stale = new List<string>();
            foreach (var kv in Sprites) if (kv.Value != null && sources.Contains(kv.Value.texture)) stale.Add(kv.Key);
            foreach (string k in stale) { Object.Destroy(Sprites[k]); Sprites.Remove(k); }
            for (int i = 0; i < sources.Count; i++) { Textures.Remove(names[i]); Resources.UnloadAsset(sources[i]); }
        }

        private static void ReleaseAtlases()
        {
            // Sprites cut from atlases die with them.
            var dead = new List<string>();
            foreach (var kv in Sprites)
                if (kv.Value == null || AtlasTextures.Contains(kv.Value.texture)) { if (kv.Value != null) Object.Destroy(kv.Value); dead.Add(kv.Key); }
            foreach (string k in dead) Sprites.Remove(k);
            foreach (var t in AtlasTextures) if (t != null) Object.Destroy(t);
            AtlasTextures.Clear();
            Atlas.Clear();
            _packedEra = null;
        }

        public static int AtlasCount => AtlasTextures.Count;

        // ------------------------------------------------------------------ convenience
        public static Sprite Prop(string skin)
        {
            var info = PropCatalog.Get(skin);
            int w = info != null ? Mathf.RoundToInt(info.size.x * PPU) : 64, h = info != null ? Mathf.RoundToInt(info.size.y * PPU) : 64;
            return Get("Props/" + skin, 0.5f, 0.5f, PPU, w, h);
        }

        public static Sprite Decor(string skin)
        {
            var info = PropCatalog.GetDecor(skin);
            int w = info != null ? Mathf.RoundToInt(info.size.x * PPU) : 64, h = info != null ? Mathf.RoundToInt(info.size.y * PPU) : 64;
            return Get("Decor/" + skin, 0.5f, 0.5f, PPU, w, h);
        }

        public static Sprite Fx(string name, int size = 64) => Get("Fx/" + name, 0.5f, 0.5f, PPU, size, size);
        public static Sprite Ui(string name, int size = 96) => Get("UI/" + name, 0.5f, 0.5f, PPU, size, size);

        /// <summary>
        /// 9-slice UI sprite with a uniform border. <paramref name="border"/>, <paramref name="w"/> and
        /// <paramref name="h"/> are in UI reference pixels; a frame drawn at a multiple of that size (the
        /// menu frames are drawn at 2×) gets the same multiple of pixels per unit, so it lays out the same
        /// and only gets sharper.
        /// </summary>
        public static Sprite UiSliced(string name, int border, int w = 96, int h = 96)
        {
            return Cached("UI9/" + name, () =>
            {
                var t = Tex("UI/" + name, w, h);
                int scale = Mathf.Max(1, Mathf.RoundToInt(t.width / (float)w));
                int b = Mathf.Min(border * scale, Mathf.Min(t.width, t.height) / 2 - 1);
                var s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), PPU * scale, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
                s.name = name;
                return s;
            });
        }
    }
}
