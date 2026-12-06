# The scarred Feeder's fight score (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File FeederMusic2.ps1 [-Out <Music\Feeder2.wav>]
# 96 seconds, 44.1 kHz mono 16-bit, a seamless loop (FeederMusic.cs reads the PCM directly).
#
# Metal, loud, and going wrong:
#   - an endless fall: nine ring-modulated partials an octave apart sliding down an octave every 12 s (a Shepard
#     glissando: it never stops descending, and it loops without a seam);
#   - anvils: struck-bar modes (inharmonic), sparse at first, then off-beats, then sixteenths, then three against four;
#   - a driven kick under them that doubles and doubles again;
#   - three saws on a low A that drift out of tune with each other as the loop goes on, a tritone creeping in;
#   - a scrape of metal that swells to the end of every four-bar phrase, and bell stabs a tritone apart on the turns;
#   - the whole mix pushed harder into saturation the further it goes. The last half bar drops to the fall alone.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\Music\Feeder2.wav'))
$ErrorActionPreference = 'Stop'

Add-Type -TypeDefinition @'
using System;
using System.IO;
public static class Feeder2Score
{
    const int SR = 44100;
    const double TAU = Math.PI * 2;
    const double Len = 96.0, Beat = 0.5, Bar = 2.0;
    static int N;
    static double[] buf;
    static Random rng = new Random(66013);

    static double R() { return rng.NextDouble(); }
    static double Bi() { return rng.NextDouble() * 2 - 1; }
    static void Put(int i, double v) { i %= N; if (i < 0) i += N; buf[i] += v; }

