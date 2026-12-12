// THE DROWNED SHELVES (the user, 11 Dec): "make drowned bookshelves interactable to where you can take old transcripts
// from them, and have random books spawn across the bookcases". Each drowned bookshelf (OS_PitFeature_Bookshelf,
// CompPitBookshelf) is found with one to three old transcripts tucked among its swollen books, and about one shelf in
// three with a real book or two still dry enough to read (a novel, textbook or schematic, made when taken). Two orders
// on the shelf send the nearest colonist to take a transcript, or the books (JobDriver_PitTakeFromShelf). An old
// transcript (OS_PitOldTranscript) is read once and falls apart (CompUseEffect_PitOldTranscript): a little Intellectual
// experience, one of the transcripts' lines, and the next piece of the cesspit's history if any is left untold. Saved.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class CompProperties_PitBookshelf : CompProperties
    {
        public CompProperties_PitBookshelf() { compClass = typeof(CompPitBookshelf); }
    }

    public class CompPitBookshelf : ThingComp
    {
        public const string JobName = "OS_PitTakeFromShelf", Transcript = "OS_PitOldTranscript";
        public const int TakeTranscript = 0, TakeBooks = 1;
        static readonly string[] BookDefs = { "Novel", "TextBook", "Schematic" };
        public bool filled;
        public int transcripts, books;

        public override void PostExposeData()
        {
            Scribe_Values.Look(ref filled, "osShelfFilled", false);
            Scribe_Values.Look(ref transcripts, "osShelfTranscripts", 0);
            Scribe_Values.Look(ref books, "osShelfBooks", 0);
        }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            if (filled) return;
            filled = true;
            transcripts = Rand.RangeInclusive(1, 3);
            books = Rand.Chance(0.35f) ? (Rand.Chance(0.25f) ? 2 : 1) : 0;
        }

        public override string CompInspectStringExtra()
        {
            List<string> s = new List<string>();
            if (transcripts > 0) s.Add("Old transcripts tucked among the books: " + transcripts);
            if (books > 0) s.Add("Books still dry enough to read: " + books);
            if (s.Count == 0) s.Add("Nothing left on it worth taking.");
            return string.Join("\n", s.ToArray());
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (parent.Map == null) yield break;
            Thing shelf = parent;
            if (transcripts > 0)
                yield return new Command_Action
                {
                    defaultLabel = "Take an old transcript",
                    defaultDesc = "Send the nearest colonist here to work one of the old transcripts out from between the swollen books without tearing it.",
                    icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitDrownedLetter", false) ?? BaseContent.BadTex,
                    action = delegate { Send(shelf, TakeTranscript); }
                };
            if (books > 0)
                yield return new Command_Action
                {
                    defaultLabel = books > 1 ? "Take the dry books" : "Take the dry book",
                    defaultDesc = "Send the nearest colonist here to take down the " + (books > 1 ? "books" : "book") + " on this shelf that the water somehow never got into.",
                    icon = ContentFinder<Texture2D>.Get("Things/Item/Book/Novel/Novel", false) ?? BaseContent.BadTex,
                    action = delegate { Send(shelf, TakeBooks); }
                };
        }

        static void Send(Thing shelf, int what)
        {
            JobDef def = DefDatabase<JobDef>.GetNamedSilentFail(JobName);
            if (def == null || shelf.Map == null) return;
            List<Pawn> cols = shelf.Map.mapPawns.FreeColonistsSpawned;
            Pawn best = null; float bestDist = 99999f;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn c = cols[i];
                if (c == null || c.Dead || c.Downed || c.InMentalState || c.jobs == null) continue;
                if (c.CurJob != null && c.CurJob.def == def && c.CurJob.targetA.Thing == shelf && c.CurJob.count == what) return;   // already going
                if (!c.CanReserveAndReach(shelf, PathEndMode.Touch, Danger.Deadly)) continue;
                float d = c.Position.DistanceToSquared(shelf.Position);
                if (d < bestDist) { bestDist = d; best = c; }
            }
            if (best == null) { Messages.Message("Nobody on this layer can reach that shelf.", new LookTargets(shelf), MessageTypeDefOf.RejectInput, false); return; }
            Job job = JobMaker.MakeJob(def, shelf);
            job.count = what;
            best.jobs.TryTakeOrderedJob(job, JobTag.Misc);
        }

        public bool Has(int what) { return what == TakeBooks ? books > 0 : transcripts > 0; }

        public void Take(Pawn by, int what)
        {
            if (by == null || by.Map == null || !Has(what)) return;
            Map map = by.Map;
            if (what == TakeBooks)
            {
                Thing last = null;
                for (; books > 0; books--)
                {
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(BookDefs.RandomElement());
                    if (d == null) continue;
                    Thing b = BookUtility.MakeBook(d, ArtGenerationContext.Outsider, null);
                    if (b != null && GenPlace.TryPlaceThing(b, by.Position, map, ThingPlaceMode.Near)) last = b;
                }
                if (last != null) MoteMaker.ThrowText(parent.DrawPos, map, "*a dry book*", new Color(0.9f, 0.86f, 0.74f), 3f);
                return;
            }
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(Transcript);
            if (td == null) return;
            transcripts--;
            Thing t = ThingMaker.MakeThing(td);
            GenPlace.TryPlaceThing(t, by.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(parent.DrawPos, map, "*an old transcript*", new Color(0.9f, 0.86f, 0.74f), 3f);
        }
    }

    public class JobDriver_PitTakeFromShelf : JobDriver
    {
        public const int Work = 240;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(delegate { CompPitBookshelf c = job.targetA.Thing.TryGetComp<CompPitBookshelf>(); return c == null || !c.Has(job.count); });
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil work = ToilMaker.MakeToil("TakeFromShelf");
            work.defaultCompleteMode = ToilCompleteMode.Delay;
            work.defaultDuration = Work;
            work.tickAction = delegate { pawn.rotationTracker.FaceTarget(job.targetA); };
            work.handlingFacing = true;
            work.WithProgressBarToilDelay(TargetIndex.A);
            work.AddFinishAction(delegate
            {
                if (work.actor == null || ticksLeftThisToil > 0) return;
                try { CompPitBookshelf c = job.targetA.Thing.TryGetComp<CompPitBookshelf>(); if (c != null) c.Take(pawn, job.count); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] taking from a drowned bookshelf: " + e, 81240121); }
            });
            yield return work;
        }
    }

    // reading an old transcript, once; then it comes apart
    public class CompUseEffect_PitOldTranscript : CompUseEffect
    {
        public const float Xp = 400f;
        static readonly string[] Lines =
        {
            "the minutes of a meeting about the water coming up, which voted to wait and see",
            "a hearing in which a woman is asked, over and over, what she saw at the bottom, and answers only \"stairs\"",
            "a ship's inquiry into a lost boat, which finds nobody to blame and lists the crew",
            "the questions of a school examination, with nobody's answers",
            "a wedding's vows, taken down word for word, with \"(laughter)\" in the margin",
            "a sermon about patience, preached, the clerk notes, to an empty hall",
            "a trial for the theft of a lantern, adjourned because the judge had gone down to look",
            "the last council's last orders, which are to leave the doors unlocked for whoever comes after",
        };

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (p.skills != null)
            {
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Intellectual);
                if (sk != null && sk.TotallyDisabled) return "Cannot read.";
            }
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            if (usedBy == null) return;
            try
            {
                if (usedBy.skills != null) usedBy.skills.Learn(SkillDefOf.Intellectual, Xp);
                bool piece = PitHistory.Known < PitHistory.Lines.Length;
                if (piece) PitHistory.Learn(usedBy, "pieced together, from an old transcript,");
                else Messages.Message(usedBy.LabelShort + " has dried out an old transcript from the drowned library and read it through: " + Lines.RandomElement() + ". It came apart in their hands at the last page.",
                    new LookTargets(usedBy), MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading an old transcript: " + e, 81240122); }
        }
    }
}
