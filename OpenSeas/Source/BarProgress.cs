// What a bar earns beyond silver: recipes, furniture, and buyers.
//
// RECIPES BY SERVING. Some recipes are not offered at the counter until the colony's bars have served enough plates
// between them (BarWorld.plates): the chirashi bowl at 10, the omakase at 30. A postfix on RecipeDef.AvailableNow
// hides them until then. The signature dishes need no lock of their own: each needs the flesh of its leviathan.
//
// FURNITURE (Defs\Cooking.xml, behind the research "fine dining"). A seat on a bar's seat cell - the bar stool, or any
// chair - lets a diner wait half as long again and forgive a short wait. A paper lantern near the bar is worth half a
// star. A fish tank near the bar makes diners pay more, and fish stored in a tank do not age at all.
//
// LIVE FISH. A fish that is in a tank, or came out of one within the hour, is live (FishTiers.Live); a dish made of
// nothing but live fish is one step better, within what its fish allows (Dishes.Judge), and says so.
//
// FISH OF THE DAY. Each morning, if the colony keeps a bar, one kind of fish (never a leviathan's flesh; more often a
// common fish) is in fashion until the next. A dish remembers the fish most of it was made of (CompDish.fish), and a
// diner served one made of the day's fish tips double and thinks half a star better of the bar.
//
// REGULARS (Regulars, at the foot of this file). A diner who leaves five stars may say they will be back. The colony
// keeps up to six such: the world is told never to forget them, and when people of their faction next visit while a
// bar is open, the regular walks in with them (the same person, the same taste and purse). A regular is greeted by
// name: half a star, and they tip half as much again; and when one has eaten well a party of diners follows sooner.
// One who is served badly (two stars or fewer) or left unserved stops coming.
//
// THE CRITIC (Critic, at the foot of this file). Once a bar is sought out (reputation 60), every ten to fifteen days
// one of the people visiting turns out to be a critic. A letter names them and says what they like. They are seated
// before anybody, and their review is worth five. Four and a half stars or more and they leave a PLAQUE, a small thing
// to stand near a bar: diners pay a tenth more for each one in reach, up to three. If they go away unfed the bar's
// name suffers a little.
//
// SELLING. Every trader buys dishes (a postfix on TraderKindDef.WillTrade); their price already goes by quality.
// Every trader buys bottled soy sauce (OS_SoySauce) too: it is the colony's plain export from the bar's garden.
//
// THE TROPHY LADLE (ladle; GiveLadle from CookOffEnd; Building_TrophyLadle, OS_TrophyLadle). The winner of a cook-off
// is given a silver ladle on a little stand, with the score engraved, set down by the bar nearest them (on a free cell
// within a few steps, else beside it to be installed where one likes). There is one ladle: when the other cook wins
// a later cook-off, it changes hands, the engraving is redone, and how many times it has changed hands is kept.
// A ladle that is lost or destroyed is made again at the next win. Its label names the holder. A draw keeps it where
// it is.
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI.Group;

namespace OpenSeas
{
    public class BarWorld : GameComponent
    {
        public int plates;
        public ThingDef fishOfDay;
        public ThingDef outingFish;         // STAFF OUTING: what the staff caught on the day off, to be tomorrow's fish of the day
        public int outingDay = -1;          // the day (as fishDay counts) whose fish of the day is the staff's own catch
        public ThingDef wholeFish;          // WHOLE FISH, WHOLE TABLE: a fish every diner ate of last night, to be tomorrow's fish of the day
        public int fishDay = -1;
        public List<Pawn> regulars = new List<Pawn>();
        public List<int> regularSeen = new List<int>();        // when each last came, by the game's ticks
        public List<string> regularUsual = new List<string>(); // each one's usual, as a dish's def name ("" for none yet)
        public List<int> regularTab = new List<int>();         // silver each owes a bar that lets regulars run a tab
        public Pawn critic;
        public int nextCritic, plaques;
        public Pawn rival;              // a diner sent by a rival bar to give a bad review, while they sit (Rival)
        public int nextRival;
        public List<string> famed = new List<string>();        // names of dishes the bars have served, newest last
        public List<string> famedNote = new List<string>();    // beside each: who cooked it, who ate it and the stars ("" on old ones)
        public Dictionary<string, int> cellarMarks = new Dictionary<string, int>();      // LOW STOCK MARKS (CellarBook.cs)
        List<string> cellarKeys; List<int> cellarVals;
        public DayLog madeLog = new DayLog();                   // SELL-THROUGH (SellThrough.cs): plates made, by dish and day
        public List<string> scrawls = new List<string>();      // A PAGE TORN OUT (GuestBook.cs): what walkouts scrawled
        public List<int> ownIds = new List<int>(), ownCounts = new List<int>();     // THE COOK IN THE BOOK: entries of their own each cook has found
        public string firstPage;                               // THE BOOK'S FIRST PAGE (GuestBook.cs): kept for good
        public List<string> guestBook = new List<string>();    // the guest book's entries, newest last (GuestBook.cs)
        public string bookLine;         // the best thing said today, and its stars and day, until the day is over
        public float bookStars;
        public int bookDay = -1;
        public Pawn graduate;           // an apprentice who has been offered a bar of their own, until one is built
        public List<Pawn> lifers = new List<Pawn>();    // KITTEN FOR A REGULAR: regulars for life, never lost to a bad review
        public bool coupleFireworks;    // FIREWORKS FOR A WEDDING: theirs ended under fireworks, and they remember
        public Pawn coupleA, coupleB;   // THE COUPLE: the pair whose wedding went well
        public bool coupleChildMet;     // THE FIRST CHILD: the couple's child has been to the bar
        public int coupleDay = -1, coupleWed = -1, coupleCalled = -1;   // day of the year of the wedding; the day it was held and the day they were last sent for, by days passed
        public Pawn graduateTeacher;    // LINEAGE: who taught the graduate, and at which bar
        public string graduateHouse;
        public float graduateRep;       // the reputation that bar will start with
        public List<Pawn> graduated = new List<Pawn>();        // those who have been offered one already
        public List<string> shownFish = new List<string>();    // rare kinds of fish a crowd has already come to see in a show tank
        public List<Pawn> cardOf = new List<Pawn>();           // regulars with stamps on a loyalty card
        public List<int> cardStamps = new List<int>();         // and how many plates each has had
        public List<int> goldIds = new List<int>();            // gold-card regulars who have brought a friend of means (ids)
        public List<int> goldTicks = new List<int>();          // and when each last did
        public List<int> magnateIds = new List<int>();         // those friends: they count as magnates at the bar (ids)
        public string rivalName;        // the rival bar, once it has sent its first diner (Rival.Name)
        public float rivalStanding = 60f;
        public int rivalStyleShift;                 // THE RIVAL CHANGES ITS MENU: added to the name's own style
        public int rivalStyleLost;                  // standing it has lost to five-star plates of its style, since it last changed
        public int rivalOldStyle = -1, rivalOldUntil;   // the style it gave up, and until when the town remembers it here
        public int spyUntil;                        // SPYING ON THE RIVAL: until when the report is fresh
        public string spyBy, spyDish;               // the regular who ate there, and the dish the rival is pushing (defName)
        public int feudWon, feudLost;   // its diners shown the door, and its diners' reviews that landed
        public bool feudOver;
        public int feudEndTick;         // when the last feud was won (0: not yet noted)
        public int ownerDue;                        // A RIVAL COMES TO EAT: from when the last beaten rival's owner may come (0: not due)
        public string ownerOf;                      // the name of their bar
        public int rivalsPraised;                   // owners of beaten rivals who gave five stars here (each doubles their line's beauty)
        public List<string> seasonBills = new List<string>();   // SEASON FILTER ON BILLS (SeasonBills.cs): load ids of ticked bills
        public HashSet<Bill> seasonKnown, seasonOn;             // looked up this session (not saved)
        public List<string> finestBills = new List<string>();   // BEST OF THE TANK (SeasonBills.cs): load ids of bills ticked "finest fish first"
        public HashSet<Bill> finestKnown, finestOn;             // looked up this session (not saved)
        public List<int> bonusOnce = new List<int>();   // LOYAL TO THE HOUSE: cooks paid one bonus (thingIDNumber)
        public List<int> loyalCooks = new List<int>();  // cooks paid two: they turn offers down by themselves
        public bool loyalTold;                          // the rival has been laughed at once this feud
        public List<int> teaIds = new List<int>(), teaVisits = new List<int>();   // CEREMONY FOR REGULARS: visits counted, by the regular's id
        public List<int> teaHonoured = new List<int>();            // regulars who have been given the ceremony
        public List<string> cupsOut = new List<string>();           // A CUP LEFT OUT (BarCupLeftOut.cs, backlog 308): the names
        public List<int> cupsOutDay = new List<int>();              // and the day each was gone
        public List<string> goneUsual = new List<string>();         // THE EMPTY STOOL'S PLATE (BarStoolKept.cs, backlog 372): "name\tdish" of each cup set out
        public List<int> thornIds = new List<int>(), thornCuts = new List<int>();   // THE THORN-CUTTER'S CUP (BarThornCutter.cs, backlog 380): moon thorns cut, by id
        public int glovesFrom = -1, glovesGiven;                                       // THE THORN-CUTTER'S GLOVES (backlog 383): whose gloves hang by the syrup, and how many pairs were handed on
        public bool glovesHung;
        public List<string> gloveNames = new List<string>();                                // THE GLOVES ON THE WALL (backlog 386): who has worn the pair that is going round, in order
        public List<string> framedNames = new List<string>();                               // and the names burnt into the frame over the syrup, once a pair has gone up
        public bool glovesFramed;
        public List<string> framedNames2 = new List<string>();                              // THE SECOND FRAME (BarThornCutter.cs, backlog 389): the names on the second
        public bool glovesFramed2;
        public int framesLitNight = -1, thornToastYear = -1;                                // the night the cup between the frames was last lit, and the winter of the last toast
        public int knifeHolder = -1, knifeYear = -1, knifeHanded, toastRun;                 // THE THORN-CUTTER'S KNIFE (BarThornCutter.cs, backlog 392): who has it, by id, since when, hand-ons, the toasts running
        public string knifeName, toastName;
        public int knifeNotches, knifeHandles, knifeKept;      // THE KNIFE'S NOTCHES (BarThornCutter.cs, backlog 395): notches on the handle now, old handles framed, winters kept past the giving-up
        public Dictionary<string, int> notchesBy = new Dictionary<string, int>();      // THE BLADE OUTLIVES THEM ALL (BarThornCutter.cs, backlog 398): notches cut by each name, every handle
        public bool bladeHung; public int bladeYear = -1, bladeCups;                    // the old blade retired across the frames, the winter of its last cup, its cups poured
        public string luckName; public int luckUntil = -1;      // THE TWO KNIVES ON THE WALL (BarGrudgeJaw.cs, backlog 403): who cut their notches with one, and until when their cuts are clean
        public int whetKeeper = -1, honedUntil = -1, hones; public string whetName; public bool stoneHung;
        public string halfHeir, halfHeirOf;      // THE HALVES FOR THE GRANDCHILDREN (BarThornCutter.cs, backlog 407): the child given a dead keeper's half, and whose it was
        public string halfA, halfB; public int mendedYear = -1, mendedNight = -1, mendedCups;      // THE STONE'S TWO HALVES (BarThornCutter.cs, backlog 404): who has each half, the winter and night it was mended, cups cut on it      // THE WHETSTONE'S TURN (BarThornCutter.cs, backlog 401): who keeps the stone, by id, the honed knife's last tick, honings, the stone cracked and hung
        public int crateSaver, crateSavedDay = -1;                  // THE CRATE THAT DID NOT GO UP (BarCrateSaved.cs, backlog 362): who, by id (0 none), and the day
        public string crateSaverName;
        public List<int> redCupFactions = new List<int>(), redCupYears = new List<int>();   // THE CHILD'S RED CUP (BarRedCup.cs, backlog 310)
        public List<int> keptCards = new List<int>();                // THE CARD KEPT BACK (BarKeptCard.cs, backlog 320): by id
        public List<string> threeHouses = new List<string>();      // FAMILY TREE (SushiBar.cs): houses of three generations, as written on the scroll
        public List<string> namedSets = new List<string>();        // QUALITY ON THE TEA SET: legendary sets, as written on the scroll
        public List<string> beatenRivals = new List<string>();     // RIVALS ON THE SCROLL: each rival seen off, with the score
        public string sealName;                                     // SIGNED IN GOLD (FameScroll.cs): the name the scroll's seal is beside
        public int rivalsBeaten;        // feuds won: each new rival starts higher and hides its diners better
        public List<int> carryIds = new List<int>();               // TABS THAT CARRY: regulars whose tab was left running
        public List<int> noteIds = new List<int>();                // LAPSED REGULARS: those a cook has written to, until they next eat
        public List<string> toldPairs = new List<string>();        // THE TWO OF THEM TOGETHER: "told id:teller id", until the told one next eats
        public int settleTold = -1;                                // SETTLING UP DAY: the day it was last announced
        public List<int> slateIds = new List<int>(), slateTill = new List<int>();    // THE CLEAN SLATE DRINK (round 1627): stood a cup, by id, and until when
        public int interestDay;                                    // the day interest was last added to those
        public List<int> remIds = new List<int>(), remTicks = new List<int>();      // THE REMINDER: regulars sent a note, and when
        public List<int> waiveIds = new List<int>(), waiveTill = new List<int>(), waiveSay = new List<int>();
        // the card lists kept the same length (an old save has none of them)
        public void CardsTidy()
        {
            if (cardIds == null) cardIds = new List<int>();
            if (cardVisits == null) cardVisits = new List<int>();
            if (cardSpent == null) cardSpent = new List<int>();
            if (cardFirst == null) cardFirst = new List<int>();
            if (cardLast == null) cardLast = new List<int>();
            if (cardBest == null) cardBest = new List<float>();
            while (cardVisits.Count < cardIds.Count) cardVisits.Add(0);
            while (cardSpent.Count < cardIds.Count) cardSpent.Add(0);
            while (cardFirst.Count < cardIds.Count) cardFirst.Add(-1);
            while (cardLast.Count < cardIds.Count) cardLast.Add(-1);
            while (cardBest.Count < cardIds.Count) cardBest.Add(0f);
        }

        public List<int> cardIds = new List<int>(), cardVisits = new List<int>(), cardSpent = new List<int>(), cardFirst = new List<int>(), cardLast = new List<int>();     // THE CARD IN THE HAND (backlog 64): by id, visits, silver spent, first and last plate noted
        public List<float> cardBest = new List<float>();                                                     // and the best stars given     // INTEREST WAIVED (backlog 60): let off, by id, until when; and who has yet to say so
        public int newsTaste = -1, newsDay = -1;                   // THE RUNNER'S NEWS (backlog 57): what the town is hungry for, and on which day
        public bool newsGossip; public int newsSold, newsJudged = -1; public string newsCook;   // THE RUNNER GETS IT WRONG (BarRunnerGossip.cs, backlog 316)
        public List<int> debtIds = new List<int>(), debtAmts = new List<int>();     // MAKING IT RIGHT: what was written off for each, by id
        public List<int> rightIds = new List<int>(), rightRuns = new List<int>();   // five-star visits running of those who pay in advance
        public List<int> houseFriends = new List<int>();                            // friends of the house, by id
        public List<Pawn> cashOnly = new List<Pawn>();  // regulars whose tab was written off: they pay in advance now
        public int writtenOff;          // silver written off on regulars' tabs, in all
        public Pawn guestCook;          // POACHING BACK: the rival's cook working a season here
        public int guestCookUntil;      // the tick they go home
        public bool poachedBack;        // done once a feud
        public bool stayAsked;          // ASKED TO STAY: the guest cook has been offered a place for good
        public bool stayRefused;        // and the offer was turned down: they go home with a kind word
        public int cooksKept;           // guest cooks who stayed
        public int vouchedPlates;       // THE LOYAL COOK VOUCHES: plates by a newer cook taught beside a loyal one
        public int guestStyle = -1;     // THE COOK'S OLD RECIPE: the rival's style the guest cook brought (-1: none)
        public string guestFrom;        // and the rival they brought it from
        public List<string> taughtCooks = new List<string>();   // colony cooks who learnt it beside them
        public List<int> taughtStyles = new List<int>();        // and which style each learnt
        public Pawn poached;            // the cook the rival has made an offer to, until it is answered or lapses
        public int poachUntil, poachPrice;
        public List<int> bottleLeft = new List<int>();         // NAME TAGS ON THE BOTTLES: pours left in each keeper's bottle
        public List<int> bottlePoured = new List<int>();       // DUSTY BOTTLE: the tick each kept bottle was last poured from
        public List<int> bottleWord = new List<int>();         // DUSTY BOTTLE: the tick its keeper was sent word (-1: not)
        public List<Pawn> bottleKeepers = new List<Pawn>();    // regulars with a bottle of sake kept behind the bar
        // A CARD FROM THE BAR (missed, missedDay, missedBar, cardDue, cardCalled): the regular whose birthday was last
        // missed, the day it was, the bar that missed it, and when they answer the card (-1: none sent).
        public Pawn missed;
        public int missedDay = -1, cardDue = -1;
        public Building_SushiBar missedBar;
        public bool cardCalled;
        public Pawn cardTipFor;         // WHAT THE CARD SAID: a fine card was answered; this regular tips half again on that visit
        public int cardSocial = -1;     // the Social of the host who wrote the card that is out (-1: no card out)
        public Pawn belated;            // BELATED CANDLE: the regular who came back after a card, owed a candle
        public Building_SushiBar belatedBar;
        public int belatedDay = -1;
        public bool belatedLit;
        public Pawn birthday;           // the regular whose birthday it is today, until they have eaten or the day is over
        public Building_SushiBar birthdayBar;   // the bar they booked
        public int birthdayDay = -1;    // the day of the year last looked at for birthdays
        public bool birthdayCalled;     // their party has been sent for
        public List<Pawn> giftOwed = new List<Pawn>();         // regulars given their usual on their birthday: a gift next time
        public List<Pawn> thanksOwed = new List<Pawn>();       // THANKED NEXT VISIT: regulars whose next bottle was bought for them,
        public List<Pawn> thanksTo = new List<Pawn>();         // and who bought it (the two lists kept the same length)
        public int thanksGiven;                                // for the ledger
        public int birthdaysKept, birthdaysMissed, giftsLeft;  // for the ledger
        public List<Pawn> namers = new List<Pawn>();           // cooks who have made a dish that was given a name
        public List<int> namerCount = new List<int>();         // and how many each has made

        // One more named dish for this cook; the answer is how many that makes.
        public int Named(Pawn cook)
        {
            if (cook == null) return 0;
            if (namers == null) namers = new List<Pawn>();
            if (namerCount == null) namerCount = new List<int>();
            for (int i = namers.Count - 1; i >= 0; i--)
                if (namers[i] == null || i >= namerCount.Count) { namers.RemoveAt(i); if (i < namerCount.Count) namerCount.RemoveAt(i); }
            while (namerCount.Count > namers.Count) namerCount.RemoveAt(namerCount.Count - 1);
            int at = namers.IndexOf(cook);
            if (at < 0) { namers.Add(cook); namerCount.Add(1); return 1; }
            namerCount[at]++;
            return namerCount[at];
        }

        // WHO ATE IT (famedNote, FameNote, NoteOf; BarProgress.ScrollNear). Beside each name the scroll keeps who cooked
        // the dish, who ate it and the stars they gave, written when it is first served. And a diner seated within six
        // cells of a scroll with ten names or more starts half a star up: they can see what company they are in.
        public bool FameNote(string name, string note)
        {
            if (name.NullOrEmpty() || famed == null || famedNote == null) return false;
            int at = famed.LastIndexOf(name);
            if (at < 0 || at >= famedNote.Count || !famedNote[at].NullOrEmpty()) return false;
            famedNote[at] = note ?? "";
            return true;
        }

        // THE SECOND PLATE SIGNS (LateSign, from Building_SushiBar.Finished): a name on the scroll whose first plate was
        // eaten by an ordinary diner may still be signed by the critic or a magnate who later eats a plate of it for five
        // stars. The note gains ", signed by X, the critic (or a magnate), on a later plate", worth the same as any
        // signature (and the gold, and the seal, if it is the first). Once signed, a name is not signed again.
        public bool LateSign(string name, string signer)
        {
            if (name.NullOrEmpty() || famed == null || famedNote == null) return false;
            int at = famed.LastIndexOf(name);
            if (at < 0 || at >= famedNote.Count || famedNote[at].NullOrEmpty() || famedNote[at].Contains(SignedMark)) return false;
            famedNote[at] = famedNote[at] + SignedMark + signer + ", on a later plate";
            return true;
        }

        // THE DINER SIGNS TOO: how many names on the scroll carry a signature (the note says "signed by").
        public const string SignedMark = ", signed by ";
        public const string GoldMark = ", the bar's first diner";      // THE FIRST DINER RETURNS: such a note is written in gold
        public int FameSigned()
        {
            if (famedNote == null) return 0;
            int n = 0;
            for (int i = 0; i < famedNote.Count; i++) if (famedNote[i] != null && famedNote[i].Contains(SignedMark)) n++;
            return n;
        }

        public string NoteOf(int at)
        {
            return famedNote == null || at < 0 || at >= famedNote.Count || famedNote[at].NullOrEmpty() ? null : famedNote[at];
        }

        // LOST DISHES (lost, lostNote, lostCount; Lost). A dish fine enough to be given a name, that then rots on a
        // shelf or is eaten at home by one of the colony's own (CompDish tells), was never served. Its name is written
        // on the scroll all the same, in grey, with how it went. Every third one costs each of the colony's bars two
        // points of standing: people hear what the kitchen does with its best work. A name that had already been
        // served (another plate of the same stack) is not lost, and a name is only lost once.
        public List<string> lost = new List<string>();
        public List<string> lostNote = new List<string>();
        public int lostCount;

