// God, painted. (LeviathanArt's toolkit: a height for every pixel, lit. Plain C#: background thread, and it compiles
// outside the game to look at him.)
//
// He leans over the top edge of the map and looks down at it, facing us: a goblin shark's long blade of a snout and
// needle-toothed grin under a nautilus's leathery hood, a fringe of banded tentacles for a beard, in a formal dark
// pinstriped suit - padded shoulders as wide as the map, white collar, a red tie hanging down into the world - with the
// great striped shell of a nautilus rising over his back. Two long arms in suit sleeves come down the left and right
// borders; white cuffs, gold links, grey-pink webbed hands with black claws. On one wrist, a gold watch.
//
// Everything is painted in NOMINAL cells: a map 200 cells wide (GodPaint.Nominal). The drawer scales every part by
// (the arena's width / 200), so he is exactly as wide as whatever map he is called to.
// Part layout, nominal cells, y running DOWN from the top border (y = 0):
//   shell   x -36 .. 36,   y -26 .. 38      torso   x -100 .. 100, y 0 .. 64
//   head    x -24 .. 24,   y 4 .. 52        sleeve  15 wide, 100 long (a ribbon)      hand 26 x 26      watch 16 x 12
// Every texture's top row is the top of the part (the far side, north).
using System;
using System.Collections.Generic;
using Layer = OpenSeas.LeviathanArt.Layer;
using V3 = OpenSeas.LeviathanArt.V3;

namespace OpenSeas
{
    // A face. Brows, eyes and jaws are painted to it; the drawer fades from one face to another.
    public class GodFace
    {
        public float brow;          // -1 raised and mild .. 1 drawn down hard
        public float eye = 1f;      // how open: 0.4 narrowed .. 1.5 staring
        public float pupil = 1f;    // size of the pupil (small = mad)
        public float mouth;         // 0 shut (the grin) .. 1 jaws thrown forward and wide
        public float curve = 0.4f;  // the corners of the mouth: up (smug) or down (-)
        public float flush;         // blood in the face
        public float mad;           // 1: the eyes no longer match, veins standing out
    }

    public static class GodPaint
    {
        public const float Nominal = 200f;
        public static readonly float[] ShellRect = { -36f, -26f, 72f, 64f };     // x, y of the top-left corner; width, height
        public static readonly float[] TorsoRect = { -100f, 0f, 200f, 64f };
        public static readonly float[] HeadRect = { -24f, 4f, 48f, 48f };
        public const float SleeveWidth = 15f, SleeveLength = 100f, HandSize = 26f;
        public static readonly float[] WatchSize = { 17f, 12f };

        public static readonly GodFace Calm = new GodFace { brow = -0.2f, eye = 0.85f, mouth = 0f, curve = 0.5f };
        public static readonly GodFace Stern = new GodFace { brow = 0.55f, eye = 0.7f, mouth = 0.08f, curve = -0.3f };
        public static readonly GodFace Speaking = new GodFace { brow = -0.1f, eye = 0.9f, mouth = 0.3f, curve = 0.2f };
        public static readonly GodFace Wrath = new GodFace { brow = 1f, eye = 0.6f, pupil = 0.8f, mouth = 1f, curve = -0.6f, flush = 0.7f };
        public static readonly GodFace Mad = new GodFace { brow = -0.7f, eye = 1.5f, pupil = 0.35f, mouth = 0.85f, curve = 0.9f, flush = 1f, mad = 1f };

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
        static Layer Part(float[] rect, int w, int h) { float half = rect[2] * 0.5f; return new Layer(w, h, rect[1], rect[3], delegate(float s) { return half; }); }

        // cloth of the suit: dark, a faint pinstripe, the weave
        static V3 Suit(float x, float y, float alongStripe)
        {
            V3 c = new V3(0.085f, 0.095f, 0.135f) * (0.82f + 0.36f * Fbm(x * 0.9f, y * 0.9f));
            float stripe = Bell(alongStripe - (float)Math.Round(alongStripe / 2.4f) * 2.4f, 0.16f);
            return V3.Mix(c, new V3(0.36f, 0.38f, 0.46f), stripe * 0.42f) * (0.92f + 0.16f * Fbm(x * 6f, y * 6f));
        }

        // ------------------------------------------------------------------ the shell over his back
        public static FeederTex Shell()
        {
            var L = Part(ShellRect, 864, 768);
            float cx = 0f, cy = 5f, rx = 34.5f, ry = 30f;
            V3 cream = new V3(0.9f, 0.86f, 0.75f), flame = new V3(0.5f, 0.2f, 0.1f), pearl = new V3(0.82f, 0.88f, 0.9f);
            for (int j = 0; j < L.H; j++)
            {
                float y = L.rowS[j];
                for (int px = 0; px < L.W; px++)
                {
                    int i = j * L.W + px;
                    float x = L.X(px, j);
                    float dx = (x - cx) / rx, dy = (y - cy) / ry, q = (float)Math.Sqrt(dx * dx + dy * dy);
                    L.Set(i, cream);
                    float d = (1f - q) * ry;
                    if (d < -0.3f) continue;
                    // the spiral: measured round the umbilicus, low and to one side
                    float ux = x - 9f, uy = y - 13f, r = (float)Math.Sqrt(ux * ux + uy * uy) + 0.01f, th = (float)Math.Atan2(uy, ux);
                    float turns = (float)Math.Log(r / 2.2f) / 0.19f;                       // a logarithmic spiral: one whorl every ~1.2 of this
                    float whorl = turns - th;
                    float seam = Bell(whorl - (float)Math.Round(whorl / 6.2832f) * 6.2832f, 0.22f) * S(3f, 8f, r);
                    // flame stripes, running out from the umbilicus across the whorls, fading to white toward the mouth of the shell
                    float st = Sin(th * 15f - (float)Math.Log(r) * 5.5f + (Fbm(x * 0.12f, y * 0.12f) - 0.5f) * 3f);
                    float stripe = S(-0.1f, 0.4f, st) * S(1.02f, 0.72f, q) * S(4f, 9f, r) * (1f - 0.9f * S(0.2f, 1.1f, th) * S(2.4f, 1.3f, th));     // white round the mouth of the shell
                    V3 col = V3.Mix(cream, flame * (0.8f + 0.5f * Fbm(x * 0.5f, y * 0.5f)), stripe * 0.92f);
                    col = V3.Mix(col, pearl, S(0.55f, 0.75f, Fbm(x * 0.2f + 7f, y * 0.2f)) * 0.3f * (1f - stripe)) * (0.88f + 0.24f * Fbm(x * 2.2f, y * 2.2f));
                    float growth = Sin(r * 2.4f + th * 1.5f);                             // growth lines
                    float h = 10f * (float)Math.Sqrt(Math.Max(0f, 1f - q * q)) + 0.035f * growth - 0.9f * seam;
                    col = col * (1f + 0.015f * growth);
                    col = V3.Mix(col, new V3(0.16f, 0.09f, 0.06f), seam * 0.75f);
                    col = V3.Mix(col, new V3(0.08f, 0.05f, 0.05f), S(3.4f, 1.2f, r));     // the umbilicus
                    L.Set(i, col); L.Hh[i] = h; L.Sp[i] = 0.7f; L.A[i] = S(0f, 0.3f, d);
                }
            }
            var rnd = new Random(5);
            for (int k = 0; k < 9; k++)
            {
                double a = rnd.NextDouble() * Math.PI * 2, rr = 0.45 + rnd.NextDouble() * 0.45;
                LeviathanArt.Cluster(L, rnd, cx + (float)(Math.Cos(a) * rr) * rx, cy + (float)(Math.Sin(a) * rr) * ry, 1.6f, 9);
            }
            return L.Done(true, 0, -1, null);
        }

