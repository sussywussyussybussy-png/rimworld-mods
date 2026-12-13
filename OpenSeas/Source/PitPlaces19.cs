using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, round 18 of the perfect cesspit: the drowned cinema. The great hall and its corridors out to the screening
// rooms at the edges are the user's own design (11 Dec) and stay as Auditoria lays them; this adds what the description
// names and it lacked, and opens what it shut in. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // THE DROWNED CINEMA. "A picture house of deep red carpet and rows and rows of tip-up velvet seats ... a balcony,
        // gilt plasterwork round a proscenium, and at the far end the screen, still lit ... The projector in the little
        // room at the back is still running." Round Auditoria's great hall:
        //  - the foyer, round the hole outside the hall's doors: red carpet, the paybox at the street doors (the float),
        //    the sweet kiosks (sweets and popcorn), settees, and the film posters in their lightboxes round the walls, dark
        //    by day and lit for the evening's showing (PitNightShift);
        //  - in the hall, the balcony: its gilt front across the back rows, the floor behind it darker;
        //  - the gilt proscenium: pillars either side of the great screen.
        static void CinemaLayout(PitPlan p)
        {
            Auditoria(p);
            int cx = p.mid.x, mz = p.mid.z;
            float ks = Mathf.Clamp((Mathf.Min(p.W, p.H) / 2f - 12f) / 100f, 0.6f, 1.15f);
            Func<int, int> G = delegate(int v) { return Mathf.RoundToInt(v * ks); };
            // the great hall, as Auditoria works it out
            CellRect b = p.Inset(10);
            int hallW = Mathf.Clamp(p.W - 2 * (10 + 17 + 8), 31, 61) | 1;
            int hallMinZ = Mathf.Min(mz + Mathf.CeilToInt(p.keep) + 5, b.maxZ - 22);
            int hallH = Mathf.Clamp(b.maxZ - 1 - hallMinZ, 21, 44);
            CellRect hall = new CellRect(cx - hallW / 2, hallMinZ, hallW, hallH);
            ThingDef seats = DefDatabase<ThingDef>.GetNamedSilentFail(PitCinema.SeatsDef);
            ThingDef poster = F("FilmPoster"), front = F("BalconyFront"), paybox = F("CinemaPaybox"), kiosk = F("CinemaKiosk"),
                settee = F("Settee"), rope = F("RopePost");

            // ---- the foyer round the hole
            int fw = Mathf.Min(G(24), hall.Width / 2 + 6);
            CellRect foyer = Span(cx - fw, mz - Mathf.CeilToInt(p.keep) - G(12), cx + fw, hall.minZ);
            foreach (IntVec3 c in foyer)
            {
                if (!p.In(c) || p.Middle(c) || hall.Contains(c)) continue;
                bool edge = c.x == foyer.minX || c.x == foyer.maxX || c.z == foyer.minZ;
                if (edge) { p.Wall(c); continue; }
                p.Clear(c);
                p.Floor(c, p.main);
            }
            Gap(p, new IntVec3(cx, 0, foyer.minZ), true, 5);
            Gap(p, new IntVec3(foyer.minX, 0, foyer.CenterCell.z), false, 3);
            Gap(p, new IntVec3(foyer.maxX, 0, foyer.CenterCell.z), false, 3);
            p.Ring(p.MidV, p.keep + 1.5f, 0, 0f, delegate(IntVec3 q) { if (!p.Solid(q)) p.Floor(q, p.lo); });
            Put(p, paybox, cx - 5, foyer.minZ + 2); Put(p, paybox, cx + 5, foyer.minZ + 2);
            for (int z = foyer.minZ + 4; z <= foyer.minZ + 7; z++) { Put(p, rope, cx - 3, z); Put(p, rope, cx + 3, z); }   // the queue
            Put(p, kiosk, cx - 9, hall.minZ - 3); Put(p, kiosk, cx - 8, hall.minZ - 3);
            Put(p, kiosk, cx + 8, hall.minZ - 3); Put(p, kiosk, cx + 9, hall.minZ - 3);
            for (int z = foyer.minZ + 2; z < hall.minZ - 1; z += 4) { Put(p, poster, foyer.minX + 1, z); Put(p, poster, foyer.maxX - 1, z); }
            for (int x = foyer.minX + 4; x < foyer.maxX - 3; x += 6) { if (Mathf.Abs(x - cx) > 6) Most(p, poster, x, foyer.minZ + 1, 0.7f); }
            for (int z = foyer.minZ + 4; z < hall.minZ - 3; z += 5) { Most(p, settee, foyer.minX + 3, z, 0.6f); Most(p, settee, foyer.maxX - 3, z, 0.6f); }

            // ---- the balcony: its gilt front across the hall, over the back rows
            int zb = hall.minZ + 9;
            for (int x = hall.minX + 1; x <= hall.maxX - 1; x++)
            {
                IntVec3 c = new IntVec3(x, 0, zb);
                Building e = c.GetEdifice(p.map);
                if (e != null && seats != null && e.def == seats) e.Destroy(DestroyMode.Vanish);
                if (Mathf.Abs(x - cx) <= 1 || x == hall.minX + 1 || x == hall.maxX - 1) continue;    // the aisles go under it
                Put(p, front, x, zb);
            }
            for (int z = hall.minZ + 1; z < zb; z++)
                for (int x = hall.minX + 1; x <= hall.maxX - 1; x++) p.Floor(new IntVec3(x, 0, z), p.lo);

            // ---- the gilt proscenium: pillars either side of the great screen
            for (int s = -1; s <= 1; s += 2)
                for (int dz = 1; dz <= 2; dz++)
                {
                    IntVec3 c = new IntVec3(cx + s * 12, 0, hall.maxZ - dz);
                    if (hall.Contains(c) && c.x > hall.minX && c.x < hall.maxX)
                    {
                        Building e = c.GetEdifice(p.map);
                        if (e != null && seats != null && e.def == seats) e.Destroy(DestroyMode.Vanish);
                        Post(p, c);
                    }
                }

            // ---- the exits (round 43): the corridors out to the screening rooms ran wall to wall and, on some dives, shut
            // off everything outside them; fire doors through both their walls between the rooms, and off the cross
            // corridors either side of the hall
            {
                CellRect ib = p.Inset(10);
                const int RW = 17, RD = 14;
                int dzz = hall.minZ + hallH / 2, rooms = Mathf.Clamp((ib.Height - 6) / (RD + 6), 1, 3);
                float step = (ib.Height - 6 - RD) / (float)Mathf.Max(1, rooms - 1);
                for (int side = 0; side < 2; side++)
                {
                    bool west = side == 0;
                    int rx0 = west ? ib.minX + 1 : ib.maxX - RW, xa = west ? rx0 + RW + 3 : rx0 - 4;
                    if (west ? xa + 2 >= hall.minX : xa - 2 <= hall.maxX) continue;
                    List<int> zs = new List<int>();
                    for (int i = 0; i < rooms; i++) zs.Add((rooms == 1 ? dzz - RD / 2 : ib.minZ + 4 + Mathf.RoundToInt(step * i)) - 2);
                    zs.Add(dzz); zs.Sort();
                    for (int i = 0; i + 1 < zs.Count; i++)
                    {
                        if (zs[i + 1] - zs[i] < 12) continue;
                        int z = (zs[i] + zs[i + 1]) / 2;
                        Gap(p, new IntVec3(xa - 2, 0, z), false, 3); Gap(p, new IntVec3(xa + 2, 0, z), false, 3);
                    }
                    int xm = (xa + (west ? hall.minX : hall.maxX)) / 2;
                    if (Mathf.Abs(xm - xa) > 8) { Gap(p, new IntVec3(xm, 0, dzz - 2), true, 3); Gap(p, new IntVec3(xm, 0, dzz + 2), true, 3); }
                }
            }
            // ---- (round 346) the drive-in, on the waste ground south of the picture house, between the corridors to the
            // screening rooms: the open-air screen at the far end, and facing it rows of parked cars, a speaker post between
            // every two bays, a lane down the middle from the foyer's doors
            {
                ThingDef dScreen = F("DriveInScreen"), dCar = F("DriveInCar"), dPost = F("SpeakerPost");
                CellRect ib2 = p.Inset(10);
                int lotW = Mathf.Min(G(46), (ib2.Width - 2 * 28) / 2);
                CellRect lot = Span(cx - lotW, ib2.minZ + 3, cx + lotW, foyer.minZ - 9);
                if (dScreen != null && dCar != null && lot.Width >= 24 && lot.Height >= 20)
                {
                    for (int z = lot.minZ + 3; z < foyer.minZ; z++)                                // the lane, paved
                        for (int x = cx - 2; x <= cx + 2; x++) { IntVec3 c = new IntVec3(x, 0, z); if (p.In(c) && !p.Solid(c) && !p.Middle(c)) p.Floor(c, p.hi); }
                    IntVec3 sAt = new IntVec3(cx - 4, 0, lot.minZ + 1);
                    if (G_Room(p, dScreen, sAt, 1)) PutBig(p, dScreen, sAt);
                    for (int z = lot.minZ + 9; z + 3 <= lot.maxZ; z += 8)
                        for (int x = lot.minX; x + 1 <= lot.maxX; x += 5)
                        {
                            if (Mathf.Abs(x + 1 - cx) < 5) continue;                              // the lane down the middle
                            IntVec3 c = new IntVec3(x, 0, z);
                            if (Chance(0.75f) && G_Room(p, dCar, c, 0)) PutBig(p, dCar, c);
                            if (dPost != null && x + 3 <= lot.maxX && Mathf.Abs(x + 3 - cx) >= 4) Put(p, dPost, x + 3, z + 1);
                        }
                }
            }
            ClearDoors(p);
            Unshut(p);
            G_Tidy(p, 12);                // (round 346) a lone cell or two shut off in the rim on some dives
        }
    }
}
