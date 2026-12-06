// The Beachcomber's look, as numbers and paint. Plain C# (no game or engine types), like LeviathanArt and FeederPaint:
// it runs on a background thread, and the same file compiles outside the game to look at the textures
// (Design\crab-preview).
//
// He is not one picture. He is a kit of rigid pieces that CrabDrawer puts together every frame, so that every joint
// can move: a carapace, eight legs of two pieces each, two arms, two claws (a big crusher on his right, a slimmer
// cutter on his left) each with a finger that opens, two eyes on stalks.
//
// Three shells, one animal:
//   old    - what he wears when he first comes: coral red going to cream at the rim, mottled, warty, spined along the
//            front edges, crusted with barnacles and weed, and decorated the way decorator crabs decorate themselves:
//            an anchor on a rope, a sea chest, a branch of coral, anemones.
//   fresh  - the shell he grows after casting the old one: the same animal, clean, bright and thin.
//   soft   - just out of a shell: pale salmon, smooth, wet and wrinkled. No armour at all.
// And his underside, for when he is on his back.
//
// Everything is painted in his own space, in cells: x across (his right is +), y along (his front is +). Every pixel
// has a height as well as a colour, and the heights are lit (LeviathanArt.Layer). Row 0 of every texture is the BACK
// of the piece (the root of a leg, the wrist of a claw), so a quad whose v runs along the piece shows it the right way.
using System;
using System.Collections.Generic;
using Layer = OpenSeas.LeviathanArt.Layer;
using V3 = OpenSeas.LeviathanArt.V3;

namespace OpenSeas
{
    // ------------------------------------------------------------------ his measurements (shared by the behaviour, the drawer and the paint)
    public static class CrabArt
    {
        // the carapace
        public const float HalfW = 5.3f, Front = 3.2f, Back = -4.0f;
        public const float MeshHalf = 6.1f, MeshS0 = -4.7f, MeshLen = 8.8f;      // its quad: 12.2 x 8.8
        public const float MeshMidY = MeshS0 + MeshLen * 0.5f;                   // where the quad's middle sits (y)
        // legs, right side (x is mirrored for the left): the hip on the shell's edge, and where the foot rests
        public static readonly float[] HipX = { 4.3f, 4.8f, 4.5f, 3.6f }, HipY = { 1.0f, -0.4f, -1.8f, -3.0f };
        public static readonly float[] FootX = { 8.8f, 9.6f, 8.9f, 6.8f }, FootY = { 1.9f, -0.7f, -3.3f, -5.8f };
        public const float LegUpper = 3.1f, LegLower = 3.6f, LegUpperW = 1.1f, LegLowerW = 0.9f, LegPad = 0.15f;
        // claws: 0 = his right (the crusher), 1 = his left (the cutter)
        public const float ShoulderX = 3.1f, ShoulderY = 2.5f, ArmLen = 2.6f, ArmW = 1.5f;
        public static readonly float[] ClawLen = { 5.6f, 4.6f }, ClawW = { 3.3f, 2.3f };
        public static readonly float[] FingerLen = { 3.2f, 2.7f }, FingerW = { 1.35f, 1.0f };
        public const float ClawPad = 0.25f, FingerPad = 0.15f;
        public const float HingeAlong = 0.45f, HingeSide = 0.21f;               // the finger's hinge: this far along the claw, this far out from its middle (x its width)
        public static readonly float[] RestTipX = { 1.5f, -1.9f }, RestTipY = { 6.6f, 6.0f };
        // eyes
        public const float EyeX = 1.05f, EyeY = 2.95f, StalkLen = 1.3f, EyeSize = 0.95f;
        // where the things he has taken are stuck on his back
        public static readonly float[] SlotX = { 0f, -2.9f, 2.7f, -1.3f, 1.4f, -3.3f, 3.4f, 0.2f, -1.7f, 1.9f, -0.4f, 0.9f };
        public static readonly float[] SlotY = { 1.4f, 0.6f, 0.9f, -0.3f, -0.5f, -1.4f, -1.2f, -2.4f, -2.7f, -2.8f, 0.5f, -1.5f };
        public static readonly float[] SlotTurn = { 12f, -30f, 25f, 70f, -55f, 140f, -110f, 180f, 200f, 160f, -15f, 95f };
        // lights along his back that come on when he dances
        public static readonly float[] LampX = { -3.4f, -1.9f, 0f, 1.9f, 3.4f, -2.6f, 0f, 2.6f, -1.2f, 1.2f };
        public static readonly float[] LampY = { 0.5f, 1.5f, 2.0f, 1.5f, 0.5f, -1.4f, -0.6f, -1.4f, -2.9f, -2.9f };

        static readonly float[] OY = { -4.0f, -3.7f, -3.0f, -2.0f, -0.8f, 0.3f, 1.1f, 1.9f, 2.6f, 3.2f };
        static readonly float[] OW = { 2.0f, 2.8f, 3.55f, 4.3f, 4.95f, 5.3f, 5.2f, 4.5f, 3.55f, 2.6f };

        // Half his shell's width at y (no spines): what his hitboxes and his footprint use.
        public static float HalfAt(float y)
        {
            if (y <= OY[0]) return OW[0];
            for (int i = 1; i < OY.Length; i++)
                if (y <= OY[i]) { float t = (y - OY[i - 1]) / (OY[i] - OY[i - 1]); t = t * t * (3f - 2f * t); return OW[i - 1] + (OW[i] - OW[i - 1]) * t; }
            return OW[OW.Length - 1];
        }

        public static bool InShell(float x, float y) { return y >= Back && y <= Front && Math.Abs(x) <= HalfAt(y); }
    }

    public class CrabSkin { public FeederTex shell, legUpper, legLower, arm, clawBig, clawSmall, fingerBig, fingerSmall; }

    public static class CrabPaint
    {
        public const int Old = 0, Fresh = 1, Soft = 2;

        static float S(float a, float b, float x) { return LeviathanArt.S(a, b, x); }
        static float Clamp01(float x) { return x < 0f ? 0f : x > 1f ? 1f : x; }
        static float Lerp(float a, float b, float t) { return LeviathanArt.Lerp(a, b, t); }
        static float Sin(float x) { return (float)Math.Sin(x); }
        static float Cos(float x) { return (float)Math.Cos(x); }
        static float Sq(float x) { return x * x; }
        static float Bell(float x, float w) { return LeviathanArt.Bell(x, w); }
        static float Fbm(float x, float y) { return LeviathanArt.Fbm(x, y); }
        static float Sqrt(float x) { return (float)Math.Sqrt(Math.Max(0f, x)); }

