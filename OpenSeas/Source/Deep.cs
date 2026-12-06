// Under the sea: what the leviathans share on a level below the surface (Ocean Floor's sea floor, Ocean Overhaul's
// seabed, a level made by a dive).
//   Deep.Is(map)        - this map is under the sea.
//   Deep.Home(map)      - a sea, or a level under one: somewhere a leviathan can be.
//   Deep.Water(c, map)  - somewhere a leviathan can swim and strike: sea water at the surface; under the sea every
//                         cell that is not solid rock or wall, because all of it is water there.
//   Deep.Solid(c, map)  - rock, a wall, anything that fills its cell.
//   Deep.Splash(...)    - a splash at the surface; under the sea, where nothing can splash, bubbles and silt.
//   Deep.Bubbles / Silt / Blood / Sparks - small things that drift in the water (DeepFx draws them; they are only
//                         looks, never saved).
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class Deep
    {
        static readonly Dictionary<int, bool> under = new Dictionary<int, bool>();
        static readonly Dictionary<int, Map> owners = new Dictionary<int, Map>();      // map ids restart in every game

        public static bool Is(Map map)
        {
            if (map == null) return false;
            bool r; Map owner;
            if (under.TryGetValue(map.uniqueID, out r) && owners.TryGetValue(map.uniqueID, out owner) && owner == map) return r;
            try { r = Diving.Underwater(map) && !Sea.IsDeckMap(map); } catch (Exception) { r = false; }
            under[map.uniqueID] = r; owners[map.uniqueID] = map;
            return r;
        }

        public static bool Home(Map map) { return map != null && (Is(map) || Sea.IsSeaMap(map)); }

        // Any of the great things' bodies (the pawns that are only somewhere to hit them). They do not harm one another.
        public static bool Great(Thing t)
        {
            return t != null && (t is DrillerPart || t is EnvoyPart || t is GodPart || t is CareyPart || LeviathanSea.IsPart(t));
        }

        // Ocean Floor's levels are airless and under pressure by the game's own rules, and both spare a creature
        // whose race has full vacuum resistance. The race defs say so; this says it again for every pawn class of
        // ours that is only somewhere to hit, in case a def was changed or left out.
        static bool proofed;
        public static void Proof()
        {
            if (proofed) return;
            proofed = true;
            try
            {
                StatDef vr = DefDatabase<StatDef>.GetNamedSilentFail("VacuumResistance");
                if (vr == null) return;
                foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                {
                    if (d.race == null || d.thingClass == null || d.thingClass.Namespace != "OpenSeas" || !typeof(Pawn).IsAssignableFrom(d.thingClass)) continue;
                    if (d.race.thinkTreeMain == null || !d.race.thinkTreeMain.defName.StartsWith("OS_")) continue;
                    if (d.statBases == null) d.statBases = new List<StatModifier>();
                    StatModifier m = d.statBases.Find(delegate(StatModifier x) { return x != null && x.stat == vr; });
                    if (m == null) d.statBases.Add(new StatModifier { stat = vr, value = 1f });
                    else if (m.value < 1f) m.value = 1f;
                }
            }
            catch (Exception e) { Log.Warning("[Open Seas] could not make the great things proof against the deep: " + e.Message); }
        }


        public static bool Solid(IntVec3 c, Map map)
        {
            if (!c.InBounds(map)) return true;
            Building ed = c.GetEdifice(map);
            if (ed != null && ed.def.passability == Traversability.Impassable) return true;
            TerrainDef t = map.terrainGrid.TerrainAt(c);
            return t != null && t.passability == Traversability.Impassable && !t.IsWater;
        }

        public static bool Water(IntVec3 c, Map map)
        {
            if (map == null || !c.InBounds(map)) return false;
            if (Is(map)) return !Solid(c, map);
            return Sea.IsSeaWater(c, map);
        }

        // Somebody of the colony is here, or has built here: a level nobody is on is left alone.
        public static bool Peopled(Map map)
        {
            if (map == null) return false;
            if (map.mapPawns.FreeColonistsSpawnedCount > 0) return true;
            return map.listerBuildings != null && map.listerBuildings.allBuildingsColonist.Count > 0;
        }

        // ------------------------------------------------------------------ what drifts in the water
        public static void Splash(Vector3 at, Map map, float size, float velocity)
        {
            if (map == null) return;
            if (Is(map)) { Bubbles(at, map, size * 0.5f, Mathf.Clamp(Mathf.RoundToInt(size * 1.5f), 2, 14)); if (size > 2.5f) Silt(at, map, size * 0.45f, 1); return; }
            IntVec3 c = at.ToIntVec3();
            if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(at, map, size, velocity);
        }

        public static void Bubbles(Vector3 at, Map map, float radius, int count)
        {
            DeepFx fx = DeepFx.For(map);
            if (fx == null || !fx.Seen(at, radius)) return;
            for (int i = 0; i < count; i++)
            {
                Vector2 o = Rand.InsideUnitCircle * radius;
                fx.Add(DeepFx.Bubble, at.x + o.x, at.z + o.y, Rand.Range(-0.15f, 0.15f), Rand.Range(0.5f, 1.3f), Rand.Range(0.12f, 0.42f), 0.05f, Rand.Range(1.4f, 3.2f), 0.85f);
            }
        }

        public static void Silt(Vector3 at, Map map, float radius, int count)
        {
            DeepFx fx = DeepFx.For(map);
            if (fx == null || !fx.Seen(at, radius)) return;
            for (int i = 0; i < count; i++)
            {
                Vector2 o = Rand.InsideUnitCircle * radius * 0.6f;
                fx.Add(DeepFx.Cloud, at.x + o.x, at.z + o.y, Rand.Range(-0.2f, 0.2f), Rand.Range(-0.05f, 0.25f), Mathf.Max(0.8f, radius) * Rand.Range(0.8f, 1.2f), Mathf.Max(0.4f, radius * 0.5f), Rand.Range(2.5f, 5f), 0.5f);
            }
        }

        public static void Blood(Vector3 at, Map map, float radius, int count)
        {
            DeepFx fx = DeepFx.For(map);
            if (fx == null || !fx.Seen(at, radius)) return;
            for (int i = 0; i < count; i++)
            {
                Vector2 o = Rand.InsideUnitCircle * radius * 0.5f;
                fx.Add(DeepFx.Gore, at.x + o.x, at.z + o.y, Rand.Range(-0.25f, 0.25f), Rand.Range(-0.1f, 0.3f), Mathf.Max(0.5f, radius) * Rand.Range(0.7f, 1.1f), Mathf.Max(0.3f, radius * 0.35f), Rand.Range(3f, 6f), 0.62f);
            }
        }

        public static void Sparks(Vector3 at, Map map, float radius, int count)
        {
            DeepFx fx = DeepFx.For(map);
            if (fx == null || !fx.Seen(at, radius)) return;
            for (int i = 0; i < count; i++)
            {
                Vector2 o = Rand.InsideUnitCircle * radius * 0.3f, v = Rand.InsideUnitCircle.normalized * Rand.Range(3f, 9f);
                fx.Add(DeepFx.Spark, at.x + o.x, at.z + o.y, v.x, v.y, Rand.Range(0.25f, 0.6f), -0.3f, Rand.Range(0.18f, 0.45f), 1f);
            }
        }

        public static Texture2D MakeTex(Color32[] px, int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, true);
            t.SetPixels32(px);
            t.wrapMode = TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Trilinear;
            t.Apply(true, false);
            return t;
        }

        public static Material MakeMat(Texture2D t, Shader s, int queue)
        {
            var m = new Material(s);
            m.mainTexture = t;
            m.renderQueue = queue;
            return m;
        }

        public static void Shake(Map map, float mag)
        {
            if (Find.CurrentMap == map && Find.CameraDriver != null && Find.CameraDriver.shaker != null) Find.CameraDriver.shaker.DoShake(mag);
        }

        public static void Play(Map map, string def)
        {
            if (Find.CurrentMap != map) return;
            SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail(def);
            if (sd != null) Verse.Sound.SoundStarter.PlayOneShotOnCamera(sd, map);
        }
    }

    // The bubbles, silt, blood and sparks of one map. Looks only: nothing here is saved, and nothing is made for a
    // map nobody is looking at.
    public class DeepFx : MapComponent
    {
        public const int Bubble = 0, Cloud = 1, Gore = 2, Spark = 3;
        const int Max = 1400, Steps = 6;

        struct P { public int kind; public float x, z, vx, vz, size, grow, life, age, alpha, rot, wob; }

        readonly P[] ps = new P[Max];
        int n;
        static Material[][] mats;
        static readonly Dictionary<int, DeepFx> byMap = new Dictionary<int, DeepFx>();

        public DeepFx(Map map) : base(map) { }

        public static DeepFx For(Map map)
        {
            if (map == null || map != Find.CurrentMap) return null;
            DeepFx f;
            if (byMap.TryGetValue(map.uniqueID, out f) && f.map == map) return f;
            f = map.GetComponent<DeepFx>();
            if (f != null) byMap[map.uniqueID] = f;
            return f;
        }

        public bool Seen(Vector3 at, float radius)
        {
            if (Find.CurrentMap != map || Find.CameraDriver == null) return false;
            CellRect v = Find.CameraDriver.CurrentViewRect.ExpandedBy(4 + Mathf.CeilToInt(radius));
            return v.Contains(at.ToIntVec3());
        }

        public void Add(int kind, float x, float z, float vx, float vz, float size, float grow, float life, float alpha)
        {
            if (n >= Max) return;
            ps[n].kind = kind; ps[n].x = x; ps[n].z = z; ps[n].vx = vx; ps[n].vz = vz; ps[n].size = size; ps[n].grow = grow;
            ps[n].life = life; ps[n].age = 0f; ps[n].alpha = alpha; ps[n].rot = Rand.Range(0f, 360f); ps[n].wob = Rand.Range(0f, 6.28f);
            n++;
        }

        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map) { n = 0; return; }
            Ripsaw.Update(map);
            if (n == 0) return;
            try { Run(); }
            catch (Exception e) { n = 0; Log.ErrorOnce("[Open Seas] drawing what drifts in the water: " + e, 81223301); }
        }

        void Run()
        {
            Ensure();
            float dt = Find.TickManager.Paused ? 0f : Mathf.Min(0.1f, Time.deltaTime) * Mathf.Min(3f, Find.TickManager.TickRateMultiplier);
            float y = AltitudeLayer.MoteOverhead.AltitudeFor();
            float time = Time.realtimeSinceStartup;
            for (int i = 0; i < n; i++)
            {
                ps[i].age += dt;
                if (ps[i].age >= ps[i].life) { ps[i] = ps[n - 1]; n--; i--; continue; }
                float k = ps[i].age / ps[i].life;
                int kind = ps[i].kind;
                float drag = kind == Spark ? 5f : kind == Bubble ? 0.4f : 1.2f;
                ps[i].vx -= ps[i].vx * Mathf.Min(1f, drag * dt);
                if (kind != Bubble) ps[i].vz -= ps[i].vz * Mathf.Min(1f, drag * dt);
                ps[i].x += ps[i].vx * dt; ps[i].z += ps[i].vz * dt;
                ps[i].size += ps[i].grow * dt;
                float wob = kind == Bubble ? Mathf.Sin(time * 5f + ps[i].wob) * 0.07f : 0f;
                float a = ps[i].alpha * (kind == Spark ? 1f - k : Mathf.Clamp01(k * 8f) * (1f - k * k));
                int step = Mathf.Clamp(Mathf.RoundToInt(a * Steps) - 1, -1, Steps - 1);
                if (step < 0 || ps[i].size <= 0.01f) continue;
                Vector3 pos = new Vector3(ps[i].x + wob, y + kind * 0.001f, ps[i].z);
                Quaternion q;
                Vector3 scale;
                if (kind == Spark)
                {
                    q = Quaternion.LookRotation(new Vector3(ps[i].vx, 0f, ps[i].vz + 0.0001f));
                    scale = new Vector3(ps[i].size * 0.22f, 1f, ps[i].size * 1.4f);
                }
                else
                {
                    q = Quaternion.AngleAxis(kind == Bubble ? 0f : ps[i].rot + ps[i].age * 9f, Vector3.up);
                    scale = new Vector3(ps[i].size, 1f, ps[i].size);
                }
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, q, scale), mats[kind][step], 0);
            }
        }

        static void Ensure()
        {
            if (mats != null) return;
            var m = new Material[4][];
            Texture2D[] tex = { BubbleTex(), CloudTex(new Color32(150, 132, 104, 255), 11), CloudTex(new Color32(126, 14, 18, 255), 29), SparkTex() };
            for (int k = 0; k < 4; k++)
            {
                m[k] = new Material[Steps];
                for (int s = 0; s < Steps; s++)
                {
                    m[k][s] = Deep.MakeMat(tex[k], k == Spark ? ShaderDatabase.MoteGlow : ShaderDatabase.Transparent, 3300 + k);
                    m[k][s].color = new Color(1f, 1f, 1f, (s + 1) / (float)Steps);
                }
            }
            mats = m;
        }

        static Texture2D BubbleTex()
        {
            const int S = 64;
            var px = new Color32[S * S];
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = (x + 0.5f) / S * 2f - 1f, dy = (y + 0.5f) / S * 2f - 1f, d = Mathf.Sqrt(dx * dx + dy * dy);
                    float rim = Mathf.Exp(-(d - 0.8f) * (d - 0.8f) / 0.012f) * 0.9f, body = d < 0.8f ? 0.16f : 0f;
                    float hx = dx + 0.32f, hy = dy - 0.34f, hi = Mathf.Exp(-(hx * hx + hy * hy) / 0.03f) * 0.9f;
                    float a = Mathf.Clamp01(Mathf.Max(rim, body) + hi);
                    px[y * S + x] = new Color32(214, 238, 248, (byte)(a * 255f));
                }
            return Deep.MakeTex(px, S, S);
        }

        static Texture2D CloudTex(Color32 col, int seed)
        {
            const int S = 96;
            var px = new Color32[S * S];
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = (x + 0.5f) / S * 2f - 1f, dy = (y + 0.5f) / S * 2f - 1f, d = Mathf.Sqrt(dx * dx + dy * dy);
                    float nz = LeviathanArt.Fbm(x * 0.055f + seed, y * 0.055f + seed * 3f);
                    float a = Mathf.Clamp01((1f - d * (0.9f + 0.5f * (1f - nz))) * 1.5f) * (0.45f + 0.75f * nz);
                    float sh = 0.75f + 0.45f * nz;
                    px[y * S + x] = new Color32((byte)Mathf.Min(255f, col.r * sh), (byte)Mathf.Min(255f, col.g * sh), (byte)Mathf.Min(255f, col.b * sh), (byte)(Mathf.Clamp01(a) * 255f));
                }
            return Deep.MakeTex(px, S, S);
        }

        static Texture2D SparkTex()
        {
            const int W = 16, H = 64;
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = Mathf.Abs((x + 0.5f) / W * 2f - 1f), v = (y + 0.5f) / H;
                    float a = Mathf.Clamp01(1f - u * u * 1.4f) * Mathf.Clamp01(v * 1.6f) * Mathf.Clamp01((1f - v) * 6f);
                    px[y * W + x] = new Color32(255, (byte)(170 + 70 * v), (byte)(70 + 120 * v), (byte)(a * 255f));
                }
            return Deep.MakeTex(px, W, H);
        }
    }
}
