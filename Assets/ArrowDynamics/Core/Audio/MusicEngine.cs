using System;
using System.Collections.Generic;
using System.Globalization;

namespace ArrowDynamics.Core
{
    // A small tracker-style sequencer: a Song holds a chord timeline and Parts; each Part is an instrument plus note events written
    // in a compact text notation; Render mixes every part into a stereo bus with echo and reverb sends, then EQ, normalisation and a
    // soft limiter. In loop mode every write wraps modulo the loop length and the effects are pre-rolled over the end of the loop, so
    // release and echo tails land at the start and the seam is continuous. Everything is built fresh per render: no shared state.

    /// <summary>One scheduled note. Step and Len are grid steps; Offset is extra seconds (strums, flams).</summary>
    internal struct MNote
    {
        public double Step, Len, Midi, Offset;
        public float Vel, Bend;
    }

    /// <summary>A parsed chord symbol such as "Dm7", "Bb/D", "F#m7b5" or "E7b9".</summary>
    internal sealed class MChord
    {
        public int Root, Bass;
        public int[] Tones;
        public int Third = 4, Fifth = 7, Seventh = 10, Ninth = 14;

        public static MChord Parse(string s)
        {
            int i = 0;
            var c = new MChord { Root = MusicText.ParsePc(s, ref i) };
            string q = s.Substring(i);
            int slash = q.IndexOf('/');
            c.Bass = c.Root;
            if (slash >= 0)
            {
                int j = 0;
                c.Bass = MusicText.ParsePc(q.Substring(slash + 1), ref j);
                q = q.Substring(0, slash);
            }
            switch (q)
            {
                case "": c.Tones = new[] { 0, 4, 7 }; c.Seventh = 11; break;
                case "m": c.Tones = new[] { 0, 3, 7 }; c.Third = 3; break;
                case "7": c.Tones = new[] { 0, 4, 7, 10 }; break;
                case "maj7": c.Tones = new[] { 0, 4, 7, 11 }; c.Seventh = 11; break;
                case "m7": c.Tones = new[] { 0, 3, 7, 10 }; c.Third = 3; break;
                case "mM7": c.Tones = new[] { 0, 3, 7, 11 }; c.Third = 3; c.Seventh = 11; break;
                case "m7b5": c.Tones = new[] { 0, 3, 6, 10 }; c.Third = 3; c.Fifth = 6; break;
                case "dim": c.Tones = new[] { 0, 3, 6 }; c.Third = 3; c.Fifth = 6; c.Seventh = 9; break;
                case "dim7": c.Tones = new[] { 0, 3, 6, 9 }; c.Third = 3; c.Fifth = 6; c.Seventh = 9; break;
                case "sus4": c.Tones = new[] { 0, 5, 7 }; c.Third = 5; break;
                case "sus2": c.Tones = new[] { 0, 2, 7 }; c.Third = 2; break;
                case "7sus4": c.Tones = new[] { 0, 5, 7, 10 }; c.Third = 5; break;
                case "6": c.Tones = new[] { 0, 4, 7, 9 }; c.Seventh = 9; break;
                case "m6": c.Tones = new[] { 0, 3, 7, 9 }; c.Third = 3; c.Seventh = 9; break;
                case "9": c.Tones = new[] { 0, 4, 7, 10, 14 }; break;
                case "m9": c.Tones = new[] { 0, 3, 7, 10, 14 }; c.Third = 3; break;
                case "maj9": c.Tones = new[] { 0, 4, 7, 11, 14 }; c.Seventh = 11; break;
                case "add9": c.Tones = new[] { 0, 4, 7, 14 }; c.Seventh = 11; break;
                case "madd9": c.Tones = new[] { 0, 3, 7, 14 }; c.Third = 3; break;
                case "5": c.Tones = new[] { 0, 7 }; c.Third = 7; break;
                case "aug": c.Tones = new[] { 0, 4, 8 }; c.Fifth = 8; break;
                case "7b9": c.Tones = new[] { 0, 4, 7, 10, 13 }; c.Ninth = 13; break;
                case "7#9": c.Tones = new[] { 0, 4, 7, 10, 15 }; c.Ninth = 15; break;
                default: throw new FormatException("Unknown chord quality '" + q + "' in '" + s + "'");
            }
            return c;
        }

