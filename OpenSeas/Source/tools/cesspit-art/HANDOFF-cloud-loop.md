# Handoff: the endless cesspit improvement loop

You are taking over a long-running loop on the Open Seas RimWorld 1.7 mod (repo `rimworld-mods`, branch
`cooking-update`, everything under `OpenSeas/`). The cesspit is a dive of about 94 layers. Each layer is a generated
map built around a hole, themed on one "place" described in `OpenSeas/Source/PitBiomes.cs` (a drowned hotel, a fair,
a reef, ice, a leviathan and so on). The player wants an endless series of improvement rounds, one after another,
until the cesspit is "PERFECT".

## What the player asked for (in their words where quoted)

- Keep going in rounds, back to back: build, check, commit, next. Don't stop to ask; report only when they speak to you.
- Every layer should be a beautiful, sensible layout (layout matters most), with structures, detail, things you can
  interact with, life, and day/night changes. Each layer should be distinct.
- "EVERY LAYER should serve something besides just fish": loot, harvest or salvage.
- Never break a mechanic.

## Where things stand (rounds 1-163)

- All 94 layers have their own layout (commit 73286c33). Every sweep since then runs all 94 through the harness.
- The improvement rounds since then went mostly to the **59 built layers** (towns, hotel, fair, launderette, farms and
  so on). The **35 natural layers** have had less attention: Reef Kelp Ice Glass WhaleFall Brinicle Twilight Bloom
  Amber Aurora Vents Lava Tar Sulphur Dark Curtain BrineLake Sponges Bone Graveyard Kraken Pearl Mirror Prism Fossil
  Starfall Unbottom Leviathan Hollow Maw DrownedSky Heart Underside Eye Salt.
  Their floor plans are mostly rock by design. Their use comes from the mechanics in `Pit*.cs`, loot and landmarks.
  **Start there.** For each one, find what would make it richer within its description: landmarks, things to
  harvest or salvage, night changes, small structures that fit.
- Last rounds:
  - 155-158 opened dead solid blocks: shut-up terrace houses, the barber's opposite shops, hotel rooms, the
    launderette parade's newsagent.
  - 159 and 161 added night twins: BoardedDoorLit and InnSignLit.
  - 160 added a country inn, field kind 8 in `R3_Farmland` (PitPlaces4.cs).
  - 162-163 added fair shooting galleries and candy-floss stalls, with their lit twins.
- Nothing has ever been tested in the game itself. Only the offline harness checks layouts.

## What you can and cannot do in the cloud

- **You cannot build the mod DLL.** `Source/build.sh` needs RimWorld's and Harmony's DLLs from the player's
  machine. So you can't catch compile errors in files the harness doesn't compile (PitSalvage.cs, PitNightShift.cs
  and others). Write those edits carefully, in C# 5, copying the shape of the neighbouring lines.
- **You cannot run or install the game.** Commit and push to `cooking-update`. The player builds and installs
  locally.
- **You can run the layout harness**, `Source/tools/cesspit-sim/` (read its README.md). It compiles the real
  PitLayouts.cs and PitPlaces*.cs against stubs and draws a PNG per layer. It has only been tried on Windows. Here it
  needs mono (`mcs`, `mono`, libgdiplus for System.Drawing), so install those first (`apt-get install mono-devel
  libgdiplus` or similar). If you can't get it running, say so in every commit message and keep changes
  conservative.
- Art: Python with Pillow. Scripts are in `Source/tools/cesspit-art/`. Look at a PNG by saving a scaled copy and
  reading it as an image.

## Rules (each learned the hard way)

1. **C# 5 only:** no `?.`, no `$""`, no `nameof`, no expression-bodied members, no `out var`. `??` and lambdas are
   fine. Don't add `System.Linq` to a file that lacks it.
2. **Defs go in `Source/staged/files/Defs/`**, never in `OpenSeas/Defs/` (the install overwrites that copy). Put new
   pieces in the layer's own `Cesspit<Layer>.xml`, with `ParentName="OS_PitFeatureBase"` and defName
   `OS_PitFeature_<Name>`. Code refers to it as `F("<Name>")`.
3. **Textures** go in `Source/staged/files/Textures/OpenSeas/Cesspit/Features/<Name>.png`, 128x128 RGBA. A 1x1 piece
   is drawn at about 1.2-1.4; a 3x2 piece uses a square texture at drawSize 3.4. Draw them in the existing style:
   dark outlines, flat colours, a little shadow.
4. **Before adding a piece, check that its name is free** in a separate step, before running any art script: grep
   the defs for `OS_PitFeature_<Name><` and look for the PNG. A duplicate once overwrote someone's art.
