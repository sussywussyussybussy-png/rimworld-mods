# Open Seas - anomaly audio toolkit (run-time: never; this only GENERATES .wav files, it is not part of the mod DLL).
#
#   . "$PSScriptRoot\AnomalyToolkit.ps1"            # dot-source it (Windows PowerShell 5.1), then compose:
#   $rng = New-Object Rng 41
#   $x   = [Vox]::Taunt($rng, 0, 150, 0.9)           # every building block returns a double[] (mono, at [Snd]::SR)
#   Save-OsWav -Path "$out\Taunt1.wav" -Samples ([Snd]::Space($x, 'fog'))
#   Test-OsWav  -Path "$out\Taunt1.wav" -MinSec 1 -MaxSec 5
#
# No audio tool exists on this machine, so everything is synthesised: inline C# 5 compiled by Add-Type (cached as a
# library in %TEMP%\OpenSeasAudio so a recipe script can reference it from its own Add-Type), a 16-bit PCM WAV writer,
# and a numeric analyser (peak / RMS / DC / clipping / centroid / rolloff / strongest line / pitch / onsets / silence
# / loop seam / stereo correlation) that stands in for ears. See Design\briefs\audio-pipeline.md for the API tour and
# the "how to voice one anomaly" recipe. AnomalySelfTest.ps1 checks the toolkit itself (run it after any edit here);
# AnomalyDemo.ps1 regenerates the design samples in Design\audio-samples.
#
# Classes:  Rng (seeded variation)  Snd (curves, oscillators, noise, filters, effects, reverb, mastering)  Mixer
#           Vox (glottal source, formants, wordless speech, growl, moan, whisper, chuckle, hum, scream)
#           Wet (squelch, chew, tear, slurp, crunch, gulp, heartbeat, wet footsteps)
#           Bug (clicks, chitter, stridulation, rattle)
#           Sea (bubbles, gurgle, sonar, whale, hydrophone hiss, infrasound rumble, cavitation snap, reef crackle,
#                splash, breach)   Bell (bell, gong, drowned bell, a count of tolls)   Wav (write / read / analyse)
#
# Conventions: generator arguments start with the Rng; a trailing F in a name (SineF, SawF, GlottalF) means "takes a
# frequency CURVE (double[] of Hz per sample)"; *Sweep filters take a cutoff curve. Curves are just double[] too.

$OsToolkitSource = @'
using System;
using System.IO;
using System.Collections.Generic;

// ------------------------------------------------------------------------------------------------ random variation
public sealed class Rng
{
    readonly Random r;
    public readonly int Seed;
    public Rng(int seed) { Seed = seed; r = new Random(seed); }
    public double U() { return r.NextDouble(); }                                   // 0..1
    public double Bi() { return r.NextDouble() * 2 - 1; }                          // -1..1
    public double Range(double a, double b) { return a + (b - a) * r.NextDouble(); }
    public double LogRange(double a, double b) { return a * Math.Pow(b / a, r.NextDouble()); }   // for Hz and seconds
    public double Vary(double x, double pct) { return x * (1 + (r.NextDouble() * 2 - 1) * pct); } // x +- pct (0.1 = 10%)
    public double Gauss() { double u = 1 - r.NextDouble(), v = r.NextDouble(); return Math.Sqrt(-2 * Math.Log(u)) * Math.Cos(6.283185307179586 * v); }
    public double Exp(double mean) { return -mean * Math.Log(1 - r.NextDouble() * 0.999999); }   // gaps between random events
    public int Int(int a, int bExclusive) { return r.Next(a, bExclusive); }
    public bool Chance(double p) { return r.NextDouble() < p; }
    public double Pick(params double[] xs) { return xs[r.Next(xs.Length)]; }
    public Rng Fork() { return new Rng(r.Next()); }                                // an independent child stream
}

// A state-variable filter that stays stable while its cutoff is swept every sample (Zavalishin TPT form).
public sealed class Svf
{
    double ic1, ic2, g, k, a1, a2, a3;
    public double Low, Band, High;                                                // Band is normalised to unity peak gain
    public void Set(double hz, double q)
    {
        if (hz < 5) hz = 5;
        double ny = Snd.SR * 0.49; if (hz > ny) hz = ny;
        if (q < 0.1) q = 0.1;
        g = Math.Tan(Math.PI * hz / Snd.SR); k = 1.0 / q;
        a1 = 1.0 / (1.0 + g * (g + k)); a2 = g * a1; a3 = g * a2;
    }
    public void Tick(double x)
    {
        double v3 = x - ic2, v1 = a1 * ic1 + a2 * v3, v2 = ic2 + a2 * ic1 + a3 * v3;
        ic1 = 2 * v1 - ic1; ic2 = 2 * v2 - ic2;
        Low = v2; Band = v1 * k; High = x - k * v1 - v2;
    }
}

// Layers buffers at time offsets: m.Add(x, atSeconds, gain) ... m.Render().
public sealed class Mixer
{
    readonly List<double[]> bufs = new List<double[]>();
    readonly List<int> offs = new List<int>();
    readonly List<double> gains = new List<double>();
    public void Add(double[] x, double atSec, double gain)
    {
        if (x == null || x.Length == 0) return;
        bufs.Add(x); offs.Add(Math.Max(0, (int)Math.Round(atSec * Snd.SR))); gains.Add(gain);
    }
    public void Add(double[] x, double atSec) { Add(x, atSec, 1.0); }
    public double Length { get { int n = 0; for (int i = 0; i < bufs.Count; i++) n = Math.Max(n, offs[i] + bufs[i].Length); return n / (double)Snd.SR; } }
    public double[] Render()
    {
        int n = 1; for (int i = 0; i < bufs.Count; i++) n = Math.Max(n, offs[i] + bufs[i].Length);
        var y = new double[n];
        for (int b = 0; b < bufs.Count; b++) { var x = bufs[b]; int o = offs[b]; double g = gains[b]; for (int i = 0; i < x.Length; i++) y[o + i] += x[i] * g; }
        return y;
    }
}

// ------------------------------------------------------------------------------------------------ core DSP
public static class Snd
{
    public static int SR = 32000;                                                  // 22050..44100; set BEFORE building buffers
    public const double TAU = 6.283185307179586;

    public static void SetRate(int sr) { if (sr < 22050 || sr > 44100) throw new ArgumentException("sample rate must be 22050..44100"); SR = sr; }
    public static int N(double sec) { int n = (int)Math.Round(sec * SR); return n < 1 ? 1 : n; }
    public static double Sec(double[] x) { return x.Length / (double)SR; }
    public static double Db(double db) { return Math.Pow(10, db / 20.0); }          // dB -> linear gain
    public static double ToDb(double lin) { return 20 * Math.Log10(Math.Max(Math.Abs(lin), 1e-12)); }
    public static double Semi(double semitones) { return Math.Pow(2, semitones / 12.0); }
    public static double Smooth(double t) { if (t < 0) t = 0; if (t > 1) t = 1; return t * t * (3 - 2 * t); }
    static double At(double[] c, int i) { return c[i < c.Length ? i : c.Length - 1]; }

