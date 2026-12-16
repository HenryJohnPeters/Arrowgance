using System;

namespace ArrowDynamics.Core
{
    // The individual sound designs. Each returns a raw mono buffer; SfxBank.Render normalises and trims it.
    public static partial class SfxBank
    {
        // ------------------------------------------------------------------ bow and arrow

        private static float[] BowDraw(AudioRng r, int v)
        {
            var o = Buf(0.6);
            double pv = Pv(v, 1.0);
            // Stick-slip creak of the limbs: ticks that crowd together and rise in pitch as the tension builds.
            double t = 0.02, gap = 0.05;
            int k = 0;
            while (t < 0.5)
            {
                double rise = 1.0 + 0.7 * (t / 0.5);
                Modes(o, r, t, 0.35 + 0.3 * r.Next(), 0.6, new[] { 620.0, 1340, 2150 }, new[] { 1.0, 0.6, 0.3 },
                    new[] { 0.018, 0.012, 0.008 }, pv * rise * (0.94 + 0.12 * r.Next()));
                gap = Math.Max(0.014, gap * 0.87);
                t += gap * (0.8 + 0.4 * r.Next());
                k++;
            }
            Noise(o, r, 0.0, 0.55, 0.16, 0.3, 0.12, 3, 500 * pv, 1500 * pv, 2.5);     // fibres stretching
            Tone(o, 0.0, 0.55, 150 * pv, 235 * pv, 0.12, 0.2, 0.25, 1);              // string tension hum
            return o;
        }

        private static float[] BowRelease(AudioRng r, int v)
        {
            var o = Buf(0.36);
            double pv = Pv(v, 1.0);
            Noise(o, r, 0.0, 0.03, 0.8, 0.0003, 0.004, 2, 2800);                       // string slap
            Twang(o, r, 0.0, 0.3, 190 * pv, 118 * pv, 0.9, 12, 0.075, 0.45);          // twang, sagging in pitch
            Noise(o, r, 0.004, 0.2, 0.55, 0.012, 0.045, 3, 3200 * pv, 900, 1.1);      // arrow leaving: air
            Tone(o, 0.0, 0.08, 95, 60, 0.4, 0.002, 0.02);                            // limb thump
            return o;
        }

        private static float[] ArrowLoop(AudioRng r)
        {
            int n = (int)(1.6 * SR);
            var a = LoopNoise(r, n, 3, u => 2100 + 170 * Lfo(u, 2, 0.1), 7.0);
            var b = LoopNoise(r, n, 3, u => 3900 + 260 * Lfo(u, 3, 0.4), 5.0);
            var air = LoopNoise(r, n, 3, u => 5600 + 500 * Lfo(u, 1, 0.7), 0.8);
            var o = new float[n];
            for (int i = 0; i < n; i++)
            {
                double u = (double)i / n;
                double flutter = 1.0 + 0.13 * Lfo(u, 11, 0.2) + 0.07 * Lfo(u, 17, 0.55);
                o[i] = (float)((a[i] + 0.32 * b[i] + 0.16 * air[i]) * flutter);
            }
            return o;
        }

        // ------------------------------------------------------------------ impacts

        private static float[] ImpactWood(AudioRng r, int v)
        {
            var o = Buf(0.32);
            double pv = Pv(v, 1.6), f = 255 * pv;
            Modes(o, r, 0, 1.0, 2.0, new[] { 1.0, 2.42, 4.13, 6.3, 8.9 }, new[] { 1.0, 0.55, 0.32, 0.18, 0.08 },
                new[] { 0.10, 0.055, 0.035, 0.022, 0.015 }, f);
            Noise(o, r, 0, 0.05, 0.7, 0.0004, 0.012, 1, 700);
            Noise(o, r, 0, 0.02, 0.35, 0.0002, 0.003, 3, 3000, 3000, 1.2);
            // the shaft shivering after it sticks
            Tone(o, 0.008, 0.24, 118 * pv, 104 * pv, 0.28, 0.004, 0.06, 0, 1.0, 46, 0.05);
            return o;
        }

        private static float[] ImpactStone(AudioRng r, int v)
        {
            var o = Buf(0.26);
            double pv = Pv(v, 1.4);
            Noise(o, r, 0, 0.04, 1.0, 0.0002, 0.006, 3, 2600 * pv, 2600 * pv, 1.4);
            Modes(o, r, 0, 0.8, 0.8, new[] { 1340.0, 2890, 4700, 6900 }, new[] { 1.0, 0.7, 0.4, 0.2 },
                new[] { 0.03, 0.022, 0.014, 0.01 }, pv);
            Noise(o, r, 0, 0.05, 0.55, 0.0005, 0.012, 1, 320);
            for (int i = 0; i < 4; i++)                                                 // chips
                Click(o, r, 0.03 + 0.17 * r.Next(), 0.08 + 0.1 * r.Next(), 2500 + 3500 * r.Next(), 3, 0.003);
            return o;
        }

        private static float[] ImpactMetal(AudioRng r, int v)
        {
            var o = Buf(0.5);
            double pv = Pv(v, 1.5);
            Modes(o, r, 0, 1.0, 1.0, new[] { 1.0, 1.58, 2.31, 2.92, 3.71, 4.63, 5.9, 7.3 },
                new[] { 1.0, 0.8, 0.65, 0.5, 0.4, 0.28, 0.18, 0.1 },
                new[] { 0.38, 0.33, 0.27, 0.22, 0.17, 0.13, 0.09, 0.06 }, 960 * pv);
            Noise(o, r, 0, 0.02, 0.5, 0.0002, 0.0025, 2, 4200);
            Noise(o, r, 0, 0.04, 0.3, 0.0004, 0.01, 1, 500);
            return o;
        }

        private static float[] ImpactFlesh(AudioRng r, int v)
        {
            var o = Buf(0.26);
            double pv = Pv(v, 1.8);
            Tone(o, 0, 0.2, 185 * pv, 68 * pv, 1.0, 0.002, 0.045, 0, 0.6);              // rubbery "bop"
            Tone(o, 0, 0.1, 430 * pv, 170 * pv, 0.25, 0.001, 0.022, 1, 0.6);
            Noise(o, r, 0, 0.09, 0.55, 0.001, 0.022, 1, 1100, 300);
            Noise(o, r, 0.002, 0.05, 0.18, 0.003, 0.012, 3, 1900 * pv, 900, 0.9);
            return o;
        }

        private static float[] ImpactDirt(AudioRng r, int v)
        {
            var o = Buf(0.36);
            double pv = Pv(v, 1.5);
            Noise(o, r, 0, 0.16, 1.0, 0.003, 0.04, 1, 800 * pv, 200);
            Tone(o, 0, 0.16, 92 * pv, 48, 0.7, 0.003, 0.045);
            for (int i = 0; i < 12; i++)                                                // scattered soil
                Click(o, r, 0.02 + 0.26 * r.Next() * r.Next() + 0.02 * i / 12.0, 0.08 + 0.16 * r.Next(), 1400 + 3000 * r.Next(), 1.5, 0.005);
            return o;
        }

        private static float[] ImpactCloth(AudioRng r, int v)
        {
            var o = Buf(0.28);
            double pv = Pv(v, 1.5);
            Noise(o, r, 0, 0.2, 1.0, 0.007, 0.045, 3, 1900 * pv, 650, 0.8);
            Noise(o, r, 0, 0.08, 0.5, 0.004, 0.025, 1, 320);
            Noise(o, r, 0.03, 0.12, 0.2, 0.02, 0.03, 3, 3200, 1800, 1.0);
            return o;
        }

