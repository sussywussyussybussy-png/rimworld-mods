// RUNNING COSTS, PROFIT AND KITCHEN HYGIENE at the sushi bar (Building_SushiBar, Dialog_BarLedger; hooks in SushiBar.cs).
//
// WHAT A PLATE COSTS (UnitCost, MoneyNote from UseNote and the tasting flight; MoneyServeStart at the top of Serve;
// MoneyPlate in Finished). Everything the bar uses up is costed when it goes out: from the ingredients the thing
// remembers (CompIngredients) and how much of each its recipe takes, at their market value; failing that, the
// cheapest ingredients its recipe allows; failing that, two fifths of its own worth. Costs are cached by dish and
// ingredients. What goes out in the same tick as a Serve, if it is a meal, is that diner's plate: its cost, its
// food poisoning and its cook are kept against the diner (pendIds...) until they pay, when the plate's bill and
// cost go into the dish's record (moneyDishes).
//
// THE BOOKS (moneyDays; MoneyTake from Pay and PayInSea). Each business day runs from 4h to 4h, so the night
// trade counts with the evening it follows. A day keeps its takings, ingredient cost, wages, plates and
// poisonings, and the same split by hour band (BarHours: dawn, lunch, afternoon, evening, night). The last eight
// days are kept.
//
// WAGES (wage, set in the ledger; MoneyTick from BarTick, PayWages; WageStaff). Off (0) unless the player sets it.
// While the bar is open in its hours, each of the staff (WageStaff: host, apprentice, musicians, waiter) who is awake on
// the map is counted as working that day, and their hours are counted by band. When the bar shuts and the last
// diner is gone, each who worked is paid the day's wage, once a day: from loose silver by the till first, then
// the strongbox. The coin goes to the foot of their bed. Paid staff are glad (OS_BarWagePaid); if the silver
// runs short, the rest are not (OS_BarWageUnpaid), and one message says who. Wages are split over the bands by
// staff hours in the profit report.
//
// FOOD POISONING (Poisoned, in Finished before the inspector eats). The plate is destroyed, not eaten by the
// game, so the game's own roll never happens: the bar rolls it instead, from the plate's CompFoodPoisonable (set
// when it was cooked, by a dirty kitchen or a poor cook) and the diner's own resistance. A diner who falls ill
// has the FoodPoisoning hediff, takes two stars off the review, and costs the bar three reputation; a message
// names the dish and the cook. Dishes without the comp are given it at startup (BarHygieneDefs).
//
// THE INSPECTOR (HygieneFine, InspectFindings, from Inspection). Besides filth and spoiling food, the inspector
// now fines a dirty kitchen (the dirtiest indoor room with a bench that makes dishes) and each poisoning since
// the last visit. Any of them fails the inspection.
// C# 5.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    // One business day in the books.
    public class BarMoneyDay : IExposable
    {
        public int day = -1;
        public int take, wages, plates, sick;
        public float cost;
        public List<int> bandTake = new List<int>();
        public List<float> bandCost = new List<float>();
        public List<int> bandWage = new List<int>();
        public List<int> bandStaff = new List<int>();       // staff ticks worked in each band

        public BarMoneyDay() { Fill(); }

        public void Fill()
        {
            if (bandTake == null) bandTake = new List<int>();
            if (bandCost == null) bandCost = new List<float>();
            if (bandWage == null) bandWage = new List<int>();
            if (bandStaff == null) bandStaff = new List<int>();
            while (bandTake.Count < BarHours.Count) bandTake.Add(0);
            while (bandCost.Count < BarHours.Count) bandCost.Add(0f);
            while (bandWage.Count < BarHours.Count) bandWage.Add(0);
            while (bandStaff.Count < BarHours.Count) bandStaff.Add(0);
        }

        public int Cost { get { return Mathf.RoundToInt(cost); } }
        public int Profit { get { return take - Cost - wages; } }

        public void ExposeData()
        {
            Scribe_Values.Look(ref day, "day", -1);
            Scribe_Values.Look(ref take, "take");
            Scribe_Values.Look(ref wages, "wages");
            Scribe_Values.Look(ref plates, "plates");
            Scribe_Values.Look(ref sick, "sick");
            Scribe_Values.Look(ref cost, "cost");
            Scribe_Collections.Look(ref bandTake, "bandTake", LookMode.Value);
            Scribe_Collections.Look(ref bandCost, "bandCost", LookMode.Value);
            Scribe_Collections.Look(ref bandWage, "bandWage", LookMode.Value);
            Scribe_Collections.Look(ref bandStaff, "bandStaff", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) Fill();
        }
    }

    // One dish, over all time: plates, what they were billed and what they cost.
    public class BarMoneyDish : IExposable
    {
        public ThingDef def;
        public int plates, take;
        public float cost;

        public float PerPlate { get { return plates > 0 ? (take - cost) / plates : 0f; } }

        public void ExposeData()
        {
            Scribe_Defs.Look(ref def, "def");
            Scribe_Values.Look(ref plates, "plates");
            Scribe_Values.Look(ref take, "take");
            Scribe_Values.Look(ref cost, "cost");
        }
    }

    // Dishes that somehow lack food poisoning get it, so a plate from a dirty kitchen can make a diner ill.
    [StaticConstructorOnStartup]
    public static class BarHygieneDefs
    {
        static BarHygieneDefs()
        {
            try
            {
                List<ThingDef> all = DefDatabase<ThingDef>.AllDefsListForReading;
                for (int i = 0; i < all.Count; i++)
                {
                    ThingDef d = all[i];
                    if (d == null || !d.IsIngestible || !Dishes.IsDish(d) || d.HasComp(typeof(CompFoodPoisonable))) continue;
                    if (d.comps == null) d.comps = new List<CompProperties>();
                    d.comps.Add(new CompProperties_FoodPoisonable());
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] giving dishes food poisoning: " + e, 81233000); }
        }
    }

    public partial class Building_SushiBar
    {
        public int wage;                                        // silver a day to each of the staff who worked (0: no wages)
        public const int WageMax = 200, MoneyDaysKept = 8;
        public List<BarMoneyDay> moneyDays = new List<BarMoneyDay>();
        public List<BarMoneyDish> moneyDishes = new List<BarMoneyDish>();
        public int sickTotal, sickSinceInspect;                 // diners taken ill with food poisoning from the bar
        // the plate each seated diner was served, until they pay
        List<int> pendIds = new List<int>();
        List<float> pendCost = new List<float>();
        List<float> pendPoison = new List<float>();
        List<int> pendCause = new List<int>();
        List<string> pendCook = new List<string>();
        List<int> pendTick = new List<int>();
        // who has worked today (thingIDNumber), and whether they have been paid for it
        List<int> workedIds = new List<int>();
        List<int> workedPaid = new List<int>();
        int workedDay = -1;
        Pawn moneyFor;                  // the diner being served this tick (not saved)
        int moneyForTick = -1;
        string hygieneWords;            // what the last inspection found in the kitchen (not saved)

        void MoneyExpose()
        {
            Scribe_Values.Look(ref wage, "osWage");
            Scribe_Values.Look(ref sickTotal, "osSickTotal");
            Scribe_Values.Look(ref sickSinceInspect, "osSickSinceInspect");
            Scribe_Values.Look(ref workedDay, "osWorkedDay", -1);
            Scribe_Collections.Look(ref moneyDays, "osMoneyDays", LookMode.Deep);
            Scribe_Collections.Look(ref moneyDishes, "osMoneyDishes", LookMode.Deep);
            Scribe_Collections.Look(ref pendIds, "osPendIds", LookMode.Value);
            Scribe_Collections.Look(ref pendCost, "osPendCost", LookMode.Value);
            Scribe_Collections.Look(ref pendPoison, "osPendPoison", LookMode.Value);
            Scribe_Collections.Look(ref pendCause, "osPendCause", LookMode.Value);
            Scribe_Collections.Look(ref pendCook, "osPendCook", LookMode.Value);
            Scribe_Collections.Look(ref pendTick, "osPendTick", LookMode.Value);
            Scribe_Collections.Look(ref workedIds, "osWorkedIds", LookMode.Value);
            Scribe_Collections.Look(ref workedPaid, "osWorkedPaid", LookMode.Value);
            if (Scribe.mode != LoadSaveMode.PostLoadInit) return;
            if (moneyDays == null) moneyDays = new List<BarMoneyDay>();
            moneyDays.RemoveAll(delegate(BarMoneyDay d) { return d == null; });
            if (moneyDishes == null) moneyDishes = new List<BarMoneyDish>();
            moneyDishes.RemoveAll(delegate(BarMoneyDish d) { return d == null || d.def == null; });
            if (pendIds == null || pendCost == null || pendPoison == null || pendCause == null || pendCook == null || pendTick == null
                || pendCost.Count != pendIds.Count || pendPoison.Count != pendIds.Count || pendCause.Count != pendIds.Count || pendCook.Count != pendIds.Count || pendTick.Count != pendIds.Count)
            {
                pendIds = new List<int>(); pendCost = new List<float>(); pendPoison = new List<float>();
                pendCause = new List<int>(); pendCook = new List<string>(); pendTick = new List<int>();
            }
            if (workedIds == null || workedPaid == null || workedPaid.Count != workedIds.Count) { workedIds = new List<int>(); workedPaid = new List<int>(); }
        }

        // ---- the business day: 4h to 4h, local time
        public int BizDay
        {
            get
            {
                if (!Spawned) return -1;
                int d = GenLocalDate.Year(Map) * GenDate.DaysPerYear + GenLocalDate.DayOfYear(Map);
                return GenLocalDate.HourOfDay(Map) < 4 ? d - 1 : d;
            }
        }

        public BarMoneyDay MoneyDay(int day, bool make)
        {
            if (moneyDays == null) moneyDays = new List<BarMoneyDay>();
            for (int i = moneyDays.Count - 1; i >= 0; i--) if (moneyDays[i].day == day) return moneyDays[i];
            if (!make || day < 0) return null;
            if (moneyDays.Count > 0 && moneyDays[moneyDays.Count - 1].day > day) return null;
            var d = new BarMoneyDay();
            d.day = day;
            moneyDays.Add(d);
            while (moneyDays.Count > MoneyDaysKept) moneyDays.RemoveAt(0);
            return d;
        }

        int MoneyBand { get { return Mathf.Clamp(BarHours.Now(this), 0, BarHours.Count - 1); } }

        // ---- takings (from Pay and PayInSea)
        void MoneyTake(int silver)
        {
            if (silver <= 0 || !Spawned) return;
            BarMoneyDay d = MoneyDay(BizDay, true);
            if (d == null) return;
            d.take += silver;
            d.bandTake[MoneyBand] += silver;
        }

        // ---- what goes out (from UseNote, and the tasting flight)
        void MoneyServeStart(Pawn diner)
        {
            moneyFor = diner;
            moneyForTick = Find.TickManager.TicksGame;
        }

        static bool IsPlate(ThingDef def)
        {
            return def != null && def.IsIngestible && def.ingestible != null && (def.ingestible.IsMeal || Dishes.IsDish(def));
        }

        void MoneyNote(Thing t)
        {
            if (t == null || t.def == null || !Spawned) return;
            float c = UnitCost(t);
            BarMoneyDay d = MoneyDay(BizDay, true);
            if (d != null) { d.cost += c; d.bandCost[MoneyBand] += c; }
            if (moneyFor == null || moneyForTick != Find.TickManager.TicksGame || !IsPlate(t.def)) return;
            int at = PendAt(moneyFor.thingIDNumber, true);
            pendCost[at] += c;
            CompDish cd = t.TryGetComp<CompDish>();
            CompFoodPoisonable fp = t.TryGetComp<CompFoodPoisonable>();
            if (fp != null && fp.PoisonPercent > pendPoison[at])
            {
                pendPoison[at] = fp.PoisonPercent;
                pendCause[at] = CauseOf(fp);
                pendCook[at] = cd == null ? null : cd.madeBy;
            }
            if (pendCook[at] == null && cd != null) pendCook[at] = cd.madeBy;
        }

        int PendAt(int id, bool make)
        {
            int at = pendIds.IndexOf(id);
            if (at >= 0 || !make) return at;
            pendIds.Add(id); pendCost.Add(0f); pendPoison.Add(0f); pendCause.Add(0); pendCook.Add(null); pendTick.Add(Find.TickManager.TicksGame);
            return pendIds.Count - 1;
        }

        void PendRemove(int at)
        {
            pendIds.RemoveAt(at); pendCost.RemoveAt(at); pendPoison.RemoveAt(at); pendCause.RemoveAt(at); pendCook.RemoveAt(at); pendTick.RemoveAt(at);
        }

        // ---- the plate is paid for (in Finished): its bill and its cost go to the dish
        void MoneyPlate(Pawn diner, ThingDef def, int silver)
        {
            if (def == null) return;
            int at = diner == null ? -1 : PendAt(diner.thingIDNumber, false);
            float cost = at >= 0 ? pendCost[at] : DefCost(def);
            if (at >= 0) PendRemove(at);
            BarMoneyDish m = null;
            for (int i = 0; i < moneyDishes.Count; i++) if (moneyDishes[i].def == def) { m = moneyDishes[i]; break; }
            if (m == null) { m = new BarMoneyDish(); m.def = def; moneyDishes.Add(m); }
            m.plates++;
            m.take += Mathf.Max(0, silver);
            m.cost += cost;
            BarMoneyDay d = MoneyDay(BizDay, true);
            if (d != null) d.plates++;
        }

        // ---- food poisoning (in Finished, before the inspector's line)
        void Poisoned(Pawn diner, ThingDef def, ref float stars, ref string why)
        {
            if (diner == null || def == null || diner.Dead || diner.health == null) return;
            int at = PendAt(diner.thingIDNumber, false);
            if (at < 0 || pendPoison[at] <= 0f) return;
            float factor = 1f;
            try { factor = FoodUtility.GetFoodPoisonChanceFactor(diner); }
            catch (Exception) { factor = 1f; }
            float chance = pendPoison[at] * factor;
            pendPoison[at] = 0f;
            if (!Rand.Chance(chance)) return;
            diner.health.AddHediff(HediffDefOf.FoodPoisoning);
            stars = Mathf.Max(1f, stars - 2f);
            why += ", and was ill with food poisoning after";
            reputation = Mathf.Max(0f, reputation - 3f);
            sickTotal++;
            sickSinceInspect++;
            BarMoneyDay d = MoneyDay(BizDay, true);
            if (d != null) d.sick++;
            string cook = pendCook[at];
            Messages.Message(diner.LabelShort + " got food poisoning from the " + def.label + " at " + Label + (cook.NullOrEmpty() ? "" : ", cooked by " + cook) + CauseWords(pendCause[at]) + ". The bar's name suffers.", new LookTargets(diner), MessageTypeDefOf.NegativeEvent, false);
        }

        // The cause the comp keeps is not public: read it by reflection, once found.
        static System.Reflection.FieldInfo causeField;
        static bool causeLooked;
        static int CauseOf(CompFoodPoisonable fp)
        {
            if (!causeLooked)
            {
                causeLooked = true;
                foreach (System.Reflection.FieldInfo f in typeof(CompFoodPoisonable).GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
                    if (f.FieldType == typeof(FoodPoisonCause)) { causeField = f; break; }
            }
            if (causeField == null || fp == null) return 0;
            try { return (int)(FoodPoisonCause)causeField.GetValue(fp); }
            catch (Exception) { return 0; }
        }

        static string CauseWords(int cause)
        {
            FoodPoisonCause c = (FoodPoisonCause)cause;
            if (c == FoodPoisonCause.FilthyKitchen) return " in a dirty kitchen";
            if (c == FoodPoisonCause.IncompetentCook) return " (a careless cook)";
            if (c == FoodPoisonCause.Rotten) return " (it had gone off)";
            return "";
        }

        // ---- the kitchen: the dirtiest indoor room on the map with a bench that makes dishes (cached for an hour)
        static Dictionary<ThingDef, bool> makesDishes = new Dictionary<ThingDef, bool>();
        float kitchenClean;
        bool kitchenFound;
        int kitchenAt = -999999;

        static bool MakesDishes(ThingDef bench)
        {
            bool yes;
            if (makesDishes.TryGetValue(bench, out yes)) return yes;
            yes = false;
            List<RecipeDef> rs = bench.AllRecipes;
            for (int i = 0; rs != null && i < rs.Count && !yes; i++)
            {
                if (rs[i] == null || rs[i].products == null) continue;
                for (int k = 0; k < rs[i].products.Count; k++)
                    if (rs[i].products[k] != null && Dishes.IsDish(rs[i].products[k].thingDef)) { yes = true; break; }
            }
            makesDishes[bench] = yes;
            return yes;
        }

        public bool KitchenCleanliness(out float clean, bool fresh)
        {
            int now = Find.TickManager.TicksGame;
            if (fresh || now - kitchenAt > 2500 || now < kitchenAt)
            {
                kitchenAt = now;
                kitchenFound = false;
                kitchenClean = 0f;
                if (Spawned)
                {
                    List<Building> all = Map.listerBuildings.allBuildingsColonist;
                    for (int i = 0; i < all.Count; i++)
                    {
                        Building_WorkTable b = all[i] as Building_WorkTable;
                        if (b == null || !b.Spawned || !MakesDishes(b.def)) continue;
                        Room room = b.GetRoom();
                        if (room == null || room.PsychologicallyOutdoors) continue;
                        float c = room.GetStat(RoomStatDefOf.Cleanliness);
                        if (!kitchenFound || c < kitchenClean) { kitchenClean = c; kitchenFound = true; }
                    }
                }
            }
            clean = kitchenClean;
            return kitchenFound;
        }

        public static string CleanWord(float c)
        {
            return c < -1.1f ? "filthy" : c < -0.4f ? "dirty" : c < -0.05f ? "not quite clean" : c >= 0.6f ? "spotless" : "clean";
        }

        // ---- the inspector (from Inspection): a fine for the kitchen and for each poisoning since the last visit
        int HygieneFine()
        {
            int fine = 0;
            var parts = new List<string>();
            float c;
            if (KitchenCleanliness(out c, true))
            {
                if (c < -1.1f) { fine += 80; parts.Add("a filthy kitchen"); }
                else if (c < -0.4f) { fine += 40; parts.Add("a dirty kitchen"); }
            }
            if (sickSinceInspect > 0)
            {
                fine += Mathf.Min(200, sickSinceInspect * 50);
                parts.Add(sickSinceInspect + (sickSinceInspect == 1 ? " diner" : " diners") + " taken ill with food poisoning since the last visit");
            }
            sickSinceInspect = 0;
            hygieneWords = parts.Count == 0 ? null : string.Join(" and ", parts.ToArray());
            return fine;
        }

        public const string HygieneWarn = " The kitchen's cleanliness and any diners taken ill since the last visit count too.";

        string InspectFindings(int filth, int spoiling)
        {
            string s = "";
            if (filth > 3 || spoiling > 0) s = filth + " pieces of filth on the floor" + (spoiling > 0 ? " and " + spoiling + " stacks of food going off" : "") + " within its ring";
            if (!hygieneWords.NullOrEmpty()) s += (s.Length > 0 ? "; and " : "") + hygieneWords;
            return s.Length > 0 ? s : "small things";
        }

        // ---- wages
        // The staff who are paid a wage. Add new roles here.
        public List<Pawn> WageStaff()
        {
            var list = new List<Pawn>();
            Pawn[] roles = { host, apprentice, musician, waiter };      // the waiter (BarTables.cs) is staff too
            for (int i = 0; i < roles.Length; i++) if (roles[i] != null && !list.Contains(roles[i])) list.Add(roles[i]);
            if (band != null) for (int i = 0; i < band.Count; i++) if (band[i] != null && !list.Contains(band[i])) list.Add(band[i]);      // THE MUSIC STAGE's band (BarStage.cs, round 1293)
            return list;
        }

        bool OnDuty(Pawn p)
        {
            return p != null && !p.Dead && p.Spawned && p.Map == Map && !p.Downed && p.Awake() && p.Faction == Faction.OfPlayer;
        }

        // From BarTick (every 250 ticks).
        void MoneyTick(int now)
        {
            if (!Spawned) return;
            for (int i = pendIds.Count - 1; i >= 0; i--) if (now - pendTick[i] > 2 * Day || now < pendTick[i]) PendRemove(i);
            int bd = BizDay;
            if (workedIds.Count > 0 && workedDay != bd)
            {
                PayWages();         // a day that was never closed up
                workedIds.Clear(); workedPaid.Clear();
            }
            if (open && Hours && !DayOffToday)
            {
                workedDay = bd;
                BarMoneyDay d = MoneyDay(bd, true);
                int band = MoneyBand;
                List<Pawn> staff = WageStaff();
                for (int i = 0; i < staff.Count; i++)
                {
                    if (!OnDuty(staff[i])) continue;
                    if (!workedIds.Contains(staff[i].thingIDNumber)) { workedIds.Add(staff[i].thingIDNumber); workedPaid.Add(0); }
                    if (d != null) d.bandStaff[band] += 250;
                }
            }
            else if (workedPaid.Contains(0) && !AnySeated) PayWages();
        }

        // Loose silver by the till and by the strongbox.
        List<Thing> TillStacks()
        {
            var found = new List<Thing>();
            var cells = new List<IntVec3>();
            foreach (IntVec3 c in GenRadial.RadialCellsAround(InteractionCell, 4f, true)) cells.Add(c);
            ThingDef box = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Strongbox");
            if (box != null)
            {
                List<Thing> boxes = Map.listerThings.ThingsOfDef(box);
                for (int i = 0; i < boxes.Count; i++)
                    if (boxes[i] != null && boxes[i].Spawned && boxes[i].Position.InHorDistOf(Position, BarProgress.DecorRadius))
                        foreach (IntVec3 c in GenRadial.RadialCellsAround(boxes[i].Position, 1.5f, true)) cells.Add(c);
            }
            for (int k = 0; k < cells.Count; k++)
            {
                IntVec3 c = cells[k];
                if (!c.InBounds(Map)) continue;
                List<Thing> here = c.GetThingList(Map);
                for (int i = 0; i < here.Count; i++)
                    if (here[i] != null && here[i].def == ThingDefOf.Silver && !here[i].IsForbidden(Faction.OfPlayer) && !found.Contains(here[i])) found.Add(here[i]);
            }
            return found;
        }

        void PayWages()
        {
            if (!Spawned) return;
            var owed = new List<Pawn>();
            List<Pawn> colonists = Map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < workedIds.Count; i++)
            {
                if (workedPaid[i] != 0) continue;
                workedPaid[i] = 1;
                for (int c = 0; c < colonists.Count; c++) if (colonists[c].thingIDNumber == workedIds[i]) { owed.Add(colonists[c]); break; }
            }
            if (wage <= 0 || owed.Count == 0) return;
            List<Thing> stacks = TillStacks();
            int have = boxSilver;
            for (int i = 0; i < stacks.Count; i++) have += stacks[i].stackCount;
            int can = Mathf.Min(owed.Count, have / wage);
            int want = can * wage, took = 0;
            for (int i = 0; i < stacks.Count && took < want; i++)
            {
                Thing s = stacks[i];
                int n = Mathf.Min(s.stackCount, want - took);
                if (n >= s.stackCount) s.Destroy(DestroyMode.Vanish);
                else { Thing part = s.SplitOff(n); if (!part.Destroyed) part.Destroy(DestroyMode.Vanish); }
                took += n;
            }
            int fromBox = Mathf.Min(boxSilver, want - took);
            boxSilver -= fromBox;
            took += fromBox;
            can = took / wage;
            if (took > can * wage) boxSilver += took - can * wage;
            ThoughtDef glad = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_BarWagePaid");
            ThoughtDef sore = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_BarWageUnpaid");
            var paidNames = new List<string>();
            var unpaidNames = new List<string>();
            for (int i = 0; i < owed.Count; i++)
            {
                Pawn p = owed[i];
                bool paid = i < can;
                if (paid)
                {
                    Building_Bed bed = p.ownership == null ? null : p.ownership.OwnedBed;
                    IntVec3 at = bed != null && bed.Spawned && bed.Map == Map ? bed.Position : p.Position;
                    Thing s = ThingMaker.MakeThing(ThingDefOf.Silver);
                    s.stackCount = wage;
                    GenPlace.TryPlaceThing(s, at, Map, ThingPlaceMode.Near);
                    paidNames.Add(p.LabelShort);
                }
                else unpaidNames.Add(p.LabelShort);
                ThoughtDef th = paid ? glad : sore;
                if (th != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
            }
            int total = can * wage;
            BarMoneyDay d = MoneyDay(workedDay, false);
            if (d != null && total > 0)
            {
                d.wages += total;
                int staffTicks = 0;
                for (int b = 0; b < BarHours.Count; b++) staffTicks += d.bandStaff[b];
                if (staffTicks <= 0) d.bandWage[MoneyBand] += total;
                else
                {
                    int given = 0, most = 0;
                    for (int b = 0; b < BarHours.Count; b++)
                    {
                        int share = Mathf.FloorToInt(total * (float)d.bandStaff[b] / staffTicks);
                        d.bandWage[b] += share;
                        given += share;
                        if (d.bandStaff[b] > d.bandStaff[most]) most = b;
                    }
                    d.bandWage[most] += total - given;
                }
            }
            if (paidNames.Count > 0)
                Messages.Message("Wages at " + Label + ": " + wage + " silver each to " + string.Join(", ", paidNames.ToArray()) + ".", new LookTargets(this), MessageTypeDefOf.SilentInput, false);
            if (unpaidNames.Count > 0)
                Messages.Message("Not enough silver at " + Label + " for wages. Unpaid: " + string.Join(", ", unpaidNames.ToArray()) + ".", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
        }

        // ---- what a thing cost to make, a unit
        static Dictionary<string, float> costCache = new Dictionary<string, float>();
        static Dictionary<ThingDef, RecipeDef> recipeOf = new Dictionary<ThingDef, RecipeDef>();

        public static float UnitCost(Thing t)
        {
            if (t == null || t.def == null) return 0f;
            ThingDef def = t.def;
            List<ThingDef> used = null;
            string key = def.defName;
            CompIngredients ci = t.TryGetComp<CompIngredients>();
            if (ci != null && ci.ingredients != null && ci.ingredients.Count > 0)
            {
                used = ci.ingredients;
                var names = new List<string>();
                for (int i = 0; i < used.Count; i++) if (used[i] != null) names.Add(used[i].defName);
                names.Sort();
                key += "|" + string.Join(",", names.ToArray());
            }
            float c;
            if (costCache.TryGetValue(key, out c)) return c;
            c = FromRecipe(def, used);
            if (c <= 0f && used != null) c = DefCost(def);
            if (c <= 0f) c = def.BaseMarketValue * 0.4f;
            c = Mathf.Clamp(c, 0f, Mathf.Max(1f, def.BaseMarketValue) * 5f);
            if (costCache.Count > 4000) costCache.Clear();
            costCache[key] = c;
            return c;
        }

        public static float DefCost(ThingDef def)
        {
            if (def == null) return 0f;
            float c;
            if (costCache.TryGetValue(def.defName, out c)) return c;
            c = FromRecipe(def, null);
            if (c <= 0f) c = def.BaseMarketValue * 0.4f;
            c = Mathf.Clamp(c, 0f, Mathf.Max(1f, def.BaseMarketValue) * 5f);
            costCache[def.defName] = c;
            return c;
        }

        static RecipeDef RecipeFor(ThingDef def)
        {
            RecipeDef r;
            if (recipeOf.TryGetValue(def, out r)) return r;
            r = null;
            List<RecipeDef> all = DefDatabase<RecipeDef>.AllDefsListForReading;
            for (int i = 0; i < all.Count && r == null; i++)
            {
                RecipeDef x = all[i];
                if (x == null || x.products == null || x.ingredients == null || x.ingredients.Count == 0) continue;
                for (int k = 0; k < x.products.Count; k++) if (x.products[k] != null && x.products[k].thingDef == def && x.products[k].count > 0) { r = x; break; }
            }
            recipeOf[def] = r;
            return r;
        }

        static float PerUnit(RecipeDef r, ThingDef d)
        {
            if (d == null) return -1f;
            float v = r.IngredientValueGetter.ValuePerUnitOf(d);
            return v > 0.0001f ? d.BaseMarketValue / v : -1f;
        }

        static float FromRecipe(ThingDef def, List<ThingDef> used)
        {
            RecipeDef r = RecipeFor(def);
            if (r == null) return -1f;
            int made = 1;
            for (int k = 0; k < r.products.Count; k++) if (r.products[k] != null && r.products[k].thingDef == def) { made = Math.Max(1, r.products[k].count); break; }
            float total = 0f;
            for (int g = 0; g < r.ingredients.Count; g++)
            {
                IngredientCount ic = r.ingredients[g];
                if (ic == null) continue;
                float need = ic.GetBaseCount();
                if (need <= 0f) continue;
                float sum = 0f;
                int n = 0;
                if (used != null && ic.filter != null)
                    for (int i = 0; i < used.Count; i++)
                    {
                        if (used[i] == null || !ic.filter.Allows(used[i])) continue;
                        float per = PerUnit(r, used[i]);
                        if (per >= 0f) { sum += per; n++; }
                    }
                if (n == 0)
                {
                    float best = -1f;
                    if (ic.IsFixedIngredient) best = PerUnit(r, ic.FixedIngredient);
                    else if (ic.filter != null)
                    {
                        int seen = 0;
                        foreach (ThingDef a in ic.filter.AllowedThingDefs)
                        {
                            if (++seen > 400) break;
                            if (r.fixedIngredientFilter != null && !r.fixedIngredientFilter.Allows(a)) continue;
                            float per = PerUnit(r, a);
                            if (per > 0f && (best < 0f || per < best)) best = per;
                        }
                    }
                    if (best > 0f) { sum = best; n = 1; }
                }
                if (n > 0) total += need * sum / n;
            }
            return total / made;
        }
    }

    public partial class Dialog_BarLedger
    {
        static readonly float[] moneyWidths = { 0.28f, 0.18f, 0.18f, 0.18f, 0.18f };
        static readonly string[] moneyHeads = { "Day", "Taken", "Ingredients", "Wages", "Profit" };

        static string DayName(int ago)
        {
            return ago <= 0 ? "Today" : ago == 1 ? "Yesterday" : ago + " days ago";
        }

        static void MoneyRow(Rect row, string[] cells, int stripe, bool heading, Color last)
        {
            BarStyle.Stripe(row, stripe);
            Color was = GUI.color;
            TextAnchor anchorWas = Text.Anchor;
            bool wrapWas = Text.WordWrap;
            Text.WordWrap = false;
            float x = row.x + 4f;
            for (int c = 0; c < cells.Length && c < moneyWidths.Length; c++)
            {
                float wide = (row.width - 8f) * moneyWidths[c];
                Rect cell = new Rect(x, row.y, wide - 4f, row.height);
                Text.Anchor = c == 0 ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight;
                GUI.color = heading ? BarStyle.Gold : c == cells.Length - 1 ? last : BarStyle.Cream;
                Widgets.Label(cell, cells[c].Truncate(cell.width));
                x += wide;
            }
            Text.WordWrap = wrapWas;
            Text.Anchor = anchorWas;
            GUI.color = was;
        }

        static Color ProfitColour(int p) { return p > 0 ? BarStyle.Good : p < 0 ? BarStyle.Bad : BarStyle.Muted; }

        void MoneySection(Listing_Standard l)
        {
            BarStyle.Head(l, "Money in and out");
            Color was = GUI.color;
            int today = bar.BizDay;
            BarMoneyDay t = bar.MoneyDay(today, false);

            // today in four figures
            Rect top = l.GetRect(54f);
            float gap = 8f, w = (top.width - gap * 3f) / 4f;
            int take = t == null ? 0 : t.take, cost = t == null ? 0 : t.Cost, wages = t == null ? 0 : t.wages, profit = t == null ? 0 : t.Profit;
            BarStyle.Chip(new Rect(top.x, top.y, w, top.height), take.ToString(), "taken today", BarStyle.Gold);
            BarStyle.Chip(new Rect(top.x + (w + gap), top.y, w, top.height), cost.ToString(), "ingredients", BarStyle.Cream);
            BarStyle.Chip(new Rect(top.x + 2f * (w + gap), top.y, w, top.height), wages.ToString(), "wages", BarStyle.Cream);
            BarStyle.Chip(new Rect(top.x + 3f * (w + gap), top.y, w, top.height), profit.ToString(), "profit", ProfitColour(profit));
            l.Gap(4f);

            // the last seven days
            var days = new List<BarMoneyDay>();
            for (int i = bar.moneyDays.Count - 1; i >= 0 && days.Count < 7; i--) if (bar.moneyDays[i].day <= today && bar.moneyDays[i].day > today - 7) days.Add(bar.moneyDays[i]);
            if (days.Count == 0) { GUI.color = BarStyle.Muted; l.Label("  Nothing counted yet. A business day runs from 4h to 4h."); GUI.color = was; }
            else
            {
                MoneyRow(l.GetRect(22f), moneyHeads, 0, true, BarStyle.Gold);
                int sumT = 0, sumC = 0, sumW = 0;
                for (int i = 0; i < days.Count; i++)
                {
                    BarMoneyDay d = days[i];
                    sumT += d.take; sumC += d.Cost; sumW += d.wages;
                    MoneyRow(l.GetRect(22f), new string[] { DayName(today - d.day), d.take.ToString(), d.Cost.ToString(), d.wages.ToString(), d.Profit.ToString() }, i + 1, false, ProfitColour(d.Profit));
                }
                int sumP = sumT - sumC - sumW;
                MoneyRow(l.GetRect(22f), new string[] { "These " + days.Count + (days.Count == 1 ? " day" : " days"), sumT.ToString(), sumC.ToString(), sumW.ToString(), sumP.ToString() }, 0, false, ProfitColour(sumP));

                // by hour band, over the same days
                l.Gap(4f);
                GUI.color = BarStyle.Muted;
                Text.Font = GameFont.Tiny;
                l.Label("By time of day, these days. Wages are split by the hours the staff worked.");
                Text.Font = GameFont.Small;
                GUI.color = was;
                for (int b = 0; b < BarHours.Count; b++)
                {
                    int bt = 0, bw = 0;
                    float bc = 0f;
                    for (int i = 0; i < days.Count; i++) { bt += days[i].bandTake[b]; bc += days[i].bandCost[b]; bw += days[i].bandWage[b]; }
                    if (bt == 0 && bc < 0.5f && bw == 0) continue;
                    int bp = bt - Mathf.RoundToInt(bc) - bw;
                    Rect row = l.GetRect(22f);
                    BarStyle.Stripe(row, b);
                    BarStyle.Line(new Rect(row.x + 4f, row.y + 6f, 10f, 10f), BarHours.Colours[b]);
                    MoneyRow(new Rect(row.x + 16f, row.y, row.width - 16f, row.height), new string[] { BarHours.Names[b].CapitalizeFirst(), bt.ToString(), Mathf.RoundToInt(bc).ToString(), bw.ToString(), bp.ToString() }, 0, false, ProfitColour(bp));
                }
            }

            // best and worst dishes, by profit a plate
            var dishes = new List<BarMoneyDish>();
            for (int i = 0; i < bar.moneyDishes.Count; i++) if (bar.moneyDishes[i].def != null && bar.moneyDishes[i].plates > 0) dishes.Add(bar.moneyDishes[i]);
            if (dishes.Count > 0)
            {
                dishes.Sort(delegate(BarMoneyDish a, BarMoneyDish b) { return b.PerPlate.CompareTo(a.PerPlate); });
                l.Gap(4f);
                int shown = Mathf.Min(3, dishes.Count);
                GUI.color = BarStyle.Gold;
                l.Label("  Best a plate:");
                for (int i = 0; i < shown; i++) DishLine(l, dishes[i]);
                int worst = Mathf.Min(3, dishes.Count - shown);
                if (worst > 0)
                {
                    GUI.color = BarStyle.Gold;
                    l.Label("  Worst a plate:");
                    for (int i = dishes.Count - 1; i >= dishes.Count - worst; i--) DishLine(l, dishes[i]);
                }
                GUI.color = was;
            }

            // the kitchen
            l.Gap(4f);
            float clean;
            string kitchen = bar.KitchenCleanliness(out clean, false) ? "Kitchen: " + Building_SushiBar.CleanWord(clean) + " (" + clean.ToString("0.00") + ")." : "Kitchen: no indoor kitchen found.";
            BarMoneyDay sickDay = t;
            string ill = " Food poisoning: " + (sickDay == null ? 0 : sickDay.sick) + " today, " + bar.sickSinceInspect + " since the last inspection, " + bar.sickTotal + " in all.";
            GUI.color = clean < -0.4f || bar.sickSinceInspect > 0 ? BarStyle.Warn : BarStyle.Cream;
            l.Label("  " + kitchen + ill);
            GUI.color = was;

            // the wage
            Rect wr = l.GetRect(28f);
            List<Pawn> staff = bar.WageStaff();
            var names = new List<string>();
            for (int i = 0; i < staff.Count; i++) names.Add(staff[i].LabelShort);
            GUI.color = BarStyle.Cream;
            TextAnchor anchorWas = Text.Anchor;
            Text.Anchor = TextAnchor.MiddleLeft;
            Rect wl = new Rect(wr.x + 6f, wr.y, wr.width - 200f, wr.height);
            Widgets.Label(wl, bar.wage > 0 ? "Daily wage: " + bar.wage + " silver each" : "Daily wage: none");
            Text.Anchor = anchorWas;
            GUI.color = was;
            TooltipHandler.TipRegion(wl, "Paid at closing from the takings (loose silver by the bar, then the strongbox) to each of the staff who worked that day" + (names.Count > 0 ? ": " + string.Join(", ", names.ToArray()) : "") + ". Paid staff are glad of it. If there is not enough silver, the rest go unpaid and are upset.");
            float bx = wr.xMax - 190f;
            if (Widgets.ButtonText(new Rect(bx, wr.y + 2f, 44f, 24f), "-5")) bar.wage = Mathf.Clamp(bar.wage - 5, 0, Building_SushiBar.WageMax);
            if (Widgets.ButtonText(new Rect(bx + 48f, wr.y + 2f, 44f, 24f), "+5")) bar.wage = Mathf.Clamp(bar.wage + 5, 0, Building_SushiBar.WageMax);
            if (Widgets.ButtonText(new Rect(bx + 96f, wr.y + 2f, 90f, 24f), "No wages")) bar.wage = 0;
            l.Gap(6f);
        }

        void DishLine(Listing_Standard l, BarMoneyDish m)
        {
            Color was = GUI.color;
            float per = m.PerPlate;
            GUI.color = per >= 0f ? BarStyle.Cream : BarStyle.Bad;
            l.Label("    " + m.def.LabelCap + ": " + per.ToString("0.0") + " a plate over " + m.plates + (m.plates == 1 ? " plate" : " plates") + " (bill " + (m.take / (float)m.plates).ToString("0.0") + ", cost " + (m.cost / m.plates).ToString("0.0") + ")");
            GUI.color = was;
        }
    }
}
