using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

// THE PLACES, batch B: the greenhouse, the photographer's studio, the roller rink, the chemist's shop and the tailor's
// shop, each laid out as its description says (PitPlaces.cs has the helpers and the first of these). The layers' random
// <features> are 0 (Cesspit.xml): each layout places its mechanic pieces itself. Not tested in the game. C# 5.

namespace OpenSeas
{
    public static partial class PitLayouts
    {
        // a row of one thing from x0 to x1 at z, most of them
        static void B_Row(PitPlan p, ThingDef d, int x0, int x1, int z, float keep)
        {
            for (int x = Mathf.Min(x0, x1); x <= Mathf.Max(x0, x1); x++) Most(p, d, x, z, keep);
        }
        // a plant put down fully grown (a crop ready to pick)
        static void B_Grow(PitPlan p, ThingDef d, int x, int z)
        {
            IntVec3 c = new IntVec3(x, 0, z);
            if (d == null || !Free(p, c)) return;
            Plant pl = GenSpawn.Spawn(d, c, p.map) as Plant;
            if (pl != null) pl.Growth = 1f;
        }
        static void B_Col(PitPlan p, ThingDef d, int x, int z0, int z1, float keep)
        {
            for (int z = Mathf.Min(z0, z1); z <= Mathf.Max(z0, z1); z++) Most(p, d, x, z, keep);
        }
        static bool B_InEllipse(int x, int z, int cx, int cz, float a, float b)
        {
            float dx = (x - cx) / a, dz = (z - cz) / b;
            return dx * dx + dz * dz <= 1f;
        }

        // THE DROWNED GREENHOUSE. "A long house of glass, every pane gone green, on terracotta tiles between raised beds,
        // and the garden in it has gone on growing, upward into the water, bean canes and tomato vines and sunflowers
        // taller than a diver, swaying. Down the aisles are potting benches stacked with clay pots ... At the far end
        // there is a gardener's shed, and something is living in it."
        //  - one long glasshouse round the hole, its walls panes of green glass in their bars (a few broken), doors at the
        //    west end, the far end and three along each side, iron columns down the middle walk;
        //  - the raised beds in long rows either side of the walk, edged in brick, dark soil inside, each grown up with
        //    bean canes or tomato vines, and in the bed nearest the shed the six sunflowers (PitGreenhouse's);
        //  - the staging along both glass sides, potting benches end to end (PitGreenhouse's), water butts at the bed ends;
        //  - at the far east end a brick yard: the gardener's shed (PitGreenhouse's) against the glass, the wheelbarrow,
        //    the garden tools on their nails, benches and a butt.
        static void GreenhouseLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int w = Mathf.Min(p.W - 24, 204), h = Mathf.Min(p.H - 56, 100);
            CellRect g = Centred(p, w, h);
            int cx = p.mid.x, cz = p.mid.z, shedX0 = g.maxX - 16;
            Fill(p, g, p.main);
            List<ThingDef> crops = new List<ThingDef>();
            foreach (string cn in new[] { "OS_PitPlant_LanternTomato", "OS_PitPlant_PearlBean", "OS_PitPlant_BrineMarrow" })
            {
                ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(cn);
                if (cd != null) crops.Add(cd);
            }
            ThingDef pane = F("GlassPane"), bench = F(PitGreenhouse.BenchDef), beans = F("BeanCanes"), toms = F("TomatoVines"), butt = F("WaterButt"), sun = F(PitGreenhouse.SunflowerDef);
            foreach (IntVec3 c in g.EdgeCells) if (!Chance(0.03f)) Put(p, pane, c.x, c.z);
            int[] sideDoors = { cx - 64, cx, cx + 64 };
            Gap(p, new IntVec3(g.minX, 0, cz), false, 5);
            Gap(p, new IntVec3(g.maxX, 0, cz - 12), false, 3);
            foreach (int dx in sideDoors) { Gap(p, new IntVec3(dx, 0, g.minZ), true, 3); Gap(p, new IntVec3(dx, 0, g.maxZ), true, 3); }
            // the beds
            List<int[]> beds = new List<int[]>();
            int x0s = g.minX + 4;
            for (int side = -1; side <= 1; side += 2)
                for (int k = 0; ; k++)
                {
                    int z0 = side < 0 ? g.minZ + 5 + k * 8 : g.maxZ - 9 - k * 8;
                    if (side < 0 ? z0 + 4 > cz - 5 : z0 < cz + 5) break;
                    int run = -1;
                    for (int x = x0s; x <= shedX0 - 3; x++)
                    {
                        bool aisle = (x - x0s) % 36 >= 32 || Mathf.Abs(x - cx) <= 3;
                        if (!aisle && run < 0) run = x;
                        if ((aisle || x == shedX0 - 3) && run >= 0)
                        {
                            int x1 = aisle ? x - 1 : x;
                            if (x1 - run >= 5) beds.Add(new int[] { run, x1, z0, side });
                            run = -1;
                        }
                    }
                }
            int sunBed = -1;
            for (int i = 0; i < beds.Count; i++) if (beds[i][3] > 0 && (sunBed < 0 || beds[i][1] > beds[sunBed][1] || (beds[i][1] == beds[sunBed][1] && beds[i][2] < beds[sunBed][2]))) sunBed = i;
            for (int i = 0; i < beds.Count; i++)
            {
                int bx0 = beds[i][0], bx1 = beds[i][1], bz0 = beds[i][2];
                for (int x = bx0; x <= bx1; x++)
                    for (int z = bz0; z <= bz0 + 4; z++)
                    {
                        IntVec3 c = new IntVec3(x, 0, z);
                        if (p.Middle(c)) continue;
                        bool edge = x == bx0 || x == bx1 || z == bz0 || z == bz0 + 4;
                        p.Floor(c, edge ? p.hi : p.lo);
                    }
                if (i == sunBed)
                {
                    for (int s = 0; s < PitGreenhouse.Sunflowers; s++) Put(p, sun, bx1 - 2 - s * 3, bz0 + 2);
                    continue;
                }
                // the garden gone strange (12 Dec): every bed a crop that can be picked, and grows again
                // (half the beds; the rest still the old canes and vines, gone over)
                if (crops.Count > 0 && Chance(0.5f))
                {
                    ThingDef crop = crops[Rand.Range(0, crops.Count)];
                    int step = crop.defName.EndsWith("BrineMarrow") ? 3 : 2;
                    for (int x = bx0 + 1; x <= bx1 - 1; x += step)
                        if (Chance(0.85f)) B_Grow(p, crop, x, bz0 + 2);
                }
                else B_Row(p, Chance(0.5f) ? beans : toms, bx0 + 1, bx1 - 1, bz0 + 2, 0.85f);
                if (Chance(0.3f)) Put(p, butt, bx0 - 1, bz0 + 2);
                if (Chance(0.3f)) Put(p, butt, bx1 + 1, bz0 + 2);
            }
            // the staging along the glass, the columns down the walk
            for (int x = g.minX + 2; x <= shedX0 - 2; x++)
            {
                bool byDoor = false;
                foreach (int dx in sideDoors) if (Mathf.Abs(x - dx) <= 3) byDoor = true;
                if (byDoor || (x - g.minX) % 9 >= 6) continue;
                Most(p, bench, x, g.minZ + 1, 0.9f); Most(p, bench, x, g.maxZ - 1, 0.9f);
            }
            for (int x = g.minX + 10; x < shedX0; x += 16)
                if (Mathf.Abs(x - cx) > 10) { Post(p, new IntVec3(x, 0, cz - 4)); Post(p, new IntVec3(x, 0, cz + 4)); }
            // (round 79) the paraffin heaters down the walk, midway between the columns, to keep the frost off (lit at night)
            for (int x = g.minX + 18; x < shedX0 - 4; x += 16)
                if (Mathf.Abs(x - cx) > 12) Put(p, F("ParaffinHeater"), x, cz + (((x - g.minX) / 16) % 2 == 0 ? 2 : -2));
            // the gardener's yard at the far end
            Fill(p, Span(shedX0, g.minZ + 1, g.maxX - 1, g.maxZ - 1), p.hi);
            Put(p, F(PitGreenhouse.ShedDef), g.maxX - 2, cz + 10);
            Put(p, F("Wheelbarrow"), g.maxX - 6, cz + 7);
            Put(p, butt, g.maxX - 2, cz + 4);
            for (int z = cz + 16; z <= cz + 22; z += 2) Put(p, F("GardenTools"), g.maxX - 1, z);
            for (int x = shedX0 + 2; x <= g.maxX - 4; x += 2) Most(p, bench, x, cz + 20, 0.9f);
            for (int z = cz - 30; z <= cz - 18; z++) Most(p, bench, g.maxX - 1, z, 0.85f);
            Put(p, F("Wheelbarrow"), shedX0 + 4, cz - 26);
            // (round 106) the greenhouse stood in bare silt: now it stands in its market garden, hedged fields to the north and
            // south of the glass and either end where there is room
            V_Around(p, new List<CellRect> { g }, new List<CellRect>());
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }

        // THE DROWNED PHOTOGRAPHER'S STUDIO. "Dark polished boards under painted backdrops gone soft and wavy with the
        // water, a balustrade, a garden, a sea, a velvet chair and a potted palm, and big wooden portrait cameras on
        // tripods with black cloths over their backs, their brass lenses all turned on the chair. On every wall, in
        // frames, photographs of people nobody knows, looking out. Now and then, somewhere, a flash."
        //  - the studio itself, round the hole: against its back wall the three painted backdrops side by side, the velvet
        //    chair in front of the middle one and the palm beside it, and the portrait cameras (PitStudio's) in two arcs
        //    all aimed at the chair, flash stands among them; a spare backdrop either side; photographs all round;
        //  - west of it the gallery of photographs, benches down the middle; east the retouching room, desks lit from below;
        //  - across the front: the waiting room (bentwood chairs, palms, photographs), the entrance hall with the desk, and
        //    the frame shop (photographs on stands in rows);
        //  - behind: the dressing room (rails of costumes, cheval glasses), two darkrooms under their red safelights
        //    (developing trays round the walls and down the middle) and the photographer's office.
        static void StudioLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            int cx = p.mid.x, cz = p.mid.z, bw = Mathf.Min(p.W - 40, 156);
            CellRect b = Span(cx - bw / 2, cz - 50, cx + bw / 2, Mathf.Min(p.H - 8, cz + 50));
            Walls(p, b, p.main);
            int front = cz - 13, back = cz + 28, wx = cx - 36, ex = cx + 36;
            HWall(p, b.minX, b.maxX, front); HWall(p, b.minX, b.maxX, back);
            VWall(p, wx, b.minZ, back); VWall(p, ex, b.minZ, back);
            int b1 = cx - 44, b2 = cx - 8, b3 = cx + 28;
            VWall(p, b1, back, b.maxZ); VWall(p, b2, back, b.maxZ); VWall(p, b3, back, b.maxZ);
            Gap(p, new IntVec3(cx, 0, b.minZ), true, 5);
            Gap(p, new IntVec3(cx, 0, front), true, 5);
            Gap(p, new IntVec3(wx, 0, b.minZ + 10), false, 3); Gap(p, new IntVec3(ex, 0, b.minZ + 10), false, 3);
            Gap(p, new IntVec3(wx, 0, cz), false, 3); Gap(p, new IntVec3(ex, 0, cz), false, 3);
            Gap(p, new IntVec3((b.minX + wx) / 2, 0, front), true, 3); Gap(p, new IntVec3((ex + b.maxX) / 2, 0, front), true, 3);
            Gap(p, new IntVec3((b.minX + b1) / 2, 0, back), true, 3);
            Gap(p, new IntVec3(b1 + 6, 0, back), true, 3);
            Gap(p, new IntVec3(b3 - 6, 0, back), true, 3);
            Gap(p, new IntVec3((b3 + b.maxX) / 2, 0, back), true, 3);
            ThingDef frames = F("PhotoFrames"), palm = F("PottedPalm"), chairs = F("BentwoodChair"), cam = F(PitStudio.CameraDef), flash = F("FlashStand"), trays = F("DevelopingTrays");
            CellRect studio = Span(wx, front, ex, back), west = Span(b.minX, front, wx, back), east = Span(ex, front, b.maxX, back);
            CellRect waiting = Span(b.minX, b.minZ, wx, front), hall = Span(wx, b.minZ, ex, front), shop = Span(ex, b.minZ, b.maxX, front);
            // the set: three backdrops, the chair, the palm; the cameras all turned on the chair
            PutBig(p, F("BackdropBalustrade"), new IntVec3(cx - 5, 0, back - 1));
            PutBig(p, F("BackdropGarden"), new IntVec3(cx, 0, back - 1));
            PutBig(p, F("BackdropSea"), new IntVec3(cx + 5, 0, back - 1));
            IntVec3 chair = new IntVec3(cx, 0, back - 4);
            Put(p, F("VelvetChair"), chair.x, chair.z);
            Put(p, palm, cx + 3, back - 3);
            Vector3 cv = p.V(chair);
            for (int k = 0; k < 7; k++) { IntVec3 c = (cv + Vector3Utility.FromAngleFlat(126f + k * 18f) * 8f).ToIntVec3(); Put(p, cam, c.x, c.z); }
            for (int k = 0; k < 6; k++) { IntVec3 c = (cv + Vector3Utility.FromAngleFlat(130f + k * 20f) * 13f).ToIntVec3(); Put(p, cam, c.x, c.z); }
            foreach (float a in new[] { 112f, 248f, 160f, 200f }) { IntVec3 c = (cv + Vector3Utility.FromAngleFlat(a) * 10.5f).ToIntVec3(); Put(p, flash, c.x, c.z); }
            PutBig(p, F("BackdropGarden"), new IntVec3(cx - 16, 0, back - 1));
            PutBig(p, F("BackdropSea"), new IntVec3(cx + 16, 0, back - 1));
            Put(p, palm, cx - 20, back - 2); Put(p, palm, cx + 20, back - 2);
            Put(p, flash, cx - 23, back - 6); Put(p, flash, cx + 23, back - 6);
            PutBig(p, F("BackdropBalustrade"), new IntVec3(cx - 20, 0, front + 1));
            Along(p, frames, studio, 5, 0.6f);
            // the gallery, west; the retouching room, east
            Along(p, frames, west, 2, 0.9f);
            for (int z = front + 6; z <= back - 6; z += 8) B_Row(p, F("Bench"), west.minX + 10, west.maxX - 10, z, 0.85f);
            for (int z = front + 6; z <= back - 5; z += 5)
                for (int x = east.minX + 5; x <= east.maxX - 4; x += 4) Most(p, F("RetouchingDesk"), x, z, 0.85f);
            Along(p, frames, east, 3, 0.7f);
            // across the front: the waiting room, the hall, the frame shop
            for (int z = waiting.minZ + 6; z <= waiting.maxZ - 6; z += 7)
                for (int x = waiting.minX + 6; x <= waiting.maxX - 6; x += 8) { Most(p, chairs, x, z, 0.85f); Most(p, chairs, x + 2, z, 0.85f); Most(p, palm, x + 1, z + 2, 0.5f); }
            Along(p, frames, waiting, 3, 0.8f);
            B_Row(p, F("Counter"), cx + 10, cx + 24, b.minZ + 8, 1f);
            Put(p, F("LedgerDesk"), cx + 17, b.minZ + 5);
            Put(p, palm, cx - 4, front - 2); Put(p, palm, cx + 4, front - 2);
            for (int x = cx - 30; x <= cx - 10; x += 4) Most(p, chairs, x, b.minZ + 10, 0.85f);
            Along(p, frames, hall, 3, 0.8f);
            // (round 54) the hall made a place to wait in: settees under the portraits, the hat stand and the umbrella stand
            // by the street door, the gasoliers overhead
            Put(p, F("UmbrellaStand"), cx - 5, b.minZ + 2); Put(p, F("HatStand"), cx + 5, b.minZ + 2);
            for (int z = b.minZ + 14; z <= front - 5; z += 6) { Most(p, F("Settee"), hall.minX + 3, z, 0.8f); Most(p, F("Settee"), hall.maxX - 3, z, 0.8f); }
            Put(p, F("Gasolier"), cx - 12, hall.CenterCell.z); Put(p, F("Gasolier"), cx + 12, hall.CenterCell.z);
            for (int z = shop.minZ + 5; z <= shop.maxZ - 4; z += 5) B_Row(p, frames, shop.minX + 5, shop.maxX - 5, z, 0.8f);
            Put(p, F("Counter"), shop.minX + 3, shop.minZ + 3);
            // behind: dressing room, two darkrooms, the office
            CellRect dress = Span(b.minX, back, b1, b.maxZ), dark1 = Span(b1, back, b2, b.maxZ), dark2 = Span(b2, back, b3, b.maxZ), office = Span(b3, back, b.maxX, b.maxZ);
            Along(p, F("CostumeRail"), dress, 3, 0.85f);
            for (int x = dress.minX + 6; x <= dress.maxX - 6; x += 6) Most(p, F("ChevalGlass"), x, dress.CenterCell.z, 0.9f);
            Put(p, chairs, dress.CenterCell.x, dress.minZ + 4);
            foreach (CellRect d in new[] { dark1, dark2 })
            {
                Along(p, trays, d, 2, 0.9f);
                B_Row(p, trays, d.minX + 6, d.maxX - 6, d.CenterCell.z, 0.85f);
            }
            for (int x = office.minX + 6; x <= office.maxX - 6; x += 8) Most(p, F("LedgerDesk"), x, office.CenterCell.z, 0.8f);
            Along(p, frames, office, 3, 0.8f);
            Put(p, chairs, office.maxX - 4, office.maxZ - 4);
            Put(p, cam, office.minX + 4, office.maxZ - 3);                   // an old one, put away
            // (round 85) the studio stands in its town: the high street past its door, the terraces whose people sat for it
            tTheatre = true;                                                                       // (round 138) the picture studio stands in theatre-land
            T_Around(p, new List<CellRect> { b });
            // (round 523) the set and the hall were still bare boards round the hole: on the set, the props the sitters held
            // (a rocking horse, a parasol, a hoop, a stuffed gull) left where they were put down, and the glass negatives
            // dropped and broken; in the hall, the cabinet portraits nobody came back for, fallen in drifts. Clear of the
            // middle, the walls, the doors and anything standing
            ThingDef propsDef = F("PortraitProps"), negsDef = F("GlassNegatives"), cardsDef = F("CabinetCards");
            CellRect[] rooms = { studio, hall };
            for (int ri = 0; ri < rooms.Length; ri++)
            {
                CellRect room = rooms[ri];
                for (int z = room.minZ + 3; z <= room.maxZ - 3; z += 4)
                    for (int x = room.minX + 3; x <= room.maxX - 3; x += 4)
                    {
                        IntVec3 c = new IntVec3(x + Rand.RangeInclusive(-1, 1), 0, z + Rand.RangeInclusive(-1, 1));
                        if (!p.In(c) || c.DistanceToEdge(p.map) < 7 || p.Middle(c) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                        if (c.InHorDistOf(p.mid, p.keep + 3f)) continue;
                        ThingDef what;
                        if (ri == 1) what = Chance(0.5f) ? cardsDef : null;
                        else { float r = Rand.Value; what = r < 0.3f ? propsDef : r < 0.62f ? negsDef : null; }
                        if (what == null) continue;
                        int near = 0;
                        for (int dx = -4; dx <= 4; dx++)
                            for (int dz = -4; dz <= 4; dz++)
                            {
                                IntVec3 n = new IntVec3(c.x + dx, 0, c.z + dz);
                                if (n.InBounds(p.map) && n.GetEdifice(p.map) != null) near++;
                            }
                        if (near >= 3) continue;
                        bool ok = true;
                        for (int dx = -1; dx <= 1 && ok; dx++)
                            for (int dz = -1; dz <= 1 && ok; dz++)
                            {
                                IntVec3 q = new IntVec3(c.x + dx, 0, c.z + dz);
                                if (!q.InBounds(p.map) || q.GetEdifice(p.map) != null) ok = false;
                            }
                        if (!ok || !G_Room(p, what, c, 0) || !G_Joined(p, c, 60)) continue;
                        Put(p, what, c.x, c.z);
                    }
            }
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }

