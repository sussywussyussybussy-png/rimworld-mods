// Swimmer's exhaustion. RimWorld: Waves drains a swimmer's rest in deep water and, when it runs out, anesthetizes
// them on the spot (downed, "sedated" for days) and drowns them 2500 ticks later. Now running out of energy is a
// struggle instead: a "swimmer's exhaustion" condition grows while they keep swimming on empty (slower, clumsier,
// then slipping under between breaths, which feeds Ocean Overhaul's drowning) and fades once they rest on a boat,
// on land or with something that keeps them afloat (the raft mod's Float counts). Nobody falls asleep in deep water.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class Exhaustion
    {
        static HediffDef exhaustion, drowning;
        static ThingDef floatDef;
        static Func<TerrainDef, bool> isDeep;
        static Func<Pawn, bool> keepsAfloat;
        static MethodInfo waterBreathing;
        [ThreadStatic] static int inLimits;
        static bool ready;

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                Type swimming = AccessTools.TypeByName("RimWorldWaves.Swimming");
                Type api = AccessTools.TypeByName("RimWorldWaves.WavesApi");
                if (swimming == null || api == null) { notes.Add("swimmer's exhaustion: Waves not loaded"); return; }
                MethodInfo limits = AccessTools.Method(swimming, "Limits");
                MethodInfo deep = AccessTools.Method(swimming, "IsDeep", new[] { typeof(TerrainDef) });
                MethodInfo afloat = AccessTools.Method(api, "KeepsAfloat", new[] { typeof(Pawn) });
                MethodInfo addAfloat = AccessTools.Method(api, "AddKeepsAfloat");
                MethodInfo anesth = AccessTools.Method(typeof(HealthUtility), "TryAnesthetize");
                MethodInfo sleep = AccessTools.Method(typeof(Need_Rest), "CanInvoluntarilySleep");
                if (limits == null || deep == null || afloat == null || anesth == null)
                { notes.Add("swimmer's exhaustion: Waves changed; not added"); return; }
                isDeep = (Func<TerrainDef, bool>)Delegate.CreateDelegate(typeof(Func<TerrainDef, bool>), deep);
                keepsAfloat = (Func<Pawn, bool>)Delegate.CreateDelegate(typeof(Func<Pawn, bool>), afloat);
                waterBreathing = AccessTools.Method(AccessTools.TypeByName("Mermaid.SpeciesProfile"), "WaterBreathing", new[] { typeof(Pawn) });
                h.Patch(limits, new HarmonyMethod(typeof(Exhaustion), "Limits_Prefix"), null, null, new HarmonyMethod(typeof(Exhaustion), "Limits_Finalizer"));
                var pre = new HarmonyMethod(typeof(Exhaustion), "Anesthetize_Prefix");
                pre.priority = Priority.First;
                h.Patch(anesth, pre);
                if (sleep != null) h.Patch(sleep, null, new HarmonyMethod(typeof(Exhaustion), "Sleep_Post"));
                healthPawnF = AccessTools.Field(typeof(Pawn_HealthTracker), "pawn");
                MethodInfo addH = AccessTools.Method(typeof(Pawn_HealthTracker), "AddHediff", new[] { typeof(Hediff), typeof(BodyPartRecord), typeof(DamageInfo?), typeof(DamageWorker.DamageResult) });
                if (addH != null) { try { h.Patch(addH, new HarmonyMethod(typeof(Exhaustion), "AddHediff_Pre")); } catch (Exception e) { Log.Warning("[Open Seas] sea creatures' drowning: " + e.Message); } }
                if (addAfloat != null)
                {
                    Func<Pawn, bool> wearsFloat = WearsFloat;
                    addAfloat.Invoke(null, new object[] { wearsFloat });
                }
                ready = true;
                notes.Add("swimmer's exhaustion: on");
            }
            catch (Exception e) { Log.Error("[Open Seas] could not add swimmer's exhaustion: " + e); notes.Add("swimmer's exhaustion: FAILED"); }
        }

        static bool WearsFloat(Pawn p)
        {
            if (floatDef == null) floatDef = DefDatabase<ThingDef>.GetNamedSilentFail("MVO_Apparel_Float");
            if (floatDef == null || p == null || p.apparel == null) return false;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++) if (worn[i].def == floatDef) return true;
            return false;
        }

        // Waves tires every swimmer in deep water (all at once, map by map). Sea creatures live there: what it takes
        // from them is given back as it finishes.
        [ThreadStatic] static List<KeyValuePair<Need_Rest, float>> seaRest;
        static void Limits_Prefix(Map __0)
        {
            inLimits++;
            try
            {
                if (seaRest == null) seaRest = new List<KeyValuePair<Need_Rest, float>>();
                seaRest.Clear();
                if (__0 == null) return;
                IReadOnlyList<Pawn> ps = __0.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < ps.Count; i++)
                {
                    Pawn p = ps[i];
                    if (p.needs == null || p.needs.rest == null || !SeaCreatures.IsAquatic(p)) continue;
                    seaRest.Add(new KeyValuePair<Need_Rest, float>(p.needs.rest, p.needs.rest.CurLevel));
                }
            }
            catch { }
        }
        static void Limits_Finalizer()
        {
            if (inLimits > 0) inLimits--;
            try { if (seaRest != null) { foreach (var kv in seaRest) if (kv.Key.CurLevel < kv.Value) kv.Key.CurLevel = kv.Value; seaRest.Clear(); } } catch { }
        }

        static HediffDef airExposure;
        // A water-breathing animal in water - the open sea's surface included, even a deep-only kind brought up by a quest.
        static bool AfloatFish(Pawn p)
        {
            if (p == null || !p.Spawned || p.RaceProps == null || p.RaceProps.Humanlike || Mover.IsVehicle(p)) return false;
            TerrainDef t = p.Position.GetTerrain(p.Map);
            return t != null && t.IsWater;
        }

        // Neither swimmer's exhaustion nor drowning ever takes hold of a sea creature.
        static FieldInfo healthPawnF;
        static bool AddHediff_Pre(Pawn_HealthTracker __instance, Hediff hediff)
        {
            try
            {
                if (hediff == null || hediff.def == null) return true;
                string n = hediff.def.defName;
                Pawn p = healthPawnF == null ? null : healthPawnF.GetValue(__instance) as Pawn;
                if (n == "AC_AirExposure") return !AfloatFish(p);              // no water-breather suffocates in the sea itself
                if (n != "OS_SwimExhaustion" && n != "AC_Drowning") return true;
                return !SeaCreatures.IsAquatic(p);
            }
            catch { return true; }
        }

        // Waves' "out of energy: anesthetize" becomes another step of exhaustion (Waves calls this every second
        // while the swimmer is on empty).
        static bool Anesthetize_Prefix(Pawn pawn, ref bool __result)
        {
            if (inLimits <= 0 || !ready || pawn == null) return true;
            if (SeaCreatures.IsAquatic(pawn)) { __result = false; return false; }      // a sea creature is never "spent" in the sea
            if (!OpenSeasMod.Settings.exhaustion) return true;
            try
            {
                if (exhaustion == null) exhaustion = DefDatabase<HediffDef>.GetNamedSilentFail("OS_SwimExhaustion");
                if (exhaustion == null) return true;
                // only when it really is on empty in deep water, as the per-second Tick sees it: otherwise Tick takes the
                // condition off again at once and the next call put it back, message and all, over and over (a swimmer
                // held up by something, or a pawn on a deck Waves still counted)
                if (!SpentInDeepWater(pawn)) { __result = false; return false; }
                Hediff hd = pawn.health.hediffSet.GetFirstHediffOfDef(exhaustion);
                if (hd == null)
                {
                    pawn.health.AddHediff(exhaustion);
                    int now = Find.TickManager.TicksGame, last;
                    bool told = toldAt.TryGetValue(pawn.thingIDNumber, out last) && now - last < 5000;
                    toldAt[pawn.thingIDNumber] = now;
                    if (pawn.Faction == Faction.OfPlayer && !told)
                        Messages.Message(pawn.LabelShort + " is exhausted and struggling to stay afloat. Get them to a boat, to land or into a float.",
                            pawn, MessageTypeDefOf.NegativeHealthEvent, true);
                }
                else hd.Severity = Math.Min(1f, hd.Severity + 0.006f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] exhaustion: " + e, 81223001); return true; }
            __result = false;
            return false;
        }

        // Nobody dozes off while treading water.
        static void Sleep_Post(Pawn pawn, ref bool __result)
        {
            if (__result && ready && InDeepWater(pawn)) __result = false;
        }

        public static bool KeepsAfloat(Pawn p) { return keepsAfloat != null && keepsAfloat(p); }

        static readonly Dictionary<int, int> toldAt = new Dictionary<int, int>();

        // swimming on empty: deep water, nothing holding it up, no rest left
        static bool SpentInDeepWater(Pawn p)
        {
            return InDeepWater(p) && !KeepsAfloat(p) && p.needs != null && p.needs.rest != null && p.needs.rest.CurLevel <= 0.02f;
        }

        public static float WaterBreathing(Pawn p)
        {
            if (waterBreathing == null) return 0f;
            try { return (float)waterBreathing.Invoke(null, new object[] { p }); } catch { return 0f; }
        }

        // Deep water by Waves' own test (it is what swimmers drown in); without Waves, water named deep.
        public static bool IsDeep(TerrainDef t)
        {
            if (t == null) return false;
            if (isDeep != null) { try { return isDeep(t); } catch { } }
            return t.IsWater && t.defName != null && t.defName.IndexOf("Deep", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static bool InDeepWater(Pawn p)
        {
            if (p == null || !p.Spawned || p.Map == null || p.Flying) return false;
            TerrainDef t = p.Position.GetTerrain(p.Map);
            return t != null && isDeep != null && isDeep(t);
        }

        // Every second (from the map component): recover out of danger; slip under while fully spent.
        public static void Tick(Map map)
        {
            if (!ready || exhaustion == null) return;
            if (drowning == null) drowning = DefDatabase<HediffDef>.GetNamedSilentFail("AC_Drowning");
            if (airExposure == null) airExposure = DefDatabase<HediffDef>.GetNamedSilentFail("AC_AirExposure");
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = pawns.Count - 1; i >= 0; i--)
            {
                Pawn p = pawns[i];
                if (p.health == null) continue;
                if (airExposure != null && AfloatFish(p))
                {
                    Hediff air = p.health.hediffSet.GetFirstHediffOfDef(airExposure);
                    if (air != null) p.health.RemoveHediff(air);
                }
                if (SeaCreatures.IsAquatic(p))
                {
                    Hediff ex = p.health.hediffSet.GetFirstHediffOfDef(exhaustion);
                    if (ex != null) p.health.RemoveHediff(ex);
                    Hediff dr = drowning == null ? null : p.health.hediffSet.GetFirstHediffOfDef(drowning);
                    if (dr != null) p.health.RemoveHediff(dr);
                    continue;
                }
                Hediff hd = p.health.hediffSet.GetFirstHediffOfDef(exhaustion);
                if (hd == null) continue;
                bool onEmpty = SpentInDeepWater(p);
                if (!onEmpty)
                {
                    hd.Severity -= InDeepWater(p) ? 0.012f : 0.03f;    // floating rests slower than lying on deck
                    if (hd.Severity <= 0.001f) p.health.RemoveHediff(hd);
                    continue;
                }
                if (hd.Severity >= 0.7f && drowning != null)
                {
                    float wb = 0f;
                    if (waterBreathing != null) { try { wb = (float)waterBreathing.Invoke(null, new object[] { p }); } catch { } }
                    float d = 0.012f * hd.Severity * Math.Max(0f, 1f - wb);
                    if (d > 0f) HealthUtility.AdjustSeverity(p, drowning, d);
                }
            }
        }
    }
}
