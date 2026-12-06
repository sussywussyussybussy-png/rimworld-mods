// Ocean Floor (we1tall.depths) + Reefkin (pigeaca.reefkin) bridge for RimWorld 1.7.
// C# 5 so it builds with the .NET Framework csc (see build.sh). Every lookup into the two mods is by name and checked:
// if a mod renames something, that one hook is skipped with a warning and everything else keeps working.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OceanBridge
{
    [StaticConstructorOnStartup]
    public static class Bridge
    {
        // Reefkin's stats: the one set both mods now use.
        public static StatDef WaterBreathing;   // AC_WaterBreathing, 0..1
        public static StatDef DepthRating;      // AC_DepthRating, 0..3

        static GeneDef ofGills;
        static Func<Map, bool> ofIsUnderwater, ofIsAbyss;
        static Func<IntVec3, Map, bool> ofInWater;
        static Func<ThingDef, bool> ofBreathesWaterByRace;
        static Type ofDivingGearExt, rkDepthExt;
        static FieldInfo ofDeepRated, rkRating;

        // Water breathing given by Ocean Floor gear while NOT on an Ocean Floor map (there its own air tanks rule).
        static readonly Dictionary<string, float> GearBreathing = new Dictionary<string, float>
        {
            { "DP_Aqualung", 0.6f },          // light set  = Reefkin rebreather suit
            { "DP_DivingHelmet", 0.9f },      // heavy set  = Reefkin dive suit
            { "DP_HardsuitHelmet", 0.95f },   // deep sets  = Reefkin hard suit
            { "DP_ResonanceHelmet", 0.95f },
            { "DP_ExosuitCanopy", 0.95f },
        };

        [ThreadStatic] static int depth; // re-entrancy guard for stat <-> check loops

        static Bridge()
        {
            WaterBreathing = DefDatabase<StatDef>.GetNamedSilentFail("AC_WaterBreathing");
            DepthRating = DefDatabase<StatDef>.GetNamedSilentFail("AC_DepthRating");
            ofGills = DefDatabase<GeneDef>.GetNamedSilentFail("DP_Gills");

            Type du = AccessTools.TypeByName("Depths.DepthsUtility");
            ofIsUnderwater = Del<Func<Map, bool>>(du, "IsUnderwater", typeof(Map));
            ofIsAbyss = Del<Func<Map, bool>>(du, "IsAbyss", typeof(Map));
            ofInWater = Del<Func<IntVec3, Map, bool>>(AccessTools.TypeByName("Depths.KeepToWater"), "InWater", typeof(IntVec3), typeof(Map));
            ofBreathesWaterByRace = Del<Func<ThingDef, bool>>(AccessTools.TypeByName("Depths.OtherMods"), "BreathesWaterByRace", typeof(ThingDef));
            ofDivingGearExt = AccessTools.TypeByName("Depths.DivingGearExtension");
            ofDeepRated = ofDivingGearExt == null ? null : AccessTools.Field(ofDivingGearExt, "deepRated");
            rkDepthExt = AccessTools.TypeByName("Mermaid.AC_DepthRatingExtension");
            rkRating = rkDepthExt == null ? null : AccessTools.Field(rkDepthExt, "rating");

            if (WaterBreathing == null || DepthRating == null)
            {
                Log.Error("[Ocean Bridge] Reefkin's AC_WaterBreathing / AC_DepthRating not found; bridge is off.");
                return;
            }

            var h = new Harmony("local.oceanfloorreefkinbridge");
            int ok = 0, all = 0;
            Patch(h, du, "HasGills", new[] { typeof(Pawn) }, null, "HasGills_Post", ref ok, ref all);
            Patch(h, du, "HasDeepBody", new[] { typeof(Pawn) }, null, "HasDeepBody_Post", ref ok, ref all);
            Patch(h, AccessTools.TypeByName("Depths.SeaEvents"), "Sealed", new[] { typeof(Pawn) }, null, "Sealed_Post", ref ok, ref all);
            Patch(h, AccessTools.TypeByName("Mermaid.HediffGiver_AC_AirExposure"), "OnIntervalPassed", new[] { typeof(Pawn), typeof(Hediff) }, "AirExposure_Pre", null, ref ok, ref all);
            Patch(h, AccessTools.TypeByName("Mermaid.StatWorker_AC_DepthRating"), "GetValueUnfinalized", new[] { typeof(StatRequest), typeof(bool) }, null, "DepthRating_Post", ref ok, ref all);

            // Reefkin water counts as water for Ocean Floor's sea animals: where they wander and stay, and how they are drawn.
            rkSubmerged = CellSubmerged(AccessTools.TypeByName("Mermaid.Api.ReefkinApi"));
            if (rkSubmerged == null) Log.Warning("[Ocean Bridge] Mermaid.Api.ReefkinApi.IsCellSubmerged not found; Ocean Floor fish will not see Reefkin water.");
            Patch(h, AccessTools.TypeByName("Depths.KeepToWater"), "InWater", new[] { typeof(IntVec3), typeof(Map) }, null, "KeepToWater_Post", ref ok, ref all);
            // Swim animation: Depths.Patch_PawnRenderTree_Draw.Prefix asks CompDivingAir.InWater (Ocean Floor's sea only, which also
            // drives its air, pressure and nitrogen). Only while that draw hook runs does it also accept any water fish keep to.
            Type drawHook = AccessTools.TypeByName("Depths.Patch_PawnRenderTree_Draw");
            MethodInfo drawPrefix = drawHook == null ? null : AccessTools.Method(drawHook, "Prefix");
            all++;
            if (drawPrefix != null)
            {
                h.Patch(drawPrefix, new HarmonyMethod(typeof(Bridge), "Drawing_Pre"), null, null, new HarmonyMethod(typeof(Bridge), "Drawing_Fin"));
                ok++;
            }
            else Log.Warning("[Ocean Bridge] could not hook Depths.Patch_PawnRenderTree_Draw.Prefix; skipped.");
            Patch(h, AccessTools.TypeByName("Depths.CompDivingAir"), "InWater", new[] { typeof(Pawn) }, null, "DivingAirInWater_Post", ref ok, ref all);
            Log.Message("[Ocean Bridge] Ocean Floor + Reefkin share Water breathing and Depth rating (" + ok + "/" + all + " hooks).");
        }

        static T Del<T>(Type t, string name, params Type[] args) where T : class
        {
            if (t == null) { Log.Warning("[Ocean Bridge] type for " + name + " not found."); return null; }
            MethodInfo m = AccessTools.Method(t, name, args);
            if (m == null || !m.IsStatic) { Log.Warning("[Ocean Bridge] " + t.Name + "." + name + " not found."); return null; }
            return Delegate.CreateDelegate(typeof(T), m) as T;
        }

        static void Patch(Harmony h, Type t, string name, Type[] args, string pre, string post, ref int ok, ref int all)
        {
            all++;
            MethodInfo m = t == null ? null : AccessTools.Method(t, name, args);
            if (m == null) { Log.Warning("[Ocean Bridge] could not hook " + (t == null ? "?" : t.FullName) + "." + name + "; skipped."); return; }
            h.Patch(m,
                pre == null ? null : new HarmonyMethod(typeof(Bridge), pre),
                post == null ? null : new HarmonyMethod(typeof(Bridge), post));
            ok++;
        }

        // ---------- helpers ----------

        public static bool OnOceanFloorMap(Map map)
        {
            return map != null && ofIsUnderwater != null && ofIsUnderwater(map);
        }

        public static bool InAbyss(Map map)
        {
            return map != null && ofIsAbyss != null && ofIsAbyss(map);
        }

        // Ocean Floor's own rule for a sea animal (Depths.StatPart_WaterDrag.BreathesWater): not humanlike, vacuum resistance 1 in its race.
        public static bool OceanFloorSeaAnimal(Pawn p)
        {
            if (p.RaceProps == null || p.RaceProps.Humanlike || p.def.statBases == null) return false;
            return p.def.statBases.GetStatValueFromList(StatDefOf.VacuumResistance, 0f) >= 1f;
        }

        static float Stat(Pawn p, StatDef s)
        {
            if (depth > 4) return 0f;
            depth++;
            try { return p.GetStatValue(s, true, -1); }
            finally { depth--; }
        }

        static bool DeepRatedReefkinGear(Pawn p)
        {
            if (p.apparel == null || rkDepthExt == null || rkRating == null) return false;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++)
            {
                List<DefModExtension> exts = worn[i].def.modExtensions;
                if (exts == null) continue;
                for (int j = 0; j < exts.Count; j++)
                    if (rkDepthExt.IsInstanceOfType(exts[j]) && Convert.ToSingle(rkRating.GetValue(exts[j])) >= 3f) return true;
            }
            return false;
        }

        // Water breathing that Ocean Floor things give, in Reefkin's terms.
        public static float OceanFloorBreathing(Pawn p, out string why)
        {
            why = null;
            if (OceanFloorSeaAnimal(p)) { why = "Ocean Floor sea creature"; return 1f; }
            if (p.genes != null && ofGills != null && p.genes.HasActiveGene(ofGills)) { why = ofGills.LabelCap + " (Ocean Floor)"; return 1f; }
            if (p.RaceProps != null && p.RaceProps.Humanlike && ofBreathesWaterByRace != null && ofBreathesWaterByRace(p.def)) { why = "water-breathing race (Ocean Floor)"; return 1f; }

            // On Ocean Floor maps its helmets run on their air tanks; elsewhere they count like Reefkin suits.
            if (p.apparel == null || OnOceanFloorMap(p.MapHeld)) return 0f;
            float best = 0f;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++)
            {
                float v = GearValue(worn[i].def);
                if (v > best) { best = v; why = worn[i].def.LabelCap; }
            }
            return best;
        }

        static float GearValue(ThingDef def)
        {
            float v;
            if (GearBreathing.TryGetValue(def.defName, out v)) return v;
            // Unknown Ocean Floor helmet (a later update): judge by its extension.
            if (ofDivingGearExt == null || def.modExtensions == null) return 0f;
            for (int j = 0; j < def.modExtensions.Count; j++)
            {
                if (!ofDivingGearExt.IsInstanceOfType(def.modExtensions[j])) continue;
                if (def.equippedStatOffsets.GetStatOffsetFromList(StatDefOf.VacuumResistance) < 0.5f) return 0f;
                bool deep = ofDeepRated != null && (bool)ofDeepRated.GetValue(def.modExtensions[j]);
                return deep ? 0.95f : 0.9f;
            }
            return 0f;
        }

        // ---------- Ocean Floor reads Reefkin's stats ----------

        // Gills: anyone Reefkin says fully breathes water (its gills gene, its peoples, its suits at 100%).
        static void HasGills_Post(Pawn __0, ref bool __result)
        {
            if (__result || __0 == null || depth > 0) return;
            __result = Stat(__0, WaterBreathing) >= 0.999f;
        }

        // Deep body (pressure of the abyss): Reefkin depth rating 3.
        static void HasDeepBody_Post(Pawn __0, ref bool __result)
        {
            if (__result || __0 == null || depth > 0) return;
            __result = Stat(__0, DepthRating) >= 2.999f;
        }

        // Sealed in an abyss suit (no pressure, no nitrogen): a Reefkin suit rated for the abyss counts.
        static void Sealed_Post(Pawn __0, ref bool __result)
        {
            if (__result || __0 == null) return;
            __result = DeepRatedReefkinGear(__0);
        }

        // ---------- Reefkin reads Ocean Floor ----------

        // Reefkin sees every cell of a map that is not its own as dry; in Ocean Floor's water its sea creatures do not choke.
        static bool AirExposure_Pre(Pawn __0)
        {
            if (__0 == null || !__0.Spawned) return true;
            Map map = __0.Map;
            if (!OnOceanFloorMap(map) || ofInWater == null) return true;
            return !ofInWater(__0.Position, map);
        }

        // Ocean Floor sea animals never feel its pressure (Depths.Pressure.Exposed skips them): rating 3 for Reefkin too.
        static void DepthRating_Post(StatRequest __0, ref float __result)
        {
            Pawn p = __0.Thing as Pawn;
            if (p != null && __result < 3f && OceanFloorSeaAnimal(p)) __result = 3f;
        }

        // ---------- water for Ocean Floor's sea animals ----------

        static Func<IntVec3, Map, bool> rkSubmerged;
        static int drawing; // > 0 while Ocean Floor's swim-animation hook runs (main thread)

        static Func<IntVec3, Map, bool> CellSubmerged(Type api)
        {
            if (api == null) return null;
            foreach (MethodInfo m in api.GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (m.Name != "IsCellSubmerged" || m.ReturnType != typeof(bool)) continue;
                ParameterInfo[] ps = m.GetParameters();
                if (ps.Length != 2) continue;
                if (ps[0].ParameterType == typeof(IntVec3) && ps[1].ParameterType == typeof(Map))
                    return (Func<IntVec3, Map, bool>)Delegate.CreateDelegate(typeof(Func<IntVec3, Map, bool>), m);
                if (ps[0].ParameterType == typeof(Map) && ps[1].ParameterType == typeof(IntVec3))
                {
                    var d = (Func<Map, IntVec3, bool>)Delegate.CreateDelegate(typeof(Func<Map, IntVec3, bool>), m);
                    return (c, map) => d(map, c);
                }
            }
            return null;
        }

        static void KeepToWater_Post(IntVec3 __0, Map __1, ref bool __result)
        {
            if (__result || __1 == null || rkSubmerged == null || !__0.InBounds(__1)) return;
            __result = rkSubmerged(__0, __1);
        }

        static void Drawing_Pre() { drawing++; }
        static Exception Drawing_Fin(Exception __exception) { if (drawing > 0) drawing--; return __exception; }

        static void DivingAirInWater_Post(Pawn __0, ref bool __result)
        {
            if (__result || drawing == 0 || __0 == null || !__0.Spawned || ofInWater == null) return;
            __result = ofInWater(__0.Position, __0.Map); // Ocean Floor's own water test, which now also knows Reefkin water
        }

        public static bool Busy { get { return depth > 0; } }
        public static void Enter() { depth++; }
        public static void Exit() { depth--; }
    }

    // Ocean Floor's sea atlas, removed from play. Depths.SeaAtlas keeps its bookkeeping (it is also the mod's list of
    // sea animals and size tiers, and the "catch" first step counts on it), but nothing of it reaches the player:
    // no messages, research bonus, milestone letters, study order, first step or atlas wording. The button and window
    // go by Patches/RemoveAtlas.xml.
    [StaticConstructorOnStartup]
    public static class AtlasRemoval
    {
        static int quiet; // > 0 while the atlas is talking: its messages and research progress are swallowed

        // English text that names the atlas, rewritten without it. Applied only while the original still names it.
        static readonly Dictionary<string, string> Text = new Dictionary<string, string>
        {
            { "DP_Voyage_Whales_0_Done", "Nobody says much for a while afterwards. Everybody aboard ({0}) will remember it." },
            { "DP_StepsOver", "The colony has a dry home, power, food from the sea, people who dive and a boat that has made her first voyage. From here on the sea is yours to read by yourself.\n\nHints like these can be switched off in the mod's settings." },
            { "DP_Step_Catch", "Research live capture, build a small display tank and give it power and kelp for feed. Then select a small animal and press \"Catch alive\" (the same order is under Architect > Orders): small fry are caught by hand and carried to the tank.\n\nBigger animals need a net gun, the giants a sedative gun and a sea pen." },
            { "DP_HintTissueSample", "The first tissue sample has been taken. In the warm it keeps for a few days; frozen, for as long as you like.\n\nHave it read at a drug lab: the bill is \"read a tissue sample\", and it takes a colonist skilled in Intellectual work. A sample may show the trace of one of the genes its kind of animal carries, or nothing at all. When enough traces of one gene from one kind of animal have been read, a genepack is made of them, the same as any other: keep it in a gene bank and build it into a xenogerm at the gene assembler.\n\nThe cut heals in a few days, and until then that animal gives no second sample: for a steady supply, keep several animals of a kind." },
            { "DP_SettingCalendarTip", "Twelve passages in the sea's year, three to a quadrum, each a few days long: squid, turtles, shoals, jellyfish, glowing nights, mantas, whales, sharks, dolphins, spawning, marine snow, the great whales. While one lasts, what it is named for comes by most days. Switched off, these things come only by chance, as before." },
            { "DP_BottleNaturalistOutcome", "Animals the colony has never seen are described well enough to know them by: {0}." },
        };

        static AtlasRemoval()
        {
            var h = new Harmony("local.oceanfloorreefkinbridge.atlas");
            int ok = 0, all = 0;
            Type atlas = AccessTools.TypeByName("Depths.SeaAtlas");

            // The atlas talking: seeing a new kind, a first catch.
            Wrap(h, atlas, "Scan", ref ok, ref all);
            Wrap(h, atlas, "Notify_Caught", ref ok, ref all);
            // What it would say or give meanwhile.
            PatchAll(h, typeof(Messages), "Message", "Swallow", ref ok, ref all);
            PatchAll(h, typeof(ResearchManager), "AddProgress", "Swallow", ref ok, ref all);
            // Milestone letters and the deepfolk's pearls.
            PatchAll(h, atlas, "CheckMilestone", "Skip", ref ok, ref all);
            // "Study up close" on a wild sea animal.
            Type study = AccessTools.TypeByName("Depths.FloatMenuOptionProvider_StudySeaAnimal");
            PatchAll(h, study, "AppliesInt", "NoBool", ref ok, ref all);
            PatchAll(h, study, "GetSingleOptionFor", "NoOption", ref ok, ref all);
            PatchAll(h, AccessTools.TypeByName("Depths.AtlasStudy"), "Order", "Skip", ref ok, ref all);
            // Text: now, and again whenever a language is (re)loaded.
            PatchAll(h, typeof(LoadedLanguage), "LoadData", null, ref ok, ref all, "Retext");
            ApplyText(LanguageDatabase.activeLanguage);
            ApplyText(LanguageDatabase.defaultLanguage);

            all++;
            if (DropAtlasStep()) ok++;
            Log.Message("[Ocean Bridge] Sea atlas removed (" + ok + "/" + all + " hooks).");
        }

        static void Wrap(Harmony h, Type t, string name, ref int ok, ref int all)
        {
            all++;
            MethodInfo m = t == null ? null : AccessTools.Method(t, name);
            if (m == null) { Log.Warning("[Ocean Bridge] could not hook " + (t == null ? "Depths.SeaAtlas" : t.FullName) + "." + name + "; skipped."); return; }
            h.Patch(m, new HarmonyMethod(typeof(AtlasRemoval), "Hush"), null, null, new HarmonyMethod(typeof(AtlasRemoval), "Unhush"));
            ok++;
        }

        static void PatchAll(Harmony h, Type t, string name, string pre, ref int ok, ref int all, string post = null)
        {
            all++;
            if (t == null) { Log.Warning("[Ocean Bridge] type for " + name + " not found; skipped."); return; }
            int n = 0;
            foreach (MethodInfo m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (m.Name != name || m.IsAbstract || m.IsGenericMethodDefinition) continue;
                h.Patch(m,
                    pre == null ? null : new HarmonyMethod(typeof(AtlasRemoval), pre),
                    post == null ? null : new HarmonyMethod(typeof(AtlasRemoval), post));
                n++;
            }
            if (n == 0) Log.Warning("[Ocean Bridge] could not hook " + t.FullName + "." + name + "; skipped."); else ok++;
        }

        static void Hush() { quiet++; }
        static Exception Unhush(Exception __exception) { if (quiet > 0) quiet--; return __exception; }
        static bool Swallow() { return quiet == 0; }
        static bool Skip() { return false; }
        static bool NoBool(ref bool __result) { __result = false; return false; }
        static bool NoOption(ref FloatMenuOption __result) { __result = null; return false; }
        static void Retext(LoadedLanguage __instance) { ApplyText(__instance); }

        static void ApplyText(LoadedLanguage lang)
        {
            if (lang == null || lang.folderName != "English" || lang.keyedReplacements == null) return;
            foreach (KeyValuePair<string, string> kv in Text)
            {
                LoadedLanguage.KeyedReplacement r;
                if (lang.keyedReplacements.TryGetValue(kv.Key, out r) && r != null && r.value != null
                    && r.value.IndexOf("atlas", StringComparison.OrdinalIgnoreCase) >= 0)
                    r.value = kv.Value;
            }
        }

        // Depths.FirstSteps.Goals is an array of (name, done-check); drop the "Atlas" step.
        static bool DropAtlasStep()
        {
            Type t = AccessTools.TypeByName("Depths.FirstSteps");
            FieldInfo f = t == null ? null : AccessTools.Field(t, "Goals");
            Array goals = f == null ? null : f.GetValue(null) as Array;
            if (goals == null) { Log.Warning("[Ocean Bridge] Ocean Floor's first steps not found; atlas step left in."); return false; }
            int at = -1;
            for (int i = 0; i < goals.Length; i++)
            {
                object g = goals.GetValue(i);
                FieldInfo name = g == null ? null : g.GetType().GetField("Item1");
                if (name != null && (name.GetValue(g) as string) == "Atlas") { at = i; break; }
            }
            if (at < 0) return true; // already gone
            if (!f.IsInitOnly)
            {
                Array shorter = Array.CreateInstance(goals.GetType().GetElementType(), goals.Length - 1);
                for (int i = 0, j = 0; i < goals.Length; i++) if (i != at) shorter.SetValue(goals.GetValue(i), j++);
                f.SetValue(null, shorter);
            }
            else
            {
                // A readonly array cannot be swapped, only filled: close the gap and repeat the last step,
                // which then passes together with itself.
                for (int i = at; i < goals.Length - 1; i++) goals.SetValue(goals.GetValue(i + 1), i);
            }
            return true;
        }
    }

    // "Waterproof" (Defs/Waterproof.xml): full water breathing and depth rating 3 come from the def through the shared
    // stats. The water hazards of either mod that are not decided by those stats are kept off here: cleared when the
    // condition is gained, and refused whenever either mod tries to add one.
    [StaticConstructorOnStartup]
    public static class Waterproof
    {
        static readonly string[] Hazards =
        {
            // Reefkin
            "AC_Drowning", "AC_PressureStrain", "AC_AscentSickness", "AC_DecompressionDebt", "AC_Decompression", "AC_AirExposure",
            // Ocean Floor
            "DP_Pressure", "DP_Saturation", "DP_Bends", "DP_OutOfWater",
        };

        public static HediffDef Def;
        static readonly HashSet<HediffDef> hazards = new HashSet<HediffDef>();

        static Waterproof()
        {
            Def = DefDatabase<HediffDef>.GetNamedSilentFail("OB_Waterproof");
            for (int i = 0; i < Hazards.Length; i++)
            {
                HediffDef d = DefDatabase<HediffDef>.GetNamedSilentFail(Hazards[i]);
                if (d != null) hazards.Add(d);
            }
            if (Def == null) { Log.Error("[Ocean Bridge] OB_Waterproof def missing; waterproof is off."); return; }
            var h = new Harmony("local.oceanfloorreefkinbridge.waterproof");
            int n = 0;
            foreach (MethodInfo m in typeof(HediffSet).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (m.Name != "AddDirect") continue;
                h.Patch(m, new HarmonyMethod(typeof(Waterproof), "AddDirect_Pre"));
                n++;
            }
            if (n == 0) Log.Warning("[Ocean Bridge] HediffSet.AddDirect not found; waterproof only clears hazards when gained.");
            Log.Message("[Ocean Bridge] Waterproof ready (" + hazards.Count + "/" + Hazards.Length + " water hazards known).");
        }

        // Every hediff of a pawn goes through HediffSet.AddDirect; a waterproof pawn refuses the water ones.
        static bool AddDirect_Pre(HediffSet __instance, object[] __args)
        {
            Hediff hd = __args != null && __args.Length > 0 ? __args[0] as Hediff : null;
            if (hd == null || !hazards.Contains(hd.def)) return true;
            return !__instance.HasHediff(Def, false);
        }

        public static void Purge(Pawn p)
        {
            if (p == null || p.health == null || p.health.hediffSet == null) return;
            List<Hediff> all = p.health.hediffSet.hediffs;
            for (int i = all.Count - 1; i >= 0; i--)
                if (hazards.Contains(all[i].def)) p.health.RemoveHediff(all[i]);
        }
    }

    public class HediffCompProperties_Waterproof : HediffCompProperties
    {
        public HediffCompProperties_Waterproof() { compClass = typeof(HediffComp_Waterproof); }
    }

    public class HediffComp_Waterproof : HediffComp
    {
        public override void CompPostPostAdd(DamageInfo? dinfo) { Waterproof.Purge(Pawn); }
    }

    // On AC_WaterBreathing: Ocean Floor genes, races, sea animals, and (off its maps) its diving gear.
    public class StatPart_OceanFloorBreathing : StatPart
    {
        public override void TransformValue(StatRequest req, ref float val)
        {
            Pawn p = req.Thing as Pawn;
            if (p == null) return;
            string why;
            float b = Bridge.OceanFloorBreathing(p, out why);
            if (b > val) val = b;
        }

        public override string ExplanationPart(StatRequest req)
        {
            Pawn p = req.Thing as Pawn;
            if (p == null) return null;
            string why;
            float b = Bridge.OceanFloorBreathing(p, out why);
            return b > 0f ? "Ocean Floor: " + why + ": at least " + b.ToStringPercent() : null;
        }
    }

    // On VacuumResistance: on an Ocean Floor map its water is vacuum, so Reefkin water breathing protects there.
    // In its abyss only with depth rating 3, as Ocean Floor itself crushes the air of gear not built for the deep.
    public class StatPart_WaterBreathingUnderSea : StatPart
    {
        float Value(Pawn p)
        {
            Map map = p.MapHeld;
            if (!Bridge.OnOceanFloorMap(map) || Bridge.Busy) return 0f;
            Bridge.Enter();
            try
            {
                float wb = p.GetStatValue(Bridge.WaterBreathing, true, -1);
                if (wb > 0f && Bridge.InAbyss(map) && p.GetStatValue(Bridge.DepthRating, true, -1) < 2.999f) wb = 0f;
                return wb;
            }
            finally { Bridge.Exit(); }
        }

        public override void TransformValue(StatRequest req, ref float val)
        {
            Pawn p = req.Thing as Pawn;
            if (p == null || Bridge.WaterBreathing == null) return;
            float wb = Value(p);
            if (wb > val) val = wb;
        }

        public override string ExplanationPart(StatRequest req)
        {
            Pawn p = req.Thing as Pawn;
            if (p == null || Bridge.WaterBreathing == null) return null;
            float wb = Value(p);
            return wb > 0f ? "Under the sea, water breathing: at least " + wb.ToStringPercent() : null;
        }
    }
}
