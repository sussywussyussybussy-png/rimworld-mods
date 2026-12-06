# Brief: Vanilla Anomaly Expanded - Insanity (VAE Insanity) for the aquatic anomalies

Scope: how the workshop mod 3342412435 stores, changes and reacts to SANITY, and how Open Seas can drive it
from XML and from C# 5 without a hard dependency.

Method: every statement below was read from the mod's XML (`1.6\Defs`, `1.6\Patches`, `Languages`) and from the
IL of `1.6\Assemblies\VAEInsanity.dll` (82,944 bytes, file date Nov 20) and, where the game is involved, from
the IL of the 1.7 `Assembly-CSharp.dll`. Anything not read from XML/IL is tagged **UNVERIFIED**.
Nothing was run in game.

Revision 2 (second pass): the core claims were re-read from IL independently (`GainSanity`, `PostProcess`,
`NeedInterval`, `set_CurLevel`, `Utils..cctor` with its generic arguments decoded, `SanityGainContinuously`,
the study / kill / use / interaction / observer patches, `StatPart_SanityNeedOffset`) and all held. Most of the
former UNVERIFIED items are now resolved against the 1.7 assembly (section 14). Section 13 was rebuilt around
the user's follow-up request, **"add different methods of containment besides just the vault"**: it now gives
the sanity lever for each of the 20 containment methods of `horror-research.md` section 3.5, with reusable
XML/C# building blocks (13.B to 13.E). The containment mechanics themselves (holders, strength, escape) are in
`anomaly-entities.md` section 4; this brief only covers what sanity can do for them.

---------------------------------------------------------------------------------------------------

## 0. The eleven things that matter most

1. Sanity is a vanilla-style **Need**: `NeedDef VAEI_Sanity`, class `VAEInsanity.Need_Sanity : Need`, range
   **0..1**, starts at 1.0. It is NOT a hediff, comp or game component.
2. Every humanlike **child or adult of any faction** has it (colonists, prisoners, slaves, guests, raiders).
   Babies, animals, entities, shamblers and ghouls do not.
3. The mod has **no "see an entity", "hurt by an entity" or "stand near a held entity" sanity loss at all**,
   and **no hallucinations**. Those are ours to build; the mod only gives us the meter and its consequences.
4. Cheapest correct way to drain/restore continuously: a **hediff stage `statOffsets` on the stat
   `VAEI_SanityGainPerDay`** (pure XML, `MayRequire`, no code, no log spam).
5. Cheapest correct way to hit once: reflection delegate to
   `VAEInsanity.Utils.SanityGain(Pawn pawn, float sanityGain, string reason)` (static, public).
   Negative = loss. Pass `reason = null` for a silent change.
6. **Do not use `Utils.SanityGainContinuously`**: it is broken (changes the tooltip record, not the level,
   on every call after the first with the same reason). See section 9.
7. Hitting 0 (only through `GainSanity`, not by setting `CurLevel`) starts the mental state `VAEI_Madness`
   for 1-3 days, which ends 66% inhumanized / 24% recovered / 10% sacrificial self-destruction.
8. Our entities are picked up **automatically** for study loss (-1% per anomaly-knowledge point) if their
   ThingDef has `CompStudiable` and an anomaly flesh type, or has `CompStudyUnlocks`. Kill rewards need XML.
9. Sanity regenerates mainly through **ordinary social chat** (+1% per chitchat received, +2% deep talk,
   +3% kind words). Passive regen only exists at >= 90%. Isolated pawns (a lone diver, a boat crew of one)
   do not recover. Our losses must be sized against that.
10. Everything can be made safe when the mod is missing with `MayRequire="VanillaExpanded.VAnomalyEInsanity"`
    on defs / list entries and `DefDatabase<T>.GetNamedSilentFail` + `AccessTools.TypeByName` in C#.
11. For the containment methods, sanity works in **both directions**: it is the *price* a method charges
    (a hediff on wardens, a named hit per offering, a ritual cost) and it can be an *input* to containment
    (a warden's or host's sanity scaling the escape interval through `Sanity.Level`). Section 13 maps this
    to every method. Nothing in VAE itself knows about holding platforms, containment strength or escapes.

---------------------------------------------------------------------------------------------------

## 1. Load facts (verified)

