// The Feeder's look, as numbers and paint. Everything here is plain C# (no game or engine types) so it can run on a
// background thread while the creature is still far away, and so the same code can be compiled outside the game to
// look at the textures.
//
// The body plan (seen from above, head first): a four-finned hammerhead eel. The head is a colossal armoured
// crossbar, 22 tiles from tip to tip, its rounded ends swept a little back, a cluster of small amber eyes at each tip
// and the maw along its front edge between them, lined with blunt crushing teeth. Behind it a long sinuous eel body
// that bends with every stroke and ends in a whipping tail; two pairs of long swept-back fins, the front pair the
// larger, flex as it swims. Under water it is only a vast soft shadow. When it shows itself, the hammer breaks the
// surface and the neck behind it: slate and bruise-purple plates following the form, barnacles, old scars.
//
// Texture layout: arrays are RGBA, row 0 = the bottom row of the texture (the engine's order).
//  - Body strips: top row = the front (along = 0), bottom row = the far end.
//  - The hammer: x runs along the crossbar from tip to tip; row 0 = its back edge, the top row = its front edge.
//  - Fins: row 0 = the root, the top row = the tip.
using System;

namespace OpenSeas
{
    public class FeederTex
    {
        public int W, H;
        public byte[] Px;            // RGBA, W * H * 4
    }

    public static class FeederArt
    {
        // ------------------------------------------------------------------ geometry (cells)
        // s runs back along the spine from the head point (s = 0, the middle of the hammer's crossbar).
        public const float Snout = -3.5f;        // the front edge of the hammer, on the midline
        public const float BodyStart = -0.5f;    // the neck begins (hidden under the middle of the hammer)
        public const float BodyLength = 54f;     // tail tip: 57.5 tiles from the hammer's front to the tail
        public const float BrightEnd = 26f;      // the surfaced body art covers BodyStart .. here

        // The hammer: a crossbar across the spine at s = 0.
        public const float HammerSpan = 22f;     // tip to tip
        public const float HammerThick = 8.4f;    // front to back, on the midline
        public const float HammerThickTip = 4.4f;
        public const float HammerSweep = 2.6f;   // how far back the tips sit
        public const float EyeB = 0.86f;         // the eye clusters, as a fraction of the half span

        // Thickness (front to back) of the hammer at b (-1 .. 1 along the crossbar), with rounded ends.
        public static float HammerThickAt(float b)
        {
            float e = Math.Abs(b);
            if (e >= 1f) return 0f;
            float t = HammerThick + (HammerThickTip - HammerThick) * (float)Math.Pow(e, 1.4);
            if (e > 0.8f) { float k = (e - 0.8f) / 0.2f; t *= (float)Math.Sqrt(Math.Max(0.0, 1.0 - k * k)); }
            return t;
        }

        // How far back of the head point the crossbar's centreline sits at b (the tips are swept back).
        public static float HammerBack(float b) { return HammerSweep * b * b; }

        static readonly float[] WS = { -0.5f, 1.8f, 3.8f, 7f, 11f, 16f, 22f, 29f, 36f, 43f, 48f, 52f, 54f };
        static readonly float[] WW = { 8.6f, 10.2f, 12.0f, 12.8f, 13.2f, 12.4f, 11.2f, 9.8f, 6.4f, 3.9f, 2.2f, 1.05f, 0.3f };   // bulked where the fins join, so they grow out of the body

        // Full width of the eel body at s.
        public static float WidthAt(float s)
        {
            if (s <= WS[0]) return WW[0];
            for (int i = 1; i < WS.Length; i++)
                if (s <= WS[i]) { float t = (s - WS[i - 1]) / (WS[i] - WS[i - 1]); t = t * t * (3f - 2f * t); return WW[i - 1] + (WW[i] - WW[i - 1]) * t; }
            return WW[WW.Length - 1];
        }

        // The swimming wave: a sideways offset travelling down the body, small at the neck, whipping at the tail.
        public static float Sway(float s, float time, bool fight)
        {
            if (s <= 0f) return 0f;
            float amp = 0.15f + 2.6f * (float)Math.Pow(S(3f, BodyLength, s), 1.3);
            float w = fight ? 2.3f : 1.4f;
            return (float)Math.Sin(time * w - s * (Math.PI * 2.0 / 30.0)) * amp * (fight ? 1.15f : 1f);
        }

