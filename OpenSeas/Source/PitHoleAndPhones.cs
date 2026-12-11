// TWO TOUCHES ON THE LAYERS (the user, 10 Dec: "The drowned telephone exchange could do with telephones stuck to the
// wall here and there. also, could you make the hole animated"). Drawn only, in view only, still when paused.
//  - THE HOLE, on every layer: the water in its throat turns slowly (two spirals going round against each other), a
//    soft light breathes in it, and bubbles and specks of silt are drawn round and down into it.
//  - TELEPHONES ON THE EXCHANGE'S WALLS: here and there along the walls of the drowned telephone exchange, old wall
//    telephones (a wooden crank set with brass bells, or a black rotary one), placed by the map itself so they are
//    always in the same places. Now and then one in view rings: it shakes on the wall, and the ringing shows round it.
//  - CLOCKS ON THE WALLS: in the drowned clockworks many small ones, each going its own wrong speed and some
//    backwards; in the drowned railway station a few big station clocks, slow, all agreeing with each other.
//  - SCONCES on the drowned grand hotel's walls: brass lamps with glass shades, glowing warm and flickering, now
//    and then one guttering almost out and catching again.
//  - THE BREWERY'S CASKS SEEP: now and then one lets a thin trail of amber bubbles up from its bung.
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitHoleAndPhones : MapComponent
    {
        struct Phone { public Vector3 at; public int kind; public float turn; }
        struct Sink { public float angle, radius, speed, size; }
        struct Clock { public Vector3 at; public float size, speed, start, turn; }

        Thing hole;
        bool looked;
        List<Phone> phones;
        readonly List<Sink> sinking = new List<Sink>();
        float clock, nextRing;
        int ringing = -1;
        float ringUntil;
        List<Clock> clocks;
        List<Vector3> sconces;
        struct Seep { public Vector3 at; public float age, life, size, sway; }
        readonly List<Seep> seeps = new List<Seep>();
        List<Thing> casks;
        float nextCask;

        static Material spiralA, spiralB, glowMat, dotMat, crankMat, rotaryMat, ringMat, faceMat, handMat, sconceMat;
        static MaterialPropertyBlock block;

        public PitHoleAndPhones(Map map) : base(map) { }

        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map || CesspitLayers.DepthOf(map) < 1) return;
            try
            {
                if (block == null) MakeMats();
                float dt = Find.TickManager.Paused ? 0f : Mathf.Min(Time.deltaTime, 0.1f) * Mathf.Min(Find.TickManager.TickRateMultiplier, 4f);
                clock += dt;
                CellRect view = Find.CameraDriver.CurrentViewRect.ExpandedBy(3);
                Hole(view, dt);
                CesspitDive cd = CesspitDive.Get;
                if (cd != null && cd.layer == map && cd.biome == PitExchange.Key) Phones(view, dt);
                if (cd != null && cd.layer == map && (cd.biome == "Clock" || cd.biome == "Station")) Clocks(view, cd.biome == "Station");
                if (cd != null && cd.layer == map && cd.biome == "Hotel") Sconces(view);
                if (cd != null && cd.layer == map && cd.biome == PitBrewery.Key) Casks(view, dt);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the hole and the exchange's telephones: " + e, 81224640); }
        }

        // ---- the hole
        void Hole(CellRect view, float dt)
        {
            if (!looked || hole != null && !hole.Spawned)
            {
                looked = true;
                hole = null;
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(CesspitHole.Def);
                if (d != null) foreach (Thing t in map.listerThings.ThingsOfDef(d)) { hole = t; break; }
            }
            if (hole == null || !view.Contains(hole.Position)) return;
            Vector3 at = hole.TrueCenter();
            float y = AltitudeLayer.FloorEmplacement.AltitudeFor() + 0.02f;
            float breathe = 0.5f + 0.5f * Mathf.Sin(clock * 0.9f);
            Draw(glowMat, new Vector3(at.x, y, at.z), 0f, 3.4f + 0.3f * breathe, new Color(0.45f, 0.85f, 0.9f, 0.10f + 0.12f * breathe));
            Draw(spiralA, new Vector3(at.x, y + 0.001f, at.z), -clock * 38f, 3.2f, new Color(0.6f, 0.92f, 0.95f, 0.45f));
            Draw(spiralB, new Vector3(at.x, y + 0.002f, at.z), clock * 17f + 40f, 2.5f, new Color(0.5f, 0.85f, 0.9f, 0.28f));
            // bubbles and silt drawn round and down into it
            if (dt > 0f && sinking.Count < 26 && Rand.Value < dt * 5f)
                sinking.Add(new Sink { angle = Rand.Range(0f, 6.283f), radius = Rand.Range(2.4f, 3.4f), speed = Rand.Range(0.5f, 0.9f), size = Rand.Range(0.08f, 0.18f) });
            for (int i = sinking.Count - 1; i >= 0; i--)
            {
                Sink s = sinking[i];
                s.radius -= s.speed * dt * (0.6f + 1.4f / Mathf.Max(0.4f, s.radius));
                s.angle += dt * (1.6f / Mathf.Max(0.35f, s.radius));
                if (s.radius < 0.25f) { sinking.RemoveAt(i); continue; }
                sinking[i] = s;
                float a = Mathf.Clamp01((3.4f - s.radius) / 0.6f) * Mathf.Clamp01(s.radius / 0.8f);
                Vector3 p = new Vector3(at.x + Mathf.Cos(s.angle) * s.radius, y + 0.003f, at.z + Mathf.Sin(s.angle) * s.radius);
                Draw(dotMat, p, 0f, s.size * Mathf.Clamp(s.radius / 1.6f, 0.5f, 1f), new Color(0.82f, 0.96f, 1f, 0.7f * a));
            }
        }

        // ---- the telephones
        void Place()
        {
            phones = new List<Phone>();
            System.Random r = new System.Random(map.uniqueID * 7907 + 1213);
            IntVec3[] sides = { IntVec3.East, IntVec3.West, IntVec3.South };
            var taken = new List<IntVec3>();
            foreach (IntVec3 c in map.AllCells)
            {
                Building e = c.GetEdifice(map);
                if (e == null || e is CesspitHole || e.def.passability != Traversability.Impassable || e.def.fillPercent < 0.9f) continue;
                if (r.NextDouble() > 0.035) continue;
                IntVec3 side = sides[r.Next(sides.Length)];
                IntVec3 front = c + side;
                if (!front.InBounds(map) || !front.Standable(map)) continue;
                bool near = false;
                foreach (IntVec3 t in taken) if (t.InHorDistOf(c, 5f)) { near = true; break; }
                if (near) continue;
                taken.Add(c);
                Vector3 at = c.ToVector3Shifted() + side.ToVector3() * 0.52f;
                phones.Add(new Phone { at = at, kind = r.Next(2), turn = (float)(r.NextDouble() * 10.0 - 5.0) });
            }
        }

        void Phones(CellRect view, float dt)
        {
            if (phones == null) Place();
            if (phones.Count == 0) return;
            if (dt > 0f && ringing < 0 && clock >= nextRing)
            {
                // one in view starts to ring
                var seen = new List<int>();
                for (int i = 0; i < phones.Count; i++) if (view.Contains(phones[i].at.ToIntVec3())) seen.Add(i);
                if (seen.Count > 0) { ringing = seen[Rand.Range(0, seen.Count)]; ringUntil = clock + Rand.Range(2.5f, 4.5f); }
                nextRing = clock + Rand.Range(7f, 18f);
            }
            if (ringing >= 0 && clock > ringUntil) ringing = -1;
            float y = AltitudeLayer.BuildingOnTop.AltitudeFor() + 0.01f;
            for (int i = 0; i < phones.Count; i++)
            {
                Phone ph = phones[i];
                if (!view.Contains(ph.at.ToIntVec3())) continue;
                bool ring = i == ringing && (clock * 2f) % 1f < 0.7f;        // rings in bursts, as they do
                float shake = ring ? Mathf.Sin(clock * 70f) * 9f : 0f;
                Vector3 at = new Vector3(ph.at.x, y, ph.at.z);
                Draw(ph.kind == 0 ? crankMat : rotaryMat, at, ph.turn + shake, 0.72f, new Color(0.82f, 0.95f, 0.9f, 0.95f));
                if (ring)
                {
                    float f = (clock * 3f) % 1f;
                    Draw(ringMat, new Vector3(at.x, y + 0.001f, at.z), 0f, 0.8f + f * 0.9f, new Color(1f, 0.92f, 0.6f, 0.55f * (1f - f)));
                }
            }
        }

        // ---- clocks on the walls: in the drowned clockworks, many small ones, each going its own wrong speed and some
        //      backwards; in the drowned railway station, a few big station clocks, all slow and all agreeing
        void Clocks(CellRect view, bool station)
        {
            if (clocks == null)
            {
                clocks = new List<Clock>();
                System.Random r = new System.Random(map.uniqueID * 4111 + 77);
                IntVec3[] sides = { IntVec3.East, IntVec3.West, IntVec3.South };
                var taken = new List<IntVec3>();
                float gap = station ? 12f : 4.5f;
                float start = (float)(r.NextDouble() * 360.0);
                foreach (IntVec3 c in map.AllCells)
                {
                    Building e = c.GetEdifice(map);
                    if (e == null || e is CesspitHole || e.def.passability != Traversability.Impassable || e.def.fillPercent < 0.9f) continue;
                    if (r.NextDouble() > (station ? 0.02 : 0.045)) continue;
                    IntVec3 side = sides[r.Next(sides.Length)];
                    IntVec3 front = c + side;
                    if (!front.InBounds(map) || !front.Standable(map)) continue;
                    bool near = false;
                    foreach (IntVec3 t in taken) if (t.InHorDistOf(c, gap)) { near = true; break; }
                    if (near) continue;
                    taken.Add(c);
                    float speed = station ? 0.6f : (float)(r.NextDouble() * 50.0 + 3.0) * (r.NextDouble() < 0.3 ? -1f : 1f);
                    clocks.Add(new Clock { at = c.ToVector3Shifted() + side.ToVector3() * 0.5f, size = station ? 1.15f : (float)(0.55 + r.NextDouble() * 0.3), speed = speed, start = station ? start : (float)(r.NextDouble() * 360.0), turn = (float)(r.NextDouble() * 8.0 - 4.0) });
                }
            }
            float y = AltitudeLayer.BuildingOnTop.AltitudeFor() + 0.01f;
            foreach (Clock k in clocks)
            {
                if (!view.Contains(k.at.ToIntVec3())) continue;
                Vector3 at = new Vector3(k.at.x, y, k.at.z);
                Draw(faceMat, at, k.turn, k.size, new Color(0.8f, 0.9f, 0.82f, 0.95f));
                float minute = k.start + clock * k.speed;
                float hour = k.start * 0.7f + clock * k.speed / 12f;
                // the minute hand ticks round in little jumps, as a clock's does; the hour hand creeps
                float tick = Mathf.Floor(minute / 6f) * 6f;
                Draw(handMat, new Vector3(at.x, y + 0.001f, at.z), k.turn + hour, k.size * 0.62f, new Color(0.12f, 0.12f, 0.12f, 0.95f));
                Draw(handMat, new Vector3(at.x, y + 0.002f, at.z), k.turn + tick, k.size * 0.86f, new Color(0.12f, 0.12f, 0.12f, 0.95f));
            }
        }

        // a clock face: a cream dial in a dark brass rim, twelve marks, a little green with the sea
        static Texture2D Face(int n)
        {
            Texture2D t = New(n);
            Color[] px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx);
                    Color c = new Color(0f, 0f, 0f, 0f);
                    if (r < 0.98f)
                    {
                        c = r > 0.84f ? new Color(0.42f, 0.33f, 0.16f, 1f) : new Color(0.9f, 0.87f, 0.74f, 1f);
                        if (r > 0.94f || r > 0.84f && r < 0.87f) c = new Color(0.12f, 0.1f, 0.06f, 1f);
                        float seg = a / 6.2832f * 12f, f = seg - Mathf.Floor(seg + 0.5f);
                        if (r > 0.64f && r < 0.8f && Mathf.Abs(f) < 0.07f) c = new Color(0.15f, 0.14f, 0.12f, 1f);
                        if (r < 0.06f) c = new Color(0.15f, 0.14f, 0.12f, 1f);
                        c.a = Mathf.Clamp01((0.98f - r) / 0.03f);
                    }
                    px[y * n + x] = c;
                }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        // a clock hand, from the middle of the picture up toward its top, so it turns about the middle
        static Texture2D Hand(int n)
        {
            Texture2D t = New(n);
            Color[] px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float w = v > -0.12f && v < 0.82f ? 0.07f * (1f - Mathf.Max(0f, v - 0.5f)) : 0f;
                    px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01((w - Mathf.Abs(u)) * n * 0.5f));
                }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        // ---- sconces along the drowned grand hotel's walls: brass lamps with glass shades, still lit somehow, glowing
        //      warm and flickering; now and then one gutters almost out and catches again
        void Sconces(CellRect view)
        {
            if (sconces == null)
            {
                sconces = new List<Vector3>();
                System.Random r = new System.Random(map.uniqueID * 3301 + 59);
                IntVec3[] sides = { IntVec3.East, IntVec3.West, IntVec3.South };
                var taken = new List<IntVec3>();
                foreach (IntVec3 c in map.AllCells)
                {
                    Building e = c.GetEdifice(map);
                    if (e == null || e is CesspitHole || e.def.passability != Traversability.Impassable || e.def.fillPercent < 0.9f) continue;
                    if (r.NextDouble() > 0.05) continue;
                    IntVec3 side = sides[r.Next(sides.Length)];
                    IntVec3 front = c + side;
                    if (!front.InBounds(map) || !front.Standable(map)) continue;
                    bool near = false;
                    foreach (IntVec3 t in taken) if (t.InHorDistOf(c, 6f)) { near = true; break; }
                    if (near) continue;
                    taken.Add(c);
                    sconces.Add(c.ToVector3Shifted() + side.ToVector3() * 0.5f);
                }
            }
            float y = AltitudeLayer.BuildingOnTop.AltitudeFor() + 0.01f;
            for (int i = 0; i < sconces.Count; i++)
            {
                Vector3 s = sconces[i];
                if (!view.Contains(s.ToIntVec3())) continue;
                float flick = 0.8f + 0.2f * Mathf.PerlinNoise(clock * 3.5f, i * 1.7f);
                float gutter = (clock * 0.05f + i * 0.137f) % 1f;          // once in a while: almost out, then back
                if (gutter < 0.04f) flick *= 0.25f + 0.75f * Mathf.Abs(Mathf.Sin(gutter * 300f));
                Draw(glowMat, new Vector3(s.x, y - 0.002f, s.z), 0f, 3.2f * flick, new Color(1f, 0.72f, 0.38f, 0.22f * flick));
                Draw(sconceMat, new Vector3(s.x, y, s.z), 0f, 0.6f, new Color(1f, 1f, 1f, 0.95f));
                Draw(glowMat, new Vector3(s.x, y + 0.001f, s.z + 0.08f), 0f, 0.55f * flick, new Color(1f, 0.85f, 0.55f, 0.8f * flick));
            }
        }

        // a sconce: a brass back plate and arm holding a frosted glass shade up
        static Texture2D Sconce(int n)
        {
            Texture2D t = New(n);
            Color[] px = new Color[n * n];
            Color brass = new Color(0.62f, 0.48f, 0.2f, 1f), dark = new Color(0.2f, 0.15f, 0.07f, 1f), glass = new Color(0.98f, 0.9f, 0.72f, 0.85f);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    Color c = new Color(0f, 0f, 0f, 0f);
                    float plate = Mathf.Abs(u) < 0.16f && v > -0.85f && v < -0.25f ? 1f : 0f;              // the back plate
                    float arm = Mathf.Abs(u) < 0.06f && v >= -0.3f && v < 0.05f ? 1f : 0f;                 // the arm
                    float sx = u / 0.42f, sy = (v - 0.35f) / 0.42f;
                    float shade = sx * sx + sy * sy * (sy < 0f ? 3f : 1f) < 1f ? 1f : 0f;                   // the glass shade, a tulip
                    if (plate > 0f || arm > 0f) c = Mathf.Abs(u) > 0.11f || v < -0.8f ? dark : brass;
                    if (shade > 0f) { c = glass; c.r = Mathf.Lerp(glass.r, 1f, Mathf.Clamp01(-sy)); }
                    if (shade > 0f && sx * sx + sy * sy * (sy < 0f ? 3f : 1f) > 0.8f) c = new Color(0.55f, 0.42f, 0.18f, 1f);
                    px[y * n + x] = c;
                }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        // ---- the brewery's casks seep: now and then one in view lets a thin trail of amber bubbles up from its bung,
        //      drifting a little as they rise and fade
        void Casks(CellRect view, float dt)
        {
            if (casks == null || Find.TickManager.TicksGame % 600 == 0)
            {
                casks = new List<Thing>();
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(PitBrewery.CaskDef);
                if (d != null) casks.AddRange(map.listerThings.ThingsOfDef(d));
            }
            if (dt > 0f && clock >= nextCask && casks.Count > 0)
            {
                nextCask = clock + Rand.Range(0.15f, 0.5f);
                Thing c = casks[Rand.Range(0, casks.Count)];
                if (c.Spawned && view.Contains(c.Position) && seeps.Count < 90)
                {
                    Vector3 bung = c.TrueCenter() + new Vector3(Rand.Range(-0.12f, 0.12f), 0f, 0.2f);
                    int n = Rand.RangeInclusive(3, 7);
                    for (int i = 0; i < n; i++)
                        seeps.Add(new Seep { at = bung, age = -i * 0.22f, life = Rand.Range(2.2f, 3.6f), size = Rand.Range(0.06f, 0.13f), sway = Rand.Range(0f, 6f) });
                }
            }
            float y = AltitudeLayer.MoteOverhead.AltitudeFor();
            for (int i = seeps.Count - 1; i >= 0; i--)
            {
                Seep s = seeps[i];
                s.age += dt;
                if (s.age >= s.life) { seeps.RemoveAt(i); continue; }
                seeps[i] = s;
                if (s.age < 0f) continue;
                float f = s.age / s.life;
                Vector3 p = new Vector3(s.at.x + Mathf.Sin(s.age * 2.4f + s.sway) * 0.12f * f, y, s.at.z + s.age * 0.55f);
                Draw(dotMat, p, 0f, s.size * (1f + f * 0.6f) * 2.2f, new Color(1f, 0.78f, 0.3f, 0.75f * (1f - f) * Mathf.Clamp01(s.age * 4f)));
            }
        }

        static void Draw(Material m, Vector3 at, float angle, float size, Color col)
        {
            block.SetColor(ShaderPropertyIDs.Color, col);
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.AngleAxis(angle, Vector3.up), new Vector3(size, 1f, size)), m, 0, null, 0, block);
        }

        // ---- pictures
        static void MakeMats()
        {
            block = new MaterialPropertyBlock();
            spiralA = Mat(Spiral(128, 3, 3.2f, 0.13f));
            spiralB = Mat(Spiral(128, 2, -2.2f, 0.10f));
            glowMat = Mat(Soft(64, 4f));
            dotMat = Mat(Soft(32, 9f));
            ringMat = Mat(Ring(64));
            faceMat = Mat(Face(128));
            handMat = Mat(Hand(32));
            sconceMat = Mat(Sconce(64));
            crankMat = MaterialPool.MatFrom("OpenSeas/Cesspit/WallPhoneCrank", ShaderDatabase.Transparent);
            rotaryMat = MaterialPool.MatFrom("OpenSeas/Cesspit/WallPhoneRotary", ShaderDatabase.Transparent);
        }

        static Material Mat(Texture2D t)
        {
            Material m = new Material(ShaderDatabase.Transparent);
            m.mainTexture = t;
            return m;
        }

        static Texture2D New(int n)
        {
            Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            return t;
        }

        // spiral arms winding into the middle, fading at the rim and in the very centre
        static Texture2D Spiral(int n, int arms, float wind, float width)
        {
            Texture2D t = New(n);
            Color[] px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx);
                    float ph = a * arms + Mathf.Log(Mathf.Max(0.02f, r)) * wind * arms;
                    float s = Mathf.Abs(Mathf.Sin(ph * 0.5f));
                    float line = Mathf.Clamp01(1f - (1f - s) / width);
                    float fade = Mathf.Clamp01((0.95f - r) / 0.25f) * Mathf.Clamp01((r - 0.06f) / 0.2f);
                    px[y * n + x] = new Color(1f, 1f, 1f, line * fade);
                }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        static Texture2D Soft(int n, float k)
        {
            Texture2D t = New(n);
            Color[] px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Exp(-(dx * dx + dy * dy) * k) - 0.02f));
                }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        // the ringing: two short arcs either side, as in a drawing of a ringing telephone
        static Texture2D Ring(int n)
        {
            Texture2D t = New(n);
            Color[] px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Abs(Mathf.Atan2(dy, Mathf.Abs(dx)));
                    float arc = (Mathf.Clamp01(1f - Mathf.Abs(r - 0.7f) / 0.06f) + Mathf.Clamp01(1f - Mathf.Abs(r - 0.88f) / 0.05f)) * (a < 0.6f ? 1f : 0f);
                    px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(arc));
                }
            t.SetPixels(px);
            t.Apply();
            return t;
        }
    }
}
