// THE CESSPIT (Part 8; Design/Cesspit.md). Exactly one tile of ocean in every world is the cesspit.
//
//  - WHERE. Chosen once per world (CesspitWorld, saved): an ocean tile beside land, a few tiles out from the
//    colony's first home (four to twenty-five tiles if there is one that far, else the nearest), so that a caravan
//    can walk to the shore beside it. Until the colony has a home nothing is chosen. A world object stands on it
//    (OS_Cesspit, CesspitSite): on the world map an ocean tile with a whirlpool over it.
//  - ITS MAP (GenStep_CesspitSurface, OS_CesspitSurface). Crystal water over the whole of it (OS_CrystalWater: a
//    shallow water made at startup from the game's own shallow ocean, clearer and greener; it can be waded), with a
//    few tiny patches of sand only around the edges: the cesspit's beach. Nothing else. The map lasts while any of
//    the colony's people or buildings are on it.
//  - GETTING THERE. A caravan on a land tile next to it (or on it) has "Wade out to the cesspit": the map is made if
//    it is not there yet and the caravan walks in from the edge. Anything else that can reach a map on a tile (a
//    ship, a shuttle, pods) can reach it too, since it is an ordinary map of the tile.
//  - CALM. The cesspit is not a sea of the mods' own: no swells, tsunamis, whirlpools, sea life surfacing or
//    leviathans there (Sea.IsSeaMap says no), and none of Open Seas' own incidents fire on it (OS_Pit... ones
//    excepted, for later). Leviathans of every kind never come near it, under the water or above it.
//
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    // ------------------------------------------------------------------ which tile it is
    public class CesspitWorld : WorldComponent
    {
        public PlanetTile tile = PlanetTile.Invalid;
        public bool toldLetter;         // the letter on first wading out
        public CesspitWorld(World world) : base(world) { }

        public static CesspitWorld Get { get { return Find.World == null ? null : Find.World.GetComponent<CesspitWorld>(); } }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref tile, "osCesspitTile", PlanetTile.Invalid);
            Scribe_Values.Look(ref toldLetter, "osCesspitTold");
        }

        public override void FinalizeInit(bool fromLoad)
        {
            base.FinalizeInit(fromLoad);
            try { Ensure(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit, choosing its tile: " + e, 81223943); }
        }

        public override void WorldComponentTick()
        {
            if (Find.TickManager.TicksGame % 2500 != 1234) return;
            try { Ensure(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit, choosing its tile: " + e, 81223943); }
        }

        // A tile chosen and its world object standing on it.
        public void Ensure()
        {
            if (!tile.Valid)
            {
                PlanetTile home = Home();
                if (!home.Valid) return;
                tile = Choose(home);
                if (!tile.Valid) return;
                Log.Message("[Open Seas] the cesspit is at tile " + tile + ".");
            }
            if (Site() != null) return;
            WorldObjectDef def = DefDatabase<WorldObjectDef>.GetNamedSilentFail(Cesspit.SiteDef);
            if (def == null) return;
            if (Find.WorldObjects.AnyWorldObjectAt(tile)) return;      // something else came to stand there: wait
            WorldObject o = WorldObjectMaker.MakeWorldObject(def);
            o.Tile = tile;
            Find.WorldObjects.Add(o);
        }

        public CesspitSite Site()
        {
            if (!tile.Valid) return null;
            List<WorldObject> all = Find.WorldObjects.AllWorldObjects;
            for (int i = 0; i < all.Count; i++)
            {
                CesspitSite s = all[i] as CesspitSite;
                if (s != null && s.Tile == tile) return s;
            }
            return null;
        }

        static PlanetTile Home()
        {
            Map m = Find.AnyPlayerHomeMap;
            if (m != null && m.Tile.Valid) return m.Tile;
            List<Settlement> ss = Find.WorldObjects.Settlements;
            // (asked without Faction.OfPlayer: while a new world is made there is no player faction yet, and that logs an
            // error for every settlement)
            for (int i = 0; i < ss.Count; i++) if (ss[i].Faction != null && ss[i].Faction.IsPlayer) return ss[i].Tile;
            return PlanetTile.Invalid;
        }

        static bool Ocean(PlanetTile t)
        {
            Tile ti = Find.WorldGrid[t];
            if (ti == null || !ti.WaterCovered || ti.PrimaryBiome == null) return false;
            string n = ti.PrimaryBiome.defName ?? "";
            return n.IndexOf("Lake", StringComparison.OrdinalIgnoreCase) < 0;
        }

        static bool Coastal(PlanetTile t, List<PlanetTile> buf)
        {
            buf.Clear();
            Find.WorldGrid.GetTileNeighbors(t, buf);
            for (int i = 0; i < buf.Count; i++)
            {
                Tile n = Find.WorldGrid[buf[i]];
                if (n != null && !n.WaterCovered) return true;
            }
            return false;
        }

        // A coastal ocean tile some way out from home; the nearest if none is far enough.
        static PlanetTile Choose(PlanetTile home)
        {
            var seen = new HashSet<PlanetTile>();
            var frontier = new Queue<PlanetTile>();
            var near = new List<PlanetTile>();
            var buf = new List<PlanetTile>();
            var good = new List<PlanetTile>();
            PlanetTile nearest = PlanetTile.Invalid;
            seen.Add(home); frontier.Enqueue(home);
            while (frontier.Count > 0 && seen.Count < 20000)
            {
                PlanetTile t = frontier.Dequeue();
                if (t != home && Ocean(t) && Coastal(t, buf) && !Find.WorldObjects.AnyWorldObjectAt(t))
                {
                    float d = Find.WorldGrid.ApproxDistanceInTiles(home, t);
                    if (!nearest.Valid) nearest = t;
                    if (d >= 4f && d <= 25f) good.Add(t);
                    if (good.Count >= 40) break;
                }
                near.Clear();
                Find.WorldGrid.GetTileNeighbors(t, near);
                for (int i = 0; i < near.Count; i++) if (seen.Add(near[i])) frontier.Enqueue(near[i]);
            }
            if (good.Count > 0)
            {
                Rand.PushState(Find.World.info.Seed ^ 0x0C35);
                PlanetTile pick = good.RandomElement();
                Rand.PopState();
                return pick;
            }
            return nearest;
        }

        // Is this tile the cesspit, or a land tile next to it?
        public bool Beside(PlanetTile t)
        {
            if (!tile.Valid || !t.Valid) return false;
            if (t == tile) return true;
            var buf = new List<PlanetTile>();
            Find.WorldGrid.GetTileNeighbors(tile, buf);
            return buf.Contains(t);
        }
    }

    // ------------------------------------------------------------------ the world object on it
    public class CesspitSite : MapParent
    {
        // the whirlpool turns slowly on the world map, with the game's clock (round 1216): one turn in two minutes at
        // normal speed, faster when the game is, still when it is paused
        public override float ExpandingIconRotation
        {
            get { return Find.TickManager == null ? 0f : -(Find.TickManager.TicksGame % 7200) * 0.05f; }
        }

        public override bool ShouldRemoveMapNow(out bool alsoRemoveWorldObject)
        {
            alsoRemoveWorldObject = false;
            if (!HasMap) return false;
            try
            {
                if (Map.mapPawns.AnyPawnBlockingMapRemoval) return false;
                if (Map.listerBuildings != null && Map.listerBuildings.allBuildingsColonist.Count > 0) return false;
                if (Cesspit.AnyoneBelow()) return false;      // divers down a layer (CesspitDive.cs)
            }
            catch { return false; }
            return true;
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string s = "Crystal water inside a ring of white sand and out past it, and something turning slowly under the middle.";
            CesspitDive d = CesspitDive.Get;
            if (d != null && d.deepest > 0)
                s += "\nDeepest reached: " + CesspitLayers.Label(d.deepest) + (d.deepestBy.NullOrEmpty() ? "" : ", by " + d.deepestBy) + ".";
            return b.NullOrEmpty() ? s : b + "\n" + s;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
        }
    }

    // ------------------------------------------------------------------ the map
    public class GenStep_CesspitSurface : GenStep
    {
        public override int SeedPart { get { return 0x0C35A001; } }

        public override void Generate(Map map, GenStepParams parms)
        {
            TerrainDef water = DefDatabase<TerrainDef>.GetNamedSilentFail(Cesspit.WaterDef) ?? DefDatabase<TerrainDef>.GetNamedSilentFail("WaterOceanShallow");
            TerrainDef sand = DefDatabase<TerrainDef>.GetNamedSilentFail("Sand") ?? TerrainDefOf.Soil;
            foreach (IntVec3 c in map.AllCells) map.terrainGrid.SetTerrain(c, water);
            Cesspit.Beach(map, Rand.Int);
        }
    }

    // ------------------------------------------------------------------ the rest
    public static class Cesspit
    {
        public const string SiteDef = "OS_Cesspit", WaterDef = "OS_CrystalWater";
        public const string MidDef = "OS_CrystalWaterMid", DeepDef = "OS_CrystalWaterDeep";

        static void Deeper(TerrainDef from, string name, string label, string desc, Color col, float cost)
        {
            if (DefDatabase<TerrainDef>.GetNamedSilentFail(name) != null) return;
            TerrainDef t = (TerrainDef)cloner.Invoke(from, null);
            t.defName = name;
            t.label = label;
            t.description = desc;
            t.color = col;
            t.pathCost = Mathf.RoundToInt(Mathf.Max(from.pathCost, 8) * cost);
            t.generated = true;
            t.shortHash = 0;
            t.modContentPack = null;
            DefDatabase<TerrainDef>.Add(t);
            t.PostLoad();
        }

        // The crystal water's own faint light was tried (10 Dec) and dropped by the user the same day. Maps that had
        // it laid have its unseen glowers taken away again; the defs stay so those saves load without complaint.
        public static void Unlight(Map map)
        {
            if (map == null) return;
            int n = 0;
            foreach (string name in new[] { "OS_CrystalGlow", "OS_CrystalGlowDim" })
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(name);
                if (d == null) continue;
                foreach (Thing t in new List<Thing>(map.listerThings.ThingsOfDef(d))) { t.Destroy(DestroyMode.Vanish); n++; }
            }
            if (n > 0) Log.Message("[Open Seas] the cesspit: took away the crystal water's " + n + " points of light.");
        }

        // The crystal water deepening toward the whirlpool: three bands with ragged edges, the deepest over the
        // whirlpool itself. Only shallow crystal water is touched (sand, bridges and anything built stay as they are).
        // Laid when the map is made, and on a map made before this (CesspitWhirl.FinalizeInit) once.
        public static void Deepen(Map map)
        {
            TerrainDef shallow = DefDatabase<TerrainDef>.GetNamedSilentFail(WaterDef), mid = DefDatabase<TerrainDef>.GetNamedSilentFail(MidDef), deep = DefDatabase<TerrainDef>.GetNamedSilentFail(DeepDef);
            if (shallow == null || mid == null || deep == null || map == null) return;
            foreach (IntVec3 c in map.AllCells) if (map.terrainGrid.TerrainAt(c) == mid || map.terrainGrid.TerrainAt(c) == deep) return;     // done already
            IntVec3 mouth = CesspitWhirl.Center(map);
            float reach = Mathf.Min(map.Size.x, map.Size.z) * 0.5f;
            float deepR = Mathf.Max(CesspitWhirl.Radius + 4f, reach * 0.26f), midR = Mathf.Max(deepR + 8f, reach * 0.58f);
            System.Random r = new System.Random(map.Tile * 7919 + 31);
            float a1 = (float)r.NextDouble() * 6.28f, a2 = (float)r.NextDouble() * 6.28f, a3 = (float)r.NextDouble() * 6.28f;
            foreach (IntVec3 c in map.AllCells)
            {
                if (map.terrainGrid.TerrainAt(c) != shallow) continue;
                float dx = c.x - mouth.x, dz = c.z - mouth.z, d = Mathf.Sqrt(dx * dx + dz * dz), th = Mathf.Atan2(dz, dx);
                float wob = 1f + 0.12f * Mathf.Sin(3f * th + a1) + 0.07f * Mathf.Sin(5f * th + a2) + 0.04f * Mathf.Sin(11f * th + a3);
                float jitter = Mathf.Abs((c.x * 73856093) ^ (c.z * 19349663)) % 100 / 100f * 1.6f - 0.8f;      // a cell's own, so edges are ragged
                float e = d / wob + jitter;
                if (e <= deepR || d <= CesspitWhirl.Radius + 1f) map.terrainGrid.SetTerrain(c, deep);
                else if (e <= midR) map.terrainGrid.SetTerrain(c, mid);
            }
        }


        // THE BEACH (the user, 14 Dec: "a circular outline beach"): a ring of white sand round the whirlpool, like an
        // atoll, with the crystal water inside it (deepening to the whirlpool) and outside it out to the map's edges.
        // The ring sits at 0.78 of the way from the middle to the nearest edge, 3 to 13 cells wide as it wanders, its
        // line wobbling a little, with spits of sand into the lagoon and out to sea, three or four channels cut through
        // it where the water runs in and out (so fish swim through), and a few sand bars out past it. Only shallow
        // crystal water is turned to sand; on a map made before the ring (CesspitWhirl.FinalizeInit, once) cells with
        // anything built on them are left as they are.
        public const float BeachAt = 0.78f;
        public static void Beach(Map map, int seed)
        {
            TerrainDef shallow = DefDatabase<TerrainDef>.GetNamedSilentFail(WaterDef);
            TerrainDef sand = DefDatabase<TerrainDef>.GetNamedSilentFail("Sand") ?? TerrainDefOf.Soil;
            if (map == null || shallow == null) return;
            IntVec3 mid = map.Center;
            float reach = Mathf.Min(map.Size.x, map.Size.z) * 0.5f, R = reach * BeachAt;
            // done already: most of the ring is sand
            int seen = 0;
            for (int k = 0; k < 24; k++)
            {
                IntVec3 c = (mid.ToVector3Shifted() + Vector3Utility.FromAngleFlat(k * 15f) * R).ToIntVec3();
                if (c.InBounds(map) && map.terrainGrid.TerrainAt(c) == sand) seen++;
            }
            if (seen >= 12) return;
            System.Random r = new System.Random(seed);
            float a1 = (float)r.NextDouble() * 6.28f, a2 = (float)r.NextDouble() * 6.28f, a3 = (float)r.NextDouble() * 6.28f, a4 = (float)r.NextDouble() * 6.28f;
            int gaps = 3 + r.Next(2);
            float[] gapAt = new float[gaps];
            float g0 = (float)r.NextDouble() * 6.28f;
            for (int i = 0; i < gaps; i++) gapAt[i] = g0 + i * 6.2832f / gaps + ((float)r.NextDouble() - 0.5f) * 0.9f;
            float gapHalf = 2.4f / R;       // about five cells wide
            bool old = map.listerBuildings != null && map.listerBuildings.allBuildingsColonist.Count > 0;
            int n = 0;
            foreach (IntVec3 c in map.AllCells)
            {
                if (map.terrainGrid.TerrainAt(c) != shallow) continue;
                float dx = c.x - mid.x, dz = c.z - mid.z, d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d < R - 14f || d > R + 14f) continue;
                float th = Mathf.Atan2(dz, dx);
                float line = R * (1f + 0.035f * Mathf.Sin(2f * th + a1) + 0.02f * Mathf.Sin(5f * th + a2));
                float half = 4.2f + 1.6f * Mathf.Sin(3f * th + a3) + 0.9f * Mathf.Sin(7f * th + a4);
                float spit = Mathf.Max(0f, Mathf.Sin(9f * th + a2 + a3)) ; spit = spit * spit * spit * 5f;      // spits now and then
                float jitter = Mathf.Abs((c.x * 73856093) ^ (c.z * 19349663)) % 100 / 100f * 1.4f - 0.7f;
                float off = d - line + jitter;
                bool on = off >= -(half + spit * (Mathf.Sin(th * 4f + a1) > 0f ? 1f : 0f)) && off <= half + spit * (Mathf.Sin(th * 4f + a1) > 0f ? 0f : 1f);
                if (!on) continue;
                bool gap = false;
                for (int i = 0; i < gaps && !gap; i++)
                {
                    float da = Mathf.Abs(Mathf.DeltaAngle(th * Mathf.Rad2Deg, gapAt[i] * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
                    if (da < gapHalf * (1f + 0.25f * jitter)) gap = true;
                }
                if (gap) continue;
                if (old && c.GetFirstBuilding(map) != null) continue;
                map.terrainGrid.SetTerrain(c, sand); n++;
            }
            // a few sand bars out past the ring
            int bars = 3 + r.Next(4);
            for (int k = 0; k < bars; k++)
            {
                float th = (float)r.NextDouble() * 360f, at = R + 8f + (float)r.NextDouble() * Mathf.Max(2f, reach - R - 12f);
                IntVec3 c0 = (mid.ToVector3Shifted() + Vector3Utility.FromAngleFlat(th) * at).ToIntVec3();
                float rad = 1.6f + (float)r.NextDouble() * 2.2f, squash = 0.6f + (float)r.NextDouble() * 0.9f;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(c0, rad * 1.7f, true))
                {
                    if (!c.InBounds(map) || map.terrainGrid.TerrainAt(c) != shallow || (old && c.GetFirstBuilding(map) != null)) continue;
                    float ex = (c.x - c0.x) / squash, ez = (c.z - c0.z) * squash;
                    float jitter = Mathf.Abs((c.x * 83492791) ^ (c.z * 50331653)) % 100 / 100f * 1.2f - 0.6f;
                    if (Mathf.Sqrt(ex * ex + ez * ez) + jitter <= rad) { map.terrainGrid.SetTerrain(c, sand); n++; }
                }
            }
            if (old) Log.Message("[Open Seas] the cesspit: laid its ring of beach (" + n + " cells of sand).");
        }

        public static bool IsSurface(Map m) { return m != null && m.Parent is CesspitSite; }

        // The cesspit's own map or any layer under it.
        public static bool IsPit(Map m)
        {
            if (m == null) return false;
            if (m.Parent is CesspitSite) return true;
            return m.generatorDef != null && m.generatorDef.defName.StartsWith("OS_CesspitLayer");
        }

        public static bool AnyoneBelow()
        {
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
                if (maps[i].generatorDef != null && maps[i].generatorDef.defName.StartsWith("OS_CesspitLayer") && maps[i].mapPawns.AnyColonistSpawned) return true;
            return false;
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo pre = AccessTools.Method(typeof(DefGenerator), "GenerateImpliedDefs_PreResolve");
                if (pre != null) h.Patch(pre, new HarmonyMethod(typeof(Cesspit), "Implied_Pre"));
                MethodInfo giz = AccessTools.Method(typeof(Caravan), "GetGizmos");
                if (giz != null) h.Patch(giz, null, new HarmonyMethod(typeof(Cesspit), "CaravanGizmos_Post"));
                MethodInfo can = AccessTools.Method(typeof(IncidentWorker), "CanFireNow");
                if (can != null) h.Patch(can, new HarmonyMethod(typeof(Cesspit), "CanFire_Pre"));
                CesspitDiving.Patch(h, notes);
                PitBarPatches.Patch(h, notes);
                PitBarSign.Patch(h, notes);        // named for the deepest (round 1221)
                PitImagine.Patch(h, notes);     // Bank and Imagine (PitImagine.cs)
                PitCarve.Patch(h, notes);       // carving a big carcass where it lies (PitCarve.cs, round 1190)
                PitDishes.Patch(h, notes); PitLog.Patch(h, notes);
                PitLost.Patch(h, notes);        // the lost umbrella keeps the rain off (PitLost.cs, round 1326)
                PitGlow.Patch(h, notes);        // the light-eater's eyes (PitGlow.cs, round 616)
                notes.Add("the cesspit: on");
            }
            catch (Exception e) { Log.Error("[Open Seas] the cesspit: " + e); notes.Add("the cesspit: FAILED"); }
        }

        // ---- crystal water: the game's shallow ocean, made over at startup
        static bool made;
        static readonly MethodInfo cloner = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);

        static void Implied_Pre()
        {
            if (made) return;
            made = true;
            try
            {
                if (DefDatabase<TerrainDef>.GetNamedSilentFail(WaterDef) != null) return;
                TerrainDef src = DefDatabase<TerrainDef>.GetNamedSilentFail("WaterOceanShallow") ?? DefDatabase<TerrainDef>.GetNamedSilentFail("WaterShallow");
                if (src == null) { Log.Error("[Open Seas] the cesspit: no shallow water to make crystal water from."); return; }
                TerrainDef t = (TerrainDef)cloner.Invoke(src, null);
                t.defName = WaterDef;
                t.label = "crystal water";
                t.description = "The water of the cesspit: so clear that the sand under it looks close enough to touch at any depth, faintly green, and very still. It can be waded.";
                t.color = new Color(0.62f, 0.98f, 0.92f);
                t.generated = true;
                t.shortHash = 0;
                t.modContentPack = null;
                DefDatabase<TerrainDef>.Add(t);
                t.PostLoad();
                // deeper crystal water toward the middle (the user, 10 Dec: "crystal water that gets deeper the closer
                // you are to the center"): the same water, still waded, darker and slower to go through
                Deeper(t, MidDef, "deep crystal water", "The cesspit's crystal water, deeper here: the sand is further down, the green going blue, and wading it is slow, chest-high work.", new Color(0.36f, 0.78f, 0.80f), 1.5f);
                Deeper(t, DeepDef, "crystal depths", "The deepest of the cesspit's crystal water, over the whirlpool's mouth: dark blue-green and still clear enough to see far down, and only just wadeable.", new Color(0.18f, 0.52f, 0.62f), 2.1f);
            }
            catch (Exception e) { Log.Error("[Open Seas] the cesspit, making crystal water: " + e); }
            CesspitLayers.MakeTerrains();         // the layers' floors (CesspitDive.cs)
        }

        // ---- the caravan's way out to it
        static IEnumerable<Gizmo> CaravanGizmos_Post(IEnumerable<Gizmo> __result, Caravan __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            Command c = null;
            try { c = WadeOut(__instance); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit, the caravan's button: " + e, 81223944); }
            if (c != null) yield return c;
        }

        static Texture2D wadeIcon;
        static Command WadeOut(Caravan caravan)
        {
            if (caravan == null || caravan.Faction != Faction.OfPlayer || caravan.pather == null) return null;
            CesspitWorld w = CesspitWorld.Get;
            if (w == null || !w.Beside(caravan.Tile)) return null;
            CesspitSite site = w.Site();
            if (site == null) return null;
            if (wadeIcon == null) wadeIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/WorldIcon", false) ?? BaseContent.BadTex;
            var cmd = new Command_Action
            {
                defaultLabel = "Wade out to the cesspit",
                defaultDesc = "Walk out into the crystal water of the cesspit, the one place in the world like it. Its map is made if it is not there yet; the caravan comes in from its edge.",
                icon = wadeIcon,
                action = delegate { Enter(caravan, site); }
            };
            if (caravan.pather.Moving) cmd.Disable("The caravan must stop first.");
            return cmd;
        }

        static void Enter(Caravan caravan, CesspitSite site)
        {
            LongEventHandler.QueueLongEvent(delegate
            {
                try
                {
                    Map map = site.HasMap ? site.Map : GetOrGenerateMapUtility.GetOrGenerateMap(site.Tile, site.def);
                    if (map == null) { Messages.Message("The cesspit's map could not be made (see the log).", MessageTypeDefOf.RejectInput, false); return; }
                    CaravanEnterMapUtility.Enter(caravan, map, CaravanEnterMode.Edge, CaravanDropInventoryMode.DoNotDrop, true);
                    CesspitWorld cw = CesspitWorld.Get;
                    if (cw != null && !cw.toldLetter)
                    {
                        cw.toldLetter = true;
                        Find.LetterStack.ReceiveLetter("The cesspit",
                            "The water here is clearer than glass and very still. A ring of white sand goes round it, like the rim of a bowl, broken by a few channels where the water runs in and out, and that is all the land there is.\n\nThings swim in it that swim nowhere else, and down in the middle something turns slowly, a darkness in the clear water, as if the sea had a drain.",
                            LetterDefOf.NeutralEvent, new LookTargets(map.Center, map));
                    }
                }
                catch (Exception e) { Log.Error("[Open Seas] the cesspit, wading out: " + e); }
            }, "GeneratingMapForNewEncounter", false, null);
        }

        // ---- calm: none of Open Seas' own incidents there (the cesspit's own, OS_Pit..., excepted)
        static bool CanFire_Pre(IncidentWorker __instance, IncidentParms parms, ref bool __result)
        {
            try
            {
                Map m = parms == null ? null : parms.target as Map;
                if (m == null || __instance == null || __instance.def == null || !IsPit(m)) return true;
                string n = __instance.def.defName ?? "";
                if (n.StartsWith("OS_") && !n.StartsWith("OS_Pit")) { __result = false; return false; }
            }
            catch { }
            return true;
        }
    }
}
