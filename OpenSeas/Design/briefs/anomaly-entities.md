# Brief: how Anomaly defines and runs ENTITIES (RimWorld 1.7 / Waylith)

Scope: everything an implementer needs to add 21 aquatic anomalies (7 Basic / 7 Advanced / 7 Ultimate) to Open Seas
without red errors. Sources: `Data\Anomaly\Defs\**` (XML read directly) and IL of `Assembly-CSharp.dll` in the game
root (dumped with the ildump scripts). Everything below is VERIFIED from those two sources unless tagged
**UNVERIFIED**. Namespaces: almost everything is `RimWorld.*`; `Verse.ContainmentUtility`, `Verse.RaceProperties`,
`Verse.PawnKindDef`, `Verse.HediffComp_Invisibility`, `Verse.UnnaturalCorpse` are in `Verse`.

Conventions for our content: defNames prefixed `OS_`, never ending in a digit (ThingDef config error: "ends with a
numerical digit"). All Anomaly-dependent XML goes in a load folder that only loads with the DLC (see 0).

Revision 2 (second pass, for the request "add different methods of containment besides just the vault"): the whole
containment chain was re-read from IL with a dumper that prints generic arguments, and **section 4.8 is new**: it
maps every containment METHOD of `horror-research.md` 3.5 (20 methods) onto the exact vanilla mechanism or patch
that carries it. Corrections against revision 1: `getsColdContainmentBonus` IS used by vanilla (4.5); the platform's
inspect string and gizmos show only three named comps of the held pawn (4.1, 4.7c); `IfModActive` is confirmed in
this build's `Verse.ModLoadFolders`; two simpler, name-stable safety-net patch points for holder restriction (4.7a).
The ready-made ildump scripts print generic calls as `TryGetComp<>`; an improved copy that prints the type argument
is `SrmDump2.cs` + `dump2.ps1` in
`C:\Users\ripan\AppData\Local\Temp\claude\1c17f2f4abed040d\9aae7558-f9e1-4c05-84fe-ded1d90bf774\scratchpad\ae\`
(scratch, may be cleaned up; it is the stock SrmDump.cs with MethodSpec/TypeSpec argument decoding added).

---------------------------------------------------------------------------------------------------------------

## 0. Packaging rules that prevent red errors

- `LoadFolders.xml` today is `<v1.7><li>/</li><li>1.7</li></v1.7>`. Add
  `<li IfModActive="Ludeon.RimWorld.Anomaly">Anomaly</li>` and put every def of this feature under
  `Mods\OpenSeas\Anomaly\Defs\...` and `Anomaly\Patches\...`. Reason: `ParentName="AnomalyIncidentBase"`,
  `HoldingPlatformBase`, `EntityFlesh`, `Entities`, `EntityFullyFormed`, `AnomalyEntity`, `Basic/Advanced/Ultimate`
  only exist with the DLC; `MayRequire` on every node is error-prone. (`IfModActive`, `IfModActiveAll` and
  `IfModNotActive` are read by `Verse.ModLoadFolders` in THIS build's Assembly-CSharp: verified by their `ldstr`.
  The folder must exist on disk: a listed but missing folder logs `ModLoadFolderDoesntExist`.)
- C# may reference Anomaly classes freely: they live in Assembly-CSharp whether or not the DLC is active. Guard
  runtime logic with `ModsConfig.AnomalyActive` (vanilla does the same everywhere; `Building_HoldingPlatform.SpawnSetup`
  destroys itself when `ModLister.CheckAnomaly("Holding platform")` fails).
- Textures that are loaded with `reportFailure = true` (missing file = red error):
  - `EntityCodexEntryDef.uiIconPath` AND `uiIconPath + "_Silhouette"` (see 1.5).
  - `CompProperties_EntityHolderPlatform.untetheredGraphicTexPath` (`Graphic_Single`, drawn every frame while the
    holder is empty) and, when the holder def has `CompProperties_AttachPoints`, `tilingChainTexPath`
    (`Graphic_Tiling`), `baseChainFastenerTexPath`, `targetChainFastenerTexPath` (`Graphic_Single`), loaded the first
    time an entity is held.
  - every `graphicData.texPath` / `bodyGraphicData.texPath` (Graphic_Multi needs `_north`, `_east`, `_south`).
- `PawnKindDef.lifeStages` count must equal the race's `lifeStageAges` count ("PawnKindDef defines N lifeStages while
  race def defines M").
- Every `tools/li/linkedBodyPartsGroup` must exist on a part of the race's BodyDef ("has tool with
  linkedBodyPartsGroup X but body Y has no parts with that group"). A tool may omit `linkedBodyPartsGroup`.
- `CompProperties_Studiable` config errors (only when Anomaly is active and `anomalyKnowledge > 0`):
  "anomalyKnowledge is set but knowledgeCategory is not"; "anomalyKnowledge is set but minMonolithLevelForStudy is
  not" (so `minMonolithLevelForStudy` must be non-zero: vanilla always uses 1); "requiresHoldingPlatform can only be
  used on Pawns" (thingClass must be `Pawn` or subclass).
- `CompProperties_StudyUnlocks`: each note uses `threshold` OR `thresholdRange`; values must be ascending
  ("Threshold for note at index i ... lower than the previous maximum").
- `CompProperties_Interactable`: needs `activateTexPath` ("has no activate texture"); `compClass` must derive from
  `CompInteractable`.
- One ThingDef may be in `linkedThings` of only ONE EntityCodexEntryDef, one IncidentDef in `linkedIncidents` of
  only one (Log.Error "... is already linked to ...").
- `RaceProperties` config error "renderTree is null": BasePawn already sets `renderTree` = `Misc`, keep it or name
  another existing PawnRenderTreeDef.

---------------------------------------------------------------------------------------------------------------

## 1. Entity (pawn) template

### 1.1 What makes a pawn an "anomaly entity" in code

- `RaceProperties.IsAnomalyEntity` = `ModsConfig.AnomalyActive && (FleshType == EntityMechanical || EntityFlesh ||
  Fleshbeast)`. There is no other flag. **Use `EntityFlesh` (organic, bleeds) or `EntityMechanical` (isOrganic
  false). Do NOT define a new FleshTypeDef**: then `IsAnomalyEntity` is false and
  `RaceProperties.Animal` (= `!ToolUser && IsFlesh && !IsAnomalyEntity`) could become true (wildness errors,
  taming UI, no capture).
- `Pawn.IsEntity` = AnomalyActive && (non-humanlike, or subhuman/shambler) && `Faction == Faction.OfEntities`.
- Faction `Entities` (FactionDef): hidden, `permanentEnemyToEveryoneExcept: Insect`,
  `hostileToFactionlessHumanlikes`, `autoFlee false`, `raidCommonalityFromPointsCurve (0,0)`. Entities do not fight
  each other (same faction). `PawnKindDef.hostileToAll` (nociosphere, fleshmass nucleus) makes one hostile to
  everything, other entities included.
- Downed vs dead: for a pawn of faction Entities, `Pawn_HealthTracker.CheckForStateChange` uses
  `PawnKindDef.overrideDeathOnDownedChance` if set, else `HealthTuning.DeathOnDownedChance_EntityFromThreatCurve`
  evaluated at `StorytellerUtility.DefaultThreatPointsNow` (0.5 at 1000 points, 0.9 at 5000). Capture needs a
  DOWNED entity, so set `overrideDeathOnDownedChance` (0 = always downed and capturable; chimera 0.25; revenant 1 +
  `forceDeathOnDowned`, it is captured through its spine item instead).

### 1.2 Race ThingDef skeleton (aquatic flesh entity) - copy-paste

All field names below occur verbatim in `Races_Entities_Misc.xml`.

```xml
<ThingDef ParentName="BasePawn">            <!-- BasePawn: thingClass Pawn, renderTree Misc, CompAttachBase, ITab_Entity -->
  <defName>OS_Example</defName>
  <label>example</label>
  <description>...</description>
  <hiddenWhileUndiscovered>true</hiddenWhileUndiscovered>   <!-- hidden in info cards until codex discovery -->
  <tradeability>None</tradeability>
  <!-- optional presentation flags used by vanilla: hideStats, onlyShowInspectString + hideMainDesc (revenant),
       hideInspect (noctol), drawOffscreen (metalhorror), uiIconPath (Things/Pawn/X/X_MenuIcon), uiIconScale -->
  <statBases>
    <MoveSpeed>3.5</MoveSpeed>
    <ComfyTemperatureMin>-40</ComfyTemperatureMin>
    <ComfyTemperatureMax>60</ComfyTemperatureMax>
    <PsychicSensitivity>2</PsychicSensitivity>
    <MinimumContainmentStrength>60</MinimumContainmentStrength>  <!-- vanilla: sightstealer 30, gorehulk/noctol 60,
         chimera 70, revenant 80, devourer 90, metalhorror 110; spheres have none -->
    <LeatherAmount>20</LeatherAmount>
    <MeatAmount>70</MeatAmount>
    <ArmorRating_Sharp>0.3</ArmorRating_Sharp>
    <ArmorRating_Blunt>0.2</ArmorRating_Blunt>
    <ToxicResistance>0.5</ToxicResistance>
    <VacuumResistance MayRequire="Ludeon.RimWorld.Odyssey">1</VacuumResistance>
  </statBases>
  <race>
    <body>Devourer</body>                      <!-- see 1.6 -->
    <!-- <renderTree>Misc</renderTree> inherited; Devourer/Revenant/Nociosphere have their own trees -->
    <thinkTreeMain>OS_AquaticEntity</thinkTreeMain>          <!-- see 3.3; or reuse Noctol -->
    <thinkTreeConstant>OS_AquaticEntityConstant</thinkTreeConstant>
    <intelligence>ToolUser</intelligence>      <!-- every vanilla entity except chimera sets ToolUser (opens doors,
                                                    not "Animal"); Humanlike (>=2) must NOT be used -->
    <fleshType>EntityFlesh</fleshType>         <!-- or EntityMechanical -->
    <baseBodySize>2</baseBodySize>
    <baseHealthScale>2</baseHealthScale>
    <needsRest>false</needsRest>
    <foodType>None</foodType>
    <hasGenders>false</hasGenders>
    <lifeExpectancy>200</lifeExpectancy>
    <trainability>None</trainability>
    <disableIgniteVerb>true</disableIgniteVerb>
    <alwaysViolent>true</alwaysViolent>        <!-- gorehulk, devourer -->
    <isImmuneToInfections>true</isImmuneToInfections>
    <bloodDef>Filth_DarkBlood</bloodDef>       <!-- or <bloodDef IsNull="True"/> + <hasMeat>false</hasMeat> -->
    <bleedRateFactor>0.5</bleedRateFactor>
    <specificMeatDef>Meat_Twisted</specificMeatDef>
    <leatherDef>Leather_Dread</leatherDef>
    <canBecomeShambler>true</canBecomeShambler>
    <waterCellCost>1</waterCellCost>           <!-- Nullable<int>; devourer has it. Water costs 1 to path AND it
                                                    enables swimmingGraphicData (1.3) -->
    <soundMeleeDodge>Pawn_MeleeDodge</soundMeleeDodge>
    <soundMeleeHitPawn>Pawn_Melee_BigBash_HitPawn</soundMeleeHitPawn>
    <soundMeleeHitBuilding>Pawn_Melee_BigBash_HitBuilding</soundMeleeHitBuilding>
    <soundMeleeMiss>Pawn_Melee_BigBash_Miss</soundMeleeMiss>
    <soundCallIntervalRange>500~1000</soundCallIntervalRange>
    <lifeStageAges>
      <li>
        <def>EntityFullyFormed</def>           <!-- LifeStageDef, visible false -->
        <soundCall>Pawn_Devourer_Call</soundCall>
        <soundWounded>Pawn_Devourer_Wounded</soundWounded>
        <soundAttack>Pawn_Devourer_Attack</soundAttack>
        <soundDeath>Pawn_Gorehulk_Death</soundDeath>
      </li>
    </lifeStageAges>
    <hediffGiverSets>
      <li>AnomalyEntity</li>                   <!-- only HediffGiver_Bleeding(BloodLoss): no hypothermia/heatstroke -->
    </hediffGiverSets>
    <corpseHiddenWhileUndiscovered>true</corpseHiddenWhileUndiscovered>
    <!-- <hasCorpse>false</hasCorpse> for things that should vanish (revenant, metalhorror, spheres); then no
         dessicated graphics are needed and use killedLeavings / killedLeavingsRanges on the ThingDef instead -->
    <!-- other vanilla race fields seen: alwaysAwake, doesntMove (spheres), startingAnimation (RevenantSpasm),
         headPosPerRotation (4 x Vector3), gestationPeriodDays, waterSeeker (bool, wander preference) -->
  </race>
  <comps>
    <li Class="CompProperties_HoldingPlatformTarget">
      <baseEscapeIntervalMtbDays>60</baseEscapeIntervalMtbDays>   <!-- default 60; <=0 = can never escape by MTB -->
      <!-- lookForTargetOnEscape (default true), canBeExecuted (true), getsColdContainmentBonus (false),
           hasAnimation (true), heldPawnKind, capturedLetterLabel, capturedLetterText -->
    </li>
    <li Class="CompProperties_AttachPoints">    <!-- where the 4 chains attach, offsets relative to pawn centre -->
      <points>
        <li><offset>(-.5, 0, .6)</offset><type>PlatformRestraint0</type></li>
        <li><offset>(.5, 0, .6)</offset><type>PlatformRestraint1</type></li>
        <li><offset>(.6, 0, -.6)</offset><type>PlatformRestraint2</type></li>
        <li><offset>(-.6, 0, -.6)</offset><type>PlatformRestraint3</type></li>
      </points>
    </li>
    <li Class="CompProperties_ProducesBioferrite">
      <bioferriteDensity>1.5</bioferriteDensity>  <!-- default 1; vanilla 1..4 -->
    </li>
    <li Class="CompProperties_Studiable">
      <frequencyTicks>120000</frequencyTicks>     <!-- one study session per 2 days, all vanilla entities -->
      <knowledgeCategory>Basic</knowledgeCategory> <!-- Basic | Advanced (no third category exists) -->
      <anomalyKnowledge>1.5</anomalyKnowledge>    <!-- vanilla 1..4 per session -->
      <minMonolithLevelForStudy>1</minMonolithLevelForStudy>  <!-- MUST be non-zero -->
      <requiresHoldingPlatform>true</requiresHoldingPlatform>
    </li>
    <!-- optional: letters at study milestones + ITab_StudyNotes in <inspectorTabs> (nociosphere does both) -->
    <li Class="CompProperties_StudyUnlocks">
      <studyNotes>
        <li><thresholdRange>2~3</thresholdRange><label>Example study progress</label>
            <text>{PAWN_nameDef} has learned ...</text></li>
        <li><threshold>6</threshold><label>Example study complete</label><text>...</text></li>
      </studyNotes>
    </li>
  </comps>
  <tools>
    <li>
      <label>teeth</label>
      <capacities><li>Bite</li></capacities>
      <power>15</power>
      <cooldownTime>2.5</cooldownTime>
      <armorPenetration>0.2</armorPenetration>
      <linkedBodyPartsGroup>HeadAttackTool</linkedBodyPartsGroup>
      <ensureLinkedBodyPartsGroupAlwaysUsable>true</ensureLinkedBodyPartsGroupAlwaysUsable>
    </li>
    <li>
      <label>left fin</label><labelNoLocation>fin</labelNoLocation>
      <capacities><li>Blunt</li></capacities>
      <power>8</power><cooldownTime>2</cooldownTime>
      <linkedBodyPartsGroup>LeftFin</linkedBodyPartsGroup>
      <alwaysTreatAsWeapon>true</alwaysTreatAsWeapon>
    </li>
  </tools>
</ThingDef>
```

Notes:
- Chimera uses `<comps Inherit="False">` and re-adds `<li><compClass>CompAttachBase</compClass></li>`; not needed
  otherwise.
- `StudyNote` fields: `threshold` (float), `thresholdRange` (FloatRange, rolled once per thing), `label`, `text`
  (both formatted with `PAWN` = studier), `studyKnowledgeAmount` (float?, overrides knowledge per session after that
  note). `CompProperties_StudyUnlocks`: `studyNotes`, `defaultStudyAmount`, `defaultCategoryOverride`. Threshold
  is compared with `CompStudiable.anomalyKnowledgeGained` (sum of knowledge gained from THIS thing). Letter:
  `LetterDefOf.NeutralEvent`; kept in `CompStudyUnlocks.Letters` and shown by `ITab_StudyNotes`. Subclass
  `CompStudyUnlocks` and override `protected virtual void Notify_StudyLevelChanged(ChoiceLetter keptLetter)` to
  unlock behaviour at a level (`Progress` = index reached, `Completed`).
- A pawn without `CompStudiable` (or with `AnomalyKnowledge <= 0`) can NOT be captured: no gizmo, no float menu
  (`CompHoldingPlatformTarget.StudiedAtHoldingPlatform` -> `EverStudiable`).

### 1.3 PawnKindDef skeleton

```xml
<PawnKindDef>
  <defName>OS_Example</defName>
  <label>example</label>
  <race>OS_Example</race>
  <defaultFactionDef>Entities</defaultFactionDef>
  <combatPower>150</combatPower>               <!-- vanilla: sightstealer 70, gorehulk 75, noctol 80, chimera 135,
                                                    devourer 250, revenant/metalhorror 300, nociosphere 800 -->
  <immuneToGameConditionEffects>true</immuneToGameConditionEffects>
  <overrideDebugActionCategory>Entity</overrideDebugActionCategory>
  <overrideDeathOnDownedChance>0.25</overrideDeathOnDownedChance>   <!-- see 1.1 -->
  <!-- seen in vanilla kinds: immuneToTraps, collidesWithPawns false, canOpenAnyDoor, canStrip false, preventIdeo,
       allowOldAgeInjuries false, ignoresPainShock, canMeleeAttack false, hostileToAll, forceDeathOnDowned,
       aiAvoidCover, minGenerationAge, useFixedRotation + fixedRotation South, ecoSystemWeight,
       disabledWorkTags (Violent, revenant), alternateGraphicChance + alternateGraphics -->
  <lifeStages>
    <li>                                       <!-- exactly as many <li> as race lifeStageAges -->
      <bodyGraphicData>
        <texPath>Things/Pawn/OS_Anomaly/Example/Example</texPath>
        <graphicClass>Graphic_Multi</graphicClass>
        <drawSize>3.2</drawSize>
      </bodyGraphicData>
      <swimmingGraphicData>                    <!-- optional; devourer has it -->
        <texPath>Things/Pawn/OS_Anomaly/Example/Swimming_Example</texPath>
        <graphicClass>Graphic_Multi</graphicClass>
        <drawSize>3.2</drawSize>
      </swimmingGraphicData>
      <dessicatedBodyGraphicData>              <!-- needed when hasCorpse (default true): rotted corpse graphic -->
        <texPath>Things/Pawn/OS_Anomaly/Example/Dessicated_Example</texPath>
        <graphicClass>Graphic_Multi</graphicClass>
        <drawSize>3.2</drawSize>
        <attachPoints> ... 4 x PlatformRestraint0..3 ... </attachPoints>   <!-- optional override for the corpse -->
      </dessicatedBodyGraphicData>
      <!-- <silhouetteGraphicData> (revenant: Graphic_Single of the MenuIcon) - optional -->
    </li>
  </lifeStages>
  <startingHediffs>
    <li><def>HoraxianInvisibility</def></li>   <!-- sightstealer, revenant; noctol starts with LightExposure -->
  </startingHediffs>
  <abilities><li>OS_SomeAbility</li></abilities>            <!-- gorehulk SpineLaunch_Gorehulk, devourer ConsumeLeap_Devourer -->
  <meleeAttackInfectionPathways><li>EntityAttacked</li></meleeAttackInfectionPathways>  <!-- sightstealer, noctol -->
</PawnKindDef>
```

`PawnKindLifeStage` graphic fields that exist: `bodyGraphicData`, `femaleGraphicData`, `dessicatedBodyGraphicData`,
`corpseGraphicData`, `swimmingGraphicData`, `silhouetteGraphicData`, `rottingGraphicData`, `stationaryGraphicData`
(+ female variants).

Texture files (verified against the loose PNGs of mod 3538584455, which are 2x upscales):
- `Graphic_Multi` at `texPath` = `P`: `P_north.png`, `P_east.png`, `P_south.png` (west = mirrored east; `P_west.png`
  optional). Vanilla Anomaly pawn sheets are square, 128 px native per 2-cell creature (256 in the 2x pack).
- `Graphic_Single`: exactly `P.png` (nociosphere: `Nociosphere_Center`, 256 native).
- `Graphic_ActivityStaged` (fleshmass nucleus, `texPath` = folder `Things/Pawn/FleshmassNucleus`): files
  `...A.png` .. `...F.png`, picked by CompActivity level. `Graphic_ActivityMask` (obelisks) = a `_m`-style mask
  blend driven by activity (shader `CutoutComplexBlend`, `colorTwo`). **UNVERIFIED** exact file naming of the mask.
- Swimming graphic is used when `Pawn.DrawNonHumanlikeSwimmingGraphic`: spawned, race `waterCellCost` has a value,
  not humanlike, current life stage has `swimmingGraphicData`, and the terrain under the pawn `IsWater`.
- Since Open Seas already draws the Devil Whale procedurally, a custom `PawnRenderTreeDef`/render node or drawing
  in a comp's `PostDraw()` is an alternative to authored sheets; the kind still needs a valid `bodyGraphicData`
  texture (can be a tiny transparent PNG) so the default render tree does not error. **UNVERIFIED** that a fully
  transparent body sheet causes no warnings.

### 1.4 Required / typical comps (exact property classes and fields)

| CompProperties class | Fields (defaults) | Purpose |
|---|---|---|
| `CompProperties_HoldingPlatformTarget` | `heldPawnKind`, `capturedLetterLabel`, `capturedLetterText`, `baseEscapeIntervalMtbDays` (60), `lookForTargetOnEscape` (true), `canBeExecuted` (true), `getsColdContainmentBonus` (false), `hasAnimation` (true) | makes the thing capturable (ThingRequestGroup.HoldingPlatformTarget) |
| `CompProperties_AttachPoints` | `points: List<AttachPoint{offset: Vector3, type: AttachPointType}>`; enum `AttachPointType`: RootNone, CableConnection0..3, PlatformRestraint0..3, Exhaust | chain anchor points; kind `alternateGraphics`/`dessicatedBodyGraphicData` can carry `attachPoints` overrides |
| `CompProperties_ProducesBioferrite` | `bioferriteDensity` (1) | bioferrite extraction yield |
| `CompProperties_Studiable` | `frequencyTicks`, `studyAmountToComplete` (-1), `showToggleGizmo`, `studyEnabledByDefault` (true), `canBeActivityDeactivated`, `anomalyKnowledge` (float?), `knowledgeCategory`, `knowledgeFactorOutdoors` (1), `minMonolithLevelForStudy`, `requiresHoldingPlatform`, `requiresImprisonment`, `completedLetterTitle/Text/Def`, `completedMessage` | study + knowledge |
| `CompProperties_StudyUnlocks` | see 1.2 notes | study letters |
| `CompProperties_Activity` | `changePerDayBase` (0.1), `changePerDayOutside` (float?), `changePerDayElectroharvester` (0.15), `changePerDamage` (0.005), `warning` (0.7), `dirtyGraphicsOnActivityChange`, `startingRange` (0~1), `workerClass` (PawnActivityWorker), `activityResearchFactorCurve` (0:0.5, 0.5:1, 0.99:2), `damagedActivityMultiplierCurve`, `showLetterOnActivated`, `showLetterOnManualActivation`, `requiresHoldingPlatform`, `letterDef`, `letterTitle`, `letterDesc` | activity bar + suppression (see 2) |

Entity-specific vanilla comps (reusable only with their own data): `CompProperties_Devourer`,
`CompProperties_NoctolEyes{moteDef}`, `CompProperties_Chimera{rageEndHealthPercentThreshold, simpleAnimalLabel}`,
`CompRevenant` / `CompSightstealer` (plain `<li><compClass>CompRevenant</compClass></li>`),
`CompProperties_Metalhorror`, `CompProperties_Nociosphere`, `CompProperties_FleshmassNucleus`,
`CompProperties_Pushable{offsetDistance}`, `CompProperties_CauseHediff_AoE`, `CompProperties_CanBeDormant`,
`CompProperties_WakeUpDormant`, `CompProperties_EffecterOnDeath`.

### 1.5 EntityCodexEntryDef

Fields (class `RimWorld.EntityCodexEntryDef : Def`): `category` (EntityCategoryDef: `Basic` listOrder 0, `Advanced`
1, `Ultimate` 2), `startDiscovered`, `linkedThings` (List ThingDef), `linkedIncidents` (List IncidentDef),
`discoveredResearchProjects` (List ResearchProjectDef: hidden in the research tab until this entry is discovered,
`EntityCodex.Hidden`), `provocationIncidents`, `discoveryType` (`Spawn` default | `Unfog` | `BecameVisible`),
`allowDiscoveryWhileMapGenerating`, `orderInCategory` (default 9999999; vanilla uses steps of 100: Basic 0..700,
Advanced 0..1600, Ultimate 0..100), `hideInPlaystyles` (List AnomalyPlaystyleDef), `useDescriptionFrom` (ThingDef,
else own `description`), `uiIconPath`.

```xml
<EntityCodexEntryDef>
  <defName>OS_Example</defName>
  <label>example</label>
  <category>Basic</category>                    <!-- Basic | Advanced | Ultimate -->
  <useDescriptionFrom>OS_Example</useDescriptionFrom>   <!-- or <description> -->
  <uiIconPath>UI/CodexEntries/OS_Example</uiIconPath>
  <discoveryType>Spawn</discoveryType>
  <linkedThings><li>OS_Example</li></linkedThings>
  <linkedIncidents><li>OS_ExampleWeather</li></linkedIncidents>     <!-- for event-type anomalies (deathpall, blood rain) -->
  <provocationIncidents><li>OS_ExampleArrival</li></provocationIncidents>
  <discoveredResearchProjects><li>OS_SomeProject</li></discoveredResearchProjects>
  <orderInCategory>1000</orderInCategory>
</EntityCodexEntryDef>
```

Textures: `PostLoad` does (inside `LongEventHandler.ExecuteWhenFinished`)
`icon = ContentFinder<Texture2D>.Get(uiIconPath, true)` and
`silhouette = ContentFinder<Texture2D>.Get(uiIconPath + "_Silhouette", true)` (`SilhouetteTexPathSuffix`).
So TWO files per entry: `Textures/UI/CodexEntries/OS_Example.png` and
`Textures/UI/CodexEntries/OS_Example_Silhouette.png` (shown while undiscovered). Working mods (3730168769,
3799916963, 3721499873) ship both at 128x128. Config errors: "category is null.", "missing icon.".

Side effect to tell designers: the monolith needs `EntityCodex.DiscoveredCount(category) >=
entityCountCompletionRequired` to advance: level Waking needs 7 discovered Basic entries (vanilla has 8), level
VoidAwakened needs 12 Advanced (vanilla has 17). Seven more entries per category make both easier, not harder.
Vanilla Ultimate entries are only VoidStructure and VoidNode (both `hideInPlaystyles: AmbientHorror`); no monolith
level counts Ultimate entries.

### 1.6 BodyDefs for odd creatures

Existing BodyDefs (parts / BodyPartGroups that tools may link to):

| BodyDef (source) | Suits | Groups available for tools |
|---|---|---|
| `Devourer` (Anomaly): MovingBody core, Neck/Head, 2 Fin, organs | eels, lampreys, whales, sharks, big maws | HeadAttackTool, LeftFin, RightFin |
| `Snake` (Core): SnakeBody, SnakeHead, SnakeMouth | eels, worms | HeadAttackTool, Mouth |
| `Crab` (Odyssey): AnimalShell, 8 InsectLeg, 2 Arm, Gills | crabs, isopods, lobsters | HeadAttackTool, Teeth, FrontLeftClaws, FrontRightClaws |
| `Snail` (Odyssey): SnailFoot, AnimalShell, 2 EyeStalk | snails, nudibranchs, shelled things | HeadAttackTool, Mouth |
| `Pinniped` / `PinnipedWithTusks` (Odyssey) | seal-like stalkers | HeadAttackTool, Teeth, FrontLeftPaw, FrontRightPaw (+TuskAttackTool) |
| `Larva` (Odyssey), `BeetleLike`, `BeetleLikeWithClaw` (Core) | segmented crawlers | HeadAttackTool, Mouth (+HeadClaw) |
| `Bulbfreak` (Anomaly): MovingBodyFleshbeast + 5 Tentacle | jellyfish, squid, polyps | HeadAttackTool, FirstTentacle..FifthTentacle, UpperHead, FullHead, Eyes |
| `Dreadmeld` (Anomaly): MovingBodyFleshbeast + 3 Tentacle + 2 FleshbeastSpike | kraken-ish masses | HeadAttackTool, First..ThirdTentacle, LeftSpike, RightSpike |
| `Noctol` (Anomaly) | fast clawed quadruped | HeadAttackTool, Teeth, FrontLeftClaw, FrontRightClaw |
| `Gorehulk` (Anomaly) | swollen humanoid | LeftFleshClub, RightFleshClub, LeftSpike/MiddleSpike/RightSpike, Teeth, HeadAttackTool |
| `Human` (Core; revenant, sightstealer use it) | drowned humanoids | LeftHand, RightHand, HeadAttackTool, Teeth, ... |
| `FleshmassNucleus` (Anomaly): ONE part `FleshmassNucleusCore` | immobile masses, eggs, "things" | Torso |
| `Nociosphere` (Anomaly): NociosphereShell + NociosphereCore + 4 ShellSection | spheres, shells, bells | Torso |
| `QuadrupedAnimalWithPaws` (Core; chimera) | generic beast | FrontLeftPaw, FrontRightPaw, Teeth, HeadAttackTool |

Bodies from Odyssey need `MayRequire="Ludeon.RimWorld.Odyssey"` on the race or a fallback; Odyssey is active for
this user but "must work if missing" applies.

Minimal custom body (pattern = FleshmassNucleus + the tags of `MovingBody`). Tags verified on vanilla parts:
`ConsciousnessSource`, `BloodPumpingSource`, `BloodFiltrationSource`, `SightSource`, `HearingSource`,
`ManipulationLimbCore` (FleshmassNucleusCore) and `MovingLimbCore` (MovingBody, SnakeBody).

```xml
<BodyPartDef>
  <defName>OS_MassCore</defName>
  <label>mass</label>
  <hitPoints>120</hitPoints>
  <permanentInjuryChanceFactor>0</permanentInjuryChanceFactor>
  <skinCovered>true</skinCovered>
  <bleedRate>0</bleedRate>                     <!-- nucleus: solid true, alive false, bleedRate 0 -->
  <frostbiteVulnerability>0.1</frostbiteVulnerability>
  <tags>
    <li>ConsciousnessSource</li>
    <li>BloodPumpingSource</li>
    <li>BloodFiltrationSource</li>
    <li>SightSource</li>
    <li>HearingSource</li>
    <li>ManipulationLimbCore</li>
    <li>MovingLimbCore</li>                    <!-- omit for an immobile thing and set race doesntMove + MoveSpeed 0 -->
  </tags>
</BodyPartDef>

<BodyDef>
  <defName>OS_Mass</defName>
  <label>mass</label>
  <corePart>
    <def>OS_MassCore</def>
    <height>Middle</height>
    <depth>Outside</depth>
    <groups>
      <li>Torso</li>
      <li>HeadAttackTool</li>                  <!-- so tools with linkedBodyPartsGroup HeadAttackTool validate -->
    </groups>
    <!-- child parts: <parts><li><def>Tentacle</def><customLabel>first tentacle</customLabel>
         <coverage>0.1</coverage><groups><li>FirstTentacle</li></groups></li></parts>
         coverage of children must sum to < 1 -->
  </corePart>
</BodyDef>
```

Safety: a single-part body means every hit lands on the core (dies at core HP x baseHealthScale); breathing /
metabolism / talking capacities have no source part, which is how FleshmassNucleus and Nociosphere already run
(**UNVERIFIED** in IL that a missing tag evaluates to 100 %, but vanilla ships exactly this). New
`BodyPartGroupDef`s need only `defName`, `label`, `labelShort` (see `Anomaly/Defs/Bodies/BodyPartGroups.xml`).
Reusable Anomaly part defs: `MovingBody` (40 hp, MovingLimbCore + ManipulationLimbCore), `Fin` (12 hp),
`Tentacle`, `MovingBodyFleshbeast`, `FleshbeastSpike`.

---------------------------------------------------------------------------------------------------------------

## 2. Non-pawn ("object") anomalies

| Anomaly | ThingDef / thingClass | Key comps | Notes |
|---|---|---|---|
| Golden cube | `GoldenCube`, `ThingWithComps`, category Item, `tickerType Normal`, `useHitPoints false`, `alwaysHaulable` | `CompProperties_Forbiddable`, `CompProperties_Studiable` (Advanced, 2, minMonolith 1, `showToggleGizmo true`, NO requiresHoldingPlatform), `CompProperties_StudyUnlocks` (threshold 4, thresholdRange 24~40), `CompProperties_GoldenCube : CompProperties_Interactable` (`CompGoldenCube : CompInteractable, IRoofCollapseAlert`) | An ITEM studied where it lies; arrives by `IncidentWorker_GoldenCubeArrival : IncidentWorker_MeteoriteImpact`; `ITab_StudyNotes` |
| Obelisks | abstract `WarpedObelisk` (BuildingBase, 3x3, Impassable, 3000 hp, `deconstructible false`, `claimable false`, `killedLeavings Shard 1`, `Graphic_ActivityMask`) -> `WarpedObelisk_Mutator/Duplicator/Abductor/Labyrinth` | `CompProperties_Activity` (startingRange 0.2~0.4, changePerDayBase 0.2, changePerDamage 0.001, warning 0.9, `ObeliskActivityWorker`), `CompProperties_Studiable` (Advanced 2, `studyEnabledByDefault false`, `showToggleGizmo`, `canBeActivityDeactivated`), `CompProperties_Obelisk{compClass CompObelisk_X, interactionEffectCooldownDays, rubbleFilthCount}`, `CompProperties_StudyUnlocks` (2, 10, 30), `CompProperties_ObeliskTriggerInteractor`, `CompProperties_ObeliskDeactivationInteractor{shardsRequired}`, `CompProperties_MeditationFocus` | `CompObelisk : ThingComp, IActivity`; arrive as skyfaller (`IncidentWorker_Obelisk` + 3 subclasses) |
| Nociosphere | PAWN (`MysteriousSphereEntityBase` : BasePawn, EntityMechanical, `doesntMove`, `alwaysAwake`, MoveSpeed 0, size (2,2)) | `CompProperties_Activity` (`NociosphereActivityWorker`, changePerDayOutside 0.05), `CompProperties_Studiable` (requiresHoldingPlatform), `CompProperties_Pushable`, `CompProperties_CauseHediff_AoE`, `CompProperties_Nociosphere` (an Interactable), `CompProperties_HoldingPlatformTarget{baseEscapeIntervalMtbDays -1, canBeExecuted false, hasAnimation false}` | an "object" that is technically a pawn so it can sit on a platform; capturable while DORMANT (see 4.2) |
| Fleshmass nucleus | PAWN, same base, body `FleshmassNucleus`, `Graphic_ActivityStaged` | Activity (`PawnActivityWorker`, `dirtyGraphicsOnActivityChange`, `changePerDamage 0`), Studiable, Pushable, `CompProperties_FleshmassNucleus` | same pattern |
| Fleshmass heart | `FleshmassHeart`, `Building_FleshmassHeart` (BuildingNaturalBase, 3x3, `destroyable false`, `useHitPoints false`) | `CompProperties_GrowsFleshmassTendrils{compClass CompFleshmassHeart}`, `CompProperties_BiosignatureOwner`, `CompProperties_Interactable{compClass CompDestroyHeart}`, `CompProperties_FleshmassBase` | not studiable itself; analysed through neural lump items |
| Pit gate | `PitGate`, thingClass `PitGate` (a `MapPortal`), 8x8, `altitudeLayer FloorEmplacement`, `destroyable false` | `ITab_ContentsMapPortal` | portal to a pocket map (`UndercaveMapGenerator`); incidents inside via `PitGateIncidentDef` |
| Harbinger tree | `Plant_TreeHarbinger`, thingClass `HarbingerTree` (TreeBase) | `CompProperties_SelfhealHitpoints`, `CompProperties_MeditationFocus`, `CompProperties_PlantPreventCutting` | spawned/maintained by `GameComponent_Anomaly.TrySpawnHarbingerTrees` (`MonolithLevelDef.desiredHarbingerTreeCount`) |
| Unnatural corpse | generated def (`ThingDefGenerator_Corpses.GenerateUnnaturalCorpseDef`), class `Verse.UnnaturalCorpse`, tracker `Verse.UnnaturalCorpseTracker` in `GameComponent_Anomaly.corpseTrackers`; codex entry has no linkedThings (`AnomalyUtility.GetCodexEntriesFor` special-cases it) | - | hard-coded; do not try to reuse |
| Void structure / node | `VoidStructure` (5x5), `VoidNode` (`Building`), `destroyable false` | `CompProperties_Interactable{compClass CompVoidStructure}`, Glower, PlantHarmRadius | Ultimate tier, NOT studiable (no CompStudiable) |
| Noctolith | `Noctolith` 2x2 building, 1000 hp | InspectString, Glower | plain destructible building with a codex entry |
| Revenant spine | item with `CompProperties_HoldingPlatformTarget{heldPawnKind Revenant, capturedLetterLabel, capturedLetterText}` + AttachPoints | | an ITEM carried to a platform that becomes a PAWN there (see 4.4) |

What an object anomaly can therefore be, with stock classes only:
1. Item or building + `CompProperties_Studiable` (no platform, optionally `showToggleGizmo`, `knowledgeFactorOutdoors`)
   + `CompProperties_StudyUnlocks` + `<inspectorTabs><li>ITab_StudyNotes</li></inspectorTabs>`. Colonists study it
   in place (`WorkGiver_StudyInteract` / `JobDriver_StudyInteract`); codex discovery on spawn.
2. Add `CompProperties_Activity`: a 0..1 activity bar (`ActivityGizmo`), rising `changePerDayBase` per day while
   dormant; colonists suppress it (ThingRequestGroup `Suppressable` = any def with CompActivity;
   `ActivitySuppressionUtility`). At 100 % `CompActivity.EnterActiveState()` calls `OnActivityActivated()` on every
   comp of the thing that implements `RimWorld.IActivity`:
   `void OnActivityActivated(); void OnPassive(); bool ShouldGoPassive(); bool CanBeSuppressed(); bool CanActivate();
   string ActivityTooltipExtra();`. Study knowledge is multiplied by `activityResearchFactorCurve` (0.5x at 0 %,
   2x at 99 %): the risk/reward loop. `CompActivity` public API: `ActivityLevel`, `IsActive`, `IsDormant`,
   `AdjustActivity(float delta)`, `SetActivity(float, bool dontDirtyGraphic)`, `EnterActiveState()`,
   `EnterPassiveState()`, `Deactivate()`. Custom rate: subclass `ActivityWorker` and override
   `float GetChangeRatePerDay(ThingWithComps thing)` and `void GetSummary(ThingWithComps thing, StringBuilder sb)`
   (`PawnActivityWorker` adds `changePerDayOutside` when outdoors, `changePerDayElectroharvester` when an
   electroharvester is attached, 0 when psychically suppressed).
3. Add a `CompInteractable` subclass (`CompProperties_Interactable`: `ticksToActivate`, `activeTicks`,
   `cooldownTicks`, `activateTexPath` (required), `activateLabelString`, `activateDescString`, `jobString`,
   `activatingString`, `activatingStringPending`, `guiLabelString`, `messageCompletedString`,
   `messageCooldownEnded`, `onCooldownString`, `targetingParameters`, `soundActivate`, `fleckOnUsed`...): gives a
   "send a colonist to do X" gizmo + float menu; override `protected virtual void OnInteracted(Pawn caster)` and
   `public virtual AcceptanceReport CanInteract(Pawn activateBy, bool checkOptionalItems)`.
4. "Sphere" pattern: a `doesntMove` pawn so it can be chained to a platform and escape/activate as a pawn.

---------------------------------------------------------------------------------------------------------------

## 3. Entity AI

### 3.1 Vanilla think trees (ThinkTreeDefs/*.xml), in priority order

- Shared head used by almost all: `Despawned` subtree, `Downed` subtree, (`BurningResponse`), `LordDuty` subtree,
  then **`ThinkNodeConditional_EscapingHoldingPlatform` -> `JobGiver_EscapingHoldingPlatform`** (a
  `JobGiver_AIFightEnemies` whose melee job sets `attackDoorIfTargetLost` and `canBashDoors`; satisfied while
  `CompHoldingPlatformTarget.isEscaping`). A custom tree that omits this node gives an escapee no escape behaviour.
- Constant tree for all: `Despawned`, then `ThinkNode_ConditionalCanDoLordJobNow` -> `LordDutyConstant`.
- **Devourer**: ... `ThinkNode_SubtreesByTag Devourer_PreMain`, `JobGiver_AIAbilityFight{targetAcquireRadius 65,
  targetKeepRadius 72, ability ConsumeLeap_Devourer}`, `JobGiver_ReactToCloseMeleeThreat{maxDistance 2.9}`,
  `JobGiver_AIFightEnemies{65, 72, allowTurrets}`, `Devourer_PreWander`, `JobGiver_WanderAnywhere{maxDanger Deadly,
  ticksBetweenWandersRange 120~240}`. Fights on its own without any Lord.
- **Gorehulk**: `JobGiver_FleeForDistance{enemyDistToFleeRange 2.9~7.9, fleeDistRange 13.5~20}`,
  `JobGiver_ReactToCloseMeleeThreat`, `JobGiver_AIAbilityFight{ability SpineLaunch_Gorehulk, skipIfCantTargetNow
  false, allowTurrets, needLOSToAcquireNonPawnTargets}`, `JobGiver_WanderHerd`. Ranged kiter template.
- **Noctol**: `ThinkNode_ConditionalMustKeepLyingDown`, Downed, BurningResponse, escaping node,
  `JobGiver_ReactToCloseMeleeThreat`, `ThinkNode_QueuedJob`, `ThinkNode_ConditionalForcedGoto`, LordDuty,
  `JobGiver_AIFightEnemies{30, 35}`, wander, `JobGiver_IdleError`. Pure melee, no special ability/comp: **the
  safest vanilla tree to reuse as-is** (`<thinkTreeMain>Noctol</thinkTreeMain>` + `NoctolConstant`). Light
  slowdown is not in the tree: it is the kind's starting hediff `LightExposure` + `CompNoctolEyes`.
- **Sightstealer**: LordDuty, escaping node, `JobGiver_SightstealerAttack` (fields `targetAcquireRadius`;
  `FindPawnTarget`, melee chase), `JobGiver_WanderHerd`. Invisibility = kind `startingHediffs: HoraxianInvisibility`
  (HediffDef with `HediffCompProperties_Invisibility{visibleToPlayer false, fadeDurationTicks 60,
  recoverFromDisruptedTicks 90, affectedByDisruptor}` + `HediffCompProperties_DisappearsOnDeath`) driven by
  `CompSightstealer` (detection radius checks every `CheckDetectedIntervalTicks`, `Notify_UsedVerb` reveals, ambush
  call). API: `InvisibilityUtility.GetInvisibilityComp(pawn)`, `.IsPsychologicallyInvisible(pawn)`,
  `.IsHiddenFromPlayer(pawn)`; `HediffComp_Invisibility.BecomeVisible(bool instant)`, `.BecomeInvisible(bool
  instant)`, `.DisruptInvisibility()`, `.PsychologicallyVisible`. ThingComps get `Notify_BecameVisible()`,
  `Notify_BecameInvisible()`, `Notify_ForcedVisible()`. Reusing `HoraxianInvisibility` on our own kind works without
  CompSightstealer (then our comp must decide when to call BecomeVisible/BecomeInvisible; **UNVERIFIED** how the
  hediff behaves with nobody driving it: `ShouldBeVisible`/`ForcedVisible` are private getters).
- **Revenant**: no LordDuty; four `ThinkNode_ConditionalRevenantState{state Wander|Attack|Escape|Sleep}` each with
  `JobGiver_RevenantWander/Attack/Escape/Sleep`. State machine in `CompRevenant` (`revenantState`, `SetState`,
  `Hypnotize(Pawn victim)`, victims list, smear trail, `CheckIfHeard/CheckIfSeen` letters, biosignature). Hypnosis
  bookkeeping is global: `GameComponent_Anomaly.Hypnotize(pawn, instigator, ticks)`, `EndHypnotize`,
  `IsPawnHypnotized`, hediff `RevenantHypnosis`. Tightly coupled (JobDefs RevenantAttack/Wander/Escape/Sleep,
  `PawnKindDefOf.Revenant` checks, `RevenantUtility`): copy the IDEA with our own comp + job givers, do not reuse
  the classes.
- **Chimera**: tree is only Downed, BurningResponse, LordDuty, escaping node, wander, IdleError: all behaviour comes
  from `LordJob_ChimeraAssault` (stalk <-> attack: duties `ChimeraStalkWander` [`JobGiver_ChimeraAttackNearbyHumans`
  + `JobGiver_WanderHerd`], `ChimeraStalkFlee` [`JobGiver_FleeImmediateThreat`], `ChimeraAttack`
  [`JobGiver_AIFightEnemies` 65/72, `JobGiver_AIGotoNearestHostile`, `JobGiver_Manhunter`]; constants
  `StalkToAttackMTBDays`, `AttackToStalkMTBHours`, `ChanceToFleeOnDown`). The "stalks, then commits" template.
- **Metalhorror**: MustKeepLyingDown, Downed, Burning, escaping, ReactToCloseMeleeThreat, `MentalStateNonCritical`,
  LordDuty, `JobGiver_MetalhorrorFight`, wander (`canBashDoors`, `expireOnNearbyEnemy`); dormancy via
  `CompCanBeDormant`/`CompWakeUpDormant`.
- **Shambler** (a MutantDef, not a race): `ThinkNode_ConditionalDowned` + `ThinkNode_ConditionalCanCrawl`,
  QueuedJob, escaping, ReactToCloseMeleeThreat, LordDuty, `JobGiver_ShamblerFight{20, 30}`,
  `JobGiver_ShamblerWander{wanderRadius 5}`.
- **Nociosphere**: `ThinkNode_ActivityModePassive` -> `JobGiver_ActivityDormant`; then `JobGiver_NociosphereDepart`,
  `JobGiver_NociosphereSkip`, `JobGiver_NociosphereFight`, `JobGiver_Idle`. **FleshmassNucleus**: only
  `JobGiver_Idle`.
- **Devourer swallow**: ability `ConsumeLeap_Devourer` (`verbClass Verb_CastAbilityConsumeLeap`, `jobDef CastJump`,
  range 9.9, `CompProperties_ConsumeLeap`) -> `CompAbilityEffect_ConsumeLeap.OnJumpCompleted` ->
  `CompDevourer.StartDigesting(IntVec3 origin, LocalTargetInfo target)`: applies `DamageDefOf.AcidBurn` 99 once,
  `victim.DeSpawn()`, `innerContainer.TryAdd(victim)` (**`CompDevourer : ThingComp, IThingHolder` with
  `ThingOwner<Thing> innerContainer`: the victim is physically held inside the devourer pawn**), starts job
  `DevourerDigest`, animation `DevourerDigesting`; `ticksToDigestFully` from `bodySizeDigestTimeCurve`; damage per
  `timeDamageCurve`; `Notify_Downed` / `Notify_Killed` / `AbortDigestion` drop the victim (`DropPawn`),
  `CompleteDigestion` deals `completeDigestionDamage` and regurgitates. Reusable only together with the ability +
  job + animation defs; for our own swallower copy the pattern (comp implementing IThingHolder).

### 3.2 "Just attacks colonists": two working set-ups

A. Think tree only (no Lord): put `JobGiver_AIFightEnemies` (and optionally `JobGiver_AIAbilityFight`) after the
   LordDuty + escaping nodes, as Devourer/Noctol do. The pawn of faction Entities then attacks any hostile it
   acquires within `targetAcquireRadius`; with nothing in range it wanders. Good for lurkers.
B. Lord: `LordMaker.MakeNewLord(Faction.OfEntities, new LordJob_X(...), map, pawns)`. Stock jobs:
   `LordJob_DevourerAssault()` (duty `DevourerAssault`: ability fight, AIFightEnemies, `JobGiver_AITrashColonyClose`,
   `JobGiver_AITrashBuildingsDistant`, `JobGiver_AIGotoNearestHostile`), `LordJob_SightstealerAssault`,
   `LordJob_ChimeraAssault`, abstract `LordJob_EntitySwarm(IntVec3 startPos, IntVec3 destPos)` (travel across the
   map), and generic `LordJob_AssaultColony(Faction, bool canKidnap, bool canTimeoutOrFlee, bool sappers, bool
   useAvoidGridSmart, bool canSteal, bool breachers, bool canPickUpOpportunisticWeapons)`. A Lord makes them walk
   to the colony from anywhere on the map; without one they only react to what comes near. Capture removes the pawn
   from its lord (`Lord.Notify_PawnLost(pawn, PawnLostCondition 4)` in `Notify_HeldOnPlatform`).

### 3.3 Recommended custom tree (XML only, stock nodes)

```xml
<ThinkTreeDef>
  <defName>OS_AquaticEntity</defName>
  <thinkRoot Class="ThinkNode_Priority">
    <subNodes>
      <li Class="ThinkNode_Subtree"><treeDef>Despawned</treeDef></li>
      <li Class="ThinkNode_Subtree"><treeDef>Downed</treeDef></li>
      <li Class="ThinkNode_Subtree"><treeDef>LordDuty</treeDef></li>
      <li Class="ThinkNodeConditional_EscapingHoldingPlatform">
        <subNodes><li Class="JobGiver_EscapingHoldingPlatform" /></subNodes>
      </li>
      <li Class="ThinkNode_SubtreesByTag"><insertTag>OS_AquaticEntity_PreMain</insertTag></li>
      <!-- our own job givers go here, e.g. <li Class="OpenSeas.JobGiver_OSStalk" /> -->
      <li Class="JobGiver_ReactToCloseMeleeThreat"><maxDistance>2.9</maxDistance></li>
      <li Class="JobGiver_AIFightEnemies">
        <targetAcquireRadius>45</targetAcquireRadius>
        <targetKeepRadius>55</targetKeepRadius>
      </li>
      <li Class="JobGiver_WanderAnywhere">
        <maxDanger>Deadly</maxDanger>
        <ticksBetweenWandersRange>120~240</ticksBetweenWandersRange>
      </li>
    </subNodes>
  </thinkRoot>
</ThinkTreeDef>
<ThinkTreeDef>
  <defName>OS_AquaticEntityConstant</defName>
  <thinkRoot Class="ThinkNode_Priority">
    <subNodes>
      <li Class="ThinkNode_Subtree"><treeDef>Despawned</treeDef></li>
      <li Class="ThinkNode_ConditionalCanDoLordJobNow">
        <subNodes><li Class="ThinkNode_Subtree"><treeDef>LordDutyConstant</treeDef></li></subNodes>
      </li>
    </subNodes>
  </thinkRoot>
</ThinkTreeDef>
```

Ease ranking for reuse: Noctol tree (as-is) > Devourer/Gorehulk pattern with our own AbilityDef in
`JobGiver_AIAbilityFight` (fields `ability`, `skipIfCantTargetNow`; the kind must list the ability) > Chimera
lord-driven stalk (needs our own LordJob if numbers/messages differ) > Sightstealer invisibility (hediff reusable,
comp not) > Revenant / Metalhorror / Nociosphere (bespoke; re-implement).

---------------------------------------------------------------------------------------------------------------

## 4. Capture and containment, as coded

### 4.1 Objects

- **Holder building**: `Building_HoldingPlatform : Building, IThingHolderWithDrawnPawn, IThingHolder,
  IRoofCollapseAlert, ISearchableContents`. Fields `ThingOwner innerContainer`, `heldPawnStartTick`. Props
  `HeldPawn`, `Occupied`, `HasAttachedElectroharvester`, `HasAttachedBioferriteHarvester`; `EjectContents()`
  (clears chains, `Notify_ReleasedFromPlatform`, `innerContainer.TryDropAll(Position, Map, ...)`);
  `Notify_PawnDied`; virtual `DrawAt`, `DynamicDrawPhaseAt` (draws the held pawn at `DrawPos + PawnDrawOffset
  (0,0,0.15)`, facing South), `GetGizmos`, `GetInspectString`, `GetFloatMenuOptions`, `Tick`.
  `DrawAt` draws `ChainsUntetheredGraphic` (from `untetheredGraphicTexPath`, sized `def.graphicData.drawSize`)
  whenever no pawn is held, chains (`DrawChains`) otherwise.
- **Holder comp**: abstract `CompProperties_EntityHolder{containmentFactor = 1}` /
  abstract `CompEntityHolder` (`ContainmentStrength` = `parent.GetStatValue(StatDefOf.ContainmentStrength, true,
  15)` (15-tick cache), abstract `Available`, `HeldPawn`, `Container`, `EjectContents()`; protected
  `HoldingPlatform` = `(Building_HoldingPlatform)parent` **hard cast**). Concrete:
  `CompProperties_EntityHolderPlatform{untetheredGraphicTexPath, tilingChainTexPath, baseChainFastenerTexPath,
  targetChainFastenerTexPath, entityLungeSoundHi, entityLungeSoundLow}` / `CompEntityHolderPlatform`
  (`Available` = `!HoldingPlatform.Occupied`). ThingRequestGroup `EntityHolder` (value 33) = any def with a comp
  assignable to CompEntityHolder.
- Vanilla defs: abstract `HoldingPlatformBase` (FurnitureBase; thingClass Building_HoldingPlatform; size (3,3);
  `tickerType Normal`; `drawerType RealtimeOnly`; `minMonolithLevel 1`; `designationCategory Anomaly`;
  `ITab_Entity`; `CompProperties_AffectedByFacilities{linkableFacilities: Electroharvester, ElectricInhibitor,
  ShardInhibitor, BioferriteHarvester}`; MeditationFocus (Void, `FocusStrengthOffset_OccupiedHoldingPlatform`
  0.16); `CompProperties_AttachPoints` with CableConnection0..3 at (0,0,0) and PlatformRestraint0..3 at
  (+-1.32, 0, +-1.3)). `HoldingSpot` (free, `containmentFactor 0.7`, rope textures), `HoldingPlatform` (40 steel,
  research `EntityContainment`, chain textures).
- **Custom holders must be `Building_HoldingPlatform` (or a subclass) with `CompProperties_EntityHolderPlatform`.**
  Hard dependencies on that class: `CompEntityHolder.HoldingPlatform` cast; `CompHoldingPlatformTarget.HeldPlatform`
  = `parent.ParentHolder as Building_HoldingPlatform`; `CompStudiable.EverStudiableCached` requires
  `ParentHolder is Building_HoldingPlatform`; `FloatMenuOptionProvider_CaptureEntity` enumerates
  `map.listerBuildings.AllBuildingsColonistOfClass<Building_HoldingPlatform>()`; `StudyUtility` and
  `Alert_InsufficientContainmentStrength` test `is Building_HoldingPlatform`. Other sizes than 3x3 are fine as long
  as graphicData + attach points are adjusted. Skeleton for the waterlocked vault:

```xml
<ThingDef ParentName="HoldingPlatformBase">
  <defName>OS_WaterlockedVault</defName>
  <label>waterlocked vault</label>
  <thingClass>OpenSeas.Building_OSVault</thingClass>        <!-- : Building_HoldingPlatform -->
  <graphicData>
    <texPath>Things/Building/OS_Vault/OS_Vault</texPath>
    <graphicClass>Graphic_Single</graphicClass>
    <drawSize>(3, 3)</drawSize>
  </graphicData>
  <statBases>
    <MaxHitPoints>1200</MaxHitPoints>
    <WorkToBuild>12000</WorkToBuild>
    <Flammability>0</Flammability>
    <ContainmentStrength>80</ContainmentStrength>          <!-- see 4.5: counted even outdoors / unroofed -->
  </statBases>
  <!-- HoldingPlatformBase sets terrainAffordanceNeeded Medium, which no water terrain has. Vanilla water:
       WaterShallow/WaterOceanShallow/WaterMovingShallow = ShallowWater, WaterproofConduitable, Bridgeable, Walkable
       (+MovingFluid on moving); WaterMovingChestDeep = Bridgeable, Walkable, MovingFluid; WaterDeep/WaterOceanDeep =
       NO affordances at all, passability Impassable, changeable false. So: null the affordance (Core precedent:
       Buildings_Furniture.xml) and gate placement with our own PlaceWorker (4.8, C). -->
  <terrainAffordanceNeeded IsNull="True" />
  <placeWorkers><li>OpenSeas.PlaceWorker_OSOnWater</li></placeWorkers>
  <minifiedDef IsNull="True" />                            <!-- FurnitureBase makes it minifiable otherwise -->
  <thingCategories Inherit="False" />
  <comps>
    <li Class="CompProperties_EntityHolderPlatform">
      <containmentFactor>1.0</containmentFactor>
      <untetheredGraphicTexPath>Things/Building/HoldingPlatform/HoldingPlatform_ChainsUntethered</untetheredGraphicTexPath>
      <tilingChainTexPath>Things/Building/HoldingPlatform/HoldingPlatform_EntityChain_StrongOutline</tilingChainTexPath>
      <baseChainFastenerTexPath>Things/Building/HoldingPlatform/HoldingPlatform_ChainFastener</baseChainFastenerTexPath>
      <targetChainFastenerTexPath>Things/Building/HoldingPlatform/HoldingPlatform_ChainFastener_StrongOutline</targetChainFastenerTexPath>
      <entityLungeSoundHi>EntityChainHigh</entityLungeSoundHi>
      <entityLungeSoundLow>EntityChainLow</entityLungeSoundLow>
    </li>
    <li Class="OpenSeas.CompProperties_OSContainment" />   <!-- our ThingComp: GetStatOffset etc., see 4.7(b) -->
  </comps>
</ThingDef>
```
  (The four vanilla texture paths above exist: verified as file names in mod 3538584455, together with
  `HoldingPlatform_RopesUntethered`, `HoldingPlatform_EntityRope`, `HoldingPlatform_RopeFastener`,
  `HoldingPlatform_EntityChain`, `HoldingPlatformChains_Tethered`. A different draw size than 3x3 stretches the
  untethered overlay, because it is built with `def.graphicData.drawSize`.)
- **What a subclass / a different def can change without Harmony** (all read from IL):
  - `virtual` on Building_HoldingPlatform: `float HeldPawnDrawPos_Y` (= DrawPos.y + 0.03658537),
    `float HeldPawnBodyAngle` (= Rotation.AsAngle), `PawnPosture HeldPawnPosture` (constant 3),
    `void SpawnSetup(Map, bool)`, `void DeSpawn(DestroyMode)`, `protected void Tick()`,
    `void DynamicDrawPhaseAt(DrawPhase phase, Vector3 drawLoc, bool flip)` (this is what draws the HELD PAWN: it
    calls `HeldPawn.Drawer.renderer.DynamicDrawPhaseAt(phase, DrawPos + PawnDrawOffset, Rot4.South (East for
    shambler animals), true)`; override it to hide a submerged captive, draw it lower, or draw only a shadow),
    `protected void DrawAt(Vector3 drawLoc, bool flip)` (base graphic, then `DrawChains()` if occupied else the
    untethered overlay at +0.05 y), `GetGizmos`, `GetInspectString`, `GetFloatMenuOptions`, `GetInspectTabs`,
    `ExposeData`. NOT virtual: `PawnDrawOffset` ((0,0,0.15)), `HeldPawn`, `Occupied`, `EjectContents()`,
    `AnimationAlpha`; `DrawChains()` and the chain builders are private.
  - Per DEF, no code: all four chain/rope textures and the two lunge sounds (so kelp, anchor chain, salt rope or a
    fully transparent PNG are a texture choice), `containmentFactor`, `statBases ContainmentStrength`,
    `linkableFacilities`, size, the platform's own `PlatformRestraint0..3` anchor offsets.
  - No chains at all: chains are built in `Tick()` only when `GetComp<CompAttachPoints>() != null`, and
    `DrawChains()` returns when `chains == null`. A holder def that does not inherit `HoldingPlatformBase` (or uses
    `<comps Inherit="False">`) and has no `CompProperties_AttachPoints` draws no restraints. The untethered overlay
    is still drawn while empty, so `untetheredGraphicTexPath` must always be a real texture. Such a def MUST still
    carry `CompProperties_AffectedByFacilities`: the platform dereferences that comp without a null check every
    tick while occupied (trap described in 4.8.3).
  - The lunge/wiggle animation runs from `Tick()` (`Rand.MTBEventOccurs(100, 1, 1)` -> `UpdateAnimation()`): needs
    the ENTITY's `hasAnimation true`, entity not downed, and it lunges toward the first colonist within radius 4
    (`AnimationDefOf.HoldingPlatformLungeUp/Right/Left/Down`, else `HoldingPlatformWiggleLight/Intense`).
    Set `hasAnimation false` on entities that should sit perfectly still (far more unsettling for some).
- **Life-cycle facts**: `SpawnSetup` sets `Find.Anomaly.hasBuiltHoldingPlatform = true` and refreshes the study
  cache. `DeSpawn` (destroyed, deconstructed, minified) calls `EjectContents()` unless
  `BeingTransportedOnGravship`: **breaking the holder frees the entity**, which drops with
  `innerContainer.TryDropAll(Position, Map, ThingPlaceMode.Near)`. `Notify_PawnDied` drops the corpse and sends
  `EntityDiedOnHoldingPlatform` unless the damage def is an execution. `Tick` applies the electroharvester burn
  (`Rand.MTBEventOccurs(2 days)`, `FloatRange Damage` 1~3 ElectricalBurn). Held things tick: `Thing.DoTick` ticks
  the contents of every `IThingHolder`, so the entity's comps and hediffs keep running on the platform.
- **What the platform shows of its captive** (matters for surfacing our own containment rules):
  `GetInspectString` = base string, `HoldingThing: <name>` (red plus `HoldingPlatformRequiresStrength` when
  `!ContainmentUtility.SafelyContains`), then `CompStudiable.GetInspectStringExtraFor(heldPawn)`, then the
  `CompInspectStringExtra()` of the held pawn's **`CompProducesBioferrite` only**. `GetGizmos` = the building's own
  gizmos, then `CompGetGizmosExtra()` of the held pawn's **`CompActivity`, `CompStudiable` and
  `CompHoldingPlatformTarget` only**, then the select-contained-item gizmo and the dev gizmo "DEV: Timed escape".
  Inspect strings and gizmos of OUR comps on the entity are therefore invisible while it is held: see 4.7 (c).
- **Build menu gating**: `Designator_Build.Visible` hides a def when `minMonolithLevel > Find.Anomaly.HighestLevelReached`
  and `Find.Anomaly.GenerateMonolith` (so always visible in Ambient Horror), when research is missing, and when
  `Difficulty.AllowedToBuild(def)` is false. Inheriting `HoldingPlatformBase` gives `minMonolithLevel 1`,
  `designationCategory Anomaly` and `buildingTags Anomaly` for free.
- **Target comp**: `CompHoldingPlatformTarget : ThingComp`. Fields: `Thing targetHolder` (where the player ordered
  it taken), `bool isEscaping`, `EntityContainmentMode containmentMode` (enum `MaintainOnly, Study, Release,
  Execute`; set to `Study` on capture), `bool extractBioferrite`. Props: `EntityHolder` (comp of targetHolder),
  `HeldPlatform`, `CurrentlyHeldOnPlatform`, `CanBeCaptured`, `CanStudy`, `StudiedAtHoldingPlatform`. Methods:
  `Notify_HeldOnPlatform(ThingOwner newOwner)`, `Notify_ReleasedFromPlatform()`, `Escape(bool initiator)`.
  Static curve `JoinEscapeChanceFromEscapeIntervalCurve` (MTB 120 d -> 0.33, 60 -> 0.5, 10 -> 0.9).

### 4.2 Who can be captured

`CanBeCaptured` (pawn parent): false if `Faction == Faction.OfPlayer`; mutants need
`MutantDef.canBeCapturedToHoldingPlatform`; false if it has CompStudiable and
`Find.Anomaly.HighestLevelReached < Props.minMonolithLevelForStudy` and `Find.Anomaly.GenerateMonolith` (so in
Ambient Horror there is no level gate); then true iff **`pawn.Downed` OR its ParentHolder is a `Pawn_CarryTracker`
OR (it has CompActivity and `IsDormant`)**. Non-pawn parent: always true.
`StudiedAtHoldingPlatform`: `EverStudiable` (pawn: CompStudiable present and `AnomalyKnowledge > 0`; non-pawn: true)
and not (`IsAnimal` && !IsAnomalyEntity), and not an ordinary humanlike.

### 4.3 The three UI entry points and the job

1. Gizmo on the entity (`CompHoldingPlatformTarget.CompGetGizmosExtra`): label key `CaptureEntity` + "...", icon
   `UI/Commands/CaptureEntity`, disabled with `NoHoldingPlatformsAvailable` when
   `!StudyUtility.HoldingPlatformAvailableOnCurrentMap()`. Action:
   `StudyUtility.TargetHoldingPlatformForEntity(null, parent, false, null)`. While a target is set: `CancelCapture`.
   When held: `TransferEntity` (`TargetHoldingPlatformForEntity(null, parent, true, HeldPlatform)`), dev gizmos
   "DEV: Escape", "DEV: Kill".
2. Right-click with a colonist on a downed entity: `FloatMenuOptionProvider_CaptureEntity.GetOptionsFor(Thing
   clickedThing, FloatMenuContext context)`. Option "Capture X" auto-picks a holder:
   `GenClosest.ClosestThing_Global_Reachable(..., buildings, ..., priorityGetter = b__1)` where buildings = all
   colonist `Building_HoldingPlatform` with `!Occupied && pawn.CanReserveAndReach(x)` (closure `b__0`), and the
   priority `b__1(Thing t)` = `ContainmentStrength >= entity.MinimumContainmentStrength ? strength /
   max(dist, 1) : 0`. It then sets `holdComp.targetHolder = building` and orders `JobDefOf.CarryToEntityHolder`.
   Second option "Capture X (ChooseEntityHolder...)" -> `TargetHoldingPlatformForEntity(pawn, clickedThing)`.
   If no holder is "safe": message `MessageNoRoomWithMinimumContainmentStrength` (warning only).
3. Right-click a holder while carrying a pawn: `FloatMenuOptionProvider_CarryingPawn.CaptureEntity(Thing clickedThing,
   FloatMenuContext context, Pawn carriedPawn, out FloatMenuOption option)` (private, returns bool).
   Transfer between holders: `FloatMenuOptionProvider_TransferEntity` (closure fields `context`, `heldPawn`,
   `clickedThing`; `b__0(Thing b)` filter, `b__1(Thing t)` priority, `b__2()` action).

`StudyUtility.TargetHoldingPlatformForEntity(Pawn carrier, Thing entity, bool transferBetweenPlatforms = false,
Thing sourcePlatform = null)` builds a closure and calls `Find.Targeter.BeginTargeting(TargetingParameters.ForBuilding(),
action, highlightAction, targetValidator, ...)`:
- Display class: **`RimWorld.StudyUtility+<>c__DisplayClass0_0`**, fields **`Pawn carrier`, `bool
  transferBetweenPlatforms`, `Thing entity`, `Thing sourcePlatform`**.
- Validator: **`bool <TargetHoldingPlatformForEntity>g__ValidateTarget|0(LocalTargetInfo t)`** (instance method of
  the display class): `t.HasThing && t.Thing.TryGetComp<CompEntityHolder>(out c) && c.HeldPawn == null &&
  (carrier == null || carrier.CanReserveAndReach(t.Thing, PathEndMode.Touch(2), Danger.Some(2), 1, -1, null,
  false))`. Used by the targeter, by the highlight (`b__3`) and by the arrows drawn on all valid holders (`b__5`).
- Other members: `g__CanReserveForTransfer|1(LocalTargetInfo t)`, `b__2(LocalTargetInfo t)` = the click action
  (sets `entity.TryGetComp<CompHoldingPlatformTarget>().targetHolder = t.Thing`; if `carrier != null` makes
  `JobDefOf.CarryToEntityHolder` (targetA = holder, targetB = entity, count 1) or
  `JobDefOf.TransferBetweenEntityHolders` (A = source platform, B = destination, C = entity) and
  `TryTakeOrderedJob`; if `!ContainmentUtility.SafelyContains(t.Thing, entity)` shows
  `MessageTargetBelowMinimumContainmentStrength`), `b__4` = mouse label ("FloatMenuContainmentStrength: X" /
  "FloatMenuContainmentRequires: Y", red when unsafe).
- With `carrier == null` (gizmo) only `targetHolder` is set; `WorkGiver_TakeEntityToHoldingPlatform`
  (`PotentialWorkThingRequest` = group HoldingPlatformTarget (31)) then gives `CarryToEntityHolder` to whoever can
  reserve/reach both, if the entity `ThreatDisabled`.

Job: `JobDriver_CarryToEntityHolder` (`DestHolderIndex` = A, `TakeeIndex` = B). Fail conditions:
`<MakeNewToils>b__8_0` = `!DestHolder.Available`; `b__8_1` = takee is a pawn with CompActivity that is not dormant;
`b__8_2` = takee's `EntityHolder != DestHolder` (order changed). Toils: goto takee, `Toils_Haul.StartCarryThing`,
goto holder, then `ChainTakeeToPlatformToils(Pawn taker, Thing takee, CompEntityHolder platform, TargetIndex
platformIndex)` whose final action (`<>c__DisplayClass9_0.<ChainTakeeToPlatformToils>b__0`) does
`platform.Container.TryAddOrTransfer(takee)` then `comp.Notify_HeldOnPlatform(platform.Container)` and the optional
`capturedLetterLabel/Text` letter. Related: `JobDriver_CarryToEntityHolderAlreadyHolding`,
`JobDriver_TransferBetweenEntityHolders`, `JobDriver_ReleaseEntity`, `JobDriver_ExecuteEntity`,
`JobDriver_ExtractBioferrite`, `JobDriver_StudyInteract`; work givers `WorkGiver_TransferEntity`,
`WorkGiver_ReleaseEntity`, `WorkGiver_ExecuteEntity`, `WorkGiver_TendEntity` (base `WorkGiver_EntityOnPlatform`).

### 4.4 `Notify_HeldOnPlatform(ThingOwner newOwner)`

Sets `targetHolder = null`; for a pawn: `mindState.lastAssignedInteractTime = now`,
`PawnComponentsUtility.AddAndRemoveDynamicComponents`. If `Props.heldPawnKind != null` (item form): generates that
pawn kind for `Faction.OfEntities`, adds it to `newOwner`, calls its own `Notify_HeldOnPlatform`, (revenant: copies
biosignature), `Find.HiddenItemsManager.SetDiscovered(def)`, destroys the item. Otherwise `containmentMode = Study`;
removes the pawn from its Lord; `CompActivity.Notify_HeldOnPlatform()` (enables suppression);
`Find.StudyManager.UpdateStudiableCache(HeldPlatform, map)`; tutor concepts.

### 4.5 Containment strength: exact formula

`StatDef ContainmentStrength` (worker `StatWorker_ContainmentStrength`, category `Containment`, `minValue 0`,
`defaultBaseValue 0`, `cacheable true`, toStringStyle FloatOne). `StatDef MinimumContainmentStrength` (worker only
overrides `ShouldShowFor` = `ContainmentUtility.ShowContainmentStats(thing)`; the value is plain statBases).
`StatDef ColdContainmentBonus` (worker returns `ColdEscapeFactorCurve(ambient) - 1`).

`GetValueUnfinalized(StatRequest req, bool applyPostProcess)` = **`base.GetValueUnfinalized(req, ...)` +
`CalculateValues(req).Sum`**.

- The base part is the normal StatWorker pipeline for the HOLDER building: its `statBases`
  `ContainmentStrength` (vanilla platforms have none = 0) + every `ThingComp.GetStatOffset(stat)` of the holder
  (this is how facilities add: `CompAffectedByFacilities.GetStatOffset` sums `statOffsets` of linked ACTIVE
  facilities) x every `ThingComp.GetStatFactor(stat)`.
- `CalculateValues` (private, returns private struct `ContainmentStrengthValues`): if no thing, no map, no room
  (`thing.GetRoom(RegionType.Set_All)`), or `room.TouchesMapEdge` -> all zero. Else with
  `outdoors = room.PsychologicallyOutdoors`:
  - `lighting` = (sum over room cells of `map.glowGrid.GroundGlowAt(c)`) / `room.CellCount` x **10**
    (`LightingMultiplier`); 0 when outdoors.
  - when NOT outdoors:
    - `wallHp` = `WallContainmentStrengthFromHPCurve` ( (0,0) (1000,100) (10000,150) ) evaluated at the AVERAGE
      `HitPoints` of every non-door edifice on `room.BorderCellsCached.Distinct()` (0 if none).
    - `doorHp` = average `HitPoints` of the room's doors / **5** (`DoorHpDivisor`); **0 if any door has
      `ContainmentBreached`** (held/forced open; `AnyDoorForcedOpen(room)` is the public static test).
    - `floor` = average `terrain.statBases[ContainmentStrength]` over unfilled room cells (bioferrite plate
      terrain = 15; any TerrainDef may carry this stat base).
    - `otherHoldingPlatformsCount` = things in `room.ContainedAndAdjacentThings` in group EntityHolder other than
      this one (occupied or not).
    - `holderFactor` = `CompEntityHolder.Props.containmentFactor` (1 if no comp; local default 1).
  - `sum0 = lighting + wallHp + doorHp + floor`; `otherHoldingPlatformsOffset = sum0 x 0.9^count - sum0`
    (each extra holder in the room = -10 % compounding, `OtherHoldingPlatformsFactor` 0.9).
  - `fullyRoofed` = **-30** (`NotFullyRoofed`) if indoors and `room.OpenRoofCount > 0`, else 0.
  - `globalOffset` = 0 (never set).
  - `Sum = (lighting + wallHp + doorHp + otherHoldingPlatformsOffset + globalOffset + fullyRoofed + floor) x
    holderFactor`.
- Consequences: a holder that is psychologically outdoors, or whose room touches the map edge, gets NOTHING from
  the room: only base statBases + comp/facility offsets. **Giving our vault its own `statBases
  ContainmentStrength` makes it work on open water with no room at all.** `StatWorker_ContainmentStrength.ShouldShowFor`
  is true when the def has the holder comp or a non-zero ContainmentStrength stat base.
- Facilities (all `CompProperties_Facility.statOffsets`, linked through the holder's
  `CompProperties_AffectedByFacilities.linkableFacilities`): `ElectricInhibitor` +10 (powered 70 W, maxSimultaneous
  6, maxDistance 4, minDistance 1, `mustBePlacedFacingThingLinear`, `PlaceWorker_ElectricInhibitor`),
  `ShardInhibitor` +20 (maxSimultaneous 1, maxDistance 5.9, `requiresLOS false`, costs 1 Shard),
  `Electroharvester` -25 (`compClass CompFacilityInactiveWhenElectricityDisabled`, maxDistance 5.1; also damages
  the entity: `Rand.MTBEventOccurs(2 days)` ElectricalBurn; halves study knowledge; adds
  `changePerDayElectroharvester` activity), `BioferriteHarvester` -15 (maxDistance 5.1; `Building_BioferriteHarvester`).
  A new facility for our vault = a building with `CompProperties_Facility{statOffsets ContainmentStrength}` listed
  in the vault's `linkableFacilities` (vanilla platforms would need a patch to their list).
- Cold: only things whose `CompProperties_HoldingPlatformTarget` has `getsColdContainmentBonus true`. Vanilla sets
  it on the fleshbeast base (`Races_Fleshbeasts.xml`), on the Core animal base (`Races_Animal_Base.xml`) and on
  humanlikes (`Races_Humanlike.xml`); none of the seven "Races_Entities_Misc" entities has it. Effect: escape MTB x
  `ColdEscapeFactorCurve(pawn.AmbientTemperature)` ((-30 C, 1.5) (0 C, 1.0)), shown as `FactorForColdCaptivity`
  and as stat `ColdContainmentBonus` (= curve - 1). It multiplies the escape interval, not the strength stat, and
  at best gives +50 %: a "cold hold" that must really matter needs a containment condition on top (4.8).

### 4.6 Escape

`CompHoldingPlatformTarget.CompTick` -> `CaptivityTick(pawn)` while held: `mindState.entityTicksInCaptivity++`;
every **2500 ticks**: `mtb = ContainmentUtility.InitiateEscapeMtbDays(pawn, null)`; if `mtb >= 0` and
`Rand.MTBEventOccurs(mtb, 60000, 2500)` -> `Escape(true)`. (The pawn and its comps DO tick while held.)

`ContainmentUtility.InitiateEscapeMtbDays(Pawn pawn, StringBuilder sb = null)` returns MTB in days, -1 = cannot:
- `CanParticipateInEscape(pawn, sb)`: false if Downed ("EntityDowned"), no comp, not held, or
  `baseEscapeIntervalMtbDays <= 0` ("IncapableOfEscaping").
- `mtb = baseEscapeIntervalMtbDays`
  `x 1 / Clamp(Moving capacity, 0.01, 1)` (key `FactorForMovement`)
  `x DaysInCaptivityEscapeFactorCurve(days held)` ( (15,1) (60,1.2) (120,1.5) (240,2) ) (`FactorForDaysInCaptivity`)
  `x EscapeIntervalMultiplierFromContainmentStrengthCurve(holderStrength - MinimumContainmentStrength)`
  ( (-0.001, 0.05) (0, 1) (100, 3) (200, 8) ) (`FactorContainmentStrength`): **below minimum = 20x more escapes**
  `x ColdEscapeFactorCurve(ambient)` when `getsColdContainmentBonus` (`FactorForColdCaptivity`).
- When `sb` is given each factor is appended as `"  - <label>: x<percent>"`. Callers: `CaptivityTick`,
  `Escape` (join roll), `Alert_InsufficientContainmentStrength.GetTargets`, `ITab_Entity.FillTab` (tooltip
  `HoldingPlatformEscapeMTBDays` + the sb text), `AnomalyUtility.FindEntityOnPlatform`.
- Also: `GetStudyKnowledgeAmountMultiplier` uses `StudyKnowledgeMultiplierFromContainmentStrengthCurve(strength -
  minimum)` ( (-0.001, 0.5) (0, 1) (100, 1.3) (200, 1.5) ); `SafelyContains(container, thing)` = strength >=
  minimum (only drives warnings/alerts, never blocks).

`Escape(bool initiator)`: `HeldPlatform.EjectContents()`; `pawn.health.overrideDeathOnDownedChance = 0`;
`isEscaping = true`; if `lookForTargetOnEscape && !Downed`: `mindState.enemyTarget =
AttackTargetFinder.BestAttackTarget(...)`; CompRevenant -> state Escape; invisibility comp ->
`BecomeVisible(true)`; then every OTHER occupied platform in `room.ContainedAndAdjacentThings`: if that entity's own
`InitiateEscapeMtbDays > 0` and `Rand.Chance(JoinEscapeChanceFromEscapeIntervalCurve(mtb))` -> its `Escape(false)`;
the initiator sends letter `LetterLabelEscapingFromHoldingPlatform` / `LetterEscapingFromHoldingPlatform`
(ThreatBig) listing all escapees. `isEscaping` resets when `mindState.enemyTarget == null`. Also called by
`JobDriver_ReleaseEntity` and the dev gizmo. `Escape` is public: our code may call it directly for a hard failure.

### 4.7 Cleanest patch points

(a) **Restrict which holder takes which entity** - one helper `bool OSContain.CanHold(Thing holder, Thing entity)`
    wired into (all postfixes that AND the result; resolve nested types by name, the numeric suffixes can move
    between builds):
```csharp
// 1. targeter validator (gizmo, "choose holder...", transfer)
//    type: RimWorld.StudyUtility+<>c__DisplayClass0_0   method: <TargetHoldingPlatformForEntity>g__ValidateTarget|0
static void ValidateTarget_Post(LocalTargetInfo t, Thing ___entity, ref bool __result)
{ if (__result && t.HasThing && !OSContain.CanHold(t.Thing, ___entity)) __result = false; }

// 2. float menu auto-pick   type: RimWorld.FloatMenuOptionProvider_CaptureEntity+<>c__DisplayClass9_0
//    method: <GetOptionsFor>b__0(Building_HoldingPlatform x)   fields: context, clickedThing, holdComp, building
static void CaptureFilter_Post(Building_HoldingPlatform x, Thing ___clickedThing, ref bool __result)
{ if (__result && !OSContain.CanHold(x, ___clickedThing)) __result = false; }

// 3. transfer auto-pick     type: RimWorld.FloatMenuOptionProvider_TransferEntity+<>c__DisplayClass9_0
//    method: <GetOptionsFor>b__0(Thing b)                       fields: context, heldPawn, clickedThing
static void TransferFilter_Post(Thing b, Pawn ___heldPawn, ref bool __result)
{ if (__result && !OSContain.CanHold(b, ___heldPawn)) __result = false; }

// 4. carrying a pawn, right-click a holder
//    RimWorld.FloatMenuOptionProvider_CarryingPawn.CaptureEntity(Thing clickedThing, FloatMenuContext context,
//                                                                Pawn carriedPawn, out FloatMenuOption option)
static bool CarryCapture_Pre(Thing clickedThing, Pawn carriedPawn, ref FloatMenuOption option, ref bool __result)
{ if (OSContain.CanHold(clickedThing, carriedPawn)) return true; option = null; __result = false; return false; }

// 5. safety net: job fails instead of chaining   RimWorld.JobDriver_CarryToEntityHolder.<MakeNewToils>b__8_0()
static void CarryFail_Post(JobDriver_CarryToEntityHolder __instance, ref bool __result)
{ if (!__result) { Job j = __instance.job; if (!OSContain.CanHold(j.targetA.Thing, j.targetB.Thing)) __result = true; } }

// 5b. PREFERRED safety nets: public virtual methods with stable names, no compiler-generated identifiers.
//     Every route (gizmo + work giver, both float menus, the targeter) ends in one of these three job drivers.
//     Target indexes read from IL: CarryToEntityHolder A = holder, B = takee;
//     CarryToEntityHolderAlreadyHolding: takee = B (holder = A); TransferBetweenEntityHolders A = source holder,
//     B = destination holder, C = takee.
//     bool JobDriver_CarryToEntityHolder.TryMakePreToilReservations(bool errorOnFailed)
static bool CarryReserve_Pre(JobDriver_CarryToEntityHolder __instance, ref bool __result)
{ Job j = __instance.job;
  if (OSContain.CanHold(j.targetA.Thing, j.targetB.Thing)) return true;
  __result = false; return false; }                       // job never starts; nothing is reserved
//     same prefix on JobDriver_CarryToEntityHolderAlreadyHolding (A, B) and
//     JobDriver_TransferBetweenEntityHolders (holder = targetB, takee = targetC).
//     bool WorkGiver_TakeEntityToHoldingPlatform.HasJobOnThing(Pawn pawn, Thing t, bool forced)  (gizmo route)
static void TakeWork_Post(Thing t, ref bool __result)
{ if (!__result) return;
  CompHoldingPlatformTarget c = t.TryGetComp<CompHoldingPlatformTarget>();
  if (c != null && c.targetHolder != null && !OSContain.CanHold(c.targetHolder, t)) __result = false; }
```
    With 5b in place, patches 1-4 are only UI polish (they stop a wrong holder from being offered or highlighted);
    ship 5b first, and add 1-3 behind a try/catch so a renamed closure can never break loading.
    Locating a nested method without relying on the exact suffix (C# 5):
```csharp
static MethodInfo FindNested(Type outer, string nameContains)
{
    foreach (Type nt in outer.GetNestedTypes(BindingFlags.NonPublic | BindingFlags.Public))
        foreach (MethodInfo m in nt.GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly))
            if (m.Name.Contains(nameContains)) return m;
    return null;
}
// FindNested(typeof(StudyUtility), "ValidateTarget"); for the b__0 closures match on the declaring type name
// containing "DisplayClass" and the parameter type (Building_HoldingPlatform / Thing) plus return type bool.
```
    `HoldingPlatformAvailableOnCurrentMap()` (enables the gizmo) is not entity-aware; leave it.
    A no-Harmony fallback that always works: do not block at all, treat "wrong kind of holder" as a failed
    containment condition in (c) (strength reads as below minimum, escape within hours). Recommended: do both.

(b) **Our own containment-strength sources / penalties**
  - On OUR holder: a plain ThingComp, no Harmony. `ThingComp` virtuals called by `StatWorker.GetValueUnfinalized`
    and the explanation: `float GetStatOffset(StatDef stat)`, `float GetStatFactor(StatDef stat)`,
    `void GetStatsExplanation(StatDef stat, StringBuilder sb, string whitespace = "")`. They feed the BASE part
    (added to, not multiplied by, the room sum). The holder knows its `HeldPawn`, so the offset can be per entity
    ("+40 while every adjacent cell is deep water", "-60 for a creature that needs darkness in a lit vault").
    Remember the 15-tick stat cache in `CompEntityHolder.ContainmentStrength`.
  - On ANY holder (vanilla platforms holding our entities) or for a multiplicative effect on the whole value: a
    `StatPart` appended to the stat at startup (no XML patch conflicts):
```csharp
public class StatPart_OSContainment : StatPart
{
    public override void TransformValue(StatRequest req, ref float val)
    {
        if (!req.HasThing) return;
        Building_HoldingPlatform p = req.Thing as Building_HoldingPlatform;
        if (p == null || p.HeldPawn == null) return;
        val += OSContain.StrengthOffset(p, p.HeldPawn);          // may be negative; stat minValue is 0
    }
    public override string ExplanationPart(StatRequest req) { /* return null when nothing applies */ return null; }
}
// [StaticConstructorOnStartup] or after defs are loaded:
StatDef sd = DefDatabase<StatDef>.GetNamedSilentFail("ContainmentStrength");
if (sd != null) { if (sd.parts == null) sd.parts = new List<StatPart>();
                  StatPart_OSContainment sp = new StatPart_OSContainment(); sp.parentStat = sd; sd.parts.Add(sp); }
