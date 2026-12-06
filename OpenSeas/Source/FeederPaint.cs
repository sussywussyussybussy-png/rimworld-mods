// The Feeder's surfaced look and the water it breaks, painted with the Devil Whale's toolkit (LeviathanArt: every pixel
// has a height as well as a colour, and the heights are lit). Plain C#, runs on a background thread.
//
// The hammer: a rounded bar of slate armour plates with bruised raw flesh in the seams, a pale bone battering brow along
// its front studded with bosses, a cluster of amber eyes at each tip, blunt crushing teeth jutting from under the brow
// (shut) or a ringed maw falling into black (open). The neck: bands of armour lapping one over the next, a row of
// blunt scutes down the spine, pores along the flanks. The great fins: a bony leading spar, rays fanning back to a
// ragged trailing edge.
// The Scarred Feeder has lost one arm of the hammer: the bar ends in a torn stump of raw flesh round a snapped bone,
// and it carries the scars of the first fight.
//
// Texture layouts (RGBA, row 0 = the bottom row):
//  - Hammer: x = along the crossbar (tip to tip), row 0 = the back edge. It is drawn as a strip of ONE thickness
//    (HamMeshThick) with the bar's shape painted inside it: a strip whose thickness changed along it would shear the
//    texture into zigzags.
//  - Body: u across, the top row = FeederArt.BodyStart, the bottom row = FeederArt.BrightEnd.
//  - Fin: row 0 = the root; the leading edge at low u.
//  - Hammer foam, swell and burst: the hammer's strip scaled by FoamThickMul / FoamSpanMul. Body foam: the body's
//    strip widened by FoamBodyMul.
using System;
using System.Collections.Generic;
using Layer = OpenSeas.LeviathanArt.Layer;
using V3 = OpenSeas.LeviathanArt.V3;

namespace OpenSeas
{
    public class FeederSkin { public FeederTex hammer, hammerOpen, body; }

    public static class FeederPaint
    {
        public const float HamMeshThick = 11f;
        public const float FoamThickMul = 1.3f, FoamSpanMul = 1.14f, FoamBodyMul = 1.22f;
        public const float StumpB = -0.28f;                 // the Scarred one's hammer runs from here to +1 (FeederSea.StumpB)
        const float Half = FeederArt.HammerSpan * 0.5f;
        const float MawY = 0.9f, MawRx = 5.7f, MawRy = 3.9f;

        static float S(float a, float b, float x) { return LeviathanArt.S(a, b, x); }
        static float Clamp01(float x) { return x < 0f ? 0f : x > 1f ? 1f : x; }
        static float Lerp(float a, float b, float t) { return LeviathanArt.Lerp(a, b, t); }
        static float Sin(float x) { return (float)Math.Sin(x); }
        static float Cos(float x) { return (float)Math.Cos(x); }
        static float Sq(float x) { return x * x; }
        static float Bell(float x, float w) { return LeviathanArt.Bell(x, w); }
        static float Fbm(float x, float y) { return LeviathanArt.Fbm(x, y); }

        static readonly float[] ht = MakeHt();
        static float[] MakeHt() { var r = new Random(90713); var t = new float[65536]; for (int i = 0; i < t.Length; i++) t[i] = (float)r.NextDouble(); return t; }
        static float Hash(int a, int b) { return ht[(a * 7349 + b * 9151 + 17) & 65535]; }

        // cells, and which one: nearest and second nearest scattered point, a random number for the nearest
        static void CellId(float x, float y, out float f1, out float f2, out float id)
        {
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
            f1 = 9f; f2 = 9f; id = 0f;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int cx = ix + dx, cy = iy + dy;
                    float px = cx + Hash(cx, cy), py = cy + Hash(cx + 37, cy + 91);
                    float d = (px - x) * (px - x) + (py - y) * (py - y);
                    if (d < f1) { f2 = f1; f1 = d; id = Hash(cx + 5, cy + 3); } else if (d < f2) f2 = d;
                }
            f1 = (float)Math.Sqrt(f1); f2 = (float)Math.Sqrt(f2);
        }

        // How far outside the hammer's outline (x along the crossbar, y back to front; negative inside).
        static float HamOut(float x, float y)
        {
            float ax = Math.Abs(x);
            if (ax <= 8.8f) return Math.Abs(y) - FeederArt.HammerThickAt(ax / Half) * 0.5f;
            return ((float)Math.Sqrt(Sq((ax - 8.8f) / 2.2f) + Sq(y / 2.737f)) - 1f) * 2.4f;
        }
        static float HamHalfThick(float x)
        {
            float ax = Math.Abs(x);
            if (ax <= 8.8f) return FeederArt.HammerThickAt(ax / Half) * 0.5f;
            return 2.737f * (float)Math.Sqrt(Math.Max(0.0, 1.0 - Sq((ax - 8.8f) / 2.2f)));
        }
        // the Scarred one's torn end: the bar is gone left of this
        static float StumpEdge(float y) { return StumpB * Half + (Fbm(y * 0.9f + 3f, 7f) - 0.5f) * 1.5f + 0.22f * Sin(y * 5f); }

