// The big fixed anomalies, painted (LeviathanArt's toolkit). NOT part of the mod's assembly: this file is compiled
// with LeviathanArt.cs and FeederArt.cs into a small tool (Design\anomaly-preview\tool\bigbuild.sh) that writes the
// pictures to Aquatic\Textures\OpenSeas\Tides\Big\. OpenSeas.Tides.BigBody draws them at their real size.
// Every picture: x across, s down the picture (north at the top), in cells; the creature's own cell is at (0, 0).
//   Swallow     5.5 x 12   a seam standing open in the sea (shut / open)
//   Nacre       5 x 5      a great shell (shut / open, half a diver turned to pearl inside)
//   Hammerjaw   4 x 6.4    a mantis shrimp of mineral, head to the north
//   Table       6 x 6      a wreath of hagfish with one, two or three gaps to sit in
//   MarrowChoir 4.4 x 4.4  a barnacled knot of bone and singing skulls
//   Mouth       6 x 6      the drowned mouth of the Dead Sea, ringed with hands
//   Sounding    2.6 x 2.6  the coiled lead line; its line (0.6 x 20) and its lead (1 x 1.8)
using System;
using System.Collections.Generic;
using Layer = OpenSeas.LeviathanArt.Layer;
using V3 = OpenSeas.LeviathanArt.V3;

namespace OpenSeas
{
    public static class BigPaint
    {
        static float S(float a, float b, float x) { return LeviathanArt.S(a, b, x); }
        static float Clamp01(float x) { return x < 0f ? 0f : x > 1f ? 1f : x; }
        static float Lerp(float a, float b, float t) { return LeviathanArt.Lerp(a, b, t); }
        static float Sin(float x) { return (float)Math.Sin(x); }
        static float Cos(float x) { return (float)Math.Cos(x); }
        static float Sq(float x) { return x * x; }
        static float Bell(float x, float w) { return LeviathanArt.Bell(x, w); }
        static float Fbm(float x, float y) { return LeviathanArt.Fbm(x, y); }
        static float Sqrt(float x) { return (float)Math.Sqrt(Math.Max(0f, x)); }

        static Layer New(float w, float h, int ppc)
        {
            float half = w * 0.5f;
            return new Layer((int)Math.Round(w * ppc), (int)Math.Round(h * ppc), -h * 0.5f, h, delegate(float s) { return half; });
        }

        delegate void Pix(int i, float x, float s);
        static void Each(Layer L, Pix f)
        {
            for (int j = 0; j < L.H; j++)
            {
                float s = L.rowS[j];
                for (int px = 0; px < L.W; px++) f(j * L.W + px, L.X(px, j), s);
            }
        }

        static void Cover(Layer L, int i, float k) { if (k > L.A[i]) L.A[i] = k; }

