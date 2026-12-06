// Looks at Mother Carey outside the game: paints her kit (Source\RocPaint.cs), puts it together on its joints the way
// a drawer would (shoulder, elbow, wrist; the neck; the tail's pivot), over sea and beach, and saves pictures to
// Design\roc-preview. The poses here are the ones the design calls for: soaring, the stoop, braking with her feet
// out, and folded on the ground by her nest.
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Text;
using OpenSeas;

public static class RocMain
{
    static Tex T(FeederTex t) { return t == null ? null : new Tex { W = t.W, H = t.H, Px = t.Px }; }

    class Kit { public Tex deck; public Tex body, head, tail, foot, footBand, arm, fore, hand, folded, armL, foreL, handL, foldedL, handGlow, handGlowL, headGlow; }

    static Kit Make(int skin)
    {
        RocSkin k = RocPaint.Skin(skin);
        return new Kit { body = T(k.body), head = T(k.head), tail = T(k.tail), foot = T(k.foot), footBand = T(k.footBand), arm = T(k.arm), fore = T(k.fore), hand = T(k.hand), folded = T(k.folded),
            armL = T(k.armL), foreL = T(k.foreL), handL = T(k.handL), foldedL = T(k.foldedL), handGlow = T(k.handGlow), handGlowL = T(k.handGlowL), headGlow = T(k.headGlow) };
    }

    class View
    {
        public Canvas cv; public float ppc, ox, oy;
        public float[] P(float x, float y) { return new[] { ox + x * ppc, oy - y * ppc }; }
        // a quad centred at (px, py), its v along (fx, fy), its u to the right of that
        public void Quad(Tex t, float px, float py, float fx, float fy, float across, float along, float alpha = 1f, bool add = false, float r = 1f, float g = 1f, float b = 1f)
        {
            float m = (float)Math.Sqrt(fx * fx + fy * fy); fx /= m; fy /= m;
            float rx = fy, ry = -fx;
            float hx = rx * across * 0.5f, hy = ry * across * 0.5f, ax = fx * along * 0.5f, ay = fy * along * 0.5f;
            cv.Quad(t, P(px - hx - ax, py - hy - ay), P(px + hx - ax, py + hy - ay), P(px - hx + ax, py - hy + ay), P(px + hx + ax, py + hy + ay),
                new[] { 0f, 0f }, new[] { 1f, 0f }, new[] { 0f, 1f }, new[] { 1f, 1f }, alpha, add, r, g, b);
        }
    }

    // How she holds herself: each wing bone's angle (degrees forward of straight out), how far the tail is fanned
    // (1 = as painted), and what the feet are doing (0 tucked, 1 trailing, 2 thrust out).
    class Pose { public float arm, fore, hand, tail = 1f; public int feet; public bool folded; }

    static readonly Pose Soar = new Pose { arm = 20f, fore = -3f, hand = -22f, tail = 0.72f, feet = 1 };
    static readonly Pose Glide = new Pose { arm = 30f, fore = -28f, hand = -52f, tail = 0.55f, feet = 0 };
    static readonly Pose Stoop = new Pose { arm = 40f, fore = -62f, hand = -88f, tail = 0.42f, feet = 0 };
    static readonly Pose Brake = new Pose { arm = 30f, fore = 14f, hand = 6f, tail = 1.3f, feet = 2 };
    static readonly Pose Folded = new Pose { folded = true, tail = 0.4f };

    delegate void Piece(Tex t, float lx, float ly, float dx, float dy, float across, float along);

