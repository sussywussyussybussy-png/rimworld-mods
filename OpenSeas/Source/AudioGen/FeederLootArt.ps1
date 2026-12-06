# The Feeder's loot art and the feederkin body (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File FeederLootArt.ps1 [-Mod <mod root>] [-Sheet <contact sheet .png>]
# Writes, under Textures\OpenSeas\Items (256 px): Hammerfall, Ampullae, GulletStone, FeederHide, SecondHeart,
# LamentHorn, DrifterPacked; and under Textures\OpenSeas\Feederkin (512 px): Feederkin_south / _north / _east.
# Everything is vector-painted with System.Drawing at 4x and box-filtered down in premultiplied alpha, so edges
# are clean and there is no colour fringe. -Sheet also writes a contact sheet (each sprite at 128 and 64 px on a
# blue and a brown ground) for checking how they read small.
param([string]$Mod = (Join-Path $PSScriptRoot '..\..'), [string]$Sheet = '')
$ErrorActionPreference = 'Stop'
$items = Join-Path $Mod 'Textures\OpenSeas\Items'
$kin = Join-Path $Mod 'Textures\OpenSeas\Feederkin'
New-Item -ItemType Directory -Force $items, $kin | Out-Null
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.IO;

public static class FeederLootArt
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

    // ---------- helpers: the Feeder's own vocabulary ----------
    // Plates: a jittered brick pattern of slabs with dark seams and a dull red-brown line down each seam.
    static void Plates(GraphicsPath clip, float cx, float cy, float ang, float cw, float ch, int seed, float sw, int vary)
    {
        var st = ClipTo(clip); RectangleF bb = clip.GetBounds();
        float ddx = bb.X + bb.Width / 2 - cx, ddy = bb.Y + bb.Height / 2 - cy;
        float R = (float)Math.Sqrt(bb.Width * bb.Width + bb.Height * bb.Height) * 0.5f + Math.Max(cw, ch) + (float)Math.Sqrt(ddx * ddx + ddy * ddy);
        g.TranslateTransform(cx, cy); g.RotateTransform(ang);
        int rows = (int)(2 * R / ch) + 2, cols = (int)(2 * R / (cw * 0.5f)) + 4; var rnd = new Random(seed);
        var V = new PointF[rows + 1, cols + 1];
        for (int r = 0; r <= rows; r++)
            for (int k = 0; k <= cols; k++)
                V[r, k] = new PointF(-R + k * cw * 0.5f + (float)(rnd.NextDouble() - 0.5) * cw * 0.24f, -R + r * ch + (float)(rnd.NextDouble() - 0.5) * ch * 0.34f);
        var polys = new List<PointF[]>();
        for (int r = 0; r < rows; r++)
            for (int k = (r & 1); k + 2 <= cols; k += 2)
                polys.Add(new PointF[] { V[r, k], V[r, k + 1], V[r, k + 2], V[r + 1, k + 2], V[r + 1, k + 1], V[r + 1, k] });
        foreach (var p in polys)
        {
            double t = rnd.NextDouble();
            using (var br = new SolidBrush(t < 0.5 ? A((int)(vary * (0.5 - t) * 2), WHITE) : A((int)(vary * 1.4 * (t - 0.5) * 2), C(0, 0, 0)))) g.FillPolygon(br, p);
        }
        using (var pen = new Pen(SEAMD, sw * 2.3f)) { pen.LineJoin = LineJoin.Round; foreach (var p in polys) g.DrawPolygon(pen, p); }
        using (var pen = new Pen(A(46, C(200, 210, 230)), sw))
            foreach (var p in polys) g.DrawLines(pen, new PointF[] { new PointF(p[0].X + sw, p[0].Y + sw * 1.7f), new PointF(p[1].X, p[1].Y + sw * 1.7f), new PointF(p[2].X - sw, p[2].Y + sw * 1.7f) });
        using (var pen = new Pen(SEAM, sw)) { pen.LineJoin = LineJoin.Round; foreach (var p in polys) g.DrawPolygon(pen, p); }
        g.Restore(st);
    }
    // One blunt peg tooth, base at (x,y), pointing along angDeg (0 = +x, 90 = down).
    static void Tooth(float x, float y, float w, float len, float angDeg, float ow)
    {
        var st = g.Save(); g.TranslateTransform(x, y); g.RotateTransform(angDeg - 90);
        using (var p = Curve(0.5f, -w / 2, -len * 0.25f, -w * 0.5f, len * 0.5f, 0, len, w * 0.5f, len * 0.5f, w / 2, -len * 0.25f))
        {
            Shape(p, BN1, BN2, 0, ow);
            var c = ClipTo(p); Ln(A(120, BN3), w * 0.3f, w * 0.34f, 0, w * 0.3f, len * 0.6f, 0, len * 0.96f); Ln(A(170, WHITE), w * 0.16f, -w * 0.2f, len * 0.15f, -w * 0.2f, len * 0.5f); g.Restore(c);
        }
        g.Restore(st);
    }
    static void ToothRow(float x0, float y0, float x1, float y1, int n, float w, float len, float angDeg, float ow)
    {
        for (int i = 0; i < n; i++)
        {
            float t = n == 1 ? 0.5f : i / (n - 1f); float k = (i % 2 == 0) ? 1f : 0.86f;
            Tooth(x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, w * k, len * k, angDeg, ow);
        }
    }
    // A cluster of small dull-amber eyes in a dark socket.
    static void Eyes(float cx, float cy, float r, int n, int seed)
    {
        var rnd = new Random(seed);
        using (var s = Ell(cx, cy, r, r * 0.94f)) Shape(s, C(34, 20, 20), C(14, 10, 12), 90, Math.Max(1f, r * 0.09f));
        for (int i = 0; i < n; i++)
        {
            float a = (float)(i * 2 * Math.PI / Math.Max(1, n - 1) + rnd.NextDouble() * 0.5 + 0.4);
            float d = i == 0 ? 0 : r * 0.6f; float er = i == 0 ? r * 0.33f : r * (0.23f + (float)rnd.NextDouble() * 0.07f);
            Eye(cx + (float)Math.Cos(a) * d, cy + (float)Math.Sin(a) * d, er);
        }
    }
    static void Eye(float ex, float ey, float er)
    {
        using (var e = Ell(ex, ey, er, er)) Shape(e, AM1, AM2, 70, Math.Max(0.8f, er * 0.24f));
        using (var h = Ell(ex - er * 0.3f, ey - er * 0.34f, er * 0.34f, er * 0.28f)) Flat(h, C(255, 240, 190));
    }
    // Rope: an outlined cord with slanted strand marks.
    static void Rope(PointF[] pts, float w, Color a, Color b, float ow)
    {
        var P = new List<PointF>(); var T = new List<PointF>(); Walk(pts, w * 0.75f, P, T);
        var dense = new List<PointF>(); var dt = new List<PointF>(); Walk(pts, 1.5f, dense, dt); var arr = dense.ToArray();
        using (var pen = new Pen(OL, w + 2 * ow)) { pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round; pen.LineJoin = LineJoin.Round; g.DrawLines(pen, arr); }
        using (var pen = new Pen(a, w)) { pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round; pen.LineJoin = LineJoin.Round; g.DrawLines(pen, arr); }
        using (var pen = new Pen(b, Math.Max(1f, w * 0.22f)))
            for (int i = 1; i < P.Count - 1; i++)
            {
                float nx = -T[i].Y, ny = T[i].X, h = w * 0.42f, s = w * 0.26f;
                g.DrawLine(pen, P[i].X - nx * h - T[i].X * s, P[i].Y - ny * h - T[i].Y * s, P[i].X + nx * h + T[i].X * s, P[i].Y + ny * h + T[i].Y * s);
            }
    }

    // =====================================================================================================
    // 1. Hammerfall: the torn-off hammer arm lashed to a bone haft. Painted lying along +x, then turned 45 degrees.
    static void Hammerfall()
    {
        g.TranslateTransform(143, 118.5f); g.RotateTransform(-45); g.ScaleTransform(0.94f, 0.94f); float ow = 4f;
        var haftPts = Pts(-166, 0, -80, 1.5f, 0, -1, 54, 0); var haftW = new float[] { 7.5f, 6.5f, 6.5f, 8f };
        using (var haft = Taper(haftPts, haftW))
        using (var k1 = Ell(-168, -6.5f, 9.5f, 8.5f))
        using (var k2 = Ell(-168, 6.5f, 9.5f, 8.5f))
        {
            Outline(haft, ow); Outline(k1, ow); Outline(k2, ow);
            Fill(k1, BN1, BN2, 90); Fill(k2, BN2, BN3, 90); Fill(haft, BN1, BN2, 90);
            var c = ClipTo(haft); Ln(A(130, BN3), 4, -158, 5.5f, -60, 6.5f, 50, 5); Ln(A(150, WHITE), 2.2f, -148, -3, -60, -2, 20, -3.5f); g.Restore(c);
        }
        // grip: dark hide wrap
        var gripPts = Pts(-148, 0.5f, -100, 1.5f);
        using (var grip = Taper(gripPts, 9f, 9f))
        {
            Shape(grip, C(84, 62, 58), C(46, 34, 36), 90, 3.2f);
            var c = ClipTo(grip); for (int i = 0; i < 6; i++) Ln(C(30, 22, 24), 2.2f, -144 + i * 9, -10, -138 + i * 9, 11); g.Restore(c);
        }
        // teeth on the leading edge (under the slab, so their roots are buried)
        ToothRow(76, -52, 79, 34, 5, 16, 19, 0, 2.6f);
        // the torn end: raw flesh and a stub of bone
        using (var bone = Taper(Pts(53, 48, 55, 77), 7.5f, 6.5f)) Shape(bone, BN1, BN3, 0, 3f);
        using (var flesh = Poly(29, 44, 81, 44, 79, 65, 72, 58, 67, 70, 43, 69, 39, 58, 32, 65))
            Shape(flesh, C(176, 62, 58), C(104, 30, 38), 90, ow);
        // the slab of crossbar: tip (with the eyes) up-left, torn end down-right
        var slab = new GraphicsPath();
        slab.AddCurve(Pts(27, 50, 25, 10, 27, -36, 33, -76, 45, -99, 61, -98, 71, -74, 78, -30, 81, 12, 81, 50), 0.5f);
        slab.AddLines(Pts(81, 50, 74, 59, 67, 49, 60, 60, 53, 50, 45, 60, 37, 49, 27, 50)); slab.CloseFigure();
        Shape(slab, SL1, SL3, 90, ow);
        Plates(slab, 54, -22, 8, 36, 28, 11, 1.7f, 30);
        {
            var c = ClipTo(slab);
            Ln(A(210, SEAMD), 5, 75, -62, 78, -10, 78, 42);                // gum line behind the teeth
            Ln(A(80, WHITE), 3.5f, 31, -30, 36, -72, 46, -93);            // light on the back of the tip
            Ln(A(120, C(0, 0, 0)), 7, 28, 48, 54, 54, 81, 48);            // shadow at the tear
            g.Restore(c);
        }
        Eyes(51, -74, 13.5f, 6, 5);
        // lashings: kelp rope round the haft and crossed over the slab
        for (int i = 0; i < 3; i++) Rope(Pts(-2 + i * 9, -10, 0 + i * 9, 10), 6.5f, KP1, KP2, 2.6f);
        Rope(Pts(25, -24, 54, -2, 83, 21), 6.5f, KP1, KP2, 2.6f);
        Rope(Pts(25, 24, 54, 2, 83, -21), 6.5f, KP1, KP2, 2.6f);
        slab.Dispose();
    }

    // 2. Feeder ampullae: jelly sacs on a strip of hide.
    static void Sac(float cx, float cy, float r, int seed)
    {
        var rnd = new Random(seed); float wob = (float)(rnd.NextDouble() * 0.1);
        using (var p = EllRot(cx, cy, r * (1 + wob), r * (1 - wob * 0.6f), (float)rnd.NextDouble() * 180))
        {
            Shape(p, C(222, 238, 240), C(120, 164, 188), 80, 3.4f);
            var c = ClipTo(p);
            Glow(cx + r * 0.05f, cy + r * 0.12f, r * 0.8f, r * 0.8f, A(235, C(236, 250, 255)));
            Glow(cx + r * 0.1f, cy + r * 0.15f, r * 0.34f, r * 0.3f, A(170, C(96, 150, 196)));
            using (var pen = new Pen(A(110, C(60, 100, 140)), r * 0.2f)) g.DrawArc(pen, cx - r * 0.86f, cy - r * 0.86f, r * 1.72f, r * 1.72f, 20, 120);
            g.Restore(c);
        }
        using (var h = EllRot(cx - r * 0.36f, cy - r * 0.42f, r * 0.3f, r * 0.17f, -35)) Flat(h, A(235, WHITE));
        using (var h = Ell(cx - r * 0.02f, cy - r * 0.62f, r * 0.08f, r * 0.08f)) Flat(h, A(220, WHITE));
    }
    static void Thread(params float[] v) { Ln(OL, 7f, v); Ln(C(232, 202, 196), 3.2f, v); }
    static void Ampullae()
    {
        float ow = 4f;
        g.TranslateTransform(0, -14); Glow(128, 112, 104, 84, A(80, C(170, 220, 255)));
        Thread(66, 186, 54, 208, 64, 228, 50, 244); Thread(120, 194, 130, 216, 118, 238);
        Thread(190, 180, 204, 202, 194, 222, 206, 240); Thread(158, 192, 162, 212, 154, 226);
        using (var hide = Curve(0.5f, 24, 170, 48, 146, 100, 150, 152, 144, 206, 140, 234, 158, 224, 182, 180, 190, 130, 198, 80, 196, 40, 190))
        using (var raw = Shift(hide, 0, 10))
        {
            Shape(raw, FL1, FL2, 90, ow); Shape(hide, SL2, SL3, 90, ow);
            Plates(hide, 128, 170, -4, 38, 24, 3, 1.7f, 30);
        }
        Sac(128, 76, 30, 1); Sac(82, 98, 27, 2); Sac(176, 94, 29, 3);
        Sac(52, 138, 20, 4); Sac(208, 132, 21, 5);
        Sac(106, 134, 31, 6); Sac(158, 136, 30, 7); Sac(132, 164, 17, 8);
    }

    // 3. Gullet stone.
    static void GulletStone()
    {
        float ow = 4.5f;
        g.TranslateTransform(0, -10); using (var b = Taper(Pts(66, 192, 34, 214), 9f, 8f)) Shape(b, BN1, BN3, 90, 3.2f);
        using (var k = Ell(30, 210, 10, 9)) Shape(k, BN1, BN2, 90, 3.2f);
        using (var k = Ell(37, 221, 9, 8)) Shape(k, BN2, BN3, 90, 3.2f);
        Tooth(196, 84, 34, 46, -50, 3.2f);
        using (var stone = Curve(0.5f, 26, 158, 40, 104, 78, 68, 128, 50, 184, 66, 228, 112, 232, 164, 196, 204, 128, 216, 62, 206))
        {
            Shape(stone, C(52, 82, 70), C(10, 20, 18), 62, ow);
            var c = ClipTo(stone);
            Glow(104, 104, 90, 70, A(110, C(120, 176, 150)));
            Ln(A(120, C(8, 16, 14)), 5, 40, 156, 104, 176, 178, 164, 222, 134);
            Ln(A(90, C(8, 16, 14)), 4, 60, 190, 120, 204, 190, 192);
            Ln(A(70, C(150, 220, 196)), 5, 196, 186, 164, 205, 122, 211);
            g.Restore(c);
            using (var p = Poly(150, 122, 173, 113, 180, 129, 161, 140)) Shape(p, BN1, BN2, 90, 2.6f);
            using (var p = Poly(88, 160, 110, 153, 117, 168, 98, 177)) Shape(p, BN2, BN3, 90, 2.6f);
            using (var p = Poly(190, 146, 202, 142, 204, 154, 193, 157)) Shape(p, BN1, BN2, 90, 2.2f);
            using (var p = Poly(56, 136, 70, 122, 84, 130, 76, 146)) Shape(p, BN1, BN2, 90, 2.6f);
            Ln(A(235, WHITE), 7.5f, 66, 108, 84, 84, 114, 70);
            using (var h = Ell(136, 64, 5.5f, 4)) Flat(h, A(225, WHITE));
        }
    }

    // 4. Feeder hide: a slab folded once; plates out, raw side in.
    static void FeederHide()
    {
        float ow = 4.5f;
        // Lower layer L lies raw side up; the upper layer U is folded over it from the left, plates up, and stops
        // short, so a pale strip of the raw side shows on the right.
        using (var L = Curve(0.14f, 28, 124, 100, 96, 176, 72, 212, 104, 242, 136, 170, 166, 96, 194, 60, 160))
        using (var Lu = Shift(L, 0, 11))
        using (var U = Curve(0.14f, 28, 104, 80, 82, 132, 62, 150, 96, 180, 96, 192, 130, 144, 150, 96, 172, 60, 138))
        using (var Uu = Shift(U, 0, 13))
        using (var fold = Curve(0.35f, 28, 100, 62, 136, 97, 174, 98, 204, 60, 172, 26, 136, 16, 116))
        {
            Outline(L, ow); Outline(Lu, ow); Fill(Lu, SL3, C(30, 32, 42), 90);
            Outline(L, 1.6f); Fill(L, FL1, FL2, 20);
            {
                var c = ClipTo(L);
                Ln(A(120, C(150, 70, 74)), 3, 150, 118, 200, 112, 226, 134); Ln(A(120, C(150, 70, 74)), 3, 170, 150, 206, 140);
                Ln(A(120, WHITE), 3, 186, 86, 204, 104);
                using (var sh = Shift(Uu, 7, 7)) Flat(sh, A(90, C(60, 20, 30)));     // shadow of the upper layer
                g.Restore(c);
            }
            Shape(Uu, FL2, C(140, 84, 88), 90, 3.6f);
            Shape(fold, SL2, SL3, 90, ow); Plates(fold, 56, 150, 46, 30, 22, 9, 1.8f, 24);
            Outline(U, 3.6f); Fill(U, SL1, SL2, 60);
            Plates(U, 110, 112, -22, 44, 31, 4, 2f, 32);
            var c2 = ClipTo(U); Ln(A(70, WHITE), 4, 40, 104, 84, 86, 128, 68); g.Restore(c2);
        }
    }

    // 5. The second heart.
    static void Vessel(float x0, float y0, float x1, float y1, float w)
    {
        using (var t = Taper(Pts(x0, y0, x1, y1), w, w * 0.9f)) Shape(t, C(140, 44, 48), C(72, 18, 28), 0, 4f);
        float ang = (float)(Math.Atan2(y1 - y0, x1 - x0) * 180 / Math.PI);
        using (var rim = EllRot(x1, y1, w * 0.62f, w * 1.12f, ang)) Shape(rim, C(226, 196, 184), C(180, 140, 132), 90, 3.2f);
        using (var hole = EllRot(x1 + (x1 - x0) * 0.01f, y1 + (y1 - y0) * 0.01f, w * 0.3f, w * 0.68f, ang)) Flat(hole, C(34, 8, 14));
    }
    static void SecondHeart()
    {
        float ow = 4.5f;
        g.TranslateTransform(-15, -5); Glow(130, 140, 108, 112, A(34, C(255, 90, 50)));
        Vessel(104, 80, 78, 36, 11); Vessel(152, 70, 170, 28, 13); Vessel(196, 124, 234, 108, 9); Vessel(108, 220, 92, 242, 8.5f);
        using (var body = Curve(0.5f, 96, 66, 140, 52, 186, 74, 212, 122, 198, 176, 164, 220, 120, 234, 82, 212, 50, 168, 60, 108))
        {
            Shape(body, C(104, 22, 32), C(22, 6, 14), 68, ow);
            var c = ClipTo(body);
            Glow(134, 142, 52, 66, A(190, C(232, 84, 44)));
            Glow(134, 142, 22, 30, A(150, C(255, 176, 100)));
            Ln(A(120, C(28, 6, 12)), 3.5f, 96, 70, 80, 140, 104, 226);
            Ln(A(120, C(28, 6, 12)), 3.5f, 170, 70, 190, 140, 150, 222);
            // cartilage rings
            float[][] rings = new float[][] { new float[] { 60, 92, 128, 108, 204, 86 }, new float[] { 46, 142, 130, 164, 214, 138 }, new float[] { 60, 192, 124, 212, 200, 186 } };
            foreach (var r in rings)
            {
                Ln(OL, 16.5f, r); Ln(BN2, 10, r);
                Ln(BN1, 4, r[0], r[1] - 2.5f, r[2], r[3] - 2.5f, r[4], r[5] - 2.5f);
            }
            Ln(A(150, WHITE), 4.5f, 76, 128, 80, 118); Ln(A(130, WHITE), 4.5f, 82, 84, 96, 72);
            g.Restore(c);
            using (var pen = new Pen(OL, 2.4f)) g.DrawPath(pen, body);
        }
    }

    // 6. The lament horn.
    static void LamentHorn()
    {
        float ow = 4.2f; g.TranslateTransform(-9, -6);
        var cl = Pts(36, 222, 94, 208, 152, 172, 194, 118, 214, 54); var w = new float[] { 5.5f, 8, 12, 18, 25, 31 };
        using (var horn = Taper(cl, w))
        {
            Shape(horn, BN1, BN2, 40, ow);
            var c = ClipTo(horn);
            LnP(A(120, BN3), 10, OffsetLine(cl, w, 0, 1, u => 0.78f));
            LnP(A(140, WHITE), 3.5f, OffsetLine(cl, w, 0.05f, 0.95f, u => -0.55f));
            LnP(C(146, 120, 88), 2.6f, OffsetLine(cl, w, 0.56f, 0.9f, u => -0.14f + 0.2f * (float)Math.Sin(u * 62)));
            LnP(C(146, 120, 88), 2.6f, OffsetLine(cl, w, 0.56f, 0.9f, u => 0.36f + 0.2f * (float)Math.Sin(u * 62 + 1.2f)));
            g.Restore(c);
        }
        // hide grip wrap
        using (var wrap = Taper(cl, w, 0.2f, 0.47f, 1.14f))
        {
            Shape(wrap, C(92, 68, 62), C(46, 34, 36), 40, 3.2f);
            for (int i = 1; i < 6; i++) Band(cl, w, 0.2f + i * 0.045f, 2.2f, C(30, 22, 24), 0, 0);
        }
        Band(cl, w, 0.2f, 5, RP1, 2.5f, 2.4f); Band(cl, w, 0.47f, 5, RP1, 3f, 2.4f);
        // mouthpiece: a carved cup and bead
        Band(cl, w, 0.075f, 4.5f, BN1, 2.5f, 2.6f);
        using (var cup = EllRot(34, 222.5f, 5.5f, 10, -14)) Shape(cup, BN1, BN3, 0, 3f);
        // bell: rim and dark mouth
        Band(cl, w, 0.955f, 6, BN1, 3.5f, 3f);
        using (var mouth = EllRot(214.5f, 52, 31, 11, 17.5f))
        {
            Shape(mouth, BN1, BN2, 0, ow);
            using (var inner = EllRot(214.5f, 52, 25, 6.5f, 17.5f)) Fill(inner, C(70, 48, 42), C(26, 18, 20), 0);
        }
    }

    // 7. The Drifter, packed: a black hull folded shut, roped, pearls along the keel.
    static void Pearl(float x, float y, float r)
    {
        using (var p = Ell(x, y, r, r))
        {
            Shape(p, C(252, 250, 244), C(170, 176, 204), 60, 3f);
            var c = ClipTo(p); Glow(x + r * 0.3f, y + r * 0.35f, r * 0.7f, r * 0.7f, A(120, C(240, 190, 210))); g.Restore(c);
        }
        using (var h = Ell(x - r * 0.3f, y - r * 0.32f, r * 0.3f, r * 0.3f)) Flat(h, WHITE);
    }
    static void DrifterPacked()
    {
        g.TranslateTransform(0, 12); float ow = 4.5f; Color W1 = C(60, 62, 78), W2 = C(18, 18, 24), WL = C(92, 96, 118);
        // prow and sternpost
        using (var prow = Taper(Pts(196, 100, 224, 84, 238, 58, 228, 36), 13, 10, 7, 4.5f)) Shape(prow, W1, W2, 90, ow);
        using (var stern = Taper(Pts(44, 122, 22, 100, 18, 74), 11, 8, 4.5f)) Shape(stern, W1, W2, 90, ow);
        // rib ends standing out of the fold
        for (int i = 0; i < 4; i++)
            using (var rib = Taper(Pts(80 + i * 31, 86 - (i == 1 || i == 2 ? 4 : 0), 76 + i * 31, 56 - (i == 1 || i == 2 ? 4 : 0)), 5.5f, 4f)) Shape(rib, WL, W1, 90, 3.4f);
        using (var hull = Curve(0.5f, 20, 114, 62, 86, 128, 74, 196, 82, 232, 100, 214, 142, 170, 180, 128, 190, 84, 182, 44, 152))
        {
            Shape(hull, W1, W2, 90, ow);
            var c = ClipTo(hull);
            for (int k = 0; k < 4; k++)
            {
                float y = 98 + k * 24;
                Ln(C(8, 8, 12), 3.2f, 22, 116 + k * 3, 128, y + 2.5f, 230, 102 + k * 5);
                Ln(WL, 2f, 22, 114 + k * 3, 128, y, 230, 100 + k * 5);
            }
            Ln(A(90, WHITE), 4, 60, 92, 128, 81, 194, 88);
            g.Restore(c);
        }
        // rope
        Rope(Pts(24, 120, 128, 134, 230, 108), 7f, RP1, RP2, 2.6f);
        float[] xs = new float[] { 70, 128, 186 }; float[] tops = new float[] { 80, 70, 76 }; float[] bots = new float[] { 180, 194, 172 };
        for (int i = 0; i < 3; i++) Rope(Pts(xs[i] - 4, tops[i], xs[i] + 6, 132, xs[i] - 2, bots[i]), 8f, RP1, RP2, 2.8f);
        using (var knot = Ell(133, 133, 9.5f, 8.5f)) Shape(knot, RP1, RP2, 90, 2.8f);
        // pearls along the keel
        float[] px = new float[] { 56, 82, 110, 146, 174, 200 }; float[] py = new float[] { 162, 178, 188, 188, 177, 158 };
        for (int i = 0; i < 6; i++) Pearl(px[i], py[i], 10.5f);
    }

    // =====================================================================================================
    // 8. Feederkin. 512 canvas = 2x2 tiles. Torso centre (256,286), head centre (256,158).
    const float KO = 6f;
    static void Mirror(float cx, Action a) { a(); var st = g.Save(); g.TranslateTransform(2 * cx, 0); g.ScaleTransform(-1, 1); a(); g.Restore(st); }
    static GraphicsPath KinHead() { return Curve(0.5f, 256, 100, 326, 104, 382, 116, 410, 146, 406, 186, 374, 208, 328, 206, 256, 214, 184, 206, 138, 208, 106, 186, 102, 146, 130, 116, 186, 104); }
    static GraphicsPath KinTorso() { return Curve(0.55f, 256, 196, 318, 210, 340, 262, 332, 326, 300, 378, 256, 392, 212, 378, 180, 326, 172, 262, 194, 210); }
    static void KinArm()
    {
        using (var arm = Curve(0.45f, 190, 222, 152, 256, 124, 326, 110, 404, 150, 372, 180, 316, 200, 260))
        {
            Shape(arm, SL2, SL3, 60, KO);
            var c = ClipTo(arm); Ln(SEAMD, 5.5f, 178, 244, 150, 312, 124, 384); Ln(SEAM, 2.4f, 178, 244, 150, 312, 124, 384);
            Ln(A(70, WHITE), 4, 172, 240, 142, 290, 124, 340); g.Restore(c);
        }
    }
    static void KinHip()
    {
        using (var f = Curve(0.4f, 208, 336, 170, 356, 136, 418, 176, 400, 214, 376))
        {
            Shape(f, SL2, SL3, 60, KO);
            var c = ClipTo(f); Ln(SEAMD, 5, 196, 352, 150, 406); Ln(SEAM, 2.2f, 196, 352, 150, 406); g.Restore(c);
        }
    }
    static void KinTail(PointF[] pts, float[] w, bool outline)
    {
        using (var t = Taper(pts, w))
        {
            if (outline) Outline(t, KO); Fill(t, SL2, SL3, 90);
            var c = ClipTo(t);
            for (int i = 1; i < 6; i++) { Band(pts, w, 0.1f + i * 0.14f, 5.5f, SEAMD, 2, 0); Band(pts, w, 0.1f + i * 0.14f, 2.4f, SEAM, 2, 0); }
            LnP(A(60, WHITE), 4, OffsetLine(pts, w, 0.05f, 0.9f, u => -0.5f));
            g.Restore(c);
        }
    }
    static void KinSouth()
    {
        KinTail(Pts(262, 356, 294, 420, 350, 452, 400, 426, 410, 384), new float[] { 30, 27, 21, 13, 4 }, true);
        Mirror(256, KinHip); Mirror(256, KinArm);
        using (var torso = KinTorso())
        {
            Shape(torso, SL2, SL3, 90, KO);
            Plates(torso, 256, 290, 0, 50, 38, 21, 2.4f, 26);
            using (var belly = Curve(0.55f, 256, 206, 298, 228, 306, 286, 292, 350, 256, 384, 220, 350, 206, 286, 214, 228))
            {
                Shape(belly, BL1, BL2, 90, 3.2f);
                var c = ClipTo(belly);
                for (int i = 0; i < 5; i++) { float y = 246 + i * 31; Ln(C(84, 92, 110), 3.4f, 200, y - 4, 256, y + 7, 312, y - 4); }
                Glow(256, 330, 60, 70, A(60, C(0, 0, 0)));
                g.Restore(c);
            }
        }
        using (var head = KinHead())
        {
            Shape(head, SL1, SL3, 90, KO);
            Plates(head, 256, 150, 0, 62, 44, 8, 2.6f, 28);
            var c = ClipTo(head); Ln(A(70, WHITE), 6, 150, 120, 256, 108, 362, 120); g.Restore(c);
            // the maw along the lower front edge
            ToothRowMaw();
            Eyes(134, 160, 23, 6, 3); Eyes(378, 160, 23, 6, 4);
        }
    }
    static void ToothRowMaw()
    {
        using (var maw = Curve(0.5f, 172, 182, 256, 186, 340, 182, 336, 202, 256, 210, 176, 202))
        {
            Shape(maw, C(58, 16, 22), C(26, 8, 12), 90, 3.4f);
            ToothRow(186, 186, 326, 186, 9, 15, 17, 90, 2.6f);
        }
    }
    static void KinNorth()
    {
        Mirror(256, KinHip); Mirror(256, KinArm);
        // the tail grows out of the back toward the viewer: one outline round torso and tail together
        var tp = Pts(254, 330, 222, 414, 162, 452, 110, 426, 100, 384); var tw = new float[] { 30, 28, 21, 13, 4 };
        using (var torso = KinTorso())
        {
            Outline(torso, KO); using (var t = Taper(tp, tw)) Outline(t, KO);
            Fill(torso, SL2, SL3, 90);
            Plates(torso, 256, 290, 0, 50, 36, 31, 2.4f, 28);
        }
        KinTail(tp, tw, false);
        // dorsal ridge
        for (int i = 0; i < 5; i++)
        {
            float y = 232 + i * 31; float s = 1f - i * 0.07f;
            using (var sc = Curve(0.5f, 256, y - 17 * s, 256 + 13 * s, y, 256, y + 19 * s, 256 - 13 * s, y)) Shape(sc, SL1, SL2, 0, 3.2f);
        }
        using (var head = KinHead())
        {
            Shape(head, SL1, SL3, 90, KO);
            Plates(head, 256, 150, 0, 62, 44, 18, 2.6f, 28);
            var c = ClipTo(head); Ln(A(70, WHITE), 6, 150, 120, 256, 108, 362, 120); Glow(256, 214, 150, 40, A(90, C(0, 0, 0))); g.Restore(c);
            using (var sc = Curve(0.5f, 256, 128, 271, 156, 256, 190, 241, 156)) Shape(sc, SL1, SL2, 0, 3.2f);
        }
        // eyes just showing round the tips
        Eye(109, 146, 7.5f); Eye(103, 165, 8f); Eye(110, 184, 7f); Eye(403, 146, 7.5f); Eye(409, 165, 8f); Eye(402, 184, 7f);
    }
    static void KinEast()
    {
        KinTail(Pts(232, 352, 196, 408, 136, 432, 84, 404), new float[] { 30, 25, 15, 4 }, true);
        using (var f = Curve(0.4f, 268, 362, 254, 398, 226, 448, 266, 428, 294, 384)) Shape(f, SL2, SL3, 60, KO);
        // low dorsal ridge down the back
        float[] rx = new float[] { 207, 197, 197, 207 }; float[] ry = new float[] { 238, 276, 316, 354 };
        for (int i = 0; i < 4; i++) using (var b = Curve(0.5f, rx[i] - 15, ry[i] + 2, rx[i] + 8, ry[i] - 18, rx[i] + 12, ry[i] + 20)) Shape(b, SL1, SL2, 0, KO);
        using (var torso = Curve(0.55f, 252, 196, 300, 212, 322, 264, 316, 330, 292, 380, 254, 394, 214, 378, 196, 322, 196, 258, 214, 210))
        {
            Shape(torso, SL2, SL3, 0, KO);
            Plates(torso, 240, 290, 8, 48, 36, 41, 2.4f, 26);
            var c = ClipTo(torso);
            using (var belly = Curve(0.5f, 296, 200, 332, 264, 326, 336, 298, 392, 258, 404, 282, 340, 292, 270, 278, 212))
            {
                Shape(belly, BL1, BL2, 90, 3.2f);
                var c2 = ClipTo(belly); for (int i = 0; i < 5; i++) { float y = 246 + i * 31; Ln(C(84, 92, 110), 3.4f, 270, y + 6, 300, y + 2, 330, y - 8); } g.Restore(c2);
            }
            g.Restore(c);
            using (var pen = new Pen(OL, 3f)) g.DrawPath(pen, torso);
        }
        // the near arm, swept back
        using (var arm = Curve(0.45f, 254, 224, 232, 262, 212, 330, 196, 406, 236, 374, 260, 318, 274, 260))
        {
            Shape(arm, SL2, SL3, 60, KO);
            var c = ClipTo(arm); Ln(SEAMD, 5.5f, 256, 244, 234, 316, 208, 388); Ln(SEAM, 2.4f, 256, 244, 234, 316, 208, 388);
            Ln(A(70, WHITE), 4, 246, 244, 224, 300, 208, 350); g.Restore(c);
        }
        // head: the crossbar end-on
        using (var head = Curve(0.5f, 268, 100, 318, 110, 346, 148, 340, 190, 302, 212, 250, 214, 208, 200, 194, 158, 212, 116))
        {
            Shape(head, SL1, SL3, 90, KO);
            Plates(head, 268, 152, -6, 58, 42, 51, 2.6f, 28);
            var c = ClipTo(head); Ln(A(70, WHITE), 6, 222, 122, 268, 108, 316, 120); g.Restore(c);
            using (var maw = Curve(0.5f, 350, 166, 338, 194, 306, 210, 274, 212, 286, 196, 316, 188, 338, 166))
            {
                Shape(maw, C(58, 16, 22), C(26, 8, 12), 90, 3.4f);
                Tooth(332, 180, 14, 16, 100, 2.6f); Tooth(316, 190, 13, 15, 96, 2.6f); Tooth(300, 195, 12, 14, 92, 2.6f);
            }
            Eyes(258, 152, 25, 6, 6);
        }
    }

    // =====================================================================================================
    delegate void Painter();
    static string One(string dir, string name, int s, Painter p) { Begin(s); p(); return End(Path.Combine(dir, name)); }
    public static string[] All(string items, string kin)
    {
        var f = new List<string>();
        f.Add(One(items, "Hammerfall.png", 256, Hammerfall));
        f.Add(One(items, "Ampullae.png", 256, Ampullae));
        f.Add(One(items, "GulletStone.png", 256, GulletStone));
        f.Add(One(items, "FeederHide.png", 256, FeederHide));
        f.Add(One(items, "SecondHeart.png", 256, SecondHeart));
        f.Add(One(items, "LamentHorn.png", 256, LamentHorn));
        f.Add(One(items, "DrifterPacked.png", 256, DrifterPacked));
        f.Add(One(kin, "Feederkin_south.png", 512, KinSouth));
        f.Add(One(kin, "Feederkin_north.png", 512, KinNorth));
        f.Add(One(kin, "Feederkin_east.png", 512, KinEast));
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
$files = [FeederLootArt]::All((Resolve-Path $items).Path, (Resolve-Path $kin).Path)
$files | ForEach-Object { Write-Host "wrote $_" }
if ($Sheet) {
    New-Item -ItemType Directory -Force (Split-Path $Sheet) | Out-Null
    [FeederLootArt]::Sheet($files, $Sheet)
    Write-Host "sheet $Sheet"
}
