// Your ships go where you send them, the way a ship would.
//  - Vehicle Framework plans every vehicle's route around the cells other vehicles stand on, so an order to sail into
//    (or right up against) another ship came out as a curve around it - and a ram ordered while paused bent away from
//    its target as soon as time ran. For the colony's own ships that "keep clear of other vehicles" cost is left out:
//    they sail straight at what you point them at, and whatever they meet on the way is a collision (ShipPhysics.cs).
//  - Route planning charges for every turn (Vehicle Framework's factor 10 per degree); for the colony's ships three
//    times as much, so a route takes the fewest turns it can: one swing onto the heading and long straight runs.
// Ships of other factions plan as before. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PlayerPaths
    {
        const float TurnFactor = 30f;
        const bool TurnPatchOn = false;
        static Type entityConfigT, requestT;
        static FieldInfo turnDataF, factorF;
        static bool patchedEntity, patchedTurns;

        public static void Patch(Harmony h, List<string> notes)
        {
            Type pfm = AccessTools.TypeByName("Vehicles.PathFinderManager");
            entityConfigT = AccessTools.TypeByName("SmashTools.PathFinder.EntityConfig");
            requestT = AccessTools.TypeByName("SmashTools.PathFinder.PathRequest");
            MethodInfo make = pfm == null ? null : AccessTools.Method(pfm, "MakeRequest");
            if (make == null || entityConfigT == null || requestT == null) { notes.Add("player ships sail straight: Vehicle Framework's path requests not found"); return; }
            turnDataF = AccessTools.Field(requestT, "turnData");
            factorF = turnDataF == null ? null : AccessTools.Field(turnDataF.FieldType, "turnFactorPerDegree");
            h.Patch(make, null, null, new HarmonyMethod(typeof(PlayerPaths), "MakeRequest_Transpiler"));
            // and once under way: the framework checks the cells ahead for another vehicle and, finding one, plans
            // again (the same way, through it) or waits - over and over, the hull swinging. Not for the colony's ships.
            Type pf = AccessTools.TypeByName("Vehicles.VehiclePathFollower");
            Type ph = AccessTools.TypeByName("Vehicles.PathingHelper");
            vehT = AccessTools.TypeByName("Vehicles.VehiclePawn");
            blockingM = ph == null ? null : AccessTools.Method(ph, "AnyVehicleBlockingPathAt");
            int sites = 0;
            if (pf != null && blockingM != null && vehT != null)
                foreach (MethodInfo m in pf.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    if (m.Name != "NeedNewPath" && m.Name.IndexOf("TryAdjustDestination", StringComparison.Ordinal) < 0) continue;
                    blockSites = 0;
                    try { h.Patch(m, null, null, new HarmonyMethod(typeof(PlayerPaths), "Blocking_Transpiler")); sites += blockSites; }
                    catch (Exception e) { Log.Warning("[Open Seas] player ship paths (" + m.Name + "): " + e.Message); }
                }
            notes.Add(sites > 0 ? "player ships: not held up by other hulls ahead (" + sites + " places)" : "player ships: still held up by hulls ahead (not patched)");
            notes.Add("player ships: " + (patchedEntity ? "sail through other hulls' space" : "still steer around hulls (not patched)")
                + ", " + (patchedTurns ? "plan the fewest turns" : TurnPatchOn ? "turn as before (not patched)" : "turn as before (turn factor off for testing)"));
        }

        static IEnumerable<CodeInstruction> MakeRequest_Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
        {
            List<CodeInstruction> code = new List<CodeInstruction>(instructions);
            LocalBuilder tmp = il.DeclareLocal(entityConfigT);
            MethodInfo ignore = AccessTools.Method(typeof(PlayerPaths), "IgnoreOthers");
            var outp = new List<CodeInstruction>();
            for (int i = 0; i < code.Count; i++)
            {
                CodeInstruction ci = code[i];
                // the finished request goes back (ldloc.0; ret): first, the turn factor for the colony's ships
                // DEBUG baseline: turn factor change switched off (suspected in the stern-first headings)
                if (TurnPatchOn && !patchedTurns && factorF != null && ci.opcode == OpCodes.Ldloc_0 && i + 1 < code.Count && code[i + 1].opcode == OpCodes.Ret
                    && (factorF.FieldType == typeof(float) || factorF.FieldType == typeof(int)))
                {
                    bool f = factorF.FieldType == typeof(float);
                    CodeInstruction first = new CodeInstruction(OpCodes.Ldloca_S, (byte)0);
                    first.labels.AddRange(ci.labels); ci.labels.Clear();
                    outp.Add(first);
                    outp.Add(new CodeInstruction(OpCodes.Ldflda, turnDataF));
                    outp.Add(new CodeInstruction(OpCodes.Ldflda, factorF));
                    outp.Add(new CodeInstruction(OpCodes.Dup));
                    outp.Add(new CodeInstruction(f ? OpCodes.Ldind_R4 : OpCodes.Ldind_I4));
                    outp.Add(new CodeInstruction(OpCodes.Ldloc_2));              // the vehicle
                    outp.Add(new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(PlayerPaths), f ? "TurnsF" : "TurnsI")));
                    outp.Add(new CodeInstruction(f ? OpCodes.Stind_R4 : OpCodes.Stind_I4));
                    patchedTurns = true;
                }
                outp.Add(ci);
                // the "keep clear of other vehicles" cost: an empty one for the colony's ships
                if (!patchedEntity && ci.opcode == OpCodes.Newobj && ci.operand is ConstructorInfo && ((ConstructorInfo)ci.operand).DeclaringType == entityConfigT)
                {
                    patchedEntity = true;
                    Label keep = il.DefineLabel();
                    outp.Add(new CodeInstruction(OpCodes.Ldloc_2));
                    outp.Add(new CodeInstruction(OpCodes.Call, ignore));
                    outp.Add(new CodeInstruction(OpCodes.Brfalse_S, keep));
                    outp.Add(new CodeInstruction(OpCodes.Pop));
                    outp.Add(new CodeInstruction(OpCodes.Ldloca_S, tmp));
                    outp.Add(new CodeInstruction(OpCodes.Initobj, entityConfigT));
                    outp.Add(new CodeInstruction(OpCodes.Ldloc_S, tmp));
                    CodeInstruction after = new CodeInstruction(OpCodes.Nop);
                    after.labels.Add(keep);
                    outp.Add(after);
                }
            }
            return outp;
        }

        static Type vehT;
        static MethodInfo blockingM;
        static int blockSites;
        // call AnyVehicleBlockingPathAt  ->  call AnyVehicleBlockingPathAt; ldarg.0; call NotForOurs; castclass VehiclePawn
        static IEnumerable<CodeInstruction> Blocking_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo filter = AccessTools.Method(typeof(PlayerPaths), "NotForOurs");
            foreach (CodeInstruction ci in instructions)
            {
                yield return ci;
                if ((ci.opcode == OpCodes.Call || ci.opcode == OpCodes.Callvirt) && ci.operand as MethodInfo == blockingM)
                {
                    yield return new CodeInstruction(OpCodes.Ldarg_0);
                    yield return new CodeInstruction(OpCodes.Call, filter);
                    yield return new CodeInstruction(OpCodes.Castclass, vehT);
                    blockSites++;
                }
            }
        }

        // the vehicle in the way - none, for the colony's ships at sea (they run into it instead: ShipPhysics.cs)
        static FieldInfo patherVehF;
        static object NotForOurs(object blocker, object ctx)
        {
            if (blocker == null) return null;
            try
            {
                Thing v = ctx as Thing;
                if (v == null && ctx != null)
                {
                    if (patherVehF == null) patherVehF = AccessTools.Field(ctx.GetType(), "vehicle");
                    v = patherVehF == null ? null : patherVehF.GetValue(ctx) as Thing;
                }
                return IgnoreOthers(v) ? null : blocker;
            }
            catch { return blocker; }
        }

        static float TurnsF(float cur, Thing vehicle) { return IgnoreOthers(vehicle) ? Math.Max(cur, TurnFactor) : cur; }
        static int TurnsI(int cur, Thing vehicle) { return IgnoreOthers(vehicle) ? Math.Max(cur, (int)TurnFactor) : cur; }

        static bool IgnoreOthers(Thing vehicle)
        {
            try
            {
                Pawn p = vehicle as Pawn;
                return p != null && p.Faction == Faction.OfPlayer && Mover.IsVehicle(p) && p.Spawned && !Decks.IsDeck(p.Map) && Sea.IsSeaWater(p.Position, p.Map);
            }
            catch { return false; }
        }
    }
}
