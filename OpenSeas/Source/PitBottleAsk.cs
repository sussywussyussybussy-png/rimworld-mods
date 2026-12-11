// A QUEST BY BOTTLE (round 1297). Every third reply from below (PitBottles, writing back) ends with a request, in a
// different ink: whoever wrote it asks the colony for something they have not had in a long time (a hot dinner,
// beer for the bell-ringers, cloth for curtains, something sweet for the hatchlings, medicine for a cough). The
// colony leaves it on the cesspit's beach within three cells of the crystal water; within the hour after it is all
// there it slides into the water and goes straight down (a message). A day later a red-sealed bottle comes back with
// thanks and a better gift than usual (gold and pearls as well as the reply's own). One request at a time; an
// unanswered one is simply still open. Checked every 2500 ticks from PitBottles. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitBottleAsk
    {
        // defName|count|what they ask|what it is called afterwards
        static readonly string[] Asks =
        {
            "MealFine|1|Could you send us a hot dinner, the kind with gravy? We have not had one in a hundred years.|the hot dinner",
            "Beer|2|Two bottles of beer, if you can spare them. The bell-ringers have been very good.|the beer",
            "Cloth|15|Some cloth, please. It is cold down here, and we would like curtains.|the cloth",
            "Chocolate|3|Something sweet for the hatchlings: three pieces of chocolate would do it.|the chocolate",
            "MedicineHerbal|2|Medicine, the herbal kind. One of us has a cough that will not go, and the water does not help.|the medicine",
        };

        // from the reply: the request for the end of this letter, or null
        public static string Ask(PitBottles pb, string from)
        {
            if (pb == null || !pb.askDef.NullOrEmpty() || pb.replies < 3 || pb.replies % 3 != 0) return null;
            var ok = new List<string>();
            for (int i = 0; i < Asks.Length; i++)
                if (DefDatabase<ThingDef>.GetNamedSilentFail(Asks[i].Split('|')[0]) != null) ok.Add(Asks[i]);
            if (ok.Count == 0) return null;
            string[] a = ok.RandomElement().Split('|');
            pb.askDef = a[0];
            pb.askCount = int.Parse(a[1]);
            pb.askFrom = from;
            pb.askName = a[3];
            return "\n\nAt the bottom, in a different ink: \"" + a[2] + "\"\n\nLeft on the cesspit's beach, close by the crystal water, it would reach them.";
        }

        // every 2500 ticks: is what they asked for on the beach?
        public static void Check(PitBottles pb, Map m)
        {
            if (pb == null || m == null || pb.askDef.NullOrEmpty()) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(pb.askDef);
            if (def == null) { pb.askDef = null; return; }
            var there = new List<Thing>();
            int have = 0;
            List<Thing> all = m.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                Thing t = all[i];
                if (t == null || !t.Spawned || t.IsForbidden(Faction.OfPlayer) || !ByWater(t.Position, m)) continue;
                there.Add(t); have += t.stackCount;
            }
            if (have < pb.askCount) return;
            int left = pb.askCount;
            IntVec3 at = there[0].Position;
            for (int i = 0; i < there.Count && left > 0; i++)
            {
                Thing t = there[i];
                int take = Math.Min(left, t.stackCount);
                left -= take;
                if (take >= t.stackCount) t.Destroy(DestroyMode.Vanish); else t.SplitOff(take).Destroy(DestroyMode.Vanish);
            }
            Messages.Message("What the colony left on the cesspit's beach for " + (pb.askFrom ?? "them") + " has slid into the crystal water and gone straight down.", new TargetInfo(at, m), MessageTypeDefOf.PositiveEvent, false);
            pb.thanksFor = pb.askName;
            pb.askDef = null;
            if (pb.replyAt < 0) { pb.replyAt = Find.TickManager.TicksGame + 60000; if (pb.writer == null) pb.writer = "the colony"; }
        }

        static bool ByWater(IntVec3 c, Map m)
        {
            foreach (IntVec3 n in GenRadial.RadialCellsAround(c, 3f, true))
                if (n.InBounds(m) && CesspitFish.IsCrystal(n, m)) return true;
            return false;
        }

        // the reply after a request was met: thanks, and gold and pearls on top
        public static string Thanks(PitBottles pb, Pawn usedBy)
        {
            if (pb == null || pb.thanksFor.NullOrEmpty()) return null;
            string what = pb.thanksFor;
            pb.thanksFor = null;
            if (usedBy != null && usedBy.Spawned)
            {
                Thing gold = ThingMaker.MakeThing(ThingDefOf.Gold); gold.stackCount = Rand.RangeInclusive(8, 15);
                GenPlace.TryPlaceThing(gold, usedBy.Position, usedBy.Map, ThingPlaceMode.Near);
                ThingDef p = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl");
                if (p != null) { Thing pearls = ThingMaker.MakeThing(p); pearls.stackCount = 2; GenPlace.TryPlaceThing(pearls, usedBy.Position, usedBy.Map, ThingPlaceMode.Near); }
            }
            return "\n\nAnd under that, crowded into the margin: \"Thank you for " + what + ". Everybody had some. Here is something back, and it is not enough.\" Wrapped with it: gold, and two sea pearls.";
        }
    }
}
