# The art overhaul

The user asked on 9 Dec for a complete visual overhaul: "most sprites are reused ... some animals are literally just slightly different colored versions of others". Every creature gets its own drawing, and so do the home gifts and items. The cesspit feature rounds are paused until it is done (the pigeon loft resumes at round 1115).

**Redesign first (9 Dec, later):** the user then asked that creatures alike in body, behaviour and class be changed completely, not just redrawn. So the rounds now follow `Design/Redesign.md` first: one templated floor a round, all seven of its creatures made into new animals (kind, label, descriptions, stats, attacks, ways in PitWays.cs, and the new picture here). Their art is ticked off below as "(redesigned)". The art-only list below is for creatures that were already their own animal, and comes after the redesign; the AI showpiece plan applies only to whales and sharks that survive the redesign as whales and sharks.

## How

- New drawings go in `Source/AudioGen/cloud/Bestiary.py`, one function per creature, registered with `make(defName, draw)` (draw(p, side) makes both views) or `reg(defName, top, side)`. `CreatureArt.render` uses a Bestiary drawing whenever there is one, so the old drawing stays as a fallback until replaced.
- Each creature gets its own body outline, fins, tail, mouth, eyes and markings, taken from its description in the defs (the description wins; if the art cannot show something, change the description to match, in Cesspit.xml and FishKinds.cs).
- Preview: `python3 Source/AudioGen/cloud/CreatureArt.py sheet <scratch>/c.png <defs>` from OpenSeas (it also renders them). Check: nothing clipped at the edges (keep tails inside x -0.98), the side and top views agree, no two creatures alike.
- A round: 10 to 15 creatures, worst offenders first (the biggest shared-body groups), rendered, checked on a sheet, then committed with `sh $S/cm.sh "Art overhaul N: ..."` after a real compile. Tick them off below.
- Showpieces (whales and hunting sharks): the user chose AI image generation for these. Composio's instant account only allows text chat on OpenRouter; image generation needs the user's own OpenRouter connection, and it costs money, so ask the user before generating. Until then they are left to the end of the list; if the AI route is not set up by then, draw them in code like the rest.
- After the creatures: the home gifts and items (CesspitArt.py), the same way.

## Creatures, in order

Done: 170 of 627.

### bonyfish (75)

- [x] Fish_Pit_Barreleye
- [x] Fish_Pit_Coelacanth
- [x] Fish_Pit_DeepAngler
- [x] Fish_Pit_GoliathGrouper
- [x] Fish_Pit_Parrotfish
- [x] Fish_Pit_Xiphactinus
- [ ] Fish_Pit_Pilotfish
- [ ] Fish_Pit_Moonfish
- [ ] Fish_Pit_Viperfish
- [ ] Fish_Pit_Featherfin
- [ ] Fish_Pit_MosaicFish
- [ ] Fish_Pit_Quillfish
- [ ] Fish_Pit_BellRinger
- [ ] Fish_Pit_Hatchetfish
- [ ] Fish_Pit_Fangtooth
- [ ] Fish_Pit_Dragonfish
- [ ] Fish_Pit_Lookdown
- [ ] Fish_Pit_Flashlightfish
- [ ] Fish_Pit_ClownTrigger
- [ ] Fish_Pit_SergeantMajor
- [ ] Fish_Pit_PumiceFish
- [ ] Fish_Pit_Garibaldi
- [ ] Fish_Pit_SpikeSalmon
- [ ] Fish_Pit_Icefish
- [ ] Fish_Pit_Rattail
- [ ] Fish_Pit_Lanternfish
- [ ] Fish_Pit_Loosejaw
- [ ] Fish_Pit_Rockfish
- [ ] Fish_Pit_Mandarinfish
- [ ] Fish_Pit_Leedsichthys
- [ ] Fish_Pit_Remora
- [ ] Fish_Pit_BlackSwallower
- [ ] Fish_Pit_Earthshine
- [ ] Fish_Pit_Owlfish
- [ ] Fish_Pit_Jewelfish
- [ ] Fish_Pit_PhoenixFish
- [ ] Fish_Pit_Titanichthys
- [ ] Fish_Pit_AsphaltSturgeon
- [ ] Fish_Pit_ChoirmasterAngler
- [ ] Fish_Pit_ToothFairy
- [ ] Fish_Pit_StoneCarp
- [ ] Fish_Pit_Hummingfish
- [ ] Fish_Pit_EggThief
- [ ] Fish_Pit_Hatchling
- [ ] Fish_Pit_UpsideDownCatfish
- [ ] Fish_Pit_MoonGazer
- [ ] Fish_Pit_Tearfish
- [ ] Fish_Pit_Sandmonger
- [ ] Fish_Pit_Sugarfish
- [ ] Fish_Pit_Scullion
- [ ] Fish_Pit_Saltfin
- [ ] Fish_Pit_Coinfish
- [ ] Fish_Pit_Gawper
- [ ] Fish_Pit_GlassLicker
- [ ] Fish_Pit_Docent
- [ ] Fish_Pit_Snorer
- [x] Fish_Pit_Tagfish (redesigned)
- [ ] Fish_Pit_Soapfish
- [ ] Fish_Pit_Usherfish
- [x] Fish_Pit_Cogfish (redesigned)
- [x] Fish_Pit_Lensfish (redesigned)
- [x] Fish_Pit_CradleFry (redesigned)
- [x] Fish_Pit_Stampfish (redesigned)
- [x] Fish_Pit_MirrorCarp (redesigned)
- [ ] Fish_Pit_KeeperWrasse
- [x] Fish_Pit_WhistleFish (redesigned)
- [ ] Fish_Pit_FoghornCod
- [ ] Fish_Pit_WreckerAngler
- [ ] Fish_Pit_Lightkeeper
- [x] Fish_Pit_CostumeMullet (redesigned)
- [x] Fish_Pit_LiftAngler (redesigned)
- [x] Fish_Pit_OrreryFish (redesigned)
- [x] Fish_Pit_SequinFish (redesigned)
- [x] Fish_Pit_LintFish (redesigned)
- [x] Fish_Pit_PencilFish (redrawn; already its own animal)

