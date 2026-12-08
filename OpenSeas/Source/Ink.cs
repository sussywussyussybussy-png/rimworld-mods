// INK (Ink.FromBody, from FishPawn.ButcherProducts in FishSwim.cs and FishGrade.Butcher_Post; OS_SquidInk;
// OS_Dish_Make_InkNigiri; CompDish.inked in Cooking.cs; SushiBar.cs, in Serve and Finished). A squid, octopus,
// cuttlefish or kraken (anything with one of those words in its name), or any creature that is bloated (the
// counterpart that bursts), gives a pot of ink when butchered, two for a big one. At the sushi counter a fish and a
// pot of ink make ink-black nigiri: the plate is black, worth a quarter more, and labelled so. At the bar an
// ordinary diner thinks a quarter star the better of it; a reviewer or the critic either loves it or hates it, a
// whole star either way, and always the same way for the same person (it goes by who they are, not by chance).
//
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class Ink
    {
        public const string InkName = "OS_SquidInk";
        static readonly string[] inky = { "squid", "octopus", "cuttle", "kraken", "nautilus" };

        public static bool Inky(Pawn p)
        {
            if (p == null || p.def == null) return false;
            string n = ((p.def.defName ?? "") + " " + (p.def.label ?? "")).ToLowerInvariant();
            for (int i = 0; i < inky.Length; i++) if (n.Contains(inky[i])) return true;
            Hediff_FishGrade h = FishGrade.Of(p);
            return h != null && h.look == FishGrade.Bloated;
        }

        public static void FromBody(Pawn p, List<Thing> made)
        {
            if (made == null || !Inky(p)) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(InkName);
            if (def == null) return;
            Thing pot = ThingMaker.MakeThing(def);
            pot.stackCount = p.BodySize >= 1.5f ? 2 : 1;
            made.Add(pot);
        }

        // a reviewer's or the critic's lasting view of a black plate: true if they love it
        public static bool Loves(Pawn p) { return p != null && (p.thingIDNumber * 7919) % 2 == 0; }
    }
}
