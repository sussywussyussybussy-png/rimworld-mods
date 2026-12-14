// Ships' decks (Vehicle Map Framework: each deck is its own small map drawn over the sea) as one space with the sea
// around them: which map a click really lands on, positions converted between a deck and the sea, and every map
// that overlaps a spot. Used by Hammerfall (its leap, swing and whirl work from deck to sea, sea to deck and deck
// to deck) and by the cross-map skip below. Everything is found by name; without the framework it all reduces to
// the single map the pawn is on.
//
// Also here: skips and teleports (every ability built on the vanilla teleport effect: Skip, the Anomaly and modded
// teleports that reuse it) now move their target to the map that was clicked - a ship's deck from the sea, or the
// sea from a deck - instead of setting a position on the target's own map.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class Decks
    {
        static bool tried, ready;
        static Type vehType;
        static MethodInfo isVehMapOf, toBase, toDeck, toBaseV, toDeckV, tryTargetMap;
        static PropertyInfo vehMapP;

        static void Init()
        {
            if (tried) return;
            tried = true;
            try
            {
                Type util = AccessTools.TypeByName("VehicleMapFramework.VehicleMapUtility");
                Type tmu = AccessTools.TypeByName("VehicleMapFramework.TargetMapUtility");
                vehType = AccessTools.TypeByName("VehicleMapFramework.VehiclePawnWithMap");
                if (util == null || vehType == null) return;
                isVehMapOf = AccessTools.Method(util, "IsVehicleMapOf", new[] { typeof(Map), vehType.MakeByRefType() });
                toBase = AccessTools.Method(util, "ToBaseMapCoord", new[] { typeof(IntVec3), vehType });
                toDeck = AccessTools.Method(util, "ToVehicleMapCoord", new[] { typeof(IntVec3), vehType });
                // The precise versions: a position, with the ship's drawing offset and rotation (the cell versions can be a tile off).
                toBaseV = AccessTools.Method(util, "ToBaseMapCoord", new[] { typeof(Vector3), vehType });
                toDeckV = AccessTools.Method(util, "ToVehicleMapCoord", new[] { typeof(Vector3), vehType });
                vehMapP = AccessTools.Property(vehType, "VehicleMap");
                if (tmu != null) tryTargetMap = AccessTools.Method(tmu, "TryGetTargetMap", new[] { typeof(Thing), typeof(Map).MakeByRefType() });
                ready = isVehMapOf != null && toBase != null && toDeck != null && vehMapP != null;
            }
            catch (Exception e) { Log.Warning("[Open Seas] ship decks not understood: " + e.Message); }
        }

        public static bool Ready { get { Init(); return ready; } }
        public static bool IsDeck(Map m) { return Ready && Sea.IsDeckMap(m); }

        public static Pawn ShipOf(Map deck)
        {
            if (!IsDeck(deck)) return null;
            try { object[] a = { deck, null }; return (bool)isVehMapOf.Invoke(null, a) ? a[1] as Pawn : null; } catch { return null; }
        }

        // Where the ship's deck actually is on its map: the whole map, unless As Above, So Below has stacked the deck
        // map into levels - then only its surface level is the ship, and the rest is nowhere anyone can walk to.
        public static CellRect Area(Map deck) { return Bands.SeaRect(deck); }
        public static IntVec3 Mid(Map deck) { return Area(deck).CenterCell; }
        public static IEnumerable<IntVec3> Cells(Map deck) { return Area(deck).Cells; }
        public static bool On(Map deck, IntVec3 c) { return Area(deck).Contains(c); }

        // A cell of the hull itself: on the deck's map and not the framework's empty space round the hull
        // (VMF_ImpassableFloor). A deck map is a rectangle; a ship, above all one turned on the sea, covers only part
        // of it, and the rest is open sea to look at.
        public static bool OnHull(Map deck, IntVec3 c)
        {
            if (deck == null || !c.IsValid || !c.InBounds(deck) || !On(deck, c)) return false;
            TerrainDef td = deck.terrainGrid.TerrainAt(c);
            return td != null && td.defName != "VMF_ImpassableFloor";
        }

        // Anything left on a stacked deck's other levels (fitted there, spawned there, fell there) is brought back
        // onto the ship: pawns to a free spot, buildings to where they fit, loose items beside the middle.
        static readonly HashSet<int> toldTidy = new HashSet<int>();
        public static void TidyAll()
        {
            foreach (Map m in Find.Maps)
            {
                if (!IsDeck(m) || !Bands.IsBanded(m)) continue;
                try { Tidy(m); } catch (Exception e) { Log.WarningOnce("[Open Seas] tidying a stacked deck: " + e.Message, 0x7D1D7 ^ m.uniqueID); }
            }
        }

        static void Tidy(Map deck)
        {
            CellRect area = Area(deck);
            IntVec3 mid = area.CenterCell;
            int moved = 0;
            foreach (Thing t in deck.listerThings.AllThings.ToList())
            {
                if (t == null || !t.Spawned || area.Contains(t.Position)) continue;
                Pawn p = t as Pawn;
                if (p != null)
                {
                    IntVec3 c;
                    if (!CellFinder.TryFindRandomCellNear(mid, deck, Math.Max(area.Width, area.Height), x => area.Contains(x) && x.Standable(deck) && x.GetFirstPawn(deck) == null, out c)) continue;
                    p.Position = c; p.Notify_Teleported(true, true); moved++;
                    continue;
                }
                if (t.def.category == ThingCategory.Building)
                {
                    if (t.Faction == null) continue;                                     // nothing anyone built or fitted
                    if (t.def.defName.IndexOf("Conduit", StringComparison.OrdinalIgnoreCase) >= 0) { t.Destroy(DestroyMode.Vanish); moved++; continue; }
                    IntVec3 best = IntVec3.Invalid; float bd = float.MaxValue;
                    foreach (IntVec3 c in area.Cells)
                    {
                        CellRect fp = GenAdj.OccupiedRect(c, t.Rotation, t.def.size);
                        bool fits = true;
                        foreach (IntVec3 f in fp) if (!area.Contains(f) || !f.Standable(deck) || f.GetFirstBuilding(deck) != null || f.GetFirstPawn(deck) != null) { fits = false; break; }
                        if (!fits) continue;
                        float d = (c - mid).LengthHorizontalSquared;
                        if (d < bd) { bd = d; best = c; }
                    }
                    if (!best.IsValid) continue;
                    Rot4 rot = t.Rotation;
                    t.DeSpawn(DestroyMode.Vanish);
                    GenSpawn.Spawn(t, best, deck, rot);
                    moved++;
                    continue;
                }
                if (t.def.category == ThingCategory.Item)
                {
                    t.DeSpawn(DestroyMode.Vanish);
                    if (!GenPlace.TryPlaceThing(t, mid, deck, ThingPlaceMode.Near, null, x => area.Contains(x))) t.Destroy(DestroyMode.Vanish);
                    moved++;
                }
            }
            if (moved > 0 && toldTidy.Add(deck.uniqueID))
                Log.Message("[Open Seas] deck map " + deck.uniqueID + " is stacked by As Above, So Below (" + deck.Size.x + "x" + deck.Size.z + ", the ship is " + area.minX + "," + area.minZ + " to " + area.maxX + "," + area.maxZ + "): brought " + moved + " stray things back onto the ship.");
        }

        public static Map DeckOf(Pawn ship)
        {
            if (!Ready || ship == null || !vehType.IsInstanceOfType(ship)) return null;
            try { return vehMapP.GetValue(ship, null) as Map; } catch { return null; }
        }

        // The sea map under a deck (through decks on decks); the map itself when it is not a deck.
        public static Map Root(Map m)
        {
            for (int i = 0; i < 4 && IsDeck(m); i++)
            {
                Pawn s = ShipOf(m);
                if (s == null || !s.Spawned) break;
                m = s.Map;
            }
            return m;
        }

        static IntVec3 ToBase(IntVec3 c, Pawn ship) { return (IntVec3)toBase.Invoke(null, new object[] { c, ship }); }
        static IntVec3 ToDeck(IntVec3 c, Pawn ship)
        {
            if (toDeckV != null) return ((Vector3)toDeckV.Invoke(null, new object[] { c.ToVector3Shifted(), ship })).ToIntVec3();
            return (IntVec3)toDeck.Invoke(null, new object[] { c, ship });
        }
        internal static Vector3 ToDeckPos(Vector3 v, Pawn ship)
        {
            if (toDeckV != null) return (Vector3)toDeckV.Invoke(null, new object[] { v, ship });
            return ToDeck(v.ToIntVec3(), ship).ToVector3Shifted();
        }

        // A position on map m, on the sea it lies over.
        public static Vector3 ToSea(Map m, Vector3 v)
        {
            for (int i = 0; i < 4 && IsDeck(m); i++)
            {
                Pawn s = ShipOf(m);
                if (s == null || !s.Spawned) break;
                Vector3 b;
                if (toBaseV != null) b = (Vector3)toBaseV.Invoke(null, new object[] { v, s });
                else { IntVec3 c = v.ToIntVec3(); b = ToBase(c, s).ToVector3Shifted() + (v - c.ToVector3Shifted()); }
                v = new Vector3(b.x, v.y, b.z);
                m = s.Map;
            }
            return v;
        }

        // Where a thing is on the sea, on the ground plane. A deck thing's DrawPos is already moved onto the sea
        // by Vehicle Map Framework, so it goes by its cell on the deck (converted once) instead.
        public static Vector3 SeaPos(Thing t)
        {
            if (t == null || !t.Spawned) return Vector3.zero;
            Vector3 v = IsDeck(t.Map) ? ToSea(t.Map, t.Position.ToVector3Shifted()) : t.DrawPos;
            v.y = 0f;
            return v;
        }

        // A cell of the sea, on map m (a deck over it, or the sea itself).
        public static IntVec3 FromSea(Map m, IntVec3 sea)
        {
            if (!IsDeck(m)) return sea;
            Pawn s = ShipOf(m);
            if (s == null || !s.Spawned) return sea;
            return ToDeck(FromSea(s.Map, sea), s);
        }

        // The sea and every deck afloat on it.
        public static List<Map> MapsOver(Map root)
        {
            var list = new List<Map>();
            if (root == null) return list;
            list.Add(root);
            if (!Ready) return list;
            foreach (Pawn p in root.mapPawns.AllPawnsSpawned)
            {
                if (!vehType.IsInstanceOfType(p)) continue;
                Map d = DeckOf(p);
                if (d != null && !list.Contains(d)) list.Add(d);
            }
            return list;
        }

        // The deck a cell of the sea lies on, if any: the deck and the cell on it (only where one can stand).
        public static bool DeckAt(Map root, IntVec3 sea, out Map deck, out IntVec3 cell) { return DeckAt(root, sea.ToVector3Shifted(), out deck, out cell); }

        // The same for a point on the sea (the mouse, exactly where it is).
        public static bool DeckAt(Map root, Vector3 seaPos, out Map deck, out IntVec3 cell)
        {
            IntVec3 sea = seaPos.ToIntVec3();
            deck = null; cell = sea;
            if (!Ready || root == null) return false;
            foreach (Pawn p in root.mapPawns.AllPawnsSpawned)
            {
                if (!vehType.IsInstanceOfType(p) || p.Map != root) continue;
                if ((p.Position - sea).LengthHorizontalSquared > 40 * 40) continue;
                Map d = DeckOf(p);
                if (d == null) continue;
                IntVec3 c = ToDeckPos(seaPos, p).ToIntVec3();
                if (c.InBounds(d) && c.Standable(d)) { deck = d; cell = c; return true; }
            }
            return false;
        }

        // Where a click lands: a thing where it is; a spot on a deck under the mouse; otherwise the viewed map.
        public static void Resolve(Pawn by, LocalTargetInfo t, out Map map, out IntVec3 cell)
        {
            map = by != null ? by.Map : Find.CurrentMap;
            cell = t.Cell;
            if (t.HasThing && t.Thing.Spawned) { map = t.Thing.Map; cell = t.Thing.Position; return; }
            // The mouse in world space is a spot on the sea (decks are drawn over it); the framework's own patched
            // MouseCell and CurrentMap would give deck coordinates while a deck pawn is focused.
            Map root = Root(by != null && by.Map != null ? by.Map : Find.CurrentMap);
            if (root == null) return;
            Vector3 mouse = UI.UIToMapPosition(UI.MousePositionOnUI);
            IntVec3 sea = mouse.ToIntVec3();
            if (!sea.InBounds(root)) return;
            Map deck; IntVec3 dc;
            if (DeckAt(root, mouse, out deck, out dc)) { map = deck; cell = dc; return; }
            map = root; cell = sea;
        }

        // The map Vehicle Map Framework says this caster is targeting, if any.
        public static Map TargetMapOf(Thing caster)
        {
            if (!Ready || tryTargetMap == null || caster == null) return null;
            try { object[] a = { caster, null }; return (bool)tryTargetMap.Invoke(null, a) ? a[1] as Map : null; } catch { return null; }
        }

        // The map a caster's aim or order is for. Vehicle Map Framework holds it on the caster only while aiming and
        // ordering; once the order is a job it is the job's own map (the framework moves it there and takes it off
        // the caster). The checks made again when the cast starts ask here, so they still know where the cast goes.
        public static Map AimMapOf(Thing caster)
        {
            Map m = TargetMapOf(caster);
            if (m != null) return m;
            try
            {
                Pawn p = caster as Pawn;
                if (p != null && p.jobs != null && p.CurJob != null && p.CurJob.globalTarget.IsValid) return p.CurJob.globalTarget.Map;
            }
            catch { }
            return null;
        }

        // A verb's "root" (the spot its caster casts from) as a spot of the sea. For a caster on a deck it comes
        // either already on the sea (Vehicle Map Framework hands the caster's spot over that way) or on the deck's
        // own grid (the game's own calls); a sea spot converted a second time lands far off, and everything aimed
        // from a deck was "out of range".
        public static Vector3 RootOnSea(Thing caster, IntVec3 root)
        {
            Vector3 rv = root.ToVector3Shifted();
            Map m = caster.Map;
            if (!IsDeck(m)) return rv;
            Vector3 here = SeaPos(caster);
            if (new Vector2(rv.x - here.x, rv.z - here.z).sqrMagnitude <= 2.5f * 2.5f) return rv;      // beside the caster on the sea: a sea spot
            if (root == caster.Position || root.InBounds(m)) return ToSea(m, rv);
            return rv;
        }

        // ================================================================== skips and teleports across ships
        public static void Patch(Harmony h, List<string> notes)
        {
            MethodInfo apply = AccessTools.Method(typeof(CompAbilityEffect_Teleport), "Apply", new[] { typeof(LocalTargetInfo), typeof(LocalTargetInfo) });
            if (apply != null) h.Patch(apply, null, null, new HarmonyMethod(typeof(Decks), "Teleport_Transpiler"));
            // The checks that refused a ship's deck as a target from the sea: the cell under the hull is not
            // standable on the sea, but the deck over it is.
            MethodInfo jumpOk = AccessTools.Method(typeof(JumpUtility), "ValidJumpTarget");
            if (jumpOk != null) h.Patch(jumpOk, null, new HarmonyMethod(typeof(Decks), "OnDeck_Post") { priority = Priority.Last });
            // Line of sight: the ship's hull blocks sight on the sea, so the cell under it - the deck - was "out of
            // sight" for every jump and every aimed ability from the sea, although its range ring showed it reachable.
            MethodInfo jumpHit = AccessTools.Method(typeof(JumpUtility), "CanHitTargetFrom");
            if (jumpHit != null) h.Patch(jumpHit, null, new HarmonyMethod(typeof(Decks), "JumpHit_Post") { priority = Priority.Last });
            // The jump verbs' own "can hit" (what the targeting cursor asks): from a deck to another deck or the sea it
            // is answered by the same range-on-the-sea rule, whoever said no before.
            foreach (Type jt in new[] { typeof(Verb), typeof(Verb_Jump), typeof(Verb_CastAbilityJump) })
            {
                MethodInfo ch = AccessTools.DeclaredMethod(jt, "CanHitTarget", new[] { typeof(LocalTargetInfo) });
                if (ch == null || ch.IsAbstract) continue;
                try { h.Patch(ch, null, new HarmonyMethod(typeof(Decks), "JumpVerbHit_Post") { priority = Priority.Last }); } catch { }
            }
            int verbs = 0;
            var verbTypes = new List<Type>(typeof(Verb).AllSubclasses());
            verbTypes.Add(typeof(Verb));
            foreach (Type vt in verbTypes)
            {
                MethodInfo vm = AccessTools.DeclaredMethod(vt, "CanHitTargetFrom", new[] { typeof(IntVec3), typeof(LocalTargetInfo) });
                if (vm == null || vm.IsAbstract) continue;
                try { h.Patch(vm, null, new HarmonyMethod(typeof(Decks), "VerbHit_Post") { priority = Priority.Last }); verbs++; } catch { }
            }
            notes.Add("abilities and jumps from the sea reach decks past the hull (" + verbs + " attack kinds)");
            DeckAim.Patch(h, notes);
            try { Flights.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] aimed flights and teleports: " + e.Message); }
            try { PrismAtSea.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] last prism at sea: " + e.Message); }
            MethodInfo skipOk = AccessTools.Method(typeof(CompAbilityEffect_WithDest), "CanTeleportThingTo");
            if (skipOk != null) h.Patch(skipOk, null, new HarmonyMethod(typeof(Decks), "SkipOk_Post"));
            // And whatever flies there (jump packs, jump abilities, Hammerfall, any pawn flyer) lands on the deck.
            MethodInfo respawn = AccessTools.Method(typeof(PawnFlyer), "RespawnPawn");
            if (respawn != null) h.Patch(respawn, new HarmonyMethod(typeof(Decks), "Respawn_Pre"), new HarmonyMethod(typeof(Decks), "Respawn_Post"));
            notes.Add("jumps, leaps and skips reach ships' decks");
        }

        static void OnDeck_Post(Map map, IntVec3 cell, ref bool __result)
        {
            if (__result || map == null || IsDeck(map) || !Ready) return;
            try { Map d; IntVec3 c; if (DeckAt(map, cell, out d, out c)) __result = true; } catch { }
        }

        // Ships on a map, by the cells their hulls cover on it; refreshed every tick (cheap first test for the checks below).
        static int hullTick = -1;
        static Map hullMap;
        static readonly List<CellRect> hullRects = new List<CellRect>();
        static bool HullAt(Map map, IntVec3 c)
        {
            int now = Find.TickManager == null ? 0 : Find.TickManager.TicksGame;
            if (hullTick != now || hullMap != map)
            {
                hullTick = now; hullMap = map; hullRects.Clear();
                foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                    if (vehType.IsInstanceOfType(p) && p.Map == map && DeckOf(p) != null) hullRects.Add(p.OccupiedRect());
            }
            for (int i = 0; i < hullRects.Count; i++) if (hullRects[i].ExpandedBy(1).Contains(c)) return true;
            return false;
        }

        // The cell a target stands for on the caster's (sea) map, when it is a spot on a deck: the cell itself, or a ship.
        static bool DeckTarget(Map map, LocalTargetInfo t, out IntVec3 cell)
        {
            cell = IntVec3.Invalid;
            if (t.HasThing)
            {
                if (t.Thing == null || !t.Thing.Spawned || t.Thing.Map != map || !vehType.IsInstanceOfType(t.Thing)) return false;
                cell = t.Thing.Position;
            }
            else cell = t.Cell;
            if (!cell.IsValid || !cell.InBounds(map) || !HullAt(map, cell)) return false;
            Map d; IntVec3 c;
            return DeckAt(map, cell, out d, out c);
        }

        static void JumpHit_Post(object[] __args, ref bool __result)
        {
            if (__result || !Ready) return;
            try
            {
                Pawn p = __args[0] as Pawn;
                if (p == null || !p.Spawned) return;
                IntVec3 root = (IntVec3)__args[1];
                LocalTargetInfo t = (LocalTargetInfo)__args[2];
                float range = Convert.ToSingle(__args[3]);
                if (IsDeck(p.Map))
                {
                    // From a deck to another deck (or the sea): the jump goes to the map Vehicle Map Framework says is
                    // aimed at, but its sight check runs on the sea, where the other ship's hull stands in the way.
                    // Within range on the sea is enough; the landing spot is still checked (ValidJumpTarget).
                    // The target's map: its own when it is a thing (the aimed-spot stand-in), otherwise the map the
                    // aim or - once the jump is a job, when this is asked again as the cast starts - the job is for.
                    // Asking only the aim left the answer "no" at the cast: the cursor accepted the jump, the order
                    // was given, and the pawn then stood still.
                    bool thing = t.HasThing && t.Thing != null && t.Thing.Spawned;
                    Map tm = thing ? t.Thing.Map : AimMapOf(p);
                    if (tm == null || tm == p.Map || Root(tm) != Root(p.Map)) return;
                    IntVec3 tc = thing ? t.Thing.Position : t.Cell;
                    if (!tc.InBounds(tm)) return;
                    Vector3 a = RootOnSea(p, root);
                    Vector3 b = ToSea(tm, tc.ToVector3Shifted());
                    if (new Vector2(b.x - a.x, b.z - a.z).sqrMagnitude <= range * range) __result = true;
                    return;
                }
                IntVec3 cell;
                if (!DeckTarget(p.Map, t, out cell)) return;
                if ((cell - root).LengthHorizontalSquared <= range * range) __result = true;
            }
            catch { }
        }

        static void JumpVerbHit_Post(Verb __instance, LocalTargetInfo __0, ref bool __result)
        {
            if (__result || !Ready || __instance == null) return;
            if (!(__instance is Verb_Jump) && !(__instance is Verb_CastAbilityJump)) return;
            try
            {
                Pawn p = __instance.caster as Pawn;
                if (p == null || !p.Spawned || !IsDeck(p.Map)) return;
                JumpHit_Post(new object[] { p, p.Position, __0, __instance.EffectiveRange }, ref __result);
            }
            catch { }
        }

        static void VerbHit_Post(Verb __instance, object[] __args, ref bool __result)
        {
            if (__result || !Ready || __instance == null) return;
            try
            {
                Pawn p = __instance.caster as Pawn;
                if (p == null || !p.Spawned || IsDeck(p.Map)) return;
                IntVec3 root = (IntVec3)__args[0];
                LocalTargetInfo t = (LocalTargetInfo)__args[1];
                IntVec3 cell;
                if (!DeckTarget(p.Map, t, out cell)) return;
                float d = (cell - root).LengthHorizontal;
                if (d > __instance.EffectiveRange) return;
                if (__instance.verbProps != null && d < __instance.verbProps.EffectiveMinRange(t, p)) return;
                __result = true;
            }
            catch { }
        }

        static void SkipOk_Post(LocalTargetInfo target, Map map, ref bool __result)
        {
            if (__result || map == null || IsDeck(map) || !Ready) return;
            try { Map d; IntVec3 c; if (DeckAt(map, target.Cell, out d, out c)) __result = true; } catch { }
        }

        static FieldInfo destCellF;
        static void Respawn_Pre(PawnFlyer __instance, out object[] __state)
        {
            __state = null;
            try
            {
                if (destCellF == null) destCellF = AccessTools.Field(typeof(PawnFlyer), "destCell");
                IntVec3 dest = destCellF == null ? IntVec3.Invalid : (IntVec3)destCellF.GetValue(__instance);
                __state = new object[] { __instance.FlyingPawn, dest };
            }
            catch { }
        }

        // Where the flight was aimed (the spot of the sea under a deck) decides; where the pawn was put down after
        // landing (the game may move it off the hull) is the fallback.
        static void Respawn_Post(object[] __state)
        {
            Pawn p = __state == null ? null : __state[0] as Pawn;
            if (p == null || !p.Spawned || p.Dead || !Ready) return;
            try
            {
                Map map = p.Map;
                if (IsDeck(map)) return;
                Map d = null; IntVec3 c = IntVec3.Invalid;
                IntVec3 dest = (IntVec3)__state[1];
                bool found = dest.IsValid && dest.InBounds(map) && DeckAt(map, dest, out d, out c);
                if (!found && !DeckAt(map, p.Position, out d, out c)) return;
                StepOnto(p, d, c);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] landing on a deck: " + e, 81223126); }
        }

        public static void StepOnto(Pawn p, Map deck, IntVec3 cell)
        {
            bool drafted = p.Drafted, selected = Find.Selector.IsSelected(p);
            p.DeSpawn(DestroyMode.Vanish);
            GenSpawn.Spawn(p, cell, deck);
            if (drafted && p.drafter != null) p.drafter.Drafted = true;
            if (selected) Find.Selector.Select(p, false, false);
        }

        static IEnumerable<CodeInstruction> Teleport_Transpiler(IEnumerable<CodeInstruction> code)
        {
            MethodInfo setPos = AccessTools.PropertySetter(typeof(Thing), "Position");
            MethodInfo mine = AccessTools.Method(typeof(Decks), "TeleportTo");
            foreach (CodeInstruction ci in code)
            {
                if ((ci.opcode == OpCodes.Callvirt || ci.opcode == OpCodes.Call) && ci.operand as MethodInfo == setPos)
                {
                    yield return new CodeInstruction(OpCodes.Ldarg_0);
                    yield return new CodeInstruction(OpCodes.Call, mine).MoveLabelsFrom(ci);
                    continue;
                }
                yield return ci;
            }
        }

        // thing.Position = cell, unless the cell was clicked on another map (a deck, or the sea from a deck).
        static void TeleportTo(Thing t, IntVec3 cell, CompAbilityEffect_Teleport comp)
        {
            try
            {
                Pawn caster = comp != null && comp.parent != null ? comp.parent.pawn : null;
                Map from = t.Map;
                Map to = TargetMapOf(caster);
                if (to == null && caster != null && caster.Map != from && caster.Map != null) to = caster.Map;
                // A spot on the sea under a ship's deck: the deck.
                Map dk; IntVec3 dc;
                if ((to == null || to == from) && !IsDeck(from) && DeckAt(from, cell, out dk, out dc)) { to = dk; cell = dc; }
                if (to == null || to == from || !cell.InBounds(to) || !IsDeck(to) && !IsDeck(from)) { t.Position = cell; return; }
                Pawn p = t as Pawn;
                bool drafted = p != null && p.Drafted;
                bool selected = Find.Selector.IsSelected(t);
                t.DeSpawn(DestroyMode.Vanish);
                GenSpawn.Spawn(t, cell, to);
                if (p != null && drafted && p.drafter != null) p.drafter.Drafted = true;
                if (selected) Find.Selector.Select(t, false, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] skip across ships: " + e, 81223125); if (!t.Destroyed && t.Spawned) t.Position = cell; }
        }
    }
}
