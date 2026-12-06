# Handoff: Open Seas ship momentum and ramming (both still broken)

## Setup and rules
- RimWorld 1.7 running on the Waylith engine (.NET 10 runtime), with a heavy mod list. Ships come from Vehicle Framework (VF, workshop 3014915404) + Vehicle Map Framework (VMF) + Map Vehicles - Ocean Expansion (workshop 3842174841).
- My local mod: `D:\SteamLibrary\steamapps\common\RimWorld\Mods\OpenSeas`. The code involved: `Source\ShipPhysics.cs`, `Source\PlayerPaths.cs`, `Source\ShipHeading.cs`.
- Never edit Workshop or game files; patch only from the local mod. Never launch the game: I test, and the game only loads a new DLL on restart.
- Build (C# 5, .NET Framework csc): `cd Source; OUT=<somewhere>/OpenSeas.dll sh build.sh`.
- Install: the game locks the DLL, so rename `1.7\Assemblies\OpenSeas.dll` to `OpenSeas.dll.<time>.old`, then copy the new one in.
- Log: `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`. Patch notes print at startup, e.g. "ships gather speed under way (2 places)".
- Ground every fix in evidence (the log, or IL of VF/VMF). Several rounds of guessing failed. Make minimal changes.

## Goal 1: momentum / acceleration
I want: a player ship starts slow and reaches full speed (2.4x) over about 5 seconds. A ship that stops starts from zero again.

What exists now (all untested in game):
- `ShipPhysics.Pay_Post`: momentum += 1/300 per tick; momentum resets to 0 if there was no payment for 45 ticks. `speedMul = Lerp(0.15, 2.4, momentum) * Pace(ship)`.
- Applied by transpilers on `Vehicles.VehiclePathFollower.PatherTick` and `TryEnterNextPathCell`: after each `call CostToPayThisTick`, `Scaled(cost, pather)` is inserted. For ships it returns `FullCost * speedMul`, where FullCost = `nextCellCostTotal >= 450 ? total/450 : 1`. This deliberately ignores VF's own `AccelerationController.MoveSpeedPct`.
- Fallback `ShipPhysics.Drive(now)`, called from `Tick_Post` (a postfix on `TickManager.DoSingleTick`): if Scaled didn't run this tick for a moving ship, it pays the difference straight into `nextCellCostLeft`.
- A ship's inspect pane shows "Under way: speed x.., momentum ..%" (postfix on `Pawn.GetInspectString`).
- Each ship logs once: "gathers speed through its path follower" or "gathers speed by the physics tick".

What's known:
- The original `Pay_Post` was a Harmony postfix on `CostToPayThisTick`. It seemed to never take effect, probably because the runtime inlines that tiny method into its callers.
- One build's inspect patch threw at startup ("patch the declared method Pawn.GetInspectString"). That aborted the rest of the ShipPhysics patches. It's fixed now, and every patch is wrapped in its own try/catch.
- The latest evidence came from an older build: the readout said x2.40 and momentum 100% immediately, but the ship crawled. Theory: VF's own AccelerationController is the slow part (`CostToPayThisTick` = base * `controller.MoveSpeedPct`), which is why FullCost now bypasses it. Unverified.
- Unexplained: momentum showed 100% right at the start of a move.
- VF facts:
  - `CostToPayThisTick` = `(total >= 450 ? total/450 : 1) * controller.MoveSpeedPct`.
  - `PatherTick` calls it only when `nextCellCostLeft > 0`, right after `controller.Tick()`.
  - VF has a feature flag "Acceleration" (`Vehicles.Config.FeatureFlags`).

## Goal 2: ramming
I want: a player ship ordered into or through another ship sails straight into it and collides (`ShipPhysics.Collide`). Today it stops short, wriggles left and right, or ends up alongside. Several times the hull travelled **stern-first**: bow pointing away from the drawn path.

What exists now (untested):
- `PlayerPaths.cs`:
  - A transpiler on `Vehicles.PathFinderManager.MakeRequest` blanks the `EntityConfig` (the cost for tiles other vehicles occupy) for player ships at sea. Paths are now drawn straight through ships, which is confirmed in screenshots.
  - It also raises the turn cost `TurnData.turnFactorPerDegree` from 10 to 30 for player ships. This may be implicated in the stern-first/odd headings; try reverting it.
  - Newest change: transpilers on `VehiclePathFollower.NeedNewPath` and its local function `g__TryAdjustDestination`. After `call PathingHelper::AnyVehicleBlockingPathAt` (which is `VehiclePositionManager.ClaimedBy(cell)`), a filter returns null for player ships. Theory: NeedNewPath sees the other ship's tiles ahead and repaths or waits forever, causing the wriggling.
- `ShipHeading.cs` (a postfix on VMF `CompVehicleRotationTweener.TargetAngle`):
  - aims at a cell several steps ahead, **clamped to ±60° of FullRotation**;
  - keeps the held heading while moving near the end of the path;
  - a `PatherArrived` prefix drops `endRot` if it's more than 60° from the current facing.
  - **Prime suspect for stern-first travel. Test with the clamp removed.**
- The tweener draws the hull with `transform.rotation = tweenedAngle - FullRotation.AsAngle`. VF's `CalculateAngle` only sets the diagonal `Angle` (±45). Where FullRotation and Rot4 are updated while moving is unverified.
- `ShipPhysics` collisions:
  - `Collisions()` runs every 2 ticks. A ship counts as driving when `lastMoveTick < 12 && momentum > 0.12`. Contact is `Touch()` (oriented boxes at 85% length and 80% width, margin 0.4) plus a bow-on check: dot(heading, direction to the other ship) ≥ 0.35.
  - `Pressed()`: a moving player ship with its bow touching another ship → `Collide` + `Halt`.
  - 1-second immunity after a real collision: any contact during it pushes both ships 2 tiles apart.
  - `Separate()` eases overlapping hulls apart every 15 ticks. It fights stern-first overlaps.
- Ram button (`StartCharge` / `ChargeTick`): a scripted 10-tile slide along the heading via `Body.vel`, hitting the first ship in front. Untested.

## Suggested approach
1. Verify at runtime before changing anything. Add a temporary per-ship debug log every 60 ticks for the selected ship: raw `CostToPayThisTick`, `Scaled` result, `nextCellCostLeft`, `momentum`, `speedMul`, `FullRotation`, `tweenedAngle`, `TargetAngle`, the next path node, and NeedNewPath's result. Have me reproduce once, then read Player.log.
2. Strip back to a baseline: remove the turn-factor change and the ±60° heading clamp. Check that ships face the way they move, then re-add pieces one at a time.
3. Keep the "Under way" inspect line. It's my only visible check.
