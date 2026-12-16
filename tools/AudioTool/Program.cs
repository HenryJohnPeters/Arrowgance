using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using ArrowDynamics.Core;

namespace ArrowDynamics.Tools
{
    /// <summary>
    /// Renders every sound effect variant, every music track (normal and boss) and every sting, writes them as WAV files and
    /// measures them. Exits non-zero on NaN/Inf, silence, overs, DC offset, a discontinuous loop seam, an implausible pitch-class
    /// distribution, a collapsed stereo image or (unless --no-budget) a blown render budget.
    /// </summary>
    public static class Program
    {
        private const double TrackBudgetMs = 1500, SfxBudgetMs = 1500;

        // Expected tonic and pitch-class set per track (scale plus the chromatic colours the writing uses on purpose).
        private static readonly Dictionary<string, (string key, int[] pcs)> Expect = new Dictionary<string, (string, int[])>
        {
            ["menu"] = ("Bb major", new[] { 10, 0, 2, 3, 5, 7, 9 }),
            ["medieval"] = ("D dorian", new[] { 2, 4, 5, 7, 9, 11, 0, 1 }),
            ["prehistoric"] = ("A minor pentatonic", new[] { 9, 0, 2, 4, 7 }),
            ["roman"] = ("C minor", new[] { 0, 2, 3, 5, 7, 8, 10, 11 }),
            ["west"] = ("A major + blue notes", new[] { 9, 11, 1, 2, 4, 6, 8, 7, 0, 3 }),
            ["sixties"] = ("E minor", new[] { 4, 6, 7, 9, 11, 0, 2, 3, 10 }),
            ["future"] = ("F# minor", new[] { 6, 8, 9, 11, 1, 2, 4, 5 }),
            ["egypt"] = ("D phrygian dominant", new[] { 2, 3, 6, 7, 9, 10, 0, 1 }),
        };

        private static readonly string[] PcName = { "C", "C#", "D", "Eb", "E", "F", "F#", "G", "Ab", "A", "Bb", "B" };

        private static int _failures, _warnings;
        private static readonly StringBuilder Problems = new StringBuilder();

        public static int Main(string[] args)
        {
            if (args.Length == 0 || args[0].StartsWith("-"))
            {
                Console.WriteLine("usage: AudioTool <outDir> [--no-wav] [--sfx] [--music] [--stings] [--track=id] [--no-budget]");
                return 2;
            }
            string dir = args[0];
            bool wav = Array.IndexOf(args, "--no-wav") < 0;
            bool budget = Array.IndexOf(args, "--no-budget") < 0;
            bool any = Array.IndexOf(args, "--sfx") >= 0 || Array.IndexOf(args, "--music") >= 0 || Array.IndexOf(args, "--stings") >= 0;
            bool doSfx = !any || Array.IndexOf(args, "--sfx") >= 0;
            bool doMusic = !any || Array.IndexOf(args, "--music") >= 0;
            bool doStings = !any || Array.IndexOf(args, "--stings") >= 0;
            string only = null;
            foreach (var a in args) if (a.StartsWith("--track=")) only = a.Substring(8);
            if (Array.IndexOf(args, "--parts") >= 0) { Parts(only); return 0; }
            if (Array.IndexOf(args, "--profile") >= 0) { Profile(only); return 0; }
            Directory.CreateDirectory(dir);
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            if (doSfx) SfxAll(dir, wav, budget);
            if (!any) Concurrency();
            if (doStings) Stings(dir, wav);
            if (doMusic) Music(dir, wav, budget, only);

            Console.WriteLine();
            if (Problems.Length > 0) Console.Write(Problems);
            Console.WriteLine(_failures == 0
                ? "PASS (" + _warnings + " warnings)"
                : "FAIL: " + _failures + " problem(s), " + _warnings + " warning(s)");
            return _failures == 0 ? 0 : 1;
        }

        private static void Fail(string what) { _failures++; Problems.AppendLine("FAIL  " + what); }
        private static void Warn(string what) { _warnings++; Problems.AppendLine("warn  " + what); }

        // ------------------------------------------------------------------ sound effects

