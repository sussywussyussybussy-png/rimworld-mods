// FISH ART: the picture of a swimming fish, painted from a description of the fish (FishSpec).
//
// Plain C# (no game or engine types), like LeviathanArt: it can be compiled into a preview tool
// (Design/fish-preview/tool) as well as the mod. FishKinds.cs turns what it makes into textures.
//
// Three views are painted, as the game wants them for an animal: east (the fish seen from the side, head to
// the right), south (seen from above, head toward the bottom) and north (from above, head toward the top).
// West is east mirrored by the game. A flat fish (a flounder) is seen from above in all three.
//
// The fish is described in its own frame: u runs along it (head at the positive end), v across it. Each
// sample asks Shade() what is there: nothing, or a part (body, fin, eye, line) and its colour. Where two
// parts meet, or a part meets nothing, a dark outline is drawn, as on the game's own animals.
using System;

namespace OpenSeas
{
    public class FishSprite
    {
        public int W, H;
        public byte[] Px;       // RGBA, row 0 at the bottom
    }

    public class FishSpec
    {
        public string key = "fish";
        public int seed = 1;

        // colours, 0..1
        public float[] back = { 0.25f, 0.35f, 0.42f };
        public float[] side = { 0.55f, 0.62f, 0.66f };
        public float[] belly = { 0.86f, 0.88f, 0.86f };
        public float[] fin = { 0.35f, 0.42f, 0.46f };
        public float[] accent = { 0.2f, 0.25f, 0.3f };

        public const int None = 0, Spots = 1, Bars = 2, Stripe = 3, Mottle = 4, Saddles = 5;
        public int pattern = None;
        public float patternAmt = 0.5f;

        // the body, seen from the side
        public float bodyLen = 1.2f;    // nose to the root of the tail, in canvas units (the canvas is 2 wide)
        public float height = 0.26f;    // half its depth at the deepest
        public float peak = 0.6f;       // where it is deepest, 0 at the tail, 1 at the nose
        public float blunt = 0.75f;     // lower is a blunter head and a thicker tail root
        public float ped = 0.2f;        // the tail root's thickness, as a share of the depth
        public float sag = 0.1f;        // how much deeper the belly is than the back

        public const int Forked = 0, Crescent = 1, Round = 2, Square = 3, Shark = 4, Eel = 5, Fan = 6;
        public int tail = Forked;
        public float tailLen = 0.3f, tailH = 0.26f;

        public const int Tri = 0, Sail = 1, Low = 2, Spiky = 3;
        public int dorsal = Tri;
        public float d0 = 0.35f, d1 = 0.68f, dh = 0.14f;    // from, to (0 tail .. 1 nose), height
        public float d2 = 0f;                                // a second small dorsal fin's height, behind the first
        public float a0 = 0.2f, a1 = 0.42f, ah = 0.09f;     // the anal fin
        public float pec = 0.16f;       // the pectoral fin's length
        public float pelvic = 0.07f;
        public float bill = 0f;         // a marlin's
        public float barbels = 0f;      // a catfish's whiskers
        public float chin = 0f;         // a cod's
        public float teeth = 0f;        // a piranha's
        public float spines = 0f;       // a toxfish's
        public float eye = 0.045f;
        public float jaw = 0f;          // an underslung lower jaw
        public float claws = 0f;        // a lobster's: two pincers held out ahead of it

        // seen from above
        public float topW = 0.11f;      // half its width
        public float headW = 1f;        // a broad head (a catfish): the width forward of the middle is times this
        public bool flat;               // a flatfish: always seen from above, with a fringe of fin
    }

    public static class FishArt
    {
        public const int East = 0, South = 1, North = 2;

        const int SS = 2;       // samples per pixel, each way

        // what a sample is
        const int Nothing = 0, RBody = 1, RTail = 2, RDorsal = 3, RAnal = 4, RPec = 5, REye = 6, RLine = 7, RBill = 8, RPelvic = 9, RFringe = 10, RTeeth = 11;

        struct Hit { public int part; public float r, g, b; }

        public static FishSprite Render(FishSpec s, int view, int size)
        {
            int n = size * SS;
            var part = new byte[n * n];
            var col = new float[n * n * 3];
            Frame f = new Frame(s);
            bool top = s.flat || view != East;
            for (int py = 0; py < n; py++)
                for (int px = 0; px < n; px++)
                {
                    float x = ((px + 0.5f) / n) * 2f - 1f, y = ((py + 0.5f) / n) * 2f - 1f;
                    float u, v;
                    if (view == East) { u = x; v = y; }
                    else if (view == South) { u = -y; v = x; }
                    else { u = y; v = -x; }
                    u *= f.scale; v *= f.scale;
                    Hit h = top ? ShadeTop(s, f, u, v) : ShadeSide(s, f, u, v);
                    int at = py * n + px;
                    part[at] = (byte)h.part;
                    col[at * 3] = h.r; col[at * 3 + 1] = h.g; col[at * 3 + 2] = h.b;
                }

            // the outline: where a part ends
            int rad = Math.Max(1, (int)Math.Round(n / 128.0 * 1.6));
            int[] ox = { rad, -rad, 0, 0, rad * 7 / 10, -rad * 7 / 10, rad * 7 / 10, -rad * 7 / 10 };
            int[] oy = { 0, 0, rad, -rad, rad * 7 / 10, rad * 7 / 10, -rad * 7 / 10, -rad * 7 / 10 };
            var alpha = new float[n * n];
            var outc = new float[n * n * 3];
            for (int py = 0; py < n; py++)
                for (int px = 0; px < n; px++)
                {
                    int at = py * n + px;
                    int me = part[at];
                    bool edge = false; int other = 0, src = at;
                    for (int k = 0; k < 8; k++)
                    {
                        int qx = px + ox[k], qy = py + oy[k];
                        int o = (qx < 0 || qy < 0 || qx >= n || qy >= n) ? Nothing : part[qy * n + qx];
                        if (o == me) continue;
                        if (me == Nothing) { edge = true; other = o; src = qy * n + qx; break; }
                        if (o == Nothing) { edge = true; break; }
                        // inside: a line only between parts that are drawn apart
                        if (Apart(me, o) && me < o) { edge = true; break; }
                    }
                    if (me == Nothing && !edge) continue;
                    alpha[at] = 1f;
                    if (edge)
                    {
                        // a dark shade of what is there
                        float r = col[src * 3], g = col[src * 3 + 1], b = col[src * 3 + 2];
                        outc[at * 3] = r * 0.16f + 0.03f; outc[at * 3 + 1] = g * 0.16f + 0.035f; outc[at * 3 + 2] = b * 0.18f + 0.05f;
                    }
                    else { outc[at * 3] = col[at * 3]; outc[at * 3 + 1] = col[at * 3 + 1]; outc[at * 3 + 2] = col[at * 3 + 2]; }
                }

            // down to size
            var sp = new FishSprite { W = size, H = size, Px = new byte[size * size * 4] };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float a = 0f, r = 0f, g = 0f, b = 0f;
                    for (int j = 0; j < SS; j++)
                        for (int i = 0; i < SS; i++)
                        {
                            int at = (y * SS + j) * n + x * SS + i;
                            float w = alpha[at];
                            a += w; r += outc[at * 3] * w; g += outc[at * 3 + 1] * w; b += outc[at * 3 + 2] * w;
                        }
                    int o = (y * size + x) * 4;
                    if (a <= 0f) continue;
                    sp.Px[o] = B(r / a); sp.Px[o + 1] = B(g / a); sp.Px[o + 2] = B(b / a); sp.Px[o + 3] = B(a / (SS * SS));
                }
            return sp;
        }

        static bool Apart(int a, int b)
        {
            if (a == RLine || b == RLine) return false;
            return true;
        }

        static byte B(float v) { return (byte)(v <= 0f ? 0 : v >= 1f ? 255 : (int)(v * 255f + 0.5f)); }

        // ---- where things are along the fish

        class Frame
        {
            public float uT, uN, tip, scale = 1f;
            public Frame(FishSpec s)
            {
                float total = s.bodyLen + s.tailLen + s.bill + s.claws;
                float left = -total / 2f;
                tip = left; uT = left + s.tailLen; uN = uT + s.bodyLen;
                float reach = Math.Max(total / 2f, s.height + s.dh + 0.05f);
                if (s.flat) reach = Math.Max(reach, s.topW + 0.14f);
                scale = reach > 0.9f ? reach / 0.9f : 1f;
            }
            public float T(float u) { return (u - uT) / (uN - uT); }
        }

        static float Clamp01(float x) { return x < 0f ? 0f : x > 1f ? 1f : x; }
        static float Smooth(float x) { x = Clamp01(x); return x * x * (3f - 2f * x); }
        static float Lerp(float a, float b, float t) { return a + (b - a) * t; }
        static float Pow(float a, float b) { return (float)Math.Pow(a <= 0f ? 0f : a, b); }
        static float Sin(float a) { return (float)Math.Sin(a); }
        const float Pi = 3.14159265f;

        // 0 at the tail root and the nose, 1 at the deepest
        static float Profile(float t, float peak, float blunt)
        {
            if (t <= 0f || t >= 1f) return 0f;
            float k = (float)(Math.Log(0.5) / Math.Log(Math.Max(0.05, Math.Min(0.95, peak))));
            return Pow(Sin(Pi * Pow(t, k)), blunt);
        }

        // the body's half depth at t, seen from the side
        static float Depth(FishSpec s, float t)
        {
            if (t < 0f || t > 1f) return 0f;
            float f = Profile(t, s.peak, s.blunt);
            float root = s.ped * (1f - Smooth(t / 0.45f));
            float d = s.height * Math.Max(f, root);
            if (s.spines > 0f)
            {
                float saw = Math.Abs(Sin(t * 46f + s.seed));
                d += s.height * s.spines * Pow(saw, 6f) * Smooth(t / 0.15f) * Smooth((0.93f - t) / 0.2f);
            }
            return d;
        }

