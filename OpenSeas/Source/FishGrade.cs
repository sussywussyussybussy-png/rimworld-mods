// RARITY: every fish and every creature of the sea is common, uncommon, rare, epic or legendary.
//
// The rarity is rolled once, when a fish is made or a creature first comes onto a map, and kept for good.
// About six in ten are common, a quarter uncommon, one in ten rare, one in twenty epic, three in two hundred
// legendary. (Inside, the rarities are the numbers 2 to 6; 0 and 1 are left from an older version, which had
// "trash" and "poor" fish, and are read as common.)
//
// IT IS IN THE NAME. A creature is "a rare gilded tuna", "a common seal", "an epic giant manta ray": the rarity,
// then what is odd about it, then its kind (Name_Post, on the game's own label for a pawn's kind). A fish in a
// stack is "tuna (rare, gilded)".
//
// COUNTERPARTS, ON TOP OF RARITY (Counterparts.cs). Many creatures also have a counterpart: something odd about
// them (spined, bloated, electric, ironclad, phantom, crowned and many more: 34 in all), each with its own stats and
// behaviour, and the rarer the creature the likelier and stranger. It is painted onto the creature's own picture,
// so it keeps its shape whatever mod it is from, and it is in the name after the rarity.
// Rarer is also bigger (Scale_Post), tougher, meatier and worth more (the stages of the hediff OS_FishGrade).
// The picture is copied once per variant and repainted (Repaint), which can only be done on the main thread; a
// creature is drawn plain until its picture is ready, a frame or two later.
//
// HOW IT WAS KILLED DECIDES THE QUALITY OF ITS FLESH. Every kind of creature has a best way of being taken:
// harpoon, blade, shot, blast or magic (MethodOf; a fish animal's is in FishKinds.cs). What is done to a
// creature is counted by method as it is hurt (Damage_Post) and the blow that kills it counts again. When it
// is butchered the flesh starts at the creature's rarity and falls with the share of the harm that was done some
// other way, explosions counting double:
//   six tenths or more by its own method    no loss
//   a quarter or more                       one step down
//   less                                    two steps down
// but never further than its rarity allows: common flesh is common; uncommon may fall to common; rare may fall
// two steps, to common; epic falls one step at most; LEGENDARY FLESH IS ALWAYS LEGENDARY. A creature slaughtered
// by its keeper, or one that died of something else, is whole.
// The quality is on the fish or meat cut from it (CompFishGrade), with the best way of taking it written under.
// The great creatures of this mod (the bosses) have no rarity and their flesh no quality.
//
// ISEKAI LEVELING, if it is loaded: a creature's rank there rises one step for each step of rarity above common
// (to SSS at most), an epic or legendary one is an elite, and its level rises with it (Isekai; done a few
// seconds after the creature arrives, when that mod has settled its rank, from FishSwimMap).
//
// THE ITEM (CompFishGrade, put on every fish at startup by Attach, sashimi excepted, and on the meat of every
// sea creature by AttachMeat, Ocean Floor's and Ocean Overhaul's among them, with Ocean Overhaul's raw fish,
// shellfish and vent mussels, which are landed and so roll a quality as a fish does). Its quality is in its label,
// common too: "pufferfish meat (common)".
// Fish stack only with the same rarity and variant. Price follows rarity
// (ValueFactor), and a dish is judged a step finer for what went into it (Dishes.Judge asks MeanGrade).
//
// FISHER'S EYE (FisherEye.cs; fisher, in RollOnce): the Animals skill of whoever lands a fish moves its roll.
// In the Devil Whale's wake (Leviathan.cs, THE WAKE) each fish is rolled twice and the better kept.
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
    public static class FishGrade
    {
        // Trash and Poor are no longer rolled; they are read as common.
        public const int Trash = 0, Poor = 1, Ordinary = 2, Good = 3, Excellent = 4, Prize = 5, Legendary = 6;
        public const int Common = 2, Uncommon = 3, Rare = 4, Epic = 5;
        public const int Plain = 0, Scarred = 1, Sickly = 2, Nicked = 3, Dull = 4, Glossy = 5, Vivid = 6, Gilded = 7, Sapphire = 8, Pale = 9, Rainbow = 10, Blackened = 11,
            Hefty = 12, Crooked = 13, Mutant = 14, Giant = 15, Ember = 16, Abyssal = 17,
            Runt = 18, Spotted = 19, Swift = 20, Striped = 21, Spined = 22, Bloated = 23, Electric = 24, Serrated = 25, Hardy = 26, Luminous = 27,
            Ironclad = 28, Frenzied = 29, Ancient = 30, Colossal = 31, Phantom = 32, Stormborn = 33, Crowned = 34;
        public const int Looks = 35;      // the counterparts themselves, what they do and who has them: Counterparts.cs
        public const string HediffName = "OS_FishGrade";

        // the ways of taking a creature
        public const int Harpoon = 0, Blade = 1, Shot = 2, Blast = 3, Magic = 4;
        public const int Methods = 5;

        static readonly string[] gradeNames = { "common", "common", "common", "uncommon", "rare", "epic", "legendary" };
        static readonly float[] values = { 1f, 1f, 1f, 1.3f, 1.8f, 2.6f, 4.5f };
        static readonly float[] gradeScale = { 1f, 1f, 1f, 1.05f, 1.12f, 1.25f, 1.5f };
        static readonly string[] methodNames = { "harpoon", "melee (hand or blade)", "shot (gun or bow)", "explosion", "magic" };

        public static int Clamp(int g) { return Mathf.Clamp(g, Ordinary, Legendary); }
        public static string GradeLabel(int g) { return gradeNames[Mathf.Clamp(g, 0, 6)]; }
        public static string LookLabel(int look) { Counterpart c = Counterparts.Get(look); return c == null ? "" : c.name; }
        public static float ValueFactor(int g) { return values[Mathf.Clamp(g, 0, 6)]; }
        public static string MethodLabel(int m) { return m < 0 || m >= Methods ? "any means" : methodNames[m]; }

        // "legendary, rainbow"; "common".
        public static string Words(int grade, int look)
        {
            string l = LookLabel(look);
            return GradeLabel(grade) + (l.Length == 0 ? "" : ", " + l);
        }

        // "legendary rainbow", to go before a creature's name.
        public static string Prefix(int grade, int look)
        {
            string l = LookLabel(look);
            return GradeLabel(grade) + (l.Length == 0 ? "" : " " + l);
        }

        public static float ScaleOf(int grade, int look)
        {
            Counterpart c = Counterparts.Get(look);
            return gradeScale[Mathf.Clamp(grade, 0, 6)] * (c == null ? 1f : c.scale);
        }

        public static int RollGrade()
        {
            int g = RollOnce();
            if (LeviathanSea.AnyWake()) g = Math.Max(g, RollOnce());       // in the Devil Whale's wake: the better of two
            return g;
        }

        // FISHER'S EYE (FisherEye.cs): whoever is landing the fish being made now, or null.
        public static Pawn fisher;

        static int RollOnce()
        {
            float r = Rand.Value;
            float k = 0f;
            try
            {
                if (fisher != null && fisher.skills != null)
                {
                    SkillRecord sk = fisher.skills.GetSkill(SkillDefOf.Animals);
                    if (sk != null && !sk.TotallyDisabled) k = Mathf.Clamp01(sk.Level / 20f);
                }
            }
            catch (Exception) { k = 0f; }
            float legendary = 0.015f * (1f + 0.5f * k), epic = 0.045f * (1f + k), rare = 0.10f * (1f + 0.5f * k), uncommon = 0.24f * (1f + 0.25f * k);
            if (r < legendary) return Legendary;
            r -= legendary;
            if (r < epic) return Epic;
            r -= epic;
            if (r < rare) return Rare;
            r -= rare;
            if (r < uncommon) return Uncommon;
            return Common;
        }

        // A counterpart, or none (COUNTERPARTS, Counterparts.cs): on top of the rarity, not instead of it.
        public static int RollLook(int grade) { return Counterparts.Roll(grade); }

        // A counterpart above what this rarity can have (left from an older version) is dropped.
        public static int FitLook(int grade, int look) { return Counterparts.Fit(grade, look); }

        // ---- startup

        public static void Patch(Harmony h, List<string> notes)
        {
            // (the comps are attached in FishGradeSetup below, once the game's defs exist: this method runs from the
            // mod's constructor, long before that, and must not wake FishTiers, which would then count no fish at all)
            Try(h, notes, typeof(Pawn), "SpawnSetup", null, "Spawn_Post", "rarity: sea creatures have one");
            Try(h, notes, typeof(Pawn), "PostApplyDamage", null, "Damage_Post", "rarity: how a creature is killed is counted");
            Try(h, notes, typeof(Pawn), "Kill", "Kill_Pre", null, null);
            try
            {
                // last of all, so that what other mods do to a butchering (Ocean Floor swaps the meat) is done first
                MethodInfo butcher = AccessTools.Method(typeof(Pawn), "ButcherProducts");
                if (butcher == null) notes.Add("rarity: Pawn.ButcherProducts NOT found (game changed)");
                else { h.Patch(butcher, null, new HarmonyMethod(typeof(FishGrade), "Butcher_Post") { priority = Priority.Last }); notes.Add("rarity: flesh has the quality of the kill"); }
            }
            catch (Exception e) { notes.Add("rarity: butchering NOT patched: " + e.Message); }
            try
            {
                MethodInfo kill = AccessTools.Method(typeof(Pawn), "Kill");
                if (kill != null)
                {
                    h.Patch(kill, new HarmonyMethod(typeof(FishGrade), "KillGrade_Pre") { priority = Priority.Last }, null, null, new HarmonyMethod(typeof(FishGrade), "KillGrade_Fin"));
                    notes.Add("rarity: meat left where a creature dies has the quality of the kill");
                }
            }
            catch (Exception e) { notes.Add("rarity: dying NOT patched: " + e.Message); }
            Try(h, notes, typeof(Pawn), "GetInspectString", null, "Inspect_Post", null);
            Try(h, notes, typeof(Corpse), "GetInspectString", null, "CorpseInspect_Post", null);
            try
            {
                MethodInfo label = AccessTools.Method(typeof(GenLabel), "BestKindLabel", new[] { typeof(Pawn), typeof(bool), typeof(bool), typeof(bool), typeof(int) });
                if (label != null) { h.Patch(label, null, new HarmonyMethod(typeof(FishGrade), "Name_Post")); notes.Add("rarity: it is in every sea creature's name"); }
                else notes.Add("rarity: NOT in names (game changed)");
            }
            catch (Exception e) { notes.Add("rarity: NOT in names: " + e.Message); }
            try
            {
                MethodInfo scale = AccessTools.Method(typeof(PawnRenderNodeWorker), "ScaleFor");
                if (scale != null) { h.Patch(scale, null, new HarmonyMethod(typeof(FishGrade), "Scale_Post")); notes.Add("rarity: the rarer, the bigger"); }
                else notes.Add("rarity: size NOT changed (game changed)");
            }
            catch (Exception e) { notes.Add("rarity: size NOT changed: " + e.Message); }
            int parts = 0;
            var types = new List<Type>(GenTypes.AllSubclasses(typeof(PawnRenderNodeWorker)));
            types.Add(typeof(PawnRenderNodeWorker));
            foreach (Type t in types)
            {
                MethodInfo m = t.GetMethod("GetMaterial", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                if (m == null || m.IsAbstract) continue;
                try { h.Patch(m, null, new HarmonyMethod(typeof(FishGrade), "Part_Post") { priority = Priority.Low }); parts++; } catch { }
            }
            notes.Add("rarity: a rare creature looks it (" + parts + " kinds of pawn parts)");
        }

        static void Try(Harmony h, List<string> notes, Type type, string method, string prefix, string postfix, string note)
        {
            try
            {
                MethodInfo m = AccessTools.Method(type, method);
                if (m == null) { notes.Add("rarity: " + type.Name + "." + method + " NOT found (game changed)"); return; }
                h.Patch(m, prefix == null ? null : new HarmonyMethod(typeof(FishGrade), prefix), postfix == null ? null : new HarmonyMethod(typeof(FishGrade), postfix));
                if (note != null) notes.Add(note);
            }
            catch (Exception e) { notes.Add("rarity: " + type.Name + "." + method + " NOT patched: " + e.Message); }
        }

        static bool HasComp(ThingDef d)
        {
            if (d.comps == null) return false;
            for (int k = 0; k < d.comps.Count; k++) if (d.comps[k] is CompProperties_FishGrade) return true;
            return false;
        }

        // Every fish gets the comp that holds its rarity. Sashimi is cut from a great creature and has none.
        public static int Attach()
        {
            int n = 0;
            List<ThingDef> fish = FishTiers.AllFish;
            for (int i = 0; i < fish.Count; i++)
            {
                ThingDef d = fish[i];
                if (d == null || FishTiers.IsSashimi(d)) continue;
                if (d.thingClass == null || !typeof(ThingWithComps).IsAssignableFrom(d.thingClass)) continue;
                if (d.comps == null) d.comps = new List<CompProperties>();
                if (HasComp(d)) continue;
                d.comps.Add(new CompProperties_FishGrade());
                n++;
            }
            return n;
        }

        // The meat of every sea creature carries a quality too (the bosses' excepted: theirs starts OS_).
        static readonly Dictionary<ThingDef, int> meatMethod = new Dictionary<ThingDef, int>();

        static List<ThingDef> seaMeats;

        // The meat of the sea's creatures: what they give when butchered (fish animals give fish instead), the great
        // creatures' own excepted, and any meat a land animal also gives (that is not sea meat, whoever else gives it).
        // It carries a quality, and the kitchen takes it where it takes fish (Dishes.Init, Cooking.cs).
        public static List<ThingDef> SeaMeats
        {
            get
            {
                if (seaMeats != null) return seaMeats;
                seaMeats = new List<ThingDef>();
                var land = new HashSet<ThingDef>();
                foreach (PawnKindDef k in DefDatabase<PawnKindDef>.AllDefsListForReading)
                {
                    try
                    {
                        ThingDef race = k == null ? null : k.race;
                        if (race == null || race.race == null || !race.race.Animal) continue;
                        if (FishKinds.OfRace(race) != null || race.defName == FishKinds.Pattern) continue;      // gives fish, not meat
                        if (IsBoss(race) || !GradedKind(k)) continue;
                        ThingDef meat = race.race.meatDef;
                        if (meat == null || meat.defName == null || meat.defName.StartsWith("OS_")) continue;
                        if (meat.thingClass == null || !typeof(ThingWithComps).IsAssignableFrom(meat.thingClass)) continue;
                        if (!meatMethod.ContainsKey(meat)) meatMethod[meat] = MethodOfRace(race);
                        if (!seaMeats.Contains(meat)) seaMeats.Add(meat);
                    }
                    catch (Exception e) { Log.Warning("[Open Seas] rarity: the meat of " + (k == null ? "?" : k.defName) + ": " + e.Message); }
                }
                foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                {
                    if (d.race == null || !d.race.Animal || d.race.meatDef == null || !seaMeats.Contains(d.race.meatDef)) continue;
                    if (FishKinds.OfRace(d) != null || IsBoss(d)) continue;
                    bool sea = false;
                    foreach (PawnKindDef k in DefDatabase<PawnKindDef>.AllDefsListForReading) if (k.race == d && GradedKind(k)) { sea = true; break; }
                    if (!sea) land.Add(d.race.meatDef);
                }
                seaMeats.RemoveAll(delegate(ThingDef m) { return land.Contains(m); });
                // and every meat that has a sea specialty (Specialties.cs), so it carries a meat quality
                List<ThingDef> special = Specialties.Meats;
                for (int i = 0; i < special.Count; i++) if (!seaMeats.Contains(special[i])) seaMeats.Add(special[i]);
                // and Ocean Overhaul's sea food that no creature is butchered for (raw fish, shellfish, vent mussels)
                for (int i = 0; i < ExtraMeats.Length; i++)
                {
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(ExtraMeats[i]);
                    if (d == null || seaMeats.Contains(d) || FishTiers.AllFish.Contains(d)) continue;
                    if (d.thingClass == null || !typeof(ThingWithComps).IsAssignableFrom(d.thingClass)) continue;
                    seaMeats.Add(d);
                }
                return seaMeats;
            }
        }

        static readonly string[] ExtraMeats = { "AC_RawFish", "AC_Shellfish", "AC_VentMussels" };

        public static bool IsSeaMeat(ThingDef d) { return d != null && SeaMeats.Contains(d); }

        public static int AttachMeat()
        {
            int n = 0;
            foreach (ThingDef meat in SeaMeats)
            {
                if (meat.comps == null) meat.comps = new List<CompProperties>();
                if (HasComp(meat)) continue;
                // Ocean Overhaul's raw fish, shellfish and mussels are landed, not cut: they roll a quality as a fish does
                meat.comps.Add(new CompProperties_FishGrade { meat = Array.IndexOf(ExtraMeats, meat.defName) < 0 });
                n++;
            }
            return n;
        }

        // The best way of taking what this fish or meat came from, or -1.
        public static int MethodOfItem(ThingDef item)
        {
            FishInfo f = FishKinds.OfFish(item);
            if (f != null) return f.method;
            int m;
            return item != null && meatMethod.TryGetValue(item, out m) ? m : -1;
        }

        // ---- the creature

        static HediffDef hediffDef;
        static bool hediffAsked;

        public static HediffDef Def
        {
            get
            {
                if (!hediffAsked) { hediffAsked = true; hediffDef = DefDatabase<HediffDef>.GetNamedSilentFail(HediffName); }
                return hediffDef;
            }
        }

        public static Hediff_FishGrade Of(Pawn p)
        {
            if (p == null || p.health == null || p.health.hediffSet == null || Def == null) return null;
            return p.health.hediffSet.GetFirstHediffOfDef(Def) as Hediff_FishGrade;
        }

        static bool IsBoss(ThingDef race)
        {
            return race != null && race.defName != null && race.defName.StartsWith("OS_") && race.race != null && race.race.baseBodySize > 8f;
        }

        static readonly Dictionary<PawnKindDef, bool> gradedKinds = new Dictionary<PawnKindDef, bool>();

        // Does this kind of animal live in or by the sea? (By what it is, so it can be asked before any exists.)
        static bool GradedKind(PawnKindDef k)
        {
            if (k == null || k.race == null) return false;
            bool v;
            if (gradedKinds.TryGetValue(k, out v)) return v;
            v = false;
            try
            {
                ThingDef d = k.race;
                if (d.race != null && d.race.body != null && d.race.body.defName.IndexOf("Fish", StringComparison.OrdinalIgnoreCase) >= 0) v = true;
                if (!v) v = SeaExt(d.modExtensions) || SeaExt(k.modExtensions);
                if (!v && d.comps != null)
                    foreach (CompProperties c in d.comps)
                        if (c != null && c.GetType().Name.Contains("SwimHeight")) { v = true; break; }
                if (!v) v = SeaLife.IsAquaticKind(k) || SeaLife.EntryFor(k) != null;       // the last takes in seals, penguins, turtles
            }
            catch (Exception) { }
            gradedKinds[k] = v;
            return v;
        }

        static bool SeaExt(List<DefModExtension> exts)
        {
            if (exts == null) return false;
            foreach (DefModExtension e in exts)
            {
                if (e == null) continue;
                string n = e.GetType().Name;
                if (n.Contains("SeaLife") || n.Contains("AtHomeInWater") || n.Contains("Aquatic")) return true;
            }
            return false;
        }

        // Which creatures have a rarity: animals that live in or by the sea, the great ones of this mod excepted.
        public static bool Graded(Pawn p)
        {
            if (p == null || p.RaceProps == null || !p.RaceProps.Animal) return false;
            if (IsBoss(p.def)) return false;
            return GradedKind(p.kindDef) || SeaCreatures.IsAquatic(p);
        }

        static void Spawn_Post(Pawn __instance, bool respawningAfterLoad)
        {
            try
            {
                if (respawningAfterLoad || !Graded(__instance) || Def == null || Of(__instance) != null) return;
                int grade = RollGrade();
                Give(__instance, grade, RollLook(grade));
                Announce(__instance, grade);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the rarity of a sea creature: " + e, 81223492); }
        }

        public static void Give(Pawn p, int grade, int look)
        {
            if (p == null || Def == null || Of(p) != null) return;
            Hediff_FishGrade h = HediffMaker.MakeHediff(Def, p) as Hediff_FishGrade;
            if (h == null) return;
            grade = Clamp(grade);
            h.look = FitLook(grade, look);
            h.Severity = 0.05f + grade * 0.1f;
            p.health.AddHediff(h);
        }

        // An epic or legendary creature has come: say so, once.
        static void Announce(Pawn p, int grade)
        {
            if (grade < Epic || !p.Spawned || Current.ProgramState != ProgramState.Playing) return;
            Map map = p.Map;
            if (map == null || Find.TickManager.TicksGame < 600 || p.Position.Fogged(map)) return;
            if (Find.CurrentMap != map && !map.IsPlayerHome) return;
            if (grade < Legendary && !(p is FishPawn)) return;          // epic: only the fish are worth a line
            bool legend = grade >= Legendary;
            Messages.Message((legend ? "A " : "An ") + p.LabelNoCount + " is here. Its flesh is " + (legend ? "legendary however it is killed." : "epic if it is taken cleanly: by " + MethodLabel(MethodOf(p)) + "."),
                new LookTargets(p), MessageTypeDefOf.PositiveEvent, legend);
        }

        // ---- the best way of taking a creature

        static readonly Dictionary<ThingDef, int> methods = new Dictionary<ThingDef, int>();

        public static int MethodOf(Pawn p) { return p == null ? Harpoon : MethodOfRace(p.def); }

        public static int MethodOfRace(ThingDef race)
        {
            if (race == null) return Harpoon;
            FishInfo f = FishKinds.OfRace(race);
            if (f != null) return f.method;
            int m;
            lock (methods) { if (methods.TryGetValue(race, out m)) return m; }
            string n = ((race.defName ?? "") + " " + (race.label ?? "")).ToLowerInvariant();
            float size = race.race == null ? 1f : race.race.baseBodySize;
            bool shore = false;
            try
            {
                foreach (SeaLifeEntry e in SeaLife.Entries) if (e.kind != null && e.kind.race == race && e.shore) { shore = true; break; }
            }
            catch (Exception) { }
            m = MethodByName(n, size, shore);
            lock (methods) { methods[race] = m; }
            return m;
        }

        // The best way of taking a creature, from what it is. Nothing is left to chance; what fits none of the
        // rules below is harpooned, as most things in the water are.
        //   magic     what a point or an edge would spoil: poisonous fish (pierce the skin and the venom runs into
        //             the flesh), jellies and anemones (nothing firm to strike; they burst), and creatures of the
        //             spirit or the abyss
        //   blast     the armoured: a shell or plating turns a harpoon and a blade, and a charge cracks it and
        //             leaves the flesh inside whole
        //   shot      what is taken on the shore or in the air: seals, walruses, penguins, otters, sea birds,
        //             flying fish
        //   melee     what is taken by hand or with a short blade: crabs and other shellfish, octopus and
        //             cuttlefish, turtles, catfish (noodled), and fish too small to harpoon
        //   harpoon   everything else: fish, sharks, rays, eels, whales, serpents
        public static int MethodByName(string n, float size, bool shore)
        {
            n = (n ?? "").ToLowerInvariant();
            if (Has(n, "toxfish", "poison", "venom", "puffer", "fugu", "lionfish", "stonefish", "jelly", "anemone", "man o", "man-o", "siren", "spirit", "ghost", "phantom", "spectral", "eldritch", "void", "abyssal")) return Magic;
            if (Has(n, "armor", "armour", "plated", "ironclad", "placoderm", "dunkleosteus", "ammonite", "nautilus")) return Blast;
            if (shore || Has(n, "seal", "walrus", "penguin", "otter", "gull", "pelican", "albatross", "cormorant", "puffin", "bird", "flying")) return Shot;
            if (Has(n, "crab", "lobster", "crayfish", "shrimp", "prawn", "urchin", "clam", "oyster", "mussel", "scallop", "snail", "conch", "isopod", "octopus", "cuttlefish", "cucumber", "starfish", "turtle", "catfish")) return Blade;
            if (size <= 0.1f) return Blade;
            return Harpoon;
        }

        static bool Has(string n, params string[] words)
        {
            for (int i = 0; i < words.Length; i++) if (n.Contains(words[i])) return true;
            return false;
        }

        // What kind of harm this is: one of the five methods, or -1 for what does not spoil flesh (a keeper's
        // knife at slaughter, surgery, anything that is nobody's doing).
        public static int Classify(DamageInfo d)
        {
            DamageDef def = d.Def;
            if (def == null || !def.harmsHealth) return -1;
            if (def == DamageDefOf.ExecutionCut || def.defName == "SurgicalCut") return -1;
            string dn = (def.defName ?? "").ToLowerInvariant();
            if (def.isExplosive || Has(dn, "bomb", "explos", "flame", "burn", "thump")) return Blast;
            ThingDef w = d.Weapon;
            Pawn by = d.Instigator as Pawn;
            if (w != null && (by == null || w != by.def))
            {
                string wn = ((w.defName ?? "") + " " + (w.label ?? "")).ToLowerInvariant();
                if (Has(wn, "harpoon", "spear", "trident", "javelin", "pilum", "pike", "lance")) return Harpoon;
                if (w.weaponTags != null)
                    for (int i = 0; i < w.weaponTags.Count; i++)
                        if (w.weaponTags[i] != null && w.weaponTags[i].IndexOf("Harpoon", StringComparison.OrdinalIgnoreCase) >= 0) return Harpoon;
                if (w.modExtensions != null)
                    foreach (DefModExtension e in w.modExtensions)
                        if (e != null && e.GetType().Name.IndexOf("Harpoon", StringComparison.OrdinalIgnoreCase) >= 0) return Harpoon;
                if (Has(wn, "staff", "wand", "tome", "grimoire", "scepter", "sceptre", "orb", "magic", "arcane", "spell")) return Magic;
            }
            if (Has(dn, "magic", "arcane", "spell", "mana", "psy", "holy", "curse", "eldritch", "frostray", "lightning", "tm_", "isekai")) return Magic;
            string pack = def.modContentPack == null ? "" : (def.modContentPack.PackageId ?? "").ToLowerInvariant();
            if (Has(pack, "magic", "isekai", "psycast", "spell", "arcane")) return Magic;
            try
            {
                // done by a person with no weapon in the matter and a power in use: a psycast, a spell, a skill
                if (w == null && by != null && by.RaceProps != null && by.RaceProps.Humanlike && by.CurJob != null && by.CurJob.ability != null) return Magic;
            }
            catch (Exception) { }
            return def.isRanged ? Shot : Blade;
        }

        static void Damage_Post(Pawn __instance, DamageInfo __0, float __1)
        {
            try
            {
                if (__1 <= 0f || __instance == null) return;
                PitWays.OnDamage(__instance, __0);           // the redesign's ways: venom, grip, ink, spines... (PitWays.cs)
                // what a creature with a counterpart does to what it bites (Counterparts.cs)
                Pawn by = __0.Instigator as Pawn;
                if (by != null && by != __instance)
                {
                    Shown a = Known(by);
                    if (a != null && a.look > Plain) Counterparts.OnHit(by, a.look, __instance, __0);
                }
                Shown s = Known(__instance);
                if (s == null) return;
                Hediff_FishGrade h = Of(__instance);
                if (h == null) return;
                int m = Classify(__0);
                if (m >= 0) h.taken[m] += __1;
                if (s.look > Plain) Counterparts.OnHurt(__instance, s.look, __0);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] counting how a creature was hurt: " + e, 81223711); }
        }

        // WHILE IT DIES: anything with a grade made during the death itself (Ocean Floor can leave a sea creature's
        // meat where it died) is of its flesh grade. Runs after Kill_Pre, which records the kill; the finalizer
        // puts things back however the death ended.
        static void KillGrade_Pre(Pawn __instance, out int __state)
        {
            __state = -2;
            try
            {
                if (__instance == null || __instance.Dead || CompFishGrade.nextGrade >= 0) return;
                if (Of(__instance) == null) return;
                __state = -1;
                CompFishGrade.nextGrade = FleshGrade(__instance);
                CompFishGrade.nextLook = Plain;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the grade of a dying creature's flesh: " + e, 81223742); }
        }

        static void KillGrade_Fin(int __state)
        {
            if (__state == -2) return;
            CompFishGrade.nextGrade = -1;
            CompFishGrade.nextLook = -1;
        }

        static void Kill_Pre(Pawn __instance, DamageInfo? __0)
        {
            try
            {
                if (__instance == null || __instance.Dead || !__0.HasValue) return;
                bool known;
                lock (gate) { known = shown.ContainsKey(__instance.thingIDNumber); }
                if (!known) return;
                Hediff_FishGrade h = Of(__instance);
                if (h != null) h.killedBy = Classify(__0.Value);
                if (h != null && h.look > Plain) Counterparts.OnDeath(__instance, h.look);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] how a creature was killed: " + e, 81223712); }
        }

        // How far its flesh has fallen: steps of quality lost to a messy kill, before its rarity's limit.
        static int StepsLost(Hediff_FishGrade h, int method)
        {
            float own = 0f, other = 0f, all = 0f;
            for (int i = 0; i < Methods; i++) all += h.taken[i];
            if (all <= 0f && h.killedBy < 0) return 0;
            float blow = Mathf.Max(1f, all * 0.5f);            // the killing blow counts again
            for (int i = 0; i < Methods; i++)
            {
                float t = h.taken[i] + (h.killedBy == i ? blow : 0f);
                if (i == method) own += t;
                else other += t * (i == Blast ? 2f : 1f);
            }
            if (own + other <= 0f) return 0;
            float share = own / (own + other);
            return share >= 0.6f ? 0 : share >= 0.25f ? 1 : 2;
        }

        static int MaxLoss(int grade) { return grade == Uncommon ? 1 : grade == Rare ? 2 : grade == Epic ? 1 : 0; }

        // The quality of the flesh of this creature as it stands (its rarity, less what a messy kill has cost).
        public static int FleshGrade(Pawn p)
        {
            Hediff_FishGrade h = Of(p);
            if (h == null) return Common;
            int g = h.Grade;
            return Clamp(g - Math.Min(StepsLost(h, MethodOf(p)), MaxLoss(g)));
        }

        // Meat cut from a sea creature has the quality of its kill. (A fish animal gives fish: FishPawn.)
        static IEnumerable<Thing> Butcher_Post(IEnumerable<Thing> __result, Pawn __instance)
        {
            if (__result == null || __instance is FishPawn) return __result;
            Hediff_FishGrade h = null;
            try { h = Of(__instance); } catch (Exception) { }
            if (h == null) return __result;
            var made = new List<Thing>();
            int q = Common;
            try { q = FleshGrade(__instance); } catch (Exception) { }
            CompFishGrade.nextGrade = q;
            CompFishGrade.nextLook = Plain;
            try { made.AddRange(__result); }
            finally { CompFishGrade.nextGrade = -1; CompFishGrade.nextLook = -1; }
            // and stamped on afterwards, for meat another mod made outside that window
            for (int i = 0; i < made.Count; i++)
            {
                CompFishGrade c = made[i] == null ? null : made[i].TryGetComp<CompFishGrade>();
                if (c != null) { c.grade = q; c.look = Plain; }
            }
            try { Ink.FromBody(__instance, made); }          // INK (Ink.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] ink from a sea creature: " + e, 81223816); }
            return made;
        }

        static string Lines(Pawn p)
        {
            Hediff_FishGrade h = Of(p);
            if (h == null) return null;
            int g = h.Grade, q = FleshGrade(p), m = MethodOf(p);
            string s = "Rarity: " + GradeLabel(g);
            string cp = Counterparts.Summary(h.look);
            if (cp != null) s += "\nCounterpart: " + cp;
            if (p is FishPawn || p.RaceProps.meatDef != null)
                s += "\nFlesh quality: " + GradeLabel(q) + (q < g ? " (spoiled by a messy kill)" : g >= Legendary ? " (always)" : "")
                    + "\nBest taken by: " + MethodLabel(m);
            return s;
        }

        static void Inspect_Post(Pawn __instance, ref string __result)
        {
            try
            {
                bool known;
                lock (gate) { known = shown.ContainsKey(__instance.thingIDNumber); }
                if (!known) return;
                string s = Lines(__instance);
                if (s == null) return;
                __result = __result.NullOrEmpty() ? s : __result.TrimEnd('\n', '\r', ' ') + "\n" + s;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a creature's rarity, when selected: " + e, 81223713); }
        }

        static void CorpseInspect_Post(Corpse __instance, ref string __result)
        {
            try
            {
                Pawn p = __instance == null ? null : __instance.InnerPawn;
                if (p == null) return;
                string s = Lines(p);
                if (s == null) return;
                __result = __result.NullOrEmpty() ? s : __result.TrimEnd('\n', '\r', ' ') + "\n" + s;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a carcass's rarity, when selected: " + e, 81223714); }
        }

        // ---- ISEKAI LEVELING: rank, elite and level follow rarity.

        static bool ikAsked;
        static Type ikComp;
        static PropertyInfo ikRank;
        static MethodInfo ikSetRank, ikSetElite;
        static FieldInfo ikHas, ikLevel;
        static readonly float[] ikLevelBy = { 1f, 1f, 1f, 1.25f, 1.6f, 2.2f, 3f };

        public static bool IsekaiLoaded
        {
            get
            {
                if (!ikAsked)
                {
                    ikAsked = true;
                    try
                    {
                        ikComp = AccessTools.TypeByName("IsekaiLeveling.MobRanking.MobRankComponent");
                        if (ikComp != null)
                        {
                            ikRank = AccessTools.Property(ikComp, "Rank");
                            ikSetRank = AccessTools.Method(ikComp, "SetRankOverride");
                            ikSetElite = AccessTools.Method(ikComp, "SetEliteOverride");
                            ikHas = AccessTools.Field(ikComp, "hasRankOverride");
                            ikLevel = AccessTools.Field(ikComp, "currentLevel");
                            if (ikRank == null || ikSetRank == null) ikComp = null;
                            Log.Message("[Open Seas] rarity: Isekai Leveling " + (ikComp == null ? "found, but its ranks could not be reached." : "found; ranks and levels follow rarity."));
                        }
                    }
                    catch (Exception e) { ikComp = null; Log.Warning("[Open Seas] rarity: Isekai Leveling: " + e.Message); }
                }
                return ikComp != null;
            }
        }

        public static void Isekai(Pawn p, int grade)
        {
            int bump = Clamp(grade) - Common;
            if (bump <= 0 || !IsekaiLoaded || p == null) return;
            ThingComp c = null;
            List<ThingComp> comps = p.AllComps;
            for (int i = 0; i < comps.Count; i++) if (ikComp.IsInstanceOfType(comps[i])) { c = comps[i]; break; }
            if (c == null) return;
            if (ikHas != null && ikHas.FieldType == typeof(bool) && (bool)ikHas.GetValue(c)) return;        // someone has set its rank by hand
            object cur = ikRank.GetValue(c, null);
            if (cur == null) return;
            int r = Convert.ToInt32(cur);
            int levelWas = ikLevel != null && ikLevel.FieldType == typeof(int) ? (int)ikLevel.GetValue(c) : -1;
            if (r < 8)
            {
                int to = Math.Min(8, r + bump);         // SSS at most; the rank above that is not for animals
                ikSetRank.Invoke(c, new object[] { Enum.ToObject(cur.GetType(), to) });
            }
            if (grade >= Epic && ikSetElite != null) ikSetElite.Invoke(c, new object[] { true });
            if (levelWas > 0)
            {
                int now = (int)ikLevel.GetValue(c);
                if (now == levelWas) ikLevel.SetValue(c, Mathf.Max(levelWas + bump, Mathf.RoundToInt(levelWas * ikLevelBy[Clamp(grade)])));
            }
            if (p.health != null) p.health.Notify_HediffChanged(null);
        }

        // ---- what is known of each creature, for the threads that prepare pawns for drawing: they only look
        // things up here (shown) and in what is made (mats); the rest is done in MainThread.

        class Shown { public Pawn pawn; public int grade, look; public float scale; public string prefix; }

        static readonly object gate = new object();
        static readonly Dictionary<int, Shown> shown = new Dictionary<int, Shown>();
        static readonly Dictionary<Material, Material>[] mats = NewMats();
        static readonly List<Material> pendingMat = new List<Material>();
        static readonly List<int> pendingLook = new List<int>();

        static Dictionary<Material, Material>[] NewMats()
        {
            var a = new Dictionary<Material, Material>[Looks];
            for (int i = 0; i < Looks; i++) a[i] = new Dictionary<Material, Material>();
            return a;
        }

        public static void Note(Pawn p, int grade, int look)
        {
            if (p == null) return;
            var s = new Shown { pawn = p, grade = Clamp(grade), look = look < 0 || look >= Looks ? Plain : look };
            s.scale = ScaleOf(s.grade, s.look);
            s.prefix = Prefix(s.grade, s.look);
            lock (gate)
            {
                if (shown.Count > 3000)
                {
                    var gone = new List<int>();
                    foreach (KeyValuePair<int, Shown> kv in shown) if (kv.Value.pawn == null || kv.Value.pawn.Discarded) gone.Add(kv.Key);
                    for (int i = 0; i < gone.Count; i++) shown.Remove(gone[i]);
                }
                shown[p.thingIDNumber] = s;
            }
        }

        public static void Forget(Pawn p)
        {
            if (p == null) return;
            lock (gate)
            {
                Shown s;
                if (shown.TryGetValue(p.thingIDNumber, out s) && s.pawn == p) shown.Remove(p.thingIDNumber);
            }
        }

        // The counterpart of a creature on a map (Plain if none, or not a sea creature). Safe from any thread.
        public static int CounterpartOf(Pawn p)
        {
            Shown s = p == null ? null : Known(p);
            return s == null ? Plain : s.look;
        }

        static Shown Known(Pawn p)
        {
            Shown s;
            lock (gate)
            {
                if (shown.Count == 0 || !shown.TryGetValue(p.thingIDNumber, out s)) return null;
            }
            return s.pawn == p ? s : null;
        }

        static void Name_Post(Pawn __0, ref string __result)
        {
            try
            {
                if (__0 == null || __result == null) return;
                Shown s = Known(__0);
                if (s == null || __result.StartsWith(s.prefix)) return;
                __result = s.prefix + " " + __result;
            }
            catch { }
        }

        // Only the parts that hang straight off the root (the body) are scaled, so nothing is scaled twice.
        static void Scale_Post(PawnRenderNode __0, PawnDrawParms __1, ref Vector3 __result)
        {
            try
            {
                Pawn p = __1.pawn;
                if (p == null || __0 == null || __0.parent == null || __0.parent.parent != null) return;
                Shown s = Known(p);
                if (s == null || s.scale == 1f) return;
                __result = new Vector3(__result.x * s.scale, __result.y, __result.z * s.scale);
            }
            catch { }
        }

        static void Part_Post(PawnDrawParms __1, ref Material __result)
        {
            try
            {
                Pawn p = __1.pawn;
                if (__result == null || p == null) return;
                Shown s = Known(p);
                if (s == null || s.look <= Plain) return;
                int look = s.look;
                lock (gate)
                {
                    Material v;
                    if (mats[look].TryGetValue(__result, out v)) { __result = v; return; }
                    for (int i = 0; i < pendingMat.Count; i++) if (pendingMat[i] == __result && pendingLook[i] == look) return;
                    pendingMat.Add(__result); pendingLook.Add(look);
                }
            }
            catch { }
        }

        // Called every frame from the main thread: repaint what was asked for, two pictures a frame at most.
        public static void MainThread()
        {
            for (int n = 0; n < 2; n++)
            {
                Material m; int look;
                lock (gate)
                {
                    if (pendingMat.Count == 0) return;
                    m = pendingMat[0]; look = pendingLook[0];
                    pendingMat.RemoveAt(0); pendingLook.RemoveAt(0);
                }
                Material v = Make(m, look);
                lock (gate) { mats[look][m] = v; }
            }
        }

        // For what is drawn on the main thread already (a fish lying on the ground): the repainted material at once.
        public static Material VariantNow(Material m, int look)
        {
            if (m == null || look <= Plain || look >= Looks) return m;
            Material v;
            lock (gate) { if (mats[look].TryGetValue(m, out v)) return v; }
            v = Make(m, look);
            lock (gate) { mats[look][m] = v; }
            return v;
        }

        static Material Make(Material m, int look)
        {
            try
            {
                Texture2D tex = m.mainTexture as Texture2D;
                if (tex == null) return m;
                Texture2D painted = Repaint(tex, look);
                if (painted == null) return m;
                var req = new MaterialRequest(painted, m.shader, m.color);
                return MaterialPool.MatFrom(req);
            }
            catch (Exception e)
            {
                Log.ErrorOnce("[Open Seas] repainting a rare creature: " + e, 81223493);
                return m;
            }
        }

        // ---- the paint

        const int MaxSide = 512;

        static Texture2D Repaint(Texture2D src, int look)
        {
            int w = src.width, h = src.height;
            if (w <= 0 || h <= 0) return null;
            int big = Mathf.Max(w, h);
            if (big > MaxSide) { w = Mathf.Max(1, w * MaxSide / big); h = Mathf.Max(1, h * MaxSide / big); }
            RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
            RenderTexture was = RenderTexture.active;
            Texture2D copy;
            try
            {
                Graphics.Blit(src, rt);
                RenderTexture.active = rt;
                copy = new Texture2D(w, h, TextureFormat.RGBA32, false);
                copy.ReadPixels(new Rect(0f, 0f, w, h), 0, 0);
            }
            finally
            {
                RenderTexture.active = was;
                RenderTexture.ReleaseTemporary(rt);
            }
            Color32[] px = copy.GetPixels32();
            int seed = look * 7919;
            string name = src.name ?? "";
            for (int i = 0; i < name.Length; i++) seed = unchecked(seed * 31 + name[i]);
            var rng = new System.Random(seed);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int at = y * w + x;
                    Color32 c = px[at];
                    if (c.a == 0) continue;
                    Color o = Tone(new Color(c.r / 255f, c.g / 255f, c.b / 255f), look, x / (float)w, y / (float)h);
                    px[at] = new Color32((byte)(Mathf.Clamp01(o.r) * 255f), (byte)(Mathf.Clamp01(o.g) * 255f), (byte)(Mathf.Clamp01(o.b) * 255f), c.a);
                }
            if (look == Scarred) Slashes(px, w, h, rng, 4);
            if (look == Nicked) Slashes(px, w, h, rng, 2);
            if (look == Crooked) Slashes(px, w, h, rng, 1);
            if (look == Sickly) Blotches(px, w, h, rng, 9, new Color(0.36f, 0.4f, 0.22f), 0.55f, 1f);
            if (look == Blackened) Blotches(px, w, h, rng, 6, new Color(0.2f, 0.3f, 0.45f), 0.3f, 1f);
            if (look == Pale) Blotches(px, w, h, rng, 4, new Color(1f, 0.78f, 0.8f), 0.35f, 1f);
            if (look == Mutant)
            {
                Blotches(px, w, h, rng, 7, new Color(0.56f, 0.3f, 0.66f), 0.6f, 1.1f);
                Blotches(px, w, h, rng, 6, new Color(0.7f, 0.86f, 0.3f), 0.55f, 0.6f);
            }
            if (look == Ember) Blotches(px, w, h, rng, 12, new Color(1f, 0.88f, 0.35f), 0.85f, 0.4f);
            if (look == Abyssal) Blotches(px, w, h, rng, 14, new Color(0.35f, 1f, 0.92f), 0.9f, 0.3f);
            if (look == Spotted) Blotches(px, w, h, rng, 18, new Color(0.14f, 0.15f, 0.18f), 0.55f, 0.45f);
            if (look == Spined) Blotches(px, w, h, rng, 22, new Color(0.12f, 0.1f, 0.1f), 0.8f, 0.22f);
            if (look == Serrated) Slashes(px, w, h, rng, 2);
            if (look == Frenzied) Slashes(px, w, h, rng, 3);
            if (look == Electric) Blotches(px, w, h, rng, 10, new Color(0.75f, 0.95f, 1f), 0.9f, 0.32f);
            if (look == Luminous) Blotches(px, w, h, rng, 10, new Color(0.85f, 1f, 0.55f), 0.9f, 0.4f);
            if (look == Ancient) Blotches(px, w, h, rng, 14, new Color(0.84f, 0.82f, 0.74f), 0.85f, 0.5f);
            if (look == Phantom) Blotches(px, w, h, rng, 8, new Color(0.45f, 0.55f, 0.66f), 0.45f, 0.9f);
            if (look == Stormborn) Blotches(px, w, h, rng, 14, new Color(0.5f, 0.95f, 1f), 0.95f, 0.3f);
            if (look == Crowned) Blotches(px, w, h, rng, 10, new Color(1f, 0.82f, 0.3f), 0.85f, 0.5f);
            if (look == Hardy) Blotches(px, w, h, rng, 6, new Color(0.4f, 0.6f, 0.35f), 0.4f, 0.8f);
            if (look == Crooked || look == Mutant) px = Warp(px, w, h, look, rng);
            copy.SetPixels32(px);
            copy.wrapMode = TextureWrapMode.Clamp;
            copy.filterMode = src.filterMode;
            copy.name = name + "_" + LookLabel(look);
            copy.Apply(true, false);
            return copy;
        }

        // MALFORMED. Crooked: the whole creature bent into a wave along its length. Mutant: swollen and pinched
        // in places. Each pixel is fetched from where it would have been.
        static Color32[] Warp(Color32[] src, int w, int h, int look, System.Random rng)
        {
            var dst = new Color32[src.Length];
            float phase = (float)(rng.NextDouble() * Math.PI * 2.0);
            float a = Mathf.Min(w, h) * (look == Crooked ? 0.055f : 0.03f);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w, v = y / (float)h;
                    float sx, sy;
                    if (look == Crooked)
                    {
                        sx = x + a * 0.5f * Mathf.Sin(v * 6.283f * 1.2f + phase);
                        sy = y + a * Mathf.Sin(u * 6.283f * 1.4f + phase) + a * 0.5f * Mathf.Sin(u * 6.283f * 3.1f);
                    }
                    else
                    {
                        sx = x + a * Mathf.Sin(v * 6.283f * 2.5f + phase) * Mathf.Cos(u * 6.283f * 1.5f);
                        sy = y + a * Mathf.Sin(u * 6.283f * 3.5f + phase);
                    }
                    int ix = Mathf.RoundToInt(sx), iy = Mathf.RoundToInt(sy);
                    dst[y * w + x] = ix < 0 || iy < 0 || ix >= w || iy >= h ? new Color32(0, 0, 0, 0) : src[iy * w + ix];
                }
            return dst;
        }

        static float Lum(Color c) { return c.r * 0.3f + c.g * 0.59f + c.b * 0.11f; }

        static Color Sat(Color c, float by)
        {
            float l = Lum(c);
            return new Color(l + (c.r - l) * by, l + (c.g - l) * by, l + (c.b - l) * by);
        }

        // One pixel's colour under a variant. u runs along the picture, v up it.
        static Color Tone(Color c, int look, float u, float v)
        {
            float l = Lum(c);
            switch (look)
            {
                case Scarred: return Sat(c, 0.7f) * 0.9f;
                case Sickly: return Color.Lerp(Sat(c, 0.45f), new Color(0.55f, 0.62f, 0.45f) * (0.4f + l), 0.45f);
                case Nicked: return Sat(c, 0.85f) * 0.95f;
                case Dull: return Color.Lerp(Sat(c, 0.4f), new Color(0.5f, 0.5f, 0.5f), 0.15f);
                case Glossy: return Sat(c, 1.15f) * 1.08f + new Color(0.02f, 0.02f, 0.02f);
                case Vivid: return Sat(c, 1.55f) * 1.04f;
                case Hefty: return Sat(c, 1.08f) * 0.96f;
                case Crooked: return Sat(c, 0.8f) * 0.95f;
                case Mutant: return Color.Lerp(c, new Color(0.55f, 0.8f, 0.42f) * (0.35f + l), 0.4f);
                case Giant: return Sat(c, 1.25f) * 1.03f;
                case Ember: return Color.Lerp(c, new Color(1f, 0.4f, 0.12f) * (0.3f + l * 1.15f), 0.62f) + new Color(0.25f, 0.12f, 0f) * Mathf.Clamp01((l - 0.6f) * 2.5f);
                case Abyssal:
                {
                    Color deep = Color.Lerp(c * 0.3f, new Color(0.24f, 0.18f, 0.55f) * (0.3f + l), 0.55f);
                    return deep + new Color(0.05f, 0.3f, 0.3f) * Mathf.Clamp01((l - 0.62f) * 2.5f);
                }
                case Gilded: return Color.Lerp(c, new Color(1f, 0.8f, 0.28f) * (0.35f + l * 1.05f), 0.62f);
                case Sapphire: return Color.Lerp(c, new Color(0.45f, 0.68f, 1f) * (0.35f + l * 1.05f), 0.62f);
                case Pale: return Color.Lerp(Sat(c, 0.25f), new Color(1f, 0.96f, 0.94f), 0.68f);
                case Rainbow:
                {
                    float hue = Mathf.Repeat(u * 1.15f + v * 0.35f, 1f);
                    Color bow = Color.HSVToRGB(hue, 0.72f, Mathf.Clamp01(0.3f + l * 0.95f));
                    return Color.Lerp(c, bow, 0.68f);
                }
                case Runt: return Sat(c, 0.9f) * 1.05f;
                case Spotted: return Sat(c, 1.05f);
                case Swift: return Color.Lerp(Sat(c, 1.1f), new Color(0.7f, 0.82f, 0.95f) * (0.4f + l), 0.3f);
                case Striped: return Mathf.Repeat(u * 7f, 1f) < 0.35f ? Sat(c, 1.1f) * 0.55f : Sat(c, 1.1f);
                case Spined: return Sat(c, 0.9f);
                case Bloated: return Color.Lerp(c, new Color(0.92f, 0.82f, 0.7f) * (0.4f + l), 0.3f) * 1.05f;
                case Electric: return Color.Lerp(c, new Color(0.3f, 0.5f, 1f) * (0.35f + l), 0.35f);
                case Serrated: return Color.Lerp(Sat(c, 1.2f) * 0.9f, new Color(0.6f, 0.2f, 0.18f), 0.15f);
                case Hardy: return Color.Lerp(c, new Color(0.45f, 0.62f, 0.38f) * (0.4f + l), 0.2f);
                case Luminous: return Color.Lerp(c * 1.15f, new Color(0.8f, 1f, 0.7f), 0.2f);
                case Ironclad: return Color.Lerp(c, new Color(0.55f, 0.58f, 0.62f) * (0.3f + l), 0.7f) + new Color(0.15f, 0.15f, 0.17f) * Mathf.Clamp01((l - 0.55f) * 2.5f);
                case Frenzied: return Color.Lerp(c, new Color(0.75f, 0.2f, 0.18f) * (0.4f + l), 0.4f);
                case Ancient: return Sat(c, 0.35f) * 0.9f;
                case Colossal: return Sat(c, 1.1f) * 0.92f;
                case Phantom: return Color.Lerp(Sat(c, 0.15f), new Color(0.75f, 0.88f, 0.95f), 0.6f);
                case Stormborn: return Color.Lerp(c, new Color(0.15f, 0.2f, 0.42f) * (0.4f + l), 0.65f);
                case Crowned: return Color.Lerp(c, new Color(0.5f, 0.25f, 0.65f) * (0.35f + l), 0.5f);
                case Blackened:
                {
                    Color dark = c * 0.2f;
                    float shine = Mathf.Clamp01((l - 0.6f) * 2.5f);
                    return dark + new Color(0.1f, 0.16f, 0.24f) * shine;
                }
            }
            return c;
        }

        // Raw slashes across the body: a dark line with a paler lip, only where the creature is.
        static void Slashes(Color32[] px, int w, int h, System.Random rng, int count)
        {
            int made = 0;
            for (int tries = 0; tries < count * 30 && made < count; tries++)
            {
                int x0 = rng.Next(w), y0 = rng.Next(h);
                if (px[y0 * w + x0].a < 120) continue;
                made++;
                double ang = rng.NextDouble() * Math.PI;
                float dx = (float)Math.Cos(ang), dy = (float)Math.Sin(ang);
                int len = (int)(Mathf.Max(w, h) * (0.08f + (float)rng.NextDouble() * 0.12f));
                int thick = Mathf.Max(1, Mathf.Max(w, h) / 110);
                for (int s = -len / 2; s <= len / 2; s++)
                {
                    float taper = 1f - Mathf.Abs(s) / (len / 2f + 1f);
                    int t = Mathf.Max(1, Mathf.RoundToInt(thick * (0.4f + taper)));
                    for (int k = -t - 1; k <= t + 1; k++)
                    {
                        int x = Mathf.RoundToInt(x0 + dx * s - dy * k), y = Mathf.RoundToInt(y0 + dy * s + dx * k);
                        if (x < 0 || y < 0 || x >= w || y >= h) continue;
                        int at = y * w + x;
                        Color32 c = px[at];
                        if (c.a < 60) continue;
                        bool lip = Mathf.Abs(k) > t;
                        Color32 to = lip ? new Color32(214, 176, 168, c.a) : new Color32(96, 28, 30, c.a);
                        float mix = lip ? 0.4f : 0.82f;
                        px[at] = new Color32((byte)Mathf.Lerp(c.r, to.r, mix), (byte)Mathf.Lerp(c.g, to.g, mix), (byte)Mathf.Lerp(c.b, to.b, mix), c.a);
                    }
                }
            }
        }

        // Soft patches of another colour, only where the creature is. size: 1 for the usual patch, less for spots.
        static void Blotches(Color32[] px, int w, int h, System.Random rng, int count, Color tint, float strength, float size)
        {
            int made = 0;
            for (int tries = 0; tries < count * 30 && made < count; tries++)
            {
                int x0 = rng.Next(w), y0 = rng.Next(h);
                if (px[y0 * w + x0].a < 120) continue;
                made++;
                int r = Mathf.Max(2, (int)(Mathf.Max(w, h) * (0.03f + (float)rng.NextDouble() * 0.06f) * size));
                for (int y = Mathf.Max(0, y0 - r); y <= Mathf.Min(h - 1, y0 + r); y++)
                    for (int x = Mathf.Max(0, x0 - r); x <= Mathf.Min(w - 1, x0 + r); x++)
                    {
                        float d = Mathf.Sqrt((x - x0) * (x - x0) + (y - y0) * (y - y0)) / r;
                        if (d >= 1f) continue;
                        int at = y * w + x;
                        Color32 c = px[at];
                        if (c.a < 60) continue;
                        float mix = (1f - d * d) * strength;
                        px[at] = new Color32((byte)Mathf.Lerp(c.r, tint.r * 255f, mix), (byte)Mathf.Lerp(c.g, tint.g * 255f, mix), (byte)Mathf.Lerp(c.b, tint.b * 255f, mix), c.a);
                    }
            }
        }

        // ---- for the kitchen: the mean rarity of the fish among these ingredients (common if none carries one).
        public static float MeanGrade(List<Thing> ingredients)
        {
            float sum = 0f, weight = 0f;
            if (ingredients != null)
                for (int i = 0; i < ingredients.Count; i++)
                {
                    Thing t = ingredients[i];
                    CompFishGrade g = t == null ? null : t.TryGetComp<CompFishGrade>();
                    if (g == null) continue;
                    float w = Mathf.Max(1, t.stackCount);
                    sum += Clamp(g.grade) * w; weight += w;
                }
            return weight <= 0f ? Ordinary : sum / weight;
        }
    }

    public class CompProperties_FishGrade : CompProperties
    {
        public bool meat;       // meat of a sea creature: common unless it was cut from something better
        public CompProperties_FishGrade() { compClass = typeof(CompFishGrade); }
    }

    public class CompFishGrade : ThingComp
    {
        public int grade = FishGrade.Ordinary;
        public int look = FishGrade.Plain;
        public string caughtBy;         // THE TROPHY BOARD: who landed a legendary one (FisherEye.cs), or null
        public bool fattened;           // FAT FISH (SushiBar.cs): a week in a fed tank has put a step on it already

        // What the next fish made is to be, for flesh cut from a creature that had a rarity of its own; -1 for a roll.
        public static int nextGrade = -1, nextLook = -1;

        bool Meat { get { CompProperties_FishGrade p = props as CompProperties_FishGrade; return p != null && p.meat; } }

        // THE SLICK (Leviathan.cs): a fish newly made and first set down in today's slick is a step rarer.
        bool fresh;
        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            if (!fresh) return;
            fresh = false;
            try
            {
                if (respawningAfterLoad || grade >= FishGrade.Legendary || parent == null || !parent.Spawned) return;
                if (!LeviathanSea.SlickAt(parent.Map, parent.Position)) return;
                grade = FishGrade.Clamp(grade) + 1;
                look = FishGrade.RollLook(grade);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a fish out of the slick: " + e, 81223613); }
        }

        public override void PostPostMake()
        {
            base.PostPostMake();
            if (nextGrade >= 0)
            {
                grade = FishGrade.Clamp(nextGrade);
                look = FishGrade.FitLook(grade, nextLook >= 0 ? nextLook : FishGrade.RollLook(grade));
                return;
            }
            if (Meat) { grade = FishGrade.Common; look = FishGrade.Plain; return; }
            fresh = true;
            grade = FishGrade.RollGrade();
            look = FishGrade.RollLook(grade);
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref grade, "osGrade", FishGrade.Ordinary);
            Scribe_Values.Look(ref look, "osLook", FishGrade.Plain);
            Scribe_Values.Look(ref caughtBy, "osCaughtBy");
            Scribe_Values.Look(ref fattened, "osFattened");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                grade = FishGrade.Clamp(grade);             // "trash" and "poor" fish of an older version are common now
                look = FishGrade.FitLook(grade, look);
            }
        }

        public override string TransformLabel(string label)
        {
            if (!Meat && LiveFish.HasLive(parent.def)) label += " sashimi";         // the flesh of a fish that is caught alive (LiveFish.cs)
            return label + " (" + FishGrade.Words(grade, look) + ")";
        }

        public override bool AllowStackWith(Thing other)
        {
            CompFishGrade o = other == null ? null : other.TryGetComp<CompFishGrade>();
            return o != null && o.grade == grade && o.look == look && o.fattened == fattened && (o.caughtBy ?? "") == (caughtBy ?? "");
        }

        public override void PostSplitOff(Thing piece)
        {
            base.PostSplitOff(piece);
            CompFishGrade o = piece == null ? null : piece.TryGetComp<CompFishGrade>();
            if (o != null) { o.grade = grade; o.look = look; o.fresh = false; o.caughtBy = caughtBy; o.fattened = fattened; }
        }

        public override float GetStatFactor(StatDef stat)
        {
            if (stat != StatDefOf.MarketValue) return 1f;
            Counterpart c = Counterparts.Get(look);
            return FishGrade.ValueFactor(grade) * (c == null ? 1f : c.value);
        }

        // The quality, and under it the way of taking the creature that keeps it.
        public override string CompInspectStringExtra()
        {
            string s = "Quality: " + FishGrade.Words(grade, look);
            if (grade > FishGrade.Common) s += " (worth " + FishGrade.ValueFactor(grade).ToStringPercent() + " of the usual" + (grade >= FishGrade.Epic ? "; a dish of it is judged finer" : "") + ")";
            if (fattened) s += ". Fattened in the tank";
            int m = FishGrade.MethodOfItem(parent.def);
            if (m >= 0) s += "\nBest taken by: " + FishGrade.MethodLabel(m);
            return s;
        }

        // RESCUE THE CATCH (ColdChain.cs): a live fish out of its tank can be sent back with one click.
        static Texture2D rescueIcon;
        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetGizmosExtra()) yield return g;
            bool show = false;
            try { show = Alert_ColdChain.OutOfWater(parent); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] rescue the catch: " + e, 81223655); }
            if (!show) yield break;
            if (rescueIcon == null) rescueIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/FishTank", false) ?? BaseContent.BadTex;
            yield return new Command_Action
            {
                defaultLabel = "Back in the tank",
                defaultDesc = "Send the nearest colonist who can haul to carry this live fish to the nearest tank with room, or to an ice box if no tank has any. A live fish out of the water stops being live within the hour.",
                icon = rescueIcon,
                action = delegate { Alert_ColdChain.Rescue(parent); }
            };
        }

        // Lying on the ground, the repainted picture goes over the plain one.
        public override void PostPrintOnto(SectionLayer layer)
        {
            base.PostPrintOnto(layer);
            if (look <= FishGrade.Plain || look == FishGrade.Hefty || look == FishGrade.Giant) return;
            try
            {
                Graphic g = parent.Graphic;
                if (g == null) return;
                Material m = g.MatSingleFor(parent);
                Material v = FishGrade.VariantNow(m, look);
                if (v == null || v == m) return;
                Vector3 c = parent.TrueCenter();
                c.y += 0.004f;
                Printer_Plane.PrintPlane(layer, c, g.drawSize, v, 0f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] printing a rare fish: " + e, 81223494); }
        }
    }

    // The rarity of a sea creature. Its severity is its rarity (0.25 common to 0.65 legendary); the stages are in
    // the def. It also keeps count of how the creature has been hurt, by method, for the quality of its flesh.
    public class Hediff_FishGrade : Hediff
    {
        public int look;
        public float[] taken = new float[FishGrade.Methods];
        public int killedBy = -1;
        public bool ranked;             // ISEKAI: its rank there has been raised for its rarity
        public bool seen;               // (not saved) it has been here for one sweep already

        public int Grade { get { return FishGrade.Clamp((int)(Severity * 10f + 0.001f)); } }

        // its rarity's stage, with what its counterpart does merged in (Counterparts.Stage)
        public override HediffStage CurStage { get { return Counterparts.Stage(base.CurStage, Grade, look); } }

        public override string LabelInBrackets
        {
            get
            {
                string b = base.LabelInBrackets;
                string l = FishGrade.LookLabel(look);
                if (l.Length == 0) return b;
                return b.NullOrEmpty() ? l : b + ", " + l;
            }
        }

        public override void PostAdd(DamageInfo? dinfo)
        {
            base.PostAdd(dinfo);
            FishGrade.Note(pawn, Grade, look);
        }

        public override void PostRemoved()
        {
            base.PostRemoved();
            FishGrade.Forget(pawn);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref look, "osLook", 0);
            Scribe_Values.Look(ref killedBy, "osKilledBy", -1);
            Scribe_Values.Look(ref ranked, "osRanked", false);
            if (taken == null || taken.Length != FishGrade.Methods) taken = new float[FishGrade.Methods];
            for (int i = 0; i < taken.Length; i++) Scribe_Values.Look(ref taken[i], "osTaken" + i, 0f);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                look = FishGrade.FitLook(Grade, look);
                FishGrade.Note(pawn, Grade, look);
            }
        }
    }

    // Run by the game when every def has been loaded: only then can the fish be counted and given their rarities.
    [StaticConstructorOnStartup]
    public static class FishGradeSetup
    {
        static FishGradeSetup()
        {
            try { Log.Message("[Open Seas] rarity: " + FishGrade.Attach() + " kinds of fish and the meat of " + FishGrade.AttachMeat() + " kinds of sea creature carry a quality."); }
            catch (Exception e) { Log.Error("[Open Seas] rarity: fish NOT given rarities: " + e); }
            try { HouseLabel.Attach(); }
            catch (Exception e) { Log.Error("[Open Seas] house label: bottles NOT labelled: " + e); }
        }
    }
}
