// Everything that happens on a sea map, run by one map component: swell pushes, tsunamis, whirlpools,
// waterspouts, flotsam and sea life surfacing (Surfacing.cs), plus swimmer's exhaustion's once-a-second check.
// Kept mild on purpose: a little fun challenge, never a colony-ender.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public class Whirlpool : IExposable
    {
        public IntVec3 center;
        public float radius;
        public int ticksLeft, totalTicks;
        public bool clockwise;
        public bool deep;
        public void ExposeData()
        {
            Scribe_Values.Look(ref center, "center");
            Scribe_Values.Look(ref deep, "deep");
            Scribe_Values.Look(ref radius, "radius");
            Scribe_Values.Look(ref ticksLeft, "ticksLeft");
            Scribe_Values.Look(ref totalTicks, "totalTicks");
            Scribe_Values.Look(ref clockwise, "clockwise");
        }
        // How far it pulls (and how big it is drawn).
        public float Reach { get { return radius * 1.5f + 3f; } }
        public float Strength { get { float t = totalTicks <= 0 ? 1f : ticksLeft / (float)totalTicks; return Mathf.Clamp01(Mathf.Min(t * 6f, (1f - t) * 6f + 0.2f)); } }
    }

    public class Waterspout : IExposable
    {
        public Vector3 pos;
        public Vector3 vel;
        public int ticksLeft, totalTicks;
        public void ExposeData()
        {
            Scribe_Values.Look(ref pos, "pos");
            Scribe_Values.Look(ref vel, "vel");
            Scribe_Values.Look(ref ticksLeft, "ticksLeft");
            Scribe_Values.Look(ref totalTicks, "totalTicks");
        }
        public IntVec3 Cell { get { return pos.ToIntVec3(); } }
    }

    public class Events : MapComponent
    {
        // The sea's stomach: what deep whirlpools swallowed, and when and where it comes back up.
        // Kept outside the game's container tree on purpose: a drowned colonist down here must not count as on the map.
        public List<Thing> sunk = new List<Thing>();
        public List<int> sunkReturn = new List<int>();
        public List<IntVec3> sunkAt = new List<IntVec3>();
        public List<Convergence> convergences = new List<Convergence>();
        // Sea creatures answering the favored's Call of the Deep, and when they go back down.
        public List<Pawn> summoned = new List<Pawn>();
        public List<int> summonedUntil = new List<int>();


        // Tsunami: warned, then a front crossing the map along tsunamiDir.
        public int tsunamiWarnTick = -1, tsunamiStartTick = -1;
        public float tsunamiFront = -1f;          // distance along tsunamiDir from the far edge, in cells
        public float tsunamiHeight = 1f;
        public Rot4 tsunamiFrom = Rot4.North;
        public List<PendingTsunami> pendingTsunamis = new List<PendingTsunami>();   // warned, not yet here (Tsunami.cs)
        public List<Whirlpool> whirlpools = new List<Whirlpool>();
        public List<Waterspout> spouts = new List<Waterspout>();
        public List<Thing> flotsam = new List<Thing>();
        public List<Pawn> surfaced = new List<Pawn>();
        public List<int> surfacedUntil = new List<int>();
        public List<Swell> swells = new List<Swell>();
        public List<Carried> carried = new List<Carried>();
        public float prevailing = -1f;
        public float prevailingTarget = -1f, secondary = -1f, secondaryTarget = -1f;
        public string lastWeather;
        public int nextSwellTick, nextSwellId;
        public int surgeUntil;                 // the leviathan's last stand: the whole sea surges
        public float surgeMult = 1f;

        static readonly Dictionary<int, Events> byMap = new Dictionary<int, Events>();

        public Events(Map map) : base(map) { }

        public static Events For(Map map)
        {
            Events e;
            if (map == null) return null;
            if (byMap.TryGetValue(map.uniqueID, out e) && e.map == map) return e;
            e = map.GetComponent<Events>();
            if (e != null) byMap[map.uniqueID] = e;
            return e;
        }

        public override void FinalizeInit()
        {
            byMap[map.uniqueID] = this;
            if (prevailing < 0f) prevailing = ((map.Tile.GetHashCode() * 2654435761u) % 6283u) / 1000f;
            Surfacing.Rebuild(this);
            foreach (Pawn p in summoned) Surfacing.MarkUp(p, true);
            Sea.Forget(map);
            SwellField.Forget(map);
            Tsunami.Forget(map);
            flotsam.RemoveAll(t => t == null || t.Destroyed);
            for (int i = surfaced.Count - 1; i >= 0; i--)
                if (surfaced[i] == null || surfaced[i].Destroyed) { surfaced.RemoveAt(i); surfacedUntil.RemoveAt(i); }
        }

        public override void MapRemoved()
        {
            byMap.Remove(map.uniqueID);
            Sea.Forget(map);
            SwellField.Forget(map);
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref tsunamiWarnTick, "tsunamiWarnTick", -1);
            Scribe_Values.Look(ref tsunamiStartTick, "tsunamiStartTick", -1);
            Scribe_Values.Look(ref tsunamiFront, "tsunamiFront", -1f);
            Scribe_Values.Look(ref tsunamiHeight, "tsunamiHeight", 1f);
            Scribe_Values.Look(ref tsunamiFrom, "tsunamiFrom", Rot4.North);
            Scribe_Collections.Look(ref pendingTsunamis, "pendingTsunamis", LookMode.Deep);
            Scribe_Collections.Look(ref whirlpools, "whirlpools", LookMode.Deep);
            Scribe_Collections.Look(ref spouts, "spouts", LookMode.Deep);
            Scribe_Collections.Look(ref swells, "swells", LookMode.Deep);
            Scribe_Collections.Look(ref carried, "carried", LookMode.Deep);
            Scribe_Values.Look(ref prevailing, "prevailing", -1f);
            Scribe_Values.Look(ref prevailingTarget, "prevailingTarget", -1f);
            Scribe_Values.Look(ref secondary, "secondary", -1f);
            Scribe_Values.Look(ref secondaryTarget, "secondaryTarget", -1f);
            Scribe_Values.Look(ref lastWeather, "lastWeather");
            Scribe_Values.Look(ref nextSwellTick, "nextSwellTick", 0);
            Scribe_Values.Look(ref nextSwellId, "nextSwellId", 0);
            Scribe_Collections.Look(ref flotsam, "flotsam", LookMode.Reference);
            Scribe_Collections.Look(ref surfaced, "surfaced", LookMode.Reference);
            Scribe_Collections.Look(ref surfacedUntil, "surfacedUntil", LookMode.Value);
            Scribe_Collections.Look(ref sunk, "sunk", LookMode.Deep);
            Scribe_Collections.Look(ref sunkReturn, "sunkReturn", LookMode.Value);
            Scribe_Collections.Look(ref sunkAt, "sunkAt", LookMode.Value);
            Scribe_Collections.Look(ref convergences, "convergences", LookMode.Deep);
            Scribe_Collections.Look(ref summoned, "summoned", LookMode.Reference);
            Scribe_Collections.Look(ref summonedUntil, "summonedUntil", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (whirlpools == null) whirlpools = new List<Whirlpool>();
                if (spouts == null) spouts = new List<Waterspout>();
                if (swells == null) swells = new List<Swell>();
                if (carried == null) carried = new List<Carried>();
                carried.RemoveAll(c => c == null || c.thing == null || c.cellsLeft <= 0);
                if (flotsam == null) flotsam = new List<Thing>();
                if (surfaced == null) surfaced = new List<Pawn>();
                if (surfacedUntil == null) surfacedUntil = new List<int>();
                if (sunk == null) sunk = new List<Thing>();
                sunk.RemoveAll(t => t == null);
                if (sunkReturn == null) sunkReturn = new List<int>();
                if (sunkAt == null) sunkAt = new List<IntVec3>();
                if (convergences == null) convergences = new List<Convergence>();
                if (summoned == null) summoned = new List<Pawn>();
                if (pendingTsunamis == null) pendingTsunamis = new List<PendingTsunami>();
                if (summonedUntil == null) summonedUntil = new List<int>();
                while (summonedUntil.Count < summoned.Count) summonedUntil.Add(0);
                flotsam.RemoveAll(t => t == null);
                while (surfacedUntil.Count < surfaced.Count) surfacedUntil.Add(0);
                for (int i = surfaced.Count - 1; i >= 0; i--) if (surfaced[i] == null) { surfaced.RemoveAt(i); surfacedUntil.RemoveAt(i); }
            }
        }

        // Swell size multiplier from events (a tsunami's drawback calms the sea, a whirlpool roughens it).
        public float SwellBoost()
        {
            if (pendingTsunamis.Count > 0) return 0.5f;              // the sea draws back before a tsunami
            if (Find.TickManager.TicksGame < surgeUntil) return surgeMult;
            return 1f;
        }

        bool waterReported;

        // Evidence for the log: how the game paths one deep-water cell of the sea.
        void ReportWater()
        {
            try
            {
                foreach (IntVec3 c in Bands.SeaRect(map).Cells)
                {
                    TerrainDef t = map.terrainGrid.TerrainAt(c);
                    if (t == null || !t.IsWater || t.passability != Traversability.Impassable) continue;
                    Log.Message("[Open Seas] map " + map.uniqueID + ": deep water at " + c + " (" + t.defName + ", level band " + Bands.BandOf(map, c) + "): walkable " + map.pathing.Normal.pathGrid.Walkable(c)
                        + ", path cost " + map.pathing.Normal.pathGrid.CalculatedCostAt(c, false, IntVec3.Invalid, null) + ".");
                    return;
                }
                Log.Message("[Open Seas] map " + map.uniqueID + ": no deep water found in the sea band.");
            }
            catch (Exception e) { Log.Warning("[Open Seas] water report failed: " + e.Message); }
        }

        public override void MapComponentTick()
        {
            int tick = Find.TickManager.TicksGame;
            if (tick % 60 == 17)
            {
                Exhaustion.Tick(map);
            }
            bool sea = Sea.IsSeaMap(map);
            if (!waterReported && sea) { waterReported = true; ReportWater(); }
            // The favored's powers work on any water; the rest of the sea only at sea.
            if (!sea && swells.Count == 0 && whirlpools.Count == 0 && convergences.Count == 0 && sunk.Count == 0 && carried.Count == 0 && summoned.Count == 0) return;
            try
            {
                Powers.Tick(this);
                SwellSystem.Tick(this);
                if (tick % 2 == 0) TickWhirlpools();
                if (!sea) return;
                TickTsunami(tick);
                TickSpouts();
                if (tick % 250 == 41) RollEvents(tick);
                if (tick % 120 == 59) Flotsam.Tick(this);
                if (tick % 60 == 23) ItemDrift.Tick(this);
                if (tick % 250 == 113) Surfacing.Tick(this);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] sea event error: " + e, 81223002); }
        }

        // ---------------------------------------------------------------- swells push
        void SwellPushes()
        {
            float I = SwellField.Intensity(map);
            if (I <= 0.05f) return;
            Vector2 d = SwellField.DirVector(map, false);
            IntVec3 step = Mover.StepFor(d);
            var things = Mover.Pushable(map);
            for (int i = 0; i < things.Count; i++)
            {
                Thing t = things[i];
                float chance = Mover.SwellChance(t, I);     // per 30 ticks
                if (chance <= 0f || !Rand.Chance(chance)) continue;
                IntVec3 s = step;
                if (Rand.Chance(0.25f)) s = Mover.StepFor(SwellField.DirVector(map, true));   // cross-swell
                Mover.TryShove(t, s, 1, false);
            }
        }

        // ---------------------------------------------------------------- tsunami
        void RollEvents(int tick)
        {
            var s = OpenSeasMod.Settings;
            // Tsunami: about once a year at 100%.
            if (pendingTsunamis.Count == 0 && !Tsunami.Any(this) && s.tsunamis > 0f && Rand.MTBEventOccurs(60f / s.tsunamis, 60000f, 250f))
                Tsunami.Warn(this);
            // Whirlpool: about every 20 days at 100%, more in storms.
            float storm = Mathf.Max(1f, SeaWeather.SwellFactor(map));
            if (s.seaWeather > 0f && whirlpools.Count < 2 && Rand.MTBEventOccurs(20f / (s.seaWeather * storm), 60000f, 250f))
                StartWhirlpool();
            // Waterspouts: storms only.
            float sp = SeaWeather.Waterspouts(map) * s.seaWeather;
            if (sp > 0f && spouts.Count < 3 && Rand.MTBEventOccurs(1.2f / sp, 60000f, 250f))
                StartSpout();
        }

        public void WarnTsunami() { Tsunami.Warn(this); }

        static string SideName(Rot4 r)
        {
            switch (r.AsInt) { case 0: return "north"; case 1: return "east"; case 2: return "south"; default: return "west"; }
        }

        // The front moves from the tsunamiFrom edge across the map.
        public Vector2 TsunamiDir()
        {
            IntVec3 f = tsunamiFrom.FacingCell;
            return new Vector2(-f.x, -f.z);
        }

        public float MapLengthAlong()
        {
            CellRect r = Bands.SeaRect(map);
            return tsunamiFrom.IsHorizontal ? r.Width : r.Height;
        }

        // Distance of a cell from the edge the tsunami starts at.
        public float DistFromStart(IntVec3 c)
        {
            switch (tsunamiFrom.AsInt)
            {
                case 0: return Bands.SeaRect(map).maxZ - c.z;
                case 1: return Bands.SeaRect(map).maxX - c.x;
                case 2: return c.z - Bands.SeaRect(map).minZ;
                default: return c.x - Bands.SeaRect(map).minX;
            }
        }

        void TickTsunami(int tick)
        {
            if (tsunamiWarnTick >= 0 || tsunamiFront >= 0f)
            {
                // A tsunami from before the rework, still coming: it comes as the new kind.
                IntVec3 f = tsunamiFrom.FacingCell;
                pendingTsunamis.Add(new PendingTsunami { angle = Mathf.Atan2(-f.z, -f.x), lateral = 0f, width = Tsunami.Width(Bands.SeaSize(map)),
                    height = tsunamiHeight, start = Math.Max(tick + 300, tsunamiStartTick) });
                tsunamiWarnTick = -1; tsunamiStartTick = -1; tsunamiFront = -1f;
            }
            Tsunami.TickPending(this, tick);
        }

        // ---------------------------------------------------------------- whirlpools
        void StartWhirlpool()
        {
            IntVec3 c;
            if (!CellFinder.TryFindRandomCellNear(Bands.SeaCenterCell(map), map, (int)Bands.SeaSize(map) / 2 - 12,
                x => Bands.InSea(map, x) && Sea.IsOpenWater(x, map) && SwellField.DistanceToLand(map, x) >= 12, out c)) return;
            var w = new Whirlpool { center = c, radius = Rand.Range(5f, 9f), clockwise = Rand.Bool };
            w.totalTicks = w.ticksLeft = Rand.RangeInclusive(6000, 18000);
            whirlpools.Add(w);
            Messages.Message("A whirlpool has opened up in the sea. Anything floating nearby will be dragged around it.",
                new LookTargets(c, map), MessageTypeDefOf.NeutralEvent, true);
        }

        void TickWhirlpools()
        {
            for (int i = whirlpools.Count - 1; i >= 0; i--)
            {
                Whirlpool w = whirlpools[i];
                w.ticksLeft -= 2;
                if (w.ticksLeft <= 0) { whirlpools.RemoveAt(i); continue; }
                int every = w.deep ? 12 : 20;
                if (Find.TickManager.TicksGame % every != 0) continue;
                float str = w.deep ? Mathf.Max(0.6f, w.Strength) : w.Strength;
                foreach (Thing t in WhirlpoolTargets(w))
                {
                    if (!t.Spawned) continue;
                    float dist = (t.Position - w.center).LengthHorizontal;
                    if (dist > w.Reach) continue;
                    // A deep whirlpool's eye swallows what reaches it.
                    if (w.deep && dist <= 1.6f) { Powers.Swallow(this, t, w.center); continue; }
                    float pull = Mathf.Max(0.35f, str) * (1f - 0.6f * dist / w.Reach);
                    if (w.deep) pull = Mathf.Max(pull, 0.55f);
                    if (!Rand.Chance(Mathf.Clamp01(pull * (Mover.IsVehicle(t) ? 0.75f : 1f)))) continue;
                    Vector2 radial = new Vector2(w.center.x - t.Position.x, w.center.z - t.Position.z);
                    if (radial.sqrMagnitude < 0.01f) radial = new Vector2(1f, 0f);
                    radial.Normalize();
                    Vector2 tangent = w.clockwise ? new Vector2(radial.y, -radial.x) : new Vector2(-radial.y, radial.x);
                    Vector2 move = tangent * (w.deep ? 0.5f : 0.7f) + radial * (dist > 1.5f ? (w.deep ? 0.95f : 0.75f) : 0f);
                    Mover.TryShove(t, Mover.StepFor(move), 1, w.deep || Rand.Chance(0.33f));      // a moored ship is dragged a third of the time
                    if (w.deep && t is Pawn && !Mover.IsVehicle(t) && ((Pawn)t).stances != null && ((Pawn)t).stances.stunner != null)
                        ((Pawn)t).stances.stunner.StunFor(40, null, false, false, false);
                    // Loose items reaching an ordinary whirlpool's eye are swallowed for good.
                    if (!w.deep && t.def.category == ThingCategory.Item && t.Spawned && (t.Position - w.center).LengthHorizontalSquared <= 2 && Rand.Chance(0.3f))
                        t.Destroy(DestroyMode.Vanish);
                }
            }
        }

        // An ordinary whirlpool moves what floats; a deep one takes anything in the water around it.
        List<Thing> WhirlpoolTargets(Whirlpool w)
        {
            if (!w.deep) return Mover.Pushable(map);
            var list = new List<Thing>();
            foreach (Thing t in GenRadial.RadialDistinctThingsAround(w.center, map, w.Reach, true))
            {
                if (t == null || !t.Spawned || Favor.Untouched(t) || LeviathanSea.IsPart(t)) continue;
                if (!Powers.IsWater(t.Position, map)) continue;
                if (t is Pawn || t.def.category == ThingCategory.Item || t is Corpse) list.Add(t);
            }
            return list;
        }

        // ---------------------------------------------------------------- waterspouts
        void StartSpout()
        {
            IntVec3 c;
            if (!CellFinder.TryFindRandomCellNear(Bands.SeaCenterCell(map), map, (int)Bands.SeaSize(map) / 2 - 5,
                x => Bands.InSea(map, x) && Sea.IsOpenWater(x, map) && SwellField.DistanceToLand(map, x) >= 6, out c)) return;
            Vector2 d = SwellField.DirVector(map, false);
            d = (Quaternion.AngleAxis(Rand.Range(-50f, 50f), Vector3.forward) * new Vector3(d.x, d.y, 0f));
            var s = new Waterspout { pos = c.ToVector3Shifted(), vel = new Vector3(d.x, 0f, d.y) * 0.03f };
            s.totalTicks = s.ticksLeft = Rand.RangeInclusive(2500, 6000);
            spouts.Add(s);
            Messages.Message("A waterspout has formed over the sea.", new LookTargets(c, map), MessageTypeDefOf.NeutralEvent, true);
        }

        void TickSpouts()
        {
            for (int i = spouts.Count - 1; i >= 0; i--)
            {
                Waterspout s = spouts[i];
                s.ticksLeft--;
                if (Find.TickManager.TicksGame % 60 == 0)
                {
                    float a = Rand.Range(-25f, 25f);
                    s.vel = Quaternion.AngleAxis(a, Vector3.up) * s.vel;
                }
                s.pos += s.vel;
                IntVec3 c = s.Cell;
                if (!c.InBounds(map) || !Bands.InSea(map, c)) { spouts.RemoveAt(i); continue; }
                // Over land it collapses quickly.
                if (!Sea.IsSeaWater(c, map)) s.ticksLeft -= 15;
                if (s.ticksLeft <= 0) { spouts.RemoveAt(i); continue; }
                if (Find.TickManager.TicksGame % 20 != 0) continue;
                foreach (Thing t in GenRadial.RadialDistinctThingsAround(c, map, 1.5f, true))
                {
                    if (!t.Spawned) continue;
                    Pawn p = t as Pawn;
                    if (p != null)
                    {
                        if (Mover.IsFish(p) || p.Flying || Favor.Untouched(p) || LeviathanSea.IsPart(p)) continue;
                        IntVec3 fling = Mover.StepFor(new Vector2(Rand.Range(-1f, 1f), Rand.Range(-1f, 1f)));
                        Mover.TryShove(p, fling, Mover.IsVehicle(p) ? 1 : Rand.RangeInclusive(2, 4), true);
                        if (!Mover.IsVehicle(p) && !p.Dead && p.Spawned)
                        {
                            if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(90, null, false, true, false);
                            p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(1, 5), 0f, -1f, null));
                        }
                    }
                    else if (t.def.category == ThingCategory.Item && Rand.Chance(0.5f))
                        Mover.TryShove(t, Mover.StepFor(new Vector2(Rand.Range(-1f, 1f), Rand.Range(-1f, 1f))), Rand.RangeInclusive(2, 5), true);
                }
            }
        }

        // ---------------------------------------------------------------- drawing
        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map) return;
            try { EventDrawer.Draw(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing sea events: " + e, 81223003); }
        }
    }
}