```
    (`StatPart` has public fields `float priority`, `StatDef parentStat`; abstract `TransformValue(StatRequest req,
    ref float val)` and `ExplanationPart(StatRequest req)`.) Alternative: Harmony postfix on
    `RimWorld.StatWorker_ContainmentStrength.GetValueUnfinalized(StatRequest req, bool applyPostProcess)`
    (`ref float __result`) + `GetExplanationUnfinalized(StatRequest req, ToStringNumberSense numberSense)`.
  - Per-entity REQUIREMENT instead of holder strength: same StatPart idea on `MinimumContainmentStrength`
    (request thing = the entity pawn).
  - Terrain: any TerrainDef may add `<ContainmentStrength>n</ContainmentStrength>` in statBases (counts as room
    floor average, indoor rooms only).

(c) **Custom containment conditions whose failure raises escape chance** - one Harmony postfix:
```csharp
// Verse.ContainmentUtility.InitiateEscapeMtbDays(Pawn pawn, StringBuilder sb)   (static, returns float days)
static void EscapeMtb_Post(Pawn pawn, StringBuilder sb, ref float __result)
{
    if (__result <= 0f) return;                         // -1 = cannot escape: leave alone
    CompOSContainmentNeeds c = pawn.TryGetComp<CompOSContainmentNeeds>();
    if (c == null) return;
    float f = c.EscapeIntervalFactor(sb);               // 1 = all conditions met; 0.05 = like "below minimum"
    __result *= f;                                      // each failed condition appends "  - Not submerged: x25%" to sb
}
```
    This single point feeds the 2500-tick escape roll, the join-escape chance, the red alert and the ITab_Entity
    tooltip (which prints `sb`). The condition state lives in a ThingComp on the ENTITY (it ticks while held:
    `CompTick` runs under `SpawnedOrAnyParentSpawned`), which reads its `CompHoldingPlatformTarget.HeldPlatform`
    (position, map, room, `map.glowGrid.GroundGlowAt`, terrain, temperature, nearby pawns/noise, last-fed tick).
    For a guaranteed breakout call `comp.Escape(true)` ourselves. Entities with `baseEscapeIntervalMtbDays <= 0`
    never reach the multiplication (sphere-style objects): give them a positive base or use CompActivity instead.
    Surfacing the rules to the player (verified, see 4.1): the platform shows NOTHING from our entity comp, so add
    all three of:
```csharp
// string Building_HoldingPlatform.GetInspectString()          (public virtual)
static void PlatformInspect_Post(Building_HoldingPlatform __instance, ref string __result)
{ Pawn p = __instance.HeldPawn; if (p == null) return;
  CompOSContainmentNeeds c = p.TryGetComp<CompOSContainmentNeeds>(); if (c == null) return;
  string s = c.RulesInspectString();                       // "Submerged: yes\nDarkness: NO (x25% escape interval)"
  if (!s.NullOrEmpty()) __result = __result.NullOrEmpty() ? s : __result + "\n" + s; }

