// The powers of the favored (Favor.cs), on any water.
//
// Call the Swell: waves start washing in toward the chosen spot from every direction - small at first, then
// bigger with every ring - until a towering wave rises at the far top end of that body of water and sweeps
// straight down onto the spot: 500 damage to everything in a 10x10 square and a blow that throws them far.
// Whatever is caught on the way is swept along with it. The caster (and anyone else favored) is never touched.
//
// Deep Whirlpool: a deep whirlpool opens on the chosen 2x2 spot and drags everything nearby into its eye. What
// reaches the eye is swallowed by the sea and comes back up a while later - the living, drowned dead, with all
// they carried. Boats are not swallowed; the whirlpool grinds at their hulls instead.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public class CompProperties_CallTheSwell : CompProperties_AbilityEffect
    {
        public CompProperties_CallTheSwell() { compClass = typeof(CompAbilityEffect_CallTheSwell); }
    }

    public class CompProperties_DeepWhirlpool : CompProperties_AbilityEffect
    {
        public CompProperties_DeepWhirlpool() { compClass = typeof(CompAbilityEffect_DeepWhirlpool); }
    }

    public abstract class CompAbilityEffect_Water : CompAbilityEffect
    {
        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            Map map = parent.pawn == null ? null : parent.pawn.Map;
            if (map == null || !target.Cell.InBounds(map) || !Powers.IsWater(Powers.Resolve(map, target.Cell), map))
            {
                if (throwMessages) Messages.Message("Must target water.", MessageTypeDefOf.RejectInput, false);
                return false;
            }
            return base.Valid(target, throwMessages);
        }
    }

    public class CompAbilityEffect_CallTheSwell : CompAbilityEffect_Water
    {
        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);
            Events ev = Events.For(parent.pawn.Map);
            if (ev != null) ev.convergences.Add(new Convergence { cell = Powers.Resolve(parent.pawn.Map, target.Cell), startTick = Find.TickManager.TicksGame });
        }
    }

    public class CompAbilityEffect_DeepWhirlpool : CompAbilityEffect_Water
    {
        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);
            Map map = parent.pawn.Map;
            Events ev = Events.For(map);
            if (ev == null) return;
            var w = new Whirlpool { center = Powers.Resolve(map, target.Cell), radius = 7.5f, clockwise = Rand.Bool, deep = true };
            w.totalTicks = w.ticksLeft = 2400;
            ev.whirlpools.Add(w);
            Powers.Play("OS_Leviathan_Groan", map);
        }
    }

    public class Convergence : IExposable
    {
        public IntVec3 cell;
        public int startTick, rings;
        public bool finale, impacted;
        public int megaId = -1;
        public void ExposeData()
        {
            Scribe_Values.Look(ref cell, "cell");
            Scribe_Values.Look(ref startTick, "startTick");
            Scribe_Values.Look(ref rings, "rings");
            Scribe_Values.Look(ref finale, "finale");
            Scribe_Values.Look(ref impacted, "impacted");
            Scribe_Values.Look(ref megaId, "megaId", -1);
        }
    }

    public static class Powers
    {
        const int RingEvery = 80, Rings = 9;

        // The water actually aimed at: on a stacked map, clicking the sea seen through an upper level means the sea below.
        public static IntVec3 Resolve(Map map, IntVec3 c)
        {
            if (IsWater(c, map)) return c;
            IntVec3 below = Bands.VisibleBelow(map, c);
            return below.IsValid && IsWater(below, map) ? below : c;
        }

        public static bool IsWater(IntVec3 c, Map map)
        {
            if (!c.InBounds(map)) return false;
            TerrainDef t = map.terrainGrid.TerrainAt(c);
            return t != null && t.IsWater;
        }

        public static void Play(string def, Map map)
        {
            SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail(def);
            if (sd != null && Find.CurrentMap == map) sd.PlayOneShotOnCamera(map);
        }

        public static void Shake(Map map, float mag)
        {
            if (Find.CurrentMap == map && Find.CameraDriver != null && Find.CameraDriver.shaker != null) Find.CameraDriver.shaker.DoShake(mag);
        }

        public static void Tick(Events ev)
        {
            int now = Find.TickManager.TicksGame;
            for (int i = ev.convergences.Count - 1; i >= 0; i--)
            {
                Convergence c = ev.convergences[i];
                if (TickConvergence(ev, c, now)) ev.convergences.RemoveAt(i);
            }
            PopUp(ev, now);
            if (now % 250 == 7) CompAbilityEffect_CallOfTheDeep.Tick(ev);
            if (now % 45 == 11) CompAbilityEffect_CallOfTheDeep.Hunt(ev);
        }

        // ------------------------------------------------------------------ Call the Swell
        static bool TickConvergence(Events ev, Convergence c, int now)
        {
            Map map = ev.map;
            Vector2 center = Bands.SeaCenter(map);
            Vector2 target = new Vector2(c.cell.x + 0.5f, c.cell.z + 0.5f);
            int t = now - c.startTick;
            // Rings of waves from every direction, each bigger than the last.
            if (!c.finale && t >= c.rings * RingEvery)
            {
                int ring = c.rings++;
                float grow = ring / (float)(Rings - 1);                       // 0 .. 1
                int dirs = 8;
                float spin = Rand.Range(0f, Mathf.PI * 2f);
                for (int k = 0; k < dirs; k++)
                {
                    float a = spin + k * Mathf.PI * 2f / dirs;
                    Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    float dist = Mathf.Lerp(14f, 26f, grow);
                    Vector2 origin = target - d * dist;
                    int tier = Mathf.Min(4, Mathf.FloorToInt(Mathf.Pow(grow, 1.6f) * 4.99f));
                    Swell s = SwellSystem.SpawnFrom(ev, origin, a, tier, Mathf.Lerp(3f, 14f, grow * grow));
                    s.speed = Mathf.Lerp(0.12f, 0.2f, grow);
                    s.lengthStart = s.lengthEnd = Mathf.Lerp(2.5f, 12f, grow * grow);
                    // a real wave: it rolls in, strikes everything in the water it crosses, runs on through the spot and
                    // spends itself on the far side; every ring hits harder than the last (a nudge at first; by the last
                    // rings it knocks people down, sweeps them up and carries them, and batters hulls)
                    s.endPos = Vector2.Dot(target - center, s.dir) + dist * 0.55f;
                    s.force = Mathf.Lerp(4f, 16f, Mathf.Pow(grow, 1.3f));
                    s.power = true;
                }
                if (ring >= 4) Shake(map, 0.6f + ring * 0.25f);
                if (c.rings >= Rings) c.finale = true;
            }
            if (c.finale && c.megaId < 0 && t >= Rings * RingEvery + 60)
            {
                // The towering wave rises at the top end of this body of water and sweeps down onto the spot.
                int topZ = c.cell.z;
                int bandTop = Bands.RectOf(map, Bands.BandOf(map, c.cell)).maxZ;          // this level only, on a stacked map
                while (topZ + 1 <= bandTop && IsWater(new IntVec3(c.cell.x, 0, topZ + 1), map)) topZ++;
                Vector2 origin = new Vector2(target.x, topZ + 1.5f);
                Swell mega = SwellSystem.SpawnFrom(ev, origin, -Mathf.PI / 2f, 4, 10f);
                mega.widthStart = mega.widthEnd = 10f;
                mega.lengthStart = mega.lengthEnd = 10f;
                mega.speed = 0.32f;
                mega.mega = true;
                mega.power = true;
                mega.endPos = Vector2.Dot(target - center, mega.dir) + 3f;
                c.megaId = mega.id;
                Play("OS_Leviathan_Roar", map);
                Shake(map, 3f);
                Messages.Message("A towering wave rises over the water.", new LookTargets(c.cell, map), MessageTypeDefOf.NeutralEvent, false);
            }
            if (c.megaId >= 0 && !c.impacted)
            {
                Swell mega = null;
                foreach (Swell s in ev.swells) if (s.id == c.megaId) { mega = s; break; }
                float targetAlong = Vector2.Dot(target - center, new Vector2(0f, -1f));
                if (mega == null || mega.pos >= targetAlong)
                {
                    c.impacted = true;
                    Impact(ev, c.cell);
                }
                if (mega != null && map == Find.CurrentMap && now % 3 == 0)
                {
                    Vector2 crest = center + mega.dir * mega.pos + mega.Perp * mega.lateral;
                    for (int i = 0; i < 3; i++)
                    {
                        Vector3 at = new Vector3(crest.x + Rand.Range(-2.5f, 2.5f), 0f, crest.y + Rand.Range(-1f, 1f));
                        IntVec3 ac = at.ToIntVec3();
                        if (ac.InBounds(map) && ac.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(at, map, Rand.Range(2.5f, 4.5f), Rand.Range(4f, 8f));
                    }
                }
            }
            return c.impacted || t > Rings * RingEvery + 3000;
        }

        // 500 damage to everything in the 10x10 square and a blow that throws them far down the wave's path.
        static void Impact(Events ev, IntVec3 cell)
        {
            Map map = ev.map;
            Play("OS_Leviathan_Slam", map);
            Play("OS_Leviathan_Splash", map);
            Shake(map, 8f);
            var hit = new List<Thing>();
            foreach (IntVec3 c in new CellRect(cell.x - 5, cell.z - 5, 10, 10))
            {
                if (!c.InBounds(map)) continue;
                foreach (Thing t in map.thingGrid.ThingsListAtFast(c))
                    if (!hit.Contains(t) && (t is Pawn || t.def.category == ThingCategory.Item || t.def.category == ThingCategory.Building)) hit.Add(t);
            }
            foreach (Thing t in hit)
            {
                if (!t.Spawned || Favor.Untouched(t)) continue;
                if (t.def.useHitPoints || t is Pawn) t.TakeDamage(new DamageInfo(DamageDefOf.Blunt, 500f, 2f, -1f, null));
                if (t.Spawned && !(t is Pawn && ((Pawn)t).Dead))
                {
                    IntVec3 away = t.Position - cell;
                    Vector2 dir = new Vector2(away.x, away.z * 0.5f - 1f);           // mostly onward, down the wave
                    Mover.TryShove(t, Mover.StepFor(dir), Rand.RangeInclusive(10, 16), true);
                }
            }
            for (int i = 0; i < 24; i++)
            {
                Vector3 at = cell.ToVector3Shifted() + new Vector3(Rand.Range(-6.5f, 6.5f), 0f, Rand.Range(-6.5f, 6.5f));
                IntVec3 ac = at.ToIntVec3();
                if (ac.InBounds(map) && ac.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(at, map, Rand.Range(3f, 7f), Rand.Range(5f, 10f));
            }
        }

        // ------------------------------------------------------------------ Deep Whirlpool
        // Called by the whirlpool tick for things at a deep whirlpool's eye.
        public static void Swallow(Events ev, Thing t, IntVec3 eye)
        {
            Map map = ev.map;
            if (t == null || !t.Spawned || Favor.Untouched(t) || LeviathanSea.IsPart(t)) return;
            Pawn p = t as Pawn;
            if (p != null && Mover.IsVehicle(p))
            {
                p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(15f, 30f), 0f, -1f, null));   // grinding at the hull
                return;
            }
            if (p != null && !p.Dead)
            {
                IntVec3 at = p.Position;
                p.Kill(null);
                if (!p.Dead)
                {
                    // Something kept it alive (another mod's death prevention): the sea spits it back out instead.
                    if (p.Spawned) Mover.TryShove(p, Mover.StepFor(new Vector2(Rand.Range(-1f, 1f), Rand.Range(-1f, 1f))), 6, true);
                    return;
                }
                Corpse corpse = p.Corpse;
                if (corpse != null && corpse.Spawned) Sink(ev, corpse, eye);
                // Whatever it dropped as it went under goes down too.
                foreach (Thing near in GenRadial.RadialDistinctThingsAround(at, map, 1.5f, true))
                    if (near.def.category == ThingCategory.Item && near.Spawned) Sink(ev, near, eye);
                return;
            }
            if (t.def.category == ThingCategory.Item || t is Corpse) Sink(ev, t, eye);
        }

        static void Sink(Events ev, Thing t, IntVec3 eye)
        {
            if (!t.Spawned) return;
            if (t.Position.ShouldSpawnMotesAt(ev.map)) FleckMaker.WaterSplash(t.DrawPos, ev.map, 1.5f, 3f);
            t.DeSpawn(DestroyMode.Vanish);
            ev.sunk.Add(t);
            {
                ev.sunkReturn.Add(Find.TickManager.TicksGame + Rand.RangeInclusive(1500, 3000));
                ev.sunkAt.Add(eye);
            }
        }

        static void PopUp(Events ev, int now)
        {
            if (ev.sunk.Count == 0) return;
            Map map = ev.map;
            for (int i = ev.sunk.Count - 1; i >= 0; i--)
            {
                if (i >= ev.sunkReturn.Count || now < ev.sunkReturn[i]) continue;
                Thing t = ev.sunk[i];
                IntVec3 at = i < ev.sunkAt.Count ? ev.sunkAt[i] : map.Center;
                ev.sunk.Remove(t);
                ev.sunkReturn.RemoveAt(i);
                if (i < ev.sunkAt.Count) ev.sunkAt.RemoveAt(i);
                IntVec3 c = at;
                CellFinder.TryFindRandomCellNear(at, map, 5, x => x.InBounds(map) && map.pathing.Normal.pathGrid.Walkable(x), out c);
                if (!c.IsValid) c = at;
                Thing placed;
                GenPlace.TryPlaceThing(t, c, map, ThingPlaceMode.Near, out placed);
                if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(c.ToVector3Shifted(), map, 2.5f, 4f);
            }
        }
    }
}
