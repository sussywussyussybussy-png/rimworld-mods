// THE FULL MENU: the sushi bar as a whole restaurant. Three things, kept here so the bar's own file only calls in.
//
// ANY MEAL ON THE MENU (BarMenu.IsMeal, Building_SushiBar.OnTheMenu from Stock; MealStyle from Diners.StyleOf).
// Besides the sea dishes, the stock ring may hold other cooked meals: the game's simple, fine and lavish meals,
// Vanilla Cooking Expanded's grills, soups, bakes and gourmet meals, and the meals of any other mod. A meal is a
// cooked thing among the game's meals that people like (simple to lavish) and that spoils: not nutrient paste,
// survival packs, pemmican, canned or ruined food, raw food, drugs or corpses, and not the mod's own staff meals
// and porridge, which have their own uses. Each is given the taste it answers by its name: a grill is grilled,
// anything fried is fried, a soup or stew is a stew, and the rest is home cooking, which answers only a diner who
// will eat anything (Diners.Any), so whatever reads a style still reads one. A diner who wants raw fish or a grand
// dish still looks for it first. Such a meal is priced from its worth as a dish is, and counts as normal quality;
// a fine meal is a quarter star better in the review, a lavish one half a star, a gourmet one three quarters.
// The menu has a switch for each group: sea dishes, other meals, desserts. Single meals and desserts are struck
// off with the same per-dish list (offMenu) as the dishes. A bar from an older save starts with only its sea
// dishes on; a new bar has all three on.
//
// DESSERT (Building_SushiBar.Dessert, from Finished after the matcha sweet). Once the plate is eaten, a diner may
// order dessert: one in ten paupers, one in four of ordinary means, nearly half the wealthy, two in three
// magnates; more for a couple at the bar, and more again on an occasion (a wedding, a festival, the anniversary,
// a birthday). It is taken from the stock ring like a plate: Vanilla Cooking Expanded's desserts, any other
// mod's cakes and sweets, and the mod's own matcha sweets and shaved ice when there is nothing else. It is
// charged at the bar's price, a quarter star better (half for a fine one) and a little more on the tip. Wanted
// and none in reach: a note in the review, nothing more. A diner who has already had something sweet (shaved
// ice, a matcha sweet, a slice of the cake) does not ask. Not at a banquet, never for the rival's diner.
//
// DIET RULES (BarMenu.WillEat; DietStock in Serve; DietHold in the diner's wait; DietWalkout in Walkout). Before
// a plate is chosen, the stock is cut to what the diner would eat without hating it: what their body can eat,
// and no plate that would give them a bad memory by the game's own reckoning of food thoughts (cannibalism, insect
// meat, a creed's rules on meat and the rest); a vegetarian creed or trait passes over fish. Raw fish does not
// count against a plate: sushi is a meal here. When nothing in stock will do, the diner waits for something that
// will, up to three quarters of their patience; then they go, with a review of two and a half stars ("Nothing on
// the menu they could eat"). Reviewers and diners on a whim never ask ahead for what they would not eat.
//
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class BarMenu
    {
        static HashSet<ThingDef> meals, desserts;
        static List<ThingDef> mealList, dessertList;
        static readonly Dictionary<ThingDef, int> styles = new Dictionary<ThingDef, int>();

        static readonly string[] notMeal = { "survival", "pemmican", "paste", "kibble", "ruined", "canned", "ration", "packaged", "babyfood" };
        static readonly string[] sweetWords = { "dessert", "cake", "icecream", "ice cream", "pudding", "sweet", "candy", "cookie", "pastry", "tart", "mochi", "dango", "sorbet", "gelato", "custard", "muffin", "brownie", "donut", "doughnut", "waffle", "pancake", "fruitpie", "applepie", "berrypie", "cherrypie", "parfait", "trifle", "flan", "baklava", "macaron", "confection" };
        static readonly string[] notSweet = { "fish", "crab", "meat", "rice", "potato", "tartare", "corn" };
        static readonly string[] grillWords = { "grill", "bbq", "barbecue", "kebab", "roast", "skewer", "steak" };
        static readonly string[] fryWords = { "fried", "fry", "tempura", "fritter", "katsu", "karaage" };
        static readonly string[] stewWords = { "soup", "stew", "broth", "chowder", "curry", "hotpot", "ramen", "chili", "goulash" };

        public static List<ThingDef> Meals { get { Ensure(); return mealList; } }
        public static List<ThingDef> Desserts { get { Ensure(); return dessertList; } }

        static void Ensure()
        {
            if (meals != null) return;
            var m = new HashSet<ThingDef>();
            var s = new HashSet<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                try
                {
                    if (IsDessertDef(d)) s.Add(d);
                    else if (IsMealDef(d)) m.Add(d);
                }
                catch (Exception) { }
            }
            mealList = new List<ThingDef>(m);
            dessertList = new List<ThingDef>(s);
            mealList.Sort(delegate(ThingDef a, ThingDef b) { return a.BaseMarketValue.CompareTo(b.BaseMarketValue); });
            dessertList.Sort(delegate(ThingDef a, ThingDef b) { return a.BaseMarketValue.CompareTo(b.BaseMarketValue); });
            meals = m;
            desserts = s;
        }

        static ThingCategoryDef foodMeals;
        static bool InMeals(ThingDef d)
        {
            if (foodMeals == null) foodMeals = DefDatabase<ThingCategoryDef>.GetNamedSilentFail("FoodMeals");
            return foodMeals != null && d.IsWithinCategory(foodMeals);
        }

        static bool HasTraitNamed(Pawn p, string defName)
        {
            TraitDef t = DefDatabase<TraitDef>.GetNamedSilentFail(defName);
            return t != null && p.story.traits.HasTrait(t);
        }

        static bool Has(string text, string[] words)
        {
            for (int i = 0; i < words.Length; i++) if (text.Contains(words[i])) return true;
            return false;
        }

        static string Words(ThingDef d) { return (d.defName + " " + (d.label ?? "")).ToLowerInvariant(); }

        // A cooked meal of the kind people like, that spoils, and is not a sea dish or one of the mod's own.
        static bool IsMealDef(ThingDef d)
        {
            if (d == null || d.defName == null || d.category != ThingCategory.Item || d.ingestible == null || !d.IsIngestible) return false;
            if (Dishes.IsDish(d) || d.defName.StartsWith("OS_") || !d.ingestible.HumanEdible) return false;
            FoodPreferability p = d.ingestible.preferability;
            if (p != FoodPreferability.MealSimple && p != FoodPreferability.MealFine && p != FoodPreferability.MealLavish) return false;
            if (d.IsDrug || d.IsCorpse || d.IsMeat) return false;
            if (!InMeals(d)) return false;
            if (!d.HasComp(typeof(CompRottable))) return false;         // travel food that never spoils
            return !Has(Words(d), notMeal);
        }

        // VE's desserts, any mod's cooked cakes and sweets, and the mod's own matcha sweets and shaved ice.
        static bool IsDessertDef(ThingDef d)
        {
            if (d == null || d.defName == null || d.category != ThingCategory.Item) return false;
            if (d.defName == Building_SushiBar.SweetName || d.defName == Building_SushiBar.IceName) return true;
            if (Dishes.IsDish(d) || d.defName == Building_SushiBar.CakeName || d.defName.StartsWith("OS_")) return false;
            if (d.ingestible == null || !d.IsIngestible || !d.ingestible.HumanEdible) return false;
            if (d.IsCorpse || d.IsMeat || BarDrinks.Kind(d) != BarDrinks.None) return false;
            FoodPreferability p = d.ingestible.preferability;
            if (p == FoodPreferability.NeverForNutrition || p == FoodPreferability.RawBad || p == FoodPreferability.RawTasty || p == FoodPreferability.MealAwful) return false;
            CompProperties_Drug drug = d.GetCompProperties<CompProperties_Drug>();
            if (drug != null && (drug.chemical != null || drug.addictiveness > 0f)) return false;
            string w = Words(d);
            if (d.defName.StartsWith("VCE_") && w.Contains("dessert")) return true;
            bool cooked = d.HasComp(typeof(CompIngredients)) || InMeals(d);
            if (!cooked || Has(w, notSweet)) return false;
            if (Has(w, sweetWords)) return true;
            return d.ingestible.joyKind != null && d.ingestible.joyKind.defName != null && d.ingestible.joyKind.defName.ToLowerInvariant().Contains("confection");
        }

        public static bool IsMeal(ThingDef d) { if (d == null) return false; Ensure(); return meals.Contains(d) && !Dishes.IsDish(d); }
        public static bool IsDessert(ThingDef d) { if (d == null) return false; Ensure(); return desserts.Contains(d); }
        public static bool IsOwnSweet(ThingDef d) { return d != null && (d.defName == Building_SushiBar.SweetName || d.defName == Building_SushiBar.IceName); }

        // The taste a meal answers (Diners.StyleOf); -1 for anything that is not one of these meals.
        public static int MealStyle(ThingDef d)
        {
            if (d == null || Dishes.IsDish(d)) return -1;
            int st;
            if (styles.TryGetValue(d, out st)) return st;
            st = -1;
            try
            {
                if (IsMeal(d) || IsDessert(d))
                {
                    string w = Words(d);
                    st = IsDessert(d) ? Diners.Any : Has(w, grillWords) ? Diners.Grilled : Has(w, fryWords) ? Diners.Fried : Has(w, stewWords) ? Diners.Stew : Diners.Any;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a meal's style: " + e, 81232001); }
            styles[d] = st;
            return st;
        }

        public static string KindWord(ThingDef d)
        {
            if (IsDessert(d)) return "dessert";
            int st = Diners.StyleOf(d);
            return st == Diners.Any ? "home cooking" : Diners.TasteLabel(st);
        }

        // ---- diet rules
        static readonly Dictionary<long, bool> seen = new Dictionary<long, bool>();
        static int seenAt = -1;

        // Would this diner eat this plate without hating it? Remembered for a while: Serve asks it of every plate.
        public static bool WillEat(Pawn p, Thing t)
        {
            if (p == null || t == null) return true;
            int now = Find.TickManager == null ? 0 : Find.TickManager.TicksGame;
            if (seenAt < 0 || now - seenAt > 2500 || now < seenAt || seen.Count > 4000) { seen.Clear(); seenAt = now; }
            long key = ((long)p.thingIDNumber << 32) | (uint)t.thingIDNumber;
            bool ok;
            if (seen.TryGetValue(key, out ok)) return ok;
            ok = true;
            try { ok = Decide(p, t); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] diet rules at the bar: " + e, 81232002); ok = true; }
            seen[key] = ok;
            return ok;
        }

        static bool Decide(Pawn p, Thing t)
        {
            ThingDef d = t.def;
            if (d == null || d.ingestible == null) return true;            // the mod's own sweets: rice, matcha, ice
            if (p.RaceProps != null && !p.RaceProps.CanEverEat(d)) return false;
            CompDish cd = t.TryGetComp<CompDish>();
            if (Dishes.IsDish(d) && (cd == null || cd.fish != null) && MeatAverse(p)) return false;      // a sea dish is made of fish
            if (cd != null && cd.fish != null && Humanlike(cd.fish) && !Cannibal(p)) return false;     // human "surimi"
            if (p.RaceProps == null || !p.RaceProps.Humanlike || p.needs == null || p.needs.mood == null) return true;
            List<FoodUtility.ThoughtFromIngesting> thoughts = FoodUtility.ThoughtsFromIngesting(p, t, d);
            if (thoughts == null) return true;
            for (int i = 0; i < thoughts.Count; i++) if (Hated(thoughts[i].thought)) return false;
            return true;
        }

        // A bad memory, other than for raw food (sushi is a meal here) or a noble's rank (that is not a diet).
        static bool Hated(ThoughtDef th)
        {
            if (th == null || th.stages == null || th.stages.Count == 0 || th.stages[0] == null) return false;
            string n = th.defName ?? "";
            if (n.Contains("Raw") || n.Contains("Title")) return false;
            return th.stages[0].baseMoodEffect < 0f;
        }

        // Without a plate in hand: a reviewer writing ahead, a diner with a whim.
        public static bool WillEatDef(Pawn p, ThingDef d)
        {
            if (p == null || d == null) return true;
            try
            {
                if (d.ingestible != null && p.RaceProps != null && !p.RaceProps.CanEverEat(d)) return false;
                if (Dishes.IsDish(d) && MeatAverse(p)) return false;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] diet rules, asking ahead: " + e, 81232003); }
            return true;
        }

        public static ThingDef DietDef(Pawn p, ThingDef d) { return d != null && WillEatDef(p, d) ? d : null; }

        public static void DietPool(Pawn p, List<ThingDef> pool)
        {
            if (p == null || pool == null) return;
            try { pool.RemoveAll(delegate(ThingDef d) { return !WillEatDef(p, d); }); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] diet rules on a wish list: " + e, 81232004); }
        }

        static bool Humanlike(ThingDef food)
        {
            return food != null && food.ingestible != null && food.ingestible.sourceDef != null && food.ingestible.sourceDef.race != null && food.ingestible.sourceDef.race.Humanlike;
        }

        static bool Cannibal(Pawn p)
        {
            if (p.story != null && p.story.traits != null && HasTraitNamed(p, "Cannibal")) return true;
            if (!ModsConfig.IdeologyActive || p.Ideo == null) return false;
            List<Precept> ps = p.Ideo.PreceptsListForReading;
            for (int i = 0; i < ps.Count; i++)
            {
                string n = ps[i] == null || ps[i].def == null ? null : ps[i].def.defName;
                if (n != null && n.StartsWith("Cannibalism_") && !n.EndsWith("Abhorrent") && !n.EndsWith("Horrible") && !n.EndsWith("Disapproved")) return true;
            }
            return false;
        }

        // A creed that will not have meat, or a vegetarian or vegan trait from another mod.
        static bool MeatAverse(Pawn p)
        {
            if (p == null) return false;
            if (p.story != null && p.story.traits != null)
            {
                List<Trait> tr = p.story.traits.allTraits;
                for (int i = 0; tr != null && i < tr.Count; i++)
                {
                    string n = tr[i] == null || tr[i].def == null ? "" : tr[i].def.defName.ToLowerInvariant();
                    if (n.Contains("vegetarian") || n.Contains("vegan")) return true;
                }
            }
            if (!ModsConfig.IdeologyActive || p.Ideo == null) return false;
            List<Precept> ps = p.Ideo.PreceptsListForReading;
            for (int i = 0; i < ps.Count; i++)
            {
                string n = ps[i] == null || ps[i].def == null ? null : ps[i].def.defName;
                if (n == "MeatEating_Abhorrent" || n == "MeatEating_Horrible" || n == "MeatEating_Disapproved") return true;
            }
            return false;
        }
    }

    public partial class Building_SushiBar
    {
        // THE FULL MENU: the three groups on the menu, and what came of them
        public bool menuSea = true, menuMeals = true, menuDesserts = true;
        public int dessertsSold, dessertsMissed, dietAway;
        Dictionary<int, int> dietRefused = new Dictionary<int, int>();     // diners nothing in stock suits (not saved)

        static readonly string[] dietSaid = { "Not one thing on it I could eat.", "A fine counter. Nothing at it for me.", "Next time, something for people like me.", "I read it twice. Still nothing." };

        void ExposeMenu()
        {
            Scribe_Values.Look(ref menuSea, "menuSea", true);
            Scribe_Values.Look(ref menuMeals, "menuMeals", false);         // a bar from before keeps to its dishes until told
            Scribe_Values.Look(ref menuDesserts, "menuDesserts", false);
            Scribe_Values.Look(ref dessertsSold, "dessertsSold");
            Scribe_Values.Look(ref dessertsMissed, "dessertsMissed");
            Scribe_Values.Look(ref dietAway, "dietAway");
            if (Scribe.mode == LoadSaveMode.PostLoadInit && dietRefused == null) dietRefused = new Dictionary<int, int>();
        }

        // What the stock may hold, by the menu's switches (Stock).
        public bool OnTheMenu(ThingDef d)
        {
            if (d == null) return false;
            if (Dishes.IsDish(d)) return menuSea;
            return menuMeals && BarMenu.IsMeal(d);
        }

        // DIET RULES: the stock cut to what this diner would eat. Notes a diner whom nothing suits.
        List<Thing> DietStock(Pawn diner, List<Thing> stock)
        {
            if (diner == null || stock == null || stock.Count == 0) return stock;
            try
            {
                if (dietRefused == null) dietRefused = new Dictionary<int, int>();
                var ok = new List<Thing>(stock.Count);
                for (int i = 0; i < stock.Count; i++) if (BarMenu.WillEat(diner, stock[i])) ok.Add(stock[i]);
                int id = diner.thingIDNumber;
                if (ok.Count > 0) { dietRefused.Remove(id); return ok.Count == stock.Count ? stock : ok; }
                if (!DietRefused(diner))
                {
                    dietRefused[id] = Find.TickManager.TicksGame;
                    if (diner.Spawned && Spawned) MoteMaker.ThrowText(diner.DrawPos, Map, "Nothing here they can eat", new Color(1f, 0.75f, 0.5f), 3.5f);
                }
                return ok;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] diet rules in the stock: " + e, 81232010); return stock; }
        }

        // A note from an earlier visit (they were drafted off, or fled) is half a day old and does not count.
        public bool DietRefused(Pawn p)
        {
            int at;
            if (p == null || dietRefused == null || !dietRefused.TryGetValue(p.thingIDNumber, out at)) return false;
            if (Find.TickManager.TicksGame - at < 30000) return true;
            dietRefused.Remove(p.thingIDNumber);
            return false;
        }

        // A plate picked outside the cut stock (the pointed-at fish, the morning stew) stands only if it is in it.
        Thing DietKeep(Thing pick, List<Thing> stock) { return pick != null && stock != null && !stock.Contains(pick) ? null : pick; }

        bool DietOk(Pawn diner, Thing t) { return t == null || BarMenu.WillEat(diner, t); }

        // Walkout: one who left because nothing suited them. True if it was told here.
        bool DietWalkout(Pawn diner)
        {
            if (!DietRefused(diner)) return false;
            try
            {
                dietRefused.Remove(diner.thingIDNumber);
                walkouts++;
                dietAway++;
                if (BanquetOn) { banquetStars += 2.5f; banquetPlates++; }
                int weight = Critic.Is(diner) ? Critic.WeightOf(diner) : Rival.Is(diner) ? Rival.Weight : 1;
                if (Rival.Is(diner)) Rival.Done();
                Review(2.5f, diner.LabelShort + ": 2.5 stars. Nothing on the menu they could eat. \"" + dietSaid.RandomElement() + "\"", weight);
                if (weight > 1) Critic.Verdict(this, diner, 2.5f, null);
                try { Regulars.Reviewed(this, diner, 2.5f); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a regular with nothing to eat: " + e, 81232011); }
                if (Spawned && diner.Spawned) MoteMaker.ThrowText(diner.DrawPos, Map, "Nothing they could eat", new Color(1f, 0.6f, 0.45f), 3.5f);
                return true;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a diner with nothing to eat: " + e, 81232012); return true; }
        }

        // ---- after the plate: what a meal that is not a sea dish is worth, then dessert
        void Dessert(Pawn diner, ThingDef def, int purse, bool feast, bool rival, ref float stars, ref float price, ref float tip, ref string why)
        {
            if (diner == null || def == null) return;
            if (!Dishes.IsDish(def) && def.ingestible != null)
            {
                float lift = def.defName.Contains("Gourmet") ? 0.75f : def.ingestible.preferability == FoodPreferability.MealLavish ? 0.5f : def.ingestible.preferability == FoodPreferability.MealFine ? 0.25f : 0f;
                if (lift > 0f) stars = Mathf.Min(5f, stars + lift);
            }
            if (!menuDesserts || feast || rival || BarMenu.IsDessert(def)) return;
            if (why != null && (why.Contains("shaved ice") || why.Contains("matcha sweet") || why.Contains("slice of the cake") || why.Contains("and a sweet"))) return;
            bool couple = Couple(diner), occasion = Occasion(diner, why);
            float chance = purse <= Diners.Pauper ? 0.1f : purse == Diners.Ordinary ? 0.25f : purse == Diners.Wealthy ? 0.45f : 0.65f;
            if (couple) chance += 0.2f;
            if (occasion) chance += 0.3f;
            if (stars < 2.5f) chance *= 0.5f;
            if (!Rand.Chance(Mathf.Min(0.9f, chance))) return;
            Thing sweet = PickDessert(diner, purse);
            if (sweet == null) { dessertsMissed++; why += ", and asked after dessert, but there was none"; return; }
            float worth = sweet.MarketValue;
            price += worth * (1.1f + 0.9f * reputation / 100f) * PriceNow * Diners.PriceFactor(purse);
            bool fine = worth >= 25f || sweet.def.defName.Contains("Lavish") || sweet.def.defName.Contains("Gourmet");
            stars = Mathf.Min(5f, stars + (fine ? 0.5f : 0.25f));
            tip += occasion ? 0.1f : 0.05f;
            ThingDef sd = sweet.def;
            UseNote(sweet);
            Thing one = sweet.stackCount > 1 ? sweet.SplitOff(1) : sweet;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            dessertsSold++;
            try
            {
                if (sd.ingestible != null)
                {
                    if (diner.needs != null && diner.needs.food != null) diner.needs.food.CurLevel += sd.GetStatValueAbstract(StatDefOf.Nutrition);
                    BarDrinks.Enjoy(diner, sd);
                    if (sd.ingestible.tasteThought != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(sd.ingestible.tasteThought);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] eating dessert: " + e, 81232020); }
            why += ", and " + Find.ActiveLanguageWorker.WithIndefiniteArticle(sd.label) + " for dessert" + (couple ? ", shared" : occasion ? ", for the occasion" : "");
            if (diner.Spawned) MoteMaker.ThrowText(diner.DrawPos, Map, "Dessert: " + sd.label, new Color(1f, 0.85f, 0.9f), 3.5f);
        }

        // The dessert for this diner from the stock ring: the mod's own sweets only when there is nothing else.
        Thing PickDessert(Pawn diner, int purse)
        {
            if (!Spawned) return null;
            var found = new List<Thing>();
            var own = new List<Thing>();
            Map map = Map;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(Position, StockRadius, true))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int i = 0; i < here.Count; i++)
                {
                    Thing t = here[i];
                    if (t == null || !BarMenu.IsDessert(t.def) || t.IsForbidden(Faction.OfPlayer) || offMenu.Contains(t.def) || !BarMenu.WillEat(diner, t)) continue;
                    if (BarMenu.IsOwnSweet(t.def)) own.Add(t); else found.Add(t);
                }
            }
            List<Thing> from = found.Count > 0 ? found : own;
            if (from.Count == 0) return null;
            if (purse == Diners.Pauper || purse >= Diners.Wealthy)
            {
                Thing pick = null;
                for (int i = 0; i < from.Count; i++)
                    if (pick == null || (purse == Diners.Pauper ? from[i].MarketValue < pick.MarketValue : from[i].MarketValue > pick.MarketValue)) pick = from[i];
                return pick;
            }
            return from.RandomElement();
        }

        bool Couple(Pawn diner)
        {
            try
            {
                Pawn half = Regulars.OtherHalf(diner);
                if (half != null && half.Spawned && half.Map == Map) return true;
                Pawn love = LovePartnerRelationUtility.ExistingLovePartner(diner, false);
                return love != null && seats.Contains(love);
            }
            catch (Exception) { return false; }
        }

        bool Occasion(Pawn diner, string why)
        {
            if (WeddingNow || FestivalNow || AnniversaryOn) return true;
            BarWorld w = BarWorld.Get;
            if (w != null && w.birthday == diner) return true;
            return why != null && (why.Contains("birthday") || why.Contains("anniversary"));
        }
    }

    public partial class JobDriver_DineAtBar
    {
        // DIET RULES: nothing in stock suits them yet. They wait for something that will, up to three quarters of
        // their patience, looking again every little while. False once it is time to go.
        bool DietHold(Building_SushiBar bar)
        {
            try
            {
                if (bar == null || !bar.DietRefused(pawn)) return false;
                if (waited >= bar.PatienceAt(pawn.Position) * 3 / 4) return false;
                serving = Mathf.Max(0, serving - 250);
                return true;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a diner waiting for something they can eat: " + e, 81232030); return false; }
        }
    }

    public partial class Dialog_BarMenu
    {
        // THE FULL MENU: the three groups, and the meals and desserts in reach (or struck off) to strike off or put back.
        void MenuCourses(Listing_Standard l)
        {
            MenuHead(l, "Courses");
            l.CheckboxLabeled("Sushi and sea dishes", ref bar.menuSea, "The bar's own dishes and sushi. Single dishes are struck off in the list below.");
            l.CheckboxLabeled("Other meals", ref bar.menuMeals, "Simple, fine and lavish meals, grills, soups and bakes kept in the stock ring. Not paste, packs or pemmican.");
            var count = new Dictionary<ThingDef, int>();
            if (bar.Spawned)
            {
                Map map = bar.Map;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(bar.Position, Building_SushiBar.StockRadius, true))
                {
                    if (!c.InBounds(map)) continue;
                    List<Thing> here = c.GetThingList(map);
                    for (int i = 0; i < here.Count; i++)
                    {
                        Thing t = here[i];
                        if (t == null || t.IsForbidden(Faction.OfPlayer) || (!BarMenu.IsMeal(t.def) && !BarMenu.IsDessert(t.def))) continue;
                        int n; count.TryGetValue(t.def, out n); count[t.def] = n + t.stackCount;
                    }
                }
            }
            if (bar.menuMeals) CourseRows(l, BarMenu.Meals, count);
            l.CheckboxLabeled("Desserts after the plate", ref bar.menuDesserts, "After the plate a diner may order dessert from the stock ring: more often the rich, couples, and on an occasion. A little more on the bill, the tip and the review.");
            if (bar.menuDesserts) CourseRows(l, BarMenu.Desserts, count);
            l.Label("Desserts served: " + bar.dessertsSold + ". Wanted, none in reach: " + bar.dessertsMissed + ". Left with nothing they could eat: " + bar.dietAway + ".");
        }

        void CourseRows(Listing_Standard l, List<ThingDef> defs, Dictionary<ThingDef, int> count)
        {
            int shown = 0, hidden = 0;
            for (int i = 0; i < defs.Count; i++)
            {
                ThingDef d = defs[i];
                bool was = !bar.offMenu.Contains(d), on = was;
                int n; count.TryGetValue(d, out n);
                if (n <= 0 && on) { hidden++; continue; }
                Rect row = l.GetRect(24f);
                BarStyle.Stripe(row, shown++);
                BarStyle.Line(new Rect(row.x + 20f, row.y + 7f, 10f, 10f), BarStyle.TasteColour(Diners.StyleOf(d)));
                Rect tick = new Rect(row.x + 36f, row.y, row.width - 36f, 24f);
                Color rowWas = GUI.color;
                GUI.color = !on ? new Color(0.55f, 0.55f, 0.58f) : BarStyle.Cream;
                Widgets.CheckboxLabeled(tick, d.LabelCap + "  (" + BarMenu.KindWord(d) + ")  x" + n, ref on);
                GUI.color = rowWas;
                if (!d.description.NullOrEmpty()) TooltipHandler.TipRegion(tick, d.description);
                if (on != was) { if (on) bar.offMenu.Remove(d); else bar.offMenu.Add(d); }
            }
            if (hidden > 0) l.Label("      " + hidden + " more kinds are listed when some are in reach.");
        }
    }
}
