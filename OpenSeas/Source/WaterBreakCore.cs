// How something big breaks the sea's surface, worked out in plain C# (no engine types: it also runs outside the game,
// where Design\water-preview renders it). WaterBreak.cs turns what this builds into meshes and draws them.
//
// A "cutter" is anything standing through the surface: a ship's hull, the Feeder's hammer and neck, the Devil Whale's
// head. Its waterline is an oriented superellipse (pointed, round or blunt at each end), or the edge of a set of cells
// (a raft's or a barge's deck). Each frame it reports where it is and which way it faces; from how it moves, it lays
// soft puffs of foam on the sea:
//   * white water at the bow, thrown off its front and sides, which the hull then sails past (so it pours back along
//     both sides by itself); at rest only a little laps at it;
//   * the wake: puffs dropped behind the stern as it goes, spreading, drifting apart and fading where they were left;
//   * the two arms of the V: faint puffs running outward from its shoulders;
//   * spray: drops flung up at the bow that arc and fall back, leaving a fleck of foam where they land;
//   * a burst (when something surfaces or slams down): a ring of foam racing outward, with spray thrown out.
// Foam was drawn as long textured ribbons before. They striped along their length, folded over themselves on a turn,
// zig-zagged as the heading wobbled and ended in hard white wedges (the user, 11 Dec: "every part of it is disgusting
// to look at"). Puffs overlap into one soft surface and cannot do any of that.
// Everything is a quad with one of a few textures and one of Steps alpha levels (the game's queued draws keep their
// material, so alpha is chosen by picking one of several materials, not per vertex); quads of the same texture,
// level and height go into one strip, drawn as one mesh.
using System;
using System.Collections.Generic;

namespace OpenSeas
{
    public class WbShape
    {
        public float front = 1f, back = 1f, half = 0.5f;     // cells from the centre to the bow, to the stern, to each side
        public float frontPow = 2f, backPow = 2f;            // < 2 pointed, 2 round, > 2 blunt
        public float wake = 1f;                              // how much wake it leaves (a hammer pushing a wall of water: more)
        // Optional: the waterline is the edge of these cells instead (a raft or barge, any shape it was built in).
        // mask[z * maskW + x], one cell a cell; (maskCx, maskCz) is the point of it at the cutter's centre, and
        // (axX, axZ) / (azX, azZ) which way on the sea its +x and +z run. With a mask, front/back/half are worked out
        // from it (and the cutter's facing need not have anything to do with it: a raft goes the way it is going).
        public bool[] mask;
        public int maskW, maskH;
        public float maskCx, maskCz, axX = 1f, axZ, azX, azZ = 1f;
    }

    public class WbStrip
    {
        public int tex, level, n;          // texture, alpha level (1 .. Steps), vertices used
        public int layer;                  // 0 on the water, 1 against the cutter (its own height), 2 in the air
        public float y;                    // the cutter's height for layer 1
        public bool quads = true;          // every 4 vertices one quad, corners clockwise seen from above
        public float[] v = new float[64 * 4];     // x, z, u, v per vertex
        public void Clear(int tex, int level, int layer, float y) { this.tex = tex; this.level = level; this.layer = layer; this.y = y; n = 0; }
        public void Add(float x, float z, float u, float w)
        {
            if ((n + 1) * 4 > v.Length) Array.Resize(ref v, v.Length * 2);
            int i = n * 4; v[i] = x; v[i + 1] = z; v[i + 2] = u; v[i + 3] = w; n++;
        }
    }

    public class WaterBreakCore
    {
        public const int Steps = 32;          // alpha levels (each its own material)
        public const int TexWake = 0, TexBand = 1, TexSpray = 2, TexFleck = 3, TexCount = 4;
        public const float FullSpeed = 2.4f;        // cells a second at which the water is as white as it gets
        const int MaxPuffs = 2500;
        // Everything smaller, all round (the user, 11 Dec: "it should also be downscaled in size on all ends"): every puff
        // and drop is SizeK its size, moves SpreadK as fast (so the foam stays near the hull and the wake stays narrow) and
        // lasts LifeK as long (so the wake is shorter).
        public const float SizeK = 0.68f, SpreadK = 0.5f, LifeK = 0.6f;

