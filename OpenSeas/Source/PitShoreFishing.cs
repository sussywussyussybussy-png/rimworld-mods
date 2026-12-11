// FISHING THE CRYSTAL WATER (round 1138). Crystal water is the game's shallow ocean made over (Cesspit.Implied_Pre), so a
// colonist fishing it from the cesspit's beach used to land sea fish that do not live there. Now what the game's
// fishing gives on the cesspit's own map is what swims in it at that hour (CesspitFish.For: the shallows' five by day,
// with the night risers after dark): each ordinary fish in the catch becomes one of them, half as many (at least one),
// since they are worth more. Pit fish, and things that are not fish, are left as they are. Called first thing in
// FisherEye.Catches_Post, while the fisher is still remembered, so the new fish are graded by their skill too.
// ErrorOnce 81224394. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitShoreFishing
    {
        public static void Swap(Pawn who, List<Thing> got)
        {
            if (who == null || got == null || got.Count == 0 || !Cesspit.IsSurface(who.Map)) return;
            string[] here = CesspitFish.For(who.Map);
            if (here == null || here.Length == 0) return;
            for (int i = 0; i < got.Count; i++)
            {
                Thing t = got[i];
                if (t == null || t.Spawned || !Ordinary(t.def)) continue;
                ThingDef pit = DefDatabase<ThingDef>.GetNamedSilentFail(here[Rand.Range(0, here.Length)]);
                if (pit == null) continue;
                Thing n = ThingMaker.MakeThing(pit);
                int count = PitBoil.Boiling(who.Map) ? t.stackCount : t.stackCount / 2;      // a full catch while the shoal boils (PitBoil, round 1156)
                n.stackCount = System.Math.Max(1, System.Math.Min(pit.stackLimit, count));
                got[i] = n;
                if (!t.Destroyed) t.Destroy(DestroyMode.Vanish);
            }
        }

        // an ordinary sea fish: a food item called a fish, or kept with the fish, that is not the cesspit's own
        static bool Ordinary(ThingDef d)
        {
            if (d == null || d.category != ThingCategory.Item || d.ingestible == null || d.defName == null) return false;
            if (CesspitFish.IsPitFish(d) || d.defName.StartsWith("OS_")) return false;
            if (d.defName.StartsWith("Fish_")) return true;
            if (d.thingCategories != null)
                for (int i = 0; i < d.thingCategories.Count; i++)
                    if (d.thingCategories[i] != null && d.thingCategories[i].defName == "Fish") return true;
            return false;
        }
    }
}