        // a limb, a bone, a body: a tapering stroke with its own colour and roundness
        static void Stroke(Layer L, float[] pts, float r0, float r1, V3 col, V3 dark, float height, float gloss)
        {
            L.Curve(pts, delegate(float t) { return r0 + (r1 - r0) * t; }, 10);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.8f, dn);
                L.Mix(i, V3.Mix(col, dark, 0.2f + 0.6f * dn * dn), k);
                L.Hh[i] = Lerp(L.Hh[i], height * (0.35f + 0.65f * Sqrt(1f - dn * dn)), k);
                L.Sp[i] = Lerp(L.Sp[i], gloss, k);
                Cover(L, i, k);
            });
        }

        // ================================================================== the Swallow
        public static FeederTex Swallow(bool open)
        {
            var L = New(5.5f, 12f, 64);
            float W = open ? 1.75f : 0.2f, Len = 5.45f;
            V3 deep = new V3(0.015f, 0.012f, 0.035f), throat = new V3(0.09f, 0.06f, 0.2f), glass = new V3(0.62f, 0.8f, 0.84f), dark = new V3(0.03f, 0.07f, 0.11f);
            Each(L, delegate(int i, float x, float s)
            {
                float u = s / Len;
                L.Set(i, dark);
                if (Math.Abs(u) >= 1f) return;
                float hw = W * (float)Math.Pow(1f - u * u, 0.7f) + 0.02f;
                float ax = Math.Abs(x), d = hw - ax;
                float lip = 0.34f + 0.22f * (1f - Math.Abs(u));
                if (d >= 0f)
                {
                    // inside: nothing, going down. A few pale rings of throat far below.
                    float e = ax / hw, depth = 1f - e * e;
                    float rings = Bell(Sin(depth * 9f + Fbm(x * 2f, s * 0.7f) * 2f), 0.25f) * S(0.15f, 0.6f, depth) * (open ? 1f : 0f);
                    V3 c = V3.Mix(throat, deep, S(0f, 0.55f, depth));
                    c = V3.Mix(c, new V3(0.2f, 0.16f, 0.38f), rings * 0.35f);
                    L.Set(i, c); L.Hh[i] = -0.5f * depth - 0.25f; L.Sp[i] = 0.2f; L.A[i] = 1f;
                    return;
                }
                float o = -d;
                if (o < lip)
                {
                    // the lip: water standing up and running in, in long glassy ropes
                    float t = o / lip, rope = Clamp01(Fbm(ax * 8f + 3f, s * 0.9f) * 1.6f - 0.3f) * 2f - 1f + 0.35f * (Fbm(ax * 19f, s * 2.3f) - 0.5f);     // long, along the seam
                    float ridge = Sqrt(1f - Sq(t * 2f - 0.75f) * 0.9f);
                    V3 c = V3.Mix(glass, new V3(0.2f, 0.42f, 0.52f), S(0.2f, 1f, t)) * (0.82f + 0.2f * rope);
                    c = V3.Mix(c, new V3(0.95f, 1f, 1f), S(0.6f, 0.95f, rope) * 0.35f * (1f - t));
                    L.Set(i, c); L.Hh[i] = 0.32f * ridge * (1f - 0.5f * t) + 0.03f * rope; L.Sp[i] = 1f;
                    L.A[i] = S(1f, 0.55f, t) * 0.96f * S(1f, 0.93f, Math.Abs(u));
                    return;
                }
                // round it the water is dark and drawn in
                float far = (o - lip) / 0.9f;
                float streak = 0.5f + 0.5f * Sin(s * 7f + Fbm(x, s) * 4f);
                L.Set(i, dark * (0.8f + 0.5f * streak)); L.Hh[i] = 0f; L.Sp[i] = 0.7f;
                L.A[i] = S(1f, 0f, far) * 0.5f * S(1f, 0.85f, Math.Abs(u));
            });
            return L.Done(true, 0, -1, null);
        }

        // ================================================================== the Nacre
        static V3 Pearl(float x, float s, float tilt)
        {
            float f = Fbm(x * 1.4f + 3f, s * 1.4f) + tilt;
            V3 a = new V3(0.93f, 0.9f, 0.84f), b = new V3(0.95f, 0.78f, 0.8f), c = new V3(0.66f, 0.86f, 0.84f), d = new V3(0.8f, 0.8f, 0.95f);
            float t = (f * 3f) % 3f; if (t < 0f) t += 3f;
            V3 r = t < 1f ? V3.Mix(a, b, t) : t < 2f ? V3.Mix(b, c, t - 1f) : V3.Mix(c, d, t - 2f);
            return V3.Mix(r, a, 0.35f);
        }

        public static FeederTex Nacre(bool open)
        {
            var L = New(5f, 5f, 96);
            float cx = 0f, cs = 0.25f, R = 2.05f;
            float hx = 0f, hs = -1.75f;                         // the hinge, at the north
            V3 outer = new V3(0.43f, 0.4f, 0.44f), rib = new V3(0.62f, 0.58f, 0.6f), mantle = new V3(0.5f, 0.2f, 0.26f);
            Each(L, delegate(int i, float x, float s)
            {
                float dx = x - cx, ds = (s - cs) * 1.05f, r = Sqrt(dx * dx + ds * ds), th = (float)Math.Atan2(ds, dx);
                float fx = x - hx, fs = s - hs, fr = Sqrt(fx * fx + fs * fs), fth = (float)Math.Atan2(fs, fx);      // fanned from the hinge
                float scallop = 1f + 0.035f * Cos(fth * 26f) * S(0.5f, 2f, fr);
                float edge = R * scallop, d = edge - r;
                L.Set(i, outer);
                if (d < -0.05f) return;
                float e = Clamp01(r / edge);
                if (!open)
                {
                    // the upper valve: ribs fanning from the hinge, growth rings across them, old and crusted
                    float ribs = Cos(fth * 26f), ring = Sin(fr * 9f + Fbm(x * 2f, s * 2f) * 1.5f);
                    V3 c = V3.Mix(outer, rib, 0.5f + 0.5f * ribs) * (0.8f + 0.3f * Fbm(x * 4f, s * 4f));
                    c = V3.Mix(c, Pearl(x, s, 0f), 0.22f * S(0.2f, 0.9f, ribs));
                    c = V3.Mix(c, new V3(0.3f, 0.34f, 0.3f), S(0.55f, 0.8f, Fbm(x * 0.9f + 9f, s * 0.9f)) * 0.5f);
                    float h = 0.75f * Sqrt(1f - e * e) + 0.035f * ribs * S(0.3f, 1.5f, fr) + 0.012f * ring;
                    L.Set(i, c); L.Hh[i] = h; L.Sp[i] = 0.45f; L.A[i] = S(-0.05f, 0.03f, d);
                    return;
                }
                // open: the lower valve's bowl of mother-of-pearl, the dark frilled mantle round it
                float bowl = 0.12f + 0.3f * e * e;
                V3 n = Pearl(x, s, r * 0.25f) * (0.92f + 0.12f * Cos(fth * 26f) * S(0.6f, 1f, e));
                float mk = S(0.74f, 0.8f, e) * S(0.97f, 0.9f, e);
                float frill = Sin(th * 46f + Fbm(x * 3f, s * 3f) * 3f);
                n = V3.Mix(n, mantle * (0.75f + 0.3f * frill), mk * 0.9f);
                L.Set(i, n); L.Hh[i] = bowl + 0.05f * mk * (1f + 0.6f * frill); L.Sp[i] = Lerp(1f, 0.6f, mk); L.A[i] = S(-0.05f, 0.03f, d);
            });
            if (!open)
            {
                var rnd = new Random(31);
                for (int k = 0; k < 6; k++) LeviathanArt.Cluster(L, rnd, (float)(rnd.NextDouble() * 2.8 - 1.4), (float)(rnd.NextDouble() * 2.6 - 0.9), 0.3f, 5);
                // the seam of the hinge
                Stroke(L, new[] { -0.9f, hs + 0.1f, 0f, hs - 0.02f, 0.9f, hs + 0.1f }, 0.11f, 0.11f, new V3(0.25f, 0.2f, 0.2f), new V3(0.1f, 0.08f, 0.08f), 0.2f, 0.4f);
                return L.Done(true, 0, -1, null);
            }
            // the upper valve, thrown back and standing: a fan, its pearly inside toward us
            Each(L, delegate(int i, float x, float s)
            {
                float fx = x / 1.95f, fs = (s - (hs + 0.2f)) / 1.0f;
                if (fs > 0f) return;
                float fth = (float)Math.Atan2(-fs, fx), q = Sqrt(fx * fx + fs * fs), edge = 1f + 0.04f * Cos(fth * 26f);
                float d = edge - q;
                if (d < -0.03f) return;
                float k = S(-0.03f, 0.03f, d) * S(0f, -0.08f, fs), ribs = Cos(fth * 26f);
                V3 c = Pearl(x, s, 0.4f) * (0.88f + 0.1f * ribs * S(0.25f, 1f, q));
                c = V3.Mix(c, new V3(0.42f, 0.4f, 0.44f), S(0.9f, 1f, q) * 0.7f);
                L.Mix(i, c, k); L.Hh[i] = Lerp(L.Hh[i], 0.45f + 0.45f * q + 0.025f * ribs * q, k); L.Sp[i] = Lerp(L.Sp[i], 0.95f, k); Cover(L, i, k);
            });
            // half of a diver, turned to pearl: sunk to the ribs in the bowl, one arm over the lip
            V3 pearl = new V3(0.95f, 0.93f, 0.88f), shade = new V3(0.7f, 0.66f, 0.72f);
            LeviathanArt.Bump(L, 0.05f, 0.75f, 0.85f, 0.14f, pearl, 0.7f);                                           // the mound it is sunk in
            Stroke(L, new[] { 0.12f, 0.85f, 0.02f, 0.4f, -0.08f, 0f }, 0.33f, 0.3f, pearl, shade, 0.36f, 1f);    // chest and shoulders
            Stroke(L, new[] { -0.42f, -0.05f, -0.9f, 0.3f, -1.45f, 0.45f, -1.95f, 0.3f }, 0.14f, 0.09f, pearl, shade, 0.3f, 1f);   // the arm reaching out
            Stroke(L, new[] { 0.3f, -0.05f, 0.62f, 0.4f, 0.5f, 0.85f }, 0.13f, 0.1f, pearl, shade, 0.26f, 1f);        // the other, folded
            Stroke(L, new[] { -0.52f, -0.02f, -0.08f, -0.14f, 0.36f, 0f }, 0.15f, 0.14f, pearl, shade, 0.4f, 1f);   // the shoulders
            L.Disk(-0.12f, -0.52f, 0.3f, delegate(int i, float dn, float t)                                              // the helmet
            {
                float k = S(1f, 0.88f, dn);
                V3 c = V3.Mix(pearl, shade, 0.5f * dn * dn);
                c = V3.Mix(c, shade * 0.75f, Bell(dn - 0.55f, 0.07f) * 0.8f);                                          // the rim of the faceplate
                c = V3.Mix(c, new V3(0.5f, 0.55f, 0.62f), S(0.48f, 0.4f, dn) * 0.8f);                                  // the glass, gone milky
                L.Mix(i, c, k); L.Hh[i] = Lerp(L.Hh[i], 0.45f + 0.26f * Sqrt(1f - dn * dn) + 0.03f * Bell(dn - 0.55f, 0.07f), k); L.Sp[i] = 1f; Cover(L, i, k);
            });
            for (int b = 0; b < 8; b++) LeviathanArt.Bump(L, -0.12f + Cos(b * 0.785f) * 0.165f, -0.52f + Sin(b * 0.785f) * 0.165f, 0.022f, 0.03f, shade * 0.6f, 0.9f);   // its bolts
            for (int f = 0; f < 4; f++)
                Stroke(L, new[] { -1.95f, 0.3f, -2.08f - 0.04f * f, 0.2f + 0.09f * f, -2.2f, 0.16f + 0.12f * f }, 0.04f, 0.025f, pearl, shade, 0.22f, 1f);
            var rp = new Random(8);
            for (int k = 0; k < 16; k++)
            {
                double a = rp.NextDouble() * Math.PI * 2, rr = 0.5 + rp.NextDouble() * 0.95;
                LeviathanArt.Bump(L, (float)(Math.Cos(a) * rr), cs + (float)(Math.Sin(a) * rr), 0.05f + (float)rp.NextDouble() * 0.05f, 0.1f, pearl, 0.95f);
            }
            return L.Done(true, 0, -1, null);
        }

        // ================================================================== Hammerjaw
        static readonly float[] HjS = { -3.1f, -2.8f, -2.2f, -1.4f, -0.3f, 1.2f, 2.0f, 2.45f, 3.0f, 3.12f };
        static readonly float[] HjW = { 0f, 0.42f, 0.62f, 0.95f, 1.12f, 1.05f, 0.88f, 1.0f, 1.45f, 0f };
        static float HjHalf(float s)
        {
            if (s <= HjS[0] || s >= HjS[HjS.Length - 1]) return 0f;
            for (int i = 1; i < HjS.Length; i++)
                if (s <= HjS[i]) { float t = (s - HjS[i - 1]) / (HjS[i] - HjS[i - 1]); t = t * t * (3f - 2f * t); return HjW[i - 1] + (HjW[i] - HjW[i - 1]) * t; }
            return 0f;
        }

        public static FeederTex Hammerjaw()
        {
            var L = New(4f, 6.4f, 64);
            V3 shell = new V3(0.13f, 0.3f, 0.28f), flank = new V3(0.2f, 0.42f, 0.36f), edge = new V3(0.72f, 0.3f, 0.12f), crust = new V3(0.72f, 0.7f, 0.62f), leg = new V3(0.62f, 0.28f, 0.14f);
            // legs and swimmerets first, under the plates
            for (int side = -1; side <= 1; side += 2)
            {
                for (int k = 0; k < 3; k++)
                {
                    float s0 = -1.5f + k * 0.42f;
                    Stroke(L, new[] { side * 0.8f, s0, side * 1.45f, s0 - 0.1f, side * 1.75f, s0 + 0.32f }, 0.1f, 0.04f, leg, leg * 0.4f, 0.12f, 0.6f);
                }
                for (int k = 0; k < 5; k++)
                {
                    float s0 = -0.1f + k * 0.44f;
                    Stroke(L, new[] { side * 0.95f, s0, side * 1.42f, s0 + 0.12f, side * 1.5f, s0 + 0.34f }, 0.15f, 0.07f, flank * 0.8f, shell * 0.4f, 0.08f, 0.5f);
                }
                // the antennal scales: two paddles ahead of the eyes
                Stroke(L, new[] { side * 0.42f, -2.5f, side * 0.95f, -2.85f, side * 1.2f, -2.7f }, 0.22f, 0.13f, edge, edge * 0.45f, 0.1f, 0.7f);
                // feelers
                Stroke(L, new[] { side * 0.2f, -2.85f, side * 0.5f, -3.05f, side * 1.1f, -3.15f }, 0.035f, 0.012f, leg, leg * 0.5f, 0.05f, 0.4f);
                // the uropods either side of the tail fan
                Stroke(L, new[] { side * 0.85f, 2.1f, side * 1.5f, 2.45f, side * 1.75f, 2.95f }, 0.26f, 0.12f, edge * 0.9f, shell * 0.5f, 0.12f, 0.6f);
            }
            // the carapace and the plated tail
            for (int j = 0; j < L.H; j++)
            {
                float s = L.rowS[j], hw = HjHalf(s);
                if (hw < 0.02f) continue;
                for (int px = 0; px < L.W; px++)
                {
                    int i = j * L.W + px;
                    float x = L.X(px, j), ax = Math.Abs(x);
                    float fan = s > 2.45f ? 1f + 0.06f * Cos(x * 9f) : 1f;                 // the scalloped edge of the tail fan
                    float d = hw * fan - ax;
                    if (d < -0.04f) continue;
                    float e = Clamp01(ax / hw);
                    // plates: one long carapace, then six bands lapping backward, then the fan
                    float band = s < -0.3f ? 0f : (s + 0.3f) / 0.46f, bf = band - (float)Math.Floor(band);
                    float lap = s < -0.3f || s > 2.45f ? 0f : S(0f, 0.18f, bf) * (1f - bf) * 1.6f;
                    V3 c = V3.Mix(shell, flank, S(0.3f, 0.9f, e)) * (0.82f + 0.3f * Fbm(x * 4f + 2f, s * 4f));
                    c = V3.Mix(c, edge, S(0.8f, 1f, e) * 0.8f);
                    if (s > -0.3f && s < 2.45f) c = V3.Mix(c, edge * 0.9f, S(0.86f, 1f, bf) * 0.75f);             // the red hem of each plate
                    c = V3.Mix(c, crust * (0.8f + 0.3f * Fbm(x * 9f, s * 9f)), S(0.56f, 0.72f, Fbm(x * 1.6f + 5f, s * 1.6f)) * 0.75f);   // mineral crust
                    float h = 0.5f * hw * Sqrt(1f - e * e) + 0.06f * lap + 0.05f * Bell(x, 0.16f);
                    if (s > 2.45f) { float rays = Cos(x * 9f); h = 0.16f * Sqrt(1f - e * e) + 0.03f * rays; c = V3.Mix(c, edge, 0.35f + 0.25f * rays); }
                    L.Set(i, c); L.Hh[i] = Math.Max(L.Hh[i], h); L.Sp[i] = 0.85f; Cover(L, i, S(-0.04f, 0.03f, d));
                }
            }
            // spines on the tail fan
            for (int k = -2; k <= 2; k++) LeviathanArt.Tooth(L, k * 0.5f, 3.0f, k * 0.12f, 1f, 0.3f, 0.07f);
            // the sockets of the clubs, folded under the head
            for (int side = -1; side <= 1; side += 2)
                Stroke(L, new[] { side * 0.5f, -1.75f, side * 1.05f, -2.05f, side * 0.95f, -2.45f }, 0.2f, 0.15f, crust, crust * 0.45f, 0.24f, 0.7f);
            // eyes on stalks: banded, looking two ways at once
            for (int side = -1; side <= 1; side += 2)
            {
                Stroke(L, new[] { side * 0.18f, -2.6f, side * 0.34f, -2.82f }, 0.07f, 0.06f, leg, leg * 0.5f, 0.2f, 0.5f);
                L.Disk(side * 0.38f, -2.9f, 0.16f, delegate(int i, float dn, float t)
                {
                    float k = S(1f, 0.85f, dn), s = L.rowS[i / L.W];
                    V3 c = V3.Mix(new V3(0.75f, 0.85f, 0.4f), new V3(0.05f, 0.05f, 0.06f), Bell(s + 2.9f, 0.035f));
                    L.Mix(i, c * (1f - 0.3f * dn), k); L.Hh[i] = Lerp(L.Hh[i], 0.3f + 0.15f * Sqrt(1f - dn * dn), k); L.Sp[i] = 1f; Cover(L, i, k);
                });
            }
            return L.Done(true, 0, -1, null);
        }

        // ================================================================== the Table
        // The seats (gaps in the wreath): south, then north-east, then north-west of its own cell, two cells out.
        public static readonly float[] TableGaps = { 90f, -26.6f, 206.6f };          // degrees, atan2(s, x)

        public static FeederTex Table(int gaps)
        {
            var L = New(6f, 6f, 64);
            V3 skin = new V3(0.62f, 0.45f, 0.5f), belly = new V3(0.78f, 0.66f, 0.66f), dark = new V3(0.32f, 0.2f, 0.27f), slime = new V3(0.8f, 0.86f, 0.8f);
            // slick water inside the wreath, and what is left of the last meal
            Each(L, delegate(int i, float x, float s)
            {
                float r = Sqrt(x * x + s * s);
                L.Set(i, new V3(0.1f, 0.12f, 0.13f));
                if (r > 2.7f) return;
                float sheen = Fbm(x * 2f + 1f, s * 2f);
                L.Set(i, V3.Mix(new V3(0.09f, 0.1f, 0.12f), slime, S(0.55f, 0.8f, sheen) * 0.5f));
                L.Hh[i] = 0.02f * sheen; L.Sp[i] = 1f; L.A[i] = S(2.7f, 2.2f, r) * 0.55f;
            });
            var rnd = new Random(12);
            for (int k = 0; k < 7; k++)
            {
                double a = rnd.NextDouble() * 6.283, rr = rnd.NextDouble() * 0.75;
                LeviathanArt.Bump(L, (float)(Math.Cos(a) * rr), (float)(Math.Sin(a) * rr), 0.1f + (float)rnd.NextDouble() * 0.12f, 0.07f, k % 2 == 0 ? new V3(0.75f, 0.72f, 0.62f) : new V3(0.45f, 0.1f, 0.1f), 0.9f);
                L.Disk((float)(Math.Cos(a) * rr), (float)(Math.Sin(a) * rr), 0.14f, delegate(int i, float dn, float t) { Cover(L, i, S(1f, 0.6f, dn)); });
            }
            // the hagfish: three strands round the ring, each a row of bodies nose to tail, cut where the seats are
            float gapHalf = 13.5f;
            for (int strand = 0; strand < 3; strand++)
            {
                float baseR = 1.62f + strand * 0.36f, len = 62f - strand * 6f, start = strand * 23f;
                for (float a0 = start; a0 < start + 360f; a0 += len + 4f)
                {
                    float a1 = a0 + len;
                    var pts = new List<float>();
                    for (float a = a0; a <= a1 + 0.01f; a += len / 6f)
                    {
                        float am = ((a % 360f) + 360f) % 360f;
                        bool inGap = false;
                        for (int g = 0; g < gaps; g++)
                        {
                            float ga = ((TableGaps[g] % 360f) + 360f) % 360f, dd = Math.Abs(am - ga); if (dd > 180f) dd = 360f - dd;
                            if (dd < gapHalf) inGap = true;
                        }
                        if (inGap) { if (pts.Count >= 6) Fish(L, pts, skin, belly, dark); pts.Clear(); continue; }
                        float rad = a * 0.017453f, r = baseR + 0.1f * Sin(rad * 5f + strand * 2.1f);
                        pts.Add(Cos(rad) * r); pts.Add(Sin(rad) * r);
                    }
                    if (pts.Count >= 6) Fish(L, pts, skin, belly, dark);
                }
            }
            // heads turned in to the meal
            for (int k = 0; k < 11; k++)
            {
                float a = k * 32.7f + 9f, am = ((a % 360f) + 360f) % 360f;
                bool inGap = false;
                for (int g = 0; g < gaps; g++) { float ga = ((TableGaps[g] % 360f) + 360f) % 360f, dd = Math.Abs(am - ga); if (dd > 180f) dd = 360f - dd; if (dd < gapHalf + 5f) inGap = true; }
                if (inGap) continue;
                float rad = a * 0.017453f, c = Cos(rad), sn = Sin(rad);
                float r0 = 1.75f, r1 = 1.0f + 0.2f * (k % 3);
                Stroke(L, new[] { c * r0 - sn * 0.3f, sn * r0 + c * 0.3f, c * (r0 - 0.3f), sn * (r0 - 0.3f), c * r1, sn * r1 }, 0.17f, 0.15f, skin, dark, 0.22f, 1f);
                float mx = c * (r1 - 0.06f), ms = sn * (r1 - 0.06f);
                L.Disk(mx, ms, 0.11f, delegate(int i, float dn, float t)
                {
                    L.Mix(i, new V3(0.12f, 0.03f, 0.05f), S(1f, 0.6f, dn));
                    L.Mix(i, new V3(0.9f, 0.85f, 0.7f), Bell(dn - 0.62f, 0.12f) * 0.8f);          // the ring of teeth
                    L.Hh[i] -= 0.06f * (1f - dn);
                });
                for (int b = -1; b <= 1; b += 2)
                    Stroke(L, new[] { mx - sn * 0.09f * b, ms + c * 0.09f * b, mx - c * 0.16f - sn * 0.2f * b, ms - sn * 0.16f + c * 0.2f * b }, 0.022f, 0.01f, belly, dark, 0.1f, 0.6f);
            }
            return L.Done(true, 0, -1, null);
        }

        static void Fish(Layer L, List<float> pts, V3 skin, V3 belly, V3 dark)
        {
            float[] p = pts.ToArray();
            L.Curve(p, delegate(float t) { return 0.2f * (0.55f + 0.45f * Sin(Math.Min(1f, t * 1.25f) * 3.1416f * 0.9f + 0.3f)) * (1f - 0.55f * S(0.7f, 1f, t)); }, 10);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.8f, dn);
                float pores = Bell(Sin(t * 70f), 0.3f) * Bell(dn - 0.75f, 0.15f);                 // the row of slime pores down each flank
                V3 c = V3.Mix(skin, belly, 0.5f * dn * dn) * (0.9f + 0.15f * Sin(t * 9f));
                c = V3.Mix(c, dark, 0.35f * S(0.6f, 1f, dn) + 0.5f * pores);
                L.Mix(i, c, k); L.Hh[i] = Lerp(L.Hh[i], 0.1f + 0.2f * Sqrt(1f - dn * dn), k); L.Sp[i] = 1f; Cover(L, i, k);
            });
        }

        // ================================================================== the Marrow Choir
        public static FeederTex MarrowChoir()
        {
            var L = New(4.4f, 4.4f, 80);
            V3 bone = new V3(0.83f, 0.79f, 0.66f), stain = new V3(0.42f, 0.4f, 0.28f), crust = new V3(0.3f, 0.3f, 0.27f);
            Each(L, delegate(int i, float x, float s)
            {
                float r = Sqrt(x * x + s * s * 1.05f), edge = 1.75f + 0.18f * Sin((float)Math.Atan2(s, x) * 5f) + 0.2f * (Fbm(x * 1.5f, s * 1.5f) - 0.5f);
                L.Set(i, crust);
                if (r > edge + 0.05f) return;
                float e = Clamp01(r / edge);
                V3 c = crust * (0.7f + 0.6f * Fbm(x * 5f, s * 5f));
                L.Set(i, c); L.Hh[i] = 0.5f * Sqrt(1f - e * e) + 0.05f * Fbm(x * 7f, s * 7f); L.Sp[i] = 0.3f; L.A[i] = S(edge + 0.05f, edge - 0.08f, r);
            });
            var rnd = new Random(77);
            // long bones, lashed and grown together
            for (int k = 0; k < 17; k++)
            {
                double a = rnd.NextDouble() * Math.PI, off = (rnd.NextDouble() - 0.5) * 2.0;
                float len = 0.9f + (float)rnd.NextDouble() * 1.1f, c = (float)Math.Cos(a), sn = (float)Math.Sin(a);
                float mx = -sn * (float)off, ms = c * (float)off * 0.9f, bend = ((float)rnd.NextDouble() - 0.5f) * 0.35f;
                float x0 = mx - c * len * 0.5f, s0 = ms - sn * len * 0.5f, x1 = mx + c * len * 0.5f, s1 = ms + sn * len * 0.5f;
                if (Sqrt(x0 * x0 + s0 * s0) > 1.9f || Sqrt(x1 * x1 + s1 * s1) > 1.9f) continue;
                V3 b = V3.Mix(bone, stain, (float)rnd.NextDouble() * 0.5f);
                float lift = 0.35f + (float)rnd.NextDouble() * 0.3f;
                Stroke(L, new[] { x0, s0, mx - sn * bend, ms + c * bend, x1, s1 }, 0.075f, 0.075f, b, stain * 0.6f, lift, 0.5f);
                LeviathanArt.Bump(L, x0, s0, 0.12f, 0.1f, b, 0.9f); LeviathanArt.Bump(L, x1, s1, 0.12f, 0.1f, b, 0.9f);
                L.Disk(x0, s0, 0.11f, delegate(int i, float dn, float t) { Cover(L, i, S(1f, 0.7f, dn)); });
                L.Disk(x1, s1, 0.11f, delegate(int i, float dn, float t) { Cover(L, i, S(1f, 0.7f, dn)); });
            }
            // ribs, in a fan
            for (int k = 0; k < 6; k++)
            {
                float a = 3.6f + k * 0.26f, r0 = 0.5f, r1 = 1.55f;
                Stroke(L, new[] { Cos(a) * r0, Sin(a) * r0, Cos(a + 0.35f) * (r0 + r1) * 0.5f, Sin(a + 0.35f) * (r0 + r1) * 0.5f, Cos(a + 0.5f) * r1, Sin(a + 0.5f) * r1 }, 0.055f, 0.03f, bone, stain * 0.6f, 0.5f, 0.5f);
            }
            // the singers: skulls, mouths open to the sky
            float[] sk = { -0.75f, -0.5f, 0.42f, 0.7f, -0.9f, 0.36f, 0.1f, 0.2f, 0.44f, -0.75f, 0.85f, 0.25f, 0.55f, 1.05f, 0.28f, -0.2f, 1.0f, 0.3f };
            for (int k = 0; k < sk.Length / 3; k++)
            {
                float x = sk[k * 3], s = sk[k * 3 + 1], r = sk[k * 3 + 2];
                L.Disk(x, s, r, delegate(int i, float dn, float t)
                {
                    float kk = S(1f, 0.88f, dn);
                    L.Mix(i, V3.Mix(bone, stain, 0.45f * dn * dn) * (0.92f + 0.12f * Fbm(L.X(i % L.W, i / L.W) * 8f, L.rowS[i / L.W] * 8f)), kk);
                    L.Hh[i] = Lerp(L.Hh[i], 0.75f + r * 0.9f * Sqrt(1f - dn * dn), kk); L.Sp[i] = 0.6f; Cover(L, i, kk);
                });
                V3 pit = new V3(0.05f, 0.04f, 0.04f);
                for (int side = -1; side <= 1; side += 2)
                    L.Disk(x + side * r * 0.36f, s - r * 0.12f, r * 0.24f, delegate(int i, float dn, float t) { L.Mix(i, pit, S(1f, 0.55f, dn)); L.Hh[i] -= 0.12f * (1f - dn); });
                L.Seg(x, s + r * 0.42f, r * 0.2f, x, s + r * 0.72f, r * 0.24f, 0f, 1f);                     // the open jaw
                L.End(delegate(int i, float dn, float t) { L.Mix(i, pit, S(1f, 0.6f, dn)); L.Hh[i] -= 0.14f * (1f - dn); });
                L.Disk(x, s + r * 0.16f, r * 0.09f, delegate(int i, float dn, float t) { L.Mix(i, pit, S(1f, 0.4f, dn)); });
            }
            for (int k = 0; k < 13; k++)
            {
                double a = rnd.NextDouble() * Math.PI * 2, rr = 0.3 + rnd.NextDouble() * 1.4;
                LeviathanArt.Cluster(L, rnd, (float)(Math.Cos(a) * rr), (float)(Math.Sin(a) * rr), 0.25f, 5);
            }
            return L.Done(true, 0, -1, null);
        }

        // ================================================================== the drowned mouth
        public static FeederTex Mouth()
        {
            var L = New(6f, 6f, 64);
            V3 water = new V3(0.02f, 0.02f, 0.03f), lip = new V3(0.34f, 0.27f, 0.33f), lipDark = new V3(0.13f, 0.09f, 0.13f), pale = new V3(0.78f, 0.8f, 0.76f), paleDark = new V3(0.42f, 0.47f, 0.48f);
            float rx = 1.55f, rs = 1.15f;
            Each(L, delegate(int i, float x, float s)
            {
                float q = Sqrt(Sq(x / rx) + Sq(s / rs)), r = Sqrt(x * x + s * s);
                L.Set(i, water);
                L.A[i] = S(2.95f, 1.9f, r) * 0.7f;                                 // black water round it
                L.Sp[i] = 0.9f; L.Hh[i] = 0.015f * Sin(r * 9f - Fbm(x, s) * 4f);
                if (q < 1f)
                {
                    float depth = 1f - q;
                    V3 c = V3.Mix(new V3(0.12f, 0.04f, 0.07f), new V3(0f, 0f, 0f), S(0f, 0.5f, depth));
                    L.Set(i, c); L.Hh[i] = -0.4f * depth - 0.2f; L.Sp[i] = 0.4f; L.A[i] = 1f;
                }
            });
            // the hands, reaching back up out of it all round
            var rnd = new Random(5);
            for (int k = 0; k < 15; k++)
            {
                float a = k * (6.2832f / 15f) + ((float)rnd.NextDouble() - 0.5f) * 0.2f, c = Cos(a), sn = Sin(a);
                float r0 = 1.0f, len = 0.95f + (float)rnd.NextDouble() * 0.5f, lean = ((float)rnd.NextDouble() - 0.5f) * 0.8f;
                float ex = c * rx * r0, es = sn * rs * r0;
                float wx = ex + (c - sn * lean) * len, ws = es + (sn + c * lean) * len;
                Stroke(L, new[] { ex * 0.8f, es * 0.8f, (ex + wx) * 0.5f - sn * 0.08f, (es + ws) * 0.5f + c * 0.08f, wx, ws }, 0.1f, 0.065f, pale, paleDark, 0.22f, 0.7f);
                LeviathanArt.Bump(L, wx, ws, 0.13f, 0.08f, pale, 0.8f);
                L.Disk(wx, ws, 0.12f, delegate(int i, float dn, float t) { Cover(L, i, S(1f, 0.7f, dn)); });
                float ha = (float)Math.Atan2(ws - es, wx - ex);
                for (int f = 0; f < 5; f++)
                {
                    float fa = ha + (f - 2f) * 0.33f, fl = f == 0 || f == 4 ? 0.2f : 0.3f;
                    Stroke(L, new[] { wx, ws, wx + Cos(fa) * fl * 0.55f, ws + Sin(fa) * fl * 0.55f, wx + Cos(fa + 0.15f) * fl, ws + Sin(fa + 0.15f) * fl }, 0.036f, 0.02f, pale, paleDark, 0.18f, 0.7f);
                }
            }
            // the lips over them
            Each(L, delegate(int i, float x, float s)
            {
                float q = Sqrt(Sq(x / rx) + Sq(s / rs));
                float band = Bell(q - 1f, 0.16f);
                if (band < 0.04f) return;
                float th = (float)Math.Atan2(s / rs, x / rx);
                float crack = Bell(Sin(th * 17f + Fbm(x * 2f, s * 2f) * 3f), 0.12f);
                V3 c = V3.Mix(lip, lipDark, 0.3f + 0.7f * crack) * (0.85f + 0.3f * Fbm(x * 6f, s * 6f));
                float k = S(0.04f, 0.5f, band);
                L.Mix(i, c, k); L.Hh[i] = Lerp(L.Hh[i], 0.3f * band - 0.05f * crack, k); L.Sp[i] = Lerp(L.Sp[i], 0.9f, k); Cover(L, i, k);
            });
            // small teeth just inside the lips, all the way round
            for (int k = 0; k < 34; k++)
            {
                float a = k * (6.2832f / 34f);
                LeviathanArt.Tooth(L, Cos(a) * rx * 0.86f, Sin(a) * rs * 0.86f, -Cos(a), -Sin(a), 0.17f + 0.05f * (k % 3), 0.05f);
            }
            return L.Done(true, 0, -1, null);
        }

        // ================================================================== the Sounding
        static void Rope(Layer L, float[] pts, float r, int sub)
        {
            V3 hemp = new V3(0.62f, 0.52f, 0.34f), wet = new V3(0.3f, 0.25f, 0.17f);
            float total = 0f;
            for (int k = 2; k < pts.Length; k += 2) total += Sqrt(Sq(pts[k] - pts[k - 2]) + Sq(pts[k + 1] - pts[k - 1]));
            L.Curve(pts, delegate(float t) { return r; }, sub);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.75f, dn), x = L.X(i % L.W, i / L.W), s = L.rowS[i / L.W];
                float twist = Sin(t * total * 30f + dn * 2.5f * (Fbm(x * 9f, s * 9f) > 0.5f ? 1f : -1f));
                V3 c = V3.Mix(hemp, wet, 0.35f + 0.3f * Fbm(x * 3f, s * 3f)) * (0.85f + 0.2f * twist);
                L.Mix(i, c, k); L.Hh[i] = Math.Max(L.Hh[i], 0.06f + r * 1.2f * Sqrt(1f - dn * dn) + 0.012f * twist); L.Sp[i] = 0.45f; Cover(L, i, k);
            });
        }

        static void Mark(Layer L, float x, float s, float dx, float ds, V3 col)
        {
            Stroke(L, new[] { x, s, x + dx * 0.5f + ds * 0.05f, s + ds * 0.5f - dx * 0.05f, x + dx, s + ds }, 0.05f, 0.035f, col, col * 0.45f, 0.1f, 0.3f);
        }

        public static FeederTex SoundingCoil()
        {
            var L = New(2.6f, 2.6f, 96);
            // the coil, wound from the outside in, each turn lying on the last
            var pts = new List<float>();
            for (float a = 0f; a < 6.2832f * 4.3f; a += 0.32f)
            {
                float r = 1.05f - a * 0.032f;
                pts.Add(Cos(a) * r); pts.Add(Sin(a) * r * 0.96f);
            }
            // a damp shadow under it
            Each(L, delegate(int i, float x, float s) { float r = Sqrt(x * x + s * s); L.Set(i, new V3(0.08f, 0.08f, 0.07f)); L.A[i] = S(1.28f, 0.9f, r) * 0.45f; });
            Rope(L, pts.ToArray(), 0.075f, 6);
            // the marks: rag, leather, a knotted cord
            Mark(L, 0.95f, -0.3f, 0.22f, -0.1f, new V3(0.62f, 0.1f, 0.1f));
            Mark(L, -0.55f, 0.82f, -0.16f, 0.2f, new V3(0.85f, 0.83f, 0.74f));
            Mark(L, -0.9f, -0.35f, -0.22f, -0.05f, new V3(0.25f, 0.16f, 0.1f));
            Mark(L, 0.3f, -0.62f, 0.05f, -0.2f, new V3(0.15f, 0.2f, 0.42f));
            // the end of it, leaving the coil toward the sea (south)
            Rope(L, new[] { 1.05f, 0f, 1.0f, 0.5f, 0.55f, 0.95f, 0.1f, 1.28f }, 0.075f, 8);
            return L.Done(true, 0, -1, null);
        }

        // 0.6 wide, 20 long: the top of the picture is at the coil
        public static FeederTex SoundingLine()
        {
            var L = New(0.6f, 20f, 64);
            Rope(L, new[] { 0f, -10f, 0.02f, -5f, -0.02f, 0f, 0.02f, 5f, 0f, 10f }, 0.07f, 40);
            V3[] cols = { new V3(0.25f, 0.16f, 0.1f), new V3(0.85f, 0.83f, 0.74f), new V3(0.62f, 0.1f, 0.1f), new V3(0.15f, 0.2f, 0.42f) };
            for (int k = 0; k < 9; k++) Mark(L, 0f, -8f + k * 2f, (k % 2 == 0 ? 1f : -1f) * 0.2f, 0.06f, cols[k % 4]);
            return L.Done(true, 0, -1, null);
        }

        // the lead, hanging point-down at the end of it
        public static FeederTex SoundingLead()
        {
            var L = New(1f, 1.8f, 96);
            V3 lead = new V3(0.42f, 0.44f, 0.47f), dark = new V3(0.16f, 0.17f, 0.2f);
            Rope(L, new[] { 0f, -0.9f, 0f, -0.55f }, 0.07f, 4);
            L.Seg(0f, -0.4f, 0.13f, 0f, 0.62f, 0.26f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.88f, dn), x = L.X(i % L.W, i / L.W), s = L.rowS[i / L.W];
                V3 c = V3.Mix(lead, dark, 0.5f * dn * dn) * (0.85f + 0.3f * Fbm(x * 9f, s * 9f));
                c = V3.Mix(c, new V3(0.7f, 0.72f, 0.7f), Bell(Fbm(x * 14f, s * 5f) - 0.7f, 0.05f) * 0.5f);      // nicks, bright where they are fresh
                L.Mix(i, c, k); L.Hh[i] = Lerp(L.Hh[i], 0.1f + 0.3f * Sqrt(1f - dn * dn), k); L.Sp[i] = 0.8f; Cover(L, i, k);
            });
            // the ring it hangs by, and the hollow in its foot (armed with tallow, to bring up what the bottom is made of)
            L.Disk(0f, -0.5f, 0.12f, delegate(int i, float dn, float t) { float k = Bell(dn - 0.7f, 0.2f); L.Mix(i, dark, k); L.Hh[i] += 0.08f * k; Cover(L, i, S(1f, 0.85f, dn)); });
            L.Disk(0f, 0.68f, 0.13f, delegate(int i, float dn, float t) { L.Mix(i, new V3(0.75f, 0.7f, 0.5f), S(1f, 0.5f, dn) * 0.85f); L.Hh[i] -= 0.06f * (1f - dn); });
            return L.Done(true, 0, -1, null);
        }
    }
}
