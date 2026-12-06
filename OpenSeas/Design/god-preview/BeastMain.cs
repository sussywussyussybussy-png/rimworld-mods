// Renders God's third-phase bodies as GodDraw.Beast composes them, and paints the three item icons.
using System;
using System.Drawing;
using System.Drawing.Imaging;
using OpenSeas;
public static class BeastMain
{
    static Tex T(FeederTex t) { return new Tex { W = t.W, H = t.H, Px = t.Px }; }
    static float ppc = 12f, X0, Z0;
    static float[] P(float x, float z) { return new[] { (x - X0) * ppc, (Z0 - z) * ppc }; }

    // GodDraw.Quad: the bottom of the picture points along (dx, dz)
    static void Quad(Canvas cv, Tex t, float cx, float cz, float dx, float dz, float w, float h, bool mirror, float alpha)
    {
        float m = (float)Math.Sqrt(dx * dx + dz * dz); dx /= m; dz /= m;
        float rx = -dz, rz = dx;
        float u0 = mirror ? 1f : 0f, u1 = mirror ? 0f : 1f;
        cv.Quad(t, P(cx - rx * w / 2 + dx * h / 2, cz - rz * w / 2 + dz * h / 2), P(cx + rx * w / 2 + dx * h / 2, cz + rz * w / 2 + dz * h / 2),
            P(cx - rx * w / 2 - dx * h / 2, cz - rz * w / 2 - dz * h / 2), P(cx + rx * w / 2 - dx * h / 2, cz + rz * w / 2 - dz * h / 2),
            new[] { u0, 0f }, new[] { u1, 0f }, new[] { u0, 1f }, new[] { u1, 1f }, alpha, false, 1f, 1f, 1f);
    }

    static void Ribbon(Canvas cv, Tex t, float ax, float az, float bx, float bz, float cx, float cz, float w0, float w1, out float ex, out float ez, out float edx, out float edz)
    {
        const int N = 28;
        float[] pl = null, pr = null; float pv = 0f;
        for (int i = 0; i <= N; i++)
        {
            float f = i / (float)N, u = 1f - f;
            float x = ax * u * u + bx * 2 * u * f + cx * f * f, z = az * u * u + bz * 2 * u * f + cz * f * f;
            float dx = (bx - ax) * 2 * u + (cx - bx) * 2 * f, dz = (bz - az) * 2 * u + (cz - bz) * 2 * f;
            float m = (float)Math.Sqrt(dx * dx + dz * dz); dx /= m; dz /= m;
            float half = (w0 + (w1 - w0) * f) * 0.5f, rx = dz * half, rz = -dx * half;
            float[] q0 = P(x - rx, z - rz), q1 = P(x + rx, z + rz);
            float v = 1f - f;
            if (pl != null) cv.Quad(t, pl, pr, q0, q1, new[] { 0f, pv }, new[] { 1f, pv }, new[] { 0f, v }, new[] { 1f, v }, 1f, false, 1f, 1f, 1f);
            pl = q0; pr = q1; pv = v;
        }
        ex = cx; ez = cz; edx = cx - bx; edz = cz - bz;
        float mm = (float)Math.Sqrt(edx * edx + edz * edz); edx /= mm; edz /= mm;
    }

    static void Rot(float dx, float dz, float deg, out float ox, out float oz)
    {
        // Quaternion.AngleAxis(deg, up) * v  (Unity: clockwise seen from above for positive angles)
        double a = deg * Math.PI / 180.0; float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
        ox = dx * c + dz * s; oz = -dx * s + dz * c;
    }

