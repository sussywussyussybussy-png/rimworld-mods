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
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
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
