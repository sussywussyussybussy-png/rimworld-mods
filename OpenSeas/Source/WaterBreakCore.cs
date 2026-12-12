// How something big breaks the sea's surface, worked out in plain C# (no engine types: it also runs outside the game,
// where Design\water-preview renders it). WaterBreak.cs turns what this builds into meshes and draws them.
//
// A "cutter" is anything standing through the surface: a ship's hull, the Feeder's hammer and neck, the Devil Whale's
// head. Its waterline is an oriented superellipse (pointed, round or blunt at each end). Each frame it reports where it
// is and which way it faces; from how it moves, this makes:
//   * the bow wave: white water piled against its front and pouring back along both sides, flowing as fast as it goes
//     (at rest only a little broken water laps at it);
//   * the wake: churned water left on the sea where it has been - it does not follow the cutter - spreading and
//     fading behind it, two layers of foam drifting against each other;
//   * the two arms of the V: lines of white water peeling off its shoulders and running outward across the sea;
//   * spray: drops flung up and forward at the bow that arc and fall back, leaving a fleck of foam where they land;
//   * a burst (when something surfaces or slams down): a ring of white water racing outward, with spray thrown out.
// Everything is a triangle strip with one of a few textures and one of Steps alpha levels (the game's queued draws
// keep their material, so alpha is chosen by picking one of several materials, not per vertex).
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
        public float[] v = new float[64 * 4];     // x, z, u, v per vertex; vertices in pairs (left, right)
        public void Clear(int tex, int level, int layer, float y) { this.tex = tex; this.level = level; this.layer = layer; this.y = y; n = 0; }
        public void Add(float x, float z, float u, float w)
        {
            if ((n + 1) * 4 > v.Length) Array.Resize(ref v, v.Length * 2);
            int i = n * 4; v[i] = x; v[i + 1] = z; v[i + 2] = u; v[i + 3] = w; n++;
        }
    }

    public class WaterBreakCore
    {
        public const int Steps = 24;          // alpha levels (each its own material): fewer showed as hard bands along a fading wake
        public const int TexWake = 0, TexBand = 1, TexSpray = 2, TexFleck = 3, TexCount = 4;
        public const float FullSpeed = 2.4f;        // cells a second at which the water is as white as it gets

        class Sample { public float x, z, dx, dz, half, str, born, life, dist, sx, sz; }
        class Arm { public float x, z, ox, oz, born, life, str, spd; }
        class Cutter
        {
            public int key;
            public float x, z, fx, fz, vx, vz, speed, k, y, seen, lastX, lastZ, dist, sinceSample, emit;
            public bool has;
            public WbShape shape = new WbShape();
            public float[] reach;                  // with a mask: how far its cells reach, by angle in the mask's frame
            public bool[] reachOf;
            // with a mask: its reach ahead / behind / to the side the way it now faces, which front/back/half ease
            // towards (a raft turning sweeps its corners past: taken at once, the wake and the arms jumped)
            public float tFront, tBack, tHalf;
            public bool eased;
            public readonly List<Sample> wake = new List<Sample>();
            public readonly List<Arm> armL = new List<Arm>(), armR = new List<Arm>();
        }
        class Drop { public float x, z, h, vx, vz, vh, born, life, s0, s1, a, rot; public int kind; }
        class Burst { public float x, z, r, str, born, life, y; }

        readonly Dictionary<int, Cutter> cutters = new Dictionary<int, Cutter>();
        readonly List<Drop> drops = new List<Drop>();
        readonly List<Burst> bursts = new List<Burst>();
        readonly Random rnd = new Random(1234);
        public float clock;
        public Func<float, float, bool> isWater = delegate { return true; };

        float R(float a, float b) { return a + (float)rnd.NextDouble() * (b - a); }
        static float Clamp01(float x) { return x < 0f ? 0f : x > 1f ? 1f : x; }
        static float S(float a, float b, float x) { float t = Clamp01((x - a) / (b - a)); return t * t * (3f - 2f * t); }

        public void Clear() { cutters.Clear(); drops.Clear(); bursts.Clear(); }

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

        // A ring of white water racing out from (x, z), with spray thrown out of it.
        public void Splash(float x, float z, float radius, float strength, float y)
        {
            if (!isWater(x, z)) return;
            bursts.Add(new Burst { x = x, z = z, r = radius, str = Clamp01(strength), born = clock, life = 1.1f + 0.25f * radius / 4f, y = y });
            int n = (int)(10 + 26 * strength * Math.Min(2f, radius / 3f));
            for (int i = 0; i < n; i++)
            {
                double a = rnd.NextDouble() * Math.PI * 2;
                float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a), sp = R(1.5f, 4.5f) * (0.6f + 0.6f * strength);
                float r0 = radius * R(0.4f, 0.9f);
                AddDrop(x + ca * r0, z + sa * r0, ca * sp, sa * sp, R(3f, 7f) * (0.6f + 0.5f * strength), R(0.5f, 1.2f) * Math.Max(1f, radius / 3f));
            }
        }

        void AddDrop(float x, float z, float vx, float vz, float vh, float size)
        {
            if (drops.Count >= 900) return;
            drops.Add(new Drop { x = x, z = z, h = 0.05f, vx = vx, vz = vz, vh = vh, born = clock, life = 3f, s0 = size * 0.45f, s1 = size, a = R(0.65f, 0.95f), rot = R(0f, 360f), kind = 0 });
        }

        // ---------------------------------------------------------------- the waterline
        // local (a along the facing, b across) for angle t round the outline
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
        // rounded line round the hull and not along every corner and one-cell step of its cells (the user, 11 Dec:
        // "sharp and jagged"), and pushed out a little so the rounding does not cut into it.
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

        // ---------------------------------------------------------------- per frame
        public void Step(float dt)
        {
            clock += dt;
            var gone = new List<int>();
            foreach (KeyValuePair<int, Cutter> kv in cutters)
            {
                Cutter c = kv.Value;
                bool live = clock - c.seen < 0.5f;
                if (!c.has) { c.has = true; c.lastX = c.x; c.lastZ = c.z; continue; }
                if (c.eased && dt > 0f)
                {
                    float e = Clamp01(dt * 1.8f);
                    c.shape.front += (c.tFront - c.shape.front) * e; c.shape.back += (c.tBack - c.shape.back) * e; c.shape.half += (c.tHalf - c.shape.half) * e;
                }
                if (live && dt > 0f)
                {
                    float mx = c.x - c.lastX, mz = c.z - c.lastZ, md = (float)Math.Sqrt(mx * mx + mz * mz);
                    if (md > 3f) { c.vx = c.vz = 0f; c.wake.Clear(); c.armL.Clear(); c.armR.Clear(); }      // put somewhere at once: no wake for that
                    else
                    {
                        float blend = Clamp01(dt * 5f);
                        c.vx += (mx / dt - c.vx) * blend; c.vz += (mz / dt - c.vz) * blend;
                        c.dist += md; c.sinceSample += md;
                    }
                    c.lastX = c.x; c.lastZ = c.z;
                    c.speed = (float)Math.Sqrt(c.vx * c.vx + c.vz * c.vz);
                    float sk = SpeedK(c);
                    // lay down wake and arms as it goes
                    if (c.sinceSample >= 0.3f && c.k > 0.02f)
                    {
                        c.sinceSample = 0f;
                        float mdx = c.vx, mdz = c.vz, ml = c.speed;
                        if (ml < 1e-3f) { mdx = c.fx; mdz = c.fz; ml = 1f; }
                        mdx /= ml; mdz /= ml;
                        float bx = c.x - c.fx * c.shape.back * 0.85f, bz = c.z - c.fz * c.shape.back * 0.85f;
                        if (sk > 0.01f)
                        {
                            c.wake.Add(new Sample { x = bx, z = bz, dx = mdx, dz = mdz, half = c.shape.half * 0.85f, str = c.k * Math.Min(1f, 0.25f + sk) * c.shape.wake, born = clock, life = 3.5f + 7f * sk, dist = c.dist });
                            // the shoulders: where the waterline is widest
                            float lx, lz, rx, rz;
                            if (c.eased)
                            {
                                // a raft's sides, as wide as it is (eased): its outline jumps as its corners swing past
                                lx = c.x - c.fz * c.shape.half; lz = c.z + c.fx * c.shape.half;
                                rx = c.x + c.fz * c.shape.half; rz = c.z - c.fx * c.shape.half;
                            }
                            else
                            {
                                Outline(c, (float)(Math.PI * 0.5), out lx, out lz);
                                Outline(c, (float)(-Math.PI * 0.5), out rx, out rz);
                            }
                            float spd = 0.35f + 0.45f * c.speed;
                            // outward, swept back by the Kelvin angle (about 20 degrees)
                            float ox = -mdz, oz = mdx, cb = 0.94f, sb = 0.34f;
                            c.armL.Add(new Arm { x = lx, z = lz, ox = ox * cb - mdx * sb, oz = oz * cb - mdz * sb, born = clock, life = 2.5f + 3f * sk, str = c.k * sk, spd = spd });
                            c.armR.Add(new Arm { x = rx, z = rz, ox = -ox * cb - mdx * sb, oz = -oz * cb - mdz * sb, born = clock, life = 2.5f + 3f * sk, str = c.k * sk, spd = spd });
                        }
                    }
                    // spray off the bow, more the harder it drives
                    c.emit += dt * 34f * (float)Math.Pow(sk, 1.6f) * c.k * Math.Min(3f, 0.5f + c.shape.half * 0.35f);
                    while (c.emit >= 1f)
                    {
                        c.emit -= 1f;
                        float t = R(-1.1f, 1.1f), ox2, oz2, nx, nz;
                        Outline(c, t, out ox2, out oz2);
                        Normal(c, t, out nx, out nz);
                        if (!isWater(ox2 + nx * 0.4f, oz2 + nz * 0.4f)) continue;
                        float out_ = R(0.5f, 2.2f) * (0.5f + sk);
                        AddDrop(ox2 + nx * 0.3f, oz2 + nz * 0.3f, nx * out_ + c.vx * 0.55f, nz * out_ + c.vz * 0.55f, R(1.8f, 4.5f) * (0.5f + 0.7f * sk), R(0.45f, 1.05f) * Math.Min(2f, 0.6f + c.shape.half * 0.12f));
                    }
                }
                Trim(c.wake, delegate(Sample s) { return clock - s.born > s.life; });
                c.armL.RemoveAll(a => clock - a.born > a.life);
                c.armR.RemoveAll(a => clock - a.born > a.life);
                if (c.wake.Count > 260) c.wake.RemoveRange(0, c.wake.Count - 260);
                if (!live && c.wake.Count == 0 && c.armL.Count == 0) gone.Add(kv.Key);
            }
            foreach (int k in gone) cutters.Remove(k);
            // drops fly, fall and land
            for (int i = drops.Count - 1; i >= 0; i--)
            {
                Drop d = drops[i];
                if (d.kind == 0)
                {
                    d.x += d.vx * dt; d.z += d.vz * dt; d.h += d.vh * dt; d.vh -= 11f * dt;
                    d.vx *= 1f - 0.6f * dt; d.vz *= 1f - 0.6f * dt;
                    if (d.h <= 0f)
                    {
                        drops.RemoveAt(i);
                        if (isWater(d.x, d.z) && drops.Count < 900)
                            drops.Add(new Drop { x = d.x, z = d.z, born = clock, life = R(0.8f, 1.6f), s0 = d.s1 * 0.6f, s1 = d.s1 * 1.6f, a = d.a * 0.55f, rot = R(0f, 360f), kind = 1 });
                    }
                }
                else if (clock - d.born > d.life) drops.RemoveAt(i);
            }
            bursts.RemoveAll(b => clock - b.born > b.life);
        }

        static void Trim(List<Sample> l, Predicate<Sample> old) { l.RemoveAll(old); }

        float SpeedK(Cutter c) { return Clamp01((c.speed - 0.08f) / FullSpeed); }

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

        // ---------------------------------------------------------------- output
        readonly List<WbStrip> pool = new List<WbStrip>();
        int used;
        WbStrip Next(int tex, int level, int layer, float y)
        {
            if (used >= pool.Count) pool.Add(new WbStrip());
            WbStrip s = pool[used++];
            s.Clear(tex, level, layer, y);
            return s;
        }
        static int Level(float a) { int l = (int)Math.Round(a * Steps); return l < 0 ? 0 : l > Steps ? Steps : l; }

        public List<WbStrip> Build(List<WbStrip> into)
        {
            used = 0;
            into.Clear();
            foreach (Cutter c in cutters.Values)
            {
                Wake(c, into);
                Arms(c, c.armL, into);
                Arms(c, c.armR, into);
                if (clock - c.seen < 0.5f && c.k > 0.02f) Bow(c, into);
            }
            Bursts(into);
            Drops(into);
            return into;
        }

        // white water piled at the front, pouring back along both sides
        void Bow(Cutter c, List<WbStrip> into)
        {
            float sk = SpeedK(c);
            float scale = Math.Max(0.45f, Math.Min(2.6f, (float)Math.Sqrt(c.shape.half * 2f) * 0.42f));
            const int N = 44;
            const float tMax = 1.85f;           // how far round towards the stern it reaches (radians from the bow)
            float arcHalf = ArcHalf(c, tMax, N);
            for (int layer = 0; layer < 2; layer++)
            {
                float alpha = c.k * (0.1f + 0.85f * sk) * (layer == 0 ? 1f : 0.65f);
                int lev = Level(alpha);
                if (lev <= 0) continue;
                WbStrip s = Next(TexBand, lev, 1, c.y - 0.0004f + 0.0002f * layer);
                float flow = (0.15f + 0.55f * c.speed / scale) * (layer == 0 ? 1f : 1.35f);
                float arcAcc = 0f, px = 0f, pz = 0f;
                for (int i = 0; i <= N; i++)
                {
                    float t = -tMax + 2f * tMax * i / N;
                    float ox, oz, nx, nz;
                    Outline(c, t, out ox, out oz);
                    Normal(c, t, out nx, out nz);
                    if (i > 0) arcAcc += (float)Math.Sqrt((ox - px) * (ox - px) + (oz - pz) * (oz - pz));
                    px = ox; pz = oz;
                    float fromBow = Math.Abs(t) / tMax;                            // 0 at the bow .. 1 at the end of the band
                    // thickest at the bow, thinning down the sides; it grows with speed; it seethes
                    float seethe = 0.85f + 0.15f * (float)Math.Sin(clock * (2.3f + layer) + i * 0.7f);
                    // (a big hull does not throw proportionally more of it: reach stops at a small ship's worth)
                    float reach = Math.Min(scale, 1.15f);
                    float th = reach * (0.3f + 1.7f * sk) * (1f - 0.8f * fromBow) * seethe;
                    // Past the shoulders the white water spreads a little wider - but its inner edge stays on the
                    // waterline all the way down the hull. It used to peel off there (by several cells on a big hull at
                    // speed, or one just shoved), and a band of foam the shape of the hull standing clear of it out on
                    // the water read as a second, ghostly hull lying beside the real one.
                    float spread = reach * (0.15f + 0.6f * sk) * S(0.35f, 1f, fromBow);
                    float inset = 0.12f * reach;
                    // v runs from the bow down each side (so the foam flows back along both), u across
                    float along = Math.Abs(arcAcc - arcHalf) / (3.2f * scale) - clock * flow + layer * 0.37f;
                    // the band fades in at the bow tip and out at its ends (by narrowing to nothing there)
                    float endFade = S(1f, 0.82f, fromBow);
                    float outer = (th + spread) * endFade;
                    s.Add(ox - nx * inset, oz - nz * inset, 0.02f, along);
                    s.Add(ox + nx * outer, oz + nz * outer, 0.98f, along);
                }
                into.Add(s);
            }
        }

        // the arc length from t = -tMax to the bow (t = 0)
        float ArcHalf(Cutter c, float tMax, int N)
        {
            float acc = 0f, px = 0f, pz = 0f;
            for (int i = 0; i <= N / 2; i++)
            {
                float t = -tMax + 2f * tMax * i / N, ox, oz;
                Outline(c, t, out ox, out oz);
                if (i > 0) acc += (float)Math.Sqrt((ox - px) * (ox - px) + (oz - pz) * (oz - pz));
                px = ox; pz = oz;
            }
            return acc;
        }

        // churned water left where it has been: newest at the stern, oldest far behind
        readonly List<float> wx = new List<float>(), wz = new List<float>(), wh = new List<float>(), wa = new List<float>(), wd = new List<float>();
        void Wake(Cutter c, List<WbStrip> into)
        {
            if (c.wake.Count == 0) return;
            wx.Clear(); wz.Clear(); wh.Clear(); wa.Clear(); wd.Clear();
            bool live = clock - c.seen < 0.5f;
            for (int i = c.wake.Count - 1; i >= 0; i--)
            {
                Sample s = c.wake[i];
                float age = clock - s.born, f = age / s.life;
                wx.Add(s.x); wz.Add(s.z);
                wh.Add(s.half * (0.85f + 1.7f * (float)Math.Sqrt(f)));
                wa.Add(s.str * (float)Math.Pow(1f - f, 1.4f) * S(0f, 0.12f, age + 0.12f));
                wd.Add(s.dist);
            }
            if (live && c.k > 0.02f)
            {
                // tie it to the stern as it is now
                float bx = c.x - c.fx * c.shape.back * 0.85f, bz = c.z - c.fz * c.shape.back * 0.85f;
                wx.Insert(0, bx); wz.Insert(0, bz); wh.Insert(0, c.shape.half * 0.85f); wa.Insert(0, wa.Count > 0 ? wa[0] : 0f); wd.Insert(0, c.dist);
            }
            Ribbon(wx, wz, wh, wa, wd, 4.5f, 0f, TexWake, into);
            // the second layer: finer, drifting against the first
            for (int i = 0; i < wa.Count; i++) { wa[i] *= 0.6f; wh[i] *= 0.82f; }
            Ribbon(wx, wz, wh, wa, wd, 2.6f, clock * 0.07f + 0.5f, TexWake, into);
        }

        readonly List<float> ax = new List<float>(), az = new List<float>(), ah = new List<float>(), aa = new List<float>(), ad = new List<float>();
        void Arms(Cutter c, List<Arm> arms, List<WbStrip> into)
        {
            if (arms.Count < 2) return;
            ax.Clear(); az.Clear(); ah.Clear(); aa.Clear(); ad.Clear();
            float d = 0f;
            for (int i = arms.Count - 1; i >= 0; i--)
            {
                Arm a = arms[i];
                float age = clock - a.born, f = age / a.life;
                float x = a.x + a.ox * a.spd * age, z = a.z + a.oz * a.spd * age;
                if (ax.Count > 0) d += (float)Math.Sqrt((x - ax[ax.Count - 1]) * (x - ax[ax.Count - 1]) + (z - az[az.Count - 1]) * (z - az[az.Count - 1]));
                ax.Add(x); az.Add(z);
                ah.Add(0.22f + 0.55f * f);
                aa.Add(a.str * 0.85f * (float)Math.Pow(1f - f, 1.5f) * S(0f, 0.15f, age + 0.1f));
                ad.Add(d);
            }
            Ribbon(ax, az, ah, aa, ad, 2.2f, 0f, TexWake, into);
        }

        // A ribbon through the points, split wherever its alpha level changes (one strip per level).
        void Ribbon(List<float> x, List<float> z, List<float> half, List<float> alpha, List<float> dist, float tile, float drift, int tex, List<WbStrip> into)
        {
            int n = x.Count;
            if (n < 2) return;
            WbStrip cur = null;
            int curLev = -1;
            float plx = 0f, plz = 0f, prx = 0f, prz = 0f;
            for (int i = 0; i < n; i++)
            {
                int lev = Level(alpha[i]);
                // the direction along the ribbon here (over two points either side: a wide wake turning sharply
                // is not to be stood across the path by one short step)
                int a = Math.Max(0, i - 2), b = Math.Min(n - 1, i + 2);
                float tx = x[b] - x[a], tz = z[b] - z[a], tl = (float)Math.Sqrt(tx * tx + tz * tz);
                if (tl < 1e-5f) { tx = 1f; tz = 0f; tl = 1f; }
                float nx = -tz / tl, nz = tx / tl, h = half[i];
                float v = dist[i] / tile + drift;
                float lx = x[i] - nx * h, lz = z[i] - nz * h, rx = x[i] + nx * h, rz = z[i] + nz * h;
                if (i > 0)
                {
                    // Neither edge may run back on itself: on the inside of a turn tighter than the wake is wide it
                    // did, and the folded strip lay over itself as a hard-edged block of white (the user, 11 Dec).
                    // That edge waits where it was until the turn has gone past it.
                    float dx = x[i] - x[i - 1], dz = z[i] - z[i - 1];
                    if ((lx - plx) * dx + (lz - plz) * dz < 0f) { lx = plx; lz = plz; }
                    if ((rx - prx) * dx + (rz - prz) * dz < 0f) { rx = prx; rz = prz; }
                }
                plx = lx; plz = lz; prx = rx; prz = rz;
                if (lev != curLev)
                {
                    // close the old run on this point, then start the new one here
                    if (cur != null && curLev > 0) { cur.Add(lx, lz, 0f, v); cur.Add(rx, rz, 1f, v); into.Add(cur); }
                    else if (cur != null) used--;           // a run that was never drawn: give the strip back
                    cur = lev > 0 ? Next(tex, lev, 0, 0f) : Next(tex, 0, 0, 0f);
                    curLev = lev;
                }
                cur.Add(lx, lz, 0f, v);
                cur.Add(rx, rz, 1f, v);
            }
            if (cur != null && curLev > 0 && cur.n >= 4) into.Add(cur);
            else if (cur != null) used--;
        }

        void Bursts(List<WbStrip> into)
        {
            const int N = 40;
            foreach (Burst b in bursts)
            {
                float age = (clock - b.born) / b.life;
                float e = 1f - (1f - age) * (1f - age);
                int lev = Level(b.str * (float)Math.Pow(1f - age, 1.3f));
                if (lev <= 0) continue;
                float r0 = b.r * (0.3f + 1.15f * e), th = b.r * (0.12f + 0.3f * (1f - age)) + 0.25f;     // a thin, racing crest
                WbStrip s = Next(TexBand, lev, 0, 0f);
                for (int i = 0; i <= N; i++)
                {
                    double a = Math.PI * 2 * i / N;
                    float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a), along = (float)(i * b.r * 2 * Math.PI / N) / (3f * Math.Max(1f, b.r * 0.5f)) + age;
                    // the leading edge (outside) is the white one
                    s.Add(b.x + ca * (r0 + th), b.z + sa * (r0 + th), 0.02f, along);
                    s.Add(b.x + ca * r0, b.z + sa * r0, 0.98f, along);
                }
                into.Add(s);
            }
        }

        void Drops(List<WbStrip> into)
        {
            foreach (Drop d in drops)
            {
                float age = Clamp01((clock - d.born) / d.life);
                float size, a, x = d.x, z = d.z;
                int tex, layer;
                if (d.kind == 0)
                {
                    float air = clock - d.born;
                    size = d.s0 + (d.s1 - d.s0) * Clamp01(air / 0.6f);
                    a = d.a * S(0f, 0.08f, air) * (1f - 0.35f * Clamp01(air / 1f));
                    z += d.h * 0.7f;                         // height shows as lift up the screen
                    tex = TexSpray; layer = 2;
                }
                else
                {
                    size = d.s0 + (d.s1 - d.s0) * (1f - (1f - age) * (1f - age));
                    a = d.a * (float)Math.Pow(1f - age, 1.3f);
                    tex = TexFleck; layer = 0;
                }
                int lev = Level(a);
                if (lev <= 0) continue;
                WbStrip s = Next(tex, lev, layer, 0f);
                double r = d.rot * Math.PI / 180.0;
                float cx = (float)Math.Cos(r) * size * 0.5f, cz = (float)Math.Sin(r) * size * 0.5f;
                // a square turned by rot: (left, right) pairs at its two ends
                s.Add(x - cx - cz, z - cz + cx, 0f, 0f); s.Add(x - cx + cz, z - cz - cx, 1f, 0f);
                s.Add(x + cx - cz, z + cz + cx, 0f, 1f); s.Add(x + cx + cz, z + cz - cx, 1f, 1f);
                into.Add(s);
            }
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

        // foam lace: bright where bubbles meet, streaked along v. a = the amount of foam, 0 .. 1
        static float Lace(float u, float v, int seed)
        {
            float f1, f2, g1, g2;
            Cells(u * 6f, v * 6f, 6, 6, seed, out f1, out f2);
            Cells(u * 14f, v * 14f, 14, 14, seed + 5, out g1, out g2);
            float lace = S(0.22f, 0.02f, f2 - f1) * 0.75f + S(0.16f, 0.02f, g2 - g1) * 0.45f;
            float patch = Fbm(u * 3f, v * 3f, 3, 3, seed + 11);
            float streak = Fbm(u * 10f, v * 1.5f, 10, 1, seed + 21);          // stretched along v
            return Clamp01(lace * S(0.35f, 0.75f, patch) * 0.9f + S(0.5f, 0.85f, streak) * 0.65f + S(0.6f, 0.85f, patch) * S(0.45f, 0.7f, streak) * 0.45f);
        }

        static void Put(FeederTex t, int x, int y, float r, float g, float b, float a)
        {
            int i = (y * t.W + x) * 4;
            t.Px[i] = (byte)(Clamp01(r) * 255f); t.Px[i + 1] = (byte)(Clamp01(g) * 255f); t.Px[i + 2] = (byte)(Clamp01(b) * 255f); t.Px[i + 3] = (byte)(Clamp01(a) * 255f);
        }

        public static FeederTex Texture(int which)
        {
            switch (which)
            {
                case TexWake:
                {
                    // across (u) soft-edged, along (v) repeating
                    var t = new FeederTex { W = 128, H = 256, Px = new byte[128 * 256 * 4] };
                    for (int y = 0; y < t.H; y++)
                        for (int x = 0; x < t.W; x++)
                        {
                            float u = (x + 0.5f) / t.W, v = (y + 0.5f) / t.H;
                            float edge = S(0f, 0.28f, u) * S(1f, 0.72f, u);
                            float edgeN = S(0.2f, 0.5f, Fbm(u * 4f, v * 6f, 4, 6, 77)) * 0.6f + 0.4f;      // ragged sides
                            float foam = Lace(u, v, 3) * (0.55f + 0.45f * edge);
                            float a = foam * S(0f, 0.55f, edge * edgeN + 0.15f * edge);
                            float lum = 0.86f + 0.12f * foam;
                            Put(t, x, y, lum * 0.94f, lum * 0.98f, lum, a);
                        }
                    return t;
                }
                case TexBand:
                {
                    // across (u): 0 against the hull .. 1 the outer edge; along (v) repeating
                    var t = new FeederTex { W = 96, H = 256, Px = new byte[96 * 256 * 4] };
                    for (int y = 0; y < t.H; y++)
                        for (int x = 0; x < t.W; x++)
                        {
                            float u = (x + 0.5f) / t.W, v = (y + 0.5f) / t.H;
                            float rag = Fbm(u * 2f + 3f, v * 8f, 2, 8, 41);
                            float edge = u + (rag - 0.5f) * 0.5f;                       // a broken outer edge
                            float body = S(1f, 0.55f, edge);                            // solid white water near the hull
                            float lace = Lace(u * 0.7f, v, 9);
                            float a = Clamp01(body * (0.55f + 0.45f * lace) + S(0.9f, 0.6f, edge) * lace * 0.6f) * S(0f, 0.08f, u);
                            float lum = 0.9f + 0.1f * lace;
                            Put(t, x, y, lum * 0.95f, lum * 0.98f, lum, a);
                        }
                    return t;
                }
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
                default:
                {
                    // a fleck of foam where a drop came down
                    var t = new FeederTex { W = 64, H = 64, Px = new byte[64 * 64 * 4] };
                    for (int y = 0; y < 64; y++)
                        for (int x = 0; x < 64; x++)
                        {
                            float u = (x + 0.5f) / 64f, v = (y + 0.5f) / 64f, du = u * 2f - 1f, dv = v * 2f - 1f, r = (float)Math.Sqrt(du * du + dv * dv);
                            float a = Lace(u, v, 17) * S(1f, 0.45f, r + (Fbm(u * 4f, v * 4f, 4, 4, 9) - 0.5f) * 0.5f);
                            Put(t, x, y, 0.9f, 0.95f, 0.98f, a);
                        }
                    return t;
                }
            }
        }
    }
}
