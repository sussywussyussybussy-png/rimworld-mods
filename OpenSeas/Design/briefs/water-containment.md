# Brief: containment built ON WATER, vanilla containment devices, and a family of aquatic containment methods

Scope: (1) which water terrains exist in this modded RimWorld 1.7 game and what they afford; (2) how a building can
legally stand on water, be reached, built, powered, roofed and studied there; (3) the vanilla Anomaly containment
devices in full; (4) a shared code kit; (5) thirteen aquatic containment methods ("besides just the vault"); (6) how
to restrict which entity goes in which holder and how our entities refuse dry platforms.

Sources: XML read directly from `Data\Core`, `Data\Odyssey`, `Data\Anomaly` and the workshop mods named below; IL of
`Assembly-CSharp.dll` (game root), `RimWorldWaves.dll` (3831078430\1.7), `Mermaid.dll` (Ocean Overhaul 3837470494\1.7),
`CaptureExpansion.dll` (3787736781), and `Mods\SeafaringFix\Source\Fix.cs`. Everything is VERIFIED from those unless
tagged **UNVERIFIED** or **PROPOSAL**. Nothing was built, no game or workshop file was changed.

Read with `anomaly-entities.md` section 4 (capture, the containment formula, escape): this brief does not repeat it,
it extends it. Class names here match that brief: `OSContain` (static helper), `CompOSContainmentNeeds` (comp on
the ENTITY), `StatPart_OSContainment`; the holder comp it calls `CompProperties_OSContainment` is specified in 4.3.
Namespace for all new code: `OpenSeas.Anomalies` (`Source\Anomalies\Core\Containment\*.cs`). All defs need the
Anomaly DLC: put them in the `Anomaly\` load folder (`<li IfModActive="Ludeon.RimWorld.Anomaly">Anomaly</li>`), e.g.
`Anomaly\Defs\Containment\*.xml`, `Anomaly\Patches\Containment.xml`. C# 5 only. Open Seas uses literal English
strings (no `Translate()` anywhere in `Source\*.cs`), so do the same.

---------------------------------------------------------------------------------------------------------------------

## 0. The findings that decide the design

1. **Deep water has no terrain affordance at all in vanilla** (`WaterDeepBase`: `passability Impassable`,
   `changeable false`, no `<affordances>`). A ThingDef can still be placed there: `GenConstruct.CanBuildOnTerrain`
   returns true at once when `terrainAffordanceNeeded` is null, and `CanPlaceBlueprintAt` never tests whether the
   footprint is walkable. Vanilla precedent: the watermill (`<terrainAffordanceNeeded />` + `PlaceWorker_WatermillGenerator`
   testing `c.GetAffordances(map)` per cell). **Recipe for everything of ours that stands on water:
   `<terrainAffordanceNeeded IsNull="True" />` + one PlaceWorker.** No XML patch, no conflict.
2. **A holder gets containment strength from its own `statBases` with no room at all.**
   `StatWorker_ContainmentStrength.GetValueUnfinalized` = normal stat pipeline (statBases + every
   `ThingComp.GetStatOffset`, x every `GetStatFactor`, facility offsets come through `CompAffectedByFacilities`) **plus**
   the room sum; the room sum is zero when the room touches the map edge (the open sea always does). So an open-water
   holder is "statBases + comp offsets + facilities" and nothing else. Lighting, walls, doors, bioferrite floor and the
   -30 unroofed penalty do not exist for it.
3. **Studying a held entity needs a STANDABLE cell next to the holder** (`WorkGiver_StudyInteract.HasJobOnThing` ->
   `SocialInteractionUtility.TryGetAdjacentInteractionCell`: a cell within square radius 2 of the holder's position, or
   cardinally adjacent, that passes `GenGrid.Standable`; else the job fails with "CannotStandNear"). With RimWorld:
   Waves loaded, **deep water is never standable** (its postfix on `GenGrid.Standable/StandableBy/StandableByAny`), and
   in vanilla it is not even walkable. A holder ringed by deep water can be built, filled, tended and harvested, but
   NOT studied. Fix: the holder lays one cell of gantry terrain beside itself (4.4), or stands in shallow water.
4. **Waves interrupts stationary work in deep water.** `RimWorldWaves.Swimming.SendAshore` (about every 1.5 s) gives a
   Goto job to any undrafted pawn in deep water that is not moving, unless `WavesApi.StaysInWater(pawn)`. Building,
   repairing, refuelling or chaining an entity while treading water is cut off unless we register
   `WavesApi.AddStaysInWater(Func<Pawn,bool>)` (Open Seas already does this by reflection in `Leviathan.cs` and
   `Surfacing.cs`).
5. **Facilities are opt-in from the holder side.** `CompProperties_Facility.ResolveReferences` builds each facility's
   `linkableBuildings` from every ThingDef whose `CompProperties_AffectedByFacilities.linkableFacilities` names it.
   A new holder that lists `ElectricInhibitor`, `ShardInhibitor`, `Electroharvester`, `BioferriteHarvester` accepts
   them with no patch; a new facility works on our holders as soon as our holders list it.
6. **`CompFacility.CanBeActive` and `CompFacility.StatOffsets` are virtual.** A subclass can make a facility depend on
   fuel, a rung bell, the tide, an unbroken line of sight, and can return a NEGATIVE list (a feeder that ran dry).
   That is the whole mechanism behind "different methods of containment": small facility classes, no Harmony.
7. **Terrain changes never destroy a finished building** (`TerrainGrid.DoTerrainChangedEffects` destroys plants, filth,
   and blueprints/frames whose `CanBuildOnTerrain` fails; with a null affordance even those survive). Water under a
   holder can freeze (fresh water: `ThinIce` temp terrain), be drained (moisture pump: `driesTo`), or be bridged over.
   The holder must re-check its own water (every 250 ticks) and treat "no longer wet" as a containment failure.
8. **Items and pawns can only be placed on walkable cells** (`GenPlace.PlaceSpotQualityAt` -> `GenSpawn.CanSpawnAt`
   -> `GenGrid.Walkable`). In vanilla, deep water rejects them: drops and ejected entities jump to the nearest
   walkable cell within radius 12.9, and if there is none the placement fails with a red "Failed to place" error and
   (inferred: `TryDropAll` just returns false) the pawn stays inside a despawned container. With Waves (walkable
   deep water) the entity is simply put in the sea.
   A two-line safety net on `Building_HoldingPlatform.EjectContents` covers the vanilla case (4.6).
9. **Walls cannot be built on water** (walls need Light/Medium/Heavy; shallow water has only `ShallowWater`,
   `WaterproofConduitable`, `Bridgeable`, `Walkable`). A real room over water needs bridge or deck terrain first. In
   this mod list that exists for every depth: Odyssey `HeavyBridge` (shallow / chest-deep), Biomes! Core
   `BMT_PontoonBridge` (any water), Ocean Floor `DP_RigDeck` (deep ocean). So a vanilla platform in a walled room on a
   deck at sea is already possible; our holders must be worth more than that by using the water itself.
10. **Ocean Overhaul exposes "is this cell under water"**: `Mermaid.Api.ReefkinApi.IsCellSubmerged(Map, IntVec3)`
    (flooded rooms and open sea floor of its seabed maps). With it, a flooded seabase room counts as wet for our
    entities, even on a vanilla holding platform. Reflection only.

---------------------------------------------------------------------------------------------------------------------

## 1. Water terrain in play

### 1.1 TerrainAffordanceDefs that matter

| defName | from | meaning |
|---|---|---|
| `Light`, `Medium`, `Heavy` | Core | structures. No water terrain has them. |
| `ShallowWater` | Core | "can be built on with things that are waterproof". Shallow water, marsh, `ThinIce`. No vanilla ThingDef asks for it. |
| `WaterproofConduitable` | Core 1.7 | only `WaterShallowBase` terrains. Needed by `WaterproofConduit`. |
| `Bridgeable` | Core | shallow + chest-deep water, marsh, thin ice. Needed by `BridgeBase` (Bridge, HeavyBridge). |
| `MovingFluid` | Core | river terrains. Read by `PlaceWorker_WatermillGenerator` / `CompPowerPlantWater`. |
| `Walkable` | Core 1.7 | on shallow / chest-deep water and floors; needed by Odyssey `Substructure`. It is not what makes a cell pathable. |
| `Diggable`, `GrowSoil`, `SmoothableStone`, `Substructure` | Core / Odyssey | irrelevant to water. |
| `BMT_DeepWaterBridgeable` | Biomes! Core (active) | patched onto `WaterBase` = ALL water. Needed by `BMT_PontoonBridge` (8 wood + 8 cloth; Light/Medium/Heavy). The same patch file REMOVES `changeable` from `WaterDeepBase`. |
| `BHDWater` | Boathouse Doors (active) | patched onto `WaterBase`. Needed by its doors: a ThingDef placed straight on water. |
| `VMF_DeepWater` | Vehicle Map Framework (active) | added to every TerrainDef with `tags/li="Water"`. Needed by the raft mod's buildable hulls and shipwreck props. |
| `DP_OpenSea` | Ocean Floor (active) | added to `WaterOceanDeep` only. Needed by `DP_RigDeck` (12 steel floor over deep ocean). |
| `AC_RiserDeckSea`, `AC_Seabed` | Ocean Overhaul (active) | its own riser-deck sea terrain and its sea-floor terrains. |

`TerrainDef` predicates (IL): `IsWater` = `HasTag("Water")`, `IsOcean` = `HasTag("Ocean")`, `IsRiver` =
`HasTag("River")`, `IsIce` = `HasTag("Ice")`, `IsFlood` = `HasTag("Flood")`. Tags and affordance lists of a child def
are appended to the parent's (that is why `ThinIce` needs `<affordances Inherit="false">`). `waterBodyType` is the
enum `Verse.WaterBodyType { None, Freshwater, Saltwater, Other }`.

### 1.2 Water TerrainDefs

Tags and affordances below are after inheritance, before mod patches (every def under `WaterBase` additionally gets
`BMT_DeepWaterBridgeable`, `BHDWater`, `VMF_DeepWater` in this mod list).

| defName | source | passability / pathCost | affordances | tags | waterBodyType | notes |
|---|---|---|---|---|---|---|
| `WaterDeep` | Core | Impassable / 300 | none | Water | Freshwater | `changeable false`, `canFreeze false`, `forcePassableByFlyingPawns` |
| `WaterOceanDeep` | Core | Impassable / 300 | none (+`DP_OpenSea`) | Water, Ocean | Saltwater | the open sea of every sea map here |
| `WaterMovingChestDeep` | Core | Standable / 42 | Bridgeable, Walkable, MovingFluid | Water, River | Freshwater | can freeze |
| `WaterShallow` | Core | Standable / 30 | ShallowWater, WaterproofConduitable, Bridgeable, Walkable | Water, WaterFreshShallow, WaterFreshShallowStill | Freshwater | `driesTo Gravel`, can freeze |
| `WaterOceanShallow` | Core | Standable / 30 | same four | Water, Ocean | Saltwater | `driesTo Gravel`, `canFreeze false` |
| `WaterMovingShallow` | Core | Standable / 30 | same four + MovingFluid | Water, River, WaterFreshShallow, WaterFreshShallowMoving | Freshwater | |
| `Marsh` | Core | Standable / 30 | same four | Water, WaterMarshy | Freshwater | `driesTo Soil`. IS water by tag: exclude it by `WaterMarshy` |
| `ToxicWaterDeep`, `ToxicWaterOceanDeep` | Odyssey | Impassable / 400 | none | Water (+Ocean) | Other | `toxicBuildupFactor 3` |
| `ToxicWaterMovingChestDeep` | Odyssey | Standable / 150 | Bridgeable, Walkable, MovingFluid | Water, River | Other | |
| `ToxicWaterShallow`, `ToxicWaterOceanShallow`, `ToxicWaterMovingShallow` | Odyssey | Standable / 100 | shallow four (+MovingFluid) | Water (+Ocean / River) | Other | |
| `HotSpring` | Odyssey | Standable / 100 | shallow four | Water | Other | `heatPerTick`, `canFreeze false` |
| `ShallowFloodwater`, `MarshFlood`, `ToxicFlood`, `SpringFlood` | Odyssey | as parent | as parent | + Flood | as parent | TEMPORARY flood terrain over land. Never accept as "water". |
| `ThinIce` | Odyssey | Standable | Walkable, Bridgeable, ShallowWater | (Ice) | | temp terrain laid over freezable water; `TerrainAt` returns it, `IsWater` false |
| `MVO_WaterDeepPassable`, `MVO_WaterOceanDeepPassable` | Map Vehicles - Ocean Expansion | Standable / 75 | Bridgeable | Water (+Ocean) | Fresh / Salt | NOT on maps in this game: SeafaringFix replaces them by `WaterDeep` / `WaterOceanDeep` in biomes, on `SetTerrain` and on load |
| `MVO_WaterDeepVirtual`, `MVO_WaterOceanDeepVirtual`, `MVO_NoWaterVirtual` | same | Impassable | none | Water | | deck-map filler; `Sea.IsDeckMap` maps: never build there |
| `AC_RiserSea` | Ocean Overhaul | Impassable | AC_RiserDeckSea | Water, Ocean | Saltwater | the sea around its riser deck (a pocket map); `changeable true` |
| `DP_StationPool` | Ocean Floor | default / 14 | Walkable, ShallowWater | Water | | moon pool; does not inherit `WaterBase` |
| `DP_Brine` | Ocean Floor | default / 30 | Bridgeable | none | | a brine pool on the sea floor; NOT tagged Water |
| `AC_*`, `SS_*`, `DP_*` sea-floor terrains | Ocean Overhaul, Strange Seas, Ocean Floor | walkable | Light/Medium/Heavy, `AC_Seabed` | `AC_Seabed` ... | | underwater MAPS: dry-looking terrain that is under water. Use `ReefkinApi.IsCellSubmerged`. |

### 1.3 Who can walk on deep water (three configurations, all must work)

| | path cost of deep water | `GenGrid.Standable` | region type |
|---|---|---|---|
| Vanilla only | 10000 (impassable) | false | `ImpassableFreeAirExchange` |
| + Waves, swimming on (the user's coast and lake maps) | 38 for every non-flying path grid, unless a thing with `passability Impassable` is on the cell (`Patch_PathGrid_CalculatedCostAt`) | **always false** (postfix; true only during an ordered move) | `Fence` (`Patch_RegionTypeUtility_GetExpectedRegionType`); non-player pawns are barred by `Region.Allows` unless hostile with "raiders swim" on, or already in deep water |
| + SeafaringFix `NormalSea` on sea maps (water-covered tile, island mutator, `MVO_MapGeneratorSea`) | 75, `Standable` by transpiled passability | true without Waves; false with Waves | Normal (-> Fence with Waves) |

"Deep" for Waves = `IsWater && def.passability == Impassable` (`Swimming.IsDeep`); `WavesApi.IsDeepWater(TerrainDef)` is
the public form. Use the same test.

### 1.4 Predicates to share (`OSWater`, PROPOSAL, C# 5)

```csharp
public static class OSWater
{
    static MethodInfo reefSubmerged; static bool looked;

