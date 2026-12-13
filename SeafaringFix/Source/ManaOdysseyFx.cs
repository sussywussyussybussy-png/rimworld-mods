// Seafaring Fix - Mana Odyssey's spell effects on a ship's deck.
// Mana Odyssey draws its own effects (and fires their sounds) from a map component that only runs while its map is
// the one being viewed - and a deck is a separate small map under the sea being viewed, so every spell cast on or at
// a deck was invisible and silent, though its damage landed. While the deck is not itself being viewed, an effect
// played on a deck is played on the sea under it at the same spot; one that follows a pawn on the deck still
// follows it (Vehicle Map Framework already reports a deck pawn's position on the sea).
// Only switched on when Mana Odyssey is loaded (this file is compiled against its assembly).
// C# 5; built into SeafaringFix.DeckWeapons.dll (see build.sh).
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using ManaOdyssey.Vfx;
using UnityEngine;
using Verse;

namespace SeafaringFix.DeckWeapons
{
    public static class ManaOdysseyFx
    {
        static MethodInfo attachM, playM;

        // Called only after checking that Mana Odyssey's types exist.
        public static void Patch(Harmony h, List<string> notes)
        {
            Type player = typeof(VfxPlayer);
            int n = 0;
            foreach (MethodInfo m in player.GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                string pre = null;
                if (m.Name == "Play") pre = "Play_Prefix";
                else if (m.Name == "PlayTravel" || m.Name == "PlaySpan") pre = "Line_Prefix";
                else if (m.Name == "PlayAttached") pre = "Attached_Prefix";
                if (pre == null) continue;
                h.Patch(m, new HarmonyMethod(typeof(ManaOdysseyFx), pre) { priority = Priority.First }, pre == "Attached_Prefix" ? null : new HarmonyMethod(typeof(ManaOdysseyFx), "Remember_Postfix"));
                n++;
            }
            attachM = AccessTools.Method(typeof(MapComponent_Vfx), "Attach");
            foreach (MethodInfo m in player.GetMethods(BindingFlags.Public | BindingFlags.Static)) if (m.Name == "Play" && m.GetParameters().Length == 7) playM = m;

            // Effects moved later (an aiming circle following the cursor, a beam retargeted): the moves of an effect
            // that was moved from a deck to the sea are moved the same way.
            instF = AccessTools.Field(typeof(VfxHandle), "instance");
            int moves = 0;
            foreach (string name in new[] { "SetPosition", "Retarget", "Span" })
            {
                MethodInfo m = AccessTools.Method(typeof(VfxHandle), name);
                if (m == null || instF == null) continue;
                h.Patch(m, new HarmonyMethod(typeof(ManaOdysseyFx), name + "_Prefix") { priority = Priority.First });
                moves++;
            }
            // The cursor spot of a caster on a deck: Mana Odyssey asks for the mouse cell and, when it is not on the
            // caster's own map (it is the sea's), falls back to the caster's own tile - so the aiming circle sat
            // under the caster instead of following the cursor. It is the spot of the sea under the cursor instead.
            MethodInfo cursor = AccessTools.Method(typeof(ManaOdyssey.CompManaCast), "CursorSpot");
            if (cursor != null) { h.Patch(cursor, null, new HarmonyMethod(typeof(ManaOdysseyFx), "Cursor_Post")); moves++; }

            // Spells across ship and sea: Mana Odyssey's target check (range, bounds, roof, sight, footing) mixed the
            // caster's position on its own map with the target's position on another (a pawn on a deck seen from the
            // sea: "out of range" two tiles away). When caster and target are on different maps of one sea, the whole
            // check is made on the sea: every position and map in it is the sea's, and the hull does not block sight.
            ctxCasterF = AccessTools.Field(typeof(ManaOdyssey.SpellContext), "caster");
            MethodInfo check = AccessTools.Method(typeof(ManaOdyssey.ManaAim), "Check");
            if (check != null && ctxCasterF != null)
            {
                h.Patch(check, new HarmonyMethod(typeof(ManaOdysseyFx), "Check_Pre"), null, new HarmonyMethod(typeof(ManaOdysseyFx), "Check_Transpiler"), new HarmonyMethod(typeof(ManaOdysseyFx), "Check_Fin"));
                MethodInfo los = AccessTools.Method(typeof(GenSight), "LineOfSight", new[] { typeof(IntVec3), typeof(IntVec3), typeof(Map), typeof(bool), typeof(Func<IntVec3, bool>), typeof(int), typeof(int) });
                if (los != null) h.Patch(los, null, new HarmonyMethod(typeof(ManaOdysseyFx), "Sight_Post"));
                notes.Add("Mana Odyssey spells aimed across ship and sea");
            }
            notes.Add("Mana Odyssey spell effects on decks shown (" + n + " hooks, " + moves + " for moving ones)");
            PatchPositions(h, notes);
        }

        // ---- where a spell is aimed and where it lands, on a deck and across ships
        // Mana Odyssey takes everyone's position from DrawPos - and Vehicle Map Framework gives a deck pawn's DrawPos on
        // the sea whenever its deck is not the map in view. The spell is worked out on the caster's map (the deck) with
        // those sea positions: aimed far off, landing on nobody - no damage on a deck at all, and across ships it went
        // any which way. In Mana Odyssey's own spell code (not its drawing, which is moved to the sea above), a thing's
        // position is its position on the spell's map: its own deck cell, or - for a target on another ship or on the
        // sea - its spot expressed on the caster's map. And whatever lands on a spot also finds those standing at that
        // spot on the sea or on any other deck there.
        static MethodInfo toBaseVm, toDeckVm;
        [ThreadStatic] static Map spellMap;

