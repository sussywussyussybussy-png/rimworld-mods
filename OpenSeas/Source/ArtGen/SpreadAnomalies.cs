// The spreads and the Witnessed, painted (LeviathanArt's toolkit). NOT part of the mod's assembly: this file is
// compiled with LeviathanArt.cs and FeederArt.cs into a small tool (Design\anomaly-preview\tool\spreadbuild.sh) that
// writes the pictures to Aquatic\Textures\OpenSeas\Tides\Spread\ and ...\Big\. OpenSeas.Tides draws them: a spread is
// put together every frame out of small pieces (SpreadBody.cs: a blot to a tile, a fish at a time, a tentacle bent
// along a ribbon), so most of these are pieces, not whole creatures.
// Every picture: x across, s down the picture (north at the top), in cells.
//   Oil_A / Oil_B   2.25 x 2.25  one tile's worth of the Slick (they overlap and run together)
//   Oil_Sheen       2.5 x 2.5    the colours on it
//   Slick_Hand      1.3 x 1.3    the hand that comes up out of it, fingers to the top
//   Slick_Face      1.5 x 1.5    the face under the middle of it
//   Ripple          1 x 1        a ring on the water (anything standing or rising in it)
//   Herald_A / _B   0.4 x 0.8    one fish of the shoal from above, head to the top, tail one way and the other
//   Herald_Glint    0.55         the light off its eyes
//   Bell_Tentacle   a strip      a stinging thread of the Ninth Bell, root at the top
//   Bell_Arm        a strip      one of its frilled arms
//   NinthBell       4.4 x 4.4    the bell from above, three cells across, the face inside it (calm / tolling)
//   Witnessed0..3   4.2 units    a wet mark; the mark with bone in it; half described (2x2); all of it (3x3)
// And three small things for the ones that stay the size of a person:
//   Rope            a strip      the wet rope the Shipmates drag
//   Lamp            a glow       the lamp on the Crew's Speaker
//   Ink             1.6 x 1.6    what runs from under the Log when an entry is nearly due
using System;
using System.Collections.Generic;
using Layer = OpenSeas.LeviathanArt.Layer;
using V3 = OpenSeas.LeviathanArt.V3;

namespace OpenSeas
{
    public static class SpreadPaint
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
        static float Frac(float x) { return x - (float)Math.Floor(x); }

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

        // The colours as they were laid down, unlit: for light, glints, rings and ghosts, which have no body to shade.
        static FeederTex Raw(Layer L)
        {
            var o = new FeederTex { W = L.W, H = L.H, Px = new byte[L.W * L.H * 4] };
            for (int j = 0; j < L.H; j++)
                for (int x = 0; x < L.W; x++)
                {
                    int i = j * L.W + x, q = ((L.H - 1 - j) * L.W + x) * 4;
                    o.Px[q] = (byte)(Clamp01(L.R[i]) * 255f); o.Px[q + 1] = (byte)(Clamp01(L.G[i]) * 255f); o.Px[q + 2] = (byte)(Clamp01(L.B[i]) * 255f);
                    o.Px[q + 3] = (byte)(Clamp01(L.A[i]) * 255f);
                }
            return o;
        }

        // ================================================================== the Slick
        // Flat and glossy, nearly black: what colour it has lies in long slow swirls, and a paler line runs just
        // inside its edge where it stands up from the water.
        public static FeederTex Oil(int seed)
        {
            var L = New(2.25f, 2.25f, 80);
            float ox = seed * 7.3f + 2f;
            V3 dark = new V3(0.035f, 0.04f, 0.048f), mid = new V3(0.085f, 0.1f, 0.11f), green = new V3(0.1f, 0.2f, 0.17f), purple = new V3(0.17f, 0.11f, 0.24f), lip = new V3(0.3f, 0.36f, 0.4f);
            Each(L, delegate(int i, float x, float s)
            {
                float r = Sqrt(x * x + s * s), th = (float)Math.Atan2(s, x);
                float edge = 0.8f + 0.1f * Sin(th * 3f + seed * 2.1f) + 0.06f * Sin(th * 5f + seed) + 0.3f * (Fbm(x * 1.6f + ox, s * 1.6f) - 0.5f);
                float d = edge - r;
                L.Set(i, dark);
                if (d < -0.24f) return;
                float w = Fbm(x * 0.8f + ox + 5f, s * 0.8f + 2f);
                float swirl = LeviathanArt.VN(x * 1.5f + w * 2.6f + ox, s * 1.5f - w * 2.2f);
                V3 c = V3.Mix(dark, mid, S(0.3f, 0.8f, swirl));
                c = V3.Mix(c, green, Bell(swirl - 0.66f, 0.07f) * 0.6f);
                c = V3.Mix(c, purple, Bell(swirl - 0.4f, 0.07f) * 0.6f);
                c = V3.Mix(c, lip, Bell(d - 0.05f, 0.035f) * 0.35f);
                L.Set(i, c);
                L.A[i] = S(-0.2f, 0.06f, d) * 0.95f * S(1.12f, 1f, r);
            });
            return Raw(L);
        }

