// Looks at the Beachcomber outside the game: paints his kit (Source\CrabPaint.cs), puts it together the way CrabDrawer
// does (same joints, same quads) on sand and shallow water, and saves pictures to Design\crab-preview.
// With "icons" as the second argument it also writes the item pictures into Textures\OpenSeas\Crab.
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using OpenSeas;

public static class CrabMain
{
    static Tex T(FeederTex t) { return new Tex { W = t.W, H = t.H, Px = t.Px }; }

    class Kit { public Tex shell, legU, legL, arm, clawB, clawS, finB, finS, eye, stalk, belly; }

    static Kit Make(int skin)
    {
        CrabSkin k = CrabPaint.Skin(skin);
        return new Kit { shell = T(k.shell), legU = T(k.legUpper), legL = T(k.legLower), arm = T(k.arm), clawB = T(k.clawBig), clawS = T(k.clawSmall), finB = T(k.fingerBig), finS = T(k.fingerSmall),
            eye = T(CrabPaint.Eye()), stalk = T(CrabPaint.Stalk(skin)) };
    }

    class View
    {
        public Canvas cv; public float ppc, ox, oy;
        public float[] P(float x, float y) { return new[] { ox + x * ppc, oy - y * ppc }; }
        // a quad centred at (px, py), its v along (fx, fy)
        public void Quad(Tex t, float px, float py, float fx, float fy, float across, float along, float alpha = 1f, bool add = false, float r = 1f, float g = 1f, float b = 1f)
        {
            float m = (float)Math.Sqrt(fx * fx + fy * fy); fx /= m; fy /= m;
            float rx = fy, ry = -fx;
            float hx = rx * across * 0.5f, hy = ry * across * 0.5f, ax = fx * along * 0.5f, ay = fy * along * 0.5f;
            cv.Quad(t, P(px - hx - ax, py - hy - ay), P(px + hx - ax, py + hy - ay), P(px - hx + ax, py - hy + ay), P(px + hx + ax, py + hy + ay),
                new[] { 0f, 0f }, new[] { 1f, 0f }, new[] { 0f, 1f }, new[] { 1f, 1f }, alpha, add, r, g, b);
        }
        // a piece from a to b (its row 0 at a), padded at both ends
        public void Bone(Tex t, float ax, float ay, float bx, float by, float across, float pad, float alpha = 1f)
        {
            float dx = bx - ax, dy = by - ay, len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len < 1e-4f) return;
            Quad(t, (ax + bx) * 0.5f, (ay + by) * 0.5f, dx, dy, across, len + 2f * pad, alpha);
        }
    }

    // two-bone reach from (ax, ay) to (tx, ty); bend = +1 / -1 picks the side the joint goes to
    static void Reach(float ax, float ay, float tx, float ty, float l1, float l2, float bend, out float jx, out float jy, out float ex, out float ey)
    {
        float dx = tx - ax, dy = ty - ay, d = (float)Math.Sqrt(dx * dx + dy * dy);
        float max = l1 + l2 - 0.05f, min = Math.Abs(l1 - l2) + 0.05f;
        float dd = Math.Max(min, Math.Min(max, d));
        if (d < 1e-4f) { dx = 1f; dy = 0f; d = 1f; }
        dx /= d; dy /= d;
        float a = (l1 * l1 - l2 * l2 + dd * dd) / (2f * dd), h = (float)Math.Sqrt(Math.Max(0f, l1 * l1 - a * a));
        jx = ax + dx * a - dy * h * bend; jy = ay + dy * a + dx * h * bend;
        ex = ax + dx * dd; ey = ay + dy * dd;
    }

    // The crab, in his own space (front up). pose: 0 standing, 1 claws up and open (the rave), 2 a pinch reaching out, 3 on his back.
    static void Crab(View v, Kit k, Tex belly, float cx, float cy, int pose, float scale, float alpha, Tex[] crack)
    {
        Func<float, float> X = delegate(float x) { return cx + x * scale; };
        Func<float, float> Y = delegate(float y) { return cy + y * scale; };
        bool back = pose == 3;
        // legs
        for (int side = -1; side <= 1; side += 2)
            for (int q = 0; q < 4; q++)
            {
                float hx = CrabArt.HipX[q] * side, hy = CrabArt.HipY[q];
                float fx = CrabArt.FootX[q] * side, fy = CrabArt.FootY[q];
                if (back) { fx = hx + (fx - hx) * 0.55f + 0.5f * side; fy = hy + (fy - hy) * 0.5f + (q % 2 == 0 ? 0.6f : -0.4f); }
                float jx, jy, ex, ey;
                Reach(hx, hy, fx, fy, CrabArt.LegUpper, CrabArt.LegLower, (q < 2 ? 1f : -1f) * side, out jx, out jy, out ex, out ey);
                v.Bone(k.legU, X(hx), Y(hy), X(jx), Y(jy), CrabArt.LegUpperW * scale, CrabArt.LegPad * scale, alpha);
                v.Bone(k.legL, X(jx), Y(jy), X(ex), Y(ey), CrabArt.LegLowerW * scale, CrabArt.LegPad * scale, alpha);
            }
        // arms first (they come out from under the shell)
        float[] tipX = new float[2], tipY = new float[2], elbX = new float[2], elbY = new float[2];
        for (int c = 0; c < 2; c++)
        {
            float side = c == 0 ? 1f : -1f;
            float tx = CrabArt.RestTipX[c], ty = CrabArt.RestTipY[c];
            if (pose == 1) { tx = side * 7.2f; ty = 6.2f; }
            if (pose == 2 && c == 1) { tx = -3.5f; ty = 9.0f; }
            if (back) { tx = side * 6.4f; ty = 4.4f; }
            float jx, jy, ex, ey;
            Reach(CrabArt.ShoulderX * side, CrabArt.ShoulderY, tx, ty, CrabArt.ArmLen, CrabArt.ClawLen[c], -side, out jx, out jy, out ex, out ey);
            elbX[c] = jx; elbY[c] = jy; tipX[c] = ex; tipY[c] = ey;
            v.Bone(k.arm, X(CrabArt.ShoulderX * side), Y(CrabArt.ShoulderY), X(jx), Y(jy), CrabArt.ArmW * scale, CrabArt.LegPad * scale, alpha);
        }
        // the shell (or his underside)
        v.Quad(back ? belly : k.shell, X(0f), Y(CrabArt.MeshMidY), 0f, 1f, CrabArt.MeshHalf * 2f * scale, CrabArt.MeshLen * scale, alpha);
        if (crack != null && !back) v.Quad(crack[0], X(0f), Y(CrabArt.MeshMidY), 0f, 1f, CrabArt.MeshHalf * 2f * scale, CrabArt.MeshLen * scale, alpha);
        // eyes
        if (!back)
            for (int side = -1; side <= 1; side += 2)
            {
                float bx = CrabArt.EyeX * side, by = CrabArt.EyeY, ex = bx + 0.35f * side, ey = by + CrabArt.StalkLen;
                v.Bone(k.stalk, X(bx), Y(by), X(ex), Y(ey), 0.6f * scale, 0.1f * scale, alpha);
                v.Quad(k.eye, X(ex), Y(ey), 0f, 1f, CrabArt.EyeSize * scale, CrabArt.EyeSize * scale, alpha);
            }
        // claws and their fingers
        for (int c = 0; c < 2; c++)
        {
            float side = c == 0 ? 1f : -1f;
            float dx = tipX[c] - elbX[c], dy = tipY[c] - elbY[c], len = (float)Math.Sqrt(dx * dx + dy * dy);
            dx /= len; dy /= len;
            float L = CrabArt.ClawLen[c], W = CrabArt.ClawW[c];
            float mx = elbX[c] + dx * L * 0.5f, my = elbY[c] + dy * L * 0.5f;
            v.Quad(c == 0 ? k.clawB : k.clawS, X(mx), Y(my), dx, dy, (W + 2f * CrabArt.ClawPad) * scale, (L + 2f * CrabArt.ClawPad) * scale, alpha);
            float open = pose == 1 ? 34f : pose == 2 && c == 1 ? 40f : back ? 25f : 9f;
            float rx = dy, ry = -dx;                               // right of the claw's direction
            float hx = elbX[c] + dx * L * CrabArt.HingeAlong + rx * W * CrabArt.HingeSide * side, hy = elbY[c] + dy * L * CrabArt.HingeAlong + ry * W * CrabArt.HingeSide * side;
            double a = -open * side * Math.PI / 180.0;             // opens outward
            float fdx = (float)(dx * Math.Cos(a) - dy * Math.Sin(a)), fdy = (float)(dx * Math.Sin(a) + dy * Math.Cos(a));
            float FL = CrabArt.FingerLen[c], FW = CrabArt.FingerW[c];
            v.Quad(c == 0 ? k.finB : k.finS, X(hx + fdx * FL * 0.5f), Y(hy + fdy * FL * 0.5f), fdx, fdy, (FW + 2f * CrabArt.FingerPad) * scale, (FL + 2f * CrabArt.FingerPad) * scale, alpha);
        }
    }

    static Canvas Ground(int w, int h, float shoreY)
    {
        var cv = new Canvas(w, h, 0.72f, 0.62f, 0.42f);
        var r = new Random(4);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                float n = (float)r.NextDouble() * 0.05f;
                float t = Math.Max(0f, Math.Min(1f, (y - shoreY) / 140f + 0.5f));
                t = t * t * (3 - 2 * t);
                cv.R[i] = (0.74f + n) * (1 - t) + 0.16f * t; cv.G[i] = (0.63f + n) * (1 - t) + 0.36f * t; cv.B[i] = (0.42f + n) * (1 - t) + 0.46f * t;
            }
        return cv;
    }

    static void SavePng(FeederTex t, string path, int size)
    {
        // RGBA with alpha, row 0 = bottom -> a PNG, resampled to size (box filter), a square picture
        using (var bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb))
        {
            BitmapData d = bmp.LockBits(new Rectangle(0, 0, size, size), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            byte[] row = new byte[d.Stride * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float r = 0, g = 0, b = 0, a = 0; int n = 0;
                    int x0 = x * t.W / size, x1 = Math.Max(x0 + 1, (x + 1) * t.W / size), y0 = y * t.H / size, y1 = Math.Max(y0 + 1, (y + 1) * t.H / size);
                    for (int yy = y0; yy < y1; yy++)
                        for (int xx = x0; xx < x1; xx++)
                        {
                            int q = ((t.H - 1 - yy) * t.W + xx) * 4;
                            float pa = t.Px[q + 3] / 255f;
                            r += t.Px[q] * pa; g += t.Px[q + 1] * pa; b += t.Px[q + 2] * pa; a += pa; n++;
                        }
                    int o = y * d.Stride + x * 4;
                    if (a > 0.0001f) { row[o] = (byte)(b / a); row[o + 1] = (byte)(g / a); row[o + 2] = (byte)(r / a); }
                    row[o + 3] = (byte)(255f * a / n);
                }
            System.Runtime.InteropServices.Marshal.Copy(row, 0, d.Scan0, row.Length);
            bmp.UnlockBits(d);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            bmp.Save(path, ImageFormat.Png);
        }
    }

    // a texture wider than tall (or the other way) into a square picture, centred
    static FeederTex Square(FeederTex t)
    {
        int n = Math.Max(t.W, t.H);
        var o = new FeederTex { W = n, H = n, Px = new byte[n * n * 4] };
        int ox = (n - t.W) / 2, oy = (n - t.H) / 2;
        for (int y = 0; y < t.H; y++) Buffer.BlockCopy(t.Px, y * t.W * 4, o.Px, ((y + oy) * n + ox) * 4, t.W * 4);
        return o;
    }

    public static void Main(string[] a)
    {
        string outDir = a[0];
        var sw = System.Diagnostics.Stopwatch.StartNew();
        Kit old = Make(CrabPaint.Old), fresh = Make(CrabPaint.Fresh), soft = Make(CrabPaint.Soft);
        Tex belly = T(CrabPaint.Belly());
        Tex crack = T(CrabPaint.Crack());
        Console.WriteLine("painted in " + sw.ElapsedMilliseconds + " ms");

        // 1: the old shell, standing, close
        {
            var v = new View { cv = Ground(1500, 1150, 1500f), ppc = 64f, ox = 750f, oy = 640f };
            Crab(v, old, belly, 0f, 0f, 0, 1f, 1f, null);
            v.cv.Save(Path.Combine(outDir, "crab_old.png"), 1);
        }
        // 2: the sheet: old dancing, fresh pinching, soft, on his back, cracking
        {
            var v = new View { cv = Ground(2400, 1500, 1100f), ppc = 36f, ox = 0f, oy = 0f };
            Crab(v, old, belly, 11f, -12f, 1, 1f, 1f, null);
            Crab(v, fresh, belly, 33f, -12f, 2, 1f, 1f, null);
            Crab(v, soft, belly, 55f, -12f, 0, 0.94f, 1f, null);
            Crab(v, old, belly, 11f, -31f, 3, 1f, 1f, null);
            Crab(v, old, belly, 33f, -31f, 0, 1f, 1f, new[] { crack });
            Tex cl0 = T(CrabPaint.Crabling(0)), cl1 = T(CrabPaint.Crabling(1)), cl2 = T(CrabPaint.Crabling(2)), bub = T(CrabPaint.Bubble());
            for (int i = 0; i < 9; i++) v.Quad(i % 3 == 0 ? cl0 : i % 3 == 1 ? cl1 : cl2, 47f + (i % 3) * 3f, -26f - (i / 3) * 3f, 0.2f * (i - 4), 1f, 2.4f, 2.2f);
            for (int i = 0; i < 4; i++) v.Quad(bub, 58f + i * 2.2f, -30f - i * 1.5f, 0f, 1f, 1.6f, 1.6f);
            v.cv.Save(Path.Combine(outDir, "crab_sheet.png"), 1);
        }
        if (a.Length > 1 && a[1] == "icons")
        {
            string tex = a[2];
            SavePng(Square(CrabPaint.Skin(CrabPaint.Old).shell), Path.Combine(tex, "Molt.png"), 512);
            CrabIcons.Write(tex, SavePng);
            Console.WriteLine("icons written to " + tex);
        }
    }
}
