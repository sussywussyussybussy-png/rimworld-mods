// Seafaring Fix - a pawn on a ship's deck aims from the sea.
// Every ability, gun and spell aims from its caster's tile and map. On a ship that is the deck: its own small map,
// numbered from its corner, drawn over the sea. So every aiming preview (area outlines, range rings, casting circles,
// the label at the cursor) was drawn near the far corner of the sea map, and every target was judged against the
// deck map - the deck and the water beside it came out "not selectable".
// While anything is being aimed by a pawn on a deck (and the deck itself is not the map being viewed), the targeter's
// update, drawing and click handling run with that pawn standing - virtually, through Vehicle Map Framework's own
// VirtualTeleporter - on the sea at its exact spot; afterwards it is back on its deck, whatever happened.
// C# 5; built into SeafaringFix.DeckWeapons.dll (see build.sh).
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SeafaringFix.DeckWeapons
{
    public static class DeckAiming
    {
        static Type teleporter;
        static FieldInfo casterF, sourceF;
        static int depth;

        public static void Patch(Harmony h, List<string> notes)
        {
            teleporter = AccessTools.TypeByName("VehicleMapFramework.VirtualTeleporter");
            casterF = AccessTools.Field(typeof(Targeter), "caster");
            sourceF = AccessTools.Field(typeof(Targeter), "targetingSource");
            // Retired: swapping the caster onto the sea for the targeter's calls raced the game's threaded pawn
            // drawing (the caster was drawn off the deck while aiming) and the click ordered the cast for a pawn "on the
            // sea", refused once it was back on its deck. Open Seas (DeckAim.cs) now gives deck casters their deck's
            // own cell under the cursor instead.
            notes.Add("deck aiming: handed to Open Seas");
            return;
#pragma warning disable 0162
            if (teleporter == null || !Vmf.Ready) { notes.Add("deck aiming: off"); return; }
            int n = 0;
            foreach (string name in new[] { "TargeterUpdate", "TargeterOnGUI", "ProcessInputEvents" })
            {
                MethodInfo m = AccessTools.Method(typeof(Targeter), name);
                if (m == null) continue;
                h.Patch(m, new HarmonyMethod(typeof(DeckAiming), "Pre") { priority = Priority.First }, null, null,
                    new HarmonyMethod(typeof(DeckAiming), "Fin"));
                n++;
            }
            notes.Add("pawns on decks aim from the sea (" + n + " hooks)");
        }

        static Pawn Caster(Targeter t)
        {
            Pawn p = null;
            try { p = casterF == null ? null : casterF.GetValue(t) as Pawn; } catch { }
            if (p == null)
            {
                try { ITargetingSource s = sourceF == null ? null : sourceF.GetValue(t) as ITargetingSource; if (s != null) p = s.CasterPawn; } catch { }
            }
            if (p == null) p = Find.Selector.SingleSelectedThing as Pawn;
            return p;
        }

        static void Pre(Targeter __instance, out object __state)
        {
            __state = null;
            if (depth > 0) return;
            try
            {
                if (__instance == null || !__instance.IsTargeting) return;
                Pawn p = Caster(__instance);
                if (p == null || !p.Spawned || !Vmf.IsDeck(p.Map)) return;
                Pawn ship = Vmf.VehicleOf(p.Map);
                if (ship == null || !ship.Spawned || ship.Map == null) return;
                int vi = -1;
                try { vi = Vmf.MapIndex; } catch { }
                if (vi >= 0 && vi < Find.Maps.Count && Find.Maps[vi] == p.Map) return;      // the deck itself is being viewed
                IntVec3 sea = Vmf.PosOnBase(p);
                if (!sea.InBounds(ship.Map)) return;
                __state = Activator.CreateInstance(teleporter, new object[] { p, ship.Map, (IntVec3?)sea, false });
                depth++;
            }
            catch (Exception e) { __state = null; Log.ErrorOnce("[Seafaring Fix] deck aiming: " + e.Message, 0x5eab1a70); }
        }

        static Exception Fin(Exception __exception, object __state)
        {
            if (__state != null)
            {
                depth--;
                try { ((IDisposable)__state).Dispose(); }
                catch (Exception e) { Log.ErrorOnce("[Seafaring Fix] deck aiming restore: " + e.Message, 0x5eab1a71); }
            }
            return __exception;
        }
    }
}