    // Water you can see: not bridged, not decked, not frozen over, not a temporary flood.
    public static bool Surface(Map map, IntVec3 c)
    {
        if (map == null || !c.InBounds(map)) return false;
        TerrainDef t = map.terrainGrid.TerrainAt(c);              // temp > foundation > top
        return t != null && t.IsWater && !t.IsFlood && !t.temporary;
    }
    // Natural water regardless of what was laid over it (bridge = foundationGrid, floor = top with water in underGrid).
    public static bool Natural(Map map, IntVec3 c)
    {
        if (map == null || !c.InBounds(map)) return false;
        TerrainDef t = map.terrainGrid.BaseTerrainAt(c);          // under ?? top; ignores foundation and temp
        return t != null && t.IsWater && !t.IsFlood;
    }
    public static bool Deep(TerrainDef t)   { return t != null && t.IsWater && t.passability == Traversability.Impassable; }
    public static bool Marsh(TerrainDef t)  { return t != null && t.HasTag("WaterMarshy"); }
    public static bool Salt(TerrainDef t)   { return t != null && (t.IsOcean || t.waterBodyType == WaterBodyType.Saltwater); }
    public static bool Moving(TerrainDef t) { return t != null && (t.IsRiver || (t.affordances != null && t.affordances.Contains(TerrainAffordanceDefOf.MovingFluid))); }
    public static bool Frozen(Map map, IntVec3 c) { TerrainDef t = map.terrainGrid.TempTerrainAt(c); return t != null && t.IsIce; }

    // Ocean Overhaul: flooded room / open sea floor of a seabed map. False when the mod is absent.
    public static bool SubmergedByMod(Map map, IntVec3 c)
    {
        if (!looked) { looked = true; reefSubmerged = AccessTools.Method(AccessTools.TypeByName("Mermaid.Api.ReefkinApi"), "IsCellSubmerged"); }
        if (reefSubmerged == null) return false;
        try { return (bool)reefSubmerged.Invoke(null, new object[] { map, c }); } catch { return false; }
    }
    public static bool Wet(Map map, IntVec3 c) { return Surface(map, c) || SubmergedByMod(map, c); }

    // "Depth": cells to the nearest cell whose NATURAL terrain is not water. Bridges, decks, our gantry and ice do not
    // count as land (Open Seas' SwellField.DistanceToLand DOES count them: do not use it for containment depth).
    public static int Depth(Map map, IntVec3 c, int cap)
    {
        int n = GenRadial.NumCellsInRadius(cap);
        for (int i = 0; i < n; i++)
        {
            IntVec3 x = c + GenRadial.RadialPattern[i];
            if (!x.InBounds(map)) continue;                       // off-map counts as sea
            if (!Natural(map, x)) return Mathf.FloorToInt(GenRadial.RadialPatternRadii[i]);
        }
        return cap;
    }
}
```
Call `Depth` rarely (on spawn and every 2500 ticks; cap 12 = about 530 cells). On As Above, So Below II maps add
`Bands.BandOf(map, x) == Bands.BandOf(map, c)` to the loop so another level is not mistaken for land or sea.
`Sea.IsSeaWater(c, map)` (existing) = `WaterOceanDeep` / `WaterOceanShallow` / `MVO_Water*` for "must be the sea".

---------------------------------------------------------------------------------------------------------------------

## 2. Putting a building on water

### 2.1 What the placement code checks (`GenConstruct.CanPlaceBlueprintAt_NewTemp`, in order)

1. every footprint cell in bounds, not in the no-build edge (`GenGrid.InNoBuildEdgeArea` -> `CloseToEdge(c, map,
   10)`, skipped for pocket maps and by one planet-layer test), not fogged;
2. no identical thing / blueprint;
3. `InteractionCellStandable` (only looks at THINGS on the interaction cell, not at terrain) and
   `NotBlockingAnyInteractionCells`;
4. terrain rules for TerrainDefs (foundation exists, "TerrainIsAlready", unremovable terrain, smoothing);
5. **`CanBuildOnTerrain(entDef, center, map, rot, thingToIgnore, stuff)`**: for a TerrainDef, false if the current
   terrain has `changeable false` (vanilla deep water; Biomes! Core removes that flag); then
   `need = ThingUtility.GetTerrainAffordanceNeed(entDef, stuff)`; **`need == null` -> true**; else every cell's
   `GetAffordances` must contain it (plus the same check against blueprints/frames of terrain on the cell);
6. monument marker, things in the way (`CanPlaceBlueprintOver`, "SpaceAlreadyOccupied");
7. every `PlaceWorker.AllowsPlacing(checkingDef, loc, rot, map, thingToIgnore, thing)`.

Three legal ways onto water, with precedents:

| Way | Covers | Precedent | Verdict |
|---|---|---|---|
| `<terrainAffordanceNeeded>Bridgeable</terrainAffordanceNeeded>` | shallow + chest-deep water, marsh, thin ice | 21 buildings of "[MUS] FishingDecorative" (active) | XML only, but no deep water and it accepts marsh and ice |
| a custom affordance patched onto `WaterBase` | all water | `BHDWater` (Boathouse Doors), `BMT_DeepWaterBridgeable`, `VMF_DeepWater` | needed for TERRAIN defs (a catwalk); for buildings it buys only the stock "terrain cannot support" text |
| **null affordance + PlaceWorker** | anything the worker says | vanilla watermill; Ocean Overhaul `AC_AirBlowerTwin` (`IsNull="True"` + PlaceWorkers) | **use this for every holder and facility** |

`<terrainAffordanceNeeded IsNull="True" />` overrides an inherited value (BuildingBase gives `Light`,
HoldingPlatformBase `Medium`); the vanilla wall lamps do exactly that.

### 2.2 The PlaceWorker (PROPOSAL)

One worker for all water-site defs, driven by a `DefModExtension`:

```csharp
public class WaterSiteExtension : DefModExtension
{
    public bool shallow = true;        // standable water allowed under the footprint
    public bool deep = true;           // impassable-def water allowed
    public bool marsh = false;
    public bool saltOnly = false;      // OSWater.Salt
    public bool movingOnly = false;    // rivers
    public int minDeepCells = 0;       // of the footprint
    public int minDepth = 0;           // OSWater.Depth at the centre
    public bool landHalf = false;      // watermill style: the cells behind the centre row must be Light-affordance land
    public IntVec3 gantryOffset = IntVec3.Invalid;   // 4.4; rotated with the building
    public bool acceptSubmergedByMod = true;         // Ocean Overhaul flooded rooms count as water
}

