// The storm gull you raised: a grown one is a mount, and this is how she flies.
//
// What she is to the game: a Vehicle Map Framework vehicle (def OS_StormGull, Ships\Defs\StormGull.xml) whose deck is
// two cells by four - the howdah on her back. Getting on and off, standing and building and shooting up there, and
// walking her about on the ground are all the frameworks' own. Everything above the ground is here.
//
// She is at one of three heights (Gull.level; Gull.alt is where she really is, easing between them):
//   0  on the ground, folded. Ridden, she walks where she is sent. Unridden, she is her own bird (RocPet.cs).
//   1  soaring: wings out, faster, and whoever is on her back is harder to hit. From here she can grab and drop.
//   2  high: her riders cannot be seen or shot at all. From here she can dive, drop, and leave the map.
// In the air she never stops. She circles a point (Gull.orbit) until she is sent to another, and the vehicle under her
// riders is carried along cell by cell (GullVeh.Carry) with the frameworks' own drawn offset and angle kept matched to
// where she really is, so the deck stays on her back.
//
// A few things take her out of the circle for a moment (Gull.mode): a swoop low over a point and up again (to grab, to
// drop, to strike, to set down), a landing, the dive and the moment after it, and the two bad ends a dive can have
// (RocStrike.cs): thrown by the crab, drowned by the Feeder. And a hover, when she is told to: she stops dead and hangs
// on hard downstrokes for up to twenty seconds, then is tired, circles again, and cannot hover again for twice as
// long as she hung (forty seconds after a full hover).
//
// C# 5; the frameworks are reached by reflection only, as everywhere in this mod.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    // ------------------------------------------------------------------ the vehicle under her
    public static class GullVeh
    {
        public const string DefName = "OS_StormGull";
        static bool resolved;
        static Type vehType, vdefType;
        static MethodInfo generateM, stopDeadM, startPathM, movingM, draftSetM;
        static FieldInfo patherF, transformF, posF, rotF, ignitionF, drawTrackerF, tweenerF;
        static MethodInfo rootM, settleM;
        static ThingDef def;

        static void Resolve()
        {
            if (resolved) return;
            resolved = true;
            vehType = AccessTools.TypeByName("Vehicles.VehiclePawn");
            vdefType = AccessTools.TypeByName("Vehicles.VehicleDef");
            Type spawner = AccessTools.TypeByName("Vehicles.VehicleSpawner");
            if (vehType == null || vdefType == null) return;
            if (spawner != null) generateM = AccessTools.Method(spawner, "GenerateVehicle", new[] { vdefType, typeof(Faction) });
            patherF = AccessTools.Field(vehType, "vehiclePather");
            transformF = AccessTools.Field(vehType, "transform");
            ignitionF = AccessTools.Field(vehType, "ignition");
            drawTrackerF = AccessTools.Field(vehType, "drawTracker");
            if (drawTrackerF != null) tweenerF = AccessTools.Field(drawTrackerF.FieldType, "tweener");
            if (tweenerF != null)
            {
                rootM = AccessTools.Method(tweenerF.FieldType, "TweenedPosRoot");
                settleM = AccessTools.Method(tweenerF.FieldType, "ResetTweenedPosToRoot");
            }
            if (transformF != null)
            {
                posF = AccessTools.Field(transformF.FieldType, "position");
                rotF = AccessTools.Field(transformF.FieldType, "rotation");
            }
            if (patherF != null)
            {
                Type pt = patherF.FieldType;
                stopDeadM = AccessTools.Method(pt, "StopDead");
                movingM = AccessTools.PropertyGetter(pt, "Moving");
                startPathM = AccessTools.Method(pt, "StartPath", new[] { typeof(LocalTargetInfo), typeof(PathEndMode), typeof(bool) });
            }
            if (ignitionF != null) draftSetM = AccessTools.PropertySetter(ignitionF.FieldType, "Drafted");
        }

        public static ThingDef Def
        {
            get
            {
                if (def == null) def = DefDatabase<ThingDef>.GetNamedSilentFail(DefName);
                return def;
            }
        }

        // The frameworks are loaded and her def with them: a grown gull can exist.
        public static bool Ready { get { Resolve(); return vehType != null && generateM != null && Def != null; } }

        public static bool IsGull(Thing t) { return t != null && t.def != null && t.def.defName == DefName; }

        public static Pawn Make(Faction f)
        {
            if (!Ready) return null;
            try { return generateM.Invoke(null, new object[] { Def, f }) as Pawn; }
            catch (Exception e) { Log.Error("[Open Seas] a storm gull could not be made: " + (e.InnerException ?? e)); return null; }
        }

        public static bool Moving(Pawn ship)
        {
            Resolve();
            try { object p = patherF == null ? null : patherF.GetValue(ship); return p != null && movingM != null && (bool)movingM.Invoke(p, null); } catch { return false; }
        }

        public static object Pather(Pawn ship)
        {
            Resolve();
            try { return patherF == null ? null : patherF.GetValue(ship); } catch { return null; }
        }

        public static void Halt(Pawn ship)
        {
            Resolve();
            try { object p = patherF == null ? null : patherF.GetValue(ship); if (p != null && stopDeadM != null) stopDeadM.Invoke(p, null); } catch { }
        }

        // Walk there (on the ground), by the framework's own paths.
        public static void Walk(Pawn ship, IntVec3 to)
        {
            Resolve();
            try
            {
                object p = patherF == null ? null : patherF.GetValue(ship);
                if (p == null || startPathM == null) return;
                object ign = ignitionF == null ? null : ignitionF.GetValue(ship);
                if (ign != null && draftSetM != null) draftSetM.Invoke(ign, new object[] { true });
                startPathM.Invoke(p, new object[] { new LocalTargetInfo(to), PathEndMode.OnCell, false });
            }
            catch { }
        }

        // Carried through the air to a cell: no path, no question of what is under her.
        public static void Carry(Pawn ship, IntVec3 cell)
        {
            if (ship.Position == cell) return;
            Halt(ship);
            ship.Position = cell;
            ship.Notify_Teleported(false, true);
            Settle(ship);
        }

        // The frameworks ease a vehicle's drawn place toward its cell over several frames (their own tweener; the
        // game's Notify_Teleported does not reach it). These read where it would stand with no easing, and end the easing.
        public static bool drawHooked;                    // RocRiders has the drawn place of a flying gull in hand
        public static Type TrackerType { get { Resolve(); return drawTrackerF == null ? null : drawTrackerF.FieldType; } }

        static object Tweener(Pawn ship)
        {
            object tr = drawTrackerF == null ? null : drawTrackerF.GetValue(ship);
            return tr == null || tweenerF == null ? null : tweenerF.GetValue(tr);
        }

        public static bool Root(Pawn ship, out Vector3 root)
        {
            root = Vector3.zero;
            Resolve();
            try
            {
                object tw = rootM == null ? null : Tweener(ship);
                if (tw == null) return false;
                root = (Vector3)rootM.Invoke(tw, null);
                return true;
            }
            catch { return false; }
        }

        public static void Settle(Pawn ship)
        {
            Resolve();
            try { object tw = settleM == null ? null : Tweener(ship); if (tw != null) settleM.Invoke(tw, null); } catch { }
        }

        // How far from the middle of her cell she is drawn, and how far round from her eight-way facing.
        public static void Offset(Pawn ship, Vector3 off, float turn)
        {
            Resolve();
            try
            {
                object tr = transformF == null ? null : transformF.GetValue(ship);
                if (tr == null) return;
                if (posF != null) posF.SetValue(tr, off);
                if (rotF != null) rotF.SetValue(tr, turn);
            }
            catch { }
        }

        public static Vector3 OffsetNow(Pawn ship)
        {
            Resolve();
            try { object tr = transformF == null ? null : transformF.GetValue(ship); if (tr != null && posF != null) return (Vector3)posF.GetValue(tr); } catch { }
            return Vector3.zero;
        }

        // Whether she can come down with her middle on this cell: open, unroofed ground under all of her howdah whichever
        // way she faces. Her middle must be dry; her edges may stand in the shallows. Loose things (rock chunks, items,
        // plants) do not stop her; she settles on top of them.
        public static bool CanLand(Pawn ship, IntVec3 c)
        {
            Map map = ship.Map;
            if (map == null || !c.InBounds(map)) return false;
            int n = GenRadial.NumCellsInRadius(2.6f), dry = GenRadial.NumCellsInRadius(1.5f);
            for (int i = 0; i < n; i++)
            {
                IntVec3 x = c + GenRadial.RadialPattern[i];
                if (!RocFlight.InSky(map, x) || x.Roofed(map) || x.GetEdifice(map) != null) return false;
                TerrainDef td = map.terrainGrid.TerrainAt(x);
                if (td == null || td.passability == Traversability.Impassable) return false;
                if (!Powers.IsWater(x, map)) continue;
                if (i < dry || Sea.IsSeaWater(x, map) || td.defName.IndexOf("Deep", StringComparison.OrdinalIgnoreCase) >= 0) return false;
            }
            return true;
        }

        // Whether she can walk to this cell: the same ground, and the vehicle framework's own word on it.
        public static bool CanStand(Pawn ship, IntVec3 c)
        {
            if (!CanLand(ship, c)) return false;
            try { return PirateShips.CanStand(ship, c); } catch { return true; }
        }

        public static List<Pawn> Riders(Pawn ship)
        {
            try { return ShipSpawner.CrewOf(ship); } catch { return new List<Pawn>(); }
        }

        // The world position of the middle of her deck, as the frameworks draw it (falls back to her own).
        public static bool DeckMiddle(Pawn ship, out Vector3 at)
        {
            at = Vector3.zero;
            try
            {
                Map deck = Decks.DeckOf(ship);
                if (deck == null) return false;
                CellRect r = Decks.Area(deck);
                at = Decks.ToSea(deck, new Vector3(r.minX + r.Width * 0.5f, 0f, r.minZ + r.Height * 0.5f));
                at.y = 0f;
                return true;
            }
            catch { return false; }
        }
    }

    // ------------------------------------------------------------------ one grown gull
    public class Gull : IExposable
    {
        public const int Ground = 0, Air = 1, Swoop = 2, Landing = 3, Dive = 4, Recover = 5, Drown = 6, Thrown = 7, Leave = 8, Hover = 9;
        public const int ForGrab = 0, ForDrop = 1, ForStrike = 2, ForPick = 3, ForPlace = 4, ForDive = 5;

        public Pawn ship;
        public int level, mode, modeTick, purpose;
        public float alt, heading, speed;
        public Vector2 pos, orbit, from, to, parity;      // parity: from the middle of her cell to the middle of her deck
        public List<Thing> held = new List<Thing>();
        public IntVec3 home = IntVec3.Invalid, petCell = IntVec3.Invalid;
        public Thing petThing;
        public int petTask, petNext, strikeReady, quietSince, bornTick, awayReason;
        public bool ordered;                                        // up because she was told to: she stays up until told to land
        public int hoverReady;                                      // the tick she has her breath back for another hover
        public PlanetTile destTile = PlanetTile.Invalid;
        // not saved
        public int riders, ridersAt = -999;
        public List<Pawn> aboard;                                   // who was on her back when she left the ground
        public float turning, drawScale = 1f;
        public Vector3 groundAt;
        public Vector3 lastAnchor;
        public Vector2 deckAt;                                      // in the air: where the frameworks are to draw the vehicle under her riders
        public bool deckSet;

        public bool Airborne { get { return mode != Ground; } }
        public bool Ridden { get { return riders > 0; } }
        // Off the ground but not yet high: what is on her back is drawn over her (the vehicle is lifted above her).
        public bool DeckLifted { get { return (mode != Ground || alt >= 0.05f) && alt <= 1.5f; } }

        public void ExposeData()
        {
            Scribe_References.Look(ref ship, "ship");
            Scribe_Values.Look(ref level, "level");
            Scribe_Values.Look(ref mode, "mode");
            Scribe_Values.Look(ref modeTick, "modeTick");
            Scribe_Values.Look(ref purpose, "purpose");
            Scribe_Values.Look(ref alt, "alt");
            Scribe_Values.Look(ref heading, "heading");
            Scribe_Values.Look(ref speed, "speed");
            Scribe_Values.Look(ref pos, "pos");
            Scribe_Values.Look(ref orbit, "orbit");
            Scribe_Values.Look(ref from, "from");
            Scribe_Values.Look(ref to, "to");
            Scribe_Values.Look(ref parity, "parity");
            Scribe_Collections.Look(ref held, "held", LookMode.Deep);
            Scribe_Values.Look(ref home, "home", IntVec3.Invalid);
            Scribe_Values.Look(ref petCell, "petCell", IntVec3.Invalid);
            Scribe_References.Look(ref petThing, "petThing");
            Scribe_Values.Look(ref petTask, "petTask");
            Scribe_Values.Look(ref petNext, "petNext");
            Scribe_Values.Look(ref strikeReady, "strikeReady");
            Scribe_Values.Look(ref quietSince, "quietSince");
            Scribe_Values.Look(ref bornTick, "bornTick");
            Scribe_Values.Look(ref awayReason, "awayReason");
            Scribe_Values.Look(ref ordered, "ordered");
            Scribe_Values.Look(ref hoverReady, "hoverReady");
            Scribe_Values.Look(ref destTile, "destTile", PlanetTile.Invalid);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && held == null) held = new List<Thing>();
        }
    }

    // ------------------------------------------------------------------ all of them, and what the world remembers
    public class RocWorld : GameComponent
    {
        public List<Gull> gulls = new List<Gull>();
        public List<RocFall> falls = new List<RocFall>();
        public static int airborne;                                  // how many are in the air: the patches' quick way out
        public bool whaleWarned, careyRobbed, careyFriend, toldRide, careyVendetta, careySlain;
        public int careyAwayUntil;

        static readonly Dictionary<int, Gull> byShip = new Dictionary<int, Gull>();
        static readonly Dictionary<int, Gull> byDeck = new Dictionary<int, Gull>();
        public static readonly List<Pawn> young = new List<Pawn>();

        public RocWorld(Game game) { byShip.Clear(); byDeck.Clear(); young.Clear(); airborne = 0; RocFx.Clear(); }

        public static RocWorld Get { get { return Current.Game == null ? null : Current.Game.GetComponent<RocWorld>(); } }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref gulls, "gulls", LookMode.Deep);
            Scribe_Collections.Look(ref falls, "falls", LookMode.Deep);
            Scribe_Values.Look(ref whaleWarned, "whaleWarned");
            Scribe_Values.Look(ref careyRobbed, "careyRobbed");
            Scribe_Values.Look(ref careyFriend, "careyFriend");
            Scribe_Values.Look(ref careyVendetta, "careyVendetta");
            Scribe_Values.Look(ref careySlain, "careySlain");
            Scribe_Values.Look(ref careyAwayUntil, "careyAwayUntil");
            Scribe_Values.Look(ref toldRide, "toldRide");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (gulls == null) gulls = new List<Gull>();
                if (falls == null) falls = new List<RocFall>();
                falls.RemoveAll(f => f == null || f.thing == null);
                gulls.RemoveAll(g => g == null || g.ship == null);
                Index();
            }
        }

        public void Reindex() { Index(); }

        void Index()
        {
            byShip.Clear(); byDeck.Clear();
            for (int i = 0; i < gulls.Count; i++)
            {
                Gull g = gulls[i];
                if (g.ship == null) continue;
                byShip[g.ship.thingIDNumber] = g;
                try
                {
                    Map deck = Decks.DeckOf(g.ship);
                    if (deck != null) byDeck[deck.uniqueID] = g;
                }
                catch { }
            }
        }

        public static Gull Of(Thing ship)
        {
            Gull g;
            return ship != null && byShip.TryGetValue(ship.thingIDNumber, out g) && g.ship == ship ? g : null;
        }

        // The gull whose back this map is, if it is one.
        public static Gull OfDeck(Map m)
        {
            Gull g;
            return m != null && byDeck.Count > 0 && byDeck.TryGetValue(m.uniqueID, out g) ? g : null;
        }

        // How high the gull this pawn stands on is flying: 0 when it stands on none, or she is on the ground.
        public static float HeightOf(Thing t)
        {
            if (byDeck.Count == 0 || t == null) return 0f;
            Gull g = OfDeck(t.MapHeld);
            return g == null || !g.Airborne ? 0f : g.alt;
        }

        public static bool Flying(Thing ship)
        {
            Gull g = Of(ship);
            return g != null && g.Airborne;
        }

        // For the ships' heading code: the angle her deck is to be drawn at, while she is in the air.
        public static bool FlyingHeading(Pawn ship, out float heading)
        {
            heading = 0f;
            if (byShip.Count == 0) return false;
            Gull g = Of(ship);
            if (g == null || !g.Airborne) return false;
            heading = g.heading;
            return true;
        }

        public Gull Register(Pawn ship)
        {
            Gull g = Of(ship);
            if (g != null) return g;
            g = new Gull { ship = ship, bornTick = Find.TickManager.TicksGame };
            if (ship.Spawned) { g.pos = RocFlight.Mid(ship.Position); g.orbit = g.pos; g.home = ship.Position; g.heading = ship.Rotation.AsAngle; g.groundAt = new Vector3(ship.DrawPos.x, 0f, ship.DrawPos.z); }
            gulls.Add(g);
            Index();
            return g;
        }

        // ------------------------------------------------------------------ the tick
        public override void GameComponentTick()
        {
            int now = Find.TickManager.TicksGame;
            try
            {
                if (now % 250 == 3 && GullVeh.Ready) Sweep();
                if (now % 30 == 11 && byDeck.Count < gulls.Count) Index();          // a deck that was not there yet when the save was read
                int up = 0;
                for (int i = 0; i < gulls.Count; i++) if (gulls[i].ship != null && gulls[i].ship.Spawned && (gulls[i].Airborne || gulls[i].alt >= 0.05f)) up++;      // (still settling counts: her deck is drawn over her until she is down)
                airborne = up;
                for (int i = gulls.Count - 1; i >= 0; i--)
                {
                    Gull g = gulls[i];
                    if (g.ship == null || g.ship.Destroyed)
                    {
                        if (g.ship != null) RocStrike.Spill(g, g.ship.MapHeld, g.ship.PositionHeld);
                        gulls.RemoveAt(i); Index();
                        continue;
                    }
                    if (!g.ship.Spawned) continue;                       // away (RocTravel.cs)
                    try { RocFlight.Step(this, g, now); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the storm gull: " + e, 81223301 ^ g.ship.thingIDNumber); }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] storm gulls: " + e, 81223300); }
            try { RocFx.Tick(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] storm gull effects: " + e, 81223302); }
            try { RocYoung.Tick(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] young storm gulls: " + e, 81223303); }
            try { RocTravel.Tick(this, now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] storm gulls away from the map: " + e, 81223307); }
        }

        // Any grown gull that is on a map and not yet known (bought, spawned by hand, back from a journey).
        void Sweep()
        {
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                if (Decks.IsDeck(maps[m])) continue;
                IReadOnlyList<Pawn> pawns = maps[m].mapPawns.AllPawnsSpawned;
                for (int i = 0; i < pawns.Count; i++)
                    if (GullVeh.IsGull(pawns[i]) && Of(pawns[i]) == null) Register(pawns[i]);
            }
            if (byDeck.Count < gulls.Count) Index();
        }

        // ------------------------------------------------------------------ the frame
        public override void GameComponentUpdate()
        {
            Map map = Find.CurrentMap;
            if (map == null || WorldRendererUtility.WorldRendered) return;
            try
            {
                Map root = Decks.Root(map);
                for (int i = 0; i < gulls.Count; i++)
                {
                    Gull g = gulls[i];
                    if (g.ship == null || !g.ship.Spawned || g.ship.Map != root) continue;
                    RocFlight.Draw(g);
                }
                RocYoung.Draw(root);
                RocFx.Draw(root);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the storm gull: " + e, 81223304); }
        }
    }

    // ------------------------------------------------------------------ flying
    public static class RocFlight
    {
        public const float SoarSpeed = 0.15f, HighSpeed = 0.2f;
        public const float SoarRadius = 7f, HighRadius = 10f;
        const float Climb = 0.012f;                              // of a level, each tick
        public const int HoverTicks = 1200, HoverRestPerTick = 2;  // twenty seconds at most; then twice as long to rest

        public static Vector2 Dir(float heading)
        {
            float h = heading * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(h), Mathf.Cos(h));
        }

        public static float Bearing(Vector2 d) { return Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; }

        // Her sky: the whole map, or with As Above, So Below only the surface band. The other bands of a stacked map are
        // other levels (below ground, or upper floors); flying into one looks like flying off the map.
        public static Vector2 Clamp(Map map, Vector2 p, float margin)
        {
            CellRect r = Bands.SeaRect(map);
            return new Vector2(Mathf.Clamp(p.x, r.minX + margin, r.maxX + 1 - margin), Mathf.Clamp(p.y, r.minZ + margin, r.maxZ + 1 - margin));
        }

        public static bool InSky(Map map, IntVec3 c) { return c.InBounds(map) && Bands.InSea(map, c); }

        public static IntVec3 Cell(Vector2 p) { return new IntVec3(Mathf.FloorToInt(p.x), 0, Mathf.FloorToInt(p.y)); }
        public static Vector2 Mid(IntVec3 c) { return new Vector2(c.x + 0.5f, c.z + 0.5f); }

        public static void Step(RocWorld w, Gull g, int now)
        {
            Pawn ship = g.ship;
            Map map = ship.Map;
            if (now - g.ridersAt >= 15)
            {
                g.ridersAt = now;
                int n = 0;
                List<Pawn> crew = GullVeh.Riders(ship);
                for (int i = 0; i < crew.Count; i++) if (crew[i].Faction == Faction.OfPlayer && crew[i].RaceProps.Humanlike && !crew[i].Downed) n++;
                g.riders = n;
                if (g.Airborne && g.mode != Gull.Leave) RocRiders.KeepAboard(g, crew); else if (!g.Airborne) g.aboard = null;
                if (g.mode != Gull.Leave && g.mode != Gull.Drown && RocStrike.GodIsHere(map)) RocTravel.FlyAway(w, g, RocTravel.UntilGod);
            }
            g.modeTick++;

            if (g.mode == Gull.Ground)
            {
                // where the frameworks have her
                g.deckSet = false;
                Vector3 a;
                g.groundAt = GullVeh.DeckMiddle(ship, out a) ? a : new Vector3(ship.DrawPos.x, 0f, ship.DrawPos.z);
                g.pos = Mid(ship.Position);
                float drawn = ShipHeading.DrawnAngle(ship);
                g.heading = float.IsNaN(drawn) ? ship.Rotation.AsAngle : drawn;
                g.alt = Mathf.Max(0f, g.alt - Climb * 1.5f);
                g.speed = 0f;
                if (!g.Ridden) RocPet.Step(w, g, now);
                return;
            }

            float wantAlt = g.level, turn = 0f;
            switch (g.mode)
            {
                case Gull.Air:
                    {
                        float R = g.level >= 2 ? HighRadius : SoarRadius;
                        g.orbit = Clamp(map, g.orbit, R + 2.5f);
                        Vector2 r = g.pos - g.orbit;
                        float d = r.magnitude;
                        Vector2 rn = d > 0.01f ? r / d : Dir(g.heading);
                        Vector2 tan = new Vector2(rn.y, -rn.x);                                          // clockwise
                        Vector2 want = tan + rn * Mathf.Clamp((R - d) / R, -1f, 1f) * 1.3f;
                        turn = Turn(g, Bearing(want), g.level >= 2 ? 2.2f : 2.8f);
                        g.speed = Mathf.MoveTowards(g.speed, g.level >= 2 ? HighSpeed : SoarSpeed, 0.004f);
                        if (!g.Ridden) RocPet.Step(w, g, now);
                        break;
                    }
                case Gull.Swoop:
                    {
                        Vector2 r = g.to - g.pos;
                        float d = r.magnitude;
                        turn = Turn(g, Bearing(r), 4.5f);
                        g.speed = Mathf.MoveTowards(g.speed, SoarSpeed * 1.15f, 0.005f);
                        bool low = g.purpose != Gull.ForDrop && g.purpose != Gull.ForDive;
                        if (low && d < 9f) wantAlt = 0.3f;
                        if (d < 1.1f || (d < 3.5f && Vector2.Dot(r, Dir(g.heading)) < 0f) || g.modeTick > 900)
                        {
                            RocStrike.Arrive(w, g, now);
                            if (g.mode == Gull.Swoop) { g.mode = Gull.Air; g.modeTick = 0; if (g.level < 1) g.level = 1; }
                        }
                        break;
                    }
                case Gull.Landing:
                    {
                        Vector2 r = g.to - g.pos;
                        float d = r.magnitude;
                        turn = Turn(g, Bearing(r), 5f);
                        g.speed = Mathf.MoveTowards(g.speed, d < 7f ? 0.07f : SoarSpeed, 0.005f);
                        wantAlt = d < 7f ? 0.2f : 1f;
                        if (d < 0.6f || g.modeTick > 1200) { SetDown(g, Cell(g.to)); return; }
                        break;
                    }
                case Gull.Dive:
                    {
                        // a moment hanging there, turning onto it; then down
                        const int Hang = 34, Fall = 46;
                        if (g.modeTick <= Hang)
                        {
                            turn = Turn(g, Bearing(g.to - g.pos), 7f);
                            g.speed = Mathf.MoveTowards(g.speed, 0.04f, 0.012f);
                            g.from = g.pos;
                        }
                        else
                        {
                            float t = Mathf.Clamp01((g.modeTick - Hang) / (float)Fall);
                            g.heading = Mathf.MoveTowardsAngle(g.heading, Bearing(g.to - g.from), 9f);
                            g.speed = 0f;
                            g.pos = Vector2.Lerp(g.from, g.to, t * t);
                            g.alt = 2f * (1f - t * t * t);
                            wantAlt = g.alt;
                            if (t >= 1f)
                            {
                                g.alt = 0f; g.mode = Gull.Recover; g.modeTick = 0; g.level = 1;
                                Sync(g);
                                RocStrike.Impact(w, g, now);
                                return;
                            }
                        }
                        if (g.modeTick <= Hang) wantAlt = 2f;
                        break;
                    }
                case Gull.Recover:
                    g.speed = 0f; wantAlt = 0.04f;
                    if (g.modeTick > 95) { g.mode = Gull.Air; g.modeTick = 0; g.level = Mathf.Max(1, g.level); g.orbit = g.pos; }
                    break;
                case Gull.Thrown:
                    {
                        const int Flight = 48;
                        float t = Mathf.Clamp01(g.modeTick / (float)Flight);
                        g.pos = Vector2.Lerp(g.from, g.to, t);
                        g.heading += 23f;
                        g.alt = 0.25f + 1.3f * Mathf.Sin(t * Mathf.PI);
                        wantAlt = g.alt; g.speed = 0f;
                        if (t >= 1f) { g.alt = 0.05f; g.mode = Gull.Recover; g.modeTick = 0; RocStrike.ThrownDown(g); }
                        break;
                    }
                case Gull.Hover:
                    {
                        // brakes to a stop and hangs where she is, at her height, beating down hard; the downdraft
                        // throws up dust or spray under her
                        g.speed = Mathf.MoveTowards(g.speed, 0f, 0.006f);
                        if (g.speed < 0.02f && g.modeTick % 45 == 0) RocFx.Dust(map, g.pos, 3f);
                        if (g.modeTick >= HoverTicks)
                        {
                            EndHover(g, now);
                            try { MoteMaker.ThrowText(new Vector3(g.pos.x, 0f, g.pos.y), map, "Tired", 3f); } catch { }
                        }
                        break;
                    }
                case Gull.Drown:
                    if (RocStrike.DrownStep(w, g, now)) return;              // she is gone
                    wantAlt = 0f;
                    break;
                case Gull.Leave:
                    {
                        // up and out over the edge of the map (RocTravel.cs takes her from there)
                        g.level = 2; wantAlt = 2f;
                        turn = Turn(g, Bearing(g.to - g.pos), 3.5f);
                        g.speed = Mathf.MoveTowards(g.speed, 0.3f, 0.006f);
                        CellRect sky = Bands.SeaRect(map);
                        float edge = Mathf.Min(Mathf.Min(g.pos.x - sky.minX, sky.maxX + 1 - g.pos.x), Mathf.Min(g.pos.y - sky.minZ, sky.maxZ + 1 - g.pos.y));
                        if (edge < 4.2f || g.modeTick > 600) { RocTravel.Depart(w, g); return; }
                        break;
                    }
            }

            g.turning = Mathf.Lerp(g.turning, turn, 0.08f);
            if (g.mode != Gull.Dive && g.mode != Gull.Thrown) g.alt = Mathf.MoveTowards(g.alt, wantAlt, Climb);
            g.pos += Dir(g.heading) * g.speed;
            g.pos = Clamp(map, g.pos, 2.5f);
            Sync(g);
        }

        // Turns her toward a bearing, no faster than rate; returns how hard she is turning (-1..1).
        static float Turn(Gull g, float want, float rate)
        {
            float d = Mathf.DeltaAngle(g.heading, want);
            float step = Mathf.Clamp(d, -rate, rate);
            g.heading = Mathf.Repeat(g.heading + step, 360f);
            return step / rate;
        }

        // The vehicle under her riders, kept where she is.
        static void Sync(Gull g)
        {
            Pawn ship = g.ship;
            IntVec3 cell = Cell(g.pos);
            if (!cell.InBounds(ship.Map)) return;
            GullVeh.Carry(ship, cell);
            float facing = ShipHeading.Facing(ship);
            if (float.IsNaN(facing)) facing = ship.Rotation.AsAngle;
            // drawn off the middle of her cell by what is left over, and round from her eight-way facing to her heading
            Vector2 sub = new Vector2(g.pos.x - (cell.x + 0.5f), g.pos.y - (cell.z + 0.5f));
            float turn = Mathf.DeltaAngle(facing, g.heading);
            Vector3 root;
            if (GullVeh.drawHooked && GullVeh.Root(ship, out root))
            {
                // The drawn place is handed to the frameworks whole (RocRiders.DrawPos_Post): their own offset is counted
                // twice when they draw, and their easing toward each new cell is not wanted.
                g.deckAt = new Vector2(root.x + sub.x, root.z + sub.y);
                g.deckSet = true;
                GullVeh.Offset(ship, Vector3.zero, turn);
            }
            else
            {
                g.deckSet = false;
                GullVeh.Offset(ship, new Vector3(sub.x, 0f, sub.y), turn);
            }
        }

        // Stop circling and hang where she is (only from circling, and only once she has her breath back).
        public static bool StartHover(Gull g, int now)
        {
            if (g.mode != Gull.Air || now < g.hoverReady) return false;
            g.mode = Gull.Hover; g.modeTick = 0;
            RocFx.Sound("OS_Gull_Wings", g.ship.Map, g.ship.Position);
            return true;
        }

        // Back to circling, round where she hung; resting twice as long as she hovered.
        public static void EndHover(Gull g, int now)
        {
            if (g.mode != Gull.Hover) return;
            g.hoverReady = now + Mathf.Min(g.modeTick, HoverTicks) * HoverRestPerTick;
            g.mode = Gull.Air; g.modeTick = 0;
            g.orbit = g.pos;
        }

        public static void TakeOff(Gull g)
        {
            Pawn ship = g.ship;
            GullVeh.Halt(ship);
            g.home = ship.Position;
            Vector3 dm;
            g.pos = Mid(ship.Position);
            g.parity = Vector2.zero;
            if (GullVeh.DeckMiddle(ship, out dm))
            {
                // the deck of an even-sided hull does not sit on the middle of her cell: by a half cell or none, each way
                g.parity = new Vector2(Mathf.Clamp(Mathf.Round((dm.x - g.pos.x) * 2f) * 0.5f, -1f, 1f), Mathf.Clamp(Mathf.Round((dm.z - g.pos.y) * 2f) * 0.5f, -1f, 1f));
            }
            g.mode = Gull.Air; g.modeTick = 0; g.level = 1;
            g.quietSince = Find.TickManager.TicksGame;           // a fresh start for her idle count: not "idle since before she went up"
            g.orbit = Clamp(ship.Map, g.pos + Dir(g.heading) * SoarRadius, SoarRadius + 2.5f);
            g.speed = 0.03f;
            RocFx.Dust(ship.Map, g.pos, 5f);
            RocFx.Sound("OS_Gull_Wings", ship.Map, ship.Position);
        }

        // Finds somewhere near to stand, and goes down to it. False if there is nowhere. A spot the vehicle framework
        // also calls walkable is preferred, but only if it is not much farther off than the nearest ground she fits on.
        public static bool Land(Gull g, IntVec3 near)
        {
            Pawn ship = g.ship;
            IntVec3 best = IntVec3.Invalid, loose = IntVec3.Invalid;
            float looseAt = 0f;
            int n = GenRadial.NumCellsInRadius(18f);
            for (int i = 0; i < n; i++)
            {
                IntVec3 c = near + GenRadial.RadialPattern[i];
                IntVec3 off = GenRadial.RadialPattern[i];
                float d = Mathf.Sqrt(off.x * off.x + off.z * off.z);
                if (loose.IsValid && d > looseAt + 5f) break;
                if (!GullVeh.CanLand(ship, c)) continue;
                if (!loose.IsValid) { loose = c; looseAt = d; }
                bool walk = true;
                try { walk = PirateShips.CanStand(ship, c); } catch { }
                if (walk) { best = c; break; }
            }
            if (!best.IsValid) best = loose;
            if (!best.IsValid) return false;
            g.mode = Gull.Landing; g.modeTick = 0; g.to = Mid(best);
            return true;
        }

        static void SetDown(Gull g, IntVec3 cell)
        {
            Pawn ship = g.ship;
            GullVeh.Carry(ship, cell);
            GullVeh.Offset(ship, Vector3.zero, 0f);
            g.deckSet = false;
            GullVeh.Settle(ship);
            try { ShipPhysics.FaceTo(ship, g.heading); } catch { }
            g.mode = Gull.Ground; g.modeTick = 0; g.level = 0; g.speed = 0f; g.ordered = false;
            RocFx.Dust(ship.Map, Mid(cell), 4f);
            RocFx.Sound("OS_Gull_Wings", ship.Map, cell);
        }

        // ------------------------------------------------------------------ drawing her
        public static void Draw(Gull g)
        {
            if (!RocDrawer.Ensure()) return;
            float rt = Time.realtimeSinceStartup;
            Vector3 at = g.Airborne ? new Vector3(g.pos.x + g.parity.x, 0f, g.pos.y + g.parity.y) : g.groundAt;
            if (!g.Airborne && at == Vector3.zero) at = new Vector3(g.pos.x, 0f, g.pos.y);

            RocPose pose; float headTurn = 0f, scale = 1f;
            float alt = g.alt;
            if (g.mode == Gull.Ground && alt < 0.05f)
            {
                pose = RocPose.Folded;
                headTurn = 14f * Mathf.Sin(rt * 0.7f + g.ship.thingIDNumber) * Mathf.Sin(rt * 0.23f);
            }
            else if (g.mode == Gull.Dive && g.modeTick > 34) pose = RocPose.Stoop;
            else if (g.mode == Gull.Recover || g.mode == Gull.Drown || g.mode == Gull.Landing && alt < 0.6f) pose = RocPose.Brake;
            else if (g.mode == Gull.Thrown) pose = RocPose.Glide;
            else if (g.mode == Gull.Hover)
            {
                // quick, deep strokes: wings up, then down and forward, over and over
                float beat = 0.5f + 0.5f * Mathf.Sin(rt * 7f + g.ship.thingIDNumber);
                pose = RocPose.Lerp(RocPose.Up, RocPose.Brake, beat);
            }
            else
            {
                // a slow beat while she climbs or hangs, a glide otherwise; the wings come in a little the harder she turns
                float beat = 0.5f + 0.5f * Mathf.Sin(rt * (alt < g.level - 0.05f ? 5.4f : 1.5f) + g.ship.thingIDNumber);
                float depth = alt < g.level - 0.05f || g.speed < 0.08f ? 0.85f : 0.16f;
                pose = RocPose.Lerp(RocPose.Soar, RocPose.Up, beat * depth);
                if (alt < 0.3f) pose = RocPose.Lerp(RocPose.Brake, pose, alt / 0.3f);
                headTurn = 22f * g.turning;
            }
            if (g.mode == Gull.Drown) scale = Mathf.Lerp(1f, 0.35f, Mathf.Clamp01(g.modeTick / 200f));
            scale *= g.drawScale;

            // her middle is ahead of the middle of the deck
            Vector3 f = RocDrawer.Dir(g.heading);
            float look = scale * (1f + 0.07f * alt);
            Vector3 centre = at - f * RocArt.DeckY * look;
            // Three ways she lies against the map. On the ground: all of her under the vehicle, so what is on her back
            // is over her. Soaring: all of her over everything on the map, and the vehicle lifted over her again
            // (RocRiders.DrawPos_Post), so floors, furniture and riders on the howdah are over her wings and not under
            // them. High: the vehicle left where it was, far below her, so her back hides all of it.
            bool high = alt > 1.5f, down = alt < 0.05f && g.mode == Gull.Ground;
            bool lifted = GullVeh.drawHooked && g.DeckLifted;
            float yLow = high || lifted ? RocDrawer.YBody : RocDrawer.YUnder, yHigh = down ? RocDrawer.YUnder : RocDrawer.YBody;
            RocDrawer.Draw(centre, g.heading, scale, pose, headTurn, RocPaint.Fair, !high, alt, yLow, yHigh);
            g.lastAnchor = centre;

            // What she is carrying: back on her tail, well clear of the howdah, so it is never taken for what is aboard.
            // Three across, row behind row, turning with her.
            if (g.held.Count > 0)
            {
                Vector3 right = new Vector3(f.z, 0f, -f.x);
                for (int i = 0; i < g.held.Count && i < RocStrike.MaxHeld; i++)
                {
                    Thing t = g.held[i];
                    if (t == null) continue;
                    float back = -(RocArt.TailY - 1.7f) + (i / 3) * 0.95f;                  // from just behind the fan's root, toward its tips
                    Vector3 p = centre - f * back * look + right * (i % 3 - 1) * 1.05f * look;
                    RocFx.DrawThing(t, p, yHigh + 0.02f);
                }
            }
        }
    }
}
