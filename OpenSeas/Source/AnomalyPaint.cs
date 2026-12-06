// The aquatic anomalies' bodies, painted with the Devil Whale's toolkit (LeviathanArt: a height for every pixel, lit).
// Plain C#, so it runs on a background thread and compiles outside the game to look at the results.
//
// LONG BODIES (OpenSeas.Tides.LongBody draws them as a ribbon that trails behind the head along the path it took):
// each is one texture, the snout on the top row, u across a ribbon of one width (LongSpec.meshWidth) with the body
// painted inside it.
//  - the Gorge: a black gullet. A ringed sucker of hooked teeth for a head, a throat of wet black rings behind it,
//    a few small pale eyes along its back.
//  - the Hail: long, corpse-pale, eyeless, with a wide mouth of human teeth; its backbone shows through the skin.
//  - the Patient Guest: a narrow grey-green eel, banded, with slit eyes, two barbels and a ruff of pale gills.
//  - the Again (adult): a plated ambusher - lapping pale shells with a spine at each side, hooked mandibles, shreds
//    of its last hide still hanging off it, and the wound that killed the one before.
//  - Underfoot: flat and pale, a long thin tail, and two arms out ahead of it ending in very long fingers.
using System;
using System.Collections.Generic;
using Layer = OpenSeas.LeviathanArt.Layer;
using V3 = OpenSeas.LeviathanArt.V3;

namespace OpenSeas
{
    public class LongSpec
    {
        public float length;        // snout to tail tip, cells
        public float meshWidth;     // the ribbon it is drawn on
        public float hullWidth;     // the body itself at its widest (what can be hit)
        public float headAt;        // how far behind the snout the creature's own cell is
    }

    public static class AnomalyPaint
    {
        const int Ppc = 64;         // pixels per cell

        static readonly Dictionary<string, LongSpec> specs = new Dictionary<string, LongSpec>
        {
            { "Gorge", new LongSpec { length = 11f, meshWidth = 4f, hullWidth = 2.5f, headAt = 0.9f } },
            { "Hail", new LongSpec { length = 13f, meshWidth = 3f, hullWidth = 1.5f, headAt = 0.8f } },
            { "PatientGuest", new LongSpec { length = 9.5f, meshWidth = 2.75f, hullWidth = 0.95f, headAt = 1f } },
            { "Again", new LongSpec { length = 6f, meshWidth = 4f, hullWidth = 2.4f, headAt = 1.2f } },
            { "Underfoot", new LongSpec { length = 6.25f, meshWidth = 3.5f, hullWidth = 1.7f, headAt = 3.1f } },
        };
        public static LongSpec Spec(string skin) { LongSpec s; return skin != null && specs.TryGetValue(skin, out s) ? s : null; }
        public static IEnumerable<string> LongSkins { get { return specs.Keys; } }

        public static FeederTex Long(string skin)
        {
            Layer L;
            switch (skin)
            {
                case "Gorge": L = Gorge(); break;
                case "Hail": L = Hail(); break;
                case "PatientGuest": L = PatientGuest(); break;
                case "Again": L = Again(); break;
                case "Underfoot": L = Underfoot(); break;
                default: return null;
            }
            return L.Done(true, 0, -1, null);
        }

        // ------------------------------------------------------------------ helpers
        static float S(float a, float b, float x) { return LeviathanArt.S(a, b, x); }
        static float Clamp01(float x) { return x < 0f ? 0f : x > 1f ? 1f : x; }
        static float Lerp(float a, float b, float t) { return LeviathanArt.Lerp(a, b, t); }
        static float Sin(float x) { return (float)Math.Sin(x); }
        static float Cos(float x) { return (float)Math.Cos(x); }
        static float Sq(float x) { return x * x; }
        static float Bell(float x, float w) { return LeviathanArt.Bell(x, w); }
        static float Fbm(float x, float y) { return LeviathanArt.Fbm(x, y); }