public class PlaceWorker_OSWater : PlaceWorker
{
    public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map,
                                                   Thing thingToIgnore = null, Thing thing = null)
    {
        ThingDef td = checkingDef as ThingDef;
        if (td != null && td.entityDefToBuild != null) checkingDef = td.entityDefToBuild;   // blueprint / frame defs copy placeWorkers
        WaterSiteExtension ext = checkingDef.GetModExtension<WaterSiteExtension>();
        if (ext == null) return true;
        int deepCells = 0;
        foreach (IntVec3 c in GenAdj.OccupiedRect(loc, rot, checkingDef.Size))
        {
            if (!c.InBounds(map)) return false;
            TerrainDef t = map.terrainGrid.TerrainAt(c);
            bool wet = OSWater.Surface(map, c);
            if (!wet && ext.acceptSubmergedByMod && OSWater.SubmergedByMod(map, c)) { continue; }
            if (!wet) return new AcceptanceReport("Must stand in open water (not on a bridge, deck, ice or flood).");
            if (OSWater.Marsh(t) && !ext.marsh) return new AcceptanceReport("Marsh will not hold it.");
            if (ext.saltOnly && !OSWater.Salt(t)) return new AcceptanceReport("Must stand in the sea.");
            if (ext.movingOnly && !OSWater.Moving(t)) return new AcceptanceReport("Must stand in moving water.");
            bool d = OSWater.Deep(t);
            if (d) deepCells++;
            if (d && !ext.deep) return new AcceptanceReport("The water is too deep here.");
            if (!d && !ext.shallow) return new AcceptanceReport("The water is too shallow here.");
        }
        if (deepCells < ext.minDeepCells) return new AcceptanceReport("Needs deeper water.");
        if (ext.minDepth > 0 && OSWater.Depth(map, loc, ext.minDepth) < ext.minDepth) return new AcceptanceReport("Too close to land.");
        if (ext.gantryOffset.IsValid)
        {
            IntVec3 g = loc + ext.gantryOffset.RotatedBy(rot);
            if (!g.InBounds(map) || g.GetEdifice(map) != null) return new AcceptanceReport("Its gantry cell is blocked.");
        }
        return true;
    }
    // Optional: override DrawGhost(ThingDef def, IntVec3 center, Rot4 rot, Color ghostCol, Thing thing = null) to
    // outline the gantry cell (GenDraw.DrawFieldEdges) and, for depth-rated holders, print the depth.
}
```
`AcceptanceReport` converts implicitly from `bool`, `string` and `TaggedString` and has a `(string reasonText)` ctor.
PlaceWorkers are re-run by nothing after construction: the finished building must watch its own water (4.3).

### 2.3 Reaching and building it

- Blueprint: placeable anywhere the rules allow, including unreachable deep water.
- Frame: `ThingDefGenerator_Buildings.NewFrameDef_Thing` copies the def's passability but never leaves it
  Impassable (it becomes PassThroughOnly, pathCost 14), so a frame does not block swimmers, and under Waves the cell
  stays walkable (Waves keeps a deep cell impassable only when a thing with `passability Impassable` stands on it).
- Resources are carried INTO the frame (its own container), never dropped on the water.
- `GenConstruct.CanConstruct` needs `RCellFinder.TryFindGoodAdjacentSpotToTouch` (a good destination adjacent, or as
  fallback ANY adjacent cell that is `WalkableBy(pawn)` and reachable) and `CanReach(target, PathEndMode.Touch)`.
  Result: vanilla only -> the footprint must touch a walkable cell (shore, shallow water, bridge); with Waves or on
  SeafaringFix sea maps -> anywhere a swimmer can get to.
- Under Waves the worker is sent ashore while working from a deep cell (finding 4). Register once:

```csharp
MethodInfo stays = AccessTools.Method(AccessTools.TypeByName("RimWorldWaves.WavesApi"), "AddStaysInWater");
if (stays != null) { Func<Pawn, bool> f = OSContain.WorksAtWaterSite; stays.Invoke(null, new object[] { f }); }

public static bool WorksAtWaterSite(Pawn p)      // cheap, no side effects (Waves calls it every 1.5 s per idle swimmer)
{
    Job j = p.CurJob; if (j == null) return false;
    return IsWaterSite(j.targetA.Thing) || IsWaterSite(j.targetB.Thing) || IsWaterSite(j.targetC.Thing);
}
static bool IsWaterSite(Thing t)
{
    if (t == null) return false;
    BuildableDef d = t.def.entityDefToBuild ?? t.def;             // blueprint / frame -> the real def
    return d.HasModExtension<WaterSiteExtension>();
}
```
  The swimmer still loses rest and may chill (Waves "cold and exhaustion"): building far out is a real cost.
- Capture and transfer need only WALKABLE cells: `JobDriver_CarryToEntityHolder` = `GotoThing(takee, OnCell)`,
  `StartCarryThing`, `GotoThing(holder, ClosestTouch)` (also inside `ChainTakeeToPlatformToils`);
  `WorkGiver_TakeEntityToHoldingPlatform` = `CanReserveAndReach(x, PathEndMode.ClosestTouch, Danger.Deadly)` for both
  the entity and the holder; `JobDriver_ExtractBioferrite` = `GotoThing(.., ClosestTouch)`. Tending and execution
  were not dumped (**UNVERIFIED**, expected Touch). Only STUDY needs a standable cell (2.4).

### 2.4 Standing room: the gantry (PROPOSAL, three options)

A. **Built-in gantry cell (recommended).** The holder's `WaterSiteExtension.gantryOffset` names one cell just outside
   its footprint. On spawn the holder lays `OS_Gantry` there, on despawn it takes it back:
```csharp
// Building_OSHolder.SpawnSetup, after base.SpawnSetup:
IntVec3 g = GantryCell;                                           // Position + ext.gantryOffset.RotatedBy(Rotation)
if (g.IsValid && g.InBounds(map) && OSWater.Surface(map, g) && map.terrainGrid.FoundationAt(g) == null)
    map.terrainGrid.SetTerrain(g, OSDefs.Gantry);                 // isFoundation -> SetFoundation; water stays in topGrid
// DeSpawn, before base.DeSpawn:
if (g.IsValid && Map.terrainGrid.FoundationAt(g) == OSDefs.Gantry) Map.terrainGrid.RemoveFoundation(g, false);
```
```xml
<TerrainDef ParentName="BridgeBase">
  <defName>OS_Gantry</defName>
  <label>warden's gantry</label>
  <description>A grated step bolted to a holding structure, just above the water.</description>
  <texturePath>Terrain/Surfaces/GenericFloorTile</texturePath>
  <color>(0.42, 0.44, 0.43)</color>
  <designationCategory IsNull="True" />          <!-- not player-buildable; BridgeBase sets Structure -->
  <affordances><li>Light</li></affordances>
  <statBases><WorkToBuild>0</WorkToBuild></statBases>
</TerrainDef>
```
   `TerrainGrid.SetTerrain` routes `isFoundation` defs to `SetFoundation`, which performs no `changeable` or
   affordance test (those live in GenConstruct), keeps the water in `topGrid` (so `terrainGrid.WaterAt(g)` stays
   true) and logs an error only if the cell has an under-terrain. `TerrainAt(g)` then returns the gantry: standable,
   not "deep" for Waves. One standable cell within the 5x5 square around a 3x3 holder satisfies the study rule.
   The colonist still has to GET there: by swimming (Waves) or over a bridge the player builds to the gantry. On a
   vanilla-only game that means "build it where a bridge can reach".
   Side effect to accept: Open Seas' `SwellField.DistanceToLand` treats the gantry as shore (swell layer fades near
   it; whirlpools and surfacing keep their distance). **UNVERIFIED**: `BridgeBase` has `autoRebuildable true`; a
   non-designator terrain should not create rebuild blueprints, check once in game.
B. **Player-built catwalk terrain** `OS_Catwalk` (BridgeBase child, `designationCategory Structure`, 6 wood). Terrain
   placement needs an affordance, so patch one onto all water and (for deep water without Biomes! Core) drop the
   `changeable` flag, exactly as Biomes! Core does:
```xml
<Operation Class="PatchOperationSequence"><success>Always</success><operations>
  <li Class="PatchOperationTest"><xpath>Defs/TerrainDef[@Name="WaterBase"]/affordances</xpath><success>Invert</success></li>
  <li Class="PatchOperationAdd"><xpath>Defs/TerrainDef[@Name="WaterBase"]</xpath><value><affordances /></value></li>
</operations></Operation>
<Operation Class="PatchOperationAdd">
  <xpath>Defs/TerrainDef[@Name="WaterBase"]/affordances</xpath><value><li>OS_Water</li></value>
</Operation>
<Operation Class="PatchOperationRemove"><success>Always</success>
  <xpath>Defs/TerrainDef[@Name="WaterDeepBase"]/changeable</xpath>