        private static void SfxAll(string dir, bool wav, bool budget)
        {
            Console.WriteLine("== Sound effects (mono " + SfxBank.SampleRate + " Hz)");
            Header();
            double total = 0, worst = 0;
            string worstName = "";
            int clips = 0;
            foreach (Sfx s in Enum.GetValues(typeof(Sfx)))
            {
                int n = SfxBank.Variants(s);
                if (n < 1 || n > 4) Fail(s + ": Variants() = " + n + " (must be 1..4)");
                for (int v = 0; v < n; v++)
                {
                    var sw = Stopwatch.StartNew();
                    float[] x = SfxBank.Render(s, v);
                    double ms = sw.Elapsed.TotalMilliseconds;
                    total += ms;
                    clips++;
                    if (ms > worst) { worst = ms; worstName = s + "#" + v; }
                    string name = s + "#" + v;
                    var st = Measure(name, x, 1, SfxBank.SampleRate, ms);
                    if (SfxBank.IsLoop(s)) Seam(name, x, 1, SfxBank.SampleRate);
                    Row(name + (SfxBank.IsLoop(s) ? " (loop)" : ""), st);
                    if (wav) File.WriteAllBytes(Path.Combine(dir, "sfx_" + s + "_" + v + ".wav"), Wav.Encode(x, SfxBank.SampleRate, 1));
                }
            }
            // determinism: the same request twice must give the same samples (no hidden shared state)
            var a1 = SfxBank.Render(Sfx.GlassShatter, 1);
            var a2 = SfxBank.Render(Sfx.GlassShatter, 1);
            if (!Same(a1, a2)) Fail("SfxBank.Render is not deterministic");
            Console.WriteLine("   " + clips + " clips, total render " + total.ToString("F0") + " ms (budget " + SfxBudgetMs + "), slowest " + worstName + " " + worst.ToString("F1") + " ms");
            if (budget && total > SfxBudgetMs) Fail("SFX bank render " + total.ToString("F0") + " ms > " + SfxBudgetMs + " ms budget");
            Console.WriteLine();
        }

        /// <summary>
        /// Renders a mix of clips, stings and two tracks concurrently on worker threads and compares each, bit for bit, with a
        /// sequential render: catches shared mutable state.
        /// </summary>
        private static void Concurrency()
        {
            var jobs = new List<Func<float[]>>();
            foreach (Sfx s in Enum.GetValues(typeof(Sfx)))
            {
                Sfx sx = s;
                jobs.Add(() => SfxBank.Render(sx, 1));
            }
            jobs.Add(() => MusicBank.RenderSting("victory"));
            jobs.Add(() => MusicBank.RenderSting("boss_intro"));
            jobs.Add(() => MusicBank.Render("future", false, 22050).samples);
            jobs.Add(() => MusicBank.Render("medieval", true, 22050).samples);
            var seq = new float[jobs.Count][];
            for (int i = 0; i < jobs.Count; i++) seq[i] = jobs[i]();
            var par = new float[jobs.Count][];
            var sw = Stopwatch.StartNew();
            System.Threading.Tasks.Parallel.For(0, jobs.Count, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 4 },
                i => par[i] = jobs[i]());
            int bad = 0;
            for (int i = 0; i < jobs.Count; i++) if (!Same(seq[i], par[i])) bad++;
            Console.WriteLine("== Concurrency: " + jobs.Count + " renders on 4 threads in " + sw.Elapsed.TotalMilliseconds.ToString("F0") +
                              " ms, " + (bad == 0 ? "all identical to sequential renders" : bad + " DIFFER"));
            if (bad > 0) Fail(bad + " renders differ when run concurrently (shared state?)");
            Console.WriteLine();
        }

        // ------------------------------------------------------------------ stings

        private static void Stings(string dir, bool wav)
        {
            Console.WriteLine("== Stings (mono " + SfxBank.SampleRate + " Hz)");
            Header();
            foreach (string id in new[] { "victory", "defeat", "era_complete", "boss_intro" })
            {
                var sw = Stopwatch.StartNew();
                float[] x = MusicBank.RenderSting(id);
                double ms = sw.Elapsed.TotalMilliseconds;
                var st = Measure("sting " + id, x, 1, SfxBank.SampleRate, ms);
                Row(id, st);
                if (wav) File.WriteAllBytes(Path.Combine(dir, "sting_" + id + ".wav"), Wav.Encode(x, SfxBank.SampleRate, 1));
            }
            Console.WriteLine();
        }

        // ------------------------------------------------------------------ music

