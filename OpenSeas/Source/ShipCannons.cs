// Ocean Overhaul - Vehicles' long iron gun and bronze carronade on any ship's deck. Its deck guns are built only on the
// cannon pads its own hulls list (CompProperties_OV_DeckPlate: the carrack's and the cog's sides), so on a Map Vehicles
// hull, a raft or any other Vehicle Map Framework ship they could not be placed at all (the user, 11 Dec: "have the
// long iron gun and bronze carronade work on vehicle map ships"). On a ship with no pads of Ocean Overhaul's, these two
// go anywhere on the deck, so long as the gunner's spot beside them is open deck (its own rule, kept). Its hulls keep
// their pads. Manning, refuelling from deck stockpiles and firing are its own and need no pad. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class ShipCannons
    {
        static readonly HashSet<string> Guns = new HashSet<string> { "OV_LongIronGun", "OV_Carronade" };
        static Type plateT;
        static MethodInfo gunnerM, turnTextM;

        public static void Patch(Harmony h, List<string> notes)
        {
            Type pw = AccessTools.TypeByName("OceanOverhaulVehicles.PlaceWorker_OV_DeckGun");
            if (pw == null) return;                          // Ocean Overhaul - Vehicles (with Vehicle Map Framework) not active
            plateT = AccessTools.TypeByName("OceanOverhaulVehicles.CompProperties_OV_DeckPlate");
            gunnerM = AccessTools.Method(pw, "GunnerOnDeck", new[] { typeof(ThingDef), typeof(IntVec3), typeof(Rot4), typeof(Map) });
            Type text = AccessTools.TypeByName("OceanOverhaulVehicles.CruiserText");
            turnTextM = text == null ? null : AccessTools.Method(text, "DeckGunTurn");
            MethodInfo allows = AccessTools.Method(pw, "AllowsPlacing");
            if (allows == null || plateT == null) { notes.Add("ship cannons on any deck: Ocean Overhaul's deck gun placing changed, left as it is"); return; }
            h.Patch(allows, null, new HarmonyMethod(typeof(ShipCannons), "Allows_Post"));
            notes.Add("long iron gun and bronze carronade on any ship's deck");
        }

        static void Allows_Post(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, ref AcceptanceReport __result)
        {
            try
            {
                if (__result.Accepted || checkingDef == null || !Guns.Contains(checkingDef.defName)) return;
                if (map == null || !Decks.IsDeck(map)) return;
                Pawn ship = Decks.ShipOf(map);
                if (ship == null || HasPads(ship.def)) return;      // its own hulls: their pads, as it says
                ThingDef def = checkingDef as ThingDef;
                bool gunner = gunnerM == null || def == null || (bool)gunnerM.Invoke(null, new object[] { def, loc, rot, map });
                if (gunner) { __result = AcceptanceReport.WasAccepted; return; }
                string why = null;
                try { if (turnTextM != null) why = turnTextM.Invoke(null, null) as string; } catch { }
                __result = new AcceptanceReport(why ?? "Turn it so its gunner stands on the open deck beside it.");
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] placing a ship cannon: " + e.Message, 0x5C4A2B71); }
        }

        static bool HasPads(ThingDef d)
        {
            if (d == null || d.comps == null) return false;
            for (int i = 0; i < d.comps.Count; i++) if (d.comps[i] != null && plateT.IsInstanceOfType(d.comps[i])) return true;
            return false;
        }
    }
}
