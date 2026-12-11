// BANK AND IMAGINE (Part 8, the cesspit: the user's first brief, items 11 and 12).
//
//  - BANK. Once the pit sushi bar is open and one has been built, a cook called Bank comes to the cesspit's beach and
//    joins the colony (a letter). Bank is quiet, a very good cook, and sees things in fish that nobody else does.
//  - IMAGINE. Bank's own button: pick the corpse of one of the cesspit's creatures (fish or not) on the same map,
//    within ten cells, and Bank imagines what it could become. Five days before Bank can do it again.
//  - IMAGINED DISHES. Every cesspit creature has three dishes, made at startup (OS_PitDish_<tier>_<creature>). The
//    first time a kind of creature is imagined its first dish appears; imagining the same kind again gives its second,
//    then its third, each better than the last. The pit sushi counter has three bills, one per tier (Defs/Cesspit.xml,
//    OS_PitDish_Make_1 to 3), hidden until something has been imagined at that tier; each takes only the creatures
//    imagined that far, and whichever creature the cook takes decides the dish (Swap, from Cooking.MakeProducts_Post).
//    A new bill is needed to take a creature imagined after the bill was made.
//
// Checkpoints (the first imagining opens five plant recipes; every three dishes, a general dish) come next.
//  - RECIPE CARDS (round 607, FromCard): an old card found on the drowned kitchen's shelves (PitKitchen) teaches the
//    counter one creature's next dish, as an imagining would, without Bank and without touching Bank's five days.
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
    public class PitImagine : GameComponent
    {
        public const int Cooldown = 300000;         // five days
        public const float Reach = 10f;
        public const string PlantPrefix = "OS_PitPlant_Make_", GeneralPrefix = "OS_PitGeneral_Make_";
        public const string RecipePrefix = "OS_PitDish_Make_", PatternPrefix = "OS_PitDish_Pattern_", DishPrefix = "OS_PitDish_";
        // The patterns' names end in a word, not a digit (the game will not have a ThingDef name end in a digit); a
        // save made when they were OS_PitDish_Pattern_1 to _3 is read with the new names (Renamed, on BackCompatibility).
        static readonly string[] tierWords = { "", "One", "Two", "Three" };
        public static string PatternName(int tier) { return PatternPrefix + tierWords[tier]; }
        public static int PatternTier(string defName)
        {
            if (defName == null || !defName.StartsWith(PatternPrefix)) return -1;
            return Array.IndexOf(tierWords, defName.Substring(PatternPrefix.Length));
        }
        public static void Renamed(ref string __result, string defName)
        {
            if (defName == null || !defName.StartsWith(PatternPrefix)) return;
            int k;
            if (int.TryParse(defName.Substring(PatternPrefix.Length), out k) && k >= 1 && k <= 3) __result = PatternName(k);
        }
        public static void PatchRenames(Harmony h)
        {
            try
            {
                foreach (MethodInfo m in typeof(BackCompatibility).GetMethods(BindingFlags.Public | BindingFlags.Static))
                    if (m.Name == "BackCompatibleDefName" && m.ReturnType == typeof(string) && Array.Exists(m.GetParameters(), p => p.Name == "defName"))
                        h.Patch(m, null, new HarmonyMethod(typeof(PitImagine), "Renamed"));
            }
            catch (Exception e) { Log.Warning("[Open Seas] imagined dishes, old pattern names: " + e.Message); }
        }


        public Pawn bank;
        public bool bankCame;
        public int readyAt;
        public Dictionary<string, int> imagined = new Dictionary<string, int>();

        public PitImagine(Game g) { }
        public static PitImagine Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitImagine>(); } }

        public override void ExposeData()
        {
            Scribe_References.Look(ref bank, "osBank");
            Scribe_Values.Look(ref bankCame, "osBankCame", false);
            Scribe_Values.Look(ref readyAt, "osBankReadyAt", 0);
            Scribe_Collections.Look(ref imagined, "osImagined", LookMode.Value, LookMode.Value);
            if (imagined == null) imagined = new Dictionary<string, int>();
        }

        public override void FinalizeInit() { Refill(); }

        public int TierOf(string fish) { int n; return fish != null && imagined.TryGetValue(fish, out n) ? n : 0; }

        public int Dishes()
        {
            int n = 0;
            foreach (KeyValuePair<string, int> kv in imagined) n += kv.Value;
            return n;
        }

        public bool AnyAt(int tier)
        {
            foreach (KeyValuePair<string, int> kv in imagined) if (kv.Value >= tier) return true;
            return false;
        }

        public override void GameComponentTick()
        {
            if (bankCame || Find.TickManager.TicksGame % 2500 != 1777) return;
            try { if (PitBar.Unlocked && BarBuilt()) Arrive(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Bank's coming: " + e, 81223960); }
        }

        static bool BarBuilt()
        {
            ThingDef bar = DefDatabase<ThingDef>.GetNamedSilentFail(PitBar.BarDef);
            if (bar == null) return false;
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++) if (maps[i].listerThings.ThingsOfDef(bar).Count > 0) return true;
            return false;
        }

        // ---------------------------------------------------------------- Bank
        void Arrive()
        {
            Map map = CesspitDiving.Surface() ?? Find.AnyPlayerHomeMap;
            if (map == null) return;
            Pawn p = PawnGenerator.GeneratePawn(PawnKindDefOf.Colonist, Faction.OfPlayer);
            p.Name = new NameTriple("Bank", "Bank", "Tidewell");
            try
            {
                SkillRecord cook = p.skills == null ? null : p.skills.GetSkill(SkillDefOf.Cooking);
                if (cook != null) { cook.Level = Mathf.Max(cook.Level, 14); cook.passion = Passion.Major; }
            }
            catch (Exception) { }
            IntVec3 at;
            if (!CellFinder.TryFindRandomEdgeCellWith(delegate(IntVec3 c) { return c.Standable(map) && !c.Fogged(map); }, map, CellFinder.EdgeRoadChance_Neutral, out at))
                at = CellFinder.RandomClosewalkCellNear(map.Center, map, 8);
            GenSpawn.Spawn(p, at, map);
            bank = p;
            bankCame = true;
            Find.LetterStack.ReceiveLetter("Bank",
                "Someone has walked up the cesspit's beach with a knife roll and nothing else, and asked for the pit sushi bar.\n\n"
                + "Bank does not say much. Bank looks at the cesspit's fish for a long time, and then says what they could be, and is right. Bank has joined the colony.\n\n"
                + "IMAGINE: Bank's own button. Bring up the body of one of the cesspit's creatures, fish or not, and have Bank imagine it (within " + Reach.ToString("0") + " cells). Each kind gives a dish for the pit sushi counter the first time, a better one the second, and its best the third. Bank needs five days between imaginings.",
                LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        public string NotNow(Pawn p)
        {
            if (p.Dead || p.Downed || !p.Spawned) return "Bank is in no state to imagine anything.";
            if (p.InMentalState) return "Bank is not in their right mind.";
            int now = Find.TickManager.TicksGame;
            if (now < readyAt) return "Bank needs time: " + (readyAt - now).ToStringTicksToPeriod() + " more.";
            return null;
        }

        public static bool Imaginable(Thing t)
        {
            Corpse c = t as Corpse;
            FishPawn f = c == null ? null : c.InnerPawn as FishPawn;
            return f != null && f.Fish != null && CesspitFish.IsPitFish(f.Fish);
        }

        public void Imagine(Pawn by, Corpse c)
        {
            FishPawn f = c == null ? null : c.InnerPawn as FishPawn;
            if (f == null || f.Fish == null) return;
            if (!by.Position.InHorDistOf(c.PositionHeld, Reach) || c.MapHeld != by.Map)
            {
                Messages.Message("Bank needs to be closer to it (within " + Reach.ToString("0") + " cells).", c, MessageTypeDefOf.RejectInput, false);
                return;
            }
            ThingDef fish = f.Fish;
            int had = TierOf(fish.defName);
            if (had >= 3)
            {
                Messages.Message("Bank has imagined everything there is in a " + fish.label + " already.", c, MessageTypeDefOf.RejectInput, false);
                return;
            }
            int tier = had + 1;
            imagined[fish.defName] = tier;
            readyAt = Find.TickManager.TicksGame + Cooldown;
            Allow(fish, tier);
            ThingDef dish = PitDishes.DishOf(fish, tier);
            MoteMaker.ThrowText(by.DrawPos, by.Map, "imagining...", new Color(0.85f, 0.8f, 1f), 4f);
            string what = dish == null ? "a dish" : dish.label;
            Find.LetterStack.ReceiveLetter("Bank imagined: " + what,
                "Bank looked at the " + fish.label + " for a long time, turned it over, and then said what it could be: " + what + ".\n\n"
                + (dish == null ? "" : dish.description + "\n\n")
                + "The pit sushi counter can now cook it: \"" + PitDishes.BillLabel(tier) + "\", with " + fish.label + " as the creature. "
                + (tier < 3 ? "Imagined again, a " + fish.label + " will give " + (tier == 1 ? "a better dish" : "its best") + "." : "That is the best a " + fish.label + " can be.")
                + "\n\nDishes imagined: " + Dishes() + ". Bank can imagine again in five days.",
                LetterDefOf.PositiveEvent, new LookTargets(by));
            try { Checkpoints(Dishes(), by); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the imagining checkpoints: " + e, 81223965); }
        }

        // RECIPE CARDS (round 607, PitKitchen): an old card from the drowned kitchen teaches the counter the next dish of a
        // creature, as if Bank had imagined it, without Bank and without waiting. The creature is one the colony has seen
        // (the Pit Log), one of those imagined least; failing that, any creature of the cesspit.
        // (round 634: from, what the card was and where it was found, for cards found elsewhere than the drowned kitchen)
        // A DISH THAT DOES NOT EXIST (round 1376). One card in six, while Bank is waiting out the five days, is for a dish
        // nobody can make: a creature drawn on it that has never been seen and a method that cannot be done. Bank reads
        // it, is upset by it (OS_PitThought_ImpossibleRecipe), and goes straight back to the fish to make up for it: the
        // next imagining is free (readyAt is now). Returns a pit fish so the callers treat the card as read.
        public const string ImpossibleThought = "OS_PitThought_ImpossibleRecipe";
        ThingDef Impossible(Pawn by)
        {
            if (bank == null || bank.Dead || bank.Destroyed || Find.TickManager.TicksGame >= readyAt || !Rand.Chance(1f / 6f)) return null;
            ThingDef any = null;
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                if (CesspitFish.IsPitFish(d)) { any = d; break; }
            if (any == null) return null;
            readyAt = Find.TickManager.TicksGame;
            PitThoughts.Give(bank, ImpossibleThought);
            Find.LetterStack.ReceiveLetter("A recipe for nothing",
                (by != null ? by.LabelShort : "Someone") + " brought Bank an old recipe card. It is in the same faded brown ink as the others, but the creature drawn on it is nothing the cesspit has ever shown anyone, and the method says to fold it twice through itself and serve it before it was caught.\n\n"
                + "Bank read it three times and put it face down on the counter and did not speak for an hour. Then Bank went straight back to the fish, as if to prove something.\n\nBank can imagine again now, without waiting.",
                LetterDefOf.NeutralEvent, new LookTargets(bank));
            return any;
        }

        public ThingDef FromCard(Pawn by, string from = null)
        {
            ThingDef nothing = Impossible(by);
            if (nothing != null) return nothing;
            PitLog log = PitLog.Get;
            var pool = new List<ThingDef>();
            int least = 3;
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (!CesspitFish.IsPitFish(d) || PitDishes.DishOf(d, 1) == null) continue;
                int t = TierOf(d.defName);
                if (t >= 3 || (log != null && log.seen.Count > 0 && !log.Seen(d.defName))) continue;
                if (t < least) { least = t; pool.Clear(); }
                if (t == least) pool.Add(d);
            }
            if (pool.Count == 0) return null;
            ThingDef fish = pool.RandomElement();
            int tier = TierOf(fish.defName) + 1;
            imagined[fish.defName] = tier;
            Allow(fish, tier);
            ThingDef dish = PitDishes.DishOf(fish, tier);
            string what = dish == null ? "a dish" : dish.label;
            Find.LetterStack.ReceiveLetter("An old recipe: " + what,
                (by != null ? by.LabelShort : "Someone") + " has read " + (from ?? "the recipe card from the drowned kitchen") + ". It is in faded brown ink, in an old hand, with a little drawing of a " + fish.label + ", and it is for " + what + ".\n\n"
                + (dish == null ? "" : dish.description + "\n\n")
                + "The pit sushi counter can now cook it: \"" + PitDishes.BillLabel(tier) + "\", with " + fish.label + " as the creature, just as if Bank had imagined it.\n\nDishes imagined: " + Dishes() + ".",
                LetterDefOf.PositiveEvent, by != null ? new LookTargets(by) : LookTargets.Invalid);
            try { Checkpoints(Dishes(), by); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the imagining checkpoints: " + e, 81224002); }
            return fish;
        }

        // ---------------------------------------------------------------- checkpoints: the first imagining opens the five plant
        // dishes, and every third one a general pit dish (any creature of the cesspit)
        public const int Every = 3;

        static void Checkpoints(int dishes, Pawn by)
        {
            if (dishes == 1)
            {
                List<string> names = new List<string>();
                foreach (RecipeDef r in DefDatabase<RecipeDef>.AllDefsListForReading)
                    if (r.defName != null && r.defName.StartsWith(PlantPrefix) && r.products != null && r.products.Count > 0) names.Add(r.products[0].thingDef.label);
                Find.LetterStack.ReceiveLetter("Bank's first imagining: the pit's plants",
                    "Having imagined one thing, Bank started seeing dishes everywhere, even in the weeds of the cesspit's floor.\n\n"
                    + "The pit sushi counter can now cook " + names.Count + " dishes from the cesspit's own plants: " + string.Join(", ", names.ToArray()) + ".\n\n"
                    + "Every " + Every + " dishes Bank imagines will open a general pit dish too, one that any cesspit creature can go into.",
                    LetterDefOf.PositiveEvent, new LookTargets(by));
            }
            if (dishes % Every != 0) return;
            RecipeDef g = DefDatabase<RecipeDef>.GetNamedSilentFail(GeneralPrefix + (dishes / Every));
            if (g == null || g.products == null || g.products.Count == 0) return;
            ThingDef made = g.products[0].thingDef;
            RecipeDef next = DefDatabase<RecipeDef>.GetNamedSilentFail(GeneralPrefix + (dishes / Every + 1));
            Find.LetterStack.ReceiveLetter("A general pit dish: " + made.label,
                dishes + " dishes imagined, and Bank put them together into something any creature of the cesspit can go into: " + made.label + ".\n\n"
                + made.description + "\n\nThe pit sushi counter can cook it now. "
                + (next != null ? "The next general pit dish comes at " + (dishes + Every) + " dishes." : "That is every general pit dish Bank has thought of, for now."),
                LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        // ---------------------------------------------------------------- the bills' filters follow what is imagined
        static void Allow(ThingDef fish, int tier)
        {
            for (int k = 1; k <= tier; k++)
            {
                RecipeDef r = DefDatabase<RecipeDef>.GetNamedSilentFail(RecipePrefix + k);
                if (r == null) continue;
                try
                {
                    if (r.fixedIngredientFilter != null) r.fixedIngredientFilter.SetAllow(fish, true);
                    if (r.defaultIngredientFilter != null) r.defaultIngredientFilter.SetAllow(fish, true);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] opening an imagined dish's bill: " + e, 81223961); }
            }
        }

        void Refill()
        {
            try
            {
                foreach (KeyValuePair<string, int> kv in imagined)
                {
                    ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(kv.Key);
                    if (fish != null) Allow(fish, kv.Value);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the imagined dishes after loading: " + e, 81223962); }
        }

        // ---------------------------------------------------------------- patches: Bank's button, the bills hidden until imagined
        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo giz = AccessTools.Method(typeof(Pawn), "GetGizmos");
                if (giz != null) h.Patch(giz, null, new HarmonyMethod(typeof(PitImagine), "Gizmos_Post"));
                MethodInfo avail = AccessTools.PropertyGetter(typeof(RecipeDef), "AvailableNow");
                if (avail != null) h.Patch(avail, null, new HarmonyMethod(typeof(PitImagine), "Available_Post"));
                else notes.Add("imagined dishes: the bills' availability was not found, so they show before anything is imagined");
            }
            catch (Exception e) { notes.Add("Bank's imagining: NOT made: " + e.Message); }
        }

        static void Available_Post(RecipeDef __instance, ref bool __result)
        {
            if (!__result || __instance == null || __instance.defName == null) return;
            string dn = __instance.defName;
            bool dish = dn.StartsWith(RecipePrefix), plant = dn.StartsWith(PlantPrefix), general = dn.StartsWith(GeneralPrefix);
            if (!dish && !plant && !general) return;
            PitImagine g = Get;
            if (g == null) { __result = false; return; }
            if (plant) { __result = g.Dishes() >= 1; return; }
            int n;
            if (!int.TryParse(dn.Substring(dish ? RecipePrefix.Length : GeneralPrefix.Length), out n)) { __result = false; return; }
            __result = dish ? g.AnyAt(n) : g.Dishes() >= Every * n;
        }

        static Texture2D icon;

        static IEnumerable<Gizmo> Gizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            PitImagine me = Get;
            if (me == null || me.bank == null || __instance != me.bank || __instance.Faction != Faction.OfPlayer) yield break;
            if (icon == null) icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/Imagine", false) ?? BaseContent.BadTex;
            Pawn bank = __instance;
            var cmd = new Command_Target
            {
                defaultLabel = "Imagine",
                defaultDesc = "Bank looks at the body of one of the cesspit's creatures and imagines what it could become: a dish for the pit sushi counter, better each time the same kind is imagined (three in all). Within " + Reach.ToString("0") + " cells. Five days between imaginings.\n\nDishes imagined so far: " + me.Dishes() + ".",
                icon = icon,
                targetingParams = new TargetingParameters
                {
                    canTargetPawns = false,
                    canTargetItems = true,
                    canTargetBuildings = false,
                    mapObjectTargetsMustBeAutoAttackable = false,
                    validator = delegate(TargetInfo t) { return t.HasThing && Imaginable(t.Thing); }
                },
                action = delegate(LocalTargetInfo t)
                {
                    try { me.Imagine(bank, t.Thing as Corpse); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] Bank imagining: " + e, 81223963); }
                }
            };
            string why = me.NotNow(bank);
            if (why != null) cmd.Disable(why);
            yield return cmd;
        }
    }

    // ---------------------------------------------------------------- the dishes themselves, three a creature
    public static class PitDishes
    {
        static readonly Dictionary<string, ThingDef> byKey = new Dictionary<string, ThingDef>();    // "<tier>|<fish>"
        static readonly Dictionary<ThingDef, ThingDef> fishOf = new Dictionary<ThingDef, ThingDef>();
        static readonly ThingDef[] patterns = new ThingDef[4];
        static bool made;

        static readonly string[][] Formats =
        {
            null,
            new[] { "{0} sashimi, pit-cut", "seared {0} on pale rice", "{0} tartare with sea salt", "{0} crudo" },
            new[] { "{0} in {1} broth", "{0} wrapped in {1}", "{0} and {1} hand roll", "{0} glazed with {1}" },
            new[] { "{0} crown with {1}", "the whole {0}, as Bank imagined it", "{0} under {1} and roe", "{0} three ways, with {1}" },
        };
        static readonly string[] Lines =
        {
            null,
            "Bank's first thought about it, and a good one: plain, cut right, nothing in the way.",
            "Bank's second thought: something from the cesspit's own floor beside it, and the two together better than either.",
            "Bank's last word on it, the best it can be: everything the cesspit has to give, on one plate.",
        };
        static readonly string[] Plants = { "bell kelp", "glass kelp", "snow anemone", "smoke fern", "ink moss", "choir lily", "mirror pearl", "deep lantern" };

        public static string BillLabel(int tier) { return tier == 1 ? "cook an imagined dish (first)" : tier == 2 ? "cook an imagined dish (second)" : "cook an imagined dish (best)"; }

        public static ThingDef FishOfDish(ThingDef dish) { ThingDef f; return dish != null && fishOf.TryGetValue(dish, out f) ? f : null; }

        public static ThingDef DishOf(ThingDef fish, int tier)
        {
            ThingDef d;
            return fish != null && byKey.TryGetValue(tier + "|" + fish.defName, out d) ? d : null;
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo pre = AccessTools.Method(typeof(DefGenerator), "GenerateImpliedDefs_PreResolve");
                if (pre == null) { notes.Add("imagined dishes: NOT made (the game's def generator was not found)"); return; }
                h.Patch(pre, null, new HarmonyMethod(typeof(PitDishes), "Implied_Post"));
            }
            catch (Exception e) { notes.Add("imagined dishes: NOT made: " + e.Message); }
        }

        static void Implied_Post()
        {
            if (made) return;
            made = true;
            try { Make(); }
            catch (Exception e) { Log.Error("[Open Seas] imagined dishes: " + e); }
        }

        static MethodInfo cloner = AccessTools.Method(typeof(object), "MemberwiseClone");
        static T Copy<T>(T o) where T : class { return o == null ? null : (T)cloner.Invoke(o, null); }

        static void Make()
        {
            for (int k = 1; k <= 3; k++) patterns[k] = DefDatabase<ThingDef>.GetNamedSilentFail(PitImagine.PatternName(k));
            if (patterns[1] == null || patterns[2] == null || patterns[3] == null) { Log.Error("[Open Seas] imagined dishes: the patterns are missing."); return; }
            int n = 0;
            foreach (ThingDef fish in new List<ThingDef>(DefDatabase<ThingDef>.AllDefsListForReading))
            {
                if (fish == null || !CesspitFish.IsPitFish(fish) || fish.category != ThingCategory.Item) continue;
                for (int k = 1; k <= 3; k++)
                {
                    try { if (MakeOne(fish, k)) n++; }
                    catch (Exception e) { Log.Error("[Open Seas] imagined dishes: " + fish.defName + " " + k + ": " + e); }
                }
            }
            // the bills' creature slot counts any cesspit creature; which ones a cook may take is the fixed filter, opened
            // creature by creature as Bank imagines them (PitImagine.Allow)
            FieldInfo listField = AccessTools.Field(typeof(ThingFilter), "thingDefs");
            for (int k = 1; k <= 3; k++)
            {
                RecipeDef r = DefDatabase<RecipeDef>.GetNamedSilentFail(PitImagine.RecipePrefix + k);
                if (r == null || r.ingredients == null || r.ingredients.Count == 0 || listField == null) continue;
                var l = listField.GetValue(r.ingredients[0].filter) as List<ThingDef>;
                if (l == null) { l = new List<ThingDef>(); listField.SetValue(r.ingredients[0].filter, l); }
                foreach (KeyValuePair<ThingDef, ThingDef> kv in fishOf) if (!l.Contains(kv.Value)) l.Add(kv.Value);
            }
            // the general pit dishes take any creature of the cesspit
            int general = 0;
            foreach (RecipeDef r in DefDatabase<RecipeDef>.AllDefsListForReading)
            {
                if (r == null || r.defName == null || !(r.defName.StartsWith(PitImagine.GeneralPrefix) || r.defName == PitSalt.BakeRecipe) || r.ingredients == null || r.ingredients.Count == 0 || listField == null) continue;
                foreach (ThingFilter f in new ThingFilter[] { r.ingredients[0].filter, r.fixedIngredientFilter })
                {
                    if (f == null) continue;
                    var l = listField.GetValue(f) as List<ThingDef>;
                    if (l == null) { l = new List<ThingDef>(); listField.SetValue(f, l); }
                    foreach (KeyValuePair<ThingDef, ThingDef> kv in fishOf) if (!l.Contains(kv.Value)) l.Add(kv.Value);
                }
                general++;
            }
            Log.Message("[Open Seas] imagined dishes: " + n + " made, three for every creature of the cesspit; " + general + " general pit dishes take any of them.");
        }

        public const string ColdOne = "Fish_Pit_SnowballSunfish";

        static bool MakeOne(ThingDef fish, int tier)
        {
            ThingDef pattern = patterns[tier];
            string defName = PitImagine.DishPrefix + tier + "_" + fish.defName;
            if (DefDatabase<ThingDef>.GetNamedSilentFail(defName) != null) return false;
            int seed = FishArt.Seed(fish.defName);
            string[] f = Formats[tier];
            string plant = Plants[(seed / 7) % Plants.Length];
            ThingDef d = Copy(pattern);
            d.defName = defName;
            d.label = string.Format(f[seed % f.Length], fish.label ?? fish.defName, plant);
            d.description = d.label.CapitalizeFirst() + ": a dish of the pit sushi counter that only Bank could have thought of, made of " + (fish.label ?? fish.defName) + ". " + Lines[tier];
            d.generated = true;
            d.shortHash = 0;
            d.ClearCachedData();
            float fishValue = 3f;
            try { fishValue = fish.BaseMarketValue; } catch (Exception) { }
            float mult = tier == 1 ? 1f : tier == 2 ? 1.7f : 2.6f;
            d.statBases = new List<StatModifier>();
            if (pattern.statBases != null)
                for (int i = 0; i < pattern.statBases.Count; i++)
                {
                    StatModifier sm = pattern.statBases[i];
                    if (sm == null) continue;
                    float v = sm.value;
                    if (sm.stat == StatDefOf.MarketValue) v = Mathf.Round((30f + Mathf.Min(fishValue, 40f) * 6f) * mult);
                    d.statBases.Add(new StatModifier { stat = sm.stat, value = v });
                }
            if (pattern.ingestible != null) d.ingestible = Copy(pattern.ingestible);
            if (pattern.comps != null)
            {
                d.comps = new List<CompProperties>();
                for (int i = 0; i < pattern.comps.Count; i++) d.comps.Add(Copy(pattern.comps[i]));
            }
            try { PitGlow.Light(d, fish); }       // DISHES THAT GLOW (round 614)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a glowing dish: " + e, 81224007); }
            if (fish.defName == ColdOne && d.comps != null)     // SERVED COLD (round 1257): the ice grotto's snowball keeps
            {
                d.comps.RemoveAll(delegate(CompProperties cp) { return cp is CompProperties_Rottable; });
                d.description += " It is served cold, as cold as the ice grotto, and it keeps that way.";
            }
            if (pattern.thingCategories != null) d.thingCategories = new List<ThingCategoryDef>(pattern.thingCategories);
            if (pattern.modExtensions != null) d.modExtensions = new List<DefModExtension>(pattern.modExtensions);
            if (pattern.tradeTags != null) d.tradeTags = new List<string>(pattern.tradeTags);
            d.inspectorTabsResolved = null;
            var g = new GraphicData();
            if (pattern.graphicData != null) g.CopyFrom(pattern.graphicData);
            d.graphicData = g;
            d.descriptionHyperlinks = new List<DefHyperlink> { new DefHyperlink(fish) };
            DefGenerator.AddImpliedDef<ThingDef>(d, false);
            byKey[tier + "|" + fish.defName] = d;
            fishOf[d] = fish;
            return true;
        }

        public static bool IsPattern(ThingDef d) { return d != null && d.defName != null && d.defName.StartsWith(PitImagine.PatternPrefix); }

        // after cooking: the tier's pattern becomes that creature's dish of that tier
        public static Thing Swap(Thing made, List<Thing> used)
        {
            if (made == null || !IsPattern(made.def) || used == null) return null;
            int tier;
            tier = PitImagine.PatternTier(made.def.defName);
            if (tier < 1) return null;
            ThingDef dish = null;
            float most = 0f;
            for (int i = 0; i < used.Count; i++)
            {
                Thing t = used[i];
                ThingDef d = t == null ? null : DishOf(t.def, tier);
                if (d == null) continue;
                float w = Mathf.Max(1, t.stackCount);
                if (w > most) { most = w; dish = d; }
            }
            if (dish == null) return null;
            Thing s = ThingMaker.MakeThing(dish);
            s.stackCount = made.stackCount;
            CompQuality from = made.TryGetComp<CompQuality>(), to = s.TryGetComp<CompQuality>();
            if (from != null && to != null) to.SetQuality(from.Quality, ArtGenerationContext.Colony);
            return s;
        }
    }
}