        class Cutter
        {
            public int key;
            public float x, z, fx, fz, vx, vz, speed, k, y, seen, lastX, lastZ, sinceWake, sinceArm, emitBow, emitLap, emit;
            public bool has;
            public WbShape shape = new WbShape();
            public float[] reach;                  // with a mask: how far its cells reach, by angle in the mask's frame
            public bool[] reachOf;
            // with a mask: its reach ahead / behind / to the side the way it now faces, which front/back/half ease
            // towards (a raft turning sweeps its corners past: taken at once, the foam jumped)
            public float tFront, tBack, tHalf;
            public bool eased;
        }
        // a puff of foam lying on the water (or, layer 1, against a cutter at its height y)
        class Puff { public float x, z, vx, vz, born, life, s0, s1, a, rot, spin, y; public int tex, layer; }
        class Drop { public float x, z, h, vx, vz, vh, born, life, s0, s1, a, rot; }

        readonly Dictionary<int, Cutter> cutters = new Dictionary<int, Cutter>();
        readonly List<Puff> puffs = new List<Puff>();
        readonly List<Drop> drops = new List<Drop>();
        readonly Random rnd = new Random(1234);
        public float clock;
        public Func<float, float, bool> isWater = delegate { return true; };

        float R(float a, float b) { return a + (float)rnd.NextDouble() * (b - a); }
        static float Clamp01(float x) { return x < 0f ? 0f : x > 1f ? 1f : x; }
        static float S(float a, float b, float x) { float t = Clamp01((x - a) / (b - a)); return t * t * (3f - 2f * t); }

        public void Clear() { cutters.Clear(); puffs.Clear(); drops.Clear(); }

        // ---------------------------------------------------------------- input
        // k: how much of it stands out of the water (0 .. 1). (fx, fz): which way it faces (need not be unit).
        public void Cut(int key, float x, float z, float fx, float fz, WbShape shape, float k, float y)
        {
            Cutter c;
            if (!cutters.TryGetValue(key, out c)) { c = new Cutter { key = key }; cutters[key] = c; }
            float fl = (float)Math.Sqrt(fx * fx + fz * fz);
            if (fl > 1e-4f) { c.fx = fx / fl; c.fz = fz / fl; } else if (c.fx == 0f && c.fz == 0f) c.fz = 1f;
            if (shape.mask == null || !c.eased) { c.shape.front = shape.front; c.shape.back = shape.back; c.shape.half = shape.half; }
            c.shape.frontPow = shape.frontPow; c.shape.backPow = shape.backPow; c.shape.wake = shape.wake;
            c.shape.mask = shape.mask; c.shape.maskW = shape.maskW; c.shape.maskH = shape.maskH; c.shape.maskCx = shape.maskCx; c.shape.maskCz = shape.maskCz;
            c.shape.axX = shape.axX; c.shape.axZ = shape.axZ; c.shape.azX = shape.azX; c.shape.azZ = shape.azZ;
            c.x = x; c.z = z; c.k = Clamp01(k); c.y = y; c.seen = clock;
            if (c.shape.mask != null)
            {
                if (c.reachOf != c.shape.mask) { c.reach = ReachTable(c.shape); c.reachOf = c.shape.mask; }
                // its reach ahead, behind and to the sides, the way it now faces (eased towards in Step)
                c.tFront = Reach(c, c.fx, c.fz); c.tBack = Reach(c, -c.fx, -c.fz);
                c.tHalf = Math.Max(Reach(c, -c.fz, c.fx), Reach(c, c.fz, -c.fx));
                if (!c.eased) { c.shape.front = c.tFront; c.shape.back = c.tBack; c.shape.half = c.tHalf; c.eased = true; }
            }
            else { c.reachOf = null; c.eased = false; }
        }

