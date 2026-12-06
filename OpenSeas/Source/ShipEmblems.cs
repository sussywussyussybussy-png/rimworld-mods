// Ships' emblems and the "Turn civil" button.
// The raft mod's rigs carry an emblem on their sails, picked from a list of emblem pictures. Every faction in the game
// is added to that list with its own sign (the icon in the faction list), and a rig always flies the emblem of the
// faction its ship sails for, in that faction's colour (a ship of the colony keeps the one chosen for it; until one
// is chosen it flies the colony's own sign). "Turn civil" sits next to "Turn pirate" on every ship. C# 5.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class ShipEmblems
    {
        const string Prefix = "Faction/";
        static FieldInfo emblemF, pathF, colorF;

        public static void Patch(Harmony h, List<string> notes)
        {
            Type props = AccessTools.TypeByName("MapVehiclesOcean.CompProperties_SailEmblem");
            Type comp = AccessTools.TypeByName("MapVehiclesOcean.CompSailEmblem");
            if (props != null && comp != null)
            {
                MethodInfo all = AccessTools.PropertyGetter(props, "AllEmblems");
                emblemF = AccessTools.Field(comp, "emblem");
                pathF = AccessTools.Field(comp, "texturePath");
                colorF = AccessTools.Field(comp, "color");
                MethodInfo draw = AccessTools.Method(comp, "PostDraw");
                if (all != null) h.Patch(all, null, new HarmonyMethod(typeof(ShipEmblems), "All_Post"));
                if (draw != null && emblemF != null && pathF != null) h.Patch(draw, new HarmonyMethod(typeof(ShipEmblems), "Draw_Pre"));
                notes.Add("rigs fly their faction's emblem");
            }
            Type withMap = AccessTools.TypeByName("VehicleMapFramework.VehiclePawnWithMap");
            MethodInfo gizmos = withMap == null ? null : AccessTools.Method(withMap, "GetGizmos");
            if (gizmos != null) { h.Patch(gizmos, null, new HarmonyMethod(typeof(ShipEmblems), "Gizmos_Post")); notes.Add("Turn civil"); }
            // Ships with no deck of their own (Alpha Vehicles - Age of Sail and the like) are plain Vehicle Framework
            // vehicles: VehiclePawnWithMap's own GetGizmos never runs for them, so Ram / Force ram go on VehiclePawn's.
            withMapT = withMap;
            Type veh = AccessTools.TypeByName("Vehicles.VehiclePawn");
            MethodInfo plain = veh == null ? null : AccessTools.Method(veh, "GetGizmos");
            if (plain != null && plain != gizmos)
            {
                try { h.Patch(plain, null, new HarmonyMethod(typeof(ShipEmblems), "PlainGizmos_Post")); notes.Add("Ram on deckless ships (" + plain.DeclaringType.Name + ".GetGizmos)"); }
                catch (Exception e) { Log.Warning("[Open Seas] ram button on deckless ships: " + e.Message); }
            }
            else notes.Add("Ram on deckless ships: not patched");
        }

        static Type withMapT;
        static IEnumerable<Gizmo> PlainGizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            if (__instance == null || !Mover.IsVehicle(__instance)) yield break;
            if (withMapT != null && withMapT.IsInstanceOfType(__instance)) yield break;      // gets them through its own GetGizmos
            foreach (Gizmo g in ShipPhysics.RamGizmosFor(__instance)) yield return g;
        }

        static void All_Post(Dictionary<string, Texture2D> __result)
        {
            if (__result == null || Find.FactionManager == null) return;
            try
            {
                foreach (Faction f in Find.FactionManager.AllFactionsListForReading)
                {
                    if (f == null || f.def == null) continue;
                    string key = Prefix + f.def.defName;
                    if (__result.ContainsKey(key)) continue;
                    Texture2D icon = f.def.FactionIcon;
                    if (icon != null) __result[key] = icon;
                }
            }
            catch { }
        }

        static void Draw_Pre(ThingComp __instance)
        {
            try
            {
                Thing rig = __instance.parent;
                if (rig == null || !rig.Spawned) return;
                Pawn ship = Decks.IsDeck(rig.Map) ? Decks.ShipOf(rig.Map) : null;
                Faction f = ship != null ? ship.Faction : rig.Faction;
                if (ship != null && ShipsWorld.Get != null)
                {
                    ShipRecord rec = ShipsWorld.Get.RecordOf(ship);
                    if (rec != null && rec.flag != null && !rec.flag.defeated && f != null && !f.IsPlayer) f = rec.flag;   // turned on the colony, under its own colours
                }
                if (f == null || f.def == null || f.def.FactionIcon == null) return;
                string path = pathF.GetValue(__instance) as string;
                string key = Prefix + f.def.defName;
                if (f.IsPlayer && !string.IsNullOrEmpty(path)) return;          // the colony's ships keep what was chosen for them
                if (path == key) return;
                pathF.SetValue(__instance, key);
                emblemF.SetValue(__instance, f.def.FactionIcon);
                if (colorF != null) colorF.SetValue(__instance, f.Color);
            }
            catch { }
        }

        static IEnumerable<Gizmo> Gizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            foreach (Gizmo g in ShipBrains.Gizmos(__instance)) yield return g;
        }
    }
}
