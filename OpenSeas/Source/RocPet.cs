// The storm gull with nobody on her back: her own bird.
//
// On the ground she stays near where she last came down (Gull.home), and now and then walks a little way. She goes up
// by herself for two things:
//   raiders   anything hostile to the colony that is out under the open sky. She circles over it and stoops on it:
//             talons, a stun, a shove (RocStrike.Strike), then up again and round for the next.
//   hauling   a thing lying out in the open that the colony wants in storage. She swoops and takes it, carries it to
//             the storage cell it belongs in, and sets it down.
// With nothing to do for a while she lands again - unless the player sent her up (Soar): then she stays up until
// told to land. She does none of this while someone is riding her.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class RocPet
    {
        const int Idle = 0, Fetching = 1, Carrying = 2;

        public static void Step(RocWorld w, Gull g, int now)
        {
            if (now < g.petNext) return;
            g.petNext = now + 90;
            Pawn ship = g.ship;
            Map map = ship.Map;
            if (ship.Faction != Faction.OfPlayer || map == null) return;
            if (g.home.IsValid && !RocFlight.InSky(map, g.home)) g.home = IntVec3.Invalid;     // a home on another level is no home

            // something in her feet
            if (g.held.Count > 0)
            {
                if (g.mode == Gull.Ground) { RocStrike.Spill(g, map, ship.Position); g.petTask = Idle; return; }
                IntVec3 to = g.petTask == Carrying && g.petCell.IsValid ? g.petCell : (g.home.IsValid ? g.home : ship.Position);
                Swoop(g, Gull.ForPlace, to);
                g.petTask = Idle; g.quietSince = now;
                return;
            }
            if (g.petTask == Carrying) g.petTask = Idle;                // the pick-up found nothing

            // raiders
            Pawn foe = Foe(map, g);
            if (foe != null)
            {
                g.quietSince = now; g.petTask = Idle;
                if (g.mode == Gull.Ground) { if (!ship.Position.Roofed(map)) RocFlight.TakeOff(g); return; }
                if (now >= g.strikeReady && g.alt > 0.8f) Swoop(g, Gull.ForStrike, foe.Position);
                else g.orbit = RocFlight.Mid(foe.Position);
                return;
            }

            // hauling
            if (g.petTask == Fetching)
            {
                Thing t = g.petThing;
                if (g.mode == Gull.Air && t != null && t.Spawned && t.Map == map && g.alt > 0.8f)
                {
                    Swoop(g, Gull.ForPick, t.Position);
                    g.petTask = Carrying; g.quietSince = now;
                    return;
                }
                if (g.mode == Gull.Air && g.alt <= 0.8f) return;        // still climbing
                g.petTask = Idle;
            }
            if (g.mode == Gull.Air || now - g.quietSince > 600)
            {
                Thing thing; IntVec3 cell;
                if (FindHaul(map, out thing, out cell))
                {
                    g.petThing = thing; g.petCell = cell; g.petTask = Fetching; g.quietSince = now;
                    if (g.mode == Gull.Ground) { if (!ship.Position.Roofed(map)) RocFlight.TakeOff(g); else g.petTask = Idle; }
                    return;
                }
            }

            // nothing to do
            if (g.mode == Gull.Air)
            {
                // sent up by the player (Soar): she comes down only when told to, riders or not
                if (!g.ordered && now - g.quietSince > 500)
                {
                    if (!RocFlight.Land(g, g.home.IsValid ? g.home : ship.Position)) g.quietSince = now;
                }
                return;
            }
            g.petNext = now + 300;
            if (!GullVeh.Moving(ship) && Rand.Chance(0.12f) && g.home.IsValid)
            {
                for (int i = 0; i < 8; i++)
                {
                    IntVec3 c = g.home + new IntVec3(Rand.RangeInclusive(-9, 9), 0, Rand.RangeInclusive(-9, 9));
                    if (!GullVeh.CanStand(ship, c)) continue;
                    GullVeh.Walk(ship, c);
                    break;
                }
            }
        }

        static void Swoop(Gull g, int purpose, IntVec3 cell)
        {
            g.mode = Gull.Swoop; g.modeTick = 0; g.purpose = purpose;
            g.to = RocFlight.Clamp(g.ship.Map, RocFlight.Mid(cell), 2.5f);
        }

        // The nearest thing hostile to the colony that she can get at: on its feet, in the open.
        static Pawn Foe(Map map, Gull g)
        {
            Pawn best = null;
            float bd = float.MaxValue;
            try
            {
                foreach (IAttackTarget a in map.attackTargetsCache.TargetsHostileToColony)
                {
                    Pawn p = a == null ? null : a.Thing as Pawn;
                    if (p == null || !p.Spawned || p.Map != map || p.Dead || p.Downed || p == g.ship) continue;
                    if (Mover.IsVehicle(p) || RocStrike.IsBossPart(p) || p.IsPrisoner) continue;
                    if (!RocFlight.InSky(map, p.Position) || p.Position.Fogged(map) || p.Position.Roofed(map)) continue;
                    if (!p.HostileTo(Faction.OfPlayer)) continue;
                    float d = (RocFlight.Mid(p.Position) - g.pos).sqrMagnitude;
                    if (d < bd) { bd = d; best = p; }
                }
            }
            catch { }
            return best;
        }

        // A thing out under the sky that belongs in storage, and the cell it belongs in.
        static bool FindHaul(Map map, out Thing thing, out IntVec3 cell)
        {
            thing = null; cell = IntVec3.Invalid;
            try
            {
                List<Thing> list = new List<Thing>(map.listerHaulables.ThingsPotentiallyNeedingHauling());
                if (list == null || list.Count == 0) return false;
                for (int tries = 0; tries < 10; tries++)
                {
                    Thing t = list[Rand.Range(0, list.Count)];
                    if (t == null || !t.Spawned || t.def.category != ThingCategory.Item) continue;
                    if (t.IsForbidden(Faction.OfPlayer) || !RocFlight.InSky(map, t.Position) || t.Position.Roofed(map) || t.Position.Fogged(map)) continue;
                    if (map.reservationManager.IsReservedByAnyoneOf(t, Faction.OfPlayer)) continue;
                    IntVec3 c;
                    if (!StoreUtility.TryFindBestBetterStoreCellFor(t, null, map, StoreUtility.CurrentStoragePriorityOf(t), Faction.OfPlayer, out c)) continue;
                    // only storage on this level, out under the same sky, and a real stockpile or shelf of this map
                    if (!RocFlight.InSky(map, c) || c.Roofed(map) || c.GetSlotGroup(map) == null) continue;
                    if ((c - t.Position).LengthHorizontalSquared < 64) continue;       // a few steps: leave it to the haulers
                    thing = t; cell = c;
                    return true;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the storm gull looking for something to carry: " + e, 81223308); }
            return false;
        }
    }
}