    // ---------------------------------------------------------------- curves and envelopes (all are plain double[])
    public static double[] Silence(double sec) { return new double[N(sec)]; }
    public static double[] Const(double sec, double v) { var y = new double[N(sec)]; for (int i = 0; i < y.Length; i++) y[i] = v; return y; }
    public static double[] Line(double sec, double a, double b) { int n = N(sec); var y = new double[n]; for (int i = 0; i < n; i++) y[i] = a + (b - a) * i / Math.Max(1, n - 1); return y; }
    public static double[] Exp(double sec, double a, double b) { int n = N(sec); var y = new double[n]; double r = b / a; for (int i = 0; i < n; i++) y[i] = a * Math.Pow(r, i / (double)Math.Max(1, n - 1)); return y; }
    // Glide from f0 to f1 in the log (musical) domain; shape < 1 moves early, > 1 moves late.
    public static double[] Glide(double sec, double f0, double f1, double shape) { int n = N(sec); var y = new double[n]; double r = f1 / f0; for (int i = 0; i < n; i++) y[i] = f0 * Math.Pow(r, Math.Pow(i / (double)Math.Max(1, n - 1), shape)); return y; }
    // Breakpoint curve: pairs of (time 0..1, value), smoothstep between them. Curve(2.0, 0,0, 0.1,1, 1,0)
    public static double[] Curve(double sec, params double[] tv) { return Bp(sec, tv, true); }
    public static double[] CurveLin(double sec, params double[] tv) { return Bp(sec, tv, false); }
    static double[] Bp(double sec, double[] tv, bool smooth)
    {
        if (tv == null || tv.Length < 2 || tv.Length % 2 != 0) throw new ArgumentException("pass pairs of (time01, value)");
        int n = N(sec), m = tv.Length / 2, seg = 0; var y = new double[n];
        for (int i = 0; i < n; i++)
        {
            double t = n > 1 ? i / (double)(n - 1) : 0;
            if (m == 1) { y[i] = tv[1]; continue; }
            while (seg < m - 2 && t > tv[(seg + 1) * 2]) seg++;
            double t0 = tv[seg * 2], v0 = tv[seg * 2 + 1], t1 = tv[seg * 2 + 2], v1 = tv[seg * 2 + 3];
            double u = t1 > t0 ? (t - t0) / (t1 - t0) : 1; if (u < 0) u = 0; if (u > 1) u = 1;
            if (smooth) u = Smooth(u);
            y[i] = v0 + (v1 - v0) * u;
        }
        return y;
    }
    public static double[] Adsr(double sec, double a, double d, double sustain, double r)
    {
        int n = N(sec); var y = new double[n];
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR, v;
            if (t < a) v = t / a; else if (t < a + d) v = 1 + (sustain - 1) * (t - a) / d; else v = sustain;
            double left = sec - t; if (left < r) v *= Smooth(left / r);
            y[i] = v;
        }
        return y;
    }
    // Percussive: linear attack then exp(-t/tau).
    public static double[] Perc(double sec, double attack, double tau) { int n = N(sec); var y = new double[n]; for (int i = 0; i < n; i++) { double t = i / (double)SR; y[i] = t < attack ? t / attack : Math.Exp(-(t - attack) / tau); } return y; }
    // Smooth fade in over a seconds and out over r seconds, 1 in between.
    public static double[] Swell(double sec, double a, double r) { int n = N(sec); var y = new double[n]; for (int i = 0; i < n; i++) { double t = i / (double)SR; y[i] = Smooth(t / Math.Max(a, 1e-6)) * Smooth((sec - t) / Math.Max(r, 1e-6)); } return y; }
    public static double[] Hann(double sec) { int n = N(sec); var y = new double[n]; for (int i = 0; i < n; i++) y[i] = 0.5 - 0.5 * Math.Cos(TAU * i / Math.Max(1, n - 1)); return y; }
    public static double[] Lfo(double sec, double hz, double lo, double hi, double phase01) { int n = N(sec); var y = new double[n]; for (int i = 0; i < n; i++) y[i] = lo + (hi - lo) * (0.5 + 0.5 * Math.Sin(TAU * (hz * i / SR + phase01))); return y; }
    // Smooth random wandering between lo and hi, with new targets hz times a second (organic, never periodic).
    public static double[] Wander(Rng rng, double sec, double hz, double lo, double hi)
    {
        int n = N(sec); var y = new double[n]; double step = SR / Math.Max(hz, 0.01); int knots = (int)(n / step) + 4;
        var k = new double[knots]; for (int i = 0; i < knots; i++) k[i] = rng.U();
        for (int i = 0; i < n; i++)
        {
            double p = i / step; int j = (int)p; double u = p - j;
            double p0 = k[j], p1 = k[j + 1], p2 = k[j + 2], pm = j > 0 ? k[j - 1] : p0;
            double v = 0.5 * (2 * p0 + (-pm + p1) * u + (2 * pm - 5 * p0 + 4 * p1 - p2) * u * u + (-pm + 3 * p0 - 3 * p1 + p2) * u * u * u);
            if (v < 0) v = 0; if (v > 1) v = 1;
            y[i] = lo + (hi - lo) * v;
        }
        return y;
    }
    // Pitch modulation helpers for frequency curves.
    public static double[] Vibrato(double[] f, double hz, double depth, double onsetSec) { var y = new double[f.Length]; for (int i = 0; i < y.Length; i++) { double t = i / (double)SR; y[i] = f[i] * (1 + depth * Smooth(onsetSec <= 0 ? 1 : t / onsetSec) * Math.Sin(TAU * hz * t)); } return y; }
    public static double[] Drift(Rng rng, double[] f, double hz, double depth) { var w = Wander(rng, f.Length / (double)SR, hz, -1, 1); var y = new double[f.Length]; for (int i = 0; i < y.Length; i++) y[i] = f[i] * (1 + depth * w[i]); return y; }

    // ---------------------------------------------------------------- buffer arithmetic
    public static double[] Mul(double[] a, double k) { var y = new double[a.Length]; for (int i = 0; i < y.Length; i++) y[i] = a[i] * k; return y; }
    public static double[] Mul(double[] a, double[] env) { var y = new double[a.Length]; for (int i = 0; i < y.Length; i++) y[i] = a[i] * At(env, i); return y; }
    public static double[] Add(double[] a, double[] b) { var y = new double[Math.Max(a.Length, b.Length)]; for (int i = 0; i < a.Length; i++) y[i] = a[i]; for (int i = 0; i < b.Length; i++) y[i] += b[i]; return y; }
    public static double[] Mix(params double[][] xs) { int n = 1; foreach (var x in xs) n = Math.Max(n, x.Length); var y = new double[n]; foreach (var x in xs) for (int i = 0; i < x.Length; i++) y[i] += x[i]; return y; }
    public static double[] Layer(double[] a, double[] b, double atSec, double gain) { int o = Math.Max(0, (int)Math.Round(atSec * SR)); var y = new double[Math.Max(a.Length, o + b.Length)]; Array.Copy(a, y, a.Length); for (int i = 0; i < b.Length; i++) y[o + i] += b[i] * gain; return y; }
    public static double[] Concat(params double[][] xs) { int n = 0; foreach (var x in xs) n += x.Length; var y = new double[n]; int o = 0; foreach (var x in xs) { Array.Copy(x, 0, y, o, x.Length); o += x.Length; } return y; }
    public static double[] Pad(double[] x, double beforeSec, double afterSec) { int b = (int)(beforeSec * SR), a = (int)(afterSec * SR); var y = new double[b + x.Length + a]; Array.Copy(x, 0, y, b, x.Length); return y; }
    public static double[] Cut(double[] x, double fromSec, double lenSec) { int a = Math.Min(x.Length, Math.Max(0, (int)(fromSec * SR))), n = Math.Max(1, Math.Min(x.Length - a, (int)(lenSec * SR))); var y = new double[n]; Array.Copy(x, a, y, 0, n); return y; }
    public static double[] Reverse(double[] x) { var y = new double[x.Length]; for (int i = 0; i < y.Length; i++) y[i] = x[x.Length - 1 - i]; return y; }
    public static double[] Repeat(double[] x, int times) { var y = new double[x.Length * times]; for (int k = 0; k < times; k++) Array.Copy(x, 0, y, k * x.Length, x.Length); return y; }
    public static double[] Fade(double[] x, double inSec, double outSec)
    {
        var y = (double[])x.Clone(); int a = Math.Min(y.Length / 2, (int)(inSec * SR)), r = Math.Min(y.Length / 2, (int)(outSec * SR));
        for (int i = 0; i < a; i++) y[i] *= Smooth(i / (double)a);
        for (int i = 0; i < r; i++) y[y.Length - 1 - i] *= Smooth(i / (double)r);
        return y;
    }
    public static double[] Crossfade(double[] a, double[] b, double sec)
    {
        int xf = Math.Min(Math.Min(a.Length, b.Length), (int)(sec * SR)); var y = new double[a.Length + b.Length - xf];
        Array.Copy(a, y, a.Length - xf);
        for (int i = 0; i < xf; i++) { double u = i / (double)xf; y[a.Length - xf + i] = a[a.Length - xf + i] * Math.Sqrt(1 - u) + b[i] * Math.Sqrt(u); }
        Array.Copy(b, xf, y, a.Length, b.Length - xf);
        return y;
    }
    public static double PeakOf(double[] x) { double p = 0; foreach (double v in x) { double a = Math.Abs(v); if (a > p) p = a; } return p; }
    public static double RmsOf(double[] x) { double s = 0; foreach (double v in x) s += v * v; return Math.Sqrt(s / Math.Max(1, x.Length)); }
    public static double[] Norm(double[] x) { return Normalize(x, 1.0); }           // peak 1.0, for weighting layers
    public static double[] Normalize(double[] x, double peak) { double p = PeakOf(x); return p < 1e-12 ? (double[])x.Clone() : Mul(x, peak / p); }

    // ---------------------------------------------------------------- oscillators
    public static double[] Sine(double sec, double hz) { int n = N(sec); var y = new double[n]; for (int i = 0; i < n; i++) y[i] = Math.Sin(TAU * hz * i / SR); return y; }
    public static double[] SineF(double[] f) { var y = new double[f.Length]; double ph = 0; for (int i = 0; i < y.Length; i++) { y[i] = Math.Sin(ph); ph += TAU * f[i] / SR; if (ph > TAU) ph -= TAU; } return y; }
    static double Blep(double t, double dt) { if (t < dt) { t /= dt; return t + t - t * t - 1; } if (t > 1 - dt) { t = (t - 1) / dt; return t * t + t + t + 1; } return 0; }
    public static double[] SawF(double[] f) { var y = new double[f.Length]; double ph = 0; for (int i = 0; i < y.Length; i++) { double dt = Math.Min(0.45, f[i] / SR); y[i] = 2 * ph - 1 - Blep(ph, dt); ph += dt; if (ph >= 1) ph -= 1; } return y; }
    public static double[] SquareF(double[] f, double duty) { var y = new double[f.Length]; double ph = 0; for (int i = 0; i < y.Length; i++) { double dt = Math.Min(0.45, f[i] / SR); double v = ph < duty ? 1 : -1; v += Blep(ph, dt); double p2 = ph - duty; if (p2 < 0) p2 += 1; v -= Blep(p2, dt); y[i] = v; ph += dt; if (ph >= 1) ph -= 1; } return y; }
    public static double[] TriF(double[] f) { var y = new double[f.Length]; double ph = 0; for (int i = 0; i < y.Length; i++) { y[i] = 4 * Math.Abs(ph - 0.5) - 1; ph += f[i] / SR; if (ph >= 1) ph -= 1; } return y; }
    // Additive: amps[k] is the level of harmonic k+1; partials above Nyquist are skipped.
    public static double[] HarmF(double[] f, params double[] amps)
    {
        var y = new double[f.Length]; double ph = 0;
        for (int i = 0; i < y.Length; i++)
        {
            double s = 0; for (int k = 0; k < amps.Length; k++) if (f[i] * (k + 1) < SR * 0.47) s += amps[k] * Math.Sin(ph * (k + 1));
            y[i] = s; ph += TAU * f[i] / SR; if (ph > TAU * 64) ph -= TAU * 64;
        }
        return y;
    }
    // Two-operator FM: carrier curve, modulator = carrier * ratio, index curve (0 = pure sine, 3+ = clangorous).
    public static double[] FmF(double[] f, double ratio, double[] index) { var y = new double[f.Length]; double pc = 0, pm = 0; for (int i = 0; i < y.Length; i++) { y[i] = Math.Sin(pc + At(index, i) * Math.Sin(pm)); pc += TAU * f[i] / SR; pm += TAU * f[i] * ratio / SR; } return y; }
    // Two sines beatHz apart: the classic slow throb.
    public static double[] Beat(double sec, double hz, double beatHz) { int n = N(sec); var y = new double[n]; for (int i = 0; i < n; i++) { double t = i / (double)SR; y[i] = 0.5 * (Math.Sin(TAU * hz * t) + Math.Sin(TAU * (hz + beatHz) * t)); } return y; }

    // ---------------------------------------------------------------- noise (each scaled to a steady level)
    public static double[] White(Rng rng, double sec) { var y = new double[N(sec)]; for (int i = 0; i < y.Length; i++) y[i] = rng.Bi(); return y; }
    public static double[] Pink(Rng rng, double sec)
    {
        var y = new double[N(sec)]; double b0 = 0, b1 = 0, b2 = 0;
        for (int i = 0; i < y.Length; i++) { double w = rng.Bi(); b0 = 0.99765 * b0 + w * 0.0990460; b1 = 0.96300 * b1 + w * 0.2965164; b2 = 0.57000 * b2 + w * 1.0526913; y[i] = b0 + b1 + b2 + w * 0.1848; }
        return Level(y, 0.3);
    }
    public static double[] Brown(Rng rng, double sec) { var y = new double[N(sec)]; double b = 0; for (int i = 0; i < y.Length; i++) { b = b * 0.998 + rng.Bi() * 0.02; y[i] = b; } return Level(y, 0.3); }
    // Random single-sample impulses, perSec per second on average: feed it to a filter for crackle, ticks, tears.
    public static double[] Dust(Rng rng, double sec, double perSec) { var y = new double[N(sec)]; double p = perSec / SR; for (int i = 0; i < y.Length; i++) if (rng.U() < p) y[i] = rng.Bi(); return y; }
    public static double[] DustF(Rng rng, double[] perSec) { var y = new double[perSec.Length]; for (int i = 0; i < y.Length; i++) if (rng.U() < perSec[i] / SR) y[i] = rng.Bi(); return y; }
    static double[] Level(double[] y, double rms) { double r = RmsOf(y); if (r > 1e-12) for (int i = 0; i < y.Length; i++) y[i] *= rms / r; return y; }

    // ---------------------------------------------------------------- filters
    public static double[] LP(double[] x, double hz, double q) { var f = new Svf(); f.Set(hz, q); var y = new double[x.Length]; for (int i = 0; i < y.Length; i++) { f.Tick(x[i]); y[i] = f.Low; } return y; }
    public static double[] HP(double[] x, double hz, double q) { var f = new Svf(); f.Set(hz, q); var y = new double[x.Length]; for (int i = 0; i < y.Length; i++) { f.Tick(x[i]); y[i] = f.High; } return y; }
    public static double[] BP(double[] x, double hz, double q) { var f = new Svf(); f.Set(hz, q); var y = new double[x.Length]; for (int i = 0; i < y.Length; i++) { f.Tick(x[i]); y[i] = f.Band; } return y; }
    public static double[] Notch(double[] x, double hz, double q) { var f = new Svf(); f.Set(hz, q); var y = new double[x.Length]; for (int i = 0; i < y.Length; i++) { f.Tick(x[i]); y[i] = f.Low + f.High; } return y; }
    public static double[] LPSweep(double[] x, double[] hz, double q) { var f = new Svf(); var y = new double[x.Length]; for (int i = 0; i < y.Length; i++) { if ((i & 7) == 0) f.Set(At(hz, i), q); f.Tick(x[i]); y[i] = f.Low; } return y; }
    public static double[] HPSweep(double[] x, double[] hz, double q) { var f = new Svf(); var y = new double[x.Length]; for (int i = 0; i < y.Length; i++) { if ((i & 7) == 0) f.Set(At(hz, i), q); f.Tick(x[i]); y[i] = f.High; } return y; }
    public static double[] BPSweep(double[] x, double[] hz, double q) { var f = new Svf(); var y = new double[x.Length]; for (int i = 0; i < y.Length; i++) { if ((i & 7) == 0) f.Set(At(hz, i), q); f.Tick(x[i]); y[i] = f.Band; } return y; }
    // Bell EQ: boost (+dB) or cut (-dB) around hz.
    public static double[] PeakEq(double[] x, double hz, double q, double gainDb) { var f = new Svf(); f.Set(hz, q); double a = Db(gainDb) - 1; var y = new double[x.Length]; for (int i = 0; i < y.Length; i++) { f.Tick(x[i]); y[i] = x[i] + a * f.Band; } return y; }
    public static double[] LP1(double[] x, double hz) { double a = Math.Exp(-TAU * hz / SR), s = 0; var y = new double[x.Length]; for (int i = 0; i < y.Length; i++) { s = (1 - a) * x[i] + a * s; y[i] = s; } return y; }
    public static double[] HP1(double[] x, double hz) { var l = LP1(x, hz); var y = new double[x.Length]; for (int i = 0; i < y.Length; i++) y[i] = x[i] - l[i]; return y; }
    public static double[] DcBlock(double[] x) { var y = new double[x.Length]; double px = 0, py = 0, r = 1 - TAU * 18.0 / SR; for (int i = 0; i < y.Length; i++) { py = x[i] - px + r * py; px = x[i]; y[i] = py; } return y; }
    // Parallel band-pass bank: fixed formants / body resonances. f, q and gain arrays must be the same length.
    public static double[] Bank(double[] x, double[] f, double[] q, double[] gain)
    {
        var y = new double[x.Length];
        for (int k = 0; k < f.Length; k++) { var s = new Svf(); s.Set(f[k], q[k]); double g = gain[k]; for (int i = 0; i < y.Length; i++) { s.Tick(x[i]); y[i] += s.Band * g; } }
        return y;
    }
    // Feedback comb (metallic / tube resonance) and all-pass (diffusion).
    public static double[] Comb(double[] x, double delaySec, double feedback, double damp)
    {
        int d = Math.Max(1, (int)(delaySec * SR)); var buf = new double[d]; var y = new double[x.Length]; int p = 0; double lp = 0;
        for (int i = 0; i < y.Length; i++) { double o = buf[p]; lp = o * (1 - damp) + lp * damp; buf[p] = x[i] + lp * feedback; p++; if (p >= d) p = 0; y[i] = x[i] + o; }
        return y;
    }
    public static double[] Allpass(double[] x, double delaySec, double g)
    {
        int d = Math.Max(1, (int)(delaySec * SR)); var buf = new double[d]; var y = new double[x.Length]; int p = 0;
        for (int i = 0; i < y.Length; i++) { double b = buf[p], v = x[i] + b * g; buf[p] = v; y[i] = b - v * g; p++; if (p >= d) p = 0; }
        return y;
    }

    // ---------------------------------------------------------------- effects
    public static double[] Tremolo(double[] x, double hz, double depth) { var y = new double[x.Length]; for (int i = 0; i < y.Length; i++) y[i] = x[i] * (1 - depth * (0.5 + 0.5 * Math.Sin(TAU * hz * i / SR))); return y; }
    public static double[] RingMod(double[] x, double hz, double mix) { var y = new double[x.Length]; for (int i = 0; i < y.Length; i++) y[i] = x[i] * (1 - mix + mix * Math.Sin(TAU * hz * i / SR)); return y; }
    // tanh saturation: unity peak for a full-scale input, never above 1/tanh(drive). drive 1 = gentle, 4 = snarling.
    public static double[] Distort(double[] x, double drive) { var y = new double[x.Length]; double k = 1 / Math.Tanh(drive); for (int i = 0; i < y.Length; i++) y[i] = Math.Tanh(x[i] * drive) * k; return y; }
    public static double[] Fold(double[] x, double drive) { var y = new double[x.Length]; for (int i = 0; i < y.Length; i++) y[i] = Math.Sin(x[i] * drive * Math.PI * 0.5); return y; }
    public static double[] Crush(double[] x, int bits, int hold) { var y = new double[x.Length]; double q = Math.Pow(2, bits - 1), h = 0; for (int i = 0; i < y.Length; i++) { if (hold <= 1 || i % hold == 0) h = Math.Round(x[i] * q) / q; y[i] = h; } return y; }
    public static double[] Echo(double[] x, double delaySec, double feedback, double mix, double dampHz)
    {
        int d = Math.Max(1, (int)(delaySec * SR)); int tail = (int)(d * Math.Min(12, Math.Log(0.01) / Math.Log(Math.Max(0.05, Math.Min(0.95, feedback)))));
        var buf = new double[d]; var y = new double[x.Length + tail]; int p = 0; double lp = 0, a = Math.Exp(-TAU * dampHz / SR);
        for (int i = 0; i < y.Length; i++) { double inp = i < x.Length ? x[i] : 0, o = buf[p]; lp = o * (1 - a) + lp * a; buf[p] = inp + lp * feedback; p++; if (p >= d) p = 0; y[i] = inp + o * mix; }
        return y;
    }
    static double Cubic(double[] x, double pos)
    {
        int i = (int)pos; double u = pos - i; int n = x.Length;
        double p0 = x[i < n ? i : n - 1], p1 = x[i + 1 < n ? i + 1 : n - 1], p2 = x[i + 2 < n ? i + 2 : n - 1], pm = x[i > 0 ? i - 1 : 0];
        return 0.5 * (2 * p0 + (-pm + p1) * u + (2 * pm - 5 * p0 + 4 * p1 - p2) * u * u + (-pm + 3 * p0 - 3 * p1 + p2) * u * u * u);
    }
    // Varispeed: ratio 2 = an octave up and half as long. ResampleF takes a ratio curve (pitch glides on anything).
    public static double[] Resample(double[] x, double ratio) { int n = Math.Max(1, (int)(x.Length / ratio)); var y = new double[n]; for (int i = 0; i < n; i++) y[i] = Cubic(x, i * ratio); return y; }
    public static double[] ResampleF(double[] x, double[] ratio) { var y = new List<double>(x.Length); double pos = 0; int i = 0; while (pos < x.Length - 1) { y.Add(Cubic(x, pos)); pos += At(ratio, i++); } return y.ToArray(); }
    public static double[] Chorus(double[] x, double rateHz, double depthMs, double mix)
    {
        var y = new double[x.Length]; double baseD = (depthMs + 6) * 0.001 * SR, dep = depthMs * 0.001 * SR;
        for (int i = 0; i < y.Length; i++) { double p = i - baseD - dep * Math.Sin(TAU * rateHz * i / SR); y[i] = x[i] * (1 - mix * 0.5) + (p > 0 ? Cubic(x, p) : 0) * mix; }
        return y;
    }

    // ---------------------------------------------------------------- reverbs
    // Schroeder (4 combs + 2 all-passes), the reverb the leviathan's calls use. decay 0.7..0.9, damp 0.3..0.6.
    public static double[] Reverb(double[] dry, double wet, double decay, double damp)
    {
        int[] combs = { 1557, 1617, 1491, 1422 }; int[] alls = { 225, 556 };
        double scale = SR / 44100.0; int tail = (int)(SR * 3.5);
        var o = new double[dry.Length + tail];
        var bufs = new double[4][]; var idx = new int[4]; var lp = new double[4];
        for (int c = 0; c < 4; c++) bufs[c] = new double[(int)(combs[c] * scale * 2.2)];
        var abufs = new double[2][]; var aidx = new int[2];
        for (int a = 0; a < 2; a++) abufs[a] = new double[(int)(alls[a] * scale * 2.2)];
        for (int i = 0; i < o.Length; i++)
        {
            double x = i < dry.Length ? dry[i] : 0, s = 0;
            for (int c = 0; c < 4; c++) { double y = bufs[c][idx[c]]; lp[c] = y * (1 - damp) + lp[c] * damp; bufs[c][idx[c]] = x + lp[c] * decay; idx[c] = (idx[c] + 1) % bufs[c].Length; s += y; }
            s *= 0.25;
            for (int a = 0; a < 2; a++) { double b = abufs[a][aidx[a]], y = -s + b; abufs[a][aidx[a]] = s + b * 0.5; aidx[a] = (aidx[a] + 1) % abufs[a].Length; s = y; }
            o[i] = x * (1 - wet) + s * wet * 2.2;
        }
        return o;
    }
    // 8-line feedback delay network: t60 = seconds to decay 60 dB, dampHz = how quickly highs die in the tail,
    // size scales the room (0.3 = a tank, 1 = a hall, 2+ = open water). Returns dry length + tail.
    public static double[] ReverbFdn(double[] x, double wet, double t60, double dampHz, double preDelaySec, double size)
    {
        return FdnCore(x, wet, t60, dampHz, preDelaySec, size, false)[0];
    }
    public static double[][] ReverbFdnStereo(double[] x, double wet, double t60, double dampHz, double preDelaySec, double size)
    {
        return FdnCore(x, wet, t60, dampHz, preDelaySec, size, true);
    }
    static double[][] FdnCore(double[] x, double wet, double t60, double dampHz, double preDelaySec, double size, bool stereo)
    {
        double[] ms = { 29.7, 37.1, 41.1, 43.7, 53.3, 59.9, 67.7, 73.1 };
        const int L = 8; int tail = N(Math.Min(t60 * 1.15, 8.0)), n = x.Length + tail, pre = (int)(preDelaySec * SR);
        var buf = new double[L][]; var idx = new int[L]; var g = new double[L]; var lp = new double[L]; var outs = new double[L];
        for (int k = 0; k < L; k++) { int len = Math.Max(8, (int)(ms[k] * 0.001 * SR * size)) | 1; buf[k] = new double[len]; g[k] = Math.Pow(10, -3.0 * len / (t60 * SR)); }
        double a = Math.Exp(-TAU * dampHz / SR);
        int d1 = Math.Max(2, (int)(0.0051 * SR)), d2 = Math.Max(2, (int)(0.0127 * SR)); var ab1 = new double[d1]; var ab2 = new double[d2]; int p1 = 0, p2 = 0;
        var ol = new double[n]; var or = stereo ? new double[n] : null;
        for (int i = 0; i < n; i++)
        {
            int j = i - pre; double inp = j >= 0 && j < x.Length ? x[j] : 0;
            double b = ab1[p1], v = inp + b * 0.6; ab1[p1] = v; inp = b - v * 0.6; p1++; if (p1 >= d1) p1 = 0;
            b = ab2[p2]; v = inp + b * 0.6; ab2[p2] = v; inp = b - v * 0.6; p2++; if (p2 >= d2) p2 = 0;
            double sum = 0; for (int k = 0; k < L; k++) { outs[k] = buf[k][idx[k]]; sum += outs[k]; }
            double hs = sum * (2.0 / L), wl = 0, wr = 0;
            for (int k = 0; k < L; k++)
            {
                double fb = outs[k] - hs; lp[k] = fb * (1 - a) + lp[k] * a;
                buf[k][idx[k]] = inp + lp[k] * g[k]; idx[k]++; if (idx[k] >= buf[k].Length) idx[k] = 0;
                double sgn = (k & 2) == 0 ? 1 : -1;
                if (stereo) { if ((k & 1) == 0) wl += outs[k] * sgn; else wr += outs[k] * sgn; } else wl += outs[k] * sgn;
            }
            double dry = i < x.Length ? x[i] : 0, wg = wet * (stereo ? 0.5 : 0.35);
            ol[i] = dry * (1 - wet) + wl * wg; if (stereo) or[i] = dry * (1 - wet) + wr * wg;
        }
        return stereo ? new[] { ol, or } : new[] { ol };
    }
    // Heard through water: highs absorbed, a boxy low-mid bump, a slow pitch shimmer and a long dark tail.
    // depth 0 = just under the surface, 1 = the abyss.
    public static double[] Underwater(double[] x, double depth, double wet)
    {
        if (depth < 0) depth = 0; if (depth > 1) depth = 1;
        var y = LP(x, 3200 + (650 - 3200) * depth, 0.8);
        y = LP1(y, 5200 + (1400 - 5200) * depth);
        y = PeakEq(y, 380, 1.2, 4 + 3 * depth);
        var r = new double[y.Length]; for (int i = 0; i < r.Length; i++) { double t = i / (double)SR; r[i] = 1 + 0.0035 * Math.Sin(TAU * 0.6 * t) + 0.0015 * Math.Sin(TAU * 1.9 * t); }
        y = ResampleF(y, r);
        return ReverbFdn(y, wet, 2.2 + 3.3 * depth, 2500 + (900 - 2500) * depth, 0.02, 1.6 + depth);
    }
    // Named spaces: underwater | shallows | abyss | vault (a flooded metal holding cell) | cavern | hull |
    // fog (close, dulled, short tail) | open (open water at night: nothing dulled, one faint slap off the surface) | dry
    public static double[] Space(double[] x, string preset)
    {
        switch ((preset ?? "dry").ToLowerInvariant())
        {
            case "open": return ReverbFdn(x, 0.1, 0.9, 7000, 0.02, 2.0);
            case "underwater": return Underwater(x, 0.5, 0.45);
            case "shallows": return Underwater(x, 0.12, 0.3);
            case "abyss": return Underwater(x, 1.0, 0.6);
            case "vault": { var y = ReverbFdn(x, 0.32, 1.2, 5200, 0.004, 0.42); return Mix(y, Mul(Comb(LP(x, 3800, 0.7), 0.0113, 0.72, 0.35), 0.12)); }
            case "cavern": return ReverbFdn(x, 0.4, 3.8, 3000, 0.03, 2.2);
            case "hull": { var y = PeakEq(PeakEq(x, 240, 2.0, 5), 520, 2.5, 4); return ReverbFdn(y, 0.35, 0.7, 1800, 0.002, 0.3); }
            case "fog": return ReverbFdn(LP(x, 6000, 0.7), 0.22, 1.4, 2200, 0.015, 1.3);
            case "dry": return (double[])x.Clone();
            default: throw new ArgumentException("unknown space '" + preset + "' (underwater, shallows, abyss, vault, cavern, hull, fog, open, dry)");
        }
    }

    // ---------------------------------------------------------------- stereo helpers (double[2][] = left, right)
    public static double[][] Pan(double[] x, double pan) { double a = (pan + 1) * Math.PI / 4; return new[] { Mul(x, Math.Cos(a)), Mul(x, Math.Sin(a)) }; }
    // Mono -> wide stereo by decorrelating the two sides (for onCamera ambiences; positional sounds should stay mono).
    public static double[][] Widen(Rng rng, double[] x, double amount)
    {
        var l = Allpass(Allpass(x, rng.Range(0.0031, 0.0047), 0.5), rng.Range(0.0073, 0.0101), 0.45);
        var r = Allpass(Allpass(x, rng.Range(0.0037, 0.0053), 0.5), rng.Range(0.0083, 0.0113), 0.45);
        var yl = new double[x.Length]; var yr = new double[x.Length];
        for (int i = 0; i < x.Length; i++) { yl[i] = x[i] * (1 - amount) + l[i] * amount; yr[i] = x[i] * (1 - amount) + r[i] * amount; }
        return new[] { yl, yr };
    }

    // ---------------------------------------------------------------- loops and mastering
    // Seamless loop from a continuous texture: the last xfadeSec is cross-faded into the start (result is shorter).
    public static double[] Loopify(double[] x, double xfadeSec)
    {
        int xf = Math.Min(x.Length / 2, Math.Max(8, (int)(xfadeSec * SR))), n = x.Length - xf; var y = new double[n];
        Array.Copy(x, y, n);
        for (int i = 0; i < xf; i++) { double u = i / (double)xf; y[i] = x[i] * Math.Sqrt(u) + x[n + i] * Math.Sqrt(1 - u); }
        return y;
    }
    // Seamless loop from the steady MIDDLE of a texture: skip skipSec (the reverb has not filled up yet), keep
    // loopSec, cross-fade over xfadeSec. Render the texture at least skipSec + loopSec + xfadeSec long BEFORE the
    // reverb; the reverb's tail is simply cut off. LoopOf(Underwater(Gurgle(rng, 10, 1), 0.3, 0.3), 1, 7.5, 1)
    public static double[] LoopOf(double[] x, double skipSec, double loopSec, double xfadeSec)
    {
        if (Sec(x) < skipSec + loopSec + xfadeSec - 0.001) throw new ArgumentException("LoopOf needs at least skip + loop + xfade seconds of sound");
        return Loopify(Cut(x, skipSec, loopSec + xfadeSec), xfadeSec);
    }
    // Seamless loop from EVENTS (bites, steps, reverb tails): whatever runs past loopSec is folded back onto the start.
    public static double[] WrapTail(double[] x, double loopSec) { int n = N(loopSec); var y = new double[n]; for (int i = 0; i < x.Length; i++) y[i % n] += x[i]; return y; }
    // Cut leading/trailing sound below thresholdDb (relative to the peak), keeping keepSec of margin.
    public static double[] Trim(double[] x, double thresholdDb, double keepSec)
    {
        double th = PeakOf(x) * Db(thresholdDb); int a = 0, b = x.Length - 1, keep = (int)(keepSec * SR);
        while (a < b && Math.Abs(x[a]) < th) a++; while (b > a && Math.Abs(x[b]) < th) b--;
        a = Math.Max(0, a - keep); b = Math.Min(x.Length - 1, b + keep);
        var y = new double[b - a + 1]; Array.Copy(x, a, y, 0, y.Length); return y;
    }
    // Soft limiter: transparent below knee, squashes smoothly to +-ceil above it.
    public static double[] Limit(double[] x, double ceil)
    {
        double knee = ceil * 0.7, span = ceil - knee; var y = new double[x.Length];
        for (int i = 0; i < y.Length; i++) { double a = Math.Abs(x[i]); y[i] = a <= knee ? x[i] : Math.Sign(x[i]) * (knee + span * Math.Tanh((a - knee) / span)); }
        return y;
    }
    // Removes what nobody can hear but every limiter has to carry: DC and everything below about 20 Hz.
    public static double[] Subsonic(double[] x) { return HP(DcBlock(x), 20, 0.707); }
    // If a sound starts with its attack on the very first samples, give it 2 ms of silence in front, so that the
    // fade-in which keeps files from clicking never eats the attack of a snap or a bite.
    public static double[] Lead(double[] x)
    {
        int w = Math.Max(1, SR / 500); double head = 0; for (int i = 0; i < w && i < x.Length; i++) head = Math.Max(head, Math.Abs(x[i]));
        return head > PeakOf(x) * 0.003 ? Pad(x, 0.002, 0) : x;
    }
    // One-shot master: subsonics removed, silence trimmed, peak normalised, short fades so the file never clicks.
    public static double[] Master(double[] x, double peak)
    {
        var y = Lead(Trim(Subsonic(x), -58, 0.012));
        y = Normalize(y, peak);
        return Fade(y, 0.001, Math.Min(0.06, Sec(y) * 0.2));
    }
    // Loop master: subsonics removed (the filter is run twice round the loop so the seam stays clean), level set by RMS.
    public static double[] MasterLoop(double[] x, double rmsDb, double peakCeil)
    {
        var two = Subsonic(Repeat(x, 2)); var y = new double[x.Length]; Array.Copy(two, x.Length, y, 0, x.Length);
        double r = RmsOf(y); if (r > 1e-12) y = Mul(y, Db(rmsDb) / r);
        return Limit(y, peakCeil);
    }
    // Stereo one-shot master: both sides share ONE trim and ONE gain, so the stereo image survives.
    // rmsDb = NaN: normalise the louder side to peak; otherwise set the combined RMS and soft-limit at 0.93.
    public static double[][] MasterStereo(double[] left, double[] right, double peak, double rmsDb)
    {
        int n = Math.Max(left.Length, right.Length); var a = Subsonic(Pad(left, 0, (n - left.Length + 0.5) / SR)); var b = Subsonic(Pad(right, 0, (n - right.Length + 0.5) / SR));
        n = Math.Min(a.Length, b.Length);
        double pk = Math.Max(PeakOf(a), PeakOf(b)), th = pk * Db(-58); int i0 = 0, i1 = n - 1, keep = (int)(0.012 * SR);
        while (i0 < i1 && Math.Abs(a[i0]) < th && Math.Abs(b[i0]) < th) i0++;
        while (i1 > i0 && Math.Abs(a[i1]) < th && Math.Abs(b[i1]) < th) i1--;
        i0 = Math.Max(0, i0 - keep); i1 = Math.Min(n - 1, i1 + keep);
        int w = Math.Max(1, SR / 500), m = i1 - i0 + 1; double head = 0; for (int i = i0; i < i0 + w && i <= i1; i++) head = Math.Max(head, Math.Max(Math.Abs(a[i]), Math.Abs(b[i])));
        int lead = head > pk * 0.003 ? (int)(0.002 * SR) : 0;
        var l = new double[m + lead]; var r = new double[m + lead]; Array.Copy(a, i0, l, lead, m); Array.Copy(b, i0, r, lead, m);
        bool byRms = !double.IsNaN(rmsDb); double rl = RmsOf(l), rr = RmsOf(r), rms = Math.Sqrt((rl * rl + rr * rr) / 2);
        double g = byRms ? Db(rmsDb) / Math.Max(rms, 1e-12) : peak / Math.Max(pk, 1e-12);
        l = Mul(l, g); r = Mul(r, g); if (byRms) { l = Limit(l, 0.93); r = Limit(r, 0.93); }
        double tail = Math.Min(0.06, Sec(l) * 0.2);
        return new[] { Fade(l, 0.001, tail), Fade(r, 0.001, tail) };
    }
    public static double[] MasterRms(double[] x, double rmsDb, double peakCeil)
    {
        var y = Lead(Trim(Subsonic(x), -58, 0.012)); double r = RmsOf(y); if (r > 1e-12) y = Mul(y, Db(rmsDb) / r);
        y = Limit(y, peakCeil);
        return Fade(y, 0.001, Math.Min(0.06, Sec(y) * 0.2));
    }
}

