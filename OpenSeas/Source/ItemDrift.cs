// Loose things in the sea. Waves' "drift ashore" (every 400 ticks, every floating item, corpse and downed body at
// sea takes a step toward the nearest shore) is kept exactly as it is - but only near the shore now: within
// ShoreRange cells of land. Farther out, the open sea has them: the current carries them along the prevailing
// direction (faster in rough weather), and swells shove them, or catch and carry them on the crest. What drifts
// into the shore band is then washed ashore by Waves as before; what drifts off the edge of the sea is gone -
// except bodies of your own people and the heart of the sea, which the sea keeps at its edge for you to fetch.
// Unconscious people (not your own) carried off the edge are not killed: they go out into the world, missing.
// What floats is Waves' own rule: corpses, and items of 30 kg or less that aren't in storage.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class ItemDrift
    {
        public const int ShoreRange = 14;
        [ThreadStatic] static bool inWavesDrift;
        static readonly List<Thing> scratch = new List<Thing>();

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                Type sw = AccessTools.TypeByName("RimWorldWaves.Swimming");
                if (sw == null) { notes.Add("item drift: no Waves (open-sea drift only)"); return; }
                MethodInfo drift = AccessTools.Method(sw, "Drift");
                MethodInfo inSea = AccessTools.Method(sw, "InSea");
                if (drift == null || inSea == null) { notes.Add("item drift: Waves' drift not found"); return; }
                h.Patch(drift, new HarmonyMethod(typeof(ItemDrift), "Drift_Pre"), null, null, new HarmonyMethod(typeof(ItemDrift), "Drift_Fin"));
                h.Patch(inSea, null, new HarmonyMethod(typeof(ItemDrift), "InSea_Post"));
                notes.Add("item drift: Waves' drift ashore limited to " + ShoreRange + " cells");
            }
            catch (Exception e) { Log.Error("[Open Seas] item drift setup: " + e); notes.Add("item drift: FAILED"); }
        }

        static void Drift_Pre() { inWavesDrift = true; }
        static Exception Drift_Fin(Exception __exception) { inWavesDrift = false; return __exception; }

        // Waves.Swimming.InSea(Map, ShoreField, IntVec3): while Waves is drifting things ashore, the open sea beyond the
        // shore band doesn't count.
        static void InSea_Post(Map __0, IntVec3 __2, ref bool __result)
        {
            if (!__result || !inWavesDrift || __0 == null || !Sea.IsSeaMap(__0)) return;
            if (FarOut(__0, __2)) __result = false;
        }

        public static bool FarOut(Map map, IntVec3 c)
        {
            return Sea.IsSeaWater(c, map) && SwellField.DistanceToLand(map, c) > ShoreRange;
        }

        // Waves' rule for what floats.
        public static bool Floats(Thing t)
        {
            if (t == null || !t.Spawned || t is Pawn) return false;
            if (ThingListGroupHelper.Includes((ThingRequestGroup)61, t.def) || t.IsInAnyStorage()) return false;
            if (t is Corpse) return true;
            return t.GetStatValue(StatDefOf.Mass, true, -1) <= 30f;
        }

        // Floating things out on open sea water (for the swells to hit).
        public static void AddDrifters(Map map, List<Thing> into)
        {
            if (OpenSeasMod.Settings.itemDrift <= 0.001f || !Sea.IsSeaMap(map)) return;
            List<Thing> items = map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver);
            for (int i = 0; i < items.Count; i++)
            {
                Thing t = items[i];
                if (!Floats(t) || !Sea.IsSeaWater(t.Position, map) || !Bands.InSea(map, t.Position)) continue;
                if (SwellField.DistanceToLand(map, t.Position) <= 2) continue;
                into.Add(t);
            }
        }

        // Every 60 ticks: the current.
        public static void Tick(Events ev)
        {
            Map map = ev.map;
            float k = OpenSeasMod.Settings.itemDrift;
            if (k <= 0.001f || Sea.IsDeckMap(map)) return;
            float I = SwellField.Intensity(map);
            float chance = Mathf.Clamp(0.12f * k * (0.5f + I), 0.02f, 0.9f);
            Vector2 dir = SwellField.DirVector(map, false);
            scratch.Clear();
            scratch.AddRange(map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver));
            for (int i = 0; i < scratch.Count; i++)
            {
                Thing t = scratch[i];
                if (!Floats(t) || !Bands.InSea(map, t.Position) || !FarOut(map, t.Position)) continue;
                if (Carried(ev, t) || !Rand.Chance(chance)) continue;
                Carry(map, t, dir, Keep(t));
            }
            // Bodies floating unconscious drift the same way (Waves brings them in once they're near the shore).
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            scratch.Clear();
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p == null || p.Map != map || !p.Downed || Mover.IsVehicle(p) || LeviathanSea.IsPart(p) || Favor.Untouched(p) || Mover.IsFish(p)) continue;   // (the list holds pawns on ships' decks too: they are not in the sea)
                if (!Bands.InSea(map, p.Position) || !FarOut(map, p.Position) || Carried(ev, p)) continue;
                scratch.Add(p);
            }
            for (int i = 0; i < scratch.Count; i++)
                if (Rand.Chance(chance / Mathf.Sqrt(Mathf.Max(0.3f, ((Pawn)scratch[i]).BodySize)))) Carry(map, scratch[i], dir, KeepPawn((Pawn)scratch[i]));
            scratch.Clear();
        }

        static void Carry(Map map, Thing t, Vector2 dir, bool keep)
        {
            float a = Rand.Range(-0.55f, 0.55f);                // eddies: never quite straight
            Vector2 d = new Vector2(dir.x * Mathf.Cos(a) - dir.y * Mathf.Sin(a), dir.x * Mathf.Sin(a) + dir.y * Mathf.Cos(a));
            IntVec3 step = Mover.StepFor(d);
            if (step == IntVec3.Zero) return;
            IntVec3 to = t.Position + step;
            if (!to.InBounds(map) || !Bands.InSea(map, to))
            {
                if (keep) return;
                Pawn lost = t as Pawn;
                if (lost != null) { LoseToSea(lost); return; }
                t.Destroy(DestroyMode.Vanish);                  // carried out to sea
                return;
            }
            if (!Sea.IsSeaWater(to, map)) return;
            Mover.TryShove(t, step, 1, true);
        }

        // Your colonists, slaves and animals stay at the edge; anyone else unconscious out there can be carried off.
        static bool KeepPawn(Pawn p)
        {
            return p.IsColonist || p.IsSlaveOfColony || p.Faction == Faction.OfPlayer;
        }

        // Carried off the map: not dead, but gone - out into the world, missing. A prisoner is lost to you; anyone else
        // may turn up again with their faction one day.
        static void LoseToSea(Pawn p)
        {
            string who = p.LabelShort;
            bool prisoner = p.IsPrisonerOfColony;
            bool person = p.RaceProps != null && p.RaceProps.Humanlike;
            IntVec3 at = p.Position;
            Map map = p.Map;
            if (p.pather != null) p.pather.StopDead();
            if (p.jobs != null) p.jobs.StopAll();
            if (p.guest != null && prisoner) p.guest.SetGuestStatus(null);
            p.DeSpawn(DestroyMode.Vanish);
            if (!p.Destroyed && !Find.WorldPawns.Contains(p))
                Find.WorldPawns.PassToWorld(p, person ? RimWorld.Planet.PawnDiscardDecideMode.KeepForever : RimWorld.Planet.PawnDiscardDecideMode.Decide);
            if (person)
                Messages.Message(prisoner ? "The prisoner " + who + " was carried out to sea, unconscious, and is lost to you."
                                          : who + " was carried out to sea, unconscious, and is missing.",
                    new LookTargets(at, map), prisoner ? MessageTypeDefOf.NegativeEvent : MessageTypeDefOf.NeutralEvent, true);
        }

        // Kept at the sea's edge rather than lost: your own dead, and the heart of the sea.
        static bool Keep(Thing t)
        {
            if (t.def.defName == "OS_HeartOfTheSea" || FeederLoot.IsLoot(t.def)) return true;
            Corpse c = t as Corpse;
            if (c != null && c.InnerPawn != null && (c.InnerPawn.Faction == Faction.OfPlayer || c.InnerPawn.IsColonist)) return true;
            return false;
        }

        static bool Carried(Events ev, Thing t)
        {
            for (int i = 0; i < ev.carried.Count; i++) if (ev.carried[i].thing == t) return true;
            return false;
        }
    }
}
