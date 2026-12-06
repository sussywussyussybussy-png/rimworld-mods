# Mother Carey's loot art, and the gear for fighting her (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File CareyLootArt.ps1 [-Mod <mod root>] [-Sheet <contact sheet .png>]
# Writes, under Textures\OpenSeas\Items (256 px): RocPinion, CareyMantle, RocDown, CareyTalon, GizzardStones,
# CareyWishbone, SurveyBand, PetrelBottle, StormNet, HarpoonGun; and under Textures\OpenSeas\Carey: NetCast (256,
# also drawn over her when she is netted), HarpoonShot, Quill (128, pointing up, as projectiles do) and the roc
# pinion's command icons PinionGust, PinionUpdraft, PinionVolley (128).
# Painted the same way as FeederLootArt.ps1 (whose helpers these are): vector shapes at 4x, box-filtered down in
# premultiplied alpha. -Sheet also writes a contact sheet.
param([string]$Mod = (Join-Path $PSScriptRoot '..\..'), [string]$Sheet = '')
$ErrorActionPreference = 'Stop'
$items = Join-Path $Mod 'Textures\OpenSeas\Items'
$carey = Join-Path $Mod 'Textures\OpenSeas\Carey'
New-Item -ItemType Directory -Force $items, $carey | Out-Null
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.IO;

public static class CareyLootArt
{
    const int SS = 4;
    static Graphics g; static Bitmap big; static int size;

    // ---------- palette (shared with the Feeder itself) ----------
    static Color C(int r, int gg, int b) { return Color.FromArgb(255, r, gg, b); }
    static Color A(int a, Color c) { return Color.FromArgb(Math.Max(0, Math.Min(255, a)), c); }
    static readonly Color OL = C(22, 20, 26);
    static readonly Color SL1 = C(104, 111, 128), SL2 = C(68, 73, 88), SL3 = C(42, 45, 57);
    static readonly Color SEAM = C(140, 58, 46), SEAMD = C(44, 20, 24);
    static readonly Color BN1 = C(238, 229, 200), BN2 = C(204, 190, 154), BN3 = C(150, 134, 104);
    static readonly Color AM1 = C(236, 180, 60), AM2 = C(156, 100, 24);
    static readonly Color BL1 = C(164, 172, 184), BL2 = C(116, 124, 140);
    static readonly Color FL1 = C(222, 180, 168), FL2 = C(176, 116, 112);
    static readonly Color KP1 = C(78, 100, 66), KP2 = C(34, 48, 36);
    static readonly Color RP1 = C(196, 166, 112), RP2 = C(116, 90, 58);
    static readonly Color WHITE = C(255, 255, 255);

    // ---------- canvas ----------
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
                if (a < 4 || sa == 0) continue;     // no stray near-invisible fringe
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

    // ---------- helpers: paths ----------
    static PointF[] Pts(params float[] v) { var p = new PointF[v.Length / 2]; for (int i = 0; i < p.Length; i++) p[i] = new PointF(v[2 * i], v[2 * i + 1]); return p; }
    static GraphicsPath Curve(float tension, params float[] v) { var p = new GraphicsPath(); p.AddClosedCurve(Pts(v), tension); return p; }
    static GraphicsPath Poly(params float[] v) { var p = new GraphicsPath(); p.AddPolygon(Pts(v)); return p; }
    static GraphicsPath Ell(float cx, float cy, float rx, float ry) { var p = new GraphicsPath(); p.AddEllipse(cx - rx, cy - ry, 2 * rx, 2 * ry); return p; }
    static GraphicsPath EllRot(float cx, float cy, float rx, float ry, float deg)
    {
        var p = Ell(0, 0, rx, ry); var m = new Matrix(); m.Translate(cx, cy); m.Rotate(deg); p.Transform(m); return p;
    }
    static GraphicsPath Shift(GraphicsPath s, float dx, float dy) { var p = (GraphicsPath)s.Clone(); var m = new Matrix(); m.Translate(dx, dy); p.Transform(m); return p; }

