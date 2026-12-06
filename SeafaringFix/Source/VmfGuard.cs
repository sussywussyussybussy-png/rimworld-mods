// Seafaring Fix - one broken patch no longer takes the rest of Vehicle Map Framework's down with it.
// When a vehicle map first exists, the framework applies about 1,100 "dynamic" patches in a loop. In this mod list
// one of them (its colonist-bar patch, which clashes with another mod's) throws, and the exception leaves the loop:
// every patch after it in the list was never applied (the log said "Dynamic patches applied: 1060 Total: 1088").
// Those include patches the decks need to work - which ones depends on the order. Each step of the loop now catches
// its own failure, logs which patch class failed, and the loop goes on.
// C# 5; built into SeafaringFix.DeckWeapons.dll (see build.sh).
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace SeafaringFix.DeckWeapons
{
    public static class VmfGuard
    {
        static readonly HashSet<string> reported = new HashSet<string>();
        static int caught;

        public static void Patch(Harmony h, List<string> notes)
        {
            Type vh = AccessTools.TypeByName("VehicleMapFramework.VMF_HarmonyPatches.VMF_Harmony");
            if (vh == null) { notes.Add("framework patch guard: no framework"); return; }
            int n = 0;
            foreach (Type nested in vh.GetNestedTypes(BindingFlags.NonPublic | BindingFlags.Public))
                foreach (MethodInfo m in nested.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    if (!(m.Name.Contains("<PatchAllUncategorized>") || m.Name.Contains("<PatchCategory>"))) continue;
                    ParameterInfo[] ps = m.GetParameters();
                    if (ps.Length != 1 || ps[0].ParameterType != typeof(PatchClassProcessor) || m.ReturnType != typeof(void)) continue;
                    h.Patch(m, null, null, null, new HarmonyMethod(typeof(VmfGuard), "Step_Finalizer"));
                    n++;
                }
            notes.Add(n > 0 ? "framework patch guard: on (" + n + " loops)" : "framework patch guard: loops not found");
        }

        static Exception Step_Finalizer(Exception __exception, PatchClassProcessor __0)
        {
            if (__exception == null) return null;
            caught++;
            string name = "?";
            try { Type t = Traverse.Create(__0).Field("containerType").GetValue<Type>(); if (t != null) name = t.Name; } catch { }
            if (reported.Add(name))
            {
                Exception inner = __exception;
                while (inner.InnerException != null) inner = inner.InnerException;
                Log.Warning("[Seafaring Fix] Vehicle Map Framework could not apply its patch " + name + " (" + inner.GetType().Name + ": " + inner.Message
                    + "); its other patches are applied anyway (" + caught + " skipped so far).");
            }
            return null;
        }
    }
}