// ------------------------------------------------------------------------------------------------ voice-like sounds
// A formant track: four resonances in Hz per sample plus the level of the upper formants (nasals damp them).
public sealed class FTrack
{
    public double[][] F = new double[4][];
    public double[] Hi;
    public double Scale = 1;
    public int Length { get { return Hi.Length; } }
}

public static class Vox
{
    // Vowels: a e i o u, @ = schwa "uh", A = "ae" as in cat, r = "er", y = "ue", m = closed-mouth nasal hum, w = tight "oo".
    static double[] V(char c)
    {
        switch (c)
        {
            case 'a': return new[] { 730.0, 1090, 2440, 3300, 1.0 };
            case 'e': return new[] { 530.0, 1840, 2480, 3400, 1.0 };
            case 'i': return new[] { 270.0, 2290, 3010, 3500, 1.0 };
            case 'o': return new[] { 570.0, 840, 2410, 3300, 1.0 };
            case 'u': return new[] { 300.0, 870, 2240, 3200, 0.8 };
            case '@': return new[] { 500.0, 1500, 2500, 3400, 1.0 };
            case 'A': return new[] { 660.0, 1720, 2410, 3300, 1.0 };
            case 'r': return new[] { 490.0, 1350, 1690, 3200, 0.9 };
            case 'y': return new[] { 250.0, 1750, 2150, 3200, 0.9 };
            case 'm': return new[] { 250.0, 1000, 2200, 3000, 0.16 };
            case 'w': return new[] { 290.0, 610, 2150, 3100, 0.5 };
            default: throw new ArgumentException("unknown vowel '" + c + "' (a e i o u @ A r y m w)");
        }
    }
    public const string Vowels = "aeiou@Arymw";