        // A ring of foam racing out from (x, z), with spray thrown out of it.
        public void Splash(float x, float z, float radius, float strength, float y)
        {
            if (!isWater(x, z)) return;
            strength = Clamp01(strength);
            int ring = 14 + (int)(radius * 4f);
            for (int i = 0; i < ring; i++)
            {
                double ang = Math.PI * 2 * (i + R(-0.3f, 0.3f)) / ring;
                float ca = (float)Math.Cos(ang), sa = (float)Math.Sin(ang), life = R(1.3f, 2.1f), sp = radius * R(0.7f, 1.05f) / life * 1.6f;
                float r0 = radius * R(0.15f, 0.35f);
                AddPuff(x + ca * r0, z + sa * r0, ca * sp, sa * sp, R(0.25f, 0.4f) * radius + 0.4f, R(0.55f, 0.8f) * radius + 0.8f, life, strength * R(0.35f, 0.5f), TexBand, 0, 0f);
            }
            // the heart of it, churned white and spreading
            for (int i = 0; i < 4; i++)
                AddPuff(x + R(-0.3f, 0.3f) * radius, z + R(-0.3f, 0.3f) * radius, 0f, 0f, radius * 0.5f, radius * 1.1f, R(1.8f, 2.8f), strength * 0.3f, TexWake, 0, 0f);
            int n = (int)(8 + 16 * strength * Math.Min(2f, radius / 3f));
            for (int i = 0; i < n; i++)
            {
                double ang = rnd.NextDouble() * Math.PI * 2;
                float ca = (float)Math.Cos(ang), sa = (float)Math.Sin(ang), sp = R(1.5f, 4.5f) * (0.6f + 0.6f * strength);
                float r0 = radius * R(0.4f, 0.9f);
                AddDrop(x + ca * r0, z + sa * r0, ca * sp, sa * sp, R(3f, 7f) * (0.6f + 0.5f * strength), R(0.5f, 1.2f) * Math.Max(1f, radius / 3f));
            }
        }

        void AddPuff(float x, float z, float vx, float vz, float s0, float s1, float life, float a, int tex, int layer, float y)
        {
            if (a < 0.5f / Steps) return;
            if (puffs.Count >= MaxPuffs) puffs.RemoveRange(0, puffs.Count - MaxPuffs + 1);
            s0 *= SizeK; s1 *= SizeK; vx *= SpreadK; vz *= SpreadK; life *= LifeK;
            puffs.Add(new Puff { x = x, z = z, vx = vx, vz = vz, born = clock, life = life, s0 = s0, s1 = s1, a = a, rot = R(0f, 6.2832f), spin = R(-0.25f, 0.25f), tex = tex, layer = layer, y = y });
        }

        void AddDrop(float x, float z, float vx, float vz, float vh, float size)
        {
            if (drops.Count >= 600) return;
            size *= SizeK; vx *= SpreadK; vz *= SpreadK; vh *= SpreadK;
            drops.Add(new Drop { x = x, z = z, h = 0.05f, vx = vx, vz = vz, vh = vh, born = clock, life = 3f, s0 = size * 0.45f, s1 = size, a = R(0.5f, 0.8f), rot = R(0f, 6.2832f) });
        }

        // ---------------------------------------------------------------- the waterline
        // the point of the waterline at angle t from the bow (towards the left side for t > 0)
        void Outline(Cutter c, float t, out float ox, out float oz)
        {
            float ct = (float)Math.Cos(t), st = (float)Math.Sin(t);
            if (c.reach != null && c.shape.mask != null)
            {
                // out from the centre to the furthest edge of the cells that way
                float dx = c.fx * ct - c.fz * st, dz = c.fz * ct + c.fx * st;
                float r = Reach(c, dx, dz);
                ox = c.x + dx * r;
                oz = c.z + dz * r;
                return;
            }
            float pa = ct >= 0f ? c.shape.frontPow : c.shape.backPow, ra = ct >= 0f ? c.shape.front : c.shape.back;
            float a = ra * Math.Sign(ct) * (float)Math.Pow(Math.Abs(ct), 2f / pa);
            float pb = ct >= 0f ? c.shape.frontPow : c.shape.backPow;
            float b = c.shape.half * Math.Sign(st) * (float)Math.Pow(Math.Abs(st), 2f / Math.Max(2f, pb));
            // world: facing (fx, fz), left side (-fz, fx)
            ox = c.x + c.fx * a - c.fz * b;
            oz = c.z + c.fz * a + c.fx * b;
        }