// IEnumerable<Gizmo> Building_HoldingPlatform.GetGizmos()     (public virtual iterator: wrap the result)
static IEnumerable<Gizmo> PlatformGizmos_Post(IEnumerable<Gizmo> __result, Building_HoldingPlatform __instance)
{ foreach (Gizmo g in __result) yield return g;
  Pawn p = __instance.HeldPawn; if (p == null) yield break;
  CompOSContainmentNeeds c = p.TryGetComp<CompOSContainmentNeeds>(); if (c == null) yield break;
  foreach (Gizmo g2 in c.RuleGizmos()) yield return g2; }

// A new alert needs no registration: AlertsReadout's constructor instantiates typeof(Alert).AllLeafSubclasses().
public class Alert_OSContainmentRuleBroken : Alert_Critical
{ public override string GetLabel() { return "OS_AlertRuleBroken".Translate(); }
  public override TaggedString GetExplanation() { return OSContain.BrokenRulesText(); }
  public override AlertReport GetReport()
  { if (!ModsConfig.AnomalyActive) return false;
    return AlertReport.CulpritsAre(OSContain.HoldersWithBrokenRules()); } }   // List<Thing>; empty list = off
```
    (`AlertReport.CulpritsAre(List<Thing>)` is the stock helper; vanilla's own
    `Alert_InsufficientContainmentStrength : Alert_Critical` keeps firing from the same patched MTB, because it
    calls `InitiateEscapeMtbDays`.) A holder of OUR class can skip the two postfixes and override
    `GetInspectString` / `GetGizmos` directly. `ITab_Entity.FillTab` already prints the `sb` text of
    `InitiateEscapeMtbDays` in its escape tooltip, so lines appended there are visible with no extra work.

### 4.8 Containment methods besides the vault: what the code can carry

The user asked for "different methods of containment besides just the vault". `horror-research.md` 3.5 lists 20
METHODS as fiction; this section says which vanilla mechanism or patch each one stands on. Every Anomaly class,
field, method and constant named here was read from IL or XML in this pass. Not re-read (ordinary stock helpers):
`Pawn.CurJobDef`, `Pawn_HealthTracker.AddHediff`, `MapPawns.FreeColonistsSpawned`, `GenSight.LineOfSight`,
`Thing.TakeDamage` usage in the sketches; Open Seas' own sea-state API is in openseas-map.md.

#### 4.8.1 The eight mechanism families

**A. Other holder buildings.** Any number of ThingDefs with `thingClass` Building_HoldingPlatform (or our subclass)
and `CompProperties_EntityHolderPlatform`. They differ by: where they may be built (PlaceWorker, affordance),
`statBases ContainmentStrength` (works with no room), `containmentFactor` (multiplies only the ROOM sum),
`linkableFacilities`, size, restraint art, and their own ordinary comps (`CompProperties_Refuelable`,
`CompProperties_Power`, `CompProperties_Glower`, ...). Class checks in vanilla are `isinst
Building_HoldingPlatform` and `ListerBuildings.AllBuildingsColonistOfClass<T>` (an `isinst T` loop): subclasses
pass everywhere. Room reminder (4.5): a holder whose room is psychologically outdoors or touches the map edge gets
ZERO from walls/doors/light/floor; open-water and shoreline holders live on base stat + comp/facility offsets.
Access reminder: hauling needs `CanReserveAndReach(holder, PathEndMode.Touch)`, study and suppression need
`SocialInteractionUtility.TryGetAdjacentInteractionCell`, so every holder needs one standable, reachable neighbour
cell (dock, bridge, or swimmable water with RimWorld: Waves).

**B. Facilities.** A building with `CompProperties_Facility { statOffsets: ContainmentStrength n }`. Fields:
`maxSimultaneous` (1), `maxDistance`, `minDistance`, `mustBePlacedAdjacent`, `mustBePlacedFacingThingLinear`
(inhibitor beam logic, `ContainmentUtility.IsLinearBuildingBlocked`), `requiresLOS`, `showMaxSimultaneous`.
- Linking is declared ONLY on the holder: `CompProperties_Facility.ResolveReferences` fills `linkableBuildings`
  by scanning every ThingDef's `CompProperties_AffectedByFacilities.linkableFacilities`. To let a new facility
  serve vanilla platforms too, patch the abstract base:
  `Defs/ThingDef[@Name="HoldingPlatformBase"]/comps/li[@Class="CompProperties_AffectedByFacilities"]/linkableFacilities`
  (PatchOperationAdd `<value><li>OS_SaltWard</li></value>`).
- `CompAffectedByFacilities.GetStatOffset` sums `CompFacility.StatOffsets` of linked facilities for which
  `IsFacilityActive` = `CompFacility.CanBeActive`. Stock `CanBeActive` = `CompPowerTrader == null || PowerOn`: a
  powered facility loses its offset in a blackout with NO code of ours. Both are `virtual`:
  `public virtual bool CanBeActive { get; }` and `public virtual List<StatModifier> StatOffsets { get; }`.
  Subclass for "active only while fuelled / at high tide / while it is raining / while a pawn is ringing it".
- Negative offsets are legal (electroharvester -25): a facility can be a deliberate trade-off.

**C. The room and terrain terms** (4.5). Light (+10 x average ground glow, indoor only), wall HP curve, door HP / 5
(0 with any door held open), floor = average `TerrainDef.statBases ContainmentStrength` over unfilled room cells
(bioferrite plate = 15: `Anomaly/Defs/TerrainDefs/Terrain_Floors.xml`), -30 when not fully roofed, x0.9 per other
holder in or next to the room. A `StatPart` on `ContainmentStrength` (4.7 b) can cancel or invert any of them for
one entity, since it sees `holder.HeldPawn`.

**D. Escape-interval conditions.** The postfix on `ContainmentUtility.InitiateEscapeMtbDays` (4.7 c). This is the
general rule engine: any testable fact about the holder's surroundings becomes "x25 % escape interval".

**E. Activity = containment by attention.** `CompProperties_Activity` on the thing gives a 0..1 bar
(`ActivityGizmo`), `CompTick` adds `Worker.GetChangeRatePerDay(parent) / 60000` every tick; at 1.0
`EnterActiveState()` calls `IActivity.OnActivityActivated()` on every comp of the thing that implements
`RimWorld.IActivity`. Colonists push it down with the stock job: `WorkGiver_Warden_SuppressActivity` scans
ThingRequestGroup `Suppressable` (66; any def with CompActivity; for held pawns it resolves holder -> HeldPawn) and
gives `JobDefOf.ActivitySuppression` once `ActivityLevel >= suppressIfAbove` (player slider in the gizmo; a forced
order ignores it); the toil subtracts `StatDefOf.ActivitySuppressionRate / 2500` per tick (base 0.065 per hour,
raised by Intellectual and Social skill), trains Intellectual, succeeds when the level reaches 1 %, and once the
level is below `suppressIfAbove - 0.1` it lets other work interrupt (`CheckForJobOverride` every 4000 ticks). `ActivitySuppressionUtility.CanBeSuppressed(thing, considerMinActivity,
playerForced)`: false for a pawn that is Downed, for `Props.requiresHoldingPlatform` when not
`thing.IsOnHoldingPlatform`, while active, when any IActivity comp says `CanBeSuppressed() == false`, when
`!suppressionEnabled` (set true by `Notify_HeldOnPlatform`, or by the player's gizmo), and below 5 % activity.
- The rate is pluggable: subclass `ActivityWorker`, override `float GetChangeRatePerDay(ThingWithComps thing)`
  and `void GetSummary(ThingWithComps thing, StringBuilder sb)`. Stock `ActivityWorker` returns
  `changePerDayBase` while passive, 0 while active; `PawnActivityWorker` returns 0 when psychically suppressed and
  adds `changePerDayOutside` when `IsOutside()` and `changePerDayElectroharvester` when the platform has one.
  **A custom ActivityWorker is the cheapest "containment rule" for object anomalies**: rule kept = negative or
  zero rate, rule broken = fast rise, 100 % = it manifests.
- State handling: only two states (`ActivityState.Passive` 0 = `IsDormant`, `Active` 1). `SetActivity` enters
  active at >= 1 if every IActivity `CanActivate()`, and enters passive only when the level is set to <= 0. A stock
  thing never calms down by itself: the IActivity comp must call `EnterPassiveState()` (resets level to 0) when
  its own `ShouldGoPassive()` turns true, exactly as `CompNociosphere.CompTick` does.
- Breaking out of a holder on activation, vanilla pattern (`CompNociosphere.OnActivityActivated`): if
  `pawn.IsOnHoldingPlatform` then `((Building_HoldingPlatform)pawn.ParentHolder).innerContainer.TryDrop(pawn,
  pawn.Position, map, ThingPlaceMode.Direct, 1, out dropped)` and clear `targetHolder`. Ours can simply
  call `CompHoldingPlatformTarget.Escape(true)` to get the letter and the join-escape roll too.
- Study reward scales with danger: knowledge x `activityResearchFactorCurve(level)` (0.5 at 0 %, 2 at 99 %).
- GOTCHA: `CanBeCaptured` is true for any pawn that has CompActivity and is passive, downed or not, and
  `JobDriver_CarryToEntityHolder` FAILS for a pawn whose CompActivity is active. That is right for immobile
  spheres, wrong for a walking predator. Give CompActivity only to `doesntMove` things and to creatures that are
  meant to be picked up while docile; for a mobile hostile use family D with our own meter, or postfix
  `CompHoldingPlatformTarget.get_CanBeCaptured` to demand `Downed` for our defs.
- `CompProperties_Activity.requiresHoldingPlatform` exists in code but no vanilla XML sets it: **UNVERIFIED** in
  play, though the only reader is the `CanBeSuppressed` test above.

**F. Incapacity.** Read straight from `InitiateEscapeMtbDays` / `CanParticipateInEscape`:
- A Downed captive cannot escape at all ("EntityDowned: x0%").
- Escape interval x `1 / Clamp(Moving capacity, 0.01, 1)`: Moving 20 % = x5, Moving 5 % = x20. A hediff with
  `capMods Moving` that the holder (or a facility, or a "brine drip") keeps applied IS a containment device, and it
  shows up in the tooltip as `FactorForMovement` with no UI work. Keep Moving above 0: at 0 the pawn is downed, and a
  pawn of faction Entities that becomes downed rolls `overrideDeathOnDownedChance` / the threat curve (1.1).
- Captives heal (`WorkGiver_TendEntity` even tends them); the electroharvester is the vanilla example of hurting
  one on purpose (`Rand.MTBEventOccurs(2 days)`, 1~3 ElectricalBurn).
- Interval x `DaysInCaptivityEscapeFactorCurve` (15 d: 1, 60 d: 1.2, 120 d: 1.5, 240 d: 2): long captives calm
  down by themselves. `pawn.mindState.entityTicksInCaptivity` is a public int: an entity that must grow MORE
  restless with time gets a condition in D that reads it.

**G. No holder at all (in place).** `CompStudiable.EverStudiableCached` demands `ParentHolder is
Building_HoldingPlatform` only when `requiresHoldingPlatform` is true. With it false, a spawned thing (pawn, item
or building) is put in `StudyManager`'s cache by `CompStudiable.PostSpawnSetup` (`UpdateStudiableCache`, removed
again in `PostDeSpawn`) and `WorkGiver_StudyInteract` sends researchers to stand
next to it (needs `CanReserve` and an adjacent interaction cell; it does NOT test hostility, so only for things
that do not fight). Combine with E (bar + suppression in place) or with our own comp. Immobile pawn pattern:
`race.doesntMove true`, `MoveSpeed 0`, `alwaysAwake`, think tree `ThinkNode_ActivityModePassive ->
JobGiver_ActivityDormant` then `JobGiver_Idle` (copy `ThinkTreeDefs/Nociosphere.xml` / `FleshmassNucleus.xml`).
`CompProperties_CanBeDormant` (`startsDormant`, `wakeUpSignalTag`, `maxDistAwakenByOther`, `jobDormancy`,
`wakeUpDelayRange`, ...; `CompCanBeDormant.WakeUp()`, `.ToSleep()`, `.Awake`) is the other stock "it sleeps until
disturbed" switch (metalhorror uses it).

**H. Item and person forms.**
- Item that becomes a pawn on the platform: `CompProperties_HoldingPlatformTarget.heldPawnKind` (revenant spine).
  A plain item or building can NOT occupy a platform: `HeldPawn` = first `Pawn` in `innerContainer`, `Occupied` =
  `HeldPawn != null`, and `CompEntityHolder.HeldPawn/Available` drive every check.
- Item studied where it lies: golden cube pattern (2); add E for a rule.
- Humanlike held as a PRISONER instead of on a platform: `CompProperties_Studiable.requiresImprisonment true` +
  `PawnKindDef.studiableAsPrisoner true` (or an inhumanized pawn): `EverStudiableCached` then demands
  `IsPrisonerOfColony`, `CurrentlyStudiable` demands awake, not downed, and prisoner interaction mode
  `PrisonerInteractionModeDefOf.Study` enabled. Only for `Humanlike` races, which are otherwise outside this
  brief (not `IsAnomalyEntity`); **UNVERIFIED** end to end.

#### 4.8.2 The 20 methods of horror-research.md 3.5, mapped

Ease: E = XML + the shared rule engine (one comp, one postfix, already needed for the vault); M = one small extra
class; H = bespoke system.

| # | Method | Carried by | Exact hooks | Ease |
|---|---|---|---|---|
| 1 | Waterlocked vault | A + D | holder def (4.1 skeleton), `PlaceWorker_OSOnWater`, `statBases ContainmentStrength`; holder comp `GetStatOffset` counts `GetTerrain(map).IsWater` cells around it; condition "holder cell is water" | E |
| 2 | Brine cistern | A + D | holder with `CompProperties_Refuelable` (salt item in `fuelFilter`; **`fuelConsumptionPerTickInRain`** is a stock field = "rain dilutes it", campfire uses 0.0006); condition `CompRefuelable.HasFuel`; optional roof test `holder.Position.Roofed(map)` | E |
| 3 | Drydock cradle | D | conditions: no `IsWater` terrain within radius r of the holder; `map.weatherManager.RainRate > 0` and `!Position.Roofed(map)` = breach; Open Seas tsunami/swell events call `Escape(true)` or set a "soaked" timestamp on the comp | E |
| 4 | Dark well | C + D | StatPart: subtract 2 x vanilla light term for this entity (recompute: sum `map.glowGrid.GroundGlowAt(c, false, false)` over `room.Cells` / `room.CellCount` x 10), or condition "glow at holder cells <= 0.1" (works outdoors, where vanilla light is 0) | E |
| 5 | Lamp ring / beacon | B or D | powered lamp facility (stock `CanBeActive` drops the offset when unpowered), or condition "glow >= 0.5 on every holder cell" | E |
| 6 | Bell frame / noise engine | E or B | E: CompActivity on the entity + stock suppression job relabelled as "ringing" (it is a warden job, scheduled automatically, with the player's threshold slider); B: powered noise facility, `CanBeActive` | E |
| 7 | Hush cell | D | condition counts awake non-downed humanlikes within r of the holder and powered buildings (`CompPowerTrader.PowerOn`) in the room / radius; to make stone walls hurt use a StatPart that subtracts the wall term (recompute average non-door edifice `HitPoints` on `room.BorderCellsCached` (public) through the curve (0,0) (1000,100) (10000,150); the static field `StatWorker_ContainmentStrength.WallContainmentStrengthFromHPCurve` exists but its visibility was not read, so copy the three points) | M |
| 8 | Tide gate / sluice | A/B + D | condition reads Open Seas sea state (openseas-map.md) or the terrain under the holder: `TerrainDef.IsRiver` / affordance `MovingFluid` = moving water; a pump = powered facility | E |
| 9 | Mooring and anchor | A + F | 1x1 or 3x3 holder on deep water (PlaceWorker), no room, `statBases ContainmentStrength` scaled by its own HP through a holder comp `GetStatFactor` (HitPoints / MaxHitPoints); our comp wears the chain down (`TakeDamage`), colonists repair it with the stock repair job; chain art = `tilingChainTexPath` | M |
| 10 | Cold hold | vanilla + D | `<getsColdContainmentBonus>true</getsColdContainmentBonus>` on the entity (max x1.5); strict version = condition `holder.AmbientTemperature < 0` | E |
| 11 | Feeding schedule | B + D | "trough" facility: `CompProperties_Refuelable` (fuelFilter = meat / fish / our bait item) + `CompFacility` subclass with `CanBeActive` = `HasFuel`; the refuel work is stock; condition "has an active linked trough" or simply the lost stat offset | M |
| 12 | Warden's vigil | E | CompActivity + suppression; the suppressor is findable as the pawn whose `CurJobDef == JobDefOf.ActivitySuppression` with `job.targetA.Thing == holder` (apply sanity drain there, see vae-insanity.md) | E |
| 13 | Company | C + D | condition: another OCCUPIED holder among `room.ContainedAndAdjacentThings` (the list vanilla scans, group EntityHolder), or within radius outdoors; StatPart adds back the x0.9 penalty for this entity | E |
| 14 | Reliquary | E + G | item/building anomaly with CompActivity and a custom ActivityWorker whose rate depends on where the thing is (`PositionHeld.GetTerrain(MapHeld).IsWater`, roofed, `ParentHolder` = our vessel building, stockpile, carried); 100 % = it manifests. No platform involved | M |
| 15 | Ignorance | D | condition factor falls as `CompStudiable.anomalyKnowledgeGained` / `studyInteractions` (public fields) rise; the player's counter-move is the stock containment mode `MaintainOnly` | E |
| 16 | Unfinishable task | D | a prop building near the holder must exist and stay unfinished/unrepaired (`HitPoints < MaxHitPoints`); stock colonists repair things in the home area, which is the breach the design wants | M |
| 17 | Hospitality | G/H | no holder: either the prisoner route (H) for a humanlike, or an in-place non-hostile pawn of a non-player faction with a rule comp. Faction/hostility handling for a "guest" entity is not covered by any stock entity | H |
| 18 | Freshwater moat | D | condition: ring test around the holder for fresh-water terrain (tags `WaterFreshShallow...` on WaterShallow / WaterMovingShallow; `IsOcean` false) | E |
| 19 | Proxy | H | entity stored inside a person. Stock precedents are bespoke (metalhorror implant hediff, devourer `IThingHolder` comp, revenant hypnosis). No study path unless the host is a studiable prisoner | H |
| 20 | Fixed pattern | C or D | our TerrainDef with `<statBases><ContainmentStrength>n</ContainmentStrength></statBases>` (counts in the stock floor average, indoor rooms only) or a condition "every cell within r has terrain X" / "a linked mirror facility exists" | E |

Plus the three stock methods designers already have: walls-doors-light room (vanilla platform), keeping the
captive hurt or hobbled (F), and execution/release (`EntityContainmentMode.Execute/Release`,
`canBeExecuted false` forbids the first).

Conflicts come for free: 4 vs 5 (light), 6 vs 7 (noise), 1/2 vs 3 (wet), 13 vs the stock x0.9 crowding penalty.

#### 4.8.3 Shared data model and skeletons

One rule engine serves every E/M row above. Data lives on the ENTITY def (rules) and on HOLDER defs (tags):

```xml
<!-- on the entity race ThingDef -->
<modExtensions>
  <li Class="OpenSeas.OSContainmentExtension">
    <holderTagsAny><li>OS_Wet</li></holderTagsAny>        <!-- empty = any holder, vanilla platforms included -->
    <forbidUntaggedHolders>false</forbidUntaggedHolders>  <!-- true = vanilla platform/spot refused (4.7 a) -->
    <rules>
      <li Class="OpenSeas.ContainmentRule_Submerged"><failFactor>0.05</failFactor></li>
      <li Class="OpenSeas.ContainmentRule_Darkness"><maxGlow>0.1</maxGlow><failFactor>0.25</failFactor>
          <strengthOffsetWhenMet>20</strengthOffsetWhenMet></li>
    </rules>
  </li>
