// Open Seas art toolkit: per-pixel engine. NOT part of the mod DLL (build.sh only compiles Source\*.cs, not subfolders).
// Compiled in memory by Toolkit.ps1 through Add-Type, so it must stay C# 5 (no $"", ?., =>-members, out var, nameof).
//
// Model: shapes are rasterised by GDI+ into a COVERAGE MASK only (white on black), never into colour. All colour work
// (shading, outline, compositing, downsampling) happens here on premultiplied float RGBA, which is why there are no
// GDI+ colour fringes. Work resolution = final size * SS; Save() box-filters down and bleeds edge colour into the
// transparent pixels so bilinear filtering / mipmaps in game do not pull in black.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace OsArt
{
    public static class U
    {
        public static float Clamp01(float v) { return v < 0f ? 0f : (v > 1f ? 1f : v); }
        public static float Lerp(float a, float b, float t) { return a + (b - a) * t; }
        public static float Smooth(float a, float b, float x) { float t = Clamp01((x - a) / (b - a)); return t * t * (3f - 2f * t); }

        public static float[] Rgb(string hex)
        {
            string h = hex.Trim().TrimStart('#');
            if (h.Length == 3) h = "" + h[0] + h[0] + h[1] + h[1] + h[2] + h[2];
            int v = Convert.ToInt32(h.Substring(0, 6), 16);
            return new float[] { ((v >> 16) & 255) / 255f, ((v >> 8) & 255) / 255f, (v & 255) / 255f };
        }
        public static string Hex(float r, float g, float b)
        {
            int R = (int)Math.Round(Clamp01(r) * 255f), G = (int)Math.Round(Clamp01(g) * 255f), B = (int)Math.Round(Clamp01(b) * 255f);
            return "#" + R.ToString("x2") + G.ToString("x2") + B.ToString("x2");
        }
        public static string Mix(string a, string b, float t)
        {
            float[] x = Rgb(a), y = Rgb(b);
            return Hex(Lerp(x[0], y[0], t), Lerp(x[1], y[1], t), Lerp(x[2], y[2], t));
        }
        // mul < 1 darkens (multiplies); mul > 1 lightens toward white by (mul - 1).
        public static string Tone(string a, float mul)
        {
            float[] x = Rgb(a);
            if (mul <= 1f) return Hex(x[0] * mul, x[1] * mul, x[2] * mul);
            float t = mul - 1f;
            return Hex(Lerp(x[0], 1f, t), Lerp(x[1], 1f, t), Lerp(x[2], 1f, t));
        }
        public static string Shift(string a, float hueDeg, float satMul, float valMul)
        {
            float[] x = Rgb(a); float h, s, v;
            ToHsv(x[0], x[1], x[2], out h, out s, out v);
            h = (h + hueDeg / 360f) % 1f; if (h < 0f) h += 1f;
            s = Clamp01(s * satMul); v = Clamp01(v * valMul);
            float r, g, b; FromHsv(h, s, v, out r, out g, out b);
            return Hex(r, g, b);
        }
        public static void ToHsv(float r, float g, float b, out float h, out float s, out float v)
        {
            float mx = Math.Max(r, Math.Max(g, b)), mn = Math.Min(r, Math.Min(g, b)), d = mx - mn;
            v = mx; s = mx <= 0f ? 0f : d / mx; h = 0f;
            if (d > 1e-6f)
            {
                if (mx == r) h = ((g - b) / d) % 6f; else if (mx == g) h = (b - r) / d + 2f; else h = (r - g) / d + 4f;
                h /= 6f; if (h < 0f) h += 1f;
            }
        }
        public static void FromHsv(float h, float s, float v, out float r, out float g, out float b)
        {
            float hh = (h - (float)Math.Floor(h)) * 6f; int i = (int)hh; float f = hh - i;
            float p = v * (1f - s), q = v * (1f - s * f), t = v * (1f - s * (1f - f));
            switch (i % 6)
            {
                case 0: r = v; g = t; b = p; break;
                case 1: r = q; g = v; b = p; break;
                case 2: r = p; g = v; b = t; break;
                case 3: r = p; g = q; b = v; break;
                case 4: r = t; g = p; b = v; break;
                default: r = v; g = p; b = q; break;
            }
        }
        public static float Hash01(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393) + (uint)(y * 668265263) + (uint)(seed * 362437);
                h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777215f;
            }
        }
        public static float VNoise(float x, float y, int seed)
        {
            int xi = (int)Math.Floor(x), yi = (int)Math.Floor(y);
            float fx = x - xi, fy = y - yi;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            float a = Hash01(xi, yi, seed), b = Hash01(xi + 1, yi, seed), c = Hash01(xi, yi + 1, seed), d = Hash01(xi + 1, yi + 1, seed);
            return Lerp(Lerp(a, b, fx), Lerp(c, d, fx), fy);
        }
        // roughly -1..1
        public static float Fbm(float x, float y, int seed, int oct)
        {
            float s = 0f, amp = 1f, tot = 0f;
            for (int o = 0; o < oct; o++) { s += (VNoise(x, y, seed + o * 17) * 2f - 1f) * amp; tot += amp; amp *= 0.5f; x *= 2.03f; y *= 2.03f; }
            return s / tot * 1.6f;
        }
    }

    // A sub-rectangle float buffer (used for blurred height fields so we never blur the whole canvas).
    public sealed class Buf
    {
        public int X0, Y0, W, H; public float[] V;
        public float Get(int x, int y) { x -= X0; y -= Y0; if (x < 0 || y < 0 || x >= W || y >= H) return 0f; return V[y * W + x]; }

        public static Buf Extract(Mask m, int pad)
        {
            Buf b = new Buf();
            b.X0 = Math.Max(0, m.X0 - pad); b.Y0 = Math.Max(0, m.Y0 - pad);
            int x1 = Math.Min(m.W, m.X1 + pad), y1 = Math.Min(m.H, m.Y1 + pad);
            b.W = Math.Max(1, x1 - b.X0); b.H = Math.Max(1, y1 - b.Y0); b.V = new float[b.W * b.H];
            for (int y = 0; y < b.H; y++) Array.Copy(m.A, (y + b.Y0) * m.W + b.X0, b.V, y * b.W, b.W);
            return b;
        }
        static void BoxH(float[] s, float[] d, int w, int h, int b)
        {
            float inv = 1f / (2 * b + 1);
            for (int y = 0; y < h; y++)
            {
                int row = y * w; float acc = 0f;
                for (int x = 0; x <= b && x < w; x++) acc += s[row + x];
                for (int x = 0; x < w; x++)
                {
                    d[row + x] = acc * inv;
                    int xa = x + b + 1, xr = x - b;
                    if (xa < w) acc += s[row + xa];
                    if (xr >= 0) acc -= s[row + xr];
                }
            }
        }
        static void BoxV(float[] s, float[] d, int w, int h, int b)
        {
            float inv = 1f / (2 * b + 1);
            for (int x = 0; x < w; x++)
            {
                float acc = 0f;
                for (int y = 0; y <= b && y < h; y++) acc += s[y * w + x];
                for (int y = 0; y < h; y++)
                {
                    d[y * w + x] = acc * inv;
                    int ya = y + b + 1, yr = y - b;
                    if (ya < h) acc += s[ya * w + x];
                    if (yr >= 0) acc -= s[yr * w + x];
                }
            }
        }
        // Gaussian-ish blur (3 box passes), sigma in work pixels.
        public static Buf Blur(Mask m, float sigma)
        {
            int b = (int)Math.Round((Math.Sqrt(4.0 * sigma * sigma + 1.0) - 1.0) / 2.0); if (b < 1) b = 1;
            Buf s = Extract(m, 3 * b + 2);
            float[] t = new float[s.V.Length];
            for (int k = 0; k < 3; k++) { BoxH(s.V, t, s.W, s.H, b); BoxV(t, s.V, s.W, s.H, b); }
            return s;
        }
    }

    public sealed class Mask
    {
        public int W, H; public float[] A; public int X0, Y0, X1, Y1;
        public Mask(int w, int h) { W = w; H = h; A = new float[w * h]; X0 = w; Y0 = h; X1 = 0; Y1 = 0; }
        public bool Empty { get { return X1 <= X0 || Y1 <= Y0; } }
        public void Recalc()
        {
            int x0 = W, y0 = H, x1 = 0, y1 = 0;
            for (int y = 0; y < H; y++)
            {
                int row = y * W;
                for (int x = 0; x < W; x++) if (A[row + x] > 0f) { if (x < x0) x0 = x; if (x >= x1) x1 = x + 1; if (y < y0) y0 = y; if (y >= y1) y1 = y + 1; }
            }
            X0 = x0; Y0 = y0; X1 = x1; Y1 = y1;
        }
        public Mask Clone() { Mask m = new Mask(W, H); Array.Copy(A, m.A, A.Length); m.X0 = X0; m.Y0 = Y0; m.X1 = X1; m.Y1 = Y1; return m; }
        void FromBuf(Buf b) { for (int y = 0; y < b.H; y++) Array.Copy(b.V, y * b.W, A, (y + b.Y0) * W + b.X0, b.W); Recalc(); }

        public Mask Blur(float sigma)
        {
            if (Empty || sigma < 0.3f) return Clone();
            Mask m = new Mask(W, H); m.FromBuf(Buf.Blur(this, sigma)); return m;
        }

        const float INF = 1e20f;
        static void Edt1D(float[] f, int n, float[] d, int[] v, float[] z)
        {
            int k = 0; v[0] = 0; z[0] = -INF; z[1] = INF;
            for (int q = 1; q < n; q++)
            {
                float s;
                while (true)
                {
                    int p = v[k];
                    s = ((f[q] + (float)q * q) - (f[p] + (float)p * p)) / (2f * q - 2f * p);
                    if (s <= z[k] && k > 0) k--; else break;
                }
                k++; v[k] = q; z[k] = s; z[k + 1] = INF;
            }
            k = 0;
            for (int q = 0; q < n; q++) { while (z[k + 1] < q) k++; int p = v[k]; d[q] = (float)(q - p) * (q - p) + f[p]; }
        }
        // Euclidean distance (work px) from every cell of the buffer to the nearest seed cell.
        static void Dist(float[] f, int w, int h)
        {
            int n = Math.Max(w, h);
            float[] col = new float[n], dd = new float[n], z = new float[n + 1]; int[] v = new int[n];
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++) col[y] = f[y * w + x];
                Edt1D(col, h, dd, v, z);
                for (int y = 0; y < h; y++) f[y * w + x] = dd[y];
            }
            for (int y = 0; y < h; y++)
            {
                Array.Copy(f, y * w, col, 0, w);
                Edt1D(col, w, dd, v, z);
                for (int x = 0; x < w; x++) f[y * w + x] = (float)Math.Sqrt(dd[x]);
            }
        }
        // r > 0 dilates, r < 0 erodes; r in work pixels. Anti-aliased to about half a work pixel.
        public Mask Grow(float r)
        {
            if (Empty || Math.Abs(r) < 0.01f) return Clone();
            int pad = (int)Math.Ceiling(Math.Abs(r)) + 2;
            Buf b = Buf.Extract(this, pad);
            float[] f = new float[b.V.Length];
            bool dil = r > 0f; float ar = Math.Abs(r);
            for (int i = 0; i < f.Length; i++) { bool inside = b.V[i] >= 0.5f; f[i] = (inside == dil) ? 0f : INF; }
            Dist(f, b.W, b.H);
            for (int i = 0; i < f.Length; i++)
            {
                if (dil) { float o = U.Clamp01(ar + 1f - f[i]); if (o > b.V[i]) b.V[i] = o; }
                else { float o = U.Clamp01(f[i] - ar); if (o < b.V[i]) b.V[i] = o; }
            }
            Mask m = new Mask(W, H); m.FromBuf(b); return m;
        }
        public Mask Union(Mask o) { Mask m = Clone(); for (int i = 0; i < A.Length; i++) if (o.A[i] > m.A[i]) m.A[i] = o.A[i]; m.Recalc(); return m; }
        public Mask Intersect(Mask o) { Mask m = new Mask(W, H); for (int i = 0; i < A.Length; i++) m.A[i] = A[i] * o.A[i]; m.Recalc(); return m; }
        public Mask Subtract(Mask o) { Mask m = new Mask(W, H); for (int i = 0; i < A.Length; i++) m.A[i] = A[i] * (1f - o.A[i]); m.Recalc(); return m; }
        public Mask Scaled(float k) { Mask m = new Mask(W, H); for (int i = 0; i < A.Length; i++) m.A[i] = U.Clamp01(A[i] * k); m.Recalc(); return m; }
        // Eat irregular bites out of the edge (torn / rotten / eroded contour). scale = feature size in work px.
        public Mask Ragged(float amount, float scale, int seed)
        {
            if (Empty) return Clone();
            Buf h = Buf.Blur(this, Math.Max(1f, scale * 1.1f));
            Mask m = new Mask(W, H);
            for (int y = Y0; y < Y1; y++)
                for (int x = X0; x < X1; x++)
                {
                    int i = y * W + x; float a = A[i]; if (a <= 0f) continue;
                    float n = U.Fbm(x / scale, y / scale, seed, 2) * 0.5f + 0.5f;
                    float edge = h.Get(x, y);                       // ~0.5 at the edge, 1 deep inside
                    float keep = U.Smooth(0f, 0.10f, edge - 0.5f - (n - 0.42f) * amount * 0.7f + 0.05f);
                    m.A[i] = a * keep;
                }
            m.Recalc(); return m;
        }
    }

    public sealed class Style
    {
        public float R = 0.5f, G = 0.5f, B = 0.5f;
        public float Opacity = 1f;
        public float Shade = 0.5f, Round = 6f, Dome = 0.35f, Bulge = 1f, LightMix = 0.36f, ShadowMul = 0.38f;
        public bool HasShadow, HasLight; public float SR, SG, SB, LR, LG, LB;
        public int Cel = 0;
        public float Outline = 0f, OR = 0.075f, OG = 0.075f, OB = 0.085f, OutlineOpacity = 1f;
        public float Rim = 0f, RimR = 0.55f, RimG = 0.78f, RimB = 0.86f;
        public float Spec = 0f, SpecPower = 30f;
        public float Mottle = 0f, MottleScale = 10f; public int Seed = 1;
        public float Fresnel = 0f;
        public float Cast = 0f, CastDist = 3f, CastBlur = 3f;
        public float InnerDark = 0f;
        public float Grad = 0f, GradAngle = 90f; public bool HasGrad2; public float G2R, G2G, G2B;
        public int Blend = 0;           // 0 normal, 1 multiply, 2 add, 3 behind, 4 erase
        public bool Atop; public Mask Clip;
        public int Mode = 0;            // 0 full, 1 specular only, 2 rim only, 3 inner-edge darkening only
        public void Color(string hex) { float[] c = U.Rgb(hex); R = c[0]; G = c[1]; B = c[2]; }
        public void ShadowColor(string hex) { float[] c = U.Rgb(hex); SR = c[0]; SG = c[1]; SB = c[2]; HasShadow = true; }
        public void LightColor(string hex) { float[] c = U.Rgb(hex); LR = c[0]; LG = c[1]; LB = c[2]; HasLight = true; }
        public void OutlineColor(string hex) { float[] c = U.Rgb(hex); OR = c[0]; OG = c[1]; OB = c[2]; }
        public void RimColor(string hex) { float[] c = U.Rgb(hex); RimR = c[0]; RimG = c[1]; RimB = c[2]; }
        public void Grad2(string hex) { float[] c = U.Rgb(hex); G2R = c[0]; G2G = c[1]; G2B = c[2]; HasGrad2 = true; }
    }

    public sealed class Canvas
    {
        public int W, H, SS, PW, PH;
        public float[] P;                       // premultiplied RGBA, work resolution
        public float LX, LY, LZ;                // unit vector toward the light (image space, y down)
        public float MirrorAxis = float.NaN;    // design-space x of the symmetry axis (NaN = off)
        Bitmap bmp; Graphics g; byte[] raw; SolidBrush white;

        public Canvas(int w, int h, int ss)
        {
            W = w; H = h; SS = Math.Max(1, ss); PW = W * SS; PH = H * SS; P = new float[PW * PH * 4];
            SetLight(-0.45f, -0.65f, 0.62f);
        }
        public void SetLight(float x, float y, float z) { float l = (float)Math.Sqrt(x * x + y * y + z * z); LX = x / l; LY = y / l; LZ = z / l; }

        void EnsureGdi()
        {
            if (bmp != null) return;
            bmp = new Bitmap(PW, PH, PixelFormat.Format32bppPArgb);
            g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.Half;
            raw = new byte[PW * PH * 4]; white = new SolidBrush(System.Drawing.Color.White);
        }
        void Draw(GraphicsPath[] paths, float strokeW)
        {
            if (strokeW > 0f)
            {
                using (Pen pen = new Pen(System.Drawing.Color.White, strokeW))
                {
                    pen.LineJoin = LineJoin.Round; pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                    for (int i = 0; i < paths.Length; i++) if (paths[i] != null) g.DrawPath(pen, paths[i]);
                }
            }
            else for (int i = 0; i < paths.Length; i++) if (paths[i] != null) g.FillPath(white, paths[i]);
        }
        // Rasterise design-space paths into a coverage mask (fill, or stroke when strokeW > 0).
        public Mask Raster(GraphicsPath[] paths, float strokeW, bool mirror)
        {
            EnsureGdi();
            g.ResetTransform(); g.Clear(System.Drawing.Color.Black);
            g.ScaleTransform(SS, SS);
            Draw(paths, strokeW);
            if (mirror && !float.IsNaN(MirrorAxis))
            {
                g.ResetTransform(); g.ScaleTransform(SS, SS);
                using (Matrix mm = new Matrix(-1f, 0f, 0f, 1f, 2f * MirrorAxis, 0f)) g.MultiplyTransform(mm);
                Draw(paths, strokeW);
            }
            g.Flush();
            BitmapData bd = bmp.LockBits(new Rectangle(0, 0, PW, PH), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
            Marshal.Copy(bd.Scan0, raw, 0, raw.Length); bmp.UnlockBits(bd);
            Mask m = new Mask(PW, PH);
            int x0 = PW, y0 = PH, x1 = 0, y1 = 0;
            for (int y = 0; y < PH; y++)
            {
                int row = y * PW;
                for (int x = 0; x < PW; x++)
                {
                    byte v = raw[(row + x) * 4];
                    if (v != 0) { m.A[row + x] = v / 255f; if (x < x0) x0 = x; if (x >= x1) x1 = x + 1; if (y < y0) y0 = y; if (y >= y1) y1 = y + 1; }
                }
            }
            m.X0 = x0; m.Y0 = y0; m.X1 = x1; m.Y1 = y1;
            return m;
        }
        public Mask AlphaMask()
        {
            Mask m = new Mask(PW, PH);
            for (int i = 0; i < m.A.Length; i++) m.A[i] = P[i * 4 + 3];
            m.Recalc(); return m;
        }

        void Put(int i, float cr, float cg, float cb, float a, int blend, bool atop)
        {
            int p = i * 4; float da = P[p + 3];
            switch (blend)
            {
                case 0:
                    if (atop) { float k = a * da; P[p] = cr * k + P[p] * (1f - a); P[p + 1] = cg * k + P[p + 1] * (1f - a); P[p + 2] = cb * k + P[p + 2] * (1f - a); }
                    else { P[p] = cr * a + P[p] * (1f - a); P[p + 1] = cg * a + P[p + 1] * (1f - a); P[p + 2] = cb * a + P[p + 2] * (1f - a); P[p + 3] = a + da * (1f - a); }
                    break;
                case 1:
                    P[p] *= 1f - a + a * cr; P[p + 1] *= 1f - a + a * cg; P[p + 2] *= 1f - a + a * cb;
                    break;
                case 2:
                    {
                        float k = atop ? a * da : a;
                        P[p] += cr * k; P[p + 1] += cg * k; P[p + 2] += cb * k;
                        if (!atop) P[p + 3] = da + k * (1f - da);
                        float na = P[p + 3];
                        if (P[p] > na) P[p] = na; if (P[p + 1] > na) P[p + 1] = na; if (P[p + 2] > na) P[p + 2] = na;
                    }
                    break;
                case 3:
                    { float k = a * (1f - da); P[p] += cr * k; P[p + 1] += cg * k; P[p + 2] += cb * k; P[p + 3] = da + k; }
                    break;
                case 4:
                    { float k = 1f - a; P[p] *= k; P[p + 1] *= k; P[p + 2] *= k; P[p + 3] *= k; }
                    break;
            }
        }

        public void Flat(Mask m, float r, float g, float b, float opacity, int blend, bool atop, Mask clip)
        {
            if (m == null || m.Empty) return;
            for (int y = m.Y0; y < m.Y1; y++)
                for (int x = m.X0; x < m.X1; x++)
                {
                    int i = y * PW + x; float a = m.A[i] * opacity; if (a <= 0f) continue;
                    if (clip != null) { a *= clip.A[i]; if (a <= 0f) continue; }
                    Put(i, r, g, b, a, blend, atop);
                }
        }

        void CastShadow(Mask m, Style s)
        {
            Buf sh = Buf.Blur(m, Math.Max(0.6f, s.CastBlur * SS));
            float ll = (float)Math.Sqrt(LX * LX + LY * LY); if (ll < 1e-4f) ll = 1f;
            int dx = (int)Math.Round(-LX / ll * s.CastDist * SS), dy = (int)Math.Round(-LY / ll * s.CastDist * SS);
            int x0 = Math.Max(0, sh.X0 + dx), y0 = Math.Max(0, sh.Y0 + dy), x1 = Math.Min(PW, sh.X0 + sh.W + dx), y1 = Math.Min(PH, sh.Y0 + sh.H + dy);
            for (int y = y0; y < y1; y++)
                for (int x = x0; x < x1; x++)
                {
                    int i = y * PW + x;
                    float k = sh.Get(x - dx, y - dy) * s.Cast * (1f - m.A[i]);
                    if (s.Clip != null) k *= s.Clip.A[i];
                    if (k <= 0f) continue;
                    int p = i * 4; float f = 1f - U.Clamp01(k);
                    P[p] *= f; P[p + 1] *= f; P[p + 2] *= f;
                }
        }

        // The workhorse: shade a mask as a soft 3D form and composite it.
        public void Paint(Mask m, Style s)
        {
            if (m == null || m.Empty) return;
            float ss = SS;
            if (s.Mode == 0 && s.Cast > 0f) CastShadow(m, s);
            if (s.Mode == 0 && s.Outline > 0f)
            {
                Mask om = m.Grow(s.Outline * ss);
                Flat(om, s.OR, s.OG, s.OB, s.OutlineOpacity, s.Blend == 3 ? 3 : 0, s.Atop, s.Clip);
            }
            bool needH = s.Mode != 0 || s.Shade > 0f || s.Rim > 0f || s.Spec > 0f || s.InnerDark > 0f || s.Fresnel > 0f;
            if (!needH && s.Mottle <= 0f && s.Grad == 0f) { Flat(m, s.R, s.G, s.B, s.Opacity, s.Blend, s.Atop, s.Clip); return; }

            float sigma = Math.Max(0.6f, s.Round * ss);
            Buf hs = null, hl = null;
            if (needH) { hs = Buf.Blur(m, sigma); if (s.Dome > 0f) hl = Buf.Blur(m, sigma * 3.2f); }
            int st = Math.Max(1, (int)(sigma * 0.5f)), st2 = st * 3;
            float K = sigma * 2.2f * s.Bulge;
            // half vector for specular (viewer straight above)
            float hx = LX, hy = LY, hz = LZ + 1f; float hl2 = (float)Math.Sqrt(hx * hx + hy * hy + hz * hz); hx /= hl2; hy /= hl2; hz /= hl2;
            float lxy = (float)Math.Sqrt(LX * LX + LY * LY); if (lxy < 1e-4f) lxy = 1f;
            float ga = s.GradAngle * (float)Math.PI / 180f, gdx = (float)Math.Cos(ga), gdy = (float)Math.Sin(ga);
            float gcx = (m.X0 + m.X1) * 0.5f, gcy = (m.Y0 + m.Y1) * 0.5f;
            float gext = Math.Abs(gdx) * (m.X1 - m.X0) * 0.5f + Math.Abs(gdy) * (m.Y1 - m.Y0) * 0.5f; if (gext < 1f) gext = 1f;
            float g2r = s.HasGrad2 ? s.G2R : s.R * 0.35f, g2g = s.HasGrad2 ? s.G2G : s.G * 0.35f, g2b = s.HasGrad2 ? s.G2B : s.B * 0.4f;
            float msc = Math.Max(1f, s.MottleScale * ss);

            for (int y = m.Y0; y < m.Y1; y++)
                for (int x = m.X0; x < m.X1; x++)
                {
                    int i = y * PW + x; float cov = m.A[i]; if (cov <= 0f) continue;
                    if (s.Clip != null) { cov *= s.Clip.A[i]; if (cov <= 0f) continue; }
                    float cr = s.R, cg = s.G, cb = s.B;
                    if (s.Grad != 0f)
                    {
                        float u = U.Clamp01((((x - gcx) * gdx + (y - gcy) * gdy) / gext) * 0.5f + 0.5f) * s.Grad;
                        cr = U.Lerp(cr, g2r, u); cg = U.Lerp(cg, g2g, u); cb = U.Lerp(cb, g2b, u);
                    }
                    if (s.Mottle > 0f)
                    {
                        float n = 1f + s.Mottle * U.Fbm(x / msc, y / msc, s.Seed, 3);
                        cr *= n; cg *= n; cb *= n;
                    }
                    float alpha = cov * s.Opacity;
                    if (needH)
                    {
                        float hv = hs.Get(x, y);
                        float gx = (hs.Get(x + st, y) - hs.Get(x - st, y)) / (2f * st), gy = (hs.Get(x, y + st) - hs.Get(x, y - st)) / (2f * st);
                        float nx = -gx * K, ny = -gy * K;
                        if (hl != null)
                        {
                            float k2 = K * 3.2f * s.Dome;
                            nx -= (hl.Get(x + st2, y) - hl.Get(x - st2, y)) / (2f * st2) * k2;
                            ny -= (hl.Get(x, y + st2) - hl.Get(x, y - st2)) / (2f * st2) * k2;
                        }
                        float inv = 1f / (float)Math.Sqrt(nx * nx + ny * ny + 1f); nx *= inv; ny *= inv; float nz = inv;
                        float lam = nx * LX + ny * LY + nz * LZ;
                        float edge = U.Clamp01((1f - hv) * 2f);           // 1 at the contour, 0 deep inside
                        float sp = 0f;
                        if (s.Spec > 0f) { float nh = nx * hx + ny * hy + nz * hz; if (nh > 0f) sp = (float)Math.Pow(nh, s.SpecPower) * s.Spec; }
                        float rl = U.Clamp01(-(nx * LX + ny * LY) / lxy) * edge;
                        if (s.Mode == 1) { cr = 1f; cg = 1f; cb = 1f; alpha = cov * U.Clamp01(sp) * s.Opacity; }
                        else if (s.Mode == 2) { cr = s.RimR; cg = s.RimG; cb = s.RimB; alpha = cov * U.Clamp01(rl * s.Rim) * s.Opacity; }
                        else if (s.Mode == 3) { alpha = cov * U.Clamp01(edge * edge * s.InnerDark) * s.Opacity; }
                        else
                        {
                            float t = lam - LZ;
                            float sh = t >= 0f ? t / (1f - LZ) : t / (LZ + 0.35f);
                            if (sh > 1f) sh = 1f; if (sh < -1f) sh = -1f;
                            if (s.Cel > 0)
                            {
                                float q = sh * s.Cel, fl = (float)Math.Floor(q), fr = q - fl;
                                sh = (fl + U.Smooth(0.3f, 0.7f, fr)) / s.Cel;
                            }
                            sh *= s.Shade;
                            if (sh >= 0f)
                            {
                                float lr = s.HasLight ? s.LR : cr + (1f - cr) * s.LightMix + 0.01f, lg = s.HasLight ? s.LG : cg + (1f - cg) * s.LightMix, lb = s.HasLight ? s.LB : cb + (1f - cb) * s.LightMix;
                                cr = U.Lerp(cr, lr, sh); cg = U.Lerp(cg, lg, sh); cb = U.Lerp(cb, lb, sh);
                            }
                            else
                            {
                                float sr = s.HasShadow ? s.SR : cr * s.ShadowMul, sg = s.HasShadow ? s.SG : cg * (s.ShadowMul + 0.02f), sb = s.HasShadow ? s.SB : cb * (s.ShadowMul + 0.09f) + 0.01f;
                                cr = U.Lerp(cr, sr, -sh); cg = U.Lerp(cg, sg, -sh); cb = U.Lerp(cb, sb, -sh);
                            }
                            if (s.InnerDark > 0f) { float d = 1f - s.InnerDark * edge * edge; cr *= d; cg *= d; cb *= d; }
                            if (s.Rim > 0f) { float k = U.Clamp01(rl * s.Rim); cr = U.Lerp(cr, s.RimR, k); cg = U.Lerp(cg, s.RimG, k); cb = U.Lerp(cb, s.RimB, k); }
                            if (s.Fresnel > 0f) alpha *= U.Lerp(1f - s.Fresnel, 1f, (float)Math.Pow(edge, 0.8));
                            if (sp > 0f) { cr += sp; cg += sp; cb += sp; alpha = Math.Min(cov, alpha + sp * cov); }
                        }
                    }
                    if (alpha <= 0f) continue;
                    if (cr > 1f) cr = 1f; if (cg > 1f) cg = 1f; if (cb > 1f) cb = 1f;
                    if (cr < 0f) cr = 0f; if (cg < 0f) cg = 0f; if (cb < 0f) cb = 0f;
                    Put(i, cr, cg, cb, alpha, s.Blend, s.Atop);
                }
        }

        // ---------------------------------------------------------------- post passes
        // Dark contour BEHIND everything already painted (for shapes that were drawn without their own outline).
        public void OutlineBehind(float widthDesign, string hex, float opacity)
        {
            float[] c = U.Rgb(hex);
            Mask om = AlphaMask().Grow(widthDesign * SS);
            Flat(om, c[0], c[1], c[2], opacity, 3, false, null);
        }
        public void Grade(float hueDeg, float sat, float bright, float contrast, string tintHex, float tintAmt)
        {
            float[] tc = string.IsNullOrEmpty(tintHex) ? new float[] { 1f, 1f, 1f } : U.Rgb(tintHex);
            for (int i = 0; i < PW * PH; i++)
            {
                int p = i * 4; float a = P[p + 3]; if (a <= 0f) continue;
                float r = P[p] / a, g = P[p + 1] / a, b = P[p + 2] / a;
                if (hueDeg != 0f || sat != 1f)
                {
                    float h, s, v; U.ToHsv(r, g, b, out h, out s, out v);
                    h += hueDeg / 360f; h -= (float)Math.Floor(h); s = U.Clamp01(s * sat);
                    U.FromHsv(h, s, v, out r, out g, out b);
                }
                r = (r - 0.5f) * contrast + 0.5f; g = (g - 0.5f) * contrast + 0.5f; b = (b - 0.5f) * contrast + 0.5f;
                r *= bright; g *= bright; b *= bright;
                if (tintAmt > 0f) { r = U.Lerp(r, r * tc[0] * 1.6f, tintAmt); g = U.Lerp(g, g * tc[1] * 1.6f, tintAmt); b = U.Lerp(b, b * tc[2] * 1.6f, tintAmt); }
                P[p] = U.Clamp01(r) * a; P[p + 1] = U.Clamp01(g) * a; P[p + 2] = U.Clamp01(b) * a;
            }
        }
        // Film grain that survives the downsample (cells are whole final pixels * scale).
        public void Grain(float amount, float scale, int seed)
        {
            int cell = Math.Max(1, (int)Math.Round(SS * scale));
            for (int y = 0; y < PH; y++)
                for (int x = 0; x < PW; x++)
                {
                    int p = (y * PW + x) * 4; if (P[p + 3] <= 0f) continue;
                    float n = 1f + amount * (U.Hash01(x / cell, y / cell, seed) * 2f - 1f);
                    P[p] *= n; P[p + 1] *= n; P[p + 2] *= n;
                    float a = P[p + 3]; if (P[p] > a) P[p] = a; if (P[p + 1] > a) P[p + 1] = a; if (P[p + 2] > a) P[p + 2] = a;
                }
        }
        public void FlipX()
        {
            for (int y = 0; y < PH; y++)
                for (int x = 0; x < PW / 2; x++)
                {
                    int a = (y * PW + x) * 4, b = (y * PW + (PW - 1 - x)) * 4;
                    for (int k = 0; k < 4; k++) { float t = P[a + k]; P[a + k] = P[b + k]; P[b + k] = t; }
                }
        }
        public void Clear() { Array.Clear(P, 0, P.Length); }
        public void FillAll(string hex) { float[] c = U.Rgb(hex); for (int i = 0; i < PW * PH; i++) { int p = i * 4; P[p] = c[0]; P[p + 1] = c[1]; P[p + 2] = c[2]; P[p + 3] = 1f; } }

        // ---------------------------------------------------------------- export / import
        public float[] Down()
        {
            if (SS == 1) return (float[])P.Clone();
            float[] o = new float[W * H * 4]; float inv = 1f / (SS * SS);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float r = 0f, g = 0f, b = 0f, a = 0f;
                    for (int sy = 0; sy < SS; sy++)
                    {
                        int p = ((y * SS + sy) * PW + x * SS) * 4;
                        for (int sx = 0; sx < SS; sx++, p += 4) { r += P[p]; g += P[p + 1]; b += P[p + 2]; a += P[p + 3]; }
                    }
                    int q = (y * W + x) * 4; o[q] = r * inv; o[q + 1] = g * inv; o[q + 2] = b * inv; o[q + 3] = a * inv;
                }
            return o;
        }
        public Canvas Flatten() { Canvas c = new Canvas(W, H, 1); c.P = Down(); c.LX = LX; c.LY = LY; c.LZ = LZ; return c; }

        public Bitmap ToBitmap(bool bleed)
        {
            float[] f = Down(); int n = W * H;
            byte[] px = new byte[n * 4];
            for (int i = 0; i < n; i++)
            {
                int p = i * 4; float a = U.Clamp01(f[p + 3]);
                int A = (int)Math.Round(a * 255f);
                if (A == 0) continue;
                px[p] = (byte)Math.Round(U.Clamp01(f[p + 2] / a) * 255f);
                px[p + 1] = (byte)Math.Round(U.Clamp01(f[p + 1] / a) * 255f);
                px[p + 2] = (byte)Math.Round(U.Clamp01(f[p] / a) * 255f);
                px[p + 3] = (byte)A;
            }
            if (bleed) Bleed(px, W, H);
            Bitmap bm = new Bitmap(W, H, PixelFormat.Format32bppArgb);
            BitmapData bd = bm.LockBits(new Rectangle(0, 0, W, H), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            Marshal.Copy(px, 0, bd.Scan0, px.Length); bm.UnlockBits(bd);
            return bm;
        }
        // Give fully transparent pixels the colour of the nearest visible pixel (alpha stays 0).
        static void Bleed(byte[] px, int w, int h)
        {
            int n = w * h; bool[] known = new bool[n]; long sr = 0, sg = 0, sb = 0, cnt = 0;
            for (int i = 0; i < n; i++) if (px[i * 4 + 3] != 0) { known[i] = true; sb += px[i * 4]; sg += px[i * 4 + 1]; sr += px[i * 4 + 2]; cnt++; }
            if (cnt == 0) return;
            for (int pass = 0; pass < 12; pass++)
            {
                List<int> add = new List<int>();
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        int i = y * w + x; if (known[i]) continue;
                        int r = 0, g = 0, b = 0, c = 0;
                        for (int dy = -1; dy <= 1; dy++)
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                int xx = x + dx, yy = y + dy; if (xx < 0 || yy < 0 || xx >= w || yy >= h) continue;
                                int j = yy * w + xx; if (!known[j]) continue;
                                b += px[j * 4]; g += px[j * 4 + 1]; r += px[j * 4 + 2]; c++;
                            }
                        if (c > 0) { px[i * 4] = (byte)(b / c); px[i * 4 + 1] = (byte)(g / c); px[i * 4 + 2] = (byte)(r / c); add.Add(i); }
                    }
                if (add.Count == 0) break;
                for (int k = 0; k < add.Count; k++) known[add[k]] = true;
            }
            byte mb = (byte)(sb / cnt), mg = (byte)(sg / cnt), mr = (byte)(sr / cnt);
            for (int i = 0; i < n; i++) if (!known[i]) { px[i * 4] = mb; px[i * 4 + 1] = mg; px[i * 4 + 2] = mr; }
        }
        public void Save(string path, bool bleed)
        {
            using (Bitmap bm = ToBitmap(bleed)) bm.Save(path, ImageFormat.Png);
        }
        public static Canvas Load(string path)
        {
            byte[] px; int w, h;
            using (Bitmap src = new Bitmap(path))
            using (Bitmap bm = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb))
            {
                using (Graphics gg = Graphics.FromImage(bm)) { gg.CompositingMode = CompositingMode.SourceCopy; gg.DrawImage(src, new Rectangle(0, 0, src.Width, src.Height), 0, 0, src.Width, src.Height, GraphicsUnit.Pixel); }
                w = bm.Width; h = bm.Height; px = new byte[w * h * 4];
                BitmapData bd = bm.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                Marshal.Copy(bd.Scan0, px, 0, px.Length); bm.UnlockBits(bd);
            }
            Canvas c = new Canvas(w, h, 1);
            for (int i = 0; i < w * h; i++)
            {
                int p = i * 4; float a = px[p + 3] / 255f;
                c.P[p] = px[p + 2] / 255f * a; c.P[p + 1] = px[p + 1] / 255f * a; c.P[p + 2] = px[p] / 255f * a; c.P[p + 3] = a;
            }
            return c;
        }

        // Sample a source rectangle (premultiplied, area-filtered when shrinking, bilinear when enlarging).
        void Sample(float u0, float v0, float u1, float v1, float[] o)
        {
            o[0] = o[1] = o[2] = o[3] = 0f;
            if (u1 - u0 > 1.0001f || v1 - v0 > 1.0001f)
            {
                int xa = (int)Math.Floor(u0), xb = (int)Math.Ceiling(u1), ya = (int)Math.Floor(v0), yb = (int)Math.Ceiling(v1);
                float tw = 0f;
                for (int y = ya; y < yb; y++)
                {
                    float wy = Math.Min(v1, y + 1) - Math.Max(v0, y); if (wy <= 0f) continue;
                    for (int x = xa; x < xb; x++)
                    {
                        float wx = Math.Min(u1, x + 1) - Math.Max(u0, x); if (wx <= 0f) continue;
                        float wgt = wx * wy; tw += wgt;
                        if (x < 0 || y < 0 || x >= PW || y >= PH) continue;
                        int p = (y * PW + x) * 4; o[0] += P[p] * wgt; o[1] += P[p + 1] * wgt; o[2] += P[p + 2] * wgt; o[3] += P[p + 3] * wgt;
                    }
                }
                if (tw > 0f) { o[0] /= tw; o[1] /= tw; o[2] /= tw; o[3] /= tw; }
            }
            else
            {
                float cx = (u0 + u1) * 0.5f - 0.5f, cy = (v0 + v1) * 0.5f - 0.5f;
                int x = (int)Math.Floor(cx), y = (int)Math.Floor(cy); float fx = cx - x, fy = cy - y;
                for (int k = 0; k < 4; k++)
                {
                    int xx = x + (k & 1), yy = y + (k >> 1); if (xx < 0 || yy < 0 || xx >= PW || yy >= PH) continue;
                    float wgt = ((k & 1) == 0 ? 1f - fx : fx) * ((k >> 1) == 0 ? 1f - fy : fy);
                    int p = (yy * PW + xx) * 4; o[0] += P[p] * wgt; o[1] += P[p + 1] * wgt; o[2] += P[p + 2] * wgt; o[3] += P[p + 3] * wgt;
                }
            }
        }
        // Composite a (work-res) rectangle of src over this canvas' work pixels. cutout = preview of the Cutout shader (alpha test 0.5).
        public void Blit(Canvas src, float sx, float sy, float sw, float sh, int dx, int dy, int dw, int dh, float opacity, bool cutout)
        {
            float[] o = new float[4];
            for (int y = 0; y < dh; y++)
                for (int x = 0; x < dw; x++)
                {
                    int tx = dx + x, ty = dy + y; if (tx < 0 || ty < 0 || tx >= PW || ty >= PH) continue;
                    src.Sample(sx + x * sw / dw, sy + y * sh / dh, sx + (x + 1) * sw / dw, sy + (y + 1) * sh / dh, o);
                    float a = o[3]; if (a <= 0f) continue;
                    float r = o[0], g = o[1], b = o[2];
                    if (cutout) { if (a < 0.5f) continue; r /= a; g /= a; b /= a; a = 1f; }
                    a *= opacity; r *= opacity; g *= opacity; b *= opacity;
                    int p = (ty * PW + tx) * 4;
                    P[p] = r + P[p] * (1f - a); P[p + 1] = g + P[p + 1] * (1f - a); P[p + 2] = b + P[p + 2] * (1f - a); P[p + 3] = a + P[p + 3] * (1f - a);
                }
        }
        public int[] AlphaBox(float thr)
        {
            int x0 = PW, y0 = PH, x1 = 0, y1 = 0;
            for (int y = 0; y < PH; y++) for (int x = 0; x < PW; x++) if (P[(y * PW + x) * 4 + 3] > thr) { if (x < x0) x0 = x; if (x >= x1) x1 = x + 1; if (y < y0) y0 = y; if (y >= y1) y1 = y + 1; }
            return new int[] { x0, y0, x1, y1 };
        }
        // New size x size canvas with this sprite's visible part scaled to fit inside the margin, centred.
        public Canvas Fit(int size, float margin)
        {
            Canvas c = new Canvas(size, size, 1);
            int[] bx = AlphaBox(0.02f); if (bx[2] <= bx[0]) return c;
            float bw = bx[2] - bx[0], bh = bx[3] - bx[1];
            float k = Math.Min((size - 2f * margin) / bw, (size - 2f * margin) / bh);
            int dw = Math.Max(1, (int)Math.Round(bw * k)), dh = Math.Max(1, (int)Math.Round(bh * k));
            c.Blit(this, bx[0], bx[1], bw, bh, (size - dw) / 2, (size - dh) / 2, dw, dh, 1f, false);
            return c;
        }
        public Canvas Resized(int nw, int nh)
        {
            Canvas c = new Canvas(nw, nh, 1);
            c.Blit(this, 0, 0, PW, PH, 0, 0, nw, nh, 1f, false);
            return c;
        }
        // Codex "_Silhouette" look: flat dark-grey body, near-black contour, faint texture.
        public Canvas Silhouette(string fillHex, string lineHex, float lineW)
        {
            Canvas c = Flatten(); float[] f = U.Rgb(fillHex), l = U.Rgb(lineHex);
            Mask a = c.AlphaMask();
            for (int i = 0; i < a.A.Length; i++) a.A[i] = U.Smooth(0.35f, 0.65f, a.A[i]);
            a.Recalc();
            Mask inner = a.Grow(-lineW);
            for (int i = 0; i < a.A.Length; i++)
            {
                int p = i * 4; float al = a.A[i]; float k = inner.A[i];
                float n = 1f + 0.06f * (U.Hash01(i % c.PW, i / c.PW, 7) * 2f - 1f);
                c.P[p] = U.Lerp(l[0], f[0] * n, k) * al; c.P[p + 1] = U.Lerp(l[1], f[1] * n, k) * al; c.P[p + 2] = U.Lerp(l[2], f[2] * n, k) * al; c.P[p + 3] = al;
            }
            return c;
        }
        // Dessicated-corpse look: greyscale, dark lines kept, mid-tones pushed toward pale bone grey (the game tints it).
        public Canvas Dessicate(float lift, float contrast)
        {
            Canvas c = Flatten();
            for (int i = 0; i < c.PW * c.PH; i++)
            {
                int p = i * 4; float a = c.P[p + 3]; if (a <= 0f) continue;
                float lum = (c.P[p] * 0.30f + c.P[p + 1] * 0.59f + c.P[p + 2] * 0.11f) / a;
                float keep = U.Smooth(0.10f, 0.22f, lum);                 // 0 = outline / black, stays dark
                float v = 0.42f + (lum - 0.35f) * contrast + lift;         // body tones gathered around a pale grey
                v = U.Clamp01(U.Lerp(lum, v, keep));
                float n = 1f + 0.05f * (U.Hash01(i % c.PW, i / c.PW, 3) * 2f - 1f);
                v = U.Clamp01(v * n);
                c.P[p] = v * a; c.P[p + 1] = v * a; c.P[p + 2] = v * a;
            }
            return c;
        }
        // "Swimming_" variant (Odyssey swimmingGraphicData): keep what is above a wavy waterline, close the cut with the
        // contour colour and lay a pale ripple disc behind it. waterline = 0..1 down the sprite's visible height.
        public Canvas Swimming(float waterline, float wave, string lineHex, float lineW, string rippleHex, float rippleAlpha)
        {
            Canvas c = Flatten(); int[] bx = c.AlphaBox(0.05f); if (bx[2] <= bx[0]) return c;
            float[] ink = U.Rgb(lineHex), rp = U.Rgb(rippleHex);
            float wl = bx[1] + (bx[3] - bx[1]) * waterline, cx = (bx[0] + bx[2]) * 0.5f, hw = (bx[2] - bx[0]) * 0.5f;
            float minX = c.PW, maxX = 0f;
            for (int y = 0; y < c.PH; y++)
                for (int x = 0; x < c.PW; x++)
                {
                    int p = (y * c.PW + x) * 4; float a = c.P[p + 3]; if (a <= 0f) continue;
                    float u = (x - cx) / Math.Max(1f, hw);
                    float cut = wl + wave * (float)Math.Sin(x * 0.21f) + wave * 0.6f * (float)Math.Sin(x * 0.083f + 1.3f) + (bx[3] - bx[1]) * 0.05f * (1f - u * u);
                    float d = cut - (y + 0.5f);                      // > 0 above the water
                    float keep = U.Clamp01(d + 0.5f);
                    if (keep > 0f && d < lineW) { float k = U.Clamp01(lineW - d) * U.Clamp01(d + 0.5f); c.P[p] = U.Lerp(c.P[p], ink[0] * a, k); c.P[p + 1] = U.Lerp(c.P[p + 1], ink[1] * a, k); c.P[p + 2] = U.Lerp(c.P[p + 2], ink[2] * a, k); }
                    c.P[p] *= keep; c.P[p + 1] *= keep; c.P[p + 2] *= keep; c.P[p + 3] *= keep;
                    if (keep > 0.5f && d < 3f) { if (x < minX) minX = x; if (x > maxX) maxX = x; }
                }
            if (rippleAlpha > 0f && maxX > minX)
            {
                float rcx = (minX + maxX) * 0.5f, rx = (maxX - minX) * 0.5f * 1.16f + 4f, ry = Math.Max(4f, rx * 0.2f), rcy = wl + ry * 0.35f;
                for (int y = 0; y < c.PH; y++)
                    for (int x = 0; x < c.PW; x++)
                    {
                        float ex = (x + 0.5f - rcx) / rx, ey = (y + 0.5f - rcy) / ry, q = ex * ex + ey * ey; if (q >= 1f) continue;
                        float cov = U.Clamp01((1f - (float)Math.Sqrt(q)) * Math.Min(rx, ry)) * rippleAlpha;
                        int p = (y * c.PW + x) * 4; float k = cov * (1f - c.P[p + 3]);
                        c.P[p] += rp[0] * k; c.P[p + 1] += rp[1] * k; c.P[p + 2] += rp[2] * k; c.P[p + 3] += k;
                    }
            }
            return c;
        }
        public string Stats()
        {
            float[] f = Down(); int n = W * H, vis = 0, semi = 0; int x0 = W, y0 = H, x1 = 0, y1 = 0;
            for (int i = 0; i < n; i++)
            {
                float a = f[i * 4 + 3]; if (a <= 0.004f) continue;
                vis++; if (a > 0.06f && a < 0.94f) semi++;
                int x = i % W, y = i / W; if (x < x0) x0 = x; if (x >= x1) x1 = x + 1; if (y < y0) y0 = y; if (y >= y1) y1 = y + 1;
            }
            if (vis == 0) return "empty";
            return "size " + W + "x" + H + "  bbox " + x0 + "," + y0 + " - " + x1 + "," + y1 + "  coverage " + (100 * vis / n) + "%  semi-transparent " + (100 * semi / vis) + "% of visible" +
                   ((x0 <= 0 || y0 <= 0 || x1 >= W || y1 >= H) ? "  WARNING: touches the canvas edge (will be clipped)" : "");
        }
    }

    // A sampled centre line with tangents and left normals (left = up when travelling right on screen).
    public sealed class Rail
    {
        public int N; public float[] X, Y, TX, TY, NX, NY; public float Length;
        // {x, y, tx, ty, nx, ny} at t in 0..1
        public float[] At(float t)
        {
            float f = U.Clamp01(t) * (N - 1); int i = (int)Math.Floor(f); if (i >= N - 1) i = N - 2; if (i < 0) i = 0; float k = f - i;
            float tx = U.Lerp(TX[i], TX[i + 1], k), ty = U.Lerp(TY[i], TY[i + 1], k); float l = (float)Math.Sqrt(tx * tx + ty * ty); if (l < 1e-5f) l = 1f; tx /= l; ty /= l;
            return new float[] { U.Lerp(X[i], X[i + 1], k), U.Lerp(Y[i], Y[i + 1], k), tx, ty, ty, -tx };
        }
        // point at t, pushed sideways by 'side' design px along the left normal and 'along' px along the tangent
        public float[] Off(float t, float side, float along)
        {
            float[] f = At(t); return new float[] { f[0] + f[4] * side + f[2] * along, f[1] + f[5] * side + f[3] * along };
        }
        public float AngleDeg(float t) { float[] f = At(t); return (float)(Math.Atan2(f[3], f[2]) * 180.0 / Math.PI); }
    }

    public static class Geo
    {
        static GraphicsPath NewPath() { return new GraphicsPath(FillMode.Winding); }
        static PointF[] Pts(float[] xy) { PointF[] p = new PointF[xy.Length / 2]; for (int i = 0; i < p.Length; i++) p[i] = new PointF(xy[i * 2], xy[i * 2 + 1]); return p; }
        static void Rot(GraphicsPath p, float deg, float cx, float cy) { if (deg == 0f) return; using (Matrix m = new Matrix()) { m.RotateAt(deg, new PointF(cx, cy)); p.Transform(m); } }

        public static GraphicsPath Ellipse(float cx, float cy, float rx, float ry, float rotDeg)
        {
            GraphicsPath p = NewPath(); p.AddEllipse(cx - rx, cy - ry, rx * 2f, ry * 2f); Rot(p, rotDeg, cx, cy); return p;
        }
        // Organic closed contour: an ellipse whose radius wobbles with 'lobes' main bumps.
        public static GraphicsPath Blob(float cx, float cy, float rx, float ry, float rotDeg, float wobble, int lobes, int seed)
        {
            if (lobes < 1) lobes = 1;
            int n = Math.Max(28, lobes * 10);
            Random rnd = new Random(seed);
            double p1 = rnd.NextDouble() * 6.2832, p2 = rnd.NextDouble() * 6.2832, p3 = rnd.NextDouble() * 6.2832;
            PointF[] pts = new PointF[n];
            for (int i = 0; i < n; i++)
            {
                double a = i * 6.28318530718 / n;
                double r = 1.0 + wobble * (0.62 * Math.Sin(lobes * a + p1) + 0.28 * Math.Sin((lobes * 2 + 1) * a + p2) + 0.14 * Math.Sin((lobes * 3 + 2) * a + p3));
                pts[i] = new PointF(cx + (float)(Math.Cos(a) * rx * r), cy + (float)(Math.Sin(a) * ry * r));
            }
            GraphicsPath p = NewPath(); p.AddClosedCurve(pts, 0.5f); Rot(p, rotDeg, cx, cy); return p;
        }
        public static GraphicsPath Poly(float[] xy) { GraphicsPath p = NewPath(); p.AddPolygon(Pts(xy)); return p; }
        public static GraphicsPath Curve(float[] xy, float tension) { GraphicsPath p = NewPath(); p.AddClosedCurve(Pts(xy), tension); return p; }
        public static GraphicsPath OpenCurve(float[] xy, float tension) { GraphicsPath p = NewPath(); PointF[] q = Pts(xy); if (q.Length == 2) p.AddLine(q[0], q[1]); else p.AddCurve(q, tension); return p; }
        public static GraphicsPath Ring(float cx, float cy, float ro, float ri)
        {
            GraphicsPath p = new GraphicsPath(FillMode.Alternate); p.AddEllipse(cx - ro, cy - ro, ro * 2f, ro * 2f); p.AddEllipse(cx - ri, cy - ri, ri * 2f, ri * 2f); return p;
        }
        public static GraphicsPath Arc(float cx, float cy, float rx, float ry, float startDeg, float sweepDeg, float rotDeg)
        {
            GraphicsPath p = NewPath(); p.AddArc(cx - rx, cy - ry, rx * 2f, ry * 2f, startDeg, sweepDeg); Rot(p, rotDeg, cx, cy); return p;
        }
        // Lens / eye shape with pointed corners. lower = lower lid depth relative to upper (1 = symmetric).
        public static GraphicsPath Almond(float cx, float cy, float rx, float ry, float lower, float rotDeg)
        {
            int n = 14; PointF[] pts = new PointF[n * 2];
            for (int i = 0; i < n; i++)
            {
                float u = -1f + 2f * i / (n - 1f);
                pts[i] = new PointF(cx + u * rx, cy - ry * (1f - u * u));
                pts[n * 2 - 1 - i] = new PointF(cx + u * rx, cy + ry * lower * (1f - u * u));
            }
            GraphicsPath p = NewPath(); p.AddPolygon(pts); Rot(p, rotDeg, cx, cy); return p;
        }
        public static GraphicsPath RoundRect(float cx, float cy, float w, float h, float rad, float rotDeg)
        {
            float x = cx - w / 2f, y = cy - h / 2f, d = Math.Min(rad * 2f, Math.Min(w, h));
            GraphicsPath p = NewPath();
            if (d <= 0.01f) p.AddRectangle(new RectangleF(x, y, w, h));
            else
            {
                p.AddArc(x, y, d, d, 180, 90); p.AddArc(x + w - d, y, d, d, 270, 90); p.AddArc(x + w - d, y + h - d, d, d, 0, 90); p.AddArc(x, y + h - d, d, d, 90, 90); p.CloseFigure();
            }
            Rot(p, rotDeg, cx, cy); return p;
        }
        // Tooth / claw / spine: base centred at (x, y), pointing along angDeg, bending sideways by curve * len.
        public static GraphicsPath Fang(float x, float y, float angDeg, float len, float width, float curve)
        {
            double a = angDeg * Math.PI / 180.0; float dx = (float)Math.Cos(a), dy = (float)Math.Sin(a), px = -dy, py = dx;
            int k = 7; PointF[] pts = new PointF[k * 2 - 1];
            for (int i = 0; i < k; i++)
            {
                float u = i / (k - 1f), cxx = x + dx * len * u + px * curve * len * u * u, cyy = y + dy * len * u + py * curve * len * u * u;
                float hw = width * 0.5f * (float)Math.Pow(1f - u, 0.85);
                pts[i] = new PointF(cxx - px * hw, cyy - py * hw);
                if (i < k - 1) pts[k * 2 - 2 - i] = new PointF(cxx + px * hw, cyy + py * hw);
            }
            GraphicsPath p = NewPath(); p.AddPolygon(pts); return p;
        }
        // Hanging drop: thin neck at (x, y), bulb at the far end.
        public static GraphicsPath Drop(float x, float y, float angDeg, float len, float width)
        {
            double a = angDeg * Math.PI / 180.0; float dx = (float)Math.Cos(a), dy = (float)Math.Sin(a), px = -dy, py = dx;
            int k = 14; PointF[] pts = new PointF[k * 2];
            for (int i = 0; i < k; i++)
            {
                float u = i / (k - 1f);
                float hw = width * 0.5f * (float)Math.Pow(Math.Sin(Math.PI * Math.Pow(u, 1.8)), 0.75) + width * 0.07f * (1f - u);
                float cxx = x + dx * len * u, cyy = y + dy * len * u;
                pts[i] = new PointF(cxx - px * hw, cyy - py * hw); pts[k * 2 - 1 - i] = new PointF(cxx + px * hw, cyy + py * hw);
            }
            GraphicsPath p = NewPath(); p.AddClosedCurve(pts, 0.3f); return p;
        }

        // Smooth centre line through control points (Catmull-Rom), resampled to n equally spaced samples.
        public static Rail Spline(float[] xy, int n)
        {
            int c = xy.Length / 2; if (n < 2) n = 2;
            List<float> dx = new List<float>(), dy = new List<float>();
            if (c == 1) { dx.Add(xy[0]); dy.Add(xy[1]); dx.Add(xy[0] + 0.01f); dy.Add(xy[1]); }
            else
                for (int s = 0; s < c - 1; s++)
                {
                    int i0 = Math.Max(0, s - 1), i1 = s, i2 = s + 1, i3 = Math.Min(c - 1, s + 2);
                    int steps = 24;
                    for (int k = 0; k < steps + (s == c - 2 ? 1 : 0); k++)
                    {
                        float t = k / (float)steps, t2 = t * t, t3 = t2 * t;
                        float x = 0.5f * ((2f * xy[i1 * 2]) + (-xy[i0 * 2] + xy[i2 * 2]) * t + (2f * xy[i0 * 2] - 5f * xy[i1 * 2] + 4f * xy[i2 * 2] - xy[i3 * 2]) * t2 + (-xy[i0 * 2] + 3f * xy[i1 * 2] - 3f * xy[i2 * 2] + xy[i3 * 2]) * t3);
                        float y = 0.5f * ((2f * xy[i1 * 2 + 1]) + (-xy[i0 * 2 + 1] + xy[i2 * 2 + 1]) * t + (2f * xy[i0 * 2 + 1] - 5f * xy[i1 * 2 + 1] + 4f * xy[i2 * 2 + 1] - xy[i3 * 2 + 1]) * t2 + (-xy[i0 * 2 + 1] + 3f * xy[i1 * 2 + 1] - 3f * xy[i2 * 2 + 1] + xy[i3 * 2 + 1]) * t3);
                        dx.Add(x); dy.Add(y);
                    }
                }
            int m = dx.Count; float[] cum = new float[m];
            for (int i = 1; i < m; i++) { float ax = dx[i] - dx[i - 1], ay = dy[i] - dy[i - 1]; cum[i] = cum[i - 1] + (float)Math.Sqrt(ax * ax + ay * ay); }
            float total = cum[m - 1];
            Rail r = new Rail(); r.N = n; r.Length = total;
            r.X = new float[n]; r.Y = new float[n]; r.TX = new float[n]; r.TY = new float[n]; r.NX = new float[n]; r.NY = new float[n];
            int j = 0;
            for (int i = 0; i < n; i++)
            {
                float d = total * i / (n - 1f);
                while (j < m - 2 && cum[j + 1] < d) j++;
                float seg = cum[j + 1] - cum[j], k = seg > 1e-6f ? (d - cum[j]) / seg : 0f;
                r.X[i] = U.Lerp(dx[j], dx[j + 1], k); r.Y[i] = U.Lerp(dy[j], dy[j + 1], k);
            }
            for (int i = 0; i < n; i++)
            {
                int a = Math.Max(0, i - 1), b = Math.Min(n - 1, i + 1);
                float tx = r.X[b] - r.X[a], ty = r.Y[b] - r.Y[a], l = (float)Math.Sqrt(tx * tx + ty * ty); if (l < 1e-6f) { tx = 1f; ty = 0f; l = 1f; }
                r.TX[i] = tx / l; r.TY[i] = ty / l; r.NX[i] = ty / l; r.NY[i] = -tx / l;
            }
            return r;
        }
        // Width profile: keys are evenly spaced along the length and smoothly interpolated.
        public static float[] Widths(float[] keys, int n)
        {
            float[] w = new float[n]; int c = keys.Length;
            for (int i = 0; i < n; i++)
            {
                if (c == 1) { w[i] = keys[0]; continue; }
                float f = i / (n - 1f) * (c - 1); int s = (int)Math.Floor(f); if (s >= c - 1) s = c - 2; float t = f - s;
                float p0 = keys[Math.Max(0, s - 1)], p1 = keys[s], p2 = keys[s + 1], p3 = keys[Math.Min(c - 1, s + 2)];
                float v = 0.5f * ((2f * p1) + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t * t + (-p0 + 3f * p1 - 3f * p2 + p3) * t * t * t);
                float lo = Math.Min(p1, p2), hi = Math.Max(p1, p2);                 // no overshoot
                w[i] = Math.Max(0f, Math.Min(hi, Math.Max(lo, v)));
            }
            return w;
        }
        // Tapered tube polygon around a rail. w = full widths per rail sample.
        public static GraphicsPath Tube(Rail r, float[] w, bool capHead, bool capTail)
        {
            List<PointF> pts = new List<PointF>(); int n = r.N;
            for (int i = 0; i < n; i++) pts.Add(new PointF(r.X[i] + r.NX[i] * w[i] * 0.5f, r.Y[i] + r.NY[i] * w[i] * 0.5f));
            if (capTail && w[n - 1] > 0.8f)
                for (int k = 1; k < 8; k++)
                {
                    double a = Math.PI * k / 8.0; float hw = w[n - 1] * 0.5f, c = (float)Math.Cos(a), s = (float)Math.Sin(a);
                    pts.Add(new PointF(r.X[n - 1] + hw * (c * r.NX[n - 1] + s * r.TX[n - 1]), r.Y[n - 1] + hw * (c * r.NY[n - 1] + s * r.TY[n - 1])));
                }
            for (int i = n - 1; i >= 0; i--) pts.Add(new PointF(r.X[i] - r.NX[i] * w[i] * 0.5f, r.Y[i] - r.NY[i] * w[i] * 0.5f));
            if (capHead && w[0] > 0.8f)
                for (int k = 1; k < 8; k++)
                {
                    double a = Math.PI * k / 8.0; float hw = w[0] * 0.5f, c = (float)Math.Cos(a), s = (float)Math.Sin(a);
                    pts.Add(new PointF(r.X[0] + hw * (-c * r.NX[0] - s * r.TX[0]), r.Y[0] + hw * (-c * r.NY[0] - s * r.TY[0])));
                }
            GraphicsPath p = NewPath(); p.AddPolygon(pts.ToArray()); return p;
        }
        // Ragged membrane along one side of a tube between t0 and t1 (side = +1 left / -1 right of travel).
        public static GraphicsPath Fin(Rail r, float[] w, float t0, float t1, float height, int side, int spines, float rag, int seed)
        {
            int n = r.N, i0 = Math.Max(0, (int)(t0 * (n - 1))), i1 = Math.Min(n - 1, (int)(t1 * (n - 1))); if (i1 <= i0 + 1) return null;
            List<PointF> inner = new List<PointF>(), outer = new List<PointF>();
            Random rnd = new Random(seed); float ph = (float)rnd.NextDouble();
            for (int i = i0; i <= i1; i++)
            {
                float u = (i - i0) / (float)(i1 - i0), hw = w[i] * 0.5f;
                float prof = (float)Math.Pow(Math.Sin(Math.PI * u), 0.55);
                float sp = u * spines + ph; sp -= (float)Math.Floor(sp);
                float rg = 1f - rag * (0.5f - 0.5f * (float)Math.Cos(2.0 * Math.PI * sp));
                float h = height * prof * rg;
                inner.Add(new PointF(r.X[i] + side * r.NX[i] * hw * 0.5f, r.Y[i] + side * r.NY[i] * hw * 0.5f));
                outer.Add(new PointF(r.X[i] + side * r.NX[i] * (hw + h) - r.TX[i] * h * 0.35f, r.Y[i] + side * r.NY[i] * (hw + h) - r.TY[i] * h * 0.35f));
            }
            outer.Reverse(); inner.AddRange(outer);
            GraphicsPath p = NewPath(); p.AddPolygon(inner.ToArray()); return p;
        }
        // Random points (design px, flat x,y list) inside a mask, at least minDist apart and 'margin' away from its edge.
        public static float[] Scatter(Mask m, int ss, int count, float minDist, float margin, int seed)
        {
            List<float> o = new List<float>(); if (m == null || m.Empty) return o.ToArray();
            Random rnd = new Random(seed); int tries = count * 60, mg = (int)Math.Round(margin * ss); float md2 = minDist * minDist;
            for (int t = 0; t < tries && o.Count < count * 2; t++)
            {
                int x = m.X0 + rnd.Next(Math.Max(1, m.X1 - m.X0)), y = m.Y0 + rnd.Next(Math.Max(1, m.Y1 - m.Y0));
                if (m.A[y * m.W + x] < 0.6f) continue;
                bool ok = true;
                if (mg > 0)
                    for (int k = 0; k < 8 && ok; k++)
                    {
                        int xx = x + (int)Math.Round(Math.Cos(k * 0.7854) * mg), yy = y + (int)Math.Round(Math.Sin(k * 0.7854) * mg);
                        if (xx < 0 || yy < 0 || xx >= m.W || yy >= m.H || m.A[yy * m.W + xx] < 0.6f) ok = false;
                    }
                if (!ok) continue;
                float fx = x / (float)ss, fy = y / (float)ss;
                for (int k = 0; k < o.Count && ok; k += 2) { float ax = o[k] - fx, ay = o[k + 1] - fy; if (ax * ax + ay * ay < md2) ok = false; }
                if (ok) { o.Add(fx); o.Add(fy); }
            }
            return o.ToArray();
        }
        static void Branch(List<GraphicsPath> o, Random rnd, float x, float y, double ang, float len, float width, int depth, float wiggle, float branch)
        {
            if (len < 3f || width < 0.25f) return;
            float step = 3f; int n = Math.Max(3, (int)(len / step));
            float[] xy = new float[n * 2]; double a = ang;
            for (int i = 0; i < n; i++)
            {
                xy[i * 2] = x; xy[i * 2 + 1] = y;
                a += (rnd.NextDouble() - 0.5) * wiggle;
                x += (float)Math.Cos(a) * step; y += (float)Math.Sin(a) * step;
                if (depth > 0 && i > 0 && i < n - 1 && rnd.NextDouble() < branch)
                {
                    double ba = a + (rnd.NextDouble() < 0.5 ? -1 : 1) * (0.45 + rnd.NextDouble() * 0.6);
                    float u = i / (float)n;
                    Branch(o, rnd, x, y, ba, len * (1f - u) * (0.55f + (float)rnd.NextDouble() * 0.3f), width * (1f - u * 0.6f) * 0.7f, depth - 1, wiggle, branch);
                }
            }
            Rail r = Spline(xy, Math.Max(6, n * 2));
            o.Add(Tube(r, Widths(new float[] { width, width * 0.65f, width * 0.12f }, r.N), true, false));
        }
        // Branching tapered network (veins, cracks, roots, lightning). wiggle ~0.5 = veins, ~1.4 = cracks.
        public static GraphicsPath[] Veins(float x, float y, float angDeg, float len, float width, int depth, float wiggle, float branch, int seed)
        {
            List<GraphicsPath> o = new List<GraphicsPath>();
            Branch(o, new Random(seed), x, y, angDeg * Math.PI / 180.0, len, width, depth, wiggle, branch);
            return o.ToArray();
        }
    }
}