### lanternjelly (66)

- [ ] Fish_Pit_SulphurBell
- [ ] Fish_Pit_VeilJelly
- [ ] Fish_Pit_CombJelly
- [ ] Fish_Pit_MoonJelly
- [ ] Fish_Pit_LionsMane
- [ ] Fish_Pit_BoxJelly
- [ ] Fish_Pit_HeartJelly
- [ ] Fish_Pit_RainJelly
- [ ] Fish_Pit_ManOWar
- [ ] Fish_Pit_GhostNet
- [ ] Fish_Pit_CrystalJelly
- [ ] Fish_Pit_WhiteCell
- [ ] Fish_Pit_CandleJelly
- [ ] Fish_Pit_ImmortalJelly
- [ ] Fish_Pit_PhantomJelly
- [ ] Fish_Pit_DriftingEye
- [ ] Fish_Pit_PacemakerJelly
- [ ] Fish_Pit_BlueButton
- [ ] Fish_Pit_CassiopeaJelly
- [ ] Fish_Pit_CataractJelly
- [ ] Fish_Pit_SteamJelly
- [x] Fish_Pit_CenserJelly (redesigned)
- [ ] Fish_Pit_WishJelly
- [ ] Fish_Pit_TankJelly
- [x] Fish_Pit_MothJelly (redesigned)
- [ ] Fish_Pit_CurtainJelly
- [ ] Fish_Pit_GhostLightJelly
- [x] Fish_Pit_MobileJelly (redesigned)
- [x] Fish_Pit_CandyflossJelly (redesigned)
- [ ] Fish_Pit_LensJelly
- [x] Fish_Pit_BathingCapJelly (redesigned)
- [x] Fish_Pit_DomeJelly (redesigned)
- [x] Fish_Pit_ChandelierJelly (redesigned)
- [x] Fish_Pit_SudsJelly (redesigned)
- [x] Fish_Pit_GreenflyJelly
- [x] Fish_Pit_IcesJelly
- [x] Fish_Pit_MarbleJelly
- [x] Fish_Pit_DoughJelly
- [x] Fish_Pit_FlashbulbJelly
- [x] Fish_Pit_RoomServiceJelly
- [x] Fish_Pit_DiscoBallJelly
- [x] Fish_Pit_WaferJelly
- [ ] Fish_Pit_PoleJelly
- [ ] Fish_Pit_CarboyJelly
- [ ] Fish_Pit_TapeJelly
- [ ] Fish_Pit_SheetMusicJelly
- [ ] Fish_Pit_CordJelly
- [ ] Fish_Pit_InkJelly
- [ ] Fish_Pit_DripJelly
- [ ] Fish_Pit_HelmetJelly
- [ ] Fish_Pit_ThreeBallJelly
- [ ] Fish_Pit_ShoeJelly
- [ ] Fish_Pit_BandageJelly
- [ ] Fish_Pit_WindsockJelly
- [ ] Fish_Pit_BuntingJelly
- [ ] Fish_Pit_InnerTubeJelly
- [ ] Fish_Pit_SailJelly
- [ ] Fish_Pit_ChaffJelly
- [ ] Fish_Pit_SlipJelly
- [ ] Fish_Pit_BellowsJelly
- [ ] Fish_Pit_FrothJelly
- [ ] Fish_Pit_CreamJelly
- [ ] Fish_Pit_TwineJelly
- [ ] Fish_Pit_SmokeJelly
- [ ] Fish_Pit_SluiceJelly
- [ ] Fish_Pit_DownJelly

