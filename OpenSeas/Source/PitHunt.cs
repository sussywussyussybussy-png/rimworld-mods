// HOSTILE LIFE IN THE CESSPIT: what hunts divers, and what hunts everything else.
//
//  - HUNTERS ON SIGHT. Some of the cesspit's creatures (the rime serpent, the ironclaw sea scorpion, the lamp jaw,
//    the glassjaw, the blind maw, the vent eel) leave a diver alone only until they see one. Within their sight
//    (PitCreatures.Sight, longer at night for the night hunters), and with a clear line to them, they turn and
//    hunt that diver until one of them is dead (the game's permanent manhunter).
//  - CARNIVORES. Every little while, one of the layer's wild predators that is not busy goes after a smaller
//    creature near it (the game's own predator hunt: it kills and eats). Divers near it see "hunting".
//  - PACKS (round 553). Some hunters hunt together (the aurora orca, the reef prowler): when one turns on a diver,
//    every other of its kind within 30 cells comes too. Round 1142: the ironclaw sea scorpions too, in pairs; and when a
//    diver kills one of a pack, the rest of it within 30 cells turn on the divers (Avenge, from FishPawn.Kill).
//  - RIVALS (round 553). Some of the giants cannot stand each other (the sperm whale and the kraken, the kraken and
//    the colossal squid, the megalodon and the mourning whale, the mosasaur and the xiphactinus, the aurora orca and
//    the aurora longneck). When two meet in sight, they fight to the death; divers get a word of it, and the loser is
//    left for whoever is brave enough to pick it over.
//
//  - DIETS (round 564). Some eat one thing only and go after it, predators or not: the leatherback and the mola eat
//    jellies, the aurora orca belugas, the sea otter shells, the sperm whale squid, the shelf moray and the sixgill
//    shark their own layer's small fish.
//  - SCAVENGERS (round 564). A big creature's fresh carcass draws the sleeper shark, the grave hag, the spider crab
//    and the other scavengers from across the layer to pick it over.
//  - ESCORTS (round 575). Remoras and pilotfish keep close to the nearest big creature on the layer.
//  - AMBUSHERS (round 560, PitAmbush.cs). Some are hidden until they strike.
//  - THE LIGHT-EATER'S EYES (round 617, PitGlow.Unseen). At night, a diver who has eaten the light-eater's dish is as
//    dark as the water: the hunters on sight do not see them at all. Once a dive, a message says who slipped past what.
//  - BEHIND THE GLASS (round 626, PitAquarium.Refuge). On the upturned aquarium a diver with their back to a dry tank
//    is an exhibit, not food: nothing but the turnkey crab turns on them.
//
// Both only on the cesspit's layers and its crystal shallows. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas
{
    public class PitHunt : MapComponent
    {
        int pit = -1;      // -1 not known yet, 0 not the cesspit, 1 the cesspit
        int wasNight = -1; // for the message at dusk and at dawn

        public PitHunt(Map map) : base(map) { }

        bool IsPit()
        {
            if (pit < 0)
            {
                bool yes = false;
                try { yes = CesspitLayers.DepthOf(map) >= 1 || Cesspit.IsSurface(map); }
                catch (Exception) { }
                pit = yes ? 1 : 0;
            }
            return pit == 1;
        }

        public override void MapComponentTick()
        {
            int now = Find.TickManager.TicksGame;
            if (now % PitPulse.Beat == PitPulse.Phase && IsPit())
            {
                try { PitPulse.OnBeat(map); }        // the pulse fleas leap on the beat (PitPulse.cs, round 1139)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the pulse fleas: " + e, 81224395); }
            }
            if (now % 250 != 137) return;
            if (!IsPit()) return;
            try { Dusk(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] night on a cesspit layer: " + e, 81223959); }
            try { Watch(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's hunters: " + e, 81223953); }
            try { PitThoughts.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] moods from the deep: " + e, 81223977); }
            try { Escort(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's escorts: " + e, 81223979); }
            try { PitWays.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] PitWays.Tick (map): " + e, 81224377); }
            try { PitStings.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's stings: " + e, 81223978); }
            try { PitLamprey.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a pitch lamprey: " + e, 81223976); }
            try { PitScars.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cookiecutter's plug: " + e, 81223985); }
            try { PitMarch.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the snow crab march: " + e, 81223986); }
            try { PitDeepSounds.Tick(map); }     // the deep's own sounds (PitDeepSounds.cs, round 1202)
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the deep's sounds: " + e, 81224439); }
            try { PitBait.Tick(map); }          // bait lines (PitBait.cs, round 1194)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a bait line: " + e, 81224438); }
            try { PitDiverLamp.Tick(map); }    // the divers' lamps (PitDiverLamp.cs, round 1193)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a diver's lamp: " + e, 81224435); }
            try { PitNewtHide.Tick(map); }     // a lava newt's hide keeps a diver warm (PitNewtHide.cs, round 1191)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a lava newt's hide: " + e, 81224434); }
            try { PitFlares.Tick(map); }      // flares burning down (PitFlares.cs, round 1189)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a flare: " + e, 81224431); }
            try { PitTarCroc.Tick(map); }       // taken into the tar (PitTarCroc.cs, round 1182)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the tar crocodile: " + e, 81224429); }
            try { PitDuskDawn.Tick(map); }      // dusk and dawn below, the first time (PitDuskDawn.cs, round 1181)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] dusk and dawn below: " + e, 81224428); }
            try { PitRareMeet.Tick(map); }      // meeting the rare visitors (PitRareMeet.cs, round 1178)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] meeting a rare visitor: " + e, 81224427); }
            try { PitSiltCloud.Tick(map); }     // silt clouds (PitSiltCloud.cs, round 1177)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] silt clouds: " + e, 81224426); }
            try { PitSeaFire.Tick(map); }       // sea fire in the shallows (PitSeaFire.cs, round 1175)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sea fire: " + e, 81224425); }
            try { PitRibbons.Tick(map); }       // the crystal ribbons dance in the evening (PitRibbons.cs, Surface round 1)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ribbons' dance: " + e, 81237210); }
            try { PitSpriteRise.Tick(map); }    // the weed sprites go up at dusk (PitSpriteRise.cs, round 1174)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the weed sprites: " + e, 81224424); }
            try { PitVelvetRay.Tick(map); }     // the velvet rays lie under the silt (PitVelvetRay.cs, round 1552)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the velvet rays: " + e, 81237532); }
            try { PitEscort.Tick(map); }        // the leatherback escorted (PitEscort.cs, round 1255)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the leatherback escort: " + e, 81224480); }
            try { PitStoneCarp.Tick(map); }     // the stone carp left lying wakes (PitStoneCarp.cs, round 1253)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stone carp waking: " + e, 81224475); }
            try { PitHardened.Tick(map); }      // the pit-born at home (PitHardened.cs, round 1251)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit-born down there: " + e, 81224471); }
            try { PitGrudge.Tick(map); }        // the leviathan sings far off (PitGrudge.cs, round 1249)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the leviathan singing far off: " + e, 81224470); }
            try { PitKettleClutch.Tick(map); }  // the kettle's young rise (PitKettleClutch.cs, round 1247)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the kettle's young: " + e, 81224465); }
            try { PitSparkle.Tick(map); }       // the sea sparkles (PitSparkle.cs, round 1242)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sea sparkle: " + e, 81224462); }
            try { PitVents.Tick(map); }         // the vents breathe (PitVents.cs, round 1173)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the brine vents: " + e, 81224423); }
            try { PitDarkCompany.Tick(map); }   // company in the pressing dark (PitDarkCompany.cs, round 1170)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] company in the dark: " + e, 81224422); }
            try { PitLamplighter.Tick(map); }   // the lamplighter's round (PitLamplighter.cs, round 1169)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lamplighter: " + e, 81224421); }
            try { PitAmberWake.Tick(map); }     // waking in the amber (PitAmberWake.cs, round 1168)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the amber trench: " + e, 81224420); }
            try { PitGraveyard.Tick(map); }     // the ship graveyard's holds (PitGraveyard.cs, round 1166)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ship graveyard: " + e, 81224418); }
            try { PitLibrary.Tick(map); }       // reading the drowned books (PitLibrary.cs, round 1165)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned library: " + e, 81224417); }
            try { PitFossils.Tick(map); }       // loose fossils from the fossil bed's slabs (PitFossils.cs, round 1164)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the fossil bed: " + e, 81224416); }
            try { PitMirror.Tick(map); }        // the mirror floor's reflections (PitMirror.cs, round 1163)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the mirror floor: " + e, 81224415); }
            try { PitHollow.Tick(map); }        // the hollow moon's quiet, moon dust (PitHollow.cs, round 1162)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the hollow moon: " + e, 81224414); }
            try { PitSulphur.Tick(map); }        // the sulphur springs smell (PitSulphur.cs, round 1161)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sulphur springs: " + e, 81224413); }
            try { PitBrinicle.Tick(map); }        // the brinicles freeze (PitBrinicle.cs, round 1160)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the brinicles: " + e, 81224412); }
            try { PitBrine.Tick(map); }        // the brine pools pickle (PitBrine.cs, round 1159)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the brine pools: " + e, 81224411); }
            try { PitPrism.Tick(map); }        // rainbows in the shallows (PitPrism.cs, round 1157)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] rainbows in the shallows: " + e, 81224409); }
            try { PitBubble.Tick(map); }       // the bubble carp hides behind its bubble (PitBubble.cs, round 1607)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bubble carp hiding: " + e, 81237812); }
            try { PitGulls.Tick(map); }        // the gulls find the boil (PitGulls.cs, round 1608)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the gulls over the boil: " + e, 81237814); }
            try { PitShallowsStorm.Tick(map); }        // lightning in the shallows (PitShallowsStorm.cs, round 1637)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] lightning in the shallows: " + e, 81237960); }
            try { PitStranded.Tick(map); }        // fish thrown up on the sand (PitStranded.cs, round 1638)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] fish thrown up on the sand: " + e, 81237961); }
            try { PitRainRise.Tick(map); }        // the fish rise to the rain (PitRainRise.cs, round 1659)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the fish rising to the rain: " + e, 81238070); }
            try { PitRainbow.Tick(map); }        // a rainbow into the cesspit after the rain (PitRainbow.cs, round 1660)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the rainbow after the rain: " + e, 81238071); }
            try { PitBoil.Tick(map); }        // the shoal boils, on the surface (PitBoil.cs, round 1156)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the shoal boiling: " + e, 81224408); }
            try { PitLiveLight.Tick(map); }        // lights that swim (PitLiveLight.cs, round 1155; the surface's sunsuckers, 1158)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the creatures' lights: " + e, 81224407); }
            try { PitOtter.Tick(map); }        // the otter's pearl (PitOtter.cs, round 1151)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the otter's pearl: " + e, 81224405); }
            try { PitTun.Tick(map); }        // the dust bear comes back (PitTun.cs, round 1149)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the dust bear coming back: " + e, 81224404); }
            try { PitKrakenArms.Tick(map); }        // the kraken's arms (PitKrakenArms.cs, round 1148)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the kraken's arms: " + e, 81224402); }
            try { PitRoad.Tick(map); }        // the leviathan's road shakes (PitRoad.cs, round 1145)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the leviathan's road: " + e, 81224400); }
            try { PitMaw.Tick(map); }        // the black maw closes (PitMaw.cs, round 1144)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the black maw closing: " + e, 81224399); }
            try { PitTarPools.Tick(map); }        // tar pools hold on (PitTarPools.cs, round 1143)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the tar pools: " + e, 81224398); }
            try { PitBasilosaurus.Tick(map); }        // the basilosaurus takes what is stuck in the tar (PitBasilosaurus.cs, round 1597)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the basilosaurus at the tar: " + e, 81237760); }
            try { PitLightEater.Tick(map); }        // the light-eaters darken the garden (PitLightEater.cs, round 1140)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the light-eaters: " + e, 81224396); }
            try { PitLayerOneLife.Tick(map); }        // the slug, the frogfish, the sunflower star, the lumpsucker (PitLayerOneLife.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] layer one's new life: " + e, 81241073); }
            try { PitLayerTwoLife.Tick(map); }        // the pistol shrimp, the cleaner shrimp, the giant isopod, the emperor penguins (PitLayerTwoLife.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] layer two's new life: " + e, 81241080); }
            try { PitLayerThreeLife.Tick(map); }      // the dumbo octopus, the blanket octopus, the placodus, the narwhals (PitLayerThreeLife.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] layer three's new life: " + e, 81241091); }
            try { PitLayerFourLife.Tick(map); }       // the fringehead, the marine iguana, the hagfish, the torpedo ray (PitLayerFourLife.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] layer four's new life: " + e, 81241099); }
            try { PitLayerFiveLife.Tick(map); }       // the daggertooth, the atolla, the coffinfish, the pyrosome (PitLayerFiveLife.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] layer five's new life: " + e, 81241105); }
            try { PitLayerSixLife.Tick(map); }       // the black drum, the wreckfish, the cock-eyed squid, the pea crab (PitLayerSixLife.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] layer six's new life: " + e, 81241112); }
            try { PitLayerSevenLife.Tick(map); }       // the silver moony, the cleaner wrasse, the Tully monster, the stargazer (PitLayerSevenLife.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] layer seven's new life: " + e, 81241116); }
            try { PitLayerEightLife.Tick(map); }       // the snailfish, the basking shark, the circle puffer, the mouthbrooder (PitLayerEightLife.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] layer eight's new life: " + e, 81241122); }
            try { PitStratumLife.Tick(map); }       // the usher, the weatherfish, the ponyfish, the glass catfish (PitStratumLife.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life: " + e, 81241127); }
            try { PitStratumLifeII.Tick(map); }     // the barber shrimp, the sea squirts, the paper nautilus, the drumfish (PitStratumLifeII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, II: " + e, 81241132); }
            try { PitStratumLifeIII.Tick(map); }    // the rink skate, the proving puffer, the escapement crab, the valve clam (PitStratumLifeIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, III: " + e, 81241141); }
            try { PitStratumLifeIV.Tick(map); }     // the shanty midshipman, the brine shrimp, the wheel octopus, the shagreen dogfish (PitStratumLifeIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, IV: " + e, 81241149); }
            try { PitStratumLifeV.Tick(map); }      // the spice dragonet, the vigil pinecone, the semaphore cuttle, the lengths mackerel (PitStratumLifeV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, V: " + e, 81241161); }
            try { PitStratumLifeVI.Tick(map); }     // the bell spider, the orchard archerfish, the ward leech, the honeyguide goby (PitStratumLifeVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, VI: " + e, 81241168); }
            try { PitStratumLifeVII.Tick(map); }    // the doctor fish, the cellar olm, the courting seahorses, the neon goby (PitStratumLifeVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, VII: " + e, 81241174); }
            try { PitStratumLifeVIII.Tick(map); }   // the canal crayfish, the milkfish, the operator octopus, the diving beetle (PitStratumLifeVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, VIII: " + e, 81241179); }
            try { PitStratumLifeIX.Tick(map); }   // the bottle octopus, the starry flounder, the leaf slug, the pump cucumber (PitStratumLifeIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, IX: " + e, 81241182); }
            try { PitStratumLifeX.Tick(map); }    // the cushion star, the sea pen, the ropefish, the decorator crab (PitStratumLifeX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, X: " + e, 81241190); }
            try { PitStratumLifeXI.Tick(map); }   // the archerfish, the harlequin shrimp, the balloon puffer, the candy crab (PitStratumLifeXI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XI: " + e, 81241197); }
            try { PitStratumLifeXII.Tick(map); }  // the stargazer squid, the brood seahorse, the ruler fish, the flying gurnard (PitStratumLifeXII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XII: " + e, 81241201); }
            try { PitStratumLifeXIII.Tick(map); } // the pinfish, the thimble hermit, the performing walrus, the window lobster (PitStratumLifeXIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XIII: " + e, 81241209); }
            try { PitStratumLifeXIV.Tick(map); }  // the lens snail, the weathercock, the modeller octopus, the pincushion urchin (PitStratumLifeXIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XIV: " + e, 81241212); }
            try { PitStratumLifeXV.Tick(map); }   // the clockwork turtle, the portrait puffer, the bonnethead, the wish koi (PitStratumLifeXV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XV: " + e, 81241216); }
            try { PitStratumLifeXVI.Tick(map); }  // the by-the-wind sailor, the murmur sprat, the clingfish, the eider (PitStratumLifeXVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XVI: " + e, 81241219); }
            try { PitStratumLifeXVII.Tick(map); } // the Weddell seal, the eagle ray, the orange roughy, the sponge crab (PitStratumLifeXVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XVII: " + e, 81241225); }
            try { PitStratumLifeXVIII.Tick(map); } // the bobtail squid, the basket star, the hammerhead, the lobster (PitStratumLifeXVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XVIII: " + e, 81241229); }
            try { PitStratumLifeXIX.Tick(map); } // the polar cod, the bone-eating worm, the petroleum fly, the giant tubeworm (PitStratumLifeXIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XIX: " + e, 81241235); }
            try { PitStratumLifeXX.Tick(map); } // the sea butterfly, the spiny lobsters, the salp chain, the horseshoe crab (PitStratumLifeXX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XX: " + e, 81241239); }
            try { PitStratumLifeXXI.Tick(map); } // the sand dollar, the cutlassfish, the bristlemouth, the frilled shark (PitStratumLifeXXI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXI: " + e, 81241244); }
            try { PitStratumLifeXXII.Tick(map); } // the vent shrimp, the bigfin squid, the supergiant amphipod, the glowing sucker octopus (PitStratumLifeXXII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXII: " + e, 81241250); }
            try { PitStratumLifeXXIII.Tick(map); } // the whale louse, the flying fish, the heart urchin, the stonefish (PitStratumLifeXXIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXIII: " + e, 81241256); }
            try { PitStratumLifeXXIV.Tick(map); }  // the sea toad, the sea sapphire, the sea firefly, the peacock flounder (PitStratumLifeXXIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXIV: " + e, 81241259); }
            try { PitStratumLifeXXV.Tick(map); }   // the midshipman, the sea mouse, the flashlight fish, the wentletrap (PitStratumLifeXXV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXV: " + e, 81241264); }
            try { PitStratumLifeXXVI.Tick(map); }  // the pelican eel, the telescope octopus, the cockatoo squid, the bloodbelly (PitStratumLifeXXVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXVI: " + e, 81241268); }
            try { PitStratumLifeXXVII.Tick(map); } // the lanternshark, the needlefish, the watchman goby, the cowfish (PitStratumLifeXXVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXVII: " + e, 81241275); }
            try { PitStratumLifeXXVIII.Tick(map); } // the butterfish, the cardinalfish, the goldfish, the axolotl (PitStratumLifeXXVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXVIII: " + e, 81241282); }
            try { PitStratumLifeXXIX.Tick(map); }  // the opah, the carrier shell, the lionfish, the pipefish (PitStratumLifeXXIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXIX: " + e, 81241287); }
            try { PitStratumLifeXXX.Tick(map); }   // the bubble-eye, the pyjama shark, the seamoth, the biscuit star (PitStratumLifeXXX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXX: " + e, 81241292); }
            try { PitStratumLifeXXXI.Tick(map); }  // the croaker, the cone snail, the sea hare, the firefish (PitStratumLifeXXXI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXI: " + e, 81241297); }
            try { PitStratumLifeXXXII.Tick(map); } // the sleeper skate, the violet snail, the schoolmaster, the sea gooseberry (PitStratumLifeXXXII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXII: " + e, 81241304); }
            try { PitStratumLifeXXXIII.Tick(map); } // the soda shrimp, the blobfish, the magpie wrasse, the nurse shark (PitStratumLifeXXXIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXIII: " + e, 81241326); }
            try { PitStratumLifeXXXIV.Tick(map); }  // the bannerfish, the potter's angelfish, the blacksmith, the barrelfish (PitStratumLifeXXXIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXIV: " + e, 81241333); }
            try { PitStratumLifeXXXV.Tick(map); }   // the barge horse, the tumbler, the pupilfish, the fortune-teller (PitStratumLifeXXXV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXV: " + e, 81241339); }
            try { PitStratumLifeXXXVI.Tick(map); }  // the feejee mermaid, the safelight shrimp, the turndown ray, the rail pipefish (PitStratumLifeXXXVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXVI: " + e, 81241347); }
            try { PitStratumLifeXXXVII.Tick(map); } // the upfall jelly, the razorfish, the darning eel, the nocturne carp (PitStratumLifeXXXVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXVII: " + e, 81241353); }
            try { PitStratumLifeXXXVIII.Tick(map); } // the pinsetter crab, the forecast flounder, the oil-can puffer, the caulking eel (PitStratumLifeXXXVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXVIII: " + e, 81241360); }
            try { PitStratumLifeXXXIX.Tick(map); } // the millstone ray, the cream skimmer, the splicing eel, the smoker fish (PitStratumLifeXXXIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXIX: " + e, 81241363); }
            try { PitStratumLifeXL.Tick(map); } // the topiary puffer, the contrail swift, the udder jelly, the catchlight minnow (PitStratumLifeXL.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XL: " + e, 81241391); }
            try { PitStratumLifeXLI.Tick(map); } // the nurse goby, the dresser crab, the clearblood fish, the glasswing butterfly (PitStratumLifeXLI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLI: " + e, 81241406); }
            try { PitStratumLifeXLII.Tick(map); } // the mudlark crab, the carrion amphipod, the salmon shark, the spookfish (PitStratumLifeXLII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLII: " + e, 81241416); }
            try { PitStratumLifeXLIII.Tick(map); } // Venus's girdle, the sea lily, the bearded seal, the vent mussel (PitStratumLifeXLIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLIII: " + e, 81241427); }
            try { PitStratumLifeXLIV.Tick(map); } // the ratfish, the tripod fish, the sabretooth fish, the wolffish (PitStratumLifeXLIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLIV: " + e, 81241443); }
            try { PitStratumLifeXLV.Tick(map); }  // the whipnose, the tubeshoulder, the cusk eel, the sea scorpion (PitStratumLifeXLV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLV: " + e, 81241458); }
            try { PitStratumLifeXLVI.Tick(map); } // the sulphur eel, the silver dollar, the nudibranch, the abalone (PitStratumLifeXLVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLVI: " + e, 81241470); }
            try { PitStratumLifeXLVII.Tick(map); } // the choir pipefish, the pelagothuria, the argonaut, the prism goby (PitStratumLifeXLVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLVII: " + e, 81241478); }
            try { PitStratumLifeXLVIII.Tick(map); } // the scaly-foot snail, the seep mussel, the osedax, the sinus ray (PitStratumLifeXLVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLVIII: " + e, 81241491); }
            try { PitStratumLifeXLIX.Tick(map); } // the frieze wrasse, the catalogue blenny, the glass comb, the bell drum (PitStratumLifeXLIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLIX: " + e, 81241502); }
            try { PitStratumLifeL.Tick(map); } // the candling goby, the halfbeak, the lattice flounder, the salt puffer (PitStratumLifeL.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, L: " + e, 81241512); }
            try { PitStratumLifeLI.Tick(map); } // the tribute dory, the nest gourami, the finder gurnard, the steam blenny (PitStratumLifeLI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LI: " + e, 81241519); }
            try { PitStratumLifeLII.Tick(map); } // the matinee idol, the metronome squirrelfish, the star puffer, the nurse discus (PitStratumLifeLII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LII: " + e, 81241529); }
            try { PitStratumLifeLIII.Tick(map); } // the franked remora, the strongman grouper, the zebra shark, the signalman jack (PitStratumLifeLIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LIII: " + e, 81241538); }
            try { PitStratumLifeLIV.Tick(map); } // the lamp-oil blenny, the diving flyingfish, the haberdasher sole, the lecturer lanternfish (PitStratumLifeLIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LIV: " + e, 81241547); }
            try { PitStratumLifeLV.Tick(map); } // the debutante mandarin, the soap boxfish, the school tetra, the bumblebee goby (PitStratumLifeLV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LV: " + e, 81241556); }
            try { PitStratumLifeLVI.Tick(map); } // the matinee flashlight fish, the clockwork seahorse, the crumb blenny, the daguerreotype hatchetfish (PitStratumLifeLVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LVI: " + e, 81241565); }
            try { PitStratumLifeLVII.Tick(map); } // the porter lionfish, the rink halfbeak, the sherbet nudibranch, the barber's pole wrasse (PitStratumLifeLVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LVII: " + e, 81241574); }
            try { PitStratumLifeLVIII.Tick(map); } // the tincture seahorse, the pinstripe goby, the bandsman cornetfish, the line catfish (PitStratumLifeLVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LVIII: " + e, 81241584); }
            try { PitStratumLifeLIX.Tick(map); } // the compositor blenny, the wax angelfish, the firehouse molly, the loupe goby (PitStratumLifeLIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LIX: " + e, 81241593); }
            try { PitStratumLifeLX.Tick(map); } // the bowling puffer, the matron wrasse, the forecast tetra, the alderman grouper (PitStratumLifeLX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LX: " + e, 81241602); }
            try { PitStratumLifeLXI.Tick(map); } // the spark plug blenny, the christening sprat, the miller's thumb, the thumbprint loach (PitStratumLifeLXI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXI: " + e, 81241611); }
            try { PitStratumLifeLXII.Tick(map); } // the rasp filefish, the hop pipefish, the spinner's gunnel, the honeycomb moray (PitStratumLifeLXII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXII: " + e, 81241620); }
            try { PitStratumLifeLXIII.Tick(map); } // the roses-and-castles tetra, the towpath tench, the clocking goby, the fancier's dragonet (PitStratumLifeLXIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXIII: " + e, 81241630); }
            try { PitStratumLifeLXIV.Tick(map); } // the peel flounder, the wick-trimmer shrimp, the night-rounds cardinalfish, the cooper wrasse (PitStratumLifeLXIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXIV: " + e, 81241650); }
            try { PitStratumLifeLXV.Tick(map); } // the egg cowrie, the night-cook gurnard, the bookmark pipefish, the bell-air goby (PitStratumLifeLXV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXV: " + e, 81241659); }
            try { PitStratumLifeLXVI.Tick(map); } // the moonflower nudibranch, the veil parrotfish, the cradle wrasse, the rimecoat snailfish (PitStratumLifeLXVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXVI: " + e, 81241668); }
            try { PitStratumLifeLXVII.Tick(map); } // the wedding shrimp, the watchman grouper, the blubber squat lobster, the hoarfrost anemone (PitStratumLifeLXVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXVII: " + e, 81241677); }
            try { PitStratumLifeLXVIII.Tick(map); } // the ember lanternshark, the man-of-war fish, the amber sealing worm, the aurora sea angel (PitStratumLifeLXVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXVIII: " + e, 81241691); }
            try { PitStratumLifeLXIX.Tick(map); } // the brine vent crab, the cinder blenny, the seep snailfish, the spring nudibranch (PitStratumLifeLXIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXIX: " + e, 81241700); }
            try { PitStratumLifeLXX.Tick(map); } // the snipe eel, the ribbonfish, the methane ice worm, the glass lizardfish (PitStratumLifeLXX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXX: " + e, 81241708); }
            try { PitStratumLifeLXXI.Tick(map); } // the hum grunt, the carpenter wrasse, the piglet squid, the noble pen shell (PitStratumLifeLXXI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXI: " + e, 81241717); }
            try { PitStratumLifeLXXII.Tick(map); } // the mirrorbelly, the rainbow runner, the belemnite, the brittle star (PitStratumLifeLXXII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXII: " + e, 81241726); }
            try { PitStratumLifeLXXIII.Tick(map); } // the tonguefish, the halosaur, the flapjack, the lancetfish (PitStratumLifeLXXIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXIII: " + e, 81241735); }
            try { PitStratumLifeLXXIV.Tick(map); }  // the kitefin, the velvet whalefish, the armorhead, the glassfish (PitStratumLifeLXXIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXIV: " + e, 81241744); }
            try { PitStratumLifeLXXV.Tick(map); }  // the violet snail, the salt doctor, the dreamfish, the glass pleco (PitStratumLifeLXXV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXV: " + e, 81241752); }
            try { PitStratumLifeLXXVI.Tick(map); }  // the finder goatfish, the hot-water cowfish, the prompt wrasse, the pendulum jelly (PitStratumLifeLXXVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXVI: " + e, 81241760); }
            try { PitStratumLifeLXXVII.Tick(map); }  // the starchart cuttle, the swaddle ray, the letter pilot, the toffee urchin (PitStratumLifeLXXVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXVII: " + e, 81241768); }
            try { PitStratumLifeLXXVIII.Tick(map); }  // the ringmaster lionfish, the tea trolley crab, the midnight swimmer, the till crab (PitStratumLifeLXXVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXVIII: " + e, 81241778); }
            try { PitStratumLifeLXXIX.Tick(map); }  // the pointer flashlight fish, the glitterball puffer, the darning snail, the gold starfish (PitStratumLifeLXXIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXIX: " + e, 81241788); }
            try { PitSpeciesEvents.Tick(map); }     // species events: the brood, the blanket, the tusking, the chorus (PitSpeciesEvents.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events: " + e, 81241156); }
            try { PitSpeciesEventsII.Tick(map); }   // species events II: the punch, the bloom, the carrion herd, the offering, the cloak (PitSpeciesEventsII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events II: " + e, 81241166); }
            try { PitSpeciesEventsIII.Tick(map); }  // species events III: the living fossil, the old harpoon, the walk, the old one (PitSpeciesEventsIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events III: " + e, 81241172); }
            try { PitSpeciesEventsIV.Tick(map); }   // species events IV: the king of herrings, the jaws, the old pair, the show (PitSpeciesEventsIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events IV: " + e, 81241176); }
            try { PitSpeciesEventsV.Tick(map); }    // species events V: the shoal turns, the corkscrew, the breath, the grazing (PitSpeciesEventsV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events V: " + e, 81241185); }
            try { PitSpeciesEventsVI.Tick(map); }   // species events VI: the impressions, the scolding, the march, the boot (PitSpeciesEventsVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events VI: " + e, 81241193); }
            try { PitSpeciesEventsVII.Tick(map); }  // species events VII: the snap, the sand, the escort, the jolt (PitSpeciesEventsVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events VII: " + e, 81241205); }
            try { PitSpeciesEventsVIII.Tick(map); } // species events VIII: the raft, the knot, the cleaning, the flash (PitSpeciesEventsVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events, VIII: " + e, 81241214); }
            try { PitSpeciesEventsIX.Tick(map); }   // species events IX: the song, the nose, the flock, the old one (PitSpeciesEventsIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events IX: " + e, 81241222); }
            try { PitSpeciesEventsX.Tick(map); }   // species events X: the click, the picking, the boom, the red flash (PitSpeciesEventsX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events X: " + e, 81241231); }
            try { PitSpeciesEventsXI.Tick(map); }   // species events XI: the look up, the bite that holds, the dance, the swallowing (PitSpeciesEventsXI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XI: " + e, 81241241); }
            try { PitSpeciesEventsXII.Tick(map); }   // species events XII: the dusk dance, the spine, the pearl, the vanishing (PitSpeciesEventsXII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XII: " + e, 81241246); }
            try { PitSpeciesEventsXIII.Tick(map); }   // species events XIII: the timber, the silent wing, the sweet shelf, the ticking (PitSpeciesEventsXIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XIII: " + e, 81241252); }
            try { PitSpeciesEventsXIV.Tick(map); }    // species events XIV: the righting, the queue, the doves, the trident tooth (PitSpeciesEventsXIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XIV: " + e, 81241261); }
            try { PitSpeciesEventsXV.Tick(map); }     // species events XV: the passing, the landing, the heartbeat, the stone that breathed (PitSpeciesEventsXV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XV: " + e, 81241270); }
            try { PitSpeciesEventsXVI.Tick(map); }    // species events XVI: the sitting, the spectrum, the trail, the boot (PitSpeciesEventsXVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XVI: " + e, 81241277); }
            try { PitSpeciesEventsXVII.Tick(map); }   // species events XVII: the chord, the lining, the curtain call, the true spiral (PitSpeciesEventsXVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XVII: " + e, 81241280); }
            try { PitSpeciesEventsXVIII.Tick(map); }  // species events XVIII: the gulp, the margin, the crest, the red lantern (PitSpeciesEventsXVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XVIII: " + e, 81241285); }
            try { PitSpeciesEventsXIX.Tick(map); }    // species events XIX: the lens, the guard of honour, the late show, the wind-down (PitSpeciesEventsXIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XIX: " + e, 81241289); }
            try { PitSpeciesEventsXX.Tick(map); }     // species events XX: the cutlery drawer, the brood let go, the one gold coin, the regrowth (PitSpeciesEventsXX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XX: " + e, 81241294); }
            try { PitSpeciesEventsXXI.Tick(map); }    // species events XXI: the eclipse, the parcel, the herding, the last waltz (PitSpeciesEventsXXI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXI: " + e, 81241299); }
            try { PitSpeciesEventsXXII.Tick(map); }   // species events XXII: the hot spring, the bedtime story, the star chart, the kneading (PitSpeciesEventsXXII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXII: " + e, 81241302); }
            try { PitSpeciesEventsXXIII.Tick(map); }  // species events XXIII: the crossed line, the antidote, the purple broadside, the bell (PitSpeciesEventsXXIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXIII: " + e, 81241317); }
            try { PitSpeciesEventsXXIV.Tick(map); }   // species events XXIV: the last train, the dye tub, the lesson, the glasshouse rainbow (PitSpeciesEventsXXIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXIV: " + e, 81241322); }
            try { PitSpeciesEventsXXV.Tick(map); }    // species events XXV: the float, the waxwork that blinked, the pawn ticket, the ward round (PitSpeciesEventsXXV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXV: " + e, 81241328); }
            try { PitSpeciesEventsXXVI.Tick(map); }   // species events XXVI: the procession, the last firing, the anvil chorus, last orders (PitSpeciesEventsXXVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXVI: " + e, 81241337); }
            try { PitSpeciesEventsXXVII.Tick(map); }  // species events XXVII: the load comes through, the race home, the staring contest, the fortune told true (PitSpeciesEventsXXVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXVII: " + e, 81241343); }
            try { PitSpeciesEventsXXVIII.Tick(map); } // species events XXVIII: roll up, the photograph, the beds are made, the couples skate (PitSpeciesEventsXXVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXVIII: " + e, 81241349); }
            try { PitSpeciesEventsXXIX.Tick(map); } // species events XXIX: the star shower, the shaving mug, the suit is finished, the lullaby (PitSpeciesEventsXXIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXIX: " + e, 81241358); }
            try { PitSpeciesEventsXXX.Tick(map); } // species events XXX: the lost ball, sailing by, the horn, the launch (PitSpeciesEventsXXX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXX: " + e, 81241365); }
            try { PitSpeciesEventsXXXI.Tick(map); } // species events XXXI: the sack collected, the butter comes, the rope finished, the propolis (PitSpeciesEventsXXXI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXXI: " + e, 81241367); }
            try { PitSpeciesEventsXXXII.Tick(map); } // species events XXXII: fair weather, the wedding, it settles, the long fast (PitSpeciesEventsXXXII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXXII: " + e, 81241373); }
            try { PitSpeciesEventsXXXIII.Tick(map); } // species events XXXIII: the song, it does not see you, a hundred mirrors, underfoot (PitSpeciesEventsXXXIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXXIII: " + e, 81241376); }
            try { PitSpeciesEventsXXXIV.Tick(map); } // species events XXXIV: the wind's way, the chart, divers have, cold in the hand (PitSpeciesEventsXXXIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXXIV: " + e, 81241385); }
            try { PitSpeciesEventsXXXV.Tick(map); } // species events XXXV: the spark show, a bed for the night, the stroke, the sprites' hoard (PitSpeciesEventsXXXV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXXV: " + e, 81241395); }
            try { PitSpeciesEventsXXXVI.Tick(map); } // species events XXXVI: the bell chord, the double, what the hollow cod swallowed, the lantern lent (PitSpeciesEventsXXXVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXXVI: " + e, 81241401); }
            try { PitSpeciesEventsXXXVII.Tick(map); } // species events XXXVII: written in light, the lattice crab's offering, seen through, the light that bit, the old one (PitSpeciesEventsXXXVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXXVII: " + e, 81241411); }
            try { PitSpeciesEventsXXXVIII.Tick(map); } // species events XXXVIII: the crab's garden, chased off, the gulp, the moray's hole, the bobbit's strike, the golden pass (PitSpeciesEventsXXXVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXXVIII: " + e, 81241423); }
            try { PitSpeciesEventsXXXIX.Tick(map); } // species events XXXIX: the whorl, the dragon's brood, the slow stampede, the clingfish rides, the dresser's ring (PitSpeciesEventsXXXIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XXXIX: " + e, 81241433); }
            try { PitSpeciesEventsXL.Tick(map); } // species events XL: the snowfall, the bream's kitchen, the ash shoal, the warm coil, the worm's fleece (PitSpeciesEventsXL.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XL: " + e, 81241436); }
            try { PitSpeciesEventsXLI.Tick(map); } // species events XLI: the dry beetle, the conch's road, the salmon's dig, the glass ray, the pumice rise (PitSpeciesEventsXLI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XLI: " + e, 81241449); }
            try { PitSpeciesEventsXLII.Tick(map); } // species events XLII: the shrimp's chimney, the slug's balm, the worms' blink, the hush, the red lamp (PitSpeciesEventsXLII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XLII: " + e, 81241462); }
            try { PitSpeciesEventsXLIII.Tick(map); } // species events XLIII: the comet's pointing, the snail's file, the old eye, the lamp to draw by, the glass heart, the sky's arm (PitSpeciesEventsXLIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XLIII: " + e, 81241472); }
            try { PitSpeciesEventsXLIV.Tick(map); } // species events XLIV: the angel's flight, the turtle's supper, the huddle, the live birth, the spider's legs (PitSpeciesEventsXLIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XLIV: " + e, 81241481); }
            try { PitSpeciesEventsXLV.Tick(map); } // species events XLV: the buried shock, the whale's lullaby, the sailing colony, the mane's nursery, the box jelly's eyes, the crushed shells (PitSpeciesEventsXLV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XLV: " + e, 81241489); }
            try { PitSpeciesEventsXLVI.Tick(map); } // species events XLVI: the round mouth, the rising shell, the iron moult, the scent of blood, the salt shape, the frost flowers, the worm's constellation (PitSpeciesEventsXLVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XLVI: " + e, 81241498); }
            try { PitSpeciesEventsXLVII.Tick(map); } // species events XLVII: the burglar alarm, the cast cloak, the held breath, the round bite, the old money, the squadron, the glass heart (PitSpeciesEventsXLVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events, XLVII: " + e, 81241509); }
            try { PitSpeciesEventsXLVIII.Tick(map); } // species events XLVIII: the great eye, the old shape, the ride, the tongue, the false stars, the iron shed, the first sight (PitSpeciesEventsXLVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XLVIII: " + e, 81241526); }
            try { PitSpeciesEventsXLIX.Tick(map); } // species events XLIX: the song, the sand circle, the cleaning, the sting, the rainbow runs, the legs, the cysts (PitSpeciesEventsXLIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events XLIX: " + e, 81241535); }
            try { PitSpeciesEventsL.Tick(map); } // species events L: the running, the leech, the run across, the salt tooth, the pulse, the feathers, the circle (PitSpeciesEventsL.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events L: " + e, 81241545); }
            try { PitSpeciesEventsLI.Tick(map); } // species events LI: the pair, the rising, the sketch, the open mouth, the sneeze, the tangle, the lean (PitSpeciesEventsLI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LI: " + e, 81241554); }
            try { PitSpeciesEventsLII.Tick(map); } // species events LII: the green arm, the pup, the round, the drumming, the mouth-off, the ink, the lodger (PitSpeciesEventsLII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LII: " + e, 81241563); }
            try { PitSpeciesEventsLIII.Tick(map); } // species events LIII: the moonlight, the blue cloud, the tail, the shriek, the slime, the picking-over, the stars counted, the coal (PitSpeciesEventsLIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LIII: " + e, 81241572); }
            try { PitSpeciesEventsLIV.Tick(map); } // species events LIV: the taste, the scrape, the telling-off, the carving, the pass, the green eyes, the ride, the hatch (PitSpeciesEventsLIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LIV: " + e, 81241582); }
            try { PitSpeciesEventsLV.Tick(map); } // species events LV: the gulp, the seam, the moult, the floor gets up, the frozen one, the rowers, the stitches, the spar (PitSpeciesEventsLV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LV: " + e, 81241591); }
            try { PitSpeciesEventsLVI.Tick(map); } // species events LVI: the scraping, the net, the cast, the cleaning, the brood, the tasting, the glide, the blue tongue (PitSpeciesEventsLVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LVI: " + e, 81241600); }
            try { PitSpeciesEventsLVII.Tick(map); } // species events LVII: the sweep, the buttons, the look down, the run, the congregation, the migration, the boom, the hover (PitSpeciesEventsLVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LVII: " + e, 81241605); }
            try { PitSpeciesEventsLVIII.Tick(map); } // species events LVIII: the grip, the peek, the stillness, the belly light, the hum, the strike, the statue that got up, the whistles (PitSpeciesEventsLVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LVIII: " + e, 81241608); }
            try { PitSpeciesEventsLIX.Tick(map); } // species events LIX: the sparks, the launch, the meal ark, the print, the fitting, the last post, the sealed bottle, the numbers (PitSpeciesEventsLIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LIX: " + e, 81241617); }
            try { PitSpeciesEventsLX.Tick(map); } // species events LX: the last edition, the sealed pots, the bell, the ring, the shoeing, the cellar cask, the long walk, the last comb (PitSpeciesEventsLX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LX: " + e, 81241627); }
            try { PitSpeciesEventsLXI.Tick(map); } // species events LXI: the freedom of the town, the last frame, the last log, the medicine cupboard, the Buckby can, home late, the lock keeper's lamp, the race cups (PitSpeciesEventsLXI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LXI: " + e, 81241636); }
            try { PitSpeciesEventsLXII.Tick(map); } // species events LXII: the last winding, the first dance, the measuring, the morning lecture, the sitting, the register, the signal box, the test of strength (PitSpeciesEventsLXII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LXII: " + e, 81241643); }
            try { PitSpeciesEventsLXIII.Tick(map); } // species events LXIII: the pruning, the right shelf, the tasting, the cure, the cue, the guided tour, heads or tails, the nest lining (PitSpeciesEventsLXIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LXIII: " + e, 81241652); }
            try { PitSpeciesEventsLXIV.Tick(map); } // species events LXIV: the salt blessing, the koi's wish, a good scrub, wound up, a letter for you, spun sugar, feeding time, left luggage (PitSpeciesEventsLXIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LXIV: " + e, 81241666); }
            try { PitSpeciesEventsLXV.Tick(map); } // species events LXV: the audience, pickling, on the board, the other sock, the shell's lines, curtain call, a shot for you, the hold (PitSpeciesEventsLXV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LXV: " + e, 81241675); }
            try { PitSpeciesEventsLXVI.Tick(map); } // species events LXVI: after hours, one for the road, overdue, midnight, the hatching, claimed, lullaby, last waltz (PitSpeciesEventsLXVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LXVI: " + e, 81241684); }
            try { PitSpeciesEventsLXVII.Tick(map); } // species events LXVII: handover, first batch, wrong room, quenched, the old knot, redeemed, last train, trimmed (PitSpeciesEventsLXVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LXVII: " + e, 81241693); }
            try { PitSpeciesEventsLXVIII.Tick(map); } // species events LXVIII: hide and seek, the net, the lure, the chambers, passed over, the crusher, the marrow, the strike (PitSpeciesEventsLXVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LXVIII: " + e, 81241702); }
            try { PitSpeciesEventsLXIX.Tick(map); } // species events LXIX: the opening, the grind, the brood, the red lamp, the purse, the decorator, the lid, the leap (PitSpeciesEventsLXIX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LXIX: " + e, 81241710); }
            try { PitSpeciesEventsLXX.Tick(map); } // species events LXX: the fang, the note, the print, the crown, the veil, the pickle, the hat, the crush (PitSpeciesEventsLXX.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LXX: " + e, 81241719); }
            try { PitSpeciesEventsLXXI.Tick(map); } // species events LXXI: the slough, the wheel, the halo, the threads, the picking, the earthrise, the gold tooth, the prism ring (PitSpeciesEventsLXXI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events LXXI: " + e, 81241728); }
            try { PitSpeciesEventsLXXII.Tick(map); } // the crack, the calcite eyes, the stare, the tripod, the grin, the bone garden, the faceplate rainbow, the drift (PitSpeciesEventsLXXII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events, LXXII: " + e, 81241737); }
            try { PitSpeciesEventsLXXIII.Tick(map); } // the print, the lead, the blush, the stomach, the face, the race, the ink, the splint (PitSpeciesEventsLXXIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events, LXXIII: " + e, 81241746); }
            try { PitSpeciesEventsLXXIV.Tick(map); }  // the knot, the pulse, the rim, the beads, the bask, the scrub, the vision, the label (PitSpeciesEventsLXXIV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events, LXXIV: " + e, 81241754); }
            try { PitSpeciesEventsLXXV.Tick(map); }  // the ring, the doze, the curtain call, the count, the popcorn, the mirrors, the ghost light, the works (PitSpeciesEventsLXXV.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events, LXXV: " + e, 81241762); }
            try { PitSpeciesEventsLXXVI.Tick(map); }  // the shooting star, the cot, the parcel, the prize, the full moon, the pearl, the copperplate, the hall of mirrors (PitSpeciesEventsLXXVI.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events, LXXVI: " + e, 81241770); }
            try { PitSpeciesEventsLXXVII.Tick(map); }  // the grand parade, the buffet, the medal, no sale, the key, the waiting room, the lengths, the window (PitSpeciesEventsLXXVII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events, LXXVII: " + e, 81241780); }
            try { PitSpeciesEventsLXXVIII.Tick(map); }  // the light show, the slow dance, the filters, top of the class, the jolt, the tango, the folding, the confiscated sweets (PitSpeciesEventsLXXVIII.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] species events, LXXVIII: " + e, 81241790); }
            try { PitGaribaldi.Tick(map); }        // the garibaldi's patch (PitGaribaldi.cs, round 1137)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the garibaldi's patch: " + e, 81224393); }
            try { PitWhaleSong.Tick(map); }        // the mourning whale sings (PitWhaleSong.cs, round 1136)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the mourning whale's song: " + e, 81224392); }
            try { PitBells.Tick(map); }        // the field of bells rings (PitBells.cs, round 1135)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the field of bells: " + e, 81224391); }
            try { PitBreath.Tick(map); }        // the hole breathes out (PitBreath.cs, round 1134)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the hole breathing: " + e, 81224390); }
            try { PitLure.Tick(map); }        // the lamp-jaw's lure (PitLure.cs, round 1133)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lamp-jaw's lure: " + e, 81224389); }
            try { PitLightsOut.Tick(map); }        // the lumenfish put their lights out for the sixgill (PitLightsOut.cs, round 1554)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lumenfish going dark: " + e, 81237543); }
            try { PitCrown.Tick(map); }        // the crownfish looks (PitCrown.cs, round 1126)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the crownfish's look: " + e, 81224384); }
            try { PitBends.Tick(map); }        // the diver's ears pop: safe to climb (PitBends.cs, round 1667)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ears popping: " + e, 81238111); }
            try { PitChorus.Tick(map); PitChorus.HumTick(map); }        // the bellfish chorus (PitChorus.cs, round 1125)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bellfish chorus: " + e, 81224383); }
            try { PitCaughtGlass.Tick(map); }        // something caught in the glass forest's spires (PitCaughtGlass.cs, round 1553)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] something seen in the glass: " + e, 81237542); }
            try { PitThorns.Tick(map); }        // the plants that bite back (PitThorns.cs, round 1123)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the plants that bite back: " + e, 81224381); }
            try { PitSealPup.Tick(map); }        // a harp seal pup on the ice (PitSealPup.cs, round 1268)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the harp seal pup: " + e, 81237056); }
            try { PitInkMarks.Tick(map); }        // the ink squids' marks (PitInkMarks.cs, round 1272)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ink squids' marks: " + e, 81224492); }
            try { PitSmallFall.Tick(map); }        // a whale fall in small (PitSmallFall.cs, round 1273)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a whale fall in small: " + e, 81224493); }
            try { PitWhaleFallTurn.Tick(map); }        // the whale fall turns (PitWhaleFallTurn.cs, round 1276)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the whale fall turning: " + e, 81224494); }
            try { PitGhostWhale.Tick(map); }        // the ghost whale circles, and finds what it lost (PitGhostWhale.cs, round 1598)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ghost whale: " + e, 81237761); }
            try { PitCookiecutter.Tick(map); }        // cookiecutter marks (PitCookiecutter.cs, round 1281)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] cookiecutter marks: " + e, 81237058); }
            try { PitFallUp.Tick(map); }        // what falls up (PitFallUp.cs, round 1283)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] what falls up: " + e, 81224500); }
            try { PitKeelShelter.Tick(map); }        // under the keels (PitKeelShelter.cs, round 1285)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] under the keels: " + e, 81224502); }
            try { PitLostStatue.Tick(map); }        // a statue of one of the colony's own (PitLostStatue.cs, round 1262)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the statue of a lost diver: " + e, 81224485); }
            try { PitTidy.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sextons tidying: " + e, 81223987); }
            try { PitTricks.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] tricks of the deep: " + e, 81223988); }
            try { PitOrchard.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the egg orchard: " + e, 81223993); }
            try { PitUnderside.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the upside-down sea: " + e, 81223994); }
            try { PitChoir.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bone choir's concert: " + e, 81223995); }
            try { PitEye.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the open eye: " + e, 81223996); }
            try { PitKitchen.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned kitchen: " + e, 81224000); }
            try { PitSalt.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the salt cathedral: " + e, 81224003); }
            try { PitWishes.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the wishing floor: " + e, 81224010); }
            try { PitAquarium.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the upturned aquarium: " + e, 81224013); }
            try { PitLost.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lost property office: " + e, 81224020); }
            try { PitBath.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned bathhouse: " + e, 81224033); }
            try { PitStage.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned theatre: " + e, 81224042); }
            try { PitClock.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned clockworks: " + e, 81224053); }
            try { PitStars.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned observatory: " + e, 81224061); }
            try { PitNursery.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned nursery: " + e, 81224070); }
            try { PitPost.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sea's post office: " + e, 81224079); }
            try { PitFair.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned fairground: " + e, 81224089); }
            try { PitMenagerie.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned menagerie: " + e, 81224099); }
            try { PitStation.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned railway station: " + e, 81224113); }
            try { PitLighthouse.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned lighthouse: " + e, 81224119); }
            try { PitLido.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned lido: " + e, 81224126); }
            try { PitStore.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned department store: " + e, 81224133); }
            try { PitPlanetarium.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned planetarium: " + e, 81224144); }
            try { PitBallroom.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned ballroom: " + e, 81224153); }
            try { PitLaunderette.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned launderette: " + e, 81224157); }
            try { PitSchool.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned school: " + e, 81224162); }
            try { PitGreenhouse.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned greenhouse: " + e, 81224165); }
            try { PitCinema.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned cinema: " + e, 81224170); }
            try { PitToyshop.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned toyshop: " + e, 81224173); }
            PitNightShift.Tick(map);         // the places at night (PitNightShift.cs; catches its own)
            try { PitBakery.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned bakery: " + e, 81224176); }
            try { PitStudio.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned photographer's studio: " + e, 81224179); }
            try { PitHotel.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned grand hotel: " + e, 81224182); }
            try { PitRink.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned roller rink: " + e, 81224187); }
            try { PitParlour.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned ice-cream parlour: " + e, 81224190); }
            try { PitBarber.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned barber's shop: " + e, 81224194); }
            try { PitChemist.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned chemist's shop: " + e, 81224200); }
            try { PitTailor.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned tailor's shop: " + e, 81224203); }
            try { PitBandstand.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned bandstand: " + e, 81224209); }
            try { PitExchange.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned telephone exchange: " + e, 81224216); }
            try { PitPrinter.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned printing works: " + e, 81224222); }
            try { PitWaxworks.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned waxworks: " + e, 81224227); }
            try { PitFireStation.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned fire station: " + e, 81224233); }
            try { PitPawnshop.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned pawnshop: " + e, 81224242); }
            try { PitLanes.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned bowling alley: " + e, 81224249); }
            try { PitHospital.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned cottage hospital: " + e, 81224256); }
            try { PitWeather.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned weather station: " + e, 81224264); }
            try { PitTownHall.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned town hall: " + e, 81224270); }
            try { PitGarage.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned motor garage: " + e, 81224277); }
            try { PitBoatyard.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned boatyard: " + e, 81224284); }
            try { PitMill.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned watermill: " + e, 81224293); }
            try { PitPottery.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned pottery: " + e, 81224300); }
            try { PitSmithy.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned smithy: " + e, 81224309); }
            try { PitBrewery.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned brewery: " + e, 81224319); }
            try { PitDairy.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned dairy: " + e, 81224328); }
            try { PitRopewalk.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned ropewalk: " + e, 81224338); }
            try { PitApiary.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned apiary: " + e, 81224348); }
            try { PitCanal.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned canal lock: " + e, 81224358); }
            try { PitLoft.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned pigeon loft: " + e, 81224368); }
            try { PitAmbush.Tick(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's ambushers: " + e, 81223970); }
            try { DawnBattle(); }        // the sperm whale and the kraken at first light (round 1152)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the dawn battle: " + e, 81224406); }
            try { Rivals(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's rivals: " + e, 81223969); }
            try { PitLog l = PitLog.Get; if (l != null) l.Look(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit log: " + e, 81223968); }
            if (now % 2000 != 1137) return;
            try { Feed(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's carnivores: " + e, 81223954); }
            try { Scavenge(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's scavengers: " + e, 81223974); }
        }

        // The kind of fish a creature is ("Fish_Pit_X"); its race is "OS_FishRace_Fish_Pit_X", so f.def.defName never matched.
        public static string FishName(Thing t)
        {
            FishPawn fp = t as FishPawn;
            return fp != null && fp.Fish != null ? fp.Fish.defName : null;
        }

        static bool Wild(Pawn p)
        {
            return p != null && p.Spawned && !p.Dead && !p.Downed && p.Faction == null && !p.InMentalState;
        }

        // a word to the divers when night comes down on the layer, and when it lifts
        void Dusk()
        {
            if (CesspitLayers.DepthOf(map) < 1) return;
            int night = PitBiomes.NightNow() ? 1 : 0;
            if (wasNight >= 0 && night != wasNight && map.mapPawns.FreeColonistsSpawnedCount > 0)
                Messages.Message(night == 1
                    ? "Night on the layer: the water goes dark, the day's life slips away, and the night's is coming up. Some of it hunts."
                    : "Day again on the layer: the light comes back down, and the night's life goes wherever it goes.",
                    MessageTypeDefOf.NeutralEvent, false);
            wasNight = night;
        }

        // a hunter that sees a diver turns on them
        void Watch()
        {
            List<Pawn> ours = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p != null && !p.Dead && p.Faction == Faction.OfPlayer && p.RaceProps != null && p.RaceProps.Humanlike) ours.Add(p);
            }
            if (ours.Count == 0) return;
            // the pacemaker jelly (round 584): while it is on the layer, everything is calm, and nothing turns on a diver
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn pm = all[i] as FishPawn;
                if (pm != null && !pm.Dead && pm.Spawned && pm.Fish != null && pm.Fish.defName == "Fish_Pit_PacemakerJelly") return;
            }
            if (PitChoir.Hushed(map)) return;        // the bone choir is singing (round 599)
            if (PitBath.Order(map)) return;          // the bath matron keeps order (round 641)
            if (PitBallroom.Slow(map)) return;       // a slow number in the drowned ballroom (round 772)
            if (PitSchool.Detention(map)) return;    // detention in the drowned school (round 791)
            if (PitHospital.Visiting(map)) return;   // visiting hours in the drowned cottage hospital (round 985)
            if (PitWeather.Closed(map)) return;      // the drowned weather station after the last forecast (round 999)
            if (PitTownHall.Applause(map)) return;   // the ribbon is cut and the drowned town applauds (round 1003)
            if (PitTownHall.Closed(map)) return;     // the drowned town hall after the freedom of the town (round 1009)
            if (PitGarage.Closed(map)) return;       // the drowned motor garage after the last job (round 1019)
            if (PitBoatyard.Closed(map)) return;     // the drowned boatyard after the last launch (round 1029)
            if (PitMill.Closed(map)) return;         // the drowned watermill after the last sack (round 1039)
            if (PitPottery.Closed(map)) return;      // the drowned pottery after the last firing (round 1049)
            if (PitSmithy.Closed(map)) return;       // the drowned smithy after the last job (round 1059)
            if (PitBrewery.Closed(map)) return;      // the drowned brewery after the last cask (round 1069)
            if (PitDairy.Closed(map)) return;        // the drowned dairy after the last cheese (round 1079)
            if (PitRopewalk.Closed(map)) return;     // the drowned ropewalk after the last coil (round 1089)
            if (PitApiary.Closed(map)) return;       // the drowned apiary after the last jar (round 1099)
            if (PitLoft.Closed(map)) return;         // the drowned pigeon loft after every bird is home (round 1544)
            if (PitCanal.Closed(map)) return;        // the drowned canal lock after the last boat (round 1109)
            if (PitHospital.Closed(map)) return;     // the drowned cottage hospital after the last patient (round 989)
            if (PitLanes.Closed(map)) return;        // the drowned bowling alley after the last game (round 979)
            if (PitPawnshop.Closed(map)) return;     // the drowned pawnshop after the last pledge (round 969)
            if (PitFireStation.Closed(map)) return;  // the drowned fire station after the last rescue (round 959)
            if (PitWaxworks.Closed(map)) return;     // the drowned waxworks after the last figure (round 949)
            if (PitPrinter.Closed(map)) return;      // the drowned printing works after the last edition (round 939)
            if (PitExchange.Closed(map)) return;     // the drowned exchange after the last call (round 929)
            if (PitBandstand.Closed(map)) return;    // the drowned park after the last tune (round 919)
            if (PitBandstand.GatesShut(map)) return; // the drowned park after closing time (round 915)
            if (PitTailor.Closed(map)) return;       // the drowned tailor's shop after the last suit (round 909)
            if (PitChemist.Closed(map)) return;      // the drowned chemist's shop after the last prescription (round 899)
            if (PitBarber.Closed(map)) return;       // the drowned barber's shop after the last customer (round 889)
            if (PitParlour.Closed(map)) return;      // the drowned ice-cream parlour after the last flavour (round 879)
            if (PitRink.Closed(map)) return;         // the drowned roller rink after the last skate: lights down (round 869)
            if (PitHotel.CheckedOut(map)) return;    // the drowned hotel after check-out: closed for the season (round 859)
            if (PitStudio.PackedUp(map)) return;     // the drowned studio after the photographer: the lights are out (round 849)
            if (PitBakery.Shut(map)) return;        // the drowned bakery after the last loaf: the ovens are out (round 839)
            if (PitToyshop.Closed(map)) return;     // the drowned toyshop after closing time (round 829)
            if (PitCinema.TheEnd(map)) return;      // the drowned cinema after the end: the pictures are over (round 819)
            if (PitCinema.Interval(map)) return;     // the interval in the drowned cinema (round 812)
            if (PitGreenhouse.InBloom(map)) return;  // the greenhouse in bloom: the pruning is done (round 809)
            if (PitSchool.Holiday(map)) return;      // the school let out for good (round 799)
            if (PitSchool.Play(map)) return;         // the school play: everyone is the audience (round 798)
            bool night = PitBiomes.NightNow();
            var turned = new List<Pawn>();
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Fish == null) continue;
                float sight = PitCreatures.Sight(f.Fish.defName, night);
                if (sight > 0f && PitLighthouse.Fogged(map)) sight *= PitLighthouse.FogSight;      // fog on the drowned lighthouse (round 735)
                if (sight > 0f && PitGreenhouse.Pink(map)) sight *= PitGreenhouse.PinkSight;      // the orchid armadillo's pink light (round 803)
                if (sight > 0f && PitStudio.InTheFlash(f, map)) sight *= PitStudio.ShutterSight;  // the shutter owl in the afterglow of a flash (round 845)
                if (sight > 0f && PitRink.Dazzled(map)) sight *= PitRink.HokeySight;              // the spinning spots after the hokey-cokey (round 865)
                if (sight > 0f && PitWeather.StormComing(f, map)) sight *= PitWeather.FallSight;  // the glass is falling: the squall is still out at sea (round 992)
                if (sight <= 0f) continue;
                if (PitFlares.Keeps(f, map)) continue;
                if (PitBasilosaurus.Feeding(f)) continue;  // busy with what it took from the tar (round 1597)
                if (PitBait.Drawn(f, map)) continue;       // gone after a bait line (round 1194)     // a burning flare keeps the smaller hunters off (round 1189)
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn d = ours[j];
                    float seen = PitBakery.Floured(d, f, map) ? sight * PitBakery.FlourSight : sight;   // white footprints for the rolling pin rhinoceros (round 834)
                    if (PitParlour.Sprinkled(d, f, map)) seen *= PitParlour.SprinkleSight;                // speckled with sprinkles on the chequered tiles (round 872)
                    if (PitChemist.Tinted(d, f, map)) seen *= PitChemist.TintSight;                       // green as a pool of the carboys' light (round 894)
                    if (PitTailor.Tripled(d, map)) seen *= PitTailor.MirrorSight;                         // three of them, out of the fitting-room mirror (round 905)
                    seen *= PitExchange.Listening(d, f, map);                                             // the party-line serval hunts by ear (round 925)
                    if (PitPrinter.Inked(d, map)) seen *= PitPrinter.InkSight;                            // black with printer's ink in black water (round 932)
                    if (PitPrinter.Clanked(d, map)) seen *= PitPrinter.ClankSight;                        // lost in the clanking of the press gibbons (round 933)
                    seen *= PitPrinter.OnTheLine(d, f, map);                                              // the guillotine falcon hunts only in straight lines (round 936)
                    seen *= PitPrinter.FrontPage(d, f, map);                                              // the presses hold the front page for a downed diver (round 1541)
                    seen *= PitPawnshop.Priced(d, f, map);                                                // the broker skua prices what it hunts (round 962)
                    seen *= PitLanes.Shod(d, f, map);                                                     // quiet in hired shoes on the lanes (round 975)
                    seen *= PitHospital.Screened(d, f, map);                                              // screens drawn round a hurt diver at a ward bed (round 981)
                    seen *= PitWeather.InTheMist(d, f, map);                                              // in a cloud alpaca's sea-fret (round 994)
                    seen *= PitSiltCloud.Silted(d, f, map);                                               // in a cloud of kicked-up silt (round 1618)
                    seen *= PitGarage.Goggles(d, f, map);                                                 // a goggle tree frog flashes its eyes at the hunters, at night (round 1015)
                    seen *= PitPottery.Caked(d, f, map);                                                  // slip caked over its eyes by a slip archerfish (round 1043)
                    seen *= PitSmithy.Quenched(d, f, map);                                                // a diver quenched cold by a quench desman (round 1055)
                    seen *= PitSmithy.Shod(d, f, map);                                                    // a diver shod by a farrier rattlesnake, clanking (round 1056)
                    seen *= PitApiary.Smoked(d, f, map);                                                  // a diver wreathed in the chimney swifts' cloud (round 1092)
                    seen *= PitDiverLamp.Seen(d, night);                                                  // a lit lamp in the dark is seen from further (round 1193)
                    seen *= PitBlindMaw.Felt(d, f, map);                                                  // the blind maw feels for a diver's push, eyeless (round 1564)
                    seen *= PitBasilosaurus.Struggling(d, f, map);                                        // a diver stuck in tar is felt from further off (round 1597)
                    seen *= PitWishes.Still(d, f, map);                                                   // the penny shark hunts by the jingle of pockets (round 1307)
                    seen *= PitFair.Owed(d, f);                                                           // the barker cormorant comes for winnings (round 1343)
                    seen *= PitStage.Painted(d, f);                                                       // the understudy knows its own colours (round 1353)
                    if (seen <= 0f) continue;
                    if (!d.Position.InHorDistOf(f.Position, seen) || !GenSight.LineOfSight(f.Position, d.Position, map)) continue;
                    if (night && PitGlow.Unseen(d, f, map)) continue;      // the light-eater's eyes (round 617)
                    if (PitAquarium.Refuge(d, f, map)) continue;            // behind the aquarium's glass (round 626)
                    if (PitKeelShelter.Under(d, f, map)) continue;          // under a keel in the upside-down sea (round 1285)
                    if (PitToothNecklace.Warded(d, f, map)) continue;       // the prowler's teeth worn on the reef (round 1192)
                    if (PitStation.Ticketed(d, f, map)) continue;           // a platform ticket for the guard swordfish (round 721)
                    if (PitLighthouse.TrueLight(d, f, map)) continue;       // the wrecker's false light (round 733)
                    if (PitLido.Guarded(d, f, map)) continue;               // the lifeguard, and the lifeguard's whistle (round 741)
                    if (PitStore.AmongCoats(d, f, map)) continue;           // standing still among the fur coats (round 753)
                    if (PitStore.Staff(d, f, map)) continue;                // the floorwalker's badge (round 755)
                    if (PitStore.InTheLift(d, f, map)) continue;            // shut in the stuck lift's bell, between floors (round 1591)
                    if (PitPlanetarium.Moonlit(f, map)) continue;           // the crater puffer is the moon (round 764)
                    if (PitBallroom.Partnered(d, f, map)) continue;         // the cutting-in frigatebird has danced with them (round 771)
                    if (PitBallroom.Masked(d, f, map)) continue;            // a masquerade mask: not known the first time (round 773)
                    if (PitSchool.SeenAcross(d, f, map)) continue;          // the lollipop elephant sees them across (round 793)
                    if (PitSchool.Pupil(f, map)) continue;                  // a hunter that learned its lesson in detention (round 795)
                    if (PitSchool.Interviewing(f, map)) continue;           // the headmaster at parents' evening (round 796)
                    if (PitSchool.Cave(d, f, map)) continue;                // a prefect caddisfly keeps cave for a diver (round 1572)
                    if (PitGreenhouse.ByTheShed(d, map)) continue;          // the lamp in the gardener's shed (round 801)
                    if (PitGreenhouse.Pruned(d, f, map)) continue;          // the thorn shrike prunes a diver once, and lets them be (round 1573)
                    if (PitCinema.Seated(d, map)) continue;                 // shown to a seat by the usherette (round 811)
                    if (PitCinema.InTheirSeat(d, f, map)) continue;         // the late show tarpon lets the seated watch (round 814)
                    if (PitToyshop.Cracking(f, map)) continue;              // the nutcracker hyena is busy with a nut (round 825)
                    if (PitToyshop.Escorted(d, map)) continue;              // an escort of tin soldier ants (round 826)
                    if (PitBakery.Lifted(d, map)) continue;                 // lifted out of reach by a dough camel (round 837)
                    if (PitBakery.Rolling(f, map)) continue;                // the rolling pin rhinoceros is busy rolling out bread (round 1576)
                    if (PitStudio.InNegative(d, f, map)) continue;          // a negative of themselves, a gap in the dark (round 847)
                    if (PitHotel.NotDisturbed(d, f, map)) continue;         // a do-not-disturb sign from the chambermaid (round 852)
                    if (PitHotel.Spun(f, map)) continue;                    // sent round the revolving door by the doorman (round 855)
                    if (PitRink.Outskated(d, f, map)) continue;             // outskated by a diver in skates (round 862)
                    if (PitRink.WrongWayRound(d, f, map)) continue;         // going the wrong way round the rink (round 867)
                    if (PitParlour.ConedOff(d, f, map)) continue;           // the knickerbocker badger took a cone instead (round 875)
                    if (PitParlour.Floating(d, map)) continue;              // floating on the fizz of a float (round 878)
                    if (PitBarber.Slippery(d, f, map)) continue;            // too slippery with lather to catch hold of (round 883)
                    if (PitChemist.Blunted(f, map)) continue;               // its teeth ground down by a pestle kiwi (round 892)
                    if (PitTailor.Chalked(d, map)) continue;                // inside a chalk platypus's line (round 901)
                    if (PitTailor.Thimbled(d, f, map)) continue;            // a needle cannot get through a thimble (round 907)
                    if (PitExchange.OnHold(f, map)) continue;               // holding the line for a dial kinkajou (round 922)
                    if (PitExchange.Engaged(d, map)) continue;              // the diver's line is engaged (round 927)
                    if (PitWaxworks.Still(d, f, map)) continue;             // taken for a wax figure (round 941)
                    if (PitWaxworks.Candlelit(d, f, map)) continue;         // the curtain devil will not come near a wick candlefish's glow (round 943)
                    if (PitFireStation.UpTheLadder(d, map)) continue;       // up an engine's ladder, out of reach (round 955)
                    if (PitPawnshop.AfterHours(f, map)) continue;           // the broker skua waits at the counter after the night bell (round 1538)
                    if (PitHospital.LooksIn(d, map)) continue;              // a patient in a bed, and the night sister about (round 982)
                    if (PitHospital.OffDuty(f, map)) continue;              // the night sister is off duty, and the divers know the hour (round 984)
                    if (PitWeather.RainedOff(f, map)) continue;             // lost the scent in a cloud alpaca's shower (round 1539)
                    if (PitTownHall.Approved(d, f, map)) continue;          // stamped APPROVED: the mayor mandrill respects the town's own stamp (round 1002)
                    if (PitBoatyard.SealedBehind(d, f, map)) continue;      // caulking termites have caulked the way behind them, against hunters further off (round 1027)
                    if (PitMill.InTheChaff(f, map)) continue;               // a chaff quelea flock went up round it and it lost them (round 1031)
                    if (PitSmithy.Lucky(d, f, map)) continue;               // a horseshoe gecko's luck, used up the first time it is needed (round 1051)
                    if (f.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, true, transitionSilently: true))
                    {
                        turned.Add(f);
                        try                                                         // heard (round 1200, PitHuntAudio.py)
                        {
                            SoundDef heard = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Pit_HunterTurns");
                            if (heard != null) heard.PlayOneShot(new TargetInfo(f.Position, map));
                        }
                        catch { }
                        try { PitWaxworks.EyesTurn(d, f, map); }            // the wax figures' glass eyes turn to look at it (round 946)
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] the glass eyes: " + e, 81224231); }
                        try { PitFireStation.BellGoes(d, f, map); }         // the alarm terror bird sets the bell going (round 952)
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] the alarm bell: " + e, 81224235); }
                        string ambush = null;
                        try { ambush = PitAmbush.Strike(f, d); }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] an ambush: " + e, 81223971); }
                        if (ambush != null) { Messages.Message(ambush, new LookTargets(f), MessageTypeDefOf.ThreatBig, false); break; }
                        int pack = Array.IndexOf(Packs, f.Fish.defName) >= 0 ? Pack(f, all) : 0;
                        Messages.Message("The " + f.LabelNoCount + " has seen " + d.LabelShort + ", and it is coming"
                            + (pack == 1 ? ", and the other of its pair with it." : pack > 1 ? ", and the rest of its pack with it (" + pack + " more)." : "."), new LookTargets(f), MessageTypeDefOf.ThreatBig, false);
                    }
                    break;
                }
            }
        }

        // ---------------------------------------------------------------- packs
        public static readonly string[] Packs = { "Fish_Pit_AuroraOrca", "Fish_Pit_ReefProwler", "Fish_Pit_HumboldtSquid", "Fish_Pit_WhiteCell",     // white cells: the heart defending itself (round 586)
            "Fish_Pit_IronclawScorpion" };     // round 1142: the ironclaws go in pairs, and when one turns its mate turns with it
        public const float PackRange = 30f;

        static int Pack(FishPawn first, IReadOnlyList<Pawn> all)
        {
            int n = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn o = all[i] as FishPawn;
                if (o == first || !Wild(o) || o.Fish != first.Fish || !o.Position.InHorDistOf(first.Position, PackRange)) continue;
                if (o.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, true, transitionSilently: true)) n++;
            }
            return n;
        }

        // THE PACK AVENGES (round 1142): a pack hunter killed by a diver, the others of its kind within PackRange that are
        // not already hunting turn on the layer's divers (from FishPawn.Kill). ErrorOnce 81224397.
        public static void Avenge(FishPawn f, DamageInfo? d)
        {
            if (f == null || !f.Spawned || f.Fish == null || f.Faction != null || Array.IndexOf(Packs, f.Fish.defName) < 0) return;
            Pawn by = d.HasValue ? d.Value.Instigator as Pawn : null;
            if (by == null || by.Faction != Faction.OfPlayer || CesspitLayers.DepthOf(f.Map) < 1) return;
            IReadOnlyList<Pawn> all = f.Map.mapPawns.AllPawnsSpawned;
            int n = 0;
            FishPawn first = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn o = all[i] as FishPawn;
                if (o == f || !Wild(o) || o.Fish != f.Fish || !o.Position.InHorDistOf(f.Position, PackRange)) continue;
                if (o.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, true, transitionSilently: true))
                { n++; if (first == null) first = o; }
            }
            if (n == 0) return;
            Messages.Message(by.LabelShort + " has killed " + Find.ActiveLanguageWorker.WithIndefiniteArticle(f.def.label) + ", and "
                + (n == 1 ? "the other of its pair is coming for the divers." : "the rest of its pack are coming for the divers (" + n + ")."),
                new LookTargets(first), MessageTypeDefOf.ThreatBig, false);
        }

        // ---------------------------------------------------------------- rivals
        public static readonly string[][] RivalPairs =
        {
            new[] { "Fish_Pit_SpermWhale", "Fish_Pit_Kraken" },
            new[] { "Fish_Pit_SpermWhale", "Fish_Pit_ColossalSquid" },
            new[] { "Fish_Pit_Kraken", "Fish_Pit_ColossalSquid" },
            new[] { "Fish_Pit_Megalodon", "Fish_Pit_MourningWhale" },
            new[] { "Fish_Pit_Mosasaur", "Fish_Pit_Xiphactinus" },
            new[] { "Fish_Pit_AuroraOrca", "Fish_Pit_AuroraLongneck" },
            new[] { "Fish_Pit_Liopleurodon", "Fish_Pit_Ichthyosaur" },     // round 565: the amber trench at night
        };
        public const float RivalSight = 14f;
        HashSet<int> fighting = new HashSet<int>();

        static bool Rival(string a, string b)
        {
            for (int i = 0; i < RivalPairs.Length; i++)
                if ((RivalPairs[i][0] == a && RivalPairs[i][1] == b) || (RivalPairs[i][0] == b && RivalPairs[i][1] == a)) return true;
            return false;
        }

        void Rivals()
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            var giants = new List<FishPawn>();
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Fish == null) continue;
                for (int k = 0; k < RivalPairs.Length; k++)
                    if (RivalPairs[k][0] == f.Fish.defName || RivalPairs[k][1] == f.Fish.defName) { giants.Add(f); break; }
            }
            if (giants.Count < 2) return;
            for (int i = 0; i < giants.Count; i++)
            {
                FishPawn a = giants[i];
                if (fighting.Contains(a.thingIDNumber) && a.CurJob != null && a.CurJob.def == JobDefOf.AttackMelee) continue;
                for (int j = 0; j < giants.Count; j++)
                {
                    FishPawn b = giants[j];
                    if (a == b || !Rival(a.Fish.defName, b.Fish.defName)) continue;
                    if (!a.Position.InHorDistOf(b.Position, RivalSight) || !GenSight.LineOfSight(a.Position, b.Position, map)) continue;
                    Fight(a, b);
                    Fight(b, a);
                    bool news = !fighting.Contains(a.thingIDNumber) && !fighting.Contains(b.thingIDNumber);
                    fighting.Add(a.thingIDNumber); fighting.Add(b.thingIDNumber);
                    if (news) PitThoughts.Near(map, a.Position, PitThoughts.FightRange, "OS_PitThought_GiantsFight");
                    if (news && map.mapPawns.FreeColonistsSpawnedCount > 0)
                        Messages.Message("The " + a.LabelNoCount + " and the " + b.LabelNoCount + " have found each other. Only one of them will leave.",
                            new LookTargets(a), MessageTypeDefOf.NeutralEvent, false);
                    break;
                }
            }
        }

        // THE DAWN BATTLE (round 1152). In the kraken's garden, in the two hours after dawn, when the day's sperm whale comes
        // down and the night's kraken has not yet gone, if both are on the layer (wild, awake) they go for each other from
        // wherever they are, sight or no sight, once each dawn, with a message: a battle a diver can watch from a distance,
        // and pick over afterwards. The fight itself is the rivals' (Fight; Rivals carries it on once they are in sight).
        int dawnFought = -1;
        void DawnBattle()
        {
            if (!PitBiomes.ChangingNow() || PitBiomes.NightNow()) return;
            int day = GenDate.DaysPassed;
            if (dawnFought == day) return;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != "Kraken") return;
            FishPawn whale = null, kraken = null;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Fish == null) continue;
                if (whale == null && f.Fish.defName == "Fish_Pit_SpermWhale") whale = f;
                else if (kraken == null && f.Fish.defName == "Fish_Pit_Kraken") kraken = f;
            }
            if (whale == null || kraken == null) return;
            dawnFought = day;
            Fight(whale, kraken);
            Fight(kraken, whale);
            fighting.Add(whale.thingIDNumber); fighting.Add(kraken.thingIDNumber);
            PitThoughts.Near(map, kraken.Position, PitThoughts.FightRange, "OS_PitThought_GiantsFight");
            if (map.mapPawns.FreeColonistsSpawnedCount > 0)
                Messages.Message("First light in the kraken's garden: the sperm whale has come down out of the grey, and the kraken has not yet gone. They have found each other. Stay well back; whatever is left will be worth picking over.",
                    new LookTargets(whale), MessageTypeDefOf.NeutralEvent, false);
        }

        static void Fight(FishPawn a, FishPawn b)
        {
            if (a.CurJob != null && a.CurJob.def == JobDefOf.AttackMelee && a.CurJob.targetA.Thing == b) return;
            Job j = JobMaker.MakeJob(JobDefOf.AttackMelee, b);
            j.killIncappedTarget = true;
            j.expiryInterval = 6000;
            a.jobs.StartJob(j, JobCondition.InterruptForced);
        }

        // a predator goes after something smaller
        // ---------------------------------------------------------------- diets (round 564)
        // What some creatures eat and nothing else: they go after it whether they are predators or not, and leave the
        // rest alone. Index 0 is what divers see over it while it does.
        public static readonly Dictionary<string, string[]> Diets = new Dictionary<string, string[]>
        {
            { "Fish_Pit_Leatherback", new[] { "eating jellies", "Fish_Pit_LanternJelly", "Fish_Pit_LionsMane", "Fish_Pit_BoxJelly", "Fish_Pit_ManOWar" } },
            { "Fish_Pit_Mola", new[] { "eating jellies", "Fish_Pit_LanternJelly", "Fish_Pit_LionsMane", "Fish_Pit_BoxJelly", "Fish_Pit_ManOWar" } },
            { "Fish_Pit_AuroraOrca", new[] { "hunting belugas", "Fish_Pit_Beluga" } },
            { "Fish_Pit_SeaOtter", new[] { "cracking shells", "Fish_Pit_Cowrie", "Fish_Pit_Nautilus" } },     // the pearl starfish is an oystercatcher since redesign 64; the cowrie takes its place
            { "Fish_Pit_SpermWhale", new[] { "hunting squid", "Fish_Pit_Krakenling", "Fish_Pit_HumboldtSquid" } },     // the cloak squid is a bat since redesign 59, the glass squid a springhare since 65 (a glass springer blenny since redraw 583); the humboldt squid takes its place
            { "Fish_Pit_ShelfMoray", new[] { "hunting", "Fish_Pit_PageLouse", "Fish_Pit_Quillfish" } },     // a book scorpion since redesign 73, after the page sea slaters
            { "Fish_Pit_SixgillShark", new[] { "hunting", "Fish_Pit_FrostHake", "Fish_Pit_Lumenfish", "Fish_Pit_GhostSole" } },
        };

        // ---------------------------------------------------------------- scavengers (round 564)
        // A big creature's fresh carcass draws these from across the layer: they come and pick it over.
        public static readonly string[] Scavengers = { "Fish_Pit_SleeperShark", "Fish_Pit_GraveHag", "Fish_Pit_SpiderCrab", "Fish_Pit_BoneWorm", "Fish_Pit_WreckConger", "Fish_Pit_EmberIsopod", "Fish_Pit_Rattail" };
        public const float ScavengeRange = 50f, BigCarcass = 1.5f;
        public const int FreshTicks = 30000;    // half a day
        readonly HashSet<int> told = new HashSet<int>();

        void Scavenge()
        {
            List<Thing> corpses = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            if (corpses == null || corpses.Count == 0) return;
            Corpse big = null;
            for (int i = 0; i < corpses.Count; i++)
            {
                Corpse c = corpses[i] as Corpse;
                if (c == null || !c.Spawned || c.InnerPawn == null || c.Age > FreshTicks) continue;
                if (!(c.InnerPawn is FishPawn) || c.InnerPawn.BodySize < BigCarcass) continue;
                if (big == null || c.InnerPawn.BodySize > big.InnerPawn.BodySize) big = c;
            }
            if (big == null) return;
            Thing bait = Bait(big);          // BAITED AWAY (round 1274): a smaller fish left out nearby draws them off it
            IntVec3 goal = bait != null ? bait.Position : big.Position;
            int came = 0, eating = 0;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Fish == null || Array.IndexOf(Scavengers, f.Fish.defName) < 0) continue;
                if (bait != null && f.Position.InHorDistOf(goal, 2.5f)) { eating++; continue; }
                if (!f.Position.InHorDistOf(goal, ScavengeRange) || (bait == null && f.Position.InHorDistOf(big.Position, 3f))) continue;
                if (f.CurJob != null && f.CurJob.def == JobDefOf.Goto && f.CurJob.targetA.Cell.InHorDistOf(goal, 3f)) continue;
                IntVec3 to;
                if (!CellFinder.TryFindRandomReachableNearbyCell(goal, map, bait != null ? 1 : 2, TraverseParms.For(f), null, null, out to)) continue;
                Job j = JobMaker.MakeJob(JobDefOf.Goto, to);
                j.locomotionUrgency = LocomotionUrgency.Jog;
                f.jobs.StartJob(j, JobCondition.InterruptForced);
                came++;
            }
            if (bait != null)
            {
                Baited(big, bait, came, eating);
                return;
            }
            if (came > 0) PitSmallFall.Watch(big);        // a whale fall in small, if it is left lying (round 1273)
            if (came == 0 || told.Contains(big.thingIDNumber)) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
                if (ours[i].Position.InHorDistOf(big.Position, 25f))
                {
                    told.Add(big.thingIDNumber);
                    Messages.Message("Things are coming out of the dark to the " + big.InnerPawn.LabelNoCount + "'s carcass: the scavengers have smelled it.",
                        new LookTargets(big), MessageTypeDefOf.NeutralEvent, false);
                    break;
                }
        }

        // BAITED AWAY (round 1274). A smaller fish left out between BaitNear and BaitFar cells from the carcass (a raw
        // fish, or a smaller creature's carcass) is what the scavengers go for instead, so a diver can butcher
        // the big one in peace. Each scavenger at the bait eats one of the stack each time they are called (every 2000
        // ticks): a bigger stack holds them longer. Gone, they come back to the carcass.
        public const float BaitNear = 5f, BaitFar = 20f;
        readonly HashSet<int> baitTold = new HashSet<int>();

        Thing Bait(Corpse big)
        {
            List<Thing> food = map.listerThings.ThingsInGroup(ThingRequestGroup.FoodSourceNotPlantOrTree);
            Thing best = null;
            float bestD = float.MaxValue;
            for (int i = 0; i < food.Count; i++)
            {
                Thing t = food[i];
                if (t == null || t == big || !t.Spawned || t.ParentHolder is Pawn_CarryTracker) continue;
                float dist = t.Position.DistanceTo(big.Position);
                if (dist < BaitNear || dist > BaitFar || dist >= bestD) continue;
                Corpse c = t as Corpse;
                bool fish = c != null ? c.InnerPawn is FishPawn && c.InnerPawn.BodySize < big.InnerPawn.BodySize
                    : FishTiers.Of(t.def) >= 0;
                if (!fish) continue;
                best = t; bestD = dist;
            }
            return best;
        }

        void Baited(Corpse big, Thing bait, int came, int eating)
        {
            if (eating > 0)
            {
                if (bait is Corpse || bait.stackCount <= eating) bait.Destroy();
                else bait.SplitOff(eating).Destroy();
            }
            if ((came == 0 && eating == 0) || baitTold.Contains(big.thingIDNumber)) return;
            baitTold.Add(big.thingIDNumber);
            told.Add(big.thingIDNumber);
            if (map.mapPawns.FreeColonistsSpawnedCount > 0)
                Messages.Message("The scavengers have turned from the " + big.InnerPawn.LabelNoCount + "'s carcass to the " + bait.LabelNoCount + " left out for them. It will not hold them for long.",
                    new LookTargets(bait), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- escorts (round 575)
        // The remora and the pilotfish keep close to the nearest big creature on the layer (body size 2.5 or more,
        // within 25 cells): sharks, whales, the leviathan, whatever is passing.
        public static readonly string[] Escorts = { "Fish_Pit_Remora", "Fish_Pit_Pilotfish" };
        public const float EscortRange = 25f, BigHost = 2.5f;

        void Escort()
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            List<FishPawn> hosts = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Fish == null || Array.IndexOf(Escorts, f.Fish.defName) < 0) continue;
                if (f.CurJob != null && f.CurJob.def == JobDefOf.FollowClose) continue;
                if (hosts == null)
                {
                    hosts = new List<FishPawn>();
                    for (int k = 0; k < all.Count; k++)
                    {
                        FishPawn h = all[k] as FishPawn;
                        if (h != null && !h.Dead && h.Spawned && h.Faction == null && h.BodySize >= BigHost) hosts.Add(h);
                    }
                }
                FishPawn best = null;
                float bestDist = EscortRange * EscortRange;
                for (int k = 0; k < hosts.Count; k++)
                {
                    float dist = (hosts[k].Position - f.Position).LengthHorizontalSquared;
                    if (dist < bestDist) { best = hosts[k]; bestDist = dist; }
                }
                if (best == null) continue;
                Job j = JobMaker.MakeJob(JobDefOf.FollowClose, best);
                j.followRadius = 3f;
                j.expiryInterval = 1200;
                j.checkOverrideOnExpire = true;
                f.jobs.StartJob(j, JobCondition.InterruptForced);
            }
        }

        static string[] DietOf(FishPawn f)
        {
            string[] d;
            return f != null && f.Fish != null && Diets.TryGetValue(f.Fish.defName, out d) ? d : null;
        }

        void Feed()
        {
            JobDef hunt = DefDatabase<JobDef>.GetNamedSilentFail("PredatorHunt");
            if (hunt == null) return;
            var hunters = new List<FishPawn>();
            var prey = new List<FishPawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f)) continue;
                prey.Add(f);
                if ((f.RaceProps.predator || DietOf(f) != null) && (f.CurJob == null || f.CurJob.def != hunt)) hunters.Add(f);
            }
            if (hunters.Count == 0) return;
            FishPawn h = hunters.RandomElement();
            string[] diet = DietOf(h);
            float most = Mathf.Max(h.RaceProps.maxPreyBodySize, h.BodySize * 0.9f);
            FishPawn best = null;
            float bestDist = diet != null ? 625f : 196f;     // a creature after its own food looks further for it
            for (int i = 0; i < prey.Count; i++)
            {
                FishPawn q = prey[i];
                if (q == h || q.def == h.def) continue;
                if (diet != null) { if (q.Fish == null || Array.IndexOf(diet, q.Fish.defName, 1) < 0) continue; }
                if (PitLightsOut.Dark(q)) continue;         // round 1554: a lumenfish with its lights out cannot be found
                else if (q.BodySize > most) continue;
                float dist = (q.Position - h.Position).LengthHorizontalSquared;
                if (dist >= bestDist || !h.CanReach(q, PathEndMode.Touch, Danger.Deadly)) continue;
                best = q; bestDist = dist;
            }
            if (best == null) return;
            Job j = JobMaker.MakeJob(hunt, best);
            j.killIncappedTarget = true;
            h.jobs.StartJob(j, JobCondition.InterruptForced);
            IReadOnlyList<Pawn> seen = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < seen.Count; i++)
                if (seen[i].Position.InHorDistOf(h.Position, 20f))
                {
                    MoteMaker.ThrowText(h.DrawPos, map, diet != null ? diet[0] : "hunting", new Color(1f, 0.55f, 0.45f), 3f);
                    break;
                }
        }
    }
}