        /// <summary>Semitones above the root for a chord degree 1..9 (1 root, 3 third, 5 fifth, 7 seventh, 8 octave, 9 ninth...).</summary>
        public int Degree(int d)
        {
            switch (d)
            {
                case 1: return 0;
                case 2: return Ninth - 12;
                case 3: return Third;
                case 4: return 5;
                case 5: return Fifth;
                case 6: return 9;
                case 7: return Seventh;
                case 8: return 12;
                default: return Ninth;
            }
        }
    }

    internal static class MusicText
    {
        /// <summary>Parses a pitch class (C, F#, Bb...) at s[i], advancing i.</summary>
        public static int ParsePc(string s, ref int i)
        {
            int pc;
            switch (s[i])
            {
                case 'C': pc = 0; break;
                case 'D': pc = 2; break;
                case 'E': pc = 4; break;
                case 'F': pc = 5; break;
                case 'G': pc = 7; break;
                case 'A': pc = 9; break;
                case 'B': pc = 11; break;
                default: throw new FormatException("Bad note name '" + s + "'");
            }
            i++;
            if (i < s.Length && s[i] == '#') { pc++; i++; }
            else if (i < s.Length && s[i] == 'b') { pc--; i++; }
            return (pc + 12) % 12;
        }

        /// <summary>"C4" = 60, "Bb3" = 58, "F#5" = 78.</summary>
        public static int ParseNote(string s)
        {
            int i = 0;
            int pc = ParsePc(s, ref i);
            // Cb/B# style spellings cross the octave boundary
            int raw = s[0] == 'C' && i > 1 && s[1] == 'b' ? -1 : (s[0] == 'B' && i > 1 && s[1] == '#' ? 12 : pc);
            int oct = int.Parse(s.Substring(i), CultureInfo.InvariantCulture);
            return (oct + 1) * 12 + raw;
        }

        public static string Rep(int n, string s)
        {
            var b = new System.Text.StringBuilder();
            for (int i = 0; i < n; i++) b.Append(s).Append(' ');
            return b.ToString();
        }
    }

    /// <summary>One instrument line in a song.</summary>
    internal sealed class Part
    {
        public readonly Song Song;
        public readonly Inst Inst;
        /// <summary>Level in dBFS of the part's RMS while it plays (the mixer gain-stages each part to this before the master).</summary>
        public double Level = -20;
        public double Pan, Echo, Verb, WidthMs, Strum, Legato = 1.0, Humanize = -1;
        public int Center = 60, Voices = 4;
        /// <summary>Semitones added to every note this part writes (for doublings).</summary>
        public int Shift;
        public readonly List<MNote> Notes = new List<MNote>();
        private double _cursor;
        private int[] _prevVoicing;

        public Part(Song song, Inst inst) { Song = song; Inst = inst; }

        public Part At(double bar) { _cursor = bar * Song.StepsPerBar; return this; }

        public double Cursor => _cursor;

        private void CheckBar(string context)
        {
            double b = _cursor / Song.StepsPerBar;
            if (Math.Abs(b - Math.Round(b)) > 1e-6)
                throw new FormatException("Bar line at step " + _cursor + " is not on a bar boundary near '" + context + "'");
        }

        public void Add(double step, double len, double midi, float vel, double offset = 0, float bend = 0)
        {
            Notes.Add(new MNote { Step = step, Len = len, Midi = midi, Vel = vel, Offset = offset, Bend = bend });
        }

        private int NearCenter(int pc)
        {
            int diff = ((pc - Center) % 12 + 12) % 12;
            if (diff > 5) diff -= 12;
            return Center + diff;
        }