        private static void Music(string dir, bool wav, bool budget, string only)
        {
            Console.WriteLine("== Music (stereo, 32000 Hz)");
            var detail = new StringBuilder();
            Header();
            foreach (string id in MusicBank.Tracks)
            {
                if (only != null && only != id) continue;
                foreach (bool intense in new[] { false, true })
                {
                    string name = id + (intense ? "+boss" : "");
                    var sw = Stopwatch.StartNew();
                    MusicTrack t = MusicBank.Render(id, intense, 32000);
                    double ms = sw.Elapsed.TotalMilliseconds;
                    if (t.channels != 2 || t.sampleRate != 32000) Fail(name + ": expected stereo 32000 Hz");
                    int frames = t.samples.Length / 2;
                    if (Math.Abs(t.seconds - frames / 32000.0) > 0.01) Fail(name + ": seconds field disagrees with sample count");
                    if (t.seconds < 48 || t.seconds > 80) Fail(name + ": loop length " + t.seconds.ToString("F1") + " s outside 48-80 s");
                    var st = Measure(name, t.samples, 2, 32000, ms);
                    string seam = Seam(name, t.samples, 2, 32000);
                    Row(name, st);
                    if (budget && ms > TrackBudgetMs) Fail(name + ": render " + ms.ToString("F0") + " ms > " + TrackBudgetMs + " ms budget");
                    detail.AppendLine(name + "  " + t.bpm.ToString("F0") + " bpm  " + t.seconds.ToString("F1") + " s");
                    detail.AppendLine("   seam: " + seam);
                    detail.AppendLine("   " + Stereo(name, t.samples));
                    detail.AppendLine("   RMS/4s dB: " + Blocks(t.samples, 32000, 4.0));
                    detail.AppendLine("   " + Pitch(name, id, t.samples, 32000));
                    if (wav) File.WriteAllBytes(Path.Combine(dir, "music_" + id + (intense ? "_boss" : "") + ".wav"), Wav.Encode(t.samples, 32000, 2));
                }
            }
            if (only == null)
            {
                var m1 = MusicBank.Render("west", false, 32000);
                var m2 = MusicBank.Render("west", false, 32000);
                if (!Same(m1.samples, m2.samples)) Fail("MusicBank.Render is not deterministic");
            }
            Console.WriteLine();
            Console.Write(detail);
        }

        /// <summary>Render-stage timings (cumulative ms: parts, post, effects, master) for each track, three runs each.</summary>
        private static void Profile(string only)
        {
            foreach (string id in MusicBank.Tracks)
            {
                if (only != null && only != id) continue;
                foreach (bool intense in new[] { false, true })
                    for (int k = 0; k < 3; k++)
                    {
                        var song = MusicBank.BuildSong(id, intense, 32000);
                        song.Render();
                        var m = song.StageMs;
                        Console.WriteLine(string.Format("   {0,-18} parts {1,6:F0}  post {2,6:F0}  fx {3,6:F0}  master {4,6:F0}", id + (intense ? "+boss" : ""), m[0], m[1], m[2], m[3]));
                    }
            }
        }

        /// <summary>Mix diagnostics: every part of every track rendered alone (dry), with its level while playing.</summary>
        private static void Parts(string only)
        {
            foreach (string id in MusicBank.Tracks)
            {
                if (only != null && only != id) continue;
                foreach (bool intense in new[] { false, true })
                {
                    Console.WriteLine(id + (intense ? "+boss" : ""));
                    foreach (var p in MusicBank.BuildSong(id, intense, 32000).AnalyzeParts())
                        Console.WriteLine(string.Format("   {0,-34} raw {1,6:F1} dB  playing {2,4:P0}  {3,6:F1} ms", p.name, p.rawDb, p.busy, p.ms));
                }
            }
        }

        // ------------------------------------------------------------------ measurements

        private struct Stats
        {
            public double Seconds, Peak, Rms, Dc, Centroid, ClipPct, Ms;
            public string Status;
        }

