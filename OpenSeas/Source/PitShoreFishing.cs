// FISHING THE CRYSTAL WATER (round 1138; widened round 1230 at the user's word). Crystal water is the game's shallow
// ocean made over (Cesspit.Implied_Pre), so a colonist fishing it from the cesspit's beach used to land sea fish that
// do not live there. Now each ordinary fish in a catch on the cesspit's own map becomes one of the cesspit's creatures,
// any of them, from any layer: a layer is drawn first, each one down 0.55 times as likely as the one above (the
// shallows about half the time, the unbottom's strata hardly ever), then a creature of that layer, a rare visitor a
// sixth as likely as the others. The shallows' fish come half as many as the catch (at least one; a full catch while
// the shoal boils, PitBoil); anything from below comes up alone. Pit fish, and things that are not fish, are left as
// they are. Called first thing in FisherEye.Catches_Post, while the fisher is still remembered, so the new fish are
// graded by their skill too. ErrorOnce 81224394. Not tested in the game. C# 5.
// Round 1659: a full catch too while the shallows' fish rise to the rain (PitRainRise.Rising).
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitShoreFishing
    {
        public const float Fall = 0.55f, RareWeight = 1f / 6f;
        static List<int> depths;
        static Dictionary<int, List<ThingDef>> byDepth;

        static void Build()
        {
            if (byDepth != null) return;
            byDepth = new Dictionary<int, List<ThingDef>>();
            depths = new List<int>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (d == null || d.category != ThingCategory.Item || !CesspitFish.IsPitFish(d) || FishKinds.OfFish(d) == null) continue;
                int at = CesspitFish.LayerOf(d);
                if (at < 0) at = CesspitLayers.Unbottom + 1;
                List<ThingDef> l;
                if (!byDepth.TryGetValue(at, out l)) { l = new List<ThingDef>(); byDepth[at] = l; depths.Add(at); }
                l.Add(d);
            }
            depths.Sort();
        }

        public static ThingDef Pick()
        {
            Build();
            if (depths.Count == 0) return null;
            int at = depths.RandomElementByWeight(delegate(int k) { return Mathf.Pow(Fall, k); });
            return byDepth[at].RandomElementByWeight(delegate(ThingDef d) { return PitBiomes.IsRare(d.defName) ? RareWeight : 1f; });
        }

        public static void Swap(Pawn who, List<Thing> got)
        {
            if (who == null || got == null || got.Count == 0 || !Cesspit.IsSurface(who.Map)) return;
            for (int i = 0; i < got.Count; i++)
            {
                Thing t = got[i];
                if (t == null || t.Spawned || !Ordinary(t.def)) continue;
                ThingDef pit = Pick();
                if (pit == null) continue;
                Thing n = ThingMaker.MakeThing(pit);
                int count = CesspitFish.LayerOf(pit) != 0 ? 1 : PitBoil.Boiling(who.Map) || PitRainRise.Rising(who.Map) ? t.stackCount : t.stackCount / 2;     // round 1659: and in the rain
                n.stackCount = Math.Max(1, Math.Min(pit.stackLimit, count));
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
