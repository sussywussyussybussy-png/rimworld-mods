// CELLAR BOOK (Dialog_CellarBook; the "Cellar book" button on any soy cask). One window for what the colony is
// keeping and ageing on this map: every soy cask with what is in it and how far along each clock is, then how
// much there is in store of everything the kitchen lays down: soy, aged soy, two-year soy, sake, tea, matcha,
// condiment sets, pickled fish, cut ice (with how many blocks lie in an ice house) and ambergris. It is read
// again every couple of seconds while it is open. Things carried by pawns are not counted.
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
                string line = "  " + def.LabelCap + ": " + n;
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
            for (int i = 0; i < lines.Count; i++) { if (lines[i].Length == 0) l.Gap(8f); else l.Label(lines[i]); }
            height = Mathf.Max(200f, l.CurHeight + 20f);
            l.End();
            Widgets.EndScrollView();
        }
    }
}