        private static Stats Measure(string name, float[] x, int ch, int sr, double ms)
        {
            var st = new Stats { Ms = ms, Status = "ok" };
            int frames = x.Length / ch;
            st.Seconds = frames / (double)sr;
            int bad = 0, clipped = 0;
            double ss = 0;
            var mean = new double[ch];
            for (int i = 0; i < x.Length; i++)
            {
                float v = x[i];
                if (float.IsNaN(v) || float.IsInfinity(v)) { bad++; continue; }
                double a = Math.Abs(v);
                if (a > st.Peak) st.Peak = a;
                if (a >= 0.999) clipped++;
                ss += v * v;
                mean[i % ch] += v;
            }
            st.Rms = Math.Sqrt(ss / Math.Max(1, x.Length));
            for (int c = 0; c < ch; c++) st.Dc = Math.Max(st.Dc, Math.Abs(mean[c] / Math.Max(1, frames)));
            st.ClipPct = 100.0 * clipped / Math.Max(1, x.Length);
            st.Centroid = Centroid(Mono(x, ch), sr);
            var why = new List<string>();
            if (bad > 0) why.Add(bad + " NaN/Inf");
            if (st.Rms < 0.01) why.Add("silent (RMS " + st.Rms.ToString("F4") + ")");
            if (st.Peak > 1.0) why.Add("peak > 1");
            if (st.Dc > 0.02) why.Add("DC " + st.Dc.ToString("F3"));
            if (frames < 64) why.Add("too short");
            if (why.Count > 0) { st.Status = "FAIL"; Fail(name + ": " + string.Join(", ", why)); }
            else if (st.ClipPct > 0.01) { st.Status = "warn"; Warn(name + ": " + st.ClipPct.ToString("F3") + "% samples at full scale"); }
            return st;
        }

        private static void Header()
        {
            Console.WriteLine(string.Format("   {0,-26} {1,7} {2,6} {3,6} {4,7} {5,7} {6,6} {7,8}  {8}", "name", "dur s", "peak", "rms", "dc", "cent Hz", "clip%", "ms", ""));
        }

        private static void Row(string name, Stats s)
        {
            Console.WriteLine(string.Format("   {0,-26} {1,7:F2} {2,6:F3} {3,6:F3} {4,7:F4} {5,7:F0} {6,6:F2} {7,8:F1}  {8}",
                name, s.Seconds, s.Peak, s.Rms, s.Dc, s.Centroid, s.ClipPct, s.Ms, s.Status));
        }

        private static float[] Mono(float[] x, int ch)
        {
            if (ch == 1) return x;
            var m = new float[x.Length / ch];
            for (int i = 0; i < m.Length; i++)
            {
                float s = 0;
                for (int c = 0; c < ch; c++) s += x[i * ch + c];
                m[i] = s / ch;
            }
            return m;
        }

        /// <summary>Power-weighted spectral centroid over 2048-point Hann frames.</summary>
        private static double Centroid(float[] m, int sr)
        {
            const int N = 2048;
            if (m.Length < N) { var pad = new float[N]; Array.Copy(m, pad, m.Length); m = pad; }
            var re = new double[N];
            var im = new double[N];
            double num = 0, den = 0;
            for (int s = 0; s + N <= m.Length; s += N)
            {
                for (int i = 0; i < N; i++) { re[i] = m[s + i] * (0.5 - 0.5 * Math.Cos(2 * Math.PI * i / N)); im[i] = 0; }
                Fft(re, im);
                for (int k = 1; k < N / 2; k++)
                {
                    double p = re[k] * re[k] + im[k] * im[k];
                    num += p * k * sr / (double)N;
                    den += p;
                }
            }
            return den > 0 ? num / den : 0;
        }

