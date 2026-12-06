// Pirate ships sail.
// A ship hostile to the colony (a raider's boat, or one turned pirate) had no orders: its crew stood at their posts and
// the ship sat where it was. Now every hostile ship on the sea that has the crew to move:
//  - patrols: sails between points of open water around where it was first seen, waiting a while at each;
//  - scouts: every other leg it reaches toward the colony (staying well out on the water) to look;
//  - engages: when the colony is near (within 55 cells), when its side attacks the colony, or when it is hit, it picks
//    the nearest of the colony's pawns or ships and keeps at its guns' range from them - following them as they move,
//    circling slowly, so the guns on its deck can fire.
// Its crew at the helm and oars get up to fight anyone hostile who comes within 3 tiles of them (SeatDismount.Defend).
// A ship that cannot move (no one at the helm) is reported once in the log. Its crew aboard are put at the helm, but
// a helm, oar or rig destroyed is never put back (ShipSpawner.EnsurePropulsion fits a ship out once, ever).
// Its course is set through Vehicle Framework itself (the engine switched on, a path to the chosen cell).
// Not in Ocean Overhaul's sea battles: those ships keep to its own steering (OceanOverhaulShips.InSeaBattle). And an
// armed Ocean Overhaul ship on our seas is handed to its own sea-battle captain while the colony has a ship on the
// water near it (OceanOverhaulShips.Steers); these orders take it back when that is over, or when it closes to board.
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace OpenSeas
{
    public static class PirateShips
    {
        const float DetectRange = 55f, PatrolRadius = 45f;

        class Plan
        {
            public IntVec3 home = IntVec3.Invalid;
            public bool engaging;
            public Thing target;
            public int nextOrder, waitUntil, lastHarm = -99999, legs, holdUntil, stillSince, lastFix = -99999;
            public IntVec3 lastPos = IntVec3.Invalid;
            public bool toldStill;
            public float orbit = 1f;
            public float ring = 0.75f;              // how far off she fights, as a share of her guns' range
            public int passes;                      // passes made round her enemy since she last hove to
            public bool lieTo;                      // she means to lie to at the end of the leg she is on
            public bool nerveRolled, brokeOff;      // whether her captain breaks off when she is badly holed, and that he has
            public float breaksAt;                  // the share of her hull left at which he does (0: fights to the last)
            public bool reported;
            public int seen = -1, calmSince = -1, patrols;
        }

        static readonly Dictionary<int, Plan> plans = new Dictionary<int, Plan>();
        static FieldInfo patherF, ignitionF;
        static MethodInfo startPathM, canMoveM, movingM, draftSetM;
        static bool ready, tried;

        static void Init()
        {
            if (tried) return;
            tried = true;
            Type veh = AccessTools.TypeByName("Vehicles.VehiclePawn");
            Type pather = AccessTools.TypeByName("Vehicles.VehiclePathFollower");
            Type ign = AccessTools.TypeByName("Vehicles.VehicleIgnitionController");
            if (veh == null || pather == null) return;
            patherF = AccessTools.Field(veh, "vehiclePather");
            ignitionF = AccessTools.Field(veh, "ignition");
            startPathM = AccessTools.Method(pather, "StartPath", new[] { typeof(LocalTargetInfo), typeof(PathEndMode), typeof(bool) });
            movingM = AccessTools.PropertyGetter(pather, "Moving");
            canMoveM = AccessTools.PropertyGetter(veh, "CanMoveFinal");
            draftSetM = ign == null ? null : AccessTools.PropertySetter(ign, "Drafted");
            ready = patherF != null && startPathM != null;
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            Init();
            if (!ready) { notes.Add("pirate ships: Vehicle Framework not found"); return; }
            MethodInfo tick = AccessTools.Method(typeof(TickManager), "DoSingleTick");
            if (tick == null) return;
            h.Patch(tick, null, new HarmonyMethod(typeof(PirateShips), "Tick_Post"));
            notes.Add("pirate ships patrol, scout and engage");
        }

        // A ship hostile to the colony.
        public static bool IsPirateShip(Thing t)
        {
            if (t == null || !Mover.IsVehicle(t) || t.Faction == null || t.Faction == Faction.OfPlayer) return false;
            try { return t.Faction.HostileTo(Faction.OfPlayer); } catch { return false; }
        }

        static bool Water(IntVec3 c, Map map)
        {
            if (!c.InBounds(map)) return false;
            TerrainDef t = c.GetTerrain(map);
            return t != null && t.IsWater;
        }

        static Vector3 PosOf(Thing t)
        {
            try { return Decks.SeaPos(t); } catch { return t.DrawPos; }
        }

        static void Tick_Post()
        {
            if (!ready) return;
            int now = Find.TickManager.TicksGame;
            { try { CourseTick(); } catch (Exception e) { Log.ErrorOnce("[Open Seas] ship courses: " + e.Message, 0x0A51A5E6); } }
            if (now % 30 != 7) return;
            try { Boarding.Tick(now); } catch (Exception e) { Log.ErrorOnce("[Open Seas] boarding tick: " + e.Message, 0x0A51A5E7); }
            List<Map> maps = Find.Maps;
            for (int mi = 0; mi < maps.Count; mi++)
            {
                Map map = maps[mi];
                if (Decks.IsDeck(map)) continue;
                IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < pawns.Count; i++)
                {
                    Pawn ship = pawns[i];
                    if (!IsPirateShip(ship) || ship.Dead) continue;
                    if (OceanOverhaulShips.InSeaBattle(ship)) continue;          // Ocean Overhaul runs its own sea battles
                    try { SeatDismount.Defend(ship); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] pirate crew standing up: " + e.Message, 0x0A51A5E8 ^ ship.thingIDNumber); }
                    if (!Water(ship.Position, map)) continue;
                    if (OceanOverhaulShips.IsOV(ship))
                    {
                        OceanOverhaulShips.KeepManned(map, now);
                        if (OceanOverhaulShips.Steers(ship, map, now)) continue;    // its own captain has it against the colony's ship
                    }
                    try { Think(ship, map, now); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] pirate ship: " + e, 0x0A51A5E5 ^ ship.thingIDNumber); }
                }
            }
        }

        static void Think(Pawn ship, Map map, int now)
        {
            Plan plan;
            if (!plans.TryGetValue(ship.thingIDNumber, out plan)) { plan = new Plan(); plans[ship.thingIDNumber] = plan; plan.orbit = Rand.Bool ? 1f : -1f; }
            if (!plan.home.IsValid) plan.home = ship.Position;
            if (canMoveM != null && !(bool)canMoveM.Invoke(ship, null))
            {
                // nobody at the helm: its own crew aboard take it (every so often). Nothing to sail by: it stays dead in the
                // water (EnsurePropulsion does nothing after the ship's first fit-out).
                if (now - plan.lastFix > 2500)
                {
                    plan.lastFix = now;
                    Map deck = Decks.DeckOf(ship);
                    if (deck != null && !ShipSpawner.HasOutsiders(ship)) { ShipSpawner.EnsurePropulsion(ship, deck, ship.Faction); ShipSpawner.EnsureCaptain(ship, deck, ship.Faction, null, null); }
                }
                if (!plan.reported) { plan.reported = true; Log.Message("[Open Seas] pirate ship " + ship.LabelShort + " cannot move (no crew at the helm or nothing to sail by): its crew aboard will take the helm if there is one."); }
                return;
            }
            plan.reported = false;
            object pather = patherF.GetValue(ship);
            bool moving = pather != null && movingM != null && (bool)movingM.Invoke(pather, null);
            // stalled: not moved for 20 s while not deliberately holding a firing position - a fresh course
            if (ship.Position != plan.lastPos) { plan.lastPos = ship.Position; plan.stillSince = now; }
            bool holding = plan.engaging && plan.holdUntil > now;
            if (holding || (!plan.engaging && !moving && now < plan.waitUntil)) plan.stillSince = Math.Max(plan.stillSince, now - 600);
            ShipRecord driven = ShipsWorld.Get == null ? null : ShipsWorld.Get.RecordOf(ship);
            if ((driven == null || driven.role == ShipRole.Hostile) && now - plan.stillSince > 1200)
            {
                plan.stillSince = now;
                if (!plan.toldStill) { plan.toldStill = true; Log.Message("[Open Seas] pirate ship " + ship.LabelShort + " had stalled (" + (plan.engaging ? "engaging " + (plan.target == null ? "nothing" : plan.target.LabelShort) : "patrolling") + ", under way " + moving + "): setting a fresh course."); }
                ClearCourse(ship);
                plan.nextOrder = 0; plan.waitUntil = 0; plan.holdUntil = 0;
                IntVec3 fresh;
                if (ShipBrains.CruiseSpot(map, ship, 15f, 40f, out fresh) || ShipBrains.SeaSpot(map, ship.Position, 10f, 35f, out fresh)) Go(ship, pather, fresh);
                return;
            }
            if (ship.mindState != null && ship.mindState.lastHarmTick > plan.lastHarm) plan.lastHarm = ship.mindState.lastHarmTick;

            // ---- whom to fight
            Vector3 me = ship.DrawPos;
            Thing nearest = Nearest(ship, map, me, DetectRange);
            bool attacked = now - plan.lastHarm < 2500;
            // the pirates of an escort contract go for the convoy, unless the colony is much the nearer (ShipContracts.cs)
            Pawn prey = ShipContracts.PreyOf(ship);
            if (prey != null && Valid(prey, map))
            {
                float pd = (PosOf(prey) - me).magnitude;
                if (nearest == null || nearest == prey || pd < (PosOf(nearest) - me).magnitude * 2.5f + 20f) { nearest = prey; plan.target = prey; }
            }
            bool assault = SideAttacks(map, ship.Faction);
            ShipsWorld sw = ShipsWorld.Get;
            ShipRecord rec = sw == null ? null : sw.RecordOf(ship);
            if (rec != null && rec.role == ShipRole.Kamikaze) return;              // the fire ship rams (ShipPhysics.cs)
            if (plan.brokeOff && rec != null && rec.role == ShipRole.Fleeing) return;   // badly holed and running: ShipBrains takes her off the sea
            if (rec != null && rec.role != ShipRole.Hostile && ShipContracts.Runner(ship)) return;   // the treasure ship runs; she never turns to fight
            if (rec != null && rec.role != ShipRole.Hostile)
            {
                if (rec.role == ShipRole.Raider || !(nearest != null || attacked)) return;   // its own business until it is near the colony or hit
                if (rec.role == ShipRole.Leaving && !attacked) return;                       // done here: on its way out, unless it is shot at
                rec.role = ShipRole.Hostile;
            }
            if (plan.seen < 0) plan.seen = now;
            if (nearest != null || attacked || assault)
            {
                plan.calmSince = now; plan.patrols = 0;
                if (!plan.engaging) plan.nextOrder = 0;
                plan.engaging = true;
                if (plan.target == null || !Valid(plan.target, map) || (nearest != null && nearest != plan.target && (PosOf(nearest) - me).magnitude + 8f < (PosOf(plan.target) - me).magnitude))
                    plan.target = nearest ?? Nearest(ship, map, me, 9999f);
            }
            else if (plan.engaging && (plan.target == null || !Valid(plan.target, map) || (PosOf(plan.target) - me).magnitude > DetectRange * 1.5f))
            {
                plan.engaging = false; plan.target = null; plan.waitUntil = now + 300;
            }

            if (plan.engaging && plan.target != null)
            {
                // a ship with grapplers aboard comes alongside and boards instead (Boarding.cs)
                if (Boarding.Drive(ship, plan.target, map, now)) return;
                // badly holed, a captain with no stomach for more breaks off and runs for the open sea (rolled once for
                // each ship: rather more than half will, somewhere between a fifth and two fifths of the hull left;
                // the rest fight to the last). Not with strangers aboard: that fight is on her own deck.
                if (!plan.nerveRolled) { plan.nerveRolled = true; plan.breaksAt = Rand.Chance(0.55f) ? Rand.Range(0.2f, 0.4f) : 0f; }
                if (plan.breaksAt > 0f && attacked && sw != null && now - plan.seen > 600)
                {
                    float hull = ShipSpawner.HullHealth(ship);
                    if (hull > 0.01f && hull < plan.breaksAt && !ShipSpawner.HasOutsiders(ship))
                    {
                        if (rec == null) { rec = new ShipRecord { ship = ship, born = now }; sw.ships.Add(rec); }
                        rec.role = ShipRole.Fleeing; rec.exit = ShipSpawner.NearestEdge(map, ship.Position); rec.stage = 0; rec.timer = 0;
                        plan.brokeOff = true; plan.engaging = false; plan.target = null;
                        ClearCourse(ship);
                        Sail(ship, ShipSpawner.EdgeGoal(map, rec.exit, ship));
                        Messages.Message(ship.LabelShortCap + " breaks off, badly holed, and runs for the open sea.", ship, MessageTypeDefOf.NeutralEvent, false);
                        Log.Message("[Open Seas] pirate ship " + ship.LabelShort + " breaks off the fight (hull at " + Mathf.RoundToInt(hull * 100f) + "%).");
                        return;
                    }
                }
                if (now < plan.nextOrder) return;
                plan.nextOrder = now + 90;
                float standoff = Mathf.Clamp(GunRange(ship) * plan.ring, 10f, 40f);
                Vector3 tp = PosOf(plan.target);
                Vector3 away = me - tp; away.y = 0f;
                if (away.sqrMagnitude < 0.01f) away = new Vector3(1f, 0f, 0f);
                // In range she fights under way: pass after pass round her enemy at her guns' range, which keeps her
                // broadside on to it, each pass ordered as the last one ends so she never stops between them. Now and
                // then (about one pass in three) she heaves to for a few seconds and lets the guns work; now and then
                // she wears round the other way, or stands a little closer in or further off.
                float dist = away.magnitude;
                bool inBand = dist > standoff * 0.55f && dist < standoff * 1.35f;
                if (inBand)
                {
                    if (now < plan.holdUntil) return;                                                   // hove to
                    if (moving && !Nearing(ship, 8f + ShipSpawner.LengthOf(ship) * 0.3f)) return;      // on her pass
                    if (plan.passes > 0 && Rand.Chance(0.3f)) { plan.passes = 0; plan.holdUntil = now + Rand.Range(360, 780); return; }
                    if (Rand.Chance(0.12f)) plan.orbit = -plan.orbit;
                    if (Rand.Chance(0.25f)) plan.ring = Rand.Range(0.6f, 0.85f);
                }
                else plan.holdUntil = 0;
                float step = inBand ? Mathf.Clamp(22f / standoff, 0.5f, 1.25f) : 0.45f;                // radians round the ring: a pass of some 22 cells
                float ang = Mathf.Atan2(away.z, away.x) + plan.orbit * step;
                Vector3 want = tp + new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * standoff;
                IntVec3 cell;
                if (!WaterNear(map, want.ToIntVec3(), 8, out cell, ship))
                {
                    plan.orbit = -plan.orbit;                                                         // the shore is that way: circle the other way
                    ang = Mathf.Atan2(away.z, away.x) + plan.orbit * step * 0.7f;
                    want = tp + new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * standoff;
                    if (!WaterNear(map, want.ToIntVec3(), 12, out cell, ship))
                    {
                        cell = Sailable(ship, want.ToIntVec3());
                        if (!cell.IsValid) cell = Sailable(ship, tp.ToIntVec3());
                        if (!cell.IsValid) return;
                    }
                }
                if ((cell - ship.Position).LengthHorizontalSquared < 9 && moving) return;
                if (inBand) plan.passes++;
                Go(ship, pather, cell);
                return;
            }

            // ---- patrol and scout
            if (plan.calmSince < 0) plan.calmSince = now;
            if (rec == null || rec.role == ShipRole.Hostile)
            {
                // had enough: four patrol legs with nothing to fight, an hour of quiet after a fight, half a day in all
                string why = plan.patrols >= 4 ? "nothing to fight" : now - plan.calmSince > 2500 ? "the fight is over" : now - plan.seen > 30000 ? "it has been here long enough" : null;
                if (why != null && sw != null)
                {
                    if (rec == null) { rec = new ShipRecord { ship = ship, born = now }; sw.ships.Add(rec); }
                    rec.role = ShipRole.Leaving; rec.exit = ShipBrains.ExitFor(rec, map);
                    plan.engaging = false; plan.target = null;
                    ClearCourse(ship);
                    Log.Message("[Open Seas] pirate ship " + ship.LabelShort + " is leaving (" + why + ").");
                    return;
                }
            }
            // Under way she is left alone until she nears the end of her leg. Then, three legs in four, her next leg is set
            // while she still has way on and she stands straight on into it; the fourth she lies to a while where it ends.
            if (moving && (plan.lieTo || !Nearing(ship, 9f + ShipSpawner.LengthOf(ship) * 0.3f))) return;
            if (!moving)
            {
                if (plan.lieTo) { plan.lieTo = false; plan.waitUntil = now + Rand.Range(400, 1100); }
                if (now < plan.waitUntil) return;
            }
            if (plan.nextOrder > now) return;
            plan.patrols++;
            plan.nextOrder = now + 120;
            plan.legs++;
            IntVec3 dest;
            bool scout = plan.legs % 3 == 0;
            IntVec3 colony = ColonyCenter(map);
            if (scout && colony.IsValid)
            {
                // toward the colony, staying out on the water some way off it
                Vector3 c = colony.ToVector3Shifted(), h = ship.Position.ToVector3Shifted();
                Vector3 dir = h - c; dir.y = 0f;
                if (dir.sqrMagnitude < 1f) dir = new Vector3(0f, 0f, 1f);
                float a = Mathf.Atan2(dir.z, dir.x) + Rand.Range(-35f, 35f) * Mathf.Deg2Rad;
                Vector3 p = c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * Rand.Range(DetectRange + 5f, DetectRange + 25f);
                if (!WaterNear(map, p.ToIntVec3(), 10, out dest)) scout = false;
            }
            else dest = IntVec3.Invalid;
            if (!scout)
            {
                if (!ShipBrains.CruiseSpot(map, ship, 100f, 300f, out dest)
                    && !ShipBrains.CruiseSpot(map, ship, 15f, 40f, out dest)
                    && !ShipBrains.SeaSpot(map, ship.Position, 15f, 45f, out dest)) return;
            }
            plan.lieTo = Rand.Chance(0.25f);
            Go(ship, pather, dest);
        }

        // Shared with the civil ships (ShipFleet.cs).
        public static void Sail(Pawn ship, IntVec3 cell)
        {
            Init();
            if (!ready || ship == null || !ship.Spawned) return;
            if (ShipPhysics.Charging(ship)) return;                     // mid-charge: no new course until it is over
            try { if (canMoveM != null && !(bool)canMoveM.Invoke(ship, null)) return; } catch { }
            object pather = patherF.GetValue(ship);
            if (pather == null) return;
            IntVec3 c = Sailable(ship, cell);
            if (c.IsValid) Go(ship, pather, c);
        }

        public static bool FitsAt(Pawn ship, IntVec3 c) { return Fits(ship, c); }

        // Whether the ship's centre may be on this cell at all, by Vehicle Framework's own path grid for its hull.
        // A big hull is only allowed where all of it clears land; a ship slid off such cells can route nowhere.
        public static bool CanStand(Pawn ship, IntVec3 c)
        {
            if (ship == null || ship.Map == null || !c.InBounds(ship.Map)) return false;
            if (walkableM == null)
            {
                Type g = AccessTools.TypeByName("Vehicles.GenGridVehicles");
                Type vdef = AccessTools.TypeByName("Vehicles.VehicleDef");
                if (g != null && vdef != null) walkableM = AccessTools.Method(g, "Walkable", new[] { typeof(IntVec3), vdef, typeof(Map) });
            }
            if (walkableM == null) return true;
            try { return (bool)walkableM.Invoke(null, new object[] { c, ship.def, ship.Map }); } catch { return true; }
        }

        static MethodInfo stopDeadM;
        public static void Halt(Pawn ship)
        {
            try
            {
                object pather = patherF.GetValue(ship);
                if (pather == null) return;
                if (stopDeadM == null) stopDeadM = AccessTools.Method(pather.GetType(), "StopDead");
                if (stopDeadM != null) stopDeadM.Invoke(pather, null);
                courses.Remove(ship.thingIDNumber);
            }
            catch { }
        }

        static bool Fits(Pawn ship, IntVec3 c)
        {
            Map map = ship.Map;
            if (walkableM == null)
            {
                Type g = AccessTools.TypeByName("Vehicles.GenGridVehicles");
                Type vdef = AccessTools.TypeByName("Vehicles.VehicleDef");
                if (g != null && vdef != null) walkableM = AccessTools.Method(g, "Walkable", new[] { typeof(IntVec3), vdef, typeof(Map) });
            }
            if (walkableM == null || !ShipSpawner.InSea(map, c)) return false;
            int r = Mathf.CeilToInt(Mathf.Min(ship.def.size.x, ship.def.size.z) / 2f);
            try
            {
                foreach (IntVec3 x in GenRadial.RadialCellsAround(c, r, true))
                    if (!x.InBounds(map) || !(bool)walkableM.Invoke(null, new object[] { x, ship.def, map })) return false;
                return true;
            }
            catch { return false; }
        }

        static MethodInfo walkableM;
        // The nearest cell to `cell` that this hull can sail to (Vehicle Framework's own check), with room around it.
        static IntVec3 Sailable(Pawn ship, IntVec3 cell)
        {
            Map map = ship.Map;
            if (walkableM == null)
            {
                Type g = AccessTools.TypeByName("Vehicles.GenGridVehicles");
                Type vdef = AccessTools.TypeByName("Vehicles.VehicleDef");
                if (g != null && vdef != null) walkableM = AccessTools.Method(g, "Walkable", new[] { typeof(IntVec3), vdef, typeof(Map) });
            }
            if (walkableM == null) return cell;
            int r = Mathf.CeilToInt(Mathf.Min(ship.def.size.x, ship.def.size.z) / 2f);
            Func<IntVec3, bool> ok = c =>
            {
                if (!c.InBounds(map)) return false;
                foreach (IntVec3 x in GenRadial.RadialCellsAround(c, r, true))
                    if (!x.InBounds(map) || !(bool)walkableM.Invoke(null, new object[] { x, ship.def, map })) return false;
                return true;
            };
            if (!ShipSpawner.InSea(map, cell)) cell = ShipSpawner.ClampSea(map, cell, 2);
            try
            {
                foreach (IntVec3 c in GenRadial.RadialCellsAround(cell, 14f, true)) if (ok(c)) return c;
            }
            catch { return cell; }
            return IntVec3.Invalid;
        }

        public static bool IsMoving(Pawn ship)
        {
            Init();
            if (!ready || ship == null) return false;
            try { object pather = patherF.GetValue(ship); return pather != null && movingM != null && (bool)movingM.Invoke(pather, null); } catch { return false; }
        }

        // Every order for a ship that is not the colony's comes through here. A fresh order makes the framework drop the
        // path she is on and find another, so one that barely moves the goal of a ship already under way to it is
        // dropped: the ship keeps her course.
        // A long trip is sailed as a chain of short straight legs along the line to the goal: the path finder only ever
        // routes a dozen cells or so straight ahead, so it cannot send a ship round in dog-legs and right-angle bends
        // (deep water costs more to path through, which made it zigzag).
        // What keeps her moving through it all (CourseTick, every tick):
        //  - the next leg is ordered as she enters a cell, with a few cells of this one still to run - never mid-cell,
        //    and never once she has stopped at its end;
        //  - while the framework finds that next path (a tick or two with none) she glides on into the cell ahead, and
        //    when the path comes and still leads into that cell, the glide is kept instead of starting the cell again;
        //  - she is never ordered to the cell she is already bound for (the framework stops a ship dead for that);
        //  - bound for somewhere well off her bow while under way, she comes round in an arc - a short leg some 55
        //    degrees toward it, then another - instead of stopping to spin on her heel.
        class Course
        {
            public Pawn ship; public IntVec3 goal, wp, lastPos = IntVec3.Invalid;
            public int at, legAt, arcs;
            public bool pending; public IntVec3 pendCell = IntVec3.Invalid; public float pendFrac = 1f;
        }
        static readonly Dictionary<int, Course> courses = new Dictionary<int, Course>();
        static FieldInfo destF, nextCellF, costLeftF, costTotalF;

        public static bool Engaging(Pawn ship) { Plan p; return ship != null && plans.TryGetValue(ship.thingIDNumber, out p) && p.engaging; }

        // She broke off a fight, badly holed, and is running: nothing turns her back.
        public static bool BrokeOff(Pawn ship) { Plan p; return ship != null && plans.TryGetValue(ship.thingIDNumber, out p) && p.brokeOff; }

        public static void ClearCourse(Pawn ship) { if (ship != null) courses.Remove(ship.thingIDNumber); }

        // On the last leg of her run (or with no run at all): ShipPhysics takes her way off over its last cells.
        public static bool OnLastLeg(Pawn ship)
        {
            Course c;
            return ship == null || !courses.TryGetValue(ship.thingIDNumber, out c) || c.wp == c.goal;
        }

        // Within `cells` of where she is bound: the moment to give her the next course, while she still has way on.
        public static bool Nearing(Pawn ship, float cells)
        {
            Course c;
            return ship != null && courses.TryGetValue(ship.thingIDNumber, out c) && c.goal.IsValid && (ship.Position - c.goal).LengthHorizontal <= cells;
        }

        static void Go(Pawn ship, object pather, IntVec3 cell)
        {
            int now = Find.TickManager.TicksGame;
            Course c;
            bool under = movingM != null && (bool)movingM.Invoke(pather, null);
            if (under && courses.TryGetValue(ship.thingIDNumber, out c))
            {
                float left = (ship.Position - c.goal).LengthHorizontal;
                float moved = (cell - c.goal).LengthHorizontal;
                // keep the course unless the goal moved a good part of the way still to go (or it has been a long while)
                if (moved < Mathf.Max(5f, left * 0.35f) && now - c.at < 1500) return;
            }
            Course nc = new Course { ship = ship, goal = cell, at = now, lastPos = ship.Position };
            courses[ship.thingIDNumber] = nc;
            try
            {
                object ign = ignitionF == null ? null : ignitionF.GetValue(ship);
                if (ign != null && draftSetM != null) draftSetM.Invoke(ign, new object[] { true });
            }
            catch { }
            Leg(nc, pather);
        }

        const float LegLen = 14f;

        static void Leg(Course c, object pather)
        {
            c.wp = NextWaypoint(c);
            c.legAt = Find.TickManager.TicksGame;
            bool under = false;
            try
            {
                under = movingM != null && (bool)movingM.Invoke(pather, null);
                if (destF == null) destF = AccessTools.Field(pather.GetType(), "destination");
                if (under && destF != null)
                {
                    LocalTargetInfo d = (LocalTargetInfo)destF.GetValue(pather);
                    if (d.IsValid && d.Cell == c.wp) return;                    // bound there already
                }
            }
            catch { }
            // what she has made of the cell she is moving into, to give back when the new path leads into it too
            c.pending = false;
            if (under)
            {
                try
                {
                    Type pt = pather.GetType();
                    if (nextCellF == null) nextCellF = AccessTools.Field(pt, "nextCell");
                    if (costLeftF == null) costLeftF = AccessTools.Field(pt, "nextCellCostLeft");
                    if (costTotalF == null) costTotalF = AccessTools.Field(pt, "nextCellCostTotal");
                    if (nextCellF != null && costLeftF != null && costTotalF != null)
                    {
                        float total = (float)costTotalF.GetValue(pather), left = (float)costLeftF.GetValue(pather);
                        c.pendCell = (IntVec3)nextCellF.GetValue(pather);
                        c.pendFrac = total > 0.5f ? Mathf.Clamp01(left / total) : 1f;
                        c.pending = c.pendCell != c.ship.Position;
                    }
                }
                catch { c.pending = false; }
            }
            ShipWork.Acting = c.ship;
            try { startPathM.Invoke(pather, new object[] { new LocalTargetInfo(c.wp), PathEndMode.OnCell, true }); }
            finally { ShipWork.Acting = null; }
        }

        // A point a leg's length along the straight line to the goal, where the hull fits; the goal itself when near.
        // Under way and bound well off her bow, the leg is an arc's worth of turn toward it instead (at most four).
        static IntVec3 NextWaypoint(Course course)
        {
            Pawn ship = course.ship; IntVec3 goal = course.goal;
            Vector3 from = ship.Position.ToVector3Shifted(), to = goal.ToVector3Shifted();
            Vector3 d = to - from; d.y = 0f;
            float len = d.magnitude;
            float turnLen = Mathf.Clamp(6f + ShipSpawner.LengthOf(ship) * 0.4f, 8f, 14f);
            if (course.arcs < 4 && len > turnLen * 2.2f && IsMoving(ship))
            {
                Vector2 h = ShipPhysics.HeadingOf(ship);
                float hd = Mathf.Atan2(h.x, h.y) * Mathf.Rad2Deg;
                float off = Mathf.DeltaAngle(hd, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
                if (Mathf.Abs(off) > 75f)
                {
                    foreach (float by in new[] { 55f, 40f })
                    {
                        float a = (hd + Mathf.Sign(off) * by) * Mathf.Deg2Rad;
                        IntVec3 c = (from + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * turnLen).ToIntVec3();
                        if (c != goal && Fits(ship, c)) { course.arcs++; return c; }
                    }
                }
            }
            if (len <= LegLen + 6f) return goal;
            d /= len;
            foreach (float k in new[] { LegLen, LegLen * 0.8f, LegLen * 0.6f })
            {
                IntVec3 c = (from + d * k).ToIntVec3();
                if (Fits(ship, c)) return c;
            }
            return goal;
        }

        // Every tick: a ship nearing the end of her leg gets the next one as she enters a cell; one whose new path has
        // just come keeps the glide she had into the cell ahead.
        static void CourseTick()
        {
            if (courses.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            List<int> gone = null;
            List<Course> legs = null;
            foreach (KeyValuePair<int, Course> kv in courses)
            {
                Course c = kv.Value;
                Pawn ship = c.ship;
                if (ship == null || ship.Destroyed || !ship.Spawned) { (gone ?? (gone = new List<int>())).Add(kv.Key); continue; }
                if (ship.Faction == Faction.OfPlayer && ShipPhysics.RamTarget(ship) == null) { (gone ?? (gone = new List<int>())).Add(kv.Key); continue; }
                bool entered = ship.Position != c.lastPos;
                c.lastPos = ship.Position;
                object pather = patherF.GetValue(ship);
                if (pather == null) continue;
                bool under = movingM != null && (bool)movingM.Invoke(pather, null);
                if (c.pending)
                {
                    if (under)
                    {
                        c.pending = false;
                        try
                        {
                            float total = (float)costTotalF.GetValue(pather), left = (float)costLeftF.GetValue(pather);
                            if ((IntVec3)nextCellF.GetValue(pather) == c.pendCell && total > 0.5f && left > total * c.pendFrac)
                                costLeftF.SetValue(pather, total * c.pendFrac);
                        }
                        catch { }
                    }
                    else if (entered || now - c.legAt > 40) c.pending = false;
                    else
                    {
                        // still gliding into the cell ahead with no path: note how far she has got
                        try
                        {
                            float total = (float)costTotalF.GetValue(pather), left = (float)costLeftF.GetValue(pather);
                            if ((IntVec3)nextCellF.GetValue(pather) == c.pendCell && total > 0.5f) c.pendFrac = Mathf.Min(c.pendFrac, Mathf.Clamp01(left / total));
                        }
                        catch { }
                    }
                }
                if (c.wp == c.goal || !c.wp.IsValid) continue;
                float togo = (ship.Position - c.wp).LengthHorizontal;
                if ((entered && under && togo <= 7f) || (!under && now - c.legAt > 30)) (legs ?? (legs = new List<Course>())).Add(c);
            }
            if (gone != null) foreach (int k in gone) courses.Remove(k);
            if (legs != null)
            {
                foreach (Course c in legs)
                {
                    try { object pather = patherF.GetValue(c.ship); if (pather != null) Leg(c, pather); } catch { }
                }
            }
        }

        static bool Valid(Thing t, Map map)
        {
            if (t == null || !t.Spawned || t.Destroyed) return false;
            Pawn p = t as Pawn;
            if (p != null && (p.Dead || p.Downed)) return false;
            return Decks.Root(t.Map) == map;
        }

        // The nearest of the colony's pawns or ships, or any other ship its side is at war with (pawns on decks counted where
        // they are on the sea).
        static Thing Nearest(Pawn ship, Map map, Vector3 me, float range)
        {
            Thing best = null;
            float bd = range * range;
            foreach (Map m in Decks.MapsOver(map))
            {
                IReadOnlyList<Pawn> list = m.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < list.Count; i++)
                {
                    Pawn p = list[i];
                    if (p == ship || p.Dead || p.Downed || p.Faction == null) continue;
                    bool mine = p.Faction == Faction.OfPlayer;
                    bool prize = !mine && Mover.IsVehicle(p) && ship.Faction != null && p.Faction != ship.Faction && ship.Faction.HostileTo(p.Faction);
                    if (!mine && !prize) continue;
                    if (p.RaceProps != null && p.RaceProps.Animal && !Mover.IsVehicle(p)) continue;
                    Vector3 d = PosOf(p) - me; d.y = 0f;
                    float sq = d.sqrMagnitude;
                    if (sq < bd) { bd = sq; best = p; }
                }
            }
            return best;
        }

        static bool SideAttacks(Map map, Faction f)
        {
            if (f == null || map.lordManager == null) return false;
            List<Lord> lords = map.lordManager.lords;
            for (int i = 0; i < lords.Count; i++)
            {
                Lord l = lords[i];
                if (l.faction != f || l.LordJob == null) continue;
                string n = l.LordJob.GetType().Name;
                if (n.Contains("Assault") || n.Contains("Siege") || n.Contains("Raid") || n.Contains("Attack")) return true;
            }
            return false;
        }

        static float GunRange(Pawn ship)
        {
            float best = 0f;
            try
            {
                Map deck = Decks.DeckOf(ship);
                if (deck != null)
                {
                    List<Thing> guns = deck.listerThings.ThingsInGroup(ThingRequestGroup.BuildingArtificial);
                    for (int i = 0; i < guns.Count; i++)
                    {
                        Building_TurretGun g = guns[i] as Building_TurretGun;
                        if (g == null || g.AttackVerb == null) continue;
                        best = Mathf.Max(best, g.AttackVerb.EffectiveRange);
                    }
                }
            }
            catch { }
            return best > 0f ? best : 22f;
        }

        static IntVec3 ColonyCenter(Map map)
        {
            float x = 0f, z = 0f; int n = 0;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) { x += p.Position.x; z += p.Position.z; n++; }
            if (n == 0) return IntVec3.Invalid;
            return new IntVec3((int)(x / n), 0, (int)(z / n));
        }

        static bool WaterNear(Map map, IntVec3 c, int radius, out IntVec3 found) { return WaterNear(map, c, radius, out found, null); }
        static bool WaterNear(Map map, IntVec3 c, int radius, out IntVec3 found, Pawn self)
        {
            found = IntVec3.Invalid;
            if (!ShipSpawner.InSea(map, c)) c = ShipSpawner.ClampSea(map, c, 3);
            foreach (IntVec3 x in GenRadial.RadialCellsAround(c, radius, true))
            {
                if (!Water(x, map) || !ShipSpawner.InSea(map, x)) continue;
                // open water around it, so a hull fits
                bool open = true;
                for (int k = 0; k < 8 && open; k++) if (!Water(x + GenAdj.AdjacentCells[k] * 2, map)) open = false;
                if (!open) continue;
                if (self != null && !ShipSpawner.ClearOfShips(map, x, ShipSpawner.LengthOf(self), self)) continue;
                found = x;
                return true;
            }
            return false;
        }
    }
}