        /// <summary>
        /// Writes notes at the cursor. Tokens (whitespace separated): note names (C4, Bb3, F#5), chord degrees relative to the chord
        /// at that step (1 3 5 7 8 9, with ^ or _ for an octave up or down), x for the whole chord voiced near Center, . rest,
        /// - hold, | bar check. ":n" sets the length in steps; suffix ! accent, ' ghost, ~ scoop up from a semitone below,
        /// * roll (repeated half-steps, crescendo).
        /// </summary>
        public Part N(string s)
        {
            int groupStart = 0, groupCount = 0;
            foreach (string tok in s.Replace("|", " | ").Split((char[])null, StringSplitOptions.RemoveEmptyEntries))
            {
                if (tok == "|") { CheckBar(s); continue; }
                string t = tok;
                float vel = 0.78f, bend = 0;
                bool roll = false;
                while (t.Length > 1)
                {
                    char c = t[t.Length - 1];
                    if (c == '!') vel = 1f;
                    else if (c == '\'') vel = 0.5f;
                    else if (c == '~') bend = -1f;
                    else if (c == '*') roll = true;
                    else break;
                    t = t.Substring(0, t.Length - 1);
                }
                double len = 1;
                int colon = t.IndexOf(':');
                if (colon >= 0)
                {
                    len = double.Parse(t.Substring(colon + 1), CultureInfo.InvariantCulture);
                    t = t.Substring(0, colon);
                }
                char h = t[0];
                if (h == '.') { _cursor += len; groupCount = 0; continue; }
                if (h == '-')
                {
                    for (int k = groupStart; k < groupStart + groupCount; k++)
                    {
                        var e = Notes[k];
                        e.Len += len;
                        Notes[k] = e;
                    }
                    _cursor += len;
                    continue;
                }
                groupStart = Notes.Count;
                var chord = Song.ChordAt(_cursor);
                if (h == 'x')
                {
                    int[] v = Voice(chord);
                    for (int k = 0; k < v.Length; k++) Emit(v[k], len, vel, bend, roll, Strum * k);
                }
                else if (h >= '1' && h <= '9')
                {
                    int d = h - '0';
                    int midi = d == 1 ? NearCenter(chord.Bass) : NearCenter(chord.Root) + chord.Degree(d);
                    for (int k = 1; k < t.Length; k++)
                    {
                        if (t[k] == '^') midi += 12;
                        else if (t[k] == '_') midi -= 12;
                        else throw new FormatException("Bad degree token '" + tok + "'");
                    }
                    Emit(midi, len, vel, bend, roll, 0);
                }
                else Emit(MusicText.ParseNote(t), len, vel, bend, roll, 0);
                groupCount = Notes.Count - groupStart;
                _cursor += len;
            }
            return this;
        }

        private void Emit(int midi, double len, float vel, float bend, bool roll, double offset)
        {
            midi += Shift;
            if (!roll) { Add(_cursor, len, midi, vel, offset, bend); return; }
            int n = Math.Max(1, (int)Math.Round(len * 2));
            for (int i = 0; i < n; i++)
            {
                double u = n == 1 ? 1 : (double)i / (n - 1);
                Add(_cursor + i * 0.5, 0.5, midi, (float)(vel * (0.42 + 0.58 * u)), offset);
            }
        }

        /// <summary>Close voicing of the chord near Center, moving as little as possible from the previous voicing.</summary>
        private int[] Voice(MChord c)
        {
            var pcs = new List<int>();
            for (int k = 0; k < c.Tones.Length; k++)
            {
                int pc = (c.Root + c.Tones[k]) % 12;
                if (!pcs.Contains(pc)) pcs.Add(pc);
            }
            if (pcs.Count > Voices && pcs.Count > 3) pcs.Remove((c.Root + c.Fifth) % 12);
            while (pcs.Count > Voices) pcs.RemoveAt(pcs.Count - 1);
            int[] best = null;
            double bestScore = double.MaxValue;
            for (int low = Center - 7; low <= Center + 4; low++)
            {
                int lpc = ((low % 12) + 12) % 12;
                int at = pcs.IndexOf(lpc);
                if (at < 0) continue;
                var v = new int[pcs.Count];
                v[0] = low;
                for (int k = 1; k < v.Length; k++)
                {
                    int pc = pcs[(at + k) % pcs.Count];
                    int m = v[k - 1] + 1;
                    while (((m % 12) + 12) % 12 != pc) m++;
                    v[k] = m;
                }
                double score = 0;
                if (_prevVoicing != null && _prevVoicing.Length == v.Length)
                    for (int k = 0; k < v.Length; k++) score += Math.Abs(v[k] - _prevVoicing[k]);
                double mean = 0;
                for (int k = 0; k < v.Length; k++) mean += v[k];
                score += 0.35 * Math.Abs(mean / v.Length - Center);
                if (score < bestScore) { bestScore = score; best = v; }
            }
            _prevVoicing = best;
            return best;
        }

