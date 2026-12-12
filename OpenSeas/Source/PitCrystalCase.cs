// THE CRYSTAL-WATER CASE (round 1226). A small glass case of the pit's clear water for the beach, beside the pit
// counter (OS_PitCrystalCase, a Building_Storage that takes fish only, narrowed when the game starts as the fish tank
// is). Since round 1267 it holds live fish, which do not rot, so its first gift (fish kept twice as long) had nothing
// left to work on, and its inspect line was not true.
// Round 1611, the fish in it forget they have been caught (CompPitCrystalCase, every rare tick):
//  - they leave one another be: nothing in the case eats or fights the others (LivePens.Live passes it by);
//  - a colonist who stands within three cells of it, awake and in sight, watches them a while: "watched the
//    crystal-water case" (OS_PitThought_CrystalCase, +2, half a day; +3 if one of the cesspit's own fish is in it,
//    swimming as it did below), once a day each;
//  - in the high sun a prism perch in it throws its rainbows as it did in the shallows (one in four, PitPrism.Flash),
//    and whoever is watching gets "rainbows in the shallows" (PitPrism.Saw, once a day).
// ErrorOnce 81237830. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitCrystalCase : CompProperties
    {
        public float watch = 3f;        // how near a colonist stands to watch the fish
        public CompProperties_PitCrystalCase() { compClass = typeof(CompPitCrystalCase); }
    }

    public class CompPitCrystalCase : ThingComp
    {
        public const string Thought = "OS_PitThought_CrystalCase";
        static readonly Dictionary<int, int> watched = new Dictionary<int, int>();     // colonist id -> day watched

        CompProperties_PitCrystalCase Props { get { return (CompProperties_PitCrystalCase)props; } }

        // is this pen a crystal-water case (LivePens.Live: no eating, no fighting in it)
        public static bool Is(Thing pen) { return pen != null && pen.TryGetComp<CompPitCrystalCase>() != null; }

        public override void CompTickRare()
        {
            base.CompTickRare();
            try { Look(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] crystal-water case: " + e, 81237830); }
        }

        void Look()
        {
            Building_Storage b = parent as Building_Storage;
            if (b == null || !b.Spawned) return;
            List<Thing> fish = LivePens.Fish(b);
            if (fish.Count == 0) return;
            Map map = b.Map;
            bool pit = false, perch = false;
            for (int i = 0; i < fish.Count; i++)
            {
                ThingDef f = LiveFish.FishOf(fish[i].def);
                if (f == null) continue;
                if (CesspitFish.IsPitFish(f)) pit = true;
                if (f.defName == PitPrism.Perch) perch = true;
            }
            List<Pawn> watching = new List<Pawn>();
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.Downed || p.Drafted || !p.Awake() || !p.Position.InHorDistOf(b.Position, Props.watch)) continue;
                if (!GenSight.LineOfSight(p.Position, b.Position, map, true)) continue;
                watching.Add(p);
            }
            if (watching.Count == 0) return;
            int day = GenDate.DaysPassed;
            bool rainbow = perch && PitPrism.HighSun(map) && Rand.Chance(PitPrism.Chance);
            if (rainbow) PitPrism.Flash(b.DrawPos, map);
            for (int i = 0; i < watching.Count; i++)
            {
                Pawn p = watching[i];
                if (rainbow) PitPrism.Saw(p, day);
                int d;
                if (watched.TryGetValue(p.thingIDNumber, out d) && d == day) continue;
                watched[p.thingIDNumber] = day;
                PitThoughts.Give(p, Thought, pit ? 1 : 0);
            }
        }

        public override string CompInspectStringExtra()
        {
            Building_Storage b = parent as Building_Storage;
            if (b == null || !b.Spawned || LivePens.Fish(b).Count == 0) return "Clear pit water, waiting for fish.";
            return "The fish in it have forgotten they were caught: they leave one another be.";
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
