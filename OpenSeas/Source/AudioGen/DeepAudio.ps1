# What the Driller, the ripsaw and the King of Herrings sound like (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File DeepAudio.ps1
# All of it is made here from nothing (32 kHz, 16-bit, mono), and all of it is heard through water.
#   Sounds\OpenSeas\Driller\  Call (teeth clacking round slowly, far off), Rev (the saw running up), Roar,
#                             Saw (the saw in something), Death (it runs down), Rip and Stop (the ripsaw in the hand).
#   Sounds\OpenSeas\Envoy\    Song (three notes on wet glass), Lash (its body as a whip), Toll (three ticks and a bell).
param([string]$Root = (Join-Path $PSScriptRoot '..\..'))
$ErrorActionPreference = 'Stop'

Add-Type -TypeDefinition @'
using System;
using System.IO;
public static class DeepAudio
{
    const int SR = 32000;
    const double TAU = Math.PI * 2;
    static Random rng = new Random(90417);
    static double Bi() { return rng.NextDouble() * 2 - 1; }
    static double Clamp01(double x) { return x < 0 ? 0 : x > 1 ? 1 : x; }
    static double Lerp(double a, double b, double t) { return a + (b - a) * Clamp01(t); }
    // up over a seconds, held, down over r seconds at the end
    static double Env(double t, double len, double a, double r) { return Math.Min(Clamp01(t / a), Clamp01((len - t) / r)); }

    class Bp
    {
        double low, band, f, q;
        public Bp(double fc, double q_) { Set(fc); q = q_; }
        public void Set(double fc) { f = 2 * Math.Sin(Math.PI * Math.Min(fc, 7000) / SR); }
        public double Step(double x) { low += f * band; double high = x - low - q * band; band += f * high; return band; }
        public double Low { get { return low; } }
    }