    // pass 0: herself; 1: her shape only, black (for the shadow); 2: her glow
    static void Bird(View v, Kit k, float cx, float cy, float heading, float scale, Pose p, float headTurn, int pass)
    {
        double h = heading * Math.PI / 180.0;
        float fx = (float)Math.Sin(h), fy = (float)Math.Cos(h), rx = fy, ry = -fx;
        float tint = pass == 1 ? 0f : 1f;
        // a piece: its middle and its direction in her own space
        Piece piece = delegate(Tex t, float lx, float ly, float dx, float dy, float across, float along)
        {
            if (t == null) return;
            float wx = cx + (rx * lx + fx * ly) * scale, wy = cy + (ry * lx + fy * ly) * scale;
            float wdx = rx * dx + fx * dy, wdy = ry * dx + fy * dy;
            if (pass == 2) v.Quad(t, wx, wy, wdx, wdy, across * scale, along * scale, 0.95f, true, 0.5f, 0.82f, 1f);
            else v.Quad(t, wx, wy, wdx, wdy, across * scale, along * scale, 1f, false, tint, tint, tint);
        };
        if (pass == 2)
        {
            if (!p.folded) Wings(k, p, piece, true);
            Head(k, piece, headTurn, true);
            return;
        }
        // feet trailing under the tail
        if (p.feet == 1)
            for (int side = -1; side <= 1; side += 2)
                piece(side > 0 ? k.footBand : k.foot, 0.75f * side, -3.6f - RocArt.FootSpan * 0.5f, 0.06f * side, -1f, RocArt.FootHalf * 2f, RocArt.FootSpan);
        // the tail
        piece(k.tail, 0f, RocArt.TailY - (RocArt.TailRoot - RocArt.TailSpan * 0.5f), 0f, 1f, RocArt.TailHalf * 2f * p.tail, RocArt.TailSpan);
        if (!p.folded) Wings(k, p, piece, false);
        if (p.feet == 2)
            for (int side = -1; side <= 1; side += 2)
            {
                float dx = 0.24f * side, dy = 1f, m = (float)Math.Sqrt(dx * dx + dy * dy); dx /= m; dy /= m;
                piece(side > 0 ? k.footBand : k.foot, 1.5f * side + dx * RocArt.FootSpan * 0.7f, 2.9f + dy * RocArt.FootSpan * 0.7f, dx, dy, RocArt.FootHalf * 2f * 1.4f, RocArt.FootSpan * 1.4f);
            }
        piece(k.body, 0f, RocArt.BodyS0 + RocArt.BodySpan * 0.5f, 0f, 1f, RocArt.BodyHalf * 2f, RocArt.BodySpan);
        if (p.folded)
            for (int side = -1; side <= 1; side += 2)
            {
                float dx = 0.13f * side, dy = 1f, m = (float)Math.Sqrt(dx * dx + dy * dy); dx /= m; dy /= m;
                float off = RocArt.FoldSpan * 0.5f - RocArt.FoldShoulder;
                piece(side > 0 ? k.folded : k.foldedL, 1.3f * side + dx * off, 1.9f + dy * off, dx, dy, RocArt.FoldHalf * 2f, RocArt.FoldSpan);
            }
        if (k.deck != null) piece(k.deck, 0f, RocArt.DeckY, 0f, 1f, RocPaint.DeckAcross, RocPaint.DeckAlong);
        Head(k, piece, headTurn, false);
    }

    static void Head(Kit k, Piece piece, float turn, bool glow)
    {
        double t = turn * Math.PI / 180.0;
        float dx = (float)Math.Sin(t), dy = (float)Math.Cos(t);
        float px = 0f, py = 2.5f;                                   // the neck turns here
        float sx = px + dx * (RocArt.HeadY - py), sy = py + dy * (RocArt.HeadY - py);
        float mid = RocArt.HeadS0 + RocArt.HeadSpan * 0.5f;
        piece(glow ? k.headGlow : k.head, sx + dx * mid, sy + dy * mid, dx, dy, RocArt.HeadHalf * 2f, RocArt.HeadSpan);
    }

    static void Wings(Kit k, Pose p, Piece piece, bool glow)
    {
        // the hands first, then the forearms, then the arms: each lies over the one farther out
        for (int part = 2; part >= 0; part--)
            for (int side = -1; side <= 1; side += 2)
            {
                float ax = RocArt.ShoulderX * side, ay = RocArt.ShoulderY;
                float[] ang = { p.arm, p.fore, p.hand }, len = { RocArt.ArmLen, RocArt.ForeLen, RocArt.HandLen };
                float dx = 0f, dy = 0f;
                for (int q = 0; q <= part; q++)
                {
                    double a = ang[q] * Math.PI / 180.0;
                    dx = (float)Math.Cos(a) * side; dy = (float)Math.Sin(a);
                    if (q < part) { ax += dx * len[q]; ay += dy * len[q]; }
                }
                float s0 = part == 0 ? RocArt.ArmS0 : part == 1 ? RocArt.ForeS0 : RocArt.HandS0;
                float span = part == 0 ? RocArt.ArmSpan : part == 1 ? RocArt.ForeSpan : RocArt.HandSpan;
                float half = part == 0 ? RocArt.ArmHalf : part == 1 ? RocArt.ForeHalf : RocArt.HandHalf;
                float bone = (part == 0 ? RocArt.ArmBone : part == 1 ? RocArt.ForeBone : RocArt.HandBone) * side;      // mirrored for her left
                Tex t = glow ? (part == 2 ? (side > 0 ? k.handGlow : k.handGlowL) : null)
                             : part == 0 ? (side > 0 ? k.arm : k.armL) : part == 1 ? (side > 0 ? k.fore : k.foreL) : (side > 0 ? k.hand : k.handL);
                float rx = dy, ry = -dx, mid = s0 + span * 0.5f;
                piece(t, ax + dx * mid - rx * bone, ay + dy * mid - ry * bone, dx, dy, half * 2f, span);
            }
    }