        private static float[] GlassShatter(AudioRng r, int v)
        {
            var o = Buf(1.0);
            double pv = Pv(v, 1.0);
            Noise(o, r, 0, 0.06, 1.0, 0.0002, 0.012, 2, 2400);
            Noise(o, r, 0, 0.3, 0.45, 0.001, 0.07, 3, 5200 * pv, 3800, 0.9);
            Modes(o, r, 0, 0.7, 1.0, new[] { 1850.0, 3120, 4410, 6230 }, new[] { 1.0, 0.8, 0.6, 0.4 }, new[] { 0.09, 0.07, 0.06, 0.04 }, pv);
            for (int i = 0; i < 30; i++)                                                // shards tinkling down
            {
                double u = r.Next();
                double t = 0.012 + 0.6 * Math.Pow(u, 1.7);
                double f = (2300 + 6200 * r.Next()) * pv;
                double amp = (0.12 + 0.4 * r.Next()) * (1.0 - t / 0.75);
                Modes(o, r, t, amp, 0.4, new[] { f, f * (1.45 + 0.4 * r.Next()), f * (2.3 + 0.5 * r.Next()) },
                    new[] { 1.0, 0.6, 0.3 }, new[] { 0.05 + 0.1 * r.Next(), 0.04, 0.025 });
            }
            return o;
        }

        private static float[] Ricochet(AudioRng r, int v)
        {
            var o = Buf(0.55);
            double pv = Pv(v, 2.0);
            Noise(o, r, 0, 0.02, 0.6, 0.0002, 0.003, 2, 3500);
            Modes(o, r, 0, 0.5, 0.6, new[] { 2650.0, 4130, 5870 }, new[] { 1.0, 0.7, 0.4 }, new[] { 0.12, 0.09, 0.06 }, pv);
            // the whine of the tumbling arrow, bending away
            Tone(o, 0.006, 0.45, 3300 * pv, 1050 * pv, 0.75, 0.004, 0.13, 0, 0.55, 31, 0.035);
            Tone(o, 0.006, 0.4, 4980 * pv, 1590 * pv, 0.28, 0.004, 0.1, 0, 0.55, 31, 0.035);
            Noise(o, r, 0.006, 0.3, 0.12, 0.01, 0.08, 3, 4200 * pv, 1500, 4);
            return o;
        }

        private static float[] RopeSnap(AudioRng r, int v)
        {
            var o = Buf(0.4);
            double pv = Pv(v, 1.5);
            Noise(o, r, 0, 0.05, 1.0, 0.0002, 0.01, 3, 1700 * pv, 1700 * pv, 1.2);
            Twang(o, r, 0, 0.3, 230 * pv, 120 * pv, 0.8, 9, 0.07, 0.6);
            Noise(o, r, 0.015, 0.2, 0.4, 0.008, 0.04, 3, 800, 3300, 1.5);              // fibres whipping apart
            Tone(o, 0, 0.07, 110, 70, 0.4, 0.002, 0.02);
            return o;
        }

        private static float[] ChainSnap(AudioRng r, int v)
        {
            var o = Buf(0.6);
            double pv = Pv(v, 1.0);
            Noise(o, r, 0, 0.03, 0.9, 0.0002, 0.005, 2, 3000);
            Modes(o, r, 0, 0.9, 0.8, new[] { 640.0, 1480, 2390, 3770 }, new[] { 1.0, 0.7, 0.6, 0.4 }, new[] { 0.11, 0.09, 0.08, 0.06 }, pv);
            double t = 0.03;
            for (int i = 0; i < 7; i++)                                                 // links clattering
            {
                double f = (1900 + 3200 * r.Next()) * pv;
                Modes(o, r, t, 0.7 * Math.Pow(0.78, i), 0.5, new[] { f, f * 1.47, f * 2.21 }, new[] { 1.0, 0.7, 0.4 },
                    new[] { 0.05 + 0.07 * r.Next(), 0.05, 0.03 });
                t += 0.022 + 0.05 * r.Next();
            }
            return o;
        }

        // ------------------------------------------------------------------ fire and explosions

        private static float[] Explosion(AudioRng r, int v, bool big)
        {
            double len = big ? 1.9 : 1.35;
            var o = Buf(len);
            double pv = Pv(v, 1.2);
            double k = big ? 0.72 : 1.0;
            Noise(o, r, 0, 0.08, 0.9, 0.0003, 0.02, 3, 1700 * k * pv, 900, 0.8);             // crack
            Noise(o, r, 0, len * 0.8, 1.0, 0.004, big ? 0.4 : 0.27, 1, 2600 * k * pv, big ? 70 : 120);   // fireball
            // boom: the pitch drop keeps its original speed, the body is left to decay fully instead of being cut off
            Tone(o, 0, len, 96 * k * pv, big ? 27 : 33, 1.15, 0.005, big ? 0.42 : 0.28, 0, 0.7, 0, 0, big ? 1.1 : 0.75);
            if (big) Tone(o, 0.13, len - 0.13, 64 * pv, 25, 0.8, 0.01, 0.36, 0, 0.7, 0, 0, 0.9);          // second thump
            Noise(o, r, 0.05, len - 0.1, 0.55, 0.16, big ? 0.5 : 0.33, 1, 190, 90);           // rolling rumble
            int grains = big ? 26 : 15;
            for (int i = 0; i < grains; i++)                                                 // debris
            {
                double t = 0.12 + (len - 0.45) * r.Next();
                Click(o, r, t, (0.05 + 0.13 * r.Next()) * (1.0 - t / len), 700 + 2600 * r.Next(), 1.5, 0.006 + 0.008 * r.Next());
            }
            Drive(o, big ? 2.4 : 2.0);
            LowPassAll(o, big ? 7000 : 8500);
            return o;
        }

        private static float[] Ignite(AudioRng r, int v)
        {
            var o = Buf(0.5);
            double pv = Pv(v, 1.5);
            Noise(o, r, 0, 0.45, 1.0, 0.07, 0.11, 3, 280 * pv, 1900 * pv, 0.7);              // fwoomp
            Noise(o, r, 0, 0.3, 0.6, 0.05, 0.08, 1, 400);
            Tone(o, 0, 0.3, 68, 112 * pv, 0.5, 0.05, 0.09);
            for (int i = 0; i < 6; i++) Click(o, r, 0.1 + 0.3 * r.Next(), 0.1 + 0.15 * r.Next(), 1800 + 2500 * r.Next(), 2, 0.003);
            return o;
        }

        private static float[] FireLoop(AudioRng r)
        {
            int n = (int)(2.4 * SR);
            var body = LoopNoise(r, n, 1, u => 720 + 160 * Lfo(u, 2, 0.3), 0.7);
            var mid = LoopNoise(r, n, 3, u => 2300 + 300 * Lfo(u, 3, 0.1), 0.8);
            var rumble = LoopNoise(r, n, 1, u => 150, 0.7);
            var o = new float[n];
            for (int i = 0; i < n; i++)
            {
                double u = (double)i / n;
                double flick = 0.72 + 0.17 * Lfo(u, 3, 0.15) + 0.11 * Lfo(u, 7, 0.6);
                double lick = 0.55 + 0.45 * Lfo(u, 5, 0.8);
                o[i] = (float)(body[i] * flick + 0.2 * mid[i] * lick * flick + 0.55 * rumble[i]);
            }
            // crackles and pops, written circularly so one that starts near the end finishes at the start
            for (int kx = 0; kx < 34; kx++)
            {
                int s = r.Int(n);
                double amp = 0.5 + 2.6 * Math.Pow(r.Next(), 2.5);
                double dec = (0.0008 + 0.003 * r.Next()) * SR;
                int len = (int)(dec * 7);
                float prev = 0;
                bool pop = r.Next() < 0.3;
                double w = Tau * (500 + 900 * r.Next()) / SR;
                for (int i = 0; i < len; i++)
                {
                    float x = r.Bip();
                    float hp = x - prev;
                    prev = x;
                    double e = Math.Exp(-i / dec) * Math.Min(1.0, i / 4.0);
                    double y = hp * e * amp;
                    if (pop) y += Math.Sin(w * i) * Math.Exp(-i / (dec * 2.5)) * amp * 0.8 * Math.Min(1.0, (len - i) / 16.0);
                    o[(s + i) % n] += (float)y;
                }
            }
            return o;
        }

