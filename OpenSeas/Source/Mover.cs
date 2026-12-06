// Moving things around on the water, safely. Boats and rafts (Vehicle Framework) are moved the way VF moves them
// itself: check every cell of the footprint is drivable and standable, set Position, Notify_Teleported, and resume
// the order they were following. Ships with decks (Vehicle Map Framework) carry their deck along on their own.
// Swimming animals: same, against their own path grid. Nothing on a deck map is ever touched.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class Mover
    {
        static bool resolved;
        static Type vehicleType;
        static FieldInfo patherF, peModeF;
        static MethodInfo vehicleRect, drivable, standable, startPath, stopDead, claimedByCell, getPosMgr;
        static PropertyInfo movingP, destP;
        static readonly List<Thing> pushable = new List<Thing>();
        static int pushableTick = -1;
        static Map pushableMap;

        static void Resolve()
        {
            if (resolved) return;
            resolved = true;
            vehicleType = AccessTools.TypeByName("Vehicles.VehiclePawn");
            peModeF = AccessTools.Field(typeof(Pawn_PathFollower), "peMode");
            if (vehicleType == null) return;
            patherF = AccessTools.Field(vehicleType, "vehiclePather");
            Type ext = AccessTools.TypeByName("Vehicles.Ext_Vehicles");
            Type gg = AccessTools.TypeByName("Vehicles.GenGridVehicles");
            if (ext != null)
            {
                vehicleRect = AccessTools.Method(ext, "VehicleRect", new[] { vehicleType, typeof(IntVec3), typeof(Rot4), typeof(bool) });
                drivable = AccessTools.Method(ext, "Drivable", new[] { vehicleType, typeof(IntVec3) });
            }
            if (gg != null) standable = AccessTools.Method(gg, "Standable", new[] { typeof(IntVec3), vehicleType, typeof(Map) });
            if (patherF != null)
            {
                Type pt = patherF.FieldType;
                movingP = AccessTools.Property(pt, "Moving");
                destP = AccessTools.Property(pt, "Destination");
                stopDead = AccessTools.Method(pt, "StopDead");
                startPath = AccessTools.Method(pt, "StartPath", new[] { typeof(LocalTargetInfo), typeof(PathEndMode), typeof(bool) });
            }
        }

        public static bool IsVehicle(Thing t)
        {
            Resolve();
            return t != null && vehicleType != null && vehicleType.IsInstanceOfType(t);
        }

        // Fish and other true sea creatures ride the swell: never pushed.
        public static bool IsFish(Pawn p)
        {
            if (p == null || p.def == null) return false;
            if (p.RaceProps == null || p.RaceProps.Humanlike) return false;
            return SeaLife.IsAquaticKind(p.kindDef);
        }

        // Things on open water that swells can move: boats and rafts, swimming (non-fish) animals.
        public static List<Thing> Pushable(Map map)
        {
            int tick = Find.TickManager.TicksGame;
            if (pushableTick == tick && pushableMap == map) return pushable;
            pushableTick = tick; pushableMap = map;
            pushable.Clear();
            var s = OpenSeasMod.Settings;
            bool seaMap = Sea.IsSeaMap(map);
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p == null || !p.Spawned || p.Map != map) continue;
                if (LeviathanSea.IsPart(p) || Favor.Untouched(p)) continue;
                if (IsVehicle(p))
                {
                    if (s.pushVehicles && Powers.IsWater(p.Position, map) && !GullVeh.IsGull(p)) pushable.Add(p);
                    continue;
                }
                if (!s.pushPawns || p.RaceProps == null || !(p.RaceProps.Animal || p.RaceProps.Humanlike) || p.Downed || p.Flying || IsFish(p)) continue;
                if (!Sea.IsOpenWater(p.Position, map) && (seaMap || !Powers.IsWater(p.Position, map))) continue;
                if (p.jobs != null && p.jobs.curDriver != null && p.jobs.curDriver.GetType().Name.Contains("BodyOffset")) continue;  // mid-boarding
                pushable.Add(p);
            }
            ItemDrift.AddDrifters(map, pushable);               // loose things out at sea
            return pushable;
        }

        // Per-30-tick chance a swell of intensity I moves this thing a cell.
        public static float SwellChance(Thing t, float I)
        {
            if (IsVehicle(t))
            {
                int area = 1;
                try { area = Math.Max(1, t.OccupiedRect().Area); } catch { }
                if (Moored((Pawn)t)) return 0f;
                return Mathf.Min(0.25f, 0.012f * I / Mathf.Sqrt(area / 4f + 0.25f));
            }
            Pawn p = t as Pawn;
            if (p == null) return 0f;
            float size = Mathf.Max(0.2f, p.BodySize);
            return Mathf.Min(0.4f, 0.03f * I / Mathf.Sqrt(size));
        }

        // A boat tied up next to land or another vessel stays put (keeps gangplanks and docks working).
        public static bool Moored(Pawn v)
        {
            Map map = v.Map;
            CellRect r;
            try { r = v.OccupiedRect().ExpandedBy(1); } catch { return false; }
            foreach (IntVec3 c in r.EdgeCells)
            {
                if (!c.InBounds(map)) continue;
                if (!Sea.IsSeaWater(c, map) && !map.terrainGrid.TerrainAt(c).IsWater) return true;
                List<Thing> list = map.thingGrid.ThingsListAtFast(c);
                for (int i = 0; i < list.Count; i++) if (list[i] != v && (IsVehicle(list[i]) || list[i].def.category == ThingCategory.Building)) return true;
            }
            return false;
        }

        public static IntVec3 StepFor(Vector2 d)
        {
            if (d.sqrMagnitude < 0.0001f) return IntVec3.Zero;
            d.Normalize();
            int x = Mathf.Abs(d.x) > 0.38f ? Math.Sign(d.x) : 0;
            int z = Mathf.Abs(d.y) > 0.38f ? Math.Sign(d.y) : 0;
            return new IntVec3(x, 0, z);
        }

        // Moves t up to `cells` steps along `step`, stopping at the first step it can't take. force: also when moored.
        public static bool TryShove(Thing t, IntVec3 step, int cells, bool force)
        {
            if (t == null || !t.Spawned || step == IntVec3.Zero || cells <= 0) return false;
            Map map = t.Map;
            if (Sea.IsDeckMap(map)) return false;
            // a ship is pushed as a slide (ShipPhysics.cs), not moved at once - except the slide itself committing a cell
            if (IsVehicle(t) && !ShipPhysics.Committing && ShipPhysics.Push((Pawn)t, step, cells, force)) return true;
            IntVec3 start = t.Position, to = start;
            for (int i = 0; i < cells; i++)
            {
                IntVec3 next = to + step;
                if (!CanStand(t, next, map)) break;
                to = next;
            }
            if (to == start) return false;
            try
            {
                if (IsVehicle(t)) return MoveVehicle((Pawn)t, to, force);
                Pawn p = t as Pawn;
                if (p != null) return MovePawn(p, to);
                t.Position = to;
                return true;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] could not move " + t + ": " + e.Message, t.thingIDNumber ^ 0x5ea); return false; }
        }

        static bool CanStand(Thing t, IntVec3 c, Map map)
        {
            if (!c.InBounds(map)) return false;
            if (IsVehicle(t)) return VehicleFits((Pawn)t, c, map);
            Pawn p = t as Pawn;
            if (p != null)
            {
                if (!map.pathing.For(p).pathGrid.Walkable(c)) return false;
                return !VehicleAt(c, map);
            }
            // Items: anywhere walkable that isn't under a hull; prefer staying on water while drifting.
            if (!map.pathing.Normal.pathGrid.Walkable(c)) return false;
            return !VehicleAt(c, map);
        }

        static bool VehicleAt(IntVec3 c, Map map)
        {
            List<Thing> list = map.thingGrid.ThingsListAtFast(c);
            for (int i = 0; i < list.Count; i++) if (IsVehicle(list[i])) return true;
            return false;
        }

        static bool VehicleFits(Pawn v, IntVec3 dest, Map map)
        {
            if (vehicleRect == null || drivable == null) return false;
            CellRect r = (CellRect)vehicleRect.Invoke(null, new object[] { v, dest, v.Rotation, false });
            // Hulls already overlapping this one (rammed into each other): a step away from such a hull is let through
            // its cells, so the two can come apart - before, every step still overlapped it, was refused, and counted
            // as a fresh collision, round and round.
            CellRect now = v.OccupiedRect();
            Vector2 away = new Vector2(dest.x - v.Position.x, dest.z - v.Position.z);
            bool afloat = ShipPhysics.Afloat(v);
            foreach (IntVec3 c in r)
            {
                if (!c.InBounds(map)) return false;
                List<Thing> list = map.thingGrid.ThingsListAtFast(c);
                for (int i = 0; i < list.Count; i++)
                {
                    Pawn other = list[i] as Pawn;
                    if (other == null || other == v || !IsVehicle(other)) continue;
                    if (!SeparatingFrom(v, other, now, away)) return false;                   // another hull is there
                }
                // A swimmer or a sea creature under the hull does not hold a ship (it used to: one fish anywhere under
                // a big warship stopped every shove and every charge, and the stop counted as running aground).
                // Nor do Vehicle Framework's own claims on cells, which stay put while two hulls lie in each other:
                // what stops a ship is another hull (above) or water this hull cannot lie in (its path grid).
                bool vfOk = (bool)drivable.Invoke(null, new object[] { v, c }) && (standable == null || (bool)standable.Invoke(null, new object[] { c, v, map }));
                if (vfOk) continue;
                if (afloat && PirateShips.CanStand(v, c))
                {
                    if (refusedTold.Add(v.def.defName))
                        Log.Message("[Open Seas] Vehicle Framework would not let " + v.LabelShort + " (" + v.def.defName + ") into " + c + " (drivable " + drivable.Invoke(null, new object[] { v, c }) + ", standable " + (standable == null ? "?" : standable.Invoke(null, new object[] { c, v, map }).ToString()) + ", " + c.GetTerrain(map).defName + "), though this hull can lie there and no other hull is on it: slid through.");
                    continue;
                }
                return false;
            }
            return true;
        }

        // The cells this hull would cover lying at dest (as Vehicle Framework counts them).
        public static CellRect HullRectAt(Pawn v, IntVec3 dest)
        {
            try { if (vehicleRect != null) return (CellRect)vehicleRect.Invoke(null, new object[] { v, dest, v.Rotation, false }); } catch { }
            return GenAdj.OccupiedRect(dest, v.Rotation, v.def.size);
        }

        static readonly HashSet<string> refusedTold = new HashSet<string>();

        static bool SeparatingFrom(Pawn v, Pawn other, CellRect now, Vector2 away)
        {
            Vector2 apart = new Vector2(v.DrawPos.x - other.DrawPos.x, v.DrawPos.z - other.DrawPos.z);
            if (Vector2.Dot(apart, away) <= 0f) return false;                 // not moving away from it
            if (now.Overlaps(other.OccupiedRect())) return true;
            // by the cells the two really cover as well: a hull lying at an angle covers other cells than its
            // upright rectangle, and the two can lie in each other without those rectangles meeting
            Map map = v.Map;
            foreach (IntVec3 c in HullRectAt(v, v.Position))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> list = map.thingGrid.ThingsListAtFast(c);
                for (int i = 0; i < list.Count; i++) if (list[i] == other) return true;
            }
            return false;
        }

        static bool MoveVehicle(Pawn v, IntVec3 to, bool force)
        {
            if (!force && Moored(v)) return false;
            object pather = patherF == null ? null : patherF.GetValue(v);
            bool wasMoving = false;
            LocalTargetInfo dst = LocalTargetInfo.Invalid;
            if (pather != null)
            {
                wasMoving = (bool)movingP.GetValue(pather, null) && v.Drafted;
                dst = (LocalTargetInfo)destP.GetValue(pather, null);
                stopDead.Invoke(pather, null);
            }
            v.Position = to;
            if (wasMoving && dst.IsValid && startPath != null)
            {
                v.Notify_Teleported(false, false);
                startPath.Invoke(pather, new object[] { dst, PathEndMode.OnCell, false });
            }
            else v.Notify_Teleported(!v.Drafted, false);
            return true;
        }

        // Puts a pawn on a cell directly (if it can stand there), keeping what it was doing.
        public static bool Teleport(Pawn p, IntVec3 to)
        {
            if (p == null || !p.Spawned || !to.InBounds(p.Map) || !CanStand(p, to, p.Map)) return false;
            return MovePawn(p, to);
        }

        static bool MovePawn(Pawn p, IntVec3 to)
        {
            bool moving = p.pather != null && p.pather.Moving;
            LocalTargetInfo dest = moving ? p.pather.Destination : LocalTargetInfo.Invalid;
            PathEndMode pe = PathEndMode.OnCell;
            if (moving && peModeF != null) pe = (PathEndMode)peModeF.GetValue(p.pather);
            if (p.pather != null) p.pather.StopDead();
            p.Position = to;
            p.Notify_Teleported(false, false);
            if (moving && dest.IsValid && p.pather != null) p.pather.StartPath(dest, pe);
            return true;
        }
    }
}
