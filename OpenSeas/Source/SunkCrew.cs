// When a ship with a deck (Vehicle Map Framework) is lost, everyone aboard goes into the sea beside the wreck.
//
// The framework puts each of them down a frame later at the cell under where they are drawn. Someone just taken off
// a seat (at an oar, at the helm) has hardly been drawn yet, and on a map As Above, So Below has stacked into levels
// that cell can be on another level altogether: a rower came off a sunken raft onto a level nothing had dug into yet
// (the user, 11 Dec). So the ship's people (on its deck, in its seats, in anything on its deck) are noted as it goes,
// and for a few moments anyone of them who turns up off the sea's level, or far from the wreck, is put back in the
// water beside it. Corpses too. C# 5.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class SunkCrew
    {
        class Wreck
        {
            public Map map;
            public IntVec3 at;
            public string ship;
            public readonly List<Thing> aboard = new List<Thing>();
            public int frames, tick;
        }
        static readonly List<Wreck> wrecks = new List<Wreck>();
        const int Far = 25;

        public static void Patch(Harmony h, List<string> notes)
        {
            Type veh = AccessTools.TypeByName("VehicleMapFramework.VehiclePawnWithMap");
            if (veh == null) return;
            MethodInfo destroy = AccessTools.DeclaredMethod(veh, "Destroy", new[] { typeof(DestroyMode) });
            if (destroy == null) return;
            h.Patch(destroy, new HarmonyMethod(typeof(SunkCrew), "Destroy_Pre") { priority = Priority.First });
            notes.Add("a sunken ship's people come up beside the wreck, on the sea's level");
        }

        static void Destroy_Pre(Pawn __instance)
        {
            try
            {
                Pawn ship = __instance;
                if (ship == null || !ship.Spawned || ship.Map == null) return;
                Map deck = Decks.DeckOf(ship);
                if (deck == null) return;
                var w = new Wreck { map = ship.Map, at = ship.Position, ship = ship.LabelShort, tick = Find.TickManager.TicksGame };
                var seen = new HashSet<Thing>();
                Aboard(ship, w, seen);
                foreach (Pawn p in deck.mapPawns.AllPawnsSpawned.ToArray())
                {
                    if (seen.Add(p)) w.aboard.Add(p);
                    Aboard(p, w, seen);                  // a boat or anything else on the deck with people in it
                }
                foreach (Thing t in deck.listerThings.ThingsInGroup(ThingRequestGroup.Corpse)) if (seen.Add(t)) w.aboard.Add(t);
                if (w.aboard.Count > 0) wrecks.Add(w);
            }
            catch (Exception e) { Log.WarningOnce("[Open Seas] noting a sinking ship's people: " + e.Message, 0x5C2E3A1); }
        }

        // Its crew and passengers (Vehicle Framework keeps them inside it, not on any map).
        static readonly Dictionary<Type, PropertyInfo> aboardP = new Dictionary<Type, PropertyInfo>();
        static void Aboard(Pawn v, Wreck w, HashSet<Thing> seen)
        {
            PropertyInfo pi;
            Type t = v.GetType();
            if (!aboardP.TryGetValue(t, out pi)) { pi = AccessTools.Property(t, "AllPawnsAboard"); aboardP[t] = pi; }
            if (pi == null) return;
            IEnumerable list = pi.GetValue(v, null) as IEnumerable;
            if (list == null) return;
            foreach (object o in list) { Pawn p = o as Pawn; if (p != null && seen.Add(p)) w.aboard.Add(p); }
        }

        // Every frame (the framework puts them down a frame late) and every tick, for a few moments after.
        public static void Check()
        {
            if (wrecks.Count == 0 || Find.TickManager == null) return;
            int now = Find.TickManager.TicksGame;
            for (int i = wrecks.Count - 1; i >= 0; i--)
            {
                Wreck w = wrecks[i];
                w.frames++;
                try { Put(w); } catch (Exception e) { Log.WarningOnce("[Open Seas] a sunken ship's people: " + e.Message, 0x5C2E3A2); wrecks.RemoveAt(i); continue; }
                if ((w.frames > 240 && now - w.tick > 90) || w.frames > 3000 || w.map == null || Find.Maps.IndexOf(w.map) < 0) wrecks.RemoveAt(i);
            }
        }

        static void Put(Wreck w)
        {
            Map map = w.map;
            if (map == null) return;
            CellRect sea = Bands.SeaRect(map);
            for (int j = w.aboard.Count - 1; j >= 0; j--)
            {
                Thing t = w.aboard[j];
                if (t == null || t.Destroyed) { w.aboard.RemoveAt(j); continue; }
                if (!t.Spawned || t.Map != map) continue;                  // not down yet (or somewhere else entirely)
                IntVec3 c = t.Position;
                if (sea.Contains(c) && c.InHorDistOf(w.at, Far)) { w.aboard.RemoveAt(j); continue; }     // came up where it should
                IntVec3 to;
                if (!Spot(map, sea, w.at, t is Pawn, out to)) continue;
                Pawn p = t as Pawn;
                if (p != null)
                {
                    if (p.pather != null) p.pather.StopDead();
                    p.Position = to;
                    p.Notify_Teleported(true, true);
                }
                else
                {
                    t.DeSpawn(DestroyMode.Vanish);
                    GenSpawn.Spawn(t, to, map);
                }
                Log.Message("[Open Seas] " + t.LabelShort + " came off the sunken " + w.ship + " at " + c + (sea.Contains(c) ? ", far from the wreck" : ", on another level of the map")
                    + ": put back in the sea beside the wreck at " + to + ".");
                w.aboard.RemoveAt(j);
            }
        }

        static bool Spot(Map map, CellRect sea, IntVec3 at, bool pawn, out IntVec3 to)
        {
            IntVec3 centre = sea.Contains(at) ? at : sea.ClosestCellTo(at);
            if (CellFinder.TryFindRandomCellNear(centre, map, 12, c => sea.Contains(c) && c.Standable(map) && (!pawn || c.GetFirstPawn(map) == null), out to)) return true;
            if (CellFinder.TryFindRandomCellNear(centre, map, 30, c => sea.Contains(c) && c.Walkable(map), out to)) return true;
            to = IntVec3.Invalid;
            return false;
        }
    }
}
