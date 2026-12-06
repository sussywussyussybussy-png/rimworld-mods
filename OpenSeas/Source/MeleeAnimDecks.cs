// Melee Animation (co.uk.epicguru.meleeanimation) plays its executions and grapples as animations of its own: it
// hides the pawns from the game's renderer and draws them itself. On a ship's deck (a map of its own, drawn over the
// hull by Vehicle Map Framework) its drawing doesn't land where the pawns are, so all that showed was the game's
// faint "hidden pawn" outline: executions on a ship looked transparent.
// Melee Animation keeps lists of checks for who may execute, be executed and be grappled; a check of ours added to
// each says no for anyone on a deck. There the game's own execution happens instead, drawn as usual. Off the ships
// nothing changes. Without Melee Animation this does nothing. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace OpenSeas
{
    public static class MeleeAnimDecks
    {
        static readonly string[] Lists = { "CanExecutePredicates", "CanBeExecutedPredicates", "CanBeGrappledPredicates" };

        public static void Patch(List<string> notes)
        {
            Type ac = AccessTools.TypeByName("AM.Controller.ActionController");
            if (ac == null) return;
            int added = 0;
            Predicate<Pawn> check = OffDeck;
            foreach (string name in Lists)
            {
                try
                {
                    FieldInfo f = AccessTools.Field(ac, name);
                    List<Predicate<Pawn>> list = f == null ? null : f.GetValue(null) as List<Predicate<Pawn>>;
                    if (list == null || list.Contains(check)) continue;
                    list.Add(check);
                    added++;
                }
                catch (Exception e) { Log.Warning("[Open Seas] Melee Animation on decks (" + name + "): " + e.Message); }
            }
            notes.Add(added == Lists.Length ? "Melee Animation: no animated executions or grapples on ship decks"
                : "Melee Animation on decks: only " + added + " of " + Lists.Length + " checks added");
        }

        static bool OffDeck(Pawn p)
        {
            try { return p == null || p.MapHeld == null || !Decks.IsDeck(p.MapHeld); }
            catch { return true; }
        }
    }
}
