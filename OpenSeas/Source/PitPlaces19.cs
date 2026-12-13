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
            // (round 393) the waste ground round the picture house, outside the hall, the foyer, the drive-in, the
            // screening rooms and their corridors: film the current pulled out of the booths, and letters off the marquee
            {
                ThingDef film = F("FilmReels"), letters = F("MarqueeLetters");
                CellRect ib3 = p.Inset(10);
                const int RW3 = 17, RD3 = 14;
                int dz3 = hall.minZ + hallH / 2, rooms3 = Mathf.Clamp((ib3.Height - 6) / (RD3 + 6), 1, 3);
                float step3 = (ib3.Height - 6 - RD3) / (float)Mathf.Max(1, rooms3 - 1);
                List<CellRect> outOf = new List<CellRect> { hall.ExpandedBy(2), foyer.ExpandedBy(2) };
                int xaW = ib3.minX + 1 + RW3 + 3, xaE = ib3.maxX - RW3 - 4;
                for (int side = 0; side < 2; side++)
                    for (int i = 0; i < rooms3; i++)
                    {
                        int rz0 = rooms3 == 1 ? dz3 - RD3 / 2 : ib3.minZ + 4 + Mathf.RoundToInt(step3 * i);
                        outOf.Add(new CellRect(side == 0 ? ib3.minX + 1 : ib3.maxX - RW3, rz0, RW3, RD3).ExpandedBy(2));
                    }
                int lotW3 = Mathf.Min(G(46), (ib3.Width - 2 * 28) / 2);
                outOf.Add(Span(cx - lotW3, ib3.minZ + 1, cx + lotW3, foyer.minZ - 7));
                for (int gx = 4; gx < p.map.Size.x - 4; gx += 6)
                    for (int gz = 4; gz < p.map.Size.z - 4; gz += 6)
                    {
                        IntVec3 c = new IntVec3(gx + Rand.RangeInclusive(-2, 2), 0, gz + Rand.RangeInclusive(-2, 2));
                        if (!p.In(c) || p.Solid(c) || c.GetEdifice(p.map) != null || p.Middle(c)) continue;
                        bool skip = Mathf.Abs(c.x - xaW) <= 3 || Mathf.Abs(c.x - xaE) <= 3 || (Mathf.Abs(c.z - dz3) <= 3 && c.x > xaW && c.x < xaE);
                        for (int k = 0; k < outOf.Count && !skip; k++) if (outOf[k].Contains(c)) skip = true;
                        if (skip) continue;
                        ThingDef d = Chance(0.35f) ? letters : film;
                        if (d == null || !Chance(0.6f) || !G_Room(p, d, c, 1) || !G_Joined(p, c, 60)) continue;
                        Put(p, d, c.x, c.z);
                    }
            }
        }
    }
}