        // Fins: pair 0 the great front fins, pair 1 the smaller rear pair. Swept back like a shark's or a manta's.
        public const int LimbPairs = 2;
        public static readonly float[] LimbRoot = { 4.5f, 24f };     // the front fins right behind the hammer
        public static readonly float[] LimbRootOut = { 0.42f, 0.45f };     // root offset, fraction of the half width
        public static readonly float[] LimbLen = { 21f, 14f };
        public static readonly float[] LimbWidth = { 10.5f, 7.2f };         // at the root
        public static readonly float[] LimbAngle = { 54f, 47f };           // degrees out from straight back
        public static readonly float[] LimbCurl = { -46f, -38f };          // the tip bends back toward the body
        public static readonly float[] LimbWave = { 14f, 16f };            // the stroke, degrees at the tip
        public static readonly float[] LimbPhase = { 0f, 1.7f };

        // Width of a fin at fraction f of its length: a broad root, a long taper, a narrow rounded tip.
        public static float LimbWidthAt(int pair, float f)
        {
            float w = LimbWidth[pair];
            float k = (float)Math.Pow(1f - f, 0.7) * (1f + 0.25f * (float)Math.Sin(f * Math.PI));
            return w * Math.Max(0.06f, k);
        }

        // ------------------------------------------------------------------ noise and helpers
        static readonly float[] nt = new float[256 * 256];
        static FeederArt()
        {
            var r = new Random(90713);
            for (int i = 0; i < nt.Length; i++) nt[i] = (float)r.NextDouble();
        }

        static float Lerp(float a, float b, float t) { return a + (b - a) * t; }
        static float Clamp01(float x) { return x < 0f ? 0f : x > 1f ? 1f : x; }
        public static float S(float a, float b, float x) { float t = Clamp01((x - a) / (b - a)); return t * t * (3f - 2f * t); }

