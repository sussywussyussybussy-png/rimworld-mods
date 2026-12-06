// The Devil Whale's look, as numbers and paint. Plain C# (no game or engine types), like FeederArt: it runs on a
// background thread, and the same file compiles outside the game to look at the textures.
//
// Seen from above, head first: a blunt armoured head under a bone skull plate, a horn rooted at each rear corner of
// the plate sweeping out and forward around the head, fangs jutting from the upper jaw over a narrower lower jaw,
// deep-set slit-pupilled eyes under the brow; then a near-black leathery back with a row of keeled bone scutes down
// the spine and smaller studs beside it, pleated pale flanks, barnacles, a few old scars; long clawed flippers with
// the finger bones showing; a ragged crescent fluke.
// The Scarred one is the same animal after the first fight: ashen, its skull plate smashed in on the left and that
// horn snapped off, the left eye blind behind a scar, keloid scars and raw gashes, harpoons still in it trailing their
// ropes, bites out of its flanks, torn fins. Its wounds are painted a second time as a glow map: the drawer adds it
// over the body, brighter the nearer it is to death.
//
// Everything is painted in the creature's own space (cells): x across, s along from the snout. Each texture carries a
// height for every pixel as well as a colour; at the end the heights are lit (from above and a little from the front,
// so the light is the same on both sides whichever way it swims) and creases are darkened.
//
// Texture layout: RGBA, row 0 = the bottom row (the engine's order). Body textures: the top row is the snout; u runs
// across the MESH, which is wider than the hull (MeshWidthAt) to leave room for the horns, the teeth and the foam.
// Fins and fluke: row 0 = the root.
using System;
using System.Collections.Generic;

namespace OpenSeas
{
    public class LeviathanSkin { public FeederTex body, open, glow, fin, finL, fluke; }

    public static class LeviathanArt
    {
        public const float Snout = -1.6f, BodyLength = 20f, Total = BodyLength - Snout;
        public const float FinLen = 8f, FinWid = 3.6f, FlukeSpan = 11f, FlukeDepth = 4.2f;
        public const float EyeS = 3.6f, EyeOut = 0.75f;        // the eyes: this far in from the hull's edge

        // ------------------------------------------------------------------ shape
        static readonly float[] WS = { -1.6f, -1.05f, -0.35f, 0.5f, 1.5f, 2.8f, 4.2f, 6.0f, 8.0f, 10f, 12f, 14f, 16f, 18f, 20f };
        static readonly float[] WW = { 0.05f, 0.9f, 2.0f, 3.0f, 4.0f, 4.9f, 5.6f, 6.5f, 6.8f, 6.3f, 5.4f, 4.2f, 3.0f, 1.9f, 1.2f };

        // The hull's width at s (what its hitboxes use).
        public static float WidthAt(float s) { return Interp(WS, WW, s); }

        static float Interp(float[] xs, float[] ys, float x)
        {
            if (x <= xs[0]) return ys[0];
            for (int i = 1; i < xs.Length; i++)
                if (x <= xs[i]) { float t = (x - xs[i - 1]) / (xs[i] - xs[i - 1]); t = t * t * (3f - 2f * t); return ys[i - 1] + (ys[i] - ys[i - 1]) * t; }
            return ys[ys.Length - 1];
        }

        // The body is drawn as a ribbon of one width all the way down, wide enough for what sticks out past the hull
        // (the horns around the head, teeth, barnacles, foam). A ribbon whose width changed along it would shear the
        // texture into zigzags wherever it changed (each quad of the strip is two triangles).
        public const float MeshWidth = 9.6f;
        public static float MeshWidthAt(float s) { return MeshWidth; }

        // The painted hull: the hitbox width, with a rounder, fuller snout.
        static float HullHalf(float s)
        {
            float h = WidthAt(s) * 0.5f + 0.2f * S(1.5f, -0.9f, s);
            float nose = (float)Math.Sqrt(Math.Max(0f, s - Snout) * 1.5f);
            return Math.Min(h, nose);
        }

        // the skull plate's half width
        static readonly float[] PS = { -1.35f, -1.0f, 0f, 1.5f, 3.0f, 3.9f, 4.5f, 5.0f, 5.6f, 6.4f, 7.0f };
        static readonly float[] PW = { 0f, 0.33f, 0.72f, 1.12f, 1.5f, 1.72f, 1.5f, 0.95f, 0.4f, 0.14f, 0f };
        static float PlateHalf(float s)
        {
            if (s <= PS[0] || s >= PS[PS.Length - 1]) return 0f;
            float w = Interp(PS, PW, s);
            if (s > 4.2f) w *= 1f + 0.07f * (float)Math.Sin(s * 12f);
            return w;
        }

        // the horn's centre line (right side; mirrored for the left)
        static readonly float[] HornPts = { 1.5f, 4.5f, 2.85f, 4.8f, 3.75f, 3.95f, 3.98f, 2.75f, 3.6f, 1.45f };

        // ------------------------------------------------------------------ maths, noise
        public static float Clamp01(float x) { return x < 0f ? 0f : x > 1f ? 1f : x; }
        public static float S(float a, float b, float x) { float t = Clamp01((x - a) / (b - a)); return t * t * (3f - 2f * t); }
        internal static float Lerp(float a, float b, float t) { return a + (b - a) * Clamp01(t); }
        internal static float Sin(float x) { return (float)Math.Sin(x); }
        internal static float Cos(float x) { return (float)Math.Cos(x); }
        internal static float Exp(float x) { return (float)Math.Exp(x); }
        internal static float Sq(float x) { return x * x; }
        internal static float Bell(float x, float w) { return Exp(-Sq(x / w)); }

        static readonly float[] tab = MakeTab();
        static float[] MakeTab()
        {
            var r = new Random(4207);
            var t = new float[65536];
            for (int i = 0; i < t.Length; i++) t[i] = (float)r.NextDouble();
            return t;
        }
        internal static float VN(float x, float y)
        {
            int x0 = (int)Math.Floor(x), y0 = (int)Math.Floor(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            float a = tab[((y0 & 255) << 8) | (x0 & 255)], b = tab[((y0 & 255) << 8) | ((x0 + 1) & 255)];
            float c = tab[(((y0 + 1) & 255) << 8) | (x0 & 255)], d = tab[(((y0 + 1) & 255) << 8) | ((x0 + 1) & 255)];
            return a + (b - a) * fx + ((c + (d - c) * fx) - (a + (b - a) * fx)) * fy;
        }
        internal static float Fbm(float x, float y)
        {
            return VN(x, y) * 0.5f + VN(x * 2.1f + 13f, y * 2.1f) * 0.27f + VN(x * 4.3f, y * 4.3f + 7f) * 0.15f + VN(x * 8.7f + 3f, y * 8.7f) * 0.08f;
        }
        // cells: distance to the nearest and second nearest scattered point
        internal static void Cell(float x, float y, out float f1, out float f2)
        {
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
            f1 = 9f; f2 = 9f;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int cx = ix + dx, cy = iy + dy;
                    float px = cx + tab[((cy & 255) << 8) | (cx & 255)], py = cy + tab[(((cy + 91) & 255) << 8) | ((cx + 37) & 255)];
                    float d = (px - x) * (px - x) + (py - y) * (py - y);
                    if (d < f1) { f2 = f1; f1 = d; } else if (d < f2) f2 = d;
                }
            f1 = (float)Math.Sqrt(f1); f2 = (float)Math.Sqrt(f2);
        }

        internal struct V3
        {
            public float r, g, b;
            public V3(float r, float g, float b) { this.r = r; this.g = g; this.b = b; }
            public static V3 Mix(V3 a, V3 b, float t) { t = Clamp01(t); return new V3(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t); }
            public static V3 operator *(V3 a, float k) { return new V3(a.r * k, a.g * k, a.b * k); }
        }

        // ------------------------------------------------------------------ the canvas
        internal delegate void Px(int i, float dn, float t);

        internal class Layer
        {
            public int W, H;
            public float[] R, G, B, A, Hh, Sp, Em;      // colour, alpha, height (cells), wetness, glow
            public float[] rowS, rowHalf;               // along (cells) at each row; half the width the row spans (cells)
            public float S0, cellS;
            float[] cov, covT; int[] touched; int nT;

            public Layer(int w, int h, float s0, float len, Func<float, float> half)
            {
                W = w; H = h; S0 = s0; cellS = len / h;
                R = new float[w * h]; G = new float[w * h]; B = new float[w * h]; A = new float[w * h]; Hh = new float[w * h]; Sp = new float[w * h]; Em = new float[w * h];
                rowS = new float[h]; rowHalf = new float[h];
                for (int j = 0; j < h; j++) { rowS[j] = s0 + (j + 0.5f) * cellS; rowHalf[j] = half(rowS[j]); }
                Scratch();
            }
            Layer() { }
            void Scratch() { cov = new float[W * H]; covT = new float[W * H]; touched = new int[W * H]; for (int i = 0; i < cov.Length; i++) cov[i] = -1f; }
            public Layer Clone()
            {
                var l = new Layer { W = W, H = H, S0 = S0, cellS = cellS, rowS = rowS, rowHalf = rowHalf };
                l.R = (float[])R.Clone(); l.G = (float[])G.Clone(); l.B = (float[])B.Clone(); l.A = (float[])A.Clone(); l.Hh = (float[])Hh.Clone(); l.Sp = (float[])Sp.Clone(); l.Em = (float[])Em.Clone();
                l.cov = cov; l.covT = covT; l.touched = touched;        // the scratch space is shared: one shape at a time
                return l;
            }
            public float X(int px, int j) { return ((px + 0.5f) / W - 0.5f) * 2f * rowHalf[j]; }
            public V3 Col(int i) { return new V3(R[i], G[i], B[i]); }
            public void Set(int i, V3 c) { R[i] = c.r; G[i] = c.g; B[i] = c.b; }
            public void Mix(int i, V3 c, float k) { k = Clamp01(k); R[i] += (c.r - R[i]) * k; G[i] += (c.g - G[i]) * k; B[i] += (c.b - B[i]) * k; }
            public void Mul(int i, float k) { R[i] *= k; G[i] *= k; B[i] *= k; }

