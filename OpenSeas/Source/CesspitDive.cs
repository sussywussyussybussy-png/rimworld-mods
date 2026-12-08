// DIVING THE CESSPIT
//
// The cesspit's crystal water has its own way down, apart from the sea floor mods' (Diving.cs never offers itself
// here: crystal water is not the sea's). A colonist standing in crystal water on the cesspit's surface has one
// button, "Dive into the cesspit", which takes them (and every selected colonist standing in it) to layer 1. There
// is no choice of where: the cesspit has only its own layers.
//
// A layer is a pocket map made fresh each time it is entered and taken away as soon as no colonist is left in it:
// nothing down there is kept, and what is left behind is lost. Only one layer exists at a time; while the party is
// in it, divers from the surface can join them at layer 1 and nowhere deeper.
//
// "Surface" goes up one layer. Every arrival in a layer starts a minute (at normal speed) before that diver can
// surface again: from layer 1 that is the surface; from deeper (CesspitHole, the next round) the whole party comes
// up into a fresh copy of the layer above, and has to wait out another minute there, and so on. The deeper a diver
// is, the longer the way out.
//
// Each layer has its own map generator, OS_CesspitLayer<N> (Defs/Cesspit.xml), whose pocket map properties give its
// temperature; Layers holds its name and pressure for the rounds that use them.
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.Noise;

namespace OpenSeas
{
    public static class CesspitLayers
    {
        public const int Deepest = 7;

        static readonly string[] names = { "the crystal shallows", "the drowned garden", "the glass forest", "the twilight shelf", "the brine vents", "the pressing dark", "the bone choir", "the mirror floor" };
        static readonly float[] pressures = { 0f, 1f, 2f, 3f, 4f, 6f, 7f, 8f };

        public static string Name(int depth) { return depth >= 0 && depth < names.Length ? names[depth] : "the unbottom"; }
        public static float Pressure(int depth) { return depth >= 0 && depth < pressures.Length ? pressures[depth] : 8f + (depth - 7); }
        public static string Label(int depth) { return "layer " + depth + ", " + Name(depth); }

        public static MapGeneratorDef Generator(int depth)
        {
            return DefDatabase<MapGeneratorDef>.GetNamedSilentFail("OS_CesspitLayer" + depth);
        }

        // Which layer this map is (0 for the surface, -1 if it is not the cesspit).
        public static int DepthOf(Map m)
        {
            if (m == null) return -1;
            if (Cesspit.IsSurface(m)) return 0;
            if (m.generatorDef == null || m.generatorDef.defName == null || !m.generatorDef.defName.StartsWith("OS_CesspitLayer")) return -1;
            int d;
            return int.TryParse(m.generatorDef.defName.Substring("OS_CesspitLayer".Length), out d) ? d : -1;
        }

        // ---- the floor of the layers: the game's own sand, gravel and soil, made over at startup
        public const string Silt = "OS_PitSilt", Shingle = "OS_PitShingle", Weedbed = "OS_PitWeedbed";

        public static void MakeTerrains()
        {
            Clone("Sand", Silt, "pit silt", "The fine pale silt of the cesspit's floor, under more water than anyone can see. It puffs up at a step and takes a long time to settle.", new Color(0.55f, 0.74f, 0.72f));
            Clone("Gravel", Shingle, "pit shingle", "Small round stones on the cesspit's floor, worn smooth by water that never seems to move.", new Color(0.46f, 0.58f, 0.62f));
            Clone("Soil", Weedbed, "weedbed", "Dark soft ground on the cesspit's floor where things grow.", new Color(0.36f, 0.56f, 0.46f));
        }

        static readonly MethodInfo cloner = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);