        // How far a mask's cells reach from its centre, at ReachBins angles round (measured in the mask's own frame,
        // 0 = its +z, then towards its +x). Worked out once per mask, so the outline costs a lookup, not a march.
        const int ReachBins = 720;
        // The edge is then smoothed along its own length (SmoothSpan cells at a time), so the water breaks along a
        // rounded line round the hull and not along every corner and one-cell step of its cells, and pushed out a
        // little so the rounding does not cut into it.
        const float SmoothSpan = 2.2f, SmoothOut = 0.18f;
        static float[] ReachTable(WbShape s)
        {
            var px = new float[ReachBins]; var pz = new float[ReachBins];
            for (int i = 0; i < ReachBins; i++)
            {
                double th = 2.0 * Math.PI * i / ReachBins;
                float sx = (float)Math.Sin(th), cz = (float)Math.Cos(th), r = MaskReach(s, sx, cz);
                px[i] = sx * r; pz[i] = cz * r;
            }
            // arc length round the edge
            var arc = new float[ReachBins + 1];
            for (int i = 0; i < ReachBins; i++)
            {
                int j = (i + 1) % ReachBins;
                arc[i + 1] = arc[i] + (float)Math.Sqrt((px[j] - px[i]) * (px[j] - px[i]) + (pz[j] - pz[i]) * (pz[j] - pz[i]));
            }
            float per = arc[ReachBins], half = Math.Min(SmoothSpan, per * 0.25f) * 0.5f;
            var t = new float[ReachBins];
            for (int i = 0; i < ReachBins; i++)
            {
                // the average of the edge within half a span either way (by arc length, wrapping round)
                float sx = 0f, sz = 0f; int n = 0;
                for (int d = 0; d < ReachBins; d++)
                {
                    int j = (i + d) % ReachBins;
                    float along = arc[i + d < ReachBins ? i + d : ReachBins] - arc[i] + (i + d >= ReachBins ? arc[j] : 0f);
                    if (along > half) break;
                    sx += px[j]; sz += pz[j]; n++;
                }
                for (int d = 1; d < ReachBins; d++)
                {
                    int j = ((i - d) % ReachBins + ReachBins) % ReachBins;
                    float back = i - d >= 0 ? arc[i] - arc[j] : arc[i] + per - arc[j];
                    if (back > half) break;
                    sx += px[j]; sz += pz[j]; n++;
                }
                t[i] = (float)Math.Sqrt(sx * sx + sz * sz) / n + SmoothOut;
            }
            return t;
        }

        static bool InMask(WbShape s, float mx, float mz)
        {
            if (mx < 0f || mz < 0f) return false;
            int x = (int)mx, z = (int)mz;
            return x < s.maskW && z < s.maskH && s.mask[z * s.maskW + x];
        }

        // How far from the centre the cells reach going (dx, dz) in the mask's frame.
        static float MaskReach(WbShape s, float dx, float dz)
        {
            const float step = 0.1f;
            float max = s.maskW + s.maskH + 1f, last = -1f;
            for (float r = 0f; r <= max; r += step) if (InMask(s, s.maskCx + dx * r, s.maskCz + dz * r)) last = r;
            if (last < 0f) return 0.5f;
            float lo = last, hi = last + step;
            for (int i = 0; i < 6; i++) { float m = (lo + hi) * 0.5f; if (InMask(s, s.maskCx + dx * m, s.maskCz + dz * m)) lo = m; else hi = m; }
            return lo;
        }

        // The reach going (dx, dz) on the sea.
        static float Reach(Cutter c, float dx, float dz)
        {
            WbShape s = c.shape;
            float mx = dx * s.axX + dz * s.axZ, mz = dx * s.azX + dz * s.azZ;
            double th = Math.Atan2(mx, mz);
            if (th < 0) th += 2.0 * Math.PI;
            float f = (float)(th / (2.0 * Math.PI) * ReachBins);
            int i0 = (int)f; float w = f - i0;
            i0 %= ReachBins; int i1 = (i0 + 1) % ReachBins;
            return c.reach[i0] + (c.reach[i1] - c.reach[i0]) * w;
        }

        void Normal(Cutter c, float t, out float nx, out float nz)
        {
            float x0, z0, x1, z1;
            Outline(c, t - 0.02f, out x0, out z0);
            Outline(c, t + 0.02f, out x1, out z1);
            float tx = x1 - x0, tz = z1 - z0, l = (float)Math.Sqrt(tx * tx + tz * tz);
            if (l < 1e-5f) { nx = c.fx; nz = c.fz; return; }
            // outline runs anticlockwise (front -> left side): outward is to the right of the tangent
            nx = tz / l; nz = -tx / l;
        }

        // ---------------------------------------------------------------- per frame
        float SpeedK(Cutter c) { return Clamp01((c.speed - 0.08f) / FullSpeed); }

