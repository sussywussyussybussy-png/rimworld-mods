// Seafaring Fix - turrets on a ship's deck fire at the sea.
// A turret on a deck (its own small map) given a target on the sea kept the target while paused and never fired: its
// head never turned, and the forced target went away once the game ran. Four things, each guarded:
//  1. Sea targets marked as such. When a deck turret is ordered onto a spot or a thing on the sea, Vehicle Map
//     Framework is told that this turret is targeting the sea map (TargetMapUtility.TargetInfo); its own cross-map
//     shooting (projectile launch and flight onto the base map) keys on that.
//  2. The hit check. A deck turret's "can I hit that from here" for a target on the sea is answered in sea
//     coordinates: in range (min to max) counts as hittable. The deck map knows nothing of the sea's cells, so the
//     game's own check said no to every one of them.
//  3. Roofs. An overhead gun (mortar) on a deck is not stopped by deck roofing when it decides whether to fire.
//  4. A report. A deck turret that holds a forced target and has not fired for ten seconds writes its whole state to
//     the log (once a minute): manned or not and by whom (and that pawn's job), the manning spot, ammunition,
//     roof, whether its attack is available, and whether it can hit its target.
// C# 5; built into SeafaringFix.DeckWeapons.dll (see build.sh).
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SeafaringFix.DeckWeapons
{
    public static class DeckTurrets
    {
        static MethodInfo setTargetInfo;
        static FieldInfo forcedF, roofMapF, cooldownF;
        static readonly Dictionary<int, int> forcedSince = new Dictionary<int, int>(), lastReport = new Dictionary<int, int>(), lastFired = new Dictionary<int, int>();

        public static void Patch(Harmony h, List<string> notes)
        {
            if (!Vmf.Ready) { notes.Add("deck turrets: off"); return; }
            Type tmu = AccessTools.TypeByName("VehicleMapFramework.TargetMapUtility");
            setTargetInfo = tmu == null ? null : AccessTools.Method(tmu, "set_TargetInfo", new[] { typeof(Thing), typeof(TargetInfo) });
            forcedF = AccessTools.Field(typeof(Building_Turret), "forcedTarget");
            roofMapF = AccessTools.Field(typeof(RoofGrid), "map");
            cooldownF = AccessTools.Field(typeof(Building_TurretGun), "burstCooldownTicksLeft");
            var done = new List<string>();

            MethodInfo order = AccessTools.Method(typeof(Building_TurretGun), "OrderAttack");
            if (order != null && setTargetInfo != null) { h.Patch(order, null, new HarmonyMethod(typeof(DeckTurrets), "OrderAttack_Post")); done.Add("sea targets marked"); }

            int hit = 0;
            foreach (Type t in new[] { typeof(Verb), typeof(Verb_LaunchProjectile) })
            {
                MethodInfo m = AccessTools.DeclaredMethod(t, "CanHitTargetFrom", new[] { typeof(IntVec3), typeof(LocalTargetInfo) });
                if (m != null) { h.Patch(m, null, new HarmonyMethod(typeof(DeckTurrets), "CanHit_Post") { priority = Priority.Last }); hit++; }
            }
            if (hit > 0) done.Add("hit check in sea range (" + hit + ")");

            MethodInfo start = AccessTools.Method(typeof(Building_TurretGun), "TryStartShootSomething");
            MethodInfo roofed = AccessTools.Method(typeof(RoofGrid), "Roofed", new[] { typeof(IntVec3) });
            if (start != null && roofed != null && roofMapF != null)
            {
                h.Patch(start, new HarmonyMethod(typeof(DeckTurrets), "Start_Pre"), new HarmonyMethod(typeof(DeckTurrets), "Start_Post"));
                h.Patch(roofed, null, new HarmonyMethod(typeof(DeckTurrets), "Roofed_Post"));
                done.Add("overhead guns fire from decks");
            }

            MethodInfo tick = AccessTools.Method(typeof(TickManager), "DoSingleTick");
            if (tick != null) { h.Patch(tick, null, new HarmonyMethod(typeof(DeckTurrets), "Tick_Post")); done.Add("silent turrets reported"); }

            // Manning. Automatic turrets on decks fire; manned ones (mortar, scorpio) never did. A turret counts as
            // manned only if its gunner refreshed it on this very tick or the last; a gunner still doing the manning job
            // counts as manning it for a short while after (pawns on a map not being viewed are updated in steps).
            lastManTickF = AccessTools.Field(typeof(CompMannable), "lastManTick");
            lastManPawnF = AccessTools.Field(typeof(CompMannable), "lastManPawn");
            MethodInfo manned = AccessTools.PropertyGetter(typeof(CompMannable), "MannedNow");
            if (manned != null && lastManTickF != null && lastManPawnF != null) { h.Patch(manned, null, new HarmonyMethod(typeof(DeckTurrets), "Manned_Post")); done.Add("gunners keep manning between updates"); }
            // THE manning fault: Delta-V turns every turret into a "space weapon" and swaps the turret tick's "is it
            // manned?" for "is its starship's fire control on?" (SpaceWeaponManning.CanFire). On a deck, or on any map
            // that is not a Delta-V starship, there is no starship: every manned gun (mortar, scorpio) answered "no"
            // each tick - target dropped, cooldown frozen, nothing fired - while unmanned ones (auto-turrets, rocket
            // swarms, torpedo tubes) never ask. Off a starship, a manned gun is manned when its gunner mans it.
            Type swm = AccessTools.TypeByName("DeltaV.SpaceWeaponManning");
            MethodInfo canFire = swm == null ? null : AccessTools.Method(swm, "CanFire");
            Type csw = AccessTools.TypeByName("DeltaV.CompSpaceWeapon");
            ownerShipP = csw == null ? null : AccessTools.Property(csw, "OwnerShip");
            spaceWeaponT = csw;
            if (canFire != null) { h.Patch(canFire, new HarmonyMethod(typeof(DeckTurrets), "CanFire_Pre") { priority = Priority.First }); done.Add("manned guns off a Delta-V starship fire when manned"); }
            // And why a gunner on a deck stops manning: logged.
            MethodInfo end = AccessTools.Method(typeof(Pawn_JobTracker), "EndCurrentJob");
            jtPawnF = AccessTools.Field(typeof(Pawn_JobTracker), "pawn");
            if (end != null && jtPawnF != null) { h.Patch(end, new HarmonyMethod(typeof(DeckTurrets), "EndJob_Pre")); done.Add("gunners leaving deck guns reported"); }
            PatchFire(h, done);
            notes.Add("deck turrets: " + string.Join(", ", done.ToArray()));
        }

        // The sea cell a target on or off the deck stands for, if it is on the sea (not on this deck).
        static bool SeaTarget(Thing gun, LocalTargetInfo targ, out IntVec3 sea, out Map seaMap)
        {
            sea = IntVec3.Invalid; seaMap = null;
            Map deck = gun.Map;
            Pawn ship = Vmf.VehicleOf(deck);
            if (ship == null || !ship.Spawned) return false;
            seaMap = ship.Map;
            if (targ.HasThing)
            {
                Thing t = targ.Thing;
                if (t == null || !t.Spawned || t.Map == deck) return false;
                sea = Vmf.IsDeck(t.Map) ? Vmf.PosOnBase(t) : t.Position;
                return true;
            }
            if (!targ.IsValid || targ.Cell.InBounds(deck)) return false;     // a deck cell: the deck's own business
            sea = targ.Cell;
            return sea.InBounds(seaMap);
        }

        // ---- 1
        static void OrderAttack_Post(Building_TurretGun __instance, LocalTargetInfo targ)
        {
            try
            {
                if (__instance == null || !__instance.Spawned || !Vmf.IsDeck(__instance.Map)) return;
                IntVec3 sea; Map seaMap;
                if (!SeaTarget(__instance, targ, out sea, out seaMap)) return;
                TargetInfo ti = targ.HasThing && targ.Thing.Spawned ? new TargetInfo(targ.Thing) : new TargetInfo(sea, seaMap);
                setTargetInfo.Invoke(null, new object[] { __instance, ti });
                forcedSince[__instance.thingIDNumber] = Find.TickManager.TicksGame;
                // The order itself: the game measured the clicked target on the deck's own grid and may have kept the
                // old one. Whatever it decided, a target in reach (measured on the sea) becomes the forced target.
                if (forcedF != null)
                {
                    LocalTargetInfo was = (LocalTargetInfo)forcedF.GetValue(__instance);
                    if (was != targ)
                    {
                        Verb v = __instance.AttackVerb;
                        float d = (sea - Vmf.PosOnBase(__instance)).LengthHorizontal;
                        if (v != null && d <= v.EffectiveRange && d >= v.verbProps.EffectiveMinRange(targ, __instance))
                        {
                            forcedF.SetValue(__instance, targ);
                            Log.Message("[Seafaring Fix] deck gun: " + __instance.LabelShort + " now targets " + targ + " (" + d.ToString("0.0") + " cells away on the sea; the game had kept " + was + ")");
                        }
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Seafaring Fix] deck turret order: " + e.Message, 0x5eab1a60); }
        }

        // ---- 2
        static void CanHit_Post(Verb __instance, LocalTargetInfo targ, ref bool __result)
        {
            if (__result) return;
            try
            {
                Thing gun = __instance == null ? null : __instance.caster;
                if (!(gun is Building_Turret) || !gun.Spawned || !Vmf.IsDeck(gun.Map)) return;
                IntVec3 sea; Map seaMap;
                if (!SeaTarget(gun, targ, out sea, out seaMap)) return;
                float d = (sea - Vmf.PosOnBase(gun)).LengthHorizontal;
                if (d <= __instance.EffectiveRange && d >= __instance.verbProps.EffectiveMinRange(targ, gun)) __result = true;
            }
            catch { }
        }

        // ---- 3
        [ThreadStatic] static Map firingDeck;
        static void Start_Pre(Building_TurretGun __instance) { firingDeck = __instance != null && __instance.Spawned && Vmf.IsDeck(__instance.Map) ? __instance.Map : null; }
        static void Start_Post() { firingDeck = null; }
        static void Roofed_Post(RoofGrid __instance, ref bool __result)
        {
            if (!__result || firingDeck == null) return;
            try { if (roofMapF.GetValue(__instance) == firingDeck) __result = false; } catch { }
        }

        // ---- manning
        static FieldInfo lastManTickF, lastManPawnF, jtPawnF;
        static readonly Dictionary<int, int> endLogged = new Dictionary<int, int>(), mannedLogged = new Dictionary<int, int>();

        static bool Gunning(Pawn p, Thing gun)
        {
            Job j = p == null ? null : p.CurJob;
            return j != null && j.def == JobDefOf.ManTurret && j.targetA.Thing == gun;
        }

        static PropertyInfo ownerShipP;
        static Type spaceWeaponT;
        static int canFireLogged = -99999;

        static bool CanFire_Pre(CompMannable __0, ref bool __result)
        {
            try
            {
                if (__0 == null || __0.parent == null) return true;
                ThingWithComps p = __0.parent;
                bool onShip = false;
                if (p.Spawned && !Vmf.IsDeck(p.Map) && spaceWeaponT != null && ownerShipP != null)
                {
                    List<ThingComp> comps = p.AllComps;
                    for (int i = 0; i < comps.Count; i++)
                    {
                        if (!spaceWeaponT.IsInstanceOfType(comps[i])) continue;
                        try { onShip = ownerShipP.GetValue(comps[i], null) != null; } catch { onShip = false; }
                        break;
                    }
                }
                if (onShip) return true;                                   // a real Delta-V starship: its fire control decides
                __result = __0.MannedNow;
                int now = Find.TickManager.TicksGame;
                if (__result && now - canFireLogged > 6000)
                {
                    canFireLogged = now;
                    Log.Message("[Seafaring Fix] deck gun: " + p.LabelShort + " is manned and may fire (Delta-V's starship fire-control check skipped: not on a starship).");
                }
                return false;
            }
            catch { return true; }
        }

        static void Manned_Post(CompMannable __instance, ref bool __result)
        {
            if (__result || __instance == null) return;
            try
            {
                Pawn p = lastManPawnF.GetValue(__instance) as Pawn;
                if (p == null || !p.Spawned || p.Map != __instance.parent.Map) return;
                int last = (int)lastManTickF.GetValue(__instance);
                if (Find.TickManager.TicksGame - last > 30) return;
                if (!Gunning(p, __instance.parent)) return;
                __result = true;
            }
            catch { }
        }

        static void EndJob_Pre(Pawn_JobTracker __instance, JobCondition condition)
        {
            try
            {
                Pawn p = jtPawnF.GetValue(__instance) as Pawn;
                if (p == null || !p.Spawned || !Vmf.IsDeck(p.Map)) return;
                Job j = p.CurJob;
                if (j == null || j.def != JobDefOf.ManTurret) return;
                Building_TurretGun gun = j.targetA.Thing as Building_TurretGun;
                int now = Find.TickManager.TicksGame, last;
                if (endLogged.TryGetValue(p.thingIDNumber, out last) && now - last < 1800) return;
                endLogged[p.thingIDNumber] = now;
                string s = "[Seafaring Fix] deck gun: " + p.LabelShort + " stopped manning " + (gun == null ? "?" : gun.LabelShort) + " (" + condition + ")";
                try
                {
                    if (gun != null)
                    {
                        s += "; at the gun's spot " + (p.Position == gun.InteractionCell) + ", gun active " + gun.Active;
                        CompChangeableProjectile shell = gun.gun == null ? null : gun.gun.TryGetComp<CompChangeableProjectile>();
                        if (shell != null) s += ", shell loaded " + shell.Loaded;
                        CompRefuelable fuel = gun.TryGetComp<CompRefuelable>();
                        if (fuel != null) s += ", fuel " + fuel.Fuel + (fuel.HasFuel ? "" : " (empty)");
                    }
                }
                catch { }
                s += "\n" + new System.Diagnostics.StackTrace(2, false);
                Log.Message(s);
            }
            catch { }
        }

        // ---- 5: a manned deck gun holding a forced target, with no current target and nothing under way, gets it
        // (what the game's own fire step does) and its firing sequence started; and while it still does not fire, every
        // step is traced to the log.
        static FieldInfo curF, warmF;
        static readonly Dictionary<int, int> directTry = new Dictionary<int, int>(), minRangeTold = new Dictionary<int, int>();
        static readonly Dictionary<int, int> traceUntil = new Dictionary<int, int>(), traceLines = new Dictionary<int, int>(), startedLogged = new Dictionary<int, int>(), castLogged = new Dictionary<int, int>();

        // ---- 6: the AI's way. Guns manned by the AI on a deck fire across to the sea: they find their own target, and the
        // game's target finding works across maps. A player's gun with a forced target on another map of the same sea
        // goes the same way: during its update its forced target is put aside and handed back as the target it found;
        // afterwards the forced target is put back (gizmos, target line and saves see it as always).
        static readonly Dictionary<int, LocalTargetInfo> asFound = new Dictionary<int, LocalTargetInfo>();

        static void AsAutoTarget(Harmony h, List<string> done)
        {
            MethodInfo tick = AccessTools.Method(typeof(Building_TurretGun), "Tick");
            MethodInfo find = AccessTools.Method(typeof(Building_TurretGun), "TryFindNewTarget");
            if (tick == null || find == null || forcedF == null) return;
            h.Patch(tick, new HarmonyMethod(typeof(DeckTurrets), "Auto_Pre") { priority = Priority.First }, new HarmonyMethod(typeof(DeckTurrets), "Auto_Post") { priority = Priority.Last }, null, new HarmonyMethod(typeof(DeckTurrets), "Auto_Fin"));
            h.Patch(find, null, new HarmonyMethod(typeof(DeckTurrets), "Find_Post") { priority = Priority.Last });
            done.Add("forced targets across maps fired the way AI guns fire");
        }

        static void Auto_Pre(Building_TurretGun __instance)
        {
            try
            {
                if (__instance == null || !__instance.Spawned) return;
                LocalTargetInfo f = (LocalTargetInfo)forcedF.GetValue(__instance);
                if (!f.HasThing || f.Thing == null || !f.Thing.Spawned || f.Thing.Map == __instance.Map || !SameSea(__instance.Map, f.Thing.Map)) return;
                asFound[__instance.thingIDNumber] = f;
                forcedF.SetValue(__instance, LocalTargetInfo.Invalid);
            }
            catch { }
        }

        static void Restore(Building_TurretGun gun)
        {
            if (gun == null) return;
            LocalTargetInfo f;
            if (!asFound.TryGetValue(gun.thingIDNumber, out f)) return;
            asFound.Remove(gun.thingIDNumber);
            try
            {
                LocalTargetInfo now = (LocalTargetInfo)forcedF.GetValue(gun);
                if (!now.IsValid && f.Thing != null && f.Thing.Spawned && !f.ThingDestroyed) forcedF.SetValue(gun, f);
            }
            catch { }
        }

        static void Auto_Post(Building_TurretGun __instance) { Restore(__instance); }
        static Exception Auto_Fin(Building_TurretGun __instance, Exception __exception) { Restore(__instance); return __exception; }

        static void Find_Post(Building_TurretGun __instance, ref LocalTargetInfo __result)
        {
            try
            {
                LocalTargetInfo f;
                if (__instance == null || !asFound.TryGetValue(__instance.thingIDNumber, out f)) return;
                if (f.Thing == null || !f.Thing.Spawned || f.ThingDestroyed) return;
                __result = f;
            }
            catch { }
        }

        internal static void PatchFire(Harmony h, List<string> done)
        {
            AsAutoTarget(h, done);
            curF = AccessTools.Field(typeof(Building_TurretGun), "currentTargetInt");
            warmF = AccessTools.Field(typeof(Building_TurretGun), "burstWarmupTicksLeft");
            MethodInfo reset = AccessTools.Method(typeof(Building_TurretGun), "ResetCurrentTarget");
            if (reset != null) h.Patch(reset, new HarmonyMethod(typeof(DeckTurrets), "Reset_Pre"));
            MethodInfo cast = AccessTools.Method(typeof(Verb), "TryStartCastOn", new[] { typeof(LocalTargetInfo), typeof(LocalTargetInfo), typeof(bool), typeof(bool), typeof(bool), typeof(bool) });
            if (cast != null) h.Patch(cast, null, new HarmonyMethod(typeof(DeckTurrets), "Cast_Post"));
            MethodInfo shot = AccessTools.Method(typeof(Verb_LaunchProjectile), "TryCastShot");
            if (shot != null) h.Patch(shot, null, new HarmonyMethod(typeof(DeckTurrets), "Shot_Post"));
            if (curF != null && warmF != null) done.Add("forced targets start firing");

            // the shot trace: every stage of a shot between a deck and the sea
            MethodInfo begin = AccessTools.Method(typeof(Building_TurretGun), "BeginBurst");
            if (begin != null) h.Patch(begin, new HarmonyMethod(typeof(DeckTurrets), "Begin_Pre"));
            MethodInfo next = AccessTools.Method(typeof(Verb), "TryCastNextBurstShot");
            if (next != null) h.Patch(next, new HarmonyMethod(typeof(DeckTurrets), "Next_Pre"), new HarmonyMethod(typeof(DeckTurrets), "Next_Post"));
            MethodInfo launch = null;
            foreach (MethodInfo m in typeof(Projectile).GetMethods(BindingFlags.Public | BindingFlags.Instance))
                if (m.Name == "Launch" && m.DeclaringType == typeof(Projectile) && (launch == null || m.GetParameters().Length > launch.GetParameters().Length)) launch = m;
            if (launch != null) h.Patch(launch, null, new HarmonyMethod(typeof(DeckTurrets), "Launch_Post") { priority = Priority.Last });
            MethodInfo impact = AccessTools.Method(typeof(Projectile), "Impact");
            if (impact != null) h.Patch(impact, new HarmonyMethod(typeof(DeckTurrets), "Impact_Pre"));
            done.Add("cross-map shots traced");

            // Delta-V lets a turret's burst begin only once its barrel is turned within a few degrees of the target;
            // the angle comes from the turret's and the target's positions, which for a target on another map (deck
            // <-> sea) are on different grids - never aligned, the burst cancelled every time (the warm-up ran, no
            // shot, no ammunition used). Across maps of one sea, that check lets the burst go.
            Type align = AccessTools.TypeByName("DeltaV.Patch_BuildingTurretGun_SpaceWeaponAlignment");
            MethodInfo alignPre = align == null ? null : AccessTools.Method(align, "Prefix");
            if (alignPre != null && alignPre.ReturnType == typeof(bool))
            {
                h.Patch(alignPre, null, new HarmonyMethod(typeof(DeckTurrets), "Align_Post"));
                done.Add("Delta-V's barrel alignment allows shots across maps");
            }
        }

        static void Align_Post(object[] __args, ref bool __result)
        {
            if (__result || __args == null || __args.Length == 0) return;
            try
            {
                Building_TurretGun gun = __args[0] as Building_TurretGun;
                if (gun == null || !gun.Spawned) return;
                LocalTargetInfo t = gun.CurrentTarget;
                bool across;
                if (t.HasThing) across = t.Thing != null && t.Thing.Spawned && t.Thing.Map != gun.Map && SameSea(gun.Map, t.Thing.Map);
                else across = Vmf.IsDeck(gun.Map) && t.IsValid && !t.Cell.InBounds(gun.Map);
                if (!across) return;
                __result = true;
                if (ShotTraced(gun)) ShotLog(gun, "Delta-V's alignment check passed for a target on another map");
            }
            catch { }
        }

        static bool SameSea(Map a, Map b)
        {
            Map ra = a, rb = b;
            if (Vmf.IsDeck(a)) { Pawn s = Vmf.VehicleOf(a); ra = s != null && s.Spawned ? s.Map : null; }
            if (Vmf.IsDeck(b)) { Pawn s = Vmf.VehicleOf(b); rb = s != null && s.Spawned ? s.Map : null; }
            return ra != null && ra == rb;
        }

        static readonly Dictionary<int, int> shotTrace = new Dictionary<int, int>(), shotTraceStarted = new Dictionary<int, int>();
        static readonly Dictionary<int, int> shotLines = new Dictionary<int, int>();

        static string MapName(Map m) { return m == null ? "no map" : Vmf.IsDeck(m) ? "deck " + m.uniqueID : "map " + m.uniqueID; }

        // A turret shooting at something on another map (deck <-> sea) is traced for 5 s, at most once a minute.
        static void StartShotTrace(Thing gun, LocalTargetInfo t, string why)
        {
            if (gun == null) return;
            int now = Find.TickManager.TicksGame, last;
            if (shotTraceStarted.TryGetValue(gun.thingIDNumber, out last) && now - last < 3600) return;
            shotTraceStarted[gun.thingIDNumber] = now;
            shotTrace[gun.thingIDNumber] = now + 300;
            shotLines[gun.thingIDNumber] = 0;
            ShotLog(gun, "trace started (" + why + "): gun on " + MapName(gun.Map) + " at " + gun.Position + ", target " + t + (t.HasThing && t.Thing.Spawned ? " on " + MapName(t.Thing.Map) + " at " + t.Thing.Position : ""));
        }

        static bool ShotTraced(Thing gun)
        {
            int until;
            return gun != null && shotTrace.TryGetValue(gun.thingIDNumber, out until) && Find.TickManager.TicksGame <= until;
        }

        static void ShotLog(Thing gun, string s)
        {
            int n; shotLines.TryGetValue(gun.thingIDNumber, out n);
            if (n > 40) return;
            shotLines[gun.thingIDNumber] = n + 1;
            Log.Message("[Seafaring Fix] shot trace: " + gun.LabelShort + " tick " + Find.TickManager.TicksGame + ": " + s);
        }

        static bool CrossMap(Thing gun, LocalTargetInfo t)
        {
            if (gun == null || !gun.Spawned || !t.HasThing || t.Thing == null || !t.Thing.Spawned) return Vmf.IsDeck(gun == null ? null : gun.Map) && t.IsValid && !t.HasThing;
            return t.Thing.Map != gun.Map;
        }

        static void Begin_Pre(Building_TurretGun __instance)
        {
            try
            {
                LocalTargetInfo t = __instance.CurrentTarget;
                if (CrossMap(__instance, t)) StartShotTrace(__instance, t, "burst begins");
                if (ShotTraced(__instance)) ShotLog(__instance, "BeginBurst: current " + t + ", verb " + (__instance.AttackVerb == null ? "none" : __instance.AttackVerb.GetType().Name + " " + __instance.AttackVerb.state));
            }
            catch (Exception e) { Log.Warning("[Seafaring Fix] shot trace error: " + e.Message); }
        }

        static void Next_Pre(Verb __instance)
        {
            try
            {
                Thing gun = __instance.caster as Building_TurretGun;
                if (!ShotTraced(gun)) return;
                LocalTargetInfo t = Traverse.Create(__instance).Field("currentTarget").GetValue<LocalTargetInfo>();
                int left = Traverse.Create(__instance).Field("burstShotsLeft").GetValue<int>();
                ShotLog(gun, "next shot: available " + __instance.Available() + ", shots left " + left + ", target " + t + (t.HasThing && t.Thing.Spawned ? " on " + MapName(t.Thing.Map) : ""));
            }
            catch (Exception e) { Log.Warning("[Seafaring Fix] shot trace error: " + e.Message); }
        }

        static void Next_Post(Verb __instance)
        {
            try
            {
                Thing gun = __instance.caster as Building_TurretGun;
                if (!ShotTraced(gun)) return;
                int left = Traverse.Create(__instance).Field("burstShotsLeft").GetValue<int>();
                ShotLog(gun, "after the shot: verb " + __instance.state + ", shots left " + left);
            }
            catch { }
        }

        // A manned gun's projectile has the gunner as its launcher and the gun as its equipment.
        static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Projectile, Thing> shotBy = new System.Runtime.CompilerServices.ConditionalWeakTable<Projectile, Thing>();

        static void Launch_Post(Projectile __instance, object[] __args)
        {
            try
            {
                Thing gun = __args[0] as Building_TurretGun;
                if (gun == null && __args.Length > 6) gun = __args[6] as Building_TurretGun;
                if (!ShotTraced(gun)) return;
                shotBy.Remove(__instance); shotBy.Add(__instance, gun);
                Vector3 __1 = (Vector3)__args[1];
                Vector3 dest = Traverse.Create(__instance).Field("destination").GetValue<Vector3>();
                LocalTargetInfo used = Traverse.Create(__instance).Field("usedTarget").GetValue<LocalTargetInfo>();
                ShotLog(gun, "projectile " + __instance.def.defName + " launched on " + MapName(__instance.Map) + " from " + __1.ToString("F1") + " to " + dest.ToString("F1") + " (target " + used + ")");
            }
            catch (Exception e) { Log.Warning("[Seafaring Fix] shot trace error: " + e.Message); }
        }

        static void Impact_Pre(Projectile __instance, Thing __0)
        {
            try
            {
                Thing gun = __instance.Launcher as Building_TurretGun;
                if (gun == null) shotBy.TryGetValue(__instance, out gun);
                if (!ShotTraced(gun)) return;
                ShotLog(gun, "projectile " + __instance.def.defName + " hits on " + MapName(__instance.Map) + " at " + __instance.Position + (__0 == null ? " (the ground)" : " (" + __0.LabelShort + ")"));
            }
            catch (Exception e) { Log.Warning("[Seafaring Fix] shot trace error: " + e.Message); }
        }

        static bool Tracing(Thing gun)
        {
            int until;
            return gun != null && traceUntil.TryGetValue(gun.thingIDNumber, out until) && Find.TickManager.TicksGame <= until;
        }

        static void Reset_Pre(Building_TurretGun __instance)
        {
            try
            {
                if (!Tracing(__instance)) return;
                int n; traceLines.TryGetValue(__instance.thingIDNumber, out n);
                if (n > 6) return;
                traceLines[__instance.thingIDNumber] = n + 1;
                Log.Message("[Seafaring Fix] deck gun trace: " + __instance.LabelShort + " target cleared by:\n" + new System.Diagnostics.StackTrace(1, false));
            }
            catch { }
        }

        static void Cast_Post(Verb __instance, LocalTargetInfo __0, bool __result)
        {
            if (__result) return;
            try
            {
                Building_TurretGun gun = __instance == null ? null : __instance.caster as Building_TurretGun;
                if (gun == null || !gun.Spawned || !Vmf.IsDeck(gun.Map)) return;
                int now = Find.TickManager.TicksGame, last;
                if (castLogged.TryGetValue(gun.thingIDNumber, out last) && now - last < 600) return;
                castLogged[gun.thingIDNumber] = now;
                ShootLine line;
                bool lineOk = false;
                try { lineOk = __instance.TryFindShootLineFromTo(gun.Position, __0, out line); } catch { }
                Log.Message("[Seafaring Fix] deck gun: " + gun.LabelShort + " refused to start firing at " + __0 + "; verb state " + __instance.state + ", can hit " + __instance.CanHitTarget(__0) + ", line of fire " + lineOk + "\n" + new System.Diagnostics.StackTrace(1, false));
            }
            catch { }
        }

        static void Shot_Post(Verb_LaunchProjectile __instance, bool __result)
        {
            if (__result) return;
            try
            {
                Building_TurretGun gun = __instance == null ? null : __instance.caster as Building_TurretGun;
                if (gun == null || !gun.Spawned || !Vmf.IsDeck(gun.Map)) return;
                int now = Find.TickManager.TicksGame, last;
                if (castLogged.TryGetValue(-gun.thingIDNumber, out last) && now - last < 600) return;
                castLogged[-gun.thingIDNumber] = now;
                LocalTargetInfo t = Traverse.Create(__instance).Field("currentTarget").GetValue<LocalTargetInfo>();
                Log.Message("[Seafaring Fix] deck gun: " + gun.LabelShort + " shot refused (no projectile) at " + t + (t.HasThing ? " on " + (t.Thing.Map == gun.Map ? "its deck" : "another map") : ""));
            }
            catch { }
        }

        // Ships (with decks) on this map.
        static bool ShipsOn(Map m)
        {
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                if (!Vmf.IsDeck(maps[i])) continue;
                Pawn ship = Vmf.VehicleOf(maps[i]);
                if (ship != null && ship.Spawned && ship.Map == m) return true;
            }
            return false;
        }

        // A target on a ship's deck, or a spot on a ship's hull, seen from this (non-deck) map.
        static bool TargetsShip(Map m, LocalTargetInfo t)
        {
            if (t.HasThing) return t.Thing != null && t.Thing.Spawned && Vmf.IsDeck(t.Thing.Map) && SameSea(m, t.Thing.Map);
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                if (!Vmf.IsDeck(maps[i])) continue;
                Pawn ship = Vmf.VehicleOf(maps[i]);
                if (ship != null && ship.Spawned && ship.Map == m && ship.OccupiedRect().ExpandedBy(1).Contains(t.Cell)) return true;
            }
            return false;
        }

        static void DriveGuns(int now)
        {
            if (curF == null || warmF == null || forcedF == null) return;
            List<Map> maps = Find.Maps;
            for (int mi = 0; mi < maps.Count; mi++)
            {
                Map m = maps[mi];
                bool deckMap = Vmf.IsDeck(m);
                if (!deckMap && !ShipsOn(m)) continue;
                List<Thing> things = m.listerThings.ThingsInGroup(ThingRequestGroup.BuildingArtificial);
                for (int i = 0; i < things.Count; i++)
                {
                    Building_TurretGun gun = things[i] as Building_TurretGun;
                    if (gun == null || !gun.Spawned) continue;
                    try
                    {
                        LocalTargetInfo forced = (LocalTargetInfo)forcedF.GetValue(gun);
                        if (!forced.IsValid) continue;
                        if (!deckMap && !TargetsShip(m, forced)) continue;      // a gun off the ships: only shots into a ship
                        CompMannable mc = gun.TryGetComp<CompMannable>();
                        if (mc != null && forced.HasThing && lastManPawnF != null && forced.Thing == lastManPawnF.GetValue(mc) as Pawn) continue;   // never its own gunner
                        bool manned = mc == null || mc.MannedNow;
                        bool active = gun.Active;
                        Verb v = gun.AttackVerb;
                        LocalTargetInfo cur = (LocalTargetInfo)curF.GetValue(gun);
                        int warm = (int)warmF.GetValue(gun);
                        int cd = cooldownF == null ? 0 : (int)cooldownF.GetValue(gun);
                        int id = gun.thingIDNumber;
                        if (Tracing(gun) && (now % 10 == 0))
                            Log.Message("[Seafaring Fix] deck gun trace: " + gun.LabelShort + " tick " + now + ": active " + active + ", manned " + manned + ", current " + cur + ", forced " + forced + ", warmup " + warm + ", cooldown " + cd + ", verb " + (v == null ? "none" : v.state.ToString()) + ", attack available " + (v != null && v.Available()));
                        // start tracing once it has held the forced target for 5 s without firing
                        int since, fired, until;
                        if (forcedSince.TryGetValue(id, out since) && now - since >= 300 && !(lastFired.TryGetValue(id, out fired) && fired >= since)
                            && (!traceUntil.TryGetValue(id, out until) || now - until > 3600))
                        {
                            traceUntil[id] = now + 180;
                            traceLines[id] = 0;
                            Log.Message("[Seafaring Fix] deck gun trace: " + gun.LabelShort + " has held its forced target 5 s without firing; tracing 3 s\n" + FacingTrace.Explain(gun));
                        }
                        if (!active || !manned || v == null || v.state == VerbState.Bursting) continue;
                        if (warm > 0 || cd > 0) continue;
                        // only a fallback: the gun gets 5 s to fire the way AI-manned guns do (AsAutoTarget) first
                        int fs, fl;
                        if (!forcedSince.TryGetValue(id, out fs) || now - fs < 300) continue;
                        if (lastFired.TryGetValue(id, out fl) && fl >= fs && now - fl < 600) continue;
                        // the turret's own path from warm-up to burst never reached the burst on a deck: the shot is
                        // started directly, as the turret's burst start does (its cooldown follows when the burst ends)
                        int lastTry;
                        if (directTry.TryGetValue(id, out lastTry) && now - lastTry < 30) continue;
                        // inside the gun's minimum range (a mortar's 30 cells): the shot cannot be made - say so
                        try
                        {
                            float minR = v.verbProps == null ? 0f : v.verbProps.minRange;
                            if (minR > 0f)
                            {
                                IntVec3 from = Vmf.IsDeck(gun.Map) ? Vmf.PosOnBase(gun) : gun.Position;
                                IntVec3 to = forced.HasThing ? (forced.Thing.Spawned && Vmf.IsDeck(forced.Thing.Map) ? Vmf.PosOnBase(forced.Thing) : forced.Thing.Position) : forced.Cell;
                                float d = (from - to).LengthHorizontal;
                                if (d < minR)
                                {
                                    directTry[id] = now;
                                    int told;
                                    if (!minRangeTold.TryGetValue(id, out told) || now - told > 900)
                                    {
                                        minRangeTold[id] = now;
                                        Messages.Message(gun.LabelShortCap + " cannot fire: the target is " + Mathf.RoundToInt(d) + " cells away, inside its minimum range of " + Mathf.RoundToInt(minR) + ".", gun, MessageTypeDefOf.RejectInput, false);
                                    }
                                    continue;
                                }
                            }
                        }
                        catch { }
                        directTry[id] = now;
                        curF.SetValue(gun, forced);
                        StartShotTrace(gun, forced, "direct shot from a deck");
                        bool ok = false;
                        string err = null;
                        try { ok = v.TryStartCastOn(forced, false, true, false, false); }
                        catch (Exception e) { err = e.GetType().Name + ": " + e.Message; }
                        if (ShotTraced(gun)) ShotLog(gun, "direct shot started: " + ok + (err == null ? "" : " (" + err + ")") + ", verb now " + v.state);
                        int last;
                        if (!startedLogged.TryGetValue(id, out last) || now - last > 3600)
                        {
                            startedLogged[id] = now;
                            Log.Message("[Seafaring Fix] deck gun: " + gun.LabelShort + " manned with a forced target: shot started directly at " + forced + " -> " + ok + (err == null ? "" : " (" + err + ")"));
                        }
                    }
                    catch { }
                }
            }
        }

        // ---- 4
        static void Tick_Post()
        {
            int now = Find.TickManager.TicksGame;
            try { DriveGuns(now); } catch { }
            if (now % 60 != 17) return;
            // A gunner on the job whose gun still does not count as manned: logged with the gun's state.
            try
            {
                foreach (Map m in Find.Maps)
                {
                    if (!Vmf.IsDeck(m)) continue;
                    IReadOnlyList<Pawn> pawns = m.mapPawns.AllPawnsSpawned;
                    for (int i = 0; i < pawns.Count; i++)
                    {
                        Pawn p = pawns[i];
                        Job j = p.CurJob;
                        if (j == null || j.def != JobDefOf.ManTurret) continue;
                        Building_TurretGun g = j.targetA.Thing as Building_TurretGun;
                        if (g == null) continue;
                        CompMannable mc = g.TryGetComp<CompMannable>();
                        if (mc == null || mc.MannedNow) continue;
                        int last;
                        if (mannedLogged.TryGetValue(g.thingIDNumber, out last) && now - last < 1800) continue;
                        mannedLogged[g.thingIDNumber] = now;
                        Log.Message("[Seafaring Fix] deck gun: " + p.LabelShort + " is on the job manning " + g.LabelShort + " but it does not count as manned; toil " + (p.jobs.curDriver == null ? "?" : p.jobs.curDriver.CurToilString) + ", at the gun's spot " + (p.Position == g.InteractionCell) + "\n" + FacingTrace.Explain(g));
                    }
                }
            }
            catch { }
            foreach (Map m in Find.Maps)
            {
                if (!Vmf.IsDeck(m)) continue;
                List<Thing> guns = m.listerThings.ThingsInGroup(ThingRequestGroup.BuildingArtificial);
                for (int i = 0; i < guns.Count; i++)
                {
                    Building_TurretGun gun = guns[i] as Building_TurretGun;
                    if (gun == null || !gun.Spawned) continue;
                    int id = gun.thingIDNumber;
                    LocalTargetInfo forced = forcedF == null ? LocalTargetInfo.Invalid : (LocalTargetInfo)forcedF.GetValue(gun);
                    int cd = cooldownF == null ? 0 : (int)cooldownF.GetValue(gun);
                    if (cd > 0) lastFired[id] = now;                          // it is cooling down: it fired
                    if (!forced.IsValid) { forcedSince.Remove(id); continue; }
                    int since;
                    if (!forcedSince.TryGetValue(id, out since)) { forcedSince[id] = now; continue; }
                    int fired;
                    if (lastFired.TryGetValue(id, out fired) && fired >= since) continue;
                    if (now - since < 600) continue;
                    int last;
                    if (lastReport.TryGetValue(id, out last) && now - last < 3600) continue;
                    lastReport[id] = now;
                    string extra = "";
                    try
                    {
                        Verb v = gun.AttackVerb;
                        extra = "\n  holding forced target " + forced + " for " + ((now - since) / 60) + " s without firing; can hit it: " + (v != null && v.CanHitTarget(forced));
                        CompMannable man = gun.TryGetComp<CompMannable>();
                        Pawn mp = man == null ? null : Traverse.Create(man).Field("lastManPawn").GetValue<Pawn>();
                        if (mp != null) extra += "; last gunner " + mp.LabelShort + " is doing " + (mp.CurJob == null ? "nothing" : mp.CurJob.def.defName) + (mp.Map == gun.Map ? "" : " on another map");
                    }
                    catch (Exception e) { extra += "\n  (" + e.Message + ")"; }
                    Log.Message(FacingTrace.Explain(gun) + extra);
                }
            }
        }
    }
}
