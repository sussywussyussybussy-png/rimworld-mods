// THE CARD KEPT BACK (14 Dec, backlog 320). A regular whose card (THE CARD IN THE HAND, backlog 64) shows KeptAt visits
// is given a card of their own to keep, the bar's name stamped on it in gold: once, with a message and a good memory
// (OS_TheCardKept, +5, ten days). (The backlog says a hundred visits; a visit is a plate more than half a day after the
// last, so KeptAt is fifty, which a faithful regular reaches in a few years.) They show it at any bar of the colony's:
// they are seated ahead of any queue (as a gold card is, GoldInQueue). And whoever is at the bar when they show it sees
// it and asks how to get one: for KeptSeen ticks after a keeper is seated at a bar, a new diner there needs only what a
// diner who saw a regular greeted at the door needs to be won (four and a half stars, and certain; Regulars.Reviewed's
// keen). Kept in BarWorld.keptCards (saved, "osKeptCards"); the bar's keptSeenAt is not saved. Not tested in the game.
// ErrorOnce 81241371 (the keeper seated). C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarKeptCard
    {
        public const int KeptAt = 50, KeptSeen = 5000;
        public const string Thought = "OS_TheCardKept";

        public static bool Kept(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            return w != null && p != null && w.keptCards != null && w.keptCards.Contains(p.thingIDNumber) && Regulars.Is(p);
        }

        // From Regulars.CardNote, after a visit is noted.
        public static void Noted(BarWorld w, Pawn p, int visits)
        {
            if (w == null || p == null || visits < KeptAt) return;
            if (w.keptCards == null) w.keptCards = new List<int>();
            if (w.keptCards.Contains(p.thingIDNumber)) return;
            w.keptCards.Add(p.thingIDNumber);
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
            if (p.Spawned) MoteMaker.ThrowText(p.DrawPos, p.Map, "a card of their own", new Color(1f, 0.85f, 0.35f), 4f);
            Messages.Message(p.LabelShort + "'s card shows " + visits + " visits. The host has given them a card of their own to keep, the bar's name stamped on it in gold: they will be seated first at any of the colony's bars, and whoever sees it will want one.",
                new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // The cards of those no longer regulars are thrown away.
        public static void Tidy(BarWorld w)
        {
            if (w == null || w.keptCards == null) return;
            for (int i = w.keptCards.Count - 1; i >= 0; i--)
            {
                bool still = false;
                for (int k = 0; k < w.regulars.Count && !still; k++) if (w.regulars[k] != null && w.regulars[k].thingIDNumber == w.keptCards[i]) still = true;
                if (!still) w.keptCards.RemoveAt(i);
            }
        }
    }

    public partial class Building_SushiBar
    {
        int keptSeenAt = -99999;

        // A keeper of a card has just been seated here: they show it.
        void KeptSeated(Pawn diner, int now)
        {
            if (!BarKeptCard.Kept(diner)) return;
            bool fresh = now - keptSeenAt > BarKeptCard.KeptSeen;
            keptSeenAt = now;
            if (fresh && diner.Spawned) MoteMaker.ThrowText(diner.DrawPos, Map, "*shows the gold card*", new Color(1f, 0.85f, 0.35f), 3.5f);
        }

        // Has a keeper shown their card here lately? (Regulars.Reviewed: a new diner who saw it is keen.)
        public bool SawKeptCard() { return Find.TickManager.TicksGame - keptSeenAt <= BarKeptCard.KeptSeen; }
    }
}