        /// <summary>
        /// Loop seam: the step from the last frame to the first must look like any neighbouring step. Compares the seam's first and
        /// second differences with the largest ones in the 20 ms either side, and the level just before and after the seam.
        /// </summary>
        private static string Seam(string name, float[] x, int ch, int sr)
        {
            int n = x.Length / ch;
            int w = sr / 50;
            double worst = 0;
            string report = "";
            for (int c = 0; c < ch; c++)
            {
                double At(int i) => x[(((i % n) + n) % n) * ch + c];
                double seam1 = Math.Abs(At(0) - At(-1));
                double seam2 = Math.Max(Math.Abs(At(1) - 2 * At(0) + At(-1)), Math.Abs(At(0) - 2 * At(-1) + At(-2)));
                double loc1 = 1e-9, loc2 = 1e-9;
                for (int i = -w; i < w; i++)
                {
                    if (i >= -2 && i <= 1) continue;
                    loc1 = Math.Max(loc1, Math.Abs(At(i + 1) - At(i)));
                    loc2 = Math.Max(loc2, Math.Abs(At(i + 1) - 2 * At(i) + At(i - 1)));
                }
                double r1 = seam1 / loc1, r2 = seam2 / loc2;
                double r = Math.Max(seam1 > 0.004 ? r1 : 0, seam2 > 0.004 ? r2 : 0);
                worst = Math.Max(worst, r);
                if (c == 0) report = "jump " + seam1.ToString("F4") + " (x" + r1.ToString("F2") + " local max), curvature x" + r2.ToString("F2");
            }
            double eEnd = 0, eStart = 0;
            int k = sr / 20;
            for (int i = 0; i < k; i++)
                for (int c = 0; c < ch; c++)
                {
                    double a = x[(n - k + i) * ch + c], b = x[i * ch + c];
                    eEnd += a * a;
                    eStart += b * b;
                }
            double db = 10 * Math.Log10((eStart + 1e-12) / (eEnd + 1e-12));
            report += ", level step " + db.ToString("+0.0;-0.0") + " dB";
            if (worst > 1.5) Fail(name + ": discontinuous loop seam (" + report + ")");
            return report + (worst > 1.5 ? "  DISCONTINUOUS" : "  continuous");
        }

        private static string Stereo(string name, float[] x)
        {
            double sm = 0, ss = 0, sl = 0, sr = 0, slr = 0;
            for (int i = 0; i + 1 < x.Length; i += 2)
            {
                double l = x[i], r = x[i + 1];
                sm += (l + r) * (l + r);
                ss += (l - r) * (l - r);
                sl += l * l; sr += r * r; slr += l * r;
            }
            double side = Math.Sqrt(ss / (sm + 1e-12));
            double corr = slr / Math.Sqrt(sl * sr + 1e-12);
            if (side < 0.03) Fail(name + ": stereo image collapsed (side/mid " + side.ToString("F3") + ")");
            if (corr < 0.2) Fail(name + ": channels poorly correlated (" + corr.ToString("F2") + ") - phasey");
            return "stereo: side/mid " + side.ToString("F3") + ", L/R correlation " + corr.ToString("F2") + (side >= 0.03 ? " (L != R)" : " (MONO?)");
        }

        private static string Blocks(float[] x, int sr, double sec)
        {
            int blk = (int)(sec * sr) * 2;
            var sb = new StringBuilder();
            double lo = 0, hi = -200;
            lo = 200;
            for (int s = 0; s < x.Length; s += blk)
            {
                double ss = 0;
                int e = Math.Min(x.Length, s + blk);
                for (int i = s; i < e; i++) ss += x[i] * x[i];
                double db = 10 * Math.Log10(ss / Math.Max(1, e - s) + 1e-12);
                lo = Math.Min(lo, db);
                hi = Math.Max(hi, db);
                sb.Append(db.ToString("F0")).Append(' ');
            }
            sb.Append(" (range " + (hi - lo).ToString("F1") + " dB)");
            return sb.ToString();
        }