        /// <summary>
        /// Drum lane: one character per step. x hit, X accent, o ghost, f flam, r two hits, R four (buzz roll),
        /// 3 three (triplet), . rest; spaces ignored; | bar check.
        /// </summary>
        public Part D(string s)
        {
            foreach (char c in s)
            {
                switch (c)
                {
                    case ' ': continue;
                    case '|': CheckBar(s); continue;
                    case '.': break;
                    case 'x': Add(_cursor, 1, 60, 0.78f); break;
                    case 'X': Add(_cursor, 1, 60, 1f); break;
                    case 'o': Add(_cursor, 1, 60, 0.45f); break;
                    case 'f': Add(_cursor, 1, 60, 0.4f, -0.022); Add(_cursor, 1, 60, 0.85f); break;
                    case 'r': Add(_cursor, 0.5, 60, 0.7f); Add(_cursor + 0.5, 0.5, 60, 0.55f); break;
                    case 'R': for (int k = 0; k < 4; k++) Add(_cursor + k * 0.25, 0.25, 60, 0.45f + 0.08f * k); break;
                    case '3': for (int k = 0; k < 3; k++) Add(_cursor + k / 3.0, 1 / 3.0, 60, 0.6f + 0.1f * k); break;
                    default: throw new FormatException("Bad drum char '" + c + "' in '" + s + "'");
                }
                _cursor++;
            }
            return this;
        }
    }

    internal sealed class Song
    {
        public readonly int Sr;
        public readonly uint Seed;
        public double Bpm;
        public int Spb, Bpb, Bars;
        /// <summary>Share of each step pair given to the first step: 0.5 straight, 0.667 triplet shuffle.</summary>
        public double Swing = 0.5;
        public bool Loop = true;
        public double TailSec = 2.5;
        public double Humanize = 0.004;

        public double EchoStepsL = 3, EchoStepsR = 4, EchoFb = 0.32, EchoTone = 2600, EchoHp = 280;
        public double VerbSize = 1.0, VerbFb = 0.8, VerbDamp = 0.35, EchoToVerb = 0.3;
        public double TargetRms = 0.125, Ceiling = 0.89, Knee = 0.6;
        public double AirDb = -2.5, AirHz = 5500, LowDb = 1.0, LowHz = 160, Lowpass = 11500, Highpass = 32;

        private readonly List<Part> _parts = new List<Part>();
        private int _chordBar;
        private readonly List<Action<float[], int>> _post = new List<Action<float[], int>>();

        public Song(int sr, uint seed, double bpm, int spb, int bpb, int bars)
        {
            Sr = sr; Seed = seed; Bpm = bpm; Spb = spb; Bpb = bpb; Bars = bars;
        }

        public int StepsPerBar => Spb * Bpb;
        public int TotalSteps => Bars * StepsPerBar;
        public double StepSec => 60.0 / (Bpm * Spb);
        public int LengthSamples => (int)Math.Round(TotalSteps * StepSec * Sr);

        /// <summary>Adds a part. level: dBFS of its RMS while playing; echo/verb: send amounts relative to the dry signal.</summary>
        public Part Add(Inst inst, double level, double pan = 0, double echo = 0, double verb = 0.15, int center = 60)
        {
            var p = new Part(this, inst) { Level = level, Pan = pan, Echo = echo, Verb = verb, Center = center };
            _parts.Add(p);
            return p;
        }