    static void Beast(Canvas cv, Tex shell, Tex head, Tex flesh, Tex hand, Tex tail, Tex disc, float px, float pz, float dx, float dz, bool sea, float real, float tuck)
    {
        float k = 0.95f, R = 17f * k;
        float sx = dz, sz = -dx;
        float sw = (float)Math.Sin(real * (sea ? 4.2f : 2.2f));
        float ex, ez, edx, edz;
        float tl = (sea ? 36f : 15f) * k * (1f - 0.7f * tuck);
        float t0x = px - dx * R * 0.75f, t0z = pz - dz * R * 0.75f;
        float t2x = t0x - dx * tl + sx * sw * (sea ? 7f : 2f) * k, t2z = t0z - dz * tl + sz * sw * (sea ? 7f : 2f) * k;
        float t1x = t0x - dx * tl * 0.5f - sx * sw * (sea ? 4f : 1f) * k, t1z = t0z - dz * tl * 0.5f - sz * sw * (sea ? 4f : 1f) * k;
        Ribbon(cv, flesh, t0x, t0z, t1x, t1z, t2x, t2z, 12f * k, 5f * k, out ex, out ez, out edx, out edz);
        if (sea) Quad(cv, tail, ex + edx * 13f * k, ez + edz * 13f * k, edx, edz, GodPaint.TailFinSize[0] * 0.8f * k, GodPaint.TailFinSize[1] * 0.8f * k, false, 1f);
        for (int i = 0; i < 4; i++)
        {
            bool front = i < 2; int side = i % 2 == 0 ? -1 : 1;
            float ox, oz; Rot(dx, dz, (front ? 52f : 128f) * side, out ox, out oz);
            float len = (front ? (sea ? 27f : 21f) : 15f) * k * (1f - 0.85f * tuck);
            float paddle = (float)Math.Sin(real * (sea ? 4.2f : 3f) + (front ? 0f : 3.14f) + (side > 0 ? 1.6f : 0f));
            float l0x = px + ox * R * 0.8f, l0z = pz + oz * R * 0.8f;
            float rx = sea ? ox * 0.45f - dx * 0.9f : ox + dx * 0.35f * paddle, rz = sea ? oz * 0.45f - dz * 0.9f : oz + dz * 0.35f * paddle;
            float m = (float)Math.Sqrt(rx * rx + rz * rz); rx /= m; rz /= m;
            Ribbon(cv, flesh, l0x, l0z, l0x + ox * len * 0.55f, l0z + oz * len * 0.55f, l0x + rx * len, l0z + rz * len, 11f * k, 7f * k, out ex, out ez, out edx, out edz);
            float hs = (front ? 17f : 12f) * k * (1f - 0.8f * tuck);
            Quad(cv, hand, ex + edx * hs * 0.32f, ez + edz * hs * 0.32f, edx, edz, hs, hs, side > 0, 1f);
        }
        float hx = px + dx * (R + 9f * k) - dx * 10f * k * tuck, hz = pz + dz * (R + 9f * k) - dz * 10f * k * tuck;
        Ribbon(cv, flesh, px + dx * R * 0.6f, pz + dz * R * 0.6f, px + dx * R, pz + dz * R, hx - dx * 4f * k, hz - dz * 4f * k, 15f * k, 12f * k, out ex, out ez, out edx, out edz);
        float sc = R / 32f;
        Quad(cv, shell, px, pz, -dx, -dz, GodPaint.ShellRect[2] * sc, GodPaint.ShellRect[3] * sc, false, 1f);
        float hsz = GodPaint.HeadRect[2] * 0.62f * k * (1f - 0.5f * tuck);
        Quad(cv, head, hx + dx * hsz * 0.12f, hz + dz * hsz * 0.12f, dx, dz, hsz, hsz, false, 1f);
    }

