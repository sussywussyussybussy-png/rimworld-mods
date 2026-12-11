// THE CRYSTAL-WATER CASE (round 1226). A small glass case of the pit's clear water for the beach, beside the pit
// counter (OS_PitCrystalCase, a Building_Storage that takes fish only, narrowed when the game starts as the fish tank
// is). A fish kept in it is not held still as in a tank: its rot runs on, but at half the pace (CompPitCrystalCase,
// every rare tick, takes back half of what each fish's rot grew since the last look), so a live fish set in it stays
// live twice as long, and a dead one keeps twice as long. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitCrystalCase : CompProperties
    {
        public float pace = 0.5f;
        public CompProperties_PitCrystalCase() { compClass = typeof(CompPitCrystalCase); }
    }

    public class CompPitCrystalCase : ThingComp
    {
        Dictionary<int, float> last = new Dictionary<int, float>();
        Dictionary<int, float> seen = new Dictionary<int, float>();

        CompProperties_PitCrystalCase Props { get { return (CompProperties_PitCrystalCase)props; } }

        public override void CompTickRare()
        {
            base.CompTickRare();
            try
            {
                if (!parent.Spawned) return;
                seen.Clear();
                foreach (IntVec3 c in parent.OccupiedRect())
                {
                    List<Thing> here = c.GetThingList(parent.Map);
                    for (int i = 0; i < here.Count; i++)
                    {
                        Thing t = here[i];
                        if (t == null || t.def.category != ThingCategory.Item || FishTiers.Of(t.def) < 0) continue;
                        CompRottable rot = t.TryGetComp<CompRottable>();
                        if (rot == null) continue;
                        float now = rot.RotProgress, before;
                        if (last.TryGetValue(t.thingIDNumber, out before) && now > before)
                        {
                            now = before + (now - before) * Props.pace;
                            rot.RotProgress = now;
                        }
                        seen[t.thingIDNumber] = now;
                    }
                }
                Dictionary<int, float> swap = last; last = seen; seen = swap;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] crystal-water case: " + e, 81224450); }
        }

        public override string CompInspectStringExtra()
        {
            return "Clear pit water: fish in it keep twice as long.";
        }
    }

    [StaticConstructorOnStartup]
    public static class PitCrystalCaseSetup
    {
        static PitCrystalCaseSetup()
        {
            try
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitCrystalCase");
                if (d == null || d.building == null) return;
                List<ThingDef> fish = LiveFish.AllLive;         // live fish (the user, 11 Dec; round 1267)
                Narrow(d.building.fixedStorageSettings, fish);
                Narrow(d.building.defaultStorageSettings, fish);
            }
            catch (Exception e) { Log.Error("[Open Seas] setting up the crystal-water case: " + e); }
        }

        static void Narrow(StorageSettings s, List<ThingDef> fish)
        {
            if (s == null || s.filter == null) return;
            s.filter.SetDisallowAll(null, null);
            for (int i = 0; i < fish.Count; i++)
                if (!FishTiers.IsSashimi(fish[i])) s.filter.SetAllow(fish[i], true);
        }
    }
}