    // Her shadow: her shape, soft, laid on the ground some way off (the farther, the higher she is).
    static void Shadow(View v, Kit k, float cx, float cy, float heading, float scale, Pose p, float headTurn, float offX, float offY, float dark, int blur)
    {
        Canvas cv = v.cv;
        var mask = new Canvas(cv.W, cv.H, 1f, 1f, 1f);
        var mv = new View { cv = mask, ppc = v.ppc, ox = v.ox, oy = v.oy };
        Bird(mv, k, cx + offX, cy + offY, heading, scale, p, headTurn, 1);
        float[] m = mask.R, tmp = new float[m.Length];
        int W = cv.W, H = cv.H;
        for (int pass = 0; pass < 2; pass++)
        {
            for (int y = 0; y < H; y++)
            {
                float sum = 0f; int cnt = 0;
                for (int x = 0; x <= Math.Min(W - 1, blur); x++) { sum += m[y * W + x]; cnt++; }
                for (int x = 0; x < W; x++)
                {
                    tmp[y * W + x] = sum / cnt;
                    int add = x + blur + 1, rem = x - blur;
                    if (add < W) { sum += m[y * W + add]; cnt++; }
                    if (rem >= 0) { sum -= m[y * W + rem]; cnt--; }
                }
            }
            for (int x = 0; x < W; x++)
            {
                float sum = 0f; int cnt = 0;
                for (int y = 0; y <= Math.Min(H - 1, blur); y++) { sum += tmp[y * W + x]; cnt++; }
                for (int y = 0; y < H; y++)
                {
                    m[y * W + x] = sum / cnt;
                    int add = y + blur + 1, rem = y - blur;
                    if (add < H) { sum += tmp[add * W + x]; cnt++; }
                    if (rem >= 0) { sum -= tmp[rem * W + x]; cnt--; }
                }
            }
        }
        for (int i = 0; i < m.Length; i++)
        {
            float kk = 1f - dark * (1f - m[i]);
            cv.R[i] *= kk; cv.G[i] *= kk; cv.B[i] *= kk;
        }
    }

    static void Whole(View v, Kit k, float cx, float cy, float heading, float scale, Pose p, float headTurn, float offX, float offY, float dark, int blur)
    {
        Shadow(v, k, cx, cy, heading, scale, p, headTurn, offX, offY, dark, blur);
        Bird(v, k, cx, cy, heading, scale, p, headTurn, 0);
        if (k.handGlow != null) { Bird(v, k, cx, cy, heading, scale, p, headTurn, 2); Bird(v, k, cx, cy, heading, scale, p, headTurn, 2); }
    }

    static void Disc(View v, float x, float y, float rad, float r, float g, float b, float alpha)
    {
        float[] c = v.P(x, y); float pr = rad * v.ppc;
        for (int py = (int)(c[1] - pr - 1); py <= (int)(c[1] + pr + 1); py++)
            for (int px = (int)(c[0] - pr - 1); px <= (int)(c[0] + pr + 1); px++)
            {
                if (px < 0 || py < 0 || px >= v.cv.W || py >= v.cv.H) continue;
                float d = (float)Math.Sqrt((px + 0.5f - c[0]) * (px + 0.5f - c[0]) + (py + 0.5f - c[1]) * (py + 0.5f - c[1]));
                float a = Math.Max(0f, Math.Min(1f, pr - d)) * alpha;
                int i = py * v.cv.W + px;
                v.cv.R[i] += (r - v.cv.R[i]) * a; v.cv.G[i] += (g - v.cv.G[i]) * a; v.cv.B[i] += (b - v.cv.B[i]) * a;
            }
    }

    static void Box(View v, float x0, float y0, float x1, float y1, float r, float g, float b)
    {
        float[] a = v.P(x0, y1), c = v.P(x1, y0);
        for (int py = Math.Max(0, (int)a[1]); py < Math.Min(v.cv.H, (int)c[1]); py++)
            for (int px = Math.Max(0, (int)a[0]); px < Math.Min(v.cv.W, (int)c[0]); px++)
            {
                int i = py * v.cv.W + px;
                float n = 0.9f + 0.2f * LeviathanArt.Fbm(px * 0.02f, py * 0.4f);
                v.cv.R[i] = r * n; v.cv.G[i] = g * n; v.cv.B[i] = b * n;
            }
    }

