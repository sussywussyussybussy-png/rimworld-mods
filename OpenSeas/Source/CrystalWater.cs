// THE CRYSTAL WATER, PRETTIER (the user, 10 Dec: "make the water look prettier with many effects like waves and unique
// fish underneath", and "allow for integration with Waves"). Drawn over the cesspit's surface only, in view only:
//  - FISH UNDERNEATH, pictures only (not pawns, not catchable), each kind keeping to its own depth of water:
//      glass darts in the shallows, in schools, each with its shadow on the sand below by day and a faint green glow
//      by night; ribbon-eels in the deeper band, slow and sinuous; and two or three great dim wardens circling the
//      whirlpool's mouth far down in the depths.
//    Darts and eels scatter from anyone wading near them, a school all together (a flash of silver by day), then
//    go back to their own ways.
//  - THE WATER ITSELF: slow swells running in toward the whirlpool from all round, rings where something rises, sun
//    glints by day, and light rippling on the sand in scattered patches (never over all of it) in the shallows.
// With RimWorld: Waves loaded, the fish and the light on the sand are drawn in Waves' underwater render queue
// (WavesApi.UnderwaterQueue, read by reflection), so Waves' own foam and light pass over them. The crystal water is
// itself the game's shallow ocean made over (Cesspit.cs), so Waves sees it as sea.
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class CrystalWaterDrawer : MapComponent
    {
        class Swimmer
        {
            public int kind;            // 0 glass dart, 1 ribbon-eel, 2 warden
            public Vector2 pos, vel, aim, offset, lastGood;
            public float size, speed, phase, orbit, scared;
            public Swimmer leader;
        }
        struct Ring { public Vector2 at; public float born, life, r0, r1, alpha; }
        struct Patch { public Vector2 at; public float size, turn, phase, strength; }

        List<Swimmer> fish;
        readonly List<Ring> rings = new List<Ring>();
        readonly List<Ring> glints = new List<Ring>();
        List<Patch> patches;
        float clock, nextSwell, nextRise;
        TerrainDef shallow, mid, deep;
        float deepR = 20f, midR = 50f;
        readonly List<Vector2> wading = new List<Vector2>();        // anyone in the water in view, this frame: the fish scatter from them

        static Material dartMat, eelMat, wardenMat, ringMat, glintMat, causticMat;
        static MaterialPropertyBlock block;
        static int underQueue = -2;

        public CrystalWaterDrawer(Map map) : base(map) { }

        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map || !Cesspit.IsSurface(map)) return;
            try
            {
                if (dartMat == null) MakeMats();
                if (fish == null) Populate();
                float dt = Find.TickManager.Paused ? 0f : Mathf.Min(Time.deltaTime, 0.1f) * Mathf.Min(Find.TickManager.TickRateMultiplier, 4f);
                clock += dt;
                float day = map.skyManager.CurSkyGlow;
                CellRect view = Find.CameraDriver.CurrentViewRect.ExpandedBy(4);
                Vector2 mouth = V(CesspitWhirl.Center(map).ToVector3Shifted());

                DrawPatches(view, day);
                Swells(mouth, dt);
                Rises(view, dt);
                Glints(view, day, dt);
                DrawRings(view);
                Waders(view);
                foreach (Swimmer s in fish) Move(s, mouth, dt);
                foreach (Swimmer s in fish) DrawFish(s, view, day);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the crystal water's drawing: " + e, 81224610); }
        }

        // ---- depth bands
        int Band(IntVec3 c)
        {
            if (!c.InBounds(map)) return -1;
            TerrainDef t = map.terrainGrid.TerrainAt(c);
            if (t == null) return -1;
            if (t == deep) return 2;
            if (t == mid) return 1;
            if (t == shallow) return 0;
            return -1;
        }

        static Vector2 V(Vector3 v) { return new Vector2(v.x, v.z); }
        static IntVec3 C(Vector2 v) { return new IntVec3(Mathf.FloorToInt(v.x), 0, Mathf.FloorToInt(v.y)); }

        bool RandomIn(int band, out Vector2 at)
        {
            for (int i = 0; i < 40; i++)
            {
                IntVec3 c = new IntVec3(Rand.Range(0, map.Size.x), 0, Rand.Range(0, map.Size.z));
                if (Band(c) == band) { at = new Vector2(c.x + Rand.Value, c.z + Rand.Value); return true; }
            }
            at = Vector2.zero;
            return false;
        }

        bool RandomNear(Vector2 from, float r, int band, out Vector2 at)
        {
            for (int i = 0; i < 20; i++)
            {
                Vector2 p = from + Rand.InsideUnitCircle * r;
                if (Band(C(p)) == band) { at = p; return true; }
            }
            at = from;
            return false;
        }

        void Populate()
        {
            shallow = DefDatabase<TerrainDef>.GetNamedSilentFail(Cesspit.WaterDef);
            mid = DefDatabase<TerrainDef>.GetNamedSilentFail(Cesspit.MidDef);
            deep = DefDatabase<TerrainDef>.GetNamedSilentFail(Cesspit.DeepDef);
            fish = new List<Swimmer>();
            patches = new List<Patch>();
            int[] count = new int[3];
            foreach (IntVec3 c in map.AllCells) { int b = Band(c); if (b >= 0) count[b]++; }
            deepR = Mathf.Sqrt(count[2] / Mathf.PI);
            midR = Mathf.Sqrt((count[1] + count[2]) / Mathf.PI);
            Vector2 mouth = V(CesspitWhirl.Center(map).ToVector3Shifted());
            Vector2 at;
            // glass darts, in schools
            int schools = Mathf.Clamp(count[0] / 1100, 3, 14);
            for (int k = 0; k < schools; k++)
            {
                if (!RandomIn(0, out at)) break;
                Swimmer lead = new Swimmer { kind = 0, pos = at, aim = at, lastGood = at, size = Rand.Range(0.42f, 0.55f), speed = Rand.Range(1.8f, 2.6f), phase = Rand.Range(0f, 100f) };
                fish.Add(lead);
                int n = Rand.RangeInclusive(4, 8);
                for (int i = 0; i < n; i++)
                    fish.Add(new Swimmer { kind = 0, leader = lead, pos = at + Rand.InsideUnitCircle, lastGood = at, offset = Rand.InsideUnitCircle * 1.6f, size = lead.size * Rand.Range(0.8f, 1.05f), speed = lead.speed * 1.3f, phase = Rand.Range(0f, 100f) });
            }
            // ribbon-eels in the deeper band
            int eels = count[1] == 0 ? 0 : Mathf.Clamp(count[1] / 1500, 2, 8);
            for (int k = 0; k < eels; k++)
                if (RandomIn(1, out at)) fish.Add(new Swimmer { kind = 1, pos = at, aim = at, lastGood = at, size = Rand.Range(1.3f, 1.9f), speed = Rand.Range(0.7f, 1.1f), phase = Rand.Range(0f, 100f) });
            // the wardens, circling the mouth
            if (count[2] > 0)
                for (int k = Rand.RangeInclusive(2, 3); k > 0; k--)
                {
                    float orbit = Mathf.Lerp(CesspitWhirl.Radius + 3f, Mathf.Max(CesspitWhirl.Radius + 4f, deepR - 3f), Rand.Value);
                    float a = Rand.Range(0f, 6.283f);
                    Vector2 p = mouth + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * orbit;
                    fish.Add(new Swimmer { kind = 2, pos = p, aim = p, lastGood = p, size = Rand.Range(3.4f, 4.8f), speed = Rand.Range(0.45f, 0.7f) * (Rand.Bool ? 1f : -1f), phase = a, orbit = orbit });
                }
            // light on the sand: scattered patches in the shallows, fewer in the deeper band, none in the depths
            for (int x = 3; x < map.Size.x; x += 8)
                for (int z = 3; z < map.Size.z; z += 8)
                {
                    IntVec3 c = new IntVec3(x + Rand.Range(-3, 4), 0, z + Rand.Range(-3, 4));
                    int b = Band(c);
                    if (b < 0 || b == 2 || Rand.Value > (b == 0 ? 0.32f : 0.12f)) continue;
                    patches.Add(new Patch { at = new Vector2(c.x + 0.5f, c.z + 0.5f), size = Rand.Range(4f, 8.5f), turn = Rand.Range(0f, 360f), phase = Rand.Range(0f, 50f), strength = b == 0 ? 1f : 0.55f });
                }
        }

        // ---- the fish
        void Move(Swimmer s, Vector2 mouth, float dt)
        {
            if (dt <= 0f) return;
            if (s.kind == 2)
            {
                s.phase += dt * s.speed / Mathf.Max(4f, s.orbit);
                float wob = s.orbit + Mathf.Sin(clock * 0.13f + s.size) * 1.5f;
                Vector2 p = mouth + new Vector2(Mathf.Cos(s.phase), Mathf.Sin(s.phase)) * wob;
                s.vel = (p - s.pos) / dt;
                s.pos = p;
                return;
            }
            Scatter(s, dt);
            Vector2 aim = s.leader != null ? s.leader.pos + Turn(s.offset, s.leader.vel) : s.aim;
            if (s.leader == null && (aim - s.pos).sqrMagnitude < 1.5f)
            {
                Vector2 next;
                float reach = s.kind == 0 ? 12f : 9f;
                if (RandomNear(s.pos, reach, s.kind, out next)) s.aim = next;
            }
            Vector2 want = aim - s.pos;
            float spd = s.speed * (s.kind == 0 ? 0.75f + 0.5f * Mathf.PerlinNoise(clock * 0.9f, s.phase) : 1f);
            if (s.leader != null) spd = Mathf.Min(spd * 1.4f, want.magnitude * 2f + 0.3f);
            if (s.scared > clock) spd *= 2.2f;
            Vector2 desired = want.sqrMagnitude > 0.0001f ? want.normalized * spd : Vector2.zero;
            s.vel = Vector2.Lerp(s.vel, desired, Mathf.Clamp01(dt * (s.kind == 0 ? 3.5f : 1.2f)));
            Vector2 np = s.pos + s.vel * dt;
            if (Band(C(np)) != s.kind)
            {
                // the edge of its depth: back the way it came, and somewhere else to go
                s.vel = (s.lastGood - s.pos).normalized * spd * 0.5f;
                np = s.pos + s.vel * dt;
                if (s.leader == null) { Vector2 next; if (RandomNear(s.lastGood, 6f, s.kind, out next)) s.aim = next; }
            }
            else s.lastGood = np;
            s.pos = np;
        }

        void Waders(CellRect view)
        {
            wading.Clear();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count && wading.Count < 30; i++)
            {
                Pawn p = all[i];
                if (p == null || p is FishPawn || !view.Contains(p.Position) || Band(p.Position) < 0) continue;
                wading.Add(V(p.DrawPos));
            }
        }

        // A dart or an eel near someone in the water darts away from them (a school goes all together, a flash of
        // silver by day as they turn), and comes back to its own ways once clear.
        void Scatter(Swimmer s, float dt)
        {
            if (s.kind == 2 || wading.Count == 0) return;
            float reach = s.kind == 0 ? 2.6f : 2f;
            for (int i = 0; i < wading.Count; i++)
            {
                Vector2 away = s.pos - wading[i];
                float d = away.magnitude;
                if (d > reach || d < 0.001f) continue;
                away /= d;
                s.vel += away * (reach - d) * 9f * dt;
                if (s.vel.magnitude > s.speed * 2.6f) s.vel = s.vel.normalized * s.speed * 2.6f;
                if (s.scared < clock) s.scared = clock + 0.7f;
                Swimmer lead = s.leader ?? s;
                if (lead.leader == null && lead.scared < clock + 0.5f)
                {
                    Vector2 next;
                    if (RandomNear(lead.pos + away * 7f, 3f, lead.kind, out next)) lead.aim = next;
                    lead.scared = clock + 0.7f;
                }
            }
        }

        static Vector2 Turn(Vector2 v, Vector2 heading)
        {
            if (heading.sqrMagnitude < 0.0001f) return v;
            Vector2 f = heading.normalized, r = new Vector2(f.y, -f.x);
            return f * v.y + r * v.x;
        }

        void DrawFish(Swimmer s, CellRect view, float day)
        {
            IntVec3 c = C(s.pos);
            if (!view.Contains(c)) return;
            float heading = s.vel.sqrMagnitude > 0.0001f ? Mathf.Atan2(s.vel.x, s.vel.y) * Mathf.Rad2Deg : 0f;
            float baseY = AltitudeLayer.TerrainScatter.AltitudeFor();
            if (s.kind == 0)
            {
                float wig = Mathf.Sin(clock * 14f + s.phase) * 9f;
                Quaternion q = Quaternion.AngleAxis(heading + wig, Vector3.up);
                Vector3 scale = new Vector3(s.size * 0.6f, 1f, s.size);
                if (day > 0.25f)       // its shadow on the sand, the sun up
                    Draw(dartMat, new Vector3(s.pos.x + 0.22f, baseY + 0.001f, s.pos.y - 0.3f), q, scale, new Color(0f, 0.06f, 0.05f, 0.22f * day));
                Draw(dartMat, new Vector3(s.pos.x, baseY + 0.003f, s.pos.y), q, scale, new Color(0.86f, 1f, 0.95f, 0.30f + 0.25f * day));
                if (s.scared > clock && day > 0.3f)       // turning in a fright: a flash of silver
                    Draw(glintMat, new Vector3(s.pos.x, baseY + 0.009f, s.pos.y), Quaternion.AngleAxis(s.phase * 30f, Vector3.up), Vector3.one * (s.size * 1.3f), new Color(1f, 1f, 1f, 0.5f * day * (s.scared - clock) / 0.7f));
                if (day < 0.45f)       // by night a faint green glow
                    Draw(glintMat, new Vector3(s.pos.x, baseY + 0.004f, s.pos.y), Quaternion.identity, Vector3.one * (s.size * 1.6f), new Color(0.5f, 1f, 0.7f, (0.45f - day) * (0.5f + 0.5f * Mathf.Sin(clock * 2f + s.phase))));
            }
            else if (s.kind == 1)
            {
                float wig = Mathf.Sin(clock * 3f + s.phase) * 14f;
                Draw(eelMat, new Vector3(s.pos.x, baseY + 0.002f, s.pos.y), Quaternion.AngleAxis(heading + wig, Vector3.up),
                    new Vector3(s.size * 0.32f, 1f, s.size * (1f + 0.06f * Mathf.Sin(clock * 3f + s.phase + 1.5f))), new Color(0.04f, 0.2f, 0.22f, 0.42f));
            }
            else
            {
                float wig = Mathf.Sin(clock * 0.8f + s.size) * 4f;
                Draw(wardenMat, new Vector3(s.pos.x, baseY + 0.0015f, s.pos.y), Quaternion.AngleAxis(heading + wig, Vector3.up),
                    new Vector3(s.size * 0.8f, 1f, s.size), new Color(0.01f, 0.07f, 0.09f, 0.30f));
            }
        }

        // ---- the water
        void DrawPatches(CellRect view, float day)
        {
            if (day < 0.15f) return;
            float y = AltitudeLayer.TerrainScatter.AltitudeFor() + 0.0005f;
            foreach (Patch p in patches)
            {
                if (!view.Contains(C(p.at))) continue;
                float a = day * p.strength * (0.10f + 0.06f * Mathf.Sin(clock * 0.7f + p.phase));
                Quaternion q = Quaternion.AngleAxis(p.turn + clock * 1.5f, Vector3.up);
                float s = p.size * (1f + 0.05f * Mathf.Sin(clock * 0.5f + p.phase * 2f));
                Draw(causticMat, new Vector3(p.at.x, y, p.at.y), q, new Vector3(s, 1f, s), new Color(0.9f, 1f, 0.95f, a));
            }
        }

        void Swells(Vector2 mouth, float dt)
        {
            if (dt <= 0f || clock < nextSwell) return;
            nextSwell = clock + Rand.Range(2.6f, 3.6f);
            Ring r = new Ring { at = mouth, born = clock, life = 16f, r0 = Mathf.Max(midR, CesspitWhirl.Radius + 12f), r1 = CesspitWhirl.Radius * 0.8f, alpha = 0.09f };
            rings.Add(r);
        }

        void Rises(CellRect view, float dt)
        {
            if (dt <= 0f || clock < nextRise) return;
            nextRise = clock + Rand.Range(0.35f, 0.9f);
            IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
            int b = Band(c);
            if (b < 0) return;
            rings.Add(new Ring { at = new Vector2(c.x + Rand.Value, c.z + Rand.Value), born = clock, life = b == 2 ? 2.6f : 1.6f, r0 = 0.25f, r1 = b == 2 ? 2.6f : 1.5f, alpha = 0.35f });
        }

        void Glints(CellRect view, float day, float dt)
        {
            if (dt > 0f && day > 0.3f && glints.Count < 40)
                for (int i = 0; i < 3; i++)
                {
                    if (Rand.Value > day * 0.5f) continue;
                    IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                    if (Band(c) < 0) continue;
                    glints.Add(new Ring { at = new Vector2(c.x + Rand.Value, c.z + Rand.Value), born = clock, life = Rand.Range(0.4f, 0.9f), r0 = Rand.Range(0.35f, 0.7f), alpha = 0.55f * day });
                }
            float y = AltitudeLayer.TerrainScatter.AltitudeFor() + 0.008f;
            for (int i = glints.Count - 1; i >= 0; i--)
            {
                Ring g = glints[i];
                float t = (clock - g.born) / g.life;
                if (t >= 1f || t < 0f) { glints.RemoveAt(i); continue; }
                float a = g.alpha * Mathf.Sin(t * Mathf.PI);
                Draw(glintMat, new Vector3(g.at.x, y, g.at.y), Quaternion.AngleAxis(45f * t, Vector3.up), Vector3.one * g.r0, new Color(1f, 1f, 0.92f, a));
            }
        }

        void DrawRings(CellRect view)
        {
            float y = AltitudeLayer.TerrainScatter.AltitudeFor() + 0.006f;
            for (int i = rings.Count - 1; i >= 0; i--)
            {
                Ring r = rings[i];
                float t = (clock - r.born) / r.life;
                if (t >= 1f || t < 0f) { rings.RemoveAt(i); continue; }
                float rad = Mathf.Lerp(r.r0, r.r1, r.r1 < r.r0 ? t * t * 0.4f + t * 0.6f : Mathf.Sqrt(t));
                bool big = r.r0 > 4f;
                if (!big && !view.Contains(C(r.at))) continue;
                float a = r.alpha * (big ? Mathf.Sin(t * Mathf.PI) : (1f - t));
                Draw(ringMat, new Vector3(r.at.x, y, r.at.y), Quaternion.identity, Vector3.one * (rad * 2f), new Color(0.85f, 1f, 0.95f, a));
            }
        }

        static void Draw(Material m, Vector3 at, Quaternion q, Vector3 scale, Color col)
        {
            block.SetColor(ShaderPropertyIDs.Color, col);
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, q, scale), m, 0, null, 0, block);
        }

        // ---- the pictures, made once
        static int UnderQueue()
        {
            if (underQueue != -2) return underQueue;
            underQueue = -1;
            try
            {
                Type t = GenTypes.GetTypeInAnyAssembly("RimWorldWaves.WavesApi");
                if (t != null)
                {
                    object v = null;
                    PropertyInfo p = t.GetProperty("UnderwaterQueue", BindingFlags.Public | BindingFlags.Static);
                    if (p != null) v = p.GetValue(null, null);
                    else { FieldInfo f = t.GetField("UnderwaterQueue", BindingFlags.Public | BindingFlags.Static); if (f != null) v = f.GetValue(null); }
                    if (v is int && (int)v > 0) underQueue = (int)v;
                }
            }
            catch (Exception e) { Log.Warning("[Open Seas] the crystal water: could not read Waves' underwater queue: " + e.Message); }
            if (underQueue > 0) Log.Message("[Open Seas] the crystal water: its fish and light are drawn under Waves' water (render queue " + underQueue + ").");
            return underQueue;
        }

        static Material Mat(Texture2D t, bool under)
        {
            Material m = new Material(ShaderDatabase.Transparent);
            m.mainTexture = t;
            int q = UnderQueue();
            if (under && q > 0) m.renderQueue = q;
            return m;
        }

        static void MakeMats()
        {
            block = new MaterialPropertyBlock();
            dartMat = Mat(FishTex(64, 0.32f, 0.10f, 0.42f), true);
            eelMat = Mat(FishTex(64, 0.42f, 0f, 0.2f), true);
            wardenMat = Mat(FishTex(128, 0.5f, 0.38f, 0.55f), true);
            causticMat = Mat(CausticTex(128), true);
            ringMat = Mat(RingTex(256), false);
            glintMat = Mat(GlintTex(32), false);
        }

        static Texture2D New(int n)
        {
            Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            return t;
        }

        // A fish seen from above, nose up, white (the material's colour tints it).
        static Texture2D FishTex(int n, float bodyW, float fins, float tailW)
        {
            Texture2D t = New(n);
            Color[] px = new Color[n * n];
            float soft = 2.5f / n;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f, au = Mathf.Abs(u), a = 0f;
                    if (v > -0.6f && v < 0.92f)
                    {
                        float s = (v + 0.6f) / 1.52f;
                        float w = bodyW * Mathf.Pow(Mathf.Sin(s * Mathf.PI), 0.55f);
                        if (s < 0.3f) w = Mathf.Max(w, bodyW * 0.22f);
                        a = Mathf.Max(a, Mathf.Clamp01((w - au) / soft));
                    }
                    if (v <= -0.45f && v > -0.98f)
                    {
                        float s = (-0.45f - v) / 0.53f;
                        float w = 0.05f + tailW * s;
                        float notch = s > 0.55f ? tailW * (s - 0.55f) * 1.6f : -1f;
                        float ta = Mathf.Clamp01((w - au) / soft);
                        if (au < notch) ta *= Mathf.Clamp01((au - notch * 0.6f) / soft);
                        a = Mathf.Max(a, ta);
                    }
                    if (fins > 0f && v > 0.05f && v < 0.5f)
                    {
                        float k = 1f - Mathf.Abs(v - 0.22f) / 0.25f;
                        float w = bodyW * 0.7f + fins * Mathf.Max(0f, k) * (v < 0.22f ? 1f : 0.6f);
                        a = Mathf.Max(a, Mathf.Clamp01((w - au) / soft) * Mathf.Clamp01(k * 3f));
                    }
                    px[y * n + x] = new Color(1f, 1f, 1f, a);
                }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        // Light rippling on the sand: bright wandering lines, fading out to the edge.
        static Texture2D CausticTex(int n)
        {
            Texture2D t = New(n);
            Color[] px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (float)x / n * 6.283f, v = (float)y / n * 6.283f;
                    float f = Mathf.Sin(u * 3f + Mathf.Sin(v * 2f) * 1.6f) + Mathf.Sin(v * 3f + Mathf.Sin(u * 2f + 1f) * 1.6f) + 0.6f * Mathf.Sin((u + v) * 4f);
                    float line = Mathf.Pow(Mathf.Clamp01(1f - Mathf.Abs(f) / 0.55f), 2f);
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float edge = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                    px[y * n + x] = new Color(1f, 1f, 1f, line * edge * edge * 1.6f);
                }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        static Texture2D RingTex(int n)
        {
            Texture2D t = New(n);
            Color[] px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Exp(-Mathf.Pow((d - 0.9f) / 0.035f, 2f)) + 0.35f * Mathf.Exp(-Mathf.Pow((d - 0.8f) / 0.03f, 2f));
                    px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(a));
                }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        static Texture2D GlintTex(int n)
        {
            Texture2D t = New(n);
            Color[] px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float star = Mathf.Clamp01(1f - Mathf.Abs(dx) * 9f) * Mathf.Clamp01(1f - Mathf.Abs(dy)) + Mathf.Clamp01(1f - Mathf.Abs(dy) * 9f) * Mathf.Clamp01(1f - Mathf.Abs(dx));
                    float a = Mathf.Clamp01(Mathf.Exp(-d * d * 18f) + star * 0.7f);
                    px[y * n + x] = new Color(1f, 1f, 1f, a);
                }
            t.SetPixels(px);
            t.Apply();
            return t;
        }
    }
}