        static float VNoise(float x, float y)
        {
            int x0 = (int)Math.Floor(x), y0 = (int)Math.Floor(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
            float a = nt[(y0 & 255) * 256 + (x0 & 255)], b = nt[(y0 & 255) * 256 + ((x0 + 1) & 255)];
            float c = nt[((y0 + 1) & 255) * 256 + (x0 & 255)], d = nt[((y0 + 1) & 255) * 256 + ((x0 + 1) & 255)];
            return Lerp(Lerp(a, b, fx), Lerp(c, d, fx), fy);
        }

        static float Fbm(float x, float y)
        {
            return VNoise(x, y) * 0.5f + VNoise(x * 2.1f + 13f, y * 2.1f) * 0.27f + VNoise(x * 4.3f, y * 4.3f + 7f) * 0.15f + VNoise(x * 8.7f + 3f, y * 8.7f) * 0.08f;
        }

        class Canvas
        {
            public int W, H;
            public float[] R, G, B, A;
            public Canvas(int w, int h) { W = w; H = h; R = new float[w * h]; G = new float[w * h]; B = new float[w * h]; A = new float[w * h]; }
            public void Set(int i, float r, float g, float b) { R[i] = r; G[i] = g; B[i] = b; }
            public void Mix(int i, float r, float g, float b, float k)
            {
                if (k <= 0f) return; if (k > 1f) k = 1f;
                R[i] += (r - R[i]) * k; G[i] += (g - G[i]) * k; B[i] += (b - B[i]) * k;
            }
            public void Mul(int i, float k) { R[i] *= k; G[i] *= k; B[i] *= k; }
            public FeederTex Done()
            {
                var t = new FeederTex { W = W, H = H, Px = new byte[W * H * 4] };
                for (int i = 0; i < W * H; i++)
                {
                    t.Px[i * 4] = (byte)(Clamp01(R[i]) * 255f + 0.5f);
                    t.Px[i * 4 + 1] = (byte)(Clamp01(G[i]) * 255f + 0.5f);
                    t.Px[i * 4 + 2] = (byte)(Clamp01(B[i]) * 255f + 0.5f);
                    t.Px[i * 4 + 3] = (byte)(Clamp01(A[i]) * 255f + 0.5f);
                }
                return t;
            }
        }

        // Elliptic soft blob in pixel space centred at (cx, cy) (cy in rows, engine order).
        static void Blob(Canvas c, float cx, float cy, float rx, float ry, float r, float g, float b, float strength, float hardness = 0.6f)
        {
            int ix = (int)Math.Ceiling(rx), iy = (int)Math.Ceiling(ry);
            int x0 = (int)Math.Round(cx), y0 = (int)Math.Round(cy);
            for (int dy = -iy; dy <= iy; dy++)
                for (int dx = -ix; dx <= ix; dx++)
                {
                    int x = x0 + dx, y = y0 + dy;
                    if (x < 0 || y < 0 || x >= c.W || y >= c.H) continue;
                    float fx = (x - cx) / rx, fy = (y - cy) / ry;
                    float d = fx * fx + fy * fy;
                    if (d > 1f) continue;
                    c.Mix(y * c.W + x, r, g, b, strength * S(1f, hardness, d));
                }
        }

        // A stroke along a wandering path (scars, cracks): pixel space, ang in radians.
        static void Stroke(Canvas c, float x, float y, float ang, float curve, int len, float width, float r, float g, float b, float strength, float yScale = 1f)
        {
            for (int i = 0; i < len * 2; i++)
            {
                ang += curve * 0.5f;
                x += (float)Math.Cos(ang) * 0.5f; y += (float)Math.Sin(ang) * yScale * 0.5f;
                float t = (float)Math.Sin(Math.PI * i / (len * 2f));
                float w = width * (0.35f + 0.65f * t);
                int rr = (int)Math.Ceiling(w);
                for (int dy = -rr; dy <= rr; dy++)
                    for (int dx = -rr; dx <= rr; dx++)
                    {
                        int px = (int)Math.Round(x) + dx, py = (int)Math.Round(y) + dy;
                        if (px < 0 || py < 0 || px >= c.W || py >= c.H) continue;
                        float d = (float)Math.Sqrt(dx * dx + dy * dy);
                        if (d > w) continue;
                        c.Mix(py * c.W + px, r, g, b, strength * t * S(w, w * 0.4f, d));
                    }
            }
        }

        static void Barnacle(Canvas c, float x, float y, float rad, float yScale)
        {
            Blob(c, x, y, rad + 1.4f, (rad + 1.4f) * yScale, 0.06f, 0.06f, 0.07f, 0.65f);
            Blob(c, x, y, rad, rad * yScale, 0.4f, 0.39f, 0.36f, 0.9f);
            Blob(c, x - rad * 0.25f, y + rad * 0.25f * yScale, rad * 0.45f, rad * 0.45f * yScale, 0.6f, 0.59f, 0.55f, 0.45f);
            Blob(c, x, y, rad * 0.32f, rad * 0.32f * yScale, 0.1f, 0.09f, 0.09f, 0.95f, 0.3f);
        }

        static void Eye(Canvas c, float x, float y, float r, float yScale)
        {
            Blob(c, x, y, r + 2.4f, (r + 2.4f) * yScale, 0.05f, 0.03f, 0.04f, 0.9f);
            Blob(c, x, y, r, r * yScale, 0.08f, 0.07f, 0.06f, 1f, 0.3f);
            Blob(c, x, y, r * 0.72f, r * 0.72f * yScale, 0.7f, 0.54f, 0.22f, 0.55f, 0.2f);
            Blob(c, x - r * 0.35f, y + r * 0.35f * yScale, r * 0.28f, r * 0.28f * yScale, 0.97f, 0.95f, 0.88f, 0.85f, 0.1f);
        }

        // A crushing tooth: a broad blunt peg from (x, y) along (dx, dy), yellowed bone, cracked, dark at the root.
        static void BluntTooth(Canvas c, float x, float y, float dx, float dy, float len, float width, bool broken, Random rng, float dim = 1f)
        {
            float m = (float)Math.Sqrt(dx * dx + dy * dy); dx /= m; dy /= m;
            bool stained = rng.NextDouble() < 0.4;
            for (int pass = 0; pass < 2; pass++)
                for (float t = 0f; t <= len; t += 0.7f)
                {
                    float f = t / Math.Max(1f, len);
                    float w = width * (1f - 0.3f * f) * (f > 0.82f && !broken ? (float)Math.Sqrt(Math.Max(0.05f, 1f - (f - 0.82f) / 0.18f)) : 1f);
                    float cx = x + dx * t, cy = y + dy * t;
                    if (pass == 0) { Blob(c, cx, cy, w + 1.4f, w + 1.4f, 0.05f, 0.035f, 0.03f, 0.6f); continue; }
                    float tone = Lerp(0.42f, 0.66f, f) * (broken && f > 0.7f ? 0.75f : 1f) * dim;
                    if (stained) tone *= Lerp(0.8f, 1f, f);
                    Blob(c, cx, cy, w, w, tone * 1.02f, tone * 0.95f * (stained ? Lerp(0.85f, 1f, f) : 1f), tone * 0.78f, 0.95f, 0.85f);
                }
            Stroke(c, x - dy * width * 0.38f, y + dx * width * 0.38f, (float)Math.Atan2(dy, dx), 0f, (int)(len * 0.85f), width * 0.22f, 0.85f * dim, 0.82f * dim, 0.72f * dim, 0.3f);
            if (rng.NextDouble() < 0.6) Stroke(c, x + dy * width * 0.2f, y - dx * width * 0.2f, (float)Math.Atan2(dy, dx) + 0.3f, 0.04f, (int)(len * 0.7f), 0.6f, 0.16f, 0.12f, 0.09f, 0.7f);
        }

        // ------------------------------------------------------------------ shadow textures (blurred, soft)
        public static FeederTex ShadowBody()
        {
            var c = new Canvas(128, 512);
            for (int y = 0; y < c.H; y++)
            {
                float along = 1f - y / (float)(c.H - 1);
                for (int x = 0; x < c.W; x++)
                {
                    float u = x / (float)(c.W - 1);
                    float e = Math.Abs(u - 0.5f) * 2f;
                    float n = Fbm(u * 5f, along * 20f);
                    float a = (float)Math.Pow(S(1f, 0.3f, e), 1.5f) * S(0f, 0.05f, along) * S(1f, 0.88f, along);
                    int i = y * c.W + x;
                    float k = 0.85f + 0.3f * n;
                    c.Set(i, 0.012f * k, 0.03f * k, 0.045f * k);
                    c.A[i] = a * (0.86f + 0.14f * n);
                }
            }
            return c.Done();
        }

        // The hammer's shadow: x along the crossbar, y across it; soft all round.
        public static FeederTex ShadowHammer()
        {
            var c = new Canvas(256, 96);
            for (int y = 0; y < c.H; y++)
            {
                float w = y / (float)(c.H - 1);
                for (int x = 0; x < c.W; x++)
                {
                    float b = x / (float)(c.W - 1) * 2f - 1f;
                    float n = Fbm(b * 6f + 20f, w * 4f);
                    float a = (float)Math.Pow(S(0f, 0.38f, w) * S(1f, 0.62f, w), 1.2) * S(1f, 0.84f, Math.Abs(b));
                    int i = y * c.W + x;
                    c.Set(i, 0.012f, 0.03f, 0.045f);
                    c.A[i] = a * (0.88f + 0.12f * n);
                }
            }
            return c.Done();
        }

        public static FeederTex ShadowLimb()
        {
            var c = new Canvas(64, 256);
            for (int y = 0; y < c.H; y++)
            {
                float f = y / (float)(c.H - 1);
                for (int x = 0; x < c.W; x++)
                {
                    float u = x / (float)(c.W - 1);
                    float e = Math.Abs(u - 0.5f) * 2f;
                    float n = Fbm(u * 4f + 30f, f * 14f);
                    float a = (float)Math.Pow(S(1f, 0.3f, e), 1.4f) * S(0f, 0.08f, f) * S(1f, 0.8f, f);
                    int i = y * c.W + x;
                    c.Set(i, 0.012f, 0.03f, 0.045f);
                    c.A[i] = a * (0.86f + 0.14f * n);
                }
            }
            return c.Done();
        }

        public const float MawB = 0.52f;      // the maw spans this much of the half span either side of the midline
        // (The surfaced hammer, neck and fin are painted in FeederPaint.cs.)

        // ------------------------------------------------------------------ water effects and props
        public static FeederTex Ripple()
        {
            var c = new Canvas(128, 128);
            for (int y = 0; y < c.H; y++)
                for (int x = 0; x < c.W; x++)
                {
                    float dx = x / (float)(c.W - 1) * 2f - 1f, dy = y / (float)(c.H - 1) * 2f - 1f;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy);
                    float crest = (float)Math.Exp(-Math.Pow((d - 0.92f) / 0.04f, 2));
                    float trough = (float)Math.Exp(-Math.Pow((d - 0.82f) / 0.06f, 2));
                    float n = 0.8f + 0.2f * Fbm(x * 0.15f, y * 0.15f);
                    float w = crest / Math.Max(0.0001f, crest + trough * 0.4f);
                    int i = y * c.W + x;
                    c.Set(i, Lerp(0.03f, 0.82f, w), Lerp(0.08f, 0.9f, w), Lerp(0.11f, 0.94f, w));
                    c.A[i] = Clamp01(crest * 0.9f * n + trough * 0.35f);
                }
            return c.Done();
        }