        // ------------------------------------------------------------------ colours
        class Pal { public V3 red, dark, rim, wart, joint, tip; public float gloss; }

        static Pal Colours(int skin)
        {
            var p = new Pal();
            if (skin == Soft)
            {
                p.red = new V3(0.93f, 0.60f, 0.52f); p.dark = new V3(0.80f, 0.42f, 0.40f); p.rim = new V3(0.98f, 0.86f, 0.76f);
                p.wart = new V3(0.99f, 0.80f, 0.72f); p.joint = new V3(0.99f, 0.90f, 0.84f); p.tip = new V3(0.62f, 0.36f, 0.36f); p.gloss = 1f;
            }
            else if (skin == Fresh)
            {
                p.red = new V3(0.88f, 0.27f, 0.10f); p.dark = new V3(0.60f, 0.12f, 0.07f); p.rim = new V3(0.99f, 0.72f, 0.40f);
                p.wart = new V3(1.0f, 0.80f, 0.55f); p.joint = new V3(0.97f, 0.85f, 0.66f); p.tip = new V3(0.10f, 0.06f, 0.06f); p.gloss = 0.8f;
            }
            else
            {
                p.red = new V3(0.72f, 0.21f, 0.10f); p.dark = new V3(0.42f, 0.10f, 0.08f); p.rim = new V3(0.93f, 0.63f, 0.38f);
                p.wart = new V3(0.96f, 0.76f, 0.55f); p.joint = new V3(0.90f, 0.78f, 0.60f); p.tip = new V3(0.09f, 0.06f, 0.06f); p.gloss = 0.45f;
            }
            return p;
        }

        // ------------------------------------------------------------------ the shell's outline
        // spines along the front edges
        static float Spines(float y)
        {
            float band = S(0.2f, 0.8f, y) * S(3.15f, 2.7f, y);
            float saw = Sin(y * 4.6f + 0.9f);
            return 0.42f * band * (saw > 0f ? saw * saw * saw : 0f);
        }
        // the front edge between the eyes: little teeth, and a notch for each eye
        static float FrontAt(float ax)
        {
            return CrabArt.Front + 0.13f * Math.Abs(Sin(ax * 3.3f + 1.57f)) * S(1.0f, 0.5f, ax) - 0.3f * Bell(ax - CrabArt.EyeX, 0.26f) - 0.22f * S(1.5f, 2.6f, ax);
        }
        // > 0 inside the shell: roughly how far in from its edge
        static float Inside(float x, float y)
        {
            float ax = Math.Abs(x);
            float side = (CrabArt.HalfAt(y) + Spines(y) - ax) * 0.8f;
            float d = Math.Min(side, Math.Min(y - CrabArt.Back, FrontAt(ax) - y));
            // the rear corners are round
            float cx = CrabArt.HalfAt(CrabArt.Back + 0.5f) - 0.55f, cy = CrabArt.Back + 0.75f;
            if (ax > cx && y < cy) d = Math.Min(d, 0.75f - Sqrt(Sq(ax - cx) + Sq(y - cy)));
            return d;
        }

        // every pixel of a rectangle (in cells) of a layer
        delegate void At(int i, float x, float y);
        static void Region(Layer L, float x0, float x1, float y0, float y1, At f)
        {
            int ja = (int)Math.Floor((y0 - L.S0) / L.cellS), jb = (int)Math.Ceiling((y1 - L.S0) / L.cellS);
            if (ja < 0) ja = 0; if (jb > L.H - 1) jb = L.H - 1;
            for (int j = ja; j <= jb; j++)
            {
                float half = L.rowHalf[j];
                int pa = (int)Math.Floor((x0 / half * 0.5f + 0.5f) * L.W), pb = (int)Math.Ceiling((x1 / half * 0.5f + 0.5f) * L.W);
                if (pa < 0) pa = 0; if (pb > L.W - 1) pb = L.W - 1;
                for (int px = pa; px <= pb; px++) f(j * L.W + px, L.X(px, j), L.rowS[j]);
            }
        }

