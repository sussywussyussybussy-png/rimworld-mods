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

The redesign is finished (redesign 84, 9 Dec: every floor in Redesign.md done). From here, art-only rounds go down this list, worst groups first; creatures with legs get stubs (the user, 9 Dec). Art-only round 1 (9 Dec): fourteen bony fish. Round 2: fourteen more (garibaldi to phoenix fish). Round 3: fourteen more (titanichthys to scullion; the egg thief's description now says pruner crossbills). Round 4: the last twelve (saltfin to lightkeeper); the bony fish are done. Round 5: fourteen jellies (comb jelly to upside-down jelly); from the side a jelly's bell leads and its tentacles trail. Round 6: the lens jelly (the jellies are done) and thirteen of the first-of-each-kind group ("?"; the mourning whale waits for the whale showpieces). Round 7: fourteen more of them (lava newt to dust bear; legs are stubs). Round 8: the last fourteen of them but the mourning whale (yeti crab to grave hagfish; the white water bear, a third giant tardigrade, became the brinicle rotifer in redesign 85). Round 10: the first fourteen long bodies (brine leech to pearlfish). Round 11: fourteen more (glass eel to flamboyant cuttlefish; snails share a new snail body). Round 12: squids and rays (prism cuttlefish to evening ray; four of them remade in redesign 86: the prism kingfisher, the looking-glass arowana, the thunder teratorn and the evening gourami). Round 13: seals, sea cows and shrimps (curator ray to basket shrimp; three remade in redesign 87: the curator ibis, the prism electric catfish and the shard lancetfish). Round 14: shrimps, sea slugs and four rare visitors (nursemaid shrimp to egg mother; the nursemaid shrimp art fix is done; four remade in redesign 88: the snowball manul, the egg mother cichlid, the stockpot donkey and the penny warthog).

Round 15 (9 Dec): the mosasaur, liopleurodon, pearl nautilus, ember isopod, feather star, brimstone hellbender, hallucigenia, and the first sharks drawn with a new shark body (a tall back fin and a tail whose upper lobe is longer): the reef prowler, the helicoprion with its tooth whorl, the armoured dunkleosteus and the slow sleeper shark. Three were look-alikes and were remade first (redesign 89): the wishing star is now the wishing tanuki, the pickled plesiosaur the pickled great auk, and the petal angel the petal hoverfly.

Round 16 (9 Dec): the last sharks and the first whales. A new whale body (tail flukes edge-on from the side and spread from above, flippers, a back fin or none): the mourning whale (slate, white flippers and belly, pale tear-streaks), the beluga (white, a bulging melon, a smile) and the aurora orca (black, white flank and belly patches, green eye patches, a tall back fin). On the shark body: the scarred megalodon, the pink goblin shark with its blade snout, the sixgill with its green eyes and one back fin set far back, the cookiecutter with its dark collar and green belly, and the lantern whale shark spotted blue. Drawn on their own: the ichthyosaur (needle snout, ringed eye, crescent tail), the chimaera (huge green eyes, wing fins, whip tail), the spotted horn shark with its fin spines, and cladoselache. Two were look-alikes and were remade first (redesign 90): the barnacle shark, a second giant diver-hunting shark after the megalodon, is now the barnacle bison, and the tusk whale, a second narwhal after the astronomer, is now the frost muskrat. In code the AI showpieces were drawn too; the user was not asked to pay for any generation.

Round 17 (9 Dec), the last: the sperm whale (a battering-ram head, a narrow toothed jaw, sucker scars), the bowhead (finless, an arched head, a white chin), the ghost whale (pale and see-through, its bones showing) and the blue whale (long, mottled, throat grooves). One look-alike was remade first (redesign 91): the diva, a second long-flippered singing whale after the mourning whale, is now the diva indri, who still sings the duet. Every creature now has its new drawing; next come the Home gifts and items (CesspitArt.py).

Done: 627 of 627.

Items done: 14 of 278 (see Items, at the end).

### bonyfish (75)

- [x] Fish_Pit_Barreleye
- [x] Fish_Pit_Coelacanth
- [x] Fish_Pit_DeepAngler
- [x] Fish_Pit_GoliathGrouper
- [x] Fish_Pit_Parrotfish
- [x] Fish_Pit_Xiphactinus
- [x] Fish_Pit_Pilotfish
- [x] Fish_Pit_Moonfish
- [x] Fish_Pit_Viperfish
- [x] Fish_Pit_Featherfin
- [x] Fish_Pit_MosaicFish
- [x] Fish_Pit_Quillfish
- [x] Fish_Pit_BellRinger
- [x] Fish_Pit_Hatchetfish
- [x] Fish_Pit_Fangtooth
- [x] Fish_Pit_Dragonfish
- [x] Fish_Pit_Lookdown
- [x] Fish_Pit_Flashlightfish
- [x] Fish_Pit_ClownTrigger
- [x] Fish_Pit_SergeantMajor
- [x] Fish_Pit_PumiceFish
- [x] Fish_Pit_Garibaldi
- [x] Fish_Pit_SpikeSalmon
- [x] Fish_Pit_Icefish
- [x] Fish_Pit_Rattail
- [x] Fish_Pit_Lanternfish
- [x] Fish_Pit_Loosejaw
- [x] Fish_Pit_Rockfish
- [x] Fish_Pit_Mandarinfish
- [x] Fish_Pit_Leedsichthys
- [x] Fish_Pit_Remora
- [x] Fish_Pit_BlackSwallower
- [x] Fish_Pit_Earthshine
- [x] Fish_Pit_Owlfish
- [x] Fish_Pit_Jewelfish
- [x] Fish_Pit_PhoenixFish
- [x] Fish_Pit_Titanichthys
- [x] Fish_Pit_AsphaltSturgeon
- [x] Fish_Pit_ChoirmasterAngler
- [x] Fish_Pit_ToothFairy
- [x] Fish_Pit_StoneCarp
- [x] Fish_Pit_Hummingfish
- [x] Fish_Pit_EggThief
- [x] Fish_Pit_Hatchling
- [x] Fish_Pit_UpsideDownCatfish
- [x] Fish_Pit_MoonGazer
- [x] Fish_Pit_Tearfish
- [x] Fish_Pit_Sandmonger
- [x] Fish_Pit_Sugarfish
- [x] Fish_Pit_Scullion
- [x] Fish_Pit_Saltfin
- [x] Fish_Pit_Coinfish
- [x] Fish_Pit_Gawper
- [x] Fish_Pit_GlassLicker
- [x] Fish_Pit_Docent
- [x] Fish_Pit_Snorer
- [x] Fish_Pit_Tagfish (redesigned)
- [x] Fish_Pit_Soapfish
- [x] Fish_Pit_Usherfish
- [x] Fish_Pit_Cogfish (redesigned)
- [x] Fish_Pit_Lensfish (redesigned)
- [x] Fish_Pit_CradleFry (redesigned)
- [x] Fish_Pit_Stampfish (redesigned)
- [x] Fish_Pit_MirrorCarp (redesigned)
- [x] Fish_Pit_KeeperWrasse
- [x] Fish_Pit_WhistleFish (redesigned)
- [x] Fish_Pit_FoghornCod
- [x] Fish_Pit_WreckerAngler
- [x] Fish_Pit_Lightkeeper
- [x] Fish_Pit_CostumeMullet (redesigned)
- [x] Fish_Pit_LiftAngler (redesigned)
- [x] Fish_Pit_OrreryFish (redesigned)
- [x] Fish_Pit_SequinFish (redesigned)
- [x] Fish_Pit_LintFish (redesigned)
- [x] Fish_Pit_PencilFish (redrawn; already its own animal)

### lanternjelly (66)

- [x] Fish_Pit_SulphurBell
- [x] Fish_Pit_VeilJelly
- [x] Fish_Pit_CombJelly
- [x] Fish_Pit_MoonJelly
- [x] Fish_Pit_LionsMane
- [x] Fish_Pit_BoxJelly
- [x] Fish_Pit_HeartJelly
- [x] Fish_Pit_RainJelly
- [x] Fish_Pit_ManOWar
- [x] Fish_Pit_GhostNet
- [x] Fish_Pit_CrystalJelly
- [x] Fish_Pit_WhiteCell
- [x] Fish_Pit_CandleJelly
- [x] Fish_Pit_ImmortalJelly
- [x] Fish_Pit_PhantomJelly
- [x] Fish_Pit_DriftingEye
- [x] Fish_Pit_PacemakerJelly
- [x] Fish_Pit_BlueButton
- [x] Fish_Pit_CassiopeaJelly
- [x] Fish_Pit_CataractJelly
- [x] Fish_Pit_SteamJelly
- [x] Fish_Pit_CenserJelly (redesigned)
- [x] Fish_Pit_WishJelly
- [x] Fish_Pit_TankJelly
- [x] Fish_Pit_MothJelly (redesigned)
- [x] Fish_Pit_CurtainJelly
- [x] Fish_Pit_GhostLightJelly
- [x] Fish_Pit_MobileJelly (redesigned)
- [x] Fish_Pit_CandyflossJelly (redesigned)
- [x] Fish_Pit_LensJelly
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
- [x] Fish_Pit_PoleJelly
- [x] Fish_Pit_CarboyJelly
- [x] Fish_Pit_TapeJelly
- [x] Fish_Pit_SheetMusicJelly
- [x] Fish_Pit_CordJelly
- [x] Fish_Pit_InkJelly
- [x] Fish_Pit_DripJelly
- [x] Fish_Pit_HelmetJelly
- [x] Fish_Pit_ThreeBallJelly
- [x] Fish_Pit_ShoeJelly
- [x] Fish_Pit_BandageJelly
- [x] Fish_Pit_WindsockJelly
- [x] Fish_Pit_BuntingJelly
- [x] Fish_Pit_InnerTubeJelly
- [x] Fish_Pit_SailJelly
- [x] Fish_Pit_ChaffJelly
- [x] Fish_Pit_SlipJelly
- [x] Fish_Pit_BellowsJelly
- [x] Fish_Pit_FrothJelly
- [x] Fish_Pit_CreamJelly
- [x] Fish_Pit_TwineJelly
- [x] Fish_Pit_SmokeJelly
- [x] Fish_Pit_SluiceJelly
- [x] Fish_Pit_DownJelly

### ? (64)

- [x] Fish_Pit_CoralbackCrab
- [x] Fish_Pit_LamplighterOctopus
- [x] Fish_Pit_LanternJelly
- [x] Fish_Pit_FrostshellTurtle
- [x] Fish_Pit_KelpSeal
- [x] Fish_Pit_MourningWhale
- [x] Fish_Pit_RimeSerpent
- [x] Fish_Pit_AmberAmmonite
- [x] Fish_Pit_IronclawScorpion
- [x] Fish_Pit_AuroraLongneck
- [x] Fish_Pit_MoonCuttle
- [x] Fish_Pit_GhostShrimp
- [x] Fish_Pit_ChoirSpider
- [x] Fish_Pit_MirrorStar
- [x] Fish_Pit_KelpDragon
- [x] Fish_Pit_FrostKrill
- [x] Fish_Pit_CobbleCrab
- [x] Fish_Pit_AuroraStar
- [x] Fish_Pit_CinderCrab
- [x] Fish_Pit_LavaNewt
- [x] Fish_Pit_TarBeetle
- [x] Fish_Pit_TarCroc
- [x] Fish_Pit_LatticeCrab
- [x] Fish_Pit_GlassOctopus
- [x] Fish_Pit_BarnacleTurtle
- [x] Fish_Pit_Krakenling
- [x] Fish_Pit_Kraken
- [x] Fish_Pit_PearlStar
- [x] Fish_Pit_Trilobite
- [x] Fish_Pit_CometCrab (redesigned)
- [x] Fish_Pit_StarWhale (redesigned)
- [x] Fish_Pit_BoneScorpion
- [x] Fish_Pit_MoonSpider
- [x] Fish_Pit_MawNewt
- [x] Fish_Pit_MimicOctopus
- [x] Fish_Pit_Mola
- [x] Fish_Pit_Anomalocaris
- [x] Fish_Pit_ChainSiphon
- [x] Fish_Pit_SeaPig
- [x] Fish_Pit_SeaAngel
- [x] Fish_Pit_DustBear
- [x] Fish_Pit_MarbleCrab
- [x] Fish_Pit_PageLouse
- [x] Fish_Pit_BrassCrab
- [x] Fish_Pit_PulseCrab
- [x] Fish_Pit_PlinthOctopus
- [x] Fish_Pit_YetiCrab
- [x] Fish_Pit_Leatherback
- [x] Fish_Pit_SnowCrab
- [x] Fish_Pit_GiantSeaSpider
- [x] Fish_Pit_SquatLobster
- [x] Fish_Pit_VentOctopus
- [x] Fish_Pit_BrineCrab
- [x] Fish_Pit_CraterCrab
- [x] Fish_Pit_TongueBiter
- [x] Fish_Pit_ToothHermit
- [x] Fish_Pit_Sexton
- [x] Fish_Pit_Archivist
- [x] Fish_Pit_PortholeOctopus
- [x] Fish_Pit_CrownedCrab
- [x] Fish_Pit_GlassStag
- [x] Fish_Pit_WhiteWaterBear
- [x] Fish_Pit_KettleOctopus
- [x] Fish_Pit_SpongeHermit

### rimeserpent (60)

- [x] Fish_Pit_UnbottomWyrm
- [x] Fish_Pit_NightMoray
- [x] Fish_Pit_GraveHag
- [x] Fish_Pit_BrineLeech
- [x] Fish_Pit_WreckConger
- [x] Fish_Pit_Leviathan
- [x] Fish_Pit_Gulper
- [x] Fish_Pit_WolfEel
- [x] Fish_Pit_MagmaWyrm
- [x] Fish_Pit_Basilosaurus
- [x] Fish_Pit_Oarfish
- [x] Fish_Pit_NebulaEel (redesigned)
- [x] Fish_Pit_StormEel
- [x] Fish_Pit_Bloodworm
- [x] Fish_Pit_HelmetEel
- [x] Fish_Pit_VeinEel
- [x] Fish_Pit_ShelfMoray
- [x] Fish_Pit_PompeiiWorm
- [x] Fish_Pit_BobbitWorm
- [x] Fish_Pit_PitchLamprey
- [x] Fish_Pit_Eelpout
- [x] Fish_Pit_Shipworm
- [x] Fish_Pit_Pearlfish
- [x] Fish_Pit_GlassEel
- [x] Fish_Pit_PearlDragon
- [x] Fish_Pit_LeviathanCalf
- [x] Fish_Pit_Bookworm
- [x] Fish_Pit_BroodEel
- [x] Fish_Pit_Floater
- [x] Fish_Pit_LadleEel
- [x] Fish_Pit_PillarEel (redesigned)
- [x] Fish_Pit_RopeEel
- [x] Fish_Pit_SockEel (redesigned)
- [x] Fish_Pit_SteamEel (redesigned)
- [x] Fish_Pit_CuckooEel (redesigned)
- [x] Fish_Pit_CometEel (redesigned)
- [x] Fish_Pit_LullabyEel (redesigned)
- [x] Fish_Pit_SealingWaxEel (redesigned)
- [x] Fish_Pit_GhostTrainEel (redesigned)
- [x] Fish_Pit_BarsEel
- [x] Fish_Pit_CoalEel (redesigned)
- [x] Fish_Pit_StairEel
- [x] Fish_Pit_TurnstileEel (redesigned)
- [x] Fish_Pit_MeteorEel (redesigned)
- [x] Fish_Pit_GrilleEel
- [x] Fish_Pit_GutterEel
- [x] Fish_Pit_DripEel
- [x] Fish_Pit_IsobarEel
- [x] Fish_Pit_RibbonEel
- [x] Fish_Pit_DipstickEel
- [x] Fish_Pit_KeelEel
- [x] Fish_Pit_MillraceEel
- [x] Fish_Pit_ThrowingEel
- [x] Fish_Pit_TongsEel
- [x] Fish_Pit_BungEel
- [x] Fish_Pit_WheyEel
- [x] Fish_Pit_HawserEel
- [x] Fish_Pit_DroneEel
- [x] Fish_Pit_LeggerEel
- [x] Fish_Pit_CooingEel

### coralback (50)

- [x] Fish_Pit_LidCrab
- [x] Fish_Pit_PotHermit
- [x] Fish_Pit_BucketCrab
- [x] Fish_Pit_ClerkCrab (redesigned)
- [x] Fish_Pit_LoofahCrab (redesigned)
- [x] Fish_Pit_PromptCrab
- [x] Fish_Pit_TickCrab (redesigned)
- [x] Fish_Pit_OrreryCrab (redesigned)
- [x] Fish_Pit_RattleCrab (redesigned)
- [x] Fish_Pit_FrankingCrab (redesigned)
- [x] Fish_Pit_HooplaCrab (redesigned)
- [x] Fish_Pit_PeanutCrab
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
- [x] Fish_Pit_LatherCrab
- [x] Fish_Pit_PillCrab
- [x] Fish_Pit_PinCrab
- [x] Fish_Pit_CornetCrab
- [x] Fish_Pit_JackCrab
- [x] Fish_Pit_TypeCrab
- [x] Fish_Pit_WickCrab
- [x] Fish_Pit_HydrantCrab
- [x] Fish_Pit_TicketCrab
- [x] Fish_Pit_TenpinCrab
- [x] Fish_Pit_BedpanCrab
- [x] Fish_Pit_BarometerCrab
- [x] Fish_Pit_StampCrab
- [x] Fish_Pit_SpannerCrab
- [x] Fish_Pit_CaulkingCrab
- [x] Fish_Pit_MillstoneCrab
- [x] Fish_Pit_ClayCrab
- [x] Fish_Pit_AnvilCrab
- [x] Fish_Pit_CaskCrab
- [x] Fish_Pit_ChurnCrab
- [x] Fish_Pit_HempCrab
- [x] Fish_Pit_CombCrab
- [x] Fish_Pit_WindlassCrab
- [x] Fish_Pit_GritCrab

### snail (49)

- [x] Fish_Pit_PitchConch
- [x] Fish_Pit_ScalyFoot
- [x] Fish_Pit_GlassSnail
- [x] Fish_Pit_Cowrie
- [x] Fish_Pit_MeteorSnail (redesigned)
- [x] Fish_Pit_PaperArgonaut
- [x] Fish_Pit_ClockworkSnail
- [x] Fish_Pit_WatchSnail (redesigned)
- [x] Fish_Pit_PlugSnail (redesigned)
- [x] Fish_Pit_FootlightSnail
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
- [x] Fish_Pit_WaxSnail
- [x] Fish_Pit_CoughDropSnail
- [x] Fish_Pit_ThimbleSnail
- [x] Fish_Pit_BenchSnail
- [x] Fish_Pit_BakeliteSnail
- [x] Fish_Pit_GalleySnail
- [x] Fish_Pit_SealSnail
- [x] Fish_Pit_BucketSnail
- [x] Fish_Pit_LedgerSnail
- [x] Fish_Pit_BallSnail
- [x] Fish_Pit_ThermometerSnail
- [x] Fish_Pit_RainGaugeSnail
- [x] Fish_Pit_BallotSnail
- [x] Fish_Pit_SumpSnail
- [x] Fish_Pit_TarSnail
- [x] Fish_Pit_SackSnail
- [x] Fish_Pit_GlazeSnail
- [x] Fish_Pit_HorseshoeSnail
- [x] Fish_Pit_MaltSnail
- [x] Fish_Pit_CurdSnail
- [x] Fish_Pit_OakumSnail
- [x] Fish_Pit_PropolisSnail
- [x] Fish_Pit_PuddleSnail
- [x] Fish_Pit_RingSnail

### cuttle (38)

- [x] Fish_Pit_CloakSquid
- [x] Fish_Pit_FlamboyantCuttle
- [x] Fish_Pit_PrismCuttle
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
- [x] Fish_Pit_QuiffCuttle
- [x] Fish_Pit_PestleCuttle
- [x] Fish_Pit_ChalkCuttle
- [x] Fish_Pit_CymbalCuttle
- [x] Fish_Pit_LampCuttle
- [x] Fish_Pit_ProofCuttle
- [x] Fish_Pit_LikenessCuttle
- [x] Fish_Pit_EmberCuttle
- [x] Fish_Pit_TallowCuttle
- [x] Fish_Pit_ScoreCuttle
- [x] Fish_Pit_StarchCuttle
- [x] Fish_Pit_CloudCuttle
- [x] Fish_Pit_MinuteCuttle
- [x] Fish_Pit_GoggleCuttle
- [x] Fish_Pit_PlumbLineCuttle
- [x] Fish_Pit_HopperCuttle
- [x] Fish_Pit_SaggerCuttle
- [x] Fish_Pit_QuenchCuttle
- [x] Fish_Pit_CopperCuttle
- [x] Fish_Pit_ButterCuttle
- [x] Fish_Pit_KnotCuttle
- [x] Fish_Pit_SwarmCuttle
- [x] Fish_Pit_TillerCuttle
- [x] Fish_Pit_BasketCuttle

### squid (29)

- [x] Fish_Pit_ColossalSquid
- [x] Fish_Pit_GlassSquid
- [x] Fish_Pit_InkSquid
- [x] Fish_Pit_VampireSquid
- [x] Fish_Pit_FireflySquid
- [x] Fish_Pit_Orthocone
- [x] Fish_Pit_GlimmerSquid
- [x] Fish_Pit_HumboldtSquid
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
- [x] Fish_Pit_StropSquid
- [x] Fish_Pit_LeechSquid
- [x] Fish_Pit_ShearsSquid
- [x] Fish_Pit_BatonSquid
- [x] Fish_Pit_DialSquid
- [x] Fish_Pit_PressSquid
- [x] Fish_Pit_MouldSquid
- [x] Fish_Pit_HoseSquid

### ray (25)

- [x] Fish_Pit_GargoyleRay
- [x] Fish_Pit_FrostRay
- [x] Fish_Pit_WreckWraith
- [x] Fish_Pit_SkyRay
- [x] Fish_Pit_Reflection
- [x] Fish_Pit_ObsidianRay
- [x] Fish_Pit_BrineSkater
- [x] Fish_Pit_Constellation (redesigned)
- [x] Fish_Pit_Batfish
- [x] Fish_Pit_GoldenManta
- [x] Fish_Pit_LookingGlassRay
- [x] Fish_Pit_ThunderRay
- [x] Fish_Pit_EveningRay
- [x] Fish_Pit_RoseRay (redesigned)
- [x] Fish_Pit_CuratorRay
- [x] Fish_Pit_TowelRay (redesigned)
- [x] Fish_Pit_PendulumRay (redesigned)
- [x] Fish_Pit_ChartRay (redesigned)
- [x] Fish_Pit_EnvelopeRay (redesigned)
- [x] Fish_Pit_DodgemRay (redesigned)
- [x] Fish_Pit_SawdustFlounder
- [x] Fish_Pit_SignalRay (redesigned)
- [x] Fish_Pit_BeamRay
- [x] Fish_Pit_ChlorineRay (redesigned)
- [x] Fish_Pit_IroningRay (redesigned)

### kelpseal (13)

- [x] Fish_Pit_LeopardSeal
- [x] Fish_Pit_SeaOtter
- [x] Fish_Pit_HarpSeal
- [x] Fish_Pit_BloombackDugong
- [x] Fish_Pit_StellerSeaCow
- [x] Fish_Pit_AuroraSiren
- [x] Fish_Pit_BathMatron (redesigned)
- [x] Fish_Pit_Nursemaid (redesigned)
- [x] Fish_Pit_SeaElephant
- [x] Fish_Pit_Lifeguard (redesigned)
- [x] Fish_Pit_GrottoSeal (redesigned)
- [x] Fish_Pit_DryerSeal (redesigned)
- [x] Fish_Pit_TeddySeal

### shrimp (8)

- [x] Fish_Pit_BrimstoneShrimp
- [x] Fish_Pit_BrineShrimp
- [x] Fish_Pit_MantisShrimp
- [x] Fish_Pit_ToothCleaner
- [x] Fish_Pit_ShardMantis
- [x] Fish_Pit_BasketShrimp
- [x] Fish_Pit_NursemaidShrimp
- [x] Fish_Pit_CleaverPrawn

### spidercrab (7)

- [x] Fish_Pit_SpiderCrab
- [x] Fish_Pit_PrunerCrab
- [x] Fish_Pit_LashMite
- [x] Fish_Pit_HaliteCrab (redesigned)
- [x] Fish_Pit_Grubber
- [x] Fish_Pit_Turnkey
- [x] Fish_Pit_MannequinCrab (redesigned)

### nudibranch (6)

- [x] Fish_Pit_SulphurSlug
- [x] Fish_Pit_Lighteater
- [x] Fish_Pit_BoneWorm
- [x] Fish_Pit_SpanishDancer
- [x] Fish_Pit_MoonHare
- [x] Fish_Pit_BlueDragon

### frostshell (5)

- [x] Fish_Pit_Archelon
- [x] Fish_Pit_StockpotTurtle
- [x] Fish_Pit_PennyTurtle
- [x] Fish_Pit_Grandfather
- [x] Fish_Pit_Postmaster (redesigned)

### mola (5)

- [x] Fish_Pit_Corpuscle
- [x] Fish_Pit_Clapper
- [x] Fish_Pit_SnowballSunfish
- [x] Fish_Pit_EggMother
- [x] Fish_Pit_SaltSunfish (redesigned)

### croc (3)

- [x] Fish_Pit_Mosasaur
- [x] Fish_Pit_HallWarden
- [x] Fish_Pit_Liopleurodon

### lamplighter (3)

- [x] Fish_Pit_Escapologist
- [x] Fish_Pit_Wickfish
- [x] Fish_Pit_ProjectorOctopus (redesigned)

### star (2)

- [x] Fish_Pit_RustStar
- [x] Fish_Pit_WishingStar

### ammonite (1)

- [x] Fish_Pit_Nautilus

### isopod (1)

- [x] Fish_Pit_EmberIsopod

### featherstar (1)

- [x] Fish_Pit_FeatherStar

### seaangel_side (1)

- [x] Fish_Pit_PetalAngel

### newt (1)

- [x] Fish_Pit_BrimstoneHellbender

### longneck (1)

- [x] Fish_Pit_PickledPlesiosaur

### seaspider (1)

- [x] Fish_Pit_Hallucigenia

### shark (66, AI showpieces)

- [x] Fish_Pit_ReefProwler
- [x] Fish_Pit_Helicoprion
- [x] Fish_Pit_Dunkleosteus
- [x] Fish_Pit_SleeperShark
- [x] Fish_Pit_Megalodon
- [x] Fish_Pit_Ichthyosaur
- [x] Fish_Pit_GoblinShark
- [x] Fish_Pit_SixgillShark
- [x] Fish_Pit_Chimaera
- [x] Fish_Pit_Cookiecutter
- [x] Fish_Pit_HornShark
- [x] Fish_Pit_Cladoselache
- [x] Fish_Pit_LanternWhaleShark
- [x] Fish_Pit_BarnacleShark
- [x] Fish_Pit_EggWarden
- [x] Fish_Pit_KeelShark
- [x] Fish_Pit_BrineShark (redesigned)
- [x] Fish_Pit_PennyShark
- [x] Fish_Pit_NightPorter (redesigned)
- [x] Fish_Pit_ScaldShark (redesigned)
- [x] Fish_Pit_Understudy
- [x] Fish_Pit_RatchetShark (redesigned)
- [x] Fish_Pit_EclipseShark (redesigned)
- [x] Fish_Pit_BogeyShark (redesigned)
- [x] Fish_Pit_DeadLetterShark (redesigned)
- [x] Fish_Pit_BarkerShark (redesigned)
- [x] Fish_Pit_TigerShark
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
- [x] Fish_Pit_CutThroatShark
- [x] Fish_Pit_PoisonShark
- [x] Fish_Pit_NeedleShark
- [x] Fish_Pit_TubaShark
- [x] Fish_Pit_PartyLineShark
- [x] Fish_Pit_GuillotineShark
- [x] Fish_Pit_CurtainShark
- [x] Fish_Pit_AlarmShark
- [x] Fish_Pit_BrokerShark
- [x] Fish_Pit_StrikeShark
- [x] Fish_Pit_NightSisterShark
- [x] Fish_Pit_SquallShark
- [x] Fish_Pit_MayorShark
- [x] Fish_Pit_TowTruckShark
- [x] Fish_Pit_AdzeShark
- [x] Fish_Pit_SluiceShark
- [x] Fish_Pit_KilnShark
- [x] Fish_Pit_FarrierShark
- [x] Fish_Pit_DraymanShark
- [x] Fish_Pit_MilkmaidShark
- [x] Fish_Pit_RopemakerShark
- [x] Fish_Pit_QueenShark
- [x] Fish_Pit_PaddleShark
- [x] Fish_Pit_PeregrineShark

### mourningwhale (46, AI showpieces)

- [x] Fish_Pit_Tuskwhale
- [x] Fish_Pit_Beluga
- [x] Fish_Pit_AuroraOrca
- [x] Fish_Pit_SpermWhale
- [x] Fish_Pit_Bowhead
- [x] Fish_Pit_CloudWhale
- [x] Fish_Pit_GhostWhale
- [x] Fish_Pit_BlueWhale
- [x] Fish_Pit_UnclaimedWhale (redesigned)
- [x] Fish_Pit_Diva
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
- [x] Fish_Pit_HotTowelWhale
- [x] Fish_Pit_ApothecaryWhale
- [x] Fish_Pit_BoltWhale
- [x] Fish_Pit_EuphoniumWhale
- [x] Fish_Pit_TrunkCallWhale
- [x] Fish_Pit_BroadsheetWhale
- [x] Fish_Pit_EffigyWhale
- [x] Fish_Pit_EngineWhale
- [x] Fish_Pit_PledgeWhale
- [x] Fish_Pit_PerfectGameWhale
- [x] Fish_Pit_LinenWhale
- [x] Fish_Pit_RainbowWhale
- [x] Fish_Pit_ChainOfOfficeWhale
- [x] Fish_Pit_CharabancWhale
- [x] Fish_Pit_FigureheadWhale
- [x] Fish_Pit_WaterwheelWhale
- [x] Fish_Pit_BottleKilnWhale
- [x] Fish_Pit_ShireWhale
- [x] Fish_Pit_VatWhale
- [x] Fish_Pit_HerdWhale
- [x] Fish_Pit_BellWhale
- [x] Fish_Pit_HiveWhale
- [x] Fish_Pit_PaintedWhale
- [x] Fish_Pit_HomingWhale

## Items

The home gifts, keepsakes, gear, harvests, dishes and floor features (CesspitArt.py), the same way: each one's picture is checked against its description and against the others, and redrawn where it copies another item or no longer matches (many keepsakes come from creatures that were remade, and still show the old creature's shell). A redrawn item's new function goes at the end of CesspitArt.py, before the main block, replacing the old one of the same name. Preview with a contact sheet of the textures; `python3 Source/AudioGen/cloud/CesspitArt.py <function names>` renders them.

