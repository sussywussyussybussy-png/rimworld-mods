// SEA SPECIALTIES: one dish of its own for every creature of the sea, walruses included.
//
// For every sea animal that gives meat (its meat: Meat_Walrus gives "walrus blubber stew") and every fish there is
// (Fish_Tuna gives "tuna tataki") one dish is made at startup from the pattern OS_Dish_Specialty in Defs/Cooking.xml:
//     OS_Dish_Special_<meat or fish>
// They are made just after the game has made its own implied defs, so the meat of every animal exists by then.
//
//  - ONE BILL COOKS THEM ALL: "cook a sea specialty" (OS_Dish_Make_Specialty) takes one kind of sea meat or fish and
//    vegetables. Whichever animal's meat the cook takes decides the dish (Swap, called from Cooking.MakeProducts_Post):
//    a bill set to walrus meat alone is a bill for walrus blubber stew. A bill per animal would be a hundred bills.
//  - BASELINE STATS come from the animal: the bigger it is, the more the dish feeds and the more it is worth, and
//    each style of dish (a steak, a soup, a raw plate) leans its own way.
//  - TWO QUALITIES, as on every dish (Cooking.cs): the dish's own, from the cook, the freshness and the season, and
//    its meat's, from the rarity and kill of the creature it was cut from. Each is a buff of its own.
//  - WHICH ANIMALS ARE OF THE SEA is decided here by what they are (body, extensions, comps, name), not by SeaLife's
//    tables: those go by short hashes, which do not exist yet when the dishes are made.
//
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class Specialties
    {
        public const string PatternName = "OS_Dish_Specialty";
        public const string RecipeName = "OS_Dish_Make_Specialty";
        const string Prefix = "OS_Dish_Special_";

        static readonly Dictionary<ThingDef, ThingDef> byIngredient = new Dictionary<ThingDef, ThingDef>();
        static readonly Dictionary<ThingDef, ThingDef> ingredientOf = new Dictionary<ThingDef, ThingDef>();
        static readonly Dictionary<ThingDef, int> styles = new Dictionary<ThingDef, int>();
        static readonly Dictionary<string, ThingDef> byLabel = new Dictionary<string, ThingDef>();
        static readonly List<ThingDef> meats = new List<ThingDef>();
        static readonly List<ThingDef> ingredients = new List<ThingDef>();
        static ThingDef pattern;
        static bool made;

        public static ThingDef Pattern { get { return pattern; } }
        public static List<ThingDef> Meats { get { return meats; } }             // the sea meats that have a dish
        public static List<ThingDef> Ingredients { get { return ingredients; } } // those and the fish
        public static bool Is(ThingDef d) { return d != null && ingredientOf.ContainsKey(d); }
        public static ThingDef IngredientOf(ThingDef dish) { ThingDef i; return dish != null && ingredientOf.TryGetValue(dish, out i) ? i : null; }
        public static ThingDef DishOf(ThingDef ingredient) { ThingDef d; return ingredient != null && byIngredient.TryGetValue(ingredient, out d) ? d : null; }
        public static int Style(ThingDef dish) { int s; return dish != null && styles.TryGetValue(dish, out s) ? s : -1; }

        // Is the meat or fish of this specialty on that map, so the bar may be asked for it?
        public static bool Stocked(ThingDef dish, Map map)
        {
            if (dish == null || map == null) return false;
            foreach (KeyValuePair<ThingDef, ThingDef> kv in byIngredient)      // two mods' walruses share one dish
                if (kv.Value == dish && map.listerThings.ThingsOfDef(kv.Key).Count > 0) return true;
            return false;
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo pre = AccessTools.Method(typeof(DefGenerator), "GenerateImpliedDefs_PreResolve");
                if (pre == null) { notes.Add("sea specialties: NOT made (the game's def generator was not found)"); return; }
                h.Patch(pre, null, new HarmonyMethod(typeof(Specialties), "Implied_Post"));
                notes.Add("sea specialties: a dish of its own for every sea creature");
            }
            catch (Exception e) { notes.Add("sea specialties: NOT made: " + e.Message); }
        }

        static void Implied_Post()
        {
            if (made) return;
            made = true;
            try { Make(); }
            catch (Exception e) { Log.Error("[Open Seas] sea specialties: " + e); }
        }

        // ---- after cooking: the pattern dish becomes the specialty of the meat it was made of
        public static Thing Swap(Thing made, List<Thing> used)
        {
            if (made == null || pattern == null || made.def != pattern || used == null) return null;
            ThingDef dish = null;
            float most = 0f;
            for (int i = 0; i < used.Count; i++)
            {
                Thing t = used[i];
                ThingDef d = t == null ? null : DishOf(t.def);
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

        // ---- the styles of dish. keys: words in the animal's name; {0}: its name.
        class Style_
        {
            public string[] keys;
            public string format, tex, line;
            public bool ownFish;        // one fish's own dish (FishStyle): its picture is named for the fish
            public int style;
            public float nutrition, value;
        }

        static Style_ S(string keys, string format, string tex, int style, float nutrition, float value, string line)
        {
            return new Style_ { keys = keys.Split(' '), format = format, tex = tex, style = style, nutrition = nutrition, value = value, line = line };
        }

        static readonly Style_[] animalStyles =
        {
            S("walrus", "{0} blubber stew", "FishStew", Diners.Stew, 0.25f, 0.9f, "Walrus blubber rendered down slowly with roots and onion until it is a thick, rich stew that keeps a body warm through a night on the ice."),
            S("seal sealion", "{0} flipper pie", "PressedCake", Diners.Grilled, 0.2f, 1f, "The flippers braised until they give, then baked under a lid of pastry. An old sealers' dish, and a heavy one."),
            S("otter", "braised {0}", "Hotpot", Diners.Stew, 0.1f, 1f, "Dark meat braised in its own stock with kelp and pepper."),
            S("manatee dugong", "{0} pot roast", "Hotpot", Diners.Stew, 0.2f, 1f, "A great slab of mild meat roasted in a lidded pot with whatever else there is."),
            S("shark", "{0} fin soup", "Hotpot", Diners.Stew, 0f, 1.4f, "The fin and the meat simmered for a day in a clear broth. Prized well beyond what it feeds."),
            S("narwhal beluga dolphin porpoise orca whale", "{0} steak", "GrilledFish", Diners.Grilled, 0.15f, 1.15f, "A thick dark steak cut across the grain and seared hard, red in the middle."),
            S("crab", "{0} cakes", "Tempura", Diners.Fried, 0f, 1.2f, "The picked meat bound with a little egg and crumb and fried in rounds."),
            S("lobster crayfish shrimp prawn krill", "{0} tails in butter", "GrilledFish", Diners.Grilled, 0f, 1.3f, "The tails split and grilled with butter spooned over them as they cook."),
            S("turtle", "{0} soup", "FishStew", Diners.Stew, 0.1f, 1.2f, "A clear, dark soup of the meat and the jelly under the shell. A soup for feasts."),
            S("ray manta stingray skate", "grilled {0} wings", "GrilledFish", Diners.Grilled, 0f, 1.1f, "The wings scored and grilled on the cartilage, the meat pulled off in strips."),
            S("eel moray", "{0} kabayaki", "GrilledFish", Diners.Grilled, 0f, 1.25f, "Split, skewered, steamed, then grilled over coals with a sweet sauce brushed on again and again."),
            S("octopus", "{0} takoyaki", "Karaage", Diners.Fried, 0f, 1.1f, "Little balls of batter with a piece of the arm in each, turned in the pan until they are round."),
            S("squid cuttlefish kraken nautilus ammonite", "fried {0} rings", "Karaage", Diners.Fried, 0f, 1f, "Cut into rings, dusted with flour and fried quickly so they stay tender."),
            S("jellyfish jelly", "{0} salad", "Chirashi", Diners.Raw, -0.2f, 1.15f, "Shredded thin, salted, rinsed and dressed with vinegar and sesame: it crunches."),
            S("urchin", "{0} on rice", "Chirashi", Diners.Raw, -0.1f, 1.6f, "The roe laid raw over warm rice and nothing else. Sweet, briny, and gone in three bites."),
            S("clam oyster mussel scallop conch abalone whelk","{0} chowder", "RicePorridge", Diners.Stew, 0.15f, 1f, "A creamy chowder of the meat and its liquor, thickened with potato."),
            S("starfish seastar cucumber anemone coral", "pickled {0}", "PickledFish", Diners.Raw, -0.1f, 1f, "Sliced and pickled in brine and chilli until it is something people will eat."),
            S("isopod", "boiled {0}", "StaffMeal", Diners.Stew, 0.1f, 0.9f, "Boiled whole in salted water and cracked open at the table, as a crab is."),
            S("penguin gull seagull pelican albatross cormorant puffin petrel tern auk gannet", "roast {0}", "GrilledFish", Diners.Grilled, 0.1f, 1f, "Roasted whole until the skin crackles. The meat is dark and tastes of the sea."),
        };
        // Names only: these keys say what dish a creature of the sea makes, but not that a creature is of the sea (a
        // "krait" or a "serpent" may live on land). Looked at after animalStyles.
        static readonly Style_[] moreStyles =
        {
            S("megalodon", "{0} fin soup", "Hotpot", Diners.Stew, 0.05f, 1.5f, "The fin of something that should be long extinct, simmered for a day in a clear broth."),
            S("swordfish sawfish", "{0} steak", "GrilledFish", Diners.Grilled, 0.15f, 1.2f, "A thick steak cut across the body and grilled quickly, so it stays moist."),
            S("plesiosaur leviathan", "{0} steak", "GrilledFish", Diners.Grilled, 0.2f, 1.3f, "A steak off something that has no business still being alive, seared over a hard flame."),
            S("serpent krait", "{0} kabayaki", "GrilledFish", Diners.Grilled, 0f, 1.2f, "Split, skewered and grilled over coals with a sweet sauce, as eel is."),
            S("tuna", "{0} tataki", "SashimiPlatter", Diners.Raw, 0f, 1.35f, "The loin seared for a moment on every side and sliced, raw within a ring of grey."),
            S("sunfish", "{0} sashimi", "SashimiPlatter", Diners.Raw, -0.05f, 1.2f, "The pale, firm flesh sliced thin and eaten raw with soy and ginger."),
            S("barracuda", "grilled {0}", "GrilledFish", Diners.Grilled, 0f, 1.05f, "Cut into thick pieces and grilled over charcoal with lime."),
            S("grouper", "steamed {0}", "Hotpot", Diners.Stew, 0f, 1.2f, "Steamed whole with ginger and scallion, then hot oil poured over at the table."),
            S("puffer pufferfish fugu", "{0} usuzukuri", "SashimiPlatter", Diners.Raw, -0.1f, 1.7f, "Cut so thin the plate shows through, by a hand that knows where the poison lies."),
            S("seahorse", "{0} tonic soup", "FishStew", Diners.Stew, -0.1f, 1.3f, "Dried, then simmered into a dark tonic broth that old sailors swear by."),
            S("sardine", "salted {0} on toast", "PickledFish", Diners.Raw, 0.05f, 0.9f, "Salted overnight, laid on toasted bread with oil. Cheap, quick and good."),
            S("anglerfish angler monkfish", "{0} nabe", "Hotpot", Diners.Stew, 0.1f, 1.15f, "Every part of it, liver and all, cooked at the table in a pot of miso broth."),
            S("fangtooth viperfish dragonfish hatchetfish", "{0} miso soup", "FishStew", Diners.Stew, 0f, 1.05f, "A deep-water fish, hard to look at and good to eat, simmered in miso."),
            S("coelacanth", "slow-braised {0}", "Hotpot", Diners.Stew, 0.1f, 1.4f, "A fish older than the shores, braised for hours until the tough flesh gives."),
            S("blobfish", "{0} jelly broth", "FishStew", Diners.Stew, 0f, 1f, "It melts as it cooks into a soft, rich broth. Better than it looks; anything would be."),
            S("siphonophore", "{0} salad", "Chirashi", Diners.Raw, -0.2f, 1.15f, "Shredded thin, salted, rinsed and dressed with vinegar and sesame."),
            S("slug pig", "pickled {0}", "PickledFish", Diners.Raw, -0.1f, 1f, "Sliced and pickled in brine and chilli until it is something people will eat."),
        };

        // a creature of the sea with "fish" at the end of its name: clownfish, surgeonfish, reef fish
        static readonly Style_ fishDefault = S("", "{0} ceviche", "Chirashi", Diners.Raw, -0.05f, 1.1f, "Cut raw and cured in lime juice with onion and chilli until it turns white at the edges.");

        static Style_ NameStyle(List<string> w)
        {
            Style_ s = Match(w, animalStyles) ?? Match(w, moreStyles);
            if (s != null) return s;
            for (int i = 0; i < w.Count; i++) if (w[i].EndsWith("fish")) return fishDefault;
            return null;
        }

        static readonly Style_ animalDefault =S("", "{0} hotpot", "Hotpot", Diners.Stew, 0.1f, 1f, "The meat cut into pieces and cooked at the table in a pot of stock with vegetables, a few at a time.");

        static Style_ FishStyle(ThingDef fish)
        {
            switch (fish.defName)
            {
                case "Fish_Tuna": { Style_ own = S("", "{0} tataki", "SashimiPlatter", Diners.Raw, 0f, 1.35f, "The loin seared for a moment on every side and sliced, raw within a ring of grey."); own.ownFish = true; return own; }
                case "Fish_Salmon": { Style_ own = S("", "cedar-planked {0}", "GrilledFish", Diners.Grilled, 0.05f, 1.15f, "A side of it roasted on a soaked plank, so that it steams and smokes at once."); own.ownFish = true; return own; }
                case "Fish_Cod": { Style_ own = S("", "{0} and chips", "Tempura", Diners.Fried, 0.25f, 0.9f, "Thick white flakes in a crisp batter, with fried potatoes. Plain and very filling."); own.ownFish = true; return own; }
                case "Fish_Bass": { Style_ own = S("", "steamed {0}", "Hotpot", Diners.Stew, 0f, 1.15f, "Steamed whole with ginger and scallion, then hot oil poured over at the table."); own.ownFish = true; return own; }
                case "Fish_Tilapia": { Style_ own = S("", "blackened {0}", "GrilledFish", Diners.Grilled, 0f, 1f, "The fillets crusted with spice and seared in an iron pan until black."); own.ownFish = true; return own; }
                case "Fish_Bluefish": { Style_ own = S("", "smoked {0}", "PickledFish", Diners.Raw, 0f, 1.1f, "Hot-smoked over green wood: a strong fish made gentle."); own.ownFish = true; return own; }
                case "Fish_Guppy": { Style_ own = S("", "{0} fritters", "Karaage", Diners.Fried, 0.05f, 0.95f, "A handful of the little fish fried whole in batter and eaten bones and all."); own.ownFish = true; return own; }
                case "Fish_Frostfish": { Style_ own = S("", "{0} on ice", "SashimiPlatter", Diners.Raw, -0.05f, 1.3f, "Sliced paper-thin and served on shaved ice, so it stays as cold as the water it came from."); own.ownFish = true; return own; }
                case "Fish_Catfish": { Style_ own = S("", "cornmeal {0}", "Karaage", Diners.Fried, 0.15f, 0.95f, "Dredged in cornmeal and fried golden. A river dish, and a good one."); own.ownFish = true; return own; }
                case "Fish_Piranha": { Style_ own = S("", "{0} broth", "FishStew", Diners.Stew, 0.1f, 1.05f, "Simmered whole into a peppery broth that is said to make a body strong."); own.ownFish = true; return own; }
                case "Fish_Dogfish": { Style_ own = S("", "battered {0}", "Tempura", Diners.Fried, 0.15f, 0.95f, "Firm, boneless pieces in batter. Sold under kinder names in most ports."); own.ownFish = true; return own; }
                case "Fish_Marlin": { Style_ own = S("", "{0} steak", "GrilledFish", Diners.Grilled, 0.15f, 1.3f, "A thick steak off the great fish, grilled quickly and served pink."); own.ownFish = true; return own; }
                case "Fish_Flounder": { Style_ own = S("", "{0} in brown butter", "GrilledFish", Diners.Grilled, 0f, 1.2f, "Dusted with flour and fried whole in butter taken just to brown, with lemon."); own.ownFish = true; return own; }
                case "Fish_Toxfish": { Style_ own = S("", "{0} usuzukuri", "SashimiPlatter", Diners.Raw, -0.1f, 1.7f, "Cut so thin the plate shows through, by a hand that knows where the poison lies. A dare, and a delicacy."); own.ownFish = true; return own; }
            }
            Style_ s = NameStyle(Words(fish));
            return s ?? S("", "{0} donburi", "Chirashi", Diners.Raw, 0f, 1.05f, "The fish cut and laid over a bowl of rice with a little sauce.");
        }

        // ---- the words of a name: "ElephantSeal" and "elephant seal" are both elephant, seal
        static List<string> Words(Def d)
        {
            var w = new List<string>();
            Split(d.defName, w);
            Split(d.label, w);
            // and the label run together, so "sea lion" is also "sealion"
            if (!d.label.NullOrEmpty())
            {
                var sb = new StringBuilder();
                for (int i = 0; i < d.label.Length; i++) if (char.IsLetter(d.label[i])) sb.Append(char.ToLowerInvariant(d.label[i]));
                if (sb.Length > 0 && !w.Contains(sb.ToString())) w.Add(sb.ToString());
            }
            return w;
        }

        static void Split(string s, List<string> into)
        {
            if (s.NullOrEmpty()) return;
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                bool cut = !char.IsLetter(c) || (char.IsUpper(c) && i > 0 && char.IsLower(s[i - 1]));
                if (cut && sb.Length > 0) { into.Add(sb.ToString()); sb.Length = 0; }
                if (char.IsLetter(c)) sb.Append(char.ToLowerInvariant(c));
            }
            if (sb.Length > 0) into.Add(sb.ToString());
        }

        // a key matches a whole word, or (when it is five letters or more) part of one: "seaturtle"
        static bool Has(List<string> words, string key)
        {
            for (int i = 0; i < words.Count; i++)
                if (words[i] == key || (key.Length >= 5 && words[i].Contains(key))) return true;
            return false;
        }

        static Style_ Match(List<string> words, Style_[] table)
        {
            for (int i = 0; i < table.Length; i++)
                for (int k = 0; k < table[i].keys.Length; k++)
                    if (table[i].keys[k].Length > 0 && Has(words, table[i].keys[k])) return table[i];
            return null;
        }

        static readonly string[] seaWords = { "sea", "ocean", "marine", "reef", "abyss", "abyssal", "tidal", "fish" };

        // Is this animal of the sea? By its body, its notes, its comps and its name.
        static bool IsSea(ThingDef d, List<PawnKindDef> kinds)
        {
            RaceProperties rp = d.race;
            if (rp.body != null && rp.body.defName != null && rp.body.defName.IndexOf("Fish", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (SeaExt(d.modExtensions)) return true;
            if (kinds != null) for (int i = 0; i < kinds.Count; i++) if (SeaExt(kinds[i].modExtensions)) return true;
            if (d.comps != null)
                for (int i = 0; i < d.comps.Count; i++)
                    if (d.comps[i] != null && d.comps[i].GetType().Name.Contains("SwimHeight")) return true;
            List<string> w = Words(d);
            for (int i = 0; i < seaWords.Length; i++) if (Has(w, seaWords[i])) return true;
            return Match(w, animalStyles) != null;
        }

        static bool SeaExt(List<DefModExtension> exts)
        {
            if (exts == null) return false;
            for (int i = 0; i < exts.Count; i++)
            {
                if (exts[i] == null) continue;
                string n = exts[i].GetType().Name;
                if (n.Contains("SeaLife") || n.Contains("AtHomeInWater") || n.Contains("Aquatic")) return true;
            }
            return false;
        }

        static ThingDef MeatOf(ThingDef race)
        {
            RaceProperties rp = race.race;
            if (rp.meatDef != null) return rp.meatDef;
            if (rp.useMeatFrom != null && rp.useMeatFrom.race != null) return rp.useMeatFrom.race.meatDef;
            return null;
        }

        static readonly MethodInfo cloner = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);
        // A PLATE OF ITS OWN: each specialty has its own picture, OpenSeas/Cooking/Specialty/<Dish>[_<Creature>], named
        // from the dish ("{0} blubber stew" of the walrus: BlubberStew_Walrus). Where there is no such file yet, the
        // plate of the dish it is most like is used.
        static string Pascal(string s)
        {
            var sb = new StringBuilder();
            bool up = true;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (!char.IsLetter(c)) { up = true; continue; }
                sb.Append(up ? char.ToUpperInvariant(c) : c);
                up = false;
            }
            return sb.ToString();
        }
        static string texRoot;
        static string ArtOf(Style_ s, ThingDef ingredient)
        {
            try
            {
                string who = s.keys != null && s.keys.Length > 0 && s.keys[0].Length > 0 ? Pascal(s.keys[0])
                    : s.ownFish && ingredient != null && ingredient.defName.StartsWith("Fish_") ? ingredient.defName.Substring(5) : "";
                string name = "Specialty/" + Pascal(s.format.Replace("{0}", " ")) + (who.Length > 0 ? "_" + who : "");
                if (texRoot == null)
                {
                    texRoot = "";
                    foreach (ModContentPack m in LoadedModManager.RunningModsListForReading)
                        if (m != null && m.assemblies != null && m.assemblies.loadedAssemblies != null && m.assemblies.loadedAssemblies.Contains(typeof(Specialties).Assembly)) { texRoot = System.IO.Path.Combine(m.RootDir, "Textures", "OpenSeas", "Cooking"); break; }
                }
                if (texRoot.Length > 0 && System.IO.File.Exists(System.IO.Path.Combine(texRoot, name.Replace('/', System.IO.Path.DirectorySeparatorChar) + ".png"))) return name;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a specialty's own plate: " + e, 81236001); }
            return s.tex;
        }

        static T Copy<T>(T o) where T : class { return o == null ? null : (T)cloner.Invoke(o, null); }

        static void Make()
        {
            pattern = DefDatabase<ThingDef>.GetNamedSilentFail(PatternName);
            if (pattern == null || pattern.statBases == null) { Log.Error("[Open Seas] sea specialties: the pattern " + PatternName + " is missing, so no specialties were made."); return; }

            // every animal kind, by race
            var kindsOf = new Dictionary<ThingDef, List<PawnKindDef>>();
            foreach (PawnKindDef k in DefDatabase<PawnKindDef>.AllDefsListForReading)
            {
                if (k == null || k.race == null) continue;
                List<PawnKindDef> l;
                if (!kindsOf.TryGetValue(k.race, out l)) { l = new List<PawnKindDef>(); kindsOf[k.race] = l; }
                l.Add(k);
            }

            // the sea's animals and their meat; any meat a land animal also gives is not sea meat
            var owner = new Dictionary<ThingDef, ThingDef>();
            var land = new HashSet<ThingDef>();
            foreach (ThingDef d in new List<ThingDef>(DefDatabase<ThingDef>.AllDefsListForReading))
            {
                try
                {
                    if (d == null || d.race == null || !d.race.Animal || d.defName == null) continue;
                    ThingDef meat = MeatOf(d);
                    if (meat == null) continue;
                    List<PawnKindDef> kinds;
                    kindsOf.TryGetValue(d, out kinds);
                    if (d.defName == FishKinds.Pattern || FishKinds.OfRace(d) != null) continue;       // a fish animal gives fish
                    bool boss = d.defName.StartsWith("OS_") && d.race.baseBodySize > 8f;
                    if (!IsSea(d, kinds)) { land.Add(meat); continue; }
                    if (boss || meat.defName == null || meat.defName.StartsWith("OS_")) continue;        // the great creatures have dishes of their own
                    if (meat.thingClass == null || !typeof(ThingWithComps).IsAssignableFrom(meat.thingClass)) continue;
                    ThingDef had;
                    // the race whose own meat it is names the dish
                    if (!owner.TryGetValue(meat, out had) || (d.race.useMeatFrom == null && had.race.useMeatFrom != null)) owner[meat] = d;
                }
                catch (Exception e) { Log.Warning("[Open Seas] sea specialties: looking at " + (d == null ? "?" : d.defName) + ": " + e.Message); }
            }

            int n = 0;
            foreach (KeyValuePair<ThingDef, ThingDef> kv in owner)
            {
                if (land.Contains(kv.Key)) continue;
                try
                {
                    ThingDef race = kv.Value;
                    Style_ s = NameStyle(Words(race)) ?? animalDefault;
                    if (MakeOne(kv.Key, race.label ?? race.defName, race.race.baseBodySize, s, "the meat of a " + (race.label ?? race.defName))) { meats.Add(kv.Key); n++; }
                }
                catch (Exception e) { Log.Error("[Open Seas] sea specialties: " + kv.Key.defName + ": " + e); }
            }
            int f = 0;
            List<FishInfo> fish = FishKinds.All;
            for (int i = 0; i < fish.Count; i++)
            {
                try { if (MakeOne(fish[i].fish, fish[i].fish.label ?? fish[i].fish.defName, fish[i].size, FishStyle(fish[i].fish), fish[i].fish.label)) f++; }
                catch (Exception e) { Log.Error("[Open Seas] sea specialties: " + fish[i].fish.defName + ": " + e); }
            }

            // the one bill takes exactly these
            RecipeDef r = DefDatabase<RecipeDef>.GetNamedSilentFail(RecipeName);
            if (r != null)
            {
                FieldInfo listField = AccessTools.Field(typeof(ThingFilter), "thingDefs");
                if (r.ingredients != null && r.ingredients.Count > 0) Fill(r.ingredients[0].filter, listField);
                Fill(r.fixedIngredientFilter, listField);
            }
            else Log.Error("[Open Seas] sea specialties: the recipe " + RecipeName + " is missing.");
            var names = new List<string>();
            foreach (KeyValuePair<string, ThingDef> kv in byLabel) names.Add(kv.Key);
            Log.Message("[Open Seas] sea specialties: " + byLabel.Count + " dishes, from " + n + " kinds of sea meat and " + f + " of fish: " + string.Join(", ", names.ToArray()) + ".");
        }

        static void Fill(ThingFilter filter, FieldInfo listField)
        {
            if (filter == null || listField == null) return;
            var l = listField.GetValue(filter) as List<ThingDef>;
            if (l == null) { l = new List<ThingDef>(); listField.SetValue(filter, l); }
            for (int i = 0; i < ingredients.Count; i++) if (!l.Contains(ingredients[i])) l.Add(ingredients[i]);
        }

        // One specialty. size: the animal's body size, for its baseline stats.
        static bool MakeOne(ThingDef ingredient, string name, float size, Style_ s, string of)
        {
            string defName = Prefix + ingredient.defName;
            if (byIngredient.ContainsKey(ingredient) || DefDatabase<ThingDef>.GetNamedSilentFail(defName) != null) return false;
            string label = string.Format(s.format, name);
            ThingDef same;
            if (byLabel.TryGetValue(label.ToLowerInvariant(), out same))
            {
                // the same creature from another mod (two walruses): one dish, either meat makes it
                byIngredient[ingredient] = same;
                ingredients.Add(ingredient);
                return true;
            }
            ThingDef d = Copy(pattern);
            d.defName = defName;
            d.label = label;
            d.description = d.label.CapitalizeFirst() + ": a dish made only from " + of + ", and from nothing else. " + s.line;
            d.generated = true;
            d.shortHash = 0;
            d.ClearCachedData();

            // baseline: from the animal's size, leaned by the style of dish
            float sz = Mathf.Max(0.05f, size);
            float nutrition = Mathf.Clamp(0.85f + Mathf.Min(sz * 0.06f, 0.45f) + s.nutrition, 0.5f, 1.6f);
            float value = Mathf.Round((22f + Mathf.Min(sz * 5f, 48f)) * s.value);
            float work = Mathf.Round(450f + Mathf.Min(sz * 80f, 900f));
            d.statBases = new List<StatModifier>();
            for (int i = 0; i < pattern.statBases.Count; i++)
            {
                StatModifier sm = pattern.statBases[i];
                if (sm == null) continue;
                float v = sm.value;
                if (sm.stat == StatDefOf.Nutrition) v = nutrition;
                else if (sm.stat == StatDefOf.MarketValue) v = value;
                else if (sm.stat == StatDefOf.WorkToMake) v = work;
                d.statBases.Add(new StatModifier { stat = sm.stat, value = v });
            }

            // its own copies of what the game fills in per def
            if (pattern.ingestible != null) d.ingestible = Copy(pattern.ingestible);
            if (pattern.comps != null)
            {
                d.comps = new List<CompProperties>();
                for (int i = 0; i < pattern.comps.Count; i++) d.comps.Add(Copy(pattern.comps[i]));
            }
            if (pattern.thingCategories != null) d.thingCategories = new List<ThingCategoryDef>(pattern.thingCategories);
            if (pattern.modExtensions != null) d.modExtensions = new List<DefModExtension>(pattern.modExtensions);
            if (pattern.tradeTags != null) d.tradeTags = new List<string>(pattern.tradeTags);
            d.inspectorTabsResolved = null;
            var g = new GraphicData();
            if (pattern.graphicData != null) g.CopyFrom(pattern.graphicData);
            g.texPath = "OpenSeas/Cooking/" + ArtOf(s, ingredient);
            d.graphicData = g;
            d.descriptionHyperlinks = new List<DefHyperlink> { new DefHyperlink(ingredient) };

            DefGenerator.AddImpliedDef<ThingDef>(d, false);
            byIngredient[ingredient] = d;
            byLabel[label.ToLowerInvariant()] = d;
            ingredientOf[d] = ingredient;
            styles[d] = s.style;
            ingredients.Add(ingredient);
            return true;
        }
    }
}
