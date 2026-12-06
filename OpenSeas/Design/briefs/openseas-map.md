# Open Seas: map of the existing mod (for the 21 aquatic anomalies)

Scope: everything in `Mods\OpenSeas` (Source\*.cs = 8099 lines in 23 files, Defs, Patches, About, LoadFolders, build.sh,
Source\AudioGen) and the sibling `Mods\SeafaringFix` (Source\Fix.cs, 1862 lines). Read from the files on 2026-11-27;
where something was checked against the game's IL it says "(IL)". Where something is an inference it says "(inferred)".
Nothing was built and no existing file was changed.

Contents
1. Build, install, language level, registration, settings, debug actions
2. Sea helpers (Sea, Bands, SwellField, Events, Mover, Swell/SwellSystem, Tsunami, Powers, Surfacing, SeaLife,
   Exhaustion, ItemDrift, Flotsam, Favor/OceanWorld, SeaWeather, FightMusic, Parry, WavesGuard)
3. The Devil Whale as the model of a custom-AI creature
4. Rendering facts
5. Audio and art generation
6. Conventions
7. SeafaringFix: what it changes that a sea creature must know
8. What the existing sea would do to an anomaly pawn today (interaction matrix)
9. Recommended layout for 21 anomalies built in parallel (proposal only)
10. Reusable hooks for horror design, quick list

---------------------------------------------------------------------------------------------------------------------

## 1. Build, install, language, registration

### 1.1 `Source\build.sh` (11 lines)

```sh
cd "$(dirname "$0")"
G='D:\SteamLibrary\steamapps\common\RimWorld'
H='D:\SteamLibrary\steamapps\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll'
OUT="${OUT:-..\1.7\Assemblies\OpenSeas.dll}"
for a in System.Private.CoreLib System.Runtime mscorlib netstandard System System.Core System.Collections System.Linq
         System.Reflection.Primitives System.Reflection.Emit.ILGeneration Assembly-CSharp UnityStubs Waylith; do R="$R -r:${G}/${a}.dll"; done
/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe -nologo -nostdlib -noconfig -codepage:65001 -optimize+ \
  -nowarn:1701,1702 -target:library -out:"$OUT" $R -r:"$H" *.cs
```

