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

Items done: 278 of 278 (see Items, at the end).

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

Items round 2 (9 Dec): every home gift and keepsake checked against its description and against the others on contact sheets. Redrawn: the rattle box (a square pink boxfish skin, not a ball), the wick-light (a charred curl of stick with a flame, not a candle in a sconce), the greasepaint (tawny and black, the margay understudy's colours, not pink), the mother's roe (a round glass pot with its lid thrown back, not the caviar's jar in gold), the ropewalk gate bell (a small bronze bell on an iron scroll bracket off a gatepost, with a long laid-up rope, unlike the fire bell) and the barometer (a big round brass dial on a round mount, unlike the town clock). Kept after a closer look: the sushi bar and counter (alike only when shrunk: lanterns and plates on one, fish on ice, a board and a rice bowl on the other), the two star charts, the star lamp and projector lens, the two music boxes and the two key rings. The home gifts and keepsakes are done.

Items round 3 (9 Dec): the gear, plants and harvests. The three suits and two liners were one body outline in five tints (they are greys, tinted by the defs' colours); each now has its own from its description: the garden suit loose canvas with a collar ring and steel bands at the joints, the deep suit a ribbed barrel with short thick limbs and a porthole, the abyss suit dark overlapping plates round a glowing pump-heart with tubes down the limbs, the heated liner thin and close with zigzag wires and a battery, the cooled liner thin with shining tubes and a fin at the back. The bladder, tank, helmet and pressure charm were checked and kept. The eight harvests were the growing plant shrunk; each is now a heap of what it gives (golden bell floats, clear ribbons, the white anemone heart, curled glowing fern tips, a violet-specked moss cushion, chestnut-like lily bulbs, silver pearls, glowing teal bulbs). The eight plants were checked and kept.

Items round 4 (9 Dec), the last: the dishes and the floor features. Two dishes no longer matched their descriptions and are redrawn: the choir lily broth (now a clear broth with pale petals and silver pearls, not a creamy one with purple bits) and the smoke fern rolls (now black ink-moss rolls with glowing orange fern tips and sear marks, unlike the imagined dish's slate of sashimi). The other fifteen dishes were checked and kept. The ninety-one floor features (three drawings each) were checked on contact sheets: each is its own object, and none shows a creature that has since been remade; the counters and shelves share wood but not what is on them. Kept. **The art overhaul is finished: every creature and every item has its own picture.** The cesspit feature rounds can resume (the pigeon loft, round 1115).

### Home gifts and keepsakes (145)

- [x] Hole (OS_PitHole)
- [x] PitBottle (OS_PitBottle)
- [x] PitBottleEmpty (OS_PitBottleEmpty)
- [x] PitBottleReply (OS_PitBottleReply)
- [x] PitSushiBar (OS_PitSushiBar)
- [x] PitSushiCounter (OS_PitSushiCounter)
- [x] PitHotSpring (OS_PitHotSpring)
- [x] PitFootlight (OS_PitFootlight)
- [x] PitHourglass (OS_PitHourglass)
- [x] PitMusicBox (OS_PitMusicBox)
- [x] PitStarLamp (OS_PitStarLamp)
- [x] PitPostBox (OS_PitPostBox)
- [x] PitSteamOrgan (OS_PitSteamOrgan)
- [x] PitLighthouseLamp (OS_PitLighthouseLamp)
- [x] PitDeckchair (OS_PitDeckchair)
- [x] PitGoldfishBowl (OS_PitGoldfishBowl)
- [x] PitMenagerieBoard (OS_PitMenagerieBoard)
- [x] PitLineMap (OS_PitLineMap)
- [x] PitKeeperTelescope (OS_PitKeeperTelescope)
- [x] PitProjectorLens (OS_PitProjectorLens)
- [x] PitNeverGlobe (OS_PitNeverGlobe)
- [x] PitWateringCan (OS_PitWateringCan)
- [x] PitSeedTray (OS_PitSeedTray)
- [x] PitLeaversBook (OS_PitLeaversBook)
- [x] PitSchoolReport (OS_PitSchoolReport)
- [x] PitLaundryBasket (OS_PitLaundryBasket)
- [x] PitSockDrawer (OS_PitSockDrawer)
- [x] PitGramophone (OS_PitGramophone)
- [x] PitHomeProjector (OS_PitHomeProjector)
- [x] PitTill (OS_PitTill)
- [x] PitGalaCup (OS_PitGalaCup)
- [x] PitStampFrame (OS_PitStampFrame)
- [x] PitPickleJar (OS_PitPickleJar)
- [x] PitSalt (OS_PitSalt)
- [x] PitWishCoin (OS_PitWishCoin)
- [x] PitFlakes (OS_PitFlakes)
- [x] PitCuratorLabel (OS_PitCuratorLabel)
- [x] PitTankKey (OS_PitTankKey)
- [x] PitClaimTicket (OS_PitClaimTicket)
- [x] PitTicketStub (OS_PitTicketStub)
- [x] PitLeftBehind (OS_LeftBehind)
- [x] PitBathSalts (OS_PitBathSalts)
- [x] PitBathToken (OS_PitBathToken)
- [x] PitBouquet (OS_PitBouquet)
- [x] PitGreasepaint (OS_PitGreasepaint)
- [x] PitProgramme (OS_PitProgramme)
- [x] PitFootlightShell (OS_PitFootlightShell)
- [x] PitPocketWatch (OS_PitPocketWatch)
- [x] PitHourglassSand (OS_PitHourglassSand)
- [x] PitTickTimer (OS_PitTickTimer)
- [x] PitCog (OS_PitCog)
- [x] PitStarChart (OS_PitStarChart)
- [x] PitAstronomerEye (OS_PitAstronomerEye)
- [x] PitMoonShell (OS_PitMoonShell)
- [x] PitGreatStarChart (OS_PitGreatStarChart)
- [x] PitDrownedBlanket (OS_PitDrownedBlanket)
- [x] PitNursemaidWhiskers (OS_PitNursemaidWhiskers)
- [x] PitNightlightShell (OS_PitNightlightShell)
- [x] PitRattle (OS_PitRattle)
- [x] PitToyBoat (OS_PitToyBoat)
- [x] PitDrownedLetter (OS_PitDrownedLetter)
- [x] PitOwnLetter (OS_PitOwnLetter)
- [x] PitPostmasterShell (OS_PitPostmasterShell)
- [x] PitStamp (OS_PitStamp)
- [x] PitMailbag (OS_PitMailbag)
- [x] PitGoldfish (OS_PitGoldfish)
- [x] PitCalliopePipe (OS_PitCalliopePipe)
- [x] PitFairTicket (OS_PitFairTicket)
- [x] PitJumboBroom (OS_PitJumboBroom)
- [x] PitKeeperKeys (OS_PitKeeperKeys)
- [x] PitMermaidScale (OS_PitMermaidScale)
- [x] PitParadeDrum (OS_PitParadeDrum)
- [x] PitPlatformTicket (OS_PitPlatformTicket)
- [x] PitSeasonTicket (OS_PitSeasonTicket)
- [x] PitSouvenirGlobe (OS_PitSouvenirGlobe)
- [x] PitEverCoal (OS_PitEverCoal)
- [x] PitMoonPiece (OS_PitMoonPiece)
- [x] PitLostTrunk (OS_PitLostTrunk)
- [x] PitKeeperLog (OS_PitKeeperLog)
- [x] PitLensGlass (OS_PitLensGlass)
- [x] PitFalseLight (OS_PitFalseLight)
- [x] PitWickLight (OS_PitWickLight)
- [x] PitLifeguardWhistle (OS_PitLifeguardWhistle)
- [x] PitHatbox (OS_PitHatbox)
- [x] PitWarmTowel (OS_PitWarmTowel)
- [x] PitFilmReel (OS_PitFilmReel)
- [x] PitRosette (OS_PitRosette)
- [x] PitWallflowerCard (OS_PitWallflowerCard)
- [x] PitChandelierDrops (OS_PitChandelierDrops)
- [x] PitMasqueradeMask (OS_PitMasqueradeMask)
- [x] PitFloorwalkerBadge (OS_PitFloorwalkerBadge)
- [x] PitPresent (OS_PitPresent)
- [x] PitLostThing (OS_PitLostThing)
- [x] PitIntervalIce (OS_PitIntervalIce)
- [x] PitCaviar (OS_PitCaviar)
- [x] PitGoldRoe (OS_PitGoldRoe)
- [x] PitEggs (OS_PitEggs)
- [x] PitSunflowerSeeds (OS_PitSunflowerSeeds)
- [x] PitPopcorn (OS_PitPopcorn)
- [x] PitIcesTub (OS_PitIcesTub)
- [x] PitToyshopMusicBox (OS_PitToyshopMusicBox)
- [x] PitLuckyMarble (OS_PitLuckyMarble)
- [x] PitTeddy (OS_PitTeddy)
- [x] PitDrownedLoaf (OS_PitDrownedLoaf)
- [x] PitBakersRoll (OS_PitBakersRoll)
- [x] PitWeddingCakeSlice (OS_PitWeddingCakeSlice)
- [x] PitStickyBun (OS_PitStickyBun)
- [x] PitSourdoughCrock (OS_PitSourdoughCrock)
- [x] PitPhotograph (OS_PitPhotograph)
- [x] PitFramedPortrait (OS_PitFramedPortrait)
- [x] PitStudioCamera (OS_PitStudioCamera)
- [x] PitRoomKey (OS_PitRoomKey)
- [x] PitPillowChocolate (OS_PitPillowChocolate)
- [x] PitServiceBell (OS_PitServiceBell)
- [x] PitRinkSkates (OS_PitRinkSkates)
- [x] PitSpeedBadge (OS_PitSpeedBadge)
- [x] PitMirrorball (OS_PitMirrorball)
- [x] PitIceCream (OS_PitIceCream)
- [x] PitSodaFountain (OS_PitSodaFountain)
- [x] PitLollipop (OS_PitLollipop)
- [x] PitBarberPole (OS_PitBarberPole)
- [x] PitRemedy (OS_PitRemedy)
- [x] PitCarboy (OS_PitCarboy)
- [x] PitHomeDummy (OS_PitHomeDummy)
- [x] PitSheetMusic (OS_PitSheetMusic)
- [x] PitHomeBandstand (OS_PitHomeBandstand)
- [x] PitHomeTankard (OS_PitHomeTankard)
- [x] PitHomeLockHorn (OS_PitHomeLockHorn)
- [x] PitHomeLittleSkep (OS_PitHomeLittleSkep)
- [x] PitHomeGateBell (OS_PitHomeGateBell)
- [x] PitHomeCheeseDome (OS_PitHomeCheeseDome)
- [x] PitHomeHorseshoe (OS_PitHomeHorseshoe)
- [x] PitHomeHandprintJug (OS_PitHomeHandprintJug)
- [x] PitHomeCornDolly (OS_PitHomeCornDolly)
- [x] PitHomeShipInBottle (OS_PitHomeShipInBottle)
- [x] PitHomePumpGlobe (OS_PitHomePumpGlobe)
- [x] PitHomeTownClock (OS_PitHomeTownClock)
- [x] PitHomeBarometer (OS_PitHomeBarometer)
- [x] PitHomeNightLamp (OS_PitHomeNightLamp)
- [x] PitHomeSkittles (OS_PitHomeSkittles)
- [x] PitHomeKeys (OS_PitHomeKeys)
- [x] PitHomeFireBell (OS_PitHomeFireBell)
- [x] PitHomeFigure (OS_PitHomeFigure)
- [x] PitHomePress (OS_PitHomePress)
- [x] PitHomeTelephone (OS_PitHomeTelephone)

### Gear (9)

- [x] Gear/OS_PitBladder (OS_PitBladder)
- [x] Gear/OS_PitTank (OS_PitTank)
- [x] Gear/OS_PitHelmet (OS_PitHelmet)
- [x] Gear/OS_PitSuitGarden (OS_PitSuitGarden)
- [x] Gear/OS_PitSuitDeep (OS_PitSuitDeep)
- [x] Gear/OS_PitSuitAbyss (OS_PitSuitAbyss)
- [x] Gear/OS_PitLinerHeated (OS_PitLinerHeated)
- [x] Gear/OS_PitLinerCooled (OS_PitLinerCooled)
- [x] Gear/OS_PitCharm (OS_PitCharm)

### Plants (8)

- [x] Plants/BellKelp (OS_PitPlant_BellKelp)
- [x] Plants/GlassKelp (OS_PitPlant_GlassKelp)
- [x] Plants/SnowAnemone (OS_PitPlant_SnowAnemone)
- [x] Plants/SmokeFern (OS_PitPlant_SmokeFern)
- [x] Plants/InkMoss (OS_PitPlant_InkMoss)
- [x] Plants/ChoirLily (OS_PitPlant_ChoirLily)
- [x] Plants/MirrorPearlweed (OS_PitPlant_MirrorPearlweed)
- [x] Plants/DeepLantern (OS_PitPlant_DeepLantern)

### Harvest (8)

- [x] Harvest/BellKelp (OS_PitHarvest_BellKelp)
- [x] Harvest/GlassKelp (OS_PitHarvest_GlassKelp)
- [x] Harvest/SnowAnemone (OS_PitHarvest_SnowAnemone)
- [x] Harvest/SmokeFern (OS_PitHarvest_SmokeFern)
- [x] Harvest/InkMoss (OS_PitHarvest_InkMoss)
- [x] Harvest/ChoirLily (OS_PitHarvest_ChoirLily)
- [x] Harvest/MirrorPearlweed (OS_PitHarvest_MirrorPearlweed)
- [x] Harvest/DeepLantern (OS_PitHarvest_DeepLantern)

### Features (three drawings each) (91)

- [x] Features/Galloper (OS_PitFeature_Galloper)
- [x] Features/Chandelier (OS_PitFeature_Chandelier)
- [x] Features/CoralHead (OS_PitFeature_CoralHead)
- [x] Features/KelpTrunk (OS_PitFeature_KelpTrunk)
- [x] Features/IcePillar (OS_PitFeature_IcePillar)
- [x] Features/Column (OS_PitFeature_Column)
- [x] Features/Rib (OS_PitFeature_Rib)
- [x] Features/Brinicle (OS_PitFeature_Brinicle)
- [x] Features/AmberStone (OS_PitFeature_AmberStone)
- [x] Features/AuroraCrystal (OS_PitFeature_AuroraCrystal)
- [x] Features/GlassShard (OS_PitFeature_GlassShard)
- [x] Features/SulphurChimney (OS_PitFeature_SulphurChimney)
- [x] Features/TarBones (OS_PitFeature_TarBones)
- [x] Features/Wreck (OS_PitFeature_Wreck)
- [x] Features/Siphon (OS_PitFeature_Siphon)
- [x] Features/GlassSponge (OS_PitFeature_GlassSponge)
- [x] Features/Tentacle (OS_PitFeature_Tentacle)
- [x] Features/Clam (OS_PitFeature_Clam)
- [x] Features/Prism (OS_PitFeature_Prism)
- [x] Features/Fossil (OS_PitFeature_Fossil)
- [x] Features/Starstone (OS_PitFeature_Starstone)
- [x] Features/Tooth (OS_PitFeature_Tooth)
- [x] Features/Bookshelf (OS_PitFeature_Bookshelf)
- [x] Features/DivingBell (OS_PitFeature_DivingBell)
- [x] Features/EggTree (OS_PitFeature_EggTree)
- [x] Features/Keel (OS_PitFeature_Keel)
- [x] Features/Lash (OS_PitFeature_Lash)
- [x] Features/Stove (OS_PitFeature_Stove)
- [x] Features/RecipeShelf (OS_PitFeature_RecipeShelf)
- [x] Features/PaleCook (OS_PitFeature_PaleCook)
- [x] Features/SaltPillar (OS_PitFeature_SaltPillar)
- [x] Features/WellBucket (OS_PitFeature_WellBucket)
- [x] Features/DryTank (OS_PitFeature_DryTank)
- [x] Features/LostShelf (OS_PitFeature_LostShelf)
- [x] Features/HotPool (OS_PitFeature_HotPool)
- [x] Features/Furnace (OS_PitFeature_Furnace)
- [x] Features/Stage (OS_PitFeature_Stage)
- [x] Features/Mainspring (OS_PitFeature_Mainspring)
- [x] Features/Telescope (OS_PitFeature_Telescope)
- [x] Features/Cradle (OS_PitFeature_Cradle)
- [x] Features/Pigeonholes (OS_PitFeature_Pigeonholes)
- [x] Features/Cage (OS_PitFeature_Cage)
- [x] Features/Departures (OS_PitFeature_Departures)
- [x] Features/SpiralStair (OS_PitFeature_SpiralStair)
- [x] Features/DivingBoard (OS_PitFeature_DivingBoard)
- [x] Features/SchoolBell (OS_PitFeature_SchoolBell)
- [x] Features/Blackboard (OS_PitFeature_Blackboard)
- [x] Features/WashingMachine (OS_PitFeature_WashingMachine)
- [x] Features/GiltMirror (OS_PitFeature_GiltMirror)
- [x] Features/StarProjector (OS_PitFeature_StarProjector)
- [x] Features/Escalator (OS_PitFeature_Escalator)
- [x] Features/GlassFlower (OS_PitFeature_GlassFlower)
- [x] Features/Statue (OS_PitFeature_Statue)
- [x] Features/PottingBench (OS_PitFeature_PottingBench)
- [x] Features/GardenShed (OS_PitFeature_GardenShed)
- [x] Features/Sunflower (OS_PitFeature_Sunflower)
- [x] Features/CinemaSeats (OS_PitFeature_CinemaSeats)
- [x] Features/ToyShelf (OS_PitFeature_ToyShelf)
- [x] Features/RockingHorse (OS_PitFeature_RockingHorse)
- [x] Features/FortuneTeller (OS_PitFeature_FortuneTeller)
- [x] Features/DollsHouse (OS_PitFeature_DollsHouse)
- [x] Features/BakersOven (OS_PitFeature_BakersOven)
- [x] Features/PortraitCamera (OS_PitFeature_PortraitCamera)
- [x] Features/FrontDesk (OS_PitFeature_FrontDesk)
- [x] Features/SkateHire (OS_PitFeature_SkateHire)
- [x] Features/IceCreamCounter (OS_PitFeature_IceCreamCounter)
- [x] Features/BarberChair (OS_PitFeature_BarberChair)
- [x] Features/DispensingCounter (OS_PitFeature_DispensingCounter)
- [x] Features/CuttingTable (OS_PitFeature_CuttingTable)
- [x] Features/TailorsDummy (OS_PitTailorsDummy)
- [x] Features/Bandstand (OS_PitFeature_Bandstand)
- [x] Features/BowlingLane (OS_PitFeature_BowlingLane)
- [x] Features/WardBed (OS_PitFeature_WardBed)
- [x] Features/InstrumentScreen (OS_PitFeature_InstrumentScreen)
- [x] Features/Anvil (OS_PitFeature_Anvil)
- [x] Features/BottleKiln (OS_PitFeature_BottleKiln)
- [x] Features/Millstones (OS_PitFeature_Millstones)
- [x] Features/Slipway (OS_PitFeature_Slipway)
- [x] Features/PetrolPump (OS_PitFeature_PetrolPump)
- [x] Features/Noticeboard (OS_PitFeature_Noticeboard)
- [x] Features/PawnCounter (OS_PitFeature_PawnCounter)
- [x] Features/Cask (OS_PitFeature_Cask)
- [x] Features/CheesePress (OS_PitFeature_CheesePress)
- [x] Features/RopeCoil (OS_PitFeature_RopeCoil)
- [x] Features/Skep (OS_PitFeature_Skep)
- [x] Features/LockGate (OS_PitFeature_LockGate)
- [x] Features/Dovecote (OS_PitFeature_Dovecote)
- [x] Features/FireEngine (OS_PitFeature_FireEngine)
- [x] Features/WaxFigure (OS_PitFeature_WaxFigure)
- [x] Features/PrintingPress (OS_PitFeature_PrintingPress)
- [x] Features/Switchboard (OS_PitFeature_Switchboard)

### Dishes (17)

- [x] Dishes/PitDish1 (OS_PitDish_Pattern_1)
- [x] Dishes/PitDish2 (OS_PitDish_Pattern_2)
- [x] Dishes/PitDish3 (OS_PitDish_Pattern_3)
- [x] Dishes/PlantBellSalad (OS_PitPlantDish_BellSalad)
- [x] Dishes/PlantAnemoneSorbet (OS_PitPlantDish_AnemoneSorbet)
- [x] Dishes/PlantFernRolls (OS_PitPlantDish_FernRolls)
- [x] Dishes/PlantLilyBroth (OS_PitPlantDish_LilyBroth)
- [x] Dishes/PlantLanternFritters (OS_PitPlantDish_LanternFritters)
- [x] Dishes/SaltBaked (OS_PitSaltBaked)
- [x] Dishes/GeneralChowder (OS_PitGeneral_Chowder)
- [x] Dishes/GeneralHandRolls (OS_PitGeneral_HandRolls)
- [x] Dishes/GeneralLayerPlatter (OS_PitGeneral_LayerPlatter)
- [x] Dishes/GeneralHotPot (OS_PitGeneral_HotPot)
- [x] Dishes/GeneralUnbottomStew (OS_PitGeneral_UnbottomStew)
- [x] Dishes/GeneralOmakase (OS_PitGeneral_Omakase)
- [x] Dishes/GeneralCuredFillet (OS_PitGeneral_CuredFillet)
- [x] Dishes/GeneralWholePit (OS_PitGeneral_WholePit)