</modExtensions>
<comps> ... <li Class="OpenSeas.CompProperties_OSContainmentNeeds" /> ... </comps>

<!-- on a holder ThingDef -->
<modExtensions><li Class="OpenSeas.OSHolderExtension"><tags><li>OS_Wet</li><li>OS_OpenWater</li></tags></li></modExtensions>
```

```csharp
public class OSHolderExtension : DefModExtension { public List<string> tags = new List<string>(); }
public class OSContainmentExtension : DefModExtension
{   public List<string> holderTagsAny = new List<string>();
    public bool forbidUntaggedHolders;
    public List<ContainmentRule> rules = new List<ContainmentRule>(); }

public abstract class ContainmentRule                      // instantiated by the XML loader through Class="..."
{   public float failFactor = 0.25f;                       // multiplies the escape interval while broken
    public float strengthOffsetWhenMet;                    // optional bonus through the StatPart
    public float strengthOffsetWhenBroken;                 // optional penalty (negative)
    public abstract string Label { get; }
    public abstract bool Met(Pawn entity, Building_HoldingPlatform holder); }

public class ContainmentRule_Submerged : ContainmentRule
{   public override string Label { get { return "OS_RuleSubmerged".Translate(); } }
    public override bool Met(Pawn entity, Building_HoldingPlatform holder)
    {   Map map = holder.Map; if (map == null) return true;
        foreach (IntVec3 c in holder.OccupiedRect())
            if (!c.InBounds(map) || !c.GetTerrain(map).IsWater) return false;
        return true; } }

