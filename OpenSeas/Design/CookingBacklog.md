# Cooking update: progress and backlog

Branch: `cooking-update`. Work is done by a cloud session that cannot build or run the game, so everything
below is **untested in the game** until it is built locally.

## Where to pick up next
**Next: Part 3 (the cooking and sushi-bar update).** Nothing of Part 3 exists yet. Parts 4, 1 and 2 are done.
Things Part 3 can build on: the seven sashimi defs `OS_Sashimi_*` in `Source/staged/files/Defs/Carcass.xml`
(category MeatRaw, RawTasty), which are meant to be the legendary ingredient tier.

Tooling note for cloud runs: `apt-get update && apt-get install -y mono-mcs`, then
`cd OpenSeas/Source && mcs --parse -langversion:5 *.cs` checks syntax and C# 5 only (not the game API).

## Done
- **Part 4, diagonal ripsaw boring** (`Source/DrillerSaw.cs`).
  - `Lanes` picks one of eight directions in 45 degree sectors. On a diagonal `side` is zero.
  - `Encode`/`Decode`: codes 0-7 unchanged (old saves), 8-11 are the diagonals (+x+z, +x-z, -x+z, -x-z).
  - New helpers `Ripsaw.Diagonal`, `Ripsaw.Face`, `Ripsaw.StepCells`. Each diagonal step cuts the cell ahead
    and the two cells either side of the step.
  - Preview strip, trail, disc and `EndCell` follow the diagonal. The bearer faces east or west on a diagonal.
  - One addition to the stopping rules: a diagonal run also stops if both corner cells of a step held, so the
    bearer never squeezes between two unbreakable corners.
  - To check locally: build; bore in all eight directions through rock; check the preview matches what is cut;
    queue a second run during a first; load an old save with a bore job under way; bore diagonally at the map edge.

- **Part 1, the King of Herrings boss fight** (`Source/Envoy.cs`, `EnvoyDraw.cs`, new `EnvoyMusic.cs`, `Defs/Envoy.xml`).
  - No flee timer. It fights until dead, or until nobody has hurt it for `Envoy.DisengageTicks` (10000). Hurt
    while leaving, it turns back. `MaxHp` raised from 2400 to 9000.
  - Three phases by health (above 66%, above 33%, below), each opened by `Mode.Roar` (roar, shake, message).
  - Attacks, all marked on the water first: lash (wider and harder each phase, twice in phase 3), toll (wider,
    longer stun), crest-ray barrage (3/5/7 rays, two volleys in phase 3), coil and crush (phase 2+), herring
    schools (phase 2+, 2 then 4), long toll that stops time round its head for 420 ticks (phase 3).
  - `EnvoyMusic`: the score and the roar are synthesized at run time on a background thread (no audio files),
    mixed like `FeederMusic`; opens up and rises in pitch by phase.
  - Letters, inspect string and the `OS_Envoy` description updated. Peaceful route untouched.
  - To check locally: build; attack it and watch all three phases (dev: damage it to 60% and 30%); each
    telegraph shows and matches what gets hit; the music starts, changes by phase and stops on death or flight;
    the roar is heard; stop attacking for 10000 ticks and it leaves; save and load mid-fight (schools, time stop,
    phase survive); balance of damage numbers and the 9000 health; an old save with it mid-fight.

- **Part 2 round 2a, carcasses for the Devil Whale, Feeder, Driller and King of Herrings.**
  - New `Source/Carcass.cs`: `LeviathanCarcass` (a building holding a list of loot defs and counts),
    `Carcass.Open/Place/Close` (loot is written into the open carcass instead of dropped), `Carcass.Lie`,
    carving (Carve gizmo and right-click, the game's UseItem job with `useDuration`), spill on carve, deconstruct
    or destruction, and `CarcassMap` which draws each carcass as a strip in the creature's own body texture.
  - `CarcassTex` accessors added to `LeviathanDrawer`, `FeederDrawer`, `DrillerDraw`, `EnvoyDraw`.
  - Death code rewired in `Leviathan.cs` (carcass laid at tick 300 of dying, heart inside), `Feeder.cs`,
    `FeederLoot.cs`, `Driller.cs`, `Envoy.cs`. Letters point at the carcass. `Tsunami.cs` leaves carcasses alone.
  - Defs in `Source/staged/files/Defs/Carcass.xml` (needs the new DLL): four carcasses, four sashimi.
  - Art: `Textures/OpenSeas/Sashimi/*.png`, `Textures/OpenSeas/Carcass/Carve.png`, made in the cloud by
    `Source/AudioGen/cloud/SashimiArt.py` (Pillow; PowerShell is not available there).
  - To check locally: run `Source/staged/install.ps1` after building; kill each of the four (dev tools) and see
    the carcass appear where it died, in its skin, the right way round (head end, Feeder hammer, Driller saw);
    the letter jumps to it; Carve gizmo sends a colonist and after the long job the loot and sashimi appear;
    deconstruct and destroying it give the same; a tsunami and item drift leave it alone; save and load with a
    carcass on the map; sashimi can be eaten, cooked as meat, and rots.

- **Part 2 round 2b, the Beachcomber, God and Mother Carey.**
  - `Carcass.cs`: quad-type specs for `Crab` (his back's skin, by `variant`) and `God` (his shell at 0.4 scale).
  - `CrabFight.cs`/`CrabLoot.cs`: the Beachcomber's remains go into `OS_Carcass_Crab`; if he died in his shell the
    separate cast-shell building is not left (its 60 chitin is in the carcass), the hoard is still scattered.
  - `GodItems.cs DropLoot`: God leaves `OS_Carcass_God` (labelled "God's shell") with his loot in it. The old
    letter said there was no body; it now says the shell is left.
  - `CareyLoot.cs`: Mother Carey's existing body no longer expires after fifteen days, and gives
    `OS_Sashimi_Gull` when taken apart. `Defs/CareyLoot.xml` description updated (text only).
  - To check locally: as round 2a for the Beachcomber (both in and out of his shell) and God (first and second
    death); the crab carcass faces the way he faced; Mother Carey's body stays past fifteen days and gives sashimi.

## To do, in order
1. Part 3: cooking and sushi-bar update.
3. Part 5: visual overhaul of the Driller and the King of Herrings.
3. Part 6: backlog rounds, for ever.

## Backlog of ideas (Part 6)
(Empty until Part 3 exists. Grow this every round, ranked, with a line on why each makes the loop more fun.)