- Compiler: the .NET Framework 4 `csc.exe` (C# 5). `-nostdlib -noconfig`: the BCL comes from the GAME ROOT
  (`System.Private.CoreLib.dll` etc.: the engine runs on a modern .NET runtime, not Mono). `-codepage:65001` is required
  (BOM-less UTF-8 sources). Options are written with `-`, never `/` (Git Bash would rewrite `/x` as a path).
- References: 13 game-root DLLs + Harmony 3 (`0Harmony.dll` from workshop 2009463077, folder `1.7`). `Waylith.dll` is
  needed as soon as Material / rendering types are touched. `System.Reflection.Primitives` and
  `System.Reflection.Emit.ILGeneration` are there for transpilers. No other mod's DLL is referenced: every other mod is
  reached by reflection.
- Sources: `*.cs` in `Source\` ONLY. `Source\AudioGen\*.cs` are stand-alone generators with their own `Main` (and one
  uses System.Drawing): they must never be compiled into the mod.
- `OUT=<path> sh build.sh` builds to a side file. Default output is the live DLL.

### 1.2 Installing while the game runs

The running game holds `1.7\Assemblies\OpenSeas.dll` open. Observed practice (17 files `OpenSeas.dll.<stamp>.old` in
`1.7\Assemblies`, same in SeafaringFix): build to a side path OUTSIDE `Assemblies`, rename the loaded DLL to
`OpenSeas.dll.<HHMMSS>.old` (a rename works on a locked file), copy the new one in as `OpenSeas.dll`. The game picks it
up at its next start. Never leave a second `*.dll` in `Assemblies` (it would be loaded too); `*.old` is ignored.
(This workflow must not do any of that.)

### 1.3 C# 5 as actually used

Used freely in the code: lambdas and LINQ (`Flotsam.cs` has `using System.Linq`), anonymous delegates, object and
collection initializers, optional parameters (`bool announce = true`), nullable (`IntVec3? through = null`), `??`,
`yield return`, `[ThreadStatic]`, `[Unsaved]`, nested classes, custom delegates with `out` (`delegate float
VertexFn(Vector2 world, out Vector2 uv)`), `System.Threading.Thread`, `lock`.
Not present anywhere (grep-verified) and not available: `$"..."`, `?.` / `?[`, `nameof`, `out var`, expression-bodied
members, auto-property initializers, `is T x` patterns, tuples, local functions, `using static`, exception filters.
Every `out` variable is declared on its own line first (`float d, p; s.Local(rel, out d, out p);`).
Other language-level gotchas:
- `map.mapPawns.AllPawnsSpawned` is `IReadOnlyList<Pawn>` in 1.7; the code indexes it or copies it
  (`new List<Pawn>(map.mapPawns.AllPawnsSpawned)`) before damaging / despawning inside the loop.
- APIs taking `ReadOnlySpan<T>` or other ref structs (e.g. `AudioClip.LoadFromMemory(ReadOnlySpan<byte>, string)`)
  cannot be called from C# 5 (inferred); use the file-based or array-based overloads.
- C# 14 extension members in other mods must be called by reflection (user's setup note).
- This install's Harmony chains prefixes: once one prefix returns false, later prefixes are skipped too (setup note).

### 1.4 How patches are registered (`Main.cs`)

`public class OpenSeasMod : Mod` (namespace `OpenSeas`), ctor `OpenSeasMod(ModContentPack content)`:
```csharp
Settings = GetSettings<OpenSeasSettings>();
var h = new Harmony("local.openseas");
var notes = new List<string>();
Exhaustion.Patch(h, notes); SeaWeather.Patch(h, notes); Surfacing.Patch(h, notes); LeviathanSea.Patch(h, notes);
Favor.Patch(h, notes); WavesGuard.Patch(h, notes); FightMusic.Patch(h, notes); ItemDrift.Patch(h, notes); Parry.Patch(h, notes);
Log.Message("[Open Seas] " + string.Join("; ", notes.ToArray()) + ".");
```
Pattern of every feature: `public static void Patch(Harmony h, List<string> notes)`; the whole body in `try/catch`;
manual `h.Patch(method, prefix, postfix, transpiler, finalizer)` with `new HarmonyMethod(typeof(X), "MethodName")`;
on success `notes.Add("feature: on")`, when the other mod is missing `notes.Add("feature: X not loaded"); return;`,
on exception `Log.Error("[Open Seas] ...: " + e); notes.Add("feature: FAILED")`. There is not a single `[HarmonyPatch]`
attribute and no `PatchAll`. Patch method names end in `_Post`, `_Pre` / `_Prefix`, `_Finalizer` / `_Fin`.
The Mod ctor runs before Defs are loaded: anything needing a Def is resolved lazily
(`if (x == null) x = DefDatabase<T>.GetNamedSilentFail("...")`). `[StaticConstructorOnStartup]` appears once
(`LeviathanDrawer`, empty static ctor) and in SeafaringFix (`NormalSeaStartup` resolves TerrainDefs).

Auto-discovery by the game (IL: `Map.FillComponents`, `Game.FillComponents`, `Section..ctor` all use
`GenTypes.AllSubclassesNonAbstract`): every non-abstract `MapComponent` subclass with a `(Map)` ctor, every
`GameComponent` with a `(Game)` ctor and every `SectionLayer` with a `(Section)` ctor is instantiated automatically,
also on existing saves. That is how `Events`, `LeviathanSea`, `OceanWorld` and `SectionLayer_OSSwell` exist: nothing
registers them. Consequence: a MapComponent is created on EVERY map (deck maps, pocket maps, other mods' seabed maps)
and ticks every tick, so it must early-out cheaply.

Harmony patches that exist today (all conditional on the target being found):
| File | Target | Kind | Purpose |
|---|---|---|---|
| Exhaustion | `RimWorldWaves.Swimming.Limits` | prefix + finalizer | marks "inside Waves' limits" (ThreadStatic counter) |
| Exhaustion | `HealthUtility.TryAnesthetize` | prefix, Priority.First | inside Limits: exhaustion step instead of anesthesia |
| Exhaustion | `Need_Rest.CanInvoluntarilySleep` | postfix | no dozing off in deep water |
| SeaWeather | `WeatherDecider.CurrentWeatherCommonality` | postfix | weight of weathers with `SeaWeatherExtension` |
| Surfacing | `MapVehiclesOcean.AquaticCreature.IsAquatic(Pawn)` | postfix | surfaced creatures count as aquatic (raft mod pathing) |
| LeviathanSea | `ReachabilityImmediate.CanReachImmediate(IntVec3, LocalTargetInfo, Map, PathEndMode, Pawn)` | postfix | melee reach along the whale's footprint |
| Favor | `Mermaid.StatWorker_AC_DepthRating.Of / Adjusted / GetValueUnfinalized` | postfix | depth rating 3 for the favored |
| Favor | `Pawn_PathFollower.CostToMoveIntoCell(Pawn, IntVec3)` | postfix, Priority.Last | water costs the favored only their stride |
| WavesGuard | `RimWorldWaves.Swimming.SendAshore` | finalizer | swallows Waves' crash on pawns without a pather |
| FightMusic | `Root.Update` | postfix | per-frame music mixer |
| ItemDrift | `RimWorldWaves.Swimming.Drift` | prefix + finalizer | marks "inside Waves' drift" |
| ItemDrift | `RimWorldWaves.Swimming.InSea` | postfix (`__0`, `__2`) | far-out water is not "sea" for Waves' drift ashore |
| Parry | `Verb_MeleeAttack.TryCastShot` | prefix | parry |
| Parry | `Root.Update` | postfix | parry key and window |
Registrations with Waves' own API (by reflection, passing a `Func<Pawn, bool>`): `WavesApi.AddStaysInWater`
(Surfacing.StaysInWater, LeviathanSea.IsPart) and `WavesApi.AddKeepsAfloat` (Exhaustion.WearsFloat, Favor.Has).
XML patch: `Patches\OceanFavor.xml` adds `<li Class="OpenSeas.StatPart_OceanFavor" />` to `StatDef MoveSpeed/parts`
(PatchOperationConditional: creates `<parts>` if missing).

### 1.5 Settings (`OpenSeasSettings : ModSettings`, static `OpenSeasMod.Settings`)

Fields (defaults): `swells 0.7`, `tsunamis 1`, `seaWeather 1`, `flotsam 1`, `surfacing 1`, `pushPawns true`,
`pushVehicles true`, `exhaustion true`, `leviathan 1`, `fightMusic 1`, `itemDrift 1`, `parryKey KeyCode.V`.
To add one: (1) a public field with its default, (2) `Scribe_Values.Look(ref x, "x", default)` in `ExposeData`,
(3) a row in `DoSettingsWindowContents(Rect inRect)`:
```csharp
l.Label("Label: " + Pct(Settings.x) + (Settings.x <= 0.001f ? " (never)" : ""), -1f, (TipSignal?)new TipSignal("tooltip"));
Settings.x = Snap(l.Slider(Settings.x, 0f, 2f));          // Snap = steps of 5%; Pct = "NN%"
l.CheckboxLabeled("text", ref Settings.flag, "tooltip");
```
Convention: frequency sliders are multipliers 0..2 where 0 = never and the value divides an MTB
(`Rand.MTBEventOccurs(days / setting, 60000f, checkInterval)`). The page is one `Listing_Standard` with no scroll view
and already holds 9 sliders, a key picker and 3 checkboxes: there is room for one or two more rows, not for 21.
Settings category name: "Open Seas".

### 1.6 Debug actions

In a static class (today all in `LeviathanDebug` at the end of `Leviathan.cs`), needs `using LudeonTK;`:
```csharp
[DebugAction("Open Seas", "Summon the Devil Whale", false, false, false, false, false, 0, false,
             allowedGameStates = AllowedGameStates.PlayingOnMap)]
static void Summon() { LeviathanSea s = LeviathanSea.For(Find.CurrentMap); ... s.Arrive(Find.CameraDriver.MapPosition); }
```
Ctor (IL): `DebugActionAttribute(string category, string name, bool requiresRoyalty, bool requiresIdeology,
bool requiresBiotech, bool requiresAnomaly, bool requiresOdyssey, int displayPriority, bool hideInSubMenu)`.
Actions are found by attribute scan, so any file can add its own static class of actions with no shared edit.
Existing actions (category "Open Seas"): Summon the Devil Whale, Summon the Scarred Devil Whale, Spawn the heart of
the sea, Provoke the Devil Whale, Make the Devil Whale leap, Send a tsunami (now, through the view), Tsunami warning
(strikes in ~10 s), Tsunami warning (normal), Send a monstrous wave. `About.xml`'s description lists them for the user.

---------------------------------------------------------------------------------------------------------------------

## 2. Sea helpers

All in namespace `OpenSeas`, all static unless noted. 2D sea maths uses `Vector2(x, z)` (the `.y` of a Vector2 is the
map z).

### 2.1 `Sea.cs` (which maps and cells are sea)

| Member | What it does |
|---|---|
| `bool IsSeaMap(Map)` | cached per `map.uniqueID`. True when: generator `MVO_MapGeneratorSea`; or `map.TileInfo.WaterCovered`; or a tile mutator whose worker type is named `TileMutatorWorker_Island`; or a coast with enough deep ocean (every 8th cell sampled, `deep * 8 >= 1500` cells of `WaterOceanDeep`). False for deck maps. |
| `bool IsDeckMap(Map)` | `map.Parent.GetType().FullName.StartsWith("VehicleMapFramework")`: a ship's deck is its own Map. |
| `bool IsOpenWater(IntVec3, Map)` | `WaterOceanDeep`, or any water terrain whose def passability is Impassable (deep water), or defName starting `MVO_Water`. |
| `bool IsSeaWater(IntVec3, Map)` | `WaterOceanDeep`, `WaterOceanShallow` or `MVO_Water*`. Lakes and rivers are NOT sea water. |
| `float Latitude(Map)` | absolute latitude 0..90 of the map tile (30 on error). |
| `void Forget(Map)` | drops the cached answer (called from `Events.FinalizeInit` / `MapRemoved`). |
Gotchas: bounds are checked inside (`c.InBounds`). `IsSeaMap` iterates `map.AllCells` once per map for coasts. On
sea maps deep water is walkable for pawns thanks to SeafaringFix (section 7), yet the TerrainDef still says
Impassable, which is exactly what `IsOpenWater` keys on.

### 2.2 `Bands.cs` (As Above, So Below II levels)

AASB stacks a map's levels as horizontal bands inside ONE tall map (e.g. 250 x 768 = three levels). The real sea is
only the SURFACE band; the other bands are other levels (and an upper level shows the sea below through open cells).
`map.Center`, `map.Size`, `map.AllCells`, map edges and `CellRect.WholeMap` therefore describe the whole stack, not
the sea. A creature, wave, telegraph or spawn placed outside the surface band lands on another level (underground or
sky) at an unrelated place. Every sea feature takes its geometry from here instead. Resolved by name
(`AsAboveSoBelow.ABBands`, `ABBandView`, `ABBandMap`); without the mod the whole map is the sea.

| Member | What it does |
|---|---|
| `bool IsBanded(Map)` | `ABBands.Banded(map)`. |
| `int BandOf(Map, IntVec3)` | level index of a cell (0 when not banded). |
| `CellRect RectOf(Map, int band)` | that level's rect, clipped to the map. |
| `CellRect SeaRect(Map)` | the surface band (whole map when not banded). Cached only once the map is known to be banded; logs once per map. |
| `bool InSea(Map, IntVec3)` | `SeaRect(map).Contains(c)`. Use it in every cell predicate. |
| `Vector2 SeaCenter(Map)`, `IntVec3 SeaCenterCell(Map)` | centre of the sea rect: the origin of all swell maths. |
| `float SeaSize(Map)` | max(width, height) of the sea rect. |
| `float SeaHalfDiagonal(Map)` | half diagonal: how far outside the centre a front must start / end. |
| `IntVec3 ToSurface(Map, IntVec3)` | moves a cell from another level into the surface band at the same place within its band (camera position on another level; used by the dev summon). |
| `IntVec3 VisibleBelow(Map, IntVec3)` | a cell clicked on an upper level that shows the level below: the cell actually seen (`ABBands.TryResolveVisibleBelow`). Used for ability targeting via `Powers.Resolve`. |
| `void Forget(Map)` | drops the cached rect (never called today). |
Standard idioms: random sea cell
`CellFinder.TryFindRandomCellNear(Bands.SeaCenterCell(map), map, (int)Bands.SeaSize(map) / 2, c => Bands.InSea(map, c) && Sea.IsSeaWater(c, map) && ..., out cell)`;
leaving the map = leaving `SeaRect` by a margin (`LeviathanSea.Gone`, `EdgeDistance`); clamp display targets into
the rect (`HeadCell()`); edge spawns use `Bands.SeaRect(map).EdgeCells` (Flotsam).

### 2.3 `SwellField` (in `Swells.cs`): distance to land, sea state

| Member | What it does |
|---|---|
| `int DistanceToLand(Map, IntVec3)` | cells (0..40, capped) to the nearest cell that is not sea water (on non-sea maps: not water). Chamfer 3-4 distance, near-Euclidean. Per-map `byte[]`, rebuilt lazily when marked dirty. 0 out of bounds. |
| `float CornerDistance(Map, int x, int z)` | fractional distance at a cell corner (for smooth fades). |
| `void MarkDirty(Map)` | called from `SectionLayer_OSSwell.Regenerate` (terrain change of a drawn section). |
| `float Intensity(Map)` | how rough the sea is: `Settings.swells * SeaWeather.SwellFactor(map) * max(Favor.Tides, LeviathanSea.FightTides(map))`, x1.8 under game conditions `DP_SeaStorm` / `DP_StormSwell` / `AC_BenthicStorm`, x0.4 under `AC_CalmWater`, x(0.7 + 0.2 * wind 0..4), x `Events.SwellBoost()`. 0 when swells are off or the map is not sea. Roughly 0.5 fair weather, 3.5 hurricane. |
| `float Direction(Map)`, `Vector2 DirVector(Map, bool cross)` | the prevailing swell direction (radians / unit vector), from `Events.prevailing`. |
| `Vector2 BakedVector(Map)` | the ONE heading the chop layer was built with (see 4). |
| `bool Hidden(Map)` | swell layer not drawn (not sea and no called waves, or swells off). |
| `Material Shade/Chop/Cross/Foam`, `Material SwellMaterial(Map)`, `CellRect fieldRect`, `void FrameUpdate(Map)` | drawing (see 4). |
Gotchas: "land" here is TERRAIN. A building standing on water does not change `DistanceToLand`; a bridge / floor /
foundation terrain laid over the sea does (it becomes shore: swell layer fades within 3 to 17 cells of it, Waves'
drift-ashore band of 14 cells applies around it, whirlpools and surfacing keep their minimum distances from it).
That matters for a containment structure "built on water".

### 2.4 `Events : MapComponent` (`Events.cs`): the sea's state and clock

`Events.For(map)` (cached by `uniqueID`, validated against `e.map == map`) is how everything reaches it.
Saved fields: `pendingTsunamis` (Deep), `whirlpools` (Deep), `spouts` (Deep), `swells` (Deep), `prevailing`,
`prevailingTarget`, `secondary`, `secondaryTarget`, `lastWeather`, `nextSwellTick`, `nextSwellId`, `flotsam`
(Reference), `surfaced` (Reference) + `surfacedUntil` (Value), `sunk` (Deep) + `sunkReturn` + `sunkAt`,
`convergences` (Deep), `summoned` (Reference) + `summonedUntil`, and four legacy tsunami fields
(`tsunamiWarnTick/StartTick/Front/Height/From`, migrated into `pendingTsunamis` on tick).
NOT saved: `carried` (`List<Carried>`: things riding a crest), `surgeUntil`, `surgeMult`, `Swell.hit`.
Every list is null-checked in `PostLoadInit` (old saves), parallel lists are re-padded.

Tick structure (`MapComponentTick`, everything in one try/catch with `Log.ErrorOnce`):
```
tick % 60 == 17      Exhaustion.Tick(map)                 (all maps)
if (!sea && nothing active) return                       (favor powers work on any water)
every tick           Powers.Tick(this)                    convergences, PopUp of sunk things; %250==7 and %45==11 inside
every tick           SwellSystem.Tick(this)               move swells, hits, carried, spawn
tick % 2 == 0        TickWhirlpools()
if (!sea) return
every tick           TickTsunami(tick), TickSpouts()
tick % 250 == 41     RollEvents(tick)                     tsunami (MTB 60 d / setting), whirlpool (20 d), waterspout
tick % 120 == 59     Flotsam.Tick(this)
tick % 60 == 23      ItemDrift.Tick(this)
tick % 250 == 113    Surfacing.Tick(this)
```
(`LeviathanSea` rolls its arrival on `tick % 250 == 97`.) Pick other residues for new periodic work.
`MapComponentUpdate()` (per frame): `if (Find.CurrentMap != map) return; EventDrawer.Draw(this);`.
`FinalizeInit()`: registers in `byMap`, seeds `prevailing` from the tile hash, `Surfacing.Rebuild`, re-marks
summoned beasts, forgets caches (`Sea`, `SwellField`, `Tsunami`), prunes dead references.

Data classes: `Whirlpool : IExposable { IntVec3 center; float radius; int ticksLeft, totalTicks; bool clockwise;
bool deep; float Strength }` and `Waterspout : IExposable { Vector3 pos, vel; int ticksLeft, totalTicks; IntVec3 Cell }`.
Public knobs: `float SwellBoost()` (0.5 while a tsunami is pending, `surgeMult` until `surgeUntil`, else 1),
`void WarnTsunami()`, `List<Whirlpool> whirlpools` (add one to open a whirlpool; `deep = true` swallows),
`surgeUntil / surgeMult` (the whole sea heaves).
Whirlpool behaviour: ordinary ones act on `Mover.Pushable(map)` every 40 ticks (tangential + inward shove, items at
the eye destroyed 30%); deep ones act every 12 ticks on every Pawn / item / corpse in water within radius + 2 that is
not `Favor.Untouched` and not a whale part, stun 40, and `Powers.Swallow` at distance <= 1.6.
Waterspouts fling every pawn within 1.5 cells (2 to 4 cells, stun 90, 1 to 5 blunt) except fish, fliers, the
untouched and whale parts.

### 2.5 `Mover.cs`: moving things on water safely

| Member | What it does |
|---|---|
| `bool IsVehicle(Thing)` | instance of `Vehicles.VehiclePawn` (false when Vehicle Framework is missing). |
| `bool IsFish(Pawn)` | non-humanlike pawn whose kind is in `SeaLife.IsAquaticKind`: rides the swell, never pushed. |
| `List<Thing> Pushable(Map)` | cached per tick: sea vehicles on water (setting `pushVehicles`); pawns that are `Animal` or `Humanlike`, not downed, not flying, not fish, on open water (setting `pushPawns`), not mid-boarding; plus floating items via `ItemDrift.AddDrifters`. Excludes whale parts and `Favor.Untouched`. |
| `float SwellChance(Thing, float I)` | per-30-tick drift chance (legacy helper). |
| `bool Moored(Pawn vehicle)` | a boat touching land, a building or another vessel stays put. |
| `IntVec3 StepFor(Vector2 d)` | 8-way unit step for a direction (threshold 0.38). |
| `bool TryShove(Thing t, IntVec3 step, int cells, bool force)` | moves `t` up to `cells` steps, stopping at the first cell it cannot stand on; never on deck maps. Vehicles are moved the way Vehicle Framework does it (footprint drivable + standable, `Position`, `Notify_Teleported`, resume path); pawns via `Position` + `Notify_Teleported(false, false)` + resume their path with the same `PathEndMode`; items just get `Position`. `force`: also when moored. Returns false if it did not move. |
| `bool Teleport(Pawn p, IntVec3 to)` | puts a pawn on a cell directly if it can stand there, keeping its job. |
"Can stand" for pawns = `map.pathing.For(p).pathGrid.Walkable(c)` and no vehicle on the cell; for items = normal
path grid walkable and not under a hull; for vehicles = whole footprint drivable and no swimmer under it.
Gotcha: `RaceProps.Animal` is (IL) `!ToolUser && IsFlesh && !IsAnomalyEntity`, and `IsAnomalyEntity` is true for flesh
types `EntityMechanical`, `EntityFlesh`, `Fleshbeast` while Anomaly is active. An anomaly-flesh pawn is therefore never
in `Pushable`: swells, ordinary whirlpools and item drift ignore it already. (Tsunamis, waterspouts, deep whirlpools
and the whale do not go through `Pushable`: see section 8.)

### 2.6 `Swell`, `Carried`, `SwellSystem` (`Swell.cs`)

`Swell : IExposable`: `Vector2 dir` (unit travel direction), `float lateral` (centre offset across travel, from the
sea centre), `float pos` (crest position along `dir`, from the sea centre), `speed` (cells per tick), `widthStart/End`,
`lengthStart/End`, `startPos`, `endPos`, `int id`, `int tier` (0 gentle .. 4 monstrous), `bool mega`, `bool power`
(called by the favored: never touches them), `bool tsunami`, `float height`, unsaved `HashSet<int> hit`.
Helpers: `Progress`, `Width`, `Length`, `Perp`, `float Strength(float intensity)`,
`void Local(Vector2 rel, out float d, out float p)` (d = cells behind the crest, p = cells across from its centre line;
`rel` is relative to `Bands.SeaCenter`), `float Taper(float p)` (0 at the ends of the front, 1 in the middle).
`Carried { Thing thing; int swellId; int cellsLeft, steps; float force; }`.

`SwellSystem`:
| Member | What it does |
|---|---|
| `void Tick(Events ev)` | turns the prevailing direction with the weather, advances every swell, tsunami tick or hits (every 3rd tick), `RideCarried`, spawns new swells (cap 2..10 by roughness, gap 1200..3000 ticks scaled). |
| `float Rough(float I)` | `clamp((I - 0.5) / 3, 0, 1.6)`: 0 fair weather, 1 hurricane. |
| `Swell Spawn(Events, float I, Vector2 center)` | a natural swell from the prevailing or the secondary direction. |
| `Swell SpawnTier(Events ev, float I, Vector2 center, int tier, float angle, float lateralFrac, bool announce = true)` | a swell of a chosen tier crossing the whole sea. Length ranges per tier 2.5-4 / 4.5-7 / 8-12 / 13-19 / 20-30 cells; width 10% to 85% of the sea. |
| `Swell SpawnFrom(Events ev, Vector2 origin, float angle, int tier, float width)` | a swell born at a point (tail slam, abilities): returns it so the caller can set `speed`, `lengthStart/End`, `endPos`, `power`, `mega`. |
| `void Strike(Events ev, Swell s, Thing t, float f)` | the hit: vehicles battered from f >= 9, caught from 10; pawns hurt and caught from 10 (message "swept away by a ... wave"), stunned from 6, else nudged 0..2 cells. |
| `void Catch(Events ev, Swell s, Thing t, float f, int cells)` | adds a `Carried`: the thing rides the crest for `cells` cells. |
Riding (`RideCarried`): one cell per crest pass, stun 45, drowning `AC_Drowning` +0.012 x force factor x (1 - water
breathing) unless `Exhaustion.KeepsAfloat`, `OS_SwimExhaustion` +0.015 for humanlikes, blunt 1-4 every 4 steps
(3-8 in a tsunami), and a crash (`Crash`) when the next cell is blocked.

### 2.7 `Tsunami.cs`

Constants: `Face 18` (trough ahead), `Body 46`, `Speed 0.2` cells/tick, `LandForce 0.7`, `RoofForce 0.6`, `Force 60`. It does not stop at the shore: it crosses the land in its lane to the far edge of the map.
`PendingTsunami : IExposable { int start; float angle, lateral, width, height; }`.
| Member | What it does |
|---|---|
| `void Warn(Events ev, bool soon = false)` | 1 or 2 (25%) pending tsunamis, start in 3500..6000 ticks (600 if `soon`), letter `ThreatBig` "Tsunami warning". |
| `void TickPending(Events, int tick)` / `Swell Spawn(Events ev, float angle, float lateral, float width, float height)` | releases it: a `Swell` with `tsunami = true`, width about a third of the sea. |
| `float Energy(Map, IntVec3)` | 1 on sea water; over land, easing to LandForce (0.7) at 40 cells inland and no lower; x0.6 under a roof, x0.25 under thick rock. Uses its own inland distance field (`Inland`, cached per map until the next tsunami). |
| `bool CanRide(Map, IntVec3)` | in bounds, in the sea band, energy > 0.12. |
| `bool Any(Events)` | pending or running. |
| `void Tick(Events, Swell, Vector2 center, int tick)` | hits every 2nd tick; camera shake by distance every 20 ticks; `OS_Tsunami_Roar` every 280 ticks with volume by distance; spray. |
| `void Draw(Events)` | lane markers and the wave (see 4). |
`Hit` (private): pawns (not dead / untouched / whale part / fish) take 2..4 blunt blows totalling 55-85% of
`Force * height * energy`, stun up to 240, then are carried 6..36 cells; vehicles x1.2-2.4 and carried; plants torn
out; items carried up to 32 cells; buildings with hit points (not natural rock) take 60..160 x energy x height
(x0.45 if `Fillage == Full`). A structure standing in the sea is on energy 1.

### 2.8 `Powers.cs`, `PowersMore.cs`: the favored's abilities, and the sea's "stomach"

Utility members worth reusing:
| Member | What it does |
|---|---|
| `bool Powers.IsWater(IntVec3, Map)` | any water terrain (`TerrainDef.IsWater`), bounds-checked. The "any water" test, as opposed to `Sea.IsSeaWater`. |
| `IntVec3 Powers.Resolve(Map, IntVec3)` | the water actually aimed at (through an upper AASB level). |
| `void Powers.Play(string soundDefName, Map)` | one-shot on camera if `Find.CurrentMap == map`. |
| `void Powers.Shake(Map, float mag)` | `Find.CameraDriver.shaker.DoShake(mag)` if current map. Magnitudes in use: 1.5 (geyser) .. 12 (leap impact). |
| `void Powers.Swallow(Events ev, Thing t, IntVec3 eye)` | deep-whirlpool eye: vehicles take 15-30 blunt; a living pawn is KILLED (`p.Kill(null)`; if something kept it alive it is spat 6 cells away) and its corpse and nearby items are sunk; items and corpses are sunk. |
| `Sink` (private) | `DeSpawn`, add to `ev.sunk` with `sunkReturn = now + 1500..3000` and `sunkAt = eye`. |
| `PopUp` (private, every tick) | returns sunk things with `GenPlace.TryPlaceThing(t, cell near sunkAt, map, ThingPlaceMode.Near)` and a splash. |
`ev.sunk` is saved with `LookMode.Deep` and deliberately kept OUTSIDE the game's container tree ("a drowned colonist
down here must not count as on the map"). It only ever holds corpses and items. There is no existing mechanism that
holds a LIVING pawn under the sea and returns it: an anomaly that abducts someone needs its own holder.
Abilities are `CompAbilityEffect` subclasses with a `CompProperties_X : CompProperties_AbilityEffect` whose ctor sets
`compClass`; water-targeted ones derive from `CompAbilityEffect_Water` (its `Valid` rejects non-water with a message).
`Convergence : IExposable` drives "Call the Swell" (9 rings of 8 swells via `SpawnFrom`, then a mega wave and a 5x5
impact of 500 blunt). `CompAbilityEffect_TidalStep.Splash(Map, IntVec3, int n)` is the shared splash helper.
`CompAbilityEffect_CallOfTheDeep` shows the full recipe for a temporary allied sea creature: pick a `SeaLifeEntry`,
`PawnGenerator.GeneratePawn(kind, Faction.OfPlayer)`, `Surfacing.MarkUp(beast, true)`, `GenSpawn.Spawn`, train, set
master, track in `ev.summoned / summonedUntil`, drive it with jobs every 45 ticks (`Hunt`), send it home after 30000
ticks (`DeSpawn` + `Find.WorldPawns.PassToWorld(p, PawnDiscardDecideMode.Discard)`).

### 2.9 `Surfacing.cs`: keeping a creature in the water, spawning by depth and latitude

- `static HashSet<int> up` of `thingIDNumber`; `bool IsUp(Pawn)`, `void MarkUp(Pawn p, bool on)`. NOT saved by itself:
  it is rebuilt on load from `ev.surfaced` (`Rebuild`) and `ev.summoned` (`Events.FinalizeInit`).
- What being "up" does: (1) the raft mod's `AquaticCreature.IsAquatic(pawn)` returns true (postfix), so its aquatic
  pathing confines the pawn to water; (2) Waves is told the pawn stays in water (`AddStaysInWater`), so its
  "send swimmers ashore" leaves it alone; (3) `Maintain` (every 250 ticks) removes air-exposure hediffs while the
  pawn is in sea water: every hediff of a `HediffGiver` whose type name contains `AirExposure`, plus `AC_Drowning`
  and `DP_OutOfWater`. Without the raft mod the note says "creatures may wander ashore".
- `Tick(Events)` every 250 ticks: `Maintain`, then one roll: Common MTB 0.5 d, Uncommon 5 d, Legendary 55 d (each
  divided by the setting); at most 14 surfaced at once.
- `Spawn` (private): candidates = `SeaLife.Entries` of that tier with `Fits(map, latitude, outdoorTemp, hasLand)`,
  weighted; cell = sea water, walkable, not fogged, in the sea band, `DistanceToLand` between min (2 shore / 7 / 12
  legendary) and max (12 shore / 40); group size from the kind; stay 3000..20000 ticks; pawns generated with
  `PawnGenerator.GeneratePawn(kind, null)` inside try/catch; uncommon and legendary predators arrive manhunter 30% of
  the time; legendary arrivals get a letter ("Something rises: ...").
- `Maintain`: drops dead / despawned / tamed pawns; when time is up (and not downed / not in a mental state, or 15000
  ticks later regardless) `Dive`: splash, message, `DeSpawn`, pass to world with Discard. Otherwise `Hunt` then `Wander`.
- `Hunt` (private): a surfaced predator within 5..10 cells of someone SWIMMING in sea water (not vehicles, not fliers,
  not other surfaced creatures, not fish, not whale parts, not much bigger animals) starts `JobDefOf.AttackMelee`
  (`killIncappedTarget = false`, `expiryInterval = 1500`), 70% per check, with a threat message for colonists.
- `Wander` (private): idle creatures get `JobDefOf.GotoWander` to a random reachable sea cell within 14 cells (sea
  maps keep idle animals out of deep water otherwise: see section 7).
There is no depth axis in Open Seas: every creature lives on the surface map. "Depth" is only read from other mods'
data to decide who may surface, and for the whale it is a visual state (`surface` float).

### 2.10 `SeaLife.cs`: creature classification

`enum SurfaceTier { Common, Uncommon, Legendary }`.
`SeaLifeEntry { PawnKindDef kind; SurfaceTier tier; float weight; float minLat, maxLat; float comfyMin, comfyMax;
bool shore; bool oceanOverhaul; int groupMin, groupMax; bool Fits(Map, float lat, float temp, bool hasLand) }`.
`SeaLife.Entries`, `IsAquatic(ThingDef race)`, `IsAquaticKind(PawnKindDef)`, `EntryFor(PawnKindDef)`.
Built once, lazily, from every `PawnKindDef` whose race is `Animal`:
- aquatic if the race has a comp whose props type name contains `SwimHeight` (Ocean Overhaul), or the kind has a
  `Depths.SeaLifeExtension` (Ocean Floor) or a `MapVehiclesOcean.AquaticCreature` extension (raft mod), or the kind is
  `DP_*` from a package containing `we1tall.depths`;
- hand lists: Legendary `MVO_Kraken, DP_Kraken, DP_Megalodon, DP_Leviathan, DP_SeaSerpent, AC_DeepHunter,
  OE_ColossalSquid`; Uncommon whales / sharks with weights; Shore animals with latitude bands;
- Ocean Overhaul depth (`restDay` / `restNight`: High = 0, Mid = 1, Deep = 2; `walker` = bottom crawler): 0 common,
  1 uncommon, deep and walkers never; Ocean Floor: `weight` vs `abyssWeight`, `warm` (max latitude 40), `cold` (min 35);
- climate from comfort temperatures when no band is given (comfyMin >= 8: tropical, max latitude 38; comfyMax <= 18:
  cold water, min latitude 35); packages containing `strangeseas` never surface.
Anomaly entities are not `Animal`, so they are never in this table and `Mover.IsFish` is false for them.

### 2.11 `Exhaustion.cs`: drowning and staying afloat

- Drowning is Ocean Overhaul's `HediffDef AC_Drowning` (looked up with `GetNamedSilentFail`; everything degrades to
  "no drowning" without that mod). Open Seas adds severity with `HealthUtility.AdjustSeverity(pawn, drowning, delta)`
  in two places: riding a crest (2.6) and being fully spent (`Exhaustion.Tick`, severity >= 0.7:
  `0.012 * severity * (1 - waterBreathing)` per second).
- `HediffDef OS_SwimExhaustion` (stages tiring / struggling 0.35 / going under 0.7 / spent 0.98; capacity offsets)
  replaces Waves' anesthesia: prefix on `HealthUtility.TryAnesthetize` while inside `Swimming.Limits`.
- `bool KeepsAfloat(Pawn)`: Waves' `WavesApi.KeepsAfloat` (false without Waves). Open Seas registers the raft mod's
  `MVO_Apparel_Float` and `Favor.Has` as "keeps afloat".
- `float WaterBreathing(Pawn)`: Ocean Overhaul's `Mermaid.SpeciesProfile.WaterBreathing(Pawn)`, 0..1 (0 when absent).
- `bool InDeepWater(Pawn)`: spawned, not flying, terrain is deep by Waves' `Swimming.IsDeep(TerrainDef)`.
- `void Tick(Map)`: once a second from `Events` on every map.

### 2.12 `ItemDrift.cs`, `Flotsam.cs`

- `ItemDrift.ShoreRange = 14`; `bool FarOut(Map, IntVec3)` (sea water more than 14 cells from land);
  `bool Floats(Thing)` (Waves' rule: corpses, and items of 30 kg or less that are not in storage; never pawns);
  `void AddDrifters(Map, List<Thing>)`; `void Tick(Events)` every 60 ticks: the current carries floating items and
  DOWNED pawns (not vehicles / whale parts / untouched / fish) along the prevailing direction. What leaves the sea rect
  is destroyed, except colonists' corpses and `OS_HeartOfTheSea` (kept at the edge); downed outsiders are passed to the
  world as missing (`LoseToSea`). A downed anomaly entity far out would be "carried out to sea" by this.
- `Flotsam.Tick(Events)` every 120 ticks: drifts tracked flotsam with the swell, spawns driftwood / cargo / a bottle
  with a note at the upstream edge of the sea rect (MTB 0.7 d / setting, max 20), forbidden on arrival. The bottle
  shows the pattern for a flavour letter attached to an item
  (`Find.LetterStack.ReceiveLetter(label, text, LetterDefOf.NeutralEvent, thing)`).

### 2.13 `Favor.cs`: favor of the ocean, and the world-level state

- `OceanWorld : GameComponent` (ctor `(Game game)`, auto-created): `bool leviathanScarred, leviathanSlain; float tides`
  (saved with `Scribe_Values`); `static OceanWorld Get` (null outside a game). This is the place where world-level,
  cross-map memory lives ("it remembers").
- `Favor.Def` (`OS_FavorOfTheOcean`), `bool Has(Pawn)` / `Has(Thing)`, `bool Blessed(Pawn)` (`OS_TideBlessed`, 60000
  ticks), `bool Untouched(Thing)` (favored or blessed: waves, tsunamis, whirlpools, waterspouts pass them by),
  `float Tides` (0..10 world multiplier), `void Cleanse(Pawn)` (removes `AC_Drowning`, `OS_SwimExhaustion`,
  `AC_PressureStrain`, `AC_DecompressionDebt`, `AC_Decompression`, `DP_Pressure` every 60 ticks).
- `HediffComp_OceanFavor` grants / removes the seven abilities, shows the "Command the tides" gizmo
  (`Dialog_Tides : Window`); `StatPart_OceanFavor` (x7.5 / x2.5 move speed in water); `CompUseEffect_OceanFavor` on
  the item `OS_HeartOfTheSea` (uses `CompProperties_Usable` + `CompProperties_UseEffect` + `UseEffectDestroySelf`).
Design hook: a favored colonist is a natural special case for anomalies (immune, noticed, or hunted).

### 2.14 `SeaWeather.cs`

`SeaWeatherExtension : DefModExtension { swellFactor, commonality, minLatitude, maxLatitude, waterspouts }` on
`WeatherDef`s `OS_SeaSquall` (1.8), `OS_TropicalStorm` (2.6, lat <= 40), `OS_Hurricane` (4, lat <= 35),
`OS_PolarGale` (2.4, lat >= 45), `OS_SeaFog` (0.6), `OS_GlassySea` (0.2). They only occur on sea maps.
`float SwellFactor(Map)` (blended through the weather transition; vanilla rain / wind add a little),
`float Waterspouts(Map)`. Fog and glassy calm are ready-made moods for an anomaly to force
(`map.weatherManager.TransitionTo(def)`).

### 2.15 `FightMusic.cs`: a custom looping score mixed live

Not a SoundDef and not a sustainer. It owns two Unity objects and drives them every frame:
- `Patch`: postfix on `Root.Update` -> `Update()` (try/catch, `Log.ErrorOnce`).
- `Ensure()`: two `GameObject("OS_FightMusic0/1")`, `DontDestroyOnLoad`, each with an `AudioSource`
  (`loop = true`, `playOnAwake = false`, `spatialBlend = 0`, `ignoreListenerVolume = true`,
  `ignoreListenerPause = true`, `priority = 0`) and an `AudioLowPassFilter`.
- Files: `<mod root>\Music\DevilWhale_Phase1.mp3` / `_Phase2.mp3`, loaded with `AudioClip.LoadFromFile(path)`
  (exists in this engine's `UnityStubs.dll` (IL); it is not a stock Unity API). Mod root via
  `LoadedModManager.GetMod<OpenSeasMod>().Content.RootDir`.
- Tempo versions are made on a background thread (WSOLA time stretch of the PCM from `clip.GetData`), adopted on the
  main thread with `AudioClip.Create(name, frames, channels, freq, false)` + `SetData`. So PCM can be synthesized at
  run time as well.
- The mix each frame: master `fade`, crossfade between the two sources (`xfade`), low-pass `cutoff` (750 Hz when the
  whale is under water, 22000 open, log-smoothed), `duck` (set by `FightMusic.Duck(depth)` on roars and slams, recovers
  at 0.55 / s), `sit` (0.82 between attacks, x0.35 on another map), pause factor 0.45. Volume =
  `Prefs.VolumeMusic * Prefs.VolumeMaster * Settings.fightMusic * fade * duck * sit * pauseK`.
- Vanilla music is held off: `Find.MusicManagerPlay.ForceFadeoutAndSilenceFor(12f, 2f, true)` every 5 real seconds.
- `Prepare(bool scarred)` pre-decodes on arrival.
Reuse: the class is hard-wired to `LeviathanSea` (its `Read()` scans the maps for an active whale) and to two
sources. For anomaly ambience (a drone that goes muffled when the thing dives, a heartbeat that quickens) copy the
technique into a small generic mixer rather than calling `FightMusic`; only `FightMusic.Duck(float)` is callable as is.
Two scores playing at once would both silence vanilla music and overlap: decide who wins.

### 2.16 `Parry.cs`, `WavesGuard.cs`

`Parry` is unrelated to the sea (parry key, 0.5 s real-time window, `Verb_MeleeAttack.TryCastShot` prefix). Useful
only as examples: per-frame input in a `Root.Update` postfix, a real-time clock that ignores paused time, positional
one-shot (`clash.PlayOneShot(new TargetInfo(cell, map))`), `MoteMaker.ThrowText`, soft link to Perspective Shift
(`PerspectiveShift.State.Avatar` -> `Avatar.pawn`: the pawn the player inhabits). Note for melee-based anomalies: a
parried blow never lands, and the attacker is stunned 120 ticks.
`WavesGuard`: Waves' `Swimming.SendAshore` reads `pawn.pather` of every pawn in deep water; a spawned pawn without a
pather crashed the whole map tick. LESSON: any pawn an anomaly spawns must be a fully generated pawn
(`PawnGenerator.GeneratePawn`) with a pather and a job tracker, never a half-built one.

---------------------------------------------------------------------------------------------------------------------

## 3. The Devil Whale: the model of a creature with its own AI

### 3.1 The pieces

| Piece | Where | Role |
|---|---|---|
| `LeviathanPawn : Pawn` | `Leviathan.cs`, thingClass of `OS_Leviathan` / `OS_LeviathanScarred` | the real creature (health, target, inspect). `PostApplyDamage` -> `LeviathanSea.Hurt(dinfo)`; `Kill` is intercepted while active (first run: `Wounded()`, scarred run: `Slain()`); `DeSpawn` clears the footprint. |
| `LeviathanSegment : Pawn` | thingClass of `OS_LeviathanBody` | hitbox parts. `PreApplyDamage`: `absorbed = true` and the damage is re-dealt to the head pawn (`new DamageInfo(def, amount, armorPen, angle, instigator, null, weapon)`); `Kill` does nothing; inspect string shows the head's health. |
| `LeviathanSea : MapComponent` | `Leviathan.cs` | ALL behaviour: position, steering, state machine, attacks, hit tests, letters, sounds. `LeviathanSea.For(map)`. |
| `LeviathanDrawer` (static) | `LeviathanDrawer.cs` | ALL drawing, from `MapComponentUpdate`. |
| `MentalState_LeviathanWrath : MentalState` | `Leviathan.cs` + `MentalStateDef OS_LeviathanWrath` | makes the parts hostile so colonists engage; nothing of a manhunter. |
| `Geyser : IExposable`, `Shockwave` | `Leviathan.cs` | delayed strikes and expanding rings. |
| `OceanWorld` | `Favor.cs` | remembers scarred / slain across maps. |

### 3.2 The pawns are puppets

XML (`Defs\Leviathan.xml`): `ThingDef OS_LeviathanBase` (`ParentName="AnimalThingBase"`): `race.body Snake`,
`thinkTreeMain OS_LeviathanInert` (a `ThinkNode_Priority` with one `JobGiver_Idle` of 600 ticks),
`thinkTreeConstant OS_LeviathanNoReflexes` (empty), `foodType None`, `needsRest false`, `hasGenders false`,
`predator false`, `manhunterOnDamageChance 0`, `trainability None`, `<hediffGiverSets Inherit="False" />` (so no
drowning, no air exposure, no age illnesses), one never-used tool so combat-info mods and the attack menu work,
`PainShockThreshold 10`, `Flammability 0`, `PsychicSensitivity 0`, `ToxicResistance 1`, armor 0.45 / 0.35 / 0.5,
`baseBodySize 30`, `baseHealthScale 55` (scarred 95, segments 1000).
`PawnKindDef`: `combatPower 3000`, `ecoSystemWeight 0`, one life stage whose `bodyGraphicData` is
`OpenSeas/Leviathan/Blank` (a 119-byte transparent PNG), `Graphic_Single`, `drawSize 1`: the pawn itself is invisible.
The MapComponent moves them: `PlaceParts()` every tick puts the head pawn at spine 1.2 and the 11 segments (7 along
the spine at `SegAt = {3.6 .. 19}`, 4 at the flanks `SideAt`) with
`if (!p.Spawned) GenSpawn.Spawn(p, c, map); else { p.pather.StopDead(); p.Position = c; }`, and despawns a part whose
cell is out of bounds or outside the sea band. Hostility is switched with `SetHostile` (start / recover the wrath
mental state: `TryStartMentalState(wrath, null, true, true, false, null, true, false, false)`).
`StripIsekaiRanks()` removes ISEKAI RPG Leveling's `CompProperties_MobRank` and its inspector tabs from the three
ThingDefs before generating pawns (a boss and its hitboxes must not each get a rank).

### 3.3 State and saving

Public state: `bool active; Mode mode; int modeTick; Vector3 head; float heading (radians); float speed;
Vector3 goal; Thing target; Vector3 orbit; int orbitDir; int nextAttack, fightEnd, nextCall; float surface, jaw, tail`
(+ `...Target` values they ease toward); `bool announced, roseOnce, scarredRun; int fightStart; Vector3 breachAt;
List<Geyser> geysers; List<Shockwave> rings; List<Vector3> trail; Pawn headPawn; List<Pawn> segs;
HashSet<IntVec3> foot; CellRect bodyRect; int leapStage; Vector3 leapStart, leapLand; float leapAngle, leapTravel;
Vector3 spinPivot`. `float Rage` (0..1, scarred only, from missing health), `Might = 1 + 1.6 * Rage`.
`enum Mode { None, Passing, Rising, Circling, LungeWindup, Lunge, LungeRecover, Slam, Diving, StalkUnder, Erupt,
Maelstrom, Dying, Frenzy, Scythe, Drag, Leap }`.
Saved: the scalar state, `target` (`Scribe_References`), `trail`. NOT saved: `headPawn`, `segs`, `geysers`, `rings`,
`jaw`, `tail`, cooldown sets. After loading, `ClearStrayParts()` destroys every spawned part and `MakeParts()`
generates fresh pawns, so THE WHALE'S DAMAGE IS LOST ON SAVE / LOAD. Acceptable for a boss that passes through; not
acceptable for something that is captured, studied or contained: those must keep their pawn
(`Scribe_References` for a spawned pawn, `Scribe_Deep` / a `ThingOwner` for one held off-map).

### 3.4 Tick

```
MapComponentTick: once: ClearStrayParts (+ MakeParts if active)
  not active: tick % 250 == 97 && setting > 0 && !slain && Sea.IsSeaMap && Stormy() && MTB(18 d / setting) -> Arrive()
  active (try/catch, ErrorOnce): Step(tick) -> TickStrikes(tick) -> PlaceParts() -> Calls(tick)
```
`Arrive(IntVec3? through = null, bool forceScarred = false)`: path from just outside one edge of `Bands.SeaRect`
through a point to 40 cells beyond the far edge, pre-fills `trail`, sets `Mode.Passing`, makes parts, letter, wail.
`Step`: one `switch (mode)`; each case sets `surfaceTarget / jawTarget / tailTarget`, steers with
`Steer(float wantRadians, float maxDegPerTick)`, eases `speed` with `Mathf.MoveTowards`, counts `modeTick`, fires
timed beats (`if (modeTick == 70) TailSlam();`) and transitions. Then the head moves (`head += dir * speed`), the
trail is extended every 0.3 cells and trimmed to body length + 6, and `surface / jaw / tail` ease toward targets.
`void Spine(float s, out Vector3 pos, out Vector3 tangent)`: the point `s` cells behind the snout along the path the
head took (negative s = ahead of the head). Everything (parts, footprint, hit tests, mesh, effects) samples it: the
body really follows the head.
Targeting: `ValidTarget` (spawned, same map, in the sea band, on sea water, not a part, not dead), `PickTarget`
(nearest pawn in sea water within 90, colonists x0.6, vehicles x0.8, never fish / fliers / parts), `InPath` (anything
0..9 cells ahead and within 4 to the side provokes it), `VehicleOrSelf` (an attacker standing on a deck map counts as
the nearest vessel: people aboard are on ANOTHER Map).
Leaving: `Dive(string why)` (heads 50 cells past the edge, message), `Gone()` (head and tail outside the sea rect by
8 and heading away) -> `End()` (despawn and destroy parts). `Wounded()` heals injuries and dives; `Slain()` plays the
death, sets `OceanWorld.leviathanSlain`, drops `OS_HeartOfTheSea` (`GenPlace.TryPlaceThing(..., ThingPlaceMode.Near,
out heart)`), letter.

### 3.5 Hitting things

All damage is dealt directly, never through the pawns' own verbs:
`pawn.TakeDamage(new DamageInfo(DamageDefOf.Blunt or Bite, amount, armorPenetration, -1f, headPawn))`, then (if still
spawned and alive) `p.stances.stunner.StunFor(ticks, headPawn, false, true, false)` and
`Mover.TryShove(p, step, cells, true)`. Area tests use
`GenRadial.RadialDistinctThingsAround(cell, map, radius, true)` copied into a `new List<Thing>(...)` when the loop
moves or damages things, plus a `HashSet<int>` of `thingIDNumber` so one swing hits a thing once (`lungeHit`,
`scytheHit`, `Shockwave.hit`). Shared helper `Blast(Vector3 at, float radius, float pawnDmg, float hullDmg, int shove,
int stun)`. Vehicles get hull damage and a shove instead of a stun. `Terrify(radius, ticks)` = stun everyone near.
`Gulp / HoldGulped / Spit`: swallowed pawns stay spawned, are teleported to the mouth each tick and kept stunned (no
container). The sea itself is used as a weapon: `SwellSystem.SpawnFrom` (tail slam, converge, leap impact: 16
monstrous swells), `ev.whirlpools.Add(new Whirlpool { ... })`, `ev.surgeUntil / surgeMult`, `FightTides(map)` (static,
feeds `SwellField.Intensity`: tides 500% to 1000% during the scarred fight).

### 3.6 The multi-part hitbox, and what was abandoned

Live design: 1 head pawn + 11 segment pawns, each its own clickable / shootable target, all damage forwarded to the
head; `foot` (cells under the body, recomputed every 3 ticks from `Spine` and `LeviathanDrawer.WidthAt`) is used only
by the `CanReachImmediate` postfix so melee works from any cell touching the body.
Dead code still in the file: `RegisterFootprint()` (registering the one head pawn in every body cell through
`ThingGrid.RegisterInCell` by reflection) is never called, and `UnderMouse_Post` is never patched in. Treat that
approach as tried and dropped; use segment pawns.

### 3.7 Telegraphs, screen, voice, letters

- Telegraphs are drawn, not flecks: lunge = a pulsing foam strip 6 x 32 along the charge line; breach from below = a
  rotating dark churn 9 x 9 under the target; geysers = a foam ring that tightens over the last 90 ticks; leap = a
  ring at the landing point and a churn at the launch point; scythe = a 26-cell ring; shockwaves = an expanding ring.
- Screen shake: `Find.CameraDriver.shaker.DoShake(mag)` only when `Find.CurrentMap == map`.
- Voice: `Play(string defName)`: `DefDatabase<SoundDef>.GetNamedSilentFail(def).PlayOneShotOnCamera(map)` only when
  the map is current, and ducks the music. `Calls(tick)`: a wail or groan every 900..1700 ticks passing, 300..650
  fighting.
- Letters: `Find.LetterStack.ReceiveLetter(string label, string text, LetterDef, LookTargets)`
  (`LetterDefOf.ThreatSmall` on arrival, `ThreatBig` when it rises, `PositiveEvent` at the end);
  `Messages.Message(string, LookTargets, MessageTypeDef, bool historical)` for beats inside the fight. All strings are
  hard-coded English (no Keyed translations, no `Languages` folder).
- Flecks: only `FleckMaker.WaterSplash(Vector3 pos, Map, float size, float velocity)`, always behind
  `cell.InBounds(map) && cell.ShouldSpawnMotesAt(map)`.

---------------------------------------------------------------------------------------------------------------------

## 4. Rendering facts

The pattern is always: build procedural `Texture2D`s once (lazy `Ensure()`), keep `Material`s and `Mesh`es in statics,
and call `Graphics.DrawMesh(mesh, Matrix4x4, material, 0)` EVERY FRAME from `MapComponentUpdate()` (guarded by
`Find.CurrentMap == map`, wrapped in try/catch + `Log.ErrorOnce`). Nothing is retained between frames. No texture
files are loaded for any of the sea or whale visuals (the only PNGs are icons, the item and `Blank.png`).

Shaders in use (all `ShaderDatabase.*`, all present in this build (IL)):
| Shader | Used for | Notes |
|---|---|---|
| `TransparentPostLight` | swell layers (queues 2508 shade, 2509 chop, 2510 foam, 2511 live swell texture), tsunami lane 2514 / body 2515 / churn 2516, whale foam ring 2514, ripples 2513, lunge path 2513 | Per-vertex alpha IS used with it (SectionLayer `colors`, `mesh.colors32` in `Tsunami.Build`) together with `material.color` alpha. Drawn after the map's lighting, so it is not darkened at night: `Tsunami.Draw` tints by hand, `glow = Mathf.Lerp(0.35f, 1f, map.skyManager.CurSkyGlow)`. |
| `Transparent` | whale body 3060, fins and flukes 3059, open maw 3061, under-water silhouette 2512, churn patch 2513, whirlpool 2509, waterspout 3002 | Lit with the map (dark at night). Fades are done with `material.color` alpha, and where a gradient along a mesh was needed the code draws THREE extra meshes with material alphas 0.7 / 0.42 / 0.18 (`fadeMats`) instead of using vertex alpha: treat per-vertex alpha as not reliable with this shader (inferred from the code; see open questions). |
| `MoteGlow` | glowing eyes, queue 3070 | additive glow, colour and pulse via `material.color`. |
`new Material(shader) { mainTexture = tex, renderQueue = q }`; a copy with other alpha: `new Material(bodyMat)`.

Altitudes (y of the vertices / TRS position):
- on the water surface: `AltitudeLayer.TerrainScatter.AltitudeFor() + 0.0036` (swell layers, +0.0001 steps),
  `+ 0.0045` whirlpool, `+ 0.0062` whale silhouette (`yDark`), `+ 0.03` tsunami;
- above the water: `AltitudeLayer.Pawn.AltitudeFor() + 0.35` (`yBright`, the surfaced body), `+ 0.4` more when
  airborne, eyes `+ 0.006` above the body;
- overhead: `AltitudeLayer.MoteOverhead.AltitudeFor() + 0.2` (waterspout).
Queues 2508..2516 keep water effects in a fixed order among themselves; 3059..3070 for things out of the water.
Small y offsets (0.0001..0.002) are also used to order layers.

Meshes:
- Simple sprite: `Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, Quaternion.LookRotation(forward),
  new Vector3(across, 1f, along)), mat, 0)` (`LeviathanDrawer.DrawQuad`: texture v runs along `forward`); spinning
  ones use `Quaternion.AngleAxis(angle, Vector3.up)`.
- Body strip: `N = 56` spine samples, 2 vertices each, `tris` built once; per frame `mesh.Clear(); mesh.vertices = v;
  mesh.uv = uv; mesh.colors32 = col; mesh.triangles = tris; mesh.RecalculateBounds();` on meshes created with
  `new Mesh(); MarkDynamic()`. Width profile from two arrays (`WS` / `WW`, smoothstepped) via `WidthAt(s)`. Jaw gape and
  body sway are vertex animation in `BuildMesh`. Under-water part = the same strip with a dark texture at `yDark`;
  the surfaced part is drawn again in full at `yBright` up to `surfaceLen`.
- Area with per-vertex alpha: `Tsunami.Build(Mesh, Map, Vector2[] corners, float y, float step, VertexFn fn)`: a
  vertex grid over the bounding box CLIPPED TO `Bands.SeaRect`, each vertex gets uv and alpha from a delegate, fully
  transparent quads are left out, step grows until under 30000 vertices.
- Map-wide layer: `SectionLayer_OSSwell : SectionLayer` (auto-discovered), `relevantChangeTypes =
  (ulong)MapMeshFlagDefOf.Terrain`. `Regenerate()` builds per-SECTION sub-meshes (`GetSubMesh(material)`, then
  `verts / colors / uvs / tris`, `FinalizeMesh(MeshParts.All)`) only over sea-water cells inside `fieldRect` (the sea
  band) and at least 2 cells off land; `DrawLayer()` calls `SwellField.FrameUpdate(map)` once per frame. The motion is
  in `material.mainTextureOffset / mainTextureScale / color`, and in one live texture.
- Live texture: `Texture2D(w, h, RGBA32, false)`, `wrapMode = Clamp`, `filterMode = Bilinear`, at most 512 px on the
  long side (`K = min(2, 512 / maxDim)` texels per cell), repainted at most every 2nd frame with
  `SetPixels32(Color32[])` + `Apply(false, false)`; only each swell's own bounding rows are touched.

Lessons recorded in comments:
- One texture direction per MAP, not per section: sections rebuild at different moments and each baked the live
  heading, so the pattern jumped at every 17-cell section edge ("square blocks with seams"). `BakedVector(map)` plus
  `map.mapDrawer.RegenerateLayerNow(typeof(SectionLayer_OSSwell))` when the heading has turned 18 degrees.
- Distance fields must be near-Euclidean (chamfer 3-4): a 4-neighbour step count drew squares around every island.
- Wrap modes: `Repeat` for anything scrolled or tiled (chop, foam streaks, churn, lane), `Clamp` for one-shot sprites
  and the live texture (`Finish()` = Clamp + Trilinear + mipmaps, `Apply(true, false)`). Tiling textures sample a 64x64
  noise table with `& 63` so they are seamless.
- Visual time: `Time.realtimeSinceStartup` for things that may keep moving while paused (pulses, sway); `dt *
  TickRateMultiplier` (0 when paused, `dt = min(Time.unscaledDeltaTime, 0.1f)`) for things that must freeze and follow
  game speed (churn scroll, ripple clock, whirlpool spin).
- Cross-fade with RimWorld: Waves' own near-shore tint: swell alpha rises from 3 to 17 cells off the coast.
- Texture painting toolkit already written (private statics in `LeviathanDrawer`): `VNoise`, `Fbm`, `S(a, b, x)`
  smoothstep, `Finish`, `Blob`, `Paint`, `Scar`, `Gash`, `Tooth`, `RippleTex`, `RingTex(bool churn)`, `GlowTex`,
  `FoamTex`, `PathTex`; textures 64..256 px, the body 256 x 1024. They are private: a shared drawing helper for the
  anomalies should re-expose equivalents rather than making 21 copies.
- Cost: all textures are generated on first draw (`Ensure`), on the main thread. The whale's set is a visible hitch
  once. 21 anomalies must generate lazily per anomaly, and may be better served by PNG files (5.2).

---------------------------------------------------------------------------------------------------------------------

## 5. Audio and art generation

### 5.1 Sounds

There is no ffmpeg and no audio tool: every sound is synthesized by a small C# program that writes 16-bit PCM WAV.
| Generator | How it is run | Output |
|---|---|---|
| `Source\AudioGen\LeviathanAudio.cs` | `csc LeviathanAudio.cs && LeviathanAudio.exe <outDir>` (plain framework csc, console exe) | `Sounds\OpenSeas\Leviathan\Wail1-3, Roar1-2, Groan1-2, Splash, Slam .wav` (22050 Hz mono) |
| `Source\AudioGen\TsunamiAudio.ps1` | `powershell -ExecutionPolicy Bypass -File TsunamiAudio.ps1 <outDir>` (`Add-Type -TypeDefinition @'...'@` C# class, then a loop calling it) | `Sounds\OpenSeas\Tsunami\Roar1-2.wav` (32000 Hz stereo, 6 s) |
| `Source\AudioGen\ParryAudio.ps1` | same pattern | `Sounds\OpenSeas\Parry\Clash1-3.wav` (44100 Hz mono) |
Toolkit in `LeviathanAudio.cs`: `Smooth`, `Env(t, len, attack, release)`, `Formant(f, center, width)`, `OnePole`,
`Biquad.Band / Low / High`, `Noise()`, a Schroeder `Reverb(dry, wet, decay, damp)` (4 combs + 2 allpasses, 3.5 s tail),
`Save(path, double[])` (normalize to 0.89, trim silent tail, 400-sample fade, RIFF header by hand). Voices: harmonic
stacks with moving formants (wail), distorted growl + noise (roar), creaks (groan). The .ps1 form is the handier one
(one file, no exe left behind); PowerShell 5.1's `Add-Type` compiles C# 5 too.
WAV header as written everywhere: `RIFF, 36 + bytes, WAVE, fmt , 16, (short)1, (short)channels, SR, SR * blockAlign,
(short)blockAlign, (short)16, data, bytes`.

SoundDef pattern (`Defs\Leviathan.xml`, `Tsunami.xml`, `Parry.xml`):
```xml
<SoundDef>
  <defName>OS_Leviathan_Roar</defName>
  <context>MapOnly</context>
  <maxVoices>2</maxVoices>
  <subSounds><li>
    <onCamera>true</onCamera>                         <!-- whole map hears it; omit for positional + <distRange> -->
    <grains>
      <li Class="AudioGrain_Clip"><clipPath>OpenSeas/Leviathan/Roar1</clipPath></li>
      <li Class="AudioGrain_Clip"><clipPath>OpenSeas/Leviathan/Roar2</clipPath></li>
    </grains>
    <volumeRange><min>90</min><max>100</max></volumeRange>
    <pitchRange><min>0.85</min><max>1.0</max></pitchRange>
    <repeatMode>NeverTwice</repeatMode>
  </li></subSounds>
