// DIVING THE CESSPIT
//
// The cesspit's crystal water has its own way down, apart from the sea floor mods' (Diving.cs never offers itself
// here: crystal water is not the sea's). A colonist in the great whirlpool in the middle of the surface (CesspitWhirl) has one
// button, "Dive into the cesspit", which takes them (and every selected colonist in it) to layer 1; elsewhere in the crystal
// water they get "Swim to the whirlpool". There
// is no choice of where: the cesspit has only its own layers.
//
// A layer is a pocket map made fresh each time it is entered and taken away as soon as no colonist is left in it:
// nothing down there is kept, and what is left behind is lost. Only one layer exists at a time; while the party is
// in it, divers from the surface can join them at layer 1 and nowhere deeper.
//
// "Surface" goes up one layer. Every arrival in a layer starts a minute (at normal speed) before that diver can
// surface again: from layer 1 that is the surface; from deeper (CesspitHole, the next round) the whole party comes
// up into a fresh copy of the layer above, and has to wait out another minute there, and so on. The deeper a diver
// is, the longer the way out.
//
// Each layer has its own map generator, OS_CesspitLayer<N> (Defs/Cesspit.xml), whose pocket map properties give its
// temperature; Layers holds its name and pressure for the rounds that use them.
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Noise;
using Verse.Sound;

namespace OpenSeas
{
    public static class CesspitLayers
    {
        public const int Deepest = 7;           // the last named layer; past it is the unbottom, which goes on
        public const int Unbottom = 8;

        static readonly string[] names = { "the crystal shallows", "the drowned garden", "the glass forest", "the twilight shelf", "the brine vents", "the pressing dark", "the bone choir", "the mirror floor" };
        static readonly float[] pressures = { 0f, 1f, 2f, 3f, 4f, 6f, 7f, 8f };

        // A layer's name, temperature and description are its biome's (PitBiomes: by season, kept while the party is in it).
        public static string Name(int depth)
        {
            if (depth == 0) return names[0];
            PitBiome b = PitBiomes.Of(depth);
            if (b != null && b.Stratum)
            {
                CesspitDive dv = CesspitDive.Get;
                if (dv == null || dv.depth != depth || dv.biome != b.key) return "somewhere below the unbottom";
            }
            if (b != null) return b.name;
            return depth >= 0 && depth < names.Length ? names[depth] : "the unbottom";
        }
        public static float Pressure(int depth) { return depth >= 0 && depth < pressures.Length ? pressures[depth] : 8f + (depth - 7); }
        public static string Label(int depth) { return "layer " + depth + ", " + Name(depth); }
        // the layer's own name, whatever its biome this season (the pit bar's sign, round 1221)
        public static string BaseName(int depth) { return depth >= 0 && depth < names.Length ? names[depth] : "the unbottom"; }

        static readonly string[] about =
        {
            "",
            "A wide floor of pale silt and weed, walled with rock, very quiet, lit from far above.",
            "Spires of pale stone stand up out of the floor like a wood of glass trees, and the water between them is colder. The light comes down in pieces.",
            "A long shelf under water so cold it aches. What little light reaches here is blue, and the floor is dark slate.",
            "The water is hot. Crusts of rust-red mineral ring vents in the floor that breathe out a shimmer, and the stone is black.",
            "Dark, and heavy: the water presses on the chest and the ears. The rock walls lean in close.",
            "A floor of pale sand like ground bone, among white stone. Something down here hums, very low, all the time.",
            "The floor shines like a mirror, and every diver walks on their own reflection. It is quieter than anywhere above.",
            "There is no bottom. Each hole opens on another floor of black stone and dark water, a little heavier than the last."
        };

        static readonly float[] temps = { 0f, 22f, 14f, 4f, 48f, 1f, 6f, 10f, 0f };

        // The water's temperature on a layer: its generator's, or the table's.
        public static float Temperature(int depth)
        {
            try
            {
                PitBiome b = PitBiomes.Of(depth);
                if (b != null && b.Generator != null && b.Generator.pocketMapProperties != null) return b.Temperature;
                MapGeneratorDef g = Generator(depth);
                if (g != null && g.pocketMapProperties != null) return g.pocketMapProperties.temperature;
            }
            catch { }
            return temps[Mathf.Clamp(depth, 0, temps.Length - 1)];
        }

        public static string About(int depth)
        {
            PitBiome b = depth > 0 ? PitBiomes.Of(depth) : null;
            return b != null ? b.about : about[Mathf.Clamp(depth, 0, about.Length - 1)];
        }

        // Layers 1 to 7 each have their own generator; every layer past them is made by the unbottom's.
        public static MapGeneratorDef Generator(int depth)
        {
            return DefDatabase<MapGeneratorDef>.GetNamedSilentFail("OS_CesspitLayer" + Mathf.Clamp(depth, 1, Unbottom));
        }

        // Which layer this map is (0 for the surface, -1 if it is not the cesspit).
        public static int DepthOf(Map m)
        {
            if (m == null) return -1;
            if (Cesspit.IsSurface(m)) return 0;
            CesspitDive dv = CesspitDive.Get;
            if (dv != null && dv.layer == m) return dv.depth;
            if (m.generatorDef == null || m.generatorDef.defName == null || !m.generatorDef.defName.StartsWith("OS_CesspitLayer")) return -1;
            string rest = m.generatorDef.defName.Substring("OS_CesspitLayer".Length);
            int n = 0;
            while (n < rest.Length && char.IsDigit(rest[n])) n++;
            int d;
            return n > 0 && int.TryParse(rest.Substring(0, n), out d) ? d : -1;
        }

        // ---- the floor of the layers: the game's own sand, gravel and soil, made over at startup
        public const string Silt = "OS_PitSilt", Shingle = "OS_PitShingle", Weedbed = "OS_PitWeedbed", GlassSand = "OS_PitGlassSand", DarkSilt = "OS_PitDarkSilt",
            VentCrust = "OS_PitVentCrust", BoneSand = "OS_PitBoneSand", Mirror = "OS_PitMirror", Abyss = "OS_PitAbyss";

