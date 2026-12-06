// THE GUEST BOOK (OS_GuestBook). A book on a stand by the bar. While the colony has one on a map, the best thing a
// diner at that map's bars says each day is written in it when the day is over (GuestBook.Heard, called from the
// bar as each review is given; only reviews of four stars and up are in the running, and the first of the day's
// best wins a tie). The book keeps its last hundred entries for good (BarWorld.guestBook, newest last). It is
// read on its inspect pane (the latest) and from its Read button (all of them). Every ten entries are a point of
// beauty, up to ten points (StatPart_FameScroll counts them with the scroll's names).
// C# 5.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class GuestBook
    {
        public const int Most = 100;

        public static List<string> Entries()
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return new List<string>();
            if (w.guestBook == null) w.guestBook = new List<string>();
            return w.guestBook;
        }

        public static int Beauty() { return Mathf.Min(10, Entries().Count / 10); }

        static bool BookOn(Map map)
        {
            if (map == null) return false;
            List<Building> all = map.listerBuildings.allBuildingsColonist;
            for (int i = 0; i < all.Count; i++) if (all[i] is Building_GuestBook) return true;
            return false;
        }

        // Yesterday's best, if there was one, goes into the book.
        public static void Flush()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.bookLine.NullOrEmpty() || w.bookDay == GenDate.DaysPassed) return;
            if (w.guestBook == null) w.guestBook = new List<string>();
            w.guestBook.Add(w.bookLine);
            while (w.guestBook.Count > Most) w.guestBook.RemoveAt(0);
            w.bookLine = null; w.bookStars = 0f;
        }

        // A diner has said this of a plate. said: the words, as Diners.Voice gives them (in quotes, a space before).
        public static void Heard(Map map, Pawn diner, ThingDef dish, float stars, string said)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || diner == null || dish == null || said.NullOrEmpty()) return;
            Flush();
            if (stars < 4f || !BookOn(map)) return;
            if (!w.bookLine.NullOrEmpty() && w.bookDay == GenDate.DaysPassed && stars <= w.bookStars) return;
            w.bookDay = GenDate.DaysPassed;
            w.bookStars = stars;
            w.bookLine = "Day " + (GenDate.DaysPassed + 1) + ", " + diner.LabelShort + (diner.Faction != null && !diner.Faction.IsPlayer ? " of " + diner.Faction.Name : "") + ", of the " + dish.label + ":" + said;
        }

        // What will be written tonight, if nothing better is said.
        public static string Today()
        {
            BarWorld w = BarWorld.Get;
            return w == null || w.bookLine.NullOrEmpty() || w.bookDay != GenDate.DaysPassed ? null : w.bookLine;
        }
    }

    public class Building_GuestBook : Building
    {
        static Texture2D readIcon;

        public override string GetInspectString()
        {
            var sb = new StringBuilder();
            string b = base.GetInspectString();
            if (!b.NullOrEmpty()) sb.AppendLine(b);
            try
            {
                GuestBook.Flush();
                List<string> lines = GuestBook.Entries();
                if (lines.Count == 0) sb.AppendLine("Its pages are empty. The best thing said at the bar each day is written in when the day is over.");
                else
                {
                    sb.AppendLine("Entries: " + lines.Count + " (beauty +" + GuestBook.Beauty() + ")");
                    sb.AppendLine("Latest: " + lines[lines.Count - 1]);
                }
                string today = GuestBook.Today();
                if (today != null) sb.AppendLine("Today's best so far: " + today);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading the guest book: " + e, 81223423); }
            return sb.ToString().TrimEndNewlines();
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer) yield break;
            if (readIcon == null) readIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/CatchBoardRead", false) ?? BaseContent.BadTex;
            yield return new Command_Action
            {
                defaultLabel = "Read",
                defaultDesc = "Everything written in the guest book, newest first.",
                icon = readIcon,
                action = delegate
                {
                    GuestBook.Flush();
                    List<string> lines = GuestBook.Entries();
                    var text = new StringBuilder();
                    text.AppendLine("The guest book: the best thing said at the bar on each day.");
                    text.AppendLine();
                    if (lines.Count == 0) text.AppendLine("Nothing yet.");
                    for (int i = lines.Count - 1; i >= 0; i--) { text.AppendLine(lines[i]); text.AppendLine(); }
                    Find.WindowStack.Add(new Dialog_MessageBox(text.ToString().TrimEndNewlines()));
                }
            };
        }
    }
}
