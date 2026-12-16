using System;

namespace ArrowDynamics.Core
{
    // The compositions. Grid notation is documented on Part.N / Part.D. Every bar ends with "|", which the parser checks.
    public static partial class MusicBank
    {
        private static string R(int n, string s) => MusicText.Rep(n, s);

        // ================================================================== MENU
        // Bb major, 4/4, 92 bpm (boss 100). Intro 4 | A 8 | B 8 | Outro 4 = 24 bars.
        // Wry: tiptoeing bassoon and pizzicato; a little grand: horns, timpani and the hero motif in full brass.
        private static Song Menu(int sr, uint seed, bool intense)
        {
            var s = new Song(sr, seed, intense ? 100 : 92, 4, 4, 24) { EchoStepsL = 3, EchoStepsR = 4, EchoFb = 0.28, VerbFb = 0.82 };
            s.Prog("Bb | Gm | Eb | F7 |" +
                   "Bb | Gm | Eb | F | Bb | Gm7 | C7 | F7 |" +
                   "Eb | F | Dm | Gm | Cm7 | F7 | Bb | Gb F7 |" +
                   "Bb | Eb Ebm | Bb Gm | Cm7 F7 |");

            // the hero motif, stated plainly: rise a fifth, step down 4-3-2
            string a1 = "Bb4:4 F5:6 Eb5:2 D5:2 C5:2 | D5:8 .:2 Bb4:2 C5:2 D5:2 | Eb5:4 Bb5:6 Ab5:2 G5:2 F5:2 | G5:6 F5:2 C5:4 .:2 F4:2 |";
            string a2 = "Bb4:4 F5:6 Eb5:2 D5:2 C5:2 | D5:4 G5:4 F5:2 Eb5:2 D5:2 C5:2 | Bb4:4 C5:2 D5:2 E5:4 G5:4 | F5:10 .:2 A4:2 C5:2 |";
            var cl = s.Add(Clarinet(), 0.42, 0.12, 0.22, 0.25, 70);
            cl.At(3).N(".:14 F4:2 |").N(a1).N(a2);
            cl.At(21).N(".:8 Bb4:2' .:2 Gb4:2' .:2 | F4:2' .:6 .:8 |");

            var glock = s.Add(Glock(), 0.16, 0.45, 0.3, 0.3, 82);
            glock.Shift = 12;
            glock.At(8).N(a2);

            string b = "Eb4:4 Bb4:6 Ab4:2 G4:2 F4:2 | F4:4 C5:6 Bb4:2 A4:2 G4:2 | A4:8 D5:4 F5:4 | G5:6 F5:2 D5:4 Bb4:4 |" +
                       "C5:6 Bb4:2 G4:4 Eb5:4 | D5:6 C5:2 A4:4 F4:4 | Bb4:4 F5:6 Eb5:2 D5:2 C5:2 | Db5:4 Bb4:4 C5:4 A4:4 |";
            var tpt = s.Add(Brass(820), 0.4, -0.1, 0.18, 0.3, 65);
            tpt.At(12).N(b);
            glock.At(18).N("Bb4:4 F5:6 Eb5:2 D5:2 C5:2 | .:16 |");

            var horns = s.Add(Brass(430), 0.27, -0.35, 0.05, 0.35, 58);
            horns.Voices = 3;
            horns.At(12).N(R(7, "x:16 |") + "x:8 x:8 |");

            var str = s.Add(Strings(1300), 0.2, 0.3, 0.05, 0.4, 64);
            str.At(4).N(R(8, "x:16 |")).N(R(7, "x:16 |") + "x:8 x:8 |").N("x:16 | x:8 x:8 | x:8 x:8 | x:8 x:8 |");

            var bsn = s.Add(Bassoon(), 0.42, -0.2, 0.1, 0.18, 50);
            bsn.At(0).N("Bb2:2 .:2 D3:2 .:2 F3:2 .:2 D3:2 .:2 | G2:2 .:2 Bb2:2 .:2 D3:2 .:2 Bb2:2 C3:2 |" +
                        "Eb3:2 .:2 G3:2 .:2 Bb3:2 .:2 A3:2 Ab3:2 | G3:2 .:2 F3:2 .:2 Eb3:2 .:2 C3:2 .:2 |");
            bsn.N(R(8, ".:2 3:2' .:2 5:2' .:2 3:2' .:2 5:2' |"));
            bsn.At(20).N("D3:2 .:2 F3:2 .:2 Bb3:2 .:2 A3:2 Ab3:2 | G3:2 .:2 Bb3:2 .:2 Gb3:2 .:2 Bb3:2 .:2 |" +
                          "F3:2 .:2 D3:2 .:2 G3:2 .:2 Bb3:2 .:2 | C3:2 Eb3:2 G3:2 Bb3:2 A3:2 F3:2 Eb3:2 C3:2 |");

            var pz = s.Add(Pizz(), 0.62, 0.05, 0, 0.2, 45);
            pz.At(0).N(R(4, "1:4 .:4 5_:4 .:4 |")).N(R(8, "1:4 .:4 5_:4 .:4 |"))
              .N(R(7, "1:4 .:4 1:4 5_:4 |") + "1:4 .:4 1:4 .:4 |").N(R(4, "1:4 .:4 1:4 .:4 |"));

            var low = s.Add(LowStrings(), 0.4, 0, 0, 0.2, 40);
            low.At(12).N(R(7, "1:16 |") + "1:8 1:8 |");

            var timp = s.Add(Timpani(), 0.45, 0.0, 0, 0.25, 41);
            timp.At(0).N("1:4 .:12 | .:16 | .:16 | 1:4 .:12 |");
            timp.At(12).N(R(7, (intense ? "1:2! 1:2 1:2 1:2 5_:2 5_:2 5_:2 5_:2 |" : "1:4! .:4 5_:4 .:4 |")) + "1:8 1:8* |");
            timp.At(23).N("1:8 1:8* |");

            var rim = s.Add(new Kit(Dk.Rim), 0.22, 0.25, 0, 0.15);
            rim.At(0).D(R(12, "....x.......x... |"));
            rim.At(20).D(R(4, "....x.......x... |"));
            var bd = s.Add(new Kit(Dk.BassDrum), 0.4, 0, 0, 0.2);
            bd.At(12).D(R(8, "x.......x....... |"));
            var cym = s.Add(new Kit(Dk.Crash), 0.16, -0.3, 0, 0.3);
            cym.At(12).D("X............... |");
            cym.At(18).D("x............... |");

            if (intense)
            {
                var sn = s.Add(new Kit(Dk.SnareMil), 0.3, -0.15, 0, 0.2);
                sn.At(0).D(R(23, "x..ox.x.x..ox.ox |") + "x.x.x.x.RRRRRRRR |");
                var stab = s.Add(Brass(700), 0.25, 0.3, 0.1, 0.25, 62);
                stab.Voices = 3;
                stab.At(4).N(R(8, ".:2 x:2 .:4 .:2 x:2 .:4 |"));
            }
            return s;
        }

        private static Song Medieval(int sr, uint seed, bool intense) => Menu(sr, seed, intense);
        private static Song Prehistoric(int sr, uint seed, bool intense) => Menu(sr, seed, intense);
        private static Song Roman(int sr, uint seed, bool intense) => Menu(sr, seed, intense);
        private static Song West(int sr, uint seed, bool intense) => Menu(sr, seed, intense);
        private static Song Sixties(int sr, uint seed, bool intense) => Menu(sr, seed, intense);
        private static Song Future(int sr, uint seed, bool intense) => Menu(sr, seed, intense);
    }
}
