// THE STRAND (the cesspit's surface). At dawn, on about two days in three, the crystal water leaves something on the
// cesspit's beach, at the edge of the water: what is growing and swimming in the first layer down as it is this
// season, so a colonist walking the sand can tell what is below before anyone dives.
//  - Mostly a handful of layer 1's own plant, torn loose (the harvest of the plant of the biome layer 1 is now).
//  - Sometimes one of layer 1's day fish, washed up dead (never a rare visitor).
//  - Now and then a little of a deeper layer's plant (layers 2 to 4, as they are this season), come up a long way.
// A message names the find and the place below it came from. From PitBottles' hourly tick, at six in the morning.
// ErrorOnce 81224378. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitStrand
    {
        public static void Dawn()
        {
            Map m = CesspitDiving.Surface();
            if (m == null || GenLocalDate.HourOfDay(m) != 6) return;
            if (!Rand.Chance(0.65f)) return;
            int season = PitBiomes.SeasonNow();
            PitBiome top = PitBiomes.For(1, season);
            if (top == null) return;

            Thing t = null;
            PitBiome from = top;
            float r = Rand.Value;
            if (r < 0.25f) t = DeadFish(top);
            else if (r < 0.35f)
            {
                from = PitBiomes.For(Rand.RangeInclusive(2, 4), season);
                t = from == null ? null : Harvest(from, 1, 2);
            }
            if (t == null) { from = top; t = Harvest(top, 2, 5); }
            if (t == null) return;

            IntVec3 at;
            if (!PitBottles.Shore(m, out at)) return;
            if (!GenPlace.TryPlaceThing(t, at, m, ThingPlaceMode.Near)) return;
            string what = t.stackCount > 1 ? t.stackCount + " " + t.def.label : Find.ActiveLanguageWorker.WithIndefiniteArticle(t.def.label);
            string deep = from.depth > 1 ? ", come up a long way from " + from.name + " on layer " + from.depth : ", washed up from " + from.name + " below";
            Messages.Message("At dawn the cesspit has left something on its strand: " + what + deep + ".", new LookTargets(t), MessageTypeDefOf.NeutralEvent, false);
        }

        // a handful of the harvest of the biome's own plant
        static Thing Harvest(PitBiome b, int min, int max)
        {
            ThingDef plant = PlantOf(b);
            if (plant == null || plant.plant == null || plant.plant.harvestedThingDef == null) return null;
            Thing t = ThingMaker.MakeThing(plant.plant.harvestedThingDef);
            t.stackCount = UnityEngine.Mathf.Min(Rand.RangeInclusive(min, max), t.def.stackLimit);
            return t;
        }

        // one of the biome's day fish, dead on the sand (as its fish item); never its rare visitor
        static Thing DeadFish(PitBiome b)
        {
            var l = new List<ThingDef>();
            for (int i = 0; i < b.day.Length; i++)
            {
                if (PitBiomes.IsRare(b.day[i])) continue;
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(b.day[i]);
                if (d != null && d.category == ThingCategory.Item) l.Add(d);
            }
            if (l.Count == 0) return null;
            return ThingMaker.MakeThing(l.RandomElement());
        }

        // the plant the biome's map generator grows (GenStep_CesspitLayer.plant)
        static ThingDef PlantOf(PitBiome b)
        {
            MapGeneratorDef g = b.Generator;
            if (g == null || g.genSteps == null) return null;
            for (int i = 0; i < g.genSteps.Count; i++)
            {
                GenStepDef s = g.genSteps[i];
                GenStep_CesspitLayer gl = s == null ? null : s.genStep as GenStep_CesspitLayer;
                if (gl != null && !gl.plant.NullOrEmpty()) return DefDatabase<ThingDef>.GetNamedSilentFail(gl.plant);
            }
            return null;
        }
    }
}