        static void PatchPositions(Harmony h, List<string> notes)
        {
            Type util = AccessTools.TypeByName("VehicleMapFramework.VehicleMapUtility");
            if (util == null || Vmf.VehicleType == null) return;
            toBaseVm = AccessTools.Method(util, "ToBaseMapCoord", new[] { typeof(Vector3), Vmf.VehicleType });
            toDeckVm = AccessTools.Method(util, "ToVehicleMapCoord", new[] { typeof(Vector3), Vmf.VehicleType });
            if (toBaseVm == null || toDeckVm == null) { notes.Add("Mana Odyssey spells on decks: Vehicle Map Framework's conversions not found"); return; }

            int n = 0;
            int landings = 0, aims = 0;
            foreach (Type t in typeof(ManaOdyssey.SpellCaster).Assembly.GetTypes())
            {
                string ns = t.FullName ?? "";
                if (ns.StartsWith("ManaOdyssey.Vfx")) continue;                 // drawing: handled above
                foreach (MethodInfo m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
                {
                    if (m.IsAbstract || m.ContainsGenericParameters) continue;
                    bool uses = false, applies = false;
                    try
                    {
                        if (m.GetMethodBody() == null) continue;
                        foreach (KeyValuePair<System.Reflection.Emit.OpCode, object> ins in PatchProcessor.ReadMethodBody(m))
                        {
                            MethodInfo op = ins.Value as MethodInfo;
                            if (op == null) continue;
                            if (op.Name == "get_DrawPos" && typeof(Thing).IsAssignableFrom(op.DeclaringType)) uses = true;
                            else if (op.Name == "Apply" && op.DeclaringType == typeof(ManaOdyssey.SpellEffect) && ins.Key == System.Reflection.Emit.OpCodes.Callvirt) applies = true;
                        }
                    }
                    catch { continue; }
                    // wherever an effect is set off: it is run on the map it lands on (ApplyAt)
                    if (applies) { try { h.Patch(m, null, null, new HarmonyMethod(typeof(ManaOdysseyFx), "Apply_Transpiler")); landings++; } catch { } }
                    if (!uses) continue;
                    try { h.Patch(m, null, null, new HarmonyMethod(typeof(ManaOdysseyFx), "Pos_Transpiler")); n++; } catch { }
                }
            }
            MethodInfo cast = AccessTools.Method(typeof(ManaOdyssey.SpellCaster), "Cast");
            if (cast != null) h.Patch(cast, new HarmonyMethod(typeof(ManaOdysseyFx), "Cast_Pre"), null, null, new HarmonyMethod(typeof(ManaOdysseyFx), "Map_Fin"));
            MethodInfo ptick = AccessTools.Method(typeof(ManaOdyssey.SpellProjectile), "Tick", new[] { typeof(Map) });
            if (ptick != null) h.Patch(ptick, new HarmonyMethod(typeof(ManaOdysseyFx), "Proj_Pre"), null, new HarmonyMethod(typeof(ManaOdysseyFx), "Flight_Transpiler"), new HarmonyMethod(typeof(ManaOdysseyFx), "Map_Fin"));
            // the aim, taken where the target really stands (see "a spell whose target is on another map")
            foreach (string name in new[] { "ResolveAim", "Stream", "PlayPlaced" })
            {
                MethodInfo am = AccessTools.Method(typeof(ManaOdyssey.SpellRun), name);
                if (am == null) continue;
                try { h.Patch(am, null, null, new HarmonyMethod(typeof(ManaOdysseyFx), "Aim_Transpiler")); aims++; } catch (Exception e) { Log.Warning("[Seafaring Fix] Mana Odyssey aim (" + name + "): " + e.Message); }
            }
            MethodInfo face = AccessTools.Method(AccessTools.TypeByName("ManaOdyssey.JobDriver_ManaCast"), "Face");
            if (face != null) { try { h.Patch(face, null, null, new HarmonyMethod(typeof(ManaOdysseyFx), "Aim_Transpiler")); aims++; } catch { } }
            MethodInfo resolve = AccessTools.Method(typeof(ManaOdyssey.ManaAim), "Resolve");
            if (resolve != null) { h.Patch(resolve, null, new HarmonyMethod(typeof(ManaOdysseyFx), "Resolve_Post")); aims++; }
            MethodInfo after = AccessTools.Method(typeof(ManaOdyssey.MapComponent_ManaCast), "After", new[] { typeof(int), typeof(Action) });
            if (after != null) h.Patch(after, new HarmonyMethod(typeof(ManaOdysseyFx), "After_Pre"));
            momentPosF = AccessTools.Field(typeof(ManaOdyssey.SpellMoment), "pos");
            originF = AccessTools.Field(typeof(ManaOdyssey.SpellRun), "origin");
            targetPosF = AccessTools.Field(typeof(ManaOdyssey.SpellRun), "targetPos");
            aimPosF = AccessTools.Field(typeof(ManaOdyssey.SpellRun), "aimPos");
            acrossF = AccessTools.Field(typeof(ManaOdyssey.SpellRun), "across");
            aimDirF = AccessTools.Field(typeof(ManaOdyssey.SpellRun), "aimDir");
            landingReady = momentPosF != null && originF != null && targetPosF != null && aimPosF != null && acrossF != null && aimDirF != null;
            Type area = AccessTools.TypeByName("ManaOdyssey.SpellArea");
            ctxMapF = AccessTools.Field(typeof(ManaOdyssey.SpellContext), "map");
            ctxSizeM = AccessTools.Method(typeof(ManaOdyssey.SpellContext), "Size", new[] { typeof(float) });
            MethodInfo things = area == null || ctxMapF == null || ctxSizeM == null ? null : AccessTools.Method(area, "Things");
            if (things != null) h.Patch(things, null, new HarmonyMethod(typeof(ManaOdysseyFx), "Things_Post"));
            MethodInfo caught = AccessTools.Method(typeof(ManaOdyssey.SpellRun), "Caught", new[] { typeof(IntVec3) });
            if (caught != null && ctxMapF != null) h.Patch(caught, null, new HarmonyMethod(typeof(ManaOdysseyFx), "Caught_Post"));
            notes.Add("Mana Odyssey spells aimed and landing on decks and across ships (" + n + " places, " + aims + " aims, " + landings + " landings" + (after != null ? "" : ", NO deferred hook") + (landingReady ? "" : ", landing on other maps OFF: fields not found") + "; rewritten: " + aimSwaps + " aim reads, " + flightSwaps + " flight reads, " + applySwaps + " effect calls)");
            if (aimSwaps == 0 || flightSwaps == 0 || applySwaps == 0) Log.Warning("[Seafaring Fix] Mana Odyssey across ships: part of the fix found nothing to attach to (aim " + aimSwaps + ", flight " + flightSwaps + ", effects " + applySwaps + "). Spells between ship and sea will not work right.");
        }

        // Which spell a piece of Mana Odyssey's code belongs to decides the map positions are wanted on: the spell
        // itself (a SpellRun is its own context), a spell context handed in, or the caster's own spell comp. Where none
        // is to hand, the cast in progress (spellMap) or the thing's own map.
        static IEnumerable<CodeInstruction> Pos_Transpiler(IEnumerable<CodeInstruction> code, MethodBase original)
        {
            MethodInfo plain = AccessTools.Method(typeof(ManaOdysseyFx), "SpellPos");
            MethodInfo inCtx = AccessTools.Method(typeof(ManaOdysseyFx), "SpellPosIn");
            int ctxArg = -1;
            try
            {
                Type ctxT = typeof(ManaOdyssey.SpellContext);
                if (original != null && !original.IsStatic && (ctxT.IsAssignableFrom(original.DeclaringType) || typeof(ThingComp).IsAssignableFrom(original.DeclaringType))) ctxArg = 0;
                else if (original != null)
                {
                    ParameterInfo[] ps = original.GetParameters();
                    for (int i = 0; i < ps.Length; i++)
                        if (ctxT.IsAssignableFrom(ps[i].ParameterType)) { ctxArg = i + (original.IsStatic ? 0 : 1); break; }
                }
            }
            catch { ctxArg = -1; }
            foreach (CodeInstruction c in code)
            {
                MethodInfo op = c.operand as MethodInfo;
                if (op != null && (c.opcode == System.Reflection.Emit.OpCodes.Callvirt || c.opcode == System.Reflection.Emit.OpCodes.Call)
                    && op.Name == "get_DrawPos" && typeof(Thing).IsAssignableFrom(op.DeclaringType))
                {
                    if (ctxArg < 0) { c.opcode = System.Reflection.Emit.OpCodes.Call; c.operand = plain; yield return c; continue; }
                    // the thing is on the stack: add the context, then ours (labels stay on the first instruction)
                    CodeInstruction load = CodeInstruction.LoadArgument(ctxArg);
                    load.labels.AddRange(c.labels); c.labels.Clear();
                    load.blocks.AddRange(c.blocks); c.blocks.Clear();
                    yield return load;
                    yield return new CodeInstruction(System.Reflection.Emit.OpCodes.Call, inCtx);
                    continue;
                }
                yield return c;
            }
        }


        public static Vector3 SpellPosIn(Thing t, object ctx)
        {
            Map on = null;
            try
            {
                ThingComp comp = ctx as ThingComp;
                if (comp != null) on = comp.parent != null && comp.parent.Spawned ? comp.parent.Map : null;
                else if (ctx != null && ctxMapF != null)
                {
                    on = ctxMapF.GetValue(ctx) as Map;
                    if (on == null && ctxCasterF != null) { Pawn c = ctxCasterF.GetValue(ctx) as Pawn; if (c != null && c.Spawned) on = c.Map; }
                }
            }
            catch { on = null; }
            Map was = spellMap;
            if (on != null) spellMap = on;
            try { return SpellPos(t); }
            finally { spellMap = was; }
        }

        // The pawn caught around a spot: also one standing there on the sea or on another ship's deck.
        static void Caught_Post(ManaOdyssey.SpellRun __instance, IntVec3 spot, ref Pawn __result)
        {
            if (__result != null) return;
            try
            {
                Map m = __instance.map;
                Map root = RootOf(m);
                if (root == null) return;
                ManaOdyssey.SpellCast cast = __instance.Cast;
                float r = cast == null ? 0f : Mathf.Min(__instance.Size(cast.detect), GenRadial.MaxRadialPatternRadius - 1f);
                int cells = GenRadial.NumCellsInRadius(r);
                Vector3 sea = SeaOf(m, spot.ToVector3Shifted());
                foreach (Map o in OtherMaps(m, root))
                {
                    IntVec3 c0 = Floor(OnMap(sea, o));
                    for (int i = 0; i < cells; i++)
                    {
                        IntVec3 c = c0 + GenRadial.RadialPattern[i];
                        if (!c.InBounds(o)) continue;
                        List<Thing> l = c.GetThingList(o);
                        for (int k = 0; k < l.Count; k++)
                        {
                            Pawn p = l[k] as Pawn;
                            if (p == null || p.Dead || Vmf.VehicleType.IsInstanceOfType(p)) continue;
                            if (p == __instance.caster && (cast == null || !cast.detectSelf)) continue;
                            __result = p;
                            return;
                        }
                    }
                }
            }
            catch { }
        }

        static List<Map> OtherMaps(Map m, Map root)
        {
            var list = new List<Map>();
            if (root != m) list.Add(root);
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                Map d = maps[i];
                if (d == m || !Vmf.IsDeck(d)) continue;
                Pawn s = Vmf.VehicleOf(d);
                if (s != null && s.Spawned && s.Map == root) list.Add(d);
            }
            return list;
        }

