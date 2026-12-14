// THE GRUDGE TROPHY (14 Dec, backlog 296). A legendary fish that took up the grudge (Grudge.cs: the colony had cooked
// fifty of its kind, and it went for the cook who had cooked most of them) leaves its jaw when it is killed: a mounted
// jaw on a wooden plaque (OS_GrudgeJaw, Building_GrudgeJaw, minified where it died), with a brass plate naming the fish
// and the cook it hunted. Only for a fish whose grudge was announced (GrudgeWorld.told), on a home map, wild.
// By a sushi bar it is a story the diners love: every diner reviewed there thinks JawStars better of it, and the
// review says whose jaw it is and who it hunted; JawCookStars more when the cook it hunted made the dish, since
// everyone knows who to look at. The first review under each jaw raises the bar's name by JawFame
// ("GrudgeJaw:<jaw id>" in PitLeviathans.barServed, saved) and a message says so. Not at a feast. Only the best jaw
// in reach counts.
// ErrorOnce 81241329 (the kill, in FishSwim.cs), 81241330 (the review, in SushiBar.cs), 81241331 (the bar's text).
// The jaw that bites back (backlog 360, Storm): ErrorOnce 81241345, in SushiBar.cs.
// A jaw for the fishmonger (backlog 363, Fishmonger): a jaw that has clacked on OfferClacks stormy nights is asked after
// by a fishmonger passing the bar in the afternoon, once (a check in OfferOdds from the bar's tick): "a jaw that bites
// back". Sell it for JawOffer silver and the bar loses the story with the jaw. Keep it and the bar's name rises by
// KeptFame, and from then on every review under it is KeptStars better, the regulars liking the bar the better for not
// selling it. Saved on the jaw (osClacks, osJawOffered, osJawKept). ErrorOnce 81241424, in SushiBar.cs.
// The fishmonger comes back (backlog 379, Second): a fishmonger turned down comes back ReturnDays later (a year) in the
// afternoon (OfferOdds again) with JawOffer2 silver and a story of his own: a jaw he bought elsewhere that never
// clacked, and how his customers laughed. Sell it, or turn him down a second time: the bar's name rises by KeptFame
// again, and he gives up, and out of respect sends the bar a crate of his best fish every winter (WinterCrate: once a
// year in winter, CrateCount of one of the CrateBest dearest sea fish that are not the pit's, at the bar, a message).
// Saved on the jaw (osTurnedDown, osKeptAt, osCrateYear). ErrorOnce 81241440 (the crate), 81241441 (selling, second).
// The fishmonger's slab (backlog 382, Sketch): under the ice in his first winter crate is a paper, his own pencil
// drawing of his slab with the grudge jaw drawn hanging over it where he wanted it, and "next year?" written under it
// (OS_FishmongerSketch, a little framed picture, minified, by the crate; a message). Hung within the bar's reach with
// the jaw, it is a joke to anyone who has been to his town, about one diner in SketchOdds: they laugh, and the review
// is SketchStars better, and a little more for every stormy night the jaw has clacked since the sketch came
// (SketchPerStorm each, to SketchCap all told), since everyone knows his jaw never clacks. Saved on the jaw
// (osSketchGiven, osSketchClacks). ErrorOnce 81241456 (the sketch in the crate).
// The fishmonger's visit (backlog 385, Visit): once his drawing has come, one summer evening a year (VisitFrom to
// VisitTo o'clock, one check in OfferOdds) the fishmonger himself comes to eat at the bar, sits under the jaw he could
// not buy and orders the fish he sent, and pays VisitPay silver for it (a message). He stays VisitHours. If the jaw
// clacks while he is there (a stormy night; Storm), he laughs until he cries and pays double again (VisitPay * 2 more),
// the bar's name rises by KeptFame, and from then on his drawing's laugh is worth twice as much in the review (to
// SketchCapLaughed). Saved on the jaw (osVisitYear, osVisitUntil, osVisitLaughed). ErrorOnce 81241476 (the visit).
// The fishmonger's apprentice (backlog 388, Apprentice): in any winter after the year he laughed, the crate comes on the
// back of his apprentice, a nervous lad who has heard the story so often he will not sit under the jaw. The host
// chooses (a dialog): seat him under it anyway, or by the door. By the door he eats and goes, and comes again next
// winter. Under the jaw he sits out his supper (ApprenticeHours); if the jaw clacks over him before it is done (Storm)
// he is out of the door with his plate in his hands and the regulars laugh (the bar's name +1), and he comes again next
// winter; if he stays to the end he is the fishmonger's man for life (Sworn): the crates are half as big again from then
// on (CrateCount * 3 / 2) and he carries them himself. Saved on the jaw (osLaughYear, osApprenticeYear,
// osApprenticeUntil, osApprenticeSworn, osApprenticeFled). ErrorOnce 81241496 (the apprentice).
// The apprentice's first fish (backlog 391, FirstFish): FirstFishWinters winters after he became the fishmonger's man,
// there is one more fish in the crate, wrapped on its own in a cloth and labelled in his hand: the first he ever caught
// himself, a modest fish off the end of a pier. The host chooses (a dialog) to have it cooked for the counter that night
// or put in the larder. Cooked, it goes out at the counter from FirstFishFrom o'clock to midnight, and he stands under
// the jaw and tells the regulars its story himself, no longer afraid of it: every diner reviewed under the jaw that
// night is FirstFishStars better, and the first of them raises the bar's name by FirstFishFame (a message). Saved on the
// jaw (osSwornYear, osFirstFishYear, osFirstFishFrom, osFirstFishUntil, osFirstFishDiners). ErrorOnce 81241507.
// The apprentice's own stall (backlog 394, Stall): StallWinters winters after his first fish, the fishmonger's man has a
// stall of his own in the next town, and he comes with the crate to ask for a drawing of the jaw to hang over it, as
// his old master once drew it over his slab. The host chooses (a dialog): the colonist with the best hand at drawing
// draws it for him (Artistic +StallXp), or not this year (he asks once more, the next winter, and then lets it be).
// Given, from the next winter on a second, smaller crate comes from his stall with the old shop's (StallCrate:
// StallCount of a good middling sea fish, his pick, not the master's), and one diner in StallOdds under the jaw knows
// both towns and argues all supper which slab is better, both drawn under the same jaw (StallStars). Saved on the jaw
// (osStallYear, osStallAsked, osStallAsks, osStallCrateYear, osStallArgued). ErrorOnce 81241520.
// Two slabs, one jaw (backlog 397, Tasting): when both crates have come TastingRun winters running, the old fishmonger
// and his man come together one summer evening and sit side by side under the jaw for a tasting. Until midnight
// (TastingHours) every diner reviewed under the jaw is served a piece from each crate, side by side, and votes
// (TastingStars). At the end the votes are counted: the loser buys the round (TastingRoundPer silver a vote, at least
// TastingRoundMin, left on the counter; a draw, they go halves), the bar's name rises (TastingFame), and the jaw clacks
// once, storm or no storm. The tally is kept, and a diner who argues which slab is better brings it up
// (TastingScoreStars more). Each summer after, again. Saved on the jaw (osStallRun, osMasterFish, osManFish,
// osTastingYear, osTastingUntil, osTastingMaster, osTastingMan, osMasterWins, osManWins, osTastingDraws).
// ErrorOnce 81241539.
// The rematch nobody asked for (backlog 400, Rematch): when one of them has won RematchRun tastings in a row, the other
// turns up one winter morning (RematchFrom to RematchTo o'clock, one check in OfferOdds) with the crate and a challenge
// chalked on its lid: a whole fish each, cut at the counter by their own hand, the host to judge alone. The host chooses
// (a dialog) whom to give it to. The bar's name rises (RematchFame); whichever way it goes the other sulks under the jaw
// until midnight over something hot on the house, and every diner reviewed under the jaw meanwhile enjoys it
// (SulkStars); and the next summer's tasting is the best-attended of all: its votes count for CrowdStars more each, the
// round is twice as big, and the bar's name rises by CrowdFame more. Given to the challenger, the run is broken; given
// to the champion, the run goes on, but no second challenge until it is broken. Saved on the jaw (osLastWinner,
// osWinRun, osRematchAsked, osRematchYear, osSulkUntil, osSulker, osRematchMaster, osRematchMan, osCrowdNext,
// osTastingCrowd). ErrorOnce 81241566.
// The two knives on the wall (backlog 403, KnivesUp, Knives, Notched): once the host has judged a rematch for each of
// them (the old man given it once, his man once), the two of them give the bar the knives they cut with on those
// mornings, crossed under the jaw on a strip of driftwood (a message). Every diner reviewed under the jaw sees them
// (KnivesStars). And whoever gives up the old pruning knife after that cuts their notches in its handle with one of the
// two, for luck, and for a week (LuckDays) their dishes are cut so clean the review gives them LuckStars more. Saved on
// the jaw (osKnivesUp) and on BarWorld (osLuckName, osLuckUntil). ErrorOnce 81241594.
// The knives go to the apprentices (backlog 406, Retire, HeirDish, SecondApprentice): RetireWinters winters after the
// knives went up, the winter crate comes with only his man, and a message: the old fishmonger has at last stopped
// coming. His man takes the old knife down from under the jaw and gives it to the youngest cook at the bar (the
// youngest colonist of HeirAge or over who can cook), and hangs his own alone in its place. No more tastings or
// rematches; the tally stays on the pane. The young cook's first dish under the jaw after that is served to the man on
// the house: if its review comes to HeirGood stars or more, the man goes home pleased, and the next winter's crate is
// carried in by him and a second apprentice, CrateCount / 2 fish bigger from then on, and the bar's name rises
// (SecondFame); the second apprentice sits under the jaw unasked for her supper (SecondHours), and every diner reviewed
// meanwhile enjoys it (SecondStars). A poorer review, he eats every bite and says nothing, and the young cook may try
// again after the next crate. The young cook's dishes are cut with the old knife from then on (HeirStars). Saved on the
// jaw (osKnivesYear, osRetired, osHeirName, osHeirTried, osHeirGood, osSecondYear, osSecondUntil). ErrorOnce 81241625.
// The old man's last crate (backlog 411, LastNote, LastSupper, LastSupperNight): the winter after the second apprentice
// first comes, the crate has a note in it in the old fishmonger's own hand: he has heard everything, and he would like
// one more supper under that jaw before his eyes go. He comes the next summer (at least NoteDays after the note, an
// evening, VisitFrom to VisitTo) on his man's arm, and stays SupperHours: the young cook cuts his dish with his old
// knife, the second apprentice serves it, and every diner reviewed meanwhile is glad to have been there (SupperStars).
// That one night the jaw may clack over him in any weather (one check in SupperClackOdds): if it does, he laughs the
// way he did the first time, every colonist at the bar remembers it (OS_TheOldMansLaugh), the bar's name rises by
// SlabFame, and he leaves the bar his slab's name, painted over the counter from then on (SlabStars every review). If
// the night passes quiet, he goes home content, and the bar's name rises by SupperFame. Saved on the jaw (osNoteYear,
// osNoteAt, osSupperYear, osSupperUntil, osSupperLaughed, osSlabLeft). ErrorOnce 81241637.
//
// The slab over the counter (backlog 413, Scales, Weighed): the winter after the old man's last supper, the crate comes
// with a black band round the lid, his man and the girl both under it, and his old brass scales off the slab on top of
// the fish. He has died. They ask to hang the scales over the counter, under his slab's name if he left it, under the
// jaw if not; the bar's name rises by ScalesFame. From then on the first fish a cook cuts each day is weighed on them
// before it is cut, honest to the grain, and the diner who eats it is told what it weighed and by whose scales
// (ScalesStars). Saved on the jaw (osScalesYear, osScalesDay). ErrorOnce 81241644.
//
// The girl's own slab (backlog 414, GirlsSlab, GirlsCrate, Argued): GirlWinters winters after the scales went up, the
// second apprentice comes alone with the winter crate. She has a slab of her own now, in the town by the sea, and her
// own first fish wrapped on its own, and before she opens her slab she would like it weighed on the old man's scales
// over the counter, so that it starts honest. The host weighs it with the whole bar watching (every colonist on the map
// remembers it, OS_HerFirstFishWeighed) and the bar's name rises by GirlFame. Every winter after, her own crate comes
// alongside his man's (GirlCount of the best fish but one on the slabs), with a letter in each: the two of them arguing,
// by crate, whose fish is better. And on any winter day after, the first diner the house serves is told the argument
// and asked to settle it, and says hers or his (GirlStars). Saved on the jaw (osGirlYear, osGirlDay, osGirlLetters).
// ErrorOnce 81241653.
//
// The tasting at the bar (backlog 415, Blind, BlindNight, Blinded): once the diners' tally of hers against his reaches
// BlindAt between them, the two of them come to the bar together one winter evening, each with one fish. The house
// cooks both side by side, and for BlindHours every diner served gets a piece of each on the one plate, not told which
// is which, and votes by leaving the bones of the better one on the left (BlindStars). When the night is over the votes
// are counted (a tie goes to the host's casting vote), every colonist on the map remembers it (OS_TheBlindTasting), the
// bar's name rises by BlindFame, and whoever lost has to hang the other's name under the old man's scales for a year,
// which every diner sees (NameStars). Saved on the jaw (osBlindYear, osBlindUntil, osBlindHers, osBlindHis,
// osBlindWinner, osNameUntil). ErrorOnce 81241660.
//
// The name taken down (backlog 416, TakeDown, TakenNight, TakenDone): when the year under the scales is up, the loser
// comes in person on the first winter evening after to take the winner's name down, and stays to eat. The host serves
// them the winner's fish without saying so, and for TakenHours the diners served watch to see whether they clear the
// plate (TakenStars). If they do (CleanOdds), the diners say so out loud, the card goes into the drawer under the
// counter with the others, every colonist on the map remembers it (OS_TheNameTakenDown), the bar's name rises by
// TakenFame, and the winner sends one more fish with that winter's crate, by way of thanks (it comes at once). If they
// leave some, nobody says anything, the bar's name rises by half, and they take the card home in a pocket. Saved on the
// jaw (osTakenYear, osTakenUntil, osTakenDone). ErrorOnce 81241669.
//
// The drawer under the counter (backlog 417, Drawer, DrawerNight, DrawerShut, DrawerLine): once the winner's card is in
// the drawer, every winter after, on an evening (6 to 8pm), the bar's oldest regular asks to see the cards, and the host
// takes them out and lays them along the counter: the winner's name, the old man's slab's name if he left it, the
// girl's first fish weighed if she brought one, and every year's card written since. For DrawerHours every diner served
// reads them down the counter one by one (DrawerStars, and DrawerPerCard more for each card, to DrawerMax). When the
// night is over the youngest at the bar who can cook writes that year's card, whatever the year's story was, and puts
// it in with the others (OS_TheYearsCard for them); the bar's name rises by DrawerFame. Saved on the jaw
// (osDrawerYear, osDrawerUntil, osDrawerCards, osDrawerWriter). ErrorOnce 81241678.
//
// The one who asks (backlog 418, Asker, AskerGone, in Drawer and DrawerShut): the regular who asks to see the cards is
// remembered (by id and name). The winter they are no longer among the bar's regulars (lapsed, or dead, or gone), nobody
// asks at six: the evening goes by and the cards stay in the drawer, until at nine (QuietUntil) the next-oldest regular
// clears their throat at the end of the counter and asks instead, and the cards are out for the rest of the night
// (QuietHours). That year's card is about the one who used to ask, and the youngest cook leaves a space at the end of
// the row where it is laid (drawerSpaces, one for each asker gone). Saved on the jaw (osDrawerAskerId,
// osDrawerAskerName, osDrawerQuiet, osDrawerFor, osDrawerSpaces).
//
// The space filled (backlog 422, SpaceFilled, SpaceNight, in DrawerShut, CardList and DrawerLine): each space left in the
// row now remembers whose it is and the year it was left (spaceNames, spaceYears). SpaceYears winters or more after,
// on a winter evening (5 to 7pm, a check in 3 an evening, at most one a winter, not on the night the cards are out), a
// grandchild of the one who used to ask comes in with a trader, sees the space at the end of the row, and asks why it
// is there. The host tells them and gives them a blank card and the pen; what they write goes into the space (one of
// SpaceWords, in turn) and the bar's name rises by SpaceFame. For SpaceHours every diner served reads that card first
// (SpaceStars), and every colonist on the map remembers it (OS_TheSpaceFilled, +3, two days). The pane counts the
// spaces filled. Saved on the jaw (osSpaceNames, osSpaceYears, osSpaceFilled, osSpaceUntil, osSpaceYear, osSpaceTried,
// osSpaceLast, osSpaceLastFor). ErrorOnce 81241720.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_GrudgeJaw : Building
    {
        public string fish, cook;
        public int cooked;
        public string fishDef;          // THE JAW THAT BITES BACK: its kind, to count what the cook has cooked since (older jaws: none)
        public int clackDay = -1;       // the last night it clacked
        public int clacks;              // A JAW FOR THE FISHMONGER: the stormy nights it has clacked
        public bool offered, kept;      // the fishmonger has asked for it; it was not sold
        public int turnedDown;          // THE FISHMONGER COMES BACK: how many times he has been turned down
        public int keptAt;              // when he was first turned down
        public int crateYear = -1;      // the last winter his crate came
        public bool sketchGiven;        // THE FISHMONGER'S SLAB: his drawing has come in a crate
        public int sketchClacks;        // and how many times the jaw had clacked when it came
        public int visitYear = -1;      // THE FISHMONGER'S VISIT: the last summer he came to eat
        public int visitUntil;          // he is at the bar until then
        public bool visitLaughed;       // the jaw clacked while he was there
        public int laughYear = -1;      // THE FISHMONGER'S APPRENTICE: the year he laughed
        public int apprenticeYear = -1; // the last winter the apprentice brought the crate
        public int apprenticeUntil;     // the apprentice is at his supper under the jaw until then
        public bool apprenticeSworn;    // he sat it out: the fishmonger's man for life
        public int apprenticeFled;      // the times the jaw has clacked him out of the door
        public int swornYear = -1;      // THE APPRENTICE'S FIRST FISH: the year he became the fishmonger's man
        public int firstFishYear = -1;  // the winter his own fish came in the crate
        public int firstFishFrom, firstFishUntil;     // the night it went out at the counter, and he told its story
        public int firstFishDiners;     // the diners who heard it
        public int stallYear = -1;      // THE APPRENTICE'S OWN STALL: the winter the house drew him the jaw for it
        public int stallAsked = -1;     // the last winter he asked for the drawing
        public int stallAsks;           // how many times he has asked (twice at most)
        public int stallCrateYear = -1; // the last winter his own crate came
        public int stallArgued;         // the diners who have argued which slab is better
        public int stallRun;            // TWO SLABS, ONE JAW: winters running that both crates have come
        public string masterFish, manFish;      // what was in this winter's crates
        public int tastingYear = -1;    // the last summer they came for a tasting
        public int tastingUntil;        // the tasting goes on until then
        public int tastingMaster, tastingMan;   // tonight's votes
        public int masterWins, manWins, tastingDraws;     // the tally
        public int lastWinner, winRun;  // THE REMATCH NOBODY ASKED FOR: who won the last tasting (1 the old man, 2 his man), and how many running
        public bool rematchAsked;       // the challenge has been made for this run
        public int rematchYear = -1;    // the winter it was
        public int sulkUntil, sulker;   // the loser sulks under the jaw until then (1 the old man, 2 his man)
        public int rematchMaster, rematchMan;     // the host's verdicts
        public bool crowdNext, tastingCrowd;      // the next tasting is the best-attended of all; tonight's is
        public bool knivesUp;           // THE TWO KNIVES ON THE WALL: their rematch knives hang crossed under it
        public int knivesYear = -1;     // THE KNIVES GO TO THE APPRENTICES: the year they went up
        public bool retired;            // the old fishmonger has stopped coming
        public string heirName;         // the young cook his knife was given to
        public bool heirTried, heirGood;        // the young cook's dish has been served to his man; and was good
        public int secondYear = -1;     // the winter the second apprentice first came with the crate
        public int secondUntil;         // she is at her supper under the jaw until then
        public int noteYear = -1;       // THE OLD MAN'S LAST CRATE: the winter his note came
        public int noteAt;              // and the tick
        public int supperYear = -1;     // the summer he came for his last supper
        public int supperUntil;         // he is at it until then
        public bool supperLaughed;      // the jaw clacked over him that night
        public bool slabLeft;           // he left the bar his slab's name
        public int scalesYear = -1;     // THE SLAB OVER THE COUNTER: the winter his scales came, hung over the counter
        public int scalesDay = -1;      // the last day a fish was weighed on them
        public int girlYear = -1;       // THE GIRL'S OWN SLAB: the winter she brought her first fish to be weighed
        public int girlDay = -1;        // the last day a diner was asked to settle whose fish is better
        public int girlLetters;         // winters the two slabs' letters have argued it by crate
        public int girlHers, girlHis;   // and how the diners asked have voted
        public int blindYear = -1;      // THE TASTING AT THE BAR: the winter the two of them came together
        public int blindUntil;          // the tick the tasting night ends
        public int blindHers, blindHis; // the bones on the left of the plate, that night
        public int blindWinner;         // 1 hers, 2 his, once counted
        public int nameUntil;           // the winner's name hangs under the scales until this tick
        public int takenYear = -1;      // THE NAME TAKEN DOWN: the winter the loser came to take it down
        public int takenUntil;          // the tick that supper ends
        public int takenDone;           // 1 the plate cleared and the card in the drawer, 2 some left and the card taken home
        public int drawerYear = -1;     // THE DRAWER UNDER THE COUNTER: the last winter the cards were laid out
        public int drawerUntil;         // the cards are on the counter until then
        public int drawerCards;         // the year's cards the cooks have written and put in
        public string drawerWriter;     // who wrote the last one
        public string drawerAskerId;    // THE ONE WHO ASKS: the regular who asks to see the cards (ThingID), and their name
        public string drawerAskerName;
        public int drawerQuiet = -1;    // the winter nobody asked at six
        public string drawerFor;        // this year's card is to be about them
        public int drawerSpaces;        // spaces left at the end of the row, one for each who used to ask
        public List<string> spaceNames; // THE SPACE FILLED: whose each space is, and the year it was left
        public List<int> spaceYears;
        public int spaceFilled;         // spaces a grandchild has filled, from the first
        public int spaceUntil;          // tonight the new card is read first, until then
        public int spaceYear = -1;      // the winter one was filled
        public int spaceTried = -1;     // the last evening it was checked
        public string spaceLast;        // what the last one wrote
        public string spaceLastFor;     // and for whom
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref fishDef, "osFishDef");
            Scribe_Values.Look(ref clackDay, "osClackDay", -1);
            Scribe_Values.Look(ref clacks, "osClacks", 0);
            Scribe_Values.Look(ref offered, "osJawOffered", false);
            Scribe_Values.Look(ref kept, "osJawKept", false);
            Scribe_Values.Look(ref turnedDown, "osTurnedDown", 0);
            Scribe_Values.Look(ref keptAt, "osKeptAt", 0);
            Scribe_Values.Look(ref crateYear, "osCrateYear", -1);
            Scribe_Values.Look(ref sketchGiven, "osSketchGiven", false);
            Scribe_Values.Look(ref sketchClacks, "osSketchClacks", 0);
            Scribe_Values.Look(ref visitYear, "osVisitYear", -1);
            Scribe_Values.Look(ref visitUntil, "osVisitUntil", 0);
            Scribe_Values.Look(ref visitLaughed, "osVisitLaughed", false);
            Scribe_Values.Look(ref laughYear, "osLaughYear", -1);
            Scribe_Values.Look(ref apprenticeYear, "osApprenticeYear", -1);
            Scribe_Values.Look(ref apprenticeUntil, "osApprenticeUntil", 0);
            Scribe_Values.Look(ref apprenticeSworn, "osApprenticeSworn", false);
            Scribe_Values.Look(ref apprenticeFled, "osApprenticeFled", 0);
            Scribe_Values.Look(ref swornYear, "osSwornYear", -1);
            Scribe_Values.Look(ref firstFishYear, "osFirstFishYear", -1);
            Scribe_Values.Look(ref firstFishFrom, "osFirstFishFrom", 0);
            Scribe_Values.Look(ref firstFishUntil, "osFirstFishUntil", 0);
            Scribe_Values.Look(ref firstFishDiners, "osFirstFishDiners", 0);
            Scribe_Values.Look(ref stallYear, "osStallYear", -1);
            Scribe_Values.Look(ref stallAsked, "osStallAsked", -1);
            Scribe_Values.Look(ref stallAsks, "osStallAsks", 0);
            Scribe_Values.Look(ref stallCrateYear, "osStallCrateYear", -1);
            Scribe_Values.Look(ref stallArgued, "osStallArgued", 0);
            Scribe_Values.Look(ref stallRun, "osStallRun", 0);
            Scribe_Values.Look(ref masterFish, "osMasterFish");
            Scribe_Values.Look(ref manFish, "osManFish");
            Scribe_Values.Look(ref tastingYear, "osTastingYear", -1);
            Scribe_Values.Look(ref tastingUntil, "osTastingUntil", 0);
            Scribe_Values.Look(ref tastingMaster, "osTastingMaster", 0);
            Scribe_Values.Look(ref tastingMan, "osTastingMan", 0);
            Scribe_Values.Look(ref masterWins, "osMasterWins", 0);
            Scribe_Values.Look(ref manWins, "osManWins", 0);
            Scribe_Values.Look(ref tastingDraws, "osTastingDraws", 0);
            Scribe_Values.Look(ref lastWinner, "osLastWinner", 0);
            Scribe_Values.Look(ref winRun, "osWinRun", 0);
            Scribe_Values.Look(ref rematchAsked, "osRematchAsked", false);
            Scribe_Values.Look(ref rematchYear, "osRematchYear", -1);
            Scribe_Values.Look(ref sulkUntil, "osSulkUntil", 0);
            Scribe_Values.Look(ref sulker, "osSulker", 0);
            Scribe_Values.Look(ref rematchMaster, "osRematchMaster", 0);
            Scribe_Values.Look(ref rematchMan, "osRematchMan", 0);
            Scribe_Values.Look(ref crowdNext, "osCrowdNext", false);
            Scribe_Values.Look(ref tastingCrowd, "osTastingCrowd", false);
            Scribe_Values.Look(ref knivesUp, "osKnivesUp", false);
            Scribe_Values.Look(ref knivesYear, "osKnivesYear", -1);
            Scribe_Values.Look(ref retired, "osRetired", false);
            Scribe_Values.Look(ref heirName, "osHeirName");
            Scribe_Values.Look(ref heirTried, "osHeirTried", false);
            Scribe_Values.Look(ref heirGood, "osHeirGood", false);
            Scribe_Values.Look(ref secondYear, "osSecondYear", -1);
            Scribe_Values.Look(ref secondUntil, "osSecondUntil", 0);
            Scribe_Values.Look(ref noteYear, "osNoteYear", -1);
            Scribe_Values.Look(ref noteAt, "osNoteAt", 0);
            Scribe_Values.Look(ref supperYear, "osSupperYear", -1);
            Scribe_Values.Look(ref supperUntil, "osSupperUntil", 0);
            Scribe_Values.Look(ref supperLaughed, "osSupperLaughed", false);
            Scribe_Values.Look(ref slabLeft, "osSlabLeft", false);
            Scribe_Values.Look(ref scalesYear, "osScalesYear", -1);
            Scribe_Values.Look(ref scalesDay, "osScalesDay", -1);
            Scribe_Values.Look(ref girlYear, "osGirlYear", -1);
            Scribe_Values.Look(ref girlDay, "osGirlDay", -1);
            Scribe_Values.Look(ref girlLetters, "osGirlLetters", 0);
            Scribe_Values.Look(ref girlHers, "osGirlHers", 0);
            Scribe_Values.Look(ref girlHis, "osGirlHis", 0);
            Scribe_Values.Look(ref blindYear, "osBlindYear", -1);
            Scribe_Values.Look(ref blindUntil, "osBlindUntil", 0);
            Scribe_Values.Look(ref blindHers, "osBlindHers", 0);
            Scribe_Values.Look(ref blindHis, "osBlindHis", 0);
            Scribe_Values.Look(ref blindWinner, "osBlindWinner", 0);
            Scribe_Values.Look(ref nameUntil, "osNameUntil", 0);
            Scribe_Values.Look(ref takenYear, "osTakenYear", -1);
            Scribe_Values.Look(ref takenUntil, "osTakenUntil", 0);
            Scribe_Values.Look(ref takenDone, "osTakenDone", 0);
            Scribe_Values.Look(ref drawerYear, "osDrawerYear", -1);
            Scribe_Values.Look(ref drawerUntil, "osDrawerUntil", 0);
            Scribe_Values.Look(ref drawerCards, "osDrawerCards", 0);
            Scribe_Values.Look(ref drawerWriter, "osDrawerWriter");
            Scribe_Values.Look(ref drawerAskerId, "osDrawerAskerId");
            Scribe_Values.Look(ref drawerAskerName, "osDrawerAskerName");
            Scribe_Values.Look(ref drawerQuiet, "osDrawerQuiet", -1);
            Scribe_Values.Look(ref drawerFor, "osDrawerFor");
            Scribe_Values.Look(ref drawerSpaces, "osDrawerSpaces", 0);
            Scribe_Collections.Look(ref spaceNames, "osSpaceNames", LookMode.Value);
            Scribe_Collections.Look(ref spaceYears, "osSpaceYears", LookMode.Value);
            Scribe_Values.Look(ref spaceFilled, "osSpaceFilled", 0);
            Scribe_Values.Look(ref spaceUntil, "osSpaceUntil", 0);
            Scribe_Values.Look(ref spaceYear, "osSpaceYear", -1);
            Scribe_Values.Look(ref spaceTried, "osSpaceTried", -1);
            Scribe_Values.Look(ref spaceLast, "osSpaceLast");
            Scribe_Values.Look(ref spaceLastFor, "osSpaceLastFor");
            if (Scribe.mode == LoadSaveMode.PostLoadInit && visitLaughed && laughYear < 0) laughYear = visitYear;      // laughed before the year was kept
            if (Scribe.mode == LoadSaveMode.PostLoadInit && kept && turnedDown == 0) { turnedDown = 1; keptAt = Find.TickManager.TicksGame; }     // kept before he could come back
            Scribe_Values.Look(ref fish, "osFish");
            Scribe_Values.Look(ref cook, "osCook");
            Scribe_Values.Look(ref cooked, "osCooked");
        }
        public override string LabelNoCount { get { return fish.NullOrEmpty() ? base.LabelNoCount : "grudge jaw (" + fish + ")"; } }
        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            if (fish.NullOrEmpty()) return b;
            string mine = "The brass plate says: the legendary " + fish + " that hunted " + (cook ?? "the cook") + (cooked > 0 ? ", who had cooked " + cooked + " of its kind" : "") + ".";
            return b.NullOrEmpty() ? mine : b + "\n" + mine;
        }
    }

    public static class BarGrudgeJaw
    {
        public const string JawDef = "OS_GrudgeJaw";
        public const float JawStars = 0.25f, JawCookStars = 0.15f, JawFame = 1.5f;

        // from FishPawn.Kill, before the fish is gone
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Faction != null || f.Fish == null || !f.Spawned) return;
            Map map = f.Map;
            if (map == null || !map.IsPlayerHome) return;
            GrudgeWorld w = GrudgeWorld.Get;
            if (w == null || !w.told.Contains(f.thingIDNumber)) return;
            Hediff_FishGrade h = FishGrade.Of(f);
            if (h == null || h.Grade < FishGrade.Legendary) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(JawDef);
            if (def == null) return;
            // the cook it hunted: whoever has cooked most of its kind, here or not
            string who = null; int most = 0;
            string pre = f.Fish.defName + "|";
            for (int i = 0; i < w.keys.Count; i++)
                if (w.keys[i].StartsWith(pre, StringComparison.Ordinal) && w.counts[i] > most) { most = w.counts[i]; who = w.keys[i].Substring(pre.Length); }
            Building_GrudgeJaw jaw = ThingMaker.MakeThing(def) as Building_GrudgeJaw;
            if (jaw == null) return;
            jaw.fish = f.Fish.label;
            jaw.fishDef = f.Fish.defName;
            jaw.cook = who;
            jaw.cooked = most;
            jaw.SetFactionDirect(Faction.OfPlayer);
            Thing put = MinifyUtility.MakeMinified(jaw);
            if (put == null || !GenPlace.TryPlaceThing(put, f.Position, map, ThingPlaceMode.Near)) return;
            Messages.Message("The legendary " + f.Fish.label + " that held its grudge" + (who != null ? " against " + who : "") + " is dead, and its jaw is worth keeping: mounted on a plaque with a brass plate, it would hang well by a sushi bar, where people like a story with their supper.",
                new LookTargets(put), MessageTypeDefOf.PositiveEvent, false);
        }

        static Building_GrudgeJaw Best(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned) return null;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(JawDef);
            if (def == null) return null;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            Building_GrudgeJaw best = null;
            for (int i = 0; i < all.Count; i++)
            {
                Building_GrudgeJaw j = all[i] as Building_GrudgeJaw;
                if (j == null || !j.Spawned || j.IsForbidden(Faction.OfPlayer) || !j.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                if (best == null || j.cooked > best.cooked) best = j;
            }
            return best;
        }

        // in the review; cook is who made the dish, or null
        public static float Review(Building_SushiBar bar, string cook, float stars, ref string why)
        {
            Building_GrudgeJaw j = Best(bar);
            if (j == null) return stars;
            stars += JawStars;
            bool his = !cook.NullOrEmpty() && cook == j.cook;
            if (his) stars += JawCookStars;
            if (j.kept) { stars += KeptStars; why += ", the jaw the house would not sell to the fishmonger"; }
            if (j.kept) stars += SketchLaugh(bar, j, ref why);      // THE FISHMONGER'S SLAB (backlog 382)
            try { stars += FirstFishNight(bar, j, ref why); }       // THE APPRENTICE'S FIRST FISH (backlog 391)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the apprentice's first fish: " + e, 81241507); }
            try { stars += StallArgument(bar, j, ref why); }        // THE APPRENTICE'S OWN STALL (backlog 394)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the apprentice's stall: " + e, 81241520); }
            try { stars += TastingVote(bar, j, ref why); }          // TWO SLABS, ONE JAW (backlog 397)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] two slabs, one jaw: " + e, 81241539); }
            try { stars += Sulking(bar, j, ref why); }              // THE REMATCH NOBODY ASKED FOR (backlog 400)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the rematch: " + e, 81241566); }
            try { stars += Knives(bar, j, cook, ref why); }         // THE TWO KNIVES ON THE WALL (backlog 403)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the two knives: " + e, 81241594); }
            try { stars += HeirDish(bar, j, cook, stars, ref why); stars += SecondNight(bar, j, ref why); }      // THE KNIVES GO TO THE APPRENTICES (backlog 406)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the knives go to the apprentices: " + e, 81241625); }
            try { stars += LastSupperNight(bar, j, ref why); }      // THE OLD MAN'S LAST CRATE (backlog 411)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the old man's last crate: " + e, 81241637); }
            try { stars += Weighed(bar, j, cook, ref why); }        // THE SLAB OVER THE COUNTER (backlog 413)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the slab over the counter: " + e, 81241644); }
            try { stars += Argued(bar, j, ref why); }               // THE GIRL'S OWN SLAB (backlog 414)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the girl's own slab: " + e, 81241653); }
            try { stars += BlindNight(bar, j, ref why); }           // THE TASTING AT THE BAR (backlog 415)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the tasting at the bar: " + e, 81241660); }
            try { stars += TakenNight(bar, j, ref why); }           // THE NAME TAKEN DOWN (backlog 416)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the name taken down: " + e, 81241669); }
            try { stars += DrawerNight(bar, j, ref why); }          // THE DRAWER UNDER THE COUNTER (backlog 417)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drawer under the counter: " + e, 81241678); }
            try { stars += SpaceNight(bar, j, ref why); }           // THE SPACE FILLED (backlog 422)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the space filled: " + e, 81241720); }
            why += his ? ", cooked by " + cook + " under the jaw of the " + j.fish + " that hunted them" : ", under the jaw of the legendary " + j.fish + (j.cook.NullOrEmpty() ? "" : " that hunted " + j.cook);
            Fame(bar, j);
            return stars;
        }

        static void Fame(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            PitLeviathans g = PitLeviathans.Get;
            if (g == null) return;
            if (g.barServed == null) g.barServed = new List<string>();
            string key = "GrudgeJaw:" + j.thingIDNumber;
            if (g.barServed.Contains(key)) return;
            g.barServed.Add(key);
            bar.reputation = Mathf.Min(100f, bar.reputation + JawFame);
            Messages.Message("The diners at " + bar.LabelCap + " would not stop asking about the jaw on the wall, and someone told them: the legendary " + j.fish + " that held a grudge" + (j.cook.NullOrEmpty() ? "" : " against " + j.cook + " for every one of its kind they had cooked") + ", and came for them. They went away and told it again. The bar's name has risen.",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE JAW THAT BITES BACK (14 Dec, backlog 360): on a stormy night (a thunderstorm) a jaw by a bar clacks shut on its
        // own, once a night, one check in ClackOdds: the nearest person within ClackReach jumps out of their skin (a
        // ClackStun stun, OS_JawClacked), and if the cook it hunted is on the map and has cooked more of its kind since it
        // died, they take OS_JawKnowsMe ("it still knows me"); a cook who has cooked none since only smiles. Backlog 360
        // asked "unless they have since released a live fish of that kind": nothing in the mod lets a fish go, so the
        // cook makes amends by leaving its kind alone. From the bar's tick, every 250 ticks.
        public const int ClackOdds = 12, ClackStun = 60;
        public const float ClackReach = 6f;
        public static void Storm(Building_SushiBar bar)
        {
            Building_GrudgeJaw j = Best(bar);
            if (j == null || bar.Map.weatherManager == null || bar.Map.weatherManager.curWeather == null) return;
            string w = bar.Map.weatherManager.curWeather.defName;
            if (w.IndexOf("Thunder", StringComparison.OrdinalIgnoreCase) < 0 && w.IndexOf("Storm", StringComparison.OrdinalIgnoreCase) < 0) return;
            int h = GenLocalDate.HourOfDay(bar.Map);
            if (h >= 5 && h < 20) return;
            int night = GenDate.DaysPassed + (h < 5 ? -1 : 0);
            if (j.clackDay == night || !Rand.Chance(1f / ClackOdds)) return;
            j.clackDay = night;
            j.clacks++;
            Pawn near = null; float nd = ClackReach + 1f;
            foreach (Pawn p in bar.Map.mapPawns.AllPawnsSpawned)
            {
                if (p == null || p.Dead || !p.RaceProps.Humanlike) continue;
                float d = p.Position.DistanceTo(j.Position);
                if (d <= ClackReach && d < nd) { near = p; nd = d; }
            }
            if (near != null)
            {
                if (near.stances != null && near.stances.stunner != null) near.stances.stunner.StunFor(ClackStun, null, false, true);
                Remember(near, "OS_JawClacked");
            }
            Pawn cook = null;
            if (!j.cook.NullOrEmpty())
                foreach (Pawn p in bar.Map.mapPawns.FreeColonistsSpawned) if (p.LabelShort == j.cook) { cook = p; break; }
            bool since = false;
            if (cook != null && !j.fishDef.NullOrEmpty() && GrudgeWorld.Get != null)
            {
                int at = GrudgeWorld.Get.keys.IndexOf(j.fishDef + "|" + j.cook);
                since = at >= 0 && GrudgeWorld.Get.counts[at] > j.cooked;
            }
            if (since) Remember(cook, "OS_JawKnowsMe");
            if (!j.visitLaughed && Find.TickManager.TicksGame < j.visitUntil) Laughed(bar, j);      // THE FISHMONGER'S VISIT (backlog 385)
            if (j.apprenticeUntil > 0 && Find.TickManager.TicksGame < j.apprenticeUntil) Fled(bar, j);      // THE FISHMONGER'S APPRENTICE (backlog 388)
            MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 0.8f), bar.Map, "*CLACK*", new Color(0.9f, 0.9f, 1f), 3.5f);
            Messages.Message("The storm was right over " + bar.LabelCap + " when the jaw of the legendary " + j.fish + " on the wall clacked shut on its own, loud as a dropped tray" + (near != null ? ", and " + near.LabelShort + ", nearest to it, nearly went over backwards" : "") + "." + (cook == null ? "" : since ? " " + cook.LabelShort + " has gone on cooking its kind, and says it still knows them." : " " + cook.LabelShort + " has not cooked one of its kind since it died, and only smiled."),
                new LookTargets(j), MessageTypeDefOf.NeutralEvent, false);
        }

        // A JAW FOR THE FISHMONGER (backlog 363)
        public const int OfferClacks = 3, OfferOdds = 40, JawOffer = 800;
        public const float KeptFame = 2f, KeptStars = 0.1f;
        public const int ReturnDays = 60, JawOffer2 = 1600, CrateCount = 24, CrateBest = 5;
        public static void Fishmonger(Building_SushiBar bar)
        {
            Building_GrudgeJaw j = Best(bar);
            if (j == null) return;
            if (j.turnedDown >= 2)
            {
                try { if (j.apprenticeUntil > 0 && Find.TickManager.TicksGame >= j.apprenticeUntil) Sworn(bar, j); }      // THE FISHMONGER'S APPRENTICE (backlog 388)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the fishmonger's apprentice: " + e, 81241496); }
                WinterCrate(bar, j);
                try { if (j.sketchGiven) Visit(bar, j); }      // THE FISHMONGER'S VISIT (backlog 385)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the fishmonger's visit: " + e, 81241476); }
                try { LastSupper(bar, j); }      // THE OLD MAN'S LAST CRATE (backlog 411)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the old man's last crate: " + e, 81241637); }
                try { Blind(bar, j); }      // THE TASTING AT THE BAR (backlog 415)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the tasting at the bar: " + e, 81241660); }
                try { TakeDown(bar, j); }      // THE NAME TAKEN DOWN (backlog 416)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the name taken down: " + e, 81241669); }
                try { Drawer(bar, j); }      // THE DRAWER UNDER THE COUNTER (backlog 417)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the drawer under the counter: " + e, 81241678); }
                try { SpaceFilled(bar, j); }      // THE SPACE FILLED (backlog 422)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the space filled: " + e, 81241720); }
                if (j.retired) return;      // THE KNIVES GO TO THE APPRENTICES (backlog 406): the old man has stopped coming
                try { Tasting(bar, j); }      // TWO SLABS, ONE JAW (backlog 397)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] two slabs, one jaw: " + e, 81241539); }
                try { Rematch(bar, j); }      // THE REMATCH NOBODY ASKED FOR (backlog 400)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the rematch: " + e, 81241566); }
                return;
            }
            bool back = j.kept && j.turnedDown == 1;
            if (back ? Find.TickManager.TicksGame - j.keptAt < ReturnDays * GenDate.TicksPerDay : (j.offered || j.clacks < OfferClacks)) return;
            int h = GenLocalDate.HourOfDay(bar.Map);
            if (h < 13 || h > 17 || !Rand.Chance(1f / OfferOdds)) return;
            if (back) { Second(bar, j); return; }
            j.offered = true;
            Map map = j.Map;
            IntVec3 at = bar.Position;
            DiaNode root = new DiaNode("A fishmonger on the way back from market has stopped at " + bar.LabelCap + " with an empty barrow, to look at the jaw on the wall. He has heard about it in three towns, he says: the jaw of the legendary " + j.fish + " that clacks shut on its own in a storm. \"A jaw that bites back.\" He would hang it over his own slab, and people would come miles to see it.\n\nHe offers " + JawOffer + " silver for it, plaque and all, cash now.");
            DiaOption sell = new DiaOption("Sell him the jaw (" + JawOffer + " silver)");
            sell.action = delegate
            {
                try
                {
                    if (j.Destroyed) return;
                    j.Destroy(DestroyMode.Vanish);
                    Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                    silver.stackCount = JawOffer;
                    GenPlace.TryPlaceThing(silver, at, map, ThingPlaceMode.Near);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] selling the jaw: " + e, 81241425); }
            };
            sell.link = new DiaNode("He counts it out on the counter and takes the jaw down himself, wrapped in a sack, and wheels it off on the barrow. The wall looks bare. The diners will not have the story with their supper now; it has gone to be told over somebody else's slab.");
            sell.link.options.Add(DiaOption.DefaultOK);
            DiaOption keep = new DiaOption("Keep it");
            keep.action = delegate
            {
                j.kept = true; j.turnedDown = 1; j.keptAt = Find.TickManager.TicksGame;
                bar.reputation = Mathf.Min(100f, bar.reputation + KeptFame);
            };
            keep.link = new DiaNode("He shrugs and says they will be sorry, and goes off with his empty barrow. But the regulars heard all of it, and by the evening everyone knows that the house was offered " + JawOffer + " silver for the jaw and would not sell. They like the place the better for it. The bar's name has risen.");
            keep.link.options.Add(DiaOption.DefaultOK);
            root.options.Add(sell);
            root.options.Add(keep);
            Find.WindowStack.Add(new Dialog_NodeTree(root, true, false, "A jaw for the fishmonger"));
        }

        // THE FISHMONGER COMES BACK (backlog 379): a year on, a better offer, and his own story
        static void Second(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Map map = j.Map;
            IntVec3 at = bar.Position;
            j.keptAt = Find.TickManager.TicksGame;          // not again this year, whatever is answered
            DiaNode root = new DiaNode("The fishmonger is back at " + bar.LabelCap + ", a year on, with his barrow and a better offer, and a story of his own. After he was turned down here he bought a jaw from a trader, a great toothy thing, and hung it over his slab and waited for a storm. It came, and the jaw hung there. It never clacked, not once, not in any storm all year, and his customers laughed at him for a season. He wants the real one, the jaw of the legendary " + j.fish + ".\n\nHe offers " + JawOffer2 + " silver for it, twice what he offered before.");
            DiaOption sell = new DiaOption("Sell him the jaw (" + JawOffer2 + " silver)");
            sell.action = delegate
            {
                try
                {
                    if (j.Destroyed) return;
                    j.Destroy(DestroyMode.Vanish);
                    Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                    silver.stackCount = JawOffer2;
                    GenPlace.TryPlaceThing(silver, at, map, ThingPlaceMode.Near);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] selling the jaw, the second time: " + e, 81241441); }
            };
            sell.link = new DiaNode("He counts it out with shaking hands and takes the jaw down as if it were glass. The wall looks bare. Somewhere a slab will have a crowd round it in the next storm.");
            sell.link.options.Add(DiaOption.DefaultOK);
            DiaOption keep = new DiaOption("Turn him down again");
            keep.action = delegate
            {
                j.turnedDown = 2;
                bar.reputation = Mathf.Min(100f, bar.reputation + KeptFame);
            };
            keep.link = new DiaNode("He laughs, a long time, and shakes the host's hand over the counter, and gives up. A house that turns down " + JawOffer2 + " silver twice for a jaw on its wall, he says, deserves the jaw, and he will not forget it. Every winter, when the sea is hard and his slab is bare for everyone else, a crate of his best fish will come to the door. The regulars tell it all evening. The bar's name has risen again.");
            keep.link.options.Add(DiaOption.DefaultOK);
            root.options.Add(sell);
            root.options.Add(keep);
            Find.WindowStack.Add(new Dialog_NodeTree(root, true, false, "The fishmonger comes back"));
        }

        // his crate, once every winter, out of respect
        static void WinterCrate(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Map map = bar.Map;
            int year = GenLocalDate.Year(map);
            if (j.crateYear == year || BarProgress.SeasonIndex(map) != 3) return;
            int h = GenLocalDate.HourOfDay(map);
            if (h < 7 || h > 11) return;
            j.crateYear = year;
            bool retiring = false, second = false;      // THE KNIVES GO TO THE APPRENTICES (backlog 406)
            try
            {
                if (j.knivesUp && j.knivesYear < 0) j.knivesYear = year;      // up before the year was kept
                retiring = j.knivesUp && !j.retired && year - j.knivesYear >= RetireWinters;
                second = j.retired && j.heirGood && j.secondYear < 0;
                if (second) j.secondYear = year;
                if (j.retired && j.heirTried && !j.heirGood) j.heirTried = false;      // the young cook may try again
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the knives go to the apprentices: " + e, 81241625); }
            try
            {
                List<ThingDef> fish = new List<ThingDef>();
                foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                    if (FishKinds.IsFishItem(d) && !CesspitFish.IsPitFish(d) && !PitLeviathan.Is(d.defName) && d.defName != "Fish_Toxfish") fish.Add(d);
                if (fish.Count == 0) return;
                fish.Sort(delegate(ThingDef a, ThingDef b) { return b.BaseMarketValue.CompareTo(a.BaseMarketValue); });
                ThingDef best = fish[Rand.Range(0, Mathf.Min(CrateBest, fish.Count))];
                j.masterFish = best.label;      // TWO SLABS, ONE JAW (backlog 397)
                int count = j.apprenticeSworn ? CrateCount * 3 / 2 : CrateCount;
                if (j.secondYear >= 0) count += CrateCount / 2;     // THE KNIVES GO TO THE APPRENTICES (backlog 406)
                bool bringer = j.visitLaughed && !j.apprenticeSworn && GenLocalDate.Year(map) > j.laughYear;     // THE FISHMONGER'S APPRENTICE (backlog 388)
                int n = count;
                while (n > 0)
                {
                    Thing t = ThingMaker.MakeThing(best);
                    t.stackCount = Mathf.Min(n, best.stackLimit);
                    n -= t.stackCount;
                    GenPlace.TryPlaceThing(t, bar.Position, map, ThingPlaceMode.Near);
                }
                if (bringer) Apprentice(bar, j, count, best.label);
                else Messages.Message("A crate of fish has come to the door of " + bar.LabelCap + ": " + count + " " + best.label + ", packed in ice and weed, the best on the fishmonger's slab, with his mark chalked on the lid. Every winter, out of respect, for the jaw the house would not sell him." + (j.apprenticeSworn ? " His apprentice carried it in himself, sat down under the jaw for a bowl of something hot without being asked, and went home; the crate is half as big again since the lad became his man." : ""),
                    new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the fishmonger's winter crate: " + e, 81241440); }
            try { FirstFish(bar, j); }      // THE APPRENTICE'S FIRST FISH (backlog 391): his own, wrapped on its own
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the apprentice's first fish: " + e, 81241507); }
            try { StallCrate(bar, j); Stall(bar, j); }      // THE APPRENTICE'S OWN STALL (backlog 394): his crate, then his asking
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the apprentice's stall: " + e, 81241520); }
            try { if (!j.sketchGiven) Sketch(bar, j); }      // THE FISHMONGER'S SLAB (backlog 382): his drawing, under the ice
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the fishmonger's sketch: " + e, 81241456); }
            try { if (retiring) Retire(bar, j); else if (second) SecondApprentice(bar, j); }      // THE KNIVES GO TO THE APPRENTICES (backlog 406)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the knives go to the apprentices: " + e, 81241625); }
            try { if (!second && j.secondYear >= 0 && year > j.secondYear && j.noteYear < 0) LastNote(bar, j, year); }      // THE OLD MAN'S LAST CRATE (backlog 411)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the old man's last crate: " + e, 81241637); }
            try { if (j.supperYear >= 0 && year > j.supperYear && j.scalesYear < 0) Scales(bar, j, year); }      // THE SLAB OVER THE COUNTER (backlog 413)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the slab over the counter: " + e, 81241644); }
            try      // THE GIRL'S OWN SLAB (backlog 414): her first fish weighed, then her crate every winter after
            {
                if (j.scalesYear >= 0 && j.girlYear < 0 && year - j.scalesYear >= GirlWinters) GirlsSlab(bar, j, year);
                else if (j.girlYear >= 0 && year > j.girlYear) GirlsCrate(bar, j);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the girl's own slab: " + e, 81241653); }
        }

        // THE FISHMONGER'S SLAB (backlog 382)
        public const string SketchDef = "OS_FishmongerSketch";
        public const float SketchOdds = 2f, SketchStars = 0.1f, SketchPerStorm = 0.02f, SketchCap = 0.3f;

        static void Sketch(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(SketchDef);
            if (def == null) return;
            Thing made = ThingMaker.MakeThing(def);
            made.SetFactionDirect(Faction.OfPlayer);
            Thing put = MinifyUtility.MakeMinified(made);
            if (put == null || !GenPlace.TryPlaceThing(put, bar.Position, bar.Map, ThingPlaceMode.Near)) return;
            j.sketchGiven = true; j.sketchClacks = j.clacks;
            Messages.Message("Under the ice in the fishmonger's crate, at the bottom, there was a folded paper: a pencil drawing of his own slab, the fish laid out in rows and the scales hung up, and over it all, drawn in carefully where he wanted it, the grudge jaw. Under it he has written \"next year?\". Frame it and hang it by the jaw, and anyone who has been to his town will laugh.",
                new LookTargets(put), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE FISHMONGER'S VISIT (backlog 385): one summer evening he comes to eat under the jaw
        public const int VisitFrom = 17, VisitTo = 19, VisitHours = 7, VisitPay = 80;
        public const float SketchCapLaughed = 0.45f;
        static void Visit(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Map map = bar.Map;
            int year = GenLocalDate.Year(map);
            if (j.visitYear == year || BarProgress.SeasonIndex(map) != 1) return;
            int h = GenLocalDate.HourOfDay(map);
            if (h < VisitFrom || h > VisitTo || !Rand.Chance(1f / OfferOdds)) return;
            j.visitYear = year;
            j.visitUntil = Find.TickManager.TicksGame + VisitHours * GenDate.TicksPerHour;
            Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
            silver.stackCount = VisitPay;
            GenPlace.TryPlaceThing(silver, bar.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 0.8f), map, "*the fishmonger*", new Color(0.9f, 0.85f, 0.7f), 3.5f);
            Messages.Message("The fishmonger himself has come to eat at " + bar.LabelCap + ", in his good coat, with no barrow. He has sat down under the jaw of the legendary " + j.fish + ", the jaw he could not buy, and ordered the fish he sent in the winter, and paid " + VisitPay + " silver for it on the counter before it came. He keeps looking up at the jaw." + (j.visitLaughed ? " He knows what it can do." : " He is staying late, he says. In case."),
                new LookTargets(j), MessageTypeDefOf.PositiveEvent, false);
        }

        // the jaw clacked while he was there
        static void Laughed(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            j.visitLaughed = true;
            j.laughYear = GenLocalDate.Year(bar.Map);
            Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
            silver.stackCount = VisitPay * 2;
            GenPlace.TryPlaceThing(silver, bar.Position, bar.Map, ThingPlaceMode.Near);
            bar.reputation = Mathf.Min(100f, bar.reputation + KeptFame);
            MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 1.4f), bar.Map, "*he laughs until he cries*", new Color(1f, 0.9f, 0.6f), 4f);
            Messages.Message("The jaw clacked shut over the fishmonger's head with the storm right overhead, and he went over backwards off his stool, and lay there on the floor of " + bar.LabelCap + " laughing until he cried. He has paid for his supper again, double, " + (VisitPay * 2) + " silver, \"for the show\", and he will tell it in his town for the rest of his life. From now on, everyone who has been to his town laughs twice as hard at his drawing. The bar's name has risen.",
                new LookTargets(j), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE FISHMONGER'S APPRENTICE (backlog 388): the crate comes on the lad's back, and he will not sit under the jaw
        public const int ApprenticeHours = 6;
        public const float FledFame = 1f;
        static void Apprentice(Building_SushiBar bar, Building_GrudgeJaw j, int count, string fishLabel)
        {
            Map map = bar.Map;
            j.apprenticeYear = GenLocalDate.Year(map);
            DiaNode root = new DiaNode("The fishmonger's crate has come to the door of " + bar.LabelCap + " on the back of his apprentice, a thin nervous lad with chapped hands: " + count + " " + fishLabel + ", packed in ice and weed. He has been sent to eat a supper on the house's account and come home with the crate's thanks. He has heard the story of the jaw so many times in his master's shop that he stands in the doorway and will not come any further in, and when he is shown to a seat he looks at the stool under the jaw of the legendary " + j.fish + " and goes white."
                + (j.apprenticeFled > 0 ? "\n\nIt is the same lad as before. He remembers. So does the jaw." : ""));
            DiaOption under = new DiaOption("Seat him under the jaw anyway");
            under.action = delegate { j.apprenticeUntil = Find.TickManager.TicksGame + ApprenticeHours * GenDate.TicksPerHour; };
            under.link = new DiaNode("He sits under it as if the stool were hot, and keeps his eyes on his bowl, and does not look up once. If he stays to the end of his supper, the regulars say, he is a man. If the jaw clacks over him first, the regulars say, they would not blame him.");
            under.link.options.Add(DiaOption.DefaultOK);
            DiaOption door = new DiaOption("Seat him by the door");
            door.link = new DiaNode("He eats by the door with his coat on, fast, and thanks the host twice, and is gone before his bowl is cold. He will be back next winter with the next crate. The jaw watches him go.");
            door.link.options.Add(DiaOption.DefaultOK);
            root.options.Add(under);
            root.options.Add(door);
            Find.WindowStack.Add(new Dialog_NodeTree(root, true, false, "The fishmonger's apprentice"));
        }

        // the jaw clacked over him before his supper was done
        static void Fled(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            j.apprenticeUntil = 0;
            j.apprenticeFled++;
            bar.reputation = Mathf.Min(100f, bar.reputation + FledFame);
            MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 1.4f), bar.Map, "*out of the door*", new Color(1f, 0.9f, 0.6f), 4f);
            Messages.Message("The jaw clacked shut over the fishmonger's apprentice before he had finished his supper, and he was out of the door of " + bar.LabelCap + " and halfway down the road with his bowl still in his hands before the noise had stopped. The regulars laughed until they had to sit down, and then went out to look for him. He will be back next winter with the next crate, and he will have to try again. The bar's name has risen a little.",
                new LookTargets(j), MessageTypeDefOf.NeutralEvent, false);
        }

        // THE APPRENTICE'S FIRST FISH (backlog 391): his own fish in the crate, a few winters on
        public const int FirstFishWinters = 2, FirstFishFrom = 18;
        public const float FirstFishStars = 0.4f, FirstFishFame = 1f;
        static void FirstFish(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Map map = bar.Map;
            int year = GenLocalDate.Year(map);
            if (!j.apprenticeSworn || j.firstFishYear >= 0) return;
            if (j.swornYear < 0) { j.swornYear = year; return; }       // sworn before the year was kept: count from now
            if (year < j.swornYear + FirstFishWinters) return;
            List<ThingDef> fish = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                if (FishKinds.IsFishItem(d) && !CesspitFish.IsPitFish(d) && !PitLeviathan.Is(d.defName) && d.defName != "Fish_Toxfish") fish.Add(d);
            if (fish.Count < 2) return;
            fish.Sort(delegate(ThingDef a, ThingDef b) { return a.BaseMarketValue.CompareTo(b.BaseMarketValue); });
            ThingDef his = fish[Rand.Range(fish.Count / 4, Mathf.Max(fish.Count / 4 + 1, fish.Count / 2))];      // a modest fish, off the end of a pier
            j.firstFishYear = year;
            Thing t = ThingMaker.MakeThing(his);
            t.stackCount = 1;
            GenPlace.TryPlaceThing(t, bar.Position, map, ThingPlaceMode.Near);
            string label = his.label;
            DiaNode root = new DiaNode("In the fishmonger's crate this winter, on top of the ice, there is one more fish, wrapped on its own in a clean cloth and tied with string: a " + label + ", not a big one, with a paper tucked under the string in a careful hand. \"The first fish I ever caught myself, off the end of the pier, the winter I sat under your jaw. I wanted you to have it. If you cook it I will come and tell them about it.\" It is signed by the fishmonger's man, who was the lad who went white at the sight of the jaw.");
            DiaOption cook = new DiaOption("Have it cooked for the counter tonight");
            cook.action = delegate
            {
                Thing f = t != null && !t.Destroyed && t.Spawned ? t : null;
                if (f == null)
                {
                    List<Thing> same = map.listerThings.ThingsOfDef(his);
                    for (int i = 0; i < same.Count && f == null; i++) if (same[i].Spawned && same[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) f = same[i];
                }
                if (f != null) { Thing one = f.stackCount > 1 ? f.SplitOff(1) : f; if (!one.Destroyed) one.Destroy(DestroyMode.Vanish); }
                int now = Find.TickManager.TicksGame, h = GenLocalDate.HourOfDay(map);
                j.firstFishFrom = now + Mathf.Max(0, FirstFishFrom - h) * GenDate.TicksPerHour;
                j.firstFishUntil = now + (24 - h) * GenDate.TicksPerHour;
            };
            cook.link = new DiaNode("The cook takes it to the counter and unwraps it like something breakable. Tonight, from six, it goes out a piece at a time, and the fishmonger's man is coming to stand under the jaw and tell its story.");
            cook.link.options.Add(DiaOption.DefaultOK);
            DiaOption larder = new DiaOption("Put it in the larder with the rest");
            larder.link = new DiaNode("It goes into the larder with the rest of the crate. The paper is pinned up behind the counter, where the regulars read it and say he has come a long way.");
            larder.link.options.Add(DiaOption.DefaultOK);
            root.options.Add(cook);
            root.options.Add(larder);
            Find.WindowStack.Add(new Dialog_NodeTree(root, true, false, "The apprentice's first fish"));
        }

        // the night it goes out: he stands under the jaw and tells its story
        static float FirstFishNight(Building_SushiBar bar, Building_GrudgeJaw j, ref string why)
        {
            int now = Find.TickManager.TicksGame;
            if (j.firstFishUntil <= 0 || now < j.firstFishFrom || now >= j.firstFishUntil) return 0f;
            j.firstFishDiners++;
            why += ", on the night the fishmonger's man stood under the jaw and told the regulars the story of the first fish he ever caught himself, and was not afraid of the jaw at all";
            if (j.firstFishDiners == 1)
            {
                bar.reputation = Mathf.Min(100f, bar.reputation + FirstFishFame);
                MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 1.4f), bar.Map, "*his first fish*", new Color(0.9f, 1f, 0.8f), 4f);
                Messages.Message("The fishmonger's man is standing under the jaw of the legendary " + j.fish + " at " + bar.LabelCap + ", his back to it, with a cup in his hand, telling the regulars about the first fish he ever caught himself, off the end of a pier, and they are eating it. He does not look up at the jaw once. He does not need to. The bar's name has risen, and everyone who eats here tonight will like it the better for it.",
                    new LookTargets(j), MessageTypeDefOf.PositiveEvent, false);
            }
            return FirstFishStars;
        }

        // THE APPRENTICE'S OWN STALL (backlog 394): a drawing of the jaw over his own slab, and a crate from it
        public const int StallWinters = 2, StallCount = 12, StallOdds = 3;
        public const float StallXp = 400f, StallStars = 0.15f, StallFame = 1f;
        static void Stall(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Map map = bar.Map;
            int year = GenLocalDate.Year(map);
            if (j.stallYear >= 0 || j.firstFishYear < 0 || year < j.firstFishYear + StallWinters || j.stallAsked == year) return;
            if (j.stallAsks >= 2) return;      // turned down twice: he lets it be
            bool again = j.stallAsks > 0;
            j.stallAsked = year; j.stallAsks++;
            Pawn hand = null;
            List<Pawn> cols = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn p = cols[i];
                if (p.skills == null || p.Downed) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Artistic);
                if (sk == null || sk.TotallyDisabled) continue;
                if (hand == null || sk.Level > hand.skills.GetSkill(SkillDefOf.Artistic).Level) hand = p;
            }
            string who = hand != null ? hand.LabelShort : "the host";
            DiaNode root = new DiaNode((again
                ? "The fishmonger's man has come with the crate again, and stands under the jaw turning his cap round in his hands. He has not hung anything over his stall yet. He asks again, if the house would not mind, for a drawing of the jaw."
                : "The fishmonger's man has come with the crate himself this winter, in a new coat, to say that he has a stall of his own now, in the next town, with his own name painted over it; his old master gave him his blessing and the loan of a barrow. There is one thing missing. Over his master's slab hangs a drawing of the jaw of the legendary " + j.fish + ", and he would like one over his, if the house would draw it for him: the jaw he sat out a supper under.")
                + "\n\n" + (hand != null ? who + " has the best hand for it." : "There is nobody with a hand for drawing; the host would have to do it."));
            DiaOption give = new DiaOption("Draw him the jaw (" + who + ")");
            give.action = delegate
            {
                j.stallYear = year;
                bar.reputation = Mathf.Min(100f, bar.reputation + StallFame);
                if (hand != null && !hand.Dead && hand.skills != null)
                {
                    SkillRecord sk = hand.skills.GetSkill(SkillDefOf.Artistic);
                    if (sk != null && !sk.TotallyDisabled) sk.Learn(StallXp, true);
                }
                MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 1.4f), map, "*drawn*", new Color(0.9f, 1f, 0.8f), 4f);
            };
            give.link = new DiaNode(who + " sits down under the jaw with a pencil and the back of a menu and draws it, every tooth, with the brass plate under it, while he watches and does not say a word. He rolls it up in a clean cloth like his first fish and takes it home on the barrow. From next winter, he says, there will be a crate from his own stall as well, a small one, and the house can tell him which is better. The regulars are arguing about it already. The bar's name has risen.");
            give.link.options.Add(DiaOption.DefaultOK);
            DiaOption no = new DiaOption("Not this year");
            no.link = new DiaNode(again
                ? "He nods, and says he understands: it is the house's jaw. He will not ask again. He eats his supper under it all the same, and goes home with the empty crate."
                : "He nods and says perhaps next winter, and eats his supper under the jaw, and goes home with the empty crate.");
            no.link.options.Add(DiaOption.DefaultOK);
            root.options.Add(give);
            root.options.Add(no);
            Find.WindowStack.Add(new Dialog_NodeTree(root, true, false, "The apprentice's own stall"));
        }

        // his own crate, from the winter after the drawing: smaller, his own pick
        static void StallCrate(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Map map = bar.Map;
            int year = GenLocalDate.Year(map);
            if (j.stallYear < 0 || year <= j.stallYear || j.stallCrateYear == year) return;
            j.stallRun = j.stallCrateYear == year - 1 ? Mathf.Max(1, j.stallRun) + 1 : 1;      // TWO SLABS, ONE JAW (backlog 397): his comes with his master's
            j.stallCrateYear = year;
            List<ThingDef> fish = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                if (FishKinds.IsFishItem(d) && !CesspitFish.IsPitFish(d) && !PitLeviathan.Is(d.defName) && d.defName != "Fish_Toxfish") fish.Add(d);
            if (fish.Count < 2) return;
            fish.Sort(delegate(ThingDef a, ThingDef b) { return b.BaseMarketValue.CompareTo(a.BaseMarketValue); });
            int lo = Mathf.Min(CrateBest, fish.Count - 1), hi = Mathf.Min(fish.Count, Mathf.Max(lo + 1, fish.Count / 3));
            ThingDef his = fish[Rand.Range(lo, hi)];       // good, but not the master's best: his own pick, off his own boat
            j.manFish = his.label;
            int n = StallCount;
            while (n > 0)
            {
                Thing t = ThingMaker.MakeThing(his);
                t.stackCount = Mathf.Min(n, his.stackLimit);
                n -= t.stackCount;
                GenPlace.TryPlaceThing(t, bar.Position, map, ThingPlaceMode.Near);
            }
            Messages.Message("A second crate has come to the door of " + bar.LabelCap + " with the fishmonger's: smaller, " + StallCount + " " + his.label + " packed in ice and weed, with a new name chalked on the lid and under it a little drawing of the jaw. From the fishmonger's man's own stall, in the next town. The regulars who know both towns have started arguing which is better.",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // in the review, with the jaw: one in StallOdds diners knows both towns
        static float StallArgument(Building_SushiBar bar, Building_GrudgeJaw j, ref string why)
        {
            if (j.stallYear < 0 || !Rand.Chance(1f / StallOdds)) return 0f;
            j.stallArgued++;
            why += ", and they argued all supper with the next stool whether the old fishmonger's slab or his man's new stall was the better, both of them with this jaw drawn over them";
            int held = j.masterWins + j.manWins + j.tastingDraws;
            if (held == 0) return StallStars;
            why += ", and brought up the tastings, " + Tally(j);     // TWO SLABS, ONE JAW (backlog 397)
            return StallStars + TastingScoreStars;
        }

        // he sat it out: the fishmonger's man for life
        static void Sworn(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            j.apprenticeUntil = 0;
            j.apprenticeSworn = true;
            j.swornYear = GenLocalDate.Year(bar.Map);      // THE APPRENTICE'S FIRST FISH (backlog 391)
            MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 1.4f), bar.Map, "*he stayed*", new Color(0.9f, 1f, 0.8f), 4f);
            Messages.Message("The fishmonger's apprentice sat out his whole supper under the jaw of the legendary " + j.fish + " at " + bar.LabelCap + ", to the last spoonful, and the jaw never moved. When he stood up the regulars clapped him to the door. His master will hear of it before he is home: a lad who will sit under that jaw is the fishmonger's man for life, and from now on the winter crates will be half as big again, and he will carry them himself.",
                new LookTargets(j), MessageTypeDefOf.PositiveEvent, false);
        }

        static bool SketchNear(Building_SushiBar bar)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(SketchDef);
            if (def == null) return false;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
                if (all[i].Spawned && !all[i].IsForbidden(Faction.OfPlayer) && all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) return true;
            return false;
        }

        // in the review, with the jaw: one in SketchOdds diners has been to his town
        static float SketchLaugh(Building_SushiBar bar, Building_GrudgeJaw j, ref string why)
        {
            if (!j.sketchGiven || !Rand.Chance(1f / SketchOdds) || !SketchNear(bar)) return 0f;
            int storms = Mathf.Max(0, j.clacks - j.sketchClacks);
            why += storms > 0
                ? ", and they laughed at the fishmonger's drawing by it, having been to his town, where his own jaw has not clacked once in all the " + storms + " storm" + (storms == 1 ? "" : "s") + " this one has"
                : ", and they laughed at the fishmonger's drawing by it, having been to his town and seen his slab";
            if (j.visitLaughed) why += ", and harder still, having heard how the fishmonger laughed until he cried under it";
            return j.visitLaughed ? Mathf.Min(SketchCapLaughed, 2f * (SketchStars + SketchPerStorm * storms)) : Mathf.Min(SketchCap, SketchStars + SketchPerStorm * storms);
        }

        // TWO SLABS, ONE JAW (backlog 397): the old fishmonger and his man, side by side under the jaw, one summer evening
        public const int TastingRun = 3, TastingHours = 6, TastingRoundPer = 12, TastingRoundMin = 60;
        public const float TastingStars = 0.2f, TastingFame = 1f, TastingScoreStars = 0.05f;
        static void Tasting(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Map map = bar.Map;
            int now = Find.TickManager.TicksGame;
            if (j.tastingUntil > 0) { if (now >= j.tastingUntil) Tasted(bar, j); return; }
            if (j.stallRun < TastingRun || now < j.visitUntil) return;
            int year = GenLocalDate.Year(map);
            if (j.tastingYear == year || BarProgress.SeasonIndex(map) != 1) return;
            int h = GenLocalDate.HourOfDay(map);
            if (h < VisitFrom || h > VisitTo || !Rand.Chance(1f / OfferOdds)) return;
            bool first = j.masterWins + j.manWins + j.tastingDraws == 0;
            j.tastingYear = year;
            j.tastingUntil = now + TastingHours * GenDate.TicksPerHour;
            j.tastingMaster = j.tastingMan = 0;
            j.tastingCrowd = j.crowdNext; j.crowdNext = false;      // THE REMATCH NOBODY ASKED FOR (backlog 400): the best-attended of all
            MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 0.8f), map, "*the tasting*", new Color(0.9f, 0.85f, 0.7f), 3.5f);
            Messages.Message((first
                ? "The old fishmonger and his man have come to " + bar.LabelCap + " together, in their good coats, and sat down side by side under the jaw of the legendary " + j.fish + ", drawn over both their slabs. Three winters running both crates have come, and the regulars have argued about them every one of them; tonight it is to be settled. Everyone at the counter until midnight gets a piece from each crate, side by side, and votes. The loser buys the round."
                : "The old fishmonger and his man are back at " + bar.LabelCap + " for the summer's tasting, side by side under the jaw, " + Tally(j) + ". Everyone at the counter until midnight gets a piece from each crate, and votes. The loser buys the round.")
                + (j.tastingCrowd ? " After the winter's rematch, the whole coast has heard of it: there are people standing three deep at the counter, and more outside." : "")
                + " (" + Fish(j.masterFish, "the old shop's best") + " against " + Fish(j.manFish, "the stall's own pick") + ".)",
                new LookTargets(j), MessageTypeDefOf.PositiveEvent, false);
        }

        // in the review, with the jaw, during the tasting: a piece from each crate, and a vote
        static float TastingVote(Building_SushiBar bar, Building_GrudgeJaw j, ref string why)
        {
            if (j.tastingUntil <= 0 || Find.TickManager.TicksGame >= j.tastingUntil) return 0f;
            bool old = Rand.Chance(0.5f);
            if (old) j.tastingMaster++; else j.tastingMan++;
            why += ", and tasted a piece from each crate side by side, the old fishmonger's " + Fish(j.masterFish, "fish") + " and his man's " + Fish(j.manFish, "fish") + ", and voted for the " + (old ? "old man's" : "young man's");
            if (j.tastingCrowd) { why += ", three deep at the counter in the best-attended tasting of all"; return TastingStars + CrowdStars; }
            return TastingStars;
        }

        // midnight: the votes are counted, the loser buys the round, and the jaw clacks
        static void Tasted(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Map map = bar.Map;
            int m = j.tastingMaster, n = j.tastingMan;
            j.tastingUntil = 0;
            int round = Mathf.Max(TastingRoundMin, (m + n) * TastingRoundPer);
            bool crowd = j.tastingCrowd;
            j.tastingCrowd = false;
            if (crowd) { round *= 2; bar.reputation = Mathf.Min(100f, bar.reputation + CrowdFame); }
            Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
            silver.stackCount = round;
            GenPlace.TryPlaceThing(silver, bar.Position, map, ThingPlaceMode.Near);
            bar.reputation = Mathf.Min(100f, bar.reputation + TastingFame);
            string how;
            if (m > n) { j.masterWins++; how = "The old fishmonger's slab has it, " + m + " to " + n + ". His man paid for the round, " + round + " silver on the counter, and took it well, mostly."; }
            else if (n > m) { j.manWins++; how = "His man's stall has it, " + n + " to " + m + ". The old fishmonger paid for the round, " + round + " silver on the counter, and said he had taught the lad everything he knows, which is true."; }
            else { j.tastingDraws++; how = (m == 0 ? "Nobody came to the counter to vote, and they argued it out between themselves until they were hoarse, and called it a draw." : "It came out even, " + m + " to " + n + ".") + " They went halves on the round, " + round + " silver on the counter, and neither of them will admit it."; }
            int won = m > n ? 1 : n > m ? 2 : 0;      // THE REMATCH NOBODY ASKED FOR (backlog 400): the run of wins
            if (won != 0 && won == j.lastWinner) j.winRun++;
            else { j.winRun = won == 0 ? 0 : 1; j.rematchAsked = false; }
            j.lastWinner = won;
            MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 1.4f), map, "*CLACK*", new Color(0.9f, 0.9f, 1f), 4f);
            Messages.Message("Midnight at " + bar.LabelCap + ", and the tasting is over. " + (crowd ? "It was the best-attended tasting there has ever been, and the round was twice the size. " : "") + how + " As the votes were counted the jaw of the legendary " + j.fish + " clacked shut over the two of them, once, with not a cloud in the sky, and the regulars will never let either of them forget it. The bar's name has risen. (" + Tally(j) + ".)",
                new LookTargets(j), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE REMATCH NOBODY ASKED FOR (backlog 400): a challenge chalked on a crate lid, one winter morning, the host to judge
        public const int RematchRun = 3, RematchFrom = 7, RematchTo = 11;
        public const float RematchFame = 1f, SulkStars = 0.1f, CrowdStars = 0.1f, CrowdFame = 1f;
        static void Rematch(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Map map = bar.Map;
            int now = Find.TickManager.TicksGame;
            if (j.sulkUntil > 0) { if (now >= j.sulkUntil) j.sulkUntil = 0; return; }
            if (j.winRun < RematchRun || j.rematchAsked || j.tastingUntil > 0 || now < j.visitUntil) return;
            int year = GenLocalDate.Year(map);
            if (j.rematchYear == year || BarProgress.SeasonIndex(map) != 3) return;
            int h = GenLocalDate.HourOfDay(map);
            if (h < RematchFrom || h > RematchTo || !Rand.Chance(1f / OfferOdds)) return;
            j.rematchAsked = true; j.rematchYear = year;
            bool champOld = j.lastWinner == 1;
            string champ = champOld ? "the old fishmonger" : "his man", chall = champOld ? "his man" : "the old fishmonger";
            string champFish = champOld ? Fish(j.masterFish, "his best") : Fish(j.manFish, "his own pick"), challFish = champOld ? Fish(j.manFish, "his own pick") : Fish(j.masterFish, "his best");
            int until = now + (24 - h) * GenDate.TicksPerHour;
            DiaNode root = new DiaNode("Early on a winter morning, before the counter is open, " + chall + " is at the door of " + bar.LabelCap + " with a crate under his arm, and chalked on its lid in big letters: REMATCH. " + (champOld ? "The old man" : "The lad") + " has won " + j.winRun + " tastings in a row and " + chall + " has had enough of hearing about it. Behind him, already, comes " + champ + ", who heard about it at the harbour.\n\n"
                + "The challenge is this: a whole fish each, cut at the counter by their own hand, and no votes, no regulars: the host to judge alone. " + (champOld ? "The old man" : "The lad") + " cuts " + champFish + " the way he always has; " + chall + " cuts " + challFish + " as if his life hung on it. Both plates are set in front of the host. Both of them are watching.");
            DiaOption toOld = new DiaOption("Give it to the old fishmonger");
            toOld.action = delegate { Verdict(bar, j, 1, champOld, until); };
            toOld.link = new DiaNode("The host pushes the young man's plate back an inch and nods at the old man's. The old fishmonger says nothing at all, which from him is a great deal, and wipes his knife. His man takes his crate and sits down under the jaw and will not say a word to anyone until midnight; the house brings him something hot, on the house, and the regulars come in all day to have a look at him. The bar's name has risen, and the next summer's tasting, everyone says, will be the best-attended there has ever been.");
            toOld.link.options.Add(DiaOption.DefaultOK);
            DiaOption toMan = new DiaOption("Give it to his man");
            toMan.action = delegate { Verdict(bar, j, 2, champOld, until); };
            toMan.link = new DiaNode("The host pushes the old man's plate back an inch and nods at the young man's. His man goes red to the ears. The old fishmonger looks at the plate for a long time, and says he taught the lad that cut, and sits down under the jaw and will not say another word until midnight; the house brings him something hot, on the house, and the regulars come in all day to have a look at him. The bar's name has risen, and the next summer's tasting, everyone says, will be the best-attended there has ever been.");
            toMan.link.options.Add(DiaOption.DefaultOK);
            root.options.Add(toOld);
            root.options.Add(toMan);
            Find.WindowStack.Add(new Dialog_NodeTree(root, true, false, "The rematch nobody asked for"));
        }

        static void Verdict(Building_SushiBar bar, Building_GrudgeJaw j, int to, bool champOld, int until)
        {
            try
            {
                if (to == 1) j.rematchMaster++; else j.rematchMan++;
                j.sulker = to == 1 ? 2 : 1;
                j.sulkUntil = until;
                j.crowdNext = true;
                if (to != (champOld ? 1 : 2)) { j.winRun = 0; j.rematchAsked = false; }      // the challenger has it: the run is broken
                bar.reputation = Mathf.Min(100f, bar.reputation + RematchFame);
                if (j.Spawned) MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 1.4f), j.Map, "*the host has spoken*", new Color(0.9f, 0.85f, 0.7f), 4f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the rematch: " + e, 81241566); }
            try { KnivesUp(bar, j); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the two knives: " + e, 81241594); }
        }

        // THE TWO KNIVES ON THE WALL (backlog 403)
        public const float KnivesStars = 0.05f, LuckStars = 0.12f;
        public const int LuckDays = 7;

        // after a verdict: once each has been given one, the two knives go up under the jaw
        static void KnivesUp(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            if (j.knivesUp || j.rematchMaster < 1 || j.rematchMan < 1) return;
            j.knivesUp = true;
            j.knivesYear = GenLocalDate.Year(bar.Map);      // THE KNIVES GO TO THE APPRENTICES (backlog 406)
            if (j.Spawned) MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 1.8f), j.Map, "*two knives*", new Color(0.8f, 0.85f, 0.9f), 4f);
            Messages.Message("The host has given a rematch to the old fishmonger once now, and to his man once, and this morning, before the sulking started, the two of them did a thing nobody expected: each took the knife he had cut with at the counter, wiped it, and gave it to the bar. They are hung under the jaw of the " + j.fish + ", crossed, on a strip of driftwood, the old man's long and worn hollow, his man's new and bright. Neither of them will say whose idea it was.",
                new LookTargets(j), MessageTypeDefOf.PositiveEvent, false);
        }

        // in the review, with the jaw
        static float Knives(Building_SushiBar bar, Building_GrudgeJaw j, string cook, ref string why)
        {
            if (!j.knivesUp) return 0f;
            float add = KnivesStars;
            BarWorld w = BarWorld.Get;
            if (w != null && !cook.NullOrEmpty() && cook == w.luckName && Find.TickManager.TicksGame < w.luckUntil)
            {
                add += LuckStars;
                why += ", cut by " + cook + " so clean you could read through it, the week they cut their notches with one of the two knives off the wall for luck";
            }
            else why += j.retired ? ", under the fishmonger's man's knife, hanging alone beneath the jaw where two were crossed" : ", under the two rematch knives crossed beneath the jaw";
            return add;
        }

        // from the thorn-cutter's knife changing hands (BarThornCutter.KnifeTo): the one giving it up cuts their notches
        // with one of the two knives, for luck, if they are up by a bar on this map
        public static string Notched(Map map, Pawn from)
        {
            if (map == null || from == null) return "";
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(JawDef);
            if (def == null) return "";
            List<Thing> all = map.listerThings.ThingsOfDef(def);
            Building_GrudgeJaw j = null;
            for (int i = 0; i < all.Count && j == null; i++)
            {
                Building_GrudgeJaw k = all[i] as Building_GrudgeJaw;
                if (k != null && k.Spawned && k.knivesUp) j = k;
            }
            BarWorld w = BarWorld.Get;
            if (j == null || w == null) return "";
            w.luckName = from.LabelShort;
            w.luckUntil = Find.TickManager.TicksGame + LuckDays * GenDate.TicksPerDay;
            return j.retired ? " (at the last moment they put their own knife down and cut them instead with the fishmonger's man's knife, taken down from under the jaw, for luck; all week the cuts at the counter will come out clean)"
                : " (at the last moment they put their own knife down and cut them instead with one of the two rematch knives taken down from under the jaw, for luck; all week the cuts at the counter will come out clean)";
        }

        // THE KNIVES GO TO THE APPRENTICES (backlog 406)
        public const int RetireWinters = 2, HeirAge = 13, SecondHours = 6;
        public const float HeirGood = 4f, HeirStars = 0.08f, HeirFame = 1f, SecondFame = 1.5f, SecondStars = 0.1f;

        // the youngest at the bar who can cook
        static Pawn Youngest(Map map)
        {
            Pawn best = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p == null || p.Dead || p.skills == null || p.ageTracker == null || p.ageTracker.AgeBiologicalYears < HeirAge) continue;
                SkillRecord s = p.skills.GetSkill(SkillDefOf.Cooking);
                if (s == null || s.TotallyDisabled) continue;
                if (best == null || p.ageTracker.AgeBiologicalTicks < best.ageTracker.AgeBiologicalTicks) best = p;
            }
            return best;
        }

        // the winter crate came with only his man
        static void Retire(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Pawn heir = Youngest(bar.Map);
            if (heir == null) return;      // nobody to give it to: next winter
            j.retired = true;
            j.heirName = heir.LabelShort;
            j.heirTried = false;
            bar.reputation = Mathf.Min(100f, bar.reputation + HeirFame);
            if (j.Spawned) MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 1.8f), j.Map, "*one knife*", new Color(0.8f, 0.85f, 0.9f), 4f);
            Messages.Message("The crate came to " + bar.LabelCap + " this winter with only the fishmonger's man under it. The old man has stopped coming: his hands have gone stiff, and the road is long, and he has sent his best and says the jaw will know why. His man stood a while under the jaw of the " + j.fish + " without a word, then took the old knife down, the long one worn hollow, and put it in the hands of " + heir.LabelShort + ", the youngest cook at the bar, and hung his own up alone where the two were crossed. He will stay for a supper of " + heir.LabelShort + "'s cutting, on the house, and then go home and tell the old man how it was.",
                new LookTargets(heir), MessageTypeDefOf.PositiveEvent, false);
        }

        // in the review, with the jaw: the young cook's dishes
        static float HeirDish(Building_SushiBar bar, Building_GrudgeJaw j, string cook, float stars, ref string why)
        {
            if (!j.retired || j.heirName.NullOrEmpty() || cook.NullOrEmpty() || cook != j.heirName) return 0f;
            float add = HeirStars;
            why += ", cut by " + cook + " with the old fishmonger's knife, worn hollow, that his man gave them off the wall";
            if (!j.heirTried)
            {
                j.heirTried = true;
                j.heirGood = stars + add >= HeirGood;
                if (j.heirGood)
                {
                    why += ", and served on the house to the fishmonger's man, who cleaned the plate and nodded";
                    bar.reputation = Mathf.Min(100f, bar.reputation + HeirFame);
                    Messages.Message("The fishmonger's man ate the first dish " + cook + " cut with the old knife at " + bar.LabelCap + ", on the house, every bite, and then sat back and nodded twice and said the old man would want to hear it. He has gone home with the plate's story. Something will come of it next winter.",
                        new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
                }
                else
                {
                    why += ", and served on the house to the fishmonger's man, who ate every bite and said nothing";
                    Messages.Message("The fishmonger's man ate the first dish " + cook + " cut with the old knife at " + bar.LabelCap + ", on the house, every bite, and said nothing at all, and went home. The old knife takes some learning. " + cook + " can try him again after next winter's crate.",
                        new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
                }
            }
            return add;
        }

        // the next winter after a good review: a second apprentice under the crate
        static void SecondApprentice(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            j.secondUntil = Find.TickManager.TicksGame + SecondHours * GenDate.TicksPerHour;
            bar.reputation = Mathf.Min(100f, bar.reputation + SecondFame);
            if (j.Spawned) MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 1.4f), j.Map, "*a new apprentice*", new Color(0.9f, 1f, 0.8f), 4f);
            Messages.Message("The crate came to " + bar.LabelCap + " this winter on two backs: the fishmonger's man, and a small fierce girl with salt-cracked hands who carried her end as if it were the whole thing. His second apprentice, he says; the old man sent her, after he heard about " + (j.heirName ?? "the young cook") + "'s plate. The crate is bigger by half again. And when she was shown to a seat she walked past the door, sat down on the stool under the jaw of the legendary " + j.fish + " without being told, and asked what was good.",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // in the review, with the jaw, while she is at her supper under it
        static float SecondNight(Building_SushiBar bar, Building_GrudgeJaw j, ref string why)
        {
            if (j.secondUntil <= 0 || Find.TickManager.TicksGame >= j.secondUntil) return 0f;
            why += ", next to the fishmonger's second apprentice, who sat down under the jaw unasked and is telling everyone how she will cut the fish";
            return SecondStars;
        }

        // THE OLD MAN'S LAST CRATE (backlog 411)
        public const int NoteDays = 20, SupperHours = 7, SupperStartOdds = 20, SupperClackOdds = 60;
        public const float SupperStars = 0.15f, SupperFame = 1f, SlabFame = 3f, SlabStars = 0.1f;

        // the winter after the second apprentice first came: a note in the crate
        static void LastNote(Building_SushiBar bar, Building_GrudgeJaw j, int year)
        {
            j.noteYear = year;
            j.noteAt = Find.TickManager.TicksGame;
            Messages.Message("At the bottom of this winter's crate to " + bar.LabelCap + ", under the ice, there was a note, folded small, in the old fishmonger's own big careful hand, the first thing he has sent himself since he stopped coming. He has heard everything, he writes: the knife, the plate, the girl on the stool. He would like one more supper under that jaw, before his eyes go. In the summer, if the house will have him. His man will bring him.",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // the next summer: he comes, and sits under the jaw, and maybe it clacks
        static void LastSupper(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Map map = bar.Map;
            int now = Find.TickManager.TicksGame;
            if (j.supperUntil > 0)
            {
                if (now >= j.supperUntil) { j.supperUntil = 0; if (!j.supperLaughed) SupperQuiet(bar, j); return; }
                if (!j.supperLaughed && Rand.Chance(1f / SupperClackOdds)) SupperClack(bar, j);
                return;
            }
            if (j.noteYear < 0 || j.supperYear >= 0 || now - j.noteAt < NoteDays * GenDate.TicksPerDay || BarProgress.SeasonIndex(map) != 1) return;
            int h = GenLocalDate.HourOfDay(map);
            if (h < VisitFrom || h > VisitTo || !Rand.Chance(1f / SupperStartOdds)) return;
            j.supperYear = GenLocalDate.Year(map);
            j.supperUntil = now + SupperHours * GenDate.TicksPerHour;
            if (j.Spawned) MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 0.8f), map, "*the old man*", new Color(0.95f, 0.9f, 0.75f), 4f);
            Messages.Message("The old fishmonger has come to " + bar.LabelCap + " for his last supper under the jaw, slowly, on his man's arm, in his good coat, which is too big for him now. They have sat him on the stool under the jaw of the legendary " + j.fish + ". " + (j.heirName ?? "The young cook") + " is cutting his fish with his own old knife, worn hollow, and his second apprentice is carrying it to him. He keeps looking up at the jaw. He is staying late, he says. In case.",
                new LookTargets(j), MessageTypeDefOf.PositiveEvent, false);
        }

        // the jaw clacked over him, whatever the weather
        static void SupperClack(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            j.supperLaughed = true;
            j.slabLeft = true;
            j.clacks++;
            bar.reputation = Mathf.Min(100f, bar.reputation + SlabFame);
            foreach (Pawn p in bar.Map.mapPawns.FreeColonistsSpawned) Remember(p, "OS_TheOldMansLaugh");
            if (j.Spawned) MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 0.8f), bar.Map, "*CLACK*", new Color(0.9f, 0.9f, 1f), 4f);
            Messages.Message("There was no storm. The night over " + bar.LabelCap + " was still and clear. And the jaw of the legendary " + j.fish + " clacked shut over the old fishmonger's head all the same, once, loud as a dropped tray, and he went back on his stool into his man's arms and laughed, the way he laughed the first time, until he cried, and everyone at the bar with him. When he could speak he said the jaw had known him. He has left the bar the name of his slab, to paint over the counter, since he will not be needing it now. The bar's name has risen.",
                new LookTargets(j), MessageTypeDefOf.PositiveEvent, false);
        }

        // the night passed quiet
        static void SupperQuiet(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            bar.reputation = Mathf.Min(100f, bar.reputation + SupperFame);
            Messages.Message("The old fishmonger sat out the whole of his last supper under the jaw at " + bar.LabelCap + ", and it never clacked. He did not seem to mind. He ate every bite " + (j.heirName ?? "the young cook") + " cut him, and patted the jaw on his way out, as if it were an old dog, and went home on his man's arm. The bar's name has risen.",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // in the review, with the jaw: his last supper, and after, his slab's name over the counter
        static float LastSupperNight(Building_SushiBar bar, Building_GrudgeJaw j, ref string why)
        {
            float add = 0f;
            if (j.supperUntil > 0 && Find.TickManager.TicksGame < j.supperUntil)
            {
                why += ", on the night the old fishmonger came back for his last supper under the jaw";
                add += SupperStars;
            }
            if (j.slabLeft)
            {
                why += ", under the name of the old fishmonger's slab, painted over the counter";
                add += SlabStars;
            }
            return add;
        }

        // THE SLAB OVER THE COUNTER (backlog 413)
        public const float ScalesFame = 2f, ScalesStars = 0.2f;

        // the winter after his last supper: the crate with a black band round it, and his scales
        static void Scales(Building_SushiBar bar, Building_GrudgeJaw j, int year)
        {
            j.scalesYear = year;
            bar.reputation = Mathf.Min(100f, bar.reputation + ScalesFame);
            if (j.Spawned) MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 0.8f), j.Map, "*his scales*", new Color(0.85f, 0.8f, 0.6f), 4f);
            Messages.Message("This winter's crate came to " + bar.LabelCap + " with a black band painted round the lid, carried by the fishmonger's man and the girl both, in their good coats. The old man has died, in the autumn, in his sleep. On top of the fish, wrapped in a clean apron, they have brought his brass scales off the slab, the pans worn thin and bright, and they ask if the house will hang them over the counter, " + (j.slabLeft ? "under his slab's name" : "under the jaw") + ". The crates will keep coming, under his man's mark now. From now on the first fish cut at the bar each day will be weighed on his scales first. The bar's name has risen.",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // in the review, with the jaw: the first fish a cook cuts each day is weighed on his scales first
        static float Weighed(Building_SushiBar bar, Building_GrudgeJaw j, string cook, ref string why)
        {
            if (j.scalesYear < 0 || cook.NullOrEmpty()) return 0f;
            int day = Find.TickManager.TicksGame / GenDate.TicksPerDay;
            if (j.scalesDay == day) return 0f;
            j.scalesDay = day;
            int lb = Rand.RangeInclusive(1, 6), oz = Rand.RangeInclusive(0, 15);
            why += ", the first fish of the day, weighed on the old fishmonger's scales over the counter before " + cook + " cut it, honest to the grain: " + lb + " lb " + oz + " oz";
            return ScalesStars;
        }

        // THE GIRL'S OWN SLAB (backlog 414)
        public const int GirlWinters = 2, GirlCount = 12;
        public const float GirlFame = 1.5f, GirlStars = 0.15f;
        public const string GirlThought = "OS_HerFirstFishWeighed";

        static ThingDef SecondBest()
        {
            List<ThingDef> fish = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                if (FishKinds.IsFishItem(d) && !CesspitFish.IsPitFish(d) && !PitLeviathan.Is(d.defName) && d.defName != "Fish_Toxfish") fish.Add(d);
            if (fish.Count == 0) return null;
            fish.Sort(delegate(ThingDef a, ThingDef b) { return b.BaseMarketValue.CompareTo(a.BaseMarketValue); });
            return fish[Mathf.Min(fish.Count - 1, Rand.Range(1, Mathf.Min(CrateBest + 1, fish.Count)))];
        }

        static void Drop(Building_SushiBar bar, ThingDef d, int n)
        {
            while (n > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(n, d.stackLimit);
                n -= t.stackCount;
                GenPlace.TryPlaceThing(t, bar.Position, bar.Map, ThingPlaceMode.Near);
            }
        }

        // the winter she comes alone, with her own first fish to be weighed before she opens
        static void GirlsSlab(Building_SushiBar bar, Building_GrudgeJaw j, int year)
        {
            j.girlYear = year;
            bar.reputation = Mathf.Min(100f, bar.reputation + GirlFame);
            ThingDef first = SecondBest();
            if (first != null) Drop(bar, first, 1);
            foreach (Pawn p in bar.Map.mapPawns.FreeColonistsSpawned) Remember(p, GirlThought);
            int lb = Rand.RangeInclusive(2, 9), oz = Rand.RangeInclusive(0, 15);
            if (j.Spawned) MoteMaker.ThrowText(j.DrawPos + new Vector3(0f, 0f, 0.8f), j.Map, "*" + lb + " lb " + oz + " oz*", new Color(0.85f, 0.8f, 0.6f), 4f);
            Messages.Message("This winter the second apprentice came to " + bar.LabelCap + " alone, with the crate, and with a parcel of her own under her arm. She has a slab of her own now, she says, in the town by the sea, with her own name over it, and this is the first fish off her own boat, and before she opens she would like it weighed on the old man's scales over the counter, so that it starts honest. The host took the scales down, and set the fish" + (first != null ? ", a " + first.label + "," : "") + " in the pan, with the whole bar gone quiet to watch: " + lb + " lb " + oz + " oz, to the grain. She wrote it down in a little book, and cried a bit, and left the fish for the house. The bar's name has risen.",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // every winter after: her own crate alongside his man's, and a letter in each
        static void GirlsCrate(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            ThingDef d = SecondBest();
            if (d == null) return;
            Drop(bar, d, GirlCount);
            j.girlLetters++;
            string[] lines = {
                "Hers says his man's fish are kept too long on the ice and he knows it. His says hers are caught too small and she knows it.",
                "Hers says the old man would have laughed at his man's filleting. His says the old man did laugh at it, and then said it would do.",
                "Hers encloses a scale off her best fish this autumn, as big as a coin, for the bar to judge. His encloses a bigger one, and no comment.",
                "Hers says she has been told by a diner at the bar that her fish are better. His says he has been told the same, by the same diner.",
                "Hers says nothing about fish at all, only asks after the scales. So does his. The host has written to both that they are well." };
            Messages.Message("A second crate came to " + bar.LabelCap + " this winter beside his man's, under the girl's own mark: " + GirlCount + " " + d.label + " off her slab in the town by the sea. There is a letter in each crate, and they are about each other. " + lines[(j.girlLetters - 1) % lines.Length],
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // in the review, with the jaw, any winter day after she came: the first diner is asked to settle it
        static float Argued(Building_SushiBar bar, Building_GrudgeJaw j, ref string why)
        {
            if (j.girlYear < 0 || BarProgress.SeasonIndex(bar.Map) != 3) return 0f;
            int day = Find.TickManager.TicksGame / GenDate.TicksPerDay;
            if (j.girlDay == day) return 0f;
            j.girlDay = day;
            bool hers = Rand.Chance(0.5f);
            if (hers) j.girlHers++; else j.girlHis++;
            why += ", and was asked by the host to settle, once and for all, whose fish is better, the girl's off her own slab in the town by the sea or the old man's man's, and said " + (hers ? "hers" : "his") + " (that is " + j.girlHers + " for her and " + j.girlHis + " for him so far; both will be told)";
            return GirlStars;
        }

        // THE TASTING AT THE BAR (backlog 415)
        public const int BlindAt = 10, BlindHours = 7;
        public const float BlindStars = 0.3f, BlindFame = 2f, NameStars = 0.1f;
        public const string BlindThought = "OS_TheBlindTasting";

        // from the bar's tick: the evening they both come, and the counting when it is over
        static void Blind(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Map map = bar.Map;
            int now = Find.TickManager.TicksGame;
            if (j.blindUntil > 0 && now >= j.blindUntil && j.blindWinner == 0) { Blinded(bar, j); return; }
            if (j.girlYear < 0 || j.blindYear >= 0 || j.girlHers + j.girlHis < BlindAt) return;
            int year = GenLocalDate.Year(map);
            if (year <= j.girlYear || BarProgress.SeasonIndex(map) != 3) return;
            int h = GenLocalDate.HourOfDay(map);
            if (h < 17 || h > 19) return;
            j.blindYear = year;
            j.blindUntil = now + BlindHours * GenDate.TicksPerHour;
            j.blindHers = j.blindHis = 0;
            ThingDef a = SecondBest(), b = SecondBest();
            if (a != null) Drop(bar, a, 1);
            if (b != null) Drop(bar, b, 1);
            Messages.Message("They have both come to " + bar.LabelCap + " tonight, the girl from her slab by the sea and the old man's man, on the same winter evening and without arranging it, each with one fish wrapped in paper under an arm, because the diners' tally has reached " + (j.girlHers + j.girlHis) + " and somebody has to settle it. The house is to cook both side by side and serve every diner tonight a piece of each on the one plate, not saying which is which, and the bar votes by leaving the bones of the better one on the left. Whoever loses hangs the other's name under the old man's scales for a year. They are sitting at opposite ends of the counter, not looking at each other.",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // in the review, with the jaw: on the night, every diner votes; for a year after, the name under the scales
        static float BlindNight(Building_SushiBar bar, Building_GrudgeJaw j, ref string why)
        {
            int now = Find.TickManager.TicksGame;
            if (j.blindUntil > 0 && now < j.blindUntil && j.blindWinner == 0)
            {
                bool hers = Rand.Chance(0.5f);
                if (hers) j.blindHers++; else j.blindHis++;
                bool leftFirst = Rand.Chance(0.5f);
                why += ", and was served the girl's fish and the old man's man's side by side on the one plate without being told which was which, and left the bones of the " + (leftFirst ? "first" : "second") + " piece on the left (" + (j.blindHers + j.blindHis) + " plate" + (j.blindHers + j.blindHis == 1 ? "" : "s") + " cleared so far; nobody is counting yet, out loud)";
                return BlindStars;
            }
            if (j.blindWinner != 0 && j.nameUntil > now)
            {
                why += ", under the old man's scales, where " + (j.blindWinner == 1 ? "his man has had to hang the girl's name" : "the girl has had to hang his man's name") + " for a year after the tasting at the bar";
                return NameStars;
            }
            return 0f;
        }

        // the night is over: the bones are counted
        static void Blinded(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            bool cast = j.blindHers == j.blindHis;
            bool hers = cast ? Rand.Chance(0.5f) : j.blindHers > j.blindHis;
            j.blindWinner = hers ? 1 : 2;
            j.nameUntil = Find.TickManager.TicksGame + GenDate.TicksPerYear;
            bar.reputation = Mathf.Min(100f, bar.reputation + BlindFame);
            foreach (Pawn p in bar.Map.mapPawns.FreeColonistsSpawned) Remember(p, BlindThought);
            string count = j.blindHers + j.blindHis == 0 ? "Nobody came to eat, so the host tasted both and decided it alone" : (cast ? "The bones came out even, " + j.blindHers + " and " + j.blindHis + ", and the host had the casting vote" : "The host counted the bones on the left of the plates, " + Mathf.Max(j.blindHers, j.blindHis) + " to " + Mathf.Min(j.blindHers, j.blindHis));
            Messages.Message("The tasting at " + bar.LabelCap + " is over. " + count + ": " + (hers ? "hers" : "his") + ". " + (hers
                ? "The old man's man went red, and then laughed, and shook her hand across the counter, and wrote her name out himself on a card in his best hand and hung it under the old man's scales, where it stays for a year. She bought the bar a round."
                : "The girl said a word her mother would not have liked, and then laughed, and wrote his man's name out on a card and hung it under the old man's scales herself, a little crooked, where it stays for a year. He bought the bar a round.") + " The bar's name has risen.",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        static string BlindLine(Building_GrudgeJaw j)
        {
            int now = Find.TickManager.TicksGame;
            if (j.blindUntil > 0 && now < j.blindUntil && j.blindWinner == 0) return "; tonight they are both at the counter for a tasting, a piece of each on every plate and nobody told which (+" + BlindStars.ToString("0.0#") + " stars a diner)";
            if (j.blindWinner == 0) return j.girlYear >= 0 && j.girlHers + j.girlHis >= BlindAt ? "; the tally has reached " + (j.girlHers + j.girlHis) + ", and they are to come and settle it at the counter one winter evening" : "";
            string who = j.blindWinner == 1 ? "she" : "his man";
            return "; they settled it at the counter one winter night with a piece of each on every plate, and " + who + " won, " + Mathf.Max(j.blindHers, j.blindHis) + " to " + Mathf.Min(j.blindHers, j.blindHis)
                + (j.nameUntil > now ? ", and " + (j.blindWinner == 1 ? "her" : "his") + " name hangs under the scales for the year (+" + NameStars.ToString("0.0#") + " stars)" : "")
                + TakenLine(j);
        }

        // THE NAME TAKEN DOWN (backlog 416)
        public const int TakenHours = 5;
        public const float TakenStars = 0.2f, TakenFame = 1f, CleanOdds = 0.7f;
        public const string TakenThought = "OS_TheNameTakenDown";

        static string Loser(Building_GrudgeJaw j) { return j.blindWinner == 1 ? "the old man's man" : "the girl"; }
        static string Winner(Building_GrudgeJaw j) { return j.blindWinner == 1 ? "the girl" : "the old man's man"; }

        // from the bar's tick: the loser comes the first winter evening after the year is up; and the supper's end
        static void TakeDown(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Map map = bar.Map;
            int now = Find.TickManager.TicksGame;
            if (j.takenUntil > 0 && now >= j.takenUntil && j.takenDone == 0) { TakenDone(bar, j); return; }
            if (j.blindWinner == 0 || j.nameUntil <= 0 || now < j.nameUntil || j.takenYear >= 0) return;
            if (BarProgress.SeasonIndex(map) != 3) return;
            int h = GenLocalDate.HourOfDay(map);
            if (h < 17 || h > 19) return;
            j.takenYear = GenLocalDate.Year(map);
            j.takenUntil = now + TakenHours * GenDate.TicksPerHour;
            ThingDef d = SecondBest();
            if (d != null) Drop(bar, d, 1);
            Messages.Message("The year is up, and " + Loser(j) + " has come to " + bar.LabelCap + " tonight in person, as is only right, to take " + Winner(j) + "'s name down from under the old man's scales, and has stayed to eat. The host is serving them " + Winner(j) + "'s fish, out of this winter's crate, and has not said whose it is. Every diner tonight is watching to see if they clear the plate.",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // in the review, with the jaw: the diners watching the loser's plate
        static float TakenNight(Building_SushiBar bar, Building_GrudgeJaw j, ref string why)
        {
            if (j.takenUntil <= 0 || Find.TickManager.TicksGame >= j.takenUntil || j.takenDone != 0) return 0f;
            why += ", and kept one eye on " + Loser(j) + " at the end of the counter, who has come to take the winner's name down and is eating the winner's fish without knowing it";
            return TakenStars;
        }

        // the supper is over: did they clear the plate?
        static void TakenDone(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            bool clean = Rand.Chance(CleanOdds);
            j.takenDone = clean ? 1 : 2;
            bar.reputation = Mathf.Min(100f, bar.reputation + (clean ? TakenFame : TakenFame * 0.5f));
            if (clean)
            {
                foreach (Pawn p in bar.Map.mapPawns.FreeColonistsSpawned) Remember(p, TakenThought);
                ThingDef d = SecondBest();
                if (d != null) Drop(bar, d, 1);
            }
            Messages.Message(clean
                ? Loser(j).CapitalizeFirst() + " cleared the plate at " + bar.LabelCap + ", every flake, and wiped it with the bread, and the diners told them, out loud, all together, whose fish it was. They put their head in their hands, and then laughed, and the card with " + Winner(j) + "'s name on it has gone into the drawer under the counter with the others. " + Winner(j).CapitalizeFirst() + ", told by the next trader, sent one more fish with this winter's crate than usual, by way of thanks. The bar's name has risen."
                : Loser(j).CapitalizeFirst() + " left a little on the plate at " + bar.LabelCap + ", pushed to one side, and nobody said a word about whose fish it was. They took " + Winner(j) + "'s card down from under the scales, folded it once and put it in an inside pocket, and went home. The bar's name has risen a little.",
                new LookTargets(bar), clean ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
        }

        static string TakenLine(Building_GrudgeJaw j)
        {
            if (j.takenUntil > 0 && Find.TickManager.TicksGame < j.takenUntil && j.takenDone == 0) return "; tonight " + Loser(j) + " has come to take the name down, and is eating " + Winner(j) + "'s fish without being told (+" + TakenStars.ToString("0.0#") + " stars a diner)";
            if (j.takenDone == 1) return "; when the year was up " + Loser(j) + " came to take the name down, cleared a plate of " + Winner(j) + "'s fish without knowing whose, and the card is in the drawer under the counter" + DrawerLine(j);
            if (j.takenDone == 2) return "; when the year was up " + Loser(j) + " came to take the name down, left a little of " + Winner(j) + "'s fish on the plate, and took the card home";
            return "";
        }

        // THE DRAWER UNDER THE COUNTER (backlog 417)
        public const int DrawerHours = 4;
        public const float DrawerStars = 0.15f, DrawerPerCard = 0.02f, DrawerMax = 0.3f, DrawerFame = 0.5f;
        public const string DrawerThought = "OS_TheYearsCard";

        static readonly string[] YearStories = {
            "the winter the crate came late, through the snow, and every fish in it was perfect",
            "the night the rice caught on the bottom of the pot and the whole bar said it was the best they had had",
            "the year someone left an umbrella that is still standing in the corner, and nobody has come back for it",
            "the night the jaw clacked during the toast and everyone pretended it had been meant",
            "the summer the children sat along the counter and counted the bones on every plate out loud",
            "the winter the whole bar sang, and nobody can remember what, or who started it",
            "the year the trader brought the letters for both slabs on the one day, and they had crossed",
            "the night the lamps went out and the host cut the fish by feel, and nobody could tell",
        };

        static int Cards(Building_GrudgeJaw j) { return 1 + (j.slabLeft ? 1 : 0) + (j.girlYear >= 0 ? 1 : 0) + j.drawerCards; }

        static string CardList(Building_GrudgeJaw j)
        {
            string s = Winner(j) + "'s name in " + Loser(j) + "'s hand";
            if (j.slabLeft) s += ", the name of the old man's slab";
            if (j.girlYear >= 0) s += ", the weight of the girl's first fish on his scales";
            if (j.drawerCards > 0) s += ", and " + j.drawerCards + " year" + (j.drawerCards == 1 ? "'s card" : "s' cards") + " in the cooks' hands";
            int open = j.drawerSpaces - j.spaceFilled;
            if (open > 0) s += (open == 1 ? ", with a space left in the row a card wide" : ", with " + open + " spaces left in the row, each a card wide");
            if (j.spaceFilled > 0) s += (j.spaceFilled == 1 ? ", and the card a grandchild wrote into the space left for " + SpaceFor(j, 0) : ", and the " + j.spaceFilled + " cards grandchildren wrote into the spaces left for those who used to ask");
            return s;
        }

        // from the bar's tick: the cards come out one winter evening a year; and go back in, with one more
        static void Drawer(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Map map = bar.Map;
            int now = Find.TickManager.TicksGame;
            if (j.drawerUntil > 0 && now >= j.drawerUntil) { DrawerShut(bar, j); return; }
            if (j.takenDone != 1 || j.drawerUntil > 0) return;
            int year = GenLocalDate.Year(map);
            if (year <= j.takenYear || j.drawerYear >= year) return;
            if (BarProgress.SeasonIndex(map) != 3) return;
            int h = GenLocalDate.HourOfDay(map);
            Pawn asker = Asker(null);
            // THE ONE WHO ASKS (backlog 418): the one who always asked is not among the regulars any more
            if (AskerGone(j))
            {
                if (j.drawerQuiet != year)
                {
                    if (h < 18 || h > 19) return;
                    j.drawerQuiet = year;
                    Messages.Message("Nobody asked to see the cards at " + bar.LabelCap + " tonight. " + j.drawerAskerName + ", who always asked, was not there to, and the host did not like to take them out without being asked. The evening went by, and the drawer under the counter stayed shut.",
                        new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
                    return;
                }
                if (h < QuietUntil || h > QuietUntil + 1) return;
                Pawn next = Asker(j.drawerAskerId);
                j.drawerFor = j.drawerAskerName;
                j.drawerYear = year;
                j.drawerUntil = now + QuietHours * GenDate.TicksPerHour;
                string who = next != null ? next.LabelShort : "an old regular";
                Messages.Message("Late in the evening at " + bar.LabelCap + ", " + who + " cleared their throat at the end of the counter, and asked, not very loud, if they might see the cards, the way " + j.drawerAskerName + " always used to. The host had them out of the drawer before they had finished asking, and laid them along the counter: " + CardList(j) + ". Every diner tonight is reading them down the counter.",
                    new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
                SetAsker(j, next);
                return;
            }
            if (h < 18 || h > 19) return;
            if (j.drawerAskerId == null) SetAsker(j, asker);
            j.drawerYear = year;
            j.drawerUntil = now + DrawerHours * GenDate.TicksPerHour;
            Messages.Message((j.drawerAskerName != null ? j.drawerAskerName + ", the bar's oldest regular," : "The bar's oldest regular") + " asked " + bar.LabelCap + "'s host tonight if they might see the cards, as they do every winter now, and the host took them out of the drawer under the counter and laid them along it end to end: " + CardList(j) + ". Every diner tonight is reading them down the counter, one by one.",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        public const int QuietUntil = 21, QuietHours = 3;

        // the oldest of the bar's regulars still about (but the one gone), by age
        static Pawn Asker(string notId)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.regulars == null) return null;
            Pawn best = null;
            for (int i = 0; i < w.regulars.Count; i++)
            {
                Pawn p = w.regulars[i];
                if (p == null || p.Dead || p.Destroyed || p.ageTracker == null || !p.RaceProps.Humanlike) continue;
                if (notId != null && p.ThingID == notId) continue;
                if (best == null || p.ageTracker.AgeBiologicalTicks > best.ageTracker.AgeBiologicalTicks) best = p;
            }
            return best;
        }

        static void SetAsker(Building_GrudgeJaw j, Pawn p)
        {
            j.drawerAskerId = p != null ? p.ThingID : null;
            j.drawerAskerName = p != null ? p.LabelShort : null;
        }

        // the one who always asked is no longer a regular of the bar (lapsed, or dead, or gone)
        static bool AskerGone(Building_GrudgeJaw j)
        {
            if (j.drawerAskerId == null || j.drawerAskerName == null) return false;
            BarWorld w = BarWorld.Get;
            if (w == null || w.regulars == null) return false;
            for (int i = 0; i < w.regulars.Count; i++)
            {
                Pawn p = w.regulars[i];
                if (p != null && p.ThingID == j.drawerAskerId) return p.Dead || p.Destroyed;
            }
            return true;
        }

        // in the review, with the jaw: reading the cards down the counter
        static float DrawerNight(Building_SushiBar bar, Building_GrudgeJaw j, ref string why)
        {
            if (j.drawerUntil <= 0 || Find.TickManager.TicksGame >= j.drawerUntil) return 0f;
            int n = Cards(j);
            why += ", and read the " + n + " cards laid out along the counter from the drawer underneath it, one by one, all the way down";
            return Mathf.Min(DrawerMax, DrawerStars + DrawerPerCard * n);
        }

        // the night is over: the youngest cook writes this year's card
        static void DrawerShut(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            j.drawerUntil = 0;
            Pawn w = Youngest(bar.Map);
            string story = YearStories[j.drawerCards % YearStories.Length];
            bool space = !j.drawerFor.NullOrEmpty();
            if (space)
            {
                story = "the winter " + j.drawerFor + " stopped coming, who asked to see these cards every winter, and nobody else liked to";
                if (j.spaceNames == null) j.spaceNames = new List<string>();
                if (j.spaceYears == null) j.spaceYears = new List<int>();
                while (j.spaceNames.Count < j.drawerSpaces) j.spaceNames.Add(null);      // spaces left before their names were kept
                while (j.spaceYears.Count < j.drawerSpaces) j.spaceYears.Add(-1);
                j.spaceNames.Add(j.drawerFor);
                j.spaceYears.Add(GenLocalDate.Year(bar.Map));
                j.drawerSpaces++;
                j.drawerFor = null;
            }
            j.drawerCards++;
            j.drawerWriter = w != null ? w.LabelShort : null;
            bar.reputation = Mathf.Min(100f, bar.reputation + DrawerFame);
            if (w != null) Remember(w, DrawerThought);
            Messages.Message("When the cards had gone all the way down the counter at " + bar.LabelCap + ", " + (w != null ? w.LabelShort + ", the youngest at the bar who cooks," : "the host") + " wrote this year's card, in their best hand, with the year at the top: " + story + "." + (space ? " Laying it out at the end of the row, they left a space after it, a card wide, and the host saw, and did not move it up." : "") + " It went into the drawer with the others, " + Cards(j) + " now. The bar's name has risen a little.",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE SPACE FILLED (backlog 422): years after a space was left for one who used to ask, their grandchild fills it
        public const int SpaceYears = 2, SpaceHours = 5, SpaceOdds = 3;
        public const float SpaceStars = 0.2f, SpaceFame = 1f;
        public const string SpaceThought = "OS_TheSpaceFilled";
        static readonly string[] SpaceWho = {
            "a girl of about twelve, with {0}'s ears and {0}'s way of leaning on a counter",
            "a tall young man who stood in the door the way {0} used to, as if waiting to be asked in",
            "a boy of nine or so, holding the trader's hand, who had been told all about this bar on the road",
            "a young woman with {0}'s laugh, who had come the long way round on purpose",
        };
        static readonly string[] SpaceWords = {
            "{0} used to tell us about these cards. I didn't believe there were so many. There are.",
            "{0} asked to see them every winter. This one is for asking.",
            "I came a long way to sit where {0} sat. The fish was as good as they said.",
            "For {0}, who would have read this one first.",
            "{0} never told us about the space. I think they would have liked it filled.",
        };

        static string SpaceFor(Building_GrudgeJaw j, int k)
        {
            if (j.spaceNames != null && k < j.spaceNames.Count && !j.spaceNames[k].NullOrEmpty()) return j.spaceNames[k];
            return "the one who used to ask";
        }

        // from the bar's tick: a winter evening, a grandchild comes in with a trader and sees the space
        static void SpaceFilled(Building_SushiBar bar, Building_GrudgeJaw j)
        {
            Map map = bar.Map;
            int now = Find.TickManager.TicksGame;
            if (j.spaceUntil > 0 && now >= j.spaceUntil) j.spaceUntil = 0;
            if (j.drawerSpaces <= j.spaceFilled || j.spaceUntil > 0 || j.drawerUntil > 0) return;
            if (BarProgress.SeasonIndex(map) != 3) return;
            int year = GenLocalDate.Year(map);
            if (j.spaceYear >= year) return;
            int left = j.spaceYears != null && j.spaceFilled < j.spaceYears.Count ? j.spaceYears[j.spaceFilled] : -1;
            if (left >= 0 && year < left + SpaceYears) return;
            int h = GenLocalDate.HourOfDay(map);
            if (h < 17 || h > 18) return;
            int day = GenDate.DaysPassed;
            if (j.spaceTried == day) return;
            j.spaceTried = day;
            if (!Rand.Chance(1f / SpaceOdds)) return;
            string name = SpaceFor(j, j.spaceFilled);
            string who = string.Format(SpaceWho[j.spaceFilled % SpaceWho.Length], name);
            string words = string.Format(SpaceWords[j.spaceFilled % SpaceWords.Length], name);
            j.spaceLast = words;
            j.spaceLastFor = name;
            j.spaceFilled++;
            j.spaceYear = year;
            j.spaceUntil = now + SpaceHours * GenDate.TicksPerHour;
            bar.reputation = Mathf.Min(100f, bar.reputation + SpaceFame);
            List<Pawn> col = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < col.Count; i++) Remember(col[i], SpaceThought);
            Messages.Message("A trader's party came in out of the cold at " + bar.LabelCap + " this evening, and with them " + who + ". The cards were not out, but the host had them out for a moment to show the trader, and " + name + "'s grandchild saw the space at the end of the row, a card wide, and asked why it was there. The host told them. Then the host gave them a blank card and the pen, and they sat a long time over it, and wrote: \"" + words + "\" It went into the space, and the space is filled. Every diner tonight is reading that card first. The bar's name has risen.",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // in the review, with the jaw, the night a space is filled
        static float SpaceNight(Building_SushiBar bar, Building_GrudgeJaw j, ref string why)
        {
            if (j.spaceUntil <= 0 || Find.TickManager.TicksGame >= j.spaceUntil) return 0f;
            why += ", and read first, before anything else on the counter, the card a grandchild of " + (j.spaceLastFor ?? "the one who used to ask") + " had just written into the space left for them: \"" + j.spaceLast + "\"";
            return SpaceStars;
        }

        static string DrawerLine(Building_GrudgeJaw j)
        {
            if (j.spaceUntil > 0 && Find.TickManager.TicksGame < j.spaceUntil) return "; tonight a grandchild of " + (j.spaceLastFor ?? "the one who used to ask") + " filled the space left in the row for them, and every diner is reading that card first (+" + SpaceStars.ToString("0.0#") + " stars)";
            if (j.drawerUntil > 0 && Find.TickManager.TicksGame < j.drawerUntil) return "; tonight the cards are out of it and laid along the counter, " + Cards(j) + " of them, and every diner is reading them (+" + DrawerStars.ToString("0.0#") + " stars and more for each card)";
            if (j.drawerCards > 0) return "; every winter " + (j.drawerAskerName.NullOrEmpty() ? "the oldest regular" : j.drawerAskerName) + " asks to see the cards, and the youngest cook writes the year's (" + Cards(j) + " in the drawer now" + (j.drawerWriter.NullOrEmpty() ? "" : ", the last in " + j.drawerWriter + "'s hand") + (j.drawerSpaces > j.spaceFilled ? ", and a space in the row for each one who used to ask" : "") + (j.spaceFilled > 0 ? "; " + (j.spaceFilled == 1 ? "one space has" : j.spaceFilled + " spaces have") + " been filled by a grandchild, the last for " + (j.spaceLastFor ?? "the one who used to ask") : "") + ")";
            return "; every winter after, the cards are to come out of it one evening and be read down the counter";
        }

        // in the review, with the jaw, while the loser sulks under it
        static float Sulking(Building_SushiBar bar, Building_GrudgeJaw j, ref string why)
        {
            if (j.sulkUntil <= 0 || Find.TickManager.TicksGame >= j.sulkUntil) return 0f;
            why += ", and had a good look at " + (j.sulker == 1 ? "the old fishmonger" : "his man") + ", sulking under the jaw over something hot on the house since the host gave the rematch against him";
            return SulkStars;
        }

        static string Fish(string label, string otherwise) { return label.NullOrEmpty() ? otherwise : label; }

        static string Tally(Building_GrudgeJaw j)
        {
            int held = j.masterWins + j.manWins + j.tastingDraws;
            return "the old man " + j.masterWins + ", his man " + j.manWins + (j.tastingDraws > 0 ? ", " + j.tastingDraws + " drawn" : "") + " in " + held + " tasting" + (held == 1 ? "" : "s");
        }

        static string TastingLine(Building_GrudgeJaw j)
        {
            if (j.tastingUntil > 0 && Find.TickManager.TicksGame < j.tastingUntil) return "; tonight they are both here, side by side under it, for a tasting (+" + TastingStars.ToString("0.0#") + " stars a diner)";
            if (j.masterWins + j.manWins + j.tastingDraws == 0) return j.stallRun >= TastingRun ? "; both crates have come " + j.stallRun + " winters running, and a tasting is talked of for the summer" : "";
            int re = j.rematchMaster + j.rematchMan;
            string rem = re == 0 ? "" : "; the host has judged " + (re == 1 ? "a rematch" : re + " rematches") + " between them, the old man " + j.rematchMaster + ", his man " + j.rematchMan
                + (j.sulkUntil > 0 && Find.TickManager.TicksGame < j.sulkUntil ? ", and " + (j.sulker == 1 ? "the old man" : "his man") + " is sulking under it now (+" + SulkStars.ToString("0.0#") + " stars a diner)" : "")
                + (j.crowdNext ? ", and next summer's tasting will be the best-attended of all" : "")
                + (j.knivesUp && !j.retired ? "; their two rematch knives hang crossed under it (+" + KnivesStars.ToString("0.0#") + " stars)" : "");
            if (j.retired) return "; they held a tasting under it every summer, " + Tally(j) + rem
                + "; the old man has stopped coming, and his knife has gone to " + (j.heirName ?? "the youngest cook") + " (+" + HeirStars.ToString("0.0#") + " stars on their dishes), his man's hangs alone under it (+" + KnivesStars.ToString("0.0#") + " stars)"
                + (j.secondYear >= 0 ? "; a second apprentice carries the crate with him now, and it is bigger by half again" + (j.slabLeft ? "; the old man came back for one last supper, and the jaw clacked over him on a clear night, and he left the bar his slab's name, painted over the counter (+" + SlabStars.ToString("0.0#") + " stars)" : j.supperYear >= 0 ? (j.supperUntil > 0 && Find.TickManager.TicksGame < j.supperUntil ? "; the old man is here tonight, for his last supper under it (+" + SupperStars.ToString("0.0#") + " stars a diner)" : "; the old man came back for one last supper under it, and went home content") : j.noteYear >= 0 ? "; the old man has written that he would like one more supper under it, in the summer" : "")
                + (j.scalesYear >= 0 ? "; he died the autumn after, and his brass scales hang over the counter now, and the first fish of every day is weighed on them before it is cut (+" + ScalesStars.ToString("0.0#") + " stars to that diner)" + (j.girlYear >= 0 ? "; the girl has a slab of her own by the sea, and her first fish was weighed on them, and her crate comes every winter beside his man's, with a letter arguing whose fish is better (" + j.girlLetters + " winter" + (j.girlLetters == 1 ? "" : "s") + " of letters; the diners say " + j.girlHers + " for her, " + j.girlHis + " for him; +" + GirlStars.ToString("0.0#") + " stars to the first winter diner a day who is asked)" + BlindLine(j) : "") : "") : j.heirGood ? "; his man liked " + (j.heirName ?? "the young cook") + "'s plate, and something will come of it next winter" : j.heirTried ? "; his man ate " + (j.heirName ?? "the young cook") + "'s plate and said nothing" : "; his man waits for the first plate cut with it");
            return "; they hold a tasting under it every summer, " + Tally(j) + rem;
        }

        static void Remember(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        // the bar's text
        public static string Line(Building_SushiBar bar)
        {
            Building_GrudgeJaw j = Best(bar);
            if (j == null) return null;
            return "The jaw of the legendary " + j.fish + (j.cook.NullOrEmpty() ? "" : " that hunted " + j.cook) + " hangs in reach: diners love the story (+" + JawStars.ToString("0.0#") + " stars, +" + JawCookStars.ToString("0.0#") + " more for " + (j.cook ?? "its cook") + "'s dishes)."
                + (j.kept ? " Not for sale: the house turned down the fishmonger" + (j.turnedDown >= 2 ? " twice, and his crate of fish comes every winter" + (j.sketchGiven ? "; his drawing of his slab, the jaw drawn over it and \"next year?\" under it, makes those who know his town laugh" + (SketchNear(bar) ? "" : ", if it is hung by the bar") + (j.visitLaughed ? "; he came to eat one summer, and the jaw clacked over him, and he laughed until he cried" + (j.apprenticeSworn ? "; his apprentice sat out a supper under it, and is his man for life, and the crates are half as big again" + (j.firstFishDiners > 0 ? "; he told the story of his first fish under it, the night the house cooked it" : "") + (j.stallYear >= 0 ? "; it is drawn over his own stall now, in the next town, and his crate comes too" + (j.stallArgued > 0 ? ", and " + j.stallArgued + " diner" + (j.stallArgued == 1 ? " has" : "s have") + " argued which slab is better" : "") + TastingLine(j) : "") : j.apprenticeFled > 0 ? "; his apprentice has been clacked out of the door " + (j.apprenticeFled == 1 ? "once" : j.apprenticeFled + " times") : "") : j.visitYear >= 0 ? "; he came to eat one summer, under the jaw" : "") : "") : "") + " (+" + KeptStars.ToString("0.0#") + " stars)." : j.clacks > 0 ? " It has clacked on " + j.clacks + " stormy night" + (j.clacks == 1 ? "" : "s") + "." : "");
        }
    }
}
