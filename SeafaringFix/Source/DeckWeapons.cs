// Seafaring Fix - deck weapons. Weapon buildings on a ship's deck (Vehicle Map Framework: the deck is its own small
// map, drawn over the sea) work against the sea map around the ship like on land:
//  - "Set forced target" (mortars and every manned gun, vanilla or modded): the range check of the turret's own
//    OrderAttack compared the clicked sea-map tile with the turret's deck tile, so a valid target read as too close
//    or too far. Every OrderAttack a turret class declares now measures in sea-map coordinates (VMF does this only
//    for the vanilla method, and only while its dynamic patches are on).
//  - Range rings: VMF draws a deck thing's rings on the deck grid, so every cell off the deck was cut away and a
//    mortar's minimum-range ring (and most turrets' range rings) never showed. Rings of weapons on a deck (selected
//    turret, manned gun, pawn, or the gun being aimed) are drawn on the sea map around the weapon's sea-map tile.
//  - No Attack Zone (sunsetmoderteam) read the deck's area grid at a sea-map tile; it is skipped for targets off
//    the turret's own deck.
// The earlier version of this file crashed in its static constructor (Harmony refuses inherited methods), which left
// a half-applied patch calling into a dead class: every forced target of every turret threw, and VMF could no longer
// re-patch OrderAttack. Everything here is resolved by name, guarded, and never throws out of startup.
// Also here: ship faction (ShipFaction.cs) and the Open Seas leviathan's wrath counting as hostile to the player.
// C# 5; see build.sh.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;

namespace SeafaringFix.DeckWeapons
{
    [StaticConstructorOnStartup]
    public static class DeckWeaponsStartup
    {
        static DeckWeaponsStartup()
        {
            var notes = new List<string>();
            try
            {
                Vmf.Init(notes);
                var h = new Harmony("local.seafaringfix.deckweapons");
                Run(notes, "framework patch guard", delegate { VmfGuard.Patch(h, notes); });
                Run(notes, "lookout guard", delegate { LookoutGuard.Patch(h, notes); });
                Run(notes, "animations on deck", delegate { AnimOnDeck.Patch(h, notes); });
                Run(notes, "forced targets", delegate { DeckOrders.Patch(h, notes); });
                Run(notes, "range rings", delegate { DeckRings.Patch(h, notes); });
                Run(notes, "no-attack zones", delegate { DeckRings.PatchNoAttackZone(h, notes); });
                Run(notes, "ship faction", delegate { ShipFaction.Patch(h, notes); });
                Run(notes, "leviathan", delegate { Wrath.Patch(h, notes); });
                Run(notes, "ship blasts", delegate { ShipBlasts.Patch(h, notes); });
                Run(notes, "sea shots into ships", delegate { ShipBlasts.PatchSeaShots(h, notes); });
                Run(notes, "sinking survivors", delegate { Survivors.Patch(h, notes); });
                Run(notes, "as above so below", delegate { DeckBands.Patch(h, notes); });
                Run(notes, "swim facing", delegate { SwimFacing.Patch(h, notes); });
                Run(notes, "facing keeper", delegate { FacingKeeper.Patch(h, notes); });
                Run(notes, "deck effects", delegate { DeckFx.Patch(h, notes); });
                Run(notes, "deck turrets", delegate { DeckTurrets.Patch(h, notes); });
                Run(notes, "deck aiming", delegate { DeckAiming.Patch(h, notes); });
                Run(notes, "deck layers", delegate { DeckLayers.Patch(h, notes); });
                Run(notes, "lighthouse", delegate { LighthouseBeams.Patch(h, notes); });
                Run(notes, "cross-map checks", delegate { CrossMapChecks.Patch(h, notes); });
                if (AccessTools.TypeByName("ManaOdyssey.Vfx.VfxPlayer") != null) Run(notes, "mana odyssey effects", delegate { MoHook(h, notes); });
                Run(notes, "facing trace", delegate { FacingTrace.Patch(h, notes); });
            }
            catch (Exception e) { Log.Error("[Seafaring Fix] deck weapons failed to start: " + e); }
            Log.Message("[Seafaring Fix] deck weapons: " + string.Join("; ", notes.ToArray()));
        }