public class ContainmentRule_Darkness : ContainmentRule
{   public float maxGlow = 0.1f;
    public override string Label { get { return "OS_RuleDarkness".Translate(); } }
    public override bool Met(Pawn entity, Building_HoldingPlatform holder)
    {   Map map = holder.Map; if (map == null) return true;
        foreach (IntVec3 c in holder.OccupiedRect())
            if (c.InBounds(map) && map.glowGrid.GroundGlowAt(c, false, false) > maxGlow) return false;
        return true; } }

public class CompProperties_OSContainmentNeeds : CompProperties
{   public CompProperties_OSContainmentNeeds() { compClass = typeof(CompOSContainmentNeeds); } }

public class CompOSContainmentNeeds : ThingComp            // sits on the entity pawn; ticks while held (4.1)
{   private int brokenMask;                                // cached every 250 ticks: bit i = rule i broken
    public bool AnyRuleBroken { get { return brokenMask != 0; } }
    public Building_HoldingPlatform Holder { get { return parent.ParentHolder as Building_HoldingPlatform; } }
    public OSContainmentExtension Ext { get { return parent.def.GetModExtension<OSContainmentExtension>(); } }
    public override void CompTick()
    {   if (!parent.IsHashIntervalTick(250)) return;
        Building_HoldingPlatform h = Holder; OSContainmentExtension e = Ext; brokenMask = 0;
        if (h == null || e == null) return;
        for (int i = 0; i < e.rules.Count; i++) if (!e.rules[i].Met((Pawn)parent, h)) brokenMask |= 1 << i; }
    public float EscapeIntervalFactor(StringBuilder sb)    // called by the InitiateEscapeMtbDays postfix (4.7 c)
    {   OSContainmentExtension e = Ext; if (e == null) return 1f; float f = 1f;
        for (int i = 0; i < e.rules.Count; i++)
        {   if ((brokenMask & (1 << i)) == 0) continue;
            f *= e.rules[i].failFactor;
            if (sb != null) { sb.AppendLineIfNotEmpty();
                sb.Append("  - " + e.rules[i].Label + ": x" + e.rules[i].failFactor.ToStringPercent()); } }
        return f; }
    public override void PostExposeData() { Scribe_Values.Look(ref brokenMask, "osBrokenMask", 0); } }