        /// <summary>Appends chord bars: "Dm | C | G7 Am | % |". Several chords in a bar split it evenly; _ repeats the previous chord; % repeats the previous bar.</summary>
        public void Prog(string s)
        {
            var stepsPer = StepsPerBar;
            MChord prev = null;
            foreach (string barText in s.Split('|'))
            {
                string bt = barText.Trim();
                if (bt.Length == 0) continue;
                if (_chordBar >= Bars) throw new FormatException("Too many chord bars");
                if (_chordBarSplits == null) _chordBarSplits = new MChord[Bars][];
                if (bt == "%")
                {
                    _chordBarSplits[_chordBar] = _chordBarSplits[_chordBar - 1];
                    _chordBar++;
                    continue;
                }
                string[] toks = bt.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                if (stepsPer % toks.Length != 0) throw new FormatException("Bar '" + bt + "' does not divide evenly");
                var arr = new MChord[toks.Length];
                for (int k = 0; k < toks.Length; k++)
                {
                    arr[k] = toks[k] == "_" ? prev : MChord.Parse(toks[k]);
                    prev = arr[k];
                }
                _chordBarSplits[_chordBar++] = arr;
            }
        }

        private MChord[][] _chordBarSplits;

        public MChord ChordAt(double step)
        {
            if (_chordBarSplits == null) throw new InvalidOperationException("No chords");
            double total = TotalSteps;
            step = ((step % total) + total) % total;
            int bar = (int)(step / StepsPerBar);
            var arr = _chordBarSplits[bar] ?? throw new InvalidOperationException("No chord at bar " + bar);
            int k = (int)((step - bar * StepsPerBar) * arr.Length / StepsPerBar);
            return arr[Math.Min(k, arr.Length - 1)];
        }

        public void CheckComplete()
        {
            if (_chordBarSplits != null && _chordBar != Bars) throw new FormatException("Chord progression has " + _chordBar + " bars, song has " + Bars);
        }

        /// <summary>Registers a post-process applied to the dry interleaved stereo mix (samples, frames) before effects (e.g. a stutter).</summary>
        public void Post(Action<float[], int> fx) { _post.Add(fx); }

        /// <summary>Seconds from the song start to a (possibly fractional) step, with swing.</summary>
        public double Time(double step)
        {
            double k = Math.Floor(step), f = step - k;
            double a = Pos(k), b = Pos(k + 1);
            return a + (b - a) * f;
        }

        private double Pos(double k)
        {
            double t = k * StepSec;
            if (Swing != 0.5 && ((long)k & 1) == 1) t += (2 * Swing - 1) * StepSec;
            return t;
        }

        /// <summary>Renders to interleaved stereo.</summary>
        /// <summary>Diagnostics: milliseconds spent in parts, post effects, echo/reverb, master+limiter on the last render.</summary>
        internal readonly double[] StageMs = new double[4];

        public float[] Render()
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            CheckComplete();
            int sr = Sr;
            int body = LengthSamples;
            int n = Loop ? body : body + (int)(TailSec * sr);
            // Parts mix straight into the interleaved output. The echo and reverb sends run at half rate: they are dark by design,
            // and it halves both their cost and their memory.
            int nh = (n + 1) / 2;
            var o = new float[n * 2];
            var E = new float[nh];
            var V = new float[nh];
            // Parts render in small parallel batches (each worker owns a scratch buffer; instruments are per part), then mix
            // in part order, so the result does not depend on thread timing.
            int workers = Math.Max(1, Math.Min(Math.Min(Environment.ProcessorCount - 1, 3), _parts.Count));
            var bufs = new float[workers][];
            var nbs = new float[workers][];
            for (int w = 0; w < workers; w++) { bufs[w] = new float[n]; nbs[w] = new float[sr * 2]; }
            for (int p0 = 0; p0 < _parts.Count; p0 += workers)
            {
                int cnt = Math.Min(workers, _parts.Count - p0);
                if (cnt == 1) RenderDry(p0, bufs[0], n, ref nbs[0]);
                else
                    System.Threading.Tasks.Parallel.For(0, cnt, w =>
                    {
                        float[] nb = nbs[w];
                        RenderDry(p0 + w, bufs[w], n, ref nb);
                        nbs[w] = nb;
                    });
                for (int w = 0; w < cnt; w++) MixPart(p0 + w, bufs[w], o, E, V, n);
            }
            bufs = null;
            nbs = null;
            StageMs[0] = sw.Elapsed.TotalMilliseconds;
            foreach (var fx in _post) fx(o, n);
            StageMs[1] = sw.Elapsed.TotalMilliseconds;

