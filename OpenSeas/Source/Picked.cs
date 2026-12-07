// PICKED THIS MORNING (CompPicked on the garnish crops and the garnishes; Picked.Carry, Picked.Fresh). Radish
// roots, citron fruit and scallion stalks remember when they were harvested (when the thing was made), and a
// garnish made from them remembers the harvest of the oldest of what went into it (Carry, called where the game
// makes a recipe's products, in Cooking.cs). A garnish served at the bar within a day of that harvest counts
// double in the review, "picked this morning" (SushiBar.cs, where the side is set out). Selected, a crop or
// garnish that fresh says so. A stack is as old as the oldest thing put on it. Things from before this update,
// and things bought, count from when they first appeared.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class CompProperties_Picked : CompProperties
    {
        public CompProperties_Picked() { compClass = typeof(CompPicked); }
    }

    public class CompPicked : ThingComp
    {
        public int pickedTick = -1;

        public override void PostPostMake()
        {
            base.PostPostMake();
            pickedTick = Find.TickManager == null ? 0 : Find.TickManager.TicksGame;
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref pickedTick, "osPicked", -1);
        }

        public override void PreAbsorbStack(Thing otherStack, int count)
        {
            base.PreAbsorbStack(otherStack, count);
            CompPicked o = otherStack == null ? null : otherStack.TryGetComp<CompPicked>();
            if (o != null && o.pickedTick < pickedTick) pickedTick = o.pickedTick;
        }

        public override void PostSplitOff(Thing piece)
        {
            base.PostSplitOff(piece);
            CompPicked o = piece == null ? null : piece.TryGetComp<CompPicked>();
            if (o != null) o.pickedTick = pickedTick;
        }

        public override string CompInspectStringExtra()
        {
            return Picked.Fresh(parent) ? "Picked today: set out at a sushi bar before tomorrow, it counts double." : null;
        }
    }

    public static class Picked
    {
        public const int FreshTicks = 60000;

        public static bool Fresh(Thing t)
        {
            CompPicked c = t == null ? null : t.TryGetComp<CompPicked>();
            return c != null && c.pickedTick >= 0 && Find.TickManager.TicksGame - c.pickedTick < FreshTicks;
        }

        // A thing just made of these ingredients is as fresh as the oldest picked thing among them.
        public static void Carry(Thing made, List<Thing> ingredients)
        {
            CompPicked c = made == null ? null : made.TryGetComp<CompPicked>();
            if (c == null || ingredients == null) return;
            int oldest = int.MaxValue;
            for (int i = 0; i < ingredients.Count; i++)
            {
                CompPicked o = ingredients[i] == null ? null : ingredients[i].TryGetComp<CompPicked>();
                if (o != null && o.pickedTick >= 0 && o.pickedTick < oldest) oldest = o.pickedTick;
            }
            if (oldest != int.MaxValue) c.pickedTick = oldest;
        }
    }
}
