// THE CESSPIT'S BIOMES: what a layer is, by season, and what lives there by day and by night (the second brief).
//
// Each of layers 1 to 4 is one of four places, by the season at the cesspit, and the four have nothing to do with each
// other: in spring the first layer is the drowned garden, in summer the blazing reef, in autumn the kelp cathedral,
// in winter the ice grotto. Layers with only one biome (5 to 7 and the unbottom, for now) are the same all year.
// The biome of a layer is chosen when the layer is made and kept with the dive (CesspitDive.biome), so a party in it
// stays in it however the season turns; the next visit may be somewhere else.
//
// Each biome has its own map generator, OS_CesspitLayer<depth> for the first (spring, or all year) and
// OS_CesspitLayer<depth>_<Key> for the rest (Defs/Cesspit.xml): its floors, features, plant and temperature.
// And it has two rosters of life, day and night (Day, Night: fish items by defName). NIGHT LIFE REPLACES DAY LIFE
// (the user, 8 Dec): the two rosters are different creatures, and by day (6 to 20 at the cesspit) the day roster is
// stocked, by night the night one. What does not belong to the hour slips away when nobody is looking (CesspitLife),
// quickly in the two hours after dusk and after dawn (ChangingNow). A biome with fewer than Full creatures of its own
// at that hour is filled out with the same hour's life of the layer's first biome (none now: every place has three).
//
// RARE VISITORS (round 578): some places have a creature that is there only now and then (Rares). When a layer is
// made, about one dive in ten (RareChance; one in twenty below the unbottom, round 582) its rare visitor is down there too, by day and by night; one of it, come
// once (CesspitLife.Restock), never slipping away at dusk or dawn. The divers hear about it when they go down.
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitBiome
    {
        public string key, name, about;
        public int depth, season;            // season: 0 spring .. 3 winter, -1 all year
        public string[] day, night;

        public PitBiome(int depth, int season, string key, string name, string about, string[] day, string[] night)
        {
            this.depth = depth; this.season = season; this.key = key; this.name = name; this.about = about;
            this.day = day ?? new string[0]; this.night = night ?? new string[0];
        }

        public bool Stratum { get { return depth > CesspitLayers.Unbottom; } }
        public string GeneratorName { get { return Stratum ? "OS_CesspitLayer9_" + key : "OS_CesspitLayer" + Mathf.Min(depth, CesspitLayers.Unbottom) + (season <= 0 ? "" : "_" + key); } }
        public MapGeneratorDef Generator { get { return DefDatabase<MapGeneratorDef>.GetNamedSilentFail(GeneratorName); } }

        public float Temperature
        {
            get
            {
                MapGeneratorDef g = Generator;
                return g != null && g.pocketMapProperties != null ? g.pocketMapProperties.temperature : 10f;
            }
        }
    }

    public static class PitBiomes
    {
        static readonly string[] seasonNames = { "spring", "summer", "autumn", "winter" };
        public static string SeasonName(int s) { return s >= 0 && s < 4 ? seasonNames[s] : "all year"; }

        static string[] A(params string[] s) { return s; }

        public static readonly List<PitBiome> All = new List<PitBiome>
        {
            // ---- layer 1
            new PitBiome(1, 0, "Garden", "the drowned garden", "A wide floor of pale silt and weed, walled with rock, very quiet, lit from far above.",
                A("Fish_Pit_CoralEyeSnapper", "Fish_Pit_WeedSprite", "Fish_Pit_VelvetRay", "Fish_Pit_LettuceSlug", "Fish_Pit_TopiaryPuffer"), A("Fish_Pit_SleepyGrouper", "Fish_Pit_MoonCuttle", "Fish_Pit_FireflySquid", "Fish_Pit_BobtailSquid", "Fish_Pit_MoonflowerNudibranch")),
            new PitBiome(1, 1, "Reef", "the blazing reef", "Coral in every colour there is, heaped into towers and arches over pink sand, and the water warm and full of movement.",
                A("Fish_Pit_CoralbackCrab", "Fish_Pit_MimicOctopus", "Fish_Pit_ClownTrigger", "Fish_Pit_HairyFrogfish", "Fish_Pit_NurseGoby"), A("Fish_Pit_NightMoray", "Fish_Pit_ReefProwler", "Fish_Pit_BobbitWorm", "Fish_Pit_BasketStar", "Fish_Pit_VeilParrotfish")),
            new PitBiome(1, 2, "Kelp", "the kelp cathedral", "Kelp as tall as towers, gold and brown, in aisles; the light comes down through it in long bars, like through high windows.",
                A("Fish_Pit_KelpSeal", "Fish_Pit_Helicoprion", "Fish_Pit_Garibaldi", "Fish_Pit_Clingfish", "Fish_Pit_DresserCrab"), A("Fish_Pit_KelpDragon", "Fish_Pit_WolfEel", "Fish_Pit_HornShark", "Fish_Pit_SunflowerStar", "Fish_Pit_CradleWrasse")),
            new PitBiome(1, 3, "Ice", "the ice grotto", "A roof of ice over everything, pillars of it down to the floor, and the light coming through blue. The cold is in the bones at once.",
                A("Fish_Pit_FrostshellTurtle", "Fish_Pit_Tuskwhale" /* a frost muskrat since redesign 90 */, "Fish_Pit_HarpSeal", "Fish_Pit_PolarCod", "Fish_Pit_ClearbloodFish"), A("Fish_Pit_FrostKrill", "Fish_Pit_Dunkleosteus", "Fish_Pit_SnowCrab", "Fish_Pit_Lumpsucker", "Fish_Pit_RimecoatSnailfish")),
            // ---- layer 2
            // Fish_Pit_GhostShrimp is a ghost glass lizard since redesign 50 (9 Dec): it was a shrimp swarm like the frost krill.
            new PitBiome(2, 0, "Glass", "the glass forest", "Spires of pale stone stand up out of the floor like a wood of glass trees, and the water between them is colder. The light comes down in pieces.",
                A("Fish_Pit_MirrorGar", "Fish_Pit_Bellfish", "Fish_Pit_HollowCod", "Fish_Pit_PistolShrimp", "Fish_Pit_GlasswingButterfly"), A("Fish_Pit_ShardPike", "Fish_Pit_GhostShrimp", "Fish_Pit_Flashlightfish", "Fish_Pit_SeaButterfly", "Fish_Pit_WeddingShrimp")),
            // Fish_Pit_CobbleCrab is a cobble crab (a guineafowl from redesign 51 till redraw 560) and Fish_Pit_GargoyleRay a gargoyle flying dragon since redesign 51 (9 Dec).
            new PitBiome(2, 1, "City", "the sunken city", "Streets. Walls and squares of cut stone, doorways, a well: a town under the water that nobody has a name for.",
                A("Fish_Pit_CobbleCrab", "Fish_Pit_Archelon", "Fish_Pit_SergeantMajor", "Fish_Pit_CleanerShrimp", "Fish_Pit_MudlarkCrab"), A("Fish_Pit_LamplighterOctopus", "Fish_Pit_GargoyleRay", "Fish_Pit_SpanishDancer", "Fish_Pit_QueueLobster", "Fish_Pit_WatchmanGrouper")),
            new PitBiome(2, 2, "WhaleFall", "the whale fall", "The bones of a whale bigger than any ship lie across the floor in an arch, and everything down here has come to eat it.",
                A("Fish_Pit_MourningWhale", "Fish_Pit_SleeperShark", "Fish_Pit_SquatLobster", "Fish_Pit_BoneFlower", "Fish_Pit_CarrionAmphipod"), A("Fish_Pit_GraveHag", "Fish_Pit_Megalodon", "Fish_Pit_Rattail", "Fish_Pit_GiantIsopod", "Fish_Pit_BlubberSquatLobster")),
            new PitBiome(2, 3, "Brinicle", "the brinicle field", "Icicles of brine hang down and freeze whatever they touch, standing in a white salt flat. It creaks.",
                A("Fish_Pit_FrostshellTurtle", "Fish_Pit_FrostRay", "Fish_Pit_Icefish", "Fish_Pit_WeddellSeal", "Fish_Pit_SalmonShark"), A("Fish_Pit_RimeSerpent", "Fish_Pit_LeopardSeal", "Fish_Pit_GiantSeaSpider", "Fish_Pit_EmperorPenguin", "Fish_Pit_HoarfrostAnemone")),
            // ---- layer 3
            new PitBiome(3, 0, "Twilight", "the twilight shelf", "A long shelf under water so cold it aches. What little light reaches here is blue, and the floor is dark slate.",
                A("Fish_Pit_FrostHake", "Fish_Pit_GhostSole", "Fish_Pit_Hatchetfish", "Fish_Pit_OrangeRoughy", "Fish_Pit_Spookfish"), A("Fish_Pit_LampJaw", "Fish_Pit_Lumenfish", "Fish_Pit_SixgillShark", "Fish_Pit_DumboOctopus", "Fish_Pit_EmberLanternshark")),
            new PitBiome(3, 1, "Bloom", "the jellyfish bloom", "Open water over pink silt, and in it more jellyfish than there are stars, pulsing, drifting, lit from inside.",
                A("Fish_Pit_LanternJelly", "Fish_Pit_Mola", "Fish_Pit_ManOWar", "Fish_Pit_BlanketOctopus", "Fish_Pit_VenusGirdle"), A("Fish_Pit_LionsMane", "Fish_Pit_BoxJelly", "Fish_Pit_Leatherback", "Fish_Pit_SalpChain", "Fish_Pit_ManOfWarFish")),
            new PitBiome(3, 2, "Amber", "the amber trench", "A trench cut through old amber-coloured stone, with shapes in it that were alive a very long time ago. Some of them still are.",
                A("Fish_Pit_AmberAmmonite", "Fish_Pit_Anomalocaris", "Fish_Pit_Orthocone", "Fish_Pit_Placodus", "Fish_Pit_SeaLily"), A("Fish_Pit_IronclawScorpion", "Fish_Pit_Ichthyosaur", "Fish_Pit_Liopleurodon", "Fish_Pit_HorseshoeCrab", "Fish_Pit_AmberSealWorm")),
            // Fish_Pit_GlimmerSquid is a glimmer mayfly since redesign 53 (9 Dec): it was a lit squid shoal like the firefly squid.
            new PitBiome(3, 3, "Aurora", "the aurora shelf", "The floor glows green in moving curtains, like the sky in the far north, and the water is colder than ice.",
                A("Fish_Pit_AuroraStar", "Fish_Pit_Beluga", "Fish_Pit_Bowhead", "Fish_Pit_Narwhal", "Fish_Pit_BeardedSeal"), A("Fish_Pit_AuroraLongneck", "Fish_Pit_AuroraOrca", "Fish_Pit_GlimmerSquid", "Fish_Pit_EiderDuck", "Fish_Pit_AuroraSeaAngel")),
            // ---- layer 4
            new PitBiome(4, 0, "Vents", "the brine vents", "The water is hot. Crusts of rust-red mineral ring vents in the floor that breathe out a shimmer, and the stone is black.",
                A("Fish_Pit_AshTetra", "Fish_Pit_BoilingBream", "Fish_Pit_PompeiiWorm", "Fish_Pit_SarcasticFringehead", "Fish_Pit_VentMussel"), A("Fish_Pit_VentEel", "Fish_Pit_EmberGoby", "Fish_Pit_YetiCrab", "Fish_Pit_VentShrimp", "Fish_Pit_VentCrab")),
            // Fish_Pit_CinderCrab is a cinder bombardier beetle (a cinder pistol shrimp since redraw 584) and Fish_Pit_MagmaWyrm a magma giant centipede since redesign 54 (9 Dec).
            new PitBiome(4, 1, "Lava", "the lava gardens", "Black glass and glowing cracks; rock that is still deciding whether to be liquid. The water boils where it touches.",
                A("Fish_Pit_CinderCrab", "Fish_Pit_EmberIsopod", "Fish_Pit_PumiceFish", "Fish_Pit_MarineIguana", "Fish_Pit_ScalyfootSnail"), A("Fish_Pit_LavaNewt", "Fish_Pit_MagmaWyrm", "Fish_Pit_ObsidianRay", "Fish_Pit_Hammerhead", "Fish_Pit_CinderBlenny")),
            new PitBiome(4, 2, "Tar", "the tar pits", "Pools of black tar that seep up from below and hold on to whatever steps in, ringed with the bones of what did.",
                A("Fish_Pit_TarBeetle", "Fish_Pit_PitchConch", "Fish_Pit_SpikeSalmon", "Fish_Pit_PetroleumFly", "Fish_Pit_SeepMussel"), A("Fish_Pit_TarCroc", "Fish_Pit_Basilosaurus", "Fish_Pit_PitchLamprey", "Fish_Pit_Hagfish", "Fish_Pit_SeepSnailfish")),
            // Fish_Pit_BrimstoneShrimp is a brimstone alkali fly and Fish_Pit_SulphurBell a sulphur fire beetle since redesign 55 (9 Dec; a sulphur lantern squid since redraw 584).
            new PitBiome(4, 3, "Sulphur", "the sulphur springs", "Yellow crusts and springs of hot, sour water, and a smell that comes through any helmet.",
                A("Fish_Pit_BrimstoneShrimp", "Fish_Pit_SulphurSlug", "Fish_Pit_VentOctopus", "Fish_Pit_GiantTubeworm", "Fish_Pit_SulphurEel"), A("Fish_Pit_SulphurBell", "Fish_Pit_ScalyFoot", "Fish_Pit_Eelpout", "Fish_Pit_TorpedoRay", "Fish_Pit_SpringNudibranch")),
            // ---- the deeper layers (spring; their summer, autumn and winter follow below)
            new PitBiome(5, 0, "Dark", "the pressing dark", "Dark, and heavy: the water presses on the chest and the ears. The rock walls lean in close.",
                A("Fish_Pit_Inkwing", "Fish_Pit_HushRay", "Fish_Pit_Fangtooth", "Fish_Pit_Daggertooth", "Fish_Pit_Whipnose"), A("Fish_Pit_NeedleAngler", "Fish_Pit_BlindMaw", "Fish_Pit_Dragonfish", "Fish_Pit_BigfinSquid", "Fish_Pit_SnipeEel")),
            // Fish_Pit_ChoirSpider is a choir tuatara since redesign 56 (9 Dec): it was a sea spider like the giant sea spider.
            new PitBiome(6, 0, "Bone", "the bone choir", "A floor of pale sand like ground bone, among white stone. Something down here hums, very low, all the time.",
                A("Fish_Pit_Chorister", "Fish_Pit_BoneCarp", "Fish_Pit_BoneWorm", "Fish_Pit_SandDollar", "Fish_Pit_ChoirPipefish"), A("Fish_Pit_MarrowEel", "Fish_Pit_ChoirSpider", "Fish_Pit_Chimaera", "Fish_Pit_BlackDrum", "Fish_Pit_HumGrunt")),
            // Fish_Pit_MirrorStar is a mirror urchin and Fish_Pit_Reflection a reflection horned frog since redesign 57 (9 Dec).
            new PitBiome(7, 0, "Mirror", "the mirror floor", "The floor shines like a mirror, and every diver walks on their own reflection. It is quieter than anywhere above.",
                A("Fish_Pit_Twinfish", "Fish_Pit_PaleSole", "Fish_Pit_Lookdown", "Fish_Pit_Cutlassfish", "Fish_Pit_SilverDollar"), A("Fish_Pit_Glassjaw", "Fish_Pit_MirrorStar", "Fish_Pit_Reflection", "Fish_Pit_Moony", "Fish_Pit_Mirrorbelly")),
            // Fish_Pit_UnbottomWyrm is an unbottom gorgonopsid since redesign 58 (9 Dec): it was a sea serpent like the rime serpent.
            new PitBiome(8, 0, "Unbottom", "the unbottom", "There is no bottom. Each hole opens on another floor of black stone and dark water, a little heavier than the last.",
                A("Fish_Pit_Crownfish", "Fish_Pit_Drifter", "Fish_Pit_Cookiecutter", "Fish_Pit_Snailfish", "Fish_Pit_Pelagothuria"), A("Fish_Pit_StarlessEel", "Fish_Pit_UnbottomWyrm", "Fish_Pit_VampireSquid", "Fish_Pit_GiantAmphipod", "Fish_Pit_Tonguefish")),
            // ---- the deeper layers' summer, autumn and winter (round 539; their own life, rounds 540 and 541)
            // Fish_Pit_VeilJelly is a veil gossamer worm and Fish_Pit_CloakSquid a cloak spectral bat since redesign 59 (9 Dec).
            new PitBiome(5, 1, "Curtain", "the glowing curtain", "Open black water hung with living chains of violet light, let down from somewhere far above and swaying, though nothing moves the water.",
                A("Fish_Pit_VeilJelly", "Fish_Pit_ChainSiphon", "Fish_Pit_Lanternfish", "Fish_Pit_Bristlemouth", "Fish_Pit_Tubeshoulder"), A("Fish_Pit_CloakSquid", "Fish_Pit_Barreleye", "Fish_Pit_Loosejaw", "Fish_Pit_Atolla", "Fish_Pit_Ribbonfish")),
            // Fish_Pit_BrineShrimp is a brine fire ant (a brine fire amphipod since redraw 584), Fish_Pit_BrineCrab a brine sanderling and Fish_Pit_BrineSkater a brine basilisk since redesign 60 (9 Dec).
            new PitBiome(5, 2, "BrineLake", "the brine lake", "A lake under the sea: heavy brine pooled on the floor with its own shore and its own surface, lying on the bottom like a mirror. What falls in is pickled.",
                A("Fish_Pit_BrineShrimp", "Fish_Pit_Coelacanth", "Fish_Pit_BrineCrab", "Fish_Pit_Coffinfish", "Fish_Pit_CuskEel"), A("Fish_Pit_BrineLeech", "Fish_Pit_GoblinShark", "Fish_Pit_BrineSkater", "Fish_Pit_SeaToad", "Fish_Pit_IceWorm")),
            // Fish_Pit_LatticeCrab is a lattice carrier shell since redesign 61 (9 Dec).
            new PitBiome(5, 3, "Sponges", "the sponge cathedral", "Glass sponges as tall as a person stand in rows like the pillars of a church, pale and see-through, and the water moving through them hums.",
                A("Fish_Pit_LatticeCrab", "Fish_Pit_SeaPig", "Fish_Pit_BasketShrimp", "Fish_Pit_SpongeCrab", "Fish_Pit_Nudibranch"), A("Fish_Pit_GlassOctopus", "Fish_Pit_DeepAngler", "Fish_Pit_Rockfish", "Fish_Pit_Pyrosome", "Fish_Pit_Lizardfish")),
            // Fish_Pit_BarnacleTurtle is a barnacle desmostylus and Fish_Pit_WreckWraith a wreck potoo since redesign 62 (9 Dec), a timber-grained frogfish of a potoo since redraw 562.
            new PitBiome(6, 1, "Graveyard", "the ship graveyard", "Wrecks. Every boat that ever went down the cesspit seems to have ended here, in heaps and in rows, with the weed growing through them.",
                A("Fish_Pit_BarnacleTurtle", "Fish_Pit_GoliathGrouper", "Fish_Pit_Shipworm", "Fish_Pit_Wreckfish", "Fish_Pit_Wolffish"), A("Fish_Pit_WreckConger", "Fish_Pit_WreckWraith", "Fish_Pit_GhostNet", "Fish_Pit_WreckLobster", "Fish_Pit_CarpenterWrasse")),
            // the kraken's garden kept all its creatures in the redesign; they got their ways in redesign 63 (9 Dec).
            new PitBiome(6, 2, "Kraken", "the kraken's garden", "Tentacles as thick as trees curl up out of the floor, and none of them seems to belong to anything that can be seen.",
                A("Fish_Pit_Krakenling", "Fish_Pit_SpermWhale", "Fish_Pit_FlamboyantCuttle", "Fish_Pit_Cockeye", "Fish_Pit_Argonaut"), A("Fish_Pit_Kraken", "Fish_Pit_ColossalSquid", "Fish_Pit_HumboldtSquid", "Fish_Pit_SuckerOctopus", "Fish_Pit_PigletSquid")),
            // Fish_Pit_PearlStar is a pearl oystercatcher since redesign 64 (9 Dec), a black fish with a nacre belly since redraw 562.
            new PitBiome(6, 3, "Pearl", "the pearl beds", "Giant clams lie open in rows on pale sand, breathing slowly, and some of them hold pearls the size of a fist.",
                A("Fish_Pit_PearlStar", "Fish_Pit_SeaOtter", "Fish_Pit_Pearlfish", "Fish_Pit_EagleRay", "Fish_Pit_Abalone"), A("Fish_Pit_Nautilus", "Fish_Pit_Oarfish", "Fish_Pit_Cowrie", "Fish_Pit_PeaCrab", "Fish_Pit_NoblePen")),
            // Fish_Pit_GlassSquid is a glass springer (a blenny; was a springhare, redesign 65) since redraw 583 (14 Dec).
            new PitBiome(7, 1, "Prism", "the prism caves", "Caves of clear crystal that split what light there is into colours; every diver walks in a rainbow of their own.",
                A("Fish_Pit_MantisShrimp", "Fish_Pit_Parrotfish", "Fish_Pit_Mandarinfish", "Fish_Pit_CleanerWrasse", "Fish_Pit_PrismGoby"), A("Fish_Pit_CombJelly", "Fish_Pit_GlassSquid", "Fish_Pit_CrystalJelly", "Fish_Pit_SeaSapphire", "Fish_Pit_RainbowRunner")),   // MantisShrimp: a prism electric catfish since redesign 87
            // the fossil bed kept all its creatures in the redesign; they got their ways in redesign 66 (9 Dec).
            new PitBiome(7, 2, "Fossil", "the fossil bed", "Slabs of old stone full of shells and bones from the seas before the seas. Some of what is in the stone is also in the water.",
                A("Fish_Pit_Trilobite", "Fish_Pit_FeatherStar", "Fish_Pit_Cladoselache", "Fish_Pit_FrilledShark", "Fish_Pit_Eurypterid"), A("Fish_Pit_Mosasaur", "Fish_Pit_Xiphactinus", "Fish_Pit_Leedsichthys", "Fish_Pit_TullyMonster", "Fish_Pit_Belemnite")),
            new PitBiome(7, 3, "Starfall", "the fallen stars", "Stones that fell from the sky long ago lie where they landed, still faintly lit, on a floor of black and silver dust. It is very cold.",
                A("Fish_Pit_CometCrab", "Fish_Pit_SeaAngel", "Fish_Pit_MeteorSnail", "Fish_Pit_Stargazer", "Fish_Pit_Ratfish"), A("Fish_Pit_StarWhale", "Fish_Pit_NebulaEel", "Fish_Pit_Constellation", "Fish_Pit_SeaFirefly", "Fish_Pit_Brittlestar")),
            // Fish_Pit_BoneScorpion is a bone giant petrel since redesign 67 (9 Dec), a petrel-fish with wing-fins since redraw 562.
            new PitBiome(8, 1, "Leviathan", "the leviathan's road", "A trench worn through the stone by something enormous that still passes along it, with the bones of what it has eaten on either side.",
                A("Fish_Pit_BoneScorpion", "Fish_Pit_Pilotfish", "Fish_Pit_Remora", "Fish_Pit_WhaleLouse", "Fish_Pit_Osedax"), A("Fish_Pit_Leviathan", "Fish_Pit_SpiderCrab", "Fish_Pit_BlackSwallower", "Fish_Pit_BaskingShark", "Fish_Pit_Halosaur")),
            // Fish_Pit_MoonSpider is a silver moonrat and Fish_Pit_CraterCrab a crater lugworm since redesign 68 (9 Dec).
            new PitBiome(8, 2, "Hollow", "the hollow moon", "A pale floor of fine grey dust, pitted with craters, under black water. It looks like the moon, and it is quieter than anywhere.",
                A("Fish_Pit_MoonSpider", "Fish_Pit_DustBear", "Fish_Pit_CraterCrab", "Fish_Pit_CirclePuffer", "Fish_Pit_TripodFish"), A("Fish_Pit_MoonJelly", "Fish_Pit_Moonfish", "Fish_Pit_Earthshine", "Fish_Pit_Flounder", "Fish_Pit_Flapjack")),
            // Fish_Pit_MawNewt is a maw solifuge and Fish_Pit_ToothHermit a tooth fangblenny since redesign 69 (9 Dec).
            new PitBiome(8, 3, "Maw", "the black maw", "Teeth as tall as people stand out of the floor in rows, curving inwards, and the water is warm, as if something were breathing it.",
                A("Fish_Pit_MawNewt", "Fish_Pit_ToothCleaner", "Fish_Pit_TongueBiter", "Fish_Pit_Mouthbrooder", "Fish_Pit_SabretoothFish"), A("Fish_Pit_Gulper", "Fish_Pit_Viperfish", "Fish_Pit_ToothHermit", "Fish_Pit_PelicanEel", "Fish_Pit_Lancetfish")),
            // ---- below the unbottom (round 554): one of these, at random, on every floor past layer 8, all year
            // Fish_Pit_SkyRay is a sky flying snake, Fish_Pit_CloudWhale a cloud ankylosaurus, Fish_Pit_StormEel a storm deinonychus and Fish_Pit_RainJelly a rain pitohui since redesign 70 (9 Dec). Redraw 565 (14 Dec) made the cloud ankylosaurus a cloud-knobbed boxfish with paddles and a club in its tail fin, and the storm deinonychus an eel-raptor with a feather-fin and sickle spines on its pelvic fins.
            new PitBiome(9, -1, "DrownedSky", "the drowned sky", "The floor is white and soft as cloud, and the water above it is lit pale blue as if there were a sky up there after all. Things fly here.",
                A("Fish_Pit_SkyRay", "Fish_Pit_Featherfin", "Fish_Pit_CloudWhale", "Fish_Pit_FlyingFish", "Fish_Pit_ContrailSwift"), A("Fish_Pit_StormEel", "Fish_Pit_RainJelly", "Fish_Pit_Owlfish", "Fish_Pit_MurmurSprat", "Fish_Pit_Kitefin")),
            // Fish_Pit_PulseCrab is a pulse flea, Fish_Pit_Corpuscle a corpuscle water penny, Fish_Pit_HeartJelly a bleeding-heart dove and Fish_Pit_VeinEel a vein Gila monster since redesign 71 (9 Dec).
            new PitBiome(9, -1, "Heart", "the beating heart", "The floor is red and warm and gives underfoot, and every few seconds the whole layer swells and settles, like a chest. Nobody wants to know what it belongs to.",
                A("Fish_Pit_Bloodworm", "Fish_Pit_PulseCrab", "Fish_Pit_Corpuscle", "Fish_Pit_HeartUrchin", "Fish_Pit_SinusRay"), A("Fish_Pit_HeartJelly", "Fish_Pit_VeinEel", "Fish_Pit_WhiteCell", "Fish_Pit_ValveClam", "Fish_Pit_VelvetWhalefish")),
            // Fish_Pit_MarbleCrab is a marble fairy tern, Fish_Pit_MosaicFish a mosaic quail, Fish_Pit_HallWarden a hall entelodont, Fish_Pit_PlinthOctopus a plinth baboon and Fish_Pit_Sexton a sexton naked mole-rat since redesign 72 (9 Dec). Redraw 565 (14 Dec) made the mosaic quail a round quail-fish tiled in square scales, with a plume of a dorsal fin.
            new PitBiome(9, -1, "Hall", "the drowned hall", "A hall of cut stone with no roof and no end, and statues standing in it in rows: of divers, in old suits, all facing down.",
                A("Fish_Pit_MarbleCrab", "Fish_Pit_MosaicFish", "Fish_Pit_Batfish", "Fish_Pit_Stonefish", "Fish_Pit_FriezeWrasse"), A("Fish_Pit_HallWarden", "Fish_Pit_PlinthOctopus", "Fish_Pit_Sexton", "Fish_Pit_VigilPinecone", "Fish_Pit_Armorhead")),
            // Fish_Pit_PageLouse is a page cockroach (a page sea slater since redraw 584), Fish_Pit_Archivist an archivist giant anteater (an archivist orangutan since redesign 76), Fish_Pit_ShelfMoray a shelf book scorpion and Fish_Pit_CandleJelly a candle honeyguide since redesign 73 (9 Dec).
            new PitBiome(9, -1, "Library", "the drowned library", "Shelves of books, toppled and standing, in aisles that go further than the light does. The books are swollen but whole, and written in nothing anyone can read.",
                A("Fish_Pit_PageLouse", "Fish_Pit_Quillfish", "Fish_Pit_Archivist", "Fish_Pit_PaperNautilus", "Fish_Pit_CatalogueBlenny"), A("Fish_Pit_InkSquid", "Fish_Pit_ShelfMoray", "Fish_Pit_CandleJelly", "Fish_Pit_TelescopeOctopus", "Fish_Pit_BookmarkPipefish")),
            // Fish_Pit_GlassSnail is a glass kakapo, Fish_Pit_Jewelfish a jewel treehopper and Fish_Pit_Lighteater a light-eater aye-aye since redesign 74 (9 Dec).
            new PitBiome(9, -1, "GlassGarden", "the glass garden", "A garden of flowers made of glass on a floor of glass sand, each flower with a small light in its cup. It tinkles when the water moves.",
                A("Fish_Pit_PetalAngel", "Fish_Pit_GlassSnail", "Fish_Pit_Jewelfish", "Fish_Pit_GlassCatfish", "Fish_Pit_GlassComb"), A("Fish_Pit_ShardMantis", "Fish_Pit_Lighteater", "Fish_Pit_GlassEel", "Fish_Pit_CockatooSquid", "Fish_Pit_Glassfish")),   // PetalAngel: a petal hoverfly since redesign 89; ShardMantis: a shard lancetfish since redesign 87
            // Fish_Pit_BrassCrab is a brass ostrich, Fish_Pit_RustStar a rust okapi, Fish_Pit_Clapper a clapper oropendola (a clapper croaker since redraw 582), Fish_Pit_HelmetEel a helmet giant water bug and Fish_Pit_PortholeOctopus a porthole jumping spider since redesign 75 (9 Dec).
            new PitBiome(9, -1, "BellField", "the field of bells", "Old brass diving bells lie everywhere on the dark silt, hundreds of them, their chains going up into the black. None of them came up again.",
                A("Fish_Pit_BrassCrab", "Fish_Pit_RustStar", "Fish_Pit_Clapper", "Fish_Pit_Midshipman", "Fish_Pit_BellDrum"), A("Fish_Pit_HelmetEel", "Fish_Pit_BellRinger", "Fish_Pit_PortholeOctopus", "Fish_Pit_BellSpider", "Fish_Pit_BellAirGoby")),
            // ---- round 595
            // Fish_Pit_PrunerCrab is a pruner crossbill (a pruner parrotfish since redraw 582), Fish_Pit_BroodEel a brood oviraptor and Fish_Pit_EggWarden an egg warden bush dog since redesign 76 (9 Dec).
            new PitBiome(9, -1, "Orchard", "the egg orchard", "Pale trees with no leaves stand in rows on pink silt, and from every branch hangs an egg in a skin of jelly, some as small as peas and some as big as a diver. Some of them are moving. It is warm, like a nest.",
                A("Fish_Pit_EggThief", "Fish_Pit_NursemaidShrimp", "Fish_Pit_PrunerCrab", "Fish_Pit_OrchardArcher", "Fish_Pit_CandlingGoby"), A("Fish_Pit_Hatchling", "Fish_Pit_BroodEel", "Fish_Pit_EggWarden", "Fish_Pit_Bloodbelly", "Fish_Pit_EggCowrie")),
            // ---- round 597
            // Fish_Pit_KeelShark is a keel ogre-faced spider since redesign 77 (9 Dec).
            new PitBiome(9, -1, "Underside", "the upside-down sea", "Here the sea is upside down. The floor is the underside of the sea's own surface, bright and rippling, and the keels of boats float on it; above the divers' heads, or below, is the dark where the bottom should be. The bubbles fall.",
                A("Fish_Pit_UpsideDownCatfish", "Fish_Pit_BlueDragon", "Fish_Pit_BlueButton", "Fish_Pit_Velella", "Fish_Pit_Halfbeak"), A("Fish_Pit_CassiopeaJelly", "Fish_Pit_KeelShark", "Fish_Pit_MoonGazer", "Fish_Pit_UpfallJelly", "Fish_Pit_Sunbather")),
            // ---- round 606
            // Fish_Pit_PotHermit is a pot vinegaroon, Fish_Pit_LadleEel a ladle shoveler (a ladle paddlefish since redraw 582) and Fish_Pit_SteamJelly a steam luna moth since redesign 78 (9 Dec).
            new PitBiome(9, -1, "Kitchen", "the drowned kitchen", "A kitchen bigger than a town: cream tiles going on into the dark, shelves of jars, copper pots as big as houses, and black iron stoves in rows with their fires still lit. It smells of something cooking, always, and nobody is cooking it.",
                A("Fish_Pit_PotHermit", "Fish_Pit_Sugarfish", "Fish_Pit_LadleEel", "Fish_Pit_SpiceDragonet", "Fish_Pit_LatticeFlounder"), A("Fish_Pit_Scullion", "Fish_Pit_CleaverPrawn", "Fish_Pit_SteamJelly", "Fish_Pit_Butterfish", "Fish_Pit_NightCookGurnard")),
            // ---- round 610
            new PitBiome(9, -1, "Salt", "the salt cathedral", "A nave cut out of a mountain of rock salt, white and rose, so high the roof is lost; pillars of salt in rows down it, some of them worn into the shapes of people, and a light coming up through the floor as if through a window. Nothing rots here. Nothing has, for a very long time.",
                A("Fish_Pit_Saltfin", "Fish_Pit_HaliteCrab", "Fish_Pit_SaltSunfish", "Fish_Pit_RoseShrimp", "Fish_Pit_SaltPuffer"), A("Fish_Pit_PillarEel", "Fish_Pit_BrineShark", "Fish_Pit_CenserJelly", "Fish_Pit_Cardinalfish", "Fish_Pit_SaltDoctor")),
            // ---- round 618
            // Fish_Pit_BucketCrab is a bucket sandgrouse, Fish_Pit_RopeEel a rope gordian worm, Fish_Pit_WishJelly a wish puffin, Fish_Pit_PennyShark a penny gharial and Fish_Pit_Grubber a coin sengi since redesign 79 (9 Dec).
            new PitBiome(9, -1, "Wishes", "the wishing floor", "A floor of coins, ankle-deep, copper gone green and silver gone black and new brass shining, going on into the dark: every coin anybody ever threw down a well, and every one with a wish on it. Buckets hang down on ropes out of nowhere, and sometimes the ropes jerk.",
                A("Fish_Pit_Coinfish", "Fish_Pit_BucketCrab", "Fish_Pit_RopeEel", "Fish_Pit_WishKoi", "Fish_Pit_TributeDory"), A("Fish_Pit_WishJelly", "Fish_Pit_PennyShark", "Fish_Pit_Grubber", "Fish_Pit_Goldfish", "Fish_Pit_Dreamfish")),
            // ---- round 623
            // Fish_Pit_TankJelly is a tank owl skate (a barn owl from redesign 80 to redraw 583) and Fish_Pit_Turnkey a turnkey dimetrodon since redesign 80 (9 Dec).
            new PitBiome(9, -1, "Aquarium", "the upturned aquarium", "Here the fish keep the tanks. Long walls of glass run off into the dark, and behind the glass are dry rooms full of air, with chairs and lamps and a little painted town on the back wall, all empty, each with a label in no language. Crowds of fish drift along the glass, looking in. When a diver comes, they look at the diver instead.",
                A("Fish_Pit_Gawper", "Fish_Pit_GlassLicker", "Fish_Pit_Docent", "Fish_Pit_Archerfish", "Fish_Pit_NestGourami"), A("Fish_Pit_TankJelly", "Fish_Pit_Turnkey", "Fish_Pit_Snorer", "Fish_Pit_Axolotl", "Fish_Pit_GlassPleco")),
            // ---- round 630
            new PitBiome(9, -1, "Lost", "the lost property office", "Shelves go up out of sight, and on them is everything the sea ever took: odd shoes, umbrellas, spectacles, anchors, a rocking horse, ten thousand single gloves, each with a brown paper tag tied on with string. A long counter with a brass bell on it runs off into the dark. Nobody is behind it.",
                A("Fish_Pit_Tagfish", "Fish_Pit_SockEel", "Fish_Pit_ClerkCrab", "Fish_Pit_SeaMouse", "Fish_Pit_FinderGurnard"), A("Fish_Pit_MothJelly", "Fish_Pit_NightPorter", "Fish_Pit_WatchSnail", "Fish_Pit_ThimbleHermit", "Fish_Pit_FinderGoatfish")),
            // ---- round 640
            new PitBiome(9, -1, "Bath", "the drowned bathhouse", "A bathhouse bigger than a town, tiled green and white in a pattern of waves, with round deep pools in rows going off into the dark. By day the water in the pools is hot, and steams, even down here, and the creatures of the place soak in it. At night the pools go cold and the pipes knock.",
                A("Fish_Pit_Soapfish", "Fish_Pit_LoofahCrab", "Fish_Pit_TowelRay", "Fish_Pit_DoctorFish", "Fish_Pit_SteamBlenny"), A("Fish_Pit_SteamEel", "Fish_Pit_ScaldShark", "Fish_Pit_PlugSnail", "Fish_Pit_BubbleEye", "Fish_Pit_HotWaterCowfish")),
            // ---- round 650
            // Fish_Pit_CurtainJelly is a curtain pheasant betta (a golden pheasant until redraw 583), Fish_Pit_PromptCrab a prompt mockingbird, Fish_Pit_GhostLightJelly a ghost-light fennec, Fish_Pit_Understudy an understudy margay and Fish_Pit_FootlightSnail a footlight firefly since redesign 81 (9 Dec).
            new PitBiome(9, -1, "Stage", "the drowned theatre", "A theatre, sunk whole: rows and rows of red velvet seats going back and up into the dark, gilt boxes, a painted ceiling of clouds and cherubs, and, at the front, under a great hanging curtain, the stage. By day the creatures of the place come in and take their seats, as if waiting for something to start. At night the stage is empty but for one light.",
                A("Fish_Pit_Usherfish", "Fish_Pit_CurtainJelly", "Fish_Pit_PromptCrab", "Fish_Pit_FlashlightFish", "Fish_Pit_MatineeIdol"), A("Fish_Pit_GhostLightJelly", "Fish_Pit_Understudy", "Fish_Pit_FootlightSnail", "Fish_Pit_HarlequinShrimp", "Fish_Pit_PromptWrasse")),
            // ---- round 660
            new PitBiome(9, -1, "Clock", "the drowned clockworks", "The inside of a clock the size of a cathedral: brass wheels taller than a house turning slowly overhead, escapements rocking, mainsprings coiled in rows, and somewhere in the dark a pendulum as long as a street, swinging. It is still going. Nobody knows what time it keeps.",
                A("Fish_Pit_Cogfish", "Fish_Pit_TickCrab", "Fish_Pit_PendulumRay", "Fish_Pit_Wentletrap", "Fish_Pit_MetronomeSquirrelfish"), A("Fish_Pit_CuckooEel", "Fish_Pit_RatchetShark", "Fish_Pit_HourglassSnail", "Fish_Pit_EscapementCrab", "Fish_Pit_PendulumJelly")),
            // ---- round 670
            new PitBiome(9, -1, "Stars", "the drowned observatory", "A great round hall under a dome that opens on nothing, and everywhere brass telescopes on tripods, all of them pointing down, at the floor: dark slate set with points of light, in patterns, like a night sky seen from above. Nobody knows what they were looking for, down there. The lights are brighter at night.",
                A("Fish_Pit_Lensfish", "Fish_Pit_OrreryCrab", "Fish_Pit_ChartRay", "Fish_Pit_Opah", "Fish_Pit_StarPuffer"), A("Fish_Pit_CometEel", "Fish_Pit_EclipseShark", "Fish_Pit_MoonSnail", "Fish_Pit_StargazerSquid", "Fish_Pit_StarchartCuttle")),
            new PitBiome(9, -1, "Nursery", "the drowned nursery", "A long low room with a painted ceiling of ducks and boats, and everywhere cradles, dozens of them, wooden, on rockers, each with a faded blanket and a little mobile of wooden fish over it, and every one of them empty. Some of them are rocking. Nobody is rocking them.",
                A("Fish_Pit_CradleFry", "Fish_Pit_RattleCrab", "Fish_Pit_MobileJelly", "Fish_Pit_BroodSeahorse", "Fish_Pit_NurseDiscus"), A("Fish_Pit_LullabyEel", "Fish_Pit_BogeyShark", "Fish_Pit_NightlightSnail", "Fish_Pit_PyjamaShark", "Fish_Pit_SwaddleRay")),
            new PitBiome(9, -1, "Post", "the sea's post office", "A long dim hall with a counter down one side, brass grilles, scales for weighing parcels, and everywhere racks of pigeonholes to the ceiling, stuffed with letters, thousands of them, every letter anyone ever wrote to someone the sea had taken. Some of them have been opened. Some of them have been answered.",
                A("Fish_Pit_Stampfish", "Fish_Pit_FrankingCrab", "Fish_Pit_EnvelopeRay", "Fish_Pit_CarrierShell", "Fish_Pit_FrankedRemora"), A("Fish_Pit_SealingWaxEel", "Fish_Pit_DeadLetterShark", "Fish_Pit_InkwellSnail", "Fish_Pit_BottleOctopus", "Fish_Pit_LetterPilot")),
            new PitBiome(9, -1, "Fair", "the drowned fairground", "A fairground, sunk whole, the lights still on: a carousel of painted horses on twisted brass poles, stalls with striped canopies and prizes still on the shelves, a big wheel turning very slowly in the current with nobody in its seats, and a steam organ somewhere playing three notes over and over.",
                A("Fish_Pit_CandyflossJelly", "Fish_Pit_HooplaCrab", "Fish_Pit_DodgemRay", "Fish_Pit_BalloonPuffer", "Fish_Pit_StrongmanGrouper"), A("Fish_Pit_GhostTrainEel", "Fish_Pit_BarkerShark", "Fish_Pit_MirrorCarp", "Fish_Pit_FortuneJelly", "Fish_Pit_ToffeeUrchin")),
            // Fish_Pit_Escapologist is an escapologist spiny eel (a spiny mouse until redraw 583) and Fish_Pit_TigerShark a man-eater dhole since redesign 82 (9 Dec).
            new PitBiome(9, -1, "Menagerie", "the drowned menagerie", "A travelling menagerie, sunk with all its wagons: iron cages on great wooden wheels drawn up in a ring, each with a painted board over it, THE SEA SERPENT, THE MERMAID (GENUINE), THE MAN-EATER, and straw on the floor of every one. Most of the doors are shut. Something is in some of them.",
                A("Fish_Pit_KeeperWrasse", "Fish_Pit_PeanutCrab", "Fish_Pit_SawdustFlounder", "Fish_Pit_PerformingWalrus", "Fish_Pit_ZebraShark"), A("Fish_Pit_Escapologist", "Fish_Pit_TigerShark", "Fish_Pit_BarsEel", "Fish_Pit_FeejeeMermaid", "Fish_Pit_RingmasterLionfish")),
            new PitBiome(9, -1, "Station", "the drowned railway station", "A railway station, sunk whole under an iron and glass roof gone green: platforms going off into the dark, a big round clock stopped at a quarter to, benches, a tea room with its shutters down, and over every platform a departures board whose letters still turn over, clack-clack, for trains to places nobody has heard of.",
                A("Fish_Pit_PorterCrab", "Fish_Pit_SignalRay", "Fish_Pit_WhistleFish", "Fish_Pit_SemaphoreCuttle", "Fish_Pit_SignalmanJack"), A("Fish_Pit_CoalEel", "Fish_Pit_GuardShark", "Fish_Pit_TailLampSnail", "Fish_Pit_SleeperSkate", "Fish_Pit_TeaTrolleyCrab")),
            // Fish_Pit_StairEel is a stair wallcreeper and Fish_Pit_Wickfish a wick firehawk since redesign 83 (a wick hawkfish since redraw 582) (9 Dec).
            new PitBiome(9, -1, "Lighthouse", "the drowned lighthouse", "A lighthouse, drowned whole and standing on its rock, red and white bands gone pink and grey, and it is upside down: its door is at the top, and inside, the spiral stairs go down, not up, round and round into the dark, and at the bottom of every one of them the great lamp is still lit, and still turning, slowly, behind its glass.",
                A("Fish_Pit_LensJelly", "Fish_Pit_FoghornCod", "Fish_Pit_StairEel", "Fish_Pit_Lanternshark", "Fish_Pit_LampOilBlenny"), A("Fish_Pit_WreckerAngler", "Fish_Pit_Wickfish", "Fish_Pit_BeamRay", "Fish_Pit_Ponyfish", "Fish_Pit_WickTrimmer")),
            new PitBiome(9, -1, "Lido", "the drowned lido", "An open-air lido from a seaside town, sunk whole: white terraces, striped changing huts, a café with its awning still up, a clock on a pole, turnstiles, and diving boards on their high iron frames; and under each board the pool, tiled pale blue, full not of water but of air, clear and still and shining, with the sea lying on top of it like a lid.",
                A("Fish_Pit_BathingCapJelly", "Fish_Pit_CostumeMullet", "Fish_Pit_DeckchairCrab", "Fish_Pit_Needlefish", "Fish_Pit_DivingFlyingfish"), A("Fish_Pit_TurnstileEel", "Fish_Pit_ChlorineRay", "Fish_Pit_DrainShark", "Fish_Pit_LengthsMackerel", "Fish_Pit_MidnightSwimmer")),
            new PitBiome(9, -1, "Store", "the drowned department store", "A great department store, sunk whole: six floors of it standing in the dark with the sea in all its windows, counters of glass and mahogany, rails of coats, hatstands, a grand staircase nobody uses, and the escalators, which still run, clattering softly, always and only down.",
                A("Fish_Pit_MannequinCrab", "Fish_Pit_HatboxSnail", "Fish_Pit_PriceTagSquid", "Fish_Pit_Lionfish", "Fish_Pit_HaberdasherSole"), A("Fish_Pit_LiftAngler", "Fish_Pit_FurCuttle", "Fish_Pit_FloorwalkerShark", "Fish_Pit_WindowLobster", "Fish_Pit_TillCrab")),
            new PitBiome(9, -1, "Planetarium", "the drowned planetarium", "A planetarium, sunk whole: a great dome, dark, over rows and rows of tip-up seats in a ring, and in the middle the star projector, a black iron thing like two globes on a stalk, studded with lenses, still turning, still throwing stars up onto the dome. They are not our stars. They are the stars of a sky that never was.",
                A("Fish_Pit_UsherCrab", "Fish_Pit_DomeJelly", "Fish_Pit_OrreryFish", "Fish_Pit_StarryFlounder", "Fish_Pit_LecturerLanternfish"), A("Fish_Pit_ProjectorOctopus", "Fish_Pit_MeteorEel", "Fish_Pit_BlackoutShark", "Fish_Pit_Seamoth", "Fish_Pit_PointerFlashlight")),
            new PitBiome(9, -1, "Ballroom", "the drowned ballroom", "A ballroom, sunk whole: a great sprung floor of parquet gone dark and swollen, gilt mirrors down the walls, little gold chairs along them, and from the ceiling, far up, the chandeliers, still lit somehow, swaying in the slow water as if the room were still turning under them. Somebody is always about to ask somebody to dance.",
                A("Fish_Pit_WaltzCrab", "Fish_Pit_ChandelierJelly", "Fish_Pit_SequinFish", "Fish_Pit_Pipefish", "Fish_Pit_DebutanteMandarin"), A("Fish_Pit_TangoSquid", "Fish_Pit_MaskCuttle", "Fish_Pit_CutInShark", "Fish_Pit_CourtingSeahorse", "Fish_Pit_GlitterballPuffer")),
            new PitBiome(9, -1, "Launderette", "the drowned launderette", "A launderette, sunk whole: a long room of black and white lino, rows of washing machines down both walls with their round glass doors, folding tables, a bench, a sign that says NO DYEING, and the machines still turning, all of them, forever, warm, with the light on inside and something going round behind every glass.",
                A("Fish_Pit_OddSockCrab", "Fish_Pit_SudsJelly", "Fish_Pit_LintFish", "Fish_Pit_NeonGoby", "Fish_Pit_SoapBoxfish"), A("Fish_Pit_SpinSquid", "Fish_Pit_IroningRay", "Fish_Pit_TumbleShark", "Fish_Pit_VioletSnail", "Fish_Pit_DarningSnail")),
            new PitBiome(9, -1, "School", "the drowned school", "A school, sunk whole: classrooms of little wooden desks in rows, each with its inkwell, coats still on the pegs, a blackboard at the front of every room with chalk writing on it that nobody has wiped off, and a bell in the corridor that rings for lessons nobody comes to. Except the fish. The fish come, and sit in rows.",
                A("Fish_Pit_ChalkCrab", "Fish_Pit_PencilFish", "Fish_Pit_HopscotchSnail", "Fish_Pit_RulerFish", "Fish_Pit_SchoolTetra"), A("Fish_Pit_TruantSquid", "Fish_Pit_PrefectCuttle", "Fish_Pit_HeadmasterShark", "Fish_Pit_Schoolmaster", "Fish_Pit_GoldStarfish")),
            new PitBiome(9, -1, "Greenhouse", "the drowned greenhouse", "A greenhouse, sunk whole: a long house of glass, every pane gone green, on terracotta tiles between raised beds, and the garden in it has gone on growing, upward into the water, bean canes and tomato vines and sunflowers taller than a diver, swaying. Down the aisles are potting benches stacked with clay pots and seed packets that never rotted. At the far end there is a gardener's shed, and something is living in it.",
                A("Fish_Pit_PottingCrab", "Fish_Pit_GreenflyJelly", "Fish_Pit_LadybirdSnail", "Fish_Pit_LeafSlug", "Fish_Pit_BumblebeeGoby"), A("Fish_Pit_HawkmothSquid", "Fish_Pit_NightshadeCuttle", "Fish_Pit_ThornShark", "Fish_Pit_SeaGooseberry")),
            new PitBiome(9, -1, "Cinema", "the drowned cinema", "A cinema, sunk whole: a picture house of deep red carpet and rows and rows of tip-up velvet seats, gone soft and dark with the water, a balcony, gilt plasterwork round a proscenium, and at the far end the screen, still lit, and on it, flickering silver, a film that nobody ever made. The projector in the little room at the back is still running. Nobody is running it.",
                A("Fish_Pit_PopcornCrab", "Fish_Pit_IcesJelly", "Fish_Pit_ReelSnail", "Fish_Pit_WatchmanGoby", "Fish_Pit_MatineeFlashlightfish"), A("Fish_Pit_NewsreelSquid", "Fish_Pit_UsheretteCuttle", "Fish_Pit_LateShowShark", "Fish_Pit_TorchUsher")),
            new PitBiome(9, -1, "Toyshop", "the drowned toyshop", "A toyshop, sunk whole: honey-coloured boards between tall wooden shelves going up into the dark, and on every shelf the toys, tin and wood and painted, every one of them wound up once, long ago, and still going, very slowly, under the water: robots walking to the edges of the shelves, drummers drumming, tops spinning, a rocking horse in the window rocking by itself. Somewhere at the back a dolls' house has its lights on.",
                A("Fish_Pit_TinSoldierCrab", "Fish_Pit_MarbleJelly", "Fish_Pit_SpinningTopSnail", "Fish_Pit_Cowfish", "Fish_Pit_ClockworkSeahorse"), A("Fish_Pit_JackInTheBoxSquid", "Fish_Pit_PuppetCuttle", "Fish_Pit_NutcrackerShark", "Fish_Pit_ClockworkTurtle")),
            new PitBiome(9, -1, "Bakery", "the drowned bakery", "A bakery, sunk whole: pale floury flagstones between big brick bread ovens, domed, their iron doors half open and their fires still burning orange under the water, which is impossible, and inside them loaves rising, and rising, and never stopping. Wooden counters, shelves of tins, a set of brass scales, and over it all, even down here, the smell of baking.",
                A("Fish_Pit_CrustyCrab", "Fish_Pit_DoughJelly", "Fish_Pit_BunSnail", "Fish_Pit_ProvingPuffer", "Fish_Pit_CrumbBlenny"), A("Fish_Pit_YeastSquid", "Fish_Pit_FlourCuttle", "Fish_Pit_RollingPinShark", "Fish_Pit_BiscuitStar", "Fish_Pit_PeelFlounder")),
            new PitBiome(9, -1, "Studio", "the drowned photographer's studio", "A photographer's studio, sunk whole: dark polished boards under painted backdrops gone soft and wavy with the water, a balustrade, a garden, a sea, a velvet chair and a potted palm, and big wooden portrait cameras on tripods with black cloths over their backs, their brass lenses all turned on the chair. On every wall, in frames, photographs of people nobody knows, looking out. Now and then, somewhere, a flash.",
                A("Fish_Pit_TripodCrab", "Fish_Pit_FlashbulbJelly", "Fish_Pit_SepiaSnail", "Fish_Pit_PortraitPuffer", "Fish_Pit_DaguerreHatchetfish"), A("Fish_Pit_NegativeSquid", "Fish_Pit_DarkroomCuttle", "Fish_Pit_ShutterShark", "Fish_Pit_SafelightShrimp")),
            new PitBiome(9, -1, "Hotel", "the drowned grand hotel", "A grand hotel, sunk whole: red and gold lobby carpet worn to the threads, marble pillars, potted palms gone soft and swaying, a revolving door that still turns by itself, and mahogany front desks, each with a brass bell and a board of room keys on hooks behind it. Corridors go off into the dark, lined with numbered doors, and every one of them is locked, and behind some of them, somebody is moving about.",
                A("Fish_Pit_BellhopCrab", "Fish_Pit_RoomServiceJelly", "Fish_Pit_DoormanSnail", "Fish_Pit_CushionStar", "Fish_Pit_PorterLionfish"), A("Fish_Pit_SleepwalkerSquid", "Fish_Pit_ChambermaidCuttle", "Fish_Pit_DoNotDisturbShark", "Fish_Pit_TurndownRay")),
            new PitBiome(9, -1, "Rink", "the drowned roller rink", "A roller rink, sunk whole: an oval of pale maple boards gone soft and silvery, a low rail all the way round worn smooth by hands, a mirrorball hanging dark from the roof, a rink organ against one wall with its pipes full of sea, and skate-hire counters with pairs of old skates in pigeonholes behind them, laces trailing. Now and then, somewhere, a wheel turns, and you hear it go all the way round.",
                A("Fish_Pit_RollerCrab", "Fish_Pit_DiscoBallJelly", "Fish_Pit_OrganistSnail", "Fish_Pit_RinkSkate", "Fish_Pit_RinkHalfbeak"), A("Fish_Pit_CouplesSkateSquid", "Fish_Pit_SkateKeyCuttle", "Fish_Pit_SpeedSkateShark", "Fish_Pit_RailPipefish")),
            new PitBiome(9, -1, "Parlour", "the drowned ice-cream parlour", "An ice-cream parlour, sunk whole: black and white tiles, little wire chairs and round marble tables, a soda fountain with its brass taps gone green, and long marble counters with tubs of ice cream under glass that has never melted, not in all this water, every tub a colour nobody has a name for. Somewhere a spoon chimes against a glass dish, and stops.",
                A("Fish_Pit_SundaeCrab", "Fish_Pit_WaferJelly", "Fish_Pit_SprinkleSnail", "Fish_Pit_SodaShrimp", "Fish_Pit_SherbetNudibranch"), A("Fish_Pit_BrainFreezeSquid", "Fish_Pit_ScoopCuttle", "Fish_Pit_KnickerbockerShark", "Fish_Pit_CandyCrab")),
            new PitBiome(9, -1, "Barber", "the drowned barber's shop", "A barber's shop, sunk whole: green linoleum with drifts of cut hair in the corners, a row of cracked red leather chairs that still tip back, a striped pole outside the door that still turns, jars of blue disinfectant with combs standing in them, and mirrors on both walls facing each other, so that the shop goes on for ever in both directions, and somewhere far along it there is always somebody else in a chair. Now and then, somewhere, a pair of scissors snips twice, and stops.",
                A("Fish_Pit_LatherCrab", "Fish_Pit_PoleJelly", "Fish_Pit_WaxSnail", "Fish_Pit_BarberShrimp", "Fish_Pit_BarberPoleWrasse"), A("Fish_Pit_StropSquid", "Fish_Pit_QuiffCuttle", "Fish_Pit_CutThroatShark", "Fish_Pit_Razorfish")),
            new PitBiome(9, -1, "Chemist", "the drowned chemist's shop", "A chemist's shop, sunk whole: dark polished boards, little wooden drawers to the ceiling each with a porcelain label in faded gold, great glass carboys of coloured water in the window, green and red and blue, still throwing their coloured light across the floor, a brass weighing machine you stand on, and dispensing counters with a bell and a pestle and mortar and rows of stoppered jars of things nobody can name. It smells of menthol and of something sweet that nobody remembers.",
                A("Fish_Pit_PillCrab", "Fish_Pit_CarboyJelly", "Fish_Pit_CoughDropSnail", "Fish_Pit_ConeSnail", "Fish_Pit_TinctureSeahorse"), A("Fish_Pit_LeechSquid", "Fish_Pit_PestleCuttle", "Fish_Pit_PoisonShark", "Fish_Pit_SeaSquirt")),
            new PitBiome(9, -1, "Tailor", "the drowned tailor's shop", "A tailor's shop, sunk whole: honey-coloured boards dusted with chalk, bolts of cloth stacked to the ceiling in every colour gone grey with the water, tailor's dummies standing about in half-finished suits with the tacking still in, long cutting tables with chalk and shears and a pattern book laid out on them, tape measures hanging from every hook, and at the back a fitting room with a curtain and a three-way mirror. Somewhere a sewing machine runs for a moment, and stops.",
                A("Fish_Pit_PinCrab", "Fish_Pit_TapeJelly", "Fish_Pit_ThimbleSnail", "Fish_Pit_PincushionUrchin", "Fish_Pit_PinstripeGoby"), A("Fish_Pit_ShearsSquid", "Fish_Pit_ChalkCuttle", "Fish_Pit_NeedleShark", "Fish_Pit_DarningEel")),
            new PitBiome(9, -1, "Bandstand", "the drowned bandstand", "A park, sunk whole: long dark municipal grass with the mower's stripes still in it, flower beds gone to weed, a park keeper's hut, a little lake with a boathouse, and in the middle a round cast-iron bandstand with a striped roof and a weathervane, rows of folding chairs facing it, and music stands on it with the sheet music still clipped on and lifting in the current. Now and then, from nowhere, the band plays a few bars, and stops, and somebody coughs.",
                A("Fish_Pit_CornetCrab", "Fish_Pit_SheetMusicJelly", "Fish_Pit_BenchSnail", "Fish_Pit_Drumfish", "Fish_Pit_BandsmanCornetfish"), A("Fish_Pit_BatonSquid", "Fish_Pit_CymbalCuttle", "Fish_Pit_TubaShark", "Fish_Pit_NocturneCarp")),
            new PitBiome(9, -1, "Exchange", "the drowned telephone exchange", "A telephone exchange, sunk whole: a long room of switchboards gone green, with brass jacks in rows and the cords still plugged in, high stools in front of them with headsets hanging off the backs, little lamps over every jack, a supervisor's desk on a dais, and a wall of directories swollen to twice their size. Now and then, somewhere along the boards, a lamp lights, and a bell rings, and nobody answers it.",
                A("Fish_Pit_JackCrab", "Fish_Pit_CordJelly", "Fish_Pit_BakeliteSnail", "Fish_Pit_Croaker", "Fish_Pit_LineCatfish"), A("Fish_Pit_DialSquid", "Fish_Pit_LampCuttle", "Fish_Pit_PartyLineShark", "Fish_Pit_OperatorOctopus")),
            new PitBiome(9, -1, "Printworks", "the drowned printing works", "A newspaper's printing works, sunk whole: a long room of iron hand presses gone to rust, type cases of tiny lead letters in shallow drawers, rollers and ink slabs, a guillotine with its blade up, bales of soaked paper, and on the imposing stone the last edition, half set. The ink has never quite washed out of the water here; it hangs in it in slow black ribbons.",
                A("Fish_Pit_TypeCrab", "Fish_Pit_InkJelly", "Fish_Pit_GalleySnail", "Fish_Pit_SeaHare", "Fish_Pit_CompositorBlenny"), A("Fish_Pit_PressSquid", "Fish_Pit_ProofCuttle", "Fish_Pit_GuillotineShark", "Fish_Pit_SeaPen")),
            new PitBiome(9, -1, "Waxworks", "the drowned waxworks", "A waxworks, sunk whole: velvet ropes on brass posts, and a long gallery of wax figures of people nobody remembers any more, kings and lifeboatmen and a famous swimmer, their faces gone soft and running in the water, with a faded card at the feet of each; a tray of glass eyes, a chamber of horrors behind a curtain, and at the back the workshop where the heads were made. The figures do not move. Mostly.",
                A("Fish_Pit_WickCrab", "Fish_Pit_DripJelly", "Fish_Pit_SealSnail", "Fish_Pit_Blobfish", "Fish_Pit_WaxAngelfish"), A("Fish_Pit_MouldSquid", "Fish_Pit_LikenessCuttle", "Fish_Pit_CurtainShark", "Fish_Pit_ModellerOctopus")),
            new PitBiome(9, -1, "FireStation", "the drowned fire station", "A fire station, sunk whole: red quarry tiles with a drain in every bay, fire engines with their ladders up and their brass gone green, hoses in coils, buckets on hooks, helmets on pegs, a brass pole coming down through a hole in the ceiling from the dormitory above, a great alarm bell on the wall, and the station's day book left open on a running board. The doors are open, as if they all went out in a hurry.",
                A("Fish_Pit_HydrantCrab", "Fish_Pit_HelmetJelly", "Fish_Pit_BucketSnail", "Fish_Pit_Firefish", "Fish_Pit_FirehouseMolly"), A("Fish_Pit_HoseSquid", "Fish_Pit_EmberCuttle", "Fish_Pit_AlarmShark", "Fish_Pit_PumpCucumber")),
            new PitBiome(9, -1, "Pawnshop", "the drowned pawnshop", "A pawnbroker's shop, sunk whole: three brass balls over the door gone green, a long counter with a brass grille and a little window in it, the broker's ledger open on the counter, and shelves to the ceiling of things that were pledged and never redeemed, rings and fiddles and Sunday coats and a doll with a china face, each with its ticket tied on with string. The sign on the door says back soon.",
                A("Fish_Pit_TicketCrab", "Fish_Pit_LedgerSnail", "Fish_Pit_ThreeBallJelly", "Fish_Pit_MagpieWrasse", "Fish_Pit_LoupeGoby"), A("Fish_Pit_GrilleEel", "Fish_Pit_TallowCuttle", "Fish_Pit_BrokerShark", "Fish_Pit_DecoratorCrab")),
            new PitBiome(9, -1, "Lanes", "the drowned bowling alley", "A bowling alley, sunk whole: long maple lanes gone dull and pale under the water, gutters either side, the pins still standing at the far ends where nobody reset them, a ball return, racks of balls, hired shoes in pigeonholes, and over every lane a scoreboard with a game chalked on it, every one stopped in the last frame. Somewhere, very faintly, the sound of pins going down.",
                A("Fish_Pit_TenpinCrab", "Fish_Pit_BallSnail", "Fish_Pit_ShoeJelly", "Fish_Pit_Pinfish", "Fish_Pit_BowlingPuffer"), A("Fish_Pit_GutterEel", "Fish_Pit_ScoreCuttle", "Fish_Pit_StrikeShark", "Fish_Pit_PinsetterCrab")),
            new PitBiome(9, -1, "Hospital", "the drowned cottage hospital", "A small country hospital, sunk whole: long wards of iron beds made up with drowned sheets, screens on wheels, drip stands, a matron's desk with a lamp on it, a dispensary of brown bottles, and at the foot of every bed a chart on a clip with a name on it, a patient who was in that bed on the night the water came and never went home. Somewhere, very faintly, a trolley's wheel squeaking.",
                A("Fish_Pit_BedpanCrab", "Fish_Pit_ThermometerSnail", "Fish_Pit_BandageJelly", "Fish_Pit_NurseShark", "Fish_Pit_MatronWrasse"), A("Fish_Pit_DripEel", "Fish_Pit_StarchCuttle", "Fish_Pit_NightSisterShark", "Fish_Pit_WardLeech", "Fish_Pit_RoundsCardinal")),
            new PitBiome(9, -1, "Weather", "the drowned weather station", "A little coastal weather station, sunk whole: white louvred instrument screens on their legs in the yard, rain gauges, a wind vane on the roof and an anemometer still turning in the current, barometers on the wall inside, chart drawers, and on the desk the forecast book, open, every forecast in it written out and none of them ever read out. Somewhere, very faintly, the pips before the shipping forecast.",
                A("Fish_Pit_BarometerCrab", "Fish_Pit_RainGaugeSnail", "Fish_Pit_WindsockJelly", "Fish_Pit_Weathercock", "Fish_Pit_ForecastTetra"), A("Fish_Pit_IsobarEel", "Fish_Pit_CloudCuttle", "Fish_Pit_SquallShark", "Fish_Pit_ForecastFlounder")),
            new PitBiome(9, -1, "TownHall", "the drowned town hall", "A town hall, sunk whole: a council chamber with a horseshoe of benches round the mayor's chair, the mayor's parlour, a register office with its counter, a balcony hung with bunting for a celebration nobody had, and in the porch a glass-fronted noticeboard with every notice still pinned up and none of them read out. Up the stairs, the town clock, stopped. Somewhere, very faintly, a gavel.",
                A("Fish_Pit_StampCrab", "Fish_Pit_BallotSnail", "Fish_Pit_BuntingJelly", "Fish_Pit_Bannerfish", "Fish_Pit_AldermanGrouper"), A("Fish_Pit_RibbonEel", "Fish_Pit_MinuteCuttle", "Fish_Pit_MayorShark", "Fish_Pit_Bonnethead")),
            new PitBiome(9, -1, "Garage", "the drowned motor garage", "A motor garage on the corner of the square, sunk whole: two petrol pumps on the forecourt with their glass globes still on top, a workshop with an inspection pit and a car still up on the ramp, stacks of tyres, a bench with the tools laid out, and on the office wall a job board of cards for cars booked in and never collected. Somewhere, very faintly, a spanner dropped on concrete.",
                A("Fish_Pit_SpannerCrab", "Fish_Pit_SumpSnail", "Fish_Pit_InnerTubeJelly", "Fish_Pit_DivingBeetle", "Fish_Pit_SparkPlugBlenny"), A("Fish_Pit_DipstickEel", "Fish_Pit_GoggleCuttle", "Fish_Pit_TowTruckShark", "Fish_Pit_OilCanPuffer")),
            new PitBiome(9, -1, "Boatyard", "the drowned boatyard", "A boatyard at the top of the harbour, sunk whole: a slipway running down into the dark with an empty launching cradle on it, a shed with a half-built boat standing in her frames, a steam box for bending planks, ropes and blocks and tar pots, and along the shed wall a board of boats' names, painted and never launched. Somewhere, very faintly, a mallet on a chisel.",
                A("Fish_Pit_CaulkingCrab", "Fish_Pit_TarSnail", "Fish_Pit_SailJelly", "Fish_Pit_ShantyMidshipman", "Fish_Pit_ChristeningSprat"), A("Fish_Pit_KeelEel", "Fish_Pit_PlumbLineCuttle", "Fish_Pit_AdzeShark", "Fish_Pit_CaulkingEel")),
            new PitBiome(9, -1, "Mill", "the drowned watermill", "A watermill on a river that is not there any more, sunk whole: its wheel still turning slowly in the dark on no water at all, a dry millrace, a pair of millstones on the stone floor with the hopper over them, a sack hoist, flagstones white with old meal, and against the wall a stack of sacks, each with a name on its tag, brought in and never collected. Somewhere, very faintly, the rumble of the stones.",
                A("Fish_Pit_MillstoneCrab", "Fish_Pit_SackSnail", "Fish_Pit_ChaffJelly", "Fish_Pit_Weatherfish", "Fish_Pit_MillersThumb"), A("Fish_Pit_MillraceEel", "Fish_Pit_HopperCuttle", "Fish_Pit_SluiceShark", "Fish_Pit_MillstoneRay")),
            new PitBiome(9, -1, "Pottery", "the drowned pottery", "A country pottery sunk whole: a great bottle kiln, cold, its door bricked up for a firing that never came, kick wheels with a pot still standing on each, drying racks of greenware, a slip tank, a clay store, and along the shelves rows of pots made to order and never fired, each with a name scratched into its foot. Somewhere, very faintly, the creak of a kick wheel.",
                A("Fish_Pit_ClayCrab", "Fish_Pit_GlazeSnail", "Fish_Pit_SlipJelly", "Fish_Pit_PotterAngel", "Fish_Pit_ThumbprintLoach"), A("Fish_Pit_ThrowingEel", "Fish_Pit_SaggerCuttle", "Fish_Pit_KilnShark", "Fish_Pit_WheelOctopus")),
            new PitBiome(9, -1, "Smithy", "the drowned smithy", "A village smithy sunk whole: a forge with its fire out and the bellows hanging slack, an anvil on its elm block, a quenching trough, tongs and hammers on the wall, a horseshoe nailed over the door, and on a nail by the forge a bunch of slates with jobs chalked on them, each with a name, never done. Somewhere, very faintly, a hammer on an anvil.",
                A("Fish_Pit_AnvilCrab", "Fish_Pit_BellowsJelly", "Fish_Pit_HorseshoeSnail", "Fish_Pit_Blacksmith", "Fish_Pit_RaspFilefish"), A("Fish_Pit_TongsEel", "Fish_Pit_QuenchCuttle", "Fish_Pit_FarrierShark", "Fish_Pit_ShagreenDogfish")),
            new PitBiome(9, -1, "Brewery", "the drowned brewery", "A country brewery sunk whole: the copper cold, the mash tun still full, the cooling trays, a dray in the yard with no horse, and down in the cellar a row of casks on their stillages, laid down for an occasion and never tapped, each chalked on its head with whose it was and what it was for. Somewhere, very faintly, a mallet knocks a tap in.",
                A("Fish_Pit_CaskCrab", "Fish_Pit_FrothJelly", "Fish_Pit_MaltSnail", "Fish_Pit_Barrelfish", "Fish_Pit_HopPipefish"), A("Fish_Pit_BungEel", "Fish_Pit_CopperCuttle", "Fish_Pit_DraymanShark", "Fish_Pit_CellarOlm", "Fish_Pit_CooperWrasse")),
            new PitBiome(9, -1, "Dairy", "the drowned dairy", "A farm dairy sunk whole: cool slate shelves with the milk pans still on them, the churns and the butter-worker, the separator with its handle, the pails on their hooks, and in the cheese room by the press a row of cheeses wrapped in cloth for somebody and never fetched, each with a name on a paper label. Somewhere, very faintly, a churn is turning.",
                A("Fish_Pit_ChurnCrab", "Fish_Pit_CreamJelly", "Fish_Pit_CurdSnail", "Fish_Pit_Milkfish", "Fish_Pit_UdderJelly"), A("Fish_Pit_WheyEel", "Fish_Pit_ButterCuttle", "Fish_Pit_MilkmaidShark", "Fish_Pit_CreamSkimmer")),
            new PitBiome(9, -1, "Ropewalk", "the drowned ropewalk", "A ropewalk sunk whole: the long low shed running away into the dark a quarter of a mile, the big spinning wheel at the top, the hooks of the jack, hemp in hanks, the tar kettle gone cold, and along the wall on wooden pegs a row of coils of new rope made to order and never collected, each with a brown paper tag. Somewhere, very faintly, a wheel is turning and somebody is walking backwards.",
                A("Fish_Pit_HempCrab", "Fish_Pit_TwineJelly", "Fish_Pit_OakumSnail", "Fish_Pit_Ropefish", "Fish_Pit_SpinnersGunnel"), A("Fish_Pit_HawserEel", "Fish_Pit_KnotCuttle", "Fish_Pit_RopemakerShark", "Fish_Pit_SplicingEel")),
            new PitBiome(9, -1, "Apiary", "the drowned apiary", "A cottage apiary sunk whole: a walled garden with lime trees, a row of straw skeps and white wooden hives on their benches, the smoker and the veil on a nail by the door, the honey extractor in the shed, and on the bench by the skeps a row of jars of honey put by for somebody and never fetched, each with a name on its label. Somewhere, very faintly, a hive is humming.",
                A("Fish_Pit_CombCrab", "Fish_Pit_SmokeJelly", "Fish_Pit_PropolisSnail", "Fish_Pit_HoneyguideGoby", "Fish_Pit_HoneycombMoray"), A("Fish_Pit_DroneEel", "Fish_Pit_SwarmCuttle", "Fish_Pit_QueenShark", "Fish_Pit_SmokerFish")),
            new PitBiome(9, -1, "Canal", "the drowned canal lock", "A lock-keeper's cottage and a flight of locks sunk whole: the stone chambers with their heavy oak gates, the balance beams worn smooth by a hundred years of backs, the paddle gear and the windlass on its hook, the ledger on the sill, and in the pound above the top gate a row of painted narrowboats that were never let through, each with its name on the cabin side and its load under a sheet. Somewhere, very faintly, water is running through a paddle.",
                A("Fish_Pit_WindlassCrab", "Fish_Pit_SluiceJelly", "Fish_Pit_PuddleSnail", "Fish_Pit_BargeHorse", "Fish_Pit_RosesTetra"), A("Fish_Pit_LeggerEel", "Fish_Pit_TillerCuttle", "Fish_Pit_PaddleShark", "Fish_Pit_CanalCrayfish", "Fish_Pit_TowpathTench")),
            new PitBiome(9, -1, "Loft", "the drowned pigeon loft", "A racing pigeon loft on a back-yard roof sunk whole: the painted shed on its legs, the nest boxes, the corn bin and the grit pans, the wicker basket for the train, the race book on its nail and the racing clock in its wooden case on the shelf, still set, for sixteen birds that were sent off to a race and never came home. Somewhere, very faintly, a pigeon is cooing.",
                A("Fish_Pit_GritCrab", "Fish_Pit_DownJelly", "Fish_Pit_RingSnail", "Fish_Pit_Tumbler", "Fish_Pit_ClockingGoby"), A("Fish_Pit_CooingEel", "Fish_Pit_BasketCuttle", "Fish_Pit_PeregrineShark", "Fish_Pit_FlyingGurnard", "Fish_Pit_FancierDragonet")),
            // ---- round 601: THE OPEN EYE, which is on no list: the colony goes there once, when it knows the whole of the
            // cesspit's history (PitEye). Strata() leaves it out of the roll.
            // Fish_Pit_CataractJelly is a cataract slime mould since redesign 84 (9 Dec).
            new PitBiome(9, -1, "Eye", "the open eye", "The floor is wet, warm and ringed brown and gold, and black lashes as tall as a diver stand out of it in fans. In the middle there is a darkness that goes down further than the cesspit does. It is an eye, and it is open, and it is looking at you.",
                A("Fish_Pit_LashMite", "Fish_Pit_Tearfish", "Fish_Pit_Floater", "Fish_Pit_Pupilfish", "Fish_Pit_CatchlightMinnow"), A("Fish_Pit_CataractJelly", "Fish_Pit_LidCrab", "Fish_Pit_Sandmonger", "Fish_Pit_LensSnail")),
        };

        // ---- now, at the cesspit
        public static Map Clock()
        {
            Map m = CesspitDiving.Surface();
            if (m != null) return m;
            return Find.AnyPlayerHomeMap ?? Find.CurrentMap;
        }

        public static int SeasonNow()
        {
            Map m = Clock();
            if (m == null) return 0;
            Season s = GenLocalDate.Season(m);
            switch (s)
            {
                case Season.Spring: return 0;
                case Season.Summer: case Season.PermanentSummer: return 1;
                case Season.Fall: return 2;
                case Season.Winter: case Season.PermanentWinter: return 3;
            }
            return 0;
        }

        // Within the first two hours after dusk (20) or dawn (6): the hour when the day's life gives way to the night's,
        // or the night's to the day's, and the layer changes over quickly.
        public static bool ChangingNow()
        {
            Map m = Clock();
            if (m == null) return false;
            int h = GenLocalDate.HourOfDay(m);
            return h == 20 || h == 21 || h == 6 || h == 7;
        }

        public static bool NightNow()
        {
            Map m = Clock();
            if (m == null) return false;
            int h = GenLocalDate.HourOfDay(m);
            return h < 6 || h >= 20;
        }

        // The biome a layer at this depth would be now.
        public static PitBiome For(int depth, int season)
        {
            if (depth > CesspitLayers.Unbottom)
            {
                PitBiome forced = Forced == null ? null : Named(Forced);       // the open eye (PitEye, round 601)
                if (forced != null) return forced;
                List<PitBiome> st = Strata();
                if (st.Count > 0) return st[roll % st.Count];
            }
            int d = Mathf.Min(depth, CesspitLayers.Unbottom);
            PitBiome any = null;
            for (int i = 0; i < All.Count; i++)
            {
                PitBiome b = All[i];
                if (b.depth != d) continue;
                if (b.season == season) return b;
                if (any == null && (b.season == -1 || b.season == 0)) any = b;
            }
            return any;
        }

        // ---- below the unbottom (round 554): strange floors, all year, one picked afresh each time a party goes down
        static List<PitBiome> strata;
        static int roll;
        public static string Forced;          // a stratum the next layer must be, while it is made (PitEye)
        public static List<PitBiome> Strata()
        {
            if (strata != null) return strata;
            var l = new List<PitBiome>();
            for (int i = 0; i < All.Count; i++) if (All[i].Stratum && All[i].key != PitEye.Key) l.Add(All[i]);
            strata = l;
            return l;
        }
        // a new roll of the strata, before a layer is made
        public static void Reroll() { roll = Rand.Range(0, 1000); }

        public static PitBiome Named(string key)
        {
            if (key.NullOrEmpty()) return null;
            for (int i = 0; i < All.Count; i++) if (All[i].key == key) return All[i];
            return null;
        }

        // The biome of the layer the party is in, if it is at this depth; else the one it would be now.
        public static PitBiome Of(int depth)
        {
            CesspitDive d = CesspitDive.Get;
            if (d != null && d.layer != null && d.depth == depth)
            {
                PitBiome b = Named(d.biome);
                if (b != null) return b;
            }
            return For(depth, SeasonNow());
        }

        // What should be swimming in this biome at this hour (borrowing the layer's first biome's life while its own
        // is still to come).
        public const int Full = 3;      // a roster this long is the biome's own life only (round 578: was 4)

        // ---- rare visitors (round 578): one creature per place, there about one dive in ten
        public const float RareChance = 0.1f, StrataRareChance = 0.05f;
        public static readonly Dictionary<string, string> Rares = new Dictionary<string, string>
        {
            { "Garden", "Fish_Pit_BloombackDugong" },
            { "Reef", "Fish_Pit_GoldenManta" },
            { "Ice", "Fish_Pit_SnowballSunfish" },   // a snowball manul since redesign 88 (was a sunfish, a copy of the mola)
            { "City", "Fish_Pit_CrownedCrab" },
            { "WhaleFall", "Fish_Pit_GhostWhale" },
            { "Bloom", "Fish_Pit_ImmortalJelly" },
            { "Lava", "Fish_Pit_PhoenixFish" },
            { "Dark", "Fish_Pit_PhantomJelly" },
            // round 579
            { "Kelp", "Fish_Pit_StellerSeaCow" },
            { "Glass", "Fish_Pit_GlassStag" },
            { "Brinicle", "Fish_Pit_WhiteWaterBear" },   // a brinicle rotifer since redesign 85 (it was a white water bear, the third tardigrade)
            { "Twilight", "Fish_Pit_BlueWhale" },
            { "Amber", "Fish_Pit_Titanichthys" },
            { "Aurora", "Fish_Pit_AuroraSiren" },
            { "Vents", "Fish_Pit_KettleOctopus" },
            { "Tar", "Fish_Pit_AsphaltSturgeon" },
            // round 580
            { "Sulphur", "Fish_Pit_BrimstoneHellbender" },
            { "Bone", "Fish_Pit_ChoirmasterAngler" },
            { "Mirror", "Fish_Pit_LookingGlassRay" },   // a looking-glass arowana since redesign 86 (was a ray, one of four rare great rays)
            { "Unbottom", "Fish_Pit_DriftingEye" },
            { "Curtain", "Fish_Pit_LanternWhaleShark" },
            { "BrineLake", "Fish_Pit_PickledPlesiosaur" },   // a pickled great auk since redesign 89 (was a plesiosaur, a copy of the aurora longneck)
            { "Sponges", "Fish_Pit_SpongeHermit" },
            { "Graveyard", "Fish_Pit_BarnacleShark" },   // a barnacle bison since redesign 90 (was a giant shark, a copy of the megalodon)
            // round 581: every layer place has one now
            { "Kraken", "Fish_Pit_PaperArgonaut" },
            { "Pearl", "Fish_Pit_PearlDragon" },
            { "Prism", "Fish_Pit_PrismCuttle" },   // a prism kingfisher since redesign 86 (was a cuttlefish, a copy of the moon and flamboyant cuttles)
            { "Fossil", "Fish_Pit_Hallucigenia" },
            { "Starfall", "Fish_Pit_WishingStar" },   // a wishing tanuki since redesign 89 (was a sea star, a copy of the aurora starfish)
            { "Leviathan", "Fish_Pit_LeviathanCalf" },
            { "Hollow", "Fish_Pit_MoonHare" },
            { "Maw", "Fish_Pit_ToothFairy" },
            // round 582: the strata below the unbottom, half as often (StrataRareChance)
            { "DrownedSky", "Fish_Pit_ThunderRay" },   // a thunder teratorn since redesign 86 (was a ray)
            { "Heart", "Fish_Pit_PacemakerJelly" },
            { "Hall", "Fish_Pit_StoneCarp" },
            { "Library", "Fish_Pit_Bookworm" },
            { "GlassGarden", "Fish_Pit_Hummingfish" },
            { "BellField", "Fish_Pit_ClockworkSnail" },
            { "Orchard", "Fish_Pit_EggMother" },   // an egg mother cichlid since redesign 88 (was "round and slow as a sunfish")
            { "Underside", "Fish_Pit_EveningRay" },   // an evening gourami since redesign 86 (was a ray)
            { "Kitchen", "Fish_Pit_StockpotTurtle" },   // a stockpot donkey since redesign 88 (was a turtle)
            { "Salt", "Fish_Pit_RoseRay" },
            { "Wishes", "Fish_Pit_PennyTurtle" },   // a penny warthog since redesign 88 (was a turtle)
            { "Aquarium", "Fish_Pit_CuratorRay" },   // a curator ibis since redesign 87 (was a ray, the fifth rare great ray)
            { "Lost", "Fish_Pit_UnclaimedWhale" },
            { "Bath", "Fish_Pit_BathMatron" },
            { "Stage", "Fish_Pit_Diva" },   // a diva indri since redesign 91 (was a singing whale, a copy of the mourning whale)
            { "Clock", "Fish_Pit_Grandfather" },
            { "Stars", "Fish_Pit_Astronomer" },
            { "Nursery", "Fish_Pit_Nursemaid" },
            { "Post", "Fish_Pit_Postmaster" },
            { "Fair", "Fish_Pit_CalliopeWhale" },
            { "Menagerie", "Fish_Pit_SeaElephant" },
            { "Station", "Fish_Pit_NightMail" },
            { "Lighthouse", "Fish_Pit_Lightkeeper" },
            { "Lido", "Fish_Pit_Lifeguard" },
            { "Store", "Fish_Pit_GrottoSeal" },
            { "Planetarium", "Fish_Pit_CraterWhale" },
            { "Ballroom", "Fish_Pit_WallflowerWhale" },
            { "Launderette", "Fish_Pit_DryerSeal" },
            { "School", "Fish_Pit_LollipopWhale" },
            { "Greenhouse", "Fish_Pit_OrchidWhale" },
            { "Cinema", "Fish_Pit_SilverScreenWhale" },
            { "Toyshop", "Fish_Pit_TeddySeal" },
            { "Bakery", "Fish_Pit_WeddingCakeWhale" },
            { "Studio", "Fish_Pit_SepiaWhale" },
            { "Hotel", "Fish_Pit_HoneymoonWhale" },
            { "Rink", "Fish_Pit_MirrorballWhale" },
            { "Parlour", "Fish_Pit_NeapolitanWhale" },
            { "Barber", "Fish_Pit_HotTowelWhale" },
            { "Chemist", "Fish_Pit_ApothecaryWhale" },
            { "Tailor", "Fish_Pit_BoltWhale" },
            { "Bandstand", "Fish_Pit_EuphoniumWhale" },
            { "Exchange", "Fish_Pit_TrunkCallWhale" },
            { "Printworks", "Fish_Pit_BroadsheetWhale" },
            { "Waxworks", "Fish_Pit_EffigyWhale" },
            { "FireStation", "Fish_Pit_EngineWhale" },
            { "Pawnshop", "Fish_Pit_PledgeWhale" },
            { "Lanes", "Fish_Pit_PerfectGameWhale" },
            { "Hospital", "Fish_Pit_LinenWhale" },
            { "Weather", "Fish_Pit_RainbowWhale" },
            { "TownHall", "Fish_Pit_ChainOfOfficeWhale" },
            { "Garage", "Fish_Pit_CharabancWhale" },
            { "Boatyard", "Fish_Pit_FigureheadWhale" },
            { "Mill", "Fish_Pit_WaterwheelWhale" },
            { "Pottery", "Fish_Pit_BottleKilnWhale" },
            { "Smithy", "Fish_Pit_ShireWhale" },
            { "Brewery", "Fish_Pit_VatWhale" },
            { "Dairy", "Fish_Pit_HerdWhale" },
            { "Ropewalk", "Fish_Pit_BellWhale" },
            { "Apiary", "Fish_Pit_HiveWhale" },
            { "Canal", "Fish_Pit_PaintedWhale" },
            { "Loft", "Fish_Pit_HomingWhale" },
        };

        // The rare visitor of this place, or null.
        public static string RareOf(PitBiome b)
        {
            string r;
            if (b == null || !Rares.TryGetValue(b.key, out r)) return null;
            return DefDatabase<ThingDef>.GetNamedSilentFail(r) != null ? r : null;
        }

        // The rare visitor in this layer on this dive, if it has one; else null.
        public static string RareNow(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (map == null || d == null || !d.rare || d.layer != map) return null;
            return RareOf(Named(d.biome));
        }

        public static bool IsRare(string defName)
        {
            foreach (KeyValuePair<string, string> kv in Rares) if (kv.Value == defName) return true;
            return false;
        }

        // The first biome a creature lives in (by day or by night), or null.
        public static PitBiome HomeOf(string defName)
        {
            for (int i = 0; i < All.Count; i++)
                if (Array.IndexOf(All[i].day, defName) >= 0 || Array.IndexOf(All[i].night, defName) >= 0) return All[i];
            foreach (KeyValuePair<string, string> kv in Rares) if (kv.Value == defName) return Named(kv.Key);
            return null;
        }

        // Where it is, in words: "in the blazing reef (layer 1, in summer), at night".
        public static string WhereWords(PitBiome b, string defName)
        {
            bool day = Array.IndexOf(b.day, defName) >= 0, night = Array.IndexOf(b.night, defName) >= 0;
            if (!day && !night && RareOf(b) == defName)
                return "in " + b.name + " (" + (b.Stratum ? "below the unbottom" : "layer " + b.depth + (b.season < 0 ? "" : ", in " + SeasonName(b.season))) + "), rarely";
            if (b.Stratum) return "in " + b.name + " (below the unbottom)" + (day && !night ? ", by day" : night && !day ? ", at night" : "");
            return "in " + b.name + " (layer " + b.depth + (b.season < 0 ? "" : ", in " + SeasonName(b.season)) + ")" + (day && !night ? ", by day" : night && !day ? ", at night" : "");
        }

        public static string[] Roster(PitBiome b, bool night)
        {
            if (b == null) return null;
            string[] r = night ? b.night : b.day;
            if (b.Stratum) return r.Length > 0 ? r : null;
            PitBiome first = For(b.depth, 0);
            if (first == null || first == b || r.Length >= Full) return r.Length > 0 ? r : null;
            // still few of its own: the layer's first biome's life fills it out
            string[] borrow = night ? first.night : first.day;
            var all = new List<string>(r);
            for (int i = 0; i < borrow.Length; i++) if (!all.Contains(borrow[i])) all.Add(borrow[i]);
            return all.Count > 0 ? all.ToArray() : null;
        }
    }
}