        static void Cast_Pre(Pawn __0, ManaOdyssey.SpellDef __1, ref LocalTargetInfo __2, out Map __state)
        {
            __state = spellMap;
            spellMap = __0 != null && __0.Spawned ? __0.Map : null;
        }
        // A spot aimed at on another map keeps what it was aimed with (the aimed-spot stand-in, or whoever stands
        // there). Mana Odyssey boils every aim that is not at a thing down to a bare cell number before it gives the
        // order, and a cell number says nothing of its map: aimed from a deck at the sea or at another ship (or from
        // the sea at a deck), the order went to that number on the caster's own grid.
        static void Resolve_Post(ManaOdyssey.SpellContext __0, LocalTargetInfo __1, ref LocalTargetInfo __result)
        {
            try
            {
                if (!Vmf.Ready || __0 == null || __0.caster == null || !__0.caster.Spawned) return;
                if (!__1.HasThing || __1.Thing == null || !__1.Thing.Spawned) return;
                if (Sibling(__1.Thing.Map, __0.caster.Map)) __result = __1;
            }
            catch { }
        }

        static void Proj_Pre(Map map, out Map __state)
        {
            __state = spellMap;
            spellMap = map;
        }

        static Exception Map_Fin(Exception __exception, Map __state)
        {
            spellMap = __state;
            return __exception;
        }

        static Vector3 ToBaseV(Vector3 v, Pawn ship) { return (Vector3)toBaseVm.Invoke(null, new object[] { v, ship }); }
        static Vector3 ToDeckV(Vector3 v, Pawn ship) { return (Vector3)toDeckVm.Invoke(null, new object[] { v, ship }); }

        // A thing's position on its own map (a deck thing: on its deck's grid, whichever map is in view).
        static Vector3 OwnPos(Thing t, Vector3 drawPos)
        {
            if (!Vmf.IsDeck(t.Map)) return drawPos;
            IntVec3 c = drawPos.ToIntVec3();
            if (c.InBounds(t.Map) && (c - t.Position).LengthHorizontalSquared <= 9) return drawPos;   // already on the deck's grid
            CellRect occ = t.OccupiedRect();
            Vector3 tc = new Vector3((occ.minX + occ.maxX + 1) * 0.5f, 0f, (occ.minZ + occ.maxZ + 1) * 0.5f);
            return new Vector3(tc.x, drawPos.y, tc.z);
        }

        // A spot of the sea, on map m (a deck over that sea, or the sea itself).
        static Vector3 OnMap(Vector3 sea, Map m)
        {
            if (!Vmf.IsDeck(m)) return sea;
            Pawn ship = Vmf.VehicleOf(m);
            if (ship == null || !ship.Spawned) return sea;
            Vector3 d = ToDeckV(sea, ship);
            return new Vector3(d.x, sea.y, d.z);
        }

