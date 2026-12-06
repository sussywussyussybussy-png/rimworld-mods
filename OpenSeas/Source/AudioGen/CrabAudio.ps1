# Everything the Beachcomber sounds like (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File CrabAudio.ps1
# Writes, all synthesized here from nothing (32 kHz, 16-bit PCM):
#   Music\Crab_Rave.wav    - what he dances to. 124 beats a minute, 16 bars, stereo, a seamless loop. D minor
#                            (Dm - Bb - F - C). A marimba plays a hook on the 3-3-2 "tresillo" rhythm; a four-on-the-
#                            floor kick, claps on two and four, an off-beat bass and chord stabs come in under it;
#                            and where a drummer would put the hi-hat there are CLAW CLICKS: a low clack on the right
#                            (his crusher) and a high click on the left (his cutter). Two bars of marimba and clicks
#                            alone, six bars of groove with a riser at the end, then eight bars of everything with
#                            the hook answered an octave up.
#   Music\Crab_Fight.wav   - the same hook bent into Dm - Dm - Bb - A at 140, for when you have hurt him: driving
#                            eighth-note bass, a snare, galloping clicks, tom fills. No intro.
#   Sounds\OpenSeas\Crab\  - his noises: Click, Snap, Slam, Pop, Chitter, Scuttle, Crack, Dig, Blub, Call, Castanets.
# CrabMusic.cs reads the two tunes directly and takes the dance's beat from the rave tune's position.
param([string]$Root = (Join-Path $PSScriptRoot '..\..'))
$ErrorActionPreference = 'Stop'

Add-Type -TypeDefinition @'
using System;
using System.IO;
public static class CrabScore
{
    const int SR = 32000;
    const double TAU = Math.PI * 2;
    static int N;
    static double[] dl, dr;          // drums and clicks (never ducked)
    static double[] ml, mr;          // everything that breathes with the kick
    static double[] duck;
    static Random rng = new Random(71203);

    static double R() { return rng.NextDouble(); }
    static double Bi() { return rng.NextDouble() * 2 - 1; }
    static double Hz(int midi) { return 440.0 * Math.Pow(2, (midi - 69) / 12.0); }
    static void Put(double[] l, double[] r, int i, double v, double pan)
    {
        i %= N; if (i < 0) i += N;
        l[i] += v * Math.Min(1.0, 1.0 - pan); r[i] += v * Math.Min(1.0, 1.0 + pan);
    }

