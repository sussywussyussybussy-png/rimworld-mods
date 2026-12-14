// THE CESSPIT'S CREATURES THAT ARE NOT FISH: crabs, octopuses, jellyfish, turtles, seals, whales, serpents, and things
// from seas older than fish (ammonites, sea scorpions, long-necked reptiles).
//
// Each is made the same way as a fish (FishKinds.cs): an item, Fish_Pit_<Name>, which is what it butchers into and
// cooks as, and from it an animal of its own. What is different is only:
//  - THE PICTURE. Fish are drawn by FishArt; these have body plans of their own and are drawn by
//    Source/AudioGen/cloud/CreatureArt.py, their three views shipped in Textures/OpenSeas/FishAnimal.
//  - WHAT THEY HIT WITH: a claw, a sting, a beak, flippers, fangs, not a fish's bite.
//  - WHERE THEY LIVE: the seasonal biomes' rosters (PitBiomes.cs), by day or by night.
//
// Not tested in the game. C# 5.
using System.Collections.Generic;

namespace OpenSeas
{
    public static class PitCreatures
    {
        // Every creature whose three views are shipped.
        static readonly HashSet<string> drawn = new HashSet<string>
        {
            "Fish_Pit_CoralbackCrab", "Fish_Pit_LamplighterOctopus", "Fish_Pit_LanternJelly", "Fish_Pit_FrostshellTurtle",
            "Fish_Pit_KelpSeal", "Fish_Pit_MourningWhale", "Fish_Pit_RimeSerpent", "Fish_Pit_AmberAmmonite",
            "Fish_Pit_IronclawScorpion", "Fish_Pit_AuroraLongneck",
            "Fish_Pit_MoonCuttle", "Fish_Pit_GhostShrimp", "Fish_Pit_ChoirSpider", "Fish_Pit_MirrorStar", "Fish_Pit_UnbottomWyrm", "Fish_Pit_NightMoray", "Fish_Pit_KelpDragon", "Fish_Pit_FrostKrill", "Fish_Pit_CobbleCrab", "Fish_Pit_GraveHag", "Fish_Pit_AuroraStar",
            "Fish_Pit_CinderCrab", "Fish_Pit_LavaNewt", "Fish_Pit_TarBeetle", "Fish_Pit_TarCroc", "Fish_Pit_BrimstoneShrimp", "Fish_Pit_SulphurBell",
            "Fish_Pit_VeilJelly", "Fish_Pit_CloakSquid", "Fish_Pit_BrineShrimp", "Fish_Pit_BrineLeech", "Fish_Pit_LatticeCrab", "Fish_Pit_GlassOctopus", "Fish_Pit_BarnacleTurtle", "Fish_Pit_WreckConger", "Fish_Pit_Krakenling", "Fish_Pit_Kraken", "Fish_Pit_PearlStar", "Fish_Pit_Nautilus",
            "Fish_Pit_MantisShrimp", "Fish_Pit_CombJelly", "Fish_Pit_Trilobite", "Fish_Pit_Mosasaur", "Fish_Pit_CometCrab", "Fish_Pit_StarWhale", "Fish_Pit_LanternThief", "Fish_Pit_Stormwing", "Fish_Pit_Cantor", "Fish_Pit_Lightcatcher", "Fish_Pit_PitchWyrm", "Fish_Pit_Smasher", "Fish_Pit_Shroud", "Fish_Pit_Vesper", "Fish_Pit_Clearblood", "Fish_Pit_Fleeceworm", "Fish_Pit_Skygazer", "Fish_Pit_Barrenmaker", "Fish_Pit_CinderIguana", "Fish_Pit_Chainmother", "Fish_Pit_Quern", "Fish_Pit_Glory", "Fish_Pit_Undertaker", "Fish_Pit_OldFourlegs", "Fish_Pit_Widower", "Fish_Pit_Tongue", "Fish_Pit_Groundskeeper", "Fish_Pit_Skyhorn", "Fish_Pit_Sounder", "Fish_Pit_RoadMother", "Fish_Pit_Bloodletter", "Fish_Pit_Shusher", "Fish_Pit_Midnight", "Fish_Pit_OldBlue", "Fish_Pit_LastExpress", "Fish_Pit_OldLight", "Fish_Pit_Knell", "Fish_Pit_Showcase", "Fish_Pit_OldSoak", "Fish_Pit_HighDiver", "Fish_Pit_LeadingLady", "Fish_Pit_PaintedMare", "Fish_Pit_OrchardFather", "Fish_Pit_Chaperone", "Fish_Pit_Mourner", "Fish_Pit_Bishop", "Fish_Pit_Glazier", "Fish_Pit_Swallow", "Fish_Pit_Unclaimed", "Fish_Pit_Firmament", "Fish_Pit_OldBogey", "Fish_Pit_ReturnToSender", "Fish_Pit_GrottoBull", "Fish_Pit_Ironfoot", "Fish_Pit_AmberSleeper", "Fish_Pit_WreckBorer", "Fish_Pit_LashViper", "Fish_Pit_SteepleCrab", "Fish_Pit_OldJaw", "Fish_Pit_Listener", "Fish_Pit_ZodiacRay", "Fish_Pit_TheOther", "Fish_Pit_Hoardmother", "Fish_Pit_BoneScorpion", "Fish_Pit_Leviathan", "Fish_Pit_MoonSpider", "Fish_Pit_MoonJelly", "Fish_Pit_MawNewt", "Fish_Pit_Gulper",
            "Fish_Pit_MimicOctopus", "Fish_Pit_ReefProwler", "Fish_Pit_Helicoprion", "Fish_Pit_WolfEel", "Fish_Pit_Tuskwhale", "Fish_Pit_Dunkleosteus",
            "Fish_Pit_Archelon", "Fish_Pit_GargoyleRay", "Fish_Pit_SleeperShark", "Fish_Pit_Megalodon", "Fish_Pit_FrostRay", "Fish_Pit_LeopardSeal",
            "Fish_Pit_Mola", "Fish_Pit_LionsMane", "Fish_Pit_BoxJelly", "Fish_Pit_Anomalocaris", "Fish_Pit_Ichthyosaur", "Fish_Pit_Beluga", "Fish_Pit_AuroraOrca",
            "Fish_Pit_EmberIsopod", "Fish_Pit_MagmaWyrm", "Fish_Pit_PitchConch", "Fish_Pit_Basilosaurus", "Fish_Pit_SulphurSlug", "Fish_Pit_ScalyFoot",
            "Fish_Pit_ChainSiphon", "Fish_Pit_Barreleye", "Fish_Pit_Coelacanth", "Fish_Pit_GoblinShark", "Fish_Pit_SeaPig", "Fish_Pit_DeepAngler",
            "Fish_Pit_GoliathGrouper", "Fish_Pit_WreckWraith", "Fish_Pit_SpermWhale", "Fish_Pit_ColossalSquid", "Fish_Pit_SeaOtter", "Fish_Pit_Oarfish",
            "Fish_Pit_Parrotfish", "Fish_Pit_GlassSquid", "Fish_Pit_FeatherStar", "Fish_Pit_Xiphactinus", "Fish_Pit_SeaAngel", "Fish_Pit_NebulaEel",
            "Fish_Pit_Pilotfish", "Fish_Pit_SpiderCrab", "Fish_Pit_DustBear", "Fish_Pit_Moonfish", "Fish_Pit_ToothCleaner", "Fish_Pit_Viperfish",
            "Fish_Pit_SkyRay", "Fish_Pit_StormEel", "Fish_Pit_Bloodworm", "Fish_Pit_HeartJelly", "Fish_Pit_MarbleCrab", "Fish_Pit_HallWarden",
            "Fish_Pit_PageLouse", "Fish_Pit_InkSquid", "Fish_Pit_PetalAngel", "Fish_Pit_ShardMantis", "Fish_Pit_BrassCrab", "Fish_Pit_HelmetEel",
            "Fish_Pit_Featherfin", "Fish_Pit_RainJelly", "Fish_Pit_PulseCrab", "Fish_Pit_VeinEel", "Fish_Pit_MosaicFish", "Fish_Pit_PlinthOctopus",
            "Fish_Pit_Quillfish", "Fish_Pit_ShelfMoray", "Fish_Pit_GlassSnail", "Fish_Pit_Lighteater", "Fish_Pit_RustStar", "Fish_Pit_BellRinger",
            "Fish_Pit_Hatchetfish", "Fish_Pit_SixgillShark", "Fish_Pit_PompeiiWorm", "Fish_Pit_YetiCrab", "Fish_Pit_Fangtooth", "Fish_Pit_Dragonfish",
            "Fish_Pit_BoneWorm", "Fish_Pit_Chimaera", "Fish_Pit_Lookdown", "Fish_Pit_Reflection", "Fish_Pit_Cookiecutter", "Fish_Pit_VampireSquid",
            "Fish_Pit_FireflySquid", "Fish_Pit_Flashlightfish", "Fish_Pit_ClownTrigger", "Fish_Pit_BobbitWorm",
            "Fish_Pit_SergeantMajor", "Fish_Pit_SpanishDancer", "Fish_Pit_ManOWar", "Fish_Pit_Leatherback", "Fish_Pit_PumiceFish", "Fish_Pit_ObsidianRay",
            "Fish_Pit_LettuceSlug", "Fish_Pit_HairyFrogfish", "Fish_Pit_SunflowerStar", "Fish_Pit_Lumpsucker",
            "Fish_Pit_PistolShrimp", "Fish_Pit_CleanerShrimp", "Fish_Pit_GiantIsopod", "Fish_Pit_EmperorPenguin",
            "Fish_Pit_DumboOctopus", "Fish_Pit_BlanketOctopus", "Fish_Pit_Placodus", "Fish_Pit_Narwhal",
            "Fish_Pit_SarcasticFringehead", "Fish_Pit_MarineIguana", "Fish_Pit_Hagfish", "Fish_Pit_TorpedoRay",
            "Fish_Pit_Daggertooth", "Fish_Pit_Atolla", "Fish_Pit_Coffinfish", "Fish_Pit_Pyrosome",
            "Fish_Pit_BlackDrum", "Fish_Pit_Wreckfish", "Fish_Pit_Cockeye", "Fish_Pit_PeaCrab",
            "Fish_Pit_Moony", "Fish_Pit_CleanerWrasse", "Fish_Pit_TullyMonster", "Fish_Pit_Stargazer",
            "Fish_Pit_Snailfish", "Fish_Pit_BaskingShark", "Fish_Pit_CirclePuffer", "Fish_Pit_Mouthbrooder",
            "Fish_Pit_TorchUsher", "Fish_Pit_Weatherfish", "Fish_Pit_Ponyfish", "Fish_Pit_GlassCatfish",
            "Fish_Pit_BarberShrimp", "Fish_Pit_SeaSquirt", "Fish_Pit_PaperNautilus", "Fish_Pit_Drumfish",
            "Fish_Pit_RinkSkate", "Fish_Pit_ProvingPuffer", "Fish_Pit_EscapementCrab", "Fish_Pit_ValveClam",
            "Fish_Pit_ShantyMidshipman", "Fish_Pit_RoseShrimp", "Fish_Pit_WheelOctopus", "Fish_Pit_ShagreenDogfish",
            "Fish_Pit_SpiceDragonet", "Fish_Pit_VigilPinecone", "Fish_Pit_SemaphoreCuttle", "Fish_Pit_LengthsMackerel",
            "Fish_Pit_BellSpider", "Fish_Pit_OrchardArcher", "Fish_Pit_WardLeech", "Fish_Pit_HoneyguideGoby",
            "Fish_Pit_DoctorFish", "Fish_Pit_CellarOlm", "Fish_Pit_CourtingSeahorse", "Fish_Pit_NeonGoby",
            "Fish_Pit_CanalCrayfish", "Fish_Pit_Milkfish", "Fish_Pit_OperatorOctopus", "Fish_Pit_DivingBeetle",
            "Fish_Pit_BottleOctopus", "Fish_Pit_StarryFlounder", "Fish_Pit_LeafSlug", "Fish_Pit_PumpCucumber",
            "Fish_Pit_CushionStar", "Fish_Pit_SeaPen", "Fish_Pit_Ropefish", "Fish_Pit_DecoratorCrab",
            "Fish_Pit_Archerfish", "Fish_Pit_HarlequinShrimp", "Fish_Pit_BalloonPuffer", "Fish_Pit_CandyCrab",
            "Fish_Pit_StargazerSquid", "Fish_Pit_BroodSeahorse", "Fish_Pit_RulerFish", "Fish_Pit_FlyingGurnard",
            "Fish_Pit_Pinfish", "Fish_Pit_ThimbleHermit", "Fish_Pit_PerformingWalrus", "Fish_Pit_WindowLobster",
            "Fish_Pit_LensSnail", "Fish_Pit_Weathercock", "Fish_Pit_ModellerOctopus", "Fish_Pit_PincushionUrchin",
            "Fish_Pit_ClockworkTurtle", "Fish_Pit_PortraitPuffer", "Fish_Pit_Bonnethead", "Fish_Pit_WishKoi",
            "Fish_Pit_Velella", "Fish_Pit_MurmurSprat", "Fish_Pit_Clingfish", "Fish_Pit_EiderDuck",
            "Fish_Pit_WeddellSeal", "Fish_Pit_EagleRay", "Fish_Pit_OrangeRoughy", "Fish_Pit_SpongeCrab",
            "Fish_Pit_BobtailSquid", "Fish_Pit_BasketStar", "Fish_Pit_Hammerhead", "Fish_Pit_WreckLobster",
            "Fish_Pit_PolarCod", "Fish_Pit_BoneFlower", "Fish_Pit_PetroleumFly", "Fish_Pit_GiantTubeworm",
            "Fish_Pit_SeaButterfly", "Fish_Pit_QueueLobster", "Fish_Pit_SalpChain", "Fish_Pit_HorseshoeCrab",
            "Fish_Pit_SandDollar", "Fish_Pit_Cutlassfish", "Fish_Pit_Bristlemouth", "Fish_Pit_FrilledShark",
            "Fish_Pit_VentShrimp", "Fish_Pit_BigfinSquid", "Fish_Pit_GiantAmphipod", "Fish_Pit_SuckerOctopus",
            "Fish_Pit_WhaleLouse", "Fish_Pit_FlyingFish", "Fish_Pit_HeartUrchin", "Fish_Pit_Stonefish",
            "Fish_Pit_SeaToad", "Fish_Pit_SeaSapphire", "Fish_Pit_SeaFirefly", "Fish_Pit_Flounder",
            "Fish_Pit_Midshipman", "Fish_Pit_SeaMouse", "Fish_Pit_FlashlightFish", "Fish_Pit_Wentletrap",
            "Fish_Pit_PelicanEel", "Fish_Pit_TelescopeOctopus", "Fish_Pit_CockatooSquid", "Fish_Pit_Bloodbelly",
            "Fish_Pit_Lanternshark", "Fish_Pit_Needlefish", "Fish_Pit_WatchmanGoby", "Fish_Pit_Cowfish",
            "Fish_Pit_Butterfish", "Fish_Pit_Cardinalfish", "Fish_Pit_Goldfish", "Fish_Pit_Axolotl",
            "Fish_Pit_Opah", "Fish_Pit_CarrierShell", "Fish_Pit_Lionfish", "Fish_Pit_Pipefish",
            "Fish_Pit_BubbleEye", "Fish_Pit_PyjamaShark", "Fish_Pit_Seamoth", "Fish_Pit_BiscuitStar",
            "Fish_Pit_Croaker", "Fish_Pit_ConeSnail", "Fish_Pit_SeaHare", "Fish_Pit_Firefish",
            "Fish_Pit_SleeperSkate", "Fish_Pit_VioletSnail", "Fish_Pit_Schoolmaster", "Fish_Pit_SeaGooseberry",
            "Fish_Pit_SodaShrimp", "Fish_Pit_Blobfish", "Fish_Pit_MagpieWrasse", "Fish_Pit_NurseShark",
            "Fish_Pit_Bannerfish", "Fish_Pit_PotterAngel", "Fish_Pit_Blacksmith", "Fish_Pit_Barrelfish",
            "Fish_Pit_BargeHorse", "Fish_Pit_Tumbler", "Fish_Pit_Pupilfish", "Fish_Pit_FortuneJelly",
            "Fish_Pit_FeejeeMermaid", "Fish_Pit_SafelightShrimp", "Fish_Pit_TurndownRay", "Fish_Pit_RailPipefish",
            "Fish_Pit_UpfallJelly", "Fish_Pit_Razorfish", "Fish_Pit_DarningEel", "Fish_Pit_NocturneCarp",
            "Fish_Pit_PinsetterCrab", "Fish_Pit_ForecastFlounder", "Fish_Pit_OilCanPuffer", "Fish_Pit_CaulkingEel",
            "Fish_Pit_MillstoneRay", "Fish_Pit_CreamSkimmer", "Fish_Pit_SplicingEel", "Fish_Pit_SmokerFish",
            "Fish_Pit_TopiaryPuffer", "Fish_Pit_ContrailSwift", "Fish_Pit_UdderJelly", "Fish_Pit_CatchlightMinnow",
            "Fish_Pit_NurseGoby", "Fish_Pit_DresserCrab", "Fish_Pit_ClearbloodFish", "Fish_Pit_GlasswingButterfly",
            "Fish_Pit_MudlarkCrab", "Fish_Pit_CarrionAmphipod", "Fish_Pit_SalmonShark", "Fish_Pit_Spookfish",
            "Fish_Pit_VenusGirdle", "Fish_Pit_SeaLily", "Fish_Pit_BeardedSeal", "Fish_Pit_VentMussel",
            "Fish_Pit_Ratfish", "Fish_Pit_TripodFish", "Fish_Pit_SabretoothFish", "Fish_Pit_Wolffish",
            "Fish_Pit_Whipnose", "Fish_Pit_Tubeshoulder", "Fish_Pit_CuskEel", "Fish_Pit_Eurypterid",
            "Fish_Pit_SulphurEel", "Fish_Pit_SilverDollar", "Fish_Pit_Nudibranch", "Fish_Pit_Abalone",
            "Fish_Pit_ChoirPipefish", "Fish_Pit_Pelagothuria", "Fish_Pit_Argonaut", "Fish_Pit_PrismGoby",
            "Fish_Pit_ScalyfootSnail", "Fish_Pit_SeepMussel", "Fish_Pit_Osedax", "Fish_Pit_SinusRay",
            "Fish_Pit_FriezeWrasse", "Fish_Pit_CatalogueBlenny", "Fish_Pit_GlassComb", "Fish_Pit_BellDrum",
            "Fish_Pit_CandlingGoby", "Fish_Pit_Halfbeak", "Fish_Pit_LatticeFlounder", "Fish_Pit_SaltPuffer",
            "Fish_Pit_TributeDory", "Fish_Pit_NestGourami", "Fish_Pit_FinderGurnard", "Fish_Pit_SteamBlenny",
            "Fish_Pit_MatineeIdol", "Fish_Pit_MetronomeSquirrelfish", "Fish_Pit_StarPuffer", "Fish_Pit_NurseDiscus",
            "Fish_Pit_FrankedRemora", "Fish_Pit_StrongmanGrouper", "Fish_Pit_ZebraShark", "Fish_Pit_SignalmanJack",
            "Fish_Pit_LampOilBlenny", "Fish_Pit_DivingFlyingfish", "Fish_Pit_HaberdasherSole", "Fish_Pit_LecturerLanternfish",
            "Fish_Pit_DebutanteMandarin", "Fish_Pit_SoapBoxfish", "Fish_Pit_SchoolTetra", "Fish_Pit_BumblebeeGoby",
            "Fish_Pit_MatineeFlashlightfish", "Fish_Pit_ClockworkSeahorse", "Fish_Pit_CrumbBlenny", "Fish_Pit_DaguerreHatchetfish",
            "Fish_Pit_PorterLionfish", "Fish_Pit_RinkHalfbeak", "Fish_Pit_SherbetNudibranch", "Fish_Pit_BarberPoleWrasse",
            "Fish_Pit_TinctureSeahorse", "Fish_Pit_PinstripeGoby", "Fish_Pit_BandsmanCornetfish", "Fish_Pit_LineCatfish",
            "Fish_Pit_CompositorBlenny", "Fish_Pit_WaxAngelfish", "Fish_Pit_FirehouseMolly", "Fish_Pit_LoupeGoby",
            "Fish_Pit_BowlingPuffer", "Fish_Pit_MatronWrasse", "Fish_Pit_ForecastTetra", "Fish_Pit_AldermanGrouper",
            "Fish_Pit_SparkPlugBlenny", "Fish_Pit_ChristeningSprat", "Fish_Pit_MillersThumb", "Fish_Pit_ThumbprintLoach",
            "Fish_Pit_RaspFilefish", "Fish_Pit_HopPipefish", "Fish_Pit_SpinnersGunnel", "Fish_Pit_HoneycombMoray",
            "Fish_Pit_RosesTetra", "Fish_Pit_TowpathTench", "Fish_Pit_ClockingGoby", "Fish_Pit_FancierDragonet",
            "Fish_Pit_PeelFlounder", "Fish_Pit_WickTrimmer", "Fish_Pit_RoundsCardinal", "Fish_Pit_CooperWrasse",
            "Fish_Pit_EggCowrie", "Fish_Pit_NightCookGurnard", "Fish_Pit_BookmarkPipefish", "Fish_Pit_BellAirGoby",
            "Fish_Pit_MoonflowerNudibranch", "Fish_Pit_VeilParrotfish", "Fish_Pit_CradleWrasse", "Fish_Pit_RimecoatSnailfish",
            "Fish_Pit_WeddingShrimp", "Fish_Pit_WatchmanGrouper", "Fish_Pit_BlubberSquatLobster", "Fish_Pit_HoarfrostAnemone",
            "Fish_Pit_EmberLanternshark", "Fish_Pit_ManOfWarFish", "Fish_Pit_AmberSealWorm", "Fish_Pit_AuroraSeaAngel",
            "Fish_Pit_VentCrab", "Fish_Pit_CinderBlenny", "Fish_Pit_SeepSnailfish", "Fish_Pit_SpringNudibranch",
            "Fish_Pit_SnipeEel", "Fish_Pit_Ribbonfish", "Fish_Pit_IceWorm", "Fish_Pit_Lizardfish",
            "Fish_Pit_HumGrunt", "Fish_Pit_CarpenterWrasse", "Fish_Pit_PigletSquid", "Fish_Pit_NoblePen",
            "Fish_Pit_Mirrorbelly", "Fish_Pit_RainbowRunner", "Fish_Pit_Belemnite", "Fish_Pit_Brittlestar",
            "Fish_Pit_Tonguefish", "Fish_Pit_Halosaur", "Fish_Pit_Flapjack", "Fish_Pit_Lancetfish",
            "Fish_Pit_Kitefin", "Fish_Pit_VelvetWhalefish", "Fish_Pit_Armorhead", "Fish_Pit_Glassfish",
            "Fish_Pit_Sunbather", "Fish_Pit_SaltDoctor", "Fish_Pit_Dreamfish", "Fish_Pit_GlassPleco",
            "Fish_Pit_FinderGoatfish", "Fish_Pit_HotWaterCowfish", "Fish_Pit_PromptWrasse", "Fish_Pit_PendulumJelly",
            "Fish_Pit_StarchartCuttle", "Fish_Pit_SwaddleRay", "Fish_Pit_LetterPilot", "Fish_Pit_ToffeeUrchin",
            "Fish_Pit_RingmasterLionfish", "Fish_Pit_TeaTrolleyCrab", "Fish_Pit_MidnightSwimmer", "Fish_Pit_TillCrab",
            "Fish_Pit_PointerFlashlight", "Fish_Pit_GlitterballPuffer", "Fish_Pit_DarningSnail", "Fish_Pit_GoldStarfish",
            "Fish_Pit_Garibaldi", "Fish_Pit_HornShark", "Fish_Pit_Orthocone", "Fish_Pit_Liopleurodon", "Fish_Pit_SpikeSalmon", "Fish_Pit_PitchLamprey",
            "Fish_Pit_HarpSeal", "Fish_Pit_SnowCrab", "Fish_Pit_Icefish", "Fish_Pit_GiantSeaSpider", "Fish_Pit_Bowhead", "Fish_Pit_GlimmerSquid",
            "Fish_Pit_SquatLobster", "Fish_Pit_Rattail", "Fish_Pit_VentOctopus", "Fish_Pit_Eelpout", "Fish_Pit_Lanternfish", "Fish_Pit_Loosejaw",
            "Fish_Pit_BrineCrab", "Fish_Pit_BrineSkater", "Fish_Pit_BasketShrimp", "Fish_Pit_Rockfish", "Fish_Pit_Shipworm", "Fish_Pit_GhostNet",
            "Fish_Pit_FlamboyantCuttle", "Fish_Pit_HumboldtSquid", "Fish_Pit_Pearlfish", "Fish_Pit_Cowrie", "Fish_Pit_Mandarinfish", "Fish_Pit_CrystalJelly",
            "Fish_Pit_Cladoselache", "Fish_Pit_Leedsichthys", "Fish_Pit_MeteorSnail", "Fish_Pit_Constellation", "Fish_Pit_Remora", "Fish_Pit_BlackSwallower",
            "Fish_Pit_CraterCrab", "Fish_Pit_Earthshine", "Fish_Pit_TongueBiter", "Fish_Pit_ToothHermit",
            "Fish_Pit_CloudWhale", "Fish_Pit_Owlfish", "Fish_Pit_Corpuscle", "Fish_Pit_WhiteCell", "Fish_Pit_Batfish", "Fish_Pit_Sexton",
            "Fish_Pit_Archivist", "Fish_Pit_CandleJelly", "Fish_Pit_Jewelfish", "Fish_Pit_GlassEel", "Fish_Pit_Clapper", "Fish_Pit_PortholeOctopus",
            "Fish_Pit_BloombackDugong", "Fish_Pit_GoldenManta", "Fish_Pit_SnowballSunfish", "Fish_Pit_CrownedCrab", "Fish_Pit_GhostWhale", "Fish_Pit_ImmortalJelly", "Fish_Pit_PhoenixFish", "Fish_Pit_PhantomJelly",
            "Fish_Pit_StellerSeaCow", "Fish_Pit_GlassStag", "Fish_Pit_WhiteWaterBear", "Fish_Pit_BlueWhale", "Fish_Pit_Titanichthys", "Fish_Pit_AuroraSiren", "Fish_Pit_KettleOctopus", "Fish_Pit_AsphaltSturgeon",
            "Fish_Pit_BrimstoneHellbender", "Fish_Pit_ChoirmasterAngler", "Fish_Pit_LookingGlassRay", "Fish_Pit_DriftingEye", "Fish_Pit_LanternWhaleShark", "Fish_Pit_PickledPlesiosaur", "Fish_Pit_SpongeHermit", "Fish_Pit_BarnacleShark",
            "Fish_Pit_PaperArgonaut", "Fish_Pit_PearlDragon", "Fish_Pit_PrismCuttle", "Fish_Pit_Hallucigenia", "Fish_Pit_WishingStar", "Fish_Pit_LeviathanCalf", "Fish_Pit_MoonHare", "Fish_Pit_ToothFairy",
            "Fish_Pit_ThunderRay", "Fish_Pit_PacemakerJelly", "Fish_Pit_StoneCarp", "Fish_Pit_Bookworm", "Fish_Pit_Hummingfish", "Fish_Pit_ClockworkSnail",
            "Fish_Pit_EggThief", "Fish_Pit_NursemaidShrimp", "Fish_Pit_PrunerCrab", "Fish_Pit_Hatchling", "Fish_Pit_BroodEel", "Fish_Pit_EggWarden", "Fish_Pit_EggMother",
            "Fish_Pit_UpsideDownCatfish", "Fish_Pit_BlueDragon", "Fish_Pit_BlueButton", "Fish_Pit_CassiopeaJelly", "Fish_Pit_KeelShark", "Fish_Pit_MoonGazer", "Fish_Pit_EveningRay",
            "Fish_Pit_LashMite", "Fish_Pit_Tearfish", "Fish_Pit_Floater", "Fish_Pit_CataractJelly", "Fish_Pit_LidCrab", "Fish_Pit_Sandmonger",
            "Fish_Pit_PotHermit", "Fish_Pit_Sugarfish", "Fish_Pit_LadleEel", "Fish_Pit_Scullion", "Fish_Pit_CleaverPrawn", "Fish_Pit_SteamJelly", "Fish_Pit_StockpotTurtle",
            "Fish_Pit_Saltfin", "Fish_Pit_HaliteCrab", "Fish_Pit_SaltSunfish", "Fish_Pit_PillarEel", "Fish_Pit_BrineShark", "Fish_Pit_CenserJelly", "Fish_Pit_RoseRay",
            "Fish_Pit_Coinfish", "Fish_Pit_BucketCrab", "Fish_Pit_RopeEel", "Fish_Pit_WishJelly", "Fish_Pit_PennyShark", "Fish_Pit_Grubber", "Fish_Pit_PennyTurtle",
            "Fish_Pit_Gawper", "Fish_Pit_GlassLicker", "Fish_Pit_Docent", "Fish_Pit_TankJelly", "Fish_Pit_Turnkey", "Fish_Pit_Snorer", "Fish_Pit_CuratorRay",
            "Fish_Pit_Tagfish", "Fish_Pit_SockEel", "Fish_Pit_ClerkCrab", "Fish_Pit_MothJelly", "Fish_Pit_NightPorter", "Fish_Pit_WatchSnail", "Fish_Pit_UnclaimedWhale",
            "Fish_Pit_Soapfish", "Fish_Pit_LoofahCrab", "Fish_Pit_TowelRay", "Fish_Pit_SteamEel", "Fish_Pit_ScaldShark", "Fish_Pit_PlugSnail", "Fish_Pit_BathMatron",
            "Fish_Pit_Usherfish", "Fish_Pit_CurtainJelly", "Fish_Pit_PromptCrab", "Fish_Pit_GhostLightJelly", "Fish_Pit_Understudy", "Fish_Pit_FootlightSnail", "Fish_Pit_Diva",
            "Fish_Pit_Cogfish", "Fish_Pit_TickCrab", "Fish_Pit_PendulumRay", "Fish_Pit_CuckooEel", "Fish_Pit_RatchetShark", "Fish_Pit_HourglassSnail", "Fish_Pit_Grandfather",
            "Fish_Pit_Lensfish", "Fish_Pit_OrreryCrab", "Fish_Pit_ChartRay", "Fish_Pit_CometEel", "Fish_Pit_EclipseShark", "Fish_Pit_MoonSnail", "Fish_Pit_Astronomer",
            "Fish_Pit_CradleFry", "Fish_Pit_RattleCrab", "Fish_Pit_MobileJelly", "Fish_Pit_LullabyEel", "Fish_Pit_BogeyShark", "Fish_Pit_NightlightSnail", "Fish_Pit_Nursemaid",
            "Fish_Pit_Stampfish", "Fish_Pit_FrankingCrab", "Fish_Pit_EnvelopeRay", "Fish_Pit_SealingWaxEel", "Fish_Pit_DeadLetterShark", "Fish_Pit_InkwellSnail", "Fish_Pit_Postmaster",
            "Fish_Pit_CandyflossJelly", "Fish_Pit_HooplaCrab", "Fish_Pit_DodgemRay", "Fish_Pit_GhostTrainEel", "Fish_Pit_BarkerShark", "Fish_Pit_MirrorCarp", "Fish_Pit_CalliopeWhale",
            "Fish_Pit_KeeperWrasse", "Fish_Pit_PeanutCrab", "Fish_Pit_SawdustFlounder", "Fish_Pit_Escapologist", "Fish_Pit_TigerShark", "Fish_Pit_BarsEel", "Fish_Pit_SeaElephant",
            "Fish_Pit_PorterCrab", "Fish_Pit_SignalRay", "Fish_Pit_WhistleFish", "Fish_Pit_CoalEel", "Fish_Pit_GuardShark", "Fish_Pit_TailLampSnail", "Fish_Pit_NightMail",
            "Fish_Pit_LensJelly", "Fish_Pit_FoghornCod", "Fish_Pit_StairEel", "Fish_Pit_WreckerAngler", "Fish_Pit_Wickfish", "Fish_Pit_BeamRay", "Fish_Pit_Lightkeeper",
            "Fish_Pit_BathingCapJelly", "Fish_Pit_CostumeMullet", "Fish_Pit_DeckchairCrab", "Fish_Pit_TurnstileEel", "Fish_Pit_ChlorineRay", "Fish_Pit_DrainShark", "Fish_Pit_Lifeguard",
            "Fish_Pit_MannequinCrab", "Fish_Pit_HatboxSnail", "Fish_Pit_PriceTagSquid", "Fish_Pit_LiftAngler", "Fish_Pit_FurCuttle", "Fish_Pit_FloorwalkerShark", "Fish_Pit_GrottoSeal",
            "Fish_Pit_UsherCrab", "Fish_Pit_DomeJelly", "Fish_Pit_OrreryFish", "Fish_Pit_ProjectorOctopus", "Fish_Pit_MeteorEel", "Fish_Pit_BlackoutShark", "Fish_Pit_CraterWhale",
            "Fish_Pit_WaltzCrab", "Fish_Pit_ChandelierJelly", "Fish_Pit_SequinFish", "Fish_Pit_TangoSquid", "Fish_Pit_MaskCuttle", "Fish_Pit_CutInShark", "Fish_Pit_WallflowerWhale",
            "Fish_Pit_OddSockCrab", "Fish_Pit_SudsJelly", "Fish_Pit_LintFish", "Fish_Pit_SpinSquid", "Fish_Pit_IroningRay", "Fish_Pit_TumbleShark", "Fish_Pit_DryerSeal",
            "Fish_Pit_ChalkCrab", "Fish_Pit_PencilFish", "Fish_Pit_HopscotchSnail", "Fish_Pit_TruantSquid", "Fish_Pit_PrefectCuttle", "Fish_Pit_HeadmasterShark", "Fish_Pit_LollipopWhale",
            "Fish_Pit_PottingCrab", "Fish_Pit_GreenflyJelly", "Fish_Pit_LadybirdSnail", "Fish_Pit_HawkmothSquid", "Fish_Pit_NightshadeCuttle", "Fish_Pit_ThornShark", "Fish_Pit_OrchidWhale",
            "Fish_Pit_PopcornCrab", "Fish_Pit_IcesJelly", "Fish_Pit_ReelSnail", "Fish_Pit_NewsreelSquid", "Fish_Pit_UsheretteCuttle", "Fish_Pit_LateShowShark", "Fish_Pit_SilverScreenWhale",
            "Fish_Pit_TinSoldierCrab", "Fish_Pit_MarbleJelly", "Fish_Pit_SpinningTopSnail", "Fish_Pit_JackInTheBoxSquid", "Fish_Pit_PuppetCuttle", "Fish_Pit_NutcrackerShark", "Fish_Pit_TeddySeal",
            "Fish_Pit_CrustyCrab", "Fish_Pit_DoughJelly", "Fish_Pit_BunSnail", "Fish_Pit_YeastSquid", "Fish_Pit_FlourCuttle", "Fish_Pit_RollingPinShark", "Fish_Pit_WeddingCakeWhale",
            "Fish_Pit_TripodCrab", "Fish_Pit_FlashbulbJelly", "Fish_Pit_SepiaSnail", "Fish_Pit_NegativeSquid", "Fish_Pit_DarkroomCuttle", "Fish_Pit_ShutterShark", "Fish_Pit_SepiaWhale",
            "Fish_Pit_BellhopCrab", "Fish_Pit_RoomServiceJelly", "Fish_Pit_DoormanSnail", "Fish_Pit_SleepwalkerSquid", "Fish_Pit_ChambermaidCuttle", "Fish_Pit_DoNotDisturbShark", "Fish_Pit_HoneymoonWhale",
            "Fish_Pit_RollerCrab", "Fish_Pit_DiscoBallJelly", "Fish_Pit_OrganistSnail", "Fish_Pit_CouplesSkateSquid", "Fish_Pit_SkateKeyCuttle", "Fish_Pit_SpeedSkateShark", "Fish_Pit_MirrorballWhale",
            "Fish_Pit_SundaeCrab", "Fish_Pit_WaferJelly", "Fish_Pit_SprinkleSnail", "Fish_Pit_BrainFreezeSquid", "Fish_Pit_ScoopCuttle", "Fish_Pit_KnickerbockerShark", "Fish_Pit_NeapolitanWhale",
            "Fish_Pit_LatherCrab", "Fish_Pit_PoleJelly", "Fish_Pit_WaxSnail", "Fish_Pit_StropSquid", "Fish_Pit_QuiffCuttle", "Fish_Pit_CutThroatShark", "Fish_Pit_HotTowelWhale",
            "Fish_Pit_PillCrab", "Fish_Pit_CarboyJelly", "Fish_Pit_CoughDropSnail", "Fish_Pit_LeechSquid", "Fish_Pit_PestleCuttle", "Fish_Pit_PoisonShark", "Fish_Pit_ApothecaryWhale",
            "Fish_Pit_PinCrab", "Fish_Pit_TapeJelly", "Fish_Pit_ThimbleSnail", "Fish_Pit_ShearsSquid", "Fish_Pit_ChalkCuttle", "Fish_Pit_NeedleShark", "Fish_Pit_BoltWhale",
            "Fish_Pit_CornetCrab", "Fish_Pit_SheetMusicJelly", "Fish_Pit_BenchSnail", "Fish_Pit_BatonSquid", "Fish_Pit_CymbalCuttle", "Fish_Pit_TubaShark", "Fish_Pit_EuphoniumWhale",
            "Fish_Pit_JackCrab", "Fish_Pit_CordJelly", "Fish_Pit_BakeliteSnail", "Fish_Pit_DialSquid", "Fish_Pit_LampCuttle", "Fish_Pit_PartyLineShark", "Fish_Pit_TrunkCallWhale",
            "Fish_Pit_TypeCrab", "Fish_Pit_InkJelly", "Fish_Pit_GalleySnail", "Fish_Pit_PressSquid", "Fish_Pit_ProofCuttle", "Fish_Pit_GuillotineShark", "Fish_Pit_BroadsheetWhale",
            "Fish_Pit_WickCrab", "Fish_Pit_DripJelly", "Fish_Pit_SealSnail", "Fish_Pit_MouldSquid", "Fish_Pit_LikenessCuttle", "Fish_Pit_CurtainShark", "Fish_Pit_EffigyWhale",
            "Fish_Pit_HydrantCrab", "Fish_Pit_HelmetJelly", "Fish_Pit_BucketSnail", "Fish_Pit_HoseSquid", "Fish_Pit_EmberCuttle", "Fish_Pit_AlarmShark", "Fish_Pit_EngineWhale",
            "Fish_Pit_TicketCrab", "Fish_Pit_LedgerSnail", "Fish_Pit_ThreeBallJelly", "Fish_Pit_GrilleEel", "Fish_Pit_TallowCuttle", "Fish_Pit_BrokerShark", "Fish_Pit_PledgeWhale",
            "Fish_Pit_TenpinCrab", "Fish_Pit_BallSnail", "Fish_Pit_ShoeJelly", "Fish_Pit_GutterEel", "Fish_Pit_ScoreCuttle", "Fish_Pit_StrikeShark", "Fish_Pit_PerfectGameWhale",
            "Fish_Pit_BedpanCrab", "Fish_Pit_ThermometerSnail", "Fish_Pit_BandageJelly", "Fish_Pit_DripEel", "Fish_Pit_StarchCuttle", "Fish_Pit_NightSisterShark", "Fish_Pit_LinenWhale",
            "Fish_Pit_BarometerCrab", "Fish_Pit_RainGaugeSnail", "Fish_Pit_WindsockJelly", "Fish_Pit_IsobarEel", "Fish_Pit_CloudCuttle", "Fish_Pit_SquallShark", "Fish_Pit_RainbowWhale",
            "Fish_Pit_StampCrab", "Fish_Pit_BallotSnail", "Fish_Pit_BuntingJelly", "Fish_Pit_RibbonEel", "Fish_Pit_MinuteCuttle", "Fish_Pit_MayorShark", "Fish_Pit_ChainOfOfficeWhale",
            "Fish_Pit_SpannerCrab", "Fish_Pit_SumpSnail", "Fish_Pit_InnerTubeJelly", "Fish_Pit_DipstickEel", "Fish_Pit_GoggleCuttle", "Fish_Pit_TowTruckShark", "Fish_Pit_CharabancWhale",
            "Fish_Pit_CaulkingCrab", "Fish_Pit_TarSnail", "Fish_Pit_SailJelly", "Fish_Pit_KeelEel", "Fish_Pit_PlumbLineCuttle", "Fish_Pit_AdzeShark", "Fish_Pit_FigureheadWhale",
            "Fish_Pit_MillstoneCrab", "Fish_Pit_SackSnail", "Fish_Pit_ChaffJelly", "Fish_Pit_MillraceEel", "Fish_Pit_HopperCuttle", "Fish_Pit_SluiceShark", "Fish_Pit_WaterwheelWhale",
            "Fish_Pit_ClayCrab", "Fish_Pit_GlazeSnail", "Fish_Pit_SlipJelly", "Fish_Pit_ThrowingEel", "Fish_Pit_SaggerCuttle", "Fish_Pit_KilnShark", "Fish_Pit_BottleKilnWhale",
            "Fish_Pit_AnvilCrab", "Fish_Pit_BellowsJelly", "Fish_Pit_HorseshoeSnail", "Fish_Pit_TongsEel", "Fish_Pit_QuenchCuttle", "Fish_Pit_FarrierShark", "Fish_Pit_ShireWhale",
            "Fish_Pit_CaskCrab", "Fish_Pit_FrothJelly", "Fish_Pit_MaltSnail", "Fish_Pit_BungEel", "Fish_Pit_CopperCuttle", "Fish_Pit_DraymanShark", "Fish_Pit_VatWhale",
            "Fish_Pit_ChurnCrab", "Fish_Pit_CreamJelly", "Fish_Pit_CurdSnail", "Fish_Pit_WheyEel", "Fish_Pit_ButterCuttle", "Fish_Pit_MilkmaidShark", "Fish_Pit_HerdWhale",
            "Fish_Pit_HempCrab", "Fish_Pit_TwineJelly", "Fish_Pit_OakumSnail", "Fish_Pit_HawserEel", "Fish_Pit_KnotCuttle", "Fish_Pit_RopemakerShark", "Fish_Pit_BellWhale",
            "Fish_Pit_CombCrab", "Fish_Pit_SmokeJelly", "Fish_Pit_PropolisSnail", "Fish_Pit_DroneEel", "Fish_Pit_SwarmCuttle", "Fish_Pit_QueenShark", "Fish_Pit_HiveWhale",
            "Fish_Pit_WindlassCrab", "Fish_Pit_SluiceJelly", "Fish_Pit_PuddleSnail", "Fish_Pit_LeggerEel", "Fish_Pit_TillerCuttle", "Fish_Pit_PaddleShark", "Fish_Pit_PaintedWhale",
            "Fish_Pit_GritCrab", "Fish_Pit_DownJelly", "Fish_Pit_RingSnail", "Fish_Pit_CooingEel", "Fish_Pit_BasketCuttle", "Fish_Pit_PeregrineShark", "Fish_Pit_HomingWhale",
        };

