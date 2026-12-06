// Planes take off from (and land on) ships' decks.
// Vehicle Framework's aircraft that need a runway (LaunchRestriction_Runway: a long strip of clear, flat ground ahead of
// them) could never launch from a ship: no deck is that long, and its edges are off the deck's little map. On a ship's
// deck the runway is waived - the ship is the carrier, steaming into the wind - so every plane can launch from any deck,
// and a deck can be picked to land on. Everything else still holds: a roof over it, damaged parts
// (LaunchRestriction_ComponentHealth), fuel, a pilot.
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace OpenSeas
{
    public static class CarrierLaunch
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            Type runway = AccessTools.TypeByName("Vehicles.LaunchRestriction_Runway");
            MethodInfo m = runway == null ? null : AccessTools.Method(runway, "CanStartProtocol");
            if (m == null) { notes.Add("planes from ships' decks: Vehicle Framework's runway check not found"); return; }
            h.Patch(m, null, new HarmonyMethod(typeof(CarrierLaunch), "Runway_Post"));
            notes.Add("planes take off from and land on ships' decks (no runway needed)");
        }

        // CanStartProtocol(VehiclePawn vehicle, Map map, IntVec3 cell, Rot4 rot)
        static void Runway_Post(Map __1, ref bool __result)
        {
            if (__result || __1 == null) return;
            try { if (Decks.IsDeck(__1)) __result = true; }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] planes from ships' decks: " + e.Message, 0x5A1B2C21); }
        }
    }
}
