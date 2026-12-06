# Generates the tsunami's roar (run once; not part of the mod DLL):
#   powershell -ExecutionPolicy Bypass -File TsunamiAudio.ps1 <outDir>
# A wall of breaking water: a deep sub rumble that swells and recedes, a broad roaring wash on top, and the crackle
# and hiss of the crest tearing itself apart. Two variants, ~6 s each.
param([string]$Out = ".")
Add-Type -TypeDefinition @'
using System;
using System.IO;
public static class TsunamiAudio
{
    const int SR = 32000;
    public static void Make(string path, int seed)
    {
        var rnd = new Random(seed);
        double len = 6.0;
        int n = (int)(SR * len);
        var L = new double[n]; var R = new double[n];
        double b1 = 0, b2 = 0, l1 = 0, l2 = 0, r1 = 0, r2 = 0, pl = 0, pr = 0, hl = 0, hr = 0;
        double sw = 0.7 + rnd.NextDouble() * 0.6;
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)SR;
            double env = Math.Min(1, t / 0.9) * Math.Min(1, (len - t) / 1.6);
            double swell = 0.65 + 0.35 * Math.Sin(2 * Math.PI * t / (3.2 * sw) - 1.2);
            // Sub rumble: brown noise, heavily low-passed.
            double w = rnd.NextDouble() * 2 - 1;
            b1 += (w - b1) * 0.004; b2 += (b1 - b2) * 0.01;
            double rumble = b2 * 38 * (0.8 + 0.2 * Math.Sin(2 * Math.PI * 0.7 * t));
            // Roaring wash: band noise per channel.
            double wl = rnd.NextDouble() * 2 - 1, wr = rnd.NextDouble() * 2 - 1;
            l1 += (wl - l1) * 0.12; l2 += (l1 - l2) * 0.12;
            r1 += (wr - r1) * 0.12; r2 += (r1 - r2) * 0.12;
            double washL = (l1 - l2) * 3.2, washR = (r1 - r2) * 3.2;
            // Crackle: bursts of high-passed noise as the crest breaks.
            hl = 0.7 * (hl + wl - pl); pl = wl;
            hr = 0.7 * (hr + wr - pr); pr = wr;
            double crack = rnd.NextDouble() < 0.0009 ? 1 : 0;
            double burst = 0.18 + 0.5 * Math.Pow(Math.Abs(Math.Sin(2 * Math.PI * t * 1.7 + Math.Sin(t * 3))), 6);
            L[i] = env * (rumble * swell + washL * swell * 0.9 + hl * burst * 0.22 + crack * (rnd.NextDouble() - 0.5));
            R[i] = env * (rumble * swell + washR * swell * 0.9 + hr * burst * 0.22 + crack * (rnd.NextDouble() - 0.5));
        }
        double peak = 1e-9;
        for (int i = 0; i < n; i++) peak = Math.Max(peak, Math.Max(Math.Abs(L[i]), Math.Abs(R[i])));
        using (var bw = new BinaryWriter(File.Create(path)))
        {
            bw.Write(new[] { 'R', 'I', 'F', 'F' }); bw.Write(36 + n * 4); bw.Write(new[] { 'W', 'A', 'V', 'E' });
            bw.Write(new[] { 'f', 'm', 't', ' ' }); bw.Write(16); bw.Write((short)1); bw.Write((short)2);
            bw.Write(SR); bw.Write(SR * 4); bw.Write((short)4); bw.Write((short)16);
            bw.Write(new[] { 'd', 'a', 't', 'a' }); bw.Write(n * 4);
            for (int i = 0; i < n; i++)
            {
                bw.Write((short)(Math.Tanh(L[i] / peak * 1.6) / Math.Tanh(1.6) * 0.9 * 32767));
                bw.Write((short)(Math.Tanh(R[i] / peak * 1.6) / Math.Tanh(1.6) * 0.9 * 32767));
            }
        }
    }
}
'@
New-Item -ItemType Directory -Force $Out | Out-Null
for ($i = 1; $i -le 2; $i++) { [TsunamiAudio]::Make((Join-Path $Out "Roar$i.wav"), 70 + $i) }
"done"