        // Every creature that hunts divers on sight (Sight above 0), for a lair that needs a keeper.
        public static readonly string[] Hunters =
        {
            "Fish_Pit_RimeSerpent", "Fish_Pit_UnbottomWyrm", "Fish_Pit_TarCroc", "Fish_Pit_Kraken", "Fish_Pit_WreckConger", "Fish_Pit_BrineLeech",
            "Fish_Pit_Leviathan", "Fish_Pit_Mosasaur", "Fish_Pit_Gulper", "Fish_Pit_BoneScorpion", "Fish_Pit_ReefProwler", "Fish_Pit_Dunkleosteus", "Fish_Pit_Megalodon", "Fish_Pit_LeopardSeal", "Fish_Pit_AuroraOrca", "Fish_Pit_MagmaWyrm", "Fish_Pit_Basilosaurus", "Fish_Pit_GoblinShark", "Fish_Pit_DeepAngler", "Fish_Pit_ColossalSquid", "Fish_Pit_Xiphactinus", "Fish_Pit_NebulaEel", "Fish_Pit_Viperfish", "Fish_Pit_StormEel", "Fish_Pit_HallWarden", "Fish_Pit_ShardMantis", "Fish_Pit_HelmetEel", "Fish_Pit_PeregrineShark", "Fish_Pit_PaddleShark", "Fish_Pit_QueenShark", "Fish_Pit_RopemakerShark", "Fish_Pit_MilkmaidShark", "Fish_Pit_DraymanShark", "Fish_Pit_FarrierShark", "Fish_Pit_KilnShark", "Fish_Pit_SluiceShark", "Fish_Pit_AdzeShark", "Fish_Pit_TowTruckShark", "Fish_Pit_MayorShark", "Fish_Pit_SquallShark", "Fish_Pit_NightSisterShark", "Fish_Pit_StrikeShark", "Fish_Pit_BrokerShark", "Fish_Pit_AlarmShark", "Fish_Pit_CurtainShark", "Fish_Pit_GuillotineShark", "Fish_Pit_PartyLineShark", "Fish_Pit_TubaShark", "Fish_Pit_NeedleShark", "Fish_Pit_PoisonShark", "Fish_Pit_CutThroatShark", "Fish_Pit_KnickerbockerShark", "Fish_Pit_SpeedSkateShark", "Fish_Pit_DoNotDisturbShark", "Fish_Pit_ShutterShark", "Fish_Pit_RollingPinShark", "Fish_Pit_NutcrackerShark", "Fish_Pit_LateShowShark", "Fish_Pit_ThornShark", "Fish_Pit_HeadmasterShark", "Fish_Pit_TumbleShark", "Fish_Pit_CutInShark", "Fish_Pit_BlackoutShark", "Fish_Pit_FloorwalkerShark", "Fish_Pit_DrainShark", "Fish_Pit_WreckerAngler", "Fish_Pit_GuardShark", "Fish_Pit_TigerShark", "Fish_Pit_BarkerShark", "Fish_Pit_DeadLetterShark", "Fish_Pit_BogeyShark", "Fish_Pit_EclipseShark", "Fish_Pit_RatchetShark", "Fish_Pit_Understudy", "Fish_Pit_ScaldShark", "Fish_Pit_NightPorter", "Fish_Pit_Turnkey", "Fish_Pit_PennyShark", "Fish_Pit_BrineShark", "Fish_Pit_CleaverPrawn", "Fish_Pit_LidCrab", "Fish_Pit_KeelShark", "Fish_Pit_EggWarden", "Fish_Pit_BarnacleShark", "Fish_Pit_Owlfish", "Fish_Pit_WhiteCell", "Fish_Pit_HumboldtSquid", "Fish_Pit_Loosejaw", "Fish_Pit_Liopleurodon", "Fish_Pit_PitchLamprey", "Fish_Pit_ObsidianRay", "Fish_Pit_BobbitWorm", "Fish_Pit_Reflection", "Fish_Pit_SixgillShark", "Fish_Pit_Dragonfish", "Fish_Pit_ShelfMoray", "Fish_Pit_VeinEel", "Fish_Pit_PlinthOctopus", "Fish_Pit_LavaNewt", "Fish_Pit_IronclawScorpion",
            "Fish_Pit_LampJaw", "Fish_Pit_Glassjaw", "Fish_Pit_BlindMaw", "Fish_Pit_VentEel", "Fish_Pit_MantisShrimp", "Fish_Pit_MawNewt",
        };

