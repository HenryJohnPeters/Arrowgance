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
            var cl = s.Add(Clarinet(), -17, 0.12, 0.22, 0.25, 70);
            cl.At(3).N(".:14 F4:2 |").N(a1).N(a2);
            cl.At(21).N(".:8 Bb4:2' .:2 Gb4:2' .:2 | F4:2' .:6 .:8 |");

            var glock = s.Add(Glock(), -26, 0.45, 0.3, 0.3, 82);
            glock.Shift = 12;
            glock.At(8).N(a2);

            string b = "Eb4:4 Bb4:6 Ab4:2 G4:2 F4:2 | F4:4 C5:6 Bb4:2 A4:2 G4:2 | A4:8 D5:4 F5:4 | G5:6 F5:2 D5:4 Bb4:4 |" +
                       "C5:6 Bb4:2 G4:4 Eb5:4 | D5:6 C5:2 A4:4 F4:4 | Bb4:4 F5:6 Eb5:2 D5:2 C5:2 | Db5:4 Bb4:4 C5:4 A4:4 |";
            var tpt = s.Add(Brass(820), -16, -0.1, 0.18, 0.3, 65);
            tpt.At(12).N(b);
            glock.At(18).N("Bb4:4 F5:6 Eb5:2 D5:2 C5:2 | .:16 |");

            var horns = s.Add(Brass(430), -23, -0.35, 0.05, 0.35, 58);
            horns.Voices = 3;
            horns.At(12).N(R(7, "x:16 |") + "x:8 x:8 |");

            var str = s.Add(Strings(1300), -25, 0.3, 0.05, 0.4, 64);
            str.At(4).N(R(8, "x:16 |")).N(R(7, "x:16 |") + "x:8 x:8 |").N("x:16 | x:8 x:8 | x:8 x:8 | x:8 x:8 |");

            var bsn = s.Add(Bassoon(), -22, -0.2, 0.1, 0.18, 50);
            bsn.At(0).N("Bb2:2 .:2 D3:2 .:2 F3:2 .:2 D3:2 .:2 | G2:2 .:2 Bb2:2 .:2 D3:2 .:2 Bb2:2 C3:2 |" +
                        "Eb3:2 .:2 G3:2 .:2 Bb3:2 .:2 A3:2 Ab3:2 | G3:2 .:2 F3:2 .:2 Eb3:2 .:2 C3:2 .:2 |");
            bsn.N(R(8, ".:2 3:2' .:2 5:2' .:2 3:2' .:2 5:2' |"));
            bsn.At(20).N("D3:2 .:2 F3:2 .:2 Bb3:2 .:2 A3:2 Ab3:2 | G3:2 .:2 Bb3:2 .:2 Gb3:2 .:2 Bb3:2 .:2 |" +
                          "F3:2 .:2 D3:2 .:2 G3:2 .:2 Bb3:2 .:2 | C3:2 Eb3:2 G3:2 Bb3:2 A3:2 F3:2 Eb3:2 C3:2 |");

            var pz = s.Add(Pizz(), -20, 0.05, 0, 0.2, 45);
            pz.At(0).N(R(4, "1:4 .:4 5_:4 .:4 |")).N(R(8, "1:4 .:4 5_:4 .:4 |"))
              .N(R(7, "1:4 .:4 1:4 5_:4 |") + "1:4 .:4 1:4 .:4 |").N(R(4, "1:4 .:4 1:4 .:4 |"));

            var low = s.Add(LowStrings(), -23, 0, 0, 0.2, 40);
            low.At(12).N(R(7, "1:16 |") + "1:8 1:8 |");

            var timp = s.Add(Timpani(), -21, 0.0, 0, 0.25, 41);
            timp.At(0).N("1:4 .:12 | .:16 | .:16 | 1:4 .:12 |");
            timp.At(12).N(R(7, (intense ? "1:2! 1:2 1:2 1:2 5_:2 5_:2 5_:2 5_:2 |" : "1:4! .:4 5_:4 .:4 |")) + "1:8 1:8* |");
            timp.At(23).N("1:8 1:8* |");

            var rim = s.Add(new Kit(Dk.Rim), -29, 0.25, 0, 0.15);
            rim.At(0).D(R(12, "....x.......x... |"));
            rim.At(20).D(R(4, "....x.......x... |"));
            var bd = s.Add(new Kit(Dk.BassDrum), -22, 0, 0, 0.2);
            bd.At(12).D(R(8, "x.......x....... |"));
            var cym = s.Add(new Kit(Dk.Crash), -29, -0.3, 0, 0.3);
            cym.At(12).D("X............... |");
            cym.At(18).D("x............... |");

            if (intense)
            {
                var sn = s.Add(new Kit(Dk.SnareMil), -27, -0.15, 0, 0.2);
                sn.At(0).D(R(23, "x..ox.x.x..ox.ox |") + "x.x.x.x.RRRRRRRR |");
                var stab = s.Add(Brass(700), -24, 0.3, 0.1, 0.25, 62);
                stab.Voices = 3;
                stab.At(4).N(R(8, ".:2 x:2 .:4 .:2 x:2 .:4 |"));
            }
            return s;
        }

        // ================================================================== MEDIEVAL
        // D Dorian, lilting 6/8 (dotted quarter = 64, boss 72) on a 16th grid (12 steps a bar).
        // Intro 4 | A 8 | A' 8 | B 8 | Coda 4 = 32 bars. Lute arpeggios, recorder lead, gittern strums, gamba bass, frame drum.
        private static Song Medieval(int sr, uint seed, bool intense)
        {
            var s = new Song(sr, seed, intense ? 72 : 64, 6, 2, 32)
            { EchoStepsL = 6, EchoStepsR = 4, EchoFb = 0.24, VerbFb = 0.83, VerbSize = 1.1, Humanize = 0.006 };
            s.Prog("Dm | C | Dm | C |" +
                   "Dm | C | G | Dm | F | C | G Am | Dm |" +
                   "Dm | C | G | Dm | F | C | G Am | Dm |" +
                   "F | C | G | Dm | F | C | Em | A |" +
                   "Dm | C | G Am | Dm |");

            // the motif as a jig: D up to A, then G-F-E stepping down, long-short
            string a = "D5:4 A5:6 G5:2 | F5:2 E5:2 D5:2 E5:6 | D5:4 B4:2 G4:4 B4:2 | A4:6 .:4 A4:2 |" +
                       "D5:4 A5:6 G5:2 | F5:2 E5:2 D5:2 C5:4 E5:2 | D5:2 C5:2 B4:2 C5:2 B4:2 A4:2 | D5:6 .:4 A4:2 |";
            string a2 = "D5:4 A5:6 G5:2 | F5:2 G5:2 A5:2 G5:4 E5:2 | D5:4 G5:2 B5:4 A5:2 | A5:6 F5:4 E5:2 |" +
                        "F5:4 C5:2 A4:4 C5:2 | E5:4 G5:2 E5:4 C5:2 | B4:2 C5:2 D5:2 E5:2 D5:2 C5:2 | D5:8 .:4 |";
            string b = "C5:6 A4:4 C5:2 | E5:6 G5:4 E5:2 | D5:4 B4:2 D5:4 G5:2 | F5:6 E5:4 D5:2 |" +
                       "C5:4 F5:2 A5:4 G5:2 | G5:4 E5:2 C5:4 E5:2 | B4:4 E5:2 G5:4 E5:2 | C#5:6 E5:4 A4:2 |";
            string coda = "D5:4 A5:6 G5:2 | F5:2 E5:2 D5:2 E5:6 | D5:4 B4:2 C5:4 A4:2 | D5:10 .:2 |";
            var rec = s.Add(Recorder(), -16, 0.1, 0.16, 0.3, 74);
            rec.At(3).N(".:10 A4:2 |").N(a).N(a2).N(b).N(coda);

            string arp = "1:2 5:2' 8:2' 3^:2 8:2' 5:2' |", split = "1:2 5:2' 8:2' 1:2 5:2' 8:2' |";
            string sect = R(6, arp) + split + arp;
            var lute = s.Add(Lute(), -20, -0.3, 0.1, 0.25, 55);
            lute.At(0).N(R(4, "1:4 5:2' 8:4 5:2' |")).N(sect).N(sect).N(R(8, arp)).N(arp + arp + split + "1:2 5:2' 8:2' 3^:6 |");

            var git = s.Add(Pluck2(), -25, 0.35, 0.08, 0.3, 64);
            git.Voices = 3;
            git.Strum = 0.016;
            string strum = "x:6 x:4' x:2' |";
            git.At(12).N(R(6, strum) + "x:6 x:6 |" + strum).N(R(8, strum));

            var gamba = s.Add(LowStrings(), -22, 0, 0, 0.2, 43);
            string gb = intense ? "1:2 1:2 1:2 5_:2 1:2 5_:2 |" : "1:6 5_:6 |", gs = intense ? "1:2 1:2 1:2 1:2 1:2 1:2 |" : "1:6 1:6 |";
            gamba.At(0).N(R(4, "1:12 |")).N(R(6, gb) + gs + gb).N(R(6, gb) + gs + gb).N(R(8, gb)).N(gb + gb + gs + "1:12 |");

            var low = s.Add(new Kit(Dk.FrameLow), -21, -0.1, 0, 0.18);
            low.At(0).D(R(32, "X.....x..... |"));
            var high = s.Add(new Kit(Dk.FrameHigh), -26, 0.2, 0, 0.18);
            high.At(4).D(R(28, intense ? "o.o.x.o.x.xo |" : "..o.x...x.x. |"));
            var tamb = s.Add(new Kit(Dk.Tamb), -30, 0.4, 0, 0.2);
            if (intense) tamb.At(0).D(R(32, "x...o.x...o. |"));
            else tamb.At(20).D(R(8, "x...o.x...o. |"));

            if (intense)
            {
                var reed = s.Add(Bassoon(), -24, -0.2, 0.05, 0.2, 62);
                reed.Shift = -12;
                reed.At(4).N(a).N(a2).N(b);
            }
            return s;
        }

        // ================================================================== PREHISTORIC
        // A minor pentatonic over a drone, 4/4 at 76 (boss 84). Intro 4 | A 8 | B 4 | A' 4 = 20 bars.
        // Huge sparse hide drums, a hollow log, bone clicks, a breathy flute and a slowly breathing open-fifth drone.
        private static Song Prehistoric(int sr, uint seed, bool intense)
        {
            var s = new Song(sr, seed, intense ? 84 : 76, 4, 4, 20)
            { EchoStepsL = 6, EchoStepsR = 8, EchoFb = 0.36, EchoTone = 2000, VerbFb = 0.86, VerbSize = 1.35, Humanize = 0.008 };
            s.Prog("A5 | A5 | A5 | A5 |" +
                   "A5 | A5 | G5 | A5 | C5 | G5 | D5 | E5 |" +
                   "D5 | D5 | C5 | E5 |" +
                   "A5 | G5 | E5 | A5 |");
            string fa = "A4:4 E5:6 D5:2 C5:4 | D5:2 C5:2 A4:8 .:4 | G4:4 D5:6 C5:2 A4:4 | A4:12 .:2 E4:2 |" +
                        "G4:2 A4:2 C5:4 E5:6 D5:2 | D5:4 C5:2 D5:2 G4:8 | A4:6 C5:2 D5:8 | E5:12 .:4 |";
            string fb = "A5:6 G5:2 E5:4 D5:4 | E5:2 G5:2 A5:4 G5:2 E5:2 D5:4 | C5:6 D5:2 E5:4 G5:4 | E5:8 D5:2 C5:2 A4:4 |";
            string fc = "A4:4 E5:6 D5:2 C5:4 | D5:2 C5:2 G4:8 .:4 | C5:4 A4:4 G4:4 E4:4 | A4:12 .:4 |";
            var flute = s.Add(Flute(), -14, 0.1, 0.25, 0.35, 72);
            flute.At(3).N(".:14 E4:2 |").N(fa).N(fb).N(fc);

            var drone = s.Add(Drone(), -21, 0, 0.05, 0.3, 45);
            drone.Voices = 2;
            drone.Legato = 1.04;
            drone.At(0).N("x:64 |").N("x:32 | x:16 | x:16 | x:16 | x:16 | x:16 | x:16 |").N("x:32 | x:16 | x:16 |").N("x:16 | x:16 | x:16 | x:16 |");

            var big = s.Add(new Kit(Dk.BigDrum), -20, -0.1, 0.05, 0.3);
            string bigA = "X.........x..... | X.......x....x.. |";
            if (intense) big.At(0).D(R(20, "X..x..x.X.x.x..x |"));
            else big.At(0).D("X...........x... | X.......x....... | X...........x... | X.......x...x.x. |")
                     .D(R(4, bigA)).D(R(4, "X..x..x.X..x..x. |")).D(R(2, bigA));
            var log = s.Add(new Kit(Dk.LogDrum), -23, 0.3, 0.1, 0.3);
            string logA = "....x.......x... | ....x.....x.x... |";
            if (intense) log.At(0).D(R(20, "x.x.x.x.x.x.x.xx |"));
            else log.At(0).D(R(2, "....x.......x... | ......x.....x.x. |")).D(R(4, logA)).D(R(4, "..x...x...x.x.x. |")).D(R(2, logA));
            var bones = s.Add(new Kit(Dk.Bones), -26, -0.4, 0.15, 0.25);
            bones.At(2).D(R(2, "..x...x...x...x. |")).D(R(8, ".x..x..x..x...x. |")).D(R(4, "x.xx.x.xx.xx.x.x |"));
            var shaker = s.Add(new Kit(Dk.Shaker, 0.8), -31, 0.45, 0, 0.2);
            if (intense) shaker.At(0).D(R(20, "xoxoxoxoxoxoxoxo |"));
            else shaker.At(12).D(R(4, "xoxoxoxoxoxoxoxo |"));

            if (intense)
            {
                // a mammoth-horn call answering the flute
                var horn = s.Add(Brass(300), -21, -0.3, 0.2, 0.4, 57);
                horn.At(0).N(R(10, "A3:12 .:4 | E4:6 D4:2 C4:8 |"));
            }
            return s;
        }

        // ================================================================== ROMAN
        // C minor, martial 4/4 at 108 (boss 116). Intro 4 | A 8 | B 8 | A' 4 | Coda 4 = 28 bars.
        // Field drum and bass drum, timpani, trombone bass, driving low strings; trumpet fanfares, a horn melody in Eb.
        private static Song Roman(int sr, uint seed, bool intense)
        {
            var s = new Song(sr, seed, intense ? 116 : 108, 4, 4, 28)
            { EchoStepsL = 3, EchoStepsR = 4, EchoFb = 0.2, VerbFb = 0.84, VerbSize = 1.25 };
            s.Prog("Cm | Cm | Ab | G |" +
                   "Cm | Ab | Bb | Eb | Ab | Fm | G | G |" +
                   "Eb | Bb | Cm | Ab | Eb | Bb | Ab | G |" +
                   "Cm | Ab | Fm G | Cm |" +
                   "Ab | Bb | G | G |");
            string fan = "C5:4 G5:6 F5:2 Eb5:2 D5:2 | Eb5:8 C5:2 C5:1 C5:1 Eb5:4 | D5:4 F5:6 Eb5:2 D5:2 C5:2 | Bb4:8 .:4 G4:2 G4:2 |" +
                         "C5:4 Ab5:6 G5:2 F5:2 Eb5:2 | F5:8 Ab5:4 C6:4 | B5:6 G5:2 D5:4 B4:4 | G5:8 F5:2 Eb5:2 D5:2 B4:2 |";
            string hornB = "Eb4:4 Bb4:6 Ab4:2 G4:2 F4:2 | F4:8 D4:4 F4:4 | G4:4 C5:6 Bb4:2 Ab4:2 G4:2 | Ab4:8 C5:4 Eb5:4 |" +
                           "Eb5:6 D5:2 C5:2 Bb4:2 G4:4 | F4:4 Bb4:4 D5:8 | C5:6 Bb4:2 Ab4:4 C5:4 | B4:8 D5:4 G4:4 |";
            string fan2 = "C5:4 G5:6 F5:2 Eb5:2 D5:2 | Eb5:4 C5:4 Ab4:4 C5:4 | F5:4 Ab5:4 G5:4 B4:4 | C5:12 .:4 |";
            string call = ".:16 | .:16 | G4:2 G4:1 G4:1 D5:4 G4:2 G4:1 G4:1 D5:4 | G5:8 .:4 G4:2 G4:2 |";
            var tpt = s.Add(Brass(900), -15, 0.15, 0.15, 0.3, 70);
            tpt.At(3).N(".:12 G4:2 G4:2 |").N(fan);
            tpt.At(20).N(fan2).N(call);

            var hmel = s.Add(Brass(560), -16, -0.2, 0.12, 0.32, 62);
            hmel.At(12).N(hornB);
            var hpad = s.Add(Brass(420), -23, -0.35, 0.05, 0.35, 58);
            hpad.Voices = 3;
            hpad.At(4).N(R(8, "x:16 |")).At(20).N("x:16 | x:16 | x:8 x:8 | x:16 |").N(R(4, "x:16 |"));
            var str = s.Add(Strings(1400), -25, 0.35, 0.05, 0.4, 62);
            str.At(12).N(R(8, "x:16 |"));

            var tbn = s.Add(Brass(320), -22, -0.05, 0, 0.2, 43);
            tbn.At(0).N(R(28, "1:6 1:2 5_:4 1:4 |"));
            var ost = s.Add(LowStrings(), -24, 0.2, 0, 0.15, 48);
            ost.Legato = 0.7;
            ost.At(0).N(R(28, intense ? "1 1 1 1 5 5 5 5 8 8 8 8 5 5 5 5 |" : "1:2 1:2 5:2 1:2 8:2 1:2 5:2 1:2 |"));

            var timp = s.Add(Timpani(), -19, 0.05, 0, 0.3, 41);
            string tA = intense ? "1:2! 1:2 5_:2 1:2 1:2 1:2 5_:2 5_:2 |" : "1:4! .:8 5_:4 |";
            timp.At(0).N("1:4 .:4 1:2 1:2 5_:4 | 1:4 .:4 1:2 1:2 5_:4 | 1:4 .:8 1:4 | 1:8 1:8* |")
                .N(R(8, tA)).N(R(8, intense ? tA : "1:8 5_:8 |")).N(R(4, tA)).N("1:4! .:12 | 1:4! .:12 | 1:16* | 1:16* |");

            var sn = s.Add(new Kit(Dk.SnareMil), -25, -0.15, 0, 0.22);
            sn.At(0).D(R(27, intense ? "fooxXoxoxooxXoxr |" : "f..ox.x.x..ox.xr |") + "RRRRRRRRRRRRRRRR |");
            var bd = s.Add(new Kit(Dk.BassDrum), -23, 0, 0, 0.25);
            bd.At(0).D(R(28, intense ? "X...x...X...x... |" : "X.......x....... |"));
            var cym = s.Add(new Kit(Dk.Crash), -29, -0.3, 0, 0.3);
            foreach (int bar in new[] { 4, 12, 20 }) cym.At(bar).D("X............... |");

            if (intense)
            {
                var stab = s.Add(Brass(800), -24, 0.4, 0.1, 0.25, 64);
                stab.Voices = 3;
                stab.At(4).N(R(24, ".:2 x:2 .:6 x:2 .:4 |"));
            }
            return s;
        }

        // ================================================================== WEST
        // A major with blue notes, shuffle 4/4 at 104 (boss 112), swung 8th grid. Intro 4 | A 12-bar blues | B 8 | Outro 4 = 28 bars.
        // Twangy boom-chick guitar, harmonica-like reed lead with scoops, upright bass, woodblock clip-clop, brushes.
        private static Song West(int sr, uint seed, bool intense)
        {
            var s = new Song(sr, seed, intense ? 112 : 104, 2, 4, 28)
            { Swing = 0.64, EchoStepsL = 3, EchoStepsR = 2, EchoFb = 0.24, EchoTone = 2200, VerbFb = 0.8, VerbSize = 0.9, Humanize = 0.005 };
            s.Prog("A | D | A | E7 |" +
                   "A | A | A | A7 | D | D | A | A | E7 | D | A | E7 |" +
                   "D | A | D | A | B7 | B7 | E | E7 |" +
                   "A | D | A | E7 |");
            string h = "A4:2 E5:3 D5:1 C#5:1 B4:1 | C#5:4~ .:2 A4:1 B4:1 | C#5:2 E5:2 F#5:1 E5:1 C#5:2 | G5:3~ E5:1 C#5:2 A4:2 |" +
                       "A4:2 F#5:3 E5:1 D5:1 C5:1 | A4:4~ .:2 F#4:1 A4:1 | C#5:2 B4:1 A4:1 C5:2~ A4:2 | E4:6 .:1 E4:1 |" +
                       "B4:2 E5:3 D5:1 B4:1 G#4:1 | A4:2 F#4:2 D5:2 C5:1 B4:1 | A4:4 C#5:2 E5:2 | D5:3 B4:1 G#4:2 E4:2 |";
            string hOut = "A4:2 E5:3 D5:1 C#5:1 B4:1 | A4:4~ F#4:2 D4:2 | E4:2 A4:2 C5:1~ C#5:3 | B4:4 .:4 |";
            var harp = s.Add(Harmonica(), -16, 0.15, 0.15, 0.25, 69);
            harp.At(3).N(".:7 E4:1 |").N(h);
            harp.At(24).N(hOut);

            string g = "F#4:1 A4:1 D5:2 C5:1 A4:1 F#4:2 | E4:1 A4:1 C#5:2 C5:1~ A4:1 E4:2 | D4:1 F#4:1 A4:1 D5:1 E5:2 D5:2 | C#5:3 A4:1 E4:4 |" +
                       "D#4:1 F#4:1 A4:1 B4:1 D#5:2 B4:2 | A4:2 F#4:2 D#4:2 B3:2 | E4:1 G#4:1 B4:1 E5:1 G#5:2 E5:2 | D5:2 B4:2 G#4:1 E4:1 D4:2 |";
            var lead = s.Add(Twang(), -17, -0.2, 0.25, 0.3, 62);
            lead.At(16).N(g);

            var rhy = s.Add(Twang(), -21, 0.3, 0.05, 0.2, 52);
            rhy.Voices = 3;
            rhy.Strum = 0.011;
            rhy.Legato = 0.6;
            rhy.At(0).N(R(28, "1:2 x:2' 5_:2 x:2' |"));

            var bass = s.Add(Upright(), -18, 0, 0, 0.12, 40);
            string walk = "1:2 3:2 5:2 6:2 |", two = "1:4 5_:4 |";
            bass.At(0).N(R(4, intense ? walk : two)).N(R(20, walk)).N(R(4, intense ? walk : two));

            var hi = s.Add(new Kit(Dk.BlockHi), -25, -0.35, 0, 0.15);
            hi.At(0).D(R(28, "x..ox..o |"));
            var lo = s.Add(new Kit(Dk.BlockLo), -26, -0.15, 0, 0.15);
            lo.At(0).D(R(28, "..x...x. |"));
            var tap = s.Add(new Kit(Dk.BrushTap), -28, 0.1, 0, 0.2);
            tap.At(intense ? 0 : 4).D(R(intense ? 28 : 24, intense ? "oxoxoxox |" : "..x...x. |"));
            var swish = s.Add(new Kit(Dk.BrushSwish), -31, -0.1, 0, 0.2);
            swish.At(4).D(R(24, "x...x... |"));
            if (intense)
            {
                var sn = s.Add(new Kit(Dk.Snare), -24, 0.05, 0, 0.2);
                sn.At(0).D(R(27, "..x...x. |") + "..x.rrrr |");
                var shk = s.Add(new Kit(Dk.Shaker), -30, 0.4, 0, 0.15);
                shk.At(0).D(R(28, "xoxoxoxo |"));
            }
            return s;
        }

        // ================================================================== SIXTIES
        // E minor spy jazz, swing 4/4 at 132 (boss 144). Intro 4 | A 8 | A2 8 | Bridge 8 | Outro 4 = 32 bars.
        // Walking upright bass, swung ride and brushes, organ stabs, vibraphone lead, a reverb-drenched twang guitar riff.
        private static Song Sixties(int sr, uint seed, bool intense)
        {
            var s = new Song(sr, seed, intense ? 144 : 132, 2, 4, 32)
            { Swing = 0.64, EchoStepsL = 3, EchoStepsR = 4, EchoFb = 0.3, EchoTone = 2400, VerbFb = 0.84, VerbSize = 1.15, Humanize = 0.004 };
            s.Prog("Em | C7 | Em | B7 |" +
                   "Em | Em | Am7 | D7 | Gmaj7 | Cmaj7 | F#m7b5 | B7 |" +
                   "Em | Em | Am7 | D7 | Gmaj7 | Cmaj7 | F#m7b5 | B7 |" +
                   "Cmaj7 | Bm7 | Am7 | D7 | Gmaj7 | C7 | F#m7b5 | B7b9 |" +
                   "Em | C7 | Em | B7 |");
            string riff = "E3:1 G3:1 B3:2 C4:1 B3:1 Bb3:1 G3:1 | E3:1 G3:1 Bb3:2 C4:2 Bb3:1 G3:1 |" +
                          "E3:1 G3:1 B3:2 C4:1 B3:1 Bb3:1 G3:1 | F#3:1 A3:1 B3:2 D#4:2 C4:1 B3:1 |";
            string v1 = "E5:2 B5:3 A5:1 G5:1 F#5:1 | G5:4 .:2 E5:1 F#5:1 | G5:3 E5:1 .:2 C5:1 B4:1 | A4:2 C5:2 F#5:3 .:1 |" +
                        "F#5:2 D5:3 B4:1 G4:1 A4:1 | B4:4 G4:2 E4:2 | A4:2 C5:2 E5:2 C5:1 A4:1 | D#5:4 .:3 B4:1 |";
            string v2 = "E5:2 B5:3 A5:1 G5:1 F#5:1 | G5:2 F#5:1 F5:1 E5:4 | C6:3 B5:1 A5:2 E5:2 | F#5:2 D5:2 C5:2 A4:2 |" +
                        "B4:2 D5:2 F#5:3 G5:1 | E5:6 .:2 | C5:2 A4:1 C5:1 E5:2 D#5:2 | B4:6 .:2 |";
            string bridge = "E4:3 G4:1 B4:2 G4:2 | F#4:3 D4:1 A4:2 F#4:2 | C5:3 A4:1 E4:2 G4:2 | F#4:2 A4:2 C5:2 D5:2 |" +
                            "B4:3 G4:1 D4:2 F#4:2 | Bb4:3 G4:1 E4:2 C4:2 | A4:2 C5:2 E5:2 F#5:2 | D#5:2 C5:2 A4:2 F#4:2 |";
            var vib = s.Add(Vibes(), -16, 0.25, 0.2, 0.3, 74);
            vib.At(3).N(".:7 B4:1 |").N(v1).N(v2);
            if (intense) vib.At(28).N("E5:2 B5:3 A5:1 G5:1 F#5:1 | G5:4 .:4 | E5:2 B5:3 A5:1 G5:1 F#5:1 | D#5:4 .:4 |");

            var gtr = s.Add(Twang(), -18, -0.3, 0.3, 0.4, 55);
            gtr.At(0).N(riff);
            gtr.At(20).N(bridge).N(riff);

            var bass = s.Add(Upright(), -18, 0.05, 0, 0.12, 40);
            Walk(s, bass, 0, 32, seed * 7 + 5);

            var org = s.Add(Organ(), -23, 0.4, 0.08, 0.25, 62);
            org.Voices = 4;
            string stab = ".:3 x:1' .:2 x:2 |";
            if (intense) org.At(0).N(R(32, stab));
            else org.At(12).N(R(8, stab)).N(R(8, "x:8 |")).N(R(4, stab));

            var ride = s.Add(new Kit(Dk.Ride), -27, 0.3, 0, 0.2);
            ride.At(0).D(R(32, "x.xxx.xx |"));
            var hat = s.Add(new Kit(Dk.HatPedal), -31, -0.2, 0, 0.1);
            hat.At(0).D(R(32, "..x...x. |"));
            var brush = s.Add(new Kit(Dk.BrushTap), -31, -0.1, 0, 0.2);
            brush.At(4).D(R(14, ".o...o.x | ..o.x..o |"));
            var kick = s.Add(new Kit(Dk.Kick, 0.9), -29, 0, 0, 0.1);
            kick.At(0).D(R(32, intense ? "x...x.o. |" : "x.....o. |"));
            if (intense)
            {
                var sn = s.Add(new Kit(Dk.Snare), -26, -0.1, 0, 0.2);
                sn.At(0).D(R(31, "..x..ox. |") + "..x.3333 |");
                var horn = s.Add(Brass(700), -23, -0.4, 0.1, 0.3, 60);
                horn.Voices = 3;
                horn.At(0).N(R(8, ".:6 x:2' | x:6 .:2 | .:8 | .:8 |"));
            }
            return s;
        }

        // ================================================================== FUTURE
        // F# minor, 4/4 at 120 (boss 128). Intro 4 | A 8 | B 8 | Break 4 | A' 8 = 32 bars.
        // 16th arpeggios, detuned saw pad, sub bass, crisp electronic kit; the "malfunction": buffer stutters, tape-stops, bit-crushed chirps.
        private static Song Future(int sr, uint seed, bool intense)
        {
            var s = new Song(sr, seed, intense ? 128 : 120, 4, 4, 32)
            { EchoStepsL = 3, EchoStepsR = 6, EchoFb = 0.36, EchoTone = 3000, VerbFb = 0.84, VerbSize = 1.2, Humanize = 0.0015 };
            s.Prog("F#m | D | A | E |" +
                   "F#m | D | A | E | F#m | D | Bm | C#7 |" +
                   "D | E | C#m | F#m | Bm | D | E | E |" +
                   "Bm | D | A | C#7 |" +
                   "F#m | D | A | E | F#m | D | Bm C#7 | C#7 |");
            string la = "F#4:4 C#5:6 B4:2 A4:2 G#4:2 | A4:8 .:4 F#4:2 A4:2 | C#5:4 E5:6 D5:2 C#5:2 B4:2 | B4:10 .:2 G#4:2 B4:2 |" +
                        "F#4:4 C#5:6 B4:2 A4:2 G#4:2 | A4:4 D5:4 F#5:4 E5:4 | D5:6 C#5:2 B4:4 F#4:4 | E#4:8 G#4:4 B4:4 |";
            string lb = "F#5:3 F#5:3 E5:2 D5:4 A4:4 | G#5:3 G#5:3 F#5:2 E5:4 B4:4 | E5:3 E5:3 C#5:2 B4:4 G#4:4 | A4:4 C#5:4 F#5:8 |" +
                        "F#5:3 F#5:3 E5:2 D5:4 B4:4 | A5:3 A5:3 F#5:2 D5:4 A4:4 | B4:3 E5:3 G#5:2 B5:8 | A5:4 G#5:4 E5:4 B4:4 |";
            string la2 = "F#4:4 C#5:6 B4:2 A4:2 G#4:2 | A4:8 .:4 F#4:2 A4:2 | C#5:4 E5:6 D5:2 C#5:2 B4:2 | B4:10 .:2 G#4:2 B4:2 |" +
                         "F#4:4 C#5:6 B4:2 A4:2 G#4:2 | A4:4 D5:4 F#5:4 E5:4 | D5:4 B4:4 E#4:4 G#4:4 | C#5:12 .:4 |";
            var lead = s.Add(Lead(), -16, 0.0, 0.22, 0.25, 70);
            lead.At(3).N(".:14 C#4:2 |").N(la).N(lb);
            lead.At(24).N(la2);

            var arp = s.Add(Arp(), -21, -0.3, 0.3, 0.2, 64);
            arp.At(0).N(R(32, "1 5 8 5 3^ 8 5 8 1 5 8 5 3^ 8 5 8 |"));
            var pad = s.Add(SawPad(), -24, 0.25, 0.1, 0.45, 60);
            pad.WidthMs = 9;
            pad.At(0).N(R(30, "x:16 |") + "x:8 x:8 | x:16 |");

            var sub = s.Add(SubBass(), -19.5, 0, 0, 0, 42);
            string sa = "1:3 1:3 1:2 1:3 1:3 8:2 |", sbb = "1:2 1:2 8:2 1:2 1:2 1:2 8:2 1:2 |";
            sub.At(0).N(R(4, "1:16 |")).N(R(8, intense ? sbb : sa)).N(R(8, sbb)).N(R(4, intense ? sbb : "1:16 |"))
               .N(R(6, sbb) + "1:2 1:2 8:2 1:2 1:2 1:2 8:2 1:2 |" + sbb);

            var kick = s.Add(new Kit(Dk.EKick), -20, 0, 0, 0.05);
            string four = "x...x...x...x... |";
            kick.At(4).D(R(8, intense ? four : "x.........x..... |")).D(R(8, four)).At(24).D(R(8, four));
            var snare = s.Add(new Kit(Dk.ESnare), -23, 0.05, 0.05, 0.2);
            snare.At(4).D(R(7, "........x....... |") + (intense ? "........x...xxXX |" : "........x....... |"))
                 .D(R(8, "....x.......x... |")).At(23).D(intense ? "............RRRR |" : "................ |").D(R(8, "....x.......x... |"));
            var clap = s.Add(new Kit(Dk.Clap), -27, -0.2, 0.1, 0.25);
            clap.At(12).D(R(8, "....x.......x... |")).At(24).D(R(8, "....x.......x... |"));
            var hat = s.Add(new Kit(Dk.EHat), -29, 0.35, 0, 0.1);
            hat.At(0).D(R(4, "..x...x...x...x. |")).D(R(8, "x.x.x.x.x.x.xox. |")).D(R(8, "xoxoxoxoxoxoxoxo |"))
               .D(R(4, "x...x...x...x.x. |")).D(R(8, "xoxoxoxoxoxoxoxo |"));
            var ohat = s.Add(new Kit(Dk.EHatO), -31, -0.35, 0.05, 0.15);
            ohat.At(12).D(R(8, "..x...x...x...x. |")).At(24).D(R(8, "..x...x...x...x. |"));

            var glitch = s.Add(new Kit(Dk.Glitch), -27, 0.5, 0.3, 0.2);
            foreach (var g in new[] { 1.81, 6.94, 14.44, 20.19, 22.69, 26.94, 30.38 })
                glitch.Add(g * 16, 1, 60, 0.8f);
            Stutter(s, 3 * 16 + 12, 1, 3);
            TapeStop(s, 11 * 16 + 12, 4);
            Stutter(s, 19 * 16 + 14, 0.5, 4);
            Stutter(s, 21 * 16 + 8, 2, 3);
            TapeStop(s, 23 * 16 + 8, 8);
            Stutter(s, 29 * 16 + 14, 0.5, 4);
            return s;
        }

        // ================================================================== EGYPT
        // D Phrygian dominant (Hijaz: D Eb F# G A Bb C), 4/4 at 100 bpm (boss 108), a slight lilt on the 16ths.
        // Intro 4 | A 8 | B 8 | A' 4 | Outro 4 = 28 bars. Harp ostinato over a tonic drone, a breathy ney lead, oud calls and
        // heterophony, frame drum in the Upper-Egyptian saidi rhythm, sistrum shakes. Boss: a low reed doubles the ney, temple
        // trumpets, a war drum and a busier kit.
        private static Song Egypt(int sr, uint seed, bool intense)
        {
            var s = new Song(sr, seed, intense ? 108 : 100, 4, 4, 28)
            { Swing = 0.54, EchoStepsL = 3, EchoStepsR = 6, EchoFb = 0.3, EchoTone = 2200, VerbFb = 0.85, VerbSize = 1.25, Humanize = 0.005 };
            s.Prog("D | Eb/D | D | Eb/D |" +
                   "D | D | Eb | D | Gm | Cm | Eb D | D |" +
                   "Gm | Gm | Cm | D | Gm | Eb | Cm | D |" +
                   "D | Eb | Cm D | D |" +
                   "D | D | Eb/D | Eb/D |");

            // the motif through the Hijaz tetrachord: D up to A, then G-F#-Eb, the augmented second doing the sly part
            string a = "D5:4 A5:6~ G5:2 F#5:2 Eb5:2 | D5:6 .:2 F#5:1 G5:1 A5:2 Bb5:2 A5:2 | Bb5:4 A5:2 G5:2 F#5:2 G5:2 Eb5:4 | D5:8 .:4 D4:2 F#4:2 |" +
                       "G4:4 D5:6~ C5:2 Bb4:2 A4:2 | Bb4:2 C5:2 Eb5:4 D5:2 C5:2 G4:4 | G4:2 Bb4:2 Eb5:4 F#5:2 G5:2 A5:4 | G5:2 F#5:2 Eb5:2 F#5:2 D5:6 .:2 |";
            string b = ".:16 | .:2 D5:2 Eb5:2 D5:2 C5:2 Bb4:2 A4:4 | .:16 | .:2 A4:2 C5:2 Eb5:2 F#5:4 A5:2 F#5:2 |" +
                       "G5:6 F#5:2 G5:2 A5:2 Bb5:4 | Bb5:4 A5:2 G5:2 Eb5:6 .:2 | Eb5:2 G5:2 C6:6~ Bb5:2 A5:2 G5:2 | F#5:4 Eb5:4 D5:2 C5:2 A4:2 C#5:2 |";
            string a2 = "D5:4 A5:6~ G5:2 F#5:2 Eb5:2 | Eb5:4 Bb5:6 A5:2 G5:2 F#5:2 | G5:2 F#5:2 Eb5:2 C5:2 D5:2 F#5:2 A5:4 | G5:2 F#5:2 Eb5:2 F#5:2 D5:8 |";
            var ney = s.Add(Ney(), -15, 0.1, 0.24, 0.35, 74);
            ney.At(3).N(".:12 Bb4:2 C5:2 |").N(a).N(b).N(a2);
            ney.At(24).N("D4:4 A4:6~ G4:2 F#4:2 Eb4:2 | D4:12 .:4 |");

            // oud: two sly calls in B (the motif on G, then a turn on C), then heterophony under the ney in A'
            string call1 = "G3:3 D4:3 C4:2' Bb3:2 A3:2 Bb3:1' A3:1 G3:2 |", call2 = "C4:3 G4:3 F#4:1' G4:1 Eb4:2 D4:2 Eb4:1' D4:1 C4:2 |";
            string het = "D4:4 A4:4 A4:2' G4:2 F#4:2 Eb4:2 | Eb4:4 Bb4:4 Bb4:2' A4:2 G4:2 F#4:2 |" +
                         "G4:2 F#4:2 Eb4:2 C4:2 D4:2 F#4:2 A4:2 A4:2' | G4:2 F#4:2 Eb4:2 F#4:2 D4:2 D4:2' D4:4 |";
            var oud = s.Add(Oud(), -18, 0.3, 0.15, 0.25, 55);
            oud.At(12).N(call1).At(14).N(call2).At(20).N(het);

            string hA = "1:3 5:3 8:2 5:3 3^:3 8:2 |", hB = "1:2 5:2 8:2 5:1' 8:1' 3^:2 8:2 5:2 3:2 |";
            string run = "1:2 5:2 8:2 5:2 1:1 3:1 5:1 8:1 3^:1 5^:1 8^:1 3^^:1 |";
            var harp = s.Add(Harp(), -20, -0.3, 0.12, 0.3, 62);
            harp.At(0).N(R(4, hA)).N(R(8, hB)).N(R(7, hA) + run).N(R(4, hB)).N(R(4, hA));

            var bass = s.Add(Oud(), -19, 0, 0, 0.15, 40);
            string bS = "1:4 .:2 1:2 1:4 .:2 5:2 |", bIn = "1:4 .:12 |", bBoss = "1:2 .:2 8:2 1:2 1:2 .:2 5:2 8:2 |";
            bass.At(0).N(R(4, intense ? bBoss : bIn)).N(R(20, intense ? bBoss : bS)).N(R(4, intense ? bBoss : bIn));

            // the drone drops out for B, so its return in A' lands as a homecoming
            var drone = s.Add(Drone(), -24, 0, 0, 0.3, 50);
            drone.Legato = 1.04;
            drone.At(0).N("D2:64 | D2:64 | D2:64 |").At(20).N("D2:64 | D2:64 |");
            drone.At(0).N("D3:64 | D3:64 | D3:64 |").At(20).N("D3:64 | D3:64 |");

            // doum (low skin) and tek (rim): maqsum D T . T D . T . to frame, saidi D T . D D . T . to drive
            string maqD = "X.......x....... |", saiD = "X.....x.x....... |", fillD = "X.....x.x...X.X. |";
            string maqT = "..x...x...o.x.o. |", saiT = "..x.o.....o.x.o. |", fillT = "..x.o.x.o.x.rrRR |", ghT = "..o...o.....o... |";
            var doum = s.Add(new Kit(Dk.FrameLow, 0.92), -20, -0.05, 0, 0.18);
            var tek = s.Add(new Kit(Dk.FrameHigh, 1.12), -25, 0.2, 0, 0.18);
            var sist = s.Add(new Kit(Dk.Tamb, 1.3), -29, 0.4, 0, 0.22);
            if (intense)
            {
                doum.At(0).D(R(7, R(3, saiD) + fillD));
                tek.At(0).D(R(7, R(3, "o.x.o.oxo.o.x.oo |") + fillT));
                sist.At(0).D(R(28, "o.x.r.o.o.x.r.o. |"));
            }
            else
            {
                doum.At(0).D(R(4, maqD)).D(R(7, saiD) + fillD).D(R(7, maqD) + fillD).D(R(3, saiD) + fillD).D(R(4, maqD));
                tek.At(2).D(R(2, ghT)).D(R(7, saiT) + fillT).D(R(7, maqT) + fillT).D(R(3, saiT) + fillT).D(R(2, maqT) + R(2, ghT));
                sist.At(2).D(R(26, "....r.......r..o |"));
            }

            if (intense)
            {
                var reed = s.Add(Bassoon(), -22, -0.2, 0.05, 0.2, 62);
                reed.Shift = -12;
                reed.At(4).N(a).N(b).N(a2);
                // temple trumpets: a rasping call to open and close, and the oud's calls doubled
                var tpt = s.Add(Brass(520), -19, -0.35, 0.1, 0.3, 62);
                string fan = "1:2! .:2 1:1' 1:1 5:6 .:4 | .:16 |";
                tpt.At(0).N(R(2, fan)).At(12).N(call1).At(14).N(call2).At(24).N(R(2, fan));
                var big = s.Add(new Kit(Dk.BigDrum), -21, 0, 0.05, 0.25);
                big.At(0).D(R(7, R(3, "X.......X....... |") + "X.......X...x.x. |"));
                var shk = s.Add(new Kit(Dk.Shaker), -31, -0.4, 0, 0.15);
                shk.At(0).D(R(28, "xoxoxoxoxoxoxoxo |"));
            }
            return s;
        }

        // ------------------------------------------------------------------ helpers

        /// <summary>
        /// Walking bass in quarter notes: the chord's bass note on beat 1, chord tones on 2 and 3 chosen for smooth motion, and a
        /// chromatic (or dominant) approach into the next bar's root on beat 4.
        /// </summary>
        private static void Walk(Song s, Part p, int bar0, int bars, uint seed, int lo = 31, int hi = 50)
        {
            var r = new AudioRng(seed);
            int beat = s.Spb, prev = (lo + hi) / 2;
            for (int b = bar0; b < bar0 + bars; b++)
            {
                for (int k = 0; k < 4; k++)
                {
                    double step = b * s.StepsPerBar + k * beat;
                    MChord c = s.ChordAt(step);
                    int m;
                    if (k == 0) m = Near(c.Bass, prev, lo, hi, false);
                    else if (k == 3)
                    {
                        MChord nx = s.ChordAt(step + beat);
                        int target = Near(nx.Bass, prev, lo + 1, hi - 1, false);
                        double u = r.Next();
                        m = u < 0.42 ? target + 1 : (u < 0.84 ? target - 1 : Near((nx.Bass + 7) % 12, prev, lo, hi, true));
                    }
                    else
                    {
                        int[] pool = { c.Third, c.Fifth, c.Seventh < 12 ? c.Seventh : c.Fifth, 12, k == 1 ? 2 : 5 };
                        int deg = pool[r.Int(pool.Length)];
                        m = Near((c.Root + deg) % 12, prev, lo, hi, true);
                    }
                    p.Add(step, beat, m, k == 0 ? 0.88f : (k == 2 ? 0.78f : 0.7f));
                    prev = m;
                }
            }
        }

        /// <summary>The pitch with class pc inside [lo, hi] nearest to prev (optionally never equal to it).</summary>
        private static int Near(int pc, int prev, int lo, int hi, bool avoidSame)
        {
            int best = -1, bd = int.MaxValue;
            for (int m = lo; m <= hi; m++)
            {
                if ((m % 12 + 12) % 12 != pc) continue;
                int d = Math.Abs(m - prev);
                if (avoidSame && d == 0) d = 13;
                if (d < bd) { bd = d; best = m; }
            }
            return best < 0 ? lo : best;
        }

        /// <summary>Malfunction: the slice at step repeats, each repeat a little slower and lower, like a skipping buffer.</summary>
        private static void Stutter(Song s, double step, double sliceSteps, int repeats)
        {
            s.Post((o, n) =>
            {
                int sr = s.Sr;
                int a = (int)Math.Round(s.Time(step) * sr);
                int len = Math.Max(64, (int)Math.Round((s.Time(step + sliceSteps) - s.Time(step)) * sr));
                var sl = new float[len];
                var sr2 = new float[len];
                for (int i = 0; i < len; i++) { int k = (a + i) % n; sl[i] = o[2 * k]; sr2[i] = o[2 * k + 1]; }
                int fade = Math.Min(len / 4, sr / 400);
                int total = len * repeats;
                for (int k = 0; k < repeats; k++)
                {
                    double rate = 1.0 - 0.07 * (k + 1);
                    float g = (float)(1.0 - 0.12 * k);
                    for (int i = 0; i < len; i++)
                    {
                        double pos = i * rate;
                        int ip = (int)pos;
                        float f = (float)(pos - ip);
                        float vl = ip + 1 < len ? sl[ip] + (sl[ip + 1] - sl[ip]) * f : 0f;
                        float vr = ip + 1 < len ? sr2[ip] + (sr2[ip + 1] - sr2[ip]) * f : 0f;
                        float w = Math.Min(1f, Math.Min(i, len - 1 - i) / (float)fade) * g;
                        int j = k * len + i;
                        // the original fades out under the first few milliseconds and back in over the last
                        float keep = j < fade ? 1f - j / (float)fade : (j >= total - fade ? (j - (total - fade)) / (float)fade : 0f);
                        int idx = (a + len + j) % n;
                        o[2 * idx] = o[2 * idx] * keep + vl * w;
                        o[2 * idx + 1] = o[2 * idx + 1] * keep + vr * w;
                    }
                }
            });
        }

        /// <summary>Malfunction: a tape-stop - the mix slows to a halt over lenSteps, then the music cuts back in.</summary>
        private static void TapeStop(Song s, double step, double lenSteps)
        {
            s.Post((o, n) =>
            {
                int sr = s.Sr;
                int a = (int)Math.Round(s.Time(step) * sr);
                int len = (int)Math.Round((s.Time(step + lenSteps) - s.Time(step)) * sr);
                var cl = new float[len];
                var cr = new float[len];
                for (int i = 0; i < len; i++) { int k = (a + i) % n; cl[i] = o[2 * k]; cr[i] = o[2 * k + 1]; }
                int fade = sr / 200;
                for (int i = 0; i < len; i++)
                {
                    double u = (double)i / len;
                    double pos = i - i * u * 0.5;
                    int ip = (int)pos;
                    float f = (float)(pos - ip);
                    float vl = cl[ip] + (cl[Math.Min(len - 1, ip + 1)] - cl[ip]) * f;
                    float vr = cr[ip] + (cr[Math.Min(len - 1, ip + 1)] - cr[ip]) * f;
                    float g = (float)(1 - u * u);
                    if (i < fade) g *= i / (float)fade;
                    float keep = i < fade ? 1f - i / (float)fade : 0f;
                    int idx = (a + i) % n;
                    o[2 * idx] = o[2 * idx] * keep + vl * g;
                    o[2 * idx + 1] = o[2 * idx + 1] * keep + vr * g;
                }
                for (int i = 0; i < fade; i++)
                {
                    int idx = (a + len + i) % n;
                    float w = i / (float)fade;
                    o[2 * idx] *= w;
                    o[2 * idx + 1] *= w;
                }
            });
        }
    }
}
