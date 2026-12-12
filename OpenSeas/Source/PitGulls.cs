// THE GULLS FIND THE BOIL (round 1608). Gulls were only ever heard on the cesspit's own sea, crying far off
// (PitDeepSounds), and never seen. Now, while a shoal of glass minnows boils in the shallows by day (PitBoil; the sky
// at Light or brighter, so not the sea fire's blue boil after dark), three to five gulls come in from over the water
// and wheel round above it, each with its shadow running over the crystal water below: pictures, not pawns, drawn by
// the map component PitGullsDrawer on screen (PitGull.png, PitGullDive.png, PitGullFish.png, from
// PitArt_ShoreSurface.py). Every few seconds one folds its wings and drops into the froth (a splash, and the shoal's
// own splash heard now and then), sits a moment on the water, and climbs back up, often with a minnow crosswise in its
// beak that it soon swallows. They cry now and then as they go round (OS_Pit_GullCry: an ordinary gull's "kee-ow",
// not the storm gull's, from Source/AudioGen/cloud/PitShoreAudio.py). When the boil ends they drift off.
// Each 250 ticks from PitHunt while they are there: a colonist awake within Watch cells of the boil, in sight of it,
// has "gulls on the boil" (OS_PitThought_GullsOnTheBoil, +2 for half a day), once a day each; and, at most once a
// boil (DropChance each 250 ticks), a gull lets its minnow go over the beach: a glass minnow (Fish_Pit_GlassMinnow)
// lands on the nearest dry sand to the boil, with a message, for whoever walks down to pick it up. Kept per map, not
// saved. ErrorOnce 81237813 to 81237814. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitGulls
    {
        public const string Thought = "OS_PitThought_GullsOnTheBoil", Cry = "OS_Pit_GullCry", Minnow = "Fish_Pit_GlassMinnow";
        public const float Light = 0.35f, Watch = 15f, DropChance = 1f / 12f, DropReach = 14f;
        static readonly Dictionary<int, int> seen = new Dictionary<int, int>();        // colonist id -> day they last had it
        static readonly Dictionary<int, int> dropped = new Dictionary<int, int>();     // map id -> tick a minnow was last dropped

        public static bool Out(Map map)
        {
            return map != null && map.skyManager.CurSkyGlow >= Light && PitBoil.Where(map).IsValid;
        }

        public static void Tick(Map map)
        {
            if (map == null || !Cesspit.IsSurface(map) || !Out(map)) return;
            IntVec3 boil = PitBoil.Where(map);
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            int day = GenDate.DaysPassed, d;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (!p.Awake() || p.Downed || !p.Position.InHorDistOf(boil, Watch) || !GenSight.LineOfSight(p.Position, boil, map, true)) continue;
                if (seen.TryGetValue(p.thingIDNumber, out d) && d == day) continue;
                seen[p.thingIDNumber] = day;
                if (p.needs != null && p.needs.mood != null) PitThoughts.Give(p, Thought);
            }
            int now = Find.TickManager.TicksGame, last;
            if (dropped.TryGetValue(map.uniqueID, out last) && now - last < PitBoil.Lasts * 2) return;      // once a boil
            if (!Rand.Chance(DropChance)) return;
            Drop(map, boil, now);
        }

        static void Drop(Map map, IntVec3 boil, int now)
        {
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(Minnow);
            if (fish == null) return;
            IntVec3 sand = IntVec3.Invalid;
            int n = GenRadial.NumCellsInRadius(DropReach);
            for (int k = 0; k < n && !sand.IsValid; k++)
            {
                IntVec3 c = boil + GenRadial.RadialPattern[k];
                if (c.InBounds(map) && !c.GetTerrain(map).IsWater && c.Standable(map) && !c.Fogged(map)) sand = c;
            }
            if (!sand.IsValid) return;
            dropped[map.uniqueID] = now;
            Thing t = ThingMaker.MakeThing(fish);
            t.stackCount = 1;
            if (!GenPlace.TryPlaceThing(t, sand, map, ThingPlaceMode.Near)) return;
            if (t.Spawned) MoteMaker.ThrowText(t.DrawPos, map, "plop", new Color(0.9f, 0.95f, 1f), 2f);
            Messages.Message("A gull climbing off the boil has let its glass minnow fall on the sand. It did not come back for it.",
                new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
        }
    }

    // The gulls themselves, on screen only.
    public class PitGullsDrawer : MapComponent
    {
        class Gull
        {
            public Vector2 pos, head = new Vector2(0f, 1f), aim;
            public float h = 1f, ang, r, turn, timer, phase, nextCry, fishFor;
            public int state;           // 0 coming, 1 wheeling, 2 diving, 3 sitting, 4 climbing back, 5 leaving
        }
        readonly List<Gull> gulls = new List<Gull>();
        Vector2 centre;
        float clock, lastCry;
        static Material gullMat, diveMat, fishMat;
        static MaterialPropertyBlock block;
        static bool looked;

        public PitGullsDrawer(Map map) : base(map) { }

        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map || !Cesspit.IsSurface(map)) return;
            try
            {
                bool on = PitGulls.Out(map);
                if (!on && gulls.Count == 0) return;
                if (!looked) Look();
                if (gullMat == null || diveMat == null || fishMat == null) return;
                float dt = Find.TickManager.Paused ? 0f : Mathf.Min(Time.deltaTime, 0.1f) * Mathf.Min(Find.TickManager.TickRateMultiplier, 4f);
                clock += dt;
                if (on)
                {
                    centre = V(PitBoil.Where(map).ToVector3Shifted());
                    if (gulls.Count == 0) Come();
                }
                bool diving = false;
                for (int i = 0; i < gulls.Count; i++) if (gulls[i].state == 2 || gulls[i].state == 3) diving = true;
                for (int i = gulls.Count - 1; i >= 0; i--)
                {
                    Gull g = gulls[i];
                    if (!on && g.state != 5) g.state = 5;
                    if (Move(g, dt, ref diving)) gulls.RemoveAt(i);
                }
                CellRect view = Find.CameraDriver.CurrentViewRect.ExpandedBy(3);
                for (int i = 0; i < gulls.Count; i++) Draw(gulls[i], view);
            }
            catch (System.Exception e) { gulls.Clear(); Log.ErrorOnce("[Open Seas] the gulls over the boil: " + e, 81237813); }
        }

        static void Look()
        {
            looked = true;
            block = new MaterialPropertyBlock();
            gullMat = Mat("OpenSeas/Cesspit/PitGull");
            diveMat = Mat("OpenSeas/Cesspit/PitGullDive");
            fishMat = Mat("OpenSeas/Cesspit/PitGullFish");
        }

        static Material Mat(string path)
        {
            return ContentFinder<Texture2D>.Get(path, false) == null ? null : MaterialPool.MatFrom(path, ShaderDatabase.Transparent);
        }

        static Vector2 V(Vector3 v) { return new Vector2(v.x, v.z); }

        void Come()
        {
            int n = Rand.RangeInclusive(3, 5);
            float from = Rand.Range(0f, 6.283f);
            for (int k = 0; k < n; k++)
            {
                float a = from + Rand.Range(-0.6f, 0.6f);
                Gull g = new Gull { ang = Rand.Range(0f, 6.283f), r = Rand.Range(2.5f, 5f), turn = Rand.Bool ? 1f : -1f, phase = Rand.Range(0f, 50f) };
                g.pos = centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Rand.Range(26f, 34f);
                g.timer = Rand.Range(2f, 7f);
                g.nextCry = clock + Rand.Range(0.5f, 6f);
                gulls.Add(g);
            }
        }

        Vector2 OnRing(Gull g) { return centre + new Vector2(Mathf.Cos(g.ang), Mathf.Sin(g.ang)) * g.r; }

        // true when the gull has gone
        bool Move(Gull g, float dt, ref bool diving)
        {
            if (dt <= 0f) return false;
            if (g.fishFor > 0f) g.fishFor -= dt;
            switch (g.state)
            {
                case 0:                                                     // coming in over the water
                    if (Toward(g, OnRing(g), 7f, dt) < 1f) g.state = 1;
                    g.h = 1f;
                    break;
                case 1:                                                     // wheeling round over the boil
                    g.ang += g.turn * 3.2f / g.r * dt;
                    Toward(g, OnRing(g), 9f, dt);
                    g.h = Mathf.MoveTowards(g.h, 1f, dt);
                    g.timer -= dt;
                    if (g.timer <= 0f && !diving)
                    {
                        diving = true;
                        g.state = 2;
                        g.aim = centre + Rand.InsideUnitCircle * PitBoil.Spread * 0.7f;
                        g.timer = (g.aim - g.pos).magnitude;
                    }
                    break;
                case 2:                                                     // folded, dropping into the froth
                    {
                        float left = Toward(g, g.aim, 9f, dt);
                        g.h = g.timer > 0.01f ? Mathf.Clamp01(left / g.timer) : 0f;
                        if (left < 0.15f) Splash(g);
                    }
                    break;
                case 3:                                                     // sitting a moment on the water
                    g.h = 0f;
                    g.timer -= dt;
                    if (g.timer <= 0f) g.state = 4;
                    break;
                case 4:                                                     // climbing back to the ring
                    g.ang += g.turn * 3.2f / g.r * dt;
                    g.h = Mathf.MoveTowards(g.h, 1f, dt * 0.8f);
                    if (Toward(g, OnRing(g), 4.5f, dt) < 0.8f && g.h >= 0.95f) { g.state = 1; g.timer = Rand.Range(3f, 9f); }
                    break;
                case 5:                                                     // drifting off
                    {
                        Vector2 away = g.pos - centre;
                        if (away.sqrMagnitude < 0.01f) away = g.head;
                        g.h = Mathf.MoveTowards(g.h, 1f, dt);
                        Toward(g, g.pos + away.normalized * 5f, 6f, dt);
                        if (away.magnitude > 45f) return true;
                    }
                    break;
            }
            if (g.state != 2 && g.state != 3 && clock >= g.nextCry)
            {
                g.nextCry = clock + Rand.Range(5f, 14f);
                if (clock - lastCry > 2.5f)
                {
                    lastCry = clock;
                    SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(PitGulls.Cry);
                    IntVec3 c = new IntVec3(Mathf.FloorToInt(g.pos.x), 0, Mathf.FloorToInt(g.pos.y));
                    if (s != null && c.InBounds(map)) try { s.PlayOneShot(new TargetInfo(c, map)); } catch { }
                }
            }
            return false;
        }

        // moves the gull toward a point, turning its head that way; returns how far it still has to go
        float Toward(Gull g, Vector2 to, float speed, float dt)
        {
            Vector2 d = to - g.pos;
            float dist = d.magnitude;
            if (dist > 0.001f)
            {
                g.head = Vector2.Lerp(g.head, d / dist, Mathf.Clamp01(dt * 6f)).normalized;
                g.pos += d / dist * Mathf.Min(dist, speed * dt);
            }
            return (to - g.pos).magnitude;
        }

        void Splash(Gull g)
        {
            g.state = 3;
            g.timer = Rand.Range(0.5f, 1.1f);
            g.h = 0f;
            if (Rand.Chance(0.6f)) g.fishFor = Rand.Range(2.5f, 5f);
            Vector3 at = new Vector3(g.pos.x, 0f, g.pos.y);
            IntVec3 c = at.ToIntVec3();
            if (!c.InBounds(map)) return;
            if (c.ShouldSpawnMotesAt(map))
            {
                FleckMaker.WaterSplash(at, map, 1.4f, 3f);
                FleckMaker.ThrowDustPuffThick(at, map, 0.9f, new Color(0.88f, 0.96f, 1f, 0.75f));
            }
            if (Rand.Chance(0.4f))
            {
                SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Pit_ShoalSplash");
                if (s != null) try { s.PlayOneShot(new TargetInfo(c, map)); } catch { }
            }
        }

        void Draw(Gull g, CellRect view)
        {
            IntVec3 c = new IntVec3(Mathf.FloorToInt(g.pos.x), 0, Mathf.FloorToInt(g.pos.y));
            if (!view.Contains(c)) return;
            Material m = g.state == 2 || g.state == 3 ? diveMat : g.fishFor > 0f ? fishMat : gullMat;      // folded to dive, and folded sitting on the water
            float turn = Mathf.Atan2(g.head.x, g.head.y) * Mathf.Rad2Deg;
            Quaternion q = Quaternion.AngleAxis(turn, Vector3.up);
            float size = 1.15f + 0.55f * g.h;
            float flap = 1f;
            if (g.state == 0 || g.state == 4 || g.state == 5 || (g.state == 1 && Mathf.Sin(clock * 0.5f + g.phase) > 0.2f))
                flap = 0.82f + 0.18f * Mathf.Sin(clock * 9f + g.phase);
            if (g.state == 3) size *= 1f + 0.03f * Mathf.Sin(clock * 5f + g.phase);
            // its shadow on the water, below and to the lower right (the light from the upper left), further off the higher it is
            float off = 0.25f + 1.6f * g.h;
            Vector3 sh = new Vector3(g.pos.x + off, AltitudeLayer.TerrainScatter.AltitudeFor() + 0.012f, g.pos.y - off);
            block.SetColor(ShaderPropertyIDs.Color, new Color(0.05f, 0.1f, 0.12f, 0.28f - 0.08f * g.h));
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(sh, q, new Vector3(1.15f * flap, 1f, 1.15f)), m, 0, null, 0, block);
            Vector3 at = new Vector3(g.pos.x, AltitudeLayer.MoteOverhead.AltitudeFor() + 0.05f, g.pos.y);
            if (g.state == 3) at.y = AltitudeLayer.PawnState.AltitudeFor();
            block.SetColor(ShaderPropertyIDs.Color, Color.white);
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, q, new Vector3(size * flap, 1f, size)), m, 0, null, 0, block);
        }
    }
}