        public static FeederTex OilSheen()
        {
            var L = New(2.5f, 2.5f, 64);
            V3 p = new V3(0.55f, 0.42f, 0.72f), t = new V3(0.34f, 0.66f, 0.6f), g = new V3(0.74f, 0.68f, 0.44f), b = new V3(0.4f, 0.56f, 0.8f);
            Each(L, delegate(int i, float x, float s)
            {
                float r = Sqrt(x * x + s * s);
                float w = Fbm(x * 0.7f + 3f, s * 0.7f + 7f);
                float v = LeviathanArt.VN(x * 0.9f + w * 2.2f, s * 0.9f - w * 2.2f) * 2.4f + r * 0.35f;
                float band = Bell(Sin(v * 6.2832f), 0.55f);
                float hue = Frac(v * 0.5f) * 4f;
                V3 c = hue < 1f ? V3.Mix(p, t, hue) : hue < 2f ? V3.Mix(t, g, hue - 1f) : hue < 3f ? V3.Mix(g, b, hue - 2f) : V3.Mix(b, p, hue - 3f);
                L.Set(i, c);
                L.A[i] = band * S(1.2f, 0.45f, r) * 0.5f;
            });
            return Raw(L);
        }

        public static FeederTex SlickHand()
        {
            var L = New(1.3f, 1.3f, 128);
            V3 skin = new V3(0.6f, 0.63f, 0.58f), shade = new V3(0.24f, 0.27f, 0.27f), oil = new V3(0.05f, 0.055f, 0.06f);
            Stroke(L, new[] { 0.035f, 0.63f, 0.005f, 0.36f, -0.01f, 0.12f }, 0.125f, 0.085f, skin, shade, 0.2f, 1f);      // the forearm
            Stroke(L, new[] { -0.01f, 0.1f, 0f, -0.08f }, 0.135f, 0.16f, skin, shade, 0.22f, 1f);                        // the palm
            float[] ang = { -64f, -24f, -6f, 12f, 33f };                    // the thumb, then the fingers: degrees from straight up
            float[] len = { 0.25f, 0.34f, 0.385f, 0.35f, 0.27f };
            float[] bx = { -0.13f, -0.1f, -0.035f, 0.035f, 0.1f };
            float[] bs = { 0.02f, -0.14f, -0.18f, -0.17f, -0.12f };
            for (int f = 0; f < 5; f++)
            {
                float a = ang[f] * 0.017453f, dx = Sin(a), ds = -Cos(a), curl = (f - 2f) * 0.012f;
                float mx = bx[f] + dx * len[f] * 0.55f, ms = bs[f] + ds * len[f] * 0.55f;
                float tx = bx[f] + dx * len[f] + curl, ts = bs[f] + ds * len[f];
                Stroke(L, new[] { bx[f], bs[f], mx, ms, tx, ts }, 0.047f, 0.03f, skin, shade, 0.19f, 1f);
                LeviathanArt.Bump(L, mx, ms, 0.045f, 0.035f, skin, 0.5f);                                                // a knuckle
                LeviathanArt.Bump(L, bx[f], bs[f], 0.05f, 0.03f, skin, 0.4f);
            }
            // oil running off it, and the arm going down into the rest
            Each(L, delegate(int i, float x, float s)
            {
                if (L.A[i] <= 0f) return;
                float drip = S(0.5f, 0.72f, Fbm(x * 11f + 1f, s * 2.4f));
                L.Mix(i, oil, drip * 0.8f * S(-0.5f, 0.25f, s));
                L.Mix(i, oil, S(0.2f, 0.6f, s) * 0.85f);
                L.A[i] *= S(0.64f, 0.34f, s);
            });
            return L.Done(true, 0, -1, null);
        }

        public static FeederTex SlickFace()
        {
            var L = New(1.5f, 1.5f, 96);
            V3 pale = new V3(0.6f, 0.68f, 0.64f);
            Each(L, delegate(int i, float x, float s)
            {
                float half = 0.44f - 0.13f * S(0.05f, 0.6f, s);                    // narrower to the chin
                float q = Sqrt(Sq(x / half) + Sq((s + 0.02f) / 0.6f));
                L.Set(i, pale * (0.82f + 0.3f * Fbm(x * 5f, s * 5f)));
                float a = S(1f, 0.4f, q);
                for (int side = -1; side <= 1; side += 2)
                {
                    float e = Sqrt(Sq((x - side * 0.165f) / 0.105f) + Sq((s + 0.13f + 0.02f * side * x) / 0.075f));
                    a *= S(0.55f, 1.15f, e);                                        // the hollows of its eyes
                    float nn = Sqrt(Sq((x - side * 0.035f) / 0.022f) + Sq((s - 0.075f) / 0.035f));
                    a *= S(0.5f, 1.2f, nn);
                }
                float m = Sqrt(Sq(x / 0.115f) + Sq((s - 0.3f) / 0.14f));           // the mouth, open
                a *= S(0.6f, 1.1f, m);
                a *= 0.75f + 0.25f * Bell(s + 0.3f, 0.12f) + 0.2f * Bell(Math.Abs(x) - 0.24f, 0.07f) * Bell(s - 0.05f, 0.1f);   // brow, cheekbones
                L.A[i] = Clamp01(a) * 0.95f;
            });
            return Raw(L);
        }

        public static FeederTex Ripple()
        {
            var L = New(1f, 1f, 128);
            Each(L, delegate(int i, float x, float s)
            {
                float r = Sqrt(x * x + s * s) * 2f, th = (float)Math.Atan2(s, x);
                L.Set(i, new V3(0.8f, 0.92f, 0.96f));
                float broken = 0.65f + 0.35f * Sin(th * 5f + Fbm(x * 3f, s * 3f) * 6f);
                L.A[i] = (Bell(r - 0.86f, 0.045f) * 0.9f + Bell(r - 0.6f, 0.035f) * 0.4f) * broken;
            });
            return Raw(L);
        }

