// READING THE DROWNED BOOKS (round 1165). The drowned library's books are "written in nothing anyone can read"; a clever
// enough diver who stands by a shelf (OS_PitFeature_Bookshelf) long enough makes out something between the lines all
// the same. Each 250 ticks from PitHunt, on the drowned library: a diver with Intellectual 8 or more who keeps within a
// cell and a half of the same shelf for six looks (about half an hour) reads it ("*reading*"), learns from it
// (Intellectual experience) and, once a visit to the layer, learns the next piece of the cesspit's history
// (PitHistory.Learn, "made out, between the lines of a drowned book,"). Each shelf is read once. Per layer map, not saved.
// ErrorOnce 81224417.
// THE ARCHIVIST'S PAGE (round 1512, Fetch, Handed). "The archivist knows where everything is, and will not say": it
// will not say, but it will show. Once a diver (anyone, not only the clever ones, though not a diver who cannot read at
// all) has stood at an unread shelf for two looks, an archivist orangutan on the layer within 30 cells, calm and on its
// feet, ambles over with its armful of fallen books (a walk). When it is within three cells it takes one out, opens it at
// a page and holds it out: the shelf is read there and then (the experience, and the history piece if not yet given
// this visit, as before), with "*the right page*", and the diver gets "handed the right page" (OS_PitThought_
// ArchivistsPage, +4, two days). Once a visit to the layer (per layer map, not saved, like the rest). ErrorOnce 81237340.
// THE HONEYGUIDE (round 1571). The candle honeyguide eats wax, and like its kind it shows the way to it. At night, once a
// visit to the layer, a calm candle honeyguide within Calls cells of a diver chatters at them and flies off to a shelf
// LeadMin to LeadMax cells away (an unread one if there is one), and calls from it; when it comes within PitWays'
// Curious reach of a diver it comes back to them, and goes off to the shelf again, as honeyguides do. For LeadTicks,
// the first diver who comes within Found of that shelf finds, behind the books, the librarian's drawer of candle ends,
// hidden there to read by after the lamps were out; the page cockroaches within Scatter of it all go at once in the
// light, and the bird has the wax. The diver has "followed the honeyguide" (OS_PitThought_FollowedTheHoneyguide, +3).
// The first time ever (PitLog.libraryCandle) one stub is still alight, and comes home with a letter: the librarian's
// candle (OS_PitLibraryCandle, Building_PitLibraryCandle, minified, a small warm light that does not burn down). Every
// night at ReadHour everyone awake in its room reads a while by it: "read after hours" (OS_PitThought_ReadAfterHours,
// +2) and ReadXp Intellectual. Later times, the drawer holds the library's fines tin instead (FinesMin to FinesMax
// silver). Per layer map, not saved, like the rest. ErrorOnce 81237630 and 81237631.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    // The librarian's candle at home (round 1571): last thing at night, whoever is up in its room reads a while by it.
    public class Building_PitLibraryCandle : Building
    {
        public const int ReadHour = 22;
        public const float ReadXp = 150f;
        int lastDay = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osLibraryCandleDay", -1);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != ReadHour) return;
                lastDay = day;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                int n = 0;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.GetRoom() != room || p.Downed || !p.Awake()) continue;
                    PitThoughts.Give(p, "OS_PitThought_ReadAfterHours");
                    if (p.skills != null) p.skills.Learn(SkillDefOf.Intellectual, ReadXp, false);
                    n++;
                }
                if (n > 0) MoteMaker.ThrowText(DrawPos, Map, "*after hours*", new Color(0.95f, 0.85f, 0.5f), 3f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the librarian's candle: " + e, 81237631); }
        }
    }

    public static class PitLibrary
    {
        public const string Place = "Library", Shelf = "OS_PitFeature_Bookshelf";
        public const int MinSkill = 8, Read = 6;
        public const float Near = 1.5f, Xp = 600f;
        public const string Archivist = "Fish_Pit_Archivist", PageThought = "OS_PitThought_ArchivistsPage";
        public const int Wait = 2;                                                          // looks at a shelf before the archivist comes
        public const float Hand = 2.9f, Comes = 30f;
        static readonly HashSet<int> handed = new HashSet<int>();                           // layer map ids where the archivist has helped
        static readonly HashSet<int> readShelves = new HashSet<int>();                       // shelf thing ids
        static readonly HashSet<int> pieceGiven = new HashSet<int>();                        // layer map ids
        static readonly Dictionary<int, KeyValuePair<int, int>> reading = new Dictionary<int, KeyValuePair<int, int>>(); // pawn -> (shelf, looks)

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            ThingDef shelfDef = DefDatabase<ThingDef>.GetNamedSilentFail(Shelf);
            if (shelfDef == null) return;
            List<Thing> shelves = map.listerThings.ThingsOfDef(shelfDef);
            try { Honeyguide(map, ours, shelves); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the honeyguide: " + e, 81237630); }
            FishPawn arch = null;
            if (!handed.Contains(map.uniqueID))
            {
                try { arch = FindArchivist(map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the archivist's page: " + e, 81237340); }
            }
            bool sent = false;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                SkillRecord sk = p.skills != null ? p.skills.GetSkill(SkillDefOf.Intellectual) : null;
                if (p.Dead || p.Downed || !p.Awake() || sk == null || sk.TotallyDisabled) { reading.Remove(p.thingIDNumber); continue; }
                bool skilled = sk.Level >= MinSkill;
                if (!skilled && arch == null) { reading.Remove(p.thingIDNumber); continue; }
                Thing at = null;
                for (int j = 0; j < shelves.Count; j++)
                    if (!readShelves.Contains(shelves[j].thingIDNumber) && shelves[j].Position.InHorDistOf(p.Position, Near)) { at = shelves[j]; break; }
                if (at == null) { reading.Remove(p.thingIDNumber); continue; }
                KeyValuePair<int, int> was;
                int n = reading.TryGetValue(p.thingIDNumber, out was) && was.Key == at.thingIDNumber ? was.Value + 1 : 1;
                bool given = arch != null && n >= Wait && arch.Position.InHorDistOf(p.Position, Hand);
                if (!given)
                {
                    if (arch != null && n >= Wait && !sent) { sent = true; Fetch(arch, p, map); }      // one diver at a time
                    if (!skilled || n < Read) { reading[p.thingIDNumber] = new KeyValuePair<int, int>(at.thingIDNumber, n); continue; }
                }
                reading.Remove(p.thingIDNumber);
                readShelves.Add(at.thingIDNumber);
                MoteMaker.ThrowText(p.DrawPos, map, given ? "*the right page*" : "*reading*", new Color(0.9f, 0.86f, 0.74f), 3f);
                p.skills.Learn(SkillDefOf.Intellectual, Xp);
                bool piece = !pieceGiven.Contains(map.uniqueID) && PitHistory.Known < PitHistory.Lines.Length;
                if (given)
                {
                    handed.Add(map.uniqueID);
                    arch = null;
                    PitThoughts.Give(p, PageThought);
                    Messages.Message("An archivist orangutan has come down the aisle to " + p.LabelShort + ", taken one swollen book out of the armful it carries, opened it at a page without looking, and held it out, and waited while " + p.LabelShort + " read it. It knows where everything is. It still will not say.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                if (piece)
                {
                    pieceGiven.Add(map.uniqueID);
                    PitHistory.Learn(p, given ? "been shown, by the archivist, in a drowned book," : "made out, between the lines of a drowned book,");
                }
                else if (!given) Messages.Message(p.LabelShort + " has stood a long while at a drowned bookshelf, turning the swollen pages. None of it is writing anyone knows, and still they come away thinking.",
                    new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---------------------------------------------------------------- the honeyguide (round 1571)
        public const string Guide = "Fish_Pit_CandleJelly", GuideThought = "OS_PitThought_FollowedTheHoneyguide", CandleDef = "OS_PitLibraryCandle";
        public const float Calls = 6f, LeadMin = 6f, LeadMax = 24f, Found = 1.5f, Scatter = 10f;
        public const int LeadTicks = 5000, FinesMin = 20, FinesMax = 45;
        static readonly HashSet<int> guided = new HashSet<int>();                           // layer map ids where a honeyguide has led
        static readonly Dictionary<int, int[]> leading = new Dictionary<int, int[]>();       // layer map id -> { bird, shelf, until tick }

        static void Honeyguide(Map map, IReadOnlyList<Pawn> ours, List<Thing> shelves)
        {
            int now = Find.TickManager.TicksGame;
            int[] lead;
            if (leading.TryGetValue(map.uniqueID, out lead))
            {
                Thing shelf = null;
                for (int i = 0; i < shelves.Count; i++) if (shelves[i].thingIDNumber == lead[1]) { shelf = shelves[i]; break; }
                FishPawn bird = Bird(map, lead[0]);
                if (shelf == null || now > lead[2])
                {
                    leading.Remove(map.uniqueID);
                    if (bird != null) MoteMaker.ThrowText(bird.DrawPos, map, "*gives up*", new Color(0.95f, 0.85f, 0.5f), 2f);
                    return;
                }
                for (int i = 0; i < ours.Count; i++)
                {
                    Pawn p = ours[i];
                    if (p.Dead || p.Downed || !p.Awake() || !p.Position.InHorDistOf(shelf.Position, Found)) continue;
                    leading.Remove(map.uniqueID);
                    FoundDrawer(p, shelf, bird, map);
                    return;
                }
                if (bird == null || bird.CurJobDef == JobDefOf.Flee) return;
                if (bird.Position.InHorDistOf(shelf.Position, 2.5f)) { if (Rand.Chance(0.5f)) MoteMaker.ThrowText(bird.DrawPos, map, "*chatter*", new Color(0.95f, 0.85f, 0.5f), 2f); return; }
                if (bird.CurJobDef != JobDefOf.Goto || !bird.CurJob.targetA.Cell.InHorDistOf(shelf.Position, 2.5f)) FlyTo(bird, shelf, map);
                return;
            }
            if (guided.Contains(map.uniqueID) || !PitBiomes.NightNow()) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || !f.Spawned || f.Dead || f.Downed || f.Faction != null || f.InMentalState || f.Fish == null || f.Fish.defName != Guide) continue;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (p.Dead || p.Downed || !p.Awake() || !p.Position.InHorDistOf(f.Position, Calls)) continue;
                    Thing shelf = PickShelf(p, shelves, map);
                    if (shelf == null) continue;
                    guided.Add(map.uniqueID);
                    leading[map.uniqueID] = new[] { f.thingIDNumber, shelf.thingIDNumber, now + LeadTicks };
                    MoteMaker.ThrowText(f.DrawPos, map, "*chatter chatter*", new Color(0.95f, 0.85f, 0.5f), 3f);
                    FlyTo(f, shelf, map);
                    Messages.Message("A candle honeyguide has flown twice round " + p.LabelShort + "'s head in the dark, chattering, and gone off down an aisle, and come back, and gone again. It wants to be followed. It is calling from a shelf down there.",
                        new LookTargets(shelf), MessageTypeDefOf.NeutralEvent, false);
                    return;
                }
            }
        }

        // a shelf a little way off that the diver can get to, an unread one if there is one (round 1571)
        static Thing PickShelf(Pawn p, List<Thing> shelves, Map map)
        {
            var unread = new List<Thing>();
            var any = new List<Thing>();
            for (int i = 0; i < shelves.Count; i++)
            {
                Thing s = shelves[i];
                if (s.Position.InHorDistOf(p.Position, LeadMin) || !s.Position.InHorDistOf(p.Position, LeadMax)) continue;
                if (!map.reachability.CanReach(p.Position, s, PathEndMode.Touch, TraverseParms.For(p))) continue;
                any.Add(s);
                if (!readShelves.Contains(s.thingIDNumber)) unread.Add(s);
            }
            if (unread.Count > 0) return unread.RandomElement();
            return any.Count > 0 ? any.RandomElement() : null;
        }

        static FishPawn Bird(Map map, int id)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
                if (all[i].thingIDNumber == id)
                {
                    FishPawn f = all[i] as FishPawn;
                    return f != null && !f.Dead && !f.Downed && f.Faction == null && !f.InMentalState ? f : null;
                }
            return null;
        }

        static void FlyTo(Pawn bird, Thing shelf, Map map)
        {
            IntVec3 to;
            if (!CellFinder.TryFindRandomReachableNearbyCell(shelf.Position, map, 2, TraverseParms.For(bird), c => c.Standable(map), null, out to)) return;
            Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
            job.locomotionUrgency = LocomotionUrgency.Jog;
            bird.jobs.StartJob(job, JobCondition.InterruptForced);
        }

        static void FoundDrawer(Pawn p, Thing shelf, FishPawn bird, Map map)
        {
            int roaches = 0;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn r = all[i] as FishPawn;
                if (r == null || r.Dead || r.Downed || r.Faction != null || r.InMentalState || r.Fish == null || r.Fish.defName != "Fish_Pit_PageLouse") continue;
                if (!r.Position.InHorDistOf(shelf.Position, Scatter)) continue;
                roaches++;
                IntVec3 away;
                if (CellFinder.TryFindRandomReachableNearbyCell(r.Position, map, 14, TraverseParms.For(r), c => c.Standable(map) && !c.InHorDistOf(shelf.Position, Scatter), null, out away))
                    r.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Flee, away, shelf), JobCondition.InterruptForced);
            }
            if (roaches > 0) MoteMaker.ThrowText(shelf.DrawPos, map, "*scatter*", new Color(0.8f, 0.7f, 0.55f), 2f);
            if (bird != null) MoteMaker.ThrowText(bird.DrawPos, map, "*the wax*", new Color(0.95f, 0.85f, 0.5f), 3f);
            PitThoughts.Give(p, GuideThought);
            string roach = roaches > 0 ? " The page cockroaches eating the spines all went at once in the light, every way." : "";
            string had = bird != null ? " The honeyguide has the wax: that was the arrangement." : " There was no bird to give the wax to.";
            PitLog log = PitLog.Get;
            ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(CandleDef);
            if (log != null && !log.libraryCandle && cd != null)
            {
                log.libraryCandle = true;
                Thing c = ThingMaker.MakeThing(cd);
                Thing mini = cd.Minifiable ? MinifyUtility.MakeMinified(c) : c;
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, p.PositionHeld, map, ThingPlaceMode.Near);
                Find.LetterStack.ReceiveLetter("The librarian's candle", p.LabelShort + " followed the candle honeyguide down an aisle of the drowned library to the shelf it was calling from, and behind the books there was a little drawer let into the back of the case, and in it a librarian's hoard of candle ends: dozens of them, white and yellow, hidden there to read by after the lamps were put out." + roach + had + "\n\nOne of the stubs, in a tin holder, was still alight, down there under all that water, and it is burning no lower. " + p.LabelShort + " has it. At home, last thing at night, whoever is still up in its room will read a while by it.",
                    LetterDefOf.PositiveEvent, new LookTargets(p));
                return;
            }
            Thing tin = ThingMaker.MakeThing(ThingDefOf.Silver);
            tin.stackCount = Rand.RangeInclusive(FinesMin, FinesMax);
            int n = tin.stackCount;
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(tin)) GenPlace.TryPlaceThing(tin, p.PositionHeld, map, ThingPlaceMode.Near);
            Messages.Message(p.LabelShort + " followed the candle honeyguide to the shelf it was calling from, and behind the books found a drawer of candle ends, and under them the library's fines tin: " + n + " silver, a penny a day at a time, for books that never came back." + roach + had,
                new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // an archivist orangutan on the layer that can come and help (round 1512)
        static FishPawn FindArchivist(Map map)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && f.Spawned && !f.Dead && !f.Downed && f.Faction == null && !f.InMentalState && f.Fish != null && f.Fish.defName == Archivist) return f;
            }
            return null;
        }

        // it ambles over to a diver standing at a shelf (round 1512)
        static void Fetch(FishPawn arch, Pawn p, Map map)
        {
            if (!arch.Position.InHorDistOf(p.Position, Comes)) return;
            if (arch.CurJob != null && arch.CurJob.def == JobDefOf.Goto && arch.CurJob.targetA.Cell.InHorDistOf(p.Position, Hand)) return;
            IntVec3 to;
            if (!CellFinder.TryFindRandomReachableNearbyCell(p.Position, map, 2, TraverseParms.For(arch), c => c.Standable(map) && c != p.Position, null, out to)) return;
            Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
            job.locomotionUrgency = LocomotionUrgency.Walk;
            arch.jobs.StartJob(job, JobCondition.InterruptForced);
        }
    }
}
