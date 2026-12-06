# Item art for the Driller and the King of Herrings, and the King's three command icons (run once; not part of the DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File DeepArt.ps1 [-Mod <mod root>] [-Sheet <contact sheet .png>]
# Writes, under Textures\OpenSeas\Items (256 px): DrillerSaw, DrillerTooth, Ripsaw, HerringSilver, KingsCrest, KingsSeal;
# and under Textures\OpenSeas\Abilities (128 px): EnvoyTime, EnvoyLost, EnvoyAhead.
# Vector-painted with System.Drawing at 4x and box-filtered down in premultiplied alpha, as FeederLootArt.ps1 does.
param([string]$Mod = (Join-Path $PSScriptRoot '..\..'), [string]$Sheet = '')
$ErrorActionPreference = 'Stop'
$items = Join-Path $Mod 'Textures\OpenSeas\Items'
$abil = Join-Path $Mod 'Textures\OpenSeas\Abilities'
New-Item -ItemType Directory -Force $items, $abil | Out-Null
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.IO;

public static class DeepArt
{
    const int SS = 4;
    static Graphics g; static Bitmap big; static int size;

    static Color C(int r, int gg, int b) { return Color.FromArgb(255, r, gg, b); }
    static Color A(int a, Color c) { return Color.FromArgb(Math.Max(0, Math.Min(255, a)), c); }
    static readonly Color OL = C(20, 22, 28);
    static readonly Color WHITE = C(255, 255, 255);
    static readonly Color BONE1 = C(214, 212, 198), BONE2 = C(150, 152, 146), BONE3 = C(92, 96, 96);
    static readonly Color TOOTH1 = C(244, 240, 222), TOOTH2 = C(196, 176, 128);
    static readonly Color VERD = C(64, 150, 132), RUST = C(168, 74, 40), AMBER = C(240, 170, 50);
    static readonly Color CH1 = C(214, 86, 48), CH2 = C(122, 36, 26), CH3 = C(244, 150, 96);
    static readonly Color ST1 = C(150, 156, 166), ST2 = C(78, 84, 96);
    static readonly Color SV1 = C(236, 242, 250), SV2 = C(168, 182, 200), SV3 = C(96, 116, 150), INK = C(34, 44, 68);
    static readonly Color RD1 = C(228, 44, 36), RD2 = C(128, 14, 22), PINK = C(250, 190, 180);