        static float Interp(float[] xs, float[] ys, float x)
        {
            if (x <= xs[0]) return ys[0];
            for (int i = 1; i < xs.Length; i++)
                if (x <= xs[i]) { float t = (x - xs[i - 1]) / (xs[i] - xs[i - 1]); t = t * t * (3f - 2f * t); return ys[i - 1] + (ys[i] - ys[i - 1]) * t; }
            return ys[ys.Length - 1];
        }

        static Layer NewLayer(LongSpec sp)
        {
            float half = sp.meshWidth * 0.5f;
            return new Layer((int)Math.Round(sp.meshWidth * Ppc), (int)Math.Round(sp.length * Ppc), 0f, sp.length, delegate(float s) { return half; });
        }

        delegate float Half(float s);
        delegate void Skin(int i, float x, float s, float e, float d, ref V3 col, ref float h, ref float sp);

        // The body itself: round in section, dark along the back, paler down the flanks; `skin` adds what is its own.
        static void Hull(Layer L, Half half, V3 back, V3 flank, V3 edge, float round, float gloss, Skin skin)
        {
            for (int j = 0; j < L.H; j++)
            {
                float s = L.rowS[j], hw = half(s);
                for (int px = 0; px < L.W; px++)
                {
                    int i = j * L.W + px;
                    L.Set(i, flank);
                    if (hw < 0.015f) continue;
                    float x = L.X(px, j), ax = Math.Abs(x), d = hw - ax;
                    if (d < -0.04f) continue;
                    float e = Clamp01(ax / hw);
                    V3 col = V3.Mix(back, flank, S(0.25f, 0.85f, e));
                    col = V3.Mix(col, edge, S(0.82f, 1f, e) * 0.6f) * (0.86f + 0.28f * Fbm(x * 5f + 3f, s * 5f));
                    float h = round * hw * (float)Math.Sqrt(Math.Max(0f, 1f - e * e)), sp = gloss;
                    if (skin != null) skin(i, x, s, e, d, ref col, ref h, ref sp);
                    L.Set(i, col); L.Hh[i] = h; L.Sp[i] = sp; L.A[i] = S(0f, 0.055f, d);
                }
            }
        }

        static void Bead(Layer L, float x, float s, float r, V3 iris, bool slit)
        {
            L.Disk(x, s, r * 1.45f, delegate(int i, float dn, float t)
            {
                float e = dn * 1.45f;
                L.Hh[i] += 0.04f * Bell(e - 1.15f, 0.2f);
                L.Mix(i, new V3(0.02f, 0.02f, 0.03f), S(1.3f, 0.95f, e) * 0.95f);
                if (e < 1f) { L.Mix(i, iris * (1f - 0.35f * e), S(1f, 0.85f, e)); if (!slit) L.Mix(i, new V3(0.01f, 0.01f, 0.01f), S(0.45f, 0.3f, e)); L.Hh[i] += 0.05f * (1f - e * e); L.Sp[i] = 1f; }
            });
            if (slit)
            {
                L.Seg(x, s - r * 0.7f, r * 0.2f, x, s + r * 0.7f, r * 0.2f, 0f, 1f);
                L.End(delegate(int i, float dn, float t) { L.Mix(i, new V3(0.01f, 0.01f, 0.01f), S(1f, 0.5f, dn)); });
            }
        }