        // A spot on map m (a deck, or the sea), on the sea.
        static Vector3 SeaOf(Map m, Vector3 own)
        {
            if (!Vmf.IsDeck(m)) return own;
            Pawn ship = Vmf.VehicleOf(m);
            if (ship == null || !ship.Spawned) return own;
            Vector3 b = ToBaseV(own, ship);
            return new Vector3(b.x, own.y, b.z);
        }

        public static Vector3 SpellPos(Thing t)
        {
            Vector3 v = t.DrawPos;
            try
            {
                if (!Vmf.Ready || !t.Spawned) return v;
                Map m = t.Map, on = spellMap;
                Vector3 own = OwnPos(t, v);
                if (on == null || on == m) return own;
                Map ra = RootOf(on), rb = RootOf(m);
                if (ra == null || ra != rb) return own;
                return OnMap(SeaOf(m, own), on);
            }
            catch { return v; }
        }

        // ---- a spell whose target is on another map of the same sea (ship to ship, deck to sea, sea to deck)
        // A cast is a SpellRun, started by the casting job (not by SpellCaster.Cast, which only the mod's own dev tool
        // calls). Three things in it only ever knew one map:
        //  - the aim: a target on another map was not taken where it stands but as its bare cell number, read on the
        //    caster's grid - so the spell flew to an unrelated spot (often on the caster's own ship);
        //  - the flight: a bolt only looked for who is in its way on the caster's map;
        //  - the landing: every effect refuses anything that is not on the spell's map, and puts whatever it makes
        //    (blast, smoke, summon, wall) on the spell's map.
        // So: the aim is taken as the target's real spot, expressed on the caster's grid; a bolt in flight also meets
        // whoever stands at that spot on the sea or on another deck; and an effect that lands on another map is run
        // there - for as long as it runs, the spell's map and its positions are that map's.
        static Map CtxMap(object ctx)
        {
            try
            {
                ManaOdyssey.SpellContext sc = ctx as ManaOdyssey.SpellContext;
                if (sc != null)
                {
                    if (sc.map != null) return sc.map;
                    return sc.caster != null && sc.caster.Spawned ? sc.caster.Map : null;
                }
                ThingComp comp = ctx as ThingComp;
                if (comp != null) return comp.parent != null && comp.parent.Spawned ? comp.parent.Map : null;
                Verse.AI.JobDriver jd = ctx as Verse.AI.JobDriver;
                if (jd != null) return jd.pawn != null && jd.pawn.Spawned ? jd.pawn.Map : null;
            }
            catch { }
            return null;
        }

        // Two different maps of one sea (a deck and its sea, or two decks over the same sea).
        static bool Sibling(Map a, Map b)
        {
            if (a == null || b == null || a == b) return false;
            Map ra = RootOf(a);
            return ra != null && ra == RootOf(b);
        }

        static IntVec3 Floor(Vector3 v) { return new IntVec3(Mathf.FloorToInt(v.x), 0, Mathf.FloorToInt(v.z)); }

        // Where a thing of another map stands, as a cell of map `on`.
        static IntVec3 CellOn(Thing th, Map on) { return Floor(OnMap(SeaOf(th.Map, OwnPos(th, th.DrawPos)), on)); }

        // A cell of one map, as a cell of another.
        static IntVec3 CellAcross(IntVec3 c, Map from, Map to) { return Floor(OnMap(SeaOf(from, c.ToVector3Shifted()), to)); }

        // In the aim: a target on another map of the same sea counts as on the spell's map (its position is then taken
        // through SpellPos, on the caster's grid), and its cell is its spot on the caster's grid.
        public static Map AimMap(Thing t, object ctx)
        {
            Map m = t.Map;
            try { Map on = CtxMap(ctx); if (Vmf.Ready && Sibling(m, on)) return on; } catch { }
            return m;
        }

        public static IntVec3 AimCell(ref LocalTargetInfo t, object ctx)
        {
            try
            {
                if (Vmf.Ready && t.HasThing && t.Thing != null && t.Thing.Spawned)
                {
                    Map on = CtxMap(ctx);
                    if (Sibling(t.Thing.Map, on)) return CellOn(t.Thing, on);
                }
            }
            catch { }
            return t.Cell;
        }

        // For instance methods whose `this` tells the spell's map (the SpellRun itself, the casting job).
        static IEnumerable<CodeInstruction> Aim_Transpiler(IEnumerable<CodeInstruction> code)
        {
            MethodInfo cell = AccessTools.PropertyGetter(typeof(LocalTargetInfo), "Cell");
            MethodInfo map = AccessTools.PropertyGetter(typeof(Thing), "Map");
            MethodInfo myCell = AccessTools.Method(typeof(ManaOdysseyFx), "AimCell");
            MethodInfo myMap = AccessTools.Method(typeof(ManaOdysseyFx), "AimMap");
            foreach (CodeInstruction c in code)
            {
                MethodInfo m = c.operand as MethodInfo;
                bool isCall = c.opcode == System.Reflection.Emit.OpCodes.Call || c.opcode == System.Reflection.Emit.OpCodes.Callvirt;
                bool isCell = isCall && m != null && m.Name == "get_Cell" && m.DeclaringType == typeof(LocalTargetInfo);
                bool isMap = isCall && m != null && m.Name == "get_Map" && m.DeclaringType == typeof(Thing);
                if (isCell || isMap)
                {
                    CodeInstruction load = CodeInstruction.LoadArgument(0);
                    load.labels.AddRange(c.labels); c.labels.Clear();
                    load.blocks.AddRange(c.blocks); c.blocks.Clear();
                    yield return load;
                    yield return new CodeInstruction(System.Reflection.Emit.OpCodes.Call, isCell ? myCell : myMap);
                    aimSwaps++;
                    continue;
                }
                yield return c;
            }
        }

        // -- the flight. SpellProjectile.Tick(map) walks the bolt over the caster's map; spellMap is that map here.
        static readonly List<Map> flightOthers = new List<Map>();
        static Map flightOthersFor;
        static int flightOthersTick = -1;

        // The other maps of the sea a bolt on `map` can meet someone on: the other decks first, the sea itself last.
        static List<Map> FlightOthers(Map map)
        {
            int now = Find.TickManager.TicksGame;
            if (flightOthersFor != map || flightOthersTick != now)
            {
                flightOthers.Clear();
                Map root = RootOf(map);
                if (root != null)
                {
                    List<Map> o = OtherMaps(map, root);
                    for (int i = 0; i < o.Count; i++) if (o[i] != root) flightOthers.Add(o[i]);
                    if (root != map) flightOthers.Add(root);
                }
                flightOthersFor = map;
                flightOthersTick = now;
            }
            return flightOthers;
        }

        public static Map FlightMap(Thing t)
        {
            Map m = t.Map;
            try { if (Vmf.Ready && Sibling(m, spellMap)) return spellMap; } catch { }
            return m;
        }

