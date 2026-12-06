// Renders the anomalies' long bodies: each straight, then a few bent the way they trail in the game.
using System;
using OpenSeas;
public static class AnomalyMain
{
    static Tex T(FeederTex t) { return new Tex { W = t.W, H = t.H, Px = t.Px }; }

    // a ribbon: the head point at (hx, hz) heading up, the body trailing behind along a curve
    static void Ribbon(Canvas cv, Tex t, LongSpec sp, float ppc, float hx, float hz, float curve, float alpha, float s0 = 0f, float s1 = -1f)
    {
        if (s1 < 0f) s1 = sp.length;
        const int N = 64;
        float[] pl = null, pr = null; float pv = 0f;
        for (int i = 0; i < N; i++)
        {
            float s = s0 + (s1 - s0) * i / (N - 1);
            float x = hx + curve * (float)Math.Sin(s * 0.45f) * 1.6f, z = hz - s;
            float dx = curve * (float)Math.Cos(s * 0.45f) * 1.6f * 0.45f, dz = -1f, m = (float)Math.Sqrt(dx * dx + dz * dz);
            float tx = -dx / m, tz = -dz / m, sx = -tz, sz = tx, w = sp.meshWidth * 0.5f;
            float[] a = { (x - sx * w) * ppc, -(z - sz * w) * ppc }, b = { (x + sx * w) * ppc, -(z + sz * w) * ppc };
            float v = 1f - s / sp.length;
            if (pl != null) cv.Quad(t, pl, pr, a, b, new[] { 0f, pv }, new[] { 1f, pv }, new[] { 0f, v }, new[] { 1f, v }, alpha, false, 1f, 1f, 1f);
            pl = a; pr = b; pv = v;
        }
    }

    public static void Main(string[] a)
    {
        string[] skins = { "Gorge", "Hail", "PatientGuest", "Again", "Underfoot" };
        int ppc = 96;
        var cv = new Canvas(46 * ppc, 15 * ppc, 0.19f, 0.29f, 0.34f);
        // a strip of shore on the right, to judge them on land too
        for (int y = 0; y < cv.H; y++) for (int x = 33 * ppc; x < cv.W; x++) { int i = y * cv.W + x; float n = 0.95f + 0.05f * (float)Math.Sin(x * 0.05f) * (float)Math.Cos(y * 0.07f); cv.R[i] = 0.55f * n; cv.G[i] = 0.5f * n; cv.B[i] = 0.39f * n; }
        float cx = 3f;
        foreach (string k in skins)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            LongSpec sp = AnomalyPaint.Spec(k);
            Tex t = T(AnomalyPaint.Long(k));
            Console.WriteLine(k + ": " + t.W + "x" + t.H + " in " + sw.ElapsedMilliseconds + " ms");
            Tex dark = T(LeviathanArt.Shadow(new FeederTex { W = t.W, H = t.H, Px = t.Px }, 2));
            Ribbon(cv, t, sp, ppc, cx, -1f, 0f, 1f);
            cx += sp.meshWidth + 0.6f;
            if (k == "Gorge" || k == "Hail")
            {
                // as it lies in the water: the front out, the rest a shadow under the surface
                Ribbon(cv, dark, sp, ppc, cx + 1.4f, -1f, 0.9f, 0.9f);
                Ribbon(cv, t, sp, ppc, cx + 1.4f, -1f, 0.9f, 1f, 0f, sp.length * 0.5f);
                cx += sp.meshWidth + 2.4f;
            }
        }
        // on the shore: the Again and Underfoot
        Ribbon(cv, T(AnomalyPaint.Long("Again")), AnomalyPaint.Spec("Again"), ppc, 36f, -2f, 0.5f, 1f);
        Ribbon(cv, T(AnomalyPaint.Long("Underfoot")), AnomalyPaint.Spec("Underfoot"), ppc, 41f, -1f, -0.4f, 1f);
        Ribbon(cv, T(AnomalyPaint.Long("PatientGuest")), AnomalyPaint.Spec("PatientGuest"), ppc, 43.6f, -4.5f, 0.8f, 1f);
        cv.Save(a[0] + "/long.png", 2);
    }
}