            // ---- effects at half rate, pre-rolled over the end of the loop so their state at the start matches the end.
            // Their stereo output overwrites the (already consumed) send buffers, then is interpolated back up into the mix.
            int hr = sr / 2;
            var echo = new StereoEcho(hr, EchoStepsL * StepSec, EchoStepsR * StepSec, EchoFb, EchoTone, EchoHp);
            var verb = new Reverb(hr, VerbSize, VerbFb, VerbDamp);
            int warm = Loop ? Math.Min(nh, 8 * hr) : 0;
            float etv = (float)EchoToVerb;
            for (int j = nh - warm; j < nh; j++)
            {
                echo.Tick(E[j], out float el, out float er);
                verb.Tick(V[j] + (el + er) * etv, out _, out _);
            }
            for (int j = 0; j < nh; j++)
            {
                echo.Tick(E[j], out float el, out float er);
                verb.Tick(V[j] + (el + er) * etv, out float vl, out float vr);
                E[j] = el + vl;
                V[j] = er + vr;
            }
            for (int i = 0; i < n; i++)
            {
                int j = i >> 1;
                float fl = E[j], fr = V[j];
                if ((i & 1) == 1)
                {
                    int j2 = j + 1 < nh ? j + 1 : (Loop ? 0 : j);
                    fl = 0.5f * (fl + E[j2]);
                    fr = 0.5f * (fr + V[j2]);
                }
                o[2 * i] += fl;
                o[2 * i + 1] += fr;
            }
            E = null;
            V = null;
            StageMs[2] = sw.Elapsed.TotalMilliseconds;

            // ---- master tone: rumble cut, a touch of warmth, softened air, gentle top
            int warmFull = Loop ? Math.Min(n, 8 * sr) : 0;
            Master(o, n, warmFull, 0);
            Master(o, n, warmFull, 1);

            // ---- loudness and soft limiting. Loudness is measured through a 100 Hz high-pass (a rough K-weighting), so tracks
            // heavy in sub-bass are not left quieter in the midrange, where small speakers actually reproduce them.
            double ss = 0;
            float peak = 0;
            var wl = Biquad.HighPass(Sr, 100, 0.707);
            var wr = Biquad.HighPass(Sr, 100, 0.707);
            for (int i = 0; i < n; i++)
            {
                float l = o[2 * i], r = o[2 * i + 1];
                float hl = wl.Tick(l), hrr = wr.Tick(r);
                ss += hl * hl + hrr * hrr;
                float a = Math.Abs(l), b = Math.Abs(r);
                if (a > peak) peak = a;
                if (b > peak) peak = b;
            }
            double rms = Math.Sqrt(ss / (2.0 * n));
            float gain = rms > 1e-9 ? (float)Math.Min(TargetRms / rms, 1.3 / Math.Max(peak, 1e-9)) : 1f;
            float knee = (float)Knee, ceil = (float)Ceiling;
            for (int i = 0; i < o.Length; i++) o[i] = AudioDsp.SoftLimit(o[i] * gain, knee, ceil);
            StageMs[3] = sw.Elapsed.TotalMilliseconds;
            return o;
        }