        // churn = false: a soft foam ring. true: a dark swirling patch with a foaming rim.
        public static FeederTex Ring(bool churn)
        {
            var c = new Canvas(128, 128);
            for (int y = 0; y < c.H; y++)
                for (int x = 0; x < c.W; x++)
                {
                    float dx = x / (float)(c.W - 1) * 2f - 1f, dy = y / (float)(c.H - 1) * 2f - 1f;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy), th = (float)Math.Atan2(dy, dx);
                    float n = Fbm(x * 0.09f, y * 0.09f);
                    int i = y * c.W + x;
                    if (!churn)
                    {
                        float ring = (float)Math.Exp(-Math.Pow((d - 0.9f) / 0.07f, 2));
                        c.Set(i, 0.93f, 0.96f, 0.98f);
                        c.A[i] = Clamp01(ring * (0.6f + 0.6f * n));
                    }
                    else
                    {
                        float swirl = 0.5f + 0.5f * (float)Math.Sin(th * 3f + d * 9f);
                        float body = S(1f, 0.55f, d);
                        float rim = (float)Math.Exp(-Math.Pow((d - 0.85f) / 0.1f, 2)) * (0.5f + 0.5f * n);
                        float w = Clamp01(rim * 1.4f + swirl * 0.15f * body);
                        c.Set(i, Lerp(0.02f, 0.9f, w), Lerp(0.05f, 0.95f, w), Lerp(0.08f, 0.97f, w));
                        c.A[i] = Clamp01(body * (0.55f + 0.25f * swirl) + rim) * 0.9f;
                    }
                }
            return c.Done();
        }