</Operation>
```
   Optional; in the user's game pontoon bridges and rig deck already do this job.
C. **Study from the water** (Harmony postfix on `SocialInteractionUtility.TryGetAdjacentInteractionCell(Pawn pawn,
   Thing entityThing, bool forced, out IntVec3 cell)`: when it failed and `entityThing` is one of our holders, return
   an adjacent `WalkableBy(pawn)` reachable cell). Works with finding 4's hook, costs the warden rest and warmth.
   Keep as a fallback; A is cleaner.

### 2.5 When the terrain changes under a finished holder

| Event | What the game does | What our holder sees |
|---|---|---|
| Fresh water freezes (Odyssey) | `SetTempTerrain(ThinIce)`; building untouched | `OSWater.Surface` false, `OSWater.Frozen` true: "ice-locked" (good for cold-keepers, breach for things that must move) |
| Moisture pump / drying (`driesTo`), terraforming mods | `SetTerrain(Gravel/Soil)`; building untouched | not wet: dry-out clock starts. Only shallow water and marsh have `driesTo`. |
| Someone bridges or decks the cell | foundation / floor over the water; building untouched (a blueprint over our footprint is refused: space occupied) | adjacent cells only: affects `Depth` not at all (natural terrain), affects swells |
| Bridge / catwalk under a FACILITY collapses | `destroyBuildingsOnDestroyed`: buildings on that cell die | facility unlinks; holder strength drops |
| Flood recedes | temp terrain removed | we never accepted flood water |
| Blueprint / frame of ours when terrain changes | destroyed only if `CanBuildOnTerrain` fails: never, with a null affordance | half-built vaults can end up on gravel: re-run the PlaceWorker test in `Building_OSHolder.SpawnSetup` and refund if it fails |

### 2.6 Items, leavings, ejected pawns, hazards

- Dropped things: placed only on `Walkable` cells within radius 12.9 of the drop point. Vanilla deep water: never
  in the water (nearest shore instead, or a "Failed to place" error far out). Waves / SeafaringFix: they land in the
  water, where water terrain triples deterioration (`extraDeteriorationFactor 3`), Waves' drift and Open Seas'
  `ItemDrift` carry them (possibly off the map) and an ordinary whirlpool's eye destroys 30 %.
- Leavings of a destroyed water building follow the same rule: set `<leaveResourcesWhenKilled>false</leaveResourcesWhenKilled>`
  on cheap water structures, or accept flotsam.
- `<filthLeaving>` rubble is refused by water (`filthAcceptanceMask None`): harmless.
- A structure in the sea takes Open Seas tsunami damage at full energy (60..160 per hit, x0.45 for full-fill
  buildings); swells batter vessels moored against it; a hull parked over cells makes them impassable for swimmers
  (`HullBlocks`). Tie breach conditions to these (5.x "failure").
- Vehicles: **UNVERIFIED** how Vehicle Framework boats treat a PassThroughOnly building in open water (its own path
  grid). Assume they may ram or route around; do not rely on either.

### 2.7 Roofs, rooms, "outdoors"

- A room is whatever impassable edifices enclose; water itself is neither indoors nor outdoors.
  `Room.PsychologicallyOutdoors` = at least 300 unroofed cells, or touching the map edge with at least half unroofed.
- `Thing.GetRoom(RegionType.Set_All)` (what the stat worker uses) = the room of the district at the holder's position.
  On open water that room touches the map edge -> every room-derived term is 0 (finding 2).
- Walls need Light / Medium / Heavy terrain: build them on HeavyBridge / pontoon / rig deck, never on water. If the
  player rings our holder with decked walls and a door, the vanilla room terms apply normally, on top of our own
  strength. That is allowed and is the natural late-game upgrade; nothing to code.
- Roofs: `WorkGiver_BuildRoof` needs the cell reachable and either `Standable` or carrying an edifice to touch, plus
  `RoofCollapseUtility.WithinRangeOfRoofHolder`. Over open deep water (not standable) roofs cannot be built except on
  cells with an edifice. Do not make any design depend on player-built roofs over water; "darkness" is a state of the
  holder (5.11). If true darkness is wanted cheaply: `<holdsRoof>true</holdsRoof>` on the holder and
  `map.roofGrid.SetRoof(c, RoofDefOf.RoofConstructed)` for its own cells on spawn (removed on despawn): roofed cells
  get no sky glow, so `map.glowGrid.GroundGlowAt` reads dark. **UNVERIFIED** in game.
- `Building_HoldingPlatform` implements `IRoofCollapseAlert` (only forwards to the held pawn).

### 2.8 Power over water

- `PowerConduit` needs `Light`; `WaterproofConduit` needs `WaterproofConduitable` = shallow water / marsh only.
  Nothing in vanilla or in the active sea mods carries power across deep water except on bridge / deck terrain.
- A powered building needs no conduit under it: `PowerConnectionMaker.BestTransmitterForConnector` connects it to the
  nearest transmitter within a 6-cell square (`CellRect.SingleCell(pos).ExpandedBy(6)`), if the transmitter's def has
  `building.allowWireConnection`. So a holder or facility within 6 cells of a conduit on the shore / gantry bridge
  works.
- PROPOSAL for far-out sites: `OS_SeaCable` = `<ThingDef ParentName="PowerConduit">` with
  `<terrainAffordanceNeeded IsNull="True" />`, `<placeWorkers><li>OpenSeas.Anomalies.PlaceWorker_OSWater</li></placeWorkers>`,
  a `WaterSiteExtension`, higher cost (steel 4 + bioferrite 1 per cell), tsunami-fragile. `PlaceWorker_Conduit` (only
  forbids conduit on conduit) is inherited. Laying it is swimming work (finding 4 applies).

---------------------------------------------------------------------------------------------------------------------

## 3. Vanilla containment devices

### 3.1 Holders

`HoldingPlatformBase` (abstract, `ParentName="FurnitureBase"` -> minifiable, category BuildingsMisc):
`thingClass Building_HoldingPlatform`, `containedPawnsSelectable`, `passability PassThroughOnly`, `pathCost 30`,
`fillPercent 0.4`, `rotatable false`, `drawerType RealtimeOnly`, `tickerType Normal`, `terrainAffordanceNeeded Medium`,
`size (3,3)`, `canOverlapZones false`, `minMonolithLevel 1`, `designationCategory Anomaly`, `uiOrder 100`,
`inspectorTabs: ITab_Entity`, `building/buildingTags: Anomaly`, statBase `MeditationFocusStrength 0`, comps:
`CompProperties_AffectedByFacilities` (Electroharvester, ElectricInhibitor, ShardInhibitor, BioferriteHarvester),
`CompProperties_MeditationFocus` (Void, `FocusStrengthOffset_OccupiedHoldingPlatform` 0.16),
`CompProperties_AttachPoints` (CableConnection0..3 at (0,0,0); PlatformRestraint0..3 at (+-1.32, 0, +-1.3)).

| def | cost | differences |
|---|---|---|
| `HoldingSpot` | free, `WorkToBuild 0`, `useHitPoints false`, not minifiable | `passability Standable`, `fillPercent 0`, affordance `Light`, `CompProperties_EntityHolderPlatform{containmentFactor 0.7, rope textures}` |
| `HoldingPlatform` | 40 steel, 500 HP, research `EntityContainment` (Basic, 10 knowledge, needs Electricity) | `CompProperties_EntityHolderPlatform{containmentFactor 1 (default), chain textures, entityLungeSoundHi/Low}` |

`Building_HoldingPlatform` behaviour that a subclass inherits (IL):
- `SpawnSetup`: destroys itself unless `ModLister.CheckAnomaly`; `Find.StudyManager.UpdateStudiableCache(this, map)`;
  sets `Find.Anomaly.hasBuiltHoldingPlatform`.
- `DeSpawn`: `EjectContents()` unless being moved on a gravship.
- `EjectContents()` (public, not virtual): `GetComp<CompEntityHolderPlatform>().Props` (the comp MUST exist), resets
  the pawn's animation, `CompHoldingPlatformTarget.Notify_ReleasedFromPlatform()`,
  `innerContainer.TryDropAll(Position, Map, ThingPlaceMode.Near)`.
- `Tick`: rebuilds the chain mapping; while occupied with an attached, powered electroharvester:
  `Rand.MTBEventOccurs(2 days)` -> ElectricalBurn on the pawn (`Damage` range); `MTB 100 ticks` -> `UpdateAnimation`
  (lunge, sounds from the holder comp props); dev escape timer; `heldPawnStartTick`.
- `DrawAt`: `ThingWithComps.DrawAt`, then chains (`DrawChains`, `tilingChainTexPath`, fastener textures) when occupied,
  else `ChainsUntetheredGraphic` = `GraphicDatabase.Get(untetheredGraphicTexPath, Cutout, def.graphicData.drawSize)`.
  **A subclass cannot skip this by calling a grand-base method: give every holder real texture paths** (the vanilla
  ones exist, or our own "idle water" overlay), or prefix-patch. Capture Expansion's `Building_RestraintPlatform`
  (active mod, subclass of `Building_HoldingPlatform`, holder comps without textures) proves subclassing works.
- `DynamicDrawPhaseAt`: draws the held pawn through its own renderer at `DrawPos + PawnDrawOffset`, facing South. To
  make a captive look submerged, draw a water-surface quad ABOVE it from a comp's `PostDraw` (altitude
  `AltitudeLayer.PawnState` or higher) rather than fighting this method.
- `GetInspectString`: base (comps of the HOLDER), "Holding: X (requires strength N)" in red when unsafe,
  `CompStudiable.GetInspectStringExtraFor(pawn)`, and the held pawn's `CompHoldingPlatformTarget.CompInspectStringExtra()`.
  **Other comps of the held pawn are not shown** (this settles the UNVERIFIED note in anomaly-entities.md 4.7c):
  put condition text in the HOLDER comp's `CompInspectStringExtra`.
- `ITab_Entity.IsVisible`: `SelThing is Building_HoldingPlatform` with a `HeldPawn` (or a pawn `IsOnHoldingPlatform`).
  It shows "Containment strength: N" with `StatWorker.GetExplanationFull` as tooltip (comp explanations appear there
  through `GetStatsExplanation`), the escape interval with the `InitiateEscapeMtbDays` breakdown, study listings,
  medicine, and the mode radio buttons. Works unchanged for any subclass.

### 3.2 Facilities: the link rules (IL of `CompAffectedByFacilities` / `CompFacility`)

A facility F links to a holder H when all hold:
- F's def is in H's `linkableFacilities` (finding 5);
- `CompFacility.CanLink()` (virtual, default true);
- distance: `Vector3.Distance(TrueCenter(F), TrueCenter(H)) <= maxDistance`, and `>= minDistance` when
  `minDistance > 0` (skipped for the `mustBePlacedAdjacent*` flags);
- `mustBePlacedAdjacent`: rects adjacent 8-way or overlapping;
- `mustBePlacedFacingThingLinear`: `!ContainmentUtility.IsLinearBuildingBlocked(Fdef, pos, rot, map, thingToIgnore)`
  (the "front cell" `GetLinearBuildingFrontCell` = `pos + IntVec3.South.RotatedBy(rot) * (size.z - 1)` holds no
  edifice other than the ignored thing) AND one of `ContainmentUtility.GetInhibitorAffectedCells(Fdef, pos, rot, map)`
  lies inside H's rect. The beam runs outward along `South.RotatedBy(rot)` from the front of the facility, one cell
  per step for `i = minDistance .. < maxDistance`, and stops at the first cell that holds an edifice (that cell is
  still yielded). So the beam must reach the holder before any other edifice; the holder must be an edifice (default
  for buildings) or simply lie on the line;
- `requiresLOS` (default true): line of sight between the rects;
- `maxSimultaneous` (default 1) per facility def per holder: the nearest / best ones win (`IsBetter`).
Activity: `CompAffectedByFacilities.GetStatOffset(stat)` = sum over linked facilities with
`CompFacility.CanBeActive` (virtual; base: false only when the parent has a `CompPowerTrader` that is off) of
`CompFacility.StatOffsets` (virtual; base = `Props.statOffsets`). Linear facilities re-check their blockage every
120 ticks (`CompFacility.CompTick`), so they need `tickerType Normal`. Links are rebuilt on spawn / despawn of either
side and on LOS-blocker changes. `CompFacility` raises `OnLinkAdded` / `OnLinkRemoved` (`Action<CompFacility, Thing>`).

| device | size, cost, research | facility props | effect on `ContainmentStrength` | other |
|---|---|---|---|---|
| `ElectricInhibitor` | 1x2, 25 steel + 2 components, `EntityContainment` | `maxSimultaneous 6`, `maxDistance 4`, `minDistance 1`, `mustBePlacedFacingThingLinear` | **+10 each** while powered (70 W, flickable, breakdownable) | `PlaceWorker_ElectricInhibitor` (draws the beam; rejects "InhibitorSpaceOccupied"), `defaultPlacingRot East`, affordance Light |
| `ShardInhibitor` | 1x1, 15 steel + 1 Shard, `EntityContainment` | `maxSimultaneous 1`, `maxDistance 5.9`, `requiresLOS false` | **+20**, unpowered, "does not stack" | `PlaceWorker_ShowFacilitiesConnections` + `PlaceWorker_ShowFacilitiesRange` |
| `Electroharvester` | 2x1, 50 steel + 25 bioferrite + 1 component | `compClass CompFacilityInactiveWhenElectricityDisabled`, `maxDistance 5.1` | **-25** | `CompPowerPlantElectroharvester` (up to 2000 W by body size); burns the entity (MTB 2 days); `changePerDayElectroharvester` activity; halves study knowledge |
| `BioferriteHarvester` | 1x2, 50 steel + 1 component, `BioferriteHarvesting` | `maxDistance 5.1` | **-15** | 100 W; `Building_BioferriteHarvester`; cables via `CompCableConnection` to the holder's `CableConnection0..3` attach points |
| `BioferritePlate` (terrain) | 4 bioferrite per cell | n/a | terrain statBase **15**, averaged over the ROOM's unfilled cells; indoor rooms only | useless on open water |
| `SecurityDoor` | 2x1, 50 plasteel + 2 components, 800 HP, 50 W | n/a (a door) | door term = average door HP / 5 -> **160** for one intact security door; 0 if any door of the room is held or forced open | `Building_MultiTileDoor`, needs Heavy terrain and walls either side |

All four facilities need `Light` terrain: on water they stand on a bridge, deck or pontoon next to our holder, or we
ship water-standing variants (5.x). Holders that accept the harvesters MUST carry `CompProperties_AttachPoints` with
`CableConnection0..3` (`CompCableConnection` looks them up).

### 3.3 Strength, for calibration

(Formula, escape and study curves: anomaly-entities.md 4.5 / 4.6. Re-verified here: `GetValueUnfinalized` =
`base.GetValueUnfinalized + CalculateValues(req).Sum`; room from `GetRoom(RegionType.Set_All)`;
`containmentFactor` multiplies ONLY the room sum; `ShouldShowFor` = def has a `CompEntityHolder` comp or a non-zero
`ContainmentStrength` stat base.)

- Room terms: walls `WallContainmentStrengthFromHPCurve(avg wall HP)` (0 -> 0, 1000 -> 100, 10000 -> 150); doors
  avg HP / 5; light up to 10; floor average; -10 % compounding per other holder in the room; -30 if not fully roofed.
  A plain stone cell with one ordinary door lands around 80..120; with a security door 200+.
- Vanilla minimums: sightstealer 30, gorehulk / noctol 60, chimera 70, revenant 80, devourer 90, metalhorror 110.
- Escape interval x `curve(strength - minimum)`: below minimum x0.05, equal x1, +100 x3, +200 x8.
- Cold: only for entities whose `CompProperties_HoldingPlatformTarget.getsColdContainmentBonus` is true:
  escape interval x `ColdEscapeFactorCurve(pawn.AmbientTemperature)` ((-30 C, 1.5), (0 C, 1.0)). On open water the
  ambient temperature is the outdoor temperature: an arctic sea gives the bonus for free, nothing else can.
- PROPOSED scale for ours: entity minimums Basic 25..45, Advanced 50..85, Ultimate 90..130. Holder bases and facility
  offsets in section 5 are sized so that a Basic thing is safe in a weir with one helper, an Ultimate thing needs the
  vault at depth plus two or three methods kept alive at once.

### 3.4 XML: an abstract base for aquatic holders that accept the same facilities

Do NOT inherit `HoldingPlatformBase`: comps of a child are appended, so a second `CompProperties_AffectedByFacilities`
(to add our facilities) would duplicate the comp; and FurnitureBase makes it minifiable. Copy what matters:

```xml
<ThingDef Name="OS_AquaticHolderBase" ParentName="BuildingBase" Abstract="True">
  <thingClass>OpenSeas.Anomalies.Building_OSHolder</thingClass>     <!-- : Building_HoldingPlatform -->
  <containedPawnsSelectable>true</containedPawnsSelectable>
  <passability>PassThroughOnly</passability>
  <pathCost>60</pathCost>
  <fillPercent>0.4</fillPercent>
  <rotatable>false</rotatable>
  <drawerType>RealtimeOnly</drawerType>
  <tickerType>Normal</tickerType>
  <terrainAffordanceNeeded IsNull="True" />
  <canOverlapZones>false</canOverlapZones>
  <size>(3,3)</size>
  <defaultPlacingRot>North</defaultPlacingRot>
  <minMonolithLevel>1</minMonolithLevel>
  <designationCategory>Anomaly</designationCategory>
  <uiOrder>120</uiOrder>
  <leaveResourcesWhenKilled>false</leaveResourcesWhenKilled>
  <placeWorkers>
    <li>OpenSeas.Anomalies.PlaceWorker_OSWater</li>
    <li>PlaceWorker_ShowFacilitiesConnections</li>
  </placeWorkers>
  <inspectorTabs><li>ITab_Entity</li></inspectorTabs>
  <building>
    <buildingTags><li>Anomaly</li></buildingTags>
    <ai_chillDestination>false</ai_chillDestination>
  </building>
  <statBases><MeditationFocusStrength>0</MeditationFocusStrength></statBases>
  <comps>
    <li Class="CompProperties_AffectedByFacilities">
      <linkableFacilities>
        <li>Electroharvester</li>
        <li>ElectricInhibitor</li>
        <li>ShardInhibitor</li>
        <li>BioferriteHarvester</li>
        <li>OS_DrownedBell</li>          <!-- ours: every facility of section 5 -->
        <li>OS_ShardKeel</li>
        <li>OS_LullEmitter</li>
        <li>OS_ChumFeeder</li>
        <li>OS_BaffleBuoy</li>
        <li>OS_AnchorBlock</li>
        <li>OS_ChillCoil</li>
        <li>OS_WardLamp</li>
        <li>OS_DrownedMirror</li>
        <li>OS_BellWinch</li>
      </linkableFacilities>
    </li>
    <li Class="CompProperties_MeditationFocus">
      <statDef>MeditationFocusStrength</statDef>
      <focusTypes><li>Void</li></focusTypes>
      <offsets><li Class="FocusStrengthOffset_OccupiedHoldingPlatform"><offset>0.16</offset></li></offsets>
    </li>
    <li Class="CompProperties_AttachPoints">
      <points>
        <li><offset>(0, 0, 0)</offset><type>CableConnection0</type></li>
        <li><offset>(0, 0, 0)</offset><type>CableConnection1</type></li>
        <li><offset>(0, 0, 0)</offset><type>CableConnection2</type></li>
        <li><offset>(0, 0, 0)</offset><type>CableConnection3</type></li>
        <li><offset>(-1.32, 0, 1.3)</offset><type>PlatformRestraint0</type></li>
        <li><offset>(1.32, 0, 1.3)</offset><type>PlatformRestraint1</type></li>
        <li><offset>(1.32, 0, -1.3)</offset><type>PlatformRestraint2</type></li>
        <li><offset>(-1.32, 0, -1.3)</offset><type>PlatformRestraint3</type></li>
      </points>
    </li>
  </comps>