5. **Don't reuse a piece where its label would be wrong.** A piece used on more than one layer must not name a place
   in its description. Read a piece's description before reusing it: PubBar says "back-street pub", BarCounter says
   "grand hotel", TeaTable says "station".
6. Descriptions are one flavour paragraph ending "Taken apart: ...". No mechanics in them.
7. **Every new piece gets salvage**: a row in `PitSalvage.cs`, e.g.
   `{ "TapCasks", new[] { Y("WoodLog", 2, 4), Y("@alcohol", 1, 3) } },`. Use base-game defNames or `@alcohol`,
   `@cheese`, `@snack`.
8. **Night twins**: add `new Shift("Day", "DayLit", share, winterOff, null, null),` in `PitNightShift.cs`. The twin
   gets its own def (copy the day piece's size, fillPercent and passability, and add a CompProperties_Glower) and its
   own salvage row. Insert new rows as whole lines after the last one added.
9. **Never night-swap or salvage a piece that drives a mechanic.** Check with
   `grep -l 'OS_PitFeature_X"\|"X"' *.cs`, ignoring PitPlaces*, PitSalvage, PitNightShift and PitLayouts. Any other
   file that names it means hands off.
10. **Leave `Decks.cs` and `PrismAtSea.cs` alone.** They are someone else's work.
11. Don't push to any branch but `cooking-update`. Don't open a PR unless the player asks.
12. **Creature art: the `_east` view faces right** (head to the right); `_north` has the head at the top and `_south`
    is `_north` flipped. Draw the side view head-right, or pass `flip=True` to `save_all`. Check a new creature's
    east view beside an old one (Bowhead, Garibaldi) before committing.
13. **Every creature is a sea creature, whatever animal it started from** (the player, 14 Dec: land animals "without
    anything that makes them appear as aquatic despite being underwater ... Hybridize them with fish features").
    Draw new ones with fins, a fish tail, gills or scales. `marinify.py` adds them to existing art: it reads each
    picture as it was at its BASE commit, so rerunning it starts over. If you redraw a creature that marinify
    covers, draw the fish parts in yourself or rerun marinify on it (after moving BASE past the redraw). The side
    views it skips (`east=False`: upright birds, the clinging indri, the hanging fruit bat, the raised-wing
    butterflies and moths, the dung beetle) need a hand redraw with fins.
    Descriptions say so too: every marinified creature's FishKinds text and def description end with a sentence
    naming its fish parts (tail fin, dorsal fin, gills, scales) as its picture shows them. Write one for any new
    creature that started as a land animal.

## Layout toolkit (PitLayouts.cs / PitPlaces*.cs)

- `Put(p, F("X"), x, z)` places a piece on a free cell. `PutBig(p, def, IntVec3)` places a multi-cell piece.
  `Most(p, def, x, z, chance)` places it with that chance. `Chance(f)` is a random roll.
- `Walls(p, rect, floor)` builds a walled room. `p.Wall`, `p.Rock`, `p.Clear` and `p.Floor(c, terrain)` act on one
  cell. Floors are `p.main`, `p.hi` and `p.lo`.
- `p.doors` is a list of door cells. `ClearDoors` empties the 3x3 round each door. `Gap(p, c, horizontal, width)`
  opens a gap in a wall.
- After a layout, the generator connects every open area to the hole and cuts through whatever is in the way.
  **Keep `connectCut=0`**: a cut means something was boxed in.
- Towns (PitPlacesTown.cs) have districts. A layout sets a static flag (tVillas, tWarehouses, tHighStreet, tSeaside,
  tTheatre, tOffices) before calling T_Around. Farmland is `R3_Farmland` in PitPlaces4.cs, with field kinds 0-8:
  meadow, plough, corn, pasture, barn/farmhouse, orchard, market garden, churchyard, inn.

## A round

1. Pick a layer. Read its description in PitBiomes.cs and its layout function (`grep -n "static void <Key>Layout"`).
   Run it in the harness and look at the picture.
2. Find the weakest thing about it: bare ground, solid dead blocks (`blobs.py`), a missing feature from its
   description, nothing to salvage, no change at night.
3. Make the change. Write any new piece's art and look at it, then add its def and salvage.
4. Check the layer in the harness at sizes 250, 200 and 160 and at a few seeds. connectCut must be 0, and the
   picture must look right.
5. Commit only the files you changed. The message names the change, says what was wrong and what is now there, lists
   the new pieces with their salvage, gives the harness result, and says "Not tested in game.". End it with the
   Co-Authored-By line your harness gives you.
6. Every 10 rounds or so, sweep everything: `sh rsweep2.sh . sweep.txt rlist_all.txt 200 3`, then run `blobs.py` on
   the PNGs.
7. Next round.

Older background is in `HANDOFF-cesspit-layers.md`, next to this file.