        public static IntVec3 FlightPos(Thing t)
        {
            try { if (Vmf.Ready && t.Spawned && Sibling(t.Map, spellMap)) return CellOn(t, spellMap); } catch { }
            return t.Position;
        }

        public static bool FlightInBounds(IntVec3 c, Map map)
        {
            if (c.InBounds(map)) return true;
            try
            {
                if (!Vmf.Ready) return false;
                List<Map> o = FlightOthers(map);
                for (int i = 0; i < o.Count; i++) if (CellAcross(c, map, o[i]).InBounds(o[i])) return true;
            }
            catch { }
            return false;
        }

        static readonly List<Thing> noThings = new List<Thing>();

        // Who is at a cell of the bolt's path: those on the bolt's own map and those standing at the same spot on a
        // deck there (or, off every deck, on the sea). A ship's hull is left out where a deck is over the spot: what
        // is there to be struck is what stands on the deck.
        public static List<Thing> FlightThings(IntVec3 c, Map map)
        {
            bool own = c.InBounds(map);
            List<Thing> mine = own ? c.GetThingList(map) : noThings;
            try
            {
                if (!Vmf.Ready) return mine;
                List<Map> o = FlightOthers(map);
                if (o.Count == 0) return mine;
                Map root = RootOf(map);
                List<Thing> all = null;
                bool decked = own && map != root;                  // the bolt's own deck is over this spot
                for (int i = 0; i < o.Count; i++)
                {
                    Map m = o[i];
                    if (m == root && decked) continue;
                    IntVec3 co = CellAcross(c, map, m);
                    if (!co.InBounds(m)) continue;
                    if (m != root) decked = true;
                    List<Thing> l = co.GetThingList(m);
                    for (int k = 0; k < l.Count; k++)
                    {
                        Thing t = l[k];
                        if (t == null || Vmf.VehicleType.IsInstanceOfType(t) || t.def.defName == "OS_AimSpot") continue;
                        if (all == null) all = new List<Thing>();
                        all.Add(t);
                    }
                }
                if (all == null && !(decked && map == root)) return mine;
                if (all == null) all = new List<Thing>();
                for (int k = 0; k < mine.Count; k++)
                {
                    Thing t = mine[k];
                    if (decked && map == root && Vmf.VehicleType.IsInstanceOfType(t)) continue;
                    all.Add(t);
                }
                return all;
            }
            catch { return mine; }
        }

        public static Building FlightEdifice(IntVec3 c, Map map)
        {
            if (c.InBounds(map)) return c.GetEdifice(map);
            try
            {
                if (!Vmf.Ready) return null;
                List<Map> o = FlightOthers(map);
                for (int i = 0; i < o.Count; i++)
                {
                    IntVec3 co = CellAcross(c, map, o[i]);
                    if (!co.InBounds(o[i])) continue;
                    Building b = co.GetEdifice(o[i]);
                    if (b != null && ManaOdyssey.ManaCastUtility.Stops(co, o[i])) return b;
                }
            }
            catch { }
            return null;
        }

        public static bool FlightStops(IntVec3 c, Map map)
        {
            if (c.InBounds(map)) return ManaOdyssey.ManaCastUtility.Stops(c, map);
            try
            {
                if (!Vmf.Ready) return false;
                List<Map> o = FlightOthers(map);
                for (int i = 0; i < o.Count; i++)
                {
                    IntVec3 co = CellAcross(c, map, o[i]);
                    if (co.InBounds(o[i]) && co.GetEdifice(o[i]) != null && ManaOdyssey.ManaCastUtility.Stops(co, o[i])) return true;
                }
            }
            catch { }
            return false;
        }

        // The same method, whichever object the game's reader hands back for it.
        static bool FlightSwap(Dictionary<MethodInfo, MethodInfo> swap, MethodInfo op, out MethodInfo to)
        {
            if (swap.TryGetValue(op, out to) && to != null) return true;
            foreach (KeyValuePair<MethodInfo, MethodInfo> kv in swap)
            {
                if (kv.Value == null || kv.Key.Name != op.Name || kv.Key.DeclaringType != op.DeclaringType) continue;
                if (kv.Key.GetParameters().Length != op.GetParameters().Length) continue;
                to = kv.Value;
                return true;
            }
            to = null;
            return false;
        }

        static IEnumerable<CodeInstruction> Flight_Transpiler(IEnumerable<CodeInstruction> code)
        {
            Type me = typeof(ManaOdysseyFx);
            Type[] cm = new[] { typeof(IntVec3), typeof(Map) };
            var swap = new Dictionary<MethodInfo, MethodInfo>();
            MethodInfo m;
            m = AccessTools.PropertyGetter(typeof(Thing), "Map"); if (m != null) swap[m] = AccessTools.Method(me, "FlightMap");
            m = AccessTools.PropertyGetter(typeof(Thing), "Position"); if (m != null) swap[m] = AccessTools.Method(me, "FlightPos");
            m = AccessTools.Method(typeof(GenGrid), "InBounds", cm); if (m != null) swap[m] = AccessTools.Method(me, "FlightInBounds");
            m = AccessTools.Method(typeof(GridsUtility), "GetThingList", cm); if (m != null) swap[m] = AccessTools.Method(me, "FlightThings");
            m = AccessTools.Method(typeof(GridsUtility), "GetEdifice", cm); if (m != null) swap[m] = AccessTools.Method(me, "FlightEdifice");
            m = AccessTools.Method(typeof(ManaOdyssey.ManaCastUtility), "Stops", cm); if (m != null) swap[m] = AccessTools.Method(me, "FlightStops");
            foreach (CodeInstruction c in code)
            {
                MethodInfo op = c.operand as MethodInfo;
                MethodInfo to;
                if (op != null && (c.opcode == System.Reflection.Emit.OpCodes.Call || c.opcode == System.Reflection.Emit.OpCodes.Callvirt) && FlightSwap(swap, op, out to))
                {
                    c.opcode = System.Reflection.Emit.OpCodes.Call;
                    c.operand = to;
                    flightSwaps++;
                }
                yield return c;
            }
        }

        // -- the landing
        class Rehome
        {
            public ManaOdyssey.SpellRun run;
            public ManaOdyssey.SpellMoment moment;
            public Map home, land;
        }

        [ThreadStatic] static Rehome active;
        static int aimSwaps, flightSwaps, applySwaps;
        static FieldInfo momentPosF, originF, targetPosF, aimPosF, acrossF, aimDirF;
        static bool landingReady;
        static bool landedTold;