        // ------------------------------------------------------------------ breakables

        private static float[] WoodBreak(AudioRng r, int v)
        {
            var o = Buf(0.65);
            double pv = Pv(v, 1.5);
            int cracks = 3 + (v & 1) + r.Int(2);
            double t = 0;
            for (int i = 0; i < cracks; i++)
            {
                double f = (300 - 28 * i) * pv * (0.9 + 0.2 * r.Next());
                double amp = i == 0 ? 1.0 : 0.45 + 0.4 * r.Next();
                Modes(o, r, t, amp, 2.5, new[] { 1.0, 2.37, 4.2, 6.6 }, new[] { 1.0, 0.6, 0.35, 0.2 }, new[] { 0.09, 0.05, 0.03, 0.02 }, f);
                Noise(o, r, t, 0.06, amp * 0.6, 0.0005, 0.012, 3, 1300 * pv, 3200, 1.0);   // splintering
                t += 0.025 + 0.07 * r.Next();
            }
            Tone(o, 0, 0.2, 112 * pv, 58, 0.6, 0.003, 0.05);
            Noise(o, r, 0.02, 0.4, 0.25, 0.03, 0.09, 3, 2200, 900, 0.8);                  // bits settling
            for (int i = 0; i < 6; i++)
                Modes(o, r, 0.15 + 0.4 * r.Next(), 0.12 + 0.15 * r.Next(), 1.0, new[] { 1.0, 2.6 }, new[] { 1.0, 0.4 }, new[] { 0.03, 0.02 },
                    (500 + 600 * r.Next()) * pv);
            return o;
        }

        private static float[] StoneBreak(AudioRng r, int v)
        {
            var o = Buf(0.8);
            double pv = Pv(v, 1.4);
            Tone(o, 0, 0.25, 104 * pv, 44, 1.0, 0.002, 0.07);
            Noise(o, r, 0, 0.25, 0.9, 0.001, 0.07, 1, 1300 * pv, 220);
            Noise(o, r, 0, 0.04, 0.7, 0.0002, 0.008, 3, 2500 * pv, 2500 * pv, 1.2);
            for (int i = 0; i < 24; i++)                                                 // rubble
            {
                double t = 0.04 + 0.6 * Math.Pow(r.Next(), 1.6);
                double f = (800 + 1900 * r.Next()) * pv;
                double amp = (0.12 + 0.3 * r.Next()) * (1.0 - t / 0.75);
                Modes(o, r, t, amp, 0.8, new[] { f, f * 2.17, f * 3.4 }, new[] { 1.0, 0.6, 0.3 }, new[] { 0.022, 0.016, 0.01 });
                Noise(o, r, t, 0.03, amp * 0.5, 0.0003, 0.006, 1, 600);
            }
            return o;
        }

        private static float[] MetalBreak(AudioRng r, int v)
        {
            var o = Buf(0.9);
            double pv = Pv(v, 1.2);
            Modes(o, r, 0, 1.0, 1.5, new[] { 1.0, 1.47, 2.09, 2.56, 3.3, 4.2, 5.4, 6.9 },
                new[] { 1.0, 0.85, 0.7, 0.6, 0.45, 0.32, 0.2, 0.12 },
                new[] { 0.55, 0.46, 0.4, 0.33, 0.26, 0.2, 0.14, 0.1 }, 430 * pv);
            Noise(o, r, 0, 0.2, 0.5, 0.002, 0.05, 3, 3100, 800, 2.2);                     // wrenching
            Tone(o, 0, 0.12, 120, 60, 0.5, 0.002, 0.03);
            for (int i = 0; i < 5; i++)                                                  // fragments clanking off
            {
                double f = (1100 + 1700 * r.Next()) * pv;
                Modes(o, r, 0.1 + 0.45 * r.Next(), 0.25 + 0.25 * r.Next(), 0.6, new[] { f, f * 1.52, f * 2.4, f * 3.3 },
                    new[] { 1.0, 0.7, 0.5, 0.3 }, new[] { 0.12, 0.1, 0.07, 0.05 });
            }
            return o;
        }

        private static float[] IceBreak(AudioRng r, int v)
        {
            var o = Buf(0.6);
            double pv = Pv(v, 1.2);
            Noise(o, r, 0, 0.03, 1.0, 0.0002, 0.006, 2, 3400);
            Modes(o, r, 0, 0.7, 0.8, new[] { 720.0, 1730, 3150 }, new[] { 1.0, 0.6, 0.5 }, new[] { 0.035, 0.03, 0.025 }, pv);
            for (int i = 0; i < 18; i++)                                                 // crunch
                Click(o, r, 0.005 + 0.26 * r.Next() * r.Next(), 0.15 + 0.3 * r.Next(), (3000 + 4000 * r.Next()) * pv, 3, 0.005);
            for (int i = 0; i < 9; i++)                                                  // dry tinkles
            {
                double f = (3000 + 4800 * r.Next()) * pv;
                Modes(o, r, 0.04 + 0.4 * Math.Pow(r.Next(), 1.5), 0.12 + 0.22 * r.Next(), 0.4, new[] { f, f * 1.61 }, new[] { 1.0, 0.5 },
                    new[] { 0.03 + 0.04 * r.Next(), 0.025 });
            }
            return o;
        }

        private static float[] Crumble(AudioRng r, int v)
        {
            var o = Buf(1.7);
            double pv = Pv(v, 1.2);
            var rumble = Buf(1.7);
            Noise(rumble, r, 0, 1.65, 1.0, 0.09, 0.55, 1, 260 * pv, 110);
            Noise(rumble, r, 0, 1.5, 0.12, 0.1, 0.45, 3, 2600, 1500, 0.6);                  // gravel hiss
            double wob = 0, wobT = 0;
            for (int i = 0; i < rumble.Length; i++)                                       // uneven, lurching rumble
            {
                if ((i & 1023) == 0) wobT = 0.55 + 0.45 * r.Next();
                wob += (wobT - wob) * 0.002;
                o[i] += (float)(rumble[i] * wob * 2.2);
            }
            double[] thuds = { 0.03, 0.27, 0.52, 0.88 };
            for (int i = 0; i < thuds.Length; i++)
            {
                double t = thuds[i] + 0.05 * r.Next();
                Tone(o, t, 0.22, (96 - 8 * i) * pv, 42, 0.8 - 0.12 * i, 0.003, 0.06);
                Noise(o, r, t, 0.1, 0.5 - 0.08 * i, 0.001, 0.03, 1, 700, 250);
            }
            for (int i = 0; i < 34; i++)                                                  // tumbling blocks
            {
                double t = 0.05 + 1.4 * Math.Pow(r.Next(), 1.4);
                double f = (320 + 1300 * r.Next()) * pv;
                double amp = (0.1 + 0.3 * r.Next()) * (1.0 - t / 1.6);
                Modes(o, r, t, amp, 1.0, new[] { f, f * 2.2, f * 3.7 }, new[] { 1.0, 0.55, 0.3 }, new[] { 0.035, 0.022, 0.014 });
                Noise(o, r, t, 0.03, amp * 0.4, 0.0003, 0.007, 1, 900);
            }
            return o;
        }

        // ------------------------------------------------------------------ heavy objects and metal

