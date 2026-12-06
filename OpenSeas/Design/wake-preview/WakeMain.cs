// A mock of ShipWake.Draw (same numbers): two hulls under way, one fast on a gentle turn, one slow.
using System;
using System.Collections.Generic;
using OpenSeas;
public static class WakeMain
{
    static Tex T(FeederTex t) { return new Tex { W = t.W, H = t.H, Px = t.Px }; }
    class Puff { public float x, z, vx, vz, born, life, s0, s1, a, rot; public int tex; }
    public static void Main(string[] a)
    {
        Tex[] foam = { T(FeederPaint.ShipFoam(1)), T(FeederPaint.ShipFoam(2)), T(FeederPaint.ShipFoam(3)) };
        Tex bowA = T(FeederPaint.BowWave(1)), bowB = T(FeederPaint.BowWave(2));
        int ppc = 60; var cv = new Canvas(60 * ppc, 34 * ppc, 0.19f, 0.29f, 0.34f);
        var rnd = new Random(3);
        for (int ship = 0; ship < 2; ship++)
        {
            float speed = ship == 0 ? 2.6f : 0.9f, wid = 5f, len = 14f;
            float k = Math.Max(0f, Math.Min(1f, (speed - 0.2f) / 2.3f));
            var puffs = new List<Puff>();
            float x = 14f + 30f * ship, z = -30f, ang = ship == 0 ? -0.35f : 0f, clock = 0f, dS = 0, dB = 0, dSd = 0;
            float dx = 0, dz = 1;
            for (int step = 0; step < 60 * 9; step++)
            {
                float dt = 1f / 60f; clock += dt;
                ang += (ship == 0 ? 0.09f : 0f) * dt;
                dx = (float)Math.Sin(ang); dz = (float)Math.Cos(ang);
                x += dx * speed * dt; z += dz * speed * dt;
                float sx = -dz, sz = dx, dist = speed * dt;
                Func<float, float, float> R = (lo, hi) => lo + (float)rnd.NextDouble() * (hi - lo);
                dS += dist; dB += dist; dSd += dist;
                if (dS >= 0.55f) { dS = 0; float o = R(-0.3f, 0.3f) * wid; puffs.Add(new Puff { x = x - dx * len * 0.5f + sx * o, z = z - dz * len * 0.5f + sz * o, vx = -dx * 0.15f, vz = -dz * 0.15f, born = clock, life = 3f + 3f * k, s0 = wid * 0.7f, s1 = wid * 1.5f + 1f, a = 0.3f + 0.5f * k, rot = R(0, 360), tex = rnd.Next(3) }); }
                if (dB >= 0.4f) { dB = 0; for (int sg = -1; sg <= 1; sg += 2) puffs.Add(new Puff { x = x + dx * len * 0.36f + sx * sg * wid * 0.36f, z = z + dz * len * 0.36f + sz * sg * wid * 0.36f, vx = sx * sg * (0.35f + 0.6f * k) - dx * 0.1f, vz = sz * sg * (0.35f + 0.6f * k) - dz * 0.1f, born = clock, life = 1.6f + 1.8f * k, s0 = 0.9f, s1 = 2f + wid * 0.2f, a = 0.25f + 0.6f * k, rot = R(0, 360), tex = rnd.Next(3) }); }
                if (dSd >= 0.5f) { dSd = 0; for (int sg = -1; sg <= 1; sg += 2) { float al = R(-0.4f, 0.3f) * len; puffs.Add(new Puff { x = x + dx * al + sx * sg * wid * 0.5f, z = z + dz * al + sz * sg * wid * 0.5f, vx = sx * sg * 0.25f, vz = sz * sg * 0.25f, born = clock, life = 1f + 0.8f * k, s0 = 0.8f, s1 = 1.6f, a = 0.2f + 0.4f * k, rot = R(0, 360), tex = rnd.Next(3) }); } }
            }
            var sc = new FScene { cv = cv, ppc = ppc, ox = 0, oy = 0 };
            foreach (Puff p in puffs)
            {
                float age = (clock - p.born) / p.life; if (age >= 1f) continue;
                float grow = 1f - (1f - age) * (1f - age), size = p.s0 + (p.s1 - p.s0) * grow;
                float al = p.a * Math.Min(1f, age / 0.08f) * (float)Math.Pow(1f - age, 1.5);
                al = (float)Math.Round(al * 10f) / 10f;
                if (al <= 0f) continue;
                sc.Quad(foam[p.tex], p.x + p.vx * age * p.life, p.z + p.vz * age * p.life, size, p.rot, al);
            }
            // bow wave
            {
                float across = wid * 2.3f + 1.2f, along = wid * 1.8f + 1.2f;
                float bx = x + dx * len * 0.5f - dx * along * 0.3f, bz = z + dz * len * 0.5f - dz * along * 0.3f;
                float rx = dz, rz = -dx;
                Func<float, float, float[]> P = (px, pz) => new[] { px * ppc, -pz * ppc };
                foreach (Tex bt in new[] { bowA, bowB })
                    cv.Quad(bt, P(bx - rx * across / 2 - dx * along / 2, bz - rz * across / 2 - dz * along / 2), P(bx + rx * across / 2 - dx * along / 2, bz + rz * across / 2 - dz * along / 2),
                        P(bx - rx * across / 2 + dx * along / 2, bz - rz * across / 2 + dz * along / 2), P(bx + rx * across / 2 + dx * along / 2, bz + rz * across / 2 + dz * along / 2),
                        new[] { 0f, 0f }, new[] { 1f, 0f }, new[] { 0f, 1f }, new[] { 1f, 1f }, k * 0.7f, false, 1f, 1f, 1f);
                // a plain hull so the foam can be judged against it
                var hull = new Tex { W = 64, H = 128, Px = new byte[64 * 128 * 4] };
                for (int yy = 0; yy < 128; yy++) for (int xx = 0; xx < 64; xx++)
                {
                    float u = (xx + 0.5f) / 64f * 2f - 1f, v = (yy + 0.5f) / 128f;
                    float w = v > 0.55f ? (float)Math.Sqrt(Math.Max(0f, 1f - Math.Pow((v - 0.55f) / 0.45f, 2.0))) : 0.93f + 0.07f * v / 0.55f;
                    int q = (yy * 64 + xx) * 4; bool inH = Math.Abs(u) < w * 0.95f;
                    hull.Px[q] = 150; hull.Px[q + 1] = 96; hull.Px[q + 2] = 52; hull.Px[q + 3] = (byte)(inH ? 255 : 0);
                }
                cv.Quad(hull, P(x - rx * wid / 2 - dx * len / 2, z - rz * wid / 2 - dz * len / 2), P(x + rx * wid / 2 - dx * len / 2, z + rz * wid / 2 - dz * len / 2),
                    P(x - rx * wid / 2 + dx * len / 2, z - rz * wid / 2 + dz * len / 2), P(x + rx * wid / 2 + dx * len / 2, z + rz * wid / 2 + dz * len / 2),
                    new[] { 0f, 0f }, new[] { 1f, 0f }, new[] { 0f, 1f }, new[] { 1f, 1f }, 1f, false, 1f, 1f, 1f);
            }
        }
        cv.Save(a[0] + "/wake.png", 2);
    }
}