        // Kept in its own method so Mana Odyssey's types are only touched when it is loaded.
        static void MoHook(Harmony h, List<string> notes) { ManaOdysseyFx.Patch(h, notes); }

        static void Run(List<string> notes, string what, Action a)
        {
            try { a(); }
            catch (Exception e) { notes.Add(what + ": FAILED (" + e.Message + ")"); Log.Warning("[Seafaring Fix] " + what + ": " + e); }
        }
    }

    // Vehicle Map Framework, found by name. Ready is false when it is missing or changed; everything then does nothing.
    public static class Vmf
    {
        public static bool Ready;
        public static Type VehicleType;                              // VehicleMapFramework.VehiclePawnWithMap
        static Func<Map, bool> isVehicleMap;
        static Func<Thing, IntVec3> posOnBase;
        static Func<Map, Map> baseMap;
        public delegate IntVec3 TargetCellFn(ref LocalTargetInfo targ, Thing thing);
        static TargetCellFn targetCell;
        static MethodInfo isVehicleMapOf, toBase, toDeck;
        static PropertyInfo vehicleMapP, focusedP;
        static FieldInfo mapIndexF;

        public static void Init(List<string> notes)
        {
            Type util = AccessTools.TypeByName("VehicleMapFramework.VehicleMapUtility");
            Type tmu = AccessTools.TypeByName("VehicleMapFramework.TargetMapUtility");
            Type focus = AccessTools.TypeByName("VehicleMapFramework.FocusVehicleScope");
            VehicleType = AccessTools.TypeByName("VehicleMapFramework.VehiclePawnWithMap");
            if (util == null || tmu == null || VehicleType == null) { notes.Add("Vehicle Map Framework not loaded"); return; }
            MethodInfo ivm = AccessTools.Method(util, "get_IsVehicleMap", new[] { typeof(Map) });
            MethodInfo pob = AccessTools.Method(util, "get_PositionOnBaseMap", new[] { typeof(Thing) });
            MethodInfo bm = AccessTools.Method(util, "BaseMap", new[] { typeof(Map) });
            MethodInfo tc = AccessTools.Method(tmu, "TargetCellOnBaseMap", new[] { typeof(LocalTargetInfo).MakeByRefType(), typeof(Thing) });
            isVehicleMapOf = AccessTools.Method(util, "IsVehicleMapOf", new[] { typeof(Map), VehicleType.MakeByRefType() });
            toBase = AccessTools.Method(util, "ToBaseMapCoord", new[] { typeof(IntVec3), VehicleType });
            toDeck = AccessTools.Method(util, "ToVehicleMapCoord", new[] { typeof(IntVec3), VehicleType });
            vehicleMapP = AccessTools.Property(VehicleType, "VehicleMap");
            focusedP = focus == null ? null : AccessTools.Property(focus, "FocusedVehicle");
            mapIndexF = AccessTools.Field(typeof(Game), "currentMapIndex");
            if (ivm == null || pob == null || bm == null || tc == null || isVehicleMapOf == null || toBase == null || toDeck == null || vehicleMapP == null)
            { notes.Add("Vehicle Map Framework changed; deck weapons off"); return; }
            isVehicleMap = (Func<Map, bool>)Delegate.CreateDelegate(typeof(Func<Map, bool>), ivm);
            posOnBase = (Func<Thing, IntVec3>)Delegate.CreateDelegate(typeof(Func<Thing, IntVec3>), pob);
            baseMap = (Func<Map, Map>)Delegate.CreateDelegate(typeof(Func<Map, Map>), bm);
            targetCell = (TargetCellFn)Delegate.CreateDelegate(typeof(TargetCellFn), tc);
            Ready = true;
        }

        public static bool CanRedraw
        {
            get { return Ready && mapIndexF != null && mapIndexF.FieldType == typeof(sbyte) && focusedP != null && focusedP.GetSetMethod(true) != null; }
        }

