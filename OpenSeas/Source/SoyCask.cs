// THE SOY CASK (OS_SoyCask, OS_AgedSoy, OS_CondimentSetAged). A cedar cask that is a store for bottled soy sauce and
// nothing else. While there is soy in it, it counts the time (every 250 ticks, the game's rare tick); after a
// season (fifteen days) everything in it has become aged soy, which the cask does not hold, so it is hauled away.
// Taking every bottle out starts the count again; adding bottles part way does not (they are taken to have been
// topped up from the cask). Aged soy is worth three times a bottle, every trader takes it
// (BarProgress.WillTrade_Post), and the sushi counter makes aged condiment sets of it, which go out with raw
// dishes before the plain ones and are worth a whole star instead of half (Building_SushiBar.Side, Finished).
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_SoyCask : Building_Storage
    {
        public const int AgeTicks = 900000;         // fifteen days
        public const string SoyName = "OS_SoySauce", AgedName = "OS_AgedSoy", AgedSetName = "OS_CondimentSetAged";

        int aged;                                   // ticks the soy now in the cask has lain there

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref aged, "osAged");
        }

        List<Thing> Soy()
        {
            var found = new List<Thing>();
            if (!Spawned) return found;
            foreach (IntVec3 c in this.OccupiedRect())
            {
                List<Thing> here = c.GetThingList(Map);
                for (int i = 0; i < here.Count; i++)
                    if (here[i] != null && here[i].def.defName == SoyName) found.Add(here[i]);
            }
            return found;
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                List<Thing> soy = Soy();
                if (soy.Count == 0) { aged = 0; return; }
                aged += 250;
                if (aged < AgeTicks) return;
                aged = 0;
                ThingDef agedDef = DefDatabase<ThingDef>.GetNamedSilentFail(AgedName);
                if (agedDef == null) return;
                int bottles = 0;
                Map map = Map;
                for (int i = 0; i < soy.Count; i++)
                {
                    Thing old = soy[i];
                    IntVec3 at = old.Position;
                    int n = old.stackCount;
                    old.Destroy(DestroyMode.Vanish);
                    Thing made = ThingMaker.MakeThing(agedDef);
                    made.stackCount = Mathf.Min(n, agedDef.stackLimit);
                    GenPlace.TryPlaceThing(made, at, map, ThingPlaceMode.Near);
                    bottles += made.stackCount;
                }
                Messages.Message("The soy in the cask has aged a full season: " + bottles + (bottles == 1 ? " bottle" : " bottles") + " of aged soy are ready.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the soy cask: " + e, 81223434); }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string line;
            if (Soy().Count == 0) line = "Empty. Bottled soy sauce stored here ages into aged soy in " + (AgeTicks / 60000) + " days.";
            else line = "Ageing: " + (aged / 60000f).ToString("0.#") + " of " + (AgeTicks / 60000) + " days.";
            return b.NullOrEmpty() ? line : b + "\n" + line;
        }
    }
}
