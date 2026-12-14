// THE CHILD'S RED CUP (14 Dec, backlog 310). A visiting child (not the colony's) given shaved ice red with berry syrup
// at a bar (SYRUP ON THE ICE, backlog 53) remembers it as the best thing of the visit (OS_TheRedCup, +4, six days), and
// their people remember that the child did: the faction is written down with the year. In a later year, in summer, the
// first diner of that faction to be served at any bar asks for the red cup. If the ice goes out red: half a star more,
// a quarter more in the tip, and a message ("they came back for the red cup"). If there is no ice or no syrup in reach: a
// quarter star less, they are let down. Either way the entry is spent. One entry for each faction, at most MaxKept.
// Kept in BarWorld.redCupFactions / redCupYears (saved, "osRedCupFactions", "osRedCupYears"). Called from the bar's
// shaved ice (SushiBar.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarRedCup
    {
        public const int MaxKept = 12;
        public const string Thought = "OS_TheRedCup";

        static bool Visiting(Pawn p)
        {
            return p != null && p.Faction != null && p.Faction != Faction.OfPlayer && p.DevelopmentalStage == DevelopmentalStage.Child;
        }

        // A child has been given the red cup.
        public static void Given(Pawn child, int year)
        {
            if (!Visiting(child)) return;
            BarWorld w = BarWorld.Get;
            if (w == null) return;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            if (t != null && child.needs != null && child.needs.mood != null) child.needs.mood.thoughts.memories.TryGainMemory(t);
            if (w.redCupFactions == null) w.redCupFactions = new List<int>();
            if (w.redCupYears == null) w.redCupYears = new List<int>();
            int f = child.Faction.loadID;
            int at = w.redCupFactions.IndexOf(f);
            if (at >= 0) { if (at < w.redCupYears.Count) w.redCupYears[at] = year; return; }
            if (w.redCupFactions.Count >= MaxKept) { w.redCupFactions.RemoveAt(0); if (w.redCupYears.Count > 0) w.redCupYears.RemoveAt(0); }
            w.redCupFactions.Add(f);
            w.redCupYears.Add(year);
        }

        // Does this diner's people come asking for the red cup this summer? True if they asked (the entry is then spent).
        public static bool Asks(Pawn diner, int year)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.redCupFactions == null || diner == null || diner.Faction == null || diner.Faction == Faction.OfPlayer) return false;
            int at = w.redCupFactions.IndexOf(diner.Faction.loadID);
            if (at < 0 || at >= w.redCupYears.Count || w.redCupYears[at] >= year) return false;
            w.redCupFactions.RemoveAt(at);
            w.redCupYears.RemoveAt(at);
            return true;
        }
    }
}