        // ------------------------------------------------------------------ the carapace
        static Layer PaintShell(int skin)
        {
            var L = new Layer(1024, 736, CrabArt.MeshS0, CrabArt.MeshLen, delegate(float s) { return CrabArt.MeshHalf; });
            Pal p = Colours(skin);
            V3 sand = new V3(0.55f, 0.36f, 0.24f);
            bool soft = skin == Soft, old = skin == Old;
            for (int j = 0; j < L.H; j++)
            {
                float y = L.rowS[j];
                for (int px = 0; px < L.W; px++)
                {
                    int i = j * L.W + px;
                    float x = L.X(px, j), ax = Math.Abs(x);
                    L.Set(i, p.red);
                    float d = Inside(x, y);
                    if (d < -0.05f) continue;
                    // the dome, and the swellings a crab's back has: the two gill chambers, the stomach, the heart
                    float h = 0.95f * (1f - Sq(1f - Clamp01(d / 2.7f)));
                    h += 0.13f * Bell(Sqrt(Sq(ax - 2.7f) + Sq((y + 0.9f) * 0.8f)), 1.7f);
                    h += 0.10f * Bell(Sqrt(Sq(ax * 0.8f) + Sq(y - 1.3f)), 1.3f);
                    h += 0.08f * Bell(Sqrt(Sq(ax) + Sq(y + 1.5f)), 1.0f);
                    // colour: mottled red, the same on both sides, darker down the middle of each swelling, cream at the rim
                    float m = Fbm(ax * 0.55f + 3f, y * 0.55f + 11f), m2 = Fbm(ax * 1.7f + 20f, y * 1.7f);
                    V3 col = V3.Mix(p.red, p.dark, S(0.42f, 0.7f, m) * 0.85f);
                    col = V3.Mix(col, p.rim, S(0.62f, 0.86f, m2) * 0.35f);
                    col = col * (0.84f + 0.32f * Fbm(x * 3.1f, y * 3.1f));
                    col = V3.Mix(col, p.rim, S(0.75f, 0.05f, d) * 0.85f);
                    float sp = p.gloss * 0.55f;
                    if (!soft)
                    {
                        // warts: small, everywhere; pale on top
                        float f1, f2;
                        LeviathanArt.Cell(ax * 2.3f + 5f, y * 2.3f, out f1, out f2);
                        float wart = S(0.3f, 0.08f, f1) * S(0.25f, 0.9f, d) * (0.4f + 0.6f * S(0.3f, 0.7f, Fbm(ax * 0.9f + 40f, y * 0.9f)));
                        h += 0.05f * wart;
                        col = V3.Mix(col, p.wart, wart * 0.6f);
                        // the spines are pale and sharp
                        float spine = S(0.02f, 0.3f, ax - CrabArt.HalfAt(y) + 0.12f);
                        col = V3.Mix(col, p.wart, spine * 0.8f);
                        if (old)
                        {
                            // weed and slime in the low places and toward the back
                            float weed = S(0.5f, 0.74f, Fbm(x * 0.8f + 70f, y * 0.8f + 9f)) * S(1.4f, -2.5f, y) * S(0.1f, 0.6f, d);
                            col = V3.Mix(col, new V3(0.20f, 0.30f, 0.14f) * (0.7f + 0.6f * Fbm(x * 5f, y * 5f)), weed * 0.6f);
                            sp *= 1f - 0.6f * weed;
                            // pitted, chalky patches
                            float chalk = S(0.6f, 0.8f, Fbm(x * 1.3f + 11f, y * 1.3f + 60f)) * 0.3f;
                            col = V3.Mix(col, new V3(0.78f, 0.70f, 0.62f), chalk);
                        }
                    }
                    else
                    {
                        // wrinkled, like wet paper
                        float wr = Sin(y * 9f + 3f * Fbm(x * 1.2f, y * 1.2f) * 6.28f) * 0.5f + 0.5f;
                        h -= 0.035f * wr * S(0.2f, 1.2f, d);
                        col = col * (0.93f + 0.1f * wr);
                    }
                    L.Set(i, col); L.Hh[i] = h; L.Sp[i] = sp; L.A[i] = S(-0.02f, 0.07f, d);
                }
            }
            // the grooves of the back: a wide M behind the eyes, and a line each side of the heart
            float gk = soft ? 0.5f : 1f;
            for (int k = -1; k <= 1; k += 2)
            {
                Groove(L, new[] { 0f, 0.55f, 0.9f * k, 0.25f, 1.9f * k, 0.75f, 3.1f * k, 0.35f, 4.2f * k, 0.9f }, 0.13f, 0.09f * gk);
                Groove(L, new[] { 0.75f * k, 0.1f, 0.95f * k, -1.2f, 0.6f * k, -2.5f, 1.1f * k, -3.5f }, 0.11f, 0.07f * gk);
                Groove(L, new[] { 1.6f * k, 2.9f, 1.75f * k, 2.0f, 1.2f * k, 1.2f }, 0.09f, 0.05f * gk);
            }
            if (!soft)
            {
                // bosses: a row over each gill chamber and three down the middle
                V3 boss = p.wart;
                for (int k = -1; k <= 1; k += 2)
                {
                    LeviathanArt.Bump(L, 1.9f * k, -0.3f, 0.34f, 0.13f, boss, 0.55f);
                    LeviathanArt.Bump(L, 2.9f * k, -0.75f, 0.38f, 0.15f, boss, 0.55f);
                    LeviathanArt.Bump(L, 3.9f * k, -0.5f, 0.3f, 0.12f, boss, 0.55f);
                    LeviathanArt.Bump(L, 2.3f * k, 1.55f, 0.3f, 0.11f, boss, 0.5f);
                    LeviathanArt.Bump(L, 3.2f * k, -2.2f, 0.28f, 0.1f, boss, 0.5f);
                }
                LeviathanArt.Bump(L, 0f, 1.75f, 0.36f, 0.12f, boss, 0.5f);
                LeviathanArt.Bump(L, 0f, -0.35f, 0.3f, 0.1f, boss, 0.5f);
                LeviathanArt.Bump(L, 0f, -1.55f, 0.34f, 0.12f, boss, 0.5f);
            }
            if (old) Decorate(L);
            return L;
        }

        static void Groove(Layer L, float[] pts, float width, float depth)
        {
            L.Curve(pts, delegate(float t) { return width * (0.4f + 0.6f * Sin((float)Math.PI * t)); }, 6);
            L.End(delegate(int i, float dn, float t) { float k = 1f - dn * dn; L.Hh[i] -= depth * k; L.Mul(i, 1f - 0.32f * k); });
        }

