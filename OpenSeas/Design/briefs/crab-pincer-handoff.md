# Handoff: give the Beachcomber's pincer special attacks

You are continuing work on a RimWorld mod. Read this whole file before touching anything.

## The project
- Mod folder: `D:\SteamLibrary\steamapps\common\RimWorld\Mods\OpenSeas` ("Open Seas (local)"), for a custom RimWorld "1.7" build that runs on .NET 10. Not a git repo.
- Big reference map of the mod: `Design\briefs\openseas-map.md` (build, helpers, conventions). Skim sections 1-2.
- The newest feature is **the Beachcomber**, a giant peaceful shore crab (4th "leviathan"). Its files:
  `Source\Crab.cs`, `CrabFight.cs`, `CrabNav.cs`, `CrabDrawer.cs`, `CrabPaint.cs`, `CrabMusic.cs`, `CrabLoot.cs`; `Defs\Crab.xml`, `Defs\CrabLoot.xml`. It is built and installed but **has never been run in the game**.

## The task (user's words: "The pincers should have more attacks than just a melee hit.")
I took this to mean the loot weapon `OS_CrabPincer` (in `Defs\CrabLoot.xml`, a plain melee weapon with three tools: haft / claw tips / pincer). If unsure, briefly ask the user whether they meant the weapon or the crab's own claws; the plan below is for the weapon.

### Design (decided, not yet written)
Copy the pattern of the Feeder's war hammer, **Hammerfall** (`Source\FeederLoot.cs` lines ~126-680, defs in `Defs\FeederLoot.xml`: `OS_Hammerfall`, `OS_HammerfallBearer`, `OS_HammerLeapFlyer`). That pattern has been used in play:
- A weapon comp (`CompProperties_Hammerfall`/`CompHammerfall`) grants a hediff on `Notify_Equipped` and removes it on `Notify_Unequipped`.
- The hediff (`Hediff_Hammerfall : HediffWithComps`) stores per-attack cooldown ticks (scribed), has `ShouldRemove` when not holding the weapon, and yields the commands from `GetGizmos()`.
- Use the hediff route, not `ThingComp.CompGetEquippedGizmosExtra`: it is unconfirmed whether this build shows equipped-comp gizmos, and the assembly can't be inspected from .NET Framework.

New file `Source\CrabPincer.cs` (namespace `OpenSeas`), plus defs appended to `Defs\CrabLoot.xml`:
1. `CompProperties_CrabPincer`/`CompCrabPincer` on `OS_CrabPincer` (`<comps><li Class="OpenSeas.CompProperties_CrabPincer" /></comps>`).
2. HediffDef `OS_CrabPincerBearer` (label "holding the Beachcomber's pincer", hediffClass `OpenSeas.Hediff_CrabPincer`, isBad false, like `OS_HammerfallBearer`). Fields `hurlReady, snapReady, sweepReady`.
3. Three commands (only for a spawned, not downed, player-faction holder):
   - **Clamp and hurl** (`Command_Target`, pawns only, cooldown 900 ticks): gives an ordered job `OS_PincerHurl`. The wielder walks up adjacent, winds up for about 22 ticks while facing the target, then deals Cut 18-26 (armour penetration 0.6, instigator the wielder, weapon `OS_CrabPincer`). It then throws the victim 4-6 tiles directly away from the wielder with a `PawnFlyer` (new ThingDef `OS_PincerHurlFlyer`, ParentName `PawnFlyerBase`, thingClass `OpenSeas.PincerHurlFlyer`, copied from `OS_HammerLeapFlyer`). On landing (`RespawnPawn` override) the victim takes Blunt 4-7, is stunned for 120 ticks, and throws up dust, or a splash if `Powers.IsWater`. The flight stops at the last walkable cell before a wall. Don't throw vehicles (`Mover.IsVehicle`), leviathan parts (`Feeder.IsPart`, `LeviathanSea.IsPart`, `CrabPart`) or `BodySize > 2.6`: those only take the cut plus a 120-tick stun. Call the flyer like Hammerfall does: `PawnFlyer.MakeFlyer(def, victim, dest, null, null, false, (Vector3?)null, null, new LocalTargetInfo(dest))`, then `GenSpawn.Spawn(f, dest, map)`.
   - **Cavitation snap** (`Command_Target`: locations, pawns, buildings; cooldown 1200): job `OS_PincerSnap`. The wielder approaches until within 12 tiles with `GenSight.LineOfSight`, winds up for about 16 ticks, then fires a jet 13 tiles long in that direction. The jet stops at the first impassable building, which takes Blunt 30. Every pawn within 0.9 tiles of the line takes Blunt 9-13, a 150-tick stun and a 1-cell shove (`Mover.TryShove`). The chosen target is always hit; others are hit unless `Spared`. Effects: `FleckMaker.Static(..., FleckDefOf.ShotFlash, ...)` at the claw, then a small `FleckMaker.WaterSplash` or `ThrowAirPuffUp`/`ThrowDustPuff` every 0.8 tiles along the line.
   - **Scissor sweep** (`Command_Action`, cooldown 1500, instant): every pawn not `Spared` within 2.6 tiles takes Cut 15-21 (AP 0.4), a 1-cell shove away and a 40-tick stun. Buildings are not hit. A ring of dust and `ThrowMicroSparks` flecks at radius 1.8.
   - Scale all damage by the wielder's `MeleeDamageFactor` stat (look it up with `DefDatabase<StatDef>.GetNamedSilentFail`). Give some Melee XP. Use `user.Drawer.Notify_MeleeAttackOn(target)` for the lunge and `rotationTracker.FaceTarget`.
   - Copy `Spared` from Hammerfall: the user, their faction, guests and prisoners they host, and non-hostile factions are spared; unowned non-pawns are spared; wild animals are hit.
   - Sounds: reuse `OS_Crab_Snap`, `OS_Crab_Click`, `OS_Crab_Pop`. These are loud onCamera defs, so play them like `Hammerfall.Play`: `SoundInfo.OnCamera(MaintenanceType.None)` with `volumeFactor` about 0.4-0.6, and only when `Find.CurrentMap == map`.
