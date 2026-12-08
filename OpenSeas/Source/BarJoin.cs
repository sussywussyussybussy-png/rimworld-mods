using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    // Where the new features meet: a party seated at one table (BarParties x BarTables), and the waiter on the
    // wage list (BarMoney x BarTables).
    public partial class Building_SushiBar
    {
        // A party's first member has just taken a table seat: the rest of the party takes the other free seats at
        // that table, then the nearest free ones. Nobody jumps the queue.
        void PartyAtTable(Pawn guest, IntVec3 cell, List<IntVec3> free)
        {
            if (guest == null || free == null || free.Count == 0 || !Spawned || Critic.Is(guest)) return;
            List<Pawn> party = BarParties.PartyOf(guest);
            if (party == null || party.Count < 2) return;
            Thing table = TableThing(cell);
            BarMap bm = BarMap.Of(Map);
            int joined = 0;
            for (int m = 1; m < party.Count && free.Count > 0 && joined < 7; m++)
            {
                Pawn o = party[m];
                if (o == null || o.jobs == null || !o.Spawned || o.Map != Map || o.jobs.curDriver is JobDriver_DineAtBar || seats.Contains(o) || tableDiners.Contains(o)) continue;
                if (bm.AteLately(o) || Taking(o) || Critic.Is(o)) continue;
                int inQueue = queue.IndexOf(o);
                if (inQueue < 0 && queue.Count > 0) continue;
                int best = -1; float bestD = 999f;
                for (int k = 0; k < free.Count; k++)
                {
                    if (!o.CanReach(free[k], PathEndMode.OnCell, Danger.Some)) continue;
                    float d = (free[k] - cell).LengthHorizontalSquared;
                    if (table != null && TableThing(free[k]) == table) d -= 1000f;      // the same table first
                    if (d < bestD) { bestD = d; best = k; }
                }
                if (best < 0 || bestD > 25f) continue;
                if (inQueue >= 0) { queue.RemoveAt(inQueue); if (inQueue < queued.Count) queued.RemoveAt(inQueue); }
                if (SeatAtTable(o, free[best])) { free.RemoveAt(best); joined++; }
            }
            if (joined > 0) MoteMaker.ThrowText(guest.DrawPos, Map, "Sits with their party", new Color(0.85f, 0.95f, 1f), 3.5f);
        }

        Thing TableThing(IntVec3 seat)
        {
            IntVec3 t = TableBeside(seat);
            return t.IsValid && t.InBounds(Map) ? t.GetEdifice(Map) : null;
        }
    }
}