</SoundDef>
```
`clipPath` is relative to `Sounds\`, no extension. Played with `sd.PlayOneShotOnCamera(map)` (guarded by
`Find.CurrentMap == map`), or with a volume: `SoundInfo info = SoundInfo.OnCamera(MaintenanceType.None);
info.volumeFactor = v; sd.PlayOneShot(info);`, or positional: `sd.PlayOneShot(new TargetInfo(cell, map))` with
`<distRange><min>10</min><max>60</max></distRange>`. No sustainers are used anywhere in the mod; continuous sound is
the FightMusic technique (2.15). Music files live in `<mod>\Music\*.mp3` (outside the game's content system).

### 5.2 Images

`Source\AudioGen\OceanIcons.ps1` (and the older `OceanIcons.cs`) draw PNGs with `System.Drawing` (GDI+): 128 px
bitmaps, `Graphics` with anti-aliasing, `GraphicsPath`, `PathGradientBrush`, saved with
`$b.Save(path, [System.Drawing.Imaging.ImageFormat]::Png)`. Run as
`powershell -ExecutionPolicy Bypass -File OceanIcons.ps1 <Textures\OpenSeas dir>`. This is the only "image editor" on
the machine: codex portraits, item sprites, building sprites and creature sprite sheets for the anomalies would be
made the same way (one script per anomaly, per-pixel `LockBits` painting if GDI+ primitives are not enough).

---------------------------------------------------------------------------------------------------------------------

## 6. Conventions

- Names: namespace `OpenSeas`; packageId `local.openseas`; Harmony id `"local.openseas"`; every defName starts `OS_`
  (`OS_Leviathan`, `OS_Leviathan_Roar`, `OS_SwimExhaustion`, `OS_SeaFog`, `OS_CallTheSwell`, `OS_HeartOfTheSea`);
  XML classes are fully qualified (`OpenSeas.LeviathanPawn`, `OpenSeas.SeaWeatherExtension`).
- Folders: `Defs\<Feature>.xml` (one file per feature, comments explaining intent), `Patches\<Feature>.xml`,
  `Textures\OpenSeas\<Group>\<Name>.png` (referenced as `OpenSeas/<Group>/<Name>`),
  `Sounds\OpenSeas\<Group>\<Name>N.wav`, `Music\*.mp3`, `Source\<Feature>.cs`, `Source\AudioGen\*` (generators, not
  compiled in), `1.7\Assemblies\OpenSeas.dll`. `LoadFolders.xml`: `<v1.7><li>/</li><li>1.7</li></v1.7>`.
  `About.xml`: supportedVersions 1.7, depends on Harmony, `loadAfter` brrainz.harmony, patrickschwarzer.waves,
  OELS.VehicleMapFramework, OELS.MapVehicles.OceanExpansion, local.seafaringfix. Its description is the user manual
  (features, settings, dev actions) and is kept up to date.
- Comment style: every file opens with a plain-prose block that says what the player experiences and why, before any
  code; inline comments explain intent and past failures ("an earlier version ... which killed its waves"); no XML doc
  comments, no regions. Section rulers: `// ---------------- title`.
