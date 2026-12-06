# Generates the storm gull's sounds (run once; not part of the mod DLL):
#   powershell -ExecutionPolicy Bypass -File GullAudio.ps1 <outDir>
# Cry1-3: a gull's long call, from a throat the size of a boat. Each is a run of falling "kyow" notes: a buzzy
# harmonic source swept downward, through two nasal formants, with a rasp on it and an echo off the water.
# Wings1-2: one great wingbeat, or two: a low swell of wind with the air snapping at the end of the stroke.
param([string]$Out = ".")
Add-Type -TypeDefinition @'
using System;
using System.IO;
public static class GullAudio
{
    const int SR = 44100;

    class Band
    {
        double b0, b2, a1, a2, x1, x2, y1, y2;
        public Band(double f, double q)
        {
            double w = 2 * Math.PI * f / SR, al = Math.Sin(w) / (2 * q), a0 = 1 + al;
            b0 = al / a0; b2 = -al / a0; a1 = -2 * Math.Cos(w) / a0; a2 = (1 - al) / a0;
        }
        public double Run(double x)
        {
            double y = b0 * x + b2 * x2 - a1 * y1 - a2 * y2;
            x2 = x1; x1 = x; y2 = y1; y1 = y;
            return y;
        }
    }

    static void Write(string path, double[] y, double gain)
    {
        int n = y.Length;
        double peak = 1e-9;
        foreach (double v in y) peak = Math.Max(peak, Math.Abs(v));
        using (var bw = new BinaryWriter(File.Create(path)))
        {
            bw.Write(new[] { 'R', 'I', 'F', 'F' }); bw.Write(36 + n * 2); bw.Write(new[] { 'W', 'A', 'V', 'E' });
            bw.Write(new[] { 'f', 'm', 't', ' ' }); bw.Write(16); bw.Write((short)1); bw.Write((short)1);
            bw.Write(SR); bw.Write(SR * 2); bw.Write((short)2); bw.Write((short)16);
            bw.Write(new[] { 'd', 'a', 't', 'a' }); bw.Write(n * 2);
            for (int i = 0; i < n; i++)
            {
                double v = Math.Tanh(y[i] / peak * 1.25) / Math.Tanh(1.25) * gain;
                double head = Math.Min(1, i / (SR * 0.004)), tail = Math.Min(1, (n - i) / (SR * 0.08));
                bw.Write((short)(v * head * tail * 32767));
            }
        }
    }

    public static void Cry(string path, int seed)
    {
        var rnd = new Random(seed);
        int notes = 3 + rnd.Next(3);
        double len = 0.5 + notes * 0.36 + 1.1;
        int n = (int)(SR * len);
        var dry = new double[n];
        double top = 400 + rnd.NextDouble() * 70;
        double at = 0.03;
        for (int k = 0; k < notes; k++)
        {
            double dur = (k == 0 ? 0.52 : 0.3) * (0.9 + rnd.NextDouble() * 0.25);
            double f0 = top * (1 - 0.045 * k) * (0.97 + rnd.NextDouble() * 0.06);
            double f1 = f0 * (k == 0 ? 0.6 : 0.68);
            double amp = k == 0 ? 1.0 : 0.85 - 0.07 * k;
            var fa = new Band(1150 + rnd.NextDouble() * 150, 4.5);
            var fb = new Band(2500 + rnd.NextDouble() * 300, 6);
            var fc = new Band(640, 3);
            double ph = 0, lp = 0;
            int i0 = (int)(at * SR), m = (int)(dur * SR);
            for (int i = 0; i < m && i0 + i < n; i++)
            {
                double t = i / (double)m;
                // up a little into the note, then the long fall
                double bend = t < 0.12 ? 0.9 + 0.1 * (t / 0.12) : 1.0;
                double f = (f0 + (f1 - f0) * Math.Pow(t, 0.75)) * bend;
                f *= 1 + 0.012 * Math.Sin(2 * Math.PI * 23 * i / SR);
                ph += f / SR;
                double src = 0;
                for (int h = 1; h <= 18; h++) src += Math.Sin(2 * Math.PI * ph * h) / Math.Pow(h, 0.85);
                double rasp = 1 + 0.42 * Math.Sin(2 * Math.PI * 74 * i / SR) * (0.4 + 0.6 * t);
                double w = rnd.NextDouble() * 2 - 1;
                lp += 0.3 * (w - lp);
                src = src * rasp + (w - lp) * 0.35;
                double v = fa.Run(src) * 1.0 + fb.Run(src) * 0.55 + fc.Run(src) * 0.6 + src * 0.05;
                double env = Math.Min(1, t / 0.05) * Math.Pow(1 - t, 0.55);
                dry[i0 + i] += v * env * amp;
            }
            at += dur + 0.045 + rnd.NextDouble() * 0.03;
        }
        // the echo off the water
        var y = new double[n];
        int[] d = { (int)(SR * 0.113), (int)(SR * 0.197), (int)(SR * 0.331) };
        double[] g = { 0.34, 0.24, 0.16 };
        for (int i = 0; i < n; i++)
        {
            double v = dry[i];
            for (int k = 0; k < d.Length; k++) if (i >= d[k]) v += y[i - d[k]] * g[k];
            y[i] = v;
        }
        Write(path, y, 0.9);
    }

    public static void Wings(string path, int seed, int beats)
    {
        var rnd = new Random(seed);
        double len = 0.35 + beats * 0.62;
        int n = (int)(SR * len);
        var y = new double[n];
        double lp1 = 0, lp2 = 0, hp = 0, prev = 0;
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR;
            double w = rnd.NextDouble() * 2 - 1;
            double env = 0, snap = 0, cut = 0.02;
            for (int b = 0; b < beats; b++)
            {
                double c = 0.3 + b * 0.62, x = (t - c) / 0.17;
                double e = Math.Exp(-x * x) * (b == 0 ? 1.0 : 0.8);
                env += e;
                cut += 0.05 * e;
                double sx = (t - c - 0.16) / 0.022;
                snap += Math.Exp(-sx * sx) * 0.5;
            }
            lp1 += cut * (w - lp1);
            lp2 += cut * (lp1 - lp2);
            hp = 0.7 * (hp + w - prev); prev = w;
            y[i] = lp2 * env * 3.2 + hp * snap * 0.12 + lp1 * env * 0.3;
        }
        Write(path, y, 0.85);
    }
}
'@
New-Item -ItemType Directory -Force $Out | Out-Null
for ($i = 1; $i -le 3; $i++) { [GullAudio]::Cry((Join-Path $Out "Cry$i.wav"), 70 + $i) }
[GullAudio]::Wings((Join-Path $Out "Wings1.wav"), 81, 1)
[GullAudio]::Wings((Join-Path $Out "Wings2.wav"), 82, 2)
"done"