        private static float[] Thud(AudioRng r, int v)
        {
            var o = Buf(0.45);
            double pv = Pv(v, 1.5);
            Tone(o, 0, 0.3, 88 * pv, 38, 1.0, 0.003, 0.085, 0, 0.7);
            Noise(o, r, 0, 0.14, 0.7, 0.001, 0.04, 1, 520 * pv, 130);
            Noise(o, r, 0, 0.03, 0.25, 0.0003, 0.005, 3, 1500, 1500, 1.0);
            Tone(o, 0.13, 0.16, 70 * pv, 40, 0.24, 0.003, 0.04);                          // small settle bounce
            Noise(o, r, 0.13, 0.06, 0.14, 0.001, 0.02, 1, 400);
            return o;
        }

        private static float[] Clang(AudioRng r, int v)
        {
            var o = Buf(0.7);
            double pv = Pv(v, 1.4);
            Modes(o, r, 0, 1.0, 1.5, new[] { 1.0, 1.34, 1.87, 2.41, 3.05, 3.86, 4.9, 6.2, 7.9 },
                new[] { 1.0, 0.9, 0.8, 0.7, 0.55, 0.42, 0.3, 0.2, 0.1 },
                new[] { 0.52, 0.45, 0.38, 0.32, 0.25, 0.2, 0.14, 0.1, 0.07 }, 540 * pv);
            Noise(o, r, 0, 0.12, 0.33, 0.004, 0.03, 3, 3400 * pv, 5600, 3);               // glancing scrape
            Noise(o, r, 0, 0.02, 0.4, 0.0002, 0.003, 2, 3000);
            return o;
        }

        private static float[] Bell(AudioRng r, int v)
        {
            var o = Buf(2.4);
            double f = v == 0 ? 440 : 587.33;
            Modes(o, r, 0, 1.0, 0, new[] { 0.5, 1.0, 1.2, 1.5, 2.0, 2.51, 2.67, 3.01, 4.1, 5.33 },
                new[] { 0.55, 1.0, 0.7, 0.35, 0.8, 0.3, 0.25, 0.3, 0.2, 0.1 },
                new[] { 2.3, 1.9, 1.5, 1.2, 1.0, 0.65, 0.55, 0.5, 0.33, 0.22 }, f);
            Modes(o, r, 0, 0.3, 0, new[] { 1.003, 2.006 }, new[] { 1.0, 0.7 }, new[] { 1.8, 0.9 }, f);   // slow beating
            Noise(o, r, 0, 0.02, 0.3, 0.0002, 0.004, 3, 3000, 3000, 1.0);
            return o;
        }

        private static float[] Gong(AudioRng r)
        {
            var o = Buf(3.2);
            double[] ratio = { 1.0, 1.48, 2.02, 2.63, 3.17, 3.96, 4.7, 5.63, 6.8, 8.1, 9.7, 11.6 };
            double f0 = 98;
            for (int k = 0; k < ratio.Length; k++)
            {
                double f = f0 * ratio[k] * (1.0 + 0.004 * r.Bip());
                double tau = (3.0 / (1.0 + 0.45 * k)) / 6.9 * 2.4;        // decay time constant
                double bloom = k < 2 ? 0.004 : 0.03 + 0.035 * k;          // upper partials swell in after the strike
                double amp = 1.0 / (1.0 + 0.35 * k);
                double ph = r.Next();
                for (int i = 0; i < o.Length; i++)
                {
                    double t = i / SR;
                    double droop = 1.0 + 0.006 * Math.Exp(-t / 0.25);
                    ph += f * droop / SR;
                    if (ph >= 1.0) ph -= 1.0;
                    double e = (1.0 - Math.Exp(-t / bloom)) * Math.Exp(-t / tau);
                    o[i] += (float)(AudioDsp.SinW(ph) * e * amp);
                }
            }
            Tone(o, 0, 0.3, 74, 60, 0.9, 0.003, 0.08);
            Noise(o, r, 0, 0.05, 0.3, 0.001, 0.012, 1, 600);
            return o;
        }

        private static float[] Lever(AudioRng r, int v)
        {
            var o = Buf(0.45);
            double pv = Pv(v, 1.5);
            Modes(o, r, 0, 0.8, 1.5, new[] { 310.0, 790, 1420, 2300 }, new[] { 1.0, 0.6, 0.4, 0.2 }, new[] { 0.05, 0.035, 0.022, 0.015 }, pv);
            for (int i = 0; i < 3; i++)                                                  // ratchet
                Modes(o, r, 0.085 + 0.04 * i, 0.35, 0.4, new[] { 2100.0, 3350 }, new[] { 1.0, 0.6 }, new[] { 0.009, 0.007 }, pv * (1 + 0.04 * i));
            Tone(o, 0.22, 0.15, 124 * pv, 68, 0.9, 0.002, 0.045);                         // home with a clunk
            Modes(o, r, 0.22, 0.9, 2.0, new[] { 240.0, 610, 1180 }, new[] { 1.0, 0.6, 0.3 }, new[] { 0.07, 0.05, 0.03 }, pv);
            return o;
        }

        // ------------------------------------------------------------------ elements and energy

        private static float[] Splash(AudioRng r, int v)
        {
            var o = Buf(0.9);
            double pv = Pv(v, 1.5);
            Noise(o, r, 0, 0.2, 1.0, 0.003, 0.045, 1, 3000 * pv, 600);
            Noise(o, r, 0.01, 0.7, 0.6, 0.045, 0.17, 3, 3600 * pv, 1400, 0.7);            // spray
            Tone(o, 0, 0.2, 125 * pv, 58, 0.5, 0.003, 0.055);
            for (int i = 0; i < 10; i++)                                                 // bubbles
            {
                double f = (420 + 1000 * r.Next()) * pv;
                Tone(o, 0.07 + 0.55 * r.Next(), 0.03 + 0.03 * r.Next(), f, f * 1.7, 0.14 + 0.16 * r.Next(), 0.004, 0.018);
            }
            return o;
        }

        private static float[] Zap(AudioRng r, int v)
        {
            var o = Buf(0.36);
            double pv = Pv(v, 2.0);
            int seg = (int)(0.0055 * SR);
            double ph = 0, f = 900, a = 1;
            var buzz = Buf(0.33);
            for (int i = 0; i < buzz.Length; i++)
            {
                if (i % seg == 0) { f = (500 + 2200 * r.Next()) * pv; a = 0.45 + 0.55 * r.Next(); }
                double dt = f / SR;
                ph += dt;
                if (ph >= 1.0) ph -= 1.0;
                buzz[i] = (float)(AudioDsp.Saw(ph, dt) * a * Math.Exp(-i / (0.085 * SR)));
            }
            Mix(o, buzz, 0, 0.6);
            var hiss = Buf(0.33);
            Noise(hiss, r, 0, 0.32, 1.0, 0.001, 0.08, 3, 4600 * pv, 3000, 2.0);
            for (int i = 0; i < hiss.Length; i++) hiss[i] *= (float)(0.55 + 0.45 * AudioDsp.Sin(62.0 * i / SR)) * (r.Next() < 0.06 ? 0.2f : 1f);
            Mix(o, hiss, 0, 0.8);
            Noise(o, r, 0, 0.015, 0.7, 0.0002, 0.003, 2, 2500);
            LowPassAll(o, 9000);
            return o;
        }

        private static float[] Freeze(AudioRng r, int v)
        {
            var o = Buf(0.85);
            double pv = Pv(v, 1.0);
            double[] bases = { 1400, 2110, 2830, 3720, 4900, 6150 };
            for (int k = 0; k < bases.Length; k++)                                        // glassy rising shimmer
            {
                double f = bases[k] * pv;
                Tone(o, 0.02 * k, 0.62 - 0.02 * k, f, f * 1.55, 0.3 / (1 + 0.3 * k), 0.2, 0.2, 0, 1.3, 7 + 2.3 * k, 0.004);
            }
            for (int i = 0; i < 26; i++)                                                 // ice creeping
            {
                double t = 0.03 + 0.55 * Math.Sqrt(r.Next());
                Click(o, r, t, 0.08 + 0.14 * r.Next(), (3500 + 4500 * r.Next()) * pv, 4, 0.003);
            }
            Modes(o, r, 0.56, 0.55, 0.4, new[] { 4210.0, 6130, 7900 }, new[] { 1.0, 0.6, 0.3 }, new[] { 0.13, 0.1, 0.06 }, pv);  // locked solid
            Noise(o, r, 0, 0.5, 0.1, 0.25, 0.1, 3, 1200, 5000, 1.5);
            return o;
        }