            // A shape is a set of capsules (round-ended tapering strokes); each pixel inside gets its distance from the
            // nearest centre line (0 on it .. 1 at the edge) and how far along the stroke it is.
            public void Seg(float x0, float s0, float r0, float x1, float s1, float r1, float t0, float t1)
            {
                float pad = Math.Max(r0, r1);
                if (pad <= 0f) return;
                int ja = (int)Math.Floor((Math.Min(s0, s1) - pad - S0) / cellS - 0.5f), jb = (int)Math.Ceiling((Math.Max(s0, s1) + pad - S0) / cellS - 0.5f);
                if (ja < 0) ja = 0; if (jb > H - 1) jb = H - 1;
                float dx = x1 - x0, ds = s1 - s0, len2 = dx * dx + ds * ds;
                float xa = Math.Min(x0, x1) - pad, xb = Math.Max(x0, x1) + pad;
                for (int j = ja; j <= jb; j++)
                {
                    float half = rowHalf[j], s = rowS[j];
                    int pa = (int)Math.Floor((xa / half * 0.5f + 0.5f) * W - 0.5f), pb = (int)Math.Ceiling((xb / half * 0.5f + 0.5f) * W - 0.5f);
                    if (pa < 0) pa = 0; if (pb > W - 1) pb = W - 1;
                    float step = 2f * half / W, x = ((pa + 0.5f) / W - 0.5f) * 2f * half;
                    for (int px = pa; px <= pb; px++, x += step)
                    {
                        float u = len2 < 1e-9f ? 0f : ((x - x0) * dx + (s - s0) * ds) / len2;
                        if (u < 0f) u = 0f; else if (u > 1f) u = 1f;
                        float r = r0 + (r1 - r0) * u;
                        if (r <= 0f) continue;
                        float qx = x - (x0 + dx * u), qs = s - (s0 + ds * u);
                        float d2 = qx * qx + qs * qs;
                        if (d2 >= r * r) continue;
                        float dn = (float)Math.Sqrt(d2) / r;
                        int i = j * W + px;
                        if (cov[i] < 0f) { cov[i] = dn; covT[i] = t0 + (t1 - t0) * u; touched[nT++] = i; }
                        else if (dn < cov[i]) { cov[i] = dn; covT[i] = t0 + (t1 - t0) * u; }
                    }
                }
            }
            public void End(Px f)
            {
                for (int k = 0; k < nT; k++) { int i = touched[k]; f(i, cov[i], covT[i]); cov[i] = -1f; }
                nT = 0;
            }
            public void Disk(float x, float s, float r, Px f) { Seg(x, s, r, x, s, r, 0f, 0f); End(f); }
            // a smooth curve through the points (x0, s0, x1, s1, ...), its radius given along it (0 start .. 1 end)
            public void Curve(float[] p, Func<float, float> rad, int sub)
            {
                int n = p.Length / 2;
                float px0 = p[0], ps0 = p[1], pt = 0f;
                for (int k = 0; k < n - 1; k++)
                {
                    int a = Math.Max(0, k - 1), b = k, c = k + 1, d = Math.Min(n - 1, k + 2);
                    for (int q = 1; q <= sub; q++)
                    {
                        float u = q / (float)sub, u2 = u * u, u3 = u2 * u;
                        float x = 0.5f * (2f * p[b * 2] + (-p[a * 2] + p[c * 2]) * u + (2f * p[a * 2] - 5f * p[b * 2] + 4f * p[c * 2] - p[d * 2]) * u2 + (-p[a * 2] + 3f * p[b * 2] - 3f * p[c * 2] + p[d * 2]) * u3);
                        float s = 0.5f * (2f * p[b * 2 + 1] + (-p[a * 2 + 1] + p[c * 2 + 1]) * u + (2f * p[a * 2 + 1] - 5f * p[b * 2 + 1] + 4f * p[c * 2 + 1] - p[d * 2 + 1]) * u2 + (-p[a * 2 + 1] + 3f * p[b * 2 + 1] - 3f * p[c * 2 + 1] + p[d * 2 + 1]) * u3);
                        float t = (k + u) / (n - 1);
                        Seg(px0, ps0, rad(pt), x, s, rad(t), pt, t);
                        px0 = x; ps0 = s; pt = t;
                    }
                }
            }

            // Lights the heights and writes the rows j0 .. j1 (all of them by default) as bytes.
            public FeederTex Done(bool flip, int j0, int j1, FeederTex into)
            {
                if (j1 < 0) j1 = H;
                var o = into ?? new FeederTex { W = W, H = H, Px = new byte[W * H * 4] };
                const int Rr = 7;
                int a0 = Math.Max(0, j0 - Rr), a1 = Math.Min(H, j1 + Rr), rows = a1 - a0;
                float[] tmp = new float[W * rows], bl = new float[W * rows];
                for (int j = 0; j < rows; j++)
                {
                    int b = (a0 + j) * W; float sum = 0f; int cnt = 0;
                    for (int x = 0; x <= Math.Min(W - 1, Rr); x++) { sum += Hh[b + x]; cnt++; }
                    for (int x = 0; x < W; x++)
                    {
                        tmp[j * W + x] = sum / cnt;
                        int add = x + Rr + 1, rem = x - Rr;
                        if (add < W) { sum += Hh[b + add]; cnt++; }
                        if (rem >= 0) { sum -= Hh[b + rem]; cnt--; }
                    }
                }
                for (int x = 0; x < W; x++)
                {
                    float sum = 0f; int cnt = 0;
                    for (int j = 0; j <= Math.Min(rows - 1, Rr); j++) { sum += tmp[j * W + x]; cnt++; }
                    for (int j = 0; j < rows; j++)
                    {
                        bl[j * W + x] = sum / cnt;
                        int add = j + Rr + 1, rem = j - Rr;
                        if (add < rows) { sum += tmp[add * W + x]; cnt++; }
                        if (rem >= 0) { sum -= tmp[rem * W + x]; cnt--; }
                    }
                }
                for (int j = j0; j < j1; j++)
                {
                    float dxw = 2f * rowHalf[j] / W;
                    int jm = j > 0 ? j - 1 : j, jp = j < H - 1 ? j + 1 : j;
                    for (int x = 0; x < W; x++)
                    {
                        int i = j * W + x;
                        int xm = x > 0 ? x - 1 : x, xp = x < W - 1 ? x + 1 : x;
                        float hx = (Hh[j * W + xp] - Hh[j * W + xm]) / (dxw * Math.Max(1, xp - xm));
                        float hs = (Hh[jp * W + x] - Hh[jm * W + x]) / (cellS * Math.Max(1, jp - jm));
                        const float K = 1.7f;
                        float nx = -hx * K, ns = -hs * K, nz = 1f;
                        float inv = 1f / (float)Math.Sqrt(nx * nx + ns * ns + nz * nz);
                        ns *= inv; nz *= inv;
                        float lit = (ns * -0.42f + nz * 0.907f) / 0.907f;                 // from above and a little from the front
                        float shade = lit < 1f ? 0.42f + 0.58f * Math.Max(0f, lit) : 1f + (lit - 1f) * 3.2f;
                        float cav = (Hh[i] - bl[(j - a0) * W + x]) * 5.5f;                // creases dark, ridges light
                        shade *= cav < 0f ? Math.Max(0.5f, 1f + cav) : Math.Min(1.3f, 1f + cav * 0.7f);
                        float ndh = ns * -0.215f + nz * 0.9765f;
                        float sp = (float)Math.Pow(Math.Max(0f, ndh), 46.0);
                        sp = Math.Max(0f, sp - 0.36f) * 1.4f * Sp[i];
                        float al = A[i];
                        float edge = 0.62f + 0.38f * S(0.15f, 0.95f, al);                // a darker contour, like the game's sprites
                        float r = (R[i] * shade + sp * 0.62f) * edge, g = (G[i] * shade + sp * 0.72f) * edge, b = (B[i] * shade + sp * 0.78f) * edge;
                        int y = flip ? H - 1 - j : j;
                        int q = (y * W + x) * 4;
                        if (al <= 0.003f) { o.Px[q] = 22; o.Px[q + 1] = 27; o.Px[q + 2] = 33; o.Px[q + 3] = 0; continue; }
                        o.Px[q] = (byte)(Clamp01(r) * 255f); o.Px[q + 1] = (byte)(Clamp01(g) * 255f); o.Px[q + 2] = (byte)(Clamp01(b) * 255f); o.Px[q + 3] = (byte)(Clamp01(al) * 255f);
                    }
                }
                return o;
            }