        public static bool IsDeck(Map m) { return Ready && m != null && isVehicleMap(m); }

        // The vehicle whose deck this map is, or null.
        public static Pawn VehicleOf(Map deck)
        {
            if (!Ready || deck == null) return null;
            object[] args = { deck, null };
            if (!(bool)isVehicleMapOf.Invoke(null, args)) return null;
            return args[1] as Pawn;
        }

        public static Map DeckOf(Pawn vehicle)
        {
            if (!Ready || vehicle == null || !VehicleType.IsInstanceOfType(vehicle)) return null;
            try { return vehicleMapP.GetValue(vehicle, null) as Map; } catch { return null; }
        }

        public static IntVec3 PosOnBase(Thing t) { return posOnBase(t); }
        public static Map BaseMap(Map m) { return baseMap(m); }
        public static IntVec3 TargetCell(ref LocalTargetInfo targ, Thing caster) { return targetCell(ref targ, caster); }
        public static IntVec3 ToBase(IntVec3 c, Pawn vehicle) { return (IntVec3)toBase.Invoke(null, new object[] { c, vehicle }); }
        public static IntVec3 ToDeck(IntVec3 c, Pawn vehicle) { return (IntVec3)toDeck.Invoke(null, new object[] { c, vehicle }); }

        public static object Focused
        {
            get { return focusedP.GetValue(null, null); }
            set { focusedP.GetSetMethod(true).Invoke(null, new object[] { value }); }
        }

        public static sbyte MapIndex
        {
            get { return (sbyte)mapIndexF.GetValue(Current.Game); }
            set { mapIndexF.SetValue(Current.Game, value); }
        }
    }

    // Forced targets: the range check in every OrderAttack a turret class declares, in sea-map coordinates.
    public static class DeckOrders
    {
        static readonly IntVec3 Far = new IntVec3(30000, 0, 30000);

        public static void Patch(Harmony h, List<string> notes)
        {
            if (!Vmf.Ready) return;
            var types = new HashSet<Type>();
            types.Add(typeof(Building_TurretGun));
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading)
                if (def.thingClass != null && typeof(Building_Turret).IsAssignableFrom(def.thingClass)) types.Add(def.thingClass);
            var methods = new HashSet<MethodInfo>();
            foreach (Type t in types)
                for (Type c = t; c != null && c != typeof(Building_Turret) && typeof(Building_Turret).IsAssignableFrom(c); c = c.BaseType)
                {
                    MethodInfo m = AccessTools.DeclaredMethod(c, "OrderAttack", new[] { typeof(LocalTargetInfo) });
                    if (m != null && !m.IsAbstract && m.DeclaringType == c) methods.Add(m);
                }
            var tr = new HarmonyMethod(typeof(DeckOrders), "Transpiler");
            tr.priority = Priority.First;
            int ok = 0, failed = 0;
            foreach (MethodInfo m in methods)
            {
                try { if (!HasRangeCheck(PatchProcessor.GetOriginalInstructions(m))) continue; }
                catch { }
                try { h.Patch(m, null, null, tr); ok++; }
                catch (Exception e) { failed++; Log.Warning("[Seafaring Fix] forced-target range left as is for " + m.DeclaringType + ": " + e.Message); }
            }
            notes.Add("forced-target range on " + ok + " turret classes" + (failed > 0 ? " (" + failed + " failed)" : ""));
        }