        static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 1274126177;
                h = (h ^ (h >> 13)) * 1274126177;
                h ^= h >> 16;
                return (h & 0xFFFF) / 65535f;
            }
        }

        // smooth noise, 0..1
        static float Noise(float x, float y, int seed)
        {
            int xi = (int)Math.Floor(x), yi = (int)Math.Floor(y);
            float fx = x - xi, fy = y - yi;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            float a = Hash(xi, yi, seed), b = Hash(xi + 1, yi, seed), c = Hash(xi, yi + 1, seed), d = Hash(xi + 1, yi + 1, seed);
            return Lerp(Lerp(a, b, fx), Lerp(c, d, fx), fy);
        }

        static float SegDist(float px, float py, float ax, float ay, float bx, float by)
        {
            float dx = bx - ax, dy = by - ay;
            float l = dx * dx + dy * dy;
            float t = l <= 0f ? 0f : Clamp01(((px - ax) * dx + (py - ay) * dy) / l);
            float qx = ax + dx * t - px, qy = ay + dy * t - py;
            return (float)Math.Sqrt(qx * qx + qy * qy);
        }

        static Hit Make(int part, float[] c, float mul)
        {
            return new Hit { part = part, r = c[0] * mul, g = c[1] * mul, b = c[2] * mul };
        }

        static Hit Mix(int part, float[] a, float[] b, float t, float mul)
        {
            return new Hit { part = part, r = Lerp(a[0], b[0], t) * mul, g = Lerp(a[1], b[1], t) * mul, b = Lerp(a[2], b[2], t) * mul };
        }

        // the markings: how much of the accent colour is here (0..1). vn is -1 at the belly, 1 at the back.
        static float Marking(FishSpec s, float t, float vn)
        {
            switch (s.pattern)
            {
                case FishSpec.Spots:
                {
                    float nz = Noise(t * 22f, vn * 6f, s.seed);
                    return vn > -0.25f ? Smooth((nz - 0.68f) / 0.08f) * s.patternAmt : 0f;
                }
                case FishSpec.Bars:
                {
                    float w = Sin(t * 30f + Noise(t * 5f, vn * 2f, s.seed) * 2f);
                    return Smooth((w - 0.35f) / 0.25f) * Smooth((vn + 0.35f) / 0.5f) * s.patternAmt;
                }
                case FishSpec.Stripe:
                    return Smooth((0.2f - Math.Abs(vn - 0.02f)) / 0.1f) * Smooth(t / 0.12f) * Smooth((0.92f - t) / 0.1f) * s.patternAmt;
                case FishSpec.Mottle:
                {
                    float nz = Noise(t * 11f, vn * 3.5f, s.seed) * 0.65f + Noise(t * 27f, vn * 8f, s.seed + 7) * 0.35f;
                    return Smooth((nz - 0.5f) / 0.12f) * Smooth((vn + 0.5f) / 0.5f) * s.patternAmt;
                }
                case FishSpec.Saddles:
                {
                    float w = Sin(t * 19f + 1f);
                    return Smooth((w - 0.2f) / 0.3f) * Smooth((vn - 0.1f) / 0.4f) * s.patternAmt;
                }
            }
            return 0f;
        }

        // ---- from the side

        static Hit ShadeSide(FishSpec s, Frame f, float u, float v)
        {
            float t = f.T(u);
            float d = Depth(s, t);
            float cy = -s.sag * s.height * Profile(Clamp01(t), s.peak, 1f);     // the belly hangs
            float eyeU = f.uN - s.bodyLen * 0.11f, eyeT = f.T(eyeU);
            float eyeV = -s.sag * s.height * Profile(eyeT, s.peak, 1f) + Depth(s, eyeT) * 0.3f;

            // the eye
            float ed = (float)Math.Sqrt((u - eyeU) * (u - eyeU) + (v - eyeV) * (v - eyeV));
            if (ed < s.eye)
            {
                if (ed < s.eye * 0.58f)
                {
                    float hx = u - (eyeU + s.eye * 0.2f), hy = v - (eyeV + s.eye * 0.22f);
                    if (hx * hx + hy * hy < s.eye * s.eye * 0.03f) return new Hit { part = REye, r = 1f, g = 1f, b = 1f };
                    return new Hit { part = REye, r = 0.05f, g = 0.05f, b = 0.07f };
                }
                return new Hit { part = REye, r = 0.93f, g = 0.9f, b = 0.78f };
            }

            bool inBody = t > 0f && t < 1f && Math.Abs(v - cy) < d;
            float mouthU0 = f.uN - s.bodyLen * 0.004f, mouthU1 = f.uN - s.bodyLen * 0.085f;
            float mouthV = cy - s.height * (0.1f + s.jaw * 0.25f);

            // teeth, along the mouth
            if (s.teeth > 0f && u < mouthU0 && u > mouthU1 - 0.01f)
            {
                float along = (mouthU0 - u) / (mouthU0 - mouthU1);
                float my = Lerp(-s.sag * s.height * Profile(0.997f, s.peak, 1f), mouthV, along);
                float tri = Math.Abs(((along * 5f) % 1f) - 0.5f) * 2f;
                if (v < my && v > my - s.teeth * (1f - tri)) return new Hit { part = RTeeth, r = 0.96f, g = 0.95f, b = 0.9f };
            }

            // the pectoral fin, on the flank
            if (s.pec > 0f && inBody)
            {
                float pu = f.uN - s.bodyLen * 0.3f, pv = cy - d * 0.35f;
                float du = pu - u, dv = pv - v;
                // a leaf lying back and down
                float along = du * 0.94f + dv * 0.34f, across = -du * 0.34f + dv * 0.94f;
                float q = along / s.pec;
                if (q > 0f && q < 1f && Math.Abs(across) < s.pec * 0.34f * Sin(Pi * Pow(q, 0.7f)))
                {
                    float ray = 0.9f + 0.1f * Sin(across / s.pec * 60f);
                    return Make(RPec, s.fin, (0.95f + 0.25f * q) * ray);
                }
            }

            if (inBody)
            {
                float vn = (v - cy) / d;
                // back, flank, belly
                float[] top = s.back, mid = s.side, low = s.belly;
                float r, g, b;
                if (vn > 0.1f) { float k = Smooth((vn - 0.1f) / 0.55f); r = Lerp(mid[0], top[0], k); g = Lerp(mid[1], top[1], k); b = Lerp(mid[2], top[2], k); }
                else { float k = Smooth((0.1f - vn) / 0.6f); r = Lerp(mid[0], low[0], k); g = Lerp(mid[1], low[1], k); b = Lerp(mid[2], low[2], k); }
                float m = Marking(s, t, vn);
                if (m > 0f) { r = Lerp(r, s.accent[0], m); g = Lerp(g, s.accent[1], m); b = Lerp(b, s.accent[2], m); }
                // light along the upper flank, dark at the rim
                float shine = Smooth((0.16f - Math.Abs(vn - 0.38f)) / 0.16f) * 0.16f * Smooth(t / 0.2f);
                float rim = 1f - 0.2f * Pow(Math.Abs(vn), 3f);
                // scales: a faint grain
                float grain = 1f + (Noise(t * 70f, vn * 16f, s.seed + 3) - 0.5f) * 0.07f;
                r = (r + shine) * rim * grain; g = (g + shine) * rim * grain; b = (b + shine) * rim * grain;
                // the gill cover
                float gu = f.uN - s.bodyLen * (0.2f + 0.035f * (1f - vn * vn));
                if (Math.Abs(u - gu) < 0.007f && Math.Abs(vn) < 0.72f) { r *= 0.55f; g *= 0.55f; b *= 0.58f; }
                // the mouth
                if (SegDist(u, v, mouthU0, -s.sag * s.height * Profile(0.997f, s.peak, 1f), mouthU1, mouthV) < 0.006f) { r *= 0.35f; g *= 0.35f; b *= 0.38f; }
                // the lateral line
                if (Math.Abs(vn - 0.05f) < 0.02f && t > 0.08f && t < 0.78f) { r *= 0.88f; g *= 0.88f; b *= 0.9f; }
                return new Hit { part = RBody, r = r, g = g, b = b };
            }

            // a lobster's pincer, held out ahead of it
            if (s.claws > 0f)
            {
                float L = s.claws;
                float ax = f.uN - s.bodyLen * 0.12f, ay = cy - s.height * 0.3f;
                float cu = f.uN + L * 0.55f, cv = cy - s.height * 0.55f;
                float ex = (u - cu) / (L * 0.45f), ey = (v - cv) / (L * 0.2f);
                if (ex * ex + ey * ey < 1f)
                {
                    if (ex > 0.2f && Math.Abs(ey) < 0.12f) return new Hit();
                    return Mix(RBody, s.side, s.accent, Smooth((ey + 1f) / 2f), 0.95f);
                }
                if (SegDist(u, v, ax, ay, cu - L * 0.35f, cv) < 0.018f) return Make(RPec, s.fin, 0.9f);
            }

            // the bill
            if (s.bill > 0f && u >= f.uN - 0.02f && u < f.uN + s.bill)
            {
                float q = (u - f.uN) / s.bill;
                float by = -s.sag * s.height * 0.02f + 0.01f;
                if (Math.Abs(v - by) < 0.022f * (1f - Clamp01(q)) + 0.004f) return Make(RBill, s.back, 0.9f);
            }

            // whiskers
            if (s.barbels > 0f)
            {
                float bx = f.uN - s.bodyLen * 0.03f, by = cy - s.height * 0.12f;
                float L = s.barbels;
                if (SegDist(u, v, bx, by, bx - L * 0.35f, by - L * 0.85f) < 0.008f
                    || SegDist(u, v, bx - 0.03f, by - 0.01f, bx - L * 0.8f, by - L * 0.55f) < 0.008f
                    || SegDist(u, v, bx + 0.005f, by + 0.02f, bx + L * 0.25f, by - L * 0.7f) < 0.008f)
                    return Make(RLine, s.back, 0.5f);
            }
            if (s.chin > 0f)
            {
                float bx = f.uN - s.bodyLen * 0.07f, by = cy - Depth(s, f.T(bx)) * 0.98f;
                if (SegDist(u, v, bx, by, bx - s.chin * 0.3f, by - s.chin) < 0.008f) return Make(RLine, s.back, 0.5f);
            }

            // the tail fin
            if (u <= f.uT + 0.02f && u >= f.tip)
            {
                float q = (f.uT - u) / s.tailLen;       // 0 at the root, 1 at the tips
                if (q < 0f) q = 0f;
                float rootH = s.ped * s.height;
                float up = 0f, dn = 0f, notch = 0f;
                switch (s.tail)
                {
                    case FishSpec.Forked: up = dn = Lerp(rootH, s.tailH, Pow(q, 0.75f)); notch = s.tailH * 0.95f * Pow(Clamp01((q - 0.3f) / 0.7f), 1.15f); break;
                    case FishSpec.Crescent: up = dn = Lerp(rootH, s.tailH, Pow(q, 0.55f)); notch = s.tailH * 0.985f * Pow(Clamp01((q - 0.16f) / 0.84f), 0.8f); break;
                    case FishSpec.Round: up = dn = Lerp(rootH, s.tailH, Pow(q, 0.6f)) * (q > 0.55f ? (float)Math.Sqrt(Math.Max(0f, 1f - Pow((q - 0.55f) / 0.45f, 2f))) : 1f); break;
                    case FishSpec.Fan: up = dn = Lerp(rootH, s.tailH, Pow(q, 0.5f)) * (q > 0.7f ? (float)Math.Sqrt(Math.Max(0f, 1f - Pow((q - 0.7f) / 0.3f, 2f))) : 1f); break;
                    case FishSpec.Square: up = dn = Lerp(rootH, s.tailH, Pow(q, 0.7f)); notch = s.tailH * 0.25f * Pow(Clamp01((q - 0.6f) / 0.4f), 1.5f); break;
                    case FishSpec.Shark: up = Lerp(rootH, s.tailH * 1.35f, Pow(q, 0.9f)); dn = Lerp(rootH, s.tailH * 0.6f, Pow(Clamp01(q / 0.6f), 0.8f)) * (q > 0.6f ? Clamp01(1f - (q - 0.6f) / 0.25f) : 1f); notch = s.tailH * 1.3f * Pow(Clamp01((q - 0.25f) / 0.75f), 1.1f); break;
                    case FishSpec.Eel: up = dn = rootH * (1f - Pow(q, 1.6f)) + 0.004f; break;
                }
                float tv = v - cyAtRoot(s);
                bool inTail;
                if (s.tail == FishSpec.Shark) inTail = (tv > 0f ? tv < up && tv > notch * 0.75f - 0.0001f * 0f : -tv < dn) && (tv > 0f ? true : true) && !(tv > 0f && tv < notch * 0.72f && q > 0.3f) ;
                else inTail = Math.Abs(tv) < (tv > 0f ? up : dn) && Math.Abs(tv) >= notch;
                if (s.tail == FishSpec.Shark && tv <= 0f && q > 0.85f) inTail = false;
                if (inTail && q <= 1f)
                {
                    float ray = 0.9f + 0.1f * Sin(tv / Math.Max(0.02f, s.tailH) * 26f);
                    float[] c = s.tail == FishSpec.Fan ? s.accent : s.fin;
                    return Mix(RTail, s.fin, c, Smooth(q / 0.5f), (0.85f + 0.2f * q) * ray);
                }
            }

            if (t > 0f && t < 1f)
            {
                float above = v - (cy + d), below = (cy - d) - v;
                // the dorsal fin
                if (above >= 0f && s.dh > 0f && t > s.d0 && t < s.d1)
                {
                    float q = (s.d1 - t) / (s.d1 - s.d0);       // 0 at the front
                    float h;
                    switch (s.dorsal)
                    {
                        case FishSpec.Sail: h = s.dh * (Pow(Clamp01(q / 0.12f), 0.6f) * (0.28f + 0.72f * Pow(1f - q, 2.6f))) * Smooth((1f - q) / 0.05f); break;
                        case FishSpec.Low: h = s.dh * Pow(Sin(Pi * q), 0.45f); break;
                        case FishSpec.Spiky: h = s.dh * Pow(Sin(Pi * Pow(q, 0.75f)), 0.6f) * (0.72f + 0.28f * Math.Abs(Sin(q * 26f))); break;
                        default: h = s.dh * Pow(Clamp01(q / 0.22f), 0.7f) * Pow(1f - q, 0.85f) * 1.25f; break;
                    }
                    if (above < h)
                    {
                        float ray = 0.9f + 0.1f * Sin(t * 150f);
                        return Make(RDorsal, s.fin, (0.9f + 0.25f * above / Math.Max(0.01f, s.dh)) * ray);
                    }
                }
                // a second, small dorsal fin
                if (above >= 0f && s.d2 > 0f && t > s.d0 - 0.2f && t < s.d0 - 0.06f)
                {
                    float q = (s.d0 - 0.06f - t) / 0.14f;
                    if (above < s.d2 * Pow(Clamp01(q / 0.25f), 0.7f) * Pow(1f - q, 0.85f) * 1.25f) return Make(RDorsal, s.fin, 0.95f);
                }
                // the anal fin
                if (below >= 0f && s.ah > 0f && t > s.a0 && t < s.a1)
                {
                    float q = (s.a1 - t) / (s.a1 - s.a0);
                    float h = s.dorsal == FishSpec.Low ? s.ah * Pow(Sin(Pi * q), 0.45f) : s.ah * Pow(Clamp01(q / 0.25f), 0.7f) * Pow(1f - q, 0.8f) * 1.25f;
                    if (below < h) return Make(RAnal, s.fin, 0.85f + 0.1f * Sin(t * 150f));
                }
                // the pelvic fin
                if (below >= 0f && s.pelvic > 0f && t > 0.52f && t < 0.62f)
                {
                    float q = (0.62f - t) / 0.1f;
                    if (below < s.pelvic * Pow(Clamp01(q / 0.3f), 0.7f) * (1f - q) * 1.3f) return Make(RPelvic, s.fin, 0.85f);
                }
            }
            return new Hit();
        }

        static float cyAtRoot(FishSpec s) { return 0f; }

        // ---- from above

        static float Width(FishSpec s, float t)
        {
            if (t < 0f || t > 1f) return 0f;
            float f = Profile(t, s.flat ? 0.55f : Math.Min(0.78f, s.peak + 0.12f), s.flat ? 0.55f : 0.62f);
            float w = s.topW * (s.flat ? 1f : 1.45f) * Math.Max(f, 0.2f * (1f - Smooth(t / 0.4f)));
            if (s.headW != 1f) w *= Lerp(1f, s.headW, Smooth((t - 0.45f) / 0.3f));
            if (s.spines > 0f) w += s.topW * s.spines * Pow(Math.Abs(Sin(t * 46f + s.seed)), 6f) * Smooth(t / 0.15f) * Smooth((0.93f - t) / 0.2f);
            return w;
        }

        static Hit ShadeTop(FishSpec s, Frame f, float u, float v)
        {
            float t = f.T(u);
            float w = Width(s, t);
            float av = Math.Abs(v);

            // the eyes
            if (s.flat)
            {
                float e1u = f.uN - s.bodyLen * 0.16f, e2u = f.uN - s.bodyLen * 0.24f;
                float e1v = s.topW * 0.12f, e2v = s.topW * 0.42f;
                float r1 = (float)Math.Sqrt((u - e1u) * (u - e1u) + (v - e1v) * (v - e1v));
                float r2 = (float)Math.Sqrt((u - e2u) * (u - e2u) + (v - e2v) * (v - e2v));
                float rr = Math.Min(r1, r2);
                if (rr < s.eye) return rr < s.eye * 0.55f ? new Hit { part = REye, r = 0.05f, g = 0.05f, b = 0.07f } : new Hit { part = REye, r = 0.9f, g = 0.86f, b = 0.7f };
            }
            else
            {
                float eu = f.uN - s.bodyLen * 0.13f;
                float ev = Width(s, f.T(eu)) * 0.86f;
                float rr = (float)Math.Sqrt((u - eu) * (u - eu) + (av - ev) * (av - ev));
                float er = s.eye * 0.78f;
                if (rr < er) return rr < er * 0.6f ? new Hit { part = REye, r = 0.05f, g = 0.05f, b = 0.07f } : new Hit { part = REye, r = 0.9f, g = 0.88f, b = 0.76f };
            }

            if (t > 0f && t < 1f && av < w)
            {
                float vn = v / w;       // -1..1 across
                float an = Math.Abs(vn);
                float r, g, b;
                float k = Smooth((an - 0.45f) / 0.5f);
                r = Lerp(s.back[0], s.side[0], k * 0.75f); g = Lerp(s.back[1], s.side[1], k * 0.75f); b = Lerp(s.back[2], s.side[2], k * 0.75f);
                float m = Marking(s, t, s.flat ? vn * 0.9f + 0.3f : 1f - an * 0.9f);
                if (s.pattern == FishSpec.Stripe) m = Smooth((0.16f - Math.Abs(an - 0.62f)) / 0.1f) * s.patternAmt * Smooth(t / 0.12f) * Smooth((0.9f - t) / 0.1f);
                if (m > 0f) { r = Lerp(r, s.accent[0], m); g = Lerp(g, s.accent[1], m); b = Lerp(b, s.accent[2], m); }
                float ridge = s.flat ? 1f : 1f - 0.16f * Smooth((0.14f - an) / 0.14f);
                float shine = s.flat ? 0f : Smooth((0.12f - Math.Abs(an - 0.36f)) / 0.12f) * 0.1f;
                float rim = 1f - 0.22f * Pow(an, 3f);
                float grain = 1f + (Noise(t * 70f, vn * 14f, s.seed + 3) - 0.5f) * 0.07f;
                r = (r * ridge + shine) * rim * grain; g = (g * ridge + shine) * rim * grain; b = (b * ridge + shine) * rim * grain;
                if (s.flat && Math.Abs(v) < 0.006f && t > 0.1f && t < 0.75f) { r *= 0.8f; g *= 0.8f; b *= 0.82f; }
                return new Hit { part = RBody, r = r, g = g, b = b };
            }

            // a lobster's pincers, one each side
            if (s.claws > 0f)
            {
                float L = s.claws;
                float hu = f.uN - s.bodyLen * 0.15f, hw = Width(s, f.T(hu)) * 0.8f;
                float cu = f.uN + L * 0.5f, cv = hw + L * 0.3f;
                float ex = (u - cu) / (L * 0.45f), ey = (av - cv) / (L * 0.22f);
                if (ex * ex + ey * ey < 1f)
                {
                    if (ex > 0.25f && Math.Abs(ey) < 0.12f) return new Hit();
                    return Mix(RBody, s.back, s.accent, Smooth(1f - Math.Abs(ey)), 0.95f);
                }
                if (SegDist(u, av, hu, hw, cu - L * 0.35f, cv) < 0.02f) return Make(RPec, s.fin, 0.9f);
            }

            // the bill
            if (s.bill > 0f && u >= f.uN - 0.02f && u < f.uN + s.bill)
            {
                float q = (u - f.uN) / s.bill;
                if (av < 0.018f * (1f - Clamp01(q)) + 0.004f) return Make(RBill, s.back, 0.9f);
            }

            // whiskers, spread
            if (s.barbels > 0f)
            {
                float bx = f.uN - s.bodyLen * 0.03f, bw = Width(s, f.T(bx));
                float L = s.barbels;
                if (SegDist(u, av, bx, bw, bx - L * 0.2f, bw + L * 0.9f) < 0.008f || SegDist(u, av, bx + 0.01f, bw * 0.5f, bx + L * 0.45f, bw * 0.5f + L * 0.6f) < 0.008f)
                    return Make(RLine, s.back, 0.5f);
            }

            if (s.flat)
            {
                // a fringe of fin all round
                float fw = 0.075f;
                if (t > 0.06f && t < 0.9f && av < w + fw * Pow(Sin(Pi * Clamp01((t - 0.06f) / 0.84f)), 0.5f))
                {
                    float ray = 0.86f + 0.14f * Sin(t * 120f);
                    return Make(RFringe, s.fin, ray);
                }
            }
            else
            {
                // the pectoral fins, swept back
                if (s.pec > 0f)
                {
                    float pu = f.uN - s.bodyLen * 0.3f;
                    float L = s.pec * 1.15f;
                    float q = (pu - u) / L;
                    if (q > 0f && q < 1f)
                    {
                        float wr = Width(s, f.T(u));
                        float ext = s.pec * 0.85f * Pow(Sin(Pi * Pow(q, 0.55f)), 0.9f);
                        if (av >= wr && av < wr + ext)
                        {
                            float ray = 0.9f + 0.1f * Sin((av - wr) / s.pec * 40f + q * 8f);
                            return Make(RPec, s.fin, (0.95f + 0.2f * q) * ray);
                        }
                    }
                }
                // the pelvic fins, small
                if (s.pelvic > 0f)
                {
                    float pu = f.uT + s.bodyLen * 0.5f;
                    float q = (pu - u) / (s.pelvic * 1.4f);
                    if (q > 0f && q < 1f)
                    {
                        float wr = Width(s, f.T(u));
                        if (av >= wr && av < wr + s.pelvic * 0.6f * Sin(Pi * Pow(q, 0.6f))) return Make(RPelvic, s.fin, 0.85f);
                    }
                }
            }

            // the tail, edge on (or a flatfish's, or a guppy's fan, spread)
            if (u <= f.uT + 0.02f && u >= f.tip)
            {
                float q = Clamp01((f.uT - u) / s.tailLen);
                float half;
                if (s.flat) half = Lerp(s.topW * 0.16f, s.tailH * 0.8f, Pow(q, 0.6f)) * (q > 0.6f ? (float)Math.Sqrt(Math.Max(0f, 1f - Pow((q - 0.6f) / 0.4f, 2f))) : 1f);
                else if (s.tail == FishSpec.Fan) half = Lerp(s.topW * 0.2f, s.tailH * 0.45f, Pow(q, 0.6f)) * (q > 0.7f ? (float)Math.Sqrt(Math.Max(0f, 1f - Pow((q - 0.7f) / 0.3f, 2f))) : 1f);
                else half = Math.Max(0.03f, s.topW * 0.3f * (1f - q)) + 0.014f * Sin(Pi * q);
                if (av < half)
                {
                    float[] c = s.tail == FishSpec.Fan ? s.accent : s.fin;
                    return Mix(RTail, s.fin, c, Smooth(q / 0.5f), 0.85f + 0.15f * q);
                }
            }
            return new Hit();
        }

        // ---- the fish of the game, and any other

        static float[] C(int r, int g, int b) { return new[] { r / 255f, g / 255f, b / 255f }; }

        // A fish by the name of its item ("Fish_Tuna"); null if it is not one that has been drawn by hand.
        public static FishSpec Known(string defName)
        {
            if (defName == null) return null;
            FishSpec s = new FishSpec { key = defName, seed = Seed(defName) };
            switch (defName)
            {
                // THE CESSPIT (CesspitFish.cs): layers 5 to 7 and the unbottom
                case "Fish_Pit_BlindMaw":        // layer 5: blind maw
                    s.back = C(150, 136, 140); s.side = C(190, 176, 178); s.belly = C(226, 214, 212); s.fin = C(170, 152, 156); s.accent = C(110, 92, 98);
                    s.pattern = FishSpec.Mottle; s.patternAmt = 0.3f; s.bodyLen = 1.05f; s.height = 0.3f; s.peak = 0.66f; s.blunt = 0.3f; s.ped = 0.28f;
                    s.tail = FishSpec.Round; s.tailLen = 0.22f; s.tailH = 0.2f; s.dorsal = FishSpec.Low; s.d0 = 0.3f; s.d1 = 0.58f; s.dh = 0.07f; s.teeth = 0.035f;
                    s.jaw = 0.55f; s.eye = 0.012f; s.topW = 0.18f; s.headW = 1.5f;
                    return s;
                case "Fish_Pit_NeedleAngler":        // layer 5: needle angler
                    s.back = C(28, 30, 40); s.side = C(46, 50, 64); s.belly = C(84, 88, 104); s.fin = C(36, 40, 52); s.accent = C(200, 240, 255);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.35f; s.bodyLen = 1.5f; s.height = 0.1f; s.peak = 0.62f; s.blunt = 0.75f; s.tail = FishSpec.Forked;
                    s.tailLen = 0.24f; s.tailH = 0.18f; s.dorsal = FishSpec.Spiky; s.d0 = 0.2f; s.d1 = 0.6f; s.dh = 0.1f; s.barbels = 0.16f; s.teeth = 0.025f;
                    s.jaw = 0.2f; s.eye = 0.05f; s.topW = 0.07f;
                    return s;
                case "Fish_Pit_Inkwing":        // layer 5: inkwing
                    s.back = C(20, 18, 30); s.side = C(38, 34, 54); s.belly = C(70, 64, 92); s.fin = C(44, 36, 70); s.accent = C(170, 110, 230);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.55f; s.bodyLen = 1.0f; s.height = 0.24f; s.peak = 0.6f; s.tail = FishSpec.Fan; s.tailLen = 0.4f;
                    s.tailH = 0.34f; s.dorsal = FishSpec.Sail; s.d0 = 0.25f; s.d1 = 0.7f; s.dh = 0.24f; s.ah = 0.16f; s.pec = 0.34f; s.eye = 0.065f; s.topW = 0.1f;
                    return s;
                case "Fish_Pit_HushRay":        // layer 5: hush ray
                    s.back = C(30, 34, 40); s.side = C(48, 52, 60); s.belly = C(170, 170, 176); s.fin = C(36, 40, 48); s.accent = C(90, 96, 108);
                    s.pattern = FishSpec.Mottle; s.patternAmt = 0.4f; s.flat = true; s.bodyLen = 1.0f; s.topW = 0.52f; s.height = 0.3f; s.tail = FishSpec.Eel;
                    s.tailLen = 0.6f; s.tailH = 0.045f; s.eye = 0.03f; s.dh = 0f; s.ah = 0f;
                    return s;
                case "Fish_Pit_Chorister":        // layer 6: chorister
                    s.back = C(214, 206, 186); s.side = C(236, 230, 214); s.belly = C(250, 248, 240); s.fin = C(226, 218, 198); s.accent = C(160, 150, 132);
                    s.pattern = FishSpec.Bars; s.patternAmt = 0.45f; s.bodyLen = 0.95f; s.height = 0.38f; s.peak = 0.5f; s.blunt = 0.5f; s.ped = 0.16f;
                    s.tail = FishSpec.Crescent; s.tailLen = 0.3f; s.tailH = 0.32f; s.dorsal = FishSpec.Sail; s.d0 = 0.2f; s.d1 = 0.75f; s.dh = 0.32f; s.a0 = 0.2f;
                    s.a1 = 0.55f; s.ah = 0.24f; s.jaw = 0.1f; s.eye = 0.055f; s.topW = 0.09f;
                    return s;
                case "Fish_Pit_BoneCarp":        // layer 6: bone carp
                    s.back = C(200, 190, 170); s.side = C(228, 220, 202); s.belly = C(246, 242, 232); s.fin = C(212, 202, 182); s.accent = C(120, 110, 96);
                    s.pattern = FishSpec.Bars; s.patternAmt = 0.8f; s.bodyLen = 1.15f; s.height = 0.3f; s.peak = 0.55f; s.blunt = 0.5f; s.ped = 0.22f;
                    s.tail = FishSpec.Forked; s.tailLen = 0.32f; s.tailH = 0.28f; s.dorsal = FishSpec.Tri; s.d0 = 0.3f; s.d1 = 0.65f; s.dh = 0.14f; s.barbels = 0.07f;
                    s.eye = 0.05f; s.topW = 0.14f;
                    return s;
                case "Fish_Pit_MarrowEel":        // layer 6: marrow eel
                    s.back = C(200, 120, 118); s.side = C(232, 168, 156); s.belly = C(250, 228, 214); s.fin = C(214, 140, 134); s.accent = C(250, 240, 224);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.6f; s.bodyLen = 1.75f; s.height = 0.08f; s.peak = 0.7f; s.ped = 0.55f; s.tail = FishSpec.Eel;
                    s.tailLen = 0.16f; s.tailH = 0.07f; s.dorsal = FishSpec.Low; s.d0 = 0.02f; s.d1 = 0.85f; s.dh = 0.06f; s.a0 = 0.02f; s.a1 = 0.65f; s.ah = 0.05f;
                    s.pelvic = 0f; s.pec = 0.06f; s.teeth = 0.02f; s.eye = 0.03f; s.topW = 0.05f;
                    return s;
                case "Fish_Pit_Twinfish":        // layer 7: twinfish
                    s.back = C(176, 184, 198); s.side = C(226, 232, 242); s.belly = C(250, 252, 255); s.fin = C(196, 204, 218); s.accent = C(120, 128, 146);
                    s.pattern = FishSpec.Stripe; s.patternAmt = 0.9f; s.bodyLen = 1.1f; s.height = 0.26f; s.peak = 0.5f; s.blunt = 0.7f; s.tail = FishSpec.Forked;
                    s.tailLen = 0.32f; s.tailH = 0.28f; s.dorsal = FishSpec.Tri; s.d0 = 0.35f; s.d1 = 0.65f; s.dh = 0.15f; s.a0 = 0.35f; s.a1 = 0.65f; s.ah = 0.15f;
                    s.eye = 0.05f; s.topW = 0.1f;
                    return s;
                case "Fish_Pit_Glassjaw":        // layer 7: glassjaw
                    s.back = C(190, 220, 226); s.side = C(222, 240, 244); s.belly = C(246, 252, 252); s.fin = C(206, 232, 236); s.accent = C(150, 190, 200);
                    s.pattern = FishSpec.None; s.bodyLen = 1.2f; s.height = 0.24f; s.peak = 0.62f; s.blunt = 0.5f; s.tail = FishSpec.Square; s.tailLen = 0.26f;
                    s.tailH = 0.24f; s.dorsal = FishSpec.Spiky; s.d0 = 0.25f; s.d1 = 0.6f; s.dh = 0.12f; s.teeth = 0.03f; s.jaw = 0.45f; s.eye = 0.045f; s.topW = 0.12f;
                    return s;
                case "Fish_Pit_PaleSole":        // layer 7: pale sole
                    s.back = C(232, 236, 244); s.side = C(244, 246, 250); s.belly = C(252, 252, 254); s.fin = C(220, 226, 236); s.accent = C(190, 198, 214);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.3f; s.flat = true; s.bodyLen = 1.0f; s.topW = 0.38f; s.height = 0.3f; s.tail = FishSpec.Round;
                    s.tailLen = 0.16f; s.tailH = 0.14f; s.eye = 0.035f; s.dh = 0f; s.ah = 0f;
                    return s;
                case "Fish_Pit_StarlessEel":        // layer 8: starless eel
                    s.back = C(10, 12, 20); s.side = C(20, 24, 36); s.belly = C(40, 44, 60); s.fin = C(16, 18, 30); s.accent = C(240, 244, 255);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.35f; s.bodyLen = 1.8f; s.height = 0.075f; s.peak = 0.7f; s.ped = 0.55f; s.tail = FishSpec.Eel;
                    s.tailLen = 0.16f; s.tailH = 0.06f; s.dorsal = FishSpec.Low; s.d0 = 0.02f; s.d1 = 0.85f; s.dh = 0.05f; s.a0 = 0.02f; s.a1 = 0.65f; s.ah = 0.04f;
                    s.pelvic = 0f; s.pec = 0.05f; s.teeth = 0.02f; s.eye = 0.035f; s.topW = 0.05f;
                    return s;
                case "Fish_Pit_Crownfish":        // layer 8: crownfish
                    s.back = C(60, 30, 70); s.side = C(96, 52, 108); s.belly = C(170, 130, 170); s.fin = C(120, 70, 130); s.accent = C(240, 200, 90);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.5f; s.bodyLen = 1.0f; s.height = 0.36f; s.peak = 0.52f; s.blunt = 0.5f; s.ped = 0.16f;
                    s.tail = FishSpec.Fan; s.tailLen = 0.36f; s.tailH = 0.34f; s.dorsal = FishSpec.Spiky; s.d0 = 0.3f; s.d1 = 0.7f; s.dh = 0.26f; s.a0 = 0.2f;
                    s.a1 = 0.5f; s.ah = 0.16f; s.spines = 0.6f; s.eye = 0.05f; s.topW = 0.11f;
                    return s;
                case "Fish_Pit_Drifter":        // layer 8: unbottom drifter
                    s.back = C(20, 70, 80); s.side = C(30, 110, 120); s.belly = C(120, 210, 210); s.fin = C(40, 130, 140); s.accent = C(160, 255, 240);
                    s.pattern = FishSpec.Mottle; s.patternAmt = 0.7f; s.flat = true; s.bodyLen = 1.0f; s.topW = 0.46f; s.height = 0.3f; s.tail = FishSpec.Fan;
                    s.tailLen = 0.3f; s.tailH = 0.26f; s.eye = 0.03f; s.dh = 0f; s.ah = 0f;
                    return s;
                // THE CESSPIT (CesspitFish.cs): layers 1 to 4
                case "Fish_Pit_VelvetRay":        // layer 1: velvet ray
                    s.back = C(96, 52, 110); s.side = C(132, 82, 148); s.belly = C(230, 214, 236); s.fin = C(110, 62, 128); s.accent = C(214, 176, 230);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.6f; s.flat = true; s.bodyLen = 0.95f; s.topW = 0.5f; s.height = 0.3f; s.tail = FishSpec.Eel;
                    s.tailLen = 0.55f; s.tailH = 0.05f; s.eye = 0.035f; s.dh = 0f; s.ah = 0f;
                    return s;
                case "Fish_Pit_CoralEyeSnapper":        // layer 1: coral-eye snapper
                    s.back = C(196, 64, 54); s.side = C(236, 118, 92); s.belly = C(252, 214, 196); s.fin = C(222, 92, 74); s.accent = C(255, 236, 120);
                    s.pattern = FishSpec.None; s.bodyLen = 1.1f; s.height = 0.26f; s.peak = 0.6f; s.blunt = 0.68f; s.tail = FishSpec.Forked; s.tailLen = 0.3f;
                    s.tailH = 0.26f; s.dorsal = FishSpec.Spiky; s.d0 = 0.28f; s.d1 = 0.72f; s.dh = 0.13f; s.eye = 0.085f; s.jaw = 0.15f; s.topW = 0.11f;
                    return s;
                case "Fish_Pit_SleepyGrouper":        // layer 1: sleepy grouper
                    s.back = C(88, 98, 62); s.side = C(132, 138, 92); s.belly = C(214, 208, 170); s.fin = C(96, 100, 68); s.accent = C(58, 62, 40);
                    s.pattern = FishSpec.Mottle; s.patternAmt = 0.75f; s.bodyLen = 1.2f; s.height = 0.33f; s.peak = 0.55f; s.blunt = 0.45f; s.ped = 0.3f;
                    s.tail = FishSpec.Round; s.tailLen = 0.26f; s.tailH = 0.24f; s.dorsal = FishSpec.Spiky; s.d0 = 0.2f; s.d1 = 0.75f; s.dh = 0.12f; s.eye = 0.03f;
                    s.jaw = 0.35f; s.topW = 0.17f; s.headW = 1.2f;
                    return s;
                case "Fish_Pit_WeedSprite":        // layer 1: weed sprite
                    s.back = C(64, 148, 72); s.side = C(128, 206, 108); s.belly = C(222, 246, 196); s.fin = C(150, 226, 120); s.accent = C(36, 92, 48);
                    s.pattern = FishSpec.Saddles; s.patternAmt = 0.8f; s.bodyLen = 0.95f; s.height = 0.2f; s.peak = 0.55f; s.tail = FishSpec.Fan; s.tailLen = 0.42f;
                    s.tailH = 0.3f; s.dorsal = FishSpec.Sail; s.d0 = 0.25f; s.d1 = 0.75f; s.dh = 0.22f; s.ah = 0.16f; s.pec = 0.14f; s.eye = 0.07f; s.topW = 0.09f;
                    return s;
                case "Fish_Pit_ShardPike":        // layer 2: shard pike
                    s.back = C(122, 168, 196); s.side = C(186, 222, 236); s.belly = C(240, 250, 252); s.fin = C(150, 196, 220); s.accent = C(255, 255, 255);
                    s.pattern = FishSpec.Bars; s.patternAmt = 0.7f; s.bodyLen = 1.5f; s.height = 0.13f; s.peak = 0.55f; s.blunt = 0.85f; s.tail = FishSpec.Forked;
                    s.tailLen = 0.26f; s.tailH = 0.2f; s.dorsal = FishSpec.Spiky; s.d0 = 0.1f; s.d1 = 0.3f; s.dh = 0.13f; s.a0 = 0.08f; s.a1 = 0.26f; s.ah = 0.1f;
                    s.teeth = 0.03f; s.jaw = 0.2f; s.eye = 0.04f; s.topW = 0.08f;
                    return s;
                case "Fish_Pit_MirrorGar":        // layer 2: mirror gar
                    s.back = C(160, 170, 186); s.side = C(222, 228, 236); s.belly = C(250, 252, 255); s.fin = C(180, 190, 204); s.accent = C(255, 255, 255);
                    s.pattern = FishSpec.Stripe; s.patternAmt = 0.7f; s.bodyLen = 1.6f; s.height = 0.1f; s.peak = 0.5f; s.blunt = 0.9f; s.tail = FishSpec.Round;
                    s.tailLen = 0.2f; s.tailH = 0.14f; s.dorsal = FishSpec.Low; s.d0 = 0.08f; s.d1 = 0.22f; s.dh = 0.08f; s.a0 = 0.08f; s.a1 = 0.22f; s.bill = 0.28f;
                    s.eye = 0.035f; s.topW = 0.06f;
                    return s;
                case "Fish_Pit_Bellfish":        // layer 2: bellfish
                    s.back = C(212, 178, 92); s.side = C(246, 224, 150); s.belly = C(255, 246, 214); s.fin = C(236, 202, 110); s.accent = C(160, 120, 50);
                    s.pattern = FishSpec.Bars; s.patternAmt = 0.5f; s.bodyLen = 0.95f; s.height = 0.42f; s.peak = 0.5f; s.blunt = 0.55f; s.ped = 0.16f;
                    s.tail = FishSpec.Crescent; s.tailLen = 0.3f; s.tailH = 0.34f; s.dorsal = FishSpec.Sail; s.d0 = 0.25f; s.d1 = 0.7f; s.dh = 0.3f; s.a0 = 0.2f;
                    s.a1 = 0.55f; s.ah = 0.24f; s.eye = 0.06f; s.topW = 0.08f;
                    return s;
                case "Fish_Pit_HollowCod":        // layer 2: hollow cod
                    s.back = C(150, 170, 176); s.side = C(196, 212, 214); s.belly = C(236, 242, 242); s.fin = C(170, 188, 192); s.accent = C(110, 128, 134);
                    s.pattern = FishSpec.Mottle; s.patternAmt = 0.35f; s.bodyLen = 1.25f; s.height = 0.22f; s.peak = 0.62f; s.blunt = 0.6f; s.tail = FishSpec.Square;
                    s.tailLen = 0.24f; s.tailH = 0.24f; s.dorsal = FishSpec.Tri; s.d0 = 0.55f; s.d1 = 0.72f; s.dh = 0.12f; s.d2 = 0.1f; s.a0 = 0.2f; s.a1 = 0.45f;
                    s.chin = 0.12f; s.eye = 0.05f; s.topW = 0.12f;
                    return s;
                case "Fish_Pit_Lumenfish":        // layer 3: lumenfish
                    s.back = C(22, 34, 78); s.side = C(36, 58, 118); s.belly = C(70, 96, 150); s.fin = C(30, 46, 98); s.accent = C(120, 250, 255);
                    s.pattern = FishSpec.Spots; s.patternAmt = 1.0f; s.bodyLen = 1.05f; s.height = 0.22f; s.peak = 0.6f; s.tail = FishSpec.Forked; s.tailLen = 0.3f;
                    s.tailH = 0.26f; s.dorsal = FishSpec.Tri; s.d0 = 0.35f; s.d1 = 0.62f; s.dh = 0.12f; s.eye = 0.08f; s.topW = 0.1f;
                    return s;
                case "Fish_Pit_LampJaw":        // layer 3: lamp-jaw
                    s.back = C(30, 26, 34); s.side = C(52, 46, 58); s.belly = C(84, 74, 88); s.fin = C(40, 36, 46); s.accent = C(255, 220, 90);
                    s.pattern = FishSpec.Mottle; s.patternAmt = 0.4f; s.bodyLen = 1.05f; s.height = 0.3f; s.peak = 0.68f; s.blunt = 0.3f; s.ped = 0.25f;
                    s.tail = FishSpec.Round; s.tailLen = 0.22f; s.tailH = 0.2f; s.dorsal = FishSpec.Low; s.d0 = 0.3f; s.d1 = 0.55f; s.dh = 0.08f; s.barbels = 0.16f;
                    s.teeth = 0.045f; s.jaw = 0.6f; s.eye = 0.03f; s.topW = 0.18f; s.headW = 1.5f;
                    return s;
                case "Fish_Pit_FrostHake":        // layer 3: frost hake
                    s.back = C(160, 196, 220); s.side = C(214, 232, 244); s.belly = C(248, 252, 255); s.fin = C(186, 214, 232); s.accent = C(255, 255, 255);
                    s.pattern = FishSpec.None; s.bodyLen = 1.35f; s.height = 0.17f; s.peak = 0.62f; s.blunt = 0.75f; s.tail = FishSpec.Square; s.tailLen = 0.22f;
                    s.tailH = 0.2f; s.dorsal = FishSpec.Low; s.d0 = 0.55f; s.d1 = 0.72f; s.dh = 0.1f; s.d2 = 0.07f; s.a0 = 0.1f; s.a1 = 0.5f; s.ah = 0.06f;
                    s.chin = 0.06f; s.eye = 0.06f; s.topW = 0.09f;
                    return s;
                case "Fish_Pit_GhostSole":        // layer 3: ghost sole
                    s.back = C(220, 224, 230); s.side = C(236, 238, 242); s.belly = C(250, 250, 252); s.fin = C(206, 212, 220); s.accent = C(170, 178, 190);
                    s.pattern = FishSpec.Mottle; s.patternAmt = 0.4f; s.flat = true; s.bodyLen = 1.0f; s.topW = 0.38f; s.height = 0.3f; s.tail = FishSpec.Round;
                    s.tailLen = 0.16f; s.tailH = 0.14f; s.eye = 0.035f; s.dh = 0f; s.ah = 0f;
                    return s;
                case "Fish_Pit_EmberGoby":        // layer 4: ember goby
                    s.back = C(36, 28, 28); s.side = C(62, 44, 40); s.belly = C(110, 80, 66); s.fin = C(70, 46, 40); s.accent = C(255, 120, 40);
                    s.pattern = FishSpec.Spots; s.patternAmt = 1.0f; s.bodyLen = 1.0f; s.height = 0.18f; s.peak = 0.62f; s.blunt = 0.5f; s.tail = FishSpec.Round;
                    s.tailLen = 0.22f; s.tailH = 0.2f; s.dorsal = FishSpec.Tri; s.d0 = 0.35f; s.d1 = 0.55f; s.dh = 0.12f; s.d2 = 0.1f; s.eye = 0.07f; s.topW = 0.1f;
                    s.headW = 1.2f;
                    return s;
                case "Fish_Pit_VentEel":        // layer 4: vent eel
                    s.back = C(120, 52, 34); s.side = C(170, 82, 48); s.belly = C(232, 174, 96); s.fin = C(150, 66, 40); s.accent = C(250, 206, 70);
                    s.pattern = FishSpec.Saddles; s.patternAmt = 0.8f; s.bodyLen = 1.75f; s.height = 0.075f; s.peak = 0.7f; s.ped = 0.55f; s.tail = FishSpec.Eel;
                    s.tailLen = 0.16f; s.tailH = 0.07f; s.dorsal = FishSpec.Low; s.d0 = 0.02f; s.d1 = 0.8f; s.dh = 0.06f; s.a0 = 0.02f; s.a1 = 0.6f; s.ah = 0.05f;
                    s.pelvic = 0f; s.pec = 0.06f; s.teeth = 0.022f; s.eye = 0.03f; s.topW = 0.05f;
                    return s;
                case "Fish_Pit_AshTetra":        // layer 4: ash tetra
                    s.back = C(110, 110, 114); s.side = C(170, 170, 176); s.belly = C(226, 226, 230); s.fin = C(150, 150, 156); s.accent = C(240, 60, 50);
                    s.pattern = FishSpec.Stripe; s.patternAmt = 1.0f; s.bodyLen = 0.95f; s.height = 0.2f; s.peak = 0.58f; s.tail = FishSpec.Forked; s.tailLen = 0.3f;
                    s.tailH = 0.24f; s.dorsal = FishSpec.Tri; s.d0 = 0.38f; s.d1 = 0.58f; s.dh = 0.14f; s.ah = 0.1f; s.eye = 0.075f; s.topW = 0.075f;
                    return s;
                case "Fish_Pit_BoilingBream":        // layer 4: boiling bream
                    s.back = C(200, 70, 72); s.side = C(238, 126, 118); s.belly = C(255, 214, 200); s.fin = C(214, 88, 88); s.accent = C(255, 246, 236);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.7f; s.bodyLen = 1.05f; s.height = 0.36f; s.peak = 0.52f; s.blunt = 0.55f; s.ped = 0.15f;
                    s.tail = FishSpec.Forked; s.tailLen = 0.32f; s.tailH = 0.3f; s.dorsal = FishSpec.Spiky; s.d0 = 0.28f; s.d1 = 0.72f; s.dh = 0.16f; s.a0 = 0.2f;
                    s.a1 = 0.45f; s.ah = 0.12f; s.eye = 0.055f; s.topW = 0.1f;
                    return s;
                // THE CESSPIT (Cesspit.cs, CesspitFish.cs): the five fish of the crystal shallows
                case "Fish_Pit_GlassMinnow":        // so clear the spine shows through it
                    s.back = C(168, 228, 228); s.side = C(208, 244, 244); s.belly = C(238, 252, 252); s.fin = C(186, 238, 238); s.accent = C(58, 92, 112);
                    s.pattern = FishSpec.Stripe; s.patternAmt = 0.95f; s.bodyLen = 0.95f; s.height = 0.15f; s.peak = 0.6f; s.tail = FishSpec.Forked; s.tailLen = 0.3f; s.tailH = 0.22f;
                    s.d0 = 0.36f; s.d1 = 0.56f; s.dh = 0.1f; s.ah = 0.07f; s.pec = 0.11f; s.eye = 0.066f; s.topW = 0.075f;
                    return s;
                case "Fish_Pit_PrismPerch":         // every scale a little prism: violet back, cyan sides, a gold belly, white bars
                    s.back = C(112, 58, 172); s.side = C(62, 188, 212); s.belly = C(250, 220, 92); s.fin = C(232, 72, 172); s.accent = C(248, 248, 255);
                    s.pattern = FishSpec.Bars; s.patternAmt = 0.75f; s.bodyLen = 1.1f; s.height = 0.25f; s.peak = 0.58f; s.blunt = 0.66f; s.tail = FishSpec.Square; s.tailLen = 0.26f; s.tailH = 0.24f;
                    s.dorsal = FishSpec.Spiky; s.d0 = 0.24f; s.d1 = 0.72f; s.dh = 0.15f; s.ah = 0.09f; s.pec = 0.15f; s.jaw = 0.3f; s.eye = 0.05f; s.topW = 0.11f;
                    return s;
                case "Fish_Pit_Sunsucker":          // a round gold disc on the sand, spotted with pale light
                    s.back = C(236, 198, 88); s.side = C(250, 226, 140); s.belly = C(255, 242, 196); s.fin = C(240, 168, 60); s.accent = C(255, 252, 224);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.9f; s.flat = true; s.bodyLen = 0.98f; s.topW = 0.44f; s.tail = FishSpec.Round; s.tailLen = 0.18f; s.tailH = 0.16f; s.eye = 0.04f; s.height = 0.3f; s.dh = 0f; s.ah = 0f;
                    return s;
                case "Fish_Pit_CrystalRibbon":      // a long clear ribbon with a white line down it and a fin the whole way
                    s.back = C(118, 218, 208); s.side = C(178, 240, 232); s.belly = C(230, 252, 248); s.fin = C(140, 250, 228); s.accent = C(255, 255, 255);
                    s.pattern = FishSpec.Stripe; s.patternAmt = 0.7f; s.bodyLen = 1.75f; s.height = 0.07f; s.peak = 0.7f; s.ped = 0.55f; s.tail = FishSpec.Eel; s.tailLen = 0.16f; s.tailH = 0.07f;
                    s.dorsal = FishSpec.Low; s.d0 = 0.02f; s.d1 = 0.9f; s.dh = 0.07f; s.a0 = 0.02f; s.a1 = 0.7f; s.ah = 0.05f; s.pelvic = 0f; s.pec = 0.06f; s.eye = 0.034f; s.topW = 0.05f;
                    return s;
                case "Fish_Pit_BubbleCarp":         // pink, puffed, freckled with bubbles, a fan of a tail
                    s.back = C(232, 164, 186); s.side = C(248, 212, 222); s.belly = C(255, 240, 244); s.fin = C(220, 148, 178); s.accent = C(255, 255, 255);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.85f; s.bodyLen = 0.98f; s.height = 0.36f; s.peak = 0.55f; s.blunt = 0.42f; s.ped = 0.22f; s.tail = FishSpec.Fan; s.tailLen = 0.4f; s.tailH = 0.32f;
                    s.d0 = 0.3f; s.d1 = 0.62f; s.dh = 0.12f; s.ah = 0.08f; s.pec = 0.16f; s.pelvic = 0.07f; s.barbels = 0.05f; s.eye = 0.066f; s.topW = 0.17f;
                    return s;
                case "Fish_Salmon":
                    s.back = C(72, 96, 104); s.side = C(176, 178, 176); s.belly = C(232, 214, 206); s.fin = C(104, 110, 112); s.accent = C(40, 46, 52);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.75f; s.bodyLen = 1.28f; s.height = 0.2f; s.peak = 0.58f; s.tail = FishSpec.Square; s.tailLen = 0.26f; s.tailH = 0.22f;
                    s.d0 = 0.42f; s.d1 = 0.62f; s.dh = 0.11f; s.d2 = 0.05f; s.jaw = 0.25f; s.topW = 0.1f;
                    return s;
                case "Fish_Bass":
                    s.back = C(62, 84, 52); s.side = C(132, 150, 92); s.belly = C(226, 226, 196); s.fin = C(84, 100, 62); s.accent = C(30, 42, 28);
                    s.pattern = FishSpec.Stripe; s.patternAmt = 0.7f; s.bodyLen = 1.14f; s.height = 0.27f; s.peak = 0.6f; s.blunt = 0.68f; s.tail = FishSpec.Square; s.tailLen = 0.26f; s.tailH = 0.25f;
                    s.dorsal = FishSpec.Spiky; s.d0 = 0.26f; s.d1 = 0.7f; s.dh = 0.13f; s.jaw = 0.5f; s.topW = 0.115f; s.eye = 0.05f;
                    return s;
                case "Fish_Tilapia":
                    s.back = C(92, 96, 104); s.side = C(160, 158, 164); s.belly = C(226, 214, 208); s.fin = C(118, 104, 110); s.accent = C(64, 66, 76);
                    s.pattern = FishSpec.Bars; s.patternAmt = 0.4f; s.bodyLen = 1.04f; s.height = 0.31f; s.peak = 0.58f; s.blunt = 0.62f; s.tail = FishSpec.Round; s.tailLen = 0.26f; s.tailH = 0.24f;
                    s.dorsal = FishSpec.Spiky; s.d0 = 0.18f; s.d1 = 0.74f; s.dh = 0.12f; s.a0 = 0.16f; s.a1 = 0.44f; s.ah = 0.1f; s.topW = 0.12f; s.eye = 0.048f;
                    return s;
                case "Fish_Cod":
                    s.back = C(106, 98, 66); s.side = C(160, 152, 112); s.belly = C(232, 228, 210); s.fin = C(122, 112, 80); s.accent = C(72, 62, 40);
                    s.pattern = FishSpec.Mottle; s.patternAmt = 0.55f; s.bodyLen = 1.24f; s.height = 0.23f; s.peak = 0.66f; s.blunt = 0.66f; s.tail = FishSpec.Square; s.tailLen = 0.22f; s.tailH = 0.2f;
                    s.dorsal = FishSpec.Low; s.d0 = 0.12f; s.d1 = 0.72f; s.dh = 0.085f; s.a0 = 0.12f; s.a1 = 0.5f; s.ah = 0.07f; s.chin = 0.07f; s.topW = 0.115f; s.sag = 0.22f;
                    return s;
                case "Fish_Bluefish":
                    s.back = C(46, 92, 132); s.side = C(128, 170, 196); s.belly = C(228, 236, 238); s.fin = C(60, 100, 132); s.accent = C(30, 60, 96);
                    s.bodyLen = 1.2f; s.height = 0.22f; s.peak = 0.62f; s.tail = FishSpec.Forked; s.tailLen = 0.32f; s.tailH = 0.3f;
                    s.d0 = 0.22f; s.d1 = 0.58f; s.dh = 0.09f; s.dorsal = FishSpec.Low; s.jaw = 0.4f; s.teeth = 0.012f; s.topW = 0.1f;
                    return s;
                case "Fish_Guppy":
                    s.back = C(98, 116, 96); s.side = C(170, 180, 150); s.belly = C(232, 226, 200); s.fin = C(236, 132, 54); s.accent = C(222, 62, 96);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.5f; s.bodyLen = 0.8f; s.height = 0.17f; s.peak = 0.62f; s.blunt = 0.6f; s.tail = FishSpec.Fan; s.tailLen = 0.62f; s.tailH = 0.42f;
                    s.d0 = 0.3f; s.d1 = 0.56f; s.dh = 0.13f; s.ah = 0.06f; s.pec = 0.1f; s.pelvic = 0.05f; s.eye = 0.058f; s.topW = 0.085f;
                    return s;
                case "Fish_Frostfish":
                    s.back = C(140, 176, 204); s.side = C(208, 226, 238); s.belly = C(244, 248, 250); s.fin = C(150, 196, 226); s.accent = C(96, 150, 200);
                    s.pattern = FishSpec.Saddles; s.patternAmt = 0.35f; s.bodyLen = 1.5f; s.height = 0.135f; s.peak = 0.72f; s.blunt = 0.6f; s.ped = 0.12f; s.tail = FishSpec.Forked; s.tailLen = 0.2f; s.tailH = 0.16f;
                    s.dorsal = FishSpec.Low; s.d0 = 0.06f; s.d1 = 0.78f; s.dh = 0.075f; s.a0 = 0.06f; s.a1 = 0.36f; s.ah = 0.04f; s.pec = 0.11f; s.pelvic = 0f; s.jaw = 0.5f; s.teeth = 0.012f; s.topW = 0.07f; s.eye = 0.042f;
                    return s;
                case "Fish_Catfish":
                    s.back = C(70, 66, 58); s.side = C(120, 112, 96); s.belly = C(214, 204, 182); s.fin = C(84, 78, 68); s.accent = C(48, 44, 40);
                    s.pattern = FishSpec.Mottle; s.patternAmt = 0.3f; s.bodyLen = 1.3f; s.height = 0.2f; s.peak = 0.74f; s.blunt = 0.5f; s.ped = 0.26f; s.tail = FishSpec.Round; s.tailLen = 0.24f; s.tailH = 0.2f;
                    s.d0 = 0.5f; s.d1 = 0.64f; s.dh = 0.11f; s.d2 = 0.045f; s.a0 = 0.08f; s.a1 = 0.46f; s.ah = 0.07f; s.dorsal = FishSpec.Tri; s.barbels = 0.2f; s.topW = 0.11f; s.headW = 1.5f; s.eye = 0.034f; s.sag = 0.2f;
                    return s;
                case "Fish_Piranha":
                    s.back = C(74, 86, 96); s.side = C(150, 158, 162); s.belly = C(212, 70, 50); s.fin = C(120, 60, 52); s.accent = C(40, 46, 54);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.45f; s.bodyLen = 0.98f; s.height = 0.34f; s.peak = 0.56f; s.blunt = 0.55f; s.tail = FishSpec.Forked; s.tailLen = 0.26f; s.tailH = 0.27f;
                    s.d0 = 0.3f; s.d1 = 0.56f; s.dh = 0.11f; s.d2 = 0.04f; s.a0 = 0.14f; s.a1 = 0.46f; s.ah = 0.09f; s.jaw = 0.9f; s.teeth = 0.03f; s.eye = 0.05f; s.topW = 0.11f; s.sag = 0.16f;
                    return s;
                case "Fish_Dogfish":
                    s.back = C(92, 96, 104); s.side = C(140, 144, 150); s.belly = C(226, 226, 222); s.fin = C(84, 88, 98); s.accent = C(226, 226, 220);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.4f; s.bodyLen = 1.3f; s.height = 0.17f; s.peak = 0.7f; s.blunt = 0.72f; s.ped = 0.16f; s.tail = FishSpec.Shark; s.tailLen = 0.34f; s.tailH = 0.26f;
                    s.d0 = 0.5f; s.d1 = 0.66f; s.dh = 0.15f; s.d2 = 0.08f; s.a0 = 0.16f; s.a1 = 0.28f; s.ah = 0.05f; s.pec = 0.2f; s.jaw = 0.1f; s.topW = 0.105f; s.eye = 0.034f; s.sag = 0.05f;
                    return s;
                case "Fish_Marlin":
                    s.back = C(30, 58, 118); s.side = C(96, 140, 190); s.belly = C(226, 232, 236); s.fin = C(34, 62, 122); s.accent = C(120, 170, 220);
                    s.pattern = FishSpec.Bars; s.patternAmt = 0.3f; s.bodyLen = 1.14f; s.height = 0.2f; s.peak = 0.66f; s.blunt = 0.8f; s.ped = 0.1f; s.tail = FishSpec.Crescent; s.tailLen = 0.26f; s.tailH = 0.36f;
                    s.dorsal = FishSpec.Sail; s.d0 = 0.16f; s.d1 = 0.82f; s.dh = 0.26f; s.a0 = 0.18f; s.a1 = 0.34f; s.ah = 0.08f; s.pec = 0.2f; s.bill = 0.4f; s.topW = 0.085f; s.eye = 0.036f; s.sag = 0.04f;
                    return s;
                case "Fish_Tuna":
                    s.back = C(26, 46, 86); s.side = C(120, 142, 168); s.belly = C(226, 228, 226); s.fin = C(232, 190, 60); s.accent = C(40, 60, 100);
                    s.bodyLen = 1.22f; s.height = 0.3f; s.peak = 0.62f; s.blunt = 0.86f; s.ped = 0.07f; s.tail = FishSpec.Crescent; s.tailLen = 0.26f; s.tailH = 0.36f;
                    s.d0 = 0.44f; s.d1 = 0.62f; s.dh = 0.15f; s.d2 = 0.1f; s.a0 = 0.26f; s.a1 = 0.4f; s.ah = 0.12f; s.pec = 0.22f; s.pelvic = 0.05f; s.topW = 0.135f; s.eye = 0.042f; s.sag = 0.06f;
                    return s;
                case "Fish_Flounder":
                    s.back = C(116, 98, 70); s.side = C(150, 130, 96); s.belly = C(190, 170, 130); s.fin = C(134, 114, 82); s.accent = C(74, 60, 42);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.7f; s.flat = true; s.bodyLen = 1.06f; s.topW = 0.36f; s.tail = FishSpec.Round; s.tailLen = 0.24f; s.tailH = 0.2f; s.eye = 0.036f; s.height = 0.3f; s.dh = 0f; s.ah = 0f;
                    return s;
                case "Fish_Toxfish":
                    s.back = C(72, 104, 40); s.side = C(140, 170, 56); s.belly = C(226, 220, 130); s.fin = C(120, 70, 150); s.accent = C(120, 52, 150);
                    s.pattern = FishSpec.Mottle; s.patternAmt = 0.65f; s.bodyLen = 0.96f; s.height = 0.3f; s.peak = 0.56f; s.blunt = 0.5f; s.ped = 0.22f; s.tail = FishSpec.Round; s.tailLen = 0.22f; s.tailH = 0.2f;
                    s.dorsal = FishSpec.Spiky; s.d0 = 0.2f; s.d1 = 0.72f; s.dh = 0.14f; s.a0 = 0.18f; s.a1 = 0.42f; s.ah = 0.07f; s.spines = 0.26f; s.eye = 0.056f; s.topW = 0.16f; s.jaw = 0.2f;
                    return s;
                // ---- Vanilla Fishing Expanded's eighteen
                case "VCEF_RawAnchovy":
                    s.back = C(52, 92, 112); s.side = C(176, 190, 196); s.belly = C(236, 240, 240); s.fin = C(120, 140, 150); s.accent = C(200, 214, 220);
                    s.pattern = FishSpec.Stripe; s.patternAmt = 0.6f; s.bodyLen = 1.3f; s.height = 0.12f; s.peak = 0.6f; s.tail = FishSpec.Forked; s.tailLen = 0.26f; s.tailH = 0.18f;
                    s.dorsal = FishSpec.Tri; s.d0 = 0.42f; s.d1 = 0.58f; s.dh = 0.08f; s.ah = 0.05f; s.jaw = 0.3f; s.eye = 0.05f; s.topW = 0.07f; s.pec = 0.1f;
                    return s;
                case "VCEF_RawAngelfish":
                    s.back = C(176, 172, 150); s.side = C(222, 220, 206); s.belly = C(240, 238, 228); s.fin = C(196, 190, 170); s.accent = C(36, 34, 40);
                    s.pattern = FishSpec.Bars; s.patternAmt = 0.85f; s.bodyLen = 0.78f; s.height = 0.38f; s.peak = 0.55f; s.blunt = 0.55f; s.tail = FishSpec.Fan; s.tailLen = 0.34f; s.tailH = 0.3f;
                    s.dorsal = FishSpec.Sail; s.d0 = 0.05f; s.d1 = 0.62f; s.dh = 0.42f; s.a0 = 0.05f; s.a1 = 0.6f; s.ah = 0.36f; s.pec = 0.1f; s.pelvic = 0.22f; s.eye = 0.05f; s.topW = 0.08f; s.ped = 0.25f;
                    return s;
                case "VCEF_RawAnglerfish":
                    s.back = C(58, 46, 40); s.side = C(96, 78, 64); s.belly = C(140, 118, 96); s.fin = C(70, 56, 48); s.accent = C(40, 30, 26);
                    s.pattern = FishSpec.Mottle; s.patternAmt = 0.6f; s.bodyLen = 1.02f; s.height = 0.3f; s.peak = 0.78f; s.blunt = 0.4f; s.ped = 0.3f; s.tail = FishSpec.Round; s.tailLen = 0.2f; s.tailH = 0.16f;
                    s.dorsal = FishSpec.Low; s.d0 = 0.2f; s.d1 = 0.4f; s.dh = 0.07f; s.ah = 0.06f; s.jaw = 1f; s.teeth = 0.045f; s.barbels = 0.22f; s.eye = 0.03f; s.topW = 0.17f; s.headW = 1.6f; s.sag = 0.15f;
                    return s;
                case "VCEF_RawClownfish":
                    s.back = C(222, 104, 30); s.side = C(240, 130, 40); s.belly = C(246, 160, 70); s.fin = C(236, 120, 40); s.accent = C(248, 248, 244);
                    s.pattern = FishSpec.Bars; s.patternAmt = 1f; s.bodyLen = 0.86f; s.height = 0.26f; s.peak = 0.58f; s.blunt = 0.55f; s.tail = FishSpec.Round; s.tailLen = 0.26f; s.tailH = 0.22f;
                    s.dorsal = FishSpec.Spiky; s.d0 = 0.2f; s.d1 = 0.7f; s.dh = 0.13f; s.ah = 0.1f; s.pec = 0.13f; s.eye = 0.055f; s.topW = 0.1f;
                    return s;
                case "VCEF_RawEel":
                    s.back = C(70, 72, 44); s.side = C(120, 116, 70); s.belly = C(206, 196, 140); s.fin = C(90, 88, 56); s.accent = C(50, 52, 34);
                    s.bodyLen = 1.62f; s.height = 0.085f; s.peak = 0.65f; s.ped = 0.5f; s.tail = FishSpec.Eel; s.tailLen = 0.14f; s.tailH = 0.08f;
                    s.dorsal = FishSpec.Low; s.d0 = 0.02f; s.d1 = 0.8f; s.dh = 0.05f; s.a0 = 0.02f; s.a1 = 0.6f; s.ah = 0.04f; s.pelvic = 0f; s.pec = 0.07f; s.eye = 0.032f; s.topW = 0.06f; s.jaw = 0.3f;
                    return s;
                case "VCEF_RawGoldfish":
                    s.back = C(214, 110, 26); s.side = C(240, 150, 40); s.belly = C(248, 200, 110); s.fin = C(244, 160, 70); s.accent = C(250, 210, 140);
                    s.bodyLen = 0.84f; s.height = 0.27f; s.peak = 0.6f; s.blunt = 0.55f; s.tail = FishSpec.Fan; s.tailLen = 0.56f; s.tailH = 0.4f;
                    s.d0 = 0.3f; s.d1 = 0.7f; s.dh = 0.15f; s.ah = 0.08f; s.pec = 0.13f; s.pelvic = 0.08f; s.eye = 0.06f; s.topW = 0.11f;
                    return s;
                case "VCEF_RawHaddock":
                    s.back = C(84, 82, 92); s.side = C(156, 156, 164); s.belly = C(230, 230, 232); s.fin = C(96, 94, 104); s.accent = C(30, 30, 36);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.25f; s.bodyLen = 1.22f; s.height = 0.22f; s.peak = 0.66f; s.blunt = 0.66f; s.tail = FishSpec.Square; s.tailLen = 0.22f; s.tailH = 0.2f;
                    s.dorsal = FishSpec.Tri; s.d0 = 0.3f; s.d1 = 0.72f; s.dh = 0.13f; s.d2 = 0.08f; s.a0 = 0.12f; s.a1 = 0.48f; s.ah = 0.07f; s.chin = 0.04f; s.topW = 0.11f; s.sag = 0.18f;
                    return s;
                case "VCEF_RawHalibut":
                    s.back = C(82, 80, 58); s.side = C(118, 112, 80); s.belly = C(160, 150, 110); s.fin = C(96, 92, 66); s.accent = C(56, 54, 40);
                    s.pattern = FishSpec.Mottle; s.patternAmt = 0.5f; s.flat = true; s.bodyLen = 1.18f; s.topW = 0.3f; s.tail = FishSpec.Crescent; s.tailLen = 0.24f; s.tailH = 0.24f; s.eye = 0.03f; s.height = 0.3f; s.dh = 0f; s.ah = 0f;
                    return s;
                case "VCEF_RawHerring":
                    s.back = C(48, 96, 104); s.side = C(170, 190, 196); s.belly = C(236, 240, 242); s.fin = C(110, 134, 142); s.accent = C(140, 170, 180);
                    s.bodyLen = 1.24f; s.height = 0.16f; s.peak = 0.56f; s.tail = FishSpec.Forked; s.tailLen = 0.3f; s.tailH = 0.22f;
                    s.dorsal = FishSpec.Tri; s.d0 = 0.42f; s.d1 = 0.6f; s.dh = 0.1f; s.ah = 0.05f; s.jaw = 0.35f; s.eye = 0.048f; s.topW = 0.08f; s.pec = 0.11f; s.sag = 0.14f;
                    return s;
                case "VCEF_RawKoi":
                    s.back = C(236, 232, 222); s.side = C(244, 240, 232); s.belly = C(248, 246, 240); s.fin = C(236, 228, 214); s.accent = C(214, 70, 30);
                    s.pattern = FishSpec.Mottle; s.patternAmt = 0.95f; s.bodyLen = 1.24f; s.height = 0.21f; s.peak = 0.62f; s.blunt = 0.6f; s.tail = FishSpec.Forked; s.tailLen = 0.3f; s.tailH = 0.26f;
                    s.dorsal = FishSpec.Low; s.d0 = 0.3f; s.d1 = 0.7f; s.dh = 0.09f; s.ah = 0.07f; s.pec = 0.17f; s.pelvic = 0.08f; s.barbels = 0.07f; s.eye = 0.04f; s.topW = 0.12f;
                    return s;
                case "VCEF_RawLobster":
                    s.back = C(70, 40, 36); s.side = C(126, 56, 40); s.belly = C(196, 120, 80); s.fin = C(150, 70, 46); s.accent = C(186, 64, 40);
                    s.pattern = FishSpec.Bars; s.patternAmt = 0.45f; s.bodyLen = 1.0f; s.height = 0.14f; s.peak = 0.75f; s.blunt = 0.9f; s.ped = 0.55f; s.tail = FishSpec.Fan; s.tailLen = 0.24f; s.tailH = 0.2f;
                    s.dorsal = FishSpec.Tri; s.dh = 0f; s.ah = 0f; s.pec = 0f; s.pelvic = 0f; s.barbels = 0.55f; s.claws = 0.42f; s.eye = 0.03f; s.topW = 0.09f;
                    return s;
                case "VCEF_RawMackerel":
                    s.back = C(40, 92, 96); s.side = C(150, 176, 180); s.belly = C(236, 238, 232); s.fin = C(70, 96, 104); s.accent = C(16, 40, 50);
                    s.pattern = FishSpec.Bars; s.patternAmt = 0.75f; s.bodyLen = 1.2f; s.height = 0.18f; s.peak = 0.6f; s.blunt = 0.8f; s.ped = 0.08f; s.tail = FishSpec.Crescent; s.tailLen = 0.26f; s.tailH = 0.3f;
                    s.dorsal = FishSpec.Tri; s.d0 = 0.5f; s.d1 = 0.66f; s.dh = 0.11f; s.d2 = 0.07f; s.a0 = 0.26f; s.a1 = 0.38f; s.ah = 0.06f; s.pec = 0.14f; s.topW = 0.1f;
                    return s;
                case "VCEF_RawMinnow":
                    s.back = C(96, 100, 64); s.side = C(170, 168, 120); s.belly = C(226, 220, 184); s.fin = C(140, 132, 96); s.accent = C(50, 52, 40);
                    s.pattern = FishSpec.Stripe; s.patternAmt = 0.8f; s.bodyLen = 1.0f; s.height = 0.16f; s.peak = 0.6f; s.tail = FishSpec.Forked; s.tailLen = 0.28f; s.tailH = 0.2f;
                    s.d0 = 0.38f; s.d1 = 0.58f; s.dh = 0.11f; s.ah = 0.07f; s.pec = 0.11f; s.eye = 0.058f; s.topW = 0.08f;
                    return s;
                case "VCEF_RawPerch":
                    s.back = C(70, 90, 40); s.side = C(176, 180, 80); s.belly = C(230, 226, 180); s.fin = C(220, 100, 50); s.accent = C(40, 56, 30);
                    s.pattern = FishSpec.Bars; s.patternAmt = 0.8f; s.bodyLen = 1.08f; s.height = 0.25f; s.peak = 0.6f; s.blunt = 0.65f; s.tail = FishSpec.Forked; s.tailLen = 0.26f; s.tailH = 0.24f;
                    s.dorsal = FishSpec.Spiky; s.d0 = 0.42f; s.d1 = 0.74f; s.dh = 0.15f; s.d2 = 0.1f; s.ah = 0.09f; s.pec = 0.14f; s.pelvic = 0.1f; s.eye = 0.05f; s.topW = 0.11f;
                    return s;
                case "VCEF_RawPufferfish":
                    s.back = C(120, 110, 70); s.side = C(196, 186, 130); s.belly = C(240, 236, 214); s.fin = C(170, 150, 90); s.accent = C(60, 50, 30);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.85f; s.bodyLen = 0.92f; s.height = 0.34f; s.peak = 0.55f; s.blunt = 0.45f; s.ped = 0.2f; s.tail = FishSpec.Round; s.tailLen = 0.22f; s.tailH = 0.18f;
                    s.dorsal = FishSpec.Tri; s.d0 = 0.16f; s.d1 = 0.3f; s.dh = 0.1f; s.a0 = 0.16f; s.a1 = 0.3f; s.ah = 0.09f; s.spines = 0.18f; s.pec = 0.11f; s.pelvic = 0f; s.eye = 0.06f; s.topW = 0.18f;
                    return s;
                case "VCEF_RawSprat":
                    s.back = C(70, 110, 120); s.side = C(196, 206, 210); s.belly = C(240, 242, 244); s.fin = C(150, 166, 172); s.accent = C(120, 150, 160);
                    s.bodyLen = 1.12f; s.height = 0.15f; s.peak = 0.55f; s.tail = FishSpec.Forked; s.tailLen = 0.28f; s.tailH = 0.2f;
                    s.d0 = 0.44f; s.d1 = 0.58f; s.dh = 0.09f; s.ah = 0.05f; s.pec = 0.1f; s.eye = 0.055f; s.topW = 0.07f; s.sag = 0.2f;
                    return s;
                case "VCEF_RawSwordfish":
                    s.back = C(56, 50, 70); s.side = C(120, 118, 136); s.belly = C(214, 212, 216); s.fin = C(60, 54, 74); s.accent = C(90, 86, 110);
                    s.bodyLen = 1.12f; s.height = 0.19f; s.peak = 0.68f; s.blunt = 0.82f; s.ped = 0.08f; s.tail = FishSpec.Crescent; s.tailLen = 0.26f; s.tailH = 0.38f;
                    s.dorsal = FishSpec.Tri; s.d0 = 0.66f; s.d1 = 0.86f; s.dh = 0.24f; s.a0 = 0.2f; s.a1 = 0.32f; s.ah = 0.1f; s.pec = 0.22f; s.pelvic = 0f; s.bill = 0.52f; s.topW = 0.09f; s.eye = 0.04f; s.sag = 0.04f;
                    return s;
                case "VCEF_RawTrout":
                    s.back = C(70, 84, 56); s.side = C(176, 160, 130); s.belly = C(232, 222, 200); s.fin = C(120, 112, 88); s.accent = C(36, 36, 30);
                    s.pattern = FishSpec.Spots; s.patternAmt = 0.8f; s.bodyLen = 1.22f; s.height = 0.2f; s.peak = 0.58f; s.tail = FishSpec.Square; s.tailLen = 0.26f; s.tailH = 0.22f;
                    s.d0 = 0.42f; s.d1 = 0.62f; s.dh = 0.11f; s.d2 = 0.05f; s.jaw = 0.25f; s.topW = 0.1f;
                    return s;
            }
            return null;
        }

        public static int Seed(string name)
        {
            int h = 17;
            if (name != null) for (int i = 0; i < name.Length; i++) h = unchecked(h * 31 + name[i]);
            return h & 0x7FFFFFF;
        }

        // Any other fish (another mod's): its shape from its name where the name says something, otherwise from
        // its seed; its colours from its item's picture (mid: the commonest colour, dark, light), if given.
        public static FishSpec Guess(string defName, string label, float[] mid, float[] dark, float[] light)
        {
            string n = ((defName ?? "") + " " + (label ?? "")).ToLowerInvariant();
            FishSpec s = new FishSpec { key = defName, seed = Seed(defName) };
            var rng = new Random(s.seed);
            if (mid != null)
            {
                s.side = mid;
                s.back = dark ?? Scale(mid, 0.55f);
                s.belly = light ?? Blend(mid, new[] { 0.95f, 0.95f, 0.92f }, 0.6f);
                s.fin = Blend(s.back, mid, 0.4f);
                s.accent = Scale(s.back, 0.6f);
            }
            s.pattern = rng.Next(6); s.patternAmt = 0.3f + (float)rng.NextDouble() * 0.4f;
            s.bodyLen = 1.05f + (float)rng.NextDouble() * 0.3f;
            s.height = 0.19f + (float)rng.NextDouble() * 0.12f;
            s.peak = 0.56f + (float)rng.NextDouble() * 0.12f;
            s.tail = rng.Next(4); s.tailLen = 0.24f + (float)rng.NextDouble() * 0.08f; s.tailH = 0.2f + (float)rng.NextDouble() * 0.1f;
            s.dorsal = rng.Next(4) == 1 ? FishSpec.Tri : rng.Next(4);
            if (s.dorsal == FishSpec.Sail) s.dorsal = FishSpec.Tri;
            s.dh = 0.09f + (float)rng.NextDouble() * 0.06f;
            s.topW = 0.09f + s.height * 0.1f;
            if (Has(n, "eel", "moray", "lamprey", "ribbon", "oarfish")) { s.bodyLen = 1.6f; s.height = 0.085f; s.ped = 0.5f; s.tail = FishSpec.Eel; s.tailLen = 0.14f; s.dorsal = FishSpec.Low; s.d0 = 0.02f; s.d1 = 0.8f; s.dh = 0.05f; s.a0 = 0.02f; s.a1 = 0.6f; s.ah = 0.04f; s.pelvic = 0f; s.topW = 0.06f; }
            else if (Has(n, "flounder", "halibut", "sole", "plaice", "turbot", "ray", "skate", "flatfish")) { s.flat = true; s.topW = 0.34f; s.bodyLen = 1.05f; s.tail = FishSpec.Round; s.dh = 0f; s.ah = 0f; }
            else if (Has(n, "shark", "dogfish")) { s.bodyLen = 1.3f; s.height = 0.18f; s.peak = 0.7f; s.tail = FishSpec.Shark; s.tailLen = 0.34f; s.tailH = 0.27f; s.dorsal = FishSpec.Tri; s.d0 = 0.5f; s.d1 = 0.66f; s.dh = 0.16f; s.d2 = 0.07f; s.pec = 0.2f; s.pattern = FishSpec.None; }
            else if (Has(n, "marlin", "sword", "sail", "spear", "bill")) { s.bill = 0.4f; s.bodyLen = 1.14f; s.height = 0.2f; s.tail = FishSpec.Crescent; s.tailH = 0.36f; s.dorsal = FishSpec.Sail; s.d0 = 0.16f; s.d1 = 0.82f; s.dh = 0.24f; s.ped = 0.1f; }
            else if (Has(n, "tuna", "mackerel", "bonito", "albacore", "wahoo", "jack", "amberjack", "trevally")) { s.height = 0.28f; s.blunt = 0.86f; s.ped = 0.07f; s.tail = FishSpec.Crescent; s.tailH = 0.34f; s.d2 = 0.09f; s.pattern = FishSpec.None; }
            else if (Has(n, "catfish", "bullhead", "loach")) { s.barbels = 0.2f; s.headW = 1.5f; s.peak = 0.74f; s.blunt = 0.5f; s.tail = FishSpec.Round; }
            else if (Has(n, "puffer", "blowfish", "fugu", "tox", "urchin", "porcupine")) { s.spines = 0.26f; s.bodyLen = 0.96f; s.height = 0.3f; s.blunt = 0.5f; s.tail = FishSpec.Round; s.topW = 0.16f; }
            else if (Has(n, "piranha", "pacu")) { s.bodyLen = 0.98f; s.height = 0.34f; s.jaw = 0.9f; s.teeth = 0.03f; s.blunt = 0.55f; }
            else if (Has(n, "guppy", "betta", "goldfish", "koi", "angel")) { s.tail = FishSpec.Fan; s.tailLen = 0.5f; s.tailH = 0.38f; s.bodyLen = 0.85f; }
            else if (Has(n, "cod", "haddock", "pollock", "hake", "burbot")) { s.chin = 0.07f; s.dorsal = FishSpec.Low; s.d0 = 0.12f; s.d1 = 0.72f; }
            return s;
        }

        static bool Has(string n, params string[] words)
        {
            for (int i = 0; i < words.Length; i++) if (n.IndexOf(words[i], StringComparison.Ordinal) >= 0) return true;
            return false;
        }

        static float[] Scale(float[] c, float k) { return new[] { c[0] * k, c[1] * k, c[2] * k }; }
        static float[] Blend(float[] a, float[] b, float t) { return new[] { Lerp(a[0], b[0], t), Lerp(a[1], b[1], t), Lerp(a[2], b[2], t) }; }
    }
}
