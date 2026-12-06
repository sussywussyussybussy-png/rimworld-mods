# The Feeder's item art (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File FeederArt.ps1 [-Out <Textures\OpenSeas\Feeder>]
# Writes Tooth.png (128 px): one of its crushing teeth - a broad blunt molar with worn cusps, yellowed and cracked,
# the roots stained dark. (The creature itself is painted at run time by Source\FeederArt.cs.)
param([string]$Out = (Join-Path $PSScriptRoot '..\..\Textures\OpenSeas\Feeder'))
$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Force $Out | Out-Null
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
public static class FeederToothArt
{
    static double S(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }
    static double[] nt;
    static double N(double x, double y)
    {
        int x0 = (int)Math.Floor(x), y0 = (int)Math.Floor(y); double fx = x - x0, fy = y - y0;
        fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
        Func<int, int, double> h = (a, b) => nt[((b & 63) * 64 + (a & 63))];
        double v0 = h(x0, y0) + (h(x0 + 1, y0) - h(x0, y0)) * fx, v1 = h(x0, y0 + 1) + (h(x0 + 1, y0 + 1) - h(x0, y0 + 1)) * fx;
        return v0 + (v1 - v0) * fy;
    }
    static double Fbm(double x, double y) { return N(x, y) * 0.55 + N(x * 2.1 + 7, y * 2.1) * 0.28 + N(x * 4.3, y * 4.3 + 3) * 0.17; }

    // Signed "inside" of the tooth outline in 0..1 coordinates (y down): a broad crown with three worn cusps on
    // top, a waist, two splayed roots below.
    static double Inside(double x, double y)
    {
        double cx = x - 0.5;
        // crown: a squashed rounded box from y 0.16 to 0.6
        double crownW = 0.36 + 0.03 * Math.Sin(y * 9);
        double top = 0.2 - 0.05 * (1 - Math.Abs(Math.Sin(3 * Math.PI * cx))) + 0.06 * S(0.28, 0.42, Math.Abs(cx));   // three worn cusps
        double crown = Math.Min(Math.Min(y - top, 0.62 - y), crownW - Math.Abs(cx) * (1 + 0.6 * S(0.45, 0.62, y)));
        // roots: two tapering prongs from y 0.55 to 0.92
        double r1 = Root(x, y, 0.36, -0.07), r2 = Root(x, y, 0.64, 0.07);
        return Math.Max(crown, Math.Max(r1, r2));
    }
    static double Root(double x, double y, double rx, double lean)
    {
        if (y < 0.5) return -1;
        double t = (y - 0.5) / 0.42;
        double c = rx + lean * t;
        double w = 0.11 * (1 - 0.75 * t);
        return Math.Min(w - Math.Abs(x - c), 0.92 - y);
    }

    public static void Tooth(string path)
    {
        const int W = 128;
        var r = new Random(813); nt = new double[64 * 64]; for (int i = 0; i < nt.Length; i++) nt[i] = r.NextDouble();
        var px = new byte[W * W * 4];
        for (int j = 0; j < W; j++)
            for (int i = 0; i < W; i++)
            {
                double x = (i + 0.5) / W, y = (j + 0.5) / W;
                double d = Inside(x, y);
                double a = S(-0.006, 0.006, d);
                double outline = S(-0.006, 0.004, d) * (1 - S(0.004, 0.02, d));
                double n = Fbm(x * 10, y * 10), n2 = Fbm(x * 30 + 5, y * 30);
                // bone: pale on the worn cusps, yellowing down the crown, stained brown-red into the roots
                double light = 0.5 + 0.5 * S(0.65, 0.2, y) + 0.25 * S(0.02, 0.12, d) - 0.15 * S(0.3, 0.0, x);
                double R = 0.62 * light, G = 0.57 * light, B = 0.44 * light;
                double stain = S(0.5, 0.85, y);
                R = R + (0.34 - R) * stain * 0.75; G = G + (0.18 - G) * stain * 0.75; B = B + (0.13 - B) * stain * 0.75;
                double k = 0.82 + 0.3 * n; R *= k; G *= k; B *= k;
                double pit = S(0.62, 0.72, n2); R *= 1 - 0.25 * pit; G *= 1 - 0.25 * pit; B *= 1 - 0.25 * pit;
                // cracks: two dark lines across the crown
                double c1 = Math.Abs(y - 0.33 - 0.08 * Math.Sin(x * 11) - 0.03 * (n - 0.5));
                double c2 = Math.Abs(x - 0.58 - 0.05 * Math.Sin(y * 13) - 0.04 * (n2 - 0.5));
                double crack = Math.Max(S(0.012, 0.0, c1) * S(0.2, 0.3, x) * S(0.85, 0.7, x), S(0.01, 0.0, c2) * S(0.2, 0.25, y) * S(0.55, 0.45, y));
                R *= 1 - 0.75 * crack; G *= 1 - 0.75 * crack; B *= 1 - 0.75 * crack;
                R = R * (1 - outline) + 0.08 * outline; G = G * (1 - outline) + 0.06 * outline; B = B * (1 - outline) + 0.05 * outline;
                int o = (j * W + i) * 4;
                px[o] = (byte)(Math.Max(0, Math.Min(1, B)) * 255); px[o + 1] = (byte)(Math.Max(0, Math.Min(1, G)) * 255);
                px[o + 2] = (byte)(Math.Max(0, Math.Min(1, R)) * 255); px[o + 3] = (byte)(Math.Max(0, Math.Min(1, a)) * 255);
            }
        var bmp = new Bitmap(W, W, PixelFormat.Format32bppArgb);
        var data = bmp.LockBits(new Rectangle(0, 0, W, W), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        Marshal.Copy(px, 0, data.Scan0, px.Length);
        bmp.UnlockBits(data);
        bmp.Save(path, ImageFormat.Png);
    }
}
'@
[FeederToothArt]::Tooth((Join-Path (Resolve-Path $Out) 'Tooth.png'))
Write-Output ('wrote ' + (Join-Path (Resolve-Path $Out) 'Tooth.png'))
