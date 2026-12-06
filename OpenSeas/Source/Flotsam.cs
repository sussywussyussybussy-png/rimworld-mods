// Flotsam: things drifting in from the open sea - driftwood, bits of lost cargo, now and then a bottle with a note.
// They appear on open water near the edge the swell comes from and drift along with it. What reaches land washes
// up and stays; what drifts off the far edge is gone. They arrive forbidden, so nobody swims out for a plank
// unless you say so.
using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class Flotsam
    {
        class Kind
        {
            public string def; public int min, max; public float weight; public string label;
            public Kind(string d, int a, int b, float w, string l) { def = d; min = a; max = b; weight = w; label = l; }
        }

        static readonly Kind[] Single =
        {
            new Kind("WoodLog", 8, 35, 40f, "driftwood"),
            new Kind("Cloth", 6, 25, 8f, "a tangle of sailcloth"),
            new Kind("Hay", 10, 30, 3f, "a mat of floating weed"),
        };

        static readonly Kind[] Cargo =
        {
            new Kind("Steel", 10, 35, 10f, null),
            new Kind("MealSurvivalPack", 2, 6, 6f, null),
            new Kind("Silver", 20, 90, 6f, null),
            new Kind("MedicineHerbal", 2, 5, 5f, null),
            new Kind("MedicineIndustrial", 1, 3, 2f, null),
            new Kind("Chemfuel", 8, 30, 5f, null),
            new Kind("ComponentIndustrial", 1, 3, 3f, null),
            new Kind("Beer", 3, 10, 3f, null),
            new Kind("Pemmican", 10, 30, 4f, null),
            new Kind("Gold", 2, 10, 0.8f, null),
        };

        static readonly string[] Notes =
        {
            "\"If anyone finds this - the island has fresh water on the north side. Tell my sister I made it.\"",
            "\"Day 41. The gulls know where the fish are. Follow the gulls.\"",
            "\"To whoever reads this: the big one surfaces at dusk. Don't be on the water when it does.\"",
            "\"We traded everything for this boat and it leaks. Worth it.\"",
            "A child's drawing of a whale, and a single word: \"friend\".",
            "\"The sea took the cargo but not the crew. Owed: 40 silver to the Hollow Reef traders. Sorry.\"",
            "\"Storm season is coming early this year. Tie everything down.\"",
            "A map of somewhere, too waterlogged to read.",
        };

        public static void Tick(Events ev)
        {
            Map map = ev.map;
            float rate = OpenSeasMod.Settings.flotsam;
            ev.flotsam.RemoveAll(t => t == null || t.Destroyed || !t.Spawned || t.Map != map || t.IsInAnyStorage());
            float I = SwellField.Intensity(map);
            Vector2 d = SwellField.DirVector(map, false);
            for (int i = ev.flotsam.Count - 1; i >= 0; i--)
            {
                Thing t = ev.flotsam[i];
                if (!Sea.IsSeaWater(t.Position, map) && !map.terrainGrid.TerrainAt(t.Position).IsWater) { ev.flotsam.RemoveAt(i); continue; }  // washed ashore
                if (!Rand.Chance(Mathf.Clamp(0.25f + 0.2f * I, 0.15f, 0.8f))) continue;
                Vector2 jitter = new Vector2(Rand.Range(-0.6f, 0.6f), Rand.Range(-0.6f, 0.6f));
                IntVec3 step = Mover.StepFor(d + jitter);
                IntVec3 next = t.Position + step;
                if (!next.InBounds(map) || !Bands.InSea(map, next))
                {
                    { ev.flotsam.RemoveAt(i); t.Destroy(DestroyMode.Vanish); }   // gone out to sea
                    continue;
                }
                Mover.TryShove(t, step, 1, true);
            }
            if (rate <= 0f || ev.flotsam.Count >= 20) return;
            if (!Rand.MTBEventOccurs(0.7f / rate, 60000f, 120f)) return;
            Spawn(ev, d);
        }

        static void Spawn(Events ev, Vector2 swell)
        {
            Map map = ev.map;
            IntVec3 cell;
            // Upstream edge: the side the swell comes from.
            // Edges of the sea itself (on a stacked map, the surface level - not the whole stack).
            CellRect sea = Bands.SeaRect(map);
            IntVec3 mid = Bands.SeaCenterCell(map);
            var edge = new List<IntVec3>();
            foreach (IntVec3 c in sea.EdgeCells)
                if (Sea.IsSeaWater(c, map) && map.pathing.Normal.pathGrid.Walkable(c)) edge.Add(c);
            if (!edge.Where(c => Vector2.Dot(new Vector2(c.x - mid.x, c.z - mid.z), swell) < 0f).TryRandomElement(out cell)
                && !edge.TryRandomElement(out cell))
                return;
            float roll = Rand.Value;
            if (roll < 0.04f) { Bottle(ev, cell); return; }
            if (roll < 0.22f) { Crate(ev, cell); return; }
            Kind k = Pick(Single);
            if (k != null) Place(ev, k, cell);
        }

        static Kind Pick(Kind[] kinds)
        {
            var ok = new List<Kind>();
            foreach (Kind k in kinds) if (DefDatabase<ThingDef>.GetNamedSilentFail(k.def) != null) ok.Add(k);
            Kind r;
            return ok.TryRandomElementByWeight(k => k.weight, out r) ? r : null;
        }

        static Thing Place(Events ev, Kind k, IntVec3 cell)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(k.def);
            if (def == null) return null;
            Thing t = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.DefaultStuffFor(def) : null);
            t.stackCount = Math.Min(def.stackLimit, Rand.RangeInclusive(k.min, k.max));
            Thing placed = GenSpawn.Spawn(t, cell, ev.map);
            placed.SetForbidden(true, false);
            ev.flotsam.Add(placed);
            return placed;
        }

        static void Crate(Events ev, IntVec3 cell)
        {
            Map map = ev.map;
            int n = Rand.RangeInclusive(2, 4);
            Thing first = null;
            for (int i = 0; i < n; i++)
            {
                Kind k = Pick(Cargo);
                if (k == null) continue;
                IntVec3 c = cell;
                for (int tries = 0; tries < 8; tries++)
                {
                    IntVec3 cand = cell + GenRadial.RadialPattern[Rand.RangeInclusive(0, 8)];
                    if (cand.InBounds(map) && Sea.IsSeaWater(cand, map) && map.pathing.Normal.pathGrid.Walkable(cand)) { c = cand; break; }
                }
                Thing t = Place(ev, k, c);
                if (first == null) first = t;
            }
            if (first != null)
                Messages.Message("Lost cargo is drifting in from the open sea.", first, MessageTypeDefOf.PositiveEvent, true);
        }

        static void Bottle(Events ev, IntVec3 cell)
        {
            Kind k = new Kind("Silver", 5, 25, 1f, null);
            Thing t = Place(ev, k, cell);
            if (t == null) return;
            Find.LetterStack.ReceiveLetter("Message in a bottle",
                "A corked bottle is bobbing in the swell. Inside, along with a few coins, is a note:\n\n" + Notes.RandomElement(),
                LetterDefOf.NeutralEvent, t);
        }
    }
}