### ? (64)

- [ ] Fish_Pit_CoralbackCrab
- [ ] Fish_Pit_LamplighterOctopus
- [ ] Fish_Pit_LanternJelly
- [ ] Fish_Pit_FrostshellTurtle
- [ ] Fish_Pit_KelpSeal
- [ ] Fish_Pit_MourningWhale
- [ ] Fish_Pit_RimeSerpent
- [ ] Fish_Pit_AmberAmmonite
- [ ] Fish_Pit_IronclawScorpion
- [ ] Fish_Pit_AuroraLongneck
- [ ] Fish_Pit_MoonCuttle
- [ ] Fish_Pit_GhostShrimp
- [ ] Fish_Pit_ChoirSpider
- [ ] Fish_Pit_MirrorStar
- [ ] Fish_Pit_KelpDragon
- [ ] Fish_Pit_FrostKrill
- [ ] Fish_Pit_CobbleCrab
- [ ] Fish_Pit_AuroraStar
- [ ] Fish_Pit_CinderCrab
- [ ] Fish_Pit_LavaNewt
- [ ] Fish_Pit_TarBeetle
- [ ] Fish_Pit_TarCroc
- [ ] Fish_Pit_LatticeCrab
- [ ] Fish_Pit_GlassOctopus
- [ ] Fish_Pit_BarnacleTurtle
- [ ] Fish_Pit_Krakenling
- [ ] Fish_Pit_Kraken
- [ ] Fish_Pit_PearlStar
- [ ] Fish_Pit_Trilobite
- [x] Fish_Pit_CometCrab (redesigned)
- [x] Fish_Pit_StarWhale (redesigned)
- [ ] Fish_Pit_BoneScorpion
- [ ] Fish_Pit_MoonSpider
- [ ] Fish_Pit_MawNewt
- [ ] Fish_Pit_MimicOctopus
- [ ] Fish_Pit_Mola
- [ ] Fish_Pit_Anomalocaris
- [ ] Fish_Pit_ChainSiphon
- [ ] Fish_Pit_SeaPig
- [ ] Fish_Pit_SeaAngel
- [ ] Fish_Pit_DustBear
- [ ] Fish_Pit_MarbleCrab
- [ ] Fish_Pit_PageLouse
- [ ] Fish_Pit_BrassCrab
- [ ] Fish_Pit_PulseCrab
- [ ] Fish_Pit_PlinthOctopus
- [ ] Fish_Pit_YetiCrab
- [ ] Fish_Pit_Leatherback
- [ ] Fish_Pit_SnowCrab
- [ ] Fish_Pit_GiantSeaSpider
- [ ] Fish_Pit_SquatLobster
- [ ] Fish_Pit_VentOctopus
- [ ] Fish_Pit_BrineCrab
- [ ] Fish_Pit_CraterCrab
- [ ] Fish_Pit_TongueBiter
- [ ] Fish_Pit_ToothHermit
- [ ] Fish_Pit_Sexton
- [ ] Fish_Pit_Archivist
- [ ] Fish_Pit_PortholeOctopus
- [ ] Fish_Pit_CrownedCrab
- [ ] Fish_Pit_GlassStag
- [ ] Fish_Pit_WhiteWaterBear
- [ ] Fish_Pit_KettleOctopus
- [ ] Fish_Pit_SpongeHermit

### rimeserpent (60)