        // Replaces "targ.Cell - this.Position" with Offset(ref targ, this).
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo cell = AccessTools.PropertyGetter(typeof(LocalTargetInfo), "Cell");
            MethodInfo pos = AccessTools.PropertyGetter(typeof(Thing), "Position");
            MethodInfo sub = AccessTools.Method(typeof(IntVec3), "op_Subtraction");
            MethodInfo offset = AccessTools.Method(typeof(DeckOrders), "Offset");
            var code = new List<CodeInstruction>(instructions);
            for (int i = 0; i < code.Count; i++)
            {
                if (i + 3 < code.Count && code[i].Calls(cell) && code[i + 1].opcode == OpCodes.Ldarg_0 && code[i + 2].Calls(pos)
                    && code[i + 3].Calls(sub) && NoJumpsInto(code, i + 1, 3))
                {
                    code[i].opcode = OpCodes.Ldarg_0;              // keeps the labels of the original instruction
                    code[i].operand = null;
                    yield return code[i];
                    yield return new CodeInstruction(OpCodes.Call, offset);
                    i += 3;
                }
                else yield return code[i];
            }
        }

        static bool HasRangeCheck(List<CodeInstruction> code)
        {
            if (code == null) return true;
            MethodInfo cell = AccessTools.PropertyGetter(typeof(LocalTargetInfo), "Cell");
            MethodInfo pos = AccessTools.PropertyGetter(typeof(Thing), "Position");
            for (int i = 0; i + 2 < code.Count; i++)
                if (code[i].Calls(cell) && code[i + 1].opcode == OpCodes.Ldarg_0 && code[i + 2].Calls(pos)) return true;
            return false;
        }

        static bool NoJumpsInto(List<CodeInstruction> code, int start, int count)
        {
            for (int k = start; k < start + count; k++)
                if (code[k].labels.Count > 0 || code[k].blocks.Count > 0) return false;
            return true;
        }

        static Map Root(Map m)
        {
            if (m == null) return null;
            if (!Vmf.IsDeck(m)) return m;
            Map b = Vmf.BaseMap(m);
            return b ?? m;
        }

        // targ.Cell - gun.Position, in sea-map coordinates when the gun or its target is on a deck.
        public static IntVec3 Offset(ref LocalTargetInfo targ, Building_Turret gun)
        {
            IntVec3 d = OffsetRaw(ref targ, gun);
            try { Report(targ, gun, d); } catch { }
            return d;
        }

        // One log line when a deck gun's order would be refused, with the numbers that refused it.
        static int lastReport = -9999;
        static void Report(LocalTargetInfo targ, Building_Turret gun, IntVec3 d)
        {
            if (!Vmf.Ready || gun == null || !gun.Spawned || !Vmf.IsDeck(gun.Map)) return;
            Verb v = gun.AttackVerb;
            if (v == null) return;
            float dist = d.LengthHorizontal, max = v.EffectiveRange, min = v.verbProps.EffectiveMinRange(targ, gun);
            if (dist <= max && dist >= min) return;
            int now = Find.TickManager.TicksGame;
            if (now - lastReport < 60) return;
            lastReport = now;
            string what = targ.HasThing
                ? targ.Thing.LabelShort + " on " + (targ.Thing.Map == null ? "?" : (Vmf.IsDeck(targ.Thing.Map) ? "a deck" : "the sea")) + " at " + targ.Thing.Position
                : "cell " + targ.Cell;
            Log.Warning("[Seafaring Fix] deck order refused: " + gun.LabelShort + " at deck " + gun.Position + " / sea " + Vmf.PosOnBase(gun)
                + ", target " + what + ", viewing " + (Find.CurrentMap == gun.Map ? "the deck" : "the sea")
                + ", distance " + dist.ToString("0.0") + ", allowed " + min.ToString("0.0") + "-" + max.ToString("0.0")
                + " (weapon's own range " + v.verbProps.range.ToString("0.0") + ")");
        }

        static IntVec3 OffsetRaw(ref LocalTargetInfo targ, Building_Turret gun)
        {
            try
            {
                if (Vmf.Ready && gun != null && gun.Spawned)
                {
                    bool gunOnDeck = Vmf.IsDeck(gun.Map);
                    Thing t = targ.HasThing ? targ.Thing : null;
                    bool targOnDeck = t != null && t.Spawned && Vmf.IsDeck(t.Map);
                    if (gunOnDeck || targOnDeck)
                    {
                        if (t != null && t.Spawned && t.Map == gun.Map) return t.Position - gun.Position;   // same deck
                        if (t != null && !t.Spawned) return targ.Cell - gun.Position;
                        if (t != null && Root(t.Map) != Root(gun.Map)) return Far;   // a deck's sea, or the sea itself
                        if (t != null && gunOnDeck && !targOnDeck) return t.Position - Vmf.PosOnBase(gun);   // a target on the open sea itself
                        // A spot clicked on the open sea (the player looks at the sea, not the deck): already in sea coordinates.
                        if (t == null && gunOnDeck && Find.CurrentMap != null && Find.CurrentMap != gun.Map && Find.CurrentMap == Root(gun.Map)) return targ.Cell - Vmf.PosOnBase(gun);
                        return Vmf.TargetCell(ref targ, gun) - Vmf.PosOnBase(gun);
                    }
                }
            }
            catch (Exception e) { Warn(e); }
            return targ.Cell - gun.Position;
        }

        static bool warned;
        static void Warn(Exception e)
        {
            if (warned) return;
            warned = true;
            Log.Warning("[Seafaring Fix] deck forced-target range fell back to the game's own: " + e.Message);
        }
    }

    // Range rings of weapons on a deck, drawn on the sea map around the weapon.
    public static class DeckRings
    {
        static readonly List<IntVec3> cells = new List<IntVec3>();
        static bool busy, warned;
        static FieldInfo targetingSourceF;

        public static void Patch(Harmony h, List<string> notes)
        {
            if (!Vmf.CanRedraw) { notes.Add("range rings: Vehicle Map Framework changed; left as is"); return; }
            MethodInfo ring = AccessTools.Method(typeof(GenDraw), "DrawRadiusRing", new[] { typeof(IntVec3), typeof(float), typeof(Color), typeof(Func<IntVec3, bool>) });
            targetingSourceF = AccessTools.Field(typeof(Targeter), "targetingSource");
            if (ring == null) { notes.Add("range rings: the game changed; left as is"); return; }
            var pre = new HarmonyMethod(typeof(DeckRings), "Ring_Prefix");
            pre.priority = Priority.First;
            h.Patch(ring, pre);
            notes.Add("range rings: drawn on the sea");
        }

        static bool Ring_Prefix(IntVec3 center, float radius, Color color, Func<IntVec3, bool> predicate)
        {
            if (busy || !Vmf.Ready || radius <= 0f || radius > GenRadial.MaxRadialPatternRadius) return true;
            try
            {
                Thing owner = Owner(center);
                if (owner == null) return true;
                Map deck = owner.Map;
                Pawn ship = Vmf.VehicleOf(deck);
                if (ship == null || !ship.Spawned || ship.Map == null) return true;
                Map sea = ship.Map;
                IntVec3 mid = Vmf.ToBase(center, ship);
                cells.Clear();
                int n = GenRadial.NumCellsInRadius(radius);
                for (int i = 0; i < n; i++)
                {
                    IntVec3 c = mid + GenRadial.RadialPattern[i];
                    if (!c.InBounds(sea)) continue;
                    if (predicate != null)
                    {
                        IntVec3 d = Vmf.ToDeck(c, ship);
                        if (d.InBounds(deck) && !predicate(d)) continue;
                    }
                    cells.Add(c);
                }
                busy = true;
                sbyte index = Vmf.MapIndex;
                object focused = Vmf.Focused;
                try
                {
                    Vmf.MapIndex = (sbyte)sea.Index;
                    Vmf.Focused = null;
                    GenDraw.DrawFieldEdges(cells, color, null, null, 2900);
                }
                finally
                {
                    Vmf.MapIndex = index;
                    Vmf.Focused = focused;
                    busy = false;
                }
                return false;
            }
            catch (Exception e)
            {
                busy = false;
                if (!warned) { warned = true; Log.Warning("[Seafaring Fix] deck range ring left to Vehicle Map Framework: " + e.Message); }
                return true;
            }
        }

        // The weapon on a deck whose ring this is: a selected one standing on that deck tile, or the one being aimed.
        static Thing Owner(IntVec3 center)
        {
            Selector sel = Find.Selector;
            if (sel != null)
            {
                List<object> objs = sel.SelectedObjects;
                for (int i = 0; i < objs.Count; i++)
                {
                    Thing t = objs[i] as Thing;
                    if (Candidate(t, center)) return t;
                }
            }
            Targeter tg = Find.Targeter;
            if (tg != null && targetingSourceF != null)
            {
                ITargetingSource src = targetingSourceF.GetValue(tg) as ITargetingSource;
                Thing caster = src == null ? null : src.Caster;
                if (Candidate(caster, center)) return caster;
            }
            return null;
        }

        static bool Candidate(Thing t, IntVec3 center)
        {
            if (t == null || !t.Spawned || t.Position != center || !Vmf.IsDeck(t.Map)) return false;
            return IsWeapon(t);
        }

        // Anything with a turret's or a pawn's verbs, a manned gun, or a building from the Security tab.
        public static bool IsWeapon(Thing t)
        {
            if (t is Building_Turret || t is Pawn) return true;
            ThingWithComps twc = t as ThingWithComps;
            if (twc != null && twc.GetComp<CompMannable>() != null) return true;
            DesignationCategoryDef cat = t.def == null ? null : t.def.designationCategory;
            return cat != null && cat.defName == "Security";
        }

        // No Attack Zone reads the turret's own map's area at the target's tile; for a target off the turret's deck
        // that is the wrong grid (and can be out of range), so it is skipped there.
        public static void PatchNoAttackZone(Harmony h, List<string> notes)
        {
            Type t = AccessTools.TypeByName("NoAttackZone.Building_Turret_IsValidTarget_Patch");
            if (t == null) return;
            MethodInfo post = AccessTools.Method(t, "Postfix");
            if (post == null) { notes.Add("no-attack zones: mod changed; left as is"); return; }
            h.Patch(post, new HarmonyMethod(typeof(DeckRings), "NoAttackZone_Prefix"));
            notes.Add("no-attack zones: deck turrets skip it for targets off the deck");
        }

        static bool NoAttackZone_Prefix(object[] __args)
        {
            try
            {
                if (!Vmf.Ready || __args == null) return true;
                Thing target = null, turret = null;
                foreach (object o in __args)
                {
                    if (o is Building_Turret) turret = (Thing)o;
                    else if (o is Thing) target = (Thing)o;
                }
                if (turret == null || !turret.Spawned || !Vmf.IsDeck(turret.Map)) return true;
                return target != null && target.Spawned && target.Map == turret.Map;
            }
            catch { return true; }
        }
    }

    // Open Seas' leviathan in its wrath counts as hostile to the player and everything of theirs, so turrets engage it.
    public static class Wrath
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            if (DefDatabase<MentalStateDef>.GetNamedSilentFail("OS_LeviathanWrath") == null) return;
            MethodInfo thing = AccessTools.DeclaredMethod(typeof(MentalState), "ForceHostileTo", new[] { typeof(Thing) });
            MethodInfo faction = AccessTools.DeclaredMethod(typeof(MentalState), "ForceHostileTo", new[] { typeof(Faction) });
            if (thing != null) h.Patch(thing, null, new HarmonyMethod(typeof(Wrath), "Thing_Post"));
            if (faction != null) h.Patch(faction, null, new HarmonyMethod(typeof(Wrath), "Faction_Post"));
            notes.Add("leviathan wrath: hostile to the player");
        }

        static bool IsWrath(MentalState s) { return s != null && s.def != null && s.def.defName == "OS_LeviathanWrath"; }

        static void Thing_Post(MentalState __instance, Thing t, ref bool __result)
        {
            if (!__result && t != null && t.Faction == Faction.OfPlayer && IsWrath(__instance)) __result = true;
        }

        static void Faction_Post(MentalState __instance, Faction f, ref bool __result)
        {
            if (!__result && f != null && f == Faction.OfPlayer && IsWrath(__instance)) __result = true;
        }
    }
}
