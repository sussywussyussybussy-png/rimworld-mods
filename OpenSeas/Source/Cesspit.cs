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
            string s = "Crystal water over the whole of it, a few patches of sand at its edges, and something turning slowly under it.";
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
            // the beach: a few small patches of sand, only near the edges
            int patches = Rand.RangeInclusive(5, 8);
            int w = map.Size.x, h = map.Size.z;
            for (int k = 0; k < patches; k++)
            {
                int side = Rand.Range(0, 4);
                int inset = Rand.RangeInclusive(2, 7);
                int along = Rand.Range(10, (side % 2 == 0 ? w : h) - 10);
                IntVec3 c0 = side == 0 ? new IntVec3(along, 0, inset) : side == 1 ? new IntVec3(w - 1 - inset, 0, along)
                    : side == 2 ? new IntVec3(along, 0, h - 1 - inset) : new IntVec3(inset, 0, along);
                float r = Rand.Range(2.2f, 5.2f);
                float squash = Rand.Range(0.6f, 1.5f);
                foreach (IntVec3 c in GenRadial.RadialCellsAround(c0, r * 1.6f, true))
                {
                    if (!c.InBounds(map)) continue;
                    float dx = (c.x - c0.x) / squash, dz = (c.z - c0.z) * squash;
                    float d = Mathf.Sqrt(dx * dx + dz * dz) + Rand.Range(-0.8f, 0.8f);
                    if (d <= r) map.terrainGrid.SetTerrain(c, sand);
                }
            }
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

        // The crystal water's own faint light (the user, 10 Dec: "the shallowest crystal water to give off a very small
        // light value, so that it looks darker and darker inward towards the centre"): unseen glowers on a loose grid,
        // OS_CrystalGlow over the shallows and the dimmer OS_CrystalGlowDim over the deeper band, none over the depths.
        // Laid once, after Deepen; they are saved with the map.
        public static void Light(Map map)
        {
            ThingDef bright = DefDatabase<ThingDef>.GetNamedSilentFail("OS_CrystalGlow"), dim = DefDatabase<ThingDef>.GetNamedSilentFail("OS_CrystalGlowDim");
            if (map == null || bright == null || dim == null) return;
            if (map.listerThings.ThingsOfDef(bright).Count > 0 || map.listerThings.ThingsOfDef(dim).Count > 0) return;
            TerrainDef shallow = DefDatabase<TerrainDef>.GetNamedSilentFail(WaterDef), mid = DefDatabase<TerrainDef>.GetNamedSilentFail(MidDef);
            int n = 0;
            for (int x = 4; x < map.Size.x; x += 9)
                for (int z = 4; z < map.Size.z; z += 9)
                {
                    IntVec3 c = new IntVec3(x + ((z / 9) % 2) * 4, 0, z);       // staggered rows, so there is no plain grid of light
                    if (!c.InBounds(map)) continue;
                    TerrainDef t = map.terrainGrid.TerrainAt(c);
                    ThingDef d = t == shallow ? bright : t == mid ? dim : null;
                    if (d == null) continue;
                    GenSpawn.Spawn(ThingMaker.MakeThing(d), c, map);
                    n++;
                }
            Log.Message("[Open Seas] the cesspit: its crystal water gives off a faint light from " + n + " points, darkening toward the whirlpool.");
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
                PitImagine.Patch(h, notes);     // Bank and Imagine (PitImagine.cs)
                PitDishes.Patch(h, notes); PitLog.Patch(h, notes);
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
                            "The water here is clearer than glass and very still. A few scraps of sand break it at the edges, and that is all the land there is.\n\nThings swim in it that swim nowhere else, and down in the middle something turns slowly, a darkness in the clear water, as if the sea had a drain.",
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
