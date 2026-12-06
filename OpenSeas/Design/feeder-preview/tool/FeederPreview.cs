// Composes the Feeder from its textures the way FeederDrawer does (straight pose, swimming wave included).
using System;
using OpenSeas;

public class FArt
{
    public Tex shadowBody, shadowHam, shadowLimb, ham, hamOpen, body, fin, foamHam, foamBody, wash, washBody, spray, spray2, swell, burst, boil, boil2, ripple;
    public float hamMeshThick;      // > 0: the surfaced hammer is a strip of this constant thickness (the shape is in the texture)
    public bool texStump;           // the scarred hammer's missing arm is in the texture, not cut from the mesh
}

public class FScene
{
    public FArt art; public Canvas cv; public float ppc, ox, oy, time, jaw; public bool fight = true, scarred;
    const int N = 72, NB = 36, M = 20;
    public const float StumpB = -0.28f;
    float[] P(float x, float z) { return new[] { ox + x * ppc, oy - z * ppc }; }
    static float S(float a, float b, float x) { return FeederArt.S(a, b, x); }
    float Sway(float s) { return FeederArt.Sway(s, time, fight); }

    public void Body(Tex t, float s0, float s1, float widthMul, bool bright, float alpha)
    {
        float span = bright ? FeederArt.BrightEnd - FeederArt.BodyStart : FeederArt.BodyLength - FeederArt.BodyStart;
        float[] pl = null, pr = null; float pv = 0f;
        for (int i = 0; i < N; i++)
        {
            float ft = i / (float)(N - 1);
            float s = s0 + (s1 - s0) * (ft * ft * 0.3f + ft * 0.7f);
            float x = Sway(s), z = -s;
            float d = (Sway(s + 0.3f) - Sway(s - 0.3f)) / 0.6f;       // bent tangent: t - lat * d, t = (0,1), lat = (-1,0)
            float tx = d, tz = 1f, m = (float)Math.Sqrt(tx * tx + tz * tz); tx /= m; tz /= m;
            x = -Sway(s);                                            // p += lat0 * sway, lat0 = (-1, 0)
            float sx = -tz, sz = tx;
            float w = FeederArt.WidthAt(s) * 0.5f * widthMul;
            float[] a = P(x - sx * w, z - sz * w), b = P(x + sx * w, z + sz * w);
            float vv = 1f - Math.Max(0f, Math.Min(1f, (s - FeederArt.BodyStart) / span));
            if (pl != null) cv.Quad(t, pl, pr, a, b, new[] { 0f, pv }, new[] { 1f, pv }, new[] { 0f, vv }, new[] { 1f, vv }, alpha, false, 1f, 1f, 1f);
            pl = a; pr = b; pv = vv;
        }
    }

    public float wash, burst = -1f, swell;      // breach effects: water still sheeting off (0..1), age of the burst (0..1), the swell before it
    public void Quad(Tex t, float x, float z, float size, float rotDeg, float alpha)
    {
        double a = rotDeg * Math.PI / 180.0; float c = (float)Math.Cos(a) * size * 0.5f, s = (float)Math.Sin(a) * size * 0.5f;
        cv.Quad(t, P(x - c + s, z - s - c), P(x + c + s, z + s - c), P(x - c - s, z - s + c), P(x + c - s, z + s + c), new[] { 0f, 0f }, new[] { 1f, 0f }, new[] { 0f, 1f }, new[] { 1f, 1f }, alpha, false, 1f, 1f, 1f);
    }
    public void Hammer(Tex t, float widthMul, float spanMul, bool bright, float alpha, bool add = false, bool cutStump = false)
    {
        float half = FeederArt.HammerSpan * 0.5f * spanMul;
        float[] pl = null, pr = null; float pu = 0f;
        for (int k = 0; k < NB; k++)
        {
            float b = -0.995f + 1.99f * k / (NB - 1);
            bool konst = bright && art.hamMeshThick > 0f;
            float th = (konst ? art.hamMeshThick : FeederArt.HammerThickAt(b)) * widthMul;
            float gape = jaw * 2f * S(FeederArt.MawB + 0.25f, 0f, Math.Abs(b));
            if (scarred && (cutStump || !(bright && art.texStump)))
            {
                float cut = S(StumpB - 0.07f, StumpB + 0.01f, b);
                if (!konst && b < StumpB + 0.22f) cut *= 0.5f + 0.5f * (float)Math.Abs(Math.Sin(k * 2.7f + 0.6f));
                th *= cut; gape *= cut;
            }
            float cx = -(b * half), cz = -FeederArt.HammerBack(b);     // sd = (-1, 0) for t = (0, 1)
            float[] back = P(cx, cz - th * 0.5f), front = P(cx, cz + th * 0.5f + gape);
            float u = (b + 1f) * 0.5f;
            if (pl != null) cv.Quad(t, pl, pr, back, front, new[] { pu, 0f }, new[] { pu, 1f }, new[] { u, 0f }, new[] { u, 1f }, alpha, add, 1f, 1f, 1f);
            pl = back; pr = front; pu = u;
        }
    }

