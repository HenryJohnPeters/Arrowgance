using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using ArrowDynamics.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace ArrowDynamics.Game
{
    /// <summary>One captured shot: low-resolution RGB565 frames, ready to play back or encode.</summary>
    public sealed class ReplayClip
    {
        public int width, height, fps;
        public readonly List<ushort[]> frames = new List<ushort[]>();
        public int score;
        public string missionTitle;
        public float Seconds => fps > 0 ? frames.Count / (float)fps : 0f;
    }

    /// <summary>
    /// Records every shot through a second, low-resolution camera that mirrors the main one, keeps
    /// the highest-scoring shot of the attempt, and can turn it into an animated GIF for sharing.
    /// Capture uses asynchronous GPU read-back where the device supports it so it never stalls a
    /// frame; older devices fall back to a synchronous read at a lower rate.
    /// </summary>
    public sealed class ReplayRecorder : MonoBehaviour
    {
        public const int Width = 360;
        public const int Fps = 15;
        private const int MaxFrames = Fps * 9;

        private Camera _cam;
        private RenderTexture _rt;
        private Texture2D _cpuTex;
        private ReplayClip _current, _best;
        private bool _recording;
        private float _next;
        private int _pending;
        private int _height;
        private bool _async;
        private Level _level;
        // Frame buffers from discarded shots are reused: a fresh 140 KB array fifteen times a second
        // is a steady stream of garbage for a phone's collector during exactly the moments that matter.
        private readonly Stack<ushort[]> _spare = new Stack<ushort[]>();
        private const int MaxSpare = Fps * 4;

        public ReplayClip Best => _best;
        public bool HasReplay => _best != null && _best.frames.Count > Fps;

        public void Bind(Level level)
        {
            _level = level;
            float aspect = Mathf.Clamp((float)Screen.width / Mathf.Max(1, Screen.height), 1.3f, 2.4f);
            _height = Mathf.RoundToInt(Width / aspect) & ~1;
            _rt = new RenderTexture(Width, _height, 16, RenderTextureFormat.ARGB32) { name = "replay", antiAliasing = 1 };
            var go = new GameObject("ReplayCamera");
            go.transform.SetParent(transform, false);
            _cam = go.AddComponent<Camera>();
            _cam.enabled = false;
            _cam.orthographic = true;
            _cam.targetTexture = _rt;
            _cam.clearFlags = CameraClearFlags.SolidColor;
            _cam.backgroundColor = Game.Cam.Cam.backgroundColor;
            _cam.allowHDR = false;
            _cam.allowMSAA = false;
            _async = SystemInfo.supportsAsyncGPUReadback;
            if (!_async) _cpuTex = new Texture2D(Width, _height, TextureFormat.RGB24, false);
        }

        /// <summary>Kept for symmetry with the session; the replay camera follows the main camera, so nothing to do.</summary>
        public void Track(Transform t) { }

        public void BeginShot()
        {
            if (_cam == null) return;
            _current = new ReplayClip { width = Width, height = _height, fps = Fps, missionTitle = _level != null ? _level.def.title : "" };
            _recording = true;
            _next = 0f;
        }

        public void EndShot(int scoreDelta)
        {
            if (!_recording || _current == null) return;
            _recording = false;
            _current.score = scoreDelta;
            if (_current.frames.Count > Fps && (_best == null || scoreDelta >= _best.score)) { Recycle(_best); _best = _current; }
            else Recycle(_current);
            _current = null;
        }

        private ushort[] Rent()
        {
            int n = Width * _height;
            while (_spare.Count > 0)
            {
                var a = _spare.Pop();
                if (a != null && a.Length == n) return a;
            }
            return new ushort[n];
        }

        private void Recycle(ReplayClip clip)
        {
            if (clip == null) return;
            ushort[] last = null;
            for (int i = 0; i < clip.frames.Count && _spare.Count < MaxSpare; i++)
            {
                var f = clip.frames[i];
                if (f == last) continue; // the synchronous path stores each frame twice
                _spare.Push(f);
                last = f;
            }
            clip.frames.Clear();
        }

        private void LateUpdate()
        {
            if (!_recording || _current == null || _cam == null) return;
            if (_current.frames.Count + _pending >= MaxFrames) return;
            _next -= Time.unscaledDeltaTime;
            if (_next > 0f) return;
            _next = (_async ? 1f : 2f) / Fps;

            var main = Game.Cam.Cam;
            _cam.transform.SetPositionAndRotation(main.transform.position, main.transform.rotation);
            _cam.orthographicSize = main.orthographicSize;
            _cam.aspect = (float)Width / _height;
            _cam.cullingMask = main.cullingMask;
            _cam.Render();

            var clip = _current;
            if (_async)
            {
                _pending++;
                AsyncGPUReadback.Request(_rt, 0, TextureFormat.RGBA32, req =>
                {
                    _pending--;
                    if (req.hasError || clip == null) return;
                    var data = req.GetData<byte>();
                    var px = Rent();
                    for (int i = 0, j = 0; i < px.Length; i++, j += 4)
                        px[i] = (ushort)(((data[j] >> 3) << 11) | ((data[j + 1] >> 2) << 5) | (data[j + 2] >> 3));
                    clip.frames.Add(px);
                });
            }
            else
            {
                var prev = RenderTexture.active;
                RenderTexture.active = _rt;
                _cpuTex.ReadPixels(new Rect(0, 0, Width, _height), 0, 0, false);
                RenderTexture.active = prev;
                var raw = _cpuTex.GetRawTextureData<byte>();
                var px = Rent();
                for (int i = 0, j = 0; i < px.Length; i++, j += 3)
                    px[i] = (ushort)(((raw[j] >> 3) << 11) | ((raw[j + 1] >> 2) << 5) | (raw[j + 2] >> 3));
                clip.frames.Add(px);
                clip.frames.Add(px); // keep playback speed right at half the capture rate
            }
        }

        private void OnDestroy()
        {
            if (_rt != null) { _rt.Release(); Destroy(_rt); }
            if (_cpuTex != null) Destroy(_cpuTex);
        }

        // ------------------------------------------------------------------ export
        /// <summary>Encodes a clip to a GIF on a worker thread; the callback receives the file path, or null on failure.</summary>
        public static void ExportGif(ReplayClip clip, Action<string> done)
        {
            if (clip == null || clip.frames.Count == 0) { done?.Invoke(null); return; }
            string dir = Path.Combine(Application.persistentDataPath, "replays");
            string file = Path.Combine(dir, "arrow-dynamics-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".gif");
            var frames = clip.frames.ToArray();
            int w = clip.width, h = clip.height, delay = Mathf.RoundToInt(100f / clip.fps);
            Task.Run(() =>
            {
                try
                {
                    Directory.CreateDirectory(dir);
                    // Keep only the newest few replays on disk.
                    var old = Directory.GetFiles(dir, "*.gif");
                    Array.Sort(old);
                    for (int i = 0; i < old.Length - 4; i++) File.Delete(old[i]);
                    using (var fs = new FileStream(file, FileMode.Create, FileAccess.Write))
                    {
                        var gif = new GifEncoder(fs, w, h);
                        var idx = new byte[w * h];
                        foreach (var f in frames)
                        {
                            GifEncoder.Quantise565(f, idx, w, h);
                            gif.AddFrame(idx, delay);
                        }
                        gif.Finish();
                    }
                    return file;
                }
                catch (Exception e)
                {
                    Debug.LogWarning("[Replay] GIF export failed: " + e.Message);
                    return null;
                }
            }).ContinueWith(t => MainThread.Post(() => done?.Invoke(t.Result)));
        }
    }

    /// <summary>Runs callbacks from worker threads on the main thread.</summary>
    public sealed class MainThread : MonoBehaviour
    {
        private static readonly Queue<Action> Queue = new Queue<Action>();
        private static MainThread _i;

        public static void Post(Action a)
        {
            lock (Queue) Queue.Enqueue(a);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            if (_i != null) return;
            var go = new GameObject("MainThread");
            DontDestroyOnLoad(go);
            _i = go.AddComponent<MainThread>();
        }

        private void Update()
        {
            while (true)
            {
                Action a;
                lock (Queue) { if (Queue.Count == 0) return; a = Queue.Dequeue(); }
                try { a(); } catch (Exception e) { Debug.LogException(e); }
            }
        }
    }
}
