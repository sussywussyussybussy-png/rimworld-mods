// THE WATER OVER EVERY LAYER: what makes a layer look like the bottom of the sea, on every layer alike.
//  (the tint and the patterns over the water are each place's own, PitFilters.cs)
//  - slow shafts of light leaning down from far above, swaying, gone past the fifth layer;
//  - bubbles: a fine rise everywhere, steady columns from cracks in the floor, and a puff from every colonist and
//    creature breathing out now and then;
//  - marine snow: pale specks sinking slowly through it all;
//  - on layer 1, the whirlpool above: bubbles spiralling down into the middle;
//  - no rain or snow down here: the weather is kept clear (fog is let be).
// Everything is drawn each frame within the camera's view, painted in code, and moves with the game's speed (still
// when paused). C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class PitWater : MapComponent
    {
        int depth = -1;
        bool layer;

        class Bit { public Vector3 at; public float size, life, max, phase, wob, speed; }
        readonly List<Bit> bubbles = new List<Bit>();
        readonly List<Bit> snow = new List<Bit>();
        readonly List<Bit> pops = new List<Bit>();         // a burst bubble: a ring widening and fading
        readonly List<Vector3> movers = new List<Vector3>();  // where something is swimming through, this frame
        readonly Dictionary<int, Vector3> subWas = new Dictionary<int, Vector3>();   // a sub-hauler's last place, to see it moving (it has no pather)
        readonly List<Bit> vortex = new List<Bit>();          // layer 1: the whirlpool above, bubbles spiralling down into the middle
        readonly List<IntVec3> vents = new List<IntVec3>();
        readonly Dictionary<int, float> nextBreath = new Dictionary<int, float>();
        float clock, scrollA, scrollB;
        float[] shaftX;
        // the place's own colour in its bubbles and specks: a little of its filter's first motif colour (PitFilters)
        Color hue = Color.white, speckHue = new Color(0.85f, 0.95f, 0.9f);
        bool hued;
        void Hue()
        {
            hued = true;
            try
            {
                PitBiome b = PitBiomes.Of(depth);
                PitFilter f = PitFilters.For(b != null ? b.key : "Unbottom");
                Color c = new Color(f.aCol.r, f.aCol.g, f.aCol.b, 1f);
                hue = Color.Lerp(Color.white, c, 0.35f);
                speckHue = Color.Lerp(new Color(0.85f, 0.95f, 0.9f), c, 0.5f);
            }
            catch (Exception) { }
        }

        public PitWater(Map map) : base(map) { }

        bool IsLayer()
        {
            if (depth < 0)
            {
                try { depth = CesspitLayers.DepthOf(map); } catch (Exception) { depth = 0; }
                layer = depth >= 1;
            }
            return layer;
        }

        // ---- no rain or snow under the sea
        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % 250 != 41 || !IsLayer() || map.weatherManager == null) return;
            try
            {
                WeatherDef w = map.weatherManager.curWeather;
                if (w != null && (w.rainRate > 0f || w.snowRate > 0f)) map.weatherManager.TransitionTo(WeatherDefOf.Clear);
            }
            catch (Exception) { }
            if (Find.TickManager.TicksGame % 750 == 41) try { ToVents(); } catch (Exception) { }
            if (Find.TickManager.TicksGame % 900 == 113) try { Graze(); } catch (Exception) { }
        }

        // ---- paint
        static Material bubbleMat, dotMat, causticMat, tintMat, shaftMat;
        static MaterialPropertyBlock block;
        static Mesh netMesh;
        static int netTiles;
        const float NetCell = 9f;

        static Material Mat(Texture2D t)
        {
            var m = new Material(ShaderDatabase.Transparent);
            m.mainTexture = t;
            return m;
        }

        static Texture2D Tex(int n, Color32[] px, bool repeat, string name)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, true);
            t.SetPixels32(px);
            t.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Trilinear;
            t.name = name;
            t.Apply(true, false);
            return t;
        }

        static void Paint()
        {
            if (block != null) return;
            block = new MaterialPropertyBlock();
            // a bubble: a bright rim, a faint inside, a glint at the top left
            int n = 64; var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f, r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = 0f;
                    if (r < 1f)
                    {
                        a = 0.12f + Mathf.Clamp01(1f - Mathf.Abs(r - 0.82f) / 0.16f) * 0.85f;
                        float gx = dx + 0.38f, gy = dy - 0.38f, g = Mathf.Sqrt(gx * gx + gy * gy);
                        a = Mathf.Max(a, Mathf.Clamp01(1f - g / 0.2f));
                        a *= Mathf.Clamp01((1f - r) / 0.06f);
                    }
                    px[y * n + x] = new Color(0.85f, 0.97f, 1f, a);
                }
            bubbleMat = Mat(Tex(n, px, false, "OS_PitBubble"));
            // a soft dot, for marine snow
            n = 32; px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f, r = Mathf.Sqrt(dx * dx + dy * dy);
                    px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(1f - r) * Mathf.Clamp01(1f - r));
                }
            dotMat = Mat(Tex(n, px, false, "OS_PitSnow"));
            // the caustic net: the edges between cells of a wrapping Worley pattern
            n = 128; px = new Color32[n * n];
            var pts = new Vector2[14];
            for (int i = 0; i < pts.Length; i++) pts[i] = new Vector2(Rand.Value, Rand.Value);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    Vector2 q = new Vector2((x + 0.5f) / n, (y + 0.5f) / n);
                    float f1 = 9f, f2 = 9f;
                    for (int i = 0; i < pts.Length; i++)
                    {
                        float dx = Mathf.Abs(q.x - pts[i].x), dy = Mathf.Abs(q.y - pts[i].y);
                        dx = Mathf.Min(dx, 1f - dx); dy = Mathf.Min(dy, 1f - dy);
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        if (d < f1) { f2 = f1; f1 = d; } else if (d < f2) f2 = d;
                    }
                    float line = Mathf.Clamp01(1f - (f2 - f1) / 0.07f);
                    px[y * n + x] = new Color(0.75f, 0.95f, 1f, line * line);
                }
            causticMat = Mat(Tex(n, px, true, "OS_PitCaustics"));
            // plain white, tinted when drawn
            n = 4; px = new Color32[n * n];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 255);
            tintMat = Mat(Tex(n, px, false, "OS_PitTint"));
            // a shaft of light: bright down its middle, soft at its sides and ends
            n = 64; px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n;
                    float a = Mathf.Clamp01(1f - Mathf.Abs(u)) * Mathf.Clamp01(1f - Mathf.Abs(u));
                    a *= Mathf.Clamp01(v / 0.25f) * Mathf.Clamp01((1f - v) / 0.35f);
                    px[y * n + x] = new Color(0.85f, 1f, 0.95f, a);
                }
            shaftMat = Mat(Tex(n, px, false, "OS_PitShaft"));
        }

        // one quad tiled many times by its UVs, for the caustic nets
        static Mesh Net(int tiles)
        {
            if (netMesh != null && netTiles >= tiles) return netMesh;
            netTiles = tiles;
            netMesh = new Mesh();
            netMesh.name = "OS_PitCausticNet";
            netMesh.vertices = new Vector3[] { new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, 1f), new Vector3(1f, 0f, 1f), new Vector3(1f, 0f, 0f) };
            netMesh.uv = new Vector2[] { new Vector2(0f, 0f), new Vector2(0f, tiles), new Vector2(tiles, tiles), new Vector2(tiles, 0f) };
            netMesh.triangles = new int[] { 0, 1, 2, 0, 2, 3 };
            netMesh.RecalculateNormals();
            netMesh.RecalculateBounds();
            return netMesh;
        }

        void Draw(Material m, Vector3 at, float sx, float sz, float angle, Color c)
        {
            block.SetColor(ShaderPropertyIDs.Color, c);
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.AngleAxis(angle, Vector3.up), new Vector3(sx, 1f, sz)), m, 0, null, 0, block);
        }

        // ---- each frame
        // Small fish graze the floor: now and then one idling stops, noses down and nibbles, a little silt clouding up
        // round its head, before it swims on.
        void Graze()
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int start = all.Count == 0 ? 0 : Rand.Range(0, all.Count);
            for (int n = 0, done = 0; n < all.Count && done < 3; n++)
            {
                FishPawn f = all[(start + n) % all.Count] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Faction != null || f.InMentalState || f.jobs == null || !PitCatch.Small(f) || PitCatch.Lassoed(f)) continue;
                if (f.CurJobDef != null && f.CurJobDef != JobDefOf.Wait_Wander && f.CurJobDef != JobDefOf.GotoWander) continue;
                if (Rand.Value < 0.5f) continue;
                Job j = JobMaker.MakeJob(JobDefOf.Wait);
                j.expiryInterval = Rand.Range(90, 180);
                f.jobs.StartJob(j, JobCondition.InterruptOptional, null, false, true);
                Vector3 head = f.DrawPos + new Vector3(Rand.Range(-0.1f, 0.1f), 0f, 0.25f);
                for (int k = 0; k < 2; k++)
                    FleckMaker.ThrowDustPuffThick(head + new Vector3(Rand.Range(-0.2f, 0.2f), 0f, Rand.Range(-0.1f, 0.15f)), map, Rand.Range(0.35f, 0.6f), new Color(0.5f, 0.55f, 0.48f, 0.4f));
                done++;
            }
        }

        // Small fish come to feed in a vent's warm, bubbling water: now and then one idling nearby drifts over to it.
        void ToVents()
        {
            if (vents.Count == 0) return;
            IntVec3 v = vents[Rand.Range(0, vents.Count)];
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0, sent = 0; i < all.Count && sent < 2; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Faction != null || f.InMentalState || f.jobs == null || !PitCatch.Small(f) || PitCatch.Lassoed(f)) continue;
                if (f.CurJobDef != null && f.CurJobDef != JobDefOf.Wait_Wander && f.CurJobDef != JobDefOf.GotoWander && f.CurJobDef != JobDefOf.Wait) continue;
                int d = f.Position.DistanceToSquared(v);
                if (d > 400 || d < 4) continue;
                IntVec3 to;
                if (!CellFinder.TryFindRandomCellNear(v, map, 1, x => x.Standable(map), out to)) continue;
                f.jobs.StartJob(JobMaker.MakeJob(JobDefOf.GotoWander, to), JobCondition.InterruptOptional, null, false, true);
                sent++;
            }
        }

        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map || !IsLayer()) return;
            try { Frame(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the water over the layers: " + e, 81224201); }
        }

        void Frame()
        {
            Paint();
            if (!hued) Hue();
            float dt = Mathf.Min(Time.deltaTime, 0.1f) * Find.TickManager.TickRateMultiplier;
            if (Find.TickManager.Paused) dt = 0f;
            clock += dt;
            CellRect view = Find.CameraDriver.CurrentViewRect.ExpandedBy(2).ClipInsideMap(map);
            float deep = Mathf.Clamp01((depth - 1) / 8f);          // 0 on the first layer, 1 at the ninth and past

            // (the tint and the patterns over the water are each place's own filter, PitFilters.cs: none here, so they
            // do not stack)

            // shafts of light from far above
            if (depth <= 5)
            {
                if (shaftX == null) { shaftX = new float[7]; for (int i = 0; i < shaftX.Length; i++) shaftX[i] = Rand.Range(0f, map.Size.x); }
                float sa = Mathf.Lerp(0.16f, 0.05f, (depth - 1) / 4f);
                for (int i = 0; i < shaftX.Length; i++)
                {
                    float x = (shaftX[i] + clock * 0.4f) % (map.Size.x + 30f) - 15f;
                    float z = map.Size.z * (0.15f + 0.7f * ((i * 0.37f) % 1f));
                    Vector3 at = new Vector3(x, AltitudeLayer.Weather.AltitudeFor() + 0.05f + i * 0.001f, z);
                    if (!view.ExpandedBy(25).Contains(at.ToIntVec3())) continue;
                    float pulse = 0.6f + 0.4f * Mathf.Sin(clock * 0.3f + i * 1.7f);
                    Draw(shaftMat, at, 4f + (i % 3) * 2f, 46f, 18f + 4f * Mathf.Sin(clock * 0.15f + i), new Color(1f, 1f, 1f, sa * pulse));
                }
            }

            // layer 1: under the whirlpool, its bubbles come spiralling down into the middle (at = angle, radius, unused)
            if (depth == 1)
            {
                Vector3 c0 = map.Center.ToVector3Shifted();
                if (view.ExpandedBy(10).Contains(map.Center))
                {
                    if (dt > 0f && vortex.Count < 90 && Rand.Value < dt * 18f)
                        vortex.Add(new Bit { at = new Vector3(Rand.Range(0f, 360f), 0f, 0f), size = Rand.Range(0.1f, 0.26f), life = 0f, max = Rand.Range(2.5f, 4.5f), phase = Rand.Range(5f, 8f) });
                    for (int i = vortex.Count - 1; i >= 0; i--)
                    {
                        Bit b = vortex[i];
                        b.life += dt;
                        if (b.life >= b.max) { vortex.RemoveAt(i); continue; }
                        float f = b.life / b.max, r = b.phase * (1f - f) + 0.3f;
                        b.at.x += dt * (60f + 140f * f);                     // faster as it nears the middle
                        Vector3 p = c0 + Vector3Utility.FromAngleFlat(-b.at.x) * r;
                        p.y = AltitudeLayer.MoteOverhead.AltitudeFor();
                        Draw(bubbleMat, p, b.size * (1f - f * 0.5f), b.size * (1f - f * 0.5f), 0f, new Color(1f, 1f, 1f, Mathf.Clamp01(f / 0.1f) * (1f - f) * 0.8f));
                    }
                }
            }
            if (dt > 0f) Step(dt, view);
            float by = AltitudeLayer.MoteOverhead.AltitudeFor();
            for (int i = 0; i < bubbles.Count; i++)
            {
                Bit b = bubbles[i];
                float f = b.life / b.max, a = Mathf.Clamp01(f / 0.15f) * Mathf.Clamp01((1f - f) / 0.2f) * 0.8f;
                b.at.y = by;
                Draw(bubbleMat, b.at, b.size, b.size, 0f, new Color(hue.r, hue.g, hue.b, a));
            }
            for (int i = pops.Count - 1; i >= 0; i--)
            {
                Bit q = pops[i];
                q.life += dt;
                if (q.life >= q.max) { pops.RemoveAt(i); continue; }
                float f = q.life / q.max;
                q.at.y = by;
                Draw(bubbleMat, q.at, q.size * (1f + f * 1.4f), q.size * (1f + f * 1.4f), 0f, new Color(hue.r, hue.g, hue.b, (1f - f) * 0.6f));
            }
            float sy = AltitudeLayer.Weather.AltitudeFor() + 0.02f;
            for (int i = 0; i < snow.Count; i++)
            {
                Bit s = snow[i];
                s.at.y = sy;
                Draw(dotMat, s.at, s.size, s.size, 0f, new Color(speckHue.r, speckHue.g, speckHue.b, s.wob));
            }
        }

        void Bubble(Vector3 at, float size, float life)
        {
            if (bubbles.Count >= 260) return;
            bubbles.Add(new Bit { at = at, size = size, life = 0f, max = life, phase = Rand.Range(0f, 6.28f), wob = Rand.Range(0.2f, 0.6f), speed = Rand.Range(0.9f, 1.6f) / Mathf.Max(0.35f, size * 2.2f) * 0.5f + 0.6f });
        }

        void Step(float dt, CellRect view)
        {
            // where the columns rise from: cracks in the floor, picked once
            if (vents.Count == 0)
                for (int i = 0; i < 40 && vents.Count < 14; i++)
                {
                    IntVec3 c = CellFinder.RandomCell(map);
                    if (c.Standable(map)) vents.Add(c);
                }
            // the fine rise everywhere in view
            float fine = view.Area / 400f * dt;
            while (fine > 0f) { if (Rand.Value < fine) Bubble(new Vector3(Rand.Range(view.minX, view.maxX + 1f), 0f, Rand.Range(view.minZ, view.maxZ + 1f)), Rand.Range(0.08f, 0.2f), Rand.Range(1.5f, 3.5f)); fine -= 1f; }
            // the columns
            for (int i = 0; i < vents.Count; i++)
                if (view.Contains(vents[i]) && Rand.Value < dt * 5f)
                    Bubble(vents[i].ToVector3Shifted() + new Vector3(Rand.Range(-0.2f, 0.2f), 0f, 0f), Rand.Range(0.1f, 0.32f), Rand.Range(2.5f, 4.5f));
            // breath
            movers.Clear();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p.Dead || !view.Contains(p.Position)) continue;
                if (PitSub.Is(p))         // the sub-hauler: a stream of bubbles off its propeller while it goes, a hum of them while it idles
                {
                    Vector3 was, now = p.DrawPos;
                    bool going = subWas.TryGetValue(p.thingIDNumber, out was) && (now - was).sqrMagnitude > 0.0001f;
                    subWas[p.thingIDNumber] = now;
                    Vector3 back = going ? (was - now).normalized : -p.Rotation.FacingCell.ToVector3();
                    if (going && movers.Count < 40) movers.Add(now);
                    if (Rand.Value < dt * (going ? 14f : 2f))
                        Bubble(now + back * Rand.Range(1.3f, 1.8f) + new Vector3(Rand.Range(-0.25f, 0.25f), 0f, Rand.Range(-0.25f, 0.25f)), Rand.Range(0.07f, 0.16f), Rand.Range(0.9f, 1.8f));
                    continue;
                }
                if (p.pather != null && p.pather.Moving && movers.Count < 40)
                {
                    movers.Add(p.DrawPos);
                    if (Rand.Value < dt * 2.5f) Bubble(p.DrawPos + new Vector3(Rand.Range(-0.2f, 0.2f), 0f, Rand.Range(-0.1f, 0.2f)), Rand.Range(0.06f, 0.12f), Rand.Range(0.8f, 1.6f));     // a swimmer's wake
                    if (p.RaceProps != null && p.RaceProps.Humanlike && Rand.Value < dt * 0.9f)      // a diver's feet kick up the silt
                        try { FleckMaker.ThrowDustPuffThick(p.DrawPos + new Vector3(Rand.Range(-0.15f, 0.15f), 0f, -0.35f), map, Rand.Range(0.45f, 0.8f), new Color(0.5f, 0.55f, 0.48f, 0.45f)); } catch (Exception) { }
                }
                float due;
                if (!nextBreath.TryGetValue(p.thingIDNumber, out due)) { nextBreath[p.thingIDNumber] = clock + Rand.Range(0.5f, 4f); continue; }
                if (clock < due) continue;
                float body = Mathf.Clamp(p.BodySize, 0.15f, 8f), rs = Mathf.Sqrt(body);           // breath by size: big things breathe slow, deep gusts; small fish quick little puffs
                nextBreath[p.thingIDNumber] = clock + Rand.Range(2.5f, 5.5f) * Mathf.Clamp(0.6f + 0.35f * body, 0.5f, 3f) * (p.Downed ? 1.8f : 1f);
                Vector3 head = p.DrawPos + new Vector3(Rand.Range(-0.1f, 0.1f), 0f, 0.35f * Mathf.Clamp(rs, 0.6f, 2.2f));
                int k = Mathf.Clamp(Mathf.RoundToInt(Rand.Range(3, 7) * Mathf.Clamp(rs, 0.5f, 2.4f)), 2, 16);
                float bs = Mathf.Clamp(rs, 0.45f, 2.2f);
                for (int q = 0; q < k; q++) Bubble(head + new Vector3(Rand.Range(-0.12f, 0.12f) * bs, 0f, q * 0.12f * bs), Rand.Range(0.07f, 0.17f) * bs, Rand.Range(1.2f, 2.4f) * Mathf.Clamp(rs, 0.8f, 1.6f));
            }
            if (nextBreath.Count > 600) nextBreath.Clear();
            // rise, wobble, burst
            for (int i = bubbles.Count - 1; i >= 0; i--)
            {
                Bit b = bubbles[i];
                b.life += dt;
                if (b.life >= b.max) { if (pops.Count < 60 && b.size > 0.12f) pops.Add(new Bit { at = b.at, size = b.size, life = 0f, max = 0.3f }); bubbles.RemoveAt(i); continue; }
                b.at.z += b.speed * dt;
                b.at.x += Mathf.Sin(clock * 4f + b.phase) * b.wob * dt;
                b.size *= 1f + 0.06f * dt;
            }
            // marine snow: kept at about one speck to every fifteen cells of the view, sinking and drifting
            int want = Mathf.Min(220, view.Area / 15);
            while (snow.Count < want)
                snow.Add(new Bit { at = new Vector3(Rand.Range(view.minX, view.maxX + 1f), 0f, Rand.Range(view.minZ, view.maxZ + 1f)), size = Rand.Range(0.06f, 0.16f), phase = Rand.Range(0f, 6.28f), wob = Rand.Range(0.18f, 0.42f), speed = Rand.Range(0.12f, 0.3f) });
            if (snow.Count > want + 30) snow.RemoveRange(want, snow.Count - want);
            for (int i = 0; i < snow.Count; i++)
            {
                Bit s = snow[i];
                s.at.z -= s.speed * dt;
                s.at.x += Mathf.Sin(clock * 0.7f + s.phase) * 0.15f * dt;
                // the specks part round anything swimming through them, and swirl a little behind it
                for (int m = 0; m < movers.Count; m++)
                {
                    float dx = s.at.x - movers[m].x, dz = s.at.z - movers[m].z, d2 = dx * dx + dz * dz;
                    if (d2 > 1.6f || d2 < 0.0001f) continue;
                    float d = Mathf.Sqrt(d2), push = (1.3f - d) * 1.8f * dt;
                    s.at.x += dx / d * push - dz / d * push * 0.5f;
                    s.at.z += dz / d * push + dx / d * push * 0.5f;
                }
                if (s.at.z < view.minZ || s.at.x < view.minX - 1 || s.at.x > view.maxX + 1 || s.at.z > view.maxZ + 2)
                    s.at = new Vector3(Rand.Range(view.minX, view.maxX + 1f), 0f, s.at.z < view.minZ ? view.maxZ + 1f : Rand.Range(view.minZ, view.maxZ + 1f));
            }
        }
    }
}
