using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 10 of the perfect cesspit: the drowned launderette, which was a grid of identical rooms.
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED LAUNDERETTE. "A long room of black and white lino, rows of washing machines with round glass doors,
        // all still turning, forever, warm, the light on inside." A launderette on a parade of shops:
        //  - the long room round the hole: machines down both end walls and along the back, two islands of them back to
        //    back either side of the hole, the tumble dryers in a row on the back wall (at night they go by themselves:
        //    PitNightShift) and the biggest dryer in the corner, folding tables, the bench seats in the front window, the
        //    soap machine and the change machine and the notice board by the door, the service-wash counter;
        //  - the boiler room behind, the drying yard of washing lines, the service road and the lock-up garages;
        //  - the rest of the parade either side, every shutter down (it is Sunday); the street in front with its zebra and
        //    Belisha beacons, the telephone box on the corner (lit and ringing at night), the bus shelter opposite; and
        //    the terraced streets round about (PitPlacesTown).
        static void LaunderetteLayout(PitPlan p)
        {
            p.ownExtras = true;
            int mx = p.mid.x, mz = p.mid.z;
            CellRect site = p.Inset(7);
            TerrainDef lino = p.main;
            ThingDef machine = F(PitLaunderette.MachineDef);
            int front = mz - 10, back = mz + 16;
            int sS = front - 9, sN = front - 1;                               // the street in front of the parade
            int svc = front + 33;                                             // the service road behind
            int pw = Mathf.Min(71, (site.Width / 2) - 8);
            CellRect parade = Span(mx - pw, front, mx + pw, svc + 3);
            var keep = new List<CellRect> { parade };

            // the town: the street, the terraces south of it and north of the service road
            T_Street(p, site.minX, site.maxX, sS, sN, null);
            int southTo = T_Town(p, site.minX, site.maxX, sS - 1, site.minZ, -1, null);
            int northTo = T_Town(p, site.minX, site.maxX, svc + 4, site.maxZ, 1, null);
            foreach (IntVec3 c in p.map.AllCells)
            {
                if (p.Middle(c)) continue;
                int n = (int)(VNoise(c.x * 0.12f, c.z * 0.12f) * 4f);
                if (c.z > northTo + 1 + n || c.z < southTo - 1 - n) p.Rock(c);
            }
            // the zebra crossing and its beacons, the telephone box, the bus shelter opposite
            for (int x = mx - 22; x <= mx - 18; x++) for (int z = sS + 2; z <= sN - 2; z++) p.Floor(new IntVec3(x, 0, z), ((z - sS) & 1) == 0 ? p.hi : p.lo);
            Put(p, F("BelishaBeacon"), mx - 23, sN); Put(p, F("BelishaBeacon"), mx - 23, sS);
            Put(p, F("PhoneBox"), mx + 33, sN); Put(p, F("PillarBox"), mx + 35, sN);
            Put(p, F("BusShelter"), mx + 10, sS); Put(p, F("BusShelter"), mx + 11, sS);

            // beyond the parade, the street goes on between terraces, backing onto a lane, the last row facing the service road
            foreach (int side in new[] { -1, 1 })
            {
                int x0 = side < 0 ? site.minX : mx + pw + 1, x1 = side < 0 ? mx - pw - 1 : site.maxX;
                if (x1 - x0 < 8) continue;
                T_Terrace(p, x0, x1, front, front + 14, true, null);
                T_Ground(p, Span(x0, front + 15, x1, front + 17), p.hi, null);
                T_Terrace(p, x0, x1, front + 18, front + 32, false, null);
            }
            T_Street(p, site.minX, site.maxX, svc, svc + 3, null);
            // the parade: shops either side, every shutter down, and their back yards onto the service road
            for (int x = mx - pw; x <= mx + pw; x++)
            {
                if (x >= mx - 31 && x <= mx + 31) continue;
                bool sep = ((x - mx) % 10 + 10) % 10 == 1;
                for (int z = front; z < svc; z++)
                {
                    IntVec3 c = new IntVec3(x, 0, z);
                    if (z <= front + 11)
                    {
                        if (z == front && !sep) { p.Clear(c); GenSpawn.Spawn(F("RollerShutter"), c, p.map); }
                        else p.Wall(c);
                    }
                    else if (sep || z == svc - 1 && ((x - mx) % 10 + 10) % 10 != 6) p.Wall(c);
                    else p.Floor(c, p.lo);
                }
                if (!sep && ((x - mx) % 10 + 10) % 10 == 3) { Most(p, F("WaterButt"), x, front + 13, 0.6f); if (Rand.Chance(0.4f)) for (int z = front + 16; z <= svc - 4; z += 3) Put(p, F("WashingLine"), x + 2, z); Most(p, F("Mangle"), x + 4, svc - 2, 0.3f); }
            }
            // (round 158) now and then a shop on the parade is the newsagent's, open on a Sunday morning: the shutter up
            // over its door, the counter across the shop with a way round its end, the shelves at the back, the news-stand
            // inside the door
            for (int xs = mx - pw; xs + 8 <= mx + pw; xs++)
            {
                if (((xs - mx) % 10 + 10) % 10 != 2) continue;
                if (xs + 8 >= mx - 31 && xs <= mx + 31) continue;
                // (round 203) and as often again it is another shop open early: the baker's, the ironmonger's, the grocer's
                float roll = Rand.Value;
                if (roll >= 0.7f) continue;
                bool news = roll < 0.35f;
                string stock = news ? "PantryShelf" : new[] { "BreadShelf", "IronStock", "PantryShelf" }[Rand.Range(0, 3)];
                for (int x = xs; x <= xs + 8; x++) for (int z = front + 1; z <= front + 10; z++) { IntVec3 q = new IntVec3(x, 0, z); p.Clear(q); p.Floor(q, lino); }
                foreach (int x in new[] { xs + 3, xs + 4 }) { IntVec3 q = new IntVec3(x, 0, front); p.Clear(q); p.Floor(q, p.hi); }
                for (int x = xs; x <= xs + 8; x++) if (x != xs + 7) Put(p, F("ShopCounter"), x, front + 6);
                for (int x = xs + 1; x <= xs + 7; x++) Most(p, F(stock), x, front + 10, 0.85f);
                if (news) Put(p, F("NewsStand"), xs + 7, front + 2);
                else { Most(p, F(stock), xs, front + 2, 0.6f); Most(p, F(stock), xs + 8, front + 2, 0.6f); }      // a stand of it either side of the door
            }
            // the launderette
            CellRect L = Span(mx - 31, front, mx + 31, back);
            Walls(p, L, lino);
            for (int x = L.minX + 1; x < L.maxX; x++) for (int z = L.minZ + 1; z < L.maxZ; z++) if (((x + z) & 1) == 0) p.Floor(new IntVec3(x, 0, z), p.hi);   // black and white
            Gap(p, new IntVec3(mx - 20, 0, front), true, 3);
            Gap(p, new IntVec3(mx + 27, 0, back), true, 1);
            for (int x = L.minX + 2; x <= L.maxX - 2; x++) if (Mathf.Abs(x - (mx - 20)) > 3 && x % 4 != 0) Put(p, F("LaunderetteBench"), x, front + 1);
            for (int x = L.minX + 1; x <= L.maxX - 3; x++) if (x != mx + 27) Put(p, F("TumbleDryer"), x, back - 1);
            PutBig(p, F("BigDryer"), new IntVec3(L.maxX - 2, 0, back - 2));
            for (int x = L.minX + 3; x <= L.maxX - 4; x++) if (Mathf.Abs(x - (mx + 27)) > 1) Put(p, machine, x, back - 4);
            for (int z = front + 4; z <= back - 6; z++) { Put(p, machine, L.minX + 1, z); Put(p, machine, L.maxX - 1, z); }
            foreach (int side in new[] { -1, 1 })
                for (int k = 9; k <= 25; k++) { Put(p, machine, mx + side * k, mz + 3); Put(p, machine, mx + side * k, mz + 4); }
            foreach (int side in new[] { -1, 1 })
                for (int k = 12; k <= 24; k++) if (k % 6 != 0) Put(p, F("FoldingTable"), mx + side * k, mz - 4);
            Put(p, F("SoapDispenser"), L.minX + 1, front + 2); Put(p, F("ChangeMachine"), L.minX + 1, front + 3);
            Put(p, F("NoticeBoard"), mx - 25, front + 1);
            for (int x = mx + 20; x <= mx + 24; x++) Put(p, F("ServiceWashBags"), x, front + 4);
            // the boiler room, the drying yard, the service road and the garages
            CellRect br = Span(mx + 22, back, mx + 31, svc - 1);
            Walls(p, br, p.hi);
            Gap(p, new IntVec3(mx + 27, 0, br.maxZ), true, 1);
            Put(p, F("Boiler"), mx + 25, back + 4); Put(p, F("Boiler"), mx + 29, back + 4);
            CellRect dy = Span(mx - 31, back, mx + 22, svc - 1);
            foreach (IntVec3 c in dy.EdgeCells) if (c.z == dy.maxZ && Mathf.Abs(c.x - mx) > 1) Post(p, c);
            Fill(p, dy.ContractedBy(1), p.lo);
            for (int z = back + 2; z <= svc - 3; z += 2) for (int x = dy.minX + 2; x <= dy.maxX - 2; x += 2) if (Rand.Chance(0.7f)) Put(p, F("WashingLine"), x, z);
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            Unshut(p);                                                    // (round 203) whatever the rim shut off, joined again
        }
    }
}