        public static bool Drawn(string defName) { return defName != null && drawn.Contains(defName); }

        // How far it sees a diver before it turns on them, in cells (0: it does not hunt divers). Night hunters see
        // further at night; the rest see a little less.
        // Never under MinSight: a look comes only every 250 ticks, and at 2 cells a diver had to walk into it to be seen.
        public const float MinSight = 4f;
        public static float Sight(string defName, bool night)
        {
            float s = RawSight(defName, night);
            return s > 0f && s < MinSight ? MinSight : s;
        }

        static float RawSight(string defName, bool night)
        {
            switch (defName)
            {
                case "Fish_Pit_MawNewt": return night ? 5f : 4f;      // "it will go for a diver's hand": it had no sight at all
                case "Fish_Pit_RimeSerpent": return night ? 11f : 7f;
                case "Fish_Pit_UnbottomWyrm": return night ? 13f : 8f;
                case "Fish_Pit_TarCroc": return night ? 10f : 7f;
                case "Fish_Pit_Kraken": return night ? 12f : 9f;
                case "Fish_Pit_Leviathan": return night ? 14f : 10f;
                case "Fish_Pit_PeregrineShark": return night ? 7f : 3f;
                case "Fish_Pit_PaddleShark": return night ? 7f : 3f;
                case "Fish_Pit_QueenShark": return night ? 7f : 3f;
                case "Fish_Pit_RopemakerShark": return night ? 7f : 3f;
                case "Fish_Pit_MilkmaidShark": return night ? 7f : 3f;
                case "Fish_Pit_DraymanShark": return night ? 7f : 3f;
                case "Fish_Pit_FarrierShark": return night ? 7f : 3f;
                case "Fish_Pit_KilnShark": return night ? 7f : 3f;
                case "Fish_Pit_SluiceShark": return night ? 7f : 3f;
                case "Fish_Pit_AdzeShark": return night ? 7f : 3f;
                case "Fish_Pit_TowTruckShark": return night ? 7f : 3f;
                case "Fish_Pit_MayorShark": return night ? 7f : 3f;
                case "Fish_Pit_SquallShark": return night ? 7f : 3f;
                case "Fish_Pit_NightSisterShark": return night ? 7f : 3f;
                case "Fish_Pit_StrikeShark": return night ? 7f : 3f;
                case "Fish_Pit_BrokerShark": return night ? 7f : 3f;
                case "Fish_Pit_AlarmShark": return night ? 7f : 3f;
                case "Fish_Pit_CurtainShark": return night ? 7f : 3f;
                case "Fish_Pit_GuillotineShark": return night ? 7f : 3f;
                case "Fish_Pit_PartyLineShark": return night ? 7f : 3f;
                case "Fish_Pit_TubaShark": return night ? 7f : 3f;
                case "Fish_Pit_NeedleShark": return night ? 7f : 3f;
                case "Fish_Pit_PoisonShark": return night ? 7f : 3f;
                case "Fish_Pit_CutThroatShark": return night ? 7f : 3f;
                case "Fish_Pit_KnickerbockerShark": return night ? 7f : 3f;
                case "Fish_Pit_SpeedSkateShark": return night ? 7f : 3f;
                case "Fish_Pit_DoNotDisturbShark": return night ? 7f : 3f;
                case "Fish_Pit_ShutterShark": return night ? 7f : 3f;
                case "Fish_Pit_RollingPinShark": return night ? 7f : 3f;
                case "Fish_Pit_NutcrackerShark": return night ? 7f : 3f;
                case "Fish_Pit_LateShowShark": return night ? 7f : 3f;
                case "Fish_Pit_ThornShark": return night ? 7f : 3f;
                case "Fish_Pit_HeadmasterShark": return night ? 7f : 3f;
                case "Fish_Pit_TumbleShark": return night ? 7f : 3f;
                case "Fish_Pit_CutInShark": return night ? 7f : 3f;
                case "Fish_Pit_BlackoutShark": return night ? 7f : 3f;
                case "Fish_Pit_FloorwalkerShark": return night ? 7f : 3f;
                case "Fish_Pit_DrainShark": return night ? 6f : 2f;
                case "Fish_Pit_WreckerAngler": return night ? 7f : 3f;
                case "Fish_Pit_GuardShark": return night ? 6f : 2f;
                case "Fish_Pit_TigerShark": return night ? 7f : 3f;
                case "Fish_Pit_BarkerShark": return night ? 6f : 2f;
                case "Fish_Pit_DeadLetterShark": return night ? 6f : 2f;
                case "Fish_Pit_BogeyShark": return night ? 6f : 2f;
                case "Fish_Pit_EclipseShark": return night ? 6f : 2f;
                case "Fish_Pit_RatchetShark": return night ? 6f : 2f;
                case "Fish_Pit_Understudy": return night ? 6f : 2f;
                case "Fish_Pit_ScaldShark": return night ? 6f : 2f;
                case "Fish_Pit_NightPorter": return night ? 6f : 2f;
                case "Fish_Pit_Turnkey": return night ? 6f : 2f;
                case "Fish_Pit_PennyShark": return night ? 6f : 2f;
                case "Fish_Pit_BrineShark": return night ? 6f : 2f;
                case "Fish_Pit_CleaverPrawn": return night ? 6f : 2f;
                case "Fish_Pit_LidCrab": return night ? 6f : 2f;
                case "Fish_Pit_KeelShark": return night ? 7f : 2f;
                case "Fish_Pit_EggWarden": return night ? 8f : 3f;
                case "Fish_Pit_BarnacleShark": return night ? 13f : 11f;
                case "Fish_Pit_Owlfish": return night ? 7f : 3f;
                case "Fish_Pit_WhiteCell": return night ? 7f : 4f;
                case "Fish_Pit_HumboldtSquid": return night ? 9f : 5f;
                case "Fish_Pit_Loosejaw": return night ? 7f : 4f;
                case "Fish_Pit_Liopleurodon": return night ? 10f : 6f;
                case "Fish_Pit_PitchLamprey": return night ? 4f : 2f;
                case "Fish_Pit_ObsidianRay": return night ? 6f : 3f;
                case "Fish_Pit_BobbitWorm": return night ? 2f : 1f;
                case "Fish_Pit_Reflection": return night ? 5f : 2f;
                case "Fish_Pit_SixgillShark": return night ? 7f : 4f;
                case "Fish_Pit_Dragonfish": return night ? 9f : 5f;
                case "Fish_Pit_ShelfMoray": return night ? 6f : 3f;
                case "Fish_Pit_VeinEel": return night ? 8f : 5f;
                case "Fish_Pit_PlinthOctopus": return night ? 6f : 2f;
                case "Fish_Pit_ShardMantis": return night ? 5f : 3f;
                case "Fish_Pit_HelmetEel": return night ? 9f : 6f;
                case "Fish_Pit_StormEel": return night ? 12f : 8f;
                case "Fish_Pit_HallWarden": return night ? 9f : 6f;
                case "Fish_Pit_Viperfish": return night ? 8f : 5f;
                case "Fish_Pit_Xiphactinus": return night ? 9f : 6f;
                case "Fish_Pit_NebulaEel": return night ? 10f : 7f;
                case "Fish_Pit_ColossalSquid": return night ? 11f : 8f;
                case "Fish_Pit_GoblinShark": return night ? 7f : 5f;
                case "Fish_Pit_DeepAngler": return night ? 6f : 4f;
                case "Fish_Pit_MagmaWyrm": return night ? 10f : 7f;
                case "Fish_Pit_Basilosaurus": return night ? 11f : 8f;
                case "Fish_Pit_AuroraOrca": return night ? 11f : 8f;
                case "Fish_Pit_Megalodon": return night ? 12f : 8f;
                case "Fish_Pit_LeopardSeal": return night ? 7f : 5f;
                case "Fish_Pit_ReefProwler": return night ? 9f : 6f;
                case "Fish_Pit_Dunkleosteus": return night ? 9f : 6f;
                case "Fish_Pit_Mosasaur": return night ? 11f : 8f;
                case "Fish_Pit_Gulper": return night ? 9f : 6f;
                case "Fish_Pit_BoneScorpion": return night ? 7f : 5f;
                case "Fish_Pit_MantisShrimp": return 3f;
                case "Fish_Pit_WreckConger": return night ? 7f : 5f;
                case "Fish_Pit_BrineLeech": return night ? 6f : 4f;
                case "Fish_Pit_LavaNewt": return night ? 7f : 5f;
                case "Fish_Pit_IronclawScorpion": return night ? 9f : 6f;
                case "Fish_Pit_LampJaw": return night ? 7f : 5f;
                case "Fish_Pit_Glassjaw": return 6f;
                case "Fish_Pit_BlindMaw": return 5f;         // it has no eyes: it feels for a diver, day or night
                case "Fish_Pit_VentEel": return night ? 3f : 4f;
            }
            return 0f;
        }