    // a boat, seen from above: stern at (cx, y0), bow up the picture
    static void Hull(View v, float cx, float y0, float half, float len)
    {
        float[] a = v.P(cx - half, y0 + len), c = v.P(cx + half, y0);
        for (int py = Math.Max(0, (int)a[1]); py < Math.Min(v.cv.H, (int)c[1]); py++)
            for (int px = Math.Max(0, (int)a[0]); px < Math.Min(v.cv.W, (int)c[0]); px++)
            {
                float t = (c[1] - py) / (c[1] - a[1]), x = (px - (a[0] + c[0]) * 0.5f) / (half * v.ppc);
                float w = t < 0.12f ? 0.8f + 0.2f * (float)Math.Sqrt(t / 0.12f) : t < 0.55f ? 1f : (float)Math.Sqrt(Math.Max(0f, 1f - (t - 0.55f) * (t - 0.55f) / 0.2025f));
                float e = Math.Abs(x) / Math.Max(0.001f, w);
                if (e > 1f) continue;
                int i = py * v.cv.W + px;
                float n = 0.9f + 0.2f * LeviathanArt.Fbm(px * 0.4f, py * 0.02f);
                float r = 0.56f * n, g = 0.41f * n, b = 0.25f * n;
                if (e > 0.8f) { r = 0.3f; g = 0.2f; b = 0.12f; }                                        // the gunwale
                else if (Math.Abs(t - 0.3f) < 0.035f || Math.Abs(t - 0.6f) < 0.035f) { r *= 0.7f; g *= 0.7f; b *= 0.7f; }     // thwarts
                v.cv.R[i] = r; v.cv.G[i] = g; v.cv.B[i] = b;
            }
    }