    // ---------- helpers: outlined filled path, gradient fill, strokes, glow ----------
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
    static void LnP(Color c, float w, PointF[] p)
    {
        using (var pen = new Pen(c, w)) { pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round; pen.LineJoin = LineJoin.Round; g.DrawLines(pen, p); }
    }
    static void Glow(float cx, float cy, float rx, float ry, Color c)
    {
        using (var p = Ell(cx, cy, rx, ry))
        using (var br = new PathGradientBrush(p)) { br.CenterColor = c; br.SurroundColors = new Color[] { A(0, c) }; g.FillPath(br, p); }
    }
    static GraphicsState ClipTo(GraphicsPath p) { var st = g.Save(); g.SetClip(p, CombineMode.Intersect); return st; }

    // ---------- helpers: walking a curve (for tapered limbs, rope strands, bands) ----------
    static void Walk(PointF[] pts, float step, List<PointF> P, List<PointF> T)
    {
        PointF[] fl;
        using (var gp = new GraphicsPath()) { if (pts.Length < 3) gp.AddLines(pts); else gp.AddCurve(pts, 0.5f); gp.Flatten(null, 0.05f); fl = gp.PathPoints; }
        float total = 0; var len = new float[fl.Length - 1];
        for (int i = 0; i < len.Length; i++) { float dx = fl[i + 1].X - fl[i].X, dy = fl[i + 1].Y - fl[i].Y; len[i] = (float)Math.Sqrt(dx * dx + dy * dy); total += len[i]; }
        int n = Math.Max(2, (int)Math.Ceiling(total / step)) + 1; int seg = 0; float acc = 0;
        for (int i = 0; i < n; i++)
        {
            float d = total * i / (n - 1);
            while (seg < len.Length - 1 && acc + len[seg] < d) { acc += len[seg]; seg++; }
            float u = len[seg] > 1e-6f ? (d - acc) / len[seg] : 0; u = Math.Max(0, Math.Min(1, u));
            P.Add(new PointF(fl[seg].X + (fl[seg + 1].X - fl[seg].X) * u, fl[seg].Y + (fl[seg + 1].Y - fl[seg].Y) * u));
        }
        for (int i = 0; i < n; i++)
        {
            PointF a = P[Math.Max(0, i - 1)], b = P[Math.Min(n - 1, i + 1)]; float dx = b.X - a.X, dy = b.Y - a.Y; float l = (float)Math.Sqrt(dx * dx + dy * dy); if (l < 1e-6f) l = 1;
            T.Add(new PointF(dx / l, dy / l));
        }
    }
    static float Wd(float[] w, float u) { if (w.Length == 1) return w[0]; float x = u * (w.Length - 1); int i = Math.Max(0, Math.Min((int)x, w.Length - 2)); return w[i] + (w[i + 1] - w[i]) * (x - i); }
    // A limb: the centre line through pts, half-widths w spread evenly along it; only the stretch u0..u1 if asked.
    static GraphicsPath Taper(PointF[] pts, float[] w, float u0, float u1, float scale)
    {
        var P = new List<PointF>(); var T = new List<PointF>(); Walk(pts, 2f, P, T); int n = P.Count;
        var L = new List<PointF>(); var R = new List<PointF>();
        for (int i = 0; i < n; i++)
        {
            float u = i / (n - 1f); if (u < u0 - 1e-4f || u > u1 + 1e-4f) continue; float h = Wd(w, u) * scale;
            L.Add(new PointF(P[i].X - T[i].Y * h, P[i].Y + T[i].X * h)); R.Add(new PointF(P[i].X + T[i].Y * h, P[i].Y - T[i].X * h));
        }
        R.Reverse(); L.AddRange(R); var gp = new GraphicsPath(); gp.AddPolygon(L.ToArray()); return gp;
    }
    static GraphicsPath Taper(PointF[] pts, params float[] w) { return Taper(pts, w, 0, 1, 1); }
    static PointF[] OffsetLine(PointF[] pts, float[] w, float u0, float u1, Func<float, float> frac)
    {
        var P = new List<PointF>(); var T = new List<PointF>(); Walk(pts, 1.5f, P, T); int n = P.Count; var o = new List<PointF>();
        for (int i = 0; i < n; i++)
        {
            float u = i / (n - 1f); if (u < u0 || u > u1) continue; float h = Wd(w, u) * frac(u);
            o.Add(new PointF(P[i].X - T[i].Y * h, P[i].Y + T[i].X * h));
        }
        return o.ToArray();
    }
    // A band straight across a limb at u (a ring, a binding, a seam).
    static void Band(PointF[] pts, float[] w, float u, float thick, Color c, float extra, float ow)
    {
        var P = new List<PointF>(); var T = new List<PointF>(); Walk(pts, 1.5f, P, T); int i = (int)Math.Round(u * (P.Count - 1));
        float h = Wd(w, u) + extra; PointF a = new PointF(P[i].X - T[i].Y * h, P[i].Y + T[i].X * h), b = new PointF(P[i].X + T[i].Y * h, P[i].Y - T[i].X * h);
        if (ow > 0) using (var pen = new Pen(OL, thick + 2 * ow)) { pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round; g.DrawLine(pen, a, b); }
        using (var pen = new Pen(c, thick)) { pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round; g.DrawLine(pen, a, b); }
    }


