// MISO CROCK (OS_MisoCrock; Building_MisoCrock; OS_AgedMiso). A cedar-lidded crock that is a store for tubs
// of miso and nothing else. Miso left in it turns: after ten days up to ten of the tubs in it have become
// aged miso, set down beside the crock to be hauled off, and the count starts again for whatever is left.
// Miso does not go off while it is in the crock. Taking all the miso out starts the count again. Aged miso
// is worth more than twice the young and keeps twice as long; at a sushi bar it makes the soup a star and a
// half (SushiBar.cs, MISO CROCK). The inspect pane says how many tubs are in the crock and how long is left.
//
//
// THE GOOD BOTTLE (OS_SakeRack, Building_SakeRack; OS_AgedSake). The same store made for sake: a rack in which
// bottles of sake lie a year (sixty days), six at a time, and come out aged sake. Building_SakeRack is the
// crock with its names and times changed (the virtual properties below). The closing drink is in SushiBar.cs.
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
        // what it keeps, what it makes, how long, how many at a time, and the words for them (THE GOOD BOTTLE)
        protected virtual string KeepName { get { return Building_SushiBar.MisoName; } }
        protected virtual string MakeName { get { return Building_SushiBar.AgedMisoName; } }
        protected virtual int Ticks { get { return TurnTicks; } }
        protected virtual int Each { get { return Batch; } }
        protected virtual string One { get { return "tub"; } }
        protected virtual string Many { get { return "tubs"; } }
        protected virtual string Kept { get { return "miso"; } }
        protected virtual string Made { get { return "aged miso"; } }
        protected virtual string Holder { get { return "miso crock"; } }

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
                    if (t != null && t.def.category == ThingCategory.Item && t.def.defName == KeepName) found.Add(t);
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
                if (turned < Ticks) return;
                turned = 0;
                ThingDef aged = DefDatabase<ThingDef>.GetNamedSilentFail(MakeName);
                if (aged == null) return;
                int left = Each, made = 0;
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
                if (made > 0) Messages.Message("The " + Holder + " has stood its time: " + made + " " + (made == 1 ? One : Many) + " of " + Made + " " + (made == 1 ? "is" : "are") + " ready beside it.", new LookTargets(at, map), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the " + Holder + ": " + e, 81223734); }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string mine;
            int n = Spawned ? Count(Tubs()) : 0;
            if (n == 0) mine = "Empty. " + Kept.CapitalizeFirst() + " stored in it becomes " + Made + " in " + (Ticks / 60000) + " days, " + Each + " " + Many + " at a time.";
            else mine = n + " " + (n == 1 ? One : Many) + " of " + Kept + " ageing" + (n > Each ? " (" + Each + " at a time)" : "") + ": " + (Mathf.Max(0, Ticks - turned) / 60000f).ToString("0.#") + " days to go.";
            return b.NullOrEmpty() ? mine : b + "\n" + mine;
        }
    }

    // THE GOOD BOTTLE: the rack for sake
    public class Building_SakeRack : Building_MisoCrock
    {
        public const string AgedSakeName = "OS_AgedSake";
        protected override string KeepName { get { return "OS_Sake"; } }
        protected override string MakeName { get { return AgedSakeName; } }
        protected override int Ticks { get { return 3600000; } }        // a year: sixty days
        protected override int Each { get { return 6; } }
        protected override string One { get { return "bottle"; } }
        protected override string Many { get { return "bottles"; } }
        protected override string Kept { get { return "sake"; } }
        protected override string Made { get { return "aged sake"; } }
        protected override string Holder { get { return "sake rack"; } }
    }
}
