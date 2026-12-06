// Seafaring Fix - blasts at sea, and deck guns against As Above So Below.
//
//  - An explosion on a ship's deck (its own small map) used to stay on the deck: nothing in the water or on another
//    ship next to it was touched. Now the same blast also goes off on the sea map around the ship, over every tile
//    of it that lies outside the hull (the deck itself is not hit twice). Through Vehicle Map Framework's own
//    explosion patch, a neighbouring ship's deck under that blast is hit too.
//  - A ship that begins to sink sets off everything explosive aboard (shells, chemfuel, IEDs: anything with an
//    explosive comp, lying anywhere on the deck), one after another over the few seconds before it goes under; each
//    of those blasts spreads off the ship as above.
//  - As Above So Below (stacked map levels) checks every ranged shot for "is the target on another level of this
//    map". For a gun standing on a deck it measured the gun's deck position against the tall sea map, put the gun
//    on the bottom level, refused the shot, and for a forced target printed "Target beyond maximum range" and
//    skipped the game's own order. It now stays out of any shot whose gun or target is on a deck (Vehicle Map
//    Framework handles those).
//  - Diagnostics: a refused forced target on a deck gun writes one line to the log with every number involved.
// C# 5; built into SeafaringFix.DeckWeapons.dll (see build.sh).
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SeafaringFix.DeckWeapons
{
    public static class ShipBlasts
    {
        static MethodInfo doExplosion;
        static ParameterInfo[] doParams;
        static readonly Dictionary<string, FieldInfo> explosionFields = new Dictionary<string, FieldInfo>();
        static FieldInfo killTicksF;
        static MethodInfo detonateM;

        public static void Patch(Harmony h, List<string> notes)
        {
            if (!Vmf.Ready) { notes.Add("ship blasts: off (no Vehicle Map Framework)"); return; }
            foreach (MethodInfo m in typeof(GenExplosion).GetMethods(BindingFlags.Public | BindingFlags.Static))
                if (m.Name == "DoExplosion" && (doExplosion == null || m.GetParameters().Length > doParams.Length)) { doExplosion = m; doParams = m.GetParameters(); }
            MethodInfo start = AccessTools.Method(typeof(Explosion), "StartExplosion");
            if (doExplosion != null && start != null)
            {
                foreach (FieldInfo f in typeof(Explosion).GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)) explosionFields[f.Name] = f;
                h.Patch(start, null, new HarmonyMethod(typeof(ShipBlasts), "Start_Post"));
                notes.Add("deck blasts spread to the sea");
            }
            else notes.Add("deck blasts: game changed, off");

            Type dk = AccessTools.TypeByName("VehicleMapFramework.CompDelayedKill");
            MethodInfo timer = dk == null ? null : AccessTools.Method(dk, "StartKillTimer");
            killTicksF = dk == null ? null : AccessTools.Field(dk, "ticksUntilKilled");
            detonateM = AccessTools.Method(typeof(CompExplosive), "Detonate", new[] { typeof(Map), typeof(bool) });
            MethodInfo tick = AccessTools.Method(typeof(TickManager), "DoSingleTick");
            if (timer != null && detonateM != null && tick != null)
            {
                h.Patch(timer, null, new HarmonyMethod(typeof(ShipBlasts), "Sink_Post"));
                h.Patch(tick, null, new HarmonyMethod(typeof(ShipBlasts), "Tick_Post"));
                notes.Add("sinking ships set off their cargo");
            }
            else notes.Add("sinking cargo: framework changed, off");
        }

        static object F(Explosion e, string name)
        {
            FieldInfo f;
            return explosionFields.TryGetValue(name, out f) ? f.GetValue(e) : null;
        }

        // ------------------------------------------------------------------ the blast off the deck
        static void Start_Post(Explosion __instance, List<Thing> ignoredThings)
        {
            try { Mirror(__instance, ignoredThings); }
            catch (Exception e) { Log.ErrorOnce("[Seafaring Fix] deck blast: " + e, 0x5eab1a57); }
        }

        static void Mirror(Explosion e, List<Thing> ignored)
        {
            Map deck = e.Map;
            if (deck == null || !Vmf.IsDeck(deck)) return;
            Pawn ship = Vmf.VehicleOf(deck);
            if (ship == null || !ship.Spawned || ship.Map == null) return;
            Map sea = ship.Map;
            IntVec3 center = Vmf.ToBase(e.Position, ship);
            float radius = e.radius;
            CellRect hull = ship.OccupiedRect();
            var cells = new List<IntVec3>();
            foreach (IntVec3 c in GenRadial.RadialCellsAround(center, radius, true))
                if (c.InBounds(sea) && !hull.Contains(c)) cells.Add(c);
            if (cells.Count == 0) return;
            var skip = new List<Thing> { ship };
            if (ignored != null) skip.AddRange(ignored);

            var named = new Dictionary<string, object>
            {
                { "center", center }, { "map", sea }, { "radius", radius }, { "damType", e.damType }, { "instigator", e.instigator },
                { "damAmount", F(e, "damAmount") }, { "armorPenetration", F(e, "armorPenetration") }, { "explosionSound", null },
                { "weapon", F(e, "weapon") }, { "projectile", F(e, "projectile") }, { "intendedTarget", F(e, "intendedTarget") },
                { "postExplosionSpawnThingDef", F(e, "postExplosionSpawnThingDef") }, { "postExplosionSpawnChance", F(e, "postExplosionSpawnChance") },
                { "postExplosionSpawnThingCount", F(e, "postExplosionSpawnThingCount") }, { "postExplosionGasType", F(e, "postExplosionGasType") },
                { "postExplosionGasRadiusOverride", F(e, "postExplosionGasRadiusOverride") }, { "postExplosionGasAmount", F(e, "postExplosionGasAmount") },
                { "applyDamageToExplosionCellsNeighbors", F(e, "applyDamageToExplosionCellsNeighbors") },
                { "preExplosionSpawnThingDef", F(e, "preExplosionSpawnThingDef") }, { "preExplosionSpawnChance", F(e, "preExplosionSpawnChance") },
                { "preExplosionSpawnThingCount", F(e, "preExplosionSpawnThingCount") }, { "chanceToStartFire", F(e, "chanceToStartFire") },
                { "damageFalloff", F(e, "damageFalloff") }, { "direction", null }, { "ignoredThings", skip }, { "affectedAngle", null },
                { "doVisualEffects", true }, { "propagationSpeed", F(e, "propagationSpeed") }, { "excludeRadius", F(e, "excludeRadius") },
                { "doSoundEffects", false }, { "postExplosionSpawnThingDefWater", F(e, "postExplosionSpawnThingDefWater") },
                { "screenShakeFactor", 0f }, { "flammabilityChanceCurve", F(e, "flammabilityChanceCurve") }, { "overrideCells", cells },
                { "postExplosionSpawnSingleThingDef", F(e, "postExplosionSpawnSingleThingDef") },
                { "preExplosionSpawnSingleThingDef", F(e, "preExplosionSpawnSingleThingDef") },
            };
            var args = new object[doParams.Length];
            for (int i = 0; i < doParams.Length; i++)
            {
                ParameterInfo p = doParams[i];
                object v;
                bool have = named.TryGetValue(p.Name, out v);
                if (!have || (v == null && p.ParameterType.IsValueType && Nullable.GetUnderlyingType(p.ParameterType) == null))
                {
                    if (p.HasDefaultValue && p.DefaultValue != null && !(p.DefaultValue is DBNull)) v = p.DefaultValue;
                    else v = p.ParameterType.IsValueType ? Activator.CreateInstance(p.ParameterType) : null;
                }
                args[i] = v;
            }
            mirroring = true;
            try { doExplosion.Invoke(null, args); }
            finally { mirroring = false; }
        }

        // ------------------------------------------------------------------ shots from the sea into a ship
        // A shot from the sea or the shore at something on a deck was aimed at that thing's cell on the deck's own
        // small grid - read on the sea map, a spot near its corner, far away: the shot flew off and the ammunition was
        // spent for nothing. It is aimed at the thing's own spot on the sea instead; and an explosion that lands on a
        // ship's hull goes off on its deck (spreading past the hull onto the water as any deck blast does).
        [ThreadStatic] static bool mirroring;
        static int centerIdx = -1, mapIdx = -1, overrideIdx = -1;

        public static void PatchSeaShots(Harmony h, List<string> notes)
        {
            if (!Vmf.Ready) return;
            var done = new List<string>();
            MethodInfo launch = null;
            foreach (MethodInfo m in typeof(Projectile).GetMethods(BindingFlags.Public | BindingFlags.Instance))
                if (m.Name == "Launch" && m.DeclaringType == typeof(Projectile) && (launch == null || m.GetParameters().Length > launch.GetParameters().Length)) launch = m;
            if (launch != null && launch.GetParameters().Length >= 3 && launch.GetParameters()[2].ParameterType == typeof(LocalTargetInfo))
            {
                originF = AccessTools.Field(typeof(Projectile), "origin");
                destinationF = AccessTools.Field(typeof(Projectile), "destination");
                ticksToImpactF = AccessTools.Field(typeof(Projectile), "ticksToImpact");
                lifetimeF = AccessTools.Field(typeof(Projectile), "lifetime");
                if (originF != null && destinationF != null && ticksToImpactF != null)
                {
                    h.Patch(launch, null, new HarmonyMethod(typeof(ShipBlasts), "Launch_Post") { priority = Priority.Last });
                    done.Add("shots aimed at decks");
                }
            }
            MethodInfo miss = AccessTools.Method(typeof(Verb_LaunchProjectile), "GetForcedMissTarget");
            if (miss != null)
            {
                h.Patch(miss, null, new HarmonyMethod(typeof(ShipBlasts), "Miss_Post"));
                done.Add("stray shots from decks stay on the map");
            }
            if (doExplosion != null)
            {
                for (int i = 0; i < doParams.Length; i++)
                {
                    if (doParams[i].Name == "center" && doParams[i].ParameterType == typeof(IntVec3)) centerIdx = i;
                    else if (doParams[i].Name == "map" && doParams[i].ParameterType == typeof(Map)) mapIdx = i;
                    else if (doParams[i].Name == "overrideCells") overrideIdx = i;
                }
                if (centerIdx == 0 && mapIdx == 1)
                {
                    h.Patch(doExplosion, new HarmonyMethod(typeof(ShipBlasts), "Blast_Pre") { priority = Priority.First });
                    done.Add("blasts on hulls go off on decks");
                }
            }
            notes.Add("from the sea into ships: " + (done.Count == 0 ? "off" : string.Join(", ", done.ToArray())));
        }

        // A gun's scatter (mortars) can put the landing spot past the map's edge, where the shell is lost the moment
        // it leaves: near a coast a ship sits at the edge, so most of its scatter went nowhere. It is kept on the map.
        static void Miss_Post(Verb_LaunchProjectile __instance, ref IntVec3 __result)
        {
            try
            {
                Thing c = __instance == null ? null : __instance.caster;
                if (c == null || !c.Spawned) return;
                Map m = c.Map;
                if (Vmf.IsDeck(m)) { Pawn s = Vmf.VehicleOf(m); if (s == null || !s.Spawned) return; m = s.Map; }
                else if (!ShipsNear(m)) return;
                if (__result.InBounds(m)) return;
                __result = new IntVec3(Mathf.Clamp(__result.x, 1, m.Size.x - 2), 0, Mathf.Clamp(__result.z, 1, m.Size.z - 2));
            }
            catch { }
        }

        static bool ShipsNear(Map m)
        {
            foreach (Map d in Find.Maps) { if (!Vmf.IsDeck(d)) continue; Pawn s = Vmf.VehicleOf(d); if (s != null && s.Spawned && s.Map == m) return true; }
            return false;
        }

        // Vehicle Map Framework flies every shot fired on or at a deck over the sea map, and lets it hit the pawn or
        // building it was aimed at when it gets there. Such a shot keeps its target: only its flight is checked once it
        // is launched. If it would fly to the target's cell on the deck's own small grid (a spot near the sea map's
        // corner) instead of where that target really is on the sea, it is sent there; and a shot leaving from the
        // shooter's spot on the deck's grid instead of the sea starts from where the shooter really stands.
        // (This used to swap the target for a bare spot of sea, so the bullet only hit whatever happened to stand
        // there: aimed shots on decks struck the planks far more often than the pawn.)
        static FieldInfo originF, destinationF, ticksToImpactF, lifetimeF;

        static void Launch_Post(Projectile __instance, Thing __0, LocalTargetInfo __2)
        {
            try
            {
                if (__instance == null || !__instance.Spawned || __instance.def == null || __instance.def.projectile == null) return;
                Map pm = __instance.Map;
                if (Vmf.IsDeck(pm)) return;
                bool moved = false;
                Vector3 origin = (Vector3)originF.GetValue(__instance);
                Vector3 dest = (Vector3)destinationF.GetValue(__instance);
                Thing t = __2.HasThing ? __2.Thing : null;
                if (t != null && t.Spawned && Vmf.IsDeck(t.Map))
                {
                    Pawn ship = Vmf.VehicleOf(t.Map);
                    if (ship != null && ship.Spawned && ship.Map == pm)
                    {
                        IntVec3 sea = Vmf.PosOnBase(t);
                        Vector3 sv = sea.ToVector3Shifted();
                        if (sea.InBounds(pm) && Flat(dest - sv) > 1.5f * 1.5f)
                        {
                            Vector3 nd = sv + (dest - t.Position.ToVector3Shifted());   // keep the game's own small scatter
                            if (Flat(nd - sv) > 0.5f * 0.5f) nd = sv;
                            nd.y = dest.y;
                            dest = nd; moved = true;
                        }
                    }
                }
                if (__0 != null && __0.Spawned && Vmf.IsDeck(__0.Map))
                {
                    Pawn ship = Vmf.VehicleOf(__0.Map);
                    if (ship != null && ship.Spawned && ship.Map == pm)
                    {
                        Vector3 from = Vmf.PosOnBase(__0).ToVector3Shifted();
                        // only a start that is plainly on the deck's own grid (near the shooter's deck cell, far from
                        // where the shooter is on the sea); a big gun's muzzle a few cells from its gunner is left alone
                        Vector3 onDeck = __0.Position.ToVector3Shifted();
                        if (Flat(origin - from) > 6f * 6f && Flat(origin - onDeck) <= 6f * 6f) { from.y = origin.y; origin = from; moved = true; }
                    }
                }
                if (!moved) return;
                originF.SetValue(__instance, origin);
                destinationF.SetValue(__instance, dest);
                float speed = __instance.def.projectile.SpeedTilesPerTick;
                int ticks = speed > 0f ? Mathf.CeilToInt((origin - dest).magnitude / speed) : 1;
                ticksToImpactF.SetValue(__instance, Mathf.Max(1, ticks));
                if (lifetimeF != null) lifetimeF.SetValue(__instance, Mathf.Max(1, ticks));
            }
            catch { }
        }

        static float Flat(Vector3 v) { return v.x * v.x + v.z * v.z; }

        static void Blast_Pre(ref IntVec3 __0, ref Map __1, object[] __args)
        {
            if (mirroring) return;
            try
            {
                Map map = __1;
                if (map == null || Vmf.IsDeck(map)) return;
                if (overrideIdx >= 0 && __args != null && __args.Length > overrideIdx && __args[overrideIdx] != null) return;
                IntVec3 c = __0;
                foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                {
                    if (!Vmf.VehicleType.IsInstanceOfType(p)) continue;
                    if (!p.OccupiedRect().Contains(c)) continue;
                    Map deck = Vmf.DeckOf(p);
                    if (deck == null) continue;
                    IntVec3 dc = Vmf.ToDeck(c, p);
                    if (!dc.InBounds(deck)) continue;
                    __0 = dc;
                    __1 = deck;
                    return;
                }
            }
            catch { }
        }

        // ------------------------------------------------------------------ a ship going down
        class Fuse { public Thing thing; public Map deck; public int at; }
        static readonly List<Fuse> fuses = new List<Fuse>();
        static readonly HashSet<int> sinking = new HashSet<int>();

        static void Sink_Post(object __instance)
        {
            try
            {
                ThingComp comp = __instance as ThingComp;
                Pawn ship = comp == null ? null : comp.parent as Pawn;
                if (ship == null || !sinking.Add(ship.thingIDNumber)) return;
                Map deck = Vmf.DeckOf(ship);
                if (deck == null) return;
                var bombs = new List<Thing>();
                foreach (Thing t in deck.listerThings.AllThings)
                {
                    if (t == null || !t.Spawned || t.Destroyed) continue;
                    ThingWithComps tw = t as ThingWithComps;
                    if (tw == null || tw.GetComp<CompExplosive>() == null) continue;
                    Pawn p = t as Pawn;
                    if (p != null && !p.Dead) continue;                    // a living boomalope dies its own way
                    bombs.Add(t);
                }
                if (bombs.Count == 0) return;
                int left = killTicksF == null ? 0 : Convert.ToInt32(killTicksF.GetValue(__instance));
                int window = Mathf.Clamp(left - 15, 0, 300);
                int now = Find.TickManager.TicksGame;
                bombs.Shuffle();
                for (int i = 0; i < bombs.Count; i++)
                {
                    int at = window <= 0 ? now : now + 20 + Mathf.RoundToInt((window - 20) * (i / (float)Mathf.Max(1, bombs.Count - 1)) * Rand.Range(0.85f, 1f));
                    fuses.Add(new Fuse { thing = bombs[i], deck = deck, at = at });
                }
                Messages.Message("The " + ship.LabelShort + " is going down, and everything explosive aboard is going up with it (" + bombs.Count + ").",
                    new LookTargets(ship), MessageTypeDefOf.ThreatSmall, false);
                if (window <= 0) Tick_Post();
            }
            catch (Exception e) { Log.ErrorOnce("[Seafaring Fix] sinking cargo: " + e, 0x5eab1a58); }
        }

        static void Tick_Post()
        {
            if (fuses.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            for (int i = fuses.Count - 1; i >= 0; i--)
            {
                Fuse f = fuses[i];
                if (now < f.at) continue;
                fuses.RemoveAt(i);
                Thing t = f.thing;
                if (t == null || t.Destroyed || !t.Spawned || t.Map != f.deck) continue;
                CompExplosive ce = ((ThingWithComps)t).GetComp<CompExplosive>();
                if (ce == null) continue;
                try { detonateM.Invoke(ce, new object[] { f.deck, false }); }
                catch (Exception e) { Log.ErrorOnce("[Seafaring Fix] could not set off " + t + ": " + e, 0x5eab1a59); }
            }
            if (fuses.Count == 0) sinking.Clear();
        }
    }

    // ====================================================================== As Above So Below stands aside on decks
    public static class DeckBands
    {
        static FieldInfo mapIndexF;
        static int lastLog = -9999;

        public static void Patch(Harmony h, List<string> notes)
        {
            Type cv = AccessTools.TypeByName("AsAboveSoBelow.ABCombatV2");
            if (cv == null) { notes.Add("As Above So Below: not loaded"); return; }
            MethodInfo owns = AccessTools.Method(cv, "OwnsPair");
            if (owns == null) { notes.Add("As Above So Below: OwnsPair not found, deck guns unprotected"); return; }
            mapIndexF = AccessTools.Field(typeof(Thing), "mapIndexOrState");
            h.Patch(owns, new HarmonyMethod(typeof(DeckBands), "OwnsPair_Prefix") { priority = Priority.First });
            notes.Add("As Above So Below: stays out of deck guns' shots");
            // A ship's deck is a stacked map too (two levels, 15 tiles each), and Vehicle Map Framework anchors every
            // conversion between the sea and the deck on the centre of the deck level being "viewed". While a deck
            // pawn is selected As Above So Below sets that to the level the camera is on - level 1 on the sea map -
            // so every click, jump target and hop-off point on a deck came out one level (15 tiles) off. A deck is
            // always viewed at its floor level.
            Type view = AccessTools.TypeByName("AsAboveSoBelow.ABBandView");
            Type bands = AccessTools.TypeByName("AsAboveSoBelow.ABBands");
            MethodInfo cur = view == null ? null : AccessTools.Method(view, "CurrentBand", new[] { typeof(Map) });
            compOf = bands == null ? null : AccessTools.Method(bands, "CompOf", new[] { typeof(Map) });
            Type bm = AccessTools.TypeByName("AsAboveSoBelow.ABBandMap");
            surfaceF = bm == null ? null : AccessTools.Field(bm, "surfaceBand");
            viewF = bm == null ? null : AccessTools.Field(bm, "viewBand");
            if (cur != null && compOf != null && surfaceF != null)
            {
                h.Patch(cur, null, new HarmonyMethod(typeof(DeckBands), "CurrentBand_Post") { priority = Priority.Last });
                notes.Add("As Above So Below: decks viewed at their floor level");
            }
        }

        static MethodInfo compOf;
        static FieldInfo surfaceF, viewF;

        static void CurrentBand_Post(Map map, ref int __result)
        {
            try
            {
                if (map == null || !Vmf.IsDeck(map)) return;
                object comp = compOf.Invoke(null, new object[] { map });
                if (comp == null) return;
                int floor = (int)surfaceF.GetValue(comp);
                if (__result != floor)
                {
                    if (Prefs.DevMode && !warnedBand)
                    {
                        warnedBand = true;
                        Log.Message("[Seafaring Fix] As Above So Below said a deck (map " + map.uniqueID + ") was viewed at level " + __result + "; its floor is level " + floor + " (corrected; shown once).");
                    }
                    __result = floor;
                }
            }
            catch { }
        }

        static bool warnedBand;

        // For the inspector: what As Above So Below has stored for a map.
        public static string BandState(Map map)
        {
            try
            {
                object comp = compOf == null ? null : compOf.Invoke(null, new object[] { map });
                if (comp == null) return "not stacked";
                return "floor level " + surfaceF.GetValue(comp) + ", stored viewed level " + (viewF == null ? "?" : viewF.GetValue(comp).ToString());
            }
            catch { return "?"; }
        }


        // The map a thing really lies on, whatever Thing.Map is made to say in the moment.
        static Map RealMap(Thing t)
        {
            try
            {
                if (mapIndexF == null) return null;
                int i = Convert.ToInt32(mapIndexF.GetValue(t));
                return i >= 0 && i < Find.Maps.Count ? Find.Maps[i] : null;
            }
            catch { return null; }
        }

        public static bool OnDeck(Thing t)
        {
            if (t == null) return false;
            return Vmf.IsDeck(t.MapHeld) || Vmf.IsDeck(RealMap(t));
        }

        static bool OwnsPair_Prefix(Verb __0, LocalTargetInfo __2, ref bool __result)
        {
            try
            {
                Thing caster = __0 == null ? null : __0.caster;
                if (caster == null) return true;
                if (OnDeck(caster) || (__2.HasThing && OnDeck(__2.Thing)))
                {
                    __result = false;
                    int now = Find.TickManager.TicksGame;
                    if (Prefs.DevMode && now - lastLog > 600)
                    {
                        lastLog = now;
                        Log.Message("[Seafaring Fix] As Above So Below kept out of a deck shot: " + caster.LabelShort + " -> " + __2);
                    }
                    return false;
                }
            }
            catch { }
            return true;
        }
    }
}

