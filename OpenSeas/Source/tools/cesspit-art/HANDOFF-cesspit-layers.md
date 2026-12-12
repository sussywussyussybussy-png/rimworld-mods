# Make every cesspit layer look like what it says it is

You are working on **Open Seas**, a RimWorld 1.7 mod. It has a "cesspit": a stack of 94 layers, each a place sunk whole under the sea (a drowned kitchen, a boatyard, an ice-cream parlour...). Every layer has a written description that promises furniture, rooms and life. Most layers deliver none of it. They are generic generated shapes: endless rows of corridors, grids of empty squares, the same nave or looping circle reused, and the layer's one "feature" building scattered at random, often outside the walls. The player's words: "emptiness, sadness", "lacks soul and design", "it's literally all of them".

**Your job:** go through the layers one by one. For each, read its description and build what it promises: a believable floor plan with walls, doors and rooms, and the furniture the description names, placed **inside** those rooms where it belongs. Make new furniture art where it's missing. Keep every existing mechanic working.

---

## Where things are

- **Live mod folder (edit here):** `D:\SteamLibrary\steamapps\common\RimWorld\Mods\OpenSeas`
  - C# source: `Source\*.cs` (C# **5** only: no `?.`, no `$""`, no `nameof`, no expression-bodied members, no `out var`).
  - **Defs:** edit `Source\staged\files\Defs\Cesspit.xml`. NOT `Defs\Cesspit.xml`; `install.ps1` overwrites that copy.
  - **New textures:** `Source\staged\files\Textures\OpenSeas\Cesspit\Features\<Name>.png`
  - **Art and def tools:** `Source\tools\cesspit-art\`
    - `furniture_base.py`: drawing helpers.
    - `example_printworks.py`: a worked example.
    - `make_feature_defs.py`: appends feature ThingDefs and zeroes a layer's random feature count.
- **Git repo:** worktree on branch `cooking-update` at `C:\Users\ripan\AppData\Local\Temp\claude\s\896822010951\scratchpad\cu-wt`. Its files are under `OpenSeas\...`; the main checkout is `D:\RimWorldModsRepo`.
  - If that worktree has gone, recreate it: `git -C D:/RimWorldModsRepo worktree add <somewhere durable> cooking-update`.
  - The worktree uses LF line endings and the live files use CRLF, so a byte compare flags every file. Use `git diff` after copying.

## The code you will touch

**Layer descriptions.** They live in `Source\PitBiomes.cs`, as lines like:

```
new PitBiome(9, -1, "Kitchen", "the drowned kitchen", "<description>"
```

The third argument is the layer's **key**. Read the description: it is the spec.

**Each layer's own mechanics.** Most layers have a `Source\Pit<Something>.cs` with `public const string Key = "<key>"`.
- Its header comment describes everything that happens on the layer.
- Its `...Def` constants name the feature buildings the mechanics look for, e.g. `PitBakery.OvenDef`, `PitHospital.BedDef`, `PitLido.BoardDef`.
- **Keep these working.** Place those defs yourself, inside the right rooms.
- Read the mechanic before moving its building. For example:
  - The lido lays its pools east of each diving board.
  - The toyshop used to spawn its own rocking horse. A check now skips that if the layout already placed one.

**`Source\PitLayouts.cs`:**
- `LayBase(p, key)` (around line 805) is one `case "<key>": SomeLayout(p); return true;` per layer.
  - Layers still on a generic shape call `Rows`, `Complex`, `Lattice`, `Maze`, `Courtyards`, `Nave`, `Domes`, `Wheel`, `Canal`, `Hulls`, `Garden` and so on.
  - Replace that call with a new `static void <Place>Layout(PitPlan p)`.
- `Extras(p, key)` (around line 214) adds small touches after the base layout.
  - If a layer's Extras scatter things at random (posts, rings of wall, pads), they will land in the wrong places once there is a real building.
  - Replace that case with a comment: `// (<Key>: its own layout places the real things now)`.

**Layers already redone (copy their style):**

| Layout | Layer |
|---|---|
| `Theatre` | theatre |
| `Auditoria` | cinema |
| `Furnish` / `Launderette` / `Classroom` / `FireRoom` / `DairyRoom` | room-by-room furnishing on top of `Complex` |
| `BarberRooms` | barber's shop |
| `Yards` | pigeon loft |
| `BreweryLayout` | brewery |
| `BallroomHall` | ballroom |
| `Alley` | bowling alley |
| `WishingFloor` | wishing floor |
| `TownHallLayout` | town hall |
| `PostOffice` | post office |
| `HotelLayout` | grand hotel |
| `Bathhouse` | bathhouse |
| `Observatory` | observatory |
| `ExchangeLayout` | telephone exchange |
| `SmithyLayout` | smithy |
| `BakeryLayout` | bakery |
| `HallLayout` | drowned hall |
| `LidoLayout` | lido |
| `ToyshopLayout` | toyshop |
| `HospitalLayout` | cottage hospital |
| `PrintworksLayout` | printing works |

**Helpers you can use:**

| Helper | What it does |
|---|---|
| `p.W`, `p.H` | map size |
| `p.mid` | the hole in the middle; always keep it open |
| `p.main`, `p.hi`, `p.lo`, `p.pool` | the layer's floors |
| `p.Floor(c, t)` | sets the floor |
| `p.Wall(c)` | places a wall |
| `p.Clear(c)` | removes a wall |
| `p.Solid(c)` | whether the cell is a wall |
| `p.Box(rect, built, floor, doors, broken)` | a room with random doors |
| `Walls(p, rect, floor)` | a room with no doors |
| `Gap(p, cell, alongX, width)` | cuts a doorway |
| `p.Disc(center, r, act)` / `p.Ring(center, r, gaps, gapCells, act)` | runs `act` on the cells of a filled disc / a ring |
| `p.NoiseFloor(f)` | fills the floor with noise patches of the layer's three floors |
| `p.Rim(4f)` | the rock rim round the edge; end every layout with it |
| `Centred(p, w, h)` | a rect centred on the hole |
| `Complex(p, roomW, roomD, corridor)` | bands of rooms; each is recorded in `p.rooms` / `p.roomDoorNorth` for furnishing afterwards |
| `F("Name")` | `ThingDef` `OS_PitFeature_Name`, or the full defName if it starts with `OS_` |
| `Put(p, def, x, z)` | spawns only on a free, standable, non-middle cell |
| `PutBig(p, def, c)` | the same for multi-cell things |
| `Along(p, def, rect, step, chance)` | spaces things along the inside walls of a rect |
| `Post(p, c)` | a column |
| `p.Slot(c)` | marks a cell where the layer's random features go first |

**Random features.** After the layout, `GenStep_CesspitLayer` (in `CesspitDive.cs`) places the layer's `<feature>` def `<features>` times: first in `p.slots`, then **anywhere open**. That "anywhere" is why things end up outside the buildings. When your layout places the feature itself, set that layer's `<features>` to `0` in `Source\staged\files\Defs\Cesspit.xml` (`LAYERS_TO_ZERO` in `make_feature_defs.py` does this).

## New furniture

- Draw it with `furniture_base.py`. Copy `example_printworks.py` and change the drawings. The style:
  - 128×128 flat shapes with a dark outline (the `OL` colour);
  - top-down or three-quarter view;
  - readable at small size.
- Run it:

  ```
  python mything.py "D:/SteamLibrary/steamapps/common/RimWorld/Mods/OpenSeas/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
  ```

  Then **look at the PNGs** (paste them into a contact sheet and view it) before using them.
- Add the defs with `make_feature_defs.py` (edit `ITEMS`, run it with the path to `staged\files\Defs\Cesspit.xml`). It also checks the XML still parses.
- **Descriptions are one flavour paragraph** in the voice of the existing ones: concrete, quiet, a little sad or strange, about this drowned place. Read a few existing `OS_PitFeature_*` descriptions first.
- **Reuse before you draw.** Furniture that already exists:
  - Locker, SchoolDesk, LaunderetteBench, FoldingTable
  - GearRack, HoseReel, BunkBed
  - SlateShelf, ButterChurn, ButterWorker, Separator, PailRack, CheeseShelf, MilkChurn
  - NestBoxes, CornBin, RaceBasket, RaceClock
  - Copper, MashTun, CoolingTray, CaskRack, Dray
  - PinDeck, BallReturn, BallRack, ShoeRack
  - CouncilBench, MayorChair, Counter, TownClock
  - ParcelScales, SortingTable, MailSacks
  - HotelBed, Wardrobe, Nightstand, PottedPalm, Armchair
  - WallPhone, HighStool, SupervisorDesk, DirectoryShelf
  - Forge, Bellows, QuenchTrough, ToolRack
  - BreadShelf, KneadingTrough, FlourSacks, BakeryScales
  - ClockPole, Turnstile, CafeTable, SunLounger, DollsHouse, TrainTable
  - DripStand, WardScreen, DispensaryShelf, MatronDesk, Trolley
  - TypeCase, InkSlab, Guillotine, PaperBales, ImposingStone
  - BarberMirror, TheatreSeats, CinemaScreen

  Plus every layer's own feature (`grep '<defName>OS_PitFeature_' Source/staged/files/Defs/Cesspit.xml`). **Don't reuse a piece where its label would be wrong:** a "council bench" in a bathhouse reads as a mistake.
- Spawned furniture must be a feature (parent `OS_PitFeatureBase`), never a real usable item or building. That would be free loot.

## How to do one layer

1. Read its description in `PitBiomes.cs` and its `Pit<Place>.cs` header. List what it promises: rooms, fittings, mood.
2. Sketch the plan in words, then make it real:
   - a building (or yard, or open-air site) of believable proportions, centred on the hole;
   - rooms that make sense for the place: shop front and back room, hall and side rooms, yard and sheds;
   - doors where people would walk;
   - furniture on the walls and in sensible rows;
   - aisles you can walk;
   - a little disorder: some pieces missing or toppled, a 5–15% chance to skip.
3. Place the layer's own mechanic buildings inside the plan, in the room where they belong.
4. Replace its `LayBase` case, neutralise any scattering `Extras` case, and set `<features>0</features>` if you now place the feature yourself.
5. Draw any missing furniture and add its defs.
6. Build (below). Fix errors. Expect about 24 warnings: those are normal.

Go in batches of 3–6 layers, then build, stage and commit each batch.

## Build, install, commit

- **Build:**

  ```
  cd /d/SteamLibrary/steamapps/common/RimWorld/Mods/OpenSeas/Source && OUT='D:\SteamLibrary\steamapps\common\RimWorld\Mods\OpenSeas\Source\staged\dlls\OpenSeas.dll' sh build.sh
  ```

  (Git Bash; .NET Framework csc, C# 5.) Builds go to `staged\dlls`, never straight into the game's `1.7\Assemblies`.
- **Install:**
  - **Never close or launch RimWorld, and never replace the DLL while it runs.**
  - Check with PowerShell `Get-Process RimWorld*`.
  - Only if it is not running: `powershell -File D:\SteamLibrary\steamapps\common\RimWorld\Mods\OpenSeas\Source\staged\install.ps1`. It copies `staged\files\*` over the mod and the staged DLL into `1.7\Assemblies`.
  - If the game is running, say the build is staged and installs on the next run of `install.ps1`.
- **Commit:**
  1. Copy each changed `.cs` file, `staged\files\Defs\Cesspit.xml` and each new texture into the same path under the worktree's `OpenSeas\Source\...`.
  2. `git -C <worktree> add OpenSeas/Source`.
  3. Commit with a message file (`git commit -F msg.txt`), one commit per batch, listing the layers done.
  4. End the message with `Co-Authored-By: <your model> <noreply@anthropic.com>` if you are Claude.

  **Do not push** unless the player asks.
- You can't test in game. Say so. Layers generate on a new dive, so the player sees the changes after a fresh dive.

## The layers to do

The player called out these first, with their words:

- **Kitchen:** "isn't even a kitchen! It's just corridors with ovens in between."
- **Boatyard:** "looks like the upside-down sea with different lighting and that's it."
- **Ice-cream parlour.**

Then every other made place still on a generic shape:

- **Places and buildings:**
  - library, lost property office, clockworks, nursery, fairground, menagerie
  - railway station, lighthouse, department store, planetarium, greenhouse
  - photographer's studio, roller rink, chemist's shop, tailor's shop, bandstand
  - waxworks, pawnshop, weather station, motor garage, watermill, pottery
  - ropewalk, apiary, canal lock, sunken city, upturned aquarium, egg orchard
- **Grand interiors:** sponge cathedral, salt cathedral, bone choir, field of bells, drowned garden, glass garden, ship graveyard.
  - The ballroom and the drowned hall were both "a copy of the cathedral", so make each of these distinct too.

Last, the natural places (reefs, caves, trenches, vents, lava, ice, kelp, whale fall and so on). Read their descriptions too. Many promise specific landmarks the generic shape never draws. Give each a shape and set pieces that are its own.

The player's verdict on the old state: "almost all layers suffer from the same lack of soul and design." The bar is that a player who reads the description and then looks at the map recognises the place at a glance, and finds the furniture the description promised inside it.
