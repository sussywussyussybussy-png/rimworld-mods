# Cooking update: progress and backlog

Branch: `cooking-update`. Work is done by a cloud session that cannot build or run the game, so everything
below is **untested in the game** until it is built locally.

## Where to pick up next
**Next: Part 1 (the King of Herrings as a real optional boss fight).** Start by reading `Source/Envoy.cs`,
`EnvoyDraw.cs`, `EnvoyArt.cs`, `Defs/Envoy.xml`, and the Devil Whale and Feeder attack code for the telegraph style.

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

## To do, in order
1. Part 1: King of Herrings boss fight.
2. Part 2: leviathan carcasses that break into loot and sashimi.
3. Part 3: cooking and sushi-bar update.
4. Part 5: visual overhaul of the Driller and the King of Herrings.
5. Part 6: backlog rounds, for ever.

## Backlog of ideas (Part 6)
(Empty until Part 3 exists. Grow this every round, ranked, with a line on why each makes the loop more fun.)
