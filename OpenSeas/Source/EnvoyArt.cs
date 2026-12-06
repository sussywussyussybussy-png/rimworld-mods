// The King of Herrings' look, as numbers and paint (plain C#, on LeviathanArt's canvas, off the main thread).
// Seen from above, head first: a blunt head with a big round silver eye on each side; a ribbon of mirror silver as
// long as a street, blue-grey down the back, with the dark dashes and bars an oarfish has; the red dorsal fin as a
// ribbed line down the whole of its back; a row of pale lights down each flank. Its crest (the long red rays that
// stream from its head) and its two oars (the long fins that end in paddles) are painted apart, each as one ray, and
// the drawer hangs them on it so they can move.
//
// It is a king, and not of this water. Its flank is plated in small mirror scales, each catching the light a little
// differently; its edges run through the colours of oil on water; its back is lapis, flecked with gold beside the red
// fin. On its brow sits a crown: a band of gold with a red stone, and five points of red and gold standing out from
// it. Three more pictures are painted for the drawer to lay over the body and slide along it: the SHEEN (long bright
// streaks, the mirror catching light as it moves), the IRIS (the colours of its edges, which shift), and the PULSE (a
// soft band of light for each row of its flank lights to pass down the body).
using System;

namespace OpenSeas
{
    public class EnvoySkin { public FeederTex body, glow, ray, oar, sheen, iris, pulse, rayGlow; }

