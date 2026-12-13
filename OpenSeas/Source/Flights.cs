// Every jump, leap, skip and teleport at sea goes where it was aimed - for every mod, not ability by ability.
// A ship's deck is its own small map with its own grid, drawn over the sea. Whatever an ability does with its target
// cell, it does it in the frame of some map: a deck cell read as a sea cell (or the other way round) sent pawns to the
// wrong corner of the sea, or off the map altogether (the user, 13 Dec: Power Leap from a raft to a ship).
// So the target is not trusted at all. When the player aims anything where a deck is involved (the caster stands on
// a deck, or the cursor is over one), the spot of the sea under the cursor is remembered for that caster, with the
// order the click gave. Then, while that order runs:
//  - any pawn flyer (vanilla jumps, jump packs, every mod's leap or jump ability) made for the caster, or for the
//    order's target, flies on the sea from where the pawn really stands to that spot; Decks.Respawn_Post sets it down
//    on the deck there, if there is one;
//  - any teleport of the caster or the order's target (Notify_Teleported, or a despawn and spawn) puts the pawn at
//    that spot: on the deck there, or on the sea.
// And whatever the aim: a flyer whose landing cell is off its map lands where it started (no pawn leaves the map).
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class Flights
    {
        class Aim
        {
            public Pawn caster; public Verb verb; public Job job; public int tick;
            public Map root; public IntVec3 sea; public Map deck; public IntVec3 deckCell;
            public Vector3 casterSea;
        }
        class Pending { public Aim aim; public Vector3 start; }

        static readonly Dictionary<Pawn, Aim> aims = new Dictionary<Pawn, Aim>();
        static readonly Dictionary<Pawn, Pending> flying = new Dictionary<Pawn, Pending>();
        static FieldInfo sourceF, startVecF, destCellF, distF;
        static bool moving;
        const int AimTicks = 2500;

        public static void Patch(Harmony h, List<string> notes)
        {
            if (!Decks.Ready) return;
            sourceF = AccessTools.Field(typeof(Targeter), "targetingSource");
            startVecF = AccessTools.Field(typeof(PawnFlyer), "startVec");
            destCellF = AccessTools.Field(typeof(PawnFlyer), "destCell");
            distF = AccessTools.Field(typeof(PawnFlyer), "flightDistance");

            MethodInfo input = AccessTools.Method(typeof(Targeter), "ProcessInputEvents");
            if (input != null) h.Patch(input, new HarmonyMethod(typeof(Flights), "Click_Pre") { priority = Priority.First }, new HarmonyMethod(typeof(Flights), "Click_Post") { priority = Priority.Last });

            int made = 0;
            foreach (MethodInfo m in AccessTools.GetDeclaredMethods(typeof(PawnFlyer)))
            {
                if (m.Name != "MakeFlyer" || !m.IsStatic) continue;
                try { h.Patch(m, new HarmonyMethod(typeof(Flights), "MakeFlyer_Pre")); made++; } catch { }
            }

            MethodInfo spawn = AccessTools.Method(typeof(GenSpawn), "Spawn", new[] { typeof(Thing), typeof(IntVec3), typeof(Map), typeof(Rot4), typeof(WipeMode), typeof(bool), typeof(bool) });
            if (spawn != null) h.Patch(spawn, new HarmonyMethod(typeof(Flights), "Spawn_Pre") { priority = Priority.First });

            MethodInfo tele = AccessTools.Method(typeof(Pawn), "Notify_Teleported");
            if (tele != null) h.Patch(tele, new HarmonyMethod(typeof(Flights), "Teleported_Pre"), new HarmonyMethod(typeof(Flights), "Teleported_Post"));

            notes.Add("every jump, leap and teleport aimed at sea or at a deck goes to the spot aimed at (" + made + " flyer makers"
                + (spawn != null ? ", spawns" : "") + (tele != null ? ", teleports" : "") + ")");
        }

        // ---- the aim ----

        static Pawn CasterOf(Targeter t)
        {
            ITargetingSource src = sourceF == null ? null : sourceF.GetValue(t) as ITargetingSource;
            if (src == null) return null;
            try { return src.CasterPawn; } catch { return null; }
        }

        static void Click_Pre(Targeter __instance, out Pawn __state)
        {
            __state = null;
            try
            {
                if (__instance == null || !__instance.IsTargeting) return;
                Event e = Event.current;
                if (e == null || e.type != EventType.MouseDown || e.button != 0) return;
                Pawn caster = CasterOf(__instance);
                if (caster == null || !caster.Spawned) return;
                Map root = Decks.Root(caster.Map);
                if (root == null) return;
                Vector3 mouse = UI.UIToMapPosition(UI.MousePositionOnUI);
                IntVec3 sea = mouse.ToIntVec3();
                if (!sea.InBounds(root)) return;
                Map d; IntVec3 dc;
                bool overDeck = Decks.DeckAt(root, mouse, out d, out dc);
                if (!overDeck && !Decks.IsDeck(caster.Map)) return;           // nothing to do with ships
                ITargetingSource src = sourceF.GetValue(__instance) as ITargetingSource;
                Verb v = null;
                try { v = src == null ? null : src.GetVerb; } catch { }
                Aim a = new Aim();
                a.caster = caster; a.verb = v; a.tick = Find.TickManager.TicksGame;
                a.root = root; a.sea = sea; a.deck = overDeck ? d : null; a.deckCell = dc;
                a.casterSea = Decks.SeaPos(caster);
                aims[caster] = a;
                __state = caster;
            }
            catch { }
        }

        // after the click: the order it gave
        static void Click_Post(Pawn __state)
        {
            try
            {
                Aim a;
                if (__state == null || !aims.TryGetValue(__state, out a)) return;
                a.job = __state.CurJob;
            }
            catch { }
        }

        // The aim the move of this pawn belongs to: the caster's, while the caster is carrying out that order.
        static Aim Match(Pawn p)
        {
            if (p == null || aims.Count == 0) return null;
            int now = Find.TickManager.TicksGame;
            Aim found = null; Pawn stale = null;
            foreach (KeyValuePair<Pawn, Aim> kv in aims)
            {
                Aim a = kv.Value;
                if (now - a.tick > AimTicks || a.caster.Destroyed) { stale = kv.Key; continue; }
                Job j = a.caster.CurJob;
                if (j == null) continue;
                bool casting = j == a.job || (a.verb != null && j.verbToUse == a.verb);
                if (!casting) continue;
                if (p == a.caster || j.targetA.Thing == p || j.targetB.Thing == p) { found = a; break; }
            }
            if (stale != null) aims.Remove(stale);
            if (found != null) aims.Remove(found.caster);
            return found;
        }

        // ---- flyers ----

        static void MakeFlyer_Pre(object[] __args)
        {
            try
            {
                if (moving) return;
                Pawn p = null;
                foreach (object o in __args) { p = o as Pawn; if (p != null) break; }
                if (p == null || !p.Spawned || Mover.IsVehicle(p)) return;
                Aim a = Match(p);
                if (a == null) return;
                flying[p] = new Pending { aim = a, start = Decks.SeaPos(p) };
            }
            catch { }
        }

        static void Spawn_Pre(Thing __0, ref IntVec3 __1, ref Map __2, bool __5)
        {
            if (__5 || moving || __0 == null || __2 == null) return;
            try
            {
                PawnFlyer f = __0 as PawnFlyer;
                if (f != null) { Flyer(f, ref __1, ref __2); return; }
                Pawn p = __0 as Pawn;
                if (p == null || aims.Count == 0 || Mover.IsVehicle(p)) return;
                // a teleport made as a despawn and a spawn: to the spot aimed at
                Aim a = Match(p);
                if (a == null) return;
                if (a.deck != null && a.deckCell.InBounds(a.deck)) { __2 = a.deck; __1 = a.deckCell; }
                else { __2 = a.root; __1 = a.sea; }
                Dev("teleport of " + p.LabelShort + " sent to the aimed spot");
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] aimed spawn: " + e, 81313301); }
        }

        static void Flyer(PawnFlyer f, ref IntVec3 loc, ref Map map)
        {
            Pawn p = f.FlyingPawn;
            Pending pend = null;
            if (p != null && flying.TryGetValue(p, out pend)) flying.Remove(p);
            if (pend == null && p != null && !Mover.IsVehicle(p)) { Aim a = Match(p); if (a != null) pend = new Pending { aim = a, start = a.casterSea }; }
            if (pend != null && startVecF != null && destCellF != null)
            {
                Aim a = pend.aim;
                Vector3 s = pend.start;
                IntVec3 startCell = s.ToIntVec3();
                if (!startCell.InBounds(a.root)) { s = a.casterSea; startCell = s.ToIntVec3(); }
                if (startCell.InBounds(a.root))
                {
                    Vector3 old = (Vector3)startVecF.GetValue(f);
                    map = a.root; loc = startCell;
                    startVecF.SetValue(f, new Vector3(s.x, old.y, s.z));
                    destCellF.SetValue(f, a.sea);                   // landing on a deck there: Decks.Respawn_Post
                    if (distF != null) distF.SetValue(f, (float)(a.sea - startCell).LengthHorizontal);
                    Dev("flight of " + (p == null ? "?" : p.LabelShort) + " sent from " + startCell + " to the aimed spot " + a.sea + (a.deck != null ? " (a deck)" : " (the sea)"));
                }
            }
            // never off the map
            if (destCellF != null)
            {
                IntVec3 dest = (IntVec3)destCellF.GetValue(f);
                if (!dest.InBounds(map) && loc.InBounds(map))
                {
                    destCellF.SetValue(f, loc);
                    if (distF != null) distF.SetValue(f, 0f);
                    Log.Warning("[Open Seas] a flight of " + (p == null ? "?" : p.LabelShort) + " was aimed off the map (" + dest + "); it lands where it started.");
                }
            }
        }

        // ---- teleports ----

        static void Teleported_Pre(Pawn __instance, out object __state)
        {
            __state = null;
            if (moving || aims.Count == 0) return;
            try { if (!Mover.IsVehicle(__instance)) __state = Match(__instance); } catch { }
        }

        static void Teleported_Post(Pawn __instance, object __state)
        {
            Aim a = __state as Aim;
            if (a == null || moving) return;
            Pawn p = __instance;
            try
            {
                if (p == null || !p.Spawned || p.Dead) return;
                Map to; IntVec3 cell;
                if (a.deck != null && a.deckCell.InBounds(a.deck)) { to = a.deck; cell = a.deckCell; }
                else { to = a.root; cell = a.sea; }
                if (p.Map == to && p.Position == cell) return;
                moving = true;
                bool drafted = p.Drafted, selected = Find.Selector.IsSelected(p);
                p.DeSpawn(DestroyMode.Vanish);
                GenSpawn.Spawn(p, cell, to);
                if (drafted && p.drafter != null) p.drafter.Drafted = true;
                if (selected) Find.Selector.Select(p, false, false);
                Dev("teleport of " + p.LabelShort + " put at the aimed spot " + cell);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] aimed teleport: " + e, 81313302); }
            finally { moving = false; }
        }

        static void Dev(string s) { if (Prefs.DevMode) Log.Message("[Open Seas] " + s); }
    }
}