    // Teeth going round a blade. rate: teeth a second. bright: how much of it is screech. Each tooth bites and lets go.
    static double[] Saw(double len, Func<double, double> rate, Func<double, double> bright, Func<double, double> amp, double bodyHz, double screechHz)
    {
        int n = (int)(SR * len);
        var y = new double[n];
        double ph = 0, lp = 0;
        var scr = new Bp(screechHz, 0.22); var scr2 = new Bp(screechHz * 1.52, 0.3); var grit = new Bp(bodyHz * 5, 0.7);
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR;
            ph += rate(t) / SR;
            double fr = ph - Math.Floor(ph);
            double e = Math.Exp(-fr * 5.5);
            double w = Bi();
            double b = bright(t);
            double s = (scr.Step(w) + 0.6 * scr2.Step(w)) * e * b * 2.4;
            double g = grit.Step(w) * e * 1.1;
            double eng = (2 * fr - 1) * 0.55 + Math.Sin(TAU * ph * 0.5) * 0.6 + Math.Sin(TAU * bodyHz * t) * 0.25 * e;
            lp += 0.16 * (eng - lp);
            y[i] = (lp + g + s) * amp(t);
        }
        return y;
    }

    // A throat the size of a room.
    static double[] Growl(double len, Func<double, double> hz, Func<double, double> amp, double f1, double f2)
    {
        int n = (int)(SR * len);
        var y = new double[n];
        double ph = 0, drift = 0;
        var a = new Bp(f1, 0.35); var b = new Bp(f2, 0.3); var lo = new Bp(160, 1.2);
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR;
            drift += 0.0015 * (Bi() - drift);
            ph += hz(t) * (1 + drift * 6) / SR;
            double fr = ph - Math.Floor(ph);
            double fr2 = ph * 1.498 - Math.Floor(ph * 1.498);
            double src = (2 * fr - 1) + 0.5 * (2 * fr2 - 1) + 0.25 * Bi();
            src *= 1 + 0.55 * Math.Sin(TAU * 23 * t + 2 * Math.Sin(TAU * 3.1 * t));
            lo.Step(src);
            double v = lo.Low * 0.9 + a.Step(src) * 0.7 + b.Step(src) * 0.35;
            y[i] = Math.Tanh(v * 1.4) * amp(t);
        }
        return y;
    }

    // Noise through a band that moves.
    static double[] Sweep(double len, Func<double, double> fc, double q, Func<double, double> amp)
    {
        int n = (int)(SR * len);
        var y = new double[n];
        var f = new Bp(300, q);
        for (int i = 0; i < n; i++) { double t = i / (double)SR; f.Set(fc(t)); y[i] = f.Step(Bi()) * amp(t); }
        return y;
    }

    // Struck metal or a bell: partials of f0, each dying at its own rate.
    static double[] Struck(double len, double f0, double[] ratio, double[] gain, double[] decay, double beat)
    {
        int n = (int)(SR * len);
        var y = new double[n];
        for (int k = 0; k < ratio.Length; k++)
        {
            double p0 = rng.NextDouble() * TAU, det = 1 + (rng.NextDouble() - 0.5) * 0.003;
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)SR;
                double sh = 1 + beat * Math.Sin(TAU * (0.7 + 0.45 * k) * t + k);
                y[i] += gain[k] * sh * Math.Exp(-decay[k] * t) * Math.Sin(TAU * f0 * ratio[k] * det * t + p0) * Math.Min(1, t / 0.002);
            }
        }
        return y;
    }

    // One sung note on wet glass.
    static double[] Note(double len, double hz, double gain)
    {
        int n = (int)(SR * len);
        var y = new double[n];
        var breath = new Bp(hz, 0.05);
        double ph = 0;
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR;
            double vib = 1 + 0.0045 * Clamp01(t / 0.8) * Math.Sin(TAU * 4.6 * t);
            ph += hz * vib / SR;
            double e = Math.Min(Clamp01(t / 0.45), 1) * Math.Min(1, Math.Exp(-(t - (len - 1.3)) / 0.45));
            double v = Math.Sin(TAU * ph) + 0.16 * Math.Sin(TAU * ph * 2) + 0.05 * Math.Sin(TAU * ph * 3.01) + breath.Step(Bi()) * 0.5;
            y[i] = v * e * gain;
        }
        return y;
    }

    static void Add(double[] into, double[] what, double at, double gain)
    {
        int o = (int)(at * SR);
        for (int i = 0; i < what.Length && o + i < into.Length; i++) if (o + i >= 0) into[o + i] += what[i] * gain;
    }

    static void Echo(double[] y, double delay, double fb, double damp)
    {
        int d = (int)(delay * SR); double lp = 0;
        for (int i = d; i < y.Length; i++) { lp += damp * (y[i - d] - lp); y[i] += lp * fb; }
    }

    // Through water: the top goes, the bottom stays. Then level, a soft ceiling, short fades, and to disk.
    static void Write(string path, double[] y, double cutHz, double drive)
    {
        int n = y.Length;
        double k = 1 - Math.Exp(-TAU * cutHz / SR), a = 0, b = 0, peak = 1e-9;
        for (int i = 0; i < n; i++) { a += k * (y[i] - a); b += k * (a - b); y[i] = b; if (Math.Abs(b) > peak) peak = Math.Abs(b); }
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        using (var bw = new BinaryWriter(File.Create(path)))
        {
            bw.Write(new[] { 'R', 'I', 'F', 'F' }); bw.Write(36 + n * 2); bw.Write(new[] { 'W', 'A', 'V', 'E' });
            bw.Write(new[] { 'f', 'm', 't', ' ' }); bw.Write(16); bw.Write((short)1); bw.Write((short)1);
            bw.Write(SR); bw.Write(SR * 2); bw.Write((short)2); bw.Write((short)16);
            bw.Write(new[] { 'd', 'a', 't', 'a' }); bw.Write(n * 2);
            for (int i = 0; i < n; i++)
            {
                double v = Math.Tanh(y[i] / peak * drive) / Math.Tanh(drive) * 0.93;
                double fade = Math.Min(Math.Min(1, i / (SR * 0.004)), Math.Min(1, (n - 1 - i) / (SR * 0.06)));
                bw.Write((short)(v * fade * 32767));
            }
        }
    }

    public static void Driller(string dir)
    {
        // the call: its teeth going round slowly, somewhere in the rock, and its voice under them
        for (int v = 1; v <= 2; v++)
        {
            double len = 3.6, r0 = v == 1 ? 15 : 11, r1 = v == 1 ? 8 : 17, g0 = v == 1 ? 46 : 52;
            var y = Saw(len, delegate(double t) { return Lerp(r0, r1, t / len); }, delegate(double t) { return 0.18; },
                delegate(double t) { return Env(t, len, 0.5, 1.1); }, 52, 1500);
            Add(y, Growl(len, delegate(double t) { return g0 + 7 * Math.Sin(TAU * 0.21 * t); }, delegate(double t) { return Env(t, len, 0.9, 1.3) * 0.5; }, 240, 640), 0, 1);
            Write(Path.Combine(dir, "Call" + v + ".wav"), y, 1500, 1.5);
        }
        // the saw running up
        for (int v = 1; v <= 2; v++)
        {
            double len = 1.7, top = v == 1 ? 96 : 118, up = v == 1 ? 0.95 : 0.7;
            Func<double, double> rate = delegate(double t) { return t < up ? Lerp(16, top, Math.Pow(t / up, 1.6)) : Lerp(top, 34, (t - up) / (len - up)); };
            var y = Saw(len, rate, delegate(double t) { return 0.15 + 0.75 * Clamp01((rate(t) - 30) / 70); },
                delegate(double t) { return Env(t, len, 0.06, 0.5); }, 60, 2300);
            Write(Path.Combine(dir, "Rev" + v + ".wav"), y, 3400, 1.9);
        }
        // the roar: the throat, and the saw flat out behind it
        for (int v = 1; v <= 2; v++)
        {
            double len = 3.0, a = v == 1 ? 66 : 58, b = v == 1 ? 112 : 96, c = v == 1 ? 50 : 44;
            var y = Growl(len, delegate(double t) { return t < 0.7 ? Lerp(a, b, t / 0.7) : Lerp(b, c, (t - 0.7) / (len - 0.7)); },
                delegate(double t) { return Env(t, len, 0.14, 1.3); }, 360, 1050);
            Add(y, Saw(len, delegate(double t) { return 92 + 9 * Math.Sin(TAU * 5 * t); }, delegate(double t) { return 0.85; },
                delegate(double t) { return Env(t, len, 0.3, 1.5) * 0.42; }, 64, 2500), 0, 1);
            Add(y, Sweep(len, delegate(double t) { return 120 + 60 * Math.Sin(TAU * 0.6 * t); }, 0.8, delegate(double t) { return Env(t, len, 0.2, 1.6) * 0.5; }), 0, 1);
            Write(Path.Combine(dir, "Roar" + v + ".wav"), y, 3200, 2.4);
        }
        // the saw in something: flat out, loaded, with what it is cutting breaking up
        for (int v = 1; v <= 2; v++)
        {
            double len = 1.9, r = v == 1 ? 78 : 66;
            var y = Saw(len, delegate(double t) { return r + 9 * Math.Sin(TAU * 6.3 * t) - 14 * Clamp01(t / len); }, delegate(double t) { return 0.95; },
                delegate(double t) { return Env(t, len, 0.04, 0.5); }, 58, v == 1 ? 2700 : 2200);
            for (int k = 0; k < 7; k++)
            {
                double at = 0.1 + rng.NextDouble() * 1.3, fc = 110 + rng.NextDouble() * 160;
                Add(y, Sweep(0.22, delegate(double t) { return fc; }, 0.9, delegate(double t) { return Math.Exp(-t / 0.05); }), at, 1.6);
            }
            Write(Path.Combine(dir, "Saw" + v + ".wav"), y, 3800, 2.6);
        }
        // it dies: the voice goes down and the teeth run down until they can be counted
        {
            double len = 6.0;
            var y = Growl(len, delegate(double t) { return Lerp(92, 26, Math.Pow(t / len, 0.7)); }, delegate(double t) { return Env(t, len, 0.1, 2.6); }, 300, 820);
            Add(y, Saw(len, delegate(double t) { return 90 * Math.Exp(-t / 1.25) + 2.2; }, delegate(double t) { return 0.8 * Math.Exp(-t / 1.6) + 0.1; },
                delegate(double t) { return Env(t, len, 0.05, 1.2) * 0.6; }, 56, 2300), 0, 1);
            Write(Path.Combine(dir, "Death1.wav"), y, 2600, 2.2);
        }
        // the ripsaw in the hand: smaller, higher, quicker
        for (int v = 1; v <= 2; v++)
        {
            double len = 0.95, top = v == 1 ? 150 : 172;
            Func<double, double> rate = delegate(double t) { return t < 0.22 ? Lerp(58, top, t / 0.22) : t < 0.62 ? top - 12 * Math.Sin(TAU * 7 * t) : Lerp(top, 64, (t - 0.62) / 0.33); };
            var y = Saw(len, rate, delegate(double t) { return 0.75; }, delegate(double t) { return Env(t, len, 0.03, 0.3); }, 118, v == 1 ? 3300 : 3700);
            for (int k = 0; k < 3; k++)
            {
                double at = 0.2 + rng.NextDouble() * 0.4, fc = 240 + rng.NextDouble() * 200;
                Add(y, Sweep(0.14, delegate(double t) { return fc; }, 0.9, delegate(double t) { return Math.Exp(-t / 0.03); }), at, 1.2);
            }
            Write(Path.Combine(dir, "Rip" + v + ".wav"), y, 5200, 2.2);
        }
        // it meets something that will not break
        {
            double len = 0.9;
            var y = Struck(len, 470, new double[] { 1, 2.32, 2.76, 4.07, 5.4, 6.8 }, new double[] { 0.6, 0.4, 0.45, 0.3, 0.25, 0.15 }, new double[] { 7, 9, 11, 15, 19, 24 }, 0.2);
            Add(y, Saw(0.6, delegate(double t) { return 130 * Math.Exp(-t / 0.16) + 6; }, delegate(double t) { return 0.5; }, delegate(double t) { return Math.Exp(-t / 0.2) * 0.8; }, 118, 3300), 0, 1);
            Add(y, Sweep(0.1, delegate(double t) { return 3000; }, 0.9, delegate(double t) { return Math.Exp(-t / 0.008); }), 0, 2.2);
            Write(Path.Combine(dir, "Stop1.wav"), y, 5200, 1.8);
        }
    }

    public static void Envoy(string dir)
    {
        // its song: three or four notes on wet glass, with the sea giving them back
        double[][] tunes = {
            new double[] { 880.0, 698.46, 587.33 },
            new double[] { 587.33, 783.99, 880.0 },
            new double[] { 698.46, 880.0, 783.99, 587.33 } };
        for (int v = 0; v < tunes.Length; v++)
        {
            double step = 1.15, len = tunes[v].Length * step + 3.4;
            var y = new double[(int)(SR * len)];
            for (int k = 0; k < tunes[v].Length; k++)
            {
                Add(y, Note(2.6, tunes[v][k], 1), k * step, 1);
                Add(y, Note(2.6, tunes[v][k] * 0.5, 1), k * step + 0.04, 0.22);
            }
            Add(y, Note(len - 0.3, 146.83, 1), 0, 0.12);
            Echo(y, 0.37, 0.42, 0.35); Echo(y, 0.53, 0.3, 0.25); Echo(y, 0.91, 0.22, 0.18);
            Write(Path.Combine(dir, "Song" + (v + 1) + ".wav"), y, 4200, 1.2);
        }
        // the lash: forty-six cells of fish used as a whip
        for (int v = 1; v <= 2; v++)
        {
            double len = 1.1, crack = v == 1 ? 0.2 : 0.26;
            var y = Sweep(len, delegate(double t) { return 240 * Math.Pow(12, Clamp01(t / crack)); }, 0.5,
                delegate(double t) { return t < crack ? Math.Pow(t / crack, 2.2) : Math.Exp(-(t - crack) / 0.05); });
            Add(y, Sweep(0.08, delegate(double t) { return 3600; }, 0.9, delegate(double t) { return Math.Exp(-t / 0.006); }), crack, 3.2);
            int nt = (int)(SR * 0.6); var thump = new double[nt]; double ph = 0;
            for (int i = 0; i < nt; i++) { double t = i / (double)SR; ph += (38 + 46 * Math.Exp(-t / 0.05)) / SR; thump[i] = Math.Sin(TAU * ph) * Math.Exp(-t / 0.16); }
            Add(y, thump, crack, 1.5);
            for (int k = 0; k < 9; k++)
            {
                double at = crack + 0.08 + rng.NextDouble() * 0.6, f = 500 + rng.NextDouble() * 900;
                int nb = (int)(SR * 0.06); var blip = new double[nb];
                for (int i = 0; i < nb; i++) { double t = i / (double)SR; blip[i] = Math.Sin(TAU * f * (1 + 4 * t) * t) * Math.Sin(Math.PI * i / nb); }
                Add(y, blip, at, 0.18);
            }
            Write(Path.Combine(dir, "Lash" + v + ".wav"), y, 4600, 1.9);
        }
        // the toll: three ticks of a clock, and then the hour
        {
            double len = 7.5;
            var y = new double[(int)(SR * len)];
            for (int k = 0; k < 3; k++)
            {
                var tick = Struck(0.12, 2100, new double[] { 1, 1.47, 2.6 }, new double[] { 0.7, 0.5, 0.3 }, new double[] { 70, 90, 130 }, 0);
                Add(y, tick, k * 0.5, 0.5 + 0.12 * k);
                Add(y, Struck(0.1, 760, new double[] { 1, 2.1 }, new double[] { 0.6, 0.3 }, new double[] { 60, 80 }, 0), k * 0.5 + 0.012, 0.35);
            }
            var bell = Struck(len - 1.5, 98, new double[] { 0.5, 1, 1.19, 1.5, 2, 2.51, 2.66, 3.01, 4.1, 5.43 },
                new double[] { 0.5, 1, 0.75, 0.45, 0.6, 0.3, 0.25, 0.25, 0.15, 0.1 }, new double[] { 0.35, 0.5, 0.7, 0.9, 1.1, 1.6, 1.9, 2.3, 3.2, 4.4 }, 0.12);
            Add(y, bell, 1.5, 1.6);
            Add(y, Sweep(0.5, delegate(double t) { return 90; }, 1.0, delegate(double t) { return Math.Exp(-t / 0.09); }), 1.5, 2.4);
            Echo(y, 0.61, 0.25, 0.3);
            Write(Path.Combine(dir, "Toll1.wav"), y, 3600, 1.5);
        }
    }
}
'@

$snd = Join-Path (Resolve-Path $Root) 'Sounds\OpenSeas'
[DeepAudio]::Driller((Join-Path $snd 'Driller'))
[DeepAudio]::Envoy((Join-Path $snd 'Envoy'))
Get-ChildItem (Join-Path $snd 'Driller'), (Join-Path $snd 'Envoy') | ForEach-Object { '{0,-28} {1,8:N0} bytes' -f ($_.Directory.Name + '\' + $_.Name), $_.Length }
