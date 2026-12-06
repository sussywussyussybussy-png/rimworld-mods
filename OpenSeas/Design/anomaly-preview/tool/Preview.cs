// Composes the whale from its textures the way LeviathanDrawer does (strip mesh + quads), onto a sea-coloured canvas.
using System;
using System.Drawing;
using System.Drawing.Imaging;

public class Tex { public int W, H; public byte[] Px; }     // RGBA, row 0 = bottom

public class ArtSet
{
    public Tex body, open, dark, fin, finL, finDark, finDarkL, fluke, flukeDark, glow, foam;
    public Func<float, float> widthAt, meshWidthAt;      // hull width at s; the strip mesh width (defaults to the hull)
}

public class Canvas
{
    public int W, H; public float[] R, G, B;
    public Canvas(int w, int h, float r, float g, float b)
    {
        W = w; H = h; R = new float[w * h]; G = new float[w * h]; B = new float[w * h];
        for (int i = 0; i < w * h; i++) { R[i] = r; G[i] = g; B[i] = b; }
    }
    static void Sample(Tex t, float u, float v, out float r, out float g, out float b, out float a)
    {
        float x = u * (t.W - 1), y = v * (t.H - 1);
        if (x < 0) x = 0; if (y < 0) y = 0; if (x > t.W - 1) x = t.W - 1; if (y > t.H - 1) y = t.H - 1;
        int x0 = (int)x, y0 = (int)y, x1 = Math.Min(x0 + 1, t.W - 1), y1 = Math.Min(y0 + 1, t.H - 1);
        float fx = x - x0, fy = y - y0;
        r = g = b = a = 0f;
        for (int k = 0; k < 4; k++)
        {
            int xx = (k & 1) == 0 ? x0 : x1, yy = (k & 2) == 0 ? y0 : y1;
            float w = ((k & 1) == 0 ? 1 - fx : fx) * ((k & 2) == 0 ? 1 - fy : fy);
            int i = (yy * t.W + xx) * 4;
            float pa = t.Px[i + 3] / 255f;
            r += t.Px[i] / 255f * pa * w; g += t.Px[i + 1] / 255f * pa * w; b += t.Px[i + 2] / 255f * pa * w; a += pa * w;
        }
        if (a > 0.0001f) { r /= a; g /= a; b /= a; }
    }
    // Screen-space triangle with uv; additive = glow.
    public void Tri(Tex t, float[] p, float[] uv, float alpha, bool additive, float tr, float tg, float tb)
    {
        float minx = Math.Min(p[0], Math.Min(p[2], p[4])), maxx = Math.Max(p[0], Math.Max(p[2], p[4]));
        float miny = Math.Min(p[1], Math.Min(p[3], p[5])), maxy = Math.Max(p[1], Math.Max(p[3], p[5]));
        int x0 = Math.Max(0, (int)minx), x1 = Math.Min(W - 1, (int)maxx + 1), y0 = Math.Max(0, (int)miny), y1 = Math.Min(H - 1, (int)maxy + 1);
        float den = (p[3] - p[5]) * (p[0] - p[4]) + (p[4] - p[2]) * (p[1] - p[5]);
        if (Math.Abs(den) < 1e-6f) return;
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                float l0 = ((p[3] - p[5]) * (px - p[4]) + (p[4] - p[2]) * (py - p[5])) / den;
                float l1 = ((p[5] - p[1]) * (px - p[4]) + (p[0] - p[4]) * (py - p[5])) / den;
                float l2 = 1f - l0 - l1;
                if (l0 < -0.0005f || l1 < -0.0005f || l2 < -0.0005f) continue;
                float u = l0 * uv[0] + l1 * uv[2] + l2 * uv[4], v = l0 * uv[1] + l1 * uv[3] + l2 * uv[5];
                float r, g, b, a;
                Sample(t, u, v, out r, out g, out b, out a);
                a *= alpha;
                int i = y * W + x;
                if (additive) { R[i] += r * tr * a; G[i] += g * tg * a; B[i] += b * tb * a; }
                else { R[i] += (r * tr - R[i]) * a; G[i] += (g * tg - G[i]) * a; B[i] += (b * tb - B[i]) * a; }
            }
    }
    public void Quad(Tex t, float[] a, float[] b, float[] c, float[] d, float[] ua, float[] ub, float[] uc, float[] ud, float alpha, bool add, float tr, float tg, float tb)
    {
        Tri(t, new[] { a[0], a[1], b[0], b[1], c[0], c[1] }, new[] { ua[0], ua[1], ub[0], ub[1], uc[0], uc[1] }, alpha, add, tr, tg, tb);
        Tri(t, new[] { b[0], b[1], d[0], d[1], c[0], c[1] }, new[] { ub[0], ub[1], ud[0], ud[1], uc[0], uc[1] }, alpha, add, tr, tg, tb);
    }
    public void Save(string path, int down)
    {
        int w = W / down, h = H / down;
        using (var bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb))
        {
            var data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            byte[] row = new byte[data.Stride * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float r = 0, g = 0, b = 0;
                    for (int dy = 0; dy < down; dy++) for (int dx = 0; dx < down; dx++) { int i = (y * down + dy) * W + x * down + dx; r += R[i]; g += G[i]; b += B[i]; }
                    float k = 255f / (down * down);
                    int o = y * data.Stride + x * 3;
                    row[o] = (byte)Math.Max(0, Math.Min(255, b * k)); row[o + 1] = (byte)Math.Max(0, Math.Min(255, g * k)); row[o + 2] = (byte)Math.Max(0, Math.Min(255, r * k));
                }
            System.Runtime.InteropServices.Marshal.Copy(row, 0, data.Scan0, row.Length);
            bmp.UnlockBits(data);
            bmp.Save(path, ImageFormat.Png);
        }
    }
}