        public static void MakeTerrains()
        {
            Clone("Sand", Silt, "pit silt", "The fine pale silt of the cesspit's floor, under more water than anyone can see. It puffs up at a step and takes a long time to settle.", new Color(0.55f, 0.74f, 0.72f));
            Clone("Gravel", Shingle, "pit shingle", "Small round stones on the cesspit's floor, worn smooth by water that never seems to move.", new Color(0.46f, 0.58f, 0.62f));
            Clone("Soil", Weedbed, "weedbed", "Dark soft ground on the cesspit's floor where things grow.", new Color(0.36f, 0.56f, 0.46f));
            Clone("Sand", GlassSand, "glass sand", "Sand of tiny clear grains that catch the light, between the glass forest's spires.", new Color(0.72f, 0.9f, 0.92f));
            Clone("Sand", DarkSilt, "dark silt", "Blue-grey silt from deep down, cold and fine.", new Color(0.3f, 0.38f, 0.48f));
            Clone("Gravel", VentCrust, "vent crust", "A crust of rust-red mineral laid down by the hot water of the vents. Warm to the touch.", new Color(0.72f, 0.36f, 0.22f));
            Clone("Sand", BoneSand, "bone sand", "Pale, coarse sand that looks like ground bone, and may be.", new Color(0.93f, 0.9f, 0.8f));
            Clone("Sand", Mirror, "mirror floor", "A floor that shines like polished silver; a diver sees their own feet coming up to meet them.", new Color(0.86f, 0.9f, 0.96f));
            Clone("Gravel", Abyss, "abyssal stone", "Black stone grit from the unbottom.", new Color(0.16f, 0.18f, 0.24f));
            // the seasonal biomes (PitBiomes, round 532)
            Clone("Sand", "OS_PitCoralSand", "coral sand", "Pink sand ground out of coral by the reef's fish.", new Color(0.95f, 0.72f, 0.64f));
            Clone("Soil", "OS_PitKelpBed", "kelp bed", "Soft brown ground under the kelp, thick with its fallen fronds.", new Color(0.55f, 0.45f, 0.24f));
            Clone("Ice", "OS_PitIceFloor", "grotto ice", "Old blue ice on the floor of the ice grotto.", new Color(0.8f, 0.92f, 1f));
            Clone("Gravel", "OS_PitRuinTile", "drowned paving", "Cut stone paving, worn and weedy, from a town under the water.", new Color(0.72f, 0.68f, 0.6f));
            Clone("Sand", "OS_PitSaltFlat", "salt flat", "Hard white salt laid down by the brinicles.", new Color(0.96f, 0.96f, 0.94f));
            Clone("Sand", "OS_PitPinkSilt", "bloom silt", "Pink silt under the jellyfish bloom, soft as powder.", new Color(0.9f, 0.68f, 0.78f));
            Clone("Sand", "OS_PitAmberSilt", "amber silt", "Amber-coloured silt from the old stone of the trench.", new Color(0.86f, 0.62f, 0.32f));
            Clone("Soil", "OS_PitAuroraSilt", "aurora silt", "Silt that glows a faint green in moving curtains.", new Color(0.32f, 0.78f, 0.52f));
            Clone("Gravel", "OS_PitBlackGlass", "black glass", "Black volcanic glass, sharp-edged.", new Color(0.14f, 0.12f, 0.15f));
            Clone("Gravel", "OS_PitEmberCrack", "ember cracks", "Cracks in the black glass that glow orange with the heat underneath.", new Color(0.96f, 0.42f, 0.16f));
            Clone("Mud", "OS_PitTar", "tar", "Black tar that seeps up from below and holds on.", new Color(0.09f, 0.08f, 0.08f));
            Clone("Sand", PitLandmarks.AirFloor, "air pocket", "A bubble of air trapped under the rock. A diver standing here can take off their mask and breathe.", new Color(0.82f, 0.96f, 1f));
            Clone("Mud", "OS_PitBrine", "brine pool", "Brine so heavy it lies on the sea floor like a lake of its own, with a shining surface. Wading in it is slow, and it pickles what it touches.", new Color(0.42f, 0.55f, 0.6f));
            Clone("Sand", "OS_PitCloudSilt", "cloud silt", "White silt as soft as a cloud, that billows up around a diver's legs and takes a long time to settle.", new Color(0.94f, 0.96f, 1f));
            Clone("Mud", "OS_PitFlesh", "warm red floor", "A red floor, warm, that gives underfoot and swells and settles every few seconds.", new Color(0.62f, 0.16f, 0.2f));
            Clone("Sand", "OS_PitMoondust", "moon dust", "Fine pale grey dust, pitted with little craters, that floats up at a step and hangs.", new Color(0.74f, 0.74f, 0.78f));
            Clone("Gravel", "OS_PitSulphur", "sulphur crust", "A yellow crust laid down by the sulphur springs; it crunches and smells.", new Color(0.92f, 0.84f, 0.32f));
            Clone("Gravel", "OS_PitBathTile", "bathhouse tiles", "Small square tiles, green and white in a pattern of waves, warm underfoot by day and cold by night, with brass drains in them here and there.", new Color(0.6f, 0.8f, 0.72f));     // round 640
            Clone("Gravel", "OS_PitVelvet", "theatre carpet", "Deep red carpet, worn to the threads down the middle of every aisle, with a pattern of gold masks in it here and there. It squelches.", new Color(0.62f, 0.16f, 0.2f));     // round 650
            Clone("Gravel", "OS_PitBrassPlate", "brass plate", "Riveted brass plates, green with age at the seams, that hum faintly underfoot with the turning of something enormous below them.", new Color(0.66f, 0.54f, 0.26f));     // round 660
            Clone("Gravel", "OS_PitStarFloor", "star floor", "Dark slate, smooth as glass, set with tiny points of light in patterns, so that walking on it is like walking on a night sky seen from above.", new Color(0.12f, 0.16f, 0.3f));     // round 670
            Clone("Gravel", "OS_PitNurseryFloor", "nursery floor", "Soft old floorboards gone grey-green under the water, painted once with faded ducks and boats, and here and there a small wooden block with a letter on it.", new Color(0.36f, 0.42f, 0.38f));     // round 680
            Clone("Gravel", "OS_PitPostFloor", "post office floor", "Worn brown linoleum, buckled by the water, with old letters lying everywhere, flat and pale, stuck down to it, and stamps, hundreds of them, in every colour, stuck to everything.", new Color(0.36f, 0.28f, 0.2f));     // round 690
            Clone("Gravel", "OS_PitFairFloor", "boardwalk", "Grey boards, swollen and soft from the water, nailed down over the sand of a fairground, with tickets trodden into the cracks and the painted arrows of a queue that still says THIS WAY.", new Color(0.46f, 0.42f, 0.36f));     // round 700
            Clone("Gravel", "OS_PitMenagerieFloor", "sawdust and straw", "Old cobbles under a drift of wet sawdust and straw, trodden flat, with the ruts of iron wheels running through it and here and there a dropped paper bag that once held peanuts.", new Color(0.6f, 0.5f, 0.34f));     // round 710
            Clone("Gravel", "OS_PitPlatformFloor", "platform", "Grey flagstones, cracked and lifted by the water, with a white line painted along the edge, MIND THE GAP worn almost away, and a dropped ticket here and there stuck flat.", new Color(0.5f, 0.5f, 0.52f));     // round 720
            Clone("Gravel", "OS_PitLighthouseFloor", "lighthouse rock", "Black wet rock, the rock a lighthouse is built on, ridged and pitted, with iron rings set into it here and there for boats that will not come, and white paint splashed where the keepers whitewashed the base.", new Color(0.24f, 0.25f, 0.28f));     // round 730
            Clone("Gravel", "OS_PitLidoTile", "lido tiles", "Little square tiles, white with a blue border every so often, cracked and lifted, and here and there a painted number, 3FT, 6FT, 12FT, NO DIVING, worn almost away.", new Color(0.86f, 0.9f, 0.92f));     // round 740
            Clone("Gravel", "OS_PitLidoPool", "lido pool (air)", "The drowned lido's pool, tiled pale blue, and full not of water but of air: a clear, still, shining pool of air at the bottom of the sea, that the water lies on top of like a lid. A diver in it can breathe.", new Color(0.62f, 0.86f, 0.95f));     // round 740
            Clone("Gravel", "OS_PitStoreCarpet", "shop carpet", "Thick shop carpet, deep red once, patterned with gold lozenges, worn pale in paths between where the counters stood, and squelching.", new Color(0.55f, 0.18f, 0.2f));     // round 750
            Clone("Gravel", "OS_PitDomeCarpet", "planetarium carpet", "Dark blue carpet between rows of tip-up seats, worn grey along the aisles, with little lights set in the floor along the edges, most of them out, for finding your way in the dark.", new Color(0.12f, 0.14f, 0.3f));     // round 760
            Clone("Gravel", "OS_PitParquet", "ballroom parquet", "Herringbone parquet, honey-coloured once, swollen and lifting at the edges now, polished in great sweeping circles where the dancing went round and round, and dull and untouched along the wall where nobody danced.", new Color(0.55f, 0.38f, 0.2f));     // round 770
            Clone("Gravel", "OS_PitLaunderetteLino", "launderette lino", "Black and white lino in squares, curling up at the corners, with a pale worn path in front of every machine where people stood and waited and watched their washing go round.", new Color(0.62f, 0.62f, 0.64f));     // round 780
            Clone("Gravel", "OS_PitSchoolBoards", "classroom floorboards", "Narrow pine floorboards, varnished once, scuffed grey in a path between the rows of desks and up to the teacher's, with ink stains, and initials carved into one by the door.", new Color(0.5f, 0.4f, 0.28f));     // round 790
            Clone("Gravel", "OS_PitGreenhouseTiles", "greenhouse tiles", "Square terracotta tiles, red-brown and chalky, cracked in places where roots have come up through them, with a green bloom of moss along every joint, and dark rings where pots stood for years.", new Color(0.62f, 0.36f, 0.24f));     // round 800
            Clone("Gravel", "OS_PitCinemaCarpet", "cinema carpet", "Deep red carpet patterned all over in gold swirls and stars, worn to the threads down the middle of every aisle, sticky in places with something that was once lemonade, and with a little lit strip along each row, mostly gone out.", new Color(0.45f, 0.1f, 0.14f));     // round 810
            Clone("Gravel", "OS_PitToyshopBoards", "toyshop boards", "Wide honey-coloured boards, varnished thick and gone soft and dark at the edges, with a little worn hollow in front of every shelf where children stood with their noses to the glass, and here and there a lost marble in a crack.", new Color(0.66f, 0.48f, 0.26f));     // round 820
            Clone("Gravel", "OS_PitBakeryFlags", "bakery flagstones", "Big pale flagstones, worn smooth and dipped in the middle in front of every oven, with flour ground so deep into the cracks that it will never wash out, not even down here.", new Color(0.82f, 0.76f, 0.66f));     // round 830
            Clone("Gravel", "OS_PitStudioBoards", "studio boards", "Dark polished boards, the colour of strong tea, worn pale in a little square in front of every camera where people stood very still for a very long time.", new Color(0.36f, 0.26f, 0.2f));     // round 840
            Clone("Gravel", "OS_PitHotelCarpet", "lobby carpet", "Hotel carpet, deep red patterned with gold, worn to the threads in a path from the revolving door to the front desk, the way it wears where a great many people have come in out of the rain.", new Color(0.56f, 0.16f, 0.16f));     // round 850
            Clone("Gravel", "OS_PitRinkMaple", "rink maple", "Pale maple boards laid in long curves round the rink, sanded smooth by a hundred thousand wheels going the same way round, and gone soft and silvery with the water, with a worn dark groove where everybody leans into the turn.", new Color(0.78f, 0.64f, 0.44f));     // round 860
            Clone("Gravel", "OS_PitParlourTiles", "parlour tiles", "Little black and white tiles in a chequerboard, the white ones gone the colour of vanilla, with a sticky round mark here and there where somebody once dropped a scoop and it was never quite wiped up.", new Color(0.86f, 0.82f, 0.76f));     // round 870
            Clone("Gravel", "OS_PitBarberLino", "barber's linoleum", "Green linoleum, cracked and lifting at the edges, with soft drifts of cut hair of every colour swept into the corners and never swept out, and a pale worn circle under every chair where the barber went round and round.", new Color(0.42f, 0.56f, 0.46f));     // round 880
            Clone("Gravel", "OS_PitChemistBoards", "dispensary boards", "Dark old floorboards, nearly black with polish, with pools of coloured light lying on them, green and red and blue, from the carboys in the window, that move very slowly across the floor all day as if the sun were still going round.", new Color(0.24f, 0.18f, 0.14f));     // round 890
            Clone("Gravel", "OS_PitTailorBoards", "cutting-room boards", "Honey-coloured old floorboards, worn pale down the middle, dusted all over with tailor's chalk and pricked with dropped pins, with long clean chalk lines ruled across them here and there, from one wall to the other, as if somebody had been measuring the whole shop for a suit.", new Color(0.50f, 0.38f, 0.24f));     // round 900
            Clone("Gravel", "OS_PitParkLawn", "drowned park lawn", "Municipal grass, gone long and soft and dark under the water, with the old stripes of the mower still in it if you look along it the right way, and here and there a lost programme, a lolly stick, a bandsman's button, half sunk in it.", new Color(0.24f, 0.36f, 0.20f));     // round 910
            Clone("Gravel", "OS_PitExchangeLino", "exchange linoleum", "Brown linoleum, worn right through to the boards in a row of pale half-moons where the operators' stools stood all day in front of the switchboards, and scattered with dropped plugs, pencil stubs and the little paper tickets the calls were written on.", new Color(0.38f, 0.27f, 0.18f));     // round 920
            Clone("Gravel", "OS_PitPrintworksBoards", "printing-works boards", "Black floorboards, sticky with a hundred years of spilled ink, scattered with dropped lead letters, a few of them still spelling something, and torn corners of newsprint trodden into the grain.", new Color(0.16f, 0.15f, 0.15f));     // round 930
            Clone("Gravel", "OS_PitWaxworksCarpet", "waxworks carpet", "A red carpet with a pattern of gold scrolls, gone dark and soft with the water, worn through to the boards along the path the visitors took between the ropes, and spotted all over with hard little drips of wax.", new Color(0.36f, 0.10f, 0.12f));     // round 940
            Clone("Gravel", "OS_PitFireStationTiles", "fire station tiles", "Red quarry tiles, square and worn smooth, with a drain in the middle of every bay and the tracks of the engines' wheels still worn into them, and a scatter of brass buttons, helmet badges and lengths of rope.", new Color(0.45f, 0.17f, 0.13f));     // round 950
            Clone("Gravel", "OS_PitPawnshopBoards", "pawnshop boards", "Dark boards, worn pale in a path from the door to the counter and nowhere else, scattered with pledge tickets, odd buttons, a few coins nobody stooped for and lengths of the string the tickets were tied on with.", new Color(0.30f, 0.22f, 0.15f));     // round 960
            Clone("Gravel", "OS_PitLanesMaple", "bowling-alley maple", "Long maple boards, once polished like glass and gone dull and pale under the water, with little painted arrows a third of the way down, and a scatter of chalk dust, score cards and the odd shoe.", new Color(0.70f, 0.58f, 0.40f));     // round 970
            Clone("Gravel", "OS_PitHospitalLino", "ward linoleum", "Green-and-cream linoleum in big squares, once polished every morning and gone soft and pale under the water, with the marks of bed castors worn into it in rows, and a scatter of thermometer glass, safety pins and the odd paper chart.", new Color(0.62f, 0.70f, 0.60f));     // round 980
            Clone("Gravel", "OS_PitWeatherBoards", "weather-station boards", "White-painted boards gone grey and soft under the water, with a compass rose painted on them long ago and nearly worn away, and a scatter of chart paper, pencil stubs and the odd cup from an anemometer.", new Color(0.78f, 0.80f, 0.80f));     // round 990
            Clone("Gravel", "OS_PitTownHallParquet", "council-chamber parquet", "Oak parquet in a herringbone, once polished for every meeting and gone dull and soft under the water, worn pale in a path from the door to the mayor's chair, with a scatter of agenda papers, drawing pins and the odd rosette.", new Color(0.56f, 0.40f, 0.26f));     // round 1000
            Clone("Gravel", "OS_PitGarageConcrete", "garage concrete", "Grey concrete gone soft and dark under the water, stained black in big blots where the cars stood and dripped, with a drain in it, the painted lines of the bays nearly worn away, and a scatter of washers, split pins and the odd spark plug.", new Color(0.46f, 0.46f, 0.48f));     // round 1010
            Clone("Gravel", "OS_PitBoatyardPlanking", "boatyard planking", "Wide oak planks gone black and soft with tar and water, worn smooth where the boats were dragged up and down, with a scatter of wood shavings, copper nails, oakum and the odd lost chisel.", new Color(0.40f, 0.32f, 0.24f));     // round 1020
            Clone("Gravel", "OS_PitMillFlagstones", "mill flagstones", "Big worn flagstones gone white with old meal ground into every crack, hollowed where the miller stood at the stones, with a scatter of husks, spilled grain and the odd lost sack needle.", new Color(0.62f, 0.60f, 0.54f));     // round 1030
            Clone("Gravel", "OS_PitPotteryBrick", "pottery brick", "Old red brick laid on edge, gone soft and slippery with a skin of slip, with a scatter of clay trimmings, broken greenware, kiln props and the odd lost turning tool.", new Color(0.56f, 0.36f, 0.28f));     // round 1040
            Clone("Gravel", "OS_PitSmithyCobbles", "smithy cobbles", "Round cobbles gone black with years of scale off the anvil, hollowed where the horses stood to be shod, with a scatter of bent nails, hoof parings, clinker and the odd lost horseshoe.", new Color(0.26f, 0.25f, 0.24f));     // round 1050
            Clone("Gravel", "OS_PitBreweryFlags", "brewery flagstones", "Worn flagstones gone dark and sticky with a hundred years of spilt wort, with the ruts of the dray wheels across them, a scatter of hop flowers, a lost bung, and a tankard trodden flat.", new Color(0.30f, 0.25f, 0.19f));     // round 1060
            Clone("Gravel", "OS_PitDairyTiles", "dairy tiles", "White glazed tiles, scrubbed every morning for a hundred years and gone grey and crazed under the water, with a drain in the middle and a scatter of milk-pan lids, a lost butter-stamp and a three-legged stool.", new Color(0.72f, 0.72f, 0.68f));     // round 1070
            Clone("Gravel", "OS_PitRopewalkBoards", "ropewalk boards", "Long elm boards laid end to end down the walk, gone black and soft with a hundred years of tar off the yarn, with a groove worn down the middle by the sledge, and a scatter of hemp tow, odd ends of yarn, a lost fid and a tar brush.", new Color(0.24f, 0.21f, 0.18f));     // round 1080
            Clone("Gravel", "OS_PitTowpath", "towpath cobbles", "Rounded cobbles laid along a canal towpath, worn into two grooves by a hundred years of horses' hooves, with the iron edging along the water scored deep where the towropes ran, and a scatter of horse brasses, a lost windlass, and a painted water can.", new Color(0.42f, 0.40f, 0.36f));     // round 1100
            Clone("Gravel", "OS_PitLoftBoards", "loft boards", "Pine boards on a loft floor, scraped every morning for a hundred years and worn pale and grooved by the scraper, with a scatter of grit and maple peas, a dropped feather, a rubber race ring, and a lost tin of corn.", new Color(0.66f, 0.60f, 0.50f));     // round 1110
            Clone("Gravel", "OS_PitApiaryPaths", "apiary paths", "Old red brick paths laid in a herringbone between the beds of a walled garden, sunk and mossy, with thyme and lavender grown up between the bricks, and a scatter of dead bees, a dropped hive tool, and a straw from a skep.", new Color(0.50f, 0.32f, 0.24f));     // round 1090
            Clone("Gravel", "OS_PitLostFloor", "office floor", "Brown linoleum, worn into paths between the shelves, with numbers painted on it in places for aisles nobody can find any more.", new Color(0.56f, 0.44f, 0.32f));     // round 630
            Clone("Gravel", "OS_PitAquariumTile", "aquarium tiles", "Pale green tiles laid in long aisles between the tanks, swept clean, with a brass rail along the glass to stop anybody pressing too close.", new Color(0.62f, 0.78f, 0.72f));     // round 623
            Clone("Gravel", "OS_PitCoinFloor", "coins", "Coins, copper and silver and brass, green and black and bright, ankle-deep and going on into the dark: every coin ever thrown down a well.", new Color(0.92f, 0.9f, 0.86f), "OpenSeas/Cesspit/Terrain/Coins");     // its own coins (the user, 11 Dec: "it doesnt look it")     // round 618
            Clone("Gravel", "OS_PitSaltFloor", "salt floor", "Rock salt, white and pink, worn smooth as glass by a long time of nothing walking on it, with the light coming up through it.", new Color(0.96f, 0.86f, 0.86f));     // round 610
            Clone("Gravel", "OS_PitKitchenTile", "kitchen tiles", "Cream tiles, cracked and greasy, from a kitchen bigger than a town.", new Color(0.86f, 0.82f, 0.72f));     // round 606
            Clone("Sand", "OS_PitEyeFloor", "the eye", "A floor that is wet and faintly warm, ringed in brown and gold, and that looks back.", new Color(0.56f, 0.4f, 0.22f));     // round 601
            Clone("Sand", "OS_PitUnderside", "underside of the sea", "The sea's own surface, seen from underneath: bright, rippling, and solid enough to walk on, head-down to the world. Foam drifts across it.", new Color(0.6f, 0.82f, 0.94f));     // round 597
        }