            // The glow map: where it burns, and how hot.
            public FeederTex Glow(bool flip)
            {
                var o = new FeederTex { W = W, H = H, Px = new byte[W * H * 4] };
                const int Rr = 4;
                float[] tmp = new float[W * H];
                for (int j = 0; j < H; j++)
                    for (int x = 0; x < W; x++)
                    {
                        float sum = 0f; int c = 0;
                        for (int d = -Rr; d <= Rr; d++) { int xx = x + d; if (xx < 0 || xx >= W) continue; sum += Em[j * W + xx]; c++; }
                        tmp[j * W + x] = sum / c;
                    }
                for (int j = 0; j < H; j++)
                    for (int x = 0; x < W; x++)
                    {
                        float sum = 0f; int c = 0;
                        for (int d = -Rr; d <= Rr; d++) { int jj = j + d; if (jj < 0 || jj >= H) continue; sum += tmp[jj * W + x]; c++; }
                        int i = j * W + x;
                        float halo = sum / c * 1.5f, core = Em[i];
                        float e = Clamp01(Math.Max(core, halo)) * Math.Min(1f, A[i] * 1.5f);
                        int y = flip ? H - 1 - j : j;
                        int q = (y * W + x) * 4;
                        float hot = Clamp01(core * 1.1f);
                        o.Px[q] = 255; o.Px[q + 1] = (byte)(Lerp(60f, 215f, hot)); o.Px[q + 2] = (byte)(Lerp(22f, 120f, hot * hot)); o.Px[q + 3] = (byte)(e * 255f);
                    }
                return o;
            }
        }

        // ------------------------------------------------------------------ small painted things
        internal static void Bump(Layer L, float x, float s, float r, float height, V3 col, float colK)
        {
            L.Disk(x, s, r, delegate(int i, float dn, float t) { float k = 1f - dn * dn; L.Hh[i] += height * k; L.Mix(i, col, colK * k); });
        }