- [ ] Fish_Pit_UnbottomWyrm
- [ ] Fish_Pit_NightMoray
- [ ] Fish_Pit_GraveHag
- [ ] Fish_Pit_BrineLeech
- [ ] Fish_Pit_WreckConger
- [ ] Fish_Pit_Leviathan
- [ ] Fish_Pit_Gulper
- [ ] Fish_Pit_WolfEel
- [ ] Fish_Pit_MagmaWyrm
- [ ] Fish_Pit_Basilosaurus
- [ ] Fish_Pit_Oarfish
- [x] Fish_Pit_NebulaEel (redesigned)
- [ ] Fish_Pit_StormEel
- [ ] Fish_Pit_Bloodworm
- [ ] Fish_Pit_HelmetEel
- [ ] Fish_Pit_VeinEel
- [ ] Fish_Pit_ShelfMoray
- [ ] Fish_Pit_PompeiiWorm
- [ ] Fish_Pit_BobbitWorm
- [ ] Fish_Pit_PitchLamprey
- [ ] Fish_Pit_Eelpout
- [ ] Fish_Pit_Shipworm
- [ ] Fish_Pit_Pearlfish
- [ ] Fish_Pit_GlassEel
- [ ] Fish_Pit_PearlDragon
- [ ] Fish_Pit_LeviathanCalf
- [ ] Fish_Pit_Bookworm
- [ ] Fish_Pit_BroodEel
- [ ] Fish_Pit_Floater
- [ ] Fish_Pit_LadleEel
- [x] Fish_Pit_PillarEel (redesigned)
- [ ] Fish_Pit_RopeEel
- [x] Fish_Pit_SockEel (redesigned)
- [x] Fish_Pit_SteamEel (redesigned)
- [x] Fish_Pit_CuckooEel (redesigned)
- [x] Fish_Pit_CometEel (redesigned)
- [x] Fish_Pit_LullabyEel (redesigned)
- [x] Fish_Pit_SealingWaxEel (redesigned)
- [x] Fish_Pit_GhostTrainEel (redesigned)
- [ ] Fish_Pit_BarsEel
- [x] Fish_Pit_CoalEel (redesigned)
- [ ] Fish_Pit_StairEel
- [x] Fish_Pit_TurnstileEel (redesigned)
- [x] Fish_Pit_MeteorEel (redesigned)
- [ ] Fish_Pit_GrilleEel
- [ ] Fish_Pit_GutterEel
- [ ] Fish_Pit_DripEel
- [ ] Fish_Pit_IsobarEel
- [ ] Fish_Pit_RibbonEel
- [ ] Fish_Pit_DipstickEel
- [ ] Fish_Pit_KeelEel
- [ ] Fish_Pit_MillraceEel
- [ ] Fish_Pit_ThrowingEel
- [ ] Fish_Pit_TongsEel
- [ ] Fish_Pit_BungEel
- [ ] Fish_Pit_WheyEel
- [ ] Fish_Pit_HawserEel
- [ ] Fish_Pit_DroneEel
- [ ] Fish_Pit_LeggerEel
- [ ] Fish_Pit_CooingEel

### coralback (50)

- [ ] Fish_Pit_LidCrab
- [ ] Fish_Pit_PotHermit
- [ ] Fish_Pit_BucketCrab
- [x] Fish_Pit_ClerkCrab (redesigned)
- [x] Fish_Pit_LoofahCrab (redesigned)
- [ ] Fish_Pit_PromptCrab
- [x] Fish_Pit_TickCrab (redesigned)
- [x] Fish_Pit_OrreryCrab (redesigned)
- [x] Fish_Pit_RattleCrab (redesigned)
- [x] Fish_Pit_FrankingCrab (redesigned)
- [x] Fish_Pit_HooplaCrab (redesigned)
- [ ] Fish_Pit_PeanutCrab
- [x] Fish_Pit_PorterCrab (redesigned)
- [x] Fish_Pit_DeckchairCrab (redesigned)
- [x] Fish_Pit_UsherCrab (redesigned)
- [x] Fish_Pit_WaltzCrab (redesigned)
- [x] Fish_Pit_OddSockCrab (redesigned)
- [x] Fish_Pit_ChalkCrab (redesigned)
- [x] Fish_Pit_PottingCrab
- [x] Fish_Pit_PopcornCrab
- [x] Fish_Pit_TinSoldierCrab
- [x] Fish_Pit_CrustyCrab
- [x] Fish_Pit_TripodCrab
- [x] Fish_Pit_BellhopCrab
- [x] Fish_Pit_RollerCrab
- [x] Fish_Pit_SundaeCrab
- [ ] Fish_Pit_LatherCrab
- [ ] Fish_Pit_PillCrab
- [ ] Fish_Pit_PinCrab
- [ ] Fish_Pit_CornetCrab
- [ ] Fish_Pit_JackCrab
- [ ] Fish_Pit_TypeCrab
- [ ] Fish_Pit_WickCrab
- [ ] Fish_Pit_HydrantCrab
- [ ] Fish_Pit_TicketCrab
- [ ] Fish_Pit_TenpinCrab
- [ ] Fish_Pit_BedpanCrab
- [ ] Fish_Pit_BarometerCrab
- [ ] Fish_Pit_StampCrab
- [ ] Fish_Pit_SpannerCrab
- [ ] Fish_Pit_CaulkingCrab
- [ ] Fish_Pit_MillstoneCrab
- [ ] Fish_Pit_ClayCrab
- [ ] Fish_Pit_AnvilCrab
- [ ] Fish_Pit_CaskCrab
- [ ] Fish_Pit_ChurnCrab
- [ ] Fish_Pit_HempCrab
- [ ] Fish_Pit_CombCrab
- [ ] Fish_Pit_WindlassCrab
- [ ] Fish_Pit_GritCrab

