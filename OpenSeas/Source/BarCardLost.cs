// THE CARD LOST (14 Dec, backlog 369). A keeper of a gold-stamped card (THE CARD KEPT BACK, BarKeptCard.cs) who dies on
// the colony's land has it found on them, and the host puts it up behind the bar in a little frame: the bar on the map
// they died on, or else the colony's first bar. Every living regular who thought well of them (opinion above nothing)
// takes a sad memory of it (OS_TheCardFramed, -2, five days), and for each the bar's name rises by CardFame, up to
// CardFameMost for one card. The framed cards are listed on the bar's pane. Kept in the bar's cardsFramed (saved,
// "osCardsFramed"). Called from Regulars.Tidy before a gone regular is struck off. ErrorOnce 81241386. Not tested in
// the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarCardLost
    {
        public const float CardFame = 0.5f, CardFameMost = 2f;
        public const string Thought = "OS_TheCardFramed";

        public static void Gone(BarWorld w, Pawn p)
        {
            if (w == null || p == null || !p.Dead || w.keptCards == null || !w.keptCards.Contains(p.thingIDNumber)) return;
            Map died = p.MapHeld;
            if (died == null || !died.IsPlayerHome) return;
            Building_SushiBar bar = null;
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
                foreach (Building_SushiBar b in maps[m].listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                {
                    if (b == null || !b.Spawned) continue;
                    if (b.Map == died) { bar = b; break; }
                    if (bar == null) bar = b;
                }
            if (bar == null) return;
            w.keptCards.Remove(p.thingIDNumber);
            string n = p.LabelShort;
            if (bar.cardsFramed == null) bar.cardsFramed = new List<string>();
            if (!bar.cardsFramed.Contains(n)) bar.cardsFramed.Add(n);
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            int knew = 0;
            for (int i = 0; i < w.regulars.Count; i++)
            {
                Pawn r = w.regulars[i];
                if (r == null || r == p || r.Dead || r.relations == null || r.needs == null || r.needs.mood == null) continue;
                if (r.relations.OpinionOf(p) <= 0) continue;
                if (t != null) r.needs.mood.thoughts.memories.TryGainMemory(t);
                knew++;
            }
            float fame = Mathf.Min(CardFameMost, knew * CardFame);
            bar.reputation = Mathf.Min(100f, bar.reputation + fame);
            if (bar.Spawned) MoteMaker.ThrowText(bar.DrawPos, bar.Map, "a card in a frame", new Color(1f, 0.85f, 0.35f), 4f);
            Messages.Message("They found " + n + "'s card on them, the one with the bar's name stamped on it in gold, worn soft at the corners. The host has put it up behind " + bar.Label + " in a little frame." +
                (knew > 0 ? " " + knew + (knew == 1 ? " regular who knew them stood and looked at it a long time" : " regulars who knew them stood and looked at it a long time") + ", and think the better of the bar for keeping it." : ""),
                new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
        }
    }

    public partial class Building_SushiBar
    {
        public List<string> cardsFramed = new List<string>();

        void CardsFramedExpose()
        {
            Scribe_Collections.Look(ref cardsFramed, "osCardsFramed", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && cardsFramed == null) cardsFramed = new List<string>();
        }

        string CardsFramedLine()
        {
            if (cardsFramed == null || cardsFramed.Count == 0) return null;
            string names = "";
            for (int i = 0; i < cardsFramed.Count; i++) names += (i == 0 ? "" : i == cardsFramed.Count - 1 ? " and " : ", ") + cardsFramed[i];
            return "Framed behind the bar: " + (cardsFramed.Count == 1 ? "the gold card of " : "the gold cards of ") + names + ".";
        }
    }
}
