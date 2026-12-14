// THE TRADER'S LETTER (14 Dec, backlog 314). A tab paid by post (PAID BY POST, backlog 58, PostTick) comes with a few
// lines from the regular, and the host reads them out at the bar. The first diner of that regular's people to be served
// at this bar that day or the next is told how they are getting on, and takes it kindly: LetterStars better, and the
// review says so, naming them. One letter at a time; a second replaces the first. Kept in letterFrom, letterFaction,
// letterDay (saved, "osLetterFrom", "osLetterFaction", "osLetterDay"). ErrorOnce 81241374 (at the review). Not tested in
// the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public const float LetterStars = 0.25f;
        string letterFrom;
        int letterFaction = -1, letterDay = -1;

        void LetterExpose()
        {
            Scribe_Values.Look(ref letterFrom, "osLetterFrom", null);
            Scribe_Values.Look(ref letterFaction, "osLetterFaction", -1);
            Scribe_Values.Look(ref letterDay, "osLetterDay", -1);
        }

        // PostTick: the tab came by post, with a letter.
        void LetterSent(Pawn regular)
        {
            if (regular == null || regular.Faction == null || regular.Faction == Faction.OfPlayer) return;
            letterFrom = regular.LabelShort;
            letterFaction = regular.Faction.loadID;
            letterDay = GenDate.DaysPassed;
            Messages.Message("With the silver came a few lines from " + letterFrom + ", in their own hand: how they are getting on, and that they will come when they can. The host will read them out to the next of their people at " + Label + ".", new LookTargets(this), MessageTypeDefOf.SilentInput, false);
        }

        // The review: is this diner the first of the letter-writer's people since it came?
        void LetterRead(Pawn diner, ref float stars, ref string why)
        {
            if (letterFaction < 0 || diner == null || diner.Faction == null || diner.Faction.loadID != letterFaction) return;
            if (GenDate.DaysPassed - letterDay > 1) { letterFaction = -1; letterFrom = null; return; }
            if (diner.LabelShort == letterFrom) return;
            stars = Mathf.Min(5f, stars + LetterStars);
            why += ", and the host read them " + (letterFrom ?? "a friend") + "'s letter, and they were glad of the news";
            if (diner.Spawned) MoteMaker.ThrowText(diner.DrawPos, Map, "news from " + (letterFrom ?? "home"), new Color(0.95f, 0.9f, 0.75f), 3.5f);
            letterFaction = -1; letterFrom = null;
        }
    }
}