### snail (49)

- [ ] Fish_Pit_PitchConch
- [ ] Fish_Pit_ScalyFoot
- [ ] Fish_Pit_GlassSnail
- [ ] Fish_Pit_Cowrie
- [x] Fish_Pit_MeteorSnail (redesigned)
- [ ] Fish_Pit_PaperArgonaut
- [ ] Fish_Pit_ClockworkSnail
- [x] Fish_Pit_WatchSnail (redesigned)
- [x] Fish_Pit_PlugSnail (redesigned)
- [ ] Fish_Pit_FootlightSnail
- [x] Fish_Pit_HourglassSnail (redesigned)
- [x] Fish_Pit_MoonSnail (redesigned)
- [x] Fish_Pit_NightlightSnail (redesigned)
- [x] Fish_Pit_InkwellSnail (redesigned)
- [x] Fish_Pit_TailLampSnail (redesigned)
- [x] Fish_Pit_HatboxSnail (redesigned)
- [x] Fish_Pit_HopscotchSnail (redesigned)
- [x] Fish_Pit_LadybirdSnail
- [x] Fish_Pit_ReelSnail
- [x] Fish_Pit_SpinningTopSnail
- [x] Fish_Pit_BunSnail
- [x] Fish_Pit_SepiaSnail
- [x] Fish_Pit_DoormanSnail
- [x] Fish_Pit_OrganistSnail
- [x] Fish_Pit_SprinkleSnail
- [ ] Fish_Pit_WaxSnail
- [ ] Fish_Pit_CoughDropSnail
- [ ] Fish_Pit_ThimbleSnail
- [ ] Fish_Pit_BenchSnail
- [ ] Fish_Pit_BakeliteSnail
- [ ] Fish_Pit_GalleySnail
- [ ] Fish_Pit_SealSnail
- [ ] Fish_Pit_BucketSnail
- [ ] Fish_Pit_LedgerSnail
- [ ] Fish_Pit_BallSnail
- [ ] Fish_Pit_ThermometerSnail
- [ ] Fish_Pit_RainGaugeSnail
- [ ] Fish_Pit_BallotSnail
- [ ] Fish_Pit_SumpSnail
- [ ] Fish_Pit_TarSnail
- [ ] Fish_Pit_SackSnail
- [ ] Fish_Pit_GlazeSnail
- [ ] Fish_Pit_HorseshoeSnail
- [ ] Fish_Pit_MaltSnail
- [ ] Fish_Pit_CurdSnail
- [ ] Fish_Pit_OakumSnail
- [ ] Fish_Pit_PropolisSnail
- [ ] Fish_Pit_PuddleSnail
- [ ] Fish_Pit_RingSnail

### cuttle (38)

- [ ] Fish_Pit_CloakSquid
- [ ] Fish_Pit_FlamboyantCuttle
- [ ] Fish_Pit_PrismCuttle
- [x] Fish_Pit_FurCuttle (redesigned)
- [x] Fish_Pit_MaskCuttle (redesigned)
- [x] Fish_Pit_PrefectCuttle (redesigned)
- [x] Fish_Pit_NightshadeCuttle
- [x] Fish_Pit_UsheretteCuttle
- [x] Fish_Pit_PuppetCuttle
- [x] Fish_Pit_FlourCuttle
- [x] Fish_Pit_DarkroomCuttle
- [x] Fish_Pit_ChambermaidCuttle
- [x] Fish_Pit_SkateKeyCuttle
- [x] Fish_Pit_ScoopCuttle
- [ ] Fish_Pit_QuiffCuttle
- [ ] Fish_Pit_PestleCuttle
- [ ] Fish_Pit_ChalkCuttle
- [ ] Fish_Pit_CymbalCuttle
- [ ] Fish_Pit_LampCuttle
- [ ] Fish_Pit_ProofCuttle
- [ ] Fish_Pit_LikenessCuttle
- [ ] Fish_Pit_EmberCuttle
- [ ] Fish_Pit_TallowCuttle
- [ ] Fish_Pit_ScoreCuttle
- [ ] Fish_Pit_StarchCuttle
- [ ] Fish_Pit_CloudCuttle
- [ ] Fish_Pit_MinuteCuttle
- [ ] Fish_Pit_GoggleCuttle
- [ ] Fish_Pit_PlumbLineCuttle
- [ ] Fish_Pit_HopperCuttle
- [ ] Fish_Pit_SaggerCuttle
- [ ] Fish_Pit_QuenchCuttle
- [ ] Fish_Pit_CopperCuttle
- [ ] Fish_Pit_ButterCuttle
- [ ] Fish_Pit_KnotCuttle
- [ ] Fish_Pit_SwarmCuttle
- [ ] Fish_Pit_TillerCuttle
- [ ] Fish_Pit_BasketCuttle