```
(The line format `"  - <label>: x<percent>"` is the one vanilla uses in that StringBuilder. `Thing.OccupiedRect()`
is the stock `GenAdj` extension; `GenString.AppendLineIfNotEmpty(StringBuilder)` is the helper vanilla calls there.)

Placement on water (needed by rows 1, 2, 8, 9, 18):
```csharp
public class PlaceWorker_OSOnWater : PlaceWorker
{   public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map,
                                                   Thing thingToIgnore = null, Thing thing = null)
    {   foreach (IntVec3 c in GenAdj.OccupiedRect(loc, rot, checkingDef.Size))
            if (!c.InBounds(map) || !c.GetTerrain(map).IsWater) return "OS_MustBeOnWater".Translate();
        return true; } }
```
(`Verse.PlaceWorker.AllowsPlacing` signature verified. `GenConstruct.CanBuildOnTerrain` passes when the def's
`terrainAffordanceNeeded` is null, and fails on any terrain lacking the needed affordance, so do not leave
`Medium` on a water holder. Whether a builder can REACH a frame on deep water depends on the swimming / bridge
mods: terrain brief.)

Alternative holder, example row 9 (mooring post in open water, no room, strength from itself):
```xml
<ThingDef ParentName="HoldingPlatformBase">
  <defName>OS_MooringPost</defName>
  <label>mooring post</label>
  <description>...</description>
  <thingClass>Building_HoldingPlatform</thingClass>        <!-- stock class is enough -->
  <size>(1, 1)</size>
  <passability>PassThroughOnly</passability>
  <terrainAffordanceNeeded IsNull="True" />
  <placeWorkers><li>OpenSeas.PlaceWorker_OSOnWater</li></placeWorkers>
  <minifiedDef IsNull="True" />
  <thingCategories Inherit="False" />
  <graphicData>
    <texPath>Things/Building/OS_Mooring/OS_MooringPost</texPath>
    <graphicClass>Graphic_Single</graphicClass>
    <drawSize>(1, 1)</drawSize>                            <!-- also the size of the "empty" overlay -->
  </graphicData>
  <statBases>
    <MaxHitPoints>800</MaxHitPoints>
    <WorkToBuild>6000</WorkToBuild>
    <Flammability>0</Flammability>
    <ContainmentStrength>70</ContainmentStrength>
  </statBases>
  <costList><Steel>120</Steel></costList>
  <researchPrerequisites><li>EntityContainment</li></researchPrerequisites>
  <comps Inherit="False">                                  <!-- drop the 3x3 attach points and facility list -->
    <li Class="CompProperties_EntityHolderPlatform">
      <containmentFactor>1</containmentFactor>
      <untetheredGraphicTexPath>Things/Building/OS_Mooring/OS_MooringPost_Empty</untetheredGraphicTexPath>
      <tilingChainTexPath>Things/Building/HoldingPlatform/HoldingPlatform_EntityChain_StrongOutline</tilingChainTexPath>
      <baseChainFastenerTexPath>Things/Building/HoldingPlatform/HoldingPlatform_ChainFastener</baseChainFastenerTexPath>
      <targetChainFastenerTexPath>Things/Building/HoldingPlatform/HoldingPlatform_ChainFastener_StrongOutline</targetChainFastenerTexPath>
      <entityLungeSoundHi>EntityChainHigh</entityLungeSoundHi>
      <entityLungeSoundLow>EntityChainLow</entityLungeSoundLow>
    </li>
    <li Class="CompProperties_AttachPoints">               <!-- omit this comp entirely for "no chains" -->
      <points>
        <li><offset>(-.4, 0, .4)</offset><type>PlatformRestraint0</type></li>
        <li><offset>(.4, 0, .4)</offset><type>PlatformRestraint1</type></li>
        <li><offset>(.4, 0, -.4)</offset><type>PlatformRestraint2</type></li>
        <li><offset>(-.4, 0, -.4)</offset><type>PlatformRestraint3</type></li>
      </points>
    </li>
    <li Class="CompProperties_AffectedByFacilities">
      <linkableFacilities><li>OS_SaltWard</li><li>ShardInhibitor</li></linkableFacilities>
    </li>
  </comps>
  <modExtensions><li Class="OpenSeas.OSHolderExtension"><tags><li>OS_Wet</li><li>OS_OpenWater</li></tags></li></modExtensions>