- Logging: prefix `"[Open Seas] "`. One summary line at startup. Per-tick and per-frame code is wrapped in try/catch
  with `Log.ErrorOnce(msg, key)`; keys in use: 81223001, 002, 003, 010, 011, 020, 040, 041, 050, 060 (per-thing errors
  use `thingIDNumber ^ const`). Evidence lines are logged once on purpose (band layout, deep-water walkability, sea
  life counts, whale arrival with head position and part count).
- Optional mods are never referenced: `AccessTools.TypeByName("Ns.Type")` (null when absent) ->
  `AccessTools.Method / Field / Property` -> null checks -> `Invoke`, or `Delegate.CreateDelegate(typeof(Func<...>), mi)`
  for hot paths; Defs by `DefDatabase<T>.GetNamedSilentFail("defName")`; loose matching by type or package name where
  mods differ (`GetType().Name.Contains("SwimHeight")`, `FullName.StartsWith("VehicleMapFramework")`,
  `PackageId.ToLowerInvariant().Contains("strangeseas")`, game condition defNames compared as strings). Everything
  degrades to a sensible default (`return 0f`, `return false`, feature note "not loaded").
- No `[DefOf]` classes of its own; vanilla `XxxDefOf` are used; own defs are fetched by name and cached in a static.
- Saving: `IExposable` data classes with `Scribe_Values.Look(ref f, "f", default)`; lists with `Scribe_Collections.Look`
  (`LookMode.Deep` for own data and held things, `Reference` for spawned things, `Value` for parallel int lists), all
  null-repaired in `PostLoadInit`. Static per-map caches are keyed by `map.uniqueID` and dropped in `MapRemoved`.
