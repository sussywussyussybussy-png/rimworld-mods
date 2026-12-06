# Mother Carey's music (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File CareyAudio.ps1
# Writes, all synthesized here from nothing (32 kHz, 16-bit PCM, stereo, seamless loops):
#   Music\Carey_Fair.wav     - the fair-weather fight. A shanty in D at 108 beats a minute, 32 bars: eight bars of
#                              concertina over a bodhran, eight of tin whistle with the concertina under it, then the
#                              storm gets into it and the whistle breaks into a reel (sixteenth-note runs, the drum
#                              doubling), and eight bars of everything on the tune again.
#   Music\Carey_Mourning.wav - the same tune in D minor at 66, sixteen bars: concertina, then whistle, over a low drone
#                              and a slow drum, with her petrels peeping high over all of it.
#   Music\Carey_Wind.wav     - wind, 24 seconds: gusting noise, for CareyMusic.cs to raise and lower with her height.
# CareyMusic.cs plays them.
# The fight themes the mod ships now come from CareyYar.ps1 (made from YAR.mp3). Run this one with -WindOnly to
# remake only the wind; without it, it writes these synthesized themes over those.
param([string]$Root = (Join-Path $PSScriptRoot '..\..'), [switch]$WindOnly)
$ErrorActionPreference = 'Stop'

Add-Type -TypeDefinition @'
using System;
using System.IO;
public static class CareyScore
{
    const int SR = 32000;
    const double TAU = Math.PI * 2;
    static int N;
    static double[] L, R;
    static Random rng = new Random(40917);

    static double Rn() { return rng.NextDouble(); }
    static double Bi() { return rng.NextDouble() * 2 - 1; }
    static double Hz(int midi) { return 440.0 * Math.Pow(2, (midi - 69) / 12.0); }
    static void Begin(double seconds) { N = (int)Math.Round(seconds * SR); L = new double[N]; R = new double[N]; }
    static void Put(int i, double v, double pan)
    {
        i %= N; if (i < 0) i += N;
        L[i] += v * Math.Min(1.0, 1.0 - pan); R[i] += v * Math.Min(1.0, 1.0 + pan);
    }

    // ---------------------------------------------------------------- voices
    // Concertina: two free reeds a few cents apart, a pulse-ish spectrum, and the bellows breathing.
    static void Reed(double t0, double dur, int midi, double amp, double pan)
    {
        double f = Hz(midi), d = Math.Pow(2, 6 / 1200.0);
        int K = Math.Max(1, Math.Min(14, (int)(5000 / f)));
        var ak = new double[K + 1];
        for (int k = 1; k <= K; k++) ak[k] = Math.Sin(Math.PI * k * 0.32) / k / (1 + k * 0.1);
        double p1 = Rn() * TAU, p2 = Rn() * TAU, rel = 0.09;
        int i0 = (int)(t0 * SR), n = (int)((dur + rel) * SR);
        for (int j = 0; j < n; j++)
        {
            double t = j / (double)SR;
            double env = Math.Min(1, t / 0.035) * (t < dur ? 1 : Math.Max(0, 1 - (t - dur) / rel));
            env *= 0.88 + 0.12 * Math.Sin(TAU * 0.6 * t + p1);
            double a = TAU * f * t + p1, b = TAU * f * d * t + p2, s = 0;
            for (int k = 1; k <= K; k++) s += ak[k] * (Math.Sin(k * a) + Math.Sin(k * b));
            Put(i0 + j, s * env * amp * 0.5, pan);
        }
    }

    // Tin whistle: nearly a sine, a little breath, vibrato that comes in late; cut: a grace note above, flicked first.
    static void Whistle(double t0, double dur, int midi, double amp, double pan, bool cut)
    {
        if (cut) Whistle1(t0 - 0.035, 0.03, midi + 2, amp * 0.8, pan);
        Whistle1(t0, dur, midi, amp, pan);
    }

    static void Whistle1(double t0, double dur, int midi, double amp, double pan)
    {
        double f = Hz(midi), ph = Rn() * TAU, rel = 0.05, lp = 0;
        int i0 = (int)(t0 * SR), n = (int)((dur + rel) * SR);
        for (int j = 0; j < n; j++)
        {
            double t = j / (double)SR;
            double env = Math.Min(1, t / 0.018) * (t < dur ? 1 : Math.Max(0, 1 - (t - dur) / rel));
            double vib = 0.0045 * Math.Min(1, Math.Max(0, (t - 0.16) / 0.2)) * Math.Sin(TAU * 5.6 * t);
            ph += TAU * f * (1 + vib) / SR;
            lp += (Bi() - lp) * 0.25;
            double s = Math.Sin(ph) + 0.22 * Math.Sin(2 * ph) + 0.07 * Math.Sin(3 * ph) + lp * 0.12 * (0.4 + 0.6 * Math.Exp(-t * 12));
            Put(i0 + j, s * env * amp, pan);
        }
    }