### squid (29)

- [ ] Fish_Pit_ColossalSquid
- [ ] Fish_Pit_GlassSquid
- [ ] Fish_Pit_InkSquid
- [ ] Fish_Pit_VampireSquid
- [ ] Fish_Pit_FireflySquid
- [ ] Fish_Pit_Orthocone
- [ ] Fish_Pit_GlimmerSquid
- [ ] Fish_Pit_HumboldtSquid
- [x] Fish_Pit_Astronomer (redesigned)
- [x] Fish_Pit_PriceTagSquid (redesigned)
- [x] Fish_Pit_TangoSquid (redesigned)
- [x] Fish_Pit_SpinSquid (redesigned)
- [x] Fish_Pit_TruantSquid (redesigned)
- [x] Fish_Pit_HawkmothSquid
- [x] Fish_Pit_NewsreelSquid
- [x] Fish_Pit_JackInTheBoxSquid
- [x] Fish_Pit_YeastSquid
- [x] Fish_Pit_NegativeSquid
- [x] Fish_Pit_SleepwalkerSquid
- [x] Fish_Pit_CouplesSkateSquid
- [x] Fish_Pit_BrainFreezeSquid
- [ ] Fish_Pit_StropSquid
- [ ] Fish_Pit_LeechSquid
- [ ] Fish_Pit_ShearsSquid
- [ ] Fish_Pit_BatonSquid
- [ ] Fish_Pit_DialSquid
- [ ] Fish_Pit_PressSquid
- [ ] Fish_Pit_MouldSquid
- [ ] Fish_Pit_HoseSquid

### ray (25)

- [ ] Fish_Pit_GargoyleRay
- [ ] Fish_Pit_FrostRay
- [ ] Fish_Pit_WreckWraith
- [ ] Fish_Pit_SkyRay
- [ ] Fish_Pit_Reflection
- [ ] Fish_Pit_ObsidianRay
- [ ] Fish_Pit_BrineSkater
- [x] Fish_Pit_Constellation (redesigned)
- [ ] Fish_Pit_Batfish
- [ ] Fish_Pit_GoldenManta
- [ ] Fish_Pit_LookingGlassRay
- [ ] Fish_Pit_ThunderRay
- [ ] Fish_Pit_EveningRay
- [x] Fish_Pit_RoseRay (redesigned)
- [ ] Fish_Pit_CuratorRay
- [x] Fish_Pit_TowelRay (redesigned)
- [x] Fish_Pit_PendulumRay (redesigned)
- [x] Fish_Pit_ChartRay (redesigned)
- [x] Fish_Pit_EnvelopeRay (redesigned)
- [x] Fish_Pit_DodgemRay (redesigned)
- [ ] Fish_Pit_SawdustFlounder
- [x] Fish_Pit_SignalRay (redesigned)
- [ ] Fish_Pit_BeamRay
- [x] Fish_Pit_ChlorineRay (redesigned)
- [x] Fish_Pit_IroningRay (redesigned)

### kelpseal (13)

- [ ] Fish_Pit_LeopardSeal
- [ ] Fish_Pit_SeaOtter
- [ ] Fish_Pit_HarpSeal
- [ ] Fish_Pit_BloombackDugong
- [ ] Fish_Pit_StellerSeaCow
- [ ] Fish_Pit_AuroraSiren
- [x] Fish_Pit_BathMatron (redesigned)
- [x] Fish_Pit_Nursemaid (redesigned)
- [ ] Fish_Pit_SeaElephant
- [x] Fish_Pit_Lifeguard (redesigned)
- [x] Fish_Pit_GrottoSeal (redesigned)
- [x] Fish_Pit_DryerSeal (redesigned)
- [x] Fish_Pit_TeddySeal

