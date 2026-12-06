// The storm gull off the map: crossing the world, and staying away from what she will not face.
//
// "Take off" (from the high air) asks for a place on the world, sends her out over the edge of the map
// (Gull.Leave, RocFlight.Step), and then she is a thing on the world map (GullFlight) that flies to that tile. The
// vehicle is taken off its map and held inside the world object; her back - the deck map, with everyone and
// everything on it - stays what it is the whole way. Where she arrives:
//   a tile with a map already     she comes in over its edge, high, circling, and is flown from there as before.
//   a settlement or site          she waits above it. "Descend" makes its map and brings her in.
//   empty country                 the same; the map made for it lasts while she or her people are on it (GullCamp).
// "Fly on" sends her somewhere else from where she waits.
//
// The same world object is where she goes when she flees (RocTravel.FlyAway): the sea god rising, or the Devil Whale
// throwing her off. She sets down whoever is on her back first. She waits off the map and comes back in by herself
// a little after the thing she fled is gone.
//
// This leans on the frameworks keeping a deck alive while its vehicle is not on any map, the way they do for a
// vehicle in a caravan. Nothing else in Open Seas takes a ship off its map, so this file is careful and loud.
using System;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    // ------------------------------------------------------------------ her, on the world
    public class GullFlight : WorldObject, IThingHolder
    {
        public ThingOwner<Thing> inner;
        public PlanetTile from = PlanetTile.Invalid, dest = PlanetTile.Invalid;
        public float traveled;
        public int reason, wait;
        public bool arrived;
        public Map back;

        public GullFlight() { inner = new ThingOwner<Thing>(this, true, LookMode.Deep); }

        public Pawn Ship { get { return inner != null && inner.Count > 0 ? inner[0] as Pawn : null; } }

        public ThingOwner GetDirectlyHeldThings() { return inner; }
        public void GetChildHolders(List<IThingHolder> outChildren) { ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, GetDirectlyHeldThings()); }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Deep.Look(ref inner, "inner", this);
            Scribe_Values.Look(ref from, "from", PlanetTile.Invalid);
            Scribe_Values.Look(ref dest, "dest", PlanetTile.Invalid);
            Scribe_Values.Look(ref traveled, "traveled");
            Scribe_Values.Look(ref reason, "reason");
            Scribe_Values.Look(ref wait, "wait");
            Scribe_Values.Look(ref arrived, "arrived");
            Scribe_References.Look(ref back, "back");
            if (Scribe.mode == LoadSaveMode.PostLoadInit && inner == null) inner = new ThingOwner<Thing>(this, true, LookMode.Deep);
        }

        public bool Moving { get { return reason == RocTravel.Journey && !arrived && from.Valid && dest.Valid; } }

        public override Vector3 DrawPos
        {
            get
            {
                if (!Moving) return base.DrawPos;
                try { return Vector3.Slerp(Find.WorldGrid.GetTileCenter(from), Find.WorldGrid.GetTileCenter(dest), Mathf.Clamp01(traveled)); }
                catch { return base.DrawPos; }
            }
        }

        public override string Label
        {
            get { Pawn s = Ship; return s != null ? s.LabelShortCap : base.Label; }
        }

        public override string GetInspectString()
        {
            Pawn s = Ship;
            int n = s == null ? 0 : GullVeh.Riders(s).Count;
            string who = n == 0 ? "Nobody on her back." : n + " on her back.";
            if (reason == RocTravel.UntilGod) return "Keeping away from the sea god. She will come back when it is over.\n" + who;
            if (reason == RocTravel.UntilWhale) return "Driven off by the Devil Whale. She will come back when it is gone.\n" + who;
            if (Moving)
            {
                float dist = Mathf.Max(1f, Find.WorldGrid.ApproxDistanceInTiles(from, dest));
                int ticks = Mathf.RoundToInt((1f - traveled) * dist / RocTravel.TilesPerTick);
                return "Crossing the world. About " + ticks.ToStringTicksToPeriod() + " to go.\n" + who;
            }
            return "Circling here, waiting to be told: descend, or fly on.\n" + who;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (reason != RocTravel.Journey) yield break;
            GullFlight me = this;
            var on = new Command_Action
            {
                defaultLabel = "Fly on",
                defaultDesc = "Choose somewhere else on the world for her to go.",
                icon = RocTravel.Icon("TakeOff"),
                action = delegate { RocTravel.ChooseFrom(me); }
            };
            if (Moving) on.Disable("She is on her way.");
            yield return on;
            var down = new Command_Action
            {
                defaultLabel = "Descend",
                defaultDesc = "Bring her down out of the high air here. If nobody has been here yet, the place is made first.",
                icon = RocTravel.Icon("Lower"),
                action = delegate { RocTravel.Descend(me); }
            };
            if (Moving) down.Disable("She is on her way.");
            yield return down;
        }
    }

    // ------------------------------------------------------------------ somewhere she came down in empty country
    public class GullCamp : MapParent
    {
        public override bool ShouldRemoveMapNow(out bool alsoRemoveWorldObject)
        {
            alsoRemoveWorldObject = true;
            if (!HasMap) return false;
            try
            {
                if (Map.mapPawns.AnyPawnBlockingMapRemoval) return false;
                IReadOnlyList<Pawn> pawns = Map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < pawns.Count; i++) if (GullVeh.IsGull(pawns[i])) return false;
            }
            catch { return false; }
            return true;
        }
    }

    public static class RocTravel
    {
        public const int Journey = 0, UntilGod = 1, UntilWhale = 2;
        public const float TilesPerTick = 0.006f;                        // fifteen tiles an hour
        const string FlightDef = "OS_GullFlight", CampDef = "OS_GullCamp";
        static readonly List<GullFlight> tmp = new List<GullFlight>();

        public static Texture2D Icon(string name)
        {
            return ContentFinder<Texture2D>.Get("OpenSeas/Gull/" + name, false) ?? BaseContent.BadTex;
        }

        // ------------------------------------------------------------------ leaving a map
        public static void Choose(Gull g)
        {
            Pawn ship = g.ship;
            if (ship == null || !ship.Spawned) return;
            Map map = ship.Map;
            PlanetTile here = map.Tile;
            if (DefDatabase<WorldObjectDef>.GetNamedSilentFail(FlightDef) == null) { Messages.Message("She cannot leave: Open Seas' world object for her is missing.", MessageTypeDefOf.RejectInput, false); return; }
            try
            {
                CameraJumper.TryJump(CameraJumper.GetWorldTarget(new GlobalTargetInfo(ship)));
                Find.WorldSelector.ClearSelection();
                Find.WorldTargeter.BeginTargeting(delegate(GlobalTargetInfo t)
                {
                    if (!t.IsValid || !t.Tile.Valid) return false;
                    if (t.Tile == here) { Messages.Message("She is already there.", MessageTypeDefOf.RejectInput, false); return false; }
                    if (g.ship == null || !g.ship.Spawned || g.mode != Gull.Air) return true;
                    float bearing = g.heading;
                    try { bearing = Find.WorldGrid.GetHeadingFromTo(here, t.Tile); } catch { }
                    g.destTile = t.Tile; g.awayReason = Journey;
                    g.mode = Gull.Leave; g.modeTick = 0; g.level = 2;
                    g.to = EdgePoint(map, g.pos, bearing);
                    RocFx.Sound("OS_Gull_Cry", map, ship.Position);
                    return true;
                }, true);
            }
            catch (Exception e) { Log.Error("[Open Seas] choosing where the storm gull flies: " + e); }
        }

        public static void ChooseFrom(GullFlight f)
        {
            try
            {
                PlanetTile here = f.Tile;
                Find.WorldTargeter.BeginTargeting(delegate(GlobalTargetInfo t)
                {
                    if (!t.IsValid || !t.Tile.Valid || t.Tile == here) return false;
                    f.from = here; f.dest = t.Tile; f.traveled = 0f; f.arrived = false;
                    return true;
                }, true);
            }
            catch (Exception e) { Log.Error("[Open Seas] choosing where the storm gull flies on to: " + e); }
        }

        // A point at the edge of the map: along a bearing, or (NaN) at the nearest edge.
        static Vector2 EdgePoint(Map map, Vector2 p, float bearing)
        {
            Vector2 d;
            if (float.IsNaN(bearing))
            {
                CellRect sky = Bands.SeaRect(map);
                float w = p.x - sky.minX, e = sky.maxX + 1 - p.x, s = p.y - sky.minZ, n = sky.maxZ + 1 - p.y;
                float m = Mathf.Min(Mathf.Min(w, e), Mathf.Min(s, n));
                d = m == w ? new Vector2(-1f, 0f) : (m == e ? new Vector2(1f, 0f) : (m == s ? new Vector2(0f, -1f) : new Vector2(0f, 1f)));
            }
            else d = RocFlight.Dir(bearing);
            // far enough along to be past any edge; she is taken off the map when she nears one
            return p + d * (map.Size.x + map.Size.z);
        }

        // Away, because of something she will not face. Whoever is on her back is set down first.
        public static void FlyAway(RocWorld w, Gull g, int reason)
        {
            Pawn ship = g.ship;
            if (ship == null || !ship.Spawned || g.mode == Gull.Leave || g.mode == Gull.Drown) return;
            Map map = ship.Map;
            try
            {
                if (GullVeh.Riders(ship).Count > 0) RocStrike.PutRidersDown(g);
                RocStrike.Spill(g, map, ship.Position);
                if (g.mode == Gull.Ground) RocFlight.TakeOff(g);
                g.mode = Gull.Leave; g.modeTick = 0; g.level = 2;
                g.awayReason = reason; g.destTile = PlanetTile.Invalid;
                g.to = EdgePoint(map, g.pos, float.NaN);
                RocFx.Sound("OS_Gull_Cry", map, ship.Position);
                if (reason == UntilGod)
                    Messages.Message(ship.LabelShortCap + " will not stay for this. She has put down whoever she carried and is leaving; she will come back when it is over.", new LookTargets(ship), MessageTypeDefOf.NegativeEvent, false);
            }
            catch (Exception e) { Log.Error("[Open Seas] the storm gull fleeing: " + e); }
        }

        // She has reached the edge: off the map, onto the world.
        public static void Depart(RocWorld w, Gull g)
        {
            Pawn ship = g.ship;
            Map map = ship.Map;
            WorldObjectDef def = DefDatabase<WorldObjectDef>.GetNamedSilentFail(FlightDef);
            GullFlight f = null;
            try
            {
                if (def == null) throw new Exception("no " + FlightDef);
                bool watch = map == Find.CurrentMap && g.awayReason == Journey;
                f = (GullFlight)WorldObjectMaker.MakeWorldObject(def);
                f.Tile = map.Tile;
                f.SetFaction(Faction.OfPlayer);
                f.reason = g.awayReason;
                f.from = map.Tile;
                f.dest = g.awayReason == Journey && g.destTile.Valid ? g.destTile : map.Tile;
                f.back = map;
                Find.WorldObjects.Add(f);
                GullVeh.Offset(ship, Vector3.zero, 0f);
                ship.DeSpawn(DestroyMode.Vanish);
                if (!f.inner.TryAdd(ship, false)) throw new Exception("she could not be held");
                g.mode = Gull.Air; g.modeTick = 0; g.level = 2; g.alt = 2f; g.aboard = null;
                if (watch) CameraJumper.TryJump(new GlobalTargetInfo(f));
            }
            catch (Exception e)
            {
                Log.Error("[Open Seas] the storm gull could not leave the map: " + e);
                try
                {
                    if (f != null && f.Spawned && f.Ship == null) f.Destroy();
                    if (!ship.Spawned && !ship.Destroyed && map != null && (f == null || f.Ship == null)) GenSpawn.Spawn(ship, RocFlight.Cell(g.pos), map);
                }
                catch { }
                if (ship.Spawned) { g.mode = Gull.Air; g.modeTick = 0; g.level = 2; g.orbit = RocFlight.Mid(Bands.SeaCenterCell(map)); }
            }
        }

        // ------------------------------------------------------------------ on the world
        public static void Tick(RocWorld w, int now)
        {
            if (now % 10 != 0 || Find.World == null || Find.WorldObjects == null) return;
            tmp.Clear();
            List<WorldObject> all = Find.WorldObjects.AllWorldObjects;
            for (int i = 0; i < all.Count; i++) { GullFlight f = all[i] as GullFlight; if (f != null) tmp.Add(f); }
            for (int i = 0; i < tmp.Count; i++)
            {
                GullFlight f = tmp[i];
                try { Step(w, f); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a storm gull over the world: " + e, 81223309 ^ f.ID); }
            }
        }

        static void Step(RocWorld w, GullFlight f)
        {
            Pawn ship = f.Ship;
            if (ship == null || ship.Destroyed) { f.Destroy(); return; }
            if (f.reason == Journey)
            {
                if (f.arrived) return;
                if (!f.from.Valid || !f.dest.Valid) { f.arrived = true; return; }
                float dist = Mathf.Max(1f, Find.WorldGrid.ApproxDistanceInTiles(f.from, f.dest));
                f.traveled += 10f * TilesPerTick / dist;
                if (f.traveled < 1f) return;
                f.traveled = 1f; f.arrived = true; f.Tile = f.dest;
                Map there = Current.Game.FindMap(f.dest);
                if (there != null) { Enter(w, f, there, false); return; }
                Find.LetterStack.ReceiveLetter(ship.LabelShortCap + " has arrived",
                    ship.LabelShortCap + " is circling high over the place she was sent. Select her on the world map to bring her down, or to fly on.",
                    LetterDefOf.NeutralEvent, new GlobalTargetInfo(f));
                return;
            }

            // waiting for what she fled to be gone
            Map m = f.back;
            if (m == null || !Find.Maps.Contains(m)) { m = Find.AnyPlayerHomeMap; f.back = m; }
            if (m == null) return;
            bool clear = f.reason == UntilGod ? !RocStrike.GodIsHere(m) : !WhaleHere(m);
            if (!clear) { f.wait = 0; return; }
            f.wait += 10;
            if (f.wait >= 900) Enter(w, f, m, true);
        }

        static bool WhaleHere(Map m)
        {
            try { LeviathanSea s = LeviathanSea.For(m); return s != null && s.active; } catch { return false; }
        }

        public static void Descend(GullFlight f)
        {
            RocWorld w = RocWorld.Get;
            if (w == null || f.Ship == null) return;
            PlanetTile tile = f.Tile;
            Map there = Current.Game.FindMap(tile);
            if (there != null) { Enter(w, f, there, false); return; }
            WorldObjectDef camp = Find.WorldObjects.MapParentAt(tile) != null ? null : DefDatabase<WorldObjectDef>.GetNamedSilentFail(CampDef);
            if (Find.WorldObjects.MapParentAt(tile) == null && camp == null) { Messages.Message("There is nowhere to come down here.", MessageTypeDefOf.RejectInput, false); return; }
            LongEventHandler.QueueLongEvent(delegate
            {
                try
                {
                    Map made = GetOrGenerateMapUtility.GetOrGenerateMap(tile, camp);
                    if (made == null) { Messages.Message("The place could not be made.", MessageTypeDefOf.RejectInput, false); return; }
                    Enter(w, f, made, false);
                }
                catch (Exception e) { Log.Error("[Open Seas] making the place the storm gull comes down in: " + e); }
            }, "GeneratingMap", false, null);
        }

        // A random cell on the edge of her sky (the surface band of a stacked map, or the map's own edge).
        static IntVec3 SkyEdge(Map map)
        {
            CellRect r = Bands.SeaRect(map);
            int side = Rand.Range(0, 4);
            if (side == 0) return new IntVec3(r.minX, 0, Rand.RangeInclusive(r.minZ, r.maxZ));
            if (side == 1) return new IntVec3(r.maxX, 0, Rand.RangeInclusive(r.minZ, r.maxZ));
            if (side == 2) return new IntVec3(Rand.RangeInclusive(r.minX, r.maxX), 0, r.minZ);
            return new IntVec3(Rand.RangeInclusive(r.minX, r.maxX), 0, r.maxZ);
        }

        // Onto a map, over its edge, in the air.
        static void Enter(RocWorld w, GullFlight f, Map map, bool home)
        {
            Pawn ship = f.Ship;
            if (ship == null || map == null) return;
            IntVec3 cell = Bands.SeaCenterCell(map);
            for (int i = 0; i < 40; i++)
            {
                IntVec3 e = SkyEdge(map);
                Vector2 inward = (RocFlight.Mid(Bands.SeaCenterCell(map)) - RocFlight.Mid(e)).normalized * 7f;
                IntVec3 c = RocFlight.Cell(RocFlight.Mid(e) + inward);
                if (!c.InBounds(map)) continue;
                cell = c;
                if (!c.Fogged(map) && c.Standable(map) && c.GetEdifice(map) == null) break;
            }
            try
            {
                f.inner.Remove(ship);
                GenSpawn.Spawn(ship, cell, map, Rot4.North);
            }
            catch (Exception e)
            {
                Log.Error("[Open Seas] the storm gull could not come in over " + map + ": " + e);
                if (!ship.Spawned && !ship.Destroyed && !f.inner.Contains(ship)) f.inner.TryAdd(ship, false);
                return;
            }
            Gull g = RocWorld.Of(ship) ?? w.Register(ship);
            w.Reindex();
            int riders = 0;
            List<Pawn> crew = GullVeh.Riders(ship);
            for (int i = 0; i < crew.Count; i++) if (crew[i].Faction == Faction.OfPlayer && crew[i].RaceProps.Humanlike) riders++;
            g.mode = Gull.Air; g.modeTick = 0; g.level = riders > 0 ? 2 : 1; g.alt = g.level;
            g.pos = RocFlight.Mid(cell);
            g.heading = RocFlight.Bearing(RocFlight.Mid(Bands.SeaCenterCell(map)) - g.pos);
            g.speed = RocFlight.SoarSpeed;
            IntVec3 over = home && g.home.IsValid && g.home.InBounds(map) ? g.home : Bands.SeaCenterCell(map);
            if (!home) g.home = Bands.SeaCenterCell(map);
            g.orbit = RocFlight.Mid(home ? over : RocFlight.Cell(Vector2.Lerp(g.pos, RocFlight.Mid(Bands.SeaCenterCell(map)), 0.35f)));
            g.ridersAt = -999; g.aboard = null; g.quietSince = Find.TickManager.TicksGame - 400;
            g.awayReason = Journey; g.destTile = PlanetTile.Invalid;
            if (f.Spawned) f.Destroy();
            RocFx.Sound("OS_Gull_Cry", map, cell);
            if (home) Messages.Message(ship.LabelShortCap + " has come back.", new LookTargets(ship), MessageTypeDefOf.PositiveEvent, false);
            else if (riders > 0) CameraJumper.TryJump(new GlobalTargetInfo(ship));
        }
    }
}