    // Bodhran: a skin drum, a thump that drops in pitch, and the stick's tap.
    static void Drum(double t0, double amp, double pan, double pitch)
    {
        int i0 = (int)(t0 * SR), n = (int)(0.4 * SR);
        double ph = 0;
        for (int j = 0; j < n; j++)
        {
            double t = j / (double)SR;
            double f = pitch * (1 + 1.3 * Math.Exp(-t * 28));
            ph += TAU * f / SR;
            double s = Math.Sin(ph) * Math.Exp(-t * 8.5) + Bi() * 0.35 * Math.Exp(-t * 160);
            Put(i0 + j, s * amp, pan);
        }
    }

    // A drone that loops cleanly: its pitch is nudged to a whole number of cycles in the loop.
    static void Drone(int midi, double amp, double pan)
    {
        double f = Hz(midi), cyc = Math.Max(1, Math.Round(f * N / SR)); f = cyc * SR / N;
        for (int j = 0; j < N; j++)
        {
            double t = j / (double)SR, a = TAU * f * t;
            double sw = 0.75 + 0.25 * Math.Sin(TAU * 3.0 * j / N + midi);
            double s = Math.Sin(a) + 0.5 * Math.Sin(2 * a) + 0.28 * Math.Sin(3 * a) + 0.12 * Math.Sin(4 * a);
            Put(j, s * amp * sw, pan);
        }
    }

    // A storm petrel's peep, falling.
    static void Peep(double t0, double amp, double pan)
    {
        double f0 = 3300 + Rn() * 1600, f1 = f0 * (0.68 + Rn() * 0.12), dur = 0.045 + Rn() * 0.05, ph = 0;
        int i0 = (int)(t0 * SR), n = (int)(dur * SR);
        for (int j = 0; j < n; j++)
        {
            double u = j / (double)n, f = f0 + (f1 - f0) * u;
            ph += TAU * f / SR;
            double env = Math.Sin(Math.PI * u);
            Put(i0 + j, (Math.Sin(ph) + 0.2 * Math.Sin(2 * ph)) * env * env * amp, pan);
        }
    }

    // ---------------------------------------------------------------- room
    // A small Schroeder reverb run over the loop twice, so its tail wraps into the start.
    static void Room(double wet)
    {
        int[] cd = { 953, 1187, 1321, 1399 }, ad = { 163, 53 };
        var outL = Verb(L, cd, ad, 0); var outR = Verb(R, cd, ad, 23);
        for (int i = 0; i < N; i++) { L[i] = L[i] * (1 - wet * 0.5) + outL[i] * wet; R[i] = R[i] * (1 - wet * 0.5) + outR[i] * wet; }
    }

