// Drawing the sea. Three things, all driven by the live state:
//  1. The swells themselves (Swell.cs): every swell front is painted, each frame or two, into a map-sized texture
//     exactly where it is - its width, its length, a dark face ahead of the crest, a breaking foam crest, a lighter
//     back slope with foam streaks trailing behind - and that texture is laid over the sea. What you see rolling
//     toward the raft is what will hit it.
//  2. The sea state between swells: a chop layer whose size, speed and strength follow the weather (glassy in a
//     calm, a confused cross-sea in a storm), and whitecap foam patches racing downwind once the wind is up.
//  3. Spray: in strong weather, spray bursts off the water; big swell crests throw spray as they break.
// Everything fades out near land, where Waves' surf takes over. Mesh: one static per-section mesh over sea water
// (like Waves' own layers); the motion is in texture offsets and in the swell texture.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class SwellField
    {
        public const float ChopLength = 9f;
        public const float CrossLength = 5f;
        const float FoamLength = 14f;

        static Material shade, chop, cross, foam, field;
        static Texture2D fieldTex;
        static Color32[] fieldPx;
        static int fieldW, fieldH, fieldMap = -1;
        static float fieldK;
        public static CellRect fieldRect;
        static int lastFrame = -1, lastFieldFrame = -1;
        static float phaseChop, phaseCross, phaseFoam, foamDrift;
        static Map drawnMap;
        static float shownI = -1f;
        static byte[] noise;

        // Distance (cells, capped) from anything that isn't sea water, per map.
        class Field { public byte[] dist; public float[] distF; public bool dirty = true; public int builtFrame = -1; }
        static readonly Dictionary<int, Field> fields = new Dictionary<int, Field>();

        public static void MarkDirty(Map map)
        {
            Field f;
            if (map != null && fields.TryGetValue(map.uniqueID, out f)) f.dirty = true;
        }

        public static void Forget(Map map) { if (map != null) { fields.Remove(map.uniqueID); if (fieldMap == map.uniqueID) fieldMap = -1; } }

        public static int DistanceToLand(Map map, IntVec3 c)
        {
            Field f = FieldFor(map);
            if (f == null || !c.InBounds(map)) return 0;
            return f.dist[map.cellIndices.CellToIndex(c)];
        }

        static Field FieldFor(Map map)
        {
            Field f;
            if (!fields.TryGetValue(map.uniqueID, out f)) { f = new Field(); fields[map.uniqueID] = f; }
            if (f.dist == null || (f.dirty && f.builtFrame != Time.frameCount))
            {
                Build(map, f);
                f.dirty = false;
                f.builtFrame = Time.frameCount;
            }
            return f;
        }

        // Distance to land as a chamfer (3-4) transform: near-Euclidean, so its contours round the corners of an
        // island instead of drawing squares around it (a 4-neighbour step count gave square/diamond rings, and the
        // fade built on them showed as a box around every island).
        static void Build(Map map, Field f)
        {
            int n = map.cellIndices.NumGridCells;
            int sx = map.Size.x, sz = map.Size.z;
            const int Far = 40 * 3 + 3;
            var w = new int[n];
            for (int i = 0; i < n; i++) w[i] = WaterCell(map.cellIndices.IndexToCell(i), map) ? Far : 0;
            for (int z = 0; z < sz; z++)
                for (int x = 0; x < sx; x++)
                {
                    int i = z * sx + x, v = w[i];
                    if (v == 0) continue;
                    if (x > 0) v = Math.Min(v, w[i - 1] + 3);
                    if (z > 0)
                    {
                        v = Math.Min(v, w[i - sx] + 3);
                        if (x > 0) v = Math.Min(v, w[i - sx - 1] + 4);
                        if (x < sx - 1) v = Math.Min(v, w[i - sx + 1] + 4);
                    }
                    w[i] = v;
                }
            for (int z = sz - 1; z >= 0; z--)
                for (int x = sx - 1; x >= 0; x--)
                {
                    int i = z * sx + x, v = w[i];
                    if (v == 0) continue;
                    if (x < sx - 1) v = Math.Min(v, w[i + 1] + 3);
                    if (z < sz - 1)
                    {
                        v = Math.Min(v, w[i + sx] + 3);
                        if (x < sx - 1) v = Math.Min(v, w[i + sx + 1] + 4);
                        if (x > 0) v = Math.Min(v, w[i + sx - 1] + 4);
                    }
                    w[i] = v;
                }
            byte[] d = new byte[n];
            float[] df = new float[n];
            for (int i = 0; i < n; i++) { float c = Mathf.Min(40f, w[i] / 3f); df[i] = c; d[i] = (byte)Mathf.RoundToInt(c); }
            f.dist = d;
            f.distF = df;
        }

        // Fractional distance to land at a cell corner (the average of the four cells around it).
        public static float CornerDistance(Map map, int x, int z)
        {
            Field f = FieldFor(map);
            if (f == null || f.distF == null) return 0f;
            float sum = 0f; int cnt = 0;
            for (int dx = -1; dx <= 0; dx++)
                for (int dz = -1; dz <= 0; dz++)
                {
                    int cx = x + dx, cz = z + dz;
                    if (cx < 0 || cz < 0 || cx >= map.Size.x || cz >= map.Size.z) continue;
                    sum += f.distF[cz * map.Size.x + cx]; cnt++;
                }
            return cnt == 0 ? 0f : sum / cnt;
        }

        // The sea's prevailing direction (radians) - Events keeps it moving; the chop layer uses it as of the
        // section's last rebuild.
        public static float Direction(Map map)
        {
            Events ev = Events.For(map);
            if (ev != null) return ev.prevailing;
            return ((map.Tile.GetHashCode() * 2654435761u) % 6283u) / 1000f;
        }

        public static Vector2 DirVector(Map map, bool cross)
        {
            float a = Direction(map) + (cross ? 0.35f : 0f);
            return new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        }

        // The chop layer is built along the prevailing direction; when that has turned far enough, rebuild it.
        static readonly Dictionary<int, float> bakedDir = new Dictionary<int, float>();

        // ONE heading per map, shared by every section. (Each section used to bake the live heading when it was
        // rebuilt; sections rebuilt at different moments - offscreen ones lazily, or after a terrain change - got
        // slightly different headings, and since the texture coordinate is position . heading, the pattern jumped
        // at every 17-cell section edge: square blocks with seams between them.)
        public static Vector2 BakedVector(Map map)
        {
            float b;
            if (!bakedDir.TryGetValue(map.uniqueID, out b)) { b = Direction(map); bakedDir[map.uniqueID] = b; }
            return new Vector2(Mathf.Cos(b), Mathf.Sin(b));
        }

        static void FollowDirection(Map map)
        {
            float baked;
            if (!bakedDir.TryGetValue(map.uniqueID, out baked)) return;
            if (Mathf.Abs(Mathf.DeltaAngle(baked * Mathf.Rad2Deg, Direction(map) * Mathf.Rad2Deg)) < 18f) return;
            bakedDir[map.uniqueID] = Direction(map);
            map.mapDrawer.RegenerateLayerNow(typeof(SectionLayer_OSSwell));
        }

        // How rough the sea is right now: setting x weather x conditions x wind. 0 = flat.
        public static float Intensity(Map map)
        {
            if (map == null || OpenSeasMod.Settings.swells <= 0.001f || !Sea.IsSeaMap(map)) return 0f;
            float f = OpenSeasMod.Settings.swells * SeaWeather.SwellFactor(map) * Mathf.Max(Favor.Tides, LeviathanSea.FightTides(map));     // the favored command the tides; the Scarred Devil Whale seizes them
            List<GameCondition> conds = map.gameConditionManager.ActiveConditions;
            for (int i = 0; i < conds.Count; i++)
            {
                string dn = conds[i].def.defName;
                if (dn == "DP_SeaStorm" || dn == "DP_StormSwell" || dn == "AC_BenthicStorm") f *= 1.8f;
                else if (dn == "AC_CalmWater") f *= 0.4f;
            }
            float wind = Mathf.Clamp(map.windManager.WindSpeed, 0f, 4f);
            f *= 0.7f + 0.2f * wind;
            Events ev = Events.For(map);
            if (ev != null) f *= ev.SwellBoost();
            return f;
        }

        // Drawn at sea; on other water only while the favored have waves running there.
        public static bool Hidden(Map map)
        {
            if (Sea.IsSeaMap(map)) { if (OpenSeasMod.Settings.swells > 0.001f) return false; }
            Events ev = Events.For(map);
            return ev == null || ev.swells.Count == 0;
        }

        static bool WaterCell(IntVec3 c, Map map) { return Sea.IsSeaMap(map) ? Sea.IsSeaWater(c, map) : Powers.IsWater(c, map); }

        // ------------------------------------------------------------------ materials
        static void Ensure()
        {
            if (shade != null) return;
            noise = new byte[64 * 64];
            var rnd = new System.Random(1234);
            for (int i = 0; i < noise.Length; i++) noise[i] = (byte)rnd.Next(256);
            Blur(noise, 64);
            shade = Make(ChopTex(false), 2508);
            chop = Make(ChopTex(true), 2509);
            cross = Make(ChopTex(true), 2509);
            foam = Make(FoamTex(), 2510);
        }

        static void Blur(byte[] a, int s)
        {
            var b = new byte[a.Length];
            for (int pass = 0; pass < 2; pass++)
            {
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        int sum = 0;
                        for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) sum += a[((y + dy) & (s - 1)) * s + ((x + dx) & (s - 1))];
                        b[y * s + x] = (byte)(sum / 9);
                    }
                Array.Copy(b, a, a.Length);
            }
            // Stretch back to full range.
            int lo = 255, hi = 0;
            foreach (byte v in a) { if (v < lo) lo = v; if (v > hi) hi = v; }
            for (int i = 0; i < a.Length; i++) a[i] = (byte)((a[i] - lo) * 255 / Math.Max(1, hi - lo));
        }

        static Material Make(Texture2D tex, int queue)
        {
            var m = new Material(ShaderDatabase.TransparentPostLight);
            m.mainTexture = tex;
            m.renderQueue = queue;
            return m;
        }

        public static Material Shade { get { Ensure(); return shade; } }
        public static Material Chop { get { Ensure(); return chop; } }
        public static Material Cross { get { Ensure(); return cross; } }
        public static Material Foam { get { Ensure(); return foam; } }

        public static Material SwellMaterial(Map map)
        {
            Ensure();
            if (field == null || fieldMap != map.uniqueID || !fieldRect.Equals(Bands.SeaRect(map)))
            {
                fieldMap = map.uniqueID;
                fieldRect = Bands.SeaRect(map);                  // the sea band (the whole map unless levels are stacked)
                fieldK = Mathf.Min(2f, 512f / Mathf.Max(fieldRect.Width, fieldRect.Height));
                fieldW = Mathf.Max(4, Mathf.RoundToInt(fieldRect.Width * fieldK));
                fieldH = Mathf.Max(4, Mathf.RoundToInt(fieldRect.Height * fieldK));
                fieldTex = new Texture2D(fieldW, fieldH, TextureFormat.RGBA32, false);
                fieldTex.wrapMode = TextureWrapMode.Clamp;
                fieldTex.filterMode = FilterMode.Bilinear;
                fieldPx = new Color32[fieldW * fieldH];
                fieldTex.SetPixels32(fieldPx);
                fieldTex.Apply(false, false);
                if (field == null) field = Make(fieldTex, 2511);
                else field.mainTexture = fieldTex;
            }
            return field;
        }

        // Chop: one wavelength along V, four along U, seamless.
        static Texture2D ChopTex(bool crest)
        {
            const int W = 256, H = 128;
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, true);
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
            {
                float v = y / (float)H;
                for (int x = 0; x < W; x++)
                {
                    float u = x / (float)W;
                    // Wind waves: short, uneven crest segments, not ruled lines. The crest line wanders with smooth
                    // noise (tiling: the noise table wraps at 64), and breaks into dashes of varying length.
                    float wob = (TileNoise(u * 16f, v * 4f, 16, 4) - 0.5f) * 0.35f + (TileNoise(u * 32f + 9f, v * 8f, 32, 8) - 0.5f) * 0.12f;
                    float s = Mathf.Sin(2f * Mathf.PI * (v + wob));
                    float dash = TileNoise(u * 24f + 3f, v * 2f + 31f, 24, 2);
                    float breakup = Mathf.Clamp01((dash - 0.38f) * 2.2f);
                    Color32 c;
                    if (crest)
                    {
                        float k = Mathf.Pow(Mathf.Max(0f, s), 10f);
                        float a = Mathf.Clamp01(k * 0.75f * breakup);
                        c = new Color32(205, 228, 240, (byte)(a * 255f));
                    }
                    else
                    {
                        float k = Mathf.Pow(Mathf.Max(0f, -s), 2.2f) * (0.55f + 0.45f * TileNoise(u * 8f + 17f, v * 2f, 8, 2));
                        c = new Color32(6, 24, 36, (byte)(Mathf.Clamp01(k * 0.5f) * 255f));
                    }
                    px[y * W + x] = c;
                }
            }
            tex.SetPixels32(px);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Trilinear;
            tex.Apply(true, false);
            return tex;
        }

        // Smooth noise that repeats every perX units along x and perY along y: a texture whose u spans perX units and
        // whose v spans perY units then tiles without a seam. (It used to wrap only every 64 units while the textures
        // spanned 16, 8, 4 or 2: the pattern jumped at every tile edge, which drew faint rectangles all over the sea.)
        static int Wrap(int i, int per) { i %= per; return i < 0 ? i + per : i; }

        static float TileNoise(float x, float y, int perX, int perY)
        {
            int xf = Mathf.FloorToInt(x), yf = Mathf.FloorToInt(y);
            float fx = x - xf, fy = y - yf;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            int x0 = Wrap(xf, perX), x1 = Wrap(xf + 1, perX), y0 = Wrap(yf, perY), y1 = Wrap(yf + 1, perY);
            float a = noise[y0 * 64 + x0], b = noise[y0 * 64 + x1];
            float c = noise[y1 * 64 + x0], e = noise[y1 * 64 + x1];
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, e, fx), fy) / 255f;
        }

        // Wind streaks: in a gale, foam torn off the breaking crests is dragged into long thin lines running WITH the
        // wind. Thin along U (across the wind), long along V (downwind), slightly wavy, tapered at both ends. Seamless.
        static Texture2D FoamTex()
        {
            const int S = 256;
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, true);
            var px = new Color32[S * S];
            var rnd = new System.Random(99);
            var acc = new float[S * S];
            for (int b = 0; b < 110; b++)
            {
                float cx = rnd.Next(S), cy = rnd.Next(S);
                int len = 50 + rnd.Next(170);
                float width = 0.6f + (float)rnd.NextDouble() * 1.1f, strength = 0.35f + (float)rnd.NextDouble() * 0.65f;
                float phase = (float)rnd.NextDouble() * 6.28f, wav = 1f + (float)rnd.NextDouble() * 2.5f;
                for (int i = 0; i < len; i++)
                {
                    float t = i / (float)len;
                    float taper = Mathf.Sin(Mathf.PI * t);
                    float xC = cx + Mathf.Sin(phase + t * 6.28f) * wav;
                    int y = ((int)cy + i) % S;
                    for (int dx = -3; dx <= 3; dx++)
                    {
                        int x = (((int)Mathf.Round(xC) + dx) % S + S) % S;
                        float d = Mathf.Abs(x - xC);
                        if (d > S / 2) d = S - d;
                        float k = Mathf.Exp(-(d * d) / (width * width)) * taper * strength;
                        acc[y * S + x] += k;
                    }
                }
            }
            for (int i = 0; i < acc.Length; i++)
            {
                float speck = noise[((i / S) & 63) * 64 + (i & 63)] / 255f;
                float a = Mathf.Clamp01(acc[i] * (0.65f + 0.35f * speck));
                px[i] = new Color32(232, 242, 247, (byte)(a * 220f));
            }
            tex.SetPixels32(px);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Trilinear;
            tex.Apply(true, false);
            return tex;
        }

        // ------------------------------------------------------------------ per frame
        public static void FrameUpdate(Map map)
        {
            if (lastFrame == Time.frameCount) return;
            lastFrame = Time.frameCount;
            Ensure();
            FollowDirection(map);
            if (fieldMap == map.uniqueID && !fieldRect.Equals(Bands.SeaRect(map))) map.mapDrawer.RegenerateLayerNow(typeof(SectionLayer_OSSwell));   // levels became known
            float target = Intensity(map);
            if (drawnMap != map || shownI < 0f) { shownI = target; drawnMap = map; }
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            shownI = Mathf.MoveTowards(shownI, target, dt * 0.25f);
            float I = shownI;
            float gs = Find.TickManager == null || Find.TickManager.Paused ? 0f : Find.TickManager.TickRateMultiplier;
            float g = dt * gs;

            // Sea state between the swells, all running one way (the prevailing direction): a calm sea is long, faint
            // and slow; a storm sea is shorter, steeper, darker in the troughs and fast, with the wind tearing foam
            // off into long streaks downwind. The drama itself comes from the swell fronts.
            float rough = Mathf.Clamp01((I - 0.3f) / 2.7f);                // 0 calm .. 1 hurricane
            float chopScale = Mathf.Lerp(0.8f, 1.5f, rough);              // larger = shorter waves
            phaseChop += g * Mathf.Lerp(0.5f, 2.0f, rough) / ChopLength;
            phaseFoam += g * Mathf.Lerp(1.5f, 6f, rough) / FoamLength;   // streaks race downwind
            Wrap(ref phaseChop); Wrap(ref phaseFoam);
            float seaK = Sea.IsSeaMap(map) ? 1f : 0f;          // lakes: only the called waves, no chop
            Set(shade, phaseChop, chopScale, 0f, Mathf.Lerp(0.05f, 0.5f, rough) * seaK);
            Set(chop, phaseChop, chopScale, 0f, Mathf.Lerp(0.04f, 0.32f, rough) * seaK);
            Set(foam, phaseFoam, 1f, 0f, Mathf.Clamp01((rough - 0.25f) * 0.75f) * seaK);

            // The swell fronts, at most every other frame.
            if (Time.frameCount - lastFieldFrame >= 2)
            {
                lastFieldFrame = Time.frameCount;
                PaintSwells(map, I);
            }
            if (gs > 0f) Spray(map, I);
        }

        static void Wrap(ref float p) { if (p > 1000f) p -= 1000f; }

        static void Set(Material m, float phase, float scale, float uOffset, float alpha)
        {
            m.mainTextureScale = new Vector2(scale, scale);
            m.mainTextureOffset = new Vector2(uOffset, -phase);
            Color c = m.color;
            c.a = Mathf.Clamp01(alpha);
            m.color = c;
        }

        static void PaintSwells(Map map, float I)
        {
            Events ev = Events.For(map);
            SwellMaterial(map);
            Array.Clear(fieldPx, 0, fieldPx.Length);
            if (ev != null && ev.swells.Count > 0)
            {
                Vector2 center = Bands.SeaCenter(map);
                foreach (Swell s in ev.swells) if (!s.tsunami) Paint(s, center, I);     // tsunamis draw themselves (Tsunami.cs)
            }
            fieldTex.SetPixels32(fieldPx);
            fieldTex.Apply(false, false);
        }

        // Narrows [lo,hi] (in x, relative to map centre) to where vmin <= value <= vmax, with value = c - k*x
        // (negate = true) or value = k*x + c (negate = false).
        static void Clip(float k, float c, float vmin, float vmax, bool negate, ref float lo, ref float hi)
        {
            if (negate) { k = -k; }
            if (Mathf.Abs(k) < 1e-5f)
            {
                if (c < vmin || c > vmax) { lo = 1; hi = 0; }
                return;
            }
            float a = (vmin - c) / k, b = (vmax - c) / k;
            if (a > b) { float t = a; a = b; b = t; }
            if (a > lo) lo = a;
            if (b < hi) hi = b;
        }

        // Smooth, tiling value noise from the 64x64 table.
        static float Noise(float x, float y)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            float a = noise[(y0 & 63) * 64 + (x0 & 63)], b = noise[(y0 & 63) * 64 + ((x0 + 1) & 63)];
            float c = noise[((y0 + 1) & 63) * 64 + (x0 & 63)], e = noise[((y0 + 1) & 63) * 64 + ((x0 + 1) & 63)];
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, e, fx), fy) / 255f;
        }

        static void Paint(Swell s, Vector2 center, float I)
        {
            float L = s.Length, W = s.Width;
            Vector2 dir = s.dir, perp = s.Perp;
            // Bigger swells: a deeper shadowed face ahead, a thick breaking crest, a whitewater band behind it,
            // and a broad back slope - a wall of water, not a line.
            float big = s.mega ? 1f : Mathf.Clamp01((L - 4f) / 18f);       // 0 gentle .. 1 monstrous (the favored's towering wave: always)
            float face = Mathf.Lerp(1.5f, 6f, big);
            float crestW = Mathf.Lerp(0.8f, 3.2f, big) + L * 0.05f;
            float white = crestW * Mathf.Lerp(1.2f, 3.2f, big);           // whitewater band behind the crest
            float strengthA = Mathf.Clamp01(0.5f + L / 14f) * Mathf.Clamp(0.8f + 0.1f * I, 0.7f, 1.3f);
            Vector2 c0 = center + dir * (s.pos + face + 0.5f) + perp * s.lateral;
            Vector2 back = -dir * (L + face + 1f), side = perp * (W * 0.5f);
            float minX = Mathf.Min(Mathf.Min((c0 + side).x, (c0 - side).x), Mathf.Min((c0 + side + back).x, (c0 - side + back).x));
            float maxX = Mathf.Max(Mathf.Max((c0 + side).x, (c0 - side).x), Mathf.Max((c0 + side + back).x, (c0 - side + back).x));
            float minZ = Mathf.Min(Mathf.Min((c0 + side).y, (c0 - side).y), Mathf.Min((c0 + side + back).y, (c0 - side + back).y));
            float maxZ = Mathf.Max(Mathf.Max((c0 + side).y, (c0 - side).y), Mathf.Max((c0 + side + back).y, (c0 - side + back).y));
            int tx0 = Mathf.Max(0, Mathf.FloorToInt((minX - fieldRect.minX) * fieldK)), tx1 = Mathf.Min(fieldW - 1, Mathf.CeilToInt((maxX - fieldRect.minX) * fieldK));
            int tz0 = Mathf.Max(0, Mathf.FloorToInt((minZ - fieldRect.minZ) * fieldK)), tz1 = Mathf.Min(fieldH - 1, Mathf.CeilToInt((maxZ - fieldRect.minZ) * fieldK));
            if (tx0 > tx1 || tz0 > tz1) return;
            float inv = 1f / fieldK;
            int seed = s.id * 37;
            for (int tz = tz0; tz <= tz1; tz++)
            {
                float z = fieldRect.minZ + (tz + 0.5f) * inv - center.y;
                // Only the x-range this swell actually covers on this row: -face <= d <= L and |p| <= W/2.
                float lo = -1e9f, hi = 1e9f;
                Clip(dir.x, s.pos - z * dir.y, -face, L, true, ref lo, ref hi);        // d = (pos - z*dir.y) - x*dir.x
                Clip(perp.x, z * perp.y - s.lateral, -W * 0.5f, W * 0.5f, false, ref lo, ref hi); // p = x*perp.x + (z*perp.y - lateral)
                int rx0 = Mathf.Max(tx0, Mathf.FloorToInt((lo + center.x - fieldRect.minX) * fieldK) - 1);
                int rx1 = Mathf.Min(tx1, Mathf.CeilToInt((hi + center.x - fieldRect.minX) * fieldK) + 1);
                for (int tx = rx0; tx <= rx1; tx++)
                {
                    float x = fieldRect.minX + (tx + 0.5f) * inv - center.x;
                    float along = x * dir.x + z * dir.y;
                    float d = s.pos - along;                       // behind the crest (+)
                    if (d < -face || d > L) continue;
                    float p = x * perp.x + z * perp.y - s.lateral;
                    float taper = s.Taper(p);
                    if (taper <= 0.01f) continue;
                    // Foam pattern rides with the swell (smoothly sampled, so it reads as foam, not dots).
                    float n = Noise(d * 1.6f + seed, p * 0.9f + seed * 0.5f);
                    float n2 = Noise(d * 0.5f + 17f + seed, p * 0.35f + 5f);
                    float r, gC, b, a;
                    if (d < 0f)
                    {
                        // Shadowed face rising ahead of the crest, darkest right under the lip.
                        float k = 1f + d / face;
                        k = k * k;
                        r = 3f; gC = 14f; b = 22f; a = Mathf.Lerp(0.38f, 0.7f, big) * k;
                    }
                    else if (d < crestW)
                    {
                        // Breaking crest.
                        float k = 1f - Mathf.Abs(d / crestW - 0.35f) / 0.65f;
                        r = 238f; gC = 246f; b = 251f; a = Mathf.Clamp01(k * 1.3f) * (0.6f + 0.4f * n) * Mathf.Lerp(0.8f, 1f, big);
                    }
                    else if (d < white)
                    {
                        // Whitewater tumbling behind the crest.
                        float sW = (d - crestW) / Mathf.Max(0.3f, white - crestW);
                        float foamy = Mathf.Clamp01((n * 0.7f + n2 * 0.5f) - sW * 0.6f);
                        r = Mathf.Lerp(120f, 232f, foamy); gC = Mathf.Lerp(170f, 242f, foamy); b = Mathf.Lerp(180f, 248f, foamy);
                        a = Mathf.Lerp(0.35f, 0.85f, foamy) * (1f - sW * 0.4f) * Mathf.Lerp(0.6f, 1f, big);
                    }
                    else
                    {
                        // Back slope: lit water with foam streaks trailing off the crest.
                        float sBack = (d - white) / Mathf.Max(0.5f, L - white);
                        float body = Mathf.Pow(1f - sBack, 1.3f);
                        float thr = Mathf.Lerp(0.62f, 0.45f, big);
                        float streak = n > thr ? (n - thr) / (1f - thr) * (1f - sBack) : 0f;
                        float wFoam = Mathf.Clamp01(streak * 1.5f);
                        r = Mathf.Lerp(Mathf.Lerp(60f, 90f, big), 230f, wFoam); gC = Mathf.Lerp(Mathf.Lerp(110f, 150f, big), 242f, wFoam); b = Mathf.Lerp(Mathf.Lerp(130f, 165f, big), 248f, wFoam);
                        a = Mathf.Max(body * Mathf.Lerp(0.22f, 0.5f, big), wFoam * 0.6f);
                    }
                    a *= taper * strengthA;
                    if (a <= 0.01f) continue;
                    int idx = tz * fieldW + tx;
                    Color32 old = fieldPx[idx];
                    byte na = (byte)Mathf.Min(255f, a * 255f);
                    if (na <= old.a) continue;
                    fieldPx[idx] = new Color32((byte)r, (byte)gC, (byte)b, na);
                }
            }
        }

        // Spray off a rough sea and off big breaking crests, in view only.
        static void Spray(Map map, float I)
        {
            CellRect view = Find.CameraDriver.CurrentViewRect;
            view.ClipInsideMap(map);
            if (view.Area <= 0) return;
            Events ev = Events.For(map);
            if (ev == null) return;
            Vector2 center = Bands.SeaCenter(map);
            foreach (Swell s in ev.swells)
            {
                if (s.tsunami) continue;
                float L = s.Length;
                if (L < 6f || !Rand.Chance(Mathf.Clamp01((L - 5f) / 8f))) continue;      // spray only where crests break
                float p = Rand.Range(-0.45f, 0.45f) * s.Width;
                if (s.Taper(p) < 0.3f) continue;
                Vector2 w = center + s.dir * (s.pos - 0.3f) + s.Perp * (s.lateral + p);
                IntVec3 c = new IntVec3((int)w.x, 0, (int)w.y);
                if (!c.InBounds(map) || !view.Contains(c) || !Sea.IsSeaWater(c, map) || DistanceToLand(map, c) < 3) continue;
                FleckMaker.WaterSplash(new Vector3(w.x, 0f, w.y), map, Rand.Range(1.2f, 2.2f) * Mathf.Clamp(L / 10f, 0.8f, 2f), Rand.Range(3f, 6f));
            }
        }
    }

    public class SectionLayer_OSSwell : SectionLayer
    {
        public SectionLayer_OSSwell(Section section) : base(section)
        {
            relevantChangeTypes = (ulong)MapMeshFlagDefOf.Terrain;
        }

        public override void DrawLayer()
        {
            Map map = Map;
            if (map == null || SwellField.Hidden(map)) return;
            SwellField.FrameUpdate(map);
            base.DrawLayer();
        }

        public override void Regenerate()
        {
            ClearSubMeshes(MeshParts.All);
            Map map = Map;
            if (map == null) return;
            SwellField.MarkDirty(map);
            bool sea = Sea.IsSeaMap(map);
            Vector2 dm = SwellField.BakedVector(map);
            Vector2 df = new Vector2(dm.x, dm.y);
            LayerSubMesh shade = GetSubMesh(SwellField.Shade);
            LayerSubMesh chop = GetSubMesh(SwellField.Chop);
            LayerSubMesh foam = GetSubMesh(SwellField.Foam);
            LayerSubMesh field = GetSubMesh(SwellField.SwellMaterial(map));
            float y = AltitudeLayer.TerrainScatter.AltitudeFor() + 0.0036f;
            CellRect fr = SwellField.fieldRect;
            float sx = fr.Width, sz = fr.Height;
            foreach (IntVec3 c in section.CellRect)
            {
                if (sea ? !Sea.IsSeaWater(c, map) : !Powers.IsWater(c, map)) continue;
                if (!fr.Contains(c)) continue;                        // other levels of a stacked map: not the sea
                if (sea && SwellField.DistanceToLand(map, c) < 2) continue;
                byte a00 = Fade(map, c.x, c.z), a10 = Fade(map, c.x + 1, c.z), a11 = Fade(map, c.x + 1, c.z + 1), a01 = Fade(map, c.x, c.z + 1);
                if (a00 == 0 && a10 == 0 && a11 == 0 && a01 == 0) continue;
                Quad(shade, c, y, dm, SwellField.ChopLength, a00, a10, a11, a01);
                Quad(chop, c, y + 0.0001f, dm, SwellField.ChopLength, a00, a10, a11, a01);
                Quad(foam, c, y + 0.0002f, df, 14f, a00, a10, a11, a01);
                // The live swell texture covers the whole map once.
                int i = field.verts.Count;
                AddMapVert(field, c.x, c.z, y + 0.0003f, fr, a00);
                AddMapVert(field, c.x + 1, c.z, y + 0.0003f, fr, a10);
                AddMapVert(field, c.x + 1, c.z + 1, y + 0.0003f, fr, a11);
                AddMapVert(field, c.x, c.z + 1, y + 0.0003f, fr, a01);
                field.tris.Add(i); field.tris.Add(i + 2); field.tris.Add(i + 1);
                field.tris.Add(i); field.tris.Add(i + 3); field.tris.Add(i + 2);
            }
            FinalizeMesh(MeshParts.All);
        }

        // Fades in smoothly from 3 to 17 cells off the coast, over the same water where Waves' own near-shore tint
        // fades out (14-21 cells), so the two cross-fade instead of meeting at an edge.
        byte Fade(Map map, int x, int z)
        {
            float d = SwellField.CornerDistance(map, x, z);
            if (!Sea.IsSeaMap(map)) return (byte)(Mathf.Clamp01(d / 2f) * 255f);      // lakes and rivers: right up to the bank
            float t = Mathf.Clamp01((d - 3f) / 14f);
            return (byte)(t * t * (3f - 2f * t) * 255f);
        }

        static void Quad(LayerSubMesh sm, IntVec3 c, float y, Vector2 dir, float length, byte a00, byte a10, byte a11, byte a01)
        {
            int i = sm.verts.Count;
            AddVert(sm, c.x, c.z, y, dir, length, a00);
            AddVert(sm, c.x + 1, c.z, y, dir, length, a10);
            AddVert(sm, c.x + 1, c.z + 1, y, dir, length, a11);
            AddVert(sm, c.x, c.z + 1, y, dir, length, a01);
            sm.tris.Add(i); sm.tris.Add(i + 2); sm.tris.Add(i + 1);
            sm.tris.Add(i); sm.tris.Add(i + 3); sm.tris.Add(i + 2);
        }

        static void AddVert(LayerSubMesh sm, float x, float z, float y, Vector2 dir, float length, byte a)
        {
            sm.verts.Add(new Vector3(x, y, z));
            sm.colors.Add(new Color32(255, 255, 255, a));
            float along = (x * dir.x + z * dir.y) / length;
            float across = (-x * dir.y + z * dir.x) / (length * 4f);
            sm.uvs.Add(new Vector3(across, along, 0f));
        }

        static void AddMapVert(LayerSubMesh sm, float x, float z, float y, CellRect fr, byte a)
        {
            sm.verts.Add(new Vector3(x, y, z));
            sm.colors.Add(new Color32(255, 255, 255, a));
            sm.uvs.Add(new Vector3((x - fr.minX) / fr.Width, (z - fr.minZ) / fr.Height, 0f));
        }
    }
}
