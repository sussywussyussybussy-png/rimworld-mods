// Smooth sailing for every ship.
// Ocean Overhaul - Vehicles turns its own hulls smoothly through every angle (CompOV_SmoothTurn): a turn eases round
// over a while, and under way the hull steers along the path ahead, instead of Vehicle Framework snapping between eight
// facings. With Ocean Overhaul active, every other sea vehicle - Map Vehicles' hulls, Age of Sail's ships, rowboats,
// dinghies and the like - gets the same comp at startup, turning slower the longer it is (a raft or a dinghy brisk, a
// big hull ponderous, as its own hulls are: 80 ticks a quarter turn for its longship, 100 for its cruiser), and keeps
// to four facings as its own hulls do (the smooth turn draws every angle between).
// Open Seas then leaves their drawn angle to it (ShipHeading, ShipPhysics: OceanOverhaulShips.SteersOwnHeading) and
// takes their heading from the angle it shows (OceanOverhaulShips.ShownHeading).
// Without Ocean Overhaul nothing changes: ShipHeading keeps ships steady as before.
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    [StaticConstructorOnStartup]
    public static class SmoothSailing
    {
        public static int Added;

        static SmoothSailing()
        {
            try { Apply(); }
            catch (Exception e) { Log.Error("[Open Seas] smooth sailing for every ship: " + e); }
        }

        // a quarter turn takes longer the longer the hull: 30 ticks for a dinghy, about 85 for a 20-cell ship
        public static int TicksFor(ThingDef d)
        {
            int len = Math.Max(d.size.x, d.size.z);
            return Mathf.Clamp(Mathf.RoundToInt(20f + 3.2f * len), 25, 110);
        }

        static void Apply()
        {
            if (!OceanOverhaulShips.Active) return;
            Type propsT = GenTypes.GetTypeInAnyAssembly("OceanOverhaulVehicles.CompProperties_OV_SmoothTurn");
            Type vdefT = GenTypes.GetTypeInAnyAssembly("Vehicles.VehicleDef");
            if (propsT == null || vdefT == null) { Log.Warning("[Open Seas] smooth sailing for every ship: Ocean Overhaul's smooth turn or Vehicle Framework's VehicleDef not found."); return; }
            FieldInfo typeF = AccessTools.Field(vdefT, "type");
            FieldInfo propsF = AccessTools.Field(vdefT, "properties");
            FieldInfo cacheF = AccessTools.Field(vdefT, "cachedComps");
            FieldInfo ticksF = AccessTools.Field(propsT, "ticksPerQuarterTurn");
            FieldInfo diagF = propsF == null ? null : AccessTools.Field(propsF.FieldType, "diagonalRotation");
            if (typeF == null || ticksF == null) { Log.Warning("[Open Seas] smooth sailing for every ship: fields not found (Vehicle Framework or Ocean Overhaul changed)."); return; }
            var names = new List<string>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (d == null || !vdefT.IsInstanceOfType(d)) continue;
                try
                {
                    object t = typeF.GetValue(d);
                    if (t == null || t.ToString() != "Sea") continue;
                    if (d.comps == null) d.comps = new List<CompProperties>();
                    bool has = false;
                    foreach (CompProperties c in d.comps) if (c != null && propsT.IsInstanceOfType(c)) { has = true; break; }
                    if (has) continue;
                    CompProperties cp = (CompProperties)Activator.CreateInstance(propsT);
                    ticksF.SetValue(cp, TicksFor(d));
                    try { cp.ResolveReferences(d); } catch { }
                    d.comps.Add(cp);
                    // Vehicle Framework keeps its own sorted copy of the comps
                    object cache = cacheF == null ? null : cacheF.GetValue(d);
                    if (cache != null)
                    {
                        MethodInfo add = AccessTools.Method(cache.GetType(), "Add", new[] { typeof(CompProperties) });
                        if (add != null) add.Invoke(cache, new object[] { cp });
                    }
                    object vp = propsF == null ? null : propsF.GetValue(d);
                    if (vp != null && diagF != null) diagF.SetValue(vp, false);
                    names.Add(d.defName);
                }
                catch (Exception e) { Log.Warning("[Open Seas] smooth sailing for " + d.defName + ": " + e.Message); }
            }
            Added = names.Count;
            Log.Message("[Open Seas] smooth sailing (Ocean Overhaul's turn) for every ship: " + names.Count + " more hulls" + (names.Count > 0 ? " (" + string.Join(", ", names.ToArray()) + ")" : "") + ".");
        }

        // Under way with no path to read. Its turn steers a hull along Vehicle Framework's path ahead of it; a ship moving
        // with none there (it happens: the raft under oars logged moving cell to cell with no path) it gave up steering
        // after a moment, and the hull sailed on at its plain north, east, south or west facing, crabbing along a diagonal
        // (the user, 11 Dec: "sometimes a ship doesnt rotate appropriately"). Then the course it is actually making - from
        // a few cells back to the cell it is moving into - is steered instead. While its turn steers by the path itself,
        // nothing here changes it; stopped, it settles back to its facing as before.
        static FieldInfo stateF, lostF, patherF, nextF;
        static PropertyInfo steeringP, movingP;
        static MethodInfo steerM;
        const int CourseCells = 3, CourseTicks = 900;
        class Course { public readonly IntVec3[] cells = new IntVec3[CourseCells]; public readonly int[] at = new int[CourseCells]; public int n; public IntVec3 last; }
        static readonly Dictionary<int, Course> courses = new Dictionary<int, Course>();

        public static void Patch(Harmony h, List<string> notes)
        {
            if (!OceanOverhaulShips.Active) return;
            Type compT = GenTypes.GetTypeInAnyAssembly("OceanOverhaulVehicles.CompOV_SmoothTurn");
            stateF = compT == null ? null : AccessTools.Field(compT, "state");
            Type st = stateF == null ? null : stateF.FieldType;
            if (st != null)
            {
                lostF = AccessTools.Field(st, "lost");
                steeringP = AccessTools.Property(st, "Steering");
                steerM = AccessTools.Method(st, "Steer", new[] { typeof(float) });
            }
            MethodInfo tick = compT == null ? null : AccessTools.Method(compT, "CompTick");
            if (tick == null || lostF == null || steeringP == null || steerM == null)
            { notes.Add("ships under way with no path: Ocean Overhaul's turn changed, left as it is"); return; }
            h.Patch(tick, null, new HarmonyMethod(typeof(SmoothSailing), "Tick_Post"));
            notes.Add("ships under way with no path steer by their course");
        }

        static void Tick_Post(ThingComp __instance)
        {
            try
            {
                Pawn v = __instance.parent as Pawn;
                if (v == null || !v.Spawned) return;
                int now = Find.TickManager.TicksGame;
                Course c;
                if (!courses.TryGetValue(v.thingIDNumber, out c)) { c = new Course(); c.last = v.Position; courses[v.thingIDNumber] = c; }
                if (v.Position != c.last)
                {
                    for (int i = CourseCells - 1; i > 0; i--) { c.cells[i] = c.cells[i - 1]; c.at[i] = c.at[i - 1]; }
                    c.cells[0] = c.last; c.at[0] = now; if (c.n < CourseCells) c.n++;
                    c.last = v.Position;
                }
                if (patherF == null) { patherF = AccessTools.Field(v.GetType(), "vehiclePather"); if (patherF == null) return; }
                object pather = patherF.GetValue(v);
                if (pather == null) return;
                if (movingP == null) { movingP = AccessTools.Property(pather.GetType(), "Moving"); nextF = AccessTools.Field(pather.GetType(), "nextCell"); if (movingP == null) return; }
                if (!(bool)movingP.GetValue(pather, null)) return;
                object state = stateF.GetValue(__instance);
                if (state == null) return;
                if ((bool)steeringP.GetValue(state, null) && (int)lostF.GetValue(state) == 0) return;   // steering by its path
                // from the oldest of the last few cells left (lately) to the cell it is moving into
                IntVec3 to = v.Position;
                if (nextF != null)
                {
                    IntVec3 nx = (IntVec3)nextF.GetValue(pather);
                    if (nx.IsValid && nx != to && (nx - to).LengthHorizontalSquared <= 2) to = nx;
                }
                IntVec3 from = IntVec3.Invalid;
                for (int i = 0; i < c.n; i++) if (now - c.at[i] <= CourseTicks) from = c.cells[i];
                if (!from.IsValid) return;
                int dx = to.x - from.x, dz = to.z - from.z;
                if (dx * dx + dz * dz < 2) return;
                float heading = (float)(Math.Atan2(dx, dz) * 180.0 / Math.PI);
                if (heading < 0f) heading += 360f;
                steerM.Invoke(state, new object[] { heading });
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] steering a ship by its course: " + e.Message, 0x5E7C0A51); }
        }
    }
}