        public void Step(float dt)
        {
            clock += dt;
            var gone = new List<int>();
            foreach (KeyValuePair<int, Cutter> kv in cutters)
            {
                Cutter c = kv.Value;
                bool live = clock - c.seen < 0.5f;
                if (!live) { gone.Add(kv.Key); continue; }
                if (!c.has) { c.has = true; c.lastX = c.x; c.lastZ = c.z; continue; }
                if (dt <= 0f) continue;
                if (c.eased)
                {
                    float e = Clamp01(dt * 1.8f);
                    c.shape.front += (c.tFront - c.shape.front) * e; c.shape.back += (c.tBack - c.shape.back) * e; c.shape.half += (c.tHalf - c.shape.half) * e;
                }
                float mx = c.x - c.lastX, mz = c.z - c.lastZ, md = (float)Math.Sqrt(mx * mx + mz * mz);
                c.lastX = c.x; c.lastZ = c.z;
                if (md > 3f) { c.vx = c.vz = 0f; c.speed = 0f; continue; }       // put somewhere at once: no wake for that
                float blend = Clamp01(dt * 4f);
                c.vx += (mx / dt - c.vx) * blend; c.vz += (mz / dt - c.vz) * blend;
                c.speed = (float)Math.Sqrt(c.vx * c.vx + c.vz * c.vz);
                if (c.k <= 0.02f) continue;
                float sk = SpeedK(c);
                // the way it is going (or, barely moving, the way it faces), and its left
                float gx = c.fx, gz = c.fz;
                if (c.speed > 0.05f) { gx = c.vx / c.speed; gz = c.vz / c.speed; }
                float lx = -gz, lz = gx;
                float half = Math.Max(0.3f, c.shape.half);

                // the wake: dropped behind the stern as it goes
                if (sk > 0.02f)
                {
                    c.sinceWake += md;
                    int per = 1 + (half > 1.5f ? 1 : 0) + (half > 3f ? 1 : 0);
                    float s0 = Math.Max(1.2f, Math.Min(3f, half * 0.65f));
                    while (c.sinceWake >= 0.18f)
                    {
                        c.sinceWake -= 0.18f;
                        float bx = c.x - c.fx * c.shape.back * 0.9f, bz = c.z - c.fz * c.shape.back * 0.9f;
                        for (int i = 0; i < per; i++)
                        {
                            float u = R(-1f, 1f), along = R(-0.15f, 0.15f), spread = u * (0.12f + 0.35f * sk);
                            float px = bx + lx * u * half * 0.8f + gx * along, pz = bz + lz * u * half * 0.8f + gz * along;
                            if (!isWater(px, pz)) continue;
                            float s = s0 * R(0.85f, 1.15f);
                            AddPuff(px, pz, lx * spread + c.vx * 0.08f, lz * spread + c.vz * 0.08f, s, s * (1.5f + 0.6f * sk) + 0.8f,
                                (6f + 8f * sk) * R(0.8f, 1.2f), c.k * Math.Min(1.5f, c.shape.wake) * (0.15f + 0.25f * sk) * R(0.8f, 1.2f) / (float)Math.Sqrt(per), TexWake, 0, 0f);
                        }
                    }
                }
                else c.sinceWake = 0f;

                // the arms of the V: faint, running outward from the shoulders
                if (sk > 0.12f)
                {
                    c.sinceArm += md;
                    while (c.sinceArm >= 0.5f)
                    {
                        c.sinceArm -= 0.5f;
                        float sp = 0.35f + 0.6f * sk, a = c.k * 0.24f * S(0.12f, 0.5f, sk);
                        for (int side = -1; side <= 1; side += 2)
                        {
                            float sx = c.x + lx * half * 0.95f * side, sz = c.z + lz * half * 0.95f * side;
                            if (!isWater(sx, sz)) continue;
                            AddPuff(sx, sz, (lx * 0.94f * side - gx * 0.34f) * sp, (lz * 0.94f * side - gz * 0.34f) * sp, 0.6f, 2f, 2.5f + 2f * sk, a, TexWake, 0, 0f);
                        }
                    }
                }
                else c.sinceArm = 0f;

                // white water thrown off the bow and sides (the hull sails past it, so it pours back along them)
                float sc = Math.Max(0.5f, Math.Min(1.6f, (float)Math.Sqrt(half) * 0.6f));
                float size = Math.Max(0.6f, Math.Min(3f, (c.shape.front + half) / 3f));
                c.emitBow += dt * (40f * sk) * size;
                while (c.emitBow >= 1f)
                {
                    c.emitBow -= 1f;
                    float r = R(-1f, 1f), t = Math.Sign(r) * (float)Math.Pow(Math.Abs(r), 1.3f) * 1.7f;
                    BowPuff(c, t, sk, sc, c.k * (0.36f + 0.5f * sk) * (1f - 0.5f * Math.Abs(t) / 1.7f), 0.15f + 0.9f * sk, R(0.6f, 1.3f));
                }
                // at rest, or nearly: a little laps at it all round
                c.emitLap += dt * (6f * (1f - sk)) * size;
                while (c.emitLap >= 1f)
                {
                    c.emitLap -= 1f;
                    BowPuff(c, R(-3.1416f, 3.1416f), sk, sc, c.k * 0.18f * (1f - sk), 0.12f, R(1.5f, 2.5f));
                }

                // spray off the bow, more the harder it drives
                c.emit += dt * 17f * (float)Math.Pow(sk, 1.6f) * c.k * Math.Min(3f, 0.5f + half * 0.35f);
                while (c.emit >= 1f)
                {
                    c.emit -= 1f;
                    float t = R(-1.1f, 1.1f), ox2, oz2, nx, nz;
                    Outline(c, t, out ox2, out oz2);
                    Normal(c, t, out nx, out nz);
                    if (!isWater(ox2 + nx * 0.4f, oz2 + nz * 0.4f)) continue;
                    float out_ = R(0.5f, 2.2f) * (0.5f + sk);
                    AddDrop(ox2 + nx * 0.3f, oz2 + nz * 0.3f, nx * out_ + c.vx * 0.55f, nz * out_ + c.vz * 0.55f, R(1.8f, 4.5f) * (0.5f + 0.7f * sk), R(0.45f, 1.05f) * Math.Min(2f, 0.6f + half * 0.12f));
                }
            }
            foreach (int k in gone) cutters.Remove(k);

            // foam drifts, slowing, and fades
            float drag = Math.Max(0f, 1f - 0.5f * dt);
            for (int i = puffs.Count - 1; i >= 0; i--)
            {
                Puff p = puffs[i];
                if (clock - p.born > p.life) { puffs.RemoveAt(i); continue; }
                p.x += p.vx * dt; p.z += p.vz * dt; p.vx *= drag; p.vz *= drag;
            }
            // drops fly, fall and land
            for (int i = drops.Count - 1; i >= 0; i--)
            {
                Drop d = drops[i];
                d.x += d.vx * dt; d.z += d.vz * dt; d.h += d.vh * dt; d.vh -= 11f * dt;
                d.vx *= 1f - 0.6f * dt; d.vz *= 1f - 0.6f * dt;
                if (d.h <= 0f)
                {
                    drops.RemoveAt(i);
                    if (isWater(d.x, d.z)) AddPuff(d.x, d.z, 0f, 0f, d.s1 * 0.6f, d.s1 * 1.6f, R(0.8f, 1.6f), d.a * 0.45f, TexFleck, 0, 0f);
                }
                else if (clock - d.born > d.life) drops.RemoveAt(i);
            }
        }