### shrimp (8)

- [ ] Fish_Pit_BrimstoneShrimp
- [ ] Fish_Pit_BrineShrimp
- [ ] Fish_Pit_MantisShrimp
- [ ] Fish_Pit_ToothCleaner
- [ ] Fish_Pit_ShardMantis
- [ ] Fish_Pit_BasketShrimp
- [ ] Fish_Pit_NursemaidShrimp
- [ ] Fish_Pit_CleaverPrawn

### spidercrab (7)

- [ ] Fish_Pit_SpiderCrab
- [ ] Fish_Pit_PrunerCrab
- [ ] Fish_Pit_LashMite
- [x] Fish_Pit_HaliteCrab (redesigned)
- [ ] Fish_Pit_Grubber
- [ ] Fish_Pit_Turnkey
- [x] Fish_Pit_MannequinCrab (redesigned)

### nudibranch (6)

- [ ] Fish_Pit_SulphurSlug
- [ ] Fish_Pit_Lighteater
- [ ] Fish_Pit_BoneWorm
- [ ] Fish_Pit_SpanishDancer
- [ ] Fish_Pit_MoonHare
- [ ] Fish_Pit_BlueDragon

### frostshell (5)

- [ ] Fish_Pit_Archelon
- [ ] Fish_Pit_StockpotTurtle
- [ ] Fish_Pit_PennyTurtle
- [x] Fish_Pit_Grandfather
- [x] Fish_Pit_Postmaster (redesigned)

### mola (5)

- [ ] Fish_Pit_Corpuscle
- [ ] Fish_Pit_Clapper
- [ ] Fish_Pit_SnowballSunfish
- [ ] Fish_Pit_EggMother
- [x] Fish_Pit_SaltSunfish (redesigned)

### croc (3)

- [ ] Fish_Pit_Mosasaur
- [ ] Fish_Pit_HallWarden
- [ ] Fish_Pit_Liopleurodon

### lamplighter (3)

- [ ] Fish_Pit_Escapologist
- [ ] Fish_Pit_Wickfish
- [x] Fish_Pit_ProjectorOctopus (redesigned)

### star (2)

- [ ] Fish_Pit_RustStar
- [ ] Fish_Pit_WishingStar

### ammonite (1)

- [ ] Fish_Pit_Nautilus

### isopod (1)

- [ ] Fish_Pit_EmberIsopod

### featherstar (1)

- [ ] Fish_Pit_FeatherStar

### seaangel_side (1)

- [ ] Fish_Pit_PetalAngel

### newt (1)

- [ ] Fish_Pit_BrimstoneHellbender

### longneck (1)

- [ ] Fish_Pit_PickledPlesiosaur

### seaspider (1)

- [ ] Fish_Pit_Hallucigenia

### shark (66, AI showpieces)

