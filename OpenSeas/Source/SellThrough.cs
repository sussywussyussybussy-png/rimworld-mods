// SELL-THROUGH (DayLog; BarWorld.madeLog, filled from Dishes.Judge; Building_SushiBar.soldLog, filled in Sold; on
// the menu, at the end of each dish's row). Beside each dish on a bar's menu stand two numbers for the last three
// days, today included: how many plates of it the colony's kitchens made, and how many this bar sold. A dish
// that is made far more than it sells (three or more over, and less than half sold) is marked with "over", so a
// par set too high shows as plates that will be thrown away. The made count is the whole colony's, every map
// and every bar together, because a plate is not made for one bar; the sold count is this bar's own. Both
// are kept in the save and forget anything older than three days.
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    // Counts of things by kind and by day, forgetting what is older than Keep days.
    public class DayLog : IExposable
    {
        public const int Keep = 3;
        List<ThingDef> defs = new List<ThingDef>();
        List<int> days = new List<int>();
        List<int> counts = new List<int>();

        void Mend()
        {
            if (defs == null) defs = new List<ThingDef>();
            if (days == null) days = new List<int>();
            if (counts == null) counts = new List<int>();
            int today = GenDate.DaysPassed;
            for (int i = defs.Count - 1; i >= 0; i--)
                if (i >= days.Count || i >= counts.Count || defs[i] == null || today - days[i] >= Keep || days[i] > today)
                {
                    defs.RemoveAt(i);
                    if (i < days.Count) days.RemoveAt(i);
                    if (i < counts.Count) counts.RemoveAt(i);
                }
            while (days.Count > defs.Count) days.RemoveAt(days.Count - 1);
            while (counts.Count > defs.Count) counts.RemoveAt(counts.Count - 1);
        }

        public void Add(ThingDef def, int n)
        {
            if (def == null || n <= 0) return;
            Mend();
            int today = GenDate.DaysPassed;
            for (int i = 0; i < defs.Count; i++)
                if (defs[i] == def && days[i] == today) { counts[i] += n; return; }
            defs.Add(def); days.Add(today); counts.Add(n);
        }

        public int Sum(ThingDef def)
        {
            if (def == null) return 0;
            Mend();
            int sum = 0;
            for (int i = 0; i < defs.Count; i++) if (defs[i] == def) sum += counts[i];
            return sum;
        }

        public void ExposeData()
        {
            Scribe_Collections.Look(ref defs, "defs", LookMode.Def);
            Scribe_Collections.Look(ref days, "days", LookMode.Value);
            Scribe_Collections.Look(ref counts, "counts", LookMode.Value);
        }
    }

    public static class SellThrough
    {
        // A dish has just been made (Dishes.Judge).
        public static void Made(Thing dish)
        {
            try
            {
                BarWorld w = BarWorld.Get;
                if (w == null || dish == null) return;
                if (w.madeLog == null) w.madeLog = new DayLog();
                w.madeLog.Add(dish.def, dish.stackCount);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] sell-through, made: " + e, 81223665); }
        }

        // "  made 9, sold 4" for the menu's row, with "over" when far more is made than sold; "" when neither.
        public static string Line(Building_SushiBar bar, ThingDef dish)
        {
            try
            {
                BarWorld w = BarWorld.Get;
                int made = w == null || w.madeLog == null ? 0 : w.madeLog.Sum(dish);
                int sold = bar == null || bar.soldLog == null ? 0 : bar.soldLog.Sum(dish);
                if (made == 0 && sold == 0) return "";
                return "   made " + made + ", sold " + sold + (made - sold >= 3 && sold * 2 < made ? " (over)" : "");
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] sell-through: " + e, 81223666); return ""; }
        }
    }
}