        // a blunt crushing tooth
        static void Peg(Layer L, float x, float y, float dx, float dy, float len, float r, bool broken, float dim, float baseH)
        {
            V3 ivory = new V3(0.80f, 0.75f, 0.58f), root = new V3(0.34f, 0.28f, 0.20f), dark = new V3(0.26f, 0.2f, 0.15f);
            float m = (float)Math.Sqrt(dx * dx + dy * dy); dx /= m; dy /= m;
            L.Seg(x, y, r, x + dx * len, y + dy * len, r * (broken ? 0.95f : 0.76f), 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.78f, dn);
                V3 c = V3.Mix(root, ivory, S(0f, 0.4f, t)) * (1f - 0.3f * dn) * dim;
                c = c * (1f - 0.45f * Bell(dn - 0.35f, 0.07f) * S(0.15f, 0.5f, t));              // a crack down it
                if (broken) c = V3.Mix(c, dark * dim, S(0.72f, 0.9f, t + 0.1f * Sin(dn * 9f)));
                L.Mix(i, c, k);
                L.Hh[i] = Lerp(L.Hh[i], baseH + 0.24f * (1f - dn * dn) * (1f - 0.3f * t), k);
                L.Sp[i] = 0.9f;
                if (k > L.A[i]) L.A[i] = k;
            });
        }

        static void EyeBead(Layer L, float x, float y, float r)
        {
            L.Disk(x, y, r * 1.5f, delegate(int i, float dn, float t)
            {
                float e = dn * 1.5f;
                float lid = Bell(e - 1.15f, 0.2f);
                L.Hh[i] += 0.05f * lid;
                L.Mix(i, new V3(0.03f, 0.02f, 0.03f), S(1.25f, 0.95f, e) * 0.95f);
                if (e < 1f)
                {
                    V3 iris = V3.Mix(new V3(0.86f, 0.62f, 0.16f), new V3(0.42f, 0.2f, 0.05f), S(0.45f, 1f, e));
                    L.Mix(i, iris, S(1f, 0.85f, e));
                    L.Mix(i, new V3(0.01f, 0.005f, 0f), S(0.42f, 0.28f, e));
                    L.Hh[i] += 0.06f * (1f - e * e);
                    L.Sp[i] = 1f;
                }
            });
            L.Disk(x - r * 0.3f, y + r * 0.3f, r * 0.22f, delegate(int i, float dn, float t) { L.Mix(i, new V3(1f, 0.97f, 0.9f), (1f - dn) * 0.9f); });
        }

        // ------------------------------------------------------------------ the hammer
        static Layer PaintHammer(bool scarred)
        {
            var L = new Layer(1024, 512, -HamMeshThick * 0.5f, HamMeshThick, delegate(float s) { return Half; });
            V3 slate = scarred ? new V3(0.150f, 0.146f, 0.155f) : new V3(0.105f, 0.115f, 0.148f);
            V3 slate2 = scarred ? new V3(0.25f, 0.245f, 0.25f) : new V3(0.19f, 0.2f, 0.24f);
            V3 bruise = new V3(0.29f, 0.075f, 0.145f), black = new V3(0.02f, 0.012f, 0.018f), water = new V3(0.07f, 0.13f, 0.17f);
            V3 bone = scarred ? new V3(0.56f, 0.55f, 0.5f) : new V3(0.64f, 0.61f, 0.5f), lipC = new V3(0.2f, 0.085f, 0.115f), raw = new V3(0.36f, 0.08f, 0.09f);
            for (int j = 0; j < L.H; j++)
            {
                float y = L.rowS[j];
                float stump = scarred ? StumpEdge(y) : -99f;
                for (int px = 0; px < L.W; px++)
                {
                    int i = j * L.W + px;
                    float x = L.X(px, j);
                    L.Set(i, slate);
                    if (x < stump) continue;
                    float d = -HamOut(x, y);
                    if (d < -0.04f) continue;
                    float e = Math.Abs(x) / Half, hT = Math.Max(0.3f, HamHalfThick(x));
                    float yb = hT - y;                                           // in from the front edge
                    // armour plates, raw flesh in the seams
                    float wx = x + (Fbm(x * 0.35f, y * 0.35f) - 0.5f) * 1.6f, wy = y + (Fbm(x * 0.35f + 50f, y * 0.35f) - 0.5f) * 1.2f;
                    float f1, f2, id;
                    CellId(wx * 0.4f, wy * 0.62f, out f1, out f2, out id);
                    float seam = f2 - f1;
                    V3 col = V3.Mix(slate, slate2, S(0.45f, 0.75f, Fbm(x * 0.5f + 9f, y * 0.5f)) * 0.55f) * (0.8f + 0.34f * id) * (0.86f + 0.28f * Fbm(x * 4f, y * 4f));
                    float h = 0.8f * (float)Math.Sqrt(Math.Max(0f, 1f - Sq(y / hT))) + 0.17f * S(0f, 0.3f, seam);
                    float sp = 0.28f;
                    float g1, g2;
                    LeviathanArt.Cell(x * 4.5f, y * 4.5f, out g1, out g2);
                    float pit = S(0.22f, 0.1f, g1) * S(0.45f, 0.7f, Fbm(x * 0.8f + 3f, y * 0.8f));
                    col = col * (1f - 0.2f * pit); h -= 0.008f * pit;
                    col = V3.Mix(col, bruise, S(0.2f, 0.06f, seam) * 0.8f);
                    col = V3.Mix(col, black, S(0.07f, 0.012f, seam) * 0.95f);
                    h -= 0.06f * S(0.1f, 0f, seam);
                    // the brow: a pale bone ram along the front, pitted and chipped
                    float brow = S(0.5f, 0.75f, yb) * S(2f, 1.65f, yb) * S(0.97f, 0.86f, e);
                    if (brow > 0f)
                    {
                        V3 bc = bone * (0.76f + 0.36f * Fbm(x * 2.5f, y * 2.5f)) * (1f - 0.32f * S(0.26f, 0.1f, g1));
                        bc = V3.Mix(bc, new V3(0.27f, 0.25f, 0.2f), S(0.6f, 0.82f, Fbm(x * 1.1f + 20f, y * 1.4f)) * 0.5f + S(0.3f, 0f, Math.Min(yb - 0.5f, 2f - yb)) * 0.35f);
                        col = V3.Mix(col, bc, brow); h += 0.24f * brow; sp = Lerp(sp, 0.25f, brow);
                    }
                    // under the brow: the lip, and the seam of the shut mouth
                    float mouth = S(0.8f, 0.7f, e);
                    float lipband = S(0.55f, 0.4f, yb) * mouth;
                    col = V3.Mix(col, lipC * (0.8f + 0.4f * Fbm(x * 3f, y * 3f)), lipband * 0.85f); h -= 0.12f * lipband;
                    col = col * (1f - 0.8f * Bell(yb - 0.5f, 0.045f) * mouth);
                    // darker underside showing along the back edge
                    col = col * (1f - 0.5f * S(1.3f, 0f, hT + y));
                    float a = S(0f, 0.08f, d);
                    if (scarred)
                    {
                        // the torn end: raw flesh round a snapped bone
                        float st = x - stump;
                        a *= S(0f, 0.1f, st);
                        float k = S(1.25f, 0.25f, st);
                        if (k > 0f)
                        {
                            V3 rc = raw * (0.55f + 0.8f * Fbm(x * 3f, y * 3f));
                            float core = S(1.5f, 0.9f, Math.Abs(y + 0.2f)) * S(1.1f, 0.35f, st);
                            rc = V3.Mix(rc, new V3(0.78f, 0.73f, 0.62f) * (0.8f + 0.3f * Fbm(x * 6f, y * 6f)), core * (1f - 0.75f * S(0.75f, 0.35f, Math.Abs(y + 0.2f))));
                            rc = V3.Mix(rc, new V3(0.25f, 0.05f, 0.05f), core * S(0.7f, 0.35f, Math.Abs(y + 0.2f)));          // marrow
                            col = V3.Mix(col, rc, k); h -= 0.3f * k * (1f - 0.6f * core); sp = Lerp(sp, 1f, k);
                        }
                    }
                    col = V3.Mix(col, water, S(0.22f, 0f, d) * 0.5f);
                    L.Set(i, col); L.Hh[i] = h; L.Sp[i] = sp; L.A[i] = a;
                }
            }
            var rnd = new Random(scarred ? 7702 : 7701);
            // bosses along the brow
            int nb = 0;
            for (float x = -9.6f; x <= 9.61f; x += 1.28f, nb++)
            {
                if (scarred && (x < StumpB * Half + 1.3f || nb == 11)) continue;
                LeviathanArt.Bump(L, x, HamHalfThick(x) - 1.22f, 0.46f, 0.2f, bone * 1.1f, 0.55f);
            }
            // the eyes: a cluster of amber beads at each tip, looking out and forward
            for (int side = scarred ? 1 : -1; side <= 1; side += 2)
            {
                float cx = side * FeederArt.EyeB * Half, cy = 0.2f;
                var placed = new List<float>();
                for (int k = 0; k < 60 && placed.Count < 33; k++)
                {
                    double ang = rnd.NextDouble() * Math.PI * 2, rr = Math.Sqrt(rnd.NextDouble());
                    float ex = cx + (float)(Math.Cos(ang) * rr) * 0.8f, ey = cy + (float)(Math.Sin(ang) * rr) * 1.05f, er = 0.14f + (float)rnd.NextDouble() * 0.12f;
                    bool clash = false;
                    for (int q = 0; q < placed.Count; q += 3) if (Sq(ex - placed[q]) + Sq(ey - placed[q + 1]) < Sq((er + placed[q + 2]) * 1.35f)) { clash = true; break; }
                    if (clash) continue;
                    placed.Add(ex); placed.Add(ey); placed.Add(er);
                    EyeBead(L, ex, ey, er);
                }
            }
            // barnacle crusts on the back half; scars
            for (int k = 0; k < 13; k++)
            {
                float x = (float)(rnd.NextDouble() * 2 - 1) * 9f, y = -HamHalfThick(x) * (0.25f + (float)rnd.NextDouble() * 0.6f);
                if (scarred && x < StumpB * Half + 1.6f) continue;
                LeviathanArt.Cluster(L, rnd, x, y, 0.35f + (float)rnd.NextDouble() * 0.3f, 7 + rnd.Next(9));
            }
            for (int k = 0; k < (scarred ? 30 : 16); k++)
            {
                float x = (float)(rnd.NextDouble() * 2 - 1) * 9.5f, y = (float)(rnd.NextDouble() * 2 - 1) * HamHalfThick(x) * 0.8f;
                if (scarred && x < StumpB * Half + 1.3f) continue;
                float a = (float)(rnd.NextDouble() * Math.PI * 2), len = 0.8f + (float)rnd.NextDouble() * 2.2f, bow = (float)(rnd.NextDouble() - 0.5) * 0.6f;
                float dx = Cos(a) * len, dy = Sin(a) * len * 0.6f;
                LeviathanArt.Scratch(L, new[] { x, y, x + dx * 0.5f - dy * bow, y + dy * 0.5f + dx * bow, x + dx, y + dy }, 0.05f + (float)rnd.NextDouble() * 0.04f, 0.5f);
            }
            // one great old wound across one side
            LeviathanArt.Keloid(L, new[] { 2.6f, -2.3f, 4.6f, -1.2f, 7.1f, -0.7f }, 0.2f, 0f);
            if (scarred)
            {
                LeviathanArt.Keloid(L, new[] { -1.9f, -2.6f, -0.6f, -0.4f, 1.1f, 1.2f }, 0.22f, 0f);
                LeviathanArt.Keloid(L, new[] { 5.2f, 1.2f, 6.6f, 0.3f, 8.2f, -1.2f }, 0.17f, 0f);
                LeviathanArt.Keloid(L, new[] { 0.4f, -3.1f, 2.1f, -2.9f, 3.6f, -3.3f }, 0.16f, 1f);
                LeviathanArt.Keloid(L, new[] { -1.6f, 1.2f, -0.2f, 1.9f, 1.4f, 1.6f }, 0.18f, 1f);
                // the brow cracked through in two places
                foreach (float cx in new[] { 3.3f, -0.9f })
                {
                    float top = HamHalfThick(cx);
                    L.Curve(new[] { cx, top - 0.35f, cx + 0.2f, top - 1f, cx - 0.15f, top - 1.6f, cx + 0.25f, top - 2.3f }, delegate(float t) { return 0.075f * (1f - 0.6f * t); }, 5);
                    L.End(delegate(int i, float dn, float t) { float k = 1f - dn; L.Mix(i, new V3(0.05f, 0.02f, 0.03f), k * 0.95f); L.Hh[i] -= 0.1f * k; });
                }
            }
            return L;
        }

        // shut: blunt teeth of the lower jaw jutting forward from under the brow
        static void ClosedTeeth(Layer L, bool scarred)
        {
            var rnd = new Random(6601);
            for (float x = -7.7f; x < 7.71f; )
            {
                float e = Math.Abs(x) / Half;
                bool broken = rnd.NextDouble() < (scarred ? 0.35 : 0.18);
                float r = 0.23f + (float)rnd.NextDouble() * 0.19f, len = (broken ? 0.28f : 0.36f + (float)rnd.NextDouble() * 0.5f) * (1f - e * 0.4f);
                bool skip = scarred && (x < StumpB * Half + 1.2f || rnd.NextDouble() < 0.14);
                if (!skip) Peg(L, x, HamHalfThick(x) - 0.42f, x * 0.03f + (float)(rnd.NextDouble() - 0.5) * 0.35f, 1f, len, r, broken, 1f, 0.1f);
                x += r * 2f + 0.06f + (float)rnd.NextDouble() * 0.3f;
            }
        }

        // open: a maw across the middle of the hammer, lips, gums, three rows of crushing teeth shrinking into a ridged
        // throat that falls into black
        static void OpenMaw(Layer L, bool scarred)
        {
            V3 gullet = new V3(0.2f, 0.05f, 0.09f), deep = new V3(0.006f, 0f, 0.006f), gum = new V3(0.38f, 0.1f, 0.145f), lipC = new V3(0.15f, 0.14f, 0.17f);
            for (int j = 0; j < L.H; j++)
            {
                float y = L.rowS[j];
                if (Math.Abs(y - MawY) > MawRy * 1.07f) continue;
                for (int px = 0; px < L.W; px++)
                {
                    float x = L.X(px, j);
                    float dn = (float)Math.Sqrt(Sq(x / MawRx) + Sq((y - MawY) / MawRy));
                    if (dn > 1.07f) continue;
                    int i = j * L.W + px;
                    if (scarred && L.A[i] <= 0.01f && x < StumpB * Half + 2.5f) continue;       // nothing past the torn end
                    float k = S(1.07f, 1f, dn), n = Fbm(x * 2.6f, y * 2.6f);
                    float depth = S(0.95f, 0.12f, dn);
                    float ring = (float)Math.Pow(Math.Abs(Sin(dn * 22f + n * 1.4f)), 4.0);
                    V3 col = V3.Mix(gullet, deep, depth) * (0.8f + 0.4f * n);
                    col = V3.Mix(col, gullet * 1.5f, ring * 0.5f * (1f - depth));
                    float g = S(0.6f, 0.8f, dn), lip = S(0.92f, 1.03f, dn);
                    col = V3.Mix(col, gum * (0.8f + 0.4f * Fbm(x * 5f, y * 5f)), g);
                    col = V3.Mix(col, lipC, lip);
                    L.Mix(i, col, k);
                    L.Hh[i] = Lerp(L.Hh[i], -0.15f - 0.7f * depth + 0.05f * ring * (1f - depth) + 0.12f * g + 0.08f * lip, k);
                    L.Sp[i] = Lerp(L.Sp[i], 0.22f, k);
                    if (k > L.A[i]) L.A[i] = k;
                }
            }
            var rnd = new Random(6602);
            float[] inset = { 0.86f, 0.64f, 0.44f }, size = { 0.36f, 0.27f, 0.19f }, dims = { 1f, 0.62f, 0.38f };
            int[] count = { 22, 16, 11 };
            for (int row = 0; row < 3; row++)
                for (int k = 0; k < count[row]; k++)
                {
                    double th = (k + 0.5 + rnd.NextDouble() * 0.3) / count[row] * Math.PI * 2;
                    float x = (float)Math.Cos(th) * MawRx * inset[row], y = MawY + (float)Math.Sin(th) * MawRy * inset[row];
                    bool broken = rnd.NextDouble() < (scarred ? 0.4 : 0.2);
                    float r = size[row] * (0.85f + 0.3f * (float)rnd.NextDouble());
                    if (y > HamMeshThick * 0.5f - 0.5f) continue;
                    if (scarred && (x < StumpB * Half + 1.4f || rnd.NextDouble() < 0.12)) continue;
                    Peg(L, x, y, -x, -(y - MawY) * 1.6f, r * (broken ? 1.3f : 2.3f), r, broken, dims[row], -0.1f - 0.25f * row);
                }
        }

        // ------------------------------------------------------------------ the neck
        static Layer PaintBody(bool scarred)
        {
            float len = FeederArt.BrightEnd - FeederArt.BodyStart;
            var L = new Layer(384, 1024, FeederArt.BodyStart, len, delegate(float s) { return FeederArt.WidthAt(s) * 0.5f; });
            V3 slate = scarred ? new V3(0.150f, 0.146f, 0.155f) : new V3(0.105f, 0.115f, 0.148f);
            V3 slate2 = scarred ? new V3(0.25f, 0.245f, 0.25f) : new V3(0.19f, 0.2f, 0.24f);
            V3 bruise = new V3(0.29f, 0.075f, 0.145f), black = new V3(0.02f, 0.012f, 0.018f), water = new V3(0.07f, 0.13f, 0.17f), pale = new V3(0.5f, 0.48f, 0.44f);
            for (int j = 0; j < L.H; j++)
            {
                float s = L.rowS[j], half = L.rowHalf[j];
                for (int px = 0; px < L.W; px++)
                {
                    int i = j * L.W + px;
                    float x = L.X(px, j), ax = Math.Abs(x), e = ax / half, d = half - ax;
                    // bands of armour wrapping the body, each lapping the one behind; split into plates across
                    float ph = s * 0.42f + 0.5f * e * e + (Fbm(x * 0.3f, s * 0.3f) - 0.5f) * 0.3f;
                    int band = (int)Math.Floor(ph);
                    float fr = ph - band;
                    float pxl = x * 0.34f + Hash(band, 3) * 7f;
                    int cell = (int)Math.Floor(pxl);
                    float fx = pxl - cell, vseam = Math.Min(fx, 1f - fx), tone = Hash(band * 31 + cell, 9);
                    V3 col = V3.Mix(slate, slate2, S(0.45f, 0.75f, Fbm(x * 0.5f + 9f, s * 0.5f)) * 0.55f) * (0.8f + 0.34f * tone) * (0.86f + 0.28f * Fbm(x * 4f, s * 4f));
                    float h = 0.115f * half * (float)Math.Sqrt(Math.Max(0f, 1f - e * e)) + 0.2f * (float)Math.Pow(fr, 1.4);
                    float crease = S(0.9f, 0.985f, fr), vs = S(0.06f, 0f, vseam) * S(0.03f, 0.3f, fr);
                    col = V3.Mix(col, bruise, S(0.7f, 0.9f, fr) * (1f - crease) * 0.5f);
                    col = V3.Mix(col, black, crease * 0.9f);
                    col = V3.Mix(col, bruise * 0.6f, vs * 0.8f);
                    h -= 0.14f * crease + 0.05f * vs;
                    col = col * (1f + 0.22f * Bell(fr - 0.85f, 0.05f) * (1f - crease));       // the worn rear edge of each band
                    float g1, g2;
                    LeviathanArt.Cell(x * 4.5f, s * 4.5f, out g1, out g2);
                    float pit = S(0.22f, 0.1f, g1) * S(0.45f, 0.7f, Fbm(x * 0.8f + 3f, s * 0.8f));
                    col = col * (1f - 0.2f * pit); h -= 0.008f * pit;
                    col = V3.Mix(col, water, S(0.9f, 0f, d) * 0.6f);
                    L.Set(i, col); L.Hh[i] = h; L.Sp[i] = 0.28f;
                    L.A[i] = S(0f, 0.45f, d) * S(FeederArt.BodyStart, FeederArt.BodyStart + 0.8f, s);
                }
            }
            var rnd = new Random(scarred ? 8802 : 8801);
            // blunt keeled scutes down the spine
            V3 scute = new V3(0.42f, 0.41f, 0.4f), grime = new V3(0.12f, 0.11f, 0.11f);
            int ns = 0;
            for (float s = FeederArt.BodyStart + 1.9f; s < FeederArt.BrightEnd - 0.5f; s += 1.6f, ns++)
            {
                float r = Lerp(0.62f, 0.42f, (s - FeederArt.BodyStart) / len);
                if (scarred && (ns == 4 || ns == 9)) { LeviathanArt.Bump(L, 0f, s, r * 0.9f, -0.08f, new V3(0.3f, 0.08f, 0.09f), 0.85f); continue; }
                L.Seg(0f, s - r * 0.7f, r * 0.65f, 0f, s + r * 0.7f, r, 0f, 1f);
                L.End(delegate(int i, float dn, float t)
                {
                    float k = S(1f, 0.8f, dn), top = (float)Math.Pow(1f - dn, 1.2);
                    L.Mix(i, V3.Mix(grime, scute, S(0.95f, 0.3f, dn)) * (0.85f + 0.3f * top), k);
                    L.Hh[i] += 0.5f * r * top * k;
                    L.Sp[i] = Lerp(L.Sp[i], 0.3f, k);
                });
            }
            // a line of pale pores down each flank
            for (float s = FeederArt.BodyStart + 1f; s < FeederArt.BrightEnd; s += 0.75f)
                for (int side = -1; side <= 1; side += 2)
                    L.Disk(side * 0.62f * FeederArt.WidthAt(s) * 0.5f, s, 0.13f, delegate(int i, float dn, float t) { L.Mix(i, pale, Bell(dn - 0.65f, 0.25f) * 0.7f); L.Mix(i, black, S(0.45f, 0.15f, dn)); L.Hh[i] -= 0.04f * (1f - dn); });
            for (int k = 0; k < 12; k++)
            {
                float s = FeederArt.BodyStart + 2f + (float)rnd.NextDouble() * (len - 3f), f = (rnd.NextDouble() < 0.5 ? -1f : 1f) * (0.35f + (float)rnd.NextDouble() * 0.4f);
                LeviathanArt.Cluster(L, rnd, f * FeederArt.WidthAt(s) * 0.5f, s, 0.4f + (float)rnd.NextDouble() * 0.35f, 8 + rnd.Next(10));
            }
            for (int k = 0; k < (scarred ? 30 : 14); k++)
            {
                float s = FeederArt.BodyStart + 1f + (float)rnd.NextDouble() * (len - 4f), x = (float)(rnd.NextDouble() * 2 - 1) * FeederArt.WidthAt(s) * 0.38f;
                float a = (float)(rnd.NextDouble() * Math.PI * 2), ln = 1f + (float)rnd.NextDouble() * 2.6f, bow = (float)(rnd.NextDouble() - 0.5) * 0.6f;
                float dx = Cos(a) * ln, ds = Sin(a) * ln;
                LeviathanArt.Scratch(L, new[] { x, s, x + dx * 0.5f - ds * bow, s + ds * 0.5f + dx * bow, x + dx, s + ds }, 0.06f + (float)rnd.NextDouble() * 0.04f, 0.5f);
            }
            if (scarred)
            {
                LeviathanArt.Keloid(L, new[] { -3.6f, 5.2f, -1.4f, 7.6f, 1.6f, 9.1f }, 0.24f, 0f);
                LeviathanArt.Keloid(L, new[] { 3.8f, 11.5f, 2.2f, 14f, -0.6f, 16.2f }, 0.22f, 0f);
                LeviathanArt.Keloid(L, new[] { -4f, 17.5f, -2.6f, 20f, -3.2f, 23f }, 0.2f, 0f);
                LeviathanArt.Keloid(L, new[] { 1.2f, 4.2f, 3.2f, 5.3f, 4.4f, 7.4f }, 0.22f, 1f);
                LeviathanArt.Keloid(L, new[] { -1f, 12.4f, 0.8f, 13f, 2.4f, 12.6f }, 0.2f, 1f);
                LeviathanArt.Keloid(L, new[] { 2.5f, 19f, 1.2f, 20.6f, 1.6f, 22.4f }, 0.18f, 1f);
            }
            return L;
        }

        // ------------------------------------------------------------------ a great fin, out of the water
        public static FeederTex Fin()
        {
            float len = FeederArt.LimbLen[0];
            var L = new Layer(192, 512, 0f, len, delegate(float s) { return FeederArt.LimbWidthAt(0, s / len) * 0.5f; });
            V3 slate = new V3(0.105f, 0.115f, 0.148f), slate2 = new V3(0.2f, 0.21f, 0.25f), pale = new V3(0.5f, 0.5f, 0.48f), bruise = new V3(0.29f, 0.075f, 0.145f), water = new V3(0.07f, 0.13f, 0.17f);
            for (int j = 0; j < L.H; j++)
            {
                float s = L.rowS[j], f = s / len, half = L.rowHalf[j];
                for (int px = 0; px < L.W; px++)
                {
                    int i = j * L.W + px;
                    float x = L.X(px, j), u = x / half;                           // -1 leading edge .. 1 trailing edge
                    float rag = u > 0f ? (0.34f * (Fbm(x * 0.9f + 20f, s * 0.9f) - 0.3f) + 0.12f * Math.Abs(Sin(s * 2.1f))) * S(0.1f, 0.8f, f) * half : 0f;
                    float d = half - Math.Abs(x) - rag;
                    L.Set(i, slate);
                    if (d < -0.04f) continue;
                    V3 col = V3.Mix(slate, slate2, S(-0.2f, 1f, u) * 0.6f) * (0.84f + 0.32f * Fbm(x * 4f, s * 4f));
                    col = V3.Mix(col, bruise, S(0.55f, 0.75f, Fbm(x * 0.5f + 5f, s * 0.4f)) * 0.3f);
                    float spar = S(-0.45f, -0.8f, u);                              // the bony leading spar
                    col = V3.Mix(col, pale * (0.8f + 0.3f * Fbm(x * 2f, s * 2f)), spar * 0.8f);
                    float h = 0.5f * (float)Math.Sqrt(Math.Max(0f, 1f - u * u)) * (1f - 0.5f * f) + 0.22f * spar;
                    // rays fanning back from the spar to the trailing edge
                    float ray = Sin((u * 4.2f + f * 5.5f) * (float)Math.PI);
                    float rk = S(-0.5f, -0.1f, u) * S(0.05f, 0.3f, f);
                    h += 0.06f * ray * rk; col = col * (1f + 0.14f * ray * rk);
                    float f1, f2;
                    LeviathanArt.Cell(x * 2.6f, s * 2.6f, out f1, out f2);
                    float crack = S(0.1f, 0f, f2 - f1);
                    h -= 0.012f * crack; col = col * (1f - 0.14f * crack);
                    col = V3.Mix(col, water, S(0.25f, 0f, d) * 0.45f);
                    L.Set(i, col); L.Hh[i] = h; L.Sp[i] = 0.6f;
                    L.A[i] = S(0f, 0.1f, d) * S(0f, 0.6f, s) * S(len, len - 0.8f, s);
                }
            }
            var rnd = new Random(771);
            for (float s = 0.8f; s < len * 0.85f; s += 1.15f)
            {
                float half = FeederArt.LimbWidthAt(0, s / len) * 0.5f;
                LeviathanArt.Bump(L, -half * 0.88f, s, 0.3f, 0.12f, pale, 0.5f);
                if (rnd.NextDouble() < 0.5) LeviathanArt.Cluster(L, rnd, -half * (0.45f + (float)rnd.NextDouble() * 0.3f), s, 0.35f, 5 + rnd.Next(5));
            }
            for (int k = 0; k < 9; k++)
            {
                float s = 1f + (float)rnd.NextDouble() * len * 0.75f, half = FeederArt.LimbWidthAt(0, s / len) * 0.5f, x = (float)(rnd.NextDouble() * 1.4 - 0.7) * half;
                float a = (float)(rnd.NextDouble() * Math.PI * 2), ln = 1f + (float)rnd.NextDouble() * 2.5f;
                LeviathanArt.Scratch(L, new[] { x, s, x + Cos(a) * ln * 0.5f, s + Sin(a) * ln * 0.5f, x + Cos(a) * ln, s + Sin(a) * ln }, 0.07f, 0.5f);
            }
            return L.Done(false, 0, -1, null);
        }

        public static FeederSkin Skin(bool scarred)
        {
            var skin = new FeederSkin();
            Layer ham = PaintHammer(scarred);
            Layer open = ham.Clone();
            ClosedTeeth(ham, scarred);
            skin.hammer = ham.Done(false, 0, -1, null);
            OpenMaw(open, scarred);
            skin.hammerOpen = open.Done(false, 0, -1, null);
            skin.body = PaintBody(scarred).Done(true, 0, -1, null);
            return skin;
        }

        // ------------------------------------------------------------------ the water it breaks
        static FeederTex NewTex(int w, int h) { return new FeederTex { W = w, H = h, Px = new byte[w * h * 4] }; }
        static void Put(FeederTex t, int x, int y, float r, float g, float b, float a)
        {
            int q = (y * t.W + x) * 4;
            t.Px[q] = (byte)(Clamp01(r) * 255f); t.Px[q + 1] = (byte)(Clamp01(g) * 255f); t.Px[q + 2] = (byte)(Clamp01(b) * 255f); t.Px[q + 3] = (byte)(Clamp01(a) * 255f);
        }

        // Foam seething round the hammer where it stands out of the water (kind 0); the water humping up pale over it
        // just before it breaks through (kind 1); the ring of foam thrown out when it does (kind 2).
        public static FeederTex HammerWater(int kind, int seed, bool scarred)
        {
            var t = NewTex(512, 256);
            for (int y = 0; y < t.H; y++)
                for (int x = 0; x < t.W; x++)
                {
                    float wx = ((x + 0.5f) / t.W - 0.5f) * FeederArt.HammerSpan * FoamSpanMul, wy = ((y + 0.5f) / t.H - 0.5f) * HamMeshThick * FoamThickMul;
                    float d = HamOut(wx, wy);                                    // outside: positive
                    if (scarred) d = Math.Max(d, StumpEdge(wy) - wx);            // the Scarred one's bar ends at its torn stump
                    float lace = Fbm(wx * 1.5f + seed * 17f, wy * 1.5f + seed * 5f), fine = Fbm(wx * 4.2f + seed * 3f, wy * 4.2f);
                    float a, r = 0.91f, g = 0.95f, b = 0.97f;
                    if (kind == 0)
                        a = S(-0.5f, 0.05f, d) * S(1.5f, 0.2f, d) * (S(0.38f, 0.6f, lace) * 0.8f + S(0.5f, 0.7f, fine) * 0.35f) + Bell(d - 0.05f, 0.1f) * 0.5f;
                    else if (kind == 1)
                    {
                        a = S(1.3f, -1.4f, d) * (0.72f + 0.28f * lace) * 0.9f + S(0.55f, 0.72f, fine) * S(0.9f, -0.6f, d) * 0.3f;
                        r = 0.62f; g = 0.79f; b = 0.84f;
                    }
                    else
                        a = Bell(d - 0.55f, 0.5f) * (S(0.3f, 0.55f, lace) * 0.9f + S(0.45f, 0.7f, fine) * 0.4f) * 1.1f;
                    float edge = Math.Min(Math.Min(x, t.W - 1 - x) / 10f, Math.Min(y, t.H - 1 - y) / 8f);
                    Put(t, x, y, r, g, b, a * Clamp01(edge));
                }
            return t;
        }

        // Foam along the neck's flanks (the body's strip, widened by FoamBodyMul).
        public static FeederTex BodyFoam(int seed)
        {
            var t = NewTex(384, 768);
            for (int y = 0; y < t.H; y++)
            {
                float along = 1f - (y + 0.5f) / t.H, s = FeederArt.BodyStart + along * (FeederArt.BrightEnd - FeederArt.BodyStart), half = FeederArt.WidthAt(s) * 0.5f;
                for (int x = 0; x < t.W; x++)
                {
                    float wx = ((x + 0.5f) / t.W - 0.5f) * 2f * half * FoamBodyMul, d = Math.Abs(wx) - half;
                    float lace = Fbm(wx * 1.5f + seed * 17f, s * 1.5f + seed * 5f), fine = Fbm(wx * 4.2f + seed * 3f, s * 4.2f);
                    float a = S(-0.55f, -0.15f, d) * S(Math.Min(0.9f, half * (FoamBodyMul - 1f)), 0f, d) * (S(0.4f, 0.62f, lace) * 0.7f + S(0.5f, 0.7f, fine) * 0.35f) + Bell(d + 0.2f, 0.1f) * 0.3f;
                    Put(t, x, y, 0.91f, 0.95f, 0.97f, a * S(0f, 0.04f, along));
                }
            }
            return t;
        }

        // Water sheeting off it as it comes up: over the hammer (the hammer's own strip), streaming off front and back.
        public static FeederTex HammerWash()
        {
            var t = NewTex(512, 256);
            for (int y = 0; y < t.H; y++)
                for (int x = 0; x < t.W; x++)
                {
                    float wx = ((x + 0.5f) / t.W - 0.5f) * FeederArt.HammerSpan, wy = ((y + 0.5f) / t.H - 0.5f) * HamMeshThick;
                    float d = -HamOut(wx, wy);
                    float streak = Fbm(wx * 5f, wy * 0.5f + 4f), lace = Fbm(wx * 1.2f + 9f, wy * 1.2f);
                    float a = S(-0.3f, 0.3f, d) * (0.55f + 0.28f * S(0.38f, 0.6f, streak) + 0.2f * S(0.45f, 0.7f, lace));
                    Put(t, x, y, 0.78f, 0.89f, 0.93f, a);
                }
            return t;
        }

        // ... and over the neck (the body's strip), streaming off both flanks.
        public static FeederTex BodyWash()
        {
            var t = NewTex(128, 512);
            for (int y = 0; y < t.H; y++)
            {
                float along = 1f - (y + 0.5f) / t.H;
                for (int x = 0; x < t.W; x++)
                {
                    float u = (x + 0.5f) / t.W, e = Math.Abs(u - 0.5f) * 2f;
                    float streak = Fbm(u * 2.2f, along * 110f), lace = Fbm(u * 6f + 9f, along * 22f);
                    float a = S(1f, 0.86f, e) * (0.55f + 0.28f * S(0.38f, 0.6f, streak) + 0.2f * S(0.45f, 0.7f, lace)) * S(0f, 0.04f, along);
                    Put(t, x, y, 0.78f, 0.89f, 0.93f, a);
                }
            }
            return t;
        }

        // A plume of spray thrown up: ragged white bursts and flying drops.
        public static FeederTex Spray(int seed)
        {
            var t = NewTex(256, 256);
            for (int y = 0; y < t.H; y++)
                for (int x = 0; x < t.W; x++)
                {
                    float dx = (x + 0.5f) / t.W * 2f - 1f, dy = (y + 0.5f) / t.H * 2f - 1f;
                    float r = (float)Math.Sqrt(dx * dx + dy * dy), th = (float)Math.Atan2(dy, dx);
                    float jet = Fbm(dx * 2.4f + seed * 9f, dy * 2.4f + seed * 4f) * 0.7f + Fbm(dx * 6f + seed * 3f, dy * 6f) * 0.3f, reach = 0.55f + 0.42f * Fbm(dx * 1.4f + seed * 3f + 20f, dy * 1.4f);
                    float body = S(reach, reach * 0.35f, r) * S(0.36f, 0.56f, jet);
                    float f1, f2;
                    LeviathanArt.Cell(dx * 9f + seed * 13f, dy * 9f, out f1, out f2);
                    float drops = S(0.2f, 0.08f, f1) * S(1f, 0.55f, r) * S(0.25f, 0.6f, r);
                    float core = S(0.5f, 0f, r) * (0.5f + 0.5f * Fbm(dx * 5f + seed, dy * 5f));
                    Put(t, x, y, 0.93f, 0.96f, 0.98f, Clamp01(body * 0.95f + drops * 0.8f + core * 0.7f) * S(1f, 0.9f, r));
                }
            return t;
        }

        // Water boiling up from below: a dark upwelling laced with foam, ragged at the rim (not a circle).
        public static FeederTex Boil(int seed)
        {
            var t = NewTex(256, 256);
            for (int y = 0; y < t.H; y++)
                for (int x = 0; x < t.W; x++)
                {
                    float dx = (x + 0.5f) / t.W * 2f - 1f, dy = (y + 0.5f) / t.H * 2f - 1f;
                    float r = (float)Math.Sqrt(dx * dx + dy * dy), th = (float)Math.Atan2(dy, dx);
                    float rim = 0.62f + 0.3f * Fbm(th * 1.6f + seed * 7f + 30f, 1f) + 0.08f * Fbm(th * 6f + seed, 3f);
                    float inside = S(rim, rim * 0.55f, r);
                    float lace = Fbm(dx * 4f + seed * 11f, dy * 4f + seed * 2f), fine = Fbm(dx * 11f + seed, dy * 11f);
                    float foam = S(0.42f, 0.6f, lace) * 0.8f + S(0.52f, 0.7f, fine) * 0.4f;
                    foam *= 0.45f + 0.55f * S(0.15f, 0.8f, r / Math.Max(0.05f, rim));          // more at the rim, a dark throat in the middle
                    float a = inside * Clamp01(0.5f + foam * 0.7f);
                    float w = Clamp01(foam);
                    Put(t, x, y, Lerp(0.02f, 0.9f, w), Lerp(0.06f, 0.95f, w), Lerp(0.09f, 0.97f, w), a * S(1f, 0.92f, r));
                }
            return t;
        }

        // ------------------------------------------------------------------ ships under way (ShipWake.cs)
        // A patch of foam left on the water: ragged, laced with holes.
        public static FeederTex ShipFoam(int seed)
        {
            var t = NewTex(128, 128);
            for (int y = 0; y < t.H; y++)
                for (int x = 0; x < t.W; x++)
                {
                    float dx = (x + 0.5f) / t.W * 2f - 1f, dy = (y + 0.5f) / t.H * 2f - 1f;
                    float r = (float)Math.Sqrt(dx * dx + dy * dy);
                    float rim = 0.6f + 0.36f * Fbm(dx * 1.6f + seed * 7f + 30f, dy * 1.6f + seed * 3f);
                    float lace = Fbm(dx * 3.2f + seed * 11f, dy * 3.2f + seed * 2f), fine = Fbm(dx * 9f + seed, dy * 9f);
                    float a = S(rim, rim * 0.4f, r) * (S(0.38f, 0.58f, lace) * 0.8f + S(0.5f, 0.7f, fine) * 0.4f);
                    Put(t, x, y, 0.9f, 0.95f, 0.97f, a * S(1f, 0.9f, r));
                }
            return t;
        }

        // The wave a bow pushes up: foam piled at the stem (u = 0.5, v = 0.8), curling off both bows and running back
        // and outward in a V that thins and breaks up toward its ends (v = 0). v runs the way the ship is going.
        public static FeederTex BowWave(int seed)
        {
            var t = NewTex(256, 256);
            for (int y = 0; y < t.H; y++)
                for (int x = 0; x < t.W; x++)
                {
                    float u = (x + 0.5f) / t.W * 2f - 1f, v = (y + 0.5f) / t.H, au = Math.Abs(u);
                    float lace = Fbm(u * 5f + seed * 11f, v * 5f + seed * 2f), fine = Fbm(u * 13f + seed, v * 13f);
                    float a = 0f;
                    if (v <= 0.8f)
                    {
                        float back = (0.8f - v) / 0.8f;                                   // 0 at the stem .. 1 at the ends of the V
                        float arm = 0.9f * (float)Math.Pow(back, 0.7);
                        float thick = 0.045f + 0.15f * back;
                        float crest = Bell(au - arm, thick) * (0.3f + 0.7f * S(0.32f, 0.58f, lace)) * (0.75f + 0.25f * S(0.4f, 0.65f, fine)) * S(1f, 0.5f, back);
                        float wash = S(arm, arm - thick * 2.5f, au) * S(arm - thick * 5f, arm - thick * 1.5f, au) * S(0.45f, 0.68f, fine) * 0.45f * (1f - back);
                        a = crest + wash;
                    }
                    a += Bell((float)Math.Sqrt(u * u * 6f + Sq(v - 0.81f) * 40f), 0.55f) * (0.6f + 0.4f * S(0.3f, 0.6f, fine));     // piled at the stem
                    float edge = Math.Min(Math.Min(x, t.W - 1 - x), Math.Min(y, t.H - 1 - y)) / 8f;
                    Put(t, x, y, 0.92f, 0.96f, 0.98f, Clamp01(a) * Clamp01(edge));
                }
            return t;
        }

        // A ripple: broken arcs of a crest with a dark trough inside it, never a whole clean circle.
        public static FeederTex Ripple()
        {
            var t = NewTex(256, 256);
            for (int y = 0; y < t.H; y++)
                for (int x = 0; x < t.W; x++)
                {
                    float dx = (x + 0.5f) / t.W * 2f - 1f, dy = (y + 0.5f) / t.H * 2f - 1f;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy), th = (float)Math.Atan2(dy, dx);
                    float wob = 0.05f * (Fbm(th * 1.5f + 11f, 0.5f) - 0.5f) * 2f;
                    float arcs = S(0.36f, 0.56f, Fbm(th * 1.9f + 50f, 4f)) * (0.7f + 0.3f * Fbm(dx * 6f, dy * 6f));
                    float crest = Bell(d - 0.9f - wob, 0.04f), trough = Bell(d - 0.81f - wob, 0.055f);
                    float a = Clamp01(crest * 0.9f * arcs + trough * 0.3f * arcs);
                    float w = crest / Math.Max(0.0001f, crest + trough * 0.4f);
                    Put(t, x, y, Lerp(0.03f, 0.82f, w), Lerp(0.08f, 0.9f, w), Lerp(0.11f, 0.94f, w), a);
                }
            return t;
        }
    }
}
