// The Driller's look, as numbers and paint. Plain C# (no game or engine types), like LeviathanArt, whose canvas it
// uses: it runs on a background thread.
//
// Seen from above, head first: a sawshark the size of a ship. A long flat saw of bone runs out ahead of it, stained
// with rust, a feeler trailing from each side of it half way down; its teeth are painted apart, as a strip that the
// drawer runs along both edges like the chain of a saw. Behind the saw a broad flat head with a pair of small dark
// eyes ringed in amber; a hide the green of old copper, near black down the spine, crossed by bands the orange of
// rust that break into spots on the flanks; rows of amber pores down the head and along each side that glow in the
// dark of the sea floor; pale rims to the fins; the scratches of all the rock it has gone through down its head and
// back; wide swept pectoral fins, smaller pelvic fins, two dorsal fins standing on the spine, a tail like a blade.
//
// Texture layout as the Devil Whale's: the top row of a body texture is its front.
using System;

namespace OpenSeas
{
    public class DrillerSkin { public FeederTex body, glow, saw, teeth; }

    public static class DrillerArt
    {
        public const float SawLen = 7.2f, BodyLength = 24f, Tail = 2.8f, Total = BodyLength + Tail;      // the body texture covers 0 .. Total
        public const float MeshWidth = 11.8f;                     // the body's ribbon: room for the pectoral fins
        public const float SawMesh = 4.6f, SawFrom = -SawLen - 0.3f, SawTo = 0.9f;                         // the saw's own square
        public const float TeethOut = 0.95f;                      // how far the teeth stand out from the blade
        public const float EyeS = 2.5f, EyeX = 1.72f;

        static readonly float[] WS = { 0f, 0.8f, 1.8f, 3.2f, 5f, 7.5f, 10f, 13f, 16f, 19f, 22f, 24f };
        static readonly float[] WW = { 2.3f, 3.6f, 5.2f, 6.6f, 7.3f, 7.4f, 6.8f, 5.6f, 4.2f, 3.0f, 2.0f, 1.3f };

        // The hull's width at s cells back from the root of the saw (its hit boxes and what it breaks use this).
        public static float WidthAt(float s) { return Interp(WS, WW, s); }

        static float Interp(float[] xs, float[] ys, float x)
        {
            if (x <= xs[0]) return ys[0];
            for (int i = 1; i < xs.Length; i++)
                if (x <= xs[i]) { float t = (x - xs[i - 1]) / (xs[i] - xs[i - 1]); t = t * t * (3f - 2f * t); return ys[i - 1] + (ys[i] - ys[i - 1]) * t; }
            return ys[ys.Length - 1];
        }

        static float S(float a, float b, float x) { return LeviathanArt.S(a, b, x); }
        static float C01(float x) { return LeviathanArt.Clamp01(x); }

        // Half the blade's width at s (s is negative ahead of the head: -SawLen is the tip).
        public static float BladeHalf(float s)
        {
            float h = 0.5f + 0.36f * S(-SawLen, 0.6f, s);
            float tip = (float)Math.Sqrt(Math.Max(0f, (s + SawLen) * 0.8f));
            return Math.Min(h, tip);
        }

        static float HullHalf(float s)
        {
            if (s > BodyLength) return Math.Max(0f, 0.65f * (1f - (s - BodyLength) / 1.2f));
            return WidthAt(s) * 0.5f;
        }
        static float Pectoral(float s) { return 1.95f * S(4.0f, 7.7f, s) * (float)Math.Pow(S(11.4f, 7.7f, s), 1.5); }
        static float Pelvic(float s) { return 0.95f * S(13.4f, 14.9f, s) * (float)Math.Pow(S(16.8f, 14.9f, s), 1.3); }
        static float Caudal(float s) { return 1.55f * S(22.6f, 25.6f, s) * (float)Math.Pow(S(Total - 0.05f, 25.4f, s), 0.7); }

