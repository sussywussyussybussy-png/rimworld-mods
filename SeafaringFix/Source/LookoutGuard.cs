// Seafaring Fix - a lookout on a crow's nest that has lost its mast no longer breaks drawing.
// Ocean Expansion's lookout job places the pawn up in the nest by asking the nest's mast (its "parent thing") which way
// it faces. A nest whose mast link is empty (a ship fitted out or rebuilt at sea) made that throw every frame, for every
// draw and every click on the map - thousands of errors, and As Above, So Below shut its rendering down because of it.
// With no mast to ask, the lookout now simply stands on the nest's cell.
// C# 5; built into SeafaringFix.DeckWeapons.dll (see build.sh).
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SeafaringFix.DeckWeapons
{
    public static class LookoutGuard
    {
        static Type childT;
        static FieldInfo parentF;
        static readonly HashSet<int> told = new HashSet<int>();

        public static void Patch(Harmony h, List<string> notes)
        {
            Type jd = AccessTools.TypeByName("MapVehiclesOcean.JobDriver_Lookout");
            childT = AccessTools.TypeByName("VehicleMapFramework.CompAdditionalGraphicsChild") ?? AccessTools.TypeByName("CompAdditionalGraphicsChild");
            if (jd == null || childT == null) { notes.Add("lookout guard: not needed"); return; }
            parentF = AccessTools.Field(childT, "parentThing");
            MethodInfo m = AccessTools.PropertyGetter(jd, "ForcedBodyOffset");
            if (m == null || parentF == null) { notes.Add("lookout guard: not found"); return; }
            h.Patch(m, new HarmonyMethod(typeof(LookoutGuard), "Offset_Pre"));
            notes.Add("lookout guard: on");
        }

        static bool Offset_Pre(JobDriver __instance, ref Vector3 __result)
        {
            try
            {
                Job job = __instance.job;
                ThingWithComps nest = job == null ? null : job.targetA.Thing as ThingWithComps;
                object comp = null;
                if (nest != null)
                {
                    List<ThingComp> comps = nest.AllComps;
                    for (int i = 0; i < comps.Count; i++) if (childT.IsInstanceOfType(comps[i])) { comp = comps[i]; break; }
                }
                if (comp != null && parentF.GetValue(comp) != null) return true;    // a proper nest on its mast: the mod's own way
                __result = Vector3.zero;
                if (nest != null && told.Add(nest.thingIDNumber))
                    Log.Message("[Seafaring Fix] " + nest.LabelShort + " has no mast to hang from: its lookout stands on the deck instead.");
                return false;
            }
            catch { __result = Vector3.zero; return false; }
        }
    }
}