        // ------------------------------------------------------------------ shoulders, collar and tie
        internal static float ShoulderTop(float ax) { return 2.5f + 6.5f * Sq(ax / 100f) + 14f * S(90f, 100f, ax); }
        internal static float JacketBottom(float ax) { return 23f + 27f * (float)Math.Exp(-Sq(ax / 30f)); }
        static float LapelX(float y) { return y < 30f ? 15f : Math.Max(0f, 15f * (1f - (y - 30f) / 21f)); }      // the opening of the jacket

        public static FeederTex Torso()
        {
            var L = Part(TorsoRect, 2560, 820);
            V3 shirt = new V3(0.86f, 0.86f, 0.84f), tie = new V3(0.47f, 0.045f, 0.075f), gold = new V3(0.8f, 0.62f, 0.22f);
            for (int j = 0; j < L.H; j++)
            {
                float y = L.rowS[j];
                for (int px = 0; px < L.W; px++)
                {
                    int i = j * L.W + px;
                    float x = L.X(px, j), ax = Math.Abs(x);
                    L.Set(i, new V3(0.085f, 0.095f, 0.135f));
                    float top = ShoulderTop(ax), bot = JacketBottom(ax);
                    float d = Math.Min(Math.Min(y - top, bot - y), (100f - ax) * 0.8f);
                    // the tie hangs lower than the jacket's opening
                    float tieHalf = y < 44f ? 0f : y < 48.5f ? Lerp(3.2f, 2.2f, (y - 44f) / 4.5f) : y < 60f ? Lerp(2.4f, 4.4f, (y - 48.5f) / 11.5f) : Math.Max(0f, 4.4f * (1f - (y - 60f) / 3.4f));
                    float dTie = tieHalf - ax;
                    if (d < -0.4f && dTie < -0.3f) continue;
                    float a = Math.Max(S(0f, 0.3f, d) * S(0f, 5f, bot - y + 3.5f), S(0f, 0.25f, dTie));
                    V3 col = Suit(x, y, x + (y - top) * 0.08f * (x > 0 ? 1f : -1f));
                    float h = 4.5f * (float)Math.Sqrt(Clamp01((y - top) / 9f)) * (1f - 0.5f * S(14f, 30f, y - top));
                    h += 1.2f * Bell(ax - 86f, 9f) * S(26f, 6f, y);                         // the padding of the shoulders
                    float sp = 0.25f;
                    // seams: where each sleeve is set in; folds of cloth across the chest
                    float seam = Bell(ax - (92f - 0.5f * (y - top)), 0.35f) * S(top, top + 3f, y);
                    col = col * (1f - 0.45f * seam); h -= 0.25f * seam;
                    float fold = Sin(ax * 0.35f + y * 0.5f + Fbm(x * 0.05f, y * 0.05f) * 6f) * S(30f, 80f, ax);
                    h += 0.25f * fold; col = col * (1f + 0.05f * fold);
                    // the jacket's opening: lapels, then shirt
                    float lx = LapelX(y);
                    if (ax < lx + 7f && y > 34f)
                    {
                        float lap = S(lx + 7f, lx + 6.2f, ax) * S(lx - 0.2f, lx + 0.3f, ax);    // the lapel itself, turned back
                        col = V3.Mix(col, Suit(x * 1.3f, y, y + ax * 0.9f) * 1.18f, lap);
                        h += 0.7f * lap + 0.5f * Bell(ax - (lx + 6.6f), 0.4f) * S(lx - 0.2f, lx + 0.3f, ax);
                        col = col * (1f - 0.5f * Bell(ax - (lx + 6.7f), 0.3f) * lap);
                        if (ax < lx)
                        {
                            float sh = S(lx, lx - 0.4f, ax);
                            V3 sc = shirt * (0.88f + 0.14f * Fbm(x * 1.5f, y * 1.5f)) * (1f - 0.25f * S(lx - 3f, lx, ax));
                            sc = sc * (1f - 0.12f * Bell(Sin(y * 1.1f), 0.2f) * Bell(ax, 1.2f));        // the placket's buttons
                            col = V3.Mix(col, sc, sh); h = Lerp(h, 2.6f, sh); sp = Lerp(sp, 0.35f, sh);
                        }
                    }
                    // collar: two white points over the knot
                    float cp = (ax - 1.5f) * 0.5f + (y - 40f);
                    float collar = S(8.5f, 7.9f, ax) * S(0.9f, 1.5f, ax) * S(36.6f, 37.2f, y) * S(4.6f, 4f, cp);
                    if (collar > 0f) { col = V3.Mix(col, shirt * 1.06f, collar); h = Lerp(h, 3.4f, collar); col = col * (1f - 0.3f * Bell(cp - 4.3f, 0.35f) * collar); }
                    // the tie: a knot, then the blade, striped on the bias, down to its point
                    float kn = S(3.6f, 3.2f, ax) * S(39.6f, 40.2f, y) * S(44.6f, 44f, y) * S(0f, 0.3f, 3.4f - ax - (y - 40f) * 0.12f);
                    if (kn > 0f) { col = V3.Mix(col, tie * 1.1f, kn); h = Lerp(h, 4.2f + 0.4f * Bell(ax, 1.5f), kn); sp = 0.5f; }
                    if (dTie > -0.3f && y >= 44f)
                    {
                        float t = S(-0.25f, 0.15f, dTie);
                        V3 tc = tie * (0.85f + 0.3f * Fbm(x * 2f, y * 2f));
                        float bias = (x + y) * 0.55f;
                        tc = V3.Mix(tc, gold, Bell(bias - (float)Math.Round(bias / 3.2f) * 3.2f, 0.16f) * 0.85f);
                        col = V3.Mix(col, tc, t); h = Lerp(h, 3.6f + 0.6f * (float)Math.Sqrt(Clamp01(dTie / Math.Max(0.5f, tieHalf))), t); sp = Lerp(sp, 0.55f, t);
                    }
                    L.Set(i, col); L.Hh[i] = h; L.Sp[i] = sp; L.A[i] = a;
                }
            }
            // what the sea has left on his shoulders
            var rnd = new Random(31);
            for (int k = 0; k < 16; k++)
            {
                float x = (float)(rnd.NextDouble() * 2 - 1) * 96f;
                if (Math.Abs(x) < 38f) continue;
                LeviathanArt.Cluster(L, rnd, x, ShoulderTop(Math.Abs(x)) + 2.5f + (float)rnd.NextDouble() * 5f, 1.5f, 7 + rnd.Next(7));
            }
            return L.Done(true, 0, -1, null);
        }

