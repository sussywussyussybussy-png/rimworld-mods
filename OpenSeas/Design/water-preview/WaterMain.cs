// Renders WaterBreakCore offline: runs a ship along a curve, a Feeder-like blunt hammer straight ahead, and a ship at
// rest, then draws what the core builds (the same strips the game draws), at 16 px per cell.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using OpenSeas;

public static class WaterMain
{
    class Img
    {
        public int W, H; public float[] R, G, B;
        public Img(int w, int h) { W = w; H = h; R = new float[w * h]; G = new float[w * h]; B = new float[w * h]; for (int i = 0; i < w * h; i++) { R[i] = 0.16f; G[i] = 0.25f; B[i] = 0.30f; } }
        public void Save(string path)
        {
            using (var b = new Bitmap(W, H, PixelFormat.Format24bppRgb))
            {
                for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
                    {
                        int i = y * W + x;
                        b.SetPixel(x, y, Color.FromArgb(C(R[i]), C(G[i]), C(B[i])));
                    }
                b.Save(path, ImageFormat.Png);
            }
        }
        static int C(float v) { return Math.Max(0, Math.Min(255, (int)(v * 255f))); }
    }

    static float ppc = 16f, ox, oz;
    static FeederTex[] tex = new FeederTex[WaterBreakCore.TexCount];

    static void Sample(FeederTex t, float u, float v, bool wrap, out float r, out float g, out float b, out float a)
    {
        if (wrap) { v -= (float)Math.Floor(v); }
        u = Math.Max(0f, Math.Min(1f, u)); v = Math.Max(0f, Math.Min(1f, v));
        int x = Math.Min(t.W - 1, (int)(u * t.W)), y = Math.Min(t.H - 1, (int)(v * t.H));
        int i = (y * t.W + x) * 4;
        r = t.Px[i] / 255f; g = t.Px[i + 1] / 255f; b = t.Px[i + 2] / 255f; a = t.Px[i + 3] / 255f;
    }

    static void Tri(Img img, FeederTex t, bool wrap, float alpha, float[] p0, float[] p1, float[] p2)
    {
        // p = x, z, u, v in world; to pixels
        float x0 = (p0[0] - ox) * ppc, y0 = img.H - (p0[1] - oz) * ppc, x1 = (p1[0] - ox) * ppc, y1 = img.H - (p1[1] - oz) * ppc, x2 = (p2[0] - ox) * ppc, y2 = img.H - (p2[1] - oz) * ppc;
        int minX = Math.Max(0, (int)Math.Floor(Math.Min(x0, Math.Min(x1, x2)))), maxX = Math.Min(img.W - 1, (int)Math.Ceiling(Math.Max(x0, Math.Max(x1, x2))));
        int minY = Math.Max(0, (int)Math.Floor(Math.Min(y0, Math.Min(y1, y2)))), maxY = Math.Min(img.H - 1, (int)Math.Ceiling(Math.Max(y0, Math.Max(y1, y2))));
        float d = (y1 - y2) * (x0 - x2) + (x2 - x1) * (y0 - y2);
        if (Math.Abs(d) < 1e-6f) return;
        for (int y = minY; y <= maxY; y++)
            for (int x = minX; x <= maxX; x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                float l0 = ((y1 - y2) * (px - x2) + (x2 - x1) * (py - y2)) / d, l1 = ((y2 - y0) * (px - x2) + (x0 - x2) * (py - y2)) / d, l2 = 1f - l0 - l1;
                if (l0 < 0f || l1 < 0f || l2 < 0f) continue;
                float u = l0 * p0[2] + l1 * p1[2] + l2 * p2[2], v = l0 * p0[3] + l1 * p1[3] + l2 * p2[3];
                float r, g, b, a;
                Sample(t, u, v, wrap, out r, out g, out b, out a);
                a *= alpha;
                int i = y * img.W + x;
                img.R[i] += (r - img.R[i]) * a; img.G[i] += (g - img.G[i]) * a; img.B[i] += (b - img.B[i]) * a;
            }
    }

    static void Draw(Img img, List<WbStrip> strips, int layerWanted)
    {
        foreach (WbStrip s in strips)
        {
            if (s.layer != layerWanted || s.level <= 0) continue;
            FeederTex t = tex[s.tex];
            bool wrap = s.tex == WaterBreakCore.TexWake || s.tex == WaterBreakCore.TexBand;
            float a = s.level / (float)WaterBreakCore.Steps;
            if (s.quads)
            {
                // every 4 vertices one quad (the puffs), as the game draws them
                for (int q = 0; q + 3 < s.n; q += 4)
                {
                    float[] c0 = P(s, q), c1 = P(s, q + 1), c2 = P(s, q + 2), c3 = P(s, q + 3);
                    Tri(img, t, false, a, c0, c1, c2);
                    Tri(img, t, false, a, c0, c2, c3);
                }
                continue;
            }
            for (int q = 0; q + 3 < s.n; q += 2)
            {
                float[] L0 = P(s, q), R0 = P(s, q + 1), L1 = P(s, q + 2), R1 = P(s, q + 3);
                // keep a quad's v together so wrapping does not tear it
                float vb = (float)Math.Floor(Math.Min(Math.Min(L0[3], R0[3]), Math.Min(L1[3], R1[3])));
                L0[3] -= vb; R0[3] -= vb; L1[3] -= vb; R1[3] -= vb;
                Tri(img, t, false, a, L0, R0, L1);
                Tri(img, t, false, a, R0, R1, L1);
            }
        }
    }
    static float[] P(WbStrip s, int i) { return new[] { s.v[i * 4], s.v[i * 4 + 1], s.v[i * 4 + 2], s.v[i * 4 + 3] }; }

