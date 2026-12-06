// Ships hold a steady heading instead of wagging and spinning.
// Vehicle Map Framework turns a ship's drawn hull toward the step between its next two path cells. A grid path that is
// not straight or exactly diagonal alternates its steps (north, north-east, north, ...), so the aim flipped by 45
// degrees every cell and the hull wagged. And it only rewrote the hull's drawn offset while still turning: when
// Vehicle Framework snapped the ship's 8-way facing afterwards, the stale offset added to it - a sudden extra turn.
// Here: the aim looks several cells down the path (further for longer hulls), the last steady heading is kept when
// the path runs out instead of snapping to the nearest 45 degrees, and the drawn offset is kept current every tick.
// Not for ships Ocean Overhaul turns smoothly (OceanOverhaulShips.SteersOwnHeading) - with it active, that is every
// ship (SmoothSailing.cs).
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class ShipHeading
    {
        static PropertyInfo vehicleP, fullRotP, nodesLeftP;
        static FieldInfo tweenedF, patherF, curPathF, transformF, rotF;
        static MethodInfo peekM;
        static PropertyInfo asAngleP, movingP;
        static FieldInfo endRotF;
        static readonly Dictionary<int, float> held = new Dictionary<int, float>();
        const bool ClampOn = false;

        public static void Patch(Harmony h, List<string> notes)
        {
            Type tw = AccessTools.TypeByName("VehicleMapFramework.CompVehicleRotationTweener");
            Type veh = AccessTools.TypeByName("Vehicles.VehiclePawn");
            Type pf = AccessTools.TypeByName("Vehicles.VehiclePathFollower");
            if (tw == null || veh == null || pf == null) { notes.Add("ship heading: framework not found"); return; }
            vehicleP = AccessTools.Property(tw, "Vehicle");
            tweenedF = AccessTools.Field(tw, "tweenedAngle");
            fullRotP = AccessTools.Property(veh, "FullRotation");
            patherF = AccessTools.Field(veh, "vehiclePather");
            curPathF = AccessTools.Field(pf, "curPath");
            transformF = AccessTools.Field(veh, "transform");
            rotF = transformF == null ? null : AccessTools.Field(transformF.FieldType, "rotation");
            MethodInfo target = AccessTools.PropertyGetter(tw, "TargetAngle");
            MethodInfo tick = AccessTools.Method(tw, "CompTick");
            if (target != null) h.Patch(target, null, new HarmonyMethod(typeof(ShipHeading), "Target_Post"));
            if (tick != null && tweenedF != null && rotF != null) h.Patch(tick, null, new HarmonyMethod(typeof(ShipHeading), "Tick_Post"));
            endRotF = AccessTools.Field(pf, "endRot");
            MethodInfo arrived = AccessTools.Method(pf, "PatherArrived");
            if (arrived != null && endRotF != null) h.Patch(arrived, new HarmonyMethod(typeof(ShipHeading), "Arrived_Pre"));
            notes.Add("ships hold a steady heading" + (ClampOn ? "" : " (60-degree clamp off for testing)"));
        }

        // Where her path runs a few cells ahead of her (a bearing, 0 = north), and how many cells of it are left. False
        // when she has no path. ShipPhysics slows a ship whose bow is well off it (she is coming round).
        static FieldInfo caPatherF, caPathF;
        static PropertyInfo caLeftP;
        static MethodInfo caPeekM;
        public static bool CourseAhead(Pawn v, out float angle, out int left)
        {
            angle = 0f; left = 0;
            if (v == null) return false;
            if (caPatherF == null) caPatherF = AccessTools.Field(v.GetType(), "vehiclePather");
            object pather = caPatherF == null ? null : caPatherF.GetValue(v);
            if (pather == null) return false;
            if (caPathF == null) caPathF = AccessTools.Field(pather.GetType(), "curPath");
            object path = caPathF == null ? null : caPathF.GetValue(pather);
            if (path == null) return false;
            if (caLeftP == null) caLeftP = AccessTools.Property(path.GetType(), "NodesLeft");
            if (caPeekM == null) caPeekM = AccessTools.Method(path.GetType(), "Peek", new[] { typeof(int) });
            if (caLeftP == null || caPeekM == null) return false;
            left = (int)caLeftP.GetValue(path, null);
            if (left < 2) return false;
            int ahead = Mathf.Clamp(2 + Mathf.Max(v.def.size.x, v.def.size.z) / 3, 1, left - 1);
            IntVec3 d = (IntVec3)caPeekM.Invoke(path, new object[] { ahead }) - v.Position;
            if (d.x == 0 && d.z == 0) return false;
            angle = d.AngleFlat;
            return true;
        }

        // The angle the hull is drawn at (its 8-way facing plus the turn the tweener has added), 0 = north; NaN if unknown.
        public static float DrawnAngle(Pawn v)
        {
            try
            {
                if (fullRotP == null || v == null) return float.NaN;
                float a = AngleOf(v);
                object tr = transformF == null ? null : transformF.GetValue(v);
                if (tr != null && rotF != null) a += Convert.ToSingle(rotF.GetValue(tr));
                return a;
            }
            catch (Exception) { return float.NaN; }
        }

        // Her eight-way facing alone, as an angle; NaN if unknown.
        public static float Facing(Pawn v)
        {
            try { return fullRotP == null || v == null ? float.NaN : AngleOf(v); } catch (Exception) { return float.NaN; }
        }

        static float AngleOf(Pawn v)
        {
            object r = fullRotP.GetValue(v, null);
            if (asAngleP == null) asAngleP = r.GetType().GetProperty("AsAngle");
            return (float)asAngleP.GetValue(r, null);
        }

        static void Target_Post(object __instance, ref float __result)
        {
            try
            {
                Pawn v = vehicleP.GetValue(__instance, null) as Pawn;
                if (v == null || !v.Spawned || OceanOverhaulShips.SteersOwnHeading(v)) return;
                object pather = patherF.GetValue(v);
                object path = pather == null ? null : curPathF.GetValue(pather);
                int left = 0;
                if (path != null)
                {
                    if (nodesLeftP == null) nodesLeftP = AccessTools.Property(path.GetType(), "NodesLeft");
                    if (peekM == null) peekM = AccessTools.Method(path.GetType(), "Peek", new[] { typeof(int) });
                    if (nodesLeftP != null) left = (int)nodesLeftP.GetValue(path, null);
                }
                float h;
                if (left > 2 && peekM != null)
                {
                    // aim at a cell well down the path, not at the next step
                    int ahead = Mathf.Clamp(3 + Mathf.Max(v.def.size.x, v.def.size.z) / 2, 3, left - 1);
                    IntVec3 p = (IntVec3)peekM.Invoke(path, new object[] { ahead });
                    IntVec3 d = p - v.Position;
                    if (d.x == 0 && d.z == 0) return;
                    float a = d.AngleFlat;
                    // no more than 60 degrees off the hull's own facing (the framework's footprint): never a spin
                    // DEBUG baseline: the 60-degree clamp is off (prime suspect for stern-first travel)
                    if (ClampOn)
                    {
                        float own = AngleOf(v);
                        float off = Mathf.DeltaAngle(own, a);
                        if (Mathf.Abs(off) > 60f) a = own + Mathf.Sign(off) * 60f;
                    }
                    held[v.thingIDNumber] = a;
                    __result = a;
                    return;
                }
                // path running out or none: keep the last steady heading. Under way (the last cells of a route - a ram
                // going in) it is kept whatever the framework wants, so a ship never swings round for its arrival
                // facing; stopped, while it is close to the facing.
                bool under = false;
                try { if (pather != null) { if (movingP == null) movingP = AccessTools.Property(pather.GetType(), "Moving"); under = movingP != null && (bool)movingP.GetValue(pather, null); } } catch { }
                if (held.TryGetValue(v.thingIDNumber, out h) && (under || Mathf.Abs(Mathf.DeltaAngle(h, __result)) < 35f)) __result = h;
                else held.Remove(v.thingIDNumber);
            }
            catch { }
        }

        // Arriving, the framework turns the ship to the facing picked for the destination. For the colony's ships at sea
        // only if that is near where it already points (within 60 degrees): no about-face at the end of a run.
        static object invalidRot;
        static void Arrived_Pre(object __instance)
        {
            try
            {
                object endRot = endRotF.GetValue(__instance);
                if (endRot == null) return;
                PropertyInfo valid = endRot.GetType().GetProperty("IsValid");
                if (valid == null || !(bool)valid.GetValue(endRot, null)) return;
                FieldInfo vf = AccessTools.Field(__instance.GetType(), "vehicle");
                Pawn v = vf == null ? null : vf.GetValue(__instance) as Pawn;
                if (v == null || v.Faction != RimWorld.Faction.OfPlayer || !v.Spawned || !Sea.IsSeaWater(v.Position, v.Map)) return;
                float want = (float)endRot.GetType().GetProperty("AsAngle").GetValue(endRot, null);
                if (Mathf.Abs(Mathf.DeltaAngle(want, AngleOf(v))) <= 60f) return;
                if (invalidRot == null) invalidRot = AccessTools.Property(endRot.GetType(), "Invalid").GetValue(null, null);
                endRotF.SetValue(__instance, invalidRot);
            }
            catch { }
        }

        // keep the drawn offset matched to the current facing every tick (the framework only did so while turning)
        static void Tick_Post(object __instance)
        {
            try
            {
                Pawn v = vehicleP.GetValue(__instance, null) as Pawn;
                if (v == null || !v.Spawned || OceanOverhaulShips.SteersOwnHeading(v)) return;
                object tr = transformF.GetValue(v);
                if (tr == null) return;
                float tweened = (float)tweenedF.GetValue(__instance);
                float fly;
                if (RocWorld.FlyingHeading(v, out fly)) { tweened = fly; tweenedF.SetValue(__instance, fly); }       // a storm gull in the air: her deck turns with her
                rotF.SetValue(tr, Mathf.DeltaAngle(AngleOf(v), tweened));
            }
            catch { }
        }
    }
}