    // Vowel morph: the string is a path of vowels spread evenly over sec, e.g. Track(3, "uoa", 0.8).
    // scale shifts every formant: 0.6 = an enormous throat, 1 = adult human, 1.25 = a child.
    public static FTrack Track(double sec, string vowels, double scale)
    {
        int k = vowels.Length; var t = new double[k];
        for (int j = 0; j < k; j++) t[j] = k == 1 ? 0 : sec * j / (k - 1);
        return TrackAt(sec, vowels, t, scale);
    }
    // Same, with explicit times (seconds) for each vowel target.
    public static FTrack TrackAt(double sec, string vowels, double[] timesSec, double scale)
    {
        int n = Snd.N(sec), k = vowels.Length; var tr = new FTrack(); tr.Scale = scale;
        for (int f = 0; f < 4; f++) tr.F[f] = new double[n]; tr.Hi = new double[n];
        var tg = new double[k][]; for (int j = 0; j < k; j++) tg[j] = V(vowels[j]);
        int seg = 0;
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)Snd.SR;
            while (seg < k - 2 && t > timesSec[seg + 1]) seg++;
            double u = 0; int b = Math.Min(seg + 1, k - 1);
            if (k > 1) { double t0 = timesSec[seg], t1 = timesSec[b]; u = t1 > t0 ? Snd.Smooth((t - t0) / (t1 - t0)) : 1; }
            for (int f = 0; f < 4; f++) tr.F[f][i] = (tg[seg][f] + (tg[b][f] - tg[seg][f]) * u) * scale;
            tr.Hi[i] = tg[seg][4] + (tg[b][4] - tg[seg][4]) * u;
        }
        return tr;
    }

    // Glottal pulse source (Rosenberg pulse, differentiated): f0 curve in Hz;
    //   oq = open quotient 0.4 (pressed, harsh) .. 0.8 (breathy, soft); jitter/shimmer = per-cycle pitch/level noise
    //   (0.01 / 0.05 natural, 0.04 / 0.3 sick); sub = 0..1 weakens every other pulse (growl, scream roughness,
    //   an octave-below undertone); breath = aspiration noise mixed in.
    public static double[] GlottalF(Rng rng, double[] f0, double oq, double jitter, double shimmer, double[] sub, double[] breath)
    {
        int n = f0.Length; var y = new double[n]; double ph = 0, cycJ = 1, cycA = 1, prev = 0; int cyc = 0;
        if (oq < 0.3) oq = 0.3; if (oq > 0.95) oq = 0.95; double tp = oq * 0.62;
        var asp = new Svf(); asp.Set(1800, 0.7);
        for (int i = 0; i < n; i++)
        {
            double f = Math.Max(15, f0[i] * cycJ); ph += f / Snd.SR;
            if (ph >= 1)
            {
                ph -= 1; cyc++;
                cycJ = 1 + jitter * Math.Max(-2.5, Math.Min(2.5, rng.Gauss()));
                double s = sub == null ? 0 : sub[i < sub.Length ? i : sub.Length - 1];
                cycA = (1 + shimmer * rng.Bi()) * ((cyc & 1) == 1 ? 1 - s : 1);
            }
            double g = ph < tp ? 0.5 * (1 - Math.Cos(Math.PI * ph / tp)) : ph < oq ? Math.Cos(0.5 * Math.PI * (ph - tp) / (oq - tp)) : 0;
            g *= cycA;
            double d = (g - prev) * (Snd.SR / f) * 0.15; prev = g;
            double br = breath == null ? 0 : breath[i < breath.Length ? i : breath.Length - 1];
            asp.Tick(rng.Bi());
            y[i] = d + asp.High * br * (0.25 + 0.75 * g);
        }
        return y;
    }
    public static double[] Glottal(Rng rng, double[] f0, double oq, double jitter, double shimmer, double sub, double breath)
    {
        return GlottalF(rng, f0, oq, jitter, shimmer, new[] { sub }, new[] { breath });
    }
    // Formant filter: run any source (glottal pulses, noise for whispers, a saw, a recording of chewing...) through
    // the moving vowel track.
    public static double[] Shape(double[] src, FTrack tr)
    {
        int n = src.Length; var y = new double[n]; var f = new Svf[4]; for (int k = 0; k < 4; k++) f[k] = new Svf();
        double[] bw = { 70, 95, 140, 200 }, gain = { 1.0, 0.6, 0.3, 0.14 };
        for (int i = 0; i < n; i++)
        {
            int j = i < tr.Length ? i : tr.Length - 1;
            if ((i & 15) == 0) for (int k = 0; k < 4; k++) { double hz = tr.F[k][j]; f[k].Set(hz, hz / (bw[k] * Math.Max(0.6, tr.Scale))); }
            double s = 0, hi = tr.Hi[j];
            for (int k = 0; k < 4; k++) { f[k].Tick(src[i]); s += f[k].Band * gain[k] * (k == 0 ? 1 : hi); }
            y[i] = s + 0.04 * src[i];
        }
        return y;
    }
    // One sung/held tone: glottal source through a vowel path. rough 0..1 adds the growl undertone.
    public static double[] Sing(Rng rng, double[] f0, string vowels, double scale, double breath, double rough)
    {
        double sec = f0.Length / (double)Snd.SR;
        return Shape(Glottal(rng, f0, 0.6, 0.012, 0.08, rough, breath), Track(sec, vowels, scale));
    }

    // Wordless speech. Each syllable is a vowel path, optionally led by a consonant-like onset:
    //   t / k = a stop burst, s = a hiss, h = a breath; "mia" = nasal -> ee -> ah ("nyah"), "ou" = "oh".
    // semis = pitch of each syllable in semitones above f0, durs = seconds, gap = silence between syllables,
    // porta = seconds the pitch takes to slide to each new note, rough = growl undertone 0..1.
    public static double[] Utter(Rng rng, double f0, double[] semis, double[] durs, string[] syl, double gap, double scale, double breath, double rough, double porta)
    {
        int k = syl.Length; if (semis.Length != k || durs.Length != k) throw new ArgumentException("semis, durs and syl must have the same length");
        var start = new double[k]; double total = 0.03;
        for (int j = 0; j < k; j++) { start[j] = total; total += durs[j] + (j < k - 1 ? gap : 0); }
        total += 0.08; int n = Snd.N(total), SR = Snd.SR;
        var semi = new double[n]; var envV = new double[n]; var envH = new double[n]; var stop = new double[n]; var sib = new double[n];
        var vt = new List<double>(); var vc = new List<char>();
        int cur = 0;
        for (int i = 0; i < n; i++) { double t = i / (double)SR; while (cur < k - 1 && t >= start[cur + 1] - gap) cur++; semi[i] = semis[cur]; }
        for (int j = 0; j < k; j++)
        {
            string v = syl[j]; char onset = '\0';
            if (v.Length > 1 && "tksh".IndexOf(v[0]) >= 0) { onset = v[0]; v = v.Substring(1); }
            int a = (int)(start[j] * SR), b = Math.Min(n, (int)((start[j] + durs[j]) * SR));
            int att = (int)(0.022 * SR), rel = Math.Max(8, (int)(Math.Min(0.07, durs[j] * 0.35) * SR));
            for (int i = a; i < b; i++) envV[i] = Snd.Smooth((i - a) / (double)att) * Snd.Smooth((b - i) / (double)rel);
            if (onset == 't' || onset == 'k') { int m = (int)(0.014 * SR); for (int i = Math.Max(0, a - m); i < a; i++) stop[i] = onset == 't' ? 1.0 : 0.6; }
            if (onset == 's') { int m = (int)(0.09 * SR); for (int i = Math.Max(0, a - m); i < a; i++) sib[i] = Math.Sin(Math.PI * (i - (a - m)) / (double)m); }
            if (onset == 'h') { int m0 = (int)(0.03 * SR), m1 = (int)(0.06 * SR); for (int i = Math.Max(0, a - m0); i < Math.Min(n, a + m1); i++) envH[i] = Math.Sin(Math.PI * (i - (a - m0)) / (double)(m0 + m1)); }
            int mm = v.Length;
            for (int q = 0; q < mm; q++) { vt.Add(start[j] + (mm == 1 ? 0 : durs[j] * 0.45 * q / (mm - 1))); vc.Add(v[q]); }
            vt.Add(start[j] + durs[j]); vc.Add(v[mm - 1]);
        }
        // Pitch: slide between notes, a little scoop into the first, a falling "declination", a nervous wobble.
        double sm = semis[0] - 1.5, coef = Math.Exp(-1.0 / (Math.Max(porta, 0.005) * SR));
        var f = new double[n];
        for (int i = 0; i < n; i++) { sm = semi[i] + (sm - semi[i]) * coef; f[i] = f0 * Math.Pow(2, (sm - 0.8 * i / n) / 12.0); }
        f = Snd.Drift(rng, f, 6, 0.012);
        var src = GlottalF(rng, f, 0.58, 0.012, 0.08, new[] { rough }, new[] { breath });
        var noise = Snd.HP(Snd.White(rng, total), 900, 0.7);
        for (int i = 0; i < n; i++) src[i] = src[i] * envV[i] + noise[i] * envH[i] * 0.5;
        var tr = TrackAt(total, new string(vc.ToArray()), vt.ToArray(), scale);
        var y = Shape(src, tr);
        var st = Snd.BP(Snd.White(rng, total), 2600 * scale, 1.2); var ss = Snd.HP(Snd.White(rng, total), 4200 * scale, 0.9);
        double pk = Math.Max(1e-9, Snd.PeakOf(y));
        for (int i = 0; i < n; i++) y[i] = y[i] / pk + st[i] * stop[i] * 0.5 + ss[i] * sib[i] * 0.22;
        return y;
    }

    // Laughter-like chuckle: count "ha" pulses at rate per second, falling in pitch and level. f0 70 = something
    // huge amused, 150 = a man, 320 = a child. rough adds the undertone that makes it not-a-person.
    public static double[] Chuckle(Rng rng, double f0, double scale, int count, double rate, double rough)
    {
        double per = 1.0 / rate, sec = count * per + 0.25; int n = Snd.N(sec), SR = Snd.SR;
        var f = new double[n]; var envV = new double[n]; var envH = new double[n];
        double pitch = 2.5;
        for (int c = 0; c < count; c++)
        {
            double t0 = 0.03 + c * per * rng.Vary(1, 0.08), len = per * (c == count - 1 ? 0.95 : 0.55), amp = Math.Pow(0.86, c) * rng.Vary(1, 0.12);
            int a = (int)(t0 * SR), b = Math.Min(n, (int)((t0 + len) * SR)), h0 = Math.Max(0, a - (int)(0.035 * SR));
            for (int i = h0; i < Math.Min(n, a + (int)(0.02 * SR)); i++) envH[i] = Math.Max(envH[i], amp * Math.Sin(Math.PI * (i - h0) / (double)(a + (int)(0.02 * SR) - h0)));
            for (int i = a; i < b; i++) envV[i] = amp * Snd.Smooth((i - a) / (0.012 * SR)) * Snd.Smooth((b - i) / (len * 0.6 * SR));
            for (int i = h0; i < n; i++) f[i] = f0 * Math.Pow(2, (pitch - 2.0 * (i - a) / (double)Math.Max(1, b - a) * (c == count - 1 ? 1.5 : 0.4)) / 12.0);
            pitch -= rng.Range(0.5, 1.4);
        }
        for (int i = 0; i < n && f[i] == 0; i++) f[i] = f0 * Math.Pow(2, 2.5 / 12.0);
        var src = GlottalF(rng, f, 0.62, 0.02, 0.12, new[] { rough }, new[] { 0.3 });
        var noise = Snd.HP(Snd.White(rng, sec), 700, 0.7);
        for (int i = 0; i < n; i++) src[i] = src[i] * envV[i] + noise[i] * envH[i] * 0.6;
        return Snd.Norm(Shape(src, Track(sec, rng.Chance(0.5) ? "a@a@" : "A@A", scale)));
    }

    // A long moan: rises a little, sags, ends rougher than it began. f0 60 + scale 0.6 = a drowned giant.
    public static double[] Moan(Rng rng, double sec, double f0, double scale)
    {
        var f = Snd.Curve(sec, 0, f0 * 0.92, 0.25, f0 * rng.Range(1.1, 1.22), 0.6, f0 * 0.98, 1, f0 * rng.Range(0.66, 0.78));
        f = Snd.Drift(rng, Snd.Vibrato(f, rng.Range(4.2, 5.2), 0.02, sec * 0.3), 3, 0.012);
        var sub = Snd.Curve(sec, 0, 0, 0.55, 0.05, 1, rng.Range(0.3, 0.6));
        var src = GlottalF(rng, f, 0.68, 0.015, 0.1, sub, new[] { 0.28 });
        string[] paths = { "uoau", "oauw", "woa@u", "mou" };
        var y = Shape(src, Track(sec, paths[rng.Int(0, paths.Length)], scale));
        return Snd.Mul(Snd.Norm(y), Snd.Swell(sec, Math.Min(0.6, sec * 0.25), Math.Min(1.2, sec * 0.4)));
    }
    // A growl / snarl: low, fluttering, every other pulse weakened, saturated.
    public static double[] Growl(Rng rng, double sec, double f0, double scale)
    {
        var f = Snd.Drift(rng, Snd.Curve(sec, 0, f0 * 0.9, 0.3, f0 * 1.12, 1, f0 * 0.8), 9, 0.05);
        var sub = Snd.Wander(rng, sec, 3, 0.35, 0.8);
        var src = GlottalF(rng, f, 0.52, 0.035, 0.25, sub, new[] { 0.35 });
        var y = Snd.Norm(Shape(src, Track(sec, rng.Chance(0.5) ? "oao" : "@a@", scale)));
        y = Snd.Mul(y, Snd.Wander(rng, sec, rng.Range(20, 34), 0.45, 1.0));
        y = Snd.Add(y, Snd.Mul(Snd.LP(Snd.Pink(rng, sec), 900 * scale, 0.8), 0.5));
        y = Snd.Distort(Snd.Norm(y), 2.4);
        return Snd.Mul(y, Snd.Swell(sec, Math.Min(0.15, sec * 0.25), Math.Min(0.5, sec * 0.4)));
    }
    // Whispering that never resolves into words: noise through a hurried vowel path, in syllable-sized pulses, with
    // the odd sibilant. density = syllables per second (4 = murmuring, 7 = frantic).
    public static double[] Whisper(Rng rng, double sec, double scale, double density)
    {
        int n = Snd.N(sec), SR = Snd.SR; var env = new double[n]; var sib = new double[n];
        var vt = new List<double>(); var vc = new List<char>(); string set = "aeiou@Aryw"; double t = rng.Range(0, 0.15);
        while (t < sec - 0.12)
        {
            double len = rng.Range(0.07, 0.2) * 5 / Math.Max(1, density); int a = (int)(t * SR), b = Math.Min(n, (int)((t + len) * SR)); double amp = rng.Range(0.45, 1.0);
            for (int i = a; i < b; i++) env[i] = amp * Math.Pow(Math.Sin(Math.PI * (i - a) / (double)(b - a)), 0.7);
            vt.Add(t); vc.Add(set[rng.Int(0, set.Length)]);
            if (rng.Chance(0.22)) { int m = (int)(rng.Range(0.05, 0.11) * SR), s0 = Math.Max(0, a - m); for (int i = s0; i < a; i++) sib[i] = 0.8 * amp * Math.Sin(Math.PI * (i - s0) / (double)m); }
            t += len + rng.Exp(0.6 / Math.Max(1, density));
        }
        if (vt.Count < 2) { vt.Add(sec); vc.Add('@'); }
        var src = Snd.Mul(Snd.HP(Snd.White(rng, sec), 500, 0.7), env);
        var y = Snd.Norm(Shape(src, TrackAt(sec, new string(vc.ToArray()), vt.ToArray(), scale)));
        var s = Snd.Mul(Snd.BP(Snd.White(rng, sec), 5200 * Math.Min(1.2, scale), 1.5), sib);
        return Snd.HP(Snd.Add(y, Snd.Mul(s, 0.35)), 250, 0.7);
    }
    // One rasping breath (inhale = thinner and rising, exhale = fuller and falling): something right behind you.
    public static double[] Breath(Rng rng, double sec, double scale, bool inhale)
    {
        var src = Snd.Mul(Snd.Pink(rng, sec), Snd.Wander(rng, sec, 30, 0.6, 1.0));
        var y = Shape(Snd.HP(src, 300, 0.7), Track(sec, inhale ? "@ei" : "a@u", scale));
        return Snd.Mul(Snd.Norm(y), inhale ? Snd.Curve(sec, 0, 0, 0.7, 1, 1, 0) : Snd.Curve(sec, 0, 0, 0.2, 1, 1, 0));
    }

    // The taunt: an almost-human voice that says nothing. style 0 = sing-song mockery (the falling-third playground
    // chant), 1 = mimicry (a two-note "hello?" asked twice, the second time wrong), 2 = coaxing (a drawn-out rising
    // call that dissolves into a chuckle). A second voice an octave down shadows the first: that is what makes it
    // not a person. f0 around 110..220, scale 0.8..1.0.
    public static double[] Taunt(Rng rng, int style, double f0, double scale)
    {
        int seedA = rng.Int(1, 1 << 30), seedB = rng.Int(1, 1 << 30); double tempo = rng.Range(0.9, 1.15), rough = rng.Range(0.05, 0.2);
        Func<double[], double[]> T = d => { var r = new double[d.Length]; for (int i = 0; i < d.Length; i++) r[i] = d[i] * tempo; return r; };
        Func<int, double, double, double[]> line;
        double[] tail = null;
        switch (((style % 3) + 3) % 3)
        {
            case 0:
                line = (seed, ff, sc) => Utter(new Rng(seed), ff, new[] { 0.0, -3, 2, 0, -3 }, T(new[] { 0.30, 0.30, 0.16, 0.17, 0.48 }), new[] { "mia", "mia", "mA", "mA", "mia" }, 0.04 * tempo, sc, 0.12, rough, 0.03);
                break;
            case 1:
                line = (seed, ff, sc) =>
                {
                    var a = Utter(new Rng(seed), ff, new[] { 0.0, 5 }, T(new[] { 0.17, 0.42 }), new[] { "he", "ou" }, 0.02, sc, 0.15, rough * 0.5, 0.05);
                    var b = Utter(new Rng(seed + 7), ff * 0.84, new[] { 0.0, 3.5 }, T(new[] { 0.24, 0.7 }), new[] { "h@", "ouw" }, 0.03, sc * 0.9, 0.2, Math.Min(0.8, rough + 0.4), 0.09);
                    return Snd.Concat(a, Snd.Silence(0.36 * tempo), b);
                };
                break;
            default:
                line = (seed, ff, sc) => Utter(new Rng(seed), ff, new[] { 1.0, -2, 4 }, T(new[] { 0.22, 0.3, 0.9 }), new[] { "k@", "mi@", "hi@r" }, 0.05 * tempo, sc, 0.2, rough, 0.16);
                tail = Chuckle(rng.Fork(), f0 * 0.9, scale, rng.Int(3, 6), rng.Range(4.5, 5.6), 0.35);
                break;
        }
        var main = Snd.Norm(line(seedA, f0, scale));
        var shadow = Snd.Norm(line(seedA, f0 * 0.5 * rng.Range(0.985, 1.015), scale * 0.8));
        var y = Snd.Layer(main, Snd.LP(shadow, 1800, 0.7), 0.028, 0.42);
        // wet little clicks in the pauses, as of a mouth with too much in it
        var cl = new Mixer(); double dur = Snd.Sec(y); int clicks = rng.Int(2, 6);
        for (int c = 0; c < clicks; c++) cl.Add(Bug.Click(new Rng(seedB + c), rng.LogRange(900, 2600), rng.Range(1.5, 4)), rng.Range(0, dur), rng.Range(0.04, 0.1));
        y = Snd.Add(y, cl.Render());
        if (tail != null) y = Snd.Layer(y, tail, dur - 0.05, 0.7);
        return y;
    }
    // A child-like hum: closed-mouth, a wandering minor-pentatonic tune made up on the spot (never a real melody),
    // every note sagging a little flat and the last one sinking.
    public static double[] ChildHum(Rng rng, double f0, int notes)
    {
        double[] scaleSemi = { -5, -2, 0, 3, 5, 7, 10, 12 }, lens = { 0.42, 0.42, 0.62, 0.84 };
        var semis = new double[notes]; var durs = new double[notes]; int deg = 2; double sec = 0.1;
        for (int j = 0; j < notes; j++) { deg = Math.Max(0, Math.Min(scaleSemi.Length - 1, deg + rng.Int(-2, 3))); semis[j] = scaleSemi[deg]; durs[j] = lens[rng.Int(0, lens.Length)] * (j == notes - 1 ? 2.2 : 1); sec += durs[j]; }
        int breathAt = notes > 5 ? notes / 2 - 1 : -1; sec += 0.2 + (breathAt >= 0 ? 0.3 : 0); int n = Snd.N(sec), SR = Snd.SR; var f = new double[n]; var env = new double[n];
        double t0 = 0.05, sm = semis[0] - 1, coef = Math.Exp(-1.0 / (0.06 * SR));
        for (int j = 0; j < notes; j++)
        {
            int a = (int)(t0 * SR), b = Math.Min(n, (int)((t0 + durs[j]) * SR)); double flat = rng.Range(0.1, 0.35); bool last = j == notes - 1;
            for (int i = a; i < b; i++)
            {
                double u = (i - a) / (double)Math.Max(1, b - a), target = semis[j] - flat * u - (last ? 1.3 * u * u : 0);
                sm = target + (sm - target) * coef; f[i] = f0 * Math.Pow(2, sm / 12.0);
                double dip = 0.72 + 0.28 * Snd.Smooth(Math.Min(u, 1 - u) * 6);
                env[i] = dip * (last ? Snd.Smooth((1 - u) * 1.6) : 1);
                if (j == breathAt) env[i] *= Snd.Smooth((1 - u) * 5);
                if (breathAt >= 0 && j == breathAt + 1) env[i] *= Snd.Smooth(u * 8);
            }
            t0 += durs[j] + (j == breathAt ? 0.3 : 0);
        }
        for (int i = 0; i < n; i++) if (f[i] == 0) f[i] = i > 0 && f[i - 1] > 0 ? f[i - 1] : f0;
        for (int i = 0; i < (int)(0.08 * SR) && i < n; i++) env[i] *= Snd.Smooth(i / (0.08 * SR));
        f = Snd.Drift(rng, f, 2.5, 0.006);
        var src = Snd.Mul(GlottalF(rng, f, 0.72, 0.008, 0.05, null, new[] { 0.1 }), env);
        var vt = new[] { 0.0, sec * 0.45, sec * 0.55, sec };
        var y = Shape(src, TrackAt(sec, rng.Chance(0.5) ? "mmwm" : "mwmm", vt, 1.25));
        return Snd.LP(Snd.Norm(y), 5000, 0.7);
    }
    // A scream: fast rise f0a -> f0b, held and tearing itself apart (period doubling, chaos), then a ragged fall.
    public static double[] Scream(Rng rng, double sec, double f0a, double f0b, double scale)
    {
        var f = Snd.Curve(sec, 0, f0a, 0.18, f0b, 0.8, f0b * rng.Range(0.9, 1.06), 1, f0b * rng.Range(0.45, 0.62));
        f = Snd.Drift(rng, Snd.Drift(rng, f, 14, 0.035), 3, 0.03);
        var sub = Snd.Curve(sec, 0, 0, 0.25, 0.2, 0.55, rng.Range(0.6, 0.85), 1, 0.4);
        var src = GlottalF(rng, f, 0.45, 0.03, 0.2, sub, new[] { 0.5 });
        var y = Snd.Norm(Shape(src, Track(sec, rng.Chance(0.5) ? "AaA" : "eAa", scale)));
        var air = Snd.Mul(Snd.HP(Snd.White(rng, sec), 2500, 0.7), 0.16);
        y = Snd.Distort(Snd.Add(y, air), 3.2);
        return Snd.Mul(y, Snd.Curve(sec, 0, 0, 0.06, 1, 0.85, 0.9, 1, 0));
    }
}