Items round 1 (9 Dec): the empty bottle (now upright and clear, its cork beside it) and the reply (a squat brown bottle sealed in dripping red wax), all three looked alike; the footlight lantern and the footlight (now a firefly's glowing belly segments, not a snail shell); the moon shell (now a moon abalone's ear-shaped shell with its row of holes) and the nightlight shell (now an open oyster); the tick timer (now the hinged two-half firefly shell, not a crab's); the postmaster's pouch and the post box (now the pelican's bill and pouch, not a turtle shell); the wishing coin (now dull worn bronze on its edge, unlike the gold bath token); the ticket stub (now narrow and upright, unlike the claim ticket); the interval ice (now lidded, unlike the tub of ices); the letter to the drowned (now an opened, water-stained sheet, unlike the colony's own sealed letter). The bottle from the cesspit was checked and kept.

### Home gifts and keepsakes (145)

- [ ] Hole (OS_PitHole)
- [x] PitBottle (OS_PitBottle)
- [x] PitBottleEmpty (OS_PitBottleEmpty)
- [x] PitBottleReply (OS_PitBottleReply)
- [ ] PitSushiBar (OS_PitSushiBar)
- [ ] PitSushiCounter (OS_PitSushiCounter)
- [ ] PitHotSpring (OS_PitHotSpring)
- [x] PitFootlight (OS_PitFootlight)
- [ ] PitHourglass (OS_PitHourglass)
- [ ] PitMusicBox (OS_PitMusicBox)
- [ ] PitStarLamp (OS_PitStarLamp)
- [x] PitPostBox (OS_PitPostBox)
- [ ] PitSteamOrgan (OS_PitSteamOrgan)
- [ ] PitLighthouseLamp (OS_PitLighthouseLamp)
- [ ] PitDeckchair (OS_PitDeckchair)
- [ ] PitGoldfishBowl (OS_PitGoldfishBowl)
- [ ] PitMenagerieBoard (OS_PitMenagerieBoard)
- [ ] PitLineMap (OS_PitLineMap)
- [ ] PitKeeperTelescope (OS_PitKeeperTelescope)
- [ ] PitProjectorLens (OS_PitProjectorLens)
- [ ] PitNeverGlobe (OS_PitNeverGlobe)
- [ ] PitWateringCan (OS_PitWateringCan)
- [ ] PitSeedTray (OS_PitSeedTray)
- [ ] PitLeaversBook (OS_PitLeaversBook)
- [ ] PitSchoolReport (OS_PitSchoolReport)
- [ ] PitLaundryBasket (OS_PitLaundryBasket)
- [ ] PitSockDrawer (OS_PitSockDrawer)
- [ ] PitGramophone (OS_PitGramophone)
- [ ] PitHomeProjector (OS_PitHomeProjector)
- [ ] PitTill (OS_PitTill)
- [ ] PitGalaCup (OS_PitGalaCup)
- [ ] PitStampFrame (OS_PitStampFrame)
- [ ] PitPickleJar (OS_PitPickleJar)
- [ ] PitSalt (OS_PitSalt)
- [x] PitWishCoin (OS_PitWishCoin)
- [ ] PitFlakes (OS_PitFlakes)
- [ ] PitCuratorLabel (OS_PitCuratorLabel)
- [ ] PitTankKey (OS_PitTankKey)
- [ ] PitClaimTicket (OS_PitClaimTicket)
- [x] PitTicketStub (OS_PitTicketStub)
- [ ] PitLeftBehind (OS_LeftBehind)
- [ ] PitBathSalts (OS_PitBathSalts)
- [ ] PitBathToken (OS_PitBathToken)
- [ ] PitBouquet (OS_PitBouquet)
- [ ] PitGreasepaint (OS_PitGreasepaint)
- [ ] PitProgramme (OS_PitProgramme)
- [x] PitFootlightShell (OS_PitFootlightShell)
- [ ] PitPocketWatch (OS_PitPocketWatch)
- [ ] PitHourglassSand (OS_PitHourglassSand)
- [x] PitTickTimer (OS_PitTickTimer)
- [ ] PitCog (OS_PitCog)
- [ ] PitStarChart (OS_PitStarChart)
- [ ] PitAstronomerEye (OS_PitAstronomerEye)
- [x] PitMoonShell (OS_PitMoonShell)
- [ ] PitGreatStarChart (OS_PitGreatStarChart)
- [ ] PitDrownedBlanket (OS_PitDrownedBlanket)
- [ ] PitNursemaidWhiskers (OS_PitNursemaidWhiskers)
- [x] PitNightlightShell (OS_PitNightlightShell)
- [ ] PitRattle (OS_PitRattle)
- [ ] PitToyBoat (OS_PitToyBoat)
- [x] PitDrownedLetter (OS_PitDrownedLetter)
- [ ] PitOwnLetter (OS_PitOwnLetter)
- [x] PitPostmasterShell (OS_PitPostmasterShell)
- [ ] PitStamp (OS_PitStamp)
- [ ] PitMailbag (OS_PitMailbag)
- [ ] PitGoldfish (OS_PitGoldfish)
- [ ] PitCalliopePipe (OS_PitCalliopePipe)
- [ ] PitFairTicket (OS_PitFairTicket)
- [ ] PitJumboBroom (OS_PitJumboBroom)
- [ ] PitKeeperKeys (OS_PitKeeperKeys)
- [ ] PitMermaidScale (OS_PitMermaidScale)
- [ ] PitParadeDrum (OS_PitParadeDrum)
- [ ] PitPlatformTicket (OS_PitPlatformTicket)
- [ ] PitSeasonTicket (OS_PitSeasonTicket)
- [ ] PitSouvenirGlobe (OS_PitSouvenirGlobe)
- [ ] PitEverCoal (OS_PitEverCoal)
- [ ] PitMoonPiece (OS_PitMoonPiece)
- [ ] PitLostTrunk (OS_PitLostTrunk)
- [ ] PitKeeperLog (OS_PitKeeperLog)
- [ ] PitLensGlass (OS_PitLensGlass)
- [ ] PitFalseLight (OS_PitFalseLight)
- [ ] PitWickLight (OS_PitWickLight)
- [ ] PitLifeguardWhistle (OS_PitLifeguardWhistle)
- [ ] PitHatbox (OS_PitHatbox)
- [ ] PitWarmTowel (OS_PitWarmTowel)
- [ ] PitFilmReel (OS_PitFilmReel)
- [ ] PitRosette (OS_PitRosette)
- [ ] PitWallflowerCard (OS_PitWallflowerCard)
- [ ] PitChandelierDrops (OS_PitChandelierDrops)
- [ ] PitMasqueradeMask (OS_PitMasqueradeMask)
- [ ] PitFloorwalkerBadge (OS_PitFloorwalkerBadge)
- [ ] PitPresent (OS_PitPresent)
- [ ] PitLostThing (OS_PitLostThing)
- [x] PitIntervalIce (OS_PitIntervalIce)
- [ ] PitCaviar (OS_PitCaviar)
- [ ] PitGoldRoe (OS_PitGoldRoe)
- [ ] PitEggs (OS_PitEggs)
- [ ] PitSunflowerSeeds (OS_PitSunflowerSeeds)
- [ ] PitPopcorn (OS_PitPopcorn)
- [ ] PitIcesTub (OS_PitIcesTub)
- [ ] PitToyshopMusicBox (OS_PitToyshopMusicBox)
- [ ] PitLuckyMarble (OS_PitLuckyMarble)
- [ ] PitTeddy (OS_PitTeddy)
- [ ] PitDrownedLoaf (OS_PitDrownedLoaf)
- [ ] PitBakersRoll (OS_PitBakersRoll)
- [ ] PitWeddingCakeSlice (OS_PitWeddingCakeSlice)
- [ ] PitStickyBun (OS_PitStickyBun)
- [ ] PitSourdoughCrock (OS_PitSourdoughCrock)
- [ ] PitPhotograph (OS_PitPhotograph)
- [ ] PitFramedPortrait (OS_PitFramedPortrait)
- [ ] PitStudioCamera (OS_PitStudioCamera)
- [ ] PitRoomKey (OS_PitRoomKey)
- [ ] PitPillowChocolate (OS_PitPillowChocolate)
- [ ] PitServiceBell (OS_PitServiceBell)
- [ ] PitRinkSkates (OS_PitRinkSkates)
- [ ] PitSpeedBadge (OS_PitSpeedBadge)
- [ ] PitMirrorball (OS_PitMirrorball)
- [ ] PitIceCream (OS_PitIceCream)
- [ ] PitSodaFountain (OS_PitSodaFountain)
- [ ] PitLollipop (OS_PitLollipop)
- [ ] PitBarberPole (OS_PitBarberPole)
- [ ] PitRemedy (OS_PitRemedy)
- [ ] PitCarboy (OS_PitCarboy)
- [ ] PitHomeDummy (OS_PitHomeDummy)
- [ ] PitSheetMusic (OS_PitSheetMusic)
- [ ] PitHomeBandstand (OS_PitHomeBandstand)
- [ ] PitHomeTankard (OS_PitHomeTankard)
- [ ] PitHomeLockHorn (OS_PitHomeLockHorn)
- [ ] PitHomeLittleSkep (OS_PitHomeLittleSkep)
- [ ] PitHomeGateBell (OS_PitHomeGateBell)
- [ ] PitHomeCheeseDome (OS_PitHomeCheeseDome)
- [ ] PitHomeHorseshoe (OS_PitHomeHorseshoe)
- [ ] PitHomeHandprintJug (OS_PitHomeHandprintJug)
- [ ] PitHomeCornDolly (OS_PitHomeCornDolly)
- [ ] PitHomeShipInBottle (OS_PitHomeShipInBottle)
- [ ] PitHomePumpGlobe (OS_PitHomePumpGlobe)
- [ ] PitHomeTownClock (OS_PitHomeTownClock)
- [ ] PitHomeBarometer (OS_PitHomeBarometer)
- [ ] PitHomeNightLamp (OS_PitHomeNightLamp)
- [ ] PitHomeSkittles (OS_PitHomeSkittles)
- [ ] PitHomeKeys (OS_PitHomeKeys)
- [ ] PitHomeFireBell (OS_PitHomeFireBell)
- [ ] PitHomeFigure (OS_PitHomeFigure)
- [ ] PitHomePress (OS_PitHomePress)
- [ ] PitHomeTelephone (OS_PitHomeTelephone)

### Gear (9)

- [ ] Gear/OS_PitBladder (OS_PitBladder)
- [ ] Gear/OS_PitTank (OS_PitTank)
- [ ] Gear/OS_PitHelmet (OS_PitHelmet)
- [ ] Gear/OS_PitSuitGarden (OS_PitSuitGarden)
- [ ] Gear/OS_PitSuitDeep (OS_PitSuitDeep)
- [ ] Gear/OS_PitSuitAbyss (OS_PitSuitAbyss)
- [ ] Gear/OS_PitLinerHeated (OS_PitLinerHeated)
- [ ] Gear/OS_PitLinerCooled (OS_PitLinerCooled)
- [ ] Gear/OS_PitCharm (OS_PitCharm)

### Plants (8)

- [ ] Plants/BellKelp (OS_PitPlant_BellKelp)
- [ ] Plants/GlassKelp (OS_PitPlant_GlassKelp)
- [ ] Plants/SnowAnemone (OS_PitPlant_SnowAnemone)
- [ ] Plants/SmokeFern (OS_PitPlant_SmokeFern)
- [ ] Plants/InkMoss (OS_PitPlant_InkMoss)
- [ ] Plants/ChoirLily (OS_PitPlant_ChoirLily)
- [ ] Plants/MirrorPearlweed (OS_PitPlant_MirrorPearlweed)
- [ ] Plants/DeepLantern (OS_PitPlant_DeepLantern)

### Harvest (8)

- [ ] Harvest/BellKelp (OS_PitHarvest_BellKelp)
- [ ] Harvest/GlassKelp (OS_PitHarvest_GlassKelp)
- [ ] Harvest/SnowAnemone (OS_PitHarvest_SnowAnemone)
- [ ] Harvest/SmokeFern (OS_PitHarvest_SmokeFern)
- [ ] Harvest/InkMoss (OS_PitHarvest_InkMoss)
- [ ] Harvest/ChoirLily (OS_PitHarvest_ChoirLily)
- [ ] Harvest/MirrorPearlweed (OS_PitHarvest_MirrorPearlweed)
- [ ] Harvest/DeepLantern (OS_PitHarvest_DeepLantern)

### Features (three drawings each) (91)

- [ ] Features/Galloper (OS_PitFeature_Galloper)
- [ ] Features/Chandelier (OS_PitFeature_Chandelier)
- [ ] Features/CoralHead (OS_PitFeature_CoralHead)
- [ ] Features/KelpTrunk (OS_PitFeature_KelpTrunk)
- [ ] Features/IcePillar (OS_PitFeature_IcePillar)
- [ ] Features/Column (OS_PitFeature_Column)
- [ ] Features/Rib (OS_PitFeature_Rib)
- [ ] Features/Brinicle (OS_PitFeature_Brinicle)
- [ ] Features/AmberStone (OS_PitFeature_AmberStone)
- [ ] Features/AuroraCrystal (OS_PitFeature_AuroraCrystal)
- [ ] Features/GlassShard (OS_PitFeature_GlassShard)
- [ ] Features/SulphurChimney (OS_PitFeature_SulphurChimney)
- [ ] Features/TarBones (OS_PitFeature_TarBones)
- [ ] Features/Wreck (OS_PitFeature_Wreck)
- [ ] Features/Siphon (OS_PitFeature_Siphon)
- [ ] Features/GlassSponge (OS_PitFeature_GlassSponge)
- [ ] Features/Tentacle (OS_PitFeature_Tentacle)
- [ ] Features/Clam (OS_PitFeature_Clam)
- [ ] Features/Prism (OS_PitFeature_Prism)
- [ ] Features/Fossil (OS_PitFeature_Fossil)
- [ ] Features/Starstone (OS_PitFeature_Starstone)
- [ ] Features/Tooth (OS_PitFeature_Tooth)
- [ ] Features/Bookshelf (OS_PitFeature_Bookshelf)
- [ ] Features/DivingBell (OS_PitFeature_DivingBell)
- [ ] Features/EggTree (OS_PitFeature_EggTree)
- [ ] Features/Keel (OS_PitFeature_Keel)
- [ ] Features/Lash (OS_PitFeature_Lash)
- [ ] Features/Stove (OS_PitFeature_Stove)
- [ ] Features/RecipeShelf (OS_PitFeature_RecipeShelf)
- [ ] Features/PaleCook (OS_PitFeature_PaleCook)
- [ ] Features/SaltPillar (OS_PitFeature_SaltPillar)
- [ ] Features/WellBucket (OS_PitFeature_WellBucket)
- [ ] Features/DryTank (OS_PitFeature_DryTank)
- [ ] Features/LostShelf (OS_PitFeature_LostShelf)
- [ ] Features/HotPool (OS_PitFeature_HotPool)
- [ ] Features/Furnace (OS_PitFeature_Furnace)
- [ ] Features/Stage (OS_PitFeature_Stage)
- [ ] Features/Mainspring (OS_PitFeature_Mainspring)
- [ ] Features/Telescope (OS_PitFeature_Telescope)
- [ ] Features/Cradle (OS_PitFeature_Cradle)
- [ ] Features/Pigeonholes (OS_PitFeature_Pigeonholes)
- [ ] Features/Cage (OS_PitFeature_Cage)
- [ ] Features/Departures (OS_PitFeature_Departures)
- [ ] Features/SpiralStair (OS_PitFeature_SpiralStair)
- [ ] Features/DivingBoard (OS_PitFeature_DivingBoard)
- [ ] Features/SchoolBell (OS_PitFeature_SchoolBell)
- [ ] Features/Blackboard (OS_PitFeature_Blackboard)
- [ ] Features/WashingMachine (OS_PitFeature_WashingMachine)
- [ ] Features/GiltMirror (OS_PitFeature_GiltMirror)
- [ ] Features/StarProjector (OS_PitFeature_StarProjector)
- [ ] Features/Escalator (OS_PitFeature_Escalator)
- [ ] Features/GlassFlower (OS_PitFeature_GlassFlower)
- [ ] Features/Statue (OS_PitFeature_Statue)
- [ ] Features/PottingBench (OS_PitFeature_PottingBench)
- [ ] Features/GardenShed (OS_PitFeature_GardenShed)
- [ ] Features/Sunflower (OS_PitFeature_Sunflower)
- [ ] Features/CinemaSeats (OS_PitFeature_CinemaSeats)
- [ ] Features/ToyShelf (OS_PitFeature_ToyShelf)
- [ ] Features/RockingHorse (OS_PitFeature_RockingHorse)
- [ ] Features/FortuneTeller (OS_PitFeature_FortuneTeller)
- [ ] Features/DollsHouse (OS_PitFeature_DollsHouse)
- [ ] Features/BakersOven (OS_PitFeature_BakersOven)
- [ ] Features/PortraitCamera (OS_PitFeature_PortraitCamera)
- [ ] Features/FrontDesk (OS_PitFeature_FrontDesk)
- [ ] Features/SkateHire (OS_PitFeature_SkateHire)
- [ ] Features/IceCreamCounter (OS_PitFeature_IceCreamCounter)
- [ ] Features/BarberChair (OS_PitFeature_BarberChair)
- [ ] Features/DispensingCounter (OS_PitFeature_DispensingCounter)
- [ ] Features/CuttingTable (OS_PitFeature_CuttingTable)
- [ ] Features/TailorsDummy (OS_PitTailorsDummy)
- [ ] Features/Bandstand (OS_PitFeature_Bandstand)
- [ ] Features/BowlingLane (OS_PitFeature_BowlingLane)
- [ ] Features/WardBed (OS_PitFeature_WardBed)
- [ ] Features/InstrumentScreen (OS_PitFeature_InstrumentScreen)
- [ ] Features/Anvil (OS_PitFeature_Anvil)
- [ ] Features/BottleKiln (OS_PitFeature_BottleKiln)
- [ ] Features/Millstones (OS_PitFeature_Millstones)
- [ ] Features/Slipway (OS_PitFeature_Slipway)
- [ ] Features/PetrolPump (OS_PitFeature_PetrolPump)
- [ ] Features/Noticeboard (OS_PitFeature_Noticeboard)
- [ ] Features/PawnCounter (OS_PitFeature_PawnCounter)
- [ ] Features/Cask (OS_PitFeature_Cask)
- [ ] Features/CheesePress (OS_PitFeature_CheesePress)
- [ ] Features/RopeCoil (OS_PitFeature_RopeCoil)
- [ ] Features/Skep (OS_PitFeature_Skep)
- [ ] Features/LockGate (OS_PitFeature_LockGate)
- [ ] Features/Dovecote (OS_PitFeature_Dovecote)
- [ ] Features/FireEngine (OS_PitFeature_FireEngine)
- [ ] Features/WaxFigure (OS_PitFeature_WaxFigure)
- [ ] Features/PrintingPress (OS_PitFeature_PrintingPress)
- [ ] Features/Switchboard (OS_PitFeature_Switchboard)

### Dishes (17)

- [ ] Dishes/PitDish1 (OS_PitDish_Pattern_1)
- [ ] Dishes/PitDish2 (OS_PitDish_Pattern_2)
- [ ] Dishes/PitDish3 (OS_PitDish_Pattern_3)
- [ ] Dishes/PlantBellSalad (OS_PitPlantDish_BellSalad)
- [ ] Dishes/PlantAnemoneSorbet (OS_PitPlantDish_AnemoneSorbet)
- [ ] Dishes/PlantFernRolls (OS_PitPlantDish_FernRolls)
- [ ] Dishes/PlantLilyBroth (OS_PitPlantDish_LilyBroth)
- [ ] Dishes/PlantLanternFritters (OS_PitPlantDish_LanternFritters)
- [ ] Dishes/SaltBaked (OS_PitSaltBaked)
- [ ] Dishes/GeneralChowder (OS_PitGeneral_Chowder)
- [ ] Dishes/GeneralHandRolls (OS_PitGeneral_HandRolls)
- [ ] Dishes/GeneralLayerPlatter (OS_PitGeneral_LayerPlatter)
- [ ] Dishes/GeneralHotPot (OS_PitGeneral_HotPot)
- [ ] Dishes/GeneralUnbottomStew (OS_PitGeneral_UnbottomStew)
- [ ] Dishes/GeneralOmakase (OS_PitGeneral_Omakase)
- [ ] Dishes/GeneralCuredFillet (OS_PitGeneral_CuredFillet)
- [ ] Dishes/GeneralWholePit (OS_PitGeneral_WholePit)
