// THE DROWNED MENAGERIE (round 710), a stratum below the unbottom. A travelling menagerie sunk with all its wagons:
// iron cages on great wooden wheels drawn up in a ring (OS_PitFeature_Cage), each with a painted board over it, THE SEA
// SERPENT, THE MERMAID (GENUINE), THE MAN-EATER, straw on every floor. By day keeper wrasse clean the cages, peanut
// crabs come out in the sawdust, and sawdust flounders lie hidden underfoot; at night the escapologist octopus gets out
// of every cage in turn, bars eels lie along the bars looking like bars, and the menagerie tiger shark, the man-eater,
// is out and hunting divers. Very rarely, old jumbo comes back.
//  - OPENING THE CAGES (round 710). By day a diver who works at a cage's lock (within Reach) Looks looks running gets
//    the door open, each cage once a dive (opened). One time in FreeOdds there is something inside, one of the
//    menagerie's day creatures, which comes out and swims off ("let something out of its cage", +3, stacking to three
//    at half); one time in ManEater it is the man-eater, a tiger shark, and it is out, now, in daylight; otherwise the
//    cage is empty but for straw. At night the locks are too dark to work (toldMenagerie, once a dive).
//  - THE PAINTED BOARD (round 711, Board, Sign). A cage opened by day gives up its painted board one time in BoardOdds
//    (OS_PitMenagerieBoard, minified at the cage, keeping its words): Beauty 8 at home; and set up within the sushi
//    bar's reach it brings diners in (+0.1, from SushiBar's review), to see THE MERMAID (GENUINE), which isn't there.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitMenagerie
    {
        public const string Key = "Menagerie", CageDef = "OS_PitFeature_Cage", SharkDef = "Fish_Pit_TigerShark", JumboDef = "Fish_Pit_SeaElephant";
        public const float Reach = 1.9f, FreeOdds = 0.45f, ManEater = 0.12f;
        public const int Looks = 3;
        static readonly string[] DayKinds = { "Fish_Pit_KeeperWrasse", "Fish_Pit_PeanutCrab", "Fish_Pit_SawdustFlounder" };
        static readonly string[] Boards = { "THE SEA SERPENT", "THE MERMAID (GENUINE)", "THE MAN-EATER", "THE TWO-HEADED COD", "THE FISH THAT SINGS", "THE LIVING FOSSIL", "THE BEAST OF THE DEEP", "THE WORLD'S SMALLEST WHALE" };

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CageDef);
            if (def == null) return;
            List<Thing> cages = map.listerThings.ThingsOfDef(def);
            if (cages.Count == 0) return;
            bool night = PitBiomes.NightNow();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing cage = null;
                for (int i = 0; i < cages.Count; i++)
                    if (cages[i].Position.InHorDistOf(p.Position, Reach) && !mem.opened.Contains(cages[i].thingIDNumber)) { cage = cages[i]; break; }
                if (cage == null) { mem.unlocking.Remove(p.thingIDNumber); continue; }
                if (night)
                {
                    if (!mem.toldMenagerie)
                    {
                        mem.toldMenagerie = true;
                        Messages.Message(p.LabelShort + " has felt for the padlock on a cage in the drowned menagerie, but in the dark there's no seeing to work it, and something on the other side of the bars has moved closer. By day the locks could be got open.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                int n;
                mem.unlocking.TryGetValue(p.thingIDNumber, out n);
                mem.unlocking[p.thingIDNumber] = ++n;
                if (n < Looks) { MoteMaker.ThrowText(cage.DrawPos, map, "*click, scrape*", 2f); continue; }
                mem.unlocking.Remove(p.thingIDNumber);
                mem.opened.Add(cage.thingIDNumber);
                Open(p, map, cage);
            }
        }

        public const string BoardDef = "OS_PitMenagerieBoard";
        public const float BoardOdds = 0.35f, SignStars = 0.1f;

        static void Board(Pawn p, Map map, Thing cage, string words)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BoardDef);
            if (def == null) return;
            Building_PitMenagerieBoard b = ThingMaker.MakeThing(def) as Building_PitMenagerieBoard;
            if (b == null) return;
            b.words = words;
            GenPlace.TryPlaceThing(def.Minifiable ? MinifyUtility.MakeMinified(b) : (Thing)b, cage.Position, map, ThingPlaceMode.Near);
            Messages.Message("The painted board over the cage, " + words + ", came away in " + p.LabelShort + "'s hands as the door opened. It could go home.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // from SushiBar's review: a menagerie board within the bar's reach
        public static float Sign(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BoardDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                Building_PitMenagerieBoard b = all[i] as Building_PitMenagerieBoard;
                if (b == null || !b.Spawned || !b.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                why += ", having come in under a painted board that says " + (b.words ?? "THE SEA SERPENT") + ", to see it; it wasn't there, but the sushi was, and that was nearly as good";
                return SignStars;
            }
            return 0f;
        }

        static FishPawn Spawn(string defName, Map map, IntVec3 at)
        {
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
            if (info == null || info.kind == null) return null;
            Pawn pawn = PawnGenerator.GeneratePawn(info.kind, null);
            if (pawn == null) return null;
            int grade = FishGrade.RollGrade();
            FishGrade.Give(pawn, grade, FishGrade.RollLook(grade));
            IntVec3 c = CellFinder.StandableCellNear(at, map, 2f);
            if (!c.IsValid) c = at;
            GenSpawn.Spawn(pawn, c, map, Rot4.Random);
            return pawn as FishPawn;
        }

        static void Open(Pawn p, Map map, Thing cage)
        {
            string board = Boards[Rand.Range(0, Boards.Length)];
            MoteMaker.ThrowText(cage.DrawPos, map, "*creak*", 3f);
            if (Rand.Chance(BoardOdds))
            {
                try { Board(p, map, cage, board); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a menagerie board: " + e, 81224100); }
            }
            float roll = Rand.Value;
            if (roll < ManEater)
            {
                FishPawn shark = Spawn(SharkDef, map, cage.Position);
                if (shark != null && shark.mindState != null) shark.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter, null, true, transitionSilently: true);
                Find.LetterStack.ReceiveLetter("The man-eater", p.LabelShort + " has got the padlock off a cage in the drowned menagerie whose board says " + board + ", and the door swung open, and the straw at the back of the cage stood up. It was not empty. It was the man-eater, fed at seven, and it is late.", LetterDefOf.ThreatSmall, new LookTargets(shark != null ? (Thing)shark : p));
                return;
            }
            if (roll < ManEater + FreeOdds)
            {
                FishPawn f = Spawn(DayKinds[Rand.Range(0, DayKinds.Length)], map, cage.Position);
                PitThoughts.Give(p, "OS_PitThought_SetFree");
                Messages.Message(p.LabelShort + " has got the padlock off a cage in the drowned menagerie whose board says " + board + ", and inside, in the straw, was " + (f != null ? Find.ActiveLanguageWorker.WithIndefiniteArticle(f.LabelShort) : "something small") + ", which is not what the board said, and which came out, slowly, and looked at " + p.LabelShort + ", and swam away.", new LookTargets(f != null ? (Thing)f : p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            Messages.Message(p.LabelShort + " has got the padlock off a cage in the drowned menagerie whose board says " + board + ". Inside there's only straw, and a dent in it, as if something lay there a long time, and got out.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }
    }

    // a painted board off a menagerie cage (round 711)
    public class Building_PitMenagerieBoard : Building
    {
        public string words;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref words, "osBoardWords", null);
        }

        public override string LabelNoCount { get { return words.NullOrEmpty() ? base.LabelNoCount : base.LabelNoCount + ": " + words; } }
    }
}