- Tuning philosophy stated in `Events.cs`: "Kept mild on purpose: a little fun challenge, never a colony-ender"
  (the whale is the exception). Rarity is expressed as MTB days divided by a 0..2 setting.

---------------------------------------------------------------------------------------------------------------------

## 7. SeafaringFix (`Mods\SeafaringFix\Source\Fix.cs`, namespace `SeafaringFix`, Harmony id `local.seafaringfix`)

Loaded before Open Seas. Same style (one `Mod` ctor calling `X.Patch(h, notes)` for `Swimming, BoardingOrders,
DeckOrders, BoardingSpots, OpenSea, PirateShip, DeckCombat, NormalSea, InhabitAtSea, SeaDepths, HullReach, HullBlocks,
InstantBoarding`). Its build.sh is the same minus `Waylith`. What a sea creature must know:

- `NormalSea`: on sea maps (`NormalSea.IsSeaMap(map)`: raft-mod sea generator, water-covered tile, island mutator;
  NOT plain coasts, unlike `Sea.IsSeaMap`) the game's own deep water (`WaterDeep`, `WaterOceanDeep`) is STANDABLE with
  path cost 75 (transpiler on `PathGrid.CalculatedCostAt` -> `SeaPassability` / `SeaPathCost`). So any walking pawn,
  including a hostile entity with normal AI, can path across the open sea there. Idle behaviour keeps out of it
  (wander, flee, gathering / marriage spots, self-shutdown, map-gen animal spawns are transpiled). The raft mod's
  `MVO_Water*` terrains are converted to normal water. On a coast map that Open Seas calls sea but SeafaringFix does
  not, deep water stays impassable unless Waves' swimming makes it walkable.