        // The map an effect lands on, when it is not the spell's own: the map of the thing struck; or, for a bare
        // spot, the deck over that spot, or the sea when the spot is off the caster's own deck.
        static Rehome Landing(ManaOdyssey.SpellEffect e, ManaOdyssey.SpellRun run, ManaOdyssey.SpellMoment moment)
        {
            if (!Vmf.Ready || !landingReady || run == null || moment == null || run.map == null) return null;
            if (e != null && e.at == ManaOdyssey.SpellAnchor.Caster) return null;       // an effect on the caster stays with the caster
            Map home = run.map;
            Map root = RootOf(home);
            if (root == null) return null;
            Map land = null;
            Thing th = moment.thing;
            if (th != null && th.Spawned)
            {
                if (!Sibling(th.Map, home)) return null;
                land = th.Map;
            }
            else
            {
                bool homeDeck = home != root;
                Vector3 at = (Vector3)momentPosF.GetValue(moment);
                if (homeDeck && DeckCell(home, Floor(at))) return null;
                Vector3 sea = SeaOf(home, at);
                List<Map> near = OtherMaps(home, root);
                for (int i = 0; i < near.Count; i++)
                {
                    Map d = near[i];
                    if (d == root) continue;
                    if (DeckCell(d, Floor(OnMap(sea, d)))) { land = d; break; }
                }
                if (land == null && homeDeck) land = root;
            }
            if (land == null || land == home) return null;
            Rehome r = new Rehome();
            r.run = run; r.moment = moment; r.home = home; r.land = land;
            return r;
        }

        // A cell that is really part of a ship's deck, not merely inside its map: a deck map is often far bigger than its
        // ship (As Above, So Below made a raft's 27 x 27 deck 27 x 128), and every spot of the sea over the empty rest of
        // it was taken for the deck - spells cast near a ship landed in nothing (the user, 12 Dec: gap step "doesnt work at
        // all and not even in normal circumstance", "many AOE spell dont work"). The deck is where something is built or
        // lies, or the ground is not the empty ground the rest of the map is laid with.
        static bool DeckCell(Map d, IntVec3 c)
        {
            if (d == null || !c.InBounds(d)) return false;
            if (!Vmf.IsDeck(d)) return true;
            List<Thing> l = d.thingGrid.ThingsListAtFast(c);
            for (int i = 0; i < l.Count; i++)
            {
                ThingCategory k = l[i].def.category;
                if (k != ThingCategory.Pawn && k != ThingCategory.Mote && k != ThingCategory.Filth && k != ThingCategory.Ethereal && k != ThingCategory.Projectile) return true;
            }
            TerrainDef empty = d.terrainGrid.TerrainAt(new IntVec3(d.Size.x - 1, 0, d.Size.z - 1));
            return d.terrainGrid.TerrainAt(c) != empty;
        }

