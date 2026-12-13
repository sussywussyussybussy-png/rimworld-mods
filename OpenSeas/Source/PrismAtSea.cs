// Rim All-Stars' Last Prism fired from a ship's deck.
// The prism's beam lives on one map: the caster's. A pawn on a deck is on the deck's own small map, so a target in
// the sea counted as gone the moment the beam began (it stopped at once, burning nothing), and the beam and the
// held prism were only drawn while that deck map was the one on screen - which it never is, the sea is. Here the
// prism takes a deck pawn's map as the sea under the ship: the beam runs, burns and is drawn on the sea. Positions
// already agree (a deck pawn's DrawPos is on the sea). The wielder's own ship is never burned by its beam.
// The other way round too: from the sea (or another ship) the beam burns and turns after pawns on decks. Retarget
// measures its range on the sea, and a prism held on an open deck charges in the sun (a deck is a pocket map, which
// the prism took for somewhere the sun never reaches).
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PrismAtSea
    {
        static FieldInfo casterF, mapPawnsMapF, cmdCastF, cmdRangeF;
        static MethodInfo firingM;
        static readonly List<Pawn> withDecks = new List<Pawn>();

        public static void Patch(Harmony h, List<string> notes)
        {
            Type cast = AccessTools.TypeByName("RimArt.LastPrismCast");
            Type comp = AccessTools.TypeByName("RimArt.GameComponent_LastPrism");
            if (cast == null || comp == null) return;
            casterF = AccessTools.Field(cast, "caster");
            HarmonyMethod tr = new HarmonyMethod(typeof(PrismAtSea), "Map_Transpiler");
            int n = 0;
            foreach (MethodInfo m in new[] {
                AccessTools.Method(comp, "GameComponentUpdate"),
                AccessTools.Method(cast, "MarkFired"),
                AccessTools.Method(cast, "Tick"),
                AccessTools.Method(cast, "Gone"),
                AccessTools.Method(cast, "Draw"),
                AccessTools.Method(cast, "<Draw>b__41_0") })
            {
                if (m == null) continue;
                try { h.Patch(m, null, null, tr); n++; } catch (Exception e) { Log.Warning("[Open Seas] last prism at sea: " + m.Name + ": " + e.Message); }
            }
            MethodInfo hurt = AccessTools.Method(cast, "Hurt");
            if (hurt != null && casterF != null)
            {
                try { h.Patch(hurt, new HarmonyMethod(typeof(PrismAtSea), "Hurt_Prefix")); } catch (Exception e) { Log.Warning("[Open Seas] last prism at sea: Hurt: " + e.Message); }
            }
            // Pawns on decks are in reach of the beam (who it burns, who it turns to).
            mapPawnsMapF = AccessTools.Field(typeof(MapPawns), "map");
            HarmonyMethod pt = new HarmonyMethod(typeof(PrismAtSea), "Pawns_Transpiler");
            foreach (string mn in new[] { "Hits", "Pick" })
            {
                MethodInfo m = AccessTools.Method(cast, mn);
                if (m == null || mapPawnsMapF == null) continue;
                try { h.Patch(m, null, null, pt); n++; } catch (Exception e) { Log.Warning("[Open Seas] last prism at sea: " + mn + ": " + e.Message); }
            }
            // Retarget's range, measured on the sea.
            Type cmd = AccessTools.TypeByName("RimArt.LastPrismCommands+<>c__DisplayClass3_0");
            MethodInfo ok = cmd == null ? null : AccessTools.Method(cmd, "<Retarget>b__1");
            cmdCastF = cmd == null ? null : AccessTools.Field(cmd, "cast");
            cmdRangeF = cmd == null ? null : AccessTools.Field(cmd, "range");
            firingM = AccessTools.PropertyGetter(cast, "Firing");
            if (ok != null && cmdCastF != null && cmdRangeF != null && firingM != null)
            {
                try { h.Patch(ok, new HarmonyMethod(typeof(PrismAtSea), "RetargetOk_Prefix")); n++; } catch (Exception e) { Log.Warning("[Open Seas] last prism at sea: Retarget: " + e.Message); }
            }
            // Sun on an open deck.
            Type held = AccessTools.TypeByName("RimArt.CompLastPrism");
            MethodInfo sun = held == null ? null : AccessTools.Method(held, "SunOn");
            if (sun != null)
            {
                try { h.Patch(sun, new HarmonyMethod(typeof(PrismAtSea), "SunOn_Prefix")); n++; } catch (Exception e) { Log.Warning("[Open Seas] last prism at sea: SunOn: " + e.Message); }
            }
            notes.Add("Last Prism between decks and the sea (" + n + " of 11 parts)");
        }

        // Every Thing.Map in those parts reads the sea under a deck instead.
        static IEnumerable<CodeInstruction> Map_Transpiler(IEnumerable<CodeInstruction> code)
        {
            MethodInfo getMap = AccessTools.PropertyGetter(typeof(Thing), "Map");
            MethodInfo mine = AccessTools.Method(typeof(PrismAtSea), "MapOf");
            foreach (CodeInstruction ci in code)
            {
                if ((ci.opcode == OpCodes.Call || ci.opcode == OpCodes.Callvirt) && (ci.operand as MethodInfo) == getMap)
                {
                    ci.opcode = OpCodes.Call;
                    ci.operand = mine;
                }
                yield return ci;
            }
        }

        static IEnumerable<CodeInstruction> Pawns_Transpiler(IEnumerable<CodeInstruction> code)
        {
            MethodInfo all = AccessTools.PropertyGetter(typeof(MapPawns), "AllPawnsSpawned");
            MethodInfo mine = AccessTools.Method(typeof(PrismAtSea), "AllWithDecks");
            foreach (CodeInstruction ci in code)
            {
                if ((ci.opcode == OpCodes.Call || ci.opcode == OpCodes.Callvirt) && (ci.operand as MethodInfo) == all)
                {
                    ci.opcode = OpCodes.Call;
                    ci.operand = mine;
                }
                yield return ci;
            }
        }

        // The sea's pawns and those on the decks of ships on it.
        public static IReadOnlyList<Pawn> AllWithDecks(MapPawns mp)
        {
            IReadOnlyList<Pawn> own = mp.AllPawnsSpawned;
            Map sea = mapPawnsMapF.GetValue(mp) as Map;
            if (sea == null || Decks.IsDeck(sea)) return own;
            List<Map> maps = Find.Maps;
            bool any = false;
            for (int i = 0; i < maps.Count && !any; i++) any = maps[i] != sea && Decks.IsDeck(maps[i]) && Decks.Root(maps[i]) == sea;
            if (!any) return own;
            withDecks.Clear();
            for (int i = 0; i < own.Count; i++) withDecks.Add(own[i]);
            for (int i = 0; i < maps.Count; i++)
            {
                if (maps[i] == sea || !Decks.IsDeck(maps[i]) || Decks.Root(maps[i]) != sea) continue;
                IReadOnlyList<Pawn> deck = maps[i].mapPawns.AllPawnsSpawned;
                for (int j = 0; j < deck.Count; j++) withDecks.Add(deck[j]);
            }
            return withDecks;
        }

        static bool RetargetOk_Prefix(object __instance, TargetInfo __0, ref bool __result)
        {
            object cast = cmdCastF.GetValue(__instance);
            Pawn caster = cast == null ? null : casterF.GetValue(cast) as Pawn;
            if (caster == null || !caster.Spawned || !__0.IsValid) return true;
            Map tm = __0.HasThing ? (__0.Thing.Spawned ? __0.Thing.Map : null) : __0.Map;
            if (!Decks.IsDeck(caster.Map) && !(tm != null && tm != caster.Map && Decks.IsDeck(tm))) return true;
            __result = false;
            if (!(bool)firingM.Invoke(cast, null)) return false;
            Vector3 from = Decks.SeaPos(caster);
            Vector3 to = __0.HasThing ? Decks.SeaPos(__0.Thing) : (tm != null ? Decks.ToSea(tm, __0.Cell.ToVector3Shifted()) : __0.Cell.ToVector3Shifted());
            to.y = 0f; from.y = 0f;
            if ((to - from).magnitude > Convert.ToSingle(cmdRangeF.GetValue(__instance))) return false;
            if (__0.Thing == caster) return false;
            Pawn p = __0.Thing as Pawn;
            __result = p == null || (!p.Dead && !p.Downed);
            return false;
        }

        // An open spot on a deck is in the sun of the sea under it; a roofed one stays dark.
        static void SunOn_Prefix(ref Map __0, ref IntVec3 __1)
        {
            if (__0 == null || !Decks.IsDeck(__0)) return;
            if (__1.InBounds(__0) && __1.Roofed(__0)) return;
            Map sea = Decks.Root(__0);
            if (sea == null || sea == __0) return;
            __1 = Decks.ToSea(__0, __1.ToVector3Shifted()).ToIntVec3();
            __0 = sea;
        }

        public static Map MapOf(Thing t)
        {
            if (t == null) return null;
            Map m = t.Map;
            return Decks.IsDeck(m) ? Decks.Root(m) : m;
        }

        // The beam starts on the ship, so it would cross the ship's own hull: leave the wielder's ship alone.
        static bool Hurt_Prefix(object __instance, Pawn __0)
        {
            if (__0 == null || !Mover.IsVehicle(__0)) return true;
            Pawn caster = casterF.GetValue(__instance) as Pawn;
            if (caster == null || !caster.Spawned || !Decks.IsDeck(caster.Map)) return true;
            return Decks.ShipOf(caster.Map) != __0;
        }
    }
}
