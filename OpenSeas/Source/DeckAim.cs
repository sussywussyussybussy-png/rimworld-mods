// Aiming from the sea at a ship's deck, for every ability, spell, psycast and jump.
// Vehicle Map Framework's cursor gives a spot on a deck as a cell of the deck's own small grid (the deck is its own
// map). Only the few vanilla jumps the framework patched read it that way; every other targeted thing - spells,
// psycasts, modded jumps, ability verbs - read it as a cell of the sea, far from the caster, and refused it. For a
// caster on the sea aiming at a spot (not at a thing), the spot of the sea under the cursor is given instead; the
// deck checks in Decks.cs accept it (standing room, line of sight past the hull), and whatever lands there is moved
// onto the deck at that spot. Things on a deck (pawns, buildings) stay the framework's to target.
// When an aim at a deck is still refused, the log names the check that refused it (at most once a second).
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class DeckAim
    {
        static FieldInfo sourceF, casterF, paramsF;
        static MethodInfo setTargetInfo, underM;

        public static void Patch(Harmony h, List<string> notes)
        {
            if (!Decks.Ready) return;
            underM = AccessTools.Method(typeof(Targeter), "CurrentTargetUnderMouse");
            MethodInfo upd = AccessTools.Method(typeof(Targeter), "TargeterUpdate");
            sourceF = AccessTools.Field(typeof(Targeter), "targetingSource");
            casterF = AccessTools.Field(typeof(Targeter), "caster");
            paramsF = AccessTools.Field(typeof(Targeter), "targetParams");
            Type tmu = AccessTools.TypeByName("VehicleMapFramework.TargetMapUtility");
            setTargetInfo = tmu == null ? null : AccessTools.Method(tmu, "set_TargetInfo", new[] { typeof(Thing), typeof(TargetInfo) });
            if (underM != null)
            {
                h.Patch(underM, null, new HarmonyMethod(typeof(DeckAim), "Under_Post") { priority = Priority.Last });
                notes.Add("a deck under the cursor is the spot of the sea under it, for anything aimed from the sea");
            }
            if (upd != null) h.Patch(upd, null, new HarmonyMethod(typeof(DeckAim), "Probe_Post"));
            // aiming off one's own deck: the aimed-spot stand-in (see AimOff)
            MethodInfo canT = AccessTools.Method(typeof(TargetingParameters), "CanTarget", new[] { typeof(TargetInfo), typeof(ITargetingSource) });
            MethodInfo input = AccessTools.Method(typeof(Targeter), "ProcessInputEvents");
            if (canT != null && input != null)
            {
                h.Patch(canT, null, new HarmonyMethod(typeof(DeckAim), "CanTarget_Post") { priority = Priority.Last });
                h.Patch(input, new HarmonyMethod(typeof(DeckAim), "Click_Pre") { priority = Priority.First }, new HarmonyMethod(typeof(DeckAim), "Click_Post") { priority = Priority.Last });
                notes.Add("from a deck, spots on the sea and on other ships can be aimed at");
            }
            // The last word on "is there a line to it": an ability aimed across the hull line (sea to deck, deck to sea,
            // deck to another deck) within its range has one. As Above So Below's cross-level solver and the game's
            // own line checks both see the hull - a pawn standing in that sea cell - and refused every skip there.
            MethodInfo line = AccessTools.Method(typeof(Verb), "TryFindShootLineFromTo");
            if (line != null) { h.Patch(line, null, new HarmonyMethod(typeof(DeckAim), "Line_Post") { priority = Priority.Last }); notes.Add("abilities have a line across the hull, both ways"); }

            // Every ability system (the game's, Vanilla Expanded's, Mana Odyssey's, any mod's) checks a spot on a deck
            // as the sea cell under the hull: nobody can stand there, nothing can be seen there. For the sea cell aimed
            // at over a deck - for a while after the aim, so the cast's own checks pass too - the sea answers as the
            // deck does; and whoever comes to stand still on it (teleports, skips, landings of any kind) is put on the
            // deck at that spot.
            int n = 0;
            foreach (string name in new[] { "Standable", "Walkable" })
            {
                MethodInfo m = AccessTools.Method(typeof(GenGrid), name, new[] { typeof(IntVec3), typeof(Map) });
                if (m != null) { h.Patch(m, null, new HarmonyMethod(typeof(DeckAim), "Yes_Post")); n++; }
            }
            MethodInfo imp = AccessTools.Method(typeof(GenGrid), "Impassable", new[] { typeof(IntVec3), typeof(Map) });
            if (imp != null) { h.Patch(imp, null, new HarmonyMethod(typeof(DeckAim), "No_Post")); n++; }
            foreach (MethodInfo m in typeof(GenSight).GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (m.Name != "LineOfSight" || m.ReturnType != typeof(bool)) continue;
                ParameterInfo[] ps = m.GetParameters();
                if (ps.Length < 3 || ps[0].ParameterType != typeof(IntVec3) || ps[1].ParameterType != typeof(IntVec3) || ps[2].ParameterType != typeof(Map)) continue;
                try { h.Patch(m, null, new HarmonyMethod(typeof(DeckAim), "Sight_Post")); n++; } catch { }
            }
            MethodInfo tick = AccessTools.Method(typeof(TickManager), "DoSingleTick");
            if (tick != null) h.Patch(tick, null, new HarmonyMethod(typeof(DeckAim), "Land_Tick"));
            notes.Add("a spot aimed at on a deck counts as the deck for every ability's checks (" + n + " checks)");
        }

        class Aimed { public Map map; public IntVec3 cell; public int until; }
        static readonly List<Aimed> aimed = new List<Aimed>();

        static void Remember(Map map, IntVec3 c)
        {
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < aimed.Count; i++)
                if (aimed[i].map == map && aimed[i].cell == c) { aimed[i].until = now + 900; return; }
            aimed.Add(new Aimed { map = map, cell = c, until = now + 900 });
            if (aimed.Count > 24) aimed.RemoveAt(0);
        }

        static bool IsAimed(Map map, IntVec3 c)
        {
            if (aimed.Count == 0 || map == null) return false;
            for (int i = 0; i < aimed.Count; i++)
            {
                Aimed a = aimed[i];
                if (a.cell == c && a.map == map) return Find.TickManager == null || Find.TickManager.TicksGame <= a.until;
            }
            return false;
        }

        static void Yes_Post(IntVec3 c, Map map, ref bool __result)
        {
            if (!__result && aimed.Count > 0 && IsAimed(map, c)) __result = true;
        }

        static void No_Post(IntVec3 c, Map map, ref bool __result)
        {
            if (__result && aimed.Count > 0 && IsAimed(map, c)) __result = false;
        }

        static void Sight_Post(IntVec3 __0, IntVec3 __1, Map __2, ref bool __result)
        {
            if (!__result && aimed.Count > 0 && (IsAimed(__2, __1) || IsAimed(__2, __0))) __result = true;
        }

        // Whoever stands still under a hull near an aimed spot is put on the deck there.
        static void Land_Tick()
        {
            int now = Find.TickManager.TicksGame;
            DeckBands.Tick(now);
            if (spotDef != null && (kept.Count > 0 || cursorSpot != null || now % 600 == 0)) { try { SpotsTick(now); } catch (Exception e) { Log.ErrorOnce("[Open Seas] aimed spots: " + e.Message, 81223128); } }
            if (aimed.Count == 0) return;
            if (now % 5 != 0) return;
            aimed.RemoveAll(a => a.map == null || now > a.until + 60);
            for (int i = 0; i < aimed.Count; i++)
            {
                Aimed a = aimed[i];
                try
                {
                    foreach (IntVec3 c in GenRadial.RadialCellsAround(a.cell, 2.9f, true))
                    {
                        if (!c.InBounds(a.map)) continue;
                        List<Thing> here = a.map.thingGrid.ThingsListAt(c);
                        for (int k = here.Count - 1; k >= 0; k--)
                        {
                            Pawn p = here[k] as Pawn;
                            if (p == null || !p.Spawned || p.Dead || p.GetType().Name.Contains("Vehicle")) continue;
                            if (p.pather != null && p.pather.Moving) continue;
                            if (c != a.cell && !UnderHull(a.map, c)) continue;
                            Map d; IntVec3 dc;
                            if (!Decks.DeckAt(a.map, c, out d, out dc)) continue;
                            Decks.StepOnto(p, d, dc);
                        }
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] putting a pawn on a deck: " + e.Message, 81223127); }
            }
        }

        // ------------------------------------------------------------------ aiming off one's own deck
        // A caster on a deck is on a map the size of its ship. A spot of the open sea or of another ship's deck is not
        // on that map at all, so every ability system (the game's, Vanilla Expanded's, Mana Odyssey's, any mod's) checks
        // it against the caster's deck - out of bounds, nowhere to stand, out of range - and refuses it. A pawn or
        // building over there carries its own map, and Vehicle Map Framework and the cross-map checks handle a target
        // on another map. So a spot over there is handed over as a thing over there: an invisible stand-in
        // (OS_AimSpot) at that spot, on that map. It is accepted wherever a spot may be targeted, is never drawn or
        // selected, and is removed a while after the cast. One stand-in follows the cursor; a click leaves it where it
        // was (the order made with it may still be waiting) and the next aim takes a new one.
        static ThingDef spotDef;
        static Thing cursorSpot;
        class Kept { public Thing spot; public int until; }
        static readonly List<Kept> kept = new List<Kept>();
        const int KeepTicks = 3000;

        public static bool IsSpot(Thing t) { return t != null && spotDef != null && t.def == spotDef; }

        static IntVec3 ToCasterDeck(Map deck, Vector3 seaPos)
        {
            Pawn ship = Decks.ShipOf(deck);
            if (ship == null) return IntVec3.Invalid;
            try { return Decks.ToDeckPos(seaPos, ship).ToIntVec3(); } catch { return IntVec3.Invalid; }
        }

        static void AimOff(Thing caster, ITargetingSource src, Map there, IntVec3 cell, ref LocalTargetInfo result)
        {
            if (result.HasThing && result.Thing != null && result.Thing.Spawned && result.Thing.Map == there) return;   // a thing over there: as it is
            // guns keep their own aiming (a shot at the sea from a deck is the framework's)
            Verb v = null;
            try { v = src == null ? null : src.GetVerb; } catch { }
            if (v != null && v.verbProps != null && v.verbProps.LaunchesProjectile && !IsAbility(v)) return;
            if (!cell.InBounds(there)) return;
            Thing spot = SpotAt(there, cell);
            if (spot == null) return;
            result = new LocalTargetInfo(spot);
            if (setTargetInfo != null) { try { setTargetInfo.Invoke(null, new object[] { caster, new TargetInfo(spot) }); } catch { } }
        }

        static Thing SpotAt(Map map, IntVec3 cell)
        {
            if (spotDef == null) spotDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_AimSpot");
            if (spotDef == null) return null;
            Thing s = cursorSpot;
            if (s != null && !s.Destroyed && s.Spawned && s.Map == map && s.Position == cell) return s;
            // A new stand-in for every new spot, never the old one moved: Vehicle Map Framework remembers where a
            // thing on a deck is on the sea until the next tick, and with the game paused there is no next tick -
            // a moved stand-in stayed, for the framework, at the spot it was first put (ranges and aims went there).
            if (s != null && !s.Destroyed) s.Destroy(DestroyMode.Vanish);
            cursorSpot = GenSpawn.Spawn(spotDef, cell, map);
            return cursorSpot;
        }

        // A click while aiming: the stand-in under the cursor belongs to the order just given. It is handed over
        // after the click has been dealt with - the click itself asks once more what is under the cursor, and that
        // answer is the order's target. (Handed over before, the order got a fresh stand-in, and that one went
        // with the cursor's a tick later: every order at an aimed spot lost its target as soon as it was given.)
        static void Click_Pre(Targeter __instance, out bool __state)
        {
            __state = false;
            try
            {
                if (__instance == null || !__instance.IsTargeting) return;
                Event e = Event.current;
                __state = e != null && e.type == EventType.MouseDown && e.button == 0;
            }
            catch { }
        }

        static void Click_Post(bool __state)
        {
            try
            {
                if (!__state || cursorSpot == null) return;
                if (!cursorSpot.Destroyed) kept.Add(new Kept { spot = cursorSpot, until = Find.TickManager.TicksGame + KeepTicks });
                cursorSpot = null;
            }
            catch { }
        }

        // Accepted wherever a spot may be targeted.
        static void CanTarget_Post(TargetingParameters __instance, TargetInfo targ, ref bool __result)
        {
            if (IsSpot(targ.Thing)) __result = __instance.canTargetLocations;
        }

        // Kept stand-ins go once their time is up; the cursor's goes when nobody is aiming; any left from a saved game go.
        static void SpotsTick(int now)
        {
            for (int i = kept.Count - 1; i >= 0; i--)
                if (kept[i].spot == null || kept[i].spot.Destroyed || now > kept[i].until)
                {
                    if (kept[i].spot != null && !kept[i].spot.Destroyed) kept[i].spot.Destroy(DestroyMode.Vanish);
                    kept.RemoveAt(i);
                }
            if (cursorSpot != null && (cursorSpot.Destroyed || !Find.Targeter.IsTargeting))
            {
                if (!cursorSpot.Destroyed) cursorSpot.Destroy(DestroyMode.Vanish);
                cursorSpot = null;
            }
            if (now % 600 != 0 || spotDef == null) return;
            foreach (Map m in Find.Maps)
            {
                List<Thing> stray = m.listerThings.ThingsOfDef(spotDef);
                for (int i = stray.Count - 1; i >= 0; i--)
                {
                    Thing t = stray[i];
                    if (t == cursorSpot || kept.Exists(k => k.spot == t)) continue;
                    t.Destroy(DestroyMode.Vanish);
                }
            }
        }

        static bool UnderHull(Map map, IntVec3 c)
        {
            List<Thing> here = map.thingGrid.ThingsListAt(c);
            for (int i = 0; i < here.Count; i++) if (here[i] is Pawn && here[i].GetType().Name.Contains("Vehicle")) return true;
            return false;
        }

        static Thing Caster(Targeter t, out ITargetingSource src)
        {
            src = null;
            Thing c = null;
            try { src = sourceF == null ? null : sourceF.GetValue(t) as ITargetingSource; } catch { }
            try { c = casterF == null ? null : casterF.GetValue(t) as Thing; } catch { }
            if (c == null && src != null) { try { c = src.Caster; } catch { } }
            return c;
        }

        static void Under_Post(Targeter __instance, ref LocalTargetInfo __result)
        {
            if (__instance == null || !__instance.IsTargeting) return;
            try
            {
                if (__result.HasThing) return;
                ITargetingSource src;
                Thing caster = Caster(__instance, out src);
                if (caster == null || !caster.Spawned) return;
                TargetingParameters tp = paramsF == null ? null : paramsF.GetValue(__instance) as TargetingParameters;
                if (tp == null && src != null) tp = src.targetParams;
                if (AimAtShip(src, caster, tp, ref __result)) return;
                if (tp != null && !tp.canTargetLocations) return;
                Map map = caster.Map;
                bool onDeck = Decks.IsDeck(map);
                Map root = onDeck ? Decks.Root(map) : map;
                if (root == null) return;
                Vector3 mouse = UI.UIToMapPosition(UI.MousePositionOnUI);
                IntVec3 sea = mouse.ToIntVec3();
                if (!sea.InBounds(root)) return;
                Map d; IntVec3 dc;
                if (!Decks.DeckAt(root, mouse, out d, out dc))
                {
                    // from a deck at the open sea: the aimed-spot stand-in on the sea. (Tested against the hull, not
                    // the deck map's whole rectangle: a deck that is no longer stacked into levels has its whole map
                    // as its area, and every sea spot over that rectangle - most of the water round a raft - was
                    // taken for the raft's own deck, so no stand-in was made and every ability aimed there was
                    // checked against the raft's small map and refused; the user, 11 Dec.)
                    if (onDeck && !Decks.OnHull(map, ToCasterDeck(map, mouse))) AimOff(caster, src, root, sea, ref __result);
                    return;
                }
                if (onDeck)
                {
                    // A caster on a deck aiming at its own deck: that deck's own cell under the cursor, on that deck
                    // (the framework then draws the aim on the deck, and the cast happens on the caster's own map).
                    // At another ship's deck: the aimed-spot stand-in there (see AimOff).
                    // A jump at another ship's deck aims at the sea under it, like a jump from the sea, and lands on the
                    // deck (Decks.Respawn_Post): the deck's own cell, read by the jump as a cell of the sea, sent the
                    // jumper to the sea's far corner and off the map (the user, 13 Dec).
                    if (d != map && IsLeap(VerbOf(src))) { Remember(root, sea); AimOff(caster, src, root, sea, ref __result); return; }
                    if (d != map) { AimOff(caster, src, d, dc, ref __result); return; }
                    if (__result.IsValid && __result.Cell == dc) return;
                    __result = new LocalTargetInfo(dc);
                    if (setTargetInfo != null) { try { setTargetInfo.Invoke(null, new object[] { caster, new TargetInfo(dc, d) }); } catch { } }
                    return;
                }
                Remember(map, sea);
                if (__result.IsValid && __result.Cell == sea) return;
                __result = new LocalTargetInfo(sea);
                if (setTargetInfo != null) { try { setTargetInfo.Invoke(null, new object[] { caster, new TargetInfo(sea, map) }); } catch { } }
            }
            catch { }
        }

        // A gun (anything that fires projectiles: a pawn's weapon, a turret, a mortar) aimed at another ship, with no
        // pawn or building of that deck under the cursor, aims at the ship itself: the hull is the target, from the
        // sea or from another deck. Abilities keep aiming at spots on the deck.
        static bool AimAtShip(ITargetingSource src, Thing caster, TargetingParameters tp, ref LocalTargetInfo result)
        {
            if (src == null || (tp != null && !tp.canTargetPawns)) return false;
            Verb v = null;
            try { v = src.GetVerb; } catch { }
            if (v == null || v.verbProps == null || !v.verbProps.LaunchesProjectile) return false;
            if (v.GetType().Name.IndexOf("Ability", StringComparison.OrdinalIgnoreCase) >= 0) return false;
            Map map = caster.Map;
            Map root = Decks.IsDeck(map) ? Decks.Root(map) : map;
            if (root == null) return false;
            Vector3 mouse = UI.UIToMapPosition(UI.MousePositionOnUI);
            if (!mouse.ToIntVec3().InBounds(root)) return false;
            Map d; IntVec3 dc;
            if (!Decks.DeckAt(root, mouse, out d, out dc) || d == map) return false;
            Pawn ship = Decks.ShipOf(d);
            if (ship == null || !ship.Spawned || ship.Map != root || ship == caster) return false;
            if (!(result.HasThing && result.Thing == ship)) result = new LocalTargetInfo(ship);
            if (setTargetInfo != null) { try { setTargetInfo.Invoke(null, new object[] { caster, new TargetInfo(ship) }); } catch { } }
            return true;
        }

        static bool IsAbility(Verb v)
        {
            if (v == null) return false;
            if (v is Verb_CastAbility) return true;
            string n = v.GetType().Name;
            return n.IndexOf("Ability", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Psycast", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Spell", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // Jumps (jump packs, jump abilities) are aimed like abilities: at a spot, within range, whatever the hull hides.
        static bool IsJump(Verb v) { return v is Verb_Jump || v is Verb_CastAbilityJump; }
        static Verb VerbOf(ITargetingSource src) { try { return src == null ? null : src.GetVerb; } catch { return null; } }

        // A jump of any kind: the game's own, or any mod's ability that leaps or jumps (Vanilla Psycasts Expanded's
        // Power Leap is a Vanilla Expanded ability, not a jump verb): by the verb's, the ability's or its def's name.
        static bool IsLeap(Verb v)
        {
            if (v == null) return false;
            if (IsJump(v)) return true;
            try
            {
                if (Leapy(v.GetType().Name)) return true;
                FieldInfo af = AccessTools.Field(v.GetType(), "ability");
                object ab = af == null ? null : af.GetValue(v);
                if (ab == null) return false;
                if (Leapy(ab.GetType().Name)) return true;
                FieldInfo df = AccessTools.Field(ab.GetType(), "def");
                Def def = df == null ? null : df.GetValue(ab) as Def;
                return def != null && Leapy(def.defName);
            }
            catch { return false; }
        }
        static bool Leapy(string n)
        {
            return n != null && (n.IndexOf("Leap", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Jump", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        static int lineLogged = -9999;
        static void Line_Post(Verb __instance, IntVec3 root, LocalTargetInfo targ, ref ShootLine resultingLine, ref bool __result, bool ignoreRange)
        {
            if (__result || __instance == null || !targ.IsValid) return;
            try
            {
                if (!IsAbility(__instance) && !IsJump(__instance)) return;
                // a spot only: a cell, or the aimed-spot stand-in (things proper keep the framework's own answer)
                bool spot = targ.HasThing && IsSpot(targ.Thing) && targ.Thing.Spawned;
                if (targ.HasThing && !spot) return;
                Thing caster = __instance.caster;
                if (caster == null || !caster.Spawned) return;
                Map cm = caster.Map;
                bool casterOnDeck = Decks.IsDeck(cm);
                Map root0 = Decks.Root(cm);
                if (root0 == null) return;
                // the root may already be a spot of the sea (see Decks.RootOnSea)
                Vector3 from = Decks.RootOnSea(caster, root);
                IntVec3 tc = spot ? targ.Thing.Position : targ.Cell;
                Vector3 to;
                string how;
                if (!casterOnDeck)
                {
                    // from the sea at a spot over a deck
                    if (spot) return;
                    Map d; IntVec3 dc;
                    if (!tc.InBounds(cm) || !(IsAimed(cm, tc) || Decks.DeckAt(cm, tc, out d, out dc))) return;
                    to = tc.ToVector3Shifted();
                    how = "sea to deck";
                }
                else
                {
                    // from a deck: at the sea, or at another deck. The map is the aim's - or, when the cast starts
                    // and this is asked again, the job's (the aim is gone from the caster by then).
                    Map tm = spot ? targ.Thing.Map : Decks.AimMapOf(caster);
                    if (tm == null || tm == cm || Decks.Root(tm) != root0 || !tc.InBounds(tm)) return;
                    to = Decks.ToSea(tm, tc.ToVector3Shifted());
                    how = Decks.IsDeck(tm) ? "deck to another deck" : "deck to sea";
                }
                float dist = new Vector2(to.x - from.x, to.z - from.z).magnitude;
                float range = __instance.EffectiveRange, minR = __instance.verbProps == null ? 0f : __instance.verbProps.minRange;
                if (!ignoreRange && (dist > range + 0.5f || dist < minR)) return;
                resultingLine = new ShootLine(root, targ.Cell);
                __result = true;
                if (Time.frameCount - lineLogged > 120)
                {
                    lineLogged = Time.frameCount;
                    Log.Message("[Open Seas] line across the hull given (" + how + "): " + caster.LabelShort + " with " + __instance.GetType().Name + " at " + targ.Cell + ", distance " + dist.ToString("0.0") + " of " + range.ToString("0.0"));
                }
            }
            catch { }
        }

        static int lastFrame = -9999;
        static IntVec3 lastCell = IntVec3.Invalid;

        static void Probe_Post(Targeter __instance)
        {
            if (__instance == null || !__instance.IsTargeting || underM == null) return;
            try
            {
                int now = Time.frameCount;
                if (now - lastFrame < 60) return;
                ITargetingSource src;
                Thing caster = Caster(__instance, out src);
                if (caster == null || src == null || !caster.Spawned) return;
                Map map = caster.Map;
                Map root = Decks.Root(map);
                if (root == null) return;
                Vector3 mouse = UI.UIToMapPosition(UI.MousePositionOnUI);
                IntVec3 sea = mouse.ToIntVec3();
                Map d; IntVec3 dc;
                if (!sea.InBounds(root)) return;
                if (!Decks.DeckAt(root, mouse, out d, out dc))
                {
                    if (!Decks.IsDeck(map)) return;
                    d = root; dc = sea;                                                   // from a deck at the open sea
                }
                if (sea == lastCell && now - lastFrame < 300) return;
                LocalTargetInfo t = (LocalTargetInfo)underM.Invoke(__instance, new object[] { false });
                bool ok = false;
                try { ok = src.ValidateTarget(t, false); } catch { }
                if (ok) return;
                lastFrame = now; lastCell = sea;
                Verb v = src as Verb;
                if (v == null) { try { v = src.GetVerb; } catch { } }
                string s = "[Open Seas] aim at a deck refused: " + caster.LabelShort + (Decks.IsDeck(map) ? " (on a deck)" : " (on the sea)")
                    + " with " + src.GetType().FullName + (v != null && (object)v != (object)src ? " / " + v.GetType().FullName : "")
                    + "; mouse on the sea " + sea + " = deck cell " + dc
                    + "; target " + (t.HasThing ? t.Thing.LabelShort + (t.Thing.Map == root ? " on the sea" : " on a deck") : t.IsValid ? t.Cell.ToString() : "none");
                try { if (v != null) s += "; can hit " + v.CanHitTarget(t) + " (range " + v.EffectiveRange.ToString("0.#") + ", distance " + (sea - Decks.SeaPos(caster).ToIntVec3()).LengthHorizontal.ToString("0.#") + ")"; }
                catch (Exception e) { s += "; can hit: error " + e.Message; }
                try { if (caster is Pawn) s += "; jump spot ok " + JumpUtility.ValidJumpTarget((Pawn)caster, map, t.Cell); } catch { }
                try { s += "; deck cell standable " + dc.Standable(d) + ", walkable " + dc.Walkable(d) + ", fogged " + dc.Fogged(d); } catch { }
                try
                {
                    Verb_CastAbility va = v as Verb_CastAbility;
                    if (va != null && va.ability != null)
                    {
                        s += "; ability " + va.ability.def.defName + " can apply " + va.ability.CanApplyOn(t);
                        foreach (CompAbilityEffect ce in va.ability.EffectComps) s += ", " + ce.GetType().Name + " valid " + ce.Valid(t, false);
                    }
                }
                catch { }
                Log.Message(s);
            }
            catch { }
        }
    }
}