</ThingDef>
```
Each concrete holder adds: `graphicData`, costs, research, `statBases/ContainmentStrength` (its OWN strength),
`CompProperties_EntityHolderPlatform` (with the four texture paths), `OpenSeas.Anomalies.CompProperties_OSContainment`,
and a `WaterSiteExtension`. A def named in `linkableFacilities` must exist or the game logs a cross-reference error:
keep the list in step with the facilities actually shipped.

To let the VANILLA platforms use a facility of ours (decide per facility; the feeder and the bell make sense, the
anchor does not):
```xml
<Operation Class="PatchOperationAdd">
  <xpath>Defs/ThingDef[@Name="HoldingPlatformBase"]/comps/li[@Class="CompProperties_AffectedByFacilities"]/linkableFacilities</xpath>
  <value><li>OS_DrownedBell</li><li>OS_ChumFeeder</li></value>
</Operation>
```

### 3.5 How a holder carries its own strength (three layers, all without touching the stat worker)

| Layer | How | Shown in the stat explanation | Use for |
|---|---|---|---|
| Fixed | `<statBases><ContainmentStrength>60</ContainmentStrength></statBases>` | as base value | "what the structure is worth" |
| Dynamic, this holder | holder comp overrides `GetStatOffset(StatDef)`, `GetStatFactor(StatDef)`, `GetStatsExplanation(StatDef, StringBuilder, string)` | yes, if `GetStatsExplanation` writes lines | depth, tide, power, hull damage, shutters, reaction of the held entity to linked facilities |
| Any holder, incl. vanilla | `StatPart_OSContainment` appended to `StatDefOf.ContainmentStrength.parts` at startup (anomaly-entities.md 4.7b) | via `ExplanationPart` | "aquatic thing on a dry platform: -50" |

The stat is read through `CompEntityHolder.ContainmentStrength` = `GetStatValue(ContainmentStrength, true, 15)`: a
15-tick cache, so dynamic terms may be recomputed cheaply every 250 ticks and cached in the comp. `minValue 0`.
`GetStatFactor` multiplies the base part (statBases + all offsets incl. facilities), not the room sum.

---------------------------------------------------------------------------------------------------------------------

## 4. Shared code kit (PROPOSAL; skeletons, C# 5)

### 4.1 Data on defs

```csharp
// On every aquatic HOLDER def (as CompProperties so that it ticks and saves state).
public class CompProperties_OSContainment : CompProperties
{
    public List<string> tags = new List<string>();   // what kind of keeping this is: "Submerged", "Brine", "Tidal", "Depth", "Moored", "Tank" ...
    public bool needsWaterUnderneath = true;         // false for the land tank
    public bool aquaticOnly = true;                  // refuses entities without CompOSContainmentNeeds
    public float depthBonusPerCell = 0f; public int depthCap = 12;
    public float unpoweredOffset = 0f;               // e.g. -25 when it has a CompPowerTrader that is off
    public float stormOffsetPerIntensity = 0f;       // x max(0, SwellField.Intensity(map) - 1)
    public float tideAmplitude = 0f;                 // +- strength with OSTide.Level(map)
    public SimpleCurve strengthFactorFromHealth;     // x = HitPoints / MaxHitPoints
    public bool hasShutters = false;
    public CompProperties_OSContainment() { compClass = typeof(CompOSContainment); }
}

// On every aquatic ENTITY race def.
public class CompProperties_OSContainmentNeeds : CompProperties
{
    public List<string> acceptHolderTags;            // any of; null = any wet holder
    public float dryGraceHours = 6f;                 // out of water this long -> dryOutcome
    public DryOutcome dryOutcome = DryOutcome.Escape;// Escape, Die, Dormant, Rampage
    public List<ContainmentNeed> needs;              // each: kind (Dark, Light, Silence, Fed, Cold, Depth, Salt, MovingWater, Alone, Watched, Bell ...),
                                                     //       threshold, escapeFactorWhenUnmet (0.05..0.9), strengthOffsetWhenMet
    public List<FacilityReaction> reactions;         // facility ThingDef -> extra strength offset (negative = it hates the lull emitter)
    public CompProperties_OSContainmentNeeds() { compClass = typeof(CompOSContainmentNeeds); }
}
```

### 4.2 `Building_OSHolder : Building_HoldingPlatform`

Overrides only `SpawnSetup` (gantry; re-check site), `DeSpawn` (gantry), `GetGizmos` (shutters, raise / lower, dev
tools), `Tick` (nothing heavy). Do not override `DrawAt` / `DynamicDrawPhaseAt` (3.1). `ExposeData`: call base; our
state lives in the comp.

### 4.3 `CompOSContainment` (the holder comp)

```csharp
public class CompOSContainment : ThingComp
{
    public bool shuttered; public int level; public float fill = 1f;      // saved in PostExposeData
    int wetCells, cells, depth; bool powered = true; float cached;        // refreshed every 250 ticks
    public CompProperties_OSContainment Props { get { return (CompProperties_OSContainment)props; } }
    public Building_HoldingPlatform Platform { get { return parent as Building_HoldingPlatform; } }

