// MISO CROCK (OS_MisoCrock; Building_MisoCrock; OS_AgedMiso). A cedar-lidded crock that is a store for tubs
// of miso and nothing else. Miso left in it turns: after ten days up to ten of the tubs in it have become
// aged miso, set down beside the crock to be hauled off, and the count starts again for whatever is left.
// Miso does not go off while it is in the crock. Taking all the miso out starts the count again. Aged miso
// is worth more than twice the young and keeps twice as long; at a sushi bar it makes the soup a star and a
// half (SushiBar.cs, MISO CROCK). The inspect pane says how many tubs are in the crock and how long is left.
//
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_MisoCrock : Building_Storage
    {
        public const int TurnTicks = 600000;        // ten days
        public const int Batch = 10;

        int turned;                                 // ticks the miso now in the crock has stood

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref turned, "osTurned");
        }

        List<Thing> Tubs()
        {
            var found = new List<Thing>();
            if (!Spawned) return found;
            foreach (IntVec3 c in this.OccupiedRect())
            {
                List<Thing> here = c.GetThingList(Map);
                for (int i = 0; i < here.Count; i++)
                {
                    Thing t = here[i];
                    if (t != null && t.def.category == ThingCategory.Item && t.def.defName == Building_SushiBar.MisoName) found.Add(t);
                }
            }
            return found;
        }

        int Count(List<Thing> tubs)
        {
            int n = 0;
            for (int i = 0; i < tubs.Count; i++) n += tubs[i].stackCount;
            return n;
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                List<Thing> tubs = Tubs();
                if (tubs.Count == 0) { turned = 0; return; }
                // the crock keeps it: what the warmth put on it in this time is taken off again
                float rate = GenTemperature.RotRateAtTemperature(Position.GetTemperature(Map));
                for (int i = 0; i < tubs.Count; i++)
                {
                    CompRottable rot = tubs[i].TryGetComp<CompRottable>();
                    if (rot != null && rate > 0f && rot.RotProgress > 0f) rot.RotProgress = Mathf.Max(0f, rot.RotProgress - 250f * rate);
                }
                turned += 250;
                if (turned < TurnTicks) return;
                turned = 0;
                ThingDef aged = DefDatabase<ThingDef>.GetNamedSilentFail(Building_SushiBar.AgedMisoName);
                if (aged == null) return;
                int left = Batch, made = 0;
                Map map = Map; IntVec3 at = Position;
                for (int i = 0; i < tubs.Count && left > 0; i++)
                {
                    Thing t = tubs[i];
                    int n = Mathf.Min(left, t.stackCount);
                    if (n >= t.stackCount) t.Destroy(DestroyMode.Vanish); else t.SplitOff(n).Destroy(DestroyMode.Vanish);
                    Thing old = ThingMaker.MakeThing(aged);
                    old.stackCount = Mathf.Min(n, aged.stackLimit);
                    GenPlace.TryPlaceThing(old, at, map, ThingPlaceMode.Near);
                    made += old.stackCount; left -= n;
                }
                if (made > 0) Messages.Message("The miso crock has stood ten days: " + made + (made == 1 ? " tub" : " tubs") + " of aged miso " + (made == 1 ? "is" : "are") + " ready beside it.", new LookTargets(at, map), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the miso crock: " + e, 81223734); }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string mine;
            int n = Spawned ? Count(Tubs()) : 0;
            if (n == 0) mine = "Empty. Miso stored in it becomes aged miso in ten days, ten tubs at a time.";
            else mine = n + (n == 1 ? " tub" : " tubs") + " of miso turning" + (n > Batch ? " (" + Batch + " at a time)" : "") + ": " + (Mathf.Max(0, TurnTicks - turned) / 60000f).ToString("0.#") + " days to go.";
            return b.NullOrEmpty() ? mine : b + "\n" + mine;
        }
    }
}
