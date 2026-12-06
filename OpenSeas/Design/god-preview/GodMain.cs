// Renders God as the drawer will compose him: over the top of a 200-cell-wide arena, arms down both borders.
using System;
using OpenSeas;
public static class GodMain
{
    static Tex T(FeederTex t) { return new Tex { W = t.W, H = t.H, Px = t.Px }; }
    static float ppc;
    static float[] P(float x, float y) { return new[] { (x + 100f) * ppc, (y + 30f) * ppc }; }

    static void Rect(Canvas cv, Tex t, float x, float y, float w, float h, float alpha)
    {
        cv.Quad(t, P(x, y + h), P(x + w, y + h), P(x, y), P(x + w, y), new[] { 0f, 0f }, new[] { 1f, 0f }, new[] { 0f, 1f }, new[] { 1f, 1f }, alpha, false, 1f, 1f, 1f);
    }
    static void Rot(Canvas cv, Tex t, float cx, float cy, float dx, float dy, float w, float h, bool mirror)
    {
        float m = (float)Math.Sqrt(dx * dx + dy * dy); dx /= m; dy /= m;
        float rx = dy, ry = -dx;
        if (mirror) { rx = -rx; ry = -ry; }
        cv.Quad(t, P(cx + dx * h / 2 - rx * w / 2, cy + dy * h / 2 - ry * w / 2), P(cx + dx * h / 2 + rx * w / 2, cy + dy * h / 2 + ry * w / 2),
            P(cx - dx * h / 2 - rx * w / 2, cy - dy * h / 2 - ry * w / 2), P(cx - dx * h / 2 + rx * w / 2, cy - dy * h / 2 + ry * w / 2),
            new[] { 0f, 0f }, new[] { 1f, 0f }, new[] { 0f, 1f }, new[] { 1f, 1f }, 1f, false, 1f, 1f, 1f);
    }
    // an arm: shoulder -> elbow -> wrist, then the hand; side = -1 left, 1 right
    static void Arm(Canvas cv, Tex sleeve, Tex hand, Tex watch, int side, float wx, float wy, float hdx, float hdy)
    {
        float sx = side * 89f, sy = 11f;
        float ex = (sx + wx) * 0.5f + side * 9f, ey = (sy + wy) * 0.5f;
        const int N = 40;
        float[] pl = null, pr = null; float pv = 0f; float ldx = 0, ldy = 1, lx = sx, ly = sy;
        for (int i = 0; i <= N; i++)
        {
            float f = i / (float)N, a = (1 - f) * (1 - f), b = 2 * f * (1 - f), c = f * f;
            float x = a * sx + b * ex + c * wx, y = a * sy + b * ey + c * wy;
            float dx = 2 * (1 - f) * (ex - sx) + 2 * f * (wx - ex), dy = 2 * (1 - f) * (ey - sy) + 2 * f * (wy - ey);
            float m = (float)Math.Sqrt(dx * dx + dy * dy); dx /= m; dy /= m;
            float rx = dy, ry = -dx, w = GodPaint.SleeveWidth * 0.5f;
            float[] q0 = P(x - rx * w, y - ry * w), q1 = P(x + rx * w, y + ry * w);
            float v = 1f - f;
            if (pl != null) cv.Quad(sleeve, pl, pr, q0, q1, new[] { 0f, pv }, new[] { 1f, pv }, new[] { 0f, v }, new[] { 1f, v }, 1f, false, 1f, 1f, 1f);
            pl = q0; pr = q1; pv = v; ldx = dx; ldy = dy; lx = x; ly = y;
        }
        if (watch != null) Rot(cv, watch, lx - ldx * 6.5f, ly - ldy * 6.5f, ldx, ldy, GodPaint.WatchSize[0], GodPaint.WatchSize[1], false);
        Rot(cv, hand, wx + hdx * 9f, wy + hdy * 9f, hdx, hdy, GodPaint.HandSize, GodPaint.HandSize, side > 0);
    }

