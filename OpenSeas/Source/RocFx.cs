// What the storm gull leaves in the air and on the ground: the shockwave of a dive or a dropped boulder, spray and
// dust, and the things she lets go of on their way down.
//
// A shockwave (RocFx.Wave) is a ring that opens from a point and does its harm as it reaches each creature: a blow
// that falls away with distance, a stun, and a shove outward. One over water only troubles what is in the water.
// A falling thing (RocFall, kept in the save with RocWorld) is drawn coming down and handed to RocStrike.Land when it
// arrives. The rest is only to look at.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    // ------------------------------------------------------------------ a thing she let go of, on its way down
    public class RocFall : IExposable
    {
        public Map map;
        public Thing thing, by;
        public Vector2 from, to;
        public float height;
        public int age, life;

        public void ExposeData()
        {
            Scribe_References.Look(ref map, "map");
            Scribe_Deep.Look(ref thing, "thing");
            Scribe_References.Look(ref by, "by");
            Scribe_Values.Look(ref from, "from");
            Scribe_Values.Look(ref to, "to");
            Scribe_Values.Look(ref height, "height");
            Scribe_Values.Look(ref age, "age");
            Scribe_Values.Look(ref life, "life");
        }
    }

    public static class RocFx
    {
        class Shock
        {
            public Map map; public Vector2 at; public float r, max, speed, dmg; public int stun; public Thing by; public bool water;
            public HashSet<int> hit = new HashSet<int>();
        }
        class Bit { public Map map; public Vector2 at, vel; public float size, grow, alpha; public int age, life, kind; }

        const int Blot = 0, Spray = 1, Ring = 2;
        static readonly List<Shock> shocks = new List<Shock>();
        static readonly List<Bit> bits = new List<Bit>();
        static readonly List<Pawn> tmpPawns = new List<Pawn>();
        static readonly Dictionary<int, Material> portraits = new Dictionary<int, Material>();

        public static void Clear() { shocks.Clear(); bits.Clear(); portraits.Clear(); }

        static bool Viewing(Map map) { return map != null && Find.CurrentMap != null && Decks.Root(Find.CurrentMap) == map; }

        // ------------------------------------------------------------------ making them
        public static void Wave(Map map, Vector2 at, float max, float speed, float dmg, int stun, Thing by, bool water)
        {
            if (map == null) return;
            shocks.Add(new Shock { map = map, at = at, r = 0.5f, max = max, speed = speed, dmg = dmg, stun = stun, by = by, water = water });
        }

        public static void Dust(Map map, Vector2 at, float size)
        {
            if (!Viewing(map)) return;
            bool water = Powers.IsWater(RocFlight.Cell(at), map);
            if (water) { Splash(map, at, size); return; }
            int n = Mathf.Clamp(Mathf.RoundToInt(size * 2.2f), 4, 22);
            for (int i = 0; i < n; i++)
            {
                Vector2 d = RocFlight.Dir(i * 360f / n + Rand.Range(-12f, 12f));
                bits.Add(new Bit { map = map, at = at + d * Rand.Range(0.2f, size * 0.35f), vel = d * Rand.Range(0.02f, 0.07f) * Mathf.Sqrt(size), size = Rand.Range(1.2f, 2.4f) * Mathf.Sqrt(size) * 0.6f, grow = 0.03f, alpha = Rand.Range(0.28f, 0.5f), life = Rand.Range(50, 90), kind = Blot });
            }
            bits.Add(new Bit { map = map, at = at, size = size * 0.5f, grow = size * 0.045f, alpha = 0.55f, life = 34, kind = Ring });
            for (int i = 0; i < 4; i++)
            {
                Vector2 p = at + RocFlight.Dir(Rand.Range(0f, 360f)) * Rand.Range(0f, size * 0.5f);
                try { FleckMaker.ThrowDustPuff(new Vector3(p.x, 0f, p.y), map, Mathf.Min(3f, size * 0.5f)); } catch { }
            }
        }

        public static void Splash(Map map, Vector2 at, float size)
        {
            if (!Viewing(map)) return;
            int n = Mathf.Clamp(Mathf.RoundToInt(size * 2.4f), 5, 26);
            for (int i = 0; i < n; i++)
            {
                Vector2 d = RocFlight.Dir(i * 360f / n + Rand.Range(-14f, 14f));
                bits.Add(new Bit { map = map, at = at + d * Rand.Range(0.1f, size * 0.25f), vel = d * Rand.Range(0.03f, 0.1f) * Mathf.Sqrt(size), size = Rand.Range(0.9f, 2f) * Mathf.Sqrt(size) * 0.6f, grow = 0.025f, alpha = Rand.Range(0.5f, 0.85f), life = Rand.Range(36, 70), kind = Spray });
            }
            bits.Add(new Bit { map = map, at = at, size = size * 0.4f, grow = size * 0.05f, alpha = 0.7f, life = 40, kind = Ring });
            bits.Add(new Bit { map = map, at = at, size = size * 0.9f, grow = 0.02f, alpha = 0.8f, life = 30, kind = Spray });
            try { FleckMaker.WaterSplash(new Vector3(at.x, 0f, at.y), map, Mathf.Min(6f, size), Mathf.Min(14f, size * 2.2f)); } catch { }
        }

        public static void Drop(Map map, Thing t, Vector2 from, Vector2 to, float height, Thing by)
        {
            RocWorld w = RocWorld.Get;
            if (w == null || map == null || t == null) return;
            w.falls.Add(new RocFall { map = map, thing = t, by = by, from = from, to = to, height = height, life = height > 1.5f ? 46 : 28 });
        }

        public static void Sound(string name, Map map, IntVec3 cell)
        {
            try { CrabPincer.Play(name, Decks.Root(map) ?? map, 1f); } catch { }
        }

        // ------------------------------------------------------------------ the tick
        public static void Tick(int now)
        {
            for (int i = shocks.Count - 1; i >= 0; i--)
            {
                Shock s = shocks[i];
                if (s.map == null || s.map.mapPawns == null || s.r >= s.max) { shocks.RemoveAt(i); continue; }
                s.r = Mathf.Min(s.max, s.r + s.speed);
                try { Reach(s); } catch (Exception e) { Log.ErrorOnce("[Open Seas] a storm gull's shockwave: " + e, 81223306); shocks.RemoveAt(i); }
            }
            for (int i = bits.Count - 1; i >= 0; i--)
            {
                Bit b = bits[i];
                b.age++;
                if (b.age >= b.life) { bits.RemoveAt(i); continue; }
                b.at += b.vel; b.vel *= 0.95f; b.size += b.grow;
            }
            RocWorld w = RocWorld.Get;
            if (w == null) return;
            for (int i = w.falls.Count - 1; i >= 0; i--)
            {
                RocFall f = w.falls[i];
                if (f == null || f.thing == null || f.thing.Destroyed) { w.falls.RemoveAt(i); continue; }
                f.age++;
                if (f.age < f.life) continue;
                w.falls.RemoveAt(i);
                try
                {
                    if (f.map == null || f.map.mapPawns == null || !Find.Maps.Contains(f.map)) { f.thing.Destroy(DestroyMode.Vanish); continue; }
                    RocStrike.Land(f.map, f.thing, RocFlight.Cell(f.to), f.height, f.by, false);
                }
                catch (Exception e) { Log.Error("[Open Seas] a thing the storm gull dropped could not land: " + e); }
            }
        }

        static void Reach(Shock s)
        {
            tmpPawns.Clear();
            IReadOnlyList<Pawn> all = s.map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++) tmpPawns.Add(all[i]);
            for (int i = 0; i < tmpPawns.Count; i++)
            {
                Pawn p = tmpPawns[i];
                if (p == null || p == s.by || !p.Spawned || p.Dead || s.hit.Contains(p.thingIDNumber)) continue;
                Vector2 d = new Vector2(p.Position.x + 0.5f, p.Position.z + 0.5f) - s.at;
                float dist = d.magnitude;
                if (dist > s.r) continue;
                s.hit.Add(p.thingIDNumber);
                if (Mover.IsVehicle(p) || LeviathanSea.IsPart(p) || Feeder.IsPart(p)) continue;
                if (s.water && !Powers.IsWater(p.Position, s.map)) continue;
                float f = 1f - Mathf.Clamp01(dist / s.max);
                if (f <= 0.02f) continue;
                try
                {
                    p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Max(1f, s.dmg * f), 0.2f, -1f, s.by));
                    if (p.Dead || !p.Spawned) continue;
                    if (s.stun > 0) CrabPincer.Stun(p, Mathf.Max(20, Mathf.RoundToInt(s.stun * f)), s.by as Pawn);
                    if (dist > 0.3f) Mover.TryShove(p, Mover.StepFor(d), f > 0.5f ? 2 : 1, false);
                }
                catch { }
            }
        }

        // ------------------------------------------------------------------ the frame
        public static void Draw(Map root)
        {
            float y = AltitudeLayer.MoteOverhead.AltitudeFor();
            for (int i = 0; i < shocks.Count; i++)
            {
                Shock s = shocks[i];
                if (s.map != root || s.water) continue;            // in water the swells and the splash are the wave
                float a = Mathf.Clamp01(1f - s.r / s.max);
                RocDrawer.RingAt(new Vector3(s.at.x, 0f, s.at.y), s.r * 2.15f, 0.2f + 0.7f * a, y);
            }
            for (int i = 0; i < bits.Count; i++)
            {
                Bit b = bits[i];
                if (b.map != root) continue;
                float t = b.age / (float)b.life;
                float a = b.alpha * (1f - t) * Mathf.Clamp01(b.age / 3f);
                Vector3 at = new Vector3(b.at.x, 0f, b.at.y);
                if (b.kind == Ring) RocDrawer.RingAt(at, b.size * 2f, a, y);
                else if (b.kind == Spray) RocDrawer.SprayAt(at, b.size, a, y + 0.01f);
                else RocDrawer.SprayAt(at, b.size, a * 0.6f, y - 0.01f);
            }
            RocWorld w = RocWorld.Get;
            if (w == null) return;
            for (int i = 0; i < w.falls.Count; i++)
            {
                RocFall f = w.falls[i];
                if (f == null || f.map != root || f.thing == null) continue;
                float t = Mathf.Clamp01(f.age / (float)Mathf.Max(1, f.life));
                Vector2 p = Vector2.Lerp(f.from, f.to, t);
                float up = f.height * (1f - t * t);
                // its shadow gathers under it as it comes down
                RocDrawer.BlotAt(new Vector3(f.to.x + 0.5f * up, 0f, f.to.y - 0.6f * up), 0.9f + 0.5f * up, 0.5f - 0.15f * up, RocDrawer.YShadow);
                DrawThing(f.thing, new Vector3(p.x, 0f, p.y + 0.5f * up), RocDrawer.YBody - 0.03f);
            }
        }

        // A thing that is on no map, drawn at a place: by its own graphic, or a creature's portrait.
        public static void DrawThing(Thing t, Vector3 at, float y)
        {
            if (t == null) return;
            try
            {
                Pawn p = t as Pawn;
                if (p != null)
                {
                    Material m;
                    if (!portraits.TryGetValue(p.thingIDNumber, out m) || m == null)
                    {
                        m = new Material(ShaderDatabase.Transparent);
                        m.renderQueue = 3105;
                        portraits[p.thingIDNumber] = m;
                    }
                    m.mainTexture = PortraitsCache.Get(p, new Vector2(128f, 128f), Rot4.South);
                    float s = Mathf.Clamp(1.4f * Mathf.Sqrt(Mathf.Max(0.3f, p.RaceProps.baseBodySize)), 1.2f, 3.2f);
                    RocDrawer.Quad(m, at, Vector3.forward, s, s, y);
                    return;
                }
                Graphic g = t.Graphic;
                if (g != null) g.Draw(new Vector3(at.x, y, at.z), Rot4.North, t);
            }
            catch { }
        }
    }
}