- [ ] Fish_Pit_ReefProwler
- [ ] Fish_Pit_Helicoprion
- [ ] Fish_Pit_Dunkleosteus
- [ ] Fish_Pit_SleeperShark
- [ ] Fish_Pit_Megalodon
- [ ] Fish_Pit_Ichthyosaur
- [ ] Fish_Pit_GoblinShark
- [ ] Fish_Pit_SixgillShark
- [ ] Fish_Pit_Chimaera
- [ ] Fish_Pit_Cookiecutter
- [ ] Fish_Pit_HornShark
- [ ] Fish_Pit_Cladoselache
- [ ] Fish_Pit_LanternWhaleShark
- [ ] Fish_Pit_BarnacleShark
- [ ] Fish_Pit_EggWarden
- [ ] Fish_Pit_KeelShark
- [x] Fish_Pit_BrineShark (redesigned)
- [ ] Fish_Pit_PennyShark
- [x] Fish_Pit_NightPorter (redesigned)
- [x] Fish_Pit_ScaldShark (redesigned)
- [ ] Fish_Pit_Understudy
- [x] Fish_Pit_RatchetShark (redesigned)
- [x] Fish_Pit_EclipseShark (redesigned)
- [x] Fish_Pit_BogeyShark (redesigned)
- [x] Fish_Pit_DeadLetterShark (redesigned)
- [x] Fish_Pit_BarkerShark (redesigned)
- [ ] Fish_Pit_TigerShark
- [x] Fish_Pit_GuardShark (redesigned)
- [x] Fish_Pit_DrainShark (redesigned)
- [x] Fish_Pit_FloorwalkerShark (redesigned)
- [x] Fish_Pit_BlackoutShark (redesigned)
- [x] Fish_Pit_CutInShark (redesigned)
- [x] Fish_Pit_TumbleShark (redesigned)
- [x] Fish_Pit_HeadmasterShark (redesigned)
- [x] Fish_Pit_ThornShark
- [x] Fish_Pit_LateShowShark
- [x] Fish_Pit_NutcrackerShark
- [x] Fish_Pit_RollingPinShark
- [x] Fish_Pit_ShutterShark
- [x] Fish_Pit_DoNotDisturbShark
- [x] Fish_Pit_SpeedSkateShark
- [x] Fish_Pit_KnickerbockerShark
- [ ] Fish_Pit_CutThroatShark
- [ ] Fish_Pit_PoisonShark
- [ ] Fish_Pit_NeedleShark
- [ ] Fish_Pit_TubaShark
- [ ] Fish_Pit_PartyLineShark
- [ ] Fish_Pit_GuillotineShark
- [ ] Fish_Pit_CurtainShark
- [ ] Fish_Pit_AlarmShark
- [ ] Fish_Pit_BrokerShark
- [ ] Fish_Pit_StrikeShark
- [ ] Fish_Pit_NightSisterShark
- [ ] Fish_Pit_SquallShark
- [ ] Fish_Pit_MayorShark
- [ ] Fish_Pit_TowTruckShark
- [ ] Fish_Pit_AdzeShark
- [ ] Fish_Pit_SluiceShark
- [ ] Fish_Pit_KilnShark
- [ ] Fish_Pit_FarrierShark
- [ ] Fish_Pit_DraymanShark
- [ ] Fish_Pit_MilkmaidShark
- [ ] Fish_Pit_RopemakerShark
- [ ] Fish_Pit_QueenShark
- [ ] Fish_Pit_PaddleShark
- [ ] Fish_Pit_PeregrineShark

### mourningwhale (46, AI showpieces)

- [ ] Fish_Pit_Tuskwhale
- [ ] Fish_Pit_Beluga
- [ ] Fish_Pit_AuroraOrca
- [ ] Fish_Pit_SpermWhale
- [ ] Fish_Pit_Bowhead
- [ ] Fish_Pit_CloudWhale
- [ ] Fish_Pit_GhostWhale
- [ ] Fish_Pit_BlueWhale
- [x] Fish_Pit_UnclaimedWhale (redesigned)
- [ ] Fish_Pit_Diva
- [x] Fish_Pit_CalliopeWhale (redesigned)
- [x] Fish_Pit_NightMail (redesigned)
- [x] Fish_Pit_CraterWhale (redesigned)
- [x] Fish_Pit_WallflowerWhale (redesigned)
- [x] Fish_Pit_LollipopWhale (redesigned)
- [x] Fish_Pit_OrchidWhale
- [x] Fish_Pit_SilverScreenWhale
- [x] Fish_Pit_WeddingCakeWhale
- [x] Fish_Pit_SepiaWhale
- [x] Fish_Pit_HoneymoonWhale
- [x] Fish_Pit_MirrorballWhale
- [x] Fish_Pit_NeapolitanWhale
- [ ] Fish_Pit_HotTowelWhale
- [ ] Fish_Pit_ApothecaryWhale
- [ ] Fish_Pit_BoltWhale
- [ ] Fish_Pit_EuphoniumWhale
- [ ] Fish_Pit_TrunkCallWhale
- [ ] Fish_Pit_BroadsheetWhale
- [ ] Fish_Pit_EffigyWhale
- [ ] Fish_Pit_EngineWhale
- [ ] Fish_Pit_PledgeWhale
- [ ] Fish_Pit_PerfectGameWhale
- [ ] Fish_Pit_LinenWhale
- [ ] Fish_Pit_RainbowWhale
- [ ] Fish_Pit_ChainOfOfficeWhale
- [ ] Fish_Pit_CharabancWhale
- [ ] Fish_Pit_FigureheadWhale
- [ ] Fish_Pit_WaterwheelWhale
- [ ] Fish_Pit_BottleKilnWhale
- [ ] Fish_Pit_ShireWhale
- [ ] Fish_Pit_VatWhale
- [ ] Fish_Pit_HerdWhale
- [ ] Fish_Pit_BellWhale
- [ ] Fish_Pit_HiveWhale
- [ ] Fish_Pit_PaintedWhale
- [ ] Fish_Pit_HomingWhale