    public static class EnvoyArt
    {
        public const float BodyLength = 46f, Front = -0.8f, Total = BodyLength + 0.4f - Front;     // the texture covers Front .. BodyLength + 0.4
        public const float MeshWidth = 4.4f;
        public const float EyeS = 0.95f, EyeX = 0.8f;
        public const float SheenPeriod = 9f, IrisPeriod = 14f, PulsePeriod = 15f;     // cells of body one strip of each overlay covers
        public const float LightAt = 0.58f;                         // the flank lights: this far out from the spine, of the hull's half width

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
            const int W = 192, H = 2048;
            var L = new LeviathanArt.Layer(W, H, Front, Total, delegate(float s) { return MeshWidth * 0.5f; });
            var silver = new LeviathanArt.V3(0.76f, 0.81f, 0.86f);
            var white = new LeviathanArt.V3(0.96f, 0.98f, 1f);
            var back = new LeviathanArt.V3(0.33f, 0.43f, 0.58f);
            var ink = new LeviathanArt.V3(0.13f, 0.17f, 0.26f);
            var red = new LeviathanArt.V3(0.88f, 0.12f, 0.10f);
            var redDark = new LeviathanArt.V3(0.5f, 0.05f, 0.07f);
            var lapis = new LeviathanArt.V3(0.10f, 0.19f, 0.52f);
            var gold = new LeviathanArt.V3(0.98f, 0.80f, 0.34f);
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
                    // plated: small mirror scales in rows, each a little brighter or darker than the next, with a dark seam
                    float sc1, sc2; LeviathanArt.Cell(x * 6.5f + 2f, s * 4.6f, out sc1, out sc2);
                    float plate = 0.5f + 0.5f * LeviathanArt.Sin(LeviathanArt.Fbm(x * 2.4f + 50f, s * 1.7f) * 19f) * (1f - sc1 * 1.4f);
                    float scaled = S(0.2f, 0.45f, r) * S(1f, 0.85f, r);
                    c = c * (1f + scaled * (plate - 0.5f) * 0.2f);
                    c = LeviathanArt.V3.Mix(c, ink * 1.8f, scaled * S(0.1f, 0.02f, sc2 - sc1) * 0.22f);
                    // the back is lapis, and flecked with gold beside the fin
                    c = LeviathanArt.V3.Mix(c, lapis * (0.8f + 0.5f * n), S(0.36f, 0.05f, r) * 0.7f * S(1.8f, 3.2f, s));
                    float g1, g2; LeviathanArt.Cell(x * 8f + 31f, s * 8f, out g1, out g2);
                    float fleck = S(0.13f, 0.06f, g1) * LeviathanArt.Bell(r - 0.2f, 0.13f) * S(0.4f, 0.6f, fine);
                    c = LeviathanArt.V3.Mix(c, gold, fleck * 0.85f);
                    // its edges run through the colours of oil on water
                    float hue = s * 0.21f + r * 1.5f + n * 1.2f;
                    var oil = new LeviathanArt.V3(0.6f + 0.4f * LeviathanArt.Sin(hue * 6.283f), 0.6f + 0.4f * LeviathanArt.Sin(hue * 6.283f + 2.094f), 0.6f + 0.4f * LeviathanArt.Sin(hue * 6.283f + 4.189f));
                    c = LeviathanArt.V3.Mix(c, oil, S(0.72f, 0.97f, r) * 0.55f);
                    c = LeviathanArt.V3.Mix(c, ink * 1.3f, S(0.95f, 1f, r) * 0.35f);
                    float h = 0.36f * (float)Math.Sqrt(Math.Max(0f, 1f - r * r)) * Math.Min(1f, hull / 1.1f) + 0.05f;
                    // the dorsal fin: a red ribbed line down the middle of the back, from just behind the brow to the tail
                    float finK = LeviathanArt.Bell(ax, 0.12f + 0.03f * LeviathanArt.Sin(s * 2.1f)) * S(0.45f, 0.9f, s);
                    float rib = 0.5f + 0.5f * LeviathanArt.Sin(s * 17f);
                    c = LeviathanArt.V3.Mix(c, LeviathanArt.V3.Mix(redDark, red, 0.35f + 0.65f * rib), finK);
                    h += 0.17f * finK * (0.7f + 0.3f * rib);
                    h += scaled * (plate - 0.5f) * 0.02f;
                    L.Set(i, c); L.A[i] = S(-0.04f, 0.03f, d); L.Hh[i] = h; L.Sp[i] = 1f - 0.6f * finK;
                }
            }
            // the crown, lying on its head as a crown is seen from above: five gold points laid back from the band, the
            // middle one longest, a line of red enamel down each and a bead of light on its end; then the band they
            // spring from, chased gold, with a red stone in the middle.
            float[] pointX = { -0.84f, -0.44f, 0f, 0.44f, 0.84f }, pointLen = { 0.95f, 1.3f, 1.7f, 1.3f, 0.95f };
            for (int k = 0; k < 5; k++)
            {
                float bx = pointX[k], bs = 1.66f + 0.3f * bx * bx;
                float ex = bx * 1.28f, es = bs + pointLen[k];
                L.Seg(bx, bs, 0.115f, ex, es, 0.03f, 0f, 1f);
                L.End(delegate(int i, float dn, float t)
                {
                    float kk = S(1f, 0.55f, dn);
                    L.Mix(i, LeviathanArt.V3.Mix(gold * 0.8f, gold, t) * (1.12f - 0.4f * dn), kk);
                    L.Mix(i, red, kk * S(0.3f, 0f, dn) * S(0.15f, 0.4f, t) * S(0.9f, 0.6f, t) * 0.8f);      // a line of red enamel down each
                    L.Hh[i] = Math.Max(L.Hh[i], (0.42f - 0.2f * t) * (1f - dn * dn) * kk + 0.02f);
                    L.Sp[i] = 1f;
                    L.Em[i] = Math.Max(L.Em[i], S(0.6f, 1f, t) * (1f - dn) * 0.5f);
                    if (kk > L.A[i]) L.A[i] = kk;
                });
                L.Disk(ex, es, 0.1f, delegate(int i, float dn, float t)
                {
                    float kk = S(1f, 0.6f, dn);
                    L.Mix(i, new LeviathanArt.V3(1f, 0.95f, 0.75f), kk);
                    L.Hh[i] = Math.Max(L.Hh[i], 0.3f * (1f - dn * dn));
                    L.Em[i] = Math.Max(L.Em[i], (1f - dn) * 0.9f);
                    if (kk > L.A[i]) L.A[i] = kk;
                });
            }
            L.Curve(new[] { -0.98f, 1.95f, -0.5f, 1.73f, 0f, 1.66f, 0.5f, 1.73f, 0.98f, 1.95f }, delegate(float t) { return 0.13f; }, 8);
            L.End(delegate(int i, float dn, float t)
            {
                float kk = S(1f, 0.7f, dn);
                float chase = 0.5f + 0.5f * LeviathanArt.Sin(t * 50f);
                L.Mix(i, gold * (0.75f + 0.35f * chase) * (1.05f - 0.3f * dn), kk);
                L.Hh[i] = Math.Max(L.Hh[i], 0.5f * (1f - dn * dn) * kk);
                L.Sp[i] = 1f;
            });
            L.Disk(0f, 1.66f, 0.17f, delegate(int i, float dn, float t)
            {
                float kk = S(1f, 0.8f, dn);
                L.Mix(i, LeviathanArt.V3.Mix(new LeviathanArt.V3(1f, 0.35f, 0.3f), redDark, S(0.1f, 0.9f, dn)), kk);
                L.Hh[i] = Math.Max(L.Hh[i], 0.62f * (1f - dn * dn));
                L.Sp[i] = 1f;
                L.Em[i] = Math.Max(L.Em[i], (1f - dn) * 0.7f);
            });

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
                    float x0 = side * HalfAt(s0) * LightAt;
                    L.Disk(x0, s0, 0.15f, delegate(int i, float dn, float t)
                    {
                        float core = S(0.6f, 0.15f, dn);
                        L.Mix(i, new LeviathanArt.V3(0.8f, 0.95f, 1f), core * 0.9f);
                        L.Em[i] = Math.Max(L.Em[i], (1f - dn) * 0.95f);
                    });
                }
            // and a smaller light between each pair, nearer the edge
            for (int side = -1; side <= 1; side += 2)
                for (float s0 = 2.86f; s0 < 43f; s0 += 0.92f)
                {
                    float x0 = side * HalfAt(s0) * 0.8f;
                    L.Disk(x0, s0, 0.08f, delegate(int i, float dn, float t)
                    {
                        L.Mix(i, new LeviathanArt.V3(0.85f, 0.8f, 1f), S(0.6f, 0.15f, dn) * 0.8f);
                        L.Em[i] = Math.Max(L.Em[i], (1f - dn) * 0.6f);
                    });
                }
            return L;
        }

        // ---- the overlays the drawer slides along the body. Each is a strip across the hull (u) that repeats along it (v).
        static FeederTex Strip(int W, int H, Func<float, float, float[]> f)
        {
            var o = new FeederTex { W = W, H = H, Px = new byte[W * H * 4] };
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float[] c = f((x + 0.5f) / W, (y + 0.5f) / H);
                    int q = (y * W + x) * 4;
                    for (int k = 0; k < 4; k++) o.Px[q + k] = (byte)(LeviathanArt.Clamp01(c[k]) * 255f);
                }
            return o;
        }

        // Noise that joins up with itself after one turn of v.
        static float Loop(float u, float v, float freq, float seed)
        {
            float a = v * 6.2832f;
            return LeviathanArt.Fbm(u * freq + seed + LeviathanArt.Cos(a) * 1.3f, seed * 1.7f + LeviathanArt.Sin(a) * 1.3f + u * 0.4f);
        }

        // The mirror catching the light: long streaks down each flank, none on the back or the very edge.
        static FeederTex PaintSheen()
        {
            return Strip(48, 256, delegate(float u, float v)
            {
                float r = Math.Abs(u * 2f - 1f);
                float flank = LeviathanArt.Bell(r - 0.58f, 0.2f);
                float n = Loop(u, v, 3f, 5f), n2 = Loop(u, v, 9f, 21f);
                float streak = S(0.5f, 0.72f, n) * (0.6f + 0.6f * n2);
                float glint = S(0.78f, 0.84f, n2) * S(0.45f, 0.6f, n);
                return new[] { 0.9f, 0.96f, 1f, flank * (streak * 0.8f + glint) };
            });
        }

        // Oil on water at its edges: the colours go round once in the strip.
        static FeederTex PaintIris()
        {
            return Strip(48, 256, delegate(float u, float v)
            {
                float r = Math.Abs(u * 2f - 1f);
                float edge = S(0.6f, 0.9f, r) * S(1f, 0.93f, r);
                float hue = (v + r * 0.35f + 0.15f * Loop(u, v, 2f, 40f)) * 6.2832f;
                float k = 0.55f + 0.45f * Loop(u, v, 5f, 60f);
                return new[] { 0.55f + 0.45f * LeviathanArt.Sin(hue), 0.55f + 0.45f * LeviathanArt.Sin(hue + 2.094f), 0.55f + 0.45f * LeviathanArt.Sin(hue + 4.189f), edge * k };
            });
        }

        // One pulse of its flank lights: a soft band on each row of lights, with a long tail behind it.
        static FeederTex PaintPulse()
        {
            return Strip(48, 256, delegate(float u, float v)
            {
                float r = Math.Abs(u * 2f - 1f);
                float row = LeviathanArt.Bell(r - LightAt, 0.13f) + 0.6f * LeviathanArt.Bell(r - 0.8f, 0.08f);
                float head = LeviathanArt.Bell(v - 0.2f, 0.035f), tail = v > 0.2f ? LeviathanArt.Exp(-(v - 0.2f) * 7f) * 0.6f : 0f;
                return new[] { 1f, 1f, 1f, row * Math.Max(head, tail) };
            });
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

        // One ray: v = 0 at its root, 1 at its tip. A crest ray is a spine of red with a thin web of membrane either
        // side of it that the water shows through, ribbed, and a flag near the end that pales to gold. An oar is a
        // spine that ends in a paddle, webbed the same. glow: only the parts that give light (the spine and the flag).
        static FeederTex PaintRay(bool oar, bool glow)
        {
            const int W = 48, H = 256;
            var o = new FeederTex { W = W, H = H, Px = new byte[W * H * 4] };
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = Math.Abs((x + 0.5f) / W * 2f - 1f), v = (y + 0.5f) / H;
                    float spine = (oar ? 0.11f : 0.1f) * (1f - 0.55f * v);
                    float web = oar ? 0.3f * S(0f, 0.12f, v) * S(0.75f, 0.45f, v) : (0.5f - 0.2f * v) * S(0f, 0.08f, v);
                    float flagMid = oar ? 0.86f : 0.88f, flagLen = oar ? 0.135f : 0.1f;
                    float flag = (oar ? 0.95f : 0.8f) * (float)Math.Sqrt(Math.Max(0f, 1f - LeviathanArt.Sq((v - flagMid) / flagLen)));
                    float edge = web * (0.88f + 0.12f * LeviathanArt.Sin(v * 70f));                 // a scalloped edge
                    float inSpine = S(spine, spine * 0.4f, u);
                    float inWeb = S(edge, edge - 0.1f, u);
                    float inFlag = S(flag, flag - 0.14f, u);
                    float rib = 0.5f + 0.5f * LeviathanArt.Sin((v * 46f - u * 5f) * (oar ? 0.8f : 1f));
                    float a = Math.Max(inSpine, Math.Max(inWeb * (0.3f + 0.22f * rib), inFlag * (0.78f + 0.2f * rib)));
                    a *= S(1f, 0.985f, v);
                    float pale = Math.Max(S(0.7f, 1f, v) * (oar ? 0.3f : 0.5f), inFlag * 0.35f);
                    float lit = 0.6f + 0.4f * Math.Max(inSpine, inFlag * (1f - LeviathanArt.Clamp01(u / Math.Max(0.02f, flag))));
                    float r = (0.92f + 0.08f * pale) * lit, g = (0.1f + 0.62f * pale + 0.08f * rib * inWeb) * lit, b = (0.1f + 0.3f * pale) * lit;
                    if (glow) { a = Math.Max(inSpine * (0.35f + 0.65f * v), inFlag) * S(1f, 0.985f, v); r = 1f; g = 0.45f + 0.4f * pale; b = 0.35f + 0.3f * pale; }
                    int q = (y * W + x) * 4;
                    o.Px[q] = (byte)(LeviathanArt.Clamp01(r) * 255f);
                    o.Px[q + 1] = (byte)(LeviathanArt.Clamp01(g) * 255f);
                    o.Px[q + 2] = (byte)(LeviathanArt.Clamp01(b) * 255f);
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
            skin.ray = PaintRay(false, false);
            skin.oar = PaintRay(true, false);
            skin.rayGlow = PaintRay(false, true);
            skin.sheen = PaintSheen();
            skin.iris = PaintIris();
            skin.pulse = PaintPulse();
            return skin;
        }
    }
}