        // What he has stuck on himself over the years (the old shell only).
        static void Decorate(Layer L)
        {
            var rnd = new Random(52011);
            // barnacles, in drifts
            float[] bx = { -4.1f, -3.5f, 3.9f, 3.1f, -1.0f, 0.9f, -2.2f, 4.4f, -4.5f, 1.8f, -0.3f, 2.8f };
            float[] by = { 0.2f, -2.4f, -0.2f, -2.9f, -3.4f, -3.3f, 2.0f, 0.9f, 1.0f, 2.3f, 2.6f, 0.4f };
            for (int k = 0; k < bx.Length; k++)
                for (int q = 0; q < 7; q++)
                {
                    double a = rnd.NextDouble() * Math.PI * 2, r = Math.Sqrt(rnd.NextDouble()) * 0.55;
                    float x = bx[k] + (float)(Math.Cos(a) * r), y = by[k] + (float)(Math.Sin(a) * r);
                    if (Inside(x, y) < 0.3f) continue;
                    LeviathanArt.Barnacle(L, x, y, 0.09f + (float)rnd.NextDouble() * 0.11f);
                }
            // anemones: a ring of tentacles round a dark mouth
            Anemone(L, -1.55f, 0.95f, 0.5f, new V3(0.95f, 0.50f, 0.62f));
            Anemone(L, 3.75f, -1.45f, 0.42f, new V3(0.96f, 0.80f, 0.42f));
            Anemone(L, -0.2f, -2.75f, 0.46f, new V3(0.72f, 0.56f, 0.92f));
            Anemone(L, 1.35f, 0.75f, 0.34f, new V3(0.95f, 0.50f, 0.62f));
            // a branch of white coral
            Coral(L, rnd, -3.55f, -0.95f, 2.2f, 1.25f, 0.12f, 3);
            Coral(L, rnd, -3.55f, -0.95f, 1.2f, 1.0f, 0.1f, 2);
            Coral(L, rnd, -3.55f, -0.95f, 3.3f, 0.9f, 0.1f, 2);
            // a ship's anchor, and the rope that holds it on
            V3 iron = new V3(0.17f, 0.16f, 0.17f), rust = new V3(0.36f, 0.19f, 0.10f);
            LeviathanArt.Px ironPx = delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.75f, dn);
                V3 c = V3.Mix(iron, rust, S(0.4f, 0.75f, Fbm(L.R[i] * 31f + t * 9f, t * 13f + dn)) * 0.8f) * (1.05f - 0.35f * dn);
                L.Mix(i, c, k);
                L.Hh[i] = Lerp(L.Hh[i], L.Hh[i] + 0.2f * (1f - dn * dn) + 0.05f, k);
                L.Sp[i] = 0.5f;
            };
            float ax0 = 1.3f, ay0 = -1.05f;                  // the ring end
            L.Seg(ax0, ay0, 0.13f, ax0 + 1.55f, ay0 - 1.9f, 0.15f, 0f, 1f);                                  // shank
            L.Seg(ax0 - 0.35f, ay0 - 0.75f, 0.1f, ax0 + 0.95f, ay0 + 0.3f, 0.1f, 0f, 1f);                     // stock
            L.Curve(new[] { ax0 + 0.35f, ay0 - 2.0f, ax0 + 0.85f, ay0 - 2.45f, ax0 + 1.6f, ay0 - 2.05f, ax0 + 2.25f, ay0 - 1.3f, ax0 + 2.35f, ay0 - 0.75f },
                delegate(float t) { return 0.14f + 0.07f * Bell(t - 0.5f, 0.3f); }, 6);                      // arms
            L.End(ironPx);
            L.Seg(ax0 + 0.2f, ay0 - 2.2f, 0.24f, ax0 + 0.42f, ay0 - 1.75f, 0.03f, 0f, 1f);                    // flukes
            L.Seg(ax0 + 2.5f, ay0 - 0.95f, 0.24f, ax0 + 2.2f, ay0 - 0.55f, 0.03f, 0f, 1f);
            L.End(ironPx);
            Ring(L, ax0 - 0.14f, ay0 + 0.2f, 0.26f, 0.07f, iron, 0.22f);
            V3 rope = new V3(0.62f, 0.52f, 0.34f);
            L.Curve(new[] { ax0 - 0.2f, ay0 + 0.4f, ax0 - 0.9f, ay0 + 1.1f, ax0 - 0.4f, ay0 + 1.8f, ax0 + 0.6f, ay0 + 1.5f, ax0 + 0.9f, ay0 + 0.5f, ax0 + 1.0f, ay0 - 0.9f, ax0 + 2.6f, ay0 - 0.2f, ax0 + 3.3f, ay0 + 0.6f },
                delegate(float t) { return 0.065f; }, 10);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.6f, dn);
                L.Mix(i, rope * (0.75f + 0.4f * (0.5f + 0.5f * Sin(t * 260f))) * (1f - 0.3f * dn), k);
                L.Hh[i] += 0.07f * (1f - dn * dn) * k;
                L.Sp[i] = 0.1f;
            });
            // a sea chest, lashed down
            Chest(L, -2.35f, -2.15f, 0.95f, 0.66f, -0.42f);
        }

        static void Ring(Layer L, float cx, float cy, float r, float w, V3 col, float height)
        {
            Region(L, cx - r - w, cx + r + w, cy - r - w, cy + r + w, delegate(int i, float x, float y)
            {
                float d = Math.Abs(Sqrt(Sq(x - cx) + Sq(y - cy)) - r) / w;
                if (d >= 1f) return;
                float k = S(1f, 0.7f, d);
                L.Mix(i, col * (1.1f - 0.3f * d), k);
                L.Hh[i] += height * (1f - d * d) * k;
                L.Sp[i] = 0.5f;
            });
        }

        static void Anemone(Layer L, float cx, float cy, float r, V3 col)
        {
            Region(L, cx - r, cx + r, cy - r, cy + r, delegate(int i, float x, float y)
            {
                float dx = x - cx, dy = y - cy, d = Sqrt(dx * dx + dy * dy) / r;
                if (d >= 1f) return;
                float a = (float)Math.Atan2(dy, dx);
                float tent = 0.5f + 0.5f * Cos(a * 13f + d * 2.5f);
                float reach = 0.62f + 0.38f * tent;
                if (d > reach) return;
                float k = S(reach, reach - 0.14f, d);
                V3 c = V3.Mix(col * 0.55f, col, S(0.25f, 0.9f, d)) * (0.8f + 0.35f * tent);
                c = V3.Mix(c, new V3(0.16f, 0.07f, 0.1f), S(0.3f, 0.12f, d));
                L.Mix(i, c, k);
                L.Hh[i] += (0.16f * S(0.05f, 0.5f, d) * (0.6f + 0.4f * tent) - 0.04f * S(0.3f, 0f, d)) * k;
                L.Sp[i] = 0.9f;
            });
        }

        static void Coral(Layer L, Random rnd, float x, float y, float ang, float len, float r, int depth)
        {
            V3 bone = new V3(0.93f, 0.90f, 0.84f), pink = new V3(0.95f, 0.66f, 0.62f);
            float ex = x + Cos(ang) * len, ey = y + Sin(ang) * len;
            L.Seg(x, y, r, ex, ey, r * 0.72f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.7f, dn);
                L.Mix(i, V3.Mix(bone, pink, t * 0.6f) * (1.05f - 0.3f * dn), k);
                L.Hh[i] += 0.2f * (1f - dn * dn) * k;
                L.Sp[i] = 0.3f;
            });
            if (depth <= 0) return;
            Coral(L, rnd, ex, ey, ang + 0.45f + (float)rnd.NextDouble() * 0.4f, len * 0.62f, r * 0.72f, depth - 1);
            Coral(L, rnd, ex, ey, ang - 0.45f - (float)rnd.NextDouble() * 0.4f, len * 0.62f, r * 0.72f, depth - 1);
        }

        static void Chest(Layer L, float cx, float cy, float hw, float hh, float ang)
        {
            float ca = Cos(ang), sa = Sin(ang), pad = hw + hh;
            V3 wood = new V3(0.36f, 0.22f, 0.12f), brass = new V3(0.80f, 0.62f, 0.22f), dark = new V3(0.12f, 0.07f, 0.04f);
            Region(L, cx - pad, cx + pad, cy - pad, cy + pad, delegate(int i, float x, float y)
            {
                float u = (x - cx) * ca + (y - cy) * sa, v = -(x - cx) * sa + (y - cy) * ca;
                float d = Math.Min(hw - Math.Abs(u), hh - Math.Abs(v));
                if (d < 0f) return;
                float k = S(0f, 0.05f, d);
                float plank = Bell((v / hh * 2.5f) - (float)Math.Round(v / hh * 2.5f), 0.1f);
                V3 c = wood * (0.8f + 0.4f * Fbm(u * 9f, v * 2.5f)) * (1f - 0.45f * plank);
                float band = Math.Max(S(0.14f, 0.09f, Math.Abs(Math.Abs(u) - hw * 0.62f)), S(0.1f, 0.06f, d));
                c = V3.Mix(c, brass * (0.75f + 0.5f * Fbm(u * 14f, v * 14f)), band);
                float lockD = Math.Max(Math.Abs(u) / 0.13f, Math.Abs(v + hh * 0.78f) / 0.16f);
                c = V3.Mix(c, dark, S(1f, 0.7f, lockD));
                L.Mix(i, c, k);
                L.Hh[i] = Lerp(L.Hh[i], L.Hh[i] + 0.34f * S(0f, 0.16f, d) + 0.05f * (1f - Sq(v / hh)) + 0.03f * band, k);
                L.Sp[i] = Lerp(0.15f, 0.9f, band);
            });
            // the lashing
            V3 rope = new V3(0.62f, 0.52f, 0.34f);
            for (int q = -1; q <= 1; q += 2)
            {
                float u = hw * 0.25f * q;
                L.Seg(cx + u * ca - (hh + 0.45f) * -sa, cy + u * sa - (hh + 0.45f) * ca, 0.055f, cx + u * ca + (hh + 0.45f) * -sa, cy + u * sa + (hh + 0.45f) * ca, 0.055f, 0f, 1f);
            }
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.6f, dn);
                L.Mix(i, rope * (0.75f + 0.4f * (0.5f + 0.5f * Sin(t * 90f))), k);
                L.Hh[i] += 0.05f * (1f - dn * dn) * k;
            });
        }

        // ------------------------------------------------------------------ his underside
        static Layer PaintBelly()
        {
            var L = new Layer(1024, 736, CrabArt.MeshS0, CrabArt.MeshLen, delegate(float s) { return CrabArt.MeshHalf; });
            V3 cream = new V3(0.88f, 0.80f, 0.64f), shade = new V3(0.66f, 0.52f, 0.38f), red = new V3(0.72f, 0.26f, 0.14f), dark = new V3(0.2f, 0.1f, 0.08f);
            for (int j = 0; j < L.H; j++)
            {
                float y = L.rowS[j];
                for (int px = 0; px < L.W; px++)
                {
                    int i = j * L.W + px;
                    float x = L.X(px, j), ax = Math.Abs(x);
                    L.Set(i, cream);
                    float d = Inside(x, -y - 0.8f);           // on his back his front is behind him: the outline, turned over
                    if (d < -0.05f) continue;
                    float yy = -y - 0.8f;
                    float h = 0.55f * (1f - Sq(1f - Clamp01(d / 2.2f)));
                    V3 col = cream * (0.86f + 0.26f * Fbm(x * 2.2f, y * 2.2f));
                    col = V3.Mix(col, red, S(0.9f, 0.1f, d) * 0.75f);
                    // the breastplates: lines running in to the middle from between the legs
                    float seg = Bell(Sin((yy + 0.3f * ax) * 2.6f + 0.4f), 0.16f) * S(0.4f, 1.4f, ax) * S(3.0f, -3.4f, yy);
                    col = V3.Mix(col, shade, seg * 0.7f); h -= 0.05f * seg;
                    // the tail flap, folded under: a long triangle in bands
                    float flapHalf = 1.25f * S(1.2f, -3.9f, yy) + 0.12f;
                    float inFlap = S(0.08f, -0.05f, ax - flapHalf) * S(1.35f, 1.1f, yy);
                    float fb = Bell(Sin(yy * 5.2f), 0.2f);
                    col = V3.Mix(col, V3.Mix(cream * 1.06f, shade, fb * 0.6f), inFlap);
                    h += 0.09f * inFlap - 0.03f * fb * inFlap;
                    col = V3.Mix(col, shade, Bell(ax - flapHalf, 0.07f) * S(1.3f, 1.0f, yy) * 0.8f);
                    // the mouthparts: two plates that close like doors
                    float mouth = S(0.1f, -0.05f, Math.Max(ax - 1.05f, Math.Max(1.5f - yy, yy - 2.95f)));
                    col = V3.Mix(col, V3.Mix(red, cream, 0.35f) * (0.8f + 0.3f * Fbm(x * 6f, y * 6f)), mouth * 0.9f);
                    col = V3.Mix(col, dark, Bell(ax, 0.05f) * mouth);
                    h += 0.06f * mouth;
                    // the sockets of the legs
                    for (int k = 0; k < 4; k++)
                    {
                        float sd = Sqrt(Sq(ax - (CrabArt.HipX[k] - 0.75f)) + Sq(yy - CrabArt.HipY[k])) / 0.5f;
                        col = V3.Mix(col, dark, S(1f, 0.5f, sd) * 0.75f); h -= 0.08f * S(1f, 0.3f, sd);
                    }
                    L.Set(i, col); L.Hh[i] = h; L.Sp[i] = 0.5f; L.A[i] = S(-0.02f, 0.07f, d);
                }
            }
            return L;
        }

        // ------------------------------------------------------------------ a leg: the thick upper piece, and the lower one that ends in a point
        static Layer PaintLeg(bool lower, int skin)
        {
            Pal p = Colours(skin);
            float len = lower ? CrabArt.LegLower : CrabArt.LegUpper, w = lower ? CrabArt.LegLowerW : CrabArt.LegUpperW;
            var L = new Layer(lower ? 112 : 128, 448, -CrabArt.LegPad, len + 2f * CrabArt.LegPad, delegate(float s) { return w * 0.5f; });
            if (!lower) L.Seg(0f, 0.1f, 0.3f, 0f, len * 0.5f, 0.41f, 0f, 0.5f);
            if (!lower) L.Seg(0f, len * 0.5f, 0.41f, 0f, len - 0.08f, 0.33f, 0.5f, 1f);
            if (lower) L.Seg(0f, 0.08f, 0.33f, 0f, len * 0.45f, 0.28f, 0f, 0.45f);
            if (lower) L.Seg(0f, len * 0.45f, 0.28f, 0.04f, len, 0.035f, 0.45f, 1f);
            bool soft = skin == Soft;
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.82f, dn);
                float m = Fbm(t * 5f + (lower ? 9f : 2f), dn * 1.5f);
                V3 c = V3.Mix(p.red, p.dark, S(0.4f, 0.7f, m) * 0.8f) * (0.85f + 0.3f * Fbm(t * 40f, dn * 6f));
                c = V3.Mix(c, p.rim, S(0.55f, 1f, dn) * 0.45f);
                // pale bands at the joints, a pale stripe before the point
                float joint = S(0.1f, 0.02f, t) + S(0.9f, 0.985f, t) * (lower ? 0f : 1f);
                c = V3.Mix(c, p.joint, joint * 0.85f);
                if (lower)
                {
                    c = V3.Mix(c, p.rim, Bell(t - 0.5f, 0.05f) * 0.6f);
                    c = V3.Mix(c, p.tip, S(0.74f, 0.9f, t));
                }
                else if (!soft)
                {
                    // a comb of little spines along it
                    float comb = Bell(Sin(t * 30f), 0.25f) * S(0.5f, 0.85f, dn) * S(0.15f, 0.3f, t) * S(0.92f, 0.8f, t);
                    c = V3.Mix(c, p.wart, comb * 0.7f);
                }
                L.Set(i, c);
                L.Hh[i] = 0.34f * Sqrt(1f - dn * dn) * (lower ? 1f - 0.6f * t : 1f);
                L.Sp[i] = p.gloss * 0.7f;
                L.A[i] = k;
            });
            return L;
        }

        // the upper arm of a claw: a leg's upper piece, thicker, with a row of teeth along its front
        static Layer PaintArm(int skin)
        {
            Pal p = Colours(skin);
            float len = CrabArt.ArmLen, w = CrabArt.ArmW;
            var L = new Layer(160, 384, -CrabArt.LegPad, len + 2f * CrabArt.LegPad, delegate(float s) { return w * 0.5f; });
            L.Seg(0f, 0.15f, 0.42f, 0f, len * 0.55f, 0.6f, 0f, 0.55f);
            L.Seg(0f, len * 0.55f, 0.6f, 0f, len - 0.1f, 0.5f, 0.55f, 1f);
            bool soft = skin == Soft;
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.84f, dn);
                V3 c = V3.Mix(p.red, p.dark, S(0.4f, 0.7f, Fbm(t * 4f + 30f, dn * 2f)) * 0.8f) * (0.85f + 0.3f * Fbm(t * 30f, dn * 7f));
                c = V3.Mix(c, p.rim, S(0.55f, 1f, dn) * 0.5f);
                c = V3.Mix(c, p.joint, (S(0.1f, 0.02f, t) + S(0.9f, 0.985f, t)) * 0.85f);
                if (!soft) c = V3.Mix(c, p.wart, Bell(Sin(t * 22f), 0.3f) * S(0.5f, 0.85f, dn) * S(0.15f, 0.3f, t) * S(0.92f, 0.8f, t) * 0.7f);
                L.Set(i, c);
                L.Hh[i] = 0.45f * Sqrt(1f - dn * dn);
                L.Sp[i] = p.gloss * 0.7f;
                L.A[i] = k;
            });
            return L;
        }

        // ------------------------------------------------------------------ a claw: the wrist, the swollen hand, and the finger that does not move.
        // Painted for his right side: the fixed finger lies toward his middle (low x), the moving one hinges on the outside.
        static Layer PaintClaw(int which, int skin)
        {
            Pal p = Colours(skin);
            float len = CrabArt.ClawLen[which], w = CrabArt.ClawW[which];
            bool big = which == 0, soft = skin == Soft;
            var L = new Layer(big ? 448 : 352, big ? 704 : 640, -CrabArt.ClawPad, len + 2f * CrabArt.ClawPad, delegate(float s) { return w * 0.5f + CrabArt.ClawPad; });
            // the wrist and the hand
            L.Seg(0f, 0.22f * w, 0.26f * w, 0.02f * w, 0.24f * len, 0.44f * w, 0f, 0.3f);
            L.Seg(0.02f * w, 0.24f * len, 0.44f * w, 0.0f, 0.42f * len, 0.47f * w, 0.3f, 0.6f);
            L.Seg(0.0f, 0.42f * len, 0.47f * w, -0.06f * w, 0.53f * len, 0.36f * w, 0.6f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.86f, dn);
                float m = Fbm(t * 3.5f + (big ? 0f : 17f), dn * 2.2f + L.R.Length * 0f);
                V3 c = V3.Mix(p.red, p.dark, S(0.42f, 0.72f, m) * 0.85f) * (0.86f + 0.28f * Fbm(t * 26f, dn * 9f));
                c = V3.Mix(c, p.rim, S(0.5f, 1f, dn) * 0.6f);
                c = V3.Mix(c, p.joint, S(0.12f, 0.03f, t) * 0.8f);
                L.Set(i, c);
                L.Hh[i] = (big ? 0.85f : 0.6f) * Sqrt(1f - dn * dn) * (0.6f + 0.4f * S(0f, 0.35f, t));
                L.Sp[i] = p.gloss * 0.75f;
                L.A[i] = k;
            });
            // the fixed finger, curving out to a dark point
            float[] f = { -0.2f * w, 0.5f * len, -0.3f * w, 0.66f * len, -0.27f * w, 0.84f * len, -0.1f * w, len - 0.04f };
            L.Curve(f, delegate(float t) { return w * Lerp(0.27f, 0.045f, (float)Math.Pow(t, 0.85)); }, 8);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.84f, dn);
                V3 c = V3.Mix(p.red, p.rim, 0.25f + 0.3f * dn) * (0.9f + 0.2f * Fbm(t * 20f, dn * 5f));
                c = V3.Mix(c, p.tip, S(0.55f, 0.82f, t));
                float hh = (big ? 0.5f : 0.36f) * Sqrt(1f - dn * dn) * (1f - 0.55f * t);
                if (k > L.A[i]) { L.Set(i, c); L.Hh[i] = hh; L.A[i] = k; }
                else { L.Mix(i, c, k * S(0.05f, 0.3f, t)); L.Hh[i] = Math.Max(L.Hh[i], hh); }
                L.Sp[i] = p.gloss * 0.9f;
            });
            if (!soft)
            {
                var rnd = new Random(big ? 901 : 902);
                // warts on the hand
                for (int q = 0; q < (big ? 26 : 14); q++)
                {
                    float x = ((float)rnd.NextDouble() - 0.5f) * 0.75f * w, s = (0.12f + 0.4f * (float)rnd.NextDouble()) * len;
                    LeviathanArt.Bump(L, x, s, 0.07f + 0.07f * (float)rnd.NextDouble(), 0.06f, p.wart, 0.6f);
                }
                // crushing teeth along the fixed finger's inner edge (the big claw's are blunt molars, the cutter's a fine saw)
                int n = big ? 5 : 9;
                for (int q = 0; q < n; q++)
                {
                    float t = 0.1f + 0.75f * q / (n - 1f);
                    float cx = Lerp(-0.2f * w, -0.1f * w, t) - 0.08f * w * Sin((float)Math.PI * t) + w * Lerp(0.2f, 0.06f, t);
                    float cs = Lerp(0.52f * len, len - 0.15f, t);
                    LeviathanArt.Bump(L, cx, cs, (big ? 0.2f : 0.1f) * (1f - 0.4f * t), big ? 0.14f : 0.08f, new V3(0.96f, 0.92f, 0.8f), 0.9f);
                }
            }
            return L;
        }

        // the finger that moves: root at s = 0, curving in to a dark point. Painted for his right claw (it closes toward low x).
        static Layer PaintFinger(int which, int skin)
        {
            Pal p = Colours(skin);
            float len = CrabArt.FingerLen[which], w = CrabArt.FingerW[which];
            bool big = which == 0, soft = skin == Soft;
            var L = new Layer(big ? 192 : 160, big ? 448 : 400, -CrabArt.FingerPad, len + 2f * CrabArt.FingerPad, delegate(float s) { return w * 0.5f + CrabArt.FingerPad; });
            float[] f = { 0f, 0.12f, 0.16f * w, 0.36f * len, 0.12f * w, 0.7f * len, -0.16f * w, len - 0.04f };
            L.Curve(f, delegate(float t) { return w * Lerp(0.42f, 0.06f, (float)Math.Pow(t, 0.8)); }, 8);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.84f, dn);
                V3 c = V3.Mix(p.red, p.dark, S(0.4f, 0.7f, Fbm(t * 5f + 60f, dn * 2f)) * 0.7f) * (0.88f + 0.24f * Fbm(t * 22f, dn * 6f));
                c = V3.Mix(c, p.rim, S(0.5f, 1f, dn) * 0.5f);
                c = V3.Mix(c, p.joint, S(0.1f, 0.02f, t) * 0.8f);
                c = V3.Mix(c, p.tip, S(0.55f, 0.82f, t));
                L.Set(i, c);
                L.Hh[i] = (big ? 0.55f : 0.4f) * Sqrt(1f - dn * dn) * (1f - 0.5f * t);
                L.Sp[i] = p.gloss * 0.9f;
                L.A[i] = k;
            });
            if (!soft)
            {
                int n = big ? 4 : 8;
                for (int q = 0; q < n; q++)
                {
                    float t = 0.2f + 0.65f * q / (n - 1f);
                    float cx = Lerp(0.12f * w, -0.14f * w, t * t) - w * Lerp(0.3f, 0.08f, t);
                    LeviathanArt.Bump(L, cx, t * len, (big ? 0.17f : 0.085f) * (1f - 0.4f * t), big ? 0.12f : 0.07f, new V3(0.96f, 0.92f, 0.8f), 0.9f);
                }
            }
            return L;
        }

        // ------------------------------------------------------------------ small things
        // an eye: a black bead, wet, in an amber ring
        public static FeederTex Eye()
        {
            var L = new Layer(96, 96, -0.5f, 1f, delegate(float s) { return 0.5f; });
            L.Disk(0f, 0f, 0.46f, delegate(int i, float dn, float t)
            {
                V3 c = V3.Mix(new V3(0.02f, 0.02f, 0.03f), new V3(0.85f, 0.52f, 0.12f), S(0.7f, 0.92f, dn));
                c = V3.Mix(c, new V3(0.2f, 0.08f, 0.03f), S(0.9f, 1f, dn));
                L.Set(i, c);
                L.Hh[i] = 0.42f * Sqrt(1f - dn * dn);
                L.Sp[i] = 1f;
                L.A[i] = S(1f, 0.9f, dn);
            });
            FeederTex t2 = L.Done(false, 0, -1, null);
            // one bright point, always in the same place: a wet eye
            for (int y = 0; y < 96; y++)
                for (int x = 0; x < 96; x++)
                {
                    float d = Sqrt(Sq(x - 38f) + Sq(y - 60f)) / 7f;
                    if (d >= 1f) continue;
                    int q = (y * 96 + x) * 4;
                    float k = (1f - d) * 0.95f;
                    t2.Px[q] = (byte)(t2.Px[q] + (255 - t2.Px[q]) * k); t2.Px[q + 1] = (byte)(t2.Px[q + 1] + (255 - t2.Px[q + 1]) * k); t2.Px[q + 2] = (byte)(t2.Px[q + 2] + (250 - t2.Px[q + 2]) * k);
                }
            return t2;
        }

        public static FeederTex Stalk(int skin)
        {
            Pal p = Colours(skin);
            var L = new Layer(48, 128, -0.1f, CrabArt.StalkLen + 0.2f, delegate(float s) { return 0.3f; });
            L.Seg(0f, 0.05f, 0.2f, 0f, CrabArt.StalkLen, 0.14f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                L.Set(i, V3.Mix(p.rim, p.red, 0.35f + 0.3f * dn) * (0.9f + 0.2f * Bell(Sin(t * 16f), 0.4f)));
                L.Hh[i] = 0.16f * Sqrt(1f - dn * dn);
                L.Sp[i] = 0.8f;
                L.A[i] = S(1f, 0.8f, dn);
            });
            return L.Done(false, 0, -1, null);
        }

        // One of the small crabs that come ashore with him to dance: claws up.
        public static FeederTex Crabling(int tone)
        {
            var L = new Layer(192, 176, -1.1f, 2.2f, delegate(float s) { return 1.2f; });
            V3 red = tone == 0 ? new V3(0.90f, 0.36f, 0.12f) : tone == 1 ? new V3(0.82f, 0.22f, 0.16f) : new V3(0.95f, 0.55f, 0.18f);
            V3 rim = new V3(1f, 0.82f, 0.55f), tip = new V3(0.12f, 0.07f, 0.06f);
            // legs
            for (int k = -1; k <= 1; k += 2)
                for (int q = 0; q < 4; q++)
                {
                    float a = (20f - q * 26f) * (float)Math.PI / 180f;
                    float hx = 0.34f * k, hy = 0.12f - q * 0.13f;
                    float kx = hx + Cos(a) * 0.36f * k, ky = hy + Sin(a) * 0.36f;
                    float fx = kx + Cos(a - 0.9f) * 0.32f * k, fy = ky + Sin(a - 0.9f) * 0.32f;
                    L.Seg(hx, hy, 0.06f, kx, ky, 0.05f, 0f, 0.5f);
                    L.Seg(kx, ky, 0.05f, fx, fy, 0.015f, 0.5f, 1f);
                }
            L.End(delegate(int i, float dn, float t)
            {
                L.Set(i, V3.Mix(red * 0.85f, tip, S(0.75f, 1f, t)));
                L.Hh[i] = 0.05f * Sqrt(1f - dn * dn); L.Sp[i] = 0.5f; L.A[i] = S(1f, 0.7f, dn);
            });
            // arms and claws, raised
            for (int k = -1; k <= 1; k += 2)
            {
                L.Seg(0.3f * k, 0.25f, 0.07f, 0.55f * k, 0.55f, 0.07f, 0f, 0.3f);
                L.Seg(0.55f * k, 0.55f, 0.1f, 0.5f * k, 0.86f, 0.13f, 0.3f, 0.75f);
                L.Seg(0.5f * k, 0.86f, 0.1f, 0.4f * k, 1.02f, 0.02f, 0.75f, 1f);
                L.Seg(0.56f * k, 0.9f, 0.05f, 0.62f * k, 1.04f, 0.015f, 0.8f, 1f);
            }
            L.End(delegate(int i, float dn, float t)
            {
                V3 c = V3.Mix(red, rim, 0.3f * dn);
                c = V3.Mix(c, tip, S(0.86f, 1f, t));
                L.Set(i, c);
                L.Hh[i] = 0.09f * Sqrt(1f - dn * dn); L.Sp[i] = 0.7f; L.A[i] = S(1f, 0.75f, dn);
            });
            // the body
            L.Seg(-0.2f, 0.02f, 0.3f, 0.2f, 0.02f, 0.3f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                V3 c = V3.Mix(red, rim, S(0.6f, 1f, dn) * 0.6f) * (0.85f + 0.3f * Fbm(t * 9f, dn * 5f));
                L.Set(i, c);
                L.Hh[i] = 0.2f * Sqrt(1f - dn * dn); L.Sp[i] = 0.7f; L.A[i] = S(1f, 0.82f, dn);
            });
            // eyes
            for (int k = -1; k <= 1; k += 2)
                L.Disk(0.12f * k, 0.36f, 0.05f, delegate(int i, float dn, float t) { L.Set(i, new V3(0.03f, 0.03f, 0.04f)); L.Hh[i] = 0.25f; L.Sp[i] = 1f; L.A[i] = 1f; });
            return L.Done(false, 0, -1, null);
        }

        // A bubble: a thin bright skin, a faint fill, a glint.
        public static FeederTex Bubble()
        {
            const int N = 128;
            var t = new FeederTex { W = N, H = N, Px = new byte[N * N * 4] };
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float dx = (x + 0.5f) / N * 2f - 1f, dy = (y + 0.5f) / N * 2f - 1f, d = Sqrt(dx * dx + dy * dy);
                    float skin = Bell(d - 0.86f, 0.07f), fill = S(0.9f, 0.3f, d) * 0.16f;
                    float glint = Bell(Sqrt(Sq(dx + 0.36f) + Sq(dy - 0.4f)), 0.16f) + 0.5f * Bell(Sqrt(Sq(dx - 0.42f) + Sq(dy + 0.46f)), 0.09f);
                    float a = Clamp01(skin * 0.85f + fill + glint * 0.9f) * S(1f, 0.93f, d);
                    int q = (y * N + x) * 4;
                    t.Px[q] = (byte)(200 + 55 * Clamp01(glint + skin * 0.4f)); t.Px[q + 1] = (byte)(232 + 23 * Clamp01(glint)); t.Px[q + 2] = 255; t.Px[q + 3] = (byte)(a * 255f);
                }
            return t;
        }

        // A soft round blob: his shadow on the sand, and the lights along his back.
        public static FeederTex Blob(bool white)
        {
            const int N = 96;
            var t = new FeederTex { W = N, H = N, Px = new byte[N * N * 4] };
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float dx = (x + 0.5f) / N * 2f - 1f, dy = (y + 0.5f) / N * 2f - 1f, d = Sqrt(dx * dx + dy * dy);
                    float a = S(1f, 0.15f, d);
                    int q = (y * N + x) * 4;
                    byte v = (byte)(white ? 255 : 6);
                    t.Px[q] = v; t.Px[q + 1] = v; t.Px[q + 2] = (byte)(white ? 255 : 10); t.Px[q + 3] = (byte)(a * a * 255f);
                }
            return t;
        }

        // The crack that opens across his back when the shell lets go: jagged, black, branching. Laid over the carapace's quad.
        public static FeederTex Crack()
        {
            var L = new Layer(512, 368, CrabArt.MeshS0, CrabArt.MeshLen, delegate(float s) { return CrabArt.MeshHalf; });
            var rnd = new Random(7741);
            var pts = new List<float>();
            float y = -3.6f, x = 0.2f;
            while (y < 2.9f) { pts.Add(x); pts.Add(y); y += 0.5f + (float)rnd.NextDouble() * 0.4f; x = ((float)rnd.NextDouble() - 0.5f) * 0.9f; }
            L.Curve(pts.ToArray(), delegate(float t) { return 0.05f + 0.16f * Sin((float)Math.PI * t); }, 3);
            for (int k = 0; k < 9; k++)
            {
                float by = -3.2f + k * 0.68f, bx = ((float)rnd.NextDouble() - 0.5f) * 0.5f, dir = k % 2 == 0 ? 1f : -1f;
                float ex = bx + dir * (0.9f + (float)rnd.NextDouble() * 1.8f), ey = by + ((float)rnd.NextDouble() - 0.4f) * 1.1f;
                L.Seg(bx, by, 0.1f, (bx + ex) * 0.5f, (by + ey) * 0.5f + 0.2f, 0.06f, 0f, 0.5f);
                L.Seg((bx + ex) * 0.5f, (by + ey) * 0.5f + 0.2f, 0.06f, ex, ey, 0.015f, 0.5f, 1f);
            }
            L.End(delegate(int i, float dn, float t)
            {
                L.Set(i, V3.Mix(new V3(0.03f, 0.01f, 0.01f), new V3(0.95f, 0.72f, 0.62f), S(0.55f, 1f, dn) * 0.8f));
                L.A[i] = S(1f, 0.75f, dn);
                L.Hh[i] = -0.2f * (1f - dn);
            });
            return L.Done(false, 0, -1, null);
        }

        // ------------------------------------------------------------------ the whole kit
        public static CrabSkin Skin(int skin)
        {
            var k = new CrabSkin();
            k.shell = PaintShell(skin).Done(false, 0, -1, null);
            k.legUpper = PaintLeg(false, skin).Done(false, 0, -1, null);
            k.legLower = PaintLeg(true, skin).Done(false, 0, -1, null);
            k.arm = PaintArm(skin).Done(false, 0, -1, null);
            k.clawBig = PaintClaw(0, skin).Done(false, 0, -1, null);
            k.fingerBig = PaintFinger(0, skin).Done(false, 0, -1, null);
            k.clawSmall = LeviathanArt.Mirror(PaintClaw(1, skin).Done(false, 0, -1, null));
            k.fingerSmall = LeviathanArt.Mirror(PaintFinger(1, skin).Done(false, 0, -1, null));
            return k;
        }

        public static FeederTex Belly() { return PaintBelly().Done(false, 0, -1, null); }
    }
}