4. One `JobDriver_PincerStrike` for both JobDefs; tell them apart by `job.def.defName`. `TryMakePreToilReservations` returns true. Fail if the pincer is no longer held, or if the hurl target is despawned or null.
   - Approach toil (`ToilMaker.MakeToil`): `initAction` advances at once if already in position, otherwise `pawn.pather.StartPath(TargetA, PathEndMode.Touch)`. `tickAction` stops dead and advances once in position. Complete mode `PatherArrival`.
   - Wind-up toil: `Delay` with `handlingFacing = true`. Jump back to the approach toil if the wielder falls out of position, and give up after about 6 re-approaches.
   - Fire toil: `Instant`; sets the hediff cooldown.
   - "In position" means: for hurl, `pawn.CanReachImmediate(TargetA, PathEndMode.Touch)`; for snap, range plus line of sight.
   - Order the job with `pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc)`.
   - JobDefs `OS_PincerHurl` and `OS_PincerSnap` go in `Defs\CrabLoot.xml`, with `driverClass OpenSeas.JobDriver_PincerStrike`, reportString "clamping TargetA." / "snapping at TargetA.", and `casualInterruptible false`. Follow the style of `JobDriver_CrabRave` at the end of `Source\Crab.cs`.
5. Icons: add `PincerHurl`, `PincerSnap`, `PincerSweep` painters to `Design\crab-preview\tool\CrabIcons.cs` and list them in its `Write()` (128 px). The existing `Pincer(bool haft)` is a good base: the claw plus an arc arrow, a bubble jet, a circular slash. Run `sh build.sh icons` in that tool folder; it writes to `Textures\OpenSeas\Crab\`. Load the icons in a `[StaticConstructorOnStartup]` class with `ContentFinder<Texture2D>.Get("OpenSeas/Crab/PincerHurl", false) ?? BaseContent.BadTex` (see `CrabTex` in `Crab.cs`). For a quick result you can instead reuse `OpenSeas/Crab/Pincer` with different `defaultIconColor` tints, as Hammerfall does.
6. Update the pincer's description in `Defs\CrabLoot.xml`, and the Beachcomber paragraph in `About\About.xml`, to mention the three attacks. Also update the header comment at the top of `Source\CrabLoot.cs`.

## Hard rules for this codebase
- **C# 5 only** (.NET Framework csc): no `$""`, `?.`, `nameof`, `out var`, `=>` members, pattern matching, tuples or local functions. UnityStubs lacks some Unity members.
- Conventions: namespace `OpenSeas`, defNames `OS_*`, plain-prose comment header at the top of each file, rulers `// ------------------------------------------------------------------ title`, log prefix `"[Open Seas] "`. Wrap per-tick code in try/catch with `Log.ErrorOnce(msg, key)`; crab keys are 812232xx, so pick unused ones such as 81223210+. Strings are hard-coded English. No `[HarmonyPatch]` attributes.
- No Python on this machine. Use Git Bash, PowerShell and the csc compiler.
- **Build:** `cd Source && OUT="<some temp path>\OpenSeas_new.dll" sh build.sh` to test-compile, then copy the DLL to `1.7\Assemblies\OpenSeas.dll`. If the game has it locked, rename the live one to `OpenSeas.dll.<HHMMSS>.old` and copy the new one in. Never leave a second `*.dll` in that folder; the old ones are named `.old`. RimWorld is usually running, and the user must restart it to load a new DLL.
- After XML edits, check the files are well-formed: PowerShell `New-Object System.Xml.XmlDocument` then `.Load(path)`.
- **Never replace the active `ModsConfig.xml`**; use separate saved mod lists only. Keep the user's personal details private. Don't commit, push or publish anything unless asked.
- Tell the user plainly what is untested: nothing crab-related has been run in the game yet.

## Already done in earlier sessions (don't redo)
- The whole Beachcomber: behaviour, fight, drawing, music (`Music\Crab_Rave.wav`, `Crab_Fight.wav`), SFX (`Sounds\OpenSeas\Crab\`), loot, settings slider, About text, and an independent review with all its fixes. The live DLL is current as of before this task.
- Nothing for the pincer attacks has been written yet: no files were changed for this task.
