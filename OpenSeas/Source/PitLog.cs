// THE PIT LOG: every creature of the cesspit a colonist has seen, layer by layer, season by season, day and night.
//
//  - SEEING. Every few seconds on a cesspit layer (or in its crystal shallows), a cesspit creature within 10 cells of
//    a colonist, in their line of sight, goes into the log if it is not there yet ("New in the pit log: ...").
//  - THE BOOK. "Pit log" on any colonist down there, or on a layer's hole: every biome of every layer, its day life and
//    its night life, what has been seen by name and what has not as "???". The deepest layer reached is kept too.
//  - THE COLLECTOR. At 10, 25, 50, 75 and 100 creatures seen, and at all of them, a collector of such things pays
//    for the colony's notes, in silver, more each time.
//
//  - CHAPTERS (round 1217): when every day and night creature of one place (a biome) is in the log, a letter closes
//    its chapter, listing them, and the collector pays 100 silver for it. Once a place (chapters, saved).
//  - WHAT THE CESSPIT REMEMBERS (round 600): the pieces of its history learned so far (PitHistory).
//
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitLog : GameComponent
    {
        public Dictionary<string, int> seen = new Dictionary<string, int>();   // creature (its item's defName) -> tick first seen
        public int deepest;
        public List<string> chapters = new List<string>();                         // places whose every creature is in the log (round 1217)
        public Dictionary<string, string> taken = new Dictionary<string, string>();  // rare visitor -> who first took one (round 585)
        public Dictionary<string, string> bankNamed = new Dictionary<string, string>();   // creature defName -> the colonist Bank named it after (PitBounty, round 1270)
        public List<string> pitBorn = new List<string>();                            // divers with ten marks, by name (PitHardened, round 1251)
        public List<string> yolkScarred = new List<string>();                     // creatures seen grown out of an orchard hatchling (PitOrchard, round 1280)
        public int inkRead;                                                        // lines of the ink squids' marks copied (PitInkMarks, round 1272)
        public bool libraryCandle;                                                 // the librarian's candle end has come home (PitLibrary, round 1571)
        public bool answered;                                                      // the open eye has been found (PitEye, round 601)
        public bool ladleLeft;                                                     // the pale cook has left its ladle (PitKitchen, round 1299)
        public bool soulsTold;                                                     // the children at night in the drowned school, the first time (PitSchoolSouls)
        public bool duskTold, dawnTold;                                            // the first dusk and dawn below (PitDuskDawn, round 1181)
        public int wreckLogs;                                                      // wrecks' logbooks found (PitGraveyard, round 1183)
        public int voices;                                                         // salt pillars heard, all dives (PitSalt, round 611)
        public int walrusRode = -1;                                                // the last time the claimed walrus took a party down (CesspitDive, round 1320)
        public bool harmonyTold;                                                   // two of the diva's partners have sung her song together (PitStage, round 1316)
        public bool steamEel;                                                      // the steam eel has come up the beach spring (PitBath, round 1314)
        public int lookBackId = -1; public string lookedBackFace;                     // round 1402: who the last salt voice asked not to look back; whose face the new pillar has
        public List<int> sevenIds = new List<int>(), sevenRuns = new List<int>(); public int manEaterFriend = -1;  // round 1403: dives running each diver fed the man-eater at seven; whom it follows
        public int draye;                                                          // Wil and Wenna Draye: 0 not met, 1 Wenna due, 2 asked, 3 Wil first, 4 Wenna first, 5 together (PitSalt, round 1302)
        public List<int> anemoneStings = new List<int>(), anemoneWise = new List<int>();  // round 1605: one entry per snow anemone sting; divers who know the trick (PitThorns)
        public int exhibit = -1;                                                   // the last exhibit, out of the tank (PitAquarium, round 628)
        public bool noonTold, noonFed, noonHint;                                   // round 629: fed at the door, habit broken
        public int noonDay = -1;
        public IntVec3 noonCell = IntVec3.Invalid;
        public bool whale;                                                         // the unclaimed walrus, claimed (PitLost, round 636)
        public List<int> crowned = new List<int>();                                // looked at by a crownfish (PitCrown, round 1126)
        public List<int> scrubbed = new List<int>();                               // scrubbed by the bath matron (PitBath, round 648)
        public int springHotUntil;                                                 // a token dropped down the beach spring (round 649)
        public bool springTipped;
        public List<string> springBottles = new List<string>();                   // round 1407: bottles poured down the hot spring, waiting in the bathhouse pipes (PitBath.Bobbing)                                                  // and its next burp is generous
        public List<int> duet = new List<int>();                                   // sang with the diva (PitStage, round 652)
        public bool duetTold;
        public int duetDay = -1, divaYear = -1;                                    // THE DIVA ON THE BEACH: the day of the first duet, the last year she came up (PitStage, round 1317)
        public List<string> plays = new List<string>();                             // plays on programmes collected (PitStage, round 657)
        public int domeSeason = -1;                                                 // round 1391: the last season something came down through the dome
        public List<int> mesmerTally = new List<int>();                             // round 1389: one entry per time a colonist was mesmerised by the pendulum
        public string foreseenKey; public int foreseenDepth = -1;                   // round 1388: the layer below, seen down a telescope
        public int cometDay = -1;                                                   // round 1387: the night the great star chart says a comet crosses
        public List<int> cometThanks = new List<int>();                             // round 1385: colonists whose comet wish came true, owing the wishing floor a coin
        public List<PitWishEntry> wishBook = new List<PitWishEntry>(); public bool wishBookSent;   // round 1631: every wish made below, written down (PitWishes.Write); the wish book has come down a bucket
        public Dictionary<string, string> rareEaten = new Dictionary<string, string>();   // round 1632: rare visitor -> the first colonist to eat a dish of it (PitFeast.First)
        public List<int> chartStudied = new List<int>();                            // round 1384: colonists who have studied a star chart
        public List<string> charted = new List<string>();                         // constellations charted in the drowned observatory (round 670)
        public bool nurseryAsleep;                                                 // every cradle rocked in one dive (PitNursery, round 689)
        public List<string> posted = new List<string>();                            // letters posted to the colony's dead, "dead|writer|deadName|writerName" (PitPost, round 691)
        public List<string> written = new List<string>();                           // "writer|dead": who has written to whom
        public bool philatelistCame;                                                // the philatelist's visit for the framed album (round 1367)
        public List<int> misprints = new List<int>(); public bool misprintsFull;   // round 1401: the second album, of misprints
        public List<int> stamps = new List<int>();                                  // stamp designs stuck into the colony's album (PitPost, round 698)
        public int sortedLetters;
        public List<string> fairGone = new List<string>();                          // the drowned fairground's goes the colony has had (PitFair, round 709)
        public bool fairDone;
        public List<string> fairAgain = new List<string>(); public int fairRounds;     // round 1396: the whole fair done again, and again
        public List<string> stationsSeen = new List<string>();                      // the drowned line's stations spotted, ever (PitStation, round 729)
        public List<int> fareDodgers = new List<int>();                             // round 1570: divers who have got past the guard swordfish on a fair ticket, ever
        public bool lineDone;
        public List<string> keeperLog = new List<string>();                         // the drowned lighthouse keeper's log, an entry a dive (PitLighthouse, round 731)
        public int stairSteps;
        public List<string> socksOdd = new List<string>();                          // odd socks from the drowned launderette, waiting for their pair (round 780)
        public List<string> socksPaired = new List<string>();                       // socks paired at last
        public List<string> roomKeys = new List<string>();                            // room keys from the drowned hotel's front desks, ever (round 850)
        public List<string> guestBook = new List<string>();                           // the drowned hotel's guest book, "name|room", ever (round 857)
        public bool studioPacked;                                                     // every portrait given: the photographer packed up (round 849)
        public List<string> skatesHired = new List<string>();                         // skates hired at the drowned roller rink, ever (round 860)
        public List<string> flavoursTasted = new List<string>();                      // flavours scooped at the drowned ice-cream parlour, ever (round 870)
        public List<string> birdsHome = new List<string>();                           // racing pigeons clocked in at the drowned pigeon loft, ever (round 1110)
        public List<string> boatsThrough = new List<string>();                        // boats let through the drowned canal lock, ever (round 1100)
        public List<string> jarsOpened = new List<string>();                          // jars of honey opened at the drowned apiary, ever (round 1090)
        public List<string> coilsLaidOut = new List<string>();                        // coils laid out at the drowned ropewalk, ever (round 1080)
        public List<string> cheesesUnwrapped = new List<string>();                    // cheeses unwrapped at the drowned dairy, ever (round 1070)
        public List<string> casksTapped = new List<string>();                         // casks tapped at the drowned brewery, ever (round 1060)
        public List<string> slatesDone = new List<string>();                          // jobs done at the drowned smithy, ever (round 1050)
        public List<string> handprints = new List<string>();                          // colonists whose handprint a clay potter wasp took at the drowned pottery (round 1042)
        public List<string> potsThrown = new List<string>();                          // colonists who threw a pot of their own at the drowned pottery's small wheel, ever (round 1524)
        public List<string> potsFired = new List<string>();                           // pots fired at the drowned pottery, ever (round 1040)
        public List<string> sacksGround = new List<string>();                         // sacks ground at the drowned watermill, ever (round 1030)
        public List<string> boatsLaunched = new List<string>();                       // boats launched at the drowned boatyard, ever (round 1020)
        public List<string> testsPassed = new List<string>();                         // divers who have passed the garage's annual test, ever (round 1016)
        public List<string> jobsDone = new List<string>();                            // jobs done at the drowned motor garage, ever (round 1010)
        public List<int> registerIds = new List<int>();                               // divers who have signed the drowned town hall's register, ever (round 1008)
        public List<string> registerNames = new List<string>();                       // their names, in the order they signed (round 1008)
        public List<string> noticesRead = new List<string>();                         // notices read out at the drowned town hall, ever (round 1000)
        public List<string> forecastsRead = new List<string>();                       // forecasts read out at the drowned weather station, ever (round 990)
        public List<string> patientsDischarged = new List<string>();                  // patients discharged from the drowned cottage hospital, ever (round 980)
        public List<string> gamesFinished = new List<string>();                       // games finished at the drowned bowling alley, ever (round 970)
        public List<string> pledgesRedeemed = new List<string>();                     // pledges redeemed at the drowned pawnshop, ever (round 960)
        public List<string> rescuesThanked = new List<string>();                      // rescues thanked at the drowned fire station, ever (round 950)
        public List<string> figuresNamed = new List<string>();                        // wax figures named at the drowned waxworks, ever (round 940)
        public List<string> headlinesPrinted = new List<string>();                    // headlines printed at the drowned printing works, ever (round 930)
        public List<string> callsPut = new List<string>();                            // calls put through at the drowned telephone exchange, ever (round 920)
        public bool canalClosed;                                                      // every boat let through: the last boat (round 1109)
        public List<string> canalCrew = new List<string>();                           // who was there for the last boat (round 1109)
        public bool apiaryClosed;                                                     // every jar opened: the last jar (round 1099)
        public List<string> apiaryCrew = new List<string>();                          // who was there for the last jar (round 1099)
        public bool ropewalkClosed;                                                   // every coil laid out: the last coil (round 1089)
        public List<string> ropewalkCrew = new List<string>();                        // who was there for the last coil (round 1089)
        public bool dairyClosed;                                                      // every cheese unwrapped: the last cheese (round 1079)
        public List<string> dairyCrew = new List<string>();                           // who was there for the last cheese (round 1079)
        public bool breweryClosed;                                                    // every cask tapped: the last cask (round 1069)
        public List<string> breweryCrew = new List<string>();                         // who was there for the last cask (round 1069)
        public bool smithyClosed;                                                     // every slate done: the last job (round 1059)
        public List<string> smithyCrew = new List<string>();                          // who was there for the last job (round 1059)
        public bool potteryClosed;                                                    // every pot fired: the last firing (round 1049)
        public bool millClosed;                                                       // every sack ground: the last sack (round 1039)
        public List<string> millCrew = new List<string>();                            // who was there for the last sack (round 1039)
        public bool boatyardClosed;                                                   // every boat launched: the last launch (round 1029)
        public List<string> lastLaunchCrew = new List<string>();                      // who was there at the last launch (round 1029)
        public bool garageClosed;                                                     // every job done: the last job (round 1019)
        public bool townHallClosed;                                                   // every notice read out: the freedom of the town (round 1009)
        public bool weatherClosed;                                                    // every forecast read out: the last forecast (round 999)
        public bool hospitalClosed;                                                   // every patient discharged: the last patient (round 989)
        public bool lanesClosed;                                                      // every game finished: the last game (round 979)
        public bool pawnshopClosed;                                                   // every pledge redeemed: the last pledge (round 969)
        public bool fireStationClosed;                                                // every rescue thanked: the last rescue (round 959)
        public bool waxworksClosed;                                                   // every figure named: the last figure (round 949)
        public bool printworksClosed;                                                 // every headline printed: the last edition (round 939)
        public bool exchangeClosed;                                                   // every call put through: the last call (round 929)
        public bool bandstandClosed;                                                  // every tune heard: the last tune (round 919)
        public List<string> tunesHeard = new List<string>();                          // tunes the drowned bandstand has played for the colony, ever (round 910)
        public bool tailorClosed;                                                     // every suit measured: the last suit (round 909)
        public List<string> suitsMeasured = new List<string>();                       // suits let out for divers at the drowned tailor's shop, ever (round 900)
        public bool chemistClosed;                                                    // every remedy given: the last prescription (round 899)
        public List<string> remediesGiven = new List<string>();                       // remedies dispensed at the drowned chemist's shop, ever (round 890)
        public bool barberClosed;                                                     // every style cut: the last customer (round 889)
        public List<string> stylesCut = new List<string>();                           // styles cut at the drowned barber's shop, ever (round 880)
        public List<string> barberVisits = new List<string>();                        // a colonist's name for each dive they had a haircut at the barber's (round 1532)
        public bool parlourClosed;                                                    // every flavour tasted: the last flavour (round 879)
        public bool rinkClosed;                                                       // every pair of skates hired: the last skate (round 869)
        public int racesWon;                                                          // races won against roller stoats (round 866)
        public List<string> songsPlayed = new List<string>();                         // divers' songs on the drowned rink's organ, "name|tune", ever (round 864)
        public bool hotelCheckedOut;                                                  // every room key held: checked out of the drowned hotel (round 859)
        public int groupPhotos;                                                       // group photographs taken by tripod giraffes (round 844)
        public int portraitsFramed;                                                   // photographs fixed and framed by darkroom moles (round 842)
        public List<string> portraitsTaken = new List<string>();                      // portraits from the drowned studio's cameras, ever (round 840)
        public bool bakeryShut;                                                      // every loaf tasted: the baker shut the ovens (round 839)
        public int ovensOpened;                                                       // ovens opened in the drowned bakery, ever (round 831)
        public List<string> loavesTasted = new List<string>();                        // loaves from the drowned ovens, ever (round 830)
        public bool toyshopClosed;                                                   // every toy wound: closing time (round 829)
        public List<string> toysWound = new List<string>();                          // tin toys wound in the drowned toyshop, ever (round 820)
        public bool theEnd;                                                          // every film seen: the seventeenth played (round 819)
        public int reelsTaken;                                                       // film reels taken home from the drowned cinema (round 818)
        public List<string> filmsSeen = new List<string>();                          // films seen in the drowned cinema, ever (round 810)
        public bool gardenerMet;                                                     // the gardener came out of the shed (round 809)
        public bool seedTray;                                                        // the seed tray has come home (round 802)
        public List<string> seedsSprouted = new List<string>();                      // packets that have come up in it
        public List<int> shedAdvice = new List<int>();                               // advice heard through the gardener's shed door (round 801)
        public List<string> seedPackets = new List<string>();                       // seed packets from the drowned greenhouse, ever (round 800)
        public bool lastDayOfTerm;                                                   // every lesson learned: the school let out (round 799)
        public int rosettes;                                                         // sports days won in the drowned school (round 797)
        public bool schoolReport;                                                    // the school report has come home (round 794)
        public bool schoolPhoto;                                                     // the school photograph has come home (round 1490)
        public List<int> photoIds = new List<int>();                                 // divers in the school photograph, and their names
        public List<string> photoNames = new List<string>();
        public int goldStars;                                                        // right answers on the drowned school's blackboards (round 790)
        public List<string> lessonsLearned = new List<string>();                     // questions the colony has answered right, ever
        public bool allPaired;                                                       // every sock of the launderette paired: the last basket (round 789)
        public bool sockDrawer;                                                      // the sock drawer has been given, at the first pair (round 784)
        public bool lastWaltz;                                                       // every dance danced: the last waltz (round 779)
        public int wallflowerDances;                                                 // times the wallflower tapir has been asked to dance (round 776)
        public List<string> danceCard = new List<string>();                        // dances danced in the drowned ballroom, ever (round 770)
        public List<string> skySeen = new List<string>();                          // constellations of the sky that never was, seen on the drowned planetarium's dome (round 760)
        public Dictionary<int, int> napkinDay = new Dictionary<int, int>();           // star -> the day they last signed a napkin to keep (round 1357)
        public Dictionary<int, int> greasepainted = new Dictionary<int, int>();       // colonist -> tick they last put on the understudy's greasepaint (round 1353)
        public Dictionary<int, string> notices = new Dictionary<int, string>();      // colonist -> the play they had an ovation in, the paper due next morning (round 1352)
        public Dictionary<int, string> fortunes = new Dictionary<int, string>();     // colonist -> an inkwell's fortune waiting to come true (round 1331)
        public Dictionary<int, int> bathedLast = new Dictionary<int, int>();          // colonist -> tick last in a hot bath, or of the matron's last bar of soap (round 1328)
        public Dictionary<int, int> skyLooks = new Dictionary<int, int>();            // colonist -> times they have looked up at the planetarium's dome (round 769)
        public bool skyNamed;                                                       // the twenty-fifth constellation has been named (round 769)
        public string skyName;
        public bool neverGlobe;                                                     // the celestial globe of the sky that never was has been given (round 763)
        public int showerSeason = -1;                                               // the quadrum (days passed / 15) of the planetarium's last meteor shower (round 1477)
        public bool storeClosed;                                                    // the drowned department store's closing-down sale has been (PitStore, round 759)
        public int storeDeepest;                                                    // the deepest floor of the drowned department store reached, ever (PitStore, round 750)
        public List<int> bestIds = new List<int>(); public List<float> bestScores = new List<float>(); public float lidoRecord; public string lidoRecordBy;   // round 1464: the lido's scoreboard
        public int galaDives;                                                       // dives off the drowned lido's boards, ever (PitLido, round 749)
        public bool freezerGot;                                                     // the lido cafe's freezer brought home (round 1451)
        public bool lidoPulled;                                                     // a drowning diver pulled out by the lifeguard (round 1448)
        public bool galaGold;                                                       // the second gala, against the seals (round 1466)
        public bool galaWon;                                                        // ... and the diving gala won
        public bool keeperRelieved;                                                 // the drowned lighthouse's keeper has handed over the light (round 739)
        public bool stationCat;                                                     // the drowned train's cat has got off and come home (PitStation, round 728)
        public List<int> jumboPatIds = new List<int>(), jumboPatDives = new List<int>(); public int jumboFriend = -1;   // round 1410: dives each diver has patted old jumbo; whom he follows
        public bool loftDone;                                                       // round 1416: every bird in the race book is home; the racing clock came home
        public bool broomBarTold;                                                   // round 1411: the broom has swept the sushi bar on its own (a message the first time)
        public List<int> trimIds = new List<int>(), trimDives = new List<int>(); public int assistantKeeper = -1;   // round 1440: dives each diver trimmed the lighthouse wick; the assistant keeper
        public bool lureTold;                                                       // round 1442: the false light has drawn an animal in at home (a message, once)
        public int stationCatId; public bool catRatTold;                           // round 1435: which pawn the station cat is; it has been seen to catch a rat
        public bool catBoard;                                                       // the station cat's name has come up on a departures board (PLATFORM 9)
        public bool globesSet;                                                      // round 1434: all eight snow globes in one room; the ninth (the colony's own) came
        public string foreWeather; public int foreMap = -1;                         // round 1431: tomorrow's weather, seen through the keeper's telescope with the astronomer's eye, and for which map
        public int ticketsCashed; public bool topShelf;                             // round 1430: fair tickets cashed in, ever; the top-shelf prize (a carousel horse) has been won
        public int paradeAt, seasonsBack; public bool backTold;                     // round 1428: tick of the last parade; how many times the menagerie has come back; the letter told
        public int paradeDayAt;                                                     // round 1427: tick of the last parade day at home (drum, steam organ and carousel horse)
        public bool mermaidFound, manEaterMet;                                      // round 1426: the menagerie's true boards found (new boards painted after them)
        public bool mermaidBack;                                                    // round 1423: the mermaid's scale has been given back to her; she left her comb
        public bool trayFound, trayTold;                                            // round 1422: the peanut-seller's tray has turned up in an empty cage; it has been seen keeping peanut crabs fresh
        public bool bucketFound;                                                    // round 1421: the keeper's feeding bucket has turned up in an empty cage (once a game)
        public bool ledgerRead;                                                     // round 1409: the keeper's ledger has been read: the boards at home say whether they lied
        public bool paradeDone;                                                     // the drowned menagerie's last parade has gone round (PitMenagerie, round 719)                                                       // ... and the big wheel has stopped for them                                                   // letters sorted in the drowned post office, ever: a mailbag every twentieth (round 697)
        public int understudyApplause, understudyCame;                              // round 1354: dives the understudy was applauded in; 1 once it came up to the beach
        public bool grandfatherComing, grandfatherHome;                             // round 1382: the grandfather follows the winders up
        public int prosceniumDay = -1;                                              // round 1380: the last day the proscenium was topped up
        public List<int> encoreTally = new List<int>(); public Pawn joinedCompany;  // round 1399: encores per colonist; who stayed with the company
        public int company;                                                         // the drowned company's visits: 1 at seven plays, 2 at the full season
        public bool matronUp;                                                      // she has come up the pipes to the beach spring
        public List<Thing> fellUp = new List<Thing>();                             // what fell up in the upside-down sea, to come down again (PitFallUp, round 1283)
        public int fellFrom;
        public List<Thing> filed = new List<Thing>();                              // filed by the night porter, to be handed back (round 632)
        public List<int> reported = new List<int>();                               // dead colonists reported lost to the clerk shrimp (round 631)
        public List<int> lostOwn = new List<int>();                                // divers who have found their own lost thing (PitLost, round 630)
        public int tanks;                                                          // dry tanks opened with the turnkey's key (PitAquarium, round 627)
        public int history;                                                        // pieces of the cesspit's history learned (PitHistory, round 600)
        public List<string> historyBy = new List<string>();                        // round 1657: how, by whom and when each piece was learned ("" before then)
        public const float Range = 10f;
        public const float EyeRange = 10f;       // near the drifting eye, a diver sees the whole layer (round 581)
        static readonly int[] Marks = { 10, 25, 50, 75, 100 };

        public PitLog(Game g) { }

        public static PitLog Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitLog>(); } }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref seen, "osPitLogSeen", LookMode.Value, LookMode.Value);
            Scribe_Values.Look(ref deepest, "osPitLogDeepest", 0);
            Scribe_Values.Look(ref inkRead, "osPitLogInkRead", 0);
            Scribe_Values.Look(ref libraryCandle, "osPitLogLibraryCandle", false);
            Scribe_Collections.Look(ref yolkScarred, "osPitLogYolkScarred", LookMode.Value);
            if (yolkScarred == null) yolkScarred = new List<string>();
            if (seen == null) seen = new Dictionary<string, int>();
            Scribe_Collections.Look(ref taken, "osPitLogTaken", LookMode.Value, LookMode.Value);
            if (taken == null) taken = new Dictionary<string, string>();
            Scribe_Collections.Look(ref bankNamed, "osPitLogBankNamed", LookMode.Value, LookMode.Value);
            if (bankNamed == null) bankNamed = new Dictionary<string, string>();
            Scribe_Collections.Look(ref pitBorn, "osPitLogPitBorn", LookMode.Value);
            if (pitBorn == null) pitBorn = new List<string>();
            Scribe_Collections.Look(ref chapters, "osPitLogChapters", LookMode.Value);
            if (chapters == null) chapters = new List<string>();
            Scribe_Values.Look(ref history, "osPitLogHistory", 0);
            Scribe_Collections.Look(ref historyBy, "osPitLogHistoryBy", LookMode.Value);
            if (historyBy == null) historyBy = new List<string>();
            Scribe_Values.Look(ref voices, "osPitLogVoices", 0);
            Scribe_Values.Look(ref draye, "osPitLogDraye", 0);
            Scribe_Collections.Look(ref anemoneStings, "osPitLogAnemoneStings", LookMode.Value);
            if (anemoneStings == null) anemoneStings = new List<int>();
            Scribe_Collections.Look(ref anemoneWise, "osPitLogAnemoneWise", LookMode.Value);
            if (anemoneWise == null) anemoneWise = new List<int>();
            Scribe_Collections.Look(ref sevenIds, "osPitLogSevenIds", LookMode.Value);
            Scribe_Collections.Look(ref sevenRuns, "osPitLogSevenRuns", LookMode.Value);
            if (sevenIds == null || sevenRuns == null || sevenIds.Count != sevenRuns.Count) { sevenIds = new List<int>(); sevenRuns = new List<int>(); }
            Scribe_Values.Look(ref manEaterFriend, "osPitLogManEaterFriend", -1);
            Scribe_Values.Look(ref lookBackId, "osPitLogLookBackId", -1);
            Scribe_Values.Look(ref lookedBackFace, "osPitLogLookedBackFace");
            Scribe_Values.Look(ref steamEel, "osPitLogSteamEel", false);
            Scribe_Values.Look(ref harmonyTold, "osPitLogHarmonyTold", false);
            Scribe_Values.Look(ref walrusRode, "osPitLogWalrusRode", -1);
            Scribe_Values.Look(ref tanks, "osPitLogTanks", 0);
            Scribe_Collections.Look(ref lostOwn, "osPitLogLostOwn", LookMode.Value);
            if (lostOwn == null) lostOwn = new List<int>();
            Scribe_Collections.Look(ref reported, "osPitLogReported", LookMode.Value);
            if (reported == null) reported = new List<int>();
            Scribe_Collections.Look(ref fellUp, "osPitLogFellUp", LookMode.Deep);
            if (fellUp == null) fellUp = new List<Thing>();
            fellUp.RemoveAll(x => x == null);
            Scribe_Values.Look(ref fellFrom, "osPitLogFellFrom", 0);
            Scribe_Collections.Look(ref filed, "osPitLogFiled", LookMode.Deep);
            if (filed == null) filed = new List<Thing>();
            filed.RemoveAll(x => x == null);
            Scribe_Values.Look(ref whale, "osPitLogWhale", false);
            Scribe_Collections.Look(ref crowned, "osPitLogCrowned", LookMode.Value);
            if (crowned == null) crowned = new List<int>();
            Scribe_Collections.Look(ref scrubbed, "osPitLogScrubbed", LookMode.Value);
            if (scrubbed == null) scrubbed = new List<int>();
            Scribe_Values.Look(ref matronUp, "osPitLogMatronUp", false);
            Scribe_Collections.Look(ref duet, "osPitLogDuet", LookMode.Value);
            if (duet == null) duet = new List<int>();
            Scribe_Values.Look(ref duetTold, "osPitLogDuetTold", false);
            Scribe_Values.Look(ref duetDay, "osPitLogDuetDay", -1);
            Scribe_Values.Look(ref divaYear, "osPitLogDivaYear", -1);
            Scribe_Collections.Look(ref plays, "osPitLogPlays", LookMode.Value);
            if (plays == null) plays = new List<string>();
            Scribe_Values.Look(ref company, "osPitLogCompany", 0);
            Scribe_Collections.Look(ref encoreTally, "osPitLogEncoreTally", LookMode.Value);
            if (encoreTally == null) encoreTally = new List<int>();
            Scribe_References.Look(ref joinedCompany, "osPitLogJoinedCompany", true);
            Scribe_Values.Look(ref prosceniumDay, "osPitLogProsceniumDay", -1);
            Scribe_Values.Look(ref grandfatherComing, "osPitLogGrandfatherComing", false);
            Scribe_Values.Look(ref grandfatherHome, "osPitLogGrandfatherHome", false);
            Scribe_Values.Look(ref understudyApplause, "osPitLogUnderstudyApplause", 0);
            Scribe_Values.Look(ref understudyCame, "osPitLogUnderstudyCame", 0);
            Scribe_Collections.Look(ref charted, "osPitLogCharted", LookMode.Value);
            Scribe_Collections.Look(ref chartStudied, "osPitLogChartStudied", LookMode.Value);
            if (chartStudied == null) chartStudied = new List<int>();
            Scribe_Collections.Look(ref cometThanks, "osPitLogCometThanks", LookMode.Value);
            if (cometThanks == null) cometThanks = new List<int>();
            Scribe_Collections.Look(ref wishBook, "osPitLogWishBook", LookMode.Deep);
            if (wishBook == null) wishBook = new List<PitWishEntry>();
            wishBook.RemoveAll(x => x == null);
            Scribe_Values.Look(ref wishBookSent, "osPitLogWishBookSent", false);
            Scribe_Collections.Look(ref rareEaten, "osPitLogRareEaten", LookMode.Value, LookMode.Value);
            if (rareEaten == null) rareEaten = new Dictionary<string, string>();
            Scribe_Values.Look(ref cometDay, "osPitLogCometDay", -1);
            Scribe_Values.Look(ref foreseenKey, "osPitLogForeseenKey", null);
            Scribe_Values.Look(ref foreseenDepth, "osPitLogForeseenDepth", -1);
            Scribe_Collections.Look(ref mesmerTally, "osPitLogMesmerTally", LookMode.Value);
            if (mesmerTally == null) mesmerTally = new List<int>();
            Scribe_Values.Look(ref domeSeason, "osPitLogDomeSeason", -1);
            if (charted == null) charted = new List<string>();
            Scribe_Values.Look(ref nurseryAsleep, "osPitLogNurseryAsleep", false);
            Scribe_Collections.Look(ref posted, "osPitLogPosted", LookMode.Value);
            if (posted == null) posted = new List<string>();
            Scribe_Collections.Look(ref written, "osPitLogWritten", LookMode.Value);
            if (written == null) written = new List<string>();
            Scribe_Values.Look(ref sortedLetters, "osPitLogSortedLetters", 0);
            Scribe_Collections.Look(ref fairGone, "osPitLogFairGone", LookMode.Value);
            if (fairGone == null) fairGone = new List<string>();
            Scribe_Values.Look(ref fairDone, "osPitLogFairDone", false);
            Scribe_Collections.Look(ref fairAgain, "osPitLogFairAgain", LookMode.Value);
            if (fairAgain == null) fairAgain = new List<string>();
            Scribe_Values.Look(ref fairRounds, "osPitLogFairRounds", 0);
            Scribe_Values.Look(ref paradeDone, "osPitLogParadeDone", false);
            Scribe_Values.Look(ref ledgerRead, "osPitLogLedgerRead", false);
            Scribe_Values.Look(ref bucketFound, "osPitLogBucketFound", false);
            Scribe_Values.Look(ref trayFound, "osPitLogTrayFound", false);
            Scribe_Values.Look(ref trayTold, "osPitLogTrayTold", false);
            Scribe_Values.Look(ref mermaidBack, "osPitLogMermaidBack", false);
            Scribe_Values.Look(ref mermaidFound, "osPitLogMermaidFound", false);
            Scribe_Values.Look(ref paradeDayAt, "osPitLogParadeDayAt", 0);
            Scribe_Values.Look(ref paradeAt, "osPitLogParadeAt", 0);
            Scribe_Values.Look(ref seasonsBack, "osPitLogSeasonsBack", 0);
            Scribe_Values.Look(ref backTold, "osPitLogBackTold", false);
            Scribe_Values.Look(ref ticketsCashed, "osPitLogTicketsCashed", 0);
            Scribe_Values.Look(ref topShelf, "osPitLogTopShelf", false);
            Scribe_Values.Look(ref foreWeather, "osPitLogForeWeather", null);
            Scribe_Values.Look(ref foreMap, "osPitLogForeMap", -1);
            Scribe_Values.Look(ref globesSet, "osPitLogGlobesSet", false);
            Scribe_Values.Look(ref stationCatId, "osPitLogStationCatId", 0);
            Scribe_Values.Look(ref catRatTold, "osPitLogCatRatTold", false);
            Scribe_Values.Look(ref catBoard, "osPitLogCatBoard", false);
            Scribe_Values.Look(ref lureTold, "osPitLogLureTold", false);
            Scribe_Collections.Look(ref trimIds, "osPitLogTrimIds", LookMode.Value);
            Scribe_Collections.Look(ref trimDives, "osPitLogTrimDives", LookMode.Value);
            if (trimIds == null || trimDives == null || trimIds.Count != trimDives.Count) { trimIds = new List<int>(); trimDives = new List<int>(); }
            Scribe_Values.Look(ref assistantKeeper, "osPitLogAssistantKeeper", -1);
            Scribe_Values.Look(ref manEaterMet, "osPitLogManEaterMet", false);
            Scribe_Values.Look(ref broomBarTold, "osPitLogBroomBarTold", false);
            Scribe_Values.Look(ref loftDone, "osPitLogLoftDone", false);
            Scribe_Collections.Look(ref jumboPatIds, "osPitLogJumboPatIds", LookMode.Value);
            Scribe_Collections.Look(ref jumboPatDives, "osPitLogJumboPatDives", LookMode.Value);
            if (jumboPatIds == null || jumboPatDives == null || jumboPatIds.Count != jumboPatDives.Count) { jumboPatIds = new List<int>(); jumboPatDives = new List<int>(); }
            Scribe_Values.Look(ref jumboFriend, "osPitLogJumboFriend", -1);
            Scribe_Values.Look(ref stationCat, "osPitLogStationCat", false);
            Scribe_Values.Look(ref stairSteps, "osPitLogStairSteps", 0);
            Scribe_Values.Look(ref keeperRelieved, "osPitLogKeeperRelieved", false);
            Scribe_Values.Look(ref galaDives, "osPitLogGalaDives", 0);
            Scribe_Collections.Look(ref bestIds, "osPitLogBestIds", LookMode.Value);
            Scribe_Collections.Look(ref bestScores, "osPitLogBestScores", LookMode.Value);
            if (bestIds == null || bestScores == null || bestIds.Count != bestScores.Count) { bestIds = new List<int>(); bestScores = new List<float>(); }
            Scribe_Values.Look(ref lidoRecord, "osPitLogLidoRecord", 0f);
            Scribe_Values.Look(ref lidoRecordBy, "osPitLogLidoRecordBy", null);
            Scribe_Values.Look(ref storeDeepest, "osPitLogStoreDeepest", 0);
            Scribe_Values.Look(ref storeClosed, "osPitLogStoreClosed", false);
            Scribe_Values.Look(ref neverGlobe, "osPitLogNeverGlobe", false);
            Scribe_Values.Look(ref showerSeason, "osPitLogShowerSeason", -1);
            Scribe_Collections.Look(ref fortunes, "osPitLogFortunes", LookMode.Value, LookMode.Value);
            if (fortunes == null) fortunes = new Dictionary<int, string>();
            Scribe_Collections.Look(ref notices, "osPitLogNotices", LookMode.Value, LookMode.Value);
            if (notices == null) notices = new Dictionary<int, string>();
            Scribe_Collections.Look(ref greasepainted, "osPitLogGreasepainted", LookMode.Value, LookMode.Value);
            if (greasepainted == null) greasepainted = new Dictionary<int, int>();
            Scribe_Collections.Look(ref napkinDay, "osPitLogNapkinDay", LookMode.Value, LookMode.Value);
            if (napkinDay == null) napkinDay = new Dictionary<int, int>();
            Scribe_Collections.Look(ref bathedLast, "osPitLogBathedLast", LookMode.Value, LookMode.Value);
            if (bathedLast == null) bathedLast = new Dictionary<int, int>();
            Scribe_Collections.Look(ref skyLooks, "osPitLogSkyLooks", LookMode.Value, LookMode.Value);
            if (skyLooks == null) skyLooks = new Dictionary<int, int>();
            Scribe_Values.Look(ref skyNamed, "osPitLogSkyNamed", false);
            Scribe_Values.Look(ref skyName, "osPitLogSkyName", null);
            Scribe_Collections.Look(ref skySeen, "osPitLogSkySeen", LookMode.Value);
            if (skySeen == null) skySeen = new List<string>();
            Scribe_Collections.Look(ref danceCard, "osPitLogDanceCard", LookMode.Value);
            if (danceCard == null) danceCard = new List<string>();
            Scribe_Values.Look(ref wallflowerDances, "osPitLogWallflowerDances", 0);
            Scribe_Values.Look(ref lastWaltz, "osPitLogLastWaltz", false);
            Scribe_Values.Look(ref sockDrawer, "osPitLogSockDrawer", false);
            Scribe_Values.Look(ref allPaired, "osPitLogAllPaired", false);
            Scribe_Values.Look(ref goldStars, "osPitLogGoldStars", 0);
            Scribe_Values.Look(ref schoolReport, "osPitLogSchoolReport", false);
            Scribe_Values.Look(ref schoolPhoto, "osPitLogSchoolPhoto", false);
            Scribe_Collections.Look(ref photoIds, "osPitLogPhotoIds", LookMode.Value);
            if (photoIds == null) photoIds = new List<int>();
            Scribe_Collections.Look(ref photoNames, "osPitLogPhotoNames", LookMode.Value);
            if (photoNames == null) photoNames = new List<string>();
            Scribe_Values.Look(ref rosettes, "osPitLogRosettes", 0);
            Scribe_Values.Look(ref lastDayOfTerm, "osPitLogLastDayOfTerm", false);
            Scribe_Collections.Look(ref seedPackets, "osPitLogSeedPackets", LookMode.Value);
            if (seedPackets == null) seedPackets = new List<string>();
            Scribe_Collections.Look(ref shedAdvice, "osPitLogShedAdvice", LookMode.Value);
            if (shedAdvice == null) shedAdvice = new List<int>();
            Scribe_Values.Look(ref seedTray, "osPitLogSeedTray", false);
            Scribe_Values.Look(ref gardenerMet, "osPitLogGardenerMet", false);
            Scribe_Collections.Look(ref filmsSeen, "osPitLogFilmsSeen", LookMode.Value);
            Scribe_Values.Look(ref reelsTaken, "osPitLogReelsTaken", 0);
            Scribe_Values.Look(ref theEnd, "osPitLogTheEnd", false);
            Scribe_Collections.Look(ref toysWound, "osPitLogToysWound", LookMode.Value);
            Scribe_Values.Look(ref toyshopClosed, "osPitLogToyshopClosed", false);
            Scribe_Collections.Look(ref loavesTasted, "osPitLogLoavesTasted", LookMode.Value);
            Scribe_Values.Look(ref ovensOpened, "osPitLogOvensOpened", 0);
            Scribe_Values.Look(ref bakeryShut, "osPitLogBakeryShut", false);
            Scribe_Collections.Look(ref portraitsTaken, "osPitLogPortraitsTaken", LookMode.Value);
            Scribe_Values.Look(ref portraitsFramed, "osPitLogPortraitsFramed", 0);
            Scribe_Values.Look(ref groupPhotos, "osPitLogGroupPhotos", 0);
            Scribe_Values.Look(ref studioPacked, "osPitLogStudioPacked", false);
            Scribe_Values.Look(ref hotelCheckedOut, "osPitLogHotelCheckedOut", false);
            Scribe_Collections.Look(ref skatesHired, "osPitLogSkatesHired", LookMode.Value);
            if (skatesHired == null) skatesHired = new List<string>();
            Scribe_Collections.Look(ref songsPlayed, "osPitLogSongsPlayed", LookMode.Value);
            if (songsPlayed == null) songsPlayed = new List<string>();
            Scribe_Values.Look(ref racesWon, "osPitLogRacesWon", 0);
            Scribe_Values.Look(ref rinkClosed, "osPitLogRinkClosed", false);
            Scribe_Values.Look(ref parlourClosed, "osPitLogParlourClosed", false);
            Scribe_Collections.Look(ref stylesCut, "osPitLogStylesCut", LookMode.Value);
            if (stylesCut == null) stylesCut = new List<string>();
            Scribe_Values.Look(ref barberClosed, "osPitLogBarberClosed", false);
            Scribe_Collections.Look(ref barberVisits, "osPitLogBarberVisits", LookMode.Value);
            if (barberVisits == null) barberVisits = new List<string>();
            Scribe_Collections.Look(ref remediesGiven, "osPitLogRemediesGiven", LookMode.Value);
            if (remediesGiven == null) remediesGiven = new List<string>();
            Scribe_Values.Look(ref chemistClosed, "osPitLogChemistClosed", false);
            Scribe_Collections.Look(ref suitsMeasured, "osPitLogSuitsMeasured", LookMode.Value);
            if (suitsMeasured == null) suitsMeasured = new List<string>();
            Scribe_Values.Look(ref tailorClosed, "osPitLogTailorClosed", false);
            Scribe_Collections.Look(ref tunesHeard, "osPitLogTunesHeard", LookMode.Value);
            if (tunesHeard == null) tunesHeard = new List<string>();
            Scribe_Values.Look(ref bandstandClosed, "osPitLogBandstandClosed", false);
            Scribe_Values.Look(ref exchangeClosed, "osPitLogExchangeClosed", false);
            Scribe_Values.Look(ref printworksClosed, "osPitLogPrintworksClosed", false);
            Scribe_Values.Look(ref waxworksClosed, "osPitLogWaxworksClosed", false);
            Scribe_Values.Look(ref fireStationClosed, "osPitLogFireStationClosed", false);
            Scribe_Values.Look(ref pawnshopClosed, "osPitLogPawnshopClosed", false);
            Scribe_Values.Look(ref lanesClosed, "osPitLogLanesClosed", false);
            Scribe_Values.Look(ref hospitalClosed, "osPitLogHospitalClosed", false);
            Scribe_Values.Look(ref canalClosed, "osPitLogCanalClosed", false);
            Scribe_Collections.Look(ref canalCrew, "osPitLogCanalCrew", LookMode.Value);
            if (canalCrew == null) canalCrew = new List<string>();
            Scribe_Values.Look(ref apiaryClosed, "osPitLogApiaryClosed", false);
            Scribe_Collections.Look(ref apiaryCrew, "osPitLogApiaryCrew", LookMode.Value);
            if (apiaryCrew == null) apiaryCrew = new List<string>();
            Scribe_Values.Look(ref ropewalkClosed, "osPitLogRopewalkClosed", false);
            Scribe_Collections.Look(ref ropewalkCrew, "osPitLogRopewalkCrew", LookMode.Value);
            if (ropewalkCrew == null) ropewalkCrew = new List<string>();
            Scribe_Values.Look(ref dairyClosed, "osPitLogDairyClosed", false);
            Scribe_Collections.Look(ref dairyCrew, "osPitLogDairyCrew", LookMode.Value);
            if (dairyCrew == null) dairyCrew = new List<string>();
            Scribe_Values.Look(ref breweryClosed, "osPitLogBreweryClosed", false);
            Scribe_Collections.Look(ref breweryCrew, "osPitLogBreweryCrew", LookMode.Value);
            if (breweryCrew == null) breweryCrew = new List<string>();
            Scribe_Values.Look(ref smithyClosed, "osPitLogSmithyClosed", false);
            Scribe_Collections.Look(ref smithyCrew, "osPitLogSmithyCrew", LookMode.Value);
            if (smithyCrew == null) smithyCrew = new List<string>();
            Scribe_Values.Look(ref potteryClosed, "osPitLogPotteryClosed", false);
            Scribe_Values.Look(ref millClosed, "osPitLogMillClosed", false);
            Scribe_Collections.Look(ref millCrew, "osPitLogMillCrew", LookMode.Value);
            if (millCrew == null) millCrew = new List<string>();
            Scribe_Values.Look(ref boatyardClosed, "osPitLogBoatyardClosed", false);
            Scribe_Collections.Look(ref lastLaunchCrew, "osPitLogLastLaunchCrew", LookMode.Value);
            if (lastLaunchCrew == null) lastLaunchCrew = new List<string>();
            Scribe_Values.Look(ref garageClosed, "osPitLogGarageClosed", false);
            Scribe_Values.Look(ref townHallClosed, "osPitLogTownHallClosed", false);
            Scribe_Values.Look(ref weatherClosed, "osPitLogWeatherClosed", false);
            Scribe_Collections.Look(ref callsPut, "osPitLogCallsPut", LookMode.Value);
            if (callsPut == null) callsPut = new List<string>();
            Scribe_Collections.Look(ref headlinesPrinted, "osPitLogHeadlinesPrinted", LookMode.Value);
            if (headlinesPrinted == null) headlinesPrinted = new List<string>();
            Scribe_Collections.Look(ref figuresNamed, "osPitLogFiguresNamed", LookMode.Value);
            if (figuresNamed == null) figuresNamed = new List<string>();
            Scribe_Collections.Look(ref rescuesThanked, "osPitLogRescuesThanked", LookMode.Value);
            if (rescuesThanked == null) rescuesThanked = new List<string>();
            Scribe_Collections.Look(ref pledgesRedeemed, "osPitLogPledgesRedeemed", LookMode.Value);
            if (pledgesRedeemed == null) pledgesRedeemed = new List<string>();
            Scribe_Collections.Look(ref birdsHome, "osPitLogBirdsHome", LookMode.Value);
            if (birdsHome == null) birdsHome = new List<string>();
            Scribe_Collections.Look(ref boatsThrough, "osPitLogBoatsThrough", LookMode.Value);
            if (boatsThrough == null) boatsThrough = new List<string>();
            Scribe_Collections.Look(ref jarsOpened, "osPitLogJarsOpened", LookMode.Value);
            if (jarsOpened == null) jarsOpened = new List<string>();
            Scribe_Collections.Look(ref coilsLaidOut, "osPitLogCoilsLaidOut", LookMode.Value);
            if (coilsLaidOut == null) coilsLaidOut = new List<string>();
            Scribe_Collections.Look(ref cheesesUnwrapped, "osPitLogCheesesUnwrapped", LookMode.Value);
            if (cheesesUnwrapped == null) cheesesUnwrapped = new List<string>();
            Scribe_Collections.Look(ref casksTapped, "osPitLogCasksTapped", LookMode.Value);
            if (casksTapped == null) casksTapped = new List<string>();
            Scribe_Collections.Look(ref slatesDone, "osPitLogSlatesDone", LookMode.Value);
            if (slatesDone == null) slatesDone = new List<string>();
            Scribe_Collections.Look(ref handprints, "osPitLogHandprints", LookMode.Value);
            if (handprints == null) handprints = new List<string>();
            Scribe_Collections.Look(ref potsThrown, "osPitLogPotsThrown", LookMode.Value);
            if (potsThrown == null) potsThrown = new List<string>();
            Scribe_Collections.Look(ref potsFired, "osPitLogPotsFired", LookMode.Value);
            if (potsFired == null) potsFired = new List<string>();
            Scribe_Collections.Look(ref sacksGround, "osPitLogSacksGround", LookMode.Value);
            if (sacksGround == null) sacksGround = new List<string>();
            Scribe_Collections.Look(ref boatsLaunched, "osPitLogBoatsLaunched", LookMode.Value);
            if (boatsLaunched == null) boatsLaunched = new List<string>();
            Scribe_Collections.Look(ref testsPassed, "osPitLogTestsPassed", LookMode.Value);
            if (testsPassed == null) testsPassed = new List<string>();
            Scribe_Collections.Look(ref jobsDone, "osPitLogJobsDone", LookMode.Value);
            if (jobsDone == null) jobsDone = new List<string>();
            Scribe_Collections.Look(ref registerIds, "osPitLogRegisterIds", LookMode.Value);
            if (registerIds == null) registerIds = new List<int>();
            Scribe_Collections.Look(ref registerNames, "osPitLogRegisterNames", LookMode.Value);
            if (registerNames == null) registerNames = new List<string>();
            Scribe_Collections.Look(ref noticesRead, "osPitLogNoticesRead", LookMode.Value);
            if (noticesRead == null) noticesRead = new List<string>();
            Scribe_Collections.Look(ref forecastsRead, "osPitLogForecastsRead", LookMode.Value);
            if (forecastsRead == null) forecastsRead = new List<string>();
            Scribe_Collections.Look(ref patientsDischarged, "osPitLogPatientsDischarged", LookMode.Value);
            if (patientsDischarged == null) patientsDischarged = new List<string>();
            Scribe_Collections.Look(ref gamesFinished, "osPitLogGamesFinished", LookMode.Value);
            if (gamesFinished == null) gamesFinished = new List<string>();
            Scribe_Collections.Look(ref flavoursTasted, "osPitLogFlavoursTasted", LookMode.Value);
            if (flavoursTasted == null) flavoursTasted = new List<string>();
            Scribe_Collections.Look(ref roomKeys, "osPitLogRoomKeys", LookMode.Value);
            if (roomKeys == null) roomKeys = new List<string>();
            Scribe_Collections.Look(ref guestBook, "osPitLogGuestBook", LookMode.Value);
            if (guestBook == null) guestBook = new List<string>();
            if (portraitsTaken == null) portraitsTaken = new List<string>();
            if (loavesTasted == null) loavesTasted = new List<string>();
            if (toysWound == null) toysWound = new List<string>();
            if (filmsSeen == null) filmsSeen = new List<string>();
            Scribe_Collections.Look(ref seedsSprouted, "osPitLogSeedsSprouted", LookMode.Value);
            if (seedsSprouted == null) seedsSprouted = new List<string>();
            Scribe_Collections.Look(ref lessonsLearned, "osPitLogLessonsLearned", LookMode.Value);
            if (lessonsLearned == null) lessonsLearned = new List<string>();
            Scribe_Collections.Look(ref socksOdd, "osPitLogSocksOdd", LookMode.Value);
            if (socksOdd == null) socksOdd = new List<string>();
            Scribe_Collections.Look(ref socksPaired, "osPitLogSocksPaired", LookMode.Value);
            if (socksPaired == null) socksPaired = new List<string>();
            Scribe_Values.Look(ref galaWon, "osPitLogGalaWon", false);
            Scribe_Values.Look(ref galaGold, "osPitLogGalaGold", false);
            Scribe_Values.Look(ref lidoPulled, "osPitLogLidoPulled", false);
            Scribe_Values.Look(ref freezerGot, "osPitLogFreezerGot", false);
            Scribe_Collections.Look(ref keeperLog, "osPitLogKeeperLog", LookMode.Value);
            if (keeperLog == null) keeperLog = new List<string>();
            Scribe_Collections.Look(ref stationsSeen, "osPitLogStationsSeen", LookMode.Value);
            if (stationsSeen == null) stationsSeen = new List<string>();
            Scribe_Collections.Look(ref fareDodgers, "osPitLogFareDodgers", LookMode.Value);
            if (fareDodgers == null) fareDodgers = new List<int>();
            Scribe_Values.Look(ref lineDone, "osPitLogLineDone", false);
            Scribe_Collections.Look(ref stamps, "osPitLogStamps", LookMode.Value);
            Scribe_Collections.Look(ref misprints, "osPitLogMisprints", LookMode.Value);
            if (misprints == null) misprints = new List<int>();
            Scribe_Values.Look(ref misprintsFull, "osPitLogMisprintsFull", false);
            Scribe_Values.Look(ref philatelistCame, "osPitLogPhilatelist", false);
            if (stamps == null) stamps = new List<int>();
            Scribe_Values.Look(ref springHotUntil, "osPitLogSpringHot", 0);
            Scribe_Values.Look(ref springTipped, "osPitLogSpringTipped", false);
            Scribe_Collections.Look(ref springBottles, "osPitLogSpringBottles", LookMode.Value);
            if (springBottles == null) springBottles = new List<string>();
            Scribe_Values.Look(ref exhibit, "osPitLogExhibit", -1);
            Scribe_Values.Look(ref noonTold, "osPitLogNoonTold", false);
            Scribe_Values.Look(ref noonFed, "osPitLogNoonFed", false);
            Scribe_Values.Look(ref noonHint, "osPitLogNoonHint", false);
            Scribe_Values.Look(ref noonDay, "osPitLogNoonDay", -1);
            Scribe_Values.Look(ref noonCell, "osPitLogNoonCell", IntVec3.Invalid);
            Scribe_Values.Look(ref answered, "osPitLogAnswered", false);
            Scribe_Values.Look(ref ladleLeft, "osPitLogLadleLeft", false);
            Scribe_Values.Look(ref soulsTold, "osPitLogSoulsTold", false);
            Scribe_Values.Look(ref duskTold, "osPitLogDuskTold", false);
            Scribe_Values.Look(ref dawnTold, "osPitLogDawnTold", false);
            Scribe_Values.Look(ref wreckLogs, "osPitLogWreckLogs", 0);
        }

        // TAKEN BY (round 585), from FishPawn.Kill: the first colonist to kill each rare visitor is remembered in the
        // log by name, and is proud of it. And whoever kills the leviathan calf will meet its mother (CesspitDive.calfKilled).
        public void Killed(FishPawn f, DamageInfo? dinfo)
        {
            if (f == null || f.Fish == null) return;
            string n = f.Fish.defName;
            Pawn by = dinfo.HasValue ? dinfo.Value.Instigator as Pawn : null;
            if (n == "Fish_Pit_LeviathanCalf" && by != null && by.Faction == Faction.OfPlayer)
            {
                CesspitDive d = CesspitDive.Get;
                if (d != null && !d.calfKilled)
                {
                    d.calfKilled = true;
                    try { PitGrudge.Start(); }                       // and the grudge lasts (PitGrudge.cs, round 1249)
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the leviathan's grudge: " + e, 81224468); }
                    Messages.Message("Somewhere far below, something very large has stopped, and is listening.", new LookTargets(f), MessageTypeDefOf.ThreatSmall, false);
                }
            }
            if (!PitBiomes.IsRare(n) || taken.ContainsKey(n) || by == null || by.Faction != Faction.OfPlayer || by.RaceProps == null || !by.RaceProps.Humanlike) return;
            taken[n] = by.Name != null ? by.Name.ToStringShort : by.LabelShort;
            PitThoughts.Give(by, "OS_PitThought_TookRare");
            Messages.Message(by.LabelShort + " is the first to take " + Find.ActiveLanguageWorker.WithIndefiniteArticle(f.Fish.label) + ". The pit log will remember it.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // every creature the cesspit has, by its biomes' day and night lists, in order
        // how many of the counted creatures have been seen (the open eye's are extra)
        public int Counted()
        {
            List<string> a = AllCreatures();
            int n = 0;
            for (int i = 0; i < a.Count; i++) if (seen.ContainsKey(a[i])) n++;
            return n;
        }

        static List<string> all;
        public static List<string> AllCreatures()
        {
            if (all != null) return all;
            var l = new List<string>();
            for (int i = 0; i < PitBiomes.All.Count; i++)
            {
                PitBiome b = PitBiomes.All[i];
                if (b.key == PitEye.Key) continue;        // the open eye is seen once or never, so it is not counted (round 601)
                foreach (string[] r in new string[][] { b.day, b.night })
                    if (r != null) for (int j = 0; j < r.Length; j++) if (!l.Contains(r[j]) && DefDatabase<ThingDef>.GetNamedSilentFail(r[j]) != null) l.Add(r[j]);
                string rare = PitBiomes.RareOf(b);        // its rare visitor, if it has one (round 578)
                if (rare != null && !l.Contains(rare)) l.Add(rare);
            }
            all = l;
            return l;
        }

        public bool Seen(string defName) { return defName != null && seen.ContainsKey(defName); }

        // ---------------------------------------------------------------- called by PitHunt on a cesspit map
        public void Look(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (depth > deepest) deepest = depth;
            List<Pawn> ours = new List<Pawn>();
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p != null && !p.Dead && !p.Downed && p.Faction == Faction.OfPlayer && p.RaceProps != null && p.RaceProps.Humanlike) ours.Add(p);
            }
            if (ours.Count == 0) return;
            // THE DRIFTING EYE (round 581): a diver near it, in its sight, sees what it sees: everything on the layer
            Pawn through = null;
            for (int i = 0; i < pawns.Count && through == null; i++)
            {
                FishPawn e = pawns[i] as FishPawn;
                if (e == null || e.Dead || !e.Spawned || e.Fish == null || e.Fish.defName != "Fish_Pit_DriftingEye") continue;
                for (int j = 0; j < ours.Count; j++)
                    if (ours[j].Position.InHorDistOf(e.Position, EyeRange) && GenSight.LineOfSight(ours[j].Position, e.Position, map)) { through = ours[j]; break; }
            }
            for (int i = 0; i < pawns.Count; i++)
            {
                FishPawn f = pawns[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Fish == null || Seen(f.Fish.defName) || !CesspitFish.IsPitFish(f.Fish) || PitAmbush.Hidden(f)) continue;
                if (through != null) { See(f, through); continue; }
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn d = ours[j];
                    if (!d.Position.InHorDistOf(f.Position, Range) || !GenSight.LineOfSight(d.Position, f.Position, map)) continue;
                    See(f, d);
                    break;
                }
            }
        }

        void See(FishPawn f, Pawn by)
        {
            seen[f.Fish.defName] = Find.TickManager.TicksGame;
            int n = Counted(), total = AllCreatures().Count;
            PitBiome home = PitBiomes.HomeOf(f.Fish.defName);
            PitBiome here = f.Map == null ? null : PitBiomes.Of(CesspitLayers.DepthOf(f.Map));     // round 1658: where it was seen, if it lives there too (the frostshell turtle has two homes)
            if (here != null && (Array.IndexOf(here.day, f.Fish.defName) >= 0 || Array.IndexOf(here.night, f.Fish.defName) >= 0 || PitBiomes.RareOf(here) == f.Fish.defName)) home = here;
            Messages.Message("New in the pit log: " + f.Fish.label + (home == null ? "" : ", " + PitBiomes.WhereWords(home, f.Fish.defName)) + ", seen by " + by.LabelShort + ". "
                + (AllCreatures().Contains(f.Fish.defName) ? n + " of " + total + "." : "Not counted: nobody comes to the open eye twice."), new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
            // a rare visitor (round 579): the one who saw it, and everyone near, is glad of it
            if (PitBiomes.IsRare(f.Fish.defName))
            {
                PitThoughts.Give(by, "OS_PitThought_SawRare");
                PitThoughts.Near(f.Map, f.Position, PitThoughts.SeeRange, "OS_PitThought_SawRare");
                Find.LetterStack.ReceiveLetter("A rare visitor: " + f.Fish.label, by.LabelShort + " has seen " + Find.ActiveLanguageWorker.WithIndefiniteArticle(f.Fish.label) + ", " + (home == null ? "in the cesspit" : PitBiomes.WhereWords(home, f.Fish.defName)) + ". It is not often there; most dives it is not there at all.\n\n" + f.Fish.description,
                    LetterDefOf.PositiveEvent, new LookTargets(f));
            }
            try { Chapters(f.Fish.defName, by); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit log's chapters: " + e, 81224445); }
            if (!AllCreatures().Contains(f.Fish.defName)) return;      // one of the open eye's: not counted, so no collector (round 601)
            int mark = -1;
            for (int i = 0; i < Marks.Length; i++) if (n == Marks[i]) mark = i;
            bool everything = n >= total && total > 0;
            if (mark < 0 && !everything) return;
            int silver = everything ? 3000 : (mark + 1) * 150;
            try
            {
                Thing s = ThingMaker.MakeThing(ThingDefOf.Silver);
                s.stackCount = silver;
                GenPlace.TryPlaceThing(s, by.Position, by.Map, ThingPlaceMode.Near);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit log's collector: " + e, 81223966); }
            Find.LetterStack.ReceiveLetter(everything ? "The pit log is complete" : "The pit log: " + n + " creatures",
                (everything
                    ? "Every creature of the cesspit, every layer, every season, day and night, is in the colony's log. Nobody has done this before.\n\n"
                    : n + " creatures of the cesspit are in the colony's log now.\n\n")
                + "A collector of such things has paid " + silver + " silver for a copy of the colony's notes; it is with " + by.LabelShort + ".",
                LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        // every place this creature lives whose day and night life are now all in the log closes its chapter (round 1217)
        void Chapters(string def, Pawn by)
        {
            for (int i = 0; i < PitBiomes.All.Count; i++)
            {
                PitBiome b = PitBiomes.All[i];
                if (chapters.Contains(b.key) || b.key == PitEye.Key) continue;
                if (Array.IndexOf(b.day, def) < 0 && Array.IndexOf(b.night, def) < 0) continue;
                var names = new List<string>();
                bool all = true;
                foreach (string[] side in new[] { b.day, b.night })
                    for (int j = 0; j < side.Length && all; j++)
                    {
                        if (!Seen(side[j])) { all = false; break; }
                        ThingDef t = DefDatabase<ThingDef>.GetNamedSilentFail(side[j]);
                        string n = t == null ? side[j] : t.label;
                        if (!names.Contains(n)) names.Add(n);
                    }
                if (!all || names.Count == 0) continue;
                chapters.Add(b.key);
                Thing s = ThingMaker.MakeThing(ThingDefOf.Silver);
                s.stackCount = 100;
                GenPlace.TryPlaceThing(s, by.Position, by.Map, ThingPlaceMode.Near);
                Find.LetterStack.ReceiveLetter("The pit log: " + b.name,
                    "Every creature of " + b.name + " (" + (b.Stratum ? "below the unbottom" : "layer " + b.depth) + (b.season < 0 ? "" : ", in " + PitBiomes.SeasonName(b.season)) + "), by day and by night, is in the colony's log now:\n\n"
                    + GenText.ToCommaList(names, true) + ".\n\nThat chapter is closed. The collector has paid 100 silver for it; it is with " + by.LabelShort + ".\n\n"
                    + chapters.Count + " places done.",
                    LetterDefOf.PositiveEvent, new LookTargets(by));
            }
        }

        // ---------------------------------------------------------------- the button, on colonists in the cesspit and on its holes
        static Texture2D icon;
        public static Command Button()
        {
            if (icon == null) icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitLog", false) ?? BaseContent.BadTex;
            PitLog me = Get;
            int n = me == null ? 0 : me.Counted();
            return new Command_Action
            {
                defaultLabel = "Pit log",
                defaultDesc = "Every creature of the cesspit that a colonist has seen, layer by layer, season by season, by day and at night. " + n + " of " + AllCreatures().Count + " so far.",
                icon = icon,
                action = delegate { Find.WindowStack.Add(new Window_PitLog()); }
            };
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo giz = AccessTools.Method(typeof(Pawn), "GetGizmos");
                if (giz != null) h.Patch(giz, null, new HarmonyMethod(typeof(PitLog), "Gizmos_Post"));
                else notes.Add("the pit log: the colonists' buttons were not found; it is still on the layers' holes");
            }
            catch (Exception e) { notes.Add("the pit log's button: NOT made: " + e.Message); }
        }

        static IEnumerable<Gizmo> Gizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            Command c = null;
            try
            {
                if (__instance != null && __instance.Spawned && __instance.Faction == Faction.OfPlayer && __instance.RaceProps.Humanlike
                    && Find.Selector.SingleSelectedThing == __instance
                    && (CesspitLayers.DepthOf(__instance.Map) >= 1 || Cesspit.IsSurface(__instance.Map)))
                    c = Button();
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit log's button: " + e, 81223967); }
            if (c != null) yield return c;
        }
    }

    // ---------------------------------------------------------------- the book itself
    public class Window_PitLog : Window
    {
        Vector2 scroll;
        string text;
        float height;
        // BY PLACE (round 1417): a second tab, a page per place with its description and the pictures of what has
        // been seen there (unseen ones as a "?"), picked from a list down the side
        int tab;
        PitBiome place;
        List<PitBiome> places;
        Vector2 listScroll, placeScroll;
        float placeHeight;
        Vector2 historyScroll;          // round 1657: the "Remembered" tab (PitHistory.Page)
        float historyHeight;

        public Window_PitLog()
        {
            doCloseX = true;
            closeOnClickedOutside = true;
            absorbInputAroundWindow = false;
            forcePause = false;
        }

        public override Vector2 InitialSize { get { return new Vector2(720f, 760f); } }

        // A seen creature: its name and what it does (round 570). An unseen one in a place already visited: a hint.
        string Name(string defName, PitLog log, bool visited)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            bool hunts = PitCreatures.Sight(defName, false) > 0f || PitCreatures.Sight(defName, true) > 0f;
            if (log == null || !log.Seen(defName))
            {
                if (!visited || d == null) return "???";
                FishInfo fi = FishKinds.OfFish(d);
                float size = fi != null ? fi.size : 0.5f;
                string what = size < 0.3f ? "something small" : size < 1.2f ? "something" : size < 2.5f ? "something big" : "something huge";
                return "??? (" + what + (hunts ? ", and it hunts" : "") + ")";
            }
            var notes = new List<string>();
            string[] diet;
            if (PitHunt.Diets.TryGetValue(defName, out diet))
                notes.Add(diet[0] == "hunting" ? "eats small fish" : diet[0].Replace("eating ", "eats ").Replace("hunting ", "hunts ").Replace("cracking ", "cracks "));
            if (Array.IndexOf(PitAmbush.Ambushers, defName) >= 0) notes.Add("lies in wait");
            if (hunts) notes.Add("hunts divers");
            if (Array.IndexOf(PitHunt.Scavengers, defName) >= 0) notes.Add("comes to carcasses");
            string who;
            if (log.taken.TryGetValue(defName, out who)) notes.Add("first taken by " + who);
            if (log.yolkScarred.Contains(defName)) notes.Add("has grown out of an orchard hatchling: yolk scar");
            string label = d == null ? defName : d.label;
            string named;
            if (log.bankNamed.TryGetValue(defName, out named)) { label = named + "'s " + label; notes.Add("named by Bank"); }
            return notes.Count == 0 ? label : label + " (" + string.Join(", ", notes.ToArray()) + ")";
        }

        bool Visited(PitBiome b, PitLog log)
        {
            if (log == null) return false;
            for (int i = 0; i < b.day.Length; i++) if (log.Seen(b.day[i])) return true;
            for (int i = 0; i < b.night.Length; i++) if (log.Seen(b.night[i])) return true;
            string rare = PitBiomes.RareOf(b);
            return rare != null && log.Seen(rare);
        }

        string Build()
        {
            PitLog log = PitLog.Get;
            List<string> all = PitLog.AllCreatures();
            int n = 0;
            for (int i = 0; i < all.Count; i++) if (log != null && log.Seen(all[i])) n++;
            var sb = new StringBuilder();
            sb.AppendLine(n + " of " + all.Count + " creatures seen." + (log != null && log.deepest > 0 ? " Deepest layer reached: " + CesspitLayers.Label(log.deepest) + "." : ""));
            sb.AppendLine("Each layer is a different place in each season, and its life changes at dusk and at dawn.");
            sb.AppendLine("Where a place has been visited, what is still to be seen there is hinted at.");
            PitBounty bounty = PitBounty.Get;
            string wanted = bounty == null ? null : bounty.Line();
            if (wanted != null) sb.AppendLine("<b>" + wanted + "</b>");
            if (log != null && log.pitBorn.Count > 0) sb.AppendLine("Pit-born: " + string.Join(", ", log.pitBorn.ToArray()) + ".");
            for (int depth = 1; depth <= CesspitLayers.Unbottom; depth++)
            {
                sb.AppendLine();
                sb.AppendLine("<b>" + CesspitLayers.Label(depth).CapitalizeFirst() + "</b>");
                for (int s = 0; s < 4; s++)
                {
                    PitBiome b = PitBiomes.For(depth, s);
                    if (b == null) continue;
                    var day = new List<string>();
                    var night = new List<string>();
                    bool been = Visited(b, log);
                    for (int i = 0; i < b.day.Length; i++) day.Add(Name(b.day[i], log, been));
                    for (int i = 0; i < b.night.Length; i++) night.Add(Name(b.night[i], log, been));
                    sb.AppendLine("  " + PitBiomes.SeasonName(s).CapitalizeFirst() + ", " + b.name + ":");
                    sb.AppendLine("      by day: " + string.Join(", ", day.ToArray()));
                    sb.AppendLine("      at night: " + string.Join(", ", night.ToArray()));
                    if (PitBiomes.RareOf(b) != null) sb.AppendLine("      now and then: " + Name(PitBiomes.RareOf(b), log, been));
                }
            }
            List<PitBiome> st = new List<PitBiome>(PitBiomes.Strata());
            PitBiome eye = PitBiomes.Named(PitEye.Key);
            if (eye != null && log != null && log.answered) st.Add(eye);           // the open eye, once it has been (round 601)
            if (st.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("<b>Below the unbottom</b> (one of these on every floor past layer 8, at random, all year)");
                for (int k = 0; k < st.Count; k++)
                {
                    PitBiome b = st[k];
                    var day = new List<string>();
                    var night = new List<string>();
                    bool been = Visited(b, log);
                    for (int i = 0; i < b.day.Length; i++) day.Add(Name(b.day[i], log, been));
                    for (int i = 0; i < b.night.Length; i++) night.Add(Name(b.night[i], log, been));
                    sb.AppendLine("  " + b.name.CapitalizeFirst() + ":");
                    sb.AppendLine("      by day: " + string.Join(", ", day.ToArray()));
                    sb.AppendLine("      at night: " + string.Join(", ", night.ToArray()));
                    if (PitBiomes.RareOf(b) != null) sb.AppendLine("      very rarely: " + Name(PitBiomes.RareOf(b), log, been));
                }
            }
            PitInkMarks.Write(sb, log);   // the ink squids' index (round 1272)
            PitHistory.Write(sb);         // what the cesspit remembers (round 600)
            return sb.ToString();
        }

        public override void DoWindowContents(Rect inRect)
        {
            Text.Font = GameFont.Medium;
            Widgets.Label(new Rect(inRect.x, inRect.y, inRect.width, 36f), "The pit log");
            Text.Font = GameFont.Small;
            Rect outRect = new Rect(inRect.x, inRect.y + 42f + TabDrawer.TabHeight, inRect.width, inRect.height - 42f - TabDrawer.TabHeight);
            var tabs = new List<TabRecord>();
            tabs.Add(new TabRecord("Everything", delegate { tab = 0; }, tab == 0));
            tabs.Add(new TabRecord("By place", delegate { tab = 1; }, tab == 1));
            tabs.Add(new TabRecord("Remembered", delegate { tab = 2; }, tab == 2));      // what the cesspit remembers, its own page (round 1657)
            TabDrawer.DrawTabs(outRect, tabs);
            outRect = outRect.ContractedBy(6f);
            if (tab == 1) { Places(outRect); return; }
            if (tab == 2) { PitHistory.Page(outRect, ref historyScroll, ref historyHeight); return; }
            if (text == null)
            {
                text = Build();
                height = Text.CalcHeight(text, outRect.width - 20f) + 12f;
            }
            Rect view = new Rect(0f, 0f, outRect.width - 20f, height);
            Widgets.BeginScrollView(outRect, ref scroll, view, true);
            Widgets.Label(view, text);
            Widgets.EndScrollView();
        }

        List<PitBiome> Places()
        {
            if (places != null) return places;
            places = new List<PitBiome>();
            for (int depth = 1; depth <= CesspitLayers.Unbottom; depth++)
                for (int s = 0; s < 4; s++)
                {
                    PitBiome b = PitBiomes.For(depth, s);
                    if (b != null && !places.Contains(b)) places.Add(b);
                }
            foreach (PitBiome b in PitBiomes.Strata()) if (!places.Contains(b)) places.Add(b);
            PitLog log = PitLog.Get;
            PitBiome eye = PitBiomes.Named(PitEye.Key);
            if (eye != null && log != null && log.answered && !places.Contains(eye)) places.Add(eye);
            return places;
        }

        string PlaceLabel(PitBiome b)
        {
            return b.Stratum ? b.name.CapitalizeFirst() : CesspitLayers.Label(b.depth).CapitalizeFirst() + ", " + PitBiomes.SeasonName(Math.Max(0, b.season)) + ": " + b.name;
        }

        const float Icon = 56f;
        static readonly Color ChapterGold = new Color(0.95f, 0.84f, 0.52f);

        // round 1658: when the place is a layer (is it the one now?), and whether its chapter is closed
        static string When(PitBiome b, PitLog log)
        {
            var parts = new List<string>();
            if (!b.Stratum && b.season >= 0)
                parts.Add(b.season == PitBiomes.SeasonNow() ? "This is layer " + b.depth + " now, while it is " + PitBiomes.SeasonName(b.season) + " at the cesspit."
                    : "It is layer " + b.depth + " in " + PitBiomes.SeasonName(b.season) + ".");
            if (log != null && log.chapters.Contains(b.key)) parts.Add("Its chapter is closed: everything that lives here by day and by night is in the log.");
            return parts.Count == 0 ? null : string.Join(" ", parts.ToArray());
        }

        void Places(Rect r)
        {
            PitLog log = PitLog.Get;
            List<PitBiome> all = Places();
            if (place == null && all.Count > 0) place = all[0];
            // the list down the side
            Rect left = new Rect(r.x, r.y, 230f, r.height);
            Rect leftView = new Rect(0f, 0f, left.width - 18f, all.Count * 26f);
            Widgets.BeginScrollView(left, ref listScroll, leftView, true);
            for (int i = 0; i < all.Count; i++)
            {
                Rect row = new Rect(0f, i * 26f, leftView.width, 24f);
                bool been = Visited(all[i], log);
                if (all[i] == place) Widgets.DrawHighlightSelected(row);
                else if (Mouse.IsOver(row)) Widgets.DrawHighlight(row);
                GUI.color = !been ? new Color(0.6f, 0.6f, 0.6f) : log.chapters.Contains(all[i].key) ? ChapterGold : Color.white;      // a closed chapter in gold (round 1658)
                Text.Anchor = TextAnchor.MiddleLeft;
                Widgets.Label(new Rect(row.x + 4f, row.y, row.width - 4f, row.height), PlaceLabel(all[i]).Truncate(row.width - 8f));
                Text.Anchor = TextAnchor.UpperLeft;
                GUI.color = Color.white;
                if (Widgets.ButtonInvisible(row)) { place = all[i]; placeScroll = Vector2.zero; }
            }
            Widgets.EndScrollView();
            if (place == null) return;
            // the page
            Rect right = new Rect(left.xMax + 10f, r.y, r.width - left.width - 10f, r.height);
            Rect view = new Rect(0f, 0f, right.width - 18f, Math.Max(placeHeight, right.height));
            Widgets.BeginScrollView(right, ref placeScroll, view, true);
            float y = 0f;
            bool visited = Visited(place, log);
            Text.Font = GameFont.Medium;
            string title = PlaceLabel(place);
            float th = Text.CalcHeight(title, view.width);
            Widgets.Label(new Rect(0f, y, view.width, th), title);
            Text.Font = GameFont.Small;
            y += th + 4f;
            string about = visited ? place.about : "Nobody from the colony has been here yet. Only its name is known.";
            float ah = Text.CalcHeight(about ?? "", view.width);
            Widgets.Label(new Rect(0f, y, view.width, ah), about ?? "");
            y += ah + 10f;
            string when = When(place, log);                                                // round 1658
            if (when != null)
            {
                float wh = Text.CalcHeight(when, view.width);
                GUI.color = log != null && log.chapters.Contains(place.key) ? ChapterGold : new Color(0.8f, 0.8f, 0.72f);
                Widgets.Label(new Rect(0f, y, view.width, wh), when);
                GUI.color = Color.white;
                y += wh + 10f;
            }
            y = Row(view.width, y, "By day", place.day, log, visited);
            y = Row(view.width, y, "At night", place.night, log, visited);
            string rare = PitBiomes.RareOf(place);
            if (rare != null) y = Row(view.width, y, place.Stratum ? "Very rarely" : "Now and then", new string[] { rare }, log, visited);
            placeHeight = y + 10f;
            Widgets.EndScrollView();
        }

        float Row(float width, float y, string heading, string[] kinds, PitLog log, bool visited)
        {
            Widgets.Label(new Rect(0f, y, width, 24f), "<b>" + heading + "</b>");
            y += 24f;
            float cell = Icon + 72f;
            int perRow = Math.Max(1, (int)(width / cell));
            for (int i = 0; i < kinds.Length; i++)
            {
                float x = (i % perRow) * cell;
                float top = y + (i / perRow) * (Icon + 44f);
                Rect box = new Rect(x + (cell - Icon) / 2f, top, Icon, Icon);
                Widgets.DrawBoxSolid(box, new Color(0.08f, 0.12f, 0.16f, 0.8f));
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(kinds[i]);
                bool seen = log != null && log.Seen(kinds[i]) && d != null;
                if (seen && d.uiIcon != null) GUI.DrawTexture(box.ContractedBy(4f), d.uiIcon, ScaleMode.ScaleToFit);
                else
                {
                    Text.Font = GameFont.Medium; Text.Anchor = TextAnchor.MiddleCenter;
                    GUI.color = new Color(0.6f, 0.6f, 0.6f);
                    Widgets.Label(box, "?");
                    GUI.color = Color.white; Text.Anchor = TextAnchor.UpperLeft; Text.Font = GameFont.Small;
                }
                Text.Font = GameFont.Tiny; Text.Anchor = TextAnchor.UpperCenter;
                string label = seen ? d.label : (visited ? "???" : "");
                Widgets.Label(new Rect(x, top + Icon + 2f, cell, 40f), label);
                Text.Anchor = TextAnchor.UpperLeft; Text.Font = GameFont.Small;
                if (seen) TooltipHandler.TipRegion(box, Name(kinds[i], log, visited));
            }
            int rows = kinds.Length == 0 ? 0 : (kinds.Length + perRow - 1) / perRow;
            return y + rows * (Icon + 44f) + 8f;
        }
    }
}