    static void Begin(int s)
    {
        size = s; big = new Bitmap(s * SS, s * SS, PixelFormat.Format32bppPArgb);
        g = Graphics.FromImage(big); g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.Clear(Color.Transparent); g.ScaleTransform(SS, SS);
    }
    static string End(string path)
    {
        g.Dispose(); int W = size * SS;
        var bd = big.LockBits(new Rectangle(0, 0, W, W), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
        var src = new byte[W * W * 4]; Marshal.Copy(bd.Scan0, src, 0, src.Length); big.UnlockBits(bd); big.Dispose();
        var dst = new byte[size * size * 4];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int sb = 0, sg = 0, sr = 0, sa = 0;
                for (int j = 0; j < SS; j++)
                    for (int i = 0; i < SS; i++)
                    {
                        int o = ((y * SS + j) * W + x * SS + i) * 4;
                        sb += src[o]; sg += src[o + 1]; sr += src[o + 2]; sa += src[o + 3];
                    }
                int a = sa / (SS * SS); int d = (y * size + x) * 4;
                if (a < 4 || sa == 0) continue;
                dst[d] = (byte)Math.Min(255, sb * 255 / sa); dst[d + 1] = (byte)Math.Min(255, sg * 255 / sa);
                dst[d + 2] = (byte)Math.Min(255, sr * 255 / sa); dst[d + 3] = (byte)a;
            }
        using (var o2 = new Bitmap(size, size, PixelFormat.Format32bppArgb))
        {
            var od = o2.LockBits(new Rectangle(0, 0, size, size), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            Marshal.Copy(dst, 0, od.Scan0, dst.Length); o2.UnlockBits(od);
            o2.Save(path, ImageFormat.Png);
        }
        return path;
    }

    static PointF[] Pts(params float[] v) { var p = new PointF[v.Length / 2]; for (int i = 0; i < p.Length; i++) p[i] = new PointF(v[2 * i], v[2 * i + 1]); return p; }
    static GraphicsPath Curve(float tension, params float[] v) { var p = new GraphicsPath(); p.AddClosedCurve(Pts(v), tension); return p; }
    static GraphicsPath Poly(params float[] v) { var p = new GraphicsPath(); p.AddPolygon(Pts(v)); return p; }
    static GraphicsPath Ell(float cx, float cy, float rx, float ry) { var p = new GraphicsPath(); p.AddEllipse(cx - rx, cy - ry, 2 * rx, 2 * ry); return p; }
    static GraphicsPath EllRot(float cx, float cy, float rx, float ry, float deg)
    {
        var p = Ell(0, 0, rx, ry); var m = new Matrix(); m.Translate(cx, cy); m.Rotate(deg); p.Transform(m); return p;
    }
    static void Outline(GraphicsPath p, float w) { using (var pen = new Pen(OL, 2 * w)) { pen.LineJoin = LineJoin.Round; g.DrawPath(pen, p); } }
    static void Fill(GraphicsPath p, Color a, Color b, float angle)
    {
        RectangleF r = p.GetBounds(); r.Inflate(2, 2);
        using (var br = new LinearGradientBrush(r, a, b, angle)) { br.WrapMode = WrapMode.TileFlipXY; g.FillPath(br, p); }
    }
    static void Flat(GraphicsPath p, Color c) { using (var br = new SolidBrush(c)) g.FillPath(br, p); }
    static void Shape(GraphicsPath p, Color a, Color b, float angle, float ow) { Outline(p, ow); Fill(p, a, b, angle); }
    static void Ln(Color c, float w, params float[] v)
    {
        using (var pen = new Pen(c, w))
        {
            pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round; pen.LineJoin = LineJoin.Round;
            var p = Pts(v); if (p.Length < 3) g.DrawLines(pen, p); else g.DrawCurve(pen, p, 0.5f);
        }
    }
    static void Glow(float cx, float cy, float rx, float ry, Color c)
    {
        using (var p = Ell(cx, cy, rx, ry))
        using (var br = new PathGradientBrush(p)) { br.CenterColor = c; br.SurroundColors = new Color[] { A(0, c) }; g.FillPath(br, p); }
    }
    static GraphicsState ClipTo(GraphicsPath p) { var st = g.Save(); g.SetClip(p, CombineMode.Intersect); return st; }
    static void Dot(float x, float y, float r, Color c) { using (var p = Ell(x, y, r, r)) Flat(p, c); }

    // ---------- the saw blade, lying along +x: teeth down both edges, a channel for them, old stains ----------
    static void Blade(float x0, float x1, float w0, float w1, int seed, float toothScale)
    {
        var rnd = new Random(seed);
        float len = x1 - x0; int n = (int)(len / (12f * toothScale));
        for (int side = -1; side <= 1; side += 2)
            for (int i = 0; i < n; i++)
            {
                float u = (i + 0.5f) / n, x = x0 + len * u, w = w0 + (w1 - w0) * u;
                float tl = (i % 2 == 0 ? 16f : 10f) * toothScale * (0.85f + 0.3f * (float)rnd.NextDouble());
                if (rnd.NextDouble() < 0.07) continue;      // one missing here and there
                float hw = 4.8f * toothScale;
                using (var p = Poly(x - hw, side * (w - 2.5f), x + hw, side * (w - 2.5f), x + hw * 0.8f, side * (w + tl)))
                    Shape(p, TOOTH1, TOOTH2, 90, 1.5f);
            }
        using (var p = Poly(x0, -w0, x1 - w1, -w1, x1 + w1 * 1.1f, 0, x1 - w1, w1, x0, w0))
        {
            Shape(p, BONE1, BONE2, 90, 2.2f);
            var st = ClipTo(p);
            for (int k = 0; k < 9; k++)
            {
                float x = x0 + len * (float)rnd.NextDouble(), y = ((float)rnd.NextDouble() * 2 - 1) * w0;
                Glow(x, y, 9 + 10 * (float)rnd.NextDouble(), 5 + 5 * (float)rnd.NextDouble(), A(95, k % 3 == 0 ? RUST : VERD));
            }
            Ln(BONE3, 1.8f, x0, -w0 + 4.6f, x1 - w1, -w1 + 4.2f);
            Ln(BONE3, 1.8f, x0, w0 - 4.6f, x1 - w1, w1 - 4.2f);
            Ln(A(170, WHITE), 2.2f, x0 + 8, -1.6f, x1 - w1 - 6, -1.2f);
            Ln(A(90, BONE3), 1.4f, x0 + 8, 2.2f, x1 - w1 - 6, 1.8f);
            g.Restore(st);
        }
    }

    static void Tilt() { g.TranslateTransform(128, 128); g.RotateTransform(-45); }

    static void DrillerSaw()
    {
        Tilt();
        Blade(-100, 100, 18, 10, 5, 1f);
        // the root, where it was cut from the head
        using (var p = Curve(0.5f, -122, -4, -112, -19, -98, -21, -96, 0, -98, 21, -112, 18))
        {
            Shape(p, C(150, 44, 46), C(74, 18, 28), 90, 2.2f);
            var st = ClipTo(p);
            Glow(-108, -4, 9, 9, A(200, C(236, 214, 196)));
            Ln(A(160, C(60, 12, 20)), 1.6f, -118, 6, -106, 10, -99, 4);
            g.Restore(st);
        }
    }

    static void Ripsaw()
    {
        Tilt();
        Blade(-30, 108, 14, 9, 11, 0.88f);
        // the grip: a loop behind the housing
        Ln(OL, 15f, -70, -12, -104, -16, -116, 0, -104, 16, -70, 12);
        Ln(ST2, 9.5f, -70, -12, -104, -16, -116, 0, -104, 16, -70, 12);
        Ln(A(150, ST1), 2.4f, -74, -14, -102, -18, -113, -6);
        // the motor on top of it
        using (var p = Curve(0.25f, -66, -40, -36, -40, -32, -30, -34, -18, -68, -18, -70, -30))
        {
            Shape(p, ST1, ST2, 90, 2.1f);
            var st = ClipTo(p);
            for (int k = 0; k < 4; k++) Ln(A(200, OL), 1.6f, -62 + k * 7.5f, -36, -62 + k * 7.5f, -24);
            g.Restore(st);
        }
        // the housing: Beachcomber chitin, red-glazed
        using (var p = Curve(0.35f, -82, -22, -52, -27, -22, -22, -14, 0, -22, 22, -52, 27, -82, 22, -88, 0))
        {
            Shape(p, CH1, CH2, 90, 2.4f);
            var st = ClipTo(p);
            Glow(-56, -14, 30, 9, A(170, CH3));
            Ln(A(170, CH2), 1.8f, -84, 6, -52, 10, -18, 6);
            Ln(A(120, CH2), 1.4f, -80, 15, -52, 19, -22, 15);
            g.Restore(st);
        }
        float[] bx = { -74, -30, -74, -30 }; float[] by = { -13, -13, 13, 13 };
        for (int k = 0; k < 4; k++) { Dot(bx[k], by[k], 3.6f, OL); Dot(bx[k], by[k], 2.3f, TOOTH1); }
        // the hub the teeth go round
        Dot(-22, 0, 8.5f, OL); Dot(-22, 0, 6.3f, ST1); Dot(-22, 0, 2.6f, AMBER);
    }

    static void DrillerTooth()
    {
        using (var p = Curve(0.42f, 60, 172, 100, 118, 150, 74, 200, 46, 178, 106, 146, 160, 106, 214, 78, 200))
        {
            Shape(p, TOOTH1, C(206, 196, 168), 60, 2.6f);
            var st = ClipTo(p);
            Glow(84, 190, 44, 34, A(230, C(196, 120, 40)));
            Glow(92, 186, 22, 16, A(200, C(120, 52, 24)));
            Ln(A(120, BONE3), 2f, 120, 176, 156, 132, 180, 88);
            Ln(A(210, WHITE), 3f, 86, 148, 124, 104, 166, 70);
            for (int k = 0; k < 6; k++) Ln(A(110, BONE3), 1.2f, 132 + k * 9, 148 - k * 13, 140 + k * 9, 154 - k * 13);
            g.Restore(st);
        }
        Dot(196, 50, 2.2f, A(230, WHITE));
    }

    static void SilverSheet(float dx, float dy, float dark, int seed)
    {
        var rnd = new Random(seed);
        var st0 = g.Save(); g.TranslateTransform(dx, dy);
        using (var p = Curve(0.32f, 38, 150, 66, 92, 132, 78, 196, 82, 224, 128, 204, 184, 132, 196, 70, 196))
        {
            Color a = Color.FromArgb(255, (int)(SV1.R * dark), (int)(SV1.G * dark), (int)(SV1.B * dark));
            Color b = Color.FromArgb(255, (int)(SV2.R * dark), (int)(SV2.G * dark), (int)(SV2.B * dark));
            Shape(p, a, b, 70, 2.4f);
            var st = ClipTo(p);
            // the blue of its back along the top, and the red fin along that
            Ln(A(170, SV3), 26f, 50, 104, 130, 80, 214, 96);
            Ln(RD2, 9f, 58, 96, 130, 73, 206, 84);
            Ln(RD1, 5f, 58, 95, 130, 72, 206, 83);
            for (int k = 0; k < 15; k++) Ln(A(200, RD2), 1.3f, 62 + k * 10, 90 - (float)Math.Sin(k * 0.21f) * 14 + (k > 7 ? (k - 7) * 1.6f : 0), 64 + k * 10, 100 - (float)Math.Sin(k * 0.21f) * 14 + (k > 7 ? (k - 7) * 1.6f : 0));
            // the mirror: long bright streaks, and an oarfish's dark dashes
            for (int k = 0; k < 6; k++)
            {
                float y = 122 + k * 12, x = 60 + (float)rnd.NextDouble() * 30;
                Ln(A(190, WHITE), 3.2f, x, y + 4, x + 50 + (float)rnd.NextDouble() * 40, y - 3, x + 120, y + 2);
            }
            for (int k = 0; k < 22; k++)
            {
                float x = 56 + (float)rnd.NextDouble() * 150, y = 116 + (float)rnd.NextDouble() * 70, l = 5 + (float)rnd.NextDouble() * 7;
                Ln(A(150, INK), 2.6f, x, y, x + l, y - 1.5f);
            }
            Ln(A(120, INK), 2f, 44, 156, 76, 188, 134, 190, 200, 178);
            g.Restore(st);
        }
        g.Restore(st0);
    }

    static void HerringSilver()
    {
        SilverSheet(8, 16, 0.62f, 3);
        SilverSheet(4, 8, 0.8f, 4);
        SilverSheet(0, 0, 1f, 5);
    }

    static void KingsCrest()
    {
        var rnd = new Random(17);
        float rx = 62, ry = 204;
        int n = 10;
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)(n - 1);
                float ang = (-86 + 82 * u) * (float)Math.PI / 180f;
                float len = 132 + 36 * (float)Math.Sin(u * Math.PI) + (i % 2) * 10;
                float bend = (u - 0.5f) * 46;
                float ex = rx + (float)Math.Cos(ang) * len, ey = ry + (float)Math.Sin(ang) * len;
                float mx = rx + (float)Math.Cos(ang) * len * 0.55f - (float)Math.Sin(ang) * bend, my = ry + (float)Math.Sin(ang) * len * 0.55f + (float)Math.Cos(ang) * bend;
                float deg = (float)(Math.Atan2(ey - my, ex - mx) * 180 / Math.PI);
                if (pass == 0)
                {
                    Ln(OL, 7.5f, rx, ry, mx, my, ex, ey);
                    using (var f = EllRot(ex, ey, 13, 6.2f, deg)) Outline(f, 2f);
                }
                else
                {
                    Ln(RD2, 4.6f, rx, ry, mx, my, ex, ey);
                    Ln(RD1, 2.6f, rx, ry, mx, my, ex, ey);
                    using (var f = EllRot(ex, ey, 13, 6.2f, deg)) { Fill(f, PINK, RD1, deg); }
                    Ln(A(200, WHITE), 1.4f, ex - 6, ey - 2, ex + 5, ey - 3);
                }
            }
        // the root: a stub of silver flesh, bound
        using (var p = EllRot(rx - 6, ry + 8, 26, 17, -45)) { Shape(p, SV1, SV3, 45, 2.4f); }
        Ln(OL, 8f, 46, 190, 80, 222);
        Ln(RD1, 4.4f, 46, 190, 80, 222);
        Ln(OL, 8f, 56, 180, 90, 212);
        Ln(AMBER, 4.4f, 56, 180, 90, 212);
    }

    static void KingsSeal()
    {
        // two ends of silver ribbon under it
        using (var p = Poly(96, 150, 132, 160, 100, 244, 80, 226, 62, 236)) Shape(p, SV1, SV3, 80, 2.2f);
        using (var p = Poly(128, 160, 162, 148, 198, 232, 178, 228, 164, 246)) Shape(p, SV2, SV3, 100, 2.2f);
        var rnd = new Random(23);
        var v = new float[32];
        for (int i = 0; i < 16; i++)
        {
            double a = i / 16.0 * Math.PI * 2; float r = 76 + (float)rnd.NextDouble() * 9;
            v[2 * i] = 128 + (float)Math.Cos(a) * r; v[2 * i + 1] = 122 + (float)Math.Sin(a) * r;
        }
        using (var p = Curve(0.5f, v))
        {
            Shape(p, C(214, 40, 40), C(112, 12, 24), 60, 2.6f);
            var st = ClipTo(p);
            Glow(100, 92, 60, 44, A(120, C(255, 150, 130)));
            g.Restore(st);
        }
        // the pressed field, and round it twelve pips like the hours
        using (var p = Ell(128, 122, 58, 58)) { Flat(p, C(150, 20, 28)); using (var pen = new Pen(C(92, 8, 18), 3f)) g.DrawPath(pen, p); }
        using (var pen = new Pen(A(150, C(255, 140, 120)), 1.6f)) g.DrawArc(pen, 71, 65, 116, 116, 20, 120);
        for (int i = 0; i < 12; i++)
        {
            double a = i / 12.0 * Math.PI * 2;
            Dot(128 + (float)Math.Cos(a) * 67, 122 + (float)Math.Sin(a) * 67, 2.8f, C(92, 8, 18));
        }
        // the mark: the King himself, coiled, with his crest
        var sp = new List<float>();
        for (int i = 0; i <= 26; i++)
        {
            double a = i * 0.42 - 1.2; float r = 8 + i * 1.62f;
            sp.Add(128 + (float)Math.Cos(a) * r); sp.Add(122 + (float)Math.Sin(a) * r);
        }
        var arr = sp.ToArray();
        Ln(C(84, 6, 16), 7.5f, arr);
        Ln(A(200, C(240, 110, 96)), 2f, arr);
        float hx = arr[arr.Length - 2], hy = arr[arr.Length - 1];
        Dot(hx, hy, 6.5f, C(84, 6, 16));
        Ln(C(84, 6, 16), 2.6f, hx, hy, hx + 13, hy - 12);
        Ln(C(84, 6, 16), 2.6f, hx, hy, hx + 17, hy - 3);
        Ln(C(84, 6, 16), 2.6f, hx, hy, hx + 6, hy - 17);
    }

    // ---------- the three commands ----------
    static void IconBack()
    {
        using (var p = Ell(64, 64, 60, 60))
        using (var br = new PathGradientBrush(p))
        {
            br.CenterColor = C(34, 92, 132); br.SurroundColors = new Color[] { C(8, 22, 44) };
            g.FillPath(br, p);
            using (var pen = new Pen(C(196, 214, 236), 3f)) g.DrawPath(pen, p);
        }
    }

    static void EnvoyTime()
    {
        IconBack();
        Glow(64, 64, 46, 46, A(90, C(180, 230, 255)));
        using (var p = Ell(64, 64, 34, 34)) { using (var pen = new Pen(OL, 9f)) g.DrawPath(pen, p); using (var pen = new Pen(SV1, 5f)) g.DrawPath(pen, p); }
        for (int i = 0; i < 12; i++)
        {
            double a = i / 12.0 * Math.PI * 2; float r0 = i % 3 == 0 ? 22 : 26, r1 = 29;
            Ln(SV2, i % 3 == 0 ? 2.6f : 1.6f, 64 + (float)Math.Cos(a) * r0, 64 + (float)Math.Sin(a) * r0, 64 + (float)Math.Cos(a) * r1, 64 + (float)Math.Sin(a) * r1);
        }
        Ln(OL, 6.5f, 64, 64, 50, 52); Ln(SV1, 3.6f, 64, 64, 50, 52);
        Ln(OL, 5.5f, 64, 64, 80, 46); Ln(SV1, 2.6f, 64, 64, 80, 46);
        Dot(64, 64, 4.6f, OL); Dot(64, 64, 3f, RD1);
    }

    static void EnvoyLost()
    {
        IconBack();
        // the surface, a light going down from it, and the dark it goes into
        Ln(A(230, SV1), 3f, 22, 40, 36, 35, 50, 40, 64, 35, 78, 40, 92, 35, 106, 40);
        for (int k = 0; k < 4; k++) Dot(64, 50 + k * 8, 1.7f, A(200 - k * 30, SV1));
        Glow(64, 92, 34, 34, A(170, C(255, 226, 150)));
        using (var p = Curve(0.5f, 64, 74, 73, 91, 64, 104, 55, 91))
        {
            Outline(p, 1.8f); Fill(p, C(255, 244, 200), AMBER, 90);
        }
        Dot(64, 94, 3.4f, A(230, WHITE));
    }

    static void EnvoyAhead()
    {
        IconBack();
        // the King as an arrow: a ribbon going on ahead, crest up
        float[] body = { 18, 78, 34, 64, 50, 76, 66, 62, 84, 66 };
        Ln(OL, 12f, body); Ln(SV2, 8f, body); Ln(A(230, SV1), 3f, 20, 76, 34, 62, 50, 74, 66, 60, 82, 64);
        using (var p = Poly(80, 50, 108, 64, 82, 82)) { Shape(p, SV1, SV2, 90, 2f); }
        Dot(92, 62, 2.4f, OL);
        Ln(OL, 5f, 82, 54, 72, 36); Ln(RD1, 2.6f, 82, 54, 72, 36);
        Ln(OL, 5f, 86, 54, 84, 32); Ln(RD1, 2.6f, 86, 54, 84, 32);
        Ln(OL, 5f, 90, 56, 97, 37); Ln(RD1, 2.6f, 90, 56, 97, 37);
        for (int k = 0; k < 3; k++) Dot(26 + k * 14, 96, 2f, A(190, SV1));
    }

    public static string[] All(string items, string abil)
    {
        var files = new List<string>();
        Begin(256); DrillerSaw(); files.Add(End(Path.Combine(items, "DrillerSaw.png")));
        Begin(256); Ripsaw(); files.Add(End(Path.Combine(items, "Ripsaw.png")));
        Begin(256); DrillerTooth(); files.Add(End(Path.Combine(items, "DrillerTooth.png")));
        Begin(256); HerringSilver(); files.Add(End(Path.Combine(items, "HerringSilver.png")));
        Begin(256); KingsCrest(); files.Add(End(Path.Combine(items, "KingsCrest.png")));
        Begin(256); KingsSeal(); files.Add(End(Path.Combine(items, "KingsSeal.png")));
        Begin(128); EnvoyTime(); files.Add(End(Path.Combine(abil, "EnvoyTime.png")));
        Begin(128); EnvoyLost(); files.Add(End(Path.Combine(abil, "EnvoyLost.png")));
        Begin(128); EnvoyAhead(); files.Add(End(Path.Combine(abil, "EnvoyAhead.png")));
        return files.ToArray();
    }

    public static void Sheet(string[] files, string outPath)
    {
        int per = 5, cw = 208, chh = 208, rows = (files.Length + per - 1) / per;
        Color[] bgs = { Color.FromArgb(255, 30, 62, 84), Color.FromArgb(255, 96, 84, 66) };
        using (var bmp = new Bitmap(per * cw, rows * chh * 2, PixelFormat.Format32bppArgb))
        using (var gg = Graphics.FromImage(bmp))
        {
            gg.InterpolationMode = InterpolationMode.HighQualityBicubic; gg.PixelOffsetMode = PixelOffsetMode.HighQuality;
            for (int b = 0; b < 2; b++)
            {
                using (var br = new SolidBrush(bgs[b])) gg.FillRectangle(br, 0, b * rows * chh, per * cw, rows * chh);
                for (int i = 0; i < files.Length; i++)
                    using (var im = Image.FromFile(files[i]))
                    {
                        int x = (i % per) * cw, y = b * rows * chh + (i / per) * chh;
                        gg.DrawImage(im, new Rectangle(x + 4, y + 4, 136, 136)); gg.DrawImage(im, new Rectangle(x + 142, y + 40, 64, 64));
                    }
            }
            bmp.Save(outPath, ImageFormat.Png);
        }
    }
}
'@
$files = [DeepArt]::All((Resolve-Path $items).Path, (Resolve-Path $abil).Path)
$files | ForEach-Object { Write-Host "wrote $_" }
if ($Sheet) {
    New-Item -ItemType Directory -Force (Split-Path $Sheet) | Out-Null
    [DeepArt]::Sheet($files, $Sheet)
    Write-Host "sheet $Sheet"
}