</ThingDef>
```
**RED-ERROR TRAP (verified in IL): every holder def MUST keep a `CompProperties_AffectedByFacilities`.**
`Building_HoldingPlatform.HasAttachedElectroharvester` and `HasAttachedBioferriteHarvester` call
`FacilitiesComp.LinkedFacilitiesListForReading` with no null check, and they are read from
`Building_HoldingPlatform.Tick` (every tick while occupied), `CompHoldingPlatformTarget.CompTick`,
`PawnActivityWorker.GetChangeRatePerDay` and `CompStudiable.AdjustedAnomalyKnowledge`. A holder without that comp
throws a NullReferenceException every tick the moment something is put on it. When using `<comps Inherit="False">`
re-add it with at least one facility, as below. (`CompAttachPoints` IS null-checked; it is optional.)

Notes: `HoldingPlatformBase` already carries `ITab_Entity`, `tickerType Normal`, `drawerType RealtimeOnly`,
`containedPawnsSelectable`, category and monolith gating; with `<comps Inherit="False">` the inherited
`CompProperties_MeditationFocus` goes too, so keep the inherited `MeditationFocusStrength` stat base harmless (it
is 0) or re-add the comp. `DefaultPointMapping` reads all four `PlatformRestraint0..3` points of the HOLDER: when
you keep `CompProperties_AttachPoints`, define all four. A 1x1 holder still draws the captive at its centre +
(0, 0, 0.15) at the creature's full draw size: fine for "chained in the open", wrong for a jar (override
`DynamicDrawPhaseAt` in a subclass to skip or shrink the pawn).

Fuelled holder, example row 2 (add to any holder's `<comps>`; `tickerType Normal` is inherited and required):
```xml
<li Class="CompProperties_Refuelable">
  <fuelConsumptionRate>1.0</fuelConsumptionRate>           <!-- units per day -->
  <fuelCapacity>20.0</fuelCapacity>
  <fuelConsumptionPerTickInRain>0.0006</fuelConsumptionPerTickInRain>  <!-- vanilla campfire value; needs no roof -->
  <fuelFilter><thingDefs><li>OS_BrineSalt</li></thingDefs></fuelFilter>
  <initialFuelPercent>0</initialFuelPercent>
  <showAllowAutoRefuelToggle>true</showAllowAutoRefuelToggle>
  <fuelLabel>Brine</fuelLabel>
  <fuelGizmoLabel>Brine</fuelGizmoLabel>
</li>
```
Rule: `holder.TryGetComp<CompRefuelable>() == null || comp.HasFuel`. (`fuelFilter` must name existing ThingDefs;
`CompProperties_Refuelable` also has `consumeFuelOnlyWhenUsed`, `autoRefuelPercent`, `drawOutOfFuelOverlay`,
`outOfFuelMessage`, `fuelIconPath`, `destroyOnNoFuel`.)

Facility, rows 5, 6, 8, 11, 20 (static version is pure XML, modelled on the vanilla ShardInhibitor):
```xml
<ThingDef ParentName="BuildingBase">
  <defName>OS_SaltWard</defName>
  <label>salt ward</label>
  <description>...</description>
  <tickerType>Normal</tickerType>
  <size>(1,1)</size>
  <graphicData><texPath>Things/Building/OS_SaltWard/OS_SaltWard</texPath><graphicClass>Graphic_Single</graphicClass>
    <drawSize>(1,1)</drawSize></graphicData>
  <altitudeLayer>Building</altitudeLayer>
  <passability>PassThroughOnly</passability>
  <rotatable>false</rotatable>
  <fillPercent>0.5</fillPercent>
  <pathCost>50</pathCost>
  <designationCategory>Anomaly</designationCategory>
  <minMonolithLevel>1</minMonolithLevel>
  <statBases><MaxHitPoints>100</MaxHitPoints><WorkToBuild>1000</WorkToBuild></statBases>
  <costList><Steel>15</Steel></costList>
  <researchPrerequisites><li>EntityContainment</li></researchPrerequisites>
  <placeWorkers><li>PlaceWorker_ShowFacilitiesConnections</li><li>PlaceWorker_ShowFacilitiesRange</li></placeWorkers>
  <drawPlaceWorkersWhileSelected>true</drawPlaceWorkersWhileSelected>
  <building><buildingTags><li>Anomaly</li></buildingTags></building>
  <comps>
    <li Class="CompProperties_Facility">                   <!-- add <compClass>OpenSeas.CompFacility_OSFuelled</compClass> for the dynamic version -->
      <maxSimultaneous>1</maxSimultaneous>
      <maxDistance>5.9</maxDistance>
      <requiresLOS>false</requiresLOS>
      <statOffsets><ContainmentStrength>20</ContainmentStrength></statOffsets>
    </li>
  </comps>
</ThingDef>
```
```csharp
public class CompFacility_OSFuelled : CompFacility         // "active only while fed / fuelled"
{   public override bool CanBeActive
    {   get { if (!base.CanBeActive) return false;         // keeps the stock power test
              CompRefuelable r = parent.TryGetComp<CompRefuelable>();
              return r == null || r.HasFuel; } } }
```
Our own holders list the facility in their `linkableFacilities`; vanilla platforms need the PatchOperationAdd from
4.8.1 B. A holder comp can ask "which of my facilities are live" with
`CompAffectedByFacilities.LinkedFacilitiesListForReading` + `IsFacilityActive(Thing facility)` (both public).

Vigil on a held, docile thing, rows 6 and 12 (entity `<comps>`, modelled on the nociosphere):
```xml
<li Class="CompProperties_Activity">
  <startingRange>0.1~0.3</startingRange>
  <changePerDayBase>0.25</changePerDayBase>                <!-- default 0.1; 0.25 = full in 4 days unattended -->
  <warning>0.7</warning>
  <workerClass>OpenSeas.ActivityWorker_OSVigil</workerClass>   <!-- or PawnActivityWorker -->
  <showLetterOnActivated>true</showLetterOnActivated>
  <letterDef>ThreatBig</letterDef>
  <letterTitle>...</letterTitle>
  <letterDesc>...</letterDesc>
</li>
<li><compClass>OpenSeas.CompOSVigilBreak</compClass></li>
```
```csharp
public class ActivityWorker_OSVigil : PawnActivityWorker
{   public override float GetChangeRatePerDay(ThingWithComps thing)
    {   float r = base.GetChangeRatePerDay(thing);         // 0 while active or psychically suppressed
        CompOSContainmentNeeds c = thing.TryGetComp<CompOSContainmentNeeds>();
        if (c != null && c.AnyRuleBroken) r *= 4f;         // broken rules make it restless
        return r; }
    public override void GetSummary(ThingWithComps thing, StringBuilder sb) { base.GetSummary(thing, sb); } }

public class CompOSVigilBreak : ThingComp, IActivity
{   public void OnActivityActivated()
    {   CompHoldingPlatformTarget t = parent.TryGetComp<CompHoldingPlatformTarget>();
        if (t != null && t.CurrentlyHeldOnPlatform) t.Escape(true); }
    public void OnPassive() { }
    public bool ShouldGoPassive() { return true; }
    public bool CanBeSuppressed() { return true; }
    public bool CanActivate() { return true; }
    public string ActivityTooltipExtra() { return null; }
    public override void CompTick()                        // vanilla never leaves the active state by itself
    {   if (!parent.IsHashIntervalTick(250)) return;
        CompActivity a = parent.TryGetComp<CompActivity>();
        if (a != null && a.IsActive) a.EnterPassiveState(); } }
```
(Remember the CanBeCaptured gotcha in 4.8.1 E before putting CompActivity on a creature that walks.)

Object anomaly with a rule, rows 14 and 16 (no platform; building or item, `tickerType Normal`, thingClass
`ThingWithComps` or a Building): `CompProperties_Activity` with `workerClass OpenSeas.ActivityWorker_OSRelic`
(plain `ActivityWorker` subclass: return a NEGATIVE rate while its rule holds so it calms, positive while broken),
`CompProperties_Studiable` WITHOUT `requiresHoldingPlatform` (+ `showToggleGizmo`, `knowledgeFactorOutdoors`),
`CompProperties_StudyUnlocks`, and one IActivity comp whose `OnActivityActivated()` does the manifestation (spawn
the pawn form, start a GameCondition, fire an incident) and which later calls `EnterPassiveState()`.
`canBeActivityDeactivated true` on the studiable + `CompActivity.Deactivate()` is the stock "solved for good" end
state (obelisks: study finished, then `CompObeliskDeactivationInteractor` spends `shardsRequired` Shards).

Hobbling, family F (a hediff the holder or a facility maintains on its captive):
```xml
<HediffDef>
  <defName>OS_BrineStupor</defName>
  <label>brine stupor</label>
  <description>...</description>
  <hediffClass>HediffWithComps</hediffClass>
  <isBad>false</isBad>
  <comps><li Class="HediffCompProperties_Disappears"><disappearsAfterTicks>2600~2600</disappearsAfterTicks>
         <showRemainingTime>false</showRemainingTime></li></comps>
  <stages><li><capMods><li><capacity>Moving</capacity><setMax>0.2</setMax></li></capMods></li></stages>