        public void Lost(string name, string how)
        {
            if (name.NullOrEmpty()) return;
            if (lost == null) lost = new List<string>();
            if (lostNote == null) lostNote = new List<string>();
            while (lostNote.Count < lost.Count) lostNote.Add("");
            if (lost.Contains(name) || (famed != null && famed.Contains(name))) return;
            lost.Add(name);
            lostNote.Add(how ?? "");
            while (lost.Count > 12) { lost.RemoveAt(0); lostNote.RemoveAt(0); }
            lostCount++;
            bool cost = lostCount % 3 == 0;
            int bars = 0;
            if (cost)
            {
                List<Map> maps = Find.Maps;
                for (int i = 0; i < maps.Count; i++)
                {
                    if (!maps[i].IsPlayerHome) continue;
                    foreach (Building_SushiBar bar in maps[i].listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                    {
                        if (bar == null || !bar.Spawned) continue;
                        bar.reputation = Mathf.Max(0f, bar.reputation - 2f);
                        bars++;
                    }
                }
            }
            Messages.Message("\"" + name + "\" was never served: " + how + ". It is on the scroll in grey." + (cost && bars > 0 ? " That is " + lostCount + " named dishes lost, and word has got round: the colony's bars lose 2 reputation." : ""), cost && bars > 0 ? MessageTypeDefOf.NegativeEvent : MessageTypeDefOf.NeutralEvent, false);
        }

        // FIRST OF THE SEASON (firstOf, FirstOfSeason). When a fish comes into its season, the first dish of it any of
        // the colony's bars serves is news: that diner tips triple and the bar gains a point of reputation (in the
        // bar's Finished). Once a season for each kind of fish; the last two hundred are remembered, as year:season:fish.
        public List<string> firstOf = new List<string>();

        public bool FirstOfSeason(Map map, ThingDef fish)
        {
            if (map == null || fish == null) return false;
            int season = BarProgress.SeasonIndex(map);
            if (season < 0 || FishTiers.InSeason(fish, season) <= 0) return false;
            if (firstOf == null) firstOf = new List<string>();
            string key = GenLocalDate.Year(map) + ":" + season + ":" + fish.defName;
            if (firstOf.Contains(key)) return false;
            firstOf.Add(key);
            while (firstOf.Count > 200) firstOf.RemoveAt(0);
            return true;
        }

        // ALL THE FIRSTS (backlog 27, cloud bar round, 13 Dec; allFirsts, saved). When the first plate of the last fish of a
        // season still waiting for one is served (every fish at its best that season has had its first), that is a feat:
        // a letter, a point of reputation at every bar on the colony's maps, and a line on the fame scroll, "Every first
        // of the summer, year 5503", each worth AllFirstsBeauty to the scroll. Once a season. From the bar's Finished.
        public const int AllFirstsBeauty = 2;
        public List<string> allFirsts = new List<string>();
        static readonly string[] SeasonNames = { "spring", "summer", "autumn", "winter" };
        public void CheckAllFirsts(Map map, Building_SushiBar at)
        {
            if (map == null) return;
            int season = BarProgress.SeasonIndex(map);
            if (season < 0) return;
            List<ThingDef> kinds = FishTiers.AllFish;
            int count = 0;
            for (int i = 0; i < kinds.Count; i++)
            {
                if (kinds[i] == null || FishTiers.InSeason(kinds[i], season) <= 0) continue;
                if (FirstPending(map, kinds[i])) return;
                count++;
            }
            if (count < 2) return;
            if (allFirsts == null) allFirsts = new List<string>();
            string line = "Every first of the " + SeasonNames[season] + ", year " + GenLocalDate.Year(map) + " (" + count + " fish)";
            if (allFirsts.Contains(line)) return;
            allFirsts.Add(line);
            int bars = 0;
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                if (!maps[i].IsPlayerHome) continue;
                foreach (Building_SushiBar b in maps[i].listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                {
                    if (b == null || !b.Spawned) continue;
                    b.reputation = Mathf.Min(100f, b.reputation + 1f);
                    bars++;
                }
            }
            Find.LetterStack.ReceiveLetter("Every first of the " + SeasonNames[season],
                "With that plate" + (at != null ? " at " + at.Label : "") + ", every one of the " + count + " fish at its best this " + SeasonNames[season] + " has had its first plate served at the colony's bars, before the season turned.\n\n"
                + "It is the kind of thing people in the trade keep count of. Each bar's name rises a point" + (bars > 1 ? " (" + bars + " bars)" : "") + ", and the season is written on the fame scroll.",
                LetterDefOf.PositiveEvent, at != null ? new LookTargets(at) : LookTargets.Invalid);
        }

        // THE FIRST IS SAVED (backlog 28, cloud bar round, 13 Dec; keptFirst, saved as year:season:fish). A fish whose first of
        // the season is still to be served can be marked "keep for the first plate" (a button on any stack of it): while
        // its first is pending, no bill takes it but one of the bars' own dishes (SeasonBills), so the triple tip does not
        // go into somebody's lunch. Once the first is served the mark lapses by itself.
        // THE FESTIVAL YEAR (backlog 38, cloud bar round, 13 Dec; festYear, festMask, festivalYears, saved). Fireworks at all
        // four festivals of one year (spring thaw, midsummer, harvest, midwinter), at any of the colony's bars, is a feat:
        // at the fourth, a letter, the bar that set off the fourth's name rises by FestivalYearFame, and the year goes on
        // the fame scroll ("The festival year 5503: fireworks at all four"), each worth FestivalYearBeauty. From the bar's
        // Festival, where the fireworks are won.
        public const float FestivalYearFame = 5f;
        public const int FestivalYearBeauty = 3;
        public int festYear = -1, festMask;
        public List<string> festivalYears = new List<string>();
        public void FestivalFireworks(Map map, int kind, Building_SushiBar at)
        {
            if (map == null || kind < 0 || kind > 3) return;
            int year = GenLocalDate.Year(map);
            if (festYear != year) { festYear = year; festMask = 0; }
            festMask |= 1 << kind;
            if (festMask != 15) return;
            if (festivalYears == null) festivalYears = new List<string>();
            string line = "The festival year " + year + ": fireworks at all four";
            if (festivalYears.Contains(line)) return;
            festivalYears.Add(line);
            if (at != null) at.reputation = Mathf.Min(100f, at.reputation + FestivalYearFame);
            Find.LetterStack.ReceiveLetter("The festival year",
                "Fireworks at the spring thaw, at midsummer, at the harvest and now at midwinter: every festival of the year has been kept with fireworks over the colony's bars.\n\n"
                + "People along the shore have started to reckon the year by them. " + (at != null ? at.Label + "'s name rises by five, " : "") + "and the year is written on the fame scroll.",
                LetterDefOf.PositiveEvent, at != null ? new LookTargets(at) : LookTargets.Invalid);
        }

        // THE CHILDREN'S FIREWORKS (backlog 33, cloud bar round, 13 Dec). A child of the colony who watches the fireworks
        // (Building_SushiBar.WatchFireworks) takes the stronger memory OS_WatchedFireworksChild (+6, four days) and is noted
        // here; the next day they talk of nothing else, and each grows a little: KidsGrowth growth points (Biotech's growth
        // tracker, found by name, so nothing happens without it) and a message. Saved.
        public const float KidsGrowth = 3f;
        public List<int> fireworkKids = new List<int>();
        public int fireworkKidsDay = -1;
        public void KidSaw(Pawn p)
        {
            if (p == null) return;
            if (fireworkKids == null) fireworkKids = new List<int>();
            int day = Find.TickManager.TicksGame / 60000;
            if (fireworkKidsDay != day) { fireworkKids.Clear(); fireworkKidsDay = day; }
            if (!fireworkKids.Contains(p.thingIDNumber)) fireworkKids.Add(p.thingIDNumber);
        }
        static System.Reflection.FieldInfo growthField;
        void KidsTalk(int day)
        {
            if (fireworkKids == null || fireworkKids.Count == 0 || fireworkKidsDay < 0 || day <= fireworkKidsDay) return;
            List<int> ids = new List<int>(fireworkKids);
            fireworkKids.Clear(); fireworkKidsDay = -1;
            if (growthField == null) growthField = HarmonyLib.AccessTools.Field(typeof(Pawn_AgeTracker), "growthPoints");
            var names = new List<string>();
            foreach (Pawn p in PawnsFinder.AllMaps_FreeColonistsSpawned)
            {
                if (p == null || !ids.Contains(p.thingIDNumber) || p.Dead || p.ageTracker == null || p.DevelopmentalStage != DevelopmentalStage.Child) continue;
                if (growthField != null && growthField.FieldType == typeof(float))
                    growthField.SetValue(p.ageTracker, (float)growthField.GetValue(p.ageTracker) + KidsGrowth);
                names.Add(p.LabelShort);
            }
            if (names.Count == 0) return;
            Messages.Message(GenText.ToCommaList(names, true) + (names.Count == 1 ? " has" : " have") + " talked of nothing but the fireworks all day: how high they went, which was the best, the bang. " + (names.Count == 1 ? "It has done them good." : "It has done them all good."), new LookTargets(PawnsFinder.AllMaps_FreeColonistsSpawned.Find(delegate(Pawn x) { return x.LabelShort == names[0]; })), MessageTypeDefOf.PositiveEvent, false);
        }

        public List<string> keptFirst = new List<string>();
        public List<string> usualSince = new List<string>();      // KEPT FOR NEXT YEAR: "pawnId:year" the usual was last set
        public List<string> keptYear = new List<string>();        // and "pawnId:year" the date was kept
        public bool KeptFirst(Map map, ThingDef fish)
        {
            if (keptFirst == null || keptFirst.Count == 0 || !FirstPending(map, fish)) return false;
            return keptFirst.Contains(GenLocalDate.Year(map) + ":" + BarProgress.SeasonIndex(map) + ":" + fish.defName);
        }
        public void SetKeptFirst(Map map, ThingDef fish, bool on)
        {
            if (map == null || fish == null) return;
            if (keptFirst == null) keptFirst = new List<string>();
            string key = GenLocalDate.Year(map) + ":" + BarProgress.SeasonIndex(map) + ":" + fish.defName;
            if (on) { if (!keptFirst.Contains(key)) keptFirst.Add(key); while (keptFirst.Count > 60) keptFirst.RemoveAt(0); }
            else keptFirst.Remove(key);
        }

        // FIRSTS ON THE BOARD (CatchBoard.cs, Lines): is this fish's first of the season still to be served?
        public bool FirstPending(Map map, ThingDef fish)
        {
            if (map == null || fish == null) return false;
            int season = BarProgress.SeasonIndex(map);
            if (season < 0 || FishTiers.InSeason(fish, season) <= 0) return false;
            return firstOf == null || !firstOf.Contains(GenLocalDate.Year(map) + ":" + season + ":" + fish.defName);
        }

        // True the first time a name is served (of the last thirty).
        public bool Fame(string name)
        {
            if (name.NullOrEmpty()) return false;
            if (famed == null) famed = new List<string>();
            if (famedNote == null) famedNote = new List<string>();
            while (famedNote.Count < famed.Count) famedNote.Add("");
            while (famedNote.Count > famed.Count) famedNote.RemoveAt(famedNote.Count - 1);
            if (famed.Contains(name)) return false;
            famed.Add(name);
            famedNote.Add("");
            while (famed.Count > 30) { famed.RemoveAt(0); famedNote.RemoveAt(0); }
            return true;
        }

        // RIVAL COOKS (cooksDay, CookScore, CooksLine, RivalCooks). Where two colonists on a map have each made a dish
        // fine enough to be given a name, they keep score by those dishes. Once a day the two with the most are looked
        // at: the one ahead is proud of it (the thought OS_CookAhead), and the one behind is driven (the hediff
        // OS_CookDrive: they cook a tenth faster) until they draw level. Level, nobody gets either. Both last a little
        // over a day and are given again each morning while the score stands. The catch board chalks up the score.
        public int cooksDay = -1;

        // The two colonists on this map with the most named dishes, the leader first; false if there are not two.
        public bool CookScore(Map map, out Pawn first, out int firstN, out Pawn second, out int secondN)
        {
            first = null; second = null; firstN = 0; secondN = 0;
            if (map == null || namers == null || namerCount == null) return false;
            for (int i = 0; i < namers.Count && i < namerCount.Count; i++)
            {
                Pawn p = namers[i];
                if (p == null || p.Dead || !p.Spawned || p.Map != map || !p.IsFreeColonist) continue;
                int n = namerCount[i];
                if (n > firstN) { second = first; secondN = firstN; first = p; firstN = n; }
                else if (n > secondN) { second = p; secondN = n; }
            }
            return first != null && second != null;
        }

        // For the catch board; null where there is no score to keep.
        public string CooksLine(Map map)
        {
            Pawn a, b; int an, bn;
            if (!CookScore(map, out a, out an, out b, out bn)) return null;
            if (an == bn) return "The cooks' score in named dishes: " + a.LabelShort + " " + an + ", " + b.LabelShort + " " + bn + ". Level: neither gives way.";
            if (Truce(a, b)) return "The cooks' score in named dishes: " + a.LabelShort + " " + an + ", " + b.LabelShort + " " + bn + ". But they are talking in the kitchen, not keeping score, for " + ((truceUntil - Find.TickManager.TicksGame) / (float)GenDate.TicksPerDay).ToString("0") + " days more.";      // KITCHEN TALK
            return "The cooks' score in named dishes: " + a.LabelShort + " " + an + ", " + b.LabelShort + " " + bn + ". " + a.LabelShort + " is proud to be ahead; " + b.LabelShort + " is driven, and cooks a tenth faster.";
        }

        void RivalCooks()
        {
            ThoughtDef pride = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CookAhead");
            HediffDef drive = DefDatabase<HediffDef>.GetNamedSilentFail("OS_CookDrive");
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                if (!maps[i].IsPlayerHome) continue;
                Pawn a, b; int an, bn;
                if (!CookScore(maps[i], out a, out an, out b, out bn) || an == bn) continue;
                if (Truce(a, b)) continue;      // KITCHEN TALK: no pride, no drive
                if (pride != null && a.needs != null && a.needs.mood != null) a.needs.mood.thoughts.memories.TryGainMemory(pride);
                if (drive != null && b.health != null)
                {
                    Hediff old = b.health.hediffSet.GetFirstHediffOfDef(drive);
                    if (old != null) b.health.RemoveHediff(old);
                    b.health.AddHediff(drive);
                }
            }
        }

        // TAUGHT BY THE RIVAL (teachDay; Teach, from the tick; OS_ShownATrick). The two rival cooks are not enemies.
        // When the one ahead and the one behind are both at a loose end (idle, wandering or at leisure; awake, not
        // drafted) in the same room as a cooking stove or counter, one look in four the leader shows the other a
        // trick: a good piece of Cooking experience for the one behind, and each thinks better of the other for
        // ten days. Once a day at most, a map.
        public int teachDay = -1;

        // THE TRICK SHOWS (trickTo, trickFrom; set in Teach; TrickFor and TrickShown from Building_SushiBar.Finished's
        // scroll note; OS_TrickOnTheScroll). The cook who was shown a trick carries it into their next named dish to be
        // written on the scroll of names: its line reads "cooked by X after a trick of Y's". The teacher has a small share
        // of its praise: a good memory, a little Cooking learned from seeing it work, and a note over them. Then the trick
        // is spent; a new one shown before it is used replaces it. Saved.
        public string trickTo, trickFrom;

        // KITCHEN TALK (trickPair, trickCount, truceA, truceB, truceUntil; counted in Teach; Truce, in RivalCooks;
        // KitchenTalk from Dishes' cooking postfix in Cooking.cs). Two rival cooks who have shared three tricks (the
        // same two, whichever showed which) stop being rivals for a quadrum: the one ahead is not proud and the one
        // behind is not driven (the drive they had is taken off), and a dish either of them cooks while the other is in
        // the same room comes out a step finer one time in five, with a note ("kitchen talk"). The count starts again
        // after. Saved.
        public string trickPair, truceA, truceB;
        public int trickCount, truceUntil = -1;
        static string PairKey(Pawn a, Pawn b)
        {
            string x = a.LabelShort, y = b.LabelShort;
            return string.CompareOrdinal(x, y) < 0 ? x + "|" + y : y + "|" + x;
        }
        public bool Truce(Pawn a, Pawn b)
        {
            if (a == null || b == null || truceUntil < Find.TickManager.TicksGame) return false;
            string x = a.LabelShort, y = b.LabelShort;
            return (x == truceA && y == truceB) || (x == truceB && y == truceA);
        }
        void SharedTrick(Pawn a, Pawn b)
        {
            string key = PairKey(a, b);
            if (key != trickPair) { trickPair = key; trickCount = 0; }
            trickCount++;
            if (trickCount < 3 || Truce(a, b)) return;
            trickCount = 0;
            truceA = a.LabelShort; truceB = b.LabelShort;
            truceUntil = Find.TickManager.TicksGame + 15 * GenDate.TicksPerDay;
            HediffDef drive = DefDatabase<HediffDef>.GetNamedSilentFail("OS_CookDrive");
            Pawn[] both = { a, b };
            for (int i = 0; i < both.Length; i++)
            {
                Hediff h = drive == null || both[i].health == null ? null : both[i].health.hediffSet.GetFirstHediffOfDef(drive);
                if (h != null) both[i].health.RemoveHediff(h);
            }
            Find.LetterStack.ReceiveLetter("Kitchen talk", a.LabelShort + " and " + b.LabelShort + " have shown each other three tricks now, and somewhere in it they stopped keeping score. For a quadrum they are not rivals: neither is proud nor driven, and when both are in the kitchen, the talk over the stove now and then lifts a dish a step.", LetterDefOf.PositiveEvent, new LookTargets(new List<Pawn> { a, b }));
        }

        // KITCHEN TALK: a dish just cooked, by one of the two, with the other in the room.
        public static void KitchenTalk(Thing dish, Pawn cook)
        {
            BarWorld w = Get;
            if (w == null || dish == null || cook == null || !cook.Spawned || w.truceUntil < Find.TickManager.TicksGame) return;
            string other = cook.LabelShort == w.truceA ? w.truceB : cook.LabelShort == w.truceB ? w.truceA : null;
            if (other == null) return;
            Room room = cook.GetRoom();
            if (room == null) return;
            Pawn mate = null;
            foreach (Pawn c in cook.Map.mapPawns.FreeColonistsSpawned) if (c.LabelShort == other) { mate = c; break; }
            if (mate == null || mate.GetRoom() != room || !Rand.Chance(0.2f)) return;
            CompQuality cq = dish.TryGetComp<CompQuality>();
            if (cq == null || cq.Quality >= QualityCategory.Legendary) return;
            cq.SetQuality(cq.Quality + 1, ArtGenerationContext.Colony);
            MoteMaker.ThrowText(cook.DrawPos, cook.Map, "Kitchen talk: a step finer", new Color(0.85f, 1f, 0.85f), 4f);
        }
        public string TrickFor(string cook)
        {
            return !cook.NullOrEmpty() && cook == trickTo && !trickFrom.NullOrEmpty() ? " after a trick of " + trickFrom + "'s" : "";
        }
        public void TrickShown(string dish, Map map)
        {
            string teacher = trickFrom, pupil = trickTo;
            trickTo = null; trickFrom = null;
            Pawn t = null;
            if (map != null) foreach (Pawn c in map.mapPawns.FreeColonistsSpawned) if (c.LabelShort == teacher) { t = c; break; }
            if (t != null)
            {
                ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_TrickOnTheScroll");
                if (th != null && t.needs != null && t.needs.mood != null) t.needs.mood.thoughts.memories.TryGainMemory(th);
                if (t.skills != null) t.skills.Learn(SkillDefOf.Cooking, 400f, false, false);
                MoteMaker.ThrowText(t.DrawPos, map, "My trick, on the scroll", new Color(1f, 0.95f, 0.7f), 4f);
            }
            Messages.Message("\"" + dish + "\" is on the scroll of names, cooked by " + pupil + " after a trick of " + teacher + "'s. " + teacher + " has a share of the praise.", t != null ? new LookTargets(t) : LookTargets.Invalid, MessageTypeDefOf.PositiveEvent, false);
        }

        static bool AtLooseEnd(Pawn p)
        {
            if (p == null || !p.Spawned || p.Downed || p.Drafted || p.InMentalState || !p.Awake()) return false;
            Verse.AI.Job j = p.CurJob;
            return j == null || j.def == JobDefOf.Wait_Wander || j.def == JobDefOf.GotoWander || j.def.joyKind != null || (p.mindState != null && p.mindState.IsIdle);
        }

