// Ship physics: momentum, sliding, rocking, collisions and ramming.
//  - Momentum: a ship under way gathers speed the longer it keeps moving (heavier hulls take longer) and loses it
//    when it stops. Vehicle Framework's cost-per-tick is scaled by it.
//  - Sliding: every shove a ship gets (swells, whirlpools, the Feeder, the devil whale, blasts, collisions) is
//    momentum, not a jump: the hull glides there, drawn between cells, and settles. A slide into land or into
//    another ship is a collision of its own.
//  - Rocking: a hit sets the hull rocking and shaking, dying away (the deck and everyone on it go with it).
//  - Collisions: a ship driving into another hits it. Damage depends on speed, both hulls' size, and the sides
//    that meet: head to head hurts both the same; head into a side hurts the side far more (and a big enough hull
//    throws everyone on that deck about, overboard if they stand near the far rail); head into a stern hurts least
//    but knocks the two apart. How far each is pushed, and how hard its deck is shaken, goes by the two masses: a
//    raft bounces off a longship, which barely moves.
//  - Ram orders (right-click a hull, or "Ram a ship..."): sail for it, then stop, come about bow-on and charge once a
//    charge would reach - not by a path, which steers round other hulls. Force ram works on any ship not yours.
//  - Kamikaze: a pirate fire ship (one pirate at the helm, a hold full of explosives) rams ship after ship, and
//    goes up when it hits.
// The hull's drawn offset and rocking go through Vehicle Framework's transform, which Vehicle Map Framework draws
// the deck by, so the deck, its pawns and aiming all move together. Ocean Overhaul's smooth-turning hulls own their
// drawn angle: they rock by sway and heave only (OceanOverhaulShips.ClearForeignTurn). C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class ShipPhysics
    {
        class Body
        {
            public Pawn ship;
            public float momentum;                // 0 at rest .. 1 at full speed
            public int lastMoveTick = -9999;
            public int payTick = -1, cellTick;    // the tick momentum was last built; the tick it last changed cell
            public IntVec3 lastCell = IntVec3.Invalid;
            public float speedMul = 1f;
            public float turnMul = 1f, gearMul = 1f;   // slowed round a bend; slowed by sails and oars lost
            public int turnTick, gearTick, gearMax;
            public Vector2 vel;                   // sliding, cells per tick
            public Vector2 off;                   // slid but not yet a whole cell
            public Vector2 lunge;                 // a jolt drawn only, never committed
            public float roll, rollPhase, rollFreq = 0.13f;   // rocking, degrees
            public float shake;
            public float appliedRot, lastRot = float.NaN;
            public Vector3 appliedPos, lastPos;
            public bool posKnown;
            public int lastHit = -9999;
            public int recoilUntil = -9999;       // just rammed or rammed into: off its path while it slides apart
            public int immuneUntil = -9999;       // a second after a real collision: no damage, only pushed apart
            public int lastAground = -9999;       // the last tick it took damage for running aground
            public int blockedTick = -9999;       // the last tick its slide was stopped by something (Swell.cs ends a carry on it)
            public bool exiting;                  // sailing off past the edge of the sea
            public Vector2 exitDir;
            public float exitSpeed;
            public Action onGone;
            // DEBUG probe counters (since the last probe line)
            public int scaledN, driveN, nnCalls, nnTrue;
            public IntVec3 probeCell = IntVec3.Invalid;
            public int probeTick;
        }

        static readonly Dictionary<int, Body> bodies = new Dictionary<int, Body>();
        static readonly Dictionary<long, int> pairHit = new Dictionary<long, int>();
        const int RecoilTicks = 150, PairCooldown = 300;    // after a ram: off the path for 2.5 s; the same two can't drift into another for 5 s
        static readonly Dictionary<long, int> bumpHit = new Dictionary<long, int>();
        static readonly HashSet<string> blockedTold = new HashSet<string>();
        static long PairKey(Pawn a, Pawn b) { return Math.Min(a.thingIDNumber, b.thingIDNumber) * 1000003L + Math.Max(a.thingIDNumber, b.thingIDNumber); }
        public static bool Committing;            // a slide is being committed (Mover lets it through)
        static bool hurting;                      // damage of our own making: no extra rocking from it
        public static Thing RamBy, RamAt;         // a ram the colony meant (ShipWork.MeantFor)

        static FieldInfo transformF, posF, rotF, patherVehF, patherF, typeF;
        static PropertyInfo fullRotP, movingP;
        static bool ready;

        const float Friction = 0.93f;
        const float MaxSlide = 0.8f;
        const float Bump = 0.5f;                  // below this closing speed two hulls only nudge: no damage, a shove

        public static void Patch(Harmony h, List<string> notes)
        {
            Type veh = AccessTools.TypeByName("Vehicles.VehiclePawn");
            Type pf = AccessTools.TypeByName("Vehicles.VehiclePathFollower");
            if (veh == null || pf == null) { notes.Add("ship physics: Vehicle Framework not found"); return; }
            transformF = AccessTools.Field(veh, "transform");
            if (transformF != null)
            {
                posF = AccessTools.Field(transformF.FieldType, "position");
                rotF = AccessTools.Field(transformF.FieldType, "rotation");
            }
            fullRotP = AccessTools.Property(veh, "FullRotation");
            patherF = AccessTools.Field(veh, "vehiclePather");
            patherVehF = AccessTools.Field(pf, "vehicle");
            movingP = AccessTools.Property(pf, "Moving");
            Type vdef = AccessTools.TypeByName("Vehicles.VehicleDef");
            typeF = vdef == null ? null : AccessTools.Field(vdef, "type");
            ready = true;

            // The cost paid each tick is scaled where it is used (in the path follower's tick and its cell entry), not
            // by patching the tiny cost method itself: the runtime inlines that one into its callers, so a patch on it
            // never ran and ships never gathered speed.
            payM = AccessTools.Method(pf, "CostToPayThisTick");
            int sites = 0;
            foreach (string caller in new[] { "PatherTick", "TryEnterNextPathCell" })
            {
                MethodInfo m = AccessTools.Method(pf, caller);
                if (m == null || payM == null) continue;
                paySites = 0;
                try { h.Patch(m, null, null, new HarmonyMethod(typeof(ShipPhysics), "Pay_Transpiler")); sites += paySites; }
                catch (Exception e) { Log.Warning("[Open Seas] ship speed (" + caller + "): " + e.Message); }
            }
            notes.Add(sites > 0 ? "ships gather speed under way (" + sites + " places)" : "ships gather speed: not patched (Vehicle Framework changed)");
            try { MethodInfo insp = AccessTools.DeclaredMethod(veh, "GetInspectString") ?? AccessTools.DeclaredMethod(typeof(Pawn), "GetInspectString"); if (insp != null) h.Patch(insp, null, new HarmonyMethod(typeof(ShipPhysics), "Inspect_Post")); }
            catch (Exception e) { Log.Warning("[Open Seas] ship speed readout: " + e.Message); }
            MethodInfo tick = AccessTools.Method(typeof(TickManager), "DoSingleTick");
            if (tick != null) try { h.Patch(tick, null, new HarmonyMethod(typeof(ShipPhysics), "Tick_Post")); } catch (Exception e) { Log.Error("[Open Seas] ship physics tick: " + e.Message); }
            MethodInfo boom = AccessTools.Method(typeof(GenExplosion), "DoExplosion");
            if (boom != null) try { h.Patch(boom, null, new HarmonyMethod(typeof(ShipPhysics), "Blast_Post")); notes.Add("blasts push ships"); } catch (Exception e) { Log.Warning("[Open Seas] blasts: " + e.Message); }
            MethodInfo dmg = AccessTools.Method(typeof(Thing), "TakeDamage", new[] { typeof(DamageInfo) });
            if (dmg != null) try { h.Patch(dmg, new HarmonyMethod(typeof(ShipPhysics), "Hit_Pre")); } catch (Exception e) { Log.Warning("[Open Seas] hits rock ships: " + e.Message); }
            Type ov = AccessTools.TypeByName("Vehicles.FloatMenuOptionProvider_OrderVehicle");
            MethodInfo single = ov == null ? null : AccessTools.Method(ov, "GetSingleOption");
            if (single != null) try { h.Patch(single, new HarmonyMethod(typeof(ShipPhysics), "Order_Pre") { priority = Priority.First }); notes.Add("right-click a hull to ram it"); } catch (Exception e) { Log.Warning("[Open Seas] ram orders: " + e.Message); }
            notes.Add("ships slide, rock and collide");
            // DEBUG: NeedNewPath's answers, for the probe
            try
            {
                MethodInfo nn = AccessTools.Method(pf, "NeedNewPath");
                if (nn != null && nn.ReturnType == typeof(bool)) { h.Patch(nn, null, new HarmonyMethod(typeof(ShipPhysics), "NeedNew_Post")); notes.Add("DEBUG ship probe: on (NeedNewPath watched)"); }
                else notes.Add("DEBUG ship probe: on (NeedNewPath " + (nn == null ? "not found" : "returns " + nn.ReturnType.Name) + ")");
            }
            catch (Exception e) { Log.Warning("[Open Seas] DEBUG probe NeedNewPath: " + e.Message); }
        }

        // ------------------------------------------------------------------ DEBUG probe (temporary)
        // Every second, for each selected ship: one "[Open Seas] PROBE" line in the log with what its speed and heading
        // are made of. Remove once momentum and ramming work.
        static void NeedNew_Post(object __instance, bool __result)
        {
            try
            {
                Pawn s = patherVehF.GetValue(__instance) as Pawn;
                if (s == null || !IsShip(s)) return;
                Body b = Get(s);
                b.nnCalls++;
                if (__result) b.nnTrue++;
            }
            catch { }
        }

        static FieldInfo pCurPathF, pTotalF, pLeftF, pCtrlF, pTweenF;
        static PropertyInfo pSpeedPctP, pTargetP;
        static bool probeInit;
        static readonly List<PropertyInfo> speedProps = new List<PropertyInfo>();
        static string F(float f) { return f.ToString("0.###"); }
        static float AngleOfRot(object r) { if (r == null) return float.NaN; PropertyInfo p = r.GetType().GetProperty("AsAngle"); return p == null ? float.NaN : (float)p.GetValue(r, null); }

        static void Probe(int now)
        {
            if (Find.Selector == null) return;
            List<object> sel = Find.Selector.SelectedObjectsListForReading;
            for (int si = 0; si < sel.Count; si++)
            {
                Pawn ship = sel[si] as Pawn;
                if (ship == null || !IsShip(ship)) continue;
                Body b = Get(ship);
                object pather = patherF.GetValue(ship);
                bool moving = Moving(ship);
                int dt = now - b.probeTick;
                float movedCells = b.probeCell.IsValid ? (ship.Position - b.probeCell).LengthHorizontal : 0f;
                float moveAng = float.NaN;
                if (b.probeCell.IsValid && ship.Position != b.probeCell) moveAng = (ship.Position - b.probeCell).AngleFlat;
                bool recent = now - b.lastMoveTick < 120 || movedCells > 0f || moving;
                if (recent && pather != null)
                {
                    Type pt = pather.GetType();
                    if (!probeInit)
                    {
                        probeInit = true;
                        pCurPathF = AccessTools.Field(pt, "curPath");
                        pTotalF = AccessTools.Field(pt, "nextCellCostTotal");
                        pLeftF = AccessTools.Field(pt, "nextCellCostLeft");
                        foreach (FieldInfo fi in pt.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                        {
                            PropertyInfo sp = fi.FieldType.GetProperty("MoveSpeedPct", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                            if (sp != null) { pCtrlF = fi; pSpeedPctP = sp; break; }
                        }
                        // the framework's own code for a cell's cost, read straight from the running game
                        foreach (MethodInfo m in pt.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                        {
                            if (m.Name.IndexOf("CostToMoveIntoCell", StringComparison.Ordinal) < 0 && m.Name != "SetupMoveIntoNextCell" && m.Name != "CostToPayThisTick") continue;
                            try
                            {
                                System.Text.StringBuilder sb = new System.Text.StringBuilder("[Open Seas] PROBE IL " + m + ":");
                                foreach (CodeInstruction ci in PatchProcessor.GetOriginalInstructions(m)) sb.Append("\n  " + ci);
                                Log.Message(sb.ToString());
                            }
                            catch (Exception e) { Log.Message("[Open Seas] PROBE IL " + m.Name + ": " + e.Message); }
                        }
                        foreach (PropertyInfo pp in ship.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                            if (pp.Name.IndexOf("TicksPerMove", StringComparison.Ordinal) >= 0 || pp.Name.IndexOf("MoveSpeed", StringComparison.OrdinalIgnoreCase) >= 0 || pp.Name.IndexOf("Speed", StringComparison.Ordinal) >= 0)
                                if (pp.GetIndexParameters().Length == 0) speedProps.Add(pp);
                        Log.Message("[Open Seas] PROBE comps on " + ship.LabelShort + " (" + ship.GetType().Name + "): " + string.Join(", ", ship.AllComps.Select(c => c.GetType().Name).ToArray()));
                        Log.Message("[Open Seas] PROBE fields: curPath " + (pCurPathF != null) + ", total " + (pTotalF != null) + ", left " + (pLeftF != null) + ", controller " + (pCtrlF == null ? "none" : pCtrlF.Name + ":" + pCtrlF.FieldType.Name));
                    }
                    string s = "[Open Seas] PROBE t" + now + " " + ship.LabelShort + " @" + ship.Position + " moved " + F(movedCells) + " cells/" + dt + "t";
                    if (!float.IsNaN(moveAng)) s += " toward " + F(moveAng) + "deg";
                    s += " | moving " + moving + " momentum " + F(b.momentum) + " mul " + F(b.speedMul) + (Npc(ship) ? " (own speed: " + F(DesignTicks(ship)) + "t/cell all out, turn x" + F(b.turnMul) + ", gear x" + F(b.gearMul) + ", pace x" + F(Pace(ship)) + ")" : "") + " lastMove -" + (now - b.lastMoveTick) + "t";
                    s += " | Scaled x" + b.scaledN + " Drive x" + b.driveN;
                    try { s += " rawCost " + F((float)payM.Invoke(pather, null)); } catch (Exception e) { s += " rawCost !" + e.GetType().Name; }
                    try { if (pCtrlF != null) s += " MoveSpeedPct " + F((float)pSpeedPctP.GetValue(pCtrlF.GetValue(pather), null)); } catch (Exception e) { s += " MoveSpeedPct !" + e.GetType().Name; }
                    try { if (pTotalF != null) s += " cellTotal " + F(Convert.ToSingle(pTotalF.GetValue(pather))); if (pLeftF != null) s += " cellLeft " + F(Convert.ToSingle(pLeftF.GetValue(pather))); } catch { }
                    s += " FullCost " + F(FullCost(pather, -1f));
                    foreach (PropertyInfo pp in speedProps) { try { s += " " + pp.Name + " " + pp.GetValue(ship, null); } catch (Exception e) { s += " " + pp.Name + " !" + e.GetType().Name; } }
                    s += " | NeedNewPath " + b.nnTrue + "/" + b.nnCalls;
                    // heading
                    float full = float.NaN;
                    try { full = AngleOfRot(fullRotP.GetValue(ship, null)); } catch { }
                    s += " | Rot4 " + ship.Rotation.AsAngle + " FullRot " + F(full);
                    try { object tr = transformF.GetValue(ship); if (tr != null && rotF != null) s += " trRot " + F((float)rotF.GetValue(tr)); } catch { }
                    try
                    {
                        ThingComp tw = ship.AllComps.FirstOrDefault(c => c.GetType().Name == "CompVehicleRotationTweener");
                        if (tw != null)
                        {
                            if (pTweenF == null) { pTweenF = AccessTools.Field(tw.GetType(), "tweenedAngle"); pTargetP = AccessTools.Property(tw.GetType(), "TargetAngle"); }
                            if (pTweenF != null) s += " tweened " + F((float)pTweenF.GetValue(tw));
                            if (pTargetP != null) s += " target " + F((float)pTargetP.GetValue(tw, null));
                        }
                        else s += " (no tweener)";
                    }
                    catch (Exception e) { s += " tweener !" + e.GetType().Name; }
                    // the path ahead
                    try
                    {
                        object path = pCurPathF == null ? null : pCurPathF.GetValue(pather);
                        if (path != null)
                        {
                            PropertyInfo nl = AccessTools.Property(path.GetType(), "NodesLeft");
                            MethodInfo pk = AccessTools.Method(path.GetType(), "Peek", new[] { typeof(int) });
                            int left = nl == null ? -1 : (int)nl.GetValue(path, null);
                            s += " | path left " + left;
                            if (pk != null && left > 0)
                            {
                                IntVec3 n0 = (IntVec3)pk.Invoke(path, new object[] { 0 });
                                s += " next " + n0 + " (" + F((n0 - ship.Position).AngleFlat) + "deg)";
                                if (left > 4) { IntVec3 n4 = (IntVec3)pk.Invoke(path, new object[] { 4 }); s += " +4 " + n4 + " (" + F((n4 - ship.Position).AngleFlat) + "deg)"; }
                            }
                        }
                        else s += " | no path";
                    }
                    catch (Exception e) { s += " | path !" + e.GetType().Name; }
                    // other hulls near it
                    Vector2 ha = Heading(ship), ca = Center(ship);
                    bool driving = now - b.lastMoveTick < 12 && b.momentum > 0.12f;
                    s += " | driving " + driving;
                    foreach (Pawn o in ship.Map.mapPawns.AllPawnsSpawned)
                    {
                        if (o == ship || !Mover.IsVehicle(o) || !IsShip(o)) continue;
                        Vector2 n = Center(o) - ca;
                        float dist = n.magnitude;
                        if (dist > ShipSpawner.LengthOf(ship) + ShipSpawner.LengthOf(o) + 4f) continue;
                        s += " | near " + o.LabelShort + " d" + F(dist) + " touch " + Touch(ship, o, 0.4f) + " bowDot " + F(dist > 0.01f ? Vector2.Dot(ha, n / dist) : 0f) + " convoy " + ShipBrains.Convoy(ship, o) + (now < b.immuneUntil ? " IMMUNE" : "");
                    }
                    Log.Message(s);
                }
                b.scaledN = 0; b.driveN = 0; b.nnCalls = 0; b.nnTrue = 0;
                b.probeCell = ship.Position; b.probeTick = now;
            }
        }

        // ------------------------------------------------------------------ which hulls
        // ------------------------------------------------------------------ fire aboard
        // Fire on a ship's deck burns the hull under it: every second, about half a point of damage for each unit of
        // fire burning aboard (a deck ablaze from end to end takes a ship down in a few minutes). No rocking for it.
        static readonly Dictionary<int, float> burnOwed = new Dictionary<int, float>();
        static readonly HashSet<int> toldBurn = new HashSet<int>();
        static readonly HashSet<int> toldStranded = new HashSet<int>();
        public static void Strandings()
        {
            List<Map> maps = Find.Maps;
            for (int mi = 0; mi < maps.Count; mi++)
            {
                Map map = maps[mi];
                if (Decks.IsDeck(map)) continue;
                IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
                for (int i = pawns.Count - 1; i >= 0; i--)
                {
                    Pawn ship = pawns[i];
                    if (!Mover.IsVehicle(ship) || !IsShip(ship) || ship.Dead || Exiting(ship)) continue;
                    if (PirateShips.CanStand(ship, ship.Position)) continue;
                    Body b = Get(ship);
                    if (b.vel.sqrMagnitude > 0.0004f) continue;                     // still sliding: let it settle first
                    IntVec3 best = IntVec3.Invalid;
                    foreach (IntVec3 c in GenRadial.RadialCellsAround(ship.Position, 30f, false))
                        if (c.InBounds(map) && ShipSpawner.InSea(map, c) && PirateShips.CanStand(ship, c)) { best = c; break; }
                    if (!best.IsValid) continue;
                    Vector2 d = new Vector2(best.x - ship.Position.x, best.z - ship.Position.z);
                    Impulse(ship, d + d.normalized * 0.6f);
                    if (toldStranded.Add(ship.thingIDNumber))
                        Log.Message("[Open Seas] " + ship.LabelShort + " was stranded where its hull cannot lie (" + ship.Position + "): easing it out to " + best + ".");
                }
            }
        }

        public static void DeckFires()
        {
            List<Map> maps = Find.Maps;
            for (int mi = 0; mi < maps.Count; mi++)
            {
                Map map = maps[mi];
                if (Decks.IsDeck(map)) continue;
                IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
                for (int i = pawns.Count - 1; i >= 0; i--)
                {
                    Pawn ship = pawns[i];
                    if (!Mover.IsVehicle(ship) || !IsShip(ship) || ship.Dead) continue;
                    Map deck = Decks.DeckOf(ship);
                    if (deck == null) continue;
                    List<Thing> fires = deck.listerThings.ThingsOfDef(ThingDefOf.Fire);
                    if (fires.Count == 0) { burnOwed.Remove(ship.thingIDNumber); continue; }
                    float size = 0f;
                    for (int f = 0; f < fires.Count; f++) { Fire fire = fires[f] as Fire; size += fire != null ? fire.fireSize : 0.5f; }
                    float owed;
                    burnOwed.TryGetValue(ship.thingIDNumber, out owed);
                    owed += size * 0.5f;
                    if (owed >= 2f)
                    {
                        float hit = Mathf.Floor(owed);
                        owed -= hit;
                        hurting = true;
                        try { ship.TakeDamage(new DamageInfo(DamageDefOf.Flame, hit, 0f, -1f, null)); }
                        catch { }
                        finally { hurting = false; }
                        if (toldBurn.Add(ship.thingIDNumber) && (ship.Faction == Faction.OfPlayer || map == Find.CurrentMap))
                            Messages.Message(ship.LabelShortCap + " is burning: the fire on its deck is eating into the hull.", ship, MessageTypeDefOf.NegativeEvent, false);
                    }
                    burnOwed[ship.thingIDNumber] = owed;
                }
            }
        }

        // a vessel on the water (anything of the ship framework that is not an aircraft, on a sea or river cell)
        public static bool Afloat(Pawn p) { return IsShip(p); }

        static bool IsShip(Pawn p)
        {
            if (!ready || p == null || !p.Spawned || p.Dead || !Mover.IsVehicle(p) || GullVeh.IsGull(p)) return false;      // a storm gull is no ship
            Map m = p.Map;
            if (m == null || Decks.IsDeck(m)) return false;
            if (typeF != null)
            {
                try { object t = typeF.GetValue(p.def); if (t != null && t.ToString() == "Air") return false; } catch { }
            }
            return Powers.IsWater(p.Position, m);
        }

        static Body Get(Pawn ship)
        {
            Body b;
            if (bodies.TryGetValue(ship.thingIDNumber, out b) && b.ship == ship) return b;
            b = new Body { ship = ship, rollPhase = Rand.Range(0f, 6.28f) };
            bodies[ship.thingIDNumber] = b;
            return b;
        }

        static float Mass(Pawn ship) { return Mathf.Max(2f, ship.def.size.x * ship.def.size.z); }

        public static Vector2 HeadingOf(Pawn ship) { return Heading(ship); }

        // Ships going about their business cruise; those in a hurry (fighting, fleeing, ramming, yours) go all out.
        static int paceTick = -1;
        static readonly Dictionary<int, float> paceCache = new Dictionary<int, float>();
        static float Pace(Pawn ship)
        {
            if (ship.Faction == Faction.OfPlayer) return 1f;
            int now = Find.TickManager.TicksGame;
            if (now - paceTick >= 60) { paceTick = now; paceCache.Clear(); }
            float f;
            if (paceCache.TryGetValue(ship.thingIDNumber, out f)) return f;
            f = 1f;
            ShipsWorld w = ShipsWorld.Get;
            ShipRecord r = w == null ? null : w.RecordOf(ship);
            if (r != null)
            {
                switch (r.role)
                {
                    case ShipRole.Kamikaze: case ShipRole.Fleeing: f = 1f; break;
                    case ShipRole.Hostile: f = PirateShips.Engaging(ship) ? 1f : 0.68f; break;
                    case ShipRole.Leaving: f = 0.8f; break;
                    // an escort keeps her flagship's pace, and crowds on sail when she has fallen behind
                    case ShipRole.Escort: f = r.leader != null && r.leader.Spawned && (ship.Position - r.leader.Position).LengthHorizontal > 26f + ShipSpawner.LengthOf(r.leader) ? 1f : 0.7f; break;
                    default: f = 0.68f; break;
                }
                // a ship crossing on a contract keeps the pace that contract sets (ShipContracts.cs)
                if (r.role == ShipRole.Passer) { float cp = ShipContracts.PaceOf(ship); if (cp > 0f) f = cp; }
            }
            else if (PirateShips.IsPirateShip(ship)) f = PirateShips.Engaging(ship) ? 1f : 0.68f;
            paceCache[ship.thingIDNumber] = f;
            return f;
        }

        static Vector2 Heading(Pawn ship)
        {
            float a = ship.Rotation.AsAngle;
            float shown;
            if (OceanOverhaulShips.ShownHeading(ship, out shown)) { a = shown * Mathf.Deg2Rad; return new Vector2(Mathf.Sin(a), Mathf.Cos(a)); }   // smooth-turned: as drawn
            try { if (fullRotP != null) { object r = fullRotP.GetValue(ship, null); PropertyInfo ap = r.GetType().GetProperty("AsAngle"); if (ap != null) a = (float)ap.GetValue(r, null); } } catch { }
            a *= Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(a), Mathf.Cos(a));
        }

        static Vector2 Center(Pawn ship)
        {
            CellRect r = ship.OccupiedRect();
            return new Vector2((r.minX + r.maxX + 1) * 0.5f, (r.minZ + r.maxZ + 1) * 0.5f);
        }

        static bool Moving(Pawn ship)
        {
            try { object pa = patherF.GetValue(ship); return pa != null && (bool)movingP.GetValue(pa, null); } catch { return false; }
        }

        // ------------------------------------------------------------------ momentum
        static MethodInfo payM;
        static int paySites;
        // call CostToPayThisTick  ->  call CostToPayThisTick; ldarg.0; call Scaled
        static IEnumerable<CodeInstruction> Pay_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo scaled = AccessTools.Method(typeof(ShipPhysics), "Scaled");
            foreach (CodeInstruction ci in instructions)
            {
                yield return ci;
                if ((ci.opcode == System.Reflection.Emit.OpCodes.Call || ci.opcode == System.Reflection.Emit.OpCodes.Callvirt) && ci.operand as MethodInfo == payM)
                {
                    yield return new CodeInstruction(System.Reflection.Emit.OpCodes.Ldarg_0);
                    yield return new CodeInstruction(System.Reflection.Emit.OpCodes.Call, scaled);
                    paySites++;
                }
            }
        }

        // A ship's speed is its own momentum curve, not Vehicle Framework's acceleration on top of it: the framework
        // starts every move from next to nothing and climbs slowly, so a multiplier over it was still a crawl. For
        // ships the cost paid each tick is the full-speed cost (what the framework pays at its top speed) times the
        // momentum curve.
        static FieldInfo totalF;
        static float FullCost(object pather, float fallback)
        {
            try
            {
                if (totalF == null) totalF = AccessTools.Field(pather.GetType(), "nextCellCostTotal");
                if (totalF == null) return fallback;
                float total = (float)totalF.GetValue(pather);
                return total >= 450f ? total / 450f : 1f;
            }
            catch { return fallback; }
        }

        // ------------------------------------------------------------------ ships not the colony's: their own speed
        // A ship sailed by its own crew goes at its hull's speed, not at whatever Vehicle Framework's speed figure for
        // it has come to. That figure is the bare hull's 0.11 cells a second plus what the sails, oars and motors on its
        // deck add, and for a ship put on the sea by an event it was often the bare hull's alone: 450 ticks to cross one
        // cell - a ship that sat in one place for seconds on end, and lost what it had gained every time it was given a
        // fresh course. Here the cell ahead is crossed in the hull's own time whatever the framework made it cost:
        // a boat quick, a great hull slower; faster still (by up to a third) where the framework's own figure is.
        static bool Npc(Pawn ship) { return ship != null && ship.Faction != Faction.OfPlayer; }

        // ticks to cross one cell, all out
        static float DesignTicks(Pawn ship)
        {
            float len = Mathf.Max(ship.def.size.x, ship.def.size.z);
            return Mathf.Clamp(5.5f + 0.22f * len, 6.5f, 12.5f);
        }

        // seconds' worth of ticks to gather full way, and to lose it
        static float AccelTicks(Pawn ship)
        {
            float len = Mathf.Max(ship.def.size.x, ship.def.size.z);
            return Mathf.Clamp(110f + 9f * len, 150f, 420f);
        }

        static FieldInfo nextCellF;
        static float DesignPay(Pawn ship, object pather, float fallback)
        {
            try
            {
                if (totalF == null) totalF = AccessTools.Field(pather.GetType(), "nextCellCostTotal");
                if (totalF == null) return fallback;
                float total = Mathf.Max(1f, (float)totalF.GetValue(pather));
                if (nextCellF == null) nextCellF = AccessTools.Field(pather.GetType(), "nextCell");
                bool diag = false;
                if (nextCellF != null)
                {
                    IntVec3 n = (IntVec3)nextCellF.GetValue(pather), p = ship.Position;
                    diag = n.x != p.x && n.z != p.z;
                }
                float design = DesignTicks(ship);
                float own = diag ? total / 1.41421f : total;                 // the framework's time for it, as a straight step
                float ticks = total >= 449f ? design : Mathf.Clamp(own, design * 0.67f, design);
                if (diag) ticks *= 1.41421f;
                return total / ticks;
            }
            catch { return fallback; }
        }

        // Round a bend she slows, and comes on again as she steadies; her way comes off over the last cells of a run.
        static float TurnMul(Pawn ship, Body b, int now)
        {
            if (now - b.turnTick < 5) return b.turnMul;
            b.turnTick = now;
            float target = 1f;
            try
            {
                float want; int left;
                if (ShipHeading.CourseAhead(ship, out want, out left))
                {
                    Vector2 h = Heading(ship);
                    float off = Mathf.Abs(Mathf.DeltaAngle(Mathf.Atan2(h.x, h.y) * Mathf.Rad2Deg, want));
                    target = Mathf.Lerp(1f, 0.5f, Mathf.InverseLerp(20f, 100f, off));
                    if (left < 5 && PirateShips.OnLastLeg(ship)) target *= Mathf.Lerp(0.55f, 1f, left / 5f);
                }
            }
            catch { }
            b.turnMul = Mathf.MoveTowards(b.turnMul, target, 0.07f);
            return b.turnMul;
        }

        // What she has left to sail by, of what she had when first seen: sails, oars and motors shot away slow her (to
        // two fifths with none left; a helm with nobody at it stops her altogether, as before).
        static float GearMul(Pawn ship, Body b, int now)
        {
            if (b.gearTick > 0 && now - b.gearTick < 250) return b.gearMul;
            b.gearTick = Math.Max(1, now);
            int n = -1;
            try { n = ShipSpawner.SailingGear(ship); } catch { }
            if (n < 0) { b.gearMul = 1f; return 1f; }
            if (n > b.gearMax) b.gearMax = n;
            b.gearMul = b.gearMax <= 0 ? 1f : Mathf.Lerp(0.4f, 1f, (float)n / b.gearMax);
            return b.gearMul;
        }

        static float Scaled(float cost, object pather)
        {
            Pawn ship0 = null;
            try { ship0 = patherVehF.GetValue(pather) as Pawn; } catch { }
            if (!IsShip(ship0)) return cost;
            float r = Npc(ship0) ? DesignPay(ship0, pather, cost) : FullCost(pather, cost);
            Pay_Post(pather, ref r);
            Get(ship0).scaledN++;
            try { Pawn s = patherVehF.GetValue(pather) as Pawn; if (s != null && IsShip(s) && toldSpeed.Add(s.thingIDNumber)) Log.Message("[Open Seas] " + s.LabelShort + " gathers speed through its path follower (x" + r.ToString("0.00") + " of its cost now)."); } catch { }
            return r;
        }

        // Whatever the path follower does, a ship under way gathers speed: any tick in which the scaled cost was not
        // paid there (another mod's version of the tick, a copy of the code the patch never reached), the difference
        // is paid here, straight off the cost of the cell it is moving into.
        static FieldInfo nextLeftF;
        static readonly HashSet<int> toldSpeed = new HashSet<int>(), toldDrive = new HashSet<int>();
        static void Drive(int now)
        {
            if (payM == null || patherF == null) return;
            List<Map> maps = Find.Maps;
            for (int mi = 0; mi < maps.Count; mi++)
            {
                Map map = maps[mi];
                if (Decks.IsDeck(map)) continue;
                IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < pawns.Count; i++)
                {
                    Pawn ship = pawns[i];
                    if (!Mover.IsVehicle(ship) || !IsShip(ship) || !Moving(ship)) continue;
                    Body b = Get(ship);
                    if (b.payTick == now) continue;                                     // paid through the path follower already
                    object pather = patherF.GetValue(ship);
                    if (pather == null) continue;
                    if (nextLeftF == null) nextLeftF = AccessTools.Field(pather.GetType(), "nextCellCostLeft");
                    if (nextLeftF == null) return;
                    float left = (float)nextLeftF.GetValue(pather);
                    if (left <= 0f) continue;
                    float pct = (float)payM.Invoke(pather, null);
                    float r = Npc(ship) ? DesignPay(ship, pather, pct) : FullCost(pather, pct);
                    Pay_Post(pather, ref r);
                    nextLeftF.SetValue(pather, left - (r - pct));
                    b.driveN++;
                    if (toldDrive.Add(ship.thingIDNumber))
                        Log.Message("[Open Seas] " + ship.LabelShort + " gathers speed by the physics tick (its path follower's cost was not scaled; x" + b.speedMul.ToString("0.00") + " now).");
                }
            }
        }

        // the ship's inspect pane: how fast it is going, so the momentum can be seen
        static void Inspect_Post(Pawn __instance, ref string __result)
        {
            try
            {
                if (!IsShip(__instance) || !__instance.Spawned) return;
                Body b = Get(__instance);
                int now = Find.TickManager.TicksGame;
                if (now - b.lastMoveTick > 60 && b.vel.sqrMagnitude < 0.0001f) return;
                string s = "Under way: speed x" + b.speedMul.ToString("0.00") + ", momentum " + Mathf.RoundToInt(b.momentum * 100f) + "%" + (Charging(__instance) ? " (charging)" : "");
                __result = string.IsNullOrEmpty(__result) ? s : __result + "\n" + s;
            }
            catch { }
        }

        static void Pay_Post(object __instance, ref float __result)
        {
            try
            {
                Pawn ship = patherVehF.GetValue(__instance) as Pawn;
                if (!IsShip(ship)) return;
                Body b = Get(ship);
                int now = Find.TickManager.TicksGame;
                if (b.payTick == now) { __result *= b.speedMul; return; }
                b.payTick = now;
                if (Npc(ship))
                {
                    // her way is kept through a change of course (the framework drops her path for a tick or two while
                    // it finds the next) and comes off gradually when she stops (Step), instead of going at once
                    float accel = AccelTicks(ship);
                    b.lastMoveTick = now;
                    b.momentum = Mathf.Min(1f, b.momentum + 1f / accel);
                    float m = b.momentum, ease = m * m * (3f - 2f * m);
                    b.speedMul = Mathf.Lerp(0.3f, 1f, ease) * Pace(ship) * TurnMul(ship, b, now) * GearMul(ship, b, now);
                    __result *= b.speedMul;
                    return;
                }
                if (now - b.lastMoveTick > 45 && b.vel.sqrMagnitude < 0.0004f) b.momentum = 0f;      // it had stopped: off the mark again
                b.lastMoveTick = now;
                // a steady climb: off the mark slowly, past normal speed in a few seconds, flying at the top
                float accelTicks = 600f;                                                      // full speed in 10 seconds
                b.momentum = Mathf.Min(1f, b.momentum + 1f / accelTicks);
                b.speedMul = Mathf.Lerp(0.15f, 2.4f, b.momentum) * Pace(ship);
                __result *= b.speedMul;
            }
            catch { }
        }

        // ------------------------------------------------------------------ pushes
        // A shove of `cells` cells along `step`, as a slide. False when the ship cannot be pushed (moored, unforced).
        public static bool Push(Pawn ship, IntVec3 step, int cells, bool force)
        {
            if (!IsShip(ship) || step == IntVec3.Zero || cells <= 0) return false;
            if (!force && Mover.Moored(ship)) return false;
            Vector2 d = new Vector2(step.x, step.z);
            d.Normalize();
            Impulse(ship, d * cells);
            return true;
        }

        // Adds a slide that will carry the ship about `dist` (vector, cells) and rocks it a little.
        public static void Impulse(Pawn ship, Vector2 dist)
        {
            if (!IsShip(ship)) return;
            Body b = Get(ship);
            b.vel += dist * (1f - Friction);
            if (b.vel.magnitude > MaxSlide) b.vel = b.vel.normalized * MaxSlide;
            Rock(b, Mathf.Clamp(dist.magnitude * 1.6f, 0.5f, 9f), 0.04f * dist.magnitude);
        }

        // Carried by a swell's crest (Swell.cs, every tick of the ride): the slide is eased onto the crest's own speed,
        // with a little more or less to hold the hull about CarryGap cells behind the crest - a steady glide, the cells
        // committed by the slide as usual. Not a shove per cell (that surged, stalled and shook the hull every step).
        // `behind`: how far the crest is ahead of the ship's cell, along `dir`.
        const float CarryGap = 1f;
        public static bool Carry(Pawn ship, Vector2 dir, float crestSpeed, float behind)
        {
            if (!IsShip(ship) || dir.sqrMagnitude < 0.0001f) return false;
            Body b = Get(ship);
            if (b.exiting || charges.ContainsKey(ship.thingIDNumber)) return true;
            dir.Normalize();
            float lag = behind - Vector2.Dot(b.off, dir);                     // from where the hull is drawn
            float want = Mathf.Clamp(crestSpeed + (lag - CarryGap) * 0.03f, 0f, crestSpeed * 1.5f + 0.03f);
            float along = Vector2.Dot(b.vel, dir);
            Vector2 across = b.vel - dir * along;
            float eff = along * Friction;                                    // what the next step would move it
            eff += (want - eff) * 0.2f;
            b.vel = across * 0.85f + dir * (eff / Friction);
            b.roll = Mathf.Max(b.roll, 2.5f);                                // riding the swell: a steady, gentle roll
            return true;
        }

        public static bool CarryBlocked(Pawn ship)
        {
            Body b;
            return ship != null && bodies.TryGetValue(ship.thingIDNumber, out b) && b.ship == ship && Find.TickManager.TicksGame - b.blockedTick <= 3;
        }

        static void Rock(Body b, float deg, float shake)
        {
            b.roll = Mathf.Min(16f, b.roll + deg);
            b.shake = Mathf.Min(0.45f, b.shake + shake);
        }

        // Any hit on a hull rocks it; a heavy one from a direction pushes it.
        static void Hit_Pre(Thing __instance, DamageInfo dinfo)
        {
            if (hurting || !ready) return;
            try
            {
                Pawn ship = __instance as Pawn;
                if (ship == null || !Mover.IsVehicle(ship) || !IsShip(ship)) return;
                float amt = dinfo.Amount;
                if (amt < 3f) return;
                Body b = Get(ship);
                float k = 12f / Mathf.Sqrt(Mass(ship));
                Rock(b, Mathf.Clamp(amt / 14f * k, 0.4f, 10f), Mathf.Clamp(amt / 600f * k, 0f, 0.25f));
                Vector2 dir = Vector2.zero;
                if (dinfo.Angle >= 0f) { float a = dinfo.Angle * Mathf.Deg2Rad; dir = new Vector2(Mathf.Sin(a), Mathf.Cos(a)); }
                else if (dinfo.Instigator != null && dinfo.Instigator.Spawned && dinfo.Instigator.Map == ship.Map)
                {
                    Vector3 o = dinfo.Instigator.DrawPos;
                    dir = Center(ship) - new Vector2(o.x, o.z);
                    if (dir.sqrMagnitude > 0.01f) dir.Normalize();
                }
                if (dir != Vector2.zero && amt >= 25f) Impulse(ship, dir * Mathf.Clamp(amt / 60f * k, 0f, 3f));
            }
            catch { }
        }

        static void Blast_Post(IntVec3 center, Map map, float radius, DamageDef damType, int damAmount)
        {
            if (!ready || map == null || damType == null || !damType.harmsHealth || radius < 1f) return;
            try
            {
                Map root = Decks.Root(map);
                if (root == null || Decks.IsDeck(root)) return;
                Vector3 c3 = Decks.ToSea(map, center.ToVector3Shifted());
                Vector2 c = new Vector2(c3.x, c3.z);
                Pawn own = Decks.IsDeck(map) ? Decks.ShipOf(map) : null;
                float power = (damAmount > 0 ? damAmount : damType.defaultDamage) * Mathf.Sqrt(radius);
                IReadOnlyList<Pawn> pawns = root.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < pawns.Count; i++)
                {
                    Pawn s = pawns[i];
                    if (!Mover.IsVehicle(s) || !IsShip(s)) continue;
                    Vector2 d = Center(s) - c;
                    float reach = radius + ShipSpawner.LengthOf(s) * 0.5f + 1f;
                    float dist = d.magnitude;
                    if (dist > reach) continue;
                    float fall = 1f - dist / reach;
                    float k = 12f / Mathf.Sqrt(Mass(s));
                    Body b = Get(s);
                    if (s == own || dist < 0.5f)
                    {
                        // a blast on its own deck: it heaves and rocks more than it moves
                        Rock(b, Mathf.Clamp(power / 12f * k, 1f, 14f), Mathf.Clamp(power / 300f * k, 0.05f, 0.4f));
                        if (dist > 0.5f) Impulse(s, d.normalized * Mathf.Clamp(power / 90f * k, 0f, 1.5f));
                        continue;
                    }
                    Impulse(s, d / dist * Mathf.Clamp(power / 40f * k * fall, 0f, 5f));
                    Rock(b, Mathf.Clamp(power / 16f * k * fall, 0.5f, 12f), Mathf.Clamp(power / 400f * k * fall, 0f, 0.3f));
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] ship physics, blast: " + e.Message, 0x5A1B1A57); }
        }

        // ------------------------------------------------------------------ the tick
        static void Tick_Post()
        {
            if (!ready) return;
            int now = Find.TickManager.TicksGame;
            try
            {
                List<int> gone = null;
                foreach (KeyValuePair<int, Body> kv in bodies)
                {
                    Body b = kv.Value;
                    if (b.ship == null || b.ship.Destroyed || !b.ship.Spawned) { (gone ?? (gone = new List<int>())).Add(kv.Key); continue; }
                    Step(b, now);
                }
                if (gone != null) foreach (int k in gone) bodies.Remove(k);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] ship physics: " + e, 0x5A1B1A58); }
            try { Drive(now); } catch (Exception e) { Log.ErrorOnce("[Open Seas] ship speed: " + e, 0x5A1B1A5B); }
            if (now % 60 == 0) { try { Probe(now); } catch (Exception e) { Log.ErrorOnce("[Open Seas] DEBUG probe: " + e, 0x5A1B1A5C); } }
            if (now % 120 == 37) { try { ShipSpawner.ClaimAbandoned(); } catch { } }
            if (now % 15 == 4) { try { RamTick(now); } catch (Exception e) { Log.ErrorOnce("[Open Seas] ram orders: " + e.Message, 0x5A1B1A5A); } }
            if (now % 2 == 0)
            {
                try { Collisions(now); } catch (Exception e) { Log.ErrorOnce("[Open Seas] ship collisions: " + e, 0x5A1B1A59); }
            }
        }

        // The ship sails on past the edge of the sea - drawn gliding off, deck and all - and then is gone.
        public static void SailOff(Pawn ship, Vector2 dir, Action gone)
        {
            if (!ready || ship == null || !ship.Spawned) { if (gone != null) gone(); return; }
            Body b = Get(ship);
            if (b.exiting) return;
            b.exiting = true; b.exitDir = dir.normalized; b.exitSpeed = 0.04f; b.onGone = gone; b.vel = Vector2.zero;
            try { object pa = patherF.GetValue(ship); MethodInfo stop = pa == null ? null : AccessTools.Method(pa.GetType(), "StopDead"); if (stop != null) stop.Invoke(pa, null); } catch { }
        }

        public static bool Exiting(Pawn ship)
        {
            Body b;
            return ship != null && bodies.TryGetValue(ship.thingIDNumber, out b) && b.ship == ship && b.exiting;
        }

        static void Step(Body b, int now)
        {
            Pawn ship = b.ship;
            if (b.exiting && now % 15 == 0 && ShipSpawner.HasOutsiders(ship))
            {
                b.exiting = false; b.onGone = null; b.exitSpeed = 0f;
                b.vel = -b.exitDir * Mathf.Min(0.3f, b.off.magnitude * 0.07f);         // glides back onto the map
                Messages.Message(ship.LabelShortCap + " has turned back: someone is aboard.", ship, MessageTypeDefOf.NeutralEvent, false);
            }
            if (b.exiting)
            {
                b.exitSpeed = Mathf.Min(0.16f, b.exitSpeed + 0.0015f);
                b.off += b.exitDir * b.exitSpeed;
                b.roll = Mathf.Max(b.roll, 1.5f); b.rollPhase += b.rollFreq * 0.5f;
                Apply(b, now);
                if (b.off.magnitude > ShipSpawner.LengthOf(ship) + 4f)
                {
                    Action a = b.onGone; b.onGone = null; b.exiting = false;
                    try { if (a != null) a(); } catch (Exception e) { Log.Warning("[Open Seas] a ship sailing off: " + e.Message); }
                }
                return;
            }
            if (!IsShip(ship)) { b.vel = Vector2.zero; b.off = Vector2.zero; b.roll = 0f; b.shake = 0f; b.lunge = Vector2.zero; Apply(b, now); return; }
            if (ship.Position != b.lastCell) { b.lastCell = ship.Position; b.cellTick = now; }
            if (now - b.lastMoveTick > 60 && now - b.cellTick > 120) b.momentum = Mathf.Max(0f, b.momentum - 0.015f);   // truly stopped: it bleeds off
            else if (Npc(ship) && now - b.lastMoveTick > 3 && b.momentum > 0f) b.momentum = Mathf.Max(0f, b.momentum - 1f / (AccelTicks(ship) * 0.8f));   // not under way: her way comes off

            // a hard slide leaves a wake
            float sp = b.vel.magnitude;
            if (sp > 0.1f && now % 5 == 0 && ship.Spawned)
            {
                Vector2 back = Center(ship) - b.vel.normalized * (ShipSpawner.LengthOf(ship) * 0.4f);
                try { FleckMaker.WaterSplash(new Vector3(back.x, 0f, back.y), ship.Map, 1.4f + sp * 4f, 3f + sp * 8f); } catch { }
            }

            // slide
            b.vel *= Friction;
            // knocked apart by a ram: its own sailing would drive it straight back into the other hull (and ram again
            // the moment the immunity ran out, round and round until one sank), so it is kept off its path while it slides
            if (now < b.recoilUntil && !charges.ContainsKey(ship.thingIDNumber) && now % 10 == 0 && Moving(ship)) PirateShips.Halt(ship);
            if (charges.Count > 0) ChargeTick(b, now);
            if (b.vel.sqrMagnitude < 0.00002f) b.vel = Vector2.zero;
            b.off += b.vel;
            if (b.vel == Vector2.zero) b.off *= 0.9f;                                  // settle onto its cell
            for (int guard = 0; guard < 3; guard++)
            {
                int sx = Mathf.Abs(b.off.x) >= 0.5f ? Math.Sign(b.off.x) : 0;
                int sz = Mathf.Abs(b.off.y) >= 0.5f ? Math.Sign(b.off.y) : 0;
                if (sx == 0 && sz == 0) break;
                IntVec3 step = new IntVec3(sx, 0, sz);
                if (PirateShips.CanStand(ship, ship.Position) && !PirateShips.CanStand(ship, ship.Position + step) && !AtEdge(ship, ship.OccupiedRect().MovedBy(new IntVec2(sx, sz))))
                {
                    // too near land for this hull to lie: it just comes to rest, no harm done
                    Vector2 d = new Vector2(sx, sz).normalized;
                    b.vel -= d * Mathf.Max(0f, Vector2.Dot(b.vel, d));
                    b.off = new Vector2(Mathf.Clamp(b.off.x, -0.45f, 0.45f), Mathf.Clamp(b.off.y, -0.45f, 0.45f));
                    b.blockedTick = now;
                    break;
                }
                bool ok = false;
                Committing = true;
                try { ok = Mover.TryShove(ship, step, 1, true); } catch { }
                finally { Committing = false; }
                if (ok) { b.off -= new Vector2(sx, sz); continue; }
                Blocked(b, step, now);
                break;
            }
            b.lunge *= 0.82f;
            b.roll *= b.roll > 4f ? 0.96f : 0.975f;
            b.shake *= 0.85f;
            b.rollPhase += b.rollFreq;
            Apply(b, now);
        }

        public static float SlideAlong(Pawn ship, Vector2 dir) { return IsShip(ship) ? Vector2.Dot(Get(ship).vel, dir.normalized) : 0f; }

        static bool AtEdge(Pawn ship, CellRect ahead)
        {
            foreach (IntVec3 c in ahead) if (!ShipSpawner.InSea(ship.Map, c)) return true;
            return false;
        }

        // A slide that ran into something: another hull is a collision; land or a wreck stops it hard.
        static void Blocked(Body b, IntVec3 step, int now)
        {
            Pawn ship = b.ship;
            Map map = ship.Map;
            b.blockedTick = now;
            Vector2 dir = new Vector2(step.x, step.z).normalized;
            float speed = Mathf.Max(0f, Vector2.Dot(b.vel, dir));
            Pawn other = null;
            // the cells it would have covered: by the game's count and by Vehicle Framework's (they can differ by a row)
            CellRect ahead = ship.OccupiedRect().MovedBy(new IntVec2(step.x, step.z));
            CellRect aheadVf = Mover.HullRectAt(ship, ship.Position + step);
            bool aground = false;                                    // water this hull cannot lie in, or something solid
            for (int pass = 0; pass < 2 && other == null; pass++)
                foreach (IntVec3 c in pass == 0 ? ahead : aheadVf)
                {
                    if (!c.InBounds(map)) continue;
                    List<Thing> here = map.thingGrid.ThingsListAtFast(c);
                    for (int i = 0; i < here.Count; i++)
                    {
                        Pawn p = here[i] as Pawn;
                        if (p != null && p != ship && Mover.IsVehicle(p)) { other = p; break; }
                    }
                    if (other != null) break;
                    if (!PirateShips.CanStand(ship, c)) aground = true;
                }
            Charge charge;
            bool charging = charges.TryGetValue(ship.thingIDNumber, out charge);
            if (other != null && IsShip(other) && (ShipBrains.Convoy(ship, other) || Boarding.Locked(ship, other))) { /* a fleet-mate, or grappled: it just stops against it */ }
            else if (other != null && IsShip(other))
            {
                // a charge that meets a hull is the ram it was ordered for (and ends there: it used to keep charging
                // into it tick after tick)
                if (charging) { charges.Remove(ship.thingIDNumber); Collide(ship, other, Mathf.Lerp(0.6f, 1.8f, Mathf.Clamp01(speed / ChargeTop)), true, now); }
                else
                {
                    // A hull sliding off a ram, still lying against (or in) the one that struck it, is not a second
                    // ram: it is only nudged clear. (It used to be: the knocked hull's own slide rammed the striker
                    // again the moment the second of immunity ran out, hurting both crews for nothing.)
                    int last;
                    bool justHit = pairHit.TryGetValue(PairKey(ship, other), out last) && now - last < PairCooldown;
                    float impact = speed * 14f;
                    if (justHit || Touch(ship, other, -0.4f)) impact = Mathf.Min(impact, Bump * 0.9f);
                    Collide(ship, other, impact, false, now);
                }
            }
            else if (AtEdge(ship, ahead)) { if (charging) charges.Remove(ship.thingIDNumber); /* the edge of the sea: it just comes to rest there */ }
            else if (aground)
            {
                // really run aground (land, rocks, a wreck): once, and a charge ends there
                if (charging) charges.Remove(ship.thingIDNumber);
                if (speed > 0.06f && now - b.lastAground > 60)
                {
                    b.lastAground = now;
                    hurting = true;
                    try { ship.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Min(speed, 0.35f) * 160f, 1f, new Vector3(dir.x, 0f, dir.y).AngleFlat(), null)); }
                    finally { hurting = false; }
                    Rock(b, speed * 40f, speed);
                    Effects(ship.Position + step, map, speed * 4f);
                }
            }
            else
            {
                // Nothing there that should stop a ship (it used to count as running aground: an Ocean Overhaul
                // warship ordered to charge was damaged every tick it could not move, its crew thrown about, until
                // it sank). It only comes to rest; said once per hull kind so the cause can be found.
                if (charging) charges.Remove(ship.thingIDNumber);
                if (blockedTold.Add(ship.def.defName))
                    Log.Warning("[Open Seas] " + ship.LabelShort + " (" + ship.def.defName + ") at " + ship.Position + " could not slide " + step + " though no hull, land or map edge is in the way (speed " + F(speed) + ", facing " + ship.Rotation.ToStringHuman() + ", hull " + ahead + " / " + aheadVf + "). It stops; no damage.");
            }
            b.vel = -dir * speed * 0.3f + (b.vel - dir * Vector2.Dot(b.vel, dir));
            b.off = new Vector2(Mathf.Clamp(b.off.x, -0.45f, 0.45f), Mathf.Clamp(b.off.y, -0.45f, 0.45f));
        }

        static void Apply(Body b, int now)
        {
            Pawn ship = b.ship;
            if (transformF == null) return;
            object tr = transformF.GetValue(ship);
            if (tr == null) return;
            float rock = b.roll * Mathf.Sin(b.rollPhase);
            float jx = b.shake * Mathf.Sin(now * 1.9f), jz = b.shake * Mathf.Cos(now * 2.3f) * 0.6f;
            float heave = b.roll * 0.012f * Mathf.Sin(b.rollPhase * 1.31f + 1f);
            Vector3 wantPos = new Vector3(b.off.x + b.lunge.x + jx, 0f, b.off.y + b.lunge.y + jz + heave);
            if (Mathf.Abs(rock) < 0.01f) rock = 0f;
            if (wantPos.sqrMagnitude < 0.00001f) wantPos = Vector3.zero;
            // Ocean Overhaul's smooth-turning hulls own their drawn angle (any change to it, it keeps and adds to): they
            // rock by sway and heave only, and anything left over in their angle is cleared
            if (OceanOverhaulShips.SteersOwnHeading(ship))
            {
                b.appliedRot = 0f; b.lastRot = float.NaN;
                if (rotF != null) OceanOverhaulShips.ClearForeignTurn(ship, tr, rotF);
                Vector2 side = Heading(ship); side = new Vector2(side.y, -side.x);
                wantPos += new Vector3(side.x, 0f, side.y) * (rock * 0.012f);
            }
            else if (rotF != null && (rock != 0f || b.appliedRot != 0f))
            {
                float cur = (float)rotF.GetValue(tr);
                float baseRot = !float.IsNaN(b.lastRot) && Mathf.Abs(cur - b.lastRot) < 0.0001f ? cur - b.appliedRot : cur;
                float w = baseRot + rock;
                rotF.SetValue(tr, w);
                b.appliedRot = rock; b.lastRot = w;
            }
            if (posF != null && (wantPos != Vector3.zero || b.appliedPos != Vector3.zero))
            {
                Vector3 cur = (Vector3)posF.GetValue(tr);
                if (!b.posKnown) { b.posKnown = true; if (cur.magnitude < 1.5f) cur = Vector3.zero; b.lastPos = cur; b.appliedPos = Vector3.zero; }
                Vector3 basePos = (cur - b.lastPos).sqrMagnitude < 0.000001f ? cur - b.appliedPos : cur;
                Vector3 w = basePos + wantPos;
                posF.SetValue(tr, w);
                b.appliedPos = wantPos; b.lastPos = w;
            }
        }

        // ------------------------------------------------------------------ collisions
        static readonly List<Pawn> ships = new List<Pawn>();

        static void Collisions(int now)
        {
            List<Map> maps = Find.Maps;
            for (int mi = 0; mi < maps.Count; mi++)
            {
                Map map = maps[mi];
                if (Decks.IsDeck(map)) continue;
                ships.Clear();
                IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < pawns.Count; i++) if (Mover.IsVehicle(pawns[i]) && IsShip(pawns[i])) ships.Add(pawns[i]);
                if (ships.Count < 2) continue;
                if (now % 15 == 0) Separate(now);
                for (int i = 0; i < ships.Count; i++)
                {
                    Pawn a = ships[i];
                    Body ba = Get(a);
                    bool kamikaze = IsKamikaze(a);
                    bool driving = now - ba.lastMoveTick < 12 && ba.momentum > 0.12f;
                    if (charges.ContainsKey(a.thingIDNumber)) continue;
                    // one of the colony's ships pressed bow-on against another hull, its route running on through it:
                    // the framework will not let it into the other's cells and it only wriggles. It runs into it -
                    // a ram if it had way on, else a shove - and stops there.
                    if (a.Faction == Faction.OfPlayer && now % 15 == 0 && Moving(a) && Pressed(a, ba, now)) continue;
                    Pawn ramAt = RamTarget(a);
                    if (!driving && !kamikaze && ramAt == null) continue;
                    Vector2 ca = Center(a), ha = Heading(a);
                    for (int j = 0; j < ships.Count; j++)
                    {
                        if (i == j) continue;
                        Pawn o = ships[j];
                        if (!Touch(a, o, kamikaze ? 1.5f : 0.4f)) continue;
                        if (kamikaze && o.Faction != a.Faction) { Detonate(a, o, now); return; }
                        if (o == ramAt && now - ba.lastMoveTick < 90)
                        {
                            // an ordered ram lands whenever it reaches the hull under way, however it comes in
                            rams.Remove(a.thingIDNumber);
                            Collide(a, o, Mathf.Max(0.45f, ba.momentum * 1.3f), true, now);
                            continue;
                        }
                        if (!driving) continue;
                        if (ShipBrains.Convoy(a, o) || Boarding.Locked(a, o)) continue;     // fleet-mates never ram each other; a boarder comes alongside
                        Vector2 n = Center(o) - ca;
                        if (n.sqrMagnitude < 0.01f) continue;
                        n.Normalize();
                        if (Vector2.Dot(ha, n) < 0.35f) continue;                        // not heading into it
                        long key = PairKey(a, o);
                        int last;
                        if (bumpHit.TryGetValue(key, out last) && now - last < 30) continue;
                        if (pairHit.TryGetValue(key, out last) && now - last < PairCooldown) continue;   // just rammed: no drifting back into a second ram
                        if (now < ba.recoilUntil) continue;
                        Body bo = Get(o);
                        float closing = ba.momentum * Vector2.Dot(ha, n) + Vector2.Dot(ba.vel, n) * 14f;
                        if (now - bo.lastMoveTick < 12) closing += bo.momentum * Vector2.Dot(Heading(o), -n);
                        closing -= Vector2.Dot(bo.vel, n) * 14f;
                        if (closing < 0.12f) continue;
                        Collide(a, o, closing, true, now);
                    }
                }
            }
        }

        static readonly HashSet<long> toldPressed = new HashSet<long>();
        static bool Pressed(Pawn a, Body ba, int now)
        {
            Vector2 ha = Heading(a);
            for (int j = 0; j < ships.Count; j++)
            {
                Pawn o = ships[j];
                if (o == a || ShipBrains.Convoy(a, o) || Boarding.Locked(a, o)) continue;
                if (!Touch(a, o, 0.4f)) continue;
                Vector2 n = new Vector2(o.DrawPos.x - a.DrawPos.x, o.DrawPos.z - a.DrawPos.z);
                if (n.sqrMagnitude < 0.01f) continue;
                n.Normalize();
                if (Vector2.Dot(ha, n) < 0.35f) continue;                                // not bow-on
                Collide(a, o, Mathf.Max(ba.momentum * 1.2f, 0.25f), true, now);
                PirateShips.Halt(a);
                if (toldPressed.Add(PairKey(a, o) ^ (now / 2500)))
                    Messages.Message(a.LabelShortCap + " has run into " + o.LabelShort + " and stopped. Use Ram for a charge.", a, MessageTypeDefOf.NeutralEvent, false);
                return true;
            }
            return false;
        }

        // The hull as it lies: a rectangle along the ship's heading, a little inside its footprint (the bow and stern
        // taper), at where it is drawn. Two hulls touch when the rectangles, grown by `margin`, overlap.
        static bool Touch(Pawn a, Pawn b, float margin)
        {
            Vector3 pa = a.DrawPos, pb = b.DrawPos;
            Vector2 d = new Vector2(pb.x - pa.x, pb.z - pa.z);
            Vector2 fa = Heading(a), fb = Heading(b);
            Vector2 sa = new Vector2(fa.y, -fa.x), sb = new Vector2(fb.y, -fb.x);
            float la = a.def.size.z * 0.5f * 0.85f + margin * 0.5f, wa = a.def.size.x * 0.5f * 0.8f + margin * 0.5f;
            float lb = b.def.size.z * 0.5f * 0.85f + margin * 0.5f, wb = b.def.size.x * 0.5f * 0.8f + margin * 0.5f;
            if (la <= 0f || wa <= 0f || lb <= 0f || wb <= 0f) return false;
            Vector2[] axes = { fa, sa, fb, sb };
            for (int i = 0; i < 4; i++)
            {
                Vector2 ax = axes[i];
                float ra = la * Mathf.Abs(Vector2.Dot(fa, ax)) + wa * Mathf.Abs(Vector2.Dot(sa, ax));
                float rb = lb * Mathf.Abs(Vector2.Dot(fb, ax)) + wb * Mathf.Abs(Vector2.Dot(sb, ax));
                if (Mathf.Abs(Vector2.Dot(d, ax)) > ra + rb) return false;
            }
            return true;
        }

        // Hulls that ended up lying in each other (an odd angle, a slide) are eased apart - never damaged for it.
        static void Separate(int now)
        {
            for (int i = 0; i < ships.Count; i++)
                for (int j = i + 1; j < ships.Count; j++)
                {
                    Pawn a = ships[i], o = ships[j];
                    if (!Touch(a, o, -0.4f)) continue;                                // really lying in each other
                    if (Boarding.Locked(a, o)) continue;
                    Vector2 n = Center(o) - Center(a);
                    if (n.sqrMagnitude < 0.01f) { Vector2 hh = Heading(a); n = new Vector2(hh.y, -hh.x); }
                    n.Normalize();
                    Body ba = Get(a), bo = Get(o);
                    if (Vector2.Dot(bo.vel - ba.vel, n) > 0.05f) continue;            // already parting
                    float ma = Mass(a), mo = Mass(o);
                    bo.vel += n * 0.09f * ma / (ma + mo) * 2f;
                    ba.vel -= n * 0.09f * mo / (ma + mo) * 2f;
                    bumpHit[PairKey(a, o)] = now;
                }
        }

        enum Side { Head, Side, Back }

        static Side SideOf(Pawn ship, Vector2 towardContact)
        {
            float d = Vector2.Dot(Heading(ship), towardContact);
            return d > 0.55f ? Side.Head : d < -0.55f ? Side.Back : Side.Side;
        }

        // a drives into b at closing speed `impact` (about 1 = full speed).
        static void Collide(Pawn a, Pawn b, float impact, bool driven, int now)
        {
            impact = Mathf.Clamp(impact, 0f, 3f);
            if (a.Faction == Faction.OfPlayer || b.Faction == Faction.OfPlayer) Log.Message("[Open Seas] PROBE t" + now + " Collide " + a.LabelShort + " -> " + b.LabelShort + " impact " + F(impact) + " driven " + driven + " momentum " + F(Get(a).momentum) + (now < Get(a).immuneUntil || now < Get(b).immuneUntil ? " (immune: shove only)" : impact < Bump ? " (bump only)" : ""));
            if (impact < 0.1f) return;
            Body ba = Get(a), bb = Get(b);
            Vector2 n = Center(b) - Center(a);
            if (n.sqrMagnitude < 0.01f) n = Heading(a);
            n.Normalize();
            // the way the struck hull is sent: along the blow - the striker's heading when it drove in, else straight away
            Vector2 hitDir = driven ? Heading(a) * 0.55f + n * 0.45f : n;
            if (hitDir.sqrMagnitude < 0.01f) hitDir = n;
            hitDir.Normalize();
            // how far each is pushed goes by the masses: a hull ten times heavier barely moves (no floor - a raft can't fling a longship)
            float shoveB = Mathf.Clamp(2f * Mass(a) / (Mass(a) + Mass(b)), 0.04f, 1.8f);
            float shoveA = Mathf.Clamp(2f * Mass(b) / (Mass(a) + Mass(b)), 0.04f, 1.8f);
            long key = PairKey(a, b);
            // immunity frames: within a second of a real collision, either hull touching anything is simply shoved
            // off it - both two cells, opposite ways - with no damage. Rams can't chain.
            if (now < ba.immuneUntil || now < bb.immuneUntil)
            {
                int li;
                if (bumpHit.TryGetValue(key, out li) && now - li < 20) return;
                bumpHit[key] = now;
                if (!a.Destroyed) Impulse(a, -n * 2f * shoveA);
                if (!b.Destroyed) Impulse(b, n * 2f * shoveB);
                ba.momentum *= 0.5f;
                return;
            }
            if (impact < Bump)
            {
                // a nudge: no harm done, the other hull is pushed off and slides away
                int lb;
                if (bumpHit.TryGetValue(key, out lb) && now - lb < 30) return;
                bumpHit[key] = now;
                if (!b.Destroyed) Impulse(b, hitDir * (1f + impact * 4f) * shoveB);
                ba.momentum *= 0.7f;
                ba.lunge += n * 0.08f; bb.lunge += n * 0.15f;
                Vector2 cpb = Center(a) + n * (ShipSpawner.LengthOf(a) * 0.5f);
                try { FleckMaker.WaterSplash(new Vector3(cpb.x, 0f, cpb.y), a.Map, 1.8f, 4f); } catch { }
                return;
            }
            pairHit[key] = now;
            ba.immuneUntil = now + 60; bb.immuneUntil = now + 60;
            // both stop and are held off their paths while the blow carries them apart (see Step)
            ba.recoilUntil = now + RecoilTicks; bb.recoilUntil = now + RecoilTicks;
            StopSailing(a); StopSailing(b);
            Side sa = SideOf(a, n), sb = SideOf(b, -n);
            float ma = Mass(a), mb = Mass(b);
            float base_ = 20f * impact * Mathf.Sqrt(ma * mb / (ma + mb));
            float da, db, ka, kb;                   // damage factors, knock factors
            string what;
            if (sa == Side.Head && sb == Side.Head) { da = 1f; db = 1f; ka = 1f; kb = 1f; what = "head-on"; }
            else if (sa == Side.Head && sb == Side.Side) { da = 0.45f; db = 2.5f; ka = 0.35f; kb = 1.6f; what = "broadside"; }
            else if (sb == Side.Head && sa == Side.Side) { da = 2.5f; db = 0.45f; ka = 1.6f; kb = 0.35f; what = "broadside"; }
            else if (sa == Side.Head && sb == Side.Back || sb == Side.Head && sa == Side.Back) { da = 0.35f; db = 0.35f; ka = 1.9f; kb = 1.9f; what = "stern"; }
            else { da = 0.8f; db = 0.8f; ka = 1f; kb = 1f; what = "glancing"; }
            float dmgA = base_ * da * 2f * mb / (ma + mb), dmgB = base_ * db * 2f * ma / (ma + mb);

            // who meant it: a colony ship under way rams on purpose
            bool purposeA = a.Faction == Faction.OfPlayer && driven && ba.momentum > 0.45f;
            hurting = true;
            try
            {
                RamBy = purposeA ? a : null; RamAt = purposeA ? b : null;
                b.TakeDamage(new DamageInfo(DamageDefOf.Blunt, dmgB, 1.5f, new Vector3(n.x, 0f, n.y).AngleFlat(), a));
                RamBy = null; RamAt = null;
                if (!a.Destroyed) a.TakeDamage(new DamageInfo(DamageDefOf.Blunt, dmgA, 1.5f, new Vector3(-n.x, 0f, -n.y).AngleFlat(), b));
            }
            finally { hurting = false; RamBy = null; RamAt = null; }

            // knock apart: the lighter hull goes further
            // the struck hull is sent flying along the blow (a full-speed ram: seven cells and more); the striker recoils
            if (!b.Destroyed) Impulse(b, hitDir * impact * 7f * Mathf.Max(1f, kb) * shoveB * Mathf.Min(1f, shoveB * 2f));
            if (!a.Destroyed) Impulse(a, -n * impact * (sa == Side.Head && sb == Side.Head ? 5f : 2.5f) * ka * shoveA);
            ba.momentum *= 0.15f; bb.momentum *= 0.4f;
            Rock(ba, Mathf.Clamp(dmgA / 6f, 2f, 15f), Mathf.Clamp(0.12f * impact, 0f, 0.4f));
            Rock(bb, Mathf.Clamp(dmgB / 6f, 2f, 16f), Mathf.Clamp(0.15f * impact, 0f, 0.45f));
            ba.lunge += n * 0.35f * impact * Mathf.Min(1f, shoveA); bb.lunge += n * 0.25f * impact * Mathf.Min(1f, shoveB);
            ba.lastHit = now; bb.lastHit = now;

            // the decks: a broadside from a big enough hull throws everyone about; any hit staggers
            bool side = what == "broadside";
            Pawn struck = sb == Side.Side ? b : a, striker = struck == b ? a : b;
            Vector2 push = struck == b ? n : -n;
            float sideHeavy = Mass(striker) / Mass(struck);
            if (side && sideHeavy >= 0.5f && impact > 0.3f) Knock(struck, push, impact * Mathf.Sqrt(sideHeavy), true, striker);
            else Knock(struck, push, impact * 0.4f * Mathf.Min(1f, Mathf.Sqrt(sideHeavy)), false, striker);
            Knock(striker, push, impact * 0.3f * Mathf.Min(1f, Mathf.Sqrt(1f / sideHeavy)), false, struck);

            Vector2 cp = Center(a) + n * (ShipSpawner.LengthOf(a) * 0.5f);
            Effects(new IntVec3(Mathf.FloorToInt(cp.x), 0, Mathf.FloorToInt(cp.y)), a.Map, impact * 3f + base_ / 40f);
            if (a.Map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(Mathf.Clamp(impact * 1.4f + base_ / 60f, 0.5f, 4f));
            if (a.Faction == Faction.OfPlayer || b.Faction == Faction.OfPlayer)
                Messages.Message(a.LabelShortCap + " rams " + b.LabelShort + " (" + what + ").", new LookTargets(b), MessageTypeDefOf.NeutralEvent, false);
        }

        static void Effects(IntVec3 c, Map map, float size)
        {
            if (map == null || !c.InBounds(map)) return;
            Vector3 v = c.ToVector3Shifted();
            size = Mathf.Clamp(size, 1f, 6f);
            for (int i = 0; i < Mathf.CeilToInt(size); i++)
            {
                FleckMaker.WaterSplash(v + new Vector3(Rand.Range(-1f, 1f), 0f, Rand.Range(-1f, 1f)), map, Rand.Range(1.5f, 2.5f) * Mathf.Sqrt(size), Rand.Range(3f, 7f));
                FleckMaker.ThrowDustPuff(v + new Vector3(Rand.Range(-0.8f, 0.8f), 0f, Rand.Range(-0.8f, 0.8f)), map, Rand.Range(1f, 2f));
            }
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail("Pawn_Melee_Punch_HitBuilding_Wood") ?? DefDatabase<SoundDef>.GetNamedSilentFail("MeleeHit_Wood") ?? DefDatabase<SoundDef>.GetNamedSilentFail("Crunch");
            if (s != null) try { s.PlayOneShot(new TargetInfo(c, map)); } catch { }
            SoundDef boom = DefDatabase<SoundDef>.GetNamedSilentFail("Explosion_Stun") ?? DefDatabase<SoundDef>.GetNamedSilentFail("Building_Deconstructed");
            if (boom != null && size > 2.5f) try { boom.PlayOneShot(new TargetInfo(c, map)); } catch { }
        }

        // Everyone on a deck is thrown along `push` (sea frame). canThrow: those near the far rail go overboard.
        static void Knock(Pawn ship, Vector2 push, float strength, bool canThrow, Thing by)
        {
            Map deck = Decks.DeckOf(ship);
            if (deck == null || strength < 0.15f) return;
            Map root = ship.Map;
            push.Normalize();
            List<Pawn> onDeck = deck.mapPawns.AllPawnsSpawned.Where(p => !Mover.IsVehicle(p) && !p.Dead && p.RaceProps != null && !p.RaceProps.IsMechanoid || (p.RaceProps != null && p.RaceProps.IsMechanoid && p.BodySize < 2f)).ToList();
            int thrown = 0;
            Pawn firstThrown = null;
            foreach (Pawn p in onDeck)
            {
                if (!p.Spawned || p.Map != deck || Mover.IsVehicle(p)) continue;
                try
                {
                    int stun = Mathf.RoundToInt(Mathf.Clamp(strength * 90f, 20f, 240f) * Rand.Range(0.7f, 1.3f));
                    if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(stun, by, false, true);
                    if (strength < 0.35f) continue;
                    Vector3 sp = Decks.SeaPos(p);
                    Vector2 at = new Vector2(sp.x, sp.z);
                    int cells = Mathf.Clamp(Mathf.RoundToInt(strength * Rand.Range(1.2f, 3f)), 1, 4);
                    bool moved = false;
                    for (int k = cells; k >= 1 && !moved; k--)
                    {
                        Vector2 t = at + push * k;
                        Map d; IntVec3 dc;
                        if (Decks.DeckAt(root, new Vector3(t.x, 0f, t.y), out d, out dc))
                        {
                            if (d == deck && dc != p.Position && dc.InBounds(deck) && dc.Walkable(deck) && Mover.Teleport(p, dc)) moved = true;
                        }
                        else if (canThrow && k == cells && Rand.Chance(Mathf.Clamp01(0.35f + strength * 0.35f)))
                        {
                            if (Overboard(p, ship, t, push)) { moved = true; thrown++; if (firstThrown == null) firstThrown = p; }
                        }
                    }
                    if (strength > 0.6f) p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(2f, 6f) * strength, 0f, -1f, by));
                }
                catch { }
            }
            if (thrown > 0 && (ship.Faction == Faction.OfPlayer || firstThrown.Faction == Faction.OfPlayer))
                Messages.Message((thrown == 1 ? firstThrown.LabelShortCap + " was" : thrown + " people were") + " thrown overboard from " + ship.LabelShort + "!", firstThrown, MessageTypeDefOf.NegativeEvent, false);
        }

        static bool Overboard(Pawn p, Pawn ship, Vector2 from, Vector2 push)
        {
            Map root = ship.Map;
            CellRect hull = ship.OccupiedRect();
            for (int k = 0; k < 8; k++)
            {
                Vector2 t = from + push * k;
                IntVec3 c = new IntVec3(Mathf.FloorToInt(t.x), 0, Mathf.FloorToInt(t.y));
                if (!c.InBounds(root) || hull.Contains(c)) continue;
                Map d; IntVec3 dc;
                if (Decks.DeckAt(root, c, out d, out dc)) continue;                    // another deck: not overboard
                if (!c.Walkable(root)) continue;
                bool drafted = p.Drafted, selected = Find.Selector.IsSelected(p);
                p.DeSpawn(DestroyMode.Vanish);
                GenSpawn.Spawn(p, c, root);
                if (drafted && p.drafter != null) p.drafter.Drafted = true;
                if (selected) Find.Selector.Select(p, false, false);
                FleckMaker.WaterSplash(c.ToVector3Shifted(), root, 2f, 4f);
                return true;
            }
            return false;
        }

        // ------------------------------------------------------------------ ram orders (the colony's ships)
        // A ram order: sail for the target; once a charge would reach it, stop, turn the bow onto it and charge (no
        // relying on a path - Ocean Overhaul's and Vehicle Framework's paths steer round other hulls, so a ship sailing
        // "at" another only ever came alongside). `charge`: turn and charge from wherever it is (Force ram).
        class Ram { public Pawn target; public int until, nextSail; public bool charge, turned; }
        static readonly Dictionary<int, Ram> rams = new Dictionary<int, Ram>();

        public static Pawn RamTarget(Pawn ship)
        {
            Ram r;
            if (ship == null || !rams.TryGetValue(ship.thingIDNumber, out r)) return null;
            if (r.target == null || !r.target.Spawned || r.target.Dead || r.target.Map != ship.Map || Find.TickManager.TicksGame > r.until) { rams.Remove(ship.thingIDNumber); return null; }
            return r.target;
        }

        public static void OrderRam(Pawn ship, Pawn target)
        {
            if (ship == null || target == null || ship == target) return;
            rams[ship.thingIDNumber] = new Ram { target = target, until = Find.TickManager.TicksGame + 6000, nextSail = 0 };
            SailAt(ship, target);
            Messages.Message(ship.LabelShortCap + " is making to ram " + target.LabelShort + ".", new LookTargets(target), MessageTypeDefOf.NeutralEvent, false);
        }

        public static void CancelRam(Pawn ship) { if (ship != null) rams.Remove(ship.thingIDNumber); }

        // straight for it, a little ahead of where it is going
        static void SailAt(Pawn ship, Pawn target)
        {
            Vector2 tc = Center(target);
            if (Moving(target)) tc += Heading(target) * Mathf.Min(5f, ShipSpawner.LengthOf(target) * 0.5f);
            PirateShips.Sail(ship, new IntVec3(Mathf.FloorToInt(tc.x), 0, Mathf.FloorToInt(tc.y)));
        }

        static void RamTick(int now)
        {
            if (rams.Count == 0) return;
            foreach (int id in rams.Keys.ToList())
            {
                Ram r = rams[id];
                Pawn ship = null;
                foreach (Map m in Find.Maps) { foreach (Pawn p in m.mapPawns.AllPawnsSpawned) if (p.thingIDNumber == id) { ship = p; break; } if (ship != null) break; }
                if (ship == null || RamTarget(ship) == null) { rams.Remove(id); continue; }
                if (charges.ContainsKey(id)) continue;
                if (!IsShip(ship)) continue;
                // in reach of a charge (or told to charge from here): bow onto it, then charge
                Vector2 to = Center(r.target) - Center(ship);
                float reach = ShipSpawner.LengthOf(ship) * 0.5f + ShipSpawner.WidthOf(r.target) * 0.5f + ChargeLen * 0.9f;
                if (r.charge || to.magnitude <= reach)
                {
                    if (to.sqrMagnitude < 0.01f) continue;
                    float off = Vector2.Angle(Heading(ship), to);
                    if (off <= (TurnsDiagonal(ship) ? 30f : 50f))
                    {
                        rams.Remove(id);
                        StartCharge(ship, to.normalized);
                        continue;
                    }
                    if (!r.turned || now >= r.nextSail)
                    {
                        float bearing = Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg;
                        if (bearing < 0f) bearing += 360f;
                        PirateShips.Halt(ship);
                        FaceTo(ship, bearing);
                        r.turned = true;
                        r.nextSail = now + 120;
                    }
                    continue;
                }
                r.turned = false;
                if (now < r.nextSail) continue;
                r.nextSail = now + 90;
                SailAt(ship, r.target);
            }
        }

        // The ship under the cursor (on the sea under it), other than `self`.
        public static Pawn HullUnderMouse(Map sea, Pawn self)
        {
            if (sea == null) return null;
            Map root = Decks.Root(sea);
            IntVec3 c = UI.UIToMapPosition(UI.MousePositionOnUI).ToIntVec3();
            if (root == null || !c.InBounds(root)) return null;
            IReadOnlyList<Pawn> ps = root.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < ps.Count; i++)
            {
                Pawn p = ps[i];
                if (p == self || !Mover.IsVehicle(p) || !p.Spawned || p.Map != root) continue;
                if (p.OccupiedRect().Contains(c)) return p;
            }
            return null;
        }

        // ------------------------------------------------------------------ the ram button: a scripted charge
        // Straight ahead along the heading, no route: full acceleration for seven cells, then hard on the brakes and
        // stopped dead by ten - about a second in all. The first hull it touches on the way is rammed, harder the
        // faster it was going, and the charge ends there.
        class Charge { public Vector2 dir; public float done; public int started; public readonly HashSet<int> struck = new HashSet<int>(); }
        static readonly Dictionary<int, Charge> charges = new Dictionary<int, Charge>();
        const float ChargeLen = 10f, ChargeAccel = 7f, ChargeTop = 0.32f;   // cells; cells per tick at the top

        public static bool Charging(Pawn ship) { return ship != null && charges.ContainsKey(ship.thingIDNumber); }

        // Stops the ship's own sailing: its path, and the order behind it - a move order left running only paths again
        // next tick, and the ship then fought the charge cell by cell (it jerked about, lagging all over the place).
        static void StopSailing(Pawn ship)
        {
            try { if (ship.jobs != null && ship.jobs.curJob != null) ship.jobs.EndCurrentJob(Verse.AI.JobCondition.InterruptForced, false); } catch { }
            PirateShips.Halt(ship);
        }

        public static void StartCharge(Pawn ship) { if (ship != null) StartCharge(ship, Heading(ship)); }

        // `dir`: the way to charge (straight ahead, or onto a ram order's target)
        public static void StartCharge(Pawn ship, Vector2 dir)
        {
            if (!IsShip(ship) || !ship.Spawned) return;
            int now = Find.TickManager.TicksGame;
            CancelRam(ship);
            StopSailing(ship);
            Body b = Get(ship);
            b.vel = Vector2.zero;
            if (dir.sqrMagnitude < 0.0001f) dir = Heading(ship);
            dir.Normalize();
            charges[ship.thingIDNumber] = new Charge { dir = dir, started = now };
            Rock(b, 3f, 0.06f);
            Vector2 stern = Center(ship) - dir * (ShipSpawner.LengthOf(ship) * 0.45f);
            try { FleckMaker.WaterSplash(new Vector3(stern.x, 0f, stern.y), ship.Map, 3f, 6f); } catch { }
        }

        static void ChargeTick(Body b, int now)
        {
            Pawn ship = b.ship;
            Charge c;
            if (!charges.TryGetValue(ship.thingIDNumber, out c)) return;
            if (!IsShip(ship) || !ship.Spawned || ship.Dead || now - c.started > 600) { charges.Remove(ship.thingIDNumber); return; }
            float left = ChargeLen - c.done;
            float speed = c.done < ChargeAccel
                ? Mathf.Lerp(0.05f, ChargeTop, c.done / ChargeAccel)                     // flat out
                : ChargeTop * Mathf.Clamp01(left / (ChargeLen - ChargeAccel));            // cut to a halt
            if (left <= 0.05f || speed < 0.012f)
            {
                charges.Remove(ship.thingIDNumber);
                b.vel = Vector2.zero;
                b.momentum = 0f;
                Rock(b, 4f, 0.08f);                                                     // the lurch of stopping dead
                b.lunge += c.dir * 0.35f;
                return;
            }
            if (Moving(ship)) StopSailing(ship);                 // nothing sails it while it charges
            b.vel = c.dir * speed;
            c.done += speed;
            b.momentum = Mathf.Clamp01(c.done / ChargeAccel);
            b.lastMoveTick = now;
            RunDown(ship, c, speed);
            // anything its hull meets on the way is rammed
            List<Pawn> all = ship.Map.mapPawns.AllPawnsSpawned.Where(p => p != ship && Mover.IsVehicle(p) && IsShip(p) && !p.Dead).ToList();
            foreach (Pawn o in all)
            {
                if (Boarding.Locked(ship, o)) continue;
                if (!Touch(ship, o, 0.3f)) continue;
                Vector2 to = new Vector2(o.DrawPos.x - ship.DrawPos.x, o.DrawPos.z - ship.DrawPos.z);
                if (Vector2.Dot(to, c.dir) < 0f) continue;                             // behind it: not what it is driving into
                charges.Remove(ship.thingIDNumber);
                float impact = Mathf.Lerp(0.6f, 1.8f, speed / ChargeTop);
                Collide(ship, o, impact, true, now);
                return;
            }
        }

        // Anyone in the water in front of a charging hull (swimmers, sea creatures) is run down: struck once per charge,
        // harder the faster it is going, stunned, and thrown aside clear of the hull.
        static void RunDown(Pawn ship, Charge c, float speed)
        {
            Vector3 sp3 = ship.DrawPos;
            Vector2 at = new Vector2(sp3.x, sp3.z), side = new Vector2(c.dir.y, -c.dir.x);
            float halfLen = ship.def.size.z * 0.5f, halfWid = ship.def.size.x * 0.5f;
            float frac = Mathf.Clamp01(speed / ChargeTop);
            List<Pawn> hit = null;
            IReadOnlyList<Pawn> pawns = ship.Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                // only those in the water: the sea's list also holds everyone on the decks of the ships on it (Vehicle Map
                // Framework adds them), drawn where they stand over the sea - a charging ship ran down its own foredeck crew
                if (p == ship || p.Dead || p.Map != ship.Map || Mover.IsVehicle(p) || c.struck.Contains(p.thingIDNumber)) continue;
                Vector2 rel = new Vector2(p.DrawPos.x - at.x, p.DrawPos.z - at.y);
                float along = Vector2.Dot(rel, c.dir), across = Vector2.Dot(rel, side);
                if (along < 0f || along > halfLen + 0.7f || Mathf.Abs(across) > halfWid + 0.4f) continue;   // only the fore half: what the bow meets
                (hit ?? (hit = new List<Pawn>())).Add(p);
            }
            if (hit == null) return;
            foreach (Pawn p in hit)
            {
                c.struck.Add(p.thingIDNumber);
                Vector2 rel = new Vector2(p.DrawPos.x - at.x, p.DrawPos.z - at.y);
                float sign = Vector2.Dot(rel, side) >= 0f ? 1f : -1f;
                hurting = true;
                try { p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Lerp(8f, 32f, frac) * Rand.Range(0.8f, 1.2f), 0.5f, new Vector3(c.dir.x, 0f, c.dir.y).AngleFlat(), ship)); }
                catch (Exception e) { Log.Warning("[Open Seas] a charge running down " + p.LabelShort + ": " + e.Message); }
                finally { hurting = false; }
                if (p.Dead || !p.Spawned) continue;
                try { if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(Mathf.RoundToInt(Mathf.Lerp(60f, 180f, frac)), ship, false, true); } catch { }
                // thrown off to the side it was on, clear of the hull
                Vector2 to = at + c.dir * Vector2.Dot(rel, c.dir) + side * sign * (ship.def.size.x * 0.5f + 1.5f) + c.dir * 1.5f;
                IntVec3 cell = new IntVec3(Mathf.FloorToInt(to.x), 0, Mathf.FloorToInt(to.y));
                if (cell.InBounds(p.Map) && cell.Walkable(p.Map) && !ship.OccupiedRect().Contains(cell)) { try { Mover.Teleport(p, cell); } catch { } }
                try { FleckMaker.WaterSplash(p.DrawPos, p.Map, 2f, 5f); } catch { }
                if (p.Faction == Faction.OfPlayer || ship.Faction == Faction.OfPlayer)
                    Messages.Message(ship.LabelShortCap + " ran down " + p.LabelShort + ".", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // A pirate or hostile ship made to charge: it swings its bow onto the nearest of the colony's ships (or, with none
        // on the sea, the nearest other ship), then charges as the Ram button does.
        public static void ForceRam(Pawn ship)
        {
            if (!IsShip(ship) || Charging(ship)) return;
            Pawn target = null; float best = float.MaxValue;
            Vector2 me = Center(ship);
            foreach (Pawn o in ship.Map.mapPawns.AllPawnsSpawned)
            {
                if (o == ship || !Mover.IsVehicle(o) || !IsShip(o) || o.Faction == ship.Faction) continue;
                float d = (Center(o) - me).magnitude * (o.Faction == Faction.OfPlayer ? 0.5f : 1f);
                if (d < best) { best = d; target = o; }
            }
            PirateShips.Halt(ship);
            if (target != null && OceanOverhaulShips.SteersOwnHeading(ship))
            {
                // a smooth-turning hull comes about first (RamTick turns it bow-on, then charges)
                rams[ship.thingIDNumber] = new Ram { target = target, until = Find.TickManager.TicksGame + 900, charge = true };
                Messages.Message(ship.LabelShortCap + " comes about to charge " + target.LabelShort + "!", new LookTargets(ship), MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            Vector2 aim = Vector2.zero;
            if (target != null)
            {
                Vector2 d = Center(target) - me;
                float bearing = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
                if (bearing < 0f) bearing += 360f;
                FaceTo(ship, bearing);
                aim = d;
            }
            StartCharge(ship, aim);
            Messages.Message(ship.LabelShortCap + " charges" + (target != null ? " at " + target.LabelShort : "") + "!", new LookTargets(ship), MessageTypeDefOf.ThreatSmall, false);
        }

        // Sets the hull's 8-way facing to the one nearest `bearing` (degrees, 0 north, clockwise).
        internal static void FaceTo(Pawn ship, float bearing)
        {
            try
            {
                if (fullRotP == null || !fullRotP.CanWrite) return;
                Type rt = fullRotP.PropertyType;
                PropertyInfo ang = rt.GetProperty("AsAngle");
                bool cardinal = !TurnsDiagonal(ship);     // e.g. Age of Sail ships: north, east, south or west only
                object pick = null; float bestOff = float.MaxValue;
                foreach (MemberInfo m in rt.GetMembers(BindingFlags.Public | BindingFlags.Static))
                {
                    object v = null;
                    if (m is FieldInfo && ((FieldInfo)m).FieldType == rt) v = ((FieldInfo)m).GetValue(null);
                    else if (m is PropertyInfo && ((PropertyInfo)m).PropertyType == rt && ((PropertyInfo)m).GetIndexParameters().Length == 0) v = ((PropertyInfo)m).GetValue(null, null);
                    if (v == null) continue;
                    float a;
                    try { a = (float)ang.GetValue(v, null); } catch { continue; }
                    if (cardinal && Mathf.Abs(Mathf.DeltaAngle(a, Mathf.Round(a / 90f) * 90f)) > 1f) continue;
                    float off = Mathf.Abs(Mathf.DeltaAngle(a, bearing));
                    if (off < bestOff) { bestOff = off; pick = v; }
                }
                if (pick != null) fullRotP.SetValue(ship, pick, null);
            }
            catch (Exception e) { Log.Warning("[Open Seas] turning " + ship.LabelShort + " to charge: " + e.Message); }
        }

        // VehicleDef.properties.diagonalRotation (default true); false keeps the hull to the four cardinal facings
        static FieldInfo vPropsF, diagF;
        static bool TurnsDiagonal(Pawn ship)
        {
            try
            {
                if (vPropsF == null) vPropsF = AccessTools.Field(ship.def.GetType(), "properties");
                object props = vPropsF == null ? null : vPropsF.GetValue(ship.def);
                if (props == null) return true;
                if (diagF == null) diagF = AccessTools.Field(props.GetType(), "diagonalRotation");
                return diagF == null || (bool)diagF.GetValue(props);
            }
            catch { return true; }
        }

        public static IEnumerable<Gizmo> ForceRamGizmos(Pawn ship)
        {
            if (!IsShip(ship) || ship.Faction == Faction.OfPlayer) yield break;
            Command_Action ram = new Command_Action
            {
                defaultLabel = "Force ram",
                defaultDesc = "Make this ship charge: it turns its bow onto the nearest of your ships (or, with none on the sea, the nearest other ship) and rams it - flat out for seven cells, stopped dead by ten. A smooth-turning hull comes about first. Whatever it meets on the way is rammed, and anyone in the water is run down.",
                icon = TexCommand.Attack,
                action = delegate { ForceRam(ship); }
            };
            if (Charging(ship)) ram.Disable("Already charging.");
            yield return ram;
        }

        // Ram for the colony's ships, Force ram for pirates and hostiles (a deckless ship's whole set: ShipEmblems.cs)
        public static IEnumerable<Gizmo> RamGizmosFor(Pawn ship)
        {
            if (ship == null || !ship.Spawned) return Enumerable.Empty<Gizmo>();
            return ship.Faction == Faction.OfPlayer ? RamGizmos(ship) : ForceRamGizmos(ship);
        }

        public static IEnumerable<Gizmo> RamGizmos(Pawn ship)
        {
            if (!IsShip(ship)) yield break;
            Command_Action ram = new Command_Action
            {
                defaultLabel = "Ram",
                defaultDesc = "Charge straight ahead: flat out for seven cells, then stopped dead by ten. Whatever the bow meets on the way is rammed - head-on hurts both alike; into its side hurts it far more (and throws its crew about); into its stern hurts least but knocks you both apart. Point the ship first.",
                icon = TexCommand.Attack,
                action = delegate { StartCharge(ship); }
            };
            if (Charging(ship)) ram.Disable("Already charging.");
            yield return ram;
            // pick a ship to ram: it sails for it, comes about bow-on once a charge would reach, and charges
            Command_Action at = new Command_Action
            {
                defaultLabel = "Ram a ship...",
                defaultDesc = "Pick a ship to ram. Yours sails for it and, once a charge would reach, stops, turns its bow onto it and charges - no need to point it yourself. (Right-clicking a hull with your ship selected does the same.)",
                icon = TexCommand.Attack,
                action = delegate
                {
                    TargetingParameters tp = new TargetingParameters { canTargetLocations = true, canTargetPawns = true, canTargetBuildings = false, mapObjectTargetsMustBeAutoAttackable = false };
                    Find.Targeter.BeginTargeting(tp, delegate(LocalTargetInfo t)
                    {
                        Pawn hull = HullUnderMouse(ship.Map, ship);
                        if (hull == null) { Pawn tp2 = t.Thing as Pawn; if (tp2 != null && tp2 != ship && Mover.IsVehicle(tp2) && IsShip(tp2)) hull = tp2; }
                        if (hull == null) { Messages.Message("Pick another ship's hull to ram.", MessageTypeDefOf.RejectInput, false); return; }
                        OrderRam(ship, hull);
                    });
                }
            };
            if (Charging(ship)) at.Disable("Already charging.");
            yield return at;
        }

        // Right-click with a ship selected, on another ship's hull: "Ram" instead of "Go here" (which would stop beside it).
        static bool Order_Pre(FloatMenuContext context, ref FloatMenuOption __result)
        {
            try
            {
                if (context == null) return true;
                List<Pawn> mine = new List<Pawn>();
                foreach (Pawn p in context.ValidSelectedPawns) if (Mover.IsVehicle(p) && p.Faction == Faction.OfPlayer && IsShip(p)) mine.Add(p);
                if (mine.Count == 0) return true;
                Pawn hull = HullUnderMouse(mine[0].Map, mine[0]);
                if (hull == null || mine.Contains(hull))
                {
                    foreach (Pawn p in mine) CancelRam(p);          // an ordinary order replaces a ram
                    return true;
                }
                List<Pawn> who = mine;
                Pawn at = hull;
                __result = new FloatMenuOption("Ram " + at.LabelShort, delegate { foreach (Pawn p in who) OrderRam(p, at); }, MenuOptionPriority.AttackEnemy);
                return false;
            }
            catch { return true; }
        }

        // ------------------------------------------------------------------ kamikaze
        public static bool IsKamikaze(Pawn ship)
        {
            ShipsWorld w = ShipsWorld.Get;
            if (w == null) return false;
            ShipRecord r = w.RecordOf(ship);
            return r != null && r.role == ShipRole.Kamikaze;
        }

        // Every half second (ShipBrains): make for the nearest ship not its own, the colony's first.
        public static void Kamikaze(ShipRecord r, Map map, int now)
        {
            Pawn ship = r.ship;
            if (ship == null || !ship.Spawned) return;
            Pawn target = null; float best = float.MaxValue;
            Vector2 me = Center(ship);
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn o = pawns[i];
                if (o == ship || !Mover.IsVehicle(o) || !IsShip(o) || o.Faction == ship.Faction) continue;
                float d = (Center(o) - me).magnitude * (o.Faction == Faction.OfPlayer ? 0.6f : 1f);
                if (d < best) { best = d; target = o; }
            }
            if (target == null)
            {
                if (!PirateShips.IsMoving(ship) && now > r.timer) { IntVec3 c; if ((ShipBrains.CruiseSpot(map, ship, 80f, 200f, out c) || ShipBrains.CruiseSpot(map, ship, 25f, 60f, out c))) PirateShips.Sail(ship, c); r.timer = now + 600; }
                return;
            }
            if (r.leader != target || !PirateShips.IsMoving(ship) || now > r.timer)
            {
                r.leader = target;
                r.timer = now + 120;
                // aim a little ahead of a moving target
                Vector2 tc = Center(target);
                if (Moving(target)) tc += Heading(target) * Mathf.Min(6f, ShipSpawner.LengthOf(target));
                PirateShips.Sail(ship, new IntVec3(Mathf.FloorToInt(tc.x), 0, Mathf.FloorToInt(tc.y)));
            }
        }

        static void Detonate(Pawn ship, Pawn hit, int now)
        {
            Map map = ship.Map;
            ShipsWorld w = ShipsWorld.Get;
            ShipRecord r = w == null ? null : w.RecordOf(ship);
            if (r != null) r.role = ShipRole.Leaving;                                   // once only
            Collide(ship, hit, Mathf.Max(1.2f, Get(ship).momentum * 2f), true, now);
            // the blast at the struck hull's near side (it goes off on that deck), and in the fire ship's own hold
            CellRect hr = hit.OccupiedRect();
            Vector2 me = Center(ship);
            IntVec3 near = new IntVec3(Mathf.Clamp(Mathf.FloorToInt(me.x), hr.minX, hr.maxX), 0, Mathf.Clamp(Mathf.FloorToInt(me.y), hr.minZ, hr.maxZ));
            IntVec3 mine = ship.Position;
            try { GenExplosion.DoExplosion(near, map, 5.9f, DamageDefOf.Bomb, ship, 70, 1.2f); } catch (Exception e) { Log.Warning("[Open Seas] fire ship blast: " + e.Message); }
            try { if (ship.Spawned) GenExplosion.DoExplosion(mine, map, 4.9f, DamageDefOf.Bomb, ship, 90, 1.2f); } catch { }
            try { if (ship.Spawned && !ship.Dead) ship.Kill(new DamageInfo(DamageDefOf.Bomb, 9999f, 9f, -1f, ship)); } catch { try { if (!ship.Destroyed) ship.Destroy(); } catch { } }
            if (map == Find.CurrentMap) Find.CameraDriver.shaker.DoShake(5f);
            Messages.Message("The fire ship has rammed " + hit.LabelShort + " and gone up!", new LookTargets(new TargetInfo(near, map)), MessageTypeDefOf.NegativeEvent, false);
        }
    }
}
