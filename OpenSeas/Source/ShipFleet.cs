// Civil ships: traders, wanderers, passers, fishers, royal flagships with their escorts, military passings, ghost ships
// and refugees - built from the raft mod's hulls (keel, roundnose, pontoon, raft) with a deck preset
// (Ships/Defs/ShipPresets.xml, made by Design/ShipPresetGen.cs) chosen by role, faction and rank.
//  - A trader sails to a spot off the shore near the colony (if there is no shore it can reach, it just passes by),
//    its captain stays at the helm, and its trader comes ashore to trade. When the trader is dismissed, leaves, or a day
//    is up, the trader walks back aboard and the ship sails off the map.
//  - Wanderers sail around a little and leave; passers cross the map; fishers lie offshore a while and leave.
//  - A royal flagship (the Empire's, the grander the higher its noble's rank) crosses the map with one to four escorts
//    following in formation. Royal ships usually carry treasure.
//  - A civil ship that is attacked turns: it fights (as a pirate ship) or it flees off the map. Escorts never flee;
//    a royal flagship always tries to.
//  - "Turn civil" (next to "Turn pirate" on any ship) makes a ship and everyone aboard civil, with a role to choose.
// Everything is kept in the save (ShipsWorld). C# 5.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace OpenSeas
{
    public enum ShipRole { Trader, Wanderer, Passer, Fisher, RoyalLeader, Escort, Military, Ghost, Refugee, Hostile, Fleeing, Leaving, NetFisher, Raider, Kamikaze }

    public class ShipRecord : IExposable
    {
        public Pawn ship, leader, trader, haunted;
        public Faction hauntedFrom, flag;      // flag: the colours it flies when its crew fight under another faction
        public bool studyOn;
        public int lastStudied = -999999, studies;
        public IntVec3 lastSeen = IntVec3.Invalid;
        public Map lastMap;
        public ShipRole role;
        public int stage, timer, legs, slot, tier, lastHarm = -1, born;
        public IntVec3 dock = IntVec3.Invalid, board = IntVec3.Invalid, exit = IntVec3.Invalid, goal = IntVec3.Invalid, entry = IntVec3.Invalid;
        public List<Pawn> followers = new List<Pawn>();     // who walks back aboard with its trader: its captives unsold, prisoners it bought from the colony (SlaveShips.cs)
        public void ExposeData()
        {
            Scribe_References.Look(ref ship, "ship");
            Scribe_References.Look(ref leader, "leader");
            Scribe_References.Look(ref trader, "trader");
            Scribe_Values.Look(ref role, "role");
            Scribe_Values.Look(ref stage, "stage");
            Scribe_Values.Look(ref timer, "timer");
            Scribe_Values.Look(ref legs, "legs");
            Scribe_Values.Look(ref slot, "slot");
            Scribe_Values.Look(ref tier, "tier");
            Scribe_Values.Look(ref lastHarm, "lastHarm", -1);
            Scribe_Values.Look(ref born, "born");
            Scribe_Values.Look(ref dock, "dock", IntVec3.Invalid);
            Scribe_Values.Look(ref board, "board", IntVec3.Invalid);
            Scribe_Values.Look(ref exit, "exit", IntVec3.Invalid);
            Scribe_Values.Look(ref goal, "goal", IntVec3.Invalid);
            Scribe_Values.Look(ref entry, "entry", IntVec3.Invalid);
            Scribe_References.Look(ref haunted, "haunted");
            Scribe_References.Look(ref hauntedFrom, "hauntedFrom");
            Scribe_References.Look(ref flag, "flag");
            Scribe_Values.Look(ref studyOn, "studyOn");
            Scribe_Values.Look(ref lastStudied, "lastStudied", -999999);
            Scribe_Values.Look(ref studies, "studies");
            Scribe_Values.Look(ref lastSeen, "lastSeen", IntVec3.Invalid);
            Scribe_Collections.Look(ref followers, "followers", LookMode.Reference);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) { if (followers == null) followers = new List<Pawn>(); followers.RemoveAll(x => x == null); }
        }
    }

    public class ShipsWorld : GameComponent
    {
        public List<ShipRecord> ships = new List<ShipRecord>();
        public ShipsWorld(Game g) { }
        public static ShipsWorld Get { get { return Current.Game == null ? null : Current.Game.GetComponent<ShipsWorld>(); } }
        // What has been done to a ship once and must never be done again (fitting it out with a helm, oars or a rig;
        // a captain out of nowhere; the old-oars refit), kept in the save: "kind:thingID".
        public List<string> doneOnce = new List<string>();
        HashSet<string> doneSet;
        static readonly HashSet<string> doneNoGame = new HashSet<string>();

        // True the first time it is asked for this ship and kind, false ever after (across saves and loads).
        public static bool FirstTime(Pawn ship, string kind)
        {
            if (ship == null) return false;
            string key = kind + ":" + ship.thingIDNumber;
            ShipsWorld w = Get;
            if (w == null) return doneNoGame.Add(key);
            if (w.doneSet == null) w.doneSet = new HashSet<string>(w.doneOnce);
            if (!w.doneSet.Add(key)) return false;
            w.doneOnce.Add(key);
            return true;
        }

        // False only for a save made before doneOnce was kept: every ship already afloat in it was fitted out when it
        // was spawned, so on loading it they are all marked done (a ship the player has already crippled stays so).
        bool onceKept = true;

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref ships, "ships", LookMode.Deep);
            if (ships == null) ships = new List<ShipRecord>();
            Scribe_Collections.Look(ref doneOnce, "doneOnce", LookMode.Value);
            if (doneOnce == null) doneOnce = new List<string>();
            Scribe_Values.Look(ref onceKept, "onceKept", false);
            doneSet = null;
        }

        public override void LoadedGame()
        {
            base.LoadedGame();
            if (onceKept) return;
            onceKept = true;
            try
            {
                int n = 0;
                foreach (Map m in Find.Maps)
                {
                    if (Decks.IsDeck(m)) continue;
                    foreach (Pawn p in m.mapPawns.AllPawnsSpawned)
                    {
                        if (!Mover.IsVehicle(p)) continue;
                        FirstTime(p, "fit"); FirstTime(p, "refit"); FirstTime(p, "captain");
                        n++;
                    }
                }
                if (n > 0) Log.Message("[Open Seas] " + n + " ship(s) afloat marked as fitted out already: they will not be refitted again.");
            }
            catch (Exception e) { Log.Warning("[Open Seas] marking ships fitted: " + e.Message); }
        }
        public override void GameComponentTick()
        {
            int t = Find.TickManager.TicksGame;
            try { GhostShip.Gloom(t); } catch { }
            try { Boarding.HookTick(t); } catch { }
            try { SunkCrew.Check(); } catch { }
            if (t % 120 == 71) try { ShipPhysics.Strandings(); } catch (Exception e) { Log.ErrorOnce("[Open Seas] stranded ships: " + e.Message, 0x0F1AE6); }
            if (t % 60 == 23) try { ShipPhysics.DeckFires(); } catch (Exception e) { Log.ErrorOnce("[Open Seas] deck fires: " + e.Message, 0x0F1AE5); }
            if (t % 250 == 37) try { Decks.TidyAll(); } catch { }
            if (t % 30 != 11) return;
            foreach (ShipRecord g in ships.Where(r => r != null && r.haunted != null && (r.ship == null || r.ship.Destroyed || r.ship.Dead)).ToList())
                try { GhostShip.Released(g); } catch { }
            ships.RemoveAll(r => r == null || r.ship == null || r.ship.Destroyed);
            foreach (ShipRecord r in ships.ToList())
            {
                try { ShipBrains.Think(r); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] ship " + (r.ship == null ? "?" : r.ship.LabelShort) + ": " + e, 0x51A9F000 ^ (r.ship == null ? 0 : r.ship.thingIDNumber)); }
            }
        }
        public override void GameComponentOnGUI()
        {
            try { Boarding.DrawGUI(); } catch (Exception e) { Log.ErrorOnce("[Open Seas] grappling hooks: " + e.Message, 0x0B0A4D07); }
        }

        public override void GameComponentUpdate()
        {
            try { Ghostly.MainThread(); } catch { }
            try { SunkCrew.Check(); } catch { }
            try { FishGrade.MainThread(); } catch { }
            try { if (Find.CurrentMap != null) ShipWork.DrawNets(Find.CurrentMap); } catch { }
            try { if (Find.CurrentMap != null) ShipWork.DrawRods(Decks.Root(Find.CurrentMap)); } catch { }
            try { if (Find.CurrentMap != null) GhostShip.Draw(Decks.Root(Find.CurrentMap)); } catch { }
            try { if (Find.CurrentMap != null) ShipWake.Draw(Decks.Root(Find.CurrentMap)); } catch (Exception e) { Log.ErrorOnce("[Open Seas] ship wakes: " + e, 0x5A1B1A60); }
        }
        public ShipRecord RecordOf(Pawn ship) { return ships.FirstOrDefault(r => r.ship == ship); }
    }

    // ================================================================== spawning ships
    public static class ShipSpawner
    {
        static Type vehType, spawnerType, withMapType;
        static MethodInfo generateM, resizeM, spawnPrefabM, tryAddM;
        static PropertyInfo mapRectP, seatsP, aboardP;
        static bool tried, ready;

        public static bool Ready { get { Init(); return ready; } }

        static void Init()
        {
            if (tried) return;
            tried = true;
            vehType = AccessTools.TypeByName("Vehicles.VehiclePawn");
            spawnerType = AccessTools.TypeByName("Vehicles.VehicleSpawner");
            withMapType = AccessTools.TypeByName("VehicleMapFramework.VehiclePawnWithMap");
            Type vdef = AccessTools.TypeByName("Vehicles.VehicleDef");
            if (vehType == null || spawnerType == null || withMapType == null || vdef == null) return;
            generateM = AccessTools.Method(spawnerType, "GenerateVehicle", new[] { vdef, typeof(Faction) });
            resizeM = AccessTools.Method(withMapType, "Resize");
            mapRectP = AccessTools.Property(withMapType, "MapRect");
            seatsP = AccessTools.Property(vehType, "SeatsAvailable");
            aboardP = AccessTools.Property(vehType, "AllPawnsAboard");
            tryAddM = AccessTools.Method(vehType, "TryAddPawn", new[] { typeof(Pawn) });
            foreach (MethodInfo m in typeof(PrefabUtility).GetMethods(BindingFlags.Public | BindingFlags.Static))
                if (m.Name == "SpawnPrefab" && m.GetParameters().Length >= 5 && m.GetParameters()[0].ParameterType == typeof(PrefabDef)) { if (spawnPrefabM == null || m.GetParameters().Length > spawnPrefabM.GetParameters().Length) spawnPrefabM = m; }
            ready = generateM != null && spawnPrefabM != null;
        }

        public static readonly Dictionary<string, string> HullDefs = new Dictionary<string, string> {
            { "Keel", "MVO_Keel" }, { "Roundnose", "MVO_Roundnose" }, { "Pontoon", "MVO_Pontoon" }, { "Raft", "MVO_ExpandableRaft" } };

        // A preset for this hull and style (any of the style names given), at random.
        public static PrefabDef Preset(string hull, params string[] styles)
        {
            var all = DefDatabase<PrefabDef>.AllDefsListForReading.Where(p => p.defName.StartsWith("OS_Ship_" + hull + "_")).ToList();
            var fit = all.Where(p => styles.Any(s => p.defName.StartsWith("OS_Ship_" + hull + "_" + s + "_"))).ToList();
            return fit.Count > 0 ? fit.RandomElement() : null;
        }

        public static string[] HullsFor(string style)
        {
            var hulls = new List<string>();
            foreach (string h in HullDefs.Keys)
                if (DefDatabase<PrefabDef>.AllDefsListForReading.Any(p => p.defName.StartsWith("OS_Ship_" + h + "_" + style + "_"))) hulls.Add(h);
            return hulls.ToArray();
        }

        // ---- room for a hull
        public static float LengthOf(Thing t) { return t == null ? 0f : Mathf.Max(t.def.size.x, t.def.size.z); }
        public static float WidthOf(Thing t) { return t == null ? 0f : Mathf.Min(t.def.size.x, t.def.size.z); }
        public static float HullLength(string hull)
        {
            string dn;
            ThingDef d = hull != null && HullDefs.TryGetValue(hull, out dn) ? DefDatabase<ThingDef>.GetNamedSilentFail(dn) : null;
            float len = d == null ? 16f : Mathf.Max(d.size.x, d.size.z);
            return hull == "Raft" ? Mathf.Max(len, 11f) : len;
        }
        // No other hull within half the two ships' lengths and a margin.
        public static bool ClearOfShips(Map map, IntVec3 c, float len, Pawn self = null)
        {
            foreach (Pawn v in map.mapPawns.AllPawnsSpawned)
            {
                if (v == self || !Mover.IsVehicle(v)) continue;
                float need = (len + LengthOf(v)) / 2f + 6f;
                if ((v.Position - c).LengthHorizontalSquared < need * need) return false;
            }
            return true;
        }
        // A spot of open sea near `near` with room for a hull this long.
        public static bool SpotNear(Map map, IntVec3 near, float len, out IntVec3 at)
        {
            at = IntVec3.Invalid;
            int r = Mathf.CeilToInt(len / 2f) + 1;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(near, 70f, true))
            {
                if ((c.x + c.z) % 2 != 0 || !c.InBounds(map)) continue;
                if (!ClearOfShips(map, c, len)) continue;
                if (!OpenWater(map, c, r)) continue;
                at = c; return true;
            }
            return false;
        }

        // ---- where ships come and go
        // The sea: the whole map, or on a map stacked into levels (As Above, So Below) only its sea band.
        public static CellRect SeaBounds(Map map)
        {
            try { CellRect r = Bands.SeaRect(map); if (r.Width > 0 && r.Height > 0) return r; } catch { }
            return CellRect.WholeMap(map);
        }

        public static bool InSea(Map map, IntVec3 c) { return c.InBounds(map) && SeaBounds(map).Contains(c); }

        public static IntVec3 ClampSea(Map map, IntVec3 c, int margin)
        {
            CellRect r = SeaBounds(map);
            return new IntVec3(Mathf.Clamp(c.x, r.minX + margin, r.maxX - margin), 0, Mathf.Clamp(c.z, r.minZ + margin, r.maxZ - margin));
        }

        // A goal at the sea's very edge beside an exit point (exits are a few cells in).
        // The sides of the sea ships come and go by: 0 west, 1 east, 2 south, 3 north. Only sides that are the map's own
        // edge count - on a stacked map the sea band's top and bottom are the lines between levels, not edges.
        public static bool SideOpen(Map map, int side)
        {
            CellRect sea = SeaBounds(map);
            bool w = sea.minX == 0, e = sea.maxX == map.Size.x - 1, s = sea.minZ == 0, n = sea.maxZ == map.Size.z - 1;
            if (!w && !e && !s && !n) return true;
            return side == 0 ? w : side == 1 ? e : side == 2 ? s : n;
        }

        static int Dist(CellRect sea, IntVec3 c, int side) { return side == 0 ? c.x - sea.minX : side == 1 ? sea.maxX - c.x : side == 2 ? c.z - sea.minZ : sea.maxZ - c.z; }

        // The real edge a cell is nearest.
        public static int SideOf(Map map, IntVec3 c)
        {
            CellRect sea = SeaBounds(map);
            int best = -1, bd = int.MaxValue;
            for (int s = 0; s < 4; s++) { if (!SideOpen(map, s)) continue; int d = Dist(sea, c, s); if (d < bd) { bd = d; best = s; } }
            return best < 0 ? 0 : best;
        }

        public static Vector2 SideDir(int side) { return side == 0 ? new Vector2(-1f, 0f) : side == 1 ? new Vector2(1f, 0f) : side == 2 ? new Vector2(0f, -1f) : new Vector2(0f, 1f); }

        // How near the hull is to that edge.
        public static int GapTo(Map map, Pawn ship, int side)
        {
            CellRect sea = SeaBounds(map), h = ship.OccupiedRect();
            return side == 0 ? h.minX - sea.minX : side == 1 ? sea.maxX - h.maxX : side == 2 ? h.minZ - sea.minZ : sea.maxZ - h.maxZ;
        }

        // A goal beside an exit, as near its edge as the whole hull can lie (any nearer and the path fails).
        public static IntVec3 EdgeGoal(Map map, IntVec3 exit, Pawn ship)
        {
            CellRect r = SeaBounds(map);
            int side = SideOf(map, exit);
            int m = Mathf.CeilToInt(LengthOf(ship) / 2f) + 3;
            IntVec3 g = exit;
            if (side == 0) g.x = Math.Min(exit.x, r.minX + m); else if (side == 1) g.x = Math.Max(exit.x, r.maxX - m);
            else if (side == 2) g.z = Math.Min(exit.z, r.minZ + m); else g.z = Math.Max(exit.z, r.maxZ - m);
            return g;
        }

        public static bool OpenWater(Map map, IntVec3 c, int r)
        {
            if (!InSea(map, c)) return false;
            CellRect sea = SeaBounds(map);
            foreach (IntVec3 x in GenRadial.RadialCellsAround(c, r, true))
                if (x.InBounds(map) && (!Sea.IsSeaWater(x, map) || !sea.Contains(x))) return false;
            return true;
        }

        public static bool TryEdgeCell(Map map, out IntVec3 cell, Rot4? side = null, int clearance = 6)
        {
            cell = IntVec3.Invalid;
            CellRect sea;
            try { sea = Bands.SeaRect(map); } catch { sea = CellRect.WholeMap(map); }
            var cands = new List<IntVec3>();
            foreach (IntVec3 c in CellRect.WholeMap(map).ContractedBy(clearance + 1).EdgeCells)
            {
                if (!sea.Contains(c)) continue;
                if (side.HasValue)
                {
                    Rot4 s = side.Value;
                    if (s == Rot4.North && c.z < map.Size.z / 2) continue;
                    if (s == Rot4.South && c.z > map.Size.z / 2) continue;
                    if (s == Rot4.East && c.x < map.Size.x / 2) continue;
                    if (s == Rot4.West && c.x > map.Size.x / 2) continue;
                }
                cands.Add(c);
            }
            foreach (IntVec3 c in cands.InRandomOrder().Take(600))
                if (OpenWater(map, c, clearance) && ClearOfShips(map, c, clearance * 2f + 4f)) { cell = c; return true; }
            return false;
        }

        public static Rot4 Inward(Map map, IntVec3 c)
        {
            // facing into the sea, away from the real edge it came in by
            int side = SideOf(map, c);
            return side == 0 ? Rot4.East : side == 1 ? Rot4.West : side == 2 ? Rot4.North : Rot4.South;
        }

        public static IntVec3 OppositeEdge(Map map, IntVec3 from)
        {
            // Across the sea from the side it is on (measured on the sea itself - on a stacked map the sea is one band,
            // and the middle of the whole map is not the middle of the sea): in from the east, out to the west.
            IntVec3 best = IntVec3.Invalid;
            CellRect sea = SeaBounds(map);
            CellRect ring = sea.ContractedBy(7);
            // the real edge it is by, and the one across from it (or, if that is not a real edge, the farthest real one)
            int side = SideOf(map, from);
            int opp = side ^ 1;
            if (!SideOpen(map, opp))
            {
                int fd = -1;
                for (int s = 0; s < 4; s++) { if (s == side || !SideOpen(map, s)) continue; int d = Dist(sea, from, s); if (d > fd) { fd = d; opp = s; } }
            }
            bool alongX = opp <= 1;
            int across = opp == 0 ? ring.minX : opp == 1 ? ring.maxX : opp == 2 ? ring.minZ : ring.maxZ;
            int aim = (alongX ? from.z : from.x) + Rand.Range(-30, 31);
            float bs = float.MaxValue;
            foreach (IntVec3 e in ring.EdgeCells)
            {
                if ((alongX ? e.x : e.z) != across) continue;
                if (!OpenWater(map, e, 4)) continue;
                float s = Mathf.Abs((alongX ? e.z : e.x) - aim);
                if (s < bs) { bs = s; best = e; }
            }
            if (best.IsValid) return best;
            // that side is not open sea: the farthest open stretch of any other real edge
            float bd = -1f;
            foreach (IntVec3 e in ring.EdgeCells)
            {
                int es = SideOf(map, e);
                if (es == side) continue;
                float d = (e - from).LengthHorizontalSquared;
                if (d > bd && OpenWater(map, e, 4)) { bd = d; best = e; }
            }
            return best;
        }

        public static IntVec3 NearestEdge(Map map, IntVec3 from)
        {
            IntVec3 best = IntVec3.Invalid;
            float bd = float.MaxValue;
            CellRect sea;
            try { sea = Bands.SeaRect(map); } catch { sea = CellRect.WholeMap(map); }
            foreach (IntVec3 c in CellRect.WholeMap(map).ContractedBy(6).EdgeCells)
            {
                if (!sea.Contains(c)) continue;
                float d = (c - from).LengthHorizontalSquared;
                if (d < bd && OpenWater(map, c, 3)) { bd = d; best = c; }
            }
            return best;
        }

        // ---- a ship, fitted out and crewed
        public static Pawn SpawnShip(Map map, string hull, PrefabDef preset, Faction faction, IntVec3 at, Rot4 rot, int crew, IEnumerable<PawnKindDef> kinds = null, PawnKindDef captainKind = null)
        {
            if (!Ready) return null;
            string defName;
            if (!HullDefs.TryGetValue(hull, out defName)) return null;
            ThingDef vdef = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (vdef == null) return null;
            // Now and then the same encounter comes in one of Ocean Overhaul's ships instead (a cog, carrack, longship or
            // cruiser, by the faction and what it comes for): fitted out its own way, its deck laid out by one of our
            // presets made for that hull in the encounter's style (ShipsOV\Defs\ShipPresetsOV.xml).
            IntVec3 ovAt;
            ThingDef ov = OceanOverhaulShips.PickHull(map, hull, preset, faction, at, rot, out ovAt);
            if (ov != null)
            {
                Pawn ovShip = generateM.Invoke(null, new object[] { ov, faction }) as Pawn;
                if (ovShip != null)
                {
                    GenSpawn.Spawn(ovShip, ovAt, map, rot);
                    OceanOverhaulShips.FitOut(ovShip, faction);
                    Map ovDeck = Decks.DeckOf(ovShip);
                    if (ovDeck != null)
                    {
                        PrefabDef ovPreset = OceanOverhaulShips.PresetFor(ov, preset, faction);
                        if (ovPreset != null) ApplyPreset(ovShip, ovDeck, ovPreset, faction);
                    }
                    OceanOverhaulShips.Arm(ovShip);
                    if (ovDeck != null) MakeItWork(ovShip, ovDeck, faction);
                    int n = crew > 0 ? crew + OceanOverhaulShips.ExtraHands(ovShip) : 0;
                    PawnKindDef ovKind = OceanOverhaulShips.CrewKind(ovShip, map);          // its raider hulls bring its own sea raiders
                    IEnumerable<PawnKindDef> ovKinds = ovKind != null ? new List<PawnKindDef> { ovKind } : kinds;
                    if (ovDeck != null && n > 0) Crew(ovShip, ovDeck, faction, n, ovKinds, captainKind);
                    if (ovDeck != null && n > 0) EnsureCaptain(ovShip, ovDeck, faction, kinds, captainKind);
                    return ovShip;
                }
            }
            Pawn ship = generateM.Invoke(null, new object[] { vdef, faction }) as Pawn;
            if (ship == null) return null;
            GenSpawn.Spawn(ship, at, map, rot);
            Map deck = Decks.DeckOf(ship);
            if (deck != null && preset != null) ApplyPreset(ship, deck, preset, faction);
            if (deck != null) EnsurePropulsion(ship, deck, faction);
            if (deck != null) MakeItWork(ship, deck, faction);
            if (deck != null && crew > 0) Crew(ship, deck, faction, crew, kinds, captainKind);
            if (deck != null && crew > 0) EnsureCaptain(ship, deck, faction, kinds, captainKind);
            return ship;
        }

        // A deck layout of ours built on a ship's deck, centred on the ship's part of the deck map.
        static void ApplyPreset(Pawn ship, Map deck, PrefabDef preset, Faction faction)
        {
            IntVec3 center = Decks.Mid(deck);
            try { if (mapRectP != null) center = ((CellRect)mapRectP.GetValue(ship, null)).CenterCell; } catch { }
            var args = new object[spawnPrefabM.GetParameters().Length];
            args[0] = preset; args[1] = deck; args[2] = center; args[3] = Rot4.North; args[4] = faction;
            ParameterInfo[] ps = spawnPrefabM.GetParameters();
            for (int i = 5; i < args.Length; i++) args[i] = ps[i].ParameterType == typeof(bool) ? (object)false : null;
            try { spawnPrefabM.Invoke(null, args); }
            catch (Exception e) { Log.Warning("[Open Seas] deck layout " + preset.defName + " could not be built fully: " + (e.InnerException ?? e).Message); }
            try { if (resizeM != null && resizeM.GetParameters().Length == 0) resizeM.Invoke(ship, null); } catch { }
        }

        // ---- every ship can sail: something to move it, and someone at it
        static readonly string[] Rigs = { "MVO_RigOneTiered", "MVO_RigTwoTiered", "MVO_RigThreeTiered" };

        static int CountOn(Map deck, string defName)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            return d == null ? 0 : deck.listerThings.ThingsOfDef(d).Count;
        }

        // A bare hull (no layout for that hull and style, or a layout that lost its gear) is fitted out the way Ocean
        // Expansion's own ships are: a raft gets a pair of oars on its rim; a bigger hull a helm and a sail rig (sails
        // need no crew; oars would put the whole deck to rowing).
        // Once per ship, ever (when it is spawned, or the first time a ship from elsewhere is found unable to move):
        // a helm, oar or rig broken after that stays broken, and a ship left with nothing to sail by is dead in the water.
        // Never an Ocean Overhaul ship: it sails by crew in its own roles, not by gear on its deck.
        public static void EnsurePropulsion(Pawn ship, Map deck, Faction faction)
        {
            if (OceanOverhaulShips.IsOV(ship)) return;
            if (!ShipsWorld.FirstTime(ship, "fit")) return;
            try
            {
                bool raft = IsRaft(ship);
                int oars = CountOn(deck, "MVO_Oar") + CountOn(deck, "MVO_OutboardMotor");
                int rigs = Rigs.Sum(r => CountOn(deck, r));
                int placed = 0;
                if (raft)
                {
                    if (oars == 0) placed += PlaceOars(ship, deck, faction, 2);
                }
                else
                {
                    if (CountOn(deck, "MVO_Helm") == 0) placed += PlaceHelm(deck, faction);
                    if (rigs == 0 && oars == 0) placed += PlaceRig(ship, deck, faction);
                }
                if (placed > 0) Log.Message("[Open Seas] " + ship.LabelShort + " came out with nothing to sail by: fitted " + placed + " piece(s) (" + (raft ? "oars" : "helm/rig") + ").");
            }
            catch (Exception e) { Log.Warning("[Open Seas] fitting out " + ship.LabelShort + ": " + e.Message); }
        }

        // ---- what is on the deck works: powered things have power, fuelled things fuel, mortars a shell
        public static void MakeItWork(Pawn ship, Map deck, Faction faction)
        {
            try
            {
                var notes = new List<string>();
                // fuel: anything that burns it starts full (turrets, generators, torches...)
                int fuelled = 0;
                foreach (Thing t in deck.listerThings.AllThings.ToList())
                {
                    CompRefuelable rf = t.TryGetComp<CompRefuelable>();
                    if (rf != null && rf.Fuel < rf.Props.fuelCapacity) { rf.Refuel(rf.Props.fuelCapacity - rf.Fuel); fuelled++; }
                }
                if (fuelled > 0) notes.Add(fuelled + " fuelled");
                // mortars: a shell in, and a few to hand
                ThingDef shell = DefDatabase<ThingDef>.GetNamedSilentFail("Shell_HighExplosive");
                foreach (Building_TurretGun g in deck.listerThings.ThingsInGroup(ThingRequestGroup.BuildingArtificial).OfType<Building_TurretGun>().ToList())
                {
                    CompChangeableProjectile cp = g.gun == null ? null : g.gun.TryGetComp<CompChangeableProjectile>();
                    if (cp == null || shell == null) continue;
                    if (!cp.Loaded) { try { cp.LoadShell(shell, 1); } catch { } }
                    Thing spare = ThingMaker.MakeThing(shell);
                    spare.stackCount = Rand.RangeInclusive(3, 6);
                    GenPlace.TryPlaceThing(spare, g.Position, deck, ThingPlaceMode.Near);
                    notes.Add("mortar loaded");
                }
                // power: machines with nothing to run them get a generator, and conduits to whatever it cannot reach
                List<Thing> users = deck.listerThings.AllThings.Where(t => t.Spawned && t.TryGetComp<CompPowerTrader>() != null && !(t.TryGetComp<CompPowerPlant>() != null) && t.TryGetComp<CompPowerTrader>().Props.PowerConsumption > 0f).ToList();
                bool hasPlant = deck.listerThings.AllThings.Any(t => t.TryGetComp<CompPowerPlant>() != null || t.TryGetComp<CompPowerBattery>() != null);
                if (users.Count > 0 && !hasPlant)
                {
                    bool low = faction != null && faction.def.techLevel <= TechLevel.Medieval;
                    ThingDef gen = DefDatabase<ThingDef>.GetNamedSilentFail(low ? "WoodFiredGenerator" : "ChemfuelPoweredGenerator") ?? DefDatabase<ThingDef>.GetNamedSilentFail("WoodFiredGenerator");
                    Thing plant = gen == null ? null : PlaceNear(ship, deck, gen, faction, users);
                    if (plant != null)
                    {
                        CompRefuelable rf = plant.TryGetComp<CompRefuelable>();
                        if (rf != null) rf.Refuel(rf.Props.fuelCapacity);
                        int laid = 0;
                        ThingDef conduit = DefDatabase<ThingDef>.GetNamedSilentFail("PowerConduit");
                        if (conduit != null)
                            foreach (Thing u in users)
                            {
                                if ((u.Position - plant.Position).LengthHorizontal <= 5.5f) continue;
                                laid += Lay(ship, deck, conduit, faction, plant.Position, u.Position);
                            }
                        notes.Add(gen.label + (laid > 0 ? " and " + laid + " conduit" : "") + " for " + users.Count + " powered thing(s)");
                    }
                }
                if (notes.Count > 0) Log.Message("[Open Seas] " + ship.LabelShort + " made to work: " + string.Join(", ", notes.ToArray()) + ".");
            }
            catch (Exception e) { Log.Warning("[Open Seas] readying " + ship.LabelShort + ": " + e.Message); }
        }

        // A building of def's size on free deck as near as it can be to the middle of `near`.
        static Thing PlaceNear(Pawn ship, Map deck, ThingDef def, Faction faction, List<Thing> near)
        {
            Vector3 mid = Vector3.zero;
            foreach (Thing t in near) mid += t.Position.ToVector3Shifted();
            mid /= near.Count;
            IntVec3 best = IntVec3.Invalid; float bd = float.MaxValue;
            foreach (IntVec3 c in Decks.Cells(deck))
            {
                CellRect r = GenAdj.OccupiedRect(c, Rot4.North, def.size);
                bool ok = true;
                foreach (IntVec3 x in r)
                    if (!x.InBounds(deck) || Outside(ship, deck, x) || !x.Standable(deck) || x.GetFirstBuilding(deck) != null || x.GetFirstPawn(deck) != null || x.GetFirstItem(deck) != null || x.Roofed(deck) && def.building != null && def.building.isEdifice == false) { ok = false; break; }
                if (!ok) continue;
                float d = (c.ToVector3Shifted() - mid).sqrMagnitude;
                if (d < bd) { bd = d; best = c; }
            }
            if (!best.IsValid) return null;
            try
            {
                Thing t = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.DefaultStuffFor(def) : null);
                if (faction != null && t.def.CanHaveFaction) t.SetFaction(faction);
                return GenSpawn.Spawn(t, best, deck, Rot4.North);
            }
            catch (Exception e) { Log.Warning("[Open Seas] could not fit " + def.defName + ": " + e.Message); return null; }
        }

        // Conduit from a to b: along x, then along z, over whatever floor is there (it runs under walls too).
        static int Lay(Pawn ship, Map deck, ThingDef conduit, Faction faction, IntVec3 a, IntVec3 b)
        {
            int n = 0;
            IntVec3 c = a;
            var path = new List<IntVec3>();
            while (c.x != b.x) { c.x += Math.Sign(b.x - c.x); path.Add(c); }
            while (c.z != b.z) { c.z += Math.Sign(b.z - c.z); path.Add(c); }
            foreach (IntVec3 x in path)
            {
                if (!x.InBounds(deck) || Outside(ship, deck, x)) continue;
                if (x.GetThingList(deck).Any(t => t.def == conduit || t.TryGetComp<CompPower>() != null && t.def.building != null && t.def.EverTransmitsPower)) continue;
                try
                {
                    Thing t = ThingMaker.MakeThing(conduit, conduit.MadeFromStuff ? GenStuff.DefaultStuffFor(conduit) : null);
                    if (faction != null && t.def.CanHaveFaction) t.SetFaction(faction);
                    GenSpawn.Spawn(t, x, deck, Rot4.North);
                    n++;
                }
                catch { }
            }
            return n;
        }

        static bool IsRaft(Pawn ship) { return ship.def.defName.IndexOf("Raft", StringComparison.OrdinalIgnoreCase) >= 0; }

        // Ships already afloat: oars wrongly put on a bigger hull come off (it gets sails instead); raft oars that are not
        // on the rim, or face the wrong way, are refitted.
        // Once per ship, ever (it used to run again on every load, refuelling and refitting the ship each time).
        public static void Refit(Pawn ship)
        {
            if (ship == null || !ship.Spawned || ship.Faction == Faction.OfPlayer) return;
            if (!ShipsWorld.FirstTime(ship, "refit")) return;
            Map deck = Decks.DeckOf(ship);
            if (deck != null) MakeItWork(ship, deck, ship.Faction);
            ThingDef oarDef = DefDatabase<ThingDef>.GetNamedSilentFail("MVO_Oar");
            if (deck == null || oarDef == null) return;
            try
            {
                List<Thing> oars = deck.listerThings.ThingsOfDef(oarDef).ToList();
                if (oars.Count == 0) return;
                int removed = 0;
                if (!IsRaft(ship))
                {
                    foreach (Thing o in oars) { o.Destroy(DestroyMode.Vanish); removed++; }
                    EnsurePropulsion(ship, deck, ship.Faction);
                }
                else
                {
                    Outside(ship, deck, IntVec3.Invalid);
                    if (oobP == null) return;                                  // the hull's outline cannot be read: leave its oars be
                    foreach (Thing o in oars) if (!OnRim(ship, deck, o.Position, o.Rotation)) { o.Destroy(DestroyMode.Vanish); removed++; }
                    if (removed > 0 && CountOn(deck, "MVO_Oar") == 0) PlaceOars(ship, deck, ship.Faction, 2);
                }
                if (removed > 0) Log.Message("[Open Seas] " + ship.LabelShort + ": " + removed + " misplaced oar(s) taken off and the ship refitted.");
            }
            catch (Exception e) { Log.Warning("[Open Seas] refitting " + ship.LabelShort + ": " + e.Message); }
        }

        // The hull's own outline, as Vehicle Map Framework keeps it: cells outside the hull, and empty raft slots.
        static PropertyInfo oobP, expP, impP;
        internal static bool Outside(Pawn ship, Map deck, IntVec3 c)
        {
            try
            {
                if (oobP == null) { oobP = AccessTools.Property(ship.GetType(), "OutOfBoundsGrid"); expP = AccessTools.Property(ship.GetType(), "ExpandableGrid"); impP = AccessTools.Property(ship.GetType(), "ImpassableCellGrid"); }
                if (!c.InBounds(deck)) return true;
                BoolGrid oob = oobP == null ? null : oobP.GetValue(ship, null) as BoolGrid;
                if (oob != null && oob[c]) return true;
                BoolGrid exp = expP == null ? null : expP.GetValue(ship, null) as BoolGrid, imp = impP == null ? null : impP.GetValue(ship, null) as BoolGrid;
                return exp != null && imp != null && exp[c] && imp[c];
            }
            catch { return false; }
        }

        // An oar's spot: the cell behind it (against its facing) is outside the hull - it faces in toward the deck.
        static bool OnRim(Pawn ship, Map deck, IntVec3 c, Rot4 rot) { return rot.IsValid && Outside(ship, deck, c - rot.FacingCell); }

        static int PlaceOars(Pawn ship, Map deck, Faction faction, int count)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail("MVO_Oar");
            if (d == null) return 0;
            // the deck's long axis: oars go along the sides of it
            bool longX = Decks.Area(deck).Width > Decks.Area(deck).Height;
            var spots = new List<KeyValuePair<IntVec3, Rot4>>();
            foreach (IntVec3 c in Decks.Cells(deck))
            {
                if (Outside(ship, deck, c) || !c.Standable(deck) || c.GetFirstBuilding(deck) != null || c.GetFirstPawn(deck) != null) continue;
                foreach (Rot4 r in new[] { Rot4.North, Rot4.East, Rot4.South, Rot4.West })
                {
                    bool side = longX ? (r == Rot4.North || r == Rot4.South) : (r == Rot4.East || r == Rot4.West);
                    if (side && OnRim(ship, deck, c, r)) spots.Add(new KeyValuePair<IntVec3, Rot4>(c, r));
                }
            }
            if (spots.Count == 0) return 0;
            int done = 0;
            var used = new List<KeyValuePair<IntVec3, Rot4>>();
            IntVec3 mid = Decks.Mid(deck);
            for (int i = 0; i < count; i++)
            {
                // the first amidships; then the other side, opposite it
                KeyValuePair<IntVec3, Rot4> best = default(KeyValuePair<IntVec3, Rot4>); float bs = float.MinValue; bool any = false;
                foreach (var kv in spots)
                {
                    if (used.Any(u => u.Key == kv.Key)) continue;
                    float s = -(longX ? Mathf.Abs(kv.Key.x - mid.x) : Mathf.Abs(kv.Key.z - mid.z));
                    if (used.Count > 0 && kv.Value == used[used.Count - 1].Value) s -= 1000f;
                    if (s > bs) { bs = s; best = kv; any = true; }
                }
                if (!any) break;
                try
                {
                    Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
                    if (faction != null && t.def.CanHaveFaction) t.SetFaction(faction);
                    GenSpawn.Spawn(t, best.Key, deck, best.Value);
                    used.Add(best);
                    done++;
                }
                catch (Exception e) { Log.Warning("[Open Seas] could not fit an oar: " + e.Message); break; }
            }
            return done;
        }

        static int PlaceHelm(Map deck, Faction faction)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail("MVO_Helm");
            if (d == null) return 0;
            IntVec3 mid = Decks.Mid(deck);
            IntVec3 best = IntVec3.Invalid; float bd = float.MaxValue;
            foreach (IntVec3 c in Decks.Cells(deck))
            {
                if (!c.Standable(deck) || c.GetFirstBuilding(deck) != null || c.GetFirstPawn(deck) != null) continue;
                float dd = (c - mid).LengthHorizontalSquared;
                if (dd < bd) { bd = dd; best = c; }
            }
            if (!best.IsValid) return 0;
            try
            {
                Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
                if (faction != null && t.def.CanHaveFaction) t.SetFaction(faction);
                GenSpawn.Spawn(t, best, deck, Rot4.North);
                return 1;
            }
            catch (Exception e) { Log.Warning("[Open Seas] could not fit a helm: " + e.Message); return 0; }
        }

        // One mast on the centreline, under open sky, clear of everything around it.
        static int PlaceRig(Pawn ship, Map deck, Faction faction)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(LengthOf(ship) >= 12f ? "MVO_RigTwoTiered" : "MVO_RigOneTiered") ?? DefDatabase<ThingDef>.GetNamedSilentFail("MVO_RigOneTiered");
            if (d == null) return 0;
            bool longX = Decks.Area(deck).Width > Decks.Area(deck).Height;
            IntVec3 mid = Decks.Mid(deck);
            IntVec3 best = IntVec3.Invalid; float bs = float.MaxValue;
            foreach (IntVec3 c in Decks.Cells(deck))
            {
                if (Outside(ship, deck, c) || !c.Standable(deck) || c.Roofed(deck) || c.GetFirstBuilding(deck) != null || c.GetFirstPawn(deck) != null || c.GetFirstItem(deck) != null) continue;
                bool clear = true;
                foreach (IntVec3 n in GenAdj.CellsAdjacent8Way(new TargetInfo(c, deck))) if (!n.InBounds(deck) || Outside(ship, deck, n) || n.GetFirstBuilding(deck) != null) { clear = false; break; }
                if (!clear) continue;
                float off = longX ? Mathf.Abs(c.z - mid.z) : Mathf.Abs(c.x - mid.x);       // off the centreline
                float along = longX ? Mathf.Abs(c.x - mid.x) : Mathf.Abs(c.z - mid.z);
                float s = off * 10f + along;
                if (s < bs) { bs = s; best = c; }
            }
            if (!best.IsValid) return 0;
            try
            {
                Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
                if (faction != null && t.def.CanHaveFaction) t.SetFaction(faction);
                GenSpawn.Spawn(t, best, deck, Rot4.North);
                return 1;
            }
            catch (Exception e) { Log.Warning("[Open Seas] could not fit a rig: " + e.Message); return 0; }
        }

        public static bool CanMoveNow(Pawn ship) { return CanMove(ship); }

        // How much of her hull is left, 0..1 (Vehicle Framework's own figure); -1 when it cannot be read.
        static FieldInfo statHandlerF;
        static PropertyInfo healthPctP;
        public static float HullHealth(Pawn ship)
        {
            try
            {
                if (ship == null) return -1f;
                if (statHandlerF == null) statHandlerF = AccessTools.Field(ship.GetType(), "statHandler");
                object h = statHandlerF == null ? null : statHandlerF.GetValue(ship);
                if (h == null) return -1f;
                if (healthPctP == null) healthPctP = AccessTools.Property(h.GetType(), "HealthPercent");
                return healthPctP == null ? -1f : (float)healthPctP.GetValue(h, null);
            }
            catch { return -1f; }
        }

        // How many things she has on deck to sail by (sail rigs, oars, motors); -1 when that is not how she sails (an
        // Ocean Overhaul hull, a hull with no deck). ShipPhysics slows a ship that has lost some of them.
        public static int SailingGear(Pawn ship)
        {
            if (ship == null || OceanOverhaulShips.IsOV(ship)) return -1;
            Map deck = Decks.DeckOf(ship);
            if (deck == null) return -1;
            return CountOn(deck, "MVO_Oar") + CountOn(deck, "MVO_OutboardMotor") + Rigs.Sum(r => CountOn(deck, r));
        }

        static PropertyInfo canMoveP;
        static bool CanMove(Pawn ship)
        {
            if (canMoveP == null) canMoveP = AccessTools.Property(vehType, "CanMoveFinal") ?? AccessTools.Property(vehType, "CanMove");
            try { return canMoveP == null || (bool)canMoveP.GetValue(ship, null); } catch { return true; }
        }

        // Someone at the helm (or the oars): the crew aboard first, else a captain of its own.
        public static void EnsureCaptain(Pawn ship, Map deck, Faction faction, IEnumerable<PawnKindDef> kinds, PawnKindDef captainKind)
        {
            try
            {
                if (CanMove(ship)) return;
                Seat(ship, deck.mapPawns.AllPawnsSpawned.Where(p => p.RaceProps != null && p.RaceProps.Humanlike && !p.Downed && p.Faction == faction).ToList(), "Movement");
                if (CanMove(ship)) return;
                // A captain out of nowhere only for a ship with nobody of its own aboard at all, never in a fight for its
                // deck (boarders come only from those already aboard), and only ever once.
                if (HasOutsiders(ship) || Boarding.Involved(ship)) return;
                if (deck.mapPawns.AllPawnsSpawned.Any(p => p.Faction == faction && p.RaceProps != null && p.RaceProps.Humanlike && !p.Dead)) return;
                if (!ShipsWorld.FirstTime(ship, "captain")) return;
                Crew(ship, deck, faction, 1, kinds, captainKind);
                if (!CanMove(ship)) Log.Message("[Open Seas] " + ship.LabelShort + " still cannot move after crewing (it may need more hands than its roles allow, or fuel).");
            }
            catch (Exception e) { Log.Warning("[Open Seas] captaining " + ship.LabelShort + ": " + e.Message); }
        }

        public static List<Pawn> Crew(Pawn ship, Map deck, Faction faction, int count, IEnumerable<PawnKindDef> kinds, PawnKindDef captainKind)
        {
            var made = new List<Pawn>();
            var pool = kinds == null ? new List<PawnKindDef>() : kinds.Where(k => k != null).ToList();
            if (pool.Count == 0 && faction != null && faction.def.basicMemberKind != null) pool.Add(faction.def.basicMemberKind);
            if (pool.Count == 0) pool.Add(PawnKindDefOf.Villager);
            for (int i = 0; i < count; i++)
            {
                PawnKindDef k = i == 0 && captainKind != null ? captainKind : pool.RandomElement();
                Pawn p;
                try { p = PawnGenerator.GeneratePawn(new PawnGenerationRequest(k, faction, PawnGenerationContext.NonPlayer, -1, true)); }
                catch { continue; }
                IntVec3 c;
                if (!CellFinder.TryFindRandomCellNear(Decks.Mid(deck), deck, 8, x => Decks.On(deck, x) && x.Standable(deck) && x.GetFirstPawn(deck) == null, out c)) c = Decks.Mid(deck);
                GenSpawn.Spawn(p, c, deck);
                made.Add(p);
            }
            // the helm first (the ship's movement role), then the other seats, are taken from the deck, so the ship can move
            if (OceanOverhaulShips.IsOV(ship))
            {
                // an Ocean Overhaul ship: as many at the helm and the sails as it takes to sail, the rest stay on deck
                foreach (Pawn p in made.Where(x => x.RaceProps != null && x.RaceProps.Humanlike && !SlaveShips.Chattel(x)).ToList())
                {
                    if (CanMove(ship)) break;
                    Seat(ship, new List<Pawn> { p }, "Movement");
                }
            }
            else
            {
                Seat(ship, made.Where(p => p.RaceProps != null && p.RaceProps.Humanlike).ToList(), "Movement");
                Seat(ship, made.Where(p => p.RaceProps != null && p.RaceProps.Humanlike && p.Spawned).ToList(), null);
            }
            var onDeck = made.Where(p => p.Spawned && p.Map == deck).ToList();
            if (onDeck.Count > 0 && faction != null)
                try { LordMaker.MakeNewLord(faction, new LordJob_DefendPoint(Decks.Mid(deck), 6f, null, false, false), deck, onDeck); } catch { }
            return made;
        }

        static MethodInfo nextHandlerM, tryAddHandlerM;
        static Type handlingType;
        static void Seat(Pawn ship, List<Pawn> pawns, string role)
        {
            try
            {
                if (handlingType == null) handlingType = AccessTools.TypeByName("Vehicles.HandlingType");
                if (nextHandlerM == null && handlingType != null) nextHandlerM = AccessTools.Method(vehType, "GetNextAvailableHandler", new[] { handlingType });
                Type handlerType = AccessTools.TypeByName("Vehicles.VehicleRoleHandler");
                if (tryAddHandlerM == null && handlerType != null) tryAddHandlerM = AccessTools.Method(vehType, "TryAddPawn", new[] { typeof(Pawn), handlerType });
                foreach (Pawn p in pawns)
                {
                    if (!p.Spawned || (p.trader != null && p.trader.traderKind != null)) continue;      // the trader stays on deck to go ashore
                    if (role != null && nextHandlerM != null && tryAddHandlerM != null)
                    {
                        object h = nextHandlerM.Invoke(ship, new object[] { Enum.Parse(handlingType, role) });
                        if (h == null) return;
                        tryAddHandlerM.Invoke(ship, new object[] { p, h });
                    }
                    else
                    {
                        if (seatsP == null || tryAddM == null || (int)seatsP.GetValue(ship, null) <= 0) return;
                        tryAddM.Invoke(ship, new object[] { p });
                    }
                }
            }
            catch (Exception e) { Log.Warning("[Open Seas] crewing " + ship.LabelShort + ": " + e.Message); }
        }

        // Aboard but not of this ship: the colony's people, animals and prisoners, and anyone else's boarders. A ship
        // never sails off with them (its deck goes with it). Its own crew, its own prisoners and ghosts do not count;
        // nor do wild animals (they are put over the side when it goes).
        public static List<Pawn> Outsiders(Pawn ship)
        {
            var list = new List<Pawn>();
            foreach (Pawn p in CrewOf(ship))
            {
                if (p == null || p.Dead || Ghostly.IsGhost(p)) continue;
                if (WildAnimal(p)) continue;
                bool colony = p.Faction == Faction.OfPlayer || p.IsPrisonerOfColony || p.IsSlaveOfColony;
                if (!colony && ship.Faction != null && (p.Faction == ship.Faction || p.HostFaction == ship.Faction)) continue;
                list.Add(p);
            }
            return list;
        }

        public static bool HasOutsiders(Pawn ship) { return Outsiders(ship).Count > 0; }

        // A ship the colony is aboard with none of its own crew left standing (dead, downed, prisoners, or gone - the
        // ghost ship's ghosts vanish) is the colony's: Vehicle Framework lets only a ship's own faction take its helm,
        // oars and guns (and then wrongly says "incapable of violence").
        public static void ClaimAbandoned()
        {
            foreach (Map m in Find.Maps)
            {
                if (Decks.IsDeck(m)) continue;
                foreach (Pawn ship in m.mapPawns.AllPawnsSpawned.Where(p => Mover.IsVehicle(p) && p.Faction != Faction.OfPlayer).ToList())
                {
                    try
                    {
                        Map deck = Decks.DeckOf(ship);
                        if (deck == null) continue;
                        List<Pawn> all = CrewOf(ship);
                        bool ours = all.Any(p => p.Faction == Faction.OfPlayer && p.RaceProps != null && p.RaceProps.Humanlike && !p.Downed && !p.Dead);
                        if (!ours) continue;
                        bool theirs = all.Any(p => p.Faction != Faction.OfPlayer && p.Faction != null && (ship.Faction == null || p.Faction == ship.Faction || p.Faction.HostileTo(Faction.OfPlayer))
                            && p.RaceProps != null && p.RaceProps.Humanlike && !p.Dead && !p.Downed && !p.IsPrisoner && !Ghostly.IsGhost(p));
                        if (theirs) continue;
                        if (all.Any(Ghostly.IsGhost)) continue;                               // the ghosts still hold it
                        Faction was = ship.Faction;
                        ShipsWorld w = ShipsWorld.Get;
                        if (w != null) w.ships.RemoveAll(r => r.ship == ship);
                        try { Lord l = ship.GetLord(); if (l != null) l.RemovePawn(ship); } catch { }
                        ship.SetFaction(Faction.OfPlayer);
                        PirateShips.Halt(ship); ShipPhysics.CancelRam(ship);
                        Messages.Message(ship.LabelShortCap + (was == null ? "" : " of " + was.Name) + " is yours: none of its crew is left standing aboard.", ship, MessageTypeDefOf.PositiveEvent, false);
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] claiming a ship: " + e.Message, 0x51A9F778 ^ ship.thingIDNumber); }
                }
            }
        }

        static bool WildAnimal(Pawn p) { return p.Faction == null && p.RaceProps != null && p.RaceProps.Animal && p.HostFaction == null; }

        // Out of its seat in the hull (Vehicle Framework's own removal, so the seat is freed properly).
        static MethodInfo removePawnM;
        public static void Unseat(Pawn ship, Pawn p)
        {
            try
            {
                if (removePawnM == null) removePawnM = AccessTools.Method(vehType, "RemovePawn", new[] { typeof(Pawn) });
                if (removePawnM != null) removePawnM.Invoke(ship, new object[] { p });
            }
            catch (Exception e) { Log.Warning("[Open Seas] unseating " + p.LabelShort + ": " + e.Message); }
        }

        // Those aboard who sail with the ship: everyone but the colony's own (colonists who came aboard, and the
        // colony's prisoners and slaves). These are the ones who change sides with it.
        public static List<Pawn> ShipsPeople(Pawn ship)
        {
            return CrewOf(ship).Where(p => p.Faction != Faction.OfPlayer && !p.IsPrisonerOfColony && !p.IsSlaveOfColony && p.HostFaction != Faction.OfPlayer).ToList();
        }

        public static List<Pawn> CrewOf(Pawn ship)
        {
            var list = new List<Pawn>();
            Map deck = Decks.DeckOf(ship);
            if (deck != null) list.AddRange(deck.mapPawns.AllPawnsSpawned.Where(p => p != ship && !Mover.IsVehicle(p)));
            try
            {
                IList aboard = aboardP == null ? null : aboardP.GetValue(ship, null) as IList;
                if (aboard != null) foreach (object o in aboard) { Pawn p = o as Pawn; if (p != null && !list.Contains(p)) list.Add(p); }
            }
            catch { }
            return list;
        }

        // Military pontoons carry an aircraft if any mod has one.
        public static void TryPlane(Pawn ship, Faction faction)
        {
            try
            {
                Map deck = Decks.DeckOf(ship);
                if (deck == null) return;
                Type vdef = AccessTools.TypeByName("Vehicles.VehicleDef");
                FieldInfo typeF = vdef == null ? null : AccessTools.Field(vdef, "type");
                if (typeF == null) return;
                var planes = DefDatabase<ThingDef>.AllDefsListForReading.Where(d => vdef.IsInstanceOfType(d) && typeF.GetValue(d).ToString() == "Air" && d.size.x <= 7 && d.size.z <= 7).ToList();
                if (planes.Count == 0) return;
                ThingDef pd = planes.RandomElement();
                Pawn plane = generateM.Invoke(null, new object[] { pd, faction }) as Pawn;
                if (plane == null) return;
                foreach (IntVec3 c in Decks.Cells(deck).InRandomOrder())
                {
                    CellRect r = GenAdj.OccupiedRect(c, Rot4.North, pd.size);
                    if (!r.Cells.All(x => x.InBounds(deck) && x.Standable(deck) && x.GetFirstBuilding(deck) == null && x.GetFirstPawn(deck) == null)) continue;
                    GenSpawn.Spawn(plane, c, deck, Rot4.North);
                    return;
                }
            }
            catch (Exception e) { Log.Warning("[Open Seas] no aircraft on the pontoon: " + e.Message); }
        }

        // Leaving the map: everyone aboard goes with the ship.
        public static void Depart(Pawn ship)
        {
            if (ship == null || ship.Destroyed) return;
            List<Pawn> outsiders = Outsiders(ship);
            if (outsiders.Count > 0)
            {
                Log.Message("[Open Seas] " + ship.LabelShort + " did not leave: " + string.Join(", ", outsiders.Select(p => p.LabelShort).ToArray()) + " aboard.");
                return;
            }
            try { ShipContracts.Left(ship); } catch { }
            // wild animals that wandered aboard go over the side
            Map sea = ship.Map;
            CellRect hull = ship.OccupiedRect();
            foreach (Pawn a in CrewOf(ship).Where(WildAnimal).ToList())
            {
                try
                {
                    IntVec3 c;
                    if (sea == null || !CellFinder.TryFindRandomCellNear(ship.Position, sea, Mathf.CeilToInt(LengthOf(ship)) + 4, x => !hull.Contains(x) && x.Walkable(sea) && Decks.DeckOf(ship) != null, out c)) continue;
                    if (a.Spawned) a.DeSpawn(DestroyMode.Vanish);
                    GenSpawn.Spawn(a, c, sea);
                }
                catch { }
            }
            foreach (Pawn p in CrewOf(ship))
            {
                try
                {
                    Lord l = p.GetLord(); if (l != null) l.RemovePawn(p);
                    if (p.Spawned) p.DeSpawn();
                    if (!Find.WorldPawns.Contains(p) && p.ParentHolder == null) Find.WorldPawns.PassToWorld(p, RimWorld.Planet.PawnDiscardDecideMode.Decide);
                }
                catch { }
            }
            try { Lord sl = ship.GetLord(); if (sl != null) sl.RemovePawn(ship); } catch { }
            ship.Destroy(DestroyMode.Vanish);
        }
    }

    // ================================================================== behaviour
    public static class ShipBrains
    {
        public static ShipRecord Register(Pawn ship, ShipRole role)
        {
            ShipsWorld w = ShipsWorld.Get;
            if (w == null || ship == null) return null;
            ShipRecord r = w.RecordOf(ship);
            if (r == null) { r = new ShipRecord { ship = ship }; w.ships.Add(r); }
            r.role = role; r.stage = 0; r.timer = 0; r.born = Find.TickManager.TicksGame;
            if (!r.entry.IsValid) r.entry = ship.Position;
            r.lastHarm = ship.mindState == null ? -1 : ship.mindState.lastHarmTick;
            return r;
        }

        static void Go(Pawn ship, IntVec3 cell) { PirateShips.Sail(ship, cell); }
        static bool Moving(Pawn ship) { return PirateShips.IsMoving(ship); }

        // ---- stuck: a ship that should be under way and has not moved for a while gets what it lacks and a push
        class Watch { public IntVec3 pos; public int since, tries; public bool told; }
        static readonly Dictionary<int, Watch> watch = new Dictionary<int, Watch>();
        static readonly Dictionary<int, int> caughtLeaving = new Dictionary<int, int>();

        static bool WantsToMove(ShipRecord r, int now)
        {
            switch (r.role)
            {
                case ShipRole.Leaving: case ShipRole.Fleeing: case ShipRole.Passer: case ShipRole.Military: case ShipRole.RoyalLeader: case ShipRole.Kamikaze:
                    return !ShipPhysics.Exiting(r.ship) && !ShipSpawner.HasOutsiders(r.ship);
                case ShipRole.Trader: case ShipRole.Refugee: case ShipRole.Raider:
                    return r.stage <= 1 && r.dock.IsValid && !AtDock(r, Moving(r.ship));
                case ShipRole.Fisher: return r.stage <= 1;
                case ShipRole.NetFisher: return r.stage == 1;
                case ShipRole.Wanderer: return now >= r.timer + 300;
                case ShipRole.Escort: return r.leader != null && r.leader.Spawned && (r.ship.Position - r.leader.Position).LengthHorizontal > 30f;
                default: return false;
            }
        }

        static bool Unstick(ShipRecord r, Map map, int now)
        {
            Pawn ship = r.ship;
            Watch w;
            if (!watch.TryGetValue(ship.thingIDNumber, out w)) { w = new Watch { pos = ship.Position, since = now }; watch[ship.thingIDNumber] = w; }
            bool moved = ship.Position != w.pos;
            if (moved || !WantsToMove(r, now)) { if (moved) w.tries = 0; w.pos = ship.Position; w.since = now; return false; }
            if (now - w.since < 900) return false;
            w.since = now; w.tries++;
            Map deck = Decks.DeckOf(ship);
            bool couldMove = ShipSpawner.CanMoveNow(ship);
            if (!w.told)
            {
                w.told = true;
                Log.Message("[Open Seas] " + ship.LabelShort + " (" + r.role + ", stage " + r.stage + ") has sat still 15 s when it should be under way: can move " + couldMove
                    + ", under way " + Moving(ship) + ", crew aboard " + (deck == null ? 0 : deck.mapPawns.AllPawnsSpawned.Count(p => p.RaceProps != null && p.RaceProps.Humanlike))
                    + ", goal " + (r.exit.IsValid ? "exit " + r.exit : r.dock.IsValid ? "dock " + r.dock : r.goal.IsValid ? "spot " + r.goal : "none") + "; fitting it out and moving it on.");
            }
            if (deck != null)
            {
                ShipSpawner.EnsurePropulsion(ship, deck, ship.Faction);
                ShipSpawner.EnsureCaptain(ship, deck, ship.Faction, null, null);
            }
            PirateShips.ClearCourse(ship);
            // a ship coming in that has stopped short of its spot, but near it: where it lies is its spot
            if ((r.role == ShipRole.Trader || r.role == ShipRole.Refugee || r.role == ShipRole.Raider) && r.stage <= 1 && r.dock.IsValid
                && (ship.Position - r.dock).LengthHorizontal <= 14f + ShipSpawner.LengthOf(ship) / 2f)
            {
                r.dock = ship.Position;
                Log.Message("[Open Seas] " + ship.LabelShort + " cannot come nearer the shore: it lies where it is, at " + ship.Position + ".");
                return true;
            }
            // give up what cannot be reached
            if (w.tries >= 3 && (r.role == ShipRole.Trader || r.role == ShipRole.Refugee) && r.stage <= 1)
            {
                MarkBadDock(r.dock);
                r.slot++;
                if (r.slot >= 2) { Log.Message("[Open Seas] " + ship.LabelShort + " could not come in to the shore at two spots: it passes by."); r.role = ShipRole.Passer; r.stage = 0; }
                else { Log.Message("[Open Seas] " + ship.LabelShort + " cannot get to its spot at " + r.dock + ": it looks for another."); r.stage = 0; r.dock = IntVec3.Invalid; }
                w.tries = 0;
            }
            // on her way off the map and caught (land or a cut-off bay in the way): the nearest exit she has open sea all
            // the way to; caught four times on the way out (her short hops reset `tries`, so counted apart), she slips away
            if (r.role == ShipRole.Leaving || r.role == ShipRole.Passer || r.role == ShipRole.Fleeing || r.role == ShipRole.Military || r.role == ShipRole.RoyalLeader)
            {
                int n; caughtLeaving.TryGetValue(ship.thingIDNumber, out n);
                caughtLeaving[ship.thingIDNumber] = ++n;
                if (n >= 4 && !ShipSpawner.HasOutsiders(ship))
                {
                    Log.Message("[Open Seas] " + ship.LabelShort + " could not find its way off the map from " + ship.Position + ": it slips away.");
                    caughtLeaving.Remove(ship.thingIDNumber); watch.Remove(ship.thingIDNumber);
                    ShipSpawner.Depart(ship);
                    return true;
                }
                IntVec3 e = ClearExit(map, ship, -1, false);
                if (e.IsValid) r.exit = e;
                else if (w.tries >= 3) r.exit = r.role == ShipRole.Fleeing ? ShipSpawner.NearestEdge(map, ship.Position) : ExitFor(r, map);
            }
            // a short hop out of wherever it is caught, then its own business resumes
            IntVec3 c;
            if (CruiseSpot(map, ship, 12f, 30f, out c) || SeaSpot(map, ship.Position, 8f, 22f, out c)) Go(ship, c);
            r.timer = now + 240;
            return true;
        }

        public static void Think(ShipRecord r)
        {
            Pawn ship = r.ship;
            if (ship == null || !ship.Spawned || ship.Dead) return;
            Map map = ship.Map;
            int now = Find.TickManager.TicksGame;
            try { ShipSpawner.Refit(ship); } catch { }
            try { if (Unstick(r, map, now)) return; } catch (Exception e) { Log.ErrorOnce("[Open Seas] unsticking a ship: " + e.Message, 0x51A9F777); }

            // ---- attacked?
            int harm = r.role == ShipRole.Hostile || r.role == ShipRole.Ghost || r.role == ShipRole.Kamikaze ? 0 : Harmed(r);
            if (r.role == ShipRole.Fleeing && PirateShips.BrokeOff(ship)) harm = 0;      // broke off a fight, badly holed: shot at again, she only runs
            if (harm != 0 && ShipContracts.KeepsCourse(ship, harm)) harm = 0;            // crossing on a contract: she holds her course (ShipContracts.cs)
            if (harm == 2 && (r.role == ShipRole.Trader || r.role == ShipRole.Refugee) && r.stage >= 2) return;   // its trader is ashore: it waits for it
            if (harm == 2)
            {
                // attacked by someone else: warships and escorts stand and fight (their guns answer on their own); the rest run
                if (r.role != ShipRole.Escort && r.role != ShipRole.Military && r.role != ShipRole.Fleeing && r.role != ShipRole.Leaving)
                { r.role = ShipRole.Fleeing; r.exit = ShipSpawner.NearestEdge(map, ship.Position); r.stage = 0; }
                return;
            }
            if (harm == 1)
            {
                bool flee = r.role == ShipRole.RoyalLeader || (r.role != ShipRole.Escort && Rand.Chance(0.4f));
                if (flee) { r.role = ShipRole.Fleeing; r.exit = ShipSpawner.NearestEdge(map, ship.Position); r.stage = 0; Messages.Message(ship.LabelShortCap + " is fleeing.", ship, MessageTypeDefOf.NeutralEvent, false); }
                else TurnHostile(r);
                // the escorts of an attacked flagship fight for it
                ShipsWorld w = ShipsWorld.Get;
                if (w != null) foreach (ShipRecord e in w.ships.Where(x => x.role == ShipRole.Escort && x.leader == ship).ToList()) TurnHostile(e);
                return;
            }

            switch (r.role)
            {
                case ShipRole.Trader: Trader(r, map, now); break;
                case ShipRole.Wanderer: Wander(r, map, now, 4 + r.ship.thingIDNumber % 4); break;
                case ShipRole.Fisher: Fish(r, map, now); if (r.stage == 2) ShipWork.RodFish(r, map, now); break;
                case ShipRole.NetFisher: ShipWork.NetFish(r, map, now); break;
                case ShipRole.Raider: ShipWork.Raid(r, map, now); break;
                case ShipRole.Passer:
                case ShipRole.Military:
                case ShipRole.RoyalLeader: Pass(r, map, now); break;
                case ShipRole.Escort: Escort(r, map, now); break;
                case ShipRole.Refugee: Trader(r, map, now); break;
                case ShipRole.Fleeing:
                case ShipRole.Leaving: Leave(r, map, now); break;
                case ShipRole.Ghost: Ghost(r, map, now); break;
                case ShipRole.Kamikaze: ShipPhysics.Kamikaze(r, map, now); break;
                case ShipRole.Hostile: break;            // PirateShips sails it
            }
        }

        static void Ghost(ShipRecord r, Map map, int now)
        {
            r.lastSeen = r.ship.Position; r.lastMap = map;
            GhostShip.Think(r, map, now);
        }

        static void GhostOld(ShipRecord r, Map map, int now)
        {
            Pawn ship = r.ship;
            foreach (Pawn g in ShipSpawner.CrewOf(ship))
                if (g.Faction != Faction.OfPlayer && g.RaceProps != null && g.RaceProps.Humanlike && !Ghostly.IsGhost(g)) { ShipEncounters.Haunt(g); try { if (g.Drawer != null) g.Drawer.renderer.SetAllGraphicsDirty(); } catch { } }
            Map deck = Decks.DeckOf(ship);
            if (deck != null && deck.mapPawns.AllPawnsSpawned.Any(p => p.Faction == Faction.OfPlayer && !Mover.IsVehicle(p)))
            {
                foreach (Pawn g in ShipSpawner.CrewOf(ship).Where(p => p.Faction != Faction.OfPlayer).ToList())
                {
                    try { if (g.Spawned) FleckMaker.ThrowSmoke(g.DrawPos, g.Map, 1.5f); g.Destroy(DestroyMode.Vanish); } catch { }
                }
                try { ship.SetFaction(Faction.OfPlayer); PirateShips.Halt(ship); } catch { }
                ShipsWorld.Get.ships.Remove(r);
                Messages.Message("Whoever was at the helm of " + ship.LabelShort + " is gone. The ship is yours to take.", ship, MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            if (now > r.born + 180000) { r.role = ShipRole.Leaving; r.exit = ExitFor(r, map); return; }
            if (Moving(ship) || now < r.timer) return;
            IntVec3 c;
            if (CruiseSpot(map, ship, 80f, 200f, out c) || CruiseSpot(map, ship, 25f, 60f, out c)) Go(ship, c);
            r.timer = now + Rand.Range(1500, 4000);
        }

        // 0: not harmed since last look - 1: harmed by the colony - 2: harmed by someone else (pirates, a monster)
        static int Harmed(ShipRecord r)
        {
            int byPlayer = -1, byOther = -1;
            var all = ShipSpawner.CrewOf(r.ship); all.Add(r.ship);
            foreach (Pawn p in all)
            {
                int t;
                if (ShipWork.HarmByPlayer.TryGetValue(p.thingIDNumber, out t) && t > byPlayer) byPlayer = t;
                if (ShipWork.HarmByOther.TryGetValue(p.thingIDNumber, out t) && t > byOther) byOther = t;
            }
            int last = r.lastHarm;
            r.lastHarm = Math.Max(last, Math.Max(byPlayer, byOther));
            if (byPlayer > last && byPlayer > r.born + 60) return 1;
            if (byOther > last && byOther > r.born + 60) return 2;
            return 0;
        }

        // ---- fight: the ship and its crew turn hostile (their own side if it already is, else pirates)
        public static void TurnHostile(ShipRecord r)
        {
            Pawn ship = r.ship;
            if (ship == null || ship.Destroyed) return;
            Faction f = ship.Faction;
            if (f == null || !f.HostileTo(Faction.OfPlayer))
                f = Find.FactionManager.AllFactionsListForReading.Where(x => !x.IsPlayer && !x.defeated && !x.Hidden && x.def.humanlikeFaction && x.HostileTo(Faction.OfPlayer))
                    .OrderByDescending(x => x.def.permanentEnemy ? 1 : 0).FirstOrDefault();
            if (f == null) { r.role = ShipRole.Fleeing; r.exit = ShipSpawner.NearestEdge(ship.Map, ship.Position); return; }
            if (r.flag == null && ship.Faction != null && ship.Faction != f && !ship.Faction.IsPlayer) r.flag = ship.Faction;   // still flies its own colours
            foreach (Pawn p in ShipSpawner.ShipsPeople(ship))
            {
                try { Lord l = p.GetLord(); if (l != null) l.RemovePawn(p); if (p.Faction != f) p.SetFaction(f); } catch { }
            }
            try { if (ship.Faction != f) ship.SetFaction(f); } catch { }
            Map deck = Decks.DeckOf(ship);
            var onDeck = ShipSpawner.ShipsPeople(ship).Where(p => p.Spawned && p.Map == deck && p.Faction == f).ToList();
            if (deck != null && onDeck.Count > 0) try { LordMaker.MakeNewLord(f, new LordJob_DefendPoint(Decks.Mid(deck), 6f, null, false, false), deck, onDeck); } catch { }
            r.role = ShipRole.Hostile;
            Messages.Message(ship.LabelShortCap + " turns on you.", ship, MessageTypeDefOf.ThreatSmall, false);
        }

        // Where a ship leaves by when its business is done: across the sea from where it came in (a ship that sailed in
        // from the east goes out to the west). Fleeing ships make for the nearest edge instead.
        public static IntVec3 ExitFor(ShipRecord r, Map map)
        {
            IntVec3 from = r.entry.IsValid && r.entry.InBounds(map) ? r.entry : r.ship.Position;
            IntVec3 e = ShipSpawner.OppositeEdge(map, from);
            // land (or a cut-off bay) between her and that exit: the farthest exit she has open sea all the way to
            if (e.IsValid && r.ship != null && r.ship.Spawned && !ClearRun(map, r.ship.Position.ToVector3Shifted(), ShipSpawner.EdgeGoal(map, e, r.ship).ToVector3Shifted()))
            {
                IntVec3 c = ClearExit(map, r.ship, ShipSpawner.SideOf(map, from), true);
                if (c.IsValid) e = c;
            }
            return e.IsValid ? e : ShipSpawner.NearestEdge(map, r.ship.Position);
        }

        // An exit (on an open side of the sea, not `avoidSide`) the ship has open sea all the way to in a straight run
        // from where she lies: the farthest such, or the nearest. Invalid if there is none.
        static IntVec3 ClearExit(Map map, Pawn ship, int avoidSide, bool farthest)
        {
            CellRect ring = ShipSpawner.SeaBounds(map).ContractedBy(7);
            IntVec3 at = ship.Position;
            Vector3 from = at.ToVector3Shifted();
            var cands = new List<IntVec3>();
            foreach (IntVec3 e in ring.EdgeCells)
            {
                int s = ShipSpawner.SideOf(map, e);
                if (s != avoidSide && ShipSpawner.SideOpen(map, s)) cands.Add(e);
            }
            cands.Sort((a, b) => (farthest ? -1 : 1) * (a - at).LengthHorizontalSquared.CompareTo((b - at).LengthHorizontalSquared));
            for (int i = 0; i < cands.Count; i += 2)                          // every other cell is plenty
            {
                IntVec3 e = cands[i];
                if (ShipSpawner.OpenWater(map, e, 4) && ClearRun(map, from, ShipSpawner.EdgeGoal(map, e, ship).ToVector3Shifted())) return e;
            }
            return IntVec3.Invalid;
        }

        // ---- leaving: to an edge, and off the map
        static readonly Dictionary<int, int> waitTold = new Dictionary<int, int>();

        // Ships that came in together (a fleet, a convoy, a flagship and its escorts, a fishing fleet): never harm
        // each other - same side, arrived at the same moment, or sailing with the same flagship.
        public static bool Convoy(Pawn a, Pawn b)
        {
            if (a == null || b == null || a.Faction != b.Faction || a.Faction == null || a.Faction == Faction.OfPlayer) return false;
            ShipsWorld w = ShipsWorld.Get;
            if (w == null) return false;
            ShipRecord ra = w.RecordOf(a), rb = w.RecordOf(b);
            if (ra == null || rb == null) return false;
            if (ra.leader == b || rb.leader == a || (ra.leader != null && ra.leader == rb.leader)) return true;
            return Math.Abs(ra.born - rb.born) <= 120;
        }

        static void Leave(ShipRecord r, Map map, int now)
        {
            Pawn ship = r.ship;
            if (ShipPhysics.Exiting(ship)) return;
            if (!r.exit.IsValid) r.exit = ExitFor(r, map);
            if (!r.exit.IsValid) return;
            // at the sea's edge (the real one: on a stacked map the sea is one band of it): it sails on, off the map
            // over the exit's own edge only - never the edge it happens to be passing
            int side = ShipSpawner.SideOf(map, r.exit);
            if (ShipSpawner.GapTo(map, ship, side) <= 6 && ShipSpawner.HasOutsiders(ship))
            {
                int told;
                if (!waitTold.TryGetValue(ship.thingIDNumber, out told) || now - told > 15000)
                {
                    waitTold[ship.thingIDNumber] = now;
                    List<Pawn> who = ShipSpawner.Outsiders(ship);
                    Messages.Message(ship.LabelShortCap + " will not sail off while " + who[0].LabelShort + (who.Count > 1 ? " and " + (who.Count - 1) + " other(s) are" : " is") + " aboard.", new LookTargets(who[0]), MessageTypeDefOf.NeutralEvent, false);
                }
                return;
            }
            if (ShipSpawner.GapTo(map, ship, side) <= 6)
            {
                ShipPhysics.SailOff(ship, ShipSpawner.SideDir(side), () => ShipSpawner.Depart(ship));
                return;
            }
            if (!Moving(ship) && now >= r.timer) { Go(ship, ShipSpawner.EdgeGoal(map, r.exit, ship)); r.timer = now + 300; }
        }

        static void Pass(ShipRecord r, Map map, int now)
        {
            if (r.stage == 0)
            {
                r.exit = ExitFor(r, map);
                r.stage = 1;
            }
            if (!r.exit.IsValid) { r.role = ShipRole.Leaving; return; }
            Leave(r, map, now);
        }

        // A ship's next leg, the way a ship sails: a long straight run, mostly ahead of where it is pointing (within 35
        // degrees of its heading), with an occasional deliberate turn; failing ahead, a wider turn; turning right round
        // only for a long run that is worth it. The whole run must be open sea. Kept within `leash` of `anchor` when given (it turns back toward it).
        public static bool CruiseSpot(Map map, Pawn ship, float minR, float maxR, out IntVec3 cell, IntVec3 anchor, float leash)
        {
            cell = IntVec3.Invalid;
            Vector2 h = ShipPhysics.HeadingOf(ship);
            float hd = Mathf.Atan2(h.x, h.y) * Mathf.Rad2Deg;
            Vector3 from = ship.Position.ToVector3Shifted();
            if (anchor.IsValid && leash > 0f && (ship.Position - anchor).LengthHorizontal > leash)
            {
                Vector3 to = anchor.ToVector3Shifted() - from;
                hd = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
            }
            // Now and then a ship changes course on purpose, not only when the way ahead is closed: about one leg in
            // eight a real turn (35 to 80 degrees), about one in twenty-five turning back (100 or more, and only for a long
            // run). Not when it is being called back toward its home waters.
            CellRect seaR = ShipSpawner.SeaBounds(map);
            float cross = Mathf.Min(minR, 0.5f * Mathf.Min(seaR.Width, seaR.Height));
            bool leashed = anchor.IsValid && leash > 0f && (ship.Position - anchor).LengthHorizontal > leash;
            float roll = leashed ? 1f : Rand.Value;
            if (roll < 0.12f)
            {
                bool back = roll < 0.04f;
                float lo = back ? Mathf.Max(minR, 55f) : minR, hi = Mathf.Max(lo + 5f, maxR);
                for (int k = 0; k < 24; k++)
                {
                    float turnBy = back ? Rand.Range(100f, 180f) : Rand.Range(35f, 80f);
                    float a = hd + (Rand.Bool ? turnBy : -turnBy);
                    float d = Reach(map, from, a);                                    // every leg runs right across the sea
                    if (d < cross) continue;                                          // that way the sea ends too soon
                    Vector3 p = from + new Vector3(Mathf.Sin(a * Mathf.Deg2Rad), 0f, Mathf.Cos(a * Mathf.Deg2Rad)) * d;
                    IntVec3 c = p.ToIntVec3();
                    if (!ShipSpawner.OpenWater(map, c, 4) || !ClearRun(map, from, p)) continue;
                    cell = c;
                    return true;
                }
            }
            float[] spreads = { 35f, 80f, 180f };
            for (int pass = 0; pass < spreads.Length; pass++)
            {
                float lo = pass == 2 ? Mathf.Max(minR, 55f) : minR, hi = Mathf.Max(lo + 5f, maxR);
                IntVec3 best = IntVec3.Invalid; float bestTurn = float.MaxValue;
                for (int k = 0; k < 24; k++)
                {
                    float a = hd + Rand.Range(-spreads[pass], spreads[pass]);
                    float d = Reach(map, from, a);                                    // every leg runs right across the sea
                    if (d < cross) continue;                                          // that way the sea ends too soon
                    Vector3 p = from + new Vector3(Mathf.Sin(a * Mathf.Deg2Rad), 0f, Mathf.Cos(a * Mathf.Deg2Rad)) * d;
                    IntVec3 c = p.ToIntVec3();
                    if (!ShipSpawner.OpenWater(map, c, 4) || !ClearRun(map, from, p)) continue;
                    float turn = Mathf.Abs(Mathf.DeltaAngle(hd, a));
                    if (turn < bestTurn) { bestTurn = turn; best = c; }
                }
                if (best.IsValid) { cell = best; return true; }
            }
            return false;
        }

        // How far a ship can run from `from` on bearing `deg` before it is 10 cells off the sea's edge.
        static float Reach(Map map, Vector3 from, float deg)
        {
            CellRect sea = ShipSpawner.SeaBounds(map).ContractedBy(10);
            float dx = Mathf.Sin(deg * Mathf.Deg2Rad), dz = Mathf.Cos(deg * Mathf.Deg2Rad);
            float tx = dx > 0.001f ? (sea.maxX - from.x) / dx : dx < -0.001f ? (sea.minX - from.x) / dx : float.MaxValue;
            float tz = dz > 0.001f ? (sea.maxZ - from.z) / dz : dz < -0.001f ? (sea.minZ - from.z) / dz : float.MaxValue;
            return Mathf.Max(0f, Mathf.Min(tx, tz));
        }

        public static bool CruiseSpot(Map map, Pawn ship, float minR, float maxR, out IntVec3 cell) { return CruiseSpot(map, ship, minR, maxR, out cell, IntVec3.Invalid, 0f); }

        // open sea all the way along a straight run
        static bool ClearRun(Map map, Vector3 a, Vector3 b)
        {
            float len = (b - a).magnitude;
            for (float t = 4f; t < len; t += 3f)
                if (!ShipSpawner.OpenWater(map, Vector3.Lerp(a, b, t / len).ToIntVec3(), 2)) return false;
            return true;
        }

        static void Wander(ShipRecord r, Map map, int now, int legsWanted)
        {
            // Under way she is left alone until she nears the end of her run. Then, two runs in three, her next is set
            // while she still has way on and she stands straight on into it; the third she lies to a while where it ends
            // (stage 1: she means to lie to at the end of the run she is on).
            bool moving = Moving(r.ship);
            if (moving && (r.stage == 1 || now < r.timer || !PirateShips.Nearing(r.ship, 10f + ShipSpawner.LengthOf(r.ship) * 0.3f))) return;
            if (!moving)
            {
                if (r.stage == 1) { r.stage = 0; r.timer = now + Rand.Range(900, 2400); }
                if (now < r.timer) return;
            }
            if (r.legs >= Math.Max(2, r.slot > 0 ? r.slot : legsWanted)) { r.role = ShipRole.Leaving; r.exit = ExitFor(r, map); r.stage = 0; return; }
            IntVec3 c;
            if (CruiseSpot(map, r.ship, 100f, 300f, out c) || CruiseSpot(map, r.ship, 30f, 70f, out c)) Go(r.ship, c);
            r.legs++;
            r.stage = Rand.Chance(0.35f) ? 1 : 0;
            r.timer = now + 180;
        }

        static void Fish(ShipRecord r, Map map, int now)
        {
            if (r.stage == 0)
            {
                IntVec3 c;
                if ((CruiseSpot(map, r.ship, 60f, 150f, out c) || CruiseSpot(map, r.ship, 20f, 50f, out c))) { Go(r.ship, c); r.goal = c; }
                r.stage = 1; r.timer = now + 600;
                return;
            }
            if (r.stage == 1 && !Moving(r.ship) && now >= r.timer) { r.stage = 2; r.timer = now + Rand.Range(2500, 5000); return; }    // lying to, fishing
            if (r.stage == 2 && now >= r.timer)
            {
                ShipWork.StopRods(r.ship);
                // on to other fishing grounds a few times, then home
                if (r.legs < 2 + r.ship.thingIDNumber % 3) { r.legs++; r.stage = 0; return; }
                r.role = ShipRole.Leaving; r.exit = ExitFor(r, map);
            }
        }

        static void Escort(ShipRecord r, Map map, int now)
        {
            Pawn lead = r.leader;
            if (lead == null || lead.Destroyed || !lead.Spawned || lead.Map != map)
            {
                ShipRecord lr = lead == null ? null : ShipsWorld.Get.RecordOf(lead);
                r.role = ShipRole.Leaving; r.exit = ExitFor(r, map); return;
            }
            if (now < r.timer) return;
            r.timer = now + 120;
            // formation: behind the flagship, to either side - by the way she is really heading, and, while she is
            // under way, sailing for where that station will be a dozen cells on, so the escort keeps way on alongside
            // instead of running to where the flagship was, stopping, and starting again
            Vector2 h2 = ShipPhysics.HeadingOf(lead);
            Vector3 heading = new Vector3(h2.x, 0f, h2.y);
            Vector3 side = new Vector3(heading.z, 0f, -heading.x);
            int rank = r.slot;
            float myLen = ShipSpawner.LengthOf(r.ship), myWid = ShipSpawner.WidthOf(r.ship);
            float back = ShipSpawner.LengthOf(lead) / 2f + myLen / 2f + 8f + (rank / 2) * (myLen + 8f);
            float lat = (rank % 2 == 0 ? 1f : -1f) * (ShipSpawner.WidthOf(lead) / 2f + myWid / 2f + 8f);
            bool leadUnder = Moving(lead);
            IntVec3 want = (lead.Position.ToVector3Shifted() + heading * ((leadUnder ? 12f : 0f) - back) + side * lat).ToIntVec3();
            IntVec3 cell;
            if (!PirateShipsWater(map, want, 8, out cell, r.ship)) return;
            if ((r.ship.Position - cell).LengthHorizontal > (leadUnder ? 5f : 8f)) Go(r.ship, cell);
        }

        static bool PirateShipsWater(Map map, IntVec3 c, int radius, out IntVec3 found, Pawn self)
        {
            found = IntVec3.Invalid;
            if (!ShipSpawner.InSea(map, c)) c = ShipSpawner.ClampSea(map, c, 3);
            float len = ShipSpawner.LengthOf(self);
            foreach (IntVec3 x in GenRadial.RadialCellsAround(c, radius, true))
                if (ShipSpawner.OpenWater(map, x, 2) && ShipSpawner.ClearOfShips(map, x, len, self)) { found = x; return true; }
            return false;
        }

        public static bool SeaSpot(Map map, IntVec3 from, float minR, float maxR, out IntVec3 cell)
        {
            cell = IntVec3.Invalid;
            for (int k = 0; k < 30; k++)
            {
                float a = Rand.Range(0f, Mathf.PI * 2f), d = Rand.Range(minR, maxR);
                IntVec3 c = (from.ToVector3Shifted() + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * d).ToIntVec3();
                if (ShipSpawner.OpenWater(map, c, 4)) { cell = c; return true; }
            }
            return false;
        }

        // ================================================================== traders (and refugees: they come in the same way)
        // stages: 0 find a dock - 1 sailing there - 2 trader ashore - 3 trader walking back - 4 leaving
        static void Trader(ShipRecord r, Map map, int now)
        {
            Pawn ship = r.ship;
            switch (r.stage)
            {
                case 0:
                    IntVec3 dock, board;
                    if (!FindDock(map, out dock, out board, ship))
                    {
                        // no shore to come to: the ship passes by
                        Log.Message("[Open Seas] " + ship.LabelShort + " (trader) found no spot along the shore its hull can lie at: it passes by.");
                        r.role = ShipRole.Passer; r.stage = 0;
                        return;
                    }
                    r.dock = dock; r.board = board; r.stage = 1; r.timer = now + 60000;
                    Log.Message("[Open Seas] " + ship.LabelShort + " (trader) is making for the shore at " + dock + " (lands its trader at " + board + "), from " + ship.Position + ".");
                    Go(ship, dock);
                    return;
                case 1:
                    if (!AtDock(r, Moving(ship)))
                    {
                        if (!Moving(ship) && now % 300 < 30) Go(ship, r.dock);
                        if (now > r.timer) { r.role = ShipRole.Leaving; }
                        return;
                    }
                    // in: it stops here (the framework can go on saying "under way" for a ship that is going nowhere)
                    if (Moving(ship)) PirateShips.Halt(ship);
                    if (r.role == ShipRole.Refugee) { Refugees(r, map); return; }
                    Pawn t = r.trader;
                    if (t == null || t.Dead || t.Destroyed) t = ShipSpawner.CrewOf(ship).FirstOrDefault(p => !p.Dead && p.RaceProps.Humanlike && p.trader != null && p.trader.traderKind != null);
                    if (t == null)
                    {
                        Log.Message("[Open Seas] " + ship.LabelShort + " came in to the shore but has no trader aboard: it sails on.");
                        r.role = ShipRole.Leaving; return;
                    }
                    if (!t.Spawned) ShipSpawner.Unseat(ship, t);         // a trader at a seat in the hull leaves it first
                    {
                        // ashore on the land right beside where it lies
                        IntVec3 nb = IntVec3.Invalid; float nbd = float.MaxValue;
                        Pawn col = map.mapPawns.FreeColonistsSpawned.FirstOrDefault();
                        foreach (IntVec3 c in GenRadial.RadialCellsAround(ship.Position, ShipSpawner.LengthOf(ship) / 2f + 10f, true))
                        {
                            if (!c.InBounds(map) || c.GetTerrain(map).IsWater || !c.Standable(map)) continue;
                            if (col != null && !map.reachability.CanReach(c, col, PathEndMode.OnCell, TraverseParms.For(TraverseMode.PassDoors))) continue;
                            float dd = (c - ship.Position).LengthHorizontalSquared;
                            if (dd < nbd) { nbd = dd; nb = c; }
                        }
                        if (nb.IsValid) r.board = nb;
                    }
                    Log.Message("[Open Seas] " + ship.LabelShort + " is in at " + ship.Position + ": its trader " + t.LabelShort + " goes ashore at " + r.board + ".");
                    Ashore(t, r.board, map);
                    r.trader = t;
                    List<Pawn> captives = SlaveShips.LandWith(r, t, map, r.board);       // a slave ship's captives, for sale beside it
                    Visit(t, map, r.board, captives);
                    Find.LetterStack.ReceiveLetter("Trade ship: " + t.Faction.Name,
                        "A trade ship of " + t.Faction.Name + " has come in to the shore. Its captain stays aboard; " + t.NameShortColored.Resolve() + ", its trader, has come ashore to trade (" + t.trader.traderKind.label + ")." + SlaveShips.LetterNote(captives) + "\n\nThe trader goes back aboard in a third of a day or so (sooner if harmed), and the ship sails on.",
                        LetterDefOf.PositiveEvent, t);
                    float stay = 1f;
                    if (IsPier(map, r.board)) stay *= 1.6f;
                    if (ShipWork.HasHarbourMaster(map)) stay *= 1.3f;
                    r.stage = 2; r.timer = now + Mathf.RoundToInt(Rand.Range(20000, 30000) * stay); r.legs = now;            // legs: when the trader landed
                    return;
                case 2:
                    Pawn tr = r.trader;
                    // gone for good (dead, taken, joined the colony): the ship sails without it
                    if (tr == null || tr.Dead || tr.Destroyed || tr.IsPrisoner || tr.Faction == Faction.OfPlayer) { Log.Message("[Open Seas] " + ship.LabelShort + " sails without its trader (" + (tr == null || tr.Dead || tr.Destroyed ? "dead" : tr.IsPrisoner ? "taken prisoner" : "joined the colony") + ")."); SlaveShips.Embark(r); r.role = ShipRole.Leaving; r.exit = ExitFor(r, map); return; }
                    // never went ashore (still on its own deck): it lands now, as on coming in
                    if (tr.Spawned && tr.Map == Decks.DeckOf(ship))
                    {
                        Log.Message("[Open Seas] " + ship.LabelShort + ": its trader " + tr.LabelShort + " was still aboard; it lands now.");
                        r.stage = 1; r.timer = now + 30000;
                        return;
                    }
                    // down or out of sight a while: the ship waits for it (for a time)
                    if (!tr.Spawned || tr.Downed)
                    {
                        if (now > r.timer + 15000) { Log.Message("[Open Seas] " + ship.LabelShort + " gave up waiting for its trader " + tr.LabelShort + "."); SlaveShips.Embark(r); r.role = ShipRole.Leaving; r.exit = ExitFor(r, map); }
                        return;
                    }
                    Lord lord = tr.GetLord();
                    bool hurt = tr.mindState != null && tr.mindState.lastHarmTick > r.legs;
                    bool hostile = tr.Faction != null && tr.Faction.HostileTo(Faction.OfPlayer);
                    if (!hurt && !hostile && now < r.timer)
                    {
                        // still trading: kept at its spot (a lost visit is begun again)
                        if (lord == null || !(lord.LordJob is LordJob_DefendPoint))
                        {
                            List<Pawn> others = SlaveShips.Others(lord, tr);           // its captives and whoever it bought stay with it
                            if (lord != null) { try { lord.RemovePawn(tr); foreach (Pawn o in others) lord.RemovePawn(o); } catch { } }
                            Visit(tr, map, r.board, others);
                        }
                        tr.mindState.wantsToTradeWithColony = true;
                        return;
                    }
                    Log.Message("[Open Seas] " + ship.LabelShort + ": its trader " + tr.LabelShort + " heads back aboard after " + ((now - r.legs) / 60) + " s ashore ("
                        + (hurt ? "harmed" : hostile ? "now hostile" : dismissed.Remove(ship.thingIDNumber) ? "dismissed" : "time up") + ").");
                    SlaveShips.FollowBack(r, lord, tr, r.board);                       // what it still owns ashore walks back with it
                    if (lord != null) { try { lord.RemovePawn(tr); } catch { } }
                    tr.jobs.StopAll();
                    Job back = JobMaker.MakeJob(JobDefOf.Goto, r.board);
                    back.locomotionUrgency = LocomotionUrgency.Walk;
                    tr.jobs.StartJob(back, JobCondition.InterruptForced);
                    r.stage = 3; r.timer = now + 15000;
                    return;
                case 3:
                    Pawn tb = r.trader;
                    if (tb == null || tb.Dead || tb.Destroyed || tb.IsPrisoner || tb.Faction == Faction.OfPlayer) { SlaveShips.Embark(r); r.role = ShipRole.Leaving; r.exit = ExitFor(r, map); return; }
                    if (!tb.Spawned || tb.Downed) { if (now > r.timer + 15000) { SlaveShips.Embark(r); r.role = ShipRole.Leaving; r.exit = ExitFor(r, map); } return; }
                    // already aboard: it sails
                    if (tb.Map == Decks.DeckOf(ship))
                    {
                        Log.Message("[Open Seas] " + ship.LabelShort + ": its trader " + tb.LabelShort + " is aboard; it sails.");
                        SlaveShips.Embark(r);
                        r.role = ShipRole.Leaving; r.exit = ExitFor(r, map);
                        return;
                    }
                    // it walks right up to the ship, and steps aboard from within two cells of its hull
                    CellRect hull = ship.OccupiedRect();
                    float off = (hull.ClosestCellTo(tb.Position) - tb.Position).LengthHorizontal;
                    bool atSide = off <= 2.0f;
                    if (atSide || now > r.timer)
                    {
                        if (!atSide) Log.Message("[Open Seas] " + ship.LabelShort + ": its trader " + tb.LabelShort + " could not get within reach of the ship (" + off.ToString("0") + " cells off): put aboard.");
                        Aboard(tb, ship);
                        // only once it is aboard does the ship sail
                        if (tb.Spawned && tb.Map == Decks.DeckOf(ship))
                        {
                            Log.Message("[Open Seas] " + ship.LabelShort + ": its trader " + tb.LabelShort + " is back aboard; it sails.");
                            SlaveShips.Embark(r);
                            r.role = ShipRole.Leaving; r.exit = ExitFor(r, map);
                        }
                        return;
                    }
                    // the land nearest its hull (looked for again now and then: the ship may have drifted)
                    if (!r.goal.IsValid || now % 300 < 30) r.goal = Gangway(ship, map, tb);
                    IntVec3 to = r.goal.IsValid ? r.goal : r.board;
                    if (now % 120 < 30) SlaveShips.Herd(r, tb, to);
                    if (tb.CurJobDef != JobDefOf.Goto || tb.CurJob.targetA.Cell != to)
                    {
                        Job j = JobMaker.MakeJob(JobDefOf.Goto, to);
                        j.locomotionUrgency = LocomotionUrgency.Walk;
                        tb.jobs.StartJob(j, JobCondition.InterruptForced);
                    }
                    return;
            }
        }

        // A ship's trader ashore: it stays by a spot near the colony, open for trade. (Not the caravan visit: that sends
        // its trader home on any cold snap, weather or game condition, and at sea it then had no map edge to walk to.)
        // Anyone with it (a slave ship's captives: SlaveShips.cs) shares its lord - which is what makes them its goods.
        static void Visit(Pawn t, Map map, IntVec3 board, List<Pawn> with = null)
        {
            try
            {
                t.mindState.wantsToTradeWithColony = true;
                var pawns = new List<Pawn> { t };
                if (with != null) foreach (Pawn p in with) if (p != null && p != t && p.Spawned && p.Map == map && !p.Dead) pawns.Add(p);
                LordMaker.MakeNewLord(t.Faction, new LordJob_DefendPoint(ChillSpot(map, board), 5f, null, false, false), map, pawns);
            }
            catch (Exception e) { Log.Warning("[Open Seas] trader ashore: " + e.Message); }
        }

        // A spot off the shore near the colony with a dry, reachable cell beside it to come ashore on.
        public static bool FindDock(Map map, out IntVec3 dock, out IntVec3 board) { return FindDock(map, out dock, out board, null); }

        // A spot off the shore with room for this hull, clear of every other ship's spot by a hull's length and more.
        public static bool FindDock(Map map, out IntVec3 dock, out IntVec3 board, Pawn ship)
        {
            dock = IntVec3.Invalid; board = IntVec3.Invalid;
            IntVec3 home = map.mapPawns.FreeColonistsSpawned.Count > 0 ? map.mapPawns.FreeColonistsSpawned.First().Position : map.Center;
            int room = ship == null ? 3 : Mathf.Clamp(Mathf.CeilToInt(ShipSpawner.WidthOf(ship) / 2f) + 1, 2, 6);
            float spacing = ship == null ? 16f : ShipSpawner.LengthOf(ship) + 6f;
            float best = float.MaxValue;
            // a pier first: water alongside it, the trader stepping onto it
            if (ship != null && PierBerth(map, ship, spacing, out dock, out board)) return true;
            foreach (IntVec3 land in GenRadial.RadialCellsAround(home, 110f, true))
            {
                if (!land.InBounds(map) || !land.Standable(map) || land.GetTerrain(map).IsWater) continue;
                bool shore = false;                                               // only the shoreline itself: land with water beside it
                for (int k = 0; k < 8 && !shore; k++) { IntVec3 n = land + GenAdj.AdjacentCells[k]; if (n.InBounds(map) && n.GetTerrain(map).IsWater) shore = true; }
                if (!shore) continue;
                if (map.mapPawns.FreeColonistsSpawned.Count > 0 && !map.reachability.CanReach(land, map.mapPawns.FreeColonistsSpawned.First(), PathEndMode.OnCell, TraverseParms.For(TraverseMode.PassDoors))) continue;
                // open sea within a few cells, room for the hull
                foreach (IntVec3 w in GenRadial.RadialCellsAround(land, ship == null ? 8f : 14f, false))
                {
                    if (!ShipSpawner.OpenWater(map, w, ship == null ? room : 1) || Claimed(map, w, spacing, ship)) continue;
                    if (ship != null && !PirateShips.FitsAt(ship, w)) continue;          // water this hull can actually lie in (Vehicle Framework's own check)
                    if (BadDock(map, w)) continue;
                    if (ship != null && !CanSailTo(ship, w)) continue;                    // and get to from where it is
                    float d = (land - home).LengthHorizontalSquared;
                    if (d < best) { best = d; dock = w; board = land; }
                    break;
                }
                if (best < 400f) break;
            }
            return dock.IsValid;
        }

        // Another ship has already taken a dock near here (a trading fleet's ships each come in at their own spot).
        // Alongside a pier: the pier cell bordering open water nearest the colony, and the water beside it the hull fits.
        static TerrainDef pierDef;
        public static bool IsPier(Map map, IntVec3 c)
        {
            if (pierDef == null) pierDef = DefDatabase<TerrainDef>.GetNamedSilentFail("OS_Pier");
            return pierDef != null && c.InBounds(map) && map.terrainGrid.TerrainAt(c) == pierDef;
        }

        static bool PierBerth(Map map, Pawn ship, float spacing, out IntVec3 dock, out IntVec3 board)
        {
            dock = IntVec3.Invalid; board = IntVec3.Invalid;
            if (pierDef == null) pierDef = DefDatabase<TerrainDef>.GetNamedSilentFail("OS_Pier");
            if (pierDef == null) return false;
            IntVec3 home = map.mapPawns.FreeColonistsSpawned.Count > 0 ? map.mapPawns.FreeColonistsSpawned.First().Position : map.Center;
            Pawn col = map.mapPawns.FreeColonistsSpawned.FirstOrDefault();
            float best = float.MaxValue;
            CellRect sea = ShipSpawner.SeaBounds(map);
            foreach (IntVec3 p in sea)
            {
                if (map.terrainGrid.TerrainAt(p) != pierDef || !p.Standable(map)) continue;
                bool edge = false;
                for (int k = 0; k < 4 && !edge; k++) { IntVec3 n = p + GenAdj.CardinalDirections[k]; if (n.InBounds(map) && n.GetTerrain(map).IsWater) edge = true; }
                if (!edge) continue;
                float hd = (p - home).LengthHorizontalSquared;
                if (hd >= best) continue;
                if (col != null && !map.reachability.CanReach(p, col, PathEndMode.OnCell, TraverseParms.For(TraverseMode.PassDoors))) continue;
                foreach (IntVec3 w in GenRadial.RadialCellsAround(p, 10f, false))
                {
                    if (!w.InBounds(map) || !w.GetTerrain(map).IsWater || Claimed(map, w, spacing, ship) || BadDock(map, w)) continue;
                    if (!PirateShips.FitsAt(ship, w) || !CanSailTo(ship, w)) continue;
                    best = hd; dock = w; board = p;
                    break;
                }
            }
            return dock.IsValid;
        }

        // Spots ships could not come in to: left alone after (by every ship, for two days).
        static readonly List<KeyValuePair<IntVec3, int>> badDocks = new List<KeyValuePair<IntVec3, int>>();
        public static void MarkBadDock(IntVec3 c) { badDocks.Add(new KeyValuePair<IntVec3, int>(c, Find.TickManager.TicksGame)); }
        static bool BadDock(Map map, IntVec3 c)
        {
            int now = Find.TickManager.TicksGame;
            badDocks.RemoveAll(kv => now - kv.Value > 120000);
            foreach (var kv in badDocks) if ((kv.Key - c).LengthHorizontalSquared < 12 * 12) return true;
            return false;
        }

        static MethodInfo canReachVehM;
        static bool CanSailTo(Pawn ship, IntVec3 c)
        {
            try
            {
                if (canReachVehM == null)
                {
                    Type u = AccessTools.TypeByName("Vehicles.VehicleReachabilityUtility");
                    if (u != null) foreach (MethodInfo m in u.GetMethods(BindingFlags.Public | BindingFlags.Static))
                        if (m.Name == "CanReachVehicle" && m.GetParameters().Length == 5) { canReachVehM = m; break; }
                }
                if (canReachVehM == null) return true;
                return (bool)canReachVehM.Invoke(null, new object[] { ship, new LocalTargetInfo(c), PathEndMode.OnCell, Danger.Deadly, TraverseMode.ByPawn });
            }
            catch { return true; }
        }

        static bool Claimed(Map map, IntVec3 c, float spacing, Pawn self)
        {
            ShipsWorld w = ShipsWorld.Get;
            if (w == null) return false;
            foreach (ShipRecord r in w.ships)
            {
                if (r.ship == self || !r.dock.IsValid || r.ship == null || !r.ship.Spawned || r.ship.Map != map) continue;
                if (!(r.role == ShipRole.Trader || r.role == ShipRole.Raider || r.role == ShipRole.Refugee)) continue;
                float need = Mathf.Max(spacing, ShipSpawner.LengthOf(r.ship) + 6f);
                if ((r.dock - c).LengthHorizontalSquared < need * need) return true;
            }
            return false;
        }

        // Come in to its spot: near enough for its hull (it cannot lie right on the shoreline cell), or as near as it got.
        public static bool AtDock(ShipRecord r, bool moving)
        {
            if (!r.dock.IsValid) return false;
            float near = 4f + ShipSpawner.LengthOf(r.ship) / 2f;
            float d = (r.ship.Position - r.dock).LengthHorizontal;
            if (d <= 3f || (!moving && d <= 8f)) return true;                        // at its spot, or stopped right by it
            // its hull has come up against the shore anywhere near its spot: that will do
            if (d <= near + 30f)
            {
                Map map = r.ship.Map;
                foreach (IntVec3 c in r.ship.OccupiedRect().ExpandedBy(3))
                    if (c.InBounds(map) && !c.GetTerrain(map).IsWater) return true;
            }
            return false;
        }

        static IntVec3 ChillSpot(Map map, IntVec3 near)
        {
            IntVec3 c;
            if (RCellFinder.TryFindRandomSpotJustOutsideColony(near, map, out c)) return c;
            return near;
        }

        public static void Ashore(Pawn p, IntVec3 land, Map map)
        {
            try { Lord l = p.GetLord(); if (l != null) l.RemovePawn(p); } catch { }
            if (p.Spawned) p.DeSpawn();
            else if (p.ParentHolder is ThingOwner) ((ThingOwner)p.ParentHolder).Remove(p);
            GenSpawn.Spawn(p, land, map);
        }

        // The dry cell nearest the ship's hull that the trader can walk to.
        static IntVec3 Gangway(Pawn ship, Map map, Pawn walker)
        {
            CellRect hull = ship.OccupiedRect();
            IntVec3 best = IntVec3.Invalid; float bd = float.MaxValue;
            foreach (IntVec3 c in hull.ExpandedBy(12))
            {
                if (!c.InBounds(map) || hull.Contains(c) || c.GetTerrain(map).IsWater || !c.Standable(map)) continue;
                float d = (hull.ClosestCellTo(c) - c).LengthHorizontalSquared;
                if (d >= bd) continue;
                if (!walker.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) continue;
                bd = d; best = c;
            }
            return best;
        }

        internal static void Aboard(Pawn p, Pawn ship)
        {
            Map deck = Decks.DeckOf(ship);
            if (deck == null) return;
            IntVec3 c;
            if (!CellFinder.TryFindRandomCellNear(Decks.Mid(deck), deck, 8, x => Decks.On(deck, x) && x.Standable(deck), out c)) c = Decks.Mid(deck);
            try { Lord l = p.GetLord(); if (l != null) l.RemovePawn(p); } catch { }
            Decks.StepOnto(p, deck, c);
        }

        // Refugees: they ask to join; yes - they and their boat are yours; no - they sail on.
        static void Refugees(ShipRecord r, Map map)
        {
            r.stage = 9;
            Pawn ship = r.ship;
            List<Pawn> crew = ShipSpawner.CrewOf(ship);
            string names = string.Join(", ", crew.Select(p => p.NameShortColored.Resolve()).ToArray());
            DiaNode node = new DiaNode("A boat of refugees has come in to your shore: " + names + ". They have lost everything at sea and ask to join you, with their boat.");
            DiaOption yes = new DiaOption("Take them in");
            yes.action = delegate
            {
                foreach (Pawn p in ShipSpawner.CrewOf(ship)) { try { Lord l = p.GetLord(); if (l != null) l.RemovePawn(p); p.SetFaction(Faction.OfPlayer); } catch { } }
                try { ship.SetFaction(Faction.OfPlayer); } catch { }
                ShipsWorld.Get.ships.Remove(r);
            };
            yes.resolveTree = true;
            DiaOption no = new DiaOption("Send them away");
            no.action = delegate { r.role = ShipRole.Leaving; r.exit = ExitFor(r, map); };
            no.resolveTree = true;
            node.options.Add(yes); node.options.Add(no);
            Find.WindowStack.Add(new Dialog_NodeTree(node, true, true, "Refugees at sea"));
        }

        // ================================================================== "Turn civil"
        public static IEnumerable<Gizmo> Gizmos(Pawn ship)
        {
            if (ship == null || !ship.Spawned || !Mover.IsVehicle(ship)) yield break;
            if (ship.Faction == Faction.OfPlayer) foreach (Gizmo g in ShipPhysics.RamGizmos(ship)) yield return g;
            else foreach (Gizmo g in ShipPhysics.ForceRamGizmos(ship)) yield return g;
            if (ship.Faction == Faction.OfPlayer && Decks.DeckOf(ship) != null) yield return Boarding.ScuttleGizmo(ship);
            foreach (Gizmo g in GhostShip.Gizmos(ship)) yield return g;
            foreach (Gizmo g in LeviathanSea.NoseGizmos(ship)) yield return g;       // THE NOSE GOES TO SEA
            if (Decks.DeckOf(ship) == null) yield break;
            yield return new Command_Action
            {
                defaultLabel = "Turn civil",
                defaultDesc = "This ship and everyone aboard sail as a civil ship of a faction at peace with you, with the role you choose: a trader that comes to your shore, a wanderer, a passer, a fisher, a royal flagship or a refugee boat.",
                icon = TexCommand.ForbidOff,
                action = delegate
                {
                    var opts = new List<FloatMenuOption>();
                    foreach (ShipRole role in new[] { ShipRole.Trader, ShipRole.Wanderer, ShipRole.Passer, ShipRole.Fisher, ShipRole.RoyalLeader, ShipRole.Refugee })
                    {
                        ShipRole rr = role;
                        opts.Add(new FloatMenuOption(rr.ToString(), delegate { TurnCivil(ship, rr); }));
                    }
                    Find.WindowStack.Add(new FloatMenu(opts));
                }
            };
        }

        public static void TurnCivil(Pawn ship, ShipRole role)
        {
            List<Pawn> crew = ShipSpawner.ShipsPeople(ship);
            Faction f = null;
            foreach (Pawn p in crew.Concat(new[] { ship }))
                if (p.Faction != null && !p.Faction.IsPlayer && !p.Faction.HostileTo(Faction.OfPlayer)) { f = p.Faction; break; }
            if (role == ShipRole.RoyalLeader) f = Find.FactionManager.AllFactionsListForReading.FirstOrDefault(x => x.def.defName == "Empire" && !x.HostileTo(Faction.OfPlayer)) ?? f;
            if (f == null) f = Find.FactionManager.AllFactionsListForReading.Where(x => !x.IsPlayer && !x.defeated && !x.Hidden && x.def.humanlikeFaction && !x.HostileTo(Faction.OfPlayer)).RandomElementWithFallback();
            if (f == null) { Messages.Message("There is no faction at peace with you for this ship to sail under.", ship, MessageTypeDefOf.RejectInput, false); return; }
            foreach (Pawn p in crew)
            {
                try { Lord l = p.GetLord(); if (l != null) l.RemovePawn(p); if (p.Drafted) p.drafter.Drafted = false; if (p.Faction != f) p.SetFaction(f); } catch { }
            }
            try { Lord sl = ship.GetLord(); if (sl != null) sl.RemovePawn(ship); if (ship.Faction != f) ship.SetFaction(f); } catch { }
            Map deck = Decks.DeckOf(ship);
            var onDeck = crew.Where(p => p.Spawned && p.Map == deck).ToList();
            if (deck != null && onDeck.Count > 0) try { LordMaker.MakeNewLord(f, new LordJob_DefendPoint(Decks.Mid(deck), 6f, null, false, false), deck, onDeck); } catch { }
            if (role == ShipRole.Trader && !crew.Any(p => p.trader != null && p.trader.traderKind != null))
            {
                Pawn t = crew.FirstOrDefault(p => p.RaceProps.Humanlike && p.Spawned && !SlaveShips.Chattel(p));
                if (t != null) MakeTrader(t, f, ship.Map);
            }
            Register(ship, role);
            Messages.Message(ship.LabelShortCap + " now sails as a civil " + role.ToString().ToLower() + " of " + f.Name + ".", ship, MessageTypeDefOf.NeutralEvent, false);
        }

        // One of the crew is the ship's trader: one on deck if there is one, else one from a seat (not the helm's) brought
        // up onto the deck - the ship must have its trader to put ashore.
        // A ship's trader ashore: "Dismiss trader" sends it back aboard now, and the ship sails.
        static readonly HashSet<int> dismissed = new HashSet<int>();
        public static Gizmo DismissGizmo(Pawn p)
        {
            if (p == null || !p.Spawned || p.Faction == Faction.OfPlayer) return null;
            ShipsWorld w = ShipsWorld.Get;
            if (w == null) return null;
            ShipRecord r = w.ships.FirstOrDefault(x => x.trader == p && (x.role == ShipRole.Trader || x.role == ShipRole.Refugee) && x.stage == 2);
            if (r == null) return null;
            return new Command_Action
            {
                defaultLabel = "Dismiss trader",
                defaultDesc = p.LabelShortCap + " goes back aboard " + r.ship.LabelShort + ", and the ship sails on.",
                icon = TexCommand.ForbidOn,
                action = delegate
                {
                    dismissed.Add(r.ship.thingIDNumber);
                    r.timer = Find.TickManager.TicksGame;
                    Messages.Message(p.LabelShortCap + " is heading back to " + r.ship.LabelShort + ".", p, MessageTypeDefOf.NeutralEvent, false);
                }
            };
        }

        public static Pawn PickTrader(Pawn ship, Faction f, Map map, TraderKindDef kind = null)
        {
            List<Pawn> crew = ShipSpawner.CrewOf(ship).Where(p => !p.Dead && p.RaceProps != null && p.RaceProps.Humanlike && p.Faction == ship.Faction && !SlaveShips.Chattel(p)).ToList();
            Pawn t = crew.FirstOrDefault(p => p.Spawned) ?? crew.LastOrDefault();
            if (t == null) { Log.Message("[Open Seas] " + ship.LabelShort + " has no crew to be its trader."); return null; }
            if (!t.Spawned)
            {
                ShipSpawner.Unseat(ship, t);
                Map deck = Decks.DeckOf(ship);
                if (!t.Spawned && deck != null)
                {
                    try
                    {
                        if (t.ParentHolder is ThingOwner) ((ThingOwner)t.ParentHolder).Remove(t);
                        IntVec3 c;
                        if (!CellFinder.TryFindRandomCellNear(Decks.Mid(deck), deck, 6, x => Decks.On(deck, x) && x.Standable(deck), out c)) c = Decks.Mid(deck);
                        GenSpawn.Spawn(t, c, deck);
                    }
                    catch (Exception e) { Log.Warning("[Open Seas] bringing the trader on deck: " + e.Message); }
                }
            }
            // a trader that deals in people: the captives of its stock are put on the deck (SlaveShips.cs)
            var captives = new List<Pawn>();
            MakeTrader(t, f, map, kind, captives);
            if (captives.Count > 0) SlaveShips.PutAboard(ship, captives, f);
            ShipRecord r = ShipsWorld.Get == null ? null : ShipsWorld.Get.RecordOf(ship);
            if (r != null) r.trader = t;
            return t;
        }

        // kind: the trader kind it is to be (else one of its faction's). captives: where the people its stock comes with
        // go (a slaver's); without it they are not made at all.
        public static void MakeTrader(Pawn p, Faction f, Map map, TraderKindDef kind = null, List<Pawn> captives = null)
        {
            if (kind == null)
                kind = f.def.caravanTraderKinds != null && f.def.caravanTraderKinds.Count > 0 ? f.def.caravanTraderKinds.RandomElement()
                    : DefDatabase<TraderKindDef>.AllDefsListForReading.Where(k => !k.orbital && k.defName != SlaveShips.KindName).RandomElementWithFallback();
            if (kind == null) return;
            p.mindState.wantsToTradeWithColony = true;
            PawnComponentsUtility.AddAndRemoveDynamicComponents(p, true);
            if (p.trader == null) return;
            p.trader.traderKind = kind;
            try
            {
                var parms = new ThingSetMakerParams { traderDef = kind, tile = map.Tile, makingFaction = f };
                foreach (Thing t in ThingSetMakerDefOf.TraderStock.root.Generate(parms))
                {
                    Pawn sp = t as Pawn;
                    if (sp != null)
                    {
                        if (captives != null && sp.RaceProps != null && sp.RaceProps.Humanlike) captives.Add(sp);
                        else t.Destroy();
                        continue;
                    }
                    p.inventory.innerContainer.TryAdd(t);
                }
            }
            catch (Exception e) { Log.Warning("[Open Seas] trade goods: " + e.Message); }
        }
    }
}
