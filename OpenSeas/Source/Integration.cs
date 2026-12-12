// VANILLA EXPANDED, AS ONE KITCHEN. Every part of this is soft: a mod that is not loaded is simply not there.
//
//  - VE SUSHI'S TRAYS ARE BAR DISHES (Sushi): simple, fine, lavish and gourmet sushi and deep-fried sushi are given a
//    quality and the Open Seas dish comp at startup, so the fish that went into them judges them (Dishes.Judge), the
//    bar stocks and sells them, they have a style (Diners.StyleOf: gourmet is grand, deep-fried is fried, the rest
//    raw), reviewers can ask for them, and a fine one can be given a name.
//  - ONE KITCHEN (CrossBenches): VE Sushi's prep table makes the bar's dishes, and the sushi counter makes VE Sushi's.
//  - ONE LARDER (Twins): VE's wasabi, soybeans and soy sauce, and VE Brewing's tea leaves, go wherever Open Seas'
//    own do, and the other way round, in every recipe.
//  - DRINKS HAVE QUALITY (DrinkQuality): every drink the bar pours is given a quality. From a bench, the brewer's
//    skill sets it; from a Brewing Expanded cask, barrel, drum or still, the time it is left to age sets it (the
//    casks are patched in Patches/VanillaExpanded.xml to age by quality, the way the ambrandy distillery does).
//  - THE BAR POURS EVERYTHING (BarDrinks): sake, spirits, beer, cocktails, tea, coffee and soft drinks, whatever is
//    in the stock ring. Each diner has a taste for each kind; the drink's quality, a good pairing with the plate,
//    and a diner's favourite each lift the review.
//  - EVERY MEAL HAS QUALITY (MealQuality): not only the bar's dishes. Simple, fine, lavish, survival and paste
//    meals, and any mod's (a meal by its food type or its FoodMeals category), are given a quality the way the
//    sushi trays are: the cook's skill sets it, at any stove. Nothing else about a plain meal changes.
//
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    [StaticConstructorOnStartup]
    public static class VEIntegration
    {
        public static readonly string[] SushiTrays = { "VCE_Sushi_Simple", "VCE_Sushi_Fine", "VCE_Sushi_Lavish", "VCE_Sushi_Gourmet", "VCE_DeepFriedSushi" };
        public const string VEPrepTable = "VCE_SushiPrepTable";
        public const string Counter = "OS_SushiCounter";

        // Open Seas' own, and what Vanilla Expanded calls the same thing
        static readonly string[][] twins =
        {
            new[] { "OS_WasabiRoot", "VCE_RawWasabi" },
            new[] { "OS_Soybeans", "VCE_RawSoybean" },
            new[] { "OS_SoySauce", "VCE_SoySauce" },
            new[] { "OS_TeaLeaves", "VBE_RawTea" },
        };

        public static bool SushiActive { get { return DefDatabase<ThingDef>.GetNamedSilentFail("VCE_Sushi_Simple") != null; } }

        static VEIntegration()
        {
            var notes = new List<string>();
            try { Sushi(notes); } catch (Exception e) { Log.Error("[Open Seas] VE Sushi's trays as dishes: " + e); }
            try { CrossBenches(notes); } catch (Exception e) { Log.Error("[Open Seas] one kitchen with VE Sushi: " + e); }
            try { Twins(notes); } catch (Exception e) { Log.Error("[Open Seas] one larder with Vanilla Expanded: " + e); }
            try { DrinkQuality(notes); } catch (Exception e) { Log.Error("[Open Seas] quality on drinks: " + e); }
            try { MealQuality(notes); } catch (Exception e) { Log.Error("[Open Seas] quality on meals: " + e); }
            if (notes.Count > 0) Log.Message("[Open Seas] Vanilla Expanded: " + string.Join("; ", notes.ToArray()) + ".");
        }

        public static void AddQuality(ThingDef d)
        {
            if (d == null || d.HasComp(typeof(CompQuality))) return;
            if (d.comps == null) d.comps = new List<CompProperties>();
            d.comps.Add(new CompProperties { compClass = typeof(CompQuality) });
        }

        // Whatever makes it must say whose skill decides its quality, or the game complains.
        static void SkillFor(ThingDef d)
        {
            foreach (RecipeDef r in DefDatabase<RecipeDef>.AllDefsListForReading)
            {
                if (r == null || r.products == null || r.workSkill != null) continue;
                for (int i = 0; i < r.products.Count; i++)
                    if (r.products[i] != null && r.products[i].thingDef == d) { r.workSkill = SkillDefOf.Cooking; break; }
            }
        }

        static void Sushi(List<string> notes)
        {
            int n = 0;
            for (int i = 0; i < SushiTrays.Length; i++)
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(SushiTrays[i]);
                if (d == null) continue;
                AddQuality(d);
                if (!d.HasComp(typeof(CompDish))) d.comps.Add(new CompProperties_Dish());
                SkillFor(d);
                n++;
            }
            if (n > 0) notes.Add(n + " VE Sushi trays are bar dishes");
        }

        static readonly FieldInfo recipesCache = AccessTools.Field(typeof(ThingDef), "allRecipesCached");

        static void CrossBenches(List<string> notes)
        {
            ThingDef ve = DefDatabase<ThingDef>.GetNamedSilentFail(VEPrepTable), os = DefDatabase<ThingDef>.GetNamedSilentFail(Counter);
            if (ve == null || os == null) return;
            int n = 0;
            foreach (RecipeDef r in DefDatabase<RecipeDef>.AllDefsListForReading)
            {
                if (r == null || r.recipeUsers == null) continue;
                bool atVe = r.recipeUsers.Contains(ve), atOs = r.recipeUsers.Contains(os);
                if (atVe == atOs) continue;
                r.recipeUsers.Add(atVe ? os : ve);
                n++;
            }
            if (recipesCache != null) { recipesCache.SetValue(ve, null); recipesCache.SetValue(os, null); }
            if (n > 0) notes.Add(n + " recipes shared between the sushi counter and VE Sushi's prep table");
        }

        static void Allow(ThingFilter f, ThingDef a, ThingDef b)
        {
            if (f == null) return;
            if (f.Allows(a) && !f.Allows(b)) f.SetAllow(b, true);
            else if (f.Allows(b) && !f.Allows(a)) f.SetAllow(a, true);
        }

        static void Twins(List<string> notes)
        {
            int n = 0;
            for (int t = 0; t < twins.Length; t++)
            {
                ThingDef a = DefDatabase<ThingDef>.GetNamedSilentFail(twins[t][0]), b = DefDatabase<ThingDef>.GetNamedSilentFail(twins[t][1]);
                if (a == null || b == null) continue;
                n++;
                foreach (RecipeDef r in DefDatabase<RecipeDef>.AllDefsListForReading)
                {
                    if (r == null) continue;
                    if (r.ingredients != null)
                        for (int i = 0; i < r.ingredients.Count; i++) if (r.ingredients[i] != null) Allow(r.ingredients[i].filter, a, b);
                    Allow(r.fixedIngredientFilter, a, b);
                    Allow(r.defaultIngredientFilter, a, b);
                }
            }
            if (n > 0) notes.Add(n + " ingredients shared with Vanilla Expanded's");
        }

        static void DrinkQuality(List<string> notes)
        {
            int n = 0;
            List<ThingDef> all = BarDrinks.All;
            for (int i = 0; i < all.Count; i++)
            {
                ThingDef d = all[i];
                if (d.defName == "Beer") continue;          // the game's fermenting barrel knows nothing of quality
                AddQuality(d);
                SkillFor(d);
                n++;
            }
            if (n > 0) notes.Add(n + " drinks have a quality");
        }

        public static bool IsMeal(ThingDef d)
        {
            if (d == null || d.ingestible == null || d.category != ThingCategory.Item || d.IsCorpse) return false;
            if ((d.ingestible.foodType & FoodTypeFlags.Meal) != 0) return true;
            return BarDrinks.InCategory(d, "FoodMeals");
        }

        static void MealQuality(List<string> notes)
        {
            var meals = new HashSet<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (!IsMeal(d)) continue;
                AddQuality(d);
                meals.Add(d);
            }
            // whatever cooks one must say whose skill decides its quality (as SkillFor, all in one pass)
            foreach (RecipeDef r in DefDatabase<RecipeDef>.AllDefsListForReading)
            {
                if (r == null || r.products == null || r.workSkill != null) continue;
                for (int i = 0; i < r.products.Count; i++)
                    if (r.products[i] != null && meals.Contains(r.products[i].thingDef)) { r.workSkill = SkillDefOf.Cooking; break; }
            }
            if (meals.Count > 0) notes.Add(meals.Count + " kinds of meal have a quality");
        }

        // Condiments for the side of a raw dish, when the bar has no set of its own: VE's wasabi paste, then its soy sauce.
        public static readonly string[] SideFallbacks = { "VCE_WasabiPaste", "VCE_SoySauce", "OS_SoySauce" };
        // Tea for the pot, when there is no pot of the bar's own
        public static readonly string[] TeaFallbacks = { "VBE_GreenTea", "VBE_Tea", "VBE_BlackTea" };
    }

    // What the bar pours.
    public static class BarDrinks
    {
        public const int None = -1, Sake = 0, Spirit = 1, Beer = 2, Cocktail = 3, Tea = 4, Coffee = 5, Soft = 6, Count = 7;
        public static readonly string[] Plural = { "sake", "spirits", "beer", "cocktails", "tea", "coffee", "soft drinks" };
        static readonly string[] cup = { "a cup of", "a glass of", "a mug of", "", "a pot of", "a cup of", "a glass of" };

        static Dictionary<ThingDef, int> kinds;
        static List<ThingDef> all;

        public static List<ThingDef> All { get { Ensure(); return all; } }

        public static int Kind(ThingDef d)
        {
            if (d == null) return None;
            Ensure();
            int k;
            return kinds.TryGetValue(d, out k) ? k : None;
        }

        public static bool Present(int kind)
        {
            Ensure();
            for (int i = 0; i < all.Count; i++) if (kinds[all[i]] == kind) return true;
            return false;
        }

        public static bool InCategory(ThingDef d, string cat)
        {
            if (d.thingCategories == null) return false;
            for (int i = 0; i < d.thingCategories.Count; i++) if (d.thingCategories[i] != null && d.thingCategories[i].defName == cat) return true;
            return false;
        }

        static int Classify(ThingDef d)
        {
            string n = d.defName;
            if (n == "OS_Sake") return Sake;
            if (n == "Beer" || n == PitBrewery.BestDef) return Beer;        // round 1527: the drowned best pours as beer
            if (!n.StartsWith("VBE_")) return None;
            if (d.category != ThingCategory.Item || d.ingestible == null) return None;
            string l = n.ToLowerInvariant();
            if (l.Contains("must") || l.Contains("mash") || l.Contains("mush") || l.Contains("syrup") || l.StartsWith("vbe_raw")) return None;
            if (l.Contains("cocktail")) return Cocktail;
            if (l.Contains("coffee") || l.Contains("yuenyeung") || l.Contains("latte") || l.Contains("mocha")) return Coffee;
            if (l.Contains("tea") || l.Contains("chai") || l.Contains("kombucha")) return Tea;
            if (l.Contains("soda") || l.Contains("juice") || l.Contains("energydrink") || l.Contains("lemonade")) return Soft;
            if (l.Contains("whiskey") || l.Contains("gin") || l.Contains("tequila") || l.Contains("vodka") || l.Contains("ambrandy") || l.Contains("cider")) return Spirit;
            if (InCategory(d, "VBE_DrinksSimpleSpirits") || InCategory(d, "VBE_DrinksLuxurySpirits")) return Spirit;
            if (InCategory(d, "VBE_DrinksNonAlcoholic")) return Soft;
            return None;
        }

        static void Ensure()
        {
            if (kinds != null) return;
            kinds = new Dictionary<ThingDef, int>();
            all = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (d == null || d.defName == null) continue;
                int k = None;
                try { k = Classify(d); } catch (Exception) { }
                if (k == None) continue;
                kinds[d] = k;
                all.Add(d);
            }
        }

        public static bool Alcoholic(int kind) { return kind == Sake || kind == Spirit || kind == Beer || kind == Cocktail; }

        // A diner's taste for a kind of drink: -1 (will not have it if there is anything else) to +1 (their favourite).
        // The same for them every visit.
        public static float Taste(Pawn p, int kind)
        {
            if (p == null || kind < 0) return 0f;
            int h = unchecked(p.thingIDNumber * 7919 + kind * 104729 + 31);
            h = (h ^ (h >> 7)) & 0x7FFFFFFF;
            return ((h % 5) - 2) / 2f;
        }

        public static int Favourite(Pawn p)
        {
            int best = None; float b = -9f;
            for (int k = 0; k < Count; k++) { if (!Present(k)) continue; float t = Taste(p, k); if (t > b) { b = t; best = k; } }
            return best;
        }

        // Children, teetotallers and the faithful whose creed forbids it are not poured alcohol; nobody is poured a
        // drug their creed forbids.
        public static bool WillDrink(Pawn p, ThingDef d)
        {
            if (p == null || d == null) return false;
            int kind = Kind(d);
            if (Alcoholic(kind))
            {
                if (p.ageTracker != null && p.ageTracker.AgeBiologicalYears < 18) return false;
                try
                {
                    TraitDef desire = DefDatabase<TraitDef>.GetNamedSilentFail("DrugDesire");
                    if (desire != null && p.story != null && p.story.traits != null && p.story.traits.DegreeOfTrait(desire) < 0) return false;
                }
                catch (Exception) { }
            }
            if (d.IsNonMedicalDrug && ModsConfig.IdeologyActive && p.Ideo != null)
            {
                try
                {
                    if (!IdeoUtility.DoerWillingToDo(HistoryEventDefOf.IngestedDrug, p)) return false;
                    if (Alcoholic(kind) && !IdeoUtility.DoerWillingToDo(HistoryEventDefOf.IngestedRecreationalDrug, p)) return false;
                }
                catch (Exception) { }
            }
            return true;
        }

        // What it goes with. style: Diners.Raw, Fried, Grilled, Stew, Grand.
        public static bool Pairs(int style, int kind)
        {
            switch (style)
            {
                case Diners.Raw: return kind == Sake || kind == Tea;
                case Diners.Fried: return kind == Beer || kind == Soft;
                case Diners.Grilled: return kind == Spirit || kind == Beer;
                case Diners.Stew: return kind == Beer || kind == Tea || kind == Sake;
                case Diners.Grand: return kind == Sake || kind == Cocktail || kind == Spirit;
            }
            return false;
        }

        static readonly float[] qualityStars = { -0.75f, -0.4f, 0f, 0.25f, 0.5f, 0.85f, 1.25f };

        // What its quality does to the review.
        public static float QualityStars(Thing t)
        {
            QualityCategory q;
            if (t == null || !t.TryGetQuality(out q)) return 0f;
            return qualityStars[Mathf.Clamp((int)q, 0, 6)];
        }

        // ", with a glass of excellent gin"
        public static string Said(Thing t)
        {
            if (t == null) return "";
            if (t.def.defName == PitBrewery.BestDef) return "with a mug of the drowned best, rolled up out of a brewery cellar below the cesspit, and the story of how it came up";        // round 1527
            int k = Kind(t.def);
            QualityCategory q;
            string qs = t.TryGetQuality(out q) && q != QualityCategory.Normal ? q.GetLabel() + " " : "";
            string c = k >= 0 && k < cup.Length ? cup[k] : "a glass of";
            return "with " + (c.Length == 0 ? Find.ActiveLanguageWorker.WithIndefiniteArticle(qs + t.def.label) : c + " " + qs + t.def.label);
        }

        // The pick: the best drink in the stock ring for this diner, by their taste, its quality, the plate it goes
        // with and their purse. null if there is nothing they would have.
        public static Thing Pick(Building_SushiBar bar, Pawn diner, int style, int purse)
        {
            if (bar == null || !bar.Spawned || !bar.pourSake) return null;
            Thing best = null;
            float b = -99f;
            Map map = bar.Map;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(bar.Position, Building_SushiBar.StockRadius, true))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int i = 0; i < here.Count; i++)
                {
                    Thing t = here[i];
                    int k = t == null ? None : Kind(t.def);
                    if (k == None || t.IsForbidden(Faction.OfPlayer) || bar.DrinkOff(k) || !WillDrink(diner, t.def)) continue;
                    float s = Taste(diner, k) + QualityStars(t) * 0.6f + (Pairs(style, k) ? 0.6f : 0f) + Rand.Range(0f, 0.5f);
                    float worth = t.MarketValue;
                    if (purse == Diners.Pauper) s -= worth / 15f;
                    else if (purse == Diners.Magnate) s += worth / 40f;
                    if (s > b) { b = s; best = t; }
                }
            }
            return best;
        }

        // The diner drinks it: the joy of it, as if they had drunk it at home.
        public static void Enjoy(Pawn diner, ThingDef d)
        {
            if (diner == null || d == null || d.ingestible == null || diner.needs == null || diner.needs.joy == null) return;
            if (d.ingestible.joy > 0f && d.ingestible.joyKind != null) diner.needs.joy.GainJoy(d.ingestible.joy, d.ingestible.joyKind);
        }
    }
}