    static double[] Verb(double[] x, int[] cd, int[] ad, int spread)
    {
        var y = new double[N];
        var cb = new double[cd.Length][]; var ci = new int[cd.Length]; var cl = new double[cd.Length];
        for (int k = 0; k < cd.Length; k++) cb[k] = new double[cd[k] + spread];
        var ab = new double[ad.Length][]; var ai = new int[ad.Length];
        for (int k = 0; k < ad.Length; k++) ab[k] = new double[ad[k] + spread / 3];
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < N; i++)
            {
                double inp = x[i] * 0.25, s = 0;
                for (int k = 0; k < cd.Length; k++)
                {
                    double o = cb[k][ci[k]];
                    cl[k] = o * 0.7 + cl[k] * 0.3;
                    cb[k][ci[k]] = inp + cl[k] * 0.8;
                    ci[k] = (ci[k] + 1) % cb[k].Length;
                    s += o;
                }
                for (int k = 0; k < ad.Length; k++)
                {
                    double o = ab[k][ai[k]], v = s + o * 0.6;
                    ab[k][ai[k]] = v; ai[k] = (ai[k] + 1) % ab[k].Length;
                    s = o - v * 0.6;
                }
                if (pass == 1) y[i] = s;
            }
        return y;
    }

    static void Finish(string path, double drive, double level)
    {
        double peak = 0;
        for (int i = 0; i < N; i++) { L[i] = Math.Tanh(L[i] * drive); R[i] = Math.Tanh(R[i] * drive); peak = Math.Max(peak, Math.Max(Math.Abs(L[i]), Math.Abs(R[i]))); }
        double g = level / Math.Max(peak, 1e-9);
        using (var bw = new BinaryWriter(File.Create(path)))
        {
            int bytes = N * 4;
            bw.Write(new[] { 'R', 'I', 'F', 'F' }); bw.Write(36 + bytes); bw.Write(new[] { 'W', 'A', 'V', 'E' });
            bw.Write(new[] { 'f', 'm', 't', ' ' }); bw.Write(16); bw.Write((short)1); bw.Write((short)2); bw.Write(SR); bw.Write(SR * 4); bw.Write((short)4); bw.Write((short)16);
            bw.Write(new[] { 'd', 'a', 't', 'a' }); bw.Write(bytes);
            for (int i = 0; i < N; i++) { bw.Write((short)Math.Round(L[i] * g * 32767)); bw.Write((short)Math.Round(R[i] * g * 32767)); }
        }
        double sum = 0;
        for (int i = 0; i < N; i++) sum += L[i] * g * L[i] * g;
        Console.WriteLine(Path.GetFileName(path) + ": " + (N / (double)SR).ToString("0.00") + " s, rms " + (10 * Math.Log10(sum / N)).ToString("0.0") + " dBFS");
    }

    // ---------------------------------------------------------------- the tune
    // bar, start (eighths), length (eighths), note
    static readonly int[] tune = {
        0, 0, 2, 69,  0, 2, 2, 74,  0, 4, 1, 74,  0, 5, 1, 73,  0, 6, 2, 71,
        1, 0, 3, 69,  1, 3, 1, 66,  1, 4, 2, 69,  1, 6, 2, 74,
        2, 0, 2, 76,  2, 2, 1, 76,  2, 3, 1, 74,  2, 4, 2, 73,  2, 6, 2, 69,
        3, 0, 3, 71,  3, 3, 1, 69,  3, 4, 2, 67,  3, 6, 2, 64,
        4, 0, 2, 66,  4, 2, 2, 69,  4, 4, 2, 74,  4, 6, 2, 78,
        5, 0, 3, 76,  5, 3, 1, 74,  5, 4, 2, 73,  5, 6, 2, 71,
        6, 0, 2, 69,  6, 2, 1, 71,  6, 3, 1, 73,  6, 4, 2, 74,  6, 6, 2, 76,
        7, 0, 6, 74 };
    // the chord under each bar: root, and 1 for a major triad
    static readonly int[] chordRoot = { 50, 50, 45, 43, 50, 45, 45, 50 };
    static readonly int[] reelRoot = { 47, 43, 50, 45, 47, 43, 45, 50 };
    static readonly bool[] reelMinor = { true, false, false, false, true, false, false, false };

    // D major to D minor: F# to F, B to Bb, C# to C.
    static int Minor(int m) { int pc = ((m % 12) + 12) % 12; return pc == 6 || pc == 11 || pc == 1 ? m - 1 : m; }

    static void Chord(double t0, double dur, int root, bool minor, double amp)
    {
        Reed(t0, dur, root, amp, -0.25);
        Reed(t0, dur, root + (minor ? 3 : 4), amp * 0.8, -0.1);
        Reed(t0, dur, root + 7, amp * 0.8, 0.05);
    }

    public static void Fair(string path)
    {
        const double bpm = 108;
        double e8 = 60.0 / bpm / 2;               // an eighth
        double bar = e8 * 8;
        Begin(32 * bar);
        for (int b = 0; b < 32; b++)
        {
            double b0 = b * bar;
            int sec = b / 8, k = b % 8;
            bool reel = sec == 2;
            // the drum
            for (int s = 0; s < (reel ? 16 : 8); s++)
            {
                double at = b0 + s * (reel ? e8 / 2 : e8);
                int beat = reel ? s / 2 : s;
                double acc = beat % 4 == 0 && (!reel || s % 2 == 0) ? 1.0 : (beat % 2 == 0 && (!reel || s % 2 == 0) ? 0.6 : 0.28);
                Drum(at, 0.55 * acc, Bi() * 0.15, acc > 0.9 ? 68 : 82);
            }
            // the chords: on the first and the fifth eighth, held for three
            int root = reel ? reelRoot[k] : chordRoot[k];
            bool minor = reel ? reelMinor[k] : false;
            Chord(b0, e8 * 3.2, root, minor, sec == 0 ? 0.10 : 0.13);
            Chord(b0 + 4 * e8, e8 * 3.2, root, minor, sec == 0 ? 0.08 : 0.11);
            if (reel)
            {
                // the storm gets into it: the whistle runs in sixteenths over the chord
                int r = root + 24;
                int[] tones = { r, r + (minor ? 3 : 4), r + 7, r + 12, r + (minor ? 15 : 16) };
                int[] idx = { 0, 1, 2, 3, 2, 1, 2, 3, 4, 3, 2, 3, 2, 1, 0, 1 };
                for (int s = 0; s < 16; s++)
                    Whistle(b0 + s * e8 / 2, e8 / 2 * 0.9, Math.Min(tones[idx[s]], 86), 0.22, 0.2, s % 4 == 0 && Rn() < 0.3);
                continue;
            }
            for (int i = 0; i < tune.Length; i += 4)
            {
                if (tune[i] != k) continue;
                double at = b0 + tune[i + 1] * e8, len = tune[i + 2] * e8;
                if (sec == 0 || sec == 3) Reed(at, len * 0.95, tune[i + 3], 0.32, 0.1);
                if (sec == 1 || sec == 3) Whistle(at, len * 0.92, tune[i + 3] + 12, sec == 3 ? 0.22 : 0.3, 0.25, tune[i + 2] >= 2 && Rn() < 0.35);
            }
        }
        Drone(38, 0.025, 0);
        Room(0.3);
        Finish(path, 1.1, 0.86);
    }

    public static void Mourning(string path)
    {
        const double bpm = 66;
        double e8 = 60.0 / bpm / 2;
        double bar = e8 * 8;
        Begin(16 * bar);
        Drone(38, 0.07, -0.2);
        Drone(45, 0.05, 0.2);
        for (int b = 0; b < 16; b++)
        {
            double b0 = b * bar;
            int sec = b / 8, k = b % 8;
            Drum(b0, 0.6, 0, 52);
            Drum(b0 + 4 * e8, 0.3, 0, 58);
            int root = chordRoot[k];
            Chord(b0, e8 * 7.4, root, true, 0.1);
            for (int i = 0; i < tune.Length; i += 4)
            {
                if (tune[i] != k) continue;
                double at = b0 + tune[i + 1] * e8, len = tune[i + 2] * e8;
                int m = Minor(tune[i + 3]);
                if (sec == 0) Reed(at, len * 0.97, m, 0.3, 0.1);
                else Whistle(at, len * 0.95, m + 12, 0.27, 0.2, false);
            }
        }
        // the petrels, all the way through
        double tt = 0.2;
        while (tt < N / (double)SR)
        {
            int n = 1 + rng.Next(3);
            double pan = Bi() * 0.8;
            for (int c = 0; c < n; c++) Peep(tt + c * (0.08 + Rn() * 0.05), 0.05 + Rn() * 0.04, pan);
            tt += 0.3 + Rn() * 1.3;
        }
        Room(0.45);
        Finish(path, 1.0, 0.84);
    }

    // Wind: noise through a resonant band-pass whose centre and level gust; the gusts are whole cycles of the loop.
    public static void Wind(string path)
    {
        Begin(24);
        double T = N / (double)SR;
        for (int ch = 0; ch < 2; ch++)
        {
            double lo1 = 0, lo2 = 0, bp1 = 0, bp2 = 0, w1 = 0;
            for (int pass = 0; pass < 2; pass++)
                for (int j = 0; j < N; j++)
                {
                    double t = j / (double)SR, u = t / T;
                    double gust = 0.5 + 0.22 * Math.Sin(TAU * 2 * u + ch * 0.7) + 0.16 * Math.Sin(TAU * 5 * u + 1.3) + 0.12 * Math.Sin(TAU * 9 * u + 2.1 + ch);
                    double fc = 260 + 620 * gust, q = 0.18;
                    double x = Bi();
                    // state-variable band-pass
                    double f = 2 * Math.Sin(Math.PI * fc / SR);
                    bp1 += f * (x - lo1 - q * bp1 * 4); lo1 += f * bp1;
                    double fh = 2 * Math.Sin(Math.PI * (fc * 2.4) / SR);
                    bp2 += fh * (x - lo2 - 0.08 * bp2 * 4); lo2 += fh * bp2;
                    w1 += (lo1 - w1) * 0.02;
                    double s = bp1 * (0.35 + 0.9 * gust * gust) + bp2 * 0.18 * gust * gust * gust + w1 * 0.6;
                    if (pass == 1) { if (ch == 0) L[j] = s; else R[j] = s; }
                }
        }
        Finish(path, 0.8, 0.7);
    }
}
'@

$rootFull = [IO.Path]::GetFullPath($Root)
New-Item -ItemType Directory -Force (Join-Path $rootFull 'Music') | Out-Null
if (-not $WindOnly) {
    [CareyScore]::Fair((Join-Path $rootFull 'Music\Carey_Fair.wav'))
    [CareyScore]::Mourning((Join-Path $rootFull 'Music\Carey_Mourning.wav'))
}
[CareyScore]::Wind((Join-Path $rootFull 'Music\Carey_Wind.wav'))
Get-ChildItem (Join-Path $rootFull 'Music\Carey_*.wav') | Select-Object Name, Length
