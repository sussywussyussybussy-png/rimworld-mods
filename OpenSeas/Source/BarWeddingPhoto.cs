// THE WEDDING PHOTOGRAPH (backlog 31, Design/CookingBacklog.md). After a wedding at the bar that ends under fireworks
// (FIREWORKS FOR A WEDDING, the end of the wedding in SushiBar.cs), the couple leave a small framed photograph of the
// evening: OS_WeddingPhotograph, a little building on a stand (it is not hung on a wall: it stands on the floor,
// a counter or a shelf), set down packed near the bar for the colony to place. It is worth a little beauty, and its
// inspect text names the couple and the day.
//  - The couple are the bar's couple when the wedding made them regulars (Regulars.Couple); otherwise the first two
//    guests of one faction still on the map, as Couple would take them. With no pair to be found it is still left,
//    "of a couple whose names nobody wrote down".
//  - THEIR PHOTOGRAPH STILL UP (Tip, from the tip on the couple's anniversary): when one of the couple eats at the bar
//    on their anniversary and their own photograph is in the bar's reach, they tip a fifth more and say so.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_WeddingPhotograph : Building
    {
        public string names = "", day = "", idA = "", idB = "";

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref names, "names", "");
            Scribe_Values.Look(ref day, "day", "");
            Scribe_Values.Look(ref idA, "idA", "");
            Scribe_Values.Look(ref idB, "idB", "");
        }

        public bool Of(Pawn p)
        {
            return p != null && ((idA.Length > 0 && p.ThingID == idA) || (idB.Length > 0 && p.ThingID == idB));
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string mine = names.Length > 0
                ? "The wedding of " + names + (day.Length > 0 ? ", " + day : "") + ", under the fireworks."
                : "A wedding under the fireworks, of a couple whose names nobody wrote down" + (day.Length > 0 ? ", " + day : "") + ".";
            return s.NullOrEmpty() ? mine : s + "\n" + mine;
        }
    }

    public static class WeddingPhoto
    {
        public const string Def = "OS_WeddingPhotograph";

        // Left at the end of a wedding under fireworks. a and b may be null: the first pair of guests is taken.
        public static void Leave(Building_SushiBar bar, Pawn a, Pawn b)
        {
            if (bar == null || !bar.Spawned) return;
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(Def);
            if (d == null) return;
            if (a == null || b == null)
            {
                a = null; b = null;
                IReadOnlyList<Pawn> all = bar.Map.mapPawns.AllPawnsSpawned;
                for (int k = 0; k < all.Count && b == null; k++)
                {
                    Pawn p = all[k];
                    if (p == null || !BarMap.IsGuest(p) || !p.RaceProps.Humanlike || p.Downed) continue;
                    if (a == null) a = p;
                    else if (p.Faction == a.Faction) b = p;
                }
                if (b == null) a = null;
            }
            Building_WeddingPhotograph photo = ThingMaker.MakeThing(d) as Building_WeddingPhotograph;
            if (photo == null) return;
            if (a != null && b != null)
            {
                photo.names = a.LabelShort + " and " + b.LabelShort;
                photo.idA = a.ThingID; photo.idB = b.ThingID;
            }
            try { photo.day = GenDate.DateFullStringAt(GenTicks.TicksAbs, Find.WorldGrid.LongLatOf(bar.Map.Tile)); }
            catch (Exception) { photo.day = ""; }
            Thing put = d.Minifiable ? (Thing)MinifyUtility.MakeMinified(photo) : photo;
            if (put == null || !GenPlace.TryPlaceThing(put, bar.Position, bar.Map, ThingPlaceMode.Near)) return;
            Messages.Message((photo.names.Length > 0 ? photo.names : "The couple") + " have left " + bar.Label + " a photograph of their wedding under the fireworks, in a little frame on a stand. Put it where they will see it when they come back.", new LookTargets(put), MessageTypeDefOf.PositiveEvent, false);
        }

        // THEIR PHOTOGRAPH STILL UP: on the couple's anniversary, their own photograph in the bar's reach.
        public static float Tip(Building_SushiBar bar, Pawn diner, float tip, ref string why)
        {
            if (bar == null || !bar.Spawned || diner == null) return tip;
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(Def);
            if (d == null) return tip;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(d);
            for (int i = 0; i < all.Count; i++)
            {
                Building_WeddingPhotograph p = all[i] as Building_WeddingPhotograph;
                if (p == null || !p.Spawned || !p.Of(diner) || !p.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                why += ", finding their wedding photograph still up by the bar";
                return Mathf.Max(tip, 0.1f) * 1.2f;
            }
            return tip;
        }
    }
}
