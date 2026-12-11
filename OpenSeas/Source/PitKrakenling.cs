// THE KRAKENLING GROWS (round 1219). "A small red octopus that crawls among the great tentacles by day. Everyone hopes
// it is not what it looks like." It is. A krakenling kept by the colony (lassoed, tamed) is counted from the day it
// was first the colony's (saved). After a year a letter says it has grown and watches everyone; after two it is what
// it always was going to be: the krakenling is gone and a kraken stands in its place (FishKinds' own kraken, of its
// grade), nobody's, hunting everyone near (ManhunterPermanent), and a letter says so. Release it before then, or sell
// it, or keep a very large gun handy. A GameComponent, every 2500 ticks over every map, ErrorOnce 81224447. Not tested
// in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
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