        // ------------------------------------------------------------------ the head
        static readonly float[] HY = { 0f, 4f, 10f, 18f, 26f, 31f, 35f }, HWd = { 6f, 13f, 18f, 21f, 20f, 15.5f, 9f };
        static float SkullHalf(float y) { return y < 0f || y > 35.5f ? 0f : Math.Min(Math.Min(Interp(HY, HWd, y), (float)Math.Sqrt(Math.Max(0f, y + 0.2f) * 30f)), (float)Math.Sqrt(Math.Max(0f, 35.6f - y) * 40f)); }
        static float SnoutHalf(float y, float lift)
        {
            float tip = 46.6f - 6f * lift;                                  // thrown back when the jaws come forward
            if (y < 7f || y > tip) return 0f;
            float w = y < 14f ? Lerp(5.4f, 7.4f, S(7f, 14f, y)) : 7.4f + (2.2f - 7.4f) * (float)Math.Pow((y - 14f) / (tip - 14f), 0.85);     // a dagger: broad between the eyes, tapering to its point
            float cap = (float)Math.Sqrt(Math.Max(0f, (tip - y) * 4.5f));
            return Math.Min(w, cap) * S(6.5f, 10.5f, y);
        }

        public static FeederTex Head(GodFace f)
        {
            var L = Part(new[] { HeadRect[0], 0f, HeadRect[2], HeadRect[3] }, 768, 768);
            V3 skin = new V3(0.8f, 0.63f, 0.64f), skinDark = new V3(0.52f, 0.43f, 0.48f), blood = new V3(0.78f, 0.3f, 0.3f);
            V3 hood = new V3(0.56f, 0.3f, 0.15f), hoodPale = new V3(0.88f, 0.8f, 0.66f), vein = new V3(0.42f, 0.46f, 0.62f);
            float jawDrop = 4.5f * f.mouth;                                 // the jaws slide forward (down the screen) as they open
            float mouthY = 28f + jawDrop, mouthHalfW = 13.5f - 2f * f.mouth, open = 0.5f + 5.2f * f.mouth;
            for (int j = 0; j < L.H; j++)
            {
                float y = L.rowS[j];
                float hw = SkullHalf(y) + (y > 24f ? 1.5f * f.mouth * S(24f, 31f, y) : 0f), sn = SnoutHalf(y, f.mouth);
                for (int px = 0; px < L.W; px++)
                {
                    int i = j * L.W + px;
                    float x = L.X(px, j), ax = Math.Abs(x);
                    L.Set(i, skin);
                    float d = Math.Max(hw - ax, sn - ax);
                    if (d < -0.3f) continue;
                    float e = hw > 0.5f ? Clamp01(ax / hw) : 1f;
                    V3 col = V3.Mix(skin, skinDark, S(15f, 2f, y) * 0.6f + S(0.6f, 1f, e) * 0.35f);
                    col = V3.Mix(col, vein, Bell(Fbm(x * 0.22f + 5f, y * 0.22f) - 0.5f, 0.03f) * (0.35f + 0.5f * f.mad));
                    col = V3.Mix(col, blood, f.flush * (0.18f + 0.3f * S(0.45f, 0.75f, Fbm(x * 0.15f, y * 0.15f + 9f))));
                    col = col * (0.88f + 0.24f * Fbm(x * 1.6f, y * 1.6f));
                    float h = 6.5f * (float)Math.Sqrt(Math.Max(0f, 1f - e * e)) * S(-0.5f, 5f, y) * S(36f, 27f, y);
                    float sp = 0.34f;
                    // the nautilus's hood, worn like a cap: leathery, mottled, scalloped along its edge
                    float hoodEdge = 9.5f + 1.1f * Sin(x * 0.75f) - 0.012f * x * x;
                    float hk = S(hoodEdge + 0.4f, hoodEdge - 0.4f, y);
                    if (hk > 0f)
                    {
                        float mot = S(0.42f, 0.6f, Fbm(x * 0.35f + 3f, y * 0.35f));
                        V3 hc = V3.Mix(hood, hoodPale, mot * 0.75f) * (0.82f + 0.3f * Fbm(x * 2f, y * 2f));
                        float f1, f2;
                        LeviathanArt.Cell(x * 0.9f, y * 0.9f, out f1, out f2);
                        hc = hc * (1f - 0.25f * S(0.12f, 0f, f2 - f1));
                        col = V3.Mix(col, hc, hk); h += 1.3f * hk + 0.7f * Bell(y - hoodEdge + 0.9f, 0.6f); sp = Lerp(sp, 0.35f, hk);
                    }
                    // gill slits low on each cheek
                    for (int g = 0; g < 3; g++) { float gs = Bell(ax - (16.5f - g * 0.9f - (y - 24f) * 0.5f), 0.22f) * S(22f, 23.5f, y) * S(29f, 27.5f, y) * (g * 1.3f + 22.5f < y + 2f ? 1f : 0.6f); col = col * (1f - 0.5f * gs); h -= 0.35f * gs; }
                    // the snout: a long pale blade over the mouth, a ridge down it, pores along its edges
                    if (sn - ax > -0.3f)
                    {
                        float sk = S(-0.3f, 1.3f, sn - ax) * S(6.5f, 12f, y), se = sn > 0.2f ? Clamp01(ax / sn) : 1f;
                        V3 sc = V3.Mix(new V3(0.9f, 0.76f, 0.76f), skin, S(0.5f, 1f, se) * 0.6f) * (0.9f + 0.2f * Fbm(x * 1.8f, y * 1.8f));
                        float g1, g2;
                        LeviathanArt.Cell(x * 1.5f, y * 1.5f, out g1, out g2);
                        sc = sc * (1f - 0.3f * S(0.2f, 0.07f, g1) * S(0.45f, 0.9f, se));
                        sc = V3.Mix(sc, blood, f.flush * 0.2f);
                        col = V3.Mix(col, sc, sk);
                        h = Lerp(h, 5.6f + 3f * (float)Math.Sqrt(Math.Max(0f, 1f - se * se)) + 0.45f * Bell(x, 0.7f) + 1.5f * f.mouth, sk);
                        sp = Lerp(sp, 0.5f, sk);
                    }
                    L.Set(i, col); L.Hh[i] = h; L.Sp[i] = sp; L.A[i] = S(0f, 0.3f, d);
                }
            }
            // the mouth: a wide slot each side of the snout. Shut it is a thin grin with needle tips showing; open, both jaws
            // are thrown forward, red inside, ranked with long teeth.
            V3 gum = new V3(0.55f, 0.13f, 0.16f), inside = new V3(0.07f, 0.01f, 0.02f), ivory = new V3(0.93f, 0.9f, 0.8f), toothRoot = new V3(0.6f, 0.5f, 0.42f);
            for (int j = 0; j < L.H; j++)
            {
                float y = L.rowS[j];
                if (Math.Abs(y - mouthY) > open + 6f) continue;
                for (int px = 0; px < L.W; px++)
                {
                    float x = L.X(px, j), ax = Math.Abs(x);
                    if (ax > mouthHalfW + 1f) continue;
                    float mid = mouthY - f.curve * 2.2f * Sq(ax / mouthHalfW) + 0.6f * f.mouth * Sq(ax / mouthHalfW);
                    float half = open * (float)Math.Sqrt(Math.Max(0f, 1f - Sq(ax / mouthHalfW)));
                    float dm = half - Math.Abs(y - mid);
                    if (dm < -1.3f) continue;
                    int i = j * L.W + px;
                    float lip = S(-1.3f, -0.5f, dm) * S(0.5f, -0.2f, dm);
                    L.Mix(i, new V3(0.45f, 0.28f, 0.32f), lip * 0.8f); L.Hh[i] += 0.5f * lip;
                    if (L.A[i] < lip) L.A[i] = lip;
                    if (dm <= 0f) continue;
                    float k = S(0f, 0.35f, dm);
                    V3 c = V3.Mix(gum, inside, S(0.2f, 0.9f, dm / Math.Max(0.6f, half)));
                    L.Mix(i, c, k); L.Hh[i] = Lerp(L.Hh[i], 3f - 2.5f * S(0f, 1f, dm / Math.Max(0.6f, half)), k); L.Sp[i] = 0.9f;
                    if (L.A[i] < k) L.A[i] = k;
                }
            }
            int nTeeth = 0;
            for (float x = -mouthHalfW + 0.8f; x <= mouthHalfW - 0.7f; x += 0.82f, nTeeth++)
            {
                float axm = Math.Abs(x);
                float mid = mouthY - f.curve * 2.2f * Sq(axm / mouthHalfW) + 0.6f * f.mouth * Sq(axm / mouthHalfW);
                float half = open * (float)Math.Sqrt(Math.Max(0f, 1f - Sq(axm / mouthHalfW)));
                float len = (2.3f + 2.8f * f.mouth) * (0.45f + 0.8f * ((nTeeth * 37) % 10) / 10f);
                Fang(L, x, mid - half - 0.2f, 0.22f * (((nTeeth * 13) % 7) - 3) / 3f, 1f, Math.Min(len, half * 1.5f + 3.2f), 0.27f, toothRoot, ivory);
                Fang(L, x + 0.45f, mid + half + 0.2f, 0.22f * (((nTeeth * 11) % 7) - 3) / 3f, -1f, Math.Min(len * 0.8f, half * 1.4f + 2.2f), 0.25f, toothRoot, ivory);
            }
            // the snout lies over the middle of the mouth: paint its lower part again, on top
            for (int j = 0; j < L.H; j++)
            {
                float y = L.rowS[j], sn = SnoutHalf(y, f.mouth);
                if (sn <= 0f || y < 22f) continue;
                for (int px = 0; px < L.W; px++)
                {
                    float x = L.X(px, j), ax = Math.Abs(x);
                    if (sn - ax < -0.3f) continue;
                    int i = j * L.W + px;
                    float sk = S(-0.3f, 1.3f, sn - ax), se = Clamp01(ax / sn);
                    V3 sc = V3.Mix(new V3(0.9f, 0.76f, 0.76f), skin, S(0.5f, 1f, se) * 0.6f) * (0.9f + 0.2f * Fbm(x * 1.8f, y * 1.8f));
                    float g1, g2;
                    LeviathanArt.Cell(x * 1.5f, y * 1.5f, out g1, out g2);
                    sc = sc * (1f - 0.3f * S(0.2f, 0.07f, g1) * S(0.45f, 0.9f, se));
                    L.Mix(i, V3.Mix(sc, blood, f.flush * 0.2f), sk);
                    L.Hh[i] = Lerp(L.Hh[i], 5.6f + 3f * (float)Math.Sqrt(Math.Max(0f, 1f - se * se)) + 0.45f * Bell(x, 0.7f) + 1.5f * f.mouth, sk);
                    L.Sp[i] = Lerp(L.Sp[i], 0.5f, sk);
                    if (L.A[i] < sk) L.A[i] = sk;
                }
            }
            // two slits of nostrils near the tip
            float tipY = 46.6f - 6f * f.mouth;
            for (int side = -1; side <= 1; side += 2)
            {
                L.Seg(side * 1.6f, tipY - 4.6f, 0.34f, side * 2.3f, tipY - 3f, 0.26f, 0f, 1f);
                L.End(delegate(int i, float dn, float t) { L.Mix(i, new V3(0.25f, 0.1f, 0.13f), S(1f, 0.4f, dn)); L.Hh[i] -= 0.5f * (1f - dn); });
            }
            // the eyes: small for such a head, set wide; a brow of skin over each
            for (int side = -1; side <= 1; side += 2)
            {
                float ex = side * 14.6f, ey = 16.8f;
                float open2 = f.eye * (f.mad > 0.5f && side > 0 ? 1.25f : 1f), r = 1.95f * (0.75f + 0.25f * open2);
                L.Disk(ex, ey, r * 1.9f, delegate(int i, float dn, float t) { float sock = S(1f, 0.45f, dn); L.Mul(i, 1f - 0.4f * sock); L.Hh[i] -= 1.1f * sock; });
                float pup = f.pupil * (f.mad > 0.5f && side < 0 ? 0.6f : 1f);
                L.Disk(ex, ey, r, delegate(int i, float dn, float t)
                {
                    float y = L.rowS[i / L.W];
                    float lid = S(ey - r * open2 * 0.62f - 0.3f, ey - r * open2 * 0.62f + 0.2f, y) * S(ey + r * open2 * 0.7f + 0.3f, ey + r * open2 * 0.7f - 0.2f, y);
                    float k = S(1f, 0.88f, dn) * lid;
                    V3 c = V3.Mix(new V3(0.05f, 0.04f, 0.05f), new V3(0.95f, 0.78f, 0.3f), Bell(dn - 0.62f, 0.2f));       // a black eye ringed with gold
                    c = V3.Mix(c, new V3(0.85f, 0.2f, 0.16f), f.flush * S(0.6f, 1f, dn) * 0.8f);
                    c = V3.Mix(c, new V3(0.98f, 0.9f, 0.55f), f.mad * S(0.5f, 0.2f, dn) * 0.9f);                       // (mad: lit from inside)
                    c = V3.Mix(c, new V3(0.01f, 0.01f, 0.02f), S(0.3f * pup + 0.06f, 0.3f * pup - 0.04f, dn));
                    L.Mix(i, c, k); L.Hh[i] = Lerp(L.Hh[i], L.Hh[i] + 0.8f * (1f - dn * dn), k); L.Sp[i] = Lerp(L.Sp[i], 1f, k);
                });
                L.Disk(ex - 0.55f, ey - 0.6f, 0.3f, delegate(int i, float dn, float t) { L.Mix(i, new V3(1f, 1f, 0.97f), (1f - dn) * 0.9f); });
                // the brow: inner end down for anger, up for mildness
                float tilt = f.brow * 2.3f;
                L.Curve(new[] { ex - side * 4.6f, ey - 3.9f + tilt * 0.9f, ex - side * 0.5f, ey - 4.7f + tilt * 0.1f, ex + side * 4.2f, ey - 3.5f - tilt * 0.55f }, delegate(float t) { return 1.25f - 0.5f * t; }, 10);
                L.End(delegate(int i, float dn, float t)
                {
                    float k = S(1f, 0.6f, dn);
                    L.Mix(i, skinDark * 0.9f, k * 0.75f); L.Hh[i] += 1.5f * (1f - dn * dn);
                });
                if (f.mad > 0.5f)
                    for (int v = 0; v < 5; v++)
                    {
                        float a = v * 1.26f + side;
                        L.Curve(new[] { ex + Cos(a) * r, ey + Sin(a) * r, ex + Cos(a + 0.3f) * (r + 2f), ey + Sin(a + 0.3f) * (r + 2f), ex + Cos(a - 0.2f) * (r + 4.5f), ey + Sin(a - 0.2f) * (r + 4.5f) }, delegate(float t) { return 0.22f * (1f - 0.7f * t); }, 5);
                        L.End(delegate(int i, float dn, float t) { L.Mix(i, new V3(0.6f, 0.12f, 0.18f), (1f - dn) * 0.8f); L.Hh[i] += 0.2f * (1f - dn); });
                    }
            }
            // his beard: a fringe of banded tentacles from the jaw, either side of the snout
            var rnd = new Random(77);
            for (int k = 0; k < 13; k++)
            {
                float x0 = -12f + k * 2f;
                if (Math.Abs(x0) < 3.6f) continue;
                float y0 = 31.5f + jawDrop * 0.8f - 0.012f * x0 * x0, len = 6f + (float)rnd.NextDouble() * 6.5f, sway = (float)(rnd.NextDouble() - 0.5) * 3f;
                L.Curve(new[] { x0, y0, x0 + sway * 0.4f, y0 + len * 0.4f, x0 + sway, y0 + len * 0.75f, x0 + sway * 0.6f, Math.Min(47.4f, y0 + len) }, delegate(float t) { return 0.6f * (1f - 0.8f * t) + 0.1f; }, 8);
                L.End(delegate(int i, float dn, float t)
                {
                    float k2 = S(1f, 0.7f, dn);
                    V3 c = V3.Mix(new V3(0.86f, 0.74f, 0.72f), new V3(0.62f, 0.4f, 0.4f), S(0.3f, 0.7f, Sin(t * 22f) * 0.5f + 0.5f) * 0.7f) * (1f - 0.25f * dn);
                    L.Mix(i, c, k2); L.Hh[i] = Lerp(L.Hh[i], 2.2f + 0.8f * (1f - dn * dn), k2); L.Sp[i] = 0.7f;
                    if (k2 > L.A[i]) L.A[i] = k2;
                });
            }
            return L.Done(true, 0, -1, null);
        }