| Item | Value |
|---|---|
| Workshop folder | `D:\SteamLibrary\steamapps\workshop\content\294100\3342412435` |
| packageId | `VanillaExpanded.VAnomalyEInsanity` (use this in `MayRequire`, case-insensitive) |
| Mod name (for `PatchOperationFindMod`) | `Vanilla Anomaly Expanded - Insanity` (exact string match on name) |
| Folders loaded on 1.7 | `LoadFolders.xml`: `<v1.7>` -> `/` and `1.6` (so the **1.6** folder is what runs) |
| Assembly | `1.6\Assemblies\VAEInsanity.dll`, namespace `VAEInsanity`, compiled against Assembly-CSharp 1.6.9438 |
| Harmony id | `"VAEInsanityMod"`, `PatchAll()` inside the static constructor of `VAEInsanity.Utils` (`[StaticConstructorOnStartup]`) |
| Dependencies | Anomaly DLC, Harmony, Vanilla Expanded Framework |
| Active in the user's list | yes (`vanillaexpanded.vanomalyeinsanity`, line 508 of ModsConfig; `local.openseas` is line 1676, so we load after it) |
| Current session log | `Logs\Player.log` has no error/exception line mentioning VAEInsanity (it loads cleanly on the user's 1.7) |
| User's saved settings | `Config\Mod_3342412435_VAEInsanityMod.xml` exists; `selfHarmEnabled` is **True** for this user (default is False) |
| Companion mod | 3363760279 "Sanity Genes for VAE - Insanity" (`blackkanye.SanityGenes`) is also active |

---------------------------------------------------------------------------------------------------

## 2. How sanity is stored

```xml
<NeedDef>
  <defName>VAEI_Sanity</defName>
  <needClass>VAEInsanity.Need_Sanity</needClass>
  <minIntelligence>Humanlike</minIntelligence>
  <major>true</major>
  <baseLevel>1</baseLevel>
  <developmentalStageFilter>Child, Adult</developmentalStageFilter>
  <listPriority>10</listPriority>
</NeedDef>
```

`VAEInsanity.Need_Sanity : RimWorld.Need` (public class)

| Member | Notes |
|---|---|
| `public bool shouldBeVisible` | need bar hidden until the level first drops below 0.95; hidden again at 1.0 |
| `public List<SanityChangeRecord> records` | every named change, saved in the save file, **never trimmed** (tooltip shows the last 10, grouped) |
| `public HashSet<Pawn> killedShamblers` | each shambler rewards a pawn once |
| `public TraitDef rehumanizedTrait` | the scar trait given on rehumanization |
| `override bool ShowOnNeedList` | `=> shouldBeVisible` |
| `override float CurLevel { get; set; }` | setter: clamps 0..1 (base), fires the one-time "Sanity" letter below 0.95, and handles rehumanization at 1.0. **The setter does not start madness.** |
| `override void SetInitialLevel()` | 1.0, except `Rand.Range(0, 0.15)` for Horax-cult faction pawns, pawns with trait `VoidFascination` or `Occultist`, and pawns already `Inhumanized` |
| `public void GainSanity(float value, string reason, bool doMessage)` | THE entry point. See pipeline below |
| `public void AddEffect(ref float val, float effect, StringBuilder explanation, string message)` | used by the passive stat part |
| `override void NeedInterval()` | every 150 ticks: `gain = pawn.GetStatValue(VAEI_SanityGainPerDay) / 60000 * 150; if (gain != 0) GainSanity(gain, null, true)` |
| `public void Notify_LosingSanity()` | sets `shouldBeVisible`, sends letter `VAEI_Sanity` / `VAEI_SanityLetterDesc` (NegativeEvent) for player pawns |

### `GainSanity(value, reason, doMessage)` pipeline (IL-verified)

1. `value = PostProcess(value)`:
   - `value < 0` -> `value *= GetStatValue(VAEI_SanityLossMultiplier)`
   - `value > 0` -> `value *= GetStatValue(VAEI_SanityGainMultiplier)`
   - then always `value *= GetStatValue(VAEI_SanityMultiplier)`
   - then clamped so `CurLevel + value` stays in 0..1.
2. `old = CurLevel; CurLevel = CurLevel + value`.
3. If `reason != null`:
   - if `shouldBeVisible && PawnUtility.ShouldSendNotificationAbout(pawn) && doMessage`: a top-left message
     when the (post-multiplier) gain is `>= +0.05` (`VAEI_SanityGainMessage`) or the loss is `<= -0.02`
     (`VAEI_SanityLossMessage`: "{PAWN_nameDef} has lost sanity due to {0}. {PAWN_nameDef}'s sanity is now {1}").
     `{0}` is `reason.UncapitalizeFirst()`, so **reasons must be noun phrases** ("hearing the drowned choir").
   - a `SanityChangeRecord { ticksOccured, reason, effect }` is appended (tooltip line "{time} ago: {reason}: -2.00%").
4. If the pawn is **not** Inhumanized and `old > 0` and `CurLevel <= 0`:
   - Ideology active and the pawn's ideo has precept `Inhumanizing_Required` -> vanilla `HumanityBreak`;
   - otherwise `TryStartMentalState(VAEI_Madness, "VAEI_SanityLoss".Translate())`.

`reason == null` means: no message, no record, but multipliers and the madness check still apply.

### Who has the need, and when it is absent

Vanilla `Pawn_NeedsTracker.ShouldHaveNeed` (1.7 IL) with this NeedDef gives the need to every pawn with
Humanlike intelligence in the Child or Adult stage. The NeedDef sets no `colonistsOnly`, `neverOnPrisoner`,
`neverOnSlave`. It is **absent** when:

- not humanlike (animals, all entities, mechs), or a baby;
- a mutant whose `MutantDef.disableNeeds` is true and whose `needWhitelist` lacks it (shamblers: all needs
  off; ghouls: only Food whitelisted);
- any hediff stage / gene / trait / ideo lists it in `disablesNeeds` (VAE itself patches the VRE-Android gene
  `VREA_PsychologyDisabled` this way). **We can use this from XML** (section 6.F);
- the mod is not loaded (then the NeedDef does not exist).

There is **no global on/off setting**. Individual effects can be disabled in the mod settings.

---------------------------------------------------------------------------------------------------

## 3. Thresholds and what each band does (non-inhumanized pawn)

`s` = `CurLevel`. All read from IL constants and `Patches\Core.xml` / `Patches\Anomaly.xml`.

| Band | Mood thought `VAEI_SanityEffectWithoutInhumanized` | `MentalBreakThreshold` offset (`StatPart_Sanity`) | `EntityStudyRate` factor | Social twisting (initiator) | Other |
|---|---|---|---|---|---|
| `s > 0.75` | none | 0 | x1.0 | none | passive **+1%/day only while `s >= 0.9`** |
| `0.5 <= s <= 0.75` | stage 0 "sanity affected" -1 | +0.04 | x1.25 | Chitchat -> `DisturbingChat` 10%, KindWords -> `VAEI_TwistedWords` 25% | Insult weight x1.5, Slight x2; minor breaks `VAEI_VoidDrawing` and `VAEI_ViciousMockery` become possible (commonality 1) |
| `0.25 <= s < 0.5` | stage 1 "sanity degraded" -3 | +0.08 | x1.5 | Chitchat 25%, KindWords 50%, DeepTalk -> `VAEI_UnsettlingTalk` 50% | Insult x2, Slight x3; `VAEI_ViciousMockery` / `VAEI_Slander` appear as random interactions (weight 0.007 x negative-interaction factor at `s <= 0.5`); VoidDrawing commonality 1.5 at `s <= 0.5` |
| `0 < s < 0.25` | stage 2 "sanity crumbling" -5 | +0.15 | x1.75 | Chitchat 50%, KindWords 100%, DeepTalk 75% | Mockery-spree commonality 1.5 at `s <= 0.25`; passive **-1%/day while `s <= 0.1`** (death spiral) |
| `s == 0` | stage 3 "sanity lost" -10 while in Madness | +0.15 | x1.75 | - | `VAEI_Madness` starts (see below) |

Notes:
- `StatPart_Sanity` bands are `min <= s < max`, so at exactly 1.0 no band matches (factor 1, offset 0).
- Reading an Anomaly tome (`ReadingOutcomeDoerGainAnomalyResearch`) yields extra knowledge per tick at low
  sanity (+2.8e-5 / +6e-5 / +9.2e-5 for the three lower bands).
- Twisted interactions hurt the **recipient**: `DisturbingChat` -2.5%, `VAEI_TwistedWords` -2.5%,
  `VAEI_UnsettlingTalk` -3%, `CreepyWords` -2.5%, `OccultTeaching` -0.5%. Madness spreads socially.

### At zero: `VAEI_Madness` (`MentalState_Madness : MentalState_WanderOwnRoom`)

- Lasts `IntRange(60000, 180000)` ticks (1-3 days). Wanders own room, rambles (`InhumanRambling`),
  every 4-8 h viciously mocks or slanders a random target (job start **pauses the game**:
  `Find.TickManager.CurTimeSpeed = Paused`), every 8-12 h self-harms if `selfHarmEnabled`.
- `PostEnd()` weighted outcome: **0.66** gains vanilla hediff `Inhumanized` (+ letter `VAEI_Inhumanized`);
  **0.24** recovers (`Catharsis` memory, sanity +10% "recovering from madness", letter `VAEI_Recovered`);
  **0.10** (only if `selfHarmEnabled` and Manipulation > 0) gains `Inhumanized` and enters `VAEI_Sacrificial`
  (self-harm every 300-500 ticks plus hediff `VAEI_SacrificialHediff`, lethal at severity 1, +6.5/day;
  ends on arrest or death; ThreatBig letter).

### Inhumanized pawns (mirror world)

- Adding vanilla hediff `Inhumanized` to a pawn that has the need auto-adds trait `VAEI_Inhumanized`
  (`VAEI_SanityGainPerDay -0.01`); `VoidTouched` hediff auto-adds trait `VAEI_VoidTouched`
  (`VAEI_SanityGainMultiplier x0.1`). Removing the hediff removes the trait.
- For them HIGH sanity is the problem: thought `VAEI_SanityEffectWithInhumanized` (-1 / -3 / -5 above
  0.25 / 0.5 / 0.75) and the reversed `MentalBreakThreshold` offsets (+0.04 / +0.08 / +0.15).
- Reaching **1.0** rehumanizes: `Inhumanized` hediff removed, memory `VAEI_Rehumanized` (+50 mood, 5 days),
  one random scar trait from `rehumanizationTraits` (`VAEI_Germaphobe`, `VAEI_Noncommittal`, `VAEI_Unstable`
  (label "impulsive"), `VAEI_Distractable`, `VAEI_MoodSwings`; each has `VAEI_SanityLossMultiplier +1`,
  i.e. double losses), letter `VAEI_Rehumanized`.
- Extreme break `VAEI_JoinCult` (pawn walks off the map and joins the Horax cult, may return in a cult raid)
  only for Inhumanized pawns in colonies of 12+ free colonists.

---------------------------------------------------------------------------------------------------

## 4. EVERY way sanity changes in the shipped mod

Complete list of the mod's Harmony patches and stat parts that touch sanity. "XML" = can we feed OUR defs
into it from XML.

| # | Trigger | Hook (class) | Who | Default | XML for our defs? |
|---|---|---|---|---|---|
| 1 | Study session on a thing | Postfix on 1.7 `CompStudiable.Study(Pawn studier, float studyAmount, float anomalyKnowledgeAmount)` (`CompStudiable_Study_Patch.Postfix(CompStudiable __instance, Pawn studier, float anomalyKnowledgeAmount)`), keyed on `__instance.parent.def` | studier | `anomalyKnowledgeAmount * effect.max`, effect = **-0.01**; record reason `VEAI_AnomalyStudy` = "studying {label}" | **Automatic**: at startup every non-corpse ThingDef with (`race != null` and `HasComp<CompStudiable>()` and `race.IsAnomalyEntity`) **or** `HasComp<CompStudyUnlocks>()` is added to `VAEInsanityModSettings.studyingEntities` at -0.01 (generic arguments decoded from the IL: `CompActivity` for suppression, `CompStudiable` and `CompStudyUnlocks` here). A building or item anomaly with only `CompStudiable` is NOT registered. No XML list exists to change the value (player can, in settings). |
| 2 | Suppressing activity | Postfix `JobDriver_ActivitySuppression.TrySuppress` adds a pre-tick action | suppressor | -0.01 **per day** of suppressing | **Automatic** for ThingDefs with `HasComp<CompActivity>()`. Uses the broken `SanityGainContinuously` (section 9): effectively ~0 |
| 3 | Killing a listed thing | Postfix `Pawn.Kill(DamageInfo? dinfo, Hediff exactCulprit)` (`Pawn_Kill_Patch`) | `dinfo.Instigator as Pawn` | + (Bulbfreak 0.01, Toughspike/Trispike 0.004, Fingerspike 0.002, Dreadmeld 0.05, Sightstealer 0.005, Revenant 0.03, Metalhorror 0.05, Noctol 0.03) | **Yes**: `killedThingsEffects` in a `SanityEffectsDef` (6.D). Keyed on the killed pawn's ThingDef (the race def). No kill credit without a `DamageInfo` instigator pawn. |
| 4 | Killing a shambler | same patch | killer, once per shambler | +0.01 | no (hard-coded) |
| 5 | Nociosphere killed | same patch | every spawned pawn of the killer's faction, all maps | +0.05 | no |
| 6 | Having a hediff | `StatPart_SanityNeedOffset` on stat `VAEI_SanityGainPerDay` | owner | per day: FleshmassLung/Stomach, FleshWhip, Tentacle -0.004; CubeInterest -0.005; CubeWithdrawal -0.01 | **Yes**: `hediffEffects` (6.D) or simply `statOffsets` on our hediff (6.A, preferred) |
| 7 | Passive low / high sanity | same stat part | all | `s <= 0.1`: -0.01/day; `s >= 0.9`: +0.01/day | no |
| 8 | Being a duplicate with a living duplicate, being haunted by an unnatural corpse, standing in the Labyrinth map, standing in unnatural darkness | same stat part | pawn | -0.01, -0.01, -0.01, **-0.12** per day | no (hard-coded checks) |
| 9 | Using a thing | Postfix `CompUsable.UsedBy(Pawn p)`; Postfix `Pawn.Notify_UsedVerb(Pawn pawn, Verb verb)` on `verb.EquipmentSource.def` | user | shard shock/insanity lance, biomutation lance -0.01; voidsight/metalblood/mind-numb serum -0.005 | **Yes**: `usedThingsEffects`. Warning: for an equipped weapon it fires on **every verb use (every shot/swing)** |
| 10 | Eating twisted meat | Postfix `Thing.IngestedCalculateAmounts` | eater | raw: `-(numTaken/80) * 0.01...` i.e. -0.01 per 80 units; as meal ingredient -0.01 | no (only `Meat_Twisted`) |
| 11 | Social interaction received | Pre/Postfix `Pawn_InteractionsTracker.TryInteractWith` | **recipient** | `interactionEffects` (always), plus `disturbingInitiatorEffects` if initiator `story.IsDisturbing` (trait Disturbing or hediff VoidTouched) else `nonDisturbingInitiatorEffects`: Chitchat +/-0.01, DeepTalk +/-0.02, KindWords +/-0.03, Nuzzle +/-0.02, RomanceAttempt +/-0.05, MarriageProposal +/-0.05, BabyPlay +/-0.04, Counsel_Success/Reassure +/-0.05 | **Yes**: the three interaction lists. Only real `TryInteractWith` calls count (needs an initiator with an interactions tracker = humanlike); `ImitateInteractionWithNoPawn` does not. The postfix ignores `__result`. |
| 12 | Psychic ritual completed | Prefix `LordToil_PsychicRitual.RitualCompleted` | invoker / target / **first** chanter | -0.005 .. -0.08 | **Yes**: `psychicRitualEffects` (`ritual` must be a `PsychicRitualDef_InvocationCircle`) |
| 13 | Ideology/Royalty ritual outcome | Postfix `RitualOutcomeEffectWorker_FromQuality.GetQuality` | all present | lerp(min,max, quality), 0..+0.05 | **Yes**: `ritualEffects` keyed by `RitualOutcomeEffectDef` |
| 14 | Party / marriage | Prefix `LordJob_Joinable_Party.ApplyOutcome`, `LordJob_Joinable_MarriageCeremony.WeddingSucceeded` | attendees | +0.02 / +0.05 | no |
| 15 | Meditating | Postfix `Pawn_PsychicEntropyTracker.Notify_Meditated` | meditator | +0.02/day (broken continuous: ~0) | no |
| 16 | Reading an anomaly tome | Postfix `ReadingOutcomeDoerGainAnomalyResearch.OnReadingTick` | reader | -0.035/day (broken continuous: ~0) | automatically applies to any book using that outcome doer |
| 17 | Observing a void drawing | `VoidDrawing : Filth, IObservedThoughtGiver` + Postfix on `PawnObserver` region processor (Filth group) | observer within 5 cells, LOS | -0.003 and memory `VAEI_VoidDrawings` | we can **spawn the filth** `VAEI_VoidDrawing` ourselves (C#) |
| 18 | Pit gate collapsing | Postfix `PitGate.BeginCollapsing` | all humanlikes on the map | +0.05 | no |
| 19 | Void closed (`VoidAwakeningUtility.DisruptTheLink`) | Postfix | whole faction | +1.0 | no |
| 20 | Recovering from Madness | `MentalState_Madness.PostEnd` | pawn | +0.10 | no |
| 21 | Hediff comp | `VAEInsanity.HediffComp_ReduceSanity` (`compClass` only, no props) | owner | -0.01 once per 60000 ticks (hash interval), reason key `VAEI_VoidWeapon` (**key is not defined anywhere** -> shows raw) | usable from XML, but 6.A is better. Vanilla Weapons Expanded uses it for its "void inscriptions" weapon trait |
| 22 | Dev tools | `[DebugAction("Pawns", "Sanity +10%")]`, `"Sanity -10%"` | clicked pawn | +/-0.10 | use these to test |

Not present anywhere in the mod (searched the full type list and every patch): seeing an entity, being
attacked/damaged by an entity, proximity to a held entity, containment breaches, incidents, a
DefModExtension, an aura comp, a sanity-restoring building or item, hallucinations.

Its only two items are restraints, not restoratives: `VAEI_Apparel_Gag` (Talking = 0, thought -5) and
`VAEI_Apparel_StraitJacket` (Manipulation = 0, MoveSpeed -1.0, thought -10; blocks Void-drawing and
self-harm). Both are ordinary tailor-bench apparel (research `ComplexClothing`).

---------------------------------------------------------------------------------------------------

## 5. The four stats (all `StatDef`, category `BasicsPawn`, style `PercentTwo`)

| defName | Default | Meaning |
|---|---|---|
| `VAEI_SanityGainPerDay` | 0 | added to the need every 150 ticks pro rata. Has `StatPart_SanityNeedOffset` (rows 6-8 above). Any `statOffsets` from hediffs, traits, genes, apparel (`equippedStatOffsets`) work. |
| `VAEI_SanityLossMultiplier` | 1 | multiplies every loss |
| `VAEI_SanityGainMultiplier` | 1 | multiplies every gain |
| `VAEI_SanityMultiplier` | 1 | multiplies both |

None has `minValue`/`maxValue`. Existing modifiers (so we know the scale): TooSmart loss -0.75; Nerves
iron-willed loss -0.5, steadfast -0.25, nervous gain -0.25, volatile gain -0.5; Neurotic loss +0.15, very
neurotic all +0.30; TorturedArtist loss +0.25; Psychopath all x0.5; `PsychiteTeaHigh` all x2; scar traits
loss +1; Sanity Genes mod: loss +/-0.25, +/-0.5.

Consequences:
- Offsets stack additively, so TooSmart + iron-willed = loss multiplier **-0.25**: losses become gains
  (existing quirk). For OUR protective gear/hediffs prefer **`statFactors`** on hediff stages (cannot flip
  the sign); apparel only has `equippedStatOffsets`, keep those small (e.g. -0.15).
- Passive effects that come from `StatPart_SanityNeedOffset` (rows 6-8, i.e. the `hediffEffects` list) are
  multiplied **twice** (once in `AddEffect`, once in `GainSanity`). `statOffsets` on the stat are multiplied
  once. Another reason to prefer 6.A.

---------------------------------------------------------------------------------------------------

## 6. XML recipes for OUR defs (all safe without the mod)

Verified loader behaviour (1.7 `LoadedModManager.ParseAndProcessXML`, `DirectXmlToObject.ListFromXml`,
`XmlInheritance.TryRegister`): a `MayRequire` attribute on a **Def node** is tested before the def type is
resolved, and on **any child of a list** (including stat-named entries of `statOffsets`, `<li Class=...>`
comps and stat parts, and def-reference `<li>`s) before the entry is parsed. Without `MayRequire`, an
unknown def type logs "Type X is not a Def type or could not be found".

### 6.A Continuous drain / restoration from a hediff (PREFERRED, pure XML)

```xml
<HediffDef>
  <defName>OS_AbyssalDread</defName>
  <label>abyssal dread</label>
  <description>Something below is paying attention.</description>
  <hediffClass>HediffWithComps</hediffClass>
  <isBad>true</isBad>
  <maxSeverity>1</maxSeverity>
  <stages>
    <li>
      <label>uneasy</label>
      <statOffsets>
        <VAEI_SanityGainPerDay MayRequire="VanillaExpanded.VAnomalyEInsanity">-0.03</VAEI_SanityGainPerDay>
      </statOffsets>
    </li>
    <li>
      <minSeverity>0.5</minSeverity>
      <label>unravelling</label>
      <statOffsets>
        <VAEI_SanityGainPerDay MayRequire="VanillaExpanded.VAnomalyEInsanity">-0.12</VAEI_SanityGainPerDay>
      </statOffsets>
      <statFactors>
        <VAEI_SanityGainMultiplier MayRequire="VanillaExpanded.VAnomalyEInsanity">0.5</VAEI_SanityGainMultiplier>
      </statFactors>
    </li>
  </stages>
</HediffDef>
```

`-0.12` = -12% per day for a baseline pawn (same as vanilla unnatural darkness). The value shows in the
need tooltip under "Passive effects" via the stat explanation, creates no records and no messages, and
starts Madness when it reaches 0. Our C# only has to add/remove the hediff or move its severity
(aura comp, proximity to a held anomaly, being in the water with it, a curse, a parasite...).
Positive values restore (a "warding lamp", a "salt circle", a calm-water shrine).

### 6.B Wards and vulnerabilities (gear, implants, genes, traits)

```xml
<!-- apparel / utility item -->
<equippedStatOffsets>
  <VAEI_SanityLossMultiplier MayRequire="VanillaExpanded.VAnomalyEInsanity">-0.15</VAEI_SanityLossMultiplier>
</equippedStatOffsets>

<!-- hediff stage (implant, blessing, drug high): factors cannot flip the sign -->
<statFactors>
  <VAEI_SanityLossMultiplier MayRequire="VanillaExpanded.VAnomalyEInsanity">0.6</VAEI_SanityLossMultiplier>
</statFactors>
```

### 6.C Our entity ThingDefs: study and suppression come for free

Requirements read from `VAEInsanity.Utils..cctor` and `RaceProperties.IsAnomalyEntity` (1.7):

- Study loss (-1% x anomaly knowledge gained per session, to the studier): the pawn ThingDef needs a comp
  whose class is or derives from `CompStudiable` (`ThingDef.HasComp<T>` uses `IsAssignableFrom`) **and**
  `race.FleshType` must be `EntityFlesh`, `EntityMechanical` or `Fleshbeast`; **or** the ThingDef (pawn,
  building or item) has a comp deriving from `CompStudyUnlocks`.
  If we invent a new FleshTypeDef for sea horrors, `IsAnomalyEntity` is false: give those defs a
  `CompStudyUnlocks`, or keep `EntityFlesh`.
- Suppression: a comp deriving from `CompActivity`.

To make a specific anomaly cost MORE to study, add our own extra hit in C# (section 8, `Sanity.Hit`) from
our study/observation code; do not edit `studyingEntities` (it is the player's setting).

### 6.D Our own `SanityEffectsDef` (kill rewards, hediffs, usable things, interactions, rituals)

The mod iterates `DefDatabase<SanityEffectsDef>.AllDefs`, and its XML comment says other mods may add
their own def or patch `VAEI_SanityEffects`. Every list is optional (null-checked in IL).

```xml
<Defs>
  <VAEInsanity.SanityEffectsDef MayRequire="VanillaExpanded.VAnomalyEInsanity">
    <defName>OS_SanityEffects</defName>

    <!-- colonist kills one of ours (needs DamageInfo.Instigator = that pawn). thing = the race ThingDef -->
    <killedThingsEffects>
      <li><thing>OS_Anomaly_BasicExample</thing><effect>0.01</effect></li>
      <li><thing>OS_Anomaly_UltimateExample</thing><effect>0.05~0.08</effect></li>
    </killedThingsEffects>

    <!-- per DAY while the pawn carries the hediff; tooltip label is "Anomalous body part (<hediff label>)" -->
    <hediffEffects>
      <li><hediff>OS_SaltLung</hediff><effect>-0.004</effect><description>Salt lung</description></li>
    </hediffEffects>

    <!-- CompUsable.UsedBy, and EVERY verb use of an equipped weapon of this def -->
    <usedThingsEffects>
      <li><thing>OS_ConchOfWhispers</thing><effect>-0.02</effect></li>
    </usedThingsEffects>

    <!-- recipient of this InteractionDef always gets it -->
    <interactionEffects>
      <li><interaction>OS_DrownedWhisper</interaction><effect>-0.03</effect></li>
    </interactionEffects>

    <!-- PsychicRitualDef_InvocationCircle only; floats, 0 = none -->
    <psychicRitualEffects>
      <li>
        <ritual>OS_CallTheTide</ritual>
        <invokerEffect>-0.03</invokerEffect>
        <chanterEffect>-0.005</chanterEffect>
        <targetEffect>-0.02</targetEffect>
      </li>
    </psychicRitualEffects>
  </VAEInsanity.SanityEffectsDef>
</Defs>
```

Field types: `effect` is a `FloatRange` (`-0.02` or `0.0~0.02`), `description` optional string (used as the
record reason for `Utils.SanityGain(Pawn, SanityEffect, string)` callers and in the settings list).
`thing`/`hediff`/`interaction`/`ritual` are def references (cross-ref errors if misspelled).

Caveat (IL: `FillEffects` only adds when `!dict.ContainsKey(key)`, and the dictionaries are saved in the
player's `Mod_3342412435_VAEInsanityMod.xml` with def keys): **XML values are first-run defaults.** Once the
player has saved VAE's settings with our def in the list, later edits to our XML numbers do not apply to
that player. Each entry shows up in VAE's settings window with an enable box and slider.

### 6.E Same thing as a patch (alternative to 6.D)

```xml
<Patch>
  <Operation Class="PatchOperationFindMod">
    <mods><li>Vanilla Anomaly Expanded - Insanity</li></mods>
    <match Class="PatchOperationAdd">
      <xpath>Defs/VAEInsanity.SanityEffectsDef[defName="VAEI_SanityEffects"]/killedThingsEffects</xpath>
      <value>
        <li><thing>OS_Anomaly_BasicExample</thing><effect>0.01</effect></li>
      </value>
    </match>
  </Operation>
</Patch>
```

Do NOT rely on `<Operation ... MayRequire="...">` at the top level of a patch file: 1.7
`ModContentPack.LoadPatches` hands every `Operation` node straight to `DirectXmlToObject.ObjectFromXml` with no
`MayRequire` test (IL-verified). `MayRequire` IS honoured on the `<li>` entries of a
`PatchOperationSequence.operations` list (they go through `ListFromXml`), but `PatchOperationFindMod` is the
clear, proven form. `PatchOperationFindMod.ApplyWorker` matches with `ModLister.HasActiveModWithName(name)`.

(Exactly what "Too Many Mods - Compats and Rebalances" does.) A third option is a conditional load folder:
`<li IfModActive="VanillaExpanded.VAnomalyEInsanity">Compat/VAEInsanity</li>` inside `<v1.7>` of our
`LoadFolders.xml` (pattern used by mod 3634874325).

### 6.F Removing the sanity need (thralls, the drowned, husks)

```xml
<stages>
  <li>
    <disablesNeeds>
      <li MayRequire="VanillaExpanded.VAnomalyEInsanity">VAEI_Sanity</li>
    </disablesNeeds>
  </li>
</stages>
```

Works on hediff stages, `GeneDef.disablesNeeds`, trait degree `disablesNeeds`. The need object is removed
and re-created at 1.0 later, so this also **wipes** the pawn's sanity history: use deliberately.

### 6.G Making any stat depend on sanity (`VAEInsanity.StatPart_Sanity`)

```xml
<StatDef>
  <defName>OS_AbyssAttunement</defName>
  ...
  <parts>
    <li Class="VAEInsanity.StatPart_Sanity" MayRequire="VanillaExpanded.VAnomalyEInsanity">
      <factors>
        <li><min>0.5</min><max>0.75</max><factor>1.25</factor></li>
        <li><min>0.0</min><max>0.5</max><factor>1.75</factor></li>
      </factors>
      <offsets>
        <li><min>0.0</min><max>0.25</max><offset>0.1</offset><inhumanized>false</inhumanized></li>
      </offsets>
    </li>
  </parts>
</StatDef>
```

`factors`: `SanityFactor {min, max, factor}`; `offsets`: `SanityOffset {min, max, offset, inhumanized}`
(an offset row only applies when the pawn's `VAEI_Inhumanized` trait state equals `inhumanized`).
Bands are `min <= s < max`.

### 6.H Horror thoughts that inhumanized pawns shrug off (vanilla Anomaly, no MayRequire needed)

```xml
<nullifyingHediffs><li>Inhumanized</li></nullifyingHediffs>
```

### 6.I Whole defs that only make sense with the mod

`<HediffDef MayRequire="VanillaExpanded.VAnomalyEInsanity"> ... </HediffDef>` (pattern used by Vanilla
Weapons Expanded for `VWE_VoidInscriptions`).

---------------------------------------------------------------------------------------------------

## 7. Public C# surface of `VAEInsanity` (exact signatures from IL)

```
static class VAEInsanity.Utils                         // [StaticConstructorOnStartup]; methods are extension methods
  public static bool TryGetSanity(this Pawn pawn, out Need_Sanity need)
  public static void SanityGain(this Pawn pawn, float sanityGain, string reason)          // -> need.GainSanity(sanityGain, reason, true)
  public static void SanityGain(this Pawn pawn, SanityEffect effect, string reason)       // random in effect.sanityValue; effect.description overrides reason
  public static void SanityGainContinuously(this Pawn pawn, float sanityGain, string reason)   // BROKEN, do not use
  public static bool Wears(this Pawn pawn, ThingDef thingDef)
  public static bool Wears(this Pawn pawn, ThingDef thingDef, out Apparel apparel)
  public static bool HasTrait(this Pawn pawn, TraitDef traitDef)
  public static bool CanCatch(this Pawn pawn, HediffDef hediffDef)
  public static bool TryGetEffect<T>(this Dictionary<T, SanityEffect> effectsDict, T key, out SanityEffect effect)
  private static void SanityPlus10(Pawn p) / SanityMinus10(Pawn p)                        // debug actions

class VAEInsanity.Need_Sanity : Need
  public void GainSanity(float value, string reason, bool doMessage)
  public void AddEffect(ref float val, float effect, StringBuilder explanation, string message)
  public void Notify_LosingSanity()
  public bool shouldBeVisible; public List<SanityChangeRecord> records;
  public HashSet<Pawn> killedShamblers; public TraitDef rehumanizedTrait;

class VAEInsanity.SanityEffect : IExposable
  public FloatRange sanityValue; public bool enabled (default true); public string description; public bool isSingleSlider;
  .ctor(), .ctor(float value), .ctor(FloatRange value)
  public bool TryGetEffect(out float effect)

class VAEInsanity.VAEInsanityModSettings : ModSettings   (all static)
  public static bool selfHarmEnabled;
  public static SanityEffect twistedMeatValue, marriageCeremonyValue, partyValue, killingShamblerValue,
      killingNociosphereValue, meditatingValue, readingTomeValue, observingVoidDrawings, pitGateCollapsing,
      voidClosing, recoveringFromMadness, highSanityValue, lowSanityValue, duplicateSanityEffect,
      unnaturalCorpseSanityEffect, labyrinthSanityEffect, unnaturalDarknessSanityEffect;
  public static Dictionary<ThingDef, SanityEffect> suppressingEntities, killingEntities, studyingEntities, usedThingsEffects;
  public static Dictionary<InteractionDef, SanityEffect> disturbingInitiatorEffects, interactionEffects, nonDisturbingInitiatorEffects;
  public static Dictionary<HediffDef, SanityEffect> hediffEffects;
  public static Dictionary<RitualOutcomeEffectDef, SanityEffect> ritualEffects;
  public static Dictionary<PsychicRitualDef_InvocationCircle, SanityEffect> invokerEffects, targetEffects, chanterEffects;

class VAEInsanity.InteractionWorker_VoidSelfHarm : InteractionWorker
  public static void DoSelfHarm(Pawn pawn)     // needs Manipulation; 1-5 hits of 1 Cut damage on outer limb parts; memory VAEI_VoidHarmed

class VAEInsanity.VoidDrawing : Filth, IObservedThoughtGiver
class VAEInsanity.MentalState_Madness : MentalState_WanderOwnRoom
class VAEInsanity.MentalState_Sacrificial / MentalState_VoidDrawing / MentalState_JoinCult : MentalState
class VAEInsanity.StatPart_Sanity : StatPart ; StatPart_SanityNeedOffset : StatPart
  public static bool StatPart_SanityNeedOffset.TryGetSanityValue(Pawn pawn, out float val, out StringBuilder explanation)
class VAEInsanity.HediffComp_ReduceSanity : HediffComp
class VAEInsanity.SanityEffectsDef : Def   (lists in 6.D + List<TraitDef> rehumanizationTraits)
static class VAEInsanity.DefsOf            ([DefOf]; the VAEI_* defs)
```

What needs NO reflection at all (plain def lookups against vanilla types):

- **Read sanity**: `pawn.needs.TryGetNeed(DefDatabase<NeedDef>.GetNamedSilentFail("VAEI_Sanity"))` then
  `.CurLevel` (0..1). `Pawn_NeedsTracker.TryGetNeed(NeedDef)` exists in 1.7.
- **Start its mental states**: `DefDatabase<MentalStateDef>.GetNamedSilentFail("VAEI_Madness" /
  "VAEI_VoidDrawing" / "VAEI_ViciousMockery" / "VAEI_Sacrificial" / "VAEI_JoinCult")` +
  `pawn.mindState.mentalStateHandler.TryStartMentalState(def, reason, true, false, false, null, false, false, false)`
  (1.7 signature, names verified: `bool TryStartMentalState(MentalStateDef stateDef, string reason, bool forced,
  bool forceWake, bool causedByMood, Pawn otherPawn, bool transitionSilently, bool causedByDamage,
  bool causedByPsycast)`; VAE itself passes `forced = false`).
- **Spawn a void drawing**: `FilthMaker.TryMakeFilth(cell, map, DefDatabase<ThingDef>.GetNamedSilentFail("VAEI_VoidDrawing"), 1, FilthSourceFlags.None, true)`
  (this exact overload `(IntVec3 c, Map map, ThingDef filthDef, int count, FilthSourceFlags additionalFlags,
  bool shouldPropagate)` exists in 1.7). **It returns false on water**: Core `WaterBase` terrain has
  `<filthAcceptanceMask><li>None</li></filthAcceptanceMask>`, so drawings need a floor, bridge, deck, sand or
  shore cell. The mod's own Void-drawing spree picks a standable cell next to the pawn with no building or item
  on it and does not test terrain, so a spree on open water simply produces nothing.
- **Is this pawn able to speak / hear** (hush cells, "never answer it" rules, gag checks):
  `pawn.health.capacities.CapableOf(PawnCapacityDefOf.Talking)` / `PawnCapacityDefOf.Hearing`. VAE's gag sets
  Talking to 0 through a `PawnCapacityUtility.CalculateCapacityLevel` postfix, so this vanilla test covers the gag
  with no reference to the mod.
- **Inhumanize / check**: vanilla `HediffDefOf.Inhumanized`, `AnomalyUtility.Inhumanized(pawn)`; VAE adds its
  trait by itself.
- **Give its thoughts/traits**: `DefDatabase<ThoughtDef>/<TraitDef>.GetNamedSilentFail("VAEI_...")`.

"Special effects" the mod can produce on demand: Madness (and through it inhumanization), Void-drawing
spree, Mockery spree, Sacrificial state, Join-cult walk-off, self-harm (`DoSelfHarm`), void-drawing filth.
There are **no hallucinations** in this mod; ours must be our own (keyed off `Sanity.Level`).

---------------------------------------------------------------------------------------------------

## 8. Soft-dependency wrapper (C# 5, Harmony `AccessTools`, same style as `Exhaustion.cs`)

```csharp
using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    /// <summary>Bridge to "Vanilla Anomaly Expanded - Insanity". Every call is a safe no-op without the mod.</summary>
    public static class Sanity
    {
        public const string PackageId = "VanillaExpanded.VAnomalyEInsanity";

        static bool inited, active;
        static NeedDef needDef;                              // VAEI_Sanity
        static Action<Pawn, float, string> gain;             // VAEInsanity.Utils.SanityGain(Pawn, float, string)
        static Action<Pawn> selfHarm;                        // VAEInsanity.InteractionWorker_VoidSelfHarm.DoSelfHarm(Pawn)
        static FieldInfo selfHarmEnabled;                    // VAEInsanity.VAEInsanityModSettings.selfHarmEnabled (static bool)
        static bool warned;

        /// <summary>Call lazily (first use in a running game), never before defs are loaded.</summary>
        static void Init()
        {
            if (inited) return;
            inited = true;
            try
            {
                if (!ModsConfig.IsActive(PackageId)) return;
                needDef = DefDatabase<NeedDef>.GetNamedSilentFail("VAEI_Sanity");
                Type utils = AccessTools.TypeByName("VAEInsanity.Utils");
                if (needDef == null || utils == null) return;
                MethodInfo m = AccessTools.Method(utils, "SanityGain", new[] { typeof(Pawn), typeof(float), typeof(string) });
                if (m == null) return;
                gain = (Action<Pawn, float, string>)Delegate.CreateDelegate(typeof(Action<Pawn, float, string>), m);
                Type harm = AccessTools.TypeByName("VAEInsanity.InteractionWorker_VoidSelfHarm");
                MethodInfo h = harm == null ? null : AccessTools.Method(harm, "DoSelfHarm", new[] { typeof(Pawn) });
                if (h != null) selfHarm = (Action<Pawn>)Delegate.CreateDelegate(typeof(Action<Pawn>), h);
                Type settings = AccessTools.TypeByName("VAEInsanity.VAEInsanityModSettings");
                if (settings != null) selfHarmEnabled = AccessTools.Field(settings, "selfHarmEnabled");
                active = true;
            }
            catch (Exception e)
            {
                active = false;
                Log.Warning("[Open Seas] VAE Insanity bridge disabled: " + e.Message);
            }
        }

        public static bool Active { get { Init(); return active; } }

        /// <summary>False when the mod is absent or this pawn has no sanity need (animal, baby, shambler...).</summary>
        public static bool TryGetLevel(Pawn p, out float level)
        {
            level = 1f;
            Init();
            if (!active || p == null || p.needs == null) return false;
            Need n = p.needs.TryGetNeed(needDef);
            if (n == null) return false;
            level = n.CurLevel;
            return true;
        }

        /// <summary>1 when unknown, so "the lower the worse" formulas stay neutral without the mod.</summary>
        public static float Level(Pawn p)
        {
            float l;
            return TryGetLevel(p, out l) ? l : 1f;
        }

        /// <summary>
        /// One discrete change. delta is a fraction of the bar (-0.03 = -3%); the mod applies the pawn's
        /// loss/gain multipliers and starts Madness at 0. reason: a noun phrase ("hearing the drowned choir");
        /// it is recorded in the need tooltip and, for |delta| >= 2% loss / 5% gain, shown as a message.
        /// reason == null: silent (no record, no message). Returns false if nothing was applied (use a fallback).
        /// </summary>
        public static bool Hit(Pawn p, float delta, string reason)
        {
            Init();
            if (!active || p == null || delta == 0f || p.needs == null || p.needs.TryGetNeed(needDef) == null) return false;
            try { gain(p, delta, reason); return true; }
            catch (Exception e)
            {
                if (!warned) { warned = true; Log.Warning("[Open Seas] VAE Insanity call failed: " + e); }
                return false;
            }
        }

        /// <summary>Silent trickle for periodic code (call every 250+ ticks with the pro-rated amount).</summary>
        public static bool Drip(Pawn p, float delta) { return Hit(p, delta, null); }

        /// <summary>perDay * ticks / 60000, for interval tickers.</summary>
        public static bool DripPerDay(Pawn p, float perDay, int ticksElapsed)
        {
            return Hit(p, perDay * ticksElapsed / 60000f, null);
        }

        public static bool SelfHarmAllowed
        {
            get
            {
                Init();
                if (!active || selfHarm == null || selfHarmEnabled == null) return false;
                try { return (bool)selfHarmEnabled.GetValue(null); } catch (Exception) { return false; }
            }
        }

        /// <summary>Respects the player's "self-harm content" switch in VAE's settings.</summary>
        public static bool TrySelfHarm(Pawn p)
        {
            if (p == null || !SelfHarmAllowed) return false;
            try { selfHarm(p); return true; } catch (Exception) { return false; }
        }

        /// <summary>defName: VAEI_Madness, VAEI_VoidDrawing, VAEI_ViciousMockery, VAEI_Sacrificial, VAEI_JoinCult.</summary>
        public static bool TryStartState(Pawn p, string defName, string reason)
        {
            if (p == null || p.mindState == null || p.InMentalState) return false;
            MentalStateDef d = DefDatabase<MentalStateDef>.GetNamedSilentFail(defName);
            if (d == null) return false;
            if (defName == "VAEI_Sacrificial" && !SelfHarmAllowed) return false;
            return p.mindState.mentalStateHandler.TryStartMentalState(d, reason, true, false, false, null, false, false, false);
        }

        public static bool TryMakeVoidDrawing(IntVec3 c, Map map)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail("VAEI_VoidDrawing");
            if (d == null || map == null || !c.InBounds(map)) return false;
            return FilthMaker.TryMakeFilth(c, map, d, 1, FilthSourceFlags.None, true);
        }
    }
}
```

Notes for the implementer:
- `Utils.SanityGain(Pawn, float, string)` is an exact match for `Action<Pawn, float, string>`; creating the
  delegate does not run `Utils`' static constructor, calling it does (it has already run at startup anyway).
- `Need_Sanity.GainSanity` cannot be bound as an open delegate over the base type `Need`; going through the
  static `Utils.SanityGain` avoids `MethodInfo.Invoke` completely.
- Named records are never trimmed and are written to the save. **Use a named `Hit` only for real events**
  (a scream, a glimpse, a breach, a taunt), never per tick. Use the 6.A hediff or `Drip` for anything periodic.
- Fallback when `Hit` returns false (mod absent or pawn without the need): our own memory thought and/or
  our own dread hediff, so the anomalies stay frightening without VAE.
- Alternative pattern seen in Altered Carbon (`VanillaAnomalyInsanityCompatibilityEntry`): a class that
  references `VAEInsanity.Need_Sanity` directly and is only touched when the mod is active. That needs
  `-r:VAEInsanity.dll` in `build.sh`; reflection is the safer choice for our C# 5 / `-nostdlib` build.
- Testing: dev mode, debug actions "Sanity +10%" / "Sanity -10%" (category Pawns).

---------------------------------------------------------------------------------------------------

## 9. Bugs and quirks in the shipped mod (IL-verified; design around them)

1. **`Utils.SanityGainContinuously` does not change the level after the first call.** IL: if the last record
   has the same reason it calls only `record.UpdateRecord(sanityGain)` (adds to the record's displayed effect,
   refreshes its tick) and returns; `GainSanity` is only reached when the last record's reason differs.
   So meditation (+2%/day), tome reading (-3.5%/day) and entity suppression (-1%/day) display accumulating
   numbers but move the bar by one tick's worth per streak. Never route our effects through it.
2. Records list grows without bound (one entry per named change), saved per pawn.
3. Passive `hediffEffects` are multiplied twice by the loss/gain multipliers.
4. Multiplier stats have no minimum: stacked offsets can go negative and invert losses into gains.
5. `Hediff_PostAdd_Patch`: when **any** hediff is added to a pawn whose `Need_Sanity.rehumanizedTrait` is
   set, that scar trait is removed (no def check). Our anomalies add many hediffs, so they will silently
   strip rehumanization scars. Harmless, but do not rely on those traits persisting.
6. Loss messages are sent with `MessageTypeDefOf.PositiveEvent`.
7. `VAEI_VoidWeapon` (reason of `HediffComp_ReduceSanity`) has no translation.
8. `MentalState_Madness.StartJob` pauses the game each time the mad pawn starts mocking/slandering.
9. `TryInteractWith` postfix applies interaction effects even when the interaction failed (`__result` unused).
10. `CurLevel` setter does not start Madness; only `GainSanity` does. Setting `CurLevel = 0` directly leaves a
    pawn at 0% without a break until the next loss... which cannot happen at 0 (the check needs `old > 0`).
    Always go through `GainSanity` / `Utils.SanityGain`.
11. `NeedInterval` ignores `IsFrozen`, and 1.7 `Pawn.TickInterval` calls `needs.NeedsTrackerTickInterval(delta)`
    for every non-dead pawn **even when `Suspended`** (IL: the `Suspended` flag skips the job and apparel blocks
    but not the needs call); `NeedsTrackerTickInterval` then calls every need's `NeedInterval` each 150 ticks
    without a freeze test (vanilla needs test `IsFrozen` themselves, `Need_Sanity` does not). So any
    `VAEI_SanityGainPerDay` offset keeps running on a pawn that is asleep, downed, in a mental state, carried, or
    inside a container that ticks its contents. Whether a given container (cryptosleep casket, transport pod,
    caravan) ticks its pawns is **UNVERIFIED**.
12. Void-drawing filth cannot exist on water terrain (see section 7). On a base that is mostly sea, the
    void-drawing break and our own `TryMakeVoidDrawing` only work on decks, bridges and land.
13. A humanlike that WE spawn (a false colonist, a "guest" anomaly, a drowned sailor) gets the sanity need like
    anyone else, at 1.0, or at 0..0.15 if it is Inhumanized, has trait `VoidFascination` / `Occultist`, or
    belongs to the Horax cult faction. It can therefore go Mad on its own unless we disable the need (6.F).
14. The interaction prefix rewrites the **initiator's** chosen interaction by the initiator's sanity (IL): at
    `0.5 < s <= 0.75` Chitchat becomes `DisturbingChat` 10% and KindWords becomes `VAEI_TwistedWords` 25%; at
    `0.25 < s <= 0.5` 25% / 50% plus DeepTalk to `VAEI_UnsettlingTalk` 50%; at `s <= 0.25` 50% / always / 75%.
    A low-sanity warden therefore poisons the rest of the colony by ordinary conversation.

---------------------------------------------------------------------------------------------------

## 10. Reusable defs (exact defNames)

| Kind | defName | Notes |
|---|---|---|
| NeedDef | `VAEI_Sanity` | |
| StatDef | `VAEI_SanityGainPerDay`, `VAEI_SanityGainMultiplier`, `VAEI_SanityLossMultiplier`, `VAEI_SanityMultiplier` | section 5 |
| MentalStateDef | `VAEI_Madness` | 1-3 days, outcomes in section 3; `downedCanDo`, caravan-capable |
| MentalStateDef | `VAEI_VoidDrawing` | 6000-10000 ticks; pawn scrawls `VAEI_VoidDrawing` filth every 600-1200 ticks; needs Manipulation |
| MentalStateDef | `VAEI_ViciousMockery` | "mockery spree", `colonistsOnly`, needs Talking (gag blocks it) |
| MentalStateDef | `VAEI_Sacrificial` | 70000-90000 ticks, self-destruction; only when self-harm content is enabled |
| MentalStateDef | `VAEI_JoinCult` | walks off map, becomes Horax cult (`Pawn.ExitMap` prefix) |
| MentalBreakDef | `VAEI_VoidDrawing` (Minor), `VAEI_ViciousMockery` (Minor), `VAEI_JoinCult` (Extreme) | commonality from sanity via worker classes |
| HediffDef | `VAEI_SacrificialHediff`, `VAEI_Focused`, `VAEI_Distracted`, `VAEI_MoodSwing`, `VAEI_JoinedCult` | internal helpers of states/traits; not useful to hand out |
| HediffDef (vanilla Anomaly) | `Inhumanized`, `VoidTouched` | VAE mirrors them into traits |
| TraitDef | `VAEI_Inhumanized`, `VAEI_VoidTouched` | auto-managed, do not add by hand |
| TraitDef | `VAEI_Germaphobe`, `VAEI_Noncommittal`, `VAEI_Unstable`, `VAEI_Distractable`, `VAEI_MoodSwings` | scar traits (commonality 0); could be handed out by an anomaly as a lasting scar (`MayRequire`) |
| ThoughtDef | `VAEI_SanityEffectWithoutInhumanized`, `VAEI_SanityEffectWithInhumanized` | situational band thoughts |
| ThoughtDef | `VAEI_VoidHarmed` (+1), `VAEI_VoidDrawings` (-1, observation), `VAEI_Rehumanized` (+50), `VAEI_MockedMood`/`VAEI_MockedMemory`, `VAEI_VileSlanderMood`/`VAEI_VileSlanderMemory`, `VAEI_Suspicious`, `VAEI_KindWordsQuestion`(+Memory), `VAEI_DeepTalkQuestion`, `VAEI_Gagged`, `VAEI_Restrained`, `VAEI_DirtyRoom`, `VAEI_MoodSwing` | |
| InteractionDef | `VAEI_UnsettlingTalk`, `VAEI_TwistedWords`, `VAEI_ViciousMockery`, `VAEI_Slander`, `VAEI_VoidSelfHarm` | plus vanilla `DisturbingChat`, `CreepyWords`, `OccultTeaching`, `InhumanRambling` |
| JobDef | `VAEI_ViciousMockJob`, `VAEI_SlanderJob`, `VAEI_VoidDrawingJob` | drivers require the matching mental state |
| ThingDef | `VAEI_VoidDrawing` | filth, `Graphic_Random` `VoidDrawings`, lasts 35-40 days, observing costs sanity |
| ThingDef | `VAEI_Apparel_Gag`, `VAEI_Apparel_StraitJacket` | restraints (tags `VAE_Gag`, `VAE_Straitjacket`) |
| SanityEffectsDef | `VAEI_SanityEffects` | the one shipped def |
| Keyed | `VAEI_SanityLossMessage`, `VAEI_SanityGainMessage`, `VAEI_KillingThing`, `VEAI_AnomalyStudy`, `VAEI_UsingThing`, `VAEI_SuppressingEntity`, `VAEI_Interaction`, `VAEI_DisturbingInteraction`, `VAEI_AnomalyBodypart` ... | reasons for our own `Hit` calls should be OUR keyed strings |

---------------------------------------------------------------------------------------------------

## 11. Settings (`VAEInsanity.VAEInsanityMod : Mod`, category `VAEI_ModSettingsName` = "VAE - Insanity")

- `selfHarmEnabled` (default false; this user: true): sacrificial state + self-harm interaction.
- One enable checkbox + slider (or range) per effect: every static `SanityEffect` listed in section 7 and
  every entry of the dictionaries (suppressing / studying / killing entities, the three interaction lists,
  hediffs, used things, rituals, psychic ritual invoker/target/chanter).
- A disabled entry is skipped by `Utils.TryGetEffect` / `SanityEffect.TryGetEffect`.
- Stored in `Config\Mod_3342412435_VAEInsanityMod.xml`; saved values win over XML defaults (6.D caveat).
- Our entities and SanityEffectsDef entries will appear in that window automatically, labelled by def label.

---------------------------------------------------------------------------------------------------

## 12. How other mods integrate (all found in the user's workshop folder)

| Mod | Technique |
|---|---|
| 3363760279 Sanity Genes for VAE - Insanity | pure XML `GeneDef`s with `<statOffsets><VAEI_SanityLossMultiplier>+/-0.25, +/-0.5` (hard dependency) |
| 1814383360 Vanilla Weapons Expanded | `<HediffDef MayRequire="VanillaExpanded.VAnomalyEInsanity">` using `<compClass>VAEInsanity.HediffComp_ReduceSanity</compClass>`, attached through a `WeaponTraitDef.equippedHediffs` |
| 3250762483 Too Many Mods - Compats and Rebalances | `PatchOperationFindMod` (by mod name) + `PatchOperationAdd` into `VAEI_SanityEffects` lists (`killedThingsEffects`, `hediffEffects`, interaction lists) |
| 3760716715 Trauma and Integrity | `<li MayRequire="VanillaExpanded.VAnomalyEInsanity">VAEI_Unstable</li>` in its own trait lists |
| 3634874325 (LemonSkin patches) | `LoadFolders.xml` `<li IfModActive="VanillaExpanded.VAnomalyEInsanity">Mods/...</li>` |
| 2196278117 Altered Carbon | the only DLL that references VAE types: copies `Need_Sanity` fields (`shouldBeVisible`, `records`, `killedShamblers`, `rehumanizedTrait`, level) between sleeves in a mod-gated class |

| 3256902751 Ferny's Mod Configs | ships a ready-made `Settings/Mod_3342412435_VAEInsanityMod.xml` (a settings preset, no code) |
| 3592047709 Bundle of Trinkets | only a `loadAfter` entry for `VanillaExpanded.VAnomalyEInsanity` |

Search method (second pass): every `*.xml` under the 1,672 workshop folders for `VAEI_`, `VAnomalyEInsanity`,
`VAEInsanity.`; every `*.dll` for the ASCII string `VAEInsanity` (type references) and for the UTF-16 strings
`VAEInsanity` / `VAEI_Sanity` (reflection or def-name lookups). Only Altered Carbon's DLL matched. **No
installed mod calls VAE Insanity by reflection, and none adds sanity loss for seeing, hearing, holding or being
near entities; we would be the first on both counts**, so there is no existing convention to follow or to
collide with.

---------------------------------------------------------------------------------------------------

## 13. Design guidance for the 21 anomalies and the containment methods

### 13.A Calibration and general mechanics

Calibration against the mod's own numbers (fractions of the whole bar):

| Reference | Amount |
|---|---|
| chitchat from a sane pawn (the main regen) | +1% each, several per day in a social colony |
| study, per anomaly-knowledge point | -1% |
| most psychic rituals (invoker) | -1% .. -8% |
| killing a dreadmeld / metalhorror | +5% |
| unnatural darkness | -12% per day |
| loss message threshold | single loss >= 2% |

Suggested bands (designer's call, not from the mod): Basic tier single events -0.5% .. -2%, auras
-2% .. -4%/day; Advanced -2% .. -5%, auras -5% .. -10%/day; Ultimate -5% .. -15% for signature events,
auras -10% .. -25%/day. A whole-colony event should stay <= -10% or half the colony goes mad together.

Mechanics the mod lets us play with:

1. **Sight / sound / taunts** (not in the mod): named `Sanity.Hit` with a cooldown per pawn per source.
   Natural vanilla hook: `Pawn` already implements `IObservedThoughtGiver`
   (`virtual Thought_Memory GiveObservedThought(Pawn observer)`), and 1.7 `PawnObserver` scans the Corpse,
   **Pawn** and BuildingArtificial lister groups within 5 cells with line of sight for awake, sighted
   observers that have a mood need. A `Pawn` subclass for our entities (or a Harmony postfix on
   `Pawn.GiveObservedThought`) gets a cheap "this colonist just looked at it" callback.
2. **Proximity / being hunted / being in its water**: the 6.A hediff, severity driven by our comp.
3. **Low sanity makes OUR horrors worse** (read `Sanity.Level(p)`): only pawns below 50% hear the voices or
   see the false colonist; taunts aim at the lowest-sanity pawn; lure/compulsion chance scales with
   `1 - level`; our own hallucination system keys off it. Without the mod `Level` returns 1.
4. **The inversion**: Inhumanized pawns want LOW sanity and are immune to Madness-at-zero. They are the
   natural handlers for the worst anomalies, and our horror thoughts should carry
   `<nullifyingHediffs><li>Inhumanized</li></nullifyingHediffs>`.
5. **Scripted breaks**: an anomaly can force `VAEI_VoidDrawing` (victim scrawls what it saw: we can also
   spawn the drawings ourselves on dry cells near the water: filth is refused on water terrain),
   `VAEI_ViciousMockery`, or at Ultimate tier `VAEI_Madness`
   (66% inhumanization).
6. **Isolation**: no chat = no regen. Divers, lighthouse keepers, single-crew boats and prisoners in solitary
   cells bleed sanity with nothing to restore it.
7. **Rewards**: `killedThingsEffects` so destroying a horror restores the killer; a positive
   `VAEI_SanityGainPerDay` aura for wards.
8. **Study is already priced**: -1% x knowledge for anything studiable. Extra-maddening study = an
   additional `Hit` from our side.

### 13.B Containment and sanity: what exists and what we add

The user asked for "different methods of containment besides just the vault". `horror-research.md` section 3.5
lists 20 methods; `anomaly-entities.md` section 4 gives the code (holders are `Building_HoldingPlatform`
subclasses, strength is the stat `ContainmentStrength`, escape is rolled from
`Verse.ContainmentUtility.InitiateEscapeMtbDays(Pawn pawn, StringBuilder sb)`). This section is the sanity half.

What VAE Insanity itself does around containment (complete list, IL-verified):

| Vanilla containment activity | VAE effect | Real size |
|---|---|---|
| Studying a held entity | -1% x anomaly knowledge gained, to the studier (row 1 of section 4) | real; the only one that matters |
| Suppressing activity | -1%/day of suppressing (row 2) | ~0 (routed through the broken `SanityGainContinuously`) |
| Low-sanity researcher | `EntityStudyRate` x1.25 / x1.5 / x1.75 below 75% / 50% / 25% (`Patches\Anomaly.xml`) | real; a built-in temptation to let researchers rot |
| Killing a contained or escaped entity | only if its def is in `killedThingsEffects` | XML, ours to add |
| Capturing, carrying, feeding, releasing, an escape, standing next to a platform, containment strength | **nothing** | all ours |

So every containment method needs us to decide four things, and VAE gives a tool for each:

1. **Price**: who pays sanity to keep the method working, and how (continuous strain, or one hit per act).
2. **Leak**: what an imperfect or failing containment radiates, and to whom.
3. **Input**: whether somebody's sanity is itself part of the containment strength.
4. **Relief**: what restores sanity (wards, a successful recapture, a kill, a ritual).

### 13.C Building blocks (reusable; every one is a no-op or has a fallback without the mod)

**BB1. Strain hediff with decay (XML only).** One def per flavour; C# or a vanilla comp only tops it up.

```xml
<HediffDef>
  <defName>OS_WardenStrain</defName>
  <label>warden's strain</label>
  <description>The wearing-down that comes from keeping watch on something that watches back.</description>
  <hediffClass>HediffWithComps</hediffClass>
  <isBad>true</isBad>
  <initialSeverity>0.1</initialSeverity>
  <maxSeverity>1</maxSeverity>
  <comps>
    <li Class="HediffCompProperties_SeverityPerDay">
      <severityPerDay>-2</severityPerDay>           <!-- from full to gone in 12 h once the source stops -->
    </li>
  </comps>
  <stages>
    <li>
      <label>faint</label>
      <statOffsets>
        <VAEI_SanityGainPerDay MayRequire="VanillaExpanded.VAnomalyEInsanity">-0.02</VAEI_SanityGainPerDay>
      </statOffsets>
    </li>
    <li>
      <minSeverity>0.35</minSeverity>
      <label>heavy</label>
      <statOffsets>
        <VAEI_SanityGainPerDay MayRequire="VanillaExpanded.VAnomalyEInsanity">-0.06</VAEI_SanityGainPerDay>
      </statOffsets>
    </li>
    <li>
      <minSeverity>0.7</minSeverity>
      <label>crushing</label>
      <statOffsets>
        <VAEI_SanityGainPerDay MayRequire="VanillaExpanded.VAnomalyEInsanity">-0.15</VAEI_SanityGainPerDay>
      </statOffsets>
    </li>
  </stages>
</HediffDef>
```

Fallback when VAE is absent, also XML only (push the same axis VAE itself pushes, the break threshold):

```xml
<Patch>
  <Operation Class="PatchOperationFindMod">
    <mods><li>Vanilla Anomaly Expanded - Insanity</li></mods>
    <nomatch Class="PatchOperationSequence">
      <operations>
        <li Class="PatchOperationAdd">
          <xpath>Defs/HediffDef[defName="OS_WardenStrain"]/stages/li[1]/statOffsets</xpath>
          <value><MentalBreakThreshold>0.02</MentalBreakThreshold></value>
        </li>
        <li Class="PatchOperationAdd">
          <xpath>Defs/HediffDef[defName="OS_WardenStrain"]/stages/li[2]/statOffsets</xpath>
          <value><MentalBreakThreshold>0.06</MentalBreakThreshold></value>
        </li>
        <li Class="PatchOperationAdd">
          <xpath>Defs/HediffDef[defName="OS_WardenStrain"]/stages/li[3]/statOffsets</xpath>
          <value><MentalBreakThreshold>0.12</MentalBreakThreshold></value>
        </li>
      </operations>
    </nomatch>
  </Operation>
</Patch>
```

(When the `MayRequire` entry is skipped the `<statOffsets>` node is still there, empty, so the xpath matches.
Patches run over every mod's XML, ours included.)

**BB2. Aura with NO C#: vanilla `CompProperties_CauseHediff_AoE`** (1.7 fields: `HediffDef hediff`,
`BodyPartDef part`, `float range`, `int checkInterval` (default 10), `bool canTargetSelf` (default true),
`bool drawLines` (default true), `bool ignoreMechs`, `bool onlyTargetMechs`, `SoundDef activeSound`).
IL of `CompCauseHediff_AoE.CompTick`: every `checkInterval` ticks, if the parent has no `CompPowerTrader` or it
is powered, and `parent.SpawnedOrAnyParentSpawned`, it walks `MapHeld.mapPawns.AllPawnsSpawned` and for every
living pawn within `range` of `parent.PositionHeld` (no line-of-sight test) adds the hediff on the brain if
missing, sets severity to 1, and sets its `HediffComp_Disappears.ticksToDisappear = checkInterval + 5`.
Consequences:

- it **works while the entity is held** in a platform or vault (PositionHeld / MapHeld), and while it is loose;
- on a powered building it switches off with the power: a ready-made "lamp ring" ward that fails in a blackout;
- the hediff MUST have `HediffCompProperties_Disappears` (else `Log.ErrorOnce`); add `HediffCompProperties_Link`
  with `requireLinkOnOtherPawn false` only if a line to the source is wanted;
- one hediff instance lives as long as the pawn stays in range, so VAE's "any hediff added" quirk (section 9,
  item 5) fires once per entry, not per tick;
- severity is always 1, so one stage only. Varying strength with containment quality needs BB3.

```xml
<!-- on the entity's race ThingDef (leak) or on a ward building (relief) -->
<li Class="CompProperties_CauseHediff_AoE">
  <hediff>OS_NearTheHeldThing</hediff>
  <range>7.9</range>
  <checkInterval>120</checkInterval>
  <canTargetSelf>false</canTargetSelf>
  <drawLines>false</drawLines>
  <ignoreMechs>true</ignoreMechs>
</li>

<HediffDef>
  <defName>OS_NearTheHeldThing</defName>
  <label>unquiet water</label>
  <description>Close enough to hear it move.</description>
  <hediffClass>HediffWithComps</hediffClass>
  <isBad>true</isBad>
  <comps>
    <li Class="HediffCompProperties_Disappears">
      <disappearsAfterTicks>125</disappearsAfterTicks>
      <showRemainingTime>false</showRemainingTime>
    </li>
  </comps>
  <stages>
    <li>
      <statOffsets>
        <VAEI_SanityGainPerDay MayRequire="VanillaExpanded.VAnomalyEInsanity">-0.04</VAEI_SanityGainPerDay>
      </statOffsets>
    </li>
  </stages>
</HediffDef>
```

A second vanilla comp, `CompProperties_GiveHediffSeverity` (`hediff`, `range`, `severityPerSecond`,
`allowMechs`, optional `drugExposure` / `chemical`; used by the Ideology autobong), every 87 ticks raises the
hediff's severity by `severityPerSecond x 1.45` on flesh pawns standing within `range` **in the same room** as
the parent, gated on fuel / power when the parent has those comps. It needs `parent.Spawned`, so it suits
buildings, spawned objects and loose entities, not a pawn held inside a platform. Combined with BB1's decay it
gives "strain builds while you are in its room" with no code.

**BB3. Aura with strength (C# 5, a dozen lines).** For leaks that scale with how badly containment is failing.

```csharp
public static class SanityAura
{
    /// <summary>Raise (never lower) a BB1 strain hediff on every humanlike near source. Call every 250 ticks.</summary>
    public static void Pulse(Thing source, float radius, HediffDef strain, float severity, bool needsHearing)
    {
        if (source == null || strain == null || severity <= 0f) return;
        Map map = source.MapHeld;
        if (map == null) return;
        IntVec3 c = source.PositionHeld;
        List<Pawn> pawns = map.mapPawns.AllHumanlikeSpawned;           // 1.7: List<Pawn>
        for (int i = 0; i < pawns.Count; i++)
        {
            Pawn p = pawns[i];
            if (p.Dead || p.health == null || !p.Position.InHorDistOf(c, radius)) continue;
            if (needsHearing && !p.health.capacities.CapableOf(PawnCapacityDefOf.Hearing)) continue;
            Top(p, strain, severity);
        }
    }

    public static void Top(Pawn p, HediffDef strain, float severity)
    {
        Hediff h = p.health.hediffSet.GetFirstHediffOfDef(strain, false);
        if (h == null) h = p.health.AddHediff(strain, null, null, null);   // (HediffDef, BodyPartRecord, DamageInfo?, DamageResult)
        if (h != null && h.Severity < severity) h.Severity = severity;
    }

    /// <summary>0 = safely held, 1 = far below the entity's minimum. Reads the two vanilla Anomaly stats.</summary>
    public static float LeakSeverity(Building_HoldingPlatform holder, Pawn held)
    {
        if (holder == null || held == null) return 1f;
        float margin = holder.GetStatValue(StatDefOf.ContainmentStrength) - held.GetStatValue(StatDefOf.MinimumContainmentStrength);
        if (margin >= 0f) return 0f;
        return Mathf.Clamp01(-margin / 50f);
    }
}
```

(Needs `using UnityEngine;` for `Mathf`, as in the other Open Seas sources. In an "As Above, So Below II" map the
levels are bands of one map: filter with the existing `Bands` helper so an aura does not reach another level.)

**BB4. One hit per act, with a cooldown.** For offerings, feedings, bell strokes, glimpses, taunts.

```csharp
public static class SanityEvents
{
    static readonly Dictionary<long, int> last = new Dictionary<long, int>();   // not saved: resets on load, harmless

    /// <summary>sourceId: any stable int (thing.thingIDNumber, a def's shortHash). reason: a translated noun phrase.</summary>
    public static bool HitOnce(Pawn p, int sourceId, int cooldownTicks, float delta, string reason)
    {
        if (p == null) return false;
        long key = ((long)p.thingIDNumber << 32) ^ (uint)sourceId;
        int now = Find.TickManager.TicksGame, was;
        if (last.TryGetValue(key, out was) && now - was < cooldownTicks) return false;
        last[key] = now;
        return Sanity.Hit(p, delta, reason);                    // false = no VAE or no need: caller gives a thought instead
    }

    /// <summary>Breach / scream / surfacing: everyone within radius (radius <= 0: whole map). Keep delta >= -0.10.</summary>
    public static int HitAll(Map map, IntVec3 center, float radius, float delta, string reason, bool needsHearing)
    {
        if (map == null) return 0;
        int n = 0;
        List<Pawn> pawns = map.mapPawns.AllHumanlikeSpawned;
        for (int i = 0; i < pawns.Count; i++)
        {
            Pawn p = pawns[i];
            if (p.Dead || (radius > 0f && !p.Position.InHorDistOf(center, radius))) continue;
            if (needsHearing && !p.health.capacities.CapableOf(PawnCapacityDefOf.Hearing)) continue;
            if (Sanity.Hit(p, delta, reason)) n++;
        }
        return n;
    }
}
```

Pure-XML alternative for anything the player *uses*: if the act is a `CompUsable` thing (a bell with a use job,
a jar that is opened, an offering item consumed on use), list its ThingDef in `usedThingsEffects` (6.D): the user
loses or gains the amount on `CompUsable.UsedBy(Pawn p)`, with VAE's own record text "using {label}".

**BB5. Sanity as a containment INPUT.** Plug into the escape-interval postfix of `anomaly-entities.md` 4.7(c)
(`CompOSContainmentNeeds.EscapeIntervalFactor(StringBuilder sb)`); the result multiplies the escape MTB and
shows in the entity tab tooltip.

```csharp
/// <summary>Multiplier on the escape interval from the assigned warden / host. 1 = neutral.</summary>
public static float WardenFactor(Pawn warden, StringBuilder sb)
{
    float f;
    if (warden == null || warden.Dead || !warden.Spawned) f = 0.25f;           // nobody keeps the vigil
    else if (AnomalyUtility.Inhumanized(warden)) f = 1.25f;                     // steady hands, and it costs them nothing
    else
    {
        float s = Sanity.Level(warden);                                         // 1 when VAE is absent
        f = s >= 0.75f ? 1.5f : s >= 0.5f ? 1f : s >= 0.25f ? 0.6f : 0.25f;     // same bands as the mod's thoughts
    }
    if (sb != null) sb.AppendLine("  - " + "OS_FactorWardenSanity".Translate() + ": x" + f.ToStringPercent());
    return f;
}
```

Useful reads for other rules: `Sanity.Level(p) < 0.5f` ("only the unsound can hear the lock turning", "the
lowest-sanity colonist in range is the one who answers it"), `AnomalyUtility.Inhumanized(p)`,
`p.health.capacities.CapableOf(PawnCapacityDefOf.Talking / Hearing)`,
`PawnUtility.IsBiologicallyOrArtificiallyBlind(p)` (vanilla 1.7, used by `PawnObserver`).

**BB6. Relief.** (a) a ward building with BB2 and a hediff carrying
`<VAEI_SanityGainPerDay MayRequire=...>0.03</...>` and/or
`<statFactors><VAEI_SanityLossMultiplier MayRequire=...>0.7</...></statFactors>`; (b) kill rewards through
`killedThingsEffects` (6.D); (c) a named positive `Sanity.Hit` for the pawn who puts an escapee back (a gain of
+5% or more shows VAE's "has gained sanity" message); (d) ward gear with `equippedStatOffsets`; (e) an
Ideology / Royalty ritual of ours through `ritualEffects` (range scaled by ritual quality).

**BB7. Ritual binding.** A `PsychicRitualDef_InvocationCircle` of ours listed in `psychicRitualEffects` (6.D):
invoker, target and the first chanter pay on completion, no code. Shipped values run -0.5% to -8%.

**BB8. A talking anomaly kept among people (pure data).** Any humanlike pawn with vanilla hediff `VoidTouched`
or trait `Disturbing` is `story.IsDisturbing` (1.7 IL). Every social interaction such a pawn initiates costs the
recipient through `disturbingInitiatorEffects`: chitchat -1%, deep talk -2%, kind words -3%, romance attempt
-5%. VAE adds trait `VAEI_VoidTouched` to it by itself. Our own `InteractionDef` in `interactionEffects` adds a
signature line. Such a pawn also owns a sanity need of its own (section 9, item 13): give it a hediff with
`disablesNeeds VAEI_Sanity` (6.F) unless its going mad is wanted.

**BB9. A warden who cannot be worn down.** `disablesNeeds` (6.F) on the hediff that marks a thrall, husk or host
removes the meter; an Inhumanized pawn keeps the meter but never enters Madness at zero and is unhappy only when
sanity is HIGH. Both are legitimate "solutions" the player can discover, each with its own cost.

### 13.D The 20 containment methods and their sanity levers

Numbers are suggestions on the mod's own scale (section 13 table above). "Strain" = BB1 topped up by BB2 / BB3,
"hit" = BB4. Methods keep their numbers from `horror-research.md` 3.5.

| # | Method | Price (who pays, how) | Leak when the rule is broken | Sanity as input / special rule |
|---|---|---|---|---|
| 1 | Waterlocked vault | study only (automatic -1% per knowledge point) | BB3 `Pulse` from the vault, severity = `LeakSeverity` (0 while strength >= minimum) | none: this is the calm baseline the others are measured against |
| 2 | Brine cistern | none while salted | diluted brine: BB2 aura switches on (give the aura comp to a "diluted" state building or pulse from C#) | none |
| 3 | Drydock cradle | none | while it is wet (rain, tsunami, flood): strain on everyone in the room; a named hit -2% on whoever let it get wet | none |
| 4 | Dark well | wardens who enter the unlit room take faint strain (the dark is not empty); blind wardens are exempt (`IsBiologicallyOrArtificiallyBlind`) | any light in the room: hit -3% on pawns inside ("it saw you see it") | blind or eyeless staff are the intended answer |
| 5 | Lamp ring / beacon | none; the lit ring doubles as a ward (BB6a on a powered lamp: `CompCauseHediff_AoE` stops when unpowered) | blackout: ward off AND BB3 leak on | none |
| 6 | Bell frame / noise engine | the ringer: hit -0.5% .. -1% per stroke (BB4, or `usedThingsEffects` if the bell is a `CompUsable`) | missed stroke: `HitAll(..., needsHearing true)` -2% .. -4% in earshot | deaf pawns (no `Hearing`) are immune to the leak and make the best ringers |
| 7 | Hush cell | the silence itself: a gagged warden cannot chat, so gets no social regeneration, and carries `VAEI_Gagged` -5 mood | a pawn capable of `Talking` within N cells is the breach condition; on breach a hit on the one who spoke | VAE's `VAEI_Apparel_Gag` (Talking 0) is the compliance tool; test the capacity, not the def |
| 8 | Tide gate / sluice | none while the water moves | slack water: strain aura grows with time since the flow stopped | none |
| 9 | Mooring and anchor | divers who service the chain: strain while within range under water; they are alone down there, so nothing restores it until they are back among people | chain worn: leak reaches the shore | stacks with Ocean Overhaul pressure and Open Seas exhaustion: short dives, rotated divers |
| 10 | Cold hold | none | thaw: plain BB3 leak | none |
| 11 | Feeding schedule | the feeder: hit per feeding scaled by what is fed (carcass -0.5%, live animal -1.5%, a person -5%) | missed meal: leak, plus hits when it starts calling for food | a Psychopath (all sanity changes x0.5) or Inhumanized feeder is the cold-blooded optimum |
| 12 | Warden's vigil | **the sanity method.** Continuous strain on the assigned warden while on duty: Basic -3%/day, Advanced -8%/day, Ultimate -15%/day | no warden on duty, or warden in a mental state: escape factor 0.25 and a leak | `WardenFactor` (BB5). Forces rotation; a worn warden also poisons others in conversation (section 9, item 14) |
| 13 | Company | none unless the companion is a person (then treat as 19) | separated: leak | none |
| 14 | Reliquary | the carrier: strain while it is in their inventory or hands (our comp calls `Top` on the holder pawn); opening it: `usedThingsEffects` hit | vessel opened or surfaced: `HitAll` in a short radius | item anomalies need `CompStudyUnlocks` to get VAE's automatic study loss (no race, so `CompStudiable` alone is not registered) |
| 15 | Ignorance | study IS the breach: VAE already charges -1% per knowledge point, and low sanity speeds study up (x1.25 .. x1.75) | each knowledge threshold crossed (`CompStudiable.anomalyKnowledgeGained`): escape factor drops, and everyone who studied it keeps a small permanent strain until the notes are destroyed | read `Sanity.Level` of the researcher: below 50% they "understand it too well" and the factor drops faster |
| 16 | The unfinishable task | none | the breach is a helpful colonist "fixing" the prop: choose that colonist as the lowest-sanity pawn in range, chance scaling with `1 - Sanity.Level` | sanity is the input: a sane colony never touches it |
| 17 | Hospitality | everyone it talks to (BB8: a `VoidTouched` humanlike guest drains by conversation, no code) | the lie breaks (insulted, arrested, refused a bed): `HitAll` and hostile | gag it and it cannot drain anyone, but a gagged guest is an insulted guest |
| 18 | Freshwater moat | none | moat dry or salted: leak | none |
| 19 | Proxy (contained in a person) | the host: permanent strain -3% .. -10%/day by tier, with `VAEI_SanityGainMultiplier` x0.5 so comfort barely helps | host reaches 0: VAE starts `VAEI_Madness`; treat `host.MentalStateDef` named `VAEI_Madness` (or `Sanity.Level(host) <= 0`) as the breach | host sanity = containment strength (BB5). An Inhumanized host never goes Mad at 0: a permanent, awful solution. Without VAE use host mood / consciousness |
| 20 | Fixed pattern | none | pattern broken: leak | none |

Cross-cutting events:

| Event | Sanity effect |
|---|---|
| Breach / escape (`CompHoldingPlatformTarget.Escape`) | `HitAll` whole map, Basic -2%, Advanced -5%, Ultimate -10% (never more: the colony must not all reach 0 together); void drawings along the escape route on non-water cells |
| Recapture | +3% .. +5% named gain to the pawn who carries it back (BB6c) |
| Killing it | `killedThingsEffects`, Basic +1%, Advanced +3%, Ultimate +5% .. +8% (vanilla: revenant +3%, metalhorror +5%) |
| Holding several at once | strains from different defs stack (each is its own hediff); two instances of the same def do not. Decide per anomaly whether its strain def is shared or unique |
| Conflicting rules (light / dark, noise / silence, wet / dry) | one building's ward is another anomaly's breach: a lamp ring next to a dark well both wards and leaks. Intended |

### 13.E Budget: how much strain a colony can carry

Sources of recovery (section 4): +1% per chitchat received from a sane, non-disturbing colleague, +2% deep talk,
+3% kind words, +1%/day passive only at 90% or above, parties +2%, weddings +5%, kills. A pawn in a sociable
colony plausibly recovers a few percent per day (**UNVERIFIED**: the number of interactions received per day
was not measured); a pawn who is alone, gagged, asleep on a night shift or surrounded by low-sanity colleagues
recovers almost nothing, and below 10% loses a further 1%/day.

Worked example, Ultimate vigil at -15%/day with no recovery on duty: 100% to 50% in about 3.3 days, to 25% in 5,
to Madness in under 7. Coming back from 50% at +3%/day net takes more than two weeks. So one Ultimate vigil
needs a rota of about four wardens, or one Inhumanized warden, or a thrall without the need. A Basic vigil at
-3%/day is roughly what ordinary social life cancels out. That spread is the difficulty curve; containment
methods with "none" in the price column are the cheap ones and should cost the player something else
(power, salt, corpses, placement).

Trait and gear leverage the player already has (all multiply our numbers automatically): Psychopath x0.5,
iron-willed -50% loss, too smart -75% loss, neurotic +15%, tortured artist +25%, psychite tea high x2 (worse),
rehumanization scars x2 loss, the Sanity Genes mod +/-25% and +/-50%.

---------------------------------------------------------------------------------------------------

## 14. Verification status

Resolved in revision 2 (read from the 1.7 `Assembly-CSharp.dll`):

- `MentalStateHandler.TryStartMentalState` parameter names (section 7).
- `FilthMaker.TryMakeFilth(IntVec3, Map, ThingDef, int, FilthSourceFlags, bool)` exists in 1.7; filth is
  refused on water terrain (`WaterBase` `filthAcceptanceMask None`).
- `MayRequire` on a top-level patch `<Operation>` is NOT honoured by `ModContentPack.LoadPatches`; it is
  honoured on list entries (`DirectXmlToObject.ListFromXml`). Use `PatchOperationFindMod`.
- `Pawn.TickInterval` calls the needs tracker even for suspended pawns, and `Need_Sanity` ignores `IsFrozen`
  (section 9, item 11).
- `ThingRequestGroup` in 1.7: Corpse = 8, BuildingArtificial = 10, Pawn = 12, Filth = 15. `PawnObserver`'s
  region processor `<ObserveSurroundingThings>b__7_3(Region reg)` still exists and scans groups 8, 12 and 10;
  VAE's patch finds it by name and parameter type and adds group 15 (its void drawings). Vanilla
  `Pawn.GiveObservedThought` only answers for chimeras on the `ChimeraAttack` duty, so a Harmony postfix on it
  is a clean "a colonist just looked at this entity" hook for ours.
- `RaceProperties.IsAnomalyEntity` = Anomaly active and flesh type `EntityMechanical`, `EntityFlesh` or
  `Fleshbeast`.
- The generic arguments in `Utils..cctor`: `HasComp<CompActivity>` (suppression list), `HasComp<CompStudiable>`
  and `HasComp<CompStudyUnlocks>` (study list).
- 1.7 members used by the snippets: `MapPawns.AllHumanlikeSpawned : List<Pawn>`,
  `HediffSet.GetFirstHediffOfDef(HediffDef, bool)`,
  `Pawn_HealthTracker.AddHediff(HediffDef, BodyPartRecord, DamageInfo?, DamageWorker.DamageResult) : Hediff`,
  `PawnCapacitiesHandler.CapableOf(PawnCapacityDef)`, `PawnCapacityDefOf.Talking / Hearing`,
  `StatDefOf.ContainmentStrength / MinimumContainmentStrength`, `ModsConfig.IsActive(string)`,
  `Pawn_NeedsTracker.TryGetNeed(NeedDef)`, `AnomalyUtility.Inhumanized(Pawn)`,
  `Pawn_StoryTracker.IsDisturbing`, `CompProperties_CauseHediff_AoE`, `CompProperties_GiveHediffSeverity`.
- No VAE Insanity error in the current `Logs\Player.log` (14 MB, zero lines mentioning `VAEInsanity` or `VAEI_`).

Still **UNVERIFIED**:

- Runtime behaviour on the user's 1.7 was not exercised (the game must not be launched from here).
- How many social interactions a pawn receives per day (the regeneration budget in 13.E is an estimate).
- Whether specific containers (cryptosleep casket, transport pod, caravan) tick the pawns inside them, i.e.
  whether passive sanity offsets keep running there.
- That a hediff `statOffsets` entry on `VAEI_SanityGainPerDay` shows a per-source line in the need tooltip (it
  goes through `StatWorker.GetExplanationUnfinalized` in `GetTipString`; exact wording not inspected).
- Whether the "Sanity Genes" mod (only a `1.5` folder, no LoadFolders) actually loads its defs on 1.7
  (irrelevant to us).
- The snippets in section 8 and 13.C were written against verified signatures but were not compiled in this
  pass (the workflow forbids building the DLL here).
- Suggested numbers in 13.D / 13.E are design proposals, not values from the mod.
