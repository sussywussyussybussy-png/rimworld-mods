// WHAT A LAYER REMEMBERS (round 594): the little states of the cesspit's habits, kept with the layer's map and saved
// with it, so a load does not reset them (they were static dictionaries before). A layer is made afresh on every
// dive, so what is here lasts one dive: the tooth hermits a diver has been beside and the clockwork snails' countdowns
// (PitTricks), how long each diver has looked at the mosaics (PitTricks), the sextons' heap (PitTidy), the edge the
// snow crabs march to tonight (PitMarch), whether the triggerfish have been explained (PitScars), and the egg orchard's
// hatchlings, how long each has been about and how many have grown up (PitOrchard, round 595); and on the upside-down sea, how long
// each diver has gazed with the moon-gazers and whether the falling bubbles have been explained (PitUnderside, 597);
// which egg trees have dropped their eggs (PitOrchard, 598); and the bone choir's
// concerts, and who has heard one (PitChoir, 599). C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class PitMapMemory : MapComponent
    {
        public List<int> tried = new List<int>();                          // tooth hermits a diver has been beside (thing ids)
        public Dictionary<int, int> ticking = new Dictionary<int, int>();   // clockwork snails: first seen tick, or -1 when stopped
        public Dictionary<int, int> looked = new Dictionary<int, int>();    // divers: steps spent by the mosaics, or -1 when inspired
        public IntVec3 heap = IntVec3.Invalid;                              // the sextons' heap
        public bool toldTidy, warnedTrigger;
        public IntVec3 marchTo = IntVec3.Invalid;                           // the snow crabs' edge tonight
        public int marchNight = -1;
        public int marchTold = -1;                                          // round 1656: the night the march was last told of
        public Dictionary<int, int> hatched = new Dictionary<int, int>();   // the egg orchard's hatchlings: first seen tick (round 595)
        public Dictionary<int, int> gazed = new Dictionary<int, int>();     // the upside-down sea: steps by the moon-gazers, or -1 (round 597)
        public bool toldBubbles;
        public List<int> nested = new List<int>();                          // the upside-down sea: divers given a bubble nest by the evening gourami (round 1590)
        public List<int> picked = new List<int>();                          // egg trees that have dropped their ripe eggs (round 598)
        public List<int> wardensDead = new List<int>();                     // egg wardens whose deaths have been seen to (PitEggWarden, round 1279)
        public List<int> unguarded = new List<int>();                       // egg trees left unguarded by a dead warden, till morning (round 1279)
        public int stripAfter;                                              // and not stripped before this tick (round 1279)
        public bool toldEggs, toldHatch;
        public Dictionary<int, int> brooding = new Dictionary<int, int>();  // brood oviraptors sitting on pit eggs: oviraptor -> eggs (round 1511)
        public bool toldBrood;
        public int concertUntil = -1, nextConcert;                          // the bone choir's concerts (round 599)
        public List<int> inspired = new List<int>();                        // divers who have heard one this dive
        public int lostNote = -1, lostNoteHum;                              // round 1555: the chorister that has lost its note, and how long it has been hummed to
        public bool lostNotePicked, lostNoteTold, lostNoteFound;            // round 1555: chosen (or not) this dive, seen, given back
        public Dictionary<int, int> mirrorGaze = new Dictionary<int, int>(); // round 1556: divers looking into the mirror floor -> since when
        public List<int> mirrorLooked = new List<int>();                    // round 1556: divers who have looked themselves in the eye, this dive
        public bool shelved;                                                // the drowned kitchen's dressers are up (round 607)
        public int fedDay = -1;                                             // the upturned aquarium's feeding time (round 623)
        public bool toldTank;
        public int stokerNight = -1, hotUntil;                            // the stoker (round 646)
        public int knocks, baked;                                          // the boiler room (round 645)
        public bool toldStage, toldGhostLight;                             // the drowned theatre (round 650)
        public List<int> understudyKnew = new List<int>();                // round 1353: greasepainted divers the understudy has known this dive
        public List<int> trayed = new List<int>();                         // round 1356: divers who sold dishes from a tray at the interval this dive
        public bool understudyWentOn;                                      // round 1355: the understudy took over a show this dive
        public bool guestsCame;                                            // round 1350: the play's own audience came this dive
        public bool understudyStepped;                                     // round 1349: the understudy stood aside for a colonist's ghost this dive
        public int understudyWatched, understudyApplauded = -1;           // the understudy's big night (round 653)
        public List<int> bowed = new List<int>();
        public List<int> ovation = new List<int>();                        // round 1348: divers who got a standing ovation this dive
        public List<int> encored = new List<int>();                        // round 1348: divers who gave an encore this dive
        public List<int> programmed = new List<int>();                    // divers handed a programme by an usherfish (round 655)
        public bool toldProgramme;
        public int bellDay = -1;                                           // round 1347: the interval bell rang today
        public int intervalDay = -1;                                       // the interval at noon (round 656)
        public List<int> iced = new List<int>();
        public List<int> ghosted = new List<int>();                       // divers who saw the ghosts at night (round 659)
        public List<int> footlit = new List<int>();                       // round 1594: divers lit from below by the footlight fireflies this dive
        public Dictionary<int, int> footLooks = new Dictionary<int, int>(); // round 1594: diver -> looks in the footlights so far
        public bool toldGhosts;                          // divers who have performed this dive
        public Dictionary<int, int> onStage = new Dictionary<int, int>();  // diver -> looks spent on the stage so far
        public int wound, strikes, cuckooHour = -1, unwound, unwinds;                        // the drowned clockworks (round 660)
        public bool toldWinding, grandfatherGave;
        public int eveningUntil;                                          // the evening again, wound back past dusk (round 1603)
        public Dictionary<int, int> swung = new Dictionary<int, int>();      // diver -> looks under a pendulum sea lily (round 665)
        public List<int> mesmerised = new List<int>();
        public Dictionary<int, int> gazing = new Dictionary<int, int>();     // the drowned observatory (round 670): diver -> looks at a telescope
        public List<int> charting = new List<int>();
        public bool toldStars, toldAstronomer, toldEclipse, cometWished, toldLens, rayCopied;
        public Dictionary<int, int> rocking = new Dictionary<int, int>();   // the drowned nursery (round 680): diver -> looks at a cradle
        public List<int> rocked = new List<int>();                          // cradles rocked this dive
        public bool toldNursery, blanketTaken, toldNursemaid, toldShy, toldMobile;
        public List<int> tuneHeard = new List<int>();                       // round 1509: divers who have picked up the lullaby pipefish's tune, this dive
        public bool toldTune;
        public List<int> rattledFor = new List<int>();                      // round 1582: divers a rattle boxfish has rattled at, this dive
        public bool toldRattle;
        public Dictionary<int, int> sorting = new Dictionary<int, int>();   // the sea's post office (round 690): diver -> looks at the pigeonholes
        public List<int> sortedHoles = new List<int>();                     // pigeonhole racks a letter has been taken from this dive
        public bool toldPost, postedHere;
        public List<int> postmasterGave = new List<int>();                   // divers the postmaster has handed a letter from home (round 692)
        public Dictionary<int, int> inkFollow = new Dictionary<int, int>();  // round 696: diver -> looks following an inkwell fanworm
        public List<int> fortuned = new List<int>();
        public Dictionary<int, int> musselNear = new Dictionary<int, int>();  // round 1575: diver -> looks standing over an envelope mussel
        public List<int> musselOpened = new List<int>();                     // divers an envelope mussel has opened for, and the mussels opened, this dive
        public bool sceneryBought;                              // round 1398: the drowned company bought a board for scenery this dive
        public bool wheelShown;                                 // round 1395: the big wheel's view has pointed out the rare visitor this dive
        public bool shutIn;                                     // round 1394: the escapologist has shut a diver in a cage this dive
        public bool jumboHome;                                  // round 1393: old jumbo has gone into the biggest cage this dive
        public bool conjoined;                                  // round 1390: the orrery brittle stars' conjunction has come this dive
        public bool lookedBelow;                                // round 1388: someone has seen the layer below down a telescope
        public bool sawHome;                                    // round 1386: the astronomer showed a diver the colony from below
        public bool blazed; public int blazeUntil;              // round 1383: the observatory's floor blazed after an eclipse sea lion died
        public bool faceStood;                                  // round 1402: the look-back pillar has risen in the salt this dive
        public bool bottleBobbed;                               // round 1407: the hot spring's bottles have come up in a bathhouse pool this dive
        public bool pedlarCame;                                 // round 1379: the token pedlar has been to the bathhouse this dive
        public bool sweptMenagerie;                             // round 1374: jumbo's broom swept the drowned menagerie's floor this dive
        public bool toldCancelled;                              // round 1363: a franking paddlefish has cancelled a diver's stamp, told
        public bool deadDoorPlaced, deadOpened, toldDeadDoor;   // the dead-letter office's door, this dive (round 1336)
        public Dictionary<int, int> deadNear = new Dictionary<int, int>();
        public bool scalesPlaced;                            // the post office's parcel scales stood on the counter, this dive (round 1335)
        public Dictionary<int, int> scalesNear = new Dictionary<int, int>();
        public List<int> posted = new List<int>();           // divers who have posted a parcel home, this dive
        public List<int> readHand = new List<int>();         // divers who have read the sea's handwriting, this dive (round 1332)
        public Dictionary<int, int> riding = new Dictionary<int, int>();    // the drowned fairground (round 700): diver -> looks on a carousel horse
        public List<int> ridden = new List<int>();                          // carousel horses ridden this dive
        public bool toldFair, toldCalliope, toldFairWinter;        // toldFairWinter: closed for winter, said this dive (round 1342)
        public int tunes;
        public Dictionary<int, int> ghostFollow = new Dictionary<int, int>();   // round 705: diver -> looks following a ghost-train olm
        public List<int> ghostRode = new List<int>(), jumped = new List<int>(), mirrored = new List<int>();
        public List<int> bumpedBack = new List<int>();                           // round 1346: divers who bumped a dodgem back this dive
        public List<int> bumped = new List<int>();                               // round 707: divers bumped by a dodgem porcupinefish this dive                                                   // round 703: the calliope whale's tunes played this dive
        public Dictionary<int, int> throwing = new Dictionary<int, int>();  // round 701: diver -> rings thrown at a hoopla penguin
        public List<int> hooplaWon = new List<int>();                       // divers who have won a goldfish this dive
        public List<int> strongman = new List<int>();                       // round 1507: divers who have had a go at the strongman's bell this dive
        public List<int> shied = new List<int>();                           // round 1569: divers who have had a go at the coconut shy this dive
        public Dictionary<int, int> unlocking = new Dictionary<int, int>(); // the drowned menagerie (round 710): diver -> looks at a cage's lock
        public List<int> opened = new List<int>();                          // cages opened this dive
        public bool toldMenagerie, toldJumbo;
        public bool encore;                                                     // round 1425: the parade drum has called everything back for one more go round this dive
        public bool jumboLay;                                                   // round 1424: old jumbo has lain down by his resting favourite this dive
        public bool stoopTold, stoopCoverTold;
        public bool cornRattled;
        public bool wordSentHome;                               // round 1540: a basket pika has carried a diver's note up to the colony, this dive
        public bool dodoHomed;                                  // round 1118: the homing dodo has brought stragglers home, this dive                                // round 1117: the corn tin has been rattled at the fancier's hour, this dive                  // round 1116: the peregrine marten has stooped on a diver / been balked by cover, this dive
        public Dictionary<int, int> patting = new Dictionary<int, int>();  // round 712: diver -> looks beside old jumbo
        public List<int> patted = new List<int>();
        public List<int> grabbedBar = new List<int>();                       // round 714: divers who have grabbed a bars eel by mistake this dive
        public bool toldEscape;
        public Dictionary<int, int> keeperFollow = new Dictionary<int, int>();  // round 715: diver -> looks following a keeper wrasse
        public int keeperCage = -1;
        public int manEaterCage = -1, manEaterAt; public bool shutManEater;     // round 1404: the cage the man-eater came out of this dive; it has been shut back in
        public List<int> fedShark = new List<int>();
        public List<int> threwPeanut = new List<int>();                         // round 717: divers who have thrown old jumbo a peanut crab this dive                            // round 716: divers who have fed the man-eater this dive                                              // the cage the keeper led a diver to, this dive
        public Dictionary<int, int> boardReading = new Dictionary<int, int>(); // the drowned railway station (round 720): diver -> looks at a departures board
        public List<int> boardRead = new List<int>();                        // divers who have read the board this dive
        public int trainHour = -1;                                           // the hour the train comes in, this dive
        public bool trainCame;
        public bool trainHeld, heldGone;
        public bool catWaited;                                               // the station cat has waited by the front door at home this dive
        public List<int> trainSeen = new List<int>();
        public Dictionary<int, int> porterNear = new Dictionary<int, int>(); // round 721: diver -> looks beside a porter jawfish
        public List<int> ticketGiven = new List<int>();                      // divers handed a ticket this dive
        public List<int> punched = new List<int>();
        public List<int> fareSpotted = new List<int>();                      // round 1570: fare dodgers the guard swordfish knew again, this dive
        public bool teaUp;
        public Dictionary<int, int> signalNear = new Dictionary<int, int>(); // round 726: diver -> looks beside a signal gurnard
        public bool signalGreen;
        public int firstRay = -1, mailHour = -1;
        public bool mailSet, mailCame;
        public Dictionary<int, int> lampFollow = new Dictionary<int, int>(); // round 727: diver -> looks following a tail-lamp glowworm
        public bool trunkFound;
        public Dictionary<int, int> stairDown = new Dictionary<int, int>();  // the drowned lighthouse (round 730): diver -> looks going down a stair
        public List<int> sawLamp = new List<int>();                          // divers who have been down to the lamp this dive
        public bool lampDazzled;
        public bool lampLogged;
        public List<int> lured = new List<int>();
        public Dictionary<int, int> keeperNear = new Dictionary<int, int>(); // round 734: diver -> looks beside the lightkeeper
        public bool wickTrimmed;                                              // the wick is trimmed: the beam goes round every hour
        public int beamHour = -1;
        public int fogHour = -1;                                              // round 735: the hour the fog comes in on the drowned lighthouse
        public int fogState;
        public bool fogLost;                                                    // round 1439: a diver has been lost in the lighthouse's fog this dive
        public Dictionary<int, int> eelNear = new Dictionary<int, int>();    // round 738: diver -> looks beside a stair wallcreeper (a stair eel until redesign 83)
        public bool stepsCounted;
        public bool poolsLaid;                                                // the drowned lido (round 740): the pools of air are laid
        public Dictionary<int, int> boardStand = new Dictionary<int, int>(); // diver -> looks on a diving board
        public List<int> dived = new List<int>();
        public List<int> whistled = new List<int>();
        public bool lidoClosed;
        public bool firstIn;
        public bool iceUp;
        public Dictionary<int, int> rayNear = new Dictionary<int, int>();    // round 745: diver -> looks beside a chlorine goby
        public List<int> chlorinated = new List<int>();
        public List<int> turnstiled = new List<int>();
        public List<int> chairSat = new List<int>();
        public List<int> poolFeet = new List<int>();
        public List<int> hutChanged = new List<int>();                        // round 1486: changed in a striped hut
        public List<int> lounged = new List<int>();                           // round 1600: lay out by a deckchair plaice
        public Dictionary<int, int> loungeNear = new Dictionary<int, int>();  // round 1600: diver -> looks beside a deckchair plaice
        public bool wavesOn;
        public Dictionary<int, int> sealNear = new Dictionary<int, int>();     // round 752: diver -> looks beside the grotto reindeer
        public List<int> presented = new List<int>();
        public Dictionary<int, int> poseNear = new Dictionary<int, int>();     // round 753: diver -> looks beside a mannequin egret
        public List<int> posed = new List<int>();
        public List<int> coated = new List<int>();                              // divers told they passed for a coat
        public Dictionary<int, int> towerNear = new Dictionary<int, int>();   // Store round 2: diver -> looks beside a hatbox lamp shell
        public bool towerSeen;                                                  // Store round 2: the hatbox tower climbed, this dive
        public bool liftStuck, liftRescued;                                     // round 1591: the lift stuck between floors, and the friend's rescue, this dive
        public int stuckDiver = -1, stuckLift = -1, stuckUntil;                 // the diver and the lift-operator spider stuck in it, till (tick)
        public IntVec3 stuckAt = IntVec3.Invalid;                               // where the lift stuck
        public int liftFriendOf = -1, liftFriend = -1;                          // the diver the spider is friends with now, and the spider
        public List<int> deepFinds = new List<int>();                           // round 757: deep floors searched, this dive
        public Dictionary<int, int> skyNear = new Dictionary<int, int>();     // round 760: diver -> looks at a star projector
        public Dictionary<int, int> usherNear = new Dictionary<int, int>();   // round 762: diver -> looks beside an usher pineconefish
        public List<int> seated = new List<int>();
        public Dictionary<int, int> orbitNear = new Dictionary<int, int>();   // round 768: diver -> looks orbited by orrery whirligigs
        public List<int> sunned = new List<int>();
        public bool matinee;                                                    // round 1470: the two o'clock matinee, this dive
        public bool showOn;                                                     // round 766: the planetarium show at seven, this dive
        public bool moonRose;                                                   // round 764: the crater puffer seen as the moon, this dive
        public List<int> wished = new List<int>();                              // round 761: divers who have wished on a meteor arrow worm, this dive
        public List<int> skyRead = new List<int>();                             // divers who have read the dome, this dive
        public Dictionary<int, int> danceNear = new Dictionary<int, int>();   // round 770: diver -> looks under a chandelier
        public List<int> danced = new List<int>();                              // divers who have had their dance, this dive
        public Dictionary<int, int> maskFooled = new Dictionary<int, int>();  // round 773: hunter -> tick a masked diver fooled it
        public Dictionary<int, int> machineNear = new Dictionary<int, int>(); // round 780: diver -> looks at a washing machine
        public List<int> machinesOpened = new List<int>();                      // washing machines opened, this dive
        public Dictionary<int, int> spinWatchNear = new Dictionary<int, int>(); // round 1592: diver -> looks watching a spin dolphin go round
        public List<int> spinWatched = new List<int>();                         // divers who have watched the wash go round, this dive
        public int spinHour = -1;                                               // round 783: the hour of the last spin cycle
        public List<int> pressed = new List<int>();                             // round 782: divers an ironing lobster has pressed, this dive
        public bool registerCalled;                                             // round 792: the register has been called, this dive
        public bool truantAbsent, truantFound;                                  // round 1489: the truant missed the register, and has been found, this dive
        public bool photoDay;                                                   // round 1490: the school photograph has been taken, this dive
        public List<int> caveKept = new List<int>(), caveUntil = new List<int>(); // round 1572: divers a prefect caddisfly kept cave for, this dive, and the tick it holds till
        public bool bellHung, bellRung;                                         // round 791: the school bell, hung and rung, this dive
        public int detentionUntil;                                              // the tick detention ends
        public Dictionary<int, int> bellNear = new Dictionary<int, int>();    // diver -> looks at the school bell
        public Dictionary<int, int> floured = new Dictionary<int, int>();     // round 834: diver -> floured white until (tick)
        public List<int> flourDusted = new List<int>();                         // divers a flour rabbit has dusted, this dive
        public List<int> yeastBreathed = new List<int>();                       // round 835: divers whose bread a yeast piglet made rise, this dive
        public List<int> bunPicked = new List<int>();                           // round 836: divers a bun hedgehog gave sticky buns, this dive
        public List<int> doughRisen = new List<int>();                          // round 837: dough camels that have risen, this dive
        public Dictionary<int, int> doughLifted = new Dictionary<int, int>(); // diver -> out of reach until (tick)
        public List<int> crumbsGiven = new List<int>();                         // round 838: divers who scattered crumbs for the crusty sparrows, this dive
        public Dictionary<int, int> rhinoRolled = new Dictionary<int, int>(); // round 1576: a rolling pin rhinoceros that has rolled a diver's bread flat -> busy rolling until (tick)
        public List<int> turnedDown = new List<int>();                          // round 852: divers a chambermaid magpie has turned down, this dive
        public Dictionary<int, int> dndHung = new Dictionary<int, int>();     // diver -> do-not-disturb until (tick)
        public List<int> sleptAsGuest = new List<int>();                        // round 1566: turned-down divers seen asleep on the layer, this dive
        public List<int> sleptWell = new List<int>();                           // turned-down divers who have woken from it, this dive
        public List<int> sleepwalked = new List<int>();                         // round 853: divers a sleepwalker sifaka has led, this dive
        public Dictionary<int, int> sleepwalkTo = new Dictionary<int, int>(); // diver -> the cell (index) they are sleepwalking to
        public List<int> deskLeft = new List<int>();                            // round 854: divers who have rung and gone away from the desks, this dive
        public List<int> rangTwice = new List<int>();                           // divers who have rung for service a second time, this dive
        public List<int> doorHeld = new List<int>();                            // round 855: doorman peacocks that have held the revolving door, this dive
        public Dictionary<int, int> doorSpun = new Dictionary<int, int>();    // hunter -> forgetful until (tick)
        public bool honeymooned;                                                // round 856: a couple has been just married again by the honeymoon axolotl, this dive
        public List<int> holidayMood = new List<int>();                         // divers the honeymoon axolotl has put in a holiday mood, this dive
        public List<int> luggageGiven = new List<int>();                        // round 858: divers a bellhop raccoon has brought lost luggage, this dive
        public Dictionary<int, int> counterNear = new Dictionary<int, int>(); // round 860: diver -> looks at a skate-hire counter
        public List<int> skatesFor = new List<int>();                           // divers who have hired skates, this dive
        public bool couplesSkated;                                              // round 861: the couples' skate has been, this dive
        public List<int> outskated = new List<int>();                           // round 862: divers who have outskated the speed-skate wolf, this dive
        public Dictionary<int, int> lapUntil = new Dictionary<int, int>();    // diver -> left alone by the speed-skate wolf until (tick)
        public List<int> keyTightened = new List<int>();                        // round 863: divers a skate-key cricket has gone over, this dive
        public List<int> songPlayed = new List<int>();                          // round 864: divers the organist lyrebird has played their song for, this dive
        public bool hokeyDone;                                                  // round 865: the hokey-cokey has been, this dive
        public int hokeyUntil;                                                  // the hunters are dazzled until (tick)
        public List<int> raced = new List<int>();                               // round 866: divers who have raced a roller stoat, this dive
        public Dictionary<int, int> rinkLast = new Dictionary<int, int>();    // round 867: diver -> where they were (cell index)
        public Dictionary<int, int> rinkWay = new Dictionary<int, int>();     // diver -> which way round they went (-1 the wrong way)
        public List<int> wrongWay = new List<int>();                            // divers the wrong way round has saved, this dive
        public bool mirrorballDanced;                                           // round 868: the mirrorball arapaima has turned, this dive
        public Dictionary<int, int> tubNear = new Dictionary<int, int>();     // round 870: diver -> looks at an ice-cream counter
        public List<int> scoopFor = new List<int>();                            // divers who have been given a scoop, this dive
        public List<int> frozen = new List<int>();                              // round 871: divers a brain-freeze arctic fox has frozen, this dive
        public List<int> sprinkledBy = new List<int>();                         // round 872: divers a sprinkle starling has covered, this dive
        public Dictionary<int, int> sprinkledUntil = new Dictionary<int, int>(); // diver -> speckled until (tick)
        public bool sundaeShared;                                               // round 873: a sundae guinea pig has brought the sundae, this dive
        public List<int> smoothed = new List<int>();                            // round 874: divers a scoop beaver has smoothed over, this dive
        public Dictionary<int, int> sharkFedUntil = new Dictionary<int, int>(); // round 875: diver -> left be by the knickerbocker badger until (tick)
        public List<int> wafered = new List<int>();                             // round 876: divers a wafer sea pen has shown a second scoop, this dive
        public bool neapolitanDone;                                             // round 877: the neapolitan caterpillar has dealt its stripes, this dive
        public Dictionary<int, int> floatNear = new Dictionary<int, int>();     // round 878: diver -> looks at the counter for a float
        public List<int> floated = new List<int>();                             // round 878: divers handed a float, this dive
        public Dictionary<int, int> floatUntil = new Dictionary<int, int>();    // round 878: diver -> floating until (tick)
        public Dictionary<int, int> chairNear = new Dictionary<int, int>();     // round 880: diver -> looks at a barber's chair
        public List<int> cutFor = new List<int>();                              // divers who have had a haircut, this dive
        public List<int> mirrorWarned = new List<int>();                        // round 881: divers who saw the cut-throat trout in the mirrors, this dive
        public List<int> stropped = new List<int>();                            // round 882: divers whose blade a strop colugo has stropped, this dive
        public List<int> latherFor = new List<int>();                           // round 883: divers a lather froghopper has lathered, this dive
        public List<int> lathered = new List<int>();                            // round 883: divers still lathered (until a hunter slides off)
        public bool towelled;                                                   // round 884: the hot-towel yak has settled, this dive
        public List<int> quiffed = new List<int>();                             // round 885: divers a quiff hoopoe has combed a quiff for, this dive
        public List<int> waxed = new List<int>();                               // round 886: divers a moustache-wax bumblebee has waxed, this dive
        public List<int> poleUsed = new List<int>();                            // round 887: pole red pandas that have taken a hunter up, this dive
        public Dictionary<int, int> turnNear = new Dictionary<int, int>();      // round 888: diver -> looks at a chair for a second cut
        public List<int> turned = new List<int>();                              // round 888: divers spun round for a second cut, this dive
        public Dictionary<int, int> dispenseNear = new Dictionary<int, int>();      // round 890: diver -> looks at a dispensing counter
        public List<int> dispensedFor = new List<int>();                        // divers given a remedy, this dive
        public List<int> leeched = new List<int>();                             // round 891: divers a leech mongoose has drawn from, this dive
        public List<int> pestleUsed = new List<int>();                          // round 892: pestle kiwis that have ground a hunter down, this dive
        public List<int> ground = new List<int>();                              // round 892: hunters ground down blunt, this dive
        public List<int> cleared = new List<int>();                             // round 893: divers a cough-drop dormouse has cleared the head of, this dive
        public List<int> tinted = new List<int>();                              // round 894: divers a carboy lacewing has lit green, this dive
        public Dictionary<int, int> tintedUntil = new Dictionary<int, int>();   // round 894: diver -> green until (tick)
        public bool rightDrawer;                                                // round 895: the apothecary anteater has found the right drawers, this dive
        public List<int> weighed = new List<int>();                             // round 896: divers a pill hamster has brought a fortune card, this dive
        public List<int> draught = new List<int>();                             // round 897: divers served a sleeping draught at the night bell, this dive
        public bool carboyDusk;                                                 // round 898: the carboys' light has lain across the floor at dusk, this dive
        public Dictionary<int, int> callNear = new Dictionary<int, int>();      // round 920: diver -> looks at a switchboard
        public bool trunkCalled;                                                // round 928: the trunk-call macrauchenia has called, this dive
        public Dictionary<int, int> engagedUntil = new Dictionary<int, int>();  // round 927: diver -> on the line (engaged) until (tick)
        public Dictionary<int, int> waitNear = new Dictionary<int, int>();      // round 1520: diver -> checks on the line at the boards
        public List<int> waited = new List<int>();                              // round 1520: divers who have put a waiting call through, this dive
        public List<int> jackUsed = new List<int>();                            // round 926: jack woodpeckers that have put a diver through to somewhere better, this dive
        public bool listenWarned;                                               // round 925: the divers have heard the party-line serval pick up, this dive
        public List<int> calledHome = new List<int>();                          // round 924: divers who have rung home on a bakelite jerboa, this dive
        public List<int> lampUsed = new List<int>();                            // round 923: lamp nightjars that have lit the exchange's lamps, this dive
        public List<int> holdUsed = new List<int>();                            // round 922: dial kinkajous that have put a hunter on hold, this dive
        public Dictionary<int, int> holdUntil = new Dictionary<int, int>();     // round 922: hunter -> on hold until (tick)
        public List<int> crossedUsed = new List<int>();                         // round 921: cord velvet worms that have crossed a hunter's line, this dive
        public bool effigySeen;                                                 // round 948: the effigy moa has gone by, this dive
        public List<int> sealUsed = new List<int>();                            // round 947: seal hyraxes pressed to a figure's card, this dive
        public List<int> dripBy = new List<int>();                              // round 1508: divers the drip mealybugs have warmed with wax, this dive
        public List<int> wickBy = new List<int>();                              // round 1547: divers who have lifted a wick candlefish, this dive
        public Dictionary<int, int> wickWith = new Dictionary<int, int>();      // round 1547: diver -> the wick candlefish keeping by them
        public List<int> mouldUsed = new List<int>();                           // round 945: mould house martins that have set a hunter in plaster, this dive
        public bool softDone;                                                   // round 944: the waxworks has gone soft, this dive
        public int softUntil;                                                   // round 944: the figures are slumped until (tick)
        public bool curtainWarned;                                              // round 943: the divers have been told the curtain Tasmanian devil is out, this dive
        public List<int> likenessUsed = new List<int>();                        // round 942: likeness shield bugs that have taken a diver's face, this dive
        public Dictionary<int, int> stillSince = new Dictionary<int, int>();    // round 941: diver -> standing still among the wax figures since (tick)
        public List<int> stillTold = new List<int>();                           // divers told they pass for a figure, this dive
        public List<int> poseHeld = new List<int>();                            // round 1562: divers holding a pose the curtain devil has been fooled by
        public List<int> poseSpent = new List<int>();                           // divers whose pose has been broken, this dive
        public Dictionary<int, int> laneNear = new Dictionary<int, int>();      // round 970: diver -> looks at a bowling lane
        public List<int> pinsSet = new List<int>();                             // round 978: divers who have set the tenpin cranes back up, this dive
        public List<int> splitBy = new List<int>();                             // round 1536: divers who have made the seven-ten split between two tenpin cranes, this dive
        public List<int> shownTheWay = new List<int>();                         // round 988: divers a starch mountain goat has shown back to a ward bed, this dive
        public List<int> sweptBy = new List<int>();                             // round 1531: divers a bedpan spoonbill has swept a patient's lost property out for, this dive
        public Dictionary<int, int> propertyBed = new Dictionary<int, int>();   // round 1531: diver -> the ward bed (thingIDNumber) their lost property belongs to
        public Dictionary<int, int> propertyWhat = new Dictionary<int, int>();  // round 1531: diver -> whose it is (index into PitHospital.Patients)
        public bool linenSeen;                                                  // round 987: the linen chalicothere has made up every bed, this dive
        public List<int> dripUsed = new List<int>();                            // round 986: drip mosquitoes that have put a hunter under, this dive
        public bool visitBell;                                                  // round 985: the bell for visiting hours has gone, this dive
        public List<int> visitedBy = new List<int>();                           // round 985: divers somebody came to visit at a ward bed, this dive
        public int offDutyAt = -1;                                              // round 984: the hour the night sister goes off duty, read off a chart, this dive (-1: not known)
        public bool offDutyDone;                                                // round 984: the night sister has gone off duty, this dive
        public bool perfectSeen;                                                // round 977: the perfect-game uintatherium has rolled the length of the alley, this dive
        public Dictionary<int, int> rolledAt = new Dictionary<int, int>();      // round 976: strike buffalo -> tick it last rolled past a diver
        public List<int> shodBy = new List<int>();                              // round 975: divers a shoe shrew has curled round, this dive
        public List<int> scoredBy = new List<int>();                            // round 974: divers a score numbat has shown the colony's score, this dive
        public List<int> gustHeard = new List<int>();                           // round 998: days of the dive the anemometer gust has carried divers
        public bool chartDrawn;                                                 // round 997: an isobar orb-weaver has drawn the weather chart, this dive
        public bool rainbowSeen;                                                // round 996: the rainbow megatherium has reared over the weather station, this dive
        public List<int> shippingHeard = new List<int>();                       // round 995: shipping forecasts heard on the drowned wireless, this dive (day * 100 + hour)
        public List<int> mistedBy = new List<int>();                            // round 994: divers a cloud alpaca has wrapped in its mist, this dive
        public bool cloudShowered;                                              // round 1539: a cloud alpaca has rained on the weather station, this dive
        public Dictionary<int, int> rainedOffUntil = new Dictionary<int, int>();// round 1539: hunter -> tick it has lost the scent in a cloud alpaca's shower until
        public List<int> pointedBy = new List<int>();                           // round 993: divers a windsock betta has pointed the way out, this dive
        public bool barometerFell;                                              // round 992: the barometers have fallen before the squall harpy eagle, this dive
        public int fallUntil;                                                   // round 992: the tick until which the squall is still out at sea
        public bool herdSeen;                                                   // round 1078: the herd aurochs has been, this dive
        public bool milkingDone;                                                // round 1077: the dairy's milking hour has been, this dive
        public Dictionary<int, int> milkedAt = new Dictionary<int, int>();      // round 1076: milkmaid assassin bug -> tick it last milked a diver dry
        public List<int> butteredBy = new List<int>();                          // round 1075: divers a butter squirrel has smoothed a grudge for, this dive
        public List<int> wheyedBy = new List<int>();                            // round 1074: divers a whey tadpole has slipped away from, this dive
        public List<int> curdedBy = new List<int>();                            // round 1073: divers who have watched a curd porcupine set the milk, this dive
        public List<int> creamedBy = new List<int>();                           // round 1072: divers who have watched a cream skylark rise, this dive
        public List<int> churnedBy = new List<int>();                           // round 1071: divers who have turned the churn with a churn bustard, this dive
        public bool bellSeen;                                                   // round 1088: the bell triceratops has been, this dive
        public bool knockedOff;                                                 // round 1087: the ropewalk's knocking-off bell has rung, this dive
        public Dictionary<int, int> woundUpAt = new Dictionary<int, int>();     // round 1086: ropemaker python -> tick it last wound a diver up
        public List<int> knottedBy = new List<int>();                           // round 1085: divers who have tied a knot to remember by, this dive
        public List<int> hauledInBy = new List<int>();                          // round 1084: downed divers a hawser muskox has brought in, this dive
        public List<int> sealedBy = new List<int>();                            // round 1083: divers an oakum ovenbird has sealed a pack for, this dive
        public List<int> boundBy = new List<int>();                             // round 1082: divers a twine opossum has bundled up, this dive
        public List<int> spunBy = new List<int>();                              // round 1081: divers who have spun a yarn by a hemp prairie dog, this dive
        public List<int> cooedBy = new List<int>();                             // round 1114: divers called home by a cooing loon, this dive
        public List<int> ringedBy = new List<int>();                            // round 1113: divers who have handled a ring-tailed lemur, this dive
        public List<int> featheredBy = new List<int>();                         // round 1112: divers brushed by a down eider, this dive
        public List<int> packedBy = new List<int>();                            // round 1115: divers whose packs a basket pika has packed, this dive
        public List<int> grittedBy = new List<int>();                           // round 1111: divers who have watched a grit hawfinch, this dive
        public Dictionary<int, int> loftNear = new Dictionary<int, int>();      // round 1110: diver -> looks at the pigeon loft
        public List<int> birdClockedBy = new List<int>();                       // round 1110: divers who have clocked a bird in, this dive
        public bool paintedSeen;                                                // round 1108: the painted iguanodon has been, this dive
        public bool lockOpened;                                                 // round 1107: the keeper's horn has sounded for the lock opening, this dive
        public Dictionary<int, int> dragCount = new Dictionary<int, int>();     // round 1535: diver -> times a paddle shoebill has dragged them under, this dive
        public List<int> washedUpBy = new List<int>();                          // round 1535: divers the sluice has washed up at the lock gates, this dive
        public Dictionary<int, int> draggedAt = new Dictionary<int, int>();     // round 1106: paddle shoebill -> tick it last dragged a diver under
        public List<int> steeredBy = new List<int>();                           // round 1105: divers who have watched a tiller spider monkey, this dive
        public List<int> leggedBy = new List<int>();                            // round 1104: divers who have legged it with a legger stick insect, this dive
        public List<int> puddledBy = new List<int>();                           // round 1103: divers coated in clay by a puddle flamingo, this dive
        public List<int> bracedBy = new List<int>();                            // round 1102: divers caught in a sluice dipper's shower, this dive
        public List<int> windlassBy = new List<int>();                          // round 1101: divers who have watched a windlass bilby, this dive
        public Dictionary<int, int> gateNear = new Dictionary<int, int>();      // round 1100: diver -> looks at the lock gates
        public List<int> boatThroughBy = new List<int>();                       // round 1100: divers who have let a boat through, this dive
        public bool hiveSeen;                                                   // round 1098: the hive mammoth has been, this dive
        public bool toldBees;                                                   // round 1097: the bees have been told the news, this dive
        public Dictionary<int, int> stungAt = new Dictionary<int, int>();       // round 1096: queen honey buzzard -> tick it last stung a diver
        public List<int> gatheredBy = new List<int>();                          // round 1095: divers a swarm budgerigar has gathered things in for, this dive
        public List<int> hummedBy = new List<int>();                            // round 1094: divers who have heard a drone hummingbird hum, this dive
        public List<int> polishedBy = new List<int>();                          // round 1093: divers a propolis honey possum has polished, this dive
        public List<int> smokedBy = new List<int>();                            // round 1092: divers the chimney swifts have smoked, this dive
        public List<int> combBuiltBy = new List<int>();                         // round 1091: divers who have watched a comb hamerkop build, this dive
        public Dictionary<int, int> skepNear = new Dictionary<int, int>();      // round 1090: diver -> looks at the skeps
        public List<int> jarOpenedBy = new List<int>();                         // round 1090: divers who have opened a jar of honey, this dive
        public Dictionary<int, int> ropeCoilNear = new Dictionary<int, int>();  // round 1080: diver -> looks at the rope pegs
        public List<int> laidOutBy = new List<int>();                           // round 1080: divers who have laid out a coil, this dive
        public Dictionary<int, int> cheesePressNear = new Dictionary<int, int>();  // round 1070: diver -> looks at a cheese press
        public List<int> unwrappedBy = new List<int>();                         // round 1070: divers who have unwrapped a cheese, this dive
        public bool vatSeen;                                                    // round 1068: the vat glyptodon has been, this dive
        public bool beanfeast;                                                  // round 1067: the brewery's beanfeast has been, this dive
        public Dictionary<int, int> haulAt = new Dictionary<int, int>();        // round 1066: drayman lammergeier -> tick it last hauled a diver off
        public List<int> copperedBy = new List<int>();                          // round 1065: divers a copper monkey has warmed, this dive
        public List<int> bungedBy = new List<int>();                            // round 1064: divers a bung nuthatch has stopped up, this dive
        public List<int> maltedBy = new List<int>();                            // round 1063: divers who have eaten a malt aphid's crust, this dive
        public List<int> frothedBy = new List<int>();                           // round 1062: divers who have watched a froth cockatoo's crest rise, this dive
        public List<int> rolledBy = new List<int>();                            // round 1061: divers a cask bowerbird has rolled a firkin to, this dive
        public Dictionary<int, int> caskNear = new Dictionary<int, int>();      // round 1060: diver -> looks at a cask
        public List<int> tappedBy = new List<int>();                            // round 1060: divers who have tapped a cask, this dive
        public bool shireSeen;                                                  // round 1058: the shire brontotherium has been, this dive
        public bool halfDay;                                                    // round 1057: the smith's half-day closing has been, this dive
        public Dictionary<int, int> shoeAt = new Dictionary<int, int>();        // round 1056: farrier rattlesnake -> tick it last shod a diver
        public bool shoeShown;                                                  // round 1056: the first shoeing of a dive has had its message
        public bool nailsShown;                                                 // round 1518: the first shoe pulled by a tongs dobsonfly this dive has had its message
        public List<int> quenchedBy = new List<int>();                          // round 1055: divers quenched by a quench desman, this dive
        public Dictionary<int, int> tongsAt = new Dictionary<int, int>();       // round 1054: farrier rattlesnake -> tick a tongs dobsonfly last took hold of it
        public bool tongsShown;                                                 // round 1054: the first hold of a dive has had its message
        public List<int> rungBy = new List<int>();                              // round 1052: divers who have rung an anvil bellbird, this dive
        public List<int> luckyBy = new List<int>();                             // round 1051: divers who have touched a horseshoe gecko for luck, this dive
        public Dictionary<int, int> anvilNear = new Dictionary<int, int>();     // round 1050: diver -> looks at an anvil
        public List<int> smithedBy = new List<int>();                           // round 1050: divers who have done a job at the anvil, this dive
        public bool whaleKilnSeen;                                              // round 1048: the bottle-kiln gigantopithecus has passed, this dive
        public bool nightFiring;                                                // round 1047: the night firing has been, this dive
        public Dictionary<int, int> heatAt = new Dictionary<int, int>();        // round 1046: kiln clouded leopard -> tick it last breathed heat
        public bool heatShown;                                                  // round 1046: the first breath of a dive has had its message
        public List<int> saggeredBy = new List<int>();                          // round 1045: divers a sagger malleefowl has closed round, this dive
        public List<int> centredBy = new List<int>();                           // round 1044: divers a throwing genet has centred, this dive
        public bool slipCaked;                                                  // round 1043: a hunter caked in slip has had its message, this dive
        public List<int> glazedBy = new List<int>();                            // round 1041: divers glazed by a glaze silverfish's trail, this dive
        public Dictionary<int, int> kilnNear = new Dictionary<int, int>();      // round 1040: diver -> looks at a bottle kiln
        public List<int> firedBy = new List<int>();                             // round 1040: divers who have fired a pot, this dive
        public List<int> taggedBy = new List<int>();                            // round 1038: divers who have found a COLLECTED tag on a sack aardvark, this dive
        public bool wheelSeen;                                                  // round 1037: the waterwheel arsinoitherium has set the wheel turning, this dive
        public bool millDinner;                                                 // round 1036: the miller's dinner hour has been, this dive
        public Dictionary<int, int> sluicedAt = new Dictionary<int, int>();     // round 1035: sluice wels catfish -> tick it last opened like a sluice
        public List<int> trickledBy = new List<int>();                          // round 1034: divers a hopper flying fox has trickle-fed, this dive
        public List<int> crabTurned = new List<int>();                          // round 1033: divers a millstone harvest mouse has turned the stone for, a second sack, this dive
        public List<int> racedBy = new List<int>();                             // round 1032: divers a millrace pronghorn has carried along, this dive
        public Dictionary<int, int> chaffUntil = new Dictionary<int, int>();    // round 1031: hunter -> tick it is lost in a chaff quelea flock's chaff until, this dive
        public bool chaffShown;                                                 // round 1031: the first chaff of a dive has had its message
        public Dictionary<int, int> stonesNear = new Dictionary<int, int>();    // round 1030: diver -> looks at the millstones
        public List<int> groundBy = new List<int>();                            // round 1030: divers who have ground a sack, this dive
        public bool steamBoxPlaced;                                             // round 1534: the steam box stands in the boatyard's shed, this dive
        public List<int> steamedBy = new List<int>();                           // round 1534: divers eased in the steam box's steam, this dive
        public List<int> keeledBy = new List<int>();                            // round 1028: divers a keel bittern has righted out of a break, this dive
        public List<int> caulkedBy = new List<int>();                           // round 1027: divers caulking termites have caulked the way behind, this dive
        public bool figureheadSeen;                                             // round 1026: the figurehead thylacoleo has gone down the slip, this dive
        public bool launchParty;                                                // round 1025: a launching party has been held at the slip, this dive
        public List<int> trueBy = new List<int>();                              // round 1024: divers a plumb-line bagworm has shown true, this dive
        public Dictionary<int, int> shavedAt = new Dictionary<int, int>();      // round 1023: diver -> the tick an adze wolverine last took a shaving off them
        public bool pitchStuck;                                                 // round 1022: a hunter has been stuck in a tar stingless bee's pitch, this dive
        public List<int> sailedBy = new List<int>();                            // round 1021: divers a canvas sailfish has carried off under sail, this dive
        public Dictionary<int, int> slipNear = new Dictionary<int, int>();      // round 1020: diver -> looks at a slipway
        public List<int> launchedBy = new List<int>();                          // round 1020: divers who have launched a boat, this dive
        public List<int> dipstickedBy = new List<int>();                        // round 1018: divers a dipstick echidna has checked the levels of, this dive
        public bool charabancSeen;                                              // round 1017: the charabanc paraceratherium has pulled up on the forecourt, this dive
        public Dictionary<int, int> testNear = new Dictionary<int, int>();      // round 1016: diver -> looks at a pump after doing a job, for the test
        public List<int> testedBy = new List<int>();                            // round 1016: divers who have taken the annual test, this dive
        public bool gogglesShone;                                               // round 1015: a goggle tree frog has flashed its eyes at a hunter, this dive
        public Dictionary<int, int> towedAt = new Dictionary<int, int>();       // round 1014: tow-truck leopard -> the tick it last towed (or tried to tow) a diver
        public bool floatedUp;                                                  // round 1013: an inner-tube moose has floated a downed diver up, this dive
        public List<int> tightenedBy = new List<int>();                         // round 1012: divers a spanner kea has tightened up, this dive
        public List<int> loosenedBy = new List<int>();                          // round 1537: spanner keas that have loosened a wheel on a tow-truck leopard, this dive
        public Dictionary<int, int> skidAt = new Dictionary<int, int>();        // round 1011: hunter -> the tick it last skidded on a sump oilbird's trail
        public bool oilSkid;                                                    // round 1011: a hunter has skidded on the oil this dive
        public Dictionary<int, int> pumpNear = new Dictionary<int, int>();      // round 1010: diver -> looks at a petrol pump
        public List<int> servicedBy = new List<int>();                          // round 1010: divers who have done a job at the garage, this dive
        public bool chainSeen;                                                  // round 1007: the chain-of-office deinotherium has gone over this dive
        public bool buntingParty;                                               // round 1006: the bunting bee-eaters' fete has been held this dive
        public bool clockWound;                                                 // round 1005: a diver has wound the town clock this dive
        public int clockHour = -1;                                              // round 1005: the hour the town clock last struck
        public Dictionary<int, int> windNear = new Dictionary<int, int>();      // round 1005: checks each diver has stood by a board after reading out a notice
        public bool minutesRead;                                                // round 1004: a minute secretary bird has read back the minutes this dive
        public bool ribbonCut;                                                  // round 1003: the ribbon coati's ribbon has been cut this dive
        public int applauseUntil = -1;                                          // round 1003: no hunt starts until this tick
        public List<int> stampedBy = new List<int>();                           // round 1002: divers a stamp peccary has stamped APPROVED, this dive
        public bool voteCast;                                                   // round 1001: the council has carried a vote to adjourn the hunt, this dive
        public int voteAt;                                                      // round 1001: the tick of the last vote called, this dive
        public int pointOfOrder;                                                // round 1521: 0 none raised, 1 raised and noted, 2 raised and the motion carried, this dive
        public Dictionary<int, int> noticeNear = new Dictionary<int, int>();    // round 1000: diver -> looks at a noticeboard
        public List<int> postedBy = new List<int>();                            // divers who have read out a notice, this dive
        public bool forecastTrue;                                               // round 991: a forecast read out has come true at home, this dive
        public Dictionary<int, int> stationNear = new Dictionary<int, int>();   // round 990: diver -> looks at an instrument screen
        public List<int> readOutBy = new List<int>();                           // divers who have read out a forecast, this dive
        public Dictionary<int, int> bedNear = new Dictionary<int, int>();       // round 980: diver -> looks at a chart at the foot of a ward bed
        public List<int> boundUp = new List<int>();                             // round 983: bleeding divers a bandage webspinner has bound up, this dive
        public List<int> tuckedIn = new List<int>();                            // round 982: downed divers the night sister has looked in on at a ward bed, this dive
        public List<int> screenedFor = new List<int>();                         // round 981: divers the screens have been drawn round at a ward bed, this dive
        public List<int> dischargedBy = new List<int>();                        // divers who have discharged a patient, this dive
        public List<int> returnedTo = new List<int>();                          // round 973: divers a ball dung beetle has come back up the return to, this dive
        public List<int> pinsDown = new List<int>();                            // round 972: tenpin cranes knocked down in a strike, this dive
        public List<int> gutterUsed = new List<int>();                          // round 971: gutter coypus that have sent a hunter down the gutter, this dive
        public List<int> bowledBy = new List<int>();                            // divers who have bowled a last frame, this dive
        public Dictionary<int, int> pawnNear = new Dictionary<int, int>();      // round 960: diver -> looks at the pawnshop counter
        public bool pawnBellRung;                                               // round 1538: the pawnshop's night bell has been pulled, this dive
        public Dictionary<int, int> pawnBellUntil = new Dictionary<int, int>(); // round 1538: broker skua -> tick it waits at the counter after the night bell until
        public Dictionary<int, int> grilleBit = new Dictionary<int, int>();     // round 961: hunter -> tick it last bit the pawnshop grille
        public List<int> brokerValued = new List<int>();                        // round 962: divers the broker skua has priced, this dive
        public Dictionary<int, int> redeemedWhat = new Dictionary<int, int>();  // round 963: diver -> the pledge they redeemed, this dive
        public bool pledgeWhaleSeen;                                            // round 968: the pledge brachiosaurus has gone along the shelves, this dive
        public List<int> ticketUsed = new List<int>();                          // round 967: ticket ticks that have put a hunter in pawn, this dive
        public bool juggleSeen;                                                 // round 966: the three-ball tamarins have juggled, this dive
        public bool backRoomOpened;                                             // round 965: the broker's back room has stood open, this dive
        public List<int> tallowUsed = new List<int>();                          // round 964: tallow midshipmen that have lit coins on the boards, this dive
        public List<int> ledgerRead = new List<int>();                          // divers a ledger antlion has shown what became of it, this dive
        public List<int> redeemedBy = new List<int>();                          // divers who have redeemed a pledge, this dive
        public List<int> graveSearched = new List<int>();                       // round 1522: ship graveyard wreck timbers felt into, this dive (PitGraveyard)
        public int graveFound;                                                  // and how many finds this visit
        public Dictionary<int, int> engineNear = new Dictionary<int, int>();    // round 950: diver -> looks at a fire engine
        public List<int> thankedBy = new List<int>();                           // divers who have thanked a rescue, this dive
        public List<int> hoseUsed = new List<int>();                            // round 953: hose spitting cobras that have turned their hose on a hunter, this dive
        public Dictionary<int, int> emberNear = new Dictionary<int, int>();     // round 954: diver -> looks at an ember binturong
        public List<int> warmedBy = new List<int>();                            // divers who have warmed their hands at an ember binturong, this dive
        public List<int> ladderUsed = new List<int>();                          // round 955: divers who have gone up an engine's ladder, this dive
        public Dictionary<int, int> ladderUntil = new Dictionary<int, int>();   // diver -> tick until which they are up the ladder
        public List<int> hydrantOpened = new List<int>();                       // round 956: hydrant barrel sponges a diver has turned on, this dive
        public List<IntVec3> floodAt = new List<IntVec3>();                     // where the floor is flooded from a hydrant barrel sponge
        public List<int> floodUntil = new List<int>();                          // and until when
        public List<int> helmeted = new List<int>();                            // round 957: divers a helmet hornbill has perched on, this dive
        public List<int> bucketPassed = new List<int>();                        // bucket quokkas passed down a line of divers, this dive
        public bool engineWhaleSeen;                                            // round 958: the engine stegosaurus has gone out through the station, this dive
        public bool alarmRung;                                                  // round 952: the alarm terror bird has set the bell going, this dive
        public List<int> poleSlid = new List<int>();                            // round 951: divers who have gone down the pole, this dive
        public bool stovePlaced;                                                // round 1523: the station stove stands in the watch room, this dive
        public int stoveLitUntil;                                               // and an ember binturong keeps it lit until this tick
        public List<int> stoveTea = new List<int>();                            // divers who have made the last tea of the watch, this dive
        public Dictionary<int, int> figureNear = new Dictionary<int, int>();    // round 940: diver -> looks at a wax figure
        public List<int> figuredBy = new List<int>();                           // divers who have named a wax figure, this dive
        public Dictionary<int, int> pressNear = new Dictionary<int, int>();     // round 930: diver -> looks at a printing press
        public List<int> frontPageHeld = new List<int>();                       // round 1541: downed divers the presses are holding the front page for
        public bool broadsheetRead;                                             // round 938: the broadsheet quetzalcoatlus has turned over the works, this dive
        public bool stopPressed;                                                // round 937: the stop press has been called, this dive
        public bool lineWarned;                                                 // round 936: the divers have been told about the guillotine falcon's lines, this dive
        public List<int> proofUsed = new List<int>();                           // round 935: proof leaf insects that have shown a diver tomorrow's paper, this dive
        public List<int> galleyUsed = new List<int>();                          // round 934: galley Surinam toads whose page of type a diver has read, this dive
        public List<int> inkUsed = new List<int>();                             // round 932: ink skunks that have sprayed a diver, this dive
        public Dictionary<int, int> inkUntil = new Dictionary<int, int>();      // round 932: diver -> black with ink until (tick)
        public List<int> typeUsed = new List<int>();                            // round 931: type packrats that have spelt out a warning, this dive
        public List<int> pressedBy = new List<int>();                           // divers who have printed a headline, this dive
        public List<int> calledFor = new List<int>();                           // divers who have put a call through, this dive
        public Dictionary<int, int> requestNear = new Dictionary<int, int>();   // round 910: diver -> looks at the bandstand
        public List<int> requestedBy = new List<int>();                         // divers who have had a tune played, this dive
        public List<int> plaqueRead = new List<int>();                          // round 918: divers who have read a park-bench wombat's plaque, this dive
        public Dictionary<int, int> deckNear = new Dictionary<int, int>();      // round 1494: diver -> looks among the folding chairs
        public List<int> deckchairFor = new List<int>();                        // round 1494: divers who have hired a deckchair, this dive
        public bool euphoniumSang;                                              // round 917: the euphonium parasaurolophus has sung, this dive
        public bool fanfarePlayed;                                              // round 916: the cornet geese have played a fanfare, this dive
        public bool gatesLocked;                                                // round 915: the park keeper has locked the gates, this dive
        public int gatesUntil;                                                  // round 915: no hunting in the park until (tick)
        public List<int> sheetGiven = new List<int>();                          // round 914: divers a sheet-music butterfly has left a page for, this dive
        public List<int> oompahHeard = new List<int>();                         // round 913: divers who have heard the tuba lion coming, this dive
        public List<int> batonUsed = new List<int>();                           // round 912: baton mantises that have beaten time, this dive
        public List<int> crashUsed = new List<int>();                           // round 911: cymbal cicadas that have crashed, this dive
        public Dictionary<int, int> fittingNear = new Dictionary<int, int>();   // round 900: diver -> looks at a cutting table
        public List<int> fittedFor = new List<int>();                           // divers given a fitting, this dive
        public List<int> chalkUsed = new List<int>();                           // round 901: chalk platypuses that have drawn a line, this dive
        public Dictionary<int, int> chalkAt = new Dictionary<int, int>();       // round 901: diver -> the cell index in the middle of their chalk circle
        public Dictionary<int, int> chalkUntil = new Dictionary<int, int>();    // round 901: diver -> chalked until (tick)
        public Dictionary<int, int> mirrorUntil = new Dictionary<int, int>();   // round 905: diver -> three of them in the fitting-room mirror until (tick)
        public bool boltUnrolled;                                               // round 908: the bolt merino has unrolled, this dive
        public List<int> thimbled = new List<int>();                            // round 907: divers given a thimble by a thimble chinchilla, this dive
        public List<int> needlePushed = new List<int>();                        // round 1545: needle hornets pushed into the floor with a thimble, this dive
        public List<int> stitchedUp = new List<int>();                          // round 906: divers a shears tailorbird has stitched, this dive
        public bool dummiesSet;                                                 // round 904: the tailor's dummies have been stood out, this dive
        public List<int> tapeMeasured = new List<int>();                        // round 903: divers a tape-measure bird-of-paradise has measured, this dive
        public List<int> pinnedDown = new List<int>();                          // round 902: hunters pin tenrecs have pinned by the shadow, this dive
        public List<int> roomServed = new List<int>();                          // round 851: divers a room-service pangolin has served, this dive
        public Dictionary<int, int> deskNear = new Dictionary<int, int>();    // round 850: diver -> looks at a front desk
        public List<int> bellRungFor = new List<int>();                         // divers who have rung for service, this dive
        public List<int> negativeTurned = new List<int>();                      // round 847: divers a negative zebra has turned, this dive
        public Dictionary<int, int> inverted = new Dictionary<int, int>();    // diver -> in negative until (tick)
        public List<int> sepiaFaded = new List<int>();                          // round 846: divers a sepia moth has settled on, this dive
        public int shutterUntil;                                                // round 845: shutter owls see far in a flash's afterglow until (tick)
        public bool groupTaken;                                                 // round 844: the group photograph has been taken, this dive
        public List<int> sepiaSeen = new List<int>();                           // round 843: divers the sepia thylacine has put in an old photograph, this dive
        public List<int> photoFixed = new List<int>();                          // round 842: divers whose photograph a darkroom mole fixed, this dive
        public List<int> trayShown = new List<int>();                           // round 1533: divers a darkroom mole has shown home in the tray, this dive
        public List<int> flashGone = new List<int>();                           // round 841: flashbulb ostracods that have gone off, this dive
        public Dictionary<int, int> cameraNear = new Dictionary<int, int>();  // round 840: diver -> looks at a portrait camera
        public List<int> satForPortrait = new List<int>();                      // divers who have sat for a portrait, this dive
        public bool cakeCut;                                                    // round 833: the wedding cake swan has been cut, this dive
        public Dictionary<int, int> ovenNear = new Dictionary<int, int>();    // round 830: diver -> looks at a bread oven
        public List<int> ovenOpened = new List<int>();                          // divers who have opened an oven, this dive
        public Dictionary<int, int> ovenRising = new Dictionary<int, int>();  // round 1495: an opened oven -> its dough comes out at (tick)
        public Dictionary<int, int> topNear = new Dictionary<int, int>();     // round 1561: diver -> looks at a spinning top phalarope, standing still
        public List<int> topWatched = new List<int>();                          // divers a spinning top phalarope has spun round, this dive
        public List<int> marbled = new List<int>();                             // round 828: divers who stepped among the marble volvoxes, this dive
        public bool fortunePlaced;                                              // round 827: the fortune machine stood by a wall, this dive
        public Dictionary<int, int> fortuneNear = new Dictionary<int, int>(); // diver -> looks at it
        public List<int> fortuneTold = new List<int>();                         // divers who have had a fortune, this dive
        public bool clawPlaced;                                                 // round 1491: the claw machine stood beside the fortune machine, this dive
        public Dictionary<int, int> clawNear = new Dictionary<int, int>();    // diver -> looks at it
        public Dictionary<int, int> clawGoes = new Dictionary<int, int>();    // diver -> goes they have had on it, this dive
        public List<int> clawWon = new List<int>();                             // divers it has given a prize, this dive
        public Dictionary<int, int> puppetOn = new Dictionary<int, int>();    // round 1492: diver -> the puppet chameleon copying them a step behind
        public Dictionary<int, int> puppetSince = new Dictionary<int, int>(); // diver -> tick it began
        public List<int> puppeted = new List<int>();                            // divers a puppet chameleon has followed, this dive
        public Dictionary<int, int> escorted = new Dictionary<int, int>();    // round 826: diver -> escorted by tin soldiers until (tick)
        public List<int> escortGiven = new List<int>();                         // divers saluted, this dive
        public Dictionary<int, int> nutcracking = new Dictionary<int, int>(); // round 825: nutcracker hyena -> cracking a nut until (tick)
        public List<int> nutFed = new List<int>();                              // divers who have fed it a nut, this dive
        public List<int> jackSprung = new List<int>();                          // round 824: jack-in-the-box meerkats that have sprung, this dive
        public bool teddyPicked;                                                // round 823: the teddy koala has been picked, this dive
        public bool dollsPlaced;                                                // round 822: the dolls' house stood by a wall, this dive
        public Dictionary<int, int> dollsNear = new Dictionary<int, int>();   // diver -> looks at the dolls' house
        public List<int> dollsLooked = new List<int>();                         // divers who looked in, this dive
        public bool horsePlaced;                                                // round 821: the rocking horse stood in the toyshop window, this dive
        public Dictionary<int, int> horseNear = new Dictionary<int, int>();   // diver -> looks at the rocking horse
        public List<int> horseRidden = new List<int>();                         // divers who rode it, this dive
        public Dictionary<int, int> shelfNear = new Dictionary<int, int>();   // round 820: diver -> looks at a toy shelf
        public List<int> toyWound = new List<int>();                            // divers who have wound a tin toy, this dive
        public bool newsreel;                                                   // round 817: the newsreel has played, this dive
        public List<int> popcorn = new List<int>();                             // round 816: divers who reached for popcorn, this dive
        public List<int> whaleWatched = new List<int>();                        // round 815: divers who watched the films on the silver screen gorilla, this dive
        public bool lateShow; public int lateShowUntil;                         // round 814: the late show, this dive, and when it ends
        public bool reelChanged;                                                // round 813: the reel changed in the projection room, this dive
        public int reelWanted = -1;                                             // round 1497: the film the colony asked for on the next reel, this dive
        public bool interval; public int intervalUntil;                         // round 812: the interval, this dive, and when it ends
        public List<int> shownToSeat = new List<int>();                         // round 811: divers an usherette lanternfly has shown to a seat
        public int film = -1;                                                   // round 810: the film on the drowned cinema's screen this dive
        public Dictionary<int, int> seatNear = new Dictionary<int, int>();    // diver -> looks at a row of seats
        public List<int> watched = new List<int>();                             // divers who have watched the film, this dive
        public List<int> ladybirdLucky = new List<int>();                       // round 808: divers a lucky ladybird climbed onto, this dive
        public List<int> seedsPicked = new List<int>();                         // round 805: divers who picked a sunflower head, this dive
        public Dictionary<int, int> flowerNear = new Dictionary<int, int>();  // diver -> looks at a sunflower
        public bool sunflowersUp;                                               // round 804: the sunflowers stood up, this dive
        public List<int> sunflowerTurned = new List<int>();                     // hunters the sunflowers have turned to face, this dive
        public bool pinkSeen;                                                   // round 803: the orchid armadillo's pink light seen, this dive
        public bool shedPlaced, shedKnocked;                                    // round 801: the gardener's shed, placed and knocked at, this dive
        public Dictionary<int, int> shedNear = new Dictionary<int, int>();    // diver -> looks at the shed door
        public Dictionary<int, int> benchNear = new Dictionary<int, int>();   // round 800: diver -> looks at a potting bench
        public List<int> packetTaken = new List<int>();                         // round 800: divers who took a seed packet, this dive
        public List<int> shrikePruned = new List<int>();                        // round 1573: divers the thorn shrike has pruned, this dive
        public List<int> shrikeHung = new List<int>();                          // round 1573: sunflowers the thorn shrike has hung a pruning on, this dive
        public int question = -1;                                               // round 790: the blackboard's question this dive
        public Dictionary<int, int> boardNear = new Dictionary<int, int>();   // diver -> looks at a blackboard
        public List<int> answered = new List<int>();                            // divers who have answered the question, this dive
        public List<int> washed = new List<int>();                              // round 787: divers who have had a service wash, this dive
        public Dictionary<int, int> washNear = new Dictionary<int, int>();    // diver -> looks at an opened machine, with coins
        public bool towelTaken;                                                 // round 786: a towel taken from under the dryer bear
        public Dictionary<int, int> towelNear = new Dictionary<int, int>();   // diver -> looks warm by the sleeping seal
        public bool sealWoken;                                                  // round 781: the dryer bear has been woken
        public Dictionary<int, int> dryerNear = new Dictionary<int, int>();   // diver -> looks too close to the dryer bear
        public bool mirrorsHung;                                                // round 777: the gilt mirrors are up, this dive
        public List<int> giltLooked = new List<int>();                          // divers who have looked in a gilt mirror, this dive
        public Dictionary<int, int> mirrorNear = new Dictionary<int, int>();  // diver -> looks at a mirror
        public bool whaleAsked;                                                 // round 776: the wallflower tapir has been asked to dance
        public Dictionary<int, int> whaleNear = new Dictionary<int, int>();   // diver -> looks beside the wallflower tapir
        public bool chairsSet, wallflowerCame, whaleSat;                        // 12 Dec: the little gold chairs set out; a wallflower made; the tapir sat down
        public int whaleSitBy;                                                  // the diver the wallflower tapir is coming to sit beside
        public Dictionary<int, int> satOut = new Dictionary<int, int>();      // diver -> numbers sat out on the little gold chairs
        public bool bandFound, numberAsked;                                     // 12 Dec: the band found behind the last mirror; a number asked for
        public int requestUntil;                                                // slow numbers, by request, until this tick
        public List<int> mirrorsTried = new List<int>();                        // gilt mirrors felt behind, this dive
        public Dictionary<int, int> bandNear = new Dictionary<int, int>();    // diver -> looks by the band
        public bool chandelierFell;                                             // round 774: tonight's chandelier has come down
        public int fallingId, fallAt;                                           // the chandelier creaking, and when it falls
        public int bandHour = -1;                                               // round 772: the hour of the band's last number
        public bool schoolPlay; public int playUntil;                           // round 798: the school play, this dive, and when it ends
        public bool sportsDay;                                                  // round 797: sports day has been run, this dive
        public bool parentsEvening; public int parentsUntil;                     // round 796: parents' evening, this dive, and when it ends
        public List<int> parentsMet = new List<int>();                          // round 796: divers who sat across from the headmaster
        public List<int> pupils = new List<int>();                              // round 795: hunters that learned their lesson in detention
        public bool detentionOver;                                              // round 795: detention has ended, this dive
        public List<int> crossed = new List<int>();                             // round 793: divers the lollipop elephant has seen across
        public List<int> sharkDanced = new List<int>();                         // round 771: divers a cutting-in frigatebird has danced with
        public bool liftMusic;                                                  // round 758: the tannoy's tune at eleven, this dive
        public bool bargained;                                                  // round 754: the bargain bin found, this dive
        public bool roofTea;                                                    // round 751: tea in the roof garden, this dive
        public int storeFloor;                                                  // round 750: floors gone down by escalator, this dive
        public Dictionary<int, int> stepOn = new Dictionary<int, int>();        // diver -> looks stood at an escalator
        public Dictionary<int, int> rode = new Dictionary<int, int>();          // diver -> tick they last rode one    // round 747: the wave machine has run this dive    // round 746: divers a turnstile caecilian has dealt with                                                    // round 744: the lido café has opened this dive                                              // round 743: the closing bell has rung this dive                         // round 741: divers who have blown the lifeguard's whistle this dive                            // divers who have dived this dive                                                  // 0 not yet, 1 in, 2 lifted                            // round 733: divers warned of the wrecker's false light this dive                                               // the keeper's log has this dive's entry (round 731)                                              // the lamp's beam has gone round this dive                                              // the lost luggage found this dive                                              // the line is clear this dive                                                    // round 722: the station tea room opened this dive                          // divers whose ticket the guard shark punched this dive
        public List<int> drained = new List<int>();                        // pools drained by pulling the plug sea squirt (round 644)
        public List<int> loofahed = new List<int>();                       // round 1585: divers a loofah star has scrubbed, this dive
        public int favourUntil;                                                        // round 1360: the matron's favour, bought with a token
        public bool basketLooked;                                                      // round 1359: the boiler room's lost-and-found basket, this dive
        public bool privateOpen, toldPrivate;                                          // round 1358: the bathhouse's private pool, paid for in tokens
        public bool toldBath, toldColdBath, toldMatron;                                // the drowned bathhouse (round 640)
        public int porterNight = -1;                                       // the night the porter last went round (round 632)
        public bool reported;                                              // the clerk shrimp has punched a ticket this dive (round 631)
        public int lostFinds;                                              // the lost property office's shelves (round 630)
        public bool toldKey, toldGlass;                                     // behind the aquarium's glass (round 626)
        public int labelled = -1;                                           // the diver the curator ibis labelled (round 624; the curator ray until redesign 87)
        public int toured = -1;                                             // the diver the docent took round the tanks (round 1513)
        public bool toldSnore;                                              // hidden from the turnkey in the snorer's snoring (round 1584)
        public int coins;                                                   // handfuls of coins taken from the wishing floor (round 618)
        public List<int> buckets = new List<int>();                         // well buckets that have let something down (round 618)
        public bool toldDark;                                               // a diver with the light-eater's eyes went unseen (round 617)
        public List<int> heard = new List<int>();                           // salt pillars that have spoken (round 611)
        public List<int> chipped = new List<int>();                         // salt pillars already chipped (round 610)
        public List<int> licked = new List<int>();                          // salt pillars a sea hare has licked smooth again (round 1606)
        public List<int> jars = new List<int>();                            // dressers that have given up their sealed jar (round 609)
        public List<int> cards = new List<int>();                           // dressers whose recipe card has been found (round 607)
        public int cookWatcher = -1, cookWatched;                          // round 1420: who is watching the pale cook from a distance, and for how many looks
        public bool cookFollowed;                                           // ... and the larder door has opened, this dive
        public List<int> ladleTasted = new List<int>();                     // round 1496: divers a ladle shoveler gave a taste, this dive
        public bool potPutRight;                                            // ... and a good cook has told it what the pot wanted
        public int plateNight = -1;                                         // the drowned kitchen's night shift (round 606)
        public int scullionSeen = -1, sweptAt = -1;                         // round 1586: tick the scullions were last seen out at night, and tick their sweepings were last found
        public List<int> lookedInto = new List<int>();                      // divers the open eye has looked into (round 602)
        public int grown;                                                   // how many of them have grown up this dive

        public PitMapMemory(Map map) : base(map) { }

        public static PitMapMemory Of(Map map) { return map == null ? null : map.GetComponent<PitMapMemory>(); }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref tried, "osTried", LookMode.Value);
            Scribe_Collections.Look(ref ticking, "osTicking", LookMode.Value, LookMode.Value);
            Scribe_Collections.Look(ref looked, "osLooked", LookMode.Value, LookMode.Value);
            Scribe_Values.Look(ref heap, "osHeap", IntVec3.Invalid);
            Scribe_Values.Look(ref toldTidy, "osToldTidy", false);
            Scribe_Values.Look(ref warnedTrigger, "osWarnedTrigger", false);
            Scribe_Values.Look(ref marchTo, "osMarchTo", IntVec3.Invalid);
            Scribe_Values.Look(ref marchNight, "osMarchNight", -1);
            Scribe_Values.Look(ref marchTold, "osMarchTold", -1);
            Scribe_Collections.Look(ref hatched, "osHatched", LookMode.Value, LookMode.Value);
            Scribe_Values.Look(ref grown, "osGrown", 0);
            Scribe_Collections.Look(ref gazed, "osGazed", LookMode.Value, LookMode.Value);
            Scribe_Values.Look(ref toldBubbles, "osToldBubbles", false);
            Scribe_Collections.Look(ref nested, "osNested", LookMode.Value);
            Scribe_Collections.Look(ref picked, "osPicked", LookMode.Value);
            Scribe_Collections.Look(ref wardensDead, "osWardensDead", LookMode.Value);
            if (wardensDead == null) wardensDead = new List<int>();
            Scribe_Collections.Look(ref unguarded, "osUnguarded", LookMode.Value);
            if (unguarded == null) unguarded = new List<int>();
            Scribe_Values.Look(ref stripAfter, "osStripAfter", 0);
            Scribe_Values.Look(ref toldEggs, "osToldEggs", false);
            Scribe_Values.Look(ref toldHatch, "osToldHatch", false);
            Scribe_Collections.Look(ref brooding, "osBrooding", LookMode.Value, LookMode.Value);
            if (brooding == null) brooding = new Dictionary<int, int>();
            Scribe_Values.Look(ref toldBrood, "osToldBrood", false);
            Scribe_Values.Look(ref concertUntil, "osConcertUntil", -1);
            Scribe_Values.Look(ref nextConcert, "osNextConcert", 0);
            Scribe_Collections.Look(ref inspired, "osInspired", LookMode.Value);
            Scribe_Values.Look(ref lostNote, "osLostNote", -1);
            Scribe_Values.Look(ref lostNoteHum, "osLostNoteHum", 0);
            Scribe_Values.Look(ref lostNotePicked, "osLostNotePicked", false);
            Scribe_Values.Look(ref lostNoteTold, "osLostNoteTold", false);
            Scribe_Values.Look(ref lostNoteFound, "osLostNoteFound", false);
            Scribe_Collections.Look(ref mirrorGaze, "osMirrorGaze", LookMode.Value, LookMode.Value);
            if (mirrorGaze == null) mirrorGaze = new Dictionary<int, int>();
            Scribe_Collections.Look(ref mirrorLooked, "osMirrorLooked", LookMode.Value);
            if (mirrorLooked == null) mirrorLooked = new List<int>();
            Scribe_Collections.Look(ref lookedInto, "osLookedInto", LookMode.Value);
            Scribe_Values.Look(ref plateNight, "osPlateNight", -1);
            Scribe_Values.Look(ref scullionSeen, "osScullionSeen", -1);
            Scribe_Values.Look(ref sweptAt, "osSweptAt", -1);
            Scribe_Values.Look(ref cookWatcher, "osCookWatcher", -1);
            Scribe_Values.Look(ref cookWatched, "osCookWatched", 0);
            Scribe_Values.Look(ref cookFollowed, "osCookFollowed", false);
            Scribe_Collections.Look(ref ladleTasted, "osLadleTasted", LookMode.Value);
            if (ladleTasted == null) ladleTasted = new List<int>();
            Scribe_Values.Look(ref potPutRight, "osPotPutRight", false);
            Scribe_Values.Look(ref shelved, "osShelved", false);
            Scribe_Collections.Look(ref cards, "osCards", LookMode.Value);
            Scribe_Collections.Look(ref jars, "osJars", LookMode.Value);
            Scribe_Collections.Look(ref chipped, "osChipped", LookMode.Value);
            Scribe_Collections.Look(ref licked, "osLicked", LookMode.Value);
            Scribe_Collections.Look(ref heard, "osHeard", LookMode.Value);
            Scribe_Values.Look(ref toldDark, "osToldDark", false);
            Scribe_Values.Look(ref coins, "osCoins", 0);
            Scribe_Values.Look(ref fedDay, "osFedDay", -1);
            Scribe_Values.Look(ref toldTank, "osToldTank", false);
            Scribe_Values.Look(ref labelled, "osLabelled", -1);
            Scribe_Values.Look(ref toured, "osDocentToured", -1);
            Scribe_Values.Look(ref toldSnore, "osToldSnore", false);
            Scribe_Values.Look(ref toldKey, "osToldKey", false);
            Scribe_Values.Look(ref toldGlass, "osToldGlass", false);
            Scribe_Values.Look(ref lostFinds, "osLostFinds", 0);
            Scribe_Values.Look(ref reported, "osLostReported", false);
            Scribe_Values.Look(ref porterNight, "osPorterNight", -1);
            Scribe_Values.Look(ref toldBath, "osToldBath", false);
            Scribe_Values.Look(ref privateOpen, "osPrivateOpen", false);
            Scribe_Values.Look(ref basketLooked, "osBasketLooked", false);
            Scribe_Values.Look(ref favourUntil, "osFavourUntil", 0);
            Scribe_Values.Look(ref toldPrivate, "osToldPrivate", false);
            Scribe_Values.Look(ref toldColdBath, "osToldColdBath", false);
            Scribe_Values.Look(ref toldMatron, "osToldMatron", false);
            Scribe_Values.Look(ref knocks, "osKnocks", 0);
            Scribe_Values.Look(ref baked, "osBaked", 0);
            Scribe_Values.Look(ref stokerNight, "osStokerNight", -1);
            Scribe_Values.Look(ref hotUntil, "osHotUntil", 0);
            Scribe_Values.Look(ref toldStage, "osToldStage", false);
            Scribe_Values.Look(ref toldGhostLight, "osToldGhostLight", false);
            Scribe_Values.Look(ref understudyWatched, "osUnderstudyWatched", 0);
            Scribe_Values.Look(ref understudyApplauded, "osUnderstudyApplauded", -1);
            Scribe_Values.Look(ref understudyStepped, "osUnderstudyStepped", false);
            Scribe_Values.Look(ref guestsCame, "osGuestsCame", false);
            Scribe_Values.Look(ref understudyWentOn, "osUnderstudyWentOn", false);
            Scribe_Collections.Look(ref trayed, "osTrayed", LookMode.Value);
            if (trayed == null) trayed = new List<int>();
            Scribe_Collections.Look(ref understudyKnew, "osUnderstudyKnew", LookMode.Value);
            if (understudyKnew == null) understudyKnew = new List<int>();
            Scribe_Collections.Look(ref bowed, "osBowed", LookMode.Value);
            Scribe_Collections.Look(ref programmed, "osProgrammed", LookMode.Value);
            if (programmed == null) programmed = new List<int>();
            Scribe_Values.Look(ref toldProgramme, "osToldProgramme", false);
            Scribe_Values.Look(ref intervalDay, "osIntervalDay", -1);
            Scribe_Values.Look(ref bellDay, "osBellDay", -1);
            Scribe_Collections.Look(ref iced, "osIced", LookMode.Value);
            if (iced == null) iced = new List<int>();
            Scribe_Collections.Look(ref ghosted, "osGhosted", LookMode.Value);
            if (ghosted == null) ghosted = new List<int>();
            Scribe_Collections.Look(ref footlit, "osFootlit", LookMode.Value);
            if (footlit == null) footlit = new List<int>();
            Scribe_Collections.Look(ref footLooks, "osFootLooks", LookMode.Value, LookMode.Value);
            if (footLooks == null) footLooks = new Dictionary<int, int>();
            Scribe_Values.Look(ref toldGhosts, "osToldGhosts", false);
            if (bowed == null) bowed = new List<int>();
            Scribe_Collections.Look(ref ovation, "osOvation", LookMode.Value);
            if (ovation == null) ovation = new List<int>();
            Scribe_Collections.Look(ref encored, "osEncored", LookMode.Value);
            if (encored == null) encored = new List<int>();
            Scribe_Collections.Look(ref onStage, "osOnStage", LookMode.Value, LookMode.Value);
            if (onStage == null) onStage = new Dictionary<int, int>();
            Scribe_Values.Look(ref wound, "osWound", 0);
            Scribe_Values.Look(ref strikes, "osStrikes", 0);
            Scribe_Values.Look(ref unwound, "osUnwound", 0);
            Scribe_Values.Look(ref unwinds, "osUnwinds", 0);
            Scribe_Values.Look(ref cuckooHour, "osCuckooHour", -1);
            Scribe_Values.Look(ref toldWinding, "osToldWinding", false);
            Scribe_Values.Look(ref grandfatherGave, "osGrandfatherGave", false);
            Scribe_Values.Look(ref eveningUntil, "osEveningUntil", 0);
            Scribe_Collections.Look(ref swung, "osSwung", LookMode.Value, LookMode.Value);
            if (swung == null) swung = new Dictionary<int, int>();
            Scribe_Collections.Look(ref mesmerised, "osMesmerised", LookMode.Value);
            if (mesmerised == null) mesmerised = new List<int>();
            Scribe_Collections.Look(ref gazing, "osGazing", LookMode.Value, LookMode.Value);
            if (gazing == null) gazing = new Dictionary<int, int>();
            Scribe_Collections.Look(ref charting, "osCharting", LookMode.Value);
            if (charting == null) charting = new List<int>();
            Scribe_Values.Look(ref toldStars, "osToldStars", false);
            Scribe_Values.Look(ref toldAstronomer, "osToldAstronomer", false);
            Scribe_Values.Look(ref toldEclipse, "osToldEclipse", false);
            Scribe_Values.Look(ref cometWished, "osCometWished", false);
            Scribe_Values.Look(ref toldLens, "osToldLens", false);
            Scribe_Values.Look(ref rayCopied, "osRayCopied", false);
            Scribe_Collections.Look(ref rocking, "osRocking", LookMode.Value, LookMode.Value);
            if (rocking == null) rocking = new Dictionary<int, int>();
            Scribe_Collections.Look(ref rocked, "osRocked", LookMode.Value);
            if (rocked == null) rocked = new List<int>();
            Scribe_Values.Look(ref toldNursery, "osToldNursery", false);
            Scribe_Values.Look(ref blanketTaken, "osBlanketTaken", false);
            Scribe_Values.Look(ref toldNursemaid, "osToldNursemaid", false);
            Scribe_Values.Look(ref toldShy, "osToldShy", false);
            Scribe_Values.Look(ref toldMobile, "osToldMobile", false);
            Scribe_Collections.Look(ref tuneHeard, "osTuneHeard", LookMode.Value);
            if (tuneHeard == null) tuneHeard = new List<int>();
            Scribe_Values.Look(ref toldTune, "osToldTune", false);
            Scribe_Collections.Look(ref rattledFor, "osRattledFor", LookMode.Value);
            if (rattledFor == null) rattledFor = new List<int>();
            Scribe_Values.Look(ref toldRattle, "osToldRattle", false);
            Scribe_Collections.Look(ref sorting, "osSorting", LookMode.Value, LookMode.Value);
            if (sorting == null) sorting = new Dictionary<int, int>();
            Scribe_Collections.Look(ref sortedHoles, "osSortedHoles", LookMode.Value);
            if (sortedHoles == null) sortedHoles = new List<int>();
            Scribe_Values.Look(ref toldPost, "osToldPost", false);
            Scribe_Values.Look(ref postedHere, "osPostedHere", false);
            Scribe_Collections.Look(ref postmasterGave, "osPostmasterGave", LookMode.Value);
            if (postmasterGave == null) postmasterGave = new List<int>();
            Scribe_Collections.Look(ref inkFollow, "osInkFollow", LookMode.Value, LookMode.Value);
            if (inkFollow == null) inkFollow = new Dictionary<int, int>();
            Scribe_Collections.Look(ref fortuned, "osFortuned", LookMode.Value);
            if (fortuned == null) fortuned = new List<int>();
            Scribe_Collections.Look(ref musselNear, "osMusselNear", LookMode.Value, LookMode.Value);
            if (musselNear == null) musselNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref musselOpened, "osMusselOpened", LookMode.Value);
            if (musselOpened == null) musselOpened = new List<int>();
            Scribe_Collections.Look(ref readHand, "osReadHand", LookMode.Value);
            Scribe_Values.Look(ref scalesPlaced, "osScalesPlaced", false);
            Scribe_Values.Look(ref deadDoorPlaced, "osDeadDoorPlaced", false);
            Scribe_Values.Look(ref deadOpened, "osDeadOpened", false);
            Scribe_Values.Look(ref toldDeadDoor, "osToldDeadDoor", false);
            Scribe_Values.Look(ref toldCancelled, "osToldCancelled", false);
            Scribe_Values.Look(ref sweptMenagerie, "osSweptMenagerie", false);
            Scribe_Values.Look(ref pedlarCame, "osPedlarCame", false);
            Scribe_Values.Look(ref bottleBobbed, "osBottleBobbed", false);
            Scribe_Values.Look(ref faceStood, "osFaceStood", false);
            Scribe_Values.Look(ref blazed, "osBlazed", false);
            Scribe_Values.Look(ref sawHome, "osSawHome", false);
            Scribe_Values.Look(ref lookedBelow, "osLookedBelow", false);
            Scribe_Values.Look(ref conjoined, "osConjoined", false);
            Scribe_Values.Look(ref jumboHome, "osJumboHome", false);
            Scribe_Values.Look(ref shutIn, "osShutIn", false);
            Scribe_Values.Look(ref wheelShown, "osWheelShown", false);
            Scribe_Values.Look(ref sceneryBought, "osSceneryBought", false);
            Scribe_Values.Look(ref blazeUntil, "osBlazeUntil", 0);
            Scribe_Collections.Look(ref deadNear, "osDeadNear", LookMode.Value, LookMode.Value);
            if (deadNear == null) deadNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref scalesNear, "osScalesNear", LookMode.Value, LookMode.Value);
            if (scalesNear == null) scalesNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref posted, "osParcelPosted", LookMode.Value);
            if (posted == null) posted = new List<int>();
            if (readHand == null) readHand = new List<int>();
            Scribe_Collections.Look(ref riding, "osRiding", LookMode.Value, LookMode.Value);
            if (riding == null) riding = new Dictionary<int, int>();
            Scribe_Collections.Look(ref ridden, "osRidden", LookMode.Value);
            if (ridden == null) ridden = new List<int>();
            Scribe_Values.Look(ref toldFair, "osToldFair", false);
            Scribe_Values.Look(ref toldFairWinter, "osToldFairWinter", false);
            Scribe_Values.Look(ref toldCalliope, "osToldCalliope", false);
            Scribe_Values.Look(ref tunes, "osTunes", 0);
            Scribe_Collections.Look(ref ghostFollow, "osGhostFollow", LookMode.Value, LookMode.Value);
            if (ghostFollow == null) ghostFollow = new Dictionary<int, int>();
            Scribe_Collections.Look(ref ghostRode, "osGhostRode", LookMode.Value);
            if (ghostRode == null) ghostRode = new List<int>();
            Scribe_Collections.Look(ref jumped, "osJumped", LookMode.Value);
            if (jumped == null) jumped = new List<int>();
            Scribe_Collections.Look(ref mirrored, "osMirrored", LookMode.Value);
            if (mirrored == null) mirrored = new List<int>();
            Scribe_Collections.Look(ref bumped, "osBumped", LookMode.Value);
            if (bumped == null) bumped = new List<int>();
            Scribe_Collections.Look(ref bumpedBack, "osBumpedBack", LookMode.Value);
            if (bumpedBack == null) bumpedBack = new List<int>();
            Scribe_Collections.Look(ref throwing, "osThrowing", LookMode.Value, LookMode.Value);
            if (throwing == null) throwing = new Dictionary<int, int>();
            Scribe_Collections.Look(ref hooplaWon, "osHooplaWon", LookMode.Value);
            if (hooplaWon == null) hooplaWon = new List<int>();
            Scribe_Collections.Look(ref strongman, "osStrongman", LookMode.Value);
            if (strongman == null) strongman = new List<int>();
            Scribe_Collections.Look(ref shied, "osCoconutShy", LookMode.Value);
            if (shied == null) shied = new List<int>();
            Scribe_Collections.Look(ref unlocking, "osUnlocking", LookMode.Value, LookMode.Value);
            if (unlocking == null) unlocking = new Dictionary<int, int>();
            Scribe_Collections.Look(ref opened, "osOpened", LookMode.Value);
            if (opened == null) opened = new List<int>();
            Scribe_Values.Look(ref toldMenagerie, "osToldMenagerie", false);
            Scribe_Values.Look(ref toldJumbo, "osToldJumbo", false);
            Scribe_Values.Look(ref jumboLay, "osJumboLay", false);
            Scribe_Values.Look(ref encore, "osEncore", false);
            Scribe_Values.Look(ref stoopTold, "osStoopTold", false);
            Scribe_Values.Look(ref stoopCoverTold, "osStoopCoverTold", false);
            Scribe_Values.Look(ref cornRattled, "osCornRattled", false);
            Scribe_Values.Look(ref dodoHomed, "osDodoHomed", false);
            Scribe_Values.Look(ref wordSentHome, "osWordSentHome", false);
            Scribe_Collections.Look(ref patting, "osPatting", LookMode.Value, LookMode.Value);
            if (patting == null) patting = new Dictionary<int, int>();
            Scribe_Collections.Look(ref patted, "osPatted", LookMode.Value);
            if (patted == null) patted = new List<int>();
            Scribe_Collections.Look(ref grabbedBar, "osGrabbedBar", LookMode.Value);
            if (grabbedBar == null) grabbedBar = new List<int>();
            Scribe_Values.Look(ref toldEscape, "osToldEscape", false);
            Scribe_Collections.Look(ref keeperFollow, "osKeeperFollow", LookMode.Value, LookMode.Value);
            if (keeperFollow == null) keeperFollow = new Dictionary<int, int>();
            Scribe_Values.Look(ref keeperCage, "osKeeperCage", -1);
            Scribe_Values.Look(ref manEaterCage, "osManEaterCage", -1);
            Scribe_Values.Look(ref shutManEater, "osShutManEater", false);
            Scribe_Values.Look(ref manEaterAt, "osManEaterAt", 0);
            Scribe_Collections.Look(ref fedShark, "osFedShark", LookMode.Value);
            if (fedShark == null) fedShark = new List<int>();
            Scribe_Collections.Look(ref threwPeanut, "osThrewPeanut", LookMode.Value);
            if (threwPeanut == null) threwPeanut = new List<int>();
            Scribe_Collections.Look(ref boardReading, "osBoardReading", LookMode.Value, LookMode.Value);
            if (boardReading == null) boardReading = new Dictionary<int, int>();
            Scribe_Collections.Look(ref boardRead, "osBoardRead", LookMode.Value);
            if (boardRead == null) boardRead = new List<int>();
            Scribe_Values.Look(ref trainHour, "osTrainHour", -1);
            Scribe_Values.Look(ref trainCame, "osTrainCame", false);
            Scribe_Values.Look(ref trainHeld, "osTrainHeld", false);
            Scribe_Values.Look(ref heldGone, "osHeldGone", false);
            Scribe_Values.Look(ref catWaited, "osCatWaited", false);
            Scribe_Collections.Look(ref trainSeen, "osTrainSeen", LookMode.Value);
            if (trainSeen == null) trainSeen = new List<int>();
            Scribe_Collections.Look(ref porterNear, "osPorterNear", LookMode.Value, LookMode.Value);
            if (porterNear == null) porterNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref ticketGiven, "osTicketGiven", LookMode.Value);
            if (ticketGiven == null) ticketGiven = new List<int>();
            Scribe_Values.Look(ref teaUp, "osTeaUp", false);
            Scribe_Collections.Look(ref signalNear, "osSignalNear", LookMode.Value, LookMode.Value);
            if (signalNear == null) signalNear = new Dictionary<int, int>();
            Scribe_Values.Look(ref signalGreen, "osSignalGreen", false);
            Scribe_Values.Look(ref firstRay, "osFirstRay", -1);
            Scribe_Values.Look(ref mailHour, "osMailHour", -1);
            Scribe_Values.Look(ref mailSet, "osMailSet", false);
            Scribe_Values.Look(ref mailCame, "osMailCame", false);
            Scribe_Collections.Look(ref lampFollow, "osLampFollow", LookMode.Value, LookMode.Value);
            if (lampFollow == null) lampFollow = new Dictionary<int, int>();
            Scribe_Values.Look(ref trunkFound, "osTrunkFound", false);
            Scribe_Collections.Look(ref stairDown, "osStairDown", LookMode.Value, LookMode.Value);
            if (stairDown == null) stairDown = new Dictionary<int, int>();
            Scribe_Collections.Look(ref sawLamp, "osSawLamp", LookMode.Value);
            if (sawLamp == null) sawLamp = new List<int>();
            Scribe_Values.Look(ref lampDazzled, "osLampDazzled", false);
            Scribe_Values.Look(ref lampLogged, "osLampLogged", false);
            Scribe_Collections.Look(ref keeperNear, "osKeeperNear", LookMode.Value, LookMode.Value);
            if (keeperNear == null) keeperNear = new Dictionary<int, int>();
            Scribe_Values.Look(ref wickTrimmed, "osWickTrimmed", false);
            Scribe_Values.Look(ref beamHour, "osBeamHour", -1);
            Scribe_Values.Look(ref fogHour, "osFogHour", -1);
            Scribe_Values.Look(ref fogState, "osFogState", 0);
            Scribe_Values.Look(ref fogLost, "osFogLost", false);
            Scribe_Collections.Look(ref eelNear, "osEelNear", LookMode.Value, LookMode.Value);
            if (eelNear == null) eelNear = new Dictionary<int, int>();
            Scribe_Values.Look(ref stepsCounted, "osStepsCounted", false);
            Scribe_Values.Look(ref poolsLaid, "osPoolsLaid", false);
            Scribe_Collections.Look(ref boardStand, "osBoardStand", LookMode.Value, LookMode.Value);
            if (boardStand == null) boardStand = new Dictionary<int, int>();
            Scribe_Values.Look(ref lidoClosed, "osLidoClosed", false);
            Scribe_Values.Look(ref firstIn, "osFirstIn", false);
            Scribe_Values.Look(ref iceUp, "osIceUp", false);
            Scribe_Collections.Look(ref rayNear, "osRayNear", LookMode.Value, LookMode.Value);
            if (rayNear == null) rayNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref chlorinated, "osChlorinated", LookMode.Value);
            if (chlorinated == null) chlorinated = new List<int>();
            Scribe_Collections.Look(ref turnstiled, "osTurnstiled", LookMode.Value);
            if (turnstiled == null) turnstiled = new List<int>();
            Scribe_Collections.Look(ref chairSat, "osChairSat", LookMode.Value);
            if (chairSat == null) chairSat = new List<int>();
            Scribe_Collections.Look(ref poolFeet, "osPoolFeet", LookMode.Value);
            if (poolFeet == null) poolFeet = new List<int>();
            Scribe_Collections.Look(ref hutChanged, "osHutChanged", LookMode.Value);
            if (hutChanged == null) hutChanged = new List<int>();
            Scribe_Collections.Look(ref lounged, "osLounged", LookMode.Value);
            if (lounged == null) lounged = new List<int>();
            Scribe_Collections.Look(ref loungeNear, "osLoungeNear", LookMode.Value, LookMode.Value);
            if (loungeNear == null) loungeNear = new Dictionary<int, int>();
            Scribe_Values.Look(ref wavesOn, "osWavesOn", false);
            Scribe_Values.Look(ref storeFloor, "osStoreFloor", 0);
            Scribe_Values.Look(ref roofTea, "osRoofTea", false);
            Scribe_Values.Look(ref bargained, "osBargained", false);
            Scribe_Values.Look(ref liftMusic, "osLiftMusic", false);
            Scribe_Collections.Look(ref skyNear, "osSkyNear", LookMode.Value, LookMode.Value);
            if (skyNear == null) skyNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref skyRead, "osSkyRead", LookMode.Value);
            if (skyRead == null) skyRead = new List<int>();
            Scribe_Collections.Look(ref danceNear, "osDanceNear", LookMode.Value, LookMode.Value);
            if (danceNear == null) danceNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref danced, "osDanced", LookMode.Value);
            if (danced == null) danced = new List<int>();
            Scribe_Collections.Look(ref sharkDanced, "osSharkDanced", LookMode.Value);
            if (sharkDanced == null) sharkDanced = new List<int>();
            Scribe_Collections.Look(ref crossed, "osCrossed", LookMode.Value);
            if (crossed == null) crossed = new List<int>();
            Scribe_Collections.Look(ref pupils, "osPupils", LookMode.Value);
            if (pupils == null) pupils = new List<int>();
            Scribe_Values.Look(ref detentionOver, "osDetentionOver", false);
            Scribe_Values.Look(ref parentsEvening, "osParentsEvening", false);
            Scribe_Values.Look(ref sportsDay, "osSportsDay", false);
            Scribe_Values.Look(ref schoolPlay, "osSchoolPlay", false);
            Scribe_Values.Look(ref playUntil, "osPlayUntil", 0);
            Scribe_Values.Look(ref parentsUntil, "osParentsUntil", 0);
            Scribe_Collections.Look(ref parentsMet, "osParentsMet", LookMode.Value);
            if (parentsMet == null) parentsMet = new List<int>();
            Scribe_Values.Look(ref bandHour, "osBandHour", -1);
            Scribe_Values.Look(ref chandelierFell, "osChandelierFell", false);
            Scribe_Values.Look(ref whaleAsked, "osWhaleAsked", false);
            Scribe_Values.Look(ref mirrorsHung, "osMirrorsHung", false);
            Scribe_Values.Look(ref chairsSet, "osChairsSet", false);
            Scribe_Values.Look(ref wallflowerCame, "osWallflowerCame", false);
            Scribe_Values.Look(ref whaleSat, "osWhaleSat", false);
            Scribe_Values.Look(ref whaleSitBy, "osWhaleSitBy", 0);
            Scribe_Collections.Look(ref satOut, "osSatOut", LookMode.Value, LookMode.Value);
            if (satOut == null) satOut = new Dictionary<int, int>();
            Scribe_Values.Look(ref bandFound, "osBandFound", false);
            Scribe_Values.Look(ref numberAsked, "osNumberAsked", false);
            Scribe_Values.Look(ref requestUntil, "osRequestUntil", 0);
            Scribe_Collections.Look(ref mirrorsTried, "osMirrorsTried", LookMode.Value);
            if (mirrorsTried == null) mirrorsTried = new List<int>();
            Scribe_Collections.Look(ref bandNear, "osBandNear", LookMode.Value, LookMode.Value);
            if (bandNear == null) bandNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref machineNear, "osMachineNear", LookMode.Value, LookMode.Value);
            if (machineNear == null) machineNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref machinesOpened, "osMachinesOpened", LookMode.Value);
            if (machinesOpened == null) machinesOpened = new List<int>();
            Scribe_Collections.Look(ref spinWatchNear, "osSpinWatchNear", LookMode.Value, LookMode.Value);
            if (spinWatchNear == null) spinWatchNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref spinWatched, "osSpinWatched", LookMode.Value);
            if (spinWatched == null) spinWatched = new List<int>();
            Scribe_Values.Look(ref sealWoken, "osSealWoken", false);
            Scribe_Values.Look(ref towelTaken, "osTowelTaken", false);
            Scribe_Values.Look(ref question, "osQuestion", -1);
            Scribe_Collections.Look(ref benchNear, "osBenchNear", LookMode.Value, LookMode.Value);
            Scribe_Values.Look(ref shedPlaced, "osShedPlaced", false);
            Scribe_Values.Look(ref pinkSeen, "osPinkSeen", false);
            Scribe_Values.Look(ref sunflowersUp, "osSunflowersUp", false);
            Scribe_Collections.Look(ref seedsPicked, "osSeedsPicked", LookMode.Value);
            Scribe_Collections.Look(ref ladybirdLucky, "osLadybirdLucky", LookMode.Value);
            Scribe_Values.Look(ref film, "osFilm", -1);
            Scribe_Values.Look(ref interval, "osInterval", false);
            Scribe_Values.Look(ref reelChanged, "osReelChanged", false);
            Scribe_Values.Look(ref reelWanted, "osReelWanted", -1);
            Scribe_Values.Look(ref lateShow, "osLateShow", false);
            Scribe_Collections.Look(ref whaleWatched, "osWhaleWatched", LookMode.Value);
            Scribe_Collections.Look(ref popcorn, "osPopcorn", LookMode.Value);
            Scribe_Values.Look(ref newsreel, "osNewsreel", false);
            Scribe_Collections.Look(ref shelfNear, "osShelfNear", LookMode.Value, LookMode.Value);
            if (shelfNear == null) shelfNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref toyWound, "osToyWound", LookMode.Value);
            Scribe_Values.Look(ref horsePlaced, "osHorsePlaced", false);
            Scribe_Values.Look(ref dollsPlaced, "osDollsPlaced", false);
            Scribe_Values.Look(ref teddyPicked, "osTeddyPicked", false);
            Scribe_Collections.Look(ref jackSprung, "osJackSprung", LookMode.Value);
            Scribe_Collections.Look(ref nutcracking, "osNutcracking", LookMode.Value, LookMode.Value);
            if (nutcracking == null) nutcracking = new Dictionary<int, int>();
            Scribe_Collections.Look(ref nutFed, "osNutFed", LookMode.Value);
            Scribe_Collections.Look(ref escorted, "osEscorted", LookMode.Value, LookMode.Value);
            if (escorted == null) escorted = new Dictionary<int, int>();
            Scribe_Collections.Look(ref escortGiven, "osEscortGiven", LookMode.Value);
            Scribe_Values.Look(ref fortunePlaced, "osFortunePlaced", false);
            Scribe_Values.Look(ref clawPlaced, "osClawPlaced", false);
            Scribe_Collections.Look(ref clawNear, "osClawNear", LookMode.Value, LookMode.Value);
            if (clawNear == null) clawNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref clawGoes, "osClawGoes", LookMode.Value, LookMode.Value);
            if (clawGoes == null) clawGoes = new Dictionary<int, int>();
            Scribe_Collections.Look(ref clawWon, "osClawWon", LookMode.Value);
            if (clawWon == null) clawWon = new List<int>();
            Scribe_Collections.Look(ref puppetOn, "osPuppetOn", LookMode.Value, LookMode.Value);
            if (puppetOn == null) puppetOn = new Dictionary<int, int>();
            Scribe_Collections.Look(ref puppetSince, "osPuppetSince", LookMode.Value, LookMode.Value);
            if (puppetSince == null) puppetSince = new Dictionary<int, int>();
            Scribe_Collections.Look(ref puppeted, "osPuppeted", LookMode.Value);
            if (puppeted == null) puppeted = new List<int>();
            Scribe_Collections.Look(ref topNear, "osTopNear", LookMode.Value, LookMode.Value);
            if (topNear == null) topNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref topWatched, "osTopWatched", LookMode.Value);
            if (topWatched == null) topWatched = new List<int>();
            Scribe_Collections.Look(ref marbled, "osMarbled", LookMode.Value);
            Scribe_Collections.Look(ref ovenNear, "osOvenNear", LookMode.Value, LookMode.Value);
            if (ovenNear == null) ovenNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref ovenOpened, "osOvenOpened", LookMode.Value);
            Scribe_Collections.Look(ref ovenRising, "osOvenRising", LookMode.Value, LookMode.Value);
            if (ovenRising == null) ovenRising = new Dictionary<int, int>();
            Scribe_Values.Look(ref cakeCut, "osCakeCut", false);
            Scribe_Collections.Look(ref cameraNear, "osCameraNear", LookMode.Value, LookMode.Value);
            if (cameraNear == null) cameraNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref satForPortrait, "osSatForPortrait", LookMode.Value);
            Scribe_Collections.Look(ref flashGone, "osFlashGone", LookMode.Value);
            Scribe_Collections.Look(ref photoFixed, "osPhotoFixed", LookMode.Value);
            Scribe_Collections.Look(ref trayShown, "osTrayShown", LookMode.Value);
            if (trayShown == null) trayShown = new List<int>();
            Scribe_Collections.Look(ref sepiaSeen, "osSepiaSeen", LookMode.Value);
            Scribe_Values.Look(ref groupTaken, "osGroupTaken", false);
            Scribe_Values.Look(ref shutterUntil, "osShutterUntil", 0);
            Scribe_Collections.Look(ref sepiaFaded, "osSepiaFaded", LookMode.Value);
            Scribe_Collections.Look(ref negativeTurned, "osNegativeTurned", LookMode.Value);
            Scribe_Collections.Look(ref deskNear, "osDeskNear", LookMode.Value, LookMode.Value);
            if (deskNear == null) deskNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref bellRungFor, "osBellRungFor", LookMode.Value);
            Scribe_Collections.Look(ref roomServed, "osRoomServed", LookMode.Value);
            Scribe_Collections.Look(ref turnedDown, "osTurnedDown", LookMode.Value);
            if (turnedDown == null) turnedDown = new List<int>();
            Scribe_Collections.Look(ref dndHung, "osDndHung", LookMode.Value, LookMode.Value);
            if (dndHung == null) dndHung = new Dictionary<int, int>();
            Scribe_Collections.Look(ref sleptAsGuest, "osSleptAsGuest", LookMode.Value);
            if (sleptAsGuest == null) sleptAsGuest = new List<int>();
            Scribe_Collections.Look(ref sleptWell, "osSleptWell", LookMode.Value);
            if (sleptWell == null) sleptWell = new List<int>();
            Scribe_Collections.Look(ref sleepwalked, "osSleepwalked", LookMode.Value);
            if (sleepwalked == null) sleepwalked = new List<int>();
            Scribe_Collections.Look(ref sleepwalkTo, "osSleepwalkTo", LookMode.Value, LookMode.Value);
            if (sleepwalkTo == null) sleepwalkTo = new Dictionary<int, int>();
            Scribe_Collections.Look(ref deskLeft, "osDeskLeft", LookMode.Value);
            if (deskLeft == null) deskLeft = new List<int>();
            Scribe_Collections.Look(ref rangTwice, "osRangTwice", LookMode.Value);
            if (rangTwice == null) rangTwice = new List<int>();
            Scribe_Collections.Look(ref doorHeld, "osDoorHeld", LookMode.Value);
            if (doorHeld == null) doorHeld = new List<int>();
            Scribe_Collections.Look(ref doorSpun, "osDoorSpun", LookMode.Value, LookMode.Value);
            if (doorSpun == null) doorSpun = new Dictionary<int, int>();
            Scribe_Values.Look(ref honeymooned, "osHoneymooned", false);
            Scribe_Collections.Look(ref holidayMood, "osHolidayMood", LookMode.Value);
            if (holidayMood == null) holidayMood = new List<int>();
            Scribe_Collections.Look(ref luggageGiven, "osLuggageGiven", LookMode.Value);
            if (luggageGiven == null) luggageGiven = new List<int>();
            Scribe_Collections.Look(ref counterNear, "osCounterNear", LookMode.Value, LookMode.Value);
            if (counterNear == null) counterNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref skatesFor, "osSkatesFor", LookMode.Value);
            if (skatesFor == null) skatesFor = new List<int>();
            Scribe_Values.Look(ref couplesSkated, "osCouplesSkated", false);
            Scribe_Collections.Look(ref outskated, "osOutskated", LookMode.Value);
            if (outskated == null) outskated = new List<int>();
            Scribe_Collections.Look(ref lapUntil, "osLapUntil", LookMode.Value, LookMode.Value);
            if (lapUntil == null) lapUntil = new Dictionary<int, int>();
            Scribe_Collections.Look(ref keyTightened, "osKeyTightened", LookMode.Value);
            if (keyTightened == null) keyTightened = new List<int>();
            Scribe_Collections.Look(ref songPlayed, "osSongPlayed", LookMode.Value);
            if (songPlayed == null) songPlayed = new List<int>();
            Scribe_Values.Look(ref hokeyDone, "osHokeyDone", false);
            Scribe_Values.Look(ref hokeyUntil, "osHokeyUntil", 0);
            Scribe_Collections.Look(ref raced, "osRaced", LookMode.Value);
            if (raced == null) raced = new List<int>();
            Scribe_Collections.Look(ref rinkLast, "osRinkLast", LookMode.Value, LookMode.Value);
            if (rinkLast == null) rinkLast = new Dictionary<int, int>();
            Scribe_Collections.Look(ref rinkWay, "osRinkWay", LookMode.Value, LookMode.Value);
            if (rinkWay == null) rinkWay = new Dictionary<int, int>();
            Scribe_Collections.Look(ref wrongWay, "osWrongWay", LookMode.Value);
            if (wrongWay == null) wrongWay = new List<int>();
            Scribe_Values.Look(ref mirrorballDanced, "osMirrorballDanced", false);
            Scribe_Collections.Look(ref tubNear, "osTubNear", LookMode.Value, LookMode.Value);
            if (tubNear == null) tubNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref scoopFor, "osScoopFor", LookMode.Value);
            if (scoopFor == null) scoopFor = new List<int>();
            Scribe_Collections.Look(ref frozen, "osFrozen", LookMode.Value);
            if (frozen == null) frozen = new List<int>();
            Scribe_Collections.Look(ref sprinkledBy, "osSprinkledBy", LookMode.Value);
            if (sprinkledBy == null) sprinkledBy = new List<int>();
            Scribe_Collections.Look(ref sprinkledUntil, "osSprinkledUntil", LookMode.Value, LookMode.Value);
            if (sprinkledUntil == null) sprinkledUntil = new Dictionary<int, int>();
            Scribe_Values.Look(ref sundaeShared, "osSundaeShared", false);
            Scribe_Collections.Look(ref smoothed, "osSmoothed", LookMode.Value);
            if (smoothed == null) smoothed = new List<int>();
            Scribe_Collections.Look(ref sharkFedUntil, "osSharkFedUntil", LookMode.Value, LookMode.Value);
            if (sharkFedUntil == null) sharkFedUntil = new Dictionary<int, int>();
            Scribe_Collections.Look(ref wafered, "osWafered", LookMode.Value);
            if (wafered == null) wafered = new List<int>();
            Scribe_Values.Look(ref neapolitanDone, "osNeapolitanDone", false);
            Scribe_Collections.Look(ref floatNear, "osFloatNear", LookMode.Value, LookMode.Value);
            if (floatNear == null) floatNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref floated, "osFloated", LookMode.Value);
            if (floated == null) floated = new List<int>();
            Scribe_Collections.Look(ref floatUntil, "osFloatUntil", LookMode.Value, LookMode.Value);
            if (floatUntil == null) floatUntil = new Dictionary<int, int>();
            Scribe_Collections.Look(ref chairNear, "osChairNear", LookMode.Value, LookMode.Value);
            if (chairNear == null) chairNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref cutFor, "osCutFor", LookMode.Value);
            if (cutFor == null) cutFor = new List<int>();
            Scribe_Collections.Look(ref mirrorWarned, "osMirrorWarned", LookMode.Value);
            if (mirrorWarned == null) mirrorWarned = new List<int>();
            Scribe_Collections.Look(ref stropped, "osStropped", LookMode.Value);
            if (stropped == null) stropped = new List<int>();
            Scribe_Collections.Look(ref latherFor, "osLatherFor", LookMode.Value);
            if (latherFor == null) latherFor = new List<int>();
            Scribe_Collections.Look(ref lathered, "osLathered", LookMode.Value);
            if (lathered == null) lathered = new List<int>();
            Scribe_Values.Look(ref towelled, "osTowelled", false);
            Scribe_Collections.Look(ref quiffed, "osQuiffed", LookMode.Value);
            if (quiffed == null) quiffed = new List<int>();
            Scribe_Collections.Look(ref waxed, "osWaxed", LookMode.Value);
            if (waxed == null) waxed = new List<int>();
            Scribe_Collections.Look(ref poleUsed, "osPoleUsed", LookMode.Value);
            if (poleUsed == null) poleUsed = new List<int>();
            Scribe_Collections.Look(ref turnNear, "osTurnNear", LookMode.Value, LookMode.Value);
            if (turnNear == null) turnNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref turned, "osTurned", LookMode.Value);
            if (turned == null) turned = new List<int>();
            Scribe_Collections.Look(ref callNear, "osCallNear", LookMode.Value, LookMode.Value);
            if (callNear == null) callNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref calledFor, "osCalledFor", LookMode.Value);
            if (calledFor == null) calledFor = new List<int>();
            Scribe_Collections.Look(ref pressNear, "osPressNear", LookMode.Value, LookMode.Value);
            if (pressNear == null) pressNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref figureNear, "osFigureNear", LookMode.Value, LookMode.Value);
            if (figureNear == null) figureNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref stationNear, "osStationNear", LookMode.Value, LookMode.Value);
            if (stationNear == null) stationNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref readOutBy, "osReadOutBy", LookMode.Value);
            if (readOutBy == null) readOutBy = new List<int>();
            Scribe_Collections.Look(ref bedNear, "osBedNear", LookMode.Value, LookMode.Value);
            if (bedNear == null) bedNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref boundUp, "osBoundUp", LookMode.Value);
            if (boundUp == null) boundUp = new List<int>();
            Scribe_Collections.Look(ref tuckedIn, "osTuckedIn", LookMode.Value);
            if (tuckedIn == null) tuckedIn = new List<int>();
            Scribe_Collections.Look(ref screenedFor, "osScreenedFor", LookMode.Value);
            if (screenedFor == null) screenedFor = new List<int>();
            Scribe_Collections.Look(ref dischargedBy, "osDischargedBy", LookMode.Value);
            if (dischargedBy == null) dischargedBy = new List<int>();
            Scribe_Collections.Look(ref laneNear, "osLaneNear", LookMode.Value, LookMode.Value);
            if (laneNear == null) laneNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref bowledBy, "osBowledBy", LookMode.Value);
            if (bowledBy == null) bowledBy = new List<int>();
            Scribe_Collections.Look(ref gutterUsed, "osGutterUsed", LookMode.Value);
            if (gutterUsed == null) gutterUsed = new List<int>();
            Scribe_Collections.Look(ref pinsDown, "osPinsDown", LookMode.Value);
            if (pinsDown == null) pinsDown = new List<int>();
            Scribe_Collections.Look(ref returnedTo, "osReturnedTo", LookMode.Value);
            if (returnedTo == null) returnedTo = new List<int>();
            Scribe_Collections.Look(ref scoredBy, "osScoredBy", LookMode.Value);
            if (scoredBy == null) scoredBy = new List<int>();
            Scribe_Collections.Look(ref shodBy, "osShodBy", LookMode.Value);
            if (shodBy == null) shodBy = new List<int>();
            Scribe_Collections.Look(ref rolledAt, "osRolledAt", LookMode.Value, LookMode.Value);
            if (rolledAt == null) rolledAt = new Dictionary<int, int>();
            Scribe_Values.Look(ref perfectSeen, "osPerfectSeen", false);
            Scribe_Values.Look(ref offDutyAt, "osOffDutyAt", -1);
            Scribe_Values.Look(ref visitBell, "osVisitBell", false);
            Scribe_Values.Look(ref linenSeen, "osLinenSeen", false);
            Scribe_Values.Look(ref forecastTrue, "osForecastTrue", false);
            Scribe_Values.Look(ref voteCast, "osVoteCast", false);
            Scribe_Values.Look(ref herdSeen, "osHerdSeen", false);
            Scribe_Values.Look(ref milkingDone, "osMilkingDone", false);
            Scribe_Collections.Look(ref milkedAt, "osMilkedAt", LookMode.Value, LookMode.Value);
            if (milkedAt == null) milkedAt = new Dictionary<int, int>();
            Scribe_Collections.Look(ref butteredBy, "osButteredBy", LookMode.Value);
            if (butteredBy == null) butteredBy = new List<int>();
            Scribe_Collections.Look(ref wheyedBy, "osWheyedBy", LookMode.Value);
            if (wheyedBy == null) wheyedBy = new List<int>();
            Scribe_Collections.Look(ref curdedBy, "osCurdedBy", LookMode.Value);
            if (curdedBy == null) curdedBy = new List<int>();
            Scribe_Collections.Look(ref creamedBy, "osCreamedBy", LookMode.Value);
            if (creamedBy == null) creamedBy = new List<int>();
            Scribe_Collections.Look(ref churnedBy, "osChurnedBy", LookMode.Value);
            if (churnedBy == null) churnedBy = new List<int>();
            Scribe_Values.Look(ref bellSeen, "osBellSeen", false);
            Scribe_Values.Look(ref knockedOff, "osKnockedOff", false);
            Scribe_Collections.Look(ref woundUpAt, "osWoundUpAt", LookMode.Value, LookMode.Value);
            if (woundUpAt == null) woundUpAt = new Dictionary<int, int>();
            Scribe_Collections.Look(ref knottedBy, "osKnottedBy", LookMode.Value);
            if (knottedBy == null) knottedBy = new List<int>();
            Scribe_Collections.Look(ref hauledInBy, "osHauledInBy", LookMode.Value);
            if (hauledInBy == null) hauledInBy = new List<int>();
            Scribe_Collections.Look(ref sealedBy, "osSealedBy", LookMode.Value);
            if (sealedBy == null) sealedBy = new List<int>();
            Scribe_Collections.Look(ref boundBy, "osBoundBy", LookMode.Value);
            if (boundBy == null) boundBy = new List<int>();
            Scribe_Collections.Look(ref spunBy, "osSpunBy", LookMode.Value);
            if (spunBy == null) spunBy = new List<int>();
            Scribe_Collections.Look(ref cooedBy, "osCooedBy", LookMode.Value);
            if (cooedBy == null) cooedBy = new List<int>();
            Scribe_Collections.Look(ref ringedBy, "osRingedBy", LookMode.Value);
            if (ringedBy == null) ringedBy = new List<int>();
            Scribe_Collections.Look(ref featheredBy, "osFeatheredBy", LookMode.Value);
            if (featheredBy == null) featheredBy = new List<int>();
            Scribe_Collections.Look(ref packedBy, "osPackedBy", LookMode.Value);
            if (packedBy == null) packedBy = new List<int>();
            Scribe_Collections.Look(ref grittedBy, "osGrittedBy", LookMode.Value);
            if (grittedBy == null) grittedBy = new List<int>();
            Scribe_Collections.Look(ref loftNear, "osLoftNear", LookMode.Value, LookMode.Value);
            if (loftNear == null) loftNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref birdClockedBy, "osBirdClockedBy", LookMode.Value);
            if (birdClockedBy == null) birdClockedBy = new List<int>();
            Scribe_Values.Look(ref paintedSeen, "osPaintedSeen", false);
            Scribe_Values.Look(ref lockOpened, "osLockOpened", false);
            Scribe_Collections.Look(ref dragCount, "osDragCount", LookMode.Value, LookMode.Value);
            if (dragCount == null) dragCount = new Dictionary<int, int>();
            Scribe_Collections.Look(ref washedUpBy, "osWashedUpBy", LookMode.Value);
            if (washedUpBy == null) washedUpBy = new List<int>();
            Scribe_Collections.Look(ref draggedAt, "osDraggedAt", LookMode.Value, LookMode.Value);
            if (draggedAt == null) draggedAt = new Dictionary<int, int>();
            Scribe_Collections.Look(ref steeredBy, "osSteeredBy", LookMode.Value);
            if (steeredBy == null) steeredBy = new List<int>();
            Scribe_Collections.Look(ref leggedBy, "osLeggedBy", LookMode.Value);
            if (leggedBy == null) leggedBy = new List<int>();
            Scribe_Collections.Look(ref puddledBy, "osPuddledBy", LookMode.Value);
            if (puddledBy == null) puddledBy = new List<int>();
            Scribe_Collections.Look(ref bracedBy, "osBracedBy", LookMode.Value);
            if (bracedBy == null) bracedBy = new List<int>();
            Scribe_Collections.Look(ref windlassBy, "osWindlassBy", LookMode.Value);
            if (windlassBy == null) windlassBy = new List<int>();
            Scribe_Collections.Look(ref gateNear, "osGateNear", LookMode.Value, LookMode.Value);
            if (gateNear == null) gateNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref boatThroughBy, "osBoatThroughBy", LookMode.Value);
            if (boatThroughBy == null) boatThroughBy = new List<int>();
            Scribe_Values.Look(ref hiveSeen, "osHiveSeen", false);
            Scribe_Values.Look(ref toldBees, "osToldBees", false);
            Scribe_Collections.Look(ref stungAt, "osStungAt", LookMode.Value, LookMode.Value);
            if (stungAt == null) stungAt = new Dictionary<int, int>();
            Scribe_Collections.Look(ref gatheredBy, "osGatheredBy", LookMode.Value);
            if (gatheredBy == null) gatheredBy = new List<int>();
            Scribe_Collections.Look(ref hummedBy, "osHummedBy", LookMode.Value);
            if (hummedBy == null) hummedBy = new List<int>();
            Scribe_Collections.Look(ref polishedBy, "osPolishedBy", LookMode.Value);
            if (polishedBy == null) polishedBy = new List<int>();
            Scribe_Collections.Look(ref smokedBy, "osSmokedBy", LookMode.Value);
            if (smokedBy == null) smokedBy = new List<int>();
            Scribe_Collections.Look(ref combBuiltBy, "osCombBuiltBy", LookMode.Value);
            if (combBuiltBy == null) combBuiltBy = new List<int>();
            Scribe_Collections.Look(ref skepNear, "osSkepNear", LookMode.Value, LookMode.Value);
            if (skepNear == null) skepNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref jarOpenedBy, "osJarOpenedBy", LookMode.Value);
            if (jarOpenedBy == null) jarOpenedBy = new List<int>();
            Scribe_Collections.Look(ref ropeCoilNear, "osRopeCoilNear", LookMode.Value, LookMode.Value);
            if (ropeCoilNear == null) ropeCoilNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref laidOutBy, "osLaidOutBy", LookMode.Value);
            if (laidOutBy == null) laidOutBy = new List<int>();
            Scribe_Collections.Look(ref cheesePressNear, "osCheesePressNear", LookMode.Value, LookMode.Value);
            if (cheesePressNear == null) cheesePressNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref unwrappedBy, "osUnwrappedBy", LookMode.Value);
            if (unwrappedBy == null) unwrappedBy = new List<int>();
            Scribe_Values.Look(ref vatSeen, "osVatSeen", false);
            Scribe_Values.Look(ref beanfeast, "osBeanfeast", false);
            Scribe_Collections.Look(ref haulAt, "osHaulAt", LookMode.Value, LookMode.Value);
            if (haulAt == null) haulAt = new Dictionary<int, int>();
            Scribe_Collections.Look(ref copperedBy, "osCopperedBy", LookMode.Value);
            if (copperedBy == null) copperedBy = new List<int>();
            Scribe_Collections.Look(ref bungedBy, "osBungedBy", LookMode.Value);
            if (bungedBy == null) bungedBy = new List<int>();
            Scribe_Collections.Look(ref maltedBy, "osMaltedBy", LookMode.Value);
            if (maltedBy == null) maltedBy = new List<int>();
            Scribe_Collections.Look(ref frothedBy, "osFrothedBy", LookMode.Value);
            if (frothedBy == null) frothedBy = new List<int>();
            Scribe_Collections.Look(ref rolledBy, "osRolledBy", LookMode.Value);
            if (rolledBy == null) rolledBy = new List<int>();
            Scribe_Collections.Look(ref caskNear, "osCaskNear", LookMode.Value, LookMode.Value);
            if (caskNear == null) caskNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref tappedBy, "osTappedBy", LookMode.Value);
            if (tappedBy == null) tappedBy = new List<int>();
            Scribe_Values.Look(ref shireSeen, "osShireSeen", false);
            Scribe_Values.Look(ref halfDay, "osHalfDay", false);
            Scribe_Collections.Look(ref shoeAt, "osShoeAt", LookMode.Value, LookMode.Value);
            if (shoeAt == null) shoeAt = new Dictionary<int, int>();
            Scribe_Values.Look(ref shoeShown, "osShoeShown", false);
            Scribe_Values.Look(ref nailsShown, "osNailsShown", false);
            Scribe_Collections.Look(ref quenchedBy, "osQuenchedBy", LookMode.Value);
            if (quenchedBy == null) quenchedBy = new List<int>();
            Scribe_Collections.Look(ref tongsAt, "osTongsAt", LookMode.Value, LookMode.Value);
            if (tongsAt == null) tongsAt = new Dictionary<int, int>();
            Scribe_Values.Look(ref tongsShown, "osTongsShown", false);
            Scribe_Collections.Look(ref rungBy, "osRungBy", LookMode.Value);
            if (rungBy == null) rungBy = new List<int>();
            Scribe_Collections.Look(ref luckyBy, "osLuckyBy", LookMode.Value);
            if (luckyBy == null) luckyBy = new List<int>();
            Scribe_Collections.Look(ref anvilNear, "osAnvilNear", LookMode.Value, LookMode.Value);
            if (anvilNear == null) anvilNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref smithedBy, "osSmithedBy", LookMode.Value);
            if (smithedBy == null) smithedBy = new List<int>();
            Scribe_Values.Look(ref whaleKilnSeen, "osWhaleKilnSeen", false);
            Scribe_Values.Look(ref nightFiring, "osNightFiring", false);
            Scribe_Collections.Look(ref heatAt, "osHeatAt", LookMode.Value, LookMode.Value);
            if (heatAt == null) heatAt = new Dictionary<int, int>();
            Scribe_Values.Look(ref heatShown, "osHeatShown", false);
            Scribe_Collections.Look(ref saggeredBy, "osSaggeredBy", LookMode.Value);
            if (saggeredBy == null) saggeredBy = new List<int>();
            Scribe_Collections.Look(ref centredBy, "osCentredBy", LookMode.Value);
            if (centredBy == null) centredBy = new List<int>();
            Scribe_Values.Look(ref slipCaked, "osSlipCaked", false);
            Scribe_Collections.Look(ref glazedBy, "osGlazedBy", LookMode.Value);
            if (glazedBy == null) glazedBy = new List<int>();
            Scribe_Collections.Look(ref kilnNear, "osKilnNear", LookMode.Value, LookMode.Value);
            if (kilnNear == null) kilnNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref firedBy, "osFiredBy", LookMode.Value);
            if (firedBy == null) firedBy = new List<int>();
            Scribe_Collections.Look(ref taggedBy, "osTaggedBy", LookMode.Value);
            if (taggedBy == null) taggedBy = new List<int>();
            Scribe_Values.Look(ref wheelSeen, "osWheelSeen", false);
            Scribe_Values.Look(ref millDinner, "osMillDinner", false);
            Scribe_Collections.Look(ref sluicedAt, "osSluicedAt", LookMode.Value, LookMode.Value);
            if (sluicedAt == null) sluicedAt = new Dictionary<int, int>();
            Scribe_Collections.Look(ref trickledBy, "osTrickledBy", LookMode.Value);
            if (trickledBy == null) trickledBy = new List<int>();
            Scribe_Collections.Look(ref crabTurned, "osCrabTurned", LookMode.Value);
            if (crabTurned == null) crabTurned = new List<int>();
            Scribe_Collections.Look(ref racedBy, "osRacedBy", LookMode.Value);
            if (racedBy == null) racedBy = new List<int>();
            Scribe_Collections.Look(ref chaffUntil, "osChaffUntil", LookMode.Value, LookMode.Value);
            if (chaffUntil == null) chaffUntil = new Dictionary<int, int>();
            Scribe_Values.Look(ref chaffShown, "osChaffShown", false);
            Scribe_Collections.Look(ref stonesNear, "osStonesNear", LookMode.Value, LookMode.Value);
            if (stonesNear == null) stonesNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref groundBy, "osGroundBy", LookMode.Value);
            if (groundBy == null) groundBy = new List<int>();
            Scribe_Values.Look(ref steamBoxPlaced, "osSteamBoxPlaced", false);
            Scribe_Collections.Look(ref steamedBy, "osSteamedBy", LookMode.Value);
            if (steamedBy == null) steamedBy = new List<int>();
            Scribe_Collections.Look(ref keeledBy, "osKeeledBy", LookMode.Value);
            if (keeledBy == null) keeledBy = new List<int>();
            Scribe_Collections.Look(ref caulkedBy, "osCaulkedBy", LookMode.Value);
            if (caulkedBy == null) caulkedBy = new List<int>();
            Scribe_Values.Look(ref figureheadSeen, "osFigureheadSeen", false);
            Scribe_Values.Look(ref launchParty, "osLaunchParty", false);
            Scribe_Collections.Look(ref trueBy, "osTrueBy", LookMode.Value);
            if (trueBy == null) trueBy = new List<int>();
            Scribe_Collections.Look(ref shavedAt, "osShavedAt", LookMode.Value, LookMode.Value);
            if (shavedAt == null) shavedAt = new Dictionary<int, int>();
            Scribe_Values.Look(ref pitchStuck, "osPitchStuck", false);
            Scribe_Collections.Look(ref sailedBy, "osSailedBy", LookMode.Value);
            if (sailedBy == null) sailedBy = new List<int>();
            Scribe_Collections.Look(ref slipNear, "osSlipNear", LookMode.Value, LookMode.Value);
            if (slipNear == null) slipNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref launchedBy, "osLaunchedBy", LookMode.Value);
            if (launchedBy == null) launchedBy = new List<int>();
            Scribe_Collections.Look(ref dipstickedBy, "osDipstickedBy", LookMode.Value);
            if (dipstickedBy == null) dipstickedBy = new List<int>();
            Scribe_Values.Look(ref charabancSeen, "osCharabancSeen", false);
            Scribe_Collections.Look(ref testNear, "osTestNear", LookMode.Value, LookMode.Value);
            if (testNear == null) testNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref testedBy, "osTestedBy", LookMode.Value);
            if (testedBy == null) testedBy = new List<int>();
            Scribe_Values.Look(ref gogglesShone, "osGogglesShone", false);
            Scribe_Collections.Look(ref towedAt, "osTowedAt", LookMode.Value, LookMode.Value);
            if (towedAt == null) towedAt = new Dictionary<int, int>();
            Scribe_Values.Look(ref floatedUp, "osFloatedUp", false);
            Scribe_Collections.Look(ref tightenedBy, "osTightenedBy", LookMode.Value);
            if (tightenedBy == null) tightenedBy = new List<int>();
            Scribe_Collections.Look(ref loosenedBy, "osLoosenedBy", LookMode.Value);
            if (loosenedBy == null) loosenedBy = new List<int>();
            Scribe_Collections.Look(ref skidAt, "osSkidAt", LookMode.Value, LookMode.Value);
            if (skidAt == null) skidAt = new Dictionary<int, int>();
            Scribe_Values.Look(ref oilSkid, "osOilSkid", false);
            Scribe_Collections.Look(ref pumpNear, "osPumpNear", LookMode.Value, LookMode.Value);
            if (pumpNear == null) pumpNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref servicedBy, "osServicedBy", LookMode.Value);
            if (servicedBy == null) servicedBy = new List<int>();
            Scribe_Values.Look(ref chainSeen, "osChainSeen", false);
            Scribe_Values.Look(ref buntingParty, "osBuntingParty", false);
            Scribe_Values.Look(ref clockWound, "osClockWound", false);
            Scribe_Values.Look(ref clockHour, "osClockHour", -1);
            Scribe_Collections.Look(ref windNear, "osWindNear", LookMode.Value, LookMode.Value);
            if (windNear == null) windNear = new Dictionary<int, int>();
            Scribe_Values.Look(ref minutesRead, "osMinutesRead", false);
            Scribe_Values.Look(ref ribbonCut, "osRibbonCut", false);
            Scribe_Values.Look(ref applauseUntil, "osApplauseUntil", -1);
            Scribe_Collections.Look(ref stampedBy, "osStampedBy", LookMode.Value);
            if (stampedBy == null) stampedBy = new List<int>();
            Scribe_Values.Look(ref voteAt, "osVoteAt", 0);
            Scribe_Values.Look(ref pointOfOrder, "osPointOfOrder", 0);
            Scribe_Collections.Look(ref noticeNear, "osNoticeNear", LookMode.Value, LookMode.Value);
            if (noticeNear == null) noticeNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref postedBy, "osPostedBy", LookMode.Value);
            if (postedBy == null) postedBy = new List<int>();
            Scribe_Values.Look(ref rainbowSeen, "osRainbowSeen", false);
            Scribe_Values.Look(ref chartDrawn, "osChartDrawn", false);
            Scribe_Collections.Look(ref gustHeard, "osGustHeard", LookMode.Value);
            if (gustHeard == null) gustHeard = new List<int>();
            Scribe_Values.Look(ref barometerFell, "osBarometerFell", false);
            Scribe_Collections.Look(ref shippingHeard, "osShippingHeard", LookMode.Value);
            if (shippingHeard == null) shippingHeard = new List<int>();
            Scribe_Collections.Look(ref mistedBy, "osMistedBy", LookMode.Value);
            if (mistedBy == null) mistedBy = new List<int>();
            Scribe_Values.Look(ref cloudShowered, "osCloudShowered", false);
            Scribe_Collections.Look(ref rainedOffUntil, "osRainedOffUntil", LookMode.Value, LookMode.Value);
            if (rainedOffUntil == null) rainedOffUntil = new Dictionary<int, int>();
            Scribe_Collections.Look(ref pointedBy, "osPointedBy", LookMode.Value);
            if (pointedBy == null) pointedBy = new List<int>();
            Scribe_Values.Look(ref fallUntil, "osFallUntil", 0);
            Scribe_Collections.Look(ref shownTheWay, "osShownTheWay", LookMode.Value);
            if (shownTheWay == null) shownTheWay = new List<int>();
            Scribe_Collections.Look(ref sweptBy, "osSweptBy", LookMode.Value);
            if (sweptBy == null) sweptBy = new List<int>();
            Scribe_Collections.Look(ref propertyBed, "osPropertyBed", LookMode.Value, LookMode.Value);
            if (propertyBed == null) propertyBed = new Dictionary<int, int>();
            Scribe_Collections.Look(ref propertyWhat, "osPropertyWhat", LookMode.Value, LookMode.Value);
            if (propertyWhat == null) propertyWhat = new Dictionary<int, int>();
            Scribe_Collections.Look(ref dripUsed, "osDripUsed", LookMode.Value);
            if (dripUsed == null) dripUsed = new List<int>();
            Scribe_Collections.Look(ref visitedBy, "osVisitedBy", LookMode.Value);
            if (visitedBy == null) visitedBy = new List<int>();
            Scribe_Values.Look(ref offDutyDone, "osOffDutyDone", false);
            Scribe_Collections.Look(ref pinsSet, "osPinsSet", LookMode.Value);
            if (pinsSet == null) pinsSet = new List<int>();
            Scribe_Collections.Look(ref splitBy, "osSplitBy", LookMode.Value);
            if (splitBy == null) splitBy = new List<int>();
            Scribe_Collections.Look(ref pawnNear, "osPawnNear", LookMode.Value, LookMode.Value);
            if (pawnNear == null) pawnNear = new Dictionary<int, int>();
            Scribe_Values.Look(ref pawnBellRung, "osPawnBellRung", false);
            Scribe_Collections.Look(ref pawnBellUntil, "osPawnBellUntil", LookMode.Value, LookMode.Value);
            if (pawnBellUntil == null) pawnBellUntil = new Dictionary<int, int>();
            Scribe_Collections.Look(ref redeemedBy, "osRedeemedBy", LookMode.Value);
            if (redeemedBy == null) redeemedBy = new List<int>();
            Scribe_Collections.Look(ref grilleBit, "osGrilleBit", LookMode.Value, LookMode.Value);
            if (grilleBit == null) grilleBit = new Dictionary<int, int>();
            Scribe_Collections.Look(ref brokerValued, "osBrokerValued", LookMode.Value);
            if (brokerValued == null) brokerValued = new List<int>();
            Scribe_Collections.Look(ref redeemedWhat, "osRedeemedWhat", LookMode.Value, LookMode.Value);
            if (redeemedWhat == null) redeemedWhat = new Dictionary<int, int>();
            Scribe_Collections.Look(ref ledgerRead, "osLedgerRead", LookMode.Value);
            if (ledgerRead == null) ledgerRead = new List<int>();
            Scribe_Collections.Look(ref tallowUsed, "osTallowUsed", LookMode.Value);
            if (tallowUsed == null) tallowUsed = new List<int>();
            Scribe_Values.Look(ref backRoomOpened, "osBackRoomOpened", false);
            Scribe_Values.Look(ref juggleSeen, "osJuggleSeen", false);
            Scribe_Collections.Look(ref ticketUsed, "osTicketUsed", LookMode.Value);
            if (ticketUsed == null) ticketUsed = new List<int>();
            Scribe_Values.Look(ref pledgeWhaleSeen, "osPledgeWhaleSeen", false);
            Scribe_Collections.Look(ref graveSearched, "osGraveSearched", LookMode.Value);
            if (graveSearched == null) graveSearched = new List<int>();
            Scribe_Values.Look(ref graveFound, "osGraveFound", 0);
            Scribe_Collections.Look(ref engineNear, "osEngineNear", LookMode.Value, LookMode.Value);
            if (engineNear == null) engineNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref thankedBy, "osThankedBy", LookMode.Value);
            if (thankedBy == null) thankedBy = new List<int>();
            Scribe_Collections.Look(ref poleSlid, "osPoleSlid", LookMode.Value);
            if (poleSlid == null) poleSlid = new List<int>();
            Scribe_Values.Look(ref alarmRung, "osAlarmRung", false);
            Scribe_Collections.Look(ref hoseUsed, "osHoseUsed", LookMode.Value);
            if (hoseUsed == null) hoseUsed = new List<int>();
            Scribe_Collections.Look(ref emberNear, "osEmberNear", LookMode.Value, LookMode.Value);
            if (emberNear == null) emberNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref warmedBy, "osWarmedBy", LookMode.Value);
            if (warmedBy == null) warmedBy = new List<int>();
            Scribe_Collections.Look(ref ladderUsed, "osLadderUsed", LookMode.Value);
            if (ladderUsed == null) ladderUsed = new List<int>();
            Scribe_Collections.Look(ref ladderUntil, "osLadderUntil", LookMode.Value, LookMode.Value);
            if (ladderUntil == null) ladderUntil = new Dictionary<int, int>();
            Scribe_Collections.Look(ref hydrantOpened, "osHydrantOpened", LookMode.Value);
            if (hydrantOpened == null) hydrantOpened = new List<int>();
            Scribe_Collections.Look(ref floodAt, "osFloodAt", LookMode.Value);
            if (floodAt == null) floodAt = new List<IntVec3>();
            Scribe_Collections.Look(ref floodUntil, "osFloodUntil", LookMode.Value);
            if (floodUntil == null) floodUntil = new List<int>();
            if (floodUntil.Count != floodAt.Count) { floodAt.Clear(); floodUntil.Clear(); }
            Scribe_Collections.Look(ref helmeted, "osHelmeted", LookMode.Value);
            if (helmeted == null) helmeted = new List<int>();
            Scribe_Collections.Look(ref bucketPassed, "osBucketPassed", LookMode.Value);
            if (bucketPassed == null) bucketPassed = new List<int>();
            Scribe_Values.Look(ref engineWhaleSeen, "osEngineWhaleSeen", false);
            Scribe_Values.Look(ref stovePlaced, "osStationStovePlaced", false);
            Scribe_Values.Look(ref stoveLitUntil, "osStationStoveLitUntil", 0);
            Scribe_Collections.Look(ref stoveTea, "osStationStoveTea", LookMode.Value);
            if (stoveTea == null) stoveTea = new List<int>();
            Scribe_Collections.Look(ref figuredBy, "osFiguredBy", LookMode.Value);
            if (figuredBy == null) figuredBy = new List<int>();
            Scribe_Collections.Look(ref stillSince, "osStillSince", LookMode.Value, LookMode.Value);
            if (stillSince == null) stillSince = new Dictionary<int, int>();
            Scribe_Collections.Look(ref stillTold, "osStillTold", LookMode.Value);
            if (stillTold == null) stillTold = new List<int>();
            Scribe_Collections.Look(ref poseHeld, "osPoseHeld", LookMode.Value);
            if (poseHeld == null) poseHeld = new List<int>();
            Scribe_Collections.Look(ref poseSpent, "osPoseSpent", LookMode.Value);
            if (poseSpent == null) poseSpent = new List<int>();
            Scribe_Collections.Look(ref likenessUsed, "osLikenessUsed", LookMode.Value);
            if (likenessUsed == null) likenessUsed = new List<int>();
            Scribe_Values.Look(ref curtainWarned, "osCurtainWarned", false);
            Scribe_Values.Look(ref softDone, "osSoftDone", false);
            Scribe_Values.Look(ref softUntil, "osSoftUntil", 0);
            Scribe_Collections.Look(ref mouldUsed, "osMouldUsed", LookMode.Value);
            if (mouldUsed == null) mouldUsed = new List<int>();
            Scribe_Collections.Look(ref sealUsed, "osSealUsed", LookMode.Value);
            if (sealUsed == null) sealUsed = new List<int>();
            Scribe_Collections.Look(ref dripBy, "osDripBy", LookMode.Value);
            if (dripBy == null) dripBy = new List<int>();
            Scribe_Collections.Look(ref wickBy, "osWickBy", LookMode.Value);
            if (wickBy == null) wickBy = new List<int>();
            Scribe_Collections.Look(ref wickWith, "osWickWith", LookMode.Value, LookMode.Value);
            if (wickWith == null) wickWith = new Dictionary<int, int>();
            Scribe_Values.Look(ref effigySeen, "osEffigySeen", false);
            Scribe_Collections.Look(ref pressedBy, "osPressedBy", LookMode.Value);
            if (pressedBy == null) pressedBy = new List<int>();
            Scribe_Collections.Look(ref typeUsed, "osTypeUsed", LookMode.Value);
            if (typeUsed == null) typeUsed = new List<int>();
            Scribe_Collections.Look(ref inkUsed, "osInkUsed", LookMode.Value);
            if (inkUsed == null) inkUsed = new List<int>();
            Scribe_Collections.Look(ref galleyUsed, "osGalleyUsed", LookMode.Value);
            if (galleyUsed == null) galleyUsed = new List<int>();
            Scribe_Collections.Look(ref proofUsed, "osProofUsed", LookMode.Value);
            if (proofUsed == null) proofUsed = new List<int>();
            Scribe_Values.Look(ref lineWarned, "osLineWarned", false);
            Scribe_Values.Look(ref stopPressed, "osStopPressed", false);
            Scribe_Values.Look(ref broadsheetRead, "osBroadsheetRead", false);
            Scribe_Collections.Look(ref frontPageHeld, "osFrontPageHeld", LookMode.Value);
            if (frontPageHeld == null) frontPageHeld = new List<int>();
            Scribe_Collections.Look(ref inkUntil, "osInkUntil", LookMode.Value, LookMode.Value);
            if (inkUntil == null) inkUntil = new Dictionary<int, int>();
            Scribe_Collections.Look(ref crossedUsed, "osCrossedUsed", LookMode.Value);
            if (crossedUsed == null) crossedUsed = new List<int>();
            Scribe_Collections.Look(ref holdUsed, "osHoldUsed", LookMode.Value);
            if (holdUsed == null) holdUsed = new List<int>();
            Scribe_Collections.Look(ref lampUsed, "osLampUsed", LookMode.Value);
            if (lampUsed == null) lampUsed = new List<int>();
            Scribe_Collections.Look(ref calledHome, "osCalledHome", LookMode.Value);
            if (calledHome == null) calledHome = new List<int>();
            Scribe_Values.Look(ref listenWarned, "osListenWarned", false);
            Scribe_Collections.Look(ref jackUsed, "osJackUsed", LookMode.Value);
            if (jackUsed == null) jackUsed = new List<int>();
            Scribe_Collections.Look(ref engagedUntil, "osEngagedUntil", LookMode.Value, LookMode.Value);
            if (engagedUntil == null) engagedUntil = new Dictionary<int, int>();
            Scribe_Collections.Look(ref waitNear, "osWaitNear", LookMode.Value, LookMode.Value);
            if (waitNear == null) waitNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref waited, "osWaited", LookMode.Value);
            if (waited == null) waited = new List<int>();
            Scribe_Values.Look(ref trunkCalled, "osTrunkCalled", false);
            Scribe_Collections.Look(ref holdUntil, "osHoldUntil", LookMode.Value, LookMode.Value);
            if (holdUntil == null) holdUntil = new Dictionary<int, int>();
            Scribe_Collections.Look(ref requestNear, "osRequestNear", LookMode.Value, LookMode.Value);
            if (requestNear == null) requestNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref requestedBy, "osRequestedBy", LookMode.Value);
            if (requestedBy == null) requestedBy = new List<int>();
            Scribe_Collections.Look(ref crashUsed, "osCrashUsed", LookMode.Value);
            if (crashUsed == null) crashUsed = new List<int>();
            Scribe_Collections.Look(ref batonUsed, "osBatonUsed", LookMode.Value);
            if (batonUsed == null) batonUsed = new List<int>();
            Scribe_Collections.Look(ref oompahHeard, "osOompahHeard", LookMode.Value);
            if (oompahHeard == null) oompahHeard = new List<int>();
            Scribe_Collections.Look(ref sheetGiven, "osSheetGiven", LookMode.Value);
            if (sheetGiven == null) sheetGiven = new List<int>();
            Scribe_Values.Look(ref gatesLocked, "osGatesLocked", false);
            Scribe_Values.Look(ref fanfarePlayed, "osFanfarePlayed", false);
            Scribe_Values.Look(ref euphoniumSang, "osEuphoniumSang", false);
            Scribe_Collections.Look(ref plaqueRead, "osPlaqueRead", LookMode.Value);
            if (plaqueRead == null) plaqueRead = new List<int>();
            Scribe_Collections.Look(ref deckNear, "osDeckNear", LookMode.Value, LookMode.Value);
            if (deckNear == null) deckNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref deckchairFor, "osDeckchairFor", LookMode.Value);
            if (deckchairFor == null) deckchairFor = new List<int>();
            Scribe_Values.Look(ref gatesUntil, "osGatesUntil", 0);
            Scribe_Collections.Look(ref fittingNear, "osFittingNear", LookMode.Value, LookMode.Value);
            if (fittingNear == null) fittingNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref fittedFor, "osFittedFor", LookMode.Value);
            if (fittedFor == null) fittedFor = new List<int>();
            Scribe_Collections.Look(ref chalkUsed, "osChalkUsed", LookMode.Value);
            if (chalkUsed == null) chalkUsed = new List<int>();
            Scribe_Collections.Look(ref chalkAt, "osChalkAt", LookMode.Value, LookMode.Value);
            if (chalkAt == null) chalkAt = new Dictionary<int, int>();
            Scribe_Collections.Look(ref chalkUntil, "osChalkUntil", LookMode.Value, LookMode.Value);
            if (chalkUntil == null) chalkUntil = new Dictionary<int, int>();
            Scribe_Collections.Look(ref pinnedDown, "osPinnedDown", LookMode.Value);
            if (pinnedDown == null) pinnedDown = new List<int>();
            Scribe_Collections.Look(ref tapeMeasured, "osTapeMeasured", LookMode.Value);
            if (tapeMeasured == null) tapeMeasured = new List<int>();
            Scribe_Values.Look(ref dummiesSet, "osDummiesSet", false);
            Scribe_Collections.Look(ref stitchedUp, "osStitchedUp", LookMode.Value);
            if (stitchedUp == null) stitchedUp = new List<int>();
            Scribe_Collections.Look(ref thimbled, "osThimbled", LookMode.Value);
            if (thimbled == null) thimbled = new List<int>();
            Scribe_Collections.Look(ref needlePushed, "osNeedlePushed", LookMode.Value);
            if (needlePushed == null) needlePushed = new List<int>();
            Scribe_Values.Look(ref boltUnrolled, "osBoltUnrolled", false);
            Scribe_Collections.Look(ref mirrorUntil, "osTripledUntil", LookMode.Value, LookMode.Value);
            if (mirrorUntil == null) mirrorUntil = new Dictionary<int, int>();
            Scribe_Collections.Look(ref dispenseNear, "osDispenseNear", LookMode.Value, LookMode.Value);
            if (dispenseNear == null) dispenseNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref dispensedFor, "osDispensedFor", LookMode.Value);
            if (dispensedFor == null) dispensedFor = new List<int>();
            Scribe_Collections.Look(ref leeched, "osLeeched", LookMode.Value);
            if (leeched == null) leeched = new List<int>();
            Scribe_Collections.Look(ref pestleUsed, "osPestleUsed", LookMode.Value);
            if (pestleUsed == null) pestleUsed = new List<int>();
            Scribe_Collections.Look(ref ground, "osGround", LookMode.Value);
            if (ground == null) ground = new List<int>();
            Scribe_Collections.Look(ref cleared, "osCleared", LookMode.Value);
            if (cleared == null) cleared = new List<int>();
            Scribe_Collections.Look(ref tinted, "osTinted", LookMode.Value);
            if (tinted == null) tinted = new List<int>();
            Scribe_Collections.Look(ref tintedUntil, "osTintedUntil", LookMode.Value, LookMode.Value);
            if (tintedUntil == null) tintedUntil = new Dictionary<int, int>();
            Scribe_Values.Look(ref rightDrawer, "osRightDrawer", false);
            Scribe_Collections.Look(ref weighed, "osWeighed", LookMode.Value);
            if (weighed == null) weighed = new List<int>();
            Scribe_Collections.Look(ref draught, "osDraught", LookMode.Value);
            if (draught == null) draught = new List<int>();
            Scribe_Values.Look(ref carboyDusk, "osCarboyDusk", false);
            if (roomServed == null) roomServed = new List<int>();
            if (bellRungFor == null) bellRungFor = new List<int>();
            if (negativeTurned == null) negativeTurned = new List<int>();
            Scribe_Collections.Look(ref inverted, "osInverted", LookMode.Value, LookMode.Value);
            if (inverted == null) inverted = new Dictionary<int, int>();
            if (sepiaFaded == null) sepiaFaded = new List<int>();
            if (sepiaSeen == null) sepiaSeen = new List<int>();
            if (photoFixed == null) photoFixed = new List<int>();
            if (flashGone == null) flashGone = new List<int>();
            if (satForPortrait == null) satForPortrait = new List<int>();
            Scribe_Collections.Look(ref crumbsGiven, "osCrumbsGiven", LookMode.Value);
            if (crumbsGiven == null) crumbsGiven = new List<int>();
            Scribe_Collections.Look(ref rhinoRolled, "osRhinoRolled", LookMode.Value, LookMode.Value);
            if (rhinoRolled == null) rhinoRolled = new Dictionary<int, int>();
            Scribe_Collections.Look(ref doughRisen, "osDoughRisen", LookMode.Value);
            if (doughRisen == null) doughRisen = new List<int>();
            Scribe_Collections.Look(ref doughLifted, "osDoughLifted", LookMode.Value, LookMode.Value);
            if (doughLifted == null) doughLifted = new Dictionary<int, int>();
            Scribe_Collections.Look(ref bunPicked, "osBunPicked", LookMode.Value);
            if (bunPicked == null) bunPicked = new List<int>();
            Scribe_Collections.Look(ref yeastBreathed, "osYeastBreathed", LookMode.Value);
            if (yeastBreathed == null) yeastBreathed = new List<int>();
            Scribe_Collections.Look(ref floured, "osFloured", LookMode.Value, LookMode.Value);
            if (floured == null) floured = new Dictionary<int, int>();
            Scribe_Collections.Look(ref flourDusted, "osFlourDusted", LookMode.Value);
            if (flourDusted == null) flourDusted = new List<int>();
            if (ovenOpened == null) ovenOpened = new List<int>();
            if (marbled == null) marbled = new List<int>();
            Scribe_Collections.Look(ref fortuneNear, "osFortuneNear", LookMode.Value, LookMode.Value);
            if (fortuneNear == null) fortuneNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref fortuneTold, "osFortuneTold", LookMode.Value);
            if (fortuneTold == null) fortuneTold = new List<int>();
            if (escortGiven == null) escortGiven = new List<int>();
            if (nutFed == null) nutFed = new List<int>();
            if (jackSprung == null) jackSprung = new List<int>();
            Scribe_Collections.Look(ref dollsNear, "osDollsNear", LookMode.Value, LookMode.Value);
            if (dollsNear == null) dollsNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref dollsLooked, "osDollsLooked", LookMode.Value);
            if (dollsLooked == null) dollsLooked = new List<int>();
            Scribe_Collections.Look(ref horseNear, "osHorseNear", LookMode.Value, LookMode.Value);
            if (horseNear == null) horseNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref horseRidden, "osHorseRidden", LookMode.Value);
            if (horseRidden == null) horseRidden = new List<int>();
            if (toyWound == null) toyWound = new List<int>();
            if (popcorn == null) popcorn = new List<int>();
            if (whaleWatched == null) whaleWatched = new List<int>();
            Scribe_Values.Look(ref lateShowUntil, "osLateShowUntil", 0);
            Scribe_Values.Look(ref intervalUntil, "osIntervalUntil", 0);
            Scribe_Collections.Look(ref shownToSeat, "osShownToSeat", LookMode.Value);
            if (shownToSeat == null) shownToSeat = new List<int>();
            Scribe_Collections.Look(ref seatNear, "osSeatNear", LookMode.Value, LookMode.Value);
            if (seatNear == null) seatNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref watched, "osWatched", LookMode.Value);
            if (watched == null) watched = new List<int>();
            if (ladybirdLucky == null) ladybirdLucky = new List<int>();
            if (seedsPicked == null) seedsPicked = new List<int>();
            Scribe_Collections.Look(ref flowerNear, "osFlowerNear", LookMode.Value, LookMode.Value);
            if (flowerNear == null) flowerNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref sunflowerTurned, "osSunflowerTurned", LookMode.Value);
            if (sunflowerTurned == null) sunflowerTurned = new List<int>();
            Scribe_Values.Look(ref shedKnocked, "osShedKnocked", false);
            Scribe_Collections.Look(ref shedNear, "osShedNear", LookMode.Value, LookMode.Value);
            if (shedNear == null) shedNear = new Dictionary<int, int>();
            if (benchNear == null) benchNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref packetTaken, "osPacketTaken", LookMode.Value);
            if (packetTaken == null) packetTaken = new List<int>();
            Scribe_Collections.Look(ref shrikePruned, "osShrikePruned", LookMode.Value);
            if (shrikePruned == null) shrikePruned = new List<int>();
            Scribe_Collections.Look(ref shrikeHung, "osShrikeHung", LookMode.Value);
            if (shrikeHung == null) shrikeHung = new List<int>();
            Scribe_Values.Look(ref bellHung, "osBellHung", false);
            Scribe_Values.Look(ref registerCalled, "osRegisterCalled", false);
            Scribe_Values.Look(ref truantAbsent, "osTruantAbsent", false);
            Scribe_Values.Look(ref truantFound, "osTruantFound", false);
            Scribe_Values.Look(ref photoDay, "osPhotoDay", false);
            Scribe_Collections.Look(ref caveKept, "osCaveKept", LookMode.Value);
            if (caveKept == null) caveKept = new List<int>();
            Scribe_Collections.Look(ref caveUntil, "osCaveUntil", LookMode.Value);
            if (caveUntil == null) caveUntil = new List<int>();
            Scribe_Values.Look(ref bellRung, "osBellRung", false);
            Scribe_Values.Look(ref detentionUntil, "osDetentionUntil", 0);
            Scribe_Collections.Look(ref bellNear, "osBellNear", LookMode.Value, LookMode.Value);
            if (bellNear == null) bellNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref boardNear, "osBoardNear", LookMode.Value, LookMode.Value);
            if (boardNear == null) boardNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref answered, "osAnswered", LookMode.Value);
            if (answered == null) answered = new List<int>();
            Scribe_Collections.Look(ref washed, "osWashed", LookMode.Value);
            if (washed == null) washed = new List<int>();
            Scribe_Collections.Look(ref washNear, "osWashNear", LookMode.Value, LookMode.Value);
            if (washNear == null) washNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref towelNear, "osTowelNear", LookMode.Value, LookMode.Value);
            if (towelNear == null) towelNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref pressed, "osPressed", LookMode.Value);
            Scribe_Values.Look(ref spinHour, "osSpinHour", -1);
            if (pressed == null) pressed = new List<int>();
            Scribe_Collections.Look(ref dryerNear, "osDryerNear", LookMode.Value, LookMode.Value);
            if (dryerNear == null) dryerNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref giltLooked, "osGiltLooked", LookMode.Value);
            if (giltLooked == null) giltLooked = new List<int>();
            Scribe_Collections.Look(ref mirrorNear, "osMirrorNear", LookMode.Value, LookMode.Value);
            if (mirrorNear == null) mirrorNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref whaleNear, "osWhaleNear", LookMode.Value, LookMode.Value);
            if (whaleNear == null) whaleNear = new Dictionary<int, int>();
            Scribe_Values.Look(ref fallingId, "osFallingId", 0);
            Scribe_Values.Look(ref fallAt, "osFallAt", 0);
            Scribe_Collections.Look(ref maskFooled, "osMaskFooled", LookMode.Value, LookMode.Value);
            if (maskFooled == null) maskFooled = new Dictionary<int, int>();
            Scribe_Collections.Look(ref wished, "osWished", LookMode.Value);
            if (wished == null) wished = new List<int>();
            Scribe_Values.Look(ref moonRose, "osMoonRose", false);
            Scribe_Values.Look(ref showOn, "osShowOn", false);
            Scribe_Values.Look(ref matinee, "osMatinee", false);
            Scribe_Collections.Look(ref orbitNear, "osOrbitNear", LookMode.Value, LookMode.Value);
            if (orbitNear == null) orbitNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref sunned, "osSunned", LookMode.Value);
            if (sunned == null) sunned = new List<int>();
            Scribe_Collections.Look(ref usherNear, "osUsherNear", LookMode.Value, LookMode.Value);
            if (usherNear == null) usherNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref seated, "osSeated", LookMode.Value);
            if (seated == null) seated = new List<int>();
            Scribe_Collections.Look(ref deepFinds, "osDeepFinds", LookMode.Value);
            if (deepFinds == null) deepFinds = new List<int>();
            Scribe_Collections.Look(ref poseNear, "osPoseNear", LookMode.Value, LookMode.Value);
            if (poseNear == null) poseNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref posed, "osPosed", LookMode.Value);
            if (posed == null) posed = new List<int>();
            Scribe_Collections.Look(ref coated, "osCoated", LookMode.Value);
            if (coated == null) coated = new List<int>();
            Scribe_Collections.Look(ref towerNear, "osTowerNear", LookMode.Value, LookMode.Value);
            if (towerNear == null) towerNear = new Dictionary<int, int>();
            Scribe_Values.Look(ref towerSeen, "osTowerSeen", false);
            Scribe_Values.Look(ref liftStuck, "osLiftStuck", false);
            Scribe_Values.Look(ref liftRescued, "osLiftRescued", false);
            Scribe_Values.Look(ref stuckDiver, "osStuckDiver", -1);
            Scribe_Values.Look(ref stuckLift, "osStuckLift", -1);
            Scribe_Values.Look(ref stuckUntil, "osStuckUntil", 0);
            Scribe_Values.Look(ref stuckAt, "osStuckAt", IntVec3.Invalid);
            Scribe_Values.Look(ref liftFriendOf, "osLiftFriendOf", -1);
            Scribe_Values.Look(ref liftFriend, "osLiftFriend", -1);
            Scribe_Collections.Look(ref sealNear, "osSealNear", LookMode.Value, LookMode.Value);
            if (sealNear == null) sealNear = new Dictionary<int, int>();
            Scribe_Collections.Look(ref presented, "osPresented", LookMode.Value);
            if (presented == null) presented = new List<int>();
            Scribe_Collections.Look(ref stepOn, "osStepOn", LookMode.Value, LookMode.Value);
            if (stepOn == null) stepOn = new Dictionary<int, int>();
            Scribe_Collections.Look(ref rode, "osRode", LookMode.Value, LookMode.Value);
            if (rode == null) rode = new Dictionary<int, int>();
            Scribe_Collections.Look(ref whistled, "osWhistled", LookMode.Value);
            if (whistled == null) whistled = new List<int>();
            Scribe_Collections.Look(ref dived, "osDived", LookMode.Value);
            if (dived == null) dived = new List<int>();
            Scribe_Collections.Look(ref lured, "osLured", LookMode.Value);
            if (lured == null) lured = new List<int>();
            Scribe_Collections.Look(ref punched, "osPunched", LookMode.Value);
            if (punched == null) punched = new List<int>();
            Scribe_Collections.Look(ref fareSpotted, "osFareSpotted", LookMode.Value);
            if (fareSpotted == null) fareSpotted = new List<int>();
            Scribe_Collections.Look(ref drained, "osDrained", LookMode.Value);
            if (drained == null) drained = new List<int>();
            Scribe_Collections.Look(ref loofahed, "osLoofahed", LookMode.Value);
            if (loofahed == null) loofahed = new List<int>();
            Scribe_Collections.Look(ref buckets, "osBuckets", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (tried == null) tried = new List<int>();
                if (ticking == null) ticking = new Dictionary<int, int>();
                if (looked == null) looked = new Dictionary<int, int>();
                if (hatched == null) hatched = new Dictionary<int, int>();
                if (gazed == null) gazed = new Dictionary<int, int>();
                if (nested == null) nested = new List<int>();
                if (picked == null) picked = new List<int>();
                if (cards == null) cards = new List<int>();
                if (jars == null) jars = new List<int>();
                if (chipped == null) chipped = new List<int>();
                if (licked == null) licked = new List<int>();
                if (heard == null) heard = new List<int>();
                if (buckets == null) buckets = new List<int>();
                if (inspired == null) inspired = new List<int>();
                if (lookedInto == null) lookedInto = new List<int>();
            }
        }
    }
}
