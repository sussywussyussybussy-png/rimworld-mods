// The pictures of what the Beachcomber leaves behind (Textures\OpenSeas\Crab), painted with the same lit-height canvas
// as the animal itself. Run through CrabMain with the "icons" argument.
using System;
using OpenSeas;
using Layer = OpenSeas.LeviathanArt.Layer;
using V3 = OpenSeas.LeviathanArt.V3;

public static class CrabIcons
{
    static float S(float a, float b, float x) { return LeviathanArt.S(a, b, x); }
    static float Sq(float x) { return x * x; }
    static float Sqrt(float x) { return (float)Math.Sqrt(Math.Max(0f, x)); }
    static float Sin(float x) { return (float)Math.Sin(x); }
    static float Cos(float x) { return (float)Math.Cos(x); }
    static float Fbm(float x, float y) { return LeviathanArt.Fbm(x, y); }
    static float Bell(float x, float w) { return LeviathanArt.Bell(x, w); }

    static Layer Square(int n) { return new Layer(n, n, -1f, 2f, delegate(float s) { return 1f; }); }

    // src over dst: src's middle at (cx, cy) in dst pixels, turned by deg (counter-clockwise), scaled
    static void Blit(FeederTex dst, FeederTex src, float cx, float cy, float deg, float scale)
    {
        double a = deg * Math.PI / 180.0; float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
        float r = (float)Math.Sqrt(src.W * src.W + src.H * src.H) * 0.5f * scale;
        int x0 = Math.Max(0, (int)(cx - r)), x1 = Math.Min(dst.W - 1, (int)(cx + r)), y0 = Math.Max(0, (int)(cy - r)), y1 = Math.Min(dst.H - 1, (int)(cy + r));
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float dx = (x - cx) / scale, dy = (y - cy) / scale;
                float u = dx * ca + dy * sa + src.W * 0.5f, v = -dx * sa + dy * ca + src.H * 0.5f;
                int iu = (int)u, iv = (int)v;
                if (iu < 0 || iv < 0 || iu >= src.W || iv >= src.H) continue;
                int q = (iv * src.W + iu) * 4, o = (y * dst.W + x) * 4;
                float sa2 = src.Px[q + 3] / 255f;
                if (sa2 <= 0.003f) continue;
                float da = dst.Px[o + 3] / 255f, oa = sa2 + da * (1f - sa2);
                for (int k = 0; k < 3; k++) dst.Px[o + k] = (byte)((src.Px[q + k] * sa2 + dst.Px[o + k] * da * (1f - sa2)) / oa);
                dst.Px[o + 3] = (byte)(oa * 255f);
            }
    }

    // ---- chitin: three plates of shed shell, stacked
    static FeederTex Chitin()
    {
        var L = Square(256);
        V3 red = new V3(0.80f, 0.26f, 0.11f), dark = new V3(0.5f, 0.12f, 0.08f), rim = new V3(0.97f, 0.72f, 0.45f), under = new V3(0.9f, 0.8f, 0.62f);
        float[][] pl = { new[] { -0.28f, -0.42f, 0.42f, -0.3f, 0.36f }, new[] { -0.45f, 0.02f, 0.3f, 0.12f, 0.34f }, new[] { -0.2f, 0.4f, 0.5f, 0.34f, 0.3f } };
        for (int n = 0; n < 3; n++)
        {
            float[] p = pl[n]; int nn = n;
            L.Seg(p[0], p[1], p[4], p[2], p[3], p[4] * 0.85f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.9f, dn);
                V3 c = V3.Mix(red, dark, S(0.4f, 0.7f, Fbm(t * 4f + nn * 9f, dn * 3f)) * 0.8f) * (0.85f + 0.3f * Fbm(t * 30f + nn, dn * 12f));
                c = V3.Mix(c, rim, S(0.6f, 0.95f, dn) * 0.8f);
                c = V3.Mix(c, under, S(0.93f, 1f, dn));
                float f1, f2; LeviathanArt.Cell(t * 9f + nn * 5f, dn * 5f, out f1, out f2);
                c = V3.Mix(c, rim, S(0.25f, 0.08f, f1) * 0.5f);
                L.Set(i, c);
                L.Hh[i] = 0.1f * nn + 0.2f * Sqrt(1f - dn * dn) + 0.02f * S(0.25f, 0.08f, f1);
                L.Sp[i] = 0.6f; L.A[i] = k;
            });
        }
        return L.Done(false, 0, -1, null);
    }

    // ---- the pearl: big as a fist, in half the shell it grew in
    static FeederTex Pearl()
    {
        var L = Square(256);
        V3 shellOut = new V3(0.42f, 0.36f, 0.34f), nacre = new V3(0.86f, 0.84f, 0.9f);
        L.Disk(0f, -0.1f, 0.86f, delegate(int i, float dn, float t)
        {
            float x = (i % L.W + 0.5f) / L.W * 2f - 1f, y = L.rowS[i / L.W] + 0.1f;
            float a = (float)Math.Atan2(y + 0.9f, x);
            float flute = 0.5f + 0.5f * Cos(a * 22f);
            V3 c = V3.Mix(nacre, shellOut, S(0.78f, 0.97f, dn));
            c = V3.Mix(c, new V3(0.95f, 0.78f, 0.86f), 0.3f * Bell(dn - 0.45f, 0.2f)) * (0.9f + 0.12f * flute);
            L.Set(i, c);
            L.Hh[i] = 0.25f * dn * dn + 0.03f * flute * dn;
            L.Sp[i] = 0.9f; L.A[i] = S(1f, 0.94f, dn) * S(-1.02f, -0.8f, y - 0.35f * Math.Abs(x));
        });
        L.Disk(0.04f, 0f, 0.44f, delegate(int i, float dn, float t)
        {
            float x = (i % L.W + 0.5f) / L.W * 2f - 1f, y = L.rowS[i / L.W];
            V3 c = V3.Mix(new V3(0.97f, 0.95f, 0.98f), new V3(0.80f, 0.72f, 0.86f), dn * dn);
            c = V3.Mix(c, new V3(0.75f, 0.9f, 0.95f), 0.35f * Bell(Sqrt(Sq(x - 0.18f) + Sq(y + 0.16f)), 0.2f));
            c = V3.Mix(c, new V3(1f, 0.82f, 0.86f), 0.3f * Bell(Sqrt(Sq(x + 0.12f) + Sq(y - 0.05f)), 0.25f));
            L.Set(i, c);
            L.Hh[i] = 0.3f + 0.46f * Sqrt(1f - dn * dn);
            L.Sp[i] = 1f; L.A[i] = S(1f, 0.93f, dn);
        });
        return L.Done(false, 0, -1, null);
    }

    // ---- the castanets: two scallop halves on a cord
    static FeederTex Castanets()
    {
        var L = Square(256);
        V3 red = new V3(0.86f, 0.3f, 0.12f), rim = new V3(0.99f, 0.78f, 0.5f), cord = new V3(0.3f, 0.2f, 0.14f);
        L.Curve(new[] { -0.4f, 0.42f, -0.2f, 0.82f, 0.2f, 0.84f, 0.42f, 0.44f }, delegate(float t) { return 0.045f; }, 8);
        L.End(delegate(int i, float dn, float t) { L.Set(i, cord * (0.8f + 0.4f * (0.5f + 0.5f * Sin(t * 70f)))); L.Hh[i] = 0.05f * (1f - dn * dn); L.A[i] = S(1f, 0.6f, dn); });
        for (int k = -1; k <= 1; k += 2)
        {
            float cx = 0.4f * k, cy = -0.12f, hx = cx, hy = cy + 0.56f; int kk = k;
            L.Disk(cx, cy, 0.56f, delegate(int i, float dn, float t)
            {
                float x = (i % L.W + 0.5f) / L.W * 2f - 1f, y = L.rowS[i / L.W];
                float a = (float)Math.Atan2(y - hy, x - hx);
                float flute = 0.5f + 0.5f * Cos(a * 16f);
                float fromHinge = Sqrt(Sq(x - hx) + Sq(y - hy));
                V3 c = V3.Mix(red, rim, 0.35f * flute + 0.45f * S(0.8f, 1f, dn)) * (0.86f + 0.2f * Fbm(x * 12f, y * 12f));
                c = V3.Mix(c, new V3(0.55f, 0.14f, 0.08f), 0.4f * Bell(Sin(fromHinge * 16f), 0.3f));
                L.Set(i, c);
                L.Hh[i] = (kk < 0 ? 0f : 0.12f) + 0.3f * Sqrt(1f - dn * dn) + 0.035f * flute * dn;
                L.Sp[i] = 0.85f; L.A[i] = S(1f, 0.93f, dn);
            });
        }
        return L.Done(false, 0, -1, null);
    }

    // ---- the statolith: the stone of his balance, in the sac it sat in, nerves trailing
    static FeederTex Statolith()
    {
        var L = Square(256);
        V3 flesh = new V3(0.86f, 0.5f, 0.5f), nerve = new V3(0.93f, 0.82f, 0.7f), stone = new V3(0.93f, 0.9f, 0.8f);
        var rnd = new Random(31);
        for (int k = 0; k < 7; k++)
        {
            double a = -2.6 + k * 0.33 + rnd.NextDouble() * 0.2;
            float ex = (float)Math.Cos(a) * 0.88f, ey = (float)Math.Sin(a) * 0.88f - 0.05f;
            L.Curve(new[] { 0f, -0.1f, ex * 0.5f + 0.1f * (float)(rnd.NextDouble() - 0.5), ey * 0.5f, ex, ey }, delegate(float t) { return 0.06f * (1f - 0.75f * t); }, 6);
        }
        L.End(delegate(int i, float dn, float t) { L.Set(i, V3.Mix(nerve, flesh, t * 0.6f)); L.Hh[i] = 0.05f * (1f - dn * dn); L.Sp[i] = 0.9f; L.A[i] = S(1f, 0.6f, dn); });
        L.Disk(0f, 0.08f, 0.6f, delegate(int i, float dn, float t)
        {
            float x = (i % L.W + 0.5f) / L.W * 2f - 1f, y = L.rowS[i / L.W] - 0.08f;
            V3 c = V3.Mix(flesh, new V3(0.62f, 0.26f, 0.3f), S(0.5f, 1f, dn)) * (0.85f + 0.3f * Fbm(x * 7f, y * 7f));
            L.Set(i, c); L.Hh[i] = 0.3f * Sqrt(1f - dn * dn); L.Sp[i] = 1f; L.A[i] = S(1f, 0.92f, dn);
        });
        L.Disk(0f, 0.1f, 0.36f, delegate(int i, float dn, float t)
        {
            float x = (i % L.W + 0.5f) / L.W * 2f - 1f, y = L.rowS[i / L.W] - 0.1f;
            float a = (float)Math.Atan2(y, x), r = Sqrt(x * x + y * y);
            float spiral = Bell(Sin(a * 1f + r * 30f), 0.35f);
            V3 c = stone * (0.82f + 0.22f * spiral);
            L.Set(i, c); L.Hh[i] = 0.32f + 0.3f * Sqrt(1f - dn * dn) + 0.03f * spiral; L.Sp[i] = 0.7f; L.A[i] = S(1f, 0.9f, dn);
        });
        return L.Done(false, 0, -1, null);
    }

    // ---- the pincer: his cutting claw on a haft
    public static float HingeU, HingeV, TipU, TipV;      // where the finger hinges, and the jaws, in the picture (0..1, v up)
    static FeederTex Pincer(bool haft) { return Pincer(haft, true); }
    static FeederTex Pincer(bool haft, bool finger)
    {
        const int N = 512;
        var o = new FeederTex { W = N, H = N, Px = new byte[N * N * 4] };
        // the haft: wood wrapped in cord, from bottom left
        var L = new Layer(N, N, -1f, 2f, delegate(float s) { return 1f; });
        L.Seg(-0.86f, -0.86f, 0.075f, -0.22f, -0.22f, 0.085f, 0f, 1f);
        L.End(delegate(int i, float dn, float t)
        {
            V3 wood = new V3(0.34f, 0.22f, 0.13f), cord = new V3(0.72f, 0.6f, 0.4f);
            float wrap = S(0.6f, 1f, t) + S(0.14f, 0f, t);
            V3 c = V3.Mix(wood * (0.8f + 0.4f * Fbm(t * 30f, dn * 4f)), cord * (0.75f + 0.4f * (0.5f + 0.5f * Sin(t * 150f))), wrap);
            L.Set(i, c); L.Hh[i] = 0.07f * Sqrt(1f - dn * dn); L.Sp[i] = 0.3f; L.A[i] = S(1f, 0.85f, dn);
        });
        if (haft) Blit(o, L.Done(false, 0, -1, null), N * 0.5f, N * 0.5f, 0f, 1f);
        CrabSkin k = CrabPaint.Skin(CrabPaint.Fresh);
        // the small claw is stored mirrored (for his left side); turn it so its point goes up and to the right
        float sc = 0.74f;
        Blit(o, k.clawSmall, N * 0.56f, N * 0.56f, -45f, sc);
        float cl = CrabArt.ClawLen[1], ppcell = k.clawSmall.H / (cl + 2f * CrabArt.ClawPad) * sc;
        // the finger: hinged on the claw's outer side (mirrored: low x), opened a little
        float along = (CrabArt.HingeAlong - 0.5f) * cl, side = -CrabArt.ClawW[1] * CrabArt.HingeSide;
        double a = -45 * Math.PI / 180.0;
        float ux = (float)Math.Cos(a + Math.PI / 2), uy = (float)Math.Sin(a + Math.PI / 2);     // the claw's direction in the picture
        float rx = (float)Math.Cos(a), ry = (float)Math.Sin(a);
        float hx = N * 0.56f + (ux * along + rx * side) * ppcell, hy = N * 0.56f + (uy * along + ry * side) * ppcell;
        double fa = a + 16 * Math.PI / 180.0;
        float fx = (float)Math.Cos(fa + Math.PI / 2), fy = (float)Math.Sin(fa + Math.PI / 2);
        float fl = CrabArt.FingerLen[1] * 0.5f * ppcell;
        HingeU = hx / N; HingeV = hy / N;
        TipU = (N * 0.56f + ux * cl * 0.5f * ppcell) / N; TipV = (N * 0.56f + uy * cl * 0.5f * ppcell) / N;
        if (finger) Blit(o, k.fingerSmall, hx + fx * fl, hy + fy * fl, -45f + 16f, sc);
        return o;
    }

    // ---- the pincer's three commands: the claw (no haft) with a mark drawn over it
    // Flat marks, painted straight into the pixels: a shape given by its distance from a point, soft at the edge,
    // laid over what is there. u, v run 0..1 across the picture (v the row).
    static void Mark(FeederTex o, Func<float, float, float> dist, float width, float r, float g, float b, float alpha)
    {
        int N = o.W;
        float px = 1f / N;
        for (int y = 0; y < o.H; y++)
            for (int x = 0; x < N; x++)
            {
                float u = (x + 0.5f) / N, v = (y + 0.5f) / o.H;
                float d = dist(u, v);
                if (d > width + 2f * px) continue;
                float a = Math.Max(0f, Math.Min(1f, (width - d) / (1.5f * px))) * alpha;
                if (a <= 0.003f) continue;
                int q = (y * N + x) * 4;
                float da = o.Px[q + 3] / 255f, oa = a + da * (1f - a);
                o.Px[q] = (byte)((r * 255f * a + o.Px[q] * da * (1f - a)) / oa);
                o.Px[q + 1] = (byte)((g * 255f * a + o.Px[q + 1] * da * (1f - a)) / oa);
                o.Px[q + 2] = (byte)((b * 255f * a + o.Px[q + 2] * da * (1f - a)) / oa);
                o.Px[q + 3] = (byte)(oa * 255f);
            }
    }

    // dark outline under, light stroke over
    static void Outlined(FeederTex o, Func<float, float, float> dist, float width, float r, float g, float b)
    {
        Mark(o, dist, width + 0.018f, 0.08f, 0.06f, 0.07f, 0.85f);
        Mark(o, dist, width, r, g, b, 1f);
    }

    static float SegDist(float u, float v, float x0, float y0, float x1, float y1)
    {
        float dx = x1 - x0, dy = y1 - y0, l2 = dx * dx + dy * dy;
        float t = l2 <= 0f ? 0f : Math.Max(0f, Math.Min(1f, ((u - x0) * dx + (v - y0) * dy) / l2));
        return Sqrt(Sq(u - x0 - t * dx) + Sq(v - y0 - t * dy));
    }

    // distance to an arc of a circle (angles in radians, a0 < a1, counter-clockwise in u, v)
    static float ArcDist(float u, float v, float cx, float cy, float rad, float a0, float a1)
    {
        float a = (float)Math.Atan2(v - cy, u - cx);
        while (a < a0) a += (float)(Math.PI * 2);
        if (a <= a1) return Math.Abs(Sqrt(Sq(u - cx) + Sq(v - cy)) - rad);
        float e0 = Sqrt(Sq(u - cx - rad * Cos(a0)) + Sq(v - cy - rad * Sin(a0)));
        float e1 = Sqrt(Sq(u - cx - rad * Cos(a1)) + Sq(v - cy - rad * Sin(a1)));
        return Math.Min(e0, e1);
    }

    // an arrowhead at (x, y) pointing along (dx, dy)
    static float HeadDist(float u, float v, float x, float y, float dx, float dy, float size)
    {
        float l = Sqrt(dx * dx + dy * dy); dx /= l; dy /= l;
        float bx = x - dx * size, by = y - dy * size, nx = -dy * size * 0.75f, ny = dx * size * 0.75f;
        return Math.Min(SegDist(u, v, x, y, bx + nx, by + ny), SegDist(u, v, x, y, bx - nx, by - ny));
    }

    // the claw alone, smaller, its middle at (cx, cy) in 0..1
    static FeederTex ClawBase(int N, float cx, float cy, float scale, float deg)
    {
        var o = new FeederTex { W = N, H = N, Px = new byte[N * N * 4] };
        FeederTex claw = Pincer(false);
        Blit(o, claw, N * cx, N * cy, deg, scale * N / claw.W);
        return o;
    }

    // clamp and hurl: the claw, and an arrow arcing up and over away from it
    static FeederTex PincerHurl()
    {
        const int N = 512;
        FeederTex o = ClawBase(N, 0.38f, 0.42f, 0.78f, 0f);
        float cx = 0.56f, cy = 0.5f, rad = 0.3f;
        float a0 = (float)(Math.PI * 0.12), a1 = (float)(Math.PI * 0.95);
        float ex = cx + rad * Cos(a0), ey = cy + rad * Sin(a0);
        Outlined(o, delegate(float u, float v) { return Math.Min(ArcDist(u, v, cx, cy, rad, a0, a1), HeadDist(u, v, ex, ey, Sin(a0), -Cos(a0), 0.11f)); }, 0.026f, 0.98f, 0.92f, 0.8f);
        Outlined(o, delegate(float u, float v) { return Sqrt(Sq(u - (ex + 0.02f)) + Sq(v - (ey - 0.2f))); }, 0.06f, 0.95f, 0.55f, 0.4f);
        return o;
    }

    // cavitation snap: the claw low down, a line of bursting bubbles out of its jaws
    static FeederTex PincerSnap()
    {
        const int N = 512;
        FeederTex o = ClawBase(N, 0.32f, 0.32f, 0.72f, -12f);
        float x0 = 0.55f, y0 = 0.55f;
        for (int k = 0; k < 5; k++)
        {
            float t = k / 4f;
            float bx = x0 + t * 0.34f + (k % 2 == 0 ? 0.025f : -0.025f), by = y0 + t * 0.34f + (k % 2 == 0 ? -0.025f : 0.025f), br = 0.035f + 0.03f * t;
            Outlined(o, delegate(float u, float v) { return Math.Abs(Sqrt(Sq(u - bx) + Sq(v - by)) - br); }, 0.014f, 0.75f, 0.92f, 1f);
        }
        for (int k = 0; k < 5; k++) { double a = Math.PI * (0.05 + k * 0.1); float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a); Outlined(o, delegate(float u, float v) { return SegDist(u, v, 0.53f + ca * 0.05f, 0.53f + sa * 0.05f, 0.53f + ca * 0.1f, 0.53f + sa * 0.1f); }, 0.011f, 1f, 0.97f, 0.85f); }
        return o;
    }

    // scissor sweep: the claw in the middle, a slash running right round it
    static FeederTex PincerSweep()
    {
        const int N = 512;
        FeederTex o = ClawBase(N, 0.5f, 0.5f, 0.66f, 0f);
        float a0 = (float)(Math.PI * 0.15), a1 = (float)(Math.PI * 1.85);
        Mark(o, delegate(float u, float v) { return ArcDist(u, v, 0.5f, 0.5f, 0.42f, a0, a1); }, 0.04f, 0.08f, 0.06f, 0.07f, 0.85f);
        Mark(o, delegate(float u, float v)
        {
            float a = (float)Math.Atan2(v - 0.5f, u - 0.5f);
            while (a < a0) a += (float)(Math.PI * 2);
            float k = a > a1 ? 0f : (a - a0) / (a1 - a0);          // thin at the start, full at the end
            return ArcDist(u, v, 0.5f, 0.5f, 0.42f, a0, a1) + 0.022f * (1f - k);
        }, 0.026f, 1f, 0.95f, 0.85f, 1f);
        float ex = 0.5f + 0.42f * Cos(a1), ey = 0.5f + 0.42f * Sin(a1);
        Outlined(o, delegate(float u, float v) { return HeadDist(u, v, ex, ey, -Sin(a1), Cos(a1), 0.1f); }, 0.024f, 1f, 0.95f, 0.85f);
        return o;
    }

    // ---- the pincer in two parts, for the animated attacks (Source\CrabPincer.cs): the claw on its haft without the
    // finger, and the finger alone, closed, on a canvas whose middle is the hinge (so turning it opens the claw).
    const int FingerCanvas = 576;
    static FeederTex PincerFinger()
    {
        const int M = FingerCanvas;
        var o = new FeederTex { W = M, H = M, Px = new byte[M * M * 4] };
        CrabSkin k = CrabPaint.Skin(CrabPaint.Fresh);
        float sc = 0.74f, cl = CrabArt.ClawLen[1], ppcell = k.clawSmall.H / (cl + 2f * CrabArt.ClawPad) * sc;
        double a = -45 * Math.PI / 180.0;
        float fx = (float)Math.Cos(a + Math.PI / 2), fy = (float)Math.Sin(a + Math.PI / 2);
        float fl = CrabArt.FingerLen[1] * 0.5f * ppcell;
        Blit(o, k.fingerSmall, M * 0.5f + fx * fl, M * 0.5f + fy * fl, -45f, sc);
        return o;
    }

    // put together the way the game does it, to check the hinge: the finger opened by `open` degrees
    static FeederTex PincerOpen(float open)
    {
        FeederTex o = Pincer(true, false);
        Blit(o, PincerFinger(), HingeU * o.W, HingeV * o.H, open, 1f);
        float tu = TipU, tv = TipV;
        Mark(o, delegate(float u, float v) { return Sqrt(Sq(u - tu) + Sq(v - tv)); }, 0.01f, 0.2f, 1f, 0.3f, 1f);
        return o;
    }

    // ---- a film strip of the pincer's attacks, posed exactly as the game poses them (Source\CrabPincerPose.cs):
    // the holder is the grey disc, aiming to the right; six tiles to a frame. Read left to right, top to bottom.
    static void Dot(FeederTex o, float cx, float cy, float rad, byte r, byte g, byte b)
    {
        for (int y = (int)(cy - rad - 1); y <= (int)(cy + rad + 1); y++)
            for (int x = (int)(cx - rad - 1); x <= (int)(cx + rad + 1); x++)
            {
                if (x < 0 || y < 0 || x >= o.W || y >= o.H) continue;
                if (Sq(x + 0.5f - cx) + Sq(y + 0.5f - cy) > rad * rad) continue;
                int q = (y * o.W + x) * 4; o.Px[q] = r; o.Px[q + 1] = g; o.Px[q + 2] = b; o.Px[q + 3] = 255;
            }
    }

    static FeederTex PincerFilm()
    {
        const int Cell = 320, Cols = 8;
        int[][] kinds = {
            new[] { 0, 0, 0, 0, 0, 0, 0, 0 }, new[] { 1, 1, 1, 1, 1, 1, 1, 1 }, new[] { 1, 1, 1, 1, 1, 1, 1, 1 }, new[] { 1, 1, 2, 2, 2, 2, 2, 2 },
            new[] { 3, 3, 3, 3, 3, 3, 3, 3 }, new[] { 3, 3, 3, 4, 4, 4, 4, 4 }, new[] { 4, 4, 4, 4, 4, 4, 4, 4 }, new[] { 4, 4, 4, 4, 4, 4, 4, 4 } };
        float[][] times = {
            new[] { 0f, 3, 6, 9, 12, 15, 18, 21 }, new[] { 0f, 1, 2, 3, 4, 5, 6, 8 }, new[] { 9f, 10, 11, 12, 13, 14, 16, 18 }, new[] { 21f, 25, 0, 3, 6, 9, 12, 15 },
            new[] { 0f, 0.6f, 1.2f, 2, 3, 5, 8, 11 }, new[] { 14f, 17, 19.5f, 0, 2, 4, 5, 6 }, new[] { 7f, 8, 9, 10, 11, 12, 13, 14 }, new[] { 15f, 16, 17, 18, 19, 20.5f, 24, 30 } };
        int N = Cell * Cols;
        var o = new FeederTex { W = N, H = N, Px = new byte[N * N * 4] };
        for (int i = 0; i < N * N; i++)
        {
            int x = i % N, y = i / N;
            bool line = x % Cell == 0 || y % Cell == 0;
            byte v = (byte)(line ? 90 : ((x / Cell + y / Cell) % 2 == 0 ? 46 : 52));
            o.Px[i * 4] = v; o.Px[i * 4 + 1] = (byte)(v + 8); o.Px[i * 4 + 2] = (byte)(v + 16); o.Px[i * 4 + 3] = 255;
        }
        FeederTex body = Pincer(true, false), finger = PincerFinger();
        float ppt = Cell / 6f;
        for (int row = 0; row < 8; row++)
            for (int col = 0; col < Cols; col++)
            {
                float cx = col * Cell + Cell * 0.42f, cy = N - (row * Cell + Cell * 0.5f);
                Dot(o, cx, cy, 0.3f * ppt, 150, 150, 150);
                float ang, grip, lift, size, open;
                PincerPose.Of(kinds[row][col], 90f, times[row][col], out ang, out grip, out lift, out size, out open);
                double ar = ang * Math.PI / 180.0;
                float s = PincerPose.DrawSize * size;
                float px = cx + (float)Math.Sin(ar) * (grip + PincerPose.HaftEnd * s) * ppt, py = cy + (float)Math.Cos(ar) * (grip + PincerPose.HaftEnd * s) * ppt + lift * ppt;
                float sc = s * ppt / body.W;
                float turn = ang - 45f;
                Blit(o, body, px, py, -turn, sc);
                double tr = turn * Math.PI / 180.0; float cs = (float)Math.Cos(tr), sn = (float)Math.Sin(tr);
                float hx = PincerPose.HingeX * s, hz = PincerPose.HingeZ * s;
                Blit(o, finger, px + (hx * cs + hz * sn) * ppt, py + (-hx * sn + hz * cs) * ppt, -(turn - open), sc);
                int kd = kinds[row][col];
                if (kd == 2 || kd == 3)
                {
                    float m = PincerPose.MuzzleAlong * s * ppt;
                    Dot(o, px + (float)Math.Sin(ar) * m, py + (float)Math.Cos(ar) * m, 4f, 90, 230, 255);
                }
            }
        return o;
    }

    public static void Write(string dir, Action<FeederTex, string, int> save)
    {
        save(PincerFilm(), System.IO.Path.Combine("..", "pincer_attacks_film.png"), 2560);
        save(Pincer(true, false), System.IO.Path.Combine(dir, "PincerBody.png"), 256);
        save(PincerFinger(), System.IO.Path.Combine(dir, "PincerFinger.png"), FingerCanvas / 2);
        Console.WriteLine("pincer hinge " + HingeU + " " + HingeV + "  tip " + TipU + " " + TipV);
        save(PincerHurl(), System.IO.Path.Combine(dir, "PincerHurl.png"), 128);
        save(PincerSnap(), System.IO.Path.Combine(dir, "PincerSnap.png"), 128);
        save(PincerSweep(), System.IO.Path.Combine(dir, "PincerSweep.png"), 128);
        save(Chitin(), System.IO.Path.Combine(dir, "Chitin.png"), 128);
        save(Pearl(), System.IO.Path.Combine(dir, "Pearl.png"), 128);
        save(Castanets(), System.IO.Path.Combine(dir, "Castanets.png"), 128);
        save(Statolith(), System.IO.Path.Combine(dir, "Statolith.png"), 128);
        save(Pincer(true), System.IO.Path.Combine(dir, "Pincer.png"), 256);
        save(Pincer(false), System.IO.Path.Combine(dir, "Shoo.png"), 128);
    }
}
