using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using ArrowDynamics.Core;
using UnityEngine;

namespace ArrowDynamics.Game
{
    /// <summary>
    /// All audio is synthesised by Core (SfxBank, MusicBank) rather than shipped as files. This
    /// service renders it on worker threads, caches the PCM on disk so later launches are instant,
    /// and plays it: pooled one-shots with per-sound rate limiting, controllable loops, and
    /// cross-faded music that ducks and filters while time is slowed.
    /// </summary>
    public sealed class AudioService : MonoBehaviour
    {
        private const string CacheVersion = "v4";
        private const int Voices = 18;

        public sealed class LoopHandle
        {
            internal AudioSource source;
            internal float targetVolume;
            public float volume = 1f;
            public float pitch = 1f;
            public bool Playing => source != null && source.isPlaying;
        }

        private struct Rendered { public string key; public float[] samples; public int rate; public int channels; }

        private readonly Dictionary<Sfx, AudioClip[]> _sfx = new Dictionary<Sfx, AudioClip[]>();
        private readonly Dictionary<string, AudioClip> _music = new Dictionary<string, AudioClip>();
        private readonly Dictionary<string, AudioClip> _stings = new Dictionary<string, AudioClip>();
        private readonly HashSet<string> _musicPending = new HashSet<string>();
        private readonly ConcurrentQueue<Rendered> _ready = new ConcurrentQueue<Rendered>();
        private readonly Dictionary<Sfx, float> _lastPlayed = new Dictionary<Sfx, float>();
        private readonly Dictionary<Sfx, int> _lastVariant = new Dictionary<Sfx, int>();
        private readonly List<LoopHandle> _loops = new List<LoopHandle>();
        private readonly System.Random _random = new System.Random(12345);

        private AudioSource[] _voices;
        private int _nextVoice;
        private AudioSource _musicA, _musicB, _stingSource;
        private AudioLowPassFilter _lowPassA, _lowPassB;
        private bool _aIsCurrent = true;
        private string _wantMusic, _playingMusic;
        private float _musicFade = 1f;
        private float _focus;
        private float _cinema;
        private float _duck;
        private string _cacheDir;
        private int _sfxTotal, _sfxDone;
        private volatile bool _sfxRenderFinished;

        public float SfxVolume = 0.9f;
        public float MusicVolume = 0.7f;
        /// <summary>0..1 progress of the initial sound-effect render (drives the splash loading bar).</summary>
        public float Progress => _sfxTotal == 0 ? 0f : Mathf.Clamp01(_sfxDone / (float)_sfxTotal);
        public bool Ready => _sfxTotal > 0 && _sfxDone >= _sfxTotal;

        private void Awake()
        {
            _cacheDir = Path.Combine(Application.temporaryCachePath, "audio");
            _voices = new AudioSource[Voices];
            for (int i = 0; i < Voices; i++)
            {
                _voices[i] = transform.Child("voice" + i).AddComponent<AudioSource>();
                _voices[i].playOnAwake = false;
                _voices[i].spatialBlend = 0f;
            }
            _musicA = MakeMusicSource("musicA", out _lowPassA);
            _musicB = MakeMusicSource("musicB", out _lowPassB);
            _stingSource = transform.Child("sting").AddComponent<AudioSource>();
            _stingSource.playOnAwake = false;
        }

        private AudioSource MakeMusicSource(string name, out AudioLowPassFilter lowPass)
        {
            var go = transform.Child(name);
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false; s.loop = true; s.volume = 0f; s.priority = 0;
            lowPass = go.AddComponent<AudioLowPassFilter>();
            lowPass.cutoffFrequency = 22000f;
            return s;
        }