    // ---------------------------------------------------------------- voices
    static void Kick(double at, double gain)
    {
        int n = (int)(SR * 0.34), o = (int)(at * SR);
        double ph = 0;
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR;
            double f = 46 + 120 * Math.Exp(-t / 0.03);
            ph += TAU * f / SR;
            double v = Math.Sin(ph) * Math.Exp(-t / 0.15);
            if (t < 0.004) v += Bi() * (1 - t / 0.004) * 0.5;
            Put(dl, dr, o + i, Math.Tanh(v * 1.6) * gain, 0);
        }
        // the bass and the chords get out of its way
        int dn = (int)(SR * 0.3);
        for (int i = 0; i < dn; i++) { int k = (o + i) % N; double d = 1 - 0.72 * Math.Exp(-(i / (double)SR) / 0.11); if (d < duck[k]) duck[k] = d; }
    }

    // band-passed noise: fc Hz, q 0..2 (smaller = narrower)
    static void Noise(double[] l, double[] r, double at, double len, double fc, double q, double gain, double pan, Func<double, double> env)
    {
        int n = (int)(SR * len), o = (int)(at * SR);
        double f = 2 * Math.Sin(Math.PI * Math.Min(fc, 5000) / SR), low = 0, band = 0;
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR;
            double x = Bi();
            low += f * band; double high = x - low - q * band; band += f * high;
            Put(l, r, o + i, band * env(t) * gain, pan);
        }
    }

    static void Clap(double at, double gain)
    {
        for (int k = 0; k < 3; k++) Noise(dl, dr, at + k * 0.011, 0.02, 1700, 0.7, gain * 1.2, 0.1 * (k - 1), delegate(double t) { return Math.Exp(-t / 0.006); });
        Noise(dl, dr, at + 0.03, 0.2, 1500, 0.9, gain, 0, delegate(double t) { return Math.Exp(-t / 0.055); });
    }

    static void Snare(double at, double gain)
    {
        int n = (int)(SR * 0.16), o = (int)(at * SR);
        for (int i = 0; i < n; i++) { double t = i / (double)SR; Put(dl, dr, o + i, Math.Sin(TAU * (190 + 60 * Math.Exp(-t / 0.02)) * t) * Math.Exp(-t / 0.05) * gain * 0.7, 0); }
        Noise(dl, dr, at, 0.2, 2600, 1.2, gain * 1.1, 0, delegate(double t) { return Math.Exp(-t / 0.06); });
    }

    static void Hat(double at, double gain, double decay, double pan)
    {
        int n = (int)(SR * decay * 5), o = (int)(at * SR);
        double lp = 0;
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR, x = Bi();
            lp += 0.45 * (x - lp);
            Put(dl, dr, o + i, (x - lp) * Math.Exp(-t / decay) * gain, pan);
        }
    }

    static void Tom(double at, double f0, double gain, double pan)
    {
        int n = (int)(SR * 0.3), o = (int)(at * SR);
        double ph = 0;
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR;
            ph += TAU * (f0 * (1 + 0.6 * Math.Exp(-t / 0.04))) / SR;
            Put(dl, dr, o + i, Math.Sin(ph) * Math.Exp(-t / 0.11) * gain, pan);
        }
    }

    // A claw shutting: a hard woody tick. body: Hz of its lowest ring (the crusher is lower than the cutter).
    static void Click(double[] l, double[] r, double at, double body, double gain, double pan)
    {
        int n = (int)(SR * 0.09), o = (int)(at * SR);
        double p1 = R() * TAU, p2 = R() * TAU;
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR;
            double v = Math.Sin(TAU * body * t) * Math.Exp(-t / 0.014)
                     + 0.6 * Math.Sin(TAU * body * 1.52 * t + p1) * Math.Exp(-t / 0.009)
                     + 0.4 * Math.Sin(TAU * body * 2.31 * t + p2) * Math.Exp(-t / 0.005)
                     + 0.35 * Math.Sin(TAU * body * 0.42 * t) * Math.Exp(-t / 0.02);
            if (t < 0.0012) v += Bi() * 1.2;
            Put(l, r, o + i, v * gain, pan);
        }
    }

    static void Marimba(double at, double f, double gain, double pan)
    {
        double dec = Math.Min(0.6, 0.42 * Math.Pow(440.0 / f, 0.5) + 0.1);
        int n = (int)(SR * dec * 5), o = (int)(at * SR);
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR;
            double v = Math.Sin(TAU * f * t) * Math.Exp(-t / dec)
                     + 0.34 * Math.Sin(TAU * f * 4.0 * t) * Math.Exp(-t / (dec * 0.22))
                     + 0.1 * Math.Sin(TAU * f * 9.2 * t) * Math.Exp(-t / (dec * 0.08));
            if (t < 0.004) v += Bi() * (1 - t / 0.004) * 0.25;
            double a = Math.Min(1, t / 0.002);
            Put(ml, mr, o + i, v * a * gain, pan);
        }
    }

    // a bright square-ish pluck (the hook's double, an octave up, in the drop)
    static void Pluck(double at, double f, double dur, double gain, double pan, double bright)
    {
        int n = (int)(SR * (dur + 0.12)), o = (int)(at * SR);
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR, v = 0;
            for (int k = 1; k <= 9; k += 2)
            {
                if (f * k > 12000) break;
                v += Math.Sin(TAU * f * k * t) / k * Math.Exp(-t * (k - 1) * bright);
            }
            double e = Math.Min(1, t / 0.003) * Math.Exp(-t / (dur * 0.55)) * (t > dur ? Math.Max(0, 1 - (t - dur) / 0.12) : 1);
            Put(ml, mr, o + i, v * e * gain, pan);
        }
    }

    static void Bass(double at, double f, double dur, double gain, double grit)
    {
        int n = (int)(SR * (dur + 0.04)), o = (int)(at * SR);
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR, v = 0;
            for (int k = 1; k <= 7; k++) v += Math.Sin(TAU * f * k * t) / k * Math.Exp(-t * (k - 1) * 9);
            v += 0.5 * Math.Sin(TAU * f * 0.5 * t);
            if (grit > 0) v = Math.Tanh(v * (1 + grit * 3)) / (1 + grit);
            double e = Math.Min(1, t / 0.006) * (0.55 + 0.45 * Math.Exp(-t / 0.07)) * (t > dur ? Math.Max(0, 1 - (t - dur) / 0.04) : 1);
            Put(ml, mr, o + i, v * e * gain, 0);
        }
    }

    static void Stab(double at, int[] notes, double dur, double gain)
    {
        for (int q = 0; q < notes.Length; q++)
        {
            double f = Hz(notes[q]);
            for (int d = -1; d <= 1; d += 2)
            {
                double ff = f * (1 + d * 0.004);
                int n = (int)(SR * (dur + 0.1)), o = (int)(at * SR);
                for (int i = 0; i < n; i++)
                {
                    double t = i / (double)SR, v = 0;
                    for (int k = 1; k <= 6; k++) v += Math.Sin(TAU * ff * k * t) / k * Math.Exp(-t * (k - 1) * 14);
                    double e = Math.Min(1, t / 0.004) * Math.Exp(-t / (dur * 0.6));
                    Put(ml, mr, o + i, v * e * gain, d * 0.5);
                }
            }
        }
    }

    static void Riser(double at, double len, double gain)
    {
        int n = (int)(SR * len), o = (int)(at * SR);
        double low = 0, band = 0;
        for (int i = 0; i < n; i++)
        {
            double k = i / (double)n;
            double f = 2 * Math.Sin(Math.PI * (400 + 3800 * k * k) / SR);
            double x = Bi();
            low += f * band; double high = x - low - 0.5 * band; band += f * high;
            Put(ml, mr, o + i, band * k * k * gain, Math.Sin(k * 20) * 0.4);
        }
    }

    // ---------------------------------------------------------------- the tunes
    static void Begin(double seconds)
    {
        N = (int)Math.Round(seconds * SR);
        dl = new double[N]; dr = new double[N]; ml = new double[N]; mr = new double[N]; duck = new double[N];
        for (int i = 0; i < N; i++) duck[i] = 1;
    }

    static void Finish(string path, double drive)
    {
        double peak = 0;
        var L = new double[N]; var Rr = new double[N];
        for (int i = 0; i < N; i++)
        {
            L[i] = Math.Tanh((dl[i] + ml[i] * duck[i]) * drive);
            Rr[i] = Math.Tanh((dr[i] + mr[i] * duck[i]) * drive);
            peak = Math.Max(peak, Math.Max(Math.Abs(L[i]), Math.Abs(Rr[i])));
        }
        double g = 0.86 / Math.Max(peak, 1e-9);
        using (var bw = new BinaryWriter(File.Create(path)))
        {
            int bytes = N * 4;
            bw.Write(new[] { 'R', 'I', 'F', 'F' }); bw.Write(36 + bytes); bw.Write(new[] { 'W', 'A', 'V', 'E' });
            bw.Write(new[] { 'f', 'm', 't', ' ' }); bw.Write(16); bw.Write((short)1); bw.Write((short)2); bw.Write(SR); bw.Write(SR * 4); bw.Write((short)4); bw.Write((short)16);
            bw.Write(new[] { 'd', 'a', 't', 'a' }); bw.Write(bytes);
            for (int i = 0; i < N; i++) { bw.Write((short)Math.Round(L[i] * g * 32767)); bw.Write((short)Math.Round(Rr[i] * g * 32767)); }
        }
        double sum = 0;
        for (int i = 0; i < N; i++) sum += L[i] * g * L[i] * g;
        Console.WriteLine(Path.GetFileName(path) + ": " + (N / (double)SR).ToString("0.00") + " s, rms " + (10 * Math.Log10(sum / N)).ToString("0.0") + " dBFS");
    }

    // the hook: step (sixteenths), note
    static readonly int[][] hookA = {
        new[] { 0, 74, 3, 77, 6, 81, 8, 79, 11, 77, 14, 74 },
        new[] { 0, 74, 3, 77, 6, 82, 8, 81, 11, 77, 14, 79 },
        new[] { 0, 72, 3, 77, 6, 81, 8, 84, 11, 81, 14, 77 },
        new[] { 0, 76, 3, 79, 6, 84, 8, 79, 10, 76, 12, 79, 14, 76 } };
    static readonly int[][] hookB = {
        new[] { 0, 81, 2, 86, 3, 81, 6, 77, 8, 81, 11, 86, 14, 84 },
        new[] { 0, 82, 3, 86, 6, 89, 8, 86, 11, 82, 14, 81 },
        new[] { 0, 81, 3, 84, 6, 89, 8, 88, 11, 84, 14, 81 },
        new[] { 0, 79, 2, 84, 4, 88, 6, 91, 8, 88, 10, 84, 12, 79, 14, 76 } };
    static readonly int[] raveBass = { 38, 34, 41, 36 };
    static readonly int[][] raveChord = { new[] { 62, 65, 69 }, new[] { 62, 65, 70 }, new[] { 60, 65, 69 }, new[] { 60, 64, 67 } };

    public static void Rave(string path)
    {
        const double bpm = 124;
        double s16 = 60.0 / bpm / 4;
        Begin(16 * 16 * s16);
        for (int bar = 0; bar < 16; bar++)
        {
            double b0 = bar * 16 * s16;
            int c = bar % 4;
            bool groove = bar >= 2, drop = bar >= 8, last = bar == 15, lift = bar == 7;
            // the marimba
            int[] h = bar >= 12 ? hookB[c] : hookA[c];
            for (int i = 0; i < h.Length; i += 2)
            {
                double at = b0 + h[i] * s16;
                double acc = h[i] == 0 || h[i] == 8 ? 1.0 : 0.82;
                Marimba(at, Hz(h[i + 1]), 0.5 * acc, -0.15);
                if (drop) Pluck(at, Hz(h[i + 1] + 12), 0.16, 0.2 * acc, 0.25, 5);
                if (drop) Marimba(at, Hz(h[i + 1] - 12), 0.22 * acc, 0.2);
            }
            // claws: the cutter (high, left) and the crusher (low, right)
            int[] hi = { 2, 3, 6, 10, 11, 14 };
            for (int i = 0; i < hi.Length; i++)
            {
                bool flam = hi[i] == 3 || hi[i] == 11;
                Click(dl, dr, b0 + hi[i] * s16, 2350 + 90 * Bi(), flam ? 0.34 : 0.24, -0.55);
            }
            int[] lo = { 4, 12 };
            for (int i = 0; i < lo.Length; i++) Click(dl, dr, b0 + lo[i] * s16, 1250 + 50 * Bi(), 0.4, 0.55);
            if (bar % 2 == 1) { Click(dl, dr, b0 + 15 * s16, 1250, 0.3, 0.55); Click(dl, dr, b0 + 15.5 * s16, 2350, 0.3, -0.55); }
            // shaker
            for (int s = 0; s < 16; s++) if (groove || s % 2 == 0) Hat(b0 + s * s16, s % 4 == 2 ? 0.07 : 0.035, 0.012, 0.3 * Math.Sin(s));
            if (!groove)
            {
                if (bar == 1) for (int s = 8; s < 16; s += 2) Kick(b0 + s * s16, 0.45 + 0.05 * s);
                continue;
            }
            // drums
            for (int beat = 0; beat < 4; beat++)
            {
                if (last && beat == 3) break;
                if (lift && beat >= 2) continue;
                Kick(b0 + beat * 4 * s16, 0.95);
                Hat(b0 + (beat * 4 + 2) * s16, drop ? 0.2 : 0.14, 0.035, 0.2);
                if (beat % 2 == 1) Clap(b0 + beat * 4 * s16, drop ? 0.5 : 0.4);
            }
            if (lift)
            {
                for (int s = 8; s < 16; s++) Snare(b0 + s * s16, 0.22 + 0.035 * (s - 8));
                Snare(b0 + 14.5 * s16, 0.4); Snare(b0 + 15.5 * s16, 0.45);
                Riser(b0, 16 * s16, 0.5);
            }
            if (last) { Tom(b0 + 12 * s16, 150, 0.6, -0.4); Tom(b0 + 13 * s16, 120, 0.6, 0); Tom(b0 + 14 * s16, 95, 0.65, 0.4); Click(dl, dr, b0 + 15 * s16, 1250, 0.5, 0.55); Click(dl, dr, b0 + 15.5 * s16, 2350, 0.5, -0.55); }
            // bass on the off-beats, a pick-up into the next bar
            double bf = Hz(raveBass[c]);
            int[] bs = { 2, 6, 10, 14 };
            for (int i = 0; i < bs.Length; i++) { if (lift && bs[i] >= 8) continue; Bass(b0 + bs[i] * s16, bf, 1.7 * s16, 0.55, 0); }
            if (drop && !last) Bass(b0 + 15 * s16, bf * 2, 0.8 * s16, 0.4, 0);
            // chord stabs
            if (drop)
            {
                int[] st = { 3, 6, 11, 14 };
                for (int i = 0; i < st.Length; i++) Stab(b0 + st[i] * s16, raveChord[c], 0.2, 0.085);
            }
            else if (bar >= 4 && !lift) { Stab(b0 + 6 * s16, raveChord[c], 0.3, 0.06); Stab(b0 + 14 * s16, raveChord[c], 0.3, 0.06); }
        }
        Finish(path, 0.55);
    }

    static readonly int[][] fightHook = {
        new[] { 0, 74, 3, 74, 6, 77, 8, 76, 11, 74, 14, 69 },
        new[] { 0, 74, 3, 77, 6, 81, 8, 79, 10, 77, 12, 76, 14, 74 },
        new[] { 0, 70, 3, 74, 6, 77, 8, 82, 11, 81, 14, 77 },
        new[] { 0, 69, 3, 73, 6, 76, 8, 81, 10, 79, 12, 76, 14, 73 } };
    static readonly int[] fightBass = { 38, 38, 34, 33 };
    static readonly int[][] fightChord = { new[] { 62, 65, 69 }, new[] { 62, 65, 69 }, new[] { 62, 65, 70 }, new[] { 61, 64, 69 } };

    public static void Fight(string path)
    {
        const double bpm = 140;
        double s16 = 60.0 / bpm / 4;
        Begin(16 * 16 * s16);
        for (int bar = 0; bar < 16; bar++)
        {
            double b0 = bar * 16 * s16;
            int c = bar % 4;
            bool high = bar >= 8, fill = bar % 4 == 3, last = bar == 15;
            int[] h = fightHook[c];
            for (int i = 0; i < h.Length; i += 2)
            {
                double at = b0 + h[i] * s16;
                Marimba(at, Hz(h[i + 1]), 0.5, -0.15);
                Pluck(at, Hz(h[i + 1]), 0.13, 0.2, 0.2, 2.5);
                if (high) Pluck(at, Hz(h[i + 1] + 12), 0.13, 0.15, -0.3, 4);
            }
            // galloping claws
            for (int s = 0; s < 16; s++)
            {
                int m = s % 4;
                if (m == 1) continue;
                bool acc = m == 0;
                if (m == 0) Click(dl, dr, b0 + s * s16, 1200 + 40 * Bi(), 0.34, 0.55);
                else Click(dl, dr, b0 + s * s16, 2400 + 100 * Bi(), acc ? 0.3 : 0.2, -0.55);
            }
            for (int beat = 0; beat < 4; beat++)
            {
                Kick(b0 + beat * 4 * s16, 1.0);
                if (beat % 2 == 1) Snare(b0 + beat * 4 * s16, 0.55);
                Hat(b0 + (beat * 4 + 2) * s16, 0.17, 0.03, 0.2);
            }
            if (c == 1 || c == 3) Kick(b0 + 14 * s16, 0.8);
            if (fill)
            {
                Tom(b0 + 12 * s16, 170, 0.6, -0.5); Tom(b0 + 13 * s16, 140, 0.6, -0.15); Tom(b0 + 14 * s16, 110, 0.65, 0.2); Tom(b0 + 15 * s16, 90, 0.7, 0.5);
                if (last) { Snare(b0 + 14.5 * s16, 0.4); Snare(b0 + 15.5 * s16, 0.45); }
            }
            double bf = Hz(fightBass[c]);
            for (int s = 0; s < 16; s += 2) Bass(b0 + s * s16, s % 4 == 2 ? bf * 2 : bf, 1.5 * s16, 0.5, 0.6);
            int[] st = { 3, 6, 11, 14 };
            for (int i = 0; i < st.Length; i++) Stab(b0 + st[i] * s16, fightChord[c], 0.16, high ? 0.085 : 0.06);
        }
        Finish(path, 0.75);
    }

    // ---------------------------------------------------------------- his noises (mono)
    static void Mono(string path, double seconds, Action paint, double level)
    {
        Begin(seconds);
        paint();
        double peak = 0;
        var y = new double[N];
        int fade = (int)(SR * 0.02);
        for (int i = 0; i < N; i++)
        {
            y[i] = (dl[i] + dr[i] + ml[i] + mr[i]) * 0.5;
            if (i > N - fade) y[i] *= (N - i) / (double)fade;
            peak = Math.Max(peak, Math.Abs(y[i]));
        }
        double g = level / Math.Max(peak, 1e-9);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        using (var bw = new BinaryWriter(File.Create(path)))
        {
            int bytes = N * 2;
            bw.Write(new[] { 'R', 'I', 'F', 'F' }); bw.Write(36 + bytes); bw.Write(new[] { 'W', 'A', 'V', 'E' });
            bw.Write(new[] { 'f', 'm', 't', ' ' }); bw.Write(16); bw.Write((short)1); bw.Write((short)1); bw.Write(SR); bw.Write(SR * 2); bw.Write((short)2); bw.Write((short)16);
            bw.Write(new[] { 'd', 'a', 't', 'a' }); bw.Write(bytes);
            for (int i = 0; i < N; i++) bw.Write((short)Math.Round(Math.Max(-1, Math.Min(1, y[i] * g)) * 32767));
        }
    }

    // straight in, no wrap-around tails: the buffer is a little longer than the sound
    static void Sine(double at, double len, Func<double, double> freq, Func<double, double> env, double gain)
    {
        int n = (int)(SR * len), o = (int)(at * SR);
        double ph = 0;
        for (int i = 0; i < n && o + i < N; i++) { double t = i / (double)SR; ph += TAU * freq(t) / SR; double x = Math.Sin(ph) * env(t) * gain; dl[o + i] += x; dr[o + i] += x; }
    }

    static void BigClick(double at, double body, double gain)
    {
        Click(dl, dr, at, body, gain, 0);
        Click(dl, dr, at + 0.031, body * 0.97, gain * 0.22, 0);      // the slap back off the water: it is a big claw
        Click(dl, dr, at + 0.074, body * 0.95, gain * 0.1, 0);
    }

    public static void Sounds(string dir)
    {
        for (int v = 1; v <= 3; v++)
        {
            double body = 1500 + 260 * v;
            Mono(Path.Combine(dir, "Click" + v + ".wav"), 0.3, delegate { BigClick(0.005, body, 1); }, 0.8);
        }
        for (int v = 1; v <= 2; v++)
        {
            double body = 820 + 90 * v;
            Mono(Path.Combine(dir, "Snap" + v + ".wav"), 0.5, delegate
            {
                BigClick(0.005, body, 1);
                Click(dl, dr, 0.005, body * 2.6, 0.5, 0);
                Sine(0.005, 0.25, delegate(double t) { return 70 + 90 * Math.Exp(-t / 0.03); }, delegate(double t) { return Math.Exp(-t / 0.07); }, 0.9);
                Noise(dl, dr, 0.005, 0.12, 2200, 1.2, 0.5, 0, delegate(double t) { return Math.Exp(-t / 0.02); });
            }, 0.88);
        }
        for (int v = 1; v <= 2; v++)
        {
            double f0 = 42 - 4 * v;
            Mono(Path.Combine(dir, "Slam" + v + ".wav"), 1.2, delegate
            {
                Sine(0.01, 0.9, delegate(double t) { return f0 + 70 * Math.Exp(-t / 0.05); }, delegate(double t) { return Math.Exp(-t / 0.22); }, 1.2);
                Noise(dl, dr, 0.01, 0.5, 500, 1.4, 1.0, 0, delegate(double t) { return Math.Exp(-t / 0.09); });
                Noise(dl, dr, 0.04, 0.9, 1800, 1.6, 0.35, 0, delegate(double t) { return Math.Exp(-t / 0.25) * (0.6 + 0.4 * Math.Sin(t * 90)); });
                BigClick(0.01, 700, 0.6);
            }, 0.9);
        }
        for (int v = 1; v <= 2; v++)
        {
            double top = 1100 + 300 * v;
            Mono(Path.Combine(dir, "Pop" + v + ".wav"), 0.3, delegate
            {
                Sine(0.005, 0.07, delegate(double t) { return 320 + (top - 320) * Math.Min(1, t / 0.045); }, delegate(double t) { return Math.Min(1, t / 0.004) * Math.Exp(-t / 0.03); }, 1);
                Noise(dl, dr, 0.05, 0.18, 3000, 1.3, 0.3, 0, delegate(double t) { return Math.Exp(-t / 0.04); });
            }, 0.75);
        }
        for (int v = 1; v <= 2; v++)
        {
            int seed = v;
            Mono(Path.Combine(dir, "Chitter" + v + ".wav"), 1.0, delegate
            {
                double t = 0.01, gap = seed == 1 ? 0.085 : 0.045;
                for (int k = 0; k < 13 && t < 0.85; k++)
                {
                    Click(dl, dr, t, 1900 + 700 * R(), 0.5 + 0.5 * R(), 0);
                    t += gap * (0.8 + 0.4 * R());
                    gap *= seed == 1 ? 0.9 : 1.09;
                }
            }, 0.7);
        }
        for (int v = 1; v <= 2; v++)
        {
            Mono(Path.Combine(dir, "Scuttle" + v + ".wav"), 0.9, delegate
            {
                double t = 0.01;
                for (int k = 0; k < 12 && t < 0.8; k++)
                {
                    Noise(dl, dr, t, 0.05, 700 + 600 * R(), 0.8, 0.6 + 0.4 * R(), 0, delegate(double x) { return Math.Exp(-x / 0.009); });
                    Sine(t, 0.04, delegate(double x) { return 140 + 40 * R(); }, delegate(double x) { return Math.Exp(-x / 0.012); }, 0.25);
                    t += 0.05 + 0.04 * R();
                }
            }, 0.6);
        }
        for (int v = 1; v <= 2; v++)
        {
            Mono(Path.Combine(dir, "Crack" + v + ".wav"), 1.1, delegate
            {
                double t = 0.01;
                while (t < 0.9)
                {
                    double k = t / 0.9;
                    Noise(dl, dr, t, 0.03, 1500 + 2500 * R(), 1.5, (0.4 + 0.6 * R()) * (1 - 0.5 * k), 0, delegate(double x) { return Math.Exp(-x / 0.004); });
                    if (R() < 0.3) Click(dl, dr, t, 500 + 500 * R(), 0.7, 0);
                    t += 0.004 + 0.06 * R() * (0.3 + k);
                }
                Sine(0.0, 0.7, delegate(double x) { return 85 + 30 * Math.Sin(x * 31); }, delegate(double x) { return 0.5 * Math.Exp(-x / 0.3) * (0.5 + 0.5 * Math.Sign(Math.Sin(x * 260))); }, 0.5);
                BigClick(0.012, 620, 1);
            }, 0.88);
        }
        for (int v = 1; v <= 2; v++)
        {
            Mono(Path.Combine(dir, "Dig" + v + ".wav"), 1.2, delegate
            {
                for (int k = 0; k < 3; k++)
                {
                    double at = 0.02 + k * 0.36 + 0.05 * R(), fc = 1300 + 500 * R();
                    Noise(dl, dr, at, 0.3, fc, 1.5, 1, 0, delegate(double x) { return Math.Sin(Math.PI * Math.Min(1, x / 0.28)) * (0.7 + 0.3 * Math.Sin(x * 140)); });
                    Noise(dl, dr, at, 0.3, 400, 1.3, 0.5, 0, delegate(double x) { return Math.Sin(Math.PI * Math.Min(1, x / 0.28)); });
                }
            }, 0.6);
        }
        Mono(Path.Combine(dir, "Blub1.wav"), 1.4, delegate
        {
            for (int k = 0; k < 16; k++)
            {
                double at = 0.02 + 1.2 * R(), f = 260 + 500 * R();
                Sine(at, 0.08, delegate(double x) { return f * (1 + 1.6 * Math.Min(1, x / 0.06)); }, delegate(double x) { return Math.Min(1, x / 0.005) * Math.Exp(-x / 0.03); }, 0.5 + 0.5 * R());
            }
        }, 0.7);
        for (int v = 1; v <= 2; v++)
        {
            bool rise = v == 1;
            Mono(Path.Combine(dir, "Call" + v + ".wav"), 1.3, delegate
            {
                // a rasp: a row of ticks speeding up (or slowing down), each one ringing a hollow shell
                double t = 0.02, rate = rise ? 24 : 62;
                while (t < 1.1)
                {
                    double k = t / 1.1;
                    double amp = Math.Sin(Math.PI * Math.Min(1, k * 1.05)) * (0.6 + 0.4 * R());
                    Click(dl, dr, t, (rise ? 520 + 420 * k : 940 - 380 * k) * (1 + 0.03 * Bi()), amp, 0);
                    Click(dl, dr, t, (rise ? 1300 + 900 * k : 2200 - 800 * k), amp * 0.35, 0);
                    t += 1.0 / rate;
                    rate = rise ? rate * 1.035 : rate * 0.972;
                }
                Sine(0.02, 1.1, delegate(double x) { return rise ? 95 + 60 * x : 150 - 50 * x; }, delegate(double x) { return 0.35 * Math.Sin(Math.PI * Math.Min(1, x / 1.1)); }, 1);
            }, 0.85);
        }
        // the castanets in a colonist's hand: one bar of his rhythm
        Mono(Path.Combine(dir, "Castanets1.wav"), 2.1, delegate
        {
            double s16 = 60.0 / 124 / 4;
            int[] st = { 0, 3, 6, 8, 11, 14, 15 };
            for (int i = 0; i < st.Length; i++)
            {
                double at = 0.01 + st[i] * s16;
                Click(dl, dr, at, st[i] % 8 == 0 ? 1500 : 2300, st[i] % 8 == 0 ? 1.0 : 0.7, 0);
                if (st[i] == 3 || st[i] == 11) Click(dl, dr, at + 0.028, 2500, 0.45, 0);
            }
        }, 0.75);
        Console.WriteLine("sounds written to " + dir);
    }
}
'@

$rootFull = [IO.Path]::GetFullPath($Root)
New-Item -ItemType Directory -Force (Join-Path $rootFull 'Music') | Out-Null
New-Item -ItemType Directory -Force (Join-Path $rootFull 'Sounds\OpenSeas\Crab') | Out-Null
[CrabScore]::Rave((Join-Path $rootFull 'Music\Crab_Rave.wav'))
[CrabScore]::Fight((Join-Path $rootFull 'Music\Crab_Fight.wav'))
[CrabScore]::Sounds((Join-Path $rootFull 'Sounds\OpenSeas\Crab'))
Get-ChildItem (Join-Path $rootFull 'Music\Crab_*.wav'), (Join-Path $rootFull 'Sounds\OpenSeas\Crab\*.wav') | Select-Object Name, Length
