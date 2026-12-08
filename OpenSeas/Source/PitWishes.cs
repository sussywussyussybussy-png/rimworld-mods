// THE WISHING FLOOR (round 618), a stratum below the unbottom: a floor of every coin anybody ever threw down a well,
// ankle-deep, with buckets hanging down on ropes out of the dark. Every 250 ticks on a cesspit layer, from PitHunt:
//  - THE COINS. A diver standing still on the coins now and then (one chance in twelve) picks up a handful: silver.
//    There is a wish scratched on one of them, and a message gives it. A diver who keeps somebody's wish is sorry for
//    it a while (-2, stacking to three). Eight handfuls a dive, no more: the floor does not give up more than that.
//  - THE BUCKETS. A diver who waits by a hanging bucket (one chance in six) finds that something has been let down
//    in it, once a bucket: whatever somebody up there lost, or sent, or wished down (Down).
// What it remembers is kept with the layer (PitMapMemory). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitWishes
    {
        public const string Key = "Wishes", Bucket = "OS_PitFeature_WellBucket", Floor = "OS_PitCoinFloor";
        public const float CoinChance = 1f / 12f, BucketChance = 1f / 6f;
        public const int Handfuls = 8;

        public static readonly string[] Wishes =
        {
            "let him come home from the boats",
            "a dog, a brown one",
            "that it rains before the barley dies",
            "I wish I was taller than Pell",
            "let her say yes",
            "for my mother's cough to go",
            "to be the best diver the town ever had",
            "that nobody finds out",
            "one more summer like this one",
            "for the fish to come back",
            "let the baby be well",
            "I wish to see the bottom",
            "that I am forgiven",
            "for enough money to leave",
            "for enough money to stay",
            "that whoever finds this coin is happy",
        };

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            TerrainDef floor = DefDatabase<TerrainDef>.GetNamedSilentFail(Floor);
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || p.InMentalState) continue;
                if (mem.coins < Handfuls && floor != null && p.Position.GetTerrain(map) == floor && (p.pather == null || !p.pather.Moving) && Rand.Chance(CoinChance))
                {
                    mem.coins++;
                    Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                    silver.stackCount = Rand.RangeInclusive(6, 14);
                    if (GenPlace.TryPlaceThing(silver, p.Position, map, ThingPlaceMode.Near))
                    {
                        string wish = Wishes.RandomElement();
                        Messages.Message(p.LabelShort + " scoops up a handful of coins from the wishing floor (" + silver.stackCount + " silver). Scratched on one of them: \"" + wish + ".\""
                            + (mem.coins >= Handfuls ? " The coins will not come up any more this dive." : ""), new LookTargets(silver), MessageTypeDefOf.NeutralEvent, false);
                        if (p.story == null || p.story.traits == null || !p.story.traits.HasTrait(TraitDefOf.Psychopath)) PitThoughts.Give(p, "OS_PitThought_TookWish");
                    }
                }
            }
            ThingDef bucketDef = DefDatabase<ThingDef>.GetNamedSilentFail(Bucket);
            if (bucketDef == null) return;
            List<Thing> buckets = map.listerThings.ThingsOfDef(bucketDef);
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || p.InMentalState) continue;
                for (int i = 0; i < buckets.Count; i++)
                {
                    Thing b = buckets[i];
                    if (mem.buckets.Contains(b.thingIDNumber) || !b.Position.InHorDistOf(p.Position, 1.5f)) continue;
                    if (!Rand.Chance(BucketChance)) break;
                    mem.buckets.Add(b.thingIDNumber);
                    Down(map, b, p);
                    break;
                }
            }
        }

        // what comes down in a bucket
        static void Down(Map map, Thing bucket, Pawn p)
        {
            ThingDef def = null; int count = 1; string what;
            float r = Rand.Value;
            if (r < 0.2f) { def = ThingDefOf.Gold; count = Rand.RangeInclusive(3, 8); what = "a ring, and some gold crumbs, as if somebody had wished a ring down and then thought better of it"; }
            else if (r < 0.38f) { def = ThingDefOf.MedicineHerbal; count = Rand.RangeInclusive(2, 4); what = "a bundle of herbs tied with a red thread, and a scrap of paper: \"for whoever is sick down there\""; }
            else if (r < 0.54f) { def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitBottle"); what = "a corked bottle with a note in it: somebody up there is writing to the bottom of the well"; }
            else if (r < 0.68f) { def = ThingDefOf.MealSimple; what = "a meal wrapped in a cloth, still warm: somebody up there feeds the well"; }
            else if (r < 0.8f) { def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl"); what = "a pearl, lost off a necklace, that has been falling a very long time"; }
            else { def = ThingDefOf.Silver; count = Rand.RangeInclusive(20, 45); what = "a whole purse of coins, with no wish on any of them: somebody threw away their money on purpose"; }
            if (def == null) { def = ThingDefOf.Silver; count = 20; what = "a few coins"; }
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = Math.Min(count, def.stackLimit);
            if (!GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near)) return;
            Find.LetterStack.ReceiveLetter("Something down the well",
                p.LabelShort + " has waited by one of the hanging buckets on the wishing floor. The rope jerked, twice, as if somebody far up had let it go a little, and when " + p.LabelShort + " looked in, there was " + what + ".\n\nNobody up there can know there is anyone down here. Probably.",
                LetterDefOf.PositiveEvent, new LookTargets(t));
        }
    }
}