    public bool WetNow                                                    // THE test used by OSContain.IsWet
    {
        get { return !Props.needsWaterUnderneath ? fill >= 0.5f : (cells > 0 && wetCells == cells && !TideExposed); }
    }
    public override void CompTick() { if (parent.IsHashIntervalTick(250)) Refresh(); }
    void Refresh()
    {
        Map map = parent.Map; cells = 0; wetCells = 0;
        foreach (IntVec3 c in parent.OccupiedRect()) { cells++; if (OSWater.Wet(map, c)) wetCells++; }
        if (parent.IsHashIntervalTick(2500) || depth == 0) depth = OSWater.Depth(map, parent.Position, Props.depthCap);
        CompPowerTrader p = parent.TryGetComp<CompPowerTrader>(); powered = p == null || p.PowerOn;
        cached = Compute();
    }
    float Compute()
    {
        float v = 0f;
        v += Props.depthBonusPerCell * Mathf.Min(depth, Props.depthCap);
        if (!powered) v += Props.unpoweredOffset;
        if (Props.tideAmplitude != 0f) v += Props.tideAmplitude * OSTide.Level(parent.Map);
        if (Props.stormOffsetPerIntensity != 0f) v += Props.stormOffsetPerIntensity * Mathf.Max(0f, SwellField.Intensity(parent.Map) - 1f);
        Pawn held = Platform == null ? null : Platform.HeldPawn;
        if (held != null) v += OSContain.EntityTerms(this, held);        // needs met, facility reactions
        return v;
    }
    public override float GetStatOffset(StatDef stat) { return stat == StatDefOf.ContainmentStrength ? cached : 0f; }
    public override float GetStatFactor(StatDef stat)
    {
        if (stat != StatDefOf.ContainmentStrength || Props.strengthFactorFromHealth == null) return 1f;
        return Props.strengthFactorFromHealth.Evaluate((float)parent.HitPoints / parent.MaxHitPoints);
    }
    public override void GetStatsExplanation(StatDef stat, StringBuilder sb, string whitespace = "") { /* one line per non-zero term */ }
    public override string CompInspectStringExtra() { /* "Submerged 9/9 - depth 7 - tide falling - shutters closed"; unmet needs of the captive in red */ return null; }
}
```
`SwellField.Intensity(map)` is existing Open Seas code (about 0.5 fair weather, 3.5 hurricane, 0 off sea maps).
`OSTide` is new and purely logical (no terrain change; the game has no tides):
```csharp
public static class OSTide                                               // -1 low .. +1 high; 31000 ticks = 12.4 h
{
    public static float Level(Map map)
    {
        float t = Find.TickManager.TicksAbs;
        float spring = 0.7f + 0.3f * Mathf.Cos(t / (60000f * 14.75f) * 2f * Mathf.PI);       // spring / neap
        return Mathf.Sin((t / 31000f + (map.Tile.GetHashCode() & 255) / 255f) * 2f * Mathf.PI) * spring;
    }
}
```
(`map.Tile` is a `PlanetTile` struct in 1.7; any stable per-map phase will do, e.g. `map.uniqueID`.)

### 4.4 Facility classes (all tiny)

```csharp
public class CompFacility_OSFueled : CompFacility                         // chum feeder, bell fed with bioferrite
{
    public override bool CanBeActive
    {
        get { if (!base.CanBeActive) return false; CompRefuelable r = parent.TryGetComp<CompRefuelable>(); return r == null || r.HasFuel; }
    }
}
public class CompFacility_OSRung : CompFacility                           // drowned bell: active while its CompInteractable is Active
{
    public override bool CanBeActive
    {
        get { CompInteractable i = parent.TryGetComp<CompInteractable>(); return base.CanBeActive && i != null && i.Active; }
    }
}
public class CompFacility_OSTwoFaced : CompFacility                       // feeder: +N stocked, -M empty ("it knows the schedule")
{
    static List<StatModifier> empty;
    public override bool CanBeActive { get { return true; } }
    public override List<StatModifier> StatOffsets
    {
        get
        {
            CompRefuelable r = parent.TryGetComp<CompRefuelable>();
            if (r == null || r.HasFuel) return Props.statOffsets;
            if (empty == null) { empty = new List<StatModifier>(); StatModifier m = new StatModifier(); m.stat = StatDefOf.ContainmentStrength; m.value = -20f; empty.Add(m); }
            return empty;
        }
    }
}
```
`StatOffsets` is the same list for every linked holder; a per-ENTITY reaction to a facility is added on the holder
side (`OSContain.EntityTerms` walks `parent.GetComp<CompAffectedByFacilities>().LinkedFacilitiesListForReading`,
checks `IsFacilityActive(f)` and applies `CompProperties_OSContainmentNeeds.reactions`).
A water-standing facility def = `ParentName="BuildingBase"`, `<terrainAffordanceNeeded IsNull="True" />`,
`PlaceWorker_OSWater` + `PlaceWorker_ShowFacilitiesConnections` (+ `PlaceWorker_ShowFacilitiesRange`), a
`WaterSiteExtension`, `CompProperties_Facility` with `<compClass>` when needed and
`<statOffsets><ContainmentStrength>N</ContainmentStrength></statOffsets>`.

### 4.5 Harmony patch list (id `local.openseas.anomalies`; each in its own try/catch)

| # | Target | Kind | Purpose |
|---|---|---|---|
| 1 | `Verse.ContainmentUtility.InitiateEscapeMtbDays(Pawn pawn, StringBuilder sb)` | postfix (`ref float __result`) | unmet needs, "out of water" x0.05; lines appended to `sb` appear in ITab_Entity (anomaly-entities.md 4.7c) |
| 2 | `RimWorld.CompHoldingPlatformTarget.Notify_HeldOnPlatform(ThingOwner newOwner)` | postfix | start / stop the dry clock; reject a wrong holder that slipped through the UI (6.2) |
| 3 | `RimWorld.Building_HoldingPlatform.EjectContents()` | postfix | safety net: anything still in `innerContainer` is spawned by force (4.6) |
| 4 | `StudyUtility+<>c__DisplayClass0_0.<TargetHoldingPlatformForEntity>g__ValidateTarget|0`, `FloatMenuOptionProvider_CaptureEntity+<>c__DisplayClass9_0.<GetOptionsFor>b__0`, `FloatMenuOptionProvider_TransferEntity+<>c__DisplayClass9_0.<GetOptionsFor>b__0`, `FloatMenuOptionProvider_CarryingPawn.CaptureEntity`, `JobDriver_CarryToEntityHolder.<MakeNewToils>b__8_0` | postfix / prefix | UI filter "this holder does not take that entity" (anomaly-entities.md 4.7a; names re-verified in this build) |
| 5 | `RimWorldWaves.WavesApi.AddStaysInWater` | reflection call, not a patch | finding 4 |
| 6 | `RimWorld.SocialInteractionUtility.TryGetAdjacentInteractionCell` | postfix, OPTIONAL | 2.4 C |
| 7 | `RimWorld.CompStudiable.CurrentlyStudiable()` | postfix, OPTIONAL | "cannot be studied while lowered / shuttered" (5.4, 5.11) |
| - | `StatDefOf.ContainmentStrength.parts.Add(new StatPart_OSContainment())` | startup, no patch | 3.5 layer 3 |

Capture Expansion (active) patches `CompHoldingPlatformTarget.CanBeCaptured / CanStudy / CompTick /
Notify_HeldOnPlatform / CompGetGizmosExtra`, `FloatMenuOptionProvider_CaptureEntity.GetOptionsFor`,
`Building_HoldingPlatform.GetFloatMenuOptions / GetInspectTabs / TargetPawnAttachPoints`, `ITab_Entity.IsVisible`.
None of ours collides (ours are postfixes on other methods or on closures), but its restraint chairs are
`Building_HoldingPlatform` too: `OSContain.CanHold` must treat them as dry platforms.

### 4.6 Eject safety net

```csharp
// postfix on Building_HoldingPlatform.EjectContents: vanilla deep water has no walkable cell to drop onto.
static void Eject_Post(Building_HoldingPlatform __instance)
{
    ThingOwner o = __instance.GetDirectlyHeldThings();
    if (o == null || o.Count == 0 || !__instance.Spawned) return;
    for (int i = o.Count - 1; i >= 0; i--)
    {
        Thing t = o[i]; o.Remove(t);
        GenSpawn.Spawn(t, __instance.Position, __instance.Map);          // Spawn does not test walkability
    }
}
```
`DeSpawn` calls `EjectContents` before `base.DeSpawn`, so the holder is still spawned there. The aquatic entity's own
movement in deep water (water path cost, Waves "at home in water", Open Seas `Surfacing`) is the entity brief's
business; under Waves a non-player pawn that is already IN deep water is not barred from it.

---------------------------------------------------------------------------------------------------------------------

## 5. The family: thirteen aquatic containment methods (PROPOSALS)

Kinds: **H** = holder (a `Building_OSHolder` def), **F** = facility (links to holders), **C** = condition handled by
the holder comp, **I** = item-scale, not a platform. Strengths are starting points on the 3.3 scale. Every holder
uses `OS_AquaticHolderBase`; every water-standing piece uses `PlaceWorker_OSWater`.

### 5.1 Tidal weir (H, Basic, neolithic)

- What: a 3x3 pen of stakes and weighted net in the shallows. The cheap first answer, like the vanilla holding spot.
- Site: all cells SHALLOW sea water (`shallow true, deep false, saltOnly true`). Shallow water is standable: no
  gantry, no swimming, buildable and studiable in every configuration.
- Numbers: 60 wood + 30 cloth, `WorkToBuild 1800`, 120 HP, no research (or a 5-knowledge Basic project),
  `ContainmentStrength 25`, `tideAmplitude 12`, `stormOffsetPerIntensity -6`,
  `CompProperties_EntityHolderPlatform{containmentFactor 0.7, rope textures}`; tags `Tidal`, `Submerged`.
- Failure: at spring low tide (`OSTide.Level < -0.8`) the pen stands dry: `WetNow` false for about two hours, the
  captive's dry clock runs. Storm swell tears at it (HP loss per storm hour; needs repair). A moisture pump or any
  drying turns the site to gravel for good. Nets rot: -1 HP per day.
- Hooks: letter "the tide is going out" two hours ahead when occupied; sanity drain on whoever watches the thing
  flop in the mud.

### 5.2 Waterlocked vault (H, the flagship, industrial)

- What: a flooded steel caisson, 3x3, sunk into open water; a sluice keeps the water inside it "locked" (still,
  dark, a hand colder than the sea). Holds aquatic anomalies only.
- Site: all nine cells water, any depth, no marsh; `gantryOffset (0,0,-2)`.
```xml
<ThingDef ParentName="OS_AquaticHolderBase">
  <defName>OS_WaterlockedVault</defName>
  <label>waterlocked vault</label>
  <description>A flooded holding cell sunk into open water. The sea itself is the wall: the deeper it stands and the tighter its sluice, the less the thing inside can gather itself. It holds only what lives in water.</description>
  <graphicData><texPath>OpenSeas/Anomalies/Containment/Vault</texPath><graphicClass>Graphic_Single</graphicClass><drawSize>(3.4,3.4)</drawSize></graphicData>
  <statBases>
    <MaxHitPoints>1200</MaxHitPoints><WorkToBuild>14000</WorkToBuild><Flammability>0</Flammability>
    <ContainmentStrength>60</ContainmentStrength>
  </statBases>
  <costList><Steel>180</Steel><ComponentIndustrial>4</ComponentIndustrial></costList>
  <constructionSkillPrerequisite>6</constructionSkillPrerequisite>
  <researchPrerequisites><li>OS_Waterlocking</li></researchPrerequisites>   <!-- Anomaly tab, Basic, knowledgeCost 12, prerequisite EntityContainment -->
  <comps>
    <li Class="CompProperties_EntityHolderPlatform">
      <untetheredGraphicTexPath>OpenSeas/Anomalies/Containment/Vault_Idle</untetheredGraphicTexPath>
      <tilingChainTexPath>Things/Building/HoldingPlatform/HoldingPlatform_EntityChain_StrongOutline</tilingChainTexPath>
      <baseChainFastenerTexPath>Things/Building/HoldingPlatform/HoldingPlatform_ChainFastener</baseChainFastenerTexPath>
      <targetChainFastenerTexPath>Things/Building/HoldingPlatform/HoldingPlatform_ChainFastener_StrongOutline</targetChainFastenerTexPath>
      <entityLungeSoundHi>EntityChainHigh</entityLungeSoundHi>
      <entityLungeSoundLow>EntityChainLow</entityLungeSoundLow>
    </li>
    <li Class="CompProperties_Power"><compClass>CompPowerTrader</compClass><basePowerConsumption>80</basePowerConsumption></li>
    <li Class="CompProperties_Flickable" />
    <li Class="OpenSeas.Anomalies.CompProperties_OSContainment">
      <tags><li>Submerged</li><li>Vault</li></tags>
      <depthBonusPerCell>2</depthBonusPerCell><depthCap>12</depthCap>     <!-- up to +24 far from land -->
      <unpoweredOffset>-25</unpoweredOffset>                             <!-- sluice open: the sea moves through it -->
      <stormOffsetPerIntensity>-5</stormOffsetPerIntensity>
      <hasShutters>true</hasShutters>
      <strengthFactorFromHealth><points><li>(0.3, 0.4)</li><li>(0.7, 1)</li></points></strengthFactorFromHealth>
    </li>
  </comps>
  <modExtensions>
    <li Class="OpenSeas.Anomalies.WaterSiteExtension"><gantryOffset>(0,0,-2)</gantryOffset></li>
  </modExtensions>