- `SeaDepths.Underwater(Pawn)`: in deep water on such a map, not flying, not dead, not a vehicle, not wearing the Float,
  and NOT a sea creature. Then Ocean Overhaul's drowning giver (`Mermaid.HediffGiver_AC_Drowning.OnIntervalPassed`,
  prefix) adds `DrowningDelta(1, waterBreathing)` (0.02 x (1 - water breathing) per check). "Sea creature" =
  non-humanlike whose kind or race has the raft mod's `AquaticCreature` extension, any `Depths.*` extension on the
  kind, `Depths.SwimStyle` on the race, or a `SwimHeight` comp. The giver only runs for races that list it in a
  `HediffGiverSetDef`; a race with `<hediffGiverSets Inherit="False" />` (the whale) never drowns.
- `HullBlocks`: the water cells under a raft or ship are impassable for walkers and swimmers (not fliers), updated
  every 30 ticks. A swimming creature cannot path under a hull; it goes around or has to board.
- `Boats` (public static, reachable by reflection as `SeafaringFix.Boats`): `bool OnBoat(Pawn)` (on a sea vehicle's
  deck map or in its seats), `bool IsDeckMap(Map)`, `bool TryGetVehicleOfMap(Map, out object vehicle)`,
  `bool IsSeaVehicle(object)`. People aboard a ship with a deck are on the deck's own Map: they are not in the sea
  map's `mapPawns`, cannot be found by radial searches on the sea map, and are hit only through the vehicle pawn
  (which IS on the sea map) unless code deliberately crosses maps.
