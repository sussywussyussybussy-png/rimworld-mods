// Seafaring Fix - ability checks across ship and sea, for ability systems that are not the game's own.
// Vanilla Expanded's abilities (every Vanilla Psycasts Expanded psycast) check range, targeting and line of sight with
// the caster's position on its own map and the target's position on the target's own map - a pawn on a deck, seen from
// the sea, is "out of range" two tiles away. When caster and target are on different maps of one sea (deck and sea, or
// two decks), that check is made on the sea: every position and map in it is the sea's, and a hull between them does
// not block sight. (The game's own abilities are handled by Vehicle Map Framework; Mana Odyssey's in ManaOdysseyFx.)
// C# 5; built into SeafaringFix.DeckWeapons.dll (see build.sh).
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SeafaringFix.DeckWeapons
{
    public static class CrossMapChecks
    {
        [ThreadStatic] static int depth;
        static readonly Dictionary<Type, FieldInfo> pawnFields = new Dictionary<Type, FieldInfo>();

        public static void Patch(Harmony h, List<string> notes)
        {
            if (!Vmf.Ready) return;
            int n = 0;
            Type vef = AccessTools.TypeByName("VEF.Abilities.Ability");
            if (vef != null)
            {
                foreach (MethodInfo m in AccessTools.GetDeclaredMethods(vef))
                {
                    if (m.Name != "CanHitTarget" || m.IsAbstract) continue;
                    ParameterInfo[] ps = m.GetParameters();
                    if (ps.Length < 1 || ps[0].ParameterType != typeof(LocalTargetInfo)) continue;
                    try
                    {
                        h.Patch(m, new HarmonyMethod(typeof(CrossMapChecks), "Pre"), null, new HarmonyMethod(typeof(CrossMapChecks), "Transpiler"), new HarmonyMethod(typeof(CrossMapChecks), "Fin"));
                        n++;
                    }
                    catch (Exception e) { Log.Warning("[Seafaring Fix] cross-map checks: " + e.Message); }
                }
            }
            if (n == 0) return;
            foreach (MethodInfo m in typeof(GenSight).GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (m.Name != "LineOfSight" || m.ReturnType != typeof(bool)) continue;
                try { h.Patch(m, null, new HarmonyMethod(typeof(CrossMapChecks), "Sight_Post")); } catch { }
            }
            notes.Add("Vanilla Expanded abilities aimed across ship and sea (" + n + " checks)");
        }

        static Map Root(Map m)
        {
            if (m == null || !Vmf.IsDeck(m)) return m;
            Pawn ship = Vmf.VehicleOf(m);
            return ship != null && ship.Spawned ? ship.Map : m;
        }

        static Pawn CasterOf(object ability)
        {
            if (ability == null) return null;
            Type t = ability.GetType();
            FieldInfo f;
            if (!pawnFields.TryGetValue(t, out f)) { f = AccessTools.Field(t, "pawn"); pawnFields[t] = f; }
            return f == null ? null : f.GetValue(ability) as Pawn;
        }

        static void Pre(object __instance, object[] __args, out bool __state)
        {
            __state = false;
            try
            {
                if (__args == null || __args.Length == 0 || !(__args[0] is LocalTargetInfo)) return;
                Pawn caster = CasterOf(__instance);
                if (caster == null || !caster.Spawned) return;
                LocalTargetInfo t = (LocalTargetInfo)__args[0];
                if (!t.HasThing || t.Thing == null || !t.Thing.Spawned || t.Thing.Map == caster.Map) return;
                Map a = Root(caster.Map), b = Root(t.Thing.Map);
                if (a == null || a != b) return;
                depth++;
                __state = true;
            }
            catch { }
        }

        static Exception Fin(Exception __exception, bool __state)
        {
            if (__state && depth > 0) depth--;
            return __exception;
        }

        public static bool Across { get { return depth > 0; } }

        public static IntVec3 SeaCell(ref LocalTargetInfo t)
        {
            if (depth > 0 && t.HasThing && t.Thing != null && t.Thing.Spawned && Vmf.IsDeck(t.Thing.Map)) { try { return Vmf.PosOnBase(t.Thing); } catch { } }
            return t.Cell;
        }

        public static IntVec3 SeaPosition(Thing t)
        {
            if (depth > 0 && t != null && t.Spawned && Vmf.IsDeck(t.Map)) { try { return Vmf.PosOnBase(t); } catch { } }
            return t.Position;
        }

        public static Map SeaMap(Thing t)
        {
            Map m = t.Map;
            return depth > 0 ? Root(m) : m;
        }

        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code)
        {
            MethodInfo cell = AccessTools.PropertyGetter(typeof(LocalTargetInfo), "Cell");
            MethodInfo pos = AccessTools.PropertyGetter(typeof(Thing), "Position");
            MethodInfo map = AccessTools.PropertyGetter(typeof(Thing), "Map");
            MethodInfo myCell = AccessTools.Method(typeof(CrossMapChecks), "SeaCell");
            MethodInfo myPos = AccessTools.Method(typeof(CrossMapChecks), "SeaPosition");
            MethodInfo myMap = AccessTools.Method(typeof(CrossMapChecks), "SeaMap");
            foreach (CodeInstruction c in code)
            {
                MethodInfo m = c.operand as MethodInfo;
                if (m != null && (c.opcode == OpCodes.Call || c.opcode == OpCodes.Callvirt))
                {
                    if (m == cell) { c.opcode = OpCodes.Call; c.operand = myCell; }
                    else if (m == pos) { c.opcode = OpCodes.Call; c.operand = myPos; }
                    else if (m == map) { c.opcode = OpCodes.Call; c.operand = myMap; }
                }
                yield return c;
            }
        }

        static void Sight_Post(ref bool __result)
        {
            if (!__result && depth > 0) __result = true;
        }
    }
}