        void BowPuff(Cutter c, float t, float sk, float sc, float a, float speed, float life)
        {
            float ox, oz, nx, nz;
            Outline(c, t, out ox, out oz);
            Normal(c, t, out nx, out nz);
            float off = R(-0.1f, 0.25f);
            float px = ox + nx * off, pz = oz + nz * off;
            if (!isWater(px + nx * 0.3f, pz + nz * 0.3f)) return;
            float s0 = R(0.5f, 0.9f) * sc, sp = speed * R(0.6f, 1.2f);
            AddPuff(px, pz, nx * sp + c.vx * 0.15f, nz * sp + c.vz * 0.15f, s0, s0 * R(1.6f, 2.4f), life, a, TexBand, 1, c.y - 0.0004f);
        }

        // ---------------------------------------------------------------- output
        readonly List<WbStrip> pool = new List<WbStrip>();
        readonly Dictionary<long, WbStrip> batch = new Dictionary<long, WbStrip>();
        int used;
        WbStrip Batch(int tex, int level, int layer, float y, List<WbStrip> into)
        {
            long key = ((long)BitConverter.ToInt32(BitConverter.GetBytes(y), 0) << 20) ^ ((long)tex << 16) ^ ((long)level << 4) ^ layer;
            WbStrip s;
            if (batch.TryGetValue(key, out s)) return s;
            if (used >= pool.Count) pool.Add(new WbStrip());
            s = pool[used++];
            s.Clear(tex, level, layer, y);
            batch[key] = s;
            into.Add(s);
            return s;
        }
        static int Level(float a) { int l = (int)Math.Round(a * Steps); return l < 0 ? 0 : l > Steps ? Steps : l; }