// ------------------------------------------------------------------------------------------------ wet, granular
public static class Wet
{
    // One wet grain: noise squeezed through a resonance that slides from fa to fb.
    public static double[] Squelch(Rng rng, double sec, double fa, double fb, double q)
    {
        var bp = Snd.BPSweep(Snd.Pink(rng, sec), Snd.Exp(sec, fa, fb), q);
        var y = Snd.Mul(Snd.Mul(bp, Snd.Perc(sec, 0.004 + sec * 0.08, sec * 0.3)), Snd.Wander(rng, sec, rng.Range(35, 90), 0.25, 1.0));
        return Snd.Norm(Snd.Fade(y, 0, sec * 0.2));
    }
    // A bubble / lip pop: a sine that rises as it rings out.
    public static double[] Pop(Rng rng, double hz, double sec)
    {
        var y = Snd.Mul(Snd.SineF(Snd.Glide(sec, hz, hz * rng.Range(1.12, 1.3), 1)), Snd.Perc(sec, 0.0012, sec / 4));
        return Snd.Fade(y, 0, sec * 0.3);
    }
    // Bone / shell: a cluster of sharp resonant cracks with a low thock under the biggest. bright 0.6 dull .. 1.5 brittle.
    public static double[] Crunch(Rng rng, int cracks, double sec, double bright)
    {
        var m = new Mixer();
        for (int c = 0; c < cracks; c++)
        {
            double t = sec * Math.Pow(rng.U(), 1.5), amp = rng.Range(0.4, 1.0); int parts = rng.Int(2, 4);
            for (int p = 0; p < parts; p++) m.Add(Bug.Click(rng, rng.LogRange(700, 4200) * bright, rng.Range(2, 9)), t + rng.Range(0, 0.004), amp * rng.Range(0.5, 1));
            m.Add(Snd.Mul(Snd.HP(Snd.White(rng, 0.012), 2000 * bright, 0.7), Snd.Perc(0.012, 0.0005, 0.003)), t, amp * 0.5);
            if (c == 0) { double lo = rng.Range(140, 260); m.Add(Snd.Mul(Snd.SineF(Snd.Glide(0.05, lo, lo * 0.6, 1)), Snd.Perc(0.05, 0.001, 0.012)), t, 0.9); }
        }
        return Snd.Norm(m.Render());
    }
    // Flesh tearing: a quickening rip of micro-tears over stretching wet noise, ending in a snap.
    public static double[] Tear(Rng rng, double sec)
    {
        var rate = Snd.Exp(sec, rng.Range(50, 90), rng.Range(220, 340));
        var rip = Snd.Norm(Snd.Add(Snd.BPSweep(Snd.DustF(rng, rate), Snd.Exp(sec, rng.Range(1900, 2800), rng.Range(700, 1100)), 1.6), Snd.Mul(Snd.LP(Snd.DustF(rng, rate), 600, 0.8), 0.7)));
        var stretch = Snd.Norm(Snd.BPSweep(Snd.Pink(rng, sec), Snd.Exp(sec, rng.Range(400, 600), rng.Range(1100, 1700)), 4));
        var y = Snd.Mul(Snd.Add(rip, Snd.Mul(stretch, 0.55)), Snd.Curve(sec, 0, 0.15, 0.7, 1, 0.88, 1, 1, 0));
        return Snd.Norm(Snd.Layer(y, Crunch(rng, rng.Int(1, 3), 0.04, 0.8), sec * 0.86, 0.7));
    }
    // Slurp: a rising, bubbling suck that ends on a lip pop.
    public static double[] Slurp(Rng rng, double sec)
    {
        double fa = rng.Range(300, 450), fb = rng.Range(2000, 3000); var nz = Snd.Pink(rng, sec);
        var y = Snd.Add(Snd.BPSweep(nz, Snd.Exp(sec, fa, fb), 5), Snd.Mul(Snd.BPSweep(nz, Snd.Exp(sec, fa * 2.2, fb * 1.6), 4), 0.5));
        y = Snd.Mul(Snd.Mul(y, Snd.Wander(rng, sec, rng.Range(28, 55), 0.2, 1.0)), Snd.Curve(sec, 0, 0, 0.15, 0.7, 0.8, 1, 1, 0));
        return Snd.Norm(Snd.Layer(Snd.Norm(y), Pop(rng, rng.Range(1100, 1900), 0.03), sec - 0.02, 0.6));
    }
    // Gulp: the throat closes (a falling thud), then a bubble rises. size 1 = man-sized, 3 = something vast.
    public static double[] Gulp(Rng rng, double size)
    {
        double s = Math.Sqrt(size); var m = new Mixer();
        m.Add(Snd.Mul(Snd.SineF(Snd.Glide(0.08 * s, 190 / s, 70 / s, 0.7)), Snd.Perc(0.08 * s, 0.004, 0.025 * s)), 0, 1.0);
        m.Add(Snd.Mul(Snd.SineF(Snd.Glide(0.12 * s, 260 / s, 620 / s, 1.2)), Snd.Hann(0.12 * s)), 0.06 * s, 0.8);
        m.Add(Squelch(rng, 0.09 * s, 500 / s, 1300 / s, 4), 0.05 * s, 0.35);
        return Snd.Norm(Snd.LP(m.Render(), 1800, 0.7));
    }
    // One jaw cycle: thud, squelch, perhaps bone, then the wet smack of the mouth opening. bone = chance of a crunch.
    public static double[] Bite(Rng rng, double size, double bone)
    {
        double s = Math.Sqrt(size); var m = new Mixer();
        m.Add(Snd.Mul(Snd.SineF(Snd.Glide(0.07 * s, 110 / s, 60 / s, 1)), Snd.Perc(0.07 * s, 0.002, 0.02 * s)), 0, 0.9);
        m.Add(Snd.Mul(Snd.LP(Snd.White(rng, 0.05 * s), 420 / s, 0.8), Snd.Perc(0.05 * s, 0.002, 0.014 * s)), 0, 0.8);
        bool up = rng.Chance(0.6); double fa = rng.Range(500, 900) / s, fb = rng.Range(1400, 2400) / s;
        m.Add(Squelch(rng, rng.Range(0.09, 0.16) * s, up ? fa : fb, up ? fb : fa, rng.Range(3, 5)), 0.01, 0.8);
        if (rng.Chance(bone)) m.Add(Crunch(rng, rng.Int(2, 7), 0.12, 1 / s), 0.02, 0.9);
        double open = rng.Range(0.16, 0.24) * s;
        m.Add(Squelch(rng, 0.05 * s, 1800 / s, 700 / s, 4), open, 0.45);
        m.Add(Pop(rng, rng.Range(900, 1600) / s, 0.02), open + 0.01, 0.3);
        return m.Render();
    }
    // Chewing: rate bites per second, with slurps, tears, gulps and (snarl > 0) a growl breathed through the food.
    // "Super loud aggressive eater" = size 1.5..3, bone 0.5+, snarl 0.5+.
    public static double[] Chew(Rng rng, double sec, double rate, double size, double bone, double snarl)
    {
        var y = ChewEvents(rng, sec, rate, size, bone).Render();
        if (snarl > 0) y = Snd.Add(Snd.Norm(y), Snd.Mul(Vox.Growl(rng, Snd.Sec(y), rng.Range(42, 60) / Math.Sqrt(size), 0.85 / Math.Pow(size, 0.25)), snarl * 0.55));
        return Snd.Norm(y);
    }
    static Mixer ChewEvents(Rng rng, double sec, double rate, double size, double bone)
    {
        var m = new Mixer(); double t = 0.04;
        while (t < sec - 0.25)
        {
            m.Add(Bite(rng, size * rng.Vary(1, 0.15), bone), t, rng.Vary(0.9, 0.2));
            if (rng.Chance(0.18)) m.Add(Slurp(rng, rng.Range(0.25, 0.5)), t + 0.12, 0.6);
            if (rng.Chance(0.12)) m.Add(Tear(rng, rng.Range(0.35, 0.65)), t + 0.05, 0.85);
            double step = rng.Vary(1 / rate, 0.22);
            if (rng.Chance(0.1)) { m.Add(Gulp(rng, size), t + step * 0.8, 0.8); step += 0.25; }
            t += step;
        }
        return m;
    }
    // The same as a seamless loop of exactly sec seconds (for a sustainer).
    public static double[] ChewLoop(Rng rng, double sec, double rate, double size, double bone, double snarl)
    {
        var y = Snd.Norm(Snd.WrapTail(ChewEvents(rng, sec, rate, size, bone).Render(), sec));
        if (snarl > 0)
        {
            var g = Snd.Loopify(Vox.Growl(rng, sec + 1.4, rng.Range(42, 60) / Math.Sqrt(size), 0.85 / Math.Pow(size, 0.25)), 0.6);
            g = Snd.Cut(Snd.Loopify(Snd.Cut(g, 0.3, sec + 0.4), 0.4), 0, sec);
            y = Snd.Add(y, Snd.Mul(Snd.Norm(g), snarl * 0.55));
        }
        return Snd.Norm(y);
    }
    // A heartbeat: beats lub-dubs at bpm. size 1 = a man's, 3 = a pulse you feel through the hull. Lightly saturated
    // so that small speakers carry it. Layer two at different rates for "a second pulse, slower, not yours".
    public static double[] Heartbeat(Rng rng, double bpm, int beats, double size)
    {
        double s = Math.Sqrt(size), per = 60.0 / bpm; var m = new Mixer();
        for (int b = 0; b < beats; b++)
        {
            double t = 0.02 + b * per + rng.Range(-0.012, 0.012), f = rng.Vary(62, 0.05) / s;
            m.Add(Snd.Mul(Snd.SineF(Snd.Glide(0.12 * s, f * 1.25, f * 0.7, 1)), Snd.Perc(0.12 * s, 0.006, 0.032 * s)), t, 1.0);
            m.Add(Snd.Mul(Snd.SineF(Snd.Glide(0.09 * s, f * 1.7, f, 1)), Snd.Perc(0.09 * s, 0.004, 0.022 * s)), t + Math.Min(0.3, per * 0.32), 0.65);
        }
        return Snd.Norm(Snd.LP(Snd.Distort(Snd.Norm(m.Render()), 3.0), 320, 0.7));
    }
    // One wet footfall: slap, thud, squelch, spray, drips, and the suck of the foot lifting. weight 1 = a person.
    public static double[] Footstep(Rng rng, double weight, double wetness)
    {
        double s = Math.Sqrt(weight); var m = new Mixer();
        m.Add(Snd.Mul(Snd.BP(Snd.White(rng, 0.03), rng.Range(1100, 1700) / s, 1.2), Snd.Perc(0.03, 0.001, 0.006)), 0, 0.7);
        double lo = rng.Range(85, 105) / s;
        m.Add(Snd.Mul(Snd.SineF(Snd.Glide(0.09 * s, lo, lo * 0.58, 1)), Snd.Perc(0.09 * s, 0.002, 0.022 * s)), 0, 0.8 * Math.Min(1.4, weight));
        m.Add(Snd.Mul(Snd.LP(Snd.White(rng, 0.07 * s), 320 / s, 0.8), Snd.Perc(0.07 * s, 0.002, 0.018 * s)), 0, 0.6);
        bool up = rng.Chance(0.5); double fa = rng.Range(600, 800) / s, fb = rng.Range(1500, 1900) / s;
        m.Add(Squelch(rng, rng.Range(0.10, 0.18) * s, up ? fa : fb, up ? fb : fa, 3), 0.025, 0.5 * wetness);
        m.Add(Snd.Mul(Snd.LP(Snd.HP(Snd.White(rng, 0.25), 2200, 0.7), 6000, 0.7), Snd.Perc(0.25, 0.01, 0.06)), 0.01, 0.2 * wetness);
        int drips = rng.Int(1, 4);
        for (int d = 0; d < drips; d++) m.Add(Pop(rng, rng.LogRange(1200, 3200), rng.Range(0.02, 0.04)), rng.Range(0.08, 0.3), rng.Range(0.1, 0.2) * wetness);
        m.Add(Squelch(rng, 0.07 * s, 1500 / s, 500 / s, 5), rng.Range(0.22, 0.3) * s, 0.3 * wetness);
        return Snd.Norm(m.Render());
    }
    // A stalking walk: steps footfalls about interval seconds apart, never quite regular.
    public static double[] Footsteps(Rng rng, int steps, double interval, double weight, double wetness)
    {
        var m = new Mixer(); double t = 0.02;
        for (int k = 0; k < steps; k++) { m.Add(Footstep(rng, weight * ((k & 1) == 0 ? 1.0 : 1.08), wetness), t, rng.Vary(0.9, 0.12)); t += rng.Vary(interval, 0.14); }
        return Snd.Norm(m.Render());
    }
}

// ------------------------------------------------------------------------------------------------ clicks, chitter
public static class Bug
{
    // One resonant click: hz = its ring (700 a wooden tock, 3000 a chitin tick), decayMs = how long it rings.
    public static double[] Click(Rng rng, double hz, double decayMs)
    {
        double tau = decayMs * 0.001; int n = Math.Max(16, Snd.N(tau * 7)); var y = new double[n]; double ph = rng.Range(0, 0.5);
        for (int i = 0; i < n; i++) { double t = i / (double)Snd.SR; y[i] = Math.Min(1, t / 0.00012) * (Math.Sin(Snd.TAU * hz * t + ph) * Math.Exp(-t / tau) + 0.3 * rng.Bi() * Math.Exp(-t / (tau / 3))); }
        return y;
    }
    // A train of clicks whose rate glides from rate0 to rate1 per second (accelerating = alarm, slowing = settling).
    public static double[] ClickTrain(Rng rng, double sec, double rate0, double rate1, double hz, double jitter)
    {
        var m = new Mixer(); double t = 0;
        while (t < sec) { m.Add(Click(rng, rng.Vary(hz, 0.06), rng.Range(1.2, 2.6)), t, rng.Range(0.6, 1.0)); double rate = rate0 * Math.Pow(rate1 / rate0, t / sec); t += rng.Vary(1 / rate, jitter); }
        return m.Render();
    }
    // Chitter: bursts of click trains with pauses, the odd low tock. busy 0.5 = watchful, 2 = agitated.
    public static double[] Chitter(Rng rng, double sec, double hz, double busy)
    {
        var m = new Mixer(); double t = rng.Range(0, 0.1);
        while (t < sec - 0.1)
        {
            double len = Math.Min(sec - t, rng.Range(0.08, 0.35)); bool accel = rng.Chance(0.6); double ra = rng.LogRange(18, 60), rb = rng.LogRange(45, 140);
            m.Add(ClickTrain(rng, len, accel ? ra : rb, accel ? rb : ra, hz * rng.LogRange(0.75, 1.35), 0.12), t, rng.Range(0.6, 1.0));
            if (rng.Chance(0.25)) m.Add(Click(rng, hz * 0.22, 8), t + len + 0.02, 0.9);
            t += len + rng.Exp(0.25 / Math.Max(0.1, busy));
        }
        return Snd.Norm(Snd.HP(m.Render(), Math.Min(600, hz * 0.15), 0.7));
    }
    // Stridulation: a file drawn across a ridge. toothHz = teeth per second (the buzz), resHz = the body's ring,
    // strokeHz = strokes per second; every other stroke is the weaker return stroke.
    public static double[] Stridulate(Rng rng, double sec, double toothHz, double resHz, double strokeHz)
    {
        int n = Snd.N(sec), SR = Snd.SR; var src = new double[n]; var f = Snd.Drift(rng, Snd.Const(sec, toothHz), 5, 0.08); double ph = 0;
        for (int i = 0; i < n; i++) { ph += f[i] / SR; if (ph >= 1) { ph -= 1; src[i] = rng.Range(0.6, 1.0); } }
        var y = Snd.Bank(src, new[] { resHz, resHz * 1.47, resHz * 2.1 }, new[] { 12.0, 10, 8 }, new[] { 1.0, 0.6, 0.35 });
        double per = SR / strokeHz;
        for (int i = 0; i < n; i++) { double p = i / per; int k = (int)p; double u = (p - k) / 0.72; double e = u < 1 ? Math.Pow(Math.Sin(Math.PI * u), 0.6) : 0; y[i] *= e * ((k & 1) == 0 ? 1.0 : 0.55); }
        return Snd.Norm(Snd.Mul(y, Snd.Swell(sec, Math.Min(0.05, sec * 0.2), Math.Min(0.12, sec * 0.3))));
    }
    // A rattle that slows and dies: hz 600 = a throat, 2500 = dry shells.
    public static double[] Rattle(Rng rng, double sec, double hz)
    {
        var m = new Mixer(); double t = 0;
        while (t < sec) { double u = t / sec; m.Add(Click(rng, hz * (1 - 0.3 * u) * rng.Vary(1, 0.08), rng.Range(3, 7)), t, (1 - 0.7 * u) * rng.Range(0.7, 1)); t += rng.Vary(1 / (55 * Math.Pow(9.0 / 55, u)), 0.18); }
        var bed = Snd.Mul(Snd.BP(Snd.Pink(rng, sec), hz * 0.8, 1.5), Snd.Curve(sec, 0, 0.6, 1, 0));
        return Snd.Norm(Snd.Add(m.Render(), Snd.Mul(bed, 0.5)));
    }
}

