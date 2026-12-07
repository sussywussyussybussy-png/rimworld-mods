// BOOKING BOOK (Dialog_BookingBook; the "Booking book" button on a sushi bar; Building_SushiBar.BookingLines).
// One window for what the bar has been asked to do: tonight's seats booked by name and what they asked for,
// a wedding (with how many plates and whether a legendary centrepiece and a pressed cake are in the stock), a
// banquet asked for or booked, the festival, a regular's birthday tonight and the regulars' birthdays in the
// next five days, and the wedding couple's anniversary. Where it can, a line says whether the stock would
// answer it now. It reads what the bar already holds; nothing is saved and nothing is changed by it. It is
// read again every couple of seconds while it is open.
// HOUSEHOLD'S SEAT: a button to give one regular household the bar's last seat as their own (a float menu).
// TURN A BOOKING DOWN: the exception to "nothing is changed". Under the lines, a button to refuse a booked
// wedding before its day and one to refuse a named party before they are due, each confirmed first.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Dialog_BookingBook : Window
    {
        Building_SushiBar bar;
        Vector2 scroll;
        float height = 500f;
        List<string> lines;
        int readAt = -9999;

        public Dialog_BookingBook(Building_SushiBar bar)
        {
            this.bar = bar;
            doCloseButton = true;
            doCloseX = true;
            absorbInputAroundWindow = false;
            closeOnClickedOutside = true;
        }

        public override Vector2 InitialSize { get { return new Vector2(640f, 560f); } }

        protected override float Margin { get { return 0f; } }

        // What kind of entry a line begins, by its words: its stripe colour.
        static Color Kind(string head)
        {
            string h = head.ToLowerInvariant();
            if (h.StartsWith("a reviewer")) return new Color(0.78f, 0.62f, 0.98f);
            if (h.Contains("wedding")) return new Color(0.98f, 0.62f, 0.78f);
            if (h.Contains("banquet")) return BarStyle.Gold;
            if (h.Contains("festival")) return BarStyle.Bad;
            if (h.Contains("birthday") || h.Contains("anniversary")) return BarStyle.Warn;
            if (h.StartsWith("in the stock")) return BarStyle.Sea;
            return BarStyle.Good;
        }

        static bool Worry(string line)
        {
            string s = line.ToLowerInvariant();
            return s.Contains("not enough") || s.Contains("none in the stock") || s.Contains("no legendary") || s.Contains("not confirmed") || s.Contains(": none") || s.Contains("not yet");
        }

        // Each line that does not start with spaces begins an entry; the indented lines under it go in its card.
        void Entries(Listing_Standard l)
        {
            int i = 0;
            Color was = GUI.color;
            GameFont font = Text.Font;
            while (i < lines.Count)
            {
                if (lines[i].Length == 0) { i++; continue; }
                string head = lines[i];
                var subs = new List<string>();
                int k = i + 1;
                while (k < lines.Count && lines[k].StartsWith("    ")) { subs.Add(lines[k].Trim()); k++; }
                float w = l.ColumnWidth - 24f;
                Text.Font = GameFont.Small;
                float h = 8f + Text.CalcHeight(head, w);
                Text.Font = GameFont.Tiny;
                for (int s = 0; s < subs.Count; s++) h += Text.CalcHeight(subs[s], w - 10f) + 2f;
                h += 6f;
                Rect card = l.GetRect(h);
                BarStyle.Panel(card, Kind(head));
                float y = card.y + 4f;
                Text.Font = GameFont.Small;
                GUI.color = head.ToUpperInvariant().StartsWith("THE ") && head.Contains(", now") ? BarStyle.Gold : BarStyle.Cream;
                float hh = Text.CalcHeight(head, w);
                Widgets.Label(new Rect(card.x + 12f, y, w, hh), head);
                y += hh;
                Text.Font = GameFont.Tiny;
                for (int s = 0; s < subs.Count; s++)
                {
                    float sh = Text.CalcHeight(subs[s], w - 10f);
                    GUI.color = Worry(subs[s]) ? BarStyle.Warn : BarStyle.Muted;
                    Widgets.Label(new Rect(card.x + 22f, y + 2f, w - 10f, sh), subs[s]);
                    y += sh + 2f;
                }
                GUI.color = was;
                Text.Font = font;
                l.Gap(6f);
                i = k;
            }
            GUI.color = was;
            Text.Font = font;
        }

        public override void DoWindowContents(Rect inRect)
        {
            if (bar == null || !bar.Spawned) { Close(); return; }
            int now = Find.TickManager.TicksGame;
            if (lines == null || now - readAt > 120 || now < readAt)
            {
                readAt = now;
                try { lines = bar.BookingLines(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] writing up the booking book: " + e, 81223541); lines = new List<string>(); }
                try
                {
                    // REVIEWERS: who has written ahead, under the stock line
                    List<string> coming = Reviewers.ComingLines(bar);
                    if (coming.Count > 0) { coming.Add(""); lines.InsertRange(Mathf.Min(2, lines.Count), coming); }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the reviewers in the booking book: " + e, 81223755); }
            }
            inRect = BarStyle.Frame(inRect, "The booking book", bar.Label + "  -  tonight and the days to come", Dialog_BarMenu.Accent(bar));
            Rect body = new Rect(inRect.x, inRect.y, inRect.width, inRect.height - 50f);
            Rect view = new Rect(0f, 0f, body.width - 18f, height);
            Widgets.BeginScrollView(body, ref scroll, view);
            var l = new Listing_Standard();
            l.maxOneColumn = true;
            l.Begin(view);
            Text.Font = GameFont.Small;
            Entries(l);
            try
            {
                // HOUSEHOLD'S SEAT
                if (bar.households != null && bar.households.Count > 0)
                {
                    l.GapLine();
                    if (l.ButtonText("Named seat: " + (bar.houseSeat.NullOrEmpty() ? "nobody's" : "the " + bar.houseSeat + " household's")))
                    {
                        List<FloatMenuOption> opts = new List<FloatMenuOption>();
                        opts.Add(new FloatMenuOption("Nobody (take the plate off)", delegate { bar.houseSeat = null; }));
                        for (int i = 0; i < bar.households.Count; i++)
                        {
                            string name = bar.households[i];
                            opts.Add(new FloatMenuOption("The " + name + " household", delegate { bar.houseSeat = name; }));
                        }
                        Find.WindowStack.Add(new FloatMenu(opts));
                    }
                }
                // TURN A BOOKING DOWN
                if (bar.CanRefuseWedding || bar.CanRefuseTable) l.GapLine();
                if (bar.CanRefuseWedding && l.ButtonText("Turn the wedding down (reputation -1)"))
                    Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("Send the bar's regrets to the wedding party? The bar's name falls by one. Failing the evening itself would cost a good deal more. This cannot be undone.", delegate { bar.RefuseWedding(); lines = null; }, false, null));
                if (bar.CanRefuseTable && l.ButtonText("Turn the " + bar.tableName + " party down (reputation -0.5)"))
                    Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("Write to the " + bar.tableName + " party that the bar cannot have them? They are forgotten, and the evenings they had here with them. This cannot be undone.", delegate { bar.RefuseTable(); lines = null; }, false, null));
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] turning a booking down: " + e, 81223707); }
            height = Mathf.Max(200f, l.CurHeight + 20f);
            l.End();
            Widgets.EndScrollView();
        }
    }
}