        // ================================================================== the Heralds
        public static FeederTex Herald(int flick)
        {
            var L = New(0.4f, 0.8f, 160);
            V3 silver = new V3(0.8f, 0.83f, 0.87f), back = new V3(0.19f, 0.24f, 0.31f), dark = new V3(0.07f, 0.09f, 0.12f), fin = new V3(0.5f, 0.56f, 0.63f);
            float b = flick * 0.055f;
            for (int side = -1; side <= 1; side += 2)
            {
                Stroke(L, new[] { b * 0.6f, 0.17f, b * 1.0f + side * 0.045f, 0.27f, b * 1.5f + side * 0.08f, 0.37f }, 0.03f, 0.011f, fin, dark, 0.03f, 0.6f);     // the fork of the tail
                Stroke(L, new[] { side * 0.06f, -0.15f, side * 0.13f, -0.09f, side * 0.15f, -0.01f }, 0.026f, 0.008f, fin, dark, 0.03f, 0.6f);                // a fin either side
            }
            L.Curve(new[] { 0f, -0.33f, 0f, -0.2f, b * 0.15f, 0f, b * 0.6f, 0.2f }, delegate(float t)
            {
                float prof = t < 0.3f ? Lerp(0.62f, 1f, S(0f, 0.3f, t)) : Lerp(1f, 0.2f, S(0.3f, 1f, t));
                return 0.105f * prof;
            }, 10);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.8f, dn);
                V3 c = V3.Mix(silver, back, S(0.5f, 0.12f, dn));                    // the dark back down the middle, silver either side
                c = c * (0.88f + 0.2f * Sin(t * 46f));                              // the bars of its flanks
                c = V3.Mix(c, dark, 0.45f * S(0.8f, 1f, dn));
                L.Mix(i, c, k); L.Hh[i] = Lerp(L.Hh[i], 0.03f + 0.11f * Sqrt(1f - dn * dn), k); L.Sp[i] = 1f; Cover(L, i, k);
            });
            // the eyes: on the top of its head, turned straight up
            for (int side = -1; side <= 1; side += 2)
                L.Disk(side * 0.05f, -0.27f, 0.04f, delegate(int i, float dn, float t)
                {
                    float k = S(1f, 0.85f, dn);
                    V3 c = new V3(0.93f, 0.94f, 0.86f);
                    c = V3.Mix(c, dark, S(0.68f, 0.85f, dn));
                    c = V3.Mix(c, new V3(0.02f, 0.02f, 0.03f), S(0.5f, 0.36f, dn));
                    L.Mix(i, c, k); L.Hh[i] = Lerp(L.Hh[i], 0.13f + 0.04f * Sqrt(1f - dn * dn), k); L.Sp[i] = 1f; Cover(L, i, k);
                });
            return L.Done(true, 0, -1, null);
        }

        public static FeederTex HeraldGlint()
        {
            var L = New(1f, 1f, 64);
            Each(L, delegate(int i, float x, float s)
            {
                float r = Sqrt(x * x + s * s);
                L.Set(i, new V3(0.86f, 0.96f, 1f));
                float v = Math.Max(Bell(x, 0.03f) * Bell(s, 0.3f), Bell(s, 0.03f) * Bell(x, 0.3f)) + Bell(r, 0.1f) * 0.9f;
                L.A[i] = Clamp01(v) * S(0.5f, 0.3f, r);
            });
            return Raw(L);
        }

        // ================================================================== the Ninth Bell
        public static FeederTex BellTentacle()
        {
            var L = New(0.3f, 2.4f, 160);
            V3 glass = new V3(0.62f, 0.8f, 0.86f), deep = new V3(0.22f, 0.38f, 0.47f), bead = new V3(0.93f, 0.96f, 0.9f);
            Each(L, delegate(int i, float x, float s)
            {
                float t = (s + 1.2f) / 2.4f, ax = Math.Abs(x);
                float knot = Bell(Frac(s * 5.5f + 0.2f * Sin(s * 3f)) - 0.5f, 0.17f);     // the stinging beads along it
                float hw = 0.075f + 0.055f * knot;
                float d = hw - ax;
                L.Set(i, deep);
                if (d < 0f) return;
                float e = ax / hw;
                V3 c = V3.Mix(glass, deep, e * e);
                c = V3.Mix(c, bead, knot * 0.7f * (1f - e));
                L.Set(i, c); L.Hh[i] = (0.05f + 0.04f * knot) * Sqrt(1f - e * e); L.Sp[i] = 1f;
                L.A[i] = S(0f, 0.02f, d) * 0.88f * S(1f, 0.8f, t) * S(0f, 0.02f, t);
            });
            return L.Done(true, 0, -1, null);
        }

        public static FeederTex BellArm()
        {
            var L = New(0.6f, 1.8f, 128);
            V3 pink = new V3(0.78f, 0.5f, 0.6f), deep = new V3(0.38f, 0.17f, 0.27f), core = new V3(0.9f, 0.74f, 0.78f);
            Each(L, delegate(int i, float x, float s)
            {
                float t = (s + 0.9f) / 1.8f, ax = Math.Abs(x), side = x < 0f ? -1f : 1f;
                float frill = side < 0f ? Sin(s * 23f + 0.5f) + 0.5f * Sin(s * 47f + 1f) : Sin(s * 31f + 2.1f) + 0.5f * Sin(s * 13f);
                float hw = (0.2f + 0.045f * frill) * (1f - 0.25f * t);                                                // the frill, each side its own
                float d = hw - ax;
                L.Set(i, deep);
                if (d < 0f) return;
                float e = ax / hw;
                float fold = Sin(s * 34f + Fbm(x * 3f, s * 3f) * 5f);
                V3 c = V3.Mix(pink, deep, 0.5f + 0.5f * fold * S(0.15f, 0.7f, e));
                c = V3.Mix(c, core, S(0.3f, 0f, e) * 0.7f);
                L.Set(i, c); L.Hh[i] = 0.09f * Sqrt(1f - e * e) + 0.035f * fold * e; L.Sp[i] = 0.9f;
                L.A[i] = S(0f, 0.025f, d) * S(1f, 0.82f, t) * S(0f, 0.03f, t);
            });
            return L.Done(true, 0, -1, null);
        }

        // From above: a dome of dark glass three cells across, and the face that was rung into it looking up through
        // the crown. Tolling (open), its eyes and mouth are wide and the glass is warm inside.
        public static FeederTex NinthBell(bool open)
        {
            var L = New(4.4f, 4.4f, 96);
            const float R = 1.5f;
            V3 glass = new V3(0.12f, 0.23f, 0.28f), rim = new V3(0.4f, 0.6f, 0.64f), canal = new V3(0.62f, 0.8f, 0.82f);
            V3 face = new V3(0.82f, 0.84f, 0.77f), faceSh = new V3(0.4f, 0.46f, 0.46f), pit = new V3(0.025f, 0.025f, 0.035f), warm = new V3(0.5f, 0.12f, 0.17f);
            Each(L, delegate(int i, float x, float s)
            {
                float r = Sqrt(x * x + s * s), th = (float)Math.Atan2(s, x);
                float edge = R * (1f + 0.03f * Cos(th * 16f)), d = edge - r;
                L.Set(i, glass);
                if (d < -0.04f) return;
                float e = Clamp01(r / edge);
                V3 c = V3.Mix(glass, rim, S(0.7f, 1f, e) * 0.85f);
                float cn = Bell(Sin(th * 4f + 0.39f), 0.06f) * S(0.42f, 0.6f, e);                   // eight canals, crown to rim
                c = V3.Mix(c, canal, cn * 0.5f);
                c = V3.Mix(c, canal, Bell(e - 0.9f, 0.022f) * 0.5f);                                 // and the one that runs round it
                c = c * (0.88f + 0.24f * Fbm(x * 3f, s * 3f));
                if (open) c = V3.Mix(c, warm, S(0.95f, 0.25f, e) * 0.42f);
                // the light that lies on glass: a long pale crescent toward the north-west
                float cres = Bell(r - 1.08f, 0.09f) * S(-1.75f, -2.2f, th) * S(-3.0f, -2.6f, th);
                c = V3.Mix(c, new V3(0.9f, 0.97f, 1f), cres * 0.5f);
                L.Set(i, c);
                float eh = Clamp01(r / (R * 1.03f));                                                 // (round, whatever its rim does: no rays in the shine)
                L.Hh[i] = 0.8f * Sqrt(1f - eh * eh);
                L.Sp[i] = Lerp(0.15f, 1f, S(0.45f, 0.9f, e));                                        // (no glare over the face)
                L.A[i] = Lerp(0.74f, 0.97f, S(0.5f, 1f, e)) * S(-0.04f, 0.02f, d);
            });
            // the face inside (drawn at one size, shown a fifth larger)
            float eyeRx = open ? 0.13f : 0.12f, eyeRs = open ? 0.125f : 0.085f;
            Each(L, delegate(int i, float wx, float ws)
            {
                float x = wx / 1.22f, s = ws / 1.22f;
                float half = 0.6f - 0.14f * S(0.1f, 0.85f, s);
                float q = Sqrt(Sq(x / half) + Sq((s - 0.02f) / 0.82f));
                if (q > 1.04f) return;
                float k = S(1.03f, 0.86f, q);
                V3 c = V3.Mix(face, faceSh, S(0.45f, 1f, q) * 0.85f) * (0.93f + 0.13f * Fbm(x * 7f, s * 7f));
                c = V3.Mix(c, faceSh, Bell(Math.Abs(x) - 0.31f, 0.1f) * Bell(s - 0.28f, 0.2f) * 0.55f);     // the hollows of its cheeks
                c = V3.Mix(c, faceSh, Bell(s + 0.32f, 0.05f) * S(0.42f, 0.2f, Math.Abs(x)) * 0.4f);         // the brow
                for (int side = -1; side <= 1; side += 2)
                {
                    float ex = side * 0.215f, es = -0.17f;
                    float eq = Sqrt(Sq((x - ex) / eyeRx) + Sq((s - es) / eyeRs));
                    c = V3.Mix(c, faceSh * 0.6f, S(1.6f, 1f, eq) * 0.7f);
                    if (open)
                    {
                        c = V3.Mix(c, pit, S(1.08f, 0.8f, eq));
                        float pd = Sqrt(Sq(x - ex) + Sq(s - es));
                        c = V3.Mix(c, new V3(0.95f, 0.97f, 0.92f), S(0.034f, 0.019f, pd));                  // what looks out of them
                    }
                    else
                    {
                        // shut: the lid, and the dark line where it meets the cheek
                        c = V3.Mix(c, faceSh * 0.75f, S(1f, 0.55f, eq) * 0.55f);
                        float lid = Bell(s - (es + 0.035f - 0.04f * Sq((x - ex) / 0.12f)), 0.013f) * S(0.125f, 0.09f, Math.Abs(x - ex));
                        c = V3.Mix(c, pit, lid * 0.9f);
                    }
                    float nq = Sqrt(Sq((x - side * 0.04f) / 0.022f) + Sq((s - 0.1f) / 0.04f));
                    c = V3.Mix(c, pit, S(1.1f, 0.6f, nq) * 0.9f);
                }
                if (open)
                {
                    float mq = Sqrt(Sq(x / 0.2f) + Sq((s - 0.45f) / 0.27f));
                    c = V3.Mix(c, faceSh * 0.55f, S(1.35f, 1f, mq) * 0.7f);
                    c = V3.Mix(c, pit, S(1.05f, 0.85f, mq));
                    c = V3.Mix(c, new V3(0.35f, 0.07f, 0.1f), S(0.6f, 0.1f, mq) * 0.6f * S(0.4f, 0.6f, s));   // the throat
                    float teeth = S(0.26f, 0.235f, s) * S(1.0f, 0.9f, mq) * (0.55f + 0.45f * Sin(x * 95f));
                    c = V3.Mix(c, new V3(0.86f, 0.84f, 0.74f), Clamp01(teeth) * 0.9f);
                }
                else
                {
                    float line = Bell(s - (0.4f + 0.035f * Cos(x * 9f)), 0.016f) * S(0.2f, 0.14f, Math.Abs(x));
                    c = V3.Mix(c, pit, line * 0.9f);
                    c = V3.Mix(c, faceSh, Bell(s - 0.47f, 0.03f) * S(0.14f, 0.05f, Math.Abs(x)) * 0.4f);    // under the lip
                }
                c = V3.Mix(c, glass, 0.2f);                                                                  // it is under glass
                L.Mix(i, c, k * 0.94f);
                Cover(L, i, k * 0.97f);
            });
            // the lights round its rim, one to a lobe
            for (int k = 0; k < 16; k++)
            {
                float a = k * (6.2832f / 16f);
                LeviathanArt.Bump(L, Cos(a) * R * 0.955f, Sin(a) * R * 0.955f, 0.055f, 0.03f, new V3(0.95f, 1f, 0.97f), open ? 1f : 0.8f);
            }
            return L.Done(true, 0, -1, null);
        }

        // ================================================================== small things for the human-sized
        // The Shipmates' rope: laid hemp, dark with water, frayed out at its end (the bottom of the strip).
        public static FeederTex Rope()
        {
            var L = New(0.3f, 1.6f, 160);
            V3 hemp = new V3(0.56f, 0.47f, 0.31f), wet = new V3(0.25f, 0.21f, 0.15f);
            Each(L, delegate(int i, float x, float s)
            {
                float t = (s + 0.8f) / 1.6f, ax = Math.Abs(x);
                float fray = S(0.86f, 1f, t);
                float hw = 0.105f * (1f - 0.35f * fray);
                float d = hw - ax;
                L.Set(i, wet);
                if (d < 0f) return;
                float e = ax / hw;
                float twist = Sin(s * 46f + x * 34f);
                V3 c = V3.Mix(hemp, wet, 0.3f + 0.4f * Fbm(x * 6f, s * 3f) + 0.25f * t) * (0.85f + 0.22f * twist);
                float strands = fray * (0.5f + 0.5f * Sin(x * 150f));                         // the end of it, come apart
                L.Set(i, c); L.Hh[i] = 0.07f * Sqrt(1f - e * e) + 0.012f * twist; L.Sp[i] = 0.6f;
                L.A[i] = S(0f, 0.02f, d) * (1f - strands * 0.85f) * S(1f, 0.93f, t) * S(0f, 0.03f, t);
            });
            return L.Done(true, 0, -1, null);
        }

        // The Speaker's lamp: green, small, with a wide soft halo.
        public static FeederTex Lamp()
        {
            var L = New(1f, 1f, 64);
            Each(L, delegate(int i, float x, float s)
            {
                float r = Sqrt(x * x + s * s) * 2f;
                L.Set(i, V3.Mix(new V3(0.5f, 1f, 0.62f), new V3(0.9f, 1f, 0.92f), Bell(r, 0.12f)));
                L.A[i] = Clamp01(Bell(r, 0.14f) + 0.4f * Bell(r, 0.42f)) * S(1f, 0.7f, r);
            });
            return Raw(L);
        }

        // The Log's ink: black, run out across the ground in fingers.
        public static FeederTex Ink()
        {
            var L = New(1.6f, 1.6f, 96);
            Each(L, delegate(int i, float x, float s)
            {
                float r = Sqrt(x * x + s * s), th = (float)Math.Atan2(s, x);
                float finger = (float)Math.Pow(0.5f + 0.5f * Sin(th * 9f + Fbm(x * 1.5f, s * 1.5f) * 5f), 3.0);
                float edge = 0.42f + 0.3f * finger * (0.4f + 0.6f * Fbm(Cos(th) * 2f + 4f, Sin(th) * 2f)) + 0.08f * (Fbm(x * 4f, s * 4f) - 0.5f);
                float d = edge - r;
                L.Set(i, new V3(0.025f, 0.025f, 0.045f) * (0.8f + 0.6f * Fbm(x * 7f, s * 7f)));
                L.A[i] = S(-0.035f, 0.03f, d) * 0.92f;
            });
            return Raw(L);
        }

        // ================================================================== the Witnessed
        // The wet it stands in: dark, glossy, torn at the edge. `tatter` 0 is a puddle, 1 is rags.
        static void Drape(Layer L, float R, float tatter, int seed, V3 dark, V3 mid, float height, float alpha)
        {
            Each(L, delegate(int i, float x, float s)
            {
                float r = Sqrt(x * x + s * s), th = (float)Math.Atan2(s, x);
                float tw = th + r * 0.38f + (Fbm(x * 0.7f + seed, s * 0.7f) - 0.5f) * 1.3f;          // the rags all curl one way
                float u = Frac(tw * 7f / 6.2832f + seed * 0.37f);
                float spike = (float)Math.Pow(1f - Math.Abs(u - 0.5f) * 2f, 1.4);                     // 0 between two rags, 1 at a rag's point
                float lobe = 0.5f + 0.5f * Sin(tw * 3f + seed);                                       // some longer than others
                float edge = R * (1f - tatter * 0.45f * (1f - spike * (0.5f + 0.5f * lobe))) + 0.14f * (Fbm(x * 1.6f + seed, s * 1.6f) - 0.5f);
                float d = edge - r;
                if (d < -0.07f) return;
                float e = Clamp01(r / edge);
                float ridge = Cos((u - 0.5f) * 6.2832f);                                              // a fold down the middle of each
                V3 c = V3.Mix(dark, mid, (0.5f + 0.5f * ridge * tatter) * S(0.1f, 0.85f, e) * 0.9f) * (0.88f + 0.24f * Fbm(x * 4f, s * 4f));
                L.Set(i, c);
                L.Hh[i] = height * (0.55f * Sqrt(1f - e * e) + 0.14f * ridge * e * tatter);
                L.Sp[i] = 0.55f;
                L.A[i] = S(-0.07f, 0.05f, d) * alpha;
            });
        }

        // a run of wet on the ground: thin, and thinner toward its end
        static void Trickle(Layer L, float[] pts, float r0, float r1, V3 col)
        {
            L.Curve(pts, delegate(float t) { return r0 + (r1 - r0) * t; }, 10);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.2f, dn) * (0.6f - 0.35f * t);
                if (L.A[i] < 0.02f) L.Set(i, col);
                Cover(L, i, k);
            });
        }

        static void Knob(Layer L, float x, float s, float r, V3 bone, V3 stain, float h)
        {
            L.Disk(x, s, r, delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.8f, dn);
                L.Mix(i, V3.Mix(bone, stain, 0.55f * dn * dn), k);
                L.Hh[i] = Lerp(L.Hh[i], h * (0.4f + 0.6f * Sqrt(1f - dn * dn)), k);
                L.Sp[i] = Lerp(L.Sp[i], 0.5f, k);
                Cover(L, i, k);
            });
        }

        // A run of vertebrae along a line of points, each with its two wings (wing 0: none).
        static void Chain(Layer L, float[] p, int count, float r0, float r1, V3 bone, V3 stain, float h, float wing)
        {
            int n = p.Length / 2;
            float[] acc = new float[n];
            for (int k = 1; k < n; k++) acc[k] = acc[k - 1] + Sqrt(Sq(p[k * 2] - p[k * 2 - 2]) + Sq(p[k * 2 + 1] - p[k * 2 - 1]));
            float total = acc[n - 1];
            for (int k = 0; k < count; k++)
            {
                float f = count == 1 ? 0f : k / (float)(count - 1), at = f * total;
                int seg = 1;
                while (seg < n - 1 && acc[seg] < at) seg++;
                float u = (at - acc[seg - 1]) / Math.Max(1e-5f, acc[seg] - acc[seg - 1]);
                float ax = p[seg * 2 - 2], as0 = p[seg * 2 - 1], bx = p[seg * 2], bs = p[seg * 2 + 1];
                float x = ax + (bx - ax) * u, s = as0 + (bs - as0) * u;
                float dx = bx - ax, ds = bs - as0, m = Sqrt(dx * dx + ds * ds);
                if (m < 1e-5f) { dx = 0f; ds = 1f; } else { dx /= m; ds /= m; }
                float r = r0 + (r1 - r0) * f;
                if (wing > 0f)
                    Stroke(L, new[] { x - ds * r * wing, s + dx * r * wing, x + ds * r * wing, s - dx * r * wing }, r * 0.42f, r * 0.42f, bone, stain, h * 0.8f, 0.5f);
                Knob(L, x, s, r, bone, stain, h);
            }
        }

        // A hand of bone at (x, s), its fingers toward `a` (radians: 0 east, a quarter turn south): as many fingers
        // as it was said to have.
        static void Claw(Layer L, float x, float s, float a, float size, int fingers, V3 bone, V3 stain, float h)
        {
            Stroke(L, new[] { x - Cos(a) * size * 0.3f, s - Sin(a) * size * 0.3f, x, s }, size * 0.17f, size * 0.22f, bone, stain, h, 0.5f);
            for (int f = 0; f < fingers; f++)
            {
                float fa = a + (f - (fingers - 1) * 0.5f) * (1.7f / fingers + 0.1f);
                float fl = size * (0.8f + 0.2f * Sin(f * 1.9f + 1f));
                float bx = x + Cos(fa) * size * 0.16f, bs = s + Sin(fa) * size * 0.16f;
                float mx = bx + Cos(fa) * fl * 0.5f, ms = bs + Sin(fa) * fl * 0.5f;
                float hook = fa + (f < fingers * 0.5f ? 0.55f : -0.55f);
                float tx = mx + Cos(hook) * fl * 0.5f, ts = ms + Sin(hook) * fl * 0.5f;
                Stroke(L, new[] { bx, bs, mx, ms, tx, ts }, size * 0.075f, size * 0.012f, bone, stain, h, 0.6f);
                Knob(L, mx, ms, size * 0.085f, bone, stain, h * 1.1f);
                Knob(L, (bx + mx) * 0.5f, (bs + ms) * 0.5f, size * 0.07f, bone, stain, h * 1.05f);     // one knuckle too many, on every finger
                Knob(L, bx, bs, size * 0.085f, bone, stain, h * 1.05f);
            }
        }

        // Its skull from above: the dome at the back, the long hooked beak to the north.
        static void Skull(Layer L, float x, float s, float r, bool left, bool right, bool teeth, V3 bone, V3 stain, float h)
        {
            V3 pit = new V3(0.04f, 0.03f, 0.04f);
            if (teeth)
                for (int k = 0; k < 5; k++)
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float ts = s - r * (0.75f + k * 0.26f), half = r * (0.5f - 0.075f * k);
                        LeviathanArt.Tooth(L, x + side * half, ts, side * 1f, -0.35f, r * (0.36f - 0.03f * k), r * 0.1f);
                    }
            Stroke(L, new[] { x, s - r * 0.4f, x, s - r * 1.3f, x + r * 0.12f, s - r * 2.1f }, r * 0.62f, r * 0.1f, bone, stain, h, 0.6f);      // the beak
            L.Disk(x, s, r, delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.86f, dn);
                float px = L.X(i % L.W, i / L.W), ps = L.rowS[i / L.W];
                V3 c = V3.Mix(bone, stain, 0.5f * dn * dn) * (0.92f + 0.14f * Fbm(px * 8f, ps * 8f));
                c = V3.Mix(c, stain * 0.7f, Bell(px - x, r * 0.035f) * 0.5f);                          // the seam down its crown
                L.Mix(i, c, k); L.Hh[i] = Lerp(L.Hh[i], h * (0.55f + 0.75f * Sqrt(1f - dn * dn)), k); L.Sp[i] = 0.6f; Cover(L, i, k);
            });
            for (int side = -1; side <= 1; side += 2)
            {
                if ((side < 0 && !left) || (side > 0 && !right)) continue;
                float ex = x + side * r * 0.52f, es = s - r * 0.62f;
                L.Disk(ex, es, r * 0.3f, delegate(int i, float dn, float t) { L.Mix(i, pit, S(1f, 0.6f, dn)); L.Hh[i] -= h * 0.4f * (1f - dn); });
                if (teeth) L.Disk(ex, es, r * 0.085f, delegate(int i, float dn, float t) { L.Mix(i, new V3(0.9f, 0.93f, 0.95f), S(1f, 0.4f, dn)); });
            }
        }

        static void Ribs(Layer L, int pairs, float s0, float s1, float w0, float w1, float r, V3 bone, V3 stain, float h)
        {
            for (int k = 0; k < pairs; k++)
            {
                float f = pairs == 1 ? 0f : k / (float)(pairs - 1), sk = s0 + (s1 - s0) * f;
                float w = (w0 + (w1 - w0) * f) * (0.8f + 0.2f * Sin(f * 3.1416f));
                for (int side = -1; side <= 1; side += 2)
                    Stroke(L, new[] { side * 0.07f, sk, side * w * 0.55f, sk - w * 0.04f, side * w, sk + w * 0.26f, side * w * 0.86f, sk + w * 0.66f }, r, r * 0.4f, bone, stain, h, 0.5f);      // out, and swept back
            }
        }

        // 0: a wet mark. 1: the mark, and what has been said of it gone to bone. 2: half of it described (it covers
        // two tiles by two). 3: all of it (three by three). Each fills a picture 4.2 units across; the game draws the
        // first two small.
        public static FeederTex Witnessed(int stage)
        {
            int ppc = stage <= 1 ? 54 : stage == 2 ? 77 : 100;
            var L = New(4.2f, 4.2f, ppc);
            V3 bone = new V3(0.84f, 0.8f, 0.71f), stain = new V3(0.5f, 0.37f, 0.38f);
            V3 wet = new V3(0.06f, 0.075f, 0.09f), wetMid = new V3(0.17f, 0.2f, 0.23f);
            V3 dark = new V3(0.1f, 0.085f, 0.11f), mid = new V3(0.33f, 0.29f, 0.34f);
            if (stage <= 1)
            {
                Drape(L, 1.5f, 0.3f, 3, wet, wetMid, 0.07f, 0.9f);
                // where it ran up out of the water
                Trickle(L, new[] { 0.35f, 1.0f, 0.6f, 1.45f, 0.45f, 1.95f }, 0.16f, 0.05f, wet);
                Trickle(L, new[] { -0.5f, 0.95f, -0.75f, 1.4f, -0.7f, 1.8f }, 0.13f, 0.04f, wet);
                Trickle(L, new[] { 1.05f, 0.3f, 1.5f, 0.5f, 1.85f, 0.45f }, 0.11f, 0.03f, wet);
                // not yet anything: two paler places, and the thought of ribs
                Each(L, delegate(int i, float x, float s)
                {
                    if (L.A[i] <= 0.3f) return;
                    float eyes = Bell(Sqrt(Sq(Math.Abs(x + 0.05f) - 0.3f) + Sq(s + 0.75f)), 0.14f);
                    float ribs = Bell(Sin(s * 9f - Math.Abs(x) * 3f), 0.3f) * S(1f, 0.3f, Math.Abs(x)) * S(-0.5f, -0.2f, s) * S(0.75f, 0.45f, s);
                    L.Mix(i, new V3(0.45f, 0.52f, 0.55f), eyes * (stage == 0 ? 0.42f : 0.2f) + ribs * (stage == 0 ? 0.13f : 0f));
                });
                if (stage == 1)
                {
                    Chain(L, new[] { -0.08f, -0.5f, 0.02f, 0.1f, 0.06f, 0.65f }, 5, 0.14f, 0.11f, bone, stain, 0.34f, 1.7f);
                    Ribs(L, 3, -0.4f, 0.35f, 0.95f, 0.75f, 0.075f, bone, stain, 0.3f);
                    Skull(L, -0.08f, -0.95f, 0.36f, true, false, false, bone, stain, 0.3f);
                    Claw(L, 0.95f, 0.75f, 0.9f, 0.62f, 6, bone, stain, 0.28f);
                    // the rest of its head is still only wet
                    Each(L, delegate(int i, float x, float s)
                    {
                        float m = S(-0.02f, 0.3f, x + 0.25f * (Fbm(x * 3f, s * 3f) - 0.5f)) * S(-0.35f, -0.6f, s);
                        L.Mix(i, wet * 1.3f, m * 0.92f);
                        L.Hh[i] = Lerp(L.Hh[i], 0.08f, m);
                    });
                }
                return L.Done(true, 0, -1, null);
            }
            if (stage == 2)
            {
                Drape(L, 2.0f, 0.75f, 5, dark, mid, 0.2f, 0.95f);
                Chain(L, new[] { 0f, -0.75f, 0.05f, 0.2f, 0f, 1.05f }, 8, 0.125f, 0.085f, bone, stain, 0.42f, 1.7f);
                Ribs(L, 5, -0.6f, 0.55f, 1.0f, 0.62f, 0.062f, bone, stain, 0.36f);
                Stroke(L, new[] { 0.3f, -0.6f, 0.85f, -0.5f, 1.3f, -0.15f }, 0.1f, 0.085f, bone, stain, 0.36f, 0.5f);            // the arm it has
                Stroke(L, new[] { 1.3f, -0.15f, 1.5f, -0.55f, 1.42f, -1.0f }, 0.085f, 0.065f, bone, stain, 0.36f, 0.5f);
                Knob(L, 1.3f, -0.15f, 0.12f, bone, stain, 0.42f);
                Claw(L, 1.4f, -1.1f, -1.75f, 0.5f, 4, bone, stain, 0.34f);
                Stroke(L, new[] { -0.3f, -0.6f, -0.8f, -0.45f, -1.2f, -0.1f }, 0.1f, 0.05f, bone, stain, 0.36f, 0.5f);          // and the one nobody has looked at
                Skull(L, 0f, -1.05f, 0.33f, true, false, false, bone, stain, 0.38f);
                // everything on its left is still undecided: it runs
                Each(L, delegate(int i, float x, float s)
                {
                    float m = S(-0.15f, -0.75f, x + 0.5f * (Fbm(x * 1.4f + 9f, s * 1.4f) - 0.5f)) * S(0.3f, 0.75f, L.A[i]);
                    float streak = 0.75f + 0.25f * Sin(s * 13f + Fbm(x * 2f, s * 2f) * 5f);
                    L.Mix(i, dark * 1.25f * streak, m * 0.9f);
                    L.Hh[i] = Lerp(L.Hh[i], 0.1f, m * 0.9f);
                });
                return L.Done(true, 0, -1, null);
            }
            Drape(L, 2.08f, 0.8f, 8, dark, mid, 0.24f, 0.96f);
            // the lash: a tail of small bones, round behind it to the east, barbed
            float[] lash = { 0.05f, 1.0f, 0.55f, 1.5f, 1.2f, 1.55f, 1.7f, 1.15f, 1.9f, 0.45f, 1.8f, -0.15f };
            Chain(L, lash, 21, 0.1f, 0.055f, bone, stain, 0.32f, 1.5f);
            LeviathanArt.Tooth(L, 1.8f, -0.15f, -0.25f, -1f, 0.34f, 0.06f);
            // hind legs, folded under it
            for (int side = -1; side <= 1; side += 2)
            {
                Stroke(L, new[] { side * 0.2f, 0.85f, side * 0.75f, 0.7f, side * 1.05f, 1.05f }, 0.1f, 0.07f, bone, stain, 0.3f, 0.5f);
                if (side < 0) { Stroke(L, new[] { -1.05f, 1.05f, -0.95f, 1.4f, -0.75f, 1.6f }, 0.07f, 0.05f, bone, stain, 0.3f, 0.5f); Claw(L, -0.72f, 1.66f, 1.2f, 0.32f, 3, bone, stain, 0.28f); }
                Knob(L, side * 1.05f, 1.05f, 0.11f, bone, stain, 0.36f);
            }
            Chain(L, new[] { 0f, -0.95f, 0f, 0f, 0f, 1.0f }, 10, 0.125f, 0.095f, bone, stain, 0.46f, 2.1f);
            Ribs(L, 7, -0.8f, 0.6f, 1.05f, 0.55f, 0.06f, bone, stain, 0.4f);
            Knob(L, 0f, 0.98f, 0.2f, bone, stain, 0.4f);                                                                     // the hips
            for (int side = -1; side <= 1; side += 2)
            {
                Stroke(L, new[] { side * 0.32f, -0.72f, side * 0.9f, -0.65f, side * 1.38f, -0.3f }, 0.105f, 0.09f, bone, stain, 0.4f, 0.5f);
                Stroke(L, new[] { side * 1.38f, -0.3f, side * 1.58f, -0.75f, side * 1.48f, -1.2f }, 0.09f, 0.065f, bone, stain, 0.4f, 0.5f);
                Knob(L, side * 1.38f, -0.3f, 0.125f, bone, stain, 0.46f);
                Knob(L, side * 0.32f, -0.72f, 0.13f, bone, stain, 0.46f);
            }
            Claw(L, 1.46f, -1.3f, -1.75f, 0.5f, 4, bone, stain, 0.36f);
            Claw(L, -1.46f, -1.3f, -1.4f, 0.56f, 7, bone, stain, 0.36f);                                                     // "the left hand has too many knuckles"
            Skull(L, 0f, -1.2f, 0.31f, true, true, true, bone, stain, 0.42f);
            return L.Done(true, 0, -1, null);
        }
    }
}
