// PAID UP (14 Dec, backlog 365, "the slate's last name"). When a regular settles their whole tab at a bar and with that
// nobody anywhere owes the house a single silver, the host writes PAID UP across the slate in big letters and leaves it
// up for a week (PaidUpDays). The regular who wiped off the last name pays for that evening's meal in cash, since the host
// will not write their name back under it. While it stands, every diner served at this bar sees it and thinks the house
// honest: PaidUpStars better, and the review says so. The first regular to run a new tab in that week is chaffed for it
// by the others (OS_ChaffedUnderPaidUp, -1, a day), and the slate is just a slate again. Kept in paidUpUntil (saved,
// "osPaidUpUntil"). ErrorOnce 81241377 (the review), 81241378 (settling up). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public const float PaidUpStars = 0.25f;
        public const int PaidUpDays = 7;
        int paidUpUntil = -1;

        void PaidUpExpose()
        {
            Scribe_Values.Look(ref paidUpUntil, "osPaidUpUntil", -1);
        }

        bool PaidUpStanding { get { return paidUpUntil > 0 && Find.TickManager.TicksGame < paidUpUntil; } }

        // Settling up: was that the last name on the slate? True if the host wrote PAID UP across it just now.
        bool PaidUpNow(Pawn diner, int owed)
        {
            if (diner == null || owed <= 0 || PaidUpStanding || Regulars.TabTotal() > 0) return false;
            paidUpUntil = Find.TickManager.TicksGame + PaidUpDays * GenDate.TicksPerDay;
            MoteMaker.ThrowText(DrawPos, Map, "PAID UP", new Color(0.95f, 0.95f, 0.85f), 5f);
            Messages.Message(diner.LabelShort + " paid off the last silver anybody owed " + Label + ", and the host rubbed out the last name on the slate and wrote PAID UP across it in big letters. It will stay up a week.",
                new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // The review: the slate reads PAID UP, and the diner thinks the house honest.
        void PaidUpSeen(ref float stars, ref string why)
        {
            if (!PaidUpStanding) return;
            stars = Mathf.Min(5f, stars + PaidUpStars);
            why += ", and thought the house an honest one, seeing PAID UP across the slate";
        }

        // Settling up: a regular runs a new tab while PAID UP stands. The others rib them for it, and it comes down.
        void PaidUpBroken(Pawn diner)
        {
            if (!PaidUpStanding || diner == null) return;
            paidUpUntil = -1;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_ChaffedUnderPaidUp");
            if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
            MoteMaker.ThrowText(diner.DrawPos, Map, "*ribbed*", new Color(1f, 0.85f, 0.7f), 3.5f);
            Messages.Message(diner.LabelShort + " was the first to put a meal on the slate at " + Label + " under PAID UP, and the other regulars did not let them hear the end of it. The host rubbed it out and wrote their name.",
                new LookTargets(diner), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