        void Teach(int day)
        {
            if (teachDay == day) return;
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                if (!maps[i].IsPlayerHome) continue;
                Pawn a, b; int an, bn;
                if (!CookScore(maps[i], out a, out an, out b, out bn) || an == bn) continue;
                if (!AtLooseEnd(a) || !AtLooseEnd(b)) continue;
                Room room = a.GetRoom();
                if (room == null || room.PsychologicallyOutdoors || b.GetRoom() != room) continue;
                bool kitchen = false;
                List<Thing> inRoom = room.ContainedAndAdjacentThings;
                for (int k = 0; k < inRoom.Count && !kitchen; k++)
                {
                    Building_WorkTable t = inRoom[k] as Building_WorkTable;
                    if (t == null || t.def.AllRecipes == null) continue;
                    List<RecipeDef> rs = t.def.AllRecipes;
                    for (int r = 0; r < rs.Count; r++) if (rs[r].workSkill == SkillDefOf.Cooking) { kitchen = true; break; }
                }
                if (!kitchen || !Rand.Chance(0.25f)) continue;
                teachDay = day;
                trickTo = b.LabelShort; trickFrom = a.LabelShort;      // THE TRICK SHOWS
                try { SharedTrick(a, b); }       // KITCHEN TALK
                catch (Exception e) { Log.ErrorOnce("[Open Seas] kitchen talk, the truce: " + e, 81223919); }
                if (b.skills != null) b.skills.Learn(SkillDefOf.Cooking, 1500f, false, false);
                ThoughtDef shown = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_ShownATrick");
                if (shown != null)
                {
                    if (a.needs != null && a.needs.mood != null) a.needs.mood.thoughts.memories.TryGainMemory(shown, b);
                    if (b.needs != null && b.needs.mood != null) b.needs.mood.thoughts.memories.TryGainMemory(shown, a);
                }
                MoteMaker.ThrowText(a.DrawPos, a.Map, "Look, like this", new Color(1f, 0.95f, 0.7f), 4f);
                MoteMaker.ThrowText(b.DrawPos, b.Map, "Cooking: shown a trick", new Color(0.8f, 1f, 0.8f), 4f);
                Messages.Message(a.LabelShort + ", ahead at the board, has shown " + b.LabelShort + " a trick in the kitchen. " + b.LabelShort + " has learned from it, and they think the better of each other.", new LookTargets(b), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // THE COOK-OFF (offA, offB, offStarsA, offStarsB, offPlatesA, offPlatesB, offUntil, offQuadrum; CallCookOff from
        // the catch board, CookOffVote from Building_SushiBar.Finished, CookOffEnd; CookOffLine). Once a quadrum,
        // where two rival cooks keep score, the catch board can call a cook-off between them. For two days the
        // first three plates of the fish of the day by each of them that are eaten at a bar are votes: the
        // diner's stars go on that cook's side. When both have had three judged, or the two days are up, the
        // higher total wins: the winner is glad of it for ten days and learns from it, the loser is stung and
        // driven (OS_CookOffWon, OS_CookOffLost, OS_CookDrive). A draw honours both. The board shows the running
        // score.
        public Building_TrophyLadle ladle;          // THE TROPHY LADLE: the one ladle, wherever it is
        public Pawn offA, offB;
        public float offStarsA, offStarsB;
        public int offPlatesA, offPlatesB, offUntil = -1, offQuadrum = -1;
        public const int OffPlates = 3;

        public bool CookOffOn { get { return offUntil >= 0 && offA != null && offB != null; } }

        // COOK-OFF CROWD (SushiBar.cs): which of the two cooked it, by name, while one is being judged; null if neither.
        public Pawn InCookOff(string cook)
        {
            if (!CookOffOn || cook.NullOrEmpty()) return null;
            if (offA.LabelShort == cook) return offA;
            if (offB.LabelShort == cook) return offB;
            return null;
        }

        // Why a cook-off cannot be called here now; null if it can.
        public string CookOffBlocked(Map map)
        {
            if (CookOffOn) return "A cook-off is already being judged.";
            if (offQuadrum == GenDate.DaysPassed / 15) return "There has been a cook-off this quadrum.";
            Pawn a, b; int an, bn;
            if (!CookScore(map, out a, out an, out b, out bn)) return "It takes two cooks here who have each made a named dish.";
            if (BarProgress.FishOfDay == null) return "There is no fish of the day to cook.";
            return null;
        }

        public void CallCookOff(Map map)
        {
            if (CookOffBlocked(map) != null) return;
            Pawn a, b; int an, bn;
            CookScore(map, out a, out an, out b, out bn);
            offA = a; offB = b;
            offStarsA = offStarsB = 0f; offPlatesA = offPlatesB = 0;
            offUntil = Find.TickManager.TicksGame + 120000;
            offQuadrum = GenDate.DaysPassed / 15;
            Find.LetterStack.ReceiveLetter("Cook-off: " + a.LabelShort + " against " + b.LabelShort,
                "A cook-off has been called between " + a.LabelShort + " and " + b.LabelShort + ".\n\nFor two days, the first " + OffPlates + " plates made of the fish of the day (" + BarProgress.FishOfDay.label + " today) by each of them and eaten at a sushi bar are judged: the diner's stars are that cook's score. Have each of them cook, and see the plates reach a bar.\n\nThe catch board keeps the score.",
                LetterDefOf.PositiveEvent, new LookTargets(new List<Pawn> { a, b }));
        }

        // A plate of the fish of the day has been eaten at a bar: it is a vote if one of the two cooked it.
        public void CookOffVote(string cook, float stars, Thing bar)
        {
            if (!CookOffOn || cook.NullOrEmpty()) return;
            if (offA.LabelShort == cook && offPlatesA < OffPlates) { offPlatesA++; offStarsA += stars; }
            else if (offB.LabelShort == cook && offPlatesB < OffPlates) { offPlatesB++; offStarsB += stars; }
            else return;
            if (bar != null && bar.Spawned) MoteMaker.ThrowText(bar.DrawPos, bar.Map, "Cook-off: " + offA.LabelShort + " " + offStarsA.ToString("0.#") + ", " + offB.LabelShort + " " + offStarsB.ToString("0.#"), new Color(1f, 0.9f, 0.6f), 5f);
            if (offPlatesA >= OffPlates && offPlatesB >= OffPlates) CookOffEnd();
        }

        void CookOffEnd()
        {
            Pawn a = offA, b = offB;
            float sa = offStarsA, sb = offStarsB;
            int pa = offPlatesA, pb = offPlatesB;
            offA = null; offB = null; offUntil = -1;
            if (a == null || b == null) return;
            string score = a.LabelShort + " " + sa.ToString("0.#") + " stars over " + pa + (pa == 1 ? " plate" : " plates") + ", " + b.LabelShort + " " + sb.ToString("0.#") + " over " + pb;
            ThoughtDef won = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CookOffWon");
            ThoughtDef lost = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CookOffLost");
            if (pa + pb == 0)
            {
                Find.LetterStack.ReceiveLetter("The cook-off came to nothing", "Two days have gone by and no plate of the fish of the day by " + a.LabelShort + " or " + b.LabelShort + " was eaten at a bar. The cook-off is off.", LetterDefOf.NeutralEvent, new LookTargets(new List<Pawn> { a, b }));
                return;
            }
            if (Mathf.Abs(sa - sb) < 0.01f)
            {
                if (won != null) { Gain(a, won); Gain(b, won); }
                Find.LetterStack.ReceiveLetter("The cook-off is a draw", "The cook-off is judged: " + score + ". A draw, and honour to both.", LetterDefOf.PositiveEvent, new LookTargets(new List<Pawn> { a, b }));
                return;
            }
            Pawn w = sa > sb ? a : b, l = sa > sb ? b : a;
            Gain(w, won); Gain(l, lost);
            if (w.skills != null) w.skills.Learn(SkillDefOf.Cooking, 2000f, false, false);
            HediffDef drive = DefDatabase<HediffDef>.GetNamedSilentFail("OS_CookDrive");
            if (drive != null && l.health != null && !l.Dead && l.health.hediffSet.GetFirstHediffOfDef(drive) == null) l.health.AddHediff(drive);
            Find.LetterStack.ReceiveLetter(w.LabelShort + " wins the cook-off", "The cook-off is judged: " + score + ".\n\n" + w.LabelShort + " has won it, and will be glad of that for some time. " + l.LabelShort + " is stung, and will cook the faster for it.", LetterDefOf.PositiveEvent, new LookTargets(w));
            try { GiveLadle(w, score); }       // THE TROPHY LADLE
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the trophy ladle: " + e, 81223918); }
        }

        // THE TROPHY LADLE: to the winner, new or changing hands.
        void GiveLadle(Pawn w, string score)
        {
            if (ladle != null && !ladle.Destroyed)
            {
                string had = ladle.holder;
                if (had == w.LabelShort) { ladle.score = score; ladle.defended++; Messages.Message(w.LabelShort + " keeps the trophy ladle, and the new score is engraved under the old.", new LookTargets(w), MessageTypeDefOf.PositiveEvent, false); return; }
                ladle.holder = w.LabelShort; ladle.score = score; ladle.changed++; ladle.defended = 0;
                Thing at = ladle.SpawnedParentOrMe;
                if (at != null && at.Spawned) MoteMaker.ThrowText(at.DrawPos, at.Map, "The ladle is " + w.LabelShort + "'s now", new Color(1f, 0.9f, 0.6f), 5f);
                Messages.Message("The trophy ladle changes hands: " + (had ?? "its holder") + " has lost it to " + w.LabelShort + ". The engraving is redone.", at != null && at.Spawned ? new LookTargets(at) : new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_TrophyLadle");
            if (def == null || w == null || !w.Spawned) return;
            Building_TrophyLadle made = ThingMaker.MakeThing(def) as Building_TrophyLadle;
            if (made == null) return;
            made.holder = w.LabelShort; made.score = score;
            made.SetFactionDirect(Faction.OfPlayer);
            Map map = w.Map;
            Building_SushiBar near = null; float nd = 0f;
            foreach (Building_SushiBar b in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                float d = b.Position.DistanceToSquared(w.Position);
                if (near != null && d >= nd) continue;
                near = b; nd = d;
            }
            IntVec3 from = near != null ? near.Position : w.Position, cell = IntVec3.Invalid;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(from, 4.9f, false))
            {
                if (!c.InBounds(map) || (near != null && c == near.InteractionCell) || !c.Standable(map) || c.GetThingList(map).Count > 0) continue;
                cell = c; break;
            }
            Thing put = made;
            if (cell.IsValid) GenSpawn.Spawn(made, cell, map);
            else { put = MinifyUtility.MakeMinified(made); if (put == null || !GenPlace.TryPlaceThing(put, from, map, ThingPlaceMode.Near)) return; }
            ladle = made;
            MoteMaker.ThrowText(put.DrawPos, map, "The trophy ladle", new Color(1f, 0.9f, 0.6f), 5f);
            Messages.Message(w.LabelShort + " is given the trophy ladle, with the score engraved" + (near != null ? ", and it is hung by " + near.Label : "") + ". If the other cook wins the next cook-off, it changes hands.", new LookTargets(put), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Gain(Pawn p, ThoughtDef th)
        {
            if (p != null && th != null && !p.Dead && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
        }

        // For the catch board; null with no cook-off on.
        public string CookOffLine()
        {
            if (!CookOffOn) return null;
            int hours = Mathf.Max(0, (offUntil - Find.TickManager.TicksGame) / 2500);
            return "Cook-off (fish of the day, " + OffPlates + " plates each, " + hours + "h left): " + offA.LabelShort + " " + offStarsA.ToString("0.#") + " stars over " + offPlatesA + ", " + offB.LabelShort + " " + offStarsB.ToString("0.#") + " over " + offPlatesB + ".";
        }

        public BarWorld(Game game) { }

        // Each morning, if the colony keeps a bar, one kind of fish comes into fashion.
        public override void GameComponentTick()
        {
            int now = Find.TickManager.TicksGame;
            if (now % 1000 != 11) return;
            int day = now / 60000;
            try { PitFinCup.Waits(); }                          // THE CUP THAT WAITS (PitFinCup.cs, backlog 338)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cup that waits: " + e, 81241221); }
            try { if (offUntil >= 0 && (now > offUntil || offA == null || offB == null)) CookOffEnd(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] ending the cook-off: " + e, 81223586); }
            try { Teach(day); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] taught by the rival: " + e, 81223588); }
            try { Rival.GuestCookTick(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the rival's cook going home: " + e, 81223601); }
            try { Rival.PoachTick(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the rival's offer to the cook: " + e, 81223477); }
            if (day != cooksDay)
            {
                cooksDay = day;
                try { RivalCooks(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the rival cooks: " + e, 81223465); }
                try { Regulars.BadDebts(now); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the bad debts: " + e, 81223488); }
                try { Regulars.SettleNotice(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] settling up day: " + e, 81223628); }
                try { Regulars.Interest(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] interest on the tabs: " + e, 81223627); }
                try { KidsTalk(day); }                          // THE CHILDREN'S FIREWORKS
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the children talking of the fireworks: " + e, 81241037); }
            }
            if (day == fishDay) return;
            try
            {
                Building_SushiBar any = null;
                List<Map> maps = Find.Maps;
                for (int i = 0; i < maps.Count && any == null; i++)
                {
                    if (!maps[i].IsPlayerHome) continue;
                    foreach (Building_SushiBar b in maps[i].listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>()) { any = b; break; }
                }
                if (any == null) return;                       // no bar, no fashion; looked at again in a while
                fishDay = day;
                var fish = new List<ThingDef>();
                foreach (ThingDef d in FishTiers.AllFish) if (!FishTiers.IsSashimi(d) && d != fishOfDay) fish.Add(d);
                if (fish.Count == 0) { fishOfDay = null; return; }
                // more often a common fish than a rare one: it should be something a day's fishing can find
                fishOfDay = fish.RandomElementByWeight(delegate(ThingDef d) { int t = FishTiers.Of(d); return t <= FishTiers.Common ? 3f : t == FishTiers.Fine ? 2f : 1f; });
                if (outingFish != null)
                {
                    // STAFF OUTING: the staff's own catch is the fish of the day, and tips better still
                    fishOfDay = outingFish; outingFish = null; outingDay = day;
                    Messages.Message("The fish of the day is " + fishOfDay.label + ", which the bar's own staff caught on their day off. Diners tip double and a quarter for a dish made of it and think half a star better of the bar.", new LookTargets(any), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
                if (wholeFish != null)
                {
                    // WHOLE FISH, WHOLE TABLE: by popular demand
                    fishOfDay = wholeFish; wholeFish = null;
                    Messages.Message("The fish of the day is " + fishOfDay.label + ", by popular demand: every diner at the bar ate of it last night. Diners tip double for a dish made of it and think half a star better of the bar.", new LookTargets(any), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
                Messages.Message("The fish of the day is " + fishOfDay.label + ". Diners tip double for a dish made of it and think half a star better of the bar.", new LookTargets(any), MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] picking the fish of the day: " + e, 81223380); }
        }

        public static BarWorld Get { get { return Current.Game == null ? null : Current.Game.GetComponent<BarWorld>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref plates, "plates");
            Scribe_Defs.Look(ref fishOfDay, "fishOfDay");
            Scribe_Defs.Look(ref outingFish, "outingFish");
            Scribe_Values.Look(ref outingDay, "outingDay", -1);
            Scribe_Defs.Look(ref wholeFish, "wholeFish");
            Scribe_Values.Look(ref fishDay, "fishDay", -1);
            Scribe_Collections.Look(ref regulars, "regulars", LookMode.Reference);
            Scribe_Collections.Look(ref regularSeen, "regularSeen", LookMode.Value);
            Scribe_Collections.Look(ref regularUsual, "regularUsual", LookMode.Value);
            Scribe_Collections.Look(ref regularTab, "regularTab", LookMode.Value);
            Scribe_References.Look(ref critic, "critic");
            Scribe_Values.Look(ref nextCritic, "nextCritic");
            Scribe_Values.Look(ref plaques, "plaques");
            Scribe_References.Look(ref rival, "rival");
            Scribe_Values.Look(ref nextRival, "nextRival");
            Scribe_Collections.Look(ref famed, "famed", LookMode.Value);
            Scribe_Collections.Look(ref famedNote, "famedNote", LookMode.Value);
            Scribe_Collections.Look(ref lost, "lostDishes", LookMode.Value);
            Scribe_Collections.Look(ref firstOf, "firstOfSeason", LookMode.Value);
            Scribe_Collections.Look(ref allFirsts, "allFirsts", LookMode.Value);
            Scribe_Collections.Look(ref keptFirst, "keptFirst", LookMode.Value);
            Scribe_Collections.Look(ref fireworkKids, "fireworkKids", LookMode.Value);
            Scribe_Values.Look(ref festYear, "festYear", -1);
            Scribe_Values.Look(ref festMask, "festMask", 0);
            Scribe_Collections.Look(ref festivalYears, "festivalYears", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && festivalYears == null) festivalYears = new List<string>();
            Scribe_Values.Look(ref fireworkKidsDay, "fireworkKidsDay", -1);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && fireworkKids == null) fireworkKids = new List<int>();
            Scribe_Collections.Look(ref usualSince, "usualSince", LookMode.Value);
            Scribe_Collections.Look(ref keptYear, "keptYear", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && usualSince == null) usualSince = new List<string>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit && keptYear == null) keptYear = new List<string>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit && keptFirst == null) keptFirst = new List<string>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit && allFirsts == null) allFirsts = new List<string>();
            Scribe_Collections.Look(ref lostNote, "lostDishNotes", LookMode.Value);
            Scribe_Values.Look(ref lostCount, "lostDishCount");
            Scribe_Collections.Look(ref guestBook, "guestBook", LookMode.Value);
            Scribe_Values.Look(ref firstPage, "firstPage");
            Scribe_Collections.Look(ref ownIds, "ownIds", LookMode.Value);
            Scribe_Collections.Look(ref ownCounts, "ownCounts", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && (ownIds == null || ownCounts == null || ownIds.Count != ownCounts.Count)) { ownIds = new List<int>(); ownCounts = new List<int>(); }
            Scribe_Collections.Look(ref scrawls, "scrawls", LookMode.Value);
            Scribe_Deep.Look(ref madeLog, "madeLog");
            Scribe_Collections.Look(ref cellarMarks, "cellarMarks", LookMode.Value, LookMode.Value, ref cellarKeys, ref cellarVals);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && cellarMarks == null) cellarMarks = new Dictionary<string, int>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit && madeLog == null) madeLog = new DayLog();
            if (Scribe.mode == LoadSaveMode.PostLoadInit && scrawls == null) scrawls = new List<string>();
            Scribe_Collections.Look(ref shownFish, "shownFish", LookMode.Value);
            Scribe_References.Look(ref graduate, "graduate");
            Scribe_Values.Look(ref graduateRep, "graduateRep");
            Scribe_References.Look(ref graduateTeacher, "graduateTeacher");
            Scribe_Collections.Look(ref lifers, "lifers", LookMode.Reference);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) { if (lifers == null) lifers = new List<Pawn>(); lifers.RemoveAll(delegate(Pawn lp) { return lp == null; }); }
            Scribe_References.Look(ref coupleA, "coupleA");
            Scribe_Values.Look(ref coupleFireworks, "coupleFireworks");
            Scribe_References.Look(ref coupleB, "coupleB");
            Scribe_Values.Look(ref coupleDay, "coupleDay", -1);
            Scribe_Values.Look(ref coupleWed, "coupleWed", -1);
            Scribe_Values.Look(ref coupleCalled, "coupleCalled", -1);
            Scribe_Values.Look(ref coupleChildMet, "coupleChildMet");
            Scribe_Values.Look(ref graduateHouse, "graduateHouse");
            Scribe_Collections.Look(ref graduated, "graduated", LookMode.Reference);
            Scribe_Values.Look(ref bookLine, "bookLine");
            Scribe_Values.Look(ref bookStars, "bookStars");
            Scribe_Values.Look(ref bookDay, "bookDay", -1);
            Scribe_Collections.Look(ref namers, "namers", LookMode.Reference);
            Scribe_Values.Look(ref cooksDay, "cooksDay", -1);
            Scribe_References.Look(ref birthday, "birthday");
            Scribe_References.Look(ref missed, "missed");
            Scribe_References.Look(ref missedBar, "missedBar");
            Scribe_Values.Look(ref missedDay, "missedDay", -1);
            Scribe_Values.Look(ref cardDue, "cardDue", -1);
            Scribe_Values.Look(ref cardCalled, "cardCalled");
            Scribe_References.Look(ref cardTipFor, "osCardTipFor");
            Scribe_Values.Look(ref cardSocial, "osCardSocial", -1);
            Scribe_References.Look(ref belated, "osBelated");
            Scribe_References.Look(ref belatedBar, "osBelatedBar");
            Scribe_Values.Look(ref belatedDay, "osBelatedDay", -1);
            Scribe_Values.Look(ref belatedLit, "osBelatedLit");
            Scribe_Values.Look(ref rivalName, "rivalName");
            Scribe_Collections.Look(ref cardOf, "cardOf", LookMode.Reference);
            Scribe_Collections.Look(ref cardStamps, "cardStamps", LookMode.Value);
            Scribe_Collections.Look(ref goldIds, "goldIds", LookMode.Value);
            Scribe_Collections.Look(ref goldTicks, "goldTicks", LookMode.Value);
            Scribe_Collections.Look(ref magnateIds, "magnateIds", LookMode.Value);
            Scribe_References.Look(ref offA, "offA");
            Scribe_References.Look(ref offB, "offB");
            Scribe_Values.Look(ref offStarsA, "offStarsA");
            Scribe_Values.Look(ref offStarsB, "offStarsB");
            Scribe_References.Look(ref ladle, "osLadle");
            Scribe_Values.Look(ref offPlatesA, "offPlatesA");
            Scribe_Values.Look(ref offPlatesB, "offPlatesB");
            Scribe_Values.Look(ref offUntil, "offUntil", -1);
            Scribe_Values.Look(ref offQuadrum, "offQuadrum", -1);
            Scribe_Values.Look(ref teachDay, "teachDay", -1);
            Scribe_Values.Look(ref trickTo, "osTrickTo");
            Scribe_Values.Look(ref trickFrom, "osTrickFrom");
            Scribe_Values.Look(ref trickPair, "osTrickPair");
            Scribe_Values.Look(ref trickCount, "osTrickCount");
            Scribe_Values.Look(ref truceA, "osTruceA");
            Scribe_Values.Look(ref truceB, "osTruceB");
            Scribe_Values.Look(ref truceUntil, "osTruceUntil", -1);
            Scribe_Values.Look(ref rivalStanding, "rivalStanding", 60f);
            Scribe_Values.Look(ref rivalStyleShift, "osRivalStyleShift", 0);
            Scribe_Values.Look(ref rivalStyleLost, "osRivalStyleLost", 0);
            Scribe_Values.Look(ref rivalOldStyle, "osRivalOldStyle", -1);
            Scribe_Values.Look(ref rivalOldUntil, "osRivalOldUntil", 0);
            Scribe_Values.Look(ref spyUntil, "osSpyUntil", 0);
            Scribe_Values.Look(ref spyBy, "osSpyBy");
            Scribe_Values.Look(ref spyDish, "osSpyDish");
            Scribe_Values.Look(ref feudWon, "feudWon");
            Scribe_Values.Look(ref feudLost, "feudLost");
            Scribe_Values.Look(ref feudOver, "feudOver");
            Scribe_Values.Look(ref feudEndTick, "feudEndTick");
            Scribe_Values.Look(ref rivalsBeaten, "rivalsBeaten");
            Scribe_Collections.Look(ref seasonBills, "seasonBills", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && seasonBills == null) seasonBills = new List<string>();
            Scribe_Collections.Look(ref finestBills, "finestBills", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && finestBills == null) finestBills = new List<string>();
            Scribe_Collections.Look(ref bonusOnce, "bonusOnce", LookMode.Value);
            Scribe_Collections.Look(ref loyalCooks, "loyalCooks", LookMode.Value);
            Scribe_Values.Look(ref loyalTold, "loyalTold");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (bonusOnce == null) bonusOnce = new List<int>();
                if (loyalCooks == null) loyalCooks = new List<int>();
            }
            Scribe_Collections.Look(ref teaIds, "teaIds", LookMode.Value);
            Scribe_Collections.Look(ref teaVisits, "teaVisits", LookMode.Value);
            Scribe_Collections.Look(ref teaHonoured, "teaHonoured", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (teaIds == null) teaIds = new List<int>();
                if (teaVisits == null) teaVisits = new List<int>();
                if (teaHonoured == null) teaHonoured = new List<int>();
                while (teaVisits.Count < teaIds.Count) teaVisits.Add(0);
            }
            Scribe_Values.Look(ref newsGossip, "osNewsGossip", false);      // THE RUNNER GETS IT WRONG (backlog 316)
            Scribe_Values.Look(ref newsSold, "osNewsSold", 0);
            Scribe_Values.Look(ref newsJudged, "osNewsJudged", -1);
            Scribe_Values.Look(ref newsCook, "osNewsCook", null);
            Scribe_Collections.Look(ref keptCards, "osKeptCards", LookMode.Value);      // THE CARD KEPT BACK (backlog 320)
            if (Scribe.mode == LoadSaveMode.PostLoadInit && keptCards == null) keptCards = new List<int>();
            Scribe_Collections.Look(ref redCupFactions, "osRedCupFactions", LookMode.Value);      // THE CHILD'S RED CUP (backlog 310)
            Scribe_Collections.Look(ref redCupYears, "osRedCupYears", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (redCupFactions == null) redCupFactions = new List<int>();
                if (redCupYears == null) redCupYears = new List<int>();
                while (redCupYears.Count < redCupFactions.Count) redCupYears.Add(0);
                while (redCupYears.Count > redCupFactions.Count) redCupYears.RemoveAt(redCupYears.Count - 1);
            }
            Scribe_Collections.Look(ref cupsOut, "osCupsOut", LookMode.Value);
            Scribe_Collections.Look(ref cupsOutDay, "osCupsOutDay", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (cupsOut == null) cupsOut = new List<string>();
                if (cupsOutDay == null) cupsOutDay = new List<int>();
                while (cupsOutDay.Count < cupsOut.Count) cupsOutDay.Add(GenDate.DaysPassed);
                while (cupsOutDay.Count > cupsOut.Count) cupsOutDay.RemoveAt(cupsOutDay.Count - 1);
            }
            Scribe_Collections.Look(ref goneUsual, "osGoneUsual", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && goneUsual == null) goneUsual = new List<string>();
            Scribe_Collections.Look(ref thornIds, "osThornIds", LookMode.Value);
            Scribe_Collections.Look(ref thornCuts, "osThornCuts", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (thornIds == null) thornIds = new List<int>();
                if (thornCuts == null) thornCuts = new List<int>();
                while (thornCuts.Count < thornIds.Count) thornCuts.Add(0);
                while (thornCuts.Count > thornIds.Count) thornCuts.RemoveAt(thornCuts.Count - 1);
            }
            Scribe_Values.Look(ref glovesFrom, "osGlovesFrom", -1);
            Scribe_Values.Look(ref glovesHung, "osGlovesHung", false);
            Scribe_Values.Look(ref glovesGiven, "osGlovesGiven", 0);
            Scribe_Collections.Look(ref gloveNames, "osGloveNames", LookMode.Value);
            Scribe_Collections.Look(ref framedNames, "osFramedNames", LookMode.Value);
            Scribe_Values.Look(ref glovesFramed, "osGlovesFramed", false);
            Scribe_Collections.Look(ref framedNames2, "osFramedNames2", LookMode.Value);
            Scribe_Values.Look(ref glovesFramed2, "osGlovesFramed2", false);
            Scribe_Values.Look(ref framesLitNight, "osFramesLitNight", -1);
            Scribe_Values.Look(ref thornToastYear, "osThornToastYear", -1);
            Scribe_Values.Look(ref knifeHolder, "osKnifeHolder", -1);
            Scribe_Values.Look(ref knifeYear, "osKnifeYear", -1);
            Scribe_Values.Look(ref knifeHanded, "osKnifeHanded", 0);
            Scribe_Values.Look(ref knifeNotches, "osKnifeNotches", 0);
            Scribe_Values.Look(ref knifeHandles, "osKnifeHandles", 0);
            Scribe_Values.Look(ref knifeKept, "osKnifeKept", 0);
            Scribe_Collections.Look(ref notchesBy, "osNotchesBy", LookMode.Value, LookMode.Value);
            Scribe_Values.Look(ref bladeHung, "osBladeHung", false);
            Scribe_Values.Look(ref bladeYear, "osBladeYear", -1);
            Scribe_Values.Look(ref bladeCups, "osBladeCups", 0);
            Scribe_Values.Look(ref whetKeeper, "osWhetKeeper", -1);
            Scribe_Values.Look(ref honedUntil, "osHonedUntil", -1);
            Scribe_Values.Look(ref hones, "osHones", 0);
            Scribe_Values.Look(ref whetName, "osWhetName");
            Scribe_Values.Look(ref stoneHung, "osStoneHung", false);
            Scribe_Values.Look(ref halfA, "osHalfA");
            Scribe_Values.Look(ref halfB, "osHalfB");
            Scribe_Values.Look(ref halfHeir, "osHalfHeir");
            Scribe_Values.Look(ref halfHeirOf, "osHalfHeirOf");
            Scribe_Values.Look(ref mendedYear, "osMendedYear", -1);
            Scribe_Values.Look(ref mendedNight, "osMendedNight", -1);
            Scribe_Values.Look(ref mendedCups, "osMendedCups", 0);
            Scribe_Values.Look(ref luckName, "osLuckName");
            Scribe_Values.Look(ref luckUntil, "osLuckUntil", -1);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && notchesBy == null) notchesBy = new Dictionary<string, int>();
            Scribe_Values.Look(ref toastRun, "osToastRun", 0);
            Scribe_Values.Look(ref knifeName, "osKnifeName");
            Scribe_Values.Look(ref toastName, "osToastName");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (gloveNames == null) gloveNames = new List<string>();
                if (framedNames == null) framedNames = new List<string>();
                if (framedNames2 == null) framedNames2 = new List<string>();
            }
            Scribe_Values.Look(ref crateSaver, "osCrateSaver", 0);
            Scribe_Values.Look(ref crateSaverName, "osCrateSaverName");
            Scribe_Values.Look(ref crateSavedDay, "osCrateSavedDay", -1);
            Scribe_Collections.Look(ref namedSets, "namedSets", LookMode.Value);
            Scribe_Collections.Look(ref threeHouses, "threeHouses", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && threeHouses == null) threeHouses = new List<string>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit && namedSets == null) namedSets = new List<string>();
            Scribe_Collections.Look(ref beatenRivals, "beatenRivals", LookMode.Value);
            Scribe_Values.Look(ref sealName, "osSealName");
            Scribe_Values.Look(ref ownerDue, "osOwnerDue");
            Scribe_Values.Look(ref ownerOf, "osOwnerOf");
            Scribe_Values.Look(ref rivalsPraised, "osRivalsPraised");
            if (Scribe.mode == LoadSaveMode.PostLoadInit && beatenRivals == null) beatenRivals = new List<string>();
            Scribe_References.Look(ref poached, "poached");
            Scribe_References.Look(ref guestCook, "guestCook");
            Scribe_Values.Look(ref guestCookUntil, "guestCookUntil");
            Scribe_Values.Look(ref poachedBack, "poachedBack");
            Scribe_Values.Look(ref stayAsked, "osStayAsked");
            Scribe_Values.Look(ref stayRefused, "osStayRefused");
            Scribe_Values.Look(ref cooksKept, "osCooksKept");
            Scribe_Values.Look(ref vouchedPlates, "osVouchedPlates");
            Scribe_Values.Look(ref guestStyle, "osGuestStyle", -1);
            Scribe_Values.Look(ref guestFrom, "osGuestFrom");
            Scribe_Collections.Look(ref taughtCooks, "osTaughtCooks", LookMode.Value);
            Scribe_Collections.Look(ref taughtStyles, "osTaughtStyles", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (taughtCooks == null) taughtCooks = new List<string>();
                if (taughtStyles == null) taughtStyles = new List<int>();
                while (taughtStyles.Count < taughtCooks.Count) taughtStyles.Add(-1);
            }
            Scribe_Collections.Look(ref carryIds, "carryIds", LookMode.Value);
            Scribe_Values.Look(ref interestDay, "interestDay");
            Scribe_Values.Look(ref settleTold, "settleTold", -1);
            Scribe_Collections.Look(ref slateIds, "slateIds", LookMode.Value);
            Scribe_Collections.Look(ref slateTill, "slateTill", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (slateIds == null) slateIds = new List<int>();
                if (slateTill == null) slateTill = new List<int>();
                while (slateTill.Count < slateIds.Count) slateTill.Add(0);
            }
            Scribe_Collections.Look(ref noteIds, "noteIds", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && noteIds == null) noteIds = new List<int>();
            Scribe_Collections.Look(ref toldPairs, "toldPairs", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && toldPairs == null) toldPairs = new List<string>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit && carryIds == null) carryIds = new List<int>();
            Scribe_Collections.Look(ref remIds, "remIds", LookMode.Value);
            Scribe_Collections.Look(ref remTicks, "remTicks", LookMode.Value);
            Scribe_Values.Look(ref newsTaste, "newsTaste", -1);
            Scribe_Collections.Look(ref waiveIds, "waiveIds", LookMode.Value);
            Scribe_Collections.Look(ref waiveTill, "waiveTill", LookMode.Value);
            Scribe_Collections.Look(ref waiveSay, "waiveSay", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (waiveIds == null) waiveIds = new List<int>();
                if (waiveTill == null) waiveTill = new List<int>();
                if (waiveSay == null) waiveSay = new List<int>();
                while (waiveTill.Count < waiveIds.Count) waiveTill.Add(0);
            }
            Scribe_Values.Look(ref newsDay, "newsDay", -1);
            Scribe_Collections.Look(ref cardIds, "cardIds", LookMode.Value);
            Scribe_Collections.Look(ref cardVisits, "cardVisits", LookMode.Value);
            Scribe_Collections.Look(ref cardSpent, "cardSpent", LookMode.Value);
            Scribe_Collections.Look(ref cardFirst, "cardFirst", LookMode.Value);
            Scribe_Collections.Look(ref cardLast, "cardLast", LookMode.Value);
            Scribe_Collections.Look(ref cardBest, "cardBest", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) CardsTidy();
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (remIds == null) remIds = new List<int>();
                if (remTicks == null) remTicks = new List<int>();
                while (remTicks.Count < remIds.Count) remTicks.Add(0);
            }
            Scribe_Collections.Look(ref debtIds, "debtIds", LookMode.Value);
            Scribe_Collections.Look(ref debtAmts, "debtAmts", LookMode.Value);
            Scribe_Collections.Look(ref rightIds, "rightIds", LookMode.Value);
            Scribe_Collections.Look(ref rightRuns, "rightRuns", LookMode.Value);
            Scribe_Collections.Look(ref houseFriends, "houseFriends", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (debtIds == null) debtIds = new List<int>();
                if (debtAmts == null) debtAmts = new List<int>();
                if (rightIds == null) rightIds = new List<int>();
                if (rightRuns == null) rightRuns = new List<int>();
                if (houseFriends == null) houseFriends = new List<int>();
                while (debtAmts.Count < debtIds.Count) debtAmts.Add(50);
                while (rightRuns.Count < rightIds.Count) rightRuns.Add(0);
            }
            Scribe_Collections.Look(ref cashOnly, "cashOnly", LookMode.Reference);
            Scribe_Values.Look(ref writtenOff, "writtenOff");
            Scribe_Values.Look(ref poachUntil, "poachUntil");
            Scribe_Values.Look(ref poachPrice, "poachPrice");
            Scribe_Collections.Look(ref bottleKeepers, "bottleKeepers", LookMode.Reference);
            Scribe_Collections.Look(ref bottleLeft, "bottleLeft", LookMode.Value);
            Scribe_Collections.Look(ref bottlePoured, "osBottlePoured", LookMode.Value);
            Scribe_Collections.Look(ref bottleWord, "osBottleWord", LookMode.Value);
            Scribe_Collections.Look(ref giftOwed, "giftOwed", LookMode.Reference);
            Scribe_Collections.Look(ref thanksOwed, "osThanksOwed", LookMode.Reference);
            Scribe_Collections.Look(ref thanksTo, "osThanksTo", LookMode.Reference);
            Scribe_Values.Look(ref thanksGiven, "osThanksGiven");
            Scribe_Values.Look(ref birthdaysKept, "birthdaysKept");
            Scribe_Values.Look(ref birthdaysMissed, "birthdaysMissed");
            Scribe_Values.Look(ref giftsLeft, "giftsLeft");
            Scribe_References.Look(ref birthdayBar, "birthdayBar");
            Scribe_Values.Look(ref birthdayDay, "birthdayDay", -1);
            Scribe_Values.Look(ref birthdayCalled, "birthdayCalled");
            Scribe_Collections.Look(ref namerCount, "namerCount", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (regulars == null) regulars = new List<Pawn>();
                if (regularSeen == null) regularSeen = new List<int>();
                if (regularUsual == null) regularUsual = new List<string>();
                if (regularTab == null) regularTab = new List<int>();
                if (famed == null) famed = new List<string>();
                if (famedNote == null) famedNote = new List<string>();
                if (lost == null) lost = new List<string>();
                if (firstOf == null) firstOf = new List<string>();
                if (lostNote == null) lostNote = new List<string>();
                while (lostNote.Count < lost.Count) lostNote.Add("");
                while (famedNote.Count < famed.Count) famedNote.Add("");
                if (namers == null) namers = new List<Pawn>();
                if (bottleKeepers == null) bottleKeepers = new List<Pawn>();
                if (giftOwed == null) giftOwed = new List<Pawn>();
                if (cashOnly == null) cashOnly = new List<Pawn>();
                cashOnly.RemoveAll(delegate(Pawn cp) { return cp == null; });
                giftOwed.RemoveAll(delegate(Pawn gp) { return gp == null; });
                if (thanksOwed == null) thanksOwed = new List<Pawn>();
                if (thanksTo == null) thanksTo = new List<Pawn>();
                for (int ti = Mathf.Max(thanksOwed.Count, thanksTo.Count) - 1; ti >= 0; ti--)
                    if (ti >= thanksOwed.Count || ti >= thanksTo.Count || thanksOwed[ti] == null || thanksTo[ti] == null)
                    { if (ti < thanksOwed.Count) thanksOwed.RemoveAt(ti); if (ti < thanksTo.Count) thanksTo.RemoveAt(ti); }
                if (cardOf == null) cardOf = new List<Pawn>();
                if (guestBook == null) guestBook = new List<string>();
                if (shownFish == null) shownFish = new List<string>();
                if (graduated == null) graduated = new List<Pawn>();
                graduated.RemoveAll(delegate(Pawn g) { return g == null; });
                if (cardStamps == null) cardStamps = new List<int>();
                if (goldIds == null) goldIds = new List<int>();
                if (goldTicks == null) goldTicks = new List<int>();
                if (magnateIds == null) magnateIds = new List<int>();
                while (goldTicks.Count < goldIds.Count) goldTicks.Add(0);
                while (goldTicks.Count > goldIds.Count) goldTicks.RemoveAt(goldTicks.Count - 1);
                if (namerCount == null) namerCount = new List<int>();
                Regulars.Tidy(this);
            }
        }
    }

    public static class BarProgress
    {
        public const float DecorRadius = 5.9f;
        public const float TankPrice = 1.15f;
        static readonly string[] lockedRecipes = { "OS_Dish_Make_Chirashi", "OS_Dish_Make_Omakase" };
        static readonly int[] lockedAt = { 10, 30 };
        static bool patched;

        public static void Patch(Harmony h, List<string> notes)
        {
            if (patched) return;
            patched = true;
            try
            {
                MethodInfo avail = AccessTools.PropertyGetter(typeof(RecipeDef), "AvailableNow");
                if (avail != null) { h.Patch(avail, null, new HarmonyMethod(typeof(BarProgress), "AvailableNow_Post")); notes.Add("sushi bar: recipes unlocked by plates served"); }
                else notes.Add("sushi bar: RecipeDef.AvailableNow was not found, so every recipe is open from the start");
                MethodInfo will = AccessTools.Method(typeof(TraderKindDef), "WillTrade", new Type[] { typeof(ThingDef) });
                if (will != null) { h.Patch(will, null, new HarmonyMethod(typeof(BarProgress), "WillTrade_Post")); notes.Add("sushi bar: every trader buys dishes"); }
                else notes.Add("sushi bar: TraderKindDef.WillTrade was not found, so only food traders buy dishes");
            }
            catch (Exception e) { Log.Error("[Open Seas] the sushi bar's setup: " + e); notes.Add("sushi bar: FAILED"); }
        }

        public static ThingDef FishOfDay { get { BarWorld w = BarWorld.Get; return w == null ? null : w.fishOfDay; } }
        public static bool IsFishOfDay(ThingDef fish) { return fish != null && fish == FishOfDay; }
        public static bool StaffCaughtToday { get { BarWorld w = BarWorld.Get; return w != null && w.outingDay >= 0 && w.outingDay == w.fishDay; } }

        // What is in season where this map is: grilled fish in spring, raw in summer, fried in the fall, stew in winter.
        // The season is read by its name, so that a season this was not written for is simply no season.
        public static int SeasonStyle(Map map)
        {
            if (map == null) return Diners.Any;
            try
            {
                string s = GenLocalDate.Season(map).ToString();
                if (s.IndexOf("Spring", StringComparison.OrdinalIgnoreCase) >= 0) return Diners.Grilled;
                if (s.IndexOf("Summer", StringComparison.OrdinalIgnoreCase) >= 0) return Diners.Raw;
                if (s.IndexOf("Fall", StringComparison.OrdinalIgnoreCase) >= 0) return Diners.Fried;
                if (s.IndexOf("Winter", StringComparison.OrdinalIgnoreCase) >= 0) return Diners.Stew;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading the season: " + e, 81223396); }
            return Diners.Any;
        }

        // The season as a number: spring 0, summer 1, fall 2, winter 3; -1 where there is none to speak of.
        // LAST OF THE SEASON: true in the last three days before the season turns on this map.
        public static bool SeasonEnding(Map map)
        {
            if (map == null || SeasonIndex(map) < 0) return false;
            try
            {
                Vector2 at = Find.WorldGrid.LongLatOf(map.Tile);
                return GenDate.Season(Find.TickManager.TicksAbs + 3L * 60000L, at) != GenLocalDate.Season(map);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the end of the season: " + e, 81223609); }
            return false;
        }

        public static int SeasonIndex(Map map)
        {
            int style = SeasonStyle(map);
            return style == Diners.Grilled ? 0 : style == Diners.Raw ? 1 : style == Diners.Fried ? 2 : style == Diners.Stew ? 3 : -1;
        }

        public static string SeasonLine(Map map)
        {
            int style = SeasonStyle(map);
            if (style == Diners.Any) return null;
            string next = LastDayOfSeason(map) ? NextSeasonName(map) : null;      // THE SEASON'S LAST DAY
            return "In season: " + Diners.TasteLabel(style) + " (half a star more)" + (next != null ? ". Today only: the last of " + SeasonDishes(style) + " till " + next + ", at a quarter more" : "");
        }
        public static string SeasonDishes(int style)
        {
            return style == Diners.Raw ? "the raw fish" : style == Diners.Fried ? "the fried fish" : style == Diners.Grilled ? "the grilled fish" : style == Diners.Stew ? "the stews" : "the season's dishes";
        }

        // SEASONAL REGULAR (SushiBar.cs): true on the first day of a season on this map.
        public static bool FirstDayOfSeason(Map map)
        {
            if (map == null || SeasonIndex(map) < 0) return false;
            try
            {
                Vector2 at = Find.WorldGrid.LongLatOf(map.Tile);
                return GenDate.Season(Find.TickManager.TicksAbs - 60000L, at) != GenLocalDate.Season(map);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the season's first day: " + e, 81223874); }
            return false;
        }

        // THE SEASON'S LAST DAY (SushiBar.cs, the price): true on the last day before the season turns on this map.
        public static bool LastDayOfSeason(Map map)
        {
            if (map == null || SeasonIndex(map) < 0) return false;
            try
            {
                Vector2 at = Find.WorldGrid.LongLatOf(map.Tile);
                return GenDate.Season(Find.TickManager.TicksAbs + 60000L, at) != GenLocalDate.Season(map);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the season's last day: " + e, 81223872); }
            return false;
        }
        // NEXT SEASON'S NOTICE (cloud bar round, 13 Dec): how many days until the season turns, if it is three or fewer
        // (1: tomorrow); else 0. On a map with no season, 0.
        public static int DaysToNextSeason(Map map)
        {
            if (map == null || SeasonIndex(map) < 0) return 0;
            try
            {
                Vector2 at = Find.WorldGrid.LongLatOf(map.Tile);
                Season now = GenLocalDate.Season(map);
                for (int k = 1; k <= 3; k++) if (GenDate.Season(Find.TickManager.TicksAbs + k * 60000L, at) != now) return k;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the days to the next season: " + e, 81241025); }
            return 0;
        }

        public static string NextSeasonName(Map map)
        {
            try
            {
                Vector2 at = Find.WorldGrid.LongLatOf(map.Tile);
                string s = GenDate.Season(Find.TickManager.TicksAbs + 60000L, at).ToString();
                if (s.IndexOf("Spring", StringComparison.OrdinalIgnoreCase) >= 0) return "spring";
                if (s.IndexOf("Summer", StringComparison.OrdinalIgnoreCase) >= 0) return "summer";
                if (s.IndexOf("Fall", StringComparison.OrdinalIgnoreCase) >= 0) return "autumn";
                if (s.IndexOf("Winter", StringComparison.OrdinalIgnoreCase) >= 0) return "winter";
            }
            catch (Exception) { }
            return "next year";
        }

        static int LockOf(string recipe)
        {
            if (recipe == null) return 0;
            for (int i = 0; i < lockedRecipes.Length; i++) if (lockedRecipes[i] == recipe) return lockedAt[i];
            return 0;
        }

        static void AvailableNow_Post(RecipeDef __instance, ref bool __result)
        {
            if (!__result || __instance == null) return;
            int need = LockOf(__instance.defName);
            if (need <= 0) return;
            BarWorld w = BarWorld.Get;
            if (w == null || w.plates < need) __result = false;
        }

        static void WillTrade_Post(ThingDef td, ref bool __result)
        {
            if (!__result && td != null && td.defName != null && (td.defName.StartsWith("OS_Dish_") || td.defName.StartsWith(LiveFish.Prefix) || td.defName == "OS_SoySauce" || td.defName == Building_SoyCask.VintageName || td.defName == Building_SoyCask.AgedName)) __result = true;
        }

        // One plate has been served at some bar.
        public static void Served(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return;
            try { PitBar.Served(bar); }          // the pit bar's first plate (round 1222)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit bar's first plate: " + e, 81224449); }
            w.plates++;
            for (int i = 0; i < lockedRecipes.Length; i++)
            {
                if (w.plates != lockedAt[i]) continue;
                RecipeDef r = DefDatabase<RecipeDef>.GetNamedSilentFail(lockedRecipes[i]);
                if (r == null) continue;
                Find.LetterStack.ReceiveLetter("A new dish",
                    "The bars of this colony have served " + w.plates + " plates between them, and the cooks have learned from every one. They can now " + r.label + " at the sushi counter.",
                    LetterDefOf.PositiveEvent, new LookTargets(bar));
            }
        }

        // For the bar's inspect string: what comes next and when.
        public static string NextLine()
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return null;
            for (int i = 0; i < lockedRecipes.Length; i++)
            {
                if (w.plates >= lockedAt[i]) continue;
                RecipeDef r = DefDatabase<RecipeDef>.GetNamedSilentFail(lockedRecipes[i]);
                if (r == null || r.products == null || r.products.Count == 0) continue;
                return "Plates served by the colony: " + w.plates + ". At " + lockedAt[i] + " the cooks learn the " + r.products[0].thingDef.label + ".";
            }
            return "Plates served by the colony: " + w.plates + ".";
        }

        // ---- furniture
        public static bool SeatAt(Map map, IntVec3 c)
        {
            if (map == null || !c.InBounds(map)) return false;
            List<Thing> here = c.GetThingList(map);
            for (int i = 0; i < here.Count; i++)
            {
                ThingDef d = here[i].def;
                if (d != null && d.building != null && d.building.isSittable) return true;
            }
            return false;
        }

        static bool Near(Building_SushiBar bar, string defName)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (def == null || bar == null || !bar.Spawned) return false;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
                if (all[i].Position.InHorDistOf(bar.Position, DecorRadius)) return true;
            return false;
        }

        // FESTIVAL STALL (OS_FestivalStall): the stall that sells for this bar, within twelve cells of it, or null.
        public static Thing StallNear(Building_SushiBar bar)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FestivalStall");
            if (def == null || bar == null || !bar.Spawned) return null;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
                if (all[i].Position.InHorDistOf(bar.Position, 12f)) return all[i];
            return null;
        }

        public static bool LanternNear(Building_SushiBar bar) { return Near(bar, "OS_BarLantern"); }

        // THE CHOIRMASTER'S BATON (round 1286): the choirmaster angler's bone baton (PitKeepsakes), kept within reach of
        // the bar, and the musician plays as if the bone choir were listening: diners wait BatonPct% longer again.
        public const int BatonPct = 12;
        public static bool BatonNear(Building_SushiBar bar) { return Near(bar, "OS_PitChoirBaton"); }
        public static bool PaleLadleNear(Building_SushiBar bar) { return Near(bar, PitKitchen.Ladle); }      // the pale cook's ladle (PitKitchen, round 1299)

        // THE TOOTH ON THE NET (FishingNet.cs): a whale relic hung within reach of the bar on the host's side of it,
        // behind the counter, where the diners face it; or null
        public static Thing WhaleRelicBehind(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned) return null;
            IntVec3 back = bar.InteractionCell - bar.Position;
            for (int n = 0; n < Building_FishingNet.RelicNames.Length; n++)
            {
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Building_FishingNet.RelicNames[n]);
                if (def == null) continue;
                List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
                for (int i = 0; i < all.Count; i++)
                {
                    Thing t = all[i];
                    if (!t.Spawned || !t.Position.InHorDistOf(bar.Position, DecorRadius)) continue;
                    IntVec3 d = t.Position - bar.Position;
                    if (d.x * back.x + d.z * back.z > 0) return t;
                }
            }
            return null;
        }
        public static bool TankNear(Building_SushiBar bar) { return Near(bar, "OS_FishTank") || Near(bar, ShowTankName); }

        // THE SHOW TANK (OS_ShowTank): a longer, lit tank. It is a fish tank in every way (TankDefs), and besides:
        // diners at a bar within reach of one point at a fish twice as often (Building_SushiBar.Seat), and the first
        // time a rare kind of fish is seen swimming in one a party of visitors comes to look (ShowCrowd; each kind
        // once for the whole colony, BarWorld.shownFish).
        public const string ShowTankName = "OS_ShowTank";
        // a live fish in a tank counts as its own kind of fish (round 1265: the tanks hold live fish)
        public static ThingDef AsFish(ThingDef d) { return LiveFish.IsLive(d) ? LiveFish.FishOf(d) : d; }
        public static bool ShowTankNear(Building_SushiBar bar) { return Near(bar, ShowTankName); }

        static List<ThingDef> tankDefs;
        public static List<ThingDef> TankDefs()
        {
            if (tankDefs == null)
            {
                tankDefs = new List<ThingDef>();
                ThingDef a = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FishTank"), b = DefDatabase<ThingDef>.GetNamedSilentFail(ShowTankName);
                if (a != null) tankDefs.Add(a);
                if (b != null) tankDefs.Add(b);
            }
            return tankDefs;
        }

        // EEL CHOIR (SushiBar.cs): how many glowing fish (luminous, rainbow, stormborn) lie in the show tanks by this
        // bar, and the tank with most of them.
        public static int Choir(Building_SushiBar bar, out Thing loudest)
        {
            loudest = null;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ShowTankName);
            if (def == null || bar == null || !bar.Spawned) return 0;
            int total = 0, best = 0;
            List<Thing> tanks = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < tanks.Count; i++)
            {
                Thing tank = tanks[i];
                if (tank == null || !tank.Spawned || !tank.Position.InHorDistOf(bar.Position, DecorRadius)) continue;
                int here = 0;
                foreach (IntVec3 c in tank.OccupiedRect())
                {
                    List<Thing> things = c.GetThingList(bar.Map);
                    for (int k = 0; k < things.Count; k++)
                    {
                        Thing t = things[k];
                        if (t == null || t.def.category != ThingCategory.Item || FishTiers.Of(AsFish(t.def)) < 0) continue;
                        CompFishGrade g = t.TryGetComp<CompFishGrade>();
                        if (g != null && Counterparts.Has(g.look, Counterparts.Glows)) here += t.stackCount;
                    }
                }
                total += here;
                if (here > best) { best = here; loudest = tank; }
            }
            return total;
        }

        // THE FISH THAT ORDERS (SushiBar.cs): a legendary fish lying in a show tank by this bar, or null.
        public static Thing LegendaryInShowTank(Building_SushiBar bar)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ShowTankName);
            if (def == null || bar == null || !bar.Spawned) return null;
            List<Thing> tanks = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < tanks.Count; i++)
            {
                Thing tank = tanks[i];
                if (tank == null || !tank.Spawned || !tank.Position.InHorDistOf(bar.Position, DecorRadius)) continue;
                foreach (IntVec3 c in tank.OccupiedRect())
                {
                    List<Thing> here = c.GetThingList(bar.Map);
                    for (int k = 0; k < here.Count; k++)
                    {
                        Thing t = here[k];
                        if (t == null || t.def.category != ThingCategory.Item || FishTiers.Of(AsFish(t.def)) < 0) continue;
                        CompFishGrade g = t.TryGetComp<CompFishGrade>();
                        if (g != null && g.grade >= FishGrade.Legendary) return t;
                    }
                }
            }
            return null;
        }

        // A rare fish in a show tank by this bar that nobody has come to see yet; it is marked as seen.
        public static ThingDef ShowCrowd(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ShowTankName);
            if (w == null || def == null || bar == null || !bar.Spawned) return null;
            if (w.shownFish == null) w.shownFish = new List<string>();
            List<Thing> tanks = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < tanks.Count; i++)
            {
                Thing tank = tanks[i];
                if (tank == null || !tank.Spawned || !tank.Position.InHorDistOf(bar.Position, DecorRadius)) continue;
                foreach (IntVec3 c in tank.OccupiedRect())
                {
                    List<Thing> here = c.GetThingList(bar.Map);
                    for (int k = 0; k < here.Count; k++)
                    {
                        Thing t = here[k];
                        if (t == null || t.def.category != ThingCategory.Item || FishTiers.Of(AsFish(t.def)) < FishTiers.Rare) continue;
                        if (w.shownFish.Contains(AsFish(t.def).defName)) continue;
                        w.shownFish.Add(AsFish(t.def).defName);
                        return AsFish(t.def);
                    }
                }
            }
            return null;
        }
        // THE PATRON'S SEAT (OS_PatronSeat): the stool itself, if one stands by this bar.
        public static Thing PatronSeatNear(Building_SushiBar bar)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PatronSeat");
            if (def == null || bar == null || !bar.Spawned) return null;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
                if (all[i].Position.InHorDistOf(bar.Position, DecorRadius)) return all[i];
            return null;
        }