        internal static void Barnacle(Layer L, float x, float s, float r)
        {
            V3 shell = new V3(0.70f, 0.68f, 0.58f), pit = new V3(0.10f, 0.09f, 0.08f);
            L.Disk(x, s, r, delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.8f, dn), ring = Bell(dn - 0.6f, 0.24f);
                L.Mix(i, shell * (0.72f + 0.36f * ring), k);
                L.Mix(i, pit, S(0.36f, 0.12f, dn));
                L.Hh[i] += (0.085f * ring - 0.03f * S(0.4f, 0f, dn)) * (r / 0.1f) * k;
                L.Sp[i] *= 0.4f;
                if (k > L.A[i]) L.A[i] = k;
            });
        }

        internal static void Cluster(Layer L, Random rnd, float x, float s, float spread, int n)
        {
            for (int k = 0; k < n; k++)
            {
                double a = rnd.NextDouble() * Math.PI * 2, d = Math.Sqrt(rnd.NextDouble()) * spread;
                Barnacle(L, x + (float)(Math.Cos(a) * d), s + (float)(Math.Sin(a) * d * 1.25), 0.055f + (float)rnd.NextDouble() * 0.07f);
            }
        }

        // a thin old scar: a pale groove
        internal static void Scratch(Layer L, float[] pts, float width, float strength)
        {
            V3 pale = new V3(0.60f, 0.60f, 0.58f);
            L.Curve(pts, delegate(float t) { return width * (0.35f + 0.65f * Sin((float)Math.PI * t)); }, 6);
            L.End(delegate(int i, float dn, float t) { float k = (1f - dn) * strength; L.Mix(i, pale, k); L.Hh[i] -= 0.02f * k; });
        }

        // a healed wound: a raised, puckered pale ridge. raw > 0: still open down the middle, and burning.
        internal static void Keloid(Layer L, float[] pts, float width, float raw)
        {
            V3 ridge = new V3(0.66f, 0.55f, 0.52f), core = new V3(0.34f, 0.07f, 0.07f);
            float len = 0f;
            for (int k = 2; k < pts.Length; k += 2) len += (float)Math.Sqrt(Sq(pts[k] - pts[k - 2]) + Sq(pts[k + 1] - pts[k - 1]));
            L.Curve(pts, delegate(float t) { return width * (0.25f + 0.75f * (float)Math.Pow(Math.Sin(Math.PI * t), 0.6)); }, 8);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.7f, dn);
                float pucker = 0.5f + 0.5f * Sin(t * len * 21f + dn * 2f);
                L.Mix(i, ridge * (0.82f + 0.3f * pucker), k * 0.9f);
                L.Hh[i] += 0.055f * (1f - dn * dn) * (0.7f + 0.3f * pucker);
                L.Sp[i] = 0.75f;
                if (raw > 0f)
                {
                    float c = S(0.55f, 0.2f, dn) * raw;
                    L.Mix(i, core, c);
                    L.Hh[i] -= 0.08f * c;
                    L.Em[i] = Math.Max(L.Em[i], c * (0.55f + 0.45f * pucker));
                }
            });
        }

        // a fang: ivory, tapering from its root
        internal static void Tooth(Layer L, float x, float s, float dx, float ds, float len, float r)
        {
            V3 ivory = new V3(0.88f, 0.84f, 0.70f), root = new V3(0.52f, 0.44f, 0.33f);
            float m = (float)Math.Sqrt(dx * dx + ds * ds); dx /= m; ds /= m;
            L.Seg(x, s, r, x + dx * len, s + ds * len, r * 0.12f, 0f, 1f);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.72f, dn);
                L.Mix(i, V3.Mix(root, ivory, S(0f, 0.3f, t)) * (1f - 0.25f * dn), k);
                L.Hh[i] = Lerp(L.Hh[i], 0.16f * (1f - 0.6f * t) * (1f - dn * dn) + 0.03f, k);
                L.Sp[i] = 1f;
                if (k > L.A[i]) L.A[i] = k;
            });
        }

        // ------------------------------------------------------------------ the body
        static Layer PaintBody(bool scarred)
        {
            const int W = 768, H = 2048;
            var L = new Layer(W, H, Snout, Total, delegate(float s) { return MeshWidthAt(s) * 0.5f; });
            V3 dorsal = scarred ? new V3(0.150f, 0.148f, 0.155f) : new V3(0.080f, 0.098f, 0.125f);
            V3 flank = scarred ? new V3(0.30f, 0.295f, 0.30f) : new V3(0.20f, 0.24f, 0.285f);
            V3 low = scarred ? new V3(0.47f, 0.455f, 0.43f) : new V3(0.40f, 0.44f, 0.46f);
            V3 pale = scarred ? new V3(0.56f, 0.535f, 0.49f) : new V3(0.42f, 0.46f, 0.48f);
            V3 bone = scarred ? new V3(0.63f, 0.61f, 0.56f) : new V3(0.74f, 0.69f, 0.56f);
            V3 grime = scarred ? new V3(0.25f, 0.23f, 0.21f) : new V3(0.30f, 0.29f, 0.23f);
            V3 jawCol = scarred ? new V3(0.36f, 0.35f, 0.35f) : new V3(0.30f, 0.33f, 0.36f);
            V3 water = new V3(0.07f, 0.13f, 0.17f);

            for (int j = 0; j < H; j++)
            {
                float s = L.rowS[j], hull = HullHalf(s), pw = PlateHalf(s);
                float head = S(3.15f, 2.55f, s);
                for (int px = 0; px < W; px++)
                {
                    int i = j * W + px;
                    float x = L.X(px, j), ax = Math.Abs(x), d = hull - ax;
                    if (d < -0.03f || hull < 0.02f) { L.Set(i, flank); continue; }
                    float e = ax / hull;
                    float n1 = Fbm(x * 0.9f + 11f, s * 0.55f), n2 = Fbm(x * 5f + 3f, s * 5f);
                    V3 col = V3.Mix(dorsal, flank, S(0.22f, 0.86f, e));
                    col = V3.Mix(col, low, S(0.84f, 1f, e) * 0.55f);
                    col = V3.Mix(col, pale, S(0.56f, 0.72f, n1) * S(0.1f, 0.6f, e) * (scarred ? 0.5f : 0.3f));
                    col = col * (0.84f + 0.32f * n2) * Lerp(1f, 0.8f, S(12f, 20f, s));
                    float h = 0.5f * hull * (float)Math.Sqrt(Math.Max(0f, 1f - e * e)) * 0.16f;      // a little of its roundness
                    float sp = 0.55f;
                    // leathery hide: fine cracks between cells of skin
                    float f1, f2;
                    Cell(x * 3.4f, s * 2.3f, out f1, out f2);
                    float crack = S(0.1f, 0f, f2 - f1);
                    h -= 0.016f * crack; col = col * (1f - 0.19f * crack);
                    // folds behind the head
                    float neck = S(5.3f, 6f, s) * S(8.4f, 7.2f, s) * S(1f, 0.6f, e);
                    if (neck > 0f) h += 0.004f * Sin(s * 9.5f + x * x * 0.35f + Sin(x * 2.2f) * 0.6f) * neck;
                    // pleats along the flanks
                    float pl = S(0.5f, 0.7f, e) * S(1f, 0.92f, e) * S(2.6f, 4f, s) * S(13f, 10f, s);
                    if (pl > 0f) { float g = Sin(d * 30f); h += 0.024f * g * pl; if (g < 0f) col = col * (1f + 0.14f * pl * g); }
                    // keels down the tail stock
                    float keel = S(14f, 16f, s) * Bell(e - 0.55f, 0.08f);
                    h += 0.03f * keel; col = V3.Mix(col, pale, keel * 0.25f);
                    if (head > 0f)
                    {
                        // the lower jaw shows as a band outside the upper lip
                        float band = S(0.37f, 0.29f, d);
                        h -= 0.08f * band * head; col = V3.Mix(col, jawCol, band * head * 0.85f);
                        float lip = Bell(d - 0.33f, 0.03f);
                        col = col * (1f - 0.8f * lip * head); h -= 0.05f * lip * head;
                        h += 0.05f * Bell(d - 0.5f, 0.11f) * head;
                    }
                    if (pw > 0f)
                    {
                        float dP = pw - ax;
                        if (dP > -0.04f)
                        {
                            float k = S(-0.03f, 0.03f, dP);
                            float ph = 0.16f * S(0f, 0.2f, dP) + 0.06f * Bell(x, 0.22f);
                            V3 pc = bone * (0.8f + 0.3f * Fbm(x * 3f + 5f, s * 3f));
                            pc = V3.Mix(pc, grime, S(0.16f, 0f, dP) * 0.6f + S(0.5f, 0.78f, Fbm(x * 1.3f + 7f, s * 1.1f)) * 0.4f);
                            float g1, g2;
                            Cell(x * 9f, s * 9f, out g1, out g2);
                            float pit = S(0.2f, 0.08f, g1);
                            pc = pc * (1f - 0.3f * pit); ph -= 0.014f * pit;
                            // growth lines following its edge
                            pc = pc * (1f - 0.1f * S(0.6f, 1f, Sin(dP * 42f)) * S(0.5f, 0.1f, dP));
                            col = V3.Mix(col, pc, k); h += ph * k; sp = Lerp(sp, 0.22f, k);
                        }
                    }
                    col = V3.Mix(col, water, S(0.14f, 0f, d) * 0.5f);                    // going under at the waterline
                    L.Set(i, col); L.Hh[i] = h; L.Sp[i] = sp;
                    L.A[i] = S(0f, 0.06f, d);
                }
            }

            var rnd = new Random(scarred ? 77 : 11);
            // sutures of the skull plate
            V3 seam = new V3(0.16f, 0.14f, 0.11f);
            {
                var mid = new List<float>();
                for (float s = -1.05f; s <= 5.3f; s += 0.3f) { mid.Add(0.05f * Sin(s * 7f)); mid.Add(s); }
                L.Curve(mid.ToArray(), delegate(float t) { return 0.032f; }, 4);
                L.End(delegate(int i, float dn, float t) { float k = 1f - dn; L.Mix(i, seam, k * 0.8f); L.Hh[i] -= 0.05f * k; });
                foreach (float s0 in new[] { 0.35f, 1.85f, 3.1f })
                {
                    var p = new List<float>();
                    float pwid = PlateHalf(s0 + 0.3f);
                    for (float x = -pwid; x <= pwid + 0.01f; x += pwid / 6f) { p.Add(x); p.Add(s0 + 0.1f * Sin(x * 7f) + 0.28f * Math.Abs(x)); }
                    L.Curve(p.ToArray(), delegate(float t) { return 0.03f; }, 4);
                    L.End(delegate(int i, float dn, float t) { float k = 1f - dn; L.Mix(i, seam, k * 0.75f); L.Hh[i] -= 0.045f * k; });
                }
            }
            // brow bosses over the eyes
            for (int side = -1; side <= 1; side += 2) Bump(L, side * 1.28f, 3.75f, 0.55f, 0.11f, bone * 1.05f, 0.25f);

            // the eyes: a pit under the brow, wrinkled lids, a pale iris with a slit
            float eyeX = WidthAt(EyeS) * 0.5f - EyeOut;
            for (int side = -1; side <= 1; side += 2)
            {
                float ex = side * eyeX;
                bool blind = scarred && side < 0;
                L.Seg(ex, EyeS - 0.08f, 0.44f, ex, EyeS + 0.08f, 0.44f, 0f, 1f);
                L.End(delegate(int i, float dn, float t)
                {
                    float lid = Bell(dn - 0.72f, 0.2f), pitK = S(0.6f, 0.4f, dn);
                    L.Hh[i] += 0.07f * lid - 0.1f * pitK;
                    L.Mul(i, 1f + 0.25f * lid * (0.5f + 0.5f * Sin(dn * 26f)));
                    L.Mix(i, new V3(0.03f, 0.035f, 0.045f), pitK * 0.95f);
                });
                V3 iris = blind ? new V3(0.72f, 0.74f, 0.72f) : new V3(0.72f, 0.92f, 0.95f);
                L.Disk(ex, EyeS, 0.17f, delegate(int i, float dn, float t) { L.Mix(i, iris * (1f - 0.3f * dn), S(1f, 0.7f, dn)); L.Sp[i] = 1f; L.Hh[i] += 0.04f * (1f - dn * dn); });
                if (!blind)
                {
                    L.Seg(ex, EyeS - 0.11f, 0.04f, ex, EyeS + 0.11f, 0.04f, 0f, 1f);
                    L.End(delegate(int i, float dn, float t) { L.Mix(i, new V3(0.01f, 0.01f, 0.02f), S(1f, 0.5f, dn)); });
                }
            }

            // horns: a rough collar where each leaves the skull, then the horn itself, ringed, dark at the tip
            for (int side = -1; side <= 1; side += 2)
            {
                bool broken = scarred && side < 0;
                float[] hp = (float[])HornPts.Clone();
                for (int k = 0; k < hp.Length; k += 2) hp[k] *= side;
                L.Disk(hp[0], hp[1], 0.52f, delegate(int i, float dn, float t) { float ring = Bell(dn - 0.72f, 0.2f); L.Hh[i] += 0.07f * ring; L.Mul(i, 1f - 0.3f * ring * (0.5f + 0.5f * Sin(dn * 40f + i * 0.01f))); });
                V3 hRoot = new V3(0.40f, 0.35f, 0.28f), hMid = scarred ? new V3(0.72f, 0.69f, 0.60f) : new V3(0.84f, 0.79f, 0.64f), hTip = new V3(0.17f, 0.15f, 0.14f), marrow = new V3(0.36f, 0.12f, 0.10f);
                L.Curve(hp, delegate(float t) { return 0.30f * (float)Math.Pow(Math.Max(0f, 1f - Math.Pow(t, 1.6)), 0.75) + 0.012f; }, 14);
                L.End(delegate(int i, float dn, float t)
                {
                    float cut = 0.47f + 0.07f * (Fbm(dn * 7f + 3f, t * 30f) - 0.5f) + (dn - 0.5f) * 0.05f;
                    if (broken && t > cut) return;
                    float k = S(1f, 0.82f, dn);
                    float taper = (float)Math.Pow(Math.Max(0f, 1f - Math.Pow(t, 1.6)), 0.75);
                    float ring = 0.5f + 0.5f * Sin(t * 105f + dn * 1.5f);
                    V3 c = V3.Mix(hRoot, hMid, S(0f, 0.22f, t));
                    c = V3.Mix(c, hTip, S(0.7f, 0.98f, t));
                    c = c * (1f - 0.2f * ring * (1f - t)) * (0.86f + 0.28f * Fbm(dn * 3f, t * 26f));
                    if (broken) c = V3.Mix(c, marrow, S(cut - 0.035f, cut, t) * 0.9f);
                    L.Mix(i, c, k);
                    L.Hh[i] = Lerp(L.Hh[i], 0.16f + 0.36f * taper * (float)Math.Sqrt(Math.Max(0f, 1f - dn * dn)) + 0.006f * ring, k);
                    L.Sp[i] = Lerp(L.Sp[i], 0.5f, k);
                    if (broken) L.Em[i] = Math.Max(L.Em[i], S(cut - 0.03f, cut, t) * 0.6f * k);
                    if (k > L.A[i]) L.A[i] = k;
                });
            }

            // blowholes: two slits on a low mound behind the skull plate
            Bump(L, 0f, 7.45f, 0.42f, 0.06f, dorsal, 0.2f);
            for (int side = -1; side <= 1; side += 2)
            {
                L.Seg(side * 0.07f, 7.3f, 0.045f, side * 0.17f, 7.62f, 0.035f, 0f, 1f);
                L.End(delegate(int i, float dn, float t) { L.Mix(i, new V3(0.02f, 0.02f, 0.03f), S(1f, 0.4f, dn)); L.Hh[i] -= 0.06f * (1f - dn); });
            }

            // keeled bone scutes down the spine, studs beside them
            V3 scute = scarred ? new V3(0.50f, 0.49f, 0.46f) : new V3(0.56f, 0.55f, 0.48f);
            for (float s = 8.15f; s < 18.7f; )
            {
                float t0 = (s - 8.15f) / 10.5f, r = Lerp(0.40f, 0.13f, t0);
                bool gone = scarred && (Math.Abs(s - 10.4f) < 0.5f || Math.Abs(s - 14.2f) < 0.4f);       // torn out
                if (!gone)
                {
                    L.Seg(0f, s - r * 0.9f, r * 0.55f, 0f, s + r * 0.9f, r, 0f, 1f);
                    L.End(delegate(int i, float dn, float t)
                    {
                        float k = S(1f, 0.8f, dn), top = (float)Math.Pow(1f - dn, 1.25);
                        L.Mix(i, V3.Mix(grime, scute, S(0.95f, 0.35f, dn)) * (0.85f + 0.3f * top), k);
                        L.Hh[i] += 0.55f * r * top * k;
                        L.Sp[i] = Lerp(L.Sp[i], 0.3f, k);
                    });
                }
                else Bump(L, 0f, s, r * 0.9f, -0.05f, new V3(0.30f, 0.09f, 0.09f), 0.8f);
                s += r * 2.25f + 0.1f;
            }
            for (int row = 0; row < 2; row++)
                for (float s = 6.6f + row * 0.31f; s < (row == 0 ? 16.5f : 13f); s += 0.62f)
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float f = row == 0 ? 0.3f : 0.56f, r = Lerp(0.17f, 0.09f, S(6f, 16f, s)) * (row == 0 ? 1f : 0.8f);
                        Bump(L, side * f * HullHalf(s) + (float)(rnd.NextDouble() - 0.5) * 0.08f, s + (float)(rnd.NextDouble() - 0.5) * 0.1f, r, 0.26f * r, V3.Mix(flank, scute, 0.6f), 0.7f);
                    }

            // old scars: faint scratches everywhere, a claw rake, a long slash, the ring of a bite
            for (int k = 0; k < (scarred ? 70 : 34); k++)
            {
                float s = 4.5f + (float)rnd.NextDouble() * 14f, f = (float)(rnd.NextDouble() * 1.7 - 0.85);
                float x = f * HullHalf(s), ang = (float)(rnd.NextDouble() - 0.5) * 1.5f, len = 0.5f + (float)rnd.NextDouble() * 1.5f, bow = (float)(rnd.NextDouble() - 0.5) * 0.4f;
                float dx = Sin(ang) * len, ds = Cos(ang) * len;
                Scratch(L, new[] { x, s, x + dx * 0.5f + ds * bow * 0.3f, s + ds * 0.5f - dx * bow * 0.3f, x + dx, s + ds }, 0.03f + (float)rnd.NextDouble() * 0.025f, 0.35f + (float)rnd.NextDouble() * 0.3f);
            }
            for (int k = 0; k < 3; k++) Scratch(L, new[] { 1.25f + k * 0.25f, 9.3f + k * 0.12f, 1.95f + k * 0.25f, 10.3f + k * 0.1f, 2.2f + k * 0.2f, 11.7f }, 0.055f, 0.8f);
            Scratch(L, new[] { -1.9f, 12f, -0.6f, 13.2f, 0.75f, 14.9f }, 0.07f, 0.85f);
            for (int k = 0; k < 9; k++)
            {
                float a = -0.9f + k * 0.26f;
                float bx = -2.55f + Cos(a) * 0.95f, bs = 9.1f + Sin(a) * 0.95f;
                L.Disk(bx, bs, 0.075f, delegate(int i, float dn, float t) { L.Mix(i, new V3(0.62f, 0.60f, 0.58f), (1f - dn) * 0.85f); L.Hh[i] -= 0.03f * (1f - dn); });
            }

            // barnacles
            float[] clusters = { 0.5f, 5.5f, -0.55f, 5.9f, 0.78f, 8.3f, -0.72f, 9.9f, 0.52f, 11.4f, -0.45f, 12.8f, 0.6f, 14.6f, -0.3f, 16.6f, 0.86f, 6.9f, -0.86f, 7.7f, 0.05f, 17.9f, 0.9f, 3.3f, -0.92f, 1.9f };
            for (int k = 0; k < clusters.Length; k += 2)
                Cluster(L, rnd, clusters[k] * HullHalf(clusters[k + 1]), clusters[k + 1], 0.28f + (float)rnd.NextDouble() * 0.25f, 7 + rnd.Next(9));
            for (int side = -1; side <= 1; side += 2) Cluster(L, rnd, side * 1.3f, 4.95f, 0.3f, 6);
            Cluster(L, rnd, 0.35f, -0.2f, 0.22f, 5);

            if (scarred) Wounds(L, rnd);
            return L;
        }

        // What the first fight left on it.
        static void Wounds(Layer L, Random rnd)
        {
            V3 raw = new V3(0.33f, 0.08f, 0.08f), black = new V3(0.05f, 0.02f, 0.02f);
            // the skull plate smashed in on the left: a hole to the flesh, cracks running out from it
            // (behind the jaw's hinge, over the blind eye, so it and its glow are there whether the mouth is open or shut)
            float cx = -0.8f, cs = 3.7f;
            L.Disk(cx, cs, 0.8f, delegate(int i, float dn, float t)
            {
                float edge = dn * 1.25f + 0.34f * (Fbm((i % L.W) * 0.05f, (i / L.W) * 0.05f) - 0.5f);     // < 1: the hole
                float k = S(1f, 0.9f, edge);
                float chip = Bell(edge - 1.07f, 0.07f);                                                  // the broken rim
                L.Mul(i, 1f + 0.18f * chip); L.Hh[i] += 0.04f * chip;
                V3 pit = V3.Mix(raw * (0.5f + 0.7f * Fbm((i % L.W) * 0.11f, (i / L.W) * 0.11f)), black, S(0.75f, 0.1f, edge));
                L.Mix(i, pit, k);
                L.Hh[i] -= 0.2f * k;
                L.Sp[i] = Lerp(L.Sp[i], 1f, k);
                L.Em[i] = Math.Max(L.Em[i], k * (0.2f + 0.6f * Bell(edge - 0.75f, 0.2f)));
            });
            for (int k = 0; k < 10; k++)
            {
                float a = k * 0.63f + (float)rnd.NextDouble() * 0.3f, len = 0.9f + (float)rnd.NextDouble() * 1.5f;
                var p = new List<float>();
                float x = cx + Sin(a) * 0.55f, s = cs + Cos(a) * 0.55f;
                for (int q = 0; q < 6; q++)
                {
                    p.Add(x); p.Add(s);
                    a += (float)(rnd.NextDouble() - 0.5) * 0.9f;
                    x += Sin(a) * len / 5f; s += Cos(a) * len / 5f;
                }
                L.Curve(p.ToArray(), delegate(float t) { return 0.05f * (1f - 0.8f * t); }, 3);
                L.End(delegate(int i, float dn, float t)
                {
                    float k2 = 1f - dn;
                    L.Mix(i, black, k2 * 0.9f); L.Hh[i] -= 0.07f * k2;
                    L.Em[i] = Math.Max(L.Em[i], k2 * (1f - t) * 0.8f * S(2.7f, 3.2f, L.rowS[i / L.W]));     // no glow over the open mouth
                });
            }
            // the left eye: scarred shut behind a slash
            Keloid(L, new[] { -2.75f, 2.5f, -2.05f, 3.5f, -1.25f, 4.95f }, 0.17f, 0f);
            // healed scars
            Keloid(L, new[] { 0.6f, 5.9f, 1.3f, 7.3f, 2.4f, 8.4f }, 0.15f, 0f);
            Keloid(L, new[] { -2.6f, 7.8f, -1.7f, 9.3f, -0.4f, 10.2f }, 0.18f, 0f);
            Keloid(L, new[] { 1.9f, 10.6f, 0.9f, 12f, -0.3f, 12.9f }, 0.14f, 0f);
            Keloid(L, new[] { -1.5f, 13.2f, -0.2f, 14.2f, 0.9f, 15.7f }, 0.13f, 0f);
            Keloid(L, new[] { 0.2f, 16.2f, -0.1f, 17.4f, -0.45f, 18.6f }, 0.1f, 0f);
            Keloid(L, new[] { 2.65f, 8.9f, 2.6f, 10.2f, 2.2f, 11.4f }, 0.12f, 0f);
            // and wounds that never closed
            Keloid(L, new[] { -0.9f, 6.6f, 0.2f, 6.85f, 1.25f, 7.55f }, 0.17f, 1f);
            Keloid(L, new[] { 1.35f, 13.4f, 0.8f, 13.75f, 0.2f, 14.35f }, 0.14f, 1f);
            Keloid(L, new[] { -2.1f, 11f, -1.75f, 11.7f, -1.2f, 12.35f }, 0.15f, 1f);
            Keloid(L, new[] { 0.9f, 0.3f, 0.5f, 1.1f, 0.75f, 1.9f }, 0.09f, 0f);

            // harpoons still in it, lying back along the body, their ropes trailing
            float[] hs = { 1.5f, 6.95f, 0.38f, -1.7f, 9.6f, -0.3f, 0.95f, 11.9f, 0.2f, -0.6f, 14.9f, -0.15f, 2.1f, 9.3f, 0.5f };
            V3 iron = new V3(0.21f, 0.19f, 0.18f), rust = new V3(0.44f, 0.24f, 0.12f), ropeC = new V3(0.58f, 0.52f, 0.38f);
            for (int k = 0; k < hs.Length; k += 3)
            {
                float x0 = hs[k], s0 = hs[k + 1], a = hs[k + 2], len = 1.5f + (float)rnd.NextDouble() * 0.7f;
                L.Disk(x0, s0, 0.27f, delegate(int i, float dn, float t)
                {
                    float ring = Bell(dn - 0.7f, 0.22f), k2 = S(1f, 0.6f, dn);
                    L.Mix(i, raw, k2 * 0.9f); L.Mix(i, black, S(0.45f, 0.1f, dn));
                    L.Hh[i] += 0.05f * ring - 0.06f * S(0.5f, 0f, dn);
                    L.Em[i] = Math.Max(L.Em[i], S(0.75f, 0.2f, dn) * 0.85f);
                });
                float x1 = x0 + Sin(a) * len, s1 = s0 + Cos(a) * len;
                L.Seg(x0, s0, 0.05f, x1, s1, 0.045f, 0f, 1f);
                L.End(delegate(int i, float dn, float t)
                {
                    float k2 = S(1f, 0.6f, dn);
                    L.Mix(i, V3.Mix(iron, rust, S(0.4f, 0.7f, Fbm(t * 9f + i * 0.0001f, dn * 2f))) * (1.15f - 0.4f * dn), k2);
                    L.Hh[i] = Lerp(L.Hh[i], L.Hh[i] + 0.13f * (1f - dn * dn), k2);
                    L.Sp[i] = 0.9f;
                    if (k2 > L.A[i]) L.A[i] = k2;
                });
                L.Disk(x1, s1, 0.09f, delegate(int i, float dn, float t) { float ring = Bell(dn - 0.65f, 0.25f); L.Mix(i, iron * 1.2f, ring); L.Hh[i] += 0.1f * ring; });
                var rope = new List<float>();
                float rx = x1, rs = s1, ra = a * 0.4f, rl = 2.6f + (float)rnd.NextDouble() * 2.2f, ph = (float)rnd.NextDouble() * 6f;
                for (int q = 0; q <= 9; q++)
                {
                    rope.Add(rx); rope.Add(rs);
                    ra = a * 0.3f + 0.55f * Sin(q * 0.9f + ph);
                    rx += Sin(ra) * rl / 9f; rs += Cos(ra) * rl / 9f;
                    float lim = HullHalf(rs) - 0.15f;
                    if (rx > lim) rx = lim; if (rx < -lim) rx = -lim;
                }
                L.Curve(rope.ToArray(), delegate(float t) { return 0.04f; }, 5);
                L.End(delegate(int i, float dn, float t)
                {
                    float k2 = S(1f, 0.5f, dn), twist = 0.5f + 0.5f * Sin(t * 150f);
                    L.Mix(i, ropeC * (0.75f + 0.35f * twist), k2);
                    L.Hh[i] += 0.05f * (1f - dn * dn) * k2;
                    L.Sp[i] = 0.2f;
                });
            }

            // bites out of its flanks
            float[] bites = { 9.9f, 1f, 0.85f, 13.3f, -1f, 0.7f, 16.3f, 1f, 0.5f, 7.4f, -1f, 0.6f, 15.1f, -1f, 0.42f };
            for (int k = 0; k < bites.Length; k += 3)
            {
                float s0 = bites[k], side = bites[k + 1], r = bites[k + 2];
                float bx = side * (HullHalf(s0) + r * 0.3f);
                L.Disk(bx, s0, r * 1.35f, delegate(int i, float dn, float t)
                {
                    float e = dn * 1.35f + 0.16f * (Fbm((i % L.W) * 0.09f, (i / L.W) * 0.045f) - 0.5f);
                    if (e < 1f) { L.A[i] *= S(0.9f, 1f, e); }
                    float rim = S(1.3f, 1f, e);
                    L.Mix(i, raw, rim * 0.85f); L.Hh[i] -= 0.06f * rim;
                    L.Em[i] = Math.Max(L.Em[i], rim * 0.45f * Math.Min(1f, L.A[i] * 2f));
                });
            }
        }

        // the mouth shut: fangs of the upper jaw jutting out over the lower lip
        static void ClosedTeeth(Layer L)
        {
            int n = 0;
            for (float s = -1.02f; s < 2.72f; s += 0.33f, n++)
            {
                float lipX = HullHalf(s) - 0.31f;
                if (lipX < 0.22f) continue;
                float len = (0.27f + 0.24f * S(2.5f, -0.3f, s)) * (n % 2 == 0 ? 1f : 0.72f);
                for (int side = -1; side <= 1; side += 2) Tooth(L, side * (lipX - 0.03f), s, side * 1f, 0.38f, len, 0.085f);
            }
        }

        // the mouth wide open, seen down into: lips, gums, two rows of teeth pointing in, a ridged palate, the tongue,
        // and the throat falling away into black
        static float MawHalf(float s) { return (HullHalf(s) - 0.1f) * (s < 0.9f ? 1f : (float)Math.Sqrt(Math.Max(0f, 1f - Sq((s - 0.9f) / 2.05f)))); }

        static void OpenMaw(Layer L)
        {
            V3 flesh = new V3(0.33f, 0.065f, 0.085f), deep = new V3(0.02f, 0f, 0.006f), gum = new V3(0.50f, 0.14f, 0.16f), lipC = new V3(0.11f, 0.11f, 0.13f);
            for (int j = 0; j < L.H; j++)
            {
                float s = L.rowS[j];
                if (s > 3.05f) break;
                float hull = HullHalf(s), mh = MawHalf(s);
                if (mh < 0.04f) continue;
                float throat = S(0.1f, 2.75f, s);
                float lipOut = 0.2f * S(2.95f, 2.2f, s);        // the lips flare out past the hull (and cover the closed mouth's fangs)
                for (int px = 0; px < L.W; px++)
                {
                    float x = L.X(px, j), ax = Math.Abs(x), dm = ax / mh;
                    int i = j * L.W + px;
                    if (ax > mh && lipOut > 0.01f && ax < hull + lipOut)
                    {
                        float lk = S(hull + lipOut, hull + lipOut - 0.07f, ax) * S(mh - 0.02f, mh + 0.05f, ax) * S(hull - 0.42f, hull - 0.22f, ax);
                        L.Mix(i, lipC * (1.25f + 0.4f * Fbm(x * 6f, s * 6f)), lk);
                        L.Hh[i] = Lerp(L.Hh[i], 0.06f * (float)Math.Sqrt(Clamp01((hull + lipOut - ax) / 0.3f)), lk);
                        L.Em[i] *= 1f - lk;
                        if (lk > L.A[i]) L.A[i] = lk;
                    }
                    if (dm > 1.04f) continue;
                    float k = S(1.04f, 0.98f, dm);
                    V3 col = V3.Mix(flesh, deep, Clamp01(throat * 0.95f + (1f - dm) * 0.4f));
                    float ridge = Sin(s * 11f - ax * 1.6f);
                    col = col * (1f + 0.07f * ridge * (1f - throat) * S(0.8f, 0.45f, dm)) * (0.8f + 0.4f * Fbm(x * 4f, s * 4f));
                    float g = S(0.72f, 0.84f, dm);
                    col = V3.Mix(col, gum * (0.85f + 0.3f * Fbm(x * 7f, s * 7f)), g);
                    col = V3.Mix(col, lipC, S(0.93f, 1f, dm));
                    L.Mix(i, col, k);
                    L.Hh[i] = Lerp(L.Hh[i], -0.12f - 0.22f * throat * (1f - dm) + 0.011f * ridge * (1f - throat) * S(0.8f, 0.45f, dm) + 0.07f * g, k);
                    L.Sp[i] = Lerp(L.Sp[i], 0.55f, k);
                    L.Em[i] *= 1f - k;
                    if (k > L.A[i] && L.A[i] > 0.01f) L.A[i] = Math.Max(L.A[i], k * S(0f, 0.06f, hull - ax + 0.03f));
                }
            }
            // the tongue
            V3 tongue = new V3(0.55f, 0.19f, 0.22f);
            L.Curve(new[] { 0f, 0.15f, 0f, 0.9f, 0f, 1.7f, 0f, 2.4f }, delegate(float t) { return 0.2f + 0.42f * (float)Math.Sin(Math.PI * Math.Pow(t, 0.8)) + 0.2f * t; }, 8);
            L.End(delegate(int i, float dn, float t)
            {
                float k = S(1f, 0.7f, dn) * (1f - 0.55f * S(0.55f, 1f, t));
                float x = L.X(i % L.W, i / L.W);
                L.Mix(i, tongue * (0.78f + 0.4f * Fbm((i % L.W) * 0.2f, (i / L.W) * 0.1f)) * (1f - 0.35f * Bell(x, 0.035f)), k);
                L.Hh[i] += 0.14f * (1f - dn * dn) * k - 0.03f * Bell(x, 0.04f) * k;
            });
            // the throat
            L.Disk(0f, 2.52f, 0.5f, delegate(int i, float dn, float t) { L.Mix(i, new V3(0.01f, 0f, 0f), S(1f, 0.35f, dn)); L.Hh[i] -= 0.2f * (1f - dn); L.Mul(i, 1f - 0.3f * S(0.6f, 1f, Sin(dn * 16f)) * S(1f, 0.5f, dn)); });
            // teeth: an outer row of fangs on the gums, a smaller row inside it
            for (int row = 0; row < 2; row++)
            {
                float inset = row == 0 ? 0.83f : 0.6f, step = row == 0 ? 0.3f : 0.42f;
                for (float s = -1.15f + row * 0.2f; s < 2.45f; s += step)
                {
                    float mh = MawHalf(s);
                    if (mh < 0.25f) continue;
                    float len = (row == 0 ? 0.3f : 0.2f) + (row == 0 ? 0.36f : 0.2f) * S(2.4f, -0.5f, s);
                    len = Math.Min(len, mh * inset * 0.8f);
                    for (int side = -1; side <= 1; side += 2) Tooth(L, side * mh * inset, s, -side * 1f, 0.3f, len, row == 0 ? 0.095f : 0.07f);
                }
            }
            // the front fangs, pointing back down the mouth
            for (int k = -1; k <= 1; k += 2) Tooth(L, k * 0.16f, -1.08f, k * 0.1f, 1f, 0.42f, 0.075f);
        }

        // ------------------------------------------------------------------ fins
        static float FinHalf(float t) { return 1.22f * (float)(Math.Pow(t + 0.08, 0.35) * Math.Pow(Math.Max(0.0, 1.0 - t), 0.6)) / 0.575f; }
        static float FinMid(float t) { return -0.55f + 1.3f * (float)Math.Pow(t, 1.6); }
        const float FinEnd = 0.93f;        // the flesh ends here; the claw takes the rest

        // Leading edge at low u; the drawer mirrors it for the other side.
        static Layer PaintFin(bool scarred)
        {
            const int W = 256, H = 512;
            var L = new Layer(W, H, 0f, FinLen, delegate(float s) { return FinWid * 0.5f; });
            V3 dark = scarred ? new V3(0.16f, 0.16f, 0.17f) : new V3(0.09f, 0.11f, 0.14f), mid = scarred ? new V3(0.30f, 0.30f, 0.31f) : new V3(0.21f, 0.25f, 0.29f);
            V3 pale = scarred ? new V3(0.52f, 0.50f, 0.47f) : new V3(0.46f, 0.49f, 0.50f), raw = new V3(0.33f, 0.08f, 0.08f);
            float[] tears = { 0.36f, 0.6f, 0.56f, 0.75f, 0.76f, 0.5f };      // where (0..1 along), how deep (of the half width)
            for (int j = 0; j < H; j++)
            {
                float l = L.rowS[j], t = l / (FinLen * FinEnd);
                if (t > 1f) { for (int px = 0; px < W; px++) L.Set(j * W + px, mid); continue; }
                float c = FinMid(t), hw = FinHalf(t);
                float hwL = hw * (1f + 0.07f * Sin(t * 40f)), hwT = hw * (1f - 0.1f * Math.Abs(Sin(t * 13f)));
                for (int px = 0; px < W; px++)
                {
                    int i = j * W + px;
                    float rel = L.X(px, j) - c;
                    float d = rel < 0f ? hwL + rel : hwT - rel;
                    L.Set(i, mid);
                    if (d < -0.03f) continue;
                    float a = S(0f, 0.06f, d);
                    float across = rel < 0f ? -rel / Math.Max(0.01f, hwL) : rel / Math.Max(0.01f, hwT);      // 0 mid .. 1 edge
                    V3 col = V3.Mix(dark, mid, S(0.1f, 0.9f, across) * (rel > 0f ? 0.7f : 0.4f));
                    col = V3.Mix(col, pale, rel < 0f ? S(0.55f, 0.95f, across) * 0.75f : 0f);            // the pale leading edge
                    col = V3.Mix(col, pale, S(0.6f, 0.76f, Fbm(rel * 1.4f + 5f, l * 0.6f)) * 0.3f);
                    col = col * (0.84f + 0.32f * Fbm(rel * 5f, l * 5f));
                    float h = 0.12f * (float)Math.Sqrt(Math.Max(0f, 1f - across * across)) + (rel < 0f ? 0.05f * S(0.5f, 1f, across) * S(1f, 0.9f, across) : 0f);
                    // the skin between the finger bones: fine lines running out to the trailing edge
                    if (rel > 0f) { float line = Sin(rel * 24f + l * 3f); h += 0.012f * line; col = col * (1f + 0.07f * line); }
                    float f1, f2;
                    Cell(rel * 5.2f, l * 3.4f, out f1, out f2);
                    float crack = S(0.1f, 0f, f2 - f1);
                    h -= 0.009f * crack; col = col * (1f - 0.12f * crack);
                    if (scarred && rel > 0f)
                    {
                        // torn: deep notches in from the trailing edge, ragged
                        for (int k = 0; k < tears.Length; k += 2)
                        {
                            float wdt = 0.07f, into = tears[k + 1] * hwT * Math.Max(0f, 1f - Math.Abs(t - tears[k]) / wdt);
                            float e = (hwT - rel) - into + 0.08f * (Fbm(px * 0.12f, j * 0.07f) - 0.5f);
                            a *= S(0f, 0.05f, e);
                            float rim = Bell(e - 0.06f, 0.05f) * (into > 0.02f ? 1f : 0f);
                            col = V3.Mix(col, raw, rim * 0.7f);
                        }
                    }
                    L.Set(i, col); L.Hh[i] = h; L.Sp[i] = 0.6f; L.A[i] = a;
                }
            }
            // finger bones under the skin, with knuckles
            float[] endT = { 1f, 0.86f, 0.7f, 0.5f }, endOut = { 0.05f, 0.5f, 0.72f, 0.8f };
            for (int m = 0; m < 4; m++)
            {
                float te = endT[m] * FinEnd, ex = FinMid(endT[m]) + FinHalf(endT[m]) * endOut[m] * 0.92f, es = te * FinLen;
                float bx = FinMid(0.02f) - 0.25f + m * 0.2f;
                float mx = Lerp(bx, ex, 0.5f) - 0.25f * (1f - endT[m] * 0.6f), ms = es * 0.52f;
                float[] p = { bx, 0.2f, mx, ms, ex, es - 0.15f };
                L.Curve(p, delegate(float t) { return 0.12f - 0.06f * t; }, 10);
                L.End(delegate(int i, float dn, float t)
                {
                    float k = (1f - dn * dn);
                    float knuckle = Bell(t - 0.33f, 0.035f) + Bell(t - 0.6f, 0.03f) + Bell(t - 0.83f, 0.03f);
                    L.Hh[i] += (0.055f + 0.05f * knuckle) * k;
                    L.Mul(i, 1f + 0.16f * k + 0.12f * knuckle * k);
                });
            }
            // knobs along the leading edge
            var rnd = new Random(scarred ? 5 : 3);
            for (float t = 0.08f; t < 0.9f; t += (float)Math.PI * 2f / 40f / 1f * 1f)
            {
                float tt = t / 1f;
                float x = FinMid(tt) - FinHalf(tt) * 1.02f, s = tt * FinLen * FinEnd;
                Bump(L, x + 0.07f, s, 0.11f, 0.05f, pale, 0.5f);
                if (rnd.NextDouble() < 0.4) Barnacle(L, x + 0.1f + (float)rnd.NextDouble() * 0.15f, s + (float)(rnd.NextDouble() - 0.5) * 0.3f, 0.05f + (float)rnd.NextDouble() * 0.04f);
            }
            for (int k = 0; k < 8; k++)
            {
                float t = 0.15f + (float)rnd.NextDouble() * 0.7f, x = FinMid(t) + (float)(rnd.NextDouble() - 0.3) * FinHalf(t) * 0.8f, s = t * FinLen * FinEnd, len = 0.4f + (float)rnd.NextDouble() * 0.9f, a = (float)(rnd.NextDouble() - 0.5) * 1.6f;
                Scratch(L, new[] { x, s, x + Sin(a) * len * 0.5f, s + Cos(a) * len * 0.5f, x + Sin(a) * len, s + Cos(a) * len }, 0.035f, 0.5f);
            }
            if (scarred)
            {
                float[] holes = { 0.3f, 0.3f, 0.2f, 0.52f, 0.25f, 0.15f, 0.68f, 0.3f, 0.12f };
                for (int k = 0; k < holes.Length; k += 3)
                {
                    float t = holes[k], x = FinMid(t) + FinHalf(t) * holes[k + 1], s = t * FinLen * FinEnd, r = holes[k + 2];
                    L.Disk(x, s, r * 1.4f, delegate(int i, float dn, float tt)
                    {
                        float e = dn * 1.4f + 0.2f * (Fbm((i % L.W) * 0.13f, (i / L.W) * 0.08f) - 0.5f);
                        if (e < 1f) L.A[i] *= S(0.85f, 1f, e);
                        L.Mix(i, raw, S(1.4f, 1f, e) * 0.7f);
                    });
                }
                Keloid(L, new[] { FinMid(0.2f) - 0.6f, 1.2f, FinMid(0.3f), 2.3f, FinMid(0.42f) + 0.5f, 3.1f }, 0.11f, 0f);
            }
            // the claw at the tip
            {
                float x0 = FinMid(0.985f), s0 = FinLen * FinEnd * 0.985f;
                V3 ivory = new V3(0.84f, 0.80f, 0.66f), root = new V3(0.38f, 0.33f, 0.27f);
                L.Curve(new[] { x0 - 0.04f, s0 - 0.25f, x0 + 0.08f, s0 + 0.12f, x0 + 0.34f, FinLen - 0.08f }, delegate(float t) { return 0.13f * (1f - t) + 0.012f; }, 8);
                L.End(delegate(int i, float dn, float t)
                {
                    float k = S(1f, 0.75f, dn);
                    L.Mix(i, V3.Mix(root, ivory, S(0f, 0.35f, t)) * (1f - 0.25f * dn), k);
                    L.Hh[i] = Lerp(L.Hh[i], 0.16f * (1f - dn * dn) + 0.04f, k);
                    L.Sp[i] = 1f;
                    if (k > L.A[i]) L.A[i] = k;
                });
            }
            return L;
        }

        // ------------------------------------------------------------------ fluke
        const float FlukeHalf = 5.3f;
        static float FlukeLead(float u) { return 0.2f + 2.9f * (float)Math.Pow(u, 1.7); }
        static float FlukeChord(float u) { return 2.3f * (float)Math.Pow(Math.Max(0.0, 1.0 - Math.Pow(u, 2.5)), 0.7); }

        static Layer PaintFluke(bool scarred)
        {
            const int W = 512, H = 256;
            var L = new Layer(W, H, 0f, FlukeDepth, delegate(float s) { return FlukeSpan * 0.5f; });
            V3 dark = scarred ? new V3(0.15f, 0.15f, 0.16f) : new V3(0.085f, 0.10f, 0.13f), mid = scarred ? new V3(0.29f, 0.29f, 0.30f) : new V3(0.20f, 0.24f, 0.28f);
            V3 pale = scarred ? new V3(0.52f, 0.50f, 0.47f) : new V3(0.44f, 0.47f, 0.48f), raw = new V3(0.33f, 0.08f, 0.08f);
            for (int j = 0; j < H; j++)
            {
                float l = L.rowS[j];
                for (int px = 0; px < W; px++)
                {
                    int i = j * W + px;
                    float x = L.X(px, j), ax = Math.Abs(x), u = ax / FlukeHalf;
                    L.Set(i, mid);
                    float lead = FlukeLead(u), chord = FlukeChord(u);
                    float trail = lead + chord - 0.95f * Bell(x, 0.42f) + 0.07f * Sin(u * 44f) * u + 0.1f * (Fbm(x * 2.2f + 9f, 1.5f) - 0.5f);
                    float tat = scarred ? 0.5f * S(0.35f, 0.75f, Fbm(x * 1.7f + 30f, 3.3f)) + 0.2f * (Fbm(x * 6f, 7f) - 0.5f) : 0f;
                    trail -= tat * chord * 0.6f;
                    float d = u < 1f ? Math.Min(l - lead, trail - l) : -1f;
                    d = Math.Min(d, (FlukeHalf - ax) * 0.8f);
                    float stalk = Math.Min(0.62f + 0.55f * l - ax, 0.95f - l);           // where it joins the tail
                    float dd = Math.Max(d, stalk);
                    if (dd < -0.03f) continue;
                    float a = S(0f, 0.06f, dd);
                    float f = chord > 0.05f ? Clamp01((l - lead) / Math.Max(0.05f, trail - lead)) : 0f;     // 0 leading edge .. 1 trailing
                    V3 col = V3.Mix(dark, mid, S(0.2f, 1f, f) * 0.75f + u * 0.2f);
                    col = V3.Mix(col, pale, S(0.6f, 0.78f, Fbm(x * 0.9f + 3f, l * 1.1f)) * 0.3f + S(0.8f, 1f, f) * 0.25f);
                    col = col * (0.84f + 0.32f * Fbm(x * 4f, l * 5f));
                    // ribs fanning from the tail stock to the trailing edge
                    float fan = (float)Math.Atan2(x, l + 0.9f);
                    float rib = Sin(fan * 46f);
                    float h = 0.16f * (1f - f) * (1f - 0.5f * u) + 0.014f * rib * S(0.1f, 0.5f, f) + 0.1f * Bell(x, 0.5f) * S(2.2f, 0.3f, l);
                    col = col * (1f + 0.08f * rib * S(0.1f, 0.5f, f));
                    float f1, f2;
                    Cell(x * 4.6f, l * 4.6f, out f1, out f2);
                    float crack = S(0.1f, 0f, f2 - f1);
                    h -= 0.009f * crack; col = col * (1f - 0.12f * crack);
                    if (scarred) col = V3.Mix(col, raw, Bell(trail - l - 0.05f, 0.05f) * S(0.1f, 0.3f, tat) * 0.7f);
                    L.Set(i, col); L.Hh[i] = h; L.Sp[i] = 0.6f; L.A[i] = a;
                }
            }
            var rnd = new Random(scarred ? 9 : 8);
            for (int side = -1; side <= 1; side += 2)
            {
                Cluster(L, rnd, side * 4.3f, FlukeLead(0.81f) + 0.45f, 0.4f, 9);
                Cluster(L, rnd, side * 2.1f, FlukeLead(0.4f) + 0.35f, 0.3f, 5);
            }
            for (int k = 0; k < 14; k++)
            {
                float x = (float)(rnd.NextDouble() * 2 - 1) * 4.6f, u = Math.Abs(x) / FlukeHalf, l = FlukeLead(u) + 0.2f + (float)rnd.NextDouble() * FlukeChord(u) * 0.6f, len = 0.5f + (float)rnd.NextDouble() * 1.1f, a = (float)(rnd.NextDouble() - 0.5) * 2.4f;
                Scratch(L, new[] { x, l, x + Sin(a) * len * 0.5f, l + Cos(a) * len * 0.3f, x + Sin(a) * len, l + Cos(a) * len * 0.6f }, 0.04f, 0.5f);
            }
            if (scarred)
            {
                // a great bite out of one lobe
                L.Disk(3.4f, FlukeLead(0.64f) + FlukeChord(0.64f) + 0.15f, 1.25f, delegate(int i, float dn, float t)
                {
                    float e = dn * 1.3f + 0.18f * (Fbm((i % L.W) * 0.08f, (i / L.W) * 0.1f) - 0.5f);
                    if (e < 1f) L.A[i] *= S(0.9f, 1f, e);
                    L.Mix(i, raw, S(1.3f, 1f, e) * 0.8f);
                });
                Keloid(L, new[] { -3.6f, FlukeLead(0.68f) + 0.3f, -2.6f, FlukeLead(0.5f) + 1.1f, -1.3f, FlukeLead(0.25f) + 1.3f }, 0.13f, 0f);
            }
            return L;
        }

        // ------------------------------------------------------------------ what the drawer asks for
        public static LeviathanSkin Skin(bool scarred)
        {
            var skin = new LeviathanSkin();
            Layer body = PaintBody(scarred);
            Layer open = body.Clone();
            ClosedTeeth(body);
            skin.body = body.Done(true, 0, -1, null);
            if (scarred) skin.glow = body.Glow(true);
            OpenMaw(open);
            // only the head differs: light those rows again over a copy of the closed body
            var o = new FeederTex { W = skin.body.W, H = skin.body.H, Px = (byte[])skin.body.Px.Clone() };
            int headRows = (int)((3.6f - Snout) / Total * open.H);
            skin.open = open.Done(true, 0, headRows, o);
            Layer fin = PaintFin(scarred);
            skin.fin = fin.Done(false, 0, -1, null);
            skin.finL = Mirror(skin.fin);
            skin.fluke = PaintFluke(scarred).Done(false, 0, -1, null);
            return skin;
        }

        public static FeederTex Mirror(FeederTex t)
        {
            var o = new FeederTex { W = t.W, H = t.H, Px = new byte[t.Px.Length] };
            for (int y = 0; y < t.H; y++)
                for (int x = 0; x < t.W; x++)
                    Buffer.BlockCopy(t.Px, (y * t.W + x) * 4, o.Px, (y * t.W + (t.W - 1 - x)) * 4, 4);
            return o;
        }

        // The shape of a texture as it looks under the water: its outline, soft and near black.
        public static FeederTex Shadow(FeederTex src, int down)
        {
            int w = src.W / down, h = src.H / down;
            float[] a = new float[w * h], b = new float[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int sum = 0;
                    for (int dy = 0; dy < down; dy++) for (int dx = 0; dx < down; dx++) sum += src.Px[((y * down + dy) * src.W + x * down + dx) * 4 + 3];
                    a[y * w + x] = sum / (255f * down * down);
                }
            for (int pass = 0; pass < 2; pass++)
            {
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        float sum = 0f; int c = 0;
                        for (int d = -2; d <= 2; d++) { int xx = x + d; if (xx < 0 || xx >= w) continue; sum += a[y * w + xx]; c++; }
                        b[y * w + x] = sum / c;
                    }
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        float sum = 0f; int c = 0;
                        for (int d = -2; d <= 2; d++) { int yy = y + d; if (yy < 0 || yy >= h) continue; sum += b[yy * w + x]; c++; }
                        a[y * w + x] = sum / c;
                    }
            }
            var o = new FeederTex { W = w, H = h, Px = new byte[w * h * 4] };
            for (int i = 0; i < w * h; i++)
            {
                float f = 0.8f + 0.4f * Fbm((i % w) * 0.06f, (i / w) * 0.06f);
                o.Px[i * 4] = (byte)(0.02f * f * 255f); o.Px[i * 4 + 1] = (byte)(0.045f * f * 255f); o.Px[i * 4 + 2] = (byte)(0.065f * f * 255f);
                o.Px[i * 4 + 3] = (byte)(Clamp01(S(0.05f, 0.8f, a[i])) * 0.88f * 255f);
            }
            return o;
        }

        // Foam along the hull where it breaks the water (the body's own texture space, drawn under it). Two of these
        // with different seeds are faded one into the other, so it seethes.
        public static FeederTex Foam(int seed)
        {
            const int W = 384, H = 1024;
            var o = new FeederTex { W = W, H = H, Px = new byte[W * H * 4] };
            for (int j = 0; j < H; j++)
            {
                float s = Snout + (j + 0.5f) / H * Total, half = MeshWidthAt(s) * 0.5f, hull = HullHalf(s);
                for (int px = 0; px < W; px++)
                {
                    float x = ((px + 0.5f) / W - 0.5f) * 2f * half, d = Math.Abs(x) - hull;      // outside the hull: positive
                    float band = S(-0.16f, 0.02f, d) * S(0.46f, 0.1f, d);
                    float lace = Fbm(x * 3.3f + seed * 17f, s * 3.3f + seed * 5f), fine = Fbm(x * 9f + seed * 3f, s * 9f);
                    float a = band * (S(0.4f, 0.6f, lace) * 0.75f + S(0.5f, 0.7f, fine) * 0.35f) + Bell(d - 0.02f, 0.045f) * 0.45f;
                    a *= S(Snout - 0.05f, Snout + 0.5f, s);
                    int q = ((H - 1 - j) * W + px) * 4;
                    o.Px[q] = 232; o.Px[q + 1] = 242; o.Px[q + 2] = 246; o.Px[q + 3] = (byte)(Clamp01(a) * 235f);
                }
            }
            return o;
        }
    }
}