        private static float[] LaserHum(AudioRng r)
        {
            int n = (int)(2.0 * SR);
            var o = new float[n];
            for (int k = 1; k <= 12; k++)                                                // 110 Hz buzz and a twin 0.5 Hz away
            {
                double a = (k % 2 == 1 ? 1.0 : 0.6) / k;
                LoopSine(o, 220 * k, a, r.Next());
                LoopSine(o, 221 * k, a * 0.6, r.Next());
            }
            for (int i = 0; i < n; i++)
            {
                double u = (double)i / n;
                o[i] *= (float)(0.8 + 0.2 * Lfo(u, 110, 0));                              // 55 Hz throb
            }
            var whine = new float[n];
            LoopSine(whine, 7040, 0.05);
            LoopSine(whine, 7046, 0.03);
            for (int i = 0; i < n; i++) o[i] += whine[i] * (float)(0.7 + 0.3 * Lfo((double)i / n, 6, 0.2));
            var air = LoopNoise(r, n, 3, u => 2600 + 400 * Lfo(u, 2, 0), 1.2);
            for (int i = 0; i < n; i++) o[i] += air[i] * 0.05f;
            return o;
        }

        private static float[] LaserBurn(AudioRng r, int v)
        {
            var o = Buf(0.55);
            double pv = Pv(v, 1.5);
            var sizzle = Buf(0.52);
            Noise(sizzle, r, 0, 0.5, 1.0, 0.012, 0.2, 2, 3000 * pv);
            Noise(sizzle, r, 0, 0.5, 0.5, 0.012, 0.16, 3, 1250 * pv, 1250 * pv, 2.0);
            for (int i = 0; i < sizzle.Length; i++)
            {
                double am = 0.5 + 0.5 * AudioDsp.Sin(86.0 * pv * i / SR);
                sizzle[i] *= (float)(0.35 + 0.65 * am * am);
            }
            Mix(o, sizzle, 0, 1.0);
            Tone(o, 0, 0.5, 176 * pv, 168 * pv, 0.16, 0.01, 0.2, 3);
            for (int i = 0; i < 10; i++) Click(o, r, 0.02 + 0.4 * r.Next(), 0.15 + 0.2 * r.Next(), 2500 + 3000 * r.Next(), 3, 0.002);
            LowPassAll(o, 9500);
            return o;
        }

        private static float[] Portal(AudioRng r, int v)
        {
            var o = Buf(1.35);
            double pv = Pv(v, 1.5);
            Noise(o, r, 0, 0.5, 0.8, 0.22, 0.2, 3, 380 * pv, 2700 * pv, 2.6);
            Noise(o, r, 0.45, 0.5, 0.55, 0.02, 0.16, 3, 2700 * pv, 520, 2.6);
            double[] chord = { 392, 587.33, 880, 1174.66 };
            for (int k = 0; k < chord.Length; k++)
                Tone(o, 0.03 * k, 0.9, chord[k] * pv, chord[k] * pv * 1.03, 0.3 / (1 + 0.25 * k), 0.2, 0.26, 0, 1.0, 9 + k, 0.006);
            Tone(o, 0, 0.8, 58, 92, 0.45, 0.2, 0.22);
            Room(o, 0.7, 0.8);
            return o;
        }

        private static float[] PortalOpen(AudioRng r)
        {
            var o = Buf(3.0);
            double swell = 2.25;
            int sn = (int)(swell * SR);
            var bed = Buf(swell + 0.5);
            Noise(bed, r, 0, swell + 0.45, 1.0, 0.0, 0, 3, 190, 2700, 3.0);
            for (int i = 0; i < bed.Length; i++)
            {
                double t = i / SR, u = t / swell;
                double e = u < 1 ? u * u : Math.Exp(-(t - swell) / 0.11);
                o[i] += (float)(bed[i] * e * 0.9);
            }
            double[] chord = { 146.83, 220.0, 293.66, 440.0, 587.33, 880.0 };
            for (int k = 0; k < chord.Length; k++)                                        // chord drifting up as the rift widens
            {
                double ph = r.Next(), tph = r.Next();
                double amp = 0.34 / (1 + 0.3 * k);
                for (int i = 0; i < sn + (int)(0.5 * SR); i++)
                {
                    double t = i / SR, u = Math.Min(1.0, t / swell);
                    double f = chord[k] * Math.Pow(1.122, u * u);
                    ph += f / SR; if (ph >= 1.0) ph -= 1.0;
                    tph += (4.0 + 11.0 * u * u) / SR; if (tph >= 1.0) tph -= 1.0;           // tremolo accelerates
                    double trem = 1.0 - (0.2 + 0.4 * u) * (0.5 + 0.5 * AudioDsp.SinW(tph));
                    double e = t < swell ? Math.Pow(u, 1.6) : Math.Exp(-(t - swell) / 0.16);
                    o[i] += (float)(AudioDsp.SinW(ph) * trem * e * amp);
                }
            }
            Tone(o, 0, swell, 40, 66, 0.5, swell * 0.9, 0.1);
            // the bloom as it snaps open
            Tone(o, swell, 0.5, 92, 44, 1.0, 0.004, 0.13);
            Modes(o, r, swell, 0.5, 1.0, new[] { 880.0, 1320, 1760, 2640, 3520 }, new[] { 1.0, 0.8, 0.6, 0.4, 0.2 },
                new[] { 0.5, 0.42, 0.36, 0.28, 0.2 });
            Noise(o, r, swell, 0.25, 0.3, 0.002, 0.05, 2, 3000);
            Room(o, 0.8, 0.84);
            return o;
        }

        // ------------------------------------------------------------------ focus (slow motion)

        private static float[] Focus(AudioRng r, bool engage)
        {
            if (engage)
            {
                var o = Buf(0.75);
                Tone(o, 0.0, 0.4, 74, 40, 1.0, 0.004, 0.15, 0, 0.7);                       // thump
                Noise(o, r, 0.0, 0.08, 0.3, 0.001, 0.02, 1, 500);
                Noise(o, r, 0.0, 0.62, 0.7, 0.02, 0.22, 3, 3400, 240, 3.0);                // time winding down
                Tone(o, 0.0, 0.6, 920, 108, 0.33, 0.01, 0.24, 0, 0.7);
                Tone(o, 0.0, 0.6, 1385, 163, 0.18, 0.01, 0.2, 0, 0.7);
                return o;
            }
            else
            {
                var o = Buf(0.6);
                Tone(o, 0.0, 0.25, 52, 70, 0.55, 0.01, 0.09);
                var up = Buf(0.42);
                Noise(up, r, 0.0, 0.4, 1.0, 0.0, 0, 3, 240, 3800, 3.0);                     // time snapping back
                Tone(up, 0.0, 0.4, 108, 1040, 0.4, 0.0, 0, 0, 1.4);
                Tone(up, 0.0, 0.4, 163, 1560, 0.2, 0.0, 0, 0, 1.4);
                for (int i = 0; i < up.Length; i++)
                {
                    double u = (double)i / up.Length;
                    up[i] *= (float)(Math.Pow(u, 1.5) * (u > 0.9 ? (1.0 - u) / 0.1 : 1.0));
                }
                Mix(o, up, 0.0, 0.8);
                Noise(o, r, 0.39, 0.08, 0.45, 0.001, 0.014, 2, 2600);
                Tone(o, 0.39, 0.12, 1040, 1100, 0.2, 0.002, 0.03);
                return o;
            }
        }

