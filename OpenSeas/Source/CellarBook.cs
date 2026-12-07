// CELLAR BOOK (Dialog_CellarBook; the "Cellar book" button on any soy cask). One window for what the colony is
// keeping and ageing on this map: every soy cask with what is in it and how far along each clock is, then how
// much there is in store of everything the kitchen lays down: soy, aged soy, two-year soy, sake, tea, matcha,
// condiment sets, pickled fish, cut ice (with how many blocks lie in an ice house) and ambergris. It is read
// again every couple of seconds while it is open. Things carried by pawns are not counted.
// It also opens from a bar's ledger, and ends with what each bar used yesterday (CELLAR BOOK FROM THE BAR, SushiBar.cs).
//
// LOW STOCK MARKS (BarWorld.cellarMarks; Mark, SetMark, ShortLine; the marks at the foot of the window; the
// catch board). At the foot of the cellar book each kept thing has a mark: a number set with the - and +
// buttons beside it (steps of five, nothing below nought; nought is no mark). When the map has fewer of the
// thing in store than its mark, its line under "In store" is drawn red with the mark beside it, and the catch
// board says "The cellar is short of ..." with every such thing and how many there are against how many are
// wanted. The marks are the colony's, the same on every map, and are saved.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Dialog_CellarBook : Window
    {
        Map map;
        Vector2 scroll;
        float height = 600f;
        List<string> lines;
        int readAt = -9999;

        static readonly string[] kept = { Building_SoyCask.SoyName, Building_SoyCask.AgedName, Building_SoyCask.VintageName, "OS_Sake", "OS_TeaLeaves", "OS_TeaPot", "OS_Matcha",
            "OS_CondimentSet", Building_SoyCask.AgedSetName, "OS_Dish_Pickled", "OS_Miso", "OS_FishStock", IceCutting.BlockName, "OS_Ambergris" };

        // LOW STOCK MARKS
        public static int Mark(string defName)
        {
            BarWorld w = BarWorld.Get;
            int n;
            if (w == null || w.cellarMarks == null || !w.cellarMarks.TryGetValue(defName, out n)) return 0;
            return n;
        }
        public static void SetMark(string defName, int n)
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return;
            if (w.cellarMarks == null) w.cellarMarks = new Dictionary<string, int>();
            if (n <= 0) w.cellarMarks.Remove(defName); else w.cellarMarks[defName] = n;
        }
        // What this map's cellar is short of, for the catch board; null if nothing.
        public static string ShortLine(Map map)
        {
            if (map == null) return null;
            string s = "";
            for (int i = 0; i < kept.Length; i++)
            {
                int mark = Mark(kept[i]);
                if (mark <= 0) continue;
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(kept[i]);
                if (def == null) continue;
                int n = Count(map, def);
                if (n < mark) s += (s.Length > 0 ? ", " : "") + def.label + " (" + n + " of " + mark + ")";
            }
            return s.Length == 0 ? null : "The cellar is short of " + s + ".";
        }

        // CELLAR BOOK FROM THE BAR (SushiBar.cs): is this one of the kept things?
        public static bool Keeps(string defName)
        {
            for (int i = 0; i < kept.Length; i++) if (kept[i] == defName) return true;
            return false;
        }

        public Dialog_CellarBook(Map map)
        {
            this.map = map;
            doCloseButton = true;
            doCloseX = true;
            absorbInputAroundWindow = false;
            closeOnClickedOutside = true;
        }

        public override Vector2 InitialSize { get { return new Vector2(560f, 520f); } }

        static int Count(Map map, ThingDef def)
        {
            int n = 0;
            List<Thing> all = map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++) if (all[i] != null && all[i].Spawned) n += all[i].stackCount;
            return n;
        }

        public static List<string> Lines(Map map)
        {
            var lines = new List<string>();
            int casks = 0;
            foreach (Building_SoyCask cask in map.listerBuildings.AllBuildingsColonistOfClass<Building_SoyCask>())
            {
                if (cask == null || !cask.Spawned) continue;
                casks++;
                lines.Add("Cask " + casks + ": " + cask.StateLine());
            }
            if (casks == 0) lines.Add("No soy cask on this map.");
            lines.Add("");
            lines.Add("In store:");
            for (int i = 0; i < kept.Length; i++)
            {
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(kept[i]);
                if (def == null) continue;
                int n = Count(map, def);
                int lowMark = Mark(kept[i]);                    // LOW STOCK MARKS: a line that begins with ! is drawn red
                string line = (lowMark > 0 && n < lowMark ? "!" : "") + "  " + def.LabelCap + ": " + n + (lowMark > 0 ? " (mark " + lowMark + ")" : "");
                if (n > 0) line += "  (" + (n * def.BaseMarketValue).ToString("0") + " silver)";
                if (kept[i] == IceCutting.BlockName && n > 0)
                {
                    int housed = 0;
                    List<Thing> blocks = map.listerThings.ThingsOfDef(def);
                    for (int b = 0; b < blocks.Count; b++) if (IceCutting.InIceHouse(blocks[b])) housed += blocks[b].stackCount;
                    line += ", " + housed + " in an ice house";
                }
                lines.Add(line);
            }
            // CELLAR BOOK FROM THE BAR: what each bar used yesterday, and how long the store lasts at that pace
            bool any = false;
            foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (bar == null || !bar.Spawned) continue;
                Dictionary<string, int> used = bar.UsedYesterday;
                if (used == null || used.Count == 0) continue;
                if (!any) { lines.Add(""); lines.Add("Used yesterday:"); any = true; }
                for (int i = 0; i < kept.Length; i++)
                {
                    int n;
                    if (!used.TryGetValue(kept[i], out n) || n <= 0) continue;
                    ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(kept[i]);
                    if (def == null) continue;
                    int store = Count(map, def);
                    lines.Add("  " + bar.Label + ": " + n + " " + def.label + (store <= 0 ? ", and there is none left in store." : ", and the store of " + store + " lasts " + (store / (float)n).ToString("0.#") + " days at that pace."));
                }
            }
            return lines;
        }

        public override void DoWindowContents(Rect inRect)
        {
            if (map == null || !Find.Maps.Contains(map)) { Close(); return; }
            int now = Find.TickManager.TicksGame;
            if (lines == null || now - readAt > 120 || now < readAt)
            {
                readAt = now;
                try { lines = Lines(map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] writing up the cellar book: " + e, 81223524); lines = new List<string>(); }
            }
            Rect body = new Rect(inRect.x, inRect.y, inRect.width, inRect.height - 50f);
            Rect view = new Rect(0f, 0f, body.width - 18f, height);
            Widgets.BeginScrollView(body, ref scroll, view);
            var l = new Listing_Standard();
            l.Begin(view);
            Text.Font = GameFont.Medium;
            l.Label("The cellar book");
            Text.Font = GameFont.Small;
            l.GapLine();
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Length == 0) l.Gap(8f);
                else if (lines[i][0] == '!') { Color was = GUI.color; GUI.color = new Color(1f, 0.45f, 0.4f); l.Label(lines[i].Substring(1)); GUI.color = was; }
                else l.Label(lines[i]);
            }
            // LOW STOCK MARKS: a mark for each kept thing
            l.Gap(8f);
            l.Label("Marks (below its mark a thing is shown in red, and the catch board says so):");
            for (int i = 0; i < kept.Length; i++)
            {
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(kept[i]);
                if (def == null) continue;
                Rect row = l.GetRect(26f);
                int mark = Mark(kept[i]);
                Widgets.Label(new Rect(row.x + 12f, row.y + 2f, row.width - 150f, 24f), def.LabelCap + ": " + (mark <= 0 ? "no mark" : mark.ToString()));
                if (Widgets.ButtonText(new Rect(row.xMax - 130f, row.y, 60f, 24f), "- 5")) { SetMark(kept[i], Mathf.Max(0, mark - 5)); lines = null; }
                if (Widgets.ButtonText(new Rect(row.xMax - 64f, row.y, 60f, 24f), "+ 5")) { SetMark(kept[i], mark + 5); lines = null; }
            }
            height = Mathf.Max(200f, l.CurHeight + 20f);
            l.End();
            Widgets.EndScrollView();
        }
    }
}