    // Words on a saved picture: each line is { text, x, y, size, style (0 plain, 1 title, 2 on sand) }.
    static void Caption(string path, object[][] lines, float barX, float barY, float barLen)
    {
        Bitmap bmp;
        using (var src = new Bitmap(path)) bmp = new Bitmap(src);
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            foreach (object[] l in lines)
            {
                int style = (int)l[4];
                using (var f = new Font("Georgia", (float)l[3], style == 1 ? FontStyle.Bold : FontStyle.Italic, GraphicsUnit.Pixel))
                using (var shade = new SolidBrush(style == 2 ? Color.FromArgb(120, 255, 245, 215) : Color.FromArgb(170, 4, 16, 26)))
                using (var ink = new SolidBrush(style == 2 ? Color.FromArgb(255, 62, 44, 24) : Color.FromArgb(255, 246, 244, 234)))
                {
                    float x = (float)l[1], y = (float)l[2];
                    for (int dx = -2; dx <= 2; dx++) for (int dy = -2; dy <= 2; dy++) if (dx != 0 || dy != 0) g.DrawString((string)l[0], f, shade, x + dx, y + dy);
                    g.DrawString((string)l[0], f, ink, x, y);
                }
            }
            if (barLen > 0f)
                using (var pen = new Pen(Color.FromArgb(255, 246, 244, 234), 3f))
                {
                    g.DrawLine(pen, barX, barY, barX + barLen, barY);
                    for (int q = 0; q <= 10; q++) g.DrawLine(pen, barX + barLen * q / 10f, barY - (q % 5 == 0 ? 9 : 5), barX + barLen * q / 10f, barY);
                }
        }
        bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        bmp.Dispose();
    }

    // a colonist, for scale: one tile
    static void Person(View v, float x, float y, float r, float g, float b)
    {
        Disc(v, x + 0.12f, y - 0.14f, 0.42f, 0f, 0f, 0f, 0.3f);
        Disc(v, x, y, 0.4f, r, g, b, 1f);
        Disc(v, x, y + 0.12f, 0.24f, 0.86f, 0.68f, 0.56f, 1f);
        Disc(v, x, y + 0.2f, 0.2f, 0.25f, 0.17f, 0.1f, 1f);
    }

    // The sea, fair where storm is 0 and storm-dark where it is 1 (it turns between x = storm0 and storm1, as
    // fractions of the width), and a beach along the bottom (below shore, in pixels).
    static Canvas Ground(int w, int h, float shore, float storm0, float storm1)
    {
        var cv = new Canvas(w, h, 0f, 0f, 0f);
        var rnd = new Random(9);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                float st = LeviathanArt.S(storm0, storm1, x / (float)w);
                float swell = LeviathanArt.Fbm(x * 0.004f + 3f, y * 0.016f) + 0.35f * LeviathanArt.Fbm(x * 0.02f, y * 0.06f + 9f);
                float chop = LeviathanArt.Fbm(x * 0.022f, y * 0.14f);
                float r = 0.10f + 0.10f * swell, g = 0.34f + 0.16f * swell, b = 0.46f + 0.14f * swell;
                float sr = 0.05f + 0.07f * swell, sg = 0.10f + 0.10f * swell, sb = 0.15f + 0.11f * swell;
                r += (sr - r) * st; g += (sg - g) * st; b += (sb - b) * st;
                float foam = LeviathanArt.S(0.66f + 0.1f * (1f - st), 0.8f, chop * 0.6f + swell * 0.5f) * (0.13f + 0.3f * st);
                r += (0.85f - r) * foam; g += (0.9f - g) * foam; b += (0.92f - b) * foam;
                // the beach
                float edge = shore + 40f * (LeviathanArt.Fbm(x * 0.006f, 4f) - 0.5f) + 14f * (LeviathanArt.Fbm(x * 0.03f, 1f) - 0.5f);
                float t = LeviathanArt.S(-110f, 30f, y - edge);
                float n = (float)rnd.NextDouble() * 0.05f;
                float wet = LeviathanArt.S(120f, 0f, y - edge);
                float br = (0.78f + n) * (1f - 0.3f * wet) * (1f - 0.3f * st), bg = (0.68f + n) * (1f - 0.28f * wet) * (1f - 0.3f * st), bb = (0.48f + n) * (1f - 0.2f * wet) * (1f - 0.22f * st);
                float shallow = LeviathanArt.S(-260f, -30f, y - edge) * (1f - t);
                r += (0.3f - r) * shallow * 0.5f; g += (0.62f - g) * shallow * 0.5f; b += (0.62f - b) * shallow * 0.45f;
                float surf = LeviathanArt.Bell(y - edge + 36f + 20f * (LeviathanArt.Fbm(x * 0.02f, 7f) - 0.5f), 12f) * 0.85f;
                r += (br - r) * t; g += (bg - g) * t; b += (bb - b) * t;
                r += (0.95f - r) * surf; g += (0.97f - g) * surf; b += (0.97f - b) * surf;
                cv.R[i] = r; cv.G[i] = g; cv.B[i] = b;
            }
        return cv;
    }

    // ------------------------------------------------------------------ textures for the game
    // sh build.sh tex: the egg and the nest as the game's own item and building textures, the blank hull the
    // vehicle frameworks want, the world-map icon, and the buttons she is flown by (Textures\OpenSeas\Gull).
    static Bitmap FromTex(FeederTex t, int pad)
    {
        int side = Math.Max(t.W, t.H) + pad * 2, ox = (side - t.W) / 2, oy = (side - t.H) / 2;
        var bmp = new Bitmap(side, side, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        for (int y = 0; y < t.H; y++)
            for (int x = 0; x < t.W; x++)
            {
                int i = (y * t.W + x) * 4;
                bmp.SetPixel(ox + x, oy + (t.H - 1 - y), Color.FromArgb(t.Px[i + 3], t.Px[i], t.Px[i + 1], t.Px[i + 2]));
            }
        return bmp;
    }

    // Her, on nothing: painted once over black and once over white, and the difference is how see-through she is.
    static Bitmap Matte(Kit k, Pose p, float heading, float cx, float cy, float ppc, int size)
    {
        const int ss = 4;
        int S = size * ss;
        Canvas kb = new Canvas(S, S, 0f, 0f, 0f), kw = new Canvas(S, S, 1f, 1f, 1f);
        Bird(new View { cv = kb, ppc = ppc * ss, ox = S / 2f, oy = S / 2f }, k, cx, cy, heading, 1f, p, 0f, 0);
        Bird(new View { cv = kw, ppc = ppc * ss, ox = S / 2f, oy = S / 2f }, k, cx, cy, heading, 1f, p, 0f, 0);
        var bmp = new Bitmap(size, size, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float rb = 0, gb = 0, bb = 0, rw = 0, gw = 0, bw = 0;
                for (int dy = 0; dy < ss; dy++)
                    for (int dx = 0; dx < ss; dx++)
                    {
                        int i = (y * ss + dy) * S + x * ss + dx;
                        rb += kb.R[i]; gb += kb.G[i]; bb += kb.B[i]; rw += kw.R[i]; gw += kw.G[i]; bw += kw.B[i];
                    }
                float n = ss * ss;
                rb /= n; gb /= n; bb /= n; rw /= n; gw /= n; bw /= n;
                float a = 1f - ((rw - rb) + (gw - gb) + (bw - bb)) / 3f;
                a = Math.Max(0f, Math.Min(1f, a));
                if (a < 0.004f) { bmp.SetPixel(x, y, Color.FromArgb(0, 0, 0, 0)); continue; }
                bmp.SetPixel(x, y, Color.FromArgb((int)(a * 255f), (int)Math.Max(0, Math.Min(255, rb / a * 255f)), (int)Math.Max(0, Math.Min(255, gb / a * 255f)), (int)Math.Max(0, Math.Min(255, bb / a * 255f))));
            }
        return bmp;
    }

    static void Stroke(Graphics g, PointF[] pts)
    {
        using (var dark = new Pen(Color.FromArgb(235, 24, 30, 38), 12f))
        using (var light = new Pen(Color.FromArgb(255, 246, 248, 250), 6.5f))
        {
            dark.LineJoin = light.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
            dark.StartCap = dark.EndCap = light.StartCap = light.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            g.DrawLines(dark, pts); g.DrawLines(light, pts);
        }
    }

    static void Crate(Graphics g, float x, float y, float s)
    {
        using (var dark = new SolidBrush(Color.FromArgb(235, 24, 30, 38)))
        using (var fill = new SolidBrush(Color.FromArgb(255, 205, 160, 98)))
        {
            g.FillRectangle(dark, x - 3f, y - 3f, s + 6f, s + 6f);
            g.FillRectangle(fill, x, y, s, s);
        }
        using (var pen = new Pen(Color.FromArgb(255, 120, 84, 44), 2.5f)) { g.DrawLine(pen, x, y, x + s, y + s); g.DrawLine(pen, x + s, y, x, y + s); }
    }

    static PointF[] Pts(params float[] v)
    {
        var r = new PointF[v.Length / 2];
        for (int i = 0; i < r.Length; i++) r[i] = new PointF(v[i * 2], v[i * 2 + 1]);
        return r;
    }

    static void Textures(string dir)
    {
        Directory.CreateDirectory(dir);
        Kit k = Make(RocPaint.Fair);
        using (var b = FromTex(RocPaint.Egg(), 6)) b.Save(Path.Combine(dir, "Egg.png"), System.Drawing.Imaging.ImageFormat.Png);
        using (var b = FromTex(RocPaint.Nest(), 0)) b.Save(Path.Combine(dir, "Nest.png"), System.Drawing.Imaging.ImageFormat.Png);
        foreach (string n in new[] { "Hull_north", "Hull_east", "Hull_south", "Hull_west", "Hull_northm", "Hull_eastm", "Hull_southm", "Hull_westm" })
            using (var b = new Bitmap(16, 16, System.Drawing.Imaging.PixelFormat.Format32bppArgb)) b.Save(Path.Combine(dir, n + ".png"), System.Drawing.Imaging.ImageFormat.Png);
        using (var b = Matte(k, Soar, 0f, 0f, 0.6f, 3.9f, 128)) b.Save(Path.Combine(dir, "World.png"), System.Drawing.Imaging.ImageFormat.Png);

        // name, pose, heading, where her middle is (cells from the middle of the tile), pixels a cell
        var icons = new object[][] {
            new object[] { "Soar", Soar, 0f, 0f, 2.6f, 3.7f },
            new object[] { "Higher", Soar, 0f, 0f, 5.2f, 3.0f },
            new object[] { "Lower", Soar, 0f, 0f, 5.2f, 3.0f },
            new object[] { "Land", Brake, 0f, 0f, 2.8f, 3.5f },
            new object[] { "FlyTo", Soar, 0f, 0f, -7.4f, 1.95f },
            new object[] { "Grab", Brake, 0f, 0f, 4.4f, 3.3f },
            new object[] { "Drop", Soar, 0f, 0f, 6.0f, 3.2f },
            new object[] { "Dive", Stoop, 180f, 0f, 2.4f, 4.6f },
            new object[] { "TakeOff", Soar, 45f, 2.2f, 3.0f, 2.7f },
        };
        foreach (object[] ic in icons)
        {
            string name = (string)ic[0];
            using (var b = Matte(k, (Pose)ic[1], (float)ic[2], (float)ic[3], (float)ic[4], (float)ic[5], 128))
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                if (name == "Soar") Stroke(g, Pts(44f, 120f, 64f, 104f, 84f, 120f));
                else if (name == "Higher") { Stroke(g, Pts(42f, 104f, 64f, 86f, 86f, 104f)); Stroke(g, Pts(42f, 122f, 64f, 104f, 86f, 122f)); }
                else if (name == "Lower") Stroke(g, Pts(42f, 98f, 64f, 118f, 86f, 98f));
                else if (name == "Land") Stroke(g, Pts(22f, 118f, 106f, 118f));
                else if (name == "FlyTo")
                {
                    var arc = new PointF[26];
                    for (int i = 0; i < arc.Length; i++) { double a = (-70 + 300.0 * i / (arc.Length - 1)) * Math.PI / 180.0; arc[i] = new PointF(64f + 34f * (float)Math.Sin(a), 78f - 34f * (float)Math.Cos(a)); }
                    Stroke(g, arc);
                    Stroke(g, Pts(arc[25].X + 14f, arc[25].Y + 3f, arc[25].X, arc[25].Y, arc[25].X + 4f, arc[25].Y + 15f));
                }
                else if (name == "Grab") Crate(g, 51f, 92f, 26f);
                else if (name == "Drop") { Crate(g, 53f, 70f, 22f); Stroke(g, Pts(64f, 102f, 64f, 121f)); Stroke(g, Pts(54f, 112f, 64f, 122f, 74f, 112f)); }
                else if (name == "Dive") { Stroke(g, Pts(64f, 108f, 64f, 122f)); Stroke(g, Pts(40f, 122f, 24f, 110f)); Stroke(g, Pts(88f, 122f, 104f, 110f)); Stroke(g, Pts(20f, 123f, 108f, 123f)); }
                else if (name == "TakeOff")
                {
                    var arc = new PointF[24];
                    for (int i = 0; i < arc.Length; i++) { double a = (-36 + 72.0 * i / (arc.Length - 1)) * Math.PI / 180.0; arc[i] = new PointF(64f + 100f * (float)Math.Sin(a), 208f - 100f * (float)Math.Cos(a)); }
                    Stroke(g, arc);
                }
                b.Save(Path.Combine(dir, name + ".png"), System.Drawing.Imaging.ImageFormat.Png);
            }
        }
        Console.WriteLine("textures written to " + dir);
    }

    public static void Main(string[] a)
    {
        if (a.Length > 1 && a[1] == "tex") { Textures(a[0]); return; }
        string outDir = a[0];
        var sw = System.Diagnostics.Stopwatch.StartNew();
        Kit fair = Make(RocPaint.Fair), dark = Make(RocPaint.Mourning);
        Tex egg = T(RocPaint.Egg()), nest = T(RocPaint.Nest()), chick = T(RocPaint.Chick()), petrel = T(RocPaint.Petrel());
        Console.WriteLine("painted in " + sw.ElapsedMilliseconds + " ms");

        // 1: soaring, close
        {
            var v = new View { cv = Ground(2100, 1300, 5000f, 2f, 3f), ppc = 50f, ox = 1050f, oy = 640f };
            Whole(v, fair, 0f, 0.5f, 0f, 1f, Soar, -14f, 3.2f, -4.2f, 0.42f, 9);
            v.cv.Save(Path.Combine(outDir, "carey_soaring.png"), 1);
            Caption(Path.Combine(outDir, "carey_soaring.png"), new[] { new object[] { "Mother Carey, in fair weather", 40f, 1230f, 34f, 0 } }, 0f, 0f, 0f);
        }
        // 2: in mourning, close
        {
            var v = new View { cv = Ground(2100, 1300, 5000f, -2f, -1f), ppc = 50f, ox = 1050f, oy = 640f };
            var rnd = new Random(5);
            for (int i = 0; i < 26; i++)
            {
                float px = -19f + 38f * (float)rnd.NextDouble(), py = -11f + 22f * (float)rnd.NextDouble();
                double h = (-20 + 40 * rnd.NextDouble()) * Math.PI / 180.0;
                v.Quad(petrel, px, py, (float)Math.Sin(h), (float)Math.Cos(h), 2.6f * 0.55f, 2f * 0.55f);
            }
            Whole(v, dark, 0f, 0.5f, 0f, 1f, Glide, 10f, 3.2f, -4.2f, 0.5f, 9);
            v.cv.Save(Path.Combine(outDir, "carey_mourning.png"), 1);
            Caption(Path.Combine(outDir, "carey_mourning.png"), new[] { new object[] { "Mother Carey, in mourning", 40f, 1230f, 34f, 0 } }, 0f, 0f, 0f);
        }
        // 3: the sheet
        {
            var v = new View { cv = Ground(3300, 2160, 1500f, 0.52f, 0.86f), ppc = 30f, ox = 0f, oy = 0f };
            // a boat and its crew, for scale, under the stoop
            Disc(v, 53.4f, -40.6f, 3.4f, 0f, 0f, 0f, 0.18f);
            Hull(v, 53f, -43.6f, 1.6f, 6.4f);
            Person(v, 52.4f, -39.4f, 0.3f, 0.45f, 0.7f); Person(v, 53.7f, -41.6f, 0.7f, 0.3f, 0.25f);
            // the nest, the egg, the chick, and two of your people keeping their distance
            v.Quad(nest, 66f, -60.5f, 0.2f, 1f, 11f, 11f);
            v.Quad(egg, 66.2f, -60.3f, 0.5f, 1f, 3.2f, 3.8f);
            v.Quad(chick, 58.4f, -65.2f, -0.5f, 1f, 4.4f, 5f);
            Person(v, 52.5f, -62.5f, 0.55f, 0.5f, 0.3f); Person(v, 54.3f, -66.4f, 0.35f, 0.5f, 0.4f);

            Whole(v, fair, 21f, -17f, 24f, 1f, Soar, -16f, 4.5f, -6.5f, 0.38f, 12);
            Whole(v, fair, 53f, -24f, 178f, 1f, Stoop, 0f, 1.6f, -2.2f, 0.46f, 6);
            Whole(v, fair, 22f, -52f, -8f, 1f, Brake, 8f, 1.0f, -1.4f, 0.5f, 4);
            Whole(v, fair, 84f, -60f, -28f, 1f, Folded, 30f, 0.5f, -0.7f, 0.5f, 3);
            var rnd = new Random(12);
            for (int i = 0; i < 34; i++)
            {
                float px = 66f + 42f * (float)rnd.NextDouble(), py = -3f - 36f * (float)rnd.NextDouble();
                double h = (-50 + 40 * rnd.NextDouble()) * Math.PI / 180.0;
                v.Quad(petrel, px, py, (float)Math.Sin(h), (float)Math.Cos(h), 2.6f * 0.75f, 2f * 0.75f);
            }
            Whole(v, dark, 88f, -19f, -30f, 1f, Glide, 12f, 4.5f, -6.5f, 0.45f, 12);
            v.cv.Save(Path.Combine(outDir, "carey_sheet.png"), 1);
            Caption(Path.Combine(outDir, "carey_sheet.png"), new[] {
                new object[] { "Mother Carey", 60f, 34f, 76f, 1 },
                new object[] { "the fifth leviathan: a storm gull the size of a roc", 66f, 126f, 30f, 0 },
                new object[] { "10 tiles", 380f, 186f, 24f, 0 },
                new object[] { "Soaring. This high, only her shadow reaches you.", 150f, 905f, 30f, 0 },
                new object[] { "The stoop: wings shut, straight down onto a boat", 1300f, 262f, 30f, 0 },
                new object[] { "Braking to snatch: everything spread, talons out", 90f, 1905f, 30f, 2 },
                new object[] { "Her nest: eleven tiles of driftwood and stolen", 1560f, 2040f, 28f, 2 },
                new object[] { "things, one egg a year, and what hatches", 1560f, 2076f, 28f, 2 },
                new object[] { "your people, to scale", 1300f, 1985f, 24f, 2 },
                new object[] { "Folded, on guard", 2730f, 1690f, 30f, 2 },
                new object[] { "Her chickens arrive first: storm petrels", 1980f, 1215f, 30f, 0 },
                new object[] { "In mourning: what comes back if you take the egg", 2330f, 1120f, 30f, 0 },
            }, 66f, 204f, 300f);
        }
        // 4: the one you raised: young, and grown with the deck on her back
        {
            Kit young = Make(RocPaint.Juvenile), mount = Make(RocPaint.Fair);
            mount.deck = T(RocPaint.Howdah());
            var v = new View { cv = Ground(2600, 1300, 5000f, 2f, 3f), ppc = 50f, ox = 0f, oy = 0f };
            Whole(v, mount, 19f, -12.4f, 0f, 1f, Soar, -10f, 2.4f, -3.2f, 0.42f, 8);
            Person(v, 18.5f, -11.6f, 0.3f, 0.45f, 0.7f); Person(v, 19.5f, -13.4f, 0.7f, 0.3f, 0.25f); Person(v, 18.5f, -14.5f, 0.35f, 0.5f, 0.4f);
            Whole(v, young, 43.5f, -15f, -20f, 0.45f, Glide, 12f, 1.2f, -1.6f, 0.4f, 5);
            v.cv.Save(Path.Combine(outDir, "carey_mount.png"), 1);
            Caption(Path.Combine(outDir, "carey_mount.png"), new[] {
                new object[] { "Grown, with the deck: two tiles by four, and three of your people aboard", 40f, 1230f, 32f, 0 },
                new object[] { "Young: mottled, and not yet half her size", 1830f, 1040f, 32f, 0 } }, 0f, 0f, 0f);
        }
        Console.WriteLine("done in " + sw.ElapsedMilliseconds + " ms");
    }
}