public class Scene
{
    public const float Snout = -1.6f, BodyLength = 20f;
    public ArtSet art; public Canvas cv; public float ppc; public float ox, oy;   // world (0,0) = the head point at canvas (ox, oy); +z up
    public float curve, jaw;
    public float finLen = 7f, finWid = 2.6f, finAngle = 122f, finRoot = 6.4f, finInset = 0.6f, flukeSpan = 10f, flukeDepth = 3.8f;
    public float foamWidth = 1.18f;
    // spine: s cells behind the head point -> world pos + tangent (pointing forward)
    public void Spine(float s, out float x, out float z, out float tx, out float tz)
    {
        x = curve * (float)Math.Sin(s * 0.16f) * 2.2f; z = -s;
        float dx = curve * (float)Math.Cos(s * 0.16f) * 2.2f * 0.16f, dz = -1f;
        float m = (float)Math.Sqrt(dx * dx + dz * dz);
        tx = -dx / m; tz = -dz / m;
    }
    float[] P(float x, float z) { return new[] { ox + x * ppc, oy - z * ppc }; }
    static float S(float a, float b, float x) { float t = (x - a) / (b - a); t = t < 0 ? 0 : t > 1 ? 1 : t; return t * t * (3 - 2 * t); }
    public float fade;      // the last cells of the strip fade out (vertex alpha)
    public void Body(Tex t, float s0, float s1, float alpha, float widthMul = 1f, bool add = false, float tr = 1f, float tg = 1f, float tb = 1f)
    {
        const int N = 96;
        float total = BodyLength - Snout;
        float[] pl = null, pr = null; float pv = 0, pa = 1f;
        for (int i = 0; i < N; i++)
        {
            float ft = i / (float)(N - 1);
            float s = s0 + (s1 - s0) * (ft * ft * 0.35f + ft * 0.65f);
            float x, z, tx, tz; Spine(s, out x, out z, out tx, out tz);
            float sx = -tz, sz = tx;
            float gape = jaw * S(4.6f, -0.4f, s);
            float adv = jaw * 1.3f * S(2.2f, -1.6f, s);
            x += tx * adv; z += tz * adv;
            float w = (art.meshWidthAt ?? art.widthAt)(s) * 0.5f * (1f + 0.5f * gape) * widthMul;
            float[] a = P(x - sx * w, z - sz * w), b = P(x + sx * w, z + sz * w);
            float vv = 1f - (s - Snout) / total;
            float va = fade > 0f ? Math.Max(0f, Math.Min(1f, (s1 - s) / fade)) : 1f;
            if (pl != null) cv.Quad(t, pl, pr, a, b, new[] { 0f, pv }, new[] { 1f, pv }, new[] { 0f, vv }, new[] { 1f, vv }, alpha * (pa + va) * 0.5f, add, tr, tg, tb);
            pa = va;
            pl = a; pr = b; pv = vv;
        }
    }
    // LeviathanDrawer.DrawQuad: centred at pos, facing forward (v along it), across x along
    public void Quad(Tex t, float px, float pz, float fx, float fz, float across, float along, float alpha)
    {
        float m = (float)Math.Sqrt(fx * fx + fz * fz); fx /= m; fz /= m;
        float rx = fz, rz = -fx;                                   // right of forward
        float hx = rx * across * 0.5f, hz = rz * across * 0.5f, ax = fx * along * 0.5f, az = fz * along * 0.5f;
        cv.Quad(t, P(px - hx - ax, pz - hz - az), P(px + hx - ax, pz + hz - az), P(px - hx + ax, pz - hz + az), P(px + hx + ax, pz + hz + az),
            new[] { 0f, 0f }, new[] { 1f, 0f }, new[] { 0f, 1f }, new[] { 1f, 1f }, alpha, false, 1f, 1f, 1f);
    }
    static void Rot(float fx, float fz, float deg, out float rx, out float rz)
    {   // Quaternion.AngleAxis(deg, up) * v: clockwise seen from above for positive angles
        double a = deg * Math.PI / 180.0; float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
        rx = fx * c + fz * s; rz = -fx * s + fz * c;
    }
    public void Fins(bool up, float flap)
    {
        float s = finRoot, x, z, tx, tz; Spine(s, out x, out z, out tx, out tz);
        float sx = -tz, sz = tx; float half = art.widthAt(s) * 0.5f - finInset;
        for (int k = -1; k <= 1; k += 2)
        {
            float ang = (finAngle + flap * 9f) * k, dx, dz; Rot(tx, tz, -ang, out dx, out dz);
            float bx = x + sx * half * k, bz = z + sz * half * k;
            Tex t = k > 0 ? (up ? art.finL : art.finDarkL) : (up ? art.fin : art.finDark);
            Quad(t, bx + dx * finLen * 0.5f, bz + dz * finLen * 0.5f, dx, dz, finWid, finLen, 1f);
        }
    }
    public void Flukes(bool up)
    {
        float x, z, tx, tz; Spine(BodyLength - 0.3f, out x, out z, out tx, out tz);
        float dx = -tx, dz = -tz;
        Quad(up ? art.fluke : art.flukeDark, x + dx * (flukeDepth * 0.5f - 0.3f), z + dz * (flukeDepth * 0.5f - 0.3f), dx, dz, flukeSpan, flukeDepth, 1f);
    }
    // the whale as the drawer composes it: surfaceLen = how much of it is out of the water
    public void Whale(float surfaceLen, bool tailUp, float darkAlpha, float rage)
    {
        bool finsUp = surfaceLen > finRoot + 1f;
        Fins(false, 0.3f); Flukes(false);
        Body(art.dark, Snout, BodyLength, darkAlpha);
        float brightEnd = Math.Min(BodyLength, surfaceLen);
        fade = surfaceLen >= BodyLength + 1f ? 0f : 2.4f;
        if (art.foam != null) Body(art.foam, Snout, brightEnd, 0.85f);
        if (finsUp) Fins(true, 0.3f);
        if (tailUp) Flukes(true);
        Body(art.body, Snout, brightEnd, 1f);
        if (jaw > 0.01f && art.open != null) Body(art.open, Snout, brightEnd, Math.Min(1f, jaw * 1.4f));
        if (rage > 0.01f && art.glow != null) Body(art.glow, Snout, brightEnd, rage, 1f, true, 1f, 1f, 1f);
        fade = 0f;
    }
}
