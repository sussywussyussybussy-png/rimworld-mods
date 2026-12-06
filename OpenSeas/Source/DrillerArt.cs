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
// It is OLD, and it shows. The copper has gone dull and blotched, the hide is pitted, and whole patches of it are the
// pale skin that grows back over a wound, ridged round the edge. Long healed gashes cross its back. Barnacles crust
// its shoulders and the root of its tail, with coral started among them. Three harpoons are still in it, each with a
// rag of line, and the broken-off teeth of things that bit it. Its fins are torn and notched, each side differently.
// One eye has gone cloudy. Dried silt sits in every fold. The saw is chipped along both edges, its tip snapped off at
// a slant, cracked and grown over where it once broke, and streaked with rust from every socket. Its teeth are no two
// alike: long ones, short ones, a stump, a gap where one is gone, and one that grew back white and crooked.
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
        public const float TeethPeriod = 4f;                      // cells of blade one strip of the teeth texture covers
        public const int CloudyEye = -1;                          // the side of the eye that has gone cloudy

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

        // What is left of a fin's edge at s on one side: 1 whole .. 0 torn to the root. Each side has its own tears.
        static readonly float[] tearL = { 6.3f, 0.26f, 0.7f, 8.9f, 0.34f, 0.5f, 9.9f, 0.14f, 0.85f, 15.2f, 0.2f, 0.7f, 24.7f, 0.28f, 0.55f, 26.2f, 0.2f, 0.8f };
        static readonly float[] tearR = { 5.4f, 0.18f, 0.55f, 7.6f, 0.5f, 0.82f, 10.3f, 0.2f, 0.6f, 14.6f, 0.24f, 0.5f, 15.9f, 0.12f, 0.8f, 25.6f, 0.34f, 0.75f };
        static float Tear(float s, bool left)
        {
            float[] t = left ? tearL : tearR;
            float keep = 1f;
            for (int k = 0; k < t.Length; k += 3)
            {
                float d = Math.Abs(s - t[k]) / t[k + 1];
                if (d < 1f) keep = Math.Min(keep, 1f - t[k + 2] * (float)Math.Pow(1f - d, 0.7));
            }
            return keep * (0.9f + 0.1f * LeviathanArt.VN(s * 5.3f + (left ? 0f : 31f), 4f));
        }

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
            var worn = new LeviathanArt.V3(0.27f, 0.34f, 0.31f);
            var silt = new LeviathanArt.V3(0.60f, 0.54f, 0.42f);
            for (int j = 0; j < H; j++)
            {
                float s = L.rowS[j];
                float hull = HullHalf(s), finWhole = Pectoral(s) + Pelvic(s) + Caudal(s);
                float finL = finWhole * Tear(s, true), finR = finWhole * Tear(s, false);
                for (int px = 0; px < W; px++)
                {
                    float x = L.X(px, j), ax = Math.Abs(x);
                    float fin = x < 0f ? finL : finR, outer = hull + fin;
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
                        // age: the copper gone dull in blotches, the hide pitted, silt dried in the folds at its edges
                        float wear = LeviathanArt.Fbm(x * 0.5f + 40f, s * 0.5f + 11f);
                        float dull = S(0.42f, 0.74f, wear);
                        c = LeviathanArt.V3.Mix(c, worn * (0.75f + 0.5f * n2), 0.22f + dull * 0.55f);
                        sp -= 0.3f * dull;
                        float p1, p2; LeviathanArt.Cell(x * 5.2f + 3f, s * 5.2f, out p1, out p2);
                        float pit = S(0.17f, 0.05f, p1) * S(0.5f, 0.68f, LeviathanArt.Fbm(x * 0.8f + 7f, s * 0.8f));
                        c = c * (1f - 0.3f * pit);
                        h -= 0.04f * pit;
                        float fold = S(0.84f, 0.99f, r) * S(0.3f, 0.6f, LeviathanArt.Fbm(x * 2.1f + 60f, s * 0.7f));
                        fold = Math.Max(fold, S(0.5f, 0.75f, LeviathanArt.Fbm(x * 1.7f + 80f, s * 1.7f + 5f)) * S(0.5f, 0.9f, r) * 0.6f);
                        c = LeviathanArt.V3.Mix(c, silt * (0.8f + 0.4f * n2), fold * 0.7f);
                        sp -= 0.3f * fold;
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
                        // frayed: the web worn thin and pale between the rays near the edge, silt at the root
                        float thin = S(0.5f, 0.95f, t) * S(0.55f, 0.3f, ray) * S(0.35f, 0.6f, n);
                        c = LeviathanArt.V3.Mix(c, worn * 1.2f, thin * 0.6f);
                        a *= 1f - 0.45f * thin;
                        c = LeviathanArt.V3.Mix(c, silt, S(0.22f, 0f, t) * S(0.35f, 0.6f, n2) * 0.7f);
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

            // patches of the pale skin that grows back, each ridged along one side
            float[] patch = { -1.5f, 6.1f, 0.95f, 1.9f, 9.4f, 0.8f, -0.9f, 13.6f, 0.7f, 1.1f, 17.3f, 0.6f, 0.3f, 3.6f, 0.55f, -2.2f, 10.8f, 0.6f };
            for (int k = 0; k < patch.Length; k += 3)
            {
                float px0 = patch[k], ps0 = patch[k + 1], pr = patch[k + 2];
                L.Disk(px0, ps0, pr, delegate(int i, float dn, float t)
                {
                    if (L.A[i] <= 0f) return;
                    float xx = L.X(i % W, i / W), ss = L.rowS[i / W];
                    float edge = dn + (LeviathanArt.Fbm(xx * 2.6f + 13f, ss * 2.6f) - 0.5f) * 0.7f;
                    float kk = S(0.95f, 0.7f, edge);
                    L.Mix(i, new LeviathanArt.V3(0.47f, 0.55f, 0.50f) * (0.85f + 0.3f * LeviathanArt.Fbm(xx * 6f, ss * 6f)), kk * 0.85f);
                    L.Hh[i] += 0.02f * kk;
                    L.Sp[i] = LeviathanArt.Lerp(L.Sp[i], 0.2f, kk);
                    if (kk > 0.5f) L.Em[i] = 0f;                    // no pores grow back in it
                });
                Scar(L, new[] { px0 - pr * 0.75f, ps0 - pr * 0.35f, px0 - pr * 0.2f, ps0 - pr * 0.8f, px0 + pr * 0.6f, ps0 - pr * 0.6f }, 0.075f, 0f);
            }
            // healed gashes: across the back, down a flank, over the head
            Scar(L, new[] { -2.4f, 7.6f, -0.9f, 8.3f, 0.7f, 8.2f, 2.1f, 9.3f }, 0.13f, 0f);
            Scar(L, new[] { 1.4f, 11.6f, 1.9f, 13.1f, 1.5f, 14.9f }, 0.11f, 0f);
            Scar(L, new[] { -1.9f, 15.2f, -1.2f, 16.4f, -1.25f, 18.0f }, 0.1f, 0f);
            Scar(L, new[] { -0.5f, 0.9f, 0.2f, 1.7f, 0.9f, 2.1f }, 0.085f, 0f);
            Scar(L, new[] { 0.4f, 19.6f, -0.2f, 20.8f, 0.3f, 22.2f }, 0.08f, 0f);
            // three parallel rakes of a claw down one shoulder
            for (int k = 0; k < 3; k++)
                Scar(L, new[] { 2.0f + k * 0.3f, 4.9f + k * 0.12f, 2.5f + k * 0.3f, 6.0f + k * 0.1f, 2.6f + k * 0.28f, 7.1f }, 0.055f, 0f);

            // barnacles on its shoulders, along one flank and round the root of its tail, coral started among them
            Crust(L, rnd, -2.6f, 4.0f, 0.55f, 16);
            Crust(L, rnd, 2.4f, 3.5f, 0.45f, 11);
            Crust(L, rnd, 3.0f, 8.6f, 0.4f, 9);
            Crust(L, rnd, -2.7f, 12.3f, 0.5f, 13);
            Crust(L, rnd, 1.0f, 20.4f, 0.4f, 12);
            Crust(L, rnd, -0.7f, 22.3f, 0.3f, 9);
            Crust(L, rnd, -5.0f, 8.4f, 0.35f, 6);         // out on a fin
            Crust(L, rnd, 0.9f, 1.2f, 0.25f, 6);          // on its brow
            Coral(L, rnd, -2.9f, 4.5f, 0.42f, new LeviathanArt.V3(0.80f, 0.50f, 0.46f));
            Coral(L, rnd, -2.4f, 12.9f, 0.36f, new LeviathanArt.V3(0.82f, 0.70f, 0.52f));
            Coral(L, rnd, 1.3f, 20.9f, 0.3f, new LeviathanArt.V3(0.80f, 0.50f, 0.46f));
            Coral(L, rnd, 2.7f, 8.2f, 0.26f, new LeviathanArt.V3(0.70f, 0.56f, 0.74f));

            // the teeth of things that bit it, broken off in its back
            LeviathanArt.Tooth(L, -0.8f, 9.6f, 0.5f, 1f, 0.42f, 0.085f);
            LeviathanArt.Tooth(L, 1.5f, 15.6f, -0.3f, 1f, 0.36f, 0.075f);
            LeviathanArt.Tooth(L, -1.7f, 5.2f, 0.7f, 0.7f, 0.33f, 0.07f);
            LeviathanArt.Tooth(L, 0.6f, 12.9f, 1f, 0.3f, 0.3f, 0.07f);
            LeviathanArt.Tooth(L, -0.4f, 18.9f, -0.6f, 1f, 0.3f, 0.06f);

            // three harpoons still in it, each trailing a rag of line
            Harpoon(L, 1.2f, 6.6f, 0.85f, 0.55f, 1.5f, rnd);
            Harpoon(L, -1.9f, 11.4f, -0.9f, 0.45f, 1.25f, rnd);
            Harpoon(L, 0.5f, 16.9f, 0.6f, 0.8f, 1.1f, rnd);

            // the dorsal fins: two blades standing on the spine, seen edge on from above. The second has lost its tip.
            Dorsal(L, 10.0f, 12.7f, 0.46f, bone, petrol);
            Dorsal(L, 16.3f, 17.6f, 0.34f, bone, petrol);
            L.Disk(0f, 11.3f, 0.2f, delegate(int i, float dn, float t) { float k = S(1f, 0.5f, dn); L.Hh[i] -= 0.2f * k; L.Mix(i, petrol, k * 0.6f); });        // a bite out of the first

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
                    if (side == CloudyEye)
                    {
                        // gone to milk, the ring round it faded
                        float xx = L.X(i % W, i / W), ss = L.rowS[i / W];
                        L.Mix(i, new LeviathanArt.V3(0.55f, 0.46f, 0.30f), ring);
                        L.Mix(i, new LeviathanArt.V3(0.60f, 0.68f, 0.70f) * (0.8f + 0.4f * LeviathanArt.Fbm(xx * 9f, ss * 9f)), pupil);
                        L.Hh[i] += 0.1f * (1f - dn * dn);
                        L.Sp[i] = 0.5f;
                        L.Em[i] = Math.Max(L.Em[i], ring * 0.2f);
                        return;
                    }
                    L.Mix(i, new LeviathanArt.V3(0.95f, 0.62f, 0.12f), ring);
                    L.Mix(i, new LeviathanArt.V3(0.01f, 0.01f, 0.015f), pupil);
                    L.Hh[i] += 0.1f * (1f - dn * dn);
                    L.Sp[i] = 1f;
                    L.Em[i] = Math.Max(L.Em[i], ring * 0.85f);
                });
                // what took the eye: a scar down through it
                if (side == CloudyEye) Scar(L, new[] { ex - 0.5f, EyeS - 0.75f, ex + 0.05f, EyeS - 0.1f, ex + 0.25f, EyeS + 0.8f }, 0.07f, 0f);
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
                {
                    double live = rnd.NextDouble();                 // some have gone out, some are going
                    if (live < 0.2) continue;
                    Pore(L, side * HullHalf(s0) * 0.5f, s0, 0.07f, live < 0.45 ? 0.35f : 0.8f);
                }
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

        // A healed wound on this hide: a raised puckered ridge, paler than the skin but as dull.
        static void Scar(LeviathanArt.Layer L, float[] pts, float width, float unused)
        {
            var ridge = new LeviathanArt.V3(0.50f, 0.53f, 0.47f);
            float len = 0f;
            for (int k = 2; k < pts.Length; k += 2) len += (float)Math.Sqrt(LeviathanArt.Sq(pts[k] - pts[k - 2]) + LeviathanArt.Sq(pts[k + 1] - pts[k - 1]));
            L.Curve(pts, delegate(float t) { return width * (0.25f + 0.75f * (float)Math.Pow(Math.Sin(Math.PI * t), 0.6)); }, 8);
            L.End(delegate(int i, float dn, float t)
            {
                if (L.A[i] <= 0f) return;
                float k = S(1f, 0.6f, dn);
                float pucker = 0.5f + 0.5f * LeviathanArt.Sin(t * len * 19f + dn * 2f);
                L.Mix(i, ridge * (0.78f + 0.3f * pucker), k * 0.8f);
                L.Mix(i, new LeviathanArt.V3(0.16f, 0.2f, 0.2f), S(0.3f, 0.05f, dn) * 0.55f);        // the seam down it
                L.Hh[i] += 0.05f * (1f - dn * dn) * (0.7f + 0.3f * pucker);
                L.Sp[i] = 0.3f;
                L.Em[i] = 0f;
            });
        }

        // Old barnacles, big ones, crowded, with small ones round them.
        static void Crust(LeviathanArt.Layer L, Random rnd, float x, float s, float spread, int n)
        {
            for (int k = 0; k < n; k++)
            {
                double a = rnd.NextDouble() * Math.PI * 2, d = Math.Sqrt(rnd.NextDouble()) * spread;
                LeviathanArt.Barnacle(L, x + (float)(Math.Cos(a) * d), s + (float)(Math.Sin(a) * d * 1.2), 0.09f + (float)rnd.NextDouble() * 0.13f);
            }
            LeviathanArt.Cluster(L, rnd, x, s, spread * 1.25f, n);
        }

        // A small growth of coral: stubby branches from one foot.
        static void Coral(LeviathanArt.Layer L, Random rnd, float x, float s, float size, LeviathanArt.V3 col)
        {
            int n = 6 + rnd.Next(4);
            for (int k = 0; k < n; k++)
            {
                double ang = rnd.NextDouble() * Math.PI * 2;
                float len = size * (0.5f + 0.5f * (float)rnd.NextDouble());
                float ex = x + (float)Math.Cos(ang) * len, es = s + (float)Math.Sin(ang) * len;
                L.Seg(x, s, size * 0.2f, ex, es, size * 0.13f, 0f, 1f);
                if (rnd.NextDouble() < 0.6)
                {
                    double a2 = ang + (rnd.NextDouble() - 0.5) * 1.6;
                    L.Seg(ex, es, size * 0.13f, ex + (float)Math.Cos(a2) * len * 0.5f, es + (float)Math.Sin(a2) * len * 0.5f, size * 0.1f, 1f, 1.4f);
                }
            }
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.7f, dn);
                L.Mix(i, col * (0.7f + 0.25f * t + 0.2f * (1f - dn)), k);
                L.Hh[i] += 0.09f * (1f - dn * dn) * k;
                L.Sp[i] = 0.25f;
                if (k > L.A[i]) L.A[i] = k;
            });
        }

        // An old harpoon: the iron shaft standing out of a puckered hole, rusted through, a rag of line trailing aft.
        static void Harpoon(LeviathanArt.Layer L, float x, float s, float dx, float ds, float len, Random rnd)
        {
            float m = (float)Math.Sqrt(dx * dx + ds * ds); dx /= m; ds /= m;
            var iron = new LeviathanArt.V3(0.46f, 0.45f, 0.44f);
            var rust = new LeviathanArt.V3(0.55f, 0.24f, 0.08f);
            var rope = new LeviathanArt.V3(0.62f, 0.55f, 0.40f);
            // the hole it made, healed round the iron
            L.Disk(x, s, 0.34f, delegate(int i, float dn, float t)
            {
                float ring = LeviathanArt.Bell(dn - 0.65f, 0.25f);
                L.Mix(i, new LeviathanArt.V3(0.62f, 0.50f, 0.46f), ring * 0.9f);
                L.Mix(i, new LeviathanArt.V3(0.05f, 0.03f, 0.03f), S(0.45f, 0.15f, dn));
                L.Hh[i] += 0.06f * ring - 0.05f * S(0.4f, 0f, dn);
            });
            // a stain of rust run down the hide from it
            L.Seg(x, s, 0.16f, x - dx * 0.1f, s + 1.5f, 0.05f, 0f, 1f);
            L.End(delegate(int i, float dn, float t) { if (L.A[i] > 0f) L.Mix(i, rust, (1f - dn) * (1f - t) * 0.55f); });
            // the line: frayed, lying back along the body
            float lx = x + dx * len * 0.82f, ls = s + ds * len * 0.82f;
            float wob = ((float)rnd.NextDouble() - 0.5f) * 0.8f;
            L.Curve(new[] { lx, ls, lx + wob * 0.6f, ls + 0.7f, lx - wob * 0.4f, ls + 1.5f, lx + wob * 0.3f, ls + 2.2f }, delegate(float t) { return 0.065f * (1f - 0.4f * t); }, 8);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.5f, dn) * (0.55f + 0.45f * LeviathanArt.Sin(t * 60f)) * S(1f, 0.85f, t);
                L.Mix(i, rope * (0.8f + 0.3f * LeviathanArt.Sin(t * 90f)), k);
                L.Hh[i] += 0.03f * k;
                if (k * 0.9f > L.A[i]) L.A[i] = k * 0.9f;
            });
            // the shaft
            L.Seg(x, s, 0.1f, x + dx * len, s + ds * len, 0.085f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.6f, dn);
                float xx = L.X(i % L.W, i / L.W), ss = L.rowS[i / L.W];
                L.Mix(i, LeviathanArt.V3.Mix(iron, rust, S(0.35f, 0.65f, LeviathanArt.Fbm(xx * 9f, ss * 9f))) * (1.15f - 0.4f * dn), k);
                L.Hh[i] = Math.Max(L.Hh[i], (0.2f + 0.35f * t) * (1f - dn * dn) * k);
                L.Sp[i] = 0.6f;
                if (k > L.A[i]) L.A[i] = k;
            });
            // the ring at its end
            L.Disk(x + dx * len, s + ds * len, 0.19f, delegate(int i, float dn, float t)
            {
                float k = LeviathanArt.Bell(dn - 0.7f, 0.25f);
                L.Mix(i, iron * 1.2f, k);
                L.Hh[i] = Math.Max(L.Hh[i], 0.5f * k);
                if (k > L.A[i]) L.A[i] = k;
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
            var rustDark = new LeviathanArt.V3(0.36f, 0.14f, 0.06f);
            for (int j = 0; j < H; j++)
            {
                float s = L.rowS[j], half = BladeHalf(s);
                if (half <= 0f) continue;
                for (int px = 0; px < W; px++)
                {
                    float x = L.X(px, j), ax = Math.Abs(x);
                    // chipped all down both edges, each differently, and the tip snapped off at a slant
                    float chip = 0.09f * S(0.5f, 0.78f, LeviathanArt.VN(s * 3.3f + (x < 0f ? 0f : 23f), 2f)) + 0.05f * S(0.6f, 0.75f, LeviathanArt.VN(s * 9f + (x < 0f ? 7f : 41f), 5f));
                    float d = half - chip - ax;
                    float snap = (s + SawLen) - 0.2f - (x + 0.5f) * 0.55f - 0.06f * LeviathanArt.VN(x * 14f, 3f);
                    if (snap < d) d = snap;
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
                    // rust run inward from every socket, worse in streaks; the bone gone grey and pitted with age
                    float streak = S(0.42f, 0.7f, LeviathanArt.Fbm(x * 1.4f + 30f, s * 6.5f)) * S(0.25f, 0.95f, r);
                    c = LeviathanArt.V3.Mix(c, rustDark, streak * 0.6f);
                    c = LeviathanArt.V3.Mix(c, new LeviathanArt.V3(0.45f, 0.44f, 0.38f), S(0.45f, 0.75f, LeviathanArt.Fbm(x * 1.1f + 70f, s * 0.9f)) * 0.5f);
                    float q1, q2; LeviathanArt.Cell(x * 8f, s * 8f, out q1, out q2);
                    float pit = S(0.16f, 0.04f, q1) * S(0.45f, 0.65f, grain);
                    c = c * (1f - 0.45f * pit);
                    // where it broke once and grew together: a knobbled collar of new bone across it
                    float mend = LeviathanArt.Bell(s + 3.05f + 0.16f * LeviathanArt.Sin(x * 7f), 0.13f);
                    float knob = 0.6f + 0.4f * LeviathanArt.Sin(x * 31f + s * 9f);
                    c = LeviathanArt.V3.Mix(c, new LeviathanArt.V3(0.90f, 0.87f, 0.76f) * (0.8f + 0.25f * knob), mend * 0.85f);
                    L.Set(i, c);
                    L.A[i] = S(-0.04f, 0.03f, d);
                    L.Hh[i] = 0.2f * (float)Math.Sqrt(Math.Max(0f, 1f - r * r)) + 0.05f * LeviathanArt.Bell(ax, 0.1f) - 0.03f * canal + 0.04f - 0.03f * pit + 0.07f * mend * knob;
                    L.Sp[i] = 0.85f - 0.4f * streak;
                }
            }
            // cracks, dark down the middle, grown over pale at the sides
            float[][] cracks = {
                new[] { -0.3f, -6.2f, -0.12f, -5.5f, -0.2f, -4.9f, 0.05f, -4.3f },
                new[] { 0.5f, -2.5f, 0.2f, -2.0f, 0.3f, -1.4f },
                new[] { -0.7f, -1.3f, -0.35f, -0.9f, -0.4f, -0.3f, -0.1f, 0.2f },
                new[] { 0.15f, -4.1f, 0.4f, -3.7f, 0.7f, -3.6f } };
            for (int k = 0; k < cracks.Length; k++)
            {
                L.Curve(cracks[k], delegate(float t) { return 0.07f * (0.3f + 0.7f * LeviathanArt.Sin((float)Math.PI * t)); }, 8);
                L.End(delegate(int i, float dn, float t)
                {
                    if (L.A[i] <= 0f) return;
                    L.Mix(i, new LeviathanArt.V3(0.88f, 0.84f, 0.72f), LeviathanArt.Bell(dn - 0.6f, 0.3f) * 0.7f);
                    float core = S(0.35f, 0.1f, dn);
                    L.Mix(i, new LeviathanArt.V3(0.12f, 0.08f, 0.05f), core);
                    L.Hh[i] += 0.03f * LeviathanArt.Bell(dn - 0.6f, 0.3f) - 0.06f * core;
                });
            }
            // stone still wedged in it, and barnacles where it joins the head
            var rnd = new Random(5519);
            for (int k = 0; k < 9; k++)
            {
                float s0 = -6.4f + (float)rnd.NextDouble() * 6f, x0 = ((float)rnd.NextDouble() * 2f - 1f) * BladeHalf(s0) * 0.75f;
                LeviathanArt.Bump(L, x0, s0, 0.05f + (float)rnd.NextDouble() * 0.05f, 0.08f, new LeviathanArt.V3(0.36f, 0.36f, 0.35f), 0.9f);
            }
            LeviathanArt.Cluster(L, rnd, -0.55f, 0.2f, 0.25f, 7);
            LeviathanArt.Cluster(L, rnd, 0.6f, -0.5f, 0.2f, 5);
            // a feeler from each side, trailing back: one whole, one bitten short
            for (int side = -1; side <= 1; side += 2)
            {
                float sd = side;
                if (side > 0) L.Curve(new[] { sd * 0.5f, -3.7f, sd * 1.15f, -3.2f, sd * 1.7f, -2.2f, sd * 1.95f, -1.0f }, delegate(float t) { return 0.085f - 0.05f * t; }, 8);
                else L.Curve(new[] { sd * 0.5f, -3.7f, sd * 0.95f, -3.4f, sd * 1.3f, -2.9f }, delegate(float t) { return 0.085f - 0.02f * t; }, 8);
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

        // The saw's edge, to be repeated down it every TeethPeriod cells: eight places for a tooth, pointing out (u = 0
        // is the blade, u = 1 the points), and no two alike. The drawer slides it along, so the teeth run.
        //   long . short . GONE . long and rusted black . a stump . grown back white and crooked . short . chipped
        static FeederTex PaintTeeth()
        {
            const int W = 64, H = 512, Slots = 8;
            var o = new FeederTex { W = W, H = H, Px = new byte[W * H * 4] };
            float[] len = { 0.94f, 0.52f, 0f, 0.84f, 0.3f, 1f, 0.6f, 0.74f };
            float[] baseHalf = { 0.2f, 0.15f, 0f, 0.19f, 0.2f, 0.14f, 0.15f, 0.18f };
            float[] hook = { 0.07f, 0.05f, 0f, 0.1f, 0f, -0.3f, 0.08f, 0.04f };
            float[] off = { 0f, 0.06f, 0f, -0.05f, 0.03f, 0.08f, -0.06f, 0f };       // not evenly set either
            int[] kind = { 0, 0, 0, 1, 2, 3, 0, 4 };                                  // 1 rusted, 2 stump, 3 regrown, 4 chipped
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = (x + 0.5f) / W, v = (y + 0.5f) / H * (Slots / 2f);       // v in the old cell's units: two teeth to one
                    float a = 0f, tip = 0f, mid = 0f; int kd = 0;
                    for (int k = 0; k < Slots; k++)
                    {
                        if (len[k] <= 0f) continue;
                        float du = u / len[k];
                        if (du > 1f) continue;
                        float centre = 0.25f + k * 0.5f + off[k];
                        float taper = kind[k] == 2 ? 0.35f : 0.96f;
                        float half = baseHalf[k] * (1f - du * taper);
                        float dv = Math.Abs(v - centre - hook[k] * du * du);
                        float inside = S(half, half - 0.035f, dv);
                        if (kind[k] == 2) inside *= S(1f, 0.82f + 0.12f * LeviathanArt.VN(v * 40f, 1f), du);          // broken off ragged
                        if (kind[k] == 4) inside *= S(0.02f, 0.1f, Math.Abs(du - 0.62f) + (v - centre) * 0.9f + 0.1f); // a bite out of one side
                        if (inside > a) { a = inside; tip = du; mid = 1f - C01(dv / Math.Max(0.01f, half)); kd = kind[k]; }
                    }
                    int q = (y * W + x) * 4;
                    float shade = 0.62f + 0.38f * mid;
                    float st = S(0.55f, 1f, tip);
                    float r = LeviathanArt.Lerp(0.86f, 0.6f, st), g = LeviathanArt.Lerp(0.8f, 0.28f, st), b = LeviathanArt.Lerp(0.64f, 0.11f, st);
                    float grime = LeviathanArt.Fbm(u * 5f, v * 9f);
                    if (kd == 1) { r = LeviathanArt.Lerp(0.34f, 0.5f, grime); g = LeviathanArt.Lerp(0.16f, 0.22f, grime); b = 0.08f; }
                    else if (kd == 3) { r = 0.97f; g = 0.96f; b = 0.9f; }
                    else if (kd == 2) { r = LeviathanArt.Lerp(r, 0.4f, S(0.5f, 1f, tip)); g = LeviathanArt.Lerp(g, 0.34f, S(0.5f, 1f, tip)); b = LeviathanArt.Lerp(b, 0.26f, S(0.5f, 1f, tip)); }
                    if (kd != 3) { float gk = S(0.5f, 0.8f, grime) * 0.4f + S(0.35f, 0f, tip) * 0.35f; r = LeviathanArt.Lerp(r, 0.4f, gk); g = LeviathanArt.Lerp(g, 0.24f, gk); b = LeviathanArt.Lerp(b, 0.12f, gk); }
                    r *= shade; g *= shade; b *= shade;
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
