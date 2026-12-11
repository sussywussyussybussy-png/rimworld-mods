// THE CROCK (OS_PicklingCrock; Building_PicklingCrock; its storage is set up in BarProgress beside the ice box's).
// A stoneware pickling crock that is a store for fish. Fish put in it with nothing else needs no cook: after
// five days in the brine, up to twelve of the fish in it have become pickled fish (OS_Dish_Pickled, of normal
// quality, since nobody cooked it), set down beside the crock to be hauled off, and the count starts again for
// whatever is left. Fish does not go off while it is in the crock. Taking all the fish out starts the count
// again. A live fish is not pickled: it is left alone, and will die there as it would on a shelf. The inspect
// pane says how many fish are in the brine and how long is left.
// PUT UP FOR ANOTHER SEASON (round 1418): the cesspit's own fish (Fish_Pit_*) are not pickled. They lie in the brine
// as they are, kept, for as long as they are left, so a catch from one season's layer can be taken out in another
// for the pit counter's dishes that need it. They do not count toward the five days; the inspect pane lists them.
//
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_PicklingCrock : Building_Storage
    {
        public const int BrineTicks = 300000;       // five days
        public const int Batch = 12;
        public const string CrockName = "OS_PicklingCrock";

        int steeped;                                // ticks the fish now in the crock has lain there

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref steeped, "osSteeped");
        }

        // the dead fish in the brine
        List<Thing> Fish()
        {
            var found = new List<Thing>();
            if (!Spawned) return found;
            foreach (IntVec3 c in this.OccupiedRect())
            {
                List<Thing> here = c.GetThingList(Map);
                for (int i = 0; i < here.Count; i++)
                {
                    Thing t = here[i];
                    if (t == null || t.def.category != ThingCategory.Item || !FishTiers.AllFish.Contains(t.def)) continue;
                    CompRottable rot = t.TryGetComp<CompRottable>();
                    if (rot != null && rot.RotProgress < 0f) continue;         // a live one
                    found.Add(t);
                }
            }
            return found;
        }

        public static bool PitFish(Thing t) { return t != null && t.def.defName.StartsWith("Fish_Pit_"); }

        int Count(List<Thing> fish)
        {
            int n = 0;
            for (int i = 0; i < fish.Count; i++) n += fish[i].stackCount;
            return n;
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                List<Thing> all = Fish();
                if (all.Count == 0) { steeped = 0; return; }
                // the brine keeps it: what the warmth put on it in this time is taken off again
                float rate = GenTemperature.RotRateAtTemperature(Position.GetTemperature(Map));
                for (int i = 0; i < all.Count; i++)
                {
                    CompRottable rot = all[i].TryGetComp<CompRottable>();
                    if (rot != null && rate > 0f && rot.RotProgress > 0f) rot.RotProgress = Mathf.Max(0f, rot.RotProgress - 250f * rate);
                }
                List<Thing> fish = all.FindAll(delegate (Thing t) { return !PitFish(t); });   // the pit's own are kept, not pickled
                if (fish.Count == 0) { steeped = 0; return; }
                steeped += 250;
                if (steeped < BrineTicks) return;
                steeped = 0;
                ThingDef pickled = DefDatabase<ThingDef>.GetNamedSilentFail(Building_SushiBar.PickledName);
                if (pickled == null) return;
                int left = Batch, made = 0;
                Map map = Map; IntVec3 at = Position;
                for (int i = 0; i < fish.Count && left > 0; i++)
                {
                    Thing f = fish[i];
                    int n = Mathf.Min(left, f.stackCount);
                    ThingDef of = f.def;
                    if (n >= f.stackCount) f.Destroy(DestroyMode.Vanish); else f.SplitOff(n).Destroy(DestroyMode.Vanish);
                    Thing dish = ThingMaker.MakeThing(pickled);
                    dish.stackCount = Mathf.Min(n, pickled.stackLimit);
                    CompQuality q = dish.TryGetComp<CompQuality>();
                    if (q != null) q.SetQuality(QualityCategory.Normal, ArtGenerationContext.Colony);
                    CompIngredients ing = dish.TryGetComp<CompIngredients>();
                    if (ing != null) ing.RegisterIngredient(of);
                    GenPlace.TryPlaceThing(dish, at, map, ThingPlaceMode.Near);
                    made += dish.stackCount; left -= n;
                }
                if (made > 0) Messages.Message("The crock has stood five days: " + made + (made == 1 ? " dish" : " dishes") + " of pickled fish " + (made == 1 ? "is" : "are") + " ready, with no cook's work in " + (made == 1 ? "it" : "them") + ".", new LookTargets(at, map), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pickling crock: " + e, 81223681); }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string mine;
            List<Thing> all = Spawned ? Fish() : new List<Thing>();
            List<Thing> kept = all.FindAll(delegate (Thing t) { return PitFish(t); });
            int n = Count(all) - Count(kept), k = Count(kept);
            if (n == 0 && k == 0) mine = "Empty. Fish put in it is pickled in five days, twelve at a time.";
            else if (n == 0) mine = "";
            else mine = n + " fish in the brine" + (n > Batch ? " (" + Batch + " at a time)" : "") + ": " + (Mathf.Max(0, BrineTicks - steeped) / 60000f).ToString("0.#") + " days to go.";
            if (k > 0)
            {
                var names = new List<string>();
                for (int i = 0; i < kept.Count && names.Count < 4; i++) if (!names.Contains(kept[i].def.label)) names.Add(kept[i].def.label);
                string line = k + " of the cesspit's own fish put up in brine for another season (" + names.ToCommaList() + (kept.Count > names.Count ? ", ..." : "") + "): kept, not pickled.";
                mine = mine.NullOrEmpty() ? line : mine + "\n" + line;
            }
            return b.NullOrEmpty() ? mine : b + "\n" + mine;
        }
    }
}