// ------------------------------------------------------------------------------------------------ water, deep sea
public static class Sea
{
    // A stream of bubbles: perSec per second, each ringing somewhere between fLo and fHi (big bubbles are low).
    public static double[] Bubbles(Rng rng, double sec, double perSec, double fLo, double fHi)
    {
        var m = new Mixer(); int count = Math.Max(1, (int)(sec * perSec));
        for (int c = 0; c < count; c++) { double hz = rng.LogRange(fLo, fHi); m.Add(Wet.Pop(rng, hz, Math.Max(0.008, 25 / hz)), rng.Range(0, Math.Max(0.001, sec - 0.06)), rng.Range(0.2, 1.0)); }
        return Snd.Norm(m.Render());
    }
    // Underwater gurgle: bubbles in clusters over a low churning bed, with slow fat glugs.
    public static double[] Gurgle(Rng rng, double sec, double intensity)
    {
        var m = new Mixer(); double t = 0;
        while (t < sec - 0.2) { double len = Math.Min(sec - t, rng.Range(0.2, 0.7)); m.Add(Bubbles(rng, len, rng.Range(25, 70) * intensity, 350, 2600), t, rng.Range(0.5, 1)); t += len * rng.Range(0.5, 1.1) + rng.Exp(0.15 / Math.Max(0.2, intensity)); }
        m.Add(Bubbles(rng, sec, 3 * intensity, 110, 300), 0, 0.9);
        var bed = Snd.Mul(Snd.LP(Snd.Brown(rng, sec), 300, 0.8), Snd.Wander(rng, sec, 2, 0.3, 1.0));
        var y = Snd.Add(Snd.Norm(m.Render()), Snd.Mul(bed, 1.2));
        return Snd.Norm(Snd.Cut(y, 0, sec));
    }
    // Sonar ping: a struck tone that droops slightly, with fading, duller echoes.
    public static double[] Sonar(Rng rng, double hz, double sec, int echoes)
    {
        var ping = Snd.Mul(Snd.Add(Snd.SineF(Snd.Glide(sec, hz, hz * 0.985, 0.5)), Snd.Mul(Snd.Sine(sec, hz * 2), 0.15)), Snd.Perc(sec, 0.002, sec / 5));
        ping = Snd.Fade(ping, 0, sec * 0.2); var m = new Mixer(); m.Add(ping, 0, 1); double t = 0;
        for (int k = 1; k <= echoes; k++) { t += rng.Range(0.35, 0.9); m.Add(Snd.LP(ping, 2500.0 / k, 0.7), t, 0.35 / Math.Pow(k, 1.3)); }
        return Snd.Norm(m.Render());
    }
    // Whale-like call. style 0 = a long gliding moan with a pulsed middle, 1 = "song" (rising whoops),
    // 2 = a creaking pulse train (the slow click-groan of something echolocating you).
    public static double[] Whale(Rng rng, double sec, double f0, int style)
    {
        switch (((style % 3) + 3) % 3)
        {
            case 0:
                {
                    var f = Snd.Curve(sec, 0, f0, 0.3, f0 * rng.Range(1.6, 2.1), 0.6, f0 * 1.5, 1, f0 * rng.Range(0.7, 0.9));
                    f = Snd.Vibrato(f, rng.Range(3.5, 5), 0.025, sec * 0.25);
                    var y = Snd.HarmF(f, 1, 0.5, 0.33, 0.2, 0.12, 0.08, 0.05);
                    y = Snd.Add(y, Snd.Mul(Snd.BPSweep(y, Snd.Curve(sec, 0, 420, 0.5, 900, 1, 380), 3), 1.5));
                    var am = new double[y.Length]; double rate = rng.Range(18, 35);
                    for (int i = 0; i < am.Length; i++) { double u = i / (double)am.Length, depth = 0.55 * Snd.Smooth((u - 0.35) / 0.1) * Snd.Smooth((0.7 - u) / 0.1); am[i] = 1 - depth * (0.5 + 0.5 * Math.Sin(Snd.TAU * rate * i / Snd.SR)); }
                    return Snd.Norm(Snd.Mul(Snd.Mul(y, am), Snd.Swell(sec, sec * 0.15, sec * 0.3)));
                }
            case 1:
                {
                    var m = new Mixer(); double t = 0; int units = Math.Max(2, (int)(sec / 1.1));
                    for (int k = 0; k < units; k++)
                    {
                        double len = rng.Range(0.5, 1.1), a = f0 * rng.Range(1.8, 3), b = a * rng.Range(1.8, 3.4);
                        var f = Snd.Vibrato(Snd.Glide(len, a, b, rng.Range(1.2, 2.5)), 6, 0.01, 0.1);
                        m.Add(Snd.Mul(Snd.HarmF(f, 1, 0.35, 0.18, 0.06), Snd.Swell(len, len * 0.25, len * 0.3)), t, rng.Range(0.6, 1)); t += len * rng.Range(0.8, 1.4);
                    }
                    return Snd.Norm(m.Render());
                }
            default:
                {
                    var tr = Bug.ClickTrain(rng, sec, rng.Range(9, 14), rng.Range(30, 48), f0 * 2.2, 0.1);
                    var y = Snd.Bank(tr, new[] { f0 * 1.5, f0 * 3.1, f0 * 5.2 }, new[] { 6.0, 5, 4 }, new[] { 1.0, 0.6, 0.3 });
                    return Snd.Norm(Snd.Mul(Snd.Cut(y, 0, sec), Snd.Swell(sec, sec * 0.1, sec * 0.25)));
                }
        }
    }
    // Hydrophone hiss: the sound of listening - band-limited noise, mains hum, the odd crackle and tick.
    public static double[] Hiss(Rng rng, double sec)
    {
        var y = Snd.Mul(Snd.LP(Snd.HP(Snd.Pink(rng, sec), 180, 0.7), 7000, 0.7), Snd.Wander(rng, sec, 0.2, 0.75, 1.0));
        var hum = Snd.HarmF(Snd.Const(sec, 50), 1, 0.5, 0.35, 0.1);
        var crackle = Snd.BP(Snd.Dust(rng, sec, 3), 2500, 2);
        return Snd.Mix(y, Snd.Mul(hum, 0.035), Snd.Mul(crackle, 0.6));
    }
    // Infrasound-style rumble: two tones beatHz apart (the throb you feel), their octave, and a brown-noise floor;
    // lightly saturated so small speakers still carry it. hz 28..45.
    public static double[] Rumble(Rng rng, double sec, double hz, double beatHz)
    {
        var y = Snd.Mix(Snd.Mul(Snd.Beat(sec, hz, beatHz), 1.0), Snd.Mul(Snd.Beat(sec, hz * 2, beatHz * 0.5), 0.5), Snd.Mul(Snd.Sine(sec, hz * 3 + 0.3), 0.22), Snd.Mul(Snd.LP(Snd.Brown(rng, sec), 70, 0.8), 1.6));
        y = Snd.Mul(y, Snd.Wander(rng, sec, 0.15, 0.7, 1.0));
        return Snd.Distort(Snd.Norm(y), 1.4);
    }
    // A cavitation snap (a claw that shuts faster than water can get out of the way): the crack, the bang of the
    // bubble collapsing, a hiss of fizz. size 1 = hand-sized, 4 = it opens hulls.
    public static double[] Snap(Rng rng, double size)
    {
        double s = Math.Sqrt(size); var m = new Mixer();
        var low = new Mixer();
        low.Add(Snd.Mul(Snd.SineF(Snd.Glide(0.12 * s, 160 / s, 55 / s, 0.6)), Snd.Perc(0.12 * s, 0.001, 0.03 * s)), 0.001, 1.0);
        low.Add(Snd.Mul(Snd.LP(Snd.White(rng, 0.08 * s), 700 / s, 0.8), Snd.Perc(0.08 * s, 0.001, 0.02 * s)), 0.001, 0.7);
        m.Add(Snd.Distort(Snd.Norm(low.Render()), 2.0), 0, 0.3);                                                       // the bang
        m.Add(Snd.Mul(Snd.HP(Snd.White(rng, 0.03), 1800 / s, 0.7), Snd.Perc(0.03, 0.0002, 0.004)), 0, 1.0);            // the crack
        m.Add(Bug.Click(rng, rng.Range(2600, 3400) / s, 3), 0.0005, 0.8);
        m.Add(Bug.Click(rng, rng.Range(5200, 6800) / s, 1.5), 0.0003, 0.6);
        m.Add(Snd.Mul(Snd.HP(Snd.White(rng, 0.25), 2500, 0.7), Snd.Perc(0.25, 0.004, 0.05)), 0.004, 0.35);             // the water tearing
        m.Add(Snd.Mul(Bubbles(rng, 0.35, 90, 900, 4200), Snd.Perc(0.35, 0.02, 0.09)), 0.01, 0.3);                      // fizz
        return Snd.Norm(m.Render());
    }
    // The crackle of a reef full of snapping things ("it sounds like frying"): perSec tiny snaps a second.
    public static double[] Crackle(Rng rng, double sec, double perSec)
    {
        var a = Snd.BP(Snd.Dust(rng, sec, perSec), 3200, 1.2); var b = Snd.BP(Snd.Dust(rng, sec, perSec * 0.5), 5600, 2.0); var c = Snd.BP(Snd.Dust(rng, sec, perSec * 0.25), 1700, 1.5);
        return Snd.Norm(Snd.Mul(Snd.Mix(a, Snd.Mul(b, 0.7), Snd.Mul(c, 0.8)), Snd.Wander(rng, sec, 0.5, 0.6, 1.0)));
    }
    // Something heavy meeting the water: thump, body of the splash, spray. size 1 = a man overboard, 3 = a breach.
    public static double[] Splash(Rng rng, double size)
    {
        double s = Math.Sqrt(size), sec = 1.5 * s; int n = Snd.N(sec);
        var thump = Snd.Mul(Snd.SineF(Snd.Line(sec, 56 / s, 30 / s)), Snd.Perc(sec, 0.004, 0.2 * s));
        var body = Snd.Mul(Snd.LP(Snd.White(rng, sec), 900 / s, 0.7), Snd.Perc(sec, 0.01, 0.45 * s));
        var spray = Snd.Mul(Snd.HP(Snd.White(rng, sec), 2600, 0.7), Snd.Perc(sec, 0.05, 0.3 * s));
        var y = Snd.Mix(Snd.Mul(thump, 1.2), Snd.Mul(Snd.Norm(body), 1.0), Snd.Mul(Snd.Norm(spray), 0.3));
        return Snd.Fade(Snd.Distort(Snd.Norm(y), 1.5), 0, sec * 0.25);
    }
    // A breach: the voice starts muffled (still under water), bursts out with the splash, and spray hisses down.
    public static double[] Breach(Rng rng, double[] voice, double size)
    {
        double vs = Snd.Sec(voice), rise = Math.Min(0.4, vs * 0.2);
        var open = Snd.LPSweep(voice, Snd.Curve(vs, 0, 450, rise / vs, 9000, 1, 9000), 0.9);
        var m = new Mixer();
        m.Add(Snd.Mul(Snd.LP(Snd.Brown(rng, rise + 0.25), 220, 0.8), Snd.Curve(rise + 0.25, 0, 0, 0.9, 1, 1, 0)), 0, 2.2);
        m.Add(Snd.Norm(open), 0.2, 1.0);
        m.Add(Splash(rng, size), 0.2 + rise * 0.6, 0.9);
        m.Add(Snd.Mul(Snd.HP(Snd.White(rng, 1.4), 3000, 0.7), Snd.Curve(1.4, 0, 0, 0.2, 1, 1, 0)), 0.2 + rise + 0.3, 0.14);
        m.Add(Splash(rng, size * 0.7), 0.2 + vs * 0.92, 0.6);
        return Snd.Norm(m.Render());
    }
}

// ------------------------------------------------------------------------------------------------ bells and gongs
public static class Bell
{
    // A cast bell: hum, prime, minor-third tierce, quint, nominal and upper partials, each a slowly beating pair.
    // hz = the prime (strike note), bright 0.5 dull/corroded .. 1.3 new. Slightly mistuned on purpose.
    public static double[] Strike(Rng rng, double hz, double sec, double bright)
    {
        double[] ratio = { 0.5, 1.0, 1.183, 1.506, 2.0, 2.514, 2.662, 3.011, 4.166, 5.433, 6.796, 8.215 };
        double[] amp = { 0.55, 1.0, 0.75, 0.35, 0.85, 0.3, 0.25, 0.3, 0.2, 0.14, 0.1, 0.07 };
        int n = Snd.N(sec), SR = Snd.SR; var y = new double[n];
        for (int k = 0; k < ratio.Length; k++)
        {
            double f = hz * ratio[k] * (1 + rng.Bi() * 0.008); if (f > SR * 0.45) continue;
            double a = amp[k] * Math.Pow(bright, k / 3.0), tau = sec * 0.32 / Math.Pow(ratio[k], 0.9), det = rng.Range(0.0008, 0.003), p1 = rng.Range(0, Snd.TAU), p2 = rng.Range(0, Snd.TAU);
            for (int i = 0; i < n; i++) { double t = i / (double)SR; y[i] += a * Math.Exp(-t / tau) * 0.5 * (Math.Sin(Snd.TAU * f * (1 - det) * t + p1) + Math.Sin(Snd.TAU * f * (1 + det) * t + p2)); }
        }
        var strike = Snd.Mul(Snd.BP(Snd.White(rng, 0.03), Math.Min(SR * 0.4, hz * 4), 1.5), Snd.Perc(0.03, 0.0005, 0.006));
        var o = Snd.Layer(Snd.Norm(y), strike, 0, 0.5 * bright);
        return Snd.Fade(Snd.Mul(o, Snd.Perc(sec, 0.0015, sec * 10)), 0, sec * 0.12);
    }
    // A gong / great sheet of metal: dense inharmonic partials that bloom after the stroke while the pitch sags.
    public static double[] Gong(Rng rng, double hz, double sec)
    {
        int n = Snd.N(sec), SR = Snd.SR, parts = 30; var y = new double[n];
        for (int k = 0; k < parts; k++)
        {
            double r = k < 4 ? new[] { 1.0, 1.48, 2.02, 2.71 }[k] : rng.LogRange(1.2, 9.5), f = hz * r; if (f > SR * 0.45) continue;
            double a = (k < 4 ? 1.0 : rng.Range(0.2, 0.7)) / Math.Pow(r, 0.6), ta = 0.01 + 0.09 * (r - 1) * rng.Range(0.6, 1.4), td = sec * 0.3 / Math.Pow(r, 0.5), p = rng.Range(0, Snd.TAU), ph = p;
            for (int i = 0; i < n; i++) { double t = i / (double)SR; y[i] += a * (1 - Math.Exp(-t / ta)) * Math.Exp(-t / td) * Math.Sin(ph); ph += Snd.TAU * f * (1 + 0.012 * Math.Exp(-t / 0.25)) / SR; }
        }
        var thump = Snd.Mul(Snd.SineF(Snd.Glide(0.25, hz * 0.5, hz * 0.4, 1)), Snd.Perc(0.25, 0.003, 0.06));
        return Snd.Fade(Snd.Layer(Snd.Norm(y), thump, 0, 0.6), 0.002, sec * 0.12);
    }
    // The drowned bell: tolled under water. Attack softened, highs gone, pitch wavering with the current, a burst
    // of bubbles off the clapper, a long dark tail. depth 0..1.
    public static double[] Drowned(Rng rng, double hz, double sec, double depth)
    {
        var b = Snd.Fade(Strike(rng, hz, sec, 0.7), 0.012, 0);
        var r = new double[b.Length]; double w1 = rng.Range(0.25, 0.45), w2 = rng.Range(1.1, 1.6);
        for (int i = 0; i < r.Length; i++) { double t = i / (double)Snd.SR; r[i] = 1 + 0.006 * Math.Sin(Snd.TAU * w1 * t) + 0.003 * Math.Sin(Snd.TAU * w2 * t); }
        b = Snd.ResampleF(b, r);
        var bub = Snd.LP(Sea.Bubbles(rng, 0.7, 28, 400, 1800), 2200, 0.7);
        var dry = Snd.Layer(Snd.Layer(Snd.Norm(b), bub, 0.03, 0.14), Snd.Mul(Snd.Sine(0.5, hz * 0.25), Snd.Perc(0.5, 0.01, 0.12)), 0, 0.3);
        return Snd.Underwater(dry, depth, 0.55);
    }
    // A count of strokes on ONE bell (the bell that tolls one more each night): strokes tolls about interval seconds
    // apart, each rings ringSec. depth <= 0 = in air, 0..1 = heard through water. For a count that changes at run
    // time, ship the single stroke and let C# play it N times instead.
    public static double[] Toll(Rng rng, double hz, int strokes, double interval, double ringSec, double depth)
    {
        bool wet = depth > 0; var one = Snd.Norm(Snd.Fade(Strike(rng, hz, ringSec, 0.7), wet ? 0.012 : 0, 0));
        var m = new Mixer(); double t = 0;
        for (int k = 0; k < strokes; k++)
        {
            m.Add(one, t, rng.Range(0.75, 1.0));
            if (wet) m.Add(Snd.LP(Sea.Bubbles(rng, 0.7, 28, 400, 1800), 2200, 0.7), t + 0.03, 0.14);
            t += rng.Vary(interval, 0.03);
        }
        var dry = Snd.Norm(m.Render()); if (!wet) return dry;
        var r = new double[dry.Length]; double w1 = rng.Range(0.25, 0.45), w2 = rng.Range(1.1, 1.6);
        for (int i = 0; i < r.Length; i++) { double tt = i / (double)Snd.SR; r[i] = 1 + 0.006 * Math.Sin(Snd.TAU * w1 * tt) + 0.003 * Math.Sin(Snd.TAU * w2 * tt); }
        return Snd.Underwater(Snd.ResampleF(dry, r), depth, 0.55);
    }
}

// ------------------------------------------------------------------------------------------------ WAV in / out / analysis
public sealed class WavData { public int SampleRate, Channels, Bits; public double[][] Ch; }

public sealed class WavStats
{
    public string File;
    public int SampleRate, Channels, Bits, Samples;
    public double Duration;          // seconds
    public double Peak, PeakDb;      // 0..1 and dBFS
    public double Rms, RmsDb;
    public double CrestDb;           // peak - rms: 6..12 dense/steady, 15..25 percussive
    public double Dc;                // mean sample value (should be ~0)
    public int Clipped;              // samples at (or within one step of) digital full scale; Wav.Write clamps there
    public double Centroid;          // amplitude-weighted spectral centre in Hz: "air" - any hiss, breath or spray pulls it up
    public double Rolloff;           // Hz below which 85% of the ENERGY lies: where the body of the sound sits (robust)
    public double PeakHz;            // frequency of the strongest spectral line (use it for bells, pings, rumbles: things with no clear pitch)
    public double LowFrac, MidFrac, HighFrac;   // share of spectral energy below 200 Hz, 200..4000 Hz, above 4000 Hz
    public double PitchHz, Voicing;  // autocorrelation pitch of the loudest frames (0 = none) and how periodic they are (0..1)
    public double OnsetsPerSec;      // attacks per second (bites, clicks, steps); saturates near 30
    public double ActiveFrac;        // share of 20 ms frames louder than -45 dB below the peak
    public double HeadSilence, TailSilence;     // seconds below -60 dBFS at either end
    public double FirstAbs, LastAbs; // |first| and |last| sample: a click if a one-shot starts/ends far from zero
    public double LoopSeam;          // jump from the last sample to the first, relative to the peak
    public double LoopSeamRel;       // the same jump relative to the largest sample-to-sample step inside the file:
                                     // <= 1 means the seam is no rougher than the sound itself (loops: want < 1.5)
    public double LoopEnvDb;         // level of the last 50 ms minus the first 50 ms in dB (loops: want within +-12)
    public double StereoCorr;        // +1 mono-compatible .. 0 wide (1 for mono files)
}