        /// <summary>Renders one part, dry and mono, into S (wrapping in loop mode).</summary>
        private void RenderDry(int p, float[] S, int n, ref float[] nb)
        {
            int sr = Sr;
            var part = _parts[p];
            var rng = new AudioRng(Seed * 31u + (uint)p * 7919u + 1u);
            double hum = part.Humanize >= 0 ? part.Humanize : Humanize;
            Array.Clear(S, 0, n);
            foreach (var ev in part.Notes)
            {
                double ts = Time(ev.Step);
                double t0 = ts + ev.Offset + hum * 0.5 * (rng.Bip() + rng.Bip());
                int len = Math.Max(16, (int)((Time(ev.Step + ev.Len) - ts) * sr * part.Legato));
                int need = part.Inst.Length(len, ev.Midi, sr);
                if (nb.Length < need) nb = new float[need];
                float vel = (float)AudioDsp.Clamp(ev.Vel * (1 + 0.05 * rng.Bip()), 0.05, 1.1);
                int cnt = Math.Min(need, part.Inst.Play(nb, len, ev.Midi, vel, ev.Bend, rng, sr));
                int s0 = (int)Math.Round(t0 * sr);
                if (Loop) { s0 %= n; if (s0 < 0) s0 += n; }
                else if (s0 < 0) s0 = 0;
                int idx = s0;
                for (int i = 0; i < cnt; i++, idx++)
                {
                    if (idx >= n) { if (!Loop) break; idx -= n; }
                    S[idx] += nb[i];
                }
            }
        }

        /// <summary>RMS over the quarter-second blocks in which the part is sounding (within 30 dB of its loudest block).</summary>
        private double ActiveRms(float[] S, int n, out double busy)
        {
            int blk = Sr / 4, nb = Math.Max(1, n / blk);
            var e = new double[nb];
            double max = 0;
            for (int b = 0; b < nb; b++)
            {
                double ss = 0;
                int end = b == nb - 1 ? n : (b + 1) * blk;
                for (int i = b * blk; i < end; i++) ss += S[i] * S[i];
                e[b] = ss / (end - b * blk);
                if (e[b] > max) max = e[b];
            }
            double sum = 0;
            int act = 0;
            for (int b = 0; b < nb; b++) if (e[b] > max * 1e-3) { sum += e[b]; act++; }
            busy = act / (double)nb;
            return Math.Sqrt(sum / Math.Max(1, act));
        }

        /// <summary>Gain-stages a rendered part to its level, pans it into the interleaved mix and feeds the half-rate sends.</summary>
        private void MixPart(int p, float[] S, float[] o, float[] E, float[] V, int n)
        {
            var part = _parts[p];
            double rms = ActiveRms(S, n, out _);
            if (rms < 1e-9) return;
            float g = (float)(Math.Pow(10, part.Level / 20) / rms);
            double ang = (AudioDsp.Clamp(part.Pan, -1, 1) + 1) * Math.PI / 4;
            float gl = (float)Math.Cos(ang) * g * 1.4142f, gr = (float)Math.Sin(ang) * g * 1.4142f;
            float ge = (float)part.Echo * g * 0.5f, gv = (float)part.Verb * g * 0.5f;
            int wd = (int)(part.WidthMs * 0.001 * Sr);
            for (int i = 0; i < n; i++)
            {
                float x = S[i];
                float xr = x;
                if (wd > 0)
                {
                    int j = i - wd;
                    xr = j >= 0 ? S[j] : (Loop ? S[j + n] : 0f);
                }
                o[2 * i] += x * gl;
                o[2 * i + 1] += xr * gr;
                E[i >> 1] += x * ge;
                V[i >> 1] += x * gv;
            }
        }

