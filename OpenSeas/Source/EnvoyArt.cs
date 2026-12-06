// The King of Herrings' look, as numbers and paint (plain C#, on LeviathanArt's canvas, off the main thread).
// Seen from above, head first: a blunt head with a big round silver eye on each side; a ribbon of mirror silver as
// long as a street, blue-grey down the back, with the dark dashes and bars an oarfish has; the red dorsal fin as a
// ribbed line down the whole of its back; a row of pale lights down each flank. Its crest (the long red rays that
// stream from its head) and its two oars (the long fins that end in paddles) are painted apart, each as one ray, and
// the drawer hangs them on it so they can move.
using System;

namespace OpenSeas
{
    public class EnvoySkin { public FeederTex body, glow, ray, oar; }

    public static class EnvoyArt
    {
        public const float BodyLength = 46f, Front = -0.8f, Total = BodyLength + 0.4f - Front;     // the texture covers Front .. BodyLength + 0.4
        public const float MeshWidth = 4.4f;
        public const float EyeS = 0.95f, EyeX = 0.8f;

        static readonly float[] WS = { -0.8f, 0f, 1.5f, 4f, 10f, 18f, 28f, 38f, 46f };
        static readonly float[] WH = { 0.1f, 1.05f, 1.3f, 1.38f, 1.3f, 1.1f, 0.8f, 0.46f, 0.2f };

        // Half the body's width at s cells back from the tip of its face.
        public static float HalfAt(float s)
        {
            float h = WH[WH.Length - 1];
            if (s <= WS[0]) h = WH[0];
            else
                for (int i = 1; i < WS.Length; i++)
                    if (s <= WS[i]) { float t = (s - WS[i - 1]) / (WS[i] - WS[i - 1]); t = t * t * (3f - 2f * t); h = WH[i - 1] + (WH[i] - WH[i - 1]) * t; break; }
            if (s > BodyLength) h *= Math.Max(0f, 1f - (s - BodyLength) / 0.4f);
            return Math.Min(h, (float)Math.Sqrt(Math.Max(0f, (s - Front) * 1.7f)));
        }

        static float S(float a, float b, float x) { return LeviathanArt.S(a, b, x); }

        static LeviathanArt.Layer PaintBody()
        {
            const int W = 144, H = 1536;
            var L = new LeviathanArt.Layer(W, H, Front, Total, delegate(float s) { return MeshWidth * 0.5f; });
            var silver = new LeviathanArt.V3(0.76f, 0.81f, 0.86f);
            var white = new LeviathanArt.V3(0.96f, 0.98f, 1f);
            var back = new LeviathanArt.V3(0.33f, 0.43f, 0.58f);
            var ink = new LeviathanArt.V3(0.13f, 0.17f, 0.26f);
            var red = new LeviathanArt.V3(0.88f, 0.12f, 0.10f);
            var redDark = new LeviathanArt.V3(0.5f, 0.05f, 0.07f);
            for (int j = 0; j < H; j++)
            {
                float s = L.rowS[j], hull = HalfAt(s);
                if (hull <= 0.005f) continue;
                for (int px = 0; px < W; px++)
                {
                    float x = L.X(px, j), ax = Math.Abs(x), d = hull - ax;
                    if (d <= -0.04f) continue;
                    int i = j * W + px;
                    float r = LeviathanArt.Clamp01(ax / hull);
                    float n = LeviathanArt.Fbm(x * 1.6f + 4f, s * 0.4f), fine = LeviathanArt.Fbm(x * 6f, s * 2.2f + 9f);
                    // the flank is a mirror: bright where it catches the light, in long streaks
                    LeviathanArt.V3 c = LeviathanArt.V3.Mix(silver * (0.82f + 0.3f * n), white, LeviathanArt.Bell(r - 0.55f, 0.16f) * (0.5f + 0.5f * fine));
                    c = LeviathanArt.V3.Mix(c, back, S(0.42f, 0.08f, r) * 0.75f);
                    c = LeviathanArt.V3.Mix(c, back * 0.8f, S(2.6f, 0.2f, s) * 0.6f);                       // the head is darker
                    // an oarfish's marks: dark dashes down the flank, a few wavy bars across it
                    float f1, f2; LeviathanArt.Cell(x * 2.2f + 11f, s * 0.9f, out f1, out f2);
                    float dash = S(0.3f, 0.14f, f1) * S(0.25f, 0.5f, r) * S(0.98f, 0.8f, r);
                    float bar = S(0.72f, 0.9f, LeviathanArt.Sin(s * 1.05f + r * 1.4f + (n - 0.5f) * 2f)) * S(0.3f, 0.6f, r) * S(4f, 7f, s) * 0.5f;
                    c = LeviathanArt.V3.Mix(c, ink, Math.Max(dash * 0.75f, bar * 0.6f));
                    c = LeviathanArt.V3.Mix(c, ink * 1.3f, S(0.9f, 1f, r) * 0.45f);
                    float h = 0.36f * (float)Math.Sqrt(Math.Max(0f, 1f - r * r)) * Math.Min(1f, hull / 1.1f) + 0.05f;
                    // the dorsal fin: a red ribbed line down the middle of the back, from just behind the brow to the tail
                    float finK = LeviathanArt.Bell(ax, 0.12f + 0.03f * LeviathanArt.Sin(s * 2.1f)) * S(0.45f, 0.9f, s);
                    float rib = 0.5f + 0.5f * LeviathanArt.Sin(s * 17f);
                    c = LeviathanArt.V3.Mix(c, LeviathanArt.V3.Mix(redDark, red, 0.35f + 0.65f * rib), finK);
                    h += 0.17f * finK * (0.7f + 0.3f * rib);
                    L.Set(i, c); L.A[i] = S(-0.04f, 0.03f, d); L.Hh[i] = h; L.Sp[i] = 1f - 0.6f * finK;
                }
            }
            // eyes: big, round, silver, with a black pupil
            for (int side = -1; side <= 1; side += 2)
            {
                L.Disk(side * EyeX, EyeS, 0.37f, delegate(int i, float dn, float t)
                {
                    float k = S(1f, 0.85f, dn);
                    L.Mix(i, new LeviathanArt.V3(0.9f, 0.93f, 0.97f), k);
                    L.Mix(i, new LeviathanArt.V3(0.95f, 0.72f, 0.3f), LeviathanArt.Bell(dn - 0.62f, 0.12f) * 0.7f);
                    L.Mix(i, new LeviathanArt.V3(0.01f, 0.01f, 0.02f), S(0.5f, 0.38f, dn));
                    L.Hh[i] += 0.12f * (1f - dn * dn);
                    L.Sp[i] = 1f;
                    if (k > L.A[i]) L.A[i] = k;
                });
            }
            // the lights down each flank
            for (int side = -1; side <= 1; side += 2)
                for (float s0 = 2.4f; s0 < 44f; s0 += 0.92f)
                {
                    float x0 = side * HalfAt(s0) * 0.58f;
                    L.Disk(x0, s0, 0.15f, delegate(int i, float dn, float t)
                    {
                        float core = S(0.6f, 0.15f, dn);
                        L.Mix(i, new LeviathanArt.V3(0.8f, 0.95f, 1f), core * 0.9f);
                        L.Em[i] = Math.Max(L.Em[i], (1f - dn) * 0.95f);
                    });
                }
            return L;
        }

