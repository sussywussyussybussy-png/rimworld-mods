// Tsunamis. Not a line sweeping the whole map: a single monstrous wall of water about a third of the sea wide,
// coming from any direction, sometimes two from different directions. Before it strikes:
//  - a warning letter, the sea draws back and calms, and the lane it will come down is marked on the water: dark,
//    with lines rolling in from where it will come;
// when it comes:
//  - a deep black trough sucked out ahead of it, a towering breaking lip, a churning band of whitewater and a raised
//    back of water behind; spray torn off the crest, the camera shaking and a roar that grows as it nears;
//  - it smashes everything it reaches: people and animals are battered (several heavy blows), stunned and swept
//    along for tens of tiles - over the water and up the shore - until they're slammed into something; boats are
//    wrecked and carried; loose items are swept away; buildings in its path are pounded; plants are torn out;
//  - it does not stop at the shore: it comes out of the water and tears on across the land in its lane to the far
//    edge of the map, a little weaker the farther it is from the sea (never below LandForce of its strength; under a
//    roof, less again). Its lane is marked over the land as well as the water.
// Step out of its lane and it passes you by. Inland is no refuge, but indoors is: people and loose items inside a
// closed, roofed room are not battered or carried off (Indoors) while its walls stand; the building itself still
// takes the pounding.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public class PendingTsunami : IExposable
    {
        public int start;
        public float angle, lateral, width, height;
        public void ExposeData()
        {
            Scribe_Values.Look(ref start, "start");
            Scribe_Values.Look(ref angle, "angle");
            Scribe_Values.Look(ref lateral, "lateral");
            Scribe_Values.Look(ref width, "width");
            Scribe_Values.Look(ref height, "height", 1f);
        }
    }

    public static class Tsunami
    {
        public const float Scale = 2.5f;        // how much bigger than the first version
        public const float Face = 18f * Scale;  // the trough sucked out ahead of the wave
        public const float Body = 46f * Scale;  // crest to the back of the raised water
        public const float Speed = 0.2f;        // cells per tick
        public const float LandForce = 0.7f;    // its strength 40+ tiles from the sea (full at the water's edge)
        public const float RoofForce = 0.6f;    // and under a roof
        public const float Force = 60f;
        public const float HullDamage = 5f;     // boats and rafts: five times the first version
        public const float BuildingDamage = 2.5f;
        public const float PawnDamage = 2f;

        static readonly Dictionary<int, byte[]> inland = new Dictionary<int, byte[]>();

        // ------------------------------------------------------------------ warning
        public static void Warn(Events ev, bool soon = false)
        {
            Map map = ev.map;
            float size = Bands.SeaSize(map);
            int count = Rand.Chance(0.25f) ? 2 : 1;
            int start = Find.TickManager.TicksGame + (soon ? 600 : Rand.RangeInclusive(3500, 6000));
            var names = new List<string>();
            float first = Rand.Range(0f, Mathf.PI * 2f);
            for (int i = 0; i < count; i++)
            {
                var p = new PendingTsunami
                {
                    angle = i == 0 ? first : Mathf.Repeat(first + Rand.Range(1.2f, 5.1f), Mathf.PI * 2f),
                    lateral = Lateral(size),
                    width = Width(size),
                    height = Rand.Range(0.85f, 1.25f),
                    start = start + i * Rand.RangeInclusive(500, 1100),
                };
                ev.pendingTsunamis.Add(p);
                names.Add(From(p.angle));
            }
            PendingTsunami a = ev.pendingTsunamis[ev.pendingTsunamis.Count - count];
            string text = count == 1
                ? "The sea is drawing back. A tsunami is coming in from the " + names[0] + (soon ? " - any moment now" : ", in about two hours") + "."
                : "The sea is drawing back. Two tsunamis are coming, one from the " + names[0] + " and one from the " + names[1] + (soon ? " - any moment now" : ", in about two hours") + ".";
            text += "\n\nA wall of water about " + Mathf.RoundToInt(a.width) + " tiles wide will tear across the sea, out over any land in its path and on to the far edge of the map, battering and sweeping away everything it reaches. "
                  + "The dark lane shows where it will come. Get everyone out of it - far to the side. Inland is no refuge.";
            Find.LetterStack.ReceiveLetter(count == 1 ? "Tsunami warning" : "Tsunami warning (two waves)", text, LetterDefOf.ThreatBig,
                new LookTargets(LaneCell(map, a), map));
        }

        // Two and a half times the old width - most of the sea - but never all of it: it is pushed well off-centre, so
        // one side of the sea is always left clear to run to.
        public static float Width(float size) { return size * Mathf.Min(0.82f, Rand.Range(0.3f, 0.42f) * Scale); }
        public static float Lateral(float size) { return size * Rand.Range(0.18f, 0.3f) * (Rand.Bool ? 1f : -1f); }

        static IntVec3 LaneCell(Map map, PendingTsunami p)
        {
            Vector2 d = new Vector2(Mathf.Cos(p.angle), Mathf.Sin(p.angle));
            Vector2 c = Bands.SeaCenter(map) + new Vector2(-d.y, d.x) * p.lateral;
            CellRect r = Bands.SeaRect(map);
            return new IntVec3(Mathf.Clamp((int)c.x, r.minX, r.maxX), 0, Mathf.Clamp((int)c.y, r.minZ, r.maxZ));
        }

        // Where it comes from (map north is up).
        static string From(float angle)
        {
            float deg = Mathf.Repeat((angle + Mathf.PI) * Mathf.Rad2Deg, 360f);
            string[] n = { "east", "northeast", "north", "northwest", "west", "southwest", "south", "southeast" };
            return n[Mathf.RoundToInt(deg / 45f) % 8];
        }

        public static void TickPending(Events ev, int tick)
        {
            for (int i = ev.pendingTsunamis.Count - 1; i >= 0; i--)
            {
                PendingTsunami p = ev.pendingTsunamis[i];
                if (tick < p.start) continue;
                ev.pendingTsunamis.RemoveAt(i);
                Spawn(ev, p.angle, p.lateral, p.width, p.height);
            }
        }

        public static Swell Spawn(Events ev, float angle, float lateral, float width, float height)
        {
            Map map = ev.map;
            float half = Bands.SeaHalfDiagonal(map);
            var s = new Swell { dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)), id = ev.nextSwellId++, tier = 4, tsunami = true, height = height };
            s.widthStart = s.widthEnd = width;
            s.lengthStart = s.lengthEnd = Body;
            s.lateral = lateral;
            s.startPos = -half - 2f;
            s.endPos = half + 18f;
            s.pos = s.startPos;
            s.speed = Speed;
            ev.swells.Add(s);
            inland.Remove(map.uniqueID);                      // shores may have changed since last time
            if (Find.CurrentMap == map)
            {
                Messages.Message("The tsunami is here!", new LookTargets(Bands.SeaCenterCell(map), map), MessageTypeDefOf.ThreatBig, true);
                Roar(map, 1f);
            }
            return s;
        }

        // ------------------------------------------------------------------ the land it can reach
        // Cells from the nearest sea water, over everything (chamfer 3-4, capped at 40).
        static byte[] Inland(Map map)
        {
            byte[] f;
            if (inland.TryGetValue(map.uniqueID, out f)) return f;
            int sx = map.Size.x, sz = map.Size.z, n = sx * sz;
            var w = new int[n];
            const int Far = 40 * 3 + 3;
            for (int i = 0; i < n; i++) w[i] = Sea.IsSeaWater(map.cellIndices.IndexToCell(i), map) ? 0 : Far;
            for (int z = 0; z < sz; z++)
                for (int x = 0; x < sx; x++)
                {
                    int i = z * sx + x, v = w[i];
                    if (v == 0) continue;
                    if (x > 0) v = Math.Min(v, w[i - 1] + 3);
                    if (z > 0) { v = Math.Min(v, w[i - sx] + 3); if (x > 0) v = Math.Min(v, w[i - sx - 1] + 4); if (x < sx - 1) v = Math.Min(v, w[i - sx + 1] + 4); }
                    w[i] = v;
                }
            for (int z = sz - 1; z >= 0; z--)
                for (int x = sx - 1; x >= 0; x--)
                {
                    int i = z * sx + x, v = w[i];
                    if (v == 0) continue;
                    if (x < sx - 1) v = Math.Min(v, w[i + 1] + 3);
                    if (z < sz - 1) { v = Math.Min(v, w[i + sx] + 3); if (x < sx - 1) v = Math.Min(v, w[i + sx + 1] + 4); if (x > 0) v = Math.Min(v, w[i + sx - 1] + 4); }
                    w[i] = v;
                }
            f = new byte[n];
            for (int i = 0; i < n; i++) f[i] = (byte)Math.Min(40, (w[i] + 1) / 3);
            inland[map.uniqueID] = f;
            return f;
        }

        public static void Forget(Map map) { if (map != null) inland.Remove(map.uniqueID); }

        // 1 on the water; over land, easing down to LandForce 40 tiles from the sea and no lower; under a roof, less.
        public static float Energy(Map map, IntVec3 c)
        {
            if (!c.InBounds(map)) return 0f;
            int d = Inland(map)[map.cellIndices.CellToIndex(c)];
            if (d == 0) return 1f;
            float e = Mathf.Lerp(1f, LandForce, d / 40f);
            RoofDef roof = c.GetRoof(map);
            if (roof != null) e *= roof.isThickRoof ? 0.25f : RoofForce;          // under rock it barely gets in
            return e;
        }

        public static bool CanRide(Map map, IntVec3 c)
        {
            return c.InBounds(map) && Bands.InSea(map, c) && Energy(map, c) > 0.12f;
        }

        // ------------------------------------------------------------------ while it runs
        static readonly HashSet<int> cellSeen = new HashSet<int>();
        static readonly List<Thing> hitThings = new List<Thing>();
        static readonly List<float> hitEnergy = new List<float>();

        public static void Tick(Events ev, Swell s, Vector2 center, int tick)
        {
            Map map = ev.map;
            if (tick % 2 == 0) Hits(ev, s, center);
            if (Find.CurrentMap != map || Find.CameraDriver == null) return;
            float dist = CameraDistance(map, s, center);
            if (tick % 20 == 0)
            {
                float mag = Mathf.Clamp01(1f - dist / 70f) * 5f * s.height;
                if (mag > 0.25f && Find.CameraDriver.shaker != null) Find.CameraDriver.shaker.DoShake(mag);
            }
            if (tick % 280 == 0) Roar(map, Mathf.Clamp01(1f - dist / 120f));
            // Spray torn off the crest.
            CellRect view = Find.CameraDriver.CurrentViewRect;
            for (int k = 0; k < 3; k++)
            {
                float p = Rand.Range(-0.48f, 0.48f) * s.Width;
                if (s.Taper(p) < 0.25f) continue;
                Vector2 w = center + s.dir * (s.pos + Rand.Range(-1f, 2f)) + s.Perp * (s.lateral + p);
                IntVec3 c = new IntVec3(Mathf.FloorToInt(w.x), 0, Mathf.FloorToInt(w.y));
                if (!c.InBounds(map) || !view.Contains(c) || !Bands.InSea(map, c) || Energy(map, c) <= 0.1f) continue;
                FleckMaker.WaterSplash(new Vector3(w.x, 0f, w.y), map, Rand.Range(2.5f, 5f), Rand.Range(4f, 9f));
            }
        }

        static float CameraDistance(Map map, Swell s, Vector2 center)
        {
            IntVec3 cam = Find.CameraDriver.MapPosition;
            Vector2 rel = new Vector2(cam.x + 0.5f - center.x, cam.z + 0.5f - center.y);
            float d, p;
            s.Local(rel, out d, out p);
            float across = Mathf.Max(0f, Mathf.Abs(p) - s.Width * 0.5f);
            float along = d < -Face ? -Face - d : d > Body ? d - Body : 0f;
            return Mathf.Sqrt(across * across + along * along);
        }

        static void Roar(Map map, float volume)
        {
            if (volume < 0.08f) return;
            SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Tsunami_Roar");
            if (sd == null) return;
            SoundInfo info = SoundInfo.OnCamera(MaintenanceType.None);
            info.volumeFactor = volume;
            sd.PlayOneShot(info);
        }

        static void Hits(Events ev, Swell s, Vector2 center)
        {
            Map map = ev.map;
            cellSeen.Clear(); hitThings.Clear(); hitEnergy.Clear();
            float W = s.Width;
            for (float p = -W * 0.5f; p <= W * 0.5f; p += 0.7f)
            {
                float tp = s.Taper(p);
                if (tp < 0.05f) continue;
                for (float d = -1f; d <= 1.7f; d += 0.7f)
                {
                    Vector2 w = center + s.dir * (s.pos - d) + s.Perp * (s.lateral + p);
                    IntVec3 c = new IntVec3(Mathf.FloorToInt(w.x), 0, Mathf.FloorToInt(w.y));
                    if (!c.InBounds(map) || !Bands.InSea(map, c)) continue;
                    if (!cellSeen.Add(map.cellIndices.CellToIndex(c))) continue;
                    float e = Energy(map, c) * Mathf.Lerp(0.55f, 1f, tp);
                    if (e <= 0.05f) continue;
                    List<Thing> list = map.thingGrid.ThingsListAtFast(c);
                    for (int i = 0; i < list.Count; i++)
                    {
                        Thing t = list[i];
                        if (s.hit.Contains(t.thingIDNumber)) continue;
                        s.hit.Add(t.thingIDNumber);
                        hitThings.Add(t); hitEnergy.Add(e);
                    }
                }
            }
            for (int i = 0; i < hitThings.Count; i++)
            {
                try { Hit(ev, s, hitThings[i], hitEnergy[i]); }
                catch (Exception x) { Log.ErrorOnce("[Open Seas] tsunami hit " + hitThings[i] + ": " + x.Message, hitThings[i].thingIDNumber ^ 0x75a); }
            }
        }

        // Inside a closed room with a roof over it: not out in the open, not in a room open to the weather.
        static bool Indoors(Thing t)
        {
            Map map = t.Map;
            if (map == null || !t.Position.Roofed(map)) return false;
            Room r = t.GetRoom();
            return r != null && !r.PsychologicallyOutdoors && !r.UsesOutdoorTemperature;
        }

        static void Hit(Events ev, Swell s, Thing t, float e)
        {
            if (t == null || !t.Spawned) return;
            float F = Force * s.height * e;
            Pawn p = t as Pawn;
            if (p != null)
            {
                if (p.Dead || Favor.Untouched(p) || LeviathanSea.IsPart(p) || Mover.IsFish(p)) return;
                if (!Mover.IsVehicle(p) && Indoors(p)) return;          // safe behind walls and under a roof
                if (Mover.IsVehicle(p))
                {
                    p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Round(F * Rand.Range(1.2f, 2.4f) * HullDamage), 0f, -1f, null));
                    if (p.Spawned) SwellSystem.Catch(ev, s, p, F, Mathf.Clamp(Mathf.RoundToInt(F * 0.8f), 18, 55));
                    return;
                }
                // Several crushing blows: tumbled, slammed, dragged over whatever is under the water.
                int blows = Rand.RangeInclusive(3, 5);
                float total = F * Rand.Range(0.55f, 0.85f) * PawnDamage;
                for (int i = 0; i < blows && !p.Dead && p.Spawned; i++)
                    p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Max(1f, Mathf.Round(total / blows * Rand.Range(0.8f, 1.2f))), 0f, -1f, null));
                if (p.Dead || !p.Spawned) return;
                if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(Mathf.RoundToInt(240 * Mathf.Max(0.5f, e)), null, false, true, false);
                SwellSystem.Catch(ev, s, p, F, Mathf.Clamp(Mathf.RoundToInt(F * 1.2f / Mathf.Sqrt(Mathf.Max(0.4f, p.BodySize))), 25, 80));
                if (p.Faction == Faction.OfPlayer)
                    Messages.Message(p.LabelShort + " is swept away by the tsunami!", p, MessageTypeDefOf.NegativeEvent, false);
                return;
            }
            if (t is Plant)
            {
                if (e > 0.3f && Rand.Chance(e * 0.7f)) t.TakeDamage(new DamageInfo(DamageDefOf.Blunt, 400f, 0f, -1f, null));
                return;
            }
            if (t.def.category == ThingCategory.Item)
            {
                if (Indoors(t)) return;                                  // stored safe behind walls and under a roof
                float mass = Mathf.Max(0.5f, t.GetStatValue(StatDefOf.Mass, true, -1) * t.stackCount);
                int cells = Mathf.Clamp(Mathf.RoundToInt(F * 1.3f / Mathf.Max(1f, Mathf.Sqrt(mass / 15f))), 12, 90);
                SwellSystem.Catch(ev, s, t, F, cells);
                return;
            }
            if (t.def.category == ThingCategory.Building && t.def.useHitPoints)
            {
                if (t.def.building != null && t.def.building.isNaturalRock) return;
                if (t is LeviathanCarcass || t is CareyRemains) return;        // a dead leviathan is not moved or broken by the sea
                float dmg = Rand.Range(60f, 160f) * BuildingDamage * e * s.height * (t.def.Fillage == FillCategory.Full ? 0.45f : 1f);
                if (dmg >= 1f) t.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Round(dmg), 0f, -1f, null));
            }
        }

        // The end of the ride: the wave hurls what it carried out to one side - the side it was already on (either,
        // from the middle). People and animals are thrown through the air and land hard; boats are heaved sideways
        // and battered again; loose things are flung.
        public static void Fling(Events ev, Swell s, Thing t, float force, Vector2 center)
        {
            if (t == null || !t.Spawned) return;
            Map map = ev.map;
            Vector2 rel = new Vector2(t.Position.x + 0.5f - center.x, t.Position.z + 0.5f - center.y);
            float d, p;
            s.Local(rel, out d, out p);
            float side = Mathf.Abs(p) < s.Width * 0.12f ? (Rand.Bool ? 1f : -1f) : Mathf.Sign(p);
            // Out to the side and a little onward with the wave.
            IntVec3 step = Mover.StepFor(s.Perp * side + s.dir * 0.35f);
            if (step == IntVec3.Zero) step = Mover.StepFor(s.Perp * side);
            if (t.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(t.DrawPos, map, 4f, 6f);
            Pawn pawn = t as Pawn;
            if (pawn != null && Mover.IsVehicle(pawn))
            {
                Mover.TryShove(pawn, step, Rand.RangeInclusive(5, 9), true);
                if (pawn.Spawned) pawn.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Round(force * Rand.Range(0.6f, 1.2f) * HullDamage), 0f, -1f, null));
                return;
            }
            int dist = pawn != null ? Rand.RangeInclusive(9, 16) : Rand.RangeInclusive(6, 15);
            if (pawn != null && !pawn.Dead)
            {
                // Where it will come down: as far along the throw as there is anywhere to land.
                IntVec3 land = t.Position;
                for (int i = 1; i <= dist; i++)
                {
                    IntVec3 c = t.Position + step * i;
                    if (!c.InBounds(map) || !Bands.InSea(map, c)) break;
                    if (c.Impassable(map) && !Sea.IsSeaWater(c, map)) break;
                    if (map.pathing.For(pawn).pathGrid.Walkable(c)) land = c;
                }
                // The landing (dealt before it leaves the water, so it is never applied to a pawn in mid-air).
                pawn.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Round(Rand.Range(8f, 18f) * Mathf.Clamp(force / 50f, 0.5f, 1.4f)), 0f, -1f, null));
                if (pawn.Dead || !pawn.Spawned) return;
                if (pawn.stances != null && pawn.stances.stunner != null) pawn.stances.stunner.StunFor(150, null, false, true, false);
                bool thrown = false;
                if (land != t.Position)
                {
                    try
                    {
                        PawnFlyer flyer = PawnFlyer.MakeFlyer(ThingDefOf.PawnFlyer, pawn, land, null, null, false, null, null, LocalTargetInfo.Invalid);
                        if (flyer != null) { GenSpawn.Spawn(flyer, land, map); thrown = true; }
                    }
                    catch (Exception) { thrown = false; }
                    if (!thrown && pawn.Spawned) thrown = Mover.TryShove(pawn, step, dist, true);
                }
                return;
            }
            Mover.TryShove(t, step, dist, true);
        }

        // ------------------------------------------------------------------ drawing
        static Material bodyMat, churnMat, laneMat;
        static Mesh bodyMesh, churnMesh;
        static readonly List<Mesh> laneMeshes = new List<Mesh>();
        static float churnScroll;
        static int lastFrame = -1;

        delegate float VertexFn(Vector2 world, out Vector2 uv);

        static void Ensure()
        {
            if (bodyMat != null) return;
            bodyMat = Mat(BodyTex(), 2515, false);
            churnMat = Mat(ChurnTex(), 2516, true);
            laneMat = Mat(LaneTex(), 2514, true);
            bodyMesh = new Mesh(); churnMesh = new Mesh();
        }

        static Material Mat(Texture2D t, int queue, bool repeat)
        {
            t.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            var m = new Material(ShaderDatabase.TransparentPostLight);
            m.mainTexture = t;
            m.renderQueue = queue;
            return m;
        }

        public static bool Any(Events ev)
        {
            if (ev.pendingTsunamis.Count > 0) return true;
            for (int i = 0; i < ev.swells.Count; i++) if (ev.swells[i].tsunami) return true;
            return false;
        }

        public static void Draw(Events ev)
        {
            Map map = ev.map;
            if (!Any(ev)) return;
            Ensure();
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (lastFrame != Time.frameCount)
            {
                lastFrame = Time.frameCount;
                float gs = Find.TickManager.Paused ? 0f : Find.TickManager.TickRateMultiplier;
                churnScroll = Mathf.Repeat(churnScroll + dt * gs * 0.35f, 100f);
            }
            // Not glowing at night.
            float glow = Mathf.Lerp(0.35f, 1f, map.skyManager.CurSkyGlow);
            Color tint = new Color(glow, glow, glow, 1f);
            bodyMat.color = tint; churnMat.color = tint; laneMat.color = new Color(glow, glow, glow, 1f);
            Vector2 center = Bands.SeaCenter(map);
            float y = AltitudeLayer.TerrainScatter.AltitudeFor() + 0.03f;
            int li = 0;
            foreach (PendingTsunami p in ev.pendingTsunamis) DrawLane(map, p, center, y, li++);
            foreach (Swell s in ev.swells) if (s.tsunami) DrawWave(map, s, center, y);
        }

        static void DrawWave(Map map, Swell s, Vector2 center, float y)
        {
            float W = s.Width, total = Face + Body;
            Vector2 crest = center + s.dir * s.pos + s.Perp * s.lateral;
            Vector2 a = crest + s.dir * Face, b = crest - s.dir * Body, side = s.Perp * (W * 0.5f);
            if (!Build(bodyMesh, map, new[] { a + side, a - side, b + side, b - side }, y, 3f, (Vector2 w, out Vector2 uv) =>
            {
                float d, p;
                s.Local(w - center, out d, out p);
                uv = new Vector2(p / W + 0.5f, (d + Face) / total);
                if (d < -Face || d > Body || Mathf.Abs(p) > W * 0.5f) return 0f;
                return s.Taper(p) * Visible(map, w);
            })) return;
            Graphics.DrawMesh(bodyMesh, Matrix4x4.identity, bodyMat, 0);
            // The churning whitewater, rolling sideways along the crest.
            Vector2 c0 = crest + s.dir * (2f * Scale), c1 = crest - s.dir * (24f * Scale);
            if (Build(churnMesh, map, new[] { c0 + side, c0 - side, c1 + side, c1 - side }, y + 0.001f, 2.5f, (Vector2 w, out Vector2 uv) =>
            {
                float d, p;
                s.Local(w - center, out d, out p);
                uv = new Vector2(p / 26f + churnScroll, (d + 2f * Scale) / (26f * Scale) + 0.03f * Mathf.Sin(churnScroll * 9f));
                if (d < -2f * Scale || d > 24f * Scale || Mathf.Abs(p) > W * 0.5f) return 0f;
                return s.Taper(p) * Visible(map, w);
            }))
                Graphics.DrawMesh(churnMesh, Matrix4x4.identity, churnMat, 0);
        }

        // Its lane, marked while it's coming - on the water and over the land it will cross: dark, with lines rolling
        // in from where it will come.
        static void DrawLane(Map map, PendingTsunami t, Vector2 center, float y, int index)
        {
            while (laneMeshes.Count <= index) laneMeshes.Add(new Mesh());
            Vector2 dir = new Vector2(Mathf.Cos(t.angle), Mathf.Sin(t.angle)), perp = new Vector2(-dir.y, dir.x);
            float half = Bands.SeaHalfDiagonal(map), W = t.width;
            Vector2 mid = center + perp * t.lateral;
            Vector2 a = mid + dir * half, b = mid - dir * half, side = perp * (W * 0.5f);
            float soon = Mathf.Clamp01(1f - (t.start - Find.TickManager.TicksGame) / 5000f);
            float pulse = (0.6f + 0.4f * Mathf.Sin(Time.realtimeSinceStartup * 2.2f)) * Mathf.Lerp(0.45f, 1f, soon);
            float roll = Time.realtimeSinceStartup * 0.4f;
            Mesh m = laneMeshes[index];
            if (Build(m, map, new[] { a + side, a - side, b + side, b - side }, y - 0.001f, 4f, (Vector2 w, out Vector2 uv) =>
            {
                Vector2 rel = w - center;
                float along = Vector2.Dot(rel, dir), p = Vector2.Dot(rel, perp) - t.lateral;
                uv = new Vector2(p / 12f, along / 10f - roll);
                float ap = Mathf.Abs(p) / (W * 0.5f);
                if (ap >= 1f) return 0f;
                float edge = Mathf.SmoothStep(0f, 1f, (1f - ap) / 0.18f);
                IntVec3 lc = new IntVec3(Mathf.FloorToInt(w.x), 0, Mathf.FloorToInt(w.y));
                return edge * pulse * (!Bands.InSea(map, lc) ? 0f : Sea.IsSeaWater(lc, map) ? 1f : 0.75f);
            }))
                Graphics.DrawMesh(m, Matrix4x4.identity, laneMat, 0);
        }

        // How much of the wave shows here: all of it on the water, and nearly all of it over the land it tears across.
        static float Visible(Map map, Vector2 w)
        {
            IntVec3 c = new IntVec3(Mathf.FloorToInt(w.x), 0, Mathf.FloorToInt(w.y));
            if (!c.InBounds(map)) return 0f;
            int d = Inland(map)[map.cellIndices.CellToIndex(c)];
            return d == 0 ? 1f : Mathf.Lerp(1f, 0.85f, d / 40f);
        }

        // A grid of vertices over the area's bounding box (clipped to the sea's level of the map), each with its own
        // texture coordinate and alpha; cells where everything is transparent are left out.
        static bool Build(Mesh mesh, Map map, Vector2[] corners, float y, float step, VertexFn fn)
        {
            CellRect r = Bands.SeaRect(map);
            float minX = float.MaxValue, maxX = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue;
            foreach (Vector2 c in corners) { minX = Mathf.Min(minX, c.x); maxX = Mathf.Max(maxX, c.x); minZ = Mathf.Min(minZ, c.y); maxZ = Mathf.Max(maxZ, c.y); }
            minX = Mathf.Max(minX - step, r.minX); maxX = Mathf.Min(maxX + step, r.maxX + 1);
            minZ = Mathf.Max(minZ - step, r.minZ); maxZ = Mathf.Min(maxZ + step, r.maxZ + 1);
            if (minX >= maxX || minZ >= maxZ) return false;
            int nx = Mathf.CeilToInt((maxX - minX) / step) + 1, nz = Mathf.CeilToInt((maxZ - minZ) / step) + 1;
            while (nx * nz > 30000) { step *= 1.5f; nx = Mathf.CeilToInt((maxX - minX) / step) + 1; nz = Mathf.CeilToInt((maxZ - minZ) / step) + 1; }
            var verts = new Vector3[nx * nz];
            var uvs = new Vector2[nx * nz];
            var cols = new Color32[nx * nz];
            var alpha = new float[nx * nz];
            for (int j = 0; j < nz; j++)
                for (int i = 0; i < nx; i++)
                {
                    float x = Mathf.Min(minX + i * step, maxX), z = Mathf.Min(minZ + j * step, maxZ);
                    int k = j * nx + i;
                    Vector2 uv;
                    float a = Mathf.Clamp01(fn(new Vector2(x, z), out uv));
                    verts[k] = new Vector3(x, y, z);
                    uvs[k] = uv;
                    alpha[k] = a;
                    cols[k] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            var tris = new List<int>();
            for (int j = 0; j < nz - 1; j++)
                for (int i = 0; i < nx - 1; i++)
                {
                    int k = j * nx + i;
                    if (alpha[k] <= 0f && alpha[k + 1] <= 0f && alpha[k + nx] <= 0f && alpha[k + nx + 1] <= 0f) continue;
                    tris.Add(k); tris.Add(k + nx); tris.Add(k + 1);
                    tris.Add(k + 1); tris.Add(k + nx); tris.Add(k + nx + 1);
                }
            if (tris.Count == 0) return false;
            mesh.Clear();
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.colors32 = cols;
            mesh.triangles = tris.ToArray();
            mesh.RecalculateBounds();
            return true;
        }

        // ------------------------------------------------------------------ textures
        static byte[] noise;
        static float N(float x, float y)
        {
            if (noise == null)
            {
                noise = new byte[64 * 64];
                var rnd = new System.Random(4242);
                for (int i = 0; i < noise.Length; i++) noise[i] = (byte)rnd.Next(256);
            }
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            float a = noise[(y0 & 63) * 64 + (x0 & 63)], b = noise[(y0 & 63) * 64 + ((x0 + 1) & 63)];
            float c = noise[((y0 + 1) & 63) * 64 + (x0 & 63)], e = noise[((y0 + 1) & 63) * 64 + ((x0 + 1) & 63)];
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, e, fx), fy) / 255f;
        }

        static float Fbm(float x, float y) { return N(x, y) * 0.55f + N(x * 2.1f + 7f, y * 2.1f + 3f) * 0.3f + N(x * 4.3f + 1f, y * 4.3f + 9f) * 0.15f; }

        // u across the wave (0..1), v from the front of the trough (0) to the back of the raised water (1).
        static Texture2D BodyTex()
        {
            const int TW = 256, TH = 512;
            float total = Face + Body, crestW = 5f * Scale, white = 24f * Scale;
            var px = new Color32[TW * TH];
            for (int j = 0; j < TH; j++)
            {
                float d = j / (float)(TH - 1) * total - Face;       // cells behind the crest (negative: ahead)
                for (int i = 0; i < TW; i++)
                {
                    float u = i / (float)(TW - 1);
                    float px1 = u * 40f, dz = d * 0.9f / Scale * 1.6f;
                    float n = Fbm(px1, dz), n2 = Fbm(px1 * 0.4f + 11f, dz * 0.35f + 5f);
                    float r, g, b, a;
                    if (d < 0f)
                    {
                        // The trough sucked out ahead: darkest right under the lip.
                        float k = 1f + d / Face;
                        r = 2f; g = 9f; b = 15f;
                        a = 0.12f + 0.7f * Mathf.Pow(k, 1.8f);
                        if (d > -3f * Scale) a = Mathf.Lerp(a, 0.95f, (d + 3f * Scale) / (3f * Scale));
                        a *= 0.85f + 0.15f * n;
                    }
                    else if (d < crestW)
                    {
                        // The towering lip, curling and breaking.
                        float k = 1f - Mathf.Abs(d / crestW - 0.4f) / 0.6f;
                        float streak = Fbm(px1 * 3f, d * 0.4f / Scale);
                        r = Mathf.Lerp(200f, 245f, streak); g = Mathf.Lerp(222f, 250f, streak); b = Mathf.Lerp(232f, 253f, streak);
                        a = Mathf.Clamp01(0.55f + k * 0.6f) * (0.8f + 0.2f * n);
                    }
                    else if (d < white)
                    {
                        // Whitewater tumbling behind it.
                        float sW = (d - crestW) / (white - crestW);
                        float foamy = Mathf.Clamp01(n * 0.9f + n2 * 0.6f - sW * 0.75f);
                        r = Mathf.Lerp(60f, 236f, foamy); g = Mathf.Lerp(112f, 244f, foamy); b = Mathf.Lerp(130f, 249f, foamy);
                        a = Mathf.Lerp(0.6f, 0.95f, foamy) * (1f - sW * 0.25f);
                    }
                    else
                    {
                        // The raised back of the water, foam trailing off it.
                        float sB = (d - white) / (Body - white);
                        float body = Mathf.Pow(1f - sB, 1.4f);
                        float streak = n > 0.55f ? (n - 0.55f) / 0.45f * (1f - sB) : 0f;
                        r = Mathf.Lerp(40f, 225f, streak); g = Mathf.Lerp(88f, 238f, streak); b = Mathf.Lerp(108f, 245f, streak);
                        a = Mathf.Max(body * 0.62f, streak * 0.7f);
                    }
                    // Ragged ends across.
                    float edge = Mathf.Min(u, 1f - u);
                    a *= Mathf.Clamp01((edge - 0.01f - 0.07f * n2) / 0.07f);
                    px[j * TW + i] = new Color32((byte)r, (byte)g, (byte)b, (byte)(Mathf.Clamp01(a) * 255f));
                }
            }
            var tex = new Texture2D(TW, TH, TextureFormat.RGBA32, true);
            tex.SetPixels32(px);
            tex.filterMode = FilterMode.Trilinear;
            tex.Apply(true, false);
            return tex;
        }

        // Whitewater that tiles across (u) and fades in and out along the band (v).
        static Texture2D ChurnTex()
        {
            const int S = 128;
            var px = new Color32[S * S];
            for (int j = 0; j < S; j++)
            {
                float v = j / (float)(S - 1);
                float band = Mathf.Sin(Mathf.PI * Mathf.Clamp01(v));
                band = Mathf.Pow(band, 0.8f) * (1f - 0.5f * v);
                for (int i = 0; i < S; i++)
                {
                    // Tile-able across: the noise period is 64 so sample over 64 units per tile.
                    float n = N(i / (float)S * 64f, v * 12f) * 0.6f + N(i / (float)S * 64f * 2f % 64f + 5f, v * 24f) * 0.4f;
                    float a = Mathf.Clamp01((n - 0.45f) / 0.35f) * band;
                    px[j * S + i] = new Color32(240, 247, 251, (byte)(a * 230f));
                }
            }
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, true);
            tex.SetPixels32(px);
            tex.filterMode = FilterMode.Trilinear;
            tex.Apply(true, false);
            return tex;
        }

        // The warning lane: dark water with soft lines across it.
        static Texture2D LaneTex()
        {
            const int S = 64;
            var px = new Color32[S * S];
            for (int j = 0; j < S; j++)
            {
                float v = j / (float)S;
                float line = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(2f * Mathf.PI * v)), 6f);
                for (int i = 0; i < S; i++)
                {
                    float a = 0.22f + 0.28f * line;
                    byte c = (byte)Mathf.Lerp(4f, 30f, line);
                    px[j * S + i] = new Color32(c, (byte)(c + 8), (byte)(c + 14), (byte)(a * 255f));
                }
            }
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, true);
            tex.SetPixels32(px);
            tex.filterMode = FilterMode.Bilinear;
            tex.Apply(true, false);
            return tex;
        }
    }
}