        // What its first and second attacks are called (the pattern's bite and the one after it), or null to keep them.
        public static string ToolLabel(string defName, int i)
        {
            switch (defName)
            {
                case "Fish_Pit_CoralbackCrab": return i == 0 ? "big claw" : "small claw";
                case "Fish_Pit_IronclawScorpion": return i == 0 ? "toothed claw" : "tail spike";
                case "Fish_Pit_LamplighterOctopus": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_LanternJelly": return "sting";
                case "Fish_Pit_FrostshellTurtle": return i == 0 ? "beak" : "flipper";
                case "Fish_Pit_KelpSeal": return i == 0 ? "teeth" : "flipper";
                case "Fish_Pit_MourningWhale": return i == 0 ? "flukes" : "head";
                case "Fish_Pit_RimeSerpent": return i == 0 ? "fangs" : "coils";
                case "Fish_Pit_AmberAmmonite": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_AuroraLongneck": return i == 0 ? "teeth" : "flipper";
                case "Fish_Pit_MimicOctopus": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_ReefProwler": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_Helicoprion": return i == 0 ? "tooth whorl" : "tail";
                case "Fish_Pit_WolfEel": return i == 0 ? "jaws" : "coils";
                case "Fish_Pit_Tuskwhale": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_Dunkleosteus": return i == 0 ? "bone blades" : "tail";
                case "Fish_Pit_Archelon": return i == 0 ? "beak" : "flipper";
                case "Fish_Pit_GargoyleRay": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_SleeperShark": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_Megalodon": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_FrostRay": return i == 0 ? "stinger" : "wing";
                case "Fish_Pit_LeopardSeal": return i == 0 ? "jaws" : "flipper";
                case "Fish_Pit_Mola": return i == 0 ? "beak" : "fin";
                case "Fish_Pit_LionsMane": return i == 0 ? "sting" : "sting";
                case "Fish_Pit_BoxJelly": return i == 0 ? "sting" : "sting";
                case "Fish_Pit_Anomalocaris": return i == 0 ? "spiked arms" : "tail fan";
                case "Fish_Pit_Ichthyosaur": return i == 0 ? "snout" : "tail";
                case "Fish_Pit_Beluga": return i == 0 ? "head" : "flukes";
                case "Fish_Pit_AuroraOrca": return i == 0 ? "jaws" : "flukes";
                case "Fish_Pit_EmberIsopod": return i == 0 ? "mandibles" : "legs";
                case "Fish_Pit_MagmaWyrm": return i == 0 ? "venom claws" : "legs";
                case "Fish_Pit_PitchConch": return i == 0 ? "foot" : "shell";
                case "Fish_Pit_Basilosaurus": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_SulphurSlug": return i == 0 ? "stinging fingers" : "foot";
                case "Fish_Pit_ScalyFoot": return i == 0 ? "iron scales" : "shell";
                case "Fish_Pit_ChainSiphon": return i == 0 ? "sting" : "sting";
                case "Fish_Pit_Barreleye": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_Coelacanth": return i == 0 ? "jaws" : "lobed fins";
                case "Fish_Pit_GoblinShark": return i == 0 ? "shooting jaws" : "tail";
                case "Fish_Pit_SeaPig": return i == 0 ? "mouth" : "legs";
                case "Fish_Pit_DeepAngler": return i == 0 ? "needle teeth" : "lure";
                case "Fish_Pit_GoliathGrouper": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_WreckWraith": return i == 0 ? "gape" : "wings";
                case "Fish_Pit_SpermWhale": return i == 0 ? "jaws" : "flukes";
                case "Fish_Pit_ColossalSquid": return i == 0 ? "hooked clubs" : "beak";
                case "Fish_Pit_SeaOtter": return i == 0 ? "teeth" : "paws";
                case "Fish_Pit_Oarfish": return i == 0 ? "mouth" : "ribbon";
                case "Fish_Pit_Parrotfish": return i == 0 ? "beak" : "tail";
                case "Fish_Pit_GlassSquid": return i == 0 ? "teeth" : "pelvic fins";
                case "Fish_Pit_FeatherStar": return i == 0 ? "arms" : "arms";
                case "Fish_Pit_Xiphactinus": return i == 0 ? "fangs" : "tail";
                case "Fish_Pit_SeaAngel": return i == 0 ? "hooks" : "wings";
                case "Fish_Pit_NebulaEel": return i == 0 ? "proboscis" : "coils";
                case "Fish_Pit_Pilotfish": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_SpiderCrab": return i == 0 ? "claw" : "long legs";
                case "Fish_Pit_DustBear": return i == 0 ? "round mouth" : "claws";
                case "Fish_Pit_Moonfish": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_ToothCleaner": return i == 0 ? "pincers" : "feelers";
                case "Fish_Pit_Viperfish": return i == 0 ? "fangs" : "tail";
                case "Fish_Pit_SkyRay": return i == 0 ? "fangs" : "coils";
                case "Fish_Pit_StormEel": return i == 0 ? "sickle claw" : "jaws";
                case "Fish_Pit_Bloodworm": return i == 0 ? "jaws" : "coils";
                case "Fish_Pit_HeartJelly": return i == 0 ? "bill" : "wings";
                case "Fish_Pit_MarbleCrab": return i == 0 ? "bill" : "wings";
                case "Fish_Pit_HallWarden": return i == 0 ? "jaws" : "head";
                case "Fish_Pit_PageLouse": return i == 0 ? "mouthparts" : "legs";
                case "Fish_Pit_InkSquid": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_PetalAngel": return i == 0 ? "mouth" : "legs";
                case "Fish_Pit_ShardMantis": return i == 0 ? "glass fangs" : "sail";
                case "Fish_Pit_BrassCrab": return i == 0 ? "kick" : "beak";
                case "Fish_Pit_HelmetEel": return i == 0 ? "beak" : "forelegs";
                case "Fish_Pit_Featherfin": return i == 0 ? "nip" : "wing fins";
                case "Fish_Pit_RainJelly": return i == 0 ? "bill" : "feathers";
                case "Fish_Pit_PulseCrab": return i == 0 ? "mouthparts" : "hind legs";
                case "Fish_Pit_VeinEel": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_MosaicFish": return i == 0 ? "beak" : "feet";
                case "Fish_Pit_PlinthOctopus": return i == 0 ? "teeth" : "hands";
                case "Fish_Pit_Quillfish": return i == 0 ? "nib" : "fins";
                case "Fish_Pit_ShelfMoray": return i == 0 ? "pincers" : "jaws";
                case "Fish_Pit_GlassSnail": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_Lighteater": return i == 0 ? "teeth" : "long finger";
                case "Fish_Pit_RustStar": return i == 0 ? "hooves" : "tongue";
                case "Fish_Pit_BellRinger": return i == 0 ? "head" : "fins";
                case "Fish_Pit_Hatchetfish": return i == 0 ? "nip" : "fins";
                case "Fish_Pit_SixgillShark": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_PompeiiWorm": return i == 0 ? "plume" : "tube";
                case "Fish_Pit_YetiCrab": return i == 0 ? "claw" : "small claw";
                case "Fish_Pit_Fangtooth": return i == 0 ? "fangs" : "fins";
                case "Fish_Pit_Dragonfish": return i == 0 ? "jaws" : "barbel";
                case "Fish_Pit_BoneWorm": return i == 0 ? "plume" : "roots";
                case "Fish_Pit_Chimaera": return i == 0 ? "spine" : "teeth";
                case "Fish_Pit_Lookdown": return i == 0 ? "nip" : "fins";
                case "Fish_Pit_Reflection": return i == 0 ? "jaws" : "tongue";
                case "Fish_Pit_Cookiecutter": return i == 0 ? "plug bite" : "lips";
                case "Fish_Pit_VampireSquid": return i == 0 ? "beak" : "cloak";
                case "Fish_Pit_FireflySquid": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_Flashlightfish": return i == 0 ? "nip" : "fins";
                case "Fish_Pit_ClownTrigger": return i == 0 ? "teeth" : "fins";
                case "Fish_Pit_BobbitWorm": return i == 0 ? "jaws" : "feelers";
                case "Fish_Pit_SergeantMajor": return i == 0 ? "nip" : "fins";
                case "Fish_Pit_SpanishDancer": return i == 0 ? "mouth" : "mantle";
                case "Fish_Pit_ManOWar": return i == 0 ? "threads" : "float";
                case "Fish_Pit_Leatherback": return i == 0 ? "beak" : "flippers";
                case "Fish_Pit_PumiceFish": return i == 0 ? "beak" : "spines";
                case "Fish_Pit_ObsidianRay": return i == 0 ? "tail" : "wings";
                case "Fish_Pit_Garibaldi": return i == 0 ? "nip" : "fins";
                case "Fish_Pit_LettuceSlug": return i == 0 ? "radula" : "frills";
                case "Fish_Pit_HairyFrogfish": return i == 0 ? "gape" : "walking fins";
                case "Fish_Pit_SunflowerStar": return i == 0 ? "tube feet" : "arms";
                case "Fish_Pit_Lumpsucker": return i == 0 ? "mouth" : "sucker";
                case "Fish_Pit_PistolShrimp": return i == 0 ? "snapping claw" : "small claw";
                case "Fish_Pit_CleanerShrimp": return i == 0 ? "picking claws" : "tail";
                case "Fish_Pit_GiantIsopod": return i == 0 ? "mouthparts" : "legs";
                case "Fish_Pit_EmperorPenguin": return i == 0 ? "beak" : "flippers";
                case "Fish_Pit_DumboOctopus": return i == 0 ? "beak" : "ear fins";
                case "Fish_Pit_BlanketOctopus": return i == 0 ? "stolen threads" : "beak";
                case "Fish_Pit_Placodus": return i == 0 ? "cobble teeth" : "paddles";
                case "Fish_Pit_Narwhal": return i == 0 ? "tusk" : "flukes";
                case "Fish_Pit_SarcasticFringehead": return i == 0 ? "flowerpot mouth" : "head";
                case "Fish_Pit_MarineIguana": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_Hagfish": return i == 0 ? "rasping tongue" : "slime";
                case "Fish_Pit_TorpedoRay": return i == 0 ? "electric wings" : "mouth";
                case "Fish_Pit_Daggertooth": return i == 0 ? "dagger fang" : "long jaws";
                case "Fish_Pit_Atolla": return i == 0 ? "stinging tentacles" : "long tentacle";
                case "Fish_Pit_Coffinfish": return i == 0 ? "upturned mouth" : "walking fins";
                case "Fish_Pit_Pyrosome": return i == 0 ? "jelly" : "glowing zooids";
                case "Fish_Pit_BlackDrum": return i == 0 ? "crushing teeth" : "barbels";
                case "Fish_Pit_Wreckfish": return i == 0 ? "great jaw" : "bony head";
                case "Fish_Pit_Cockeye": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_PeaCrab": return i == 0 ? "claws" : "soft shell";
                case "Fish_Pit_Moony": return i == 0 ? "small mouth" : "sickle fins";
                case "Fish_Pit_CleanerWrasse": return i == 0 ? "pointed snout" : "tail";
                case "Fish_Pit_TullyMonster": return i == 0 ? "toothed claw" : "trunk";
                case "Fish_Pit_Stargazer": return i == 0 ? "upturned mouth" : "venom spine";
                case "Fish_Pit_TorchUsher": return i == 0 ? "small mouth" : "torch";
                case "Fish_Pit_Weatherfish": return i == 0 ? "barbels" : "tail";
                case "Fish_Pit_Ponyfish": return i == 0 ? "tube mouth" : "fins";
                case "Fish_Pit_GlassCatfish": return i == 0 ? "whiskers" : "fins";
                case "Fish_Pit_BarberShrimp": return i == 0 ? "picking claws" : "feelers";
                case "Fish_Pit_SeaSquirt": return i == 0 ? "siphon" : "tunic";
                case "Fish_Pit_PaperNautilus": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_Drumfish": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_RinkSkate": return i == 0 ? "thorned tail" : "wing";
                case "Fish_Pit_ProvingPuffer": return i == 0 ? "beak" : "crust spines";
                case "Fish_Pit_EscapementCrab": return i == 0 ? "anchor claw" : "brass leg";
                case "Fish_Pit_ValveClam": return i == 0 ? "shell lip" : "foot";
                case "Fish_Pit_ShantyMidshipman": return i == 0 ? "wide mouth" : "spined gill cover";
                case "Fish_Pit_RoseShrimp": return i == 0 ? "mouthparts" : "leafy legs";
                case "Fish_Pit_WheelOctopus": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_ShagreenDogfish": return i == 0 ? "teeth" : "rough hide";
                case "Fish_Pit_SpiceDragonet": return i == 0 ? "little mouth" : "spined fin";
                case "Fish_Pit_VigilPinecone": return i == 0 ? "lit jaw" : "armour plates";
                case "Fish_Pit_SemaphoreCuttle": return i == 0 ? "beak" : "signal arms";
                case "Fish_Pit_LengthsMackerel": return i == 0 ? "jaws" : "forked tail";
                case "Fish_Pit_BellSpider": return i == 0 ? "fangs" : "silvered legs";
                case "Fish_Pit_OrchardArcher": return i == 0 ? "jaws" : "water jet";
                case "Fish_Pit_WardLeech": return i == 0 ? "toothed sucker" : "tail sucker";
                case "Fish_Pit_HoneyguideGoby": return i == 0 ? "little mouth" : "comb-patterned flank";
                case "Fish_Pit_DoctorFish": return i == 0 ? "sucker mouth" : "grey flank";
                case "Fish_Pit_CellarOlm": return i == 0 ? "little jaws" : "white tail";
                case "Fish_Pit_CourtingSeahorse": return i == 0 ? "snout" : "curled tail";
                case "Fish_Pit_NeonGoby": return i == 0 ? "little mouth" : "neon stripe";
                case "Fish_Pit_CanalCrayfish": return i == 0 ? "claws" : "tail fan";
                case "Fish_Pit_Milkfish": return i == 0 ? "little mouth" : "forked tail";
                case "Fish_Pit_OperatorOctopus": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_DivingBeetle": return i == 0 ? "mandibles" : "hind legs";
                case "Fish_Pit_BottleOctopus": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_StarryFlounder": return i == 0 ? "crooked mouth" : "tail";
                case "Fish_Pit_LeafSlug": return i == 0 ? "radula" : "green wing";
                case "Fish_Pit_PumpCucumber": return i == 0 ? "feeding tentacles" : "water jet";
                case "Fish_Pit_CushionStar": return i == 0 ? "tube feet" : "plump arm";
                case "Fish_Pit_SeaPen": return i == 0 ? "polyps" : "stalk";
                case "Fish_Pit_Ropefish": return i == 0 ? "snout" : "tail";
                case "Fish_Pit_DecoratorCrab": return i == 0 ? "claws" : "dressed shell";
                case "Fish_Pit_Archerfish": return i == 0 ? "jet of water" : "jaws";
                case "Fish_Pit_HarlequinShrimp": return i == 0 ? "fan claws" : "tail fan";
                case "Fish_Pit_BalloonPuffer": return i == 0 ? "beak" : "spines";
                case "Fish_Pit_CandyCrab": return i == 0 ? "claws" : "sugared shell";
                case "Fish_Pit_StargazerSquid": return i == 0 ? "lit arms" : "beak";
                case "Fish_Pit_BroodSeahorse": return i == 0 ? "snout" : "coronet";
                case "Fish_Pit_RulerFish": return i == 0 ? "tube snout" : "tail whip";
                case "Fish_Pit_FlyingGurnard": return i == 0 ? "armoured head" : "wing fins";
                case "Fish_Pit_Pinfish": return i == 0 ? "spined fin" : "jaws";
                case "Fish_Pit_ThimbleHermit": return i == 0 ? "big claw" : "thimble";
                case "Fish_Pit_PerformingWalrus": return i == 0 ? "tusks" : "flippers";
                case "Fish_Pit_WindowLobster": return i == 0 ? "crusher claw" : "cutter claw";
                case "Fish_Pit_LensSnail": return i == 0 ? "rasping foot" : "glass shell";
                case "Fish_Pit_Weathercock": return i == 0 ? "beak" : "spurred fin";
                case "Fish_Pit_ModellerOctopus": return i == 0 ? "beak" : "loop tool";
                case "Fish_Pit_PincushionUrchin": return i == 0 ? "pins" : "pins";
                case "Fish_Pit_ClockworkTurtle": return i == 0 ? "tin beak" : "tin flipper";
                case "Fish_Pit_PortraitPuffer": return i == 0 ? "beak" : "spines";
                case "Fish_Pit_Bonnethead": return i == 0 ? "jaws" : "shovel head";
                case "Fish_Pit_WishKoi": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_Velella": return i == 0 ? "stinging fringe" : "sail";
                case "Fish_Pit_MurmurSprat": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_Clingfish": return i == 0 ? "mouth" : "sucker";
                case "Fish_Pit_EiderDuck": return i == 0 ? "bill" : "wing";
                case "Fish_Pit_WeddellSeal": return i == 0 ? "teeth" : "flipper";
                case "Fish_Pit_EagleRay": return i == 0 ? "snout" : "tail barb";
                case "Fish_Pit_OrangeRoughy": return i == 0 ? "mouth" : "spines";
                case "Fish_Pit_SpongeCrab": return i == 0 ? "claw" : "claw";
                case "Fish_Pit_BobtailSquid": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_BasketStar": return i == 0 ? "tendrils" : "arm";
                case "Fish_Pit_Hammerhead": return i == 0 ? "teeth" : "hammer";
                case "Fish_Pit_WreckLobster": return i == 0 ? "crusher claw" : "cutter claw";
                case "Fish_Pit_PolarCod": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_BoneFlower": return i == 0 ? "roots" : "plumes";
                case "Fish_Pit_PetroleumFly": return i == 0 ? "mouthparts" : "legs";
                case "Fish_Pit_GiantTubeworm": return i == 0 ? "plume" : "tube";
                case "Fish_Pit_SeaButterfly": return i == 0 ? "mouth" : "wing";
                case "Fish_Pit_QueueLobster": return i == 0 ? "mouthparts" : "spiny horn";
                case "Fish_Pit_SalpChain": return i == 0 ? "siphon" : "barrel";
                case "Fish_Pit_HorseshoeCrab": return i == 0 ? "pincers" : "tail spike";
                case "Fish_Pit_SandDollar": return i == 0 ? "jaws" : "spines";
                case "Fish_Pit_Cutlassfish": return i == 0 ? "fangs" : "head";
                case "Fish_Pit_Bristlemouth": return i == 0 ? "bristled mouth" : "fins";
                case "Fish_Pit_FrilledShark": return i == 0 ? "trident teeth" : "frilled throat";
                case "Fish_Pit_VentShrimp": return i == 0 ? "mouthparts" : "claws";
                case "Fish_Pit_BigfinSquid": return i == 0 ? "beak" : "elbowed arm";
                case "Fish_Pit_GiantAmphipod": return i == 0 ? "mandibles" : "legs";
                case "Fish_Pit_SuckerOctopus": return i == 0 ? "beak" : "lit arm";
                case "Fish_Pit_WhaleLouse": return i == 0 ? "mouthparts" : "hooked legs";
                case "Fish_Pit_FlyingFish": return i == 0 ? "mouth" : "wing-fin";
                case "Fish_Pit_HeartUrchin": return i == 0 ? "mouth" : "spines";
                case "Fish_Pit_Stonefish": return i == 0 ? "frowning mouth" : "venom spines";
                case "Fish_Pit_SeaToad": return i == 0 ? "wide mouth" : "hand-fin";
                case "Fish_Pit_SeaSapphire": return i == 0 ? "mouthparts" : "crystal plates";
                case "Fish_Pit_SeaFirefly": return i == 0 ? "mouthparts" : "bean shell";
                case "Fish_Pit_Flounder": return i == 0 ? "crooked mouth" : "tail";
                case "Fish_Pit_Midshipman": return i == 0 ? "wide mouth" : "spined gill";
                case "Fish_Pit_SeaMouse": return i == 0 ? "jaws" : "bristles";
                case "Fish_Pit_FlashlightFish": return i == 0 ? "mouth" : "lamp";
                case "Fish_Pit_Wentletrap": return i == 0 ? "proboscis" : "foot";
                case "Fish_Pit_PelicanEel": return i == 0 ? "great jaw" : "whip tail";
                case "Fish_Pit_TelescopeOctopus": return i == 0 ? "beak" : "webbed arm";
                case "Fish_Pit_CockatooSquid": return i == 0 ? "beak" : "crest of arms";
                case "Fish_Pit_Bloodbelly": return i == 0 ? "mouth" : "comb rows";
                case "Fish_Pit_Lanternshark": return i == 0 ? "small teeth" : "fin spine";
                case "Fish_Pit_Needlefish": return i == 0 ? "needle beak" : "tail";
                case "Fish_Pit_WatchmanGoby": return i == 0 ? "wide mouth" : "sail fin";
                case "Fish_Pit_Cowfish": return i == 0 ? "pout" : "horns";
                case "Fish_Pit_Butterfish": return i == 0 ? "small mouth" : "tail";
                case "Fish_Pit_Cardinalfish": return i == 0 ? "mouth" : "fin spine";
                case "Fish_Pit_Goldfish": return i == 0 ? "mouth" : "veil tail";
                case "Fish_Pit_Axolotl": return i == 0 ? "smile" : "little hands";
                case "Fish_Pit_Opah": return i == 0 ? "crimson lips" : "sickle fin";
                case "Fish_Pit_CarrierShell": return i == 0 ? "foot" : "stuck-on shells";
                case "Fish_Pit_Lionfish": return i == 0 ? "venom spines" : "mouth";
                case "Fish_Pit_Pipefish": return i == 0 ? "tube snout" : "ringed tail";
                case "Fish_Pit_BubbleEye": return i == 0 ? "little mouth" : "double tail";
                case "Fish_Pit_PyjamaShark": return i == 0 ? "small teeth" : "striped tail";
                case "Fish_Pit_Seamoth": return i == 0 ? "horn snout" : "armoured tail";
                case "Fish_Pit_BiscuitStar": return i == 0 ? "crusted arm" : "plated edge";
                case "Fish_Pit_Croaker": return i == 0 ? "drum jaw" : "tail";
                case "Fish_Pit_ConeSnail": return i == 0 ? "venom harpoon" : "shell lip";
                case "Fish_Pit_SeaHare": return i == 0 ? "soft mouth" : "ink";
                case "Fish_Pit_Firefish": return i == 0 ? "small mouth" : "pole spine";
                case "Fish_Pit_SleeperSkate": return i == 0 ? "flat mouth" : "wing";
                case "Fish_Pit_VioletSnail": return i == 0 ? "soft foot" : "bubble raft";
                case "Fish_Pit_Schoolmaster": return i == 0 ? "stern jaw" : "tail";
                case "Fish_Pit_SeaGooseberry": return i == 0 ? "sticky thread" : "comb row";
                case "Fish_Pit_SodaShrimp": return i == 0 ? "little claw" : "tail fan";
                case "Fish_Pit_Blobfish": return i == 0 ? "soft mouth" : "soft brow";
                case "Fish_Pit_MagpieWrasse": return i == 0 ? "pecking lips" : "tail";
                case "Fish_Pit_NurseShark": return i == 0 ? "sucking mouth" : "tail";
                case "Fish_Pit_Bannerfish": return i == 0 ? "little mouth" : "banner fin";
                case "Fish_Pit_PotterAngel": return i == 0 ? "little mouth" : "cheek spine";
                case "Fish_Pit_Blacksmith": return i == 0 ? "tapping snout" : "forked tail";
                case "Fish_Pit_Barrelfish": return i == 0 ? "big mouth" : "spiny fin";
                case "Fish_Pit_BargeHorse": return i == 0 ? "long snout" : "curled tail";
                case "Fish_Pit_Tumbler": return i == 0 ? "little mouth" : "ringed fin";
                case "Fish_Pit_Pupilfish": return i == 0 ? "round mouth" : "gold-ringed fin";
                case "Fish_Pit_FortuneJelly": return i == 0 ? "gold fringe" : "trailing veil";
                case "Fish_Pit_FeejeeMermaid": return i == 0 ? "monkey's teeth" : "stitched tail";
                case "Fish_Pit_SafelightShrimp": return i == 0 ? "little claw" : "red tail";
                case "Fish_Pit_TurndownRay": return i == 0 ? "folded corner" : "tail barb";
                case "Fish_Pit_RailPipefish": return i == 0 ? "tube snout" : "curled tail";
                case "Fish_Pit_UpfallJelly": return i == 0 ? "white bell" : "tail of light";
                case "Fish_Pit_Razorfish": return i == 0 ? "silver edge" : "black spine";
                case "Fish_Pit_DarningEel": return i == 0 ? "little jaw" : "needle's eye";
                case "Fish_Pit_NocturneCarp": return i == 0 ? "barbels" : "gold tail";
                case "Fish_Pit_PinsetterCrab": return i == 0 ? "white claw" : "red-striped leg";
                case "Fish_Pit_ForecastFlounder": return i == 0 ? "crooked mouth" : "charted fin";
                case "Fish_Pit_OilCanPuffer": return i == 0 ? "spout" : "tin spines";
                case "Fish_Pit_CaulkingEel": return i == 0 ? "tarry snout" : "tail";
                case "Fish_Pit_MillstoneRay": return i == 0 ? "grooved disc" : "tail";
                case "Fish_Pit_CreamSkimmer": return i == 0 ? "ladle jaw" : "pale fin";
                case "Fish_Pit_SplicingEel": return i == 0 ? "frayed snout" : "three-strand tail";
                case "Fish_Pit_SmokerFish": return i == 0 ? "spout" : "bellows fin";
                case "Fish_Pit_TopiaryPuffer": return i == 0 ? "beak" : "clipped spines";
                case "Fish_Pit_ContrailSwift": return i == 0 ? "sharp snout" : "sickle fin";
                case "Fish_Pit_UdderJelly": return i == 0 ? "soft teat" : "pink bell";
                case "Fish_Pit_CatchlightMinnow": return i == 0 ? "little mouth" : "tail";
                case "Fish_Pit_NurseGoby": return i == 0 ? "little mouth" : "tail";
                case "Fish_Pit_DresserCrab": return i == 0 ? "claw" : "hooked leg";
                case "Fish_Pit_ClearbloodFish": return i == 0 ? "toothed jaw" : "tail";
                case "Fish_Pit_GlasswingButterfly": return i == 0 ? "snout" : "clear fin";
                case "Fish_Pit_MudlarkCrab": return i == 0 ? "little claw" : "legs";
                case "Fish_Pit_CarrionAmphipod": return i == 0 ? "a million mouths" : "the swarm";
                case "Fish_Pit_SalmonShark": return i == 0 ? "teeth" : "shoulder";
                case "Fish_Pit_Spookfish": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_VenusGirdle": return i == 0 ? "sticky lobe" : "ribbon";
                case "Fish_Pit_SeaLily": return i == 0 ? "feather arms" : "stalk";
                case "Fish_Pit_BeardedSeal": return i == 0 ? "teeth" : "flipper";
                case "Fish_Pit_VentMussel": return i == 0 ? "shell edge" : "shell";
                case "Fish_Pit_Ratfish": return i == 0 ? "tooth plates" : "venom spine";
                case "Fish_Pit_TripodFish": return i == 0 ? "mouth" : "fin ray";
                case "Fish_Pit_SabretoothFish": return i == 0 ? "sabre teeth" : "tail";
                case "Fish_Pit_Wolffish": return i == 0 ? "crushing teeth" : "tail";
                case "Fish_Pit_Whipnose": return i == 0 ? "needle teeth" : "lure line";
                case "Fish_Pit_Tubeshoulder": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_CuskEel": return i == 0 ? "soft mouth" : "tail";
                case "Fish_Pit_Eurypterid": return i == 0 ? "grasping legs" : "tail spike";
                case "Fish_Pit_SulphurEel": return i == 0 ? "little teeth" : "tail";
                case "Fish_Pit_SilverDollar": return i == 0 ? "mouth" : "edge";
                case "Fish_Pit_Nudibranch": return i == 0 ? "stinging frills" : "foot";
                case "Fish_Pit_Abalone": return i == 0 ? "shell edge" : "foot";
                case "Fish_Pit_ChoirPipefish": return i == 0 ? "snout" : "tail";
                case "Fish_Pit_Pelagothuria": return i == 0 ? "veil" : "mouth";
                case "Fish_Pit_Argonaut": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_PrismGoby": return i == 0 ? "little mouth" : "clear fins";
                case "Fish_Pit_ScalyfootSnail": return i == 0 ? "iron foot" : "radula";
                case "Fish_Pit_SeepMussel": return i == 0 ? "shell edge" : "byssus";
                case "Fish_Pit_Osedax": return i == 0 ? "plume" : "roots";
                case "Fish_Pit_SinusRay": return i == 0 ? "spark" : "tail";
                case "Fish_Pit_FriezeWrasse": return i == 0 ? "snout" : "tail";
                case "Fish_Pit_CatalogueBlenny": return i == 0 ? "teeth" : "head";
                case "Fish_Pit_GlassComb": return i == 0 ? "lobe" : "combs";
                case "Fish_Pit_BellDrum": return i == 0 ? "head" : "spines";
                case "Fish_Pit_CandlingGoby": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_Halfbeak": return i == 0 ? "beak" : "tail";
                case "Fish_Pit_LatticeFlounder": return i == 0 ? "crooked mouth" : "fringe";
                case "Fish_Pit_SaltPuffer": return i == 0 ? "beak" : "salt crust";
                case "Fish_Pit_TributeDory": return i == 0 ? "telescoping jaws" : "thumb-marked side";
                case "Fish_Pit_NestGourami": return i == 0 ? "mouth" : "trailing fins";
                case "Fish_Pit_FinderGurnard": return i == 0 ? "bony head" : "finger-rays";
                case "Fish_Pit_SteamBlenny": return i == 0 ? "comb teeth" : "frilled brows";
                case "Fish_Pit_MatineeIdol": return i == 0 ? "long snout" : "streamer";
                case "Fish_Pit_MetronomeSquirrelfish": return i == 0 ? "gill spine" : "white-tipped spines";
                case "Fish_Pit_StarPuffer": return i == 0 ? "beak" : "freckled belly";
                case "Fish_Pit_NurseDiscus": return i == 0 ? "mouth" : "rim fins";
                case "Fish_Pit_FrankedRemora": return i == 0 ? "mouth" : "franked sucker";
                case "Fish_Pit_StrongmanGrouper": return i == 0 ? "jaw" : "tail";
                case "Fish_Pit_ZebraShark": return i == 0 ? "mouth" : "spotted tail";
                case "Fish_Pit_SignalmanJack": return i == 0 ? "mouth" : "yellow fins";
                case "Fish_Pit_LampOilBlenny": return i == 0 ? "mouth" : "frilled brows";
                case "Fish_Pit_DivingFlyingfish": return i == 0 ? "mouth" : "wing fins";
                case "Fish_Pit_HaberdasherSole": return i == 0 ? "mouth" : "fringe fin";
                case "Fish_Pit_LecturerLanternfish": return i == 0 ? "mouth" : "pointer";
                case "Fish_Pit_DebutanteMandarin": return i == 0 ? "mouth" : "sail fin";
                case "Fish_Pit_SoapBoxfish": return i == 0 ? "pout" : "box";
                case "Fish_Pit_SchoolTetra": return i == 0 ? "mouth" : "ink-blot";
                case "Fish_Pit_BumblebeeGoby": return i == 0 ? "mouth" : "sucker";
                case "Fish_Pit_MatineeFlashlightfish": return i == 0 ? "mouth" : "light organ";
                case "Fish_Pit_ClockworkSeahorse": return i == 0 ? "snout" : "wind-up key";
                case "Fish_Pit_CrumbBlenny": return i == 0 ? "mouth" : "tufts";
                case "Fish_Pit_DaguerreHatchetfish": return i == 0 ? "mouth" : "keel";
                case "Fish_Pit_PorterLionfish": return i == 0 ? "mouth" : "spines";
                case "Fish_Pit_RinkHalfbeak": return i == 0 ? "needle jaw" : "tail";
                case "Fish_Pit_SherbetNudibranch": return i == 0 ? "mouth" : "cerata";
                case "Fish_Pit_BarberPoleWrasse": return i == 0 ? "mouth" : "fin";
                case "Fish_Pit_TinctureSeahorse": return i == 0 ? "dropper snout" : "tail";
                case "Fish_Pit_PinstripeGoby": return i == 0 ? "mouth" : "fin";
                case "Fish_Pit_BandsmanCornetfish": return i == 0 ? "cornet snout" : "tail";
                case "Fish_Pit_LineCatfish": return i == 0 ? "mouth" : "barbels";
                case "Fish_Pit_CompositorBlenny": return i == 0 ? "mouth" : "fin";
                case "Fish_Pit_WaxAngelfish": return i == 0 ? "mouth" : "fin";
                case "Fish_Pit_FirehouseMolly": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_LoupeGoby": return i == 0 ? "mouth" : "fin";
                case "Fish_Pit_BowlingPuffer": return i == 0 ? "beak" : "spines";
                case "Fish_Pit_MatronWrasse": return i == 0 ? "mouth" : "fin";
                case "Fish_Pit_ForecastTetra": return i == 0 ? "mouth" : "fin";
                case "Fish_Pit_AldermanGrouper": return i == 0 ? "jowls" : "tail";
                case "Fish_Pit_SparkPlugBlenny": return i == 0 ? "electrode" : "tail";
                case "Fish_Pit_ChristeningSprat": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_MillersThumb": return i == 0 ? "wide mouth" : "gill spine";
                case "Fish_Pit_ThumbprintLoach": return i == 0 ? "mouth" : "barbels";
                case "Fish_Pit_RaspFilefish": return i == 0 ? "little beak" : "file spine";
                case "Fish_Pit_HopPipefish": return i == 0 ? "tube snout" : "tail";
                case "Fish_Pit_SpinnersGunnel": return i == 0 ? "mouth" : "frayed tail";
                case "Fish_Pit_HoneycombMoray": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_RosesTetra": return i == 0 ? "mouth" : "painted tail";
                case "Fish_Pit_TowpathTench": return i == 0 ? "barbels" : "tail";
                case "Fish_Pit_ClockingGoby": return i == 0 ? "mouth" : "ringed fin";
                case "Fish_Pit_FancierDragonet": return i == 0 ? "wattled mouth" : "sail fin";
                case "Fish_Pit_PeelFlounder": return i == 0 ? "crooked mouth" : "handle";
                case "Fish_Pit_WickTrimmer": return i == 0 ? "wick scissors" : "tail fan";
                case "Fish_Pit_RoundsCardinal": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_CooperWrasse": return i == 0 ? "mallet mouth" : "tail";
                case "Fish_Pit_EggCowrie": return i == 0 ? "radula" : "mantle";
                case "Fish_Pit_NightCookGurnard": return i == 0 ? "bony head" : "finger-rays";
                case "Fish_Pit_BookmarkPipefish": return i == 0 ? "tube snout" : "tassel";
                case "Fish_Pit_BellAirGoby": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_MoonflowerNudibranch": return i == 0 ? "oral veil" : "cerata";
                case "Fish_Pit_VeilParrotfish": return i == 0 ? "beak" : "tail";
                case "Fish_Pit_CradleWrasse": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_RimecoatSnailfish": return i == 0 ? "sucker disc" : "fin skirt";
                case "Fish_Pit_WeddingShrimp": return i == 0 ? "claws" : "tail fan";
                case "Fish_Pit_EmberLanternshark": return i == 0 ? "lit belly" : "tail";
                case "Fish_Pit_ManOfWarFish": return i == 0 ? "fins" : "tail";
                case "Fish_Pit_AmberSealWorm": return i == 0 ? "bristles" : "jaws";
                case "Fish_Pit_AuroraSeaAngel": return i == 0 ? "wings" : "hooks";
                case "Fish_Pit_VentCrab": return i == 0 ? "claws" : "legs";
                case "Fish_Pit_CinderBlenny": return i == 0 ? "horns" : "teeth";
                case "Fish_Pit_SeepSnailfish": return i == 0 ? "sucker" : "tail";
                case "Fish_Pit_SpringNudibranch": return i == 0 ? "plumes" : "rhinophores";
                case "Fish_Pit_SnipeEel": return i == 0 ? "beak" : "thread of a tail";
                case "Fish_Pit_Ribbonfish": return i == 0 ? "crest" : "red fin";
                case "Fish_Pit_IceWorm": return i == 0 ? "bristles" : "jaws";
                case "Fish_Pit_Lizardfish": return i == 0 ? "needle teeth" : "propping fins";
                case "Fish_Pit_HumGrunt": return i == 0 ? "throat teeth" : "red mouth";
                case "Fish_Pit_CarpenterWrasse": return i == 0 ? "lips" : "sail fin";
                case "Fish_Pit_PigletSquid": return i == 0 ? "tuft of arms" : "grin";
                case "Fish_Pit_NoblePen": return i == 0 ? "golden byssus" : "fan of a shell";
                case "Fish_Pit_Mirrorbelly": return i == 0 ? "mirror sole" : "tube eyes";
                case "Fish_Pit_Tonguefish": return i == 0 ? "fringe fin" : "crowded eyes";
                case "Fish_Pit_Halosaur": return i == 0 ? "thread tail" : "pointed snout";
                case "Fish_Pit_Flapjack": return i == 0 ? "ear fin" : "webbed arms";
                case "Fish_Pit_Lancetfish": return i == 0 ? "sail fin" : "fangs";
                case "Fish_Pit_Kitefin": return i == 0 ? "kite string" : "wing fin";
                case "Fish_Pit_VelvetWhalefish": return i == 0 ? "velvet skin" : "heart blush";
                case "Fish_Pit_Armorhead": return i == 0 ? "helmet plates" : "faceplate";
                case "Fish_Pit_Glassfish": return i == 0 ? "glass bead" : "clear ribs";
                case "Fish_Pit_Sunbather": return i == 0 ? "sun-warmed side" : "stub of a tail";
                case "Fish_Pit_SaltDoctor": return i == 0 ? "rose stripe" : "sucker lips";
                case "Fish_Pit_Dreamfish": return i == 0 ? "gold stripes" : "dream liver";
                case "Fish_Pit_GlassPleco": return i == 0 ? "sucker mouth" : "sail fin";
                case "Fish_Pit_FinderGoatfish": return i == 0 ? "barbels" : "gold stripe";
                case "Fish_Pit_HotWaterCowfish": return i == 0 ? "little horns" : "warm box";
                case "Fish_Pit_PromptWrasse": return i == 0 ? "whispering mouth" : "blue flank";
                case "Fish_Pit_PendulumJelly": return i == 0 ? "brass bell" : "single thread";
                case "Fish_Pit_StarchartCuttle": return i == 0 ? "starry mantle" : "fin skirt";
                case "Fish_Pit_SwaddleRay": return i == 0 ? "satin edge" : "soft wing";
                case "Fish_Pit_LetterPilot": return i == 0 ? "banded flank" : "letter-carrying mouth";
                case "Fish_Pit_ToffeeUrchin": return i == 0 ? "glossy test" : "blunt spines";
                case "Fish_Pit_RingmasterLionfish": return i == 0 ? "whip spines" : "striped flank";
                case "Fish_Pit_TeaTrolleyCrab": return i == 0 ? "urn shell" : "pouring claw";
                case "Fish_Pit_MidnightSwimmer": return i == 0 ? "silver flank" : "tile-blue back";
                case "Fish_Pit_TillCrab": return i == 0 ? "till shell" : "clicking claw";
                case "Fish_Pit_PointerFlashlight": return i == 0 ? "eye lamp" : "black flank";
                case "Fish_Pit_GlitterballPuffer": return i == 0 ? "mirror scales" : "round belly";
                case "Fish_Pit_DarningSnail": return i == 0 ? "darning shell" : "woolly foot";
                case "Fish_Pit_GoldStarfish": return i == 0 ? "gold arm" : "sticky feet";
                case "Fish_Pit_RainbowRunner": return i == 0 ? "striped flank" : "forked tail";
                case "Fish_Pit_Belemnite": return i == 0 ? "stone guard" : "ink sac";
                case "Fish_Pit_Brittlestar": return i == 0 ? "glowing arm" : "central disc";
                case "Fish_Pit_WatchmanGrouper": return i == 0 ? "jaw" : "tail";
                case "Fish_Pit_BlubberSquatLobster": return i == 0 ? "long claws" : "tucked tail";
                case "Fish_Pit_HoarfrostAnemone": return i == 0 ? "frosted tentacles" : "foot";
                case "Fish_Pit_Snailfish": return i == 0 ? "soft mouth" : "tadpole head";
                case "Fish_Pit_BaskingShark": return i == 0 ? "great mouth" : "tail";
                case "Fish_Pit_CirclePuffer": return i == 0 ? "beak" : "spines";
                case "Fish_Pit_Mouthbrooder": return i == 0 ? "mouth" : "head";
                case "Fish_Pit_HornShark": return i == 0 ? "flat teeth" : "horns";
                case "Fish_Pit_Orthocone": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_Liopleurodon": return i == 0 ? "jaws" : "paddles";
                case "Fish_Pit_SpikeSalmon": return i == 0 ? "spikes" : "tail";
                case "Fish_Pit_PitchLamprey": return i == 0 ? "sucker" : "tail";
                case "Fish_Pit_HarpSeal": return i == 0 ? "teeth" : "fore-claws";
                case "Fish_Pit_SnowCrab": return i == 0 ? "claw" : "small claw";
                case "Fish_Pit_Icefish": return i == 0 ? "snout" : "fins";
                case "Fish_Pit_GiantSeaSpider": return i == 0 ? "proboscis" : "legs";
                case "Fish_Pit_Bowhead": return i == 0 ? "head" : "flukes";
                case "Fish_Pit_GlimmerSquid": return i == 0 ? "legs" : "wings";
                case "Fish_Pit_SquatLobster": return i == 0 ? "long claws" : "spines";
                case "Fish_Pit_Rattail": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_VentOctopus": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_Eelpout": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_Lanternfish": return i == 0 ? "nip" : "fins";
                case "Fish_Pit_Loosejaw": return i == 0 ? "jaws" : "fins";
                case "Fish_Pit_BrineCrab": return i == 0 ? "beak" : "wings";
                case "Fish_Pit_BrineSkater": return i == 0 ? "teeth" : "tail";
                case "Fish_Pit_BasketShrimp": return i == 0 ? "claws" : "feelers";
                case "Fish_Pit_Rockfish": return i == 0 ? "mouth" : "spines";
                case "Fish_Pit_Shipworm": return i == 0 ? "shell" : "body";
                case "Fish_Pit_GhostNet": return i == 0 ? "threads" : "net";
                case "Fish_Pit_FlamboyantCuttle": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_HumboldtSquid": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_Pearlfish": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_Cowrie": return i == 0 ? "rasp" : "mantle";
                case "Fish_Pit_Mandarinfish": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_CrystalJelly": return i == 0 ? "threads" : "bell";
                case "Fish_Pit_Cladoselache": return i == 0 ? "jaws" : "spines";
                case "Fish_Pit_Leedsichthys": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_MeteorSnail": return i == 0 ? "iron rasp" : "girdle";
                case "Fish_Pit_Constellation": return i == 0 ? "arms" : "mouth";
                case "Fish_Pit_Remora": return i == 0 ? "mouth" : "sucker";
                case "Fish_Pit_BlackSwallower": return i == 0 ? "jaws" : "stomach";
                case "Fish_Pit_CraterCrab": return i == 0 ? "proboscis" : "body";
                case "Fish_Pit_Earthshine": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_TongueBiter": return i == 0 ? "mandibles" : "legs";
                case "Fish_Pit_ToothHermit": return i == 0 ? "fangs" : "tail";
                case "Fish_Pit_CloudWhale": return i == 0 ? "tail club" : "beak";
                case "Fish_Pit_Owlfish": return i == 0 ? "beak" : "talons";
                case "Fish_Pit_Corpuscle": return i == 0 ? "jaws" : "rim";
                case "Fish_Pit_WhiteCell": return i == 0 ? "engulf" : "pseudopod";
                case "Fish_Pit_Batfish": return i == 0 ? "lips" : "fins";
                case "Fish_Pit_Sexton": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_Archivist": return i == 0 ? "arm fins" : "wide mouth";
                case "Fish_Pit_CandleJelly": return i == 0 ? "bill" : "wings";
                case "Fish_Pit_Jewelfish": return i == 0 ? "beak" : "helmet";
                case "Fish_Pit_GlassEel": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_Clapper": return i == 0 ? "snout shield" : "yellow tail";
                case "Fish_Pit_PortholeOctopus": return i == 0 ? "fangs" : "palps";
                case "Fish_Pit_BloombackDugong": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_GoldenManta": return i == 0 ? "mouth" : "wings";
                case "Fish_Pit_SnowballSunfish": return i == 0 ? "horns" : "head";
                case "Fish_Pit_CrownedCrab": return i == 0 ? "claws" : "legs";
                case "Fish_Pit_GhostWhale": return i == 0 ? "jaws" : "flukes";
                case "Fish_Pit_ImmortalJelly": return i == 0 ? "threads" : "bell";
                case "Fish_Pit_PhoenixFish": return i == 0 ? "mouth" : "burning fins";
                case "Fish_Pit_PhantomJelly": return i == 0 ? "arms" : "bell";
                case "Fish_Pit_StellerSeaCow": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_GlassStag": return i == 0 ? "claws" : "antlers";
                case "Fish_Pit_WhiteWaterBear": return i == 0 ? "crown" : "toe";
                case "Fish_Pit_BlueWhale": return i == 0 ? "baleen" : "flukes";
                case "Fish_Pit_Titanichthys": return i == 0 ? "jaw plates" : "tail";
                case "Fish_Pit_AuroraSiren": return i == 0 ? "mouth" : "flippers";
                case "Fish_Pit_KettleOctopus": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_AsphaltSturgeon": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_BrimstoneHellbender": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_ChoirmasterAngler": return i == 0 ? "jaws" : "baton";
                case "Fish_Pit_LookingGlassRay": return i == 0 ? "tongue" : "tail";
                case "Fish_Pit_DriftingEye": return i == 0 ? "threads" : "lid";
                case "Fish_Pit_LanternWhaleShark": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_PickledPlesiosaur": return i == 0 ? "bill" : "wings";
                case "Fish_Pit_SpongeHermit": return i == 0 ? "claws" : "legs";
                case "Fish_Pit_BarnacleShark": return i == 0 ? "horns" : "head";
                case "Fish_Pit_PaperArgonaut": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_PearlDragon": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_PrismCuttle": return i == 0 ? "beak" : "feet";
                case "Fish_Pit_Hallucigenia": return i == 0 ? "mouth" : "spines";
                case "Fish_Pit_WishingStar": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_LeviathanCalf": return i == 0 ? "jaws" : "coils";
                case "Fish_Pit_MoonHare": return i == 0 ? "mouth" : "foot";
                case "Fish_Pit_ToothFairy": return i == 0 ? "mouth" : "wings";
                case "Fish_Pit_ThunderRay": return i == 0 ? "beak" : "talons";
                case "Fish_Pit_PacemakerJelly": return i == 0 ? "threads" : "bell";
                case "Fish_Pit_StoneCarp": return i == 0 ? "stone jaws" : "stone tail";
                case "Fish_Pit_Bookworm": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_Hummingfish": return i == 0 ? "beak" : "fins";
                case "Fish_Pit_ClockworkSnail": return i == 0 ? "mouth" : "foot";
                case "Fish_Pit_EggThief": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_NursemaidShrimp": return i == 0 ? "brushes" : "tail";
                case "Fish_Pit_PrunerCrab": return i == 0 ? "crossed beak" : "tail";
                case "Fish_Pit_Hatchling": return i == 0 ? "mouth" : "yolk";
                case "Fish_Pit_BroodEel": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_EggWarden": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_EggMother": return i == 0 ? "lips" : "fins";
                case "Fish_Pit_UpsideDownCatfish": return i == 0 ? "barbels" : "fins";
                case "Fish_Pit_BlueDragon": return i == 0 ? "mouth" : "stings";
                case "Fish_Pit_BlueButton": return i == 0 ? "mouth" : "fringe";
                case "Fish_Pit_CassiopeaJelly": return i == 0 ? "arms" : "bell";
                case "Fish_Pit_KeelShark": return i == 0 ? "fangs" : "net";
                case "Fish_Pit_MoonGazer": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_EveningRay": return i == 0 ? "lips" : "feelers";
                case "Fish_Pit_LashMite": return i == 0 ? "mouthparts" : "legs";
                case "Fish_Pit_Tearfish": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_Floater": return i == 0 ? "end" : "knots";
                case "Fish_Pit_CataractJelly": return i == 0 ? "veins" : "film";
                case "Fish_Pit_LidCrab": return i == 0 ? "pincers" : "lids";
                case "Fish_Pit_Sandmonger": return i == 0 ? "pouch" : "fins";
                case "Fish_Pit_PotHermit": return i == 0 ? "pincers" : "whip";
                case "Fish_Pit_Sugarfish": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_LadleEel": return i == 0 ? "ladle snout" : "tail";
                case "Fish_Pit_Scullion": return i == 0 ? "mouth" : "whiskers";
                case "Fish_Pit_CleaverPrawn": return i == 0 ? "forelegs" : "tail";
                case "Fish_Pit_SteamJelly": return i == 0 ? "wings" : "tails";
                case "Fish_Pit_StockpotTurtle": return i == 0 ? "teeth" : "hooves";
                case "Fish_Pit_Saltfin": return i == 0 ? "mouth" : "crust";
                case "Fish_Pit_HaliteCrab": return i == 0 ? "tail spike" : "shell";
                case "Fish_Pit_SaltSunfish": return i == 0 ? "mouth" : "mantle";
                case "Fish_Pit_PillarEel": return i == 0 ? "snout" : "tail";
                case "Fish_Pit_BrineShark": return i == 0 ? "saw" : "tail";
                case "Fish_Pit_CenserJelly": return i == 0 ? "mouths" : "tube";
                case "Fish_Pit_RoseRay": return i == 0 ? "spines" : "test";
                case "Fish_Pit_Coinfish": return i == 0 ? "mouth" : "sides";
                case "Fish_Pit_BucketCrab": return i == 0 ? "bill" : "wings";
                case "Fish_Pit_RopeEel": return i == 0 ? "coils" : "knot";
                case "Fish_Pit_WishJelly": return i == 0 ? "bill" : "wings";
                case "Fish_Pit_PennyShark": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_Grubber": return i == 0 ? "teeth" : "nose";
                case "Fish_Pit_PennyTurtle": return i == 0 ? "tusks" : "hooves";
                case "Fish_Pit_Gawper": return i == 0 ? "mouth" : "eyes";
                case "Fish_Pit_GlassLicker": return i == 0 ? "sucker" : "fins";
                case "Fish_Pit_Docent": return i == 0 ? "mouth" : "sash";
                case "Fish_Pit_TankJelly": return i == 0 ? "mouth" : "thorny tail";
                case "Fish_Pit_Turnkey": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_Snorer": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_CuratorRay": return i == 0 ? "bill" : "wings";
                case "Fish_Pit_Tagfish": return i == 0 ? "mouthparts" : "legs";
                case "Fish_Pit_SockEel": return i == 0 ? "mouth" : "cerata";
                case "Fish_Pit_ClerkCrab": return i == 0 ? "snapping claw" : "small claw";
                case "Fish_Pit_MothJelly": return i == 0 ? "mouth" : "wings";
                case "Fish_Pit_NightPorter": return i == 0 ? "beak teeth" : "fins";
                case "Fish_Pit_WatchSnail": return i == 0 ? "valves" : "mantle";
                case "Fish_Pit_UnclaimedWhale": return i == 0 ? "tusks" : "flippers";
                case "Fish_Pit_Soapfish": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_LoofahCrab": return i == 0 ? "stomach" : "tube feet";
                case "Fish_Pit_TowelRay": return i == 0 ? "pharynx" : "ruffles";
                case "Fish_Pit_SteamEel": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_ScaldShark": return i == 0 ? "fangs" : "tail";
                case "Fish_Pit_PlugSnail": return i == 0 ? "siphons" : "tunic";
                case "Fish_Pit_BathMatron": return i == 0 ? "jaws" : "bulk";
                case "Fish_Pit_Usherfish": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_CurtainJelly": return i == 0 ? "mouth" : "veil tail";
                case "Fish_Pit_PromptCrab": return i == 0 ? "pointed mouth" : "thread fins";
                case "Fish_Pit_GhostLightJelly": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_Understudy": return i == 0 ? "fangs" : "claws";
                case "Fish_Pit_FootlightSnail": return i == 0 ? "mandibles" : "lantern";
                case "Fish_Pit_Diva": return i == 0 ? "hands" : "teeth";
                case "Fish_Pit_Cogfish": return i == 0 ? "radula" : "shell";
                case "Fish_Pit_TickCrab": return i == 0 ? "mouthparts" : "shell";
                case "Fish_Pit_PendulumRay": return i == 0 ? "arms" : "stalk";
                case "Fish_Pit_CuckooEel": return i == 0 ? "jaws" : "spines";
                case "Fish_Pit_RatchetShark": return i == 0 ? "club" : "tail fan";
                case "Fish_Pit_HourglassSnail": return i == 0 ? "proboscis" : "body";
                case "Fish_Pit_Grandfather": return i == 0 ? "jaws" : "flippers";
                case "Fish_Pit_Lensfish": return i == 0 ? "mouthparts" : "antennae";
                case "Fish_Pit_OrreryCrab": return i == 0 ? "arms" : "disc";
                case "Fish_Pit_ChartRay": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_CometEel": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_EclipseShark": return i == 0 ? "teeth" : "flippers";
                case "Fish_Pit_MoonSnail": return i == 0 ? "radula" : "shell";
                case "Fish_Pit_Astronomer": return i == 0 ? "tusk" : "flukes";
                case "Fish_Pit_CradleFry": return i == 0 ? "mouth" : "fin fold";
                case "Fish_Pit_RattleCrab": return i == 0 ? "mouth" : "box";
                case "Fish_Pit_MobileJelly": return i == 0 ? "cirri" : "stalks";
                case "Fish_Pit_LullabyEel": return i == 0 ? "snout" : "tail";
                case "Fish_Pit_BogeyShark": return i == 0 ? "gape" : "fins";
                case "Fish_Pit_NightlightSnail": return i == 0 ? "mantle" : "shell";
                case "Fish_Pit_Nursemaid": return i == 0 ? "muzzle" : "flippers";
                case "Fish_Pit_Stampfish": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_FrankingCrab": return i == 0 ? "paddle" : "tail";
                case "Fish_Pit_EnvelopeRay": return i == 0 ? "valves" : "foot";
                case "Fish_Pit_SealingWaxEel": return i == 0 ? "bristles" : "jaws";
                case "Fish_Pit_DeadLetterShark": return i == 0 ? "jaws" : "disc";
                case "Fish_Pit_InkwellSnail": return i == 0 ? "crown" : "tube";
                case "Fish_Pit_Postmaster": return i == 0 ? "bill" : "wings";
                case "Fish_Pit_CandyflossJelly": return i == 0 ? "polyps" : "fluff";
                case "Fish_Pit_HooplaCrab": return i == 0 ? "beak" : "flippers";
                case "Fish_Pit_DodgemRay": return i == 0 ? "beak" : "spines";
                case "Fish_Pit_GhostTrainEel": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_BarkerShark": return i == 0 ? "beak" : "wings";
                case "Fish_Pit_MirrorCarp": return i == 0 ? "mouth" : "wings";
                case "Fish_Pit_CalliopeWhale": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_KeeperWrasse": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_PeanutCrab": return i == 0 ? "claws" : "legs";
                case "Fish_Pit_SawdustFlounder": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_Escapologist": return i == 0 ? "teeth" : "spines";
                case "Fish_Pit_TigerShark": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_BarsEel": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_SeaElephant": return i == 0 ? "nose" : "flippers";
                case "Fish_Pit_PorterCrab": return i == 0 ? "jaws" : "fins";
                case "Fish_Pit_SignalRay": return i == 0 ? "head" : "wings";
                case "Fish_Pit_WhistleFish": return i == 0 ? "snout" : "fins";
                case "Fish_Pit_CoalEel": return i == 0 ? "mouth" : "body";
                case "Fish_Pit_GuardShark": return i == 0 ? "sword" : "tail";
                case "Fish_Pit_TailLampSnail": return i == 0 ? "jaws" : "body";
                case "Fish_Pit_NightMail": return i == 0 ? "mouth" : "combs";
                case "Fish_Pit_LensJelly": return i == 0 ? "bell" : "threads";
                case "Fish_Pit_FoghornCod": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_StairEel": return i == 0 ? "beak" : "wings";
                case "Fish_Pit_WreckerAngler": return i == 0 ? "jaws" : "lure";
                case "Fish_Pit_Wickfish": return i == 0 ? "perching rays" : "mouth";
                case "Fish_Pit_BeamRay": return i == 0 ? "barb" : "wings";
                case "Fish_Pit_Lightkeeper": return i == 0 ? "jaws" : "fins";
                case "Fish_Pit_BathingCapJelly": return i == 0 ? "polyps" : "stalk";
                case "Fish_Pit_CostumeMullet": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_DeckchairCrab": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_TurnstileEel": return i == 0 ? "mouth" : "coils";
                case "Fish_Pit_ChlorineRay": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_DrainShark": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_Lifeguard": return i == 0 ? "teeth" : "head";
                case "Fish_Pit_MannequinCrab": return i == 0 ? "bill" : "wings";
                case "Fish_Pit_HatboxSnail": return i == 0 ? "stalk" : "valves";
                case "Fish_Pit_PriceTagSquid": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_LiftAngler": return i == 0 ? "fangs" : "bell";
                case "Fish_Pit_FurCuttle": return i == 0 ? "horns" : "head";
                case "Fish_Pit_FloorwalkerShark": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_GrottoSeal": return i == 0 ? "antlers" : "teeth";
                case "Fish_Pit_UsherCrab": return i == 0 ? "mouth" : "spines";
                case "Fish_Pit_DomeJelly": return i == 0 ? "tail" : "house";
                case "Fish_Pit_OrreryFish": return i == 0 ? "jaws" : "shell";
                case "Fish_Pit_ProjectorOctopus": return i == 0 ? "jaws" : "head";
                case "Fish_Pit_MeteorEel": return i == 0 ? "spines" : "fins";
                case "Fish_Pit_BlackoutShark": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_CraterWhale": return i == 0 ? "beak" : "spines";
                case "Fish_Pit_WaltzCrab": return i == 0 ? "bill" : "wings";
                case "Fish_Pit_ChandelierJelly": return i == 0 ? "jaws" : "threads";
                case "Fish_Pit_SequinFish": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_TangoSquid": return i == 0 ? "spines" : "mouth";
                case "Fish_Pit_MaskCuttle": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_CutInShark": return i == 0 ? "bill" : "wings";
                case "Fish_Pit_WallflowerWhale": return i == 0 ? "teeth" : "head";
                case "Fish_Pit_OddSockCrab": return i == 0 ? "tentacles" : "tube feet";
                case "Fish_Pit_SudsJelly": return i == 0 ? "barrels" : "froth";
                case "Fish_Pit_LintFish": return i == 0 ? "jaws" : "bristles";
                case "Fish_Pit_SpinSquid": return i == 0 ? "beak" : "flukes";
                case "Fish_Pit_IroningRay": return i == 0 ? "plates" : "legs";
                case "Fish_Pit_TumbleShark": return i == 0 ? "fangs" : "coils";
                case "Fish_Pit_DryerSeal": return i == 0 ? "claws" : "jaws";
                case "Fish_Pit_ChalkCrab": return i == 0 ? "threads" : "shell";
                case "Fish_Pit_PencilFish": return i == 0 ? "snout" : "fins";
                case "Fish_Pit_HopscotchSnail": return i == 0 ? "tongue" : "head";
                case "Fish_Pit_TruantSquid": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_PrefectCuttle": return i == 0 ? "jaws" : "case";
                case "Fish_Pit_HeadmasterShark": return i == 0 ? "bill" : "wings";
                case "Fish_Pit_LollipopWhale": return i == 0 ? "tusks" : "trunk";
                case "Fish_Pit_PottingCrab": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_GreenflyJelly": return i == 0 ? "mouthparts" : "antennae";
                case "Fish_Pit_LadybirdSnail": return i == 0 ? "jaws" : "wing cases";
                case "Fish_Pit_HawkmothSquid": return i == 0 ? "teeth" : "wings";
                case "Fish_Pit_NightshadeCuttle": return i == 0 ? "venom bite" : "hands";
                case "Fish_Pit_ThornShark": return i == 0 ? "hooked bill" : "talons";
                case "Fish_Pit_OrchidWhale": return i == 0 ? "claws" : "shell";
                case "Fish_Pit_PopcornCrab": return i == 0 ? "pincers" : "jaws";
                case "Fish_Pit_IcesJelly": return i == 0 ? "bristles" : "cone";
                case "Fish_Pit_ReelSnail": return i == 0 ? "jaws" : "coils";
                case "Fish_Pit_NewsreelSquid": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_UsheretteCuttle": return i == 0 ? "snout" : "wings";
                case "Fish_Pit_LateShowShark": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_SilverScreenWhale": return i == 0 ? "fists" : "teeth";
                case "Fish_Pit_TinSoldierCrab": return i == 0 ? "mandibles" : "sting";
                case "Fish_Pit_MarbleJelly": return i == 0 ? "hairs" : "cells";
                case "Fish_Pit_SpinningTopSnail": return i == 0 ? "bill" : "feet";
                case "Fish_Pit_JackInTheBoxSquid": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_PuppetCuttle": return i == 0 ? "tongue" : "jaws";
                case "Fish_Pit_NutcrackerShark": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_TeddySeal": return i == 0 ? "horns" : "head";
                case "Fish_Pit_CrustyCrab": return i == 0 ? "bill" : "claws";
                case "Fish_Pit_DoughJelly": return i == 0 ? "teeth" : "feet";
                case "Fish_Pit_BunSnail": return i == 0 ? "spines" : "teeth";
                case "Fish_Pit_YeastSquid": return i == 0 ? "snout" : "teeth";
                case "Fish_Pit_FlourCuttle": return i == 0 ? "teeth" : "hind feet";
                case "Fish_Pit_RollingPinShark": return i == 0 ? "horn" : "bulk";
                case "Fish_Pit_WeddingCakeWhale": return i == 0 ? "bill" : "wings";
                case "Fish_Pit_TripodCrab": return i == 0 ? "kick" : "head";
                case "Fish_Pit_FlashbulbJelly": return i == 0 ? "mouthparts" : "shell";
                case "Fish_Pit_SepiaSnail": return i == 0 ? "proboscis" : "wings";
                case "Fish_Pit_NegativeSquid": return i == 0 ? "teeth" : "hooves";
                case "Fish_Pit_DarkroomCuttle": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_ShutterShark": return i == 0 ? "talons" : "beak";
                case "Fish_Pit_SepiaWhale": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_BellhopCrab": return i == 0 ? "teeth" : "hands";
                case "Fish_Pit_RoomServiceJelly": return i == 0 ? "claws" : "scales";
                case "Fish_Pit_DoormanSnail": return i == 0 ? "beak" : "spurs";
                case "Fish_Pit_SleepwalkerSquid": return i == 0 ? "teeth" : "hands";
                case "Fish_Pit_ChambermaidCuttle": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_DoNotDisturbShark": return i == 0 ? "dagger claw" : "casque";
                case "Fish_Pit_HoneymoonWhale": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_RollerCrab": return i == 0 ? "teeth" : "paws";
                case "Fish_Pit_DiscoBallJelly": return i == 0 ? "jaws" : "wing-fins";
                case "Fish_Pit_OrganistSnail": return i == 0 ? "beak" : "tail";
                case "Fish_Pit_CouplesSkateSquid": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_SkateKeyCuttle": return i == 0 ? "jaws" : "kick";
                case "Fish_Pit_SpeedSkateShark": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_MirrorballWhale": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_SundaeCrab": return i == 0 ? "teeth" : "paws";
                case "Fish_Pit_WaferJelly": return i == 0 ? "polyps" : "stalk";
                case "Fish_Pit_SprinkleSnail": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_BrainFreezeSquid": return i == 0 ? "teeth" : "paws";
                case "Fish_Pit_ScoopCuttle": return i == 0 ? "teeth" : "tail";
                case "Fish_Pit_KnickerbockerShark": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_NeapolitanWhale": return i == 0 ? "mandibles" : "segments";
                case "Fish_Pit_LatherCrab": return i == 0 ? "mouthparts" : "kick";
                case "Fish_Pit_PoleJelly": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_WaxSnail": return i == 0 ? "sting" : "legs";
                case "Fish_Pit_StropSquid": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_QuiffCuttle": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_CutThroatShark": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_HotTowelWhale": return i == 0 ? "horns" : "hooves";
                case "Fish_Pit_PillCrab": return i == 0 ? "teeth" : "paws";
                case "Fish_Pit_CarboyJelly": return i == 0 ? "jaws" : "wings";
                case "Fish_Pit_CoughDropSnail": return i == 0 ? "teeth" : "paws";
                case "Fish_Pit_LeechSquid": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_PestleCuttle": return i == 0 ? "bill" : "claws";
                case "Fish_Pit_PoisonShark": return i == 0 ? "venomous bite" : "claws";
                case "Fish_Pit_ApothecaryWhale": return i == 0 ? "claws" : "tongue";
                case "Fish_Pit_PinCrab": return i == 0 ? "teeth" : "quills";
                case "Fish_Pit_TapeJelly": return i == 0 ? "beak" : "tapes";
                case "Fish_Pit_ThimbleSnail": return i == 0 ? "teeth" : "paws";
                case "Fish_Pit_ShearsSquid": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_ChalkCuttle": return i == 0 ? "spur" : "bill";
                case "Fish_Pit_NeedleShark": return i == 0 ? "sting" : "mandibles";
                case "Fish_Pit_BoltWhale": return i == 0 ? "horns" : "hooves";
                case "Fish_Pit_CornetCrab": return i == 0 ? "beak" : "wings";
                case "Fish_Pit_SheetMusicJelly": return i == 0 ? "proboscis" : "wings";
                case "Fish_Pit_BenchSnail": return i == 0 ? "teeth" : "rump";
                case "Fish_Pit_BatonSquid": return i == 0 ? "forelegs" : "jaws";
                case "Fish_Pit_CymbalCuttle": return i == 0 ? "mouthparts" : "wings";
                case "Fish_Pit_TubaShark": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_EuphoniumWhale": return i == 0 ? "beak" : "tail";
                case "Fish_Pit_JackCrab": return i == 0 ? "bill" : "claws";
                case "Fish_Pit_CordJelly": return i == 0 ? "jaws" : "slime";
                case "Fish_Pit_BakeliteSnail": return i == 0 ? "teeth" : "paws";
                case "Fish_Pit_DialSquid": return i == 0 ? "teeth" : "tail";
                case "Fish_Pit_LampCuttle": return i == 0 ? "beak" : "wings";
                case "Fish_Pit_PartyLineShark": return i == 0 ? "claws" : "jaws";
                case "Fish_Pit_TrunkCallWhale": return i == 0 ? "trunk" : "hooves";
                case "Fish_Pit_TypeCrab": return i == 0 ? "teeth" : "paws";
                case "Fish_Pit_InkJelly": return i == 0 ? "horns" : "head";
                case "Fish_Pit_GalleySnail": return i == 0 ? "jaws" : "hands";
                case "Fish_Pit_PressSquid": return i == 0 ? "hands" : "teeth";
                case "Fish_Pit_ProofCuttle": return i == 0 ? "jaws" : "legs";
                case "Fish_Pit_GuillotineShark": return i == 0 ? "talons" : "beak";
                case "Fish_Pit_BroadsheetWhale": return i == 0 ? "beak" : "wings";
                case "Fish_Pit_WickCrab": return i == 0 ? "jaws" : "fins";
                case "Fish_Pit_DripJelly": return i == 0 ? "mouth" : "legs";
                case "Fish_Pit_SealSnail": return i == 0 ? "teeth" : "pads";
                case "Fish_Pit_MouldSquid": return i == 0 ? "beak" : "wings";
                case "Fish_Pit_LikenessCuttle": return i == 0 ? "beak" : "legs";
                case "Fish_Pit_CurtainShark": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_EffigyWhale": return i == 0 ? "beak" : "feet";
                case "Fish_Pit_HydrantCrab": return i == 0 ? "spicules" : "mouth";
                case "Fish_Pit_HelmetJelly": return i == 0 ? "bill" : "claws";
                case "Fish_Pit_BucketSnail": return i == 0 ? "teeth" : "paws";
                case "Fish_Pit_HoseSquid": return i == 0 ? "fangs" : "spit";
                case "Fish_Pit_EmberCuttle": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_AlarmShark": return i == 0 ? "beak" : "talons";
                case "Fish_Pit_EngineWhale": return i == 0 ? "tail spikes" : "beak";
                case "Fish_Pit_TicketCrab": return i == 0 ? "mouthparts" : "legs";
                case "Fish_Pit_LedgerSnail": return i == 0 ? "jaws" : "legs";
                case "Fish_Pit_ThreeBallJelly": return i == 0 ? "teeth" : "hands";
                case "Fish_Pit_GrilleEel": return i == 0 ? "horns" : "hooves";
                case "Fish_Pit_TallowCuttle": return i == 0 ? "jaws" : "fins";
                case "Fish_Pit_BrokerShark": return i == 0 ? "beak" : "wings";
                case "Fish_Pit_PledgeWhale": return i == 0 ? "head" : "feet";
                case "Fish_Pit_TenpinCrab": return i == 0 ? "bill" : "feet";
                case "Fish_Pit_BallSnail": return i == 0 ? "jaws" : "legs";
                case "Fish_Pit_ShoeJelly": return i == 0 ? "teeth" : "feet";
                case "Fish_Pit_GutterEel": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_ScoreCuttle": return i == 0 ? "tongue" : "claws";
                case "Fish_Pit_StrikeShark": return i == 0 ? "horns" : "hooves";
                case "Fish_Pit_PerfectGameWhale": return i == 0 ? "tusks" : "feet";
                case "Fish_Pit_BedpanCrab": return i == 0 ? "bill" : "feet";
                case "Fish_Pit_ThermometerSnail": return i == 0 ? "teeth" : "fingers";
                case "Fish_Pit_BandageJelly": return i == 0 ? "jaws" : "feet";
                case "Fish_Pit_DripEel": return i == 0 ? "proboscis" : "legs";
                case "Fish_Pit_StarchCuttle": return i == 0 ? "horns" : "hooves";
                case "Fish_Pit_NightSisterShark": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_LinenWhale": return i == 0 ? "horns" : "head";
                case "Fish_Pit_BarometerCrab": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_RainGaugeSnail": return i == 0 ? "rostrum" : "legs";
                case "Fish_Pit_WindsockJelly": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_IsobarEel": return i == 0 ? "fangs" : "legs";
                case "Fish_Pit_CloudCuttle": return i == 0 ? "teeth" : "hooves";
                case "Fish_Pit_SquallShark": return i == 0 ? "talons" : "beak";
                case "Fish_Pit_RainbowWhale": return i == 0 ? "horns" : "head";
                case "Fish_Pit_StampCrab": return i == 0 ? "tusks" : "hooves";
                case "Fish_Pit_BallotSnail": return i == 0 ? "teeth" : "paws";
                case "Fish_Pit_BuntingJelly": return i == 0 ? "bill" : "claws";
                case "Fish_Pit_RibbonEel": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_MinuteCuttle": return i == 0 ? "beak" : "feet";
                case "Fish_Pit_MayorShark": return i == 0 ? "teeth" : "hands";
                case "Fish_Pit_ChainOfOfficeWhale": return i == 0 ? "tusks" : "trunk";
                case "Fish_Pit_SpannerCrab": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_SumpSnail": return i == 0 ? "bill" : "feet";
                case "Fish_Pit_InnerTubeJelly": return i == 0 ? "antlers" : "hooves";
                case "Fish_Pit_DipstickEel": return i == 0 ? "snout" : "claws";
                case "Fish_Pit_GoggleCuttle": return i == 0 ? "mouth" : "toes";
                case "Fish_Pit_TowTruckShark": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_CharabancWhale": return i == 0 ? "teeth" : "hooves";
                case "Fish_Pit_CaulkingCrab": return i == 0 ? "mandibles" : "legs";
                case "Fish_Pit_TarSnail": return i == 0 ? "jaws" : "legs";
                case "Fish_Pit_SailJelly": return i == 0 ? "bill" : "fins";
                case "Fish_Pit_KeelEel": return i == 0 ? "bill" : "feet";
                case "Fish_Pit_PlumbLineCuttle": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_AdzeShark": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_FigureheadWhale": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_MillstoneCrab": return i == 0 ? "teeth" : "tail";
                case "Fish_Pit_SackSnail": return i == 0 ? "claws" : "snout";
                case "Fish_Pit_ChaffJelly": return i == 0 ? "bill" : "claws";
                case "Fish_Pit_MillraceEel": return i == 0 ? "horns" : "hooves";
                case "Fish_Pit_HopperCuttle": return i == 0 ? "teeth" : "wings";
                case "Fish_Pit_SluiceShark": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_WaterwheelWhale": return i == 0 ? "horns" : "hooves";
                case "Fish_Pit_ClayCrab": return i == 0 ? "sting" : "mandibles";
                case "Fish_Pit_GlazeSnail": return i == 0 ? "jaws" : "bristles";
                case "Fish_Pit_SlipJelly": return i == 0 ? "mouth" : "fins";
                case "Fish_Pit_ThrowingEel": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_SaggerCuttle": return i == 0 ? "beak" : "feet";
                case "Fish_Pit_KilnShark": return i == 0 ? "jaws" : "claws";
                case "Fish_Pit_BottleKilnWhale": return i == 0 ? "teeth" : "hands";
                case "Fish_Pit_AnvilCrab": return i == 0 ? "bill" : "claws";
                case "Fish_Pit_BellowsJelly": return i == 0 ? "beak" : "feet";
                case "Fish_Pit_HorseshoeSnail": return i == 0 ? "jaws" : "toes";
                case "Fish_Pit_TongsEel": return i == 0 ? "mandibles" : "legs";
                case "Fish_Pit_QuenchCuttle": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_FarrierShark": return i == 0 ? "fangs" : "rattle";
                case "Fish_Pit_ShireWhale": return i == 0 ? "horn" : "hooves";
                case "Fish_Pit_CaskCrab": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_FrothJelly": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_MaltSnail": return i == 0 ? "beak" : "legs";
                case "Fish_Pit_BungEel": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_CopperCuttle": return i == 0 ? "teeth" : "hands";
                case "Fish_Pit_DraymanShark": return i == 0 ? "talons" : "beak";
                case "Fish_Pit_VatWhale": return i == 0 ? "tail club" : "claws";
                case "Fish_Pit_ChurnCrab": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_CreamJelly": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_CurdSnail": return i == 0 ? "teeth" : "quills";
                case "Fish_Pit_WheyEel": return i == 0 ? "mouth" : "tail";
                case "Fish_Pit_ButterCuttle": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_MilkmaidShark": return i == 0 ? "beak" : "forelegs";
                case "Fish_Pit_HerdWhale": return i == 0 ? "horns" : "hooves";
                case "Fish_Pit_HempCrab": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_TwineJelly": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_OakumSnail": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_HawserEel": return i == 0 ? "horns" : "hooves";
                case "Fish_Pit_KnotCuttle": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_RopemakerShark": return i == 0 ? "fangs" : "coils";
                case "Fish_Pit_BellWhale": return i == 0 ? "horns" : "beak";
                case "Fish_Pit_CombCrab": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_SmokeJelly": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_PropolisSnail": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_DroneEel": return i == 0 ? "bill" : "claws";
                case "Fish_Pit_SwarmCuttle": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_QueenShark": return i == 0 ? "talons" : "beak";
                case "Fish_Pit_HiveWhale": return i == 0 ? "tusks" : "trunk";
                case "Fish_Pit_WindlassCrab": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_SluiceJelly": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_PuddleSnail": return i == 0 ? "bill" : "feet";
                case "Fish_Pit_LeggerEel": return i == 0 ? "mandibles" : "legs";
                case "Fish_Pit_TillerCuttle": return i == 0 ? "teeth" : "webbed fingers";
                case "Fish_Pit_PaddleShark": return i == 0 ? "bill" : "feet";
                case "Fish_Pit_PaintedWhale": return i == 0 ? "thumb spikes" : "beak";
                case "Fish_Pit_GritCrab": return i == 0 ? "beak" : "claws";
                case "Fish_Pit_DownJelly": return i == 0 ? "bill" : "feet";
                case "Fish_Pit_RingSnail": return i == 0 ? "teeth" : "hands";
                case "Fish_Pit_CooingEel": return i == 0 ? "bill" : "feet";
                case "Fish_Pit_BasketCuttle": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_PeregrineShark": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_HomingWhale": return i == 0 ? "beak" : "feet";
                case "Fish_Pit_MantisShrimp": return i == 0 ? "mouth" : "shock";
                case "Fish_Pit_CombJelly": return i == 0 ? "touch" : "touch";
                case "Fish_Pit_Trilobite": return i == 0 ? "legs" : "legs";
                case "Fish_Pit_Mosasaur": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_CometCrab": return i == 0 ? "spines" : "lantern";
                case "Fish_Pit_StarWhale": return i == 0 ? "stinging threads" : "bells";
                case "Fish_Pit_LanternThief": return i == 0 ? "jaws" : "lure";
                case "Fish_Pit_GrottoBull": return i == 0 ? "tusks" : "bulk";
                case "Fish_Pit_Ironfoot": return i == 0 ? "radula" : "iron foot";
                case "Fish_Pit_AmberSleeper": return i == 0 ? "jaws" : "lobed fins";
                case "Fish_Pit_WreckBorer": return i == 0 ? "shell-blades" : "pallets";
                case "Fish_Pit_LashViper": return i == 0 ? "fangs" : "coils";
                case "Fish_Pit_SteepleCrab": return i == 0 ? "great claw" : "walking legs";
                case "Fish_Pit_OldJaw": return i == 0 ? "jaw blades" : "armoured head";
                case "Fish_Pit_Listener": return i == 0 ? "round mouth" : "blind head";
                case "Fish_Pit_ZodiacRay": return i == 0 ? "wing edge" : "barbed tail";
                case "Fish_Pit_TheOther": return i == 0 ? "glass edge" : "coil";
                case "Fish_Pit_Hoardmother": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_Stormwing": return i == 0 ? "wing edge" : "barb";
                case "Fish_Pit_Cantor": return i == 0 ? "great jaw" : "pipe spines";
                case "Fish_Pit_Lightcatcher": return i == 0 ? "glass edge" : "tail barb";
                case "Fish_Pit_PitchWyrm": return i == 0 ? "hagfish mouth" : "tarred tail";
                case "Fish_Pit_Smasher": return i == 0 ? "smashing club" : "tail fan";
                case "Fish_Pit_Shroud": return i == 0 ? "stinging curtains" : "bell";
                case "Fish_Pit_Vesper": return i == 0 ? "spined cloak" : "filament";
                case "Fish_Pit_Clearblood": return i == 0 ? "crocodile jaws" : "glass tail";
                case "Fish_Pit_Fleeceworm": return i == 0 ? "red crown" : "fleeced rings";
                case "Fish_Pit_Skygazer": return i == 0 ? "upturned jaws" : "venom spine";
                case "Fish_Pit_Barrenmaker": return i == 0 ? "lantern teeth" : "lance spines";
                case "Fish_Pit_CinderIguana": return i == 0 ? "blunt jaws" : "saw-crested tail";
                case "Fish_Pit_Chainmother": return i == 0 ? "stinging threads" : "swimming bells";
                case "Fish_Pit_Quern": return i == 0 ? "grinding plates" : "whip of a tail";
                case "Fish_Pit_Glory": return i == 0 ? "great mouth" : "comb rows";
                case "Fish_Pit_Undertaker": return i == 0 ? "saw jaw" : "scarred hide";
                case "Fish_Pit_OldFourlegs": return i == 0 ? "lobed fins" : "salt-crusted head";
                case "Fish_Pit_Widower": return i == 0 ? "glass veil" : "tail";
                case "Fish_Pit_Tongue": return i == 0 ? "plated back" : "legs";
                case "Fish_Pit_Groundskeeper": return i == 0 ? "shears" : "carapace";
                case "Fish_Pit_Skyhorn": return i == 0 ? "tusk" : "flukes";
                case "Fish_Pit_Sounder": return i == 0 ? "head" : "tail";
                case "Fish_Pit_RoadMother": return i == 0 ? "head" : "tail";
                case "Fish_Pit_Bloodletter": return i == 0 ? "jawed sucker" : "tail sucker";
                case "Fish_Pit_Shusher": return i == 0 ? "jaws" : "tail filaments";
                case "Fish_Pit_Midnight": return i == 0 ? "beak" : "hands";
                case "Fish_Pit_OldBlue": return i == 0 ? "crusher claw" : "cutter claw";
                case "Fish_Pit_OldLight": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_Knell": return i == 0 ? "clapper" : "tentacles";
                case "Fish_Pit_Showcase": return i == 0 ? "crusher claw" : "walking legs";
                case "Fish_Pit_OldSoak": return i == 0 ? "tusks" : "flippers";
                case "Fish_Pit_HighDiver": return i == 0 ? "horn fins" : "wings";
                case "Fish_Pit_LeadingLady": return i == 0 ? "venom spines" : "fans";
                case "Fish_Pit_PaintedMare": return i == 0 ? "brass pole" : "gilt mane";
                case "Fish_Pit_OrchardFather": return i == 0 ? "proboscis" : "egg-legs";
                case "Fish_Pit_Chaperone": return i == 0 ? "fan of a fin" : "walking fins";
                case "Fish_Pit_Mourner": return i == 0 ? "venom spine" : "resting fin";
                case "Fish_Pit_Bishop": return i == 0 ? "mitre" : "cope fringe";
                case "Fish_Pit_Glazier": return i == 0 ? "lantern eye" : "glass arm";
                case "Fish_Pit_Swallow": return i == 0 ? "wing of cerata" : "blue belly";
                case "Fish_Pit_Unclaimed": return i == 0 ? "great claw" : "soft tail";
                case "Fish_Pit_Firmament": return i == 0 ? "star roe" : "arm tips";
                case "Fish_Pit_OldBogey": return i == 0 ? "skin" : "liver";
                case "Fish_Pit_ReturnToSender": return i == 0 ? "jaw" : "pouch";
                case "Fish_Pit_LastExpress": return i == 0 ? "headlamp" : "cowcatcher jaw";
                case "Fish_Pit_BoneScorpion": return i == 0 ? "hooked bill" : "wings";
                case "Fish_Pit_Leviathan": return i == 0 ? "jaws" : "coils";
                case "Fish_Pit_MoonSpider": return i == 0 ? "teeth" : "claws";
                case "Fish_Pit_MoonJelly": return i == 0 ? "sting" : "sting";
                case "Fish_Pit_MawNewt": return i == 0 ? "jaws" : "palps";
                case "Fish_Pit_Gulper": return i == 0 ? "maw" : "coils";
                case "Fish_Pit_VeilJelly": return i == 0 ? "jaws" : "paddles";
                case "Fish_Pit_CloakSquid": return i == 0 ? "teeth" : "wing claws";
                case "Fish_Pit_BrineShrimp": return i == 0 ? "tail sting" : "mouthparts";
                case "Fish_Pit_BrineLeech": return i == 0 ? "sucker" : "coils";
                case "Fish_Pit_LatticeCrab": return i == 0 ? "rasp" : "shell";
                case "Fish_Pit_GlassOctopus": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_BarnacleTurtle": return i == 0 ? "tusks" : "head";
                case "Fish_Pit_WreckConger": return i == 0 ? "teeth" : "coils";
                case "Fish_Pit_Krakenling": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_Kraken": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_PearlStar": return i == 0 ? "bill" : "wings";
                case "Fish_Pit_Nautilus": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_CinderCrab": return i == 0 ? "snapping claw" : "legs";
                case "Fish_Pit_LavaNewt": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_TarBeetle": return i == 0 ? "mandibles" : "legs";
                case "Fish_Pit_TarCroc": return i == 0 ? "jaws" : "tail";
                case "Fish_Pit_BrimstoneShrimp": return i == 0 ? "mouthparts" : "legs";
                case "Fish_Pit_SulphurBell": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_MoonCuttle": return i == 0 ? "beak" : "arms";
                case "Fish_Pit_GhostShrimp": return i == 0 ? "teeth" : "tail";
                case "Fish_Pit_ChoirSpider": return i == 0 ? "teeth" : "tail";
                case "Fish_Pit_MirrorStar": return i == 0 ? "short spines" : "teeth";
                case "Fish_Pit_UnbottomWyrm": return i == 0 ? "sabre teeth" : "claws";
                case "Fish_Pit_NightMoray": return i == 0 ? "teeth" : "coils";
                case "Fish_Pit_KelpDragon": return i == 0 ? "snout" : "snout";
                case "Fish_Pit_FrostKrill": return i == 0 ? "feelers" : "feelers";
                case "Fish_Pit_CobbleCrab": return i == 0 ? "beak" : "wings";
                case "Fish_Pit_GraveHag": return i == 0 ? "rasp" : "coils";
                case "Fish_Pit_AuroraStar": return i == 0 ? "arms" : "arms";
            }
            return null;
        }
    }
}