    // the hull, for reference: a filled superellipse
    static void Hull(Img img, float cx, float cz, float fx, float fz, float front, float back, float half, float pf, float pb, float r, float g, float b)
    {
        for (int y = 0; y < img.H; y++)
            for (int x = 0; x < img.W; x++)
            {
                float wx = x / ppc + ox, wz = (img.H - y) / ppc + oz, dx = wx - cx, dz = wz - cz;
                float a = dx * fx + dz * fz, c = -dx * fz + dz * fx;
                float ra = a >= 0f ? front : back, p = a >= 0f ? pf : pb;
                float q = (float)(Math.Pow(Math.Abs(a / ra), p) + Math.Pow(Math.Abs(c / half), Math.Max(2f, p)));
                if (q <= 1f) { int i = y * img.W + x; img.R[i] = r; img.G[i] = g; img.B[i] = b; }
            }
    }

    public static void Main(string[] args)
    {
        for (int k = 0; k < WaterBreakCore.TexCount; k++) tex[k] = WaterBreakCore.Texture(k);
        var strips = new List<WbStrip>();
        const float dt = 1f / 60f;

        // 1. a ship (8 x 3) sailing a curve at 2.4 cells a second, for 9 seconds
        {
            var core = new WaterBreakCore();
            var shape = new WbShape { front = 4f, back = 3.7f, half = 1.5f, frontPow = 1.45f, backPow = 2.6f, wake = 1f };
            float x = 8f, z = 8f, hd = 0.25f, fx = 0f, fz = 1f;
            for (int i = 0; i < 9 * 60; i++)
            {
                hd += 0.0045f;                                // turning slowly to the right
                fx = (float)Math.Sin(hd); fz = (float)Math.Cos(hd);
                x += fx * 2.4f * dt; z += fz * 2.4f * dt;
                core.Cut(1, x, z, fx, fz, shape, 1f, 0f);
                core.Step(dt);
            }
            ppc = 16f; ox = 0f; oz = 0f;
            var img = new Img(56 * 16, 40 * 16);
            core.Build(strips);
            Draw(img, strips, 0); Draw(img, strips, 1);
            Hull(img, x, z, fx, fz, 4f, 3.7f, 1.5f, 1.45f, 2.6f, 0.36f, 0.24f, 0.14f);
            Draw(img, strips, 2);
            img.Save(args[0] + "/ship_sailing.png");
        }
        // 2. the Feeder's hammer (22 wide, 8.4 deep, blunt) ploughing ahead at 1.6 cells a second, with its burst behind
        {
            var core = new WaterBreakCore();
            var shape = new WbShape { front = 4.2f, back = 5f, half = 11f, frontPow = 7f, backPow = 3f, wake = 1.4f };
            float x = 28f, z = 6f;
            for (int i = 0; i < 9 * 60; i++)
            {
                z += 1.6f * dt; x += (float)Math.Sin(i * 0.01f) * 0.3f * dt;
                if (i == 60) for (int q = 0; q < 7; q++) core.Splash(x - 9f + 3f * q, z, 4.5f, 1f, 0f);
                core.Cut(2, x, z, 0f, 1f, shape, 1f, 0f);
                core.Step(dt);
            }
            ppc = 14f; ox = 0f; oz = 0f;
            var img = new Img(56 * 14, 40 * 14);
            core.Build(strips);
            Draw(img, strips, 0); Draw(img, strips, 1);
            Hull(img, x, z, 0f, 1f, 4.2f, 5f, 11f, 7f, 3f, 0.3f, 0.28f, 0.25f);
            Draw(img, strips, 2);
            img.Save(args[0] + "/feeder_ploughing.png");
        }
        // 3. a burst a moment after something surfaced, and a ship lying still
        {
            var core = new WaterBreakCore();
            var shape = new WbShape { front = 4f, back = 3.7f, half = 1.5f, frontPow = 1.45f, backPow = 2.6f, wake = 1f };
            for (int i = 0; i < 40; i++)
            {
                if (i == 0) core.Splash(36f, 20f, 5f, 1f, 0f);
                core.Cut(3, 12f, 20f, 1f, 0.2f, shape, 1f, 0f);
                core.Step(dt);
            }
            ppc = 16f; ox = 0f; oz = 0f;
            var img = new Img(56 * 16, 40 * 16);
            core.Build(strips);
            Draw(img, strips, 0); Draw(img, strips, 1);
            float l = (float)Math.Sqrt(1.04);
            Hull(img, 12f, 20f, 1f / l, 0.2f / l, 4f, 3.7f, 1.5f, 1.45f, 2.6f, 0.36f, 0.24f, 0.14f);
            Draw(img, strips, 2);
            img.Save(args[0] + "/burst_and_rest.png");
        }
        Console.WriteLine("rendered");
    }
}