public static class Wav
{
    static void Guard(double[] x) { foreach (double v in x) if (double.IsNaN(v) || double.IsInfinity(v)) throw new InvalidOperationException("buffer contains NaN/Infinity"); }
    static void Header(BinaryWriter w, int frames, int ch, int sr)
    {
        int bytes = frames * ch * 2;
        w.Write(new[] { 'R', 'I', 'F', 'F' }); w.Write(36 + bytes); w.Write(new[] { 'W', 'A', 'V', 'E' });
        w.Write(new[] { 'f', 'm', 't', ' ' }); w.Write(16); w.Write((short)1); w.Write((short)ch); w.Write(sr); w.Write(sr * ch * 2); w.Write((short)(ch * 2)); w.Write((short)16);
        w.Write(new[] { 'd', 'a', 't', 'a' }); w.Write(bytes);
    }
    static short Q(double v, Random dither) { double d = (dither.NextDouble() - dither.NextDouble()) * 0.5; double s = Math.Round(v * 32767.0 + d); if (s > 32766) s = 32766; if (s < -32766) s = -32766; return (short)s; }
    // 16-bit PCM mono at Snd.SR. Samples are written AS GIVEN (clamped just below full scale): master first.
    public static void Write(string path, double[] mono)
    {
        Guard(mono); Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))); var dither = new Random(1);
        using (var w = new BinaryWriter(System.IO.File.Create(path))) { Header(w, mono.Length, 1, Snd.SR); foreach (double v in mono) w.Write(Q(v, dither)); }
    }
    public static void WriteStereo(string path, double[] left, double[] right)
    {
        Guard(left); Guard(right); Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))); var dither = new Random(1);
        int n = Math.Max(left.Length, right.Length);
        using (var w = new BinaryWriter(System.IO.File.Create(path))) { Header(w, n, 2, Snd.SR); for (int i = 0; i < n; i++) { w.Write(Q(i < left.Length ? left[i] : 0, dither)); w.Write(Q(i < right.Length ? right[i] : 0, dither)); } }
    }
    public static WavData Read(string path)
    {
        var b = System.IO.File.ReadAllBytes(path);
        if (b.Length < 44 || b[0] != 'R' || b[1] != 'I' || b[2] != 'F' || b[3] != 'F' || b[8] != 'W' || b[9] != 'A' || b[10] != 'V' || b[11] != 'E') throw new InvalidDataException("not a RIFF/WAVE file: " + path);
        int pos = 12, fmt = 0, ch = 0, sr = 0, bits = 0, dataPos = -1, dataLen = 0;
        while (pos + 8 <= b.Length)
        {
            string id = "" + (char)b[pos] + (char)b[pos + 1] + (char)b[pos + 2] + (char)b[pos + 3]; int len = BitConverter.ToInt32(b, pos + 4);
            if (id == "fmt ") { fmt = BitConverter.ToInt16(b, pos + 8); ch = BitConverter.ToInt16(b, pos + 10); sr = BitConverter.ToInt32(b, pos + 12); bits = BitConverter.ToInt16(b, pos + 22); }
            else if (id == "data") { dataPos = pos + 8; dataLen = Math.Min(len, b.Length - dataPos); break; }
            pos += 8 + len + (len & 1);
        }
        if (dataPos < 0 || fmt != 1 || (bits != 16 && bits != 8 && bits != 24)) throw new InvalidDataException("only PCM 8/16/24-bit WAV is supported: " + path);
        int bps = bits / 8, frames = dataLen / (bps * ch); var d = new WavData { SampleRate = sr, Channels = ch, Bits = bits, Ch = new double[ch][] };
        for (int c = 0; c < ch; c++) d.Ch[c] = new double[frames];
        for (int i = 0; i < frames; i++) for (int c = 0; c < ch; c++)
        {
            int o = dataPos + (i * ch + c) * bps;
            d.Ch[c][i] = bits == 16 ? BitConverter.ToInt16(b, o) / 32768.0 : bits == 8 ? (b[o] - 128) / 128.0 : ((b[o] | (b[o + 1] << 8) | ((sbyte)b[o + 2] << 16)) / 8388608.0);
        }
        return d;
    }

    static void Fft(double[] re, double[] im)
    {
        int n = re.Length;
        for (int i = 1, j = 0; i < n; i++) { int bit = n >> 1; for (; (j & bit) != 0; bit >>= 1) j ^= bit; j ^= bit; if (i < j) { double t = re[i]; re[i] = re[j]; re[j] = t; t = im[i]; im[i] = im[j]; im[j] = t; } }
        for (int len = 2; len <= n; len <<= 1)
        {
            double ang = -2 * Math.PI / len, wr = Math.Cos(ang), wi = Math.Sin(ang);
            for (int i = 0; i < n; i += len)
            {
                double cr = 1, ci = 0;
                for (int k = 0; k < len / 2; k++)
                {
                    double ur = re[i + k], ui = im[i + k], vr = re[i + k + len / 2] * cr - im[i + k + len / 2] * ci, vi = re[i + k + len / 2] * ci + im[i + k + len / 2] * cr;
                    re[i + k] = ur + vr; im[i + k] = ui + vi; re[i + k + len / 2] = ur - vr; im[i + k + len / 2] = ui - vi;
                    double nr = cr * wr - ci * wi; ci = cr * wi + ci * wr; cr = nr;
                }
            }
        }
    }

    public static WavStats Analyze(string path)
    {
        var d = Read(path); var s = AnalyzeBuffers(d.Ch, d.SampleRate);
        s.File = Path.GetFileName(path); s.Bits = d.Bits; return s;
    }
    public static WavStats AnalyzeBuffers(double[][] ch, int sr)
    {
        int n = ch[0].Length, C = ch.Length; var s = new WavStats { SampleRate = sr, Channels = C, Samples = n, Bits = 16, Duration = n / (double)sr };
        var m = new double[n]; double sum = 0, sq = 0, peak = 0; int clip = 0;
        for (int c = 0; c < C; c++) for (int i = 0; i < n; i++) { double v = ch[c][i]; m[i] += v / C; sum += v; sq += v * v; double a = Math.Abs(v); if (a > peak) peak = a; if (a >= 32766.0 / 32768.0) clip++; }
        s.Peak = peak; s.PeakDb = Snd.ToDb(peak); s.Rms = Math.Sqrt(sq / Math.Max(1, n * C)); s.RmsDb = Snd.ToDb(s.Rms); s.CrestDb = s.PeakDb - s.RmsDb; s.Dc = sum / Math.Max(1, n * C); s.Clipped = clip;
        double sil = Math.Pow(10, -60 / 20.0); int h = 0, t = 0;
        while (h < n && Math.Abs(m[h]) < sil) h++; while (t < n - h && Math.Abs(m[n - 1 - t]) < sil) t++;
        s.HeadSilence = h / (double)sr; s.TailSilence = t / (double)sr; s.FirstAbs = Math.Abs(m[0]); s.LastAbs = Math.Abs(m[n - 1]);
        double jump = Math.Abs(m[0] - m[n - 1]), maxStep = 0; for (int i = 1; i < n; i++) { double st = Math.Abs(m[i] - m[i - 1]); if (st > maxStep) maxStep = st; }
        s.LoopSeam = peak > 0 ? jump / peak : 0; s.LoopSeamRel = maxStep > 1e-9 ? jump / maxStep : 0;
        int w50 = Math.Min(n / 2, (int)(0.05 * sr)); double e0 = 0, e1 = 0; for (int i = 0; i < w50; i++) { e0 += m[i] * m[i]; e1 += m[n - 1 - i] * m[n - 1 - i]; }
        s.LoopEnvDb = 10 * Math.Log10((e1 + 1e-12) / (e0 + 1e-12));
        if (C == 2) { double ab = 0, aa = 0, bb = 0; for (int i = 0; i < n; i++) { ab += ch[0][i] * ch[1][i]; aa += ch[0][i] * ch[0][i]; bb += ch[1][i] * ch[1][i]; } s.StereoCorr = ab / Math.Sqrt(aa * bb + 1e-20); } else s.StereoCorr = 1;

        // Spectrum: averaged Hann-windowed power spectrum (4096 points: 5..11 Hz per bin).
        const int W = 4096; var pw = new double[W / 2]; var re = new double[W]; var im = new double[W]; int frames = 0;
        for (int o = 0; o + W <= n || (frames == 0 && o == 0); o += W / 2)
        {
            for (int i = 0; i < W; i++) { re[i] = (o + i < n ? m[o + i] : 0) * (0.5 - 0.5 * Math.Cos(2 * Math.PI * i / (W - 1))); im[i] = 0; }
            Fft(re, im); for (int k = 0; k < W / 2; k++) pw[k] += re[k] * re[k] + im[k] * im[k]; frames++;
            if (o + W > n) break;
        }
        double num = 0, den = 0, lo = 0, mid = 0, hi = 0; int kMax = 1;
        for (int k = 1; k < W / 2; k++) { double f = k * (double)sr / W, a = Math.Sqrt(pw[k]); num += f * a; den += a; if (f < 200) lo += pw[k]; else if (f < 4000) mid += pw[k]; else hi += pw[k]; if (pw[k] > pw[kMax]) kMax = k; }
        s.Centroid = den > 0 ? num / den : 0; double tot = lo + mid + hi + 1e-20; s.LowFrac = lo / tot; s.MidFrac = mid / tot; s.HighFrac = hi / tot;
        double acc = 0; s.Rolloff = sr * 0.5; for (int k = 1; k < W / 2; k++) { acc += pw[k]; if (acc >= 0.85 * tot) { s.Rolloff = k * (double)sr / W; break; } }
        {
            double a0 = Math.Sqrt(pw[kMax - 1]), a1 = Math.Sqrt(pw[kMax]), a2 = kMax + 1 < W / 2 ? Math.Sqrt(pw[kMax + 1]) : 0, dd = a0 - 2 * a1 + a2, sh = Math.Abs(dd) > 1e-12 ? 0.5 * (a0 - a2) / dd : 0;
            if (sh > 0.5) sh = 0.5; if (sh < -0.5) sh = -0.5; s.PeakHz = (kMax + sh) * (double)sr / W;
        }

        // Activity: share of 20 ms frames within 45 dB of the peak.
        int fr = Math.Max(1, (int)(0.02 * sr)), nf = n / fr, act = 0; double thr = peak * Math.Pow(10, -45 / 20.0);
        for (int f = 0; f < nf; f++) { double e = 0; for (int i = 0; i < fr; i++) e += m[f * fr + i] * m[f * fr + i]; if (Math.Sqrt(e / fr) > thr) act++; }
        s.ActiveFrac = nf > 0 ? act / (double)nf : 1;
        // Onsets: a 30 ms peak-hold envelope sampled every 5 ms (so the cycles of a low rumble are not counted as
        // attacks), once for the whole signal and once for what lies above 1.5 kHz (so a wet smack or a crack still
        // counts when a growl or a rumble runs under it). An onset is a jump of more than 8 dB within 10 ms in
        // either band, at most one per 30 ms: a click train faster than that counts as ONE attack per burst.
        int hop = Math.Max(1, (int)(0.005 * sr)), ne = n / hop; var envA = new double[ne]; var envB = new double[ne];
        {
            var hmA = new double[ne]; var hmB = new double[ne]; double peakB = 0, headA = 0, headB = 0; int srWas = Snd.SR, ms1 = Math.Max(1, sr / 1000); Snd.SR = sr; var hpf = new Svf(); hpf.Set(1500, 0.707); Snd.SR = srWas;
            for (int f = 0; f < ne; f++)
            {
                double pa = 0, pb = 0;
                for (int i = 0; i < hop; i++)
                {
                    double v = m[f * hop + i]; hpf.Tick(v); double a = Math.Abs(v), b = Math.Abs(hpf.High); if (a > pa) pa = a; if (b > pb) pb = b;
                    if (f == 0 && i < ms1) { headA = pa; headB = pb; }      // the level of the very first millisecond
                }
                hmA[f] = pa; hmB[f] = pb; if (pb > peakB) peakB = pb;
            }
            headA = 20 * Math.Log10(headA + 1e-9); headB = 20 * Math.Log10(headB + 1e-9);
            for (int f = 0; f < ne; f++) { double pa = 0, pb = 0; for (int j = Math.Max(0, f - 5); j <= f; j++) { if (hmA[j] > pa) pa = hmA[j]; if (hmB[j] > pb) pb = hmB[j]; } envA[f] = 20 * Math.Log10(pa + 1e-9); envB[f] = 20 * Math.Log10(pb + 1e-9); }
            double floorA = Snd.ToDb(peak) - 40, floorB = Math.Max(Snd.ToDb(peak) - 46, Snd.ToDb(peakB) - 30); int onsets = 0, last = -100;
            for (int f = 0; f < ne; f++)
            {
                // a sound that begins with its attack (no lead-in) is compared with its own first millisecond
                double wasA = f >= 2 ? envA[f - 2] : headA, wasB = f >= 2 ? envB[f - 2] : headB;
                bool hitA = envA[f] > floorA && envA[f] - wasA > 8, hitB = envB[f] > floorB && envB[f] - wasB > 8;
                if ((hitA || hitB) && f - last > 6) { onsets++; last = f; }
            }
            s.OnsetsPerSec = s.Duration > 0 ? onsets / s.Duration : 0;
        }

        // Pitch: normalised autocorrelation on the loudest frames (20..1200 Hz), median over those frames. Only a
        // lag where the correlation climbs back out of a real dip counts as a period, so the smooth start of the
        // curve (every low-passed sound correlates with itself a few samples later) is never mistaken for a pitch.
        // 0 Hz / voicing 0 = nothing periodic found (noise, or lower than 20 Hz).
        int PW = Math.Min(n, Math.Max(4096, sr / 5)); var cands = new List<double[]>();
        for (int o = 0; o + PW <= n; o += PW / 2) { double e = 0; for (int i = 0; i < PW; i++) e += m[o + i] * m[o + i]; cands.Add(new[] { e, o }); }
        cands.Sort((a, b) => b[0].CompareTo(a[0])); var pitches = new List<double>(); var voic = new List<double>();
        int minLag = Math.Max(2, sr / 1200), maxLag = Math.Min(PW / 2 - 2, sr / 20), span = PW - maxLag - 1;
        for (int c = 0; c < Math.Min(7, cands.Count) && maxLag > minLag + 2; c++)
        {
            int o = (int)cands[c][1]; double e0s = 0; for (int i = 0; i < span; i++) e0s += m[o + i] * m[o + i];
            if (e0s < 1e-9) continue;
            var ac = new double[maxLag + 2];
            for (int lag = 1; lag <= maxLag + 1; lag++) { double ab = 0, bb = 0; for (int i = 0; i < span; i++) { double v = m[o + i + lag]; ab += m[o + i] * v; bb += v * v; } ac[lag] = ab / Math.Sqrt(e0s * bb + 1e-20); }
            double lowest = 1, best = 0; int bestLag = 0, firstLag = 0; var peaks = new List<int>();
            for (int lag = 1; lag <= maxLag; lag++)
            {
                if (ac[lag] < lowest) lowest = ac[lag];
                if (lag < minLag || lag < 2) continue;
                if (ac[lag] >= ac[lag - 1] && ac[lag] >= ac[lag + 1] && ac[lag] - lowest >= 0.15) { peaks.Add(lag); if (ac[lag] > best) { best = ac[lag]; bestLag = lag; } }
            }
            if (bestLag == 0) continue;
            // prefer the shortest period that is nearly as good (avoids octave-down errors)
            foreach (int lag in peaks) if (ac[lag] > best * 0.9) { firstLag = lag; break; }
            // parabolic refinement of the peak position
            double y0 = ac[firstLag - 1], y1 = ac[firstLag], y2 = ac[firstLag + 1], den2 = y0 - 2 * y1 + y2, shift = Math.Abs(den2) > 1e-12 ? 0.5 * (y0 - y2) / den2 : 0;
            if (shift > 0.5) shift = 0.5; if (shift < -0.5) shift = -0.5;
            pitches.Add(sr / (firstLag + shift)); voic.Add(ac[firstLag]);
        }
        if (pitches.Count > 0) { pitches.Sort(); voic.Sort(); s.PitchHz = pitches[pitches.Count / 2]; s.Voicing = voic[voic.Count / 2]; }
        return s;
    }
}
'@

# ---------------------------------------------------------------------------------------------- compile (cached library)
if (-not ('Snd' -as [type])) {
    $OsToolkitDll = $null
    try {
        $sha = [System.Security.Cryptography.SHA1]::Create()
        $hash = ([System.BitConverter]::ToString($sha.ComputeHash([System.Text.Encoding]::UTF8.GetBytes($OsToolkitSource))) -replace '-', '').Substring(0, 12)
        $cacheDir = Join-Path $env:TEMP 'OpenSeasAudio'
        New-Item -ItemType Directory -Force $cacheDir | Out-Null
        $dll = Join-Path $cacheDir "AnomalyToolkit_$hash.dll"
        if (-not (Test-Path $dll)) {
            Get-ChildItem $cacheDir -Filter 'AnomalyToolkit_*.dll' -ErrorAction SilentlyContinue | ForEach-Object { try { Remove-Item $_.FullName -Force -ErrorAction Stop } catch { } }
            Add-Type -TypeDefinition $OsToolkitSource -Language CSharp -OutputAssembly $dll -OutputType Library -IgnoreWarnings
        }
        Add-Type -Path $dll
        $OsToolkitDll = $dll      # recipe scripts: Add-Type -TypeDefinition $myCs -ReferencedAssemblies $OsToolkitDll
    }
    catch {
        if (-not ('Snd' -as [type])) { Add-Type -TypeDefinition $OsToolkitSource -Language CSharp -IgnoreWarnings }   # in-memory fallback
    }
}

# ---------------------------------------------------------------------------------------------- PowerShell helpers
function Use-OsRate {
    <# Sets the sample rate (22050..44100) for everything built afterwards. 22050: deep/dull things; 32000: default;
       44100: clicks, chitter, sibilance. #>
    param([Parameter(Mandatory)][int]$Rate)
    [Snd]::SetRate($Rate)
}