    // ---- icons: 256 x 256 with alpha, supersampled from a painting
    static void Icon(string path, FeederTex t, float turnDeg, float fit)
    {
        const int S = 256, SS = 4;
        using (var bmp = new Bitmap(S, S, PixelFormat.Format32bppArgb))
        {
            double a = turnDeg * Math.PI / 180.0; float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
            float aspect = t.W / (float)t.H, hw = aspect >= 1f ? fit : fit * aspect, hh = aspect >= 1f ? fit / aspect : fit;
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float r = 0, g = 0, b = 0, al = 0;
                    for (int sy = 0; sy < SS; sy++)
                        for (int sx = 0; sx < SS; sx++)
                        {
                            float u = ((x + (sx + 0.5f) / SS) / S) * 2f - 1f, v = 1f - ((y + (sy + 0.5f) / SS) / S) * 2f;
                            float ru = u * ca + v * sa, rv = -u * sa + v * ca;
                            float tu = (ru / hw + 1f) * 0.5f, tv = (rv / hh + 1f) * 0.5f;
                            if (tu < 0f || tu > 1f || tv < 0f || tv > 1f) continue;
                            int ix = Math.Min(t.W - 1, (int)(tu * t.W)), iy = Math.Min(t.H - 1, (int)(tv * t.H));
                            int k = (iy * t.W + ix) * 4;
                            float pa = t.Px[k + 3] / 255f;
                            r += t.Px[k] * pa; g += t.Px[k + 1] * pa; b += t.Px[k + 2] * pa; al += pa;
                        }
                    if (al <= 0.001f) { bmp.SetPixel(x, y, Color.FromArgb(0, 0, 0, 0)); continue; }
                    bmp.SetPixel(x, y, Color.FromArgb((int)Math.Min(255f, al / (SS * SS) * 255f), (int)Math.Min(255f, r / al), (int)Math.Min(255f, g / al), (int)Math.Min(255f, b / al)));
                }
            bmp.Save(path, ImageFormat.Png);
        }
    }

    static float Sm(float a, float b, float x) { float t = (x - a) / (b - a); t = t < 0 ? 0 : t > 1 ? 1 : t; return t * t * (3 - 2 * t); }
    static float Hash(int i, int s) { uint x = (uint)(i * 374761393 + s * 668265263); x = (x ^ (x >> 13)) * 1274126177u; return ((x ^ (x >> 16)) & 0xFFFFFF) / 16777216f; }

    // God's will: three sheets, the tie's silk round them, a wax seal with a nautilus pressed in it.
    static FeederTex Will()
    {
        int S = 1024;
        var o = new FeederTex { W = S, H = S, Px = new byte[S * S * 4] };
        for (int j = 0; j < S; j++)
            for (int i = 0; i < S; i++)
            {
                float u = (i + 0.5f) / S * 2f - 1f, v = (j + 0.5f) / S * 2f - 1f;      // v up
                float r = 0, g = 0, b = 0, a = 0;
                // soft shadow
                {
                    float d = Math.Max(Math.Abs(u - 0.04f) - 0.6f, Math.Abs(v + 0.05f) - 0.78f);
                    a = 0.2f * Sm(0.05f, -0.06f, d);
                }
                for (int sheet = 2; sheet >= 0; sheet--)
                {
                    double ang = (sheet == 0 ? 0.0 : sheet == 1 ? 0.07 : -0.05);
                    float ca = (float)Math.Cos(ang), sa = (float)Math.Sin(ang);
                    float x = u * ca + v * sa - sheet * 0.02f, y = -u * sa + v * ca + sheet * 0.015f;
                    float d = Math.Max(Math.Abs(x) - 0.58f, Math.Abs(y) - 0.76f);
                    float k = Sm(0.008f, -0.008f, d);
                    if (k <= 0f) continue;
                    float shade = 0.9f - 0.07f * sheet + 0.05f * (float)Math.Sin(y * 3.1f + x) - 0.12f * Sm(-0.03f, 0f, d);
                    float pr = 0.95f * shade, pg = 0.91f * shade, pb = 0.78f * shade;
                    if (sheet == 0)
                    {
                        // a heading, then lines of a tidy hand
                        float ink = 0f;
                        if (Math.Abs(y - 0.6f) < 0.03f && Math.Abs(x) < 0.34f) ink = 0.85f * (0.6f + 0.4f * (float)Math.Sin(x * 90f));
                        for (int ln = 0; ln < 9; ln++)
                        {
                            float ly = 0.46f - ln * 0.105f, end = 0.46f - 0.3f * Hash(ln, 3) * (ln % 3 == 2 ? 1f : 0.2f);
                            if (ly < -0.1f && ly > -0.42f) continue;                    // under the ribbon and seal
                            float wob = 0.006f * (float)Math.Sin(x * 60f + ln);
                            if (Math.Abs(y - ly - wob) < 0.011f && x > -0.46f && x < end) ink = Math.Max(ink, 0.55f + 0.35f * (float)Math.Sin(x * 140f + ln * 2f));
                        }
                        // a signature
                        float sgx = x - 0.12f, sgy = y + 0.6f;
                        if (sgx > 0f && sgx < 0.36f && Math.Abs(sgy - 0.045f * (float)Math.Sin(sgx * 40f) * (1f - sgx * 2f)) < 0.012f) ink = 0.9f;
                        pr = pr * (1f - ink) + 0.12f * ink; pg = pg * (1f - ink) + 0.1f * ink; pb = pb * (1f - ink) + 0.16f * ink;
                    }
                    r = r * (1f - k) + pr * k; g = g * (1f - k) + pg * k; b = b * (1f - k) + pb * k; a = Math.Max(a, k);
                }
                // the silk band: red with gold stripes
                {
                    float d = Math.Max(Math.Abs(v + 0.27f) - 0.085f, Math.Abs(u) - 0.62f);
                    float k = Sm(0.006f, -0.006f, d);
                    if (k > 0f)
                    {
                        float st = (u * 1.4f + v * 2.6f) * 6f; st -= (float)Math.Floor(st);
                        float gold = Sm(0.42f, 0.46f, st) * Sm(0.58f, 0.54f, st);
                        float sh = 0.85f + 0.2f * (float)Math.Cos((v + 0.27f) / 0.085f * 1.4f);
                        float pr = (0.62f * (1f - gold) + 0.86f * gold) * sh, pg = (0.07f * (1f - gold) + 0.66f * gold) * sh, pb = (0.09f * (1f - gold) + 0.22f * gold) * sh;
                        r = r * (1f - k) + pr * k; g = g * (1f - k) + pg * k; b = b * (1f - k) + pb * k; a = Math.Max(a, k);
                    }
                }
                // the seal
                {
                    float sx = u - 0.2f, sy = v + 0.27f, rr = (float)Math.Sqrt(sx * sx + sy * sy), th = (float)Math.Atan2(sy, sx);
                    float edge = 0.215f + 0.012f * (float)Math.Sin(th * 7f) + 0.008f * (float)Math.Sin(th * 13f + 1f);
                    float k = Sm(edge + 0.006f, edge - 0.006f, rr);
                    if (k > 0f)
                    {
                        float dome = (float)Math.Sqrt(Math.Max(0f, 1f - Math.Pow(rr / edge, 2)));
                        float rim = Sm(0.13f, 0.155f, rr) * Sm(0.19f, 0.165f, rr);
                        float spiral = (float)(Math.Log(Math.Max(0.004, rr) / 0.012) / 0.32) - th; spiral -= (float)(Math.Round(spiral / 6.2832) * 6.2832);
                        float press = (float)Math.Exp(-spiral * spiral / 0.08f) * Sm(0.14f, 0.12f, rr) * Sm(0.01f, 0.03f, rr);
                        float lit = 0.62f + 0.5f * dome * (0.6f + 0.4f * (float)Math.Cos(th - 2.2f)) - 0.28f * press + 0.18f * rim + 0.25f * (float)Math.Pow(Math.Max(0f, (float)Math.Cos(th - 2.3f)), 6) * Sm(0.2f, 0.12f, rr);
                        float pr = 0.72f * lit, pg = 0.08f * lit, pb = 0.09f * lit;
                        r = r * (1f - k) + pr * k; g = g * (1f - k) + pg * k; b = b * (1f - k) + pb * k; a = Math.Max(a, k);
                    }
                }
                int q = (j * S + i) * 4;
                o.Px[q] = (byte)(Math.Max(0f, Math.Min(1f, r)) * 255f); o.Px[q + 1] = (byte)(Math.Max(0f, Math.Min(1f, g)) * 255f);
                o.Px[q + 2] = (byte)(Math.Max(0f, Math.Min(1f, b)) * 255f); o.Px[q + 3] = (byte)(Math.Max(0f, Math.Min(1f, a)) * 255f);
            }
        return o;
    }

    public static void Main(string[] a)
    {
        FeederTex shellT = GodPaint.Shell(), watchT = GodPaint.Watch();
        Tex shell = T(shellT), mad = T(GodPaint.Head(GodPaint.Mad)), flesh = T(GodPaint.Flesh()), hand = T(GodPaint.Hand(false)), tail = T(GodPaint.TailFin()), disc = T(GodPaint.Disc());
        {
            X0 = 0f; Z0 = 110f;
            var cv = new Canvas((int)(240 * ppc), (int)(110 * ppc), 0.19f, 0.29f, 0.34f);
            for (int y = 0; y < cv.H; y++) for (int x = cv.W / 2; x < cv.W; x++) { int i = y * cv.W + x; cv.R[i] = 0.5f; cv.G[i] = 0.46f; cv.B[i] = 0.35f; }
            Beast(cv, shell, mad, flesh, hand, tail, disc, 62f, 62f, 0.35f, -0.94f, true, 0.4f, 0f);
            Beast(cv, shell, mad, flesh, hand, tail, disc, 160f, 76f, -0.3f, -0.95f, false, 0.4f, 0f);
            Beast(cv, shell, mad, flesh, hand, tail, disc, 212f, 30f, 1f, 0.1f, false, 0.4f, 1f);
            cv.Save(a[0] + "/god_beast.png", 2);
        }
        if (a.Length > 1)
        {
            Icon(a[1] + "/NautilusHorn.png", shellT, 28f, 0.94f);
            Icon(a[1] + "/GodWatch.png", watchT, -24f, 0.96f);
            Icon(a[1] + "/GodsWill.png", Will(), -9f, 1.0f);
        }
    }
}