</HediffDef>
```
Re-apply every 2500 ticks from a holder comp while its fuel/power/rule holds
(`pawn.health.AddHediff(def)` or reset the existing one's `HediffComp_Disappears.ticksToDisappear`); the moment
upkeep stops, the stupor lapses and the vanilla formula does the rest (x5 interval at Moving 0.2 becomes x1).
`setMax` 0.2 keeps the pawn above the downed threshold. (`HediffCompProperties_Disappears` fields verified:
`IntRange disappearsAfterTicks`, `bool showRemainingTime`, `messageOnDisappear`, `leaveFreshWounds`, ...;
**UNVERIFIED**: the name of the runtime counter on `HediffComp_Disappears`, read it before writing the refresh.)

What stays hard, so designers do not promise it: rows 17 and 19; any containment of a NON-pawn on a platform; a
captive that is drawn inside a tank with custom masking (needs a `DynamicDrawPhaseAt` override plus our own
drawing); "must be watched / must never be watched" line-of-sight rules are only medium (a condition that scans
`map.mapPawns.FreeColonistsSpawned` with `GenSight.LineOfSight`), but cost performance if evaluated more often
than every 250 ticks.

---------------------------------------------------------------------------------------------------------------

## 5. Arrival

### 5.1 How the storyteller picks anomaly incidents

- `IncidentDef.minAnomalyThreatLevel` (int, default negative). `IncidentDef.IsAnomalyIncident` =
  `minAnomalyThreatLevel >= 0`. Abstract parent `AnomalyIncidentBase` just sets it to 0; `EntitySwarmBase` /
  `EntityAttackBase` add `targetTags Map_PlayerHome`, `category ThreatBig`, `pointsScaleable`.
- `StorytellerComp.UsableIncidentsInCategory(cat, parmsGetter)`: for categories with
  `IncidentCategoryDef.canUseAnomalyChance` (**ThreatSmall and ThreatBig only**) it rolls
  `Rand.Chance(Find.Storyteller.AnomalyIncidentChanceNow)`; on success ONLY anomaly incidents are candidates, else
  ONLY non-anomaly ones. Misc/Special categories ignore the split.
- `AnomalyIncidentChanceNow` = Clamp01(`GameComponent_Anomaly.AnomalyThreatFractionNow`): 0 if the playstyle has
  `enableAnomalyContent false`; else `difficulty.overrideAnomalyThreatsFraction` when the playstyle has
  `overrideThreatFraction` (Ambient Horror) and a value is set; else by `LevelDef`:
  `anomalyThreatsInactiveFraction x factor` (`useInactiveAnomalyThreatFraction`: levels Inactive, Disrupted),
  `anomalyThreatsActiveFraction x factor` (`useActiveAnomalyThreatFraction`), else `anomalyThreatFraction x factor`
  (`anomalyThreatFractionFactor` is 1.5 at Waking/VoidAwakened/Gleaming).
- `IncidentWorker.CanFireNow(parms)` (unless `parms.forced`): besides the usual checks (earliestDay, minPopulation,
  minThreatPoints, biomes, layers, FiredTooRecently...), **if Anomaly is active and the def is an anomaly incident
  and `Find.Anomaly.LevelDef.anomalyThreatTier < def.minAnomalyThreatLevel` and `Find.Anomaly.GenerateMonolith`
  -> false**. Tiers: Inactive 0, Stirring 1, Waking 2, VoidAwakened 2, Gleaming 2, Embraced 2, Disrupted 0. There
  is NO tier 3. Without a monolith (Ambient Horror) the tier check is skipped: everything can fire. Also false for
  every incident while `Find.Anomaly.VoidAwakeningActive()`.
- Playstyles (`AnomalyPlaystyleDef`: `displayThreatFractionSliders`, `overrideThreatFraction`,
  `displayStudyFactorSlider`, `generateMonolith`, `enableAnomalyContent`, `alwaysShowCodex`): `Standard`,
  `AmbientHorror` (no monolith, `overrideThreatFraction`, `alwaysShowCodex`), `Disabled` (`enableAnomalyContent
  false`). Access: `Find.Storyteller.difficulty.AnomalyPlaystyleDef`, `Find.Anomaly.GenerateMonolith`,
  `.AmbientHorrorMode`, `.AnomalyStudyEnabled` (content enabled and (level > 0 or no monolith)), `.Level`,
  `.HighestLevelReached`, `.LevelDef`. The storyteller's "Disabled" filter in `CanUseIncident` only removes defs
  whose `modContentPack` is the official Anomaly pack: OUR anomaly incidents are not filtered there, they are only
  starved because the anomaly roll has chance 0. Any trigger of our own (MapComponent) must check
  `enableAnomalyContent` itself.
- `MonolithLevelDef.incidentsOnReached` fires fixed incidents on level-up (Stirring: SightstealerArrival; Waking:
  PitGate; VoidAwakened: UnnaturalDarkness).
- Void provocation ritual (`PsychicRitualToil_VoidProvocation.ApplyOutcome`): walks EntityCategoryDefs in order;
  for the first category that has codex entries which are NOT discovered and have `provocationIncidents`, collects
  those incidents whose `Worker.CanFireNow(parms with bypassStorytellerSettings)` is true and queues a random one
  (fallback: any entry's provocation incidents). So `provocationIncidents` on our entries makes the ritual able to
  summon our anomalies, undiscovered Basic ones first. `CanFireNow` still applies the monolith-tier rule.

Tier mapping for our 21: Basic -> `minAnomalyThreatLevel 1` (vanilla Basic threats use 0 or 1), Advanced -> `2`,
Ultimate -> `2` plus our own gate in `CanFireNowSub` (for example `Find.Anomaly.Level >= 3` when
`GenerateMonolith`, or a discovered-entry count / earliestDay / minThreatPoints gate in Ambient Horror).

### 5.2 IncidentDef skeleton

```xml
<IncidentDef ParentName="AnomalyIncidentBase">
  <defName>OS_ExampleArrival</defName>
  <label>example arrival</label>
  <category>ThreatBig</category>               <!-- ThreatBig / ThreatSmall take part in the anomaly roll -->
  <targetTags><li>Map_PlayerHome</li></targetTags>
  <workerClass>OpenSeas.IncidentWorker_OSExample</workerClass>
  <baseChance>1</baseChance>                   <!-- vanilla anomaly threats: 0.2 .. 2.5 -->
  <minAnomalyThreatLevel>1</minAnomalyThreatLevel>
  <earliestDay>15</earliestDay>
  <minThreatPoints>300</minThreatPoints>
  <minRefireDays>30</minRefireDays>
  <pointsScaleable>true</pointsScaleable>
  <letterLabel>...</letterLabel>
  <letterText>...</letterText>
  <letterDef>ThreatBig</letterDef>
  <hidden>true</hidden>                        <!-- revenant / sightstealer: silent arrival, hidden tale -->
</IncidentDef>
```
Other usable IncidentDef fields: `minPopulation`, `maxThreatPoints`, `allowedBiomes`, `disallowedBiomes`,
`layerWhitelist/layerBlacklist` (PlanetLayerDef; EmergeFromWater blacklists `Orbit`), `tale`, `gameCondition` +
`durationDays` (weather-like anomalies: DeathPall, BloodRain use `IncidentWorker_DeathPall` etc.),
`questScriptDef` with `IncidentWorker_GiveQuest`, `letterTextPlural`, `requireColonistsPresent`.

### 5.3 Worker pattern so it "counts" as an anomaly threat

What vanilla does (IncidentWorker_Revenant / Nociosphere = single entity; DevourerAssault / DevourerWaterAssault =
group):
```csharp
public class IncidentWorker_OSExample : IncidentWorker
{
    protected override bool CanFireNowSub(IncidentParms parms)
    {
        Map map = (Map)parms.target;
        return OSSea.HasOpenWater(map);        // must be false when it cannot work: provocation and storyteller trust it
    }

    protected override bool TryExecuteWorker(IncidentParms parms)
    {
        Map map = (Map)parms.target;
        IntVec3 cell;
        if (!OSSea.TryFindWaterEntryCell(map, out cell)) return false;
        PawnKindDef kind = DefDatabase<PawnKindDef>.GetNamed("OS_Example");
        Pawn p = PawnGenerator.GeneratePawn(kind, Faction.OfEntities, map.Tile);   // (PawnKindDef, Faction, PlanetTile?)
        GenSpawn.Spawn(p, cell, map, WipeMode.Vanish);
        if (AnomalyIncidentUtility.IncidentShardChance(parms.points)) AnomalyIncidentUtility.PawnShardOnDeath(p);
        // optional: LordMaker.MakeNewLord(Faction.OfEntities, new LordJob_DevourerAssault(), map, new List<Pawn> { p });
        SendStandardLetter(def.letterLabel, def.letterText, def.letterDef, parms, p, new NamedArgument[0]);
        return true;
    }
}
```
- Vanilla single spawns use the full `new PawnGenerationRequest(kind, Faction.OfEntities,
  PawnGenerationContext.NonPlayer, map.Tile, ...)`; the 3-argument `GeneratePawn` overload exists and is enough.
- Groups: vanilla goes through `PawnGroupMakerUtility.GeneratePawns(IncidentParmsUtility.GetDefaultPawnGroupMakerParms(
  PawnGroupKindDefOf.Devourers, parms))` which needs a `pawnGroupMakers` entry in FactionDef `Entities`
  (`<li><kindDef>Devourers</kindDef><commonality>100</commonality><options><Devourer>1</Devourer></options></li>`).
  For ours either patch that list (PatchOperationAdd on `Defs/FactionDef[defName="Entities"]/pawnGroupMakers` + a
  new `PawnGroupKindDef` with `workerClass PawnGroupKindWorker_Normal`) or simply spend `parms.points` ourselves
  with `kind.combatPower` in a loop (simpler, no patch).
- `AnomalyIncidentUtility.IncidentShardChance(points)`: chance (0 pts 0.15, 500 0.3, 1000 0.5, 5000 0.8);
  `PawnShardOnDeath(pawn)` adds hediff `ShardHolder` (drops a Shard on death). This is the whole class.
- Water arrival exists in Core: `PawnsArrivalModeDefOf.EmergeFromWater`
  (`PawnsArrivalModeWorker_EmergeFromWater`). `TryResolveRaidSpawnCenter(parms)` needs a walkable cell whose
  terrain `IsRiver || IsOcean` and `map.reachability.CanReachColony(cell)`, then gathers walkable `IsWater` cells
  within 30 as `WaterBodyCells`; `Arrive(pawns, parms)` stuns each pawn briefly and queues two
  `SpawnRequest`s (small bodies in batches, bodies > 1.5 separately) on **`Find.CurrentMap.deferredSpawner`** (note:
  current map, not `parms.target`) with `SoundDefOf.EmergeFromWater`, `EffecterDefOf.PawnEmergeFromWater` /
  `PawnEmergeFromWaterLarge`, pre-effect `EffecterDefOf.WaterMist`, `lord = parms.lord`. `CanUseWith` requires a
  surface tile with rivers or `IsCoastal`. `IncidentWorker_DevourerWaterAssault` is the reference: sets
  `parms.faction`, `parms.raidArrivalMode = EmergeFromWater`, makes the lord FIRST and stores it in `parms.lord`,
  then `Arrive`. Reusable building blocks for our own emergence: `RimWorld.SpawnRequest(List<Thing> thingsToSpawn,
  List<IntVec3> spawnPositions, int batchSize, float intervalSeconds, Lord lord)` (+ fields `spawnSound`,
  `spawnEffect`, `preSpawnEffect`, `preSpawnEffecterOffsetTicks`, `initialDelay`) and
  `map.deferredSpawner.AddRequest(request, bool spawnFirstBatchImmediately)`.
- Firing an incident from our own code (sea events): `IncidentParms parms =
  StorytellerUtility.DefaultParmsNow(def.category, map); if (def.Worker.CanFireNow(parms)) def.Worker.TryExecute(parms);`
  `TryExecute` (not `TryExecuteWorker`) records the tale, calls `Find.Storyteller.RecordIncidentFired(def)` (which
  tracks the recent anomaly ratio) and discovers `def.codexEntry` (set from `linkedIncidents`).
- Object arrivals: obelisks fall as a skyfaller (`IncidentWorker_Obelisk.SpawnObeliskIncoming`), the cube as a
  meteorite (`IncidentWorker_MeteoriteImpact` subclass overriding `GenerateMeteorContents`), the nociosphere is
  spawned then `NociosphereUtility.SkipTo`. For the sea: spawn the thing on a water cell / wash it ashore with the
  existing Open Seas flotsam code.

### 5.4 Codex discovery

- `EntityCodexEntryDef.ResolveReferences` writes `ThingDef.entityCodexEntry` / `IncidentDef.codexEntry` from
  `linkedThings` / `linkedIncidents`.
- Automatic triggers, all via `AnomalyUtility.ShouldNotifyCodex(Thing thing, EntityDiscoveryType type, out
  List<EntityCodexEntryDef> entries)` then `Find.EntityCodex.SetDiscovered(entries, thing.def, thing)`:
  `Thing.SpawnSetup` (type Spawn), `Thing.Notify_Unfogged` (Unfog), `HediffComp_Invisibility.CompPostTick`
  (BecameVisible). ShouldNotifyCodex is false when Anomaly is off, the thing is spawned on a fogged cell, or it is a
  pawn that `InvisibilityUtility.IsHiddenFromPlayer`; type Unfog always passes; otherwise an entry must have
  `discoveryType == type` (during map generation only `startDiscovered` or `allowDiscoveryWhileMapGenerating`).
  So: `Spawn` (default) = discovered the moment it spawns in view; `BecameVisible` = only when an invisibility
  hediff reveals it; `Unfog` = when its cell is unfogged.
- Incidents: `IncidentWorker.TryExecute` -> `Find.EntityCodex.SetDiscovered(def.codexEntry)` (event anomalies).
- Manual (lurkers under water, "discovered when it first speaks"): give the entry
  `<discoveryType>BecameVisible</discoveryType>` so spawning does not reveal it and call
  `Find.EntityCodex.SetDiscovered(EntityCodexEntryDef entry, ThingDef discoveredDef = null, Thing discoveredThing =
  null)` ourselves. Queries: `Find.EntityCodex.Discovered(EntityCodexEntryDef)`, `.Discovered(ThingDef)`,
  `.Discovered(EntityCategoryDef)`, `.DiscoveredCount(EntityCategoryDef)`; `entry.Discovered`, `entry.Visible`.
- What SetDiscovered does: adds the ThingDef to `discoveredEntities`, un-hides entry and category, sends signal
  `"EntityDiscovered"`, and when playing with `AnomalyStudyEnabled`: message `MessageEntityDiscovered: <label>`;
  if the entry has `discoveredResearchProjects` a `LetterDefOf.EntityDiscovered` letter
  (`ChoiceLetter_EntityDiscovered`, delay 600 ticks) listing the unlocked projects; possibly the "monolith can be
  activated" letter. The list overload also calls `Find.HiddenItemsManager.SetDiscovered(def)` (un-hides
  `hiddenWhileUndiscovered` defs).
- Study letters: `CompStudyUnlocks.OnStudied` -> `RegisterStudyLevel` -> letter per note (1.2).
- Codex gizmo on things: `AnomalyUtility.OpenCodexGizmo(Thing)`; window `Dialog_EntityCodex(EntityCodexEntryDef
  selectedEntry)`.

---------------------------------------------------------------------------------------------------------------

## 6. Knowledge and research

- `KnowledgeCategoryDef` (fields `overflowCategory`, `color`, `texPath`): only **`Basic`** and **`Advanced`**
  (`Advanced.overflowCategory = Basic`). `KnowledgeCategoryDefOf` has only these two;
  `StudyUtility.IsAnomalyResearchCategory(def)` is literally `def == Basic || def == Advanced`. There is no
  "Ultimate" knowledge. Category icons: `UI/AnomalyResearchCategoryMarkers/AnomalyResearchCategory_Basic|Advanced`.
- A study session: `CompStudiable.Study(Pawn studier, float studyAmount, float anomalyKnowledgeAmount = 0)`:
  `studyAmount x difficulty.researchSpeedFactor x studier ResearchSpeed`; `anomalyKnowledgeGained +=
  anomalyKnowledgeAmount`; `Find.StudyManager.Study(...)`; if knowledge > 0:
  `Find.StudyManager.StudyAnomaly(parent, studier, amount, KnowledgeCategory)` -> floating text "+0.00",
  `Find.ResearchManager.ApplyKnowledge(category, amount)`, `thing.Notify_Studied`, signal `"ThingStudied"`.
  Studier gains 0.1 Intellectual xp per call. One session per `frequencyTicks` (`TicksTilNextStudy`,
  `lastStudiedTick`).
- Knowledge per session = `CompStudiable.AdjustedAnomalyKnowledge`: base `AnomalyKnowledge` (the current
  StudyNote's `studyKnowledgeAmount` if any, else props `anomalyKnowledge`, else race `anomalyKnowledge` (int) -
  CreepJoiner uses race-level `knowledgeCategory`/`anomalyKnowledge`; + `MutantDef.anomalyKnowledgeOffset`)
  x containment multiplier (4.6; 0.5x below minimum, up to 1.5x at +200) x 0.5 with an electroharvester attached
  x `CompActivity.ActivityResearchFactor` x `knowledgeFactorOutdoors` when outside x
  `difficulty.studyEfficiencyFactor`.
- `ResearchManager.ApplyKnowledge(category, amount)`: goes to the CURRENT project of that category
  (`GetProject(category)`); leftover (or no project) overflows into `category.overflowCategory`. One Basic and one
  Advanced project can be active at once (ResearchTabDef `Anomaly`, `minMonolithLevelVisible 1`).
- Research project skeleton (vanilla Anomaly projects have exactly these fields):
```xml
<ResearchProjectDef>
  <defName>OS_WaterlockedContainment</defName>
  <label>waterlocked containment</label>
  <description>...</description>
  <tab>Anomaly</tab>
  <prerequisites><li>EntityContainment</li></prerequisites>
  <knowledgeCost>15</knowledgeCost>             <!-- vanilla 5..20 for Basic -->
  <knowledgeCategory>Basic</knowledgeCategory>
  <researchViewX>2.00</researchViewX>
  <researchViewY>5.70</researchViewY>
  <generalRules><rulesStrings><li>subject->waterlocked containment</li>
     <li>subject_story->...</li><li>subject_gerund->...</li></rulesStrings></generalRules>
</ResearchProjectDef>
```
  Listing it in a codex entry's `discoveredResearchProjects` hides it until that entity is discovered. Research with
  a `knowledgeCategory` is also hidden while `HighestLevelReached < 1` in monolith games (`EntityCodex.Hidden`).
- Ultimate tier in vanilla: only VoidStructure and VoidNode; neither has CompStudiable (they are
  `CompInteractable` story objects). So vanilla has **no studiable Ultimate thing and no Ultimate knowledge**. For
  our seven Ultimate anomalies: category `Advanced` with large `anomalyKnowledge` (and/or `StudyNote.studyKnowledgeAmount`
  steps), or make some unstudiable on purpose. A third KnowledgeCategoryDef (`overflowCategory Advanced`) is
  mechanically supported by `ApplyKnowledge`/`anomalyKnowledge` dictionary, but the research UI
  (`MainTabWindow_Research.DrawProjectInfo` references `KnowledgeCategoryDefOf.Advanced`) and
  `Alert_NeedAnomalyProject` were only checked superficially: **UNVERIFIED**, not recommended.

---------------------------------------------------------------------------------------------------------------

## 7. Easy / hard summary for designers

Easy (XML + stock classes): a new hostile creature on an existing body with melee tools, Noctol/own think tree,
capturable, studiable, codex entry, storyteller incident, emerging from water; an object anomaly with study notes
and an activity bar; a new holder building with its own base containment strength; new facilities; research.

Medium (small C#): per-entity containment conditions (one postfix + one comp); holder restrictions (4-5 small
patches); stat parts; custom abilities used through `JobGiver_AIAbilityFight`; custom incident workers; manual
codex discovery; custom ActivityWorker / IActivity effects; taunting / sound comps.

Containment methods (4.8): 13 of the 20 designed methods are "E" once the shared rule engine exists (one
DefModExtension, one entity comp, the `InitiateEscapeMtbDays` postfix, one StatPart, three small UI hooks); pure
XML already covers extra holder buildings with their own base strength, restraint art and facility lists, powered
or static facilities, fuelled holders, the cold bonus, the vigil (CompActivity + stock suppression job) and
strength-giving floors. Five methods need one more small class each (hush cell, mooring wear, feeding trough,
reliquary, unfinishable prop). Two are bespoke and should be cut or simplified (hospitality, proxy). The one
crash trap: a holder def without `CompProperties_AffectedByFacilities`.

Hard (bespoke systems, re-implement rather than reuse): revenant-style stalk + hypnosis state machine;
devourer-style swallowing (IThingHolder comp + job + animation); metalhorror-style infection; anything that needs
a non-`Building_HoldingPlatform` holder; a third knowledge category; entities that are not pawns but must sit on a
platform (use the sphere "immobile pawn" or the spine "item that becomes a pawn" pattern instead).