        /// <summary>Diagnostics: each part rendered alone, dry: its raw level while playing, share of the song it plays, render time.</summary>
        internal List<(string name, double rawDb, double busy, double ms)> AnalyzeParts()
        {
            var res = new List<(string, double, double, double)>();
            int n = Loop ? LengthSamples : LengthSamples + (int)(TailSec * Sr);
            var nb = new float[Sr * 2];
            var S = new float[n];
            for (int p = 0; p < _parts.Count; p++)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                RenderDry(p, S, n, ref nb);
                double ms = sw.Elapsed.TotalMilliseconds;
                double rms = ActiveRms(S, n, out double busy);
                var part = _parts[p];
                string name = part.Inst.GetType().Name + (part.Inst is Kit k ? "." + k.Kind : "") + "@" + part.Center + " L" + part.Level;
                res.Add((name, 20 * Math.Log10(rms + 1e-12), busy, ms));
            }
            return res;
        }

        private void Master(float[] x, int n, int warm, int c)
        {
            var hp = Biquad.HighPass(Sr, Highpass, 0.707);
            var lo = Biquad.LowShelf(Sr, LowHz, LowDb);
            var air = Biquad.HighShelf(Sr, AirHz, AirDb);
            var lp = Biquad.LowPass(Sr, Math.Min(Lowpass, Sr * 0.42), 0.6);
            for (int i = n - warm; i < n; i++) lp.Tick(air.Tick(lo.Tick(hp.Tick(x[2 * i + c]))));
            for (int i = 0; i < n; i++) x[2 * i + c] = lp.Tick(air.Tick(lo.Tick(hp.Tick(x[2 * i + c]))));
        }
    }

    /// <summary>Ping-pong echo: the send enters the left line, each line feeds the other through a darkening filter.</summary>
    internal sealed class StereoEcho
    {
        private readonly float[] _l, _r;
        private int _il, _ir;
        private readonly float _fb, _a, _h;
        private float _lpL, _lpR, _hpState;

        public StereoEcho(int sr, double secL, double secR, double fb, double toneHz, double hpHz)
        {
            _l = new float[Math.Max(1, (int)(secL * sr))];
            _r = new float[Math.Max(1, (int)(secR * sr))];
            _fb = (float)fb;
            _a = (float)(1 - Math.Exp(-AudioDsp.Tau * toneHz / sr));
            _h = (float)(1 - Math.Exp(-AudioDsp.Tau * hpHz / sr));
        }

        public void Tick(float x, out float ol, out float or)
        {
            _hpState += (x - _hpState) * _h;
            x -= _hpState;
            float dl = _l[_il], dr = _r[_ir];
            _lpL += (dl - _lpL) * _a;
            _lpR += (dr - _lpR) * _a;
            _l[_il] = x + _lpR * _fb;
            _r[_ir] = _lpL * _fb;
            if (++_il >= _l.Length) _il = 0;
            if (++_ir >= _r.Length) _ir = 0;
            ol = dl;
            or = dr * 0.9f + dl * 0.1f;
        }
    }

    /// <summary>Small stereo Schroeder/Freeverb-style room: four damped combs and two all-passes per side.</summary>
    internal sealed class Reverb
    {
        private readonly float[][] _c = new float[8][];
        private readonly int[] _ci = new int[8];
        private readonly float[] _cs = new float[8];
        private readonly float[][] _a = new float[4][];
        private readonly int[] _ai = new int[4];
        private readonly float _fb, _damp;

        public Reverb(int sr, double size, double fb, double damp)
        {
            int[] cl = { 1116, 1277, 1422, 1557, 1188, 1356, 1491, 1617 };
            int[] al = { 556, 341, 579, 365 };
            double k = sr / 44100.0 * size;
            for (int i = 0; i < 8; i++) _c[i] = new float[Math.Max(8, (int)(cl[i] * k))];
            for (int i = 0; i < 4; i++) _a[i] = new float[Math.Max(8, (int)(al[i] * sr / 44100.0))];
            _fb = (float)fb;
            _damp = (float)damp;
        }

        public void Tick(float x, out float l, out float r)
        {
            x *= 0.06f;
            float sl = 0, sr = 0;
            for (int i = 0; i < 8; i++)
            {
                float[] b = _c[i];
                float y = b[_ci[i]];
                _cs[i] = y * (1 - _damp) + _cs[i] * _damp;
                b[_ci[i]] = x + _cs[i] * _fb;
                if (++_ci[i] >= b.Length) _ci[i] = 0;
                if (i < 4) sl += y; else sr += y;
            }
            l = AllPass(1, AllPass(0, sl));
            r = AllPass(3, AllPass(2, sr));
        }

        private float AllPass(int i, float x)
        {
            float[] b = _a[i];
            float bo = b[_ai[i]];
            b[_ai[i]] = x + bo * 0.5f;
            if (++_ai[i] >= b.Length) _ai[i] = 0;
            return bo - x;
        }
    }
}