        // a square of side `size` turned by `rot`, its corners clockwise seen from above
        static void Quad(WbStrip s, float x, float z, float size, float rot)
        {
            float h = size * 0.5f, cr = (float)Math.Cos(rot) * h, sr = (float)Math.Sin(rot) * h;
            // corners (-1,-1), (-1,1), (1,1), (1,-1) turned by rot
            s.Add(x - cr + sr, z - sr - cr, 0f, 0f);
            s.Add(x - cr - sr, z - sr + cr, 0f, 1f);
            s.Add(x + cr - sr, z + sr + cr, 1f, 1f);
            s.Add(x + cr + sr, z + sr - cr, 1f, 0f);
        }

        public List<WbStrip> Build(List<WbStrip> into)
        {
            used = 0;
            into.Clear();
            batch.Clear();
            foreach (Puff p in puffs)
            {
                float age = clock - p.born, f = Clamp01(age / p.life);
                float a = p.a * S(0f, 0.12f + 0.06f * p.life, age) * (float)Math.Pow(1f - f, 1.3f);
                int lev = Level(a);
                if (lev <= 0) continue;
                float size = p.s0 + (p.s1 - p.s0) * (1f - (1f - f) * (1f - f));
                Quad(Batch(p.tex, lev, p.layer, p.layer == 1 ? p.y : 0f, into), p.x, p.z, size, p.rot + p.spin * age);
            }
            foreach (Drop d in drops)
            {
                float air = clock - d.born;
                float size = d.s0 + (d.s1 - d.s0) * Clamp01(air / 0.6f);
                float a = d.a * S(0f, 0.08f, air) * (1f - 0.35f * Clamp01(air / 1f));
                int lev = Level(a);
                if (lev <= 0) continue;
                Quad(Batch(TexSpray, lev, 2, 0f, into), d.x, d.z + d.h * 0.7f, size, d.rot);      // height shows as lift up the screen
            }
            return into;
        }

