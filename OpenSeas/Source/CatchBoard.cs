// THE CATCH BOARD (OS_CatchBoard). A slate on a stand by the kitchen door. It does nothing but tell: what fish the
// colony has on this map, tier by tier and kind by kind, how many of them are live from a tank, what the fish of the
// day is and whether there is any, and what each sushi bar's request or banquet is still waiting for. It is read on
// its inspect pane in brief and in full from its Read button, so a dive can be planned without opening every shelf.
//
// THE DIVE LIST AND THE DISHES (Wanted). The board opens with what is missing. "To dive for": the fish of the day
// when there is none in store, and a fish a booked banquet's magnate asked for. "To cook": a request no plate in
// the bar's stock answers, the plates a banquet still lacks course by course, and a dish of the house with none in
// the stock. Under each bar it also counts the dishes in its stock ring by style, and warns when a diner seated
// there wants a style of which there is none.
// C# 5.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_CatchBoard : Building
    {
        static Texture2D readIcon;

        // How many of this fish lie on the map (unforbidden or not: it is what the colony has), and how many are live.
        public static int Count(Map map, ThingDef def, out int live)
        {
            live = 0;
            if (map == null || def == null) return 0;
            int n = 0;
            List<Thing> all = map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                Thing t = all[i];
                if (t == null || !t.Spawned || t.Position.Fogged(map)) continue;
                n += t.stackCount;
                if (FishTiers.Live(t)) live += t.stackCount;
            }
            return n;
        }

        // The whole board, as lines.
        public static List<string> Lines(Map map)
        {
            var lines = new List<string>();
            if (map == null) return lines;
            try
            {
                List<string> dive, cook;
                Wanted(map, out dive, out cook);
                if (dive.Count > 0) lines.Add("TO DIVE FOR: " + string.Join("; ", dive.ToArray()) + ".");
                if (cook.Count > 0) lines.Add("TO COOK: " + string.Join("; ", cook.ToArray()) + ".");
                if (dive.Count == 0 && cook.Count == 0) lines.Add("Nothing is wanted that the stores and the bars' stock lack.");
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the dive list: " + e, 81223408); }
            ThingDef today = BarProgress.FishOfDay;
            if (today != null)
            {
                int tl;
                int tn = Count(map, today, out tl);
                lines.Add("Fish of the day: " + today.label + (tn > 0 ? " (" + tn + " in store)" : " (none in store)"));
            }
            string season = BarProgress.SeasonLine(map);
            if (season != null) lines.Add(season + ".");
            try
            {
                int idx = BarProgress.SeasonIndex(map);
                if (idx >= 0)
                {
                    var best = new List<string>(); var poor = new List<string>();
                    List<ThingDef> kinds = FishTiers.AllFish;
                    for (int i = 0; i < kinds.Count; i++)
                    {
                        int s = FishTiers.InSeason(kinds[i], idx);
                        if (s > 0) best.Add(kinds[i].label); else if (s < 0) poor.Add(kinds[i].label);
                    }
                    if (best.Count > 0) lines.Add("At their best this season (a dish of them is a step finer): " + Some(best) + ".");
                    if (poor.Count > 0) lines.Add("Poor this season (a step worse): " + Some(poor) + ".");
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the season's fish: " + e, 81223416); }
            List<ThingDef> fish = FishTiers.AllFish;
            for (int tier = FishTiers.Legendary; tier >= FishTiers.Common; tier--)
            {
                var sb = new StringBuilder();
                int total = 0;
                for (int i = 0; i < fish.Count; i++)
                {
                    ThingDef d = fish[i];
                    if (d == null || FishTiers.Of(d) != tier) continue;
                    int live;
                    int n = Count(map, d, out live);
                    if (n <= 0) continue;
                    total += n;
                    if (sb.Length > 0) sb.Append(", ");
                    sb.Append(d.label + " " + n + (live > 0 ? " (" + live + " live)" : ""));
                }
                lines.Add(FishTiers.Label(tier).CapitalizeFirst() + ": " + (total == 0 ? "none" : total + " - " + sb));
            }
            foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (bar == null || !bar.Spawned) continue;
                if (bar.wantDef != null) lines.Add(bar.LabelCap + " is asked for " + bar.RequestLabel() + ".");
                if (bar.banquetStage == 1) lines.Add(bar.LabelCap + " is offered a banquet: " + bar.BanquetCourses(false) + ", " + bar.banquetPer + " plates of each.");
                else if (bar.banquetStage == 2) lines.Add(bar.LabelCap + " has a banquet booked: " + bar.BanquetCourses(false) + ", " + bar.banquetPer + " plates of each.");
                else if (bar.banquetStage == 3) lines.Add(bar.LabelCap + " is holding a banquet: " + bar.BanquetCourses(true) + ".");
                if (bar.house != null) lines.Add(bar.LabelCap + "'s dish of the house is " + bar.house.label + " (streak " + bar.houseStreak + ").");
                // the dishes in its ring, by style, and anyone seated who wants what is not there
                List<Thing> stock = bar.Stock();
                int[] byStyle = new int[6];
                for (int i = 0; i < stock.Count; i++) byStyle[Mathf.Clamp(Diners.StyleOf(stock[i].def), 0, 5)] += stock[i].stackCount;
                lines.Add(bar.LabelCap + "'s stock: " + byStyle[Diners.Raw] + " raw, " + byStyle[Diners.Fried] + " fried, " + byStyle[Diners.Grilled] + " grilled, " + byStyle[Diners.Stew] + " stew, " + byStyle[Diners.Grand] + " grand" + (byStyle[Diners.Any] > 0 ? ", " + byStyle[Diners.Any] + " other" : "") + ".");
                for (int i = 0; i < bar.seats.Count; i++)
                {
                    Pawn p = bar.seats[i];
                    if (p == null) continue;
                    int taste = Diners.Taste(p);
                    if (taste > Diners.Any && taste <= Diners.Grand && byStyle[taste] == 0)
                        lines.Add("  " + p.LabelShort + " is seated there and wants " + Diners.TasteLabel(taste) + ": there is none.");
                }
            }
            return lines;
        }

        static string Some(List<string> names)
        {
            names.Sort();
            if (names.Count <= 10) return string.Join(", ", names.ToArray());
            return string.Join(", ", names.GetRange(0, 10).ToArray()) + " and " + (names.Count - 10) + " more";
        }

        // What is missing: fish to bring up, and plates to make.
        public static void Wanted(Map map, out List<string> dive, out List<string> cook)
        {
            dive = new List<string>(); cook = new List<string>();
            if (map == null) return;
            int live;
            ThingDef today = BarProgress.FishOfDay;
            if (today != null && Count(map, today, out live) == 0) dive.Add(today.label + " (the fish of the day)");
            foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (bar == null || !bar.Spawned) continue;
                List<Thing> stock = bar.Stock();
                int[] byStyle = new int[6];
                bool houseHere = false, askedHere = false;
                for (int i = 0; i < stock.Count; i++)
                {
                    byStyle[Mathf.Clamp(Diners.StyleOf(stock[i].def), 0, 5)] += stock[i].stackCount;
                    if (bar.house != null && stock[i].def == bar.house) houseHere = true;
                    if (bar.Wanted(stock[i])) askedHere = true;
                }
                if (bar.wantDef != null && !askedHere) cook.Add(bar.RequestLabel() + " (asked for at " + bar.Label + ")");
                if (bar.house != null && !houseHere) cook.Add(bar.house.label + " (" + bar.Label + "'s dish of the house, none in its stock)");
                if (bar.banquetStage >= 2)
                {
                    for (int k = 0; k < bar.banquetStyles.Count; k++)
                    {
                        int style = bar.banquetStyles[k];
                        int need = bar.banquetStage == 3 ? bar.BanquetOwed(style) : bar.banquetPer;
                        int have = style >= 0 && style < 6 ? byStyle[style] : 0;
                        if (have < need) cook.Add((need - have) + " more of " + Diners.TasteLabel(style) + " (" + bar.Label + "'s banquet)");
                    }
                    if (bar.banquetFish != null && Count(map, bar.banquetFish, out live) == 0)
                    {
                        string wish = bar.banquetFish.label + " (the magnate's wish at " + bar.Label + ")";
                        if (!dive.Contains(wish)) dive.Add(wish);
                    }
                }
            }
        }

        public override string GetInspectString()
        {
            var sb = new StringBuilder();
            string b = base.GetInspectString();
            if (!b.NullOrEmpty()) sb.AppendLine(b);
            try
            {
                if (Spawned)
                {
                    ThingDef today = BarProgress.FishOfDay;
                    if (today != null) sb.AppendLine("Fish of the day: " + today.label);
                    int[] n = new int[4];
                    List<ThingDef> fish = FishTiers.AllFish;
                    for (int i = 0; i < fish.Count; i++)
                    {
                        int tier = FishTiers.Of(fish[i]);
                        if (tier < 0 || tier > 3) continue;
                        int live;
                        n[tier] += Count(Map, fish[i], out live);
                    }
                    sb.AppendLine("Fish in store: " + n[3] + " legendary, " + n[2] + " rare, " + n[1] + " fine, " + n[0] + " common");
                    List<string> dive, cook;
                    Wanted(Map, out dive, out cook);
                    if (dive.Count > 0) sb.AppendLine("To dive for: " + string.Join("; ", dive.ToArray()));
                    if (cook.Count > 0) sb.AppendLine("To cook: " + string.Join("; ", cook.ToArray()));
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading the catch board: " + e, 81223394); }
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
                defaultDesc = "What fish the colony has here, by tier and kind, what today's fish is, and what the sushi bars are waiting for.",
                icon = readIcon,
                action = delegate { Find.WindowStack.Add(new Dialog_CatchBoard(this)); }
            };
        }
    }

    public class Dialog_CatchBoard : Window
    {
        Building_CatchBoard board;
        Vector2 scroll;
        float height = 600f;
        List<string> lines;
        int readAt = -9999;

        public Dialog_CatchBoard(Building_CatchBoard board)
        {
            this.board = board;
            doCloseButton = true;
            doCloseX = true;
            absorbInputAroundWindow = false;
            closeOnClickedOutside = true;
        }

        public override Vector2 InitialSize { get { return new Vector2(620f, 520f); } }

        public override void DoWindowContents(Rect inRect)
        {
            if (board == null || board.Destroyed || !board.Spawned) { Close(); return; }
            // the board is read again every couple of seconds, not every frame
            int now = Find.TickManager.TicksGame;
            if (lines == null || now - readAt > 120 || now < readAt)
            {
                readAt = now;
                try { lines = Building_CatchBoard.Lines(board.Map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] writing up the catch board: " + e, 81223395); lines = new List<string>(); }
            }
            Rect body = new Rect(inRect.x, inRect.y, inRect.width, inRect.height - 50f);
            Rect view = new Rect(0f, 0f, body.width - 18f, height);
            Widgets.BeginScrollView(body, ref scroll, view);
            var l = new Listing_Standard();
            l.Begin(view);
            Text.Font = GameFont.Medium;
            l.Label("The catch board");
            Text.Font = GameFont.Small;
            l.GapLine();
            for (int i = 0; i < lines.Count; i++) l.Label(lines[i]);
            height = Mathf.Max(200f, l.CurHeight + 20f);
            l.End();
            Widgets.EndScrollView();
        }
    }
}