namespace SeafaringFix.DeckWeapons
{
    // A ship that sinks throws everyone on it into the sea. Vehicle Map Framework sends each pawn on a sinking
    // deck that is over deep water to Vehicle Framework's "attempt to drown" - a random instant death, more likely
    // the weaker the swimmer - and a pawn who "drowned" there is never placed back on the map at all: they vanish.
    // Nobody drowns on the spot any more; the framework then puts them in the water where they were (or the nearest
    // free cell), and the sea's own swimming, exhaustion and drowning take over from there.
    public static class Survivors
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            Type hh = AccessTools.TypeByName("Vehicles.HealthHelper");
            MethodInfo drown = hh == null ? null : AccessTools.Method(hh, "AttemptToDrown", new[] { typeof(Pawn) });
            if (drown == null) { notes.Add("sinking survivors: Vehicle Framework changed, off"); return; }
            h.Patch(drown, new HarmonyMethod(typeof(Survivors), "Drown_Prefix") { priority = Priority.First });
            notes.Add("a sinking ship drops its crew into the water");
        }

        static bool Drown_Prefix(Pawn pawn, ref bool __result)
        {
            __result = false;
            try
            {
                if (pawn != null && (pawn.Faction == Faction.OfPlayer || pawn.IsPrisonerOfColony || pawn.IsSlaveOfColony))
                    Messages.Message(pawn.LabelShortCap + " was thrown into the water as the ship went down.", pawn, MessageTypeDefOf.NegativeEvent, false);
            }
            catch { }
            return false;
        }
    }
}
