// FISH IN A TANK ARE ONLY SEEN SWIMMING (round 1271). The stacks kept in a fish tank or a show tank (BarProgress.TankDefs)
// are not drawn lying on it, and their count label is not drawn either: what is in a tank is shown only by the fish
// swimming in it (BarMap.DrawTankFish). Prefixes on Thing/ThingWithComps Print, DynamicDrawPhaseAt and DrawGUIOverlay
// skip any item standing on a tank. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace OpenSeas
{
    [StaticConstructorOnStartup]
    public static class TankHide
    {
        static TankHide()
        {
            var h = new Harmony("local.openseas.tankhide");
            Type[] on = { typeof(Thing), typeof(ThingWithComps) };
            string[] names = { "Print", "DynamicDrawPhaseAt", "DrawGUIOverlay" };
            int n = 0;
            for (int i = 0; i < on.Length; i++)
                for (int k = 0; k < names.Length; k++)
                {
                    try
                    {
                        MethodInfo m = AccessTools.DeclaredMethod(on[i], names[k]);
                        if (m == null || m.IsAbstract) continue;
                        h.Patch(m, new HarmonyMethod(typeof(TankHide), "Skip_Pre"));
                        n++;
                    }
                    catch (Exception e) { Log.Warning("[Open Seas] tank stacks: " + on[i].Name + "." + names[k] + " NOT patched: " + e.Message); }
                }
            if (n == 0) Log.Warning("[Open Seas] tank stacks: nothing to patch; the fish kept in tanks are drawn on them as well.");
        }

        static HashSet<ThingDef> tanks;

        // true when this item stands on a fish tank or a show tank
        public static bool OnTank(Thing t)
        {
            if (t == null || t.def == null || t.def.category != ThingCategory.Item || !t.Spawned) return false;
            if (tanks == null) tanks = new HashSet<ThingDef>(BarProgress.TankDefs());
            if (tanks.Count == 0) return false;
            Building b = t.Map.edificeGrid[t.Position];
            return b != null && tanks.Contains(b.def);
        }

        static bool Skip_Pre(Thing __instance)
        {
            try { return !OnTank(__instance); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] tank stacks: " + e, 81224491); return true; }
        }
    }
}
