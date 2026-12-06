// Guards for RimWorld: Waves.
//
// 1. Its "send swimmers ashore" step reads pawn.pather for every pawn in deep water; a spawned pawn without one (e.g.
//    half-made by a failed pawn generation) crashes it - and since it runs inside the map tick, every crash cut the
//    whole game tick short (things after it simply didn't happen). The crash is caught here and the offending pawns
//    are named once in the log so they can be found and removed.
//
// 2. Pawns on a ship's deck are not in the sea. Vehicle Map Framework adds the pawns of every deck on a map to that
//    map's list of spawned pawns, and Waves goes through that list reading each pawn's position on the sea's own
//    grid. A pawn standing on a deck has its position on the deck's small grid, so Waves looked at that same number
//    on the sea - open deep water, out in the ocean - and treated everyone aboard as a swimmer: their rest drained
//    away, cold water chilled them, they were "exhausted" over and over (the message that came and went on a ship in
//    mid-ocean), a downed one was drifted about and, after a while, drowned. Wherever Waves asks a map for its
//    spawned pawns it now gets only the pawns that are on that map itself.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Verse;

namespace OpenSeas
{
    public static class WavesGuard
    {
        static bool told;
        static FieldInfo pawnsMapF;

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo m = AccessTools.Method(AccessTools.TypeByName("RimWorldWaves.Swimming"), "SendAshore");
                if (m == null) return;
                h.Patch(m, null, null, null, new HarmonyMethod(typeof(WavesGuard), "Finalizer"));
                notes.Add("Waves guard: on");
            }
            catch (Exception e) { Log.Warning("[Open Seas] could not guard Waves: " + e.Message); }
            try
            {
                pawnsMapF = AccessTools.Field(typeof(MapPawns), "map");
                MethodInfo getter = AccessTools.PropertyGetter(typeof(MapPawns), "AllPawnsSpawned");
                Type swimming = AccessTools.TypeByName("RimWorldWaves.Swimming");
                if (pawnsMapF == null || getter == null || swimming == null) { notes.Add("Waves: pawns on decks NOT kept out of the sea (game changed)"); return; }
                int n = 0;
                foreach (Type t in swimming.Assembly.GetTypes())
                {
                    string name = t.FullName ?? "";
                    if (name.Contains("WavesDev")) continue;                    // its own test tools
                    foreach (MethodInfo m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
                    {
                        if (m.IsAbstract || m.ContainsGenericParameters) continue;
                        bool uses = false;
                        try
                        {
                            if (m.GetMethodBody() == null) continue;
                            foreach (KeyValuePair<OpCode, object> ins in PatchProcessor.ReadMethodBody(m))
                                if (ins.Value as MethodInfo == getter) { uses = true; break; }
                        }
                        catch { continue; }
                        if (!uses) continue;
                        try { h.Patch(m, null, null, new HarmonyMethod(typeof(WavesGuard), "OwnPawns_Transpiler")); n++; }
                        catch (Exception e) { Log.Warning("[Open Seas] Waves: " + name + "." + m.Name + " still counts pawns on decks as swimmers: " + e.Message); }
                    }
                }
                notes.Add("Waves: pawns on decks are not swimmers (" + n + " places)");
            }
            catch (Exception e) { Log.Warning("[Open Seas] could not keep pawns on decks out of Waves' sea: " + e.Message); }
        }

        static IEnumerable<CodeInstruction> OwnPawns_Transpiler(IEnumerable<CodeInstruction> code)
        {
            MethodInfo getter = AccessTools.PropertyGetter(typeof(MapPawns), "AllPawnsSpawned");
            MethodInfo own = AccessTools.Method(typeof(WavesGuard), "OwnPawns");
            foreach (CodeInstruction c in code)
            {
                if ((c.opcode == OpCodes.Callvirt || c.opcode == OpCodes.Call) && c.operand as MethodInfo == getter)
                {
                    c.opcode = OpCodes.Call;
                    c.operand = own;
                }
                yield return c;
            }
        }

        // A map's spawned pawns that are on that map itself: without those on the decks of the ships sailing on it.
        public static IReadOnlyList<Pawn> OwnPawns(MapPawns pawns)
        {
            IReadOnlyList<Pawn> all = pawns.AllPawnsSpawned;
            try
            {
                Map map = pawnsMapF.GetValue(pawns) as Map;
                if (map == null) return all;
                int n = all.Count, first = -1;
                for (int i = 0; i < n; i++)
                {
                    Pawn p = all[i];
                    if (p == null || p.Map != map) { first = i; break; }
                }
                if (first < 0) return all;                                       // nobody aboard anything: the list as it is
                List<Pawn> list = new List<Pawn>(n);
                for (int i = 0; i < n; i++)
                {
                    Pawn p = all[i];
                    if (p != null && p.Map == map) list.Add(p);
                }
                return list;
            }
            catch { return all; }
        }

        static Exception Finalizer(Exception __exception, Map map)
        {
            if (__exception == null) return null;
            if (!told)
            {
                told = true;
                var bad = new List<string>();
                try
                {
                    foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                        if (p.pather == null || p.jobs == null) bad.Add(p.LabelShort + " (" + p.def.defName + ", at " + p.Position + (p.Dead ? ", dead" : "") + ")");
                }
                catch { }
                Log.Warning("[Open Seas] Waves crashed sending swimmers ashore (" + __exception.GetType().Name + ") and was stopped from breaking the game tick. "
                    + (bad.Count > 0 ? "Broken pawns on the map (no pathing): " + string.Join(", ", bad.ToArray()) + ". Remove them (dev mode: destroy) to fix it for good." : "No broken pawn found."));
            }
            return null;
        }
    }
}
