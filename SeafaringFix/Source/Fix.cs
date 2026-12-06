// Seafaring Fix: a pawn on a boat is on the ocean. Rafts and ships from Vehicle Map Framework have their own deck map,
// and every "is there water here?" thought looked at that little deck map and found none. Now, aboard a sea vehicle
// (on its deck or in its seats), each of these counts as being on the open ocean, always:
//  - Fishing: sacred (Odyssey) - no "not enough fish";
//  - the raft mod's seafarer thoughts - "pleasant sea breeze" / "at home on the ocean";
//  - Alpha Memes "water: desired" - in a watery biome;
//  - Vanilla Vehicles Expanded "sailing: required" - counts as sailing.
// Also: swimmers keep their gear, boat orders no longer crash, and everyone can swim between boats and the sea.
// Every mod is found by name, so any of them can be missing. C# 5; see build.sh.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace SeafaringFix
{
    public class SeafaringFixMod : Mod
    {
        public SeafaringFixMod(ModContentPack content) : base(content)
        {
            var h = new Harmony("local.seafaringfix");
            var notes = new List<string>();
            Fix(h, notes, "RimWorld.ThoughtWorker_Precept_NoFish", "NoFish_Post", "fishing");
            Fix(h, notes, "MapVehiclesOcean.ThoughtWorker_Ocean", "AtSea_Post", "seafarer");
            Fix(h, notes, "AlphaMemes.ThoughtWorker_Precept_Water", "AtSea_Post", "water");
            Fix(h, notes, "VanillaVehiclesExpanded.ThoughtWorker_Sailing_Required", "Sailing_Post", "sailing");
            Swimming.Patch(h, notes);
            BoardingOrders.Patch(h, notes);
            DeckOrders.Patch(h, notes);
            BoardingSpots.Patch(h, notes);
            BoardingSpots.PatchExits(h, notes);
            OpenSea.Patch(h, notes);
            PirateShip.Patch(h, notes);
            DeckCombat.Patch(h, notes);
            NormalSea.Patch(h, notes);
            InhabitAtSea.Patch(h, notes);
            SeaDepths.Patch(h, notes);
            HullReach.Patch(h, notes);
            HullBlocks.Patch(h, notes);
            InstantBoarding.Patch(h, notes);
            Log.Message("[Seafaring Fix] " + string.Join("; ", notes.ToArray()) + ".");
        }

        static void Fix(Harmony h, List<string> notes, string type, string post, string what)
        {
            Type t = AccessTools.TypeByName(type);
            MethodInfo m = t == null ? null : AccessTools.Method(t, "ShouldHaveThought");
            if (m == null) { notes.Add(what + ": not loaded"); return; }
            try { h.Patch(m, null, new HarmonyMethod(typeof(SeafaringFixMod), post)); notes.Add(what + ": fixed"); }
            catch (Exception e) { Log.Error("[Seafaring Fix] could not patch " + type + ": " + e); notes.Add(what + ": FAILED"); }
        }

        // Fishing: sacred - "I wish we were somewhere we could fish": aboard, they are.
        static void NoFish_Post(Pawn p, ref ThoughtState __result)
        {
            if (Boats.OnBoat(p)) __result = ThoughtState.Inactive;
        }

        // Thoughts whose first stage is "at sea" / "near water".
        static void AtSea_Post(Pawn p, ref ThoughtState __result)
        {
            if (Boats.OnBoat(p)) __result = ThoughtState.ActiveAtStage(0);
        }

        // Sailing: required - aboard is sailing, so its clock starts over and the sirens' call is quiet.
        static void Sailing_Post(Pawn p, ref ThoughtState __result)
        {
            if (!Boats.OnBoat(p)) return;
            Boats.ResetSailingClock(p);
            __result = ThoughtState.Inactive;
        }
    }

    // How swimmers look (RimWorld 1.6's own swimming): only the head shows above the water, dropped half a tile. The
    // game also took off every helmet and worn item while swimming, and kept the weapon at standing height, floating
    // above the head. Now helmets and gear stay on (the body itself is still underwater), and the weapon drops with them.
    public static class Swimming
    {
        const int Headgear = 32, Clothes = 64, NeverAimWeapon = 128;

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                h.Patch(AccessTools.Method(typeof(PawnRenderer), "ParallelGetPreRenderResults"), null, null, new HarmonyMethod(typeof(Swimming), "Flags_Transpiler"));
                h.Patch(AccessTools.Method(typeof(PawnRenderer), "GetDrawParms"), null, null, new HarmonyMethod(typeof(Swimming), "Look_Transpiler"));
                h.Patch(AccessTools.Method(typeof(PawnRenderUtility), "DrawEquipmentAndApparelExtras"), new HarmonyMethod(typeof(Swimming), "Weapon_Prefix"));
                notes.Add("swimmers: gear kept, weapon lowered, dive suits shown");
            }
            catch (Exception e) { Log.Error("[Seafaring Fix] could not patch swimming looks: " + e); notes.Add("swimmers: FAILED"); }
        }

        // Head-only swimming look, except for a pawn in a full-body suit that hides the head (dive suit, rebreather
        // suit, space suit...): the suit is one picture drawn on the body, so with the body hidden and the head
        // skipped nothing was left but the gun. Those divers are drawn whole.
        public static bool Look(Pawn p)
        {
            return p != null && (p.Swimming || InDeepWater(p)) && !InFullSuit(p);
        }

        // Anyone in deep water looks like a swimmer, whatever job they're on: the game's own "swimming" comes from the
        // current job, so a pawn switching jobs in the water (e.g. starting to board a raft) briefly stood up out of it.
        public static bool InDeepWater(Pawn p)
        {
            if (!p.Spawned || p.Flying || p.Downed || p.Map == null || p.GetType().Name.Contains("Vehicle")) return false;
            TerrainDef t = p.Map.terrainGrid.TerrainAt(p.Position);
            return t != null && t.IsWater && (t.passability == Traversability.Impassable || t.defName.StartsWith("MVO_Water"));
        }

        static readonly Dictionary<ThingDef, bool> fullSuit = new Dictionary<ThingDef, bool>();

        static bool InFullSuit(Pawn p)
        {
            if (p.apparel == null) return false;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++)
            {
                ThingDef d = worn[i].def;
                bool full;
                lock (fullSuit)
                {
                    if (!fullSuit.TryGetValue(d, out full))
                    {
                        full = false;
                        ApparelProperties ap = d.apparel;
                        if (ap != null && ap.renderSkipFlags != null && ap.bodyPartGroups != null && ap.bodyPartGroups.Contains(BodyPartGroupDefOf.Torso))
                            foreach (RenderSkipFlagDef f in ap.renderSkipFlags)
                                if (f != null && f.defName == "Head") { full = true; break; }
                        fullSuit[d] = full;
                    }
                }
                if (full) return true;
            }
            return false;
        }

        static readonly MethodInfo swimmingGetter = AccessTools.PropertyGetter(typeof(Pawn), "Swimming");
        static readonly MethodInfo lookM = AccessTools.Method(typeof(Swimming), "Look");

        // pawn.Swimming -> Swimming.Look(pawn) (same stack: Pawn in, bool out).
        static bool SwapLook(CodeInstruction ci)
        {
            if ((ci.opcode == System.Reflection.Emit.OpCodes.Callvirt || ci.opcode == System.Reflection.Emit.OpCodes.Call)
                && ci.operand as MethodInfo == swimmingGetter)
            {
                ci.opcode = System.Reflection.Emit.OpCodes.Call;
                ci.operand = lookM;
                return true;
            }
            return false;
        }

        // "flags &= ~(Headgear | Clothes | NeverAimWeapon)" while swimming becomes "flags &= ~NeverAimWeapon", and
        // divers in full suits skip the swimming look.
        static IEnumerable<CodeInstruction> Flags_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            int found = 0, looks = 0;
            foreach (CodeInstruction ci in instructions)
            {
                if ((ci.opcode == System.Reflection.Emit.OpCodes.Ldc_I4 || ci.opcode == System.Reflection.Emit.OpCodes.Ldc_I4_S)
                    && ci.operand != null && Convert.ToInt32(ci.operand) == ~(Headgear | Clothes | NeverAimWeapon))
                {
                    ci.opcode = System.Reflection.Emit.OpCodes.Ldc_I4;
                    ci.operand = ~NeverAimWeapon;
                    found++;
                }
                if (SwapLook(ci)) looks++;
                yield return ci;
            }
            if (found == 0) Log.Warning("[Seafaring Fix] the game's swimming look changed; helmets may still come off while swimming.");
            if (looks == 0) Log.Warning("[Seafaring Fix] the game's swimming look changed; dive suits may be invisible while swimming.");
        }

        // The "swimming" draw setting (head drawn lower) follows the same rule.
        static IEnumerable<CodeInstruction> Look_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (CodeInstruction ci in instructions)
            {
                SwapLook(ci);
                yield return ci;
            }
        }

        // The head of a swimmer is drawn half a tile lower; so is their weapon now (not for divers drawn whole).
        static void Weapon_Prefix(Pawn pawn, ref Vector3 drawPos)
        {
            if (Look(pawn)) drawPos.z -= 0.5f;
        }
    }

    // Ordering a drafted pawn anywhere near a boat. Achtung! takes the click and Vehicle Map Framework (VMF) picks the
    // cell, then asks the game "is this cell forbidden to the pawn?". With a deck map involved, that check reads an
    // area grid of the other map and crashes (IndexOutOfRange in ForbidUtility.IsForbidden(cell, pawn)); the crash kills
    // the whole order, so the pawn doesn't move and the click falls through to the normal menu ("prioritize repairing
    // raft"). The crash predates this mod. Now a crash in that check answers "not forbidden" and the order goes on;
    // VMF's own logic is left exactly as it is.
    public static class BoardingOrders
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                var guard = new HarmonyMethod(typeof(BoardingOrders), "Forbidden_Finalizer");
                guard.priority = Priority.Last;
                h.Patch(AccessTools.Method(typeof(ForbidUtility), "IsForbidden", new[] { typeof(IntVec3), typeof(Pawn) }), null, null, null, guard);
                notes.Add("boat orders: fixed");
            }
            catch (Exception e) { Log.Error("[Seafaring Fix] could not patch boat orders: " + e); notes.Add("boat orders: FAILED"); }
        }

        static int swallowed;

        // Runs last, after every other mod's hooks: an out-of-range read means the cell was checked against the wrong
        // map's grid, so it is not forbidden and the order goes on. Any other error is passed on untouched.
        static Exception Forbidden_Finalizer(Exception __exception, ref bool __result)
        {
            if (__exception is IndexOutOfRangeException)
            {
                if (swallowed++ == 0) Log.Message("[Seafaring Fix] a boat order checked a cell against the wrong map; treated it as allowed (shown once).");
                __result = false;
                return null;
            }
            return __exception;
        }
    }

    // Moving around on a deck. Achtung! takes the click and Vehicle Map Framework turns it into a tile of the deck's own
    // map. For a move that stays on the deck, Achtung's OrderToLocal then re-checks that tile as if it were a spot on
    // the sea map, so it gets converted a second time into nonsense, and the fallback is the pawn's own tile: a "go to
    // where you already are" that ends at once. Now, for a pawn standing on a deck, the move goes straight to the tile
    // that was already chosen. Moves onto or off a deck go through Vehicle Map Framework and are untouched.
    public static class DeckOrders
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            MethodInfo m = AccessTools.Method(AccessTools.TypeByName("AchtungMod.Tools"), "OrderToLocal");
            if (m == null) { notes.Add("deck moves: Achtung not loaded"); return; }
            try { h.Patch(m, new HarmonyMethod(typeof(DeckOrders), "OrderToLocal_Prefix")); notes.Add("deck moves: fixed"); }
            catch (Exception e) { Log.Error("[Seafaring Fix] could not patch deck moves: " + e); notes.Add("deck moves: FAILED"); }
        }

        static MethodInfo tryGetTargetMap;   // VehicleMapFramework.TargetMapUtility.TryGetTargetMap(Thing, out Map)

        static bool OrderToLocal_Prefix(Pawn pawn, int x, int z)
        {
            try
            {
                if (pawn == null || pawn.jobs == null || !Boats.IsDeckMap(pawn.Map)) return true;
                Map map = pawn.Map;
                if (tryGetTargetMap == null)
                    tryGetTargetMap = AccessTools.Method(AccessTools.TypeByName("VehicleMapFramework.TargetMapUtility"), "TryGetTargetMap");
                if (tryGetTargetMap != null)
                {
                    var args = new object[] { pawn, null };
                    if ((bool)tryGetTargetMap.Invoke(null, args) && args[1] != null && args[1] != map) return true;   // aimed at another map
                }
                IntVec3 cell = new IntVec3(x, 0, z);
                if (!cell.InBounds(map)) return true;
                if (!pawn.jobs.IsCurrentJobPlayerInterruptible()) return false;
                if (!cell.Standable(map))
                {
                    IntVec3 near = CellFinder.StandableCellNear(cell, map, 2.9f);
                    if (!near.IsValid) return false;
                    cell = near;
                }
                Job job = JobMaker.MakeJob(JobDefOf.Goto, cell);
                job.playerForced = true;
                job.collideWithPawns = false;
                pawn.jobs.TryTakeOrderedJob(job, null, false);
                return false;
            }
            catch (Exception e)
            {
                Log.Warning("[Seafaring Fix] deck move fell back to Achtung: " + e.Message);
                return true;
            }
        }
    }

    // Where pawns get on and off. Vehicle Map Framework's route finder lists the possible crossings between a deck and
    // the map around it (boarding points such as ladders and gangplanks first, then every deck edge cell), and its
    // search takes the FIRST one that works for each area: so any boarding point always won, however far away, and
    // edges were tried in a fixed order. Now the list is sorted by the whole trip (from the pawn to the crossing, plus
    // from the crossing to where it's going) before the search reads it, so pawns cross wherever is shortest. Boarding
    // points are still used when they are the shortest way.
    public static class BoardingSpots
    {
        static MethodInfo costM, heuristicM;
        static bool warned;

        public static void Patch(Harmony h, List<string> notes)
        {
            Type trav = AccessTools.TypeByName("VehicleMapFramework.CrossMapReachabilityUtility+Traverser");
            MethodInfo nb = trav == null ? null : AccessTools.Method(trav, "Neighbors_New");
            costM = trav == null ? null : AccessTools.Method(trav, "Cost");
            heuristicM = trav == null ? null : AccessTools.Method(trav, "Heuristic");
            if (nb == null || costM == null || heuristicM == null) { notes.Add("boarding spots: Vehicle Map Framework not loaded"); return; }
            try { h.Patch(nb, null, new HarmonyMethod(typeof(BoardingSpots), "Neighbors_Post")); notes.Add("boarding spots: nearest"); }
            catch (Exception e) { Log.Error("[Seafaring Fix] could not patch boarding spots: " + e); notes.Add("boarding spots: FAILED"); }
        }

        static void Neighbors_Post(object __instance, object[] __args, object __result)
        {
            IList list = __result as IList;
            if (list == null || list.Count < 2 || __args == null || __args.Length < 1) return;
            try
            {
                object current = __args[0];
                int n = list.Count;
                object[] items = new object[n];
                long[] keys = new long[n];
                for (int i = 0; i < n; i++)
                {
                    object t = list[i];
                    long cost = (int)costM.Invoke(null, new object[] { current, t });
                    long heur = (int)heuristicM.Invoke(__instance, new object[] { t });
                    items[i] = t;
                    keys[i] = (cost + heur) * 100000L + i;   // ties keep the framework's own order
                }
                Array.Sort(keys, items);
                list.Clear();
                for (int i = 0; i < n; i++) list.Add(items[i]);
            }
            catch (Exception e)
            {
                if (!warned) { warned = true; Log.Warning("[Seafaring Fix] boarding spots left in the framework's order: " + e.Message); }
            }
        }

        // The hop-off point was being thrown away. The search compares crossings by the area they land in, and the
        // last crossing always lands in the destination's own area, so when the route is rebuilt the destination stands
        // in for that crossing and the crossing is never read: the order went out with no exit spot, and a pawn leaving
        // a deck walked to a fallback spot and swam back around the ship. The framework's own merge step (which this
        // skip bypasses) would have kept the crossing's exit spot on the destination; that is done here. Only for exits
        // from a deck: getting on is left exactly as it was.
        static FieldInfo exitF, canMergeF;
        static PropertyInfo districtP;
        static object lastCrossing;

        public static void PatchExits(Harmony h, List<string> notes)
        {
            Type trav = AccessTools.TypeByName("VehicleMapFramework.CrossMapReachabilityUtility+Traverser");
            Type mt = AccessTools.TypeByName("VehicleMapFramework.CrossMapReachabilityUtility+MapTraverse");
            if (trav == null || mt == null) return;
            exitF = AccessTools.Field(mt, "exitSpot");
            canMergeF = AccessTools.Field(mt, "canMerge");
            districtP = AccessTools.Property(mt, "DistrictID");
            MethodInfo setParams = AccessTools.Method(trav, "SetParameters");
            MethodInfo finalCheck = AccessTools.Method(trav, "FinalCheck");
            MethodInfo processPath = AccessTools.Method(trav, "ProcessPath");
            if (exitF == null || canMergeF == null || districtP == null || setParams == null || finalCheck == null || processPath == null)
            { notes.Add("hop-off points: Vehicle Map Framework changed; not fixed"); return; }
            try
            {
                h.Patch(setParams, new HarmonyMethod(typeof(BoardingSpots), "SetParameters_Pre"));
                h.Patch(finalCheck, null, new HarmonyMethod(typeof(BoardingSpots), "FinalCheck_Post"));
                h.Patch(processPath, new HarmonyMethod(typeof(BoardingSpots), "ProcessPath_Pre"));
                notes.Add("hop-off points: kept");
            }
            catch (Exception e) { Log.Error("[Seafaring Fix] could not patch hop-off points: " + e); notes.Add("hop-off points: FAILED"); }
        }

        static void SetParameters_Pre() { lastCrossing = null; }

        // The crossing that reached the destination (the search solves the route right after this says yes).
        static void FinalCheck_Post(bool __result, object[] __args)
        {
            if (__result && __args != null && __args.Length > 0) lastCrossing = __args[0];
        }

        // ProcessPath(path, node) is called first with the destination. If the crossing was skipped, merge it in.
        static bool ProcessPath_Pre(object[] __args)
        {
            try
            {
                object cross = lastCrossing;
                if (cross == null || __args == null || __args.Length < 2) return true;
                IList path = __args[0] as IList;
                object node = __args[1];
                if (path == null || node == null || path.Count != 0) return true;
                lastCrossing = null;
                if (((TargetInfo)exitF.GetValue(node)).IsValid) return true;
                int nodeDistrict = (int)districtP.GetValue(node, null);
                if (nodeDistrict == -1 || nodeDistrict != (int)districtP.GetValue(cross, null)) return true;   // not the skipped case
                if (!(bool)canMergeF.GetValue(node) || !(bool)canMergeF.GetValue(cross)) return true;
                TargetInfo crossExit = (TargetInfo)exitF.GetValue(cross);
                if (!crossExit.IsValid || !Boats.IsDeckMap(crossExit.Map)) return true;                       // only leaving a deck
                exitF.SetValue(node, crossExit);     // node is a boxed copy: set it, then add that copy
                canMergeF.SetValue(node, false);
                path.Add(node);
                return false;
            }
            catch (Exception e)
            {
                if (!warned) { warned = true; Log.Warning("[Seafaring Fix] hop-off point left to the framework: " + e.Message); }
                return true;
            }
        }
    }

    // "Turn pirate": a button on every ship (a sea vehicle with a deck). Everyone aboard - on the deck and in its seats -
    // and the ship itself join one hostile faction and attack with the ship, exactly the way the raft mod's own pirate
    // ships do (its sea assault: LordJob_ArmoredAssaultSea with every raider permission). If some aboard are already
    // hostile, everyone joins the faction most of them belong to, so they all work together on that ship; otherwise
    // they sail as pirates. Free seats (helm and the like) are crewed from the deck first, as the raft mod does for its
    // raiders, so the ship can move. Wild animals are left out. Always asks first, and says if any of them are yours.
    public static class PirateShip
    {
        static Type vehiclePawn;
        static PropertyInfo vehicleMapP, seatsP, aboardP;
        static MethodInfo tryAddPawn;
        static ConstructorInfo assaultCtor;
        static object allPermissions;

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                Type withMap = AccessTools.TypeByName("VehicleMapFramework.VehiclePawnWithMap");
                vehiclePawn = AccessTools.TypeByName("Vehicles.VehiclePawn");
                Type perms = AccessTools.TypeByName("Vehicles.LordJob_ArmoredAssault+RaiderPermissions");
                Type assault = AccessTools.TypeByName("MapVehiclesOcean.LordJob_ArmoredAssaultSea");
                if (withMap == null || vehiclePawn == null || perms == null || assault == null)
                { notes.Add("pirate ships: needs Vehicle Map Framework and the raft mod"); return; }
                vehicleMapP = AccessTools.Property(withMap, "VehicleMap");
                seatsP = AccessTools.Property(vehiclePawn, "SeatsAvailable");
                aboardP = AccessTools.Property(vehiclePawn, "AllPawnsAboard");
                tryAddPawn = AccessTools.Method(vehiclePawn, "TryAddPawn", new[] { typeof(Pawn) });
                assaultCtor = AccessTools.Constructor(assault, new[] { typeof(Faction), perms });
                PropertyInfo allP = AccessTools.Property(perms, "All");
                MethodInfo gizmos = AccessTools.Method(withMap, "GetGizmos");
                if (vehicleMapP == null || seatsP == null || aboardP == null || tryAddPawn == null || assaultCtor == null || allP == null || gizmos == null)
                { notes.Add("pirate ships: a vehicle mod changed; not added"); return; }
                allPermissions = allP.GetValue(null, null);
                h.Patch(gizmos, null, new HarmonyMethod(typeof(PirateShip), "Gizmos_Post"));
                notes.Add("pirate ships: ready");

                // The raft mod's ship AI reads the ship's "NPC layout" (CompNpcVehicleMap.Params, which says which way the
                // ship likes to face its enemy) without checking it exists. Raiders get it when they spawn; a ship that
                // became a pirate here never did, so the AI crashed every time it looked for a fighting position and the
                // ship never moved. It is filled in from the ship's own layout list right before the AI looks.
                compNpcP = AccessTools.Property(withMap, "CompNpcVehicleMap");
                Type comp = AccessTools.TypeByName("VehicleMapFramework.CompNpcVehicleMap");
                Type cprops = AccessTools.TypeByName("VehicleMapFramework.CompProperties_NpcVehicleMap");
                paramsType = AccessTools.TypeByName("VehicleMapFramework.CompProperties_NpcVehicleMap+VehicleMapParams");
                paramsP = comp == null ? null : AccessTools.Property(comp, "Params");
                compPropsP = comp == null ? null : AccessTools.Property(comp, "Props");
                mapParamsF = cprops == null ? null : AccessTools.Field(cprops, "mapParams");
                pawnCountF = paramsType == null ? null : AccessTools.Field(paramsType, "pawnCountRange");
                MethodInfo combat = AccessTools.Method(AccessTools.TypeByName("MapVehiclesOcean.CombatPositionUtility"), "TryFindShipCombatPosition");
                if (compNpcP != null && paramsP != null && paramsP.GetSetMethod(true) != null && compPropsP != null && mapParamsF != null && paramsType != null && combat != null)
                {
                    h.Patch(combat, new HarmonyMethod(typeof(PirateShip), "Combat_Prefix"));
                    notes.Add("pirate ship AI: fixed");
                }
                else notes.Add("pirate ship AI: the raft mod changed; not fixed");
            }
            catch (Exception e) { Log.Error("[Seafaring Fix] could not add pirate ships: " + e); notes.Add("pirate ships: FAILED"); }
        }

        static PropertyInfo compNpcP, paramsP, compPropsP;
        static FieldInfo mapParamsF, pawnCountF;
        static Type paramsType;

        static void Combat_Prefix(Pawn __0) { EnsureLayout(__0); }

        // Gives a ship the NPC layout it would have had as a raider: the entry from its own list whose crew range fits
        // the crew aboard (else the closest one), or a plain default if the ship has no list.
        public static void EnsureLayout(Pawn ship)
        {
            try
            {
                if (ship == null || compNpcP == null || !compNpcP.DeclaringType.IsInstanceOfType(ship)) return;
                object comp = compNpcP.GetValue(ship, null);
                if (comp == null || paramsP.GetValue(comp, null) != null) return;
                object props = compPropsP.GetValue(comp, null);
                IList list = props == null ? null : mapParamsF.GetValue(props) as IList;
                int crew = Crew(ship).Count;
                object chosen = null;
                int best = int.MaxValue;
                if (list != null)
                    foreach (object entry in list)
                    {
                        if (entry == null) continue;
                        IntRange r = pawnCountF == null ? new IntRange(0, 0) : (IntRange)pawnCountF.GetValue(entry);
                        int miss = crew < r.min ? r.min - crew : crew > r.max ? crew - r.max : 0;
                        if (miss < best) { best = miss; chosen = entry; }
                    }
                if (chosen == null) chosen = Activator.CreateInstance(paramsType);
                paramsP.GetSetMethod(true).Invoke(comp, new object[] { chosen });
            }
            catch (Exception e)
            {
                if (!layoutWarned) { layoutWarned = true; Log.Warning("[Seafaring Fix] could not give " + ship.LabelShort + " a ship layout: " + e.Message); }
            }
        }

        static bool layoutWarned;

        static IEnumerable<Gizmo> Gizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            if (__instance == null || !__instance.Spawned || __instance.Map == null || !Boats.IsSeaVehicle(__instance)) yield break;
            Pawn ship = __instance;
            yield return new Command_Action
            {
                defaultLabel = "Turn pirate",
                defaultDesc = "Everyone aboard this ship, and the ship itself, turns hostile and attacks with it, like the pirate ships at sea. If some aboard are already hostile, everyone joins them and they work together on this ship.",
                icon = TexCommand.Attack,
                action = delegate { Confirm(ship); }
            };
        }

        static Map Deck(Pawn ship)
        {
            try { return vehicleMapP.GetValue(ship, null) as Map; } catch { return null; }
        }

        static bool Counts(Pawn p, Pawn ship)
        {
            if (p == null || p == ship || p.Dead || p.Destroyed) return false;
            if (vehiclePawn.IsInstanceOfType(p)) return false;                       // boats stowed on the deck
            if (p.Faction == null && p.RaceProps != null && p.RaceProps.Animal) return false;   // wild animals
            return true;
        }

        static List<Pawn> Crew(Pawn ship)
        {
            var crew = new List<Pawn>();
            Map deck = Deck(ship);
            if (deck != null)
                foreach (Pawn p in new List<Pawn>(deck.mapPawns.AllPawnsSpawned))
                    if (Counts(p, ship)) crew.Add(p);
            IList aboard = null;
            try { aboard = aboardP.GetValue(ship, null) as IList; } catch { }
            if (aboard != null)
                foreach (object o in aboard)
                {
                    Pawn p = o as Pawn;
                    if (Counts(p, ship) && !crew.Contains(p)) crew.Add(p);
                }
            return crew;
        }

        static Faction ChooseFaction(List<Pawn> crew, Pawn ship)
        {
            Faction player = Faction.OfPlayer;
            var counts = new Dictionary<Faction, int>();
            var all = new List<Pawn>(crew);
            all.Add(ship);
            foreach (Pawn p in all)
            {
                Faction f = p.Faction;
                if (f == null || f.IsPlayer || !f.HostileTo(player)) continue;
                int n;
                counts.TryGetValue(f, out n);
                counts[f] = n + 1;
            }
            Faction best = null;
            int most = 0;
            foreach (KeyValuePair<Faction, int> kv in counts)
                if (kv.Value > most) { best = kv.Key; most = kv.Value; }
            if (best != null) return best;

            Faction pirate = null, enemy = null;
            foreach (Faction f in Find.FactionManager.AllFactionsListForReading)
            {
                if (f.IsPlayer || f.defeated || f.Hidden || !f.def.humanlikeFaction || !f.HostileTo(player)) continue;
                if (f.def.permanentEnemy && (pirate == null || f.def.defName == "Pirate")) pirate = f;
                if (enemy == null) enemy = f;
            }
            return pirate ?? enemy;
        }

        static void Confirm(Pawn ship)
        {
            List<Pawn> crew = Crew(ship);
            Faction f = ChooseFaction(crew, ship);
            if (f == null)
            {
                Messages.Message("There is no hostile faction for this ship to sail under.", ship, MessageTypeDefOf.RejectInput, false);
                return;
            }
            int yours = 0;
            foreach (Pawn p in crew) if (p.Faction == Faction.OfPlayer) yours++;
            string text = ship.LabelShortCap + " will sail as a pirate ship of " + f.Name + ".\n\n"
                + (crew.Count == 0 ? "Nobody is aboard, so it has no crew to sail or fight it."
                                   : crew.Count + (crew.Count == 1 ? " pawn aboard joins" : " pawns aboard join") + " them and attack" + (ship.Faction == Faction.OfPlayer ? " you." : "."));
            if (yours > 0) text += "\n\n" + yours + (yours == 1 ? " of them is yours and will turn" : " of them are yours and will turn") + " against you.";
            if (ship.Faction == Faction.OfPlayer) text += "\n\nThis ship is yours: you will lose it.";
            Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(text, delegate { Convert(ship, f); }, true));
        }

        static void Leave(Pawn p)
        {
            Lord l = p.GetLord();
            if (l != null) l.RemovePawn(p);
        }

        static void Convert(Pawn ship, Faction f)
        {
            try
            {
                if (ship.Destroyed || !ship.Spawned) return;
                Map baseMap = ship.Map;
                Map deck = Deck(ship);
                List<Pawn> crew = Crew(ship);

                Leave(ship);
                foreach (Pawn p in crew)
                {
                    Leave(p);
                    if (p.drafter != null && p.Drafted) p.drafter.Drafted = false;
                    if (p.guest != null && (p.IsPrisoner || p.IsSlave)) p.guest.SetGuestStatus(null);
                    if (p.Faction != f) p.SetFaction(f);
                }
                if (ship.Faction != f) ship.SetFaction(f);

                // Crew the free seats from the deck, as the raft mod does for its raiders.
                foreach (Pawn p in crew)
                {
                    if ((int)seatsP.GetValue(ship, null) <= 0) break;
                    if (!p.Spawned || p.Map != deck || p.Downed || p.RaceProps == null || !p.RaceProps.Humanlike) continue;
                    tryAddPawn.Invoke(ship, new object[] { p });
                }

                EnsureLayout(ship);
                LordJob job = (LordJob)assaultCtor.Invoke(new object[] { f, allPermissions });
                Lord lord = LordMaker.MakeNewLord(f, job, baseMap, crew);
                lord.AddPawn(ship);
                Messages.Message(ship.LabelShortCap + " now sails as a pirate ship of " + f.Name + " (" + crew.Count + " aboard).", ship, MessageTypeDefOf.ThreatBig, false);
            }
            catch (Exception e)
            {
                Log.Error("[Seafaring Fix] could not turn " + ship.LabelShort + " pirate: " + e);
            }
        }
    }

    // Fighting on the same deck. Vehicle Map Framework (VMF) works out every shot from a deck in sea-map coordinates
    // (the deck is drawn over the sea): it converts the shooter's tile, runs its own line of sight on the sea map, and
    // launches the bullet on the sea map. When the shooter and the target stand on the same deck, none of that is
    // needed, so here the "can I shoot from here to there?" check (Verb.TryFindShootLineFromTo) runs the game's own,
    // untouched rules on the deck itself: walls, the mast and leaning around corners work exactly like on land. The
    // answer is handed back in VMF's sea-map coordinates, so its bullets still fly as before. Targets are "on the same
    // deck" when they stand on it, or when a ground tile clicked through the ship lies under that ship.
    // A probe logs (once a minute per pair) any same-deck shot that is still refused, naming what refused it.
    public static class DeckCombat
    {
        static Func<Map, bool> isVehicleMap;            // VehicleMapUtility.get_IsVehicleMap(Map)
        static Func<Thing, IntVec3> posOnBase;          // VehicleMapUtility.get_PositionOnBaseMap(Thing)
        static Func<Thing, Map> targetMapOf;            // TargetMapUtility.get_PawnOrThingTargetMap(Thing)
        static MethodInfo toBase, toDeck;               // ToBaseMapCoord / ToVehicleMapCoord (IntVec3, VehiclePawnWithMap)
        static bool ready;

        [ThreadStatic] static int handling;

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                Type util = AccessTools.TypeByName("VehicleMapFramework.VehicleMapUtility");
                Type tmu = AccessTools.TypeByName("VehicleMapFramework.TargetMapUtility");
                Type vpwm = AccessTools.TypeByName("VehicleMapFramework.VehiclePawnWithMap");
                Type vou = AccessTools.TypeByName("VehicleMapFramework.VerbOnVehicleUtility");
                if (util == null || tmu == null || vpwm == null || vou == null) { notes.Add("deck combat: Vehicle Map Framework not loaded"); return; }
                MethodInfo ivm = AccessTools.Method(util, "get_IsVehicleMap", new[] { typeof(Map) });
                MethodInfo pob = AccessTools.Method(util, "get_PositionOnBaseMap", new[] { typeof(Thing) });
                MethodInfo ptm = AccessTools.Method(tmu, "get_PawnOrThingTargetMap", new[] { typeof(Thing) });
                toBase = AccessTools.Method(util, "ToBaseMapCoord", new[] { typeof(IntVec3), vpwm });
                toDeck = AccessTools.Method(util, "ToVehicleMapCoord", new[] { typeof(IntVec3), vpwm });
                MethodInfo scc = AccessTools.Method(vou, "ShouldConsiderCrossMap");
                MethodInfo shootLine = AccessTools.Method(typeof(Verb), "TryFindShootLineFromTo");
                if (ivm == null || pob == null || ptm == null || toBase == null || toDeck == null || scc == null || shootLine == null)
                { notes.Add("deck combat: Vehicle Map Framework changed; not fixed"); return; }
                isVehicleMap = (Func<Map, bool>)Delegate.CreateDelegate(typeof(Func<Map, bool>), ivm);
                posOnBase = (Func<Thing, IntVec3>)Delegate.CreateDelegate(typeof(Func<Thing, IntVec3>), pob);
                targetMapOf = (Func<Thing, Map>)Delegate.CreateDelegate(typeof(Func<Thing, Map>), ptm);

                // The game's own shoot-line check, untouched by any mod, to run on the deck.
                h.CreateReversePatcher(shootLine, new HarmonyMethod(typeof(DeckCombat), "VanillaShootLine")).Patch();

                var pre = new HarmonyMethod(typeof(DeckCombat), "ShootLine_Prefix");
                pre.priority = Priority.First;
                h.Patch(shootLine, pre, null, null, new HarmonyMethod(typeof(DeckCombat), "ShootLine_Finalizer"));
                h.Patch(scc, new HarmonyMethod(typeof(DeckCombat), "CrossMap_Prefix"));
                var probe = new HarmonyMethod(typeof(DeckCombat), "CanHit_Post");
                probe.priority = Priority.Last;
                h.Patch(AccessTools.Method(typeof(Verb), "CanHitTarget"), null, probe);
                // Melee across the hull: a pawn on a deck and one in the water beside it (or on a ship alongside) are
                // touching. The game's "can I touch this?" only knew one map, so the attacker had to climb off first.
                MethodInfo mor = AccessTools.Method(util, "MovedOccupiedRect", new[] { typeof(Thing) });
                if (mor != null) movedRect = (Func<Thing, CellRect>)Delegate.CreateDelegate(typeof(Func<Thing, CellRect>), mor);
                MethodInfo touch = AccessTools.Method(typeof(ReachabilityImmediate), "CanReachImmediate",
                    new[] { typeof(IntVec3), typeof(LocalTargetInfo), typeof(Map), typeof(PathEndMode), typeof(Pawn) });
                if (touch != null && movedRect != null) h.Patch(touch, null, new HarmonyMethod(typeof(DeckCombat), "Touch_Post"));
                var aim = new HarmonyMethod(typeof(DeckCombat), "UnderMouse_Post");
                aim.priority = Priority.Last;
                h.Patch(AccessTools.Method(typeof(Targeter), "CurrentTargetUnderMouse"), null, aim);
                ready = true;
                notes.Add("deck combat: fixed");
            }
            catch (Exception e) { Log.Error("[Seafaring Fix] could not fix deck combat: " + e); notes.Add("deck combat: FAILED"); }
        }

        // Body replaced at startup by the original Verb.TryFindShootLineFromTo.
        static bool VanillaShootLine(Verb instance, IntVec3 root, LocalTargetInfo targ, out ShootLine resultingLine, bool ignoreRange)
        {
            resultingLine = default(ShootLine);
            throw new InvalidOperationException("Seafaring Fix: reverse patch not applied");
        }

        static object VehicleOf(Map deck)
        {
            object v;
            return Boats.TryGetVehicleOfMap(deck, out v) ? v : null;
        }

        static IntVec3 ToBase(IntVec3 c, object v) { return (IntVec3)toBase.Invoke(null, new object[] { c, v }); }
        static IntVec3 ToDeck(IntVec3 c, object v) { return (IntVec3)toDeck.Invoke(null, new object[] { c, v }); }

        // Shooter and target on the same deck? Gives the shooter's tile and the target in deck coordinates.
        // VMF's convention for a shooter on a deck: a tile equal to the shooter's own tile is a deck tile, anything else
        // is a sea-map tile. Tiles that are already on the deck (as the game's own cast-position search passes) are kept.
        static bool SameDeck(Verb verb, IntVec3 root, LocalTargetInfo targ, out IntVec3 rootDeck, out LocalTargetInfo targDeck, out object vehicle)
        {
            rootDeck = root; targDeck = targ; vehicle = null;
            Thing caster = verb == null ? null : verb.caster;
            if (caster == null || !caster.Spawned || !targ.IsValid) return false;
            Map deck = caster.Map;
            if (deck == null || !isVehicleMap(deck)) return false;
            object v = VehicleOf(deck);
            if (v == null) return false;
            Thing baseThing = v as Thing;
            Map baseMap = baseThing == null ? null : baseThing.Map;
            if (targ.HasThing)
            {
                Thing t = targ.Thing;
                if (!t.Spawned || t.Map != deck) return false;
            }
            else
            {
                IntVec3 c = targ.Cell;
                Map tm = targetMapOf(caster);
                if (tm == deck)
                {
                    if (!c.InBounds(deck)) return false;                      // already a deck tile
                }
                else
                {
                    if (baseMap == null || (tm != null && tm != baseMap) || !c.InBounds(baseMap)) return false;
                    IntVec3 d = ToDeck(c, v);                                  // a sea tile: is it under this ship?
                    if (!d.InBounds(deck) || ToBase(d, v) != c) return false;
                    targDeck = new LocalTargetInfo(d);
                }
            }
            if (root == caster.Position) rootDeck = root;
            else if (root == posOnBase(caster)) rootDeck = caster.Position;
            else if (root.InBounds(deck)) rootDeck = root;
            else
            {
                IntVec3 d = ToDeck(root, v);
                if (!d.InBounds(deck)) return false;
                rootDeck = d;
            }
            vehicle = v;
            return true;
        }

        static bool ShootLine_Prefix(Verb __instance, IntVec3 root, LocalTargetInfo targ, ref ShootLine resultingLine, bool ignoreRange, ref bool __result, out bool __state)
        {
            __state = false;
            if (!ready || handling > 0) return true;
            try
            {
                IntVec3 rootDeck; LocalTargetInfo targDeck; object v;
                if (!SameDeck(__instance, root, targ, out rootDeck, out targDeck, out v)) return true;
                handling++;                 // tells VMF this is not a cross-map shot, for the rest of this call
                __state = true;
                ShootLine line;
                bool ok = VanillaShootLine(__instance, rootDeck, targDeck, out line, ignoreRange);
                resultingLine = new ShootLine(ToBase(line.Source, v), ToBase(line.Dest, v));   // VMF's sea-map convention
                __result = ok;
                return false;
            }
            catch (Exception e)
            {
                if (__state) { handling--; __state = false; }
                if (!warned) { warned = true; Log.Warning("[Seafaring Fix] deck combat left to Vehicle Map Framework: " + e.Message); }
                return true;
            }
        }

        static void ShootLine_Finalizer(bool __state)
        {
            if (__state && handling > 0) handling--;
        }

        static Func<Thing, CellRect> movedRect;

        static void Touch_Post(IntVec3 start, LocalTargetInfo target, Map map, PathEndMode peMode, ref bool __result)
        {
            if (__result || !ready || map == null || !target.HasThing) return;
            if (peMode != PathEndMode.Touch && peMode != PathEndMode.ClosestTouch) return;
            try
            {
                Thing t = target.Thing;
                if (!t.Spawned || t.Map == null || t.Map == map) return;
                object vs, vt;
                Map seaS = map, seaT = t.Map;
                IntVec3 s = start;
                bool fromDeck = Boats.TryGetVehicleOfMap(map, out vs), toDeck = Boats.TryGetVehicleOfMap(t.Map, out vt);
                if (!fromDeck && !toDeck) return;
                if (fromDeck)
                {
                    Thing ship = vs as Thing;
                    if (ship == null || !ship.Spawned) return;
                    s = ToBase(start, vs);
                    seaS = ship.Map;
                }
                if (toDeck)
                {
                    Thing ship = vt as Thing;
                    if (ship == null || !ship.Spawned) return;
                    seaT = ship.Map;
                }
                if (seaS == null || seaS != seaT) return;
                CellRect rect = toDeck ? movedRect(t) : t.OccupiedRect();
                if (rect.ExpandedBy(1).Contains(s)) __result = true;
            }
            catch { }
        }

        static bool CrossMap_Prefix(ref bool __result)
        {
            if (handling <= 0) return true;
            __result = false;
            return false;
        }

        static bool warned;
        static readonly Dictionary<string, int> probed = new Dictionary<string, int>();

        static void CanHit_Post(Verb __instance, LocalTargetInfo targ, bool __result)
        {
            if (__result || !ready) return;
            try
            {
                Thing caster = __instance.caster;
                IntVec3 rootDeck; LocalTargetInfo targDeck; object v;
                if (caster == null || !SameDeck(__instance, caster.Position, targ, out rootDeck, out targDeck, out v)) return;
                int now = Find.TickManager == null ? 0 : Find.TickManager.TicksGame;
                string key = caster.ThingID + ">" + (targ.HasThing ? targ.Thing.ThingID : targ.Cell.ToString());
                int last;
                if (probed.TryGetValue(key, out last) && now - last < 3600) return;
                probed[key] = now;
                if (probed.Count > 500) probed.Clear();
                string why;
                ShootLine line;
                handling++;
                bool clear;
                try { clear = VanillaShootLine(__instance, rootDeck, targDeck, out line, false); }
                finally { handling--; }
                if (clear) why = "the deck line is clear, so another check refused it (" + Owners(AccessTools.Method(typeof(Verb), "CanHitTarget")) + ")";
                else
                {
                    CellRect rect = targDeck.HasThing ? targDeck.Thing.OccupiedRect() : CellRect.SingleCell(targDeck.Cell);
                    if (__instance.OutOfRange(rootDeck, targDeck, rect)) why = "out of range (" + rootDeck.DistanceTo(targDeck.Cell).ToString("0.#") + " of " + __instance.EffectiveRange.ToString("0.#") + ")";
                    else why = "blocked" + Blocker(rootDeck, targDeck.Cell, caster.Map);
                }
                Log.Message("[Seafaring Fix] deck combat probe: " + caster.LabelShort + " (" + __instance.GetType().Name + ") can't hit "
                    + (targ.HasThing ? targ.Thing.LabelShort : "tile " + targDeck.Cell) + " on the same deck: " + why + ".");
            }
            catch { }
        }

        // Targeting from a deck onto the same ship found nothing valid: say what was under the mouse and which check
        // refused it (the shot itself, or the attack's or ability's own rules).
        [ThreadStatic] static bool inProbe;
        static MethodInfo underMouse;
        static readonly Dictionary<IntVec3, int> aimProbed = new Dictionary<IntVec3, int>();

        static void UnderMouse_Post(Targeter __instance, bool mustBeHittableNowIfNotMelee, LocalTargetInfo __result)
        {
            if (__result.IsValid || inProbe || !ready || __instance == null || __instance.targetingSource == null) return;
            try
            {
                Thing caster = __instance.targetingSource.Caster;
                if (caster == null || !caster.Spawned || caster.Map == null || !isVehicleMap(caster.Map)) return;
                object v = VehicleOf(caster.Map);
                Thing ship = v as Thing;
                if (ship == null || ship.Map == null) return;
                IntVec3 mouse = UI.MouseCell();
                IntVec3 onDeck = ToDeck(mouse, v);
                if (!onDeck.InBounds(caster.Map) || ToBase(onDeck, v) != mouse) return;     // not over this ship
                int now = Find.TickManager == null ? 0 : Find.TickManager.TicksGame;
                int last;
                if (aimProbed.TryGetValue(onDeck, out last) && now - last < 3600) return;
                aimProbed[onDeck] = now;
                if (aimProbed.Count > 500) aimProbed.Clear();
                inProbe = true;
                string what;
                try
                {
                    if (underMouse == null) underMouse = AccessTools.Method(typeof(Targeter), "CurrentTargetUnderMouse");
                    LocalTargetInfo raw = (LocalTargetInfo)underMouse.Invoke(__instance, new object[] { false });
                    if (!raw.IsValid) what = "nothing it may target is there (the attack's or ability's own target rules)";
                    else
                    {
                        Verb verb = __instance.targetingSource.GetVerb;
                        bool hit = verb == null || verb.CanHitTarget(raw);
                        bool valid = __instance.targetingSource.ValidateTarget(raw, false);
                        what = (raw.HasThing ? raw.Thing.LabelShort : "the tile") + " is there; can hit: " + hit + "; allowed by its own rules: " + valid;
                    }
                }
                finally { inProbe = false; }
                Log.Message("[Seafaring Fix] deck combat probe: aiming " + __instance.targetingSource.GetType().Name + " from " + caster.LabelShort
                    + " at deck tile " + onDeck + " of its own ship: " + what + ".");
            }
            catch { inProbe = false; }
        }

        static string Blocker(IntVec3 from, IntVec3 to, Map map)
        {
            foreach (IntVec3 c in GenSight.PointsOnLineOfSight(from, to))
            {
                if (c == from || c == to || !c.InBounds(map)) continue;
                if (!c.CanBeSeenOver(map))
                {
                    Building b = c.GetEdifice(map);
                    return " by " + (b != null ? b.LabelShort : "something") + " at " + c;
                }
            }
            return " (no clear line from " + from + " to " + to + ")";
        }

        static string Owners(MethodBase m)
        {
            Patches p = Harmony.GetPatchInfo(m);
            if (p == null) return "no other mods";
            var owners = new List<string>();
            foreach (Patch x in p.Postfixes) if (x.owner != "local.seafaringfix" && !owners.Contains(x.owner)) owners.Add(x.owner);
            foreach (Patch x in p.Prefixes) if (x.owner != "local.seafaringfix" && !owners.Contains(x.owner)) owners.Add(x.owner);
            return owners.Count == 0 ? "no other mods" : "hooks from " + string.Join(", ", owners.ToArray());
        }
    }

    // Inhabiting a pawn (Perspective Shift) at sea, and the "out of range" messages.
    //  - Perspective Shift shoots at the tile under the mouse, a sea-map tile. Vehicle Map Framework (VMF) reads a
    //    clicked tile through the shooter's "target map", which Perspective Shift never sets, so a stale value could
    //    make VMF read the tile on the wrong map. It is set to the sea map before Perspective Shift aims or fires.
    //  - Facing: firing and "turn towards the mouse" work out a sea-map angle; on a turned ship the pawn faced off by
    //    the ship's turn. The ship's angle is taken off (movement facing was already handled by VMF).
    //  - A VMF bug: its Perspective Shift target picker deleted every ship from the game's own list of things on the
    //    tile under the mouse (it edited the live list). It now works on a copy.
    //  - "Fire at X: out of range" (right-click menu) and "Target is out of range" (abilities) compared the pawn's own
    //    tile with the target's tile on another map's grid whenever a deck was involved, so everything read as miles
    //    away. Both now measure in sea-map coordinates, so the message gives the real reason.
    public static class InhabitAtSea
    {
        static FieldInfo avatarPawn;
        static Action<Thing, Map> setTargetMap;
        static MethodInfo fullAngle;
        static Type vehicleWithMap;
        static Func<Thing, IntVec3> posOnBase;
        static Func<Thing, CellRect> movedRect;

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                Type util = AccessTools.TypeByName("VehicleMapFramework.VehicleMapUtility");
                Type tmu = AccessTools.TypeByName("VehicleMapFramework.TargetMapUtility");
                vehicleWithMap = AccessTools.TypeByName("VehicleMapFramework.VehiclePawnWithMap");
                Type vp = AccessTools.TypeByName("Vehicles.VehiclePawn");
                if (util == null || tmu == null || vehicleWithMap == null) { notes.Add("inhabiting at sea: Vehicle Map Framework not loaded"); return; }
                MethodInfo pob = AccessTools.Method(util, "get_PositionOnBaseMap", new[] { typeof(Thing) });
                MethodInfo mor = AccessTools.Method(util, "MovedOccupiedRect", new[] { typeof(Thing) });
                MethodInfo stm = AccessTools.Method(tmu, "set_TargetMap", new[] { typeof(Thing), typeof(Map) });
                if (pob == null || mor == null || stm == null) { notes.Add("inhabiting at sea: Vehicle Map Framework changed; not fixed"); return; }
                posOnBase = (Func<Thing, IntVec3>)Delegate.CreateDelegate(typeof(Func<Thing, IntVec3>), pob);
                movedRect = (Func<Thing, CellRect>)Delegate.CreateDelegate(typeof(Func<Thing, CellRect>), mor);
                setTargetMap = (Action<Thing, Map>)Delegate.CreateDelegate(typeof(Action<Thing, Map>), stm);
                fullAngle = vp == null ? null : AccessTools.Method(util, "get_FullAngle", new[] { vp });

                // The "out of range" messages (base game, used with or without Perspective Shift).
                var msg = new HarmonyMethod(typeof(InhabitAtSea), "RangeMessage_Transpiler");
                int messages = 0;
                MethodInfo menu = AccessTools.Method(typeof(FloatMenuUtility), "GetRangedAttackAction");
                MethodInfo ability = AccessTools.Method(typeof(Verb_CastAbility), "ValidateTarget");
                if (menu != null) { h.Patch(menu, null, null, msg); messages++; }
                if (ability != null) { h.Patch(ability, null, null, msg); messages++; }

                Type avatar = AccessTools.TypeByName("PerspectiveShift.Avatar");
                if (avatar == null) { notes.Add("range messages: " + messages + " fixed; Perspective Shift not loaded"); return; }
                avatarPawn = AccessTools.Field(avatar, "pawn");
                int aim = 0, facing = 0;
                foreach (string m in new[] { "HandleFiring", "DrawReticle" })
                {
                    MethodInfo mi = AccessTools.Method(avatar, m);
                    if (mi != null) { h.Patch(mi, new HarmonyMethod(typeof(InhabitAtSea), "Aim_Prefix")); aim++; }
                }
                foreach (string m in new[] { "HandleFiring", "RotateTowardsMouse" })
                {
                    MethodInfo mi = AccessTools.Method(avatar, m);
                    if (mi != null) { h.Patch(mi, null, null, new HarmonyMethod(typeof(InhabitAtSea), "Facing_Transpiler")); facing++; }
                }
                MethodInfo rmv = AccessTools.Method(AccessTools.TypeByName("VehicleMapFramework.VMF_HarmonyPatches.Patch_Avatar_GetBestTarget"), "RemoveMapVehicles");
                bool safe = false;
                if (rmv != null) { h.Patch(rmv, new HarmonyMethod(typeof(InhabitAtSea), "RemoveVehicles_Prefix")); safe = true; }
                notes.Add("inhabiting at sea: fixed (" + aim + " aim, " + facing + " facing" + (safe ? ", ship list kept" : "") + "); range messages: " + messages + " fixed");
            }
            catch (Exception e) { Log.Error("[Seafaring Fix] could not fix inhabiting at sea: " + e); notes.Add("inhabiting at sea: FAILED"); }
        }

        static Pawn PawnOf(object avatar)
        {
            return avatarPawn == null || avatar == null ? null : avatarPawn.GetValue(avatar) as Pawn;
        }

        // The tile Perspective Shift aims at is a sea-map tile: say so.
        static void Aim_Prefix(object __instance)
        {
            try
            {
                Pawn p = PawnOf(__instance);
                if (p == null || !p.Spawned || p.Map == null) return;
                object v;
                Map sea = p.Map;
                if (Boats.TryGetVehicleOfMap(p.Map, out v))
                {
                    Thing ship = v as Thing;
                    if (ship == null || ship.Map == null) return;
                    sea = ship.Map;
                }
                setTargetMap(p, sea);
            }
            catch { }
        }

        static IEnumerable<CodeInstruction> Facing_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo from = AccessTools.Method(typeof(Rot4), "FromAngleFlat", new[] { typeof(float) });
            MethodInfo mine = AccessTools.Method(typeof(InhabitAtSea), "DeckFacing");
            int n = 0;
            foreach (CodeInstruction ci in instructions)
            {
                if ((ci.opcode == System.Reflection.Emit.OpCodes.Call || ci.opcode == System.Reflection.Emit.OpCodes.Callvirt) && ci.operand as MethodInfo == from)
                {
                    var first = new CodeInstruction(System.Reflection.Emit.OpCodes.Ldarg_0);
                    first.labels.AddRange(ci.labels);
                    first.blocks.AddRange(ci.blocks);
                    yield return first;
                    yield return new CodeInstruction(System.Reflection.Emit.OpCodes.Call, mine);
                    n++;
                    continue;
                }
                yield return ci;
            }
            if (n == 0) Log.Warning("[Seafaring Fix] Perspective Shift changed; facing on a turned ship not fixed.");
        }

        // A sea-map angle, turned into the ship's own frame when the pawn stands on a deck.
        public static Rot4 DeckFacing(float angle, object avatar)
        {
            try
            {
                Pawn p = PawnOf(avatar);
                object v;
                if (p != null && p.Spawned && fullAngle != null && Boats.TryGetVehicleOfMap(p.Map, out v))
                    angle -= (float)fullAngle.Invoke(null, new object[] { v });
            }
            catch { }
            angle %= 360f;
            if (angle < 0f) angle += 360f;
            return Rot4.FromAngleFlat(angle);
        }

        static bool RemoveVehicles_Prefix(List<Thing> list, ref List<Thing> __result)
        {
            var copy = new List<Thing>(list == null ? 0 : list.Count);
            if (list != null)
                for (int i = 0; i < list.Count; i++)
                    if (list[i] != null && !vehicleWithMap.IsInstanceOfType(list[i])) copy.Add(list[i]);
            __result = copy;
            return false;
        }

        // In the few instructions feeding each range comparison, positions become sea-map positions.
        static IEnumerable<CodeInstruction> RangeMessage_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var list = new List<CodeInstruction>(instructions);
            MethodInfo pos = AccessTools.PropertyGetter(typeof(Thing), "Position");
            MethodInfo cell = AccessTools.PropertyGetter(typeof(LocalTargetInfo), "Cell");
            MethodInfo occ = AccessTools.Method(typeof(GenAdj), "OccupiedRect", new[] { typeof(Thing) });
            MethodInfo outOfRange = AccessTools.Method(typeof(Verb), "OutOfRange");
            MethodInfo inHorDist = AccessTools.Method(typeof(IntVec3), "InHorDistOf");
            MethodInfo distSq = AccessTools.Method(typeof(IntVec3Utility), "DistanceToSquared");
            MethodInfo posB = AccessTools.Method(typeof(InhabitAtSea), "PosBase");
            MethodInfo cellB = AccessTools.Method(typeof(InhabitAtSea), "CellBase");
            MethodInfo rectB = AccessTools.Method(typeof(InhabitAtSea), "RectBase");
            int n = 0;
            for (int i = 0; i < list.Count; i++)
            {
                MethodInfo mi = list[i].operand as MethodInfo;
                if (mi == null || !(mi == outOfRange || mi == inHorDist || mi == distSq)) continue;
                for (int j = i - 1; j >= 0 && j >= i - 14; j--)
                {
                    MethodInfo mj = list[j].operand as MethodInfo;
                    if (mj == null) continue;
                    if (mj == pos) { list[j].opcode = System.Reflection.Emit.OpCodes.Call; list[j].operand = posB; n++; }
                    else if (mj == cell) { list[j].opcode = System.Reflection.Emit.OpCodes.Call; list[j].operand = cellB; n++; }
                    else if (mj == occ) { list[j].operand = rectB; n++; }
                }
            }
            if (n == 0) Log.Warning("[Seafaring Fix] a range message changed; it may still say \"out of range\" for targets on a deck.");
            return list;
        }

        public static IntVec3 PosBase(Thing t) { return t == null ? IntVec3.Invalid : posOnBase(t); }
        public static IntVec3 CellBase(ref LocalTargetInfo t) { return t.HasThing ? posOnBase(t.Thing) : t.Cell; }
        public static CellRect RectBase(Thing t) { return movedRect(t); }
    }

    // Normal water at sea, no raft-mod water. The raft mod (Map Vehicles - Ocean Expansion) painted its own copies of
    // deep water (MVO_WaterDeepPassable, MVO_WaterOceanDeepPassable) over the sea, because the game's deep water is
    // Impassable: nobody can ever be in it, so nobody could swim between boats. Its copies are standable (path cost 75)
    // and "dangerous" so idle pawns keep out. Now the game's own deep water does exactly that, on the same maps the
    // raft mod used its copies on (ocean and lake tiles, and its islands), and stays untouched everywhere else:
    //  - the path grid treats deep water there as standable, cost 75 (one transpiler on PathGrid.CalculatedCostAt);
    //  - wandering, fleeing, gathering/party/marriage spots, self-shutdown and map-gen animal spawns keep out of deep
    //    water (as the raft mod's "dangerous" flag did; on other maps deep water is impassable anyway);
    //  - the raft mod's code is pointed at the normal water (its swimming rule, islands, sea bases), its sea biomes
    //    list the normal water (Patches/NormalSea.xml), and anything that still places its water gets normal water;
    //  - raft-mod water already in a save turns into normal water when the save loads;
    //  - crew of a ship that sinks at sea swim instead of rolling to drown (the raft mod's water never drowned anyone).
    public static class NormalSea
    {
        static TerrainDef deep, ocean, mvoDeep, mvoOcean;
        static FieldInfo[] grids;
        static int converted;

        public static void Resolve()
        {
            deep = DefDatabase<TerrainDef>.GetNamedSilentFail("WaterDeep");
            ocean = DefDatabase<TerrainDef>.GetNamedSilentFail("WaterOceanDeep");
            mvoDeep = DefDatabase<TerrainDef>.GetNamedSilentFail("MVO_WaterDeepPassable");
            mvoOcean = DefDatabase<TerrainDef>.GetNamedSilentFail("MVO_WaterOceanDeepPassable");
            Rebind();
        }

        // The raft mod's code reads its water through MVO_DefOf: point those at the normal water.
        public static void Rebind()
        {
            Type t = AccessTools.TypeByName("MapVehiclesOcean.MVO_DefOf");
            if (t == null || deep == null || ocean == null) return;
            FieldInfo a = AccessTools.Field(t, "MVO_WaterDeepPassable"), b = AccessTools.Field(t, "MVO_WaterOceanDeepPassable");
            if (a != null) a.SetValue(null, deep);
            if (b != null) b.SetValue(null, ocean);
        }

        public static bool IsDeep(BuildableDef d) { return d != null && (d == deep || d == ocean); }

        // Ocean and lake tiles, and the raft mod's islands: where it used its own water.
        public static bool IsSeaMap(Map map)
        {
            if (map == null) return false;
            bool sea = SeaMapUncached(map);
            bool first;
            lock (told) first = told.Add(map.uniqueID);
            if (first)
            {
                Log.Message("[Seafaring Fix] map " + map.uniqueID + " (" + (map.generatorDef == null ? "?" : map.generatorDef.defName) + "): deep water " + (sea ? "swimmable" : "stays impassable") + ".");
            }
            return sea;
        }

        static readonly HashSet<int> told = new HashSet<int>();

        static bool SeaMapUncached(Map map)
        {
            try
            {
                // The raft mod's sea maps (also its sea sites and ambushes), and Ocean Overhaul's sea-battle maps, whatever
                // tile they sit on.
                if (map.generatorDef != null && (map.generatorDef.defName == "MVO_MapGeneratorSea" || map.generatorDef.defName == "OV_OpenSea")) return true;
                RimWorld.Planet.Tile t = map.TileInfo;
                if (t == null) return false;
                if (t.WaterCovered) return true;
                IList<TileMutatorDef> muts = t.Mutators;
                if (muts != null)
                    for (int i = 0; i < muts.Count; i++)
                        if (muts[i] != null && muts[i].Worker != null && muts[i].Worker.GetType().Name == "TileMutatorWorker_Island") return true;
            }
            catch { }
            return false;
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                h.Patch(AccessTools.Method(typeof(PathGrid), "CalculatedCostAt"), null, null, new HarmonyMethod(typeof(NormalSea), "CostAt_Transpiler"));
                int idle = 0;
                var targets = new List<MethodBase>();
                AddIdle(targets, typeof(RCellFinder), "CanWanderToCell");
                AddIdle(targets, typeof(RCellFinder), "CanSelfShutdown");
                AddIdle(targets, typeof(CellFinderLoose), "CanFleeToLocation");
                AddIdle(targets, typeof(GatheringsUtility), "ValidateGatheringSpot");
                AddIdle(targets, typeof(MarriageSpotUtility), "IsValidMarriageSpotFor");
                AddClosures(targets, typeof(CellFinderLoose), "GetFleeDestToolUser");
                AddClosures(targets, typeof(RCellFinder), "RandomAnimalSpawnCell_MapGen");
                foreach (MethodBase m in targets)
                {
                    try { h.Patch(m, null, null, new HarmonyMethod(typeof(NormalSea), "Idle_Transpiler")); idle++; }
                    catch (Exception e) { Log.Warning("[Seafaring Fix] could not keep idle pawns out of the sea in " + m.Name + ": " + e.Message); }
                }
                var swap = new HarmonyMethod(typeof(NormalSea), "SetTerrain_Prefix");
                swap.priority = Priority.First;
                int placing = 0;
                foreach (string n in new[] { "SetTerrain", "SetUnderTerrain", "SetTempTerrain", "SetFoundation" })
                    if (Try(h, AccessTools.Method(typeof(TerrainGrid), n, new[] { typeof(IntVec3), typeof(TerrainDef) }), swap, null, "placing water")) placing++;
                bool saves = Try(h, AccessTools.Method(typeof(TerrainGrid), "ExposeData"), null, new HarmonyMethod(typeof(NormalSea), "Expose_Post"), "converting saves");
                Try(h, AccessTools.Method(typeof(DefOfHelper), "RebindAllDefOfs"), null, new HarmonyMethod(typeof(NormalSea), "Rebind_Post"), "def rebinding");
                MethodInfo drown = AccessTools.Method(AccessTools.TypeByName("Vehicles.HealthHelper"), "AttemptToDrown");
                bool swim = drown != null && Try(h, drown, new HarmonyMethod(typeof(NormalSea), "Drown_Prefix"), null, "sinking crews");
                notes.Add("normal water at sea: on (" + idle + " idle checks, " + placing + " placers" + (saves ? ", saves converted" : "") + (swim ? ", sinking crews swim" : "") + ")");
            }
            catch (Exception e) { Log.Error("[Seafaring Fix] could not switch to normal water: " + e); notes.Add("normal water at sea: FAILED"); }
        }

        static bool Try(Harmony h, MethodBase m, HarmonyMethod pre, HarmonyMethod post, string what)
        {
            if (m == null) { Log.Warning("[Seafaring Fix] normal water: " + what + " not found; skipped."); return false; }
            try { h.Patch(m, pre, post); return true; }
            catch (Exception e) { Log.Warning("[Seafaring Fix] normal water: could not patch " + what + ": " + e.Message); return false; }
        }

        static void AddIdle(List<MethodBase> list, Type t, string name)
        {
            foreach (MethodInfo m in AccessTools.GetDeclaredMethods(t)) if (m.Name == name) list.Add(m);
        }

        static void AddClosures(List<MethodBase> list, Type t, string name)
        {
            foreach (Type nested in t.GetNestedTypes(BindingFlags.NonPublic | BindingFlags.Public))
                foreach (MethodInfo m in AccessTools.GetDeclaredMethods(nested))
                    if (m.Name.Contains("<" + name + ">")) list.Add(m);
        }

        // The terrain's passability and path cost (the first two reads in CalculatedCostAt, both of the terrain) go
        // through SeaPassability / SeaPathCost with the grid's map.
        static IEnumerable<CodeInstruction> CostAt_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            FieldInfo pass = AccessTools.Field(typeof(BuildableDef), "passability");
            FieldInfo cost = AccessTools.Field(typeof(BuildableDef), "pathCost");
            FieldInfo mapF = AccessTools.Field(typeof(PathGrid), "map");
            MethodInfo seaPass = AccessTools.Method(typeof(NormalSea), "SeaPassability");
            MethodInfo seaCost = AccessTools.Method(typeof(NormalSea), "SeaPathCost");
            bool donePass = false, doneCost = false;
            foreach (CodeInstruction ci in instructions)
            {
                FieldInfo f = ci.opcode == System.Reflection.Emit.OpCodes.Ldfld ? ci.operand as FieldInfo : null;
                if (f != null && ((!donePass && f == pass) || (!doneCost && f == cost)))
                {
                    var first = new CodeInstruction(System.Reflection.Emit.OpCodes.Ldarg_0);
                    first.labels.AddRange(ci.labels);
                    first.blocks.AddRange(ci.blocks);
                    yield return first;
                    yield return new CodeInstruction(System.Reflection.Emit.OpCodes.Ldfld, mapF);
                    yield return new CodeInstruction(System.Reflection.Emit.OpCodes.Call, f == pass ? seaPass : seaCost);
                    if (f == pass) donePass = true; else doneCost = true;
                    continue;
                }
                yield return ci;
            }
            if (!donePass || !doneCost) Log.Warning("[Seafaring Fix] the game's path costs changed; deep water at sea may stay impassable.");
        }

        public static Traversability SeaPassability(BuildableDef def, Map map)
        {
            Traversability p = def.passability;
            if (p == Traversability.Impassable && IsDeep(def) && IsSeaMap(map)) return Traversability.Standable;
            return p;
        }

        public static int SeaPathCost(BuildableDef def, Map map)
        {
            if (IsDeep(def) && IsSeaMap(map)) return 75;
            return def.pathCost;
        }

        static IEnumerable<CodeInstruction> Idle_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            FieldInfo dangerous = AccessTools.Field(typeof(TerrainDef), "dangerous");
            MethodInfo check = AccessTools.Method(typeof(NormalSea), "DangerousIdle");
            foreach (CodeInstruction ci in instructions)
            {
                if (ci.opcode == System.Reflection.Emit.OpCodes.Ldfld && ci.operand as FieldInfo == dangerous)
                {
                    ci.opcode = System.Reflection.Emit.OpCodes.Call;
                    ci.operand = check;
                }
                yield return ci;
            }
        }

        public static bool DangerousIdle(TerrainDef t)
        {
            return t != null && (t.dangerous || IsDeep(t));
        }

        static void SetTerrain_Prefix(ref TerrainDef newTerr)
        {
            if (newTerr == null) return;
            if (newTerr == mvoDeep && deep != null) newTerr = deep;
            else if (newTerr == mvoOcean && ocean != null) newTerr = ocean;
        }

        static void Expose_Post(TerrainGrid __instance)
        {
            if (Scribe.mode != LoadSaveMode.LoadingVars || (mvoDeep == null && mvoOcean == null)) return;
            try
            {
                if (grids == null)
                {
                    var list = new List<FieldInfo>();
                    foreach (FieldInfo f in typeof(TerrainGrid).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                        if (f.FieldType == typeof(TerrainDef[])) list.Add(f);
                    grids = list.ToArray();
                }
                int n = 0;
                foreach (FieldInfo f in grids)
                {
                    TerrainDef[] g = f.GetValue(__instance) as TerrainDef[];
                    if (g == null) continue;
                    for (int i = 0; i < g.Length; i++)
                    {
                        if (g[i] == null) continue;
                        if (g[i] == mvoDeep && deep != null) { g[i] = deep; n++; }
                        else if (g[i] == mvoOcean && ocean != null) { g[i] = ocean; n++; }
                    }
                }
                if (n > 0)
                {
                    converted += n;
                    Log.Message("[Seafaring Fix] turned " + n + " tiles of raft-mod water into normal deep water.");
                }
            }
            catch (Exception e) { Log.Warning("[Seafaring Fix] could not convert raft-mod water in this save: " + e.Message); }
        }

        static void Rebind_Post() { Rebind(); }

        // A ship sinking at sea: its crew swim (as on the raft mod's water) instead of rolling to drown.
        static bool Drown_Prefix(Pawn __0, ref bool __result)
        {
            try
            {
                if (__0 == null) return true;
                Map m = __0.MapHeld;
                object v;
                if (m != null && Boats.TryGetVehicleOfMap(m, out v))
                {
                    Thing ship = v as Thing;
                    m = ship == null ? null : ship.MapHeld;
                }
                if (!IsSeaMap(m)) return true;
                __result = false;
                return false;
            }
            catch { return true; }
        }
    }

    // Underwater at sea, and the shallow-water stoop.
    //  - Deep water at sea counts as underwater for Ocean Overhaul's drowning: its own drowning hediff builds at its
    //    own rate, 0.02 x (1 - water breathing) per check, so dive suits and rebreathers (water breathing) protect as
    //    they do on the seabed. Ocean Overhaul only does this on seabed maps; here it's done for pawns in deep water
    //    on sea maps. Pawns wearing the raft mod's Float stay at the surface: never underwater, never drowning.
    //    Sea creatures (the raft mod's aquatic animals) are left alone.
    //  - RimWorld: Waves makes pawns in sea water more than 4.5 tiles from shore count as swimming (they sink to the
    //    head). It only knows the ocean by name ("WaterOceanDeep"/"WaterOceanShallow"), so with the raft mod's water
    //    the deep sea read as land and its shallows as open sea. Since the switch to normal water it saw the real
    //    shoreline and the shallow-water stoop vanished. On sea maps, deep ocean reads as it did before.
    public static class SeaDepths
    {
        static Func<Pawn, float> waterBreathing;
        static Func<float, float, float> drowningDelta;
        static MethodInfo mediumOf;
        static PropertyInfo activeOnMap;
        static ThingDef floatDef;
        static Type aquatic;
        static FieldInfo shoreMap;
        [ThreadStatic] static Map shoreBuilding;

        public static void Patch(Harmony h, List<string> notes)
        {
            var parts = new List<string>();
            try
            {
                Type giver = AccessTools.TypeByName("Mermaid.HediffGiver_AC_Drowning");
                MethodInfo wb = AccessTools.Method(AccessTools.TypeByName("Mermaid.SpeciesProfile"), "WaterBreathing", new[] { typeof(Pawn) });
                MethodInfo dd = AccessTools.Method(AccessTools.TypeByName("Mermaid.Model.Exposure"), "DrowningDelta", new[] { typeof(float), typeof(float) });
                Type sm = AccessTools.TypeByName("Mermaid.SpeciesMedium");
                mediumOf = sm == null ? null : AccessTools.Method(sm, "Of", new[] { typeof(Map) });
                Type comp = AccessTools.TypeByName("Mermaid.MapComponent_AC_Medium");
                activeOnMap = comp == null ? null : AccessTools.Property(comp, "ActiveOnMap");
                aquatic = AccessTools.TypeByName("MapVehiclesOcean.AquaticCreature");
                MethodInfo tick = giver == null ? null : AccessTools.Method(giver, "OnIntervalPassed");
                if (tick != null && wb != null && dd != null && mediumOf != null && activeOnMap != null)
                {
                    waterBreathing = (Func<Pawn, float>)Delegate.CreateDelegate(typeof(Func<Pawn, float>), wb);
                    drowningDelta = (Func<float, float, float>)Delegate.CreateDelegate(typeof(Func<float, float, float>), dd);
                    h.Patch(tick, new HarmonyMethod(typeof(SeaDepths), "Drowning_Prefix"));
                    parts.Add("underwater at sea");
                }
                else parts.Add("underwater: Ocean Overhaul not loaded");

                // Waves is left exactly as it is: it sees the real ocean (waves, swimming in deep water and in open
                // shallows far from land). An earlier version made it read deep ocean as land, which killed its waves.
            }
            catch (Exception e) { Log.Error("[Seafaring Fix] could not set up sea depths: " + e); parts.Add("sea depths FAILED"); }
            notes.Add("sea depths: " + string.Join(", ", parts.ToArray()));
        }

        public static bool Floating(Pawn p)
        {
            if (floatDef == null) floatDef = DefDatabase<ThingDef>.GetNamedSilentFail("MVO_Apparel_Float");
            if (floatDef == null || p.apparel == null) return false;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++) if (worn[i].def == floatDef) return true;
            return false;
        }

        // In deep water on a sea map, not flying, not floating, not a sea creature or vehicle.
        public static bool Underwater(Pawn p)
        {
            if (p == null || !p.Spawned || p.Map == null || p.Flying || p.Dead) return false;
            TerrainDef t = p.Position.GetTerrain(p.Map);
            if (!NormalSea.IsDeep(t) || !NormalSea.IsSeaMap(p.Map)) return false;
            if (SeaCreature(p)) return false;
            if (p.GetType().Name.Contains("Vehicle")) return false;
            return !Floating(p);
        }

        // Sea creatures live there: the raft mod's aquatic animals (marked on the PawnKindDef), Ocean Floor's sea life
        // (Depths extensions on the kind or race) and Ocean Overhaul's (its swim-height comp on the race).
        static readonly Dictionary<ushort, bool> seaKinds = new Dictionary<ushort, bool>();
        static bool SeaCreature(Pawn p)
        {
            if (p.kindDef == null || p.RaceProps == null || p.RaceProps.Humanlike) return false;
            bool r;
            if (seaKinds.TryGetValue(p.kindDef.shortHash, out r)) return r;
            r = (aquatic != null && (HasExt(p.kindDef.modExtensions, aquatic) || HasExt(p.def.modExtensions, aquatic)))
                || ExtNamed(p.kindDef.modExtensions, "Depths.") || ExtNamed(p.def.modExtensions, "Depths.SwimStyle");
            if (!r && p.def.comps != null)
                foreach (CompProperties cp in p.def.comps) if (cp.GetType().Name.Contains("SwimHeight")) { r = true; break; }
            seaKinds[p.kindDef.shortHash] = r;
            return r;
        }

        static bool ExtNamed(List<DefModExtension> exts, string prefix)
        {
            if (exts == null) return false;
            for (int i = 0; i < exts.Count; i++) if (exts[i] != null && exts[i].GetType().FullName.StartsWith(prefix)) return true;
            return false;
        }

        static bool HasExt(List<DefModExtension> exts, Type ext)
        {
            if (exts == null) return false;
            for (int i = 0; i < exts.Count; i++) if (ext.IsInstanceOfType(exts[i])) return true;
            return false;
        }

        static void Drowning_Prefix(HediffGiver __instance, Pawn pawn)
        {
            try
            {
                if (!Underwater(pawn)) return;
                object medium = mediumOf.Invoke(null, new object[] { pawn.Map });
                if (medium != null && (bool)activeOnMap.GetValue(medium, null)) return;      // Ocean Overhaul handles its own maps
                float delta = drowningDelta(1f, waterBreathing(pawn));
                if (delta > 0f && __instance.hediff != null) HealthUtility.AdjustSeverity(pawn, __instance.hediff, delta);
            }
            catch { }
        }

        static void Look_Prefix(object __instance)
        {
            try { shoreBuilding = shoreMap.GetValue(__instance) as Map; } catch { shoreBuilding = null; }
        }

        static void Look_Finalizer() { shoreBuilding = null; }

        static void Classify_Post(TerrainDef terrain, ref byte __result)
        {
            if (__result != 0 && terrain != null && terrain.defName == "WaterOceanDeep" && shoreBuilding != null && NormalSea.IsSeaMap(shoreBuilding))
                __result = 0;
        }
    }

    [StaticConstructorOnStartup]
    public static class NormalSeaStartup
    {
        static NormalSeaStartup() { NormalSea.Resolve(); }
    }

    // Everyone can swim. The raft mod's deep water ("deep ocean water", "deep water") is marked dangerous, and only a
    // pawn wearing its Float could move through it: everyone else had no way between a deck and the sea, so nobody got
    // on or off and raiders could never board. Now that water counts as safe for MOVING (orders, pathing, crossing
    // between a boat and the sea, for colonists and raiders alike), and stays dangerous for idle behaviour (wandering,
    // fleeing, gathering spots), so nobody drifts into the sea on their own.
    public static class OpenSea
    {
        static readonly HashSet<string> SeaWater = new HashSet<string> { "MVO_WaterDeepPassable", "MVO_WaterOceanDeepPassable" };

        // Replaces "terrain.dangerous" in movement code.
        public static bool DangerousToMove(TerrainDef t)
        {
            return t != null && t.dangerous && !SeaWater.Contains(t.defName);
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            var targets = new List<MethodBase>();
            Add(targets, "VehicleMapFramework.CrossMapReachabilityUtility", "CellCheck");                 // stepping between a deck and the sea
            Add(targets, "VehicleMapFramework.CrossMapRCellFinder", "IsGoodDestination");                 // ordering someone across
            Add(targets, "VehicleMapFramework.CrossMapRegionProcessorClosestThingReachable", "CanDescendToSafeTerrain");
            Type toils = AccessTools.TypeByName("VehicleMapFramework.ToilsAcrossMaps");                  // walking from one map to the other
            if (toils != null)
                foreach (Type nested in toils.GetNestedTypes(BindingFlags.NonPublic | BindingFlags.Public))
                    foreach (MethodInfo m in AccessTools.GetDeclaredMethods(nested))
                        if (m.Name.Contains("GotoTargetMap")) targets.Add(m);
            Add(targets, "RimWorld.RCellFinder", "IsGoodDestination");                                     // ordering someone into the water
            Add(targets, "Verse.PersistentDangerSource", "ComputeAll");                                     // pathing around dangerous cells
            Add(targets, "Verse.PersistentDangerSource", "UpdateIncrementally");
            int ok = 0;
            foreach (MethodBase m in targets)
            {
                try { h.Patch(m, null, null, new HarmonyMethod(typeof(OpenSea), "Danger_Transpiler")); ok++; }
                catch (Exception e) { Log.Warning("[Seafaring Fix] could not open the sea in " + m.DeclaringType.Name + "." + m.Name + ": " + e.Message); }
            }
            notes.Add("open sea: " + ok + " movement checks");
        }

        static void Add(List<MethodBase> list, string type, string method)
        {
            Type t = AccessTools.TypeByName(type);
            if (t == null) return;
            foreach (MethodInfo m in AccessTools.GetDeclaredMethods(t))
                if (m.Name == method) list.Add(m);
        }

        static IEnumerable<CodeInstruction> Danger_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            FieldInfo dangerous = AccessTools.Field(typeof(TerrainDef), "dangerous");
            MethodInfo check = AccessTools.Method(typeof(OpenSea), "DangerousToMove");
            foreach (CodeInstruction ci in instructions)
            {
                if (ci.opcode == System.Reflection.Emit.OpCodes.Ldfld && ci.operand as FieldInfo == dangerous)
                {
                    ci.opcode = System.Reflection.Emit.OpCodes.Call;
                    ci.operand = check;
                }
                yield return ci;
            }
        }
    }

    // Punching over the hull. The melee toil always asks the pather to walk to its target first, and Vehicle Map
    // Framework turned every walk to a thing on another map into "climb off, then walk", even when the target was
    // already within reach across the hull. Now, when the pawn can already touch it (deck to water, deck to deck),
    // the walk counts as done right where the pawn stands, and the hit follows on the next tick.
    public static class HullReach
    {
        static FieldInfo destF, peModeF;

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo sp = AccessTools.Method(typeof(Pawn_PathFollower), "StartPath", new[] { typeof(LocalTargetInfo), typeof(PathEndMode) });
                destF = AccessTools.Field(typeof(Pawn_PathFollower), "destination");
                peModeF = AccessTools.Field(typeof(Pawn_PathFollower), "peMode");
                if (sp == null || destF == null || peModeF == null) { notes.Add("melee over the hull: game changed; not fixed"); return; }
                var pre = new HarmonyMethod(typeof(HullReach), "StartPath_Prefix");
                pre.priority = Priority.First;
                h.Patch(sp, pre);
                notes.Add("melee over the hull: fixed");
            }
            catch (Exception e) { Log.Error("[Seafaring Fix] could not fix melee over the hull: " + e); notes.Add("melee over the hull: FAILED"); }
        }

        static bool StartPath_Prefix(Pawn_PathFollower __instance, LocalTargetInfo dest, PathEndMode peMode, Pawn ___pawn)
        {
            try
            {
                if (peMode != PathEndMode.Touch && peMode != PathEndMode.ClosestTouch) return true;
                if (!dest.HasThing) return true;
                Thing t = dest.Thing;
                Pawn p = ___pawn;
                if (p == null || !p.Spawned || t == null || !t.Spawned || t.Map == p.Map) return true;
                if (!Boats.IsDeckMap(p.Map) && !Boats.IsDeckMap(t.Map)) return true;
                if (!ReachabilityImmediate.CanReachImmediate(p.Position, dest, p.Map, peMode, p)) return true;
                __instance.StopDead();
                destF.SetValue(__instance, dest);
                peModeF.SetValue(__instance, peMode);
                return false;
            }
            catch { return true; }
        }
    }

    // A ship's hull is solid. Swimmers used to path straight through the cells under a raft or ship as if it were a
    // slow patch of water; now those water cells are impassable on the sea map (for walkers and swimmers, not fliers),
    // so a pawn either goes around or gets on board. The cells follow the ship as it sails (checked every half second).
    // The framework's boarding cell is always the first cell outside this same rectangle, so boarding is unaffected.
    public static class HullBlocks
    {
        static MethodInfo allOn, vehicleRect, notifyWalk;
        static readonly Dictionary<Map, List<CellRect>> rects = new Dictionary<Map, List<CellRect>>();
        static bool warned;

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                Type cache = AccessTools.TypeByName("VehicleMapFramework.VehiclePawnWithMapCache");
                Type ext = AccessTools.TypeByName("Vehicles.Ext_Vehicles");
                Type vp = AccessTools.TypeByName("Vehicles.VehiclePawn");
                if (cache == null || ext == null || vp == null) { notes.Add("solid hulls: Vehicle Map Framework not loaded"); return; }
                allOn = AccessTools.Method(cache, "AllVehiclesOn", new[] { typeof(Map) });
                vehicleRect = AccessTools.Method(ext, "VehicleRect", new[] { vp, typeof(bool) });
                notifyWalk = AccessTools.Method(typeof(RegionDirtyer), "Notify_WalkabilityChanged");
                MethodInfo cost = AccessTools.Method(typeof(PathGrid), "CalculatedCostAt");
                MethodInfo tick = AccessTools.Method(typeof(Map), "MapPreTick");
                if (allOn == null || vehicleRect == null || notifyWalk == null || cost == null || tick == null)
                { notes.Add("solid hulls: a mod changed; not fixed"); return; }
                var post = new HarmonyMethod(typeof(HullBlocks), "Cost_Post");
                post.priority = Priority.Last;        // after swimming mods set the water's cost
                h.Patch(cost, null, post);
                h.Patch(tick, null, new HarmonyMethod(typeof(HullBlocks), "Tick_Post"));
                notes.Add("solid hulls: fixed");
            }
            catch (Exception e) { Log.Error("[Seafaring Fix] could not make hulls solid: " + e); notes.Add("solid hulls: FAILED"); }
        }

        static void Cost_Post(IntVec3 c, ref int __result, Map ___map, PathGridDef ___def)
        {
            if (__result >= PathGrid.ImpassableCost || rects.Count == 0 || ___map == null) return;
            if (___def != null && ___def.flying) return;
            List<CellRect> list;
            if (!rects.TryGetValue(___map, out list)) return;
            for (int i = 0; i < list.Count; i++)
            {
                if (!list[i].Contains(c)) continue;
                TerrainDef ter = ___map.terrainGrid == null ? null : ___map.terrainGrid.TerrainAt(c);
                if (ter != null && ter.IsWater) __result = PathGrid.ImpassableCost;
                return;
            }
        }

        static void Tick_Post(Map __instance)
        {
            if (Find.TickManager == null || Find.TickManager.TicksGame % 30 != 0) return;
            try { Update(__instance); }
            catch (Exception e)
            {
                if (!warned) { warned = true; Log.Warning("[Seafaring Fix] solid hulls not updated: " + e.Message); }
            }
        }

        static void Update(Map map)
        {
            if (map == null || Boats.IsDeckMap(map)) return;
            var now = new List<CellRect>();
            IList vs = allOn.Invoke(null, new object[] { map }) as IList;
            if (vs != null)
                foreach (object v in vs)
                {
                    Thing t = v as Thing;
                    if (t == null || !t.Spawned || t.Map != map) continue;
                    now.Add(((CellRect)vehicleRect.Invoke(null, new object[] { v, false })).ClipInsideMap(map));
                }
            List<CellRect> old;
            rects.TryGetValue(map, out old);
            if (old == null && now.Count == 0) return;
            if (old != null && old.Count == now.Count)
            {
                bool same = true;
                for (int i = 0; i < now.Count && same; i++) same = old[i].Equals(now[i]);
                if (same) return;
            }
            var before = new HashSet<IntVec3>();
            if (old != null) foreach (CellRect r in old) foreach (IntVec3 c in r) before.Add(c);
            var after = new HashSet<IntVec3>();
            foreach (CellRect r in now) foreach (IntVec3 c in r) after.Add(c);
            if (now.Count == 0) rects.Remove(map); else rects[map] = now;
            var changed = new HashSet<IntVec3>(before);
            changed.SymmetricExceptWith(after);
            foreach (IntVec3 c in changed)
            {
                if (!c.InBounds(map)) continue;
                bool was = map.pathing.Normal.pathGrid.WalkableFast(c);
                map.pathing.RecalculatePerceivedPathCostAt(c);
                bool isNow = map.pathing.Normal.pathGrid.WalkableFast(c);
                if (was != isNow) notifyWalk.Invoke(map.regionDirtyer, new object[] { c, isNow });
            }
        }
    }

    // Getting on and off is instant. Vehicle Map Framework slid the pawn across the boarding spot over many ticks with
    // its facing locked sideways; now the crossing happens at once and the pawn keeps facing where it was going.
    public static class InstantBoarding
    {
        static FieldInfo drawOffset;

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                Type toils = AccessTools.TypeByName("VehicleMapFramework.ToilsAcrossMaps");
                Type bodyOffset = AccessTools.TypeByName("VehicleMapFramework.JobDriverBodyOffset");
                MethodInfo anim = toils == null ? null : AccessTools.Method(toils, "TraverseAnimationToil");
                if (anim == null) { notes.Add("instant boarding: Vehicle Map Framework not loaded"); return; }
                if (bodyOffset != null) drawOffset = AccessTools.Field(bodyOffset, "drawOffset");
                var pre = new HarmonyMethod(typeof(InstantBoarding), "Anim_Prefix");
                pre.priority = Priority.First;
                h.Patch(anim, pre);
                notes.Add("instant boarding: fixed");
            }
            catch (Exception e) { Log.Error("[Seafaring Fix] could not make boarding instant: " + e); notes.Add("instant boarding: FAILED"); }
        }

        static int traced;

        static bool Anim_Prefix(object driver, ref Toil __result)
        {
            Toil toil = ToilMaker.MakeToil("SeafaringFix_InstantCrossing");
            object d = driver;
            // Evidence for the first few crossings: where the pawn is and whether the game sees it as swimming.
            JobDriver jd = driver as JobDriver;
            if (traced < 4 && jd != null && jd.pawn != null && jd.pawn.Spawned)
            {
                traced++;
                Pawn p = jd.pawn;
                TerrainDef t = p.Position.GetTerrain(p.Map);
                Log.Message("[Seafaring Fix] boarding trace " + traced + ": " + p.LabelShort + " at " + p.Position + " on " + (Boats.IsDeckMap(p.Map) ? "deck" : "sea map")
                    + ", terrain " + (t == null ? "?" : t.defName) + ", swimming " + p.Swimming + " (job says " + (p.CurJob != null && p.CurJob.swimming) + "), drawn as swimmer " + Swimming.Look(p)
                    + ", job " + (p.CurJobDef == null ? "none" : p.CurJobDef.defName) + ", target " + (p.CurJob == null ? "?" : p.CurJob.targetA.ToString()));
            }
            toil.initAction = delegate
            {
                if (drawOffset != null && d != null && drawOffset.DeclaringType.IsInstanceOfType(d)) drawOffset.SetValue(d, Vector3.zero);
            };
            toil.defaultCompleteMode = ToilCompleteMode.Instant;
            __result = toil;
            return false;
        }
    }

    public static class Boats
    {
        static bool resolved;
        static MethodInfo isVehicleMapOf;   // VehicleMapFramework.VehicleMapUtility.IsVehicleMapOf(Map, out VehiclePawnWithMap)
        static Type vehiclePawn;            // Vehicles.VehiclePawn
        static PropertyInfo vehicleDef;     // VehiclePawn.VehicleDef
        static FieldInfo vehicleType;       // VehicleDef.type (Sea / Land / Air / Universal)
        static MethodInfo resetSailing;     // VanillaVehiclesExpanded.StaticCollectionsClass.AddOrSetColonistToSeaVehicleList(Pawn, int)

        static void Resolve()
        {
            if (resolved) return;
            resolved = true;
            Type util = AccessTools.TypeByName("VehicleMapFramework.VehicleMapUtility");
            if (util != null) isVehicleMapOf = AccessTools.Method(util, "IsVehicleMapOf");
            vehiclePawn = AccessTools.TypeByName("Vehicles.VehiclePawn");
            if (vehiclePawn != null) vehicleDef = AccessTools.Property(vehiclePawn, "VehicleDef");
            Type vdef = AccessTools.TypeByName("Vehicles.VehicleDef");
            if (vdef != null) vehicleType = AccessTools.Field(vdef, "type");
            Type vve = AccessTools.TypeByName("VanillaVehiclesExpanded.StaticCollectionsClass");
            if (vve != null) resetSailing = AccessTools.Method(vve, "AddOrSetColonistToSeaVehicleList");
        }

        public static bool IsSeaVehicle(object vehicle)
        {
            Resolve();
            try { return IsSea(vehicle); } catch { return false; }
        }

        // The vehicle (VehiclePawnWithMap) whose deck this map is.
        public static bool TryGetVehicleOfMap(Map m, out object vehicle)
        {
            vehicle = null;
            if (m == null) return false;
            Resolve();
            if (isVehicleMapOf == null) return false;
            try
            {
                var args = new object[] { m, null };
                if (!(bool)isVehicleMapOf.Invoke(null, args)) return false;
                vehicle = args[1];
                return vehicle != null;
            }
            catch { return false; }
        }

        // Any vehicle's deck map (sea or not).
        public static bool IsDeckMap(Map m)
        {
            if (m == null) return false;
            Resolve();
            if (isVehicleMapOf == null) return false;
            try { return (bool)isVehicleMapOf.Invoke(null, new object[] { m, null }); }
            catch { return false; }
        }

        // Standing on a sea vehicle's deck map, or sitting in a sea vehicle.
        public static bool OnBoat(Pawn p)
        {
            if (p == null || p.Dead) return false;
            Resolve();
            try
            {
                if (p.Spawned && isVehicleMapOf != null)
                {
                    var args = new object[] { p.Map, null };
                    if ((bool)isVehicleMapOf.Invoke(null, args) && IsSea(args[1])) return true;
                }
                if (vehiclePawn != null)
                {
                    IThingHolder holder = p.ParentHolder;
                    for (int i = 0; holder != null && i < 6; i++, holder = holder.ParentHolder)
                        if (vehiclePawn.IsInstanceOfType(holder)) return IsSea(holder);
                }
            }
            catch { }
            return false;
        }

        static bool IsSea(object vehicle)
        {
            if (vehicle == null || vehicleDef == null || vehicleType == null) return false;
            object def = vehicleDef.GetValue(vehicle, null);
            object type = def == null ? null : vehicleType.GetValue(def);
            return type != null && type.ToString() == "Sea";
        }

        public static void ResetSailingClock(Pawn p)
        {
            if (resetSailing == null) return;
            try { resetSailing.Invoke(null, new object[] { p, 0 }); } catch { }
        }
    }
}