    public static void Main(string[] a)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        Tex shell = T(GodPaint.Shell()), torso = T(GodPaint.Torso()), sleeve = T(GodPaint.Sleeve()), open = T(GodPaint.Hand(false)), fist = T(GodPaint.Hand(true)), watch = T(GodPaint.Watch());
        GodFace[] faces = { GodPaint.Calm, GodPaint.Stern, GodPaint.Speaking, GodPaint.Wrath, GodPaint.Mad };
        Tex[] heads = new Tex[faces.Length];
        for (int i = 0; i < faces.Length; i++) heads[i] = T(GodPaint.Head(faces[i]));
        Console.WriteLine("God painted in " + sw.ElapsedMilliseconds + " ms");
        // 1. over the arena: the whole of him, docile, arms down both borders to half way
        {
            ppc = 16f; var cv = new Canvas((int)(200 * ppc), (int)(150 * ppc), 0.19f, 0.29f, 0.34f);
            // a little land, so the scale reads: a shore across the lower part
            for (int y = 0; y < cv.H; y++) for (int x = 0; x < cv.W; x++)
            {
                float wy = y / ppc - 30f, wx = x / ppc - 100f;
                if (wy < 0f) { int i = y * cv.W + x; cv.R[i] = 0.03f; cv.G[i] = 0.03f; cv.B[i] = 0.04f; }        // beyond the top border: nothing
                else if (wy > 78f + 9f * Math.Sin(wx * 0.05f)) { int i = y * cv.W + x; cv.R[i] = 0.5f; cv.G[i] = 0.46f; cv.B[i] = 0.35f; }
            }
            Rect(cv, shell, GodPaint.ShellRect[0], GodPaint.ShellRect[1], GodPaint.ShellRect[2], GodPaint.ShellRect[3], 1f);
            Rect(cv, torso, GodPaint.TorsoRect[0], GodPaint.TorsoRect[1], GodPaint.TorsoRect[2], GodPaint.TorsoRect[3], 1f);
            Arm(cv, sleeve, open, null, -1, -90f, 86f, 0.12f, 1f);
            Arm(cv, sleeve, open, watch, 1, 90f, 86f, -0.12f, 1f);
            Rect(cv, heads[0], GodPaint.HeadRect[0], GodPaint.HeadRect[1], GodPaint.HeadRect[2], GodPaint.HeadRect[3], 1f);
            cv.Save(a[0] + "/god_arena.png", 2);
        }
        // 2. his faces, close
        {
            ppc = 26f; var cv = new Canvas((int)(5 * 56 * ppc), (int)(96 * ppc), 0.19f, 0.29f, 0.34f);
            for (int k = 0; k < faces.Length; k++)
            {
                float ox = -100f + 28f + 56f * k;
                Rect(cv, shell, ox + GodPaint.ShellRect[0], GodPaint.ShellRect[1], GodPaint.ShellRect[2], GodPaint.ShellRect[3], 1f);
                // the middle of the torso only
                cv.Quad(torso, P(ox - 28f, 64f), P(ox + 28f, 64f), P(ox - 28f, 0f), P(ox + 28f, 0f), new[] { 0.36f, 0f }, new[] { 0.64f, 0f }, new[] { 0.36f, 1f }, new[] { 0.64f, 1f }, 1f, false, 1f, 1f, 1f);
                Rect(cv, heads[k], ox + GodPaint.HeadRect[0], GodPaint.HeadRect[1], GodPaint.HeadRect[2], GodPaint.HeadRect[3], 1f);
            }
            cv.Save(a[0] + "/god_faces.png", 2);
        }
        // 3. hands and the watch
        {
            ppc = 30f; var cv = new Canvas((int)(110 * ppc), (int)(70 * ppc), 0.19f, 0.29f, 0.34f);
            Arm(cv, sleeve, open, null, -1, -70f, 8f, 0.2f, 1f);
            Arm(cv, sleeve, fist, watch, 1, -22f, 8f, -0.1f, 1f);
            cv.Save(a[0] + "/god_hands.png", 2);
        }
    }
}