        /// <summary>Chromagram of tonal peaks (65-2100 Hz, 8192-point frames): share of energy in the expected pitch set and a Krumhansl key estimate.</summary>
        private static string Pitch(string name, string id, float[] x, int sr)
        {
            float[] m = Mono(x, 2);
            const int N = 8192;
            var chroma = new double[12];
            var re = new double[N];
            var im = new double[N];
            var mag = new double[N / 2];
            for (int s = 0; s + N <= m.Length; s += N / 2)
            {
                for (int i = 0; i < N; i++) { re[i] = m[s + i] * (0.5 - 0.5 * Math.Cos(2 * Math.PI * i / N)); im[i] = 0; }
                Fft(re, im);
                for (int k = 0; k < N / 2; k++) mag[k] = Math.Sqrt(re[k] * re[k] + im[k] * im[k]);
                // tonal peaks only: a local maximum standing well above the surrounding spectral floor (rejects drum/breath noise)
                for (int k = 17; k < N / 2 - 17; k++)
                {
                    double f = k * sr / (double)N;
                    if (f < 65 || f > 2100) continue;
                    if (mag[k] <= mag[k - 1] || mag[k] < mag[k + 1]) continue;
                    double floor = 0;
                    for (int j = k - 16; j <= k + 16; j++) floor += mag[j];
                    floor /= 33;
                    if (mag[k] < 2.5 * floor) continue;
                    // parabolic interpolation of the peak frequency
                    double a = mag[k - 1], b = mag[k], c = mag[k + 1];
                    double d = 0.5 * (a - c) / (a - 2 * b + c + 1e-12);
                    double fp = (k + d) * sr / (double)N;
                    int pc = (((int)Math.Round(12 * Math.Log(fp / 440.0, 2)) + 69) % 12 + 12) % 12;
                    chroma[pc] += b;
                }
            }
            double tot = 0;
            for (int i = 0; i < 12; i++) tot += chroma[i];
            if (!Expect.TryGetValue(id, out var exp)) return "pitch: no expectation for " + id;
            double inScale = 0;
            foreach (int pc in exp.pcs) inScale += chroma[pc];
            inScale /= tot + 1e-12;
            // Krumhansl-Schmuckler
            double[] maj = { 6.35, 2.23, 3.48, 2.33, 4.38, 4.09, 2.52, 5.19, 2.39, 3.66, 2.29, 2.88 };
            double[] min = { 6.33, 2.68, 3.52, 5.38, 2.60, 3.53, 2.54, 4.75, 3.98, 2.69, 3.34, 3.17 };
            double best = -2;
            string key = "";
            for (int t = 0; t < 12; t++)
            {
                double cM = Corr(chroma, maj, t), cm = Corr(chroma, min, t);
                if (cM > best) { best = cM; key = PcName[t] + " major"; }
                if (cm > best) { best = cm; key = PcName[t] + " minor"; }
            }
            var order = new List<int>();
            for (int i = 0; i < 12; i++) order.Add(i);
            order.Sort((a, b) => chroma[b].CompareTo(chroma[a]));
            var sb = new StringBuilder("pitch: expect " + exp.key + ", in-set " + (inScale * 100).ToString("F0") + "%, estimate " + key +
                                       " (r=" + best.ToString("F2") + "), strongest:");
            for (int i = 0; i < 5; i++) sb.Append(' ').Append(PcName[order[i]]).Append(' ').Append((chroma[order[i]] / tot * 100).ToString("F0")).Append('%');
            if (inScale < 0.6) Fail(name + ": only " + (inScale * 100).ToString("F0") + "% of pitched energy in " + exp.key);
            else if (inScale < 0.72) Warn(name + ": " + (inScale * 100).ToString("F0") + "% of pitched energy in " + exp.key);
            return sb.ToString();
        }

        private static double Corr(double[] chroma, double[] prof, int tonic)
        {
            double ma = 0, mb = 0;
            for (int i = 0; i < 12; i++) { ma += chroma[i]; mb += prof[i]; }
            ma /= 12; mb /= 12;
            double num = 0, da = 0, db = 0;
            for (int i = 0; i < 12; i++)
            {
                double a = chroma[(i + tonic) % 12] - ma, b = prof[i] - mb;
                num += a * b; da += a * a; db += b * b;
            }
            return num / Math.Sqrt(da * db + 1e-12);
        }

        private static bool Same(float[] a, float[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }

        private static void Fft(double[] re, double[] im)
        {
            int n = re.Length;
            for (int i = 1, j = 0; i < n; i++)
            {
                int bit = n >> 1;
                for (; (j & bit) != 0; bit >>= 1) j ^= bit;
                j ^= bit;
                if (i < j)
                {
                    (re[i], re[j]) = (re[j], re[i]);
                    (im[i], im[j]) = (im[j], im[i]);
                }
            }
            for (int len = 2; len <= n; len <<= 1)
            {
                double ang = -2 * Math.PI / len;
                double wr = Math.Cos(ang), wi = Math.Sin(ang);
                for (int i = 0; i < n; i += len)
                {
                    double cr = 1, ci = 0;
                    for (int k = 0; k < len / 2; k++)
                    {
                        int a = i + k, b = a + len / 2;
                        double xr = re[b] * cr - im[b] * ci, xi = re[b] * ci + im[b] * cr;
                        re[b] = re[a] - xr; im[b] = im[a] - xi;
                        re[a] += xr; im[a] += xi;
                        double t = cr * wr - ci * wi;
                        ci = cr * wi + ci * wr;
                        cr = t;
                    }
                }
            }
        }
    }
}
