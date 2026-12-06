// Writes the spreads' and the Witnessed's pictures (Source\ArtGen\SpreadAnomalies.cs) as PNGs, and two sheets that put
// them together the way the game does (Source\Tides\SpreadBody.cs and the species' own drawing: a blot of oil to a
// tile, every fish for itself, tentacles bent along ribbons), over water, with the tiles ruled in.
//   spread.exe <Spread texture folder> <Big texture folder> <Tides texture folder> <batch3 sheet.png> <batch4 sheet.png>
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using OpenSeas;

public static class SpreadMain
{
    const int P = 40;                               // pixels to the cell
    static Graphics g;
    static float ox, oy;                            // where the panel's (0, 0) is on the sheet
    static readonly Dictionary<string, Bitmap> pics = new Dictionary<string, Bitmap>();
    static string spreadDir, bigDir, tidesDir;

    static void Save(FeederTex t, string path)
    {
        using (var bmp = new Bitmap(t.W, t.H, PixelFormat.Format32bppArgb))
        {
            BitmapData d = bmp.LockBits(new Rectangle(0, 0, t.W, t.H), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            byte[] row = new byte[t.W * 4];
            for (int y = 0; y < t.H; y++)
            {
                int src = (t.H - 1 - y) * t.W * 4;                  // row 0 of the painting is its bottom
                for (int x = 0; x < t.W; x++) { row[x * 4] = t.Px[src + x * 4 + 2]; row[x * 4 + 1] = t.Px[src + x * 4 + 1]; row[x * 4 + 2] = t.Px[src + x * 4]; row[x * 4 + 3] = t.Px[src + x * 4 + 3]; }
                Marshal.Copy(row, 0, new IntPtr(d.Scan0.ToInt64() + (long)y * d.Stride), row.Length);
            }
            bmp.UnlockBits(d);
            bmp.Save(path, ImageFormat.Png);
        }
    }

    static Bitmap Pic(string path)
    {
        Bitmap b;
        if (pics.TryGetValue(path, out b)) return b;
        if (!File.Exists(path)) { pics[path] = null; return null; }
        using (var raw = (Bitmap)Image.FromFile(path)) b = new Bitmap(raw);
        pics[path] = b;
        return b;
    }
    static Bitmap Spread(string n) { return Pic(Path.Combine(spreadDir, n + ".png")); }
    static Bitmap Big(string n) { return Pic(Path.Combine(bigDir, n + ".png")); }
    static Bitmap Tides(string n) { return Pic(Path.Combine(tidesDir, n + ".png")); }

    // ------------------------------------------------------------------ drawing, in cells (x east, z north)
    static PointF Pt(float x, float z) { return new PointF(ox + x * P, oy - z * P); }

    static void Para(Bitmap pic, float alpha, bool tint, Color tc, PointF ul, PointF ur, PointF ll, RectangleF src)
    {
        if (pic == null || alpha <= 0.004f) return;
        using (var ia = new ImageAttributes())
        {
            var cm = new ColorMatrix();
            if (tint)
            {
                cm.Matrix00 = 0f; cm.Matrix11 = 0f; cm.Matrix22 = 0f;
                cm.Matrix40 = tc.R / 255f; cm.Matrix41 = tc.G / 255f; cm.Matrix42 = tc.B / 255f;
                cm.Matrix33 = alpha * tc.A / 255f;
            }
            else cm.Matrix33 = alpha;
            ia.SetColorMatrix(cm);
            ia.SetWrapMode(WrapMode.TileFlipXY);
            g.DrawImage(pic, new[] { ul, ur, ll }, src, GraphicsUnit.Pixel, ia);
        }
    }

    // a picture w by h cells, its middle at (x, z), turned `angle` degrees clockwise (as Unity turns about "up")
    static void Quad(Bitmap pic, float alpha, float x, float z, float angle, float w, float h) { Quad(pic, alpha, false, Color.White, x, z, angle, w, h); }
    static void Quad(Bitmap pic, float alpha, bool tint, Color tc, float x, float z, float angle, float w, float h)
    {
        if (pic == null) return;
        float a = angle * 0.0174533f, c = (float)Math.Cos(a), s = (float)Math.Sin(a);
        float hw = w * 0.5f, hh = h * 0.5f;
        // local (lx, lz) -> world (lx c + lz s, -lx s + lz c)
        PointF ul = Pt(x + (-hw * c + hh * s), z + (hw * s + hh * c));
        PointF ur = Pt(x + (hw * c + hh * s), z + (-hw * s + hh * c));
        PointF ll = Pt(x + (-hw * c - hh * s), z + (hw * s - hh * c));
        Para(pic, alpha, tint, tc, ul, ur, ll, new RectangleF(0, 0, pic.Width, pic.Height));
    }

    // a strip bent along points (TideRibbon): the picture's top at the first of them
    static void Ribbon(Bitmap pic, float alpha, float[] px, float[] pz, float[] half)
    {
        if (pic == null) return;
        int n = px.Length;
        float[] lx = new float[n], lz = new float[n], rx = new float[n], rz = new float[n];
        for (int i = 0; i < n; i++)
        {
            int a = Math.Max(0, i - 1), b = Math.Min(n - 1, i + 1);
            float tx = px[b] - px[a], tz = pz[b] - pz[a], m = (float)Math.Sqrt(tx * tx + tz * tz);
            if (m < 1e-5f) { tx = 0f; tz = 1f; } else { tx /= m; tz /= m; }
            float sx = tz, sz = -tx;
            lx[i] = px[i] - sx * half[i]; lz[i] = pz[i] - sz * half[i];
            rx[i] = px[i] + sx * half[i]; rz[i] = pz[i] + sz * half[i];
        }
        for (int i = 0; i < n - 1; i++)
        {
            float v0 = i / (float)(n - 1) * pic.Height, v1 = (i + 1) / (float)(n - 1) * pic.Height;
            // (a parallelogram to a piece: near enough, the pieces are short)
            float w0x = rx[i] - lx[i], w0z = rz[i] - lz[i], w1x = rx[i + 1] - lx[i + 1], w1z = rz[i + 1] - lz[i + 1];
            float mx0 = (lx[i] + rx[i]) * 0.5f, mz0 = (lz[i] + rz[i]) * 0.5f, mx1 = (lx[i + 1] + rx[i + 1]) * 0.5f, mz1 = (lz[i + 1] + rz[i + 1]) * 0.5f;
            float wx = (w0x + w1x) * 0.25f, wz = (w0z + w1z) * 0.25f;
            float ex = (mx1 - mx0) * 0.06f, ez = (mz1 - mz0) * 0.06f;        // a little overlap, to hide the joins
            Para(pic, alpha, false, Color.White, Pt(mx0 - wx - ex, mz0 - wz - ez), Pt(mx0 + wx - ex, mz0 + wz - ez), Pt(mx1 - wx + ex, mz1 - wz + ez), new RectangleF(0, v0, pic.Width, v1 - v0));
        }
    }

    // TideLife.Rings
    static void Rings(float x, float z, float size, float time, float strength)
    {
        for (int k = 0; k < 2; k++)
        {
            float f = (time * 0.42f + k * 0.5f) % 1f;
            float a = strength * (float)Math.Sin(f * 3.1416f) * (1f - 0.5f * f);
            float w = size * (0.35f + 0.65f * f);
            Quad(Spread("Ripple"), a, x, z, 0f, w, w * 0.8f);
        }
    }

    // ------------------------------------------------------------------ SpreadBody.Grow
    struct C { public int x, z; public C(int x, int z) { this.x = x; this.z = z; } }
    static float Hash(int x, int z)
    {
        unchecked
        {
            uint h = (uint)(x * 374761393 + z * 668265263);
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (h & 0xffff) / 65535f;
        }
    }
    static float Noise(float x, float z)
    {
        int x0 = (int)Math.Floor(x), z0 = (int)Math.Floor(z);
        float fx = x - x0, fz = z - z0;
        fx = fx * fx * (3f - 2f * fx); fz = fz * fz * (3f - 2f * fz);
        float a = Hash(x0, z0), b = Hash(x0 + 1, z0), c = Hash(x0, z0 + 1), d = Hash(x0 + 1, z0 + 1);
        float ab = a + (b - a) * fx, cd = c + (d - c) * fx;
        return ab + (cd - ab) * fz;
    }
    static List<C> Grow(int cx, int cz, int n, float ragged, int seed, Func<int, int, bool> ok)
    {
        var into = new List<C>(); var frontier = new List<C>(); var cost = new List<float>(); var seen = new HashSet<long>();
        int[] dx = { 0, 1, 0, -1 }, dz = { 1, 0, -1, 0 };
        into.Add(new C(cx, cz)); seen.Add(cx * 100000L + cz);
        C last = new C(cx, cz);
        float oxx = (seed % 97) * 0.61f, ozz = (seed % 89) * 0.47f;
        while (into.Count < n)
        {
            for (int k = 0; k < 4; k++)
            {
                C c = new C(last.x + dx[k], last.z + dz[k]);
                if (!seen.Add(c.x * 100000L + c.z)) continue;
                if (!ok(c.x, c.z)) continue;
                frontier.Add(c);
                cost.Add((float)Math.Sqrt((c.x - cx) * (c.x - cx) + (c.z - cz) * (c.z - cz)) + ragged * Noise(c.x * 0.37f + oxx, c.z * 0.37f + ozz));
            }
            if (frontier.Count == 0) break;
            int best = 0;
            for (int i = 1; i < frontier.Count; i++) if (cost[i] < cost[best]) best = i;
            last = frontier[best];
            into.Add(last);
            frontier.RemoveAt(best); cost.RemoveAt(best);
        }
        return into;
    }
    static List<C> Held(int n, float ragged, int seed, int side)
    {
        int room = side <= 3 ? side * side : side * side - 12, half = side / 2;
        return Grow(0, 0, Math.Min(n, room), ragged, seed, delegate(int x, int z) { return Math.Abs(x) <= half && Math.Abs(z) <= half; });
    }

    // ------------------------------------------------------------------ the sheet's furniture
    static readonly Color Water = Color.FromArgb(52, 86, 98), Deck = Color.FromArgb(92, 88, 80), Sand = Color.FromArgb(150, 138, 104);
    static float cursorX, rowTop, rowCells;

    // A panel w cells wide in the current row; (0, 0) is the middle of its middle cell.
    static void Panel(float w, string caption, Color ground)
    {
        float left = cursorX, top = rowTop + 22f;
        using (var b = new SolidBrush(ground)) g.FillRectangle(b, left, top, w * P, rowCells * P);
        ox = left + (float)Math.Floor(w * 0.5f) * P + P * 0.5f; oy = top + (float)Math.Floor(rowCells * 0.5f) * P + P * 0.5f;
        using (var pen = new Pen(Color.FromArgb(20, 255, 255, 255)))
        {
            for (int i = 0; i <= (int)w; i++) g.DrawLine(pen, left + i * P, top, left + i * P, top + rowCells * P);
            for (int j = 0; j <= (int)rowCells; j++) g.DrawLine(pen, left, top + j * P, left + w * P, top + j * P);
        }
        using (var f = new Font("Segoe UI", 9f))
        using (var br = new SolidBrush(Color.FromArgb(225, 232, 236)))
            g.DrawString(caption, f, br, left + 2, rowTop + 3);
        g.SetClip(new RectangleF(left, top, w * P, rowCells * P));
        cursorX += w * P + 14f;
    }
    static void EndPanel() { g.ResetClip(); }

    // the outline of the tiles a body covers
    static void Outline(List<C> cells)
    {
        var set = new HashSet<long>();
        foreach (C c in cells) set.Add(c.x * 100000L + c.z);
        using (var pen = new Pen(Color.FromArgb(120, 240, 244, 220), 1.4f))
        {
            pen.DashStyle = DashStyle.Dash;
            foreach (C c in cells)
            {
                PointF a = Pt(c.x - 0.5f, c.z + 0.5f);          // its top left corner
                if (!set.Contains(c.x * 100000L + c.z + 1)) g.DrawLine(pen, a.X, a.Y, a.X + P, a.Y);
                if (!set.Contains(c.x * 100000L + c.z - 1)) g.DrawLine(pen, a.X, a.Y + P, a.X + P, a.Y + P);
                if (!set.Contains((c.x - 1) * 100000L + c.z)) g.DrawLine(pen, a.X, a.Y, a.X, a.Y + P);
                if (!set.Contains((c.x + 1) * 100000L + c.z)) g.DrawLine(pen, a.X + P, a.Y, a.X + P, a.Y + P);
            }
        }
    }
    static List<C> Square(int n)
    {
        var l = new List<C>();
        for (int dx = -(n - 1) / 2; dx <= n / 2; dx++) for (int dz = -(n - 1) / 2; dz <= n / 2; dz++) l.Add(new C(dx, dz));
        return l;
    }

    // a holding platform (side 3) or a great vault (side 7), from above
    static void Platform(int side)
    {
        PointF a = Pt(-side * 0.5f, side * 0.5f);
        using (var b = new SolidBrush(Color.FromArgb(58, 62, 68))) g.FillRectangle(b, a.X, a.Y, side * P, side * P);
        using (var b = new SolidBrush(Color.FromArgb(74, 79, 86))) g.FillRectangle(b, a.X + 5, a.Y + 5, side * P - 10, side * P - 10);
        using (var pen = new Pen(Color.FromArgb(30, 32, 36), 2f)) g.DrawRectangle(pen, a.X, a.Y, side * P, side * P);
        using (var b = new SolidBrush(Color.FromArgb(150, 140, 96)))
            for (int k = 0; k < 4; k++) g.FillEllipse(b, a.X + ((k & 1) == 0 ? 4 : side * P - 14), a.Y + ((k & 2) == 0 ? 4 : side * P - 14), 10, 10);
    }

    // somebody, for scale: a colonist is about this big
    static void Person(float x, float z)
    {
        PointF p = Pt(x, z);
        using (var b = new SolidBrush(Color.FromArgb(205, 172, 140))) g.FillEllipse(b, p.X - 9, p.Y - 20, 18, 18);
        using (var b = new SolidBrush(Color.FromArgb(120, 96, 70))) g.FillEllipse(b, p.X - 12, p.Y - 6, 24, 20);
    }

    // ------------------------------------------------------------------ the Slick (Species\Slick.cs, DrawSpread)
    static int CellHash(int x, int z) { unchecked { return ((x * 73856093) ^ (z * 19349663)) & 0x7fffffff; } }

    static void Slick(List<C> cells, float t, int hands, bool held)
    {
        int n = cells.Count;
        for (int i = 0; i < n; i++)
        {
            C p = cells[i];
            int h = CellHash(p.x + 31, p.z + 57);
            float breathe = 1f + 0.05f * (float)Math.Sin(t * 0.8f + (h % 31));
            float qx = p.x + 0.12f * (float)Math.Sin(t * 0.31f + (h % 17)), qz = p.z + 0.12f * (float)Math.Cos(t * 0.27f + (h % 23));
            Quad(Spread((h & 1) == 0 ? "Oil_A" : "Oil_B"), 1f, qx, qz, (h % 360) + t * ((h & 2) == 0 ? 2.5f : -2f), 2.25f * breathe, 2.25f * breathe);
        }
        for (int i = 0; i < n; i++)
        {
            C p = cells[i];
            int h = CellHash(p.x + 31, p.z + 57);
            if (h % 3 == 0) Quad(Spread("Oil_Sheen"), 0.6f, p.x, p.z, (h % 180) - t * 5f, 2.5f, 2.5f);
        }
        Quad(Spread("Slick_Face"), 0.4f, cells[0].x, cells[0].z, 0f, 1.5f, 1.5f);
        for (int k = 0; k < hands; k++)
        {
            // (the game picks a tile and a moment for each; here: three tiles, one hand full up, the next two on their way)
            C at = cells[(5 + k * 7) % n];
            float up = k == 0 ? 1f : k == 1 ? 0.75f : 0.45f;
            float ang = ((k * 101 + 53) % 70) - 35f;
            Rings(at.x, at.z - 0.2f, 1.5f, t * 1.3f + k, 0.5f * up);
            Quad(Spread("Slick_Hand"), up, at.x, at.z + 0.28f * up - 0.1f, ang, 1.3f * (0.75f + 0.25f * up), 1.3f * (0.55f + 0.45f * up));
        }
    }

    // ------------------------------------------------------------------ the Heralds (Species\Heralds.cs, DrawSpread)
    static void Shoal(List<C> cells, int n, float t0, bool looking, float lookX, float lookZ, bool scatter)
    {
        int m = cells.Count;
        float[] px = new float[n], pz = new float[n], vx = new float[n], vz = new float[n], ang = new float[n];
        bool placed = false;
        const float dt = 1f / 60f;
        float top = scatter ? 6.5f : 2.6f;
        for (int frame = 0; frame < 720; frame++)
        {
            float t = t0 + frame * dt;
            bool stop = looking && frame > 690;
            for (int i = 0; i < n; i++)
            {
                float period = 2.2f + (i % 5) * 0.7f, tt = t + i * 1.37f;
                int turn = (int)Math.Floor(tt / period), pick;
                unchecked { pick = (int)(((uint)(turn * 2654435761u) + (uint)(i * 40503)) % (uint)m); }
                float tx = cells[pick].x + 0.38f * (float)Math.Sin(t * 1.7f + i * 2.1f), tz = cells[pick].z + 0.38f * (float)Math.Cos(t * 1.3f + i * 1.3f);
                if (!placed) { px[i] = tx; pz[i] = tz; ang[i] = (i * 47) % 360; }
                if (stop) { vx[i] *= 0.8f; vz[i] *= 0.8f; }
                else
                {
                    float ax = (tx - px[i]) * 3.2f, az = (tz - pz[i]) * 3.2f;
                    for (int j = 0; j < n; j++)
                    {
                        if (j == i) continue;
                        float ddx = px[i] - px[j], ddz = pz[i] - pz[j], q = ddx * ddx + ddz * ddz;
                        if (q < 0.16f && q > 1e-5f) { ax += ddx * (0.3f / q); az += ddz * (0.3f / q); }
                    }
                    if (scatter && frame > 660)
                    {
                        float awx = px[i] - cells[0].x, awz = pz[i] - cells[0].z, am = (float)Math.Sqrt(awx * awx + awz * awz);
                        if (am > 0.1f) { ax += awx / am * 7f; az += awz / am * 7f; }
                    }
                    vx[i] += ax * dt; vz[i] += az * dt;
                    float damp = Math.Max(0f, 1f - 2.2f * dt);
                    vx[i] *= damp; vz[i] *= damp;
                    float sp = (float)Math.Sqrt(vx[i] * vx[i] + vz[i] * vz[i]);
                    if (sp > top) { vx[i] *= top / sp; vz[i] *= top / sp; }
                }
                px[i] += vx[i] * dt; pz[i] += vz[i] * dt;
                float speed = (float)Math.Sqrt(vx[i] * vx[i] + vz[i] * vz[i]);
                float want = ang[i];
                if (stop) want = (float)(Math.Atan2(lookX - px[i], lookZ - pz[i]) * 57.29578);
                else if (speed > 0.12f) want = (float)(Math.Atan2(vx[i], vz[i]) * 57.29578);
                float da = ((want - ang[i]) % 360f + 540f) % 360f - 180f, step = dt * 480f;
                ang[i] += Math.Max(-step, Math.Min(step, da));
            }
            placed = true;
        }
        float tEnd = t0 + 12f;
        Color shadow = Color.FromArgb(77, 0, 5, 13);
        for (int i = 0; i < n; i++)
        {
            float size = 0.85f + 0.3f * ((i * 7) % 5) / 4f;
            Quad(Spread("Herald_A"), 1f, true, shadow, px[i] + 0.07f, pz[i] - 0.1f, ang[i], 0.4f * size, 0.8f * size);
        }
        for (int i = 0; i < n; i++)
        {
            float size = 0.85f + 0.3f * ((i * 7) % 5) / 4f;
            bool flick = Math.Sin(tEnd * 9f + i * 1.9f) > 0;
            Quad(Spread(flick ? "Herald_A" : "Herald_B"), 1f, px[i], pz[i], ang[i], 0.4f * size, 0.8f * size);
        }
        if (looking)
            for (int i = 0; i < n; i++)
            {
                float size = 0.85f + 0.3f * ((i * 7) % 5) / 4f, a = ang[i] * 0.0174533f;
                Quad(Spread("Herald_Glint"), 0.8f, px[i] + (float)Math.Sin(a) * 0.2f * size, pz[i] + (float)Math.Cos(a) * 0.2f * size, (i * 31) % 90, 0.55f, 0.55f);
            }
    }

    // ------------------------------------------------------------------ the Ninth Bell (Species\NinthBell.cs, DrawBigExtra)
    static void NinthBell(float cx, float cz, float scale, bool open, float stiff, float lagX, float lagZ, bool held, float side, float t)
    {
        float len = held ? (side <= 3.5f ? 0.8f : 2.3f) : 3.1f;
        if (held) { stiff = 0f; lagX = 0f; lagZ = 0f; }
        for (int k = 0; k < 14; k++)
        {
            bool thin = k < 10;
            int n = thin ? 12 : 9;
            float a = (thin ? k * 36f + 18f : (k - 10) * 90f + 45f) * 0.0174533f;
            float rx = (float)Math.Sin(a), rz = (float)Math.Cos(a);
            float rootX = cx + rx * (thin ? 1.22f : 0.55f) * scale, rootZ = cz + rz * (thin ? 1.22f : 0.55f) * scale;
            float dx = rx * (0.5f + 0.5f * stiff), dz = rz * (0.5f + 0.5f * stiff) - 0.3f * (1f - stiff);
            float dm = (float)Math.Sqrt(dx * dx + dz * dz); dx /= dm; dz /= dm;
            float qx = dz, qz = -dx;
            float L = (thin ? len : len * 0.8f) * (0.82f + 0.18f * (float)Math.Sin(k * 2.4f));
            float[] px = new float[n], pz = new float[n], half = new float[n];
            for (int i = 0; i < n; i++)
            {
                float f = i / (float)(n - 1);
                float wave = (thin ? 0.26f : 0.16f) * (1f - 0.75f * stiff) * f * (float)Math.Sin(t * (thin ? 1.5f : 1.1f) - f * 5f + k * 1.7f);
                float lg = f * f * (thin ? 1.5f : 0.8f) * (1f - stiff);
                px[i] = rootX + dx * L * f + qx * wave + lagX * lg;
                pz[i] = rootZ + dz * L * f + qz * wave + lagZ * lg;
                half[i] = thin ? 0.11f * (1f - 0.55f * f) : 0.3f * (1f - 0.5f * f);
            }
            Ribbon(Spread(thin ? "Bell_Tentacle" : "Bell_Arm"), thin ? 0.9f : 1f, px, pz, half);
        }
        Quad(Big(open ? "NinthBell_Open" : "NinthBell"), 1f, cx, cz, 0f, 4.4f * scale, 4.4f * scale);
    }

    // ------------------------------------------------------------------
    public static void Main(string[] a)
    {
        spreadDir = a[0]; bigDir = a[1]; tidesDir = a[2];
        Directory.CreateDirectory(spreadDir); Directory.CreateDirectory(bigDir);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        Save(SpreadPaint.Oil(1), Path.Combine(spreadDir, "Oil_A.png"));
        Save(SpreadPaint.Oil(2), Path.Combine(spreadDir, "Oil_B.png"));
        Save(SpreadPaint.OilSheen(), Path.Combine(spreadDir, "Oil_Sheen.png"));
        Save(SpreadPaint.SlickHand(), Path.Combine(spreadDir, "Slick_Hand.png"));
        Save(SpreadPaint.SlickFace(), Path.Combine(spreadDir, "Slick_Face.png"));
        Save(SpreadPaint.Ripple(), Path.Combine(spreadDir, "Ripple.png"));
        Save(SpreadPaint.Herald(1), Path.Combine(spreadDir, "Herald_A.png"));
        Save(SpreadPaint.Herald(-1), Path.Combine(spreadDir, "Herald_B.png"));
        Save(SpreadPaint.HeraldGlint(), Path.Combine(spreadDir, "Herald_Glint.png"));
        Save(SpreadPaint.BellTentacle(), Path.Combine(spreadDir, "Bell_Tentacle.png"));
        Save(SpreadPaint.BellArm(), Path.Combine(spreadDir, "Bell_Arm.png"));
        Save(SpreadPaint.NinthBell(false), Path.Combine(bigDir, "NinthBell.png"));
        Save(SpreadPaint.NinthBell(true), Path.Combine(bigDir, "NinthBell_Open.png"));
        for (int s = 0; s < 4; s++) Save(SpreadPaint.Witnessed(s), Path.Combine(bigDir, "Witnessed" + s + ".png"));
        Save(SpreadPaint.Rope(), Path.Combine(spreadDir, "Rope.png"));
        Save(SpreadPaint.Lamp(), Path.Combine(spreadDir, "Lamp.png"));
        Save(SpreadPaint.Ink(), Path.Combine(spreadDir, "Ink.png"));
        Console.WriteLine("painted in " + sw.ElapsedMilliseconds + " ms");
        if (a.Length < 5) return;
        Sheet3(a[3]);
        Sheet4(a[4]);
    }

    static Bitmap NewSheet(int w, int h)
    {
        var sheet = new Bitmap(w, h, PixelFormat.Format24bppRgb);
        g = Graphics.FromImage(sheet);
        g.Clear(Color.FromArgb(30, 44, 52));
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        return sheet;
    }

    static void Sheet3(string path)
    {
        Bitmap sheet = NewSheet(1640, 22 + 8 * P + 14 + 22 + 10 * P + 10);
        // ---- the Slick, and the Heralds
        cursorX = 10f; rowTop = 0f; rowCells = 8f;
        Func<int, int, bool> any = delegate(int x, int z) { return true; };

        Panel(9f, "Slick by day: 18 tiles of oil, one hand up", Water);
        List<C> c = Grow(0, 0, 18, 1.7f, 4411, any);
        Slick(c, 7f, 1, false); Outline(c); Person(-4f, -3f); EndPanel();

        Panel(9f, "Slick after dark: 25 tiles, three hands; it holds whoever stands in it", Water);
        c = Grow(0, 0, 25, 1.7f, 4411, any);
        Slick(c, 19f, 3, false); Outline(c); EndPanel();

        Panel(5f, "held: a 3x3 platform", Deck);
        Platform(3); c = Held(21, 1.7f, 4411, 3);
        Slick(c, 3f, 1, true); EndPanel();

        Panel(6f, "Heralds: a shoal of 12", Water);
        c = Grow(0, 0, 7, 1.3f, 912, any);
        Shoal(c, 12, 2f, false, 0f, 0f, false); Outline(c); EndPanel();

        Panel(10f, "Heralds grown to 30, all looking up at the one they follow", Water);
        c = Grow(-1, 0, 18, 1.3f, 912, any);
        Shoal(c, 30, 5f, true, 4f, -3f, false); Outline(c); Person(4f, -3f); EndPanel();

        // ---- the Ninth Bell
        cursorX = 10f; rowTop = 22 + 8 * P + 14; rowCells = 10f;
        Panel(11f, "Ninth Bell, swimming east: the bell covers 3x3, its tentacles trail three cells and sting", Water);
        NinthBell(0f, 0f, 1f, false, 0f, -0.75f, -0.1f, false, 0f, 4f); Outline(Square(3)); Person(-4f, 3f); EndPanel();

        Panel(11f, "tolling (or hungry): eyes and mouth open, tentacles stood straight out", Water);
        NinthBell(0f, 0f, 1.05f, true, 0.9f, 0f, 0f, false, 0f, 9f); Outline(Square(3)); EndPanel();

        Panel(7f, "held: a 3x3 platform", Deck);
        Platform(3); NinthBell(0f, 0f, 1f, false, 0f, 0f, 0f, true, 3f, 2f); EndPanel();

        Panel(9f, "held: the great vault", Deck);
        Platform(7); NinthBell(0f, 0f, 1f, false, 0f, 0f, 0f, true, 7f, 6f); EndPanel();

        g.Dispose();
        sheet.Save(path, ImageFormat.Png);
        sheet.Dispose();
    }

    static void Sheet4(string path)
    {
        Bitmap sheet = NewSheet(1640, 22 + 7 * P + 14 + 22 + 5 * P + 10);
        cursorX = 10f; rowTop = 0f; rowCells = 7f;

        Panel(5f, "Witnessed: a wet mark (1 tile)", Sand);
        Quad(Big("Witnessed0"), 1f, 0f, 0f, 0f, 4.2f * 0.42f, 4.2f * 0.42f); Outline(Square(1)); Person(-1.6f, -2.2f); EndPanel();

        Panel(5f, "described 10: boned (1 tile)", Sand);
        Quad(Big("Witnessed1"), 1f, 0f, 0f, 0f, 4.2f * 0.42f, 4.2f * 0.42f); Outline(Square(1)); EndPanel();

        Panel(6f, "described 30: 2x2, a reach of 5", Sand);
        Quad(Big("Witnessed2"), 1f, 0.5f, 0.5f, 0f, 4.2f * 0.7f, 4.2f * 0.7f); Outline(Square(2)); EndPanel();

        Panel(7f, "fully described (60): 3x3, a reach of 6", Sand);
        Quad(Big("Witnessed3"), 1f, 0f, 0f, 0f, 4.2f, 4.2f); Outline(Square(3)); Person(-3f, -2.5f); EndPanel();

        Panel(7f, "held at full size: it fills a 3x3 platform, then stands up out of it", Deck);
        Platform(3); Quad(Big("Witnessed3"), 1f, 0f, 0f, 0f, 4.2f, 4.2f); EndPanel();

        // ---- the five that stay the size of a person: their own sprites, and what is new round them
        cursorX = 10f; rowTop = 22 + 7 * P + 14; rowCells = 5f;

        Panel(7f, "Good Neighbour: bows by its gift", Sand);
        Quad(Tides("GoodNeighbour"), 1f, -2f, 0.3f, 0f, 1.9f, 1.9f);
        Quad(Tides("GoodNeighbour"), 0.3f, 1.2f, 0.3f, 0f, 1.9f, 1.9f);                 // upright ...
        Quad(Tides("GoodNeighbour"), 1f, 1.2f, 0.3f - 0.14f, 0f, 1.9f, 1.9f);           // ... and at the bottom of its bow
        Quad(Tides(Path.Combine("GoodNeighbour", "Pearl")), 1f, 2.3f, -0.4f, 0f, 0.55f, 0.55f);
        EndPanel();

        Panel(7f, "Shipmates: drags a rope that trips pursuers", Sand);
        {
            float[] tx = new float[10], tz = new float[10], hw = new float[10];
            for (int i = 0; i < 10; i++)
            {
                float f = i / 9f;
                tx[i] = 0.6f - 1.75f * f + 0.05f * (float)Math.Sin(f * 9f) * f; tz[i] = -0.3f + 0.45f * (float)Math.Sin(f * 2.2f) * f; hw[i] = 0.075f - 0.025f * f;
            }
            Ribbon(Spread("Rope"), 1f, tx, tz, hw);
            Quad(Tides("Shipmates"), 1f, 0.6f, 0f, 0f, 1.9f, 1.9f);
        }
        EndPanel();

        Panel(6f, "Extra Hand: rings, nothing in them", Water);
        Rings(0f, -0.28f, 1.4f, 1.1f, 0.55f);
        Quad(Tides("ExtraHand"), 0.22f, 0f, 0.02f, 0f, 1.9f, 1.9f);
        EndPanel();

        Panel(9f, "Crew: the lamp flares as the Speaker talks", Water);
        Rings(-2.4f, -0.28f, 1.8f, 0.6f, 0.55f);
        Quad(Tides(Path.Combine("Crew", "Speaker")), 1f, -2.4f, 0.02f, 0f, 2.3f, 2.3f);
        Quad(Spread("Lamp"), 0.95f, -2.4f + 0.12f, 0.02f - 0.25f, 0f, 0.75f, 0.75f);
        Rings(0.2f, -0.28f, 1.8f, 1.7f, 0.55f);
        Quad(Tides(Path.Combine("Crew", "Lookout")), 1f, 0.2f, -0.03f, 0f, 2.3f, 2.3f);
        Rings(2.8f, -0.28f, 1.8f, 0.2f, 0.55f);
        Quad(Tides(Path.Combine("Crew", "Feeder")), 1f, 2.8f, 0f, 0f, 2.5f, 2.5f);
        EndPanel();

        Panel(9f, "Log: ink runs from under it before an entry falls due", Sand);
        Quad(Tides("Log"), 1f, -3f, 0f, 0f, 2.15f, 2.15f);
        Quad(Spread("Ink"), 0.65f, 0f, -0.25f, 40f, 3.0f, 3.0f);
        Quad(Tides("Log"), 1f, 0f, 0f, 0f, 2.15f, 2.15f);
        Quad(Spread("Ink"), 1f, 3f, -0.25f, 40f, 3.8f, 3.8f);
        Quad(Tides("Log"), 1f, 3f + 0.012f, 0.008f, 0f, 2.15f, 2.15f);
        EndPanel();

        g.Dispose();
        sheet.Save(path, ImageFormat.Png);
        sheet.Dispose();
    }
}