        // ---------------------------------------------------------------- the textures (RGBA, row 0 at the bottom)
        static uint Hash(int x, int y, int seed)
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 2246822519u);
            h = (h ^ (h >> 13)) * 1274126177u;
            return h ^ (h >> 16);
        }
        static float H01(int x, int y, int seed) { return (Hash(x, y, seed) & 0xFFFFFF) / 16777216f; }
        static int Wrap(int a, int p) { int r = a % p; return r < 0 ? r + p : r; }

        // value noise that repeats every (px, py) cells
        static float VN(float x, float y, int px, int py, int seed)
        {
            int x0 = (int)Math.Floor(x), y0 = (int)Math.Floor(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            float a = H01(Wrap(x0, px), Wrap(y0, py), seed), b = H01(Wrap(x0 + 1, px), Wrap(y0, py), seed);
            float c = H01(Wrap(x0, px), Wrap(y0 + 1, py), seed), d = H01(Wrap(x0 + 1, px), Wrap(y0 + 1, py), seed);
            return a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy;
        }
        static float Fbm(float x, float y, int px, int py, int seed)
        {
            float s = 0f, amp = 0.5f, norm = 0f;
            for (int o = 0; o < 4; o++) { s += VN(x, y, px, py, seed + o * 31) * amp; norm += amp; x *= 2f; y *= 2f; px *= 2; py *= 2; amp *= 0.5f; }
            return s / norm;
        }
        // cellular: distance to the nearest and second nearest feature point, repeating every (px, py)
        static void Cells(float x, float y, int px, int py, int seed, out float f1, out float f2)
        {
            int x0 = (int)Math.Floor(x), y0 = (int)Math.Floor(y);
            f1 = 9f; f2 = 9f;
            for (int j = -1; j <= 1; j++)
                for (int i = -1; i <= 1; i++)
                {
                    int cx = x0 + i, cy = y0 + j;
                    float fx = cx + H01(Wrap(cx, px), Wrap(cy, py), seed), fy = cy + H01(Wrap(cx, px), Wrap(cy, py), seed + 7);
                    float d = (float)Math.Sqrt((fx - x) * (fx - x) + (fy - y) * (fy - y));
                    if (d < f1) { f2 = f1; f1 = d; } else if (d < f2) f2 = d;
                }
        }
        // fine foam bubbles: bright where they meet (0 .. 1)
        static float Bubbles(float u, float v, int seed)
        {
            float f1, f2;
            Cells(u * 9f, v * 9f, 9, 9, seed, out f1, out f2);
            return S(0.2f, 0.03f, f2 - f1);
        }

        static void Put(FeederTex t, int x, int y, float r, float g, float b, float a)
        {
            int i = (y * t.W + x) * 4;
            t.Px[i] = (byte)(Clamp01(r) * 255f); t.Px[i + 1] = (byte)(Clamp01(g) * 255f); t.Px[i + 2] = (byte)(Clamp01(b) * 255f); t.Px[i + 3] = (byte)(Clamp01(a) * 255f);
        }

        // A soft round puff: its edge warped by slow noise, fading smoothly to nothing well inside the square (no
        // corner or side of the quad ever shows), mottled within. core: how solid its middle is; bubbles: how much
        // fine foam shows in it.
        static FeederTex PuffTex(int size, int seed, float inner, float core, float mottle, float bubbles, float lum)
        {
            var t = new FeederTex { W = size, H = size, Px = new byte[size * size * 4] };
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size, v = (y + 0.5f) / size, du = u * 2f - 1f, dv = v * 2f - 1f;
                    float r = (float)Math.Sqrt(du * du + dv * dv);
                    float warp = 0.85f + 0.3f * Fbm(u * 3f, v * 3f, 3, 3, seed);
                    float rr = r / warp * 0.85f;
                    float body = (float)Math.Pow(1f - S(inner, 0.85f, rr), core);
                    float m = (1f - mottle) + mottle * Fbm(u * 5f, v * 5f, 5, 5, seed + 13);
                    float b = Bubbles(u, v, seed + 29);
                    float a = body * m * (1f - bubbles + bubbles * (0.55f + 0.45f * b));
                    if (r > 0.97f) a = 0f;
                    float l = lum + (1f - lum) * b * 0.6f;
                    Put(t, x, y, l * 0.93f, l * 0.97f, l, a);
                }
            return t;
        }

        public static FeederTex Texture(int which)
        {
            switch (which)
            {
                case TexWake: return PuffTex(128, 77, 0.0f, 2.2f, 0.2f, 0.1f, 0.9f);       // spreading wake foam: soft, faintly mottled
                case TexBand: return PuffTex(128, 41, 0.15f, 1.1f, 0.3f, 0.3f, 0.95f);        // white water at the bow: denser, brighter core
                case TexSpray:
                {
                    // a burst of drops: a soft core and specks round it
                    var t = new FeederTex { W = 64, H = 64, Px = new byte[64 * 64 * 4] };
                    for (int y = 0; y < 64; y++)
                        for (int x = 0; x < 64; x++)
                        {
                            float u = (x + 0.5f) / 64f * 2f - 1f, v = (y + 0.5f) / 64f * 2f - 1f, r = (float)Math.Sqrt(u * u + v * v);
                            float core = S(0.65f, 0.1f, r) * 0.75f;
                            float f1, f2;
                            Cells((u + 1f) * 5f, (v + 1f) * 5f, 10, 10, 5, out f1, out f2);
                            float specks = S(0.22f, 0.08f, f1) * S(1f, 0.6f, r);
                            float a = Clamp01(core * (0.6f + 0.4f * Fbm(u * 3f + 5f, v * 3f + 5f, 64, 64, 3)) + specks);
                            Put(t, x, y, 0.93f, 0.97f, 1f, a);
                        }
                    return t;
                }
                default: return PuffTex(64, 17, 0.0f, 1.8f, 0.45f, 0.4f, 0.9f);              // a fleck where a drop came down
            }
        }
    }
}
