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
//
// THE BOARD ALERT (alert, alertSeen; TickRare). A tick box on the board. While it is on, the board looks at its own
// "to dive for" list every few seconds, and when a fish comes onto it that was not there at the last look (a new
// fish of the day with none in store, a magnate's wish) a letter names the fish and says where it swims: the biomes
// that list it as a catch (FishTiers.Where), this map's own first. A fish that stays on the list is not told twice.
// The def has tickerType Rare for this.
//
// THE COOKS' SCORE. Where two cooks on the map have each made a named dish, the board says who is ahead and by
// how many (BarWorld.CooksLine, with the rival cooks in BarProgress.cs).
//
// THE PREP LIST (PrepList, prepBills, ClearPrep). A button on the board. One press turns the "to cook" list into
// bills: a plate of a requested dish no plate in the bar's stock answers, a plate of a dish of the house with none
// in the stock, and the plates a booked or running banquet still lacks, style by style. Each goes on the nearest
// counter or stove to its bar that can make it (the bar's own RecipeMaking and RecipeFor, as "Cook to order" uses),
// as a do-X-times bill of its own at the top of the stack. The board remembers the bills it wrote. On its rare tick
// it takes away those that are finished, and when nothing is left on the "to cook" list it takes away the rest, so
// the kitchen is not left cooking for a need that has been met. Pressing again while its bills stand adds nothing.
// C# 5.
//
// THE COOK-OFF (a button on the board; BarWorld.CallCookOff, CookOffLine in BarProgress.cs). Once a quadrum the
// board can call a cook-off between the two rival cooks; the full reading carries the running score.
//
// DIVE SLIP (DiveSlip, SendDiver; a button on the board). While the "to dive for" list is not empty the board has a
// "Dive slip" button: choose a colonist, and they are ordered to the nearest sea water they can reach (within
// fifty-six cells), with the wanted fish named over their head and in the message. They are not sent under:
// which floor to dive to, and whether they can breathe there, is still asked by the Dive button (Diving.cs).
//
// DIVE ORDER FROM THE LIST (ShortSwimming, MarkShort; a button on the board). Beside the dive slip, "Send for
// what is short": every swimming fish on this map (FishSwim.cs) that is of a kind on the "to dive for" list,
// can be seen and is not yet marked, is marked for hunting, so the hunters take it as they
// would any fish marked by hand. The button is greyed while none of the wanted kinds is swimming here, and
// its text says how many would be marked.
//
// PREP AT DAWN (dawnPrep, dawnDay; in TickRare; LoosePlates, in PrepList). A tick box beside Prep list: the board
// presses it by itself each morning at five, quietly when there is nothing to do. And the prep list, pressed
// by hand or at dawn, now counts plates that are cooked but not yet carried into a bar's stock ring (on the
// map, not forbidden), so a requested dish, a dish of the house or a banquet course is not ordered twice.
//
// COOK ALERT (cookAlert, cookSeen; CookAlert from TickRare). A second tick box on the board. While it is on, a
// letter is sent when a new line comes onto the "to cook" list: a request no plate answers, a dish of the
// house with none in stock, a banquet course that is short. The letter gives the line as the board shows it
// (the bar and the dish or style). A line that stays is not told twice, and only the first ticked board writes.
//
// WATERS ON THE BOARD (in Lines). The full reading says, under the dive list and under the fish at their best
// this season, where each of them swims: the same line the alert's letter uses (FishTiers.Where), this map's
// waters first. Up to four wanted fish and the first five of the season's best, so a dive can be planned
// from the board alone.
//
// SLIP TO A BOAT (SlipToBoat, NearestShip, Aboard from TickRare; in SendDiver). When none of the fish on the dive slip
// swims in this map's waters, a dive here is no use: the slip names the nearest of the colony's ships on this map
// instead (one with a deck), and the diver is sent to walk to its side. When they get there (within a few seconds'
// look), they step aboard onto its deck, and a message says so with where the first fish on the slip does swim (the
// nearest water, as the board reads it), so the ship can be sailed there. With no ship, the slip says so, and names
// the water all the same. An order not reached within two hours is dropped. Not saved.
//
// SLIP REMEMBERED (TickOff: Slip, SlipMet, Surfaced; from SendDiver, Landed and Diving.Cross). The colonist given the
// dive slip is remembered as holding it for the rest of that day (not saved). When they land one of the fish the dive
// list asked for, or come up from the sea floor carrying one (in hand or in their pack), they are pleased to have
// brought up what was asked for (OS_SlipBroughtUp, +4 for a day), a note says so over them, and a message names them
// and the fish. Once a slip: then it is spent. The fish is still ticked off the board as before.
//
// PREP BEFORE A BANQUET (BanquetBooked, from the bar's AcceptBanquet; PrepList with a bar). With prep at dawn on, the
// board does not wait for five o'clock when a banquet is booked: the moment it is accepted, the board writes that
// banquet's courses on the bills (the plates per course, less what is in the bar's stock or cooked and lying loose),
// so the kitchen has the whole notice to cook them. It does this even when other prep bills stand, since none of
// them can be for a banquet just booked, and it writes nothing else. One board on the map does it, the first with
// prep at dawn ticked.
//
// CARRY IT UP (CarryUp, Carrier; in PrepList). Plates the prep list finds cooked but outside every bar's ring, and
// that a bar needs (its dish of the house, its request, a style its banquet is short of), are not left for whoever
// hauls next. The bar's apprentice, when fit and able to reach them, is ordered to carry them up at once; with no
// apprentice, the host goes, but only while nobody is sitting at the counter. Each plate is set down on a free,
// standable cell inside that bar's ring (not its own front step), nearest the bar first. A note over the carrier
// says what for, and the prep list's message counts the plates sent for. A plate no one can fetch stays "waiting".
//
// MET IN TIME (toldAt, toldLine; in CookAlert; MetInTime). A line the cook alert wrote a letter about is remembered with
// the hour it was told (not saved). When it leaves the "to cook" list within three hours (7500 ticks), a quiet message
// says it was met in time and by whom: the cook named on a plate of that dish now in the bar's stock, when the line
// names one dish, else "the kitchen". The bar the line was for gains a little reputation (+0.5). Later than that, or
// for a line no letter told, nothing is said.
//
// ALERT TO THE COOK (BestCook, DishOf; in CookAlert). When the cook alert writes its letter, the colony's best free
// cook (the highest Cooking of those awake, fit and not drafted, who can cook at all) also gets a note over their head
// naming the first line ("To cook: ..."), and learns of it at once. The letter's look target is the counter or stove
// that can make the dish when the line names one (a request or a dish of the house, by RecipeMaking), and the cook,
// rather than the board; a style the banquet is short of has no one dish, so the letter points at the board as before.
//
// TICK IT OFF (TickOff: Wanted, Landed, Line; registered in DiveFish, landed from FisherEye.Catches_Post). A fish the
// dive list asked for today is remembered for the rest of the day. When a colonist lands one, a note over them says
// so and the board's reading carries it under the dive list as ticked off, "landed by" them; one that came in another
// way (bought from a trader, found, carried home) is ticked off as "came in". Not saved: a load forgets who.
//
// NEAREST WATER (FishTiers.NearestWater, Cooking.cs; in Lines). Beside a fish to dive for that does not swim in this
// map's waters, the board also names the nearest world tile whose waters do hold it (by its biome; a settlement's name
// when one stands there), how many tiles off it is, and about how many days' sail (five tiles a day). It is searched
// outward from the colony's tile, three thousand tiles at most, once a day per fish.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    // TICK IT OFF: the fish the dive list wanted today, and who landed each
    public static class TickOff
    {
        static int day = -1;
        static readonly List<ThingDef> wanted = new List<ThingDef>();
        static readonly Dictionary<ThingDef, string> by = new Dictionary<ThingDef, string>();
        static void Today()
        {
            if (day == GenDate.DaysPassed) return;
            day = GenDate.DaysPassed; wanted.Clear(); by.Clear();
        }
        public static void Wanted(ThingDef fish)
        {
            if (fish == null) return;
            Today();
            if (!wanted.Contains(fish)) wanted.Add(fish);
        }
        // SLIP REMEMBERED: who holds the dive slip today.
        static Pawn slipHolder;
        static int slipDay = -1;
        public static void Slip(Pawn p) { slipHolder = p; slipDay = GenDate.DaysPassed; }

        static bool HoldsSlip(Pawn p) { return p != null && p == slipHolder && slipDay == GenDate.DaysPassed; }

        static void SlipMet(Pawn p, ThingDef fish)
        {
            slipHolder = null;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_SlipBroughtUp");
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
            if (p.Spawned) MoteMaker.ThrowText(p.DrawPos, p.Map, "Brought up what was asked for", new Color(0.8f, 0.95f, 1f), 5f);
            Messages.Message(p.LabelShort + " took the dive slip and brought up " + Find.ActiveLanguageWorker.WithIndefiniteArticle(fish.label) + ", just as the board asked.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // Up from the sea floor: anything wanted in hand or in the pack.
        public static void Surfaced(Pawn p)
        {
            if (!HoldsSlip(p)) return;
            Today();
            Thing held = p.carryTracker == null ? null : p.carryTracker.CarriedThing;
            if (held != null && wanted.Contains(held.def)) { SlipMet(p, held.def); return; }
            if (p.inventory == null) return;
            foreach (Thing t in p.inventory.innerContainer)
                if (t != null && wanted.Contains(t.def)) { SlipMet(p, t.def); return; }
        }

        public static void Landed(Pawn who, List<Thing> got)
        {
            if (who == null || got == null) return;
            Today();
            if (HoldsSlip(who))
                for (int i = 0; i < got.Count; i++)
                    if (got[i] != null && wanted.Contains(got[i].def)) { SlipMet(who, got[i].def); break; }
            for (int i = 0; i < got.Count; i++)
            {
                Thing t = got[i];
                if (t == null || !wanted.Contains(t.def) || by.ContainsKey(t.def)) continue;
                by[t.def] = who.LabelShortCap;
                if (who.Spawned) MoteMaker.ThrowText(who.DrawPos, who.Map, "Ticked off the board: " + t.def.label, new Color(0.75f, 1f, 0.75f), 4f);
            }
        }
        // The board's line: the wanted fish now in, and who brought each; null when none.
        public static string Line(Map map)
        {
            Today();
            List<string> parts = new List<string>();
            for (int i = 0; i < wanted.Count; i++)
            {
                ThingDef f = wanted[i];
                int live;
                if (f == null || Building_CatchBoard.Count(map, f, out live) == 0) continue;
                string who;
                parts.Add(f.LabelCap + (by.TryGetValue(f, out who) ? " (landed by " + who + ")" : " (came in)"));
            }
            return parts.Count == 0 ? null : "TICKED OFF: " + string.Join("; ", parts.ToArray()) + ".";
        }
    }

    // THE ONE THAT GOT AWAY (backlog 71, cloud bar round, 13 Dec). Now and then a skilled fisher (Animals 8 or more, the
    // skill fishing goes by here) had something better on the line before what they landed, and lost it: one landing in
    // twenty-five at 8, a half more in a hundred for every level past it. A mote, a memory (OS_TheOneThatGotAway), and
    // for the rest of the day the catch board carries the near miss. Not saved: a load forgets it, as the board's ticks.
    public static class GotAway
    {
        public const int MinSkill = 8;
        static int day = -1;
        static string line;
        public static void Catch(Pawn who, List<Thing> got)
        {
            if (who == null || got == null || got.Count == 0 || got[0] == null || who.skills == null) return;
            int lvl = who.skills.GetSkill(SkillDefOf.Animals).Level;
            if (lvl < MinSkill || !Rand.Chance(0.04f + 0.005f * (lvl - MinSkill))) return;
            string what = got[0].def.label;
            if (who.Spawned) MoteMaker.ThrowText(who.DrawPos, who.Map, "The one that got away", new Color(0.75f, 0.9f, 1f), 5f);
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_TheOneThatGotAway");
            if (t != null && who.needs != null && who.needs.mood != null) who.needs.mood.thoughts.memories.TryGainMemory(t);
            day = GenDate.DaysPassed;
            line = "NEAR MISS: " + who.LabelShortCap + " had something on the line far bigger than the " + what + " they landed, and lost it at the last. They have told everyone how big.";
        }
        public static string Line() { return day == GenDate.DaysPassed ? line : null; }
    }

    public class Building_CatchBoard : Building
    {
        static Texture2D readIcon;
        public bool alert;                                      // send a letter when a new fish is wanted
        public bool dawnPrep;                                   // PREP AT DAWN: press Prep list by itself each morning at five
        public bool prepSeason;                                 // SEASON BOX ON THE PREP LIST: its bills ticked "fish in season only"
        int seasonTicked; List<string> seasonWait = new List<string>();     // this press: bills ticked, and plates waiting on a fish (not saved)
        int dawnDay = -1;
        public bool cookAlert;                                  // COOK ALERT: a letter when a new line is on the "to cook" list
        int lowDay = -1;                                        // RUNNING LOW: the day the sides were last looked over
        List<string> cookSeen = new List<string>();             // that list's lines (less their numbers) at the last look
        Dictionary<string, int> toldAt = new Dictionary<string, int>();         // MET IN TIME: lines the letter told, and when (not saved)
        Dictionary<string, string> toldLine = new Dictionary<string, string>();  // ...and each as told
        List<string> alertSeen = new List<string>();            // the defNames on the dive list at the last look
        List<Bill> prepBills = new List<Bill>();                // the bills the prep list wrote and has not yet taken away
        static Texture2D prepIcon;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref alert, "osBoardAlert", false);
            Scribe_Values.Look(ref cookAlert, "osBoardCookAlert", false);
            Scribe_Values.Look(ref lowDay, "osBoardLowDay", -1);
            Scribe_Values.Look(ref dawnPrep, "osBoardDawnPrep", false);
            Scribe_Values.Look(ref prepSeason, "osBoardPrepSeason", false);
            Scribe_Values.Look(ref dawnDay, "osBoardDawnDay", -1);
            Scribe_Collections.Look(ref cookSeen, "osBoardCookSeen", LookMode.Value);
            Scribe_Collections.Look(ref alertSeen, "osBoardAlertSeen", LookMode.Value);
            Scribe_Collections.Look(ref prepBills, "osBoardPrepBills", LookMode.Reference);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (alertSeen == null) alertSeen = new List<string>();
                if (prepBills == null) prepBills = new List<Bill>();
                prepBills.RemoveAll(delegate(Bill b) { return b == null; });
            }
        }

        // The fish the dive list names, as defs: the same rules as Wanted below.
        public static List<ThingDef> DiveFish(Map map)
        {
            var fish = new List<ThingDef>();
            if (map == null) return fish;
            int live;
            ThingDef today = BarProgress.FishOfDay;
            if (today != null && Count(map, today, out live) == 0) fish.Add(today);
            for (int i = 0; i < fish.Count; i++) TickOff.Wanted(fish[i]);      // TICK IT OFF
            foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (bar == null || !bar.Spawned || bar.banquetStage < 2 || bar.banquetFish == null) continue;
                if (Count(map, bar.banquetFish, out live) == 0 && !fish.Contains(bar.banquetFish)) { fish.Add(bar.banquetFish); TickOff.Wanted(bar.banquetFish); }
            }
            return fish;
        }

        // One bill of its own for n plates of this recipe, at the top of the table's stack.
        bool PrepBill(Building_WorkTable table, RecipeDef recipe, int n)
        {
            if (table == null || recipe == null || n <= 0 || table.billStack == null) return false;
            Bill_Production bill = recipe.MakeNewBill() as Bill_Production;
            if (bill == null) return false;
            bill.repeatMode = BillRepeatModeDefOf.RepeatCount;
            bill.repeatCount = n;
            table.billStack.AddBill(bill);
            int at = table.billStack.IndexOf(bill);
            if (at > 0) table.billStack.Reorder(bill, -at);
            prepBills.Add(bill);
            try { SeasonBox(bill); }       // SEASON BOX ON THE PREP LIST
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the prep list's season box: " + e, 81241024); }
            return true;
        }

        // SEASON BOX ON THE PREP LIST (cloud bar round, 13 Dec; prepSeason, saved). A tick box beside Prep list. With it on,
        // every dish bill the prep list writes on a map with seasons is ticked "fish in season only" (SeasonBills) as it is
        // written, and the press's message says so, and names the plates that will wait for a fish to come into season:
        // those for which no fish lying on the map is allowed (in season and fit for the recipe).
        void SeasonBox(Bill bill)
        {
            if (!prepSeason || bill == null || bill.recipe == null || bill.recipe.defName == null || !bill.recipe.defName.StartsWith("OS_")) return;
            if (BarProgress.SeasonIndex(Map) < 0) return;
            SeasonBills.Set(bill, true);
            seasonTicked++;
            bool fish = false, any = false;
            foreach (Thing t in Map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver))
            {
                if (t == null || !t.Spawned || FishTiers.BestSeason(t.def) < 0) continue;
                if (!bill.recipe.IsIngredient(t.def)) continue;
                any = true;
                if (bill.IsFixedOrAllowedIngredient(t)) { fish = true; break; }
            }
            if (any && !fish)
            {
                ThingDef made = bill.recipe.ProducedThingDef;
                string n = made != null ? made.label : bill.recipe.label;
                if (!seasonWait.Contains(n)) seasonWait.Add(n);
            }
        }

        // PREP AT DAWN: plates of our dishes lying on the map that are in no bar's stock ring yet (cooked, not
        // carried up). Counted by style in byStyle, and listed so a single dish can be looked for.
        List<Thing> LoosePlates(int[] byStyle)
        {
            var loose = new List<Thing>();
            var inStock = new HashSet<Thing>();
            foreach (Building_SushiBar bar in Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (bar == null || !bar.Spawned) continue;
                List<Thing> stock = bar.Stock();
                for (int i = 0; i < stock.Count; i++) inStock.Add(stock[i]);
            }
            List<Thing> food = Map.listerThings.ThingsInGroup(ThingRequestGroup.FoodSourceNotPlantOrTree);
            for (int i = 0; i < food.Count; i++)
            {
                Thing t = food[i];
                if (t == null || !t.Spawned || t.def.defName == null || !t.def.defName.StartsWith("OS_Dish_")) continue;
                if (inStock.Contains(t) || t.IsForbidden(Faction.OfPlayer) || t.Position.Fogged(Map)) continue;
                loose.Add(t);
                byStyle[Mathf.Clamp(Diners.StyleOf(t.def), 0, 5)] += t.stackCount;
            }
            return loose;
        }

        void PrepList() { PrepList(false, null); }

        void PrepList(bool dawn) { PrepList(dawn, null); }

        // PREP BEFORE A BANQUET: a bar has just booked one.
        public static void BanquetBooked(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned) return;
            try
            {
                foreach (Building_CatchBoard board in bar.Map.listerBuildings.AllBuildingsColonistOfClass<Building_CatchBoard>())
                {
                    if (board == null || !board.Spawned || !board.dawnPrep || board.Faction != Faction.OfPlayer) continue;
                    board.PrepList(true, bar);
                    return;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] prep before a banquet: " + e, 81223909); }
        }

        void PrepList(bool dawn, Building_SushiBar only)
        {
            if (prepBills == null) prepBills = new List<Bill>();
            TidyPrep();
            if (prepBills.Count > 0 && only == null)
            {
                if (dawn) return;
                Messages.Message("The prep list is already on the bills (" + prepBills.Count + " still to cook). It is taken off when the need is met.", new LookTargets(this), MessageTypeDefOf.RejectInput, false);
                return;
            }
            int plates = 0, cannot = 0, waiting = 0, sentUp = 0;
            seasonTicked = 0; if (seasonWait == null) seasonWait = new List<string>(); seasonWait.Clear();
            try
            {
                // PREP AT DAWN: what is cooked and not yet carried up is not ordered again
                int[] looseStyle = new int[6];
                List<Thing> loose = LoosePlates(looseStyle);
                var carryBar = new List<Building_SushiBar>();
                var carryPlate = new List<Thing>();
                foreach (Building_SushiBar bar in Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                {
                    if (bar == null || !bar.Spawned) continue;
                    if (only != null && bar != only) continue;
                    List<Thing> stock = bar.Stock();
                    int[] byStyle = new int[6];
                    bool houseHere = false, askedHere = false;
                    for (int i = 0; i < stock.Count; i++)
                    {
                        if (bar.house != null && stock[i].def == bar.house) houseHere = true;
                        if (bar.Wanted(stock[i])) askedHere = true;
                    }
                    for (int i = 0; i < loose.Count; i++)
                    {
                        if (bar.house != null && loose[i].def == bar.house && !houseHere) { houseHere = true; waiting++; Claim(carryBar, carryPlate, bar, loose[i]); }
                        if (bar.Wanted(loose[i]) && !askedHere) { askedHere = true; waiting++; Claim(carryBar, carryPlate, bar, loose[i]); }
                    }
                    for (int i = 0; i < stock.Count; i++)
                    {
                        byStyle[Mathf.Clamp(Diners.StyleOf(stock[i].def), 0, 5)] += stock[i].stackCount;
                        if (bar.house != null && stock[i].def == bar.house) houseHere = true;
                        if (bar.Wanted(stock[i])) askedHere = true;
                    }
                    Building_WorkTable table;
                    RecipeDef recipe;
                    if (only == null && bar.wantDef != null && !askedHere)
                    {
                        recipe = bar.RecipeMaking(bar.wantDef, out table);
                        if (PrepBill(table, recipe, 1)) plates++; else cannot++;
                    }
                    if (only == null && bar.house != null && !houseHere && bar.house != bar.wantDef)
                    {
                        recipe = bar.RecipeMaking(bar.house, out table);
                        if (PrepBill(table, recipe, 1)) plates++; else cannot++;
                    }
                    if (bar.banquetStage >= 2)
                        for (int k = 0; k < bar.banquetStyles.Count; k++)
                        {
                            int style = bar.banquetStyles[k];
                            int need = bar.banquetStage == 3 ? bar.BanquetOwed(style) : bar.banquetPer;
                            int have = style >= 0 && style < 6 ? byStyle[style] : 0;
                            if (have < need && style >= 0 && style < 6 && looseStyle[style] > 0)
                            {
                                int take = Mathf.Min(need - have, looseStyle[style]);
                                looseStyle[style] -= take; have += take; waiting += take;
                                int got = 0;
                                for (int i = 0; i < loose.Count && got < take; i++)
                                    if (Diners.StyleOf(loose[i].def) == style && !carryPlate.Contains(loose[i])) { Claim(carryBar, carryPlate, bar, loose[i]); got += loose[i].stackCount; }
                            }
                            if (have >= need) continue;
                            recipe = bar.RecipeFor(style, out table);
                            if (PrepBill(table, recipe, need - have)) plates += need - have; else cannot++;
                        }
                }
                try { sentUp = CarryUp(carryBar, carryPlate); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] carry it up: " + e, 81223908); }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the prep list: " + e, 81223462); }
            string carried = sentUp > 0 ? " " + sentUp + (sentUp == 1 ? " plate is" : " plates are") + " being carried up now." : "";
            if (seasonTicked > 0)
                Messages.Message("The prep list's " + (seasonTicked == 1 ? "bill is" : seasonTicked + " bills are") + " ticked \"fish in season only\"." + (seasonWait.Count > 0 ? " Waiting for a fish to come into season, with none in season on the map: " + string.Join(", ", seasonWait.ToArray()) + "." : ""), new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
            if (only != null)
            {
                if (plates > 0 || sentUp > 0) Messages.Message("The banquet at " + only.Label + " is booked, and the board has not waited for dawn: " + (plates > 0 ? plates + (plates == 1 ? " plate" : " plates") + " of its courses are on the bills" : "nothing more needs cooking") + (waiting > 0 ? " (" + waiting + " already cooked and waiting)" : "") + (cannot > 0 ? " (" + cannot + " of the courses no counter or stove here can make)" : "") + "." + carried, new LookTargets(this), MessageTypeDefOf.TaskCompletion, false);
                return;
            }
            if (plates > 0) Messages.Message((dawn ? "Prep at dawn: the board has put its list on the bills, " : "The prep list is on the bills: ") + plates + (plates == 1 ? " plate" : " plates") + " to cook" + (waiting > 0 ? " (" + waiting + " already cooked and waiting to be carried up were not ordered again)" : "") + carried + (cannot > 0 ? " (" + cannot + " of the lines no counter or stove here can make)" : "") + ". A requested dish must still come out at the quality asked.", new LookTargets(this), MessageTypeDefOf.TaskCompletion, false);
            else if (dawn) return;
            else if (waiting > 0) Messages.Message("Everything on the \"to cook\" list is cooked already and waiting to be carried up to a bar." + carried, new LookTargets(this), MessageTypeDefOf.RejectInput, false);
            else if (cannot > 0) Messages.Message("No counter or stove on this map can make what the board wants cooked.", new LookTargets(this), MessageTypeDefOf.RejectInput, false);
            else Messages.Message("Nothing is on the \"to cook\" list.", new LookTargets(this), MessageTypeDefOf.RejectInput, false);
        }

        // CARRY IT UP: a plate one bar needs, put down once.
        static void Claim(List<Building_SushiBar> bars, List<Thing> plates, Building_SushiBar bar, Thing plate)
        {
            if (plate == null || plates.Contains(plate)) return;
            bars.Add(bar); plates.Add(plate);
        }

        static bool Able(Pawn p, Map map)
        {
            if (p == null || p.Dead || !p.Spawned || p.Map != map || p.Downed || p.Drafted || p.InMentalState) return false;
            if (!p.Awake()) return false;
            if (p.needs != null && p.needs.food != null && p.needs.food.Starving) return false;
            return true;
        }

        // The apprentice, else the host while the counter is empty.
        static Pawn Carrier(Building_SushiBar bar)
        {
            Map map = bar.Map;
            if (Able(bar.apprentice, map)) return bar.apprentice;
            if (Able(bar.host, map) && !bar.AnySeated) return bar.host;
            return null;
        }

        int CarryUp(List<Building_SushiBar> bars, List<Thing> plates)
        {
            int sent = 0;
            var used = new HashSet<IntVec3>();
            var queued = new Dictionary<Pawn, int>();
            for (int n = 0; n < plates.Count; n++)
            {
                Building_SushiBar bar = bars[n];
                Thing t = plates[n];
                if (bar == null || !bar.Spawned || t == null || !t.Spawned || t.Map != Map) continue;
                Pawn who = Carrier(bar);
                if (who == null || t.IsForbidden(who) || !who.CanReserveAndReach(t, PathEndMode.ClosestTouch, Danger.Some)) continue;
                IntVec3 to = IntVec3.Invalid;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(bar.Position, Building_SushiBar.StockRadius - 0.5f, false))
                {
                    if (!c.InBounds(Map) || used.Contains(c) || c == bar.InteractionCell) continue;
                    if (!c.Standable(Map) || c.GetFirstItem(Map) != null || c.Fogged(Map)) continue;
                    if (!who.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                    to = c; break;
                }
                if (!to.IsValid) continue;
                Job j = JobMaker.MakeJob(JobDefOf.HaulToCell, t, to);
                j.count = t.stackCount;
                j.haulMode = HaulMode.ToCellNonStorage;
                j.playerForced = true;
                int already;
                queued.TryGetValue(who, out already);
                if (!who.jobs.TryTakeOrderedJob(j, JobTag.Misc, already > 0)) continue;
                queued[who] = already + 1;
                used.Add(to);
                sent++;
                if (already == 0) MoteMaker.ThrowText(who.DrawPos, Map, "Carrying " + t.LabelNoCount + " up to " + bar.Label, 6f);
            }
            return sent;
        }

        // Finished bills go; with nothing left to cook, so do the rest.
        void TidyPrep()
        {
            if (prepBills == null || prepBills.Count == 0) return;
            bool met = false;
            try
            {
                List<string> dive, cook;
                Wanted(Map, out dive, out cook);
                met = cook.Count == 0;
            }
            catch (Exception) { }
            for (int i = prepBills.Count - 1; i >= 0; i--)
            {
                Bill_Production b = prepBills[i] as Bill_Production;
                if (b == null || b.deleted || b.billStack == null) { prepBills.RemoveAt(i); continue; }
                if (met || b.repeatCount <= 0)
                {
                    b.billStack.Delete(b);
                    prepBills.RemoveAt(i);
                }
            }
        }

        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            // a board taken down leaves its bills to the kitchen: they are plain bills from then on
            if (prepBills != null) prepBills.Clear();
            base.DeSpawn(mode);
        }

        // RUNNING LOW (cloud bar round, 13 Dec; lowDay). While the board alert is ticked, once a day (after the morning's
        // prep, from 6h) the first such board on the map looks over the sides every bar on it sets out, in its stock ring:
        // the condiment set, the garnishes, matcha and pickles. Any down to its last three (one to three left) is named in
        // a message, bar by bar, so it can be made before it runs out. None at all is not "low", and is not told.
        static readonly string[] lowSides = { "OS_CondimentSet", "OS_Garnish_Radish", "OS_Garnish_Citron", "OS_Garnish_Scallion", "OS_Matcha", "OS_Pickles" };
        void RunningLow()
        {
            int day = GenDate.DaysPassed;
            if (day == lowDay || GenLocalDate.HourOfDay(Map) < 6) return;
            foreach (Building_CatchBoard other in Map.listerBuildings.AllBuildingsColonistOfClass<Building_CatchBoard>())
            {
                if (other == this) break;
                if (other != null && other.Spawned && other.alert) return;
            }
            lowDay = day;
            var lines = new List<string>();
            foreach (Building b in Map.listerBuildings.allBuildingsColonist)
            {
                Building_SushiBar bar = b as Building_SushiBar;
                if (bar == null || !bar.Spawned) continue;
                var low = new List<string>();
                foreach (string dn in lowSides)
                {
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(dn);
                    if (d == null) continue;
                    int n = 0;
                    foreach (Thing t in Map.listerThings.ThingsOfDef(d))
                        if (t.Spawned && !t.IsForbidden(Faction.OfPlayer) && t.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) n += t.stackCount;
                    if (n >= 1 && n <= 3) low.Add(d.label + " (" + n + ")");
                }
                if (low.Count > 0) lines.Add(bar.Label + ": " + string.Join(", ", low.ToArray()));
            }
            if (lines.Count > 0)
                Messages.Message("Running low, from the board: " + string.Join("; ", lines.ToArray()) + ". Make more before they run out.", new LookTargets(this), MessageTypeDefOf.CautionInput, false);
        }

        public override void TickRare()
        {
            base.TickRare();
            try { if (Spawned) TidyPrep(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] tidying the prep list: " + e, 81223463); }
            try
            {
                // PREP AT DAWN
                if (dawnPrep && Spawned && Faction == Faction.OfPlayer && GenLocalDate.HourOfDay(Map) >= 5 && dawnDay != GenLocalDate.DayOfYear(Map))
                {
                    dawnDay = GenLocalDate.DayOfYear(Map);
                    PrepList(true);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] prep at dawn: " + e, 81223580); }
            try { if (Spawned) Aboard(); }       // SLIP TO A BOAT
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the slip, aboard: " + e, 81223912); }
            try { if (cookAlert && Spawned && Faction == Faction.OfPlayer) CookAlert(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the board's cook alert: " + e, 81223579); }
            if (!alert || !Spawned || Faction != Faction.OfPlayer) return;
            try { RunningLow(); }       // RUNNING LOW
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the board's running low: " + e, 81241022); }
            try
            {
                if (alertSeen == null) alertSeen = new List<string>();
                List<ThingDef> fish = DiveFish(Map);
                var fresh = new List<ThingDef>();
                var names = new List<string>();
                for (int i = 0; i < fish.Count; i++)
                {
                    names.Add(fish[i].defName);
                    if (!alertSeen.Contains(fish[i].defName)) fresh.Add(fish[i]);
                }
                alertSeen = names;
                if (fresh.Count == 0) return;
                // only the first board on the map with its box ticked writes the letter
                foreach (Building_CatchBoard other in Map.listerBuildings.AllBuildingsColonistOfClass<Building_CatchBoard>())
                {
                    if (other == this) break;
                    if (other != null && other.Spawned && other.alert) return;
                }
                var sb = new StringBuilder();
                sb.Append("The catch board has a fish to dive for that the stores lack:\n");
                for (int i = 0; i < fresh.Count; i++)
                {
                    ThingDef d = fresh[i];
                    string why = d == BarProgress.FishOfDay ? "the fish of the day" : "a magnate's wish for a banquet";
                    sb.Append("\n- " + d.LabelCap + " (" + FishTiers.Label(FishTiers.Of(d)) + ", " + why + "): " + FishTiers.Where(d, Map) + ".");
                }
                sb.Append("\n\nUntick the board's alert to stop these letters.");
                Find.LetterStack.ReceiveLetter(fresh.Count == 1 ? "To dive for: " + fresh[0].label : "To dive for: " + fresh.Count + " fish", sb.ToString(), LetterDefOf.NeutralEvent, new LookTargets(this));
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the board alert: " + e, 81223461); }
        }

        // DIVE ORDER FROM THE LIST: the swimming fish here of the kinds that are short, not yet marked.
        List<Pawn> ShortSwimming()
        {
            var found = new List<Pawn>();
            if (!Spawned) return found;
            List<ThingDef> fish = DiveFish(Map);
            if (fish.Count == 0) return found;
            IReadOnlyList<Pawn> all = Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Fish == null || !fish.Contains(f.Fish) || f.Position.Fogged(Map)) continue;
                if (f.Faction != null) continue;
                if (Map.designationManager.DesignationOn(f, DesignationDefOf.Hunt) != null) continue;
                found.Add(f);
            }
            return found;
        }

        void MarkShort()
        {
            List<Pawn> found = ShortSwimming();
            if (found.Count == 0) { Messages.Message("None of the fish that are short is swimming here now.", new LookTargets(this), MessageTypeDefOf.RejectInput, false); return; }
            var kinds = new List<string>();
            for (int i = 0; i < found.Count; i++)
            {
                Map.designationManager.AddDesignation(new Designation(found[i], DesignationDefOf.Hunt));
                string name = ((FishPawn)found[i]).Fish.label;
                if (!kinds.Contains(name)) kinds.Add(name);
            }
            Messages.Message(found.Count + (found.Count == 1 ? " swimming fish is" : " swimming fish are") + " marked for the hunters: " + string.Join(", ", kinds.ToArray()) + ".", new LookTargets(found[0]), MessageTypeDefOf.TaskCompletion, false);
        }

        // RIGHT-CLICK: the selected diver takes the dive slip, as the Dive slip button gives it.
        public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn selPawn)
        {
            foreach (FloatMenuOption o in base.GetFloatMenuOptions(selPawn)) yield return o;
            if (selPawn == null || Faction != Faction.OfPlayer || !selPawn.IsColonistPlayerControlled) yield break;
            List<ThingDef> fish = null;
            try { fish = DiveFish(Map); } catch (Exception) { }
            if (fish == null || fish.Count == 0) yield break;
            if (!Diving.Diver(selPawn)) { yield return new FloatMenuOption("Cannot take the dive slip: " + selPawn.LabelShort + " cannot dive", null); yield break; }
            var names = new List<string>();
            for (int i = 0; i < fish.Count; i++) names.Add(fish[i].label);
            string list = string.Join(", ", names.ToArray());
            Pawn who = selPawn;
            yield return new FloatMenuOption("Take the dive slip (" + list + ")", delegate { SendDiver(who, list); });
        }

        // DIVE SLIP: choose a colonist; they are sent to the nearest sea water they can reach, with the list.
        void DiveSlip()
        {
            List<ThingDef> fish = DiveFish(Map);
            if (fish.Count == 0) return;
            var names = new List<string>();
            for (int i = 0; i < fish.Count; i++) names.Add(fish[i].label);
            string list = string.Join(", ", names.ToArray());
            var opts = new List<FloatMenuOption>();
            List<Pawn> col = Map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < col.Count; i++)
            {
                Pawn p = col[i];
                if (!Diving.Diver(p)) continue;
                Pawn diver = p;
                opts.Add(new FloatMenuOption(p.LabelShort, delegate { SendDiver(diver, list); }));
            }
            if (opts.Count == 0) { Messages.Message("Nobody here can take the dive slip.", new LookTargets(this), MessageTypeDefOf.RejectInput, false); return; }
            Find.WindowStack.Add(new FloatMenu(opts));
        }

        void SendDiver(Pawn p, string list)
        {
            try
            {
                if (p == null || !p.Spawned || p.Map != Map) return;
                if (!Diving.Underwater(Map) && SlipToBoat(p, list)) return;     // SLIP TO A BOAT
                if (Diving.Underwater(Map)) { TickOff.Slip(p); Messages.Message("This is the sea floor already: " + p.LabelShort + " need only look for " + list + ".", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false); return; }
                IntVec3 at = IntVec3.Invalid;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(p.Position, 56f, true))
                {
                    if (!c.InBounds(Map) || !Sea.IsSeaWater(c, Map) || !Bands.InSea(Map, c)) continue;
                    if (!c.Walkable(Map) || !p.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                    at = c; break;
                }
                if (!at.IsValid) { Messages.Message(p.LabelShort + " can reach no sea water within fifty-six cells to dive from.", new LookTargets(p), MessageTypeDefOf.RejectInput, false); return; }
                Job go = JobMaker.MakeJob(JobDefOf.Goto, at);
                go.playerForced = true;
                p.jobs.TryTakeOrderedJob(go, JobTag.Misc);
                TickOff.Slip(p);       // SLIP REMEMBERED
                MoteMaker.ThrowText(p.DrawPos, Map, "Dive slip: " + list, new Color(0.8f, 0.95f, 1f), 5f);
                Messages.Message(p.LabelShort + " has the dive slip (" + list + ") and is going to the water. Press Dive when they are in.", new LookTargets(p), MessageTypeDefOf.TaskCompletion, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the dive slip: " + e, 81223581); }
        }

        // SLIP TO A BOAT: who is walking to which ship, the cell they walk to, and until when.
        Dictionary<Pawn, Pawn> boatFor = new Dictionary<Pawn, Pawn>();
        Dictionary<Pawn, IntVec3> boatCell = new Dictionary<Pawn, IntVec3>();
        Dictionary<Pawn, int> boatUntil = new Dictionary<Pawn, int>();

        Pawn NearestShip(Pawn p)
        {
            Pawn best = null; float bestD = 0f;
            foreach (Pawn v in Map.mapPawns.AllPawnsSpawned)
            {
                if (v == null || v == p || !Mover.IsVehicle(v) || v.Faction != Faction.OfPlayer || Decks.DeckOf(v) == null) continue;
                float d = v.Position.DistanceToSquared(p.Position);
                if (best != null && d >= bestD) continue;
                best = v; bestD = d;
            }
            return best;
        }

        // True when the slip went to a boat (or was told there is none), and no dive is to be ordered here.
        bool SlipToBoat(Pawn p, string list)
        {
            List<ThingDef> fish = DiveFish(Map);
            if (fish == null || fish.Count == 0) return false;
            Map root = Decks.Root(Map) ?? Map;
            for (int i = 0; i < fish.Count; i++) if (FishTiers.SwimsHere(fish[i], root)) return false;
            string water = null;
            for (int i = 0; i < fish.Count && water == null; i++) water = FishTiers.NearestWater(fish[i], root);
            string where = water != null ? " (" + fish[0].label + ", " + water + ")" : "";
            TickOff.Slip(p);
            if (Decks.IsDeck(Map))
            {
                Pawn own = Decks.ShipOf(Map);
                Messages.Message("None of " + list + " swims in these waters. " + p.LabelShort + " is aboard " + (own != null ? own.LabelShort : "the ship") + " already, and holds the slip: sail where it swims" + where + ".", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return true;
            }
            Pawn ship = NearestShip(p);
            if (ship == null)
            {
                Messages.Message("None of " + list + " swims in these waters, and the colony has no ship here to go after it" + where + ".", new LookTargets(p), MessageTypeDefOf.RejectInput, false);
                return true;
            }
            IntVec3 to = IntVec3.Invalid;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(ship.Position, 9f, false))
            {
                if (!c.InBounds(Map) || !c.Standable(Map) || !p.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                to = c; break;
            }
            if (!to.IsValid) { Messages.Message("None of " + list + " swims in these waters, and " + p.LabelShort + " cannot reach the side of " + ship.LabelShort + "" + where + ".", new LookTargets(ship), MessageTypeDefOf.RejectInput, false); return true; }
            Job go = JobMaker.MakeJob(JobDefOf.Goto, to);
            go.playerForced = true;
            p.jobs.TryTakeOrderedJob(go, JobTag.Misc);
            boatFor[p] = ship; boatCell[p] = to; boatUntil[p] = Find.TickManager.TicksGame + 5000;
            MoteMaker.ThrowText(p.DrawPos, Map, "Dive slip: to the " + ship.LabelShort, new Color(0.8f, 0.95f, 1f), 5f);
            Messages.Message("None of " + list + " swims in these waters, so the slip names a ship: " + p.LabelShort + " is going aboard " + ship.LabelShort + where + ".", new LookTargets(p), MessageTypeDefOf.TaskCompletion, false);
            return true;
        }

        // From TickRare: those who reached the ship's side step aboard.
        void Aboard()
        {
            if (boatFor.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            foreach (Pawn p in new List<Pawn>(boatFor.Keys))
            {
                Pawn ship = boatFor[p];
                IntVec3 to = boatCell[p];
                bool gone = p == null || !p.Spawned || p.Dead || p.Downed || ship == null || !ship.Spawned || p.Map != Map || now > boatUntil[p];
                if (!gone && p.Position.DistanceToSquared(to) > 2) continue;
                boatFor.Remove(p); boatCell.Remove(p); boatUntil.Remove(p);
                if (gone) continue;
                Map deck = Decks.DeckOf(ship);
                if (deck == null) continue;
                IntVec3 mid = Decks.Mid(deck), on = IntVec3.Invalid;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(mid, 12f, true))
                    if (c.InBounds(deck) && Decks.On(deck, c) && c.Standable(deck)) { on = c; break; }
                if (!on.IsValid) continue;
                Decks.StepOnto(p, deck, on);
                Messages.Message(p.LabelShort + " has gone aboard " + ship.LabelShort + " with the dive slip.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // COOK ALERT: a letter for each line new to the "to cook" list. A banquet course that is short is known by
        // its style and bar, not by how many are owed, so it is told once and not again as the number falls.
        void CookAlert()
        {
            if (cookSeen == null) cookSeen = new List<string>();
            List<string> dive, cook;
            Wanted(Map, out dive, out cook);
            var keys = new List<string>();
            var fresh = new List<string>();
            var freshKeys = new List<string>();
            for (int i = 0; i < cook.Count; i++)
            {
                string line = cook[i];
                if (line.NullOrEmpty()) continue;
                string key = line;
                int of = line.IndexOf(" more of ");
                if (of > 0 && char.IsDigit(line[0])) key = line.Substring(of + 9);
                keys.Add(key);
                if (!cookSeen.Contains(key)) { fresh.Add(line); freshKeys.Add(key); }
            }
            try
            {
                // MET IN TIME: told lines that are off the list now
                int now = Find.TickManager.TicksGame;
                var done = new List<string>();
                foreach (KeyValuePair<string, int> kv in toldAt) if (!keys.Contains(kv.Key)) done.Add(kv.Key);
                for (int i = 0; i < done.Count; i++)
                {
                    int at = toldAt[done[i]];
                    string told;
                    toldLine.TryGetValue(done[i], out told);
                    toldAt.Remove(done[i]); toldLine.Remove(done[i]);
                    if (now - at <= 7500 && told != null) MetInTime(told);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] met in time: " + e, 81223907); }
            cookSeen = keys;
            if (fresh.Count == 0) return;
            foreach (Building_CatchBoard other in Map.listerBuildings.AllBuildingsColonistOfClass<Building_CatchBoard>())
            {
                if (other == this) break;
                if (other != null && other.Spawned && other.cookAlert) return;
            }
            var sb = new StringBuilder();
            sb.Append("The catch board has something to cook that no bar's stock answers:\n");
            for (int i = 0; i < fresh.Count; i++) sb.Append("\n- " + fresh[i].CapitalizeFirst() + ".");
            sb.Append("\n\nThe board's Prep list writes the bills for these. Untick the board's cook alert to stop these letters.");
            LookTargets look = new LookTargets(this);
            try
            {
                // ALERT TO THE COOK
                Pawn bestCook = BestCook(Map);
                Building_WorkTable table = null;
                ThingDef dish = DishOf(Map, fresh[0]);
                if (dish != null)
                    foreach (Building_SushiBar bar in Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                        if (bar != null && bar.Spawned) { bar.RecipeMaking(dish, out table); if (table != null) break; }
                if (bestCook != null)
                {
                    MoteMaker.ThrowText(bestCook.DrawPos, Map, "To cook: " + fresh[0], new Color(1f, 0.9f, 0.6f), 5f);
                    sb.Append("\n\n" + bestCook.LabelShort + ", the best cook free, has been told.");
                }
                var targets = new List<RimWorld.Planet.GlobalTargetInfo>();
                if (table != null) targets.Add(table);
                if (bestCook != null) targets.Add(bestCook);
                if (targets.Count > 0) look = new LookTargets(targets);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the alert to the cook: " + e, 81223906); }
            Find.LetterStack.ReceiveLetter(fresh.Count == 1 ? "To cook: " + fresh[0] : "To cook: " + fresh.Count + " things", sb.ToString(), LetterDefOf.NeutralEvent, look);
            for (int i = 0; i < freshKeys.Count && i < fresh.Count; i++) { toldAt[freshKeys[i]] = Find.TickManager.TicksGame; toldLine[freshKeys[i]] = fresh[i]; }      // MET IN TIME
        }

        // MET IN TIME: say who answered a told line, and lift the bar it was for
        void MetInTime(string line)
        {
            string who = null;
            Building_SushiBar forBar = null;
            foreach (Building_SushiBar bar in Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                if (bar != null && bar.Spawned && line.Contains(bar.Label)) { forBar = bar; break; }
            ThingDef dish = DishOf(Map, line);
            if (dish != null && forBar != null)
            {
                List<Thing> stock = forBar.Stock();
                for (int i = 0; i < stock.Count && who == null; i++)
                {
                    if (stock[i].def != dish) continue;
                    CompDish cd = stock[i].TryGetComp<CompDish>();
                    if (cd != null && !cd.madeBy.NullOrEmpty()) who = cd.madeBy;
                }
            }
            if (forBar != null) forBar.reputation = Mathf.Min(100f, forBar.reputation + 0.5f);
            Messages.Message("Met in time: " + line + ", answered by " + (who ?? "the kitchen") + " within three hours of the board's letter." + (forBar != null ? " " + forBar.Label + "'s name is a little better for it." : ""), forBar != null ? new LookTargets(forBar) : new LookTargets(this), MessageTypeDefOf.SilentInput, false);
        }

        // ALERT TO THE COOK: the colony's best free cook on this map, or null
        static Pawn BestCook(Map map)
        {
            Pawn best = null;
            int lv = -1;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Dead || p.Downed || p.Drafted || p.InMentalState || !p.Awake() || p.skills == null || (DefDatabase<WorkTypeDef>.GetNamedSilentFail("Cooking") != null && p.WorkTypeIsDisabled(DefDatabase<WorkTypeDef>.GetNamedSilentFail("Cooking")))) continue;
                int s = p.skills.GetSkill(SkillDefOf.Cooking).Level;
                if (s > lv) { lv = s; best = p; }
            }
            return best;
        }
        // ...and the one dish a cook line names, if it names one: a bar's dish of the house, or what was asked for there
        static ThingDef DishOf(Map map, string line)
        {
            foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (bar == null || !line.Contains(bar.Label)) continue;
                if (bar.house != null && line.StartsWith(bar.house.label) && line.Contains("dish of the house")) return bar.house;
                if (bar.wantDef != null && line.Contains("asked for")) return bar.wantDef;
            }
            return null;
        }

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
            try
            {
                // WATERS ON THE BOARD: where each fish to dive for swims
                List<ThingDef> wantedFish = DiveFish(map);
                for (int i = 0; i < wantedFish.Count && i < 4; i++)
                    if (wantedFish[i] != null) { string nearest = FishTiers.NearestWater(wantedFish[i], map); lines.Add("  " + wantedFish[i].LabelCap + " " + FishTiers.Where(wantedFish[i], map) + (nearest != null ? "; " + nearest : "") + "."); }      // NEAREST WATER
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the waters on the board: " + e, 81223578); }
            try { string ticked = TickOff.Line(map); if (ticked != null) lines.Add(ticked); }      // TICK IT OFF
            catch (Exception e) { Log.ErrorOnce("[Open Seas] ticked off the board: " + e, 81223904); }
            try { string miss = GotAway.Line(); if (miss != null) lines.Add(miss); }      // THE ONE THAT GOT AWAY
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the near miss on the board: " + e, 81241054); }
            try { string news = Regulars.NewsLine(); if (news != null) lines.Add(news); }      // THE RUNNER'S NEWS (BarProgress.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the runner's news on the board: " + e, 81241147); }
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
                    // WATERS ON THE BOARD: where the season's best swim (the first five)
                    int told = 0;
                    for (int i = 0; i < kinds.Count && told < 5; i++)
                    {
                        if (FishTiers.InSeason(kinds[i], idx) <= 0) continue;
                        lines.Add("  " + kinds[i].LabelCap + " " + FishTiers.Where(kinds[i], map) + ".");
                        told++;
                    }
                    // FIRSTS ON THE BOARD: the season's fish nobody has been served yet (BarWorld.FirstPending). The
                    // first plate of each is worth a triple tip, so these are the catches still worth going out
                    // for; those already in store are marked, since they only need cooking.
                    BarWorld firsts = BarWorld.Get;
                    if (firsts != null)
                    {
                        var open = new List<string>(); int served = 0;
                        for (int i = 0; i < kinds.Count; i++)
                        {
                            if (kinds[i] == null || FishTiers.InSeason(kinds[i], idx) <= 0) continue;
                            if (!firsts.FirstPending(map, kinds[i])) { served++; continue; }
                            int fl;
                            int fn = Count(map, kinds[i], out fl);
                            open.Add(kinds[i].label + (fn > 0 ? " (in store)" : ""));
                        }
                        if (open.Count > 0) lines.Add("First of the season still to be served (the first plate tips triple): " + string.Join(", ", open.ToArray()) + ".");
                        else if (served > 0) lines.Add("Every fish of the season has had its first plate served.");
                    }
                    if (poor.Count > 0) lines.Add("Poor this season (a step worse): " + Some(poor) + ".");
                    // NEXT SEASON'S NOTICE (cloud bar round, 13 Dec): three days before the season turns, what comes in with it
                    int soon = BarProgress.DaysToNextSeason(map);
                    if (soon > 0)
                    {
                        int nx = (idx + 1) % 4;
                        int[] styleOf = { Diners.Grilled, Diners.Raw, Diners.Fried, Diners.Stew };
                        var coming = new List<string>();
                        for (int i = 0; i < kinds.Count; i++)
                            if (kinds[i] != null && FishTiers.InSeason(kinds[i], nx) > 0 && FishTiers.InSeason(kinds[i], idx) <= 0) coming.Add(kinds[i].label);
                        lines.Add("Coming " + (soon == 1 ? "tomorrow" : "in " + soon + " days") + ", with " + new[] { "spring", "summer", "autumn", "winter" }[nx] + ": " + Diners.TasteLabel(styleOf[nx]) + " into fashion" + (coming.Count > 0 ? ", and at their best: " + Some(coming) : "") + ".");
                        // FAREWELL ON THE BOARD (backlog 29, cloud bar round, 13 Dec): the season's best that go out with it, and how
                        // many of each are in store; a plate of one now is LAST OF THE SEASON, half a star more
                        var going = new List<string>();
                        for (int i = 0; i < kinds.Count; i++)
                        {
                            if (kinds[i] == null || FishTiers.InSeason(kinds[i], idx) <= 0 || FishTiers.InSeason(kinds[i], nx) > 0) continue;
                            int gl;
                            int gn = Count(map, kinds[i], out gl);
                            going.Add(kinds[i].label + (gn > 0 ? " (" + gn + " in store)" : " (none in store)"));
                        }
                        if (going.Count > 0) lines.Add("Last of the season (half a star more on a plate of one till the season turns): " + string.Join(", ", going.ToArray()) + ".");
                    }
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
            try
            {
                LeviathanSea whale = LeviathanSea.For(map);
                string wake = whale == null ? null : whale.WakeLine();
                if (wake != null) lines.Add(wake);
                string slick = whale == null ? null : whale.SlickLine();        // FISHING THE SLICK
                if (slick != null) lines.Add(slick);
                string nose = whale == null ? null : whale.NoseLine();          // THE SCRAPER'S NOSE
                if (nose != null) lines.Add(nose);
                string omen = whale == null ? null : whale.OmenLine();
                if (omen != null) lines.Add(omen);
                string kin = whale == null ? null : whale.KinLine();            // WORD SENT AHEAD
                if (kin != null) lines.Add(kin);
                string whaleRecord = LeviathanSea.RecordLine();
                if (whaleRecord != null) lines.Add(whaleRecord);
                string pilots = whale == null ? null : whale.PilotLine();
                if (pilots != null) lines.Add(pilots);
                string swimming = FishSwim.SwimmingLine(map);
                if (swimming != null) lines.Add(swimming);
                // the shopping list: what each bar's standing orders will need tomorrow
                foreach (Building_SushiBar shopBar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                {
                    string shopping = shopBar == null ? null : shopBar.ShoppingLine();
                    if (shopping != null) lines.Add(shopping);
                }
                string trimmings = Building_SushiBar.TrimmingsLine(map);       // TRIMMINGS ON ORDER
                if (trimmings != null) lines.Add(trimmings);
                string grudge = Grudge.Line(map);                 // THE GRUDGE (Grudge.cs)
                if (grudge != null) lines.Add(grudge);
                // the talk of the town: the dish somebody will come for, how long the talk lasts, and whether there is a plate
                foreach (Building_SushiBar talkBar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                {
                    if (talkBar == null || !talkBar.Spawned || talkBar.TalkDish == null) continue;
                    int talkLive;
                    int plates = Count(map, talkBar.TalkDish, out talkLive);
                    int hours = Mathf.Max(1, Mathf.CeilToInt((talkBar.talkUntil - Find.TickManager.TicksGame) / 2500f));
                    lines.Add("Talked about in town: the " + talkBar.TalkDish.label + " at " + talkBar.Label + ", for " + (hours >= 48 ? (hours / 24) + " more days" : hours + (hours == 1 ? " more hour" : " more hours"))
                        + ". " + (plates > 0 ? plates + (plates == 1 ? " plate" : " plates") + " in store." : "None in store: whoever comes for it will be let down."));
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the wake on the catch board: " + e, 81223496); }
            try
            {
                BarWorld world = BarWorld.Get;
                string score = world == null ? null : world.CooksLine(map);
                if (score != null) lines.Add(score);
                string off = world == null ? null : world.CookOffLine();
                if (off != null) lines.Add(off);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cooks' score: " + e, 81223466); }
            try
            {
                // LOW STOCK MARKS (CellarBook.cs)
                string shortOf = Dialog_CellarBook.ShortLine(map);
                if (shortOf != null) lines.Add(shortOf);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] low stock marks on the board: " + e, 81223684); }
            foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (bar == null || !bar.Spawned) continue;
                if (bar.wantDef != null) lines.Add(bar.LabelCap + " is asked for " + bar.RequestLabel() + ".");
                if (bar.banquetStage == 1) lines.Add(bar.LabelCap + " is offered a banquet: " + bar.BanquetCourses(false) + ", " + bar.banquetPer + " plates of each.");
                else if (bar.banquetStage == 2) lines.Add(bar.LabelCap + " has a banquet booked: " + bar.BanquetCourses(false) + ", " + bar.banquetPer + " plates of each.");
                else if (bar.banquetStage == 3) lines.Add(bar.LabelCap + " is holding a banquet: " + bar.BanquetCourses(true) + ".");
                if (bar.house != null) lines.Add(bar.LabelCap + "'s dish of the house is " + bar.house.label + " (streak " + bar.houseStreak + ").");
                try
                {
                    // YESTERDAY'S SALES ON THE BOARD (SushiBar.cs)
                    string soldLine = bar.FishSalesLine();
                    if (soldLine != null) lines.Add(bar.LabelCap + " " + soldLine);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] yesterday's sales on the board: " + e, 81223664); }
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
                if (bar.sakeOut && bar.pourSake) cook.Add("a brew of sake (the last bottle at " + bar.Label + " has been poured)");      // LAST POUR (SushiBar.cs)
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
            if (prepIcon == null) prepIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/PrepList", false) ?? readIcon;
            yield return new Command_Action
            {
                defaultLabel = "Prep list",
                defaultDesc = "Turn the board's \"to cook\" list into bills: a plate of a requested dish, a plate of a dish of the house that has run out, and the plates a banquet still lacks. Each goes to the top of the bills of the nearest counter or stove to its bar that can make it. The board takes its bills away again when the need is met." + (prepBills != null && prepBills.Count > 0 ? "\n\nOn the bills now: " + prepBills.Count + "." : ""),
                icon = prepIcon,
                action = delegate { PrepList(); }
            };
            Command_Action cookOff = new Command_Action
            {
                defaultLabel = "Cook-off",
                defaultDesc = "Once a quadrum, call a cook-off between the two rival cooks here. For two days the first three plates of the fish of the day by each of them that are eaten at a sushi bar are judged by the diners' stars. The winner is glad of it; the loser cooks the faster for it.",
                icon = prepIcon,
                action = delegate { BarWorld w = BarWorld.Get; if (w != null) w.CallCookOff(Map); }
            };
            try
            {
                BarWorld offWorld = BarWorld.Get;
                string blocked = offWorld == null ? "No bar has opened yet." : offWorld.CookOffBlocked(Map);
                if (blocked != null) cookOff.Disable(blocked);
            }
            catch (Exception) { cookOff.Disable("Not now."); }
            yield return cookOff;
            // THE HORN AT THE BOARD (Leviathan.cs): name who is to blow the horn while the traders' word of the kin stands
            LeviathanSea hornSea = null;
            try { hornSea = LeviathanSea.For(Map); } catch (Exception) { }
            if (hornSea != null && hornSea.CanChooseHorn)
            {
                LeviathanSea hs = hornSea;
                yield return new Command_Action
                {
                    defaultLabel = "Blow the horn",
                    defaultDesc = "The traders say the kin are near. Choose who is to take a shell horn down to the shore at dusk and blow it out to sea, so the whale that comes passes calm. Nobody else will blow it by chance once someone is chosen." + (hs.hornChosen != null ? "\n\nChosen now: " + hs.hornChosen.LabelShort + "." : ""),
                    icon = readIcon,
                    action = delegate
                    {
                        var opts = new List<FloatMenuOption>();
                        foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                        {
                            Pawn who = p;
                            opts.Add(new FloatMenuOption(who.LabelShort, delegate { hs.ChooseHorn(who); }));
                        }
                        if (opts.Count > 0) Find.WindowStack.Add(new FloatMenu(opts));
                    }
                };
                if (hs.HornStalled)       // THE HORN AT THE BOARD'S COST
                    yield return new Command_Action
                    {
                        defaultLabel = "Hand the horn on",
                        defaultDesc = hs.hornChosen.LabelShort + " has been kept from blowing the horn " + hs.hornMissed + " dusks running. Give the order to whoever is best placed to do it tonight: awake, free, and nearest a shell horn.",
                        icon = readIcon,
                        action = delegate { hs.HandHornOn(); }
                    };
            }
            List<ThingDef> slipFish = null;
            try { slipFish = DiveFish(Map); } catch (Exception) { }
            Command_Action slip = new Command_Action
            {
                defaultLabel = "Dive slip",
                defaultDesc = "Hand a colonist the list of fish to dive for and send them to the nearest sea water they can reach. They walk there and wait; the Dive button takes them down from there.",
                icon = readIcon,
                action = delegate { DiveSlip(); }
            };
            if (slipFish == null || slipFish.Count == 0) slip.Disable("Nothing is on the \"to dive for\" list.");
            yield return slip;
            int shortHere = 0;
            try { shortHere = ShortSwimming().Count; }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] dive order from the list: " + e, 81223662); }
            Command_Action sendFor = new Command_Action
            {
                defaultLabel = "Send for what is short",
                defaultDesc = "Mark for hunting every swimming fish on this map that is of a kind on the \"to dive for\" list. The hunters take them; each kind has a way of being taken that keeps its flesh at its best (select a fish to see it)." + (shortHere > 0 ? "\n\n" + shortHere + " would be marked now." : ""),
                icon = readIcon,
                action = delegate { MarkShort(); }
            };
            if (shortHere == 0) sendFor.Disable(slipFish == null || slipFish.Count == 0 ? "Nothing is on the \"to dive for\" list." : "None of the fish that are short is swimming here now.");
            yield return sendFor;
            yield return new Command_Toggle
            {
                defaultLabel = "Prep at dawn",
                defaultDesc = "The board presses Prep list by itself each morning at five. It says nothing when there is nothing to cook or its bills still stand.",
                icon = prepIcon,
                isActive = () => dawnPrep,
                toggleAction = delegate { dawnPrep = !dawnPrep; }
            };
            yield return new Command_Toggle
            {
                defaultLabel = "Season box",
                defaultDesc = "Bills the prep list writes are ticked \"fish in season only\" as they are written (on a map with seasons). When it presses, the board says which plates will wait for a fish to come into season, with none in season lying on the map.",
                icon = prepIcon,
                isActive = () => prepSeason,
                toggleAction = delegate { prepSeason = !prepSeason; }
            };
            yield return new Command_Toggle
            {
                defaultLabel = "Alert",
                defaultDesc = "When a fish comes onto the board's \"to dive for\" list (a new fish of the day with none in store, or a fish a banquet's magnate asked for), a letter names it and says where it swims. A fish already on the list is not told twice.",
                icon = readIcon,
                isActive = () => alert,
                toggleAction = delegate { alert = !alert; if (!alert && alertSeen != null) alertSeen.Clear(); }
            };
            yield return new Command_Toggle
            {
                defaultLabel = "Cook alert",
                defaultDesc = "When a line comes onto the board's \"to cook\" list (a request no plate answers, a dish of the house that has run out, a banquet course that is short), a letter names the bar and the dish or style. A line already on the list is not told twice.",
                icon = prepIcon,
                isActive = () => cookAlert,
                toggleAction = delegate { cookAlert = !cookAlert; if (!cookAlert && cookSeen != null) cookSeen.Clear(); }
            };
        }
    }

    // SEASON CALENDAR (Dialog_CatchBoard.calendar, DrawCalendar). The Read window has a second page, reached by a
    // button at its top right: the four seasons side by side, each with the dish style in fashion then and every
    // fish at its best in it, with the fish that are poor then in grey beneath. The season the map is in is
    // marked. It is the same for every map and every year, so a year of menus can be planned from it.
    // IN STORE ON THE CALENDAR (cloud bar round, 13 Dec): in the season the map is in, each fish at its best shows how
    // many lie on the map (not forbidden) beside its name, and those with none are marked "none in store" in orange,
    // so the fishers know what to go for.
    public class Dialog_CatchBoard : Window
    {
        bool calendar;
        static readonly string[] seasonNames = { "Spring", "Summer", "Autumn", "Winter" };
        static readonly string[] seasonStyles = { "grilled", "raw", "fried", "stews and soups" };

        void DrawCalendar(Rect view, int nowSeason)
        {
            float top = 44f, gap = 8f;
            float w = (view.width - 3f * gap) / 4f;
            List<ThingDef> kinds = FishTiers.AllFish;
            float tallest = 0f;
            for (int s = 0; s < 4; s++)
            {
                float x = view.x + s * (w + gap);
                float y = top;
                Text.Font = GameFont.Medium;
                GUI.color = s == nowSeason ? new Color(1f, 0.9f, 0.5f) : Color.white;
                Widgets.Label(new Rect(x, y, w, 32f), seasonNames[s] + (s == nowSeason ? " (now)" : ""));
                GUI.color = Color.white;
                y += 32f;
                Text.Font = GameFont.Small;
                string style = "In fashion: " + seasonStyles[s] + ".";
                float sh = Text.CalcHeight(style, w);
                Widgets.Label(new Rect(x, y, w, sh), style);
                y += sh + 6f;
                Widgets.DrawLineHorizontal(x, y, w);
                y += 6f;
                Widgets.Label(new Rect(x, y, w, 22f), "At their best:");
                y += 22f;
                for (int i = 0; i < kinds.Count; i++)
                {
                    if (kinds[i] == null || FishTiers.InSeason(kinds[i], s) <= 0) continue;
                    string name = "  " + kinds[i].LabelCap;
                    int have = -1;
                    if (s == nowSeason && board != null && board.Spawned)
                    {
                        // IN STORE ON THE CALENDAR (cloud bar round, 13 Dec): this season's best, with how many are on the map
                        have = 0;
                        List<Thing> got = board.Map.listerThings.ThingsOfDef(kinds[i]);
                        for (int k = 0; k < got.Count; k++) if (got[k] != null && got[k].Spawned && !got[k].IsForbidden(Faction.OfPlayer)) have += got[k].stackCount;
                        name += have > 0 ? " (" + have + " in store)" : " (none in store)";
                    }
                    float h = Text.CalcHeight(name, w);
                    if (have == 0) GUI.color = new Color(1f, 0.7f, 0.45f);
                    Widgets.Label(new Rect(x, y, w, h), name);
                    GUI.color = Color.white;
                    y += h;
                }
                y += 8f;
                GUI.color = new Color(0.65f, 0.65f, 0.65f);
                Widgets.Label(new Rect(x, y, w, 22f), "Poor:");
                y += 22f;
                for (int i = 0; i < kinds.Count; i++)
                {
                    if (kinds[i] == null || FishTiers.InSeason(kinds[i], s) >= 0) continue;
                    string name = "  " + kinds[i].LabelCap;
                    float h = Text.CalcHeight(name, w);
                    Widgets.Label(new Rect(x, y, w, h), name);
                    y += h;
                }
                GUI.color = Color.white;
                if (y > tallest) tallest = y;
            }
            height = Mathf.Max(200f, tallest + 20f);
        }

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

        public override Vector2 InitialSize { get { return new Vector2(calendar ? 760f : 620f, 520f); } }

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
            // SEASON CALENDAR: the page button, and the page
            if (Widgets.ButtonText(new Rect(inRect.xMax - 190f, inRect.y, 150f, 28f), calendar ? "The board" : "Season calendar"))
            {
                calendar = !calendar; scroll = Vector2.zero;
                windowRect.width = calendar ? 760f : 620f;
                return;
            }
            if (calendar)
            {
                Widgets.BeginScrollView(body, ref scroll, view);
                try
                {
                    Text.Font = GameFont.Medium;
                    Widgets.Label(new Rect(0f, 0f, 300f, 34f), "The season calendar");
                    Text.Font = GameFont.Small;
                    DrawCalendar(view, BarProgress.SeasonIndex(board.Map));
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the season calendar: " + e, 81223608); }
                GUI.color = Color.white; Text.Font = GameFont.Small;
                Widgets.EndScrollView();
                return;
            }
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