        // The lights as their own picture, to be added over the body: pale blue, soft.
        static FeederTex GlowOf(LeviathanArt.Layer L)
        {
            var o = new FeederTex { W = L.W, H = L.H, Px = new byte[L.W * L.H * 4] };
            for (int j = 0; j < L.H; j++)
                for (int x = 0; x < L.W; x++)
                {
                    int i = j * L.W + x, q = ((L.H - 1 - j) * L.W + x) * 4;
                    o.Px[q] = 170; o.Px[q + 1] = 228; o.Px[q + 2] = 255;
                    o.Px[q + 3] = (byte)(LeviathanArt.Clamp01(L.Em[i]) * 255f);
                }
            return o;
        }

        // One ray: v = 0 at its root, 1 at its tip. A crest ray is a thread with a small flag near the end; an oar is
        // a thread that ends in a paddle.
        static FeederTex PaintRay(bool oar)
        {
            const int W = 32, H = 192;
            var o = new FeederTex { W = W, H = H, Px = new byte[W * H * 4] };
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = Math.Abs((x + 0.5f) / W * 2f - 1f), v = (y + 0.5f) / H;
                    float half = 0.3f - 0.17f * v;
                    if (oar) half = Math.Max(0.16f - 0.06f * v, 0.92f * (float)Math.Sqrt(Math.Max(0f, 1f - LeviathanArt.Sq((v - 0.87f) / 0.125f))));
                    else half = Math.Max(half, 0.7f * (float)Math.Sqrt(Math.Max(0f, 1f - LeviathanArt.Sq((v - 0.88f) / 0.085f))));
                    float a = S(half, half - 0.12f, u) * S(1f, 0.985f, v);
                    float lit = 0.72f + 0.28f * (1f - LeviathanArt.Clamp01(u / Math.Max(0.02f, half)));
                    float pale = S(0.7f, 1f, v) * (oar ? 0.25f : 0.4f);
                    int q = (y * W + x) * 4;
                    o.Px[q] = (byte)(LeviathanArt.Clamp01((0.9f + 0.1f * pale) * lit) * 255f);
                    o.Px[q + 1] = (byte)(LeviathanArt.Clamp01((0.13f + 0.5f * pale) * lit) * 255f);
                    o.Px[q + 2] = (byte)(LeviathanArt.Clamp01((0.11f + 0.45f * pale) * lit) * 255f);
                    o.Px[q + 3] = (byte)(LeviathanArt.Clamp01(a) * 255f);
                }
            return o;
        }

        public static EnvoySkin Skin()
        {
            var skin = new EnvoySkin();
            LeviathanArt.Layer body = PaintBody();
            skin.body = body.Done(true, 0, -1, null);
            skin.glow = GlowOf(body);
            skin.ray = PaintRay(false);
            skin.oar = PaintRay(true);
            return skin;
        }
    }
}