        // ------------------------------------------------------------------ rendering
        /// <summary>Kicks off the background render of every sound effect and the stings.</summary>
        public void Begin()
        {
            var jobs = new List<KeyValuePair<Sfx, int>>();
            foreach (Sfx s in Enum.GetValues(typeof(Sfx)))
            {
                int n = Mathf.Clamp(SfxBank.Variants(s), 1, 4);
                _sfx[s] = new AudioClip[n];
                for (int v = 0; v < n; v++) jobs.Add(new KeyValuePair<Sfx, int>(s, v));
            }
            string[] stings = { "victory", "defeat", "era_complete", "boss_intro" };
            _sfxTotal = jobs.Count + stings.Length;
            string dir = _cacheDir;

            Task.Run(() =>
            {
                try
                {
                    Directory.CreateDirectory(dir);
                    foreach (var job in jobs)
                    {
                        string key = "sfx|" + (int)job.Key + "|" + job.Value;
                        string file = Path.Combine(dir, CacheVersion + "_sfx_" + job.Key + "_" + job.Value + ".pcm");
                        float[] data = ReadCache(file) ?? WriteCache(file, Safe(() => SfxBank.Render(job.Key, job.Value)));
                        _ready.Enqueue(new Rendered { key = key, samples = data, rate = SfxBank.SampleRate, channels = 1 });
                    }
                    foreach (string id in stings)
                    {
                        string file = Path.Combine(dir, CacheVersion + "_sting_" + id + ".pcm");
                        float[] data = ReadCache(file) ?? WriteCache(file, Safe(() => MusicBank.RenderSting(id)));
                        _ready.Enqueue(new Rendered { key = "sting|" + id, samples = data, rate = SfxBank.SampleRate, channels = 1 });
                    }
                }
                catch (Exception e) { Debug.LogError("[Audio] Render thread failed: " + e); }
                finally { _sfxRenderFinished = true; }
            });
        }

        private static float[] Safe(Func<float[]> render)
        {
            try
            {
                var d = render();
                return d != null && d.Length > 0 ? d : new float[256];
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Audio] A sound failed to render and will be silent: " + e.Message);
                return new float[256];
            }
        }

        private static float[] ReadCache(string file)
        {
            try
            {
                if (!File.Exists(file)) return null;
                byte[] bytes = File.ReadAllBytes(file);
                if (bytes.Length < 4 || (bytes.Length & 1) != 0) return null;
                var data = new float[bytes.Length / 2];
                for (int i = 0; i < data.Length; i++) data[i] = (short)(bytes[i * 2] | (bytes[i * 2 + 1] << 8)) / 32767f;
                return data;
            }
            catch (Exception) { return null; }
        }

        private static float[] WriteCache(string file, float[] data)
        {
            try
            {
                var bytes = new byte[data.Length * 2];
                for (int i = 0; i < data.Length; i++)
                {
                    float f = data[i];
                    if (float.IsNaN(f)) f = 0f;
                    short s = (short)(Mathf.Clamp(f, -1f, 1f) * 32767f);
                    bytes[i * 2] = (byte)(s & 0xFF);
                    bytes[i * 2 + 1] = (byte)((s >> 8) & 0xFF);
                }
                File.WriteAllBytes(file, bytes);
            }
            catch (Exception) { /* cache is best-effort */ }
            return data;
        }

        private static string MusicKey(string id, bool intense) => id + (intense ? "+" : "");

        private void RequestMusic(string id, bool intense)
        {
            string key = MusicKey(id, intense);
            if (_music.ContainsKey(key) || !_musicPending.Add(key)) return;
            string dir = _cacheDir;
            Task.Run(() =>
            {
                try
                {
                    Directory.CreateDirectory(dir);
                    string file = Path.Combine(dir, CacheVersion + "_music_" + id + (intense ? "_x" : "") + ".pcm");
                    float[] data = ReadCache(file);
                    int rate = 32000, channels = 2;
                    if (data == null)
                    {
                        var track = MusicBank.Render(id, intense, rate);
                        data = WriteCache(file, track.samples);
                        rate = track.sampleRate; channels = track.channels;
                    }
                    _ready.Enqueue(new Rendered { key = "music|" + key, samples = data, rate = rate, channels = channels });
                }
                catch (Exception e)
                {
                    Debug.LogWarning("[Audio] Music '" + key + "' failed to render: " + e.Message);
                    _ready.Enqueue(new Rendered { key = "music|" + key, samples = new float[64], rate = 32000, channels = 2 });
                }
            });
        }