        static LeviathanArt.Layer PaintBody()
        {
            const int W = 448, H = 1024;
            var L = new LeviathanArt.Layer(W, H, 0f, Total, delegate(float s) { return MeshWidth * 0.5f; });
            var petrol = new LeviathanArt.V3(0.045f, 0.13f, 0.155f);
            var copper = new LeviathanArt.V3(0.17f, 0.47f, 0.43f);
            var pale = new LeviathanArt.V3(0.42f, 0.66f, 0.58f);
            var rust = new LeviathanArt.V3(0.74f, 0.33f, 0.09f);
            var rustDark = new LeviathanArt.V3(0.40f, 0.14f, 0.05f);
            var bone = new LeviathanArt.V3(0.80f, 0.76f, 0.62f);
            for (int j = 0; j < H; j++)
            {
                float s = L.rowS[j];
                float hull = HullHalf(s), fin = Pectoral(s) + Pelvic(s) + Caudal(s), outer = hull + fin;
                for (int px = 0; px < W; px++)
                {
                    float x = L.X(px, j), ax = Math.Abs(x);
                    float d = outer - ax;
                    if (d <= -0.05f) continue;
                    int i = j * W + px;
                    float a = S(-0.05f, 0.04f, d);
                    float n = LeviathanArt.Fbm(x * 0.9f + 3f, s * 0.9f), n2 = LeviathanArt.Fbm(x * 3.3f + 9f, s * 3.3f);
                    LeviathanArt.V3 c; float h, sp;
                    if (ax <= hull)
                    {
                        float r = C01(ax / Math.Max(0.05f, hull));           // 0 on the spine .. 1 at the edge of the hull
                        h = 0.5f * (float)Math.Sqrt(Math.Max(0f, 1f - r * r)) * Math.Min(1f, hull / 2.2f) + 0.06f;
                        c = LeviathanArt.V3.Mix(petrol, copper, S(0.04f, 0.78f, r) * (0.7f + 0.6f * n));
                        c = LeviathanArt.V3.Mix(c, pale, S(0.7f, 1f, r) * 0.5f);
                        // the bands: across the back, swept toward the tail at the flanks, broken by noise; spots outside them
                        float wave = LeviathanArt.Sin((s + r * r * 1.9f + (n - 0.5f) * 1.5f) * 2.3f);
                        float band = S(0.3f, 0.7f, wave) * S(0.97f, 0.5f, r) * S(1.4f, 3.4f, s) * S(Total, BodyLength - 2.5f, s);
                        float f1, f2; LeviathanArt.Cell(x * 1.6f + 20f, s * 1.6f, out f1, out f2);
                        float spot = S(0.3f, 0.16f, f1) * S(0.45f, 0.8f, r) * S(3f, 5f, s) * (1f - band);
                        c = LeviathanArt.V3.Mix(c, LeviathanArt.V3.Mix(rustDark, rust, 0.55f + 0.6f * (n2 - 0.4f)), Math.Max(band * 0.9f, spot * 0.8f));
                        h += (n2 - 0.5f) * 0.03f;
                        sp = 0.55f;
                    }
                    else
                    {
                        float t = C01((ax - hull) / Math.Max(0.05f, fin));    // 0 at the root .. 1 at the tip
                        h = 0.05f + 0.09f * (1f - t);
                        float ray = 0.5f + 0.5f * LeviathanArt.Sin((s * 2.1f - t * 3.2f) * 5.5f);
                        c = LeviathanArt.V3.Mix(copper * 0.62f, petrol, 0.35f + 0.3f * n);
                        c = LeviathanArt.V3.Mix(c, rust * 0.8f, S(0.45f, 0.75f, n2) * 0.5f);
                        c = c * (0.86f + 0.2f * ray);
                        c = LeviathanArt.V3.Mix(c, bone, S(0.78f, 1f, t) * 0.7f + S(0.14f, 0f, d) * 0.35f);
                        h += ray * 0.012f;
                        sp = 0.3f;
                    }
                    L.Set(i, c); L.A[i] = a; L.Hh[i] = h; L.Sp[i] = sp;
                }
            }

            // what the rock has done to it: long scratches down the head and the fore back
            var rnd = new Random(77031);
            for (int k = 0; k < 46; k++)
            {
                float s0 = 0.3f + (float)rnd.NextDouble() * 9f, len = 1.2f + (float)rnd.NextDouble() * 3.4f;
                float half = HullHalf(s0) * 0.86f, x0 = ((float)rnd.NextDouble() * 2f - 1f) * half;
                float drift = ((float)rnd.NextDouble() - 0.5f) * 0.5f;
                LeviathanArt.Scratch(L, new[] { x0, s0, x0 + drift * 0.5f, s0 + len * 0.5f, x0 + drift, s0 + len }, 0.035f + (float)rnd.NextDouble() * 0.04f, 0.45f + (float)rnd.NextDouble() * 0.4f);
            }
            // chips of stone still in its hide
            for (int k = 0; k < 26; k++)
            {
                float s0 = 0.8f + (float)rnd.NextDouble() * 12f, half = HullHalf(s0) * 0.8f, x0 = ((float)rnd.NextDouble() * 2f - 1f) * half;
                LeviathanArt.Bump(L, x0, s0, 0.06f + (float)rnd.NextDouble() * 0.07f, 0.07f, new LeviathanArt.V3(0.46f, 0.45f, 0.42f), 0.9f);
            }

            // the dorsal fins: two blades standing on the spine, seen edge on from above
            Dorsal(L, 10.0f, 12.7f, 0.46f, bone, petrol);
            Dorsal(L, 16.3f, 18.1f, 0.34f, bone, petrol);

            // gill slits, five to a side
            for (int side = -1; side <= 1; side += 2)
                for (int g = 0; g < 5; g++)
                {
                    float s0 = 4.5f + g * 0.34f, hx = HullHalf(s0);
                    L.Seg(side * (hx - 0.95f), s0, 0.05f, side * (hx - 0.32f), s0 + 0.22f, 0.04f, 0f, 1f);
                    L.End(delegate(int i, float dn, float t) { float k = 1f - dn; L.Mix(i, new LeviathanArt.V3(0.02f, 0.03f, 0.04f), k * 0.9f); L.Hh[i] -= 0.05f * k; });
                }

            // eyes and the holes behind them
            for (int side = -1; side <= 1; side += 2)
            {
                float ex = side * EyeX;
                L.Disk(ex, EyeS, 0.36f, delegate(int i, float dn, float t)
                {
                    float ring = LeviathanArt.Bell(dn - 0.78f, 0.16f), pupil = S(0.62f, 0.5f, dn);
                    L.Mix(i, new LeviathanArt.V3(0.95f, 0.62f, 0.12f), ring);
                    L.Mix(i, new LeviathanArt.V3(0.01f, 0.01f, 0.015f), pupil);
                    L.Hh[i] += 0.1f * (1f - dn * dn);
                    L.Sp[i] = 1f;
                    L.Em[i] = Math.Max(L.Em[i], ring * 0.85f);
                });
                L.Disk(side * 1.5f, EyeS + 0.85f, 0.17f, delegate(int i, float dn, float t) { float k = 1f - dn * dn; L.Mix(i, new LeviathanArt.V3(0.01f, 0.02f, 0.03f), k); L.Hh[i] -= 0.08f * k; });
            }

            // the pores it feels the rock with: rows down the head, and one along each side of the body
            for (int side = -1; side <= 1; side += 2)
            {
                for (int k = 0; k < 9; k++)
                {
                    float t = k / 8f, s0 = 0.35f + t * 1.9f;
                    Pore(L, side * (0.35f + t * 1.05f), s0, 0.062f, 0.85f);
                    if (k % 2 == 0) Pore(L, side * (0.12f + t * 0.5f), s0 + 0.25f, 0.05f, 0.6f);
                }
                for (float s0 = 4.2f; s0 < 21.5f; s0 += 0.82f)
                    Pore(L, side * HullHalf(s0) * 0.5f, s0, 0.07f, 0.8f);
            }
            return L;
        }