        public static FeederTex Lane()
        {
            var c = new Canvas(64, 256);
            for (int y = 0; y < c.H; y++)
                for (int x = 0; x < c.W; x++)
                {
                    float u = Math.Abs(x / (float)(c.W - 1) * 2f - 1f), v = y / (float)(c.H - 1);
                    float n = Fbm(x * 0.2f, y * 0.05f);
                    int i = y * c.W + x;
                    c.Set(i, 0.94f, 0.96f, 0.98f);
                    c.A[i] = Clamp01(S(1f, 0.5f, u) * S(0f, 0.06f, v) * S(1f, 0.7f, v) * (0.35f + 0.75f * S(0.35f, 0.75f, n)));
                }
            return c.Done();
        }

        public static FeederTex Glow()
        {
            var c = new Canvas(32, 32);
            for (int y = 0; y < c.H; y++)
                for (int x = 0; x < c.W; x++)
                {
                    float dx = x / (float)(c.W - 1) * 2f - 1f, dy = y / (float)(c.H - 1) * 2f - 1f;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy);
                    int i = y * c.W + x;
                    c.Set(i, 1f, 1f, 1f);
                    c.A[i] = Clamp01((float)Math.Exp(-d * d * 6f) * 1.2f);
                }
            return c.Done();
        }

        public static FeederTex Blood()
        {
            var c = new Canvas(96, 96);
            for (int y = 0; y < c.H; y++)
                for (int x = 0; x < c.W; x++)
                {
                    float dx = x / (float)(c.W - 1) * 2f - 1f, dy = y / (float)(c.H - 1) * 2f - 1f;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy);
                    float n = Fbm(x * 0.07f + 3f, y * 0.07f);
                    float a = S(1f, 0.25f, d + (n - 0.5f) * 0.7f) * (0.55f + 0.45f * n);
                    int i = y * c.W + x;
                    c.Set(i, 0.36f * (0.7f + 0.4f * n), 0.03f, 0.04f);
                    c.A[i] = Clamp01(a);
                }
            return c.Done();
        }

        // A soft dark disc: a shadow falling on the water (a fin about to come down, a stone about to land).
        public static FeederTex Dark()
        {
            var c = new Canvas(96, 96);
            for (int y = 0; y < c.H; y++)
                for (int x = 0; x < c.W; x++)
                {
                    float dx = x / (float)(c.W - 1) * 2f - 1f, dy = y / (float)(c.H - 1) * 2f - 1f;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy);
                    int i = y * c.W + x;
                    c.Set(i, 0.01f, 0.02f, 0.03f);
                    c.A[i] = (float)Math.Pow(S(1f, 0.2f, d), 1.3);
                }
            return c.Done();
        }

        // Cracks running out from a centre (the shore giving way): dark jagged lines with pale broken edges.
        public static FeederTex Cracks()
        {
            var c = new Canvas(256, 256);
            var rng = new Random(4242);
            var mark = new float[c.W * c.H];
            for (int k = 0; k < 11; k++)
            {
                float ang = (float)(k / 11.0 * Math.PI * 2 + rng.NextDouble() * 0.4);
                float x = 128f, y = 128f;
                int len = 60 + rng.Next(55);
                for (int j = 0; j < len; j++)
                {
                    ang += (float)(rng.NextDouble() - 0.5) * 0.5f;
                    x += (float)Math.Cos(ang) * 1.1f; y += (float)Math.Sin(ang) * 1.1f;
                    float w = 3.2f * (1f - j / (float)len) + 0.6f;
                    int rr = (int)Math.Ceiling(w + 2f);
                    for (int dy = -rr; dy <= rr; dy++)
                        for (int dx = -rr; dx <= rr; dx++)
                        {
                            int px = (int)Math.Round(x) + dx, py = (int)Math.Round(y) + dy;
                            if (px < 0 || py < 0 || px >= c.W || py >= c.H) continue;
                            float d = (float)Math.Sqrt(dx * dx + dy * dy);
                            int i = py * c.W + px;
                            if (d <= w) mark[i] = Math.Max(mark[i], 1f);
                            else if (d <= w + 2f) mark[i] = Math.Max(mark[i], 0.4f);
                        }
                }
            }
            for (int i = 0; i < c.W * c.H; i++)
            {
                if (mark[i] >= 1f) { c.Set(i, 0.05f, 0.04f, 0.03f); c.A[i] = 0.92f; }
                else if (mark[i] > 0f) { c.Set(i, 0.6f, 0.55f, 0.48f); c.A[i] = 0.35f; }
            }
            return c.Done();
        }

        // A torn-up boulder in flight: rough grey stone, darker underneath.
        public static FeederTex Stone()
        {
            var c = new Canvas(64, 64);
            for (int y = 0; y < c.H; y++)
                for (int x = 0; x < c.W; x++)
                {
                    float dx = x / (float)(c.W - 1) * 2f - 1f, dy = y / (float)(c.H - 1) * 2f - 1f;
                    float ang = (float)Math.Atan2(dy, dx);
                    float rad = 0.78f + 0.14f * (float)Math.Sin(ang * 3f + 1f) + 0.08f * (float)Math.Sin(ang * 7f);
                    float d = (float)Math.Sqrt(dx * dx + dy * dy) / rad;
                    float n = Fbm(x * 0.2f, y * 0.2f);
                    float lit = 0.55f + 0.35f * (dy * 0.6f - dx * 0.3f) + 0.2f * (n - 0.5f);
                    int i = y * c.W + x;
                    c.Set(i, 0.42f * lit, 0.4f * lit, 0.37f * lit);
                    c.A[i] = S(1f, 0.92f, d);
                }
            return c.Done();
        }

        // A carcass in its jaws or in the air: a ragged dark-red lump with pale bone showing.
        public static FeederTex Carcass()
        {
            var c = new Canvas(96, 96);
            var rng = new Random(313);
            for (int y = 0; y < c.H; y++)
                for (int x = 0; x < c.W; x++)
                {
                    float dx = x / (float)(c.W - 1) * 2f - 1f, dy = y / (float)(c.H - 1) * 2f - 1f;
                    float ang = (float)Math.Atan2(dy, dx);
                    float n = Fbm(x * 0.08f, y * 0.08f);
                    float rad = 0.72f + 0.2f * (float)Math.Sin(ang * 2f) + 0.12f * (n - 0.5f);
                    float d = (float)Math.Sqrt(dx * dx * 0.7f + dy * dy) / rad;
                    float lit = 0.6f + 0.3f * dy + 0.25f * (n - 0.5f);
                    int i = y * c.W + x;
                    c.Set(i, 0.4f * lit, 0.1f * lit, 0.1f * lit);
                    c.Mix(i, 0.3f * lit, 0.27f * lit, 0.26f * lit, S(0.55f, 0.75f, Fbm(x * 0.15f + 9f, y * 0.15f)) * 0.7f);
                    c.A[i] = S(1f, 0.85f, d);
                }
            for (int k = 0; k < 4; k++)
                Stroke(c, 30f + (float)rng.NextDouble() * 36f, 30f + (float)rng.NextDouble() * 36f, (float)(rng.NextDouble() * Math.PI * 2), 0f, 22, 2.2f, 0.82f, 0.78f, 0.68f, 0.9f);
            return c.Done();
        }
    }
}