        static void Clone(string from, string name, string label, string desc, Color color)
        {
            try
            {
                if (DefDatabase<TerrainDef>.GetNamedSilentFail(name) != null) return;
                TerrainDef src = DefDatabase<TerrainDef>.GetNamedSilentFail(from) ?? TerrainDefOf.Soil;
                TerrainDef t = (TerrainDef)cloner.Invoke(src, null);
                t.defName = name;
                t.label = label;
                t.description = desc;
                t.color = color;
                t.generated = true;
                t.shortHash = 0;
                t.modContentPack = null;
                DefDatabase<TerrainDef>.Add(t);
                t.PostLoad();
            }
            catch (Exception e) { Log.Error("[Open Seas] the cesspit, making " + label + ": " + e); }
        }
    }

    // A layer's floor: silt, with shingle and weedbeds in drifts, a rough wall of rock all round, a few boulders, and
    // the middle left open (the hole down, CesspitHole, will stand there).
    public class GenStep_CesspitLayer : GenStep
    {
        public int depth = 1;
        public override int SeedPart { get { return 0x0C35A100 + depth; } }

        public override void Generate(Map map, GenStepParams parms)
        {
            TerrainDef silt = DefDatabase<TerrainDef>.GetNamedSilentFail(CesspitLayers.Silt) ?? TerrainDefOf.Soil;
            TerrainDef shingle = DefDatabase<TerrainDef>.GetNamedSilentFail(CesspitLayers.Shingle) ?? silt;
            TerrainDef weed = DefDatabase<TerrainDef>.GetNamedSilentFail(CesspitLayers.Weedbed) ?? silt;
            ThingDef rock = DefDatabase<ThingDef>.GetNamedSilentFail("Limestone") ?? DefDatabase<ThingDef>.GetNamedSilentFail("Sandstone") ?? DefDatabase<ThingDef>.GetNamedSilentFail("Granite");
            int seed = Rand.Int;
            Perlin drift = new Perlin(0.045, 2.0, 0.5, 4, seed, QualityMode.Medium);
            Perlin rim = new Perlin(0.08, 2.0, 0.5, 3, seed ^ 0x55, QualityMode.Medium);
            IntVec3 mid = map.Center;
            int w = map.Size.x, h = map.Size.z;
            foreach (IntVec3 c in map.AllCells)
            {
                float d = (float)drift.GetValue(c.x, 0, c.z);
                TerrainDef t = d > 0.35f ? weed : d < -0.4f ? shingle : silt;
                map.terrainGrid.SetTerrain(c, t);
                int edge = Mathf.Min(Mathf.Min(c.x, w - 1 - c.x), Mathf.Min(c.z, h - 1 - c.z));
                float wall = 3.5f + (float)rim.GetValue(c.x, 0, c.z) * 4f;
                if (rock != null && edge < wall) GenSpawn.Spawn(rock, c, map);
            }
            // boulders, never near the middle
            if (rock != null)
            {
                int n = Rand.RangeInclusive(5, 9);
                for (int k = 0; k < n; k++)
                {
                    IntVec3 c0 = new IntVec3(Rand.Range(12, w - 12), 0, Rand.Range(12, h - 12));
                    if (c0.InHorDistOf(mid, 14f)) continue;
                    float r = Rand.Range(1.2f, 3.2f);
                    foreach (IntVec3 c in GenRadial.RadialCellsAround(c0, r, true))
                        if (c.InBounds(map) && c.GetEdifice(map) == null && Rand.Chance(0.85f)) GenSpawn.Spawn(rock, c, map);
                }
            }
            // the middle, open and bare
            foreach (IntVec3 c in GenRadial.RadialCellsAround(mid, 5.9f, true))
            {
                if (!c.InBounds(map)) continue;
                Building b = c.GetEdifice(map);
                if (b != null) b.Destroy(DestroyMode.Vanish);
                map.terrainGrid.SetTerrain(c, shingle);
            }
        }
    }

    // Where the party is, saved with the game: the one layer that exists, which layer it is, and when each diver may
    // surface again.
    public class CesspitDive : GameComponent
    {
        public const int SurfaceWait = 3600;        // a minute at normal speed
        public const int LayerSize = 100;

        public Map layer;
        public int depth;
        public bool toldFirst;
        Dictionary<Pawn, int> ready = new Dictionary<Pawn, int>();
        List<Pawn> keys; List<int> vals;

        public CesspitDive(Game g) { }
        public static CesspitDive Get { get { return Current.Game == null ? null : Current.Game.GetComponent<CesspitDive>(); } }

        public override void ExposeData()
        {
            Scribe_References.Look(ref layer, "osPitLayer");
            Scribe_Values.Look(ref depth, "osPitDepth", 0);
            Scribe_Values.Look(ref toldFirst, "osPitToldFirst", false);
            if (Scribe.mode == LoadSaveMode.Saving) ready.RemoveAll(delegate(KeyValuePair<Pawn, int> kv) { return kv.Key == null || kv.Key.Destroyed; });
            Scribe_Collections.Look(ref ready, "osPitReady", LookMode.Reference, LookMode.Value, ref keys, ref vals);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (ready == null) ready = new Dictionary<Pawn, int>();
                ready.RemoveAll(delegate(KeyValuePair<Pawn, int> kv) { return kv.Key == null; });
                if (layer == null) depth = 0;
            }
        }

        public Map Layer
        {
            get
            {
                if (layer != null && !Find.Maps.Contains(layer)) { layer = null; depth = 0; }
                return layer;
            }
        }

        public int WaitLeft(Pawn p)
        {
            int t;
            if (p == null || !ready.TryGetValue(p, out t)) return 0;
            return Mathf.Max(0, t - Find.TickManager.TicksGame);
        }

        public void Arrived(Pawn p) { if (p != null) ready[p] = Find.TickManager.TicksGame + SurfaceWait; }

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % 250 != 93) return;
            try { if (Layer != null && Empty(layer) && Find.CurrentMap != layer) Abandon(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit, letting an empty layer go: " + e, 81223946); }
        }

        public static bool Empty(Map m)
        {
            IReadOnlyList<Pawn> all = m.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p.Faction == Faction.OfPlayer && !p.Dead && p.RaceProps != null && p.RaceProps.Humanlike) return false;
            }
            return true;
        }

        // The layer goes, and everything in it.
        public void Abandon()
        {
            Map m = Layer;
            if (m == null) return;
            layer = null; depth = 0;
            Map surface = CesspitDiving.Surface();
            if (Find.CurrentMap == m && surface != null) Current.Game.CurrentMap = surface;
            int id = m.uniqueID;
            PocketMapUtility.DestroyPocketMap(m);
            Log.Message("[Open Seas] the cesspit: a layer was left empty and is gone (map " + id + ").");
        }
    }

    public static class CesspitDiving
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            MethodInfo giz = AccessTools.Method(typeof(Pawn), "GetGizmos");
            if (giz != null) h.Patch(giz, null, new HarmonyMethod(typeof(CesspitDiving), "Gizmos_Post"));
            else notes.Add("the cesspit: the colonists' buttons were not found, so nobody can dive it");
        }

        public static Map Surface()
        {
            CesspitWorld w = CesspitWorld.Get;
            CesspitSite s = w == null ? null : w.Site();
            return s == null || !s.HasMap ? null : s.Map;
        }

        static bool InCrystal(Pawn p)
        {
            return Diving.Diver(p) && Cesspit.IsSurface(p.Map) && CesspitFish.IsCrystal(p.Position, p.Map);
        }

        static bool Below(Pawn p, CesspitDive d)
        {
            return Diving.Diver(p) && d != null && d.Layer != null && p.Map == d.Layer;
        }

        // ---- where one comes out
        static IntVec3 Scale(IntVec3 c, Map from, Map to)
        {
            float fx = from.Size.x <= 1 ? 0.5f : c.x / (float)(from.Size.x - 1);
            float fz = from.Size.z <= 1 ? 0.5f : c.z / (float)(from.Size.z - 1);
            return new IntVec3(Mathf.RoundToInt(fx * (to.Size.x - 1)), 0, Mathf.RoundToInt(fz * (to.Size.z - 1)));
        }

        static IntVec3 Spot(Map m, IntVec3 want, bool crystal)
        {
            IntVec3 any = IntVec3.Invalid;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(want, 40f, true))
            {
                if (!c.InBounds(m) || !c.Standable(m) || c.GetEdifice(m) != null) continue;
                if (!crystal || CesspitFish.IsCrystal(c, m)) return c;
                if (!any.IsValid) any = c;
            }
            if (any.IsValid) return any;
            IntVec3 r;
            return CellFinder.TryFindRandomCell(m, delegate(IntVec3 c) { return c.Standable(m); }, out r) ? r : IntVec3.Invalid;
        }

        static void Move(Pawn p, Map to, IntVec3 at)
        {
            bool selected = Find.Selector.IsSelected(p);
            Map was = p.Map; Vector3 wasAt = p.DrawPos;
            Decks.StepOnto(p, to, at);
            try { if (Cesspit.IsSurface(was)) FleckMaker.WaterSplash(wasAt, was, 1.6f, 4f); } catch { }
            try { if (Cesspit.IsSurface(to)) FleckMaker.WaterSplash(p.DrawPos, to, 1.6f, 4f); } catch { }
            try { if (p.Position.Fogged(to)) FloodFillerFog.FloodUnfog(p.Position, to); } catch { }
            if (selected) try { CameraJumper.TryJump(p); } catch { }
        }

        static Map Make(int depth, Map surface)
        {
            MapGeneratorDef gen = CesspitLayers.Generator(depth);
            if (gen == null) { Log.Error("[Open Seas] the cesspit: there is no layer " + depth + " (OS_CesspitLayer" + depth + ")."); return null; }
            Map m = PocketMapUtility.GeneratePocketMap(new IntVec3(CesspitDive.LayerSize, 1, CesspitDive.LayerSize), gen, null, surface);
            if (m != null) Log.Message("[Open Seas] the cesspit: made " + CesspitLayers.Label(depth) + " (map " + m.uniqueID + ").");
            return m;
        }

        // ---- the orders
        static void Dive(List<Pawn> pawns)
        {
            CesspitDive d = CesspitDive.Get;
            Map surface = Surface();
            if (d == null || surface == null) return;
            Action go = delegate
            {
                foreach (Pawn p in pawns)
                {
                    if (!InCrystal(p) || d.Layer == null) continue;
                    try
                    {
                        IntVec3 at = Spot(d.layer, Scale(p.Position, p.Map, d.layer), false);
                        if (!at.IsValid) continue;
                        Move(p, d.layer, at);
                        d.Arrived(p);
                    }
                    catch (Exception e) { Log.Error("[Open Seas] diving the cesspit: " + e); }
                }
                if (!d.toldFirst)
                {
                    d.toldFirst = true;
                    Find.LetterStack.ReceiveLetter("The cesspit, " + CesspitLayers.Label(1),
                        "Under the crystal water the cesspit goes on down: a wide floor of pale silt and weed, walled with rock, very quiet, lit from far above.\n\n"
                        + "Nothing down here is kept. When the last of your colonists leaves a layer it is gone, with everything left in it; the next dive finds it made new.\n\n"
                        + "Every time a diver arrives in a layer they need a minute (at normal speed) to get their breath before they can surface again. The deeper they go, the longer the way back up.",
                        LetterDefOf.NeutralEvent, new LookTargets(pawns[0]));
                }
            };
            if (d.Layer != null) { go(); return; }
            LongEventHandler.QueueLongEvent(delegate
            {
                try
                {
                    Map m = Make(1, surface);
                    if (m == null) { Messages.Message("The cesspit's first layer could not be made (see the log).", MessageTypeDefOf.RejectInput, false); return; }
                    d.layer = m; d.depth = 1;
                    go();
                }
                catch (Exception e) { Log.Error("[Open Seas] the cesspit, going down: " + e); }
            }, "Going down into the cesspit", false, null);
        }

        // Up one layer. From layer 1, those chosen come up into the crystal water; from deeper, the whole party comes
        // up together into a new copy of the layer above (the one they leave is gone).
        static void SurfaceUp(List<Pawn> pawns)
        {
            CesspitDive d = CesspitDive.Get;
            Map surface = Surface();
            if (d == null || d.Layer == null || surface == null) return;
            Map from = d.layer;
            if (d.depth <= 1)
            {
                foreach (Pawn p in pawns)
                {
                    if (p.Map != from || d.WaitLeft(p) > 0) continue;
                    try
                    {
                        IntVec3 at = Spot(surface, Scale(p.Position, from, surface), true);
                        if (at.IsValid) Move(p, surface, at);
                    }
                    catch (Exception e) { Log.Error("[Open Seas] surfacing from the cesspit: " + e); }
                }
                if (CesspitDive.Empty(from)) d.Abandon();
                return;
            }
            int up = d.depth - 1;
            var party = new List<Pawn>();
            IReadOnlyList<Pawn> all = from.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++) if (all[i].Faction == Faction.OfPlayer && !all[i].Dead) party.Add(all[i]);
            LongEventHandler.QueueLongEvent(delegate
            {
                try
                {
                    Map m = Make(up, surface);
                    if (m == null) { Messages.Message("The layer above could not be made (see the log).", MessageTypeDefOf.RejectInput, false); return; }
                    foreach (Pawn p in party)
                    {
                        if (!p.Spawned || p.Map != from) continue;
                        IntVec3 at = Spot(m, Scale(p.Position, from, m), false);
                        if (!at.IsValid) continue;
                        Move(p, m, at);
                        d.Arrived(p);
                    }
                    d.layer = m; d.depth = up;
                    if (Find.CurrentMap == from) Current.Game.CurrentMap = m;
                    PocketMapUtility.DestroyPocketMap(from);
                    Messages.Message("Up to " + CesspitLayers.Label(up) + ". The layer below is gone.", MessageTypeDefOf.NeutralEvent, false);
                }
                catch (Exception e) { Log.Error("[Open Seas] the cesspit, coming up a layer: " + e); }
            }, "Coming up through the cesspit", false, null);
        }

        // ---- buttons
        static Texture2D downTex, upTex;
        static Texture2D Icon(bool down)
        {
            if (down) { if (downTex == null) downTex = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/DiveDown", false) ?? BaseContent.BadTex; return downTex; }
            if (upTex == null) upTex = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/DiveUp", false) ?? BaseContent.BadTex;
            return upTex;
        }

        static int lastPress = -1;
        static bool FirstPress()
        {
            if (Time.frameCount == lastPress) return false;
            lastPress = Time.frameCount;
            return true;
        }

        static List<Pawn> Chosen(Pawn pressed, Predicate<Pawn> fits)
        {
            var list = new List<Pawn>();
            try { foreach (Pawn s in Find.Selector.SelectedPawns) if (fits(s) && !list.Contains(s)) list.Add(s); } catch { }
            if (!list.Contains(pressed) && fits(pressed)) list.Add(pressed);
            return list;
        }

        static Command ButtonFor(Pawn p)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null) return null;
            if (Below(p, d))
            {
                int wait = d.WaitLeft(p);
                bool party = d.depth > 1;
                var c = new Command_Action
                {
                    defaultLabel = "Surface",
                    defaultDesc = d.depth <= 1
                        ? "Swim up out of the cesspit into the crystal water above. A layer with nobody left in it is gone for good."
                        : "Swim up to " + CesspitLayers.Label(d.depth - 1) + ". The whole party goes together; this layer is gone behind them, and the one above is made new. They will need another minute there before they can go on up.",
                    icon = Icon(false),
                    action = delegate
                    {
                        if (!FirstPress()) return;
                        SurfaceUp(Chosen(p, delegate(Pawn x) { return Below(x, d); }));
                    }
                };
                if (wait > 0) c.Disable(p.LabelShort + " is still getting their breath: " + Mathf.CeilToInt(wait / 60f) + "s.");
                else if (party)
                    foreach (Pawn o in d.layer.mapPawns.FreeColonistsSpawned)
                        if (d.WaitLeft(o) > 0) { c.Disable(o.LabelShort + " is still getting their breath: " + Mathf.CeilToInt(d.WaitLeft(o) / 60f) + "s. The party comes up together."); break; }
                return c;
            }
            if (!InCrystal(p)) return null;
            var dive = new Command_Action
            {
                defaultLabel = "Dive into the cesspit",
                defaultDesc = "Go down through the crystal water to the cesspit's first layer, " + CesspitLayers.Name(1) + ". Every selected colonist standing in crystal water goes too.\n\nNothing down there is kept: the layer is made new on the way down and is gone once nobody is left in it. A diver needs a minute after arriving before they can surface.",
                icon = Icon(true),
                action = delegate
                {
                    if (!FirstPress()) return;
                    Dive(Chosen(p, InCrystal));
                }
            };
            if (d.Layer != null && d.depth > 1) dive.Disable("The party is down in " + CesspitLayers.Label(d.depth) + ". Nobody can reach them until they come back up to layer 1.");
            return dive;
        }

        static IEnumerable<Gizmo> Gizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            Command c = null;
            try { c = ButtonFor(__instance); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's dive button: " + e, 81223947); }
            if (c != null) yield return c;
        }
    }
}
