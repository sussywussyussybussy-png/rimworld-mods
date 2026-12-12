// THE KRAKENLING GROWS (round 1219). "A small red octopus that crawls among the great tentacles by day. Everyone hopes
// it is not what it looks like." It is. A krakenling kept by the colony (lassoed, tamed) is counted from the day it
// was first the colony's (saved). After a year a letter says it has grown and watches everyone; after two it is what
// it always was going to be: the krakenling is gone and a kraken stands in its place (FishKinds' own kraken, of its
// grade), nobody's, hunting everyone near (ManhunterPermanent), and a letter says so. Release it before then, or sell
// it, or keep a very large gun handy. A GameComponent, every 2500 ticks over every map, ErrorOnce 81224447. Not tested
// in the game. C# 5.
//  - IN A CAGE TOO (round 1614). A krakenling caught alive comes home as a live krakenling (OS_Live_Fish_Pit_Krakenling,
//    LiveFish.cs) in a sealed pit cage or a fish farm, and it never grew there: a cage was a way round the whole thing.
//    Now a live krakenling set down anywhere is counted the same way (by its thing id, in the same saved table) from the
//    first look it is seen. After a year a letter says it fills its cage and tries the bars; after two the cage does
//    not hold it: the live krakenling is gone, the cage is badly bent (never quite broken, so the fish kept with it stay
//    in), and a kraken of its grade and look climbs out beside it, a permanent manhunter, with the same threat letter.
//    Fish farms breed krakenlings like anything else, so a pair of them is a slow, steady supply of krakens.
//    ErrorOnce 81237841.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class PitKrakenling : GameComponent
    {
        public const string Small = "Fish_Pit_Krakenling", Big = "Fish_Pit_Kraken";
        public const int Year = 3600000;
        Dictionary<int, int> kept = new Dictionary<int, int>();     // krakenling id -> tick it was first the colony's
        List<int> warned = new List<int>();

        public PitKrakenling(Game g) { }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref kept, "osKrakenKept", LookMode.Value, LookMode.Value);
            Scribe_Collections.Look(ref warned, "osKrakenWarned", LookMode.Value);
            if (kept == null) kept = new Dictionary<int, int>();
            if (warned == null) warned = new List<int>();
        }

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % 2500 != 1219) return;
            try { Look(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the growing krakenling: " + e, 81224447); }
        }

        void Look()
        {
            int now = Find.TickManager.TicksGame;
            List<Map> maps = Find.Maps;
            var grown = new List<FishPawn>();
            for (int m = 0; m < maps.Count; m++)
            {
                IReadOnlyList<Pawn> all = maps[m].mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    FishPawn f = all[i] as FishPawn;
                    if (f == null || f.Dead || f.Fish == null || f.Fish.defName != Small || f.Faction != Faction.OfPlayer) continue;
                    int since;
                    if (!kept.TryGetValue(f.thingIDNumber, out since)) { kept[f.thingIDNumber] = now; continue; }
                    if (now - since >= 2 * Year) grown.Add(f);
                    else if (now - since >= Year && !warned.Contains(f.thingIDNumber))
                    {
                        warned.Add(f.thingIDNumber);
                        Find.LetterStack.ReceiveLetter("The krakenling has grown",
                            "The krakenling the colony has kept for a year is not small any more. It is the size of a dog now, darker red, and there are little gold lights coming in along its arms. It watches whoever feeds it, and then it watches them leave.\n\n"
                            + "Everyone hopes it is not what it looks like. Somebody should think about letting it go.",
                            LetterDefOf.NegativeEvent, new LookTargets(f));
                    }
                }
            }
            for (int i = 0; i < grown.Count; i++) Become(grown[i]);
            try { LookCaged(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a krakenling in a cage: " + e, 81237841); }
        }

        // IN A CAGE TOO (round 1614): live krakenlings, counted the same way.
        void LookCaged(int now)
        {
            ThingDef live = LiveFish.LiveOf(DefDatabase<ThingDef>.GetNamedSilentFail(Small));
            if (live == null) return;
            List<Map> maps = Find.Maps;
            var burst = new List<Thing>();
            for (int m = 0; m < maps.Count; m++)
            {
                List<Thing> all = maps[m].listerThings.ThingsOfDef(live);
                for (int i = 0; i < all.Count; i++)
                {
                    Thing t = all[i];
                    if (!t.Spawned || t.Destroyed) continue;
                    int since;
                    if (!kept.TryGetValue(t.thingIDNumber, out since)) { kept[t.thingIDNumber] = now; continue; }
                    if (now - since >= 2 * Year) burst.Add(t);
                    else if (now - since >= Year && !warned.Contains(t.thingIDNumber))
                    {
                        warned.Add(t.thingIDNumber);
                        Find.LetterStack.ReceiveLetter("The krakenling has grown",
                            "The krakenling in the cage has been kept for a year, and it fills the cage now. It is darker red, there are little gold lights coming in along its arms, and at night it tries the bars, one at a time, very patiently, as if it were counting them.\n\n"
                            + "Everyone hopes it is not what it looks like. Somebody should think about letting it go.",
                            LetterDefOf.NegativeEvent, new LookTargets(t));
                    }
                }
            }
            for (int i = 0; i < burst.Count; i++) Burst(burst[i]);
        }

        void Burst(Thing t)
        {
            kept.Remove(t.thingIDNumber);
            warned.Remove(t.thingIDNumber);
            ThingDef big = DefDatabase<ThingDef>.GetNamedSilentFail(Big);
            FishInfo info = big == null ? null : FishKinds.OfFish(big);
            if (info == null || info.kind == null) return;
            Map map = t.Map;
            IntVec3 at = t.Position;
            CompFishGrade c = t.TryGetComp<CompFishGrade>();
            int grade = c == null ? FishGrade.Ordinary : c.grade, look = c == null ? FishGrade.Plain : c.look;
            Building cage = null;
            List<Thing> here = at.GetThingList(map);
            for (int i = 0; i < here.Count && cage == null; i++)
            {
                Building b = here[i] as Building;
                if (b != null && b.def.useHitPoints && b.def.GetModExtension<LiveFishPen>() != null) cage = b;
            }
            IntVec3 spot;
            if (!CellFinder.TryFindRandomCellNear(at, map, 4, x => x.Standable(map) && x.GetFirstPawn(map) == null, out spot)) spot = at;
            t.Destroy(DestroyMode.Vanish);
            if (cage != null && cage.HitPoints > 1)
            {
                int bend = Mathf.Min(cage.HitPoints - 1, Mathf.CeilToInt(cage.MaxHitPoints * 0.6f));
                if (bend > 0) { cage.HitPoints -= bend; map.listerBuildingsRepairable.Notify_BuildingTookDamage(cage); }
                FleckMaker.ThrowDustPuffThick(cage.DrawPos, map, 2f, new Color(0.35f, 0.2f, 0.2f));
            }
            Pawn k = PawnGenerator.GeneratePawn(info.kind, null);
            FishGrade.Give(k, grade, look);
            GenSpawn.Spawn(k, spot, map, Rot4.Random);
            try { FleckMaker.WaterSplash(spot.ToVector3Shifted(), map, 2.5f, 3f); } catch (Exception) { }
            if (k.mindState != null && k.mindState.mentalStateHandler != null)
                k.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true);
            Find.LetterStack.ReceiveLetter("Something nobody should keep",
                "The krakenling in the cage was what it looked like all along. Two years of being fed has made it a kraken: an octopus bigger than a boat, dark red with gold lights, and the cage did not hold it. The bars are bent outwards, the way a hand opens.\n\n"
                + "It does not belong to anyone. It is hungry, and it knows exactly where everyone sleeps.",
                LetterDefOf.ThreatBig, new LookTargets(k));
        }

        void Become(FishPawn f)
        {
            kept.Remove(f.thingIDNumber);
            warned.Remove(f.thingIDNumber);
            ThingDef big = DefDatabase<ThingDef>.GetNamedSilentFail(Big);
            FishInfo info = big == null ? null : FishKinds.OfFish(big);
            if (info == null || info.kind == null) return;
            Map map = f.Map;
            IntVec3 at = f.Position;
            Hediff_FishGrade hg = FishGrade.Of(f);
            int grade = hg == null ? FishGrade.Ordinary : hg.Grade;
            string name = f.Name == null ? null : f.LabelShort;
            f.Destroy(DestroyMode.Vanish);
            Pawn k = PawnGenerator.GeneratePawn(info.kind, null);
            FishGrade.Give(k, grade, FishGrade.RollLook(grade));
            GenSpawn.Spawn(k, at, map, Rot4.Random);
            if (k.mindState != null && k.mindState.mentalStateHandler != null)
                k.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true);
            Find.LetterStack.ReceiveLetter("Something nobody should keep",
                (name == null ? "The krakenling" : name + ", the krakenling,") + " was what it looked like all along. Two years of being fed has made it a kraken: an octopus bigger than a boat, dark red with gold lights, and it does not belong to anyone.\n\n"
                + "It is hungry, and it knows exactly where everyone sleeps.",
                LetterDefOf.ThreatBig, new LookTargets(k));
        }
    }
}