        private void DrainReady()
        {
            // A few clips per frame keeps clip creation off any single frame's budget.
            for (int n = 0; n < 6 && _ready.TryDequeue(out var r); n++)
            {
                string[] k = r.key.Split('|');
                int frames = Mathf.Max(1, r.samples.Length / r.channels);
                var clip = AudioClip.Create(r.key, frames, r.channels, r.rate, false);
                clip.SetData(r.samples, 0);
                if (k[0] == "sfx")
                {
                    _sfx[(Sfx)int.Parse(k[1])][int.Parse(k[2])] = clip;
                    _sfxDone++;
                }
                else if (k[0] == "sting") { _stings[k[1]] = clip; _sfxDone++; }
                else if (k[0] == "music") { _music[k[1]] = clip; _musicPending.Remove(k[1]); }
            }
            if (_sfxRenderFinished && _ready.IsEmpty && _sfxDone < _sfxTotal) _sfxDone = _sfxTotal; // never hang the splash
        }

        // ------------------------------------------------------------------ one-shots
        /// <summary>Plays a sound effect. Identical sounds within a few milliseconds are merged.</summary>
        public void Play(Sfx sfx, float volume = 1f, float pitch = 1f, float pan = 0f, int variant = -1)
        {
            if (!_sfx.TryGetValue(sfx, out var clips) || SfxVolume <= 0.001f) return;
            float now = Time.unscaledTime;
            if (_lastPlayed.TryGetValue(sfx, out float last) && now - last < 0.045f) return;
            _lastPlayed[sfx] = now;

            if (variant < 0 || variant >= clips.Length)
            {
                variant = _random.Next(clips.Length);
                if (clips.Length > 1 && _lastVariant.TryGetValue(sfx, out int prev) && prev == variant) variant = (variant + 1) % clips.Length;
            }
            _lastVariant[sfx] = variant;
            var clip = clips[variant];
            if (clip == null) return;

            var v = _voices[_nextVoice];
            _nextVoice = (_nextVoice + 1) % _voices.Length;
            v.Stop();
            v.clip = clip;
            v.loop = false;
            v.volume = Mathf.Clamp01(volume) * SfxVolume;
            // Slow motion drags pitch down with it; a little random detune keeps repeats from sounding stamped.
            v.pitch = pitch * Mathf.Lerp(1f, 0.62f, Muffle) * (1f + ((float)_random.NextDouble() - 0.5f) * 0.06f);
            v.panStereo = Mathf.Clamp(pan, -1f, 1f);
            v.Play();
        }

        /// <summary>Plays a sound positioned in the world: panned and attenuated relative to the camera.</summary>
        public void PlayAt(Sfx sfx, Vector2 world, float volume = 1f, float pitch = 1f)
        {
            var cam = Camera.main;
            if (cam == null) { Play(sfx, volume, pitch); return; }
            Vector2 c = cam.transform.position;
            float half = cam.orthographicSize * cam.aspect;
            float dx = (world.x - c.x) / Mathf.Max(1f, half);
            float dist = Vector2.Distance(world, c) / Mathf.Max(1f, half * 2.4f);
            float att = Mathf.Clamp01(1.15f - dist);
            if (att <= 0.02f) return;
            Play(sfx, volume * att, pitch, Mathf.Clamp(dx * 0.7f, -0.9f, 0.9f));
        }

        public void Sting(string id, float volume = 1f)
        {
            if (!_stings.TryGetValue(id, out var clip) || clip == null) return;
            _stingSource.Stop();
            _stingSource.clip = clip;
            _stingSource.volume = volume * Mathf.Max(SfxVolume, MusicVolume);
            _stingSource.Play();
            _duck = 1f;
        }

        // ------------------------------------------------------------------ loops
        public LoopHandle StartLoop(Sfx sfx, float volume = 1f)
        {
            var h = new LoopHandle { volume = volume };
            var src = transform.Child("loop:" + sfx).AddComponent<AudioSource>();
            src.playOnAwake = false; src.loop = true; src.volume = 0f;
            h.source = src;
            _loops.Add(h);
            if (_sfx.TryGetValue(sfx, out var clips) && clips[0] != null) { src.clip = clips[0]; src.Play(); }
            return h;
        }