        // THE DROWNED ROLLER RINK. "An oval of pale maple boards gone soft and silvery, a low rail all the way round worn
        // smooth by hands, a mirrorball hanging dark from the roof, a rink organ against one wall with its pipes full of
        // sea, and skate-hire counters with pairs of old skates in pigeonholes behind them, laces trailing."
        //  - one great hall; the rink a long oval of maple round the hole, its rail all the way round with six ways on;
        //    the mirrorball hanging dark over the boards;
        //  - north, the organ on its platform against the wall, the gallery of benches before it;
        //  - south, the skate hire: counters (PitRink's) along a long counter, skates in pigeonholes behind on the wall,
        //    benches to lace up on;
        //  - west, the way in: the doors, the ticket booths, benches down the wall;
        //  - east, the snack bar: a counter and soda fountains against the wall, little tables and chairs.
        static void RinkLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 34, 216), Mathf.Min(p.H - 40, 156));
            Walls(p, b, p.hi);
            int cx = p.mid.x, cz = p.mid.z;
            float a = b.Width / 2 - 30, bb = b.Height / 2 - 28;
            foreach (IntVec3 c in b.ContractedBy(1)) if (B_InEllipse(c.x, c.z, cx, cz, a + 1f, bb + 1f) && !p.Middle(c)) p.Floor(c, p.main);
            // the rail
            ThingDef rail = F("RinkRail");
            float[] ways = { 0f, 180f, 60f, 120f, 240f, 300f };
            List<Vector3> gaps = new List<Vector3>();
            foreach (float g in ways) gaps.Add(new Vector3(cx + 0.5f + Mathf.Cos(g * Mathf.Deg2Rad) * (a + 1.5f), 0f, cz + 0.5f + Mathf.Sin(g * Mathf.Deg2Rad) * (bb + 1.5f)));
            HashSet<IntVec3> done = new HashSet<IntVec3>();
            for (float t = 0f; t < 360f; t += 0.08f)
            {
                IntVec3 c = new IntVec3(Mathf.FloorToInt(cx + 0.5f + Mathf.Cos(t * Mathf.Deg2Rad) * (a + 1.5f)), 0, Mathf.FloorToInt(cz + 0.5f + Mathf.Sin(t * Mathf.Deg2Rad) * (bb + 1.5f)));
                if (!done.Add(c)) continue;
                bool gap = false;
                foreach (Vector3 g in gaps) if ((p.V(c) - g).magnitude < 2.6f) gap = true;
                if (!gap) Put(p, rail, c.x, c.z);
            }
            Put(p, F("HangingMirrorball"), cx + 14, cz + 2);
            // the organ and the gallery, north
            Fill(p, Span(cx - 8, b.maxZ - 6, cx + 8, b.maxZ - 1), p.main);
            PutBig(p, F("RinkOrgan"), new IntVec3(cx, 0, b.maxZ - 3));
            for (int z = b.maxZ - 10; z >= b.maxZ - 19; z -= 3)
                for (int x = cx - 64; x <= cx + 64; x++)
                    if (Mathf.Abs(x - cx) >= 10 && (x - cx + 64) % 16 < 13 && !B_InEllipse(x, z, cx, cz, a + 3f, bb + 3f)) Most(p, F("Bench"), x, z, 0.92f);
            // the skate hire, south
            ThingDef hire = F(PitRink.CounterDef), counter = F("Counter");
            for (int x = cx - 34; x <= cx + 34; x++) Put(p, (x - cx + 34) % 8 == 4 ? hire : counter, x, b.minZ + 10);
            B_Row(p, F("SkateRack"), cx - 36, cx + 36, b.minZ + 1, 0.92f);
            for (int z = b.minZ + 14; z <= b.minZ + 17; z += 3)
                for (int x = cx - 44; x <= cx + 44; x++)
                    if ((x - cx + 44) % 12 < 9 && !B_InEllipse(x, z, cx, cz, a + 3f, bb + 3f)) Most(p, F("Bench"), x, z, 0.9f);
            // the way in, west
            Gap(p, new IntVec3(b.minX, 0, cz), false, 5);
            Gap(p, new IntVec3(b.minX, 0, cz + 40), false, 3);
            Put(p, F("TicketBooth"), b.minX + 5, cz - 6); Put(p, F("TicketBooth"), b.minX + 5, cz + 6);
            for (int z = b.minZ + 4; z <= b.maxZ - 4; z += 8) if (Mathf.Abs(z - cz) > 12 && Mathf.Abs(z - cz - 40) > 4 && z < b.maxZ - 24) B_Col(p, F("Bench"), b.minX + 1, z, z + 4, 0.9f);
            // the cloakroom in the north-west corner (round 42 of the perfect cesspit): its counter across the front, the
            // coats still on their rails behind it, an umbrella stand by the hatch
            CellRect cloak = Span(b.minX, b.maxZ - 22, b.minX + 22, b.maxZ);
            if (!B_InEllipse(cloak.maxX, cloak.minZ, cx, cz, a + 4f, bb + 4f) && cloak.minZ > cz + 44)
            {
                foreach (IntVec3 c in cloak.ContractedBy(1)) p.Clear(c);
                HWall(p, cloak.minX, cloak.maxX, cloak.minZ); VWall(p, cloak.maxX, cloak.minZ, cloak.maxZ);
                Gap(p, new IntVec3(cloak.maxX, 0, cloak.minZ + 4), false, 1);
                for (int x = cloak.minX + 2; x <= cloak.maxX - 4; x++) Put(p, counter, x, cloak.minZ + 4);
                for (int z = cloak.minZ + 8; z <= cloak.maxZ - 2; z += 4)
                    for (int x = cloak.minX + 2; x <= cloak.maxX - 3; x++) Most(p, F("CoatRail"), x, z, 0.8f);
                Put(p, F("UmbrellaStand"), cloak.maxX + 2, cloak.minZ + 2);
            }
            // the snack bar, east
            Gap(p, new IntVec3(b.maxX, 0, cz - 40), false, 3);
            B_Col(p, counter, b.maxX - 4, cz - 14, cz + 14, 1f);
            for (int z = cz - 12; z <= cz + 12; z += 4) Put(p, F("SodaFountain"), b.maxX - 1, z);
            for (int x = b.maxX - 24; x <= b.maxX - 10; x += 7)
                for (int z = cz - 26; z <= cz + 26; z += 7)
                {
                    if (B_InEllipse(x, z, cx, cz, a + 4f, bb + 4f) || !Chance(0.85f)) continue;
                    Put(p, F("RinkTable"), x, z); Most(p, F("BentwoodChair"), x - 1, z, 0.8f); Most(p, F("BentwoodChair"), x + 1, z, 0.8f);
                }
            // (round 83) the rink stands in its town: the street past its doors, the terraces round about, the back lanes
            tTheatre = true;                                                                       // (round 138) the rink stands in theatre-land
            T_Around(p, new List<CellRect> { b });
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
            // (round 389) what the skaters dropped going round, out on the maple inside the rail: a skate with a wheel off,
            // spilled popcorn, a snapped string of beads. On a six-cell grid, never by the mirrorball or the middle.
            ThingDef leave = F("RinkLeavings");
            for (int gx = cx - (int)a; leave != null && gx <= cx + (int)a; gx += 6)
                for (int gz = cz - (int)bb; gz <= cz + (int)bb; gz += 6)
                {
                    IntVec3 c = new IntVec3(gx + Rand.RangeInclusive(-2, 2), 0, gz + Rand.RangeInclusive(-2, 2));
                    if (!c.InBounds(p.map) || !B_InEllipse(c.x, c.z, cx, cz, a - 2f, bb - 2f) || c.GetTerrain(p.map) != p.main) continue;
                    if (p.Middle(c) || c.InHorDistOf(new IntVec3(cx + 14, 0, cz + 2), 3f) || p.Solid(c) || c.GetEdifice(p.map) != null) continue;
                    if (!Chance(0.55f) || !G_Room(p, leave, c, 1) || !G_Joined(p, c, 60)) continue;
                    Put(p, leave, c.x, c.z);
                }
            // (round 389) the corners between the rail and the walls, where people sat to lace up: a little table and its
            // chairs, or a bench, every eight cells or so, and the odd thing dropped there too.
            ThingDef rtable = F("RinkTable"), chair = F("BentwoodChair"), bench = F("Bench");
            for (int gx = b.minX + 6; gx <= b.maxX - 6; gx += 8)
                for (int gz = b.minZ + 6; gz <= b.maxZ - 6; gz += 8)
                {
                    IntVec3 c = new IntVec3(gx + Rand.RangeInclusive(-1, 1), 0, gz + Rand.RangeInclusive(-1, 1));
                    if (!c.InBounds(p.map) || B_InEllipse(c.x, c.z, cx, cz, a + 6f, bb + 6f) || c.GetTerrain(p.map) == p.main) continue;
                    if (p.Solid(c) || c.GetEdifice(p.map) != null || !Chance(0.7f)) continue;
                    int r = Rand.Range(0, 10);
                    if (r < 5 && rtable != null && G_Room(p, rtable, c, 2) && G_Joined(p, c, 60))
                    {
                        Put(p, rtable, c.x, c.z);
                        IntVec3 l = c + IntVec3.West, rr = c + IntVec3.East;
                        if (chair != null && !p.Solid(l) && l.GetEdifice(p.map) == null && G_Room(p, chair, l, 0) && G_Joined(p, l, 60)) Put(p, chair, l.x, l.z);
                        if (chair != null && !p.Solid(rr) && rr.GetEdifice(p.map) == null && G_Room(p, chair, rr, 0) && G_Joined(p, rr, 60)) Put(p, chair, rr.x, rr.z);
                    }
                    else if (r < 8 && bench != null && G_Room(p, bench, c, 2) && G_Joined(p, c, 60)) Put(p, bench, c.x, c.z);
                    else if (leave != null && G_Room(p, leave, c, 1) && G_Joined(p, c, 60)) Put(p, leave, c.x, c.z);
                }
        }

        // THE DROWNED CHEMIST'S SHOP. "Dark polished boards, little wooden drawers to the ceiling each with a porcelain
        // label in faded gold, great glass carboys of coloured water in the window, green and red and blue, still throwing
        // their coloured light across the floor, a brass weighing machine you stand on, and dispensing counters with a bell
        // and a pestle and mortar and rows of stoppered jars of things nobody can name."
        //  - the shop, a great dark room round the hole: the carboys in a row all along the front window, lit; the
        //    weighing machine by the door and a bench to wait on; a U of counters, the dispensing counters (PitChemist's)
        //    set along them; behind them, on every wall, the drawers to the ceiling; shelves of stoppered jars in rows in
        //    the middle of the floor, a clear way from the door to the hole;
        //  - behind, through the back: the dispensary (drawers round the walls, a dispensing bench), the laboratory
        //    (retorts on their benches) and the stockroom (shelves of jars in rows).
        static void ChemistLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 36, 172), Mathf.Min(p.H - 48, 128));
            Walls(p, b, p.main);
            int cx = p.mid.x, cz = p.mid.z, back = cz + 26, x1 = cx - 28, x2 = cx + 28;
            HWall(p, b.minX, b.maxX, back);
            VWall(p, x1, back, b.maxZ); VWall(p, x2, back, b.maxZ);
            Gap(p, new IntVec3(cx, 0, b.minZ), true, 5);
            Gap(p, new IntVec3((b.minX + x1) / 2, 0, back), true, 3); Gap(p, new IntVec3(cx, 0, back), true, 3); Gap(p, new IntVec3((x2 + b.maxX) / 2, 0, back), true, 3);
            Gap(p, new IntVec3(x1, 0, (back + b.maxZ) / 2), false, 3); Gap(p, new IntVec3(x2, 0, (back + b.maxZ) / 2), false, 3);
            // the window
            Fill(p, Span(b.minX + 1, b.minZ + 1, b.maxX - 1, b.minZ + 2), p.hi);
            string[] carboys = { "CarboyRed", "CarboyGreen", "CarboyBlue" };
            int n = 0;
            for (int x = b.minX + 2; x <= b.maxX - 2; x += 3) if (Mathf.Abs(x - cx) > 4) Put(p, F(carboys[n++ % 3]), x, b.minZ + 1);
            Put(p, F("WeighingMachine"), cx + 6, b.minZ + 5);
            B_Row(p, F("Bench"), cx - 12, cx - 7, b.minZ + 5, 1f);
            // the counters, the drawers
            ThingDef disp = F(PitChemist.CounterDef), counter = F("Counter"), drawers = F("ApothecaryDrawers"), jars = F("JarShelf");
            int ci = 0;
            for (int z = b.minZ + 14; z <= back - 9; z++) { Put(p, ci++ % 7 == 3 ? disp : counter, b.minX + 9, z); Put(p, ci % 7 == 3 ? disp : counter, b.maxX - 9, z); }
            for (int x = b.minX + 9; x <= b.maxX - 9; x++) { if (Mathf.Abs(x - (cx - 40)) <= 1 || Mathf.Abs(x - (cx + 40)) <= 1) continue; Put(p, ci++ % 7 == 3 ? disp : counter, x, back - 9); }
            B_Col(p, drawers, b.minX + 1, b.minZ + 4, back - 1, 1f);
            B_Col(p, drawers, b.maxX - 1, b.minZ + 4, back - 1, 1f);
            B_Row(p, drawers, b.minX + 2, b.maxX - 2, back - 1, 1f);
            // the jars in the middle of the floor
            // (round 29 of the perfect cesspit: fewer of them, in short island cases with a way round each, and the
            //  customers' chairs at the counters; it was 1300 shelves of jars, a warehouse, not a shop)
            for (int z = b.minZ + 18; z <= back - 15; z += 9)
                for (int x = b.minX + 18; x <= b.maxX - 18; x++)
                {
                    if (Mathf.Abs(x - cx) < 6 || (x - b.minX) % 16 >= 6 || new IntVec3(x, 0, z).InHorDistOf(p.mid, 16f)) continue;
                    Most(p, jars, x, z, 0.85f);
                }
            for (int z = b.minZ + 16; z <= back - 11; z += 5) { Most(p, F("BentwoodChair"), b.minX + 11, z, 0.6f); Most(p, F("BentwoodChair"), b.maxX - 11, z, 0.6f); }
            for (int z = b.minZ + 22; z <= back - 13; z += 18)
                for (int x = b.minX + 24; x <= b.maxX - 24; x += 24) if (!new IntVec3(x, 0, z).InHorDistOf(p.mid, 16f)) Most(p, F("Gasolier"), x, z, 0.9f);   // the gasoliers over the shop (round 35)
            // the back rooms
            CellRect dispensary = Span(b.minX, back, x1, b.maxZ), lab = Span(x1, back, x2, b.maxZ), stock = Span(x2, back, b.maxX, b.maxZ);
            Along(p, drawers, dispensary, 1, 0.9f);
            B_Row(p, counter, dispensary.minX + 8, dispensary.maxX - 8, dispensary.CenterCell.z, 1f);
            for (int z = dispensary.minZ + 4; z <= dispensary.maxZ - 4; z += 8) if (Mathf.Abs(z - dispensary.CenterCell.z) > 2) B_Row(p, jars, dispensary.minX + 6, dispensary.maxX - 6, z, 0.85f);
            Put(p, disp, dispensary.CenterCell.x, dispensary.CenterCell.z);
            for (int z = lab.minZ + 5; z <= lab.maxZ - 4; z += 6) { B_Row(p, F("RetortBench"), lab.minX + 5, lab.CenterCell.x - 3, z, 0.9f); B_Row(p, F("RetortBench"), lab.CenterCell.x + 3, lab.maxX - 5, z, 0.9f); }
            Along(p, jars, lab, 4, 0.6f);
            for (int z = stock.minZ + 3; z <= stock.maxZ - 2; z += 4)
                for (int x = stock.minX + 3; x <= stock.maxX - 3; x++) if ((x - stock.minX) % 18 < 14) Most(p, jars, x, z, 0.75f);
            // the poisons cupboards and the locked medicine cabinets (medicine), in the dispensary and the stockroom
            ThingDef cab = F("MedicineCabinet");
            for (int x = dispensary.minX + 6; x <= dispensary.maxX - 6; x += 6) Most(p, cab, x, dispensary.CenterCell.z - 2, 0.85f);
            for (int z = stock.minZ + 4; z <= stock.maxZ - 4; z += 5) Most(p, cab, stock.maxX - 1, z, 0.7f);
            // (round 83) the chemist's stands in its town: the high street past its window of carboys, the terraces round about
            tHighStreet = true;                                                                    // (round 135) the chemist's stands on a high street
            T_Around(p, new List<CellRect> { b });
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }

        // THE DROWNED TAILOR'S SHOP. "Honey-coloured boards dusted with chalk, bolts of cloth stacked to the ceiling in
        // every colour gone grey with the water, tailor's dummies standing about in half-finished suits with the tacking
        // still in, long cutting tables with chalk and shears and a pattern book laid out on them, tape measures hanging
        // from every hook, and at the back a fitting room with a curtain and a three-way mirror."
        //  - the shop front: dummies in the window, a long counter with the cloth stacked on the wall behind it, chairs
        //    and a cheval glass for the customers, tape measures on the walls;
        //  - the cutting room round the hole: long cutting tables (PitTailor's) in rows, dummies in half-finished suits
        //    standing about between them, bolts of cloth to the ceiling down both walls, tape measures along the back;
        //  - behind: the sewing room (machines in rows), the cloth store (shelves of bolts), and at the east end the
        //    fitting room, its curtain drawn half across, the three-way mirror inside, with a little waiting room before it.
        static void TailorLayout(PitPlan p)
        {
            p.ownExtras = true;
            p.NoiseFloor(0.05f);
            CellRect b = Centred(p, Mathf.Min(p.W - 36, 176), Mathf.Min(p.H - 48, 128));
            Walls(p, b, p.main);
            int cx = p.mid.x, cz = p.mid.z, front = b.minZ + 22, back = b.maxZ - 26, x1 = cx - 30, x2 = cx + 34, x3 = b.maxX - 22;
            HWall(p, b.minX, b.maxX, front); HWall(p, b.minX, b.maxX, back);
            VWall(p, x1, back, b.maxZ); VWall(p, x2, back, b.maxZ); VWall(p, x3, back, b.maxZ);
            foreach (int dx in new[] { cx, cx - 56, cx + 56 }) Gap(p, new IntVec3(dx, 0, b.minZ), true, 3);
            foreach (int dx in new[] { cx, cx - 50, cx + 50 }) Gap(p, new IntVec3(dx, 0, front), true, 3);
            Gap(p, new IntVec3((b.minX + x1) / 2, 0, back), true, 3); Gap(p, new IntVec3(cx, 0, back), true, 3); Gap(p, new IntVec3((x2 + x3) / 2, 0, back), true, 3);
            ThingDef bolts = F("ClothBolts"), dummy = F("HalfSuitDummy"), tapes = F("TapeMeasures"), table = F(PitTailor.TableDef), arm = F("BentwoodChair");
            // the shop front
            Fill(p, Span(b.minX + 1, b.minZ + 1, b.maxX - 1, b.minZ + 3), p.hi);
            for (int x = b.minX + 3; x <= b.maxX - 3; x += 5) Put(p, dummy, x, b.minZ + 2);
            for (int x = cx - 36; x <= cx + 36; x++) if (Mathf.Abs(x - cx) > 2) Put(p, F("Counter"), x, front - 7);
            B_Row(p, bolts, cx - 40, cx + 40, front - 1, 0.95f);
            foreach (int s in new[] { -1, 1 })
            {
                int wx = cx + s * 62;
                Put(p, arm, wx - 2, front - 10); Put(p, arm, wx + 2, front - 10); Put(p, F("ChevalGlass"), wx, front - 2);
                Put(p, F("PottedPalm"), wx + s * 8, front - 3);
            }
            Along(p, tapes, Span(b.minX, b.minZ, b.maxX, front), 7, 0.6f);
            // the cutting room
            CellRect cut = Span(b.minX, front, b.maxX, back);
            B_Col(p, bolts, b.minX + 1, front + 1, back - 1, 0.92f);
            B_Col(p, bolts, b.maxX - 1, front + 1, back - 1, 0.92f);
            for (int x = b.minX + 2; x <= b.maxX - 2; x += 4) Most(p, tapes, x, back - 1, 0.75f);
            for (int z = front + 6; z <= back - 6; z += 7)
                for (int x = b.minX + 10; x + 7 <= b.maxX - 8; x += 14)
                {
                    if (new IntVec3(x + 3, 0, z).InHorDistOf(p.mid, 15f) || !Chance(0.92f)) continue;
                    for (int k = 0; k < 8; k++) { Put(p, table, x + k, z); Put(p, table, x + k, z + 1); }
                    if (Chance(0.45f)) Put(p, dummy, x + Rand.Range(1, 7), z + 3);
                    if (Chance(0.25f)) Put(p, dummy, x - 2, z + Rand.Range(-1, 3));
                }
            // the gasoliers over the cutting room, in the aisles between the tables (round 35, lit at night)
            for (int z = front + 10; z <= back - 4; z += 14)
                for (int x = b.minX + 19; x <= b.maxX - 8; x += 28) if (!new IntVec3(x, 0, z).InHorDistOf(p.mid, 15f)) Most(p, F("Gasolier"), x, z, 0.9f);
            // behind: the sewing room, the cloth store, the fitting room
            CellRect sew = Span(b.minX, back, x1, b.maxZ), store = Span(x1, back, x2, b.maxZ), lobby = Span(x2, back, x3, b.maxZ), fit = Span(x3, back, b.maxX, b.maxZ);
            for (int z = sew.minZ + 4; z <= sew.maxZ - 3; z += 4)
                for (int x = sew.minX + 4; x <= sew.maxX - 4; x += 3) Most(p, F("SewingMachine"), x, z, 0.88f);
            Along(p, tapes, sew, 5, 0.5f);
            for (int z = store.minZ + 3; z <= store.maxZ - 2; z += 3)
                for (int x = store.minX + 3; x <= store.maxX - 3; x++) if ((x - store.minX) % 16 < 12) Most(p, bolts, x, z, 0.93f);
            Put(p, arm, lobby.minX + 4, lobby.maxZ - 3); Put(p, arm, lobby.minX + 7, lobby.maxZ - 3); Put(p, F("PottedPalm"), lobby.minX + 2, lobby.maxZ - 2);
            Along(p, tapes, lobby, 5, 0.6f);
            int mz = fit.CenterCell.z;
            for (int z = mz - 1; z <= mz + 1; z++) p.Clear(new IntVec3(x3, 0, z));
            Put(p, F("FittingCurtain"), x3, mz + 1); Put(p, F("FittingCurtain"), x3, mz - 1);
            Put(p, F("ThreeWayMirror"), fit.CenterCell.x + 2, fit.maxZ - 2);
            Put(p, arm, fit.maxX - 3, fit.minZ + 3);
            Put(p, tapes, fit.maxX - 1, mz);
            Put(p, dummy, fit.minX + 3, fit.maxZ - 2);
            // (round 53) the waiting room: the rails of finished orders waiting to be called for, each with its ticket, and
            // chairs for the customers; in the fitting room a chair and a cheval glass by the mirror
            for (int z = lobby.minZ + 3; z <= lobby.maxZ - 6; z += 4)
                for (int x = lobby.minX + 10; x <= lobby.maxX - 3; x++) Most(p, F("CoatRail"), x, z, 0.85f);
            for (int z = lobby.minZ + 3; z <= lobby.maxZ - 6; z += 3) Most(p, F("BentwoodChair"), lobby.minX + 2, z, 0.8f);
            Put(p, F("BentwoodChair"), fit.CenterCell.x - 3, fit.maxZ - 2);
            Put(p, F("ChevalGlass"), fit.maxX - 2, fit.maxZ - 2);
            // (round 85) the tailor's stands in its town: the high street past its window, the terraces round about
            tHighStreet = true;                                                                    // (round 135) the tailor's stands on a high street
            T_Around(p, new List<CellRect> { b });
            ClearDoors(p);
            Unshut(p);
            p.Rim(4f);
        }
    }
}