    // ---------- Mother Carey's palette ----------
    static readonly Color SLT1 = C(128, 136, 150), SLT2 = C(88, 95, 110), SLT3 = C(52, 57, 70);
    static readonly Color TIP = C(26, 26, 30), DOWN1 = C(246, 246, 242), DOWN2 = C(196, 200, 210);
    static readonly Color TAR1 = C(104, 80, 54), TAR2 = C(52, 38, 26), ROPE = C(160, 128, 86);
    static readonly Color STL1 = C(196, 202, 210), STL2 = C(110, 116, 128), STL3 = C(64, 68, 78);
    static readonly Color WOOD1 = C(150, 104, 62), WOOD2 = C(86, 56, 32);

    static void Soft(GraphicsPath p, float w, int a) { using (var pen = new Pen(A(a, OL), 2 * w)) { pen.LineJoin = LineJoin.Round; g.DrawPath(pen, p); } }

    static Color Lerp(Color a, Color b, float t)
    {
        t = Math.Max(0, Math.Min(1, t));
        return Color.FromArgb(255, (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
    }

    // A flight feather along x in its own frame: base (calamus) at -len/2, tip at +len/2; the narrow leading vane
    // above, the broad trailing vane below. dark: a black tip with a white mirror, the way her primaries are.
    static void Feather(float cx, float cy, float len, float w, float deg, bool dark, float ow)
    {
        var st = g.Save();
        g.TranslateTransform(cx, cy); g.RotateTransform(deg);
        float b = -len / 2, tip = len / 2, x0 = b + len * 0.17f, L = tip - x0;
        using (var vane = Curve(0.5f, x0, 0, x0 + 0.15f * L, -0.32f * w, x0 + 0.55f * L, -0.42f * w, tip - 0.1f * L, -0.26f * w, tip, 0,
                                tip - 0.1f * L, 0.5f * w, x0 + 0.55f * L, 0.98f * w, x0 + 0.18f * L, 0.82f * w, x0 + 0.02f * L, 0.28f * w))
        {
            Outline(vane, ow);
            Fill(vane, SLT1, SLT3, 0);
            var c = ClipTo(vane);
            if (dark)
            {
                using (var t = Poly(tip - 0.34f * L, -w, tip + 2, -w, tip + 2, w * 1.2f, tip - 0.42f * L, w * 1.2f)) Fill(t, C(46, 46, 52), TIP, 0);
                using (var m = EllRot(tip - 0.16f * L, 0.3f * w, 0.07f * L, 0.2f * w, 0)) Flat(m, A(235, DOWN1));
            }
            // barbs, and the pale trailing edge
            for (float x = x0 + 4; x < tip - 4; x += Math.Max(2.2f, len / 40f))
            {
                Ln(A(55, WHITE), Math.Max(0.6f, len / 260f), x, 0, x + 0.07f * L, 0.95f * w);
                Ln(A(40, WHITE), Math.Max(0.6f, len / 260f), x, 0, x + 0.05f * L, -0.45f * w);
            }
            Ln(A(dark ? 90 : 150, DOWN1), Math.Max(1.2f, w * 0.16f), x0 + 0.1f * L, 0.86f * w, x0 + 0.55f * L, 0.98f * w, tip - 0.12f * L, 0.5f * w);
            g.Restore(c);
        }
        // the shaft
        using (var shaft = Taper(Pts(b, 0, x0, 0, tip - 2, 0), Math.Max(1.6f, w * 0.12f), Math.Max(1.2f, w * 0.09f), 0.5f))
        {
            Outline(shaft, Math.Max(0.8f, ow * 0.6f));
            Fill(shaft, C(240, 232, 210), C(196, 184, 156), 90);
        }
        g.Restore(st);
    }

    // =====================================================================================================
    static void RocPinion() { Feather(128, 128, 330, 46, -45, true, 2.6f); }

    static void Quill() { Feather(64, 64, 118, 16, -90, true, 1.6f); }

    static void CareyMantle()
    {
        using (var body = Curve(0.45f, 100, 40, 156, 40, 190, 70, 206, 140, 222, 224, 128, 234, 34, 224, 50, 140, 66, 70))
        {
            Outline(body, 3);
            Fill(body, C(214, 218, 226), C(150, 158, 172), 90);
            var c = ClipTo(body);
            for (int row = 0; row < 10; row++)
            {
                float y = 92 + row * 15;
                float off = (row % 2) * 10;
                for (float x = 10 + off; x < 250; x += 20)
                {
                    float k = row / 9f;
                    using (var f = EllRot(x, y, 10.5f, 15, 0))
                    {
                        Soft(f, 1.2f, 150);
                        Fill(f, Lerp(SLT1, C(170, 178, 190), 0.4f - 0.3f * k), Lerp(SLT2, SLT3, k), 90);
                    }
                    Ln(A(110, WHITE), 1.6f, x - 7, y - 9, x, y - 13, x + 7, y - 9);
                }
            }
            Ln(A(150, OL), 2.2f, 128, 62, 127, 150, 129, 232);
            g.Restore(c);
        }
        // the collar: her down
        for (int i = 0; i < 11; i++)
        {
            float x = 70 + i * 11.6f, y = 56 + (float)Math.Sin(i * 1.7) * 3 + Math.Abs(i - 5) * 1.6f;
            using (var d = Ell(x, y, 13, 11)) { Soft(d, 1.4f, 120); Fill(d, DOWN1, DOWN2, 90); }
        }
        using (var hole = Ell(128, 44, 26, 9)) Fill(hole, C(40, 42, 50), C(70, 74, 86), 90);
    }

    static void RocDown()
    {
        float[] puffs = { 92, 150, 46, 38, 150, 140, 52, 42, 120, 110, 44, 36, 176, 176, 40, 30, 80, 186, 38, 28, 128, 168, 50, 40, 196, 128, 30, 26 };
        for (int i = 0; i < puffs.Length; i += 4)
            using (var p = Ell(puffs[i], puffs[i + 1], puffs[i + 2], puffs[i + 3])) Soft(p, 2.2f, 110);
        for (int i = 0; i < puffs.Length; i += 4)
        {
            using (var p = Ell(puffs[i], puffs[i + 1], puffs[i + 2], puffs[i + 3])) Fill(p, DOWN1, DOWN2, 70);
            Glow(puffs[i] - puffs[i + 2] * 0.25f, puffs[i + 1] - puffs[i + 3] * 0.3f, puffs[i + 2] * 0.6f, puffs[i + 3] * 0.5f, A(200, WHITE));
        }
        var rng = new Random(5);
        for (int i = 0; i < 26; i++)
        {
            float x = 60 + (float)rng.NextDouble() * 150, y = 90 + (float)rng.NextDouble() * 110;
            Ln(A(120, C(170, 176, 188)), 1.3f, x, y, x + 9 - (float)rng.NextDouble() * 18, y - 6 - (float)rng.NextDouble() * 8, x + 14 - (float)rng.NextDouble() * 28, y - 14);
        }
    }

    static void CareyTalon()
    {
        PointF[] claw = Pts(84, 186, 116, 140, 150, 94, 186, 64, 220, 58);
        using (var c = Taper(claw, 17, 15, 11, 5, 0.8f))
        {
            Outline(c, 3);
            Fill(c, C(78, 74, 76), C(18, 16, 20), 30);
            var st = ClipTo(c); Ln(A(110, WHITE), 3, 100, 160, 132, 112, 170, 78, 204, 62); g.Restore(st);
        }
        PointF[] grip = Pts(40, 236, 62, 212, 88, 184);
        float[] gw = { 11, 12, 13 };
        using (var h = Taper(grip, gw)) { Outline(h, 3); Fill(h, TAR1, TAR2, 45); }
        for (int i = 0; i < 9; i++) Band(grip, gw, 0.06f + i * 0.105f, 3.2f, i % 2 == 0 ? ROPE : C(120, 92, 60), 0.5f, 0);
    }

    static void GizzardStones()
    {
        float[] s = { 86, 150, 34, 26, -20, 148, 128, 38, 30, 15, 190, 176, 28, 22, -35, 112, 196, 30, 22, 10, 164, 206, 22, 17, 40, 70, 104, 22, 18, 30 };
        Color[][] col = {
            new[] { C(176, 172, 164), C(110, 106, 100) }, new[] { C(204, 166, 116), C(130, 96, 60) }, new[] { C(196, 146, 136), C(120, 80, 76) },
            new[] { C(122, 128, 136), C(58, 62, 70) }, new[] { C(236, 230, 220), C(170, 162, 150) }, new[] { C(150, 164, 146), C(84, 98, 82) } };
        for (int i = 0; i < 6; i++)
        {
            int k = i * 5;
            using (var p = EllRot(s[k], s[k + 1], s[k + 2], s[k + 3], s[k + 4]))
            {
                Shape(p, col[i][0], col[i][1], 70, 2.4f);
                Glow(s[k] - s[k + 2] * 0.3f, s[k + 1] - s[k + 3] * 0.35f, s[k + 2] * 0.45f, s[k + 3] * 0.35f, A(170, WHITE));
            }
        }
    }

    static void CareyWishbone()
    {
        float[] w = { 8, 6.5f, 8.5f };
        PointF[] l = Pts(70, 44, 86, 120, 124, 206), r = Pts(186, 44, 170, 120, 132, 206);
        using (var a = Taper(l, w)) Outline(a, 3);
        using (var b = Taper(r, w)) Outline(b, 3);
        using (var k1 = Ell(70, 40, 12, 10)) Outline(k1, 3);
        using (var k2 = Ell(186, 40, 12, 10)) Outline(k2, 3);
        using (var j = Ell(128, 212, 14, 11)) Outline(j, 3);
        using (var a = Taper(l, w)) Fill(a, BN1, BN3, 0);
        using (var b = Taper(r, w)) Fill(b, BN1, BN3, 180);
        using (var k1 = Ell(70, 40, 12, 10)) Fill(k1, BN1, BN2, 90);
        using (var k2 = Ell(186, 40, 12, 10)) Fill(k2, BN1, BN2, 90);
        using (var j = Ell(128, 212, 14, 11)) Fill(j, BN1, BN3, 90);
        Ln(A(120, WHITE), 2.2f, 74, 56, 88, 120, 118, 196);
    }

    static GraphicsPath Ring(float cx, float cy, float rx, float ry, float ix, float iy)
    {
        var p = new GraphicsPath();
        p.AddEllipse(cx - rx, cy - ry, 2 * rx, 2 * ry);
        p.AddEllipse(cx - ix, cy - iy, 2 * ix, 2 * iy);
        p.FillMode = FillMode.Alternate;
        return p;
    }

    static void SurveyBand()
    {
        using (var rim = Ring(128, 150, 92, 54, 76, 40)) { Outline(rim, 3); Fill(rim, STL3, STL2, 90); }
        using (var face = Ring(128, 126, 92, 54, 76, 40)) { Outline(face, 3); Fill(face, STL1, STL2, 70); }
        // the stamped number and the institute's name, worn nearly flat
        for (int i = 0; i < 11; i++)
        {
            double t = Math.PI * (0.18 + 0.064 * i);
            float x = 128 + (float)Math.Cos(t) * 84, y = 126 + (float)Math.Sin(t) * 47;
            Ln(A(170, STL3), 2.4f, x, y - 3, x, y + 3);
        }
        for (int i = 0; i < 16; i++)
        {
            double t = Math.PI * (1.15 + 0.045 * i);
            float x = 128 + (float)Math.Cos(t) * 84, y = 126 + (float)Math.Sin(t) * 47;
            Ln(A(110, STL3), 1.6f, x - 1.5f, y, x + 1.5f, y);
        }
        Ln(A(170, WHITE), 3, 60, 104, 96, 84, 140, 78);
    }

    static void PetrelBottle()
    {
        using (var glass = Curve(0.4f, 112, 44, 144, 44, 146, 92, 180, 112, 190, 160, 184, 222, 128, 232, 72, 222, 66, 160, 76, 112, 110, 92))
        {
            Outline(glass, 3);
            Fill(glass, A(150, C(110, 170, 130)), A(190, C(40, 96, 64)), 0);
            var c = ClipTo(glass);
            // the petrel: soot black, white rump, a hooked bill
            using (var tail = Poly(150, 172, 178, 164, 176, 184)) Flat(tail, C(24, 24, 28));
            using (var body = EllRot(130, 176, 30, 15, -8)) Flat(body, C(32, 32, 38));
            using (var wing = Curve(0.4f, 110, 170, 150, 156, 166, 168, 132, 178)) Flat(wing, C(18, 18, 22));
            using (var rump = EllRot(152, 176, 8, 7, 0)) Flat(rump, DOWN1);
            using (var head = Ell(102, 166, 11, 10)) Flat(head, C(30, 30, 36));
            using (var bill = Poly(92, 164, 82, 168, 86, 172, 93, 170)) Flat(bill, C(20, 20, 24));
            using (var eye = Ell(100, 163, 2.2f, 2.2f)) Flat(eye, C(220, 220, 220));
            Ln(A(130, C(30, 30, 30)), 2.4f, 122, 190, 120, 204);
            Ln(A(130, C(30, 30, 30)), 2.4f, 136, 190, 138, 204);
            // glass light
            Ln(A(140, WHITE), 6, 86, 130, 80, 170, 86, 210);
            Ln(A(90, WHITE), 3, 118, 52, 118, 90);
            g.Restore(c);
        }
        using (var cork = Curve(0.3f, 108, 24, 148, 24, 146, 50, 110, 50)) Shape(cork, C(196, 156, 104), C(140, 100, 60), 90, 2.6f);
        using (var hole = Ell(128, 30, 3, 2.4f)) Flat(hole, C(60, 40, 24));
    }

    static void Mesh(GraphicsPath clip, float step, Color c, float w)
    {
        var st = ClipTo(clip);
        for (float k = -260; k < 520; k += step)
        {
            Ln(c, w, k, 0, k + 256, 256);
            Ln(c, w, k, 256, k + 256, 0);
        }
        g.Restore(st);
    }

    static void StormNet()
    {
        using (var blob = Curve(0.5f, 62, 92, 128, 62, 198, 90, 212, 168, 152, 214, 72, 202, 44, 150))
        {
            Outline(blob, 3);
            Fill(blob, TAR1, TAR2, 60);
            Mesh(blob, 16, A(200, C(40, 28, 18)), 4.2f);
            Mesh(blob, 16, A(220, ROPE), 2.2f);
        }
        float[] wt = { 60, 196, 96, 212, 136, 218, 176, 206, 204, 178, 46, 166 };
        for (int i = 0; i < wt.Length; i += 2) using (var p = Ell(wt[i], wt[i + 1], 9, 9)) Shape(p, STL1, STL3, 60, 2);
        Ln(ROPE, 4, 128, 64, 120, 40, 142, 30, 150, 50);
    }

    static void NetCast()
    {
        using (var disc = Ell(128, 128, 112, 112))
        {
            Flat(disc, A(40, TAR2));
            var st = ClipTo(disc);
            for (int i = 0; i < 18; i++)
            {
                double t = i * Math.PI * 2 / 18;
                Ln(A(230, TAR2), 3.2f, 128, 128, 128 + (float)Math.Cos(t) * 120, 128 + (float)Math.Sin(t) * 120);
            }
            g.Restore(st);
            for (int r = 22; r <= 110; r += 22)
                using (var ring = Ell(128, 128, r, r)) using (var pen = new Pen(A(230, TAR2), 3.2f)) g.DrawPath(pen, ring);
        }
        for (int i = 0; i < 14; i++)
        {
            double t = i * Math.PI * 2 / 14;
            using (var p = Ell(128 + (float)Math.Cos(t) * 110, 128 + (float)Math.Sin(t) * 110, 7, 7)) Shape(p, STL1, STL3, 60, 1.6f);
        }
    }

    static void HarpoonGun()
    {
        using (var line = Ell(124, 176, 30, 14)) using (var pen = new Pen(ROPE, 4)) { Outline(line, 1.5f); g.DrawPath(pen, line); }
        using (var line2 = Ell(124, 176, 22, 9)) using (var pen = new Pen(C(130, 100, 64), 3)) g.DrawPath(pen, line2);
        using (var stock = Poly(14, 168, 30, 150, 86, 136, 100, 128, 100, 160, 86, 166, 36, 190, 18, 188)) { Outline(stock, 3); Fill(stock, WOOD1, WOOD2, 90); }
        using (var barrel = Poly(96, 124, 198, 124, 198, 148, 96, 148)) { Outline(barrel, 3); Fill(barrel, STL1, STL3, 90); }
        for (int i = 0; i < 3; i++) using (var b = Poly(110 + i * 30, 121, 118 + i * 30, 121, 118 + i * 30, 151, 110 + i * 30, 151)) Shape(b, STL2, STL3, 90, 1.5f);
        using (var shaft = Poly(196, 132, 230, 132, 230, 140, 196, 140)) { Outline(shaft, 2); Fill(shaft, STL1, STL2, 90); }
        using (var head = Poly(224, 122, 254, 136, 224, 150, 232, 136)) { Outline(head, 2.4f); Fill(head, STL1, STL3, 90); }
        using (var barb = Poly(226, 124, 214, 116, 222, 130)) Shape(barb, STL2, STL3, 90, 1.5f);
        using (var barb2 = Poly(226, 148, 214, 156, 222, 142)) Shape(barb2, STL2, STL3, 90, 1.5f);
        Ln(OL, 3, 92, 160, 98, 172, 108, 170, 106, 150);
        Ln(A(120, WHITE), 2.4f, 100, 128, 194, 128);
    }

    static void HarpoonShot()
    {
        Ln(ROPE, 3, 64, 124, 58, 112, 64, 100);
        using (var shaft = Poly(61, 104, 67, 104, 67, 34, 61, 34)) { Outline(shaft, 1.6f); Fill(shaft, STL1, STL2, 0); }
        using (var head = Poly(52, 38, 64, 6, 76, 38, 64, 30)) { Outline(head, 2); Fill(head, STL1, STL3, 0); }
        using (var b1 = Poly(54, 36, 48, 48, 60, 40)) Shape(b1, STL2, STL3, 0, 1.2f);
        using (var b2 = Poly(74, 36, 80, 48, 68, 40)) Shape(b2, STL2, STL3, 0, 1.2f);
    }

    static void Wind(float w, Color c, params float[] v) { Ln(OL, w + 5, v); Ln(c, w, v); }

    static void PinionGust()
    {
        Feather(40, 84, 76, 13, -60, true, 2.2f);
        Wind(5, C(200, 224, 240), 60, 34, 92, 28, 116, 40, 118, 58);
        Wind(5, C(200, 224, 240), 64, 60, 98, 56, 120, 70, 116, 88);
        Wind(5, C(200, 224, 240), 62, 88, 92, 90, 108, 104, 100, 118);
    }

    static void PinionUpdraft()
    {
        Feather(64, 70, 92, 16, -90, true, 2.2f);
        Wind(5, C(200, 224, 240), 22, 120, 18, 90, 28, 58, 22, 30);
        Wind(5, C(200, 224, 240), 106, 120, 110, 90, 100, 58, 106, 30);
        Wind(4, C(240, 246, 250), 50, 124, 64, 112, 78, 124);
    }

    static void PinionVolley()
    {
        for (int i = 0; i < 5; i++)
        {
            float y = 24 + i * 20, x = 70 + (i % 2) * 12;
            Wind(3, C(200, 224, 240), x - 58, y + 2, x - 30, y + 2);
            Feather(x, y, 58, 9, -4 + (i - 2) * 4, true, 1.6f);
        }
    }

    // =====================================================================================================
    delegate void Painter();
    static string One(string dir, string name, int s, Painter p) { Begin(s); p(); return End(Path.Combine(dir, name)); }
    public static string[] All(string items, string carey)
    {
        var f = new List<string>();
        f.Add(One(items, "RocPinion.png", 256, RocPinion));
        f.Add(One(items, "CareyMantle.png", 256, CareyMantle));
        f.Add(One(items, "RocDown.png", 256, RocDown));
        f.Add(One(items, "CareyTalon.png", 256, CareyTalon));
        f.Add(One(items, "GizzardStones.png", 256, GizzardStones));
        f.Add(One(items, "CareyWishbone.png", 256, CareyWishbone));
        f.Add(One(items, "SurveyBand.png", 256, SurveyBand));
        f.Add(One(items, "PetrelBottle.png", 256, PetrelBottle));
        f.Add(One(items, "StormNet.png", 256, StormNet));
        f.Add(One(items, "HarpoonGun.png", 256, HarpoonGun));
        f.Add(One(carey, "NetCast.png", 256, NetCast));
        f.Add(One(carey, "HarpoonShot.png", 128, HarpoonShot));
        f.Add(One(carey, "Quill.png", 128, Quill));
        f.Add(One(carey, "PinionGust.png", 128, PinionGust));
        f.Add(One(carey, "PinionUpdraft.png", 128, PinionUpdraft));
        f.Add(One(carey, "PinionVolley.png", 128, PinionVolley));
        return f.ToArray();
    }

    // Contact sheet: every sprite at 128 and 64 px, on a mid-blue and a mid-brown ground.
    public static void Sheet(string[] files, string outPath)
    {
        int per = 5, cw = 204, chh = 136; int rowsPer = (files.Length + per - 1) / per;
        Color[] bgs = new Color[] { C(52, 92, 132), C(110, 84, 58) };
        using (var bmp = new Bitmap(per * cw, rowsPer * chh * 2, PixelFormat.Format32bppArgb))
        using (var gg = Graphics.FromImage(bmp))
        {
            gg.InterpolationMode = InterpolationMode.HighQualityBicubic; gg.PixelOffsetMode = PixelOffsetMode.HighQuality;
            for (int b = 0; b < 2; b++)
            {
                using (var br = new SolidBrush(bgs[b])) gg.FillRectangle(br, 0, b * rowsPer * chh, per * cw, rowsPer * chh);
                for (int i = 0; i < files.Length; i++)
                    using (var im = Image.FromFile(files[i]))
                    {
                        int x = (i % per) * cw, y = b * rowsPer * chh + (i / per) * chh;
                        gg.DrawImage(im, new Rectangle(x + 4, y + 4, 128, 128)); gg.DrawImage(im, new Rectangle(x + 136, y + 36, 64, 64));
                    }
            }
            bmp.Save(outPath, ImageFormat.Png);
        }
    }
}
'@
$files = [CareyLootArt]::All((Resolve-Path $items).Path, (Resolve-Path $carey).Path)
$files | ForEach-Object { Write-Host "wrote $_" }
if ($Sheet) {
    New-Item -ItemType Directory -Force (Split-Path $Sheet) | Out-Null
    [CareyLootArt]::Sheet($files, $Sheet)
    Write-Host "sheet $Sheet"
}