        // Gap step and the like between a ship and the sea (or another ship): Mana Odyssey's teleport will only move the
        // caster about the map they are on, so when the spot is on another map the move is made here - the caster taken
        // up off their map and put down on the other, at the spot aimed at (or the nearest place to stand by it).
        static bool leapTold;
        static void Leap(ManaOdyssey.SpellEffect_Teleport tp, Rehome r)
        {
            Pawn caster = r.run.caster;
            if (caster == null || !caster.Spawned || caster.Map != r.home) return;
            Map land = r.land;
            Vector3 at = r.moment != null ? (Vector3)momentPosF.GetValue(r.moment) : r.run.target.CenterVector3;
            IntVec3 dest = Floor(To(at, r));
            r.run.Later(Mathf.Max(0, Mathf.RoundToInt(tp.delay * 60f)), delegate
            {
                try
                {
                    if (!caster.Spawned || caster.Dead || caster.Map != r.home || land == null || !Find.Maps.Contains(land)) return;
                    IntVec3 to = dest;
                    if (!to.InBounds(land) || !to.Standable(land) || to.Fogged(land))
                    {
                        IntVec3 near;
                        if (!CellFinder.TryFindRandomCellNear(dest, land, 2, delegate(IntVec3 c) { return c.Standable(land) && !c.Fogged(land) && DeckCell(land, c); }, out near)) return;
                        to = near;
                    }
                    bool drafted = caster.Drafted, selected = Find.Selector.IsSelected(caster);
                    if (caster.pather != null) caster.pather.StopDead();
                    caster.DeSpawn(DestroyMode.Vanish);
                    GenSpawn.Spawn(caster, to, land, caster.Rotation);
                    if (caster.drafter != null && drafted && !caster.Drafted) caster.drafter.Drafted = true;
                    caster.Notify_Teleported(true, true);
                    if (selected && Find.CurrentMap == land) Find.Selector.Select(caster, false, false);
                    if (!leapTold)
                    {
                        leapTold = true;
                        Log.Message("[Seafaring Fix] Mana Odyssey: " + caster.LabelShort + " stepped from " + r.home + " to " + land + " at " + to + " (a teleport between ship and sea).");
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Seafaring Fix] Mana Odyssey teleport between ship and sea: " + e, 0x5EAF6A9); }
            });
        }

        // Stands in for SpellEffect.Apply wherever Mana Odyssey calls it.
        public static void ApplyAt(ManaOdyssey.SpellEffect e, ManaOdyssey.SpellRun run, ManaOdyssey.SpellMoment moment)
        {
            Rehome r = null;
            try { if (active == null || active.run != run) r = Landing(e, run, moment); } catch { r = null; }
            if (r == null) { e.Apply(run, moment); return; }
            ManaOdyssey.SpellEffect_Teleport tp = e as ManaOdyssey.SpellEffect_Teleport;
            if (tp != null && !tp.swap && !tp.toMark && run.caster != null && run.caster.Map == r.home)
            {
                try { Leap(tp, r); } catch (Exception ex) { Log.ErrorOnce("[Seafaring Fix] Mana Odyssey teleport between ship and sea: " + ex, 0x5EAF6AA); }
                return;
            }
            if (!landedTold)
            {
                landedTold = true;
                Log.Message("[Seafaring Fix] Mana Odyssey: a spell cast on " + r.home + " landed on " + r.land + " (" + e.GetType().Name + "); its effects are run there.");
            }
            Under(r, delegate { e.Apply(run, moment); });
        }

        static Vector3 To(Vector3 v, Rehome r) { return OnMap(SeaOf(r.home, v), r.land); }

        // Runs a piece of a spell with the spell moved onto the map it landed on, and puts everything back after.
        static void Under(Rehome r, Action a)
        {
            ManaOdyssey.SpellRun run = r.run;
            ManaOdyssey.SpellMoment mo = r.moment;
            if (run.map != r.home) { a(); return; }
            Vector3 origin0 = (Vector3)originF.GetValue(run), targetPos0 = (Vector3)targetPosF.GetValue(run), aimPos0 = (Vector3)aimPosF.GetValue(run), across0 = (Vector3)acrossF.GetValue(run), aimDir0 = (Vector3)aimDirF.GetValue(run);
            float angle0 = run.aimAngle;
            IntVec3 lineEnd0 = run.lineEnd;
            LocalTargetInfo target0 = run.target;
            Vector3 pos0 = mo != null ? (Vector3)momentPosF.GetValue(mo) : Vector3.zero;

            Vector3 origin1, targetPos1, aimPos1, across1, aimDir1, pos1;
            float angle1;
            IntVec3 lineEnd1;
            LocalTargetInfo target1;
            try
            {
                origin1 = To(origin0, r);
                targetPos1 = To(targetPos0, r);
                aimPos1 = To(aimPos0, r);
                pos1 = To(pos0, r);
                Vector3 d = To(origin0 + aimDir0, r) - origin1;
                d.y = 0f;
                if (d.sqrMagnitude > 0.0001f)
                {
                    aimDir1 = d.normalized;
                    across1 = new Vector3(aimDir1.z, 0f, -aimDir1.x);
                    angle1 = aimDir1.AngleFlat();
                }
                else { aimDir1 = aimDir0; across1 = across0; angle1 = angle0; }
                lineEnd1 = lineEnd0.IsValid ? CellAcross(lineEnd0, r.home, r.land) : lineEnd0;
                target1 = target0;
                if (target0.IsValid)
                {
                    Thing tt = target0.HasThing ? target0.Thing : null;
                    if (tt == null) target1 = new LocalTargetInfo(CellAcross(target0.Cell, r.home, r.land));
                    else if (tt.Spawned && tt.Map != r.land) target1 = new LocalTargetInfo(tt.Map == r.home ? CellAcross(tt.Position, r.home, r.land) : CellOn(tt, r.land));
                }
            }
            catch { a(); return; }

            Rehome was = active;
            try
            {
                run.map = r.land;
                originF.SetValue(run, origin1); targetPosF.SetValue(run, targetPos1); aimPosF.SetValue(run, aimPos1);
                aimDirF.SetValue(run, aimDir1); acrossF.SetValue(run, across1); run.aimAngle = angle1;
                run.lineEnd = lineEnd1; run.target = target1;
                if (mo != null) momentPosF.SetValue(mo, pos1);
                active = r;
                a();
            }
            finally
            {
                active = was;
                run.map = r.home;
                originF.SetValue(run, origin0); targetPosF.SetValue(run, targetPos0); aimPosF.SetValue(run, aimPos0);
                aimDirF.SetValue(run, aimDir0); acrossF.SetValue(run, across0); run.aimAngle = angle0;
                run.lineEnd = lineEnd0; run.target = target0;
                if (mo != null) momentPosF.SetValue(mo, pos0);
            }
        }

        // What an effect puts off for later (repeated hits, a delayed blast) runs later the same way.
        static void After_Pre(ref Action __1)
        {
            Rehome r = active;
            if (r == null || __1 == null) return;
            Action inner = __1;
            __1 = delegate { Under(r, inner); };
        }

        static IEnumerable<CodeInstruction> Apply_Transpiler(IEnumerable<CodeInstruction> code)
        {
            MethodInfo apply = AccessTools.Method(typeof(ManaOdyssey.SpellEffect), "Apply", new[] { typeof(ManaOdyssey.SpellRun), typeof(ManaOdyssey.SpellMoment) });
            MethodInfo mine = AccessTools.Method(typeof(ManaOdysseyFx), "ApplyAt");
            foreach (CodeInstruction c in code)
            {
                MethodInfo op = c.operand as MethodInfo;
                if (mine != null && c.opcode == System.Reflection.Emit.OpCodes.Callvirt && op != null && op.Name == "Apply" && op.DeclaringType == typeof(ManaOdyssey.SpellEffect))
                {
                    c.opcode = System.Reflection.Emit.OpCodes.Call;
                    c.operand = mine;
                    applySwaps++;
                }
                yield return c;
            }
        }

        static readonly List<Map> others = new List<Map>();

        static FieldInfo ctxMapF;
        static MethodInfo ctxSizeM;

        static void Things_Post(object ctx, IntVec3 center, float radius, List<Thing> into)
        {
            try
            {
                if (ctx == null || into == null || !Vmf.Ready) return;
                Map m = ctxMapF.GetValue(ctx) as Map;
                Map root = RootOf(m);
                if (root == null) return;
                others.Clear();
                if (root != m) others.Add(root);
                List<Map> maps = Find.Maps;
                for (int i = 0; i < maps.Count; i++)
                {
                    Map d = maps[i];
                    if (d == m || !Vmf.IsDeck(d)) continue;
                    Pawn s = Vmf.VehicleOf(d);
                    if (s != null && s.Spawned && s.Map == root) others.Add(d);
                }
                if (others.Count == 0) return;
                Vector3 sea = SeaOf(m, center.ToVector3Shifted());
                float r = radius <= 0f ? 0f : Mathf.Min((float)ctxSizeM.Invoke(ctx, new object[] { radius }), GenRadial.MaxRadialPatternRadius - 1f);
                foreach (Map o in others)
                {
                    IntVec3 c = OnMap(sea, o).ToIntVec3();
                    IEnumerable<Thing> found;
                    if (r <= 0f) { if (!c.InBounds(o)) continue; found = c.GetThingList(o); }
                    else found = GenRadial.RadialDistinctThingsAround(c, o, r, true);
                    foreach (Thing t in found)
                    {
                        if (t == null || into.Contains(t) || t.def.defName == "OS_AimSpot") continue;
                        if (o == root && Vmf.VehicleType.IsInstanceOfType(t)) continue;     // a ship's hull under the spot: the deck over it is what is struck
                        into.Add(t);
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Seafaring Fix] Mana Odyssey spell landing across ships: " + e.Message, 0x3E11A7C5); }
        }

        static FieldInfo instF;
        static readonly System.Runtime.CompilerServices.ConditionalWeakTable<object, Pawn> moved = new System.Runtime.CompilerServices.ConditionalWeakTable<object, Pawn>();

        static void Play_Prefix(ref Map map, ref Vector3 pos, out Pawn __state)
        {
            __state = null;
            try
            {
                Pawn ship = DeckFx.HiddenDeckShip(map);
                if (ship == null) return;
                pos = FxSea(pos, ship);
                map = ship.Map;
                __state = ship;
            }
            catch { }
        }

        static void Line_Prefix(ref Map map, ref Vector3 from, ref Vector3 to, out Pawn __state)
        {
            __state = null;
            try
            {
                Pawn ship = DeckFx.HiddenDeckShip(map);
                if (ship == null) return;
                from = FxSea(from, ship);
                to = FxSea(to, ship);
                map = ship.Map;
                __state = ship;
            }
            catch { }
        }

        // Remember which effects came from a deck (and whose).
        static void Remember_Postfix(Pawn __state, VfxHandle __result)
        {
            if (__state == null || instF == null) return;
            try
            {
                object inst = instF.GetValue(__result);
                if (inst == null) return;
                moved.Remove(inst);
                moved.Add(inst, __state);
            }
            catch { }
        }

        static Pawn ShipOf(ref VfxHandle h)
        {
            if (instF == null) return null;
            object inst = instF.GetValue(h);
            if (inst == null) return null;
            Pawn ship;
            return moved.TryGetValue(inst, out ship) && ship != null && ship.Spawned ? ship : null;
        }

        static void SetPosition_Prefix(ref VfxHandle __instance, ref Vector3 pos)
        {
            try { Pawn ship = ShipOf(ref __instance); if (ship != null) pos = FxSea(pos, ship); } catch { }
        }

        static void Retarget_Prefix(ref VfxHandle __instance, ref Vector3 to)
        {
            try { Pawn ship = ShipOf(ref __instance); if (ship != null) to = FxSea(to, ship); } catch { }
        }

        static void Span_Prefix(ref VfxHandle __instance, ref Vector3 from, ref Vector3 to)
        {
            try
            {
                Pawn ship = ShipOf(ref __instance);
                if (ship == null) return;
                from = FxSea(from, ship);
                to = FxSea(to, ship);
            }
            catch { }
        }

        // ---- across ship and sea
        static FieldInfo ctxCasterF;
        [ThreadStatic] static bool across;

        static Map RootOf(Map m)
        {
            if (m == null || !Vmf.IsDeck(m)) return m;
            Pawn ship = Vmf.VehicleOf(m);
            return ship != null && ship.Spawned ? ship.Map : m;
        }

        static void Check_Pre(object[] __args)
        {
            across = false;
            try
            {
                if (__args == null || __args.Length < 2 || !Vmf.Ready) return;
                Pawn caster = ctxCasterF.GetValue(__args[0]) as Pawn;
                if (caster == null || !caster.Spawned) return;
                LocalTargetInfo t = (LocalTargetInfo)__args[1];
                if (!t.HasThing || t.Thing == null || !t.Thing.Spawned || t.Thing.Map == caster.Map) return;
                Map a = RootOf(caster.Map), b = RootOf(t.Thing.Map);
                if (a == null || a != b) return;
                across = true;
            }
            catch { across = false; }
        }

        static Exception Check_Fin(Exception __exception) { across = false; return __exception; }

        public static IntVec3 SeaCell(ref LocalTargetInfo t)
        {
            if (across && t.HasThing && t.Thing != null && t.Thing.Spawned && Vmf.IsDeck(t.Thing.Map))
            {
                try { return Vmf.PosOnBase(t.Thing); } catch { }
            }
            return t.Cell;
        }

        public static IntVec3 SeaPosition(Thing t)
        {
            if (across && t != null && t.Spawned && Vmf.IsDeck(t.Map))
            {
                try { return Vmf.PosOnBase(t); } catch { }
            }
            return t.Position;
        }

        public static Map SeaMap(Thing t)
        {
            Map m = t.Map;
            return across ? RootOf(m) : m;
        }

        static IEnumerable<CodeInstruction> Check_Transpiler(IEnumerable<CodeInstruction> code)
        {
            MethodInfo cell = AccessTools.PropertyGetter(typeof(LocalTargetInfo), "Cell");
            MethodInfo pos = AccessTools.PropertyGetter(typeof(Thing), "Position");
            MethodInfo map = AccessTools.PropertyGetter(typeof(Thing), "Map");
            MethodInfo myCell = AccessTools.Method(typeof(ManaOdysseyFx), "SeaCell");
            MethodInfo myPos = AccessTools.Method(typeof(ManaOdysseyFx), "SeaPosition");
            MethodInfo myMap = AccessTools.Method(typeof(ManaOdysseyFx), "SeaMap");
            foreach (CodeInstruction c in code)
            {
                MethodInfo m = c.operand as MethodInfo;
                if (m != null && (c.opcode == System.Reflection.Emit.OpCodes.Call || c.opcode == System.Reflection.Emit.OpCodes.Callvirt))
                {
                    if (m == cell) { c.opcode = System.Reflection.Emit.OpCodes.Call; c.operand = myCell; }
                    else if (m == pos) { c.opcode = System.Reflection.Emit.OpCodes.Call; c.operand = myPos; }
                    else if (m == map) { c.opcode = System.Reflection.Emit.OpCodes.Call; c.operand = myMap; }
                }
                yield return c;
            }
        }

        static void Sight_Post(ref bool __result)
        {
            if (!__result && across) __result = true;            // the hull between sea and deck does not block
        }

        static void Cursor_Post(Pawn pawn, ref Vector3 __result)
        {
            try
            {
                if (pawn == null || !pawn.Spawned) return;
                Pawn ship = DeckFx.HiddenDeckShip(pawn.Map);
                if (ship == null) return;
                IntVec3 c = UI.UIToMapPosition(UI.MousePositionOnUI).ToIntVec3();
                if (!c.InBounds(ship.Map)) return;
                // on the caster's deck's own grid, like every other position in the spell (the effect drawn there is
                // moved onto the sea with the rest - FxSea)
                Vector3 sea = new Vector3(c.x + 0.5f, __result.y, c.z + 0.5f);
                __result = toDeckVm != null ? OnMap(sea, pawn.Map) : sea;
            }
            catch { }
        }

        // An effect's position on a deck that is not in view, on the sea. Every position Mana Odyssey's spell code works
        // with is on the spell's own map (see SpellPos), so it is always converted - off the deck's edge too.
        static Vector3 FxSea(Vector3 v, Pawn ship)
        {
            if (toBaseVm == null) return DeckFx.ToSea(v, ship);
            Vector3 b = ToBaseV(v, ship);
            return new Vector3(b.x, v.y, b.z);
        }

        static bool Attached_Prefix(VfxDef def, Thing thing, float rotation, float scale, int level, uint seed, ref VfxHandle __result)
        {
            try
            {
                if (thing == null || !thing.Spawned) return true;
                Pawn ship = DeckFx.HiddenDeckShip(thing.Map);
                if (ship == null) return true;
                Map sea = ship.Map;
                Vector3 at = DeckFx.ToSea(thing.Position.ToVector3Shifted(), ship);
                if (playM == null) return true;
                __result = (VfxHandle)playM.Invoke(null, new object[] { def, sea, at, rotation, scale, level, seed });
                MapComponent_Vfx comp = sea.GetComponent<MapComponent_Vfx>();
                if (comp != null && attachM != null) attachM.Invoke(comp, new object[] { __result, thing });
                return false;
            }
            catch { return true; }
        }
    }
}