        static void Fang(Layer L, float x, float y, float dx, float dy, float len, float r, V3 root, V3 tip)
        {
            L.Seg(x, y, r, x + dx * len, y + dy * len, r * 0.1f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.7f, dn);
                L.Mix(i, V3.Mix(root, tip, S(0f, 0.35f, t)) * (1f - 0.25f * dn), k);
                L.Hh[i] = Lerp(L.Hh[i], 3.4f + 0.8f * (1f - dn * dn), k); L.Sp[i] = 1f;
                if (k > L.A[i]) L.A[i] = k;
            });
        }

        // ------------------------------------------------------------------ an arm: the sleeve (a ribbon, shoulder at the top)
        public static FeederTex Sleeve()
        {
            float half = SleeveWidth * 0.5f;
            var L = new Layer(224, 1408, 0f, SleeveLength, delegate(float s) { return half; });
            V3 shirt = new V3(0.87f, 0.87f, 0.85f), gold = new V3(0.82f, 0.64f, 0.22f), skin = new V3(0.8f, 0.63f, 0.64f);
            for (int j = 0; j < L.H; j++)
            {
                float s = L.rowS[j];
                float hw = 6.4f - 1.3f * S(0f, 86f, s) - 0.6f * S(93f, 100f, s);         // the sleeve narrows to the wrist
                for (int px = 0; px < L.W; px++)
                {
                    int i = j * L.W + px;
                    float x = L.X(px, j), ax = Math.Abs(x), d = hw - ax;
                    L.Set(i, new V3(0.085f, 0.095f, 0.135f));
                    if (d < -0.3f) continue;
                    float e = Clamp01(ax / hw);
                    V3 col = Suit(x, s, x);
                    float h = 3f * (float)Math.Sqrt(Math.Max(0f, 1f - e * e)), sp = 0.25f;
                    float fold = Sin(s * 0.9f + Sin(x * 0.4f) * 1.5f + Fbm(x * 0.1f, s * 0.05f) * 7f) * (0.4f + 0.6f * Bell(s - 48f, 16f));   // creased at the elbow
                    h += 0.1f * fold; col = col * (1f + 0.04f * fold);
                    // two buttons on the cuff of the jacket, then the shirt's cuff with its gold link, then the wrist
                    float cuff = S(89.5f, 90.2f, s), wrist = S(95.4f, 96f, s);
                    if (cuff > 0f)
                    {
                        V3 sc = shirt * (0.9f + 0.12f * Fbm(x * 1.5f, s * 1.5f)) * (1f - 0.12f * Bell(s - 95.2f, 0.3f));
                        col = V3.Mix(col, sc, cuff); h = Lerp(h, h * 0.9f + 0.4f, cuff); sp = Lerp(sp, 0.4f, cuff);
                        col = col * (1f - 0.5f * Bell(s - 90f, 0.25f));
                    }
                    if (wrist > 0f) { col = V3.Mix(col, skin * (0.85f + 0.25f * Fbm(x * 1.5f, s * 1.5f)), wrist); sp = Lerp(sp, 0.6f, wrist); h *= 1f - 0.12f * wrist; }
                    L.Set(i, col); L.Hh[i] = h; L.Sp[i] = sp; L.A[i] = S(0f, 0.3f, d) * S(0f, 1.2f, s);
                }
            }
            for (int k = 0; k < 2; k++) LeviathanArt.Bump(L, 3.6f, 84f + k * 2.6f, 0.75f, 0.5f, new V3(0.03f, 0.03f, 0.04f), 0.9f);
            LeviathanArt.Bump(L, -3.7f, 93f, 0.9f, 0.6f, gold, 0.95f);
            return L.Done(true, 0, -1, null);
        }

        // ------------------------------------------------------------------ a hand, seen from above: the wrist at the top
        public static FeederTex Hand(bool fist)
        {
            float half = HandSize * 0.5f;
            var L = new Layer(448, 448, 0f, HandSize, delegate(float s) { return half; });
            V3 skin = new V3(0.8f, 0.63f, 0.64f), skinDark = new V3(0.55f, 0.44f, 0.5f), claw = new V3(0.07f, 0.06f, 0.08f), web = new V3(0.7f, 0.5f, 0.55f);
            for (int i = 0; i < L.W * L.H; i++) L.Set(i, skin);
            Px flesh = null;
            // the back of the hand
            float py = fist ? 9.5f : 8.5f, prx = fist ? 8.4f : 7.6f, pry = fist ? 8.2f : 7.8f;
            L.Seg(0f, 2f, 4.6f, 0f, py, prx, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.9f, dn), x = L.X(i % L.W, i / L.W), y = L.rowS[i / L.W];
                V3 c = V3.Mix(skin, skinDark, S(0.5f, 1f, dn) * 0.5f) * (0.86f + 0.28f * Fbm(x * 1.4f, y * 1.4f));
                c = V3.Mix(c, new V3(0.42f, 0.46f, 0.62f), Bell(Fbm(x * 0.3f + 2f, y * 0.25f) - 0.5f, 0.03f) * 0.5f);
                L.Mix(i, c, k); L.Hh[i] = 3.4f * (float)Math.Sqrt(Math.Max(0f, 1f - dn * dn)); L.Sp[i] = 0.35f;
                if (k > L.A[i]) L.A[i] = k;
            });
            if (flesh == null) { }
            if (!fist)
            {
                // webbing first, then four long fingers and a thumb, black claws
                float[] tipX = { -8.6f, -3.2f, 2.6f, 8f }, tipY = { 21.5f, 24.8f, 24.4f, 20.8f }, baseX = { -5.6f, -2f, 1.8f, 5.3f };
                for (int k = 0; k < 3; k++)
                {
                    float mx = (tipX[k] + tipX[k + 1]) * 0.5f, my = (tipY[k] + tipY[k + 1]) * 0.5f - 6.5f;
                    L.Seg((baseX[k] + baseX[k + 1]) * 0.5f, 13f, 2.3f, mx, my, 2.6f, 0f, 1f);
                    L.End(delegate(int i, float dn, float t) { float k2 = S(1f, 0.8f, dn); L.Mix(i, web * (0.9f + 0.2f * t), k2 * 0.95f); L.Hh[i] = Math.Max(L.Hh[i], 1f); if (k2 > L.A[i]) L.A[i] = k2; });
                }
                for (int k = 0; k < 4; k++) Finger(L, baseX[k], 13.2f, tipX[k], tipY[k], 1.75f, skin, skinDark, claw);
                Finger(L, -6.2f, 7f, -12f, 13.6f, 1.9f, skin, skinDark, claw);
            }
            else
            {
                // knuckles forward, the thumb folded across them
                for (int k = 0; k < 4; k++)
                {
                    float kx = -6.3f + k * 4.2f;
                    L.Seg(kx, 14.2f, 2.3f, kx, 17.6f, 2.15f, 0f, 1f);
                    L.End(delegate(int i, float dn, float t)
                    {
                        float k2 = S(1f, 0.85f, dn);
                        L.Mix(i, V3.Mix(skin, skinDark, 0.25f + 0.4f * dn) * (1f + 0.12f * Bell(t - 0.2f, 0.2f)), k2);
                        L.Hh[i] = Lerp(L.Hh[i], 3.2f + 1.5f * (float)Math.Sqrt(Math.Max(0f, 1f - dn * dn)), k2); L.Sp[i] = 0.7f;
                        if (k2 > L.A[i]) L.A[i] = k2;
                    });
                }
                Finger(L, -8.6f, 9f, 3.2f, 20.4f, 1.8f, skin, skinDark, claw);
            }
            return L.Done(true, 0, -1, null);
        }

        delegate void Px(int i, float dn, float t);
        static void Finger(Layer L, float x0, float y0, float x1, float y1, float r, V3 skin, V3 dark, V3 claw)
        {
            float mx = (x0 + x1) * 0.5f + (x1 - x0) * 0.06f, my = (y0 + y1) * 0.5f;
            L.Curve(new[] { x0, y0, mx, my, x1, y1 }, delegate(float t) { return r * (1f - 0.42f * t); }, 10);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.85f, dn), kn = Bell(t - 0.36f, 0.05f) + Bell(t - 0.68f, 0.045f);
                V3 c = V3.Mix(skin, dark, 0.15f + 0.45f * dn) * (1f + 0.12f * kn);
                c = V3.Mix(c, claw, S(0.84f, 0.92f, t));
                L.Mix(i, c, k); L.Hh[i] = Lerp(L.Hh[i], 2f + 1.5f * (float)Math.Sqrt(Math.Max(0f, 1f - dn * dn)) + 0.5f * kn, k);
                L.Sp[i] = Lerp(0.35f, 1f, S(0.84f, 0.92f, t));
                if (k > L.A[i]) L.A[i] = k;
            });
        }

        // ------------------------------------------------------------------ the watch: the strap across the wrist, the gold case on it
        public static FeederTex Watch()
        {
            float half = WatchSize[0] * 0.5f;
            var L = new Layer(320, 224, 0f, WatchSize[1], delegate(float s) { return half; });
            V3 leather = new V3(0.2f, 0.11f, 0.07f), gold = new V3(0.84f, 0.66f, 0.24f), dial = new V3(0.93f, 0.91f, 0.82f);
            for (int j = 0; j < L.H; j++)
            {
                float y = L.rowS[j];
                for (int px = 0; px < L.W; px++)
                {
                    int i = j * L.W + px;
                    float x = L.X(px, j), ax = Math.Abs(x);
                    L.Set(i, leather);
                    float ds = Math.Min(2.3f - Math.Abs(y - 6f), 7.6f - ax);
                    if (ds > -0.2f)
                    {
                        float k = S(-0.2f, 0.2f, ds);
                        V3 c = leather * (0.8f + 0.4f * Fbm(x * 2f, y * 2f)) * (1f - 0.3f * Bell(Math.Abs(y - 6f) - 1.9f, 0.12f));
                        L.Set(i, c); L.Hh[i] = 0.9f * (float)Math.Sqrt(Clamp01(ds / 1.2f)); L.Sp[i] = 0.5f; L.A[i] = k;
                    }
                }
            }
            L.Disk(0f, 6f, 5.6f, delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.94f, dn), x = L.X(i % L.W, i / L.W), y = L.rowS[i / L.W] - 6f;
                V3 c = gold * (0.85f + 0.3f * Fbm(x * 3f, y * 3f));
                float face = S(0.84f, 0.8f, dn);
                c = V3.Mix(c, dial * (1f - 0.1f * dn), face);
                // twelve marks, heavier at the quarters
                float a = (float)Math.Atan2(y, x), ticks = Bell(a * 12f / 6.2832f - (float)Math.Round(a * 12f / 6.2832f), 0.12f) * S(0.56f, 0.62f, dn) * S(0.8f, 0.74f, dn);
                c = V3.Mix(c, new V3(0.1f, 0.08f, 0.07f), ticks);
                L.Mix(i, c, k);
                L.Hh[i] = Lerp(L.Hh[i], 1.8f + 0.5f * Bell(dn - 0.9f, 0.08f) - 0.25f * face, k); L.Sp[i] = Lerp(1f, 0.85f, face);
                if (k > L.A[i]) L.A[i] = k;
            });
            LeviathanArt.Bump(L, 6.3f, 6f, 0.85f, 0.7f, gold, 1f);                            // the crown
            L.Disk(6.3f, 6f, 0.85f, delegate(int i, float dn, float t) { float k = S(1f, 0.8f, dn); if (k > L.A[i]) L.A[i] = k; });
            return L.Done(true, 0, -1, null);
        }

        // ================================================================== the third phase: out of the suit
        // Bare limbs, neck and tail are ribbons of this: thick at s = 0, tapering to s = FleshLength.
        public const float FleshWidth = 13f, FleshLength = 60f;
        public static readonly float[] TailFinSize = { 30f, 36f };

        public static FeederTex Flesh()
        {
            float half = FleshWidth * 0.5f;
            var L = new Layer(192, 896, 0f, FleshLength, delegate(float s) { return half; });
            V3 skin = new V3(0.8f, 0.63f, 0.64f), dark = new V3(0.5f, 0.4f, 0.47f), vein = new V3(0.5f, 0.42f, 0.66f);
            for (int j = 0; j < L.H; j++)
            {
                float s = L.rowS[j];
                float hw = 5.8f - 2.2f * S(0f, FleshLength, s);
                for (int px = 0; px < L.W; px++)
                {
                    int i = j * L.W + px;
                    float x = L.X(px, j), ax = Math.Abs(x), d = hw - ax;
                    L.Set(i, skin);
                    if (d < -0.3f) continue;
                    float e = Clamp01(ax / hw);
                    V3 col = V3.Mix(skin, dark, 0.2f + 0.5f * e * e) * (0.85f + 0.3f * Fbm(x * 0.7f, s * 0.7f));
                    float v = Bell(Fbm(x * 0.35f + 3f, s * 0.12f) - 0.5f, 0.035f);                    // veins under the skin
                    col = V3.Mix(col, vein, v * 0.45f);
                    float wr = Sin(s * 2.1f + Sin(x * 0.6f) * 1.2f) * S(0.2f, 0.9f, Fbm(x * 0.2f, s * 0.08f + 9f));    // slack wrinkles
                    float h = 3.4f * (float)Math.Sqrt(Math.Max(0f, 1f - e * e)) + 0.12f * wr;
                    L.Set(i, col * (1f + 0.05f * wr)); L.Hh[i] = h; L.Sp[i] = 0.6f; L.A[i] = S(0f, 0.3f, d);
                }
            }
            return L.Done(true, 0, -1, null);
        }

        // The tail of a goblin shark: one long soft upper lobe, almost no lower one. The root is at the top.
        public static FeederTex TailFin()
        {
            float half = TailFinSize[0] * 0.5f;
            var L = new Layer(384, 448, 0f, TailFinSize[1], delegate(float s) { return half; });
            V3 skin = new V3(0.78f, 0.6f, 0.63f), edge = new V3(0.62f, 0.36f, 0.45f);
            for (int j = 0; j < L.H; j++)
            {
                float s = L.rowS[j], t = s / TailFinSize[1];
                float mid = 5.5f * Sin(t * 2.4f) * t;                                 // the blade leans to one side
                float hw = 3.6f * (1f - t) + 9.5f * (float)Math.Pow(Math.Max(0f, Sin(t * 3.1416f)), 0.8f) * (0.55f + 0.45f * t);
                for (int px = 0; px < L.W; px++)
                {
                    int i = j * L.W + px;
                    float x = L.X(px, j) - mid, ax = Math.Abs(x), d = hw - ax;
                    L.Set(i, skin);
                    if (d < -0.3f || hw < 0.05f) continue;
                    float e = Clamp01(ax / hw);
                    float rays = Sin(x * 3.2f / (0.4f + t)) * 0.5f + 0.5f;            // fin rays fanning from the root
                    V3 col = V3.Mix(skin, edge, S(0.35f, 1f, e) * 0.8f) * (0.85f + 0.2f * rays) * (0.9f + 0.2f * Fbm(x * 0.8f, s * 0.8f));
                    L.Set(i, col); L.Hh[i] = 1.6f * (float)Math.Sqrt(Math.Max(0f, 1f - e * e)) * (1f - 0.5f * t) + 0.06f * rays; L.Sp[i] = 0.7f;
                    L.A[i] = S(0f, 0.4f, d) * (1f - 0.35f * S(0.5f, 1f, e));          // thin and a little translucent at the edge
                }
            }
            return L.Done(true, 0, -1, null);
        }

        // ================================================================== plain shapes for marks, shadows and wind
        delegate void Paint(float u, float v, float[] rgba);      // u, v in -1 .. 1

        static FeederTex Raw(int w, int h, Paint f)
        {
            var o = new FeederTex { W = w, H = h, Px = new byte[w * h * 4] };
            float[] c = new float[4];
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    c[0] = c[1] = c[2] = 1f; c[3] = 0f;
                    f((i + 0.5f) / w * 2f - 1f, (j + 0.5f) / h * 2f - 1f, c);
                    int k = (j * w + i) * 4;
                    o.Px[k] = (byte)(Clamp01(c[0]) * 255f); o.Px[k + 1] = (byte)(Clamp01(c[1]) * 255f);
                    o.Px[k + 2] = (byte)(Clamp01(c[2]) * 255f); o.Px[k + 3] = (byte)(Clamp01(c[3]) * 255f);
                }
            return o;
        }

        // a soft white disc (shadows, where a blow will land)
        public static FeederTex Disc()
        {
            return Raw(128, 128, delegate(float u, float v, float[] c) { float r = (float)Math.Sqrt(u * u + v * v); c[3] = S(1f, 0.55f, r); });
        }

        // a hard-edged disc with a bright rim (the marked ground)
        public static FeederTex Mark()
        {
            return Raw(256, 256, delegate(float u, float v, float[] c)
            {
                float r = (float)Math.Sqrt(u * u + v * v), a = (float)Math.Atan2(v, u);
                float dash = S(-0.2f, 0.2f, Sin(a * 14f));
                c[3] = S(1f, 0.97f, r) * (0.22f + 0.78f * S(0.86f, 0.93f, r) * (0.5f + 0.5f * dash));
            });
        }

        // a ring (a shock running out over the ground)
        public static FeederTex Ring()
        {
            return Raw(256, 256, delegate(float u, float v, float[] c)
            {
                float r = (float)Math.Sqrt(u * u + v * v), a = (float)Math.Atan2(v, u);
                c[3] = Bell(r - 0.86f, 0.08f) * (0.6f + 0.4f * Fbm(a * 3f + 10f, r * 6f)) + 0.35f * S(0.3f, 0.86f, r) * S(0.98f, 0.86f, r);
            });
        }

        // one streak of wind, blown along +v
        public static FeederTex Streak()
        {
            return Raw(64, 256, delegate(float u, float v, float[] c)
            {
                c[3] = Bell(u, 0.3f) * S(-1f, -0.2f, v) * S(1f, 0.5f, v) * (0.6f + 0.4f * Fbm(u * 3f, v * 9f));
            });
        }

        // a lane (the path of a fist or a charge): soft at the sides, chevrons running along +v
        public static FeederTex Lane()
        {
            return Raw(128, 256, delegate(float u, float v, float[] c)
            {
                float au = Math.Abs(u), ch = (v * 4f + au * 1.2f); ch -= (float)Math.Floor(ch);
                c[3] = S(1f, 0.9f, au) * (0.2f + 0.5f * S(0.82f, 0.95f, au) + 0.3f * S(0.55f, 0.7f, ch) * S(1f, 0.85f, ch));
            });
        }

        // a torn scrap of his suit
        public static FeederTex Scrap()
        {
            return Raw(96, 96, delegate(float u, float v, float[] c)
            {
                float a = (float)Math.Atan2(v, u), r = (float)Math.Sqrt(u * u + v * v);
                float edge = 0.62f + 0.3f * (Fbm(a * 1.3f + 4f, 0.5f) - 0.5f) + 0.12f * Sin(a * 9f);
                V3 s = Suit(u * 8f, v * 8f, u * 8f);
                c[0] = s.r * 1.6f; c[1] = s.g * 1.6f; c[2] = s.b * 1.6f; c[3] = S(edge, edge - 0.08f, r);
            });
        }

        // the face of his watch, held up huge: a gold case, a pale dial, twelve marks (the hands are drawn by the drawer)
        public static FeederTex Dial()
        {
            return Raw(384, 384, delegate(float u, float v, float[] c)
            {
                float r = (float)Math.Sqrt(u * u + v * v), a = (float)Math.Atan2(v, u);
                float face = S(0.86f, 0.84f, r);
                V3 gold = new V3(0.86f, 0.68f, 0.25f) * (0.75f + 0.5f * Bell(r - 0.92f, 0.05f) + 0.2f * Fbm(u * 9f, v * 9f));
                V3 dial = new V3(0.95f, 0.93f, 0.84f) * (1f - 0.14f * r);
                float q = a * 12f / 6.2832f, tick = Bell(q - (float)Math.Round(q), 0.07f) * S(0.62f, 0.66f, r) * S(0.82f, 0.78f, r);
                float q4 = a * 4f / 6.2832f, big = Bell(q4 - (float)Math.Round(q4), 0.035f) * S(0.52f, 0.56f, r) * S(0.82f, 0.78f, r);
                V3 col = V3.Mix(gold, dial, face);
                col = V3.Mix(col, new V3(0.08f, 0.06f, 0.06f), Math.Max(tick, big) * face);
                c[0] = col.r; c[1] = col.g; c[2] = col.b; c[3] = S(1f, 0.975f, r);
            });
        }
    }
}