function Save-OsWav {
    <# Masters and writes a buffer as 16-bit PCM, returns its measured stats.
       One-shot (default): DC and subsonics (< 20 Hz) removed, silence trimmed, peak-normalised to -Peak (0.89),
       1 ms / tail fades (a sound that starts on its attack gets 2 ms of silence in front instead of a faded attack).
       -Loop: nothing trimmed or faded (the seam must survive); level set by -RmsDb (default -20) with a soft ceiling.
       -RmsDb on a one-shot: loudness-match by RMS instead of peak (use for a set that must sit at one level).
       -Right: a second buffer makes the file stereo (left = -Samples). -Raw: write exactly what was passed. #>
    param(
        [Parameter(Mandatory)][string]$Path,
        [Parameter(Mandatory)][double[]]$Samples,
        [double[]]$Right,
        [switch]$Loop,
        [double]$Peak = 0.89,
        [double]$RmsDb = [double]::NaN,
        [switch]$Raw
    )
    $l = $Samples; $r = $Right
    if (-not $Raw) {
        if ($r -and $Loop) {
            # stereo loop: nothing trimmed; both sides get ONE gain (from their combined RMS) so the image survives
            if ([double]::IsNaN($RmsDb)) { $RmsDb = -20 }
            $l = [Snd]::MasterLoop($l, 0, 8); $r = [Snd]::MasterLoop($r, 0, 8)
            $rms = [Math]::Sqrt(([Math]::Pow([Snd]::RmsOf($l), 2) + [Math]::Pow([Snd]::RmsOf($r), 2)) / 2)
            $g = [double]([Snd]::Db($RmsDb) / [Math]::Max($rms, 1e-12))
            $l = [Snd]::Limit([Snd]::Mul($l, $g), 0.93); $r = [Snd]::Limit([Snd]::Mul($r, $g), 0.93)
        }
        elseif ($r) { $st = [Snd]::MasterStereo($l, $r, $Peak, $RmsDb); $l = $st[0]; $r = $st[1] }
        elseif ($Loop) { if ([double]::IsNaN($RmsDb)) { $RmsDb = -20 }; $l = [Snd]::MasterLoop($l, $RmsDb, 0.93) }
        elseif (-not [double]::IsNaN($RmsDb)) { $l = [Snd]::MasterRms($l, $RmsDb, 0.93) }
        else { $l = [Snd]::Master($l, $Peak) }
    }
    if ($r) { [Wav]::WriteStereo($Path, $l, $r) } else { [Wav]::Write($Path, $l) }
    [Wav]::Analyze($Path)
}

function Get-OsWavStats {
    <# Measures a .wav: peak, RMS, DC, clipping, centroid, rolloff, band shares, pitch, onsets, activity, silence, loop seam. #>
    param([Parameter(Mandatory, ValueFromPipeline, ValueFromPipelineByPropertyName)][Alias('FullName')][string]$Path)
    process { [Wav]::Analyze($Path) }
}

function Test-OsWav {
    <# The stand-in for listening: checks one file against sanity rules and optional expectations, returns an object
       with Ok and Problems. Rules: PCM 16-bit, 22.05-44.1 kHz, mono/stereo; no samples at full scale; |DC| < 0.01;
       peak -MinPeakDb..-0.4 dBFS (default -8 for one-shots, -18 for loops: beds are meant to be quiet); RMS within
       -MinRmsDb..-MaxRmsDb; one-shots start/end near zero with < 0.1 s lead-in and < 0.35 s dead tail; loops (-Loop)
       have a seam no rougher than the sound itself, the same level either side of it and no silent gap.
       Expectations are optional ranges: -MinSec/-MaxSec, -MinCentroid/-MaxCentroid (Hz, "air"), -MinRolloff/-MaxRolloff
       (Hz, where 85% of the energy sits), -MinPeakHz/-MaxPeakHz (Hz, the strongest spectral line), -MinPitch/-MaxPitch (Hz; 0 = no pitch found), -MinVoicing/-MaxVoicing (0..1),
       -MinOnsets/-MaxOnsets (per second), -MinActive (0..1), -MinLow/-MaxLow/-MinHigh/-MaxHigh (energy shares 0..1),
       -MaxCorr (stereo files: left/right correlation, 1 = mono, 0 = fully decorrelated). #>
    param(
        [Parameter(Mandatory)][string]$Path,
        [switch]$Loop,
        [double]$MinSec = 0.03, [double]$MaxSec = 60,
        [double]$MinPeakDb = [double]::NaN,
        [double]$MinRmsDb = -36, [double]$MaxRmsDb = -8,
        [double]$MinCentroid = 0, [double]$MaxCentroid = 1e9,
        [double]$MinRolloff = 0, [double]$MaxRolloff = 1e9,
        [double]$MinPeakHz = 0, [double]$MaxPeakHz = 1e9,
        [double]$MinPitch = 0, [double]$MaxPitch = 1e9,
        [double]$MinVoicing = 0, [double]$MaxVoicing = 1.01,
        [double]$MinOnsets = 0, [double]$MaxOnsets = 1e9,
        [double]$MinActive = 0, [double]$MinLow = 0, [double]$MaxLow = 1.01, [double]$MinHigh = 0, [double]$MaxHigh = 1.01,
        [double]$MaxCorr = 1.01
    )
    $s = [Wav]::Analyze($Path); $p = New-Object System.Collections.Generic.List[string]
    if ($s.Bits -ne 16) { $p.Add("bits=$($s.Bits) (want 16)") }
    if ($s.SampleRate -lt 22050 -or $s.SampleRate -gt 44100) { $p.Add("rate=$($s.SampleRate)") }
    if ($s.Channels -lt 1 -or $s.Channels -gt 2) { $p.Add("channels=$($s.Channels)") }
    if ($s.Clipped -gt 0) { $p.Add("clipped=$($s.Clipped)") }
    if ([Math]::Abs($s.Dc) -gt 0.01) { $p.Add(('dc={0:F4}' -f $s.Dc)) }
    if ([double]::IsNaN($MinPeakDb)) { $MinPeakDb = $(if ($Loop) { -18 } else { -8 }) }
    if ($s.PeakDb -lt $MinPeakDb -or $s.PeakDb -gt -0.4) { $p.Add(('peak={0:F1}dB (want {1}..-0.4)' -f $s.PeakDb, $MinPeakDb)) }
    if ($s.RmsDb -lt $MinRmsDb -or $s.RmsDb -gt $MaxRmsDb) { $p.Add(('rms={0:F1}dB (want {1}..{2})' -f $s.RmsDb, $MinRmsDb, $MaxRmsDb)) }
    if ($s.Duration -lt $MinSec -or $s.Duration -gt $MaxSec) { $p.Add(('dur={0:F2}s (want {1}..{2})' -f $s.Duration, $MinSec, $MaxSec)) }
    if ($s.Centroid -lt $MinCentroid -or $s.Centroid -gt $MaxCentroid) { $p.Add(('centroid={0:F0}Hz (want {1}..{2})' -f $s.Centroid, $MinCentroid, $MaxCentroid)) }
    if ($s.Rolloff -lt $MinRolloff -or $s.Rolloff -gt $MaxRolloff) { $p.Add(('rolloff={0:F0}Hz (want {1}..{2})' -f $s.Rolloff, $MinRolloff, $MaxRolloff)) }
    if ($s.PeakHz -lt $MinPeakHz -or $s.PeakHz -gt $MaxPeakHz) { $p.Add(('strongest line={0:F0}Hz (want {1}..{2})' -f $s.PeakHz, $MinPeakHz, $MaxPeakHz)) }
    if ($s.PitchHz -lt $MinPitch -or $s.PitchHz -gt $MaxPitch) { $p.Add(('pitch={0:F0}Hz (want {1}..{2})' -f $s.PitchHz, $MinPitch, $MaxPitch)) }
    if ($s.Voicing -lt $MinVoicing -or $s.Voicing -gt $MaxVoicing) { $p.Add(('voicing={0:F2} (want {1}..{2})' -f $s.Voicing, $MinVoicing, $MaxVoicing)) }
    if ($s.OnsetsPerSec -lt $MinOnsets -or $s.OnsetsPerSec -gt $MaxOnsets) { $p.Add(('onsets={0:F1}/s (want {1}..{2})' -f $s.OnsetsPerSec, $MinOnsets, $MaxOnsets)) }
    if ($s.ActiveFrac -lt $MinActive) { $p.Add(('active={0:F2} (want >= {1})' -f $s.ActiveFrac, $MinActive)) }
    if ($s.LowFrac -lt $MinLow -or $s.LowFrac -gt $MaxLow) { $p.Add(('low={0:F3} (want {1}..{2})' -f $s.LowFrac, $MinLow, $MaxLow)) }
    if ($s.HighFrac -lt $MinHigh -or $s.HighFrac -gt $MaxHigh) { $p.Add(('high={0:F3} (want {1}..{2})' -f $s.HighFrac, $MinHigh, $MaxHigh)) }
    if ($s.StereoCorr -gt $MaxCorr) { $p.Add(('stereo correlation={0:F2} (want <= {1})' -f $s.StereoCorr, $MaxCorr)) }
    if ($Loop) {
        if ($s.LoopSeamRel -gt 1.5 -and $s.LoopSeam -gt 0.004) { $p.Add(('loop seam jump={0:F3} of peak, {1:F1}x the largest step inside the file' -f $s.LoopSeam, $s.LoopSeamRel)) }
        if ([Math]::Abs($s.LoopEnvDb) -gt 12) { $p.Add(('loop level step={0:F1}dB across the seam' -f $s.LoopEnvDb)) }
        if ($s.HeadSilence -gt 0.25 -or $s.TailSilence -gt 0.25) { $p.Add(('loop has a silent gap at the seam ({0:F2}s + {1:F2}s)' -f $s.TailSilence, $s.HeadSilence)) }
    }
    else {
        if ($s.FirstAbs -gt 0.03) { $p.Add(('starts at {0:F3} (click)' -f $s.FirstAbs)) }
        if ($s.LastAbs -gt 0.03) { $p.Add(('ends at {0:F3} (click)' -f $s.LastAbs)) }
        if ($s.HeadSilence -gt 0.1) { $p.Add(('lead-in silence {0:F2}s' -f $s.HeadSilence)) }
        if ($s.TailSilence -gt 0.35) { $p.Add(('dead tail {0:F2}s' -f $s.TailSilence)) }
    }
    [pscustomobject]@{
        File = $s.File; Ok = ($p.Count -eq 0); Problems = ($p -join '; ')
        Sec = [Math]::Round($s.Duration, 2); Rate = $s.SampleRate; Ch = $s.Channels
        PeakDb = [Math]::Round($s.PeakDb, 1); RmsDb = [Math]::Round($s.RmsDb, 1); Crest = [Math]::Round($s.CrestDb, 1)
        Dc = [Math]::Round($s.Dc, 5); Clipped = $s.Clipped; Centroid = [Math]::Round($s.Centroid); Rolloff = [Math]::Round($s.Rolloff); PeakHz = [Math]::Round($s.PeakHz)
        Low = [Math]::Round($s.LowFrac, 2); Mid = [Math]::Round($s.MidFrac, 2); High = [Math]::Round($s.HighFrac, 2)
        Pitch = [Math]::Round($s.PitchHz); Voicing = [Math]::Round($s.Voicing, 2); Onsets = [Math]::Round($s.OnsetsPerSec, 1)
        Active = [Math]::Round($s.ActiveFrac, 2); Head = [Math]::Round($s.HeadSilence, 3); Tail = [Math]::Round($s.TailSilence, 3)
        Seam = [Math]::Round($s.LoopSeam, 3); SeamRel = [Math]::Round($s.LoopSeamRel, 2); SeamDb = [Math]::Round($s.LoopEnvDb, 1); Corr = [Math]::Round($s.StereoCorr, 2)
    }
}

function New-OsVariants {
    <# Writes <Name>1..<Name>N.wav into -Dir, one per variant, and tests each one. -Recipe gets ($rng, $index) and
       returns a double[] (mono) - or a 2-element array of double[] for stereo. Every variant has its own seed
       (-Seed + 7919 * index), so a set is reproducible and adding variants never changes the earlier ones.
         New-OsVariants -Dir $out -Name 'Call' -Count 3 -Seed 100 -Recipe { param($rng, $i) [Vox]::Moan($rng, 4 + $i, 70, 0.65) } -Expect @{ MaxCentroid = 900 }
       -Expect is a hashtable of Test-OsWav parameters; -Save is a hashtable of Save-OsWav parameters (Peak, RmsDb). #>
    param(
        [Parameter(Mandatory)][string]$Dir,
        [Parameter(Mandatory)][string]$Name,
        [int]$Count = 3,
        [int]$Seed = 1,
        [Parameter(Mandatory)][scriptblock]$Recipe,
        [switch]$Loop,
        [hashtable]$Expect = @{},
        [hashtable]$Save = @{}
    )
    New-Item -ItemType Directory -Force $Dir | Out-Null
    for ($i = 1; $i -le $Count; $i++) {
        $rng = New-Object Rng ($Seed + 7919 * $i)
        $buf = & $Recipe $rng $i
        $path = Join-Path $Dir ("{0}{1}.wav" -f $Name, $(if ($Count -gt 1) { $i } else { '' }))
        $sv = @{} + $Save
        if ($buf.Count -eq 2 -and $buf[0] -is [double[]]) { [void](Save-OsWav -Path $path -Samples $buf[0] -Right $buf[1] -Loop:$Loop @sv) }
        else { [void](Save-OsWav -Path $path -Samples ([double[]]$buf) -Loop:$Loop @sv) }
        $ex = @{} + $Expect
        Test-OsWav -Path $path -Loop:$Loop @ex
    }
}

function Show-OsReport {
    <# Analyses every .wav under -Dir (sanity rules only) and prints one line per file. #>
    param([Parameter(Mandatory)][string]$Dir, [string]$LoopPattern = 'Loop|Bed|Ambien')
    Get-ChildItem $Dir -Recurse -Filter *.wav | Sort-Object FullName | ForEach-Object { Test-OsWav -Path $_.FullName -Loop:($_.BaseName -match $LoopPattern) } |
        Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Centroid, Rolloff, Pitch, Voicing, Onsets, Active, Problems -AutoSize
}

function New-OsSoundDefXml {
    <# Emits the <SoundDef> for a set of clips in this mod's style.
         New-OsSoundDefXml -DefName OS_Anom_Gnawer_Call -ClipFolder OpenSeas/Anomalies/Gnawer/Call -Volume 35,45 -Dist 8,55
         New-OsSoundDefXml -DefName OS_Anom_Gnawer_Chew -Clips OpenSeas/Anomalies/Gnawer/ChewLoop1 -Sustain -Volume 30 -Dist 4,40
         New-OsSoundDefXml -DefName OS_Anom_Gnawer_Drips -ClipFolder OpenSeas/Anomalies/Gnawer/Drip -Sustain -Interval 0.4,2.5 -Volume 10,16
       -OnCamera: not positional (stingers, map-wide events). -Sustain: a sustainer SoundDef that loops ONE seamless
       clip; with -Interval a,b it instead plays the grains one after another with a..b seconds of real time between
       them (negative = overlap). -RandomStart: each instance starts somewhere else in the loop (several pawns with the
       same loop do not phase-lock). Volumes are 0..100 (see the brief: 10..25 is a vanilla creature call). #>
    param(
        [Parameter(Mandatory)][string]$DefName,
        [string]$ClipFolder,
        [string[]]$Clips,
        [double[]]$Volume = @(40, 50),
        [double[]]$Pitch = @(0.94, 1.06),
        [double[]]$Dist = @(10, 60),
        [int]$MaxVoices = 2,
        [switch]$OnCamera,
        [switch]$Sustain,
        [double[]]$Interval,
        [switch]$RandomStart,
        [double]$FadeOut = 0.6
    )
    $v0 = $Volume[0]; $v1 = $Volume[$Volume.Length - 1]; $p0 = $Pitch[0]; $p1 = $Pitch[$Pitch.Length - 1]; $d0 = $Dist[0]; $d1 = $Dist[$Dist.Length - 1]
    $sb = New-Object System.Text.StringBuilder
    [void]$sb.AppendLine('  <SoundDef>')
    [void]$sb.AppendLine("    <defName>$DefName</defName>")
    if ($Sustain) { [void]$sb.AppendLine('    <sustain>true</sustain>') }
    [void]$sb.AppendLine('    <context>MapOnly</context>')
    [void]$sb.AppendLine("    <maxVoices>$MaxVoices</maxVoices>")
    if ($Sustain) { [void]$sb.AppendLine('    <priorityMode>PrioritizeNearest</priorityMode>'); [void]$sb.AppendLine("    <sustainFadeoutTime>$FadeOut</sustainFadeoutTime>") }
    [void]$sb.AppendLine('    <subSounds>')
    [void]$sb.AppendLine('      <li>')
    if ($OnCamera) { [void]$sb.AppendLine('        <onCamera>true</onCamera>') }
    if ($Sustain) { [void]$sb.AppendLine('        <muteWhenPaused>true</muteWhenPaused>') }
    [void]$sb.AppendLine('        <grains>')
    if ($ClipFolder) { [void]$sb.AppendLine("          <li Class=`"AudioGrain_Folder`"><clipFolderPath>$ClipFolder</clipFolderPath></li>") }
    foreach ($c in $Clips) { [void]$sb.AppendLine("          <li Class=`"AudioGrain_Clip`"><clipPath>$c</clipPath></li>") }
    [void]$sb.AppendLine('        </grains>')
    [void]$sb.AppendLine("        <volumeRange><min>$v0</min><max>$v1</max></volumeRange>")
    [void]$sb.AppendLine("        <pitchRange><min>$p0</min><max>$p1</max></pitchRange>")
    if (-not $OnCamera) { [void]$sb.AppendLine("        <distRange><min>$d0</min><max>$d1</max></distRange>") }
    if ($Sustain -and $Interval) {
        $i0 = $Interval[0]; $i1 = $Interval[$Interval.Length - 1]
        [void]$sb.AppendLine('        <sustainLoop>false</sustainLoop>')
        [void]$sb.AppendLine("        <sustainIntervalRange><min>$i0</min><max>$i1</max></sustainIntervalRange>")
        [void]$sb.AppendLine('        <repeatMode>NeverTwice</repeatMode>')
    }
    elseif ($Sustain) {
        [void]$sb.AppendLine('        <sustainAttack>0.4</sustainAttack>'); [void]$sb.AppendLine('        <sustainSkipFirstAttack>false</sustainSkipFirstAttack>')
        if ($RandomStart) { [void]$sb.AppendLine('        <randomStartPoint>true</randomStartPoint>') }
    }
    else { [void]$sb.AppendLine('        <repeatMode>NeverTwice</repeatMode>') }
    [void]$sb.AppendLine('      </li>')
    [void]$sb.AppendLine('    </subSounds>')
    [void]$sb.Append('  </SoundDef>')
    $sb.ToString()
}