        public static bool HerbShelfNear(Building_SushiBar bar) { return Near(bar, "OS_HerbShelf"); }
        // WINTER HERBS (SushiBar.cs): is any herb shelf by this bar standing where it is above freezing?
        public static bool HerbShelfWarm(Building_SushiBar bar)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_HerbShelf");
            if (def == null || bar == null || !bar.Spawned) return false;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
                if (all[i].Spawned && all[i].Position.InHorDistOf(bar.Position, DecorRadius) && all[i].Position.GetTemperature(bar.Map) >= 0f) return true;
            return false;
        }
        public static bool CatBowlNear(Building_SushiBar bar) { return Near(bar, "OS_CatBowl"); }
        public static bool LuckCoinNear(Building_SushiBar bar) { return Near(bar, "OS_LuckCoin"); }
        public static bool DinnerBellNear(Building_SushiBar bar) { return Near(bar, "OS_DinnerBell"); }
        public static bool MopBucketNear(Building_SushiBar bar) { return Near(bar, "OS_MopBucket"); }
        public static bool PlaqueNear(Building_SushiBar bar) { return Near(bar, "OS_FoundingPlaque"); }
        // THE TROPHY BOARD (TrophyBoard.cs): a board with a fish on it by this bar, or null.
        public static Building_TrophyBoard TrophyNear(Building_SushiBar bar)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Building_TrophyBoard.DefName);
            if (def == null || bar == null || !bar.Spawned) return null;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                Building_TrophyBoard b = all[i] as Building_TrophyBoard;
                if (b != null && b.Mounted && b.Position.InHorDistOf(bar.Position, DecorRadius)) return b;
            }
            return null;
        }
        // THE IRON AT THE BAR (OS_OldIronTrophy): the mounted iron itself, if one stands by this bar.
        public static Thing OldIronNear(Building_SushiBar bar)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_OldIronTrophy");
            if (def == null || bar == null || !bar.Spawned) return null;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
                if (all[i].Position.InHorDistOf(bar.Position, DecorRadius)) return all[i];
            return null;
        }
        // THE SHAMISEN: the quality of the best shamisen on a stand near this bar (-1 if there is none).
        public static int ShamisenRank(Building_SushiBar bar)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Shamisen");
            if (def == null || bar == null || !bar.Spawned) return -1;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            int best = -1;
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Position.InHorDistOf(bar.Position, DecorRadius)) continue;
                QualityCategory q;
                int rank = all[i].TryGetQuality(out q) ? (int)q : 2;
                if (rank > best) best = rank;
            }
            return best;
        }
        // THE DISPLAY CASE: the rank (0 none, 1 awful to 7 legendary) of the best plate on show near this bar.
        public static int CaseRank(Building_SushiBar bar)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Building_DisplayCase.DefName);
            if (def == null || bar == null || !bar.Spawned) return 0;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            int best = 0;
            for (int i = 0; i < all.Count; i++)
            {
                Building_DisplayCase c = all[i] as Building_DisplayCase;
                if (c == null || !c.Position.InHorDistOf(bar.Position, DecorRadius)) continue;
                if (c.Rank > best) best = c.Rank;
            }
            return best;
        }
        public static float CaseDraw(Building_SushiBar bar) { return 1f + 0.03f * CaseRank(bar); }
        public static bool MenuStandNear(Building_SushiBar bar) { return Near(bar, "OS_MenuStand"); }
        // READING THE MENU (SushiBar.cs): the stand itself, for a queuer to walk to.
        public static Thing MenuStand(Building_SushiBar bar)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_MenuStand");
            if (def == null || bar == null || !bar.Spawned) return null;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
                if (all[i].Position.InHorDistOf(bar.Position, DecorRadius)) return all[i];
            return null;
        }
        public static bool SignNear(Building_SushiBar bar) { return Near(bar, "OS_BarSign"); }
        public static bool TabSlateNear(Building_SushiBar bar) { return Near(bar, "OS_TabSlate"); }      // THE SLATE ON THE WALL (backlog 59)
        // TWO SIGNS: how many signboards stand within the six cells.
        public static int SignsNear(Building_SushiBar bar)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_BarSign");
            if (def == null || bar == null || !bar.Spawned) return 0;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            int n = 0;
            for (int i = 0; i < all.Count; i++) if (all[i].Position.InHorDistOf(bar.Position, DecorRadius)) n++;
            return n;
        }
        // SIGN AT THE GATE: a signboard out of doors, beyond the six cells of the bar but within forty, that no bar has
        // within its own six cells. The nearest such one to the bar.
        public const float GateReach = 40f;
        public static Thing GateSign(Building_SushiBar bar)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_BarSign");
            if (def == null || bar == null || !bar.Spawned) return null;
            Map map = bar.Map;
            List<Thing> all = map.listerThings.ThingsOfDef(def);
            Thing best = null;
            float bestD = 9999f;
            for (int i = 0; i < all.Count; i++)
            {
                Thing s = all[i];
                if (s == null || !s.Spawned || s.Position.Roofed(map)) continue;
                float d = s.Position.DistanceTo(bar.Position);
                if (d <= DecorRadius || d > GateReach || d >= bestD) continue;
                bool claimed = false;
                foreach (Building_SushiBar other in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                    if (other.Position.InHorDistOf(s.Position, DecorRadius)) { claimed = true; break; }
                if (claimed) continue;
                best = s; bestD = d;
            }
            return best;
        }
        public static bool LuckyCatNear(Building_SushiBar bar) { return Near(bar, "OS_LuckyCat"); }
        public static bool CakeStandNear(Building_SushiBar bar) { return Near(bar, "OS_CakeStand"); }       // CAKE STAND
        public static bool StandbyStoolNear(Building_SushiBar bar) { return Near(bar, "OS_StandbyStool"); } // STANDBY STOOL
        public static bool RotaBoardNear(Building_SushiBar bar) { return Near(bar, "OS_RotaBoard"); }       // ROTA ON THE DOOR
        public static bool CushionNear(Building_SushiBar bar) { return Near(bar, "OS_CornerCushion"); }     // CORNER CUSHION
        public static bool SnackBowlNear(Building_SushiBar bar) { return Near(bar, "OS_SnackBowl"); }
        public static bool BarClockNear(Building_SushiBar bar) { return Near(bar, "OS_BarClock"); }
        public static bool StrongboxNear(Building_SushiBar bar) { return Near(bar, "OS_Strongbox"); }      // THE STRONGBOX
        public static bool BroomNear(Building_SushiBar bar) { return Near(bar, "OS_Broom"); }      // BROOM BY THE DOOR
        // WALL OF FIRSTS: framed things within six cells of the bar (the coin, the plaque, the framed firsts)
        public static int Frames(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned) return 0;
            string[] names = { "OS_LuckCoin", "OS_FoundingPlaque", "OS_FramedFirst" };
            int n = 0;
            for (int k = 0; k < names.Length; k++)
            {
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(names[k]);
                if (def == null) continue;
                List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
                for (int i = 0; i < all.Count; i++) if (all[i].Position.InHorDistOf(bar.Position, DecorRadius)) n++;
            }
            return n;
        }       // COURSE PACING       // SNACK BOWL ON THE COUNTER
        public static bool NorenNear(Building_SushiBar bar) { return Near(bar, "OS_Noren"); }
        // The kept bottles a diner at this bar can see: those on a bottle shelf within the six cells.
        public static bool ShelfNear(Building_SushiBar bar) { return Near(bar, Building_BottleShelf.DefName); }
        public static int ShelfBottlesNear(Building_SushiBar bar) { return Near(bar, Building_BottleShelf.DefName) ? Building_BottleShelf.Shown() : 0; }
        // READING THE SCROLL: a scroll with anything written on it, by this bar.
        public static bool ScrollToRead(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            return w != null && w.famed != null && w.famed.Count >= 1 && Near(bar, "OS_FameScroll");
        }
        public static bool OnScroll(string name)
        {
            BarWorld w = BarWorld.Get;
            return !name.NullOrEmpty() && w != null && w.famed != null && w.famed.Contains(name);
        }

        public const int ScrollNames = 10;
        // ASKED FOR BY NAME (SushiBar.cs): any scroll of names in the bar's decor reach, however few names are on it.
        public static bool ScrollInReach(Building_SushiBar bar) { return Near(bar, "OS_FameScroll"); }

        public static bool ScrollNear(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            return w != null && w.famed != null && w.famed.Count >= ScrollNames && Near(bar, "OS_FameScroll");
        }

        // The waiting bench nearest this bar, within the same six cells (null if there is none).
        public static Thing BenchNear(Building_SushiBar bar)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_WaitingBench");
            if (def == null || bar == null || !bar.Spawned) return null;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            Thing best = null;
            float bestDist = 9999f;
            for (int i = 0; i < all.Count; i++)
            {
                float d = all[i].Position.DistanceTo(bar.Position);
                if (d <= DecorRadius && d < bestDist) { best = all[i]; bestDist = d; }
            }
            return best;
        }

        // A LONGER BENCH, A LONGER QUEUE (round 1654): the next nearest waiting bench in the same six cells, other
        // than the nearest (null if there is only the one, or none).
        public static Thing SecondBenchNear(Building_SushiBar bar)
        {
            Thing first = BenchNear(bar);
            if (first == null) return null;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(first.def);
            Thing best = null;
            float bestDist = 9999f;
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i] == first) continue;
                float d = all[i].Position.DistanceTo(bar.Position);
                if (d <= DecorRadius && d < bestDist) { best = all[i]; bestDist = d; }
            }
            return best;
        }

        // The ice box (OS_IceBox): fish packed in it go off at half the pace. Every 250 ticks, half of what the warmth
        // of the place put on them in that time is taken off again. A live fish (rot below nothing) is left alone.
        public const float IceFactor = 0.5f;

        public const float IcedFactor = 0.25f;      // with a block of cut ice in the box (IceCutting.cs)

        // Is there a block of cut ice anywhere in this box?
        public static bool Iced(Thing box)
        {
            if (box == null || !box.Spawned) return false;
            foreach (IntVec3 c in box.OccupiedRect())
            {
                List<Thing> here = c.GetThingList(box.Map);
                for (int k = 0; k < here.Count; k++) if (here[k] != null && here[k].def.defName == IceCutting.BlockName) return true;
            }
            return false;
        }

        public static void KeepIce(Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_IceBox");
            if (def == null) return;
            List<Thing> boxes = map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < boxes.Count; i++)
            {
                Thing box = boxes[i];
                if (box == null || !box.Spawned) continue;
                bool iced = Iced(box);
                foreach (IntVec3 c in box.OccupiedRect())
                {
                    float rate = GenTemperature.RotRateAtTemperature(c.GetTemperature(map));
                    List<Thing> here = c.GetThingList(map);
                    for (int k = 0; k < here.Count; k++)
                    {
                        Thing t = here[k];
                        if (t == null || t.def.category != ThingCategory.Item) continue;
                        Picked.Hold(t, 250);            // WILTED (Picked.cs)
                        if (rate <= 0f) continue;
                        CompRottable rot = t.TryGetComp<CompRottable>();
                        float keep = iced && t.def.defName != IceCutting.BlockName ? IcedFactor : IceFactor;
                        if (rot != null && rot.RotProgress > 0f) rot.RotProgress = Mathf.Max(0f, rot.RotProgress - 250f * rate * (1f - keep));
                    }
                }
            }
        }

        // The kinds of fish swimming in tanks within reach of this bar, for a diner to point at.
        public static List<ThingDef> TankFish(Building_SushiBar bar)
        {
            var kinds = new List<ThingDef>();
            if (bar == null || !bar.Spawned) return kinds;
            Map map = bar.Map;
            var tanks = new List<Thing>();
            List<ThingDef> tds = TankDefs();
            for (int d = 0; d < tds.Count; d++) tanks.AddRange(map.listerThings.ThingsOfDef(tds[d]));
            for (int i = 0; i < tanks.Count; i++)
            {
                Thing tank = tanks[i];
                if (tank == null || !tank.Spawned || !tank.Position.InHorDistOf(bar.Position, DecorRadius)) continue;
                foreach (IntVec3 c in tank.OccupiedRect())
                {
                    List<Thing> here = c.GetThingList(map);
                    for (int k = 0; k < here.Count; k++)
                    {
                        Thing t = here[k];
                        if (t != null && t.def.category == ThingCategory.Item && FishTiers.Of(AsFish(t.def)) >= 0 && !kinds.Contains(AsFish(t.def))) kinds.Add(AsFish(t.def));
                    }
                }
            }
            return kinds;
        }

        // Fish in a tank are alive: every 250 ticks whatever rot they gathered is taken off again (BarMap calls this).
        public static void KeepTanks(Map map)
        {
            List<ThingDef> tds = TankDefs();
            for (int d = 0; d < tds.Count; d++) KeepTanks(map, tds[d]);
        }

        static void KeepTanks(Map map, ThingDef def)
        {
            List<Thing> tanks = map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < tanks.Count; i++)
            {
                Thing tank = tanks[i];
                if (tank == null || !tank.Spawned) continue;
                foreach (IntVec3 c in tank.OccupiedRect())
                {
                    List<Thing> here = c.GetThingList(map);
                    for (int k = 0; k < here.Count; k++)
                    {
                        Thing t = here[k];
                        if (t == null || t.def.category != ThingCategory.Item) continue;
                        CompRottable rot = t.TryGetComp<CompRottable>();
                        // held below nothing: that is how a fish is known to be LIVE (FishTiers.Live). Out of the
                        // tank it climbs back, and after about an hour in the warm it is only fresh.
                        if (rot != null && rot.RotProgress > -FishTiers.LiveRot) rot.RotProgress = -FishTiers.LiveRot;
                    }
                }
            }
        }
    }

    // When the defs are in: the fish tank takes fish and nothing else.
    [StaticConstructorOnStartup]
    public static class BarSetup
    {
        static BarSetup()
        {
            try
            {
                ThingDef tank = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FishTank");
                List<ThingDef> fish = FishTiers.AllFish;
                if (tank != null && tank.building != null)      // the fish tank holds live fish too (the user, 11 Dec; round 1267)
                {
                    Fill(tank.building.fixedStorageSettings, LiveFish.AllLive);
                    Fill(tank.building.defaultStorageSettings, LiveFish.AllLive);
                }
                ThingDef show = DefDatabase<ThingDef>.GetNamedSilentFail(BarProgress.ShowTankName);
                if (show != null && show.building != null)      // the show tank holds live fish (the user, 11 Dec; round 1265)
                {
                    Fill(show.building.fixedStorageSettings, LiveFish.AllLive);
                    Fill(show.building.defaultStorageSettings, LiveFish.AllLive);
                }
            }
            catch (Exception e) { Log.Error("[Open Seas] setting up the fish tank: " + e); }
            try
            {
                // the ice box takes any fish, a leviathan's flesh and trimmings too
                ThingDef box = DefDatabase<ThingDef>.GetNamedSilentFail("OS_IceBox");
                if (box == null || box.building == null) return;
                var cold = new List<ThingDef>(FishTiers.AllFish);
                ThingDef scraps = DefDatabase<ThingDef>.GetNamedSilentFail(Cooking.ScrapsName);
                if (scraps != null) cold.Add(scraps);
                ThingDef ice = DefDatabase<ThingDef>.GetNamedSilentFail(IceCutting.BlockName);
                if (ice != null) cold.Add(ice);
                // WILTED (Picked.cs): the garnish crops and garnishes keep in it too
                foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                    if (d != null && d.comps != null && !cold.Contains(d))
                        for (int k = 0; k < d.comps.Count; k++)
                            if (d.comps[k] != null && d.comps[k].compClass == typeof(CompPicked)) { cold.Add(d); break; }
                Fill(box.building.fixedStorageSettings, cold);
                Fill(box.building.defaultStorageSettings, cold);
            }
            catch (Exception e) { Log.Error("[Open Seas] setting up the ice box: " + e); }
            try
            {
                // THE CROCK (PicklingCrock.cs) takes any fish
                ThingDef crock = DefDatabase<ThingDef>.GetNamedSilentFail(Building_PicklingCrock.CrockName);
                if (crock != null && crock.building != null)
                {
                    var brine = new List<ThingDef>(FishTiers.AllFish);
                    Fill(crock.building.fixedStorageSettings, brine);
                    Fill(crock.building.defaultStorageSettings, brine);
                }
            }
            catch (Exception e) { Log.Error("[Open Seas] setting up the pickling crock: " + e); }
        }

        static void Fill(StorageSettings s, List<ThingDef> things)
        {
            if (s == null || s.filter == null) return;
            s.filter.SetDisallowAll(null, null);
            for (int i = 0; i < things.Count; i++) s.filter.SetAllow(things[i], true);
        }

        static void Narrow(StorageSettings s, List<ThingDef> fish)
        {
            if (s == null || s.filter == null) return;
            s.filter.SetDisallowAll(null, null);
            for (int i = 0; i < fish.Count; i++)
                if (!FishTiers.IsSashimi(fish[i])) s.filter.SetAllow(fish[i], true);
        }
    }

    public static class Regulars
    {
        public const int Most = 6;
        // TEN THOUSAND PLATES (SushiBar.cs): each milestone the colony's best bar has passed allows one regular more.
        public static int MostNow
        {
            get
            {
                int extra = 0;
                try
                {
                    List<Map> maps = Find.Maps;
                    for (int i = 0; i < maps.Count; i++)
                        foreach (Building_SushiBar b in maps[i].listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                            if (b != null && b.milestoneTold > extra) extra = b.milestoneTold;
                }
                catch (Exception) { }
                return Most + extra;
            }
        }
        const int Away = 120000;            // a regular does not come again for two days

        // The lists kept in step, and the dead and the estranged struck off.
        public static void Tidy(BarWorld w)
        {
            if (w == null) return;
            while (w.regularSeen.Count < w.regulars.Count) w.regularSeen.Add(0);
            while (w.regularSeen.Count > w.regulars.Count) w.regularSeen.RemoveAt(w.regularSeen.Count - 1);
            if (w.regularUsual == null) w.regularUsual = new List<string>();
            while (w.regularUsual.Count < w.regulars.Count) w.regularUsual.Add("");
            while (w.regularUsual.Count > w.regulars.Count) w.regularUsual.RemoveAt(w.regularUsual.Count - 1);
            if (w.regularTab == null) w.regularTab = new List<int>();
            while (w.regularTab.Count < w.regulars.Count) w.regularTab.Add(0);
            while (w.regularTab.Count > w.regulars.Count) w.regularTab.RemoveAt(w.regularTab.Count - 1);
            for (int i = w.regulars.Count - 1; i >= 0; i--)
            {
                Pawn p = w.regulars[i];
                if (p == null || p.Dead || p.Destroyed || p.Faction == null || p.Faction == Faction.OfPlayer || p.Faction.HostileTo(Faction.OfPlayer))
                {
                    try { BarCupLeftOut.Gone(w, p); }        // A CUP LEFT OUT (backlog 308)
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a cup left out (gone): " + e, 81241350); }
                    try { BarCardLost.Gone(w, p); }        // THE CARD LOST (backlog 369)
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the card lost: " + e, 81241386); }
                    w.regulars.RemoveAt(i); w.regularSeen.RemoveAt(i); w.regularUsual.RemoveAt(i); w.regularTab.RemoveAt(i);
                }
            }
        }

        public static bool Is(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            return w != null && p != null && w.regulars.Contains(p);
        }

        public static string Names()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.regulars.Count == 0) return null;
            string s = "";
            for (int i = 0; i < w.regulars.Count; i++)
            {
                if (w.regulars[i] == null) continue;
                ThingDef u = Usual(w.regulars[i]);
                s += (s.Length > 0 ? ", " : "") + w.regulars[i].LabelShort + (u == null ? "" : " (" + u.label + ")");
            }
            return s.Length == 0 ? null : s;
        }

        // BAD DEBTS (BarWorld.cashOnly, writtenOff; BadDebts, CashOnly, DebtLine). A tab is settled when its regular
        // next comes. One who has not come for a whole season (fifteen days) with a tab still open is not going to
        // settle it: once a day such tabs are written off, with a message. Nobody is thrown out for it. But that
        // regular pays in advance from then on: no tab is run for them again at any bar, and their reviews say so
        // without rancour. The ledger shows what has been written off and who pays in advance.
        public const int DebtDays = 15;

        public static void BadDebts(int now)
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return;
            Tidy(w);
            if (w.cashOnly == null) w.cashOnly = new List<Pawn>();
            for (int i = 0; i < w.regulars.Count; i++)
            {
                if (w.regularTab[i] <= 0 || now - w.regularSeen[i] < DebtDays * 60000) continue;
                Pawn r = w.regulars[i];
                if (r == null || r.Spawned) continue;          // one who is here now may yet settle
                if (Reminded(r)) continue;                     // THE REMINDER: the note is out; give it its five days
                if (Posting(r)) continue;                      // PAID BY POST: the silver is on its way by their next trader
                int gone = w.regularTab[i];
                w.regularTab[i] = 0;
                w.writtenOff += gone;
                if (!w.cashOnly.Contains(r)) w.cashOnly.Add(r);
                if (w.debtIds == null) { w.debtIds = new List<int>(); w.debtAmts = new List<int>(); }
                int dAt = w.debtIds.IndexOf(r.thingIDNumber);
                if (dAt < 0) { w.debtIds.Add(r.thingIDNumber); w.debtAmts.Add(gone); } else w.debtAmts[dAt] += gone;
                Messages.Message(r.LabelShort + " has not been in for a season, and their tab of " + gone + " silver has been written off. No hard feelings: but they pay in advance from now on.", MessageTypeDefOf.NegativeEvent, false);
            }
        }

        // LAPSED REGULARS (BarWorld.noteIds; Lapsed, LapsedFor, LapsedLine, WriteTo, Curious, CameBack; marked in
        // Cards, a button in the ledger, and in the bar's Finished at the tip). A regular with nothing owing who
        // has not been in for a season (fifteen days) is lapsed, and the cards say so. The ledger offers to have
        // the map's best cook write to the one longest away: it costs nothing but is done once for each absence.
        // When that regular next eats at a bar they come hungry and curious: they tip a quarter more, the review
        // says the note brought them, and they are lapsed no longer. They still travel with their own people.
        public const int LapsedDays = 15;

        public static bool Lapsed(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || p.Spawned) return false;
            int at = w.regulars.IndexOf(p);
            if (at < 0 || at >= w.regularSeen.Count || at >= w.regularTab.Count) return false;
            return w.regularTab[at] <= 0 && Find.TickManager.TicksGame - w.regularSeen[at] >= LapsedDays * 60000;
        }

        public static bool Curious(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            return w != null && p != null && w.noteIds != null && w.noteIds.Contains(p.thingIDNumber);
        }

        public static Pawn LapsedFor()
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return null;
            Tidy(w);
            Pawn best = null; int bestSeen = int.MaxValue;
            for (int i = 0; i < w.regulars.Count; i++)
            {
                Pawn r = w.regulars[i];
                if (r == null || !Lapsed(r) || Curious(r)) continue;
                if (w.regularSeen[i] < bestSeen) { best = r; bestSeen = w.regularSeen[i]; }
            }
            return best;
        }

        static Pawn BestCook(Map map)
        {
            if (map == null) return null;
            Pawn best = null; int level = -1;
            List<Pawn> all = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn c = all[i];
                if (c == null || c.skills == null || c.Downed) continue;
                SkillRecord sk = c.skills.GetSkill(SkillDefOf.Cooking);
                if (sk == null || sk.TotallyDisabled || sk.Level <= level) continue;
                best = c; level = sk.Level;
            }
            return best;
        }

        public static string LapsedLine(Building_SushiBar bar)
        {
            Pawn r = LapsedFor();
            if (r == null || bar == null || !bar.Spawned) return null;
            Pawn cook = BestCook(bar.Map);
            return cook == null ? null : "Have " + cook.LabelShort + " write to " + r.LabelShort + ", who has not been in for a season";
        }

        public static void WriteTo(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            Pawn r = LapsedFor();
            if (w == null || r == null || bar == null || !bar.Spawned) return;
            Pawn cook = BestCook(bar.Map);
            if (cook == null) return;
            if (w.noteIds == null) w.noteIds = new List<int>();
            w.noteIds.Add(r.thingIDNumber);
            Messages.Message(cook.LabelShort + " has written to " + r.LabelShort + " from " + bar.Label + ": what is on the board these days, and that their seat is still there. They will come hungry and curious with the next of their people to visit.", new LookTargets(cook), MessageTypeDefOf.PositiveEvent, false);
        }

        // The written-to regular has eaten: true the once, and the note is spent.
        public static bool CameBack(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (!Curious(p)) return false;
            w.noteIds.Remove(p.thingIDNumber);
            cameBackId = p.thingIDNumber;          // WORD OF THE LAPSED: and how it went, at the end of the visit
            return true;
        }

        // WORD OF THE LAPSED (backlog 66, cloud bar round, 13 Dec; cameBackId, WordOfLapsed; the bar's Finished, once the
        // stars are settled). A lapsed regular brought back by the cook's note who gives four stars or more tells another
        // lapsed regular about it: the one longest away who has not been written to is curious now too, as if the cook
        // had written (the cards say "written to"), and comes hungry with the next of their own people, tipping a
        // quarter more. One word per return. Not saved: it is said at the table, or not at all.
        static int cameBackId = -1;

        public static void WordOfLapsed(Pawn diner, float stars, Building_SushiBar bar)
        {
            if (diner == null || diner.thingIDNumber != cameBackId) return;
            cameBackId = -1;
            if (stars < 4f) return;
            BarWorld w = BarWorld.Get;
            Pawn other = LapsedFor();
            if (w == null || other == null || other == diner) return;
            if (w.noteIds == null) w.noteIds = new List<int>();
            w.noteIds.Add(other.thingIDNumber);
            if (w.toldPairs == null) w.toldPairs = new List<string>();
            w.toldPairs.Add(other.thingIDNumber + ":" + diner.thingIDNumber);     // THE TWO OF THEM TOGETHER
            Messages.Message(diner.LabelShort + ", brought back to " + (bar != null ? bar.Label : "the bar") + " by the cook's note, had a good evening of it, and has told " + other.LabelShort + ", who has not been in for a season either. They will come hungry and curious with the next of their people to visit.",
                bar != null ? new LookTargets(bar) : LookTargets.Invalid, MessageTypeDefOf.PositiveEvent, false);
        }

        // THE TWO OF THEM TOGETHER (backlog 319, cloud bar round, 14 Dec; BarWorld.toldPairs, togetherId, togetherDay;
        // Together, in the bar's serving after the lapsed regulars' return). A lapsed regular told about the bar by
        // another (WORD OF THE LAPSED) who is served while the one who told them is on the same map, alive and about,
        // takes the stool beside them: TogetherStars more, and a line in the review; and the one who told them, served
        // at any bar that same day, the same, once. The pair is forgotten when the told one next eats, together or not.
        // The first time, a message.
        public const float TogetherStars = 0.5f;
        static int togetherId = -1, togetherDay = -1;
        static string togetherName;
        static bool togetherTold;

        public static float Together(Pawn diner, Map map, ref string why)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || diner == null) return 0f;
            if (diner.thingIDNumber == togetherId && GenDate.DaysPassed == togetherDay)
            {
                togetherId = -1;
                why += ", on the stool beside " + togetherName + ", whom they had told about the place";
                return TogetherStars;
            }
            if (w.toldPairs == null || w.toldPairs.Count == 0) return 0f;
            string pre = diner.thingIDNumber + ":";
            int at = -1;
            for (int i = 0; i < w.toldPairs.Count; i++) if (w.toldPairs[i].StartsWith(pre)) { at = i; break; }
            if (at < 0) return 0f;
            int teller;
            bool ok = int.TryParse(w.toldPairs[at].Substring(pre.Length), out teller);
            w.toldPairs.RemoveAt(at);
            if (!ok || map == null) return 0f;
            Pawn t = null;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++) if (all[i].thingIDNumber == teller) { t = all[i]; break; }
            if (t == null || t.Dead || t.Downed) return 0f;
            togetherId = t.thingIDNumber; togetherDay = GenDate.DaysPassed; togetherName = diner.LabelShort;
            why += ", on the stool beside " + t.LabelShort + ", who had told them to come";
            if (!togetherTold)
            {
                togetherTold = true;
                Messages.Message(diner.LabelShort + " came back to the bar after a season away, because " + t.LabelShort + " had told them to, and " + t.LabelShort + " was there too: the two of them took the stools side by side and talked across the whole meal. The company does a dish no harm.", new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            }
            return TogetherStars;
        }

        // SETTLING UP DAY (BarWorld.settleTold; SettlingDay, SettleNotice; in Arrive below and in the bar's Finished).
        // The last day of each quadrum is the day slates are cleared. Every regular with a tab comes that day with
        // any party of their own people, whatever their usual gap. One who eats that day settles the whole of the
        // tab, carrying or not, and tips a fifth more for the clean slate. A message says so in the morning if
        // anything is owed.
        public static bool SettlingDay(Map map)
        {
            return map != null && GenLocalDate.DayOfQuadrum(map) == 14;
        }

        public static void SettleNotice()
        {
            BarWorld w = BarWorld.Get;
            Map map = Find.AnyPlayerHomeMap;
            if (w == null || map == null || !SettlingDay(map)) return;
            int day = GenDate.DaysPassed;
            if (w.settleTold == day) return;
            w.settleTold = day;
            int owed = TabTotal();
            if (owed > 0) Messages.Message("It is settling up day, the last of the quadrum: regulars with a tab will come in with any of their people who visit, and clear their slates (" + owed + " silver owed in all).", MessageTypeDefOf.PositiveEvent, false);
        }

        // THE CLEAN SLATE DRINK (round 1627; BarWorld.slateIds, slateTill; StoodCup, CleanSlate; in Arrive above and
        // the bar's CleanSlateCup). A regular who clears the whole slate on settling up day is stood a cup of sake by
        // the host, if there is a bottle in reach: they remember it kindly, and all next quadrum they come back after
        // two thirds of their usual gap.
        public const int SlateDays = 16;
        public static void StoodCup(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null) return;
            if (w.slateIds == null) { w.slateIds = new List<int>(); w.slateTill = new List<int>(); }
            int now = Find.TickManager.TicksGame;
            for (int i = w.slateIds.Count - 1; i >= 0; i--)
                if (i >= w.slateTill.Count || w.slateTill[i] < now || w.slateIds[i] == p.thingIDNumber) { w.slateIds.RemoveAt(i); if (i < w.slateTill.Count) w.slateTill.RemoveAt(i); }
            w.slateIds.Add(p.thingIDNumber); w.slateTill.Add(now + SlateDays * 60000);
        }

        public static bool CleanSlate(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || w.slateIds == null || w.slateTill == null) return false;
            int at = w.slateIds.IndexOf(p.thingIDNumber);
            return at >= 0 && at < w.slateTill.Count && w.slateTill[at] >= Find.TickManager.TicksGame;
        }

        // TABS THAT CARRY (BarWorld.carryIds, interestDay; Carried, SetCarried, Interest; carryTabs on the bar's menu,
        // used in Finished with the tab). A bar that ticks the box has its regulars settle only what is past half
        // their limit at each visit, so a tab really runs. Whoever leaves with something still owing is noted here,
        // and once a season (fifteen days) a tenth is added to each such tab, rounded up. The write-off after a
        // season away stands as ever, and now takes the interest with it.
        public static bool Carried(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            return w != null && p != null && w.carryIds != null && w.carryIds.Contains(p.thingIDNumber);
        }

        public static void SetCarried(Pawn p, bool on)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null) return;
            if (w.carryIds == null) w.carryIds = new List<int>();
            bool has = w.carryIds.Contains(p.thingIDNumber);
            if (on && !has) w.carryIds.Add(p.thingIDNumber);
            if (!on && has) w.carryIds.Remove(p.thingIDNumber);
        }

        public static void Interest()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.carryIds == null || w.carryIds.Count == 0) return;
            int day = GenDate.DaysPassed;
            if (w.interestDay <= 0) { w.interestDay = day; return; }
            if (day - w.interestDay < 15) return;
            w.interestDay = day;
            Tidy(w);
            int added = 0, tabs = 0;
            List<int> still = new List<int>();
            for (int i = 0; i < w.regulars.Count; i++)
            {
                Pawn r = w.regulars[i];
                if (r == null || w.regularTab[i] <= 0 || !w.carryIds.Contains(r.thingIDNumber)) continue;
                if (Waived(r)) { still.Add(r.thingIDNumber); continue; }      // INTEREST WAIVED
                int more = (w.regularTab[i] + 9) / 10;
                w.regularTab[i] += more;
                added += more; tabs++;
                still.Add(r.thingIDNumber);
            }
            w.carryIds = still;          // and those gone, or paid up, drop off the list
            if (added > 0) Messages.Message("A season's interest is written up on the running tabs: " + added + " silver more owed across " + tabs + (tabs == 1 ? " tab." : " tabs."), MessageTypeDefOf.NeutralEvent, false);
        }

        // INTEREST WAIVED (backlog 60, cloud bar round, 13 Dec; BarWorld.waiveIds, waiveTill, waiveSay; WaiveFor, WaiveLine,
        // Waive, Waived, ThankWaived; a button in the ledger, Interest and Arrive above, the bar's Finished). Where tabs
        // carry, the ledger offers to let one regular off a season's interest: the one whose carried tab has stood
        // longest. For WaiveDays the interest is not written up on their tab, they come back after two thirds of their
        // usual gap, and at their next visit they say so in the review (a quarter star more). Once a season each.
        public const int WaiveDays = 15;

        public static bool Waived(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || w.waiveIds == null || w.waiveTill == null) return false;
            int at = w.waiveIds.IndexOf(p.thingIDNumber);
            return at >= 0 && at < w.waiveTill.Count && w.waiveTill[at] >= Find.TickManager.TicksGame;
        }

        public static Pawn WaiveFor()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.carryIds == null || w.carryIds.Count == 0) return null;
            Tidy(w);
            Pawn best = null; int bestSeen = int.MaxValue;
            for (int i = 0; i < w.regulars.Count; i++)
            {
                Pawn r = w.regulars[i];
                if (r == null || w.regularTab[i] <= 0 || !w.carryIds.Contains(r.thingIDNumber) || Waived(r)) continue;
                if (w.regularSeen[i] < bestSeen) { best = r; bestSeen = w.regularSeen[i]; }
            }
            return best;
        }

        public static string WaiveLine()
        {
            Pawn r = WaiveFor();
            if (r == null) return null;
            int tab = Tab(r);
            return "Let " + r.LabelShort + " off a season's interest on their tab of " + tab + " silver (" + ((tab + 9) / 10) + " silver less)";
        }

        public static void Waive(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            Pawn r = WaiveFor();
            if (w == null || r == null) return;
            if (w.waiveIds == null) { w.waiveIds = new List<int>(); w.waiveTill = new List<int>(); }
            if (w.waiveSay == null) w.waiveSay = new List<int>();
            int now = Find.TickManager.TicksGame;
            for (int i = w.waiveIds.Count - 1; i >= 0; i--)
                if (i >= w.waiveTill.Count || w.waiveTill[i] < now) { w.waiveIds.RemoveAt(i); if (i < w.waiveTill.Count) w.waiveTill.RemoveAt(i); }
            w.waiveIds.Add(r.thingIDNumber); w.waiveTill.Add(now + WaiveDays * 60000);
            if (!w.waiveSay.Contains(r.thingIDNumber)) w.waiveSay.Add(r.thingIDNumber);
            Messages.Message((bar != null ? bar.Label : "The bar") + " has let " + r.LabelShort + " off this season's interest on their tab. Word of it will reach them: they will be back sooner this season, and will say so.", bar != null ? new LookTargets(bar) : LookTargets.Invalid, MessageTypeDefOf.PositiveEvent, false);
        }

        // True once, at the first visit after a waiver: the review says so.
        public static bool ThankWaived(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || w.waiveSay == null) return false;
            return w.waiveSay.Remove(p.thingIDNumber);
        }

        // THE REMINDER (remIds, remTicks; Reminded, ReminderFor, ReminderLine, SendReminder; a button in the ledger).
        // Ten days into an unpaid tab the bar may send its regular a polite note, for ten silver to the runner.
        // For the next five days that regular comes with the first party of their people to visit, however lately
        // they were in, and settles as any regular does on coming; the tab is not written off while the note is
        // out. Nobody takes offence. One note a tab; the ledger offers the longest-standing one first.
        public const int ReminderAfter = 10, ReminderSilver = 10, ReminderDays = 5;

        public static bool Reminded(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || w.remIds == null) return false;
            int at = w.remIds.IndexOf(p.thingIDNumber);
            return at >= 0 && at < w.remTicks.Count && Find.TickManager.TicksGame - w.remTicks[at] < ReminderDays * 60000;
        }

        // The regular the note would go to: the one whose tab has stood longest past ten days, not yet written to.
        public static Pawn ReminderFor()
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return null;
            Tidy(w);
            int now = Find.TickManager.TicksGame;
            Pawn best = null; int bestSeen = int.MaxValue;
            for (int i = 0; i < w.regulars.Count; i++)
            {
                Pawn r = w.regulars[i];
                if (r == null || r.Spawned || w.regularTab[i] <= 0 || now - w.regularSeen[i] < ReminderAfter * 60000) continue;
                if (w.remIds != null && w.remIds.Contains(r.thingIDNumber)) continue;
                if (w.regularSeen[i] < bestSeen) { best = r; bestSeen = w.regularSeen[i]; }
            }
            return best;
        }

        public static string ReminderLine()
        {
            Pawn r = ReminderFor();
            return r == null ? null : "Send " + r.LabelShort + " a polite note about their tab of " + Tab(r) + " silver (" + ReminderSilver + " silver for the runner)";
        }

        public static void SendReminder(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            Pawn r = ReminderFor();
            if (w == null || r == null || bar == null || !bar.Spawned) return;
            if (!Rival.Spend(bar.Map, ReminderSilver))
            {
                Messages.Message("There is not " + ReminderSilver + " silver lying unforbidden on this map for the runner.", new LookTargets(bar), MessageTypeDefOf.RejectInput, false);
                return;
            }
            if (w.remIds == null) { w.remIds = new List<int>(); w.remTicks = new List<int>(); }
            // old notes are cleared out as new ones go: a tab opened afresh may be written about again
            for (int i = w.remIds.Count - 1; i >= 0; i--)
                if (i >= w.remTicks.Count || Find.TickManager.TicksGame - w.remTicks[i] > 30 * 60000) { w.remIds.RemoveAt(i); if (i < w.remTicks.Count) w.remTicks.RemoveAt(i); }
            w.remIds.Add(r.thingIDNumber); w.remTicks.Add(Find.TickManager.TicksGame);
            string news = null;
            try { news = RunnerNews(w); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the runner's news: " + e, 81241146); }
            Messages.Message("A runner has gone to " + r.LabelShort + " with a polite note from " + bar.Label + " about the tab. They will come with the next of their people to visit, in the next " + ReminderDays + " days, and settle. No offence is taken." + (news != null ? " " + news : ""), new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
        }

        // THE RUNNER'S NEWS (backlog 57, cloud bar round, 13 Dec; newsTaste, newsDay; NewsTaste, NewsLine; Diners.Taste;
        // the catch board's Lines). The runner who carries the note comes back with word of the town: everyone is talking
        // of one kind of dish, and tomorrow the diners who would eat anything will want that, so it is the likeliest order
        // of the day. It goes up on the catch board until the day is over, so the kitchen has the night to make it. One
        // piece of news at a time: a second note before the day replaces it.
        static readonly int[] newsKinds = { Diners.Raw, Diners.Fried, Diners.Grilled, Diners.Stew, Diners.Grand };
        static readonly float[] newsWeights = { 3f, 2f, 2f, 2f, 1f };

        static string RunnerNews(BarWorld w)
        {
            float sum = 0f; for (int i = 0; i < newsWeights.Length; i++) sum += newsWeights[i];
            float roll = Rand.Value * sum; int pick = newsKinds[0];
            for (int i = 0; i < newsKinds.Length; i++) { roll -= newsWeights[i]; if (roll <= 0f) { pick = newsKinds[i]; break; } }
            w.newsTaste = pick;
            w.newsDay = GenDate.DaysPassed + 1;
            BarRunnerGossip.Rolled(w);         // THE RUNNER GETS IT WRONG (BarRunnerGossip.cs, backlog 316): one in ten is only gossip
            return "The runner came back with word of the town: everybody is talking of " + Diners.TasteLabel(pick) + ", and tomorrow those who would eat anything will want it. It is on the catch board.";
        }

        // The kind the town is hungry for today, or -1.
        public static int NewsTaste()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.newsTaste <= Diners.Any || w.newsDay != GenDate.DaysPassed || BarRunnerGossip.Gossip(w)) return -1;
            return w.newsTaste;
        }

        // For the catch board, the day before and the day itself; null otherwise.
        public static string NewsLine()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.newsTaste <= Diners.Any) return null;
            int today = GenDate.DaysPassed;
            if (w.newsDay == today + 1) return "WORD OF THE TOWN (the runner's): tomorrow everybody wants " + Diners.TasteLabel(w.newsTaste) + "; the diners who would eat anything will ask for it.";
            if (w.newsDay == today) return "WORD OF THE TOWN (the runner's): today everybody wants " + Diners.TasteLabel(w.newsTaste) + "; the diners who would eat anything are asking for it.";
            return BarRunnerGossip.Line(w);      // THE RUNNER GETS IT WRONG (backlog 316)
        }

        // PAID BY POST (backlog 58, cloud bar round, 13 Dec; Posting, PostFor; the bar's PostTick and postPaid,
        // postSilver). A regular who was sent the note and could not come in its five days sends the silver instead, by
        // the next trader of their people: for PostDays more the tab is not written off, and if a trade caravan of their
        // faction comes to a map with an open bar in that time, the tab is settled from it, less a tenth for the trader's
        // trouble, with a message. The note is then spent. If no trader comes, the tab goes the way of any other.
        public const int PostDays = 10;

        public static bool Posting(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || w.remIds == null) return false;
            int at = w.remIds.IndexOf(p.thingIDNumber);
            if (at < 0 || at >= w.remTicks.Count) return false;
            int age = Find.TickManager.TicksGame - w.remTicks[at];
            return age >= ReminderDays * 60000 && age < (ReminderDays + PostDays) * 60000 && Tab(p) > 0;
        }

        // the posting regular whose people have a trade caravan on this map now, or null; the note is spent on them
        public static Pawn PostFor(Map map)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || map == null || w.remIds == null) return null;
            Tidy(w);
            for (int i = 0; i < w.regulars.Count; i++)
            {
                Pawn r = w.regulars[i];
                if (r == null || r.Spawned || r.Faction == null || !Posting(r)) continue;
                foreach (Lord lord in map.lordManager.lords)
                {
                    if (lord == null || !(lord.LordJob is LordJob_TradeWithColony) || lord.faction != r.Faction || lord.ownedPawns.Count == 0) continue;
                    int at = w.remIds.IndexOf(r.thingIDNumber);
                    if (at >= 0) { w.remIds.RemoveAt(at); if (at < w.remTicks.Count) w.remTicks.RemoveAt(at); }
                    return r;
                }
            }
            return null;
        }

        // MAKING IT RIGHT (rightIds, rightRuns, debtIds, debtAmts, houseFriends; MakingRight from the bar's Finished;
        // HouseFriend). A regular who pays in advance and gives five stars three visits running offers to pay back
        // what was written off (fifty silver where the sum was never noted). The player chooses in a box. Taken:
        // the silver is paid to the bar, the written-off total falls by it, and they may run a tab again. Waved
        // away: they may run a tab again all the same, and are a friend of the house from then on, which is worth
        // a fifth more on every tip they leave and a line in their reviews.
        public static bool HouseFriend(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            return w != null && p != null && w.houseFriends != null && w.houseFriends.Contains(p.thingIDNumber);
        }

        public static void MakingRight(Pawn p, float stars, Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || bar == null || !CashOnly(p)) return;
            if (w.rightIds == null) { w.rightIds = new List<int>(); w.rightRuns = new List<int>(); }
            int id = p.thingIDNumber;
            int at = w.rightIds.IndexOf(id);
            if (at < 0) { w.rightIds.Add(id); w.rightRuns.Add(0); at = w.rightIds.Count - 1; }
            if (stars < 5f) { w.rightRuns[at] = 0; return; }
            w.rightRuns[at]++;
            if (w.rightRuns[at] < 3) return;
            w.rightIds.RemoveAt(at); w.rightRuns.RemoveAt(at);
            int dAt = w.debtIds == null ? -1 : w.debtIds.IndexOf(id);
            int owed = dAt >= 0 ? Math.Max(1, w.debtAmts[dAt]) : 50;
            string name = p.LabelShort, barName = bar.Label;
            Action take = delegate
            {
                BarWorld tw = BarWorld.Get;
                if (tw == null) return;
                if (tw.cashOnly != null) tw.cashOnly.Remove(p);
                tw.writtenOff = Math.Max(0, tw.writtenOff - owed);
                int k = tw.debtIds == null ? -1 : tw.debtIds.IndexOf(id);
                if (k >= 0) { tw.debtIds.RemoveAt(k); tw.debtAmts.RemoveAt(k); }
                if (bar.Spawned) bar.FeudGift(owed);
                Messages.Message(name + " has paid back the " + owed + " silver written off at " + barName + ". The slate is clean, and they may run a tab again.", MessageTypeDefOf.PositiveEvent, false);
            };
            Action wave = delegate
            {
                BarWorld tw = BarWorld.Get;
                if (tw == null) return;
                if (tw.cashOnly != null) tw.cashOnly.Remove(p);
                int k = tw.debtIds == null ? -1 : tw.debtIds.IndexOf(id);
                if (k >= 0) { tw.debtIds.RemoveAt(k); tw.debtAmts.RemoveAt(k); }
                if (tw.houseFriends == null) tw.houseFriends = new List<int>();
                if (!tw.houseFriends.Contains(id)) tw.houseFriends.Add(id);
                Messages.Message(name + "'s silver was waved away at " + barName + ". They will not forget it: a friend of the house from now on, and a fifth more on every tip.", MessageTypeDefOf.PositiveEvent, false);
            };
            Find.WindowStack.Add(new Dialog_MessageBox(
                name + " has eaten at " + barName + " three times running and given five stars each time, paying in advance as they must since their tab was written off.\n\nTonight they put " + owed + " silver on the counter: what they owed, and they would like to make it right.",
                "Take the silver", take, "Wave it away", wave, "Making it right"));
        }

        public static bool CashOnly(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            return w != null && p != null && w.cashOnly != null && w.cashOnly.Contains(p);
        }

        public static string DebtLine()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || (w.writtenOff <= 0 && (w.cashOnly == null || w.cashOnly.Count == 0))) return null;
            string names = "";
            if (w.cashOnly != null)
                for (int i = 0; i < w.cashOnly.Count; i++)
                    if (w.cashOnly[i] != null && w.regulars.Contains(w.cashOnly[i])) names += (names.Length > 0 ? ", " : "") + w.cashOnly[i].LabelShort;
            return "Written off on tabs: " + w.writtenOff + " silver." + (names.Length > 0 ? " Paying in advance now: " + names + "." : "");
        }

        // What this regular owes on their tab; and the tab changed by so much (a negative number pays it down).
        public static int Tab(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null) return 0;
            Tidy(w);
            int at = w.regulars.IndexOf(p);
            return at < 0 ? 0 : w.regularTab[at];
        }

        // THE SLATE ON THE WALL (backlog 59, cloud bar round, 13 Dec; OS_TabSlate, CompTabSlate; the bar's SlateTick and
        // its tip). The running tabs, largest first, as the slate shows them: up to n of them, those owing nothing left off.
        public static List<Pawn> TopTabs(int n)
        {
            var list = new List<Pawn>();
            BarWorld w = BarWorld.Get;
            if (w == null) return list;
            Tidy(w);
            var idx = new List<int>();
            for (int i = 0; i < w.regulars.Count; i++) if (w.regulars[i] != null && i < w.regularTab.Count && w.regularTab[i] > 0) idx.Add(i);
            idx.Sort(delegate(int a, int b) { return w.regularTab[b].CompareTo(w.regularTab[a]); });
            for (int k = 0; k < idx.Count && k < n; k++) list.Add(w.regulars[idx[k]]);
            return list;
        }

        public static void AddTab(Pawn p, int silver)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null) return;
            Tidy(w);
            int at = w.regulars.IndexOf(p);
            if (at >= 0) w.regularTab[at] = Math.Max(0, w.regularTab[at] + silver);
        }

        // What the regulars now on this map owe between them.
        public static int TabHere(Map map)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || map == null) return 0;
            Tidy(w);
            int n = 0;
            for (int i = 0; i < w.regulars.Count; i++)
                if (w.regulars[i] != null && w.regulars[i].Spawned && w.regulars[i].Map == map) n += w.regularTab[i];
            return n;
        }

        // CALLING IN THE TABS. Every regular on the bar's map pays what they owe, now and without the fifth more
        // they would have added of their own accord. One in five takes offence at being asked and is a regular no
        // longer. The answer is the silver brought in.
        public static int CallIn(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || bar == null || !bar.Spawned) return 0;
            Tidy(w);
            int total = 0, offended = 0;
            for (int i = w.regulars.Count - 1; i >= 0; i--)
            {
                Pawn r = w.regulars[i];
                if (r == null || !r.Spawned || r.Map != bar.Map || w.regularTab[i] <= 0) continue;
                total += w.regularTab[i];
                w.regularTab[i] = 0;
                if (!Rand.Chance(0.2f)) continue;
                offended++;
                w.regulars.RemoveAt(i); w.regularSeen.RemoveAt(i); w.regularUsual.RemoveAt(i); w.regularTab.RemoveAt(i);
                Keep(r, false);
                Messages.Message(r.LabelShort + " paid, and took it badly to be asked. They were a regular at the bar; they will not be back.", new LookTargets(r), MessageTypeDefOf.NegativeEvent, false);
            }
            if (total > 0)
            {
                bar.FeudGift(total);
                Messages.Message("The tabs are called in at " + bar.Label + ": " + total + " silver paid on the spot" + (offended == 0 ? ", and nobody minded." : "."), new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
            }
            return total;
        }

        public static int TabTotal()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.regularTab == null) return 0;
            int n = 0;
            for (int i = 0; i < w.regularTab.Count; i++) n += w.regularTab[i];
            return n;
        }

        // The dish this regular always has: the one that won them over. Null for anybody else, or if it is not known.
        public static ThingDef Usual(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || w.regularUsual == null) return null;
            int at = w.regulars.IndexOf(p);
            if (at < 0 || at >= w.regularUsual.Count || w.regularUsual[at].NullOrEmpty()) return null;
            return DefDatabase<ThingDef>.GetNamedSilentFail(w.regularUsual[at]);
        }

        // CEREMONY FOR REGULARS (SushiBar.cs, BeginCeremony): has this regular been given the tea ceremony?
        public static bool TeaHonoured(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            return w != null && p != null && w.teaHonoured != null && w.teaHonoured.Contains(p.thingIDNumber);
        }

        // One more visit with a tea set in reach. True on the fifth and every later one until the ceremony is given.
        public static bool TeaVisit(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || !Is(p) || TeaHonoured(p)) return false;
            if (w.teaIds == null) { w.teaIds = new List<int>(); w.teaVisits = new List<int>(); }
            int at = w.teaIds.IndexOf(p.thingIDNumber);
            if (at < 0) { w.teaIds.Add(p.thingIDNumber); w.teaVisits.Add(0); at = w.teaIds.Count - 1; }
            w.teaVisits[at]++;
            return w.teaVisits[at] >= 5;
        }

        public static void TeaGiven(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null) return;
            if (w.teaHonoured == null) w.teaHonoured = new List<int>();
            if (!w.teaHonoured.Contains(p.thingIDNumber)) w.teaHonoured.Add(p.thingIDNumber);
            int at = w.teaIds == null ? -1 : w.teaIds.IndexOf(p.thingIDNumber);
            if (at >= 0) { w.teaIds.RemoveAt(at); w.teaVisits.RemoveAt(at); }
        }

        // LAST OF THE SEASON (SushiBar.cs, Finished): this regular's usual from now on. False if they are not one.
        public static bool SetUsual(Pawn p, ThingDef dish)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || dish == null || w.regulars == null) return false;
            int at = w.regulars.IndexOf(p);
            if (at < 0) return false;
            if (w.regularUsual == null) w.regularUsual = new List<string>();
            while (w.regularUsual.Count <= at) w.regularUsual.Add("");
            if (w.regularUsual[at] == dish.defName) return false;
            w.regularUsual[at] = dish.defName;
            try                                                     // KEPT FOR NEXT YEAR: when it was set
            {
                if (w.usualSince == null) w.usualSince = new List<string>();
                string pre = p.thingIDNumber + ":";
                w.usualSince.RemoveAll(delegate(string e) { return e != null && e.StartsWith(pre); });
                Map m = p.MapHeld ?? Find.AnyPlayerHomeMap;
                if (m != null) w.usualSince.Add(pre + GenLocalDate.Year(m));
                while (w.usualSince.Count > 80) w.usualSince.RemoveAt(0);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] noting when a usual was set: " + e, 81241034); }
            return true;
        }

        // KEPT FOR NEXT YEAR (backlog 30, cloud bar round, 13 Dec): the year this regular's usual was set, or -1 if not noted
        // (a usual set before this was kept counts as set long ago).
        public static int UsualSince(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || w.usualSince == null) return -1;
            string pre = p.thingIDNumber + ":";
            for (int i = 0; i < w.usualSince.Count; i++)
            {
                int y;
                if (w.usualSince[i] != null && w.usualSince[i].StartsWith(pre) && int.TryParse(w.usualSince[i].Substring(pre.Length), out y)) return y;
            }
            return -1;
        }

        // The world is asked to keep this person whatever happens (by name, so that a game without the list still builds).
        public static void Keep(Pawn p, bool keep)
        {
            try
            {
                WorldPawns wp = Find.WorldPawns;
                if (wp == null) return;
                HashSet<Pawn> kept = null;
                PropertyInfo prop = AccessTools.Property(typeof(WorldPawns), "ForcefullyKeptPawns");
                if (prop != null) kept = prop.GetValue(wp, null) as HashSet<Pawn>;
                if (kept == null)
                {
                    FieldInfo f = AccessTools.Field(typeof(WorldPawns), "pawnsForcefullyKeptAsWorldPawns");
                    if (f != null) kept = f.GetValue(wp) as HashSet<Pawn>;
                }
                if (kept == null) return;
                if (keep) kept.Add(p); else kept.Remove(p);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] keeping a regular: " + e, 81223381); }
        }

        // After a review. Five stars may make a regular; a bad meal loses one.
        public static void Reviewed(Building_SushiBar bar, Pawn diner, float stars) { Reviewed(bar, diner, stars, null); }

        // dish: what they ate, or null if they ate nothing.
        public static void Reviewed(Building_SushiBar bar, Pawn diner, float stars, ThingDef dish)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || diner == null) return;
            Tidy(w);
            int at = w.regulars.IndexOf(diner);
            if (at >= 0)
            {
                w.regularSeen[at] = Find.TickManager.TicksGame;
                // a regular from before the bar kept note of such things: the first dish they love is their usual
                if (dish != null && stars >= 4.5f && w.regularUsual[at].NullOrEmpty()) w.regularUsual[at] = dish.defName;
                if (stars <= 2f && !(w.lifers != null && w.lifers.Contains(diner)))
                {
                    int lost = w.regularTab[at];
                    w.regulars.RemoveAt(at); w.regularSeen.RemoveAt(at); w.regularUsual.RemoveAt(at); w.regularTab.RemoveAt(at);
                    if (lost > 0) Messages.Message(diner.LabelShort + " owed the bar " + lost + " silver on their tab. It will not be paid now.", new LookTargets(bar), MessageTypeDefOf.NegativeEvent, false);
                    Keep(diner, false);
                    Messages.Message(diner.LabelShort + " was a regular at the bar. After today they will not be back.", new LookTargets(bar), MessageTypeDefOf.NegativeEvent, false);
                }
                else if (stars >= 4f) bar.nextDiners = Math.Min(bar.nextDiners, Find.TickManager.TicksGame + 30000);      // they tell their friends
                return;
            }
            // one who watched a regular met at the door wants to be one: less will do, and it is certain
            bool keen = bar != null && (bar.SawGreeting(diner) || bar.SawKeptCard());      // THE CARD KEPT BACK (backlog 320): or saw a kept card shown
            bool friendOrder = bar != null && bar.FriendOrdered(diner, dish);       // A FRIEND'S FIRST ORDER: five stars for the usual is enough
            bool brought = bar != null && bar.HouseGuestDone(diner);                // THE FRIEND BRINGS A GUEST: four stars is enough, and certain
            if (brought && stars >= 4f && w.regulars.Count < MostNow)
            {
                w.regulars.Add(diner); w.regularSeen.Add(Find.TickManager.TicksGame); w.regularUsual.Add(dish == null ? "" : dish.defName); w.regularTab.Add(0);
                Keep(diner, true);
                bar.houseGuestsWon++;
                Messages.Message(diner.LabelShort + " came as the guest of a friend of the house, and liked it: the bar has a new regular (" + Diners.Describe(diner) + ")." + (dish == null ? "" : " The " + dish.label + " is their usual, as it is their friend's."), new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            if (stars < (keen ? 4.5f : 5f) || w.regulars.Count >= MostNow || (!keen && !friendOrder && !Rand.Chance(0.5f))) return;
            w.regulars.Add(diner); w.regularSeen.Add(Find.TickManager.TicksGame); w.regularUsual.Add(dish == null ? "" : dish.defName); w.regularTab.Add(0);
            Keep(diner, true);
            Messages.Message(diner.LabelShort + " says they will be back: the bar has a new regular (" + Diners.Describe(diner) + ")." + (dish == null ? "" : " From now on the " + dish.label + " is their usual."), new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE LOYALTY CARD. One more stamp for this regular; the answer is how many plates that makes. The cards of
        // those who are regulars no longer are thrown away.
        public const int CardFull = 10;

        // The cards on the ledger: one row for each regular, read and never changed. Each row is the name,
        // the usual, the stamps on the card, the tab, the kept bottle and the birthday, as words ready to
        // be drawn in the ledger's table. Whoever owes most comes first, then whoever has most stamps.
        // SORT THE CARDS: the ledger may ask for another order, by the column clicked (0 name, 1 usual, 2 most
        // stamps, 3 biggest tab, 4 kept bottles first, 5 next birthday counted on from today); -1 is the order above.
        public static List<string[]> Cards() { return Cards(-1, 0); }

        public static List<string[]> Cards(int sort, int today) { return Cards(sort, today, null); }

        // whoOut, if given, is filled with the regulars in the same order as the rows
        public static List<string[]> Cards(int sort, int today, List<Pawn> whoOut)
        {
            var rows = new List<string[]>();
            BarWorld w = BarWorld.Get;
            if (w == null || w.regulars == null) return rows;
            var who = new List<Pawn>();
            for (int i = 0; i < w.regulars.Count; i++) if (w.regulars[i] != null) who.Add(w.regulars[i]);
            who.Sort(delegate(Pawn a, Pawn b)
            {
                int by = 0;
                if (sort == 0) by = string.Compare(a.LabelShortCap, b.LabelShortCap, StringComparison.OrdinalIgnoreCase);
                else if (sort == 1)
                {
                    ThingDef ua = Usual(a), ub = Usual(b);
                    by = string.Compare(ua == null ? "~" : ua.label, ub == null ? "~" : ub.label, StringComparison.OrdinalIgnoreCase);
                }
                else if (sort == 2) by = StampsOn(b).CompareTo(StampsOn(a));
                else if (sort == 4) by = (HasBottle(b) ? 1 : 0).CompareTo(HasBottle(a) ? 1 : 0);
                else if (sort == 5)
                {
                    int da = ((BirthdayOf(a) - today) % 60 + 60) % 60, db = ((BirthdayOf(b) - today) % 60 + 60) % 60;
                    by = da.CompareTo(db);
                }
                if (by != 0) return by;
                int byTab = Tab(b).CompareTo(Tab(a));
                if (byTab != 0) return byTab;
                return StampsOn(b).CompareTo(StampsOn(a));
            });
            if (whoOut != null) { whoOut.Clear(); whoOut.AddRange(who); }
            for (int i = 0; i < who.Count; i++)
            {
                Pawn p = who[i];
                ThingDef usual = Usual(p);
                int tab = Tab(p);
                int born = BirthdayOf(p);
                rows.Add(new string[]
                {
                    p.LabelShortCap + (Curious(p) ? " (written to)" : Lapsed(p) ? " (lapsed)" : TeaHonoured(p) ? " (own cup)" : ""),      // THEIR OWN CUP (backlog 41)
                    usual != null ? usual.label : "none yet",
                    Gold(p) ? "gold, " + StampsOn(p) : StampsOn(p) + " of " + CardFull,
                    CashOnly(p) ? "pays first" : (tab > 0 ? tab + " silver" : "clear"),
                    HasBottle(p) ? "kept" : "-",
                    born >= 0 ? "day " + (born + 1) : "-"
                });
            }
            return rows;
        }

        // The gold card. A regular who has filled three cards holds one: they have the next seat ahead of
        // any queue, and once a season one of the party they came with is a friend of means, who dines
        // as a magnate does for good (BarWorld.magnateIds, read by Diners.Purse).
        public const int GoldAt = CardFull * 3, GoldGuestEvery = 15 * 60000, MagnatesKept = 12;

        public static bool Gold(Pawn p) { return p != null && StampsOn(p) >= GoldAt && Is(p); }

        // A gold-card regular has sat down. If a season has passed since they last did so, one of their
        // party is the friend they have brought: given back here, already marked as a magnate, or null.
        public static Pawn GoldGuest(Pawn regular)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || !Gold(regular)) return null;
            if (w.goldIds == null) w.goldIds = new List<int>();
            if (w.goldTicks == null) w.goldTicks = new List<int>();
            if (w.magnateIds == null) w.magnateIds = new List<int>();
            while (w.goldTicks.Count < w.goldIds.Count) w.goldTicks.Add(0);
            int now = Find.TickManager.TicksGame;
            int at = w.goldIds.IndexOf(regular.thingIDNumber);
            if (at >= 0 && now - w.goldTicks[at] < GoldGuestEvery) return null;
            Lord lord = regular.GetLord();
            if (lord == null) return null;
            Pawn friend = null;
            for (int k = 0; k < lord.ownedPawns.Count; k++)
            {
                Pawn f = lord.ownedPawns[k];
                if (f == null || f == regular || !f.Spawned || f.Downed || !f.RaceProps.Humanlike || !BarMap.IsGuest(f)) continue;
                if (Is(f) || Critic.Is(f) || Diners.Purse(f) == Diners.Magnate || f.jobs == null || f.jobs.curDriver is JobDriver_DineAtBar) continue;
                friend = f;
                break;
            }
            if (friend == null) return null;
            if (at < 0) { w.goldIds.Add(regular.thingIDNumber); w.goldTicks.Add(now); }
            else w.goldTicks[at] = now;
            w.magnateIds.Add(friend.thingIDNumber);
            while (w.magnateIds.Count > MagnatesKept) w.magnateIds.RemoveAt(0);
            return friend;
        }

        // How many stamps are on a regular's card now, without stamping it.
        public static int StampsOn(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || w.cardOf == null || w.cardStamps == null) return 0;
            int at = w.cardOf.IndexOf(p);
            return at >= 0 && at < w.cardStamps.Count ? w.cardStamps[at] : 0;
        }

        public static int Stamp(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || !w.regulars.Contains(p)) return 0;
            if (w.cardOf == null) w.cardOf = new List<Pawn>();
            if (w.cardStamps == null) w.cardStamps = new List<int>();
            while (w.cardStamps.Count < w.cardOf.Count) w.cardStamps.Add(0);
            while (w.cardStamps.Count > w.cardOf.Count) w.cardStamps.RemoveAt(w.cardStamps.Count - 1);
            for (int i = w.cardOf.Count - 1; i >= 0; i--)
                if (w.cardOf[i] == null || !w.regulars.Contains(w.cardOf[i])) { w.cardOf.RemoveAt(i); w.cardStamps.RemoveAt(i); }
            int at = w.cardOf.IndexOf(p);
            if (at < 0) { w.cardOf.Add(p); w.cardStamps.Add(1); return 1; }
            w.cardStamps[at]++;
            return w.cardStamps[at];
        }

        // The kept bottle: a regular's own sake behind the bar. Whoever is no longer a regular loses theirs.
        public static bool HasBottle(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null) return false;
            if (w.bottleKeepers == null) w.bottleKeepers = new List<Pawn>();
            BottleSync(w);
            for (int i = w.bottleKeepers.Count - 1; i >= 0; i--)
                if (w.bottleKeepers[i] == null || !w.regulars.Contains(w.bottleKeepers[i])) DropBottle(w, i);
            return w.bottleKeepers.Contains(p);
        }

        public static void KeepBottle(Pawn p, bool keep)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null) return;
            if (w.bottleKeepers == null) w.bottleKeepers = new List<Pawn>();
            BottleSync(w);
            if (keep) { if (!w.bottleKeepers.Contains(p) && w.regulars.Contains(p)) { w.bottleKeepers.Add(p); w.bottleLeft.Add(BottlePours); w.bottlePoured.Add(Find.TickManager.TicksGame); w.bottleWord.Add(-1); } }
            else
            {
                int at = w.bottleKeepers.IndexOf(p);
                if (at >= 0) DropBottle(w, at);
            }
        }

        // NAME TAGS ON THE BOTTLES: a kept bottle holds eight pours. The two lists are kept the same length; a bottle
        // from before the pours were counted is taken to be half full.
        public const int BottlePours = 8;
        static void BottleSync(BarWorld w)
        {
            if (w.bottleKeepers == null) w.bottleKeepers = new List<Pawn>();
            if (w.bottleLeft == null) w.bottleLeft = new List<int>();
            while (w.bottleLeft.Count < w.bottleKeepers.Count) w.bottleLeft.Add(BottlePours / 2);
            while (w.bottleLeft.Count > w.bottleKeepers.Count) w.bottleLeft.RemoveAt(w.bottleLeft.Count - 1);
            if (w.bottlePoured == null) w.bottlePoured = new List<int>();
            if (w.bottleWord == null) w.bottleWord = new List<int>();
            while (w.bottlePoured.Count < w.bottleKeepers.Count) w.bottlePoured.Add(Find.TickManager.TicksGame);       // DUSTY BOTTLE: older bottles count from now
            while (w.bottlePoured.Count > w.bottleKeepers.Count) w.bottlePoured.RemoveAt(w.bottlePoured.Count - 1);
            while (w.bottleWord.Count < w.bottleKeepers.Count) w.bottleWord.Add(-1);
            while (w.bottleWord.Count > w.bottleKeepers.Count) w.bottleWord.RemoveAt(w.bottleWord.Count - 1);
        }

        static void DropBottle(BarWorld w, int at)
        {
            w.bottleKeepers.RemoveAt(at);
            if (at < w.bottleLeft.Count) w.bottleLeft.RemoveAt(at);
            if (w.bottlePoured != null && at < w.bottlePoured.Count) w.bottlePoured.RemoveAt(at);
            if (w.bottleWord != null && at < w.bottleWord.Count) w.bottleWord.RemoveAt(at);
        }

        // DUSTY BOTTLE: a kept bottle not poured from for a quadrum gathers dust; its keeper is sent word, and comes
        // within a few days or gives it up to the house (the bar that sent word takes its pours as house cups).
        public const int DustyDays = 15, DustyAnswerDays = 3;

        public static bool Dusty(int at)
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return false;
            BottleSync(w);
            return at >= 0 && at < w.bottlePoured.Count && Find.TickManager.TicksGame - w.bottlePoured[at] >= DustyDays * 60000;
        }

        public static void Dust(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || bar == null || !bar.Spawned) return;
            BottleSync(w);
            int now = Find.TickManager.TicksGame;
            for (int i = w.bottleKeepers.Count - 1; i >= 0; i--)
            {
                Pawn p = w.bottleKeepers[i];
                if (p == null) continue;
                if (now - w.bottlePoured[i] < DustyDays * 60000) continue;
                if (w.bottleWord[i] < 0)
                {
                    w.bottleWord[i] = now;
                    Messages.Message(p.LabelShort + "'s bottle behind the bar has not been poured from in a quadrum and is gathering dust. Word has been sent to them: they have a few days to come for it, or it goes to the house.", new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                if (now - w.bottleWord[i] > DustyAnswerDays * 60000)
                {
                    int left = w.bottleLeft[i];
                    DropBottle(w, i);
                    bar.houseCups += left;
                    Messages.Message(p.LabelShort + " never came for their dusty bottle. It has been given up to the house: " + left + (left == 1 ? " cup" : " cups") + " added to " + bar.Label + "'s own bottle.", new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                if (!p.Dead && !p.Spawned && bar.open && bar.Hours && Regulars.Bring(bar, p))
                {
                    Poured(w, i);       // they came: the dust is wiped off
                    Messages.Message(p.LabelShort + " has come to " + bar.Label + " for their dusty bottle, and wiped it off.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        // DUSTY BOTTLE: a pour, or a refill, wipes the dust off
        static void Poured(BarWorld w, int at)
        {
            if (at < 0) return;
            w.bottlePoured[at] = Find.TickManager.TicksGame;
            w.bottleWord[at] = -1;
        }

        // One pour from this keeper's bottle; true if that was the last of it (the bottle is then gone).
        public static bool PourFromBottle(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null) return false;
            BottleSync(w);
            int at = w.bottleKeepers.IndexOf(p);
            if (at < 0) return false;
            w.bottleLeft[at]--;
            Poured(w, at);
            if (w.bottleLeft[at] > 0) return false;
            DropBottle(w, at);
            return true;
        }

        // REFILL (SushiBar.cs): pours left in this keeper's bottle (0: none kept)
        public static int BottleLeftOf(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null) return 0;
            BottleSync(w);
            int at = w.bottleKeepers.IndexOf(p);
            return at >= 0 ? w.bottleLeft[at] : 0;
        }

        // REFILL: the next bottle takes the old one's place on the shelf, full
        public static void RefillBottle(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null) return;
            BottleSync(w);
            int at = w.bottleKeepers.IndexOf(p);
            if (at >= 0) { w.bottleLeft[at] = BottlePours; Poured(w, at); }
        }

        public static int BottleLeft(int at)
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return 0;
            BottleSync(w);
            return at >= 0 && at < w.bottleLeft.Count ? w.bottleLeft[at] : 0;
        }

        public static int Bottles()
        {
            BarWorld w = BarWorld.Get;
            return w == null || w.bottleKeepers == null ? 0 : w.bottleKeepers.Count;
        }

        // The day of the year (0 to 59) a regular keeps as their birthday at the bar. It is made from who they are,
        // so it needs no keeping and is the same every year.
        public static int BirthdayOf(Pawn p) { return p == null ? -1 : Math.Abs(p.thingIDNumber) % 60; }

        // The regular out in the world whose birthday falls on this day, if any.
        public static Pawn BirthdayToday(int dayOfYear)
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return null;
            Tidy(w);
            for (int i = 0; i < w.regulars.Count; i++)
            {
                Pawn r = w.regulars[i];
                if (r == null || r.Spawned || r.Downed || !Find.WorldPawns.Contains(r)) continue;
                if (BirthdayOf(r) == dayOfYear) return r;
            }
            return null;
        }

        // The regular walks in with whoever is visiting (their own people first). False if nobody is.
        public static bool Bring(Building_SushiBar bar, Pawn r)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || r == null || bar == null || !bar.Spawned || r.Spawned) return false;
            // only a guest resting in the world: never a colonist, a prisoner, a captive, or anyone travelling with a caravan
            if (r.Faction == Faction.OfPlayer || r.IsPrisoner || r.Dead || r.Destroyed || !Find.WorldPawns.Contains(r) || r.GetCaravan() != null) return false;
            Map map = bar.Map;
            Pawn friend = null;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int k = 0; k < all.Count; k++)
            {
                if (!BarMap.IsGuest(all[k]) || all[k].GetLord() == null) continue;
                if (friend == null) friend = all[k];
                if (all[k].Faction == r.Faction) { friend = all[k]; break; }
            }
            if (friend == null) return false;
            IntVec3 at;
            if (!CellFinder.TryFindRandomCellNear(friend.Position, map, 4, delegate(IntVec3 c) { return c.Standable(map) && !c.Fogged(map); }, out at)) at = friend.Position;
            GenSpawn.Spawn(r, at, map);
            friend.GetLord().AddPawn(r);
            int idx = w.regulars.IndexOf(r);
            if (idx >= 0) w.regularSeen[idx] = Find.TickManager.TicksGame;
            return true;
        }

        // Made a regular outright (a followers' night does this for one of the following). False if they are one
        // already or the book is full.
        public static bool Welcome(Building_SushiBar bar, Pawn diner, ThingDef dish)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || diner == null || w.regulars.Contains(diner) || w.regulars.Count >= MostNow) return false;
            w.regulars.Add(diner); w.regularSeen.Add(Find.TickManager.TicksGame); w.regularUsual.Add(dish == null ? "" : dish.defName); w.regularTab.Add(0);
            Keep(diner, true);
            Messages.Message(diner.LabelShort + ", one of the following of " + (bar == null ? "the bar" : bar.Label) + ", was made much of on its followers' night and is a regular from now on (" + Diners.Describe(diner) + ")."
                + (dish == null ? "" : " The " + dish.label + " is their usual."), bar == null ? LookTargets.Invalid : new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // SEEING THEM OUT: this regular will come back sooner by so many ticks.
        public static void Sooner(Pawn p, int ticks)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null) return;
            int at = w.regulars.IndexOf(p);
            if (at >= 0 && at < w.regularSeen.Count) w.regularSeen[at] -= ticks;
        }

        // THE COUPLE: two of the guests still at the bar after a wedding that went well are taken for the pair
        // and written into the regulars' book together (if there is room for both). False if no pair was found.
        public static bool Couple(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || bar == null || !bar.Spawned || w.regulars.Count + 2 > MostNow) return false;
            Pawn a = null, b = null;
            IReadOnlyList<Pawn> all = bar.Map.mapPawns.AllPawnsSpawned;
            for (int k = 0; k < all.Count && b == null; k++)
            {
                Pawn p = all[k];
                if (p == null || !BarMap.IsGuest(p) || !p.RaceProps.Humanlike || p.Downed || w.regulars.Contains(p)) continue;
                if (a == null) a = p;
                else if (p.Faction == a.Faction) b = p;
            }
            if (a == null || b == null) return false;
            int now = Find.TickManager.TicksGame;
            w.regulars.Add(a); w.regularSeen.Add(now); w.regularUsual.Add(""); w.regularTab.Add(0);
            w.regulars.Add(b); w.regularSeen.Add(now); w.regularUsual.Add(""); w.regularTab.Add(0);
            Keep(a, true); Keep(b, true);
            w.coupleA = a; w.coupleB = b;
            w.coupleChildMet = false;
            w.coupleDay = GenLocalDate.DayOfYear(bar.Map);
            w.coupleWed = GenDate.DaysPassed;
            w.coupleCalled = GenDate.DaysPassed;
            return true;
        }

        // The other half of the couple, if this is one of them and both are still in the book.
        public static Pawn OtherHalf(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || w.coupleA == null || w.coupleB == null) return null;
            if (!w.regulars.Contains(w.coupleA) || !w.regulars.Contains(w.coupleB)) return null;
            return p == w.coupleA ? w.coupleB : p == w.coupleB ? w.coupleA : null;
        }

        // One of those who came with this regular is won over too.
        public static void Befriend(Building_SushiBar bar, Pawn regular)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || regular == null || bar == null || !bar.Spawned || w.regulars.Count >= MostNow) return;
            Lord lord = regular.GetLord();
            if (lord == null) return;
            for (int k = 0; k < lord.ownedPawns.Count; k++)
            {
                Pawn f = lord.ownedPawns[k];
                if (f == null || f == regular || !f.Spawned || !f.RaceProps.Humanlike || w.regulars.Contains(f)) continue;
                w.regulars.Add(f); w.regularSeen.Add(Find.TickManager.TicksGame); w.regularUsual.Add(""); w.regularTab.Add(0);
                Keep(f, true);
                Messages.Message(f.LabelShort + " came with " + regular.LabelShort + " and has seen how the bar looks after its own: the bar has a new regular (" + Diners.Describe(f) + ").", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // Every so often while a bar is open and has stock: if people of a regular's faction are visiting and the
        // regular is out in the world, they walk in with them.
        // How long this regular stays away between visits to this bar, in ticks.
        public static int AwayFor(Pawn r, Building_SushiBar bar)
        {
            int away = HasBottle(r) ? Away * 2 / 3 : Away;                                  // a bottle waiting brings them back sooner
            if (bar != null && bar.GenerousTabs && !CashOnly(r)) away = away * 5 / 6;       // and so does room on a generous tab
            if (CleanSlate(r)) away = away * 2 / 3;                                         // THE CLEAN SLATE DRINK: and a cup stood them last settling up day
            if (Waived(r)) away = away * 2 / 3;                                             // INTEREST WAIVED: and so does a season let off
            return away;
        }

        // THE CARD IN THE HAND (backlog 64, cloud bar round, 13 Dec; BarWorld.cardIds, cardVisits, cardSpent, cardFirst,
        // cardLast, cardBest; CardNote in the bar's Finished after the review; Dialog_RegularCard, opened by clicking a
        // regular's row in the ledger's cards). Every plate a regular eats is noted on their card: a visit (a plate more
        // than half a day after the last), the silver it came to, on the tab or not, and the best stars they have given.
        public static void CardNote(Pawn p, float stars, int silver)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || !Is(p)) return;
            w.CardsTidy();
            int now = Find.TickManager.TicksGame;
            int at = w.cardIds.IndexOf(p.thingIDNumber);
            if (at < 0)
            {
                w.cardIds.Add(p.thingIDNumber); w.cardVisits.Add(0); w.cardSpent.Add(0); w.cardFirst.Add(now); w.cardLast.Add(-1); w.cardBest.Add(0f);
                at = w.cardIds.Count - 1;
            }
            if (w.cardLast[at] < 0 || now - w.cardLast[at] >= 30000) w.cardVisits[at]++;
            w.cardLast[at] = now;
            w.cardSpent[at] += Math.Max(0, silver);
            if (stars > w.cardBest[at]) w.cardBest[at] = stars;
            BarKeptCard.Noted(w, p, w.cardVisits[at]);      // THE CARD KEPT BACK (BarKeptCard.cs, backlog 320)
            // the cards of those who are regulars no longer are thrown away
            for (int i = w.cardIds.Count - 1; i >= 0; i--)
            {
                bool still = false;
                for (int k = 0; k < w.regulars.Count && !still; k++) if (w.regulars[k] != null && w.regulars[k].thingIDNumber == w.cardIds[i]) still = true;
                if (still) continue;
                w.cardIds.RemoveAt(i); w.cardVisits.RemoveAt(i); w.cardSpent.RemoveAt(i); w.cardFirst.RemoveAt(i); w.cardLast.RemoveAt(i); w.cardBest.RemoveAt(i);
            }
            BarKeptCard.Tidy(w);
        }

        // What the card says of them: visits, silver spent, best stars, the tick first noted (-1 if before the bar kept
        // cards). False if nothing has been noted yet.
        public static bool CardOf(Pawn p, out int visits, out int spent, out float best, out int first)
        {
            visits = 0; spent = 0; best = 0f; first = -1;
            BarWorld w = BarWorld.Get;
            if (w == null || p == null) return false;
            w.CardsTidy();
            int at = w.cardIds.IndexOf(p.thingIDNumber);
            if (at < 0) return false;
            visits = w.cardVisits[at]; spent = w.cardSpent[at]; best = w.cardBest[at]; first = w.cardFirst[at];
            return true;
        }

        // When they are next looked for at this bar, in words.
        public static string NextExpected(Pawn r, Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || r == null) return "-";
            if (r.Dead) return "not again";
            if (r.Spawned) return r.Map == (bar == null ? null : bar.Map) ? "here now" : "elsewhere just now";
            int at = w.regulars.IndexOf(r);
            if (at < 0 || at >= w.regularSeen.Count) return "-";
            int now = Find.TickManager.TicksGame;
            if (Curious(r)) return "whenever their people next come by: the note has gone, and they are curious";
            if (Lapsed(r)) return "nobody knows: they have been away " + ((now - w.regularSeen[at]) / 60000) + " days";
            if (Reminded(r)) return "with the next of their people to come by: the reminder has gone";
            if (bar != null && at < w.regularTab.Count && w.regularTab[at] > 0 && SettlingDay(bar.Map)) return "today, to settle up, if their people come";
            int due = w.regularSeen[at] + AwayFor(r, bar) - now;
            string who = r.Faction != null && r.Faction != Faction.OfPlayer ? " (" + r.Faction.Name + ")" : "";
            if (due <= 0) return "with the next of their people to come by" + who;
            int days = Mathf.Max(1, Mathf.CeilToInt(due / 60000f));
            return "in " + (days == 1 ? "a day" : days + " days") + " or so, with their people" + who;
        }

        public static void Arrive(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.regulars.Count == 0 || bar == null || !bar.Spawned) return;
            Tidy(w);
            int now = Find.TickManager.TicksGame;
            Map map = bar.Map;
            for (int i = 0; i < w.regulars.Count; i++)
            {
                Pawn r = w.regulars[i];
                int away = AwayFor(r, bar);
                if (r == null || r.Spawned || (now - w.regularSeen[i] < away && !Reminded(r) && !(w.regularTab[i] > 0 && SettlingDay(map)))) continue;       // (THE REMINDER brings them at once)
                if (r.Downed || !Find.WorldPawns.Contains(r)) continue;
                Pawn friend = null;
                IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                for (int k = 0; k < all.Count; k++)
                    if (BarMap.IsGuest(all[k]) && all[k].Faction == r.Faction) { friend = all[k]; break; }
                if (friend == null) continue;
                Lord lord = friend.GetLord();
                if (lord == null) continue;
                IntVec3 at;
                if (!CellFinder.TryFindRandomCellNear(friend.Position, map, 4, delegate(IntVec3 c) { return c.Standable(map) && !c.Fogged(map); }, out at)) at = friend.Position;
                GenSpawn.Spawn(r, at, map);
                lord.AddPawn(r);
                w.regularSeen[i] = now;
                Messages.Message(r.LabelShort + ", a regular at the bar, has come along with them.", new LookTargets(r), MessageTypeDefOf.PositiveEvent, false);
                return;                                 // one at a time
            }
        }
    }

    // A bar that is well known has rivals. Now and then one of them pays a visitor to sit down, eat, and complain: one
    // star whatever is served, and a review worth three. A host who is good with people (Social 8) can tell before the
    // plate goes out, and the bar can then show them the door, which the other diners rather enjoy.
    public static class Rival
    {
        public const int Weight = 3;
        public const int SpotSkill = 8;
        const int Day = 60000;

        public static bool Is(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            return w != null && p != null && w.rival == p;
        }

        // Somebody has just sat down at this bar: they may be the one.
        public static void Seated(Building_SushiBar bar, Pawn guest, int now)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || guest == null || bar == null || w.rival != null || bar.BanquetOn) return;
            if (w.feudOver)
            {
                try { NewRival(bar, now); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a new rival: " + e, 81223476); }
                return;
            }
            if (w.nextRival == 0) w.nextRival = now + Rand.Range(6 * Day, 10 * Day);
            if (now < w.nextRival || bar.reputation < 60f) return;
            if (Critic.Is(guest) || Regulars.Is(guest) || !Rand.Chance(0.3f)) return;
            w.rival = guest;
            w.nextRival = now + Rand.Range(12 * Day, 18 * Day);
            Name();
        }

        // THE RIVAL'S MENU (Style, StyleBeaten; from Building_SushiBar.Finished; in Line and the new rival's letter). Each
        // rival bar is known for one style of dish: raw, fried, grilled or stewed, fixed by its name. While the feud
        // runs, a five-star review of a dish of that style at one of the colony's bars is a blow where it hurts: two
        // off the rival's standing, and the review says the town is comparing. The ledger names the style.
        public static int Style()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.rivalName.NullOrEmpty()) return Diners.Any;
            int sum = 0;
            for (int i = 0; i < w.rivalName.Length; i++) sum += w.rivalName[i];
            int[] styles = { Diners.Raw, Diners.Fried, Diners.Grilled, Diners.Stew };
            return styles[(sum + Math.Max(0, w.rivalStyleShift)) % styles.Length];
        }

        static string StyleName(int style) { return style == Diners.Raw ? "raw fish" : style == Diners.Fried ? "fried dishes" : style == Diners.Grilled ? "grilled dishes" : style == Diners.Stew ? "stews" : "cooking"; }

        // A five-star plate of this dish has been reviewed: what the review adds, if it was the rival's own style.
        public static string StyleBeaten(ThingDef dish)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || dish == null || w.feudOver || w.rivalName.NullOrEmpty()) return "";
            int style = Style();
            if (style == Diners.Any || Diners.StyleOf(dish) != style) return "";
            w.rivalStanding = Mathf.Max(0f, w.rivalStanding - 2f);
            string said = ", better than " + w.rivalName + " does its own " + StyleName(style) + " (their standing falls by two)";
            if (SpyFresh && dish.defName == w.spyDish) { w.rivalStanding = Mathf.Max(0f, w.rivalStanding - 1f); said += ", and the very dish they are pushing (one more)"; }
            w.rivalStyleLost += 2;
            if (w.rivalStyleLost >= MenuGivenUp) said += MenuChanged(w, style);
            return said;
        }

        // THE RIVAL CHANGES ITS MENU (cloud bar round, 13 Dec; BarWorld.rivalStyleShift, rivalStyleLost, rivalOldStyle,
        // rivalOldUntil). A rival that has lost MenuGivenUp points of standing to five-star plates of its own style gives
        // that style up and takes another (one of the other three; the new one is what the ledger and StyleBeaten use from
        // then on). A letter says so. For a quadrum after, the town talks of the colony's bars for the old style: any plate
        // of it there, at any score, is thought a quarter star better ("the plate the town comes here for now"). A new
        // rival starts afresh.
        public const int MenuGivenUp = 10;
        public const float OldStyleStars = 0.25f;
        static string MenuChanged(BarWorld w, int old)
        {
            w.rivalOldStyle = old;
            w.rivalOldUntil = Find.TickManager.TicksGame + Season * Day;
            w.rivalStyleShift += Rand.RangeInclusive(1, 3);
            w.rivalStyleLost = 0;
            int now = Style();
            Find.LetterStack.ReceiveLetter(w.rivalName + " changes its menu",
                w.rivalName + " has given up its " + StyleName(old) + ". Too many people were saying they ate better " + StyleName(old) + " at the colony's bars, and the kitchen has taken the dishes off the board and put up " + StyleName(now) + " in their place.\n\n"
                + "For a quadrum the town will talk of the colony's bars for " + StyleName(old) + ": every plate of it served there will be thought a little better of. From now on it is five-star " + StyleName(now) + " that hurts " + w.rivalName + ".",
                LetterDefOf.PositiveEvent);
            return "; " + w.rivalName + " has given up its " + StyleName(old);
        }

        // From Building_SushiBar.Finished: a plate of the style the rival gave up, while the town remembers. The stars.
        public static float OldStyle(ThingDef dish, float stars, ref string why)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || dish == null || w.rivalOldStyle < 0 || Find.TickManager.TicksGame > w.rivalOldUntil) return stars;
            if (Diners.StyleOf(dish) != w.rivalOldStyle) return stars;
            why += ", the " + StyleName(w.rivalOldStyle) + " the town comes here for since " + (w.rivalName.NullOrEmpty() ? "the rival" : w.rivalName) + " gave it up";
            return stars + OldStyleStars;
        }

        // SPYING ON THE RIVAL (cloud bar round, 13 Dec; BarWorld.spyUntil, spyBy, spyDish; the bar's gizmo). While a feud runs,
        // a regular can be asked to eat at the rival's and say how it is doing, for SpySilver (lying unforbidden on the bar's
        // map). For SpyDays the ledger gives the rival's standing to a decimal and names the dish it is pushing (one of its own
        // style, chosen when the regular eats there), and a five-star plate of that very dish at the colony's bars takes one
        // more point off it. Once the report is stale another can be asked for.
        public const int SpySilver = 60, SpyDays = 5;
        public static bool SpyFresh { get { BarWorld w = BarWorld.Get; return w != null && w.spyUntil > 0 && Find.TickManager.TicksGame < w.spyUntil; } }
        public static Pawn SpyFor()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.regulars == null || w.rivalName.NullOrEmpty() || w.feudOver || SpyFresh) return null;
            List<Pawn> can = new List<Pawn>();
            for (int i = 0; i < w.regulars.Count; i++) if (w.regulars[i] != null && !w.regulars[i].Dead) can.Add(w.regulars[i]);
            return can.Count == 0 ? null : can[(Find.TickManager.TicksGame / 2500) % can.Count];
        }
        public static void Spy(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            Pawn r = SpyFor();
            if (w == null || r == null || bar == null || !bar.Spawned) return;
            if (!Spend(bar.Map, SpySilver))
            {
                Messages.Message("There is not " + SpySilver + " silver lying unforbidden on this map for " + r.LabelShort + "'s plate at " + Name() + ".", new LookTargets(bar), MessageTypeDefOf.RejectInput, false);
                return;
            }
            int style = Style();
            List<ThingDef> theirs = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                if (d != null && d.defName != null && d.defName.StartsWith("OS_Dish_") && d.IsIngestible && Diners.StyleOf(d) == style) theirs.Add(d);
            ThingDef pushed = theirs.Count == 0 ? null : theirs.RandomElement();
            w.spyUntil = Find.TickManager.TicksGame + SpyDays * Day;
            w.spyBy = r.LabelShort;
            w.spyDish = pushed == null ? null : pushed.defName;
            Find.LetterStack.ReceiveLetter("Word from " + Name(),
                r.LabelShort + " ate at " + Name() + " on the colony's silver and has sent word of it. The place stands at " + w.rivalStanding.ToString("0.0") + " with the town" + (pushed == null ? "." : ", and is pushing its " + pushed.label + " hard: it is on the board by the door and the staff push it on everyone.")
                + "\n\nFor " + SpyDays + " days the ledger keeps the rival's standing to a decimal" + (pushed == null ? "." : ", and a five-star plate of " + pushed.label + " at the colony's bars takes a point more off them than usual."),
                LetterDefOf.NeutralEvent, new LookTargets(bar));
        }

        // THE RIVAL'S NAME. The rival bar has a name and a standing (it starts at 60), both on the ledger. Each of its
        // diners shown the door is a point to the colony and six off its standing; each whose review lands is a point
        // to it and four on. Three points and the lead, with the bar's own reputation above the rival's standing, ends
        // the feud: the rival sends a gift of silver and no more diners. Three points to the rival and a lead of two
        // costs custom: the bar loses five reputation and its next visitors are put off two days, and the count
        // starts again.
        // THE POACHED COOK (BarWorld.poached, poachUntil, poachPrice; Poach, PoachTick, PayBonus, PoachLine). While a
        // feud is being lost (the rival has more points than the colony), each of its reviews that lands may, one time
        // in two, come with an offer to the colony's best cook on that map: better pay at the other bar. The colony
        // has two days. A button on the bar's ledger pays the cook a bonus out of the colony's silver (150 and ten for
        // every level of Cooking), and they are glad of it for six days (OS_CookBonus). Let it lapse and the cook
        // stays, but broods on it for eight (OS_CookTempted). One offer at a time.
        public static void Poach(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || bar == null || !bar.Spawned || w.feudOver || w.poached != null || w.feudLost <= w.feudWon || !Rand.Chance(0.5f)) return;
            Pawn best = null; int bestLevel = 0;
            foreach (Pawn p in bar.Map.mapPawns.FreeColonistsSpawned)
            {
                if (p == null || p.Dead || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Cooking);
                if (sk == null || sk.TotallyDisabled || sk.Level < 6) continue;
                if (best == null || sk.Level > bestLevel) { best = p; bestLevel = sk.Level; }
            }
            if (best == null) return;
            Pawn vouch = LoyalOn(bar.Map);                     // THE LOYAL COOK VOUCHES: the offer goes past the newer cooks to them
            if (vouch != null && !w.loyalCooks.Contains(best.thingIDNumber)) best = vouch;
            // LOYAL TO THE HOUSE: a cook paid a bonus twice answers for themselves. The rival hears it once a feud
            // and does not ask anybody here again until a new rival tries its luck.
            if (w.loyalCooks != null && w.loyalCooks.Contains(best.thingIDNumber))
            {
                if (w.loyalTold) return;
                w.loyalTold = true;
                ThoughtDef proud = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_LoyalToTheHouse");
                if (proud != null && best.needs != null && best.needs.mood != null) best.needs.mood.thoughts.memories.TryGainMemory(proud);
                Messages.Message(Name() + " made " + best.LabelShort + " another offer. " + best.LabelShort + " sent it back unopened, and nobody had to pay a thing. The rival will not ask again.", new LookTargets(best), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            w.poached = best;
            w.poachUntil = Find.TickManager.TicksGame + 2 * Day;
            w.poachPrice = 150 + 10 * bestLevel;
            Find.LetterStack.ReceiveLetter("An offer to " + best.LabelShort,
                Name() + " is winning the feud, and has gone a step further: it has made " + best.LabelShort + ", the best cook here, an offer. Better pay, their name over the door.\n\n" + best.LabelShort + " has not said yes. Pay them a bonus of " + w.poachPrice + " silver from the bar's ledger within two days and they will be glad to have been asked to stay. Say nothing, and they will stay anyway, and think about it for a long time.",
                LetterDefOf.NegativeEvent, new LookTargets(best));
        }

        public static void PoachTick(int now)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.poached == null) return;
            Pawn p = w.poached;
            if (p.Dead || p.Destroyed || !p.IsFreeColonist) { w.poached = null; return; }
            if (now < w.poachUntil) return;
            w.poached = null;
            ThoughtDef brood = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CookTempted");
            if (brood != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(brood);
            Messages.Message(p.LabelShort + " turned down " + Name() + "'s offer, and nobody here said a word about it. They are thinking about that.", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
        }

        // POACHING BACK (BarWorld.guestCook, guestCookUntil, poachedBack; PoachBackReady, PoachBack, GuestCookTick,
        // GuestCookLine). The other side of the poached cook. While the colony is ahead in the feud, the bar has an
        // order: for silver, a skilled cook of the rival's comes over and works here for fifteen days as one of the
        // colony, then walks off the books and goes home. The rival loses standing the day they leave it. Once a feud.
        public const int PoachBackSilver = 400;
        public const int GuestCookDays = 15;

        public static bool PoachBackReady(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || bar == null || !bar.Spawned || w.feudOver || w.rivalName.NullOrEmpty()) return false;
            return !w.poachedBack && w.guestCook == null && w.feudWon > w.feudLost;
        }

        public static void PoachBack(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (!PoachBackReady(bar)) return;
            Map map = bar.Map;
            if (!Spend(map, PoachBackSilver))
            {
                Messages.Message("There is not " + PoachBackSilver + " silver lying unforbidden on this map to turn " + Name() + "'s cook with.", new LookTargets(bar), MessageTypeDefOf.RejectInput, false);
                return;
            }
            Pawn p = null;
            for (int tries = 0; tries < 6; tries++)
            {
                p = PawnGenerator.GeneratePawn(new PawnGenerationRequest(PawnKindDefOf.Villager, Faction.OfPlayer, PawnGenerationContext.NonPlayer, -1, true));
                SkillRecord sk = p.skills != null ? p.skills.GetSkill(SkillDefOf.Cooking) : null;
                if (sk != null && !sk.TotallyDisabled)
                {
                    sk.Level = Mathf.Max(sk.Level, Rand.RangeInclusive(10, 14));
                    if (sk.passion == Passion.None) sk.passion = Passion.Minor;
                    break;
                }
                if (tries < 5) { p.Destroy(DestroyMode.Vanish); p = null; }
            }
            if (p == null) return;
            IntVec3 cell;
            if (!CellFinder.TryFindRandomEdgeCellWith(c => c.Standable(map) && !c.Fogged(map) && map.reachability.CanReachColony(c), map, CellFinder.EdgeRoadChance_Neutral, out cell))
                cell = bar.InteractionCell;
            GenSpawn.Spawn(p, cell, map);
            w.guestCook = p;
            w.guestCookUntil = Find.TickManager.TicksGame + GuestCookDays * Day;
            w.poachedBack = true;
            w.rivalStanding = Mathf.Max(0f, w.rivalStanding - 8f);
            w.stayAsked = false; w.stayRefused = false;
            w.guestStyle = Style(); w.guestFrom = Name();                                   // THE COOK'S OLD RECIPE
            Find.LetterStack.ReceiveLetter("Poached: " + p.LabelShort,
                p.LabelShort + " cooked for " + Name() + " until this morning. For " + PoachBackSilver + " silver they have walked out on it and come here, and will work as one of the colony for " + GuestCookDays + " days before going home.\n\nThe town has heard already. " + Name() + " now stands at " + w.rivalStanding.ToString("0") + ".",
                LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        public static void GuestCookTick(int now)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.guestCook == null) return;
            Pawn p = w.guestCook;
            if (p.Dead || p.Destroyed || p.Faction != Faction.OfPlayer) { w.guestCook = null; return; }
            if (!w.stayAsked && now >= w.guestCookUntil - Day && now < w.guestCookUntil && p.Spawned)
            {
                try { AskToStay(p); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] asking the guest cook to stay: " + e, 81241016); }
            }
            if (now < w.guestCookUntil || !p.Spawned) return;      // away with a caravan: they go when they are back
            w.guestCook = null;
            Messages.Message(p.LabelShort + "'s " + GuestCookDays + " days are up. They have hung up the apron, left what they were carrying and gone home.", new LookTargets(p.Position, p.Map), MessageTypeDefOf.NeutralEvent, false);
            if (w.stayRefused) KindWord(p);
            if (p.inventory != null) p.inventory.DropAllNearPawn(p.Position);
            if (p.carryTracker != null && p.carryTracker.CarriedThing != null)
            {
                Thing dropped;
                p.carryTracker.TryDropCarriedThing(p.Position, ThingPlaceMode.Near, out dropped);
            }
            p.DeSpawn();
            Find.WorldPawns.PassToWorld(p, PawnDiscardDecideMode.Discard);
        }

        // ASKED TO STAY (cloud bar round, 13 Dec; BarWorld.stayAsked, stayRefused, cooksKept). On the poached cook's last
        // day, if their mood is good (half or better), a letter-box asks whether to keep them for good for StaySilver more:
        // kept, they stay as one of the colony (OS_BarAskedToStay, +6 for ten days); the silver must be lying on the map.
        // Turned down, or not enough silver, they go home at the end as before, but say a kind word for the bar in town:
        // its name rises two and the rival's standing falls two. Asked once.
        public const int StaySilver = 600;

        static void AskToStay(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return;
            if (p.needs == null || p.needs.mood == null || p.needs.mood.CurLevelPercentage < 0.5f) { w.stayAsked = true; return; }
            w.stayAsked = true;
            Map map = p.Map;
            string who = p.LabelShort;
            Find.WindowStack.Add(new Dialog_MessageBox(
                who + " has one day left of the fifteen, and has been happy at the bar: they like the kitchen and the people in it, and they have said so.\n\nThey could be asked to stay for good, for " + StaySilver + " silver more to settle with " + Name() + ". Or they can go home tomorrow, and will speak well of the place.",
                "Ask them to stay (" + StaySilver + " silver)", delegate { KeepCook(p, map); },
                "Let them go home", delegate { if (BarWorld.Get != null) BarWorld.Get.stayRefused = true; },
                "Asked to stay: " + who));
        }

        static void KeepCook(Pawn p, Map map)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null || p.Dead || w.guestCook != p) return;
            if (map == null || !Spend(map, StaySilver))
            {
                w.stayRefused = true;
                Messages.Message("There is not " + StaySilver + " silver lying unforbidden on the map to settle with " + Name() + ". " + p.LabelShort + " will go home tomorrow, with no hard feelings.", new LookTargets(p), MessageTypeDefOf.RejectInput, false);
                return;
            }
            w.guestCook = null;
            w.cooksKept++;
            Taught(w, p.LabelShort, w.guestStyle);                                   // they keep their own way, at half
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_BarAskedToStay");
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
            if (p.Spawned) MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 0.6f), p.Map, "Staying!", 5f);
            Messages.Message(p.LabelShort + " is staying. " + StaySilver + " silver has gone to " + Name() + " to settle it, and the apron stays on its hook.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static void KindWord(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return;
            w.stayRefused = false;
            w.rivalStanding = Mathf.Max(0f, w.rivalStanding - 2f);
            Building_SushiBar best = null;
            foreach (Map m in Find.Maps)
                foreach (Building b in m.listerBuildings.allBuildingsColonist)
                {
                    Building_SushiBar sb = b as Building_SushiBar;
                    if (sb != null && (best == null || sb.reputation > best.reputation)) best = sb;
                }
            if (best != null) best.reputation = Mathf.Min(100f, best.reputation + 2f);
            Messages.Message(p.LabelShort + " goes home with a kind word for " + (best == null ? "the bar" : best.Label) + ", and says it in town" + (best == null ? "." : ": its name rises.") + " " + Name() + " stands at " + w.rivalStanding.ToString("0") + ".", MessageTypeDefOf.PositiveEvent, false);
        }

        // THE COOK'S OLD RECIPE (cloud bar round, 13 Dec; BarWorld.guestStyle, guestFrom, taughtCooks, taughtStyles). The
        // poached cook brings the rival's own style with them (its style the day they came). While they work here a plate
        // of that style that they cooked is half a star better ("cooked by Mei the way they do it at The Jade Carp"), and
        // one a colony cook made beside them a quarter ("learnt from Mei"); and that cook has learnt it. After the guest
        // has gone, a plate of that style by a cook who learnt it is an eighth of a star better, for good (a kept guest
        // cook too). What the review adds.
        public const float RecipeGuestStars = 0.5f, RecipeBesideStars = 0.25f, RecipeKeptStars = 0.125f;

        static void Taught(BarWorld w, string cook, int style)
        {
            if (w == null || cook.NullOrEmpty() || style <= Diners.Any) return;
            if (w.taughtCooks == null) w.taughtCooks = new List<string>();
            if (w.taughtStyles == null) w.taughtStyles = new List<int>();
            for (int i = 0; i < w.taughtCooks.Count; i++) if (w.taughtCooks[i] == cook && i < w.taughtStyles.Count && w.taughtStyles[i] == style) return;
            w.taughtCooks.Add(cook); w.taughtStyles.Add(style);
        }

        public static float OldRecipe(string cookName, ThingDef dish, float stars, ref string why)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || dish == null || cookName.NullOrEmpty()) return stars;
            int st = Diners.StyleOf(dish);
            if (st == Diners.Any || st == Diners.Grand) return stars;
            string from = w.guestFrom.NullOrEmpty() ? "the rival's" : w.guestFrom;
            if (w.guestCook != null && !w.guestCook.Dead && w.guestStyle == st)
            {
                string g = w.guestCook.LabelShort;
                if (cookName == g)
                {
                    why += ", cooked by " + g + " the way they do it at " + from;
                    return stars + RecipeGuestStars;
                }
                if (w.guestCook.Spawned && Find.Maps.Count > 0)
                {
                    bool beside = false;
                    foreach (Pawn c in w.guestCook.Map.mapPawns.FreeColonistsSpawned) if (c.LabelShort == cookName) { beside = true; break; }
                    if (beside)
                    {
                        Taught(w, cookName, st);
                        why += ", in the way of " + from + ", learnt from " + g;
                        return stars + RecipeBesideStars;
                    }
                }
            }
            if (w.taughtCooks != null && w.taughtStyles != null)
                for (int i = 0; i < w.taughtCooks.Count && i < w.taughtStyles.Count; i++)
                    if (w.taughtCooks[i] == cookName && w.taughtStyles[i] == st)
                    {
                        why += ", in a way " + cookName + " learnt from a rival's cook";
                        return stars + RecipeKeptStars;
                    }
            return stars;
        }

        // THE LOYAL COOK VOUCHES (cloud bar round, 13 Dec; BarWorld.vouchedPlates). While a cook loyal to the house (paid a
        // bonus twice) is on the bar's map, a colony cook with less Cooking than them who sends out a plate there learns
        // from them: VouchXp more Cooking experience a plate, and the loyal cook puts in a word for them, so the rival's
        // offers go past them to the loyal cook, who turns them down (Poach). The ledger counts the plates.
        public const float VouchXp = 120f;

        static Pawn LoyalOn(Map map)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || map == null || w.loyalCooks == null || w.loyalCooks.Count == 0) return null;
            Pawn best = null; int lv = -1;
            foreach (Pawn c in map.mapPawns.FreeColonistsSpawned)
            {
                if (c.skills == null || !w.loyalCooks.Contains(c.thingIDNumber)) continue;
                int l = c.skills.GetSkill(SkillDefOf.Cooking).Level;
                if (l > lv) { best = c; lv = l; }
            }
            return best;
        }

        public static string Vouch(Building_SushiBar bar, string cookName)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || bar == null || !bar.Spawned || cookName.NullOrEmpty()) return "";
            Pawn loyal = LoyalOn(bar.Map);
            if (loyal == null || loyal.LabelShort == cookName) return "";
            Pawn cook = null;
            foreach (Pawn c in bar.Map.mapPawns.FreeColonistsSpawned) if (c.LabelShort == cookName) { cook = c; break; }
            if (cook == null || cook.skills == null) return "";
            SkillRecord sk = cook.skills.GetSkill(SkillDefOf.Cooking);
            if (sk == null || sk.TotallyDisabled || sk.Level >= loyal.skills.GetSkill(SkillDefOf.Cooking).Level) return "";
            sk.Learn(VouchXp, true);
            w.vouchedPlates++;
            return "";
        }

        // For the ledger: the loyal cook teaching, or null.
        public static string VouchLine(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            Pawn loyal = bar == null || !bar.Spawned ? null : LoyalOn(bar.Map);
            if (w == null || (loyal == null && w.vouchedPlates <= 0)) return null;
            return (loyal != null ? loyal.LabelShort + ", loyal to the house, vouches for the newer cooks: they learn faster beside them, and the rival's offers go to " + loyal.LabelShort + " first. " : "") + (w.vouchedPlates > 0 ? "Plates sent out by a cook learning beside a loyal one: " + w.vouchedPlates + "." : "");
        }

        // For the ledger: the rival's cook on loan, or null.
        public static string GuestCookLine()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.guestCook == null) return null;
            int days = Mathf.Max(0, (w.guestCookUntil - Find.TickManager.TicksGame + Day - 1) / Day);
            return w.guestCook.LabelShort + ", poached from the rival, works here for " + days + " more day" + (days == 1 ? "" : "s") + (w.guestStyle > Diners.Any ? ", and has brought " + (w.guestFrom.NullOrEmpty() ? "the rival" : w.guestFrom) + "'s way with " + StyleName(w.guestStyle) + " (their own plates of it half a star better, plates by a cook beside them a quarter)" : "") + ".";
        }

        // For the ledger: the offer that stands, or null.
        public static string PoachLine()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.poached == null) return null;
            int hours = Mathf.Max(0, (w.poachUntil - Find.TickManager.TicksGame) / 2500);
            return "Pay " + w.poached.LabelShort + " a bonus of " + w.poachPrice + " silver (the rival's offer lapses in " + hours + "h)";
        }

        // The colony's silver lying unforbidden on this map; taken only if there is enough.
        public static bool Spend(Map map, int n)
        {
            if (map == null || n <= 0) return false;
            List<Thing> all = map.listerThings.ThingsOfDef(ThingDefOf.Silver);
            var mine = new List<Thing>();
            int have = 0;
            for (int i = 0; i < all.Count; i++)
            {
                Thing t = all[i];
                if (t == null || !t.Spawned || t.Position.Fogged(map) || t.IsForbidden(Faction.OfPlayer)) continue;
                mine.Add(t); have += t.stackCount;
            }
            if (have < n) return false;
            for (int i = 0; i < mine.Count && n > 0; i++)
            {
                int take = Math.Min(n, mine[i].stackCount);
                n -= take;
                if (take >= mine[i].stackCount) mine[i].Destroy(DestroyMode.Vanish);
                else mine[i].SplitOff(take).Destroy(DestroyMode.Vanish);
            }
            return true;
        }

        public static void PayBonus(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.poached == null || bar == null || !bar.Spawned) return;
            Pawn p = w.poached;
            if (!Spend(bar.Map, w.poachPrice))
            {
                Messages.Message("There is not " + w.poachPrice + " silver lying unforbidden on this map to pay " + p.LabelShort + " with.", new LookTargets(bar), MessageTypeDefOf.RejectInput, false);
                return;
            }
            w.poached = null;
            ThoughtDef glad = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CookBonus");
            if (glad != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(glad);
            if (w.bonusOnce == null) w.bonusOnce = new List<int>();
            if (w.loyalCooks == null) w.loyalCooks = new List<int>();
            if (w.bonusOnce.Contains(p.thingIDNumber))
            {
                w.bonusOnce.Remove(p.thingIDNumber);
                w.loyalCooks.Add(p.thingIDNumber);
                w.loyalTold = true;
                ThoughtDef proud = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_LoyalToTheHouse");
                if (proud != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(proud);
                Find.LetterStack.ReceiveLetter(p.LabelShort + " is loyal to the house",
                    "That is the second bonus " + p.LabelShort + " has been paid to stay, and it is the last one anybody will need to pay. " + p.LabelShort + " has let it be known that offers from other bars are to go straight in the stove.\n\nFrom now on " + p.LabelShort + " turns them down without being asked, and is quietly proud of it.",
                    LetterDefOf.PositiveEvent, new LookTargets(p));
                return;
            }
            if (!w.loyalCooks.Contains(p.thingIDNumber)) w.bonusOnce.Add(p.thingIDNumber);
            Messages.Message(p.LabelShort + " has been paid a bonus of " + w.poachPrice + " silver and has told " + Name() + " where to put its offer.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // A NEW RIVAL (BarWorld.feudEndTick, rivalsBeaten; NewRival, SpotNeed). A won feud is not the end of it. A
        // season (fifteen days) after one ends, with a bar still at sixty or better, another bar takes notice: a new
        // name, a standing ten higher for every rival already beaten (seventy, eighty, at most ninety-five, so the
        // colony's own name must be higher to end it), and diners who are harder to tell: the host needs Social 10
        // for the second rival, 12 for the third, and 14 from then on. The count of points starts again. A feud
        // that was won before this was written is noted when a diner next sits down, and the season runs from then.
        public const int Season = 15;

        public static int SpotNeed
        {
            get
            {
                BarWorld w = BarWorld.Get;
                return Math.Min(14, SpotSkill + 2 * (w == null ? 0 : w.rivalsBeaten));
            }
        }

        static void NewRival(Building_SushiBar bar, int now)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || !w.feudOver) return;
            if (w.feudEndTick <= 0) { w.feudEndTick = now; if (w.rivalsBeaten <= 0) w.rivalsBeaten = 1; return; }
            if (now < w.feudEndTick + Season * Day || bar.reputation < 60f) return;
            string old = w.rivalName;
            for (int tries = 0; tries < 20; tries++)
            {
                w.rivalName = "The " + rivalFirst.RandomElement() + " " + rivalSecond.RandomElement();
                if (w.rivalName != old) break;
            }
            w.rivalStanding = Mathf.Min(95f, 60f + 10f * w.rivalsBeaten);
            w.rivalStyleShift = 0; w.rivalStyleLost = 0;
            w.feudWon = 0; w.feudLost = 0;
            w.poachedBack = false;
            w.loyalTold = false;
            w.feudOver = false;
            w.feudEndTick = 0;
            w.nextRival = now + Rand.Range(3 * Day, 6 * Day);
            Find.LetterStack.ReceiveLetter("A new rival: " + w.rivalName,
                "With " + (old.NullOrEmpty() ? "the old rival" : old) + " out of it, another bar has taken notice of " + bar.Label + ": " + w.rivalName + ", standing " + w.rivalStanding.ToString("0") + ".\n\nIt will send its own people to eat and complain, and they are better at it. A host now needs Social " + SpotNeed + " to tell one before the plate goes out. As before: show three the door, keep the lead, and keep the bar's name above theirs.",
                LetterDefOf.NegativeEvent, new LookTargets(bar));
        }

        // A RIVAL COMES TO EAT (cloud bar round, 13 Dec; BarWorld.ownerDue, ownerOf, rivalsPraised). Eight to eleven days
        // after a feud is won, before the next rival takes notice, the beaten bar's owner comes to eat like anybody else:
        // the first visitor to finish a plate at one of the colony's bars after that turns out to have been them, and says
        // so. Five stars from them is written on the fame scroll beside their bar's name, which doubles the beauty of that
        // line (three more); less is only remembered in the ledger. If no visitor eats within thirty days, they never came.
        // What the review adds.
        public static string OwnerAte(Building_SushiBar bar, Pawn diner, float stars)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || bar == null || diner == null || w.ownerDue <= 0 || w.ownerOf.NullOrEmpty()) return "";
            int now = Find.TickManager.TicksGame;
            if (now < w.ownerDue) return "";
            if (now > w.ownerDue + 30 * Day) { w.ownerDue = 0; w.ownerOf = null; return ""; }
            if (diner.Faction == Faction.OfPlayer || !diner.RaceProps.Humanlike || Critic.Is(diner) || diner == w.rival) return "";
            string of = w.ownerOf;
            w.ownerDue = 0; w.ownerOf = null;
            if (diner.Spawned) MoteMaker.ThrowText(diner.DrawPos + new Vector3(0f, 0f, 0.6f), diner.Map, stars >= 5f ? "My compliments" : "Hm.", 5f);
            if (stars >= 5f)
            {
                w.rivalsPraised++;
                if (w.beatenRivals != null)
                    for (int i = w.beatenRivals.Count - 1; i >= 0; i--)
                        if (w.beatenRivals[i].StartsWith(of + ",")) { w.beatenRivals[i] += "; its owner ate here after, and gave five stars"; break; }
                Find.LetterStack.ReceiveLetter("A rival comes to eat", diner.LabelShort + ", who has just eaten at " + bar.Label + ", turns out to have been the owner of " + of + ", the bar the colony saw off. They came quietly, ate like anybody, and gave five stars.\n\nIt has been written on the fame scroll beside " + of + "'s name, where the town can read it, and the line is worth twice what it was.", LetterDefOf.PositiveEvent, new LookTargets(diner));
                return ", and turned out to be the owner of " + of + ", come to see what beat them, and five stars from them is on the scroll";
            }
            Messages.Message(diner.LabelShort + " turns out to have been the owner of " + of + ", come to eat at " + bar.Label + " and see what beat them. " + stars.ToString("0.#") + " stars: they go home with something to say, but not to the scroll.", new LookTargets(diner), MessageTypeDefOf.NeutralEvent, false);
            return ", and turned out to be the owner of " + of + ", come to see what beat them";
        }

        static readonly string[] rivalFirst = { "Golden", "Jade", "Laughing", "Crooked", "Three", "Black", "Lucky", "Sleeping", "Imperial", "Honest" };
        static readonly string[] rivalSecond = { "Carp", "Crane", "Anchor", "Lantern", "Oyster", "Dragon", "Gull", "Pearl", "Net", "Kettle" };

        public static string Name()
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return "the rival bar";
            if (w.rivalName.NullOrEmpty()) w.rivalName = "The " + rivalFirst.RandomElement() + " " + rivalSecond.RandomElement();
            return w.rivalName;
        }

        public static string LedgerLine()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.rivalName.NullOrEmpty()) return null;
            if (w.feudOver) return "The rival: " + w.rivalName + ". The feud is over, and they send their regards. Rivals seen off: " + Math.Max(1, w.rivalsBeaten) + ". Another will take notice in time.";
            return "The rival: " + w.rivalName + ", standing " + w.rivalStanding.ToString(SpyFresh ? "0.0" : "0") + (SpyFresh ? " (" + w.spyBy + " ate there" + (w.spyDish.NullOrEmpty() || DefDatabase<ThingDef>.GetNamedSilentFail(w.spyDish) == null ? "" : "; they are pushing their " + DefDatabase<ThingDef>.GetNamedSilentFail(w.spyDish).label) + ")" : "") + ", known for its " + StyleName(Style()) + " (a five-star plate of that here takes two off their standing). Their diners shown the door: " + w.feudWon + ". Their reviews that landed: " + w.feudLost + "." + (w.rivalOldStyle >= 0 && Find.TickManager.TicksGame <= w.rivalOldUntil ? " They gave up their " + StyleName(w.rivalOldStyle) + ", and the town comes here for it now (" + ((w.rivalOldUntil - Find.TickManager.TicksGame) / (float)Day).ToString("0.#") + " days more)." : "") + (w.rivalsBeaten > 0 ? " Rivals seen off before: " + w.rivalsBeaten + ". A host needs Social " + SpotNeed + " to tell their people." : "");
        }

        // won: the colony's bar saw the diner off; otherwise the bad review landed.
        public static void Point(Building_SushiBar bar, bool won)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || bar == null || w.feudOver) return;
            Name();
            if (won) { w.feudWon++; w.rivalStanding = Mathf.Max(0f, w.rivalStanding - 6f); }
            else
            {
                w.feudLost++; w.rivalStanding = Mathf.Min(100f, w.rivalStanding + 4f);
                try { Poach(bar); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the rival poaching a cook: " + e, 81223478); }
            }
            if (w.feudWon >= 3 && w.feudWon > w.feudLost && bar.reputation > w.rivalStanding)
            {
                w.feudOver = true;
                w.feudEndTick = Find.TickManager.TicksGame;
                w.rivalsBeaten++;
                // RIVALS ON THE SCROLL (FameScroll.cs)
                if (w.beatenRivals == null) w.beatenRivals = new List<string>();
                w.beatenRivals.Add(w.rivalName + ", seen off " + w.feudWon + " to " + w.feudLost + " by " + bar.Label);
                int gift = 400 + 50 * w.feudWon;
                bar.FeudGift(gift);
                bool signSent = Building_RivalSign.Send(bar, w.rivalName, w.feudWon, w.feudLost);       // THE RIVAL'S SIGN (RivalSign.cs)
                w.ownerDue = Find.TickManager.TicksGame + Rand.Range(8 * Day, 11 * Day);                // A RIVAL COMES TO EAT
                w.ownerOf = w.rivalName;
                Find.LetterStack.ReceiveLetter("The feud is over", w.rivalName + " has had enough. " + w.feudWon + " of its people have been shown the door of " + bar.Label + ", and the town now says which of the two is the better bar. A purse of " + gift + " silver has come with a short note: no more will be sent. It lies at the bar."
                    + (signSent ? "\n\nWith it, packed in straw, is " + w.rivalName + "'s own signboard, taken down off its door. Hang it where you like." : ""), LetterDefOf.PositiveEvent, new LookTargets(bar));
            }
            else if (w.feudLost >= 3 && w.feudLost >= w.feudWon + 2)
            {
                w.feudWon = 0; w.feudLost = 0;
                bar.reputation = Mathf.Max(0f, bar.reputation - 5f);
                bar.nextDiners = Math.Max(bar.nextDiners, Find.TickManager.TicksGame) + 2 * Day;
                Find.LetterStack.ReceiveLetter("Losing to " + w.rivalName, w.rivalName + " has had the better of it: its people's reviews of " + bar.Label + " are what the town is reading. The bar's name falls, and the next visitors who would have come to eat are put off for a couple of days. A host with Social " + SpotSkill + " or more can tell their diners before the plate goes out, and show them the door.", LetterDefOf.NegativeEvent, new LookTargets(bar));
            }
        }

        // One who has got up and gone is forgotten.
        public static void Tidy()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.rival == null) return;
            Pawn p = w.rival;
            if (p.Dead || p.Destroyed || !p.Spawned || p.jobs == null || !(p.jobs.curDriver is JobDriver_DineAtBar)) w.rival = null;
        }

        public static void Done()
        {
            BarWorld w = BarWorld.Get;
            if (w != null) w.rival = null;
        }

        // The rival's diner, if they sit at this bar with nothing in front of them yet and the host can tell.
        public static Pawn Spotted(Building_SushiBar bar)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.rival == null || bar == null || !bar.Spawned) return null;
            Pawn p = w.rival;
            if (!p.Spawned || p.jobs == null) return null;
            JobDriver_DineAtBar d = p.jobs.curDriver as JobDriver_DineAtBar;
            if (d == null || d.Bar != bar || !d.Unserved) return null;
            Pawn host = bar.host;
            if (host == null || host.skills == null || !bar.HostAtPost) return null;
            return host.skills.GetSkill(SkillDefOf.Social).Level >= SpotNeed ? p : null;
        }
    }

    public static class Critic
    {
        public const int Weight = 5;
        const int Day = 60000;

        public static bool Is(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            return w != null && p != null && w.critic == p;
        }

        // Called for each open, stocked bar every 250 ticks. Returns the critic if they are on this bar's map and
        // still to be seated; picks one when one is due.
        public static Pawn Tick(Building_SushiBar bar, int now)
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return null;
            if (w.critic != null)
            {
                Pawn c = w.critic;
                if (c.Dead || c.Destroyed || !c.Spawned)
                {
                    // gone without eating
                    if (Reviewers.Unfed(bar, c)) return null;       // REVIEWERS: one of the papers' people
                    w.critic = null;
                    bar.reputation = Mathf.Max(0f, bar.reputation - 3f);
                    Messages.Message("The critic has gone away unfed. It will be said that the bar could not find them a seat.", new LookTargets(bar), MessageTypeDefOf.NegativeEvent, false);
                    return null;
                }
                if (c.Map != bar.Map || !BarMap.IsGuest(c) || c.jobs.curDriver is JobDriver_DineAtBar) return null;
                return c;
            }
            if (w.nextCritic == 0) w.nextCritic = now + Rand.Range(4 * Day, 8 * Day);
            if (now < w.nextCritic || bar.reputation < 60f) return null;
            Pawn pick = BarMap.Of(bar.Map).PickGuest(bar, bar.SeatCell(0));
            if (pick == null) return null;                                  // nobody visiting: asked again at the next tick
            w.critic = pick;
            w.nextCritic = now + Rand.Range(10 * Day, 15 * Day);
            Find.LetterStack.ReceiveLetter("A critic at the bar",
                pick.LabelShort + ", who came with the visitors, writes about places to eat, and what they write is read. They are on their way to " + bar.Label + " now.\n\nTheir review will count as five. " + pick.LabelShort + " " + Diners.Describe(pick) + ".\n\nMake sure the host is free, the stock has something to their taste, and the best of it is fresh.",
                LetterDefOf.PositiveEvent, new LookTargets(pick));
            return pick;
        }

        // The critic has eaten (dish names it) or walked out (dish null).
        public static void Verdict(Building_SushiBar bar, Pawn critic, float stars, string dish)
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return;
            w.critic = null;
            string name = critic.LabelShort;
            bool reviewerPlaque;
            if (Reviewers.Verdict(bar, critic, stars, dish, out reviewerPlaque))      // REVIEWERS: their own letter
            {
                if (reviewerPlaque) Plaque(bar, w);
                return;
            }
            if (dish == null)
            {
                Find.LetterStack.ReceiveLetter("The critic's review", name + " sat at " + bar.Label + " and was not fed. The review is short, and will be read widely.", LetterDefOf.NegativeEvent, new LookTargets(bar));
                return;
            }
            if (stars >= 4.5f)
            {
                string gift = "";
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_CriticPlaque");
                if (def != null && bar.Spawned)
                {
                    try
                    {
                        Thing plaque = ThingMaker.MakeThing(def);
                        Thing drop = plaque.def.Minifiable ? (Thing)plaque.MakeMinified() : plaque;
                        GenPlace.TryPlaceThing(drop, bar.InteractionCell, bar.Map, ThingPlaceMode.Near);
                        w.plaques++;
                        gift = "\n\nThey left a plaque. Stand it near a bar: diners pay a tenth more for each one in reach, up to three.";
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the critic's plaque: " + e, 81223386); }
                }
                Find.LetterStack.ReceiveLetter("The critic's review", name + " gave " + bar.Label + " " + stars.ToString("0.#") + " stars for the " + dish + ", and wrote more about it than about the last three places together." + gift, LetterDefOf.PositiveEvent, new LookTargets(bar));
            }
            else if (stars >= 3f)
                Find.LetterStack.ReceiveLetter("The critic's review", name + " gave " + bar.Label + " " + stars.ToString("0.#") + " stars for the " + dish + ". A fair review, and no plaque.", LetterDefOf.NeutralEvent, new LookTargets(bar));
            else
                Find.LetterStack.ReceiveLetter("The critic's review", name + " gave " + bar.Label + " " + stars.ToString("0.#") + " stars for the " + dish + ", and enjoyed writing about it more than eating it.", LetterDefOf.NegativeEvent, new LookTargets(bar));
        }

        // How many ordinary reviews this diner's is worth (a reviewer's by their paper).
        public static int WeightOf(Pawn p)
        {
            int r = Reviewers.Weight(p);
            return r > 0 ? r : Weight;
        }

        static void Plaque(Building_SushiBar bar, BarWorld w)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_CriticPlaque");
            if (def == null || bar == null || !bar.Spawned) return;
            try
            {
                Thing plaque = ThingMaker.MakeThing(def);
                Thing drop = plaque.def.Minifiable ? (Thing)plaque.MakeMinified() : plaque;
                GenPlace.TryPlaceThing(drop, bar.InteractionCell, bar.Map, ThingPlaceMode.Near);
                w.plaques++;
                Messages.Message("A plaque has been left at " + bar.Label + ". Stand it near a bar: diners pay a tenth more for each one in reach, up to three.", new LookTargets(drop), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a reviewer's plaque: " + e, 81223749); }
        }

        public static int PlaquesNear(Building_SushiBar bar)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_CriticPlaque");
            if (def == null || bar == null || !bar.Spawned) return 0;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            int n = 0;
            for (int i = 0; i < all.Count; i++)
                if (all[i].Position.InHorDistOf(bar.Position, BarProgress.DecorRadius)) n++;
            return Math.Min(3, n);
        }
    }

    // THE SLATE ON THE WALL (backlog 59): what is chalked up on it, for its inspect pane.
    public class CompTabSlate : ThingComp
    {
        public override string CompInspectStringExtra()
        {
            try
            {
                List<Pawn> top = Regulars.TopTabs(5);
                if (top.Count == 0) return "Chalked up: nothing. Every tab is settled.";
                var sb = new System.Text.StringBuilder("Chalked up:");
                for (int i = 0; i < top.Count; i++) sb.Append((i == 0 ? " " : "; ") + top[i].LabelShort + " " + Regulars.Tab(top[i]));
                return sb.ToString() + ".";
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the slate on the wall's lines: " + e, 81241152); return null; }
        }
    }
}