        static readonly MethodInfo cloner = typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);

        static void Clone(string from, string name, string label, string desc, Color color) { Clone(from, name, label, desc, color, null); }

        // tex: a texture of its own (Textures/<tex>.png), in place of the cloned floor's. TerrainDef.PostLoad makes the graphic
        // only when it is the BadGraphic, so the clone's copied graphic is put back to that first.
        static void Clone(string from, string name, string label, string desc, Color color, string tex)
        {
            try
            {
                if (DefDatabase<TerrainDef>.GetNamedSilentFail(name) != null) return;
                TerrainDef src = DefDatabase<TerrainDef>.GetNamedSilentFail(from) ?? TerrainDefOf.Soil;
                TerrainDef t = (TerrainDef)cloner.Invoke(src, null);
                t.defName = name;
                t.label = label;
                t.description = desc;
                t.color = color;
                if (tex != null) { t.texturePath = tex; t.graphic = BaseContent.BadGraphic; }
                t.generated = true;
                t.shortHash = 0;
                t.modContentPack = null;
                DefDatabase<TerrainDef>.Add(t);
                t.PostLoad();
            }
            catch (Exception e) { Log.Error("[Open Seas] the cesspit, making " + label + ": " + e); }
        }
    }

    // A layer's floor, laid out from its GenStepDef (Defs/Cesspit.xml): a main floor with drifts of two others, a rough
    // wall of rock all round, boulders, spires (tall thin stacks of rock, many of them in the glass forest), vents (rings
    // of crust round a hot spot), patches of the layer's own plant fully grown, and the middle left open with the hole down in it (CesspitHole).
    public class GenStep_CesspitLayer : GenStep
    {
        public int depth = 1;
        public string floor = CesspitLayers.Silt, driftHigh = CesspitLayers.Weedbed, driftLow = CesspitLayers.Shingle;
        public float high = 0.35f, low = -0.4f;
        public string rock = "Limestone", spireRock;
        public float wall = 3.5f;
        public int boulders = 7, spires = 0, vents = 0;
        public string caughtRock;           // round 1553: a spire with something caught in it (PitCaughtGlass), this many a layer
        public int caught;
        public string plant;                // the layer's own plant (round 530), grown in patches, ready to harvest
        public int plantPatches = 9;
        public string plant2;               // (plants round 600) a second plant of the layer's own, so a natural layer has more than one
        public int plant2Patches = 4;
        // the seasonal biomes' own features (round 532)
        public string feature;              // a ThingDef (OS_PitFeature_*): coral heads, columns, ice pillars...
        public int features;                // how many, in clusters of up to featureCluster
        public int featureCluster = 3;
        public int ruins;                   // squares of broken wall, paved inside (ruinFloor)
        public string ruinFloor = "OS_PitRuinTile";
        public bool ribcage;                // a whale's ribs in two arches over a spine
        public string trench;               // a band of this floor across the layer
        public int pools;                   // blobs of poolFloor (tar, salt)
        public string poolFloor;

        public override int SeedPart { get { return 0x0C35A100 + depth; } }

        static TerrainDef T(string n, TerrainDef or) { TerrainDef t = n.NullOrEmpty() ? null : DefDatabase<TerrainDef>.GetNamedSilentFail(n); return t ?? or; }
        static ThingDef R(string n)
        {
            ThingDef t = n.NullOrEmpty() ? null : DefDatabase<ThingDef>.GetNamedSilentFail(n);
            return t ?? DefDatabase<ThingDef>.GetNamedSilentFail("Limestone") ?? DefDatabase<ThingDef>.GetNamedSilentFail("Sandstone") ?? DefDatabase<ThingDef>.GetNamedSilentFail("Granite");
        }

        public override void Generate(Map map, GenStepParams parms)
        {
            TerrainDef main = T(floor, TerrainDefOf.Soil);
            TerrainDef hi = T(driftHigh, main), lo = T(driftLow, main);
            TerrainDef crust = T(CesspitLayers.VentCrust, lo);
            ThingDef wallRock = R(rock), spire = R(spireRock ?? rock);
            int seed = Rand.Int;
            Perlin drift = new Perlin(0.045, 2.0, 0.5, 4, seed, QualityMode.Medium);
            Perlin rim = new Perlin(0.08, 2.0, 0.5, 3, seed ^ 0x55, QualityMode.Medium);
            IntVec3 mid = map.Center;
            int w = map.Size.x, h = map.Size.z;
            // the layers are as big as the surface now (the user, 9 Dec): what was counted for 100 x 100 grows with it
            float grow = Mathf.Clamp(w * h / 10000f, 1f, 4f);
            // each place's own shape (PitLayouts); the old floor of noise for anything without one
            PitPlan plan = new PitPlan { map = map, mid = mid, W = w, H = h, main = main, hi = hi, lo = lo, rock = wallRock, spire = spireRock.NullOrEmpty() ? null : spire };
            plan.pool = poolFloor.NullOrEmpty() ? null : T(poolFloor, null);
            plan.stuff = DefDatabase<ThingDef>.GetNamedSilentFail("Blocks" + (wallRock == null ? "Granite" : wallRock.defName)) ?? DefDatabase<ThingDef>.GetNamedSilentFail("BlocksGranite");
            string key = LayoutKey(map);
            bool laid = false;
            try { laid = key != null && PitLayouts.Lay(plan, key); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's layout for " + key + ": " + e, 81229121); }
            if (!laid)
            {
                foreach (IntVec3 c in map.AllCells)
                {
                    float d = (float)drift.GetValue(c.x, 0, c.z);
                    map.terrainGrid.SetTerrain(c, d > high ? hi : d < low ? lo : main);
                    int edge = Mathf.Min(Mathf.Min(c.x, w - 1 - c.x), Mathf.Min(c.z, h - 1 - c.z));
                    if (wallRock != null && edge < wall + (float)rim.GetValue(c.x, 0, c.z) * 4f) GenSpawn.Spawn(wallRock, c, map);
                }
                for (int k = 0; k < boulders * grow; k++) Blob(map, wallRock, Rand.Range(1.2f, 3.2f), 0.85f, mid);
                for (int k = 0; k < spires * grow; k++) Blob(map, spire, Rand.Range(0.5f, 1.5f), 1f, mid);
            }
            // round 1553: something caught in a few of the spires (the glass forest; PitCaughtGlass)
            ThingDef caughtDef = caughtRock.NullOrEmpty() ? null : DefDatabase<ThingDef>.GetNamedSilentFail(caughtRock);
            if (caughtDef != null && spire != null && caught > 0)
            {
                try { PitCaughtGlass.Place(map, spire, caughtDef, caught); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] something caught in the glass spires: " + e, 81237540); }
            }
            for (int k = 0; k < vents; k++)
            {
                IntVec3 c0;
                if (!Open(map, mid, out c0)) continue;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(c0, Rand.Range(2.2f, 3.8f), true))
                    if (c.InBounds(map) && Rand.Chance(0.8f)) map.terrainGrid.SetTerrain(c, crust);
            }
            if (!trench.NullOrEmpty()) Trench(map, T(trench, lo));
            for (int k = 0; k < pools * grow; k++) Pool(map, T(poolFloor, lo), mid);
            if (!laid) for (int k = 0; k < ruins * grow; k++) Ruin(map, wallRock, T(ruinFloor, main), mid);
            ThingDef feat = feature.NullOrEmpty() ? null : DefDatabase<ThingDef>.GetNamedSilentFail(feature);
            if (ribcage && !laid) Ribs(map, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_Rib") ?? feat, mid);
            int featureCount = features >= 10 ? Mathf.RoundToInt(features * Mathf.Min(grow, 3f)) : features;
            int placedFeatures = 0;
            // Brinicles hang from a roof (the brinicle field's grottoes, PitLayouts.Craters), never from open water
            // (the user, 11 Dec: "They come down from roofed structures rather than from nowhere").
            bool underRoof = feat != null && feat.defName == PitBrinicle.Brinicle;
            List<IntVec3> roofedOpen = null;
            if (underRoof)
            {
                roofedOpen = new List<IntVec3>();
                foreach (IntVec3 c in map.AllCells)
                    if (map.roofGrid.Roofed(c) && c.Standable(map) && !c.InHorDistOf(mid, 7f)) roofedOpen.Add(c);
                featureCount = Mathf.Min(featureCount, roofedOpen.Count / 8);      // hanging here and there in them, not a thicket
            }
            // the shape's own places for them first, a little apart (PitLayouts' slots)
            if (feat != null && plan.slots.Count > 0)
            {
                plan.slots.Shuffle();
                List<IntVec3> used = new List<IntVec3>();
                for (int i = 0; i < plan.slots.Count && placedFeatures < featureCount; i++)
                {
                    IntVec3 s = plan.slots[i];
                    bool close = false;
                    for (int u = 0; u < used.Count; u++) if (used[u].InHorDistOf(s, 3f)) { close = true; break; }
                    if (close || !Fits(map, feat, s) || (underRoof && !map.roofGrid.Roofed(s))) continue;
                    Grown(GenSpawn.Spawn(feat, s, map));
                    used.Add(s);
                    placedFeatures++;
                }
            }
            if (feat != null)
                for (int k = placedFeatures; k < featureCount; )
                {
                    IntVec3 c0;
                    if (underRoof) { if (roofedOpen.Count == 0) break; c0 = roofedOpen.RandomElement(); }
                    else if (!Open(map, mid, out c0)) break;
                    int n = Rand.RangeInclusive(1, Mathf.Max(1, featureCluster));
                    foreach (IntVec3 c in GenRadial.RadialCellsAround(c0, 2.5f, true))
                    {
                        if (n <= 0 || k >= featureCount) break;
                        if (!c.InBounds(map) || !c.Standable(map) || c.GetEdifice(map) != null || c.GetPlant(map) != null || !Rand.Chance(0.45f)) continue;
                        if (underRoof && !map.roofGrid.Roofed(c)) continue;
                        Grown(GenSpawn.Spawn(feat, c, map));
                        n--; k++;
                    }
                    if (n > 0) k++;     // never loop for ever on a crowded floor
                }
            Patches(map, mid, plant, plantPatches * grow);
            Patches(map, mid, plant2, plant2Patches * grow);
            // a landmark or two, different every visit (PitLandmarks.cs)
            try { PitLandmarks.Place(map, depth, wallRock); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's landmarks: " + e, 81223957); }
            // the middle: open, and the hole
            foreach (IntVec3 c in GenRadial.RadialCellsAround(mid, 5.9f, true))
            {
                if (!c.InBounds(map)) continue;
                Building b = c.GetEdifice(map);
                if (b != null) b.Destroy(DestroyMode.Vanish);
                Plant pp = c.GetPlant(map);
                if (pp != null) pp.Destroy(DestroyMode.Vanish);
                map.terrainGrid.SetTerrain(c, lo);
            }
            // round 27: rubble and silt fallen along the walls and rock, so the shapes look worn rather than drawn
            try { Rubble(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's layout, rubble: " + e, 81229123); }
            // nothing shut in: every open part joined to the middle (PitLayouts.Connect)
            try { PitLayouts.Connect(plan); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's layout, joining it up: " + e, 81229122); }
            ThingDef hole = DefDatabase<ThingDef>.GetNamedSilentFail(CesspitHole.Def);
            if (hole != null) GenSpawn.Spawn(hole, mid, map);
        }

        // Rubble at the feet of rock and walls: about one cell in 120 is looked at, and those against something solid
        // (and clear of the hole) mostly get a little.
        static void Rubble(Map map)
        {
            ThingDef rub = ThingDefOf.Filth_RubbleRock;
            if (rub == null) return;
            int tries = map.Area / 120;
            for (int k = 0; k < tries; k++)
            {
                IntVec3 c = CellFinder.RandomCell(map);
                if (!c.Standable(map) || c.InHorDistOf(map.Center, 7f) || !Rand.Chance(0.7f)) continue;
                bool against = false;
                for (int i = 0; i < 8 && !against; i++)
                {
                    IntVec3 n = c + GenAdj.AdjacentCells[i];
                    Building b = n.InBounds(map) ? n.GetEdifice(map) : null;
                    against = b != null && b.def.passability == Traversability.Impassable;
                }
                if (against) FilthMaker.TryMakeFilth(c, map, rub, Rand.RangeInclusive(1, 2));
            }
        }

        // Which place this layer is: its generator's suffix (OS_CesspitLayer9_Nursery), or for a layer's first
        // generator the place that is that layer all year or in spring.
        public static string LayoutKey(Map map)
        {
            if (!PitBiomes.Forced.NullOrEmpty()) return PitBiomes.Forced;
            string g = map.generatorDef == null ? null : map.generatorDef.defName;
            if (g == null || !g.StartsWith("OS_CesspitLayer")) return null;
            int us = g.IndexOf('_', "OS_CesspitLayer".Length);
            if (us > 0) return g.Substring(us + 1);
            int d;
            if (!int.TryParse(g.Substring("OS_CesspitLayer".Length), out d)) return null;
            for (int i = 0; i < PitBiomes.All.Count; i++)
            {
                PitBiome b = PitBiomes.All[i];
                if (b.depth == d && b.season <= 0 && !b.Stratum) return b.key;
            }
            return null;
        }

        // A feature fits at c if every cell it covers is open ground.
        // A feature that is a plant (coral heads, kelp trunks) stands fully grown from the start.
        static void Grown(Thing t)
        {
            Plant p = t as Plant;
            if (p != null) p.Growth = 1f;
        }

        static bool Fits(Map map, ThingDef def, IntVec3 c)
        {
            foreach (IntVec3 o in GenAdj.OccupiedRect(c, def.defaultPlacingRot, def.size))
            {
                if (!o.InBounds(map) || !o.Standable(map) || o.GetEdifice(map) != null || o.InHorDistOf(map.Center, 7f)) return false;
                TerrainDef t = o.GetTerrain(map);
                if (def.terrainAffordanceNeeded != null && t != null && !t.affordances.Contains(def.terrainAffordanceNeeded)) return false;
            }
            return true;
        }

        static void Trench(Map map, TerrainDef floor)
        {
            float ang = Rand.Range(0f, 180f);
            Vector3 dir = Vector3Utility.FromAngleFlat(ang), side = Vector3Utility.FromAngleFlat(ang + 90f);
            Vector3 c = map.Center.ToVector3();
            float width = Rand.Range(5f, 9f);
            foreach (IntVec3 cell in map.AllCells)
            {
                Vector3 v = cell.ToVector3() - c;
                float off = Vector3.Dot(v, side) + Mathf.Sin(Vector3.Dot(v, dir) * 0.08f) * 4f;
                if (Mathf.Abs(off) < width) map.terrainGrid.SetTerrain(cell, floor);
            }
        }

        static void Pool(Map map, TerrainDef floor, IntVec3 mid)
        {
            IntVec3 c0;
            if (!Open(map, mid, out c0)) return;
            float r = Rand.Range(2.5f, 5f);
            foreach (IntVec3 c in GenRadial.RadialCellsAround(c0, r, true))
                if (c.InBounds(map) && c.GetEdifice(map) == null && (c - c0).LengthHorizontal + Rand.Range(-0.8f, 0.8f) < r) map.terrainGrid.SetTerrain(c, floor);
        }

        // a square of broken wall with paving inside and a gap for a door or two
        static void Ruin(Map map, ThingDef wall, TerrainDef floor, IntVec3 mid)
        {
            IntVec3 c0;
            if (wall == null || !Open(map, mid, out c0)) return;
            int w = Rand.RangeInclusive(5, 11), h = Rand.RangeInclusive(5, 11);
            CellRect r = new CellRect(c0.x - w / 2, c0.z - h / 2, w, h).ClipInsideMap(map);
            foreach (IntVec3 c in r)
            {
                if (c.InHorDistOf(mid, 8f)) continue;
                map.terrainGrid.SetTerrain(c, floor);
                bool edge = c.x == r.minX || c.x == r.maxX || c.z == r.minZ || c.z == r.maxZ;
                if (edge && c.GetEdifice(map) == null && Rand.Chance(0.72f)) GenSpawn.Spawn(wall, c, map);
            }
        }

        // the whale fall: a spine across the middle and ribs curving off it on both sides
        static void Ribs(Map map, ThingDef rib, IntVec3 mid)
        {
            if (rib == null) return;
            float ang = Rand.Range(0f, 180f);
            Vector3 dir = Vector3Utility.FromAngleFlat(ang), side = Vector3Utility.FromAngleFlat(ang + 90f);
            Vector3 c = mid.ToVector3() + side * 16f * (Rand.Bool ? 1f : -1f);
            for (int i = -22; i <= 22; i += 4)
            {
                for (int s = -1; s <= 1; s += 2)
                    for (int k = 2; k <= 9; k++)
                    {
                        float bend = k * k * 0.06f;
                        IntVec3 cell = (c + dir * (i + bend * 0.6f) + side * (s * k)).ToIntVec3();
                        if (cell.InBounds(map) && !cell.InHorDistOf(mid, 7f) && cell.GetEdifice(map) == null && cell.Standable(map)) GenSpawn.Spawn(rib, cell, map);
                    }
            }
        }

        // the layer's plants, in patches, fully grown (round 530; the second plant, plants round 600)
        static void Patches(Map map, IntVec3 mid, string plant, float count)
        {
            ThingDef grows = plant.NullOrEmpty() ? null : DefDatabase<ThingDef>.GetNamedSilentFail(plant);
            if (grows == null) return;
            for (int k = 0; k < count; k++)
            {
                IntVec3 c0;
                if (!Open(map, mid, out c0)) continue;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(c0, Rand.Range(1.8f, 3.6f), true))
                {
                    if (!c.InBounds(map) || !c.Standable(map) || c.GetEdifice(map) != null || c.GetPlant(map) != null || !Rand.Chance(0.6f)) continue;
                    Plant pl = GenSpawn.Spawn(grows, c, map) as Plant;
                    if (pl != null) pl.Growth = 1f;
                }
            }
        }

        static bool Open(Map map, IntVec3 mid, out IntVec3 at)
        {
            for (int t = 0; t < 30; t++)
            {
                IntVec3 c = new IntVec3(Rand.Range(12, map.Size.x - 12), 0, Rand.Range(12, map.Size.z - 12));
                if (c.InHorDistOf(mid, 14f) || c.GetEdifice(map) != null) continue;
                at = c;
                return true;
            }
            at = IntVec3.Invalid;
            return false;
        }

        static void Blob(Map map, ThingDef rock, float r, float fill, IntVec3 mid)
        {
            IntVec3 c0;
            if (rock == null || !Open(map, mid, out c0)) return;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(c0, r, true))
                if (c.InBounds(map) && c.GetEdifice(map) == null && Rand.Chance(fill)) GenSpawn.Spawn(rock, c, map);
        }
    }

    // Where the party is, saved with the game: the one layer that exists, which layer it is, and when each diver may
    // surface again.
    public class CesspitDive : GameComponent
    {
        public const int SurfaceWait = 3600;        // a minute at normal speed
        public const int LayerSize = 100;

        public Map layer;
        public int depth;
        public bool toldFirst;
        public int deepest;                         // the deepest layer the colony has reached
        public string deepestBy;                    // who set that record (round 1131)
        public string biome;                        // which biome the layer is (PitBiomes), chosen when it was made
        public bool rare, rareCome;                 // this layer has its place's rare visitor (PitBiomes.Rares); and it has come
        public bool calfKilled;
        public bool promised;                       // an empty pickle jar was opened: the next layer made with a rare visitor has it (PitKitchen, round 1300)
        public bool phoenix;                        // the phoenix fish burned to ash: the next lava gardens has one (round 588)                     // the leviathan calf was killed: its mother waits on the leviathan's road (round 585)
        public List<string> seen = new List<string>();      // the biomes the colony has been in
        Dictionary<Pawn, int> ready = new Dictionary<Pawn, int>();
        List<Pawn> keys; List<int> vals;

        public CesspitDive(Game g) { }
        public static CesspitDive Get { get { return Current.Game == null ? null : Current.Game.GetComponent<CesspitDive>(); } }

        public override void ExposeData()
        {
            Scribe_References.Look(ref layer, "osPitLayer");
            Scribe_Values.Look(ref depth, "osPitDepth", 0);
            Scribe_Values.Look(ref toldFirst, "osPitToldFirst", false);
            Scribe_Values.Look(ref deepest, "osPitDeepest", 0);
            Scribe_Values.Look(ref deepestBy, "osPitDeepestBy");
            Scribe_Values.Look(ref biome, "osPitBiome");
            Scribe_Values.Look(ref rare, "osPitRare", false);
            Scribe_Values.Look(ref rareCome, "osPitRareCome", false);
            Scribe_Values.Look(ref calfKilled, "osPitCalfKilled", false);
            Scribe_Values.Look(ref phoenix, "osPitPhoenix", false);
            Scribe_Values.Look(ref promised, "osPitPromised", false);
            Scribe_Collections.Look(ref seen, "osPitSeen", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && seen == null) seen = new List<string>();
            if (Scribe.mode == LoadSaveMode.Saving) ready.RemoveAll(delegate(KeyValuePair<Pawn, int> kv) { return kv.Key == null || kv.Key.Destroyed; });
            Scribe_Collections.Look(ref ready, "osPitReady", LookMode.Reference, LookMode.Value, ref keys, ref vals);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (ready == null) ready = new Dictionary<Pawn, int>();
                ready.RemoveAll(delegate(KeyValuePair<Pawn, int> kv) { return kv.Key == null; });
                if (layer == null) depth = 0;
            }
        }

        public Map Layer
        {
            get
            {
                if (layer != null && !Find.Maps.Contains(layer)) { layer = null; depth = 0; }
                return layer;
            }
        }

        public int WaitLeft(Pawn p)
        {
            int t;
            if (p == null || !ready.TryGetValue(p, out t)) return 0;
            if (PitTether.Holds(depth)) return 0;                  // clipped on to the tether line (round 1207)
            return Mathf.Max(0, t - Find.TickManager.TicksGame);
        }

        // A new biome, the first time: a letter about it (and true); otherwise nothing.
        public bool Entered(int at, List<Pawn> party)
        {
            PitBiome b = PitBiomes.Named(biome);
            if (b == null || seen.Contains(b.key)) return false;
            seen.Add(b.key);
            try { PitBar.Postcard(b); }      // POSTCARDS FROM BELOW (PitBar.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a postcard for the pit bar: " + e, 81241047); }
            string when = b.season < 0 ? "" : " In " + PitBiomes.SeasonName(b.season) + " the layer is this place; in other seasons it is somewhere else entirely.";
            Find.LetterStack.ReceiveLetter("The cesspit: " + b.name,
                "Layer " + at + " is " + b.name + ".\n\n" + b.about + "\n\n" + (PitBiomes.NightNow() ? "It is night at the cesspit, and what is out down here is what comes out at night." : "It is day at the cesspit; at night different things come out down here.")
                + when + "\n\n" + seen.Count + " of the cesspit's places found so far.",
                LetterDefOf.NeutralEvent, party != null && party.Count > 0 ? new LookTargets(party[0]) : LookTargets.Invalid);
            return true;
        }

        public void Arrived(Pawn p) { if (p != null) ready[p] = Find.TickManager.TicksGame + SurfaceWait; }
        public void Ready(Pawn p) { if (p != null) ready.Remove(p); }        // no more waiting (a geyser's plume, round 1204)

        // How long a diver has been on the layer they are on, in ticks (a long time if not known).
        public int OnLayer(Pawn p)
        {
            int t;
            if (p == null || !ready.TryGetValue(p, out t)) return int.MaxValue / 2;
            return Find.TickManager.TicksGame - (t - SurfaceWait);
        }

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % CesspitBody.Step != 93) return;
            try { if (Layer != null) CesspitBody.Tick(layer, depth); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit, the divers' bodies: " + e, 81223950); }
            try { if (Layer != null && Empty(layer) && Find.CurrentMap != layer) Abandon(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit, letting an empty layer go: " + e, 81223946); }
        }

        public static bool Empty(Map m)
        {
            IReadOnlyList<Pawn> all = m.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p.Faction == Faction.OfPlayer && !p.Dead && p.RaceProps != null && p.RaceProps.Humanlike) return false;
                if (p.Faction == Faction.OfPlayer && PitSub.Is(p) && PitSub.Crew(p) > 0) return false;      // a sub-hauler with people aboard
            }
            return true;
        }

        // The layer goes, and everything in it.
        public void Abandon()
        {
            Map m = Layer;
            if (m == null) return;
            layer = null; depth = 0;
            Map surface = CesspitDiving.Surface();
            if (Find.CurrentMap == m && surface != null) Current.Game.CurrentMap = surface;
            int id = m.uniqueID;
            try { PitLost.Left(m); }        // what is left on a layer goes to the lost property office (round 639)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] left on a layer: " + e, 81224032); }
            PocketMapUtility.DestroyPocketMap(m);
            Log.Message("[Open Seas] the cesspit: a layer was left empty and is gone (map " + id + ").");
        }
    }

    public static class CesspitDiving
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            MethodInfo giz = AccessTools.Method(typeof(Pawn), "GetGizmos");
            if (giz != null) h.Patch(giz, null, new HarmonyMethod(typeof(CesspitDiving), "Gizmos_Post"));
            MethodInfo vg = PitSub.VehicleGizmos;
            if (vg != null) h.Patch(vg, null, new HarmonyMethod(typeof(CesspitDiving), "VehGizmos_Post"));        // the sub-hauler dives too (PitCatch.cs)
            else notes.Add("the cesspit: the colonists' buttons were not found, so nobody can dive it");
            PitLight.Patch(h, notes);       // night below (PitLight.cs)
        }

        public static Map Surface()
        {
            CesspitWorld w = CesspitWorld.Get;
            CesspitSite s = w == null ? null : w.Site();
            return s == null || !s.HasMap ? null : s.Map;
        }

        static bool InCrystal(Pawn p)
        {
            return (Diving.Diver(p) || PitSub.Is(p)) && Cesspit.IsSurface(p.Map) && CesspitFish.IsCrystal(p.Position, p.Map) && CesspitWhirl.In(p.Position, p.Map);      // the sub-hauler dives with its crew (PitCatch.cs)
        }

        // in the crystal water but not in the whirlpool: the only way down is in the middle
        static bool OutsideWhirl(Pawn p)
        {
            return Diving.Diver(p) && Cesspit.IsSurface(p.Map) && CesspitFish.IsCrystal(p.Position, p.Map) && !CesspitWhirl.In(p.Position, p.Map);
        }

        static bool Below(Pawn p, CesspitDive d)
        {
            return (Diving.Diver(p) || PitSub.Is(p)) && d != null && d.Layer != null && p.Map == d.Layer;
        }

        // ---- where one comes out
        static IntVec3 Scale(IntVec3 c, Map from, Map to)
        {
            float fx = from.Size.x <= 1 ? 0.5f : c.x / (float)(from.Size.x - 1);
            float fz = from.Size.z <= 1 ? 0.5f : c.z / (float)(from.Size.z - 1);
            return new IntVec3(Mathf.RoundToInt(fx * (to.Size.x - 1)), 0, Mathf.RoundToInt(fz * (to.Size.z - 1)));
        }

        static IntVec3 Spot(Map m, IntVec3 want, bool crystal)
        {
            IntVec3 any = IntVec3.Invalid;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(want, 40f, true))
            {
                if (!c.InBounds(m) || !c.Standable(m) || c.GetEdifice(m) != null) continue;
                if (!crystal || CesspitFish.IsCrystal(c, m)) return c;
                if (!any.IsValid) any = c;
            }
            if (any.IsValid) return any;
            IntVec3 r;
            return CellFinder.TryFindRandomCell(m, delegate(IntVec3 c) { return c.Standable(m); }, out r) ? r : IntVec3.Invalid;
        }

        internal static void Move(Pawn p, Map to, IntVec3 at)
        {
            bool selected = Find.Selector.IsSelected(p);
            Map was = p.Map; Vector3 wasAt = p.DrawPos;
            Decks.StepOnto(p, to, at);
            try { PitCatch.Moved(p, was, to); } catch (Exception e) { Log.ErrorOnce("[Open Seas] a lassoed fish between layers: " + e, 81224320); }      // THE LASSO (PitCatch.cs)
            try { if (Cesspit.IsSurface(was)) FleckMaker.WaterSplash(wasAt, was, 1.6f, 4f); } catch { }
            try { if (Cesspit.IsSurface(to)) FleckMaker.WaterSplash(p.DrawPos, to, 1.6f, 4f); } catch { }
            if (Cesspit.IsSurface(to)) CesspitBody.Breathe(p);
            try                                                                      // the dive heard (round 1199, PitDiveAudio.py)
            {
                SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(Cesspit.IsSurface(to) ? "OS_Pit_DiveUp" : "OS_Pit_DiveDown");
                if (s != null) s.PlayOneShot(new TargetInfo(p.Position, to));
            }
            catch { }
            try { if (p.Position.Fogged(to)) FloodFillerFog.FloodUnfog(p.Position, to); } catch { }
            if (selected) try { CameraJumper.TryJump(p); } catch { }
        }

        public const float OutOfSeason = 0.05f;
        static Map Make(int depth, Map surface, out string biome, out bool rare)
        {
            PitBiomes.Reroll();
            PitBiomes.Forced = PitEye.Answers(depth) ? PitEye.Key : null;        // the open eye (round 601)
            PitLog fl = PitLog.Get;                                                 // the layer seen down a telescope (PitStars, round 1388)
            if (fl != null)
            {
                if (PitBiomes.Forced == null && fl.foreseenDepth == depth && PitBiomes.Named(fl.foreseenKey) != null) PitBiomes.Forced = fl.foreseenKey;
                fl.foreseenKey = null; fl.foreseenDepth = -1;
            }
            int season = PitBiomes.SeasonNow();
            // OUT OF SEASON (round 1132): about one layer in twenty is the place it would be in another season
            PitBiome odd = null;
            if (PitBiomes.Forced == null && depth >= 1 && depth <= CesspitLayers.Unbottom && Rand.Chance(OutOfSeason))
            {
                int other = (season + Rand.RangeInclusive(1, 3)) % 4;
                PitBiome o = PitBiomes.For(depth, other);
                if (o != null && o.season == other) odd = o;
            }
            PitBiome b = odd ?? PitBiomes.For(depth, season);
            biome = b == null ? null : b.key;
            // about one dive in ten, the place's rare visitor is down there too (round 578)
            rare = PitBiomes.RareOf(b) != null && Rand.Chance(b.Stratum ? PitBiomes.StrataRareChance : PitBiomes.RareChance);
            // the phoenix fish always rises again (round 588)
            CesspitDive dv = CesspitDive.Get;
            if (b != null && b.key == "Lava" && dv != null && dv.phoenix) { rare = true; dv.phoenix = false; }
            if (dv != null && dv.promised && PitBiomes.RareOf(b) != null) { rare = true; dv.promised = false; }      // the empty jar's promise (round 1300)
            MapGeneratorDef gen = (b == null ? null : b.Generator) ?? CesspitLayers.Generator(depth);
            if (gen == null) { Log.Error("[Open Seas] the cesspit: there is no layer " + depth + " (OS_CesspitLayer" + depth + ")."); return null; }
            Map m;
            // as big as the surface it lies under (the user, 9 Dec), never smaller than it was
            IntVec3 size = surface != null && surface.Size.x >= CesspitDive.LayerSize ? new IntVec3(surface.Size.x, 1, surface.Size.z) : new IntVec3(CesspitDive.LayerSize, 1, CesspitDive.LayerSize);
            try { m = PocketMapUtility.GeneratePocketMap(size, gen, null, surface); }
            finally { PitBiomes.Forced = null; }
            if (m != null && b != null && b.key == PitEye.Key) PitEye.Opened(m);
            if (m != null) Log.Message("[Open Seas] the cesspit: made layer " + depth + ", " + (b == null ? "?" : b.name + " (" + PitBiomes.SeasonName(b.season) + ")") + ", from " + gen.defName + " (map " + m.uniqueID + ")" + (rare ? ", with its rare visitor" : "") + ".");
            if (m != null && odd != null)
                Messages.Message("Out of season: " + CesspitLayers.Label(depth) + " is " + odd.name + " this time, the place it is in " + PitBiomes.SeasonName(odd.season)
                    + ", though it is " + PitBiomes.SeasonName(season) + " above. Nobody knows why the cesspit does this, now and then.", MessageTypeDefOf.NeutralEvent, false);
            if (m != null && rare)
                Messages.Message("Something rare is in " + b.name + " this time: the water at the hole smells different, and the bubbles come up slower.", MessageTypeDefOf.PositiveEvent, false);
            return m;
        }

        // ---- the orders
        static void Dive(List<Pawn> pawns) { Dive(pawns, 1); }

        // start: the layer the party arrives in; 1 but for riding the walrus (round 1320), which takes them to 3
        static void Dive(List<Pawn> pawns, int start)
        {
            CesspitDive d = CesspitDive.Get;
            Map surface = Surface();
            if (d == null || surface == null) return;
            if (start > 1 && d.Layer != null) start = 1;
            Action go = delegate
            {
                foreach (Pawn p in pawns)
                {
                    if (!InCrystal(p) || d.Layer == null) continue;
                    try
                    {
                        IntVec3 at = Spot(d.layer, Scale(p.Position, p.Map, d.layer), false);
                        if (!at.IsValid) continue;
                        Move(p, d.layer, at);
                        d.Arrived(p);
                    }
                    catch (Exception e) { Log.Error("[Open Seas] diving the cesspit: " + e); }
                }
                if (d.deepest < d.depth) d.deepest = d.depth;
                if (!d.toldFirst)
                {
                    d.toldFirst = true;
                    Find.LetterStack.ReceiveLetter("The cesspit, " + CesspitLayers.Label(1),
                        "Under the crystal water the cesspit goes on down: a wide floor of pale silt and weed, walled with rock, very quiet, lit from far above.\n\n"
                        + "Nothing down here is kept. When the last of your colonists leaves a layer it is gone, with everything left in it; the next dive finds it made new.\n\n"
                        + "Every time a diver arrives in a layer they need a minute (at normal speed) to get their breath before they can surface again. The deeper they go, the longer the way back up.",
                        LetterDefOf.NeutralEvent, new LookTargets(pawns[0]));
                }
            };
            if (d.Layer != null) { go(); return; }
            LongEventHandler.QueueLongEvent(delegate
            {
                try
                {
                    string biome; bool rare;
                    Map m = Make(start, surface, out biome, out rare);
                    if (m == null) { Messages.Message("The cesspit's first layer could not be made (see the log).", MessageTypeDefOf.RejectInput, false); return; }
                    d.layer = m; d.depth = start; d.biome = biome; d.rare = rare; d.rareCome = false;
                    go();
                    d.Entered(start, pawns);
                }
                catch (Exception e) { Log.Error("[Open Seas] the cesspit, going down: " + e); }
            }, "Going down into the cesspit", false, null);
        }

        // Up one layer. From layer 1, those chosen come up into the crystal water; from deeper, the whole party comes
        // up together into a new copy of the layer above (the one they leave is gone).
        static void SurfaceUp(List<Pawn> pawns)
        {
            CesspitDive d = CesspitDive.Get;
            Map surface = Surface();
            if (d == null || d.Layer == null || surface == null) return;
            Map from = d.layer;
            if (d.depth <= 1)
            {
                var going = new List<Pawn>();
                foreach (Pawn p in pawns) if (p.Map == from && d.WaitLeft(p) <= 0) going.Add(p);
                int hands = PitBigHaul.Count(going, from);        // a leviathan-sized catch (round 1277)
                foreach (Pawn p in pawns)
                {
                    if (p.Map != from || d.WaitLeft(p) > 0) continue;
                    try { PitBigHaul.Check(p, hands); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan-sized catch: " + e, 81224495); }
                    PitBends.Ascent(p, d.depth, d.OnLayer(p));
                    try { PitSalt.Ascending(p, from); }                // the look-back pillar (round 1402)
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] not looking back: " + e, 81237082); }
                    try
                    {
                        IntVec3 at = CesspitWhirl.SpotIn(surface);         // up out of the whirlpool
                        if (!at.IsValid) at = Spot(surface, Scale(p.Position, from, surface), true);
                        if (at.IsValid)
                        {
                            Move(p, surface, at);
                            try { PitBar.Surfaced(p, surface); }      // UP OUT OF THE WHIRLPOOL (PitBar.cs)
                            catch (Exception e) { Log.ErrorOnce("[Open Seas] a diver cheered at the pit bar: " + e, 81241018); }
                        }
                    }
                    catch (Exception e) { Log.Error("[Open Seas] surfacing from the cesspit: " + e); }
                }
                if (CesspitDive.Empty(from))
                {
                    try { PitSealPup.Bring(from, surface); }         // the colony's animals come up too (PitSealPup.cs, round 1268)
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] animals coming up: " + e, 81224489); }
                    d.Abandon();
                }
                return;
            }
            int up = d.depth - 1;
            var party = new List<Pawn>();
            IReadOnlyList<Pawn> all = from.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++) if (all[i].Faction == Faction.OfPlayer && !all[i].Dead) party.Add(all[i]);
            string leftBiome = d.biome;
            LongEventHandler.QueueLongEvent(delegate
            {
                try
                {
                    string biome; bool rare;
                    Map m = Make(up, surface, out biome, out rare);
                    if (m == null) { Messages.Message("The layer above could not be made (see the log).", MessageTypeDefOf.RejectInput, false); return; }
                    int hands = PitBigHaul.Count(party, from);        // a leviathan-sized catch (round 1277)
                    foreach (Pawn p in party)
                    {
                        if (!p.Spawned || p.Map != from) continue;
                        try { PitBigHaul.Check(p, hands); }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan-sized catch: " + e, 81224495); }
                        IntVec3 at = Spot(m, Scale(p.Position, from, m), false);
                        if (!at.IsValid) continue;
                        PitBends.Ascent(p, up + 1, d.OnLayer(p));      // up too fast from deep down (round 1118)
                        Move(p, m, at);
                        d.Arrived(p);
                    }
                    Thermocline(d.biome, biome, party);
                    d.layer = m; d.depth = up; d.biome = biome; d.rare = rare; d.rareCome = false;
                    if (Find.CurrentMap == from) Current.Game.CurrentMap = m;
                    try { PitLost.Left(from); }        // what is left on a layer goes to the lost property office (round 639)
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] left on a layer: " + e, 81224032); }
                    try { PitLido.OutBefore(from, leftBiome, party); }      // out of the lido before the bell (round 1452)
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] out before closing: " + e, 81237133); }
                    PocketMapUtility.DestroyPocketMap(from);
                    try { PitPost.Stairs(party); }       // "mind the stairs" (PitPost.cs, round 1331)
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] minding the stairs: " + e, 81224536); }
                    if (!d.Entered(up, party)) Messages.Message("Up to " + CesspitLayers.Label(up) + ". The layer below is gone.", MessageTypeDefOf.NeutralEvent, false);
                }
                catch (Exception e) { Log.Error("[Open Seas] the cesspit, coming up a layer: " + e); }
            }, "Coming up through the cesspit", false, null);
        }

        // ---- down the hole
        public const float Gather = 9f;      // how near the hole every colonist on the layer must be

        public static Thing HoleOn(Map m)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CesspitHole.Def);
            if (m == null || def == null) return null;
            List<Thing> l = m.listerThings.ThingsOfDef(def);
            return l.Count > 0 ? l[0] : null;
        }

        // Why the party cannot go down yet, or null.
        public static string NotReady(Map m)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.Layer == null || m != d.layer) return "Nobody is down here.";
            Thing hole = HoleOn(m);
            if (hole == null) return "There is no hole down from here.";
            var far = new List<string>();
            foreach (Pawn p in m.mapPawns.AllPawnsSpawned)
                if (p.Faction == Faction.OfPlayer && !p.Dead && p.RaceProps.Humanlike && !p.Position.InHorDistOf(hole.Position, Gather)) far.Add(p.LabelShort + (p.Downed ? " (downed: carry them)" : ""));
            if (far.Count > 0) return "The whole party goes down together, and everyone has to be at the hole first. Not there yet: " + string.Join(", ", far.ToArray()) + ".";
            return null;
        }

        public static void Deeper()
        {
            CesspitDive d = CesspitDive.Get;
            Map surface = Surface();
            if (d == null || d.Layer == null || surface == null) return;
            string why = NotReady(d.layer);
            if (why != null) { Messages.Message(why, MessageTypeDefOf.RejectInput, false); return; }
            Map from = d.layer;
            int down = d.depth + 1;
            int drifters = CesspitFish.Count(from, CesspitFish.Drifter);       // followed down (round 1130)
            var party = new List<Pawn>();
            foreach (Pawn p in from.mapPawns.AllPawnsSpawned) if (p.Faction == Faction.OfPlayer && !p.Dead) party.Add(p);
            LongEventHandler.QueueLongEvent(delegate
            {
                try
                {
                    string biome; bool rare;
                    Map m = Make(down, surface, out biome, out rare);
                    if (m == null) { Messages.Message("The layer below could not be made (see the log).", MessageTypeDefOf.RejectInput, false); return; }
                    // they come down beside the next hole, a little way off it
                    IntVec3 land = m.Center + IntVec3.FromVector3(Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * 9f);
                    foreach (Pawn p in party)
                    {
                        if (!p.Spawned || p.Map != from) continue;
                        IntVec3 at = Spot(m, land, false);
                        if (!at.IsValid) continue;
                        Move(p, m, at);
                        d.Arrived(p);
                    }
                    Thermocline(d.biome, biome, party);
                    d.layer = m; d.depth = down; d.biome = biome; d.rare = rare; d.rareCome = false;
                    if (Find.CurrentMap == from) Current.Game.CurrentMap = m;
                    try { PitLost.Left(from); }        // what is left on a layer goes to the lost property office (round 639)
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] left on a layer: " + e, 81224032); }
                    PocketMapUtility.DestroyPocketMap(from);
                    if (down > d.deepest)
                    {
                        d.deepest = down;
                        try { Record(d, down, party); }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] the depth record: " + e, 81224388); }
                    }
                    try { PitSuitWear.Dove(party, down); }      // suits worn past their depth (round 1210)
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] suit wear: " + e, 81224442); }
                    try { PitDiverTitle.Earn(party, down); }     // the pit diver's name (round 1213)
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit diver title: " + e, 81224443); }
                    try { CesspitFish.Followed(m, drifters); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] following the drifter: " + e, 81224387); }
                    try { PitPost.Stairs(party); }       // "mind the stairs" (PitPost.cs, round 1331)
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] minding the stairs: " + e, 81224536); }
                    if (!d.Entered(down, party)) Messages.Message("Down to " + CesspitLayers.Label(down) + ". The layer above is gone.", MessageTypeDefOf.NeutralEvent, false);
                }
                catch (Exception e) { Log.Error("[Open Seas] the cesspit, going down the hole: " + e); }
            }, "Going down the hole", false, null);
        }

        // THE DEPTH RECORD (round 1131): down the hole to a layer nobody of the colony has reached before, the party sets
        // the record: each of them is proud of it (OS_PitThought_DeepestYet, +4 for three days), a message names them,
        // and the cesspit on the world map says who holds it (CesspitDive.deepestBy).
        static void Record(CesspitDive d, int down, List<Pawn> party)
        {
            var names = new List<string>();
            for (int i = 0; i < party.Count; i++)
            {
                Pawn p = party[i];
                if (p == null || p.Dead || !p.Spawned || p.RaceProps == null || !p.RaceProps.Humanlike) continue;
                names.Add(p.LabelShort);
                PitThoughts.Give(p, "OS_PitThought_DeepestYet");
            }
            if (names.Count == 0) return;
            string who = names.Count == 1 ? names[0] : string.Join(", ", names.GetRange(0, names.Count - 1).ToArray()) + " and " + names[names.Count - 1];
            d.deepestBy = who;
            try { PitBarSign.Repainted(); }       // named for the deepest (round 1221)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] repainting the pit bar's sign: " + e, 81224448); }
            if (down < 2) return;
            Messages.Message("Nobody of the colony has been this deep before: " + CesspitLayers.Label(down) + ". The record is " + who + "'s now.", MessageTypeDefOf.PositiveEvent, false);
        }

        // THE THERMOCLINE (round 1124): passing from one layer into another twelve degrees or more colder or hotter, the
        // party feels the line where the water changes, all at once; a message names it and a word rises off each diver.
        public const float Thermo = 12f;
        static void Thermocline(string fromKey, string toKey, List<Pawn> party)
        {
            try
            {
                PitBiome a = PitBiomes.Named(fromKey), b = PitBiomes.Named(toKey);
                if (a == null || b == null || party == null) return;
                float ta = a.Temperature, tb = b.Temperature, dt = tb - ta;
                if (Mathf.Abs(dt) < Thermo) return;
                bool colder = dt < 0f;
                for (int i = 0; i < party.Count; i++)
                    if (party[i] != null && party[i].Spawned && party[i].RaceProps.Humanlike)
                        MoteMaker.ThrowText(party[i].DrawPos, party[i].Map, colder ? "cold!" : "warm!", colder ? new Color(0.6f, 0.8f, 1f) : new Color(1f, 0.7f, 0.4f), 3f);
                Messages.Message("A thermocline: between " + a.name + " and " + b.name + " the water turns " + (colder ? "cold" : "warm") + " all at once, "
                    + ta.ToString("0") + "°C to " + tb.ToString("0") + "°C, sharp as a line drawn across it. The divers feel it through everything they have on.",
                    MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the thermocline: " + e, 81224382); }
        }

        public static Command HoleButton(Map m)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.Layer == null || m != d.layer) return null;
            var c = new Command_Action
            {
                defaultLabel = "Down the hole",
                defaultDesc = "Take the whole party down to " + CesspitLayers.Label(d.depth + 1) + ". Everyone has to be gathered at the hole (carry anyone downed). This layer is gone behind them, and the way back up is one layer at a time, a minute's breath at each.",
                icon = Icon(true),
                action = delegate
                {
                    if (!FirstPress()) return;
                    Deeper();
                }
            };
            int below = d.depth + 1;
            c.defaultDesc += "\n\nBelow: water at " + CesspitLayers.Temperature(below).ToString("0") + "°C, pressure " + CesspitLayers.Pressure(below).ToString("0.#") + ", air lasts " + Mathf.RoundToInt(100f / CesspitBody.AirUse(below)) + "% as long. The way back up from there is " + below + " minutes of waiting.\n\n" + PartyStatus(m, below);
            string why = NotReady(m);
            if (why != null) c.Disable(why);
            return c;
        }

        // Each colonist on this layer: air left and what pressure they can stand, reckoned at that depth.
        public static string PartyStatus(Map m, int depth)
        {
            var lines = new List<string>();
            foreach (Pawn p in m.mapPawns.FreeColonistsSpawned) lines.Add(CesspitBody.Status(p, depth));
            return string.Join("\n", lines.ToArray());
        }

        // ---- buttons
        static Texture2D downTex, upTex;
        static Texture2D Icon(bool down)
        {
            if (down) { if (downTex == null) downTex = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/DiveDown", false) ?? BaseContent.BadTex; return downTex; }
            if (upTex == null) upTex = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/DiveUp", false) ?? BaseContent.BadTex;
            return upTex;
        }

        static int lastPress = -1;
        static bool FirstPress()
        {
            if (Time.frameCount == lastPress) return false;
            lastPress = Time.frameCount;
            return true;
        }

        static List<Pawn> Chosen(Pawn pressed, Predicate<Pawn> fits)
        {
            var list = new List<Pawn>();
            try { foreach (Pawn s in Find.Selector.SelectedPawns) if (fits(s) && !list.Contains(s)) list.Add(s); } catch { }
            if (!list.Contains(pressed) && fits(pressed)) list.Add(pressed);
            return list;
        }

        static Command extra;
        static Command ButtonFor(Pawn p)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null) return null;
            if (Below(p, d))
            {
                Thing hole = HoleOn(p.Map);
                if (hole != null && p.Position.InHorDistOf(hole.Position, Gather))
                    extra = HoleButton(p.Map);
                int wait = d.WaitLeft(p);
                bool party = d.depth > 1;
                var c = new Command_Action
                {
                    defaultLabel = "Surface",
                    defaultDesc = d.depth <= 1
                        ? "Swim up out of the cesspit into the crystal water above. A layer with nobody left in it is gone for good."
                        : "Swim up to " + CesspitLayers.Label(d.depth - 1) + ". The whole party goes together; this layer is gone behind them, and the one above is made new. They will need another minute there before they can go on up.",
                    icon = Icon(false),
                    action = delegate
                    {
                        if (!FirstPress()) return;
                        SurfaceUp(Chosen(p, delegate(Pawn x) { return Below(x, d); }));
                    }
                };
                c.defaultDesc += "\n\n" + PartyStatus(p.Map, d.depth);
                try { string bends = PitBends.SurfaceNote(p.Map, d.depth); if (bends != null) c.defaultDesc += "\n\n" + bends; }      // who would get the bends (round 1667)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the bends on the Surface button: " + e, 81238110); }
                if (wait > 0) c.Disable(p.LabelShort + " is still getting their breath: " + Mathf.CeilToInt(wait / 60f) + "s.");
                else if (party)
                    foreach (Pawn o in d.layer.mapPawns.FreeColonistsSpawned)
                        if (d.WaitLeft(o) > 0) { c.Disable(o.LabelShort + " is still getting their breath: " + Mathf.CeilToInt(d.WaitLeft(o) / 60f) + "s. The party comes up together."); break; }
                return c;
            }
            if (OutsideWhirl(p))
            {
                var swim = new Command_Action
                {
                    defaultLabel = "Swim to the whirlpool",
                    defaultDesc = "The only way down into the cesspit is the great whirlpool in the middle of the crystal water. Every selected colonist in the crystal water swims to it; once in it, they can dive.",
                    icon = Icon(true),
                    action = delegate
                    {
                        if (!FirstPress()) return;
                        foreach (Pawn x in Chosen(p, OutsideWhirl))
                        {
                            IntVec3 to = CesspitWhirl.SpotIn(x.Map);
                            if (to.IsValid) x.jobs.TryTakeOrderedJob(JobMaker.MakeJob(JobDefOf.Goto, to), JobTag.Misc);
                        }
                    }
                };
                if (d.Layer != null && d.depth > 1) swim.Disable("The party is down in " + CesspitLayers.Label(d.depth) + ". Nobody can reach them until they come back up to layer 1.");
                return swim;
            }
            if (!InCrystal(p)) return null;
            var dive = new Command_Action
            {
                defaultLabel = "Dive into the cesspit",
                defaultDesc = "Go down the whirlpool to the cesspit's first layer, " + CesspitLayers.Name(1) + ". Every selected colonist in the whirlpool goes too.\n\nNothing down there is kept: the layer is made new on the way down and is gone once nobody is left in it. A diver needs a minute after arriving before they can surface.\n\nNobody breathes down there: a diver has about four hours of air, plus what their gear carries, used faster the deeper they go. Out of air, they drown. Past the pressure they can stand, the water starts to crush them.\n\n" + CesspitBody.Status(p, 1),
                icon = Icon(true),
                action = delegate
                {
                    if (!FirstPress()) return;
                    Dive(Chosen(p, InCrystal));
                }
            };
            if (d.Layer != null && d.depth > 1) dive.Disable("The party is down in " + CesspitLayers.Label(d.depth) + ". Nobody can reach them until they come back up to layer 1.");
            return dive;
        }

        static IEnumerable<Gizmo> Gizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            if (Mover.IsVehicle(__instance) && PitSub.LeaveVehicles) yield break;      // a vehicle's buttons come from its own patch (VehGizmos_Post)
            foreach (Gizmo g in Mine(__instance)) yield return g;
        }

        static IEnumerable<Gizmo> VehGizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            foreach (Gizmo g in Mine(__instance)) yield return g;
        }

        // RIDING THE WALRUS DOWN (round 1320): with the unclaimed walrus claimed and living in the beach's crystal water
        // (PitLog.whale, round 636), a party in the whirlpool can hold on to it and be taken straight down to layer 3,
        // past the first two, once the colony has been that deep before. Once every three days: it is not young.
        public const int RideLayer = 3, RideRest = 180000;

        static Command RideButton(Pawn p)
        {
            PitLog log = PitLog.Get;
            CesspitDive d = CesspitDive.Get;
            if (log == null || !log.whale || d == null || p.Faction != Faction.OfPlayer || !p.Spawned || p.Map != Surface() || !InCrystal(p)) return null;
            if (d.deepest < RideLayer) return null;
            var ride = new Command_Action
            {
                defaultLabel = "Ride the walrus down",
                defaultDesc = "Hold on to the claimed walrus and let it take the party straight down to " + CesspitLayers.Label(RideLayer) + ", past the first two layers. Every selected colonist in the whirlpool goes. The way back up is one layer at a time, as ever.\n\n" + CesspitBody.Status(p, RideLayer),
                icon = Icon(true),
                action = delegate
                {
                    if (!FirstPress()) return;
                    log.walrusRode = Find.TickManager.TicksGame;
                    List<Pawn> who = Chosen(p, InCrystal);
                    Messages.Message("The walrus has let the party take hold of its tusks and harness, and gone down the cesspit like a stone, bellowing bubbles, past " + CesspitLayers.Name(1) + " and " + CesspitLayers.Name(2) + " without stopping.", MessageTypeDefOf.PositiveEvent, false);
                    Dive(who, RideLayer);
                }
            };
            int wait = log.walrusRode < 0 ? 0 : log.walrusRode + RideRest - Find.TickManager.TicksGame;
            if (d.Layer != null) ride.Disable("The party is already down in " + CesspitLayers.Label(d.depth) + ".");
            else if (wait > 0) ride.Disable("The walrus is resting; it will take the party down again in " + wait.ToStringTicksToPeriod() + ".");
            return ride;
        }

        static List<Gizmo> Mine(Pawn __instance)
        {
            var mine = new List<Gizmo>();
            Command c = null;
            extra = null;
            try { c = ButtonFor(__instance); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's dive button: " + e, 81223947); }
            if (c != null) mine.Add(c);
            if (extra != null) mine.Add(extra);
            Command walrus = null;
            try { walrus = RideButton(__instance); }       // riding the claimed walrus down (round 1320)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ride-the-walrus button: " + e, 81224528); }
            if (walrus != null) mine.Add(walrus);
            Command gaze = null;
            try { gaze = PitMirror.Button(__instance); }     // look into the mirror floor (PitMirror.cs, round 1556)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the look-into-the-mirror-floor button: " + e, 81237553); }
            if (gaze != null) mine.Add(gaze);
            Command fl = null;
            try { fl = PitFlares.Button(__instance); }       // a flare in the pack (PitFlares.cs, round 1189)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the flare button: " + e, 81224430); }
            if (fl != null) mine.Add(fl);
            Command lamp = null;
            try { lamp = PitDiverLamp.Button(__instance); }   // a lamp in the pack (PitDiverLamp.cs, round 1193)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lamp button: " + e, 81224436); }
            if (lamp != null) mine.Add(lamp);
            Command bait = null;
            try { bait = PitBait.Button(__instance); }       // a bait line in the pack (PitBait.cs, round 1194)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bait button: " + e, 81224437); }
            if (bait != null) mine.Add(bait);
            Command ladder = null;
            try { ladder = PitLadder.Button(__instance); }   // a rope ladder in the pack (PitLadder.cs, round 1208)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ladder button: " + e, 81224440); }
            if (ladder != null) mine.Add(ladder);
            Command buddy = null;
            try { buddy = PitBuddy.Button(__instance); }     // buddy breathing (PitBuddy.cs, round 1209)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the share-air button: " + e, 81224441); }
            if (buddy != null) mine.Add(buddy);
            Command haul = null;
            try { haul = PitHaulLine.Button(__instance); }   // sent up the tether line (PitHaulLine.cs, round 1235)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the send-up-the-line button: " + e, 81224458); }
            if (haul != null) mine.Add(haul);
            Command ride = null;
            try { ride = PitHaulLine.RideButton(__instance); }   // wound up the tether line themselves (PitHaulLine.cs, user request)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the go-up-the-line button: " + e, 81224483); }
            if (ride != null) mine.Add(ride);
            Command cut = null;
            try { cut = PitLamprey.CutButton(__instance); }  // cut a teammate's lamprey off (PitLamprey.cs, round 1252)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cut-the-lamprey-off button: " + e, 81224472); }
            if (cut != null) mine.Add(cut);
            Command lift = null;
            try { lift = PitStoneCarp.Button(__instance); }  // lift the stone carp while it is a statue (PitStoneCarp.cs, round 1253)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lift-the-stone-carp button: " + e, 81224474); }
            if (lift != null) mine.Add(lift);
            Command bring = null;
            try { bring = PitLostStatue.Button(__instance); }  // bring a lost diver's statue home (PitLostStatue.cs, round 1622)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bring-them-home button: " + e, 81237881); }
            if (bring != null) mine.Add(bring);
            Command sift = null;
            try { sift = PitBoneMound.Button(__instance); }  // sift the sextons' bone mound (PitBoneMound.cs, round 1254)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sift-the-mound button: " + e, 81224478); }
            if (sift != null) mine.Add(sift);
            Command escort = null;
            try { escort = PitEscort.Button(__instance); }   // swim with the leatherback (PitEscort.cs, round 1255)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the swim-with-the-leatherback button: " + e, 81224479); }
            if (escort != null) mine.Add(escort);
            Command stroke = null;
            try { stroke = PitVelvetRay.Button(__instance); }  // stroke the velvet ray (PitVelvetRay.cs, round 1552)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stroke-the-velvet-ray button: " + e, 81237533); }
            if (stroke != null) mine.Add(stroke);
            Command wash = null;
            try { wash = PitStingWash.Button(__instance); }  // vinegar for a jelly sting (PitStingWash.cs, round 1264)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the wash-the-sting button: " + e, 81224487); }
            if (wash != null) mine.Add(wash);
            Command silt = null;
            try { silt = PitSiltCloud.Button(__instance); }  // kick up the silt (PitSiltCloud.cs, round 1618)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the kick-up-the-silt button: " + e, 81237860); }
            if (silt != null) mine.Add(silt);
            Command sponge = null;
            try { sponge = PitShrimpSponge.Button(__instance); }  // the basket shrimp's sponge, a gift (PitShrimpSponge.cs, round 1266)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the give-the-sponge button: " + e, 81224488); }
            if (sponge != null) mine.Add(sponge);
            return mine;
        }
    }
}

namespace OpenSeas
{
    // THE HOLE: in the middle of every layer, a way down to the next. Select it (or a colonist standing by it) for
    // "Down the hole"; the whole party goes together, and the layer they leave is gone.
    public class CesspitHole : Building
    {
        public const string Def = "OS_PitHole";

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            Command c = null;
            try { c = Spawned ? CesspitDiving.HoleButton(Map) : null; }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's hole: " + e, 81223948); }
            if (c != null) yield return c;
            yield return PitLog.Button();
        }

        public override string GetInspectString()
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != Map) return base.GetInspectString();
            int below = d.depth + 1;
            return "Below: " + CesspitLayers.Label(below) + " (pressure " + CesspitLayers.Pressure(below).ToString("0.#") + ")";
        }
    }
}