</ThingDef>
```
- Range: 60 at the beach, 84 twelve cells out; vanilla inhibitors on a pontoon beside it add +10 each, ours more.
- Failure: power cut (-25, usually straight under the minimum = escapes 20 times as often); storms; tsunami damage
  (below 30 % HP the factor is 0.4); fresh-water vaults ice over; destroyed = the captive is simply in the sea.
- This is the one holder that should accept every aquatic entity tag unless an entity says otherwise.

### 5.3 Brine tank, on land (H, industrial; the indoor option)

- What: a 3x3 glass-and-steel tank in a normal room, fed by a pump. The only wet holder that gets the vanilla ROOM
  terms (walls, security door, light, bioferrite plate, electric inhibitors), so it reaches the highest numbers.
- Site: ordinary `Medium` terrain (no PlaceWorker_OSWater); `needsWaterUnderneath false`; base `ContainmentStrength 15`;
  450 W pump (`CompPowerTrader`), 150 steel + 6 components + 40 bioferrite (the glass), Advanced research.
- State: `fill` 0..1 in the comp. Powered: +1 per 4 hours up to 1 IF a water source is in reach (any natural water
  cell within 12 cells of the tank, re-checked every 2500 ticks: "intake hose"; UI line "no intake" otherwise).
  Unpowered: -1 per 3 hours. `WetNow` = `fill >= 0.5`. Tags `Tank`, `Brine`.
- Failure: THE outage method. A solar flare, a breakdown, a cut conduit: ninety minutes later the thing is thrashing
  in a puddle inside your base, behind your own security door. The tank loses HP whenever the captive lunges while
  `fill < 1`; at 0 HP it floods the room (filth) and ejects.
- Extras: a salt-keeping entity needs "brine" = the tank also burns a fuel (`CompProperties_Refuelable`, e.g. our
  `OS_BrineSalt` item or Ocean Overhaul's salt if present); cold-keepers want the room below 0 C (vanilla coolers).

### 5.4 Plumb cell: the suspended diving-bell cage (H + F, industrial; strength from depth)

- What: a cage lowered on a chain into deep water. The deeper it hangs, the stronger it holds and the less anyone can
  get at it.
- Pieces: holder `OS_PlumbCell` (3x3, `deep true, shallow false, minDeepCells 9, minDepth 4`, base 30, no gantry) and
  facility `OS_BellWinch` (1x2, stands on LAND / bridge / gantry terrain = normal `Light` affordance,
  `mustBePlacedFacingThingLinear`, `maxDistance 4`, 150 W while moving, offset 0: it is a requirement, not a bonus).
- State: comp `level` 0..3, changed by gizmos "Lower" / "Raise" (one step per 2 game hours, only while the winch is
  linked and powered). Strength offset = 20 x level, each level needing `depth >= 4 x level`. At level > 0 the
  captive cannot be studied, tended or harvested (patch 7 returns false; job fail reason "It hangs too deep").
- Loop: lower it to keep it, raise it to learn from it. Every study session is a window at base strength.
- Failure: winch unpowered or destroyed while lowered = stuck down there (safe but useless), or stuck UP in a storm.
  Chain HP: tsunami, the Devil Whale and the captive's own pulling (MTB scaled by how far below minimum the strength
  is) wear it; a parted chain = the entity is gone WITH the cage, no corpse, no letter beyond "the chain is slack".

### 5.5 Mooring and anchor chains of bioferrite (H + F, bioferrite age; no cell at all)

- What: the thing is not caged, it is tethered in open water. A 1x1 mooring post holds it; up to four anchor blocks
  on the sea bed around it take the strain.
- Pieces: holder `OS_MooringPost` (size (1,1), any water, base 10, tags `Moored`, `Submerged`; adjust the four
  `PlatformRestraint` attach offsets to about +-0.45) and facility `OS_AnchorBlock` (1x1, any water, 25 bioferrite +
  20 steel, 150 HP, `maxSimultaneous 4`, `maxDistance 5.9`, `minDistance 2`, `requiresLOS false`, **+18 each**).
  The vanilla chain drawing (`DrawChains`) already runs from the holder's restraint points to the pawn; draw the long
  chains to the anchors from the post's comp `PostDraw` (the `CompCableConnection` technique).
- A 1x1 holder is studied from any standable cell within 2 cells: one gantry cell or a pontoon end is enough.
- Failure: each lunge (`MTB 100 ticks` animation hook) has a chance to deal 5..15 damage to a random linked anchor;
  an anchor at 0 HP unlinks: 82 -> 64 -> 46 ... Repair means swimming out to each block. The cheapest way to hold
  something strong, and the one that fails a link at a time, audibly (chain sounds per snap).

### 5.6 Drowned bell and shard-keel ward (F, ritual)

- `OS_DrownedBell`: 1x1, on water or on the shore (no `WaterSiteExtension` restriction beyond "edifice-free"), 60
  steel + 20 bioferrite. `CompProperties_Interactable` (`ticksToActivate 600`, `activeTicks 60000`, `cooldownTicks 0`,
  `activateTexPath`, `jobString "toll the drowned bell"`) + `CompProperties_Facility{compClass CompFacility_OSRung,
  maxSimultaneous 1, maxDistance 9.9, requiresLOS false, ContainmentStrength +25}`. Someone must toll it once a day.
  Tolling costs the toller sanity (VAE Insanity brief 6.D) and is heard: things with `reactions` to the bell may be
  soothed or called.
- Failure: a missed day. The bell falls silent at an hour the player did not choose (first toll + 24 h): at 3 a.m.
  every holder in range loses 25 at once. Optional cruelty: the first toll after a lapse is an immediate escape roll
  for bell-keeping entities ("it had been counting").
- `OS_ShardKeel`: the permanent version, a twin of the vanilla shard inhibitor that may stand in water: 15 steel +
  1 Shard, `maxSimultaneous 1`, `maxDistance 5.9`, `requiresLOS false`, +20. No upkeep, costs a Shard per site.
- "Salt circle": on LAND around a brine tank it can simply be a TerrainDef with
  `<statBases><ContainmentStrength>10</ContainmentStrength></statBases>` (counts in the room floor average, indoor
  rooms only, vanilla code). On water there is no floor term: use the bell.

### 5.7 Lull emitter (F, industrial, powered sound)

- `OS_LullEmitter`: 2x2 on water or on deck, 250 W, 80 steel + 3 components + 10 bioferrite, base
  `CompFacility`, `maxSimultaneous 1`, `maxDistance 7.9`, `requiresLOS false`, **+20**.
- Side effects: `CompProperties_CauseHediff_AoE` style drowsiness / sanity seep on humans within 6 cells; sea life in
  range leaves (hook into `Surfacing`), so fishing zones near it empty.
- Per entity: `reactions` make it +20 for most, 0 for the deaf, and -30 for the one that answers. The player learns
  which by study notes, or the hard way.
- Failure: power. Being a sedative, its loss is felt double: add a 6-hour "waking" penalty of -10 after it switches
  off (comp remembers `lastActiveTick`).

### 5.8 Chum feeder (F, neolithic to industrial)

- `OS_ChumFeeder`: 1x1 trough on water or shore, 40 wood; `CompProperties_Refuelable` (`fuelFilter` categories
  `MeatRaw` (Odyssey `Fish` is its child) and corpses if wanted, `fuelCapacity 30`, `fuelConsumptionRate` set so one
  load lasts about three days, scaled in code by the captive's `BodySize`), `CompProperties_Facility{compClass
  CompFacility_OSTwoFaced, maxSimultaneous 1, maxDistance 3.9, +15}`.
- Fed = placid (+15). Empty = -20: a thing that was being fed is worse than one that never was.
- Failure: logistics and winter. Also bait: while stocked, Open Seas `Surfacing` may bring predators within reach of
  the wardens, and a `Fed`-need entity that is given the WRONG meat (human) can be a design lever of its own.
- Sensible on vanilla platforms too (3.4 patch).

### 5.9 Baffle buoys: hydrophone silence (F, cheap, passive)

- `OS_BaffleBuoy`: 1x1 on water, 20 steel + 10 cloth, no power, `maxSimultaneous 4`, `maxDistance 4.9`, **+6 each**.
- Their real job is the `Silence` need: `OSContain` scores "noise" at a holder every 250 ticks, with no patch:
  powered generators and turrets within 12 cells (`listerBuildings`), flying `Projectile` things within 12 cells at
  the sample tick (gunfire), more than three colonists within 6 cells, thunderstorm weather,
  `SwellField.Intensity > 2`; minus 1 per linked baffle. A noisy sample keeps the need unmet for the next 2500 ticks.
  Unmet `Silence` multiplies the escape interval by the need's `escapeFactorWhenUnmet`.
- They also damp what the captive SAYS: an entity that taunts gets its sanity aura radius cut by 1 cell per baffle
  (the aura lives in the entity brief; expose `OSContain.BaffleCount(holder)`).
- Failure: a raid. Gunfire next to the pen wakes what the pen was built to keep asleep.

### 5.10 Chill coil / cold seep (F, industrial; uses the vanilla cold rule)

- Vanilla already has the mechanic: set `getsColdContainmentBonus` on the entity's
  `CompProperties_HoldingPlatformTarget` and it holds up to 1.5x longer at -30 C ambient. On open water ambient =
  outdoor temperature, which nothing can change.
- `OS_ChillCoil`: 1x2 on water beside the holder (`mustBePlacedAdjacent`), 400 W, offset 0. While active the holder
  comp reports an effective water temperature of `min(outdoor, -20)`; patch 1 multiplies the escape interval by
  `ColdEscapeFactorCurve(effective) / ColdEscapeFactorCurve(outdoor)` for entities with a `Cold` need, and ice rims
  the holder (overlay). Study yields less through ice (x0.7 knowledge via the existing strength-independent hook in
  our comp, or leave it out).
- Conflict by design: a `MovingWater` or `Warm` entity in a neighbouring holder within the coil's 2-cell cold halo is
  penalised. Failure: heat wave + outage.

### 5.11 Shutters, the dark well, and the ward lamp (C + F; light as a rule, inverted and not)

- Dark: `hasShutters` holders get a gizmo. Closed = the captive is in darkness whatever the sky does
  (`OSContain.GlowAt(holder)` = `shuttered ? 0 : map.glowGrid.GroundGlowAt(holder.Position)`), and it cannot be
  studied (patch 7). A `Dark` need is met below 0.3. So a dark-keeper is studied by opening the lid at night, with
  every lamp within 8 cells switched off. Vanilla's "+light" rule never applies on open water, so this is an
  inversion the player can discover.
- Light: `OS_WardLamp`, a flood lamp on a buoy (1x1 on water, 120 W, `CompProperties_Glower` radius 8, facility
  +15, `maxSimultaneous 2`, `maxDistance 6.9`). A `Light` need is met at glow >= 0.5. "A power cut is the breach":
  at night an outage drops the bonus AND un-meets the need in the same tick.
- Conflict by design: a ward lamp within 8 cells of an OPEN dark-keeper's holder un-meets its need. Two anomalies
  with opposite needs cannot share a dock.

### 5.12 Drowned mirror (F, strange)

- `OS_DrownedMirror`: 1x1, a mirror laid face up under a hand of water (shallow or deep), 30 silver + 10 bioferrite,
  30 HP. Facility with `mustBePlacedFacingThingLinear`, `maxDistance 5`, `minDistance 1`, `maxSimultaneous 1`,
  **+25**, `tickerType Normal`. It must keep the holder "in view": the vanilla linear rule already breaks the link
  when an edifice stands in the front cell; add in a `CompFacility` subclass: `CanBeActive` false while any PAWN
  stands on a beam cell (someone walked between the thing and its reflection) and while the mirror is "silvered over"
  (a `CompInteractable` "wipe the mirror" every 3 days).
- For an entity with a `Watched` need this is the only thing that meets it without a colonist standing guard; for an
  entity with `reactions` -40 to the mirror it is the worst mistake available.
- Failure: fragile (a stray shot, a swell above tier 2), and whoever wipes it sees what it has been showing
  (sanity). Breaking it while a `Watched` entity is held = `Escape(true)` directly.

### 5.13 Sunk reliquary (I, for object-anomalies; not a holding platform)

- For things that are items (a log book, a bell, a jar): `Building_HoldingPlatform` holds PAWNS (`HeldPawn`; an item
  with `heldPawnKind` is turned into a pawn on arrival), so an object that must stay an object needs its own keeper:
  a 1x1 weighted box on shallow water with a `ThingOwner` (model: `Building_Casket` / a one-slot `Building_Storage`
  with a fixed filter). The rule lives on the ITEM (a comp ticking with `parent.ParentHolder` / `PositionHeld`):
  "inert while its cell is `OSWater.Wet` or it lies in a reliquary whose site is wet; otherwise it catches up".
- No containment stat, no escape roll, no ITab_Entity: a different, lighter method. Good for two or three of the 21.

### Summary table

| # | Method | Kind | Tech | Strength | Upkeep / cost | Signature failure |
|---|---|---|---|---|---|---|
| 1 | Tidal weir | H | neolithic | 25 +-12 tide | repairs | low tide, storms |
| 2 | Waterlocked vault | H | industrial | 60 + depth 24 | 80 W | outage, tsunami |
| 3 | Brine tank (land) | H | industrial | 15 + ROOM | 450 W, intake | outage inside the base |
| 4 | Plumb cell + winch | H+F | industrial | 30 + 20/level | winch power | chain parts, stuck |
| 5 | Mooring + anchors | H+F | bioferrite | 10 + 18 x 4 | anchor repair | link by link |
| 6 | Drowned bell / shard keel | F | ritual | +25 / +20 | daily toll / 1 Shard | a missed day |
| 7 | Lull emitter | F | industrial | +20 (or -30) | 250 W | waking, wrong listener |
| 8 | Chum feeder | F | any | +15 / -20 empty | meat | hunger, predators |
| 9 | Baffle buoys | F | any | +6 x 4, Silence | none | gunfire |
| 10 | Chill coil | F | industrial | escape x up to 1.5 | 400 W | heat wave |
| 11 | Shutters / ward lamp | C / F | any / industrial | need Dark / +15 Light | none / 120 W | dawn, outage, neighbours |
| 12 | Drowned mirror | F | strange | +25 (or -40) | wiping | someone steps between |
| 13 | Sunk reliquary | I | any | n/a | a box, a rule | it dries |

---------------------------------------------------------------------------------------------------------------------

## 6. Which entity goes where, and refusing dry platforms

### 6.1 One decision function

```csharp
public static class OSContain
{
    public static bool IsWet(Thing holder)                                // also true for a VANILLA platform in a flooded Ocean Overhaul room
    {
        CompOSContainment c = holder.TryGetComp<CompOSContainment>();
        if (c != null) return c.WetNow;
        if (!holder.Spawned) return false;
        foreach (IntVec3 x in holder.OccupiedRect()) if (!OSWater.SubmergedByMod(holder.Map, x)) return false;
        return true;
    }
    public static bool CanHold(Thing holder, Thing entity)
    {
        if (holder == null || entity == null) return true;
        CompOSContainmentNeeds n = entity.TryGetComp<CompOSContainmentNeeds>();
        CompOSContainment h = holder.TryGetComp<CompOSContainment>();
        if (n == null) return h == null || !h.Props.aquaticOnly;          // vanilla entity: not into an aquatic-only holder
        if (h == null) return true;                                       // aquatic entity on a dry platform: ALLOWED, it will not last (6.3)
        List<string> want = n.Props.acceptHolderTags;
        if (want == null) return true;
        for (int i = 0; i < want.Count; i++) if (h.Props.tags.Contains(want[i])) return true;
        return false;
    }
}
```

### 6.2 Where to enforce it

- UI (so the player is never offered an impossible holder): the five patch points of anomaly-entities.md 4.7(a),
  listed as row 4 of 4.5. Nested type and method names were re-read from this build:
  `StudyUtility+<>c__DisplayClass0_0` (fields `carrier`, `transferBetweenPlatforms`, `entity`, `sourcePlatform`;
  method `<TargetHoldingPlatformForEntity>g__ValidateTarget|0(LocalTargetInfo t)`),
  `FloatMenuOptionProvider_CaptureEntity+<>c__DisplayClass9_0` (fields `context`, `clickedThing`, `holdComp`,
  `building`; `<GetOptionsFor>b__0(Building_HoldingPlatform x)`),
  `FloatMenuOptionProvider_TransferEntity+<>c__DisplayClass9_0` (fields `context`, `heldPawn`, `clickedThing`;
  `<GetOptionsFor>b__0(Thing b)`),
  `FloatMenuOptionProvider_CarryingPawn.CaptureEntity(Thing clickedThing, FloatMenuContext context, Pawn carriedPawn,
  out FloatMenuOption option)` (private),
  `JobDriver_CarryToEntityHolder.<MakeNewToils>b__8_0()`. Resolve them by searching nested types for the method name
  fragment, never by the numeric suffix.
- Hard stop (covers every path, including other mods' jobs): postfix on
  `CompHoldingPlatformTarget.Notify_HeldOnPlatform(ThingOwner newOwner)`:
```csharp
static void Held_Post(CompHoldingPlatformTarget __instance)
{
    Building_HoldingPlatform p = __instance.HeldPlatform; Thing e = __instance.parent;
    if (p == null) return;
    if (!OSContain.CanHold(p, e)) { __instance.Escape(true); return; }     // "It will not be kept in that."
    CompOSContainmentNeeds n = e.TryGetComp<CompOSContainmentNeeds>();
    if (n != null) n.Notify_Held(p);                                       // reset the dry clock, first-hour grace
}
```
  (`Notify_HeldOnPlatform` is also called on the freshly generated pawn when an item with `heldPawnKind` arrives, so
  the postfix sees the pawn too.)

### 6.3 Aquatic entities on a dry platform: allowed, but it cannot last (recommended over a flat refusal)

A flat refusal makes capture brittle (the thing is downed on a beach, the vault is 40 cells out). Instead a dry
platform is a transfer stop with a clock:

| Step | Mechanism | Patch point |
|---|---|---|
| The platform reads weak for it | `StatPart_OSContainment.TransformValue`: holder is a `Building_HoldingPlatform` whose `HeldPawn` has `CompOSContainmentNeeds` and `!OSContain.IsWet(holder)` -> `val -= 50` (explanation line "Out of water: -50") | `StatDefOf.ContainmentStrength.parts` |
| It strains at once | escape interval x0.05 with the line "Out of water" | postfix `ContainmentUtility.InitiateEscapeMtbDays` |
| It visibly dries | `CompOSContainmentNeeds.CompTick` (the held pawn's comps tick): every 250 ticks `dryTicks += IsWet ? -500 : 250`; hediff `OS_DryingOut` severity = `dryTicks / grace` for the look and the sanity aura | entity comp, no patch |
| The clock runs out (`dryGraceHours`, default 6) | by `dryOutcome`: `Escape` (`GetComp<CompHoldingPlatformTarget>().Escape(true)`: slips its ropes, skin sloughing), `Die` (leaves a husk worth less study), `Dormant` (a cyst that wakes when wet: `CompActivity` dormant state), `Rampage` (escape + `overrideDeathOnDownedChance`-proof frenzy) | entity comp |
| The player is told | red alert "Drying out" listing holders and hours left (an `Alert_Critical` subclass scanning `listerBuildings.AllBuildingsColonistOfClass<Building_HoldingPlatform>()`), and the holder comp's inspect line | new Alert class |

The same clock serves every wet holder whose `WetNow` turns false (low tide, drained tank, frozen-over vault for a
`MovingWater` thing): one failure model, many causes.

To get the flat refusal instead (per entity): `acceptHolderTags` set and `OSContain.CanHold` returning false when
`h == null`; then the UI filters hide dry platforms for it and the hard stop ejects it.

### 6.4 Vanilla entities in aquatic holders

`aquaticOnly true` on the vault, weir, mooring, plumb cell: `CanHold` false for anything without
`CompOSContainmentNeeds`; the UI filters hide those holders for a gorehulk. The land tank could accept anything
(`aquaticOnly false`) as a deliberately bad idea: a drowned vanilla entity is a designer's choice, not a code need.

---------------------------------------------------------------------------------------------------------------------

## 7. Easy / hard, test list, open points

Easy (XML or a few lines): placing on water; holder with its own strength; accepting vanilla facilities; new
facilities incl. fuelled / rung / two-faced; tide and storm terms; depth; the dry clock; the eject net; the Waves hook.

Moderate: the UI filter patches on compiler-generated closures (names can shift between builds: search by fragment);
gantry terrain life cycle; the plumb cell's raise / lower with study lock; chains to anchors; the mirror's beam test.

Hard / avoid: real rooms over water (leave to player-built decks); player-built roofs over deep water; replacing how
the held pawn is drawn (draw over it instead); anything that needs deep water to be `Standable` under Waves.

In-game checks before relying on it (nothing here was run in the game):
1. `OS_AquaticHolderBase` child on `WaterOceanDeep`: ghost accepted, frame built by a swimmer without being sent
   ashore (hook 5), no red errors on spawn (texture paths), ITab_Entity opens when occupied.
2. Gantry cell appears / disappears; study job starts from it; "CannotStandNear" without it.
3. `ContainmentStrength` on open water = statBases + comp offset + linked facilities, explanation lines present.
4. Vanilla `ElectricInhibitor` on a pontoon linking to our holder (beam ghost reaches the rect).
5. Destroying an occupied holder far out: entity appears in the water, no "Failed to place" error (with and without
   Waves' swimming setting).
6. Freeze a lake under a weir (dev: temperature), dry a shallow site (moisture pump): `WetNow` flips, clock runs.
7. Capture Expansion's restraint chair + an aquatic entity: treated as a dry platform.

UNVERIFIED / open (also returned as open questions):
- `autoRebuildable` on a non-designator bridge terrain (2.4 A); roof-by-code darkness (2.7); Vehicle Framework boats
  versus PassThroughOnly buildings in the water (2.6).
- `IfModActive` in LoadFolders under Waylith (same caveat as anomaly-entities.md section 0).
- Whether the district / room of a holder standing on a Waves "Fence" region or on a vanilla
  `ImpassableFreeAirExchange` deep-water region is always the edge-touching outdoor room (expected; if a small
  enclosed pool of deep water forms its own room, the vanilla room terms would apply there, which is harmless).
- Depth on Ocean Overhaul seabed maps: there is no natural land to measure from. `Mermaid.Api.ReefkinBand` (Shelf,
  Slope, Abyssal, Hadal) exists in the API enum but no accessor was read here; until then treat a seabed map as
  depth = cap.