    public void Limb(Tex t, int pair, int side, float widthMul, float alpha)
    {
        float sr = FeederArt.LimbRoot[pair];
        float d = (Sway(sr + 0.3f) - Sway(sr - 0.3f)) / 0.6f;
        float rtx = d, rtz = 1f, m = (float)Math.Sqrt(rtx * rtx + rtz * rtz); rtx /= m; rtz /= m;
        float latx = -rtz, latz = rtx;
        float svx = latx * side, svz = latz * side, bx = -rtx, bz = -rtz;
        float px = -Sway(sr) + svx * (FeederArt.WidthAt(sr) * 0.5f * FeederArt.LimbRootOut[pair]), pz = -sr + svz * (FeederArt.WidthAt(sr) * 0.5f * FeederArt.LimbRootOut[pair]);
        float len = FeederArt.LimbLen[pair], beat = fight ? 1.6f : 1f;
        float[] xs = new float[M + 1], zs = new float[M + 1], ws = new float[M + 1];
        for (int j = 0; j <= M; j++)
        {
            float f = j / (float)M;
            float th = FeederArt.LimbAngle[pair] + FeederArt.LimbCurl[pair] * f + FeederArt.LimbWave[pair] * f * (float)Math.Sin(time * 1.1f * beat - f * 5f + FeederArt.LimbPhase[pair] + side * 0.7f);
            float rad = th * (float)Math.PI / 180f;
            float dx = bx * (float)Math.Cos(rad) + svx * (float)Math.Sin(rad), dz = bz * (float)Math.Cos(rad) + svz * (float)Math.Sin(rad);
            xs[j] = px; zs[j] = pz; ws[j] = FeederArt.LimbWidthAt(pair, f);
            px += dx * (len / M); pz += dz * (len / M);
        }
        float[] pl = null, pr = null; float pf = 0f;
        for (int j = 0; j <= M; j++)
        {
            int a = Math.Max(0, j - 1), b = Math.Min(M, j + 1);
            float dx = xs[b] - xs[a], dz = zs[b] - zs[a], mm = (float)Math.Sqrt(dx * dx + dz * dz); dx /= mm; dz /= mm;
            float ppx = -dz, ppz = dx, w = ws[j] * 0.5f * widthMul;
            float[] v0 = P(xs[j] + ppx * w, zs[j] + ppz * w), v1 = P(xs[j] - ppx * w, zs[j] - ppz * w);
            float f = j / (float)M;
            if (pl != null) cv.Quad(t, pl, pr, v0, v1, new[] { 1f, pf }, new[] { 0f, pf }, new[] { 1f, f }, new[] { 0f, f }, alpha, false, 1f, 1f, 1f);
            pl = v0; pr = v1; pf = f;
        }
    }

    // the drawer's composition. surface: -1 deep .. 1 fully up
    public void Feeder(float surface, bool brightFins)
    {
        float depth = Math.Max(0f, Math.Min(1f, -surface));
        float coreA = 0.9f + (0.42f - 0.9f) * (float)Math.Pow(depth, 0.8f), haloW = 1.3f + 0.3f * depth;
        for (int pair = 0; pair < 2; pair++) for (int side = -1; side <= 1; side += 2) { Limb(art.shadowLimb, pair, side, haloW, coreA * 0.3f); Limb(art.shadowLimb, pair, side, 1f, coreA * 0.95f); }
        Body(art.shadowBody, FeederArt.BodyStart, FeederArt.BodyLength + 1.5f, haloW, false, coreA * 0.34f);
        Body(art.shadowBody, FeederArt.BodyStart, FeederArt.BodyLength, 1f, false, coreA);
        Hammer(art.shadowHam, haloW, 1.06f, false, coreA * 0.34f);
        Hammer(art.shadowHam, 1f, 1f, false, coreA);
        if (swell > 0.01f && art.swell != null) Hammer(art.swell, FeederPaint.FoamThickMul, FeederPaint.FoamSpanMul, true, swell, false, false);
        if (burst >= 0f && burst < 1f && art.burst != null) { float ez = 1f - (1f - burst) * (1f - burst); Hammer(art.burst, FeederPaint.FoamThickMul * (1f + 1.1f * ez), FeederPaint.FoamSpanMul * (1f + 0.22f * ez), true, (float)Math.Pow(1f - burst, 1.3) * 0.95f, false, false); }
        if (surface <= 0f) return;
        float neckEnd = 3f + 12f * surface;
        if (brightFins) for (int pair = 0; pair < 2; pair++) for (int side = -1; side <= 1; side += 2) Limb(art.fin, pair, side, 1.05f, 1f);
        float solidEnd = Math.Max(FeederArt.BodyStart + 0.2f, neckEnd - 5f);
        if (art.foamBody != null) Body(art.foamBody, FeederArt.BodyStart, solidEnd, FeederPaint.FoamBodyMul, true, 0.85f);
        if (art.foamHam != null) Hammer(art.foamHam, FeederPaint.FoamThickMul, FeederPaint.FoamSpanMul, true, 0.85f, false, false);
        Body(art.body, FeederArt.BodyStart, solidEnd, 1f, true, 1f);
        float[] fa = { 0.7f, 0.42f, 0.18f };
        for (int k = 0; k < 3; k++) Body(art.body, solidEnd + (neckEnd - solidEnd) * k / 3f - 0.02f, solidEnd + (neckEnd - solidEnd) * (k + 1) / 3f, 1f, true, fa[k]);
        float ha = Math.Min(1f, surface * 6f);
        Hammer(art.ham, 1f, 1f, true, ha);
        if (jaw > 0.01f) Hammer(art.hamOpen, 1f, 1f, true, Math.Min(1f, jaw * 1.5f) * ha);
        if (wash > 0.01f && art.wash != null) { Hammer(art.wash, 1f, 1f, true, wash * 0.9f); Body(art.washBody, FeederArt.BodyStart, solidEnd, 1f, true, wash * 0.9f); }
        if (burst >= 0f && burst < 0.75f && art.spray != null)
            for (int q = 0; q < 9; q++)
            {
                float b = -0.9f + 0.225f * q, age = burst / 0.75f, ez = 1f - (1f - age) * (1f - age);
                if (scarred && b < StumpB) continue;
                float sx = -(b * 11f), sz = -FeederArt.HammerBack(b) + (q % 2 == 0 ? 1f : -1f) * FeederArt.HammerThickAt(b) * 0.42f;
                Quad(q % 2 == 0 ? art.spray : art.spray2, sx, sz, (3.5f + 6f * ez) * (0.8f + 0.4f * ((q * 37) % 10) / 10f), q * 67f, (1f - age) * 0.95f);
            }
    }
}