        private static float[] FocusEmpty(AudioRng r)
        {
            var o = Buf(0.3);
            double[] f = { 640, 480, 350 };
            for (int i = 0; i < 3; i++)                                                  // dry, sagging tick-down
            {
                double t = 0.075 * i;
                Tone(o, t, 0.06, f[i], f[i] * 0.94, 0.75 - 0.12 * i, 0.001, 0.014, 1);
                Click(o, r, t, 0.4, 2100, 1.5, 0.002);
            }
            return o;
        }

        private static float[] FocusLoop(AudioRng r)
        {
            int n = (int)(3.0 * SR);
            var o = new float[n];
            // drone: fundamentals a third of a hertz apart so they breathe once per loop
            LoopSine(o, 165, 0.8, r.Next());      // 55 Hz
            LoopSine(o, 166, 0.5, r.Next());
            LoopSine(o, 247, 0.45, r.Next());     // ~82.3 Hz (fifth)
            LoopSine(o, 330, 0.3, r.Next());      // 110 Hz
            LoopSine(o, 331, 0.22, r.Next());
            // shimmer: stretched upper partials fading in and out at unrelated slow rates
            int[] cyc = { 1980, 2971, 3962, 4953, 5947, 7921 };
            int[] lfo = { 2, 3, 5, 4, 7, 5 };
            var layer = new float[n];
            for (int k = 0; k < cyc.Length; k++)
            {
                Array.Clear(layer, 0, n);
                LoopSine(layer, cyc[k], 0.16 / (1 + 0.35 * k), r.Next());
                LoopSine(layer, cyc[k] + 1, 0.1 / (1 + 0.35 * k), r.Next());
                double p = r.Next();
                for (int i = 0; i < n; i++)
                {
                    double a = 0.5 + 0.5 * Lfo((double)i / n, lfo[k], p);
                    o[i] += layer[i] * (float)(0.15 + 0.85 * a * a);
                }
            }
            var bed = LoopNoise(r, n, 3, u => 900 + 350 * Lfo(u, 1, 0.3), 1.6);
            for (int i = 0; i < n; i++) o[i] += bed[i] * (float)(0.05 * (0.7 + 0.3 * Lfo((double)i / n, 2, 0.6)));
            return o;
        }

        // ------------------------------------------------------------------ pickups

        private static float[] PickupFocus(AudioRng r)
        {
            var o = Buf(0.6);
            Ping(o, 0.0, 659.25, 0.7, 0.07, 0.6);
            Ping(o, 0.09, 987.77, 0.8, 0.11, 0.6);
            Tone(o, 0.09, 0.4, 1975.5, 1990, 0.14, 0.03, 0.1, 0, 1.0, 8, 0.004);
            Noise(o, r, 0.0, 0.3, 0.07, 0.12, 0.06, 3, 1500, 5200, 2.0);
            Tone(o, 0.0, 0.2, 329.6, 329.6, 0.2, 0.01, 0.07);
            return o;
        }

        private static float[] PickupCoin(AudioRng r, int v)
        {
            var o = Buf(0.42);
            double pv = v == 0 ? 1.0 : (v == 1 ? 1.122 : 0.944);
            Ping(o, 0.0, 987.77 * pv, 0.7, 0.03);
            Tone(o, 0.0, 0.06, 987.77 * pv, 987.77 * pv, 0.2, 0.001, 0.03, 2);
            Ping(o, 0.065, 1318.5 * pv, 0.9, 0.09);
            Tone(o, 0.065, 0.2, 1318.5 * pv, 1318.5 * pv, 0.16, 0.001, 0.05, 2);
            LowPassAll(o, 8000);
            return o;
        }

        private static float[] PickupRelic(AudioRng r)
        {
            var o = Buf(1.25);
            double[] notes = { 587.33, 739.99, 880.0, 1174.66 };
            for (int i = 0; i < notes.Length; i++)
                Ping(o, 0.075 * i, notes[i], 0.6 + 0.1 * i, i == notes.Length - 1 ? 0.22 : 0.09);
            Tone(o, 0.22, 0.6, 293.66, 293.66, 0.18, 0.03, 0.2);
            Tone(o, 0.22, 0.6, 440.0, 440.0, 0.12, 0.03, 0.2);
            for (int i = 0; i < 8; i++)                                                  // glitter
                Tone(o, 0.2 + 0.4 * r.Next(), 0.06, 3500 + 3500 * r.Next(), 3500, 0.07, 0.002, 0.014);
            Room(o, 0.5, 0.78);
            return o;
        }

        private static float[] PickupBoost(AudioRng r)
        {
            var o = Buf(0.55);
            double[] steps = { 220, 277.18, 329.63, 440, 554.37, 659.25, 880 };
            for (int i = 0; i < steps.Length; i++)                                        // quick climbing run
            {
                Tone(o, 0.038 * i, 0.06, steps[i], steps[i], 0.42, 0.002, 0.03, 2);
                Tone(o, 0.038 * i, 0.06, steps[i] * 2, steps[i] * 2, 0.25, 0.002, 0.025);
            }
            Noise(o, r, 0.0, 0.3, 0.22, 0.2, 0.05, 3, 800, 4200, 2.0);
            Ping(o, 0.27, 1760, 0.7, 0.07);
            LowPassAll(o, 5500);
            return o;
        }

        // ------------------------------------------------------------------ voices

        private static float[] Grunt(AudioRng r, int v)
        {
            var o = Buf(0.36);
            switch (v)
            {
                case 0:   // "oof"
                    Vox(o, r, 0, 0.2, new[] { 205.0, 180, 118 }, new[] { 420.0, 330, 300 }, new[] { 900.0, 860, 820 }, new[] { 2300.0, 2240 },
                        1.0, 0.012, 0.05, 0.05);
                    Noise(o, r, 0.16, 0.12, 0.05, 0.03, 0.03, 3, 2600, 2000, 0.8);         // the "ff"
                    break;
                case 1:   // "ow!"
                    Vox(o, r, 0, 0.26, new[] { 250.0, 320, 280, 165 }, new[] { 760.0, 720, 480, 320 }, new[] { 1150.0, 1090, 920, 850 },
                        new[] { 2450.0, 2300 }, 1.0, 0.01, 0.07, 0.04);
                    break;
                case 2:   // "ugh"
                    Vox(o, r, 0, 0.17, new[] { 160.0, 135, 100 }, new[] { 640.0, 600, 520 }, new[] { 1190.0, 1120, 1000 }, new[] { 2390.0 },
                        1.0, 0.006, 0.05, 0.06, 0.25, 34);
                    Noise(o, r, 0, 0.02, 0.2, 0.001, 0.005, 1, 900);
                    break;
                default:  // "yipe!"
                    Vox(o, r, 0, 0.24, new[] { 330.0, 500, 470, 290 }, new[] { 300.0, 520, 760, 560 }, new[] { 2250.0, 1900, 1300, 1700 },
                        new[] { 3000.0, 2600, 2500 }, 1.0, 0.008, 0.06, 0.03);
                    break;
            }
            return o;
        }

        private static float[] GruntHeavy(AudioRng r, int v)
        {
            var o = Buf(0.5);
            switch (v)
            {
                case 0:   // "ooargh"
                    Vox(o, r, 0, 0.4, new[] { 118.0, 104, 86, 66 }, new[] { 440.0, 620, 600, 480 }, new[] { 850.0, 1050, 1000, 900 },
                        new[] { 2300.0 }, 1.0, 0.02, 0.1, 0.06, 0.4, 31, 0.84);
                    break;
                case 1:   // "hurgh"
                    Vox(o, r, 0, 0.3, new[] { 100.0, 92, 68 }, new[] { 600.0, 560, 420 }, new[] { 1100.0, 1000, 880 }, new[] { 2300.0 },
                        1.0, 0.015, 0.08, 0.08, 0.5, 27, 0.82);
                    Noise(o, r, 0, 0.04, 0.12, 0.004, 0.012, 3, 1100, 800, 1.0);
                    break;
                default:  // "oooh"
                    Vox(o, r, 0, 0.42, new[] { 125.0, 132, 110, 74 }, new[] { 340.0, 360, 330, 300 }, new[] { 800.0, 840, 800, 760 },
                        new[] { 2200.0 }, 1.0, 0.03, 0.12, 0.05, 0.3, 24, 0.84);
                    break;
            }
            Tone(o, 0, 0.12, 80, 55, 0.12, 0.004, 0.03);
            return o;
        }

