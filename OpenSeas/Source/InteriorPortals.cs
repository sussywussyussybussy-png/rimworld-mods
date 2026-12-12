// Vehicle Interior Framework puts its portal (CompSimplePortal) on every vehicle, so a vehicle can be given an
// interior map to walk into. A ship of Vehicle Map Framework already has one - its deck - and its portal is never
// linked to anything: right-clicking the ship offered only "Cannot enter raft: The other side has not been
// initialized.", greyed out, in place of anything useful (the user, 11 Dec). For a ship with a deck whose portal leads
// nowhere, that option is not offered. A portal that does lead somewhere is left alone. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace OpenSeas
{
    public static class InteriorPortals
    {
        static PropertyInfo otherSideP;

        public static void Patch(Harmony h, List<string> notes)
        {
            Type prov = AccessTools.TypeByName("SimplePortalLib.LoaderToil.Minified_FloatMenuProvider");
            if (prov == null) return;                       // Vehicle Interior Framework not active
            int n = 0;
            foreach (MethodInfo m in AccessTools.GetDeclaredMethods(prov))
            {
                if (m.Name != "OptionFor" || m.ReturnType != typeof(FloatMenuOption)) continue;
                ParameterInfo[] ps = m.GetParameters();
                if (ps.Length < 1 || ps[0].ParameterType != typeof(Thing)) continue;
                h.Patch(m, new HarmonyMethod(typeof(InteriorPortals), "OptionFor_Pre"));
                n++;
            }
            notes.Add(n > 0 ? "ships' decks: no dead Vehicle Interior Framework portal to enter" : "ships' decks: Vehicle Interior Framework's portal menu not found");
        }

        static bool OptionFor_Pre(Thing __0, ref FloatMenuOption __result)
        {
            try
            {
                if (!DeadPortalOnDeckShip(__0)) return true;
                __result = null;
                return false;
            }
            catch { return true; }
        }

        static bool DeadPortalOnDeckShip(Thing t)
        {
            Pawn ship = t as Pawn;
            if (ship == null || !ship.Spawned || Decks.DeckOf(ship) == null) return false;
            List<ThingComp> comps = ship.AllComps;
            for (int i = 0; i < comps.Count; i++)
            {
                ThingComp c = comps[i];
                if (c == null || c.GetType().Name != "CompSimplePortal") continue;
                if (otherSideP == null) otherSideP = AccessTools.Property(c.GetType(), "OtherSide");
                return otherSideP == null || otherSideP.GetValue(c, null) == null;
            }
            return false;
        }
    }
}
