# Generates the parry clash sounds (run once; not part of the mod DLL):
#   powershell -ExecutionPolicy Bypass -File ParryAudio.ps1 <outDir>
# A blade-on-blade clash: a bright noise strike, then a ring of inharmonic metal partials (the higher ones die
# fastest), a short scrape, and a little beating shimmer. Three variants.
param([string]$Out = ".")
Add-Type -TypeDefinition @'
using System;
using System.IO;
public static class ParryAudio
{
    const int SR = 44100;
    public static void Make(string path, int seed)
    {
        var rnd = new Random(seed);
        double len = 1.1;
        int n = (int)(SR * len);
        var y = new double[n];
        double f0 = 610 + rnd.NextDouble() * 140;
        double[] ratio = { 1.0, 2.32, 2.76, 4.07, 5.40, 6.79, 8.93, 11.3 };
        double[] amp = { 0.55, 0.32, 0.42, 0.26, 0.30, 0.18, 0.16, 0.10 };
        double[] dec = { 2.6, 3.4, 4.0, 6.0, 7.5, 10, 13, 18 };
        double[] ph = new double[ratio.Length];
        double[] det = new double[ratio.Length];
        for (int k = 0; k < ratio.Length; k++) { ph[k] = rnd.NextDouble() * 6.283; det[k] = 1 + (rnd.NextDouble() - 0.5) * 0.004; }
        double lp = 0, hp = 0, prev = 0;
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR;
            double s = 0;
            for (int k = 0; k < ratio.Length; k++)
            {
                double f = f0 * ratio[k];
                double beat = 1 + 0.25 * Math.Sin(2 * Math.PI * (3 + k) * t);           // shimmer
                s += amp[k] * beat * Math.Exp(-dec[k] * t) * Math.Sin(2 * Math.PI * f * det[k] * t + ph[k]);
            }
            // The strike: a very short burst of bright noise.
            double w = rnd.NextDouble() * 2 - 1;
            hp = 0.6 * (hp + w - prev); prev = w;                                         // high-passed noise
            double strike = hp * Math.Exp(-t / 0.012) * 1.6;
            // The scrape: band-limited noise sliding for a moment after the hit.
            lp += 0.25 * (w - lp);
            double scrape = (w - lp) * 0.22 * Math.Exp(-Math.Pow((t - 0.06) / 0.05, 2));
            double attack = Math.Min(1, t / 0.0008);
            y[i] = attack * (s * 0.8 + strike + scrape);
        }
        // Normalize, soft-clip, fade the tail.
        double peak = 1e-9;
        foreach (double v in y) peak = Math.Max(peak, Math.Abs(v));
        var pcm = new short[n];
        for (int i = 0; i < n; i++)
        {
            double v = Math.Tanh(y[i] / peak * 1.3) / Math.Tanh(1.3) * 0.92;
            double tail = Math.Min(1, (n - i) / (SR * 0.05));
            pcm[i] = (short)(v * tail * 32767);
        }
        using (var bw = new BinaryWriter(File.Create(path)))
        {
            bw.Write(new[] { 'R', 'I', 'F', 'F' }); bw.Write(36 + n * 2); bw.Write(new[] { 'W', 'A', 'V', 'E' });
            bw.Write(new[] { 'f', 'm', 't', ' ' }); bw.Write(16); bw.Write((short)1); bw.Write((short)1);
            bw.Write(SR); bw.Write(SR * 2); bw.Write((short)2); bw.Write((short)16);
            bw.Write(new[] { 'd', 'a', 't', 'a' }); bw.Write(n * 2);
            foreach (short v in pcm) bw.Write(v);
        }
    }
}
'@
New-Item -ItemType Directory -Force $Out | Out-Null
for ($i = 1; $i -le 3; $i++) { [ParryAudio]::Make((Join-Path $Out "Clash$i.wav"), 40 + $i) }
"done"