        private static float[] BeastRoar(AudioRng r, int v)
        {
            var o = Buf(1.05);
            double pv = Pv(v, 2.0);
            Vox(o, r, 0, 0.95, new[] { 78.0 * pv, 112 * pv, 104 * pv, 92 * pv, 70 * pv }, new[] { 380.0, 620, 640, 560, 420 },
                new[] { 950.0, 1300, 1350, 1200, 1000 }, new[] { 2300.0, 2600, 2400 }, 1.0, 0.11, 0.3, 0.28, 0.65, 33 * pv, 0.9);
            Vox(o, r, 0, 0.95, new[] { 39.0 * pv, 56 * pv, 52 * pv, 46 * pv, 35 * pv }, new[] { 300.0, 420, 400 }, new[] { 700.0, 900, 800 },
                new[] { 1900.0 }, 0.6, 0.12, 0.3, 0.1, 0.5, 21, 0.9);                      // sub-octave growl
            Drive(o, 1.7);
            LowPassAll(o, 6000);
            return o;
        }

        private static float[] BeastDeath(AudioRng r, int v)
        {
            var o = Buf(1.3);
            double pv = Pv(v, 2.0);
            Vox(o, r, 0, 0.8, new[] { 124.0 * pv, 110 * pv, 86 * pv, 58 * pv }, new[] { 640.0, 580, 440, 320 },
                new[] { 1300.0, 1150, 950, 800 }, new[] { 2500.0, 2200 }, 1.0, 0.05, 0.3, 0.25, 0.6, 30 * pv, 0.9);
            Vox(o, r, 0, 0.8, new[] { 62.0 * pv, 55 * pv, 43 * pv, 29 * pv }, new[] { 380.0, 300 }, new[] { 800.0, 700 }, new[] { 1900.0 },
                0.5, 0.06, 0.3, 0.1, 0.5, 19, 0.9);
            Drive(o, 1.5);
            // a small deflated whimper
            Vox(o, r, 0.82, 0.3, new[] { 290.0 * pv, 250 * pv, 175 * pv }, new[] { 330.0, 320, 300 }, new[] { 2000.0, 1500, 900 },
                new[] { 2700.0, 2400 }, 0.22, 0.03, 0.15, 0.08);
            LowPassAll(o, 6000);
            return o;
        }

        private static float[] RobotDeath(AudioRng r, int v)
        {
            var o = Buf(0.8);
            double pv = Pv(v, 2.0);
            int seg = (int)(0.034 * SR);
            double midi = 86, ph = 0, f = 0;
            bool on = true;
            for (int i = 0; i < (int)(0.6 * SR); i++)
            {
                if (i % seg == 0)
                {
                    double u = i / (0.6 * SR);
                    midi -= 1 + r.Int(4);
                    if (r.Next() < 0.18) midi += 7;                                        // glitchy hiccup upward
                    f = AudioDsp.MidiHz(midi) * pv;
                    on = u < 0.45 || r.Next() > 0.35;                                      // stuttering out
                }
                ph += f / SR;
                if (ph >= 1.0) ph -= 1.0;
                double e = 1.0 - 0.6 * i / (0.6 * SR);
                int k = i % seg;
                double gate = on ? Math.Min(1.0, Math.Min(k, seg - k) / 40.0) : 0.0;
                o[i] += (float)((ph < 0.5 ? 0.5 : -0.5) * e * gate);
            }
            Tone(o, 0.58, 0.2, 190 * pv, 48, 0.6, 0.004, 0.07, 2);
            Crush(o, 5, 12);
            LowPassAll(o, 6500);
            return o;
        }

        private static float[] Alarm(AudioRng r, int v)
        {
            var o = Buf(0.28);
            double pv = v == 0 ? 1.0 : 1.2;
            Noise(o, r, 0, 0.05, 0.12, 0.01, 0.015, 3, 1400, 1100, 0.8);                   // the "h"
            Vox(o, r, 0.015, 0.2, new[] { 175.0 * pv, 200 * pv, 330 * pv }, new[] { 620.0, 640, 600 }, new[] { 1190.0, 1220, 1300 },
                new[] { 2400.0 }, 1.0, 0.02, 0.05, 0.07);
            Tone(o, 0.05, 0.14, 680 * pv, 1040 * pv, 0.1, 0.01, 0.06, 1);                  // cartoon "?" blip
            return o;
        }

        private static float[] Cheer(AudioRng r, int v)
        {
            var o = Buf(0.65);
            double a = v == 0 ? 392.0 : 440.0, b = v == 0 ? 523.25 : 587.33;
            Vox(o, r, 0, 0.14, new[] { a * 0.97, a, a }, new[] { 420.0, 800, 780 }, new[] { 2000.0, 1300, 1250 }, new[] { 2800.0 },
                0.9, 0.012, 0.03, 0.03, 0, 30, 1.14);
            Vox(o, r, 0.15, 0.26, new[] { b * 0.98, b, b * 1.01, b * 0.97 }, new[] { 620.0, 560, 420 }, new[] { 1900.0, 2100, 2350 },
                new[] { 2800.0, 3000 }, 1.0, 0.012, 0.09, 0.03, 0, 30, 1.14);
            Ping(o, 0.0, a * 2, 0.12, 0.05);
            Ping(o, 0.15, b * 2, 0.16, 0.1);
            Room(o, 0.35, 0.7);
            return o;
        }

        // ------------------------------------------------------------------ UI and scoring

        private static float[] UiClick(AudioRng r)
        {
            var o = Buf(0.07);
            Tone(o, 0, 0.05, 1150, 900, 0.8, 0.0008, 0.011);
            Click(o, r, 0, 0.3, 3400, 1.5, 0.002);
            return o;
        }

        private static float[] UiBack(AudioRng r)
        {
            var o = Buf(0.14);
            Tone(o, 0, 0.12, 640, 400, 0.8, 0.002, 0.03, 1);
            Click(o, r, 0, 0.2, 2200, 1.5, 0.002);
            return o;
        }

        private static float[] UiOpen(AudioRng r)
        {
            var o = Buf(0.24);
            Tone(o, 0, 0.18, 440, 880, 0.7, 0.012, 0.06, 0, 0.8);
            Tone(o, 0, 0.18, 660, 1320, 0.2, 0.012, 0.05, 0, 0.8);
            Noise(o, r, 0, 0.16, 0.16, 0.05, 0.04, 3, 1500, 4500, 1.5);
            return o;
        }

        private static float[] UiBuy(AudioRng r)
        {
            var o = Buf(0.75);
            Click(o, r, 0, 0.6, 1300, 1.2, 0.006);                                         // till drawer
            Modes(o, r, 0, 0.5, 1.0, new[] { 880.0, 1520, 2400 }, new[] { 1.0, 0.6, 0.4 }, new[] { 0.03, 0.025, 0.02 });
            Ping(o, 0.075, 1567.98, 0.7, 0.06);
            Ping(o, 0.15, 2093.0, 0.9, 0.13);
            for (int i = 0; i < 6; i++)                                                  // coins
            {
                double f = 3800 + 3000 * r.Next();
                Modes(o, r, 0.08 + 0.2 * r.Next(), 0.12 + 0.1 * r.Next(), 0.3, new[] { f, f * 1.38 }, new[] { 1.0, 0.6 }, new[] { 0.06, 0.04 });
            }
            Room(o, 0.25, 0.7);
            return o;
        }