public static class FeederSheets
{
    const float SR = 0.19f, SG = 0.29f, SB = 0.34f;
    public static void Render(FArt n, FArt s, string dir, string tag)
    {
        {   // the whole animal in a fight: front out of the water, mouth shut / open
            int ppc = 40; var cv = new Canvas(110 * ppc, 66 * ppc, SR, SG, SB);
            for (int k = 0; k < 2; k++)
            {
                var sc = new FScene { art = k == 0 ? n : (s ?? n), cv = cv, ppc = ppc, ox = (27f + 55f * k) * ppc, oy = 7f * ppc, jaw = k == 0 ? 0f : 1f, scarred = k == 1 && s != null, time = 1.3f };
                sc.Feeder(0.85f, false);
            }
            cv.Save(dir + "/" + tag + "_full.png", 2);
        }
        for (int k = 0; k < 4; k++)
        {   // the hammer and neck close up
            if (k >= 2 && s == null) break;
            int ppc = 110; var cv = new Canvas(28 * ppc, 22 * ppc, SR, SG, SB);
            var sc = new FScene { art = k < 2 ? n : s, cv = cv, ppc = ppc, ox = 14f * ppc, oy = 7.5f * ppc, jaw = k % 2, scarred = k >= 2, time = 1.3f };
            sc.Feeder(1f, false);
            cv.Save(dir + "/" + tag + "_head" + k + ".png", 2);
        }
        {   // leaping: everything bright
            int ppc = 36; var cv = new Canvas(56 * ppc, 40 * ppc, SR, SG, SB);
            var sc = new FScene { art = n, cv = cv, ppc = ppc, ox = 28f * ppc, oy = 7f * ppc, time = 0.4f };
            sc.Feeder(1f, true);
            cv.Save(dir + "/" + tag + "_fins.png", 2);
        }
    }
}
public static class FeederBreach
{
    // six moments of it breaking the surface: the swell, the burst, the water sheeting off
    public static void Render(FArt n, string dir, string tag)
    {
        int ppc = 30; var cv = new Canvas(3 * 34 * ppc, 2 * 24 * ppc, 0.19f, 0.29f, 0.34f);
        float[] surf = { -0.25f, -0.03f, 0.08f, 0.25f, 0.5f, 0.85f }, swell = { 0.35f, 0.8f, 0.3f, 0f, 0f, 0f }, burst = { -1f, -1f, 0.08f, 0.3f, 0.65f, -1f }, wash = { 0f, 0f, 0.95f, 0.75f, 0.4f, 0f };
        for (int k = 0; k < 6; k++)
        {
            var sc = new FScene { art = n, cv = cv, ppc = ppc, ox = (17f + 34f * (k % 3)) * ppc, oy = (9f + 24f * (k / 3)) * ppc, time = 1.3f, swell = swell[k], burst = burst[k], wash = wash[k] };
            sc.Feeder(surf[k], false);
        }
        cv.Save(dir + "/" + tag + "_breach.png", 2);
        var c2 = new Canvas(4 * 300, 300, 0.19f, 0.29f, 0.34f);
        var s2 = new FScene { art = n, cv = c2, ppc = 1f, ox = 0f, oy = 0f };
        s2.Quad(n.boil, 150f, -150f, 280f, 0f, 0.9f); s2.Quad(n.boil2, 450f, -150f, 280f, 0f, 0.9f); s2.Quad(n.spray, 750f, -150f, 280f, 0f, 1f); s2.Quad(n.ripple, 1050f, -150f, 280f, 0f, 1f);
        c2.Save(dir + "/" + tag + "_water.png", 1);
    }
}