    // A struck bar: inharmonic modes, a click of noise on the front.
    static void Anvil(double at, double f0, double gain, double decay, double bright)
    {
        double[] ratio = { 1, 2.756, 5.404, 8.933, 13.34, 18.64 };
        int n = (int)(SR * Math.Min(3.0, decay * 6));
        int o = (int)(at * SR);
        double[] ph = new double[6];
        for (int k = 0; k < 6; k++) ph[k] = R() * TAU;
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR, v = 0;
            for (int k = 0; k < 6; k++)
            {
                double f = f0 * ratio[k];
                if (f > 15000) continue;
                double a = Math.Pow(bright, k) / (1 + k * 0.35);
                v += a * Math.Exp(-t / (decay / (1 + k * 0.8))) * Math.Sin(TAU * f * t + ph[k]);
            }
            if (t < 0.012) v += Bi() * (1 - t / 0.012) * 0.9;
            Put(o + i, v * gain);
        }
    }

    static void Kick(double at, double gain)
    {
        int n = (int)(SR * 0.42), o = (int)(at * SR);
        double ph = 0;
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR;
            double f = 38 + 95 * Math.Exp(-t / 0.035);
            ph += TAU * f / SR;
            double v = Math.Tanh(Math.Sin(ph) * 3.2) * Math.Exp(-t / 0.16);
            if (t < 0.004) v += Bi() * 0.5;
            Put(o + i, v * gain);
        }
    }

    static void Bell(double at, double f, double gain)
    {
        int n = (int)(SR * 2.4), o = (int)(at * SR);
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR;
            double idx = 6.5 * Math.Exp(-t / 0.5) + 1.2;
            double v = Math.Sin(TAU * f * t + idx * Math.Sin(TAU * f * 1.414 * t)) * Math.Exp(-t / 0.75);
            Put(o + i, v * gain);
        }
    }

    public static void Render(string path)
    {
        N = (int)(Len * SR);
        buf = new double[N];

        // ---- the endless fall and the saws (written sample by sample)
        double[] php = new double[9];
        double p1 = 0, p2 = 0, p3 = 0, p4 = 0;
        double lpS = 0, lpS2 = 0;
        // the scrape: three resonators on noise
        double[] sl = new double[3], sb = new double[3];
        for (int i = 0; i < N; i++)
        {
            double t = i / (double)SR;
            double m = t / Len;                                   // how far gone it is, 0 .. 1
            double fall = (t / 12.0) % 1.0;
            double v = 0;
            for (int k = 0; k < 9; k++)
            {
                double oct = k - fall;                            // 0 .. 9, sliding down
                double f = 27.5 * Math.Pow(2, oct);
                php[k] += TAU * f / SR;
                if (php[k] > TAU * 1000) php[k] -= TAU * 1000;
                double x = (oct - 3.2) / 1.7;
                double a = Math.Exp(-x * x);
                // ring-modulated against its own inharmonic partial: metal, not organ
                v += a * Math.Sin(php[k]) * (0.55 + 0.45 * Math.Sin(php[k] * 2.756 + m * 3));
            }
            double fallGain = 0.34 + 0.2 * m;

            // three saws on a low A, pulling apart; a tritone leaks in
            double det = 0.004 + 0.05 * m * m;
            p1 += 55.0 / SR; p2 += 55.0 * (1 + det) / SR; p3 += 55.0 * (1 - det * 1.3) / SR; p4 += 77.78 * (1 + det * 0.5) / SR;
            p1 -= Math.Floor(p1); p2 -= Math.Floor(p2); p3 -= Math.Floor(p3); p4 -= Math.Floor(p4);
            double saw = (2 * p1 - 1) + (2 * p2 - 1) + (2 * p3 - 1) + (2 * p4 - 1) * (0.2 + 1.1 * m);
            double cut = 500 + 3800 * m * m;
            double al = 1 - Math.Exp(-TAU * cut / SR);
            lpS += al * (saw - lpS); lpS2 += al * (lpS - lpS2);
            double pulse = 0.72 + 0.28 * Math.Sin(TAU * t / Beat * (m > 0.5 ? 2 : 1));      // it throbs with the beat
            double saws = Math.Tanh(lpS2 * (1.2 + 2.5 * m)) * (0.2 + 0.2 * m) * pulse;

            // the scrape: swells to the end of every four-bar phrase
            double phr = (t % (4 * Bar)) / (4 * Bar);
            double sw = Math.Pow(phr, 3.0) * (0.25 + 0.75 * m);
            double nz = Bi();
            double scr = 0;
            double[] cf = { 1750 + 500 * Math.Sin(t * 0.9), 2900 + 700 * Math.Sin(t * 1.37 + 1), 4300 + 900 * Math.Sin(t * 2.1 + 2) };
            for (int r = 0; r < 3; r++)
            {
                double g = 2 * Math.Sin(Math.PI * cf[r] / SR), q = 0.035;
                double hi = nz - sl[r] - q * sb[r];
                sb[r] += g * hi; sl[r] += g * sb[r];
                scr += sb[r];
            }
            buf[i] += v * fallGain + saws + scr * 0.05 * sw;
        }

        // ---- the hammering
        double[] low = { 110, 103.83, 116.54, 82.41 };
        double[] high = { 392, 415.3, 554.37, 293.66, 587.33, 466.16, 739.99 };
        int bars = (int)(Len / Bar);
        for (int b = 0; b < bars; b++)
        {
            double t0 = b * Bar;
            int sec = b / 12;                                   // 0 .. 3
            bool lastBar = b == bars - 1;
            // kick
            int kdiv = sec < 2 ? 4 : (b >= bars - 4 ? 16 : 8);
            for (int k = 0; k < kdiv; k++)
            {
                double at = t0 + k * Bar / kdiv;
                if (lastBar && at >= t0 + Bar * 0.5) break;
                Kick(at, kdiv == 4 ? 0.95 : (k % (kdiv / 4) == 0 ? 0.95 : 0.55));
            }
            // the great anvil on one and three
            Anvil(t0, low[b % 4 == 3 ? 1 : 0], 0.75, 0.55, 0.85);
            if (!lastBar) Anvil(t0 + Bar * 0.5, low[(b / 2) % 4], 0.6, 0.45, 0.85);
            if (sec >= 1)
            {
                // off-beat clanks
                for (int k = 0; k < 4; k++)
                {
                    if (lastBar && k >= 1) break;
                    Anvil(t0 + (k + 0.5) * Beat, high[(b + k * 3) % 3], 0.3 + 0.08 * sec, 0.12, 0.7);
                }
            }
            if (sec >= 2)
            {
                // sixteenths: fast, hard, the pitch starting to jump
                for (int k = 0; k < 16; k++)
                {
                    if (lastBar && k >= 8) break;
                    if (k % 4 == 0 || (sec == 2 && R() < 0.25)) continue;
                    double f = high[sec == 2 ? (k * 5 + b) % 4 : rng.Next(high.Length)] * (sec == 3 && R() < 0.3 ? 2 : 1);
                    Anvil(t0 + k * Bar / 16, f, (k % 2 == 0 ? 0.3 : 0.2) * (0.8 + 0.4 * R()), 0.07, 0.75);
                }
            }
            if (sec >= 3)
            {
                // three against four, and at the very end thirty-seconds
                for (int k = 0; k < 6; k++)
                {
                    if (lastBar && k >= 3) break;
                    Anvil(t0 + k * Bar / 6, low[rng.Next(low.Length)] * 4 * (R() < 0.5 ? 1.0595 : 1), 0.34, 0.16, 0.9);
                }
                if (b >= bars - 4 && !lastBar)
                    for (int k = 0; k < 32; k++)
                        if (R() < 0.35 + 0.15 * (b - (bars - 4))) Anvil(t0 + k * Bar / 32, high[rng.Next(high.Length)] * 2, 0.16, 0.04, 0.8);
            }
            // bells a tritone apart on the turn of each phrase
            if (b % 4 == 0)
            {
                Bell(t0, 311.13, 0.2 + 0.1 * sec);
                Bell(t0 + (sec >= 2 ? 0.25 : 0.5), 440, 0.16 + 0.1 * sec);
                if (sec >= 2) Bell(t0 + Beat * 1.5, 622.25, 0.12 + 0.06 * sec);
            }
        }
        // the crash that ends it, before the half bar of falling
        Anvil(Len - Bar * 0.5 - 0.001, 61.74, 1.1, 0.9, 0.95);
        Anvil(Len - Bar * 0.5, 87.31, 0.9, 0.8, 0.95);

        // ---- pushed into the red, harder the further it goes
        double peak = 0;
        for (int i = 0; i < N; i++)
        {
            double m = i / (double)N;
            double drive = 1.5 + 2.6 * m;
            double v = Math.Tanh(buf[i] * drive) / Math.Tanh(drive * 0.9);
            buf[i] = v;
            double a = Math.Abs(v);
            if (a > peak) peak = a;
        }
        double g2 = 0.8 / Math.Max(peak, 1e-9);
        using (var bw = new BinaryWriter(File.Create(path)))
        {
            int bytes = N * 2;
            bw.Write(new[] { 'R', 'I', 'F', 'F' }); bw.Write(36 + bytes); bw.Write(new[] { 'W', 'A', 'V', 'E' });
            bw.Write(new[] { 'f', 'm', 't', ' ' }); bw.Write(16); bw.Write((short)1); bw.Write((short)1); bw.Write(SR); bw.Write(SR * 2); bw.Write((short)2); bw.Write((short)16);
            bw.Write(new[] { 'd', 'a', 't', 'a' }); bw.Write(bytes);
            for (int i = 0; i < N; i++) bw.Write((short)Math.Round(Math.Max(-1, Math.Min(1, buf[i] * g2)) * 32767));
        }
        double sum = 0;
        for (int i = 0; i < N; i++) sum += buf[i] * g2 * buf[i] * g2;
        Console.WriteLine("Feeder2.wav: " + Len + " s, peak " + (20 * Math.Log10(0.8)).ToString("0.0") + " dBFS, rms " + (10 * Math.Log10(sum / N)).ToString("0.0") + " dBFS");
    }
}
'@

New-Item -ItemType Directory -Force (Split-Path $Out) | Out-Null
[Feeder2Score]::Render([IO.Path]::GetFullPath($Out))
Get-Item $Out | Select-Object Name, Length