- `Swimming.Look(Pawn)` / `InDeepWater(Pawn)`: pawns in deep water are drawn head-only (helmets and gear kept).
- `HullReach`, `DeckCombat`: melee and shooting work between deck and water; a creature in the water next to a hull
  can be punched from the deck.
- `OpenSea`: the raft mod's deep water counts as safe for moving, dangerous for idling.

---------------------------------------------------------------------------------------------------------------------

## 8. What the existing sea does to an anomaly pawn today

Assume an anomaly race with an Anomaly flesh type (so `RaceProps.Animal == false`, `Humanlike == false`).
| System | Touches it? | Why / how to change |
|---|---|---|
| Ordinary swells, ordinary whirlpools, cross-swell nudges | No | `Mover.Pushable` only takes vehicles, `Animal` or `Humanlike` pawns. |
| Tsunami | YES (blows, stun, carried up to 36 cells) | `Tsunami.Hit` skips only dead / `Favor.Untouched` / `LeviathanSea.IsPart` / `Mover.IsFish`. |
| Waterspout | YES | same exclusion list plus fliers. |
| Deep whirlpool (favored's ability, eye kills) | YES | targets every Pawn in water except untouched / whale parts. |
| Devil Whale | YES: it can be provoked by it (`InPath`), pick it as target, bite and hurl it | exclusions are parts, dead, fliers, `IsFish`. |
| Surfaced predators (`Surfacing.Hunt`) | YES if it is in sea water and not much bigger | exclusions: parts, vehicles, fliers, surfaced, fish. |
| Item drift | YES when downed far out (carried off the map = lost to the world) | `ItemDrift.Tick`. |
| Swimmer's exhaustion | Only if Waves limits it | driven by Waves' `Swimming.Limits`. |
| Waves "send ashore" | Probably, if it walks into deep water with normal AI | needs `WavesApi.AddStaysInWater(Func<Pawn, bool>)`. |
| Ocean Overhaul drowning (via SeafaringFix) | YES if its race has the drowning giver | `<hediffGiverSets Inherit="False" />`, or one of the "sea creature" markers. |
| ISEKAI ranks | YES unless stripped | see `StripIsekaiRanks`. |
The single switch that would exempt an anomaly from tsunamis, spouts, the whale, predators and drift at once is
`Mover.IsFish(Pawn)` (it consults `SeaLife.IsAquaticKind`). Proposal: the anomaly core gets one line there (or in
`SeaLife.IsAquaticKind`): "also aquatic when the kind / race carries the anomaly extension with `rideTheSea = true`".
`LeviathanSea.IsPart(Thing)` is a type test (`t is LeviathanPawn || t is LeviathanSegment`): do NOT subclass those
types to inherit the exemptions; their overrides call into the whale's state machine (`Hurt`, `Wounded`, `Slain`).

---------------------------------------------------------------------------------------------------------------------

## 9. Recommended layout so that many agents can each build ONE anomaly in parallel

Goal: after one "core" pass, an anomaly is exactly a set of NEW files; no agent edits a file another agent touches.

### 9.1 Files

```
Source\Anomalies\Core\            written once, before the fan-out, by one agent; frozen afterwards
    AnomalyCore.cs                boot (Harmony id "local.openseas.anomalies"), registry, shared predicates, soft links
    SeaAnomalyDef.cs              public class SeaAnomalyDef : Def  (one per anomaly, in that anomaly's own XML)
    SeaAnomalyWorker.cs           abstract class; one subclass per anomaly (the per-map behaviour + state)
    AnomalySea.cs                 the ONE MapComponent: owns the workers of the map, ticks, draws, saves, rolls arrivals
    AnomalyWorld.cs               GameComponent: world-level memory (seen, studied, contained, escaped, grudges)
    AnomalyDraw.cs                shared drawing kit (noise, Fbm, smoothstep, Finish, DrawQuad, strip mesh, ring / churn / glow textures, night tint)
    AnomalySound.cs               Play / PlayAt / volume, and a generic ambience mixer (the FightMusic technique)
    AnomalyPawns.cs               puppet-pawn kit: inert think trees, spawn / place / discard, segment hitboxes, damage forwarding
    SanityBridge.cs               the only place that talks to VAE Insanity (reflection, no-op when absent)
    Containment\*.cs              the waterlocked vault and the other containment methods
Source\Anomalies\<Name>.cs        ONE file per anomaly (any helper types inside it)
Defs\Anomalies\_Core.xml          abstract bases shared by all (written with the core)
Defs\Anomalies\<Name>.xml         everything XML for one anomaly: SeaAnomalyDef, ThingDef(s), PawnKindDef(s), HediffDefs, SoundDefs, codex entry ...
Patches\Anomalies\<Name>.xml      only if that anomaly needs an XML patch (use MayRequire / PatchOperationFindMod)
Textures\OpenSeas\Anomalies\<Name>\...
Sounds\OpenSeas\Anomalies\<Name>\...
Source\AudioGen\Anomalies\<Name>Audio.ps1, <Name>Art.ps1     generators (never compiled into the DLL)
Design\...                        briefs and specs
```
RimWorld loads Defs, Patches, Textures and Sounds from subfolders recursively, so no index file is needed.

### 9.2 Rules that make it collision-free

- Namespace `OpenSeas.Anomalies` for everything new. Every type declared in `<Name>.cs` is either nested inside the
  worker class or starts with the anomaly's name (`Gloamwake_Worker`, `Gloamwake_Pawn`, `Gloamwake_Debug`): two files
  must never declare the same type name. Same for defNames: `OS_<Name>` for the main defs, `OS_<Name>_<What>` for the
  rest (matches `OS_Leviathan_Roar`), and for `Log.ErrorOnce` keys: give each anomaly a block, e.g.
  `81224000 + 100 * index + n` (existing keys are 812230xx).
- Discovery needs no registration list:
  - behaviour: `SeaAnomalyDef` has `<workerClass>OpenSeas.Anomalies.<Name>_Worker</workerClass>` (a `Type` field); the
    core iterates `DefDatabase<SeaAnomalyDef>.AllDefsListForReading` and `Activator.CreateInstance(def.workerClass)`.
    (Alternative without a custom Def: `GenTypes.AllSubclassesNonAbstract(typeof(SeaAnomalyWorker))`, as the game
    itself does for components.) Custom Def classes load from XML as
    `<OpenSeas.Anomalies.SeaAnomalyDef>...</OpenSeas.Anomalies.SeaAnomalyDef>`.
  - per-pawn data: a `DefModExtension` (`SeaAnomalyExtension`) on the ThingDef / PawnKindDef, read with
    `def.GetModExtension<T>()` (the `SeaWeatherExtension` pattern);
  - debug actions: each file has its own static class with `[DebugAction("Open Seas: anomalies", "...")]` methods
    (found by attribute scan);
  - thing classes, comps, hediff comps, mental states, think nodes, job drivers: referenced from that anomaly's XML
    by full type name;
  - if an anomaly really needs its own Harmony patch, it exposes `public static void Patch(Harmony h, List<string>
    notes)` on its worker class and the core calls every such method it finds by reflection at boot (one loop, each
    call in its own try/catch), so a broken patch in one anomaly cannot stop the others.
- ONE MapComponent for all 21 (`AnomalySea`), not 21 MapComponents: a MapComponent subclass is instantiated on every
  map of the game (deck maps included) and ticked every tick. `AnomalySea` keeps `List<SeaAnomalyWorker> active`
  (saved with `Scribe_Collections.Look(ref active, "active", LookMode.Deep)`, each worker `IExposable` and holding a
  `SeaAnomalyDef def` saved with `Scribe_Defs`), returns immediately when the list is empty and the periodic roll is
  not due, wraps each worker's `Tick` / `Draw` in its own try/catch, and calls `Draw` only when
  `Find.CurrentMap == map`. Deep-saved polymorphic workers need a public parameterless constructor (the saved node
  carries the concrete class name); the core re-attaches `sea` after loading and drops null entries (a worker whose
  class no longer exists). Suggested worker surface (C# 5):
  ```csharp
  public abstract class SeaAnomalyWorker : IExposable
  {
      public SeaAnomalyDef def; public AnomalySea sea; public Map Map { get { return sea.map; } }
      public virtual bool CanArrive(Map map) { return true; }      // sea map, latitude, depth, weather, time of day ...
      public abstract void Arrive(IntVec3? near);                  // also used by the debug action
      public abstract void Tick(int tick);                         // called every tick while active
      public virtual void Draw() { }                               // per frame, current map only
      public virtual bool Done { get { return false; } }           // core removes it
      public virtual void Notify_PawnDamaged(Pawn part, DamageInfo dinfo) { }
      public virtual void ExposeData() { Scribe_Defs.Look(ref def, "def"); }
      public virtual void PostLoad() { }                            // rebuild unsaved things
  }
  ```
- Edits to existing shared files, all made once by the core agent and nobody else:
  1. `build.sh`: include the subfolder (9.3);
  2. `Mover.IsFish` or `SeaLife.IsAquaticKind`: the exemption hook of section 8 (one line);
  3. optionally `Main.cs`: one settings field + one slider ("Aquatic anomalies: NN%") and, if preferred over a
     static-constructor boot, one line `Anomalies.AnomalyCore.Patch(h, notes);` in the ctor;
  4. `About.xml` description at the very end (user manual).
  If even those are to be avoided: boot from `[StaticConstructorOnStartup] static class AnomalyBoot` with its own
  Harmony instance, keep anomaly settings in a second `Mod` subclass in the same assembly (its own
  `ModSettings` and settings page "Open Seas: anomalies"), and exempt pawns by other means. The four small edits are
  cleaner.

### 9.3 build.sh (proposal; not applied)

Replace the trailing `*.cs` with:
```sh
  -out:"$OUT" $R -r:"$H" *.cs '-recurse:Anomalies\*.cs'
```
Checked with the same `csc.exe` from Git Bash on dummy files:
- `'-recurse:Anomalies\*.cs'` (single-quoted) compiles `Anomalies\*.cs` and every folder below it (so
  `Anomalies\Core\Containment\X.cs` is included);
- unquoted `-recurse:Anomalies\*.cs` silently matches nothing (sh eats the backslash);
- `-recurse:*.cs` from `Source\` must NOT be used: it pulls in `AudioGen\*.cs` (stand-alone programs with `Main`);
- passing `./Anomalies/X.cs` style paths (e.g. from `find`) is mangled on the way to csc; keep the wildcard form.
For that reason generators stay under `Source\AudioGen\` (or anywhere outside `Source\Anomalies\`).
No new reference is needed: the Anomaly DLC's types are in `Assembly-CSharp.dll`; VAE Insanity and every other mod
stay reflection-only.
One compile error anywhere fails the whole DLL. So that 21 agents do not block each other, each should test-compile
its own file against the frozen core to a throw-away output OUTSIDE the mod (same flags and references as build.sh,
sources `*.cs 'Anomalies\Core\*.cs' ... Anomalies\<Name>.cs`), and only the integrator runs the real build.

### 9.4 Three body plans an anomaly can choose from

| Plan | Model in the code | Good for | Cost / caveats |
|---|---|---|---|
| A. Puppet: invisible pawn(s) + own state machine + procedural drawing | Devil Whale | large, serpentine, shape-changing, partly submerged things; exact telegraphed attacks | most code; must handle save / load of the pawn itself; everything of section 8 applies |
| B. Real pawn with (mostly) vanilla AI, kept in the water | `Surfacing` / Call of the Deep | stalkers, packs, things that can be captured, studied, held on a platform | needs aquatic confinement (raft mod's `IsAquatic` postfix + Waves `AddStaysInWater`), drowning exemption, a sprite (PNG) |
| C. No pawn at all: a phenomenon run by the worker | whirlpools, waterspouts, tsunami lane, geysers, flotsam | lights under the water, sounds, wrong tides, things only seen | cannot be shot or contained unless it has a Thing anchor |

---------------------------------------------------------------------------------------------------------------------

## 10. Hooks ready to use for horror design

- Make the sea itself act: `SwellSystem.SpawnFrom(ev, origin, angle, tier, width)`; `ev.whirlpools.Add(new Whirlpool
  { center, radius, clockwise, deep, totalTicks = ticksLeft = n })`; `Tsunami.Warn(ev, soon)` / `Tsunami.Spawn(...)`;
  `ev.surgeUntil / surgeMult`; a static like `LeviathanSea.FightTides` feeding `SwellField.Intensity`; forcing
  `OS_SeaFog` / `OS_GlassySea` (a dead calm before something comes up); `Events.SwellBoost()` already calms the sea
  before a tsunami ("the sea draws back").
- Move victims: `Mover.TryShove`, `Mover.Teleport`, `SwellSystem.Catch` (carried on a crest), stun via
  `stances.stunner.StunFor`.
- Take and return: `Events.sunk` pattern (things held outside the map, returned later at a chosen cell): today only
  for the dead.
- Drown and exhaust: `AC_Drowning` and `OS_SwimExhaustion` via `HealthUtility.AdjustSeverity`, respecting
  `Exhaustion.KeepsAfloat` and `Exhaustion.WaterBreathing`.
- Place by geography: `Sea.Latitude`, `map.mapTemperature.OutdoorTemp`, `SwellField.DistanceToLand` (0..40),
  `SwellField.Intensity` / `SeaWeather.SwellFactor` (storm gating: the whale needs factor >= 1.7), time of day via
  `map.skyManager.CurSkyGlow`.
- Know who is special: `Favor.Has`, `Favor.Blessed`, `OceanWorld.Get.leviathanScarred / leviathanSlain`.
- Sound and screen: one-shots on camera with volume, positional one-shots, camera shake, a live-mixed ambience with a
  low-pass that tracks "under water", music ducking.
- Seen but not there: silhouettes at `TerrainScatter` altitude under the swell layers, ripples and wakes with no body,
  glowing eyes (`MoteGlow`), telegraph rings, `FleckMaker.WaterSplash` bubbles.
- Containment-relevant physics already in the world: a structure in the sea takes tsunami building damage at full
  energy (60..160 per hit, x0.45 for full-fill walls, x0.6 energy under a roof, x0.25 under thick rock), heavy swells batter
  vessels moored to it, terrain laid over water becomes "shore" for every distance-to-land rule, and hull cells are
  impassable to swimmers. Breach conditions can be tied to sea state instead of invented from nothing.