        // a hooked or straight spike of bone
        static void Spike(Layer L, float[] pts, float r, V3 root, V3 tip, float lift)
        {
            L.Curve(pts, delegate(float t) { return r * (1f - 0.9f * t) + 0.012f; }, 8);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.75f, dn);
                L.Mix(i, V3.Mix(root, tip, S(0f, 0.6f, t)) * (1f - 0.25f * dn), k);
                L.Hh[i] = Lerp(L.Hh[i], lift + 0.2f * (1f - dn * dn) * (1f - 0.5f * t), k);
                L.Sp[i] = 0.9f;
                if (k > L.A[i]) L.A[i] = k;
            });
        }

        // ------------------------------------------------------------------ the Gorge
        static readonly float[] GS = { 0f, 0.5f, 1f, 2.2f, 4.8f, 7.5f, 9.6f, 11f }, GW = { 0.5f, 1.05f, 1.18f, 0.9f, 1.25f, 0.92f, 0.45f, 0.06f };
        static float GorgeHalf(float s) { return Math.Min(Interp(GS, GW, s), (float)Math.Sqrt(Math.Max(0f, s) * 3f)); }

        static Layer Gorge()
        {
            var L = NewLayer(Spec("Gorge"));
            V3 black = new V3(0.042f, 0.046f, 0.062f), flank = new V3(0.105f, 0.105f, 0.135f), edge = new V3(0.2f, 0.12f, 0.18f), groove = new V3(0.2f, 0.035f, 0.06f);
            Hull(L, GorgeHalf, black, flank, edge, 0.42f, 0.85f, delegate(int i, float x, float s, float e, float d, ref V3 col, ref float h, ref float sp)
            {
                // a throat all the way down: wet rings, raw in the grooves
                float ring = Sin(s * 12.5f + e * e * 1.6f + (Fbm(x * 0.8f, s * 0.8f) - 0.5f) * 1.2f);
                float k = S(1.6f, 2.4f, s) * S(11f, 9.5f, s);
                h += 0.055f * ring * k;
                col = V3.Mix(col, groove, S(-0.55f, -1f, ring) * 0.55f * k);
                col = col * (1f + 0.3f * S(0.6f, 1f, ring) * k);
            });
            // the mouth: a ring of lips and gums round a hole, two rows of hooked teeth pointing in
            float mx = 0f, ms = 1.02f, rx = 0.98f, rs = 0.86f;
            for (int j = 0; j < L.H; j++)
            {
                float s = L.rowS[j];
                if (s > 2.1f) break;
                for (int px = 0; px < L.W; px++)
                {
                    float x = L.X(px, j), dn = (float)Math.Sqrt(Sq((x - mx) / rx) + Sq((s - ms) / rs));
                    if (dn > 1.06f) continue;
                    int i = j * L.W + px;
                    float k = S(1.06f, 1f, dn), depth = S(0.9f, 0.15f, dn), ring = (float)Math.Pow(Math.Abs(Sin(dn * 15f)), 4.0);
                    V3 col = V3.Mix(new V3(0.3f, 0.05f, 0.08f), new V3(0.01f, 0f, 0.005f), depth);
                    col = V3.Mix(col, new V3(0.42f, 0.09f, 0.12f), ring * 0.5f * (1f - depth));
                    col = V3.Mix(col, new V3(0.45f, 0.11f, 0.15f), S(0.68f, 0.84f, dn));
                    col = V3.Mix(col, new V3(0.07f, 0.07f, 0.09f), S(0.92f, 1.02f, dn));
                    L.Mix(i, col, k);
                    L.Hh[i] = Lerp(L.Hh[i], 0.12f - 0.5f * depth + 0.1f * S(0.7f, 0.95f, dn), k);
                    L.Sp[i] = 0.7f;
                    if (k > L.A[i]) L.A[i] = k;
                }
            }
            V3 ivory = new V3(0.86f, 0.82f, 0.68f), root = new V3(0.42f, 0.34f, 0.26f);
            for (int row = 0; row < 2; row++)
            {
                int n = row == 0 ? 15 : 10;
                float inset = row == 0 ? 0.84f : 0.58f, len = row == 0 ? 0.34f : 0.24f;
                for (int k = 0; k < n; k++)
                {
                    float a = (k + (row == 0 ? 0f : 0.5f)) / n * 6.2832f;
                    float x = mx + Cos(a) * rx * inset, s = ms + Sin(a) * rs * inset;
                    float ix = -Cos(a), isv = -Sin(a);
                    Spike(L, new[] { x, s, x + ix * len * 0.6f - isv * 0.07f, s + isv * len * 0.6f + ix * 0.07f, x + ix * len, s + isv * len }, 0.075f, root, ivory, 0.08f - 0.15f * row);
                }
            }
            // small pale eyes along its back
            for (int k = 0; k < 7; k++) Bead(L, (k % 2 == 0 ? 1f : -1f) * (0.2f + 0.08f * (k % 3)), 2.35f + k * 0.52f, 0.085f, new V3(0.9f, 0.88f, 0.7f), false);
            var rnd = new Random(41);
            for (int k = 0; k < 10; k++)
            {
                float s = 2.5f + (float)rnd.NextDouble() * 7.5f, x = (float)(rnd.NextDouble() * 2 - 1) * GorgeHalf(s) * 0.7f, a = (float)(rnd.NextDouble() - 0.5) * 1.6f, len = 0.5f + (float)rnd.NextDouble();
                LeviathanArt.Scratch(L, new[] { x, s, x + Sin(a) * len * 0.5f, s + Cos(a) * len * 0.5f, x + Sin(a) * len, s + Cos(a) * len }, 0.035f, 0.35f);
            }
            return L;
        }

        // ------------------------------------------------------------------ the Hail
        static readonly float[] HS = { 0f, 0.5f, 1.2f, 2.2f, 4f, 9f, 12f, 13f }, HW = { 0.3f, 0.68f, 0.76f, 0.58f, 0.64f, 0.5f, 0.2f, 0.03f };
        static float HailHalf(float s) { return Math.Min(Interp(HS, HW, s), (float)Math.Sqrt(Math.Max(0f, s) * 2.2f)); }

        static Layer Hail()
        {
            var L = NewLayer(Spec("Hail"));
            V3 back = new V3(0.70f, 0.69f, 0.64f), flank = new V3(0.80f, 0.78f, 0.72f), edge = new V3(0.6f, 0.62f, 0.62f), vein = new V3(0.46f, 0.52f, 0.6f);
            Hull(L, HailHalf, back, flank, edge, 0.38f, 0.55f, delegate(int i, float x, float s, float e, float d, ref V3 col, ref float h, ref float sp)
            {
                // drowned skin: blue veins under it, the backbone and ribs showing through
                float v = Bell(Fbm(x * 2.4f + 9f, s * 1.3f) - 0.5f, 0.035f) * S(0.15f, 0.5f, e);
                col = V3.Mix(col, vein, v * 0.55f);
                float body = S(1.9f, 2.6f, s) * S(12.6f, 11f, s);
                float vert = Bell(x, 0.11f) * (0.5f + 0.5f * Sin(s * 15f)) * body;
                h += 0.05f * vert; col = col * (1f + 0.12f * vert);
                float rib = Sin(s * 15f + Math.Abs(x) * 5f) * S(0.1f, 0.3f, e) * S(0.95f, 0.6f, e) * body;
                h += 0.012f * rib; col = col * (1f + 0.05f * rib);
                col = V3.Mix(col, new V3(0.55f, 0.5f, 0.52f), S(0.6f, 0.8f, Fbm(x * 1.1f + 30f, s * 0.5f)) * 0.25f);       // lividity
                // a ragged fin of pale skin down each side
                if (d < 0.14f && s > 2.8f) { float fr = S(0.14f, 0f, d) * (0.4f + 0.6f * Fbm(x * 9f, s * 3f)); col = V3.Mix(col, new V3(0.88f, 0.86f, 0.8f), fr * 0.6f); h -= 0.04f * fr; }
            });
            // the mouth: lips, the dark between them, a row of flat human teeth above and below
            float ms = 0.62f;
            L.Seg(-0.34f, ms, 0.2f, 0.34f, ms, 0.2f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.85f, dn);
                L.Mix(i, new V3(0.5f, 0.27f, 0.28f) * (0.85f + 0.3f * Fbm(i * 0.01f, dn * 3f)), k);       // lips
                L.Mix(i, new V3(0.06f, 0.015f, 0.02f), S(0.72f, 0.6f, dn));
                L.Hh[i] += 0.05f * Bell(dn - 0.85f, 0.15f) - 0.07f * S(0.7f, 0.4f, dn);
                L.Sp[i] = 0.9f;
            });
            for (int row = -1; row <= 1; row += 2)
                for (int k = 0; k < 8; k++)
                {
                    float x = -0.35f + 0.1f * k, s = ms + row * 0.075f;
                    L.Seg(x, s - 0.03f, 0.043f, x, s + 0.03f, 0.043f, 0f, 1f);
                    L.End(delegate(int i, float dn, float t) { float k2 = S(1f, 0.7f, dn); L.Mix(i, new V3(0.9f, 0.87f, 0.76f) * (1f - 0.2f * dn), k2); L.Hh[i] += 0.04f * (1f - dn) * k2; L.Sp[i] = 1f; });
                }
            // where a face would have eyes: two shut creases; two slits of a nose
            for (int side = -1; side <= 1; side += 2)
            {
                L.Curve(new[] { side * 0.16f, 1.32f, side * 0.33f, 1.24f, side * 0.5f, 1.34f }, delegate(float t) { return 0.03f; }, 6);
                L.End(delegate(int i, float dn, float t) { L.Mix(i, new V3(0.36f, 0.33f, 0.34f), (1f - dn) * 0.85f); L.Hh[i] -= 0.04f * (1f - dn); });
                L.Seg(side * 0.06f, 0.98f, 0.022f, side * 0.09f, 1.06f, 0.018f, 0f, 1f);
                L.End(delegate(int i, float dn, float t) { L.Mix(i, new V3(0.2f, 0.16f, 0.17f), 1f - dn); });
            }
            LeviathanArt.Keloid(L, new[] { -0.4f, 5.1f, 0f, 5.6f, 0.4f, 6.4f }, 0.07f, 0f);
            return L;
        }

        // ------------------------------------------------------------------ the Patient Guest
        const float PgHead = 0.55f;             // the snout is this far down the ribbon (the barbels reach ahead of it)
        static readonly float[] PS = { 0f, 0.4f, 0.9f, 1.5f, 2.2f, 6f, 8.2f, 8.95f }, PW = { 0.14f, 0.4f, 0.47f, 0.35f, 0.39f, 0.35f, 0.15f, 0.02f };
        static float PgHalf(float s) { s -= PgHead; return s <= 0f ? 0f : Math.Min(Interp(PS, PW, s), (float)Math.Sqrt(s * 1.4f)); }

        static Layer PatientGuest()
        {
            var L = NewLayer(Spec("PatientGuest"));
            V3 back = new V3(0.17f, 0.23f, 0.22f), flank = new V3(0.33f, 0.41f, 0.37f), edge = new V3(0.62f, 0.63f, 0.54f), band = new V3(0.55f, 0.6f, 0.52f);
            Hull(L, PgHalf, back, flank, edge, 0.45f, 0.75f, delegate(int i, float x, float s, float e, float d, ref V3 col, ref float h, ref float sp)
            {
                float b = Bell(Sin((s - PgHead) * 2.85f + 0.4f) - 1f, 0.35f) * S(PgHead + 1.9f, PgHead + 2.4f, s);       // pale bands
                col = V3.Mix(col, band, b * 0.6f);
                float f1, f2;
                LeviathanArt.Cell(x * 9f, s * 7f, out f1, out f2);
                float sc = S(0.12f, 0f, f2 - f1);
                h -= 0.01f * sc; col = col * (1f - 0.15f * sc);
            });
            float h0 = PgHead;
            // the ruff: pale gills fanned out behind the head
            V3 gill = new V3(0.74f, 0.68f, 0.6f), gillRib = new V3(0.62f, 0.34f, 0.36f);
            for (int side = -1; side <= 1; side += 2)
                for (int k = 0; k < 6; k++)
                {
                    float a = (15f + 22f * k) * (float)Math.PI / 180f, len = 0.5f + 0.12f * Sin(k * 1.3f);
                    float x0 = side * 0.3f, s0 = h0 + 1.38f;
                    L.Seg(x0, s0, 0.09f, x0 + side * Cos(a) * len, s0 + Sin(a) * len, 0.13f, 0f, 1f);
                    L.End(delegate(int i, float dn, float t)
                    {
                        float k2 = S(1f, 0.7f, dn);
                        L.Mix(i, V3.Mix(gillRib, gill, S(0.1f, 0.5f, dn) * (0.6f + 0.4f * t)) * (0.85f + 0.25f * t), k2);
                        L.Hh[i] = Lerp(L.Hh[i], 0.1f + 0.07f * (1f - dn * dn), k2);
                        L.Sp[i] = 0.5f;
                        if (k2 > L.A[i]) L.A[i] = k2;
                    });
                }
            // two barbels reaching ahead of the snout
            for (int side = -1; side <= 1; side += 2)
            {
                L.Curve(new[] { side * 0.1f, h0 + 0.12f, side * 0.26f, h0 - 0.15f, side * 0.2f, h0 - 0.42f, side * 0.34f, 0.04f }, delegate(float t) { return 0.035f * (1f - 0.75f * t) + 0.008f; }, 8);
                L.End(delegate(int i, float dn, float t) { float k2 = S(1f, 0.6f, dn); L.Mix(i, new V3(0.5f, 0.55f, 0.48f), k2); L.Hh[i] = Lerp(L.Hh[i], 0.05f, k2); if (k2 > L.A[i]) L.A[i] = k2; });
                Bead(L, side * 0.23f, h0 + 0.66f, 0.075f, new V3(0.86f, 0.66f, 0.2f), true);
            }
            // a thin seam of a mouth, shut
            L.Curve(new[] { -0.2f, h0 + 0.3f, 0f, h0 + 0.2f, 0.2f, h0 + 0.3f }, delegate(float t) { return 0.02f; }, 6);
            L.End(delegate(int i, float dn, float t) { L.Mix(i, new V3(0.04f, 0.05f, 0.05f), (1f - dn) * 0.9f); });
            return L;
        }

        // ------------------------------------------------------------------ the Again (adult)
        static readonly float[] AS = { 0f, 0.4f, 1.1f, 2.5f, 4.2f, 5.3f, 6f }, AW = { 0.28f, 0.72f, 1.02f, 1.18f, 0.98f, 0.6f, 0.22f };
        static float AgainHalf(float s) { return Math.Min(Interp(AS, AW, s), (float)Math.Sqrt(Math.Max(0f, s) * 2.6f)); }

        static Layer Again()
        {
            var L = NewLayer(Spec("Again"));
            V3 shell = new V3(0.60f, 0.55f, 0.53f), flank = new V3(0.72f, 0.66f, 0.62f), edge = new V3(0.5f, 0.36f, 0.37f), crease = new V3(0.2f, 0.08f, 0.1f);
            const float seg0 = 1.05f, segLen = 0.56f;
            Hull(L, AgainHalf, shell, flank, edge, 0.5f, 0.5f, delegate(int i, float x, float s, float e, float d, ref V3 col, ref float h, ref float sp)
            {
                if (s < seg0) return;
                float ph = (s - seg0) / segLen + 0.35f * e * e, fr = ph - (float)Math.Floor(ph);        // lapping shells
                h += 0.16f * (float)Math.Pow(fr, 1.3);
                float c = S(0.9f, 0.985f, fr);
                col = V3.Mix(col, crease, c * 0.9f + S(0.7f, 0.9f, fr) * (1f - c) * 0.3f);
                h -= 0.12f * c;
                col = col * (1f + 0.16f * Bell(fr - 0.84f, 0.05f) * (1f - c)) * (1f - 0.12f * Bell(x, 0.07f));
                float f1, f2;
                LeviathanArt.Cell(x * 7f, s * 7f, out f1, out f2);
                col = col * (1f - 0.18f * S(0.2f, 0.08f, f1));
            });
            V3 ivory = new V3(0.85f, 0.8f, 0.68f), root = new V3(0.45f, 0.36f, 0.33f), dark = new V3(0.14f, 0.1f, 0.1f);
            // a spine at the side of every shell
            for (int k = 0; k < 8; k++)
            {
                float s = seg0 + (k + 0.8f) * segLen;
                if (s > 5.5f) break;
                for (int side = -1; side <= 1; side += 2)
                {
                    float x = side * AgainHalf(s) * 0.9f;
                    Spike(L, new[] { x, s, x + side * 0.26f, s + 0.12f, x + side * 0.44f, s + 0.36f }, 0.1f, root, ivory, 0.08f);
                }
            }
            // the tail fan
            for (int k = -1; k <= 1; k++) Spike(L, new[] { k * 0.16f, 5.55f, k * 0.3f, 5.8f, k * 0.42f, 5.97f }, 0.14f, root, ivory, 0.06f);
            // mandibles hooked in ahead of the head, feelers swept back, two black beads for eyes
            for (int side = -1; side <= 1; side += 2)
            {
                Spike(L, new[] { side * 0.5f, 0.85f, side * 0.6f, 0.4f, side * 0.34f, 0.12f, side * 0.07f, 0.06f }, 0.13f, root, dark, 0.12f);
                L.Curve(new[] { side * 0.3f, 0.75f, side * 0.95f, 0.9f, side * 1.45f, 1.7f, side * 1.6f, 2.7f }, delegate(float t) { return 0.03f * (1f - 0.7f * t) + 0.008f; }, 8);
                L.End(delegate(int i, float dn, float t) { float k2 = S(1f, 0.5f, dn); L.Mix(i, root, k2); L.Hh[i] = Lerp(L.Hh[i], 0.06f, k2); if (k2 > L.A[i]) L.A[i] = k2 * 0.9f; });
                Bead(L, side * 0.36f, 0.82f, 0.075f, new V3(0.05f, 0.04f, 0.05f), false);
            }
            // shreds of its last hide still on it
            var rnd = new Random(12);
            float[] shreds = { -0.6f, 2f, 0.7f, 3.3f, -0.35f, 4.4f, 0.45f, 1.6f };
            for (int k = 0; k < shreds.Length; k += 2)
                L.Disk(shreds[k], shreds[k + 1], 0.5f, delegate(int i, float dn, float t)
                {
                    float e2 = dn + 0.5f * (Fbm((i % L.W) * 0.07f, (i / L.W) * 0.07f) - 0.5f);
                    float k2 = S(0.75f, 0.55f, e2) * 0.7f * Math.Min(1f, L.A[i] * 3f);
                    L.Mix(i, new V3(0.86f, 0.83f, 0.74f), k2); L.Hh[i] += 0.035f * k2; L.Sp[i] = Lerp(L.Sp[i], 0.15f, k2);
                });
            // the wound that killed the one before, still on the new shell
            LeviathanArt.Keloid(L, new[] { -0.3f, 2.5f, 0.15f, 2.85f, 0.5f, 3.4f }, 0.12f, 1f);
            return L;
        }

        // ------------------------------------------------------------------ Underfoot
        const float UfBody = 3.1f;              // the middle of its body, down the ribbon (the arms reach ahead of it)
        static float UfHalf(float s)
        {
            float b = s - (UfBody - 0.75f);                                        // the body: a flat lobe 1.9 long
            if (b < 0f) return 0f;
            if (b < 1.9f) return 0.82f * (float)Math.Sqrt(Math.Max(0f, Math.Sin(Math.PI * Math.Pow(b / 1.9f, 0.8)))) + 0.1f * S(1.5f, 1.9f, b);
            return Math.Max(0.015f, 0.1f * (1f - (b - 1.9f) / 1.5f));              // the tail
        }

        static Layer Underfoot()
        {
            var L = NewLayer(Spec("Underfoot"));
            V3 back = new V3(0.62f, 0.58f, 0.6f), flank = new V3(0.74f, 0.7f, 0.7f), edge = new V3(0.5f, 0.45f, 0.5f), pale = new V3(0.8f, 0.76f, 0.75f), nail = new V3(0.24f, 0.2f, 0.22f);
            Hull(L, UfHalf, back, flank, edge, 0.3f, 0.6f, delegate(int i, float x, float s, float e, float d, ref V3 col, ref float h, ref float sp)
            {
                float v = Bell(Fbm(x * 3f + 4f, s * 2f) - 0.5f, 0.04f);
                col = V3.Mix(col, new V3(0.5f, 0.46f, 0.56f), v * 0.4f);
                h += 0.03f * Bell(x, 0.1f) * (0.5f + 0.5f * Sin(s * 16f));                 // a ridge of small knuckles down its back
            });
            float sh = UfBody - 0.45f;
            for (int side = -1; side <= 1; side += 2)
            {
                // the arm: shoulder, elbow, wrist
                float wx = side * 0.78f, ws = 1.55f;
                L.Curve(new[] { side * 0.55f, sh, side * 1.05f, sh - 0.55f, wx, ws }, delegate(float t) { return 0.17f - 0.06f * t; }, 10);
                L.End(delegate(int i, float dn, float t)
                {
                    float k = S(1f, 0.8f, dn);
                    L.Mix(i, V3.Mix(back, pale, 0.4f + 0.3f * t) * (1f - 0.25f * dn) * (1f + 0.2f * Bell(t - 0.5f, 0.08f)), k);
                    L.Hh[i] = Lerp(L.Hh[i], 0.08f + 0.14f * (1f - dn * dn) + 0.05f * Bell(t - 0.5f, 0.08f), k);
                    L.Sp[i] = 0.6f;
                    if (k > L.A[i]) L.A[i] = k;
                });
                // the hand, and four very long fingers
                LeviathanArt.Bump(L, wx, ws - 0.1f, 0.24f, 0.1f, pale, 0.6f);
                L.Disk(wx, ws - 0.1f, 0.22f, delegate(int i, float dn, float t) { float k = S(1f, 0.8f, dn); if (k > L.A[i]) L.A[i] = k; });
                for (int f = 0; f < 4; f++)
                {
                    float spread = (f - 1.5f) * 0.3f, tipX = wx + side * 0.05f + spread * 1.15f, tipS = 0.1f + 0.14f * Math.Abs(f - 1.4f);
                    float kx = wx + spread * 0.6f, ks = ws - 0.62f;
                    L.Curve(new[] { wx + spread * 0.25f, ws - 0.22f, kx, ks, (kx + tipX) * 0.5f + side * 0.04f, (ks + tipS) * 0.5f, tipX, tipS }, delegate(float t) { return 0.065f - 0.035f * t; }, 9);
                    L.End(delegate(int i, float dn, float t)
                    {
                        float k = S(1f, 0.75f, dn), knuck = Bell(t - 0.33f, 0.04f) + Bell(t - 0.66f, 0.04f);
                        L.Mix(i, V3.Mix(pale, nail, S(0.88f, 0.98f, t)) * (1f - 0.25f * dn) * (1f + 0.15f * knuck), k);
                        L.Hh[i] = Lerp(L.Hh[i], 0.06f + 0.09f * (1f - dn * dn) + 0.04f * knuck, k);
                        L.Sp[i] = 0.7f;
                        if (k > L.A[i]) L.A[i] = k;
                    });
                }
                // two pits where it listens
                L.Disk(side * 0.2f, UfBody - 0.5f, 0.07f, delegate(int i, float dn, float t) { L.Mix(i, new V3(0.08f, 0.06f, 0.08f), S(1f, 0.4f, dn)); L.Hh[i] -= 0.05f * (1f - dn); });
            }
            return L;
        }
    }
}