        private static float[] UiDenied(AudioRng r)
        {
            var o = Buf(0.27);
            Tone(o, 0, 0.09, 196, 196, 0.8, 0.003, 0, 2);
            Tone(o, 0.115, 0.13, 146.83, 146.83, 0.8, 0.003, 0.2, 2);
            LowPassAll(o, 1700);
            return o;
        }

        private static float[] UiEquip(AudioRng r)
        {
            var o = Buf(0.36);
            Noise(o, r, 0, 0.13, 0.4, 0.025, 0.035, 3, 1400, 2600, 0.9);                   // strap/cloth
            Modes(o, r, 0.11, 0.7, 0.6, new[] { 1800.0, 2950, 4300 }, new[] { 1.0, 0.6, 0.3 }, new[] { 0.016, 0.012, 0.008 });  // buckle
            Tone(o, 0.11, 0.06, 300, 220, 0.4, 0.001, 0.018);
            Ping(o, 0.135, 880, 0.4, 0.05, 0.5);
            return o;
        }

        private static float[] Star(AudioRng r, int v)
        {
            var o = Buf(1.0);
            double[] triad = { 1046.5, 1318.51, 1567.98 };                                // C6, E6, G6: first, second, third star
            double f = triad[v];
            Ping(o, 0, f, 1.0, 0.17);
            Tone(o, 0, 0.5, f * 0.5, f * 0.5, 0.2, 0.004, 0.12);
            if (v == 2) { Ping(o, 0.0, 2093.0, 0.35, 0.2); Ping(o, 0.0, 1046.5, 0.25, 0.2); }
            for (int i = 0; i < 5 + 2 * v; i++)                                           // sparkle
                Tone(o, 0.02 + 0.3 * r.Next(), 0.07, 3800 + 3400 * r.Next(), 3600, 0.07, 0.002, 0.016);
            Room(o, 0.4, 0.76);
            return o;
        }

        private static float[] ScoreTick(AudioRng r, int v)
        {
            var o = Buf(0.045);
            double f = v == 0 ? 1760 : 1975.5;
            Tone(o, 0, 0.035, f, f, 0.8, 0.0006, 0.006);
            Click(o, r, 0, 0.2, 4000, 1.5, 0.0012);
            return o;
        }

        private static void Stab(float[] o, double t0, double f, double dur, double amp)
        {
            Tone(o, t0, dur, f, f, amp * 0.45, 0.006, dur * 0.5, 3);
            Tone(o, t0, dur, f * 1.006, f * 1.006, amp * 0.35, 0.006, dur * 0.5, 3);
            Tone(o, t0, dur, f, f, amp * 0.5, 0.004, dur * 0.6, 1);
            Tone(o, t0, dur * 0.6, f * 2, f * 2, amp * 0.18, 0.002, dur * 0.25);
        }

        private static float[] ComboSting(AudioRng r, int v)
        {
            double c5 = 523.25, e5 = 659.25, g5 = 783.99, c6 = 1046.5, e6 = 1318.51, g6 = 1567.98;
            float[] o;
            if (v == 0)                                                                   // good: a rising fourth
            {
                o = Buf(0.6);
                Stab(o, 0.0, g5, 0.09, 0.8);
                Stab(o, 0.085, c6, 0.3, 1.0);
            }
            else if (v == 1)                                                              // great: arpeggio with a third on top
            {
                o = Buf(0.85);
                Stab(o, 0.0, e5, 0.08, 0.7);
                Stab(o, 0.075, g5, 0.08, 0.8);
                Stab(o, 0.15, c6, 0.42, 1.0);
                Stab(o, 0.15, e6, 0.42, 0.45);
                Ping(o, 0.15, c6 * 2, 0.12, 0.12);
            }
            else                                                                          // spectacular: run, full chord, sparkle, thump
            {
                o = Buf(1.3);
                Stab(o, 0.0, c5, 0.075, 0.7);
                Stab(o, 0.07, e5, 0.075, 0.75);
                Stab(o, 0.14, g5, 0.075, 0.8);
                Stab(o, 0.21, c6, 0.6, 1.0);
                Stab(o, 0.21, e6, 0.6, 0.55);
                Stab(o, 0.21, g6, 0.6, 0.4);
                Stab(o, 0.21, c5 * 0.5, 0.5, 0.5);
                Tone(o, 0.21, 0.3, 110, 55, 0.7, 0.003, 0.08);
                for (int i = 0; i < 9; i++)
                    Tone(o, 0.22 + 0.4 * r.Next(), 0.06, 3600 + 3400 * r.Next(), 3600, 0.06, 0.002, 0.015);
                Noise(o, r, 0.21, 0.4, 0.12, 0.002, 0.09, 3, 5000, 4000, 0.8);
            }
            LowPassAll(o, 5200);
            Room(o, 0.4, 0.76);
            return o;
        }

        private static float[] Countdown(AudioRng r, int v)
        {
            if (v == 0)
            {
                var o = Buf(0.2);
                Tone(o, 0, 0.14, 660, 660, 0.7, 0.003, 0.25);
                Tone(o, 0, 0.14, 660, 660, 0.25, 0.003, 0.1, 1);
                return o;
            }
            else
            {
                var o = Buf(0.62);
                Tone(o, 0, 0.5, 1320, 1320, 0.6, 0.003, 0.22);
                Tone(o, 0, 0.5, 660, 660, 0.4, 0.003, 0.22);
                Tone(o, 0, 0.5, 990, 990, 0.25, 0.003, 0.18, 1);
                Tone(o, 0, 0.3, 1980, 1980, 0.12, 0.003, 0.1);
                return o;
            }
        }

        private static float[] Whoosh(AudioRng r, int v)
        {
            var o = Buf(0.42);
            double lo = v == 0 ? 480 : 700, hi = v == 0 ? 3000 : 3900;
            var a = Buf(0.4);
            Noise(a, r, 0, 0.2, 1.0, 0, 0, 3, lo, hi, 1.8);
            Noise(a, r, 0.2, 0.19, 1.0, 0, 0, 3, hi, lo * 1.6, 1.8);
            var air = Buf(0.4);
            Noise(air, r, 0, 0.39, 0.25, 0, 0, 3, 5000, 5000, 0.7);
            for (int i = 0; i < a.Length; i++)
            {
                double u = (double)i / a.Length;
                double e = u < 0.48 ? Math.Pow(u / 0.48, 1.8) : Math.Pow(1.0 - (u - 0.48) / 0.52, 2.2);
                o[i] += (float)((a[i] + air[i]) * e);
            }
            return o;
        }

        private static float[] WindLoop(AudioRng r)
        {
            int n = (int)(3.0 * SR);
            var body = LoopNoise(r, n, 3, u => 520 + 210 * Lfo(u, 1, 0.1) + 90 * Lfo(u, 3, 0.45), 1.6);
            var whistle = LoopNoise(r, n, 3, u => 1450 + 320 * Lfo(u, 1, 0.18) + 120 * Lfo(u, 2, 0.7), 7.0);
            var low = LoopNoise(r, n, 1, u => 210, 0.7);
            var o = new float[n];
            for (int i = 0; i < n; i++)
            {
                double u = (double)i / n;
                double gust = 0.72 + 0.2 * Lfo(u, 1, 0.12) + 0.08 * Lfo(u, 4, 0.3);
                double g2 = 0.5 + 0.5 * Lfo(u, 1, 0.2);
                o[i] = (float)(body[i] * gust + 0.11 * whistle[i] * g2 * g2 + 0.35 * low[i] * gust);
            }
            return o;
        }
    }
}