        static void Dorsal(LeviathanArt.Layer L, float s0, float s1, float r, LeviathanArt.V3 bone, LeviathanArt.V3 dark)
        {
            L.Seg(0f, s0, r, 0f, s1, 0.04f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.6f, dn);
                L.Mix(i, LeviathanArt.V3.Mix(dark * 1.5f, bone, S(0.55f, 1f, t) * 0.8f), k * 0.9f);
                L.Hh[i] += 0.42f * (1f - dn * dn) * (1f - 0.7f * t);
                L.Sp[i] = 0.7f;
            });
        }

        static void Pore(LeviathanArt.Layer L, float x, float s, float r, float glow)
        {
            L.Disk(x, s, r * 2.1f, delegate(int i, float dn, float t)
            {
                float core = S(0.55f, 0.2f, dn);
                L.Mix(i, new LeviathanArt.V3(1f, 0.72f, 0.2f), core);
                L.Mix(i, new LeviathanArt.V3(0.02f, 0.05f, 0.06f), LeviathanArt.Bell(dn - 0.7f, 0.2f) * 0.5f);
                L.Em[i] = Math.Max(L.Em[i], core * glow);
            });
        }

        static LeviathanArt.Layer PaintSaw()
        {
            const int W = 176, H = 448;
            var L = new LeviathanArt.Layer(W, H, SawFrom, SawTo - SawFrom, delegate(float s) { return SawMesh * 0.5f; });
            var bone = new LeviathanArt.V3(0.82f, 0.77f, 0.63f);
            var boneDark = new LeviathanArt.V3(0.50f, 0.44f, 0.33f);
            var rust = new LeviathanArt.V3(0.62f, 0.25f, 0.08f);
            for (int j = 0; j < H; j++)
            {
                float s = L.rowS[j], half = BladeHalf(s);
                if (half <= 0f) continue;
                for (int px = 0; px < W; px++)
                {
                    float x = L.X(px, j), ax = Math.Abs(x), d = half - ax;
                    if (d <= -0.04f) continue;
                    int i = j * W + px;
                    float r = C01(ax / half);
                    float grain = LeviathanArt.Fbm(x * 7f, s * 0.8f), stain = LeviathanArt.Fbm(x * 2.2f + 5f, s * 1.3f + 2f);
                    LeviathanArt.V3 c = LeviathanArt.V3.Mix(boneDark, bone, 0.45f + 0.7f * grain);
                    c = LeviathanArt.V3.Mix(c, rust, S(0.5f, 0.78f, stain) * (0.25f + 0.6f * S(0.4f, 1f, r)) + S(-SawLen + 2.2f, -SawLen, s) * 0.45f);
                    // the two canals that run down it, and the sockets its teeth sit in
                    float canal = LeviathanArt.Bell(ax - half * 0.36f, 0.035f);
                    c = LeviathanArt.V3.Mix(c, boneDark * 0.55f, canal * 0.7f);
                    float socket = S(0.8f, 1f, r) * (0.5f + 0.5f * LeviathanArt.Sin(s * 12.566f));
                    c = LeviathanArt.V3.Mix(c, boneDark * 0.4f, socket * 0.6f);
                    L.Set(i, c);
                    L.A[i] = S(-0.04f, 0.03f, d);
                    L.Hh[i] = 0.2f * (float)Math.Sqrt(Math.Max(0f, 1f - r * r)) + 0.05f * LeviathanArt.Bell(ax, 0.1f) - 0.03f * canal + 0.04f;
                    L.Sp[i] = 0.85f;
                }
            }
            // a feeler from each side, trailing back
            for (int side = -1; side <= 1; side += 2)
            {
                float sd = side;
                L.Curve(new[] { sd * 0.5f, -3.7f, sd * 1.15f, -3.2f, sd * 1.7f, -2.2f, sd * 1.95f, -1.0f }, delegate(float t) { return 0.085f - 0.05f * t; }, 8);
                L.End(delegate(int i, float dn, float t)
                {
                    float k = S(1f, 0.6f, dn);
                    L.Mix(i, new LeviathanArt.V3(0.2f, 0.46f, 0.42f) * (1f - 0.3f * dn), k);
                    L.Hh[i] = Math.Max(L.Hh[i], 0.07f * (1f - dn * dn));
                    L.Sp[i] = 0.5f;
                    if (k > L.A[i]) L.A[i] = k;
                });
            }
            return L;
        }

        // One cell of the saw's edge, to be repeated down it: a long tooth and a short one, pointing out (u = 0 is the
        // blade, u = 1 the points). The drawer slides it along, so the teeth run.
        static FeederTex PaintTeeth()
        {
            const int W = 64, H = 128;
            var o = new FeederTex { W = W, H = H, Px = new byte[W * H * 4] };
            float[] centre = { 0.25f, 0.75f }, len = { 0.94f, 0.56f }, baseHalf = { 0.2f, 0.15f };
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = (x + 0.5f) / W, v = (y + 0.5f) / H;
                    float a = 0f, tip = 0f, mid = 0f;
                    for (int k = 0; k < 2; k++)
                    {
                        float du = u / len[k];
                        if (du > 1f) continue;
                        float dv = Math.Abs(v - centre[k]), half = baseHalf[k] * (1f - du * 0.96f);
                        // a little hooked toward the way it runs
                        dv = Math.Abs(v - centre[k] - 0.07f * du * du);
                        float inside = S(half, half - 0.035f, dv);
                        if (inside > a) { a = inside; tip = du; mid = 1f - C01(dv / Math.Max(0.01f, half)); }
                    }
                    int q = (y * W + x) * 4;
                    float shade = 0.62f + 0.38f * mid;
                    float r = LeviathanArt.Lerp(0.93f, 0.66f, S(0.55f, 1f, tip)) * shade, g = LeviathanArt.Lerp(0.89f, 0.3f, S(0.55f, 1f, tip)) * shade, b = LeviathanArt.Lerp(0.76f, 0.12f, S(0.55f, 1f, tip)) * shade;
                    float edge = 0.55f + 0.45f * S(0.2f, 0.9f, a);
                    o.Px[q] = (byte)(C01(r * edge) * 255f); o.Px[q + 1] = (byte)(C01(g * edge) * 255f); o.Px[q + 2] = (byte)(C01(b * edge) * 255f); o.Px[q + 3] = (byte)(C01(a) * 255f);
                }
            return o;
        }

        public static DrillerSkin Skin()
        {
            var skin = new DrillerSkin();
            LeviathanArt.Layer body = PaintBody();
            skin.body = body.Done(true, 0, -1, null);
            skin.glow = body.Glow(true);
            skin.saw = PaintSaw().Done(true, 0, -1, null);
            skin.teeth = PaintTeeth();
            return skin;
        }
    }
}