        public void StopLoop(LoopHandle h)
        {
            if (h == null || h.source == null) return;
            _loops.Remove(h);
            Destroy(h.source.gameObject);
            h.source = null;
        }

        // ------------------------------------------------------------------ music
        /// <summary>Cross-fades to a track ("menu" or an era id). Null fades music out.</summary>
        public void PlayMusic(string id, bool intense = false)
        {
            _wantMusic = id == null ? null : MusicKey(id, intense);
            if (id != null) RequestMusic(id, intense);
        }

        /// <summary>Warms a track in the background so the cross-fade to it is immediate later.</summary>
        public void Preload(string id, bool intense = false) => RequestMusic(id, intense);

        /// <summary>0 = normal time, 1 = fully focused: muffles the score and drops effect pitch.</summary>
        public void SetFocus(float amount) => _focus = Mathf.Clamp01(amount);

        /// <summary>
        /// 0..1 how far a directed moment (kill-cam, closing shot) pulls the mix under, the same way
        /// focus does. The deeper of the two wins.
        /// </summary>
        public void SetCinema(float amount) => _cinema = Mathf.Clamp01(amount);

        private float Muffle => Mathf.Max(_focus, _cinema);

        private void Update()
        {
            DrainReady();
            float dt = Time.unscaledDeltaTime;
            _duck = Mathf.MoveTowards(_duck, 0f, dt * 0.35f);

            if (_wantMusic != _playingMusic)
            {
                if (_wantMusic == null) _playingMusic = null;
                else if (_music.TryGetValue(_wantMusic, out var clip) && clip != null)
                {
                    var next = _aIsCurrent ? _musicB : _musicA;
                    next.clip = clip;
                    next.volume = 0f;
                    next.Play();
                    _aIsCurrent = !_aIsCurrent;
                    _playingMusic = _wantMusic;
                    _musicFade = 0f;
                }
            }

            _musicFade = Mathf.MoveTowards(_musicFade, 1f, dt / 1.6f);
            var cur = _aIsCurrent ? _musicA : _musicB;
            var old = _aIsCurrent ? _musicB : _musicA;
            float muffle = Muffle;
            float master = MusicVolume * 0.8f * (1f - 0.6f * _duck) * (1f - 0.25f * muffle);
            cur.volume = _playingMusic == null ? Mathf.MoveTowards(cur.volume, 0f, dt) : master * _musicFade;
            old.volume = Mathf.MoveTowards(old.volume, 0f, dt * MusicVolume / 1.6f + 0.0005f);
            if (old.volume <= 0.001f && old.isPlaying) old.Stop();
            if (_playingMusic == null && cur.volume <= 0.001f && cur.isPlaying) cur.Stop();

            float cutoff = Mathf.Lerp(22000f, 900f, muffle * muffle);
            _lowPassA.cutoffFrequency = Mathf.Lerp(_lowPassA.cutoffFrequency, cutoff, U.Damp(10f, dt));
            _lowPassB.cutoffFrequency = _lowPassA.cutoffFrequency;
            float musicPitch = Mathf.Lerp(1f, 0.94f, muffle);
            cur.pitch = Mathf.Lerp(cur.pitch, musicPitch, U.Damp(8f, dt));

            for (int i = 0; i < _loops.Count; i++)
            {
                var h = _loops[i];
                if (h.source == null) continue;
                h.source.volume = Mathf.Lerp(h.source.volume, Mathf.Clamp01(h.volume) * SfxVolume, U.Damp(14f, dt));
                h.source.pitch = Mathf.Clamp(h.pitch, 0.2f, 3f);
            }
        }

        public void ApplySettings(SettingsData s)
        {
            SfxVolume = s.sfx;
            MusicVolume = s.music;
        }

        /// <summary>Silences everything immediately when the app loses focus.</summary>
        public void SetPaused(bool paused) => AudioListener.pause = paused;
    }
}
