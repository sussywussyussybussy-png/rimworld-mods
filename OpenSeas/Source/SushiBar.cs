// The sushi bar: where the dishes are sold, one plate at a time, to whoever is visiting.
//
// THE BAR is a building three cells long. The host stands behind it (its interaction cell); the three cells in front
// of it are the seats. Its STOCK is every dish lying within StockRadius of it that is not forbidden - put a shelf
// there. It has a HOST, a colonist picked on its button, and can be shut on its other button.
//
// While it is open, in opening hours (OpenHour to CloseHour), with stock and with a host who is up and about, any
// visitor on the map - guests, traders, a caravan's people - may come and take a seat (JobDriver_DineAtBar). The host
// is called to the bar (JobDriver_TendBar) and serves them: one dish leaves the stock. The diner eats, pays in silver
// (the dish's worth, more the better the bar is known, laid by the host's cell) and tips by how they liked it. They
// leave a REVIEW of one to five stars: the dish's quality, how long they waited, how the host is with people, the
// room, and the bar's furniture (BarProgress.cs). Reviews move the bar's REPUTATION (0 to 100). A diner nobody serves walks out and says so.
//
// Reputation brings more diners to the seats, makes them pay more, and now and then brings a party of visitors who
// came for the bar and nothing else (the game's own visitor group, called from here). From a modest reputation up,
// somebody sends word of a SPECIAL REQUEST: a named dish of a named quality, wanted within some days, for a large
// reward. The first diner to sit down while such a dish is in stock is the one who asked.
//
// THE MENU (the Menu button, Dialog_BarMenu). Each bar has its own: which dishes it offers - a dish taken off the menu
// stays in the stock untouched - and a MARKUP on every plate, from 70% to 200%. Dear plates earn more and are liked
// less: above 125% a review loses half a star, above 160% a whole one (paupers mind sooner, magnates not at all); at
// 85% or less it gains half a star for the bargain.
//
// ORDER TICKETS (BarMap.MapComponentUpdate). Over each diner who is seated and not yet served hangs a ticket with a
// picture of what they want, and under it a bar of their patience running down, green to red. They are only drawn.
//
// THE LEDGER (the Ledger button, Dialog_BarLedger): the bar's takings for each of the last ten days, how many of each
// dish it has sold, how often each taste was asked for and how often it went unmet, and its last twenty reviews in
// full. Nothing in it changes anything; it is there to be read.
//
// SAKE (OS_Sake, brewed from rice at a brewery) kept in the stock ring is poured with the plate, one bottle a diner,
// unless the menu says not to. It is charged at twice its worth, and a diner with a drink tips a third more. Now and
// then (one in twelve) the drink goes to their head and they make a scene, which costs the review half a star.
//
// A BANQUET (Banquet, BeginBanquet, EndBanquet). Once the bar is well thought of (reputation 40), now and then a
// magnate asks to book it for an evening, some days ahead, and names three courses - three styles of dish - and how
// many plates of each. The Accept and Decline buttons answer; declining costs nothing. On the evening, from 18h to
// closing, the bar belongs to the party: a group of visitors arrives, every free seat is filled at once, each guest
// eats course after course, and each plate is of whichever course is most still owed (so the stock must hold them).
// Each plate is paid for as usual. If every course was served in full and the evening's reviews average four stars
// or better, the magnate pays the booking fee and the bar's name rises; if not, it falls a long way.
//
// THE DISH OF THE HOUSE (house, houseStreak; chosen on the menu). One dish may be named the bar's speciality. Each
// plate of it served adds to a streak, and each step of the streak lifts that dish's price by 2%, up to half as much
// again at 25. The first time each day the bar opens without one in its stock, the streak is halved; naming another
// dish starts it from nothing.
//
// THE APPRENTICE (apprentice, covering; StandIn in BarTick). A bar may have a second colonist. Whenever the host
// cannot serve (asleep, drafted, downed, away) and the apprentice can, the two change places and the apprentice is
// the host for as long as that lasts; when the first host is fit again and nobody is sitting, they change back. An
// apprentice on the map learns a little Social from every plate the host serves. With two people a bar need never
// be without somebody behind it.
//
// GARNISHES (Side). As wasabi and soy go with raw dishes, so grated radish goes with fried ones (OS_Garnish_Radish),
// a cut citron with grilled fish (OS_Garnish_Citron) and chopped scallion with stew (OS_Garnish_Scallion): each is
// grown, made up at a counter or stove, kept in the stock ring and used one a plate, for half a star and a little on
// the bill. The grand dishes are dressed in the kitchen and take none. One menu switch governs them all.
//
// THE QUEUE (queue, queued; Queue in BarTick). When every seat is taken, people who would have sat down wait near
// the bar instead, up to four of them, and are given the next seats before anybody else. One who has queued for an
// hour gives up (no review, but it is not good for the bar's name: half a point). The first time each day the queue
// reaches three, word gets about that the place is worth queueing for, and the next party comes sooner.
//
// COOK TO ORDER (the button of that name; Unmet, CookToOrder). When somebody is sitting unserved and the stock has
// no dish of the style they want, the button is there. It puts one of a dish of that style on the bill list of the
// nearest counter or stove that can make it, at the top, for each such diner - or adds one to a bill for it that is
// there already. A cook still has to do the work, and the diner's patience does not wait.
//
// THE TANK ON SHOW (BarProgress.TankFish; JobDriver_DineAtBar.pointed). One diner in four who sits at a bar with a
// stocked tank in reach points at a fish in it. They then wait, for up to three quarters of their patience, for a dish
// made of that kind of fish to be in the stock; if one comes they take it and think a whole star better of the bar,
// and if none does they eat as anybody would. It is on the bar's pane beside their name.
//
// A NAME (barName; the Rename button, Dialog_NameBar). A bar may be given a name of its own, and from then on that
// is what it is called everywhere: on the map, in letters and messages, in reviews, on the ledger and catch board.
//
// WHAT THEY SAY (Diners.Voice). Every review ends with a line in the diner's own words, drawn by how many stars they
// gave and now and then by their purse or the price. It changes nothing; the ledger reads better for it.
//
// THE TAB (runTabs, on the menu; Regulars.Tab). A bar may let its regulars run a tab. A regular's plate then goes on
// the tab and no silver changes hands; when they next eat they settle what they owed before, and if this visit is
// worth four stars or more they add a fifth to it for the bar's patience. A regular who is lost (a review of two or
// less) never pays. What is owed in all is on the bar's pane and its ledger.
//
// TEA (OS_TeaPot, made at a stove or the sushi counter from tea leaves, which are grown) kept in the stock ring is
// poured for a diner who has no sake: always for a pauper, for the rest when there is no sake or half the time. It
// is charged at twice its worth and the diner tips a little more. Nobody makes a scene over tea.
//
// IN SEASON (BarProgress.SeasonStyle). Each season favours a style: grilled fish in spring, raw in summer, fried in
// the fall, stew in winter. A dish of the season's style is reviewed half a star better. The bar's pane, its menu
// and the catch board say what is in season, and a message marks each change.
//
// A RIVAL'S DINER (Rival, in BarProgress.cs). At reputation 60 and over, once in a fortnight or so, one of the people
// who sit down has been paid by a rival bar: whatever they are served they give one star, in a review that counts as
// three. Before the plate goes out, a host with Social 8 who is at their post can tell (the bar's pane says so), and
// the Show them the door button sends them off with no review, which gains the bar a little.
//
// THE USUAL (Regulars.Usual). The dish that won a regular over is their usual. They take it whenever the stock has
// it, whatever else their taste or purse would reach for, think half a star better of the bar for it and tip a
// quarter more. It is shown beside their name on the bar's pane and over their head as they sit down.
//
// NAMED DISHES. A dish of masterwork quality or better is given a name when it is made (Dishes.Name, kept on its
// CompDish). The first time a bar serves a plate of a given name, word of it gets about: the review quotes the name
// and the bar's reputation rises by two. The last thirty names served are remembered (BarWorld.famed).
//
// HAPPY HOUR (HappyNow, set on the menu). The bar may name a stretch of its day, one to four hours long, with a
// price of its own from half to the full worth of a plate. While it runs, plates are charged at that price in place
// of the menu's, reviews judge that price, and seats fill half as fast again. There is none during a banquet.
//
// SOUNDS (Sound). Coins ring on the bar when a diner pays, a small bell when one sits down, and a gong for the
// critic taking a seat and for a banquet beginning. They are heard from where the bar stands.
//
// LAST POUR (hadSake, sakeOut; LastPour from BarTick; CatchBoard.Wanted). A bar that pours sake notices when the
// last bottle in its reach is gone: while it is open, the moment there was sake in reach and now is none, the host
// says so over the bar ("That is the last of the sake") and a message says the cellar wants a brew. Until sake is in
// reach again the catch board's "to cook" list carries a line asking for a brew of sake for that bar.
//
// RING OF THE HOUSE (ringDay, ringCount, songDay, songEarlyDay; Ringed from Finished; in ClosedUp; EarlyBird from
// BarTick). The ringed plates are the masterwork and legendary ones (RING ON THE TICKET). When three of them have
// been eaten at a bar in one day (not at a banquet), the bar is said to be "on song": a note over it and a message
// at the third, and a line when it is closed up that night. The next day, an hour before it opens, word has got
// round: one of the regulars who is not on the map comes early, and is waiting when the doors open.
//
// BRAZIER WARMTH (brazierDay; Brazier from BarTick; BrazierWarm; in the room's warmth). The small brazier the bar
// wears in winter (SEASONAL DRESS FOR THE BAR) really warms now. In winter, once a day while the bar is open, the
// host feeds it a log of wood from the stock ring, if there is one. While it burns (that day and the next), a
// diner seated at the bar out of doors does not mind the cold, however cold it is ("warm by the brazier in the
// cold"). Indoors the room's own warmth counts as before. No wood in the ring, no warmth, and the bar's text says
// so in winter.
//
// THE CHIME RINGS (chimeUntil; ChimeRings from BarTick; OS_Bar_WindChime; in PatienceAt). The wind chime the bar
// wears in summer (SEASONAL DRESS FOR THE BAR) rings when there is wind. In summer, while the bar is open, once an
// hour, if the wind on the map is up (the game's wind speed 0.6 or more), one hour in three the chime stirs: a soft
// sound of thin tubes, a note over the bar, and for that hour diners waiting at the bar are a fifth more patient.
//
// STOLEN LUCK (stolenCoin; Pocket from Finished for the rival's diner; CoinForSale from BarTick). The rival's
// paid diner (A RIVAL'S DINER) now and then (one visit in two) tries to pocket the framed coin hanging within six
// cells of the bar. A host at their post may catch them at it: more likely the better their eyes and the higher
// their Social skill (three in ten, and three more in a hundred for each level, times their sight). Caught, the
// coin stays and a message says so. Not caught, the coin is gone, and a message says it is missing. It turns up
// again in the packs of the next trader who comes onto this map (a pawn trader of another faction), for sale
// with their other goods: a message says who has it. Buying it back and hanging it again brings its luck back.
//
// WALL OF FIRSTS (framedFirsts; FrameFirst after the plate is paid; CompFramedFirst on OS_FramedFirst;
// BarProgress.Frames). Other firsts are framed too, once each for each bar, like the good-luck coin: the first
// five-star review (a clipping), the first plate eaten by the critic (the critic's card) and the first banquet
// (its menu). Each comes boxed by the bar with what it is, the bar's name, the diner's and the date written on
// it. Three or more framed things within six cells of the bar (these, the framed coin, the founding plaque) read
// as the bar's history, and a regular's plate is half a star better for it ("under the bar's history on the
// wall").
//
// KITTENS ON THE MAP (kittenPawns; Kitten in FeedBowl; KittenNear; in CatCheck, Finished and the kitten for a
// regular). The kittens in the box behind the bar are real now: when the bar cat has one, a newborn cat of the
// colony's is set down by the bar. It eats like any animal of the colony's, so it must be fed. While one is
// within the cat's range of the bar, a diner the bar cat has not already charmed is charmed by it one time in
// four (a quarter star, "a kitten tumbling about under the stools"). When a regular is given a kitten, one of
// these goes with them, carried off in a basket. A kitten that dies or is lost is one fewer in the box.
//
// THE KITTEN GROWS UP (grownNames, grownYears, grownUntil, grownBy; GrownCat in Finished). Once a year, the
// first time a regular who has one of the bar's kittens (KITTEN FOR A REGULAR) is served, they have brought the
// cat along, grown now, in a basket on the counter. For the next eight hours every diner served is charmed by it
// (a quarter star, "a grown cat in a basket on the counter"), and a message says whose it is. The bar's text says
// while it is there.
//
// A PRESENT FROM THE CAT (OS_Filth_DeadRat; giftDay, giftAt, giftFound; CatGift from BarTick; in Finished;
// OS_CatPresent). A bar cat that is mousing (THE MOUSER) now and then leaves what it caught where people will see
// it: in the small hours (3h to 6h), one morning in four, a dead rat lies on the floor a few cells from the bar.
// It is filth like any other (a mop clears it, the inspector counts it), but while it lies there, each plate
// served loses half a star ("a dead rat on the floor by the counter"). The first colonist to come within two
// cells of it is touched, in spite of everything: a small memory and a note over their head.
//
// SAVING UP (savedNames, savedSums; SaveUp, from JarShare; OS_BoughtWithTips). With the real tips jar on, each
// member of staff keeps count of the coin the jar has put down by their bed. Once it comes to a hundred silver,
// they go and spend it: a hundred silver is taken from beside their bed (if the haulers have carried most of it
// off, they find they had not saved after all, and the count starts again), and in its place lies something
// they have bought themselves: a small piece of clothing, or now and then a small sculpture. A message says
// what, and they are pleased with it for some days. Only coin counts, not the paper shares.
//
// THE STRONGBOX (OS_Strongbox; BarProgress.StrongboxNear; boxSilver; in Pay, TakeFromTill and ClosedUp). With a
// strongbox within six cells of the bar, the takings go into it as they are paid rather than onto the floor by the
// counter. When the bar is wiped down for the night the box is emptied: its silver is set down beside it for the
// haulers to carry off. The real tips jar is paid from the box first, so it never finds the takings gone. The bar's
// text says how much is in the box. Takings in the sea's own coin (PEARLS FOR SILVER) still go on the floor.
//
// EEL CHOIR (ChoirOn, Choir from BarTick, choirTold; BarProgress.Choir; OS_EelDream). Three or more glowing fish
// (a luminous, rainbow or stormborn counterpart) in the show tanks by a bar hum together at night (20h to 5h).
// While they do, every diner's patience is a quarter longer and a review now and then mentions the humming (a
// quarter star). Once an hour of the night every colonist asleep within ten cells of the loudest tank dreams
// strangely: a memory for a day, good or bad by chance (OS_EelDream). The first night it happens, a message.
//
// THE MIMIC ON THE PLATE (PlatesWalk from BarTick, hourly; platesFled; CompDish.restless in Cooking.cs). Each hour,
// every stack of restless plates in the stock ring has one chance in eight that a plate of it gets up: the plate
// is gone, and where it lay there is a live fish animal of its fish (FishKinds.OfFish), wild, small and in a
// hurry. A message says so. It can be hunted like any other. The ledger counts the plates that got away.
//
// THE FISH THAT ORDERS (fishOrderDay, glowUntil, glowFish, glowCannibal; FishOrders from BarTick; in PatienceAt
// and Finished; BarProgress.LegendaryInShowTank). A legendary fish in a show tank by an open bar, once a day at
// some moment in opening hours, taps the glass at the host and is fed a plate from the stock ring: a plate of its
// own kind when there is one, half the time (it asks for it), any plate otherwise. The plate is gone. Then it
// glows for a day (a flash at the tank now and then): every diner's patience is a third longer, and every review
// is a quarter star better ("the legendary <fish> in the tank glowing"). If it ate its own kind the line says so,
// and the glow is a sickly one: half a star instead, and the diner was unsettled. No plate, no glow.
//
// SWALLOWED WHOLE, AT THE BAR (RingReturned, in Finished; rings, the ledger's count). A ring found in a fish's belly
// (Swallowed.cs) and kept in the stock ring is given back to the next regular who sits down: it was theirs, lost at
// sea long ago. The ring is used up; the review is a whole star better ("and the host gave back a ring a fish had
// swallowed: it was theirs"), the bar's reputation rises by three, and the regular thinks well of the host for good
// (OS_RingReturned, an opinion that does not fade for a year).
//
// THE COOK'S FOLLOWING (followNames, followN, FollowedToday; counted where a review sends compliments, read in
// PatienceAt and Finished). Every "compliments to" in a review counts for that cook, for good. At ten the cook
// has a following, and a message says so. On a day when a cook with a following has had a plate of theirs
// served at this bar (the day's cooks, as TEA FOR THE COOK counts them), word is about that they are in the
// kitchen: every diner's patience is a quarter longer, and reviews say they were glad of it. (The idea had only
// the followers wait longer; here it is every diner on such a day.)
//
// CALLED TO THE COUNTER (praisedTonight; CalledOut, from ClosedUp; OS_CalledToCounter). Every "compliments to"
// in a review (COOK'S NAME ON THE REVIEW) is noted against the cook's name. When the bar is wiped down for the
// night, a cook complimented three times or more that evening is called out to the counter: a message says
// so, any diners still seated applaud (a note over each), the cook has a larger memory than the compliment's
// (+8 for two days), and the bar's reputation rises by one. The notes are cleared at every closing. The cook
// is not walked to the bar; it is the call and the applause that count.
//
// TOAST TO THE REGULAR (fiveRegular, toasted; set in Finished, read in ClosingDrink and Finished). When the plate
// that earned the evening's five stars was a regular's, the closing drink is raised to them by name and the
// message says so. From then on that regular is greeted as known at this bar whoever is behind it: their wait
// is halved as it is for one the host knows, and the first time it happens the review says so ("greeted by
// name, after the toast").
//
// THE GOOD BOTTLE (ClosingDrink; OS_AgedSake from the sake rack, MisoCrock.cs; OS_ClosingDrinkAged). The closing
// drink takes a bottle of aged sake from the stock ring before a plain one. Over aged sake the memory is the
// larger one (+10 for two days, not +6 for one), the apprentice learns half as much Social again, and the
// message says it was the good bottle.
//
// SECOND HELPING (staffCook; StaffCooked, from the cooking postfix in Cooking.cs; in FamilyMeal). The bars on a
// map remember who last cooked a staff meal there. At the family meal, when there are three or more staff meals
// in the stock ring, that cook (if they are not the host or the apprentice, and are free, fit and the colony's)
// is called to sit down and eat with them. When the cook eats with the host the two have the family meal's
// memory of each other, and so with the apprentice; and the message says who cooked it.
//
// TRIMMINGS ON ORDER (TrimmingsLine, from the catch board under the shopping list). While any bar on the map has
// standing orders on, the catch board adds up the fish trimmings the map's open bills will want: every bill
// not suspended, at any work table, whose recipe takes trimmings (staff meals, fish stock, bar snacks and the
// rest), counted for each time it is still to be done (a bill done "forever" or "until there are" counts
// once). If the map has fewer trimmings than that, the line says how many are short; otherwise nothing is
// shown. Trimmings come from cleaning fish.
//
// COURSE PACING (JobDriver_DineAtBar.courseAt; PaceTicks; pacedPlates, rushedPlates; in Finished; OS_BarClock,
// BarProgress.BarClockNear). The diner's driver notes the tick of each course as it comes: the tasting plate,
// the soup, a bar snack and the plate itself. A diner who has had three or more of these, any three of them
// within PaceTicks (1500 ticks, a little over half an hour), was rushed: half a star off ("the courses rushed
// one on another"). With a bar clock within six cells the host paces them instead: no diner is rushed, and
// one who has had three or more courses thinks half a star the better of it ("the courses paced by the
// clock"). Banquets are not counted. The inspect pane counts both.
//
// THE TASTING MENU (tastingMenu, menusSold, TastingMenuPrice, TakesMenu; JobDriver_DineAtBar.menu, menuAsked;
// in BeginSoup and Finished). With "Offer the tasting menu" ticked, a wealthy diner, a magnate or the critic
// who sits down while fish stock is in reach and the condiment set can make a tasting plate takes the tasting
// menu: they pay sixty silver up front, as soon as they sit, and are given the tasting plate at once rather
// than after a wait. The soup course comes to them whether or not the soup course is ticked; then the plate;
// the drink as ever; and shaved ice after whatever the weather, if there is ice and berries. Nothing more is
// charged for the plate, the tasting plate or the ice: what they pay at the end is only their tip, reckoned
// on the menu's sixty. A diner who had all five courses says "the whole of the tasting menu". The inspect pane
// counts the menus sold.
//
// MISO CROCK (OS_MisoCrock, Building_MisoCrock in MisoCrock.cs; OS_AgedMiso; AgedMisoName, lastSoupAged;
// JobDriver_DineAtBar.misoAged; in BeginSoup and Finished). The crock itself is in MisoCrock.cs: a store for
// tubs of miso that turns up to ten of them into aged miso every ten days. What the bar does with it is
// here. The soup course takes a tub of aged miso before a tub of young when both are in reach, and a bowl
// of soup made with aged miso is a star and a half where young miso is a star ("after a bowl of aged miso
// soup"). The cold-weather tip is the same for both. Young miso is made as it always was.
//
// SNACK BOWL ON THE COUNTER (OS_SnackBowl; BarProgress.SnackBowlNear, queueSnack, bowlOffers; in QueueTidy and
// the inspect string). A bowl kept within the bar's six cells. Without it only the seated help themselves to
// bar snacks. With it the host, when free, offers the bowl down the queue: each time the queue is looked
// over, anyone in it who has not had a portion has one chance in ten of being offered one. They pay for it
// as the seated do (and take a drink with it, SNACK AND A DRINK), and their wait in the queue starts again
// from nothing. One portion a queuer. The bar's text says how many portions are left in reach whenever a
// bowl is about, and counts the portions handed down the queue.
//
// SNACK AND A DRINK (snackDrinks, snackDrinkSilver; in BarSnack; the inspect string). Salt sells the bottle.
// A waiting diner who helps themselves to bar snacks takes a drink with them at once if the bar is pouring
// and has it in reach: sake first (if "pour sake" is on), else tea (if "pour tea" is on). One bottle or pot
// is used and paid for there and then at the bar's usual drink price (twice its market value), on top of
// the snack. A note over the diner says what it came to. It has nothing to do with the drink poured with
// their plate later, which they may have as well. The bar counts the drinks sold this way and the silver.
//
// A WORD AT THE DOOR (wordFaction, wordFrom, wordDue, wordsKept; set in Finished at SEEING THEM OUT, WordAtDoor
// in BarTick). A regular who has been seen to the door speaks of the bar where they go next. One time in six
// (and only one such word at a time) their people hear of it: on the next day, an hour after the bar opens,
// a party of that faction is called to the map as the bar's invitations call them, and a message says on
// whose word they came. If the faction has turned hostile, or the bar is shut that day, the word comes to
// nothing. The bar counts the parties that came this way.
//
// THE REAL WALK (WalkOut, DoorCell, walksOut; JobDriver_SeeOut, OS_SeeOut; in Finished at SEEING THEM OUT).
// When the host sees a regular to the door they now really go: a short job walks them to the nearest door
// of the bar's room (or, for a bar out of doors or in a room with no door, to a cell five or six paces
// off), where they stand a moment facing the way out, and back to their post. While they are gone they are
// not at the post, so no plate is served unless a second host is at theirs: that is the cost of the
// courtesy. A drafted host, or one who cannot reach the door, does not go, and the seeing-out is told as
// before. The walk is never further than twelve cells. The bar counts the walks.
//
// NAME ON THE CORNER (cornerWho, cornerPlates, cornerTag, tagDay, tagVisits; CornerPlate in Finished,
// CornerTagVisit in BarTick; drawn by BarMap beside the patron's seat). The bar counts the plates each
// regular has had in the regulars' corner. The first to reach ten has their name put on a small brass tag
// there: a message says so, and while the corner is kept the tag shows under the first seat on the map
// ("Okuda's corner"), as the patron's reserved seat does. The tagged regular tips a tenth more in the corner
// ("under their own name"), and comes back a little sooner: once a day after opening, one time in six, if
// they are out in the world and visitors are on the map, they are brought with them. One tag a bar. If the
// tagged regular dies or is no longer a regular the tag comes off, and the next to reach ten has it.
//
// CORNER CUSHION (OS_CornerCushion; BarProgress.CushionNear, cushionSeconds; in Finished). A cushion kept
// within the bar's six cells is the regulars' corner's: it cannot share the stool's cell, so it is told of,
// not drawn on the seat. A regular sat in the corner (THE REGULARS' CORNER) with the cushion about is
// comfortable. Their wait counts half in the review (on top of what being known does), which is as near as
// the bar comes to "twice as patient": the cushion does not change how long they will sit before walking
// out. And one time in five they stay for a second plate: another of the same dish is taken from the stock
// if there is one, and paid for at the bar's price ("and stayed for a second plate, comfortable on the
// corner's cushion"). The bar counts the second plates.
//
// ROTA ON THE DOOR (OS_RotaBoard; BarProgress.RotaBoardNear, Favours, favGuest, favDay, favCalled, favCame;
// RotaDoor in BarTick; in Finished). A small board within the bar's six cells that shows who serves which day
// of the five-day week. It does something only for a bar with a rota set. A regular favours whichever of the
// two has served them more (three servings at least, and more than from the other). With the board up, once
// a day after opening, one time in four, a regular out in the world who favours today's server has read it
// and comes: they are brought as regulars are (visitors are called once if none are about), and a message
// says whose day drew them. And any regular served by the one they favour, on a day the board is up, tips a
// tenth more ("having seen on the board who was serving"). The bar counts the regulars the board has brought.
//
// THE APPRENTICE'S REGULARS (KnownToBoth, bothKnown; in Finished and the host's line). The apprentice already
// keeps a memory of their own of the regulars they serve while they stand in or take their days on the rota
// (WHO SERVED YOU), so a regular's usual is put down whoever is on. What this adds is the regular's side of
// it. A regular whom both the host and the present second know (three servings from each) is known to the
// house: a message says so the first time, and from then every plate of theirs is a quarter star better
// ("known to both behind the bar"), whichever of the two serves it. The second's own count of regulars known
// now shows in the bar's text while they are the one serving. A new second starts from nothing, and the
// regulars known to both with the old one are forgotten as such.
//
// THE HOST'S VERDICT (verdictDish, verdictDay, verdictUsed; set in HostPlate, read in Finished and the inspect
// string). A host who ate a plate from the stock before service (THE HOST'S PLATE) knows that dish today and
// can say what it is like. The first diner that day to be given the same kind of dish, with the host at the
// post, hears it described and thinks half a star more of the plate ("the host having eaten one that morning
// and said what it was like"). Once a day, for the one diner. The inspect string says which dish the host
// can speak for until it has been said.
//
// THE LAST PLATES (LastPlates, beside LeftoverSlices in BarTick; lastPlatesDay, lastPlatesEaten;
// OS_LastPlates). The backlog called this "family meal", but the bar has a family meal already, before
// service. This is the other end of the night. Once after closing, with the seats empty, the bar looks over
// its stock for plates that will have gone off before it next opens (their time to rot where they lie is
// less than the hours until opening). If there are any, the staff who are about (the host, then the
// apprentice) sit down to them together: each eats one such plate (the soonest to spoil first), is fed by
// it, and has a small lift for a day; a message says how many were saved from the bin. Plates beyond the
// staff are left where they are. Nothing happens if nothing would spoil.
//
// REMINDER CARDS (OS_ReminderCard, OS_MakeReminderCards; CardName, cardsSent; in Bookings at noon). Printed
// cards, cut from wood at a crafting spot, six from five logs. A host with Social 8 confirms the evening's
// bookings at noon by sending word, as before, and uses no cards. A host with less could not: now, with a
// stack of cards in the bar's reach holding one for each booking, they send the cards instead (the cards are
// used, one a booking), and the bookings are confirmed just the same: a party that would have cancelled says
// so at noon, and one confirmed comes on time. With too few cards nothing is sent and none are used. The bar
// counts the cards it has sent.
//
// CANCELLATION LIST (cancelGuest, standInDay, standInCalled, standIns; in Bookings and the booking book's lines).
// When the host's word at noon finds that a booked party has cancelled, the host offers the freed evening to
// one of the bar's regulars who is out in the world (not on the map, alive, still known). A message says who
// has taken it. From an hour before the booking hour that regular is brought to the map as regulars are
// (Regulars.Bring, which needs visitors about to arrive with: they are called once if there are none), and
// dines as a regular does. If they cannot be brought before closing the offer lapses quietly. With no regular
// to ask, nothing happens. The bar counts the evenings filled this way.
//
// STANDBY STOOL (OS_StandbyStool; BarProgress.StandbyStoolNear, stoolDay, stoolSaves; in Bookings and Finished).
// A folding stool kept within the bar's six cells. When a held seat has been given away and the party turns
// out to have been only late, the host puts the stool out for them instead of sending them off: the booking
// stands (no one-star review, nothing struck off), visitors are called if none are about, and a message says
// so. It costs something: each booked diner that evening has half a star less ("on a folding stool, their
// seat having been given away"). The stool is not a seat of its own; the party sit as seats come free. The
// bar counts the bookings the stool has saved.
//
// READING THE PARTY (PartyRead, ReadWord, readTold; ReadParty in BarTick; the held-seat order and the inspect
// string). A seat held for a booked party that has not come is held for an hour, and nobody knows whether
// they are late or not coming. A host with Social 10 or better, standing at the post, can tell once half the
// hour has gone: a message says which it is, and from then the "Give the held seat away" order and the
// inspect string say it too ("they are only late" or "they are not coming"). The read is always right. A
// lesser host, or one away from the post, learns nothing until the hour is up, as before.
//
// WORD FROM THE HOUSEHOLD (sentBy, sentName, sentCount; in Bookings, Finished and the booking book's lines). A
// bar with a regular household is recommended by it. When a day's booking is a new name (not a party coming
// back, not a household), one time in four it comes on a household's word: a message says who sent them.
// That party treats its first evening kindly: each of them who dines tips half as much again ("sent by the
// ... household, and minded to be pleased"), whether or not they got what they asked for. If they did get it
// they are remembered as any party is, and may become a household in their turn. The bar counts how many
// parties have come this way (sentCount).
//
// HOUSEHOLD'S SEAT (houseSeat, HouseSeatKept; the "Named seat" button in the booking book; in the seating
// loop, Finished and the inspect string). One regular household may be given the bar's last seat as their
// own, with a small brass plate. On an evening that household has booked, nobody else is sat in that seat
// from opening until their hour (after it the booking's own rules hold the seat or give it away), and each
// of the household who dines tips a quarter more ("at their own seat, their name on a brass plate"). On other
// evenings the seat is anyone's. The plate can be moved to another household or taken off at any time, and
// comes off by itself if the household stops being one the bar knows.
//
// TURN A BOOKING DOWN (CanRefuseWedding, RefuseWedding, CanRefuseTable, RefuseTable; buttons in the booking
// book, BookingBook.cs). A wedding that is booked can be refused politely any day before its own: the couple
// go elsewhere, the bar's name falls by one (failing it on the night costs four or more), and the next
// wedding is asked for in the usual time. A named party that means to come back (THE SAME TABLE) can be told
// not to before the day they are due: they are forgotten, their evenings with them, for half a point of
// reputation. Each asks to be confirmed. Neither can be undone.
//
// BOOKING ALERT (BookingShort; Alert_Booking in BookingAlert.cs). What today's booking still wants that the
// bar's stock cannot answer, as lines for the alert on the right of the screen. A wedding booked for today:
// fewer plates in stock than guests, or no legendary dish for the centrepiece. A banquet within a day: fewer
// plates of a course's style than the party is owed (a course of "anything" counts every plate), or none of
// the fish the magnate asked for. A regular's birthday booked at this bar: no pressed cake in reach. The
// list is empty when nothing is booked or nothing is short.
//
// THE FIRST CHILD (BarWorld.coupleChildMet; ChildYears, childBill; in Finished). Two years (120 days) after
// their wedding the bar's couple have a child, and bring it. The child is not a pawn: it is told of on the
// plate of the first of the pair (BarWorld.coupleA) whenever both halves are on the map. It eats a half
// portion, which is half the dish's value on the bill. It is never served drink. And it judges nothing but
// the sweets: with a matcha sweet in reach it has one (the sweet is used) and the plate is half a star
// better; with none, a quarter star worse. The first time, a letter says the couple have brought their
// child. A new couple starts again with no child.
//
// SEATS FOR TWO (PairFor, PairSeat, pairsSeated; in the queue's seating and in Finished). When the one at the
// head of the queue is half of the bar's couple (Regulars.OtherHalf) and the other half is on the map as a
// guest and not yet eating, the two are seated together or not yet: the free seat is theirs only if a seat
// next to it is free as well (not the regulars' corner, not a seat held for a booking), and then both sit at
// once, the other half leaving the queue if they were in it. If there is no pair of seats the couple wait
// and the seat goes to the first in the queue who is not one of them. Seated side by side, each plate has a
// quarter star more ("side by side"), on top of what being here together already gives. They still order a
// plate each: the idea's shared order was not built.
//
// LEFTOVER SLICES (LeftoverSlices, beside CloseUp in BarTick; OS_LeftoverSlice). Slices of a cut cake that
// have not been handed out when the bar's hours are over and its seats are empty go to the staff: the host
// first, then the apprentice, one each while slices last (so a single slice goes to the host alone). Each
// gets a small lift for a day and a message says who ate. Any slices beyond the staff are thrown out: a cut
// cake does not keep, and tomorrow's diners get none of yesterday's.
//
// CAKE STAND (OS_CakeStand; BarProgress.CakeStandNear, CakeShown, cakeShownDay; CakeStandWatch in BarTick; in
// Finished). A glass stand built within the bar's six cells. The cake is not carried to it: while a pressed
// cake is in the bar's reach and the stand is near, the cake is "shown". On the morning of a booked wedding,
// once the bar is open and before the party's hour, a shown cake draws people in: visitors are called once
// (as the bar's invitations call them) and a message says why. Until the cake is cut that day, every plate
// that is not the wedding party's gets a quarter star for having the cake to look at. Once it is cut, or on
// any other day, the stand does nothing but look well.
//
// PATRON'S LETTERS (nextPatronLetter, patronFish, patronFishUntil, patronFishN, patronFriendUntil; PatronPost
// in BarTick; in Finished). A bar with a patron hears from them between banquets, every four to seven days,
// never while a banquet is offered or on. The letter is one of three. They ask after a fish the bar sold
// yesterday or today: if five plates of it go out in the next three days word gets back and the bar's name
// rises by one and a half. They send a friend: the first wealthy diner or better in the next four days is
// that friend, by name, pays half as much again and is announced. Or, with the critic due within three days
// (and the bar well enough known to be visited), they warn of it and say in how many days. A bar that loses
// its patron loses all three.
//
// THE SCREEN'S ROOM (ScreenNear, DirtSeen, screenHid; in Finished, EndBanquet and the inspect string). Diners
// now see the floor. With six or more pieces of filth in the bar's stock ring a plate loses half a star ("the
// floor in sight of the counter was dirty"), unless the patron's painted screen (OS_PaintedScreen) stands
// within six cells of the bar: then the kitchen is hidden, nothing is lost, and the bar counts the plates the
// screen saved today (screenHid, saved with the day). A banquet party that dines with the screen standing
// says so in the evening's letter. The inspector is not fooled: the inspection counts filth as before. Both
// looks are cached (250 ticks) and not saved.
//
// EMPTY CHAIR (hadPatronSeat, chairSlight; ChairWatch in BarTick; in the banquet's letter and Finished). A bar
// with a patron remembers whether a patron's seat stands by it. If the seat was there and is gone (taken
// down, burnt, or moved out of reach), the patron hears of it: a message says so at once. Their next banquet
// starts half a star down, on every plate of the evening ("the patron's seat having been taken away"), and
// the letter that books it says why. Putting a seat back before the banquet does not undo the slight, but
// the patron sits in it. The slight is spent when that banquet ends, or if the patron is lost.
//
// THE PATRON SITS (patronPawn; chosen in Seat; in Finished). At a patron's banquet, with a patron's seat by the
// bar that can be stood on, the first of the party to be seated is the patron. They are sent to the patron's
// stool and not to the bar's own seat (which is kept for them all the same, so the count of seats is as it
// was), "The patron takes their seat" shows over them, and being first seated they are first served. Their
// own review is half a star better and says who they are. With no patron, no patron's seat, or the stool
// blocked, the banquet seats everyone at the bar as before. The mark is dropped when the banquet is over.
//
// PUPIL RETURNS THE VISIT (returnDue, returnUntil; set in MasterJudge; ReturnVisit in BarTick; OS_PupilReturned).
// A season (fifteen days) after a master's visit that went well, the pupil is asked to cook one plate for the
// teacher's bar. A letter says so. For the next five days, any dish the pupil cooked themselves that lies in
// the teacher's bar's stock ring is taken as the plate: the first one found, so put the best there. A
// masterwork or better gives teacher and pupil a mood that lasts twenty days (OS_PupilReturned) and each bar
// two points of reputation; an excellent plate is thanked for and gives one point to the pupil's bar; less
// than that is eaten and nothing said. If no plate comes in five days the asking lapses quietly. The
// teacher's bar must stand on the same map (FAMILY TREE's TaughtBy finds it); with none, nothing is asked.
//
// THE MASTER WALKS IN (masterSitting, masterDish, masterQ, masterSince; MasterVisit, MasterJudge, MasterSat;
// JobDriver_MasterSits, OS_MasterSits). The master's visit is no longer only a letter. When it falls due the
// plate is set aside as before, and the teacher is given a job: they walk to a free seat at the pupil's bar
// (or, with none free, to a cell beside the host's post), sit facing the bar for ten game minutes eating it,
// which feeds them and is recreation for them, and when they stand up the plate is judged and the letter
// comes, as it did. If they cannot be given the job (drafted, no way there), or have not sat down and
// finished within three hours, the visit is judged at once in the old way, so it is never lost.
//
// TEACHER'S KNIFE: see TeachersKnife.cs. Given in OpenForGraduate; a quarter star in Finished while one is in reach.
//
// FAMILY TREE (FamilyTree, TaughtBy, AllBars; the ledger's house lines; BarWorld.threeHouses, FameScroll.cs). The
// ledger of any bar in a lineage shows the whole line: the first house at the top, each pupil's bar under
// its teacher's, a step further in for each generation, every bar with its reputation and its host, and this
// bar marked. A bar's teacher's bar is the one that bears the name it was taught at, or failing that the one
// whose host or apprentice taught its first host. Bars on every map of the colony are looked at. A bar with
// no teacher and no pupil has no tree and shows nothing. The first time a line reaches three generations
// (a pupil's pupil has a bar), it is written on the fame scroll, once for each first house.
//
// LANTERN LIT (BarMap.DrawLateLanterns; in WakeOwls; the inspect pane). While a bar's late shift is on, every bar
// lantern within its decor reach is drawn lit: a warm glow over it that breathes slowly (FestivalGlow.png, the
// glow shader, amber). The lantern is how the night owls find the place. Without one by the bar only half of
// them are kept up for the late shift (the same half every night, by a fixed roll on each visitor), and the
// bar's pane says the late shift has no lantern to be found by.
//
// SAKE FIRST (in Finished, with the night owl's tip; owlBottles, owlTeas; the ledger). A night owl served on the
// late shift asks for a bottle before any plate. With sake in reach they get one: it goes on the bill at
// twice its price, is worth half a star, and the review says so. With none in reach they take tea if there
// is a pot (nothing charged, nothing lost) and say that too; with neither, nothing is said. The ledger counts
// the bottles opened for night owls, how many of those were poured after midnight, and the times tea had to
// do instead.
//
// ASKED FOR BY NAME (exportHouse; houseSent; ExportFits, ExportHouseNote; where Exports makes an order; in
// ExportReady, PackCrate, ShipExportNow, CrateBack). When an export order goes out with bottles that carry a
// house's label (HouseLabel.cs), the buyer's faction remembers the house. Their next order, if it is for
// something that is bottled under a label (soy, aged soy or sake) and a bar of that name still stands on the
// map, asks for that house's bottles only and pays a fifth more for them. Only bottles with that label count
// toward the order and only they are packed. The order's letter, the bar's pane and the board say whose
// bottles are wanted. Goods put back from an opened crate keep the house's name on them.
//
// COURIER'S WORD (lastCourier, courierWord; set in CourierCheck and Finished; used where Exports makes an
// order). The courier goes home and says how they were treated. One who collected the order at 20h or later,
// or before 5h, was kept waiting past dark: the next order from their faction is a fifth smaller. One who then
// sat down at the bar and gave four stars or more was fed well, which is what they remember instead: the next
// order from their faction is a fifth bigger. The word is used once, on that faction's next order, and the
// order's letter says which it was. A courier who neither waited past dark nor ate carries no word.
//
// THE CRATE (OS_ExportCrate; cratePacked, exportCrate; PackCrate, CrateOk, CrateLost, CrateBack; in ShipExport,
// ShipExportNow, CourierCheck and Exports). "Send the order" now packs the order first. With the host at
// their post, the goods are taken from the ring and a crate is set down at the host's cell; only then is the
// courier sent for. The crate is a thing like any other: it can be hauled, it burns, and a raider can carry
// it off. When the courier reaches the bar's ring the crate goes with them, wherever on the map it is, and
// the silver is paid. If the crate has been destroyed or taken off the map before then, the order is lost:
// no silver, the goods are gone, and the house loses a point of reputation. If the order lapses or the buyer
// turns hostile while a packed crate stands, the crate is opened and the goods put back where it stood.
// Without a courier the unseen runner takes the crate as before.
//
// CELLAR BOOK FROM THE BAR (UseNote, usedToday, usedWas, usedDay; UsedYesterday; the ledger's "Cellar book"
// button; Dialog_CellarBook.Lines). Wherever the bar takes one of something out of its stock to use it (a
// side, a drink, a bottle, a pot of stock: every place the bar splits one off a stack), it notes the kind,
// if it is one of the things the cellar book keeps. At the turn of the day today's notes become yesterday's.
// The ledger has a "Cellar book" button that opens the same window as a soy cask's does, and the window now
// ends with a line per bar and kept thing used yesterday: how many that bar used, and how many days the
// map's whole store of it will last at that pace. The notes are not saved: after loading, a bar has no
// yesterday until a day has gone by.
//
// CASK LABEL: see HouseLabel.cs. In Finished the pour of two-year soy quotes the bottle's cask label.
//
// TWO-YEAR SET (OS_CondimentSetVintage, OS_MakeCondimentSetsVintage; TwoYearSetName; in Finished, where the
// side is set out). The sushi counter makes six two-year condiment sets from four wasabi roots and one bottle
// of two-year soy. Kept in reach of a bar, one goes out with a raw dish to every wealthy diner and every
// magnate, before any other set, and is worth a star and a half ("with wasabi and the two-year soy"). So the
// bottle is not kept for two guests only. The critic and a magnate are still poured from the bottle itself
// when there is one, but not on top of a two-year set: one or the other. Other diners get the sets they had.
//
// ON THE HOUSE (tastingFree, the "Tasting plates on the house" button; tastingGiven; in Finished; the ledger).
// Switched on, a regular or the critic who was given a tasting plate while they waited is not charged the
// six silver for it. They say so in the review ("after a tasting plate on the house") and think a quarter
// star the better of the place. The two sides that went on the plate are still used up, which is the cost.
// Everyone else pays for theirs as before. The ledger counts the plates given.
//
// TASTING PLATE TALLY (tastingSold, tastingStayed; counted in the diner's wait and in Finished; the ledger).
// The ledger counts the tasting plates sold to diners kept waiting, and how many of those diners were still
// there to be served and pay. The difference walked out anyway. One line: "Tasting plates sold: 14, and 11
// of those diners stayed to be served (79%); 84 silver from the plates." So what the plates are worth as
// patience can be read. A diner eating their tasting plate now is counted as sold and not yet as stayed.
//
// PICKLES ON THE SIDE (in Finished, where the dish of pickles goes out; pauperPickles; the ledger). Most of this
// idea was already PICKLES (below): pickled radish and scallion, a side for any dish, which keeps. What is new
// is the pauper. To somebody with a thin purse a dish of pickles is not a stand-in for the right garnish, it is
// the garnish: they give the full half star for it, not the quarter ("and the pickles were garnish enough"),
// and it is not put on their bill. The ledger counts the dishes of pickles given so.
//
// WINTER HERBS (BarProgress.HerbShelfWarm; in HerbsFresh; the inspect pane). Potted herbs do not stand frost.
// While the air where the herb shelf stands is below freezing the shelf gives no sprig, watered or not; in
// a room kept above freezing it carries on all winter. With more than one shelf by the bar, one warm shelf
// is enough. The pane says which is the case whenever it is freezing out of doors: that the shelf is frozen
// and wants a heated room, or that the herbs are being kept warm indoors. A shelf that thaws gives sprigs
// again at once if it was watered today or yesterday (watering goes on in the cold).
//
// NAMED HERBS (HerbName; in Finished, where the sprig from the herb shelf goes on the plate). The sprig is no
// longer just a sprig: it is shiso with raw fish and with the grand dishes, mitsuba with stews and hotpot,
// and sansho leaf with grilled and fried dishes, and the review names it ("with a sprig of shiso from the
// shelf"). A diner whose own taste is the style of the plate in front of them knows the herb belongs there
// and gives the quarter star twice ("the right herb for it").
//
// WILTED: see Picked.cs. Where the side is set out in Finished, a garnish over three days from the field earns
// a quarter star, not a half ("gone limp").
//
// KITCHEN GARDEN TALLY (garnishAll, garnishPicked; GarnishCount, where the side is set out in Finished; the
// ledger's house lines). Every garnish or side set out beside a plate is counted under the season it was
// served in, and so is every one of them that was "picked this morning" (Picked.cs). The ledger gives one
// line: for each season with any served, how many were picked that morning out of how many, and the share
// over the whole year. A planter by the bar that earns its keep shows a high share in the growing seasons;
// one nobody harvests shows none. Permanent summer counts as summer and permanent winter as winter.
//
// RIVALRY BEHIND THE BAR (tallyDay, tallyHost, tallySecond, tallyA, tallyB; counted in Finished; TallySettle in
// BarTick; the inspect pane; OS_AheadBehindBar, OS_BehindBehindBar, OS_TallyBetweenFriends). While host and
// second host both serve, the plates each one served that day are counted. The day after, if six plates or
// more were served between them and one is two or more ahead, the tally is settled: the one ahead is
// pleased for a day (+3) and the one behind is not (-3). If the two like each other (each thinks 20 or
// better of the other) neither minds: both get a small lift (+2) for a good day's work side by side. The
// inspect pane shows the running tally while both are at their posts.
//
// PICK THE SECOND POST (postPick, postPicked; the "Second post" button; in SecondPost; DrawExtraSelectionOverlays).
// The second host's post is two cells along the bar from the host's, which in some rooms is a wall. On a bar
// with the "Second host" button there is now a "Second post" button too: click a cell to stand the second
// host there. It must be standable, within four cells of the host's own post, and not a seat or the host's
// post. The same button's menu puts it back to the usual place. While the bar is selected the
// post in use is edged in pale blue, picked or not. A picked post that stops being standable (something
// was built on it) is ignored, and the usual one is used, until it is clear again.
//
// BRANCH, NOT MOVE (branchOf; the "Open as a branch" button; BranchFrom; BranchWord; Branches; the inspect pane).
// A bar that has not served a plate yet, on a map with a bar that has, may open as a branch of that bar and
// leave it standing. The branch takes the first bar's name with a word added: "harbour" if there is water
// within five cells of it, else "east", "west", "north" or "south" by where it stands from the first bar. It
// starts with half the first bar's reputation and keeps its own from then on; nothing else is shared, and it
// needs its own host. The branch's inspect pane names the house it is a branch of, and the first bar's lists
// its branches. If the first bar is taken down the branch simply stands on its own; if the first bar's house
// is moved, its branches follow the house to the new counter. A branch cannot open a branch of a branch: it
// may only be made from a bar that is not one itself.
//
// REOPENING NIGHT (reopenDay, reopenTold, oldPlace; set in MoveHouseFrom; ReopenNow; ReopenNotice in BarTick;
// in the seating chance and Finished). The first evening after the house has moved (that day from 17h; the
// next day if it moved after closing time) the regulars come to see the new room. A message says so when
// the evening begins, the seats fill half as fast again until closing, and every regular who eats there that
// evening says a line about the old place in their review and gives a quarter star for the occasion.
//
// TAKE A NUMBER (LookRound, called in QueueTidy for those who hold a ticket; ticketLooked; in Finished). The
// ones who hold a numbered ticket (NUMBERED TICKETS: past second in the line, with a bench) no longer drift
// anywhere: they stay within twelve cells of the bar and have something to do there. Now and then one walks
// over to a sight within those twelve cells, a fish tank, the scroll of names, the guest book or the trophy
// board, with a note saying what they have gone to look at; and one who has strayed further is walked back
// to the nearest such sight, or to the bar if there is none. A diner who looked round while they held a
// number sits down in a better humour: a quarter star, said in the review. Their number is called as before.
//
// TOLD THE WAIT (toldStayed, toldLeft; ToldWait, where somebody joins the queue; the bar's text). When
// somebody joins the queue and the wait for their place is over half an hour (QueueWait and 250 ticks for
// each one ahead of them in the line, above 1250: in practice the fourth in the queue), a host who is there tells them so, and they decide at
// once. Regulars, and half of the rest (it is the person, not the day: the same ones are always patient),
// say they will wait, and having been told they queue half an hour longer than they would have before they
// give up. The others thank the host and go now: they leave the queue at once and it does not count against
// the bar's name as a queuer giving up does. With no host at the bar nobody is told and all is as before.
//
// CHALKED SPECIALS (CompMenuStand, in TankCount.cs; Special, in Serve where a diner chooses for themselves;
// specialFor; in Finished). The menu stand shows the fish of the day and the dish of the house when it is
// selected. And a diner at a bar with a stand, choosing for themselves, takes one of those two two times in
// three when there is a plate of it in the stock: a dish of the fish of the day first, else the dish of the
// house. The review says they took the special chalked on the stand. A pauper still takes the cheapest.
//
// READING THE MENU (menuGoing, menuRead; ReadMenu, called for each queuer in QueueTidy; BarProgress.MenuStand).
// With a menu stand by the bar, somebody waiting in the queue now and then walks over to it. When they get
// there a note says what they have picked (a dish in the stock of the style they like, or whatever is there),
// and having chosen they are moved to the front of the queue, behind anybody who read before them: the host
// seats first those who know what they want. Each queuer goes once. One who wanders off before reaching
// the stand has simply not read it. Nothing is saved.
//
// RUSH FATIGUE (rushDay, rushCount, rushTotal, wornDay, wornWho; counted in RushOrder; WornNow, in the diner's
// wait; ended in Finished; the ledger and the bar's text). The bar counts the orders its host leaves to rush,
// today's and all of them. The fourth in one day wears the host out: a message says so, and the next day the
// first plate that host serves is slow (nobody is served by them before waiting 300 ticks, as with a raw
// apprentice), and its review says the host was worn. After that one plate they are themselves again. It
// follows the one who rushed: if somebody else is behind the bar next day, nothing is slow. The ledger's
// house section gives today's count and the total.
//
// THE COUNTER SHOW (CounterShow, looked at afresh every sixty ticks; the driver's sawShow; in the diner's wait
// and Finished). While the host who left to rush an order is working a bill within six cells of the bar, the
// diners seated and not yet served watch them cook: their wait does not count at all for as long as it
// lasts, they take a little recreation from it if they have the need, a note goes up over each of them once,
// and the review says they watched it made. A counter further off is out of sight and gives no show. (COOKED
// IN FRONT OF YOU still gives its half star for the plate itself.)
//
// WHO SERVED YOU (standIn, standServed, standTimes; StandTidy; in Knows, Served and Finished). A review of a
// plate served while the apprentice stands in says so and names them. And the regulars keep the two faces
// apart: the one standing in has a memory of their own, beside the host's, of the regulars they have served.
// After three servings they know a regular as the host would (the usual put down before they ask: the wait
// counts half and the tip is a quarter more), whether or not the host knows that regular too. The host's own
// memory still waits untouched while they are away. A different stand-in starts from nothing.
//
// A HOST IN THEIR OWN RIGHT (soloFor, soloPlates, journeyman; SoloPlate, in Finished where the server learns;
// JourneymanOn; in the diner's wait, SecondWanted's bonus in Finished, the bar's text). The bar counts the
// plates its apprentice serves alone, while covering for the host. At 200 a letter says they are a host in
// their own right, and from then on, for as long as they are this bar's second: covering for a host who has
// gone to rush an order they are no longer slow (no 300 tick wait); and at a long bar with "Second host"
// switched on (which the letter switches on if the bar has five seats) every review written while both are
// called to their posts is a quarter star better for two hosts behind the bar. This is not the graduation to
// a bar of their own (GRADUATION, which goes by Social and takes them away): it keeps them here. The count
// is the apprentice's own and starts again with a new apprentice.
//
// ORDERS MESSAGE BY DISH (orderLines, orderLinesDay; filled in StandingOrders; in its message and in the tip
// of the menu's "Standing orders" line). The morning's standing orders are remembered dish by dish: how many
// plates of each were ordered and at which table. The message names them (the first three, then "and n
// more"), and resting the mouse on the menu's "Standing orders" line shows the whole of the morning's list
// with the day it was written. A game message has no tip of its own, so the full list is on the menu.
//
// YESTERDAY'S SALES ON THE BOARD (fishDay, fishNow, fishNowN, fishWas, fishWasN; SoldFish, in Finished;
// FishSalesLine, read by the catch board). The bar counts the plates it sells by the fish they were made of,
// today's and yesterday's. The catch board has a line for each bar with what it sold yesterday by fish, the
// most sold first, and after each how much of that fish the colony has in store on the map now, so the board
// reads as demand against stock. A bar that sold nothing yesterday has no such line.
//
// HOT DAY, COLD PLATES (HotDay, hotTold, hotFor; in Serve where a diner chooses for themselves, in Finished,
// HotNotice in BarTick). Over 30 degrees outdoors nobody wants a stew, a hotpot or anything off the grill. A
// diner whose taste is for those asks for something raw instead, and whoever chooses for themselves takes a
// cold plate while there is one in the stock ring. If there are only hot plates left they eat one and mind:
// half a star off, said in the review. Asked-for dishes, pointed-at fish, sets and flights are served as
// ordered. The first time each day that an open bar finds it that hot, a message and a note over the bar
// say that it is a day for sashimi and chirashi, and the bar's own text says so while it lasts.
//
// SIDES SWITCHBOARD (sidesOff, sideUsed, sideSeason; Side, SideUse, SideNames; on the menu under "Cook a
// pointed-at fish to order"). Six things the bar hands out without being asked each use something up: shaved
// ice with berries, a shaving of ambergris, the drink poured for a fish they did not get, tea over ice, the
// two-year soy for the critic and magnates, and sake over ice. The menu has a tick for each, all on to begin
// with, and beside each how many times it has been handed out this season (the count starts again when the
// season turns). With one unticked the bar keeps that stock back and the diner goes without: no star for it,
// and for the fish they did not get, the half star off that the drink would have saved.
//
// ICE FOR THE DRINKS (icedSakes, iceCups; SakeOverIce, in Finished where the sake is poured; a line in the
// ledger). On a day over 25 degrees outdoors, a bar with a block of cut ice in reach pours its sake over ice,
// unless it is warming it at a fire: the review says so and is a quarter star better. One block does for
// twenty cups: the bar takes a block from its ring when it starts on one and counts the cups down. With no
// block in reach and none started, the sake is poured as it always was. The ledger counts the cups.
//
// CATCH OF THE HOUR (CompDish.boat, set in Dishes.Judge; boatFor, filled in Serve and read in Finished). A
// dish whose main fish had been landed less than an hour when it was cooked, and was not live fish from a
// tank, is "straight off the boat": the dish says so where it says what it is made of, a stack keeps the
// word only while every plate on it has it, and at the bar the plate is worth a quarter star, said in the
// review. The hour is read off how far the fish had gone towards rotting, so fish frozen the moment it was
// landed counts as well however long it lay in the freezer.
//
// YESTERDAY'S FISH (heldBack, StaleDays; where Serve has settled on a plate; a line in the ledger and the bar's
// text). The critic and a magnate are not handed a dish whose fish was three days landed or more when it was
// cooked (CompDish.age) while a dish of the same fish cooked fresher stands in the stock ring: the freshest
// such dish goes out instead, of the same kind of dish if there is one, and the old plate stays for somebody
// who minds less. The bar counts the plates held back, in the ledger under the regulars and in its own text.
// Flights and sets are not looked at, and neither is a dish from before freshness was kept (age below 0).
//
// THE TANK AT FEEDING TIME (feedRush, set in FeedTanks; in BarMap.DrawTankFish; TankBubble.png). For five
// seconds of game time after a bar feeds its tank, the fish drawn in every tank by that bar leave their rounds
// and crowd into the corner the food went in at (the far right), jostling a little, and a few bubbles rise
// there. They ease in over the first second and back out over the last. Not saved: it is only a picture.
//
// FAT FISH (fedRun; Fatten, from FeedTanks; CompFishGrade.fattened). The bar counts the days running on which
// its tank was fed. On the seventh the fish in the tanks by it have fattened: every stack there that is not
// yet legendary and has not been fattened before comes out one specimen grade better, with a look rolled for
// the new grade. It happens to a fish once only (the stack remembers, and fattened fish do not stack with
// lean ones), and the count starts again, so fish put in later get their own week. A day missed starts the
// count again. The bar's text shows the count.
//
// FEEDING AS A SHOW (feedHour, showSaw; in FeedTanks, Finished, a button on the bar; OS_WatchedFeeding,
// OS_ThrewTheFood). A button on a bar with a tank sets the feeding hour (or none, which is how it was: the tank
// is fed as soon as the bar is open). With an hour set the host waits for it, so the tank is fed with diners
// at the bar. Everyone seated then watches: a small good memory each, and each of them gives the half star
// for the fish coming up to feed for certain, where the rest of the day's diners give it half the time. If
// there is a child among those seated who is not of the colony, the host lets them throw the food in, which
// the child remembers for longer. With nobody seated at the hour the tank is fed all the same, without a show.
// A day the hour is missed (no host, no trimmings) is made up as soon as it can be, that same day.
//
// RESERVED IN THE TANK (spokenFor, pointBills, spoken, spokenBy; Reserve, called in BarTick; Spoken, asked by
// SeasonBills.Allowed_Post; BarMap.DrawTankFish; SpokenTag.png). A fish a diner has pointed at is spoken for.
// While that diner sits unserved, one stack of that fish in a tank by the bar (the smallest, so as little as
// may be is held back) is kept out of every bill but the one the bar itself ordered for a pointed-at fish:
// where the game asks a bill whether a thing may go into it, the answer for that stack is no. It is let go the
// next time the bar looks after the diner has been served or has left, and at once if the bar is closed for a
// banquet or taken down. In the tank a small paper tag swims along over the fish that is spoken for, and the
// bar's own text says which fish is kept for whom. Nothing of this is saved: the bar works it out again.
//
// WHO GOT IT (gotFrom, gotBy; WhoGotIt, called in Finished where the pointed-at fish is weighed; OS_TookMyFish).
// A diner points at a fish in the tank and waits. If somebody else is served the last dish of that fish first,
// the bar notes who. When the one who pointed is then given something else, their review names the diner who
// got it, and each thinks a little less of the other for a day. Nothing is noted while another dish of that
// fish is still in the stock. Not kept across a save.
//
// TIDY ORDERS (orderBills, orderAdded, orderOurs; noted in CookToOrder; TidyOrders in BarTick). "Cook to order"
// puts plates on a counter's bills. The bar now remembers which bills it touched and by how much. Once nobody
// is sitting unserved any more (served, or gone), what the bar added and nobody has made yet is taken back off
// each bill, and a bill the bar created itself that is left asking for nothing is removed from the counter. A
// bill the player made is only ever reduced by what the bar added to it, never removed. Not kept across a save.
//
// THE KNIFE ON THE TICKET (CookAtWork, looked at afresh every sixty ticks; in JobDriver_DineAtBar where the wait
// is counted; BarMap.DrawTickets; Ticket_Knife.png). While a colonist is working a bill for a dish at a bench
// within the bar's ring, the kitchen can be seen to be at it: every unserved diner's ticket carries a small
// knife on its corner, and their wait is counted at half speed, so they sit twice as long before walking out.
//
// FOLLOWERS WITH ONE BAR (fiveOnce; in BarMap.Follow). A bar that is the only one on its map keeps a following
// too, but it is harder won, there being nowhere else to go: a diner follows it on the second time they give it
// five stars. The first time is only noted (the last sixty such diners are remembered). So followers' night, the
// follower's toast and the bottle shelf's following all work with a single bar. With two or more bars the rule is
// as before: one five-star review is enough.
//
// THE FOLLOWER'S SEAT (Eldest; toastDay, toastUntil; in Finished with followers' night; the ledger's house
// section and the inspect text). The longest-standing of a bar's following is named on its ledger. On followers'
// night, when that one has eaten, they stand and propose a toast to the house: for the next hour every diner
// who finishes a plate there tips a tenth more, and the review says so. Once a followers' night.
//
// SISTER BARS (sister, kept on both; SetSister, Sister; a button on the menu; in PoachCrowd, where a queuer gives
// up, and the inspect text). Two bars on one map can be declared sisters from either one's menu. Sisters do not
// win each other's followers by price. One who would give up queueing at a full bar is sent over to the sister
// instead, if she is open with room in her own queue, and no reputation is lost for it. A bar has one sister;
// declaring another, or ending it from either side, frees both. (The guest book was always one book for the
// whole colony, so there is nothing to share there.)
//
// A PRICE WAR (markupWas, cutRun, priceDay; PriceWar in BarTick; the inspect text). Each bar notes once a day
// whether its markup is lower than it was the day before, and for how many days running that has been so.
// When two bars on one map have each cut their prices three days running, the town decides the colony's bars
// are cheapening themselves: both lose three points of reputation, a message says so, and the count starts
// again. A day without a cut ends a bar's run. One bar cutting alone is only being generous.
//
// THE CLOSED SIGN (ClosedWhy, worked out afresh every hundred ticks; shown by BarMap.DrawStars and UnderName
// where the evening's word would go, and in the inspect text). A named bar that is not serving says why under
// its name: "shut" if it has been closed by hand, "day off", "opens at 10h" outside its hours, "sold out" when
// it is open with nothing in the ring to serve, "host away" during an apology, or "no host". An occasion's
// word, when there is one, still comes first.
//
// A PAINTED STAR (HalfStars, UnderWord, StarCheck in BarTick, starsShown; BarMap.DrawStars in MapComponentOnGUI;
// StarGold.png, StarHalf.png; OS_Bar_StarChime). The stars under a named bar's name are small gold pictures now,
// not asterisks, and they count in halves: a star for every twenty points of reputation, a half for every ten,
// never fewer than one. A closed bar's stars are greyed. When a bar gains a whole star it has not held since
// it was last counted, a chime sounds and a message says so; losing one is silent. If the pictures are missing
// the old asterisks are drawn.
//
// A PAGE TORN OUT (GuestBook.cs: Scrawl, called from Walkout; TearOut costs this bar a point of reputation).
//
// THE COMPLAINT BOOK (complaints, complaintCauses, complaintDays; Complain, called in Finished for a review of
// one star; ComplaintLines, a section of the ledger). Every one-star review that was honestly given (not a
// rival's plant, not at a banquet) is written down with the day, who gave it, the dish, and what was wrong,
// read off the review itself: the wait, not being given what they wanted, the host's manner, or the dish. The
// book keeps the last thirty. Three of the same complaint inside a season (fifteen days) are called out in a
// message, with what would mend it. The ledger shows the season's tally and the last six entries.
//
// AN APOLOGY IN PERSON (apologyHost, apologyUntil; Apologise, a button while bad talk lasts; ApologyBack in
// BarTick; the inspect text). While a one-star review is being repeated in town, the host can be sent to say
// sorry in person. The talk ends at once. For half a day (30,000 ticks) the bar has no host: an apprentice
// covers if there is one, as on a day off. Then the host is back behind the counter, and the apprentice steps
// down again. The host is not walked off the map; they are simply not the bar's host for that time.
//
// SPECIMEN OF THE DAY (specimenDay; SpecimenOfDay; in Finished with the fish of the day and where the silver is
// reckoned; the inspect text). When a raw fish of the day's kind lies in reach of the bar as a prize or legendary
// specimen, the bar's inspect text says so. The first diner that day to have a dish of the fish of the day is
// served from that very specimen: one of it is used up, they pay double, the review says what they were shown,
// and they tell the town (reputation +1, and the next party comes within half a day). Once a day.
//
// THE TROPHY BOARD (TrophyBoard.cs; BarProgress.TrophyNear; in Finished before the tip, the inspect text, and
// BarMap.DrawTrophies). See there: a mounted legendary fish within six cells adds a tenth of a point of
// reputation for every plate of four stars or better, and is drawn on its board in the colours of its look.
//
// A FRIEND'S FIRST ORDER (goldFriend, goldFriendDish; set in GoldSeated, read where the order is picked;
// FriendOrdered, called from Regulars where a regular is made). The friend of means a gold-card regular brings
// orders whatever that regular's usual is, if it is in stock, with a mote saying so. If that plate is worth
// five stars they are a regular at once, without the toss of a coin others need. One friend at a time a bar.
//
// THE GOLD CARD'S SEAT (goldSeatIds, goldSeats, goldSeatNames; GoldSeat in Finished before the tip;
// BarMap.DrawBrassPlates and the name in MapComponentOnGUI; BrassPlate.png). The seat a gold-card regular first
// eats at once they hold the card is theirs at this bar from then on, with a message. Eating there again their
// review is half a star better. A small brass plate is drawn at each named seat, with the name under it when the
// camera is close, and the inspect text lists the names. A regular no longer one loses the plate.
//
// LAPSED REGULARS (Regulars.Lapsed, LapsedLine, WriteTo, CameBack, in BarProgress.cs; a button in the ledger
// under the regulars, and in Finished at the tip). See there: a regular a season away is marked on the cards,
// the best cook may write to them, and they come back hungry and curious, tipping a quarter more that once.
//
// SORT THE CARDS (Dialog_BarLedger.cardSort, CardsTable, CardRow; Regulars.Cards(sort, today) in BarProgress.cs).
// Clicking a heading of the regulars' table sorts by that column: names and usuals by the alphabet, most stamps,
// biggest tab, kept bottles first, or the next birthday counted on from today. The heading sorted by is marked,
// and clicking it again goes back to the usual order. The choice lasts until the game is closed; nothing is saved.
//
// SETTLING UP DAY (Regulars.SettlingDay, SettleNotice, in BarProgress.cs; in Finished at the tip and with the
// tab). See there: on the last day of a quadrum regulars with a tab come in, clear the whole slate and tip a
// fifth more.
//
// TABS THAT CARRY (carryTabs, on the menu under the tab limit; Regulars.Carried, SetCarried, Interest in
// BarProgress.cs; in Finished with the tab). With the box ticked a regular settles only what is past half the
// limit at each visit, so a tab really runs, and a tenth is added to a running tab each season. The fifth more
// for a four-star visit is paid on the part settled. The inspect line says the tabs are carrying.
//
// THE REMINDER (Regulars.ReminderLine, SendReminder, in BarProgress.cs; a button in the ledger under the
// regulars). See there: a polite note to a regular ten days into an unpaid tab, ten silver for the runner.
//
// MAKING IT RIGHT (Regulars.MakingRight, HouseFriend, in BarProgress.cs; called in Finished where a regular who
// pays in advance is charged, and at the tip). See there: three five-star visits running, an offer to pay back
// the written-off tab, and the player's choice between the silver and a friend of the house.
//
// SHAVED ICE (OS_ShavedIce, OS_ShaveIce; IceName; in Finished before the tip). A summer sweet: a block of ice
// shaved fine at the counter with citron squeezed over it, six cups to a block. It melts in a day in the open
// and keeps in an ice box. In summer, with a cup in the bar's reach, one is sold after the plate to a diner of
// plain tastes (a pauper or an ordinary purse): cheap, at the bar's price for a thing of its worth. It cools a
// temper too: a star lost to a long wait comes back, or the half lost to a wait. The review says so. Not at a
// feast, and never for the rival's diner.
//
// HOT SAKE (HotSake; in Finished at the wait and at the pour). In winter, a bar with a lit campfire or a stove
// that is burning or powered within its stock ring warms its sake. While it pours sake and has a bottle in
// reach, a diner's wait counts a quarter shorter (the warm cup comes out first), the review says the sake was
// warmed, and nobody who drinks it makes a scene. The bar's pane says when the sake is being warmed.
//
// RATTLED (rattledDay, rattledUsed, rattledWhy; Rattle in BarTick; Rattled; in Finished). The opposite of
// collected. A host who that day was drafted, was bleeding, or got into a social fight is rattled for the
// evening: the first long wait of the night costs half a star more than it would, and the review says the host
// was not themselves. One wait a night. A cup of tea before opening puts it right: a host who is collected is
// not rattled, whatever the day held. The bar's pane says when the host is rattled and why.
//
// TEA FOR THE COOK (dayCooks, dayCookN, dayCooksOf, topCook; cookTeaDay, cookTeaPending, steadyCook, steadyDay,
// steadyUsed; DayCook in Finished, CookTea in BarTick, SteadyDish from Cooking.cs where a dish is judged). The
// bar counts whose plates its diners ate each day. In the hour before opening, the cook who made most of
// yesterday's is sent for a cup of green tea from the ring as the host is, if a second cup is there. Once it has
// them calm they are collected too: the first dish they cook that day cannot come out below good, whatever the
// fish. One dish. The host's own cup is taken first; a host who is also the cook drinks once and has both.
//
// MATCHA SWEETS (OS_MatchaSweet, OS_MakeMatchaSweets; SweetName; in Finished at the tip). A small green sweet of
// matcha and rice, made four at a time at the sushi counter. Kept in the bar's reach, one is offered after the
// plate to a diner who is giving four stars or more: it is eaten there, sold with the plate at a good price
// (the bar's price for a thing worth what the sweet is, doubled), and the tip is a twentieth of the bill
// larger. The review says so. Not at a feast, and never to the rival's diner.
//
// MATCHA FOR THE CEREMONY ONLY (keepMatcha; on the menu; where a raw dish's side is chosen). A tick box under the
// tea ceremony's on the bar's menu. With it ticked the matcha in the bar's reach is kept for the tea ceremony:
// raw dishes are not dusted with it, and take whatever other side the bar has, as they would with none. For a
// bar that has little. The bar's inspect text says when the matcha is being kept.
//
// CEREMONY FOR REGULARS (Regulars.TeaVisit, TeaGiven, TeaHonoured; in BeginCeremony and Finished). The tea
// ceremony was for the critic and the magnate. With a jade tea set in reach, a regular's visits are counted as
// the host turns to them, and on the fifth they are made tea as well (if there is tea or matcha to make it
// with; if not, the offer waits for their next visit). It is done once for each regular, with a message, and
// from that day their tip is a tenth larger for good.
//
// QUALITY ON THE TEA SET (CompQuality on OS_TeaSet; SetQuality, SetTitle; in Finished with the ceremony;
// BarWorld.namedSets, FameScroll.cs). The jade set is carved with a quality, like an art piece, from the carver's
// Crafting. An excellent set or better adds a further half star to the ceremony, two stars in all. A legendary
// set has a name of its own (always the same for that set): the review uses it, and the first time a ceremony
// is made with it the name is written on the fame scroll with the bar and the host. A set carved before this
// round counts as normal.
//
// SPRING AND AUTUMN (FestivalDate, FestivalStyle, FestivalName, FestivalColour; BarMap.DrawFestivalLights;
// FestivalGlow.png). Two more festival nights, so every season has one: the spring thaw on the 8th day of the
// year, whose dish is raw fish, and the harvest on the 38th, whose dish is fried. They run exactly as midsummer
// (the 23rd, grilled) and midwinter (the 53rd, stews) do. And each night has its colour: while a festival is on,
// a string of five paper lights is drawn over the bar, swaying a little, pale green in spring, red at
// midsummer, amber at harvest and ice blue at midwinter.
//
// FESTIVAL STALL (OS_FestivalStall; BarProgress.StallNear; Stall in Festival, stallAt, stallSold, stallSilver). A
// small stall stood within twelve cells of the bar, out in the yard. On a festival night, while the evening is
// on, it sells the festival's dish to people passing who do not come in and sit: every half hour one plate of
// that style is taken from the bar's stock and paid for on the spot at the bar's price with the festival's
// quarter on top. Nobody is seated, nobody reviews it, and it does not count toward the fireworks. The night's
// closing message adds what the stall took. Without a plate of the festival's style in the stock it sells nothing.
//
// WATCHING THE FIREWORKS (WatchFireworks, at the first burst in Festival; OS_WatchedFireworks). When fireworks go
// up over the bar, after a festival or a wedding, everybody out of doors within thirty cells who is awake and on
// their feet sees them: colonists, guests, traders, anyone not hostile. Each takes a small good memory (+3 for
// two days), once for each display. The colony's own people who are not on a forced job, at the bar, or
// closing up stop where they are for a few seconds and turn to look, then go back to what they were doing.
//
// FIREWORKS FOR A WEDDING (whiteWorks; in Wedding and Festival; BarMap.Burst with a kind; FireworkWhite.png;
// BarWorld.coupleFireworks). A wedding that was a success and whose plates averaged four and a half stars ends
// the way a good festival does: ten bursts over the bar at closing, but in white and gold. The letter says so.
// If the couple became the bar's regulars that night they remember it: on their anniversary visits the tip is
// two and a half times in place of double, and the review says they still talk about the fireworks.
//
// LAST OF THE SEASON (in Finished before the tip; BarProgress.SeasonEnding, Regulars.SetUsual). In the last three
// days of a season, a dish of a fish that is at its best now and about to go out is a farewell plate: half a
// star more (to five at most), and the review says so. A regular who gets one takes it as their usual from then
// on, so it is what they ask for when the fish comes round again. Not at a feast.
//
// MOP AND BUCKET (OS_MopBucket; BarProgress.MopBucketNear; Mop in BarTick, mopAt; in JobDriver_CloseUp). A bucket
// and a mop stood within six cells of the bar. With one there, closing up (and the Scrub down, which is the same
// job) takes half as long, and while the bar is open somebody runs the mop round between plates: every two
// hours one piece of filth in the ring is gone. That stands in for "filth builds half as fast", since the dirt
// itself is the game's and not the bar's to slow.
//
// CLEAR THE RING (ClearRing; a second button beside Scrub down while the inspector is expected). The scrub clears
// filth, but food going off in the ring is the other thing the inspector counts. This order takes every stack
// in the ring that is no longer fresh and has the nearest free colonist who hauls carry each one, one after the
// other, to a stockpile cell outside the ring that accepts it (the nearest such cell to the stack). Nothing is
// forbidden and nothing is thrown away. Stacks no outside stockpile will take are left, and the message says how
// many, so the player knows what is still to be dealt with by hand.
//
// TEN CLEAN BILLS (Building_BarCertificate.GiltAt; in Inspection and BarMap.DrawCertificates; CertificateGilt.png).
// At a bar's tenth clean bill a letter says so and the certificate by it changes: a gilt frame is drawn over the
// wooden one, shining seal or not, and it stays. The inspector also treats such a bar as a known house and sends
// word a week ahead in place of a day, so the Scrub down button and the warning are there for seven days.
//
// THE INSPECTOR EATS (inspectorDue, inspectorPlates; InspectorAte, in Finished before the tip; set in Inspection).
// After a clean bill the inspector stays for a plate, and does not say who they are. The first visiting diner to
// finish a plate at the bar afterwards (not a colonist, the critic, the rival's diner or a feast guest) turns out
// to have been the inspector. Served four stars or better they write a line on the certificate (its inspect
// text counts them) and put the next inspection back five days. Served worse they pay and go, and nothing else
// comes of it. A failed inspection, or the next one coming round, ends the wait.
//
// ROUND IN RETURN (ReturnRound, in Finished before the tip). A diner who was poured a cup in a regular's round
// and then gives five stars buys that regular's next bottle, one time in three, if the bar has sake in its
// stock and the regular has no bottle standing: a bottle comes out of the stock and goes on the shelf in
// the regular's name at once, the bar is paid twice its price there and then, and the review says so.
//
// THE TOAST (Toast, from the round in Finished; OS_BarToast, OS_ToastedWith). When a regular stands the bar a
// round from their own bottle and the host is at their post, the host raises a cup with them: a small good
// mood for the host for a day, every diner seated thinks a little better of the host (a social memory), a
// note over the host, and the review of whoever poured says the host drank with them.
//
// THE HOUSE BOTTLE (houseCups; SetHouseBottle, a gizmo; in Finished). A bar with a bottle shelf within six cells
// can set one bottle of sake from its stock aside as the house's own: ten cups. A diner who gives five
// stars is poured a cup from it, with the host's compliments, and tips a fifth more. When the ten cups are
// gone the order comes back and another bottle can be set aside. The inspect pane counts the cups left.
//
// TEN THOUSAND PLATES (milestoneTold, MilestoneAt, Milestone in Finished; StatPart_FameScroll; Regulars.MostNow).
// A bar keeps count of the plates it has served, and four numbers matter: 100, 500, 1000 and 5000. Passing
// each brings a letter, five points of beauty on the bar itself for good, and room for one regular more in
// the colony (by the colony's best bar: six, then up to ten). The inspect pane says how far the next is.
//
// ANNIVERSARY PLATE (firstDish, annivPlateYear; AnnivDish; in Anniversary and Finished). The bar remembers the
// first dish it ever sold (a bar older than this remembers its dish of the house instead). On its
// anniversary it asks for that dish: the day's letter is followed by a message naming it, and the inspect
// pane says so. The first plate of it served that day at masterwork or better is written on the scroll
// of names as "<dish>, the house's first, N years on", with who ate it, and the bar's name rises by two.
// Once a year.
//
// A CARD FROM THE BAR (BarWorld.missed, missedDay, missedBar, cardDue; CardReady, SendCard, CardAnswer from
// BarTick; a gizmo on the bar). A missed birthday can be mended. For seven days after a regular's birthday
// went by without their plate, the bar that missed it has an order, "Send a card": forty silver from the
// colony's stores and one plate from the bar's stock (their usual, if there is one) go to them by pod. One
// to three days later they come back with whoever is visiting, the missed birthday is taken off the
// ledger's count, and a message says so. If they cannot come within the week the card is wasted.
//
// BIRTHDAY CANDLE (candleDay; Candle from BarTick; in Finished). While the regular whose birthday it is sits at
// the counter, a candle burns at their place: a small glow over them every second or so, and a note the
// first time. Everybody else whose plate is reviewed at that bar for the rest of that day gives a quarter
// of a star more for it. The inspect pane says a candle was lit today.
//
// READING THE SCROLL (the driver's readScroll; in the waiting toil and Finished; BarProgress.ScrollToRead,
// OnScroll). A seated diner kept waiting a quarter of their patience at a bar with a scroll of names within
// six cells (one name on it is enough) reads it: a note over their head, and a third of their patience is
// given back, once. If the plate they are then served has a name that is on the scroll, they had read of
// it: half a star more, and the review says so.
//
// COOK OF THE MONTH (monthNames, monthFives, monthOf, cookOfMonth; MonthRoll from BarTick and Praise; the sign's
// chalk in BarMap.MapComponentOnGUI; OS_CookOfTheMonth). The bar counts each cook's five-star mentions by
// quadrum. When the quadrum turns, the cook with the most (at least one) is the cook of the month for the
// next one: a message, a good mood that lasts the quadrum if they are on the map, their name chalked under
// the price on the bar's signboard, and a line in the ledger. A quadrum with no mentions leaves nobody.
//
// THE COOK COMES OUT (CookBow from Finished, BowTaken; JobDriver_TakeBow, OS_TakeBow; OS_MetTheCook). When an
// admirer has eaten, or a five-star review sends its compliments to the cook, and that cook is on the map,
// awake, not drafted, doing nothing that matters (idle, wandering or at leisure) and within twenty-five cells,
// they walk out to the bar and take a bow. The diner, if still there, thinks better of them (a social
// memory), the cook learns a little of talking to people, and a note goes up over the bar.
//
// STANDING ORDERS RESPECT THE LIMIT (OrderOf; in StandingOrders and ShoppingLine). The morning order never
// keeps more of the limited dish than the day's run, whatever the slider or the dish's own par says, so the
// kitchen does not cook plates the bar will refuse to sell. A bill already on the table asking for more is
// cut back, with a quiet message. The shopping list counts the same way, and the dish's tip on the menu says so.
//
// LIMITED ON THE SIGN (BarMap.DrawSigns and MapComponentOnGUI; LastBid in Finished). A signboard by a bar with a
// limited run shows the limited dish small in its corner while any is left, and chalks under the price how
// many are left ("3 left", then "last one", then "gone"). The last plate of the day draws a bid: if others
// are seated and the one who gets it is at least wealthy and as rich as anyone at the counter, they pay
// double for it, and the review says they outbid the room.
//
// SELL-OUT STREAK (soldStreak; in DeclareSoldOut and EarlyQueue). Selling out on three days running makes the
// bar "the place you cannot get into". From the third day of a streak the queue at the door next morning is
// five, not three, and the first of them is a magnate (BarWorld.magnateIds, as a magnate's friend is). A day
// with no sell-out, a day off included, ends the streak. The inspect pane counts it.
//
// THE IRON AT THE BAR (ironDay; in Finished; BarProgress.OldIronNear; OS_OldIronTrophy, Carcass.cs). An old
// iron, the harpoon cut out of the scarred Devil Whale, mounted within six cells of the bar is a talking
// point. A plate of the whale's own flesh eaten there (the devil's cut, or anything cut from its sashimi) is
// half a star better, and the host tells the iron's story to the first diner of each day: half a star more
// for them, with the iron's engraving quoted in their review. The inspect pane says the iron is there.
//
// NUMBERED TICKETS (tickets on the menu; in QueueTidy; ticketCalled). With "Numbered tickets for the queue"
// ticked and a waiting bench within six cells, only the first two in the line are kept at the bench. The
// rest hold a ticket: they are not walked back when they drift off, so they go about their visit and the
// doorway stays clear, and they keep their place. They will wait three times as long as a plain queuer
// before giving up (the bench alone makes it twice). When one of them comes up to second in the line their
// number is called ("Number up!") and they are walked back to the bench like anybody else. The place in
// the line is still drawn over each head.
//
// HOUSE COLOURS (houseColour on the menu; HouseColours, HouseColourNames, NameColour; BarMap.DrawCrests,
// crestMats; in MapComponentOnGUI). The menu has a button that steps through the house colours: none, red,
// gold, green, sky, violet, white. A bar with a colour has its crest, a small round mark in that colour,
// drawn on every noren and bar lantern within its six cells (the nearest bar's colour, where two bars reach
// the same one), and its name over the door is written in the colour while it is open. The curtain and the
// lantern themselves are not dyed: the pictures are painted ones and would turn muddy. So two bars on one
// map can be told apart at a glance.
//
// CURTAIN IN, CURTAIN OUT (norenOut, norenNight; NorenUp; in SetOutDone, ClosedUp, NorenWatch from BarTick,
// the diner's wait and the inspect pane). A bar with a noren now hangs it and takes it in. Setting out the
// counter at opening hangs the curtain, and closing up at night carries it in; they are part of those two
// jobs, not jobs of their own. The curtain only takes the edge off a wait while it is out. A bar that
// opened without setting out (the host slept through the opening hour) has its curtain still inside, and
// gets nothing from it that day. A bar that was not closed up leaves its curtain out all night: at four in
// the morning somebody finds a shut bar with its curtain out, and the bar's name loses half a point. With
// "Set out the counter at opening" unticked none of this applies and the curtain always counts, as before.
// The curtain is not drawn any differently when it is in.
//
// THE ANNIVERSARY EVENING (plaqueMade, annivFed; MakePlaque from Anniversary; in Finished; OS_FoundingPlaque,
// CompPlaque; BarProgress.PlaqueNear). The bar's anniversary was half price for everybody. Now a regular's
// first plate that evening is on the house instead (a token coin; each regular once), and the first time a
// bar keeps its anniversary it is given a brass plaque with its name and the day of its first plate, boxed,
// to be hung within six cells. The plaque is a handsome thing in a room, and on every anniversary kept under
// it each review is half a star better ("under the bar's plaque"). One plaque a bar.
//
// TWO SIGNS (BarProgress.SignsNear; TwoSigns; SignDraw; BarMap.DrawSigns). One signboard shows the fish of the
// day while a dish of it is in stock and the dish of the house otherwise, so the house dish goes unshown on
// just the days the fish is in. With a second signboard within the six cells, and both things to show, the
// older board shows the fish of the day and the other the dish of the house. The second board's draw adds
// to the first's at a lesser rate: seats fill 8% faster again. A third board adds nothing.
//
// CHALKED PRICE (ChalkPrice, HappyCheap; SignDraw; BarMap.MapComponentOnGUI). A signboard within six cells of
// a bar that has a dish of the house shows, chalked under the picture, what a plate of that dish costs at
// this hour: its worth, by the bar's name, the menu's price (or the happy-hour price) and the hour of the
// day, at normal quality, before anything the diner themselves adds. It is drawn as a small number when the
// camera is close. During a happy hour that is cheaper than the menu's price the number is drawn in yellow
// and the sign draws a little more custom (5% on top of what it draws already).
//
// SEASON'S CHANGE (seenStyle, seasonDay, seasonTreated; SeasonChange in BarTick; in Finished). When the season
// turns and a new style comes into favour, each bar says so once (the style, and whether its set menu is now
// the set of the season). On that first day, the first regular to take the set of the season has it on the
// house: they pay a token coin, the bar's name goes up a point and a half, and their faction thinks a little
// better of the colony (goodwill +3). One treat a bar a season.
//
// MORE FRIED AND STEWED DISHES (OS_Dish_Karaage, OS_Dish_Hotpot; Diners.StyleOf). Fried fish bites are a second
// fried dish, made as tempura is; the fish hotpot is a second stew, made with a pot of fish stock as the
// stew with stock is. With them every style has at least two dishes, so a flight, a set of the season or a
// diner wanting "something fried" or "a stew" has a choice.
//
// PAIRING (paired in Finished; pairings). A diner who takes a tasting flight at a bar that pours sake, and who
// is poured sake with it, has the bottle poured as three small cups, one to each plate, instead of one. It
// is the same one bottle. Nobody makes a scene over three small cups and no second bottle is bought that
// visit; the tip for a paired flight is doubled; and when the diner is the critic they write of the pairing:
// half a star more and a point of reputation. The inspect pane counts the pairings beside the flights.
//
// FLIGHT OF ONE FISH (OneFish in Flight; lastFlightFish, the driver's flightFish; in Serve and Finished).
// When the stock has three plates of one style all made of the same fish, the tasting flight is those three
// (the finest three of that fish) in preference to a mixed three, unless a mixed flight's best plate is two
// grades finer. Such a flight, nose to tail, is a whole star better than a flight already is, the review
// names the fish, and if the best plate's name goes on the hall of fame its note says so.
//
// CARAVAN SEND-OFF (SendOff in BarTick; OS_RoadBreakfast, OS_RoadBreakfastThought). While a caravan is being
// formed on the bar's map before nine in the morning, and the bar is open with its host at hand, every
// colonist going with it is given breakfast on the house: a bowl of rice porridge if there is one in reach,
// else a staff meal, else the plainest plate in the stock. It is not acted out (they are not walked to the
// bar): the food is used up, they are fed by it, and they leave with "a breakfast for the road", a better
// mood for two days that lasts on the road. Once a person a caravan (not again while the two days last).
// No food in reach, nobody is fed. A message says how many ate.
//
// RICE PORRIDGE (OS_RicePorridge, OS_MakeRicePorridge; PorridgeName; the top of Serve, FinishBreakfast;
// lastPorridge, the driver's porridge). A proper breakfast: rice simmered in fish stock with a pickle on top,
// made at a stove, four bowls from six rice, a pot of stock and a jar of pickles. It keeps a day. A bar that
// sells breakfast hands over a bowl of porridge in place of the staff meal whenever there is one in reach
// (the staff meal is still sold when there is none), and the diner thinks a whole star more of it.
//
// STAFF OUTING (the "Staff outing" button on the day off; Outing, OutingBack in BarTick; outDay, outBack;
// BarWorld.outingFish, outingDay; BarProgress.StaffCaughtToday; OS_StaffOuting). On the bar's day off, before
// two in the afternoon, a bar with a host and an apprentice both fit may send the two fishing together. It is
// not acted out: they are not walked to the water. Both have some recreation at once and a good memory of the
// day. Four hours later the catch is set down at the bar: one kind of fish (a common kind more often than a
// rare one), four of them and one more for every five levels of Animals the two have between them. That
// fish is the next day's fish of the day for every bar, and because the staff caught it themselves a dish
// made of it tips double and a quarter instead of double. Once a day off.
//
// CLOSED SIGN (BarMap.DrawClosed, closedMat; doorNotes, noteHour; in BarTick's day off and the inspect pane).
// While a bar is shut (switched off, on its day off, or outside its hours) a small wooden "closed" board is
// drawn on its counter. On the day off, each hour the bar would have been open somebody may find the door
// shut and leave a note under it (the better the bar's name, the likelier; five at most). Each note is one
// more diner seated at once the next day, on top of the three who always are. The inspect pane counts the
// notes on the day, and they are cleared when the day after is over.
//
// THE APPRENTICE SWEEPS (in CloseUp, Scrubber and ClosedUp; sweeps). A bar with an apprentice leaves the
// nightly closing up to them: the apprentice is asked first and the host goes to bed. Each night they do it
// they learn a little Cooking and Social from the quiet of it, and the bar counts the nights (the inspect
// pane says how many). Only when the apprentice is not fit or not free does the host close up as before.
// "Scrub down" for the inspector asks the apprentice first too. (The two do not share the job: one wipes.)
//
// OPENING UP (setOut on the menu; OpenUp in BarTick, SetOutPending, SetOutDone; setOutDay, setAskDay;
// JobDriver_OpenUp, OS_OpenUp). The mirror of closing up. With "Set out the counter at opening" ticked on the
// menu (it is by default), at the opening hour the host goes to the post and sets out the counter: boards,
// knives, cloths, about seven seconds of work, half that when the bar has an apprentice fit to help. Until
// it is done nobody new is seated. It can only hold the bar up for the opening hour itself: when that hour
// is over, or if there is no host able to do it, or somebody is already sitting, the bar is open regardless.
// A message says when the counter is set.
//
// HANGOVER BREAKFAST (hangPawn, hangDay; set in LockIn; HangoverBreakfast in BarTick; HasStew; OS_HangoverStew).
// The morning after a lock-in the host wants a stew. From six the next morning, once they are up and on the
// bar's map, the first stew in the bar's stock ring (fish stew or any dish of the stew style) is theirs: it is
// used up, the quarter of rest the late night cost them comes back at once, they are fed by it, and they
// remember it kindly for a day. With no stew by the bar they stay tired, and the wish lapses at midnight. So
// that the player can keep one by, the bar says so when the door is locked ("no stew in reach for the
// morning") and its inspect pane carries the reminder until the stew is eaten or the day is over.
//
// THE LOCK-IN, SHOWN (lockGuest, lockSeat, lockUntil; StageLockIn in BarTick; JobDriver_LockInSit,
// OS_LockInSit). The lock-in used to be a message and nothing to see. Now, when the door is locked for a
// regular, the two of them stay: as soon as the regular has got up from their plate they are sent back to
// their seat and the host to the post, and both sit there for an hour of the game's time with the bottle,
// saying a word now and then, before the regular goes home and the host to bed. Neither job is given while
// the pawn is drafted, downed or out of their mind, and either may be interrupted by the player or by
// danger; nothing else about the lock-in depends on it. The staging is not kept in a save: load in the
// middle of it and they simply get up. The lights are not lowered (the mod does not touch lighting).
//
// THE SHAMISEN (OS_Shamisen; BarProgress.ShamisenRank; MusicPct; in the diner's wait and the inspect pane).
// A real instrument on a stand, built within six cells of the bar; it has a quality, from the builder's hand.
// The house musician plays the best one in reach, and its quality sets how much longer diners will wait
// while they play: awful 15%, poor 20%, normal 25%, good 30%, excellent 35%, masterwork 42%, legendary 50%.
// With no shamisen by the bar the musician plays a battered one of their own, worth 15% (it used to be a
// flat quarter for everybody). The inspect pane says which is being played.
//
// A STRING BREAKS (playDay, snapDay, snapStopped; Snap from Tune; in CallMusician and Finished). The first time each
// day the musician starts to play, one evening in thirty a string snaps mid-tune ("Twang!"). With cloth in the bar's
// reach the musician restrings it there and then (one cloth is used) and plays on. Without, the playing stops for
// the night, and a message says so. Either way the diners laugh about it: one in three served for the rest of that
// day says so in the review.
//
// TUNED BY HAND (tunedDay; in CallMusician; Tuned; in MusicPct). Before the first playing of the day the house
// musician goes to the bar's shamisen and tunes it ("Tunes the shamisen"): a short walk and a moment at the stand.
// A shamisen not tuned today plays a grade worse (a masterwork plays as excellent; an awful one as their own
// battered one). The musician's battered shamisen needs no tuning. The inspect pane says when it is out of tune.
//
// RUNG TOO OFTEN (bellDay, bellNames, bellCounts, cooksToday; DishCooked from the cooking postfix in Cooking.cs;
// RangFor in DinnerBell; OS_RunOffFeet). Each time the dinner bell is rung for a plate, the plate's cook is
// counted for the day. A cook who rings five times in one day is "run off their feet" (a small mood penalty for
// half a day, a note over them) unless another cook has also cooked a dish on this map that day: then the work was
// shared, and nothing is said.
//
// RUNNER (Runner, in DinnerBell). With a dinner bell and an apprentice, the apprentice runs for the plate when the
// cook rings, if they are awake, free and not already hauling or cooking, so the host stays at the counter and
// service does not stop. Otherwise the host goes, as before.
//
// THE DINNER BELL (OS_DinnerBell; BarProgress.DinnerBellNear; DinnerBell in BarTick; bellAt; OS_Bar_HandBell).
// A hand bell within six cells of the bar. The bar only serves what lies in its stock ring, so a plate a
// diner is waiting for that is finished at a far stove sits there until a hauler gets round to it. With the
// bell, the cook rings: when a seated diner waits for a style the ring does not have and a plate of that
// style lies outside the ring within forty cells, the bell sounds and the host goes for it at once and sets
// it down by the bar (the game's own hauling job, given as an order). One fetch at a time, and not while the
// host is away rushing an order. Nobody is served while the host is on the way, as with a rushed order.
//
// RING ON THE TICKET (JobDriver_DineAtBar.FinePlate, envy, envyMet; Envy, EnvyPick; BarMap.DrawTickets; in
// Serve and Finished). A diner eating a masterwork or legendary plate has the gold ring (the one such plates
// wear on the floor) over their head while they eat. Those sitting on either side who have not been served
// yet see it and want the same dish ("The same for me"): when their turn comes they are given that dish if
// there is one in the stock, the best of them, before their own taste is asked (a request by a faction or a
// fish they pointed at still comes first). Having had it, they tip a quarter more ("the same as their
// neighbour's"). If there is none left they order as they would have. Not at a banquet.
// THE ENVIED PLATE RUNS OUT (EnviedRunOut, in Finished; OS_EnviedRunOut). A diner who asked for the same and
// found none left is a little put out: a small mood thought for half a day, and a tenth off their tip ("put out
// that the dish beside them had run out"). Unless the host is at their post and there are bar snacks in the
// ring: then the host comes over with a word and a small dish of snacks on the house (one is used), and nothing
// more is said of it ("consoled by the host with a word and a snack").
//
// SEASONAL DRESS FOR THE BAR (BarMap.DrawDress, dressMats; Textures/OpenSeas/Cooking/Dress_Spring, _Summer,
// _Fall, _Winter). Every sushi bar wears something of the season at its upper right corner, drawn over it by
// the map component as the tickets are: a branch of blossom in spring, a wind chime in summer, a spray of
// maple in autumn, a small brazier in winter. Where it is always summer or always winter it wears that
// season's. It is only a picture: nothing is built, saved or changed by it. (The idea had the bar's own
// picture change; an ornament drawn over it does the same without four copies of every bar.)
//
// GOOD-LUCK COIN (coinMade, coinSeason; FirstCoin from Finished, CoinLuck in BarTick; CompLuckCoin on
// OS_LuckCoin; BarProgress.LuckCoinNear). The first silver a bar takes is kept back and framed: when its
// first plate is paid for, a framed coin is put down by the bar, boxed, with the date, the bar's name and
// the diner's name written on it (the inspect pane and the description show them). A bar from before this
// was written frames the coin of its next plate. Each bar has one, once. Hung within six cells of a bar it
// is a little beauty, and once a season (fifteen days) it is worth a point of reputation to every bar that
// can see it. It can be sold, which is unlucky only in that it stops.
//
// KITTEN FOR A REGULAR (bowlFeeds, kittens; in FeedBowl and Finished; BarWorld.lifers; Regulars.Reviewed).
// A bar cat fed at its bowl twenty days (they need not be running) has a kitten, and the bar may have two
// waiting at a time; a message says so and the inspect pane counts them. The kittens are not animals on the
// map: they are in a box behind the bar until somebody asks. A regular with a gold card who is served a
// plate of four stars or more asks for one and is given it. They are then a regular for life (no bad
// review loses them), and their faction thinks better of the colony (goodwill +8). A letter says so.
// KITTENS (in Finished, with the tips): a regular who has one of the bar's kittens tips a sixth more ever
// after, and one visit in three they ask after the kitten's mother, which the review mentions.
//
// THE MOUSER (OS_CatBowl; bowlDay; FeedBowl in BarTick; MouserOn; KeepMice from the map's tick; in Faults).
// A bar that has its own cat (the stray from the back door) and a cat bowl within six cells feeds the cat
// once a day while it is open: the host puts one fish trimming from the stock ring in the bowl. A cat fed
// today or yesterday keeps the vermin down as long as it is alive and on the map: food lying in the bar's
// stock ring spoils a tenth slower, and the health inspector overlooks one piece of filth. No trimmings,
// no bowl or no cat, and the mice come back. The inspect pane says which.
//
// REAL COINS IN THE JAR (realJar on the menu; TakeFromTill; in JarShare). The staff tips jar is on paper
// unless "Pay the tips jar in real silver" is ticked. Then, when the jar is shared out at closing, the
// silver is really taken from what lies by the bar (within four cells of where the takings are put down),
// the ledger's takings for the day are lowered by it, and each share is carried off: put down at the foot
// of that person's own bed, or where they stand if they have none. So the staff's bedrooms grow richer and
// the bar's income is a tenth of the tips smaller. Each who shares is as glad as for a large share. If the
// takings have already been hauled away there is less to take, and the shares shrink to what was found.
//
// COOK'S NAME ON THE REVIEW (in Finished, before the review is written; OS_Complimented). A five-star
// review of a dish that has no name of its own, one time in three, ends "compliments to X", X being whoever
// cooked the plate (the name the dish carries for the tips jar). If that cook is a colonist on the map they
// hear of it: a good memory for a day (up to three at once) and a little Cooking experience. Named dishes
// already carry their cook's name, so they are left alone. Not at a banquet.
//
// CLOSING DRINK (fiveTick, drinkDay; ClosingDrink from ClosedUp; OS_ClosingDrink). When the bar has been
// wiped down for the night after an evening that sold out or earned a five-star review, and host and
// apprentice are both on the map, they share a bottle of sake from the stock ring: the bottle is used up,
// each has a good memory of it for a day (it does not stack), and the apprentice learns some Social from the
// talk. Once a night. No sake in reach, or no apprentice, and there is no drink.
//
// STAFF MEAL ON STANDING ORDER (StaffMealOrder, from StandingOrders). With the family meal on and the
// standing orders slider above nothing, the morning's standing orders also see to the staff: if fewer than
// two staff meals are within reach of the bar, enough to make two are billed at the nearest stove that can
// cook them (an existing counted bill for staff meals there is topped up, not doubled). It is done even on a
// morning when no dish sold the day before. A message says so.
//
// COURSES ON THE TICKET (JobDriver_DineAtBar.CoursesSoFar; BarMap.DrawTickets, courseMat; in Finished). The
// order ticket over a waiting diner shows a small gold pip for each course they have already had: the soup,
// a tasting plate, a bar snack. When the plate is reviewed the courses are counted: the plate, the soup, the
// tasting plate, the snack, a drink or tea, and shaved ice after. A diner given three or more has had a
// tasting: the review says so ("a tasting of four courses") and the tip is half as big again.
//
// MISO (OS_Miso, OS_MakeMiso; MisoName, lastSoupMiso, in BeginSoup; JobDriver_DineAtBar.miso; in Finished).
// Miso paste is made at a stove from raw plant food and salt, a long job (four tubs at a time; it keeps
// sixty days). With a soup course on and miso in the stock ring as well as fish stock, the cup of clear
// stock becomes a bowl of miso soup: one tub is used with the pot, and the course is worth a whole star,
// not half. When it is cold out (under 5 degrees) the diner is warmed by it and tips a fifth more. Without
// miso the soup course is as it was. (The idea had it fermented in a crock over days; here it is a recipe.)
//
// BAR SNACKS (OS_BarSnacks, OS_MakeBarSnacks; SnackName, SnackPrice, BarSnack; JobDriver_DineAtBar.snacked).
// Fish frames grilled crisp, made four portions at a time from fish trimmings at a stove or the counter and
// kept in the bar's stock ring. A seated diner who has waited two thirds of their patience and still has no
// plate takes a portion, once: it is used up, the bar is paid a small charge (4 silver), and a third of
// their patience is given back. It needs no host. Not during a banquet. Snacks keep ten days.
//
// SEEING THEM OUT (in Finished, after the review; Regulars.Sooner; OS_SawThemOut). When a plate earns five
// stars and the host knows the diner (a regular they have served three times), the host sees them to the
// door: a line over the host, a good memory for the host for a day (it stacks up to three), and the regular
// comes back a day sooner than they otherwise would. The host does not really leave the counter for it.
//
// THE REGULARS' CORNER (regularsCorner on the menu; CornerOn; in the seating loop of BarTick;
// BarMap.PickRegular; JobDriver_DineAtBar.corner; in Finished). With "Keep the first seat for regulars"
// ticked, and at least three seats, the bar's first seat is the regulars' corner (not during a banquet or a
// wedding). No stranger is sat there, however long the queue. A regular who is queueing is taken out of the
// queue and sat there at once; failing that, a regular among the visitors who has not eaten lately is sat
// there without the usual wait for chance. A regular served in the corner tips a quarter more ("in the
// regulars' corner"). The cost is a seat that stands empty when no regular is about. Off by default.
//
// THE SWAP ROTA (rota on the menu; RotaDay, RotaWants; in StandIn). A bar with an apprentice may keep a
// rota. The week has five days (three weeks to a quadrum; the day of the year, modulo five), and each can be
// ticked as the apprentice's day on the menu. On an apprentice's day, as soon as nobody is seated and both
// are fit to serve, the two change places (the same swap as when the apprentice stands in, so the host's
// days running stop counting and the apprentice's start: neither need tire of smiling). On the host's days
// they change back. If whoever's day it is cannot serve, the other still covers as before. With no day
// ticked there is no rota. The menu shows today's place in the week.
//
// THE HOST'S PLATE (hostPlate on the menu, hostPlateDay; HostPlate in BarTick; OS_HostPlate). With "The
// host eats before service" ticked on the menu, once a day while the bar is open and the host is at it, a
// host who is not already fed by the house eats one plate from the bar's own stock: the plainest plate there
// (lowest quality), never the pressed cake. They are then fed by the house as if by a staff meal (STAFF
// PERKS: a third faster at serving), and remember the plate: a small good mood for a day, more for a plate
// of good quality or better, most for a masterwork or a legendary one. It costs the bar that plate. Off by
// default. A staff meal eaten first does the same and costs no plate.
//
// CONFIRMED BOOKINGS (confirmDay, confirmed; in Bookings; a line in BookingLines). At noon on a day with a
// booking, a host with Social 8 or more sends word to the party. One time in eight a party (one seat's
// worth) cancels there and then, with a message, instead of leaving a seat held empty in the evening. What
// is left is confirmed: that evening nobody fails to come and nobody is late, so no seat is held. A host
// with less skill sends no word and the evening goes as before. A booking taken after noon is confirmed
// at once.
//
// WALK-IN LIST (heldLate, gaveUntil; GiveHeldSeat, the "Give the held seat away" order; in Bookings and
// BookedNow). A seat is now held for an hour on one booked evening in four, not one in eight: half the time
// the party never comes, as before, and half the time they are only late and arrive when the hour is up.
// The bar cannot tell which. While the seat is held, an order on the bar gives it to the queue. If the party
// never comes the gamble has paid: the seat earned for the hour and the deposit, if one is taken, is still
// kept. If they were only late they find their seat gone: the booking is lost, with a one-star review that
// counts double. A late party whose seat was kept is booked as usual when they arrive.
//
// THE SAME TABLE (tableName, tableWish, tableEvenings, tableDue, households; in Bookings and Finished;
// a line in BookingLines). A party that booked by name and had what it asked for comes back: six to
// fourteen days later, on a day the bar takes bookings, the day's booking is theirs again, under the same
// name and with the same wish (a message says so). Each evening their wish is met counts; a wish not met
// ends it, and so does the bar not taking their booking within fifteen days of the day they meant to come.
// After three such evenings the name is written down as a regular household (a message; reputation +2).
// A household goes on coming back the same way, and its plate leaves half as much again in tips whether
// or not the wish was met that night; only the bar failing to take their booking loses them.
//
// BOOKING BOOK (BookingLines; the "Booking book" button): see BookingBook.cs.
//
// THE COUPLE COME BACK (BarWorld.coupleA, coupleB, coupleDay, coupleWed, coupleCalled; Regulars.Couple and
// OtherHalf; CoupleVisit in BarTick; lines in Wedding and Finished). When a wedding is a success, two of the
// guests still at the bar (of one faction) are taken for the pair and become regulars together; the letter
// names them. A plate served to one of them while the other is on the map is worth half a star ("here with
// their other half"). On the day of the year they were married, from the next year on, a bar that is open
// sends for visitors of their people at the party hour and the two walk in with them; that day both leave
// double the tip ("on their wedding anniversary"). If either is lost from the regulars' book the pair is
// over. Not built from the idea: seats side by side and a shared set menu; they sit and order like anyone.
//
// THE CAKE (OS_Dish_PressedCake, OS_Dish_Make_PressedCake; CakeName, cakeSlices, cakeDay; in Stock and
// Finished). A tiered cake of pressed sushi, a long piece of work at the counter (Cooking 8, three times the
// fish of a platter). It is never on the menu: the bar's stock passes over it and nobody orders it. It is
// cut for an occasion: at a wedding (once that day), or when a regular is served on their birthday. One
// cake in reach is used and makes four slices; the diner being served and the next three each get one after
// their plate, worth a star ("and a slice of the cake"). The first cut is announced. It is a dish like any
// other otherwise: it has a quality and can be eaten at home.
//
// PATRON'S GIFT (PatronGift, from EndBanquet; OS_PaintedScreen). After the patron's third perfect evening
// they send a present for the bar: a painted folding screen, which cannot be built, arrives boxed by the
// bar and is installed where the player likes (it is beautiful and worth a good deal). After the sixth they
// send gold, sixty pieces, "towards a longer bar". Each comes once per patron, and the banquet's letter
// says so. A new patron starts the count again and may send their own.
//
// THE PATRON'S SEAT (OS_PatronSeat; BarProgress.PatronSeatNear; in Finished and BarMap.MapComponentOnGUI). A
// cushioned stool kept for the bar's patron. With one by a bar that has a patron, every course of the
// patron's banquet is half a star better ("with the patron in their own seat"). On every other day it
// stands empty with "Reserved" and the patron's name drawn over it (not when zoomed far out). A bar with
// no patron gets nothing from it but its beauty.
//
// MASTER'S VISIT (nextMaster; MasterVisit in BarTick). Once a season (every fifteen days or so) the teacher of
// a graduate's bar comes by while it is open and its host is there, if the teacher is a colonist, awake and
// on the map, and is given the best plate in stock. Nobody walks: the plate is used, a word floats over the
// teacher, and a letter gives their honest verdict by the dish's quality (normal three stars, good three and
// a half, excellent four, masterwork four and a half, legendary five). Four stars or more lifts the pupil's
// reputation by three and the teacher's own bar's by two; less costs the pupil one, and the teacher says
// what was wrong. With nothing in stock the visit waits a day.
//
// LINEAGE (BarWorld.graduateTeacher, graduateHouse; teacher, teacherHouse, lineageLeft; in OpenForGraduate,
// Finished, the inspect pane and the ledger). When an apprentice is offered a bar of their own, the world
// remembers who taught them and at which bar. The graduate's bar keeps both: its inspect pane and ledger say
// "of the house of ..." . Its first ten plates are each a quarter star better, on the teacher's name. And
// every five-star review the pupil's bar earns gives the teacher, if they are still with the colony, a good
// mood for a day (OS_PupilPraised).
//
// NIGHT OWLS (Diners.NightOwl; WakeOwls in LateShift; in Finished; ThoughtDef OS_NightOwlTip). One visitor in
// four is a night owl, by the same fixed roll that gives them a purse. While a bar's late shift is on, night
// owls among the visitors on the map do not sleep: every bar tick their rest is kept above half, and one who
// has lain down gets up again, so the late bar has somebody to serve. A night owl served on the late shift
// is named as one in the review, tips at least a tenth and half as much again, and puts a coin in the late
// host's own hand: a small good mood for the host for a day.
//
// COURIER (courier, courierUntil; CallCourier, CourierCheck; ShipExport, ShipExportNow). "Send the order" no
// longer makes the goods vanish on the spot. One of the buying faction's people comes in from the map's edge
// as a visitor whose place to idle is the bar, so they walk to it; when they are within the bar's stock ring
// the order is handed over (the goods go, the silver is paid, as before) and they stay a while as any visitor
// does, which means they may sit down for a plate before they leave. If they die, leave or have not reached
// the bar in a day, or no courier could be found at all, the order goes the old way, by a runner nobody sees.
// The goods must still be in the ring when the courier arrives; if they are not, nothing is sent and the
// order stands until it lapses.
//
// TASTING PLATE (TastingPlate; the driver's tasted; in the diner's wait and Finished). A seated diner who has
// waited more than half their patience is sold a small plate of two sides to be going on with, once, if the
// bar sets condiments out, its host is about, and two different sides are in reach (grated radish, cut
// citron, scallion, a condiment set): one of each is used, a third of their patience is given back, and six
// silver goes on their bill when they pay ("after a tasting plate while they waited"). If they walk out
// after all, the sides are lost and nothing is paid.
//
// PICKLED FISH (OS_Dish_Pickled, OS_Dish_Make_Pickled; PickledName; in Serve and Finished). Any fish, salted
// and pickled: a cheap plate (10 silver) that keeps thirty days where other dishes keep three, so a bar can
// hold a crock of it against a bad week. A pauper orders it by choice when there is one (before the cheapest
// plate, which they would otherwise take), reviews it half a star better ("the pickled fish they came for")
// and tips twice over, at least a tenth. Everyone else treats it as any raw dish.
//
// HERB SHELF (OS_HerbShelf; herbDay; WaterHerbs in BarTick; HerbsFresh; in Finished). A small shelf of potted
// herbs within reach of the bar. Once a day, while the bar is open in its hours with its host about, the
// herbs are watered (no job: it is done between plates, with a floating word, as the tank is fed). While
// they were watered today or yesterday every plate goes out with a sprig, free, worth a quarter star
// ("with a sprig from the shelf"). Left two days unwatered they droop and give nothing until watered again;
// the bar's inspect pane says so.
//
// TWO HOSTS (twoHosts; the "Second host" button on a bar of five seats with an apprentice; SecondPost,
// SecondAtPost; in CallHost, BarTick's seating, JobDriver_TendBar and Finished). Switched on, the apprentice
// is called to the bar whenever the host is, to a post two cells along from the host's, and tends it as the
// host does. While both are at their posts the seats fill half as fast again, every other plate is put down
// to the apprentice in the tips jar (not the host), and the apprentice learns from those plates as a host
// does. Both are away from other work for as long as there are diners. Not on the late shift, and not while
// the apprentice is covering for the host.
//
// MOVE THE HOUSE (the "Move the house here" button; MoveHouseFrom). A bar that has not served a plate yet,
// on a map with a bar that has, can take that bar's place: its name, host and apprentice, reputation,
// reviews, ledger, menu and every other thing the old bar remembered. Everything the old bar kept is handed
// over as it stands (each field of the bar is copied, but for who is sitting and who is queueing), and the
// old bar is taken down, giving back what it was built of. It asks first. The old bar must have nobody
// sitting or queueing. So building a long bar does not mean starting again. Regulars and gold cards belong
// to the colony, not to one bar, and are untouched.
//
// QUEUE NUMBER (BarMap.MapComponentOnGUI; QueueWait; the inspect pane). Everyone queueing for a seat has
// their place in the line drawn over their head as "#1", "#2" (not when zoomed far out). The bar's inspect
// pane says how many are waiting and about how long the last of them will wait: one sitting (eating and
// being served, taken as 750 ticks) for every full bar of people ahead of them, in minutes of game time.
//
// MENU TO READ (OS_MenuStand; BarProgress.MenuStandNear; in Finished). A menu stand is a small lectern with
// the day's menu on it, set within reach of a bar (best by the waiting bench). With one there, a diner
// whose taste the stock could not meet is not disappointed: they read the menu before sitting and chose
// from what there was ("having read the menu and chosen from it"), so the half star is not lost. The sale
// is still counted as a taste the bar could not meet, so the ledger and cook-to-order know what to make.
//
// COOKED IN FRONT OF YOU (rusher, rushedAt; in RushOrder and Finished). The bar remembers who left to rush
// an order and when. The first plate served within three hours of that which was cooked by that same person
// (CompDish.madeBy, kept on the diner's job as cookName) is the one the order was rushed for: if their
// Cooking is 8 or more it is half a star better, "made by the host's own hand". One plate only.
//
// SECOND PAIR OF HANDS (secondHands; in RushOrder, StandIn, the diner's wait and Finished). When the host
// leaves to rush an order and the bar has an apprentice fit to serve, the two change places at once, as
// they do when the host cannot serve (covering), and stay changed for as long as the host is at the forced
// cooking job. The apprentice is slower: nobody is served before they have waited 300 ticks. Each plate
// served this way teaches the apprentice twice what a host learns from one (120 Social, not 60). When the
// cooking is done and nobody is sitting, the host takes the bar back, as after any covering.
//
// PAR LEVELS BY DISH (parDefs, parN, ParOf; lastCounts; on the menu). The standing orders slider is still
// the switch and the number for every dish, but each dish on the menu now has its own number beside it,
// with a minus and a plus: "auto" follows the slider, 0 means never order this dish, anything else is how
// many of it to keep. The bar also counts how many of each dish it sold on the last day it sold anything
// (lastCounts, beside lastDefs), and the menu's "Match yesterday" button sets each dish's number to that.
// StandingOrders and ShoppingLine both ask ParOf.
//
// SHOPPING LIST (ShoppingLine; shown by the catch board). With standing orders on, the bar works out what
// tomorrow's order will ask the kitchen for (the dishes that sold, less what is in stock, as StandingOrders
// does) and what fish those recipes take: a named fish where the recipe wants one kind, "any fish" where it
// takes whatever there is. The catch board lists each beside how many are in store on the map, and says
// which are short, so the divers know what to bring up before five.
//
// SHAVED ICE (shaveLeft; in Finished). On a day over 25 degrees outdoors, a bar with a block of cut ice
// (OS_IceBlock) and berries in reach sends every diner off with a bowl of shaved ice and berries after the
// plate. It is made at the counter there and then, with no bill: two berries a bowl, and a block does ten
// bowls (shaveLeft counts what is left of the block on the board). It is half a star, three silver on the
// bill, and half as much again on the tip. Not at a banquet. To stop it, forbid the ice or the berries.
//
// FRESHNESS ON THE PLATE (CompDish.age, CompDish.MadeOf; lastLive, the driver's liveCut; in Finished). A dish
// remembers how many days landed its fish was when it was cooked (Dishes.Judge: the oldest of its main fish,
// by how far it had gone towards rotting), and its inspect pane says so: "live mackerel", "mackerel landed
// that day", "two-day-old cod". Frozen fish does not age, so it reads younger than it is. A plate cut from
// live fish has it quoted in the diner's review, and they say so over the plate now and then.
//
// AMBERGRIS AT THE BAR (OS_Ambergris in the stock ring; in Finished). Ambergris is left by the Devil Whale
// (Leviathan.cs). With some in reach of the bar, the plate of a wealthy diner, a magnate or the critic is
// finished with a shaving of it: one is used, and the review is a star better. Nobody else is given any.
//
// TANK FISH SWIM (BarMap.DrawTankFish). Every stack of fish kept in a fish tank or a show tank is drawn as one
// small fish of that kind, in its own picture and its specimen's look, swimming a slow loop over the tank:
// what is in a tank can be seen at a glance, and a legendary rainbow one can be seen from across the room.
// Up to six a tank. Only drawn for tanks in view.
//
// FEEDING TIME (tankFedDay; FeedTanks in BarTick; TankFed, TankStarved). A bar with a stocked tank in reach
// feeds it once a day when it is open and a host is there: three fish trimmings from the stock ring, and a
// note over the bar. On a day the tank has been fed, half the diners add half a star for the fish coming up
// to feed. Unfed for three days the tank looks listless: the tank's lift to prices is lost and each review
// loses half a star, until trimmings are found. (No job is given for it: the host does it between plates.)
// The bar says which when selected. A bar with a tank from before this starts as fed today.
//
// THE FISH THEY DID NOT GET (in Finished, beside the pointed-at fish's star). A diner who pointed at a fish in
// the tank and was served a plate of something else says so: half a star off. If a host is at the bar and
// sake is poured there (the menu's tick) with a bottle in reach, the host pours them one on the house
// instead: the bottle is used, nothing is charged for it, and the half star is kept.
//
// THE POINTED-AT FISH, COOKED TO ORDER (cookPointed on the menu; PointOrders in BarTick). A diner who points at
// a fish in the tank and finds no dish of it in stock no longer waits on luck. With the tick on (it is, by
// default) the bar puts a bill of its own on the nearest counter or stove that can make a dish of the style
// they like (raw, if they have no preference): one plate, at the top of the list, and allowed to use that
// fish only among all the fish there are. One order a diner. A cook still has to make it in time; the order
// stays on the list if they do not, and can be deleted like any bill.
//
// FOLLOWERS' NIGHT (fansNightDay, fansNightTick, fansNightMade; FansNight; the gizmo, PickGuest, Finished). A bar
// with ten or more in its following (so: on a map with two bars) can hold an evening for them, once a season,
// from a button on the bar. Until the day is over its followers are picked for its seats before almost
// anybody (sixty times as likely as a stranger), a follower's tip is doubled, and the first follower to give
// four and a half stars or more is made a regular outright. The word under the bar's name says so.
//
// POACHING THE CROWD (crowdDay, lostLine, wonLine; PoachCrowd in BarTick). With two bars on a map, a bar whose
// prices are a fifth or more below another's (the menu's price slider, as it stands that hour, happy hour
// included) wins one of that bar's following each day it is open: the newest of them changes sides. Both bars
// are told, and each ledger keeps a line under THE HOUSE: who left and why, who came over and from where.
//
// STARS UNDER THE NAME (UnderName; drawn with the name in BarMap). Under a named bar's label is a second, small
// line: its standing as one to five stars (a star for every twenty points of reputation, never fewer than one),
// and one word for what tonight is, if it is anything: banquet, wedding, festival, anniversary, birthday, or
// happy hour, the first of those that holds. Shown and hidden with the name.
//
// BAD WORD OF MOUTH (illUntil, illFaction; IllTalk; in Finished and the seating chance). A one-star review is,
// one time in three, heard in town: for a day seats fill at six tenths of the usual rate. The talk is ended
// early if somebody of the same people as the diner who complained sits down while a host is at the bar: their
// plate is on the house (the tip is still paid), word of that gets back, and the talk stops. A paid diner
// of the rival's, a feast and a banquet start none. The bar says so when selected.
//
// SPECIMENS AT THE BAR (CompDish.grade, lastGrade, the driver's specimen; in Finished). A dish remembers
// when it was cut from prize or legendary fish, or from trash (Dishes.Judge; FishGrade.cs), and says so when
// selected. Served at the bar: a legendary specimen is a star on the review and half as much again on the
// price, a prize one half a star and a fifth, trash half a star off. Dishes of different specimens do not
// stack together.
//
// THE MENU, TIDIED (Dialog_BarMenu.MenuHead). The menu's two dozen ticks and sliders, which stood in the
// order they were written, are sorted under headings: hours, prices, drinks and sides, regulars, bookings
// and occasions, the kitchen, the dishes. Every control is the one it was; only the order is new.
//
// THE LEDGER, TIDIED (Dialog_BarLedger.Section). The ledger's loose lines, which had grown to a dozen in no
// order, are grouped under headings: the house, the staff, the rival, the regulars (with their cards), and
// takings. A heading with nothing under it is not shown. Nothing new is counted or saved.
//
// THE GOLD CARD (Regulars.Gold, GoldGuest; GoldInQueue, GoldSeated; in Finished with the cards).
// A regular whose loyalty card has thirty stamps (three cards filled) holds a gold card, and a
// message says so on the thirtieth plate. In a queue they have the next seat before anybody, the
// host's greeting included. Once a season (fifteen days), when they sit down, one of the party they
// came with turns out to be a friend of means: that person counts as a magnate at every bar from
// then on (the last twelve such friends are remembered) and is put at the head of the queue. The
// ledger's table shows "gold" in the stamps column. It needs the loyalty card ticked on the menu,
// since that is what stamps cards.
//
// CARDS ON THE LEDGER (Regulars.Cards; Dialog_BarLedger.CardsTable; in Finished with the limit).
// The ledger now has a table of the bar's regulars: one row each, with their usual, the stamps on
// their card, their tab (or "pays first" for one whose debt was written off), whether a bottle is
// kept for them, and their birthday as a day of the year. Whoever owes most is at the top. It only
// reads what the regulars' book already holds; nothing is saved and nothing is changed by it.
//
// THE CREDIT LIMIT (tabLimit on the menu; GenerousTabs; in Finished with the tab). A bar that runs tabs sets the
// most a regular may owe (50 to 500 silver, 200 to begin with). A plate dearer than the room left goes on the tab
// up to the limit and the rest is paid on the spot, and the review says so. A generous limit, 300 or more, is a
// draw in itself: regulars who may still run a tab come back a sixth sooner (in Regulars.Arrive).
//
// ICED TEA (icedTeas; in Finished with the pot of tea; the recipe OS_PourIcedTea). In summer, a bar with a block
// of cut ice within its ring pours its tea over ice: the review says so, the diner tips as if they had drunk sake
// (a third more), and one pot in four takes the block with it as it melts. Out of summer, or with no ice, tea is
// tea. For the colony's own table a pot poured over a block of ice at a stove or the counter fills four cups
// where a plain pot fills three (any time of year: it is the ice that stretches it). The ledger counts them.
//
// THE TEA BREAK (teaBreakDay, teaPending, collectedDay, collectedUsed; TeaBreak in BarTick; in Finished). In the
// hour before the bar opens, if a cup of green tea (OS_TeaCup, the colony's own, not the bar's pot) lies within
// the ring, the host is sent to drink it, after the family meal if there is one. Once the tea has them calm they
// are collected for the evening: the first long wait of the night, which would have cost a star, costs nothing,
// and the review says the host carried it off. One wait a night. The bar's pane says when the host is collected.
//
// MATCHA (OS_Matcha; MatchaName, lastMatcha and the driver's matcha; in BeginCeremony, Side and Finished). Tea
// leaves ground to a powder at the counter or a stove. It does not go off. The tea ceremony takes a measure of it
// before it will take a pot, and tea whisked from it is worth half a star more than tea poured ("whisked matcha").
// And a dusting of it goes out with a raw dish as a garnish, after aged soy and before plain wasabi and soy:
// worth three quarters of a star where the plain set is worth half.
//
// THE TEA SET (OS_TeaSet; TeaSetName, in Finished with the ceremony). A set of jade cups and a pot, carved at a
// crafting spot. It is not used up. With one lying within the bar's ring, the tea ceremony is worth a star and a
// half where it was worth one, the review says the tea was made in the jade set, and the host learns a little of
// the Artistic skill from every ceremony made with it. The bar's pane says when one is in reach.
//
// THE FESTIVAL DISH (FestivalStyle, FestivalDish; in Finished and the festival's letter). Each festival has its
// dish: anything grilled at midsummer, a stew at midwinter. On the night, a plate of it sells a quarter dearer (the
// festival price, said in the review) and counts as two plates toward the four the fireworks want, with its stars
// counted twice in the evening's average. The letter in the morning names the dish, and so does the bar's pane.
//
// PROPER FIREWORKS (BarMap.Burst, DrawBursts; OS_Bar_Firework). The fireworks after a good festival night were the
// game's own sparks. Now each one is a painted burst, in red, gold or blue by turns, drawn by the map component
// over the bar: it opens out fast to six cells across and fades in a second and a half, with a thump and a crackle
// of its own. The bursts are not saved (they are over in a moment) and run on the clock of the screen, not the
// game's, so they finish even if the game is paused. The glow on the ground is still the game's.
//
// FIRST OF THE SEASON (BarWorld.FirstOfSeason, with the tip in Finished). The first dish served of a fish that
// is at its best this season is news, once a season for each kind of fish across all the colony's bars: the
// diner tips triple, the review says so, and the bar gains a point of reputation.
//
// CLOSING CLEAN (Scrubber, ScrubNow; in CloseUp and ClosedUp). The inspector should not be a matter of luck with
// the cleaners. The wiping down after closing now falls to the apprentice when the host is not fit or free to do
// it. And from the day the inspector sends word until the visit, the bar has a Scrub down button: the host, or
// else the apprentice, is sent at once to scrub the ring (the closing-up job, at any hour, while nobody is
// seated). When it is done with the inspector expected, a message says what is left for the visit: the filth is
// gone, and any food going off within the ring is counted and pointed at, because that has to be carried out.
//
// A ROUND FOR THE BAR (roundsPoured; the driver's roundFrom; in Finished, with the kept bottle). A wealthy regular
// drinking from their own bottle behind the bar will, one time in four when others are seated, pour for everyone:
// each diner seated then has a cup from it, and gives half a star more in their own review when their plate is
// done ("after a cup poured by ..."). The bottle is finished at once and comes off the shelf. The ledger counts
// the rounds.
//
// THE BAR'S OWN ANNIVERSARY (firstDoy, firstYear, annivYear, annivCalled; AnniversaryOn, Anniversary in BarTick).
// The bar remembers the day of its first plate. On the same day of every later year it keeps its anniversary: a
// letter in the morning, and from the party hour every regular out in the world is asked at once (a party of
// visitors is sent for, and each regular walks in with whoever is visiting, as on a birthday). By custom the house
// charges half that day, and every review of the day counts double for the bar's name, good or bad. A bar that
// was already serving before this was written takes the day of its next plate as its first.
//
// THE BIRTHDAY GIFT (BarWorld.giftOwed, birthdaysKept, birthdaysMissed, giftsLeft; BirthdayGift). A regular whose
// birthday plate was their usual does not forget it. The next time they eat at any of the colony's bars they leave
// a small present on the bar on the way out, of the kind their people have: jade or pemmican from a tribe, beer,
// chocolate or medicine from a town, components or glitterworld medicine from the spacers, and silver if none of
// that is known to the game. The ledger counts birthdays kept, birthdays missed and gifts left.
//
// THE COOK'S NAME IN THE REVIEW (praiseNames, praiseFives, fanOf; lastFan and the driver's fanOf; Praise, PraiseLine).
// A diner who eats a signed dish (one fine enough to have a name, CompDish.name, with its cook known) names the
// cook in the review: "cooked by Okoro". The bar counts, cook by cook, the five-star reviews that named them. Every
// third one brings an admirer: the next ordinary diner (not a regular with a usual, not the critic or the rival, not
// at a banquet) asks for "anything by" that cook, and is handed a plate of theirs from the stock, a named one before
// a plain one. The admirer gives half a star more and leaves a fifth of the plate's worth on top, and the cook, if
// they are on the map, is glad of it (OS_AskedForByName). If no plate of theirs is in the stock the admirer eats as
// anyone does and the wish waits for the next diner; it lapses after three days. The ledger lists the cooks.
//
// THE LIMITED RUN (limitDef, limitN on the menu; limitDay, limitSold; LimitGone, in Stock and Finished;
// DeclareSoldOut). One dish on the menu may be marked limited: so many a day (two to eight) and no more. Each
// plate of it sells for a quarter more, and the review says how few there are. When the day's last one has gone
// the bar stops serving the dish until tomorrow, whatever is still in the stock (a banquet takes no notice), and
// that counts as selling out: the same bell, the same rise in the bar's name, the same queue next morning, once
// a day as before. Plates of it that go out in a set menu or a tasting flight are not counted. The inspect pane
// shows how many are left today.
//
// THE QUEUE FOR TOMORROW (earlyDay, earlyStage, earlyCount, earlySeated, earlyIds; EarlyQueue in BarTick, set by
// SoldOut, counted where the queue is seated). The day after a bar sells out, people come early. In the hour
// before it opens, up to three visitors already on the map join the queue at the door ("Waiting for the doors");
// their wait in the queue is counted from the opening hour, not from when they came. If every one of them has
// been given a seat by the end of the first hour, the sell-out's gain in reputation is doubled (another +1.5);
// if any gave up or was left standing, nothing more comes of it, and a message says which. Nothing happens on
// the bar's day off, or if nobody is about that early.
//
// THE NOREN (OS_Noren; BarProgress.NorenNear, NorenGrace, the driver's norenAsked). A split indigo curtain on a
// rod, to hang across the way in. It can be walked through. A diner who sits down at a bar with a noren within
// six cells has stepped through the curtain and left the street behind: the first five seconds of their wait
// (NorenGrace, 300 ticks) are not counted at all, neither against their patience nor in the review. The inspect
// pane says the curtain is hung.
//
// THE SIGN OF THE DAY (dayInStock, set in BarTick; SignOfDay; BarMap.DrawSigns; in Finished). While the bar has in
// its stock a dish made of the fish of the day, a signboard within six cells shows that fish instead of the dish
// of the house (and shows it even when the bar has no dish of the house). The sign goes back the moment the last
// such dish is sold. A diner served the fish of the day at a bar whose sign shows it came for the sign: if the
// dish is not of the style they like, they do not mind ("having come for the fish on the sign", half a star, as
// if it were their own taste) where they would otherwise mark the bar down. The inspect pane says what the sign
// shows.
//
// THE SET OF THE SEASON (SetOfSeason; in Serve, Finished, the inspect pane and the menu). A set menu whose two
// plates are both of the season's style (grilled in spring, raw in summer, fried in autumn, stew in winter) is the
// set of the season: eight diners in ten take it instead of four, and it sells at full price instead of 90%.
// Where the game has only one dish of the season's style, so that no such pair can be made, one plate of it is
// enough. The review says so, and so do the menu and the inspect pane.
//
// THE TASTING FLIGHT (flight on the menu; Flight in Serve, lastFlight, the driver's flight; flightsSold). With the
// box ticked, a wealthy diner, a magnate or the critic who has asked for nothing in particular takes a flight
// half the time, if the stock can make one: three different plates of one style (three stacks that differ in
// dish, fish or quality), the three finest of whichever style has them. All three are eaten and paid for, at 95%
// of their worth together, and the review is of the best of the three, not the worst as with the set menu
// ("a tasting flight of three, judged by the best"). The best plate's name, if it has one, is the one talked of.
// The inspect pane counts the flights sold.
//
// THE BREAKFAST TRADE (breakfast on the menu; BreakfastNow, the top of Serve, FinishBreakfast; lastBreakfast, the
// driver's breakfast; breakfasts). A bar that opens before 9h may sell breakfast until then: with the box ticked,
// a pauper or a diner of ordinary means who is served before 9h is given a staff meal from the stock ring instead
// of a dish, if there is one, with tea if the bar pours it. It is cheap - the meal's worth at the menu's prices,
// no more, and tea at its usual charge - and nobody tips for it. But it is the kind of thing people remember a
// place for: its review (three and a half stars, half more from a host with Social 8, half more with tea, less
// after a wait) counts double toward the bar's name. It goes through none of the dish machinery: no taste, no
// fish of the day, no regulars, no sold-out, no standing order. The wealthy wait for the kitchen as before.
//
// THE DAY OFF (restEvery on the menu; DayOffToday, Hours; missDay, missLeft in the seating of BarTick). The world
// has no weekdays, so the menu has a slider instead: none, or every third to every seventh day. On its day off
// the bar keeps no hours at all (no late shift either): nobody is seated, nobody books, the host is not called,
// and since no plate is served the host's run of days (the host's day off, above) is broken. A banquet, a wedding
// or a festival booked for that day opens the bar regardless. The day after, people have missed the place: the
// first three walk-in diners are seated the moment a seat is free, whatever the hour's crowd. The inspect pane
// says when the bar is shut for the day, and the menu when the next day off falls.
//
// CLOSING UP (CloseUp in BarTick, ClosedUp; closeAskDay, shineDay, shine; JobDriver_CloseUp, OS_CloseUp). When the
// bar has shut and the last diner has gone, the host is asked once to wipe down: a short job at their post (ten
// seconds of work, not asked of a host on a forced job, drafted or asleep). When it is done every piece of filth
// within the stock ring is gone, and the first three reviews of the next day the bar opens are half a star
// better ("at a counter wiped down the night before"). It is asked for between closing and 4h only. A host who was called away and never did it leaves the
// bar as it was, and there is no bonus. The inspect pane says whether the counter was wiped.
//
// THE LOCK-IN (lockIn on the menu; LockIn from Finished, lockDay, lockIns). With "Lock the door for a regular"
// ticked, a regular who finishes a plate of four stars or better in the last hour before closing is asked to stay
// when the door is shut - once an evening, if there is sake in reach and the host is the bar's own (not the
// apprentice standing in). Two bottles go (one if that is all there is), off the books. What it does to the
// regular's tab is a toss: half the time the host waves it away and the bar's name is the better for it (+1.5),
// half the time the regular insists and what they owe is doubled; a regular who owes nothing leaves 10 to 25
// silver on the counter half the time. Either way host and regular know each other from then on (Knows), the
// host has a good memory of it (OS_LockIn), and is tired next morning: a quarter of their rest is gone. It is
// settled at the moment the plate is finished; nobody is shown sitting on after hours.
//
// THE HOUSE MUSICIAN (musician, the Musician button; CallMusician and Tune in BarTick, MusicNow; JobDriver_PlayAtBar,
// OS_PlayAtBar). A colonist with a passion for art may be named the bar's musician. From 17h, while the bar is
// open and somebody is seated, they are called to stand near it and play (they are not called away from a forced
// job, and they stop when the seats have been empty a while). While they play, the shamisen phrase is heard again
// every few seconds, seated diners will wait a quarter longer before walking out and count a quarter less of
// their wait against the review, every plate that is tipped puts two silver more in the till for the player, and
// the musician learns a little Artistic. The inspect pane says who plays and what they have earned.
//
// QUALITY ON THE PLATE (BarMap.DrawPlates, FindPlates; PlateRim.png, PlateGlow.png). The best dishes can be told
// at a glance wherever they lie: a masterwork dish has a thin gold ring drawn round it with a glint at one corner,
// and a legendary one has the ring and a soft golden light as well. Nothing about the dish's own picture changes;
// the map component draws the ring over each such dish that is lying on the map in view (not one being carried),
// and looks for them afresh every 250 ticks.
//
// THE LUCKY CAT (OS_LuckyCat; LuckyDraw, BarProgress.LuckyCatNear). A porcelain beckoning cat within six cells of a
// bar waves people in: seats fill a tenth faster. If the bar has a living cat of its own as well (the stray from
// the back door, wherever it happens to be), the two together are worth a fifth. More than one statue does nothing
// more. The inspect pane says which.
//
// THE STAFF TIPS JAR (jarNames, jarPlates, jarSilver, jarLine; JarNote in Finished, JarShare in BarTick; CompDish.madeBy,
// lastCook, the driver's cookName). A tenth of every tip goes in a jar behind the bar - on paper: the bar's takings
// are not touched. Each plate sold is one share for the host who served it and one for the cook who made it (every
// dish now remembers its cook, not only the named ones). When the bar has shut for the night and the last diner
// has gone, the jar is shared out by plates among those of them still in the colony, and each has a memory of it
// (OS_TipsJar: a few coins under 10 silver, a good night from 10). The ledger shows today's jar so far and how
// the last one was split.
//
// THE FAMILY MEAL (the Family meal button, familyMeal; FamilyMeal in BarTick, familyDay). With the button on, in
// the hour before the bar opens the host and the apprentice are each sent to eat a staff meal lying in the stock
// ring (never one somebody else has reserved; never a colonist who is drafted, asleep, or on a forced job). The
// meal makes them "fed by the house" as it always did, so the host serves a third faster that day without anyone
// having to hope they pick the right plate. When both sit down to it they each have a small good memory of it
// (OS_FamilyMeal). Once a day; a message says if there was no staff meal to eat.
//
// THE SOUP COURSE (soupCourse on the menu; BeginSoup; the driver's soup). With "Serve a soup course" ticked, the
// host sets a cup of clear stock in front of each diner as soon as they are at their post and the diner is seated:
// one pot of fish stock from the stock ring a diner, nothing charged. The review is half a star better ("after a
// cup of clear stock"), and the diner's wait starts again from the cup, both for their patience and for what the
// review says of the wait. There is none at a banquet or a wedding, and none for one given the tea ceremony. It
// is off until ticked, since the same pots make a finer stew.
//
// GREETING AT THE DOOR (Greet in the seating loop of BarTick; greeted, greetSaw; SawGreeting, read by
// Regulars.Reviewed). When a seat comes free and there is a queue, a host who knows one of the regulars waiting in
// it (Knows: three plates served to them) goes to meet them, and that regular has the seat ahead of whoever has
// queued longest. Their review is half a star better for it ("met at the door by the host"). Everybody else in
// the queue sees it, and wants the same: for the rest of that visit a plate of four and a half stars is enough to
// make them a regular, and it does so for certain, where it otherwise takes five stars and a coin toss. Neither
// list is saved: a greeting lasts a visit.
//
// THE HOST'S DAY OFF (shiftIds, shiftRuns, shiftDays; Worked, Evenings, in Finished). The bar remembers, for each
// colonist who serves at it, how many days running they have served at least one plate. Five is as many as anyone
// can smile through: from the sixth day on, every review of that host's service is half a star worse ("from a host
// tired of smiling"). One day without serving sets them right again: shut the bar for a day, or pick an apprentice
// and let them cover. The late shift counts for whoever stands it, so a bar open day and night tires both. The
// menu and the inspect pane show the count.
//
// NO-SHOWS (heldUntil, takeDeposit on the menu; in Bookings and the seating loop of BarTick). About one evening in
// eight that has a booking, one booked party does not come. Nobody knows until the hour is up: from 17h the bar's
// last seat is held empty for them for an hour (nobody is seated there, though the queue may form), and then a
// message says they never came. The booking is struck off without the bad review an unhonoured one gets. With
// "Take a deposit" ticked the bar keeps a deposit when that happens (15 silver and a quarter of its reputation),
// but people book half as often.
//
// BOOKED BY NAME (bookName, bookWish; JobDriver_DineAtBar.wish, wishName; in Bookings, Seat, Serve, Finished). The
// day's bookings are made in a name ("the Okuda party") and with a wish, told in the morning's message: a style of
// dish, or the fish of the day. The first booked diner to sit down carries the wish. The bar gives them a dish
// that answers it if the stock has one, before anything but a request or a pointed-at fish; if they get it their
// booking's tip is doubled and the review says so, and if not the review says what they had asked for.
// WishDay stands for "the fish of the day". The diner is whoever sits first, not a pawn made for the name.
//
// THE WEDDING PARTY (weddingStage, weddingDay, weddingGuests, weddingServed, weddingStars, weddingCake, nextWedding;
// Wedding in BarTick, WeddingNow, WeddingAt, the lines in Finished). A bar with a name (reputation 45) is, every
// three or four weeks, booked for a wedding three days ahead: twice as many guests as it has seats, from 17h to
// closing, and the couple want a centrepiece, which is any one legendary dish served to the party. On the evening
// two parties of visitors are called, every seat fills at once, and every plate served at ANY bar on the map counts
// toward the wedding (so a second bar helps, and so does serving fast and seating the queue). At closing: all the
// guests fed and the centrepiece served pays a fee and lifts the bar's name; half the guests or more is forgiven;
// fewer costs the bar's name. Ordinary bookings are not taken on the day. There is no declining it.
//
// THE PATRON (patronName, patronEvenings; in Banquet and EndBanquet). A magnate whose banquet was perfect (every
// course served and the reviews at 4.75 stars or better) becomes the bar's patron and is given a name. From then on
// the banquets are theirs: the next is asked for a season (fifteen days) after the last instead of when chance has
// it, the letters are in their name, and the fee is a quarter larger for every perfect evening they have had here,
// up to two and a half times. An evening that is merely a success keeps them; a failed one loses them for good,
// and the next magnate is a stranger. The patron is a name on the bar and not a pawn: the party is the game's
// own visitors, as at any banquet.
//
// GRADUATION (Graduate from the plate that teaches the apprentice; BarWorld.graduate, graduateRep, graduated;
// SpawnSetup). An apprentice who reaches Social GraduateAt at a bar whose own reputation is 20 or more is offered a
// bar of their own, once in their life: a letter says so. The next sushi bar (of either length) finished on any
// map while the offer stands opens with them as its host and half the reputation their teacher's bar had on the
// day of the offer, and they stop being anybody's apprentice. If they die or leave first the offer goes with them.
//
// THE LATE SHIFT (lateShift on the menu; LateShiftNow, LateShift in BarTick, lateOn). A bar with an apprentice may
// stay open from 22h (or from its closing hour, if that is later) until 2h. When the late shift begins, the
// apprentice and the host change places if the apprentice is up and able, and change back when it is over and the
// seats are empty; if the apprentice is asleep the day host carries on, so give the apprentice a night schedule.
// The late crowd is thin (seats fill at half the pace, and most visitors are asleep), pays half as much again,
// and when it drinks sake it makes a scene one time in four instead of one in twelve.
//
// EXPORT ORDERS (exportDef, exportCount, exportPay, exportUntil, exportFaction, nextExport; Exports in BarTick, the
// "Send the order" button, ShipExport). A bar with a name (reputation 25) is, every two or three weeks, sent an
// order from a friendly faction for something the bar's kitchen bottles: soy sauce, aged soy, sake or pickles, ten
// to thirty of them within eight days, at 1.6 times their worth. When that many lie unforbidden within the bar's
// stock ring, the button sends them: they are taken, the silver is paid as takings, the faction thinks better of
// the colony (goodwill +8), and a party of its people is asked to visit, since they now know where it came from.
// An order not sent in time lapses and costs nothing. One order at a time for each bar.
//
// PICKLES (OS_Pickles; in Finished, after Side). A crock of pickled radish and scallion, made at a stove or the
// counter, does not go off. When a plate goes out and the side that belongs to its style is not in reach, a dish
// of pickles goes with it instead, whatever the style: a quarter star (which the rounding to half stars lets
// through about half the time, when the plate is already on a quarter) and its price on the bill. So a bar with
// a crock is never quite without. It follows the same "set condiments" tick as the other sides.
//
// THE LONG BAR (OS_SushiBarLong; SeatCount, PlaceWorker_LongBar). A bar five cells long with five seats. It is the
// same building in every other way (a bar has as many seats as it is cells long). It may only be placed on a map
// where a bar already stands with a reputation of LongBarName or better, so a bar has to earn the room to grow.
//
// THE WAITING BENCH (OS_WaitingBench; BarProgress.BenchNear, QueueTidy). With a bench within six cells of the bar,
// those who queue wait on and around the bench instead of by the seats, and wait twice as long before they give
// up. If the bar pours tea and has a pot in reach and a host at it, each of them is, once, poured a cup while they
// wait: a pot is used up for every three cups, they leave a few silver for it, and the wait starts again for them.
//
// RUSH THE ORDER (the "Rush it" button, beside "Cook to order"; RushOrder). When diners wait for what the stock does
// not have and the bar has a host who can leave it, the host may be sent to cook it themselves: the dishes are put
// on the bills exactly as "Cook to order" does, and then the host is given the game's own order to work that table
// (the same one a right click gives), so they will only go if they are able to cook there and the fish is in reach.
// While they are away nobody serves, so everyone at the bar waits; the bar calls them back when the job is done.
//
// STANDING ORDERS (standing on the menu; StandingOrders, RecipeMaking; lastDefs, lastDay). The menu has a slider,
// "keep N of each dish that sold", off at nothing. Each morning at five the bar looks at the dishes it sold on the
// last day it sold anything (Sold keeps that day's list), and for each one still on the menu of which the stock
// holds fewer than N it puts a bill for the shortfall on the nearest counter or stove that can make it now (or
// raises a counted bill for it that is already there, to the shortfall and no further). One message says what
// was ordered. Nothing is ordered on the day of a banquet.
//
// THE POINTED FISH ON THE TICKET (BarMap.DrawTickets, pointMats; Finished). A diner who pointed at a fish in the
// tank has that fish's own picture on the corner of their order ticket, so the host can see whose plate must be cut
// from what. If the plate they are given is of that fish, the review takes nothing off for the wait, however long.
//
// TWO BARS, TWO CROWDS (following; BarMap.Follow, BarMap.PickGuest). With more than one bar on a map, a diner who
// gives a bar five stars becomes one of its following (the last thirty are kept, and a diner follows one bar at a
// time). When seats are filled, a bar's own followers are four times as likely to be picked as anybody else, and
// while the bar they follow is open and within its hours, another bar gets them only one time in five. A bar's
// inspect pane counts its following. With one bar on the map nothing is kept, since there is no choice to make.
//
// THE NAME OVER THE DOOR (showName; BarMap.MapComponentOnGUI, Dialog_NameBar.Suggest). A named bar's name is drawn
// as a label over it on the map, as a pawn's is, unless the camera is far out or the tick in the rename window is
// off. The rename window has a Suggest button that puts a made-up name in the box (it is kept only on OK).
//
// WORD OF MOUTH (talkDef, talkUntil, talkBig; TalkDish). A five-star plate is, a quarter of the time and at most
// once a day, heard about in town. The next party the bar calls comes within half a day and is a larger one, and
// for three days the first diner who is not a regular sits down wanting that very dish: given it they add half a
// star, and without it they take half a star off. Banquet plates and a rival's are never talked about.
//
// THE LOYALTY CARD (loyaltyCard on the menu; Regulars.Stamp). Every plate a regular eats is a stamp on their card,
// and every tenth is on the house: the bar takes nothing for the plate, the regular leaves double their tip, the
// review says so, and half the time one of the people they came with is so taken with it that they become a
// regular on the spot. Banquet plates are not stamped.
//
// KETTLE ON (OS_Bar_Kettle, OS_Bar_Whisk; BarAudio.py's kettle() and whisk()). Tea poured for a diner is heard as
// a kettle's short rising whistle rather than a pour, and the tea ceremony as the kettle, or for matcha the soft
// brush of the bamboo whisk.
//
// THE TEA CEREMONY (BeginCeremony; teaCeremony on the menu; the driver's ceremony). A host with Social 10 and Artistic
// 6 does not simply hand a plate to a magnate or to the critic. With a pot of tea in the ring they make tea for the
// guest first: the service takes four times as long, the pot is used, and the review is a whole star better. One
// such guest in three then stays for a second dish, taken from the stock at once and paid for with the first.
//
// FESTIVAL NIGHT (Festival in BarTick, FestivalNow; holdFestival on the menu). Twice a year, on the 23rd day of the
// year and the 53rd (midsummer and midwinter by the calendar), a bar that is open with a host and has reputation
// 20 holds a festival evening from 16h (or its opening hour) to closing. A letter says so in the morning. That
// evening a party of visitors is sent for at the start and again whenever nobody is visiting, seats fill twice as
// fast, and a lantern counts for a whole star, not half. If four or more plates are served and the evening's
// reviews average four and a half stars, fireworks go up over the bar at closing and its name rises by four.
//
// THE HEALTH INSPECTOR (Inspection in BarTick, Faults; nextInspection, cleanBills). A bar with a name (reputation 30)
// is inspected every fifteen days or so, with a day's warning by letter. Nobody walks in: the inspector's findings
// arrive as a letter. What is counted, within the stock ring: filth on the floor (the first three pieces are
// forgiven) and stacks of food that have begun to go off. A clean bar gets a clean bill of health: three reputation,
// and from then until the next inspection one diner in five notices the certificate, for half a star. Faults cost a fine in silver (40 a piece of filth, 60 a spoiling stack, 400 at
// most), taken from the colony's silver on this map; what cannot be paid costs reputation instead, and any failed
// inspection costs three. The inspect pane counts the faults as they stand, and the days to the next visit.
//
// THE KEPT BOTTLE (Regulars.HasBottle, KeepBottle; BarWorld.bottleKeepers). A regular who drinks sake at the bar may
// (one time in three, if there is a second bottle in the stock) buy a whole bottle and leave it behind the bar
// with their name on it: the bottle is paid for there and then. After that their sake is poured from it: it takes
// nothing from the stock, is still charged as a drink, and they never make a scene over their own bottle. They come
// back a third sooner. A bottle holds eight pours (BottleShelf.cs: NAME TAGS ON THE BOTTLES).
//
// A REGULAR'S BIRTHDAY (Birthday in BarTick; BarWorld.birthday; Regulars.BirthdayOf, Bring, Befriend). Each regular
// has a day of the year. On the morning of it, if they are out in the world and a bar is open with a host, a letter
// says they have booked that bar for the evening and are bringing friends. At the party hour (17h, or earlier if
// the bar shuts early) a party of their people is sent for and the regular walks in with it. Their plate that day
// is half a star better and tipped double; if it is their usual, one of the friends becomes a regular as well. If
// the day ends without their plate, a message says so and nothing more is lost.
//
// SOLD OUT (SoldOut from Finished; soldDay, houseToday, dayFishToday, soldOutDay). The bar counts the plates of its
// house dish, and the plates made of the fish of the day, that it serves each day. When the third or a later one
// of either is served in opening hours and none like it is left in the stock, the bar has sold out: "Sold out"
// floats over it, a message says so, and its reputation rises a point and a half, for a bar that can run out is a
// bar worth hurrying to. Once a day, and not at a banquet.
//
// THE HOUSE SIGNBOARD (OS_BarSign; SignDraw, BarMap.DrawSigns). A signboard within six cells of a bar that has a dish
// of the house shows that dish's picture on its panel (drawn by the map component, as the tickets are), and passing
// diners are drawn in by it: seats fill 15% faster, and 2% more for each step of the house dish's streak.
//
// THE SET MENU (setA, setB on the menu; lastSet; the driver's tookSet). The bar may offer two dishes as a pair. When
// both are in the stock, four diners in ten who had no other wish (no request, no fish pointed at, no usual, no
// banquet) take the set: they are served both plates at once, pay nine tenths of the two together, and judge the
// pair by the worse of them. The review says so, and both plates count in the ledger's sales.
//
// OPENING HOURS (openHour, closeHour on the menu; HourCrowd, HourPrice). Each bar keeps its own hours: it may open
// from 6h to 20h and must close at least four hours later, by midnight. Before noon is lunch: seats fill a third
// faster and plates are paid at 85%. From 22h is the late trade: seats fill at six tenths the rate and plates are
// paid a quarter more. Bookings are only taken by a bar open from 17h until 19h or later, and banquets by one
// open from 18h until 20h or later. The cost of long hours is the host's day.
//
// LAST ORDERS (LastOrders in BarTick, LastOrdersNow; the driver's late). Half an hour before closing the bell is
// rung and a message says so, once a day, if the bar is open with a host. A diner seated in that half hour and
// served before the bar shuts is glad to have been squeezed in: a quarter more tip (never less than a small one).
//
// BAR MURMUR (Murmur in BarTick; OS_Bar_Murmur, OS_Bar_Shamisen). While two or more diners are seated the room
// talks: a six-second clip of low voices, played again every five and a half seconds of real time so that one
// fades into the next whatever the game's speed. A five-star review is answered by a phrase on the shamisen (not
// more than once in twenty seconds). Neither is saved; both are made by Source/AudioGen/cloud/BarAudio.py.
//
// THE CAT AT THE BACK DOOR (cat, CatCheck in BarTick, CatNear; catWelcome on the menu). Five or more fish trimmings
// left under the open sky within twelve cells of an open bar may, once a day (one chance in four), bring a stray
// cat. It eats five of them and stays: it is the colony's from that moment, tame, at no cost. A bar has one cat.
// While it is within twelve cells of the bar a diner in four notices it, for half a star. If it dies or is sold,
// another may come after fifteen days.
//
// STAFF PERKS (HostFed, ServeTicksNow). A host who has eaten a staff meal is "fed by the house" (a hediff the meal
// gives for half a day, with a small mood and quicker cooking for anyone) and serves each plate a third faster.
//
// THE HOST'S PATTER (Manner, HostManner, Knows; hostKnown, hostServed). Who the host is shows in the reviews. A kind
// host has a kind word for half the diners (half a star); an abrasive one is sharp with half of them (half a star
// off). A good-looking host is tipped a tenth more for each degree of beauty, and one with a passion for social
// work a tenth more (a fifth for a burning passion). A host who has served the same regular three times knows
// them: their usual is put down before they ask (waits count half, and a quarter more tip). A new host starts
// from nothing, and an apprentice standing in knows nobody (the host's memory waits for them). The inspect pane
// says what manner the host has.
//
// RESERVATIONS (takeBookings on the menu; bookings, Bookings in BarTick). A bar with a name (reputation 20) is sent
// bookings in the morning: one or two seats for that evening, from 17h. From then the next people to sit down are
// the ones who booked; free seats fill at once for them, and if nobody is visiting a party is sent for. A diner who
// booked tips a third more. A booking still unseated at closing is a broken promise: a review of one and a half
// stars for each. None are taken on the day of a banquet.
//
// BANQUET EXTRAS (banquetFish, banquetDrinks; BanquetWishes). A magnate may add a wish or two to the booking: that
// at least one course's worth of the plates be made of a named fish, or that nobody at the party sit with an empty
// cup (sake or tea with every plate). Each wish met adds to the fee, half as much again for the fish and a quarter
// for the drinks; a wish missed costs nothing but that. A banquet in which every course is served and the reviews
// average 4.75 or more is perfect, and the magnate leaves gold on the bar as well.
//
// WASABI AND SOY (OS_CondimentSet, made at the sushi counter from wasabi root and soybeans, both grown) kept in the
// stock ring go out with every raw dish, one set a plate, unless the menu says not to. A raw dish served with them is
// thought half a star better and is charged a little more; other dishes have no use for them.
//
// DINERS ARE NOT ALIKE (Diners, at the foot of this file). Each has a TASTE - raw, fried, grilled, stew, the grand
// dishes, or none in particular - and a PURSE, from pauper to magnate; both belong to the person and are the same
// every time they come. They are shown over the diner's head on sitting down and on the bar's inspect pane. A diner
// takes a dish to their taste if the stock has one and thinks better of the bar for it (half a star), and worse if it
// has none. The purse sets what they will pay for the same plate, which dish they reach for (a pauper the cheapest, a
// magnate the dearest), and how they tip. The better the bar is known, the more often the rich are the ones who come.
// C# 5.
using System;
using System.Collections.Generic;
using System.Text;
using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;
using Verse.Sound;

namespace OpenSeas
{
    public class Building_SushiBar : Building
    {
        public const float StockRadius = 6.9f;
        public int soldDay = -1, houseToday, dayFishToday, soldOutDay = -1;
        public bool holdFestival = true;
        public bool teaCeremony = true;
        public bool keepMatcha;                     // MATCHA FOR THE CEREMONY ONLY: do not dust raw dishes with it
        public bool loyaltyCard = true;
        public int standing;                            // standing orders: keep this many of each dish that sold (0: off)
        public int standingDay = -1, lastDay = -1;      // the day they were last placed; the day lastDefs is the list of
        public List<ThingDef> lastDefs = new List<ThingDef>();
        public List<int> lastCounts = new List<int>();          // PAR LEVELS: how many of each of lastDefs sold that day
        public List<ThingDef> parDefs = new List<ThingDef>();   // dishes with a number of their own to keep
        public List<int> parN = new List<int>();                // and the number

        // How many of this dish the standing orders keep: its own number, or the slider's.
        public int ParOf(ThingDef dish)
        {
            int at = dish == null || parDefs == null ? -1 : parDefs.IndexOf(dish);
            return at >= 0 && at < parN.Count ? parN[at] : standing;
        }

        // n < 0: back to following the slider.
        public void SetPar(ThingDef dish, int n)
        {
            if (dish == null) return;
            int at = parDefs.IndexOf(dish);
            if (n < 0) { if (at >= 0) { parDefs.RemoveAt(at); if (at < parN.Count) parN.RemoveAt(at); } return; }
            if (at >= 0 && at < parN.Count) parN[at] = n; else { parDefs.Add(dish); parN.Add(n); }
        }

        public bool HasPar(ThingDef dish) { return dish != null && parDefs != null && parDefs.Contains(dish); }

        public void MatchYesterday()
        {
            if (lastDefs == null) return;
            for (int i = 0; i < lastDefs.Count; i++)
                if (lastDefs[i] != null) SetPar(lastDefs[i], Mathf.Clamp(i < lastCounts.Count ? lastCounts[i] : 1, 1, 12));
        }
        public const int CeremonySocial = 10, CeremonyArt = 6;
        public int festivalDay = -1, festivalPlates, festivalStage, fireworks, nextFestivalCall;   // stage 0 none, 1 told, 2 on
        public float festivalStars;
        public ThingDef talkDef;                // the dish heard about in town, until somebody comes for it
        public int talkUntil, talkDay = -1;     // when the talk dies down; the day of the year it last started
        public int illUntil;                    // bad word of mouth: until when seats fill slower
        public Faction illFaction;              // whose diner complained; one of theirs comped ends it
        // A PAINTED STAR: the bar's stars counted in halves (2 to 10); tonight's word alone; and the chime.
        public int HalfStars { get { return Mathf.Clamp(Mathf.RoundToInt(reputation / 10f), 2, 10); } }
        int starsShown = -1;                    // whole stars at the last count (-1: not yet counted)

        public string UnderWord()
        {
            try
            {
                BarWorld w = BarWorld.Get;
                return BanquetOn ? "banquet" : WeddingNow ? "wedding" : FestivalNow ? "festival" : FansNight ? "followers' night" : AnniversaryOn ? "anniversary"
                    : (w != null && w.birthday != null && open) ? "birthday" : HappyNow ? "happy hour" : null;
            }
            catch (Exception) { return null; }
        }

        // THE CLOSED SIGN: why nobody is being served just now, in a word or two; null if somebody could be.
        string closedWhy;
        int closedWhyAt = -9999;
        public string ClosedWhy()
        {
            int now = Find.TickManager.TicksGame;
            if (now - closedWhyAt < 100 && now >= closedWhyAt) return closedWhy;
            closedWhyAt = now;
            closedWhy = null;
            if (!Spawned) return null;
            if (!open) closedWhy = "shut";
            else if (DayOffToday) closedWhy = "day off";
            else if (!Hours) closedWhy = "opens at " + openHour + "h";
            else if (apologyHost != null && host == null) closedWhy = "host away";
            else if (host == null) closedWhy = "no host";
            else if (Stock().Count == 0) closedWhy = "sold out";
            return closedWhy;
        }

        // THE FOLLOWER'S SEAT: the longest-standing follower still living; the toast's day and until when it lasts.
        public Pawn Eldest
        {
            get
            {
                if (following == null) return null;
                for (int i = 0; i < following.Count; i++) if (following[i] != null && !following[i].Dead) return following[i];
                return null;
            }
        }
        int toastDay = -1, toastUntil;
        public List<int> fiveOnce = new List<int>();        // FOLLOWERS WITH ONE BAR: diners who have given five stars once

        // THE KNIFE ON THE TICKET: is a colonist making a dish at a bench in the ring just now?
        // REOPENING NIGHT
        public int reopenDay = -1;
        public bool reopenTold;
        public string oldPlace;
        // BRANCH, NOT MOVE
        public Building_SushiBar branchOf;
        string BranchWord(Building_SushiBar first)
        {
            int cells = GenRadial.NumCellsInRadius(5f);
            for (int i = 0; i < cells; i++)
            {
                IntVec3 c = Position + GenRadial.RadialPattern[i];
                if (c.InBounds(Map) && c.GetTerrain(Map) != null && c.GetTerrain(Map).IsWater) return "harbour";
            }
            int dx = Position.x - first.Position.x, dz = Position.z - first.Position.z;
            if (Mathf.Abs(dx) >= Mathf.Abs(dz)) return dx >= 0 ? "east" : "west";
            return dz >= 0 ? "north" : "south";
        }
        public List<Building_SushiBar> Branches()
        {
            var list = new List<Building_SushiBar>();
            if (!Spawned) return list;
            foreach (Building_SushiBar b in Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                if (b != null && b != this && b.Spawned && b.branchOf == this) list.Add(b);
            return list;
        }
        void BranchFrom(Building_SushiBar first)
        {
            if (first == null || !first.Spawned || first == this || served > 0 || branchOf != null) return;
            branchOf = first;
            barName = first.Label + " " + BranchWord(first);
            reputation = first.reputation * 0.5f;
            Messages.Message(Label + " opens as a branch of " + first.Label + ", with half its reputation (" + reputation.ToString("0") + ") to start from. It keeps its own book from here, and wants its own host.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }
        public bool ReopenNow { get { return Spawned && reopenDay == GenDate.DaysPassed && GenLocalDate.HourOfDay(Map) >= 17; } }
        static readonly string[] oldPlaceLines = { "and says the old room had the better draught", "and misses the corner seat at the old place", "and says the new room is the better of the two", "and says it still smells of the old place, which is as it should be", "and found the way here without being told", "and asked whether the old counter came too" };
        void ReopenNotice()
        {
            if (reopenTold || !ReopenNow || !open || !Hours) return;
            reopenTold = true;
            Messages.Message("Reopening night at " + Label + ": the regulars are coming to see the new room" + (oldPlace.NullOrEmpty() ? "" : " and to talk about " + oldPlace) + ". Seats fill faster until closing.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }
        // TAKE A NUMBER
        List<int> ticketLooked = new List<int>();           // ticket holders who went to look at something (not saved)
        static readonly string[] sightNames = { "OS_FishTank", BarProgress.ShowTankName, "OS_FameScroll", "OS_GuestBook", "OS_TrophyBoard" };
        void LookRound(Pawn p)
        {
            if (p.CurJobDef == JobDefOf.Goto) return;
            bool far = !p.Position.InHorDistOf(Position, 12f);
            if (!far && !Rand.Chance(0.2f)) return;
            Thing sight = null; float best = 0f;
            for (int n = 0; n < sightNames.Length; n++)
            {
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(sightNames[n]);
                if (def == null) continue;
                List<Thing> all = Map.listerThings.ThingsOfDef(def);
                for (int k = 0; k < all.Count; k++)
                {
                    Thing t = all[k];
                    if (t == null || !t.Spawned || !t.Position.InHorDistOf(Position, 12f) || t.Position.Fogged(Map)) continue;
                    if (!far && t.Position.InHorDistOf(p.Position, 2.9f)) continue;       // they are looking at this one now
                    float score = far ? -t.Position.DistanceToSquared(p.Position) : Rand.Value;
                    if (sight == null || score > best) { sight = t; best = score; }
                }
            }
            IntVec3 to;
            Map map = Map;
            IntVec3 about = sight != null ? sight.Position : SeatCell(1);
            if (sight == null && !far) return;
            if (!CellFinder.TryFindRandomCellNear(about, map, 2, delegate(IntVec3 c) { return c.Standable(map) && !c.Fogged(map) && p.CanReach(c, PathEndMode.OnCell, Danger.Some); }, out to)) return;
            p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, to), JobCondition.InterruptForced, null, false, true);
            if (sight == null) return;
            MoteMaker.ThrowText(p.DrawPos, Map, "Number in hand: goes to look at the " + sight.LabelShort, new Color(0.85f, 0.95f, 1f), 3.5f);
            if (!ticketLooked.Contains(p.thingIDNumber)) { if (ticketLooked.Count > 40) ticketLooked.RemoveRange(0, 20); ticketLooked.Add(p.thingIDNumber); }
        }
        // TOLD THE WAIT: how many stayed and how many went, all told
        public int toldStayed, toldLeft;
        // Called for the one who has just joined at the back. False if they have gone again.
        bool ToldWait(Pawn joiner, int now)
        {
            int at = queue.Count - 1;
            int wait = at < 0 ? 0 : QueueWait(at) + at * 250;      // a sitting for each full bar ahead, and six minutes for each one ahead in the line
            if (at < 0 || queue[at] != joiner || !HostAvailable || wait <= 1250) return true;
            int minutes = Mathf.CeilToInt(wait / 41.67f);
            if (Regulars.Is(joiner) || joiner.thingIDNumber % 2 == 0)
            {
                toldStayed++;
                queued[at] = now + 1250;
                MoteMaker.ThrowText(joiner.DrawPos, Map, "Told " + minutes + " minutes: will wait", new Color(0.85f, 0.95f, 1f), 3.5f);
                return true;
            }
            toldLeft++;
            queue.RemoveAt(at); queued.RemoveAt(at);
            MoteMaker.ThrowText(joiner.DrawPos, Map, "Told " + minutes + " minutes: another day", new Color(0.9f, 0.9f, 0.8f), 3.5f);
            return false;
        }
        // CHALKED SPECIALS: a plate of the fish of the day, else of the dish of the house, among these; null if neither
        List<int> specialFor = new List<int>();             // diners who took the chalked special (not saved)
        Thing Special(List<Thing> among)
        {
            ThingDef day = BarProgress.FishOfDay;
            if (day != null)
                for (int i = 0; i < among.Count; i++)
                {
                    CompDish cd = among[i].TryGetComp<CompDish>();
                    if (cd != null && cd.fish == day) return among[i];
                }
            if (house != null)
                for (int i = 0; i < among.Count; i++) if (among[i].def == house) return among[i];
            return null;
        }
        // READING THE MENU (not saved): queuers on their way to the stand, and those who have been
        List<int> menuGoing = new List<int>(), menuRead = new List<int>();
        // True if this queuer has just been sent to the stand (so the tidy leaves them be). May reorder the queue.
        bool ReadMenu(Pawn p, int at, Thing stand)
        {
            int id = p.thingIDNumber;
            if (stand == null || menuRead.Contains(id)) return false;
            if (menuRead.Count > 60) menuRead.RemoveRange(0, 30);
            if (menuGoing.Contains(id))
            {
                if (p.CurJobDef == JobDefOf.Goto) return true;
                menuGoing.Remove(id);
                menuRead.Add(id);
                if (!p.Position.InHorDistOf(stand.Position, 2.9f)) return false;         // drifted off: has not read it
                int taste = Diners.Taste(p);
                List<Thing> stock = Stock();
                Thing picked = null;
                for (int k = 0; k < stock.Count; k++)
                    if (Diners.StyleOf(stock[k].def) == taste) { picked = stock[k]; break; }
                if (picked == null && stock.Count > 0) picked = stock[Rand.Range(0, stock.Count)];
                MoteMaker.ThrowText(p.DrawPos, Map, picked != null ? "Reads the menu: the " + picked.def.label : "Reads the menu", new Color(0.9f, 0.9f, 0.75f), 3.5f);
                int front = 0;
                while (front < at && queue[front] != null && menuRead.Contains(queue[front].thingIDNumber)) front++;
                if (front < at)
                {
                    int since = queued[at];
                    queue.RemoveAt(at); queued.RemoveAt(at);
                    queue.Insert(front, p); queued.Insert(front, since);
                }
                return false;
            }
            if (p.CurJobDef == JobDefOf.Goto || !Rand.Chance(0.25f)) return false;
            IntVec3 to;
            Map map = Map;
            if (!CellFinder.TryFindRandomCellNear(stand.Position, map, 1, delegate(IntVec3 c) { return c.Standable(map) && !c.Fogged(map) && p.CanReach(c, PathEndMode.OnCell, Danger.Some); }, out to)) return false;
            p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, to), JobCondition.InterruptForced, null, false, true);
            menuGoing.Add(id);
            return true;
        }
        // RUSH FATIGUE
        public int rushDay = -1, rushCount, rushTotal, wornDay = -1;
        // RIVALRY BEHIND THE BAR
        public int tallyDay = -1, tallyHost, tallySecond;
        public Pawn tallyA, tallyB;
        void TallyCount(bool bySecond)
        {
            int today = GenDate.DaysPassed;
            if (tallyDay != today || tallyA != host || tallyB != apprentice)
            {
                TallySettle(true);
                tallyDay = today; tallyHost = 0; tallySecond = 0; tallyA = host; tallyB = apprentice;
            }
            if (bySecond) tallySecond++; else tallyHost++;
        }
        void TallySettle(bool force)
        {
            if (tallyDay < 0 || (!force && tallyDay == GenDate.DaysPassed)) return;
            Pawn a = tallyA, b = tallyB; int na = tallyHost, nb = tallySecond;
            tallyDay = -1; tallyHost = 0; tallySecond = 0; tallyA = null; tallyB = null;
            if (a == null || b == null || a.Dead || b.Dead || na + nb < 6 || Mathf.Abs(na - nb) < 2) return;
            if (a.needs == null || a.needs.mood == null || b.needs == null || b.needs.mood == null) return;
            bool friends = a.relations != null && b.relations != null && a.relations.OpinionOf(b) >= 20 && b.relations.OpinionOf(a) >= 20;
            Pawn ahead = na > nb ? a : b, behind = na > nb ? b : a;
            string count = Mathf.Max(na, nb) + " plates to " + Mathf.Min(na, nb);
            if (friends)
            {
                ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_TallyBetweenFriends");
                if (th != null) { a.needs.mood.thoughts.memories.TryGainMemory(th, b); b.needs.mood.thoughts.memories.TryGainMemory(th, a); }
                if (Spawned) Messages.Message("Yesterday's tally at " + Label + ": " + ahead.LabelShort + " served " + count + " of " + behind.LabelShort + "'s. They are friends, and neither minds.", new LookTargets(this), MessageTypeDefOf.SilentInput, false);
                return;
            }
            ThoughtDef up = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_AheadBehindBar"), down = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_BehindBehindBar");
            if (up != null) ahead.needs.mood.thoughts.memories.TryGainMemory(up, behind);
            if (down != null) behind.needs.mood.thoughts.memories.TryGainMemory(down, ahead);
            if (Spawned) Messages.Message("Yesterday's tally at " + Label + ": " + ahead.LabelShort + " served " + count + " of " + behind.LabelShort + "'s, and " + behind.LabelShort + " has not forgotten it.", new LookTargets(this), MessageTypeDefOf.SilentInput, false);
        }
        public Pawn wornWho;
        public const int RushMost = 3;
        public bool WornNow { get { return wornDay == GenDate.DaysPassed && wornWho != null && host == wornWho; } }
        void CountRush(Pawn who)
        {
            int today = GenDate.DaysPassed;
            if (rushDay != today) { rushDay = today; rushCount = 0; }
            rushCount++;
            rushTotal++;
            if (rushCount != RushMost + 1 || who == null) return;
            wornDay = today + 1;
            wornWho = who;
            Messages.Message(who.LabelShort + " has left " + Label + " to rush an order " + rushCount + " times today, and is worn out by it: tomorrow their first plate will be slow.", new LookTargets(who), MessageTypeDefOf.NegativeEvent, false);
        }
        // THE COUNTER SHOW
        bool counterShow;
        int counterShowAt = -9999;
        public bool CounterShow
        {
            get
            {
                int now = Find.TickManager.TicksGame;
                if (now - counterShowAt < 60 && now >= counterShowAt) return counterShow;
                counterShowAt = now;
                counterShow = false;
                try
                {
                    counterShow = Spawned && rusher != null && rusher.Spawned && rusher.Map == Map && !rusher.Downed && now - rushedAt < 7500
                        && rusher.CurJobDef == JobDefOf.DoBill && rusher.Position.InHorDistOf(Position, 6.9f);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the counter show: " + e, 81223669); }
                return counterShow;
            }
        }
        bool cookAtWork;
        int cookAtWorkAt = -9999;
        public bool CookAtWork
        {
            get
            {
                int now = Find.TickManager.TicksGame;
                if (now - cookAtWorkAt < 60 && now >= cookAtWorkAt) return cookAtWork;
                cookAtWorkAt = now;
                cookAtWork = false;
                if (!Spawned) return false;
                try
                {
                    List<Pawn> cooks = Map.mapPawns.FreeColonistsSpawned;
                    for (int i = 0; i < cooks.Count && !cookAtWork; i++)
                    {
                        Pawn c = cooks[i];
                        Job j = c == null ? null : c.CurJob;
                        if (j == null || j.def != JobDefOf.DoBill || j.bill == null || j.bill.recipe == null || j.bill.recipe.products == null) continue;
                        if (!c.Position.InHorDistOf(Position, StockRadius + 2f)) continue;
                        List<ThingDefCountClass> made = j.bill.recipe.products;
                        for (int k = 0; k < made.Count; k++) if (made[k] != null && Dishes.IsDish(made[k].thingDef)) { cookAtWork = true; break; }
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the knife on the ticket: " + e, 81223647); }
                return cookAtWork;
            }
        }

        // RESERVED IN THE TANK (not saved): the stacks spoken for on every map, by the bar that keeps them; the
        // bills the bars ordered for pointed-at fish, which may still take them; and this bar's own
        static Dictionary<int, Building_SushiBar> spokenFor = new Dictionary<int, Building_SushiBar>();
        static HashSet<Bill> pointBills = new HashSet<Bill>();
        List<Thing> spoken = new List<Thing>();
        List<Pawn> spokenBy = new List<Pawn>();

        // Is this thing a fish some waiting diner pointed at, so that this bill must leave it be?
        public static bool Spoken(Thing t, Bill bill)
        {
            if (t == null || spokenFor.Count == 0) return false;
            Building_SushiBar bar;
            if (!spokenFor.TryGetValue(t.thingIDNumber, out bar)) return false;
            if (bar == null || !bar.Spawned || bar.Map != t.MapHeld) { spokenFor.Remove(t.thingIDNumber); return false; }
            return bill == null || !pointBills.Contains(bill);
        }

        void Reserve()
        {
            for (int i = 0; i < spoken.Count; i++)
                if (spoken[i] != null) spokenFor.Remove(spoken[i].thingIDNumber);
            List<Pawn> before = spokenBy;
            spoken = new List<Thing>();
            spokenBy = new List<Pawn>();
            if (pointBills.Count > 60) pointBills.RemoveWhere(delegate(Bill b) { return b == null || b.deleted; });
            if (!Spawned || BanquetOn) return;
            List<Thing> tanks = null;
            for (int i = 0; i < seats.Count; i++)
            {
                Pawn p = seats[i];
                if (p == null || !p.Spawned || p.jobs == null) continue;
                JobDriver_DineAtBar d = p.jobs.curDriver as JobDriver_DineAtBar;
                if (d == null || !d.Unserved || d.pointed == null) continue;
                if (tanks == null)
                {
                    tanks = new List<Thing>();
                    List<ThingDef> tds = BarProgress.TankDefs();
                    for (int k = 0; k < tds.Count; k++) tanks.AddRange(Map.listerThings.ThingsOfDef(tds[k]));
                }
                Thing best = null;
                for (int k = 0; k < tanks.Count; k++)
                {
                    Thing tank = tanks[k];
                    if (tank == null || !tank.Spawned || !tank.Position.InHorDistOf(Position, BarProgress.DecorRadius)) continue;
                    foreach (IntVec3 c in tank.OccupiedRect())
                    {
                        List<Thing> here = c.GetThingList(Map);
                        for (int j = 0; j < here.Count; j++)
                        {
                            Thing t = here[j];
                            if (t == null || t.def != d.pointed || spokenFor.ContainsKey(t.thingIDNumber)) continue;
                            if (best == null || t.stackCount < best.stackCount) best = t;
                        }
                    }
                }
                if (best == null) continue;
                spokenFor[best.thingIDNumber] = this;
                spoken.Add(best);
                spokenBy.Add(p);
                if (!before.Contains(p)) MoteMaker.ThrowText(best.DrawPos, Map, "Spoken for", new Color(0.8f, 0.95f, 1f), 3.5f);
            }
        }

        // WHO GOT IT (not saved): who pointed, and who was served their fish first
        List<Pawn> gotFrom = new List<Pawn>(), gotBy = new List<Pawn>();

        // This diner has just eaten a dish of this fish. Was somebody else waiting for it? And did somebody take theirs?
        string WhoGotIt(Pawn diner, ThingDef fish, ThingDef pointedAt)
        {
            if (gotFrom.Count > 12) { gotFrom.RemoveRange(0, 6); gotBy.RemoveRange(0, 6); }
            if (fish != null && DishOf(fish) == null)
                for (int i = 0; i < seats.Count; i++)
                {
                    Pawn p = seats[i];
                    if (p == null || p == diner || p.jobs == null || gotFrom.Contains(p)) continue;
                    JobDriver_DineAtBar d = p.jobs.curDriver as JobDriver_DineAtBar;
                    if (d != null && d.Unserved && d.pointed == fish) { gotFrom.Add(p); gotBy.Add(diner); }
                }
            int at = gotFrom.IndexOf(diner);
            if (at < 0) return null;
            Pawn took = gotBy[at];
            gotFrom.RemoveAt(at); gotBy.RemoveAt(at);
            if (took == null || took.Dead || pointedAt == null || fish == pointedAt) return null;
            ThoughtDef sour = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_TookMyFish");
            if (sour != null)
            {
                if (diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(sour, took);
                if (took.needs != null && took.needs.mood != null) took.needs.mood.thoughts.memories.TryGainMemory(sour, diner);
            }
            return took.LabelShort;
        }

        // TIDY ORDERS (none of this is saved)
        List<Bill_Production> orderBills = new List<Bill_Production>();
        List<int> orderAdded = new List<int>();
        List<bool> orderOurs = new List<bool>();

        void NoteOrder(Bill_Production bill, bool ours)
        {
            int at = orderBills.IndexOf(bill);
            if (at < 0) { orderBills.Add(bill); orderAdded.Add(1); orderOurs.Add(ours); }
            else orderAdded[at]++;
        }

        void TidyOrders()
        {
            if (orderBills.Count == 0) return;
            for (int i = 0; i < seats.Count; i++)
            {
                Pawn p = seats[i];
                JobDriver_DineAtBar d = p == null || p.jobs == null ? null : p.jobs.curDriver as JobDriver_DineAtBar;
                if (d != null && d.Unserved) return;        // somebody is still waiting for it
            }
            int taken = 0, removed = 0;
            for (int i = 0; i < orderBills.Count; i++)
            {
                Bill_Production b = orderBills[i];
                if (b == null || b.DeletedOrDereferenced || b.billStack == null || b.repeatMode != BillRepeatModeDefOf.RepeatCount) continue;
                int back = Math.Min(orderAdded[i], b.repeatCount);
                if (back > 0) { b.repeatCount -= back; taken += back; }
                if (orderOurs[i] && b.repeatCount <= 0) { b.billStack.Delete(b); removed++; }
            }
            orderBills.Clear(); orderAdded.Clear(); orderOurs.Clear();
            if (taken > 0 || removed > 0) Messages.Message(Label + ": " + (taken > 0 ? taken + (taken == 1 ? " plate" : " plates") + " ordered and never made " + (taken == 1 ? "has" : "have") + " been taken off the bills" : "the finished orders have been cleared") + (removed > 0 ? ", and " + removed + (removed == 1 ? " empty bill" : " empty bills") + " removed from the counter." : "."), new LookTargets(this), MessageTypeDefOf.SilentInput, false);
        }

        // SISTER BARS
        Building_SushiBar sister;
        public Building_SushiBar Sister
        {
            get
            {
                if (sister != null && (sister.Destroyed || !sister.Spawned || sister.Map != Map || sister.sister != this)) sister = null;
                return sister;
            }
        }

        public void SetSister(Building_SushiBar other)
        {
            if (sister != null && sister.sister == this) sister.sister = null;
            sister = null;
            if (other == null || other == this) return;
            if (other.sister != null && other.sister.sister == other) other.sister.sister = null;
            other.sister = this;
            sister = other;
            Messages.Message(Label + " and " + other.Label + " are sister bars now: they leave each other's followers be, and a full queue at one is sent over to the other.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // A PRICE WAR
        float markupWas = -1f;
        public int cutRun;
        int priceDay = -1;
        void PriceWar()
        {
            int day = GenDate.DaysPassed;
            if (day == priceDay) return;
            priceDay = day;
            if (markupWas >= 0f) cutRun = markup < markupWas - 0.001f ? cutRun + 1 : 0;
            markupWas = markup;
            if (cutRun < 3) return;
            foreach (Building_SushiBar other in Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (other == null || other == this || !other.Spawned || other.cutRun < 3) continue;
                reputation = Mathf.Max(0f, reputation - 3f);
                other.reputation = Mathf.Max(0f, other.reputation - 3f);
                cutRun = 0; other.cutRun = 0;
                Messages.Message(Label + " and " + other.Label + " have undercut each other three days running. The town thinks the colony's bars are cheapening themselves: both lose three points of reputation.", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
                return;
            }
        }

        void StarCheck()
        {
            int whole = HalfStars / 2;
            if (starsShown < 0) { starsShown = whole; return; }
            if (whole > starsShown && !barName.NullOrEmpty())
            {
                Sound("OS_Bar_StarChime");
                Messages.Message(barName + " has a new star: " + whole + (whole == 1 ? " star" : " stars") + " under its name now.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            starsShown = whole;
        }

        // The small line under the bar's name: its stars, and tonight's occasion in a word.
        public string UnderName()
        {
            int stars = Mathf.Clamp(Mathf.RoundToInt(reputation / 20f), 1, 5);
            string line = "";
            for (int i = 0; i < stars; i++) line += (i > 0 ? " " : "") + "*";
            string word = null;
            try
            {
                BarWorld w = BarWorld.Get;
                word = BanquetOn ? "banquet" : WeddingNow ? "wedding" : FestivalNow ? "festival" : FansNight ? "followers' night" : AnniversaryOn ? "anniversary"
                    : (w != null && w.birthday != null && open) ? "birthday" : HappyNow ? "happy hour" : null;
            }
            catch (Exception) { }
            if (word == null) { try { word = ClosedWhy(); } catch (Exception) { } }       // THE CLOSED SIGN
            return word == null ? line : line + "  " + word;
        }

        public bool IllTalk { get { return illUntil > 0 && Find.TickManager.TicksGame < illUntil; } }
        public bool talkBig;                    // the next party called is a larger one
        public ThingDef setA, setB;             // the set menu's two dishes (both null or both set)
        public bool lastSet;                    // the plate Serve last handed over was the set (not saved)
        public int setsSold;
        public int openHour = 10, closeHour = 22;   // each bar keeps its own hours (set on the menu)
        public const int LunchUntil = 12, LateFrom = 22;
        public const int EarliestOpen = 4;          // THE HOURS: the night's tidying-up runs before 4h
        public const int BanquetHour = 18;
        public const int BookHour = 17;
        public const int Patience = 2000;           // ticks a seated diner waits to be served
        public const int ServeTicks = 150;          // ticks the host takes over one plate
        public const int EatTicks = 450;
        const int Day = 60000;

        public bool open = true;
        public Pawn host;
        public float reputation;
        public int served, reviews, earned, walkouts;
        public float starSum;
        public List<Pawn> seats = new List<Pawn>();
        public List<string> lastReviews = new List<string>();
        public int nextDiners, nextRequest;
        // the special request, if one is standing
        public ThingDef wantDef;
        public int wantQuality, wantReward, wantUntil;
        public Pawn courier;                        // COURIER: who is on the way to collect the export order
        public int courierUntil;                    // and when the bar stops waiting for them
        public bool cratePacked;                    // THE CRATE: the order that stands has been packed
        public Pawn lastCourier;                    // COURIER'S WORD: the one who last collected an order here
        public string exportHouse;                  // ASKED FOR BY NAME: the house whose bottles the standing order wants, or null
        public Dictionary<string, string> houseSent = new Dictionary<string, string>();     // by faction load id: the house last sent them
        List<string> houseSentKeys, houseSentVals;
        bool ExportFits(Thing t)
        {
            if (exportHouse.NullOrEmpty()) return true;
            CompHouseLabel c = t == null ? null : t.TryGetComp<CompHouseLabel>();
            return c != null && c.house == exportHouse;
        }
        void ExportHouseNote(Thing t)
        {
            CompHouseLabel c = t == null ? null : t.TryGetComp<CompHouseLabel>();
            if (c == null || c.house.NullOrEmpty() || exportFaction == null) return;
            if (houseSent == null) houseSent = new Dictionary<string, string>();
            houseSent[exportFaction.GetUniqueLoadID()] = c.house;
        }
        string ExportWhat { get { return exportDef == null ? "" : exportHouse.NullOrEmpty() ? exportDef.label : exportHouse + " " + exportDef.label; } }
        public Dictionary<string, int> courierWord = new Dictionary<string, int>();     // by faction load id: 1 fed well, -1 kept past dark
        List<string> courierWordKeys; List<int> courierWordVals;
        void CourierSays(Pawn who, int word)
        {
            if (who == null || who.Faction == null) return;
            if (courierWord == null) courierWord = new Dictionary<string, int>();
            courierWord[who.Faction.GetUniqueLoadID()] = word;
        }
        public Thing exportCrate;
        public const string CrateName = "OS_ExportCrate";
        bool CrateOk { get { return exportCrate != null && !exportCrate.Destroyed && exportCrate.MapHeld == Map; } }
        bool PackCrate()
        {
            ThingDef crateDef = DefDatabase<ThingDef>.GetNamedSilentFail(CrateName);
            if (crateDef == null || exportDef == null || ExportReady() < exportCount) return false;
            int left = exportCount;
            List<Thing> all = new List<Thing>(Map.listerThings.ThingsOfDef(exportDef));
            for (int i = 0; i < all.Count && left > 0; i++)
            {
                Thing t = all[i];
                if (t == null || !t.Spawned || t.IsForbidden(Faction.OfPlayer) || !t.Position.InHorDistOf(Position, StockRadius)) continue;
                if (!ExportFits(t)) continue;           // ASKED FOR BY NAME
                int take = Math.Min(left, t.stackCount);
                ExportHouseNote(t);
                Thing gone = take >= t.stackCount ? t : t.SplitOff(take);
                if (!gone.Destroyed) gone.Destroy(DestroyMode.Vanish);
                left -= take;
            }
            Thing crate = ThingMaker.MakeThing(crateDef);
            GenPlace.TryPlaceThing(crate, InteractionCell, Map, ThingPlaceMode.Near);
            exportCrate = crate; cratePacked = true;
            Messages.Message((host == null ? "The host" : host.LabelShort) + " has packed " + exportCount + " " + exportDef.label + " into a crate at " + Label + ". Keep it safe until it is collected: a crate burnt or carried off is an order lost.", new LookTargets(crate), MessageTypeDefOf.NeutralEvent, false);
            return true;
        }
        void CrateLost()
        {
            string what = exportDef == null ? "the order" : exportCount + " " + exportDef.label;
            Faction buyer = exportFaction;
            cratePacked = false; exportCrate = null; exportDef = null; exportFaction = null; courier = null;
            reputation = Mathf.Max(0f, reputation - 1f);
            Messages.Message("The crate of " + what + " packed at " + Label + (buyer == null ? "" : " for " + buyer.Name) + " is gone: burnt, broken or carried off. The order is lost, and the goods with it.", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
        }
        // the order has ended with the crate still standing: open it and put the goods back
        void CrateBack()
        {
            if (!cratePacked) return;
            bool ok = CrateOk;
            IntVec3 at = ok ? exportCrate.PositionHeld : Position;
            if (ok) exportCrate.Destroy(DestroyMode.Vanish);
            cratePacked = false; exportCrate = null;
            if (!ok || exportDef == null) return;
            int left = exportCount;
            while (left > 0)
            {
                Thing back = ThingMaker.MakeThing(exportDef);
                if (!exportHouse.NullOrEmpty()) { CompHouseLabel backLabel = back.TryGetComp<CompHouseLabel>(); if (backLabel != null) backLabel.house = exportHouse; }      // ASKED FOR BY NAME
                back.stackCount = Mathf.Min(left, exportDef.stackLimit);
                left -= back.stackCount;
                GenPlace.TryPlaceThing(back, at, Map, ThingPlaceMode.Near);
            }
        }
        public ThingDef exportDef;                  // an export order, while one stands
        public Faction exportFaction;
        public int exportCount, exportPay, exportUntil, nextExport = -1;
        static readonly string[] exportNames = { "OS_SoySauce", "OS_AgedSoy", "OS_Sake", "OS_Pickles" };
        static Texture2D exportIcon;
        // the menu
        public float markup = 1f;
        public int happyStart = 15, happyLength;        // a length of 0 is no happy hour
        public float happyMarkup = 0.8f;
        public ThingDef house;
        public int houseStreak, houseDay = -1;
        public int seasonStyle = -1;        // the style last seen to be in season, for the message when it changes
        public const int HouseMost = 25;
        public List<ThingDef> offMenu = new List<ThingDef>();
        public bool pourSake = true;
        public bool setCondiments = true;
        public bool pourTea = true;
        public int closeAskDay = -1, shineDay = -1, shine;  // closing up: the day it was asked for, the day its bonus is for, reviews left
        public int earlyDay = -1, earlyStage, earlyCount, earlySeated;     // the queue for tomorrow: its day; 1 expected, 2 at the door
        public List<int> earlyIds = new List<int>();        // who is in it and not yet seated
        public ThingDef limitDef;                   // the dish on a limited run,
        public int limitN, limitDay = -1, limitSold; // how many a day (0: none), and how many have gone today
        public bool dayInStock;                     // a dish of the fish of the day is in the stock now (not saved)
        public bool flight;                         // tasting flights for the wealthy and the critic
        public int flightsSold;
        public int pairings;                        // PAIRING: flights poured with sake, a cup to a plate
        public bool lastFlight;                     // what Serve last handed over was a flight (not saved)
        public List<string> monthNames = new List<string>();    // COOK OF THE MONTH: this quadrum's mentions, by cook
        public List<int> monthFives = new List<int>();
        public int monthOf = -1, cookOfMonthFives;              // the quadrum being counted (days passed / 15)
        public string cookOfMonth;                              // last quadrum's winner, or null
        public List<string> praiseNames = new List<string>();   // cooks named in five-star reviews
        public List<int> praiseFives = new List<int>();         // and how many such reviews each has
        public string fanOf;                        // an admirer is coming for anything by this cook
        public int fanUntil;                        // until this tick
        public string lastFan;                      // whose cooking the diner Serve last served had asked for (not saved)
        public ThingDef firstDish;                  // ANNIVERSARY PLATE: the first dish the bar ever sold
        public int annivPlateYear = -1;             // the year its anniversary plate was last served
        public ThingDef AnnivDish { get { return firstDish ?? house; } }
        public int firstDoy = -1, firstYear = -1;   // the day of the year and the year of the bar's first plate
        public int annivYear = -1;                  // the year whose anniversary has been announced
        public bool annivCalled;                    // and its visitors sent for
        public int roundsPoured;                    // rounds a regular has stood the bar from a kept bottle
        public int icedTeas;                        // pots of tea poured over ice in summer
        // A HOST IN THEIR OWN RIGHT: whose plates are counted, how many they have served alone, and who has made it
        public Pawn soloFor, journeyman;
        public int soloPlates;
        public const int SoloPlates = 200;
        // Is the bar's second (apprentice, or the one covering as host) a host in their own right?
        public bool JourneymanOn { get { return journeyman != null && (covering ? host == journeyman : apprentice == journeyman); } }
        void SoloPlate()
        {
            if (!covering || host == null) return;
            if (soloFor != host) { soloFor = host; soloPlates = 0; }
            soloPlates++;
            if (soloPlates < SoloPlates || journeyman == host) return;
            journeyman = host;
            bool longBar = SeatCount >= 5;
            if (longBar) twoHosts = true;
            Find.LetterStack.ReceiveLetter("A host in their own right",
                host.LabelShort + " has served " + SoloPlates + " plates alone at " + Label + ", standing in for the host, and nobody calls them the apprentice any more."
                + "\n\nStanding in while the host cooks an order, they are as quick as the host. " + (longBar ? "And this bar is long enough for two: \"Second host\" has been switched on, and reviews written with both behind the bar are a quarter star better." : "At a long bar of five seats, with \"Second host\" switched on, reviews written with both behind the bar would be a quarter star better.")
                + "\n\nThey stay at this bar. A bar of their own is another matter, and goes by what they have learned.",
                LetterDefOf.PositiveEvent, new LookTargets(host));
        }
        public List<string> orderLines = new List<string>();    // ORDERS MESSAGE BY DISH: this morning's orders, a line a dish
        public int orderLinesDay = -1;
        public DayLog soldLog = new DayLog();               // SELL-THROUGH (SellThrough.cs): plates sold, by dish and day
        // YESTERDAY'S SALES ON THE BOARD
        public int fishDay = -1;
        public List<ThingDef> fishNow = new List<ThingDef>(), fishWas = new List<ThingDef>();
        public List<int> fishNowN = new List<int>(), fishWasN = new List<int>();
        void FishDayTurn()
        {
            if (fishNow == null) fishNow = new List<ThingDef>();
            if (fishWas == null) fishWas = new List<ThingDef>();
            if (fishNowN == null) fishNowN = new List<int>();
            if (fishWasN == null) fishWasN = new List<int>();
            int today = GenDate.DaysPassed;
            if (fishDay == today) return;
            if (fishDay == today - 1) { fishWas = fishNow; fishWasN = fishNowN; }
            else { fishWas = new List<ThingDef>(); fishWasN = new List<int>(); }
            fishNow = new List<ThingDef>(); fishNowN = new List<int>();
            fishDay = today;
        }
        void SoldFish(ThingDef fish)
        {
            if (fish == null) return;
            FishDayTurn();
            int at = fishNow.IndexOf(fish);
            while (fishNowN.Count < fishNow.Count) fishNowN.Add(0);
            if (at < 0) { fishNow.Add(fish); fishNowN.Add(1); } else fishNowN[at]++;
        }
        // "sold yesterday: 4 tuna (12 in store), 2 cod (none in store)"; null if it sold nothing.
        public string FishSalesLine()
        {
            FishDayTurn();
            if (fishWas.Count == 0 || !Spawned) return null;
            var order = new List<int>();
            for (int i = 0; i < fishWas.Count && i < fishWasN.Count; i++) if (fishWas[i] != null) order.Add(i);
            if (order.Count == 0) return null;
            order.Sort(delegate(int a, int b) { return fishWasN[b].CompareTo(fishWasN[a]); });
            var sb = new StringBuilder();
            for (int k = 0; k < order.Count && k < 8; k++)
            {
                ThingDef f = fishWas[order[k]];
                int have = Map.resourceCounter.GetCount(f);
                if (k > 0) sb.Append(", ");
                sb.Append(fishWasN[order[k]] + " " + f.label + " (" + (have > 0 ? have + " in store" : "none in store") + ")");
            }
            if (order.Count > 8) sb.Append(", and " + (order.Count - 8) + " more kinds");
            return "sold yesterday, by fish: " + sb + ".";
        }

        // HOT DAY, COLD PLATES
        public bool HotDay { get { return Spawned && Map.mapTemperature.OutdoorTemp > 30f; } }
        int hotTold = -1;                                   // the day the heat was last announced (not saved)
        List<int> hotFor = new List<int>();                 // diners handed a hot plate on a hot day (not saved)
        static bool HotPlate(ThingDef d) { int st = Diners.StyleOf(d); return st == Diners.Stew || st == Diners.Grilled; }
        void HotNotice()
        {
            if (!HotDay || !open || !Hours || hotTold == GenDate.DaysPassed) return;
            hotTold = GenDate.DaysPassed;
            MoteMaker.ThrowText(DrawPos, Map, "Too hot for the grill today", new Color(1f, 0.85f, 0.6f), 4f);
            Messages.Message("It is over 30C at " + Label + ": the diners will not want stew or anything off the grill today. They will ask for sashimi, chirashi and other cold plates, and mind if there are none.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
        }

        // SIDES SWITCHBOARD: which extras are held back (a bit each), how often each went out this season, and the season counted
        public int sidesOff, sideSeason = -1;
        public List<int> sideUsed = new List<int>();
        public const int SideShaved = 0, SideAmber = 1, SideSorry = 2, SideIcedTea = 3, SideSoy = 4, SideSakeIce = 5, SideCount = 6;
        public static readonly string[] SideNames = { "Shaved ice with berries after, on hot days (a block of ice to ten bowls, two berries a bowl)", "A shaving of ambergris on the plates of the wealthy, magnates and the critic (one lump each)", "A drink on the house for a diner who did not get the fish they pointed at (a bottle of sake)", "Tea poured over ice in summer (one pot in four takes a block)", "The two-year soy for the critic and magnates (a bottle each)", "Sake over ice on hot days (a block to twenty cups)" };
        public bool Side(int i) { return (sidesOff & (1 << i)) == 0; }
        void SideSeasonCheck()
        {
            if (sideUsed == null) sideUsed = new List<int>();
            while (sideUsed.Count < SideCount) sideUsed.Add(0);
            int season = GenDate.DaysPassed / 15;
            if (season == sideSeason) return;
            sideSeason = season;
            for (int k = 0; k < sideUsed.Count; k++) sideUsed[k] = 0;
        }
        void SideUse(int i) { SideSeasonCheck(); sideUsed[i]++; }
        public int SideUsed(int i) { SideSeasonCheck(); return sideUsed[i]; }
        // NAMED HERBS: which herb goes with a dish of this style
        public static string HerbName(int style)
        {
            return style == Diners.Stew ? "mitsuba" : style == Diners.Grilled || style == Diners.Fried ? "sansho leaf" : "shiso";
        }
        // KITCHEN GARDEN TALLY: by season (spring, summer, fall, winter)
        public List<int> garnishAll = new List<int> { 0, 0, 0, 0 }, garnishPicked = new List<int> { 0, 0, 0, 0 };
        static readonly string[] seasonWords = { "spring", "summer", "fall", "winter" };
        void GarnishFix()
        {
            if (garnishAll == null) garnishAll = new List<int>();
            if (garnishPicked == null) garnishPicked = new List<int>();
            while (garnishAll.Count < 4) garnishAll.Add(0);
            while (garnishPicked.Count < 4) garnishPicked.Add(0);
        }
        void GarnishCount(bool picked)
        {
            GarnishFix();
            Season s = GenLocalDate.Season(Map);
            int k = s == Season.Spring ? 0 : s == Season.Summer || s == Season.PermanentSummer ? 1 : s == Season.Fall ? 2 : s == Season.Winter || s == Season.PermanentWinter ? 3 : -1;
            if (k < 0) return;
            garnishAll[k]++;
            if (picked) garnishPicked[k]++;
        }
        public string GarnishLine()
        {
            GarnishFix();
            int all = 0, picked = 0; string parts = "";
            for (int k = 0; k < 4; k++)
            {
                if (garnishAll[k] <= 0) continue;
                all += garnishAll[k]; picked += garnishPicked[k];
                parts += (parts.Length > 0 ? ", " : "") + seasonWords[k] + " " + garnishPicked[k] + " of " + garnishAll[k];
            }
            if (all <= 0) return null;
            return "Garnishes picked that morning: " + parts + " (" + (100f * picked / all).ToString("0") + "% of all " + all + " set out).";
        }
        public const string TwoYearSetName = "OS_CondimentSetVintage";       // TWO-YEAR SET
        // CELLAR BOOK FROM THE BAR (not saved)
        Dictionary<string, int> usedToday = new Dictionary<string, int>(), usedWas = new Dictionary<string, int>();
        int usedDay = -1;
        void UseTurn()
        {
            int today = GenDate.DaysPassed;
            if (usedDay == today) return;
            usedWas = usedDay == today - 1 ? usedToday : new Dictionary<string, int>();
            usedToday = new Dictionary<string, int>();
            usedDay = today;
        }
        void UseNote(Thing t)
        {
            try
            {
                if (t == null || t.def == null || !Dialog_CellarBook.Keeps(t.def.defName)) return;
                UseTurn();
                int n;
                usedToday.TryGetValue(t.def.defName, out n);
                usedToday[t.def.defName] = n + 1;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bar's cellar notes: " + e, 81223683); }
        }
        public Dictionary<string, int> UsedYesterday { get { UseTurn(); return usedWas; } }
        public bool tastingFree;                    // ON THE HOUSE
        public int tastingGiven;
        public int owlBottles, owlAfterMidnight, owlTeas;       // SAKE FIRST
        public int tastingSold, tastingStayed;      // TASTING PLATE TALLY
        public int pauperPickles;                   // PICKLES ON THE SIDE: dishes of pickles given to a thin purse as the whole garnish
        public int icedSakes, iceCups;              // ICE FOR THE DRINKS: cups of sake poured over ice, and cups left in the block that is started

        bool SakeOverIce()
        {
            if (!Spawned || !Side(SideSakeIce) || Map.mapTemperature.OutdoorTemp <= 25f) return false;
            if (iceCups <= 0)
            {
                Thing ice = InReach(IceCutting.BlockName);
                if (ice == null) return false;
                UseNote(ice);
                Thing one = ice.stackCount > 1 ? ice.SplitOff(1) : ice;
                if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
                iceCups = 20;
            }
            iceCups--;
            icedSakes++;
            SideUse(SideSakeIce);
            return true;
        }
        public bool breakfast;                      // staff meals sold as breakfast before 9h
        public int breakfasts;                      // how many have been
        public const string PorridgeName = "OS_RicePorridge";
        public bool lastPorridge;                   // RICE PORRIDGE: the breakfast Serve last handed over was porridge (not saved)
        public bool lastBreakfast;                  // what Serve last handed over was a breakfast (not saved)
        public const int BreakfastUntil = 9;
        public const int NorenGrace = 300;          // ticks of a diner's wait that a noren takes away
        public int restEvery;                       // a day off every so many days (0: never)
        public int doorNotes, noteHour = -1;        // CLOSED SIGN: notes left on the day off, and the hour last looked at
        public int missDay = -1, missLeft;          // the day after one: the day, and how many are still to be seated at once
        public bool lockIn;                         // the door may be locked for a regular at closing
        public int lockDay = -1, lockIns;           // the last day it was, and how often in all
        public Pawn musician;                       // plays at the bar of an evening
        public int musicTips;                       // what their playing has brought in
        float nextTune;                             // real time; not saved
        public bool familyMeal;                     // host and apprentice eat a staff meal together before opening
        public int familyDay = -1;                  // the day it was last seen to
        public List<string> dayCooks = new List<string>();     // TEA FOR THE COOK: today's cooks by name
        public List<int> dayCookN = new List<int>();           // and the plates of each that were eaten here
        public int dayCooksOf = -1;                 // the day (days passed) those are counted for
        public string topCook;                      // who made most of yesterday's
        public int cookTeaDay = -1, steadyDay = -1; // the day the cook was last sent for tea; the day they are collected for
        public Pawn cookTeaPending, steadyCook;     // sent and not yet calm; collected
        public bool steadyUsed;                     // their one sure dish is made
        public int teaBreakDay = -1;                // the day the host was last sent for a cup before opening
        public bool teaPending;                     // sent, and not yet seen to have drunk it
        public int collectedDay = -1;               // the day the host is collected for
        public int rattledDay = -1;                 // RATTLED: the day (of the year) the host was shaken
        public bool rattledUsed;                    // and the one long wait has been charged for it
        public string rattledWhy;                   // what did it
        public bool collectedUsed;                  // and the one long wait has been forgiven
        public bool soupCourse;                     // a cup of clear stock before the plate
        public bool runTabs;
        public List<int> goldSeatIds = new List<int>();          // THE GOLD CARD'S SEAT: whose, where, and the name on the plate
        public List<IntVec3> goldSeats = new List<IntVec3>();
        public List<string> goldSeatNames = new List<string>();
        public List<string> complaints = new List<string>(), complaintCauses = new List<string>();      // THE COMPLAINT BOOK
        public List<int> complaintDays = new List<int>();
        Pawn apologyHost;                           // AN APOLOGY IN PERSON: the host who has gone to town, and until when
        int apologyUntil;
        int specimenDay = -1;                       // SPECIMEN OF THE DAY: the day one was last served
        Pawn goldFriend;                            // A FRIEND'S FIRST ORDER: the friend brought, and what they will have
        ThingDef goldFriendDish;
        public bool carryTabs;                      // TABS THAT CARRY: settle only what is past half the limit
        public int tabLimit = 200;                  // the most a regular may owe
        public bool GenerousTabs { get { return runTabs && tabLimit >= 300; } }
        public string barName;
        public List<Pawn> following = new List<Pawn>();    // diners who gave this bar five stars and come back to it by choice
        public int tankFedDay = -1;                         // the day the tank by this bar was last fed (-1: not yet known)
        public const int FeedScraps = 3, StarveDays = 3;
        List<int> boatFor = new List<int>();                // CATCH OF THE HOUR: diners whose plate is straight off the boat (not saved)
        public int heldBack;                                // YESTERDAY'S FISH: plates kept from the critic or a magnate
        public const float StaleDays = 3f;
        public int feedRush = -1;                           // THE TANK AT FEEDING TIME: the tick the rush ends (not saved)
        public const int RushTicks = 300;
        public int fedRun;                                  // FAT FISH: days running the tank has been fed
        public int feedHour = -1;                           // FEEDING AS A SHOW: the hour the tank is fed at (-1: as soon as open)
        List<int> showSaw = new List<int>();                // the diners who watched today's feeding (not saved)
        public bool TankFed { get { return tankFedDay >= 0 && tankFedDay == GenDate.DaysPassed; } }
        public bool TankStarved { get { return tankFedDay >= 0 && GenDate.DaysPassed - tankFedDay >= StarveDays; } }

        public const string PickledName = "OS_Dish_Pickled";
        public const string CakeName = "OS_Dish_PressedCake";
        public int cakeSlices, cakeDay = -1;        // THE CAKE: slices left of the one that is cut; the day a wedding's was cut
        static readonly string[] tastingSides = { "OS_Garnish_Radish", "OS_Garnish_Citron", "OS_Garnish_Scallion", "OS_CondimentSet" };

        // TASTING PLATE: two different sides, one of each used; false if the bar cannot make one up.
        public const string SnackName = "OS_BarSnacks";
        public int snackDrinks, snackDrinkSilver;       // SNACK AND A DRINK
        public const int SnackPrice = 4;

        // BAR SNACKS: a waiting diner helps themselves. False if there are none in reach.
        public bool BarSnack(Pawn diner)
        {
            if (BanquetOn || !Spawned) return false;
            Thing snacks = InReach(SnackName);
            if (snacks == null) return false;
            UseNote(snacks);
            Thing one = snacks.stackCount > 1 ? snacks.SplitOff(1) : snacks;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            Pay(SnackPrice);
            int drinkPaid = 0; string drinkWord = null;
            try
            {
                // SNACK AND A DRINK
                Thing drink = Sake();
                drinkWord = "sake";
                if (drink == null) { drink = Tea(); drinkWord = "tea"; }
                if (drink != null)
                {
                    drinkPaid = Mathf.Max(1, Mathf.RoundToInt(drink.MarketValue * 2f));
                    UseNote(drink);
                    Thing poured = drink.stackCount > 1 ? drink.SplitOff(1) : drink;
                    if (!poured.Destroyed) poured.Destroy(DestroyMode.Vanish);
                    Pay(drinkPaid);
                    snackDrinks++; snackDrinkSilver += drinkPaid;
                }
            }
            catch (Exception e) { drinkPaid = 0; Log.ErrorOnce("[Open Seas] snack and a drink: " + e, 81223729); }
            if (diner != null && diner.Spawned) MoteMaker.ThrowText(diner.DrawPos, Map, drinkPaid > 0 ? "Bar snacks and " + drinkWord + " +" + (SnackPrice + drinkPaid) : "Bar snacks +" + SnackPrice, new Color(0.95f, 0.9f, 0.7f), 3.5f);
            return true;
        }

        // COURSE PACING
        public const int PaceTicks = 1500;
        public int pacedPlates, rushedPlates;
        // THE TASTING MENU
        public const int TastingMenuPrice = 60;
        public bool tastingMenu;
        public int menusSold;
        public bool TakesMenu(Pawn diner)
        {
            if (!tastingMenu || diner == null || !diner.Spawned || BanquetOn || WeddingNow || !HostAvailable) return false;
            if (Diners.Purse(diner) < Diners.Wealthy && !Critic.Is(diner)) return false;
            if (InReach(Cooking.StockName) == null) return false;
            if (!TastingPlate(diner)) return false;
            menusSold++;
            Pay(TastingMenuPrice);
            MoteMaker.ThrowText(diner.DrawPos + new Vector3(0f, 0f, 0.4f), Map, "Takes the tasting menu, " + TastingMenuPrice + " silver up front", new Color(1f, 0.9f, 0.6f), 4f);
            return true;
        }
        public bool TastingPlate(Pawn diner)
        {
            if (!setCondiments || !HostAvailable || BanquetOn) return false;
            Thing a = null, b = null;
            for (int i = 0; i < tastingSides.Length && b == null; i++)
            {
                Thing t = InReach(tastingSides[i]);
                if (t == null) continue;
                if (a == null) a = t; else b = t;
            }
            if (b == null) return false;
            UseNote(a);
            Thing one = a.stackCount > 1 ? a.SplitOff(1) : a;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            UseNote(b);
            Thing two = b.stackCount > 1 ? b.SplitOff(1) : b;
            if (!two.Destroyed) two.Destroy(DestroyMode.Vanish);
            if (diner != null && diner.Spawned) MoteMaker.ThrowText(diner.DrawPos, Map, "A tasting plate, to be going on with", new Color(0.85f, 1f, 0.8f), 4f);
            return true;
        }
        public int fiveTick = -999999, drinkDay = -1;       // CLOSING DRINK: when the last five-star review was; the opening the last drink was before
        public bool coinMade;                               // GOOD-LUCK COIN: this bar's first coin has been framed
        public int coinSeason = -1;                         // the season (days passed / 15) the coin last brought luck
        public int bowlFeeds, kittens;                      // KITTEN FOR A REGULAR: bowls filled since the last kitten; kittens waiting (two at most)
        public int bowlDay = -1;                            // THE MOUSER: the day (days passed) the cat's bowl was last filled
        public bool MouserOn { get { return Spawned && cat != null && !cat.Dead && cat.Spawned && cat.Map == Map && bowlDay >= 0 && GenDate.DaysPassed - bowlDay <= 1 && BarProgress.CatBowlNear(this); } }
        public bool realJar;                                // REAL COINS IN THE JAR: the tips jar is paid in silver from the takings
        public bool hostPlate;                              // THE HOST'S PLATE: the host eats a plate from the stock before service
        public int hostPlateDay = -1;
        public int herbDay = -1;                            // HERB SHELF: the day the herbs by this bar were last watered
        public bool HerbsFresh { get { return herbDay >= 0 && GenDate.DaysPassed - herbDay <= 1 && BarProgress.HerbShelfNear(this) && BarProgress.HerbShelfWarm(this); } }
        public bool HerbsWatered { get { return herbDay >= 0 && GenDate.DaysPassed - herbDay <= 1; } }

        void WaterHerbs()
        {
            if (!Spawned || !BarProgress.HerbShelfNear(this)) return;
            int today = GenDate.DaysPassed;
            if (herbDay == today || !open || !Hours || !HostAvailable) return;
            bool drooped = herbDay >= 0 && today - herbDay > 1;
            herbDay = today;
            MoteMaker.ThrowText(DrawPos, Map, drooped ? "Herbs watered at last" : "Herbs watered", new Color(0.7f, 1f, 0.7f), 3.5f);
        }

        // GOOD-LUCK COIN: the first silver taken, framed.
        void FirstCoin(Pawn diner)
        {
            if (coinMade || !Spawned) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_LuckCoin");
            if (def == null) return;
            coinMade = true;
            Thing frame = ThingMaker.MakeThing(def);
            CompLuckCoin c = frame.TryGetComp<CompLuckCoin>();
            if (c != null)
            {
                c.bar = Label;
                c.diner = diner == null ? "" : diner.LabelShort;
                c.date = "day " + (GenLocalDate.DayOfYear(Map) + 1) + " of the year " + GenLocalDate.Year(Map);
                c.first = served <= 1;
            }
            Thing boxed = def.Minifiable ? (Thing)MinifyUtility.MakeMinified(frame) : frame;
            GenPlace.TryPlaceThing(boxed, InteractionCell, Map, ThingPlaceMode.Near);
            Messages.Message((served <= 1 ? "The first silver taken at " + Label : "A coin from today's takings at " + Label) + " has been kept back and framed, for luck. Hang it near the bar.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // Once a season a framed coin in sight is worth a point of reputation.
        void CoinLuck()
        {
            int season = GenDate.DaysPassed / 15;
            if (coinSeason == season) return;
            if (coinSeason < 0) { coinSeason = season; return; }
            if (!open || !BarProgress.LuckCoinNear(this)) return;
            coinSeason = season;
            reputation = Mathf.Min(100f, reputation + 1f);
            Messages.Message("Another season, and the framed coin still hangs by " + Label + ": reputation +1.", new LookTargets(this), MessageTypeDefOf.SilentInput, false);
        }

        // THE MOUSER: one trimming in the bowl a day.
        void FeedBowl()
        {
            if (!Spawned || cat == null || cat.Dead || !BarProgress.CatBowlNear(this)) return;
            int today = GenDate.DaysPassed;
            if (bowlDay == today || !open || !Hours || !HostAvailable) return;
            Thing scraps = InReach(Cooking.ScrapsName);
            if (scraps == null) return;
            UseNote(scraps);
            Thing one = scraps.stackCount > 1 ? scraps.SplitOff(1) : scraps;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            bowlDay = today;
            MoteMaker.ThrowText(DrawPos, Map, cat.LabelShort + "'s bowl is filled", new Color(1f, 0.9f, 0.75f), 3.5f);
            if (kittens < 2 && ++bowlFeeds >= 20)
            {
                bowlFeeds = 0; kittens++;
                try { Kitten(); }       // KITTENS ON THE MAP
                catch (Exception e) { Log.ErrorOnce("[Open Seas] kittens on the map: " + e, 81223825); }
                Messages.Message(cat.LabelShort + ", the cat of " + Label + ", has a kitten in a box behind the bar. A regular with a gold card who eats well here will ask for it.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // THE MOUSER: every 250 ticks, a tenth of the spoiling of food in the stock ring is undone.
        public void KeepMice()
        {
            if (!MouserOn) return;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(Position, StockRadius, true))
            {
                if (!c.InBounds(Map)) continue;
                float rate = GenTemperature.RotRateAtTemperature(c.GetTemperature(Map));
                if (rate <= 0f) continue;
                List<Thing> here = c.GetThingList(Map);
                for (int k = 0; k < here.Count; k++)
                {
                    Thing t = here[k];
                    if (t == null || t.def.category != ThingCategory.Item || t.def.ingestible == null) continue;
                    CompRottable rot = t.TryGetComp<CompRottable>();
                    if (rot != null && rot.RotProgress > 0f) rot.RotProgress = Mathf.Max(0f, rot.RotProgress - 250f * rate * 0.1f);
                }
            }
        }

        // HANGOVER BREAKFAST
        public Pawn hangPawn;
        public int hangDay = -1;

        Thing StewInStock()
        {
            List<Thing> stock = Stock();
            for (int i = 0; i < stock.Count; i++) if (Diners.StyleOf(stock[i].def) == Diners.Stew) return stock[i];
            return null;
        }

        bool HasStew() { return StewInStock() != null; }

        void HangoverBreakfast()
        {
            if (hangPawn == null) return;
            int today = GenDate.DaysPassed;
            if (!Spawned || today > hangDay || hangPawn.Dead || hangPawn.Destroyed) { hangPawn = null; return; }
            if (today < hangDay || GenLocalDate.HourOfDay(Map) < 6) return;
            Pawn p = hangPawn;
            if (!p.Spawned || p.Map != Map || !p.Awake() || p.Downed || p.Drafted || p.InMentalState) return;
            Thing stew = StewInStock();
            if (stew == null) return;
            string what = stew.LabelNoCount;
            float nutrition = stew.def.GetStatValueAbstract(StatDefOf.Nutrition);
            UseNote(stew);
            Thing eaten = stew.stackCount > 1 ? stew.SplitOff(1) : stew;
            if (!eaten.Destroyed) eaten.Destroy(DestroyMode.Vanish);
            hangPawn = null;
            if (p.needs != null)
            {
                if (p.needs.rest != null) p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + 0.25f);
                if (p.needs.food != null) p.needs.food.CurLevel += nutrition;
                ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_HangoverStew");
                if (th != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
            }
            MoteMaker.ThrowText(p.DrawPos, Map, "Stew. Thank the sea", new Color(1f, 0.95f, 0.7f), 3.5f);
            Messages.Message(p.LabelShort + " had " + what + " from the stock of " + Label + " the morning after the lock-in, and is themselves again.", new LookTargets(p), MessageTypeDefOf.SilentInput, false);
        }

        void HostPlate()
        {
            if (!hostPlate || !Spawned || host == null) return;
            int today = GenDate.DaysPassed;
            if (hostPlateDay == today || !open || !Hours || !HostAvailable) return;
            if (HostFed) { hostPlateDay = today; return; }
            List<Thing> stock = Stock();
            Thing plate = null;
            int worst = 99;
            for (int i = 0; i < stock.Count; i++)
            {
                QualityCategory q;
                int rank = stock[i].TryGetQuality(out q) ? (int)q : 2;
                if (rank < worst) { worst = rank; plate = stock[i]; }
            }
            if (plate == null) return;                      // nothing to eat yet: try again later in the day
            hostPlateDay = today;
            verdictDish = plate.def; verdictDay = today; verdictUsed = false;       // THE HOST'S VERDICT
            string what = plate.LabelNoCount;
            UseNote(plate);
            Thing eaten = plate.stackCount > 1 ? plate.SplitOff(1) : plate;
            if (!eaten.Destroyed) eaten.Destroy(DestroyMode.Vanish);
            HediffDef fed = DefDatabase<HediffDef>.GetNamedSilentFail("OS_FedByTheHouse");
            if (fed != null && host.health != null) host.health.AddHediff(fed);
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_HostPlate");
            if (th != null && host.needs != null && host.needs.mood != null)
            {
                Thought_Memory m = (Thought_Memory)ThoughtMaker.MakeThought(th);
                m.SetForcedStage(worst >= (int)QualityCategory.Masterwork ? 2 : worst >= (int)QualityCategory.Good ? 1 : 0);
                host.needs.mood.thoughts.memories.TryGainMemory(m);
            }
            MoteMaker.ThrowText(DrawPos, Map, host.LabelShort + " eats before service", new Color(1f, 0.95f, 0.7f), 3.5f);
            Messages.Message(host.LabelShort + " has eaten a plate from the stock of " + Label + " before service (" + what + "), and is fed by the house.", new LookTargets(this), MessageTypeDefOf.SilentInput, false);
        }

        void FeedTanks()
        {
            if (!Spawned || !BarProgress.TankNear(this)) return;
            int today = GenDate.DaysPassed;
            if (tankFedDay < 0) { tankFedDay = today; return; }
            if (tankFedDay == today || !open || !Hours || !HostAvailable) return;
            if (feedHour >= 0 && GenLocalDate.HourOfDay(Map) < feedHour) return;
            Thing scraps = InReach(Cooking.ScrapsName);
            if (scraps == null || scraps.stackCount < FeedScraps) return;
            bool was = TankStarved;
            Thing fed = scraps.stackCount > FeedScraps ? scraps.SplitOff(FeedScraps) : scraps;
            if (!fed.Destroyed) fed.Destroy(DestroyMode.Vanish);
            feedRush = Find.TickManager.TicksGame + RushTicks;
            fedRun = tankFedDay == today - 1 ? fedRun + 1 : 1;
            tankFedDay = today;
            if (fedRun >= 7)
            {
                fedRun = 0;
                try { Fatten(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] fattening the tank's fish: " + e, 81223653); }
            }
            MoteMaker.ThrowText(DrawPos, Map, "Feeding time", new Color(0.75f, 0.95f, 1f), 3.5f);
            try { FeedingShow(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the feeding show: " + e, 81223652); }
            if (was) Messages.Message("The tank by " + Label + " has been fed at last, and the fish in it are lively again.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // FAT FISH: a week of feeding puts a grade on every fish in the tanks by the bar, once.
        void Fatten()
        {
            int n = 0;
            List<ThingDef> tds = BarProgress.TankDefs();
            for (int d = 0; d < tds.Count; d++)
            {
                List<Thing> tanks = Map.listerThings.ThingsOfDef(tds[d]);
                for (int i = 0; i < tanks.Count; i++)
                {
                    Thing tank = tanks[i];
                    if (tank == null || !tank.Spawned || !tank.Position.InHorDistOf(Position, BarProgress.DecorRadius)) continue;
                    foreach (IntVec3 c in tank.OccupiedRect())
                    {
                        List<Thing> here = c.GetThingList(Map);
                        for (int k = 0; k < here.Count; k++)
                        {
                            Thing t = here[k];
                            CompFishGrade g = t == null ? null : t.TryGetComp<CompFishGrade>();
                            if (g == null || g.fattened || g.grade >= FishGrade.Legendary) continue;
                            g.grade = FishGrade.Clamp(g.grade) + 1;
                            g.look = FishGrade.RollLook(g.grade);
                            g.fattened = true;
                            n += t.stackCount;
                        }
                    }
                }
            }
            if (n > 0) Messages.Message("A week of feeding has fattened the fish in the tank by " + Label + ": " + n + " of them are a grade finer for it.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // FEEDING AS A SHOW: those seated watch, and a visiting child throws the food in.
        void FeedingShow()
        {
            showSaw.Clear();
            if (feedHour < 0) return;
            ThoughtDef watched = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_WatchedFeeding");
            ThoughtDef threw = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_ThrewTheFood");
            Pawn child = null;
            int n = 0;
            for (int i = 0; i < seats.Count; i++)
            {
                Pawn p = seats[i];
                if (p == null || !p.Spawned || p.Dead) continue;
                n++;
                showSaw.Add(p.thingIDNumber);
                if (child == null && p.Faction != Faction.OfPlayer && p.DevelopmentalStage == DevelopmentalStage.Child) child = p;
            }
            if (n == 0) return;
            for (int i = 0; i < seats.Count; i++)
            {
                Pawn p = seats[i];
                if (p == null || !p.Spawned || p.Dead || p.needs == null || p.needs.mood == null) continue;
                ThoughtDef t = p == child && threw != null ? threw : watched;
                if (t != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
            }
            if (child != null) MoteMaker.ThrowText(child.DrawPos, Map, child.LabelShort + " throws the food in", new Color(0.75f, 0.95f, 1f), 3.5f);
            Messages.Message("Feeding time at " + Label + ": " + n + (n == 1 ? " diner watches" : " diners watch") + " the fish come up" + (child != null ? ", and " + child.LabelShort + " is let to throw the food in." : "."), new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        public bool cookPointed = true;                     // a pointed-at fish with no dish of it is ordered from the kitchen
        List<int> pointOrdered = new List<int>();           // diners whose pointed-at fish has been ordered already (not saved)

        void PointOrders()
        {
            if (!cookPointed || !Spawned || !open || BanquetOn) return;
            if (pointOrdered.Count > 40) pointOrdered.RemoveRange(0, 20);
            for (int i = 0; i < seats.Count; i++)
            {
                Pawn p = seats[i];
                if (p == null || !p.Spawned || p.jobs == null || pointOrdered.Contains(p.thingIDNumber)) continue;
                JobDriver_DineAtBar d = p.jobs.curDriver as JobDriver_DineAtBar;
                if (d == null || !d.Unserved) continue;
                ThingDef fish = PointedAt(p);
                if (fish == null || DishOf(fish) != null) continue;
                pointOrdered.Add(p.thingIDNumber);
                int taste = Diners.Taste(p);
                Building_WorkTable table;
                RecipeDef recipe = RecipeFor(taste == Diners.Any ? Diners.Raw : taste, out table);
                if (recipe == null || table == null) recipe = RecipeFor(Diners.Raw, out table);
                if (recipe == null || table == null || table.billStack == null) continue;
                Bill_Production bill = recipe.MakeNewBill() as Bill_Production;
                if (bill == null) continue;
                bill.repeatMode = BillRepeatModeDefOf.RepeatCount;
                bill.repeatCount = 1;
                List<ThingDef> allFish = FishTiers.AllFish;
                for (int k = 0; k < allFish.Count; k++)
                    if (allFish[k] != null && allFish[k] != fish) bill.ingredientFilter.SetAllow(allFish[k], false);
                bill.ingredientFilter.SetAllow(fish, true);
                table.billStack.AddBill(bill);
                pointBills.Add(bill);
                int at = table.billStack.IndexOf(bill);
                if (at > 0) table.billStack.Reorder(bill, -at);
                MoteMaker.ThrowText(p.DrawPos, Map, "Ordered: the " + fish.label, new Color(0.8f, 0.95f, 1f), 3.5f);
                Messages.Message(p.LabelShort + " pointed at the " + fish.label + " at " + Label + " and there is no dish of it: one " + recipe.ProducedThingDef.label + " of it has been ordered at the " + table.LabelShort + ".", new LookTargets(table), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        public int fansNightDay = -1, fansNightTick = -1;   // followers' night: the day it is held, and when the last one was called
        public bool fansNightMade;                          // one of them has been made a regular tonight
        public const int FansNeeded = 10, FansEvery = 15 * 60000;
        public bool FansNight { get { return fansNightDay >= 0 && fansNightDay == GenDate.DaysPassed; } }
        static Texture2D fansIcon;
        public int crowdDay = -1;                           // poaching the crowd: the day this bar last won a follower by its prices
        public string lostLine, wonLine;                    // the last follower lost to, or won from, another bar, for the ledger

        void PoachCrowd()
        {
            if (!Spawned || !open || !Hours || BanquetOn) return;
            int day = GenDate.DaysPassed;
            if (crowdDay == day) return;
            List<Building_SushiBar> all = BarMap.Of(Map).bars;
            for (int i = 0; i < all.Count; i++)
            {
                Building_SushiBar o = all[i];
                if (o == null || o == this || !o.Spawned || o.following == null || o.following.Count == 0) continue;
                if (o == Sister) continue;          // SISTER BARS
                if (PriceNow > o.PriceNow * 0.8f + 0.0001f) continue;
                Pawn won = o.following[o.following.Count - 1];
                o.following.RemoveAt(o.following.Count - 1);
                crowdDay = day;
                if (won == null) return;
                if (following == null) following = new List<Pawn>();
                if (!following.Contains(won)) following.Add(won);
                string cheaper = Mathf.RoundToInt((1f - PriceNow / Mathf.Max(0.01f, o.PriceNow)) * 100f) + "% cheaper";
                o.lostLine = "Day " + (day + 1) + ": " + won.LabelShort + " left its following for " + Label + ", where a plate is " + cheaper + ".";
                wonLine = "Day " + (day + 1) + ": " + won.LabelShort + " came over from " + o.Label + "'s following, for prices " + cheaper + ".";
                Messages.Message(won.LabelShort + " has left the following of " + o.Label + " for " + Label + ", where a plate is " + cheaper + ". It will go on, one a day, while the prices stand a fifth apart.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
        }
        public bool showName = true;            // the name is drawn over the bar on the map
        public bool takeBookings = true;
        public int bookings, bookedDay = -1;
        public int confirmDay = -1;                 // CONFIRMED BOOKINGS: the day word was last sent (day of year)
        public bool confirmed;                      // today's booking is confirmed
        public bool heldLate;                       // WALK-IN LIST: the party the seat is held for is only late
        public int gaveUntil;                       // the held seat was given away; the hour is up then
        public int heldUntil;                       // a seat is held empty until then for a party that will not come
        public bool takeDeposit;                    // bookings pay a deposit, kept if they do not turn up
        public List<int> shiftIds = new List<int>();        // the host's day off: who has served here lately,
        public List<int> shiftRuns = new List<int>();       // how many days running each has,
        public List<int> shiftDays = new List<int>();       // and the last day each did
        public const int SmileDays = 5;                     // more days running than this and the smile wears thin
        public string bookName;                     // whose booking it is, and what they asked for (0: nothing)
        public int bookWish;
        public string tableName;                    // THE SAME TABLE: the party that will come back, what they ask for,
        public int tableWish, tableEvenings, tableDue = -1;     // how many evenings it was met, and the day (days passed) they come again
        public List<string> households = new List<string>();    // names that count as regular households
        public const int WishDay = 6;
        static readonly string[] bookNames = { "Okuda", "Vance", "Maro", "Sellick", "Itsuki", "Corbray", "Teng", "Halloran", "Mizuno", "Arkwright", "Sato", "Delacroix", "Brandt", "Oyelaran", "Kessler", "Nakamura" };

        public static string WishLabel(int wish) { return wish == WishDay ? "the fish of the day" : Diners.TasteLabel(wish); }
        public bool bookingsCalled;
        public const int KnowsAfter = 3;
        public const float CatRange = 12f;
        public bool catWelcome = true;
        public Pawn cat;
        public int catDay = -1, nextCat;
        public int nextInspection, cleanBills;
        public int mopAt;                           // MOP AND BUCKET: the tick of the next pass with the mop
        public bool inspectorDue;                   // THE INSPECTOR EATS: a clean bill, and they have not eaten yet
        public int inspectorPlates;                 // lines the inspector has written on the certificate
        public bool inspectionWarned, cleanNow;
        public int cleanRun;                        // clean bills in a row (the certificate on the wall)
        public bool certGiven;                      // the inspector has left the framed certificate
        float nextMurmur, nextShamisen;         // real time, not saved
        public int lastOrdersDay = -1;
        // WHO SERVED YOU: the one who stands in, the regulars they have served, and how often
        public Pawn standIn;
        public List<Pawn> standServed = new List<Pawn>();
        public List<int> standTimes = new List<int>();
        void StandTidy()
        {
            if (standServed == null) standServed = new List<Pawn>();
            if (standTimes == null) standTimes = new List<int>();
            if (standIn != host) { standIn = host; standServed.Clear(); standTimes.Clear(); }      // called only while covering: the host field is the stand-in
            while (standTimes.Count < standServed.Count) standTimes.Add(0);
            while (standTimes.Count > standServed.Count) standTimes.RemoveAt(standTimes.Count - 1);
            for (int i = standServed.Count - 1; i >= 0; i--)
                if (standServed[i] == null || !Regulars.Is(standServed[i])) { standServed.RemoveAt(i); standTimes.RemoveAt(i); }
        }
        public Pawn patterHost;                             // whose memory the two lists below are
        public List<Pawn> hostServed = new List<Pawn>();    // regulars this host has served
        public List<int> hostTimes = new List<int>();       // and how often
        public Pawn apprentice;             // the second pair of hands
        public bool lateShift;              // stay open from 22h to 2h, with the apprentice as host
        public bool lateOn;                 // the late shift has begun and the two have changed places for it
        public bool twoHosts;               // TWO HOSTS: the apprentice serves beside the host at a long bar
        // PATRON'S GIFT: what the patron sends after this evening, in words for the letter ("" if nothing).
        string PatronGift()
        {
            if (patronEvenings == 3)
            {
                ThingDef screenDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PaintedScreen");
                if (screenDef == null) return "";
                Thing screen = ThingMaker.MakeThing(screenDef);
                screen.SetFactionDirect(Faction.OfPlayer);
                Thing boxed = screen.def.Minifiable ? (Thing)screen.MakeMinified() : screen;
                if (!GenPlace.TryPlaceThing(boxed, InteractionCell, Map, ThingPlaceMode.Near)) return "";
                return " With the fee came a present: a painted screen, boxed, left by the bar. It is for the room, wherever it looks best.";
            }
            if (patronEvenings == 6)
            {
                Thing gold = ThingMaker.MakeThing(ThingDefOf.Gold);
                gold.stackCount = 60;
                if (!GenPlace.TryPlaceThing(gold, InteractionCell, Map, ThingPlaceMode.Near)) return "";
                return " With the fee came sixty pieces of gold and a note: \"Towards a longer bar. I dislike being told there is no room.\"";
            }
            return "";
        }

        public int nextMaster = -1;         // MASTER'S VISIT: when the teacher next comes by

        void MasterVisit(int now)
        {
            if (masterSitting) { MasterLate(now); return; }      // THE MASTER WALKS IN
            if (teacher == null || teacher == host) return;
            if (nextMaster < 0) { nextMaster = now + Rand.Range(10 * Day, 15 * Day); return; }
            if (now < nextMaster || !open || !Hours || !HostAtPost || BanquetOn) return;
            if (teacher.Dead || teacher.Faction != Faction.OfPlayer) return;
            if (!teacher.Spawned || teacher.Map != Map || teacher.Downed || teacher.InMentalState || !teacher.Awake()) { nextMaster = now + Day / 4; return; }
            List<Thing> stock = Stock();
            Thing best = null; int bestQ = -1;
            for (int i = 0; i < stock.Count; i++)
            {
                CompDish cd = stock[i].TryGetComp<CompDish>();
                int q = cd == null ? 2 : (int)cd.Quality;
                if (q > bestQ) { bestQ = q; best = stock[i]; }
            }
            if (best == null) { nextMaster = now + Day; return; }
            nextMaster = now + Rand.Range(14 * Day, 17 * Day);
            string dish = best.LabelNoCount;
            UseNote(best);
            Thing plate = best.stackCount > 1 ? best.SplitOff(1) : best;
            if (!plate.Destroyed) plate.Destroy(DestroyMode.Vanish);
            // THE MASTER WALKS IN: they come and sit; the judging waits until they stand up
            masterDish = dish; masterQ = bestQ;
            try
            {
                if (MasterSend(now)) return;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the master walks in: " + e, 81223692); }
            MasterJudge();
        }

        // PUPIL RETURNS THE VISIT
        public int returnDue = -1, returnUntil = -1;
        void ReturnVisit(int now)
        {
            if (returnDue < 0 && returnUntil < 0) return;
            if (host == null || teacher == null || host == teacher || host.Dead || teacher.Dead) { returnDue = -1; returnUntil = -1; return; }
            Building_SushiBar first = TaughtBy(this, AllBars());
            if (first == null || !first.Spawned || first.Map != Map) { if (returnUntil >= 0 && now > returnUntil) { returnDue = -1; returnUntil = -1; } return; }
            if (returnUntil < 0)
            {
                if (now < returnDue) return;
                returnDue = -1; returnUntil = now + 5 * Day;
                Find.LetterStack.ReceiveLetter("The pupil is asked back",
                    "A season has gone by since " + teacher.LabelShort + " sat at " + Label + " and was pleased. Now " + host.LabelShort + " is asked to return the visit: to cook one plate and bring it to " + first.Label + "."
                    + "\n\nIn the next five days, put a dish that " + host.LabelShort + " cooked themselves within " + first.Label + "'s stock ring. The first such dish found is the plate, so send the best. A masterwork or better will be remembered by both of them.",
                    LetterDefOf.NeutralEvent, new LookTargets(first));
                return;
            }
            if (now > returnUntil) { returnUntil = -1; return; }
            List<Thing> stock = first.Stock();
            string who = host.LabelShort;
            for (int i = 0; i < stock.Count; i++)
            {
                CompDish cd = stock[i].TryGetComp<CompDish>();
                if (cd == null || (cd.madeBy != who && cd.cook != who)) continue;
                int q = (int)cd.Quality;
                string dish = stock[i].LabelNoCount;
                Thing plate = stock[i].stackCount > 1 ? stock[i].SplitOff(1) : stock[i];
                if (!plate.Destroyed) plate.Destroy(DestroyMode.Vanish);
                returnUntil = -1;
                if (q >= (int)QualityCategory.Masterwork)
                {
                    ThoughtDef proud = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PupilReturned");
                    if (proud != null)
                    {
                        if (host.needs != null && host.needs.mood != null) host.needs.mood.thoughts.memories.TryGainMemory(proud, teacher);
                        if (teacher.needs != null && teacher.needs.mood != null) teacher.needs.mood.thoughts.memories.TryGainMemory(proud, host);
                    }
                    reputation = Mathf.Min(100f, reputation + 2f); first.reputation = Mathf.Min(100f, first.reputation + 2f);
                    Find.LetterStack.ReceiveLetter("The visit returned", who + " brought the " + dish + " to " + first.Label + " and set it in front of " + teacher.LabelShort + ", who ate it slowly and then put the chopsticks down and bowed. Neither of them will forget it soon. Both bars are spoken of.", LetterDefOf.PositiveEvent, new LookTargets(first));
                }
                else if (q >= (int)QualityCategory.Excellent)
                {
                    reputation = Mathf.Min(100f, reputation + 1f);
                    Messages.Message(who + " returned the master's visit with the " + dish + " at " + first.Label + ". " + teacher.LabelShort + " thanked them for it.", new LookTargets(first), MessageTypeDefOf.PositiveEvent, false);
                }
                else Messages.Message(who + " returned the master's visit with the " + dish + " at " + first.Label + ". " + teacher.LabelShort + " ate it and said nothing.", new LookTargets(first), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
        }

        public bool masterSitting;
        public string masterDish;
        public int masterQ, masterSince;
        bool MasterSend(int now)
        {
            JobDef sit = DefDatabase<JobDef>.GetNamedSilentFail("OS_MasterSits");
            if (sit == null || teacher.Drafted || teacher.jobs == null) return false;
            IntVec3 seat = IntVec3.Invalid;
            for (int i = 0; i < SeatCount && i < seats.Count; i++)
                if (seats[i] == null) { IntVec3 c = SeatCell(i); if (c.IsValid && c.InBounds(Map) && c.Standable(Map)) { seat = c; break; } }
            if (!seat.IsValid)
                foreach (IntVec3 c in GenRadial.RadialCellsAround(InteractionCell, 2.9f, false))
                    if (c.InBounds(Map) && c.Standable(Map) && c.GetFirstPawn(Map) == null) { seat = c; break; }
            if (!seat.IsValid || !teacher.CanReach(seat, PathEndMode.OnCell, Danger.Some)) return false;
            Job job = JobMaker.MakeJob(sit, this, seat);
            if (!teacher.jobs.TryTakeOrderedJob(job, JobTag.Misc)) return false;
            masterSitting = true; masterSince = now;
            Messages.Message(teacher.LabelShort + " is walking over to " + Label + " to sit down and be served. It is the master's visit.", new LookTargets(teacher), MessageTypeDefOf.NeutralEvent, false);
            return true;
        }
        // called by the job when the master stands up
        public void MasterSat(Pawn who)
        {
            if (!masterSitting || who != teacher) return;
            if (who.needs != null && who.needs.food != null) who.needs.food.CurLevel = Mathf.Min(who.needs.food.MaxLevel, who.needs.food.CurLevel + 0.5f);
            MasterJudge();
        }
        // the visit was begun but the master never finished sitting: judge it anyway
        void MasterLate(int now)
        {
            if (!masterSitting) return;
            if (teacher == null || teacher.Dead) { masterSitting = false; return; }
            if (now - masterSince > 7500) MasterJudge();
        }
        void MasterJudge()
        {
            masterSitting = false;
            string dish = masterDish ?? "plate";
            int bestQ = masterQ;
            float stars = Mathf.Clamp(3f + 0.5f * (bestQ - 2), 1f, 5f);
            if (teacher == null) return;
            if (teacher.Spawned && teacher.Map == Map) MoteMaker.ThrowText(teacher.DrawPos, Map, stars >= 4f ? "The master nods" : "The master says nothing", new Color(1f, 0.93f, 0.7f), 5f);
            string name = host == null ? "the host" : host.LabelShort;
            if (stars >= 4f)
            {
                returnDue = Find.TickManager.TicksGame + 15 * Day; returnUntil = -1;       // PUPIL RETURNS THE VISIT
                reputation = Mathf.Min(100f, reputation + 3f);
                foreach (Building_SushiBar other in Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                    if (other != null && other != this && (other.host == teacher || (!teacherHouse.NullOrEmpty() && other.barName == teacherHouse))) other.reputation = Mathf.Min(100f, other.reputation + 2f);
                Find.LetterStack.ReceiveLetter("The master's visit", teacher.LabelShort + " sat down at " + Label + " without a word, was given the " + dish + ", ate all of it, and gave it " + stars.ToString("0.#") + " stars.\n\n\"" + name + " no longer needs me,\" they said, loud enough for the room. Both houses are thought the better of for it.", LetterDefOf.PositiveEvent, new LookTargets(this));
            }
            else
            {
                reputation = Mathf.Max(0f, reputation - 1f);
                Find.LetterStack.ReceiveLetter("The master's visit", teacher.LabelShort + " sat down at " + Label + " without a word, was given the " + dish + ", and gave it " + stars.ToString("0.#") + " stars.\n\n\"" + (bestQ <= 1 ? "The knife was dull and so was the cook." : "The rice was right. The fish deserved better hands.") + "\" The room heard it. They will be back in a season; have a finer plate ready (excellent or better earns four stars).", LetterDefOf.NeutralEvent, new LookTargets(this));
            }
        }

        public Pawn teacher;                // LINEAGE: who taught this bar's first host
        public string teacherHouse;         // and at which bar, if it had a name
        public int lineageLeft;             // plates still served on the teacher's name

        // FAMILY TREE
        static List<Building_SushiBar> AllBars()
        {
            var all = new List<Building_SushiBar>();
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
                foreach (Building_SushiBar b in maps[m].listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                    if (b != null && b.Spawned) all.Add(b);
            return all;
        }
        static Building_SushiBar TaughtBy(Building_SushiBar b, List<Building_SushiBar> all)
        {
            if (b == null || (b.teacher == null && b.teacherHouse.NullOrEmpty())) return null;
            if (!b.teacherHouse.NullOrEmpty())
                for (int i = 0; i < all.Count; i++) if (all[i] != b && all[i].barName == b.teacherHouse) return all[i];
            if (b.teacher != null)
                for (int i = 0; i < all.Count; i++) if (all[i] != b && (all[i].host == b.teacher || all[i].apprentice == b.teacher)) return all[i];
            return null;
        }
        static int TreeUnder(Building_SushiBar at, Building_SushiBar me, List<Building_SushiBar> all, int depth, List<string> lines)
        {
            if (depth > 8) return depth;
            string pad = "";
            for (int i = 0; i < depth; i++) pad += "      ";
            lines.Add(pad + (depth > 0 ? "> " : "") + at.Label + ", reputation " + at.reputation.ToString("0") + (at.host == null ? "" : ", kept by " + at.host.LabelShort) + (at == me ? "  (this bar)" : ""));
            int deepest = depth;
            for (int i = 0; i < all.Count; i++)
                if (all[i] != at && TaughtBy(all[i], all) == at) deepest = Mathf.Max(deepest, TreeUnder(all[i], me, all, depth + 1, lines));
            return deepest;
        }
        // The lines of this bar's family tree, or null if it has neither teacher's bar nor pupil's.
        public List<string> FamilyTree()
        {
            List<Building_SushiBar> all = AllBars();
            Building_SushiBar root = this;
            for (int guard = 0; guard < 8; guard++)
            {
                Building_SushiBar up = TaughtBy(root, all);
                if (up == null || up == this) break;
                root = up;
            }
            var lines = new List<string>();
            int deepest = TreeUnder(root, this, all, 0, lines);
            if (lines.Count < 2) return null;
            if (deepest >= 2)
            {
                BarWorld w = BarWorld.Get;
                if (w != null)
                {
                    if (w.threeHouses == null) w.threeHouses = new List<string>();
                    string first = root.Label;
                    bool known = false;
                    for (int i = 0; i < w.threeHouses.Count; i++) if (w.threeHouses[i].StartsWith(first + ",")) known = true;
                    if (!known)
                    {
                        w.threeHouses.Add(first + ", a house of three generations: its pupil's pupil keeps a bar");
                        Messages.Message(first + " is a house of three generations now: a pupil of its pupil keeps a bar of their own. It is written on the fame scroll.", new LookTargets(root), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
            }
            return lines;
        }

        public string LineageLine()
        {
            if (teacher == null && teacherHouse.NullOrEmpty()) return null;
            string who = teacher == null ? "" : teacher.LabelShort;
            return "Of the house of " + (teacherHouse.NullOrEmpty() ? who : teacherHouse + (who.Length > 0 ? " (" + who + ")" : "")) + ".";
        }

        public Pawn rusher;                 // COOKED IN FRONT OF YOU: who last left to rush an order
        public int rushedAt = -99999;       // and when
        public bool secondHands;            // SECOND PAIR OF HANDS: the covering began because the host went to rush an order
        public bool regularsCorner;         // THE REGULARS' CORNER: the first seat is kept for regulars
        public bool CornerOn { get { return regularsCorner && SeatCount >= 3 && !BanquetOn && !WeddingNow; } }
        public int rota;                    // THE SWAP ROTA: bit d set means day d of the five-day week is the apprentice's
        public bool covering;               // the apprentice is standing in: host and apprentice have changed places
        public List<Pawn> queue = new List<Pawn>();         // waiting for a seat, first come first
        public List<int> queued = new List<int>();          // when each joined
        public int queueDay = -1;
        public const int QueueMost = 4, QueueFor = 2500;
        List<int> greeted = new List<int>();                // ids of regulars met at the door, until their plate (not saved)
        List<int> greetSaw = new List<int>();               // ids of those who watched it from the queue (not saved)
        public bool tickets;                                // NUMBERED TICKETS: those past second in the line may wander
        List<int> ticketCalled = new List<int>();           // ids of those whose number has been called (not saved)
        List<int> queueSnack = new List<int>();             // SNACK BOWL ON THE COUNTER: ids of queuers who have had a portion (not saved)
        public int bowlOffers;
        List<int> queueTea = new List<int>();               // ids of those in the queue who have had their cup (not saved)
        int benchCups;                                      // cups poured at the bench since the last pot was used up

        public override string Label { get { return barName.NullOrEmpty() ? base.Label : barName; } }
        // the banquet: 0 none, 1 asked for, 2 booked, 3 going on
        public int banquetStage, banquetUntil, banquetAt, banquetPer, banquetPay, banquetPlates, nextBanquet;
        public int weddingStage, weddingDay = -1, weddingGuests, weddingServed, nextWedding = -1;   // stage 1: booked; 2: tonight
        public float weddingStars;
        public int stallAt, stallSold, stallSilver; // FESTIVAL STALL: next sale's tick; plates and silver this festival
        public bool whiteWorks;                     // FIREWORKS FOR A WEDDING: the bursts still to go up are white and gold
        public bool weddingCake;                    // the centrepiece has been served
        public string patronName;                   // the magnate who has become this bar's patron
        public Pawn patronPawn;                     // THE PATRON SITS: which of tonight's party is the patron
        public bool hadPatronSeat, chairSlight;     // EMPTY CHAIR
        // A WORD AT THE DOOR
        public Faction wordFaction;
        public string wordFrom;
        public int wordDue = -1, wordsKept;
        void WordAtDoor(int now)
        {
            if (wordFaction == null || wordDue < 0 || !Spawned) return;
            int day = GenDate.DaysPassed;
            if (day < wordDue) return;
            if (day > wordDue || wordFaction.defeated || wordFaction.HostileTo(Faction.OfPlayer)) { wordFaction = null; wordDue = -1; return; }
            int h = GenLocalDate.HourOfDay(Map);
            if (h < openHour + 1) return;
            if (h >= closeHour - 2 || !open || BanquetOn || WeddingNow) { wordFaction = null; wordDue = -1; return; }
            Faction f = wordFaction; string who = wordFrom;
            wordFaction = null; wordDue = -1;
            if (Invite(f))
            {
                wordsKept++;
                Messages.Message("A party of " + f.Name + " has come to " + Label + " on the word of " + (who.NullOrEmpty() ? "a regular" : who) + ", who was seen to the door here and spoke of it at home.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
        }
        // THE REAL WALK
        public int walksOut;
        IntVec3 DoorCell()
        {
            IntVec3 from = InteractionCell;
            IntVec3 best = IntVec3.Invalid; float bestDist = 12.1f * 12.1f;
            Room room = from.GetRoom(Map);
            if (room != null && !room.PsychologicallyOutdoors)
            {
                List<Thing> all = Map.listerThings.ThingsInGroup(ThingRequestGroup.BuildingArtificial);
                for (int i = 0; i < all.Count; i++)
                {
                    Building_Door door = all[i] as Building_Door;
                    if (door == null || !door.Spawned) continue;
                    float d = door.Position.DistanceToSquared(from);
                    if (d >= bestDist) continue;
                    bool ofRoom = false;
                    for (int k = 0; k < 4 && !ofRoom; k++)
                    {
                        IntVec3 side = door.Position + GenAdj.CardinalDirections[k];
                        if (side.InBounds(Map) && side.GetRoom(Map) == room) { ofRoom = true; best = side; }
                    }
                    if (ofRoom) bestDist = d; 
                }
                if (best.IsValid) return best;
            }
            foreach (IntVec3 c in GenRadial.RadialCellsAround(from, 6.5f, false))
            {
                if (!c.InBounds(Map) || !c.Standable(Map) || c.DistanceToSquared(from) < 25) continue;
                if (c.GetFirstPawn(Map) != null) continue;
                return c;
            }
            return IntVec3.Invalid;
        }
        bool WalkOut(Pawn diner)
        {
            JobDef def = DefDatabase<JobDef>.GetNamedSilentFail("OS_SeeOut");
            if (def == null || host == null || !host.Spawned || host.Drafted || host.Downed || host.jobs == null || host.Faction != Faction.OfPlayer) return false;
            if (host.jobs.curDriver is JobDriver_SeeOut) return false;
            IntVec3 door = DoorCell();
            if (!door.IsValid || !host.CanReach(door, PathEndMode.OnCell, Danger.None)) return false;
            Job job = JobMaker.MakeJob(def, this, door, InteractionCell);
            if (!host.jobs.TryTakeOrderedJob(job, JobTag.Misc)) return false;
            walksOut++;
            return true;
        }
        // NAME ON THE CORNER
        public List<Pawn> cornerWho = new List<Pawn>();
        public List<int> cornerPlates = new List<int>();
        public Pawn cornerTag;
        public int tagDay = -1, tagVisits;
        public const int TagAfter = 10;
        void CornerTidy()
        {
            if (cornerWho == null) cornerWho = new List<Pawn>();
            if (cornerPlates == null) cornerPlates = new List<int>();
            while (cornerPlates.Count < cornerWho.Count) cornerPlates.Add(0);
            while (cornerPlates.Count > cornerWho.Count) cornerPlates.RemoveAt(cornerPlates.Count - 1);
            for (int i = cornerWho.Count - 1; i >= 0; i--)
                if (cornerWho[i] == null || cornerWho[i].Dead || !Regulars.Is(cornerWho[i])) { cornerWho.RemoveAt(i); cornerPlates.RemoveAt(i); }
            if (cornerTag != null && (cornerTag.Dead || !Regulars.Is(cornerTag))) cornerTag = null;
        }
        // a plate eaten in the corner; true if this diner is the one whose name is on it
        bool CornerPlate(Pawn diner)
        {
            if (diner == null || !Regulars.Is(diner)) return false;
            CornerTidy();
            int at = cornerWho.IndexOf(diner);
            if (at < 0) { cornerWho.Add(diner); cornerPlates.Add(0); at = cornerWho.Count - 1; }
            cornerPlates[at]++;
            if (cornerTag == null && cornerPlates[at] >= TagAfter)
            {
                cornerTag = diner;
                Messages.Message(diner.LabelShort + " has had " + TagAfter + " plates in the regulars' corner at " + Label + ". Their name has been put on a brass tag there: it is " + diner.LabelShort + "'s corner now.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            return cornerTag == diner;
        }
        void CornerTagVisit()
        {
            if (cornerTag == null || !Spawned || !open) return;
            int day = GenLocalDate.DayOfYear(Map), h = GenLocalDate.HourOfDay(Map);
            if (tagDay == day || h < openHour + 1 || h >= closeHour - 2 || !CornerOn) return;
            tagDay = day;
            CornerTidy();
            if (cornerTag == null || cornerTag.Spawned || !Find.WorldPawns.Contains(cornerTag) || !Rand.Chance(1f / 6f)) return;
            if (BarMap.Of(Map).GuestCount() == 0) return;
            if (Regulars.Bring(this, cornerTag))
            {
                tagVisits++;
                Messages.Message(cornerTag.LabelShort + ", whose name is on the corner at " + Label + ", has come to sit in it.", new LookTargets(cornerTag), MessageTypeDefOf.PositiveEvent, false);
            }
        }
        // CORNER CUSHION
        public int cushionSeconds;
        // ROTA ON THE DOOR
        public Pawn favGuest;
        public int favDay = -1, favCame;
        public bool favCalled;
        // Does this regular favour whoever is serving now?
        public bool Favours(Pawn r)
        {
            if (r == null || host == null || hostServed == null || standServed == null) return false;
            int a = hostServed.IndexOf(r), b = standServed.IndexOf(r);
            int byHost = a >= 0 && a < hostTimes.Count ? hostTimes[a] : 0;
            int bySecond = b >= 0 && b < standTimes.Count ? standTimes[b] : 0;
            int mine = covering ? bySecond : byHost, theirs = covering ? byHost : bySecond;
            return mine >= KnowsAfter && mine > theirs;
        }
        void RotaDoor()
        {
            if (!Spawned) return;
            int day = GenLocalDate.DayOfYear(Map), h = GenLocalDate.HourOfDay(Map);
            if (favGuest != null)
            {
                if (favDay != day || h >= closeHour - 1 || favGuest.Dead || favGuest.Spawned || !open) { favGuest = null; return; }
                if (BarMap.Of(Map).GuestCount() == 0)
                {
                    if (!favCalled) { favCalled = true; Invite(favGuest.Faction); }
                    return;
                }
                if (Regulars.Bring(this, favGuest))
                {
                    favCame++;
                    Messages.Message(favGuest.LabelShort + " saw on the board at " + Label + " that " + host.LabelShort + " is serving today, and has come for it.", new LookTargets(favGuest), MessageTypeDefOf.PositiveEvent, false);
                    favGuest = null;
                }
                return;
            }
            if (favDay == day || !open || host == null || apprentice == null || rota == 0 || h < openHour + 1 || h >= closeHour - 2) return;
            if (BanquetOn || WeddingNow || !BarProgress.RotaBoardNear(this)) return;
            favDay = day; favCalled = false;
            if (!Rand.Chance(0.25f)) return;
            BarWorld w = BarWorld.Get;
            if (w == null || w.regulars == null) return;
            List<Pawn> fans = new List<Pawn>();
            for (int i = 0; i < w.regulars.Count; i++)
            {
                Pawn r = w.regulars[i];
                if (r != null && !r.Dead && !r.Spawned && Find.WorldPawns.Contains(r) && Favours(r)) fans.Add(r);
            }
            if (fans.Count > 0) favGuest = fans.RandomElement();
        }
        // THE APPRENTICE'S REGULARS
        public List<Pawn> bothKnown = new List<Pawn>();
        public Pawn bothSecond;         // whose second the list was made with
        public bool KnownToBoth(Pawn diner)
        {
            if (diner == null || host == null || hostServed == null || standServed == null) return false;
            Pawn second = covering ? host : apprentice;
            if (second == null || standIn != second) return false;
            int a = hostServed.IndexOf(diner), b = standServed.IndexOf(diner);
            if (a < 0 || b < 0 || a >= hostTimes.Count || b >= standTimes.Count) return false;
            return hostTimes[a] >= KnowsAfter && standTimes[b] >= KnowsAfter;
        }
        // THE HOST'S VERDICT
        public ThingDef verdictDish;
        public int verdictDay = -1;
        public bool verdictUsed;
        // THE LAST PLATES
        public int lastPlatesDay = -1, lastPlatesEaten;
        void LastPlates()
        {
            if (!Spawned || Hours || AnySeated || host == null) return;
            int hour = GenLocalDate.HourOfDay(Map);
            if (hour < closeHour && hour >= 4) return;
            int forDay = NextOpening;
            if (lastPlatesDay == forDay) return;
            lastPlatesDay = forDay;
            int hoursLeft = hour < openHour ? openHour - hour : 24 - hour + openHour;
            int ticksLeft = hoursLeft * 2500;
            List<Thing> stock = Stock();
            List<Thing> going = new List<Thing>();
            for (int i = 0; i < stock.Count; i++)
            {
                Thing t = stock[i];
                CompRottable rot = t == null ? null : t.TryGetComp<CompRottable>();
                if (rot == null || rot.Stage != RotStage.Fresh) continue;
                if (rot.TicksUntilRotAtCurrentTemp < ticksLeft) going.Add(t);
            }
            if (going.Count == 0) return;
            going.Sort(delegate(Thing a, Thing b) { return a.TryGetComp<CompRottable>().TicksUntilRotAtCurrentTemp.CompareTo(b.TryGetComp<CompRottable>().TicksUntilRotAtCurrentTemp); });
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_LastPlates");
            Pawn[] staff = new Pawn[] { host, apprentice };
            string who = null; int eaten = 0;
            for (int i = 0; i < staff.Length && going.Count > 0; i++)
            {
                Pawn p = staff[i];
                if (p == null || p.Dead || !p.Spawned || p.Map != Map || p.Downed || !p.Awake()) continue;
                if (i == 1 && p == host) continue;
                Thing plate = going[0];
                UseNote(plate);
                Thing one = plate.stackCount > 1 ? plate.SplitOff(1) : plate;
                if (one == plate) going.RemoveAt(0);
                if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
                if (p.needs != null && p.needs.food != null) p.needs.food.CurLevel = Mathf.Min(p.needs.food.MaxLevel, p.needs.food.CurLevel + 0.5f);
                if (th != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
                who = who == null ? p.LabelShort : who + " and " + p.LabelShort;
                eaten++;
            }
            if (eaten == 0) return;
            lastPlatesEaten += eaten;
            Messages.Message(who + (eaten == 1 ? " ate" : " sat down together to") + " the last " + (eaten == 1 ? "plate" : "plates") + " at " + Label + " after closing: " + eaten + (eaten == 1 ? " that" : " that") + " would not have kept until opening.", new LookTargets(this), MessageTypeDefOf.SilentInput, false);
        }
        // REMINDER CARDS
        public const string CardName = "OS_ReminderCard";
        public int cardsSent;
        bool SendCards()
        {
            if (bookings <= 0) return false;
            Thing cards = InReach(CardName);
            if (cards == null || cards.stackCount < bookings) return false;
            int n = bookings;
            UseNote(cards);
            Thing used = cards.stackCount > n ? cards.SplitOff(n) : cards;
            if (!used.Destroyed) used.Destroy(DestroyMode.Vanish);
            cardsSent += n;
            Messages.Message(host.LabelShort + " has sent " + (n == 1 ? "a reminder card" : n + " reminder cards") + " for this evening's booking at " + Label + ".", new LookTargets(this), MessageTypeDefOf.SilentInput, false);
            return true;
        }
        // CANCELLATION LIST
        public Pawn cancelGuest;
        public int standInDay = -1, standIns;
        public bool standInCalled;
        void OfferCancelled(int day)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.regulars == null || host == null) return;
            List<Pawn> free = new List<Pawn>();
            for (int i = 0; i < w.regulars.Count; i++)
            {
                Pawn r = w.regulars[i];
                if (r != null && !r.Dead && !r.Spawned && Find.WorldPawns.Contains(r)) free.Add(r);
            }
            if (free.Count == 0) return;
            cancelGuest = free.RandomElement(); standInDay = day; standInCalled = false;
            Messages.Message(host.LabelShort + " has offered the cancelled evening at " + Label + " to " + cancelGuest.LabelShort + ", a regular, who will come in the party's place.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }
        void StandInComes(int day, int h)
        {
            if (cancelGuest == null) return;
            if (standInDay != day || h >= closeHour || cancelGuest.Dead) { cancelGuest = null; return; }
            if (cancelGuest.Spawned) { cancelGuest = null; return; }
            if (h < BookHour - 1 || !open) return;
            if (BarMap.Of(Map).GuestCount() == 0)
            {
                if (!standInCalled) { standInCalled = true; Invite(cancelGuest.Faction); }
                return;
            }
            if (Regulars.Bring(this, cancelGuest))
            {
                standIns++;
                Messages.Message(cancelGuest.LabelShort + " has come to " + Label + " for the evening a party cancelled.", new LookTargets(cancelGuest), MessageTypeDefOf.PositiveEvent, false);
                cancelGuest = null;
            }
        }
        // STANDBY STOOL
        public int stoolDay = -1, stoolSaves;
        // READING THE PARTY
        public int readTold;        // the heldUntil of the hold the host has already read
        public bool PartyRead
        {
            get
            {
                int now = Find.TickManager.TicksGame;
                if (heldUntil <= now || heldUntil - now > 1250) return false;
                if (host == null || host.skills == null || !HostAtPost) return readTold == heldUntil;
                return readTold == heldUntil || host.skills.GetSkill(SkillDefOf.Social).Level >= 10;
            }
        }
        public string ReadWord { get { return heldLate ? "they are only late, and will come" : "they are not coming"; } }
        void ReadParty()
        {
            if (heldUntil <= 0 || readTold == heldUntil || !PartyRead) return;
            readTold = heldUntil;
            Messages.Message(host.LabelShort + " has read the " + (bookName.NullOrEmpty() ? "booked" : bookName) + " party's lateness at " + Label + ": " + ReadWord + "." + (heldLate ? " Keep the seat." : " The seat can be given away."), new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
        }
        // WORD FROM THE HOUSEHOLD
        public string sentBy, sentName;
        public int sentCount;
        // HOUSEHOLD'S SEAT
        public string houseSeat;
        public bool HouseSeatKept
        {
            get
            {
                if (houseSeat.NullOrEmpty() || !Spawned) return false;
                if (!households.Contains(houseSeat)) { houseSeat = null; return false; }
                return bookings > 0 && bookedDay == GenLocalDate.DayOfYear(Map) && bookName == houseSeat && GenLocalDate.HourOfDay(Map) < BookHour;
            }
        }
        // TURN A BOOKING DOWN
        public bool CanRefuseWedding { get { return Spawned && weddingStage == 1 && weddingDay != GenLocalDate.DayOfYear(Map); } }
        public void RefuseWedding()
        {
            if (!CanRefuseWedding) return;
            weddingStage = 0;
            reputation = Mathf.Max(0f, reputation - 1f);
            Messages.Message(Label + " has sent its regrets: the wedding party will be held somewhere else. The bar's name falls a little, as it would not have for long had the evening gone badly.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
        }
        public bool CanRefuseTable { get { return Spawned && !tableName.NullOrEmpty() && tableDue >= 0 && GenDate.DaysPassed < tableDue; } }
        public void RefuseTable()
        {
            if (!CanRefuseTable) return;
            string who = tableName;
            tableName = null; tableDue = -1; tableEvenings = 0;
            reputation = Mathf.Max(0f, reputation - 0.5f);
            Messages.Message(Label + " has written to the " + who + " party that it cannot have them this time. They will not ask again.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
        }
        // BOOKING ALERT
        public List<string> BookingShort()
        {
            List<string> miss = new List<string>();
            if (!Spawned) return miss;
            int day = GenLocalDate.DayOfYear(Map), now = Find.TickManager.TicksGame;
            bool wed = weddingStage == 1 && weddingDay == day;
            bool feastSoon = banquetStage == 2 && banquetAt - now < Day;
            BarWorld w = BarWorld.Get;
            bool birth = w != null && w.birthday != null && w.birthdayBar == this;
            if (!wed && !feastSoon && !birth) return miss;
            List<Thing> stock = Stock();
            int plates = 0, legendary = 0, ofFish = 0;
            int[] byStyle = new int[8];
            for (int i = 0; i < stock.Count; i++)
            {
                Thing t = stock[i];
                if (t == null) continue;
                plates += t.stackCount;
                QualityCategory q;
                if (t.TryGetQuality(out q) && q == QualityCategory.Legendary) legendary += t.stackCount;
                int st = Diners.StyleOf(t.def);
                if (st >= 0 && st < byStyle.Length) byStyle[st] += t.stackCount;
                if (banquetFish != null)
                {
                    CompIngredients ing = t.TryGetComp<CompIngredients>();
                    if (ing != null && ing.ingredients != null && ing.ingredients.Contains(banquetFish)) ofFish += t.stackCount;
                }
            }
            if (wed)
            {
                if (plates < weddingGuests) miss.Add("The wedding tonight at " + Label + ": " + plates + " plates in stock for " + weddingGuests + " guests");
                if (legendary == 0) miss.Add("The wedding tonight at " + Label + ": no legendary dish for the centrepiece");
            }
            if (feastSoon)
            {
                for (int i = 0; i < banquetStyles.Count; i++)
                {
                    int st = banquetStyles[i];
                    int have = st == Diners.Any || st < 0 || st >= byStyle.Length ? plates : byStyle[st];
                    if (have < banquetPer) miss.Add("The banquet at " + Label + ": " + have + " of " + banquetPer + " plates for the course of " + Diners.TasteLabel(st));
                }
                if (banquetFish != null && ofFish == 0) miss.Add("The banquet at " + Label + ": nothing made of " + banquetFish.label + ", which the magnate asked for");
            }
            if (birth && InReach(CakeName) == null) miss.Add(w.birthday.LabelShort + "'s birthday at " + Label + ": no pressed cake in reach to cut");
            return miss;
        }
        // THE FIRST CHILD
        public const int ChildYears = 120;      // days after the wedding
        float childBill;                        // the half portion, waiting for the price to be worked out
        // SEATS FOR TWO
        public int pairsSeated;
        Pawn PairFor(Pawn p)
        {
            Pawn half = Regulars.OtherHalf(p);
            if (half == null || !half.Spawned || half.Map != Map || half.Downed || half.Dead || !BarMap.IsGuest(half)) return null;
            if (seats.Contains(half) || (half.jobs != null && half.jobs.curDriver is JobDriver_DineAtBar)) return null;
            return half;
        }
        int PairSeat(int i, Pawn half, int now)
        {
            for (int k = 0; k < 2; k++)
            {
                int j = k == 0 ? i + 1 : i - 1;
                if (j < 0 || j >= SeatCount || !SeatFree(j)) continue;
                if (j == 0 && CornerOn) continue;
                if (heldUntil > now && j == SeatCount - 1 && !BanquetOn) continue;
                if (!half.CanReach(SeatCell(j), PathEndMode.OnCell, Danger.Some)) continue;
                return j;
            }
            return -1;
        }
        // LEFTOVER SLICES
        void LeftoverSlices()
        {
            if (cakeSlices <= 0 || !Spawned || Hours || AnySeated) return;
            int left = cakeSlices;
            cakeSlices = 0;
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_LeftoverSlice");
            string who = null;
            Pawn[] staff = new Pawn[] { host, apprentice };
            for (int i = 0; i < staff.Length && left > 0; i++)
            {
                Pawn p = staff[i];
                if (p == null || p.Dead || !p.Spawned || p.Map != Map || p.Downed) continue;
                if (i == 1 && p == host) continue;
                if (th != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
                who = who == null ? p.LabelShort : who + " and " + p.LabelShort;
                left--;
            }
            if (who != null) Messages.Message("The slices of cake left over at " + Label + " went to " + who + " at closing.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }
        // CAKE STAND
        public int cakeShownDay = -1;
        public bool CakeShown { get { return Spawned && BarProgress.CakeStandNear(this) && InReach(CakeName) != null; } }
        void CakeStandWatch()
        {
            if (!Spawned || !open || weddingStage != 1) return;
            int day = GenLocalDate.DayOfYear(Map), h = GenLocalDate.HourOfDay(Map);
            if (day != weddingDay || cakeShownDay == day || h < openHour || h >= BookHour) return;
            if (!CakeShown) return;
            cakeShownDay = day;
            bool came = Invite();
            Messages.Message("The wedding cake is out on its stand at " + Label + " for anyone to see" + (came ? ", and people have come in off the road to look at it and stay for a plate." : ". Nobody is passing just now, but those who eat here today will have it to look at."), new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }
        // PATRON'S LETTERS
        public int nextPatronLetter, patronFishUntil, patronFishN, patronFriendUntil;
        public ThingDef patronFish;
        void PatronPost(int now)
        {
            if (patronName.NullOrEmpty()) { nextPatronLetter = 0; patronFish = null; patronFishN = 0; patronFriendUntil = 0; return; }
            if (patronFish != null && now > patronFishUntil) { patronFish = null; patronFishN = 0; }
            if (nextPatronLetter == 0) { nextPatronLetter = now + Rand.Range(4 * Day, 7 * Day); return; }
            if (now < nextPatronLetter || banquetStage != 0 || !open) return;
            nextPatronLetter = now + Rand.Range(4 * Day, 7 * Day);
            BarWorld w = BarWorld.Get;
            bool criticSoon = w != null && w.critic == null && reputation >= 60f && w.nextCritic > now && w.nextCritic - now < 3 * Day;
            FishDayTurn();
            List<ThingDef> sold = new List<ThingDef>();
            for (int i = 0; i < fishWas.Count; i++) if (fishWas[i] != null && !sold.Contains(fishWas[i])) sold.Add(fishWas[i]);
            for (int i = 0; i < fishNow.Count; i++) if (fishNow[i] != null && !sold.Contains(fishNow[i])) sold.Add(fishNow[i]);
            int kind = criticSoon && Rand.Chance(0.6f) ? 2 : (sold.Count > 0 && patronFish == null && Rand.Bool ? 0 : 1);
            if (kind == 2)
            {
                float days = (w.nextCritic - now) / (float)Day;
                Find.LetterStack.ReceiveLetter("A word from " + patronName, patronName + ", the patron of " + Label + ", writes in haste. They have it from a friend that the critic means to be in these parts " + (days < 1f ? "within the day" : "in about " + days.ToString("0.#") + " days") + ", and will want a seat. \"See that the counter is as it was on my evenings,\" they write, \"and I shall not have to explain myself.\"", LetterDefOf.NeutralEvent, new LookTargets(this));
            }
            else if (kind == 0)
            {
                patronFish = sold.RandomElement();
                patronFishUntil = now + 3 * Day;
                patronFishN = 0;
                Find.LetterStack.ReceiveLetter("A word from " + patronName, patronName + ", the patron of " + Label + ", writes to ask after the " + patronFish.label + ". They hear it has been on the counter and want to know whether it is as good as is said.\n\nIf five plates of it go out in the next three days, word of it will get back to them, and the bar's name will rise a little.", LetterDefOf.NeutralEvent, new LookTargets(this));
            }
            else
            {
                patronFriendUntil = now + 4 * Day;
                Find.LetterStack.ReceiveLetter("A word from " + patronName, patronName + ", the patron of " + Label + ", writes that a friend of theirs is travelling this way and has been told where to eat. The first diner of means to sit at the bar in the next four days will be that friend, and will pay as a friend of the house's patron should.", LetterDefOf.NeutralEvent, new LookTargets(this));
            }
        }
        // from Finished: the dish asked after, and the friend sent
        void PatronPostPlate(ThingDef fish, Pawn diner, int purse, bool feast, ref float price)
        {
            int now = Find.TickManager.TicksGame;
            if (patronName.NullOrEmpty()) return;
            if (patronFish != null && fish == patronFish && now <= patronFishUntil)
            {
                patronFishN++;
                if (patronFishN >= 5)
                {
                    reputation = Mathf.Min(100f, reputation + 1.5f);
                    Messages.Message("Five plates of " + patronFish.label + " have gone out at " + Label + ", and word of it has got back to " + patronName + ". The bar's name rises.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                    patronFish = null; patronFishN = 0;
                }
            }
            if (!feast && patronFriendUntil > 0 && diner != null && purse >= Diners.Wealthy && !Critic.Is(diner))
            {
                if (now <= patronFriendUntil)
                {
                    string friend = patronFirst.RandomElement() + " " + patronLast.RandomElement();
                    if (friend == patronName) friend = "A cousin of " + patronName;
                    price *= 1.5f;
                    Messages.Message(friend + ", the friend " + patronName + " wrote of, has dined at " + Label + " (" + diner.LabelShort + "), and paid half as much again for the plate.", new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
                }
                patronFriendUntil = 0;
            }
        }
        // THE SCREEN'S ROOM
        public int screenHid, screenHidDay = -1;
        int screenLook = -9999, dirtLook = -9999, dirtCount;
        bool screenStands;
        public bool ScreenNear()
        {
            if (!Spawned) return false;
            int now = Find.TickManager.TicksGame;
            if (now - screenLook < 250 && now >= screenLook) return screenStands;
            screenLook = now; screenStands = false;
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PaintedScreen");
            if (d == null) return false;
            List<Thing> all = Map.listerThings.ThingsOfDef(d);
            for (int i = 0; i < all.Count; i++)
                if (all[i] != null && all[i].Spawned && all[i].Position.InHorDistOf(Position, 6f)) { screenStands = true; break; }
            return screenStands;
        }
        public int DirtSeen()
        {
            if (!Spawned) return 0;
            int now = Find.TickManager.TicksGame;
            if (now - dirtLook < 250 && now >= dirtLook) return dirtCount;
            dirtLook = now; dirtCount = 0;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(Position, StockRadius, true))
            {
                if (!c.InBounds(Map)) continue;
                List<Thing> here = c.GetThingList(Map);
                for (int i = 0; i < here.Count; i++) if (here[i] != null && here[i].def.category == ThingCategory.Filth) dirtCount++;
            }
            return dirtCount;
        }
        // ---- THE ROOM. Whatever room the bar stands in is a sushi bar (RoomRoleWorker_SushiBar), and how it is
        // to sit in moves every review: its beauty, cleanliness, impressiveness and space, the warmth against the
        // diner's own comfort, and the seat they were given. Out in the open, there is no room to judge.
        public Room BarRoom()
        {
            if (!Spawned) return null;
            Room r = InteractionCell.GetRoom(Map);
            if (r == null || r.PsychologicallyOutdoors) return null;
            return r;
        }

        public float RoomStars(Pawn diner, ref string why)
        {
            Room room = BarRoom();
            if (room == null) { why += ", eating out in the open"; return -0.5f; }
            float s = 0f;
            float beauty = room.GetStat(RoomStatDefOf.Beauty);
            if (beauty < -3.5f) { s -= 1f; why += ", in a hideous room"; }
            else if (beauty < 0f) { s -= 0.5f; why += ", in an ugly room"; }
            else if (beauty >= 15f) { s += 1.5f; why += ", in an extremely beautiful room"; }
            else if (beauty >= 5f) { s += 1f; why += ", in a beautiful room"; }
            else if (beauty >= 2.4f) { s += 0.5f; why += ", in a pretty room"; }
            float clean = room.GetStat(RoomStatDefOf.Cleanliness);
            if (clean < -1.1f) { s -= 1f; why += ", in a filthy room"; }
            else if (clean < -0.4f) { s -= 0.5f; why += ", in a dirty room"; }
            else if (clean < -0.05f) { s -= 0.25f; why += ", in a room not quite clean"; }
            else if (clean >= 0.6f) { s += 0.5f; why += ", in a spotless room"; }
            float imp = room.GetStat(RoomStatDefOf.Impressiveness);
            if (imp >= 170f) { s += 1f; why += ", in a wondrous house"; }
            else if (imp >= 120f) { s += 0.75f; why += ", in a very impressive house"; }
            else if (imp >= 65f) { s += 0.5f; why += ", in an impressive house"; }
            else if (imp < 20f) { s -= 0.5f; why += ", in a dull room"; }
            float space = room.GetStat(RoomStatDefOf.Space);
            if (space < 12.5f) { s -= 0.5f; why += ", elbow to elbow in a cramped room"; }
            else if (space < 29f) { s -= 0.25f; why += ", in a tight room"; }
            if (diner != null)
            {
                // the warmth, against the diner's own comfortable range
                FloatRange comfy = diner.ComfortableTemperatureRange();
                float t = room.Temperature;
                float off = t < comfy.min ? comfy.min - t : t > comfy.max ? t - comfy.max : 0f;
                if (off > 0f && t < comfy.min && room.PsychologicallyOutdoors && BrazierWarm) { off = 0f; why += ", warm by the brazier in the cold"; }      // BRAZIER WARMTH
                if (off > 0f)
                {
                    bool cold = t < comfy.min;
                    if (off > 20f) { s -= 1.5f; why += cold ? ", freezing at the counter" : ", sweltering at the counter"; }
                    else if (off > 10f) { s -= 1f; why += cold ? ", shivering through the meal" : ", sweating through the meal"; }
                    else { s -= 0.5f; why += cold ? ", in a room too cold" : ", in a room too warm"; }
                }
                // the seat
                float comfort = SeatComfort(diner.Position);
                if (comfort < 0f) { s -= 0.5f; why += ", with no seat to sit on"; }
                else if (comfort < 0.45f) { s -= 0.25f; why += ", on a hard seat"; }
                else if (comfort >= 0.85f) { s += 0.5f; why += ", in a deeply comfortable seat"; }
                else if (comfort >= 0.7f) { s += 0.25f; why += ", in a comfortable seat"; }
            }
            return s;
        }

        // the comfort of whatever can be sat on in that cell; -1 when there is nothing
        float SeatComfort(IntVec3 c)
        {
            if (!c.InBounds(Map)) return -1f;
            List<Thing> here = c.GetThingList(Map);
            float best = -1f;
            for (int i = 0; i < here.Count; i++)
            {
                Thing t = here[i];
                if (t == null || t.def.building == null || !t.def.building.isSittable) continue;
                best = Mathf.Max(best, t.GetStatValue(StatDefOf.Comfort));
            }
            return best;
        }

        // for the bar's own card: how the room will be taken
        string RoomLine()
        {
            Room room = BarRoom();
            if (room == null) return "The bar stands out in the open: half a star off every review. Wall it in and it is judged by its room.";
            return "The room (a sushi bar): beauty " + room.GetStat(RoomStatDefOf.Beauty).ToString("0.0") + ", cleanliness " + room.GetStat(RoomStatDefOf.Cleanliness).ToString("0.00")
                + ", impressiveness " + room.GetStat(RoomStatDefOf.Impressiveness).ToString("0") + ", space " + room.GetStat(RoomStatDefOf.Space).ToString("0")
                + ", " + room.Temperature.ToStringTemperature("F0") + ". Each moves every review, and so do the seats.";
        }

        void ChairWatch()
        {
            if (patronName.NullOrEmpty()) { hadPatronSeat = false; chairSlight = false; return; }
            bool there = BarProgress.PatronSeatNear(this) != null;
            if (there) { hadPatronSeat = true; return; }
            if (!hadPatronSeat) return;
            hadPatronSeat = false;
            if (chairSlight) return;
            chairSlight = true;
            Messages.Message("The patron's seat at " + Label + " is gone. " + patronName + " will hear of it: their next banquet starts half a star down.", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
        }
        public int patronEvenings;                  // how many perfect evenings they have had here
        static readonly string[] patronFirst = { "Madame", "Lord", "Lady", "Captain", "Old", "Doctor", "Baron", "Mistress" };
        static readonly string[] patronLast = { "Okuda", "Vance", "Maro", "Sellick", "Itsuki", "Corbray", "Teng", "Halloran", "Mizuno", "Arkwright", "Sato", "Delacroix" };
        public float banquetStars;
        public ThingDef banquetFish;        // a fish the magnate asks for, or null
        public bool banquetDrinks;          // the magnate wants a drink with every plate
        public int banquetFishPlates, banquetDry;
        public string lastCook;             // and who cooked it
        public List<string> jarNames = new List<string>();  // the tips jar: who has a share tonight,
        public List<int> jarPlates = new List<int>();       // and for how many plates
        public float jarSilver;                     // what is in it
        public string jarLine;                      // how the last one was split, for the ledger
        public string lastName;             // the name of the plate Serve just handed over, for the diner's job to keep
        public int shaveLeft;               // SHAVED ICE: bowls left in the block being shaved
        public bool lastLive;               // and whether it was cut from live fish (FRESHNESS ON THE PLATE)
        public bool lastInked;              // INK (Ink.cs): and whether it was black with squid ink
        public int lastGrade = 2;           // and what grade of specimen it was cut from (FishGrade.Ordinary unless it is worth telling)
        public List<int> banquetStyles = new List<int>(), banquetDone = new List<int>();
        // the ledger
        public const int LedgerDays = 10, LedgerReviews = 20;
        public List<int> dayTakings = new List<int>();          // newest last
        public int takingsDay = -1;
        public List<ThingDef> soldDefs = new List<ThingDef>();
        public List<int> soldCounts = new List<int>();
        public List<int> tasteAsked = new List<int>(), tasteUnmet = new List<int>();     // by Diners' taste numbers

        static JobDef dineDef, tendDef;
        static Texture2D openIcon, hostIcon, menuIcon, ledgerIcon, yesIcon, noIcon, doorIcon, nameIcon, orderIcon, rushIcon, familyIcon;
        Building_WorkTable orderedAt;       // where Cook to order last put a bill (not saved)
        static Texture2D tabsIcon;
        static Texture2D scrubIcon;
        static readonly float[] starsByQuality = { 1f, 2f, 3f, 3.5f, 4f, 4.5f, 5f };

        public static JobDef DineDef { get { if (dineDef == null) dineDef = DefDatabase<JobDef>.GetNamedSilentFail("OS_DineAtBar"); return dineDef; } }
        static JobDef closeDef;
        public static JobDef CloseDef { get { if (closeDef == null) closeDef = DefDatabase<JobDef>.GetNamedSilentFail("OS_CloseUp"); return closeDef; } }
        static JobDef playDef;
        public static JobDef PlayDef { get { if (playDef == null) playDef = DefDatabase<JobDef>.GetNamedSilentFail("OS_PlayAtBar"); return playDef; } }
        public static JobDef TendDef { get { if (tendDef == null) tendDef = DefDatabase<JobDef>.GetNamedSilentFail("OS_TendBar"); return tendDef; } }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref open, "open", true);
            Scribe_References.Look(ref host, "host");
            Scribe_References.Look(ref apprentice, "apprentice");
            Scribe_References.Look(ref staffCook, "staffCook");
            Scribe_References.Look(ref fiveRegular, "fiveRegular");
            Scribe_Collections.Look(ref praisedTonight, "praisedTonight", LookMode.Value);
            Scribe_Collections.Look(ref followNames, "followNames", LookMode.Value);
            Scribe_Values.Look(ref ringsReturned, "ringsReturned");
            Scribe_Values.Look(ref platesFled, "platesFled");
            Scribe_Values.Look(ref choirTold, "choirTold");
            Scribe_Values.Look(ref boxSilver, "boxSilver");
            Scribe_Values.Look(ref giftDay, "giftDay", -1);
            Scribe_Values.Look(ref giftAt, "giftAt", IntVec3.Invalid);
            Scribe_Values.Look(ref giftFound, "giftFound");
            Scribe_Collections.Look(ref grownNames, "grownNames", LookMode.Value);
            Scribe_Collections.Look(ref grownYears, "grownYears", LookMode.Value);
            Scribe_Values.Look(ref grownUntil, "grownUntil", -1);
            Scribe_Values.Look(ref grownBy, "grownBy");
            Scribe_Values.Look(ref framedFirsts, "framedFirsts");
            Scribe_Deep.Look(ref stolenCoin, "stolenCoin");
            Scribe_Values.Look(ref chimeUntil, "chimeUntil", -1);
            Scribe_Values.Look(ref brazierDay, "brazierDay", -1);
            Scribe_Values.Look(ref ringDay, "ringDay", -1);
            Scribe_Values.Look(ref ringCount, "ringCount");
            Scribe_Values.Look(ref songDay, "songDay", -1);
            Scribe_Values.Look(ref hadSake, "hadSake");
            Scribe_Values.Look(ref bellDay, "bellDay", -1);
            Scribe_Values.Look(ref tunedDay, "tunedDay", -1);
            Scribe_Values.Look(ref playDay, "playDay", -1);
            Scribe_Values.Look(ref snapDay, "snapDay", -1);
            Scribe_Values.Look(ref snapStopped, "snapStopped");
            Scribe_Collections.Look(ref bellNames, "bellNames", LookMode.Value);
            Scribe_Collections.Look(ref bellCounts, "bellCounts", LookMode.Value);
            Scribe_Collections.Look(ref cooksToday, "cooksToday", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) { if (bellNames == null) bellNames = new List<string>(); if (bellCounts == null) bellCounts = new List<int>(); if (cooksToday == null) cooksToday = new List<string>(); if (bellNames.Count != bellCounts.Count) { bellNames.Clear(); bellCounts.Clear(); } }
            Scribe_Values.Look(ref sakeOut, "sakeOut");
            Scribe_Values.Look(ref songEarlyDay, "songEarlyDay", -1);
            Scribe_Collections.Look(ref kittenPawns, "kittenPawns", LookMode.Reference);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) { if (kittenPawns == null) kittenPawns = new List<Pawn>(); kittenPawns.RemoveAll(delegate(Pawn kp) { return kp == null; }); }
            if (Scribe.mode == LoadSaveMode.PostLoadInit) { if (grownNames == null) grownNames = new List<string>(); if (grownYears == null) grownYears = new List<int>(); if (grownYears.Count != grownNames.Count) { grownNames.Clear(); grownYears.Clear(); } }
            Scribe_Collections.Look(ref savedNames, "savedNames", LookMode.Value);
            Scribe_Collections.Look(ref savedSums, "savedSums", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) { if (savedNames == null) savedNames = new List<string>(); if (savedSums == null) savedSums = new List<int>(); if (savedSums.Count != savedNames.Count) { savedNames.Clear(); savedSums.Clear(); } }
            Scribe_Values.Look(ref fishOrderDay, "fishOrderDay", -1);
            Scribe_Values.Look(ref glowUntil, "glowUntil", -1);
            Scribe_Values.Look(ref glowFish, "glowFish");
            Scribe_Values.Look(ref glowCannibal, "glowCannibal");
            Scribe_Collections.Look(ref followN, "followN", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && (followNames == null || followN == null)) { followNames = new List<string>(); followN = new List<int>(); }
            if (Scribe.mode == LoadSaveMode.PostLoadInit && praisedTonight == null) praisedTonight = new List<string>();
            Scribe_Collections.Look(ref toasted, "toasted", LookMode.Reference);
            Scribe_Collections.Look(ref toastGreeted, "toastGreeted", LookMode.Reference);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) { if (toasted == null) toasted = new List<Pawn>(); if (toastGreeted == null) toastGreeted = new List<Pawn>(); toasted.RemoveAll(delegate(Pawn x) { return x == null; }); toastGreeted.RemoveAll(delegate(Pawn x) { return x == null; }); }
            Scribe_Values.Look(ref covering, "covering");
            Scribe_Values.Look(ref secondHands, "secondHands");
            Scribe_Values.Look(ref twoHosts, "twoHosts");
            Scribe_Values.Look(ref postPick, "postPick");
            Scribe_Values.Look(ref postPicked, "postPicked");
            Scribe_References.Look(ref soloFor, "soloFor");
            Scribe_References.Look(ref journeyman, "journeyman");
            Scribe_Values.Look(ref soloPlates, "soloPlates");
            Scribe_References.Look(ref rusher, "rusher");
            Scribe_References.Look(ref teacher, "teacher");
            Scribe_Values.Look(ref teacherHouse, "teacherHouse");
            Scribe_Values.Look(ref lineageLeft, "lineageLeft");
            Scribe_Values.Look(ref masterSitting, "masterSitting");
            Scribe_Values.Look(ref returnDue, "returnDue", -1);
            Scribe_Values.Look(ref returnUntil, "returnUntil", -1);
            Scribe_Values.Look(ref masterDish, "masterDish");
            Scribe_Values.Look(ref masterQ, "masterQ");
            Scribe_Values.Look(ref masterSince, "masterSince");
            Scribe_Values.Look(ref nextMaster, "nextMaster", -1);
            Scribe_Values.Look(ref rushedAt, "rushedAt", -99999);
            Scribe_Values.Look(ref lateShift, "lateShift");
            Scribe_Values.Look(ref lateOn, "lateOn");
            Scribe_Values.Look(ref reputation, "reputation");
            Scribe_Values.Look(ref served, "served");
            Scribe_Values.Look(ref reviews, "reviews");
            Scribe_Values.Look(ref earned, "earned");
            Scribe_Values.Look(ref walkouts, "walkouts");
            Scribe_Values.Look(ref starSum, "starSum");
            Scribe_Collections.Look(ref seats, "seats", LookMode.Reference);
            Scribe_Collections.Look(ref lastReviews, "lastReviews", LookMode.Value);
            Scribe_Values.Look(ref nextDiners, "nextDiners");
            Scribe_Values.Look(ref nextRequest, "nextRequest");
            Scribe_Defs.Look(ref wantDef, "wantDef");
            Scribe_Values.Look(ref wantQuality, "wantQuality");
            Scribe_Values.Look(ref wantReward, "wantReward");
            Scribe_Defs.Look(ref exportDef, "exportDef");
            Scribe_References.Look(ref courier, "courier");
            Scribe_Values.Look(ref courierUntil, "courierUntil");
            Scribe_Values.Look(ref cratePacked, "cratePacked");
            Scribe_References.Look(ref lastCourier, "lastCourier");
            Scribe_Values.Look(ref exportHouse, "exportHouse");
            Scribe_Collections.Look(ref houseSent, "houseSent", LookMode.Value, LookMode.Value, ref houseSentKeys, ref houseSentVals);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && houseSent == null) houseSent = new Dictionary<string, string>();
            Scribe_Collections.Look(ref courierWord, "courierWord", LookMode.Value, LookMode.Value, ref courierWordKeys, ref courierWordVals);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && courierWord == null) courierWord = new Dictionary<string, int>();
            Scribe_References.Look(ref exportCrate, "exportCrate");
            Scribe_References.Look(ref exportFaction, "exportFaction");
            Scribe_Values.Look(ref exportCount, "exportCount");
            Scribe_Values.Look(ref exportPay, "exportPay");
            Scribe_Values.Look(ref exportUntil, "exportUntil");
            Scribe_Values.Look(ref nextExport, "nextExport", -1);
            Scribe_Values.Look(ref wantUntil, "wantUntil");
            Scribe_Values.Look(ref markup, "markup", 1f);
            Scribe_Values.Look(ref happyStart, "happyStart", 15);
            Scribe_Values.Look(ref happyLength, "happyLength");
            Scribe_Values.Look(ref happyMarkup, "happyMarkup", 0.8f);
            Scribe_Defs.Look(ref house, "house");
            Scribe_Values.Look(ref houseStreak, "houseStreak");
            Scribe_Values.Look(ref houseDay, "houseDay", -1);
            Scribe_Values.Look(ref seasonStyle, "seasonStyle", -1);
            Scribe_Collections.Look(ref offMenu, "offMenu", LookMode.Def);
            Scribe_Values.Look(ref pourSake, "pourSake", true);
            Scribe_Collections.Look(ref offDrinks, "offDrinks", LookMode.Value);
            Scribe_Collections.Look(ref drinksPoured, "drinksPoured", LookMode.Value);
            Scribe_Values.Look(ref readyHostUntil, "readyHostUntil", -1);
            Scribe_Values.Look(ref readyStaffUntil, "readyStaffUntil", -1);
            Scribe_Values.Look(ref readyStaffCount, "readyStaffCount");
            if (Scribe.mode == LoadSaveMode.PostLoadInit) { if (offDrinks == null) offDrinks = new List<int>(); if (drinksPoured == null) drinksPoured = new List<int>(); }
            Scribe_Values.Look(ref setCondiments, "setCondiments", true);
            Scribe_Values.Look(ref pourTea, "pourTea", true);
            Scribe_Values.Look(ref soupCourse, "soupCourse");
            Scribe_Values.Look(ref familyMeal, "familyMeal");
            Scribe_References.Look(ref musician, "musician");
            Scribe_Values.Look(ref lockIn, "lockIn");
            Scribe_Defs.Look(ref limitDef, "limitDef");
            Scribe_Values.Look(ref limitN, "limitN");
            Scribe_Values.Look(ref limitDay, "limitDay", -1);
            Scribe_Values.Look(ref limitSold, "limitSold");
            Scribe_Values.Look(ref earlyDay, "earlyDay", -1);
            Scribe_Values.Look(ref earlyStage, "earlyStage");
            Scribe_Values.Look(ref earlyCount, "earlyCount");
            Scribe_Values.Look(ref earlySeated, "earlySeated");
            Scribe_Collections.Look(ref earlyIds, "earlyIds", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && earlyIds == null) earlyIds = new List<int>();
            Scribe_Values.Look(ref restEvery, "restEvery");
            Scribe_Values.Look(ref flight, "flight");
            Scribe_Values.Look(ref flightsSold, "flightsSold");
            Scribe_Values.Look(ref heldBack, "heldBack");
            Scribe_Collections.Look(ref praiseNames, "praiseNames", LookMode.Value);
            Scribe_Collections.Look(ref praiseFives, "praiseFives", LookMode.Value);
            Scribe_Collections.Look(ref monthNames, "monthNames", LookMode.Value);
            Scribe_Collections.Look(ref monthFives, "monthFives", LookMode.Value);
            Scribe_Values.Look(ref monthOf, "monthOf", -1);
            Scribe_Values.Look(ref cookOfMonth, "cookOfMonth");
            Scribe_Values.Look(ref cookOfMonthFives, "cookOfMonthFives");
            Scribe_Values.Look(ref fanOf, "fanOf");
            Scribe_Values.Look(ref fanUntil, "fanUntil");
            Scribe_Values.Look(ref firstDoy, "firstDoy", -1);
            Scribe_Values.Look(ref firstYear, "firstYear", -1);
            Scribe_Defs.Look(ref firstDish, "firstDish");
            Scribe_Values.Look(ref annivPlateYear, "annivPlateYear", -1);
            Scribe_Values.Look(ref annivYear, "annivYear", -1);
            Scribe_Values.Look(ref annivCalled, "annivCalled");
            Scribe_Values.Look(ref roundsPoured, "roundsPoured");
            Scribe_Values.Look(ref icedTeas, "icedTeas");
            Scribe_Values.Look(ref icedSakes, "icedSakes");
            Scribe_Values.Look(ref pauperPickles, "pauperPickles");
            Scribe_Values.Look(ref tastingSold, "tastingSold");
            Scribe_Values.Look(ref owlBottles, "owlBottles");
            Scribe_Values.Look(ref owlAfterMidnight, "owlAfterMidnight");
            Scribe_Values.Look(ref owlTeas, "owlTeas");
            Scribe_Values.Look(ref tastingFree, "tastingFree");
            Scribe_Values.Look(ref tastingGiven, "tastingGiven");
            Scribe_Values.Look(ref tastingStayed, "tastingStayed");
            Scribe_Collections.Look(ref garnishAll, "garnishAll", LookMode.Value);
            Scribe_Collections.Look(ref garnishPicked, "garnishPicked", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) GarnishFix();
            Scribe_Values.Look(ref iceCups, "iceCups");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (praiseNames == null) praiseNames = new List<string>();
                if (praiseFives == null) praiseFives = new List<int>();
                while (praiseFives.Count < praiseNames.Count) praiseFives.Add(0);
            }
            Scribe_Values.Look(ref breakfast, "breakfast");
            Scribe_Values.Look(ref breakfasts, "breakfasts");
            Scribe_Values.Look(ref missDay, "missDay", -1);
            Scribe_Values.Look(ref missLeft, "missLeft");
            Scribe_Values.Look(ref doorNotes, "doorNotes");
            Scribe_Values.Look(ref pairings, "pairings");
            Scribe_Values.Look(ref plaqueMade, "plaqueMade");
            Scribe_Values.Look(ref ironDay, "ironDay", -1);
            Scribe_Values.Look(ref candleDay, "candleDay", -1);
            Scribe_Values.Look(ref milestoneTold, "milestoneTold");
            Scribe_Values.Look(ref houseCups, "houseCups");
            Scribe_Values.Look(ref inspectorDue, "inspectorDue");
            Scribe_Values.Look(ref mopAt, "mopAt");
            Scribe_Values.Look(ref inspectorPlates, "inspectorPlates");
            Scribe_Values.Look(ref soldStreak, "soldStreak");
            Scribe_Values.Look(ref tickets, "tickets");
            Scribe_Values.Look(ref houseColour, "houseColour");
            Scribe_Values.Look(ref norenOut, "norenOut", true);
            Scribe_Values.Look(ref norenNight, "norenNight", -1);
            Scribe_Values.Look(ref seenStyle, "seenStyle", -1);
            Scribe_Values.Look(ref seasonDay, "seasonDay", -1);
            Scribe_Values.Look(ref seasonTreated, "seasonTreated");
            Scribe_Values.Look(ref outDay, "outDay", -1);
            Scribe_Values.Look(ref outBack, "outBack", -1);
            Scribe_Values.Look(ref closeAskDay, "closeAskDay", -1);
            Scribe_Values.Look(ref sweeps, "sweeps");
            Scribe_Values.Look(ref shineDay, "shineDay", -1);
            Scribe_Values.Look(ref shine, "shine");
            Scribe_Values.Look(ref lockDay, "lockDay", -1);
            Scribe_Values.Look(ref lockIns, "lockIns");
            Scribe_References.Look(ref hangPawn, "hangPawn");
            Scribe_Values.Look(ref hangDay, "hangDay", -1);
            Scribe_Values.Look(ref musicTips, "musicTips");
            Scribe_Collections.Look(ref jarNames, "jarNames", LookMode.Value);
            Scribe_Collections.Look(ref jarPlates, "jarPlates", LookMode.Value);
            Scribe_Values.Look(ref jarSilver, "jarSilver");
            Scribe_Values.Look(ref jarLine, "jarLine");
            if (Scribe.mode == LoadSaveMode.PostLoadInit && (jarNames == null || jarPlates == null || jarNames.Count != jarPlates.Count))
            {
                jarNames = new List<string>(); jarPlates = new List<int>();
            }
            Scribe_Values.Look(ref familyDay, "familyDay", -1);
            Scribe_Values.Look(ref teaBreakDay, "teaBreakDay", -1);
            Scribe_Values.Look(ref teaPending, "teaPending");
            Scribe_Values.Look(ref collectedDay, "collectedDay", -1);
            Scribe_Collections.Look(ref dayCooks, "dayCooks", LookMode.Value);
            Scribe_Collections.Look(ref dayCookN, "dayCookN", LookMode.Value);
            Scribe_Values.Look(ref dayCooksOf, "dayCooksOf", -1);
            Scribe_Values.Look(ref topCook, "topCook");
            Scribe_Values.Look(ref cookTeaDay, "cookTeaDay", -1);
            Scribe_Values.Look(ref steadyDay, "steadyDay", -1);
            Scribe_Values.Look(ref steadyUsed, "steadyUsed");
            Scribe_References.Look(ref cookTeaPending, "cookTeaPending");
            Scribe_References.Look(ref steadyCook, "steadyCook");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (dayCooks == null) dayCooks = new List<string>();
                if (dayCookN == null) dayCookN = new List<int>();
                while (dayCookN.Count < dayCooks.Count) dayCookN.Add(0);
            }
            Scribe_Values.Look(ref collectedUsed, "collectedUsed");
            Scribe_Values.Look(ref rattledDay, "rattledDay", -1);
            Scribe_Values.Look(ref rattledUsed, "rattledUsed");
            Scribe_Values.Look(ref rattledWhy, "rattledWhy");
            Scribe_Values.Look(ref runTabs, "runTabs");
            Scribe_Values.Look(ref carryTabs, "carryTabs");
            Scribe_Values.Look(ref starsShown, "starsShown", -1);
            Scribe_Values.Look(ref markupWas, "markupWas", -1f);
            Scribe_References.Look(ref sister, "sister");
            Scribe_Values.Look(ref toastDay, "toastDay", -1);
            Scribe_Collections.Look(ref fiveOnce, "fiveOnce", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && fiveOnce == null) fiveOnce = new List<int>();
            Scribe_Values.Look(ref toastUntil, "toastUntil");
            Scribe_Values.Look(ref cutRun, "cutRun");
            Scribe_Values.Look(ref priceDay, "priceDay", -1);
            Scribe_References.Look(ref goldFriend, "goldFriend");
            Scribe_Values.Look(ref specimenDay, "specimenDay", -1);
            Scribe_References.Look(ref apologyHost, "apologyHost");
            Scribe_Collections.Look(ref complaints, "complaints", LookMode.Value);
            Scribe_Collections.Look(ref complaintCauses, "complaintCauses", LookMode.Value);
            Scribe_Collections.Look(ref complaintDays, "complaintDays", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && (complaints == null || complaintCauses == null || complaintDays == null || complaintCauses.Count != complaints.Count || complaintDays.Count != complaints.Count))
            {
                complaints = new List<string>(); complaintCauses = new List<string>(); complaintDays = new List<int>();
            }
            Scribe_Values.Look(ref apologyUntil, "apologyUntil");
            Scribe_Defs.Look(ref goldFriendDish, "goldFriendDish");
            Scribe_Collections.Look(ref goldSeatIds, "goldSeatIds", LookMode.Value);
            Scribe_Collections.Look(ref goldSeats, "goldSeats", LookMode.Value);
            Scribe_Collections.Look(ref goldSeatNames, "goldSeatNames", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (goldSeatIds == null) goldSeatIds = new List<int>();
                if (goldSeats == null) goldSeats = new List<IntVec3>();
                if (goldSeatNames == null) goldSeatNames = new List<string>();
                while (goldSeats.Count > goldSeatIds.Count) goldSeats.RemoveAt(goldSeats.Count - 1);
                while (goldSeatNames.Count > goldSeatIds.Count) goldSeatNames.RemoveAt(goldSeatNames.Count - 1);
                while (goldSeatIds.Count > Math.Min(goldSeats.Count, goldSeatNames.Count)) goldSeatIds.RemoveAt(goldSeatIds.Count - 1);
            }
            Scribe_Values.Look(ref tabLimit, "tabLimit", 200);
            Scribe_Values.Look(ref barName, "barName");
            Scribe_Collections.Look(ref following, "following", LookMode.Reference);
            Scribe_Values.Look(ref crowdDay, "crowdDay", -1);
            Scribe_Values.Look(ref cookPointed, "cookPointed", true);
            Scribe_Values.Look(ref sidesOff, "sidesOff");
            Scribe_Values.Look(ref fishDay, "fishDay", -1);
            Scribe_Deep.Look(ref soldLog, "soldLog");
            Scribe_Values.Look(ref orderLinesDay, "orderLinesDay", -1);
            Scribe_Collections.Look(ref orderLines, "orderLines", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && soldLog == null) soldLog = new DayLog();
            Scribe_Collections.Look(ref fishNow, "fishNow", LookMode.Def);
            Scribe_Collections.Look(ref fishNowN, "fishNowN", LookMode.Value);
            Scribe_Collections.Look(ref fishWas, "fishWas", LookMode.Def);
            Scribe_Collections.Look(ref fishWasN, "fishWasN", LookMode.Value);
            Scribe_Values.Look(ref sideSeason, "sideSeason", -1);
            Scribe_Collections.Look(ref sideUsed, "sideUsed", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && sideUsed == null) sideUsed = new List<int>();
            Scribe_Values.Look(ref tankFedDay, "tankFedDay", -1);
            Scribe_Values.Look(ref feedHour, "feedHour", -1);
            Scribe_Values.Look(ref fedRun, "fedRun");
            Scribe_Values.Look(ref herbDay, "herbDay", -1);
            Scribe_Values.Look(ref cakeSlices, "cakeSlices");
            Scribe_Values.Look(ref cakeDay, "cakeDay", -1);
            Scribe_Values.Look(ref shaveLeft, "shaveLeft");
            Scribe_Values.Look(ref fansNightDay, "fansNightDay", -1);
            Scribe_Values.Look(ref fansNightTick, "fansNightTick", -1);
            Scribe_Values.Look(ref fansNightMade, "fansNightMade");
            Scribe_Values.Look(ref lostLine, "lostLine");
            Scribe_Values.Look(ref wonLine, "wonLine");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (following == null) following = new List<Pawn>();
                following.RemoveAll(delegate(Pawn f) { return f == null; });
            }
            Scribe_Values.Look(ref showName, "showName", true);
            Scribe_Values.Look(ref takeBookings, "takeBookings", true);
            Scribe_Values.Look(ref bookings, "bookings");
            Scribe_Values.Look(ref bookedDay, "bookedDay", -1);
            Scribe_Values.Look(ref bookName, "bookName");
            Scribe_Values.Look(ref tableName, "tableName");
            Scribe_Values.Look(ref tableWish, "tableWish");
            Scribe_Values.Look(ref tableEvenings, "tableEvenings");
            Scribe_Values.Look(ref tableDue, "tableDue", -1);
            Scribe_Collections.Look(ref households, "households", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && households == null) households = new List<string>();
            Scribe_Values.Look(ref heldUntil, "heldUntil");
            Scribe_Values.Look(ref houseSeat, "houseSeat");
            Scribe_Values.Look(ref readTold, "readTold");
            Scribe_Values.Look(ref tastingMenu, "tastingMenu");
            Scribe_Values.Look(ref menusSold, "menusSold");
            Scribe_Values.Look(ref pacedPlates, "pacedPlates");
            Scribe_Values.Look(ref rushedPlates, "rushedPlates");
            Scribe_Values.Look(ref bowlOffers, "bowlOffers");
            Scribe_Values.Look(ref snackDrinks, "snackDrinks");
            Scribe_Values.Look(ref snackDrinkSilver, "snackDrinkSilver");
            Scribe_References.Look(ref wordFaction, "wordFaction");
            Scribe_Values.Look(ref wordFrom, "wordFrom");
            Scribe_Values.Look(ref wordDue, "wordDue", -1);
            Scribe_Values.Look(ref wordsKept, "wordsKept");
            Scribe_Values.Look(ref walksOut, "walksOut");
            Scribe_Collections.Look(ref cornerWho, "cornerWho", LookMode.Reference);
            Scribe_Collections.Look(ref cornerPlates, "cornerPlates", LookMode.Value);
            Scribe_References.Look(ref cornerTag, "cornerTag");
            Scribe_Values.Look(ref tagDay, "tagDay", -1);
            Scribe_Values.Look(ref tagVisits, "tagVisits");
            Scribe_Values.Look(ref cushionSeconds, "cushionSeconds");
            Scribe_References.Look(ref favGuest, "favGuest");
            Scribe_Values.Look(ref favDay, "favDay", -1);
            Scribe_Values.Look(ref favCame, "favCame");
            Scribe_Values.Look(ref favCalled, "favCalled");
            Scribe_Defs.Look(ref verdictDish, "verdictDish");
            Scribe_Values.Look(ref verdictDay, "verdictDay", -1);
            Scribe_Values.Look(ref verdictUsed, "verdictUsed");
            Scribe_Values.Look(ref lastPlatesDay, "lastPlatesDay", -1);
            Scribe_Values.Look(ref lastPlatesEaten, "lastPlatesEaten");
            Scribe_Values.Look(ref cardsSent, "cardsSent");
            Scribe_References.Look(ref cancelGuest, "cancelGuest");
            Scribe_Values.Look(ref standInDay, "standInDay", -1);
            Scribe_Values.Look(ref standIns, "standIns");
            Scribe_Values.Look(ref standInCalled, "standInCalled");
            Scribe_Values.Look(ref stoolDay, "stoolDay", -1);
            Scribe_Values.Look(ref stoolSaves, "stoolSaves");
            Scribe_Values.Look(ref sentBy, "sentBy");
            Scribe_Values.Look(ref sentName, "sentName");
            Scribe_Values.Look(ref sentCount, "sentCount");
            Scribe_Values.Look(ref heldLate, "heldLate");
            Scribe_Values.Look(ref confirmDay, "confirmDay", -1);
            Scribe_Values.Look(ref confirmed, "confirmed");
            Scribe_Values.Look(ref gaveUntil, "gaveUntil");
            Scribe_Values.Look(ref takeDeposit, "takeDeposit");
            Scribe_Values.Look(ref rota, "rota");
            Scribe_Values.Look(ref regularsCorner, "regularsCorner");
            Scribe_Values.Look(ref hostPlate, "hostPlate");
            Scribe_Values.Look(ref setOut, "setOut", true);
            Scribe_Values.Look(ref setOutDay, "setOutDay", -1);
            Scribe_Values.Look(ref setAskDay, "setAskDay", -1);
            Scribe_Values.Look(ref realJar, "realJar");
            Scribe_Values.Look(ref bowlDay, "bowlDay", -1);
            Scribe_Values.Look(ref bowlFeeds, "bowlFeeds");
            Scribe_Values.Look(ref coinMade, "coinMade");
            Scribe_Values.Look(ref coinSeason, "coinSeason", -1);
            Scribe_Values.Look(ref kittens, "kittens");
            Scribe_Values.Look(ref fiveTick, "fiveTick", -999999);
            Scribe_Values.Look(ref drinkDay, "drinkDay", -1);
            Scribe_Values.Look(ref hostPlateDay, "hostPlateDay", -1);
            Scribe_Collections.Look(ref shiftIds, "shiftIds", LookMode.Value);
            Scribe_Collections.Look(ref shiftRuns, "shiftRuns", LookMode.Value);
            Scribe_Collections.Look(ref shiftDays, "shiftDays", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && (shiftIds == null || shiftRuns == null || shiftDays == null || shiftRuns.Count != shiftIds.Count || shiftDays.Count != shiftIds.Count))
            {
                shiftIds = new List<int>(); shiftRuns = new List<int>(); shiftDays = new List<int>();
            }
            Scribe_Values.Look(ref bookWish, "bookWish");
            Scribe_Values.Look(ref bookingsCalled, "bookingsCalled");
            Scribe_References.Look(ref patterHost, "patterHost");
            Scribe_References.Look(ref standIn, "standIn");
            Scribe_References.Look(ref wornWho, "wornWho");
            Scribe_Values.Look(ref rushDay, "rushDay", -1);
            Scribe_Values.Look(ref rushCount, "rushCount");
            Scribe_Values.Look(ref rushTotal, "rushTotal");
            Scribe_Values.Look(ref reopenDay, "reopenDay", -1);
            Scribe_Values.Look(ref reopenTold, "reopenTold");
            Scribe_Values.Look(ref oldPlace, "oldPlace");
            Scribe_References.Look(ref branchOf, "branchOf");
            Scribe_Values.Look(ref toldStayed, "toldStayed");
            Scribe_Values.Look(ref toldLeft, "toldLeft");
            Scribe_Values.Look(ref wornDay, "wornDay", -1);
            Scribe_Values.Look(ref tallyDay, "tallyDay", -1);
            Scribe_Values.Look(ref tallyHost, "tallyHost");
            Scribe_Values.Look(ref tallySecond, "tallySecond");
            Scribe_References.Look(ref tallyA, "tallyA");
            Scribe_References.Look(ref tallyB, "tallyB");
            Scribe_Values.Look(ref catWelcome, "catWelcome", true);
            Scribe_Values.Look(ref nextInspection, "nextInspection");
            Scribe_Values.Look(ref cleanBills, "cleanBills");
            Scribe_Values.Look(ref cleanRun, "cleanRun");
            Scribe_Values.Look(ref certGiven, "certGiven");
            Scribe_Values.Look(ref inspectionWarned, "inspectionWarned");
            Scribe_Values.Look(ref cleanNow, "cleanNow");
            Scribe_Values.Look(ref lastOrdersDay, "lastOrdersDay", -1);
            Scribe_Values.Look(ref openHour, "openHour", 10);
            Scribe_Defs.Look(ref setA, "setA");
            Scribe_Defs.Look(ref talkDef, "talkDef");
            Scribe_Values.Look(ref talkUntil, "talkUntil");
            Scribe_Values.Look(ref illUntil, "illUntil");
            Scribe_References.Look(ref illFaction, "illFaction");
            Scribe_Values.Look(ref talkDay, "talkDay", -1);
            Scribe_Values.Look(ref talkBig, "talkBig");
            Scribe_Values.Look(ref soldDay, "soldDay", -1);
            Scribe_Values.Look(ref holdFestival, "holdFestival", true);
            Scribe_Values.Look(ref teaCeremony, "teaCeremony", true);
            Scribe_Values.Look(ref keepMatcha, "keepMatcha");
            Scribe_Values.Look(ref loyaltyCard, "loyaltyCard", true);
            Scribe_Values.Look(ref standing, "standing");
            Scribe_Values.Look(ref standingDay, "standingDay", -1);
            Scribe_Values.Look(ref lastDay, "lastDay", -1);
            Scribe_Collections.Look(ref lastDefs, "lastDefs", LookMode.Def);
            Scribe_Collections.Look(ref lastCounts, "lastCounts", LookMode.Value);
            Scribe_Collections.Look(ref parDefs, "parDefs", LookMode.Def);
            Scribe_Collections.Look(ref parN, "parN", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (lastDefs == null) lastDefs = new List<ThingDef>();
                if (lastCounts == null) lastCounts = new List<int>();
                if (parDefs == null) parDefs = new List<ThingDef>();
                if (parN == null) parN = new List<int>();
                // a dish whose def is gone takes its number with it, so the lists stay in step
                for (int z = lastDefs.Count - 1; z >= 0; z--) if (lastDefs[z] == null && z < lastCounts.Count) lastCounts.RemoveAt(z);
                for (int z = parDefs.Count - 1; z >= 0; z--) if (parDefs[z] == null) { parDefs.RemoveAt(z); if (z < parN.Count) parN.RemoveAt(z); }
                while (parN.Count > parDefs.Count) parN.RemoveAt(parN.Count - 1);
                while (parN.Count < parDefs.Count) parN.Add(1);
                lastDefs.RemoveAll(delegate(ThingDef x) { return x == null; });
                while (lastCounts.Count > lastDefs.Count) lastCounts.RemoveAt(lastCounts.Count - 1);
                while (lastCounts.Count < lastDefs.Count) lastCounts.Add(1);
            }
            Scribe_Values.Look(ref festivalDay, "festivalDay", -1);
            Scribe_Values.Look(ref festivalPlates, "festivalPlates");
            Scribe_Values.Look(ref festivalStage, "festivalStage");
            Scribe_Values.Look(ref fireworks, "fireworks");
            Scribe_Values.Look(ref whiteWorks, "whiteWorks");
            Scribe_Values.Look(ref stallAt, "stallAt");
            Scribe_Values.Look(ref stallSold, "stallSold");
            Scribe_Values.Look(ref stallSilver, "stallSilver");
            Scribe_Values.Look(ref festivalStars, "festivalStars");
            Scribe_Values.Look(ref houseToday, "houseToday");
            Scribe_Values.Look(ref dayFishToday, "dayFishToday");
            Scribe_Values.Look(ref soldOutDay, "soldOutDay", -1);
            Scribe_Defs.Look(ref setB, "setB");
            Scribe_Values.Look(ref setsSold, "setsSold");
            Scribe_Values.Look(ref closeHour, "closeHour", 22);
            Scribe_References.Look(ref cat, "barCat");
            Scribe_Values.Look(ref catDay, "catDay", -1);
            Scribe_Values.Look(ref nextCat, "nextCat");
            Scribe_Collections.Look(ref hostServed, "hostServed", LookMode.Reference);
            Scribe_Collections.Look(ref standServed, "standServed", LookMode.Reference);
            Scribe_Collections.Look(ref bothKnown, "bothKnown", LookMode.Reference);
            Scribe_References.Look(ref bothSecond, "bothSecond");
            if (Scribe.mode == LoadSaveMode.PostLoadInit && bothKnown == null) bothKnown = new List<Pawn>();
            Scribe_Collections.Look(ref standTimes, "standTimes", LookMode.Value);
            Scribe_Collections.Look(ref hostTimes, "hostTimes", LookMode.Value);
            Scribe_Collections.Look(ref queue, "queue", LookMode.Reference);
            Scribe_Collections.Look(ref queued, "queued", LookMode.Value);
            Scribe_Values.Look(ref benchCups, "benchCups");
            Scribe_Values.Look(ref queueDay, "queueDay", -1);
            Scribe_Values.Look(ref banquetStage, "banquetStage");
            Scribe_Values.Look(ref banquetUntil, "banquetUntil");
            Scribe_Values.Look(ref banquetAt, "banquetAt");
            Scribe_Values.Look(ref banquetPer, "banquetPer");
            Scribe_Values.Look(ref banquetPay, "banquetPay");
            Scribe_Values.Look(ref banquetPlates, "banquetPlates");
            Scribe_Values.Look(ref banquetStars, "banquetStars");
            Scribe_Values.Look(ref nextBanquet, "nextBanquet");
            Scribe_Values.Look(ref patronName, "patronName");
            Scribe_References.Look(ref patronPawn, "patronPawn");
            Scribe_Values.Look(ref hadPatronSeat, "hadPatronSeat");
            Scribe_Values.Look(ref chairSlight, "chairSlight");
            Scribe_Values.Look(ref screenHid, "screenHid");
            Scribe_Values.Look(ref pairsSeated, "pairsSeated");
            Scribe_Values.Look(ref cakeShownDay, "cakeShownDay", -1);
            Scribe_Values.Look(ref nextPatronLetter, "nextPatronLetter");
            Scribe_Values.Look(ref patronFishUntil, "patronFishUntil");
            Scribe_Values.Look(ref patronFishN, "patronFishN");
            Scribe_Values.Look(ref patronFriendUntil, "patronFriendUntil");
            Scribe_Defs.Look(ref patronFish, "patronFish");
            Scribe_Values.Look(ref screenHidDay, "screenHidDay", -1);
            Scribe_Values.Look(ref weddingStage, "weddingStage");
            Scribe_Values.Look(ref weddingDay, "weddingDay", -1);
            Scribe_Values.Look(ref weddingGuests, "weddingGuests");
            Scribe_Values.Look(ref weddingServed, "weddingServed");
            Scribe_Values.Look(ref nextWedding, "nextWedding", -1);
            Scribe_Values.Look(ref weddingStars, "weddingStars");
            Scribe_Values.Look(ref weddingCake, "weddingCake");
            Scribe_Values.Look(ref patronEvenings, "patronEvenings");
            Scribe_Defs.Look(ref banquetFish, "banquetFish");
            Scribe_Values.Look(ref banquetDrinks, "banquetDrinks");
            Scribe_Values.Look(ref banquetFishPlates, "banquetFishPlates");
            Scribe_Values.Look(ref banquetDry, "banquetDry");
            Scribe_Collections.Look(ref banquetStyles, "banquetStyles", LookMode.Value);
            Scribe_Collections.Look(ref banquetDone, "banquetDone", LookMode.Value);
            Scribe_Collections.Look(ref dayTakings, "dayTakings", LookMode.Value);
            Scribe_Values.Look(ref takingsDay, "takingsDay", -1);
            Scribe_Collections.Look(ref soldDefs, "soldDefs", LookMode.Def);
            Scribe_Collections.Look(ref soldCounts, "soldCounts", LookMode.Value);
            Scribe_Collections.Look(ref tasteAsked, "tasteAsked", LookMode.Value);
            Scribe_Collections.Look(ref tasteUnmet, "tasteUnmet", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (seats == null) seats = new List<Pawn>();
                if (queue == null) queue = new List<Pawn>();
                if (queued == null) queued = new List<int>();
                queue.RemoveAll(delegate(Pawn p) { return p == null; });
                while (queued.Count < queue.Count) queued.Add(0);
                while (queued.Count > queue.Count) queued.RemoveAt(queued.Count - 1);
                if (lastReviews == null) lastReviews = new List<string>();
                if (offMenu == null) offMenu = new List<ThingDef>();
                if (dayTakings == null) dayTakings = new List<int>();
                if (soldDefs == null) soldDefs = new List<ThingDef>();
                if (soldCounts == null) soldCounts = new List<int>();
                if (tasteAsked == null) tasteAsked = new List<int>();
                if (tasteUnmet == null) tasteUnmet = new List<int>();
                if (banquetStyles == null) banquetStyles = new List<int>();
                if (banquetDone == null) banquetDone = new List<int>();
                while (banquetDone.Count < banquetStyles.Count) banquetDone.Add(0);
                if (banquetStage != 0 && banquetStyles.Count == 0) banquetStage = 0;
                // a dish whose mod has gone leaves a hole: close it
                for (int i = soldDefs.Count - 1; i >= 0; i--)
                    if (soldDefs[i] == null || i >= soldCounts.Count) { soldDefs.RemoveAt(i); if (i < soldCounts.Count) soldCounts.RemoveAt(i); }
                offMenu.RemoveAll(delegate(ThingDef d) { return d == null; });
                if (markup < 0.5f || markup > 3f) markup = 1f;
                if (happyMarkup < 0.5f || happyMarkup > 1f) happyMarkup = 0.8f;
                happyStart = Mathf.Clamp(happyStart, openHour, closeHour - 1);
                happyLength = Mathf.Clamp(happyLength, 0, 4);
            }
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            if (!respawningAfterLoad)
            {
                int now = Find.TickManager.TicksGame;
                nextDiners = now + Day + Rand.Range(0, Day);
                nextRequest = now + 3 * Day;
                try { OpenForGraduate(map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a graduate's own bar: " + e, 81223439); }
            }
        }

        // ---- graduation
        public const int GraduateAt = 10;

        void Graduate()
        {
            if (apprentice == null || covering || lateOn || reputation < 20f || apprentice.skills == null) return;
            if (apprentice.skills.GetSkill(SkillDefOf.Social).Level < GraduateAt) return;
            BarWorld w = BarWorld.Get;
            if (w == null) return;
            if (w.graduated == null) w.graduated = new List<Pawn>();
            if (w.graduate != null && (w.graduate.Dead || w.graduate.Destroyed || w.graduate.Faction != Faction.OfPlayer)) w.graduate = null;
            if (w.graduate != null || w.graduated.Contains(apprentice)) return;
            w.graduated.Add(apprentice);
            w.graduate = apprentice;
            w.graduateTeacher = host;
            w.graduateHouse = barName.NullOrEmpty() ? null : barName;
            w.graduateRep = Mathf.Round(reputation * 0.5f);
            Find.LetterStack.ReceiveLetter("An apprentice is ready",
                apprentice.LabelShort + " has learned what " + Label + " has to teach (Social " + GraduateAt + "), and " + (host == null ? "the host" : host.LabelShort) + " says they are ready for a bar of their own.\n\nBuild another sushi bar, of either length. When it is finished it opens with " + apprentice.LabelShort + " as its host and a reputation of " + w.graduateRep.ToString("0") + ", half of this one's, and " + Label + " will want a new apprentice. There is no hurry: the offer stands until a bar is built.",
                LetterDefOf.PositiveEvent, new LookTargets(apprentice));
        }

        // This bar has just been finished: if a graduate is waiting for one, it is theirs.
        void OpenForGraduate(Map map)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.graduate == null || host != null) return;
            Pawn g = w.graduate;
            if (g.Dead || g.Destroyed || g.Faction != Faction.OfPlayer) { w.graduate = null; return; }
            if (!g.Spawned || g.Map != map) return;
            foreach (Building_SushiBar other in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (other == null || other == this) continue;
                if (other.apprentice == g) { other.apprentice = null; other.covering = false; other.lateOn = false; }
                if (other.host == g) other.host = null;
            }
            host = g;
            reputation = Mathf.Clamp(w.graduateRep, 0f, 100f);
            teacher = w.graduateTeacher; teacherHouse = w.graduateHouse; lineageLeft = teacher == null ? 0 : 10;
            try
            {
                // TEACHER'S KNIFE
                if (teacher != null && !teacher.Dead)
                {
                    Thing knife = CompTeachersKnife.Give(teacher, InteractionCell, map);
                    if (knife != null) Messages.Message(teacher.LabelShort + " has handed " + g.LabelShort + " a knife of their own for the new bar. Keep it within reach of " + Label + ": every plate is the better for it.", new LookTargets(knife), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the teacher's knife: " + e, 81223690); }
            w.graduateTeacher = null; w.graduateHouse = null;
            w.graduate = null;
            Find.LetterStack.ReceiveLetter(g.LabelShort + "'s own bar", g.LabelShort + " has a bar of their own. It opens with a reputation of " + reputation.ToString("0") + ", because people know who taught them. Give it a name and a stock of its own.", LetterDefOf.PositiveEvent, new LookTargets(this));
        }

        // ---- where things are
        public const float LongBarName = 50f;
        public int SeatCount { get { return Mathf.Max(3, Mathf.Max(def.size.x, def.size.z)); } }

        public IntVec3 SeatCell(int i)
        {
            int n = 0;
            foreach (IntVec3 c in this.OccupiedRect())
            {
                if (n == i) return c + Rotation.FacingCell;
                n++;
            }
            return IntVec3.Invalid;
        }

        void FitSeats()
        {
            while (seats.Count < SeatCount) seats.Add(null);
        }

        bool SeatFree(int i)
        {
            FitSeats();
            if (seats[i] != null) return false;
            IntVec3 c = SeatCell(i);
            return c.IsValid && c.InBounds(Map) && c.Walkable(Map);        // a stool is walkable, not standable
        }

        int SeatedCount()
        {
            int n = 0;
            if (!Spawned) return 0;
            for (int i = 0; i < SeatCount; i++) if (BarProgress.SeatAt(Map, SeatCell(i))) n++;
            return n;
        }

        // MOVE THE HOUSE: the bars on this map whose house could be moved here.
        List<Building_SushiBar> OlderBars()
        {
            var list = new List<Building_SushiBar>();
            if (!Spawned || served > 0) return list;
            foreach (Building_SushiBar b in Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                if (b != null && b != this && b.Spawned && b.served > 0) list.Add(b);
            return list;
        }

        void MoveHouseFrom(Building_SushiBar old)
        {
            if (old == null || !old.Spawned || old == this) return;
            if (old.AnySeated || old.queue.Count > 0)
            {
                Messages.Message("Somebody is sitting or queueing at " + old.Label + ". Move the house when it is empty.", new LookTargets(old), MessageTypeDefOf.RejectInput, false);
                return;
            }
            string was = old.Label;
            bool late = old.Map != null && GenLocalDate.HourOfDay(old.Map) >= old.closeHour;
            System.Reflection.FieldInfo[] fields = typeof(Building_SushiBar).GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly);
            for (int i = 0; i < fields.Length; i++)
            {
                System.Reflection.FieldInfo f = fields[i];
                if (f.IsInitOnly || f.IsLiteral) continue;
                if (f.Name == "seats" || f.Name == "queue" || f.Name == "queued" || f.Name == "queueTea" || f.Name == "queueSnack") continue;
                f.SetValue(this, f.GetValue(old));
            }
            reopenDay = GenDate.DaysPassed + (late ? 1 : 0); reopenTold = false; oldPlace = "the old place";        // REOPENING NIGHT
            // BRANCH, NOT MOVE: the old bar's branches follow the house
            List<Building_SushiBar> its = old.Branches();
            for (int i = 0; i < its.Count; i++) its[i].branchOf = this;
            if (branchOf == this) branchOf = null;
            // the old bar still points at the same lists, which is harmless: it is taken down now and never ticks again
            old.Destroy(DestroyMode.Deconstruct);
            Messages.Message("The house has moved: " + Label + " carries on where " + was + " left off, with its name, its host, its reputation and its book.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // QUEUE NUMBER: about how many ticks the one at this place in the line (0 is first) has still to wait.
        public int QueueWait(int place)
        {
            int free = 0;
            for (int i = 0; i < seats.Count; i++) if (seats[i] == null) free++;
            if (place < free) return 0;
            return ((place - free) / Mathf.Max(1, SeatCount) + 1) * 750;
        }

        public int PatienceAt(IntVec3 seat)
        {
            int p = BarProgress.SeatAt(Map, seat) ? Patience * 3 / 2 : Patience;
            if (MusicNow) p = p * (100 + MusicPct) / 100;
            if (LeviathanSea.OmenOver(Map)) p /= 2;       // THE OMEN ON THE BOARD (Leviathan.cs): the wail has been heard
            if (FishGlowing) p = p * 4 / 3;       // THE FISH THAT ORDERS
            try { if (ChoirOn) p = p * 5 / 4; }        // EEL CHOIR
            catch (Exception) { }
            try { if (ChimeOn) p = p * 6 / 5; }        // THE CHIME RINGS
            catch (Exception) { }
            try { if (FollowedToday() != null) p = p * 5 / 4; }       // THE COOK'S FOLLOWING
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cook's following: " + e, 81223742); }
            return p;
        }

        public bool AnySeated
        {
            get
            {
                for (int i = 0; i < seats.Count; i++) if (seats[i] != null) return true;
                return false;
            }
        }

        public List<Thing> Stock()
        {
            var list = new List<Thing>();
            Map map = Map;
            ThingDef gone = LimitGone && !BanquetOn ? limitDef : null;       // the limited dish, once the day's run is sold
            foreach (IntVec3 c in GenRadial.RadialCellsAround(Position, StockRadius, true))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int i = 0; i < here.Count; i++)
                {
                    Thing t = here[i];
                    if (t != null && Dishes.IsDish(t.def) && t.def.defName != CakeName && t.def != gone && !t.IsForbidden(Faction.OfPlayer) && !offMenu.Contains(t.def)) list.Add(t);
                }
            }
            return list;
        }

        // The first bottle of sake in reach, if the bar pours it.
        public Thing Sake() { return pourSake && !DrinkOff(BarDrinks.Sake) ? InReach("OS_Sake") : null; }

        // the bar's own pot, or Brewing Expanded's tea (Integration.cs)
        public Thing Tea()
        {
            if (!pourTea) return null;
            Thing pot = InReach("OS_TeaPot");
            for (int i = 0; pot == null && i < VEIntegration.TeaFallbacks.Length; i++) pot = InReach(VEIntegration.TeaFallbacks[i]);
            return pot;
        }

        // THE BAR POURS EVERYTHING (Integration.cs): the kinds of drink the menu has struck off, and how many of each
        // have been poured (by BarDrinks kind).
        public List<int> offDrinks = new List<int>();
        public List<int> drinksPoured = new List<int>();
        public bool DrinkOff(int kind) { return offDrinks != null && offDrinks.Contains(kind); }
        public void Poured(int kind)
        {
            if (kind < 0) return;
            if (drinksPoured == null) drinksPoured = new List<int>();
            while (drinksPoured.Count <= kind) drinksPoured.Add(0);
            drinksPoured[kind]++;
        }
        public int PouredOf(int kind) { return drinksPoured == null || kind < 0 || kind >= drinksPoured.Count ? 0 : drinksPoured[kind]; }

        // The first set of wasabi and soy in reach, if the bar sets them out.
        public Thing Condiments() { return setCondiments ? InReach("OS_CondimentSet") : null; }

        // What goes beside a dish of this style, if the bar sets sides out and has one; how the review puts it.
        static readonly string[] sideDef = { null, "OS_CondimentSet", "OS_Garnish_Radish", "OS_Garnish_Citron", "OS_Garnish_Scallion", null };
        static readonly string[] sideSaid = { null, "with wasabi and soy", "with grated radish", "with a cut citron", "with fresh scallion", null };

        public Thing Side(int style, out string said)
        {
            said = null;
            if (!setCondiments || style < 0 || style >= sideDef.Length || sideDef[style] == null) return null;
            if (style == 1)
            {
                // aged soy first (SoyCask.cs)
                Thing fine = InReach(Building_SoyCask.AgedSetName);
                if (fine != null) { said = "with wasabi and soy aged a season in the cask"; return fine; }
                Thing dust = keepMatcha ? null : InReach(MatchaName);      // MATCHA FOR THE CEREMONY ONLY
                if (dust != null) { said = "with a dusting of matcha"; return dust; }
            }
            said = sideSaid[style];
            Thing side = InReach(sideDef[style]);
            if (side == null && style == 1)
            {
                // VE Sushi's wasabi paste or soy sauce, when there is no set (Integration.cs)
                for (int i = 0; side == null && i < VEIntegration.SideFallbacks.Length; i++) side = InReach(VEIntegration.SideFallbacks[i]);
                if (side != null) said = side.def.defName.Contains("Wasabi") ? "with wasabi paste" : "with soy sauce";
            }
            return side;
        }

        // SPECIMEN OF THE DAY: a raw fish of the day's kind, prize or legendary, lying in reach; or null.
        Thing SpecimenOfDay()
        {
            ThingDef day = BarProgress.FishOfDay;
            if (!Spawned || day == null) return null;
            List<Thing> all = Map.listerThings.ThingsOfDef(day);
            Thing best = null; int bestGrade = FishGrade.Prize - 1;
            for (int i = 0; i < all.Count; i++)
            {
                Thing t = all[i];
                if (t == null || !t.Spawned || t.IsForbidden(Faction.OfPlayer) || !t.Position.InHorDistOf(Position, StockRadius)) continue;
                CompFishGrade c = t.TryGetComp<CompFishGrade>();
                if (c != null && c.grade > bestGrade) { best = t; bestGrade = c.grade; }
            }
            return best;
        }

        // THE COMPLAINT BOOK: a one-star review is written down, and the third of a kind in a season called out.
        void Complain(Pawn diner, ThingDef dish, string why)
        {
            if (complaints == null) { complaints = new List<string>(); complaintCauses = new List<string>(); complaintDays = new List<int>(); }
            string text = why ?? "";
            string cause = "the dish";
            if (text.Contains("wait")) cause = "the wait";
            else if (text.Contains("though they wanted") || text.Contains("had asked for") || text.Contains("had come for")) cause = "not what they wanted";
            else if (text.Contains("sharp with them")) cause = "the host's manner";
            int day = GenDate.DaysPassed;
            complaints.Add("Day " + (day + 1) + ": " + (diner == null ? "a diner" : diner.LabelShort) + ", " + (dish == null ? "a plate" : dish.label) + ": " + cause + ".");
            complaintCauses.Add(cause); complaintDays.Add(day);
            while (complaints.Count > 30) { complaints.RemoveAt(0); complaintCauses.RemoveAt(0); complaintDays.RemoveAt(0); }
            int same = 0;
            for (int i = 0; i < complaintCauses.Count; i++) if (complaintCauses[i] == cause && day - complaintDays[i] < 15) same++;
            if (same != 3) return;
            string mend = cause == "the wait" ? "More cooked stock in reach, a second pair of hands, or fewer seats would shorten it."
                : cause == "not what they wanted" ? "A wider board would help: more kinds of dish in stock, and what booked parties asked for."
                : cause == "the host's manner" ? "Another host, or tea for this one before opening, would help."
                : "Better fish, a better cook, or fresher stock would help.";
            Messages.Message("The complaint book at " + Label + " has three entries this season with the same cause: " + cause + ". " + mend, new LookTargets(this), MessageTypeDefOf.CautionInput, false);
        }

        public List<string> ComplaintLines()
        {
            var lines = new List<string>();
            if (complaints == null || complaints.Count == 0) return lines;
            int day = GenDate.DaysPassed;
            var causes = new List<string>(); var counts = new List<int>();
            for (int i = 0; i < complaintCauses.Count; i++)
            {
                if (day - complaintDays[i] >= 15) continue;
                int at = causes.IndexOf(complaintCauses[i]);
                if (at < 0) { causes.Add(complaintCauses[i]); counts.Add(1); } else counts[at]++;
            }
            string tally = "";
            for (int i = 0; i < causes.Count; i++) tally += (tally.Length > 0 ? ", " : "") + causes[i] + " " + counts[i] + (counts[i] >= 3 ? " (!)" : "");
            lines.Add("One-star reviews this season: " + (tally.Length == 0 ? "none" : tally) + ". " + complaints.Count + " kept in all.");
            for (int i = complaints.Count - 1; i >= 0 && i >= complaints.Count - 6; i--) lines.Add(complaints[i]);
            return lines;
        }

        // AN APOLOGY IN PERSON: the host goes to town; and, half a day on, is back.
        void Apologise()
        {
            if (!IllTalk || host == null || apologyHost != null) return;
            Pawn gone = host;
            string town = illFaction != null ? illFaction.Name : "town";
            illUntil = 0; illFaction = null;
            apologyHost = gone; apologyUntil = Find.TickManager.TicksGame + 30000;
            host = null;
            Messages.Message(gone.LabelShort + " has gone to say sorry in person to " + town + " for the plate that was complained of. The bad talk has stopped. " + Label + " has no host for half a day" + (apprentice != null ? ": " + apprentice.LabelShort + " covers." : "."), new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
        }

        void ApologyBack(int now)
        {
            if (apologyHost == null || now < apologyUntil) return;
            Pawn back = apologyHost;
            apologyHost = null; apologyUntil = 0;
            if (back.Dead || back.Destroyed || back.Faction != Faction.OfPlayer) return;
            if (host != null && host != back)
            {
                if (apprentice == null) apprentice = host;        // whoever covered steps down again
                covering = false;
            }
            host = back;
            Messages.Message(back.LabelShort + " is back behind the counter at " + Label + ", the apology made.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        Thing InReach(string defName)
        {
            if (!Spawned) return null;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (def == null) return null;
            List<Thing> all = Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                Thing t = all[i];
                if (t != null && t.Spawned && !t.IsForbidden(Faction.OfPlayer) && t.Position.InHorDistOf(Position, StockRadius)) return t;
            }
            return null;
        }

        // ---- the host
        public bool HostAvailable
        {
            get
            {
                if (host == null || host.Dead || !host.Spawned || host.Map != Map || host.Downed || host.Drafted || host.InMentalState) return false;
                if (!host.Awake()) return false;
                if (host.needs != null && host.needs.food != null && host.needs.food.Starving) return false;
                return true;
            }
        }

        public bool HostAtPost
        {
            get { return HostAvailable && host.Position.InHorDistOf(InteractionCell, 2.9f); }
        }

        // How much the house dish's price is lifted just now.
        public float HouseFactor { get { return 1f + 0.02f * Mathf.Min(HouseMost, houseStreak); } }

        public void SetHouse(ThingDef d)
        {
            if (d == house) return;
            house = d;
            houseStreak = 0;
            houseDay = Spawned ? GenLocalDate.DayOfYear(Map) : -1;
        }

        // Once a day, the first time the bar is open and tended: a house dish that is not there costs half its streak.
        void HouseCheck(List<Thing> stock)
        {
            if (house == null) return;
            int day = GenLocalDate.DayOfYear(Map);
            if (day == houseDay) return;
            houseDay = day;
            for (int i = 0; i < stock.Count; i++) if (stock[i].def == house) return;
            if (houseStreak <= 0) return;
            houseStreak /= 2;
            Messages.Message(Label + " opened without its dish of the house, " + house.label + ". Its streak has fallen to " + houseStreak + ".", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
        }

        public bool HappyNow
        {
            get
            {
                if (happyLength <= 0 || BanquetOn || !Spawned) return false;
                int h = GenLocalDate.HourOfDay(Map);
                return h >= happyStart && h < Mathf.Min(closeHour, happyStart + happyLength);
            }
        }

        // What a plate is charged at just now.
        public float PriceNow { get { return HappyNow ? happyMarkup : markup; } }

        public bool Hours
        {
            get { if (devAllHours) return true; if (DayOffToday) return false; int h = GenLocalDate.HourOfDay(Map); return (h >= openHour && h < closeHour) || LateShiftNow; }
        }

        // ---- DEV ACTIONS (Debug actions menu > Open Seas > "Sushi bar: ..."): skip the waiting, to see the bar work.
        // They act on the selected sushi bar, or the first one on the map. Nothing here is saved but what the bar
        // itself would save.
        public static bool devAllHours;

        static Building_SushiBar DevBar()
        {
            Building_SushiBar b = Find.Selector.SingleSelectedThing as Building_SushiBar;
            if (b != null) return b;
            Map map = Find.CurrentMap;
            if (map != null)
                foreach (Building_SushiBar x in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>()) return x;
            Messages.Message("There is no sushi bar on this map.", MessageTypeDefOf.RejectInput, false);
            return null;
        }

        static void DevHost(Building_SushiBar b)
        {
            if (b.host != null) return;
            foreach (Pawn p in b.Map.mapPawns.FreeColonistsSpawned)
                if (!p.Downed && b.apprentice != p) { b.host = p; Messages.Message(p.LabelShort + " is the host now.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false); return; }
        }

        [DebugAction("Open Seas", "Sushi bar: get it running (host, open, all hours, set out)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevRunning()
        {
            Building_SushiBar b = DevBar(); if (b == null) return;
            DevHost(b);
            b.open = true;
            devAllHours = true;
            b.setOutDay = GenDate.DaysPassed;
            if (b.reputation < 5f) b.reputation = 5f;
            b.nextDiners = 0;
            Messages.Message(b.Label + " is open around the clock (until the game is restarted), set out, with " + (b.host == null ? "NO host" : b.host.LabelShort + " as host") + ".", new LookTargets(b), MessageTypeDefOf.NeutralEvent, false);
        }

        [DebugAction("Open Seas", "Sushi bar: normal opening hours again", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevHoursOff() { devAllHours = false; Messages.Message("The bars keep their own hours again.", MessageTypeDefOf.NeutralEvent, false); }

        [DebugAction("Open Seas", "Sushi bar: stock the ring (16 dishes, mixed qualities)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevStock()
        {
            Building_SushiBar b = DevBar(); if (b == null) return;
            var defs = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (!Dishes.IsDish(d)) continue;
                CompProperties_Dish props = d.GetCompProperties<CompProperties_Dish>();
                if (props != null && props.signature) continue;
                defs.Add(d);
            }
            if (defs.Count == 0) return;
            for (int i = 0; i < 16; i++)
            {
                Thing t = ThingMaker.MakeThing(defs.RandomElement());
                CompQuality cq = t.TryGetComp<CompQuality>();
                if (cq != null) cq.SetQuality((QualityCategory)Rand.RangeInclusive(2, 6), ArtGenerationContext.Colony);
                CompDish cd = t.TryGetComp<CompDish>();
                if (cd != null) { cd.grade = Rand.RangeInclusive(FishGrade.Common, FishGrade.Legendary); cd.age = 0f; }
                GenPlace.TryPlaceThing(t, b.Position, b.Map, ThingPlaceMode.Near);
            }
            Messages.Message("Sixteen dishes are set down by " + b.Label + ".", new LookTargets(b), MessageTypeDefOf.NeutralEvent, false);
        }

        [DebugAction("Open Seas", "Sushi bar: visitors arrive now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevVisitors()
        {
            Building_SushiBar b = DevBar(); if (b == null) return;
            bool came = b.Invite();
            Messages.Message(came ? "Visitors are on their way to " + b.Label + "." : "No visitors could be sent (no faction to send them, or no way in).", new LookTargets(b), came ? MessageTypeDefOf.NeutralEvent : MessageTypeDefOf.RejectInput, false);
        }

        [DebugAction("Open Seas", "Sushi bar: seat visitors now (every free seat)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevSeat()
        {
            Building_SushiBar b = DevBar(); if (b == null) return;
            int n = 0;
            for (int i = 0; i < b.SeatCount; i++)
            {
                if (!b.SeatFree(i)) continue;
                Pawn guest = BarMap.Of(b.Map).PickGuest(b, b.SeatCell(i));
                if (guest == null) break;
                b.Seat(guest, i);
                n++;
            }
            Messages.Message(n > 0 ? n + " visitors are going to sit down at " + b.Label + "." : "Nobody to seat: use \"visitors arrive now\" first, and wait for them to come onto the map.", new LookTargets(b), n > 0 ? MessageTypeDefOf.NeutralEvent : MessageTypeDefOf.RejectInput, false);
        }

        [DebugAction("Open Seas", "Sushi bar: reputation +25", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevRep()
        {
            Building_SushiBar b = DevBar(); if (b == null) return;
            b.reputation = Mathf.Min(100f, b.reputation + 25f);
            Messages.Message(b.Label + ": reputation " + b.reputation.ToString("0") + ".", new LookTargets(b), MessageTypeDefOf.NeutralEvent, false);
        }

        [DebugAction("Open Seas", "Sushi bar: a dish request now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevRequest()
        {
            Building_SushiBar b = DevBar(); if (b == null) return;
            DevHost(b);
            b.open = true;
            if (b.reputation < 15f) b.reputation = 15f;
            b.nextRequest = 0;
            Messages.Message("A request comes for " + b.Label + " within a few seconds.", new LookTargets(b), MessageTypeDefOf.NeutralEvent, false);
        }

        [DebugAction("Open Seas", "Sushi bar: the critic comes now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevCritic()
        {
            Building_SushiBar b = DevBar(); if (b == null) return;
            BarWorld w = BarWorld.Get;
            if (w == null) return;
            if (b.reputation < 60f) b.reputation = 60f;
            w.nextCritic = 1;
            if (BarMap.Of(b.Map).GuestCount() == 0) b.Invite();
            Messages.Message("The critic is picked from the visitors as soon as the bar is open, stocked and has visitors about.", new LookTargets(b), MessageTypeDefOf.NeutralEvent, false);
        }

        [DebugAction("Open Seas", "Sushi bar: +25 plates served (unlocks recipes)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevPlates()
        {
            Building_SushiBar b = DevBar(); if (b == null) return;
            for (int i = 0; i < 25; i++) BarProgress.Served(b);
            BarWorld w = BarWorld.Get;
            Messages.Message("Plates served, all bars: " + (w == null ? 0 : w.plates) + ".", new LookTargets(b), MessageTypeDefOf.NeutralEvent, false);
        }

        [DebugAction("Open Seas", "Sea specialty at the mouse (random dish and meat quality)", false, false, false, false, false, 0, false, actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevSpecialty()
        {
            Map map = Find.CurrentMap;
            IntVec3 c = UI.MouseCell();
            if (map == null || !c.InBounds(map)) return;
            var defs = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading) if (Specialties.Is(d)) defs.Add(d);
            if (defs.Count == 0) return;
            Thing t = ThingMaker.MakeThing(defs.RandomElement());
            CompQuality cq = t.TryGetComp<CompQuality>();
            if (cq != null) cq.SetQuality((QualityCategory)Rand.RangeInclusive(0, 6), ArtGenerationContext.Colony);
            CompDish cd = t.TryGetComp<CompDish>();
            if (cd != null) cd.grade = Rand.RangeInclusive(FishGrade.Common, FishGrade.Legendary);
            GenPlace.TryPlaceThing(t, c, map, ThingPlaceMode.Near);
        }

        // ---- the late shift
        public const int LateShiftEnd = 2;

        // ---- the queue for tomorrow
        void EarlyQueue(int now)
        {
            if (earlyStage == 0) return;
            int day = GenLocalDate.DayOfYear(Map), h = GenLocalDate.HourOfDay(Map);
            if (day != earlyDay)
            {
                if (earlyStage == 2 || (day != (earlyDay + 59) % 60)) { earlyStage = 0; earlyIds.Clear(); }      // its day has gone by
                return;
            }
            if (earlyStage == 1)
            {
                if (h < openHour - 1) return;
                if (h >= openHour || !open || DayOffToday) { earlyStage = 0; return; }
                earlyStage = 2;
                bool streak = soldStreak >= 3;                 // SELL-OUT STREAK
                for (int k = 0; k < (streak ? 5 : 3) && queue.Count < QueueMost; k++)
                {
                    Pawn early = BarMap.Of(Map).PickGuest(this, SeatCell(0));
                    if (early == null || queue.Contains(early)) break;
                    queue.Add(early); queued.Add(now + 2500);          // their wait is counted from opening
                    earlyIds.Add(early.thingIDNumber);
                    earlyCount++;
                    if (streak && earlyCount == 1)
                    {
                        try
                        {
                            BarWorld w = BarWorld.Get;
                            if (w != null)
                            {
                                if (w.magnateIds == null) w.magnateIds = new List<int>();
                                if (!w.magnateIds.Contains(early.thingIDNumber)) w.magnateIds.Add(early.thingIDNumber);
                                MoteMaker.ThrowText(early.DrawPos + new Vector3(0f, 0f, 0.5f), Map, "A magnate, come to see what the fuss is", new Color(1f, 0.85f, 0.4f), 5f);
                            }
                        }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] the magnate in the early queue: " + e, 81223577); }
                    }
                    MoteMaker.ThrowText(early.DrawPos, Map, "Waiting for the doors", new Color(0.85f, 0.95f, 1f), 3.5f);
                }
                if (earlyCount == 0) { earlyStage = 0; return; }
                Messages.Message(Label + " sold out yesterday, and " + earlyCount + (earlyCount == 1 ? " person is" : " people are") + " at the door an hour before it opens. Seat " + (earlyCount == 1 ? "them" : "them all") + " within the first hour and yesterday's talk doubles.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            if (h < openHour + 1) return;
            earlyStage = 0;
            bool all = earlySeated >= earlyCount;
            earlyIds.Clear();
            if (all)
            {
                reputation = Mathf.Clamp(reputation + 1.5f, 0f, 100f);
                Messages.Message("Everyone who queued early at " + Label + " was seated within the hour. Yesterday's sell-out is talked of twice over (reputation +1.5).", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            else Messages.Message("Not everyone who queued early at " + Label + " got a seat in the first hour (" + earlySeated + " of " + earlyCount + "). Nothing more comes of yesterday's sell-out.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the set of the season
        static int[] styleDishes;           // how many dishes there are of each style

        public bool SetOfSeason
        {
            get
            {
                if (setA == null || setB == null || !Spawned) return false;
                int style = BarProgress.SeasonStyle(Map);
                if (style == Diners.Any) return false;
                bool a = Diners.StyleOf(setA) == style, b = Diners.StyleOf(setB) == style;
                if (a && b) return true;
                if (!a && !b) return false;
                if (styleDishes == null)
                {
                    styleDishes = new int[6];
                    foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                        if (Dishes.IsDish(d) && d.defName != "OS_Dish_GrilledFrame") styleDishes[Mathf.Clamp(Diners.StyleOf(d), 0, 5)]++;
                }
                return styleDishes[Mathf.Clamp(style, 0, 5)] < 2;
            }
        }

        // ---- the tasting flight
        // FLIGHT OF ONE FISH: the first three stacks (in the order given) that share a fish, or null.
        static List<Thing> OneFish(List<Thing> of)
        {
            for (int i = 0; i < of.Count; i++)
            {
                CompDish c = of[i].TryGetComp<CompDish>();
                if (c == null || c.fish == null) continue;
                var same = new List<Thing>();
                for (int k = i; k < of.Count && same.Count < 3; k++)
                {
                    CompDish ck = of[k].TryGetComp<CompDish>();
                    if (ck != null && ck.fish == c.fish) same.Add(of[k]);
                }
                if (same.Count == 3) return same;
            }
            return null;
        }

        public ThingDef lastFlightFish;             // the fish, when the flight Serve last handed over was all of one (not saved)

        // Three different stacks of one style, finest first; null if no style has three.
        List<Thing> Flight(List<Thing> stock)
        {
            List<Thing> found = null;
            int foundBest = -1;
            for (int style = Diners.Raw; style <= Diners.Grand; style++)
            {
                var of = new List<Thing>();
                for (int i = 0; i < stock.Count; i++)
                    if (stock[i] != null && Diners.StyleOf(stock[i].def) == style && stock[i].def.defName != "OS_Dish_GrilledFrame") of.Add(stock[i]);
                if (of.Count < 3) continue;
                of.Sort(delegate(Thing a, Thing b)
                {
                    CompDish ca = a.TryGetComp<CompDish>(), cb = b.TryGetComp<CompDish>();
                    int qa = ca == null ? 2 : (int)ca.Quality, qb = cb == null ? 2 : (int)cb.Quality;
                    return qa != qb ? qb.CompareTo(qa) : b.MarketValue.CompareTo(a.MarketValue);
                });
                CompDish top = of[0].TryGetComp<CompDish>();
                int topQ = top == null ? 2 : (int)top.Quality;
                if (topQ > foundBest) { foundBest = topQ; found = of.GetRange(0, 3); }
                // FLIGHT OF ONE FISH: three of one fish (the list is finest first) count as two grades finer
                List<Thing> one = OneFish(of);
                if (one != null)
                {
                    CompDish oneTop = one[0].TryGetComp<CompDish>();
                    int oneQ = (oneTop == null ? 2 : (int)oneTop.Quality) + 2;
                    if (oneQ > foundBest) { foundBest = oneQ; found = one; }
                }
            }
            return found;
        }

        // ---- the breakfast trade
        public bool BreakfastNow
        {
            get { return breakfast && Spawned && !BanquetOn && !WeddingNow && Hours && GenLocalDate.HourOfDay(Map) < BreakfastUntil; }
        }

        void FinishBreakfast(Pawn diner, ThingDef def, float value, int waited)
        {
            float stars = 3.5f;
            string why = "";
            int social = host != null && host.skills != null ? host.skills.GetSkill(SkillDefOf.Social).Level : 0;
            if (social >= 8) stars += 0.5f;
            if (def != null && def.defName == PorridgeName) { stars += 1f; why += ", a bowl of rice porridge"; }
            if (waited > 1200) { stars -= 1f; why += ", after a long wait"; }
            else if (waited > 600) { stars -= 0.5f; why += ", after a wait"; }
            float charged = value * markup;
            Thing pot = Tea();
            if (pot != null)
            {
                charged += pot.MarketValue * 2f;
                UseNote(pot);
                Thing used = pot.stackCount > 1 ? pot.SplitOff(1) : pot;
                if (!used.Destroyed) used.Destroy(DestroyMode.Vanish);
                stars += 0.5f; why += ", with tea";
            }
            if (diner.needs != null && diner.needs.food != null && def != null) diner.needs.food.CurLevel += def.GetStatValueAbstract(StatDefOf.Nutrition);
            stars = Mathf.Clamp(stars, 1f, 5f);
            Pay(Mathf.Max(1, Mathf.RoundToInt(charged)));
            served++;
            breakfasts++;
            Review(stars, diner.LabelShort + ": " + stars.ToString("0.#") + " stars for breakfast" + why + ". (An early customer's word counts double.)", 2);
        }

        // ---- the day off
        public bool DayOffOn(int dayOfYear) { return restEvery >= 3 && dayOfYear % restEvery == restEvery - 1; }

        public bool DayOffToday
        {
            get
            {
                if (restEvery < 3 || !Spawned) return false;
                int day = GenLocalDate.DayOfYear(Map);
                // the bar opens for an occasion that falls today
                if (banquetStage == 3 || (banquetStage == 2 && banquetAt - Find.TickManager.TicksGame < Day)) return false;
                if (weddingStage == 2 || (weddingStage == 1 && weddingDay == day) || festivalStage > 0) return false;
                return DayOffOn(day);
            }
        }

        public int DaysToDayOff
        {
            get
            {
                if (restEvery < 3 || !Spawned) return -1;
                int d = GenLocalDate.DayOfYear(Map);
                for (int k = 0; k < 8; k++) if (DayOffOn((d + k) % 60)) return k;
                return -1;
            }
        }

        public bool LateShiftNow
        {
            get
            {
                if (!lateShift || !Spawned || apprentice == null) return false;
                int h = GenLocalDate.HourOfDay(Map);
                return h < LateShiftEnd || h >= Mathf.Max(LateFrom, closeHour);
            }
        }

        // ---- closing up
        // The day the next opening falls on: today if the bar has yet to open, tomorrow if it already has.
        int NextOpening { get { return Find.TickManager.TicksGame / Day + (GenLocalDate.HourOfDay(Map) < openHour ? 0 : 1); } }

        // SEASON'S CHANGE
        public int seenStyle = -1, seasonDay = -1;
        public bool seasonTreated;

        void SeasonChange()
        {
            int style = BarProgress.SeasonStyle(Map);
            if (seenStyle == -1) { seenStyle = style; return; }
            if (style == seenStyle) return;
            seenStyle = style;
            if (style == Diners.Any) return;
            seasonDay = GenDate.DaysPassed;
            seasonTreated = false;
            string set = setA != null && setB != null ? (SetOfSeason ? " Its set menu is the set of the season: the first regular to take it today has it on the house." : " Its set menu is not of the season's style: change a plate and the first regular to take it today has it on the house.") : "";
            Messages.Message("The season has turned. At " + Label + " the season is now for " + Diners.TasteLabel(style) + "." + set, new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
        }

        // CARAVAN SEND-OFF
        void SendOff()
        {
            if (GenLocalDate.HourOfDay(Map) >= BreakfastUntil || BanquetOn) return;
            HediffDef road = DefDatabase<HediffDef>.GetNamedSilentFail("OS_RoadBreakfast");
            if (road == null) return;
            List<Lord> lords = Map.lordManager.lords;
            int fed = 0;
            bool ranOut = false;
            for (int i = 0; i < lords.Count && !ranOut; i++)
            {
                Lord lord = lords[i];
                if (lord == null || lord.faction != Faction.OfPlayer || !(lord.LordJob is LordJob_FormAndSendCaravan)) continue;
                for (int k = 0; k < lord.ownedPawns.Count; k++)
                {
                    Pawn p = lord.ownedPawns[k];
                    if (p == null || !p.Spawned || p.Dead || !p.IsColonist || p.health == null || p.health.hediffSet.HasHediff(road)) continue;
                    Thing meal = InReach(PorridgeName);
                    if (meal == null) meal = InReach("OS_StaffMeal");
                    if (meal == null)
                    {
                        List<Thing> stock = Stock();
                        float least = float.MaxValue;
                        for (int s = 0; s < stock.Count; s++) if (stock[s].MarketValue < least) { least = stock[s].MarketValue; meal = stock[s]; }
                    }
                    if (meal == null) { ranOut = true; break; }
                    float nutrition = meal.def.GetStatValueAbstract(StatDefOf.Nutrition);
                    UseNote(meal);
                    Thing eaten = meal.stackCount > 1 ? meal.SplitOff(1) : meal;
                    if (!eaten.Destroyed) eaten.Destroy(DestroyMode.Vanish);
                    if (p.needs != null && p.needs.food != null) p.needs.food.CurLevel += nutrition;
                    p.health.AddHediff(road);
                    fed++;
                }
            }
            if (fed > 0) Messages.Message(Label + " gave " + fed + (fed == 1 ? " traveller" : " travellers") + " breakfast for the road before the caravan leaves" + (ranOut ? "; there was not enough for the rest." : "."), new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // STAFF OUTING
        public int outDay = -1, outBack = -1;
        static Texture2D outingIcon;

        bool OutingReady { get { return Spawned && DayOffToday && outDay != GenDate.DaysPassed && GenLocalDate.HourOfDay(Map) < 14 && host != null && apprentice != null && host != apprentice && Fit(host, Map) && Fit(apprentice, Map); } }

        void Outing()
        {
            if (!OutingReady) return;
            outDay = GenDate.DaysPassed;
            outBack = Find.TickManager.TicksGame + 10000;
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_StaffOuting");
            Pawn[] two = new Pawn[] { host, apprentice };
            for (int i = 0; i < two.Length; i++)
            {
                Pawn p = two[i];
                if (p.needs == null) continue;
                if (p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + 0.4f);
                if (th != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th, two[1 - i]);
            }
            Messages.Message(host.LabelShort + " and " + apprentice.LabelShort + " of " + Label + " are taking rods to the water on their day off. What they catch will be at the bar in four hours.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        void OutingBack()
        {
            if (outBack < 0 || Find.TickManager.TicksGame < outBack || !Spawned) return;
            outBack = -1;
            var kinds = new List<ThingDef>();
            foreach (ThingDef d in FishTiers.AllFish) if (!FishTiers.IsSashimi(d)) kinds.Add(d);
            if (kinds.Count == 0) return;
            ThingDef fish = kinds.RandomElementByWeight(delegate(ThingDef d) { int t = FishTiers.Of(d); return t <= FishTiers.Common ? 3f : t == FishTiers.Fine ? 2f : 1f; });
            int skill = 0;
            if (host != null && host.skills != null) skill += host.skills.GetSkill(SkillDefOf.Animals).Level;
            if (apprentice != null && apprentice.skills != null) skill += apprentice.skills.GetSkill(SkillDefOf.Animals).Level;
            int n = 4 + skill / 5;
            Thing catchOf = ThingMaker.MakeThing(fish);
            catchOf.stackCount = Mathf.Clamp(n, 1, Mathf.Max(1, fish.stackLimit));
            GenPlace.TryPlaceThing(catchOf, InteractionCell, Map, ThingPlaceMode.Near);
            BarWorld w = BarWorld.Get;
            if (w != null) w.outingFish = fish;
            Messages.Message("The staff of " + Label + " are back from the water with " + catchOf.stackCount + " " + fish.label + ". It will be tomorrow's fish of the day, and a dish made of it will tip better than usual.", new LookTargets(catchOf), MessageTypeDefOf.PositiveEvent, false);
        }

        // HOUSE COLOURS
        public int houseColour;
        public static readonly string[] HouseColourNames = { "none", "red", "gold", "green", "sky", "violet", "white" };
        public static readonly Color[] HouseColours = { Color.white, new Color(0.86f, 0.22f, 0.2f), new Color(0.95f, 0.76f, 0.25f), new Color(0.35f, 0.72f, 0.38f), new Color(0.4f, 0.72f, 0.95f), new Color(0.68f, 0.45f, 0.88f), new Color(0.96f, 0.96f, 0.94f) };
        public int HouseColourNow { get { return houseColour > 0 && houseColour < HouseColours.Length ? houseColour : 0; } }
        public Color NameColour { get { return !open ? new Color(0.7f, 0.7f, 0.7f) : HouseColourNow > 0 ? HouseColours[HouseColourNow] : new Color(1f, 0.93f, 0.7f); } }

        // CURTAIN IN, CURTAIN OUT
        public bool norenOut = true;
        public int norenNight = -1;
        public bool NorenUp { get { return !setOut || norenOut; } }

        void NorenWatch()
        {
            if (!setOut || !Spawned) return;
            int today = GenDate.DaysPassed;
            if (norenNight == today || GenLocalDate.HourOfDay(Map) != 4) return;
            norenNight = today;
            if (!norenOut || Hours || !open || !BarProgress.NorenNear(this)) return;
            reputation = Mathf.Max(0f, reputation - 0.5f);
            Messages.Message("The curtain of " + Label + " hung out all night, and somebody came by to a shut bar. Closing up carries it in (reputation -0.5).", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
        }

        // OPENING UP
        public bool setOut = true;
        public int setOutDay = -1, setAskDay = -1;
        static JobDef openUpDef;
        public static JobDef OpenUpDef { get { if (openUpDef == null) openUpDef = DefDatabase<JobDef>.GetNamedSilentFail("OS_OpenUp"); return openUpDef; } }

        public bool SetOutPending
        {
            get
            {
                if (!setOut || !Spawned || OpenUpDef == null || AnySeated || BanquetOn) return false;
                return setOutDay != GenDate.DaysPassed && GenLocalDate.HourOfDay(Map) == openHour;
            }
        }

        public bool HelpedOpening { get { return apprentice != null && apprentice.Spawned && apprentice.Map == Map && Fit(apprentice, Map); } }

        void OpenUp()
        {
            if (!SetOutPending) return;
            int today = GenDate.DaysPassed;
            if (host.CurJobDef == OpenUpDef) return;
            if (setAskDay == today) return;                 // asked once; if they were called away the hour runs out instead
            if (host.CurJob != null && host.CurJob.playerForced) return;
            if (!host.CanReach(InteractionCell, PathEndMode.OnCell, Danger.Some)) { setOutDay = today; return; }
            setAskDay = today;
            Job j = JobMaker.MakeJob(OpenUpDef, this, InteractionCell);
            host.jobs.StartJob(j, JobCondition.InterruptForced, null, true, true);
        }

        public void SetOutDone(Pawn by)
        {
            setOutDay = GenDate.DaysPassed;
            norenOut = true;                        // CURTAIN IN, CURTAIN OUT
            if (!Spawned) return;
            if (BarProgress.NorenNear(this)) MoteMaker.ThrowText(DrawPos + new Vector3(0f, 0f, 0.6f), Map, "Curtain hung", new Color(0.7f, 0.8f, 1f), 3.5f);
            MoteMaker.ThrowText(DrawPos, Map, "Counter set", new Color(1f, 0.95f, 0.7f), 3.5f);
            Messages.Message(by.LabelShort + " has set out the counter of " + Label + (HelpedOpening ? " with " + apprentice.LabelShort + "'s help" : "") + ". The bar is open.", new LookTargets(this), MessageTypeDefOf.SilentInput, false);
        }

        void CloseUp()
        {
            if (!open || Hours || AnySeated || CloseDef == null || host == null) return;
            int hour = GenLocalDate.HourOfDay(Map);
            if (hour < closeHour && hour >= 4) return;      // only in the night after closing, never in the morning before opening
            int forDay = NextOpening;
            if (closeAskDay == forDay) return;
            Pawn who = Scrubber();
            if (who == null) return;
            closeAskDay = forDay;
            Job j = JobMaker.MakeJob(CloseDef, this, InteractionCell);
            who.jobs.StartJob(j, JobCondition.InterruptForced, null, true, true);
        }

        public int sweeps;                  // THE APPRENTICE SWEEPS: nights the apprentice closed up
        // Who wipes down: the apprentice if they are fit and free, else the host.
        Pawn Scrubber()
        {
            Pawn[] staff = new Pawn[] { apprentice, host };       // THE APPRENTICE SWEEPS: the apprentice first
            for (int i = 0; i < staff.Length; i++)
            {
                Pawn p = staff[i];
                if (p == null || !p.Spawned || p.Map != Map || p.Faction != Faction.OfPlayer || !Fit(p, Map)) continue;
                if (p.CurJob != null && (p.CurJob.playerForced || p.CurJob.def == CloseDef)) continue;
                if (!p.CanReach(InteractionCell, PathEndMode.OnCell, Danger.Some)) continue;
                return p;
            }
            return null;
        }

        // The Scrub down button: now, whatever the hour, for the inspector.
        void ScrubNow()
        {
            if (CloseDef == null) return;
            if (AnySeated) { Messages.Message("Not while somebody is sitting at " + Label + ".", new LookTargets(this), MessageTypeDefOf.RejectInput, false); return; }
            Pawn who = Scrubber();
            if (who == null) { Messages.Message("Neither the host nor the apprentice of " + Label + " is free and able to scrub down now.", new LookTargets(this), MessageTypeDefOf.RejectInput, false); return; }
            Job j = JobMaker.MakeJob(CloseDef, this, InteractionCell);
            j.playerForced = true;
            who.jobs.TryTakeOrderedJob(j, JobTag.Misc);
            Messages.Message(who.LabelShort + " is scrubbing down " + Label + " for the inspector.", new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // CLOSING DRINK: after a good evening the two of them open a bottle.
        // THE ENVIED PLATE RUNS OUT: true if the host consoled them
        bool EnviedRunOut(Pawn diner, ref string why)
        {
            Thing snacks = HostAtPost && host != null ? InReach(SnackName) : null;
            if (snacks != null)
            {
                UseNote(snacks);
                Thing one = snacks.stackCount > 1 ? snacks.SplitOff(1) : snacks;
                if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
                MoteMaker.ThrowText(host.DrawPos, Map, "A word and a snack", new Color(1f, 0.9f, 0.75f), 3.5f);
                why += ", consoled by the host with a word and a snack";
                return true;
            }
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_EnviedRunOut");
            if (th != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(th);
            why += ", put out that the dish beside them had run out";
            return false;
        }
        // LAST POUR
        public bool hadSake, sakeOut;
        void LastPour(int now)
        {
            bool have = InReach("OS_Sake") != null;
            if (have) { hadSake = true; sakeOut = false; return; }
            if (!hadSake || !pourSake || !open) return;
            hadSake = false; sakeOut = true;
            Pawn says = HostAtPost && host != null ? host : null;
            MoteMaker.ThrowText(says != null ? says.DrawPos : DrawPos, Map, "That is the last of the sake", new Color(1f, 0.9f, 0.75f), 4f);
            Messages.Message("The last bottle of sake in reach of " + Label + " has been poured. The catch board's \"to cook\" list asks for a brew.", new LookTargets(this), MessageTypeDefOf.CautionInput, false);
        }
        // RING OF THE HOUSE
        public int ringDay = -1, ringCount, songDay = -1, songEarlyDay = -1;
        void Ringed()
        {
            int today = GenDate.DaysPassed;
            if (ringDay != today) { ringDay = today; ringCount = 0; }
            ringCount++;
            if (ringCount != 3 || songDay == today) return;
            songDay = today;
            MoteMaker.ThrowText(DrawPos, Map, "On song", new Color(1f, 0.85f, 0.4f), 5f);
            Messages.Message("A third ringed plate tonight at " + Label + ": the bar is on song. Word will get round.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }
        void EarlyBird()
        {
            int today = GenDate.DaysPassed;
            if (songDay != today - 1 || songEarlyDay == today || !Spawned) return;
            if (GenLocalDate.HourOfDay(Map) != (openHour + 23) % 24) return;
            songEarlyDay = today;
            BarWorld w = BarWorld.Get;
            if (w == null || w.regulars == null) return;
            List<Pawn> can = new List<Pawn>();
            for (int i = 0; i < w.regulars.Count; i++)
            {
                Pawn r = w.regulars[i];
                if (r != null && !r.Dead && !r.Destroyed && !r.Spawned) can.Add(r);
            }
            if (can.Count == 0) return;
            Pawn early = can.RandomElement();
            if (Regulars.Bring(this, early))
                Messages.Message(early.LabelShort + " heard that " + Label + " was on song last night, and has come early to be first at the counter.", new LookTargets(early), MessageTypeDefOf.PositiveEvent, false);
        }
        // BRAZIER WARMTH
        public int brazierDay = -1;
        public bool BrazierWarm { get { return brazierDay >= 0 && GenDate.DaysPassed - brazierDay <= 1 && Spawned && BarProgress.SeasonIndex(Map) == 3; } }
        void Brazier()
        {
            if (!Spawned || BarProgress.SeasonIndex(Map) != 3) return;
            int today = GenDate.DaysPassed;
            if (brazierDay == today || !open || !Hours || !HostAvailable) return;
            Thing wood = InReach("WoodLog");
            if (wood == null) return;
            UseNote(wood);
            Thing one = wood.stackCount > 1 ? wood.SplitOff(1) : wood;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            brazierDay = today;
            MoteMaker.ThrowText(DrawPos, Map, "The brazier is fed", new Color(1f, 0.7f, 0.4f), 3.5f);
        }
        // THE CHIME RINGS
        public int chimeUntil = -1;
        public bool ChimeOn { get { return chimeUntil > Find.TickManager.TicksGame; } }
        void ChimeRings(int now)
        {
            if (now % 2500 >= 250 || !open || !Hours || BarProgress.SeasonIndex(Map) != 1) return;
            if (Map.windManager == null || Map.windManager.WindSpeed < 0.6f || !Rand.Chance(1f / 3f)) return;
            chimeUntil = now + 2500;
            Sound("OS_Bar_WindChime");
            MoteMaker.ThrowText(DrawPos, Map, "The chime rings in the wind", new Color(0.8f, 0.95f, 1f), 3f);
        }
        // STOLEN LUCK
        public Thing stolenCoin;
        void Pocket(Pawn diner)
        {
            if (stolenCoin != null || !Rand.Chance(0.5f)) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_LuckCoin");
            if (def == null) return;
            Thing coin = null;
            List<Thing> all = Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++) if (all[i].Spawned && all[i].Position.InHorDistOf(Position, BarProgress.DecorRadius)) { coin = all[i]; break; }
            if (coin == null) return;
            if (HostAtPost && host != null && host.health != null && host.health.capacities != null)
            {
                float sight = host.health.capacities.GetLevel(PawnCapacityDefOf.Sight);
                int social = host.skills == null ? 0 : host.skills.GetSkill(SkillDefOf.Social).Level;
                if (Rand.Chance(Mathf.Clamp01((0.3f + 0.03f * social) * sight)))
                {
                    MoteMaker.ThrowText(host.DrawPos, Map, "Caught them at it", new Color(1f, 0.85f, 0.6f), 4f);
                    Messages.Message(host.LabelShort + " saw " + diner.LabelShort + " reach for the framed coin by " + Label + " and stopped them with a look. The coin stays where it hangs.", new LookTargets(host), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
            }
            IntVec3 was = coin.Position;
            coin.DeSpawn();
            stolenCoin = coin.def.Minifiable ? (Thing)MinifyUtility.MakeMinified(coin) : coin;
            Messages.Message("The framed coin by " + Label + " is gone from where it hung. " + diner.LabelShort + " was sitting nearest it, and has left.", new LookTargets(was, Map), MessageTypeDefOf.NegativeEvent, false);
        }
        void CoinForSale(int now)
        {
            if (stolenCoin == null || now % 2500 >= 250) return;
            IReadOnlyList<Pawn> all = Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p.trader == null || p.trader.traderKind == null || p.Faction == null || p.Faction == Faction.OfPlayer || p.inventory == null || p.Dead || p.Downed) continue;
                Thing coin = stolenCoin;
                stolenCoin = null;
                if (!p.inventory.innerContainer.TryAdd(coin)) { stolenCoin = coin; return; }
                Messages.Message(p.LabelShort + ", trading for " + p.Faction.Name + ", has a framed coin among their goods, and it is the one taken from " + Label + ". It can be bought back.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
        }
        // WALL OF FIRSTS
        public int framedFirsts;        // bits: 1 the first five stars, 2 the critic's card, 4 the first banquet
        static readonly string[] firstKinds = { "the first five-star review", "the critic's card", "the menu of the first banquet" };
        void FrameFirst(int kind, Pawn diner)
        {
            int bit = 1 << kind;
            if ((framedFirsts & bit) != 0 || !Spawned) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FramedFirst");
            if (def == null) return;
            framedFirsts |= bit;
            Thing frame = ThingMaker.MakeThing(def);
            CompFramedFirst c = frame.TryGetComp<CompFramedFirst>();
            if (c != null)
            {
                c.kind = kind;
                c.bar = Label;
                c.diner = diner == null ? "" : diner.LabelShort;
                c.date = "day " + (GenLocalDate.DayOfYear(Map) + 1) + " of the year " + GenLocalDate.Year(Map);
            }
            Thing boxed = def.Minifiable ? (Thing)MinifyUtility.MakeMinified(frame) : frame;
            GenPlace.TryPlaceThing(boxed, InteractionCell, Map, ThingPlaceMode.Near);
            Messages.Message(firstKinds[kind].CapitalizeFirst() + " at " + Label + " has been framed. Hang it near the bar: three framed things there read as the bar's history.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }
        // KITTENS ON THE MAP
        public List<Pawn> kittenPawns = new List<Pawn>();
        void Kitten()
        {
            PawnKindDef kind = DefDatabase<PawnKindDef>.GetNamedSilentFail("Cat");
            if (kind == null || !Spawned) return;
            Pawn k = PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind, Faction.OfPlayer, fixedBiologicalAge: 0.01f, fixedChronologicalAge: 0.01f));
            IntVec3 at;
            if (!CellFinder.TryFindRandomCellNear(InteractionCell, Map, 3, delegate(IntVec3 c) { return c.Standable(Map); }, out at)) at = InteractionCell;
            GenSpawn.Spawn(k, at, Map);
            if (kittenPawns == null) kittenPawns = new List<Pawn>();
            kittenPawns.Add(k);
        }
        public bool KittenNear
        {
            get
            {
                if (kittenPawns == null || !Spawned) return false;
                for (int i = 0; i < kittenPawns.Count; i++)
                {
                    Pawn k = kittenPawns[i];
                    if (k != null && k.Spawned && !k.Dead && k.Map == Map && k.Position.InHorDistOf(Position, CatRange)) return true;
                }
                return false;
            }
        }
        void KittensLost()
        {
            if (kittenPawns == null) { kittenPawns = new List<Pawn>(); return; }
            int lost = kittenPawns.RemoveAll(delegate(Pawn k) { return k == null || k.Dead || k.Destroyed || k.Faction != Faction.OfPlayer; });
            if (lost > 0) kittens = Mathf.Max(0, kittens - lost);
        }
        void KittenGoes(Pawn diner)
        {
            KittensLost();
            for (int i = 0; i < kittenPawns.Count; i++)
            {
                Pawn k = kittenPawns[i];
                if (k == null || !k.Spawned) continue;
                kittenPawns.RemoveAt(i);
                k.DeSpawn();
                if (diner != null && diner.Faction != null && diner.Faction != Faction.OfPlayer) k.SetFaction(diner.Faction);
                Find.WorldPawns.PassToWorld(k);
                return;
            }
        }
        // THE KITTEN GROWS UP
        public List<string> grownNames = new List<string>();
        public List<int> grownYears = new List<int>();
        public int grownUntil = -1;
        public string grownBy;
        public bool GrownHere { get { return grownUntil > Find.TickManager.TicksGame && !grownBy.NullOrEmpty(); } }
        void GrownCat(Pawn diner, ref float stars, ref string why)
        {
            BarWorld w = BarWorld.Get;
            if (diner != null && w != null && w.lifers != null && w.lifers.Contains(diner))
            {
                if (grownNames == null) grownNames = new List<string>();
                if (grownYears == null) grownYears = new List<int>();
                int year = GenLocalDate.Year(Map);
                int at = grownNames.IndexOf(diner.LabelShort);
                if (at < 0 || grownYears[at] != year)
                {
                    if (at < 0) { grownNames.Add(diner.LabelShort); grownYears.Add(year); } else grownYears[at] = year;
                    grownUntil = Find.TickManager.TicksGame + 20000;
                    grownBy = diner.LabelShort;
                    MoteMaker.ThrowText(diner.DrawPos, Map, "Has brought the cat", new Color(1f, 0.9f, 0.75f), 4f);
                    Messages.Message(diner.LabelShort + " has brought the kitten from the box behind " + Label + " to see its old home: a grown cat now, in a basket on the counter" + (cat != null && !cat.Dead ? ", and " + cat.LabelShort + " has come to look at it" : "") + ". The diners this evening are charmed.", new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            if (!GrownHere) return;
            stars += 0.25f;
            why += diner != null && diner.LabelShort == grownBy ? ", their own cat, grown, in a basket on the counter" : ", charmed by " + grownBy + "'s grown cat in a basket on the counter";
        }
        // A PRESENT FROM THE CAT
        public int giftDay = -1;
        public IntVec3 giftAt = IntVec3.Invalid;
        public bool giftFound;
        Thing GiftLying()
        {
            if (!giftAt.IsValid || !giftAt.InBounds(Map)) return null;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Filth_DeadRat");
            if (def == null) return null;
            List<Thing> here = giftAt.GetThingList(Map);
            for (int i = 0; i < here.Count; i++) if (here[i].def == def) return here[i];
            return null;
        }
        void CatGift(int now)
        {
            if (giftAt.IsValid && GiftLying() == null) { giftAt = IntVec3.Invalid; giftFound = false; }
            if (giftAt.IsValid && !giftFound)
            {
                List<Pawn> col = Map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < col.Count; i++)
                {
                    Pawn p = col[i];
                    if (p.Downed || !p.Awake() || !p.Position.InHorDistOf(giftAt, 2f)) continue;
                    giftFound = true;
                    ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CatPresent");
                    if (th != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
                    MoteMaker.ThrowText(p.DrawPos, Map, "A present from " + (cat != null ? cat.LabelShort : "the cat"), new Color(1f, 0.9f, 0.75f), 4f);
                    break;
                }
            }
            if (!MouserOn || giftDay == GenDate.DaysPassed) return;
            int h = GenLocalDate.HourOfDay(Map);
            if (h < 3 || h > 6) return;
            giftDay = GenDate.DaysPassed;
            if (!Rand.Chance(0.25f)) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Filth_DeadRat");
            if (def == null) return;
            IntVec3 cell;
            if (!CellFinder.TryFindRandomCellNear(InteractionCell, Map, 4, delegate(IntVec3 c) { return c.Standable(Map) && c.GetFirstBuilding(Map) == null && c.GetRoom(Map) == InteractionCell.GetRoom(Map); }, out cell)) return;
            if (!FilthMaker.TryMakeFilth(cell, Map, def, 1)) return;
            giftAt = cell; giftFound = false;
            Messages.Message((cat != null ? cat.LabelShort : "The cat") + " has left a present on the floor of " + Label + ": a dead rat. It will want clearing before the diners see it.", new LookTargets(cell, Map), MessageTypeDefOf.NeutralEvent, false);
        }
        // SAVING UP
        public List<string> savedNames = new List<string>();
        public List<int> savedSums = new List<int>();
        public const int SavingFor = 100;
        void SaveUp(Pawn p, int n, IntVec3 bedAt)
        {
            if (p == null || n <= 0) return;
            if (savedNames == null) savedNames = new List<string>();
            if (savedSums == null) savedSums = new List<int>();
            int at = savedNames.IndexOf(p.LabelShort);
            if (at < 0) { savedNames.Add(p.LabelShort); savedSums.Add(0); at = savedNames.Count - 1; }
            savedSums[at] += n;
            if (savedSums[at] < SavingFor) return;
            savedSums[at] -= SavingFor;
            // the coin must still be there to be spent
            int found = 0;
            List<Thing> lying = new List<Thing>();
            foreach (IntVec3 c in GenRadial.RadialCellsAround(bedAt, 2.9f, true))
            {
                if (!c.InBounds(Map)) continue;
                List<Thing> things = c.GetThingList(Map);
                for (int i = 0; i < things.Count; i++) if (things[i].def == ThingDefOf.Silver) { lying.Add(things[i]); found += things[i].stackCount; }
            }
            if (found < SavingFor / 2) { savedSums[at] = 0; return; }
            int left = Mathf.Min(SavingFor, found);
            for (int i = 0; i < lying.Count && left > 0; i++)
            {
                int k = Mathf.Min(left, lying[i].stackCount);
                if (k >= lying[i].stackCount) lying[i].Destroy(DestroyMode.Vanish);
                else { Thing part = lying[i].SplitOff(k); if (!part.Destroyed) part.Destroy(DestroyMode.Vanish); }
                left -= k;
            }
            Thing bought = Treat();
            if (bought == null) return;
            GenPlace.TryPlaceThing(bought, bedAt, Map, ThingPlaceMode.Near);
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_BoughtWithTips");
            if (th != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
            Messages.Message(p.LabelShort + " has saved a hundred silver out of the tips jar and spent it on " + Find.ActiveLanguageWorker.WithIndefiniteArticle(bought.LabelNoCount) + ". It is by their bed.", new LookTargets(bought), MessageTypeDefOf.PositiveEvent, false);
        }
        static Thing Treat()
        {
            ThingDef sculpt = DefDatabase<ThingDef>.GetNamedSilentFail("SculptureSmall");
            if (sculpt != null && Rand.Chance(0.3f))
            {
                Thing s = ThingMaker.MakeThing(sculpt, sculpt.MadeFromStuff ? GenStuff.RandomStuffFor(sculpt) : null);
                CompQuality q = s.TryGetComp<CompQuality>();
                if (q != null) q.SetQuality(QualityUtility.GenerateQualityTraderItem(), ArtGenerationContext.Outsider);
                CompArt art = s.TryGetComp<CompArt>();
                if (art != null) art.InitializeArt(ArtGenerationContext.Outsider);
                return s.MakeMinified();
            }
            List<ThingDef> pick = new List<ThingDef>();
            List<ThingDef> all = DefDatabase<ThingDef>.AllDefsListForReading;
            for (int i = 0; i < all.Count; i++)
            {
                ThingDef d = all[i];
                if (!d.IsApparel || d.tradeability == Tradeability.None || d.techLevel > TechLevel.Industrial) continue;
                if (d.BaseMarketValue < 30f || d.BaseMarketValue > 200f || d.destroyOnDrop) continue;
                pick.Add(d);
            }
            if (pick.Count == 0) return null;
            ThingDef def = pick.RandomElement();
            Thing t = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.RandomStuffFor(def) : null);
            CompQuality cq = t.TryGetComp<CompQuality>();
            if (cq != null) cq.SetQuality(QualityUtility.GenerateQualityTraderItem(), ArtGenerationContext.Outsider);
            return t;
        }
        // THE STRONGBOX
        public int boxSilver;
        void EmptyBox()
        {
            if (boxSilver <= 0 || !Spawned) return;
            IntVec3 at = InteractionCell;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Strongbox");
            if (def != null)
            {
                List<Thing> boxes = Map.listerThings.ThingsOfDef(def);
                for (int i = 0; i < boxes.Count; i++)
                    if (boxes[i] != null && boxes[i].Spawned && boxes[i].Position.InHorDistOf(Position, BarProgress.DecorRadius)) { at = boxes[i].Position; break; }
            }
            int n = boxSilver;
            boxSilver = 0;
            while (n > 0)
            {
                Thing s = ThingMaker.MakeThing(ThingDefOf.Silver);
                s.stackCount = Mathf.Min(n, s.def.stackLimit);
                n -= s.stackCount;
                GenPlace.TryPlaceThing(s, at, Map, ThingPlaceMode.Near);
            }
        }
        // EEL CHOIR
        public bool choirTold;
        public bool ChoirOn
        {
            get
            {
                if (!Spawned) return false;
                int h = GenLocalDate.HourOfDay(Map);
                if (h >= 5 && h < 20) return false;
                Thing loud;
                return BarProgress.Choir(this, out loud) >= 3;
            }
        }
        void Choir(int now)
        {
            if (now % 2500 >= 250) return;
            int h = GenLocalDate.HourOfDay(Map);
            if (h >= 5 && h < 20) return;
            Thing loud;
            int n = BarProgress.Choir(this, out loud);
            if (n < 3 || loud == null) return;
            FleckMaker.ThrowLightningGlow(loud.DrawPos, Map, 1f);
            if (!choirTold)
            {
                choirTold = true;
                Messages.Message("The " + n + " glowing fish in the show tank by " + Label + " have begun to hum together in the dark. Diners will wait the longer for it; those who sleep near it may dream.", new LookTargets(loud), MessageTypeDefOf.NeutralEvent, false);
            }
            ThoughtDef dream = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_EelDream");
            if (dream == null) return;
            List<Pawn> col = Map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < col.Count; i++)
            {
                Pawn p = col[i];
                if (p == null || p.Awake() || !p.Position.InHorDistOf(loud.Position, 10f) || p.needs == null || p.needs.mood == null) continue;
                if (p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(dream) != null) continue;
                Thought_Memory m = ThoughtMaker.MakeThought(dream, Rand.RangeInclusive(0, 3));
                p.needs.mood.thoughts.memories.TryGainMemory(m, null);
            }
        }
        // THE MIMIC ON THE PLATE
        public int platesFled;
        void PlatesWalk(int now)
        {
            if (now % 2500 >= 250) return;
            List<Thing> stock = Stock();
            for (int i = 0; i < stock.Count; i++)
            {
                Thing plate = stock[i];
                CompDish cd = plate == null ? null : plate.TryGetComp<CompDish>();
                if (cd == null || !cd.restless || cd.fish == null || !Rand.Chance(0.125f)) continue;
                FishInfo info = FishKinds.OfFish(cd.fish);
                if (info == null || info.kind == null) continue;
                IntVec3 at = plate.Position;
                string what = plate.def.label;
                Pawn fish = PawnGenerator.GeneratePawn(info.kind, null);
                if (fish == null) continue;
                UseNote(plate);
                Thing one = plate.stackCount > 1 ? plate.SplitOff(1) : plate;
                if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
                GenSpawn.Spawn(fish, at, Map);
                platesFled++;
                MoteMaker.ThrowText(fish.DrawPos, Map, "The plate got up", new Color(1f, 0.8f, 0.8f), 4f);
                Messages.Message("A plate of restless " + what + " by " + Label + " shivered, slid, and was a live " + cd.fish.label + " again. It is flopping for the door.", new LookTargets(fish), MessageTypeDefOf.NeutralEvent, false);
                return;         // one an hour is plenty
            }
        }
        // THE FISH THAT ORDERS
        public int fishOrderDay = -1, glowUntil = -1;
        public string glowFish;
        public bool glowCannibal;
        public bool FishGlowing { get { return glowUntil > Find.TickManager.TicksGame && !glowFish.NullOrEmpty(); } }
        void FishOrders(int now)
        {
            if (FishGlowing && now % 750 < 250)
            {
                Thing lit = BarProgress.LegendaryInShowTank(this);
                if (lit != null) FleckMaker.ThrowLightningGlow(lit.DrawPos, Map, glowCannibal ? 0.8f : 1.4f);
            }
            if (!open || !Hours || fishOrderDay == GenDate.DaysPassed || !HostAtPost || !Rand.Chance(0.03f)) return;
            Thing fish = BarProgress.LegendaryInShowTank(this);
            if (fish == null) return;
            fishOrderDay = GenDate.DaysPassed;
            List<Thing> stock = Stock();
            Thing plate = null;
            if (Rand.Chance(0.5f))
                for (int i = 0; i < stock.Count && plate == null; i++)
                {
                    CompDish cd = stock[i].TryGetComp<CompDish>();
                    if (cd != null && cd.fish == fish.def) plate = stock[i];
                }
            bool own = plate != null;
            if (plate == null && stock.Count > 0) plate = stock.RandomElement();
            MoteMaker.ThrowText(fish.DrawPos, Map, "Tap. Tap. Tap.", new Color(0.7f, 0.95f, 1f), 4f);
            if (plate == null)
            {
                Messages.Message("The legendary " + fish.def.label + " in the show tank at " + Label + " tapped the glass at " + host.LabelShort + ", but there was not a plate in the stock to give it. It sank to the bottom and sulked.", new LookTargets(fish), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            string what = plate.def.label;
            UseNote(plate);
            Thing one = plate.stackCount > 1 ? plate.SplitOff(1) : plate;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            glowUntil = now + 60000; glowFish = fish.def.label; glowCannibal = own;
            FleckMaker.ThrowLightningGlow(fish.DrawPos, Map, 2f);
            Messages.Message("The legendary " + fish.def.label + " in the show tank at " + Label + " tapped the glass at " + host.LabelShort + " until it was given a plate of " + what + (own ? ". It wanted its own kind, and ate it slowly, watching the diners." : ".") + " It is glowing, and will for a day.", new LookTargets(fish), own ? MessageTypeDefOf.NeutralEvent : MessageTypeDefOf.PositiveEvent, false);
        }
        // SWALLOWED WHOLE, AT THE BAR
        public int ringsReturned;
        void RingReturned(Pawn diner, bool regular, ref float stars, ref string why)
        {
            if (!regular || diner == null) return;
            Thing ring = InReach(Swallowed.RingName);
            if (ring == null) return;
            UseNote(ring);
            Thing one = ring.stackCount > 1 ? ring.SplitOff(1) : ring;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            ringsReturned++;
            stars += 1f;
            why += ", and the host gave back a ring a fish had swallowed: it was theirs";
            reputation = Mathf.Min(100f, reputation + 3f);
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_RingReturned");
            Pawn by = HostAtPost ? host : null;
            if (th != null && by != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(th, by);
            MoteMaker.ThrowText(diner.DrawPos, Map, "Their ring, lost at sea", new Color(1f, 0.85f, 0.4f), 5f);
            Messages.Message(diner.LabelShort + " sat down at " + Label + " and was handed the ring found inside a fish: it was theirs, lost at sea years ago. They will not forget this house.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }
        // THE COOK'S FOLLOWING
        public const int FollowingAt = 10;
        public List<string> followNames = new List<string>();
        public List<int> followN = new List<int>();
        void Followed(string cook)
        {
            if (cook.NullOrEmpty()) return;
            if (followNames == null || followN == null || followNames.Count != followN.Count) { followNames = new List<string>(); followN = new List<int>(); }
            int at = followNames.IndexOf(cook);
            if (at < 0) { followNames.Add(cook); followN.Add(0); at = followNames.Count - 1; }
            followN[at]++;
            if (followN[at] == FollowingAt) Messages.Message(cook + " has been complimented by name in " + FollowingAt + " reviews at " + Label + ", and has a following now: on days when their plates go out, diners ask whether they are in the kitchen, and wait the longer for it.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }
        // the followed cook whose plate has gone out here today, if any
        public string FollowedToday()
        {
            if (followNames == null || followN == null || dayCooks == null || dayCooksOf != GenDate.DaysPassed) return null;
            for (int i = 0; i < followNames.Count && i < followN.Count; i++)
                if (followN[i] >= FollowingAt && dayCooks.Contains(followNames[i])) return followNames[i];
            return null;
        }
        // CALLED TO THE COUNTER
        public List<string> praisedTonight = new List<string>();
        void CalledOut()
        {
            if (praisedTonight == null || praisedTonight.Count == 0) return;
            var counts = new Dictionary<string, int>();
            for (int i = 0; i < praisedTonight.Count; i++) { int n; counts.TryGetValue(praisedTonight[i], out n); counts[praisedTonight[i]] = n + 1; }
            praisedTonight.Clear();
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CalledToCounter");
            List<Pawn> staff = Map.mapPawns.FreeColonistsSpawned;
            foreach (KeyValuePair<string, int> kv in counts)
            {
                if (kv.Value < 3) continue;
                Pawn c = null;
                for (int i = 0; i < staff.Count; i++) if (staff[i] != null && staff[i].LabelShort == kv.Key) { c = staff[i]; break; }
                if (c == null) continue;
                int clapping = 0;
                IReadOnlyList<Pawn> all = Map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    Pawn d = all[i];
                    JobDriver_DineAtBar dd = d == null || d.jobs == null ? null : d.jobs.curDriver as JobDriver_DineAtBar;
                    if (dd == null || dd.Bar != this) continue;
                    clapping++;
                    MoteMaker.ThrowText(d.DrawPos, Map, "Applauds", new Color(1f, 0.95f, 0.7f), 3f);
                }
                if (th != null && c.needs != null && c.needs.mood != null) c.needs.mood.thoughts.memories.TryGainMemory(th);
                reputation = Mathf.Min(100f, reputation + 1f);
                MoteMaker.ThrowText(c.DrawPos, Map, "Called to the counter", new Color(1f, 0.9f, 0.6f), 4f);
                Messages.Message(c.LabelShort + " was complimented " + kv.Value + " times at " + Label + " this evening, and is called out to the counter at closing" + (clapping > 0 ? ": the " + clapping + (clapping == 1 ? " diner" : " diners") + " still seated applaud." : ".") + " The house's name is the better for it.", new LookTargets(c), MessageTypeDefOf.PositiveEvent, false);
            }
        }
        // TOAST TO THE REGULAR
        public Pawn fiveRegular;
        public List<Pawn> toasted = new List<Pawn>();
        public List<Pawn> toastGreeted = new List<Pawn>();
        void ClosingDrink()
        {
            int forDay = NextOpening;
            if (drinkDay == forDay || host == null || apprentice == null) return;
            if (!host.Spawned || !apprentice.Spawned || host.Map != Map || apprentice.Map != Map || host.Downed || apprentice.Downed) return;
            int day = GenLocalDate.DayOfYear(Map);
            bool sold = soldOutDay >= 0 && (soldOutDay == day || soldOutDay == (day + 59) % 60);
            bool five = Find.TickManager.TicksGame - fiveTick < 50000;
            if (!sold && !five) return;
            Thing bottle = InReach(Building_SakeRack.AgedSakeName);         // THE GOOD BOTTLE
            bool good = bottle != null;
            if (bottle == null) bottle = InReach("OS_Sake");
            if (bottle == null) return;
            drinkDay = forDay;
            UseNote(bottle);
            Thing one = bottle.stackCount > 1 ? bottle.SplitOff(1) : bottle;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(good ? "OS_ClosingDrinkAged" : "OS_ClosingDrink");
            if (th != null)
            {
                if (host.needs != null && host.needs.mood != null) host.needs.mood.thoughts.memories.TryGainMemory(th, apprentice);
                if (apprentice.needs != null && apprentice.needs.mood != null) apprentice.needs.mood.thoughts.memories.TryGainMemory(th, host);
            }
            if (apprentice.skills != null) apprentice.skills.Learn(SkillDefOf.Social, good ? 600f : 400f, false, false);
            string toast = "";
            if (five && fiveRegular != null && !fiveRegular.Dead && !fiveRegular.Destroyed)
            {
                // TOAST TO THE REGULAR
                if (toasted == null) toasted = new List<Pawn>();
                if (!toasted.Contains(fiveRegular)) toasted.Add(fiveRegular);
                toast = " They raised it to " + fiveRegular.LabelShort + ", whose plate was the five-star one: whoever is behind the bar, " + fiveRegular.LabelShort + " will be greeted by name.";
            }
            fiveRegular = null;
            Messages.Message(host.LabelShort + " and " + apprentice.LabelShort + " have opened " + (good ? "the good bottle, a year-old sake," : "a bottle") + " at " + Label + " after " + (sold ? "selling out" : "a five-star evening") + ", and talked it over." + toast, new LookTargets(this), toast.Length > 0 ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.SilentInput, false);
        }

        // The wiping down is done: the ring is clean, and tomorrow's first diners will notice.
        public void ClosedUp(Pawn by)
        {
            if (!Spawned) return;
            if (songDay == GenDate.DaysPassed && ringDay == songDay) Messages.Message(Label + " is closed up after a night on song: " + ringCount + " ringed plates went out.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);      // RING OF THE HOUSE
            var dirt = new List<Thing>();
            foreach (IntVec3 c in GenRadial.RadialCellsAround(Position, StockRadius, true))
            {
                if (!c.InBounds(Map)) continue;
                List<Thing> here = c.GetThingList(Map);
                for (int i = 0; i < here.Count; i++) if (here[i] != null && here[i].def.category == ThingCategory.Filth) dirt.Add(here[i]);
            }
            for (int i = 0; i < dirt.Count; i++) if (!dirt[i].Destroyed) dirt[i].Destroy(DestroyMode.Vanish);
            shineDay = NextOpening;
            shine = 3;
            if (setOut && norenOut && !Hours) norenOut = false;       // CURTAIN IN, CURTAIN OUT: carried in for the night
            if (by != null && by == apprentice && by != host)
            {
                // THE APPRENTICE SWEEPS
                sweeps++;
                if (by.skills != null) { by.skills.Learn(SkillDefOf.Cooking, 120f); by.skills.Learn(SkillDefOf.Social, 80f); }
            }
            try { ClosingDrink(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the closing drink: " + e, 81223549); }
            try { EmptyBox(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] emptying the strongbox: " + e, 81223818); }
            try { CalledOut(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] called to the counter: " + e, 81223741); }
            if (by != null) MoteMaker.ThrowText(by.DrawPos, Map, "Closed up" + (dirt.Count > 0 ? " (" + dirt.Count + " wiped away)" : ""), new Color(0.8f, 0.95f, 1f), 3.5f);
            try
            {
                if (inspectionWarned)
                {
                    int filthLeft, spoiling;
                    Faults(out filthLeft, out spoiling);
                    if (spoiling > 0) Messages.Message(Label + " is scrubbed for the inspector, but " + spoiling + (spoiling == 1 ? " stack of food is" : " stacks of food are") + " going off within its ring. Scrubbing does not help that: have it carried out.", new LookTargets(this), MessageTypeDefOf.CautionInput, false);
                    else Messages.Message(Label + " is scrubbed and ready for the inspector: nothing on the floor, nothing going off.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] scrubbing down for the inspector: " + e, 81223482); }
        }

        bool Shining { get { return shine > 0 && shineDay == Find.TickManager.TicksGame / Day; } }

        // ---- the lock-in
        // THE LOCK-IN, SHOWN: who stays, where they sat, and until when (not saved).
        Pawn lockGuest;
        IntVec3 lockSeat;
        public int lockUntil;
        bool lockStaged;
        static JobDef lockSitDef;

        void StageLockIn()
        {
            if (lockGuest == null) return;
            int now = Find.TickManager.TicksGame;
            if (lockStaged || now >= lockUntil || !Spawned) { if (now >= lockUntil || !Spawned) lockGuest = null; return; }
            if (lockSitDef == null) lockSitDef = DefDatabase<JobDef>.GetNamedSilentFail("OS_LockInSit");
            if (lockSitDef == null) { lockGuest = null; return; }
            Pawn g = lockGuest;
            if (g.Dead || !g.Spawned || g.Map != Map || g.Downed || g.InMentalState) { lockGuest = null; return; }
            if (g.jobs == null || g.jobs.curDriver is JobDriver_DineAtBar) return;        // still at their plate
            lockStaged = true;
            if (lockSeat.IsValid && lockSeat.InBounds(Map) && g.CanReach(lockSeat, PathEndMode.OnCell, Danger.Some))
                g.jobs.StartJob(JobMaker.MakeJob(lockSitDef, this, lockSeat), JobCondition.InterruptForced, null, false, true);
            if (HostAvailable && host != g && !(host.CurJob != null && host.CurJob.playerForced) && host.CanReach(InteractionCell, PathEndMode.OnCell, Danger.Some))
                host.jobs.StartJob(JobMaker.MakeJob(lockSitDef, this, InteractionCell), JobCondition.InterruptForced, null, false, true);
            MoteMaker.ThrowText(DrawPos, Map, "The door is locked", new Color(1f, 0.85f, 0.55f), 4f);
        }

        void LockIn(Pawn regular)
        {
            if (!lockIn || regular == null || host == null || covering || BanquetOn || WeddingNow || !LastOrdersNow) return;
            int day = GenLocalDate.DayOfYear(Map);
            if (lockDay == day) return;
            Thing sake = InReach("OS_Sake");
            if (sake == null) return;
            lockDay = day;
            lockIns++;
            hangPawn = host; hangDay = GenDate.DaysPassed + 1;       // HANGOVER BREAKFAST
            if (!HasStew()) Messages.Message(host.LabelShort + " will want a fish stew in the morning, and there is none in reach of " + Label + ".", new LookTargets(this), MessageTypeDefOf.CautionInput, false);
            lockGuest = regular; lockSeat = regular.Position; lockUntil = Find.TickManager.TicksGame + 2500 + 300; lockStaged = false;      // THE LOCK-IN, SHOWN
            int bottles = Math.Min(2, sake.stackCount);
            if (bottles >= sake.stackCount) sake.Destroy(DestroyMode.Vanish); else sake.stackCount -= bottles;
            string what;
            int owed = Regulars.Tab(regular);
            if (owed > 0)
            {
                if (Rand.Chance(0.5f))
                {
                    Regulars.AddTab(regular, -owed);
                    reputation = Mathf.Min(100f, reputation + 1.5f);
                    what = host.LabelShort + " waved away the " + owed + " silver on their tab, and it will be talked of (reputation +1.5).";
                }
                else
                {
                    Regulars.AddTab(regular, owed);
                    what = regular.LabelShort + " would not hear of charity and wrote the tab up double: " + (owed * 2) + " silver owed.";
                }
            }
            else if (Rand.Chance(0.5f))
            {
                int left = Rand.RangeInclusive(10, 25);
                Pay(left);
                what = regular.LabelShort + " left " + left + " silver on the counter on the way out.";
            }
            else what = "Nothing was owed and nothing was paid.";
            // they know each other now
            PatterTidy();
            int at = hostServed.IndexOf(regular);
            if (at < 0) { hostServed.Add(regular); hostTimes.Add(KnowsAfter); }
            else if (hostTimes[at] < KnowsAfter) hostTimes[at] = KnowsAfter;
            if (host.needs != null)
            {
                if (host.needs.rest != null) host.needs.rest.CurLevel = Mathf.Max(0.05f, host.needs.rest.CurLevel - 0.25f);
                ThoughtDef glad = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_LockIn");
                if (glad != null && host.needs.mood != null) host.needs.mood.thoughts.memories.TryGainMemory(glad);
            }
            Messages.Message("The door of " + Label + " was locked with " + regular.LabelShort + " still inside, and " + host.LabelShort + " poured " + (bottles == 1 ? "a bottle" : "two bottles") + " of sake off the books. " + what + " " + host.LabelShort + " will be tired in the morning.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the house musician
        public const int MusicFrom = 17;

        public bool MusicNow
        {
            get { return musician != null && Spawned && musician.Spawned && musician.Map == Map && PlayDef != null && musician.CurJobDef == PlayDef && musician.Position.InHorDistOf(Position, 6.9f); }
        }

        // THE SHAMISEN: how many percent longer diners wait while the musician plays, by the instrument.
        static readonly int[] musicPcts = { 15, 20, 25, 30, 35, 42, 50 };
        public int MusicPct
        {
            get
            {
                int rank = BarProgress.ShamisenRank(this);
                if (rank >= 0 && !Tuned) rank--;      // TUNED BY HAND: a grade worse out of tune
                return rank < 0 ? 15 : musicPcts[Mathf.Clamp(rank, 0, musicPcts.Length - 1)];
            }
        }

        public static bool CanPlay(Pawn p)
        {
            if (p == null || p.skills == null) return false;
            SkillRecord art = p.skills.GetSkill(SkillDefOf.Artistic);
            return art != null && !art.TotallyDisabled && art.passion != Passion.None;
        }

        void CallMusician()
        {
            if (musician == null) return;
            if (musician.Dead || musician.Destroyed || musician.Faction != Faction.OfPlayer) { musician = null; return; }
            if (musician == host || PlayDef == null || !open || !Hours || !AnySeated || GenLocalDate.HourOfDay(Map) < MusicFrom && !LateShiftNow) return;
            if (!Fit(musician, Map) || musician.CurJobDef == PlayDef) return;
            if (musician.CurJob != null && musician.CurJob.playerForced) return;
            if (snapStopped && snapDay == GenDate.DaysPassed) return;      // A STRING BREAKS: no more tonight
            try { if (!TuneFirst()) return; }      // TUNED BY HAND
            catch (Exception e) { Log.ErrorOnce("[Open Seas] tuned by hand: " + e, 81223839); }
            IntVec3 stand;
            Map map = Map;
            Pawn who = musician;
            IntVec3 post = InteractionCell;
            if (!CellFinder.TryFindRandomCellNear(Position, map, 3, delegate(IntVec3 c) { return c.Standable(map) && c != post && !c.Fogged(map) && c.GetFirstPawn(map) == null && who.CanReach(c, PathEndMode.OnCell, Danger.Some); }, out stand)) return;
            Job j = JobMaker.MakeJob(PlayDef, this, stand);
            musician.jobs.StartJob(j, JobCondition.InterruptForced, null, true, true);
        }

        // A STRING BREAKS
        public int playDay = -1, snapDay = -1;
        public bool snapStopped;
        void Snap()
        {
            int today = GenDate.DaysPassed;
            if (playDay == today) return;
            playDay = today;
            if (!Rand.Chance(1f / 30f)) return;
            snapDay = today;
            MoteMaker.ThrowText(musician.DrawPos, Map, "Twang!", new Color(1f, 0.8f, 0.6f), 4f);
            Thing cloth = InReach("Cloth");
            if (cloth != null)
            {
                UseNote(cloth);
                Thing one = cloth.stackCount > 1 ? cloth.SplitOff(1) : cloth;
                if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
                snapStopped = false;
                Messages.Message("A string snapped on the shamisen at " + Label + " mid-tune. " + musician.LabelShort + " restrung it with a twist of cloth and played on, to applause.", new LookTargets(musician), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            snapStopped = true;
            musician.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
            Messages.Message("A string snapped on the shamisen at " + Label + " mid-tune, and there is no cloth in reach to restring it: no more music tonight.", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
        }
        // TUNED BY HAND: true when the musician may go and play (tuned today, or nothing to tune)
        public int tunedDay = -1;
        public bool Tuned { get { return tunedDay == GenDate.DaysPassed; } }
        bool TuneFirst()
        {
            if (Tuned) return true;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Shamisen");
            if (def == null) return true;
            Thing best = null; int bestRank = -1;
            List<Thing> all = Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Position.InHorDistOf(Position, BarProgress.DecorRadius)) continue;
                QualityCategory q;
                int rank = all[i].TryGetQuality(out q) ? (int)q : 2;
                if (rank > bestRank) { bestRank = rank; best = all[i]; }
            }
            if (best == null) return true;
            if (musician.Position.InHorDistOf(best.Position, 1.9f))
            {
                tunedDay = GenDate.DaysPassed;
                MoteMaker.ThrowText(musician.DrawPos, Map, "Tunes the shamisen", new Color(0.9f, 0.85f, 1f), 3.5f);
                return true;
            }
            if (musician.CurJobDef == JobDefOf.Goto) return false;
            if (!musician.CanReach(best, PathEndMode.Touch, Danger.Some)) return true;      // cannot get to it: play it as it is
            IntVec3 next = best.Position;
            foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(best))
                if (c.InBounds(Map) && c.Standable(Map) && musician.CanReach(c, PathEndMode.OnCell, Danger.Some)) { next = c; break; }
            musician.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, next), JobCondition.InterruptForced, null, true, true);
            return false;
        }

        // The phrase again, every few seconds of real time, for as long as they are playing.
        bool festTune;
        void Tune()
        {
            if (!MusicNow) return;
            try { Snap(); }      // A STRING BREAKS
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a string breaks: " + e, 81223840); }
            if (!MusicNow) return;
            float real = Time.realtimeSinceStartup;
            if (real < nextTune) return;
            nextTune = real + 4.6f;
            // MORE TUNES: one of three phrases, never the same twice running; on a festival night the dance, turn about with them
            festTune = FestivalNow && !festTune;
            Sound(festTune ? "OS_Bar_ShamisenFestival" : "OS_Bar_Shamisen");
        }

        void PickMusician()
        {
            var opts = new List<FloatMenuOption>();
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                Pawn who = p;
                if (who == host || who == apprentice || !CanPlay(who)) continue;
                int art = who.skills.GetSkill(SkillDefOf.Artistic).Level;
                opts.Add(new FloatMenuOption(who.LabelShort + " (Artistic " + art + ")", delegate { musician = who; }));
            }
            if (musician != null) opts.Add(new FloatMenuOption("Nobody", delegate { musician = null; }));
            if (opts.Count == 0) opts.Add(new FloatMenuOption("Nobody here has a passion for art", null));
            Find.WindowStack.Add(new FloatMenu(opts));
        }

        // The tips jar. A plate sold: a tenth of its tip goes in, and its server and its cook each have a share.
        // What a regular who was given their usual on their birthday leaves the next time they come.
        void BirthdayGift(Pawn diner)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.giftOwed == null || diner == null || !w.giftOwed.Contains(diner)) return;
            w.giftOwed.Remove(diner);
            string[] names; int[] counts;
            TechLevel tech = diner.Faction == null || diner.Faction.def == null ? TechLevel.Industrial : diner.Faction.def.techLevel;
            if (tech <= TechLevel.Medieval) { names = new string[] { "Jade", "Pemmican", "MedicineHerbal" }; counts = new int[] { 6, 30, 4 }; }
            else if (tech >= TechLevel.Spacer) { names = new string[] { "ComponentIndustrial", "MedicineUltratech", "Gold" }; counts = new int[] { 2, 1, 8 }; }
            else { names = new string[] { "Beer", "Chocolate", "MedicineIndustrial" }; counts = new int[] { 5, 10, 2 }; }
            int pick = Rand.Range(0, names.Length);
            ThingDef gd = null; int n = 0;
            for (int i = 0; i < names.Length && gd == null; i++)
            {
                int k = (pick + i) % names.Length;
                gd = DefDatabase<ThingDef>.GetNamedSilentFail(names[k]);
                n = counts[k];
            }
            if (gd == null) { gd = ThingDefOf.Silver; n = 40; }
            Thing gift = ThingMaker.MakeThing(gd);
            gift.stackCount = Mathf.Clamp(n, 1, Mathf.Max(1, gd.stackLimit));
            if (!GenPlace.TryPlaceThing(gift, InteractionCell, Map, ThingPlaceMode.Near)) return;
            w.giftsLeft++;
            Messages.Message(diner.LabelShort + " has not forgotten their birthday plate at the bar, and has left " + gift.LabelCap + " on " + Label + " as a present.", new LookTargets(gift), MessageTypeDefOf.PositiveEvent, false);
        }

        // A five-star review named this cook. Every third brings an admirer.
        void Praise(string cook)
        {
            if (cook.NullOrEmpty()) return;
            try
            {
                // COOK OF THE MONTH
                MonthRoll();
                int m = monthNames.IndexOf(cook);
                if (m < 0) { monthNames.Add(cook); monthFives.Add(0); m = monthNames.Count - 1; }
                while (monthFives.Count < monthNames.Count) monthFives.Add(0);
                monthFives[m]++;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cook of the month's count: " + e, 81223583); }
            int at = praiseNames.IndexOf(cook);
            if (at < 0) { praiseNames.Add(cook); praiseFives.Add(0); at = praiseNames.Count - 1; }
            while (praiseFives.Count < praiseNames.Count) praiseFives.Add(0);
            praiseFives[at]++;
            if (praiseFives[at] % 3 != 0) return;
            fanOf = cook;
            fanUntil = Find.TickManager.TicksGame + 3 * Day;
            Messages.Message(cook + " has now been named in " + praiseFives[at] + " five-star reviews at " + Label + ". Somebody will come asking for anything by them: keep a plate of theirs in the stock.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // COOK OF THE MONTH: when the quadrum has turned, name the cook with the most mentions in the one gone by.
        void MonthRoll()
        {
            if (monthNames == null) monthNames = new List<string>();
            if (monthFives == null) monthFives = new List<int>();
            int now = GenDate.DaysPassed / 15;
            if (monthOf < 0) { monthOf = now; return; }
            if (now == monthOf) return;
            bool next = now == monthOf + 1;
            monthOf = now;
            string best = null; int most = 0;
            for (int i = 0; i < monthNames.Count && i < monthFives.Count; i++)
                if (monthFives[i] > most) { most = monthFives[i]; best = monthNames[i]; }
            monthNames.Clear(); monthFives.Clear();
            cookOfMonth = next ? best : null;
            cookOfMonthFives = cookOfMonth == null ? 0 : most;
            if (cookOfMonth == null || !Spawned) return;
            Pawn cook = null;
            foreach (Pawn c in Map.mapPawns.FreeColonistsSpawned) if (c.LabelShort == cookOfMonth) { cook = c; break; }
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CookOfTheMonth");
            if (cook != null && th != null && cook.needs != null && cook.needs.mood != null) cook.needs.mood.thoughts.memories.TryGainMemory(th);
            Messages.Message(cookOfMonth + " is " + Label + "'s cook of the month, named in " + most + (most == 1 ? " five-star review" : " five-star reviews") + " last quadrum. Their name is chalked on the sign.", cook != null ? new LookTargets(cook) : new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // For the ledger: the cooks the reviews have named.
        public string PraiseLine()
        {
            if (praiseNames == null || praiseNames.Count == 0) return null;
            var sb = new StringBuilder();
            for (int i = 0; i < praiseNames.Count && i < praiseFives.Count; i++)
                sb.Append((i == 0 ? "" : ", ") + praiseNames[i] + " " + praiseFives[i]);
            if (!cookOfMonth.NullOrEmpty()) sb.Append(". Cook of the month: " + cookOfMonth + " (" + cookOfMonthFives + " last quadrum)");
            return sb.ToString();
        }

        void JarNote(float silver, string server, string cook)
        {
            if (silver > 0f) jarSilver += silver;
            for (int k = 0; k < 2; k++)
            {
                string who = k == 0 ? server : cook;
                if (who.NullOrEmpty()) continue;
                int at = jarNames.IndexOf(who);
                if (at < 0) { jarNames.Add(who); jarPlates.Add(1); }
                else jarPlates[at]++;
            }
        }

        // REAL COINS IN THE JAR: silver lying by the bar is taken, up to so much; the ledger is lowered by what was.
        int TakeFromTill(int want)
        {
            if (want <= 0) return 0;
            int took = Mathf.Min(want, boxSilver);       // THE STRONGBOX: from the box first
            boxSilver -= took;
            var found = new List<Thing>();
            foreach (IntVec3 c in GenRadial.RadialCellsAround(InteractionCell, 4f, true))
            {
                if (!c.InBounds(Map)) continue;
                List<Thing> here = c.GetThingList(Map);
                for (int i = 0; i < here.Count; i++) if (here[i] != null && here[i].def == ThingDefOf.Silver) found.Add(here[i]);
            }
            for (int i = 0; i < found.Count && took < want; i++)
            {
                Thing s = found[i];
                int n = Mathf.Min(s.stackCount, want - took);
                if (n >= s.stackCount) s.Destroy(DestroyMode.Vanish);
                else { Thing part = s.SplitOff(n); if (!part.Destroyed) part.Destroy(DestroyMode.Vanish); }
                took += n;
            }
            earned -= took;
            if (dayTakings.Count > 0) dayTakings[dayTakings.Count - 1] -= took;
            return took;
        }

        // Shared out when the bar has shut and emptied: by plates, among those still here.
        void JarShare()
        {
            if (jarNames.Count == 0 || Hours || AnySeated) return;
            int total = 0;
            var here = new List<Pawn>();
            var plates = new List<int>();
            List<Pawn> colonists = Map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < jarNames.Count; i++)
                for (int c = 0; c < colonists.Count; c++)
                    if (colonists[c].LabelShort == jarNames[i]) { here.Add(colonists[c]); plates.Add(jarPlates[i]); total += jarPlates[i]; break; }
            float jar = jarSilver;
            jarNames.Clear(); jarPlates.Clear(); jarSilver = 0f;
            if (jar < 1f || total <= 0) { if (jar >= 1f) jarLine = "nobody was here to share " + Mathf.RoundToInt(jar) + " silver"; return; }
            bool coins = false;
            if (realJar)
            {
                int took = 0;
                try { took = TakeFromTill(Mathf.RoundToInt(jar)); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] real coins in the jar: " + e, 81223551); }
                if (took <= 0) { jarLine = "the takings had gone, and there was nothing to put in the jar"; return; }
                jar = took; coins = true;
            }
            ThoughtDef glad = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_TipsJar");
            string line = "";
            for (int i = 0; i < here.Count; i++)
            {
                float share = jar * plates[i] / total;
                if (coins)
                {
                    int n = Mathf.FloorToInt(share);
                    if (n > 0)
                    {
                        Building_Bed bed = here[i].ownership == null ? null : here[i].ownership.OwnedBed;
                        IntVec3 at = bed != null && bed.Spawned && bed.Map == Map ? bed.Position : here[i].Position;
                        Thing s = ThingMaker.MakeThing(ThingDefOf.Silver);
                        s.stackCount = n;
                        GenPlace.TryPlaceThing(s, at, Map, ThingPlaceMode.Near);
                        try { SaveUp(here[i], n, at); }          // SAVING UP
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] saving up: " + e, 81223820); }
                    }
                }
                line += (line.Length > 0 ? ", " : "") + here[i].LabelShort + " " + share.ToString("0.#") + " (" + plates[i] + (plates[i] == 1 ? " plate)" : " plates)");
                if (glad == null || here[i].needs == null || here[i].needs.mood == null) continue;
                Thought_Memory m = (Thought_Memory)ThoughtMaker.MakeThought(glad);
                m.SetForcedStage(share >= 10f || coins ? 1 : 0);
                here[i].needs.mood.thoughts.memories.TryGainMemory(m);
            }
            jarLine = Mathf.RoundToInt(jar) + " silver" + (coins ? ", in coin from the takings" : "") + ": " + line;
            Messages.Message("The tips jar at " + Label + " was shared out: " + jarLine + ".", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // The family meal: in the hour before opening, whoever of the host and the apprentice can is sent to eat a
        // staff meal from the stock ring.
        // HOT SAKE: winter, and a fire or a working stove in the ring.
        static readonly string[] sakeFires = { "Campfire", "FueledStove", "ElectricStove" };
        public bool HotSake
        {
            get
            {
                if (!Spawned || BarProgress.SeasonIndex(Map) != 3) return false;
                for (int k = 0; k < sakeFires.Length; k++)
                {
                    ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(sakeFires[k]);
                    if (def == null) continue;
                    List<Thing> all = Map.listerThings.ThingsOfDef(def);
                    for (int i = 0; i < all.Count; i++)
                    {
                        Thing t = all[i];
                        if (t == null || !t.Spawned || !t.Position.InHorDistOf(Position, StockRadius)) continue;
                        CompRefuelable fuel = t.TryGetComp<CompRefuelable>();
                        if (fuel != null) { if (fuel.HasFuel) return true; continue; }
                        CompPowerTrader power = t.TryGetComp<CompPowerTrader>();
                        if (power != null && power.PowerOn) return true;
                    }
                }
                return false;
            }
        }

        // RATTLED: shaken today, not yet charged for, and no tea to put it right.
        public bool Rattled { get { return Spawned && rattledDay == GenLocalDate.DayOfYear(Map) && !rattledUsed && collectedDay != rattledDay; } }

        void Rattle()
        {
            if (!Spawned || host == null || !host.Spawned || host.Map != Map) return;
            int day = GenLocalDate.DayOfYear(Map);
            if (rattledDay == day) return;
            string what = null;
            if (host.Drafted) what = "was called to arms";
            else if (host.InMentalState && host.MentalStateDef == MentalStateDefOf.SocialFighting) what = "got into a fight";
            else if (host.health != null && host.health.hediffSet != null && host.health.hediffSet.BleedRateTotal > 0.01f) what = "was hurt";
            if (what == null) return;
            rattledDay = day; rattledUsed = false; rattledWhy = what;
        }

        public bool Collected { get { return Spawned && collectedDay == GenLocalDate.DayOfYear(Map) && !collectedUsed; } }

        // TEA FOR THE COOK: one more plate of this cook's was eaten here today; yesterday's count names the top cook.
        void DayCook(string name)
        {
            int today = GenDate.DaysPassed;
            if (dayCooks == null) { dayCooks = new List<string>(); dayCookN = new List<int>(); }
            if (dayCooksOf != today) RollCooks(today);
            if (name.NullOrEmpty()) return;
            int at = dayCooks.IndexOf(name);
            if (at < 0) { dayCooks.Add(name); dayCookN.Add(0); at = dayCooks.Count - 1; }
            dayCookN[at]++;
        }

        void RollCooks(int today)
        {
            topCook = null;
            if (dayCooksOf == today - 1)
            {
                int best = 0;
                for (int i = 0; i < dayCooks.Count && i < dayCookN.Count; i++)
                    if (dayCookN[i] > best) { best = dayCookN[i]; topCook = dayCooks[i]; }
            }
            dayCooks.Clear(); dayCookN.Clear();
            dayCooksOf = today;
        }

        void CookTea()
        {
            if (!open || !Spawned) return;
            int today = GenDate.DaysPassed;
            if (dayCooks == null) { dayCooks = new List<string>(); dayCookN = new List<int>(); }
            if (dayCooksOf != today) RollCooks(today);
            if (cookTeaPending != null)
            {
                Pawn c = cookTeaPending;
                if (cookTeaDay != today || c.Dead || !c.Spawned || c.Map != Map) { cookTeaPending = null; return; }
                HediffDef calm = DefDatabase<HediffDef>.GetNamedSilentFail("OS_TeaCalm");
                if (calm != null && c.health != null && c.health.hediffSet.HasHediff(calm))
                {
                    cookTeaPending = null;
                    steadyCook = c; steadyDay = today; steadyUsed = false;
                    MoteMaker.ThrowText(c.DrawPos, Map, "Collected", new Color(0.8f, 1f, 0.8f), 3.5f);
                    Messages.Message(c.LabelShort + ", who cooked most of yesterday's plates at " + Label + ", has had a cup of tea before opening. Their first dish today will not come out below good.", new LookTargets(c), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (cookTeaDay == today || topCook.NullOrEmpty()) return;
            if (teaPending) return;                                  // the host's cup first
            Pawn cook = null;
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                if (p != null && p.LabelShort == topCook) { cook = p; break; }
            if (cook == null) { cookTeaDay = today; return; }
            if (cook == host)
            {
                // host and cook in one: their own tea break serves for both
                if (collectedDay == GenLocalDate.DayOfYear(Map)) { cookTeaDay = today; steadyCook = cook; steadyDay = today; steadyUsed = false; }
                return;
            }
            if (GenLocalDate.HourOfDay(Map) != openHour - 1) return;
            if (!Fit(cook, Map) || cook.Drafted) return;
            if (cook.CurJob != null && (cook.CurJob.playerForced || cook.CurJob.def == JobDefOf.Ingest)) return;
            Thing cup = null;
            List<Thing> cups = InReachAll("OS_TeaCup");
            for (int i = 0; i < cups.Count; i++)
                if (!cups[i].IsForbidden(cook) && cook.CanReserveAndReach(cups[i], PathEndMode.Touch, Danger.Some, 10, 1)) { cup = cups[i]; break; }
            if (cup == null) { cookTeaDay = today; return; }
            Job j = JobMaker.MakeJob(JobDefOf.Ingest, cup);
            j.count = 1;
            if (!cook.jobs.TryTakeOrderedJob(j, JobTag.Misc)) return;
            cookTeaDay = today;
            cookTeaPending = cook;
        }

        // Called where a dish is judged (Cooking.cs): a collected cook's first dish of the day is good at the least.
        public static void SteadyDish(Thing dish, Pawn cook)
        {
            if (dish == null || cook == null || cook.MapHeld == null) return;
            int today = GenDate.DaysPassed;
            foreach (Building_SushiBar bar in cook.MapHeld.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (bar == null || bar.steadyCook != cook || bar.steadyDay != today || bar.steadyUsed) continue;
                bar.steadyUsed = true;
                CompQuality cq = dish.TryGetComp<CompQuality>();
                if (cq != null && (int)cq.Quality < (int)QualityCategory.Good)
                {
                    cq.SetQuality(QualityCategory.Good, ArtGenerationContext.Colony);
                    MoteMaker.ThrowText(cook.DrawPos, cook.MapHeld, "A steady hand", new Color(0.8f, 1f, 0.8f), 3.5f);
                }
                return;
            }
        }

        void TeaBreak()
        {
            if (!open || !Spawned || host == null) return;
            int day = GenLocalDate.DayOfYear(Map);
            if (teaPending)
            {
                if (teaBreakDay != day) { teaPending = false; return; }
                HediffDef calm = DefDatabase<HediffDef>.GetNamedSilentFail("OS_TeaCalm");
                if (calm != null && host.health != null && host.health.hediffSet.HasHediff(calm))
                {
                    teaPending = false;
                    collectedDay = day; collectedUsed = false;
                    MoteMaker.ThrowText(host.DrawPos, Map, "Collected", new Color(0.8f, 1f, 0.8f), 3.5f);
                }
                return;
            }
            if (teaBreakDay == day || GenLocalDate.HourOfDay(Map) != openHour - 1) return;
            if (!Fit(host, Map) || host.Faction != Faction.OfPlayer) return;
            if (host.CurJob != null && (host.CurJob.playerForced || host.CurJob.def == JobDefOf.Ingest)) return;      // after the family meal
            Thing cup = null;
            List<Thing> cups = InReachAll("OS_TeaCup");
            for (int i = 0; i < cups.Count; i++)
                if (!cups[i].IsForbidden(host) && host.CanReserveAndReach(cups[i], PathEndMode.Touch, Danger.Some, 10, 1)) { cup = cups[i]; break; }
            if (cup == null) { teaBreakDay = day; return; }
            Job j = JobMaker.MakeJob(JobDefOf.Ingest, cup);
            j.count = 1;
            if (!host.jobs.TryTakeOrderedJob(j, JobTag.Misc)) return;
            teaBreakDay = day;
            teaPending = true;
        }

        // RUNG TOO OFTEN
        public int bellDay = -1;
        public List<string> bellNames = new List<string>();
        public List<int> bellCounts = new List<int>();
        public List<string> cooksToday = new List<string>();
        void BellDayCheck()
        {
            int today = GenDate.DaysPassed;
            if (bellDay == today) return;
            bellDay = today;
            if (bellNames == null) bellNames = new List<string>(); else bellNames.Clear();
            if (bellCounts == null) bellCounts = new List<int>(); else bellCounts.Clear();
            if (cooksToday == null) cooksToday = new List<string>(); else cooksToday.Clear();
        }
        public static void DishCooked(Pawn cook)
        {
            Map m = cook == null ? null : cook.MapHeld;
            if (m == null) return;
            foreach (Building_SushiBar b in m.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (b == null) continue;
                b.BellDayCheck();
                if (!b.cooksToday.Contains(cook.LabelShort)) b.cooksToday.Add(cook.LabelShort);
            }
        }
        void RangFor(Thing plate)
        {
            CompDish d = plate == null ? null : plate.TryGetComp<CompDish>();
            if (d == null || d.madeBy.NullOrEmpty()) return;
            BellDayCheck();
            int at = bellNames.IndexOf(d.madeBy);
            if (at < 0) { bellNames.Add(d.madeBy); bellCounts.Add(0); at = bellNames.Count - 1; }
            bellCounts[at]++;
            if (bellCounts[at] != 5) return;
            for (int i = 0; i < cooksToday.Count; i++) if (cooksToday[i] != d.madeBy) return;      // a second cook worked today
            List<Pawn> col = Map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < col.Count; i++)
            {
                if (col[i].LabelShort != d.madeBy) continue;
                ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_RunOffFeet");
                if (th != null && col[i].needs != null && col[i].needs.mood != null) col[i].needs.mood.thoughts.memories.TryGainMemory(th);
                MoteMaker.ThrowText(col[i].DrawPos, Map, "Run off their feet", new Color(1f, 0.75f, 0.6f), 4f);
                return;
            }
        }
        // SECOND HELPING: who last cooked a staff meal on this bar's map
        public Pawn staffCook;
        public static void StaffCooked(Pawn cook)
        {
            Map m = cook == null ? null : cook.MapHeld;
            if (m == null) return;
            foreach (Building_SushiBar b in m.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                if (b != null) b.staffCook = cook;
        }

        void FamilyMeal()
        {
            if (!familyMeal || !open || !Spawned) return;
            int day = GenLocalDate.DayOfYear(Map);
            if (familyDay == day || GenLocalDate.HourOfDay(Map) != openHour - 1) return;
            familyDay = day;
            int sat = 0;
            Pawn first = null;
            for (int k = 0; k < 2; k++)
            {
                Pawn p = k == 0 ? host : apprentice;
                if (p == null || !Fit(p, Map) || p.Faction != Faction.OfPlayer) continue;
                if (p.CurJob != null && p.CurJob.playerForced) continue;
                Thing meal = null;
                List<Thing> stock = InReachAll("OS_StaffMeal");
                for (int i = 0; i < stock.Count; i++)
                    if (!stock[i].IsForbidden(p) && p.CanReserveAndReach(stock[i], PathEndMode.Touch, Danger.Some, 10, 1)) { meal = stock[i]; break; }
                if (meal == null) continue;
                Job j = JobMaker.MakeJob(JobDefOf.Ingest, meal);
                j.count = 1;
                if (!p.jobs.TryTakeOrderedJob(j, JobTag.Misc)) continue;
                sat++;
                if (first == null) first = p;
            }
            if (sat == 0)
            {
                Messages.Message("There was no family meal at " + Label + " today: no staff meal within reach of the bar, or nobody free to eat it.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            MoteMaker.ThrowText(first.DrawPos, Map, "Family meal", new Color(1f, 0.9f, 0.6f), 3.5f);
            ThoughtDef glad = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_FamilyMeal");
            try
            {
                // SECOND HELPING: three meals or more, and the cook who made them is called to the table
                int meals = 0;
                List<Thing> left = InReachAll("OS_StaffMeal");
                for (int i = 0; i < left.Count; i++) meals += left[i].stackCount;
                Pawn c = staffCook;
                if (meals >= 3 && c != null && c != host && c != apprentice && !c.Dead && c.Spawned && c.Map == Map && Fit(c, Map) && c.Faction == Faction.OfPlayer && (c.CurJob == null || !c.CurJob.playerForced))
                {
                    Thing meal = null;
                    for (int i = 0; i < left.Count; i++)
                        if (!left[i].IsForbidden(c) && c.CanReserveAndReach(left[i], PathEndMode.Touch, Danger.Some, 10, 1)) { meal = left[i]; break; }
                    if (meal != null)
                    {
                        Job j = JobMaker.MakeJob(JobDefOf.Ingest, meal);
                        j.count = 1;
                        if (c.jobs.TryTakeOrderedJob(j, JobTag.Misc))
                        {
                            Messages.Message(c.LabelShort + " cooked the staff meals at " + Label + ", and there is plenty: they are called to sit down to the family meal as well.", new LookTargets(c), MessageTypeDefOf.PositiveEvent, false);
                            for (int k = 0; k < 2 && glad != null; k++)
                            {
                                Pawn p = k == 0 ? host : apprentice;
                                if (p == null || p.CurJobDef != JobDefOf.Ingest) continue;
                                if (p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(glad, c);
                                if (c.needs != null && c.needs.mood != null) c.needs.mood.thoughts.memories.TryGainMemory(glad, p);
                            }
                        }
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a second helping: " + e, 81223739); }
            if (sat < 2) return;
            if (glad == null) return;
            if (host.needs != null && host.needs.mood != null) host.needs.mood.thoughts.memories.TryGainMemory(glad, apprentice);
            if (apprentice.needs != null && apprentice.needs.mood != null) apprentice.needs.mood.thoughts.memories.TryGainMemory(glad, host);
        }

        // Every thing of this kind lying within the stock ring.
        List<Thing> InReachAll(string defName)
        {
            var found = new List<Thing>();
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (def == null || !Spawned) return found;
            List<Thing> all = Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
                if (all[i] != null && all[i].Spawned && all[i].Position.InHorDistOf(Position, StockRadius)) found.Add(all[i]);
            return found;
        }

        // NIGHT OWLS: keep them up while the late shift is on.
        void WakeOwls()
        {
            bool lantern = BarProgress.LanternNear(this);          // LANTERN LIT
            IReadOnlyList<Pawn> all = Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || p.Downed || p.RaceProps == null || !p.RaceProps.Humanlike) continue;
                if (p.Faction == null || p.Faction == Faction.OfPlayer || p.Faction.HostileTo(Faction.OfPlayer)) continue;
                if (p.IsPrisoner || p.HostFaction != null || p.InMentalState || p.jobs == null || p.GetLord() == null) continue;
                if (!Diners.NightOwl(p)) continue;
                if (!lantern && (p.thingIDNumber & 1) == 0) continue;       // LANTERN LIT: no light to find it by
                if (p.needs != null && p.needs.rest != null && p.needs.rest.CurLevel < 0.55f) p.needs.rest.CurLevel = 0.55f;
                if (!p.Awake() && p.CurJobDef == JobDefOf.LayDown) p.jobs.EndCurrentJob(JobCondition.InterruptForced);
            }
        }

        void LateShift()
        {
            bool late = LateShiftNow && open;
            if (late && lateOn)
            {
                try { WakeOwls(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the night owls: " + e, 81223529); }
            }
            if (late && !lateOn)
            {
                if (apprentice == null || covering || !Fit(apprentice, Map) || AnySeated) return;
                Pawn was = host; host = apprentice; apprentice = was;
                lateOn = true;
                Messages.Message("The late shift has begun at " + Label + ": " + host.LabelShort + " has the bar until " + LateShiftEnd + "h.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
            }
            else if (!late && lateOn && !AnySeated)
            {
                lateOn = false;
                if (apprentice != null && !covering) { Pawn was = host; host = apprentice; apprentice = was; }
            }
        }

        // TWO HOSTS: is the apprentice to serve beside the host just now?
        public bool SecondWanted
        {
            get { return twoHosts && SeatCount >= 5 && apprentice != null && !covering && !lateOn && !secondHands && Fit(apprentice, Map); }
        }

        // PICK THE SECOND POST
        public IntVec3 postPick;
        public bool postPicked;
        bool PostOk(IntVec3 c)
        {
            if (!c.IsValid || !c.InBounds(Map) || !c.Standable(Map) || c == InteractionCell || !c.InHorDistOf(InteractionCell, 4f)) return false;
            for (int i = 0; i < SeatCount; i++) if (SeatCell(i) == c) return false;
            return true;
        }

        // Two cells along the bar from the host's post, on whichever side can be stood on.
        public IntVec3 SecondPost
        {
            get
            {
                if (postPicked && PostOk(postPick)) return postPick;
                IntVec3 at = InteractionCell, along = Rotation.RighthandCell;
                for (int k = 0; k < 2; k++)
                {
                    IntVec3 c = at + along * (k == 0 ? 2 : -2);
                    if (c.InBounds(Map) && c.Standable(Map)) return c;
                }
                return at;
            }
        }

        public bool SecondAtPost
        {
            get { return SecondWanted && apprentice.CurJobDef == TendDef && apprentice.Position.InHorDistOf(SecondPost, 1.9f); }
        }

        void CallSecond()
        {
            if (!SecondWanted || TendDef == null) return;
            if (apprentice.CurJobDef == TendDef) return;
            if (apprentice.CurJob != null && apprentice.CurJob.playerForced) return;
            IntVec3 post = SecondPost;
            if (!apprentice.CanReach(post, PathEndMode.OnCell, Danger.Some)) return;
            Job j = JobMaker.MakeJob(TendDef, this, post);
            apprentice.jobs.StartJob(j, JobCondition.InterruptForced, null, true, true);
        }

        void CallHost()
        {
            try { CallSecond(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] calling the second host: " + e, 81223518); }
            if (!HostAvailable || TendDef == null) return;
            if (host.CurJobDef == TendDef) return;
            if (host.CurJob != null && host.CurJob.playerForced) return;
            if (!host.CanReach(InteractionCell, PathEndMode.OnCell, Danger.Some)) return;
            Job j = JobMaker.MakeJob(TendDef, this, InteractionCell);
            host.jobs.StartJob(j, JobCondition.InterruptForced, null, true, true);
        }

        // ---- every 250 ticks (BarMap)
        public void BarTick()
        {
            int now = Find.TickManager.TicksGame;
            FitSeats();
            for (int i = 0; i < seats.Count; i++)
            {
                Pawn p = seats[i];
                if (p == null) continue;
                JobDriver_DineAtBar d = p.Dead || !p.Spawned || p.jobs == null ? null : p.jobs.curDriver as JobDriver_DineAtBar;
                if (d == null || d.Bar != this) seats[i] = null;
            }
            try { TidyOrders(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] tidying the orders: " + e, 81223648); }
            try { ReopenNotice(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reopening night: " + e, 81223676); }
            try { CakeStandWatch(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cake stand: " + e, 81223701); }
            try { ChairWatch(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the empty chair: " + e, 81223695); }
            try { TallySettle(false); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] settling the tally: " + e, 81223679); }
            try { HotNotice(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] hot day, cold plates: " + e, 81223661); }
            try { Reserve(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reserving a pointed-at fish: " + e, 81223651); }
            try { PriceWar(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a price war: " + e, 81223645); }
            try { StarCheck(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a new star: " + e, 81223644); }
            try { ApologyBack(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the host back from the apology: " + e, 81223637); }
            if (host != null && (host.Dead || host.Destroyed || host.Faction != Faction.OfPlayer)) host = null;
            if (apprentice != null && (apprentice.Dead || apprentice.Destroyed || apprentice.Faction != Faction.OfPlayer)) apprentice = null;
            try { LateShift(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the late shift: " + e, 81223438); }
            StandIn();
            try { NorenWatch(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the curtain: " + e, 81223574); }
            try { OutingBack(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the staff outing: " + e, 81223567); }
            if (DayOffToday)
            {
                // CLOSED SIGN: notes under the door
                int nh = GenLocalDate.HourOfDay(Map);
                if (nh != noteHour)
                {
                    noteHour = nh;
                    if (open && nh >= openHour && nh < closeHour && doorNotes < 5 && Rand.Chance(0.1f + reputation / 250f))
                    {
                        doorNotes++;
                        MoteMaker.ThrowText(DrawPos, Map, "A note under the door", new Color(0.95f, 0.95f, 0.85f), 3.5f);
                    }
                }
                missDay = (GenLocalDate.DayOfYear(Map) + 1) % 60; missLeft = 3 + doorNotes;
            }
            else if (doorNotes > 0 && missDay != GenLocalDate.DayOfYear(Map)) doorNotes = 0;
            try { FeedTanks(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] feeding the tank: " + e, 81223508); }
            try { WaterHerbs(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] watering the herbs: " + e, 81223520); }
            try { HangoverBreakfast(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the hangover breakfast: " + e, 81223564); }
            try { HostPlate(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the host's plate: " + e, 81223543); }
            try { CoinLuck(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the good-luck coin's season: " + e, 81223556); }
            try { FeedBowl(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cat's bowl: " + e, 81223552); }
            try { PointOrders(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] ordering a pointed-at fish: " + e, 81223507); }
            try { PoachCrowd(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] poaching the crowd: " + e, 81223505); }
            try { EarlyQueue(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the queue for tomorrow: " + e, 81223459); }
            try { LastPlates(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the last plates: " + e, 81223716); }
            try { LeftoverSlices(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] leftover slices: " + e, 81223703); }
            try { CloseUp(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] closing up: " + e, 81223455); }
            try { CallMusician(); Tune(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the house musician: " + e, 81223453); }
            try { JarShare(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] sharing out the tips jar: " + e, 81223450); }
            try { FamilyMeal(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the family meal: " + e, 81223448); }
            try { StageLockIn(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] staging the lock-in: " + e, 81223563); }
            try { if (this.IsHashIntervalTick(2500)) MonthRoll(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cook of the month: " + e, 81223584); }
            try { SeasonChange(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the season's change: " + e, 81223571); }
            try { DinnerBell(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the dinner bell: " + e, 81223561); }
            try { TeaBreak(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the tea break: " + e, 81223486); }
            try { CookTea(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] tea for the cook: " + e, 81223620); }
            try { Rattle(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the rattled host: " + e, 81223621); }
            try
            {
                dayInStock = false;
                ThingDef ofTheDay = BarProgress.FishOfDay;
                if (ofTheDay != null)
                {
                    List<Thing> have = Stock();
                    for (int i = 0; i < have.Count; i++)
                    {
                        CompDish hc = have[i].TryGetComp<CompDish>();
                        if (hc != null && hc.fish == ofTheDay) { dayInStock = true; break; }
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sign of the day: " + e, 81223457); }
            Requests(now);
            Murmur();
            LastOrders();
            try { Festival(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the festival night: " + e, 81223417); }
            try { ReturnVisit(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pupil returns the visit: " + e, 81223693); }
            try { LastPour(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the last pour: " + e, 81223837); }
            try { EarlyBird(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the early bird: " + e, 81223836); }
            try { Brazier(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the brazier: " + e, 81223833); }
            try { ChimeRings(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the chime rings: " + e, 81223832); }
            try { CoinForSale(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stolen coin for sale: " + e, 81223831); }
            try { CatGift(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a present from the cat: " + e, 81223821); }
            try { Choir(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the eel choir: " + e, 81223813); }
            try { PlatesWalk(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the mimic on the plate: " + e, 81223810); }
            try { FishOrders(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the fish that orders: " + e, 81223808); }
            try { WordAtDoor(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a word at the door: " + e, 81223728); }
            try { CornerTagVisit(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the name on the corner: " + e, 81223724); }
            try { RotaDoor(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the rota on the door: " + e, 81223719); }
            try { ReadParty(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading the party: " + e, 81223710); }
            try { PatronPost(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the patron's letters: " + e, 81223700); }
            try { MasterVisit(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the master's visit: " + e, 81223532); }
            try { Exports(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bar's export orders: " + e, 81223435); }
            try { StandingOrders(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bar's standing orders: " + e, 81223431); }
            try
            {
                // a rare fish on show (BarProgress.ShowCrowd): looked for a few times a day, while the bar is open
                if (open && Hours && !BanquetOn && now % 5000 < 250)
                {
                    ThingDef shown = BarProgress.ShowCrowd(this);
                    if (shown != null)
                    {
                        bool came = Invite();
                        Find.LetterStack.ReceiveLetter("A fish worth seeing", "Word has gone round that there is a live " + shown.label + " in the show tank at " + Label + ". " + (came ? "A party of visitors has come to look at it, and they will want feeding." : "People will be coming to look at it.") + "\n\nEach rare kind of fish draws a crowd like this once.", LetterDefOf.PositiveEvent, new LookTargets(this));
                        if (!came) nextDiners = Math.Min(nextDiners, now + Day / 4);
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the show tank: " + e, 81223428); }
            try { Mop(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the mop and bucket: " + e, 81223605); }
            try { Inspection(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the health inspector: " + e, 81223415); }
            try { CatCheck(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bar's cat: " + e, 81223404); }
            try { if (this.IsHashIntervalTick(250)) CardAnswer(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a card from the bar: " + e, 81223593); }
            try { Birthday(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a regular's birthday: " + e, 81223410); }
            try { Anniversary(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bar's anniversary: " + e, 81223472); }
            try { Wedding(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the wedding party: " + e, 81223442); }
            try { CoupleVisit(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the couple's anniversary: " + e, 81223537); }
            try { Bookings(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bar's bookings: " + e, 81223401); }
            int season = BarProgress.SeasonStyle(Map);
            if (season != seasonStyle)
            {
                if (seasonStyle >= 0 && season != Diners.Any && open)
                    Messages.Message("The season has turned. At " + Label + ", " + Diners.TasteLabel(season) + " is now in season, and is reviewed half a star better.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                seasonStyle = season;
            }
            Rival.Tidy();
            try { Banquet(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the banquet: " + e, 81223391); }
            if (!open || !Hours || !HostAvailable) return;
            try { OpenUp(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] opening up: " + e, 81223565); }
            if (SetOutPending) return;                  // OPENING UP: nobody is seated until the counter is set
            try { SendOff(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the caravan send-off: " + e, 81223568); }
            try { if (this.IsHashIntervalTick(60)) Candle(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the birthday candle: " + e, 81223592); }
            if (AnySeated) CallHost();
            List<Thing> stock = Stock();
            HouseCheck(stock);
            if (stock.Count == 0) return;
            if (now >= nextDiners && !BanquetOn) CallDiners(now);
            if (!BanquetOn && Rand.Chance(0.25f))
            {
                try { Regulars.Arrive(this); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a regular arriving: " + e, 81223383); }
            }
            // a critic, if one is here or due, is seated before anybody
            try
            {
                Pawn critic = BanquetOn ? null : Critic.Tick(this, now);
                if (critic != null)
                    for (int i = 0; i < SeatCount; i++)
                        if (SeatFree(i) && critic.CanReach(SeatCell(i), PathEndMode.OnCell, Danger.Some)) { Seat(critic, i); break; }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the critic: " + e, 81223385); }
            float chance = BanquetOn || BookedNow || WeddingNow ? 1f : (0.3f + reputation / 180f) * HourCrowd * (ReopenNow ? 1.5f : 1f);
            if (HappyNow) chance *= 1.5f;
            if (SecondAtPost) chance *= 1.5f;        // TWO HOSTS
            if (IllTalk) chance *= 0.6f;
            chance *= SignDraw;
            chance *= LuckyDraw;
            chance *= BarProgress.CaseDraw(this);       // THE DISPLAY CASE (DisplayCase.cs)
            if (BarProgress.ShelfBottlesNear(this) >= Building_BottleShelf.Following) chance *= 1.1f;
            if (FestivalNow) chance *= 2f;
            if (LeviathanSea.WatchedToday(Map)) chance *= 1.5f;     // WHALE WATCHERS (Leviathan.cs)
            bool missed = missLeft > 0 && missDay == GenLocalDate.DayOfYear(Map);
            if (missed) chance = 1f;        // the day after a day off
            try { QueueTidy(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the queue at the bar: " + e, 81223399); }
            bool full = true;
            for (int i = 0; i < SeatCount; i++)
            {
                if (!SeatFree(i)) continue;
                if (heldUntil > now && i == SeatCount - 1 && !BanquetOn) continue;     // held for a booking (that will not come)
                if (i == SeatCount - 1 && !BanquetOn && !WeddingNow && HouseSeatKept) continue;     // HOUSEHOLD'S SEAT
                if (i == 0 && CornerOn)
                {
                    // THE REGULARS' CORNER: a regular from the queue, or one who is about, and nobody else
                    Pawn reg = null;
                    for (int q = 0; q < queue.Count && reg == null; q++)
                        if (Regulars.Is(queue[q])) { reg = queue[q]; queue.RemoveAt(q); queued.RemoveAt(q); }
                    if (reg == null) reg = BarMap.Of(Map).PickRegular(this, SeatCell(i));
                    if (reg != null && reg.CanReach(SeatCell(i), PathEndMode.OnCell, Danger.Some))
                    {
                        Seat(reg, i);
                        JobDriver_DineAtBar cornered = reg.jobs == null ? null : reg.jobs.curDriver as JobDriver_DineAtBar;
                        if (cornered != null) cornered.corner = true;
                    }
                    continue;
                }
                // whoever has queued longest has the seat
                if (queue.Count > 0)
                {
                    int at = GoldInQueue();
                    if (at < 0)
                    {
                        at = 0;
                        try { at = Greet(); }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] greeting at the door: " + e, 81223445); }
                    }
                    Pawn first = queue[at];
                    // SEATS FOR TWO
                    Pawn pairHalf = null; int pairAt = -1; bool pairWaits = false;
                    try
                    {
                        pairHalf = PairFor(first);
                        if (pairHalf != null)
                        {
                            pairAt = PairSeat(i, pairHalf, now);
                            if (pairAt < 0)
                            {
                                pairHalf = null;
                                int other = -1;
                                for (int q = 0; q < queue.Count && other < 0; q++) if (Regulars.OtherHalf(queue[q]) == null) other = q;
                                if (other < 0) pairWaits = true;
                                else { at = other; first = queue[at]; }
                            }
                        }
                    }
                    catch (Exception e) { pairHalf = null; pairAt = -1; Log.ErrorOnce("[Open Seas] seats for two: " + e, 81223704); }
                    if (pairWaits) { full = false; continue; }
                    queue.RemoveAt(at); queued.RemoveAt(at);
                    if (first.CanReach(SeatCell(i), PathEndMode.OnCell, Danger.Some))
                    {
                        if (earlyIds.Remove(first.thingIDNumber)) earlySeated++;
                        Seat(first, i);
                        if (pairHalf != null && pairAt >= 0)
                        {
                            try
                            {
                                int hq = queue.IndexOf(pairHalf);
                                if (hq >= 0) { queue.RemoveAt(hq); queued.RemoveAt(hq); }
                                Seat(pairHalf, pairAt);
                                pairsSeated++;
                                Messages.Message(first.LabelShort + " and " + pairHalf.LabelShort + " waited for two seats together at " + Label + ", and have sat down side by side.", new LookTargets(this), MessageTypeDefOf.SilentInput, false);
                            }
                            catch (Exception e) { Log.ErrorOnce("[Open Seas] seating the other half: " + e, 81223705); }
                        }
                        try { GoldSeated(first, now); }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] the gold card's guest: " + e, 81223490); }
                        continue;
                    }
                }
                full = false;
                if (!Rand.Chance(chance)) continue;
                Pawn guest = BarMap.Of(Map).PickGuest(this, SeatCell(i));
                if (guest == null) break;
                Seat(guest, i);
                try { GoldSeated(guest, now); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the gold card's guest: " + e, 81223491); }
                if (missed)
                {
                    MoteMaker.ThrowText(guest.DrawPos, Map, "Missed the place", new Color(1f, 0.9f, 0.6f), 3.5f);
                    if (--missLeft <= 0) { missed = false; chance = (0.3f + reputation / 180f) * HourCrowd; }
                }
            }
            if (full && !BanquetOn && queue.Count < QueueMost && Rand.Chance(chance * 0.5f))
            {
                Pawn joiner = BarMap.Of(Map).PickGuest(this, SeatCell(0));
                if (joiner != null && !queue.Contains(joiner))
                {
                    queue.Add(joiner); queued.Add(now);
                    bool stays = true;
                    try { stays = ToldWait(joiner, now); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] told the wait: " + e, 81223674); }
                    if (!stays) return;
                    MoteMaker.ThrowText(joiner.DrawPos, Map, "Queues for " + Label, new Color(0.85f, 0.95f, 1f), 3.5f);
                    if (queue.Count >= 3 && queueDay != GenLocalDate.DayOfYear(Map))
                    {
                        queueDay = GenLocalDate.DayOfYear(Map);
                        nextDiners = Math.Min(nextDiners, now + Day / 2);
                        Messages.Message("There is a queue at " + Label + ". People passing have noticed, and more will come.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
            }
        }

        // The gold card. Where in the queue a gold-card regular is waiting (the first of them), or -1.
        int GoldInQueue()
        {
            for (int i = 0; i < queue.Count; i++)
                if (queue[i] != null && Regulars.Gold(queue[i])) return i;
            return -1;
        }

        // A diner has just been seated. If they hold a gold card and a season has passed, one of their
        // party is the friend of means they have brought, who goes to the head of the queue.
        // THE GOLD CARD'S SEAT: true if this gold-card regular has just eaten in the seat that is theirs. The
        // first seat they eat at with the card is named for them; plates of those no longer regulars come down.
        bool GoldSeat(Pawn diner)
        {
            if (diner == null || !diner.Spawned) return false;
            if (goldSeatIds == null) { goldSeatIds = new List<int>(); goldSeats = new List<IntVec3>(); goldSeatNames = new List<string>(); }
            int at = goldSeatIds.IndexOf(diner.thingIDNumber);
            if (!Regulars.Gold(diner))
            {
                if (at >= 0 && !Regulars.Is(diner)) { goldSeatIds.RemoveAt(at); goldSeats.RemoveAt(at); goldSeatNames.RemoveAt(at); }
                return false;
            }
            if (at >= 0) return goldSeats[at] == diner.Position;
            if (goldSeats.Contains(diner.Position)) return false;        // somebody else's plate is on this one
            if (goldSeatIds.Count >= 8) { goldSeatIds.RemoveAt(0); goldSeats.RemoveAt(0); goldSeatNames.RemoveAt(0); }
            goldSeatIds.Add(diner.thingIDNumber); goldSeats.Add(diner.Position); goldSeatNames.Add(diner.LabelShortCap);
            Messages.Message(diner.LabelShort + ", who holds a gold card at " + Label + ", has named this seat as theirs. A brass plate with their name goes up at it; eating there their reviews will be half a star better.", new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            return false;
        }

        // A FRIEND'S FIRST ORDER: this diner is the friend a gold-card regular brought and has just eaten what
        // they were told to have. True the once; the friend is forgotten either way.
        public bool FriendOrdered(Pawn diner, ThingDef dish)
        {
            if (diner == null || diner != goldFriend) return false;
            bool same = dish != null && dish == goldFriendDish;
            goldFriend = null; goldFriendDish = null;
            return same;
        }

        void GoldSeated(Pawn diner, int now)
        {
            if (BanquetOn || !Regulars.Gold(diner)) return;
            Pawn friend = Regulars.GoldGuest(diner);
            if (friend == null) return;
            if (!queue.Contains(friend)) { queue.Insert(0, friend); queued.Insert(0, now); }
            goldFriend = friend; goldFriendDish = Regulars.Usual(diner);        // A FRIEND'S FIRST ORDER
            MoteMaker.ThrowText(friend.DrawPos, Map, "Brought by " + diner.LabelShort, new Color(1f, 0.88f, 0.4f), 3.5f);
            Messages.Message(diner.LabelShort + ", who holds a gold card at " + Label + ", has brought " + friend.LabelShort + " along: a friend of means, who will dine as a magnate does and has the next seat.", new LookTargets(friend), MessageTypeDefOf.PositiveEvent, false);
        }

        // Greeting at the door. Which of the queue has the next seat: the first, unless the host knows a regular
        // further back, who is then met and brought in ahead, with the rest of the queue looking on.
        int Greet()
        {
            if (queue.Count < 2 || !HostAvailable || BanquetOn) return 0;
            int who = -1;
            for (int i = 0; i < queue.Count; i++)
                if (queue[i] != null && Knows(queue[i])) { who = i; break; }
            if (who <= 0) return 0;         // nobody known, or they were first anyway
            Pawn regular = queue[who];
            if (!greeted.Contains(regular.thingIDNumber)) greeted.Add(regular.thingIDNumber);
            for (int i = 0; i < queue.Count; i++)
                if (i != who && queue[i] != null && !Regulars.Is(queue[i]) && !greetSaw.Contains(queue[i].thingIDNumber)) greetSaw.Add(queue[i].thingIDNumber);
            while (greetSaw.Count > 40) greetSaw.RemoveAt(0);
            while (greeted.Count > 20) greeted.RemoveAt(0);
            MoteMaker.ThrowText(regular.DrawPos, Map, "Met at the door by " + host.LabelShort, new Color(1f, 0.9f, 0.6f), 3.5f);
            return who;
        }

        // The soup course: a pot of stock from the ring becomes a cup in front of this diner. False if there is none.
        public const string MisoName = "OS_Miso";
        public const string AgedMisoName = "OS_AgedMiso";
        public bool lastSoupAged;                   // MISO CROCK: and the miso was aged (read at once by the driver; not saved)
        public bool lastSoupMiso;                   // MISO: the soup just begun was made with miso (read at once by the driver; not saved)

        public bool BeginSoup(Pawn diner) { return BeginSoup(diner, false); }
        public bool BeginSoup(Pawn diner, bool menu)      // menu: THE TASTING MENU, served whether or not the course is on
        {
            lastSoupMiso = false; lastSoupAged = false;
            if ((!soupCourse && !menu) || diner == null || BanquetOn || WeddingNow) return false;
            Thing pot = InReach(Cooking.StockName);
            if (pot == null) return false;
            UseNote(pot);
            Thing used = pot.stackCount > 1 ? pot.SplitOff(1) : pot;
            if (!used.Destroyed) used.Destroy(DestroyMode.Vanish);
            Thing tub = InReach(AgedMisoName);          // MISO CROCK: the aged first
            if (tub != null) lastSoupAged = true;
            else tub = InReach(MisoName);
            if (tub != null)
            {
                UseNote(tub);
                Thing paste = tub.stackCount > 1 ? tub.SplitOff(1) : tub;
                if (!paste.Destroyed) paste.Destroy(DestroyMode.Vanish);
                lastSoupMiso = true;
            }
            MoteMaker.ThrowText(diner.DrawPos, Map, lastSoupAged ? "A bowl of aged miso soup" : lastSoupMiso ? "A bowl of miso soup" : "A cup of clear stock", new Color(0.95f, 0.9f, 0.7f), 3.5f);
            return true;
        }

        // Did this diner watch a regular being met at the door? Then they want to be one.
        public bool SawGreeting(Pawn p)
        {
            return p != null && greetSaw.Contains(p.thingIDNumber);
        }

        // The queue is kept honest: those who have left the map or the visit are dropped, those who have waited too
        // long give up, and the rest are walked back to the bar if they have drifted off.
        void QueueTidy(int now)
        {
            while (queued.Count < queue.Count) queued.Add(now);
            Thing bench = queue.Count > 0 ? BarProgress.BenchNear(this) : null;
            Thing menuStand = queue.Count > 0 ? BarProgress.MenuStand(this) : null;        // READING THE MENU
            if (queue.Count == 0 && menuGoing.Count > 0) menuGoing.Clear();
            if (queue.Count == 0 && queueTea.Count > 0) queueTea.Clear();
            if (queue.Count == 0 && queueSnack.Count > 0) queueSnack.Clear();
            bool bowl = false;
            try { bowl = queue.Count > 0 && !BanquetOn && HostAvailable && BarProgress.SnackBowlNear(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the snack bowl: " + e, 81223730); }
            if (queue.Count == 0 && ticketCalled.Count > 0) ticketCalled.Clear();
            for (int i = queue.Count - 1; i >= 0; i--)
            {
                Pawn p = queue[i];
                if (p == null || !BarMap.IsGuest(p) || p.Map != Map || p.jobs.curDriver is JobDriver_DineAtBar) { queue.RemoveAt(i); queued.RemoveAt(i); continue; }
                if (bench != null && !queueTea.Contains(p.thingIDNumber) && p.Position.InHorDistOf(bench.Position, 2.9f) && HostAvailable && host.CurJobDef == TendDef && Rand.Chance(0.3f))
                {
                    Thing pot = Tea();
                    if (pot != null)
                    {
                        queueTea.Add(p.thingIDNumber);
                        if (++benchCups >= 3)
                        {
                            benchCups = 0;
                            UseNote(pot);
                            Thing used = pot.stackCount > 1 ? pot.SplitOff(1) : pot;
                            if (!used.Destroyed) used.Destroy(DestroyMode.Vanish);
                        }
                        Pay(Rand.RangeInclusive(2, 5));
                        queued[i] = now;
                        MoteMaker.ThrowText(p.DrawPos, Map, "Tea while they wait", new Color(0.75f, 0.95f, 0.7f), 3.5f);
                    }
                }
                try
                {
                    // SNACK BOWL ON THE COUNTER
                    if (bowl && !queueSnack.Contains(p.thingIDNumber) && Rand.Chance(0.1f) && BarSnack(p))
                    {
                        queueSnack.Add(p.thingIDNumber);
                        bowlOffers++;
                        queued[i] = now;
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the snack bowl in the queue: " + e, 81223731); }
                bool ticketed = tickets && bench != null && i >= 2;         // NUMBERED TICKETS
                if (now - queued[i] > QueueFor * (ticketed ? 3 : bench != null ? 2 : 1))
                {
                    queue.RemoveAt(i); queued.RemoveAt(i);
                    Building_SushiBar over = Sister;        // SISTER BARS
                    if (over != null && over.open && over.Hours && !over.BanquetOn && over.queue.Count < QueueMost && !over.queue.Contains(p))
                    {
                        over.queue.Add(p); over.queued.Add(now);
                        MoteMaker.ThrowText(p.DrawPos, Map, "Sent over to " + over.Label, new Color(0.75f, 0.95f, 0.7f), 3.5f);
                        continue;
                    }
                    reputation = Mathf.Max(0f, reputation - 0.5f);
                    MoteMaker.ThrowText(p.DrawPos, Map, "Gave up queueing", new Color(1f, 0.5f, 0.4f), 3.5f);
                    continue;
                }
                if (ticketed)
                {
                    try { LookRound(p); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] take a number: " + e, 81223675); }
                    continue;                           // they keep their place and wander
                }
                try { if (ReadMenu(p, i, menuStand)) continue; }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] reading the menu: " + e, 81223671); }
                if (tickets && bench != null && !ticketCalled.Contains(p.thingIDNumber))
                {
                    ticketCalled.Add(p.thingIDNumber);
                    if (!p.Position.InHorDistOf(bench.Position, 2.9f)) { MoteMaker.ThrowText(p.DrawPos, Map, "Number up!", new Color(1f, 0.9f, 0.5f), 3.5f); Sound("OS_Bar_HandBell"); }
                }
                if (p.CurJobDef == JobDefOf.Goto) continue;
                if (bench != null ? p.Position.InHorDistOf(bench.Position, 2.9f) : p.Position.InHorDistOf(Position, 6.9f)) continue;
                IntVec3 near;
                Map map = Map;
                if (CellFinder.TryFindRandomCellNear(bench != null ? bench.Position : SeatCell(1), map, bench != null ? 1 : 4, delegate(IntVec3 c) { return c.Standable(map) && !c.Fogged(map) && p.CanReach(c, PathEndMode.OnCell, Danger.Some); }, out near))
                    p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, near), JobCondition.InterruptForced, null, false, true);
            }
        }

        void Seat(Pawn guest, int i)
        {
            if (DineDef == null) return;
            // THE PATRON SITS
            IntVec3 sitAt = SeatCell(i);
            bool asPatron = false;
            try
            {
                if (!BanquetOn) patronPawn = null;
                else if (!patronName.NullOrEmpty() && (patronPawn == null || patronPawn.Dead || !patronPawn.Spawned || patronPawn.Map != Map))
                {
                    Thing stool = BarProgress.PatronSeatNear(this);
                    if (stool != null && stool.Position.Standable(Map) && stool.Position.GetFirstPawn(Map) == null && guest.CanReach(stool.Position, PathEndMode.OnCell, Danger.Some))
                    { sitAt = stool.Position; asPatron = true; }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the patron sits: " + e, 81223694); sitAt = SeatCell(i); asPatron = false; }
            Job j = JobMaker.MakeJob(DineDef, this, sitAt);
            j.count = i;
            guest.jobs.StartJob(j, JobCondition.InterruptForced, null, false, true);
            if (guest.CurJobDef != DineDef) return;
            try { ReadyAtSeat(guest); }         // STAND BY
            catch (Exception e) { Log.ErrorOnce("[Open Seas] staff standing by: " + e, 81223745); }
            seats[i] = guest;
            if (asPatron) { patronPawn = guest; MoteMaker.ThrowText(guest.DrawPos, Map, "The patron takes their seat", new Color(1f, 0.82f, 0.35f), 5f); }
            Sound(Critic.Is(guest) ? "OS_Bar_Gong" : "OS_Bar_Bell");
            Rival.Seated(this, guest, Find.TickManager.TicksGame);
            if (BookedNow)
            {
                JobDriver_DineAtBar booker = guest.jobs.curDriver as JobDriver_DineAtBar;
                if (booker != null)
                {
                    booker.booked = true; bookings--;
                    if (bookWish > 0) { booker.wish = bookWish; booker.wishName = bookName; bookWish = 0; }
                }
            }
            if (LastOrdersNow)
            {
                JobDriver_DineAtBar latecomer = guest.jobs.curDriver as JobDriver_DineAtBar;
                if (latecomer != null) latecomer.late = true;
            }
            ThingDef pointedAt = null;
            if (!BanquetOn && Rand.Chance(BarProgress.ShowTankNear(this) ? 0.5f : 0.25f))
            {
                try
                {
                    List<ThingDef> swimming = BarProgress.TankFish(this);
                    JobDriver_DineAtBar driver = guest.jobs.curDriver as JobDriver_DineAtBar;
                    if (swimming.Count > 0 && driver != null) { pointedAt = swimming.RandomElement(); driver.pointed = pointedAt; }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a diner pointing at the tank: " + e, 81223397); }
            }
            BarMap.Of(Map).Dined(guest);
            ThingDef usual = Regulars.Usual(guest);
            MoteMaker.ThrowText(guest.DrawPos, Map, Diners.Describe(guest) + (usual == null ? "" : ", the usual: " + usual.label) + (pointedAt == null ? "" : ", points at the " + pointedAt.label), new Color(0.85f, 0.95f, 1f), 4f);
            CallHost();
        }

        // A party that came for the bar: the game's own visitors, asked for from here.
        void CallDiners(int now)
        {
            float days = Mathf.Lerp(3.2f, 1.1f, reputation / 100f);
            nextDiners = now + Mathf.RoundToInt(days * Day * Rand.Range(0.8f, 1.3f));
            if (reputation < 5f && reviews < 3) return;         // nobody has heard of the place yet
            if (BarMap.Of(Map).GuestCount() > 0) return;       // there are people to feed already
            bool big = talkBig;
            if (Invite())
            {
                talkBig = false;
                Messages.Message(big && TalkDish != null ? "They have been talking in town about the " + TalkDish.label + " at " + Label + ". A large party has come to eat, and one of them wants that dish."
                    : "Word of " + Label + " has got about. These visitors have come to eat.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            else nextDiners = now + Day / 2;
        }

        // ---- the bar's own anniversary
        // THE ANNIVERSARY EVENING
        public bool plaqueMade;
        public int soldStreak;                      // SELL-OUT STREAK: days running the bar has sold out
        public int ironDay = -1;                    // THE IRON AT THE BAR: the day its story was last told
        List<int> annivFed = new List<int>();       // regulars who have had their plate on the house this anniversary (not saved)

        void MakePlaque()
        {
            if (plaqueMade || !Spawned) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FoundingPlaque");
            if (def == null) return;
            plaqueMade = true;
            Thing plaque = ThingMaker.MakeThing(def);
            CompPlaque c = plaque.TryGetComp<CompPlaque>();
            if (c != null) { c.bar = Label; c.date = "day " + (firstDoy + 1) + " of the year " + firstYear; }
            Thing boxed = def.Minifiable ? (Thing)MinifyUtility.MakeMinified(plaque) : plaque;
            GenPlace.TryPlaceThing(boxed, InteractionCell, Map, ThingPlaceMode.Near);
            Messages.Message("A brass plaque has been made for " + Label + " with the day of its first plate on it. Hang it near the bar: reviews on every anniversary kept under it are half a star better.", new LookTargets(boxed), MessageTypeDefOf.PositiveEvent, false);
        }

        public bool AnniversaryOn
        {
            get { return Spawned && firstYear >= 0 && GenLocalDate.DayOfYear(Map) == firstDoy && GenLocalDate.Year(Map) > firstYear; }
        }

        void Anniversary()
        {
            if (!AnniversaryOn || !open) return;
            int year = GenLocalDate.Year(Map), h = GenLocalDate.HourOfDay(Map);
            if (annivYear != year)
            {
                if (h < openHour - 2 || h >= closeHour) return;
                annivYear = year;
                annivCalled = false;
                annivFed.Clear();
                try { MakePlaque(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the founding plaque: " + e, 81223573); }
                int years = year - firstYear;
                Find.LetterStack.ReceiveLetter("The bar's anniversary",
                    "It is " + years + (years == 1 ? " year" : " years") + " to the day since " + Label + " served its first plate.\n\nEvery regular has been asked for this evening, from " + PartyHour + "h. By custom the house charges half today, and every review of the day counts double for the bar's name, for good or ill. Stock the ring well.",
                    LetterDefOf.PositiveEvent, new LookTargets(this));
                try { GuestBook.ReadOut(Map, Label); }       // THE BOOK'S FIRST PAGE (GuestBook.cs)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] reading out the first page: " + e, 81223639); }
                // ANNIVERSARY PLATE
                if (AnnivDish != null) Messages.Message("By custom " + Label + " serves its first dish on its anniversary: " + AnnivDish.label + ". One served today at masterwork or better is written on the scroll of names.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            if (h < PartyHour || h >= closeHour) return;
            BarWorld w = BarWorld.Get;
            if (w == null || w.regulars == null) return;
            if (!annivCalled)
            {
                annivCalled = true;
                Faction from = null;
                for (int i = 0; i < w.regulars.Count && from == null; i++)
                    if (w.regulars[i] != null && !w.regulars[i].Dead) from = w.regulars[i].Faction;
                Invite(from);
            }
            int came = 0;
            for (int i = 0; i < w.regulars.Count; i++)
            {
                Pawn r = w.regulars[i];
                if (r == null || r.Dead || r.Destroyed || r.Spawned || r == w.birthday) continue;
                if (Regulars.Bring(this, r)) came++;
            }
            if (came > 0) Messages.Message(came + (came == 1 ? " regular has" : " regulars have") + " come to " + Label + " for its anniversary.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- a regular's birthday
        int PartyHour { get { return Mathf.Max(openHour, Mathf.Min(BookHour, closeHour - 3)); } }

        void Birthday(int now)
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return;
            int day = GenLocalDate.DayOfYear(Map), h = GenLocalDate.HourOfDay(Map);
            if (w.birthday != null)
            {
                if (w.birthdayBar != this) { if (w.birthdayBar == null || !w.birthdayBar.Spawned) w.birthday = null; return; }
                if (day != w.birthdayDay || h >= closeHour)
                {
                    Messages.Message(w.birthday.LabelShort + "'s birthday has gone by without their plate at " + Label + ".", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                    w.birthdaysMissed++;
                    w.missed = w.birthday; w.missedDay = GenDate.DaysPassed; w.missedBar = this; w.cardDue = -1; w.cardCalled = false;      // A CARD FROM THE BAR
                    w.birthday = null; w.birthdayBar = null;
                    return;
                }
                if (h < PartyHour || w.birthday.Spawned) return;
                if (!w.birthdayCalled)
                {
                    w.birthdayCalled = true;
                    Invite(w.birthday.Faction);
                }
                if (Regulars.Bring(this, w.birthday))
                    Messages.Message(w.birthday.LabelShort + " has come to " + Label + " for their birthday, with friends.", new LookTargets(w.birthday), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            if (w.birthdayDay == day || h < openHour - 2 || h >= PartyHour) return;
            if (!open || host == null || banquetStage >= 2) return;
            w.birthdayDay = day;
            Pawn r = Regulars.BirthdayToday(day);
            if (r == null) return;
            w.birthday = r; w.birthdayBar = this; w.birthdayCalled = false;
            ThingDef usual = Regulars.Usual(r);
            Find.LetterStack.ReceiveLetter("A regular's birthday", "It is " + r.LabelShort + "'s birthday, and they have booked " + Label + " for this evening, from " + PartyHour + "h, with friends.\n\nTheir plate today is reviewed half a star better and tipped double." + (usual == null ? "" : " If it is their usual, the " + usual.label + ", one of the friends will become a regular too: have one in the stock."), LetterDefOf.PositiveEvent, new LookTargets(this));
        }

        // Asks the game for a group of visitors, now.
        bool Invite() { return Invite(null); }

        // The dish they are talking about in town, while the talk lasts.
        public ThingDef TalkDish
        {
            get
            {
                if (talkDef != null && Find.TickManager.TicksGame > talkUntil) talkDef = null;
                return talkDef;
            }
        }

        const float TalkPoints = 190f;      // a visiting party's size is bought with points; the game's own run to about 110

        // from: whose people to ask for, if they are on speaking terms with the colony; null for anybody.
        bool Invite(Faction from)
        {
            try
            {
                // UNDERWATER DINERS (UnderwaterGuests.cs): under the sea the guests are the sea's own people, or divers
                if (UnderwaterGuests.Applies(Map)) return UnderwaterGuests.Invite(this, from);
                IncidentDef visit = DefDatabase<IncidentDef>.GetNamedSilentFail("VisitorGroup");
                if (visit == null || visit.Worker == null) return false;
                IncidentParms parms = StorytellerUtility.DefaultParmsNow(DefDatabase<IncidentCategoryDef>.GetNamed("FactionArrival"), Map);
                parms.forced = true;
                if (from != null && !from.IsPlayer && !from.defeated && !from.HostileTo(Faction.OfPlayer))
                {
                    parms.faction = from;
                    if (visit.Worker.TryExecute(parms)) return true;
                    parms = StorytellerUtility.DefaultParmsNow(DefDatabase<IncidentCategoryDef>.GetNamed("FactionArrival"), Map);
                    parms.forced = true;
                }
                if (talkBig && from == null) parms.points = TalkPoints;
                return visit.Worker.TryExecute(parms);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] calling diners to the bar: " + e, 81223370); }
            return false;
        }

        // ---- the host's patter
        static int TraitDegree(Pawn p, string defName)
        {
            if (p == null || p.story == null || p.story.traits == null) return 0;
            TraitDef d = DefDatabase<TraitDef>.GetNamedSilentFail(defName);
            if (d == null || !p.story.traits.HasTrait(d)) return 0;
            int deg = p.story.traits.DegreeOfTrait(d);
            return deg == 0 ? 1 : deg;
        }

        static int SocialPassion(Pawn p)
        {
            if (p == null || p.skills == null) return 0;
            SkillRecord s = p.skills.GetSkill(SkillDefOf.Social);
            return s == null ? 0 : s.passion == Passion.Major ? 2 : s.passion == Passion.Minor ? 1 : 0;
        }

        void PatterTidy()
        {
            if (hostServed == null) hostServed = new List<Pawn>();
            if (hostTimes == null) hostTimes = new List<int>();
            // while the apprentice stands in, the memory is still the true host's and waits for them
            Pawn owner = covering && apprentice != null ? apprentice : host;
            if (patterHost != owner) { patterHost = owner; hostServed.Clear(); hostTimes.Clear(); }
            while (hostTimes.Count < hostServed.Count) hostTimes.Add(0);
            while (hostTimes.Count > hostServed.Count) hostTimes.RemoveAt(hostTimes.Count - 1);
            for (int i = hostServed.Count - 1; i >= 0; i--)
                if (hostServed[i] == null || !Regulars.Is(hostServed[i])) { hostServed.RemoveAt(i); hostTimes.RemoveAt(i); }
        }

        // Has this host served this regular often enough to know them?
        public bool Knows(Pawn diner)
        {
            if (host == null || diner == null) return false;
            if (covering)
            {
                // WHO SERVED YOU: the stand-in's own memory
                StandTidy();
                int seen = standServed.IndexOf(diner);
                return seen >= 0 && standTimes[seen] >= KnowsAfter;
            }
            PatterTidy();
            int at = hostServed.IndexOf(diner);
            return at >= 0 && hostTimes[at] >= KnowsAfter;
        }

        void Served(Pawn diner)
        {
            if (host == null || diner == null || !Regulars.Is(diner)) return;
            if (covering)
            {
                StandTidy();
                int seen = standServed.IndexOf(diner);
                if (seen < 0) { standServed.Add(diner); standTimes.Add(1); return; }
                standTimes[seen]++;
                if (standTimes[seen] == KnowsAfter)
                    Messages.Message(host.LabelShort + ", standing in at " + Label + ", knows " + diner.LabelShort + " by now too, and will have their usual ready before they ask.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            PatterTidy();
            int at = hostServed.IndexOf(diner);
            if (at < 0) { hostServed.Add(diner); hostTimes.Add(1); return; }
            hostTimes[at]++;
            if (hostTimes[at] == KnowsAfter)
                Messages.Message(host.LabelShort + " knows " + diner.LabelShort + " by now, and will have their usual ready before they ask.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- sold out
        void SoldOut(ThingDef def, ThingDef dayFish)
        {
            int day = GenLocalDate.DayOfYear(Map);
            if (day != soldDay) { soldDay = day; houseToday = 0; dayFishToday = 0; }
            bool wasHouse = house != null && def == house;
            if (wasHouse) houseToday++;
            if (dayFish != null) dayFishToday++;
            if (soldOutDay == day || BanquetOn || !Hours) return;
            List<Thing> stock = Stock();
            string gone = null;
            if (wasHouse && houseToday >= 3)
            {
                bool left = false;
                for (int i = 0; i < stock.Count; i++) if (stock[i].def == house) { left = true; break; }
                if (!left) gone = "the " + house.label + ", the dish of the house";
            }
            if (gone == null && dayFish != null && dayFishToday >= 3)
            {
                bool left = false;
                for (int i = 0; i < stock.Count; i++)
                {
                    CompDish cd = stock[i].TryGetComp<CompDish>();
                    if (cd != null && cd.fish == dayFish) { left = true; break; }
                }
                if (!left) gone = dayFish.label + ", the fish of the day";
            }
            if (gone == null) return;
            DeclareSoldOut(gone);
        }

        // The bar has sold out of something today (once a day): the bell, the name, and tomorrow's queue.
        void DeclareSoldOut(string gone)
        {
            int day = GenLocalDate.DayOfYear(Map);
            if (soldOutDay == day) return;
            // SELL-OUT STREAK
            soldStreak = soldOutDay >= 0 && soldOutDay == (day + 59) % 60 ? soldStreak + 1 : 1;
            soldOutDay = day;
            if (soldStreak == 3) Messages.Message(Label + " has sold out three days running. It is the place you cannot get into: five will be at the door tomorrow, and one of them a magnate.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            earlyDay = (day + 1) % 60; earlyStage = 1; earlyCount = 0; earlySeated = 0; earlyIds.Clear();
            reputation = Mathf.Clamp(reputation + 1.5f, 0f, 100f);
            MoteMaker.ThrowText(DrawPos, Map, "Sold out", new Color(1f, 0.85f, 0.4f), 5f);
            Sound("OS_Bar_Bell");
            Messages.Message(Label + " has sold out of " + gone + ". Word of that gets about: the bar's name rises a little.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the cook comes out
        // THE COOK COMES OUT: send an idle cook nearby to the bar to take a bow before this diner.
        void CookBow(Pawn cook, Pawn diner)
        {
            if (cook == null || diner == null || cook == host || cook == apprentice || !cook.Spawned || cook.Map != Map) return;
            if (cook.Downed || cook.Drafted || cook.InMentalState || !cook.Awake() || cook.jobs == null) return;
            if (!cook.Position.InHorDistOf(Position, 25f)) return;
            JobDef bow = DefDatabase<JobDef>.GetNamedSilentFail("OS_TakeBow");
            if (bow == null) return;
            Job cur = cook.CurJob;
            bool free = cur == null || cur.def == JobDefOf.Wait_Wander || cur.def == JobDefOf.GotoWander || cur.def == JobDefOf.Wait
                || (cur.def.joyKind != null) || (cook.mindState != null && cook.mindState.IsIdle);
            if (!free || cur != null && cur.def == bow) return;
            IntVec3 stand = IntVec3.Invalid;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(InteractionCell, 2.9f, true))
            {
                if (!c.InBounds(Map) || !c.Standable(Map) || c.GetFirstPawn(Map) != null) continue;
                if (!cook.CanReach(c, PathEndMode.OnCell, Danger.None)) continue;
                stand = c; break;
            }
            if (!stand.IsValid) return;
            Job go = JobMaker.MakeJob(bow, this, stand, diner);
            cook.jobs.StartJob(go, JobCondition.InterruptForced, null, false, true);
        }

        // The bow is taken: what comes of it.
        public void BowTaken(Pawn cook, Pawn diner)
        {
            if (cook == null || !Spawned) return;
            MoteMaker.ThrowText(DrawPos, Map, cook.LabelShort + " takes a bow", new Color(1f, 0.95f, 0.7f), 4f);
            if (cook.skills != null) cook.skills.Learn(SkillDefOf.Social, 150f, false, false);
            ThoughtDef met = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_MetTheCook");
            if (met != null && diner != null && diner.Spawned && diner.Map == Map && !diner.Dead && diner.needs != null && diner.needs.mood != null)
                diner.needs.mood.thoughts.memories.TryGainMemory(met, cook);
        }

        // ---- quality on the tea set
        // The set's quality as a number (normal for one with none), or -1 for no set.
        static int SetQuality(Thing set)
        {
            if (set == null) return -1;
            QualityCategory q;
            return set.TryGetQuality(out q) ? (int)q : (int)QualityCategory.Normal;
        }

        static readonly string[] setFirst = { "Green", "Still", "Morning", "Quiet", "Thin", "Winter", "Last", "River", "Moon", "Patient" };
        static readonly string[] setSecond = { "Hour", "Water", "Leaf", "Rain", "Mist", "Guest", "Shore", "Lantern", "Snow", "Tide" };
        // A legendary set's own name: the same every time for the same set.
        static string SetTitle(Thing set)
        {
            int n = set == null ? 0 : Mathf.Abs(set.thingIDNumber);
            return "the " + setFirst[n % setFirst.Length] + " " + setSecond[(n / setFirst.Length) % setSecond.Length];
        }

        // ---- the festival stall
        // FESTIVAL STALL: one plate of the festival's dish goes over the stall's counter.
        void Stall()
        {
            Thing stall = BarProgress.StallNear(this);
            if (stall == null) return;
            List<Thing> stock = Stock();
            Thing plate = null;
            for (int i = 0; i < stock.Count; i++)
                if (FestivalDish(stock[i].def)) { plate = stock[i]; break; }
            if (plate == null) return;
            int silver = Mathf.Max(1, Mathf.RoundToInt(plate.MarketValue * (1.1f + 0.9f * reputation / 100f) * 1.25f));
            string what = plate.def.label;
            UseNote(plate);
            Thing one = plate.stackCount > 1 ? plate.SplitOff(1) : plate;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            Pay(silver);
            stallSold++; stallSilver += silver;
            MoteMaker.ThrowText(stall.DrawPos, Map, what + " sold: " + silver + " silver", new Color(1f, 0.9f, 0.6f), 3.5f);
        }

        // ---- watching the fireworks
        void WatchFireworks()
        {
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_WatchedFireworks");
            IReadOnlyList<Pawn> all = Map.mapPawns.AllPawnsSpawned;
            var stop = new List<Pawn>();
            int saw = 0;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || !p.RaceProps.Humanlike || p.Dead || p.Downed || !p.Awake() || p.InMentalState) continue;
                if (p.Faction == null || p.HostileTo(Faction.OfPlayer) || p.Position.Roofed(Map)) continue;
                if (!p.Position.InHorDistOf(Position, 30f)) continue;
                saw++;
                if (th != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
                if (p.Faction != Faction.OfPlayer || p.Drafted || p.jobs == null) continue;
                Job cur = p.CurJob;
                if (cur != null && (cur.playerForced || cur.def == CloseDef || p.jobs.curDriver is JobDriver_DineAtBar)) continue;
                stop.Add(p);
            }
            for (int i = 0; i < stop.Count; i++)
            {
                Pawn p = stop[i];
                Job look = JobMaker.MakeJob(JobDefOf.Wait, Position);
                look.expiryInterval = 300;
                p.jobs.StartJob(look, JobCondition.InterruptForced, null, true);
                if (p.rotationTracker != null) p.rotationTracker.FaceCell(Position);
            }
            if (saw > 0) Messages.Message(saw + (saw == 1 ? " person has" : " people have") + " stopped out of doors to watch the fireworks over " + Label + ".", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- mop and bucket
        // MOP AND BUCKET: while the bar is open, one piece of filth in the ring goes every two hours.
        void Mop(int now)
        {
            if (now < mopAt) return;
            mopAt = now + 5000;
            if (!open || !BarProgress.MopBucketNear(this)) return;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(Position, StockRadius, true))
            {
                if (!c.InBounds(Map)) continue;
                List<Thing> here = c.GetThingList(Map);
                for (int i = 0; i < here.Count; i++)
                {
                    Thing t = here[i];
                    if (t == null || t.def.category != ThingCategory.Filth) continue;
                    t.Destroy(DestroyMode.Vanish);
                    return;
                }
            }
        }

        // ---- clear the ring
        // CLEAR THE RING: every stack going off in the ring is carried to a stockpile outside it.
        void ClearRing()
        {
            if (!Spawned) return;
            Map map = Map;
            var stale = new List<Thing>();
            foreach (IntVec3 c in GenRadial.RadialCellsAround(Position, StockRadius, true))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int i = 0; i < here.Count; i++)
                {
                    Thing t = here[i];
                    if (t == null || t.def.category != ThingCategory.Item || t.def.ingestible == null) continue;
                    CompRottable rot = t.TryGetComp<CompRottable>();
                    if (rot != null && rot.Stage != RotStage.Fresh) stale.Add(t);
                }
            }
            if (stale.Count == 0) { Messages.Message("Nothing in the ring of " + Label + " is going off.", new LookTargets(this), MessageTypeDefOf.RejectInput, false); return; }
            Pawn who = null; float best = 0f;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p == null || p.Downed || p.Drafted || p.InMentalState || !p.Awake() || p.WorkTypeIsDisabled(WorkTypeDefOf.Hauling)) continue;
                if (p.CurJob != null && p.CurJob.playerForced) continue;
                if (!p.CanReach(InteractionCell, PathEndMode.Touch, Danger.Some)) continue;
                float d = p.Position.DistanceToSquared(Position);
                if (who == null || d < best) { who = p; best = d; }
            }
            if (who == null) { Messages.Message("Nobody who hauls is free to clear the ring of " + Label + ".", new LookTargets(this), MessageTypeDefOf.RejectInput, false); return; }
            float ring = StockRadius * StockRadius + 0.01f;
            var used = new HashSet<IntVec3>();
            int sent = 0, left = 0;
            for (int i = 0; i < stale.Count; i++)
            {
                Thing t = stale[i];
                if (t.IsForbidden(who) || !who.CanReserveAndReach(t, PathEndMode.ClosestTouch, Danger.Some)) { left++; continue; }
                IntVec3 to = IntVec3.Invalid; float toDist = 0f;
                List<Zone> zones = map.zoneManager.AllZones;
                for (int z = 0; z < zones.Count; z++)
                {
                    Zone_Stockpile pile = zones[z] as Zone_Stockpile;
                    if (pile == null || pile.settings == null || !pile.settings.AllowedToAccept(t)) continue;
                    List<IntVec3> cells = pile.Cells;
                    for (int k = 0; k < cells.Count; k++)
                    {
                        IntVec3 c = cells[k];
                        if (c.DistanceToSquared(Position) <= ring || used.Contains(c) || c.GetFirstItem(map) != null || !c.Standable(map)) continue;
                        float d = c.DistanceToSquared(t.Position);
                        if (to.IsValid && d >= toDist) continue;
                        if (!who.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                        to = c; toDist = d;
                    }
                }
                if (!to.IsValid) { left++; continue; }
                used.Add(to);
                Job j = HaulAIUtility.HaulToCellStorageJob(who, t, to, false);
                if (j == null) { left++; continue; }
                j.playerForced = true;
                who.jobs.TryTakeOrderedJob(j, JobTag.Misc, sent > 0);
                sent++;
            }
            if (sent == 0) Messages.Message("No stockpile outside the ring of " + Label + " has a free cell that takes what is going off there (" + left + (left == 1 ? " stack" : " stacks") + "). It has to be dealt with by hand.", new LookTargets(this), MessageTypeDefOf.RejectInput, false);
            else Messages.Message(who.LabelShort + " is carrying " + sent + (sent == 1 ? " stack" : " stacks") + " of food going off out of the ring of " + Label + (left > 0 ? ". " + left + " more could not be placed or reached, and are still there." : "."), new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the inspector eats
        // THE INSPECTOR EATS: the quiet one at the end was the inspector. What the review adds.
        string InspectorAte(Pawn diner, float stars)
        {
            inspectorDue = false;
            if (stars < 4f)
            {
                Messages.Message(diner.LabelShort + " at " + Label + " was the health inspector, staying for a plate after the clean bill. They paid, said nothing and wrote nothing.", new LookTargets(diner), MessageTypeDefOf.NeutralEvent, false);
                return "";
            }
            inspectorPlates++;
            if (nextInspection > 0) nextInspection += 5 * Day;
            Messages.Message(diner.LabelShort + " at " + Label + " was the health inspector, staying for a plate after the clean bill. They have written a line on the certificate, and the next inspection is put back five days.", new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            return " The inspector ate here and wrote it on the certificate.";
        }

        // ---- round in return
        // ROUND IN RETURN: this diner buys the next bottle of the regular who poured for them. What the review adds.
        string ReturnRound(Pawn diner, string pourer)
        {
            if (!Rand.Chance(1f / 3f)) return "";
            BarWorld w = BarWorld.Get;
            if (w == null || w.regulars == null) return "";
            Pawn r = null;
            for (int i = 0; i < w.regulars.Count; i++)
                if (w.regulars[i] != null && !w.regulars[i].Dead && w.regulars[i].LabelShort == pourer) { r = w.regulars[i]; break; }
            if (r == null || r == diner || Regulars.HasBottle(r)) return "";
            Thing sake = Sake();
            if (sake == null) return "";
            int paid = Mathf.Max(1, Mathf.RoundToInt(sake.MarketValue * 2f));
            UseNote(sake);
            Thing kept = sake.stackCount > 1 ? sake.SplitOff(1) : sake;
            if (!kept.Destroyed) kept.Destroy(DestroyMode.Vanish);
            Regulars.KeepBottle(r, true);
            Pay(paid);
            Messages.Message(diner.LabelShort + " has bought " + r.LabelShort + "'s next bottle at " + Label + ", in return for the round: it is on the shelf in their name, and " + paid + " silver is paid.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            return ", and bought " + r.LabelShort + "'s next bottle in return (" + paid + " silver)";
        }

        // ---- the toast
        // THE TOAST: the host joins a round if they are at their post. True if they did.
        bool Toast(Pawn pourer)
        {
            if (!HostAvailable || !HostAtPost || host == null || !host.Spawned) return false;
            ThoughtDef glad = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_BarToast");
            ThoughtDef with = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_ToastedWith");
            if (glad != null && host.needs != null && host.needs.mood != null) host.needs.mood.thoughts.memories.TryGainMemory(glad);
            if (with != null)
                for (int i = 0; i < seats.Count; i++)
                {
                    Pawn d = seats[i];
                    if (d == null || d == host || !d.Spawned || d.needs == null || d.needs.mood == null) continue;
                    d.needs.mood.thoughts.memories.TryGainMemory(with, host);
                }
            MoteMaker.ThrowText(host.DrawPos, Map, "A toast!", new Color(1f, 0.9f, 0.6f), 4f);
            return true;
        }

        // ---- the house bottle
        public int houseCups;                       // THE HOUSE BOTTLE: cups left in the bottle set aside (0: none)
        public const int HouseCupsFull = 10;

        void SetHouseBottle()
        {
            if (houseCups > 0) return;
            Thing sake = InReach("OS_Sake");
            if (sake == null) { Messages.Message("There is no sake in " + Label + "'s stock to set aside.", new LookTargets(this), MessageTypeDefOf.RejectInput, false); return; }
            UseNote(sake);
            Thing one = sake.stackCount > 1 ? sake.SplitOff(1) : sake;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            houseCups = HouseCupsFull;
            Messages.Message("A bottle of sake has been set aside at " + Label + " as the house's own: " + HouseCupsFull + " cups, for those who give five stars.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- ten thousand plates
        public int milestoneTold;                   // TEN THOUSAND PLATES: how many of the four milestones have been marked
        public static readonly int[] MilestoneAt = { 100, 500, 1000, 5000 };

        void Milestone()
        {
            int reached = 0;
            for (int i = 0; i < MilestoneAt.Length; i++) if (served >= MilestoneAt[i]) reached = i + 1;
            if (reached <= milestoneTold) return;
            milestoneTold = reached;
            Find.LetterStack.ReceiveLetter(MilestoneAt[reached - 1] + " plates at " + Label,
                Label + " has served its " + MilestoneAt[reached - 1] + "th plate.\n\nA counter that has seen that many meals has something about it: the bar itself is five points more beautiful for good (" + (5 * reached) + " in all), and the colony's bars have room for one regular more (" + Regulars.MostNow + " now)."
                + (reached < MilestoneAt.Length ? "\n\nThe next mark is " + MilestoneAt[reached] + "." : "\n\nThere is no mark beyond this one."),
                LetterDefOf.PositiveEvent, new LookTargets(this));
        }

        // ---- a card from the bar
        public const int CardSilver = 40;

        // A CARD FROM THE BAR: is there a missed birthday this bar can still mend?
        public bool CardReady
        {
            get
            {
                BarWorld w = BarWorld.Get;
                return w != null && w.missed != null && w.missedBar == this && w.cardDue < 0 && !w.missed.Dead && !w.missed.Destroyed && GenDate.DaysPassed - w.missedDay <= 7;
            }
        }

        void SendCard()
        {
            BarWorld w = BarWorld.Get;
            if (!CardReady) return;
            List<Thing> stock = Stock();
            ThingDef usual = Regulars.Usual(w.missed);
            Thing plate = null;
            for (int i = 0; i < stock.Count; i++)
            {
                if (stock[i] == null || !Dishes.IsDish(stock[i].def)) continue;
                if (plate == null) plate = stock[i];
                if (usual != null && stock[i].def == usual) { plate = stock[i]; break; }
            }
            if (plate == null) { Messages.Message("There is no plate in " + Label + "'s stock to send with the card.", new LookTargets(this), MessageTypeDefOf.RejectInput, false); return; }
            if (!Rival.Spend(Map, CardSilver)) { Messages.Message("The card and its pod cost " + CardSilver + " silver, and the colony's stores here do not hold that much.", new LookTargets(this), MessageTypeDefOf.RejectInput, false); return; }
            string sent = plate.def.label;
            UseNote(plate);
            Thing one = plate.stackCount > 1 ? plate.SplitOff(1) : plate;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            w.cardDue = Find.TickManager.TicksGame + Rand.RangeInclusive(Day, 3 * Day);
            w.cardCalled = false;
            Messages.Message("A card and a plate of " + sent + " have gone to " + w.missed.LabelShort + " by pod, with the bar's apologies for their birthday. They will answer in a day or three.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // The card is answered: they come back with whoever is visiting, and the missed birthday is forgiven.
        void CardAnswer()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.missed == null || w.missedBar != this) return;
            if (w.missed.Dead || w.missed.Destroyed) { w.missed = null; w.cardDue = -1; return; }
            if (w.cardDue < 0)
            {
                if (GenDate.DaysPassed - w.missedDay > 7) w.missed = null;      // the chance has gone by
                return;
            }
            int now = Find.TickManager.TicksGame;
            if (now < w.cardDue) return;
            if (now > w.cardDue + 4 * Day)
            {
                Messages.Message(w.missed.LabelShort + " never found a day to come back to " + Label + " after the card. It is not held against the bar, nor forgiven.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                w.missed = null; w.cardDue = -1;
                return;
            }
            if (!open || !Hours || w.missed.Spawned) return;
            if (!w.cardCalled) { w.cardCalled = true; Invite(w.missed.Faction); return; }
            if (!Regulars.Bring(this, w.missed)) return;
            w.birthdaysMissed = Mathf.Max(0, w.birthdaysMissed - 1);
            reputation = Mathf.Clamp(reputation + 1f, 0f, 100f);
            Messages.Message(w.missed.LabelShort + " has come back to " + Label + " after the bar's card. The missed birthday is forgiven (reputation +1).", new LookTargets(w.missed), MessageTypeDefOf.PositiveEvent, false);
            w.missed = null; w.cardDue = -1;
        }

        // ---- the birthday candle
        public int candleDay = -1;                  // BIRTHDAY CANDLE: the day a candle was last lit at this bar

        void Candle()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.birthday == null || w.birthdayBar != this) return;
            Pawn guest = w.birthday;
            if (!guest.Spawned || guest.Map != Map || !seats.Contains(guest) || !(guest.jobs.curDriver is JobDriver_DineAtBar)) return;
            if (!guest.Position.InHorDistOf(Position, 3.9f)) return;       // not at the counter yet
            if (candleDay != GenDate.DaysPassed)
            {
                candleDay = GenDate.DaysPassed;
                MoteMaker.ThrowText(guest.DrawPos, Map, "A candle for the birthday", new Color(1f, 0.9f, 0.55f), 4f);
            }
            FleckMaker.ThrowFireGlow(guest.DrawPos + new Vector3(0f, 0f, 0.35f), Map, 0.35f);
        }

        // ---- the limited run
        // LIMITED ON THE SIGN: the last plate is bid for when there is a sign, company at the counter, and the
        // one who has it is at least wealthy and as rich as anyone seated.
        bool LastBid(Pawn diner, int purse)
        {
            if (purse < Diners.Wealthy || !BarProgress.SignNear(this)) return false;
            int others = 0;
            for (int i = 0; i < seats.Count; i++)
            {
                Pawn p = seats[i];
                if (p == null || p == diner) continue;
                others++;
                if (Diners.Purse(p) > purse) return false;
            }
            if (others == 0) return false;
            MoteMaker.ThrowText(DrawPos, Map, "The last one: bid up to double", new Color(1f, 0.85f, 0.4f), 4f);
            return true;
        }

        public bool LimitOn { get { return limitDef != null && limitN >= 2; } }

        public int LimitLeft
        {
            get
            {
                if (!LimitOn || !Spawned) return 0;
                return limitDay == GenLocalDate.DayOfYear(Map) ? Mathf.Max(0, limitN - limitSold) : limitN;
            }
        }

        public bool LimitGone { get { return LimitOn && Spawned && LimitLeft <= 0; } }

        // ---- the house signboard
        public float LuckyDraw
        {
            get
            {
                if (!BarProgress.LuckyCatNear(this)) return 1f;
                return cat != null && !cat.Dead && !cat.Destroyed ? 1.2f : 1.1f;
            }
        }

        // The signboard is showing the fish of the day (there is a sign, and a dish of that fish in stock).
        public bool SignOfDay { get { return dayInStock && BarProgress.FishOfDay != null && BarProgress.SignNear(this); } }

        public float SignDraw
        {
            get { return house != null && BarProgress.SignNear(this) ? (1.15f + 0.02f * houseStreak) * (HappyCheap ? 1.05f : 1f) * (TwoSigns ? 1.08f : 1f) : 1f; }
        }

        // TWO SIGNS: two boards, and both a fish of the day in stock and a dish of the house to show.
        public bool TwoSigns { get { return house != null && dayInStock && BarProgress.FishOfDay != null && BarProgress.SignsNear(this) >= 2; } }

        // CHALKED PRICE
        public bool HappyCheap { get { return HappyNow && happyMarkup < markup; } }
        public int ChalkPrice
        {
            get
            {
                if (house == null || !Spawned) return 0;
                return Mathf.Max(1, Mathf.RoundToInt(house.BaseMarketValue * (1.1f + 0.9f * reputation / 100f) * PriceNow * HourPrice));
            }
        }

        // ---- opening hours
        public float HourCrowd
        {
            get { if (LateShiftNow) return 0.5f; int h = GenLocalDate.HourOfDay(Map); return h < LunchUntil ? 1.33f : h >= LateFrom ? 0.6f : 1f; }
        }

        public float HourPrice
        {
            get { if (LateShiftNow) return 1.5f; int h = GenLocalDate.HourOfDay(Map); return h < LunchUntil ? 0.85f : h >= LateFrom ? 1.25f : 1f; }
        }

        public bool BanquetHours { get { return openHour <= BanquetHour && closeHour >= BanquetHour + 2; } }

        // ---- last orders
        public bool LastOrdersNow
        {
            get
            {
                if (!Spawned) return false;
                float h = GenLocalDate.DayPercent(Map) * 24f;
                return h >= closeHour - 0.5f && h < closeHour;
            }
        }

        void LastOrders()
        {
            if (!LastOrdersNow) return;
            int day = GenLocalDate.DayOfYear(Map);
            if (day == lastOrdersDay) return;
            lastOrdersDay = day;
            if (!open || host == null) return;
            Sound("OS_Bar_Bell");
            if (AnySeated || BarMap.Of(Map).GuestCount() > 0)
                Messages.Message("Last orders at " + Label + ": it shuts at " + closeHour + "h. Anyone seated now and served in time will tip a quarter more.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the room's murmur
        void Murmur()
        {
            float real = Time.realtimeSinceStartup;
            if (real < nextMurmur) return;
            int seated = 0;
            for (int i = 0; i < seats.Count; i++) if (seats[i] != null) seated++;
            if (seated < 2) return;
            nextMurmur = real + 5.5f;
            Sound("OS_Bar_Murmur");
        }

        // ---- the tea ceremony
        public const string TeaSetName = "OS_TeaSet";
        public const string MatchaName = "OS_Matcha";
        public const string SweetName = "OS_MatchaSweet";
        public const string IceName = "OS_ShavedIce";
        public bool lastMatcha;                     // the ceremony BeginCeremony last began was whisked from matcha (not saved)
        public bool CeremonyHost
        {
            get
            {
                if (host == null || host.skills == null) return false;
                return host.skills.GetSkill(SkillDefOf.Social).Level >= CeremonySocial && host.skills.GetSkill(SkillDefOf.Artistic).Level >= CeremonyArt;
            }
        }

        // Called once as the host turns to a seated guest. True if tea is made for them first.
        public bool BeginCeremony(Pawn guest)
        {
            if (!teaCeremony || guest == null || BanquetOn || !CeremonyHost) return false;
            bool forRegular = false;
            if (!Critic.Is(guest) && Diners.Purse(guest) != Diners.Magnate)
            {
                // CEREMONY FOR REGULARS
                try { forRegular = InReach(TeaSetName) != null && Regulars.TeaVisit(guest); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the ceremony for regulars: " + e, 81223618); }
                if (!forRegular) return false;
            }
            lastMatcha = false;
            Thing pot = InReach(MatchaName);
            if (pot != null) lastMatcha = true; else pot = InReach("OS_TeaPot");
            if (pot == null) return false;
            UseNote(pot);
            Thing cup = pot.stackCount > 1 ? pot.SplitOff(1) : pot;
            if (!cup.Destroyed) cup.Destroy(DestroyMode.Vanish);
            MoteMaker.ThrowText(guest.DrawPos, Map, host.LabelShort + (lastMatcha ? " whisks matcha" : " makes tea"), new Color(0.8f, 1f, 0.8f), 5f);
            Sound(lastMatcha ? "OS_Bar_Whisk" : "OS_Bar_Kettle");      // KETTLE ON
            if (forRegular)
            {
                Regulars.TeaGiven(guest);
                Messages.Message(host.LabelShort + " has brought out the jade set for " + guest.LabelShort + ", a regular of " + Label + " these five visits: the ceremony, as for a critic. " + guest.LabelShort + " will tip a tenth more from now on.", new LookTargets(guest), MessageTypeDefOf.PositiveEvent, false);
            }
            return true;
        }

        // ---- festival night
        public static bool FestivalDate(int dayOfYear) { return dayOfYear == 7 || dayOfYear == 22 || dayOfYear == 37 || dayOfYear == 52; }
        // SPRING AND AUTUMN: which of the four it is (0 spring thaw, 1 midsummer, 2 harvest, 3 midwinter), by its day.
        public static int FestivalIndex(int dayOfYear) { return dayOfYear < 0 ? 1 : Mathf.Clamp(dayOfYear / 15, 0, 3); }
        static readonly string[] festivalNames = { "spring thaw", "midsummer", "harvest", "midwinter" };
        public static readonly Color[] FestivalColours = { new Color(0.62f, 1f, 0.6f), new Color(1f, 0.38f, 0.3f), new Color(1f, 0.72f, 0.25f), new Color(0.55f, 0.8f, 1f) };
        public static string FestivalName(int dayOfYear) { return festivalNames[FestivalIndex(dayOfYear)]; }
        public int FestivalKind { get { return FestivalIndex(festivalDay); } }
        int FestivalHour { get { return Mathf.Max(openHour, Mathf.Min(16, closeHour - 4)); } }
        public bool FestivalNow { get { return festivalStage == 2; } }
        public int FestivalStyle
        {
            get
            {
                int k = FestivalKind;
                return k == 0 ? Diners.Raw : k == 1 ? Diners.Grilled : k == 2 ? Diners.Fried : Diners.Stew;
            }
        }
        public bool FestivalDish(ThingDef def) { return FestivalNow && def != null && Diners.StyleOf(def) == FestivalStyle; }

        void Festival(int now)
        {
            if (fireworks > 0 && Spawned)
            {
                fireworks--;
                if (fireworks == 9)
                {
                    try { WatchFireworks(); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] watching the fireworks: " + e, 81223614); }
                }
                try
                {
                    Vector3 at = DrawPos + new Vector3(Rand.Range(-4f, 4f), 0f, Rand.Range(1f, 6f));
                    if (at.ToIntVec3().InBounds(Map))
                    {
                        FleckMaker.ThrowLightningGlow(at, Map, Rand.Range(2.5f, 4.5f));
                        if (whiteWorks) BarMap.Of(Map).Burst(at, fireworks % 2 == 0 ? 3 : 1);
                        else BarMap.Of(Map).Burst(at);
                        Sound("OS_Bar_Firework");
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the fireworks: " + e, 81223418); }
            }
            int day = GenLocalDate.DayOfYear(Map), h = GenLocalDate.HourOfDay(Map);
            if (festivalStage == 0)
            {
                if (festivalDay == day || !FestivalDate(day) || h < openHour - 2 || h >= FestivalHour) return;
                festivalDay = day;
                if (!holdFestival || !open || host == null || reputation < 20f || banquetStage >= 2) return;
                festivalStage = 1; festivalPlates = 0; festivalStars = 0f; stallSold = 0; stallSilver = 0;
                Find.LetterStack.ReceiveLetter("Festival night", "Tonight is the " + FestivalName(day) + " festival, and " + Label + " is keeping it. From " + FestivalHour + "h to closing, parties of visitors will keep coming, seats fill twice as fast, and a paper lantern by the bar counts for a whole star.\n\nThe festival's dish is " + (day < 30 ? "anything grilled" : "a stew") + ": every plate of it sells a quarter dearer tonight and counts as two toward the fireworks.\n\nIf four plates or more are served and the evening's reviews average four and a half stars, there will be fireworks, and the bar's name will rise. Stock the ring well.", LetterDefOf.PositiveEvent, new LookTargets(this));
                return;
            }
            bool over = day != festivalDay || h >= closeHour;
            if (festivalStage == 1 && !over && h >= FestivalHour) { festivalStage = 2; nextFestivalCall = 0; Sound("OS_Bar_Gong"); }
            if (festivalStage == 2 && !over && now >= nextFestivalCall && BarMap.Of(Map).GuestCount() == 0)
            {
                nextFestivalCall = now + 5000;
                Invite();
            }
            if (festivalStage == 2 && !over && now >= stallAt)
            {
                stallAt = now + 1250;
                try { Stall(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the festival stall: " + e, 81223615); }
            }
            if (!over) return;
            bool held = festivalStage == 2;
            festivalStage = 0;
            if (!held) return;
            if (stallSold > 0) Messages.Message("The stall outside " + Label + " sold " + stallSold + (stallSold == 1 ? " plate" : " plates") + " to passers-by tonight, for " + stallSilver + " silver.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            float avg = festivalPlates > 0 ? festivalStars / festivalPlates : 0f;
            if (festivalPlates >= 4 && avg >= 4.5f)
            {
                fireworks = 10; whiteWorks = false;
                reputation = Mathf.Min(100f, reputation + 4f);
                Sound("OS_Bar_Gong");
                Find.LetterStack.ReceiveLetter("Fireworks over the bar", "The festival night at " + Label + " is over: " + festivalPlates + " plates, " + avg.ToString("0.0") + " stars on average. Somebody has brought fireworks, and the whole shore can see where the good evening was. The bar's name rises.", LetterDefOf.PositiveEvent, new LookTargets(this));
            }
            else Messages.Message("The festival night at " + Label + " is over: " + festivalPlates + " plates" + (festivalPlates > 0 ? ", " + avg.ToString("0.0") + " stars on average" : "") + ". No fireworks this time (four plates and 4.5 stars are wanted).", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the health inspector
        public void Faults(out int filth, out int spoiling)
        {
            filth = 0; spoiling = 0;
            if (!Spawned) return;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(Position, StockRadius, true))
            {
                if (!c.InBounds(Map)) continue;
                List<Thing> here = c.GetThingList(Map);
                for (int i = 0; i < here.Count; i++)
                {
                    Thing t = here[i];
                    if (t == null) continue;
                    if (t.def.category == ThingCategory.Filth) { filth++; continue; }
                    if (t.def.category != ThingCategory.Item || t.def.ingestible == null) continue;
                    CompRottable rot = t.TryGetComp<CompRottable>();
                    if (rot != null && rot.Stage != RotStage.Fresh) spoiling++;
                }
            }
            if (filth > 0 && MouserOn) filth--;        // THE MOUSER
        }

        void Inspection(int now)
        {
            if (nextInspection == 0) { nextInspection = now + Rand.Range(10 * Day, 15 * Day); return; }
            if (!open || reputation < 30f) { if (now > nextInspection - Day) nextInspection = now + Day; inspectionWarned = false; return; }
            bool gilt = cleanBills >= Building_BarCertificate.GiltAt;      // TEN CLEAN BILLS: word a week ahead
            if (!inspectionWarned && now >= nextInspection - (gilt ? 7 * Day : Day))
            {
                inspectionWarned = true;
                int warnDays = Mathf.Max(1, Mathf.RoundToInt((nextInspection - now) / (float)Day));
                Find.LetterStack.ReceiveLetter(warnDays <= 1 ? "Inspector tomorrow" : "Inspector in " + warnDays + " days", (gilt ? "Ten clean bills earn a house some notice. " : "") + "The health inspector will look over " + Label + (warnDays <= 1 ? " in a day." : " in " + warnDays + " days.") + " What is counted, within the ring where its stock lies: filth on the floor (three pieces are forgiven) and food that has begun to go off. A clean bar earns a clean bill of health; faults are fined in silver.", LetterDefOf.NeutralEvent, new LookTargets(this));
            }
            if (now < nextInspection) return;
            nextInspection = now + Rand.Range(13 * Day, 17 * Day);
            inspectionWarned = false;
            int filth, spoiling;
            Faults(out filth, out spoiling);
            int over = Math.Max(0, filth - 3);
            if (over == 0 && spoiling == 0)
            {
                cleanBills++; cleanNow = true;
                if (cleanBills == Building_BarCertificate.GiltAt)
                    Find.LetterStack.ReceiveLetter("Ten clean bills", "That is the tenth clean bill of health at " + Label + ". The inspector has had the certificate's frame gilded, and from now on sends word of a visit a week ahead in place of a day: a house like this one is not there to be caught out.", LetterDefOf.PositiveEvent, new LookTargets(this));
                inspectorDue = true;
                cleanRun++;
                try
                {
                    ThingDef certDef = certGiven ? null : DefDatabase<ThingDef>.GetNamedSilentFail(Building_BarCertificate.DefName);
                    if (certDef != null)
                    {
                        Thing cert = ThingMaker.MakeThing(certDef);
                        cert.SetFactionDirect(Faction.OfPlayer);
                        Thing boxed = cert.def.Minifiable ? (Thing)cert.MakeMinified() : cert;
                        if (GenPlace.TryPlaceThing(boxed, InteractionCell, Map, ThingPlaceMode.Near))
                        {
                            certGiven = true;
                            Messages.Message("The inspector has left a framed certificate at " + Label + ". Install it within six cells of the bar: it shines while the last inspection was clean, and three clean bills in a row halve the next fine.", new LookTargets(boxed), MessageTypeDefOf.PositiveEvent, false);
                        }
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the inspector's certificate: " + e, 81223480); }
                reputation = Mathf.Min(100f, reputation + 3f);
                Sound("OS_Bar_Bell");
                Find.LetterStack.ReceiveLetter("A clean bill of health", "The inspector found nothing to write down at " + Label + ". The certificate goes up behind the bar (its " + cleanBills + (cleanBills == 1 ? "st" : cleanBills == 2 ? "nd" : cleanBills == 3 ? "rd" : "th") + "): the bar's name rises, and until the next inspection one diner in five will notice it, for half a star.", LetterDefOf.PositiveEvent, new LookTargets(this));
                return;
            }
            cleanNow = false;
            inspectorDue = false;
            bool halved = cleanRun >= Building_BarCertificate.RunForHalf;
            cleanRun = 0;
            int fine = Math.Min(400, over * 40 + spoiling * 60);
            if (halved) fine = Math.Max(1, fine / 2);
            int owed = fine;
            List<Thing> silver = Map.listerThings.ThingsOfDef(ThingDefOf.Silver);
            for (int i = silver.Count - 1; i >= 0 && owed > 0; i--)
            {
                Thing s = silver[i];
                if (s == null || !s.Spawned || s.IsForbidden(Faction.OfPlayer) || s.Position.Fogged(Map)) continue;
                int take = Math.Min(owed, s.stackCount);
                owed -= take;
                if (take >= s.stackCount) s.Destroy(DestroyMode.Vanish); else s.stackCount -= take;
            }
            float lost = 3f + owed / 40f;
            reputation = Mathf.Max(0f, reputation - lost);
            if (halved) Messages.Message("Three clean bills in a row counted for something: the inspector halved the fine at " + Label + ".", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
            Find.LetterStack.ReceiveLetter("The inspector's findings", "The health inspector has been over " + Label + " and was not pleased: " + filth + " pieces of filth on the floor" + (spoiling > 0 ? " and " + spoiling + " stacks of food going off" : "") + " within its ring.\n\nThe fine is " + fine + " silver" + (owed > 0 ? ", of which " + owed + " could not be found and is taken out of the bar's good name instead" : ", taken from the colony's silver") + ". The bar's reputation falls by " + lost.ToString("0.#") + ".", LetterDefOf.NegativeEvent, new LookTargets(this));
        }

        // ---- the cat at the back door
        public bool CatNear
        {
            get { return cat != null && Spawned && cat.Spawned && !cat.Dead && cat.Map == Map && cat.Position.InHorDistOf(Position, CatRange); }
        }

        void CatCheck(int now)
        {
            if (cat != null && (cat.Dead || cat.Destroyed || cat.Faction != Faction.OfPlayer))
            {
                cat = null;
                nextCat = now + 15 * GenDate.TicksPerDay;
            }
            try { KittensLost(); }      // KITTENS ON THE MAP
            catch (Exception e) { Log.ErrorOnce("[Open Seas] kittens lost: " + e, 81223827); }
            int day = GenLocalDate.DayOfYear(Map);
            if (day == catDay || GenLocalDate.HourOfDay(Map) < 6) return;
            catDay = day;
            if (cat != null || !catWelcome || !open || now < nextCat) return;
            ThingDef scraps = DefDatabase<ThingDef>.GetNamedSilentFail(Cooking.ScrapsName);
            PawnKindDef kind = DefDatabase<PawnKindDef>.GetNamedSilentFail("Cat");
            if (scraps == null || kind == null) return;
            List<Thing> all = Map.listerThings.ThingsOfDef(scraps);
            List<Thing> left = new List<Thing>();
            int count = 0;
            for (int i = 0; i < all.Count; i++)
            {
                Thing t = all[i];
                if (t == null || !t.Spawned || !t.Position.InHorDistOf(Position, CatRange) || t.Position.Roofed(Map)) continue;
                left.Add(t); count += t.stackCount;
            }
            if (count < 5 || !Rand.Chance(0.25f)) return;
            IntVec3 at = left[0].Position;
            int eat = 5;
            for (int i = 0; i < left.Count && eat > 0; i++)
            {
                Thing t = left[i];
                int n = Math.Min(eat, t.stackCount);
                eat -= n;
                if (n >= t.stackCount) t.Destroy(DestroyMode.Vanish); else t.stackCount -= n;
            }
            Pawn stray = PawnGenerator.GeneratePawn(kind, Faction.OfPlayer);
            GenSpawn.Spawn(stray, at, Map);
            cat = stray;
            Find.LetterStack.ReceiveLetter("A cat at the back door", "A stray cat has found the fish trimmings left out behind " + Label + ", eaten five of them and decided to stay. " + stray.LabelShort + " is the colony's now. While the cat is near the bar, some diners will think the better of the place for it.", LetterDefOf.PositiveEvent, new LookTargets(stray));
        }

        // ---- staff perks
        public bool HostFed
        {
            get
            {
                if (host == null || host.health == null || host.health.hediffSet == null) return false;
                HediffDef fed = DefDatabase<HediffDef>.GetNamedSilentFail("OS_FedByTheHouse");
                return fed != null && host.health.hediffSet.HasHediff(fed);
            }
        }

        public int ServeTicksNow { get { return HostFed ? ServeTicks * 2 / 3 : ServeTicks; } }

        public string HostManner()
        {
            if (host == null) return null;
            List<string> parts = new List<string>();
            if (HostFed) parts.Add("fed by the house (serves a third faster)");
            if (TraitDegree(host, "Kind") != 0) parts.Add("kind (half a star from half the diners)");
            if (TraitDegree(host, "Abrasive") != 0) parts.Add("abrasive (half a star lost with half the diners)");
            int looks = TraitDegree(host, "Beauty");
            if (looks > 0) parts.Add("good to look at (tips +" + (looks * 10) + "%)");
            int love = SocialPassion(host);
            if (love > 0) parts.Add("loves the work (tips +" + (love * 10) + "%)");
            PatterTidy();
            int known = 0;
            if (!covering) for (int i = 0; i < hostTimes.Count; i++) if (hostTimes[i] >= KnowsAfter) known++;
            if (covering && standIn == host) for (int i = 0; i < standTimes.Count; i++) if (standTimes[i] >= KnowsAfter) known++;      // THE APPRENTICE'S REGULARS
            if (bothKnown != null && bothKnown.Count > 0 && bothSecond == (covering ? host : apprentice)) parts.Add(bothKnown.Count + " known to both behind the bar");
            if (known > 0) parts.Add("knows " + known + (known == 1 ? " regular" : " regulars"));
            return parts.Count == 0 ? null : string.Join(", ", parts.ToArray());
        }

        // ---- reservations
        public bool BookedNow
        {
            get { return bookings > 0 && !BanquetOn && Spawned && !(heldLate && (heldUntil > 0 || gaveUntil > 0)) && GenLocalDate.HourOfDay(Map) >= BookHour && GenLocalDate.HourOfDay(Map) < closeHour; }
        }

        // ---- the wedding party
        public bool WeddingNow { get { return weddingStage == 2; } }
        int WeddingFee { get { return Mathf.RoundToInt((300f + reputation * 10f) / 10f) * 10; } }

        // The bar on this map that has a wedding on tonight, if any.
        Building_SushiBar WeddingAt()
        {
            if (WeddingNow) return this;
            foreach (Building_SushiBar b in Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                if (b != null && b.Spawned && b.WeddingNow) return b;
            return null;
        }

        void Wedding(int now)
        {
            int day = GenLocalDate.DayOfYear(Map), h = GenLocalDate.HourOfDay(Map);
            if (nextWedding < 0) nextWedding = now + Rand.Range(8 * Day, 16 * Day);
            if (weddingStage == 0)
            {
                if (!open || host == null || reputation < 45f || now < nextWedding || banquetStage >= 1 || h < 8 || h > 12) return;
                if (openHour > BookHour || closeHour < BookHour + 3) { nextWedding = now + 5 * Day; return; }
                nextWedding = now + Rand.Range(20 * Day, 28 * Day);
                weddingDay = (day + 3) % 60;
                weddingGuests = SeatCount * 2;
                weddingServed = 0; weddingStars = 0f; weddingCake = false;
                weddingStage = 1;
                Find.LetterStack.ReceiveLetter("A wedding at the sushi bar",
                    "A couple who ate at " + Label + " once want their wedding party there, on the third evening from now, from " + BookHour + "h until the bar closes. There will be " + weddingGuests + " guests, which is twice the bar's seats: they must be served quickly so the seats turn over, and plates served at any other bar on the map count too.\n\nThey also want a centrepiece: one dish of legendary quality served to somebody in the party.\n\nIf all " + weddingGuests + " are fed and the centrepiece is served, the families pay " + WeddingFee + " silver over the price of the plates and the bar's name rises. If fewer than half are fed, it falls. Stock the ring well.",
                    LetterDefOf.PositiveEvent, new LookTargets(this));
                return;
            }
            if (weddingStage == 1)
            {
                if (day != weddingDay || h < BookHour) return;
                if (BanquetOn || !open) { weddingStage = 0; Messages.Message("The wedding party found " + Label + " taken or shut, and went elsewhere.", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false); reputation = Mathf.Max(0f, reputation - 4f); return; }
                weddingStage = 2;
                bookings = 0;
                bool a = Invite(), b = Invite();
                Find.LetterStack.ReceiveLetter("The wedding party", "The wedding party is arriving at " + Label + ": " + weddingGuests + " to feed before " + closeHour + "h, and one legendary dish for the centrepiece." + (a || b ? "" : " (No visitors could be called just now: those already on the map will have to do.)"), LetterDefOf.PositiveEvent, new LookTargets(this));
                return;
            }
            if (day == weddingDay && h < closeHour) return;
            // the evening is over
            weddingStage = 0;
            float mean = weddingServed > 0 ? weddingStars / weddingServed : 0f;
            string tally = weddingServed + " of " + weddingGuests + " guests were fed (" + mean.ToString("0.0") + " stars), and the centrepiece " + (weddingCake ? "was served" : "never came") + ".";
            if (weddingServed >= weddingGuests && weddingCake)
            {
                int fee = WeddingFee;
                Pay(fee);
                bool newCouple = false;
                try
                {
                    BarWorld cw = BarWorld.Get;
                    if (cw != null && Regulars.OtherHalf(cw.coupleA) == null && Regulars.Couple(this))
                    {
                        newCouple = true; cw.coupleFireworks = false;
                        tally += " The couple, " + cw.coupleA.LabelShort + " and " + cw.coupleB.LabelShort + ", say they will be back: the bar has two new regulars, and they will come on their anniversary.";
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the couple: " + e, 81223536); }
                reputation = Mathf.Min(100f, reputation + 8f);
                if (mean >= 4.5f)
                {
                    // FIREWORKS FOR A WEDDING
                    fireworks = 10; whiteWorks = true;
                    tally += " At " + mean.ToString("0.0") + " stars the families sent up fireworks over the bar, white and gold.";
                    try
                    {
                        BarWorld fw = BarWorld.Get;
                        if (fw != null && newCouple) { fw.coupleFireworks = true; tally += " The couple will not forget them."; }
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] fireworks for a wedding: " + e, 81223611); }
                }
                Find.LetterStack.ReceiveLetter("The wedding was a success", "At " + Label + ", " + tally + " The families have paid " + fee + " silver over the price of the plates, and half the county was there to see it.", LetterDefOf.PositiveEvent, new LookTargets(this));
            }
            else if (weddingServed * 2 >= weddingGuests)
                Find.LetterStack.ReceiveLetter("The wedding went well enough", "At " + Label + ", " + tally + " Nobody went home hungry enough to complain, and nobody paid more than the price of the plates.", LetterDefOf.NeutralEvent, new LookTargets(this));
            else
            {
                reputation = Mathf.Max(0f, reputation - 8f);
                Find.LetterStack.ReceiveLetter("The wedding was a failure", "At " + Label + ", " + tally + " It is what the guests will remember about the day.", LetterDefOf.NegativeEvent, new LookTargets(this));
            }
        }

        // WALK-IN LIST: the held seat is let go to the queue; what comes of it is settled when the hour is up.
        public void GiveHeldSeat()
        {
            int now = Find.TickManager.TicksGame;
            if (heldUntil <= now) return;
            gaveUntil = heldUntil;
            heldUntil = 0;
            Messages.Message("The seat held for a booking at " + Label + " has been given to the queue.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
        }

        // BOOKING BOOK: everything the bar has been asked to do, a line or two each.
        public List<string> BookingLines()
        {
            List<string> lines = new List<string>();
            int now = Find.TickManager.TicksGame;
            int day = GenLocalDate.DayOfYear(Map);
            List<Thing> stock = Stock();
            int plates = 0, legendary = 0;
            for (int i = 0; i < stock.Count; i++)
            {
                plates += stock[i].stackCount;
                QualityCategory q;
                if (stock[i].TryGetQuality(out q) && q == QualityCategory.Legendary) legendary += stock[i].stackCount;
            }
            bool cake = InReach(CakeName) != null;
            lines.Add("In the stock now: " + plates + (plates == 1 ? " plate" : " plates") + ", " + legendary + " legendary" + (cake ? ", and a pressed cake" : "") + ".");
            lines.Add("");
            int n = 0;
            if (bookings > 0 && bookedDay == day)
            {
                n++;
                lines.Add("Tonight from " + BookHour + "h: " + bookings + (bookings == 1 ? " seat" : " seats") + " in the name of " + bookName + (bookWish > 0 ? ", who asked for " + WishLabel(bookWish) : "") + ".");
                lines.Add(confirmed ? "    Confirmed by the host at noon: they will come, and on time." : confirmDay == day ? "    Not confirmed: the host has not the skill to send word (Social 8)." : "    Word is sent at noon by a host with Social 8.");
                lines.Add(plates >= bookings ? "    There are plates for them." : "    There are not enough plates for them.");
            }
            if (weddingStage >= 1)
            {
                n++;
                int inDays = (weddingDay - day + 60) % 60;
                if (weddingStage == 2) lines.Add("THE WEDDING, now: " + weddingServed + " of " + weddingGuests + " fed, the centrepiece " + (weddingCake ? "served" : "not yet") + ".");
                else lines.Add("A wedding " + (inDays == 0 ? "this evening" : inDays == 1 ? "tomorrow evening" : "in " + inDays + " days") + ", from " + BookHour + "h: " + weddingGuests + " guests and one legendary dish for the centrepiece.");
                int need = weddingGuests - weddingServed;
                lines.Add("    Plates: " + plates + " of the " + need + " still needed. Centrepiece: " + (weddingCake ? "served" : legendary > 0 ? "a legendary dish is in the stock" : "no legendary dish in the stock") + ". Cake: " + (cake ? "one is in reach" : "none") + ".");
            }
            if (banquetStage >= 1)
            {
                n++;
                if (banquetStage == 1) lines.Add("A banquet is asked for (accept or decline): " + BanquetCourses(false) + ", " + banquetPer + " plates of each, for " + banquetPay + " silver.");
                else if (banquetStage == 2) lines.Add("A banquet in " + (Mathf.Max(0, banquetAt - now) / (float)Day).ToString("0.#") + " days: " + BanquetCourses(false) + ", " + banquetPer + " plates of each, for " + banquetPay + " silver.");
                else lines.Add("THE BANQUET, now: " + BanquetCourses(true) + ".");
                if (banquetFish != null) lines.Add("    The magnate asks for " + banquetFish.label + ", " + banquetPer + " plates of it.");
                if (banquetDrinks) lines.Add("    A drink is wanted with every plate.");
            }
            if (festivalStage >= 1) { n++; lines.Add(festivalStage == 2 ? "THE FESTIVAL, now: " + festivalPlates + " plates served." : "The festival is this evening."); }
            else
            {
                for (int d = 1; d <= 5; d++)
                    if (FestivalDate((day + d) % 60)) { n++; lines.Add("The festival is in " + d + (d == 1 ? " day." : " days.")); }
            }
            BarWorld w = BarWorld.Get;
            if (w != null)
            {
                if (w.birthday != null && w.birthdayBar == this)
                {
                    n++;
                    ThingDef usual = Regulars.Usual(w.birthday);
                    lines.Add("Tonight: " + w.birthday.LabelShort + "'s birthday, with friends.");
                    if (usual != null) lines.Add("    Their usual is " + usual.label + ": " + (InReach(usual.defName) != null ? "in the stock." : "not in the stock."));
                    lines.Add("    A pressed cake would be cut for them: " + (cake ? "one is in reach." : "none in reach."));
                }
                if (w.regulars != null)
                    for (int d = 1; d <= 5; d++)
                        for (int i = 0; i < w.regulars.Count; i++)
                        {
                            Pawn r = w.regulars[i];
                            if (r == null || r.Dead || Regulars.BirthdayOf(r) != (day + d) % 60) continue;
                            n++;
                            ThingDef usual = Regulars.Usual(r);
                            lines.Add("In " + d + (d == 1 ? " day: " : " days: ") + r.LabelShort + "'s birthday" + (usual != null ? " (their usual is " + usual.label + ")" : "") + ".");
                        }
                if (Regulars.OtherHalf(w.coupleA) != null && w.coupleDay >= 0)
                {
                    int inDays = (w.coupleDay - day + 60) % 60;
                    if (inDays <= 5 && GenDate.DaysPassed != w.coupleWed)
                    {
                        n++;
                        lines.Add((inDays == 0 ? "Tonight: " : "In " + inDays + (inDays == 1 ? " day: " : " days: ")) + "the wedding anniversary of " + w.coupleA.LabelShort + " and " + w.coupleB.LabelShort + ".");
                    }
                }
            }
            if (exportDef != null) { n++; lines.Add("Export order: " + exportCount + " " + ExportWhat + " for " + (exportFaction == null ? "a buyer" : exportFaction.Name) + ", " + exportPay + " silver, " + (Mathf.Max(0, exportUntil - now) / (float)Day).ToString("0.#") + " days left."); }
            if (!tableName.NullOrEmpty() && tableDue >= 0)
            {
                n++;
                int inDays = Mathf.Max(0, tableDue - GenDate.DaysPassed);
                lines.Add("The " + tableName + " party mean to come back " + (inDays == 0 ? "any day now" : "in about " + inDays + (inDays == 1 ? " day" : " days")) + ", for " + WishLabel(tableWish) + " (" + tableEvenings + (tableEvenings == 1 ? " evening" : " evenings") + " to their liking so far).");
            }
            if (households.Count > 0) lines.Add("Regular households: " + string.Join(", ", households.ToArray()) + "." + (sentCount > 0 ? " They have sent " + sentCount + (sentCount == 1 ? " party" : " parties") + " to the bar." : ""));
            if (cancelGuest != null && standInDay == GenLocalDate.DayOfYear(Map)) lines.Add("A party cancelled today: " + cancelGuest.LabelShort + ", a regular, is coming in their place.");
            if (standIns > 0) lines.Add("Cancelled evenings filled by regulars so far: " + standIns + ".");
            if (takeBookings && host != null && host.skills != null && host.skills.GetSkill(SkillDefOf.Social).Level < 8)
            {
                Thing cardStack = InReach(CardName);
                lines.Add(cardStack != null ? "Reminder cards in reach: " + cardStack.stackCount + ". The host confirms bookings by card at noon, one a booking." : "The host cannot confirm bookings (Social under 8) and there are no reminder cards in reach.");
            }
            if (!sentName.NullOrEmpty() && bookings > 0 && bookName == sentName) lines.Add("Tonight's " + sentName + " party come on the word of the " + sentBy + " household.");
            if (n == 0) lines.Add("Nothing is booked.");
            return lines;
        }

        // THE COUPLE COME BACK: on the day of the year they were married, the pair are sent for.
        void CoupleVisit()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.coupleA == null || w.coupleB == null) return;
            if (Regulars.OtherHalf(w.coupleA) == null) { w.coupleA = null; w.coupleB = null; return; }
            int today = GenDate.DaysPassed;
            if (today == w.coupleWed || GenLocalDate.DayOfYear(Map) != w.coupleDay) return;
            int h = GenLocalDate.HourOfDay(Map);
            if (!open || host == null || BanquetOn || WeddingNow || h < PartyHour || h >= closeHour - 1) return;
            Pawn a = w.coupleA, b = w.coupleB;
            if (a.Spawned && b.Spawned) return;
            if (w.coupleCalled != today)
            {
                w.coupleCalled = today;
                Invite(a.Faction);
                Find.LetterStack.ReceiveLetter("The couple's anniversary", a.LabelShort + " and " + b.LabelShort + " were married at " + Label + " on this day, and are coming back for it this evening. Each leaves double the tip today.", LetterDefOf.PositiveEvent, new LookTargets(this));
            }
            if (!a.Spawned && !a.Dead && Find.WorldPawns.Contains(a)) Regulars.Bring(this, a);
            if (!b.Spawned && !b.Dead && Find.WorldPawns.Contains(b)) Regulars.Bring(this, b);
        }

        void Bookings(int now)
        {
            int day = GenLocalDate.DayOfYear(Map), h = GenLocalDate.HourOfDay(Map);
            if (bookings > 0 && (day != bookedDay || h >= closeHour))
            {
                // the evening is over and they never sat down
                for (int i = 0; i < bookings; i++) Review(1.5f, "A party that had booked: 1.5 stars. They came and there was no seat for them. \"We booked.\"", 1);
                Messages.Message(bookings + (bookings == 1 ? " booking was" : " bookings were") + " not honoured at " + Label + " today.", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
                bookings = 0;
            }
            if (day != bookedDay && h >= openHour - 2 && h < BookHour)
            {
                bookedDay = day;
                if (!tableName.NullOrEmpty() && tableDue >= 0 && GenDate.DaysPassed > tableDue + 15) { tableName = null; tableDue = -1; tableEvenings = 0; }
                bookingsCalled = false;
                if (!takeBookings || !open || host == null || reputation < 20f || banquetStage >= 2) return;
                if (weddingStage >= 1 && weddingDay == day) return;
                if (openHour > BookHour || closeHour < BookHour + 2) return;
                int n = DayOffToday ? 0 : Rand.Chance((0.25f + reputation / 200f) * (takeDeposit ? 0.5f : 1f)) ? (reputation >= 60f && Rand.Chance(0.4f) ? 2 : 1) : 0;
                bool back = !DayOffToday && !tableName.NullOrEmpty() && tableDue >= 0 && GenDate.DaysPassed >= tableDue;
                if (back && n == 0) n = 1;
                if (n == 0) return;
                bookings = n;
                confirmed = false; confirmDay = -1;
                bookName = bookNames.RandomElement();
                sentBy = null; sentName = null;         // WORD FROM THE HOUSEHOLD
                if (!back && households.Count > 0 && !households.Contains(bookName) && bookName != tableName && Rand.Chance(0.25f))
                {
                    sentBy = households.RandomElement(); sentName = bookName; sentCount++;
                    Messages.Message("The " + bookName + " party, who have booked at " + Label + " this evening, say the " + sentBy + " household sent them. They are minded to be pleased.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                }
                bookWish = BarProgress.FishOfDay != null && Rand.Chance(0.3f) ? WishDay : Rand.RangeInclusive(Diners.Raw, Diners.Stew);
                if (back)
                {
                    bookName = tableName;
                    bookWish = tableWish == WishDay && BarProgress.FishOfDay == null ? Diners.Raw : tableWish;
                    tableDue = -1;
                    Messages.Message("The " + tableName + " party " + (households.Contains(tableName) ? "(a regular household) " : "") + "are coming back to " + Label + ", and ask for the same as last time.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                }
                Messages.Message((n == 1 ? "A seat is" : "Two seats are") + " booked at " + Label + " for this evening, from " + BookHour + "h, in the name of " + bookName + ". They have asked for " + WishLabel(bookWish) + ": have it in the stock and their tip is doubled. Keep the host free.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
            }
            if (bookings > 0 && bookedDay == day && confirmDay != day && h >= 12 && h < BookHour)
            {
                confirmDay = day;
                confirmed = false;
                bool byCard = false;        // REMINDER CARDS
                try { byCard = host != null && host.skills != null && host.skills.GetSkill(SkillDefOf.Social).Level < 8 && SendCards(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] reminder cards: " + e, 81223715); }
                if (host != null && host.skills != null && (byCard || host.skills.GetSkill(SkillDefOf.Social).Level >= 8))
                {
                    if (Rand.Chance(0.125f))
                    {
                        bookings--;
                        Messages.Message(host.LabelShort + " sent word to the " + bookName + " party, and " + (bookings == 0 ? "they have cancelled" : "one of them has cancelled") + " for this evening at " + Label + ". Better to know now than to hold a seat empty.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                        try { OfferCancelled(day); }        // CANCELLATION LIST
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] the cancellation list: " + e, 81223713); }
                    }
                    if (bookings > 0)
                    {
                        confirmed = true;
                        Messages.Message(host.LabelShort + " has confirmed this evening's booking at " + Label + " with the " + bookName + " party: they will come, and on time.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
            }
            try { StandInComes(day, h); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stand-in regular: " + e, 81223714); }
            if (gaveUntil > 0 && now >= gaveUntil)
            {
                gaveUntil = 0;
                if (heldLate)
                {
                    heldLate = false;
                    bool stool = false;
                    try { stool = bookings > 0 && host != null && BarProgress.StandbyStoolNear(this); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the standby stool: " + e, 81223711); }
                    if (stool)
                    {
                        // STANDBY STOOL: the booking is saved
                        stoolDay = GenDate.DaysPassed; stoolSaves++;
                        Messages.Message("The " + (bookName.NullOrEmpty() ? "booked" : bookName) + " party were only late and found their seat at " + Label + " given away. " + host.LabelShort + " has put the folding stool out for them: the booking stands, though they will think the less of the evening for it.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                        if (BarMap.Of(Map).GuestCount() == 0) Invite();
                        return;
                    }
                    if (bookings > 0) bookings--;
                    Review(1f, "The " + (bookName.NullOrEmpty() ? "booked" : bookName) + " party: 1 star. They were a little late and their seat had been given to somebody off the street. \"We booked.\"", 2);
                    Messages.Message("The party that had booked at " + Label + " were only late, and found their seat given away. They have left, and said what they thought.", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
                }
                else
                {
                    int kept = takeDeposit ? 15 + Mathf.RoundToInt(reputation / 4f) : 0;
                    if (kept > 0) Pay(kept);
                    Messages.Message("The party that had booked at " + Label + " never came: giving their seat away was the right call." + (kept > 0 ? " Their deposit of " + kept + " silver is the bar's as well." : ""), new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            if (heldUntil > 0 && now >= heldUntil && heldLate)
            {
                heldUntil = 0; heldLate = false;
                Messages.Message("The party that had booked at " + Label + " have arrived, late. Their seat was kept for them.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                if (BarMap.Of(Map).GuestCount() == 0) Invite();
            }
            if (heldUntil > 0 && now >= heldUntil)
            {
                heldUntil = 0;
                int deposit = takeDeposit ? 15 + Mathf.RoundToInt(reputation / 4f) : 0;
                if (deposit > 0) Pay(deposit);
                Messages.Message("A party that had booked at " + Label + " never came. The seat was held for them for an hour." + (deposit > 0 ? " Their deposit of " + deposit + " silver is the bar's." : " A deposit (on the menu) would have paid for it."), new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
            }
            // nobody about to keep the booking: the party is on its way
            if (BookedNow && !bookingsCalled)
            {
                bookingsCalled = true;
                float roll = confirmed ? 1f : Rand.Value;
                heldLate = false;
                if (roll < 0.125f)
                {
                    // one of them will not come, and the bar does not know it yet
                    bookings--;
                    heldUntil = now + 2500;
                    if (bookings == 0) return;
                }
                else if (roll < 0.25f)
                {
                    // WALK-IN LIST: they are only late, and the bar does not know that either
                    heldLate = true;
                    heldUntil = now + 2500;
                    return;
                }
                if (BarMap.Of(Map).GuestCount() == 0) Invite();
            }
        }

        // ---- the banquet
        public bool BanquetOn { get { return banquetStage == 3; } }

        // The three courses and how far along each is, for letters and the inspect pane.
        public string BanquetCourses(bool progress)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < banquetStyles.Count; i++)
            {
                if (i > 0) sb.Append(i == banquetStyles.Count - 1 ? " and " : ", ");
                if (progress) sb.Append(Diners.TasteLabel(banquetStyles[i]) + " " + (i < banquetDone.Count ? banquetDone[i] : 0) + "/" + banquetPer);
                else sb.Append(Diners.TasteLabel(banquetStyles[i]));
            }
            return sb.ToString();
        }

        // The magnate's extra wishes, as a sentence or two for a letter, or nothing.
        public string BanquetWishes()
        {
            string s = "";
            if (banquetFish != null) s += " They would like at least " + banquetPer + " of the plates to be made of " + banquetFish.label + ", and will add half as much again to the fee if they are.";
            if (banquetDrinks) s += " They would like sake or tea with every plate, and will add a quarter to the fee if nobody goes without.";
            return s;
        }

        bool BanquetComplete
        {
            get
            {
                for (int i = 0; i < banquetStyles.Count; i++) if (i >= banquetDone.Count || banquetDone[i] < banquetPer) return false;
                return true;
            }
        }

        // How many plates of this style the party is still owed.
        public int BanquetOwed(int style)
        {
            int k = banquetStyles.IndexOf(style);
            if (k < 0 || k >= banquetDone.Count) return 0;
            return Mathf.Max(0, banquetPer - banquetDone[k]);
        }

        void Banquet(int now)
        {
            int h = GenLocalDate.HourOfDay(Map);
            if (banquetStage == 0)
            {
                if (!open || host == null || reputation < 40f || now < nextBanquet || !BanquetHours) return;
                if (nextBanquet == 0) { nextBanquet = now + Rand.Range(3 * Day, 6 * Day); return; }
                var styles = new List<int> { Diners.Raw, Diners.Fried, Diners.Grilled, Diners.Stew };
                if (reputation >= 70f) styles.Add(Diners.Grand);
                banquetStyles.Clear();
                banquetDone.Clear();
                for (int i = 0; i < 3; i++)
                {
                    int pick = styles.RandomElement();
                    styles.Remove(pick);
                    banquetStyles.Add(pick);
                    banquetDone.Add(0);
                }
                banquetPer = reputation >= 75f ? 3 : 2;
                banquetPay = Mathf.RoundToInt((400f + reputation * 12f) * (banquetPer / 2f) / 10f) * 10;
                if (!patronName.NullOrEmpty()) banquetPay = Mathf.RoundToInt(banquetPay * Mathf.Min(2.5f, 1f + 0.25f * patronEvenings) / 10f) * 10;
                banquetFish = null;
                banquetDrinks = false;
                if (reputation >= 55f && Rand.Chance(0.4f))
                {
                    var kinds = new List<ThingDef>();
                    foreach (ThingDef d in FishTiers.AllFish) if (!FishTiers.IsSashimi(d) && FishTiers.Of(d) <= FishTiers.Rare) kinds.Add(d);
                    if (kinds.Count > 0) banquetFish = kinds.RandomElement();
                }
                if (reputation >= 50f && Rand.Chance(0.4f)) banquetDrinks = true;
                banquetUntil = now + 2 * Day;
                banquetStage = 1;
                Find.LetterStack.ReceiveLetter(patronName.NullOrEmpty() ? "A banquet at the sushi bar" : patronName + " books the bar",
                    (patronName.NullOrEmpty() ? "A magnate who has heard of " + Label + " wants it for an evening, for a party of friends." : patronName + ", the patron of " + Label + ", wants it for an evening again, as they do every season (" + patronEvenings + (patronEvenings == 1 ? " perfect evening" : " perfect evenings") + " here so far, and the fee has grown with them). Fail them once and they will not be back." + (chairSlight ? " They have heard that their seat at the bar was taken away, and are coming all the same, but not pleased: every plate of the evening starts half a star down." : "")) + " They ask for three courses: " + BanquetCourses(false) + ", " + banquetPer + " plates of each.\n\nIf you accept (the button is on the bar), the party comes at " + BanquetHour + "h on the second evening after, and the bar is theirs until it closes. Every guest eats course after course from the bar's stock, and each plate is paid for as usual. If every course is served in full and the evening's reviews average four stars or better, the magnate pays " + banquetPay + " silver besides and the bar's name rises. If not, it falls a long way." + (BanquetWishes().Length > 0 ? "\n\n" + BanquetWishes().Trim() : "") + "\n\nDeclining costs nothing. The offer stands for two days.",
                    LetterDefOf.PositiveEvent, new LookTargets(this));
            }
            else if (banquetStage == 1)
            {
                if (now <= banquetUntil) return;
                banquetStage = 0;
                nextBanquet = now + Rand.Range(6 * Day, 10 * Day);
                Messages.Message("The magnate's offer of a banquet at " + Label + " went unanswered, and they have gone elsewhere.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
            }
            else if (banquetStage == 2)
            {
                if (now >= banquetAt - 2500 && h >= BanquetHour && h < closeHour) BeginBanquet(now);
            }
            else if (banquetStage == 3)
            {
                if ((h < BanquetHour || h >= closeHour) && (!AnySeated || h != closeHour)) EndBanquet(now);
            }
        }

        public void AcceptBanquet()
        {
            if (banquetStage != 1) return;
            int now = Find.TickManager.TicksGame;
            int hours = (BanquetHour - GenLocalDate.HourOfDay(Map) + 24) % 24;
            if (hours == 0) hours = 24;
            banquetAt = now + hours * 2500 + Day;
            banquetStage = 2;
            Messages.Message("The banquet at " + Label + " is booked. Have " + banquetPer + " plates each of " + BanquetCourses(false) + " in its stock by " + BanquetHour + "h, " + ((banquetAt - now) / (float)Day).ToString("0.#") + " days from now.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        public void DeclineBanquet()
        {
            if (banquetStage != 1) return;
            banquetStage = 0;
            nextBanquet = Find.TickManager.TicksGame + Rand.Range(6 * Day, 10 * Day);
        }

        void BeginBanquet(int now)
        {
            banquetStage = 3;
            banquetPlates = 0;
            banquetFishPlates = 0;
            banquetDry = 0;
            banquetStars = 0f;
            for (int i = 0; i < banquetDone.Count; i++) banquetDone[i] = 0;
            Invite();
            Sound("OS_Bar_Gong");
            Find.LetterStack.ReceiveLetter("The banquet begins",
                "The magnate's party has come to " + Label + ". Until it closes at " + closeHour + "h the bar is theirs: " + banquetPer + " plates each of " + BanquetCourses(false) + ". Keep the host at the bar and the stock within the ring.",
                LetterDefOf.NeutralEvent, new LookTargets(this));
        }

        void EndBanquet(int now)
        {
            bool full = BanquetComplete;
            float mean = banquetPlates > 0 ? banquetStars / banquetPlates : 0f;
            banquetStage = 0;
            nextBanquet = now + Rand.Range(8 * Day, 14 * Day);
            string patronWords = "";
            try
            {
                if (full && mean >= 4.75f)
                {
                    if (patronName.NullOrEmpty())
                    {
                        patronName = patronFirst.RandomElement() + " " + patronLast.RandomElement();
                        patronEvenings = 1;
                        patronWords = "\n\nThe magnate has given their name, which they had not before: " + patronName + ". They mean to make a habit of " + Label + ", and will book it again in a season. They are the bar's patron now, and their fee will grow with every evening as good as this one.";
                    }
                    else
                    {
                        patronEvenings++;
                        patronWords = "\n\n" + patronName + " has had " + patronEvenings + " perfect evenings here, and will be back in a season.";
                        try { patronWords += PatronGift(); }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] the patron's gift: " + e, 81223534); }
                    }
                }
                else if (!patronName.NullOrEmpty() && !(full && mean >= 4f))
                {
                    patronWords = "\n\n" + patronName + " was the bar's patron. They are not any more.";
                    patronName = null; patronEvenings = 0;
                }
                chairSlight = false;        // EMPTY CHAIR: spent
                if (!patronName.NullOrEmpty()) nextBanquet = now + 15 * Day;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bar's patron: " + e, 81223441); }
            if (full && mean >= 4f)
            {
                int fee = banquetPay;
                string extras = "";
                try { if (ScreenNear()) extras += DirtSeen() >= 6 ? " The party admired the painted screen, and saw nothing of what was behind it, which was as well." : " The party admired the painted screen, and said a room is better for not seeing its kitchen."; }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the screen at the banquet: " + e, 81223698); }
                if (banquetFish != null)
                {
                    if (banquetFishPlates >= banquetPer) { fee += banquetPay / 2; extras += " The " + banquetFish.label + " was on the table as they had asked, and they paid for the pleasure."; }
                    else extras += " There was not the " + banquetFish.label + " they had hoped for (" + banquetFishPlates + " of " + banquetPer + " plates).";
                }
                if (banquetDrinks)
                {
                    if (banquetDry == 0 && banquetPlates > 0) { fee += banquetPay / 4; extras += " No cup stood empty all evening."; }
                    else extras += " " + banquetDry + (banquetDry == 1 ? " plate" : " plates") + " went out with nothing to drink.";
                }
                if (mean >= 4.75f)
                {
                    try
                    {
                        Thing gold = ThingMaker.MakeThing(ThingDefOf.Gold);
                        gold.stackCount = Mathf.Clamp(Mathf.RoundToInt(banquetPay / 40f), 10, 60);
                        int n = gold.stackCount;
                        if (GenPlace.TryPlaceThing(gold, InteractionCell, Map, ThingPlaceMode.Near)) extras += " It was a perfect evening, and the magnate left " + n + " gold on the bar on the way out.";
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the magnate's gift: " + e, 81223400); }
                }
                Pay(fee);
                reputation = Mathf.Min(100f, reputation + 10f);
                Find.LetterStack.ReceiveLetter("The banquet was a success",
                    "Every course came to the bar as it was asked for, and the party's reviews came to " + mean.ToString("0.0") + " stars. The magnate has paid " + fee + " silver over the price of the plates, and will be talking about " + Label + " for some time." + extras + patronWords,
                    LetterDefOf.PositiveEvent, new LookTargets(this));
            }
            else
            {
                reputation = Mathf.Max(0f, reputation - 15f);
                string what = !full ? "The courses were not all served (" + BanquetCourses(true) + ")." : "Every course was served, but the party's reviews came to only " + mean.ToString("0.0") + " stars.";
                Find.LetterStack.ReceiveLetter("The banquet failed",
                    what + " The magnate has paid for the plates and nothing more, and will be talking about " + Label + " for some time." + patronWords,
                    LetterDefOf.NegativeEvent, new LookTargets(this));
            }
        }

        // ---- special requests
        // ---- export orders
        void Exports(int now)
        {
            try { CourierCheck(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the export courier: " + e, 81223526); courier = null; }
            if (nextExport < 0) nextExport = now + Rand.Range(6 * Day, 12 * Day);
            if (exportDef != null)
            {
                if (now > exportUntil || exportFaction == null || exportFaction.defeated || exportFaction.HostileTo(Faction.OfPlayer))
                {
                    Messages.Message("The order for " + exportCount + " " + exportDef.label + " from " + (exportFaction == null ? "abroad" : exportFaction.Name) + " was not sent from " + Label + " in time. It has lapsed." + (cratePacked && CrateOk ? " The crate has been opened and the goods put back." : ""), new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                    CrateBack();            // THE CRATE
                    exportDef = null; exportFaction = null;
                }
                else if (cratePacked && !CrateOk) CrateLost();
                return;
            }
            if (!open || reputation < 25f || now < nextExport) return;
            nextExport = now + Rand.Range(14 * Day, 21 * Day);
            var goods = new List<ThingDef>();
            for (int i = 0; i < exportNames.Length; i++)
            {
                ThingDef g = DefDatabase<ThingDef>.GetNamedSilentFail(exportNames[i]);
                if (g != null) goods.Add(g);
            }
            var buyers = new List<Faction>();
            foreach (Faction f in Find.FactionManager.AllFactionsVisible)
                if (f != null && !f.IsPlayer && !f.defeated && f.def != null && f.def.humanlikeFaction && !f.HostileTo(Faction.OfPlayer)) buyers.Add(f);
            if (goods.Count == 0 || buyers.Count == 0) return;
            exportDef = goods.RandomElement();
            exportFaction = buyers.RandomElement();
            exportCount = Mathf.Min(exportDef.stackLimit, Rand.RangeInclusive(2, 6) * 5);
            // COURIER'S WORD: what the last courier said at home
            int word = 0;
            string wordId = exportFaction.GetUniqueLoadID();
            if (courierWord != null && courierWord.TryGetValue(wordId, out word))
            {
                courierWord.Remove(wordId);
                exportCount = Mathf.Clamp(Mathf.RoundToInt(exportCount * (word > 0 ? 1.2f : 0.8f)), 5, exportDef.stackLimit);
            }
            exportPay = Mathf.Max(20, Mathf.RoundToInt(exportCount * exportDef.BaseMarketValue * 1.6f / 5f) * 5);
            // ASKED FOR BY NAME
            exportHouse = null;
            string sentHouse;
            if (houseSent != null && houseSent.TryGetValue(wordId, out sentHouse) && !sentHouse.NullOrEmpty() && exportDef.defName != "OS_Pickles")
            {
                bool stands = false;
                foreach (Building_SushiBar b in Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                    if (b != null && b.Spawned && b.barName == sentHouse) stands = true;
                if (stands) { exportHouse = sentHouse; exportPay = Mathf.RoundToInt(exportPay * 1.2f / 5f) * 5; }
            }
            exportUntil = now + 8 * Day;
            Find.LetterStack.ReceiveLetter("An export order",
                exportFaction.Name + " has had something from " + Label + "'s kitchen and wants more of it: " + exportCount + " " + ExportWhat + (exportHouse.NullOrEmpty() ? "" : " (bottles under that name only, and a fifth more paid for them)") + ", for " + exportPay + " silver, which is well over what a trader gives." + (word > 0 ? " Their last courier was fed well here and said so: the order is a fifth bigger for it." : word < 0 ? " Their last courier was kept waiting past dark and said so: the order is a fifth smaller for it." : "") + "\n\nPut that many within the bar's stock ring in the next eight days and use the bar's Send the order button. Their people will come to eat more often for it, and think better of the colony. An order not sent costs nothing.",
                LetterDefOf.PositiveEvent, new LookTargets(this));
        }

        // How many of the ordered thing lie unforbidden in the stock ring.
        int ExportReady()
        {
            if (exportDef == null || !Spawned) return 0;
            int n = 0;
            List<Thing> all = Map.listerThings.ThingsOfDef(exportDef);
            for (int i = 0; i < all.Count; i++)
                if (all[i] != null && all[i].Spawned && !all[i].IsForbidden(Faction.OfPlayer) && all[i].Position.InHorDistOf(Position, StockRadius) && ExportFits(all[i])) n += all[i].stackCount;
            return n;
        }

        // COURIER: one of the buyer's people, walking in to fetch the order. False if none could be sent.
        bool CallCourier()
        {
            Faction f = exportFaction;
            if (f == null || f.defeated || f.HostileTo(Faction.OfPlayer) || f.def == null || !f.def.humanlikeFaction) return false;
            PawnKindDef kind = f.RandomPawnKind();
            if (kind == null) return false;
            IntVec3 edge;
            if (!RCellFinder.TryFindRandomPawnEntryCell(out edge, Map, CellFinder.EdgeRoadChance_Neutral)) return false;
            if (!Map.reachability.CanReach(edge, InteractionCell, PathEndMode.OnCell, TraverseParms.For(TraverseMode.PassDoors))) return false;
            Pawn p = PawnGenerator.GeneratePawn(kind, f);
            if (p == null) return false;
            GenSpawn.Spawn(p, edge, Map);
            LordMaker.MakeNewLord(f, new LordJob_VisitColony(f, InteractionCell), Map, new List<Pawn> { p });
            courier = p;
            courierUntil = Find.TickManager.TicksGame + Day;
            Messages.Message(p.LabelShort + " of " + f.Name + " has come for the order of " + exportCount + " " + exportDef.label + " and is walking to " + Label + ". Keep the goods in the bar's ring until they get there.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            return true;
        }

        void CourierCheck(int now)
        {
            if (courier == null) return;
            bool lost = courier.Dead || !courier.Spawned || courier.Map != Map || courier.Downed || now > courierUntil;
            if (exportDef == null) { courier = null; return; }
            if (lost)
            {
                courier = null;
                if (cratePacked || ExportReady() >= exportCount) ShipExportNow(false);
                return;
            }
            if (!courier.Position.InHorDistOf(Position, StockRadius)) return;
            Pawn who = courier;
            courier = null;
            if (!cratePacked && ExportReady() < exportCount)
            {
                Messages.Message(who.LabelShort + " has come to " + Label + " for the order and found it short. Nothing was sent; the order stands until it lapses.", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
                return;
            }
            MoteMaker.ThrowText(who.DrawPos, Map, "Order collected", new Color(1f, 0.93f, 0.7f), 4f);
            // COURIER'S WORD
            lastCourier = who;
            int courierHour = GenLocalDate.HourOfDay(Map);
            if (courierHour >= 20 || courierHour < 5)
            {
                CourierSays(who, -1);
                Messages.Message(who.LabelShort + " was kept waiting past dark for the order at " + Label + ", and will say so at home, unless a good plate changes their mind.", new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
            }
            ShipExportNow(true);
        }

        void ShipExport()
        {
            if (exportDef == null) return;
            if (!cratePacked)
            {
                // THE CRATE: packed first, by the host
                if (ExportReady() < exportCount) return;
                if (DefDatabase<ThingDef>.GetNamedSilentFail(CrateName) != null)
                {
                    if (!HostAvailable) { Messages.Message("The host must be at " + Label + " to pack the order into its crate.", new LookTargets(this), MessageTypeDefOf.RejectInput, false); return; }
                    if (!PackCrate()) return;
                }
            }
            if (courier != null)
            {
                Messages.Message(courier.LabelShort + " is already on the way to " + Label + " for the order.", new LookTargets(courier), MessageTypeDefOf.RejectInput, false);
                return;
            }
            try { if (CallCourier()) return; }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] calling the export courier: " + e, 81223527); courier = null; }
            ShipExportNow(false);
        }

        void ShipExportNow(bool byCourier)
        {
            if (exportDef == null) return;
            bool crated = cratePacked;              // THE CRATE: the goods are in it already
            if (crated)
            {
                if (!CrateOk) { CrateLost(); return; }
                exportCrate.Destroy(DestroyMode.Vanish);
                exportCrate = null; cratePacked = false;
            }
            else if (ExportReady() < exportCount) return;
            int left = crated ? 0 : exportCount;
            List<Thing> all = new List<Thing>(Map.listerThings.ThingsOfDef(exportDef));
            for (int i = 0; i < all.Count && left > 0; i++)
            {
                Thing t = all[i];
                if (t == null || !t.Spawned || t.IsForbidden(Faction.OfPlayer) || !t.Position.InHorDistOf(Position, StockRadius)) continue;
                if (!ExportFits(t)) continue;           // ASKED FOR BY NAME
                int take = Math.Min(left, t.stackCount);
                ExportHouseNote(t);
                Thing gone = take >= t.stackCount ? t : t.SplitOff(take);
                if (!gone.Destroyed) gone.Destroy(DestroyMode.Vanish);
                left -= take;
            }
            Pay(exportPay);
            Faction buyer = exportFaction;
            string what = exportCount + " " + exportDef.label;
            exportDef = null; exportFaction = null;
            reputation = Mathf.Min(100f, reputation + 2f);
            bool coming = false;
            if (buyer != null)
            {
                try { buyer.TryAffectGoodwillWith(Faction.OfPlayer, 8, false, false); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] goodwill for an export order: " + e, 81223436); }
                if (!byCourier) coming = Invite(buyer);
            }
            Messages.Message(what + " sent from " + Label + (buyer == null ? "" : " to " + buyer.Name) + " for " + exportPay + " silver." + (coming ? " Some of their people have come to eat where it was made." : ""), new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        void Requests(int now)
        {
            if (wantDef != null)
            {
                if (now > wantUntil)
                {
                    Messages.Message("Nobody came for the " + RequestLabel() + " that was asked of " + Label + ". The request has lapsed.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                    wantDef = null;
                    reputation = Mathf.Max(0f, reputation - 2f);
                    nextRequest = now + Rand.Range(3 * Day, 6 * Day);
                }
                return;
            }
            if (!open || host == null || reputation < 15f || now < nextRequest) return;
            var plain = new List<ThingDef>();
            var signature = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (!Dishes.IsDish(d)) continue;
                if (Specialties.Is(d) && !Specialties.Stocked(d, Map)) continue;      // a creature's own dish, only if there is some of it here
                CompProperties_Dish props = d.GetCompProperties<CompProperties_Dish>();
                if (props != null && props.signature) signature.Add(d); else plain.Add(d);
            }
            if (plain.Count == 0) { nextRequest = now + Day; return; }
            bool great = signature.Count > 0 && reputation >= 50f && Rand.Chance(0.35f);
            wantDef = great ? signature.RandomElement() : plain.RandomElement();
            QualityCategory q = reputation < 35f ? QualityCategory.Good : reputation < 65f ? QualityCategory.Excellent : reputation < 90f ? QualityCategory.Masterwork : QualityCategory.Legendary;
            wantQuality = (int)q;
            float worth = wantDef.BaseMarketValue * Dishes.PriceFactor(q) * (3f + reputation / 25f);
            wantReward = Mathf.Max(150, Mathf.RoundToInt(worth / 10f) * 10);
            wantUntil = now + 6 * Day;
            Find.LetterStack.ReceiveLetter("A request for the sushi bar",
                "Somebody who has heard of " + Label + " has sent word ahead. They want " + RequestLabel() + ", and they will pay " + wantReward + " silver for it, on top of the price.\n\nHave one in the bar's stock within six days. The first diner to sit down while it is there is the one who asked.\n\nA dish's quality comes from the cook, from how fine the fish is, and from how fresh. Dishes of common fish are never better than excellent.",
                LetterDefOf.PositiveEvent, new LookTargets(this));
        }

        public string RequestLabel()
        {
            if (wantDef == null) return "";
            return wantDef.label + " of " + ((QualityCategory)wantQuality).GetLabel() + " quality or better";
        }

        public bool Wanted(Thing t)
        {
            if (wantDef == null || t.def != wantDef) return false;
            CompDish d = t.TryGetComp<CompDish>();
            return d != null && (int)d.Quality >= wantQuality;
        }

        // What this diner pointed at in the tank, if they did and are still at the bar.
        public static ThingDef PointedAt(Pawn diner)
        {
            if (diner == null || diner.jobs == null) return null;
            JobDriver_DineAtBar d = diner.jobs.curDriver as JobDriver_DineAtBar;
            return d == null ? null : d.pointed;
        }

        // A dish in the stock made of this kind of fish.
        public Thing DishOf(ThingDef fish)
        {
            if (fish == null) return null;
            List<Thing> stock = Stock();
            for (int i = 0; i < stock.Count; i++)
            {
                CompDish cd = stock[i].TryGetComp<CompDish>();
                if (cd != null && cd.fish == fish) return stock[i];
            }
            return null;
        }

        // RING ON THE TICKET: the unserved diners either side of this one want what they have.
        public void Envy(Pawn diner, ThingDef def)
        {
            if (def == null || BanquetOn) return;
            int at = seats.IndexOf(diner);
            if (at < 0) return;
            for (int k = -1; k <= 1; k += 2)
            {
                int i = at + k;
                if (i < 0 || i >= seats.Count) continue;
                Pawn p = seats[i];
                if (p == null || !p.Spawned || p.jobs == null) continue;
                JobDriver_DineAtBar d = p.jobs.curDriver as JobDriver_DineAtBar;
                if (d == null || !d.Unserved || d.envy != null) continue;
                d.envy = def;
                MoteMaker.ThrowText(p.DrawPos, Map, "The same for me", new Color(1f, 0.9f, 0.5f), 3.5f);
            }
        }

        // The best plate in the stock of the dish this diner saw next to them, if any.
        Thing EnvyPick(Pawn diner, List<Thing> stock)
        {
            JobDriver_DineAtBar d = diner == null || diner.jobs == null ? null : diner.jobs.curDriver as JobDriver_DineAtBar;
            if (d == null || d.envy == null) return null;
            Thing best = null;
            int bestQ = -1;
            for (int i = 0; i < stock.Count; i++)
            {
                if (stock[i].def != d.envy) continue;
                QualityCategory q;
                int rank = stock[i].TryGetQuality(out q) ? (int)q : 2;
                if (rank > bestQ) { bestQ = rank; best = stock[i]; }
            }
            return best;
        }

        // ---- serving one diner
        // One dish leaves the stock: the one asked for by request if this is it; else one to the diner's taste if there
        // is one; and among those, by their purse - a pauper the cheapest, the rich the dearest, the rest as they fancy.
        public bool Serve(Pawn diner, out ThingDef def, out int quality, out float value, out bool request, out ThingDef fish)
        {
            def = null; quality = 2; value = 0f; request = false; fish = null;
            lastSet = false;
            lastBreakfast = false;
            lastFlight = false;
            lastFan = null;
            if (BreakfastNow && diner != null && Diners.Purse(diner) <= Diners.Ordinary && !Critic.Is(diner) && !Rival.Is(diner))
            {
                Thing meal = InReach(PorridgeName);       // RICE PORRIDGE: the proper breakfast first
                lastPorridge = meal != null;
                if (meal == null) meal = InReach("OS_StaffMeal");
                if (meal != null)
                {
                    def = meal.def;
                    value = meal.MarketValue;
                    lastName = null; lastCook = null;
                    UseNote(meal);
                    Thing eaten = meal.stackCount > 1 ? meal.SplitOff(1) : meal;
                    if (!eaten.Destroyed) eaten.Destroy(DestroyMode.Vanish);
                    lastBreakfast = true;
                    return true;
                }
            }
            List<Thing> stock = Stock();
            if (stock.Count == 0) return false;
            Thing pick = null;
            for (int i = 0; i < stock.Count; i++) if (Wanted(stock[i])) { pick = stock[i]; request = true; break; }
            if (pick == null && !BanquetOn)
            {
                // REVIEWERS: the dish they wrote ahead for, the best plate of it
                ThingDef asked = Reviewers.Wants(diner);
                int bestQ = -1;
                if (asked != null)
                    for (int i = 0; i < stock.Count; i++)
                    {
                        if (stock[i].def != asked) continue;
                        QualityCategory rq;
                        int rank = stock[i].TryGetQuality(out rq) ? (int)rq : 2;
                        if (rank > bestQ) { bestQ = rank; pick = stock[i]; }
                    }
            }
            if (pick == null && !BanquetOn) pick = DishOf(PointedAt(diner));
            if (pick == null && !BanquetOn) pick = EnvyPick(diner, stock);
            if (fanOf != null && Find.TickManager.TicksGame > fanUntil) fanOf = null;
            if (pick == null && !BanquetOn && fanOf != null && diner != null && !Critic.Is(diner) && !Rival.Is(diner) && Regulars.Usual(diner) == null)
            {
                // the admirer: anything by that cook, a named plate before a plain one
                for (int i = 0; i < stock.Count; i++)
                {
                    CompDish fc = stock[i].TryGetComp<CompDish>();
                    if (fc == null || fc.madeBy != fanOf) continue;
                    if (pick == null) pick = stock[i];
                    if (!fc.name.NullOrEmpty()) { pick = stock[i]; break; }
                }
                if (pick != null) { lastFan = fanOf; fanOf = null; }
            }
            if (pick == null && !BanquetOn)
            {
                // what they asked for when they booked
                JobDriver_DineAtBar asked = diner.jobs == null ? null : diner.jobs.curDriver as JobDriver_DineAtBar;
                if (asked != null && asked.wish > 0)
                    for (int i = 0; i < stock.Count; i++)
                    {
                        bool answers;
                        if (asked.wish == WishDay) { CompDish wc = stock[i].TryGetComp<CompDish>(); answers = wc != null && BarProgress.IsFishOfDay(wc.fish); }
                        else answers = Diners.StyleOf(stock[i].def) == asked.wish;
                        if (answers) { pick = stock[i]; break; }
                    }
            }
            if (pick == null && !BanquetOn && TalkDish != null && !Regulars.Is(diner))
                for (int i = 0; i < stock.Count; i++) if (stock[i].def == talkDef) { pick = stock[i]; break; }
            if (pick == null && !BanquetOn && diner != null && diner == goldFriend && goldFriendDish != null)
            {
                // A FRIEND'S FIRST ORDER: whatever the regular who brought them always has
                for (int i = 0; i < stock.Count; i++) if (stock[i].def == goldFriendDish) { pick = stock[i]; break; }
                if (pick != null && diner.Spawned) MoteMaker.ThrowText(diner.DrawPos, Map, "\"I'll have what they have\"", new Color(1f, 0.88f, 0.4f), 3.5f);
            }
            if (pick == null && !BanquetOn)
            {
                ThingDef usual = Regulars.Usual(diner);
                if (usual != null)
                    for (int i = 0; i < stock.Count; i++) if (stock[i].def == usual) { pick = stock[i]; break; }
            }
            if (pick == null && BanquetOn)
            {
                // the course most still owed, and the dearest plate of it
                int most = 0;
                for (int i = 0; i < stock.Count; i++)
                {
                    int owed = BanquetOwed(Diners.StyleOf(stock[i].def));
                    if (owed > most || (owed > 0 && owed == most && pick != null && stock[i].MarketValue > pick.MarketValue)) { most = owed; pick = stock[i]; }
                }
            }
            // the set menu, for one with no wish of their own
            if (pick == null && !BanquetOn && flight && (Critic.Is(diner) || Diners.Purse(diner) >= Diners.Wealthy) && Rand.Chance(0.5f))
            {
                List<Thing> three = Flight(stock);
                if (three != null)
                {
                    CompDish best = three[0].TryGetComp<CompDish>();
                    def = three[0].def;
                    quality = best == null ? 2 : (int)best.Quality;
                    fish = best == null ? null : best.fish;
                    lastName = best == null ? null : best.name;
                    lastCook = best == null ? null : best.madeBy;
                    value = 0f;
                    lastFlightFish = fish;
                    for (int i = 0; i < three.Count && lastFlightFish != null; i++)
                    {
                        CompDish fc = three[i].TryGetComp<CompDish>();
                        if (fc == null || fc.fish != lastFlightFish) lastFlightFish = null;
                    }
                    for (int i = 0; i < three.Count; i++)
                    {
                        value += three[i].MarketValue * 0.95f;
                        Thing one3 = three[i].stackCount > 1 ? three[i].SplitOff(1) : three[i];
                        if (!one3.Destroyed) one3.Destroy(DestroyMode.Vanish);
                    }
                    lastFlight = true;
                    flightsSold++;
                    return true;
                }
            }
            if (pick == null && !BanquetOn && setA != null && setB != null && setA != setB && Rand.Chance(SetOfSeason ? 0.8f : 0.4f))
            {
                Thing first = null, second = null;
                for (int i = 0; i < stock.Count; i++)
                {
                    if (first == null && stock[i].def == setA) first = stock[i];
                    else if (second == null && stock[i].def == setB) second = stock[i];
                }
                if (first != null && second != null)
                {
                    CompDish ca = first.TryGetComp<CompDish>(), cb = second.TryGetComp<CompDish>();
                    int qa = ca == null ? 2 : (int)ca.Quality, qb = cb == null ? 2 : (int)cb.Quality;
                    def = setA;
                    quality = Math.Min(qa, qb);
                    fish = ca == null ? null : ca.fish;
                    lastName = null;
                    value = (first.MarketValue + second.MarketValue) * (SetOfSeason ? 1f : 0.9f);
                    UseNote(first);
                    Thing a1 = first.stackCount > 1 ? first.SplitOff(1) : first;
                    if (!a1.Destroyed) a1.Destroy(DestroyMode.Vanish);
                    UseNote(second);
                    Thing b1 = second.stackCount > 1 ? second.SplitOff(1) : second;
                    if (!b1.Destroyed) b1.Destroy(DestroyMode.Vanish);
                    lastSet = true;
                    setsSold++;
                    return true;
                }
            }
            if (pick == null)
            {
                int taste = Diners.Taste(diner), purse = Diners.Purse(diner);
                bool hot = HotDay && !BanquetOn;            // HOT DAY, COLD PLATES
                if (hot && (taste == Diners.Stew || taste == Diners.Grilled)) taste = Diners.Raw;
                var liked = new List<Thing>();
                if (taste != Diners.Any)
                    for (int i = 0; i < stock.Count; i++) if (Diners.StyleOf(stock[i].def) == taste) liked.Add(stock[i]);
                List<Thing> from = liked.Count > 0 ? liked : stock;
                if (hot)
                {
                    var cold = new List<Thing>();
                    for (int i = 0; i < from.Count; i++) if (!HotPlate(from[i].def)) cold.Add(from[i]);
                    if (cold.Count == 0 && from != stock)
                        for (int i = 0; i < stock.Count; i++) if (!HotPlate(stock[i].def)) cold.Add(stock[i]);
                    if (cold.Count > 0) from = cold;
                }
                if (purse != Diners.Pauper)
                {
                    // a grilled frame is a pauper's plate: the rest take one only when there is nothing else
                    var better = new List<Thing>();
                    for (int i = 0; i < from.Count; i++) if (from[i].def.defName != "OS_Dish_GrilledFrame") better.Add(from[i]);
                    if (better.Count == 0 && from != stock)
                        for (int i = 0; i < stock.Count; i++) if (stock[i].def.defName != "OS_Dish_GrilledFrame") better.Add(stock[i]);
                    if (better.Count > 0) from = better;
                }
                if (purse == Diners.Pauper)
                    for (int i = 0; i < stock.Count; i++) if (stock[i].def.defName == PickledName) { pick = stock[i]; break; }
                if (pick != null) { }
                else if (purse == Diners.Pauper || purse >= Diners.Wealthy)
                {
                    float best = -1f;
                    for (int i = 0; i < from.Count; i++)
                    {
                        float v = from[i].MarketValue;
                        if (pick == null || (purse == Diners.Pauper ? v < best : v > best)) { best = v; pick = from[i]; }
                    }
                }
                else
                {
                    Thing special = null;
                    try { if (BarProgress.MenuStandNear(this) && Rand.Chance(2f / 3f)) special = Special(from); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] chalked specials at the bar: " + e, 81223673); }
                    if (special != null) { pick = special; if (diner != null) { if (specialFor.Count > 40) specialFor.RemoveRange(0, 20); specialFor.Add(diner.thingIDNumber); } }
                    else pick = from.RandomElement();
                }
            }
            if (pick == null) return false;
            try
            {
                // YESTERDAY'S FISH
                CompDish old = pick.TryGetComp<CompDish>();
                if (old != null && old.fish != null && old.age >= StaleDays && diner != null && !BanquetOn && (Critic.Is(diner) || Diners.Purse(diner) == Diners.Magnate))
                {
                    Thing fresher = null;
                    float freshAge = old.age;
                    for (int i = 0; i < stock.Count; i++)
                    {
                        CompDish o = stock[i] == pick ? null : stock[i].TryGetComp<CompDish>();
                        if (o == null || o.fish != old.fish || o.age < 0f || o.age >= StaleDays) continue;
                        bool sameKind = stock[i].def == pick.def, bestSame = fresher != null && fresher.def == pick.def;
                        if (fresher == null || (sameKind && !bestSame) || (sameKind == bestSame && o.age < freshAge)) { fresher = stock[i]; freshAge = o.age; }
                    }
                    if (fresher != null)
                    {
                        pick = fresher;
                        heldBack++;
                        MoteMaker.ThrowText(DrawPos, Map, "The fresher plate for " + diner.LabelShort, new Color(0.8f, 0.95f, 1f), 3.5f);
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] yesterday's fish: " + e, 81223654); }
            CompDish cd = pick.TryGetComp<CompDish>();
            def = pick.def;
            quality = cd == null ? 2 : (int)cd.Quality;
            fish = cd == null ? null : cd.fish;
            lastName = cd == null ? null : cd.name;
            lastCook = cd == null ? null : cd.madeBy;
            lastGrade = cd == null ? FishGrade.Ordinary : cd.grade;
            lastLive = cd != null && cd.live;
            lastInked = cd != null && cd.inked;         // INK
            if (diner != null && HotDay && !BanquetOn && HotPlate(def)) { if (hotFor.Count > 40) hotFor.RemoveRange(0, 20); hotFor.Add(diner.thingIDNumber); }
            if (cd != null && cd.boat && diner != null) { if (boatFor.Count > 40) boatFor.RemoveRange(0, 20); boatFor.Add(diner.thingIDNumber); }
            value = pick.MarketValue;
            UseNote(pick);
            Thing one = pick.stackCount > 1 ? pick.SplitOff(1) : pick;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            return true;
        }

        public void Finished(Pawn diner, ThingDef def, int quality, float value, int waited, bool request, ThingDef fish)
        {
            Finished(diner, def, quality, value, waited, request, fish, null);
        }

        public void Finished(Pawn diner, ThingDef def, int quality, float value, int waited, bool request, ThingDef fish, string dishName)
        {
            if (def == null || diner == null) return;
            JobDriver_DineAtBar early = diner.jobs == null ? null : diner.jobs.curDriver as JobDriver_DineAtBar;
            if (early != null && early.breakfast)
            {
                try { FinishBreakfast(diner, def, value, waited); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the breakfast trade: " + e, 81223456); }
                return;
            }
            QualityCategory q = (QualityCategory)Mathf.Clamp(quality, 0, 6);
            CompProperties_Dish props = def.GetCompProperties<CompProperties_Dish>();
            bool signature = props != null && props.signature;
            try
            {
                Dishes.Ate(diner, null, q, signature, lastGrade);
                if (diner.needs != null && diner.needs.food != null)
                    diner.needs.food.CurLevel += def.GetStatValueAbstract(StatDefOf.Nutrition) * Dishes.NutritionFactor(q) * Dishes.MeatNutrition(lastGrade);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a diner eating: " + e, 81223371); }

            float stars = starsByQuality[(int)q];
            string why = "";
            JobDriver_DineAtBar setDriver = diner.jobs == null ? null : diner.jobs.curDriver as JobDriver_DineAtBar;
            if (setDriver != null && setDriver.flight)
            {
                why = ", a tasting flight of three, judged by the best";
                if (setDriver.flightFish != null) { stars += 1f; why = ", a tasting flight of three, all " + setDriver.flightFish.label + ", nose to tail"; }     // FLIGHT OF ONE FISH
                if (diner.needs != null && diner.needs.food != null) diner.needs.food.CurLevel += 2f * def.GetStatValueAbstract(StatDefOf.Nutrition);
            }
            bool tookSet = setDriver != null && setDriver.tookSet && setB != null;
            if (tookSet)
            {
                why = (SetOfSeason ? ", the set of the season with " : ", the set menu with ") + setB.label + ", judged by the worse plate";
                try
                {
                    if (diner.needs != null && diner.needs.food != null) diner.needs.food.CurLevel += setB.GetStatValueAbstract(StatDefOf.Nutrition);
                    Sold(setB, Diners.Any, true);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the set menu: " + e, 81223405); }
            }
            bool seated = BarProgress.SeatAt(Map, diner.Position);
            bool known = false;
            try { known = Knows(diner); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the host's memory: " + e, 81223402); }
            try
            {
                // TOAST TO THE REGULAR: known to the house, whoever is hosting
                if (!known && toasted != null && toasted.Contains(diner))
                {
                    known = true;
                    if (toastGreeted == null) toastGreeted = new List<Pawn>();
                    if (!toastGreeted.Contains(diner)) { toastGreeted.Add(diner); why += ", greeted by name, after the toast"; }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the toast to the regular: " + e, 81223740); }
            if (known) waited /= 2;
            try
            {
                // CORNER CUSHION
                JobDriver_DineAtBar cushioned = diner.jobs == null ? null : diner.jobs.curDriver as JobDriver_DineAtBar;
                if (cushioned != null && cushioned.corner && BarProgress.CushionNear(this)) waited /= 2;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the corner cushion: " + e, 81223722); }
            try
            {
                // THE APPRENTICE'S REGULARS
                if (KnownToBoth(diner))
                {
                    Pawn second = covering ? host : apprentice;
                    if (bothKnown == null) bothKnown = new List<Pawn>();
                    if (bothSecond != second) { bothSecond = second; bothKnown.Clear(); }
                    if (!bothKnown.Contains(diner))
                    {
                        bothKnown.Add(diner);
                        Messages.Message(diner.LabelShort + " is known to both behind the bar at " + Label + " now: whoever is on, their usual is ready, and they think the better of the house for it.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                    }
                    stars += 0.25f; why += ", known to both behind the bar";
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the apprentice's regulars: " + e, 81223718); }
            bool music = MusicNow;
            if (music) waited = waited * 3 / 4;
            bool hotSake = false;
            try { hotSake = pourSake && !BanquetOn && HotSake && Sake() != null; }      // HOT SAKE
            catch (Exception e) { Log.ErrorOnce("[Open Seas] hot sake: " + e, 81223623); }
            if (hotSake) waited = waited * 3 / 4;        // the wait is shorter with something to listen to
            ThingDef theirFish = BanquetOn ? null : PointedAt(diner);
            if (theirFish != null && fish == theirFish) { if (waited > 600) why += ", worth the wait"; }
            else if (waited > 1200 && Collected) { collectedUsed = true; why += ", after a long wait that " + (host != null ? host.LabelShort : "the host") + ", collected, carried off without a ripple"; }
            else if (waited > 1200 && Rattled)
            {
                // RATTLED
                rattledUsed = true;
                stars -= (seated ? 0.5f : 1f) + 0.5f;
                why += ", after a long wait made worse by " + (host != null ? host.LabelShort : "the host") + ", who " + (rattledWhy.NullOrEmpty() ? "had a bad day" : rattledWhy) + " today and was not themselves";
            }
            else if (waited > 1200) { stars -= seated ? 0.5f : 1f; why += ", after a long wait"; }
            else if (waited > 600 && !seated) { stars -= 0.5f; why += ", after a wait"; }
            if (BarProgress.LanternNear(this)) { stars += 0.5f; if (FestivalNow) { stars += 0.5f; why += ", under the festival lanterns"; } }
            int social = host != null && host.skills != null ? host.skills.GetSkill(SkillDefOf.Social).Level : 0;
            if (social >= 14) stars += 1f; else if (social >= 8) stars += 0.5f;
            if (TraitDegree(host, "Kind") != 0 && Rand.Chance(0.5f)) { stars += 0.5f; why += ", with a kind word from the host"; }
            if (TraitDegree(host, "Abrasive") != 0 && Rand.Chance(0.5f)) { stars -= 0.5f; why += ", though the host was sharp with them"; }
            if (diner != null && greeted.Remove(diner.thingIDNumber)) { stars += 0.5f; why += ", met at the door by the host"; }
            try
            {
                if (Worked(host) > SmileDays) { stars -= 0.5f; why += ", from a host tired of smiling"; }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the host's day off: " + e, 81223444); }
            try { stars += RoomStars(diner, ref why); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the room of the sushi bar: " + e, 81223744); }
            // STAND BY: the staff were in their places before they came in
            if (setDriver != null && setDriver.hostReady) { stars += 0.5f; why += ", with the host already waiting at the counter"; }
            if (setDriver != null && setDriver.staffReady > 0) { stars += 0.25f * Math.Min(2, setDriver.staffReady); why += setDriver.staffReady > 1 ? ", the whole staff ready and waiting" : ", someone ready to see to them"; }
            if (signature) stars += 0.5f;
            if (CatNear && Rand.Chance(0.25f)) { stars += 0.5f; why += ", with the bar's cat asleep by the door"; }
            else if (KittenNear && Rand.Chance(0.25f)) { stars += 0.25f; why += ", a kitten tumbling about under the stools"; }      // KITTENS ON THE MAP
            if (Shining) { shine--; stars += 0.5f; why += ", at a counter wiped down the night before"; }
            if (cleanNow && Rand.Chance(0.2f)) { stars += 0.5f; why += ", under a clean bill of health"; }
            // to their taste, or not
            int taste = Diners.Taste(diner), purse = Diners.Purse(diner);
            bool feast = BanquetOn;
            if (feast)
            {
                int k = banquetStyles.IndexOf(Diners.StyleOf(def));
                if (k >= 0 && k < banquetDone.Count && banquetDone[k] < banquetPer) { banquetDone[k]++; why += ", a course of the banquet"; }
                else { stars -= 0.5f; why += ", which was not a course the party had asked for"; }
            }
            else if (taste != Diners.Any && !request)
            {
                if (Diners.StyleOf(def) == taste) { stars += 0.5f; why += ", just what they wanted"; }
                else if (SignOfDay && BarProgress.IsFishOfDay(fish)) { stars += 0.5f; why += ", having come for the fish on the sign"; }
                else if (BarProgress.MenuStandNear(this)) { why += ", having read the menu and chosen from it (they had hoped for " + Diners.TasteLabel(taste) + ")"; }
                else { stars -= 0.5f; why += ", though they wanted " + Diners.TasteLabel(taste); }
            }
            bool ofDay = BarProgress.IsFishOfDay(fish);
            if (ofDay) { stars += 0.5f; why += ", made of the fish of the day"; }
            bool specimenPlate = false;
            try
            {
                Thing specimen = ofDay && !feast && specimenDay != GenDate.DaysPassed ? SpecimenOfDay() : null;
                if (specimen != null)
                {
                    CompFishGrade sc = specimen.TryGetComp<CompFishGrade>();
                    string words = sc == null ? "epic" : FishGrade.Words(sc.grade, sc.look);
                    specimenDay = GenDate.DaysPassed;
                    specimenPlate = true;
                    UseNote(specimen);
                    Thing oneFish = specimen.stackCount > 1 ? specimen.SplitOff(1) : specimen;
                    if (!oneFish.Destroyed) oneFish.Destroy(DestroyMode.Vanish);
                    reputation = Mathf.Min(100f, reputation + 1f);
                    nextDiners = Math.Min(nextDiners, Find.TickManager.TicksGame + 30000);
                    why += ", cut from the specimen of the day (" + words + "), which they were shown first and paid double for";
                    Messages.Message(diner.LabelShort + " had the specimen of the day at " + Label + ": " + fish.label + " (" + words + "). They paid double and will tell the town (reputation +1).", new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the specimen of the day: " + e, 81223636); }
            try { SoldOut(def, ofDay ? fish : null); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] selling out: " + e, 81223407); }
            ThingDef pointedAt = PointedAt(diner);
            try
            {
                string tookIt = feast ? null : WhoGotIt(diner, fish, pointedAt);
                if (tookIt != null) why += ", the " + pointedAt.label + " they pointed at having gone to " + tookIt + " first";
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] who got the fish: " + e, 81223650); }
            if (pointedAt != null && fish == pointedAt && !feast) { stars += 1f; why += ", cut from the very fish they pointed at"; }
            else if (pointedAt != null && !feast)
            {
                Thing sorry = host != null && Side(SideSorry) ? Sake() : null;
                if (sorry != null)
                {
                    UseNote(sorry);
                    Thing poured = sorry.stackCount > 1 ? sorry.SplitOff(1) : sorry;
                    if (!poured.Destroyed) poured.Destroy(DestroyMode.Vanish);
                    SideUse(SideSorry);
                    why += ", not the " + pointedAt.label + " they pointed at, though " + host.LabelShort + " poured them a drink on the house for it";
                }
                else { stars -= 0.5f; why += ", and not the " + pointedAt.label + " they pointed at"; }
            }
            int inSeason = BarProgress.SeasonStyle(Map);
            if (inSeason != Diners.Any && Diners.StyleOf(def) == inSeason) { stars += 0.5f; why += ", in season"; }
            Sold(def, taste, feast || taste == Diners.Any || request || Diners.StyleOf(def) == taste);
            bool regular = Regulars.Is(diner);
            bool seasonTreat = false;               // SEASON'S CHANGE
            if (tookSet && regular && !BanquetOn && !seasonTreated && seasonDay == GenDate.DaysPassed && SetOfSeason)
            {
                seasonTreat = true; seasonTreated = true;
                reputation = Mathf.Min(100f, reputation + 1.5f);
                why += ", on the house for the first day of the season";
                try { if (diner.Faction != null && diner.Faction != Faction.OfPlayer) diner.Faction.TryAffectGoodwillWith(Faction.OfPlayer, 3, false, false); } catch (Exception) { }
                Messages.Message(diner.LabelShort + ", a regular, had the first set of the season at " + Label + " on the house. It will be talked of (reputation +1.5).", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            if (regular) { stars += 0.5f; why += ", greeted by name"; }
            if (!regular && !feast && !request && TalkDish != null)
            {
                if (def == talkDef) { stars += 0.5f; why += ", the dish they had heard about in town and came for"; }
                else { stars -= 0.5f; why += ", though they had come for the " + talkDef.label + " they heard about in town"; }
                talkDef = null;
            }
            bool theUsual = regular && !feast && Regulars.Usual(diner) == def;
            if (theUsual) { stars += 0.5f; why += known ? ", and given their usual before they asked" : ", and given their usual"; }
            bool coupleDay = false;
            try
            {
                Pawn half = Regulars.OtherHalf(diner);
                if (half != null)
                {
                    if (half.Spawned && half.Map == Map) { stars += 0.5f; why += ", here with their other half"; }
                    // THE FIRST CHILD
                    BarWorld kw = BarWorld.Get;
                    if (kw != null && diner == kw.coupleA && half.Spawned && half.Map == Map && kw.coupleWed >= 0 && GenDate.DaysPassed - kw.coupleWed >= ChildYears)
                    {
                        childBill = value * 0.5f;
                        Thing treat = InReach(SweetName);
                        if (treat != null)
                        {
                            UseNote(treat);
                            Thing oneTreat = treat.stackCount > 1 ? treat.SplitOff(1) : treat;
                            if (!oneTreat.Destroyed) oneTreat.Destroy(DestroyMode.Vanish);
                            stars += 0.5f; why += ", their child having a half portion and a sweet, and approving of the sweet";
                        }
                        else { stars -= 0.25f; why += ", their child having a half portion and finding nothing sweet to follow it"; }
                        if (!kw.coupleChildMet)
                        {
                            kw.coupleChildMet = true;
                            Find.LetterStack.ReceiveLetter("The couple's child", diner.LabelShort + " and " + half.LabelShort + ", who were married at " + Label + ", have brought their child to the bar for the first time. From now on, when the two of them come together the child comes too: it eats a half portion (paid for), is not served drink, and judges nothing but the sweets. Keep matcha sweets in reach.", LetterDefOf.PositiveEvent, new LookTargets(this));
                        }
                    }
                    int mySeat = seats.IndexOf(diner), theirSeat = seats.IndexOf(half);       // SEATS FOR TWO
                    if (mySeat >= 0 && theirSeat >= 0 && Mathf.Abs(mySeat - theirSeat) == 1) { stars += 0.25f; why += ", side by side"; }
                    BarWorld cw = BarWorld.Get;
                    coupleDay = cw != null && GenLocalDate.DayOfYear(Map) == cw.coupleDay && GenDate.DaysPassed != cw.coupleWed;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the couple's plate: " + e, 81223538); }
            // BIRTHDAY CANDLE: everybody else at the bar that day is the better for it
            if (candleDay == GenDate.DaysPassed && !feast)
            {
                BarWorld cw = BarWorld.Get;
                if (cw == null || cw.birthday != diner) { stars += 0.25f; why += ", with a birthday candle lit at the counter"; }
            }
            bool birthdayGuest = false;
            try
            {
                BarWorld bw = BarWorld.Get;
                if (bw != null && bw.birthday == diner)
                {
                    birthdayGuest = true;
                    stars += 0.5f; why += ", on their birthday";
                    bw.birthdaysKept++;
                    if (bw.giftOwed == null) bw.giftOwed = new List<Pawn>();
                    if (theUsual && !bw.giftOwed.Contains(diner)) bw.giftOwed.Add(diner);
                    if (theUsual) Regulars.Befriend(this, diner);
                    bw.birthday = null; bw.birthdayBar = null;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a regular's birthday plate: " + e, 81223411); }
            try { if (!birthdayGuest) BirthdayGift(diner); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a birthday gift: " + e, 81223471); }
            try
            {
                int cakeToday = GenDate.DaysPassed;
                if (cakeSlices <= 0 && (birthdayGuest || (WeddingNow && cakeDay != cakeToday)))
                {
                    Thing cake = InReach(CakeName);
                    if (cake != null)
                    {
                        UseNote(cake);
                        Thing cut = cake.stackCount > 1 ? cake.SplitOff(1) : cake;
                        if (!cut.Destroyed) cut.Destroy(DestroyMode.Vanish);
                        cakeSlices = 4;
                        if (WeddingNow) cakeDay = cakeToday;
                        Messages.Message("The cake is cut at " + Label + (birthdayGuest ? " for " + diner.LabelShort + "'s birthday" : " for the wedding") + ": four slices, one each for the next four served.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
                if (cakeSlices > 0) { cakeSlices--; stars += 1f; why += ", and a slice of the cake"; }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cake: " + e, 81223535); }
            try { Served(diner); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the host's memory: " + e, 81223403); }
            // what goes beside it: wasabi and soy with raw fish, and the garnish of each other style
            float sides = 0f;
            bool twoYearSet = false;                // TWO-YEAR SET
            {
                string sideWords;
                Thing set = Side(Diners.StyleOf(def), out sideWords);
                if (setCondiments && Diners.StyleOf(def) == Diners.Raw && diner != null && Diners.Purse(diner) >= Diners.Wealthy)
                {
                    Thing fine = InReach(TwoYearSetName);          // TWO-YEAR SET
                    if (fine != null) { set = fine; sideWords = "with wasabi and the two-year soy"; twoYearSet = true; }
                }
                if (set != null)
                {
                    sides = set.MarketValue * 2f;
                    bool pickedToday = Picked.Fresh(set);          // PICKED THIS MORNING (Picked.cs)
                    bool limp = Picked.Wilted(set);                // WILTED (Picked.cs)
                    try { GarnishCount(pickedToday); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the kitchen garden tally: " + e, 81223680); }
                    UseNote(set);
                    Thing used = set.stackCount > 1 ? set.SplitOff(1) : set;
                    if (!used.Destroyed) used.Destroy(DestroyMode.Vanish);
                    stars += twoYearSet ? 1.5f : used.def.defName == Building_SoyCask.AgedSetName ? 1f : used.def.defName == MatchaName ? 0.75f : pickedToday ? 1f : limp ? 0.25f : 0.5f;
                    why += ", " + sideWords + (pickedToday ? ", picked this morning" : limp ? ", gone limp" : "");
                }
                else if (setCondiments)
                {
                    Thing crock = InReach("OS_Pickles");
                    if (crock != null)
                    {
                        bool thinPurse = diner != null && Diners.Purse(diner) == Diners.Pauper;      // PICKLES ON THE SIDE
                        sides = thinPurse ? 0f : crock.MarketValue * 2f;
                        UseNote(crock);
                        Thing dishOf = crock.stackCount > 1 ? crock.SplitOff(1) : crock;
                        if (!dishOf.Destroyed) dishOf.Destroy(DestroyMode.Vanish);
                        stars += thinPurse ? 0.5f : 0.25f;
                        why += ", with a dish of pickles" + (thinPurse ? ", and the pickles were garnish enough" : "");
                        if (thinPurse) pauperPickles++;
                    }
                }
            }
            // a drink with it
            float drink = 0f;
            bool drank = false;
            bool paired = false;                    // PAIRING
            Thing pot = Tea();
            bool ownBottle = false;
            try { ownBottle = regular && !feast && pourSake && Regulars.HasBottle(diner); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a kept bottle: " + e, 81223412); }
            bool hadCeremony = setDriver != null && setDriver.ceremony;
            bool misoWarm = false;
            if (setDriver != null && setDriver.soup && setDriver.miso)
            {
                stars += setDriver.misoAged ? 1.5f : 1f;       // MISO CROCK
                misoWarm = Map != null && Map.mapTemperature.OutdoorTemp < 5f;
                string soupWord = setDriver.misoAged ? "aged miso soup" : "miso soup";
                why += misoWarm ? ", after a bowl of " + soupWord + ", which was welcome in this cold" : ", after a bowl of " + soupWord;
            }
            else if (setDriver != null && setDriver.soup) { stars += 0.5f; why += ", after a cup of clear stock"; }
            if (setDriver != null && !setDriver.roundFrom.NullOrEmpty()) { stars += 0.5f; why += ", after a cup poured by " + setDriver.roundFrom; }
            if (hadCeremony)
            {
                bool jadeSet = false;
                int setQuality = -1; string setTitle = null;
                try
                {
                    // QUALITY ON THE TEA SET
                    Thing teaSet = InReach(TeaSetName);
                    setQuality = SetQuality(teaSet);
                    if (setQuality >= (int)QualityCategory.Legendary)
                    {
                        setTitle = SetTitle(teaSet);
                        BarWorld sw = BarWorld.Get;
                        if (sw != null)
                        {
                            if (sw.namedSets == null) sw.namedSets = new List<string>();
                            bool setKnown = false;
                            for (int si = 0; si < sw.namedSets.Count; si++) if (sw.namedSets[si].StartsWith(setTitle + ",")) setKnown = true;
                            if (!setKnown)
                            {
                                sw.namedSets.Add(setTitle + ", a legendary jade tea set, first poured from at " + Label + (host != null ? " by " + host.LabelShort : ""));
                                Messages.Message("The legendary jade tea set at " + Label + " has a name now: " + setTitle + ". It is written on the fame scroll.", new LookTargets(teaSet), MessageTypeDefOf.PositiveEvent, false);
                            }
                        }
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] quality on the tea set: " + e, 81223617); }
                if (setQuality >= (int)QualityCategory.Excellent) stars += 0.5f;
                try { jadeSet = InReach(TeaSetName) != null; }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the tea set: " + e, 81223485); }
                bool whisked = setDriver.matcha;
                stars += (jadeSet ? 1.5f : 1f) + (whisked ? 0.5f : 0f);
                why += ", after " + (host != null ? host.LabelShort : "the host") + (whisked ? " had whisked matcha for them" : " had made tea for them") + (setTitle != null ? " in " + setTitle : jadeSet ? (setQuality >= (int)QualityCategory.Excellent ? " in a jade set of rare workmanship" : " in the jade set") : "");
                if (jadeSet && host != null && host.skills != null) host.skills.Learn(SkillDefOf.Artistic, 300f);
                if (Rand.Chance(1f / 3f))
                {
                    try
                    {
                        ThingDef d2, f2; int q2; float v2; bool r2;
                        string keepName = lastName;
                        if (Serve(diner, out d2, out q2, out v2, out r2, out f2))
                        {
                            value += v2;
                            Sold(d2, Diners.Any, true);
                            why += ", and stayed for a second dish, the " + d2.label;
                            if (diner.needs != null && diner.needs.food != null) diner.needs.food.CurLevel += d2.GetStatValueAbstract(StatDefOf.Nutrition);
                        }
                        lastName = keepName; lastSet = false;
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a second dish after tea: " + e, 81223420); }
                }
            }
            bool tea = pot != null && !ownBottle && !hadCeremony && (purse == Diners.Pauper || (Sake() == null && BarDrinks.Pick(this, diner, Diners.StyleOf(def), purse) == null) || Rand.Chance(0.5f));
            if (ownBottle)
            {
                ThingDef sakeDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Sake");
                drank = true;
                drink = (sakeDef == null ? 10f : sakeDef.BaseMarketValue) * 2f;
                why += ", with sake from their own bottle behind the bar";
                bool round = false;
                try
                {
                    if (purse >= Diners.Wealthy && Rand.Chance(0.25f))
                    {
                        int poured = 0;
                        for (int si = 0; si < seats.Count; si++)
                        {
                            Pawn other = seats[si];
                            if (other == null || other == diner || other.jobs == null) continue;
                            JobDriver_DineAtBar od = other.jobs.curDriver as JobDriver_DineAtBar;
                            if (od == null || !od.roundFrom.NullOrEmpty()) continue;
                            od.roundFrom = diner.LabelShort;
                            poured++;
                        }
                        if (poured > 0)
                        {
                            round = true;
                            roundsPoured++;
                            Regulars.KeepBottle(diner, false);
                            why += ", and poured a round for the bar from it (the bottle is finished)";
                            try { if (Toast(diner)) why += ", the host raising a cup with them"; }
                            catch (Exception e) { Log.ErrorOnce("[Open Seas] the toast: " + e, 81223598); }
                            Sound("OS_Bar_Bell");
                            Messages.Message(diner.LabelShort + " has stood " + Label + " a round from their own bottle: " + poured + (poured == 1 ? " diner has" : " diners have") + " a cup in hand and will think the better of the evening. The bottle is finished.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                        }
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a round for the bar: " + e, 81223475); }
                if (!round && Regulars.PourFromBottle(diner)) why += " (the last of it)";      // NAME TAGS ON THE BOTTLES: eight pours a bottle
            }
            else if (tea)
            {
                drink = pot.MarketValue * 2f;
                stars += BarDrinks.QualityStars(pot);          // DRINKS HAVE QUALITY
                Poured(BarDrinks.Tea);
                UseNote(pot);
                Thing cup = pot.stackCount > 1 ? pot.SplitOff(1) : pot;
                if (!cup.Destroyed) cup.Destroy(DestroyMode.Vanish);
                bool iced = false;
                try
                {
                    Thing ice = BarProgress.SeasonIndex(Map) == 1 && Side(SideIcedTea) ? InReach(IceCutting.BlockName) : null;
                    if (ice != null)
                    {
                        iced = true;
                        icedTeas++;
                        SideUse(SideIcedTea);
                        drank = true;                    // they tip as for sake
                        if (Rand.Chance(0.25f))
                        {
                            UseNote(ice);
                            Thing melted = ice.stackCount > 1 ? ice.SplitOff(1) : ice;
                            if (!melted.Destroyed) melted.Destroy(DestroyMode.Vanish);
                        }
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] iced tea: " + e, 81223487); }
                why += iced ? ", with tea poured over ice" : ", with a pot of tea";
            }
            else if (purse != Diners.Pauper || Rand.Chance(0.4f))
            {
                // THE BAR POURS EVERYTHING (Integration.cs): the drink this diner would like best of what is in reach
                int dishStyle = Diners.StyleOf(def);
                Thing bottle = null;
                try { bottle = BarDrinks.Pick(this, diner, dishStyle, purse); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] picking a drink: " + e, 81223801); }
                if (bottle == null) bottle = Sake();
                bool isSake = bottle != null && bottle.def.defName == "OS_Sake";
                if (bottle != null && !isSake)
                {
                    int kind = BarDrinks.Kind(bottle.def);
                    drank = true;
                    drink = bottle.MarketValue * 2f;
                    float qStars = BarDrinks.QualityStars(bottle);
                    ThingDef drinkDef = bottle.def;
                    UseNote(bottle);
                    Thing one = bottle.stackCount > 1 ? bottle.SplitOff(1) : bottle;
                    if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
                    why += ", " + BarDrinks.Said(one);
                    stars += qStars;
                    if (qStars >= 0.85f) why += ", a pour to remember";
                    else if (qStars < 0f) why += ", which was not good";
                    if (BarDrinks.Pairs(dishStyle, kind)) { stars += 0.25f; why += ", which suited the plate"; }
                    if (BarDrinks.Taste(diner, kind) >= 1f) { stars += 0.25f; why += " (their favourite)"; }
                    Poured(kind);
                    try { BarDrinks.Enjoy(diner, drinkDef); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] enjoying a drink: " + e, 81223802); }
                    if (BarDrinks.Alcoholic(kind) && Rand.Chance(LateShiftNow ? 0.25f : 1f / 12f)) { stars -= 0.5f; why += " (and made a scene)"; }
                    bottle = null;
                }
                if (bottle != null)
                {
                    drank = true;
                    drink = bottle.MarketValue * 2f;
                    float sakeStars = BarDrinks.QualityStars(bottle);
                    UseNote(bottle);
                    Thing one = bottle.stackCount > 1 ? bottle.SplitOff(1) : bottle;
                    if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
                    Poured(BarDrinks.Sake);
                    stars += sakeStars;                 // DRINKS HAVE QUALITY: a cask-aged sake is a better pour
                    if (sakeStars >= 0.85f) why += ", the sake long in the cask";
                    if (BarDrinks.Pairs(dishStyle, BarDrinks.Sake) && !(setDriver != null && setDriver.flight)) stars += 0.25f;
                    paired = setDriver != null && setDriver.flight && !feast;
                    if (paired)
                    {
                        pairings++;
                        why += ", each plate with its own small cup of sake";
                        if (Critic.Is(diner)) { stars += 0.5f; reputation = Mathf.Min(100f, reputation + 1f); why += " (the critic writes of the pairing)"; }
                    }
                    else if (hotSake) why += ", with sake warmed at the fire";
                    else
                    {
                        bool overIce = false;
                        try { overIce = SakeOverIce(); }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] ice for the drinks: " + e, 81223659); }
                        if (overIce) { stars += 0.25f; why += ", with sake over ice on a hot day"; }
                        else why += ", with sake";
                    }
                    if (paired) { }
                    else if (!hotSake && Rand.Chance(LateShiftNow ? 0.25f : 1f / 12f)) { stars -= 0.5f; why += " (and made a scene)"; }
                    else if (regular && !feast && Rand.Chance(1f / 3f))
                    {
                        // a second bottle, bought whole and left behind the bar with their name on it
                        Thing second = Sake();
                        if (second != null)
                        {
                            drink += second.MarketValue * 2f;
                            UseNote(second);
                            Thing kept = second.stackCount > 1 ? second.SplitOff(1) : second;
                            if (!kept.Destroyed) kept.Destroy(DestroyMode.Vanish);
                            Regulars.KeepBottle(diner, true);
                            why += ", and bought a bottle to keep behind the bar";
                            Messages.Message(diner.LabelShort + " has bought a bottle of sake to keep behind " + Label + " with their name on it. Their sake comes from it now, and they will be back sooner.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                        }
                    }
                }
            }
            // what the menu asks
            bool happy = HappyNow;
            float charged = PriceNow;
            float dear = purse == Diners.Magnate ? 0f : MarkupStars(charged, purse == Diners.Pauper);
            if (dear < 0f) why += ", and dear at the price";
            else if (dear > 0f) why += happy ? ", and a bargain at happy hour" : ", and a bargain";
            stars += dear;
            try
            {
                if (BarProgress.TankNear(this))
                {
                    if (TankStarved) { stars -= 0.5f; why += ", by a tank of listless fish nobody has fed"; }
                    else if (TankFed && showSaw.Contains(diner.thingIDNumber)) { stars += 0.5f; why += ", having watched the tank fed"; }
                    else if (TankFed && Rand.Chance(0.5f)) { stars += 0.5f; why += ", with the fish in the tank up and feeding"; }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the fed tank in a review: " + e, 81223509); }
            try
            {
                if (!feast && (purse >= Diners.Wealthy || Critic.Is(diner)))
                {
                    Thing amber = Side(SideAmber) ? InReach("OS_Ambergris") : null;
                    if (amber != null)
                    {
                        SideUse(SideAmber);
                        UseNote(amber);
                        Thing shaving = amber.stackCount > 1 ? amber.SplitOff(1) : amber;
                        if (!shaving.Destroyed) shaving.Destroy(DestroyMode.Vanish);
                        stars += 1f; why += ", finished with a shaving of ambergris";
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] ambergris at the bar: " + e, 81223512); }
            try
            {
                // THE IRON AT THE BAR
                Thing iron = BarProgress.OldIronNear(this);
                if (iron != null)
                {
                    bool whale = def.defName == "OS_Dish_Signature_Whale" || (fish != null && fish.defName == "OS_Sashimi_Whale");
                    if (whale) { stars += 0.5f; why += ", the whale's own flesh eaten under the iron that was in it"; }
                    if (ironDay != GenDate.DaysPassed && HostAvailable)
                    {
                        ironDay = GenDate.DaysPassed;
                        stars += 0.5f;
                        CompOldIron eng = iron.TryGetComp<CompOldIron>();
                        why += ", told the story of the old iron by the host" + (eng != null ? " (it came " + eng.seen + (eng.seen == 1 ? " time" : " times") + " and was driven off " + eng.driven + " before it was killed)" : "");
                        if (host != null && host.Spawned) MoteMaker.ThrowText(host.DrawPos, Map, "The story of the iron", new Color(0.8f, 0.85f, 0.9f), 4f);
                        // THE COUNTED CIRCLE TOLD (Leviathan.cs)
                        if (eng != null && !eng.countedBy.NullOrEmpty())
                        {
                            why += ", and of its kin that circle offshore, as " + eng.countedBy + " counted";
                            if (diner.Faction != null && diner.Faction != Faction.OfPlayer && AmbergrisOffers.Tell(Map, diner.Faction))
                                Messages.Message(diner.LabelShort + " has heard at " + Label + " of the whales that circle off the iron's shore, and will carry it home: traders of " + diner.Faction.Name + " will ask after the ambergris sooner, and pay a little more.", new LookTargets(iron), MessageTypeDefOf.PositiveEvent, false);
                        }
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the iron at the bar: " + e, 81223576); }
            JobDriver_DineAtBar dining = diner == null || diner.jobs == null ? null : diner.jobs.curDriver as JobDriver_DineAtBar;
            try
            {
                if (rusher != null && dining != null && !dining.cookName.NullOrEmpty() && Find.TickManager.TicksGame - rushedAt < 7500 && dining.cookName == rusher.LabelShort)
                {
                    if (rusher.skills != null && rusher.skills.GetSkill(SkillDefOf.Cooking).Level >= 8)
                    {
                        stars += 0.5f; why += ", made by " + rusher.LabelShort + "'s own hand while they waited";
                    }
                    rusher = null;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] cooked in front of you: " + e, 81223516); }
            try
            {
                if (!feast && (Critic.Is(diner) || purse == Diners.Magnate))
                {
                    Thing vintage = Side(SideSoy) && !twoYearSet ? InReach(Building_SoyCask.VintageName) : null;
                    if (vintage != null)
                    {
                        SideUse(SideSoy);
                        CompHouseLabel caskLabel = vintage.TryGetComp<CompHouseLabel>();          // CASK LABEL
                        string fromCask = caskLabel == null || caskLabel.cask.NullOrEmpty() ? "" : ", from the cask " + caskLabel.cask;
                        UseNote(vintage);
                        Thing bottle = vintage.stackCount > 1 ? vintage.SplitOff(1) : vintage;
                        if (!bottle.Destroyed) bottle.Destroy(DestroyMode.Vanish);
                        stars += 1.5f; why += ", and could speak of nothing but the two-year soy" + fromCask;
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] two-year soy at the bar: " + e, 81223523); }
            bool pickledPauper = !feast && purse == Diners.Pauper && def != null && def.defName == PickledName;
            if (pickledPauper) { stars += 0.5f; why += ", the pickled fish they came for"; }
            try
            {
                // TEACHER'S KNIFE
                Thing handed = InReach(CompTeachersKnife.KnifeName);
                CompTeachersKnife handedComp = handed == null ? null : handed.TryGetComp<CompTeachersKnife>();
                if (handedComp != null && !feast) { stars += 0.25f; why += ", cut with the knife " + handedComp.Whose + " handed on"; }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] cutting with the teacher's knife: " + e, 81223691); }
            if (lineageLeft > 0 && !feast) { lineageLeft--; stars += 0.25f; string line = LineageLine() ?? "Of the house."; why += ", at a new bar o" + line.Substring(1).TrimEnd('.'); }
            try
            {
                // CAKE STAND
                if (!WeddingNow && cakeShownDay == GenLocalDate.DayOfYear(Map) && cakeDay != GenDate.DaysPassed && CakeShown) { stars += 0.25f; why += ", with the wedding cake on its stand to look at"; }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cake on its stand: " + e, 81223702); }
            try
            {
                if (DirtSeen() >= 6)            // THE SCREEN'S ROOM
                {
                    if (ScreenNear())
                    {
                        if (screenHidDay != GenDate.DaysPassed) { screenHidDay = GenDate.DaysPassed; screenHid = 0; }
                        screenHid++;
                    }
                    else { stars -= 0.5f; why += ", the floor in sight of the counter being dirty"; }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the screen's room: " + e, 81223697); }
            try
            {
                // THE HOST'S VERDICT
                if (!verdictUsed && verdictDish != null && def == verdictDish && verdictDay == GenDate.DaysPassed && !feast && HostAtPost)
                {
                    verdictUsed = true;
                    stars += 0.5f; why += ", the host having eaten one that morning and said what it was like";
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the host's verdict: " + e, 81223717); }
            try
            {
                // STANDBY STOOL
                JobDriver_DineAtBar stoolDining = stoolDay == GenDate.DaysPassed && diner.jobs != null ? diner.jobs.curDriver as JobDriver_DineAtBar : null;
                if (stoolDining != null && stoolDining.booked) { stars -= 0.5f; why += ", on a folding stool, their seat having been given away"; }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the standby stool at the plate: " + e, 81223712); }
            if (setDriver != null && setDriver.inked && !feast)
            {
                // INK (Ink.cs): a black plate; the reviewers love it or hate it
                if (Critic.Is(diner) || Reviewers.Is(diner))
                {
                    if (Ink.Loves(diner)) { stars += 1f; why += ", and the ink-black plate delighted them"; }
                    else { stars -= 1f; why += ", and the ink-black plate appalled them"; }
                }
                else { stars += 0.25f; why += ", the plate black with squid ink"; }
            }
            try { if (regular && !feast && BarProgress.Frames(this) >= 3) { stars += 0.5f; why += ", under the bar's history on the wall"; } }      // WALL OF FIRSTS
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the wall of firsts, the review: " + e, 81223829); }
            if (snapDay == GenDate.DaysPassed && !feast && Rand.Chance(1f / 3f)) why += snapStopped ? ", laughing about the shamisen string that snapped and ended the music" : ", laughing about the snapped string and the musician who restrung it with a rag";      // A STRING BREAKS
            try { GrownCat(diner, ref stars, ref why); }      // THE KITTEN GROWS UP
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the kitten grows up: " + e, 81223824); }
            try { if (GiftLying() != null) { stars -= 0.5f; why += ", a dead rat on the floor by the counter"; } }      // A PRESENT FROM THE CAT
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a present from the cat, the review: " + e, 81223822); }
            try { if (!feast && ChoirOn && Rand.Chance(0.5f)) { stars += 0.25f; why += ", the glowing fish in the tank humming in the dark"; } }      // EEL CHOIR
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the eel choir, the review: " + e, 81223814); }
            if (FishGlowing && !feast)
            {
                // THE FISH THAT ORDERS
                if (glowCannibal) { stars -= 0.5f; why += ", unsettled by the legendary " + glowFish + " in the tank, glowing a sick green after eating its own kind"; }
                else { stars += 0.25f; why += ", the legendary " + glowFish + " in the tank glowing"; }
            }
            try { RingReturned(diner, regular, ref stars, ref why); }          // SWALLOWED WHOLE, AT THE BAR
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ring given back: " + e, 81223807); }
            try
            {
                // THE COOK'S FOLLOWING
                string followed = feast ? null : FollowedToday();
                if (followed != null) why += ", glad to hear " + followed + " was in the kitchen";
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cook's following, the review: " + e, 81223743); }
            try
            {
                // COURSE PACING
                List<int> at = setDriver == null ? null : setDriver.courseAt;
                if (!feast && at != null && at.Count >= 3)
                {
                    if (BarProgress.BarClockNear(this)) { stars += 0.5f; pacedPlates++; why += ", the courses paced by the clock"; }
                    else
                    {
                        var c = new List<int>(at);
                        c.Sort();
                        bool rushed = false;
                        for (int i = 0; i + 2 < c.Count; i++) if (c[i + 2] - c[i] < PaceTicks) rushed = true;
                        if (rushed) { stars -= 0.5f; rushedPlates++; why += ", the courses rushed one on another"; }
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] course pacing: " + e, 81223737); }
            if (feast && chairSlight && !patronName.NullOrEmpty()) { stars -= 0.5f; why += ", the patron's seat having been taken away"; }       // EMPTY CHAIR
            if (feast && diner != null && diner == patronPawn) { stars += 1f; why += ", being " + patronName + ", the patron, served first and in their own seat"; }       // THE PATRON SITS
            else if (feast && !patronName.NullOrEmpty() && BarProgress.PatronSeatNear(this) != null) { stars += 0.5f; why += ", with the patron in their own seat"; }
            if (HerbsFresh)
            {
                // NAMED HERBS
                int herbStyle = Diners.StyleOf(def);
                bool herbFits = diner != null && herbStyle != Diners.Any && Diners.Taste(diner) == herbStyle;
                stars += herbFits ? 0.5f : 0.25f;
                why += ", with a sprig of " + HerbName(herbStyle) + " from the shelf" + (herbFits ? ", the right herb for it" : "");
            }
            bool shaved = false;
            try
            {
                if (!feast && Side(SideShaved) && (Map.mapTemperature.OutdoorTemp > 25f || (setDriver != null && setDriver.menu)))      // THE TASTING MENU: whatever the weather
                {
                    Thing berries = InReach("RawBerries");
                    Thing ice = shaveLeft > 0 ? null : InReach(IceCutting.BlockName);
                    if (berries != null && berries.stackCount >= 2 && (shaveLeft > 0 || ice != null))
                    {
                        if (shaveLeft <= 0)
                        {
                            UseNote(ice);
                            Thing block = ice.stackCount > 1 ? ice.SplitOff(1) : ice;
                            if (!block.Destroyed) block.Destroy(DestroyMode.Vanish);
                            shaveLeft = 10;
                        }
                        shaveLeft--;
                        Thing two = berries.stackCount > 2 ? berries.SplitOff(2) : berries;
                        if (!two.Destroyed) two.Destroy(DestroyMode.Vanish);
                        shaved = true;
                        SideUse(SideShaved);
                        stars += 0.5f; why += ", and shaved ice with berries after, on a hot day";
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] shaved ice: " + e, 81223515); }
            if (diner != null && hotFor.Remove(diner.thingIDNumber) && !feast && !request) { stars -= 0.5f; why += ", a hot plate on a day too hot for one"; }
            if (regular && !feast && ReopenNow) { stars += 0.25f; why += ", come to see the new room, " + oldPlaceLines[Mathf.Abs(diner.thingIDNumber) % oldPlaceLines.Length]; }
            if (diner != null && ticketLooked.Remove(diner.thingIDNumber) && !feast) { stars += 0.25f; why += ", having looked round the place with a number in hand"; }
            if (diner != null && specialFor.Remove(diner.thingIDNumber) && !feast) why += ", the special chalked on the menu stand";
            if (WornNow) { wornDay = -1; why += ", slowly, from a host worn out by yesterday's rushing"; }
            if (dining != null && dining.sawShow && !feast) why += ", having watched it made at the counter";
            if (covering && host != null) why += ", served by " + host.LabelShort + (JourneymanOn ? "" : ", the apprentice,") + " standing in";
            if (!feast && JourneymanOn && SecondWanted) { stars += 0.25f; why += ", with two hosts behind the bar"; }
            if (diner != null && diner == lastCourier)
            {
                // COURIER'S WORD
                lastCourier = null;
                if (stars >= 4f) { CourierSays(diner, 1); why += ", and will tell the buyer how the courier was fed"; }
            }
            try { SoldFish(fish); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] yesterday's sales: " + e, 81223663); }
            if (diner != null && boatFor.Remove(diner.thingIDNumber) && !feast) { stars += 0.25f; why += ", the fish straight off the boat"; }
            if (dining != null && dining.liveCut && fish != null)
            {
                why += ", cut from live " + fish.label;
                try
                {
                    if (Rand.Chance(0.3f) && diner.Spawned)
                        MoteMaker.ThrowText(diner.DrawPos, diner.Map, Rand.Bool ? "It was swimming a minute ago." : "You can taste the tank was full.", 4f);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] live fish on the plate: " + e, 81223513); }
            }
            int cutFrom = dining == null ? FishGrade.Ordinary : dining.specimen;
            if (cutFrom == FishGrade.Legendary) { stars += 1f; why += ", cut from a legendary fish"; }
            else if (cutFrom == FishGrade.Prize) { stars += 0.5f; why += ", cut from an epic fish"; }
            else if (cutFrom == FishGrade.Rare) { stars += 0.25f; why += ", cut from a rare fish"; }
            else if (cutFrom == FishGrade.Trash) { stars -= 0.5f; why += ", of fish that had seen better days"; }
            try { if (BarProgress.ScrollNear(this)) { stars += 0.5f; why += ", in sight of the scroll of names"; } }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the scroll by the bar: " + e, 81223467); }
            try { if (Reviewers.Is(diner)) stars += Reviewers.Judge(this, diner, def, q, cutFrom, waited, setDriver, ref why); }        // REVIEWERS
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a reviewer's judgement: " + e, 81223750); }
            stars = Mathf.Clamp(Mathf.Round(stars * 2f) / 2f, 1f, 5f);
            bool rival = Rival.Is(diner);
            if (rival) { stars = 1f; why = ", and complained from the first bite to the last"; }
            if (rival && !feast) { try { Pocket(diner); } catch (Exception e) { Log.ErrorOnce("[Open Seas] stolen luck: " + e, 81223830); } }      // STOLEN LUCK
            if (feast) { banquetStars += stars; banquetPlates++; }
            if (FestivalNow) { int fcount = FestivalDish(def) ? 2 : 1; festivalStars += stars * fcount; festivalPlates += fcount; }
            try
            {
                Building_SushiBar wed = feast ? null : WeddingAt();
                if (wed != null)
                {
                    wed.weddingServed++; wed.weddingStars += stars;
                    if (q == QualityCategory.Legendary && !wed.weddingCake) { wed.weddingCake = true; why += ", the centrepiece of the wedding"; Messages.Message("The wedding's centrepiece has been served: a legendary " + def.label + ".", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false); }
                    else why += ", at the wedding";
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a plate at the wedding: " + e, 81223443); }

            float price = value * (1.1f + 0.9f * reputation / 100f);
            if (childBill > 0f) { price += childBill * (1.1f + 0.9f * reputation / 100f); childBill = 0f; }      // THE FIRST CHILD
            try { PatronPostPlate(fish, diner, purse, feast, ref price); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the patron's letters at the plate: " + e, 81223699); }
            try
            {
                // ANNIVERSARY PLATE
                int annivYearNow = GenLocalDate.Year(Map);
                if (AnniversaryOn && AnnivDish != null && def == AnnivDish && annivPlateYear != annivYearNow && quality >= (int)QualityCategory.Masterwork)
                {
                    annivPlateYear = annivYearNow;
                    int yearsOn = annivYearNow - firstYear;
                    string written = (dishName.NullOrEmpty() ? def.label : dishName) + ", the house's first, " + yearsOn + (yearsOn == 1 ? " year on" : " years on");
                    BarWorld annivWorld = BarWorld.Get;
                    if (annivWorld != null && annivWorld.Fame(written)) annivWorld.FameNote(written, "eaten by " + diner.LabelShort + " at " + Label + " on its anniversary");
                    reputation = Mathf.Min(100f, reputation + 2f);
                    why += ", the house's first dish on its anniversary";
                    Messages.Message(Label + " has served its first dish again, " + yearsOn + (yearsOn == 1 ? " year" : " years") + " on, and served it well. It is written on the scroll of names (reputation +2).", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the anniversary plate: " + e, 81223594); }
            if (AnniversaryOn)
            {
                // THE ANNIVERSARY EVENING: a regular's first plate is on the house
                if (regular && diner != null && !annivFed.Contains(diner.thingIDNumber)) { annivFed.Add(diner.thingIDNumber); price = 0f; why += ", on the house for the bar's anniversary"; }
                else { price *= 0.5f; why += ", at half price for the bar's anniversary"; }
                if (BarProgress.PlaqueNear(this)) { stars += 0.5f; why += ", under the bar's plaque"; }
            }
            if (FestivalDish(def)) { price *= 1.25f; why += ", the festival's dish (it counts twice toward the fireworks)"; }
            if (BarProgress.TankNear(this) && !TankStarved) price *= BarProgress.TankPrice;
            if (cutFrom == FishGrade.Legendary) price *= 1.5f; else if (cutFrom == FishGrade.Prize) price *= 1.2f; else if (cutFrom == FishGrade.Rare) price *= 1.1f;
            price *= 1f + 0.1f * Critic.PlaquesNear(this);
            if (LimitOn && def == limitDef && !feast)
            {
                try
                {
                    int today = GenLocalDate.DayOfYear(Map);
                    if (limitDay != today) { limitDay = today; limitSold = 0; }
                    limitSold++;
                    price *= 1.25f;
                    why += limitSold >= limitN ? ", the last of only " + limitN + " made today" : ", one of only " + limitN + " made today";
                    if (limitSold >= limitN && LastBid(diner, purse)) { price *= 2f; why += ", and they outbid the room for it at double"; }
                    if (limitSold >= limitN && Hours) DeclareSoldOut("the " + limitDef.label + ", limited to " + limitN + " a day");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the limited run: " + e, 81223460); }
            }
            if (house != null && def == house)
            {
                price *= HouseFactor;
                if (houseStreak < HouseMost) houseStreak++;
            }
            price += drink + sides;
            price *= Diners.PriceFactor(purse) * charged;
            if (!feast) price *= HourPrice;
            try
            {
                // LAST OF THE SEASON
                if (fish != null && !feast && BarProgress.SeasonEnding(Map) && FishTiers.InSeason(fish, BarProgress.SeasonIndex(Map)) > 0)
                {
                    stars = Mathf.Min(5f, stars + 0.5f);
                    why += ", the last " + fish.label + " of the season";
                    if (regular && Regulars.SetUsual(diner, def))
                        Messages.Message(diner.LabelShort + " had the last " + fish.label + " of the season at " + Label + " and will not hear of anything else now: the " + def.label + " is their usual.", new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the last of the season: " + e, 81223610); }
            try { if (stars >= 5f && !feast && !rival) why += Rival.StyleBeaten(def); }       // THE RIVAL'S MENU (BarProgress.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the rival's menu: " + e, 81223600); }
            try { if (setDriver != null && !setDriver.roundFrom.NullOrEmpty() && stars >= 5f && !feast) why += ReturnRound(diner, setDriver.roundFrom); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the round in return: " + e, 81223599); }
            try { if (inspectorDue && !feast && !rival && diner.Faction != Faction.OfPlayer && !Critic.Is(diner)) why += InspectorAte(diner, stars); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the inspector eats: " + e, 81223603); }
            try
            {
                // SHAVED ICE
                Thing ice = !feast && !rival && purse <= Diners.Ordinary && BarProgress.SeasonIndex(Map) == 1 ? InReach(IceName) : null;
                if (ice != null)
                {
                    price += ice.MarketValue * (1.1f + 0.9f * reputation / 100f);
                    UseNote(ice);
                    Thing oneIce = ice.stackCount > 1 ? ice.SplitOff(1) : ice;
                    if (!oneIce.Destroyed) oneIce.Destroy(DestroyMode.Vanish);
                    float back = waited > 1200 ? 1f : waited > 600 ? 0.5f : 0f;
                    if (back > 0f) { stars = Mathf.Min(5f, stars + back); why += ", and a cup of shaved ice after, which cooled their temper over the wait"; }
                    else why += ", and a cup of shaved ice after";
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the shaved ice: " + e, 81223624); }
            try
            {
                if (stars >= 4f && BarProgress.TrophyNear(this) != null) reputation = Mathf.Min(100f, reputation + 0.1f);       // THE TROPHY BOARD
                if (regular && !feast && GoldSeat(diner)) { stars = Mathf.Min(5f, stars + 0.5f); why += ", in the seat with their name on it"; }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the gold card's seat: " + e, 81223630); }
            float tip = stars >= 5f ? 0.4f : stars >= 4.5f ? 0.3f : stars >= 4f ? 0.2f : stars >= 3.5f ? 0.1f : 0f;
            bool slateDay = runTabs && regular && Regulars.SettlingDay(Map) && Regulars.Tab(diner) > 0 && !Regulars.CashOnly(diner);      // SETTLING UP DAY
            if (slateDay) tip *= 1.2f;
            if (regular && Regulars.CameBack(diner)) { tip += 0.25f; why += ", back after a season away on the strength of the cook's note, hungry and curious"; }      // LAPSED REGULARS
            try
            {
                // MATCHA SWEETS
                Thing sweet = stars >= 4f && !feast && !rival ? InReach(SweetName) : null;
                if (sweet != null)
                {
                    price += sweet.MarketValue * 2f * (1.1f + 0.9f * reputation / 100f);
                    UseNote(sweet);
                    Thing oneSweet = sweet.stackCount > 1 ? sweet.SplitOff(1) : sweet;
                    if (!oneSweet.Destroyed) oneSweet.Destroy(DestroyMode.Vanish);
                    tip += 0.05f;
                    why += ", and a matcha sweet after";
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the matcha sweet: " + e, 81223619); }
            bool fanTonight = FansNight && !feast && following != null && following.Contains(diner);
            if (fanTonight) { tip *= 2f; why += ", on followers' night"; }
            try
            {
                // THE FOLLOWER'S SEAT
                int toastNow = Find.TickManager.TicksGame;
                if (toastNow < toastUntil && !feast) { tip += 0.1f; why += ", after the toast"; }
                if (fanTonight && toastDay != GenDate.DaysPassed && diner == Eldest)
                {
                    toastDay = GenDate.DaysPassed;
                    toastUntil = toastNow + 2500;
                    MoteMaker.ThrowText(diner.DrawPos, Map, "To the house!", new Color(1f, 0.88f, 0.4f), 4f);
                    Messages.Message(diner.LabelShort + ", who has followed " + Label + " longer than anybody, stands and proposes a toast to the house. For the next hour every diner here tips a little more.", new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the follower's toast: " + e, 81223646); }
            tip *= Diners.TipFactor(purse);
            if (ofDay) tip *= BarProgress.StaffCaughtToday ? 2.25f : 2f;       // STAFF OUTING
            if (paired) tip = Mathf.Max(tip, 0.1f) * 2f;                       // PAIRING
            if (regular) tip *= 1.5f;
            if (pickledPauper) tip = Mathf.Max(tip, 0.1f) * 2f;
            if (!feast && lateOn && LateShiftNow && Diners.NightOwl(diner))
            {
                tip = Mathf.Max(tip, 0.1f) * 1.5f; why += ", a night owl glad to find a light on";
                try
                {
                    // SAKE FIRST
                    Thing owlSake = InReach("OS_Sake");
                    if (owlSake != null)
                    {
                        price += owlSake.MarketValue * 2f;
                        UseNote(owlSake);
                        Thing owlBottle = owlSake.stackCount > 1 ? owlSake.SplitOff(1) : owlSake;
                        if (!owlBottle.Destroyed) owlBottle.Destroy(DestroyMode.Vanish);
                        stars += 0.5f; why += ", who asked for a bottle before any plate and got one";
                        owlBottles++;
                        if (GenLocalDate.HourOfDay(Map) < 6) owlAfterMidnight++;
                    }
                    else if (InReach("OS_TeaPot") != null) { why += ", who asked for a bottle, found none and took tea"; owlTeas++; }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] sake first: " + e, 81223686); }
                try
                {
                    ThoughtDef coin = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_NightOwlTip");
                    if (coin != null && host != null && host.needs != null && host.needs.mood != null) host.needs.mood.thoughts.memories.TryGainMemory(coin);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a night owl's coin: " + e, 81223530); }
            }
            if (shaved) tip = Mathf.Max(tip, 0.1f) * 1.5f;
            if (theUsual) tip *= known ? 1.5f : 1.25f;
            if (birthdayGuest) tip = Mathf.Max(tip, 0.1f) * 2f;
            if (misoWarm) tip = Mathf.Max(tip, 0.1f) * 1.2f;
            if (regular && Regulars.TeaHonoured(diner)) tip *= 1.1f;        // CEREMONY FOR REGULARS
            try
            {
                BarWorld kitWorld = BarWorld.Get;
                if (kitWorld != null && kitWorld.lifers != null && kitWorld.lifers.Contains(diner))      // KITTENS
                {
                    tip *= 7f / 6f;
                    if (Rand.Chance(1f / 3f)) why += cat != null && !cat.Dead ? ", asking after " + cat.LabelShort + ", the mother of their cat" : ", telling the host how the kitten from the box behind the bar has grown";
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] kittens, the tip: " + e, 81223823); }
            if (regular && Regulars.HouseFriend(diner)) { tip = Mathf.Max(tip, 0.1f) * 1.2f; why += ", a friend of the house"; }      // MAKING IT RIGHT
            if (coupleDay)
            {
                BarWorld cfw = BarWorld.Get;
                bool lit = cfw != null && cfw.coupleFireworks;         // FIREWORKS FOR A WEDDING
                tip = Mathf.Max(tip, 0.1f) * (lit ? 2.5f : 2f);
                why += lit ? ", on their wedding anniversary (they still talk about the fireworks)" : ", on their wedding anniversary";
            }
            try
            {
                BarWorld firstWorld = BarWorld.Get;
                if (firstWorld != null && fish != null && !rival && firstWorld.FirstOfSeason(Map, fish))
                {
                    tip = Mathf.Max(tip, 0.1f) * 3f;
                    reputation = Mathf.Min(100f, reputation + 1f);
                    why += ", the first " + fish.label + " of the season";
                    Messages.Message(diner.LabelShort + " had the first " + fish.label + " of the season at " + Label + ". That is news: they tip triple, and the bar's name rises a point.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the first of the season: " + e, 81223483); }
            int looks = TraitDegree(host, "Beauty");
            if (looks > 0) tip *= 1f + 0.1f * looks;
            tip *= 1f + 0.1f * SocialPassion(host);
            dining = diner.jobs == null ? null : diner.jobs.curDriver as JobDriver_DineAtBar;
            if (dining != null && dining.envyMet) { tip = Mathf.Max(tip, 0.1f) * 1.25f; why += ", the same as their neighbour's"; }
            else if (dining != null && dining.envy != null && !feast)      // THE ENVIED PLATE RUNS OUT
            {
                try { if (!EnviedRunOut(diner, ref why)) tip *= 0.9f; }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the envied plate runs out: " + e, 81223834); }
            }
            if (dining != null && dining.corner) { tip = Mathf.Max(tip, 0.1f) * 1.25f; why += ", in the regulars' corner"; }
            try { if (dining != null && dining.corner && CornerPlate(diner)) { tip *= 1.1f; why += ", under their own name"; } }      // NAME ON THE CORNER
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the corner's plates: " + e, 81223725); }
            try
            {
                // CORNER CUSHION: a second plate now and then
                if (dining != null && dining.corner && !feast && BarProgress.CushionNear(this) && Rand.Chance(0.2f))
                {
                    List<Thing> again = Stock();
                    for (int si2 = 0; si2 < again.Count; si2++)
                    {
                        Thing more = again[si2];
                        if (more == null || more.def != def) continue;
                        UseNote(more);
                        Thing second2 = more.stackCount > 1 ? more.SplitOff(1) : more;
                        if (!second2.Destroyed) second2.Destroy(DestroyMode.Vanish);
                        price += value * (1.1f + 0.9f * reputation / 100f);
                        cushionSeconds++;
                        why += ", and stayed for a second plate, comfortable on the corner's cushion";
                        break;
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cushion's second plate: " + e, 81223723); }
            try { if (rota != 0 && apprentice != null && Regulars.Is(diner) && Favours(diner) && BarProgress.RotaBoardNear(this)) { tip = Mathf.Max(tip, 0.1f) * 1.1f; why += ", having seen on the board who was serving"; } }       // ROTA ON THE DOOR
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the rota board at the tip: " + e, 81223720); }
            if (dining != null && dining.booked) { tip = Mathf.Max(tip, 0.1f) * 1.33f; why += ", at the seat they had booked"; }
            if (dining != null && dining.wish > 0 && !feast)
            {
                bool granted = dining.wish == WishDay ? ofDay : Diners.StyleOf(def) == dining.wish;
                string party = dining.wishName.NullOrEmpty() ? "they" : "the " + dining.wishName + " party";
                if (granted) { tip = Mathf.Max(tip, 0.1f) * 2f; why += ", and " + party + " had " + WishLabel(dining.wish) + ", as asked when booking"; }
                else why += ", though " + party + " had asked for " + WishLabel(dining.wish) + " when booking";
                try
                {
                    string tn = dining.wishName;
                    if (!tn.NullOrEmpty())
                    {
                        bool household = households.Contains(tn);
                        if (household) { tip = Mathf.Max(tip, 0.1f) * 1.5f; why += ", a household that always books here"; }
                        if (!sentName.NullOrEmpty() && tn == sentName && !sentBy.NullOrEmpty()) { tip = Mathf.Max(tip, 0.1f) * 1.5f; why += ", sent by the " + sentBy + " household, and minded to be pleased"; }     // WORD FROM THE HOUSEHOLD
                        if (household && houseSeat == tn) { tip *= 1.25f; why += ", at their own seat, their name on a brass plate"; }       // HOUSEHOLD'S SEAT
                        if (granted || household)
                        {
                            if (tableName != tn) { tableName = tn; tableEvenings = 0; }
                            if (tableDue < 0 || GenDate.DaysPassed >= tableDue)
                            {
                                if (granted) tableEvenings++;
                                tableWish = dining.wish;
                                tableDue = GenDate.DaysPassed + Rand.RangeInclusive(6, 14);
                            }
                            if (!household && tableEvenings >= 3)
                            {
                                households.Add(tn);
                                reputation = Mathf.Min(100f, reputation + 2f);
                                Messages.Message("The " + tn + " party have had what they asked for at " + Label + " three evenings running: they are a regular household now, and tip like regulars.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                            }
                        }
                        else if (tableName == tn) { tableName = null; tableDue = -1; tableEvenings = 0; }
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the same table: " + e, 81223542); }
            }
            if (dining != null && dining.late && Hours) { tip = Mathf.Max(tip, 0.1f) * 1.25f; why += ", squeezed in before closing"; }
            if (feast)
            {
                if (banquetFish != null && fish == banquetFish) banquetFishPlates++;
                if (!drank && !tea) banquetDry++;
            }
            if (drank) tip *= 1.33f;
            if (houseCups > 0 && stars >= 5f && !feast)
            {
                // THE HOUSE BOTTLE
                houseCups--;
                tip *= 1.2f;
                why += houseCups == 0 ? ", and was poured the last cup of the house's own bottle" : ", and was poured a cup from the house's own bottle";
                try { Sound("OS_Bar_Pour"); } catch (Exception) { }
                if (houseCups == 0) Messages.Message("The house's own bottle at " + Label + " is finished. Another can be set aside.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
            }
            {
                // COURSES ON THE TICKET
                int courses = 1 + (dining != null ? dining.CoursesSoFar : 0) + (drank || tea ? 1 : 0) + (shaved ? 1 : 0);
                if (courses >= 3 && !feast) { tip = Mathf.Max(tip, 0.1f) * 1.5f; why += ", a tasting of " + (courses == 3 ? "three" : courses == 4 ? "four" : courses == 5 ? "five" : "six") + " courses"; }
            }
            if (tea) Sound("OS_Bar_Kettle");              // KETTLE ON: the kettle whistles for the tea
            else if (drank) Sound("OS_Bar_Pour");         // SIMMER AND POUR: the cup is filled
            if (tea) tip *= 1.15f;
            if (seasonTreat) { price = 0f; tip = 0f; }           // SEASON'S CHANGE: a token coin
            int silver = Mathf.Max(1, Mathf.RoundToInt(price * (1f + tip)));
            if (specimenPlate) silver *= 2;         // SPECIMEN OF THE DAY
            if (shaved) silver += 3;
            if (dining != null && dining.menu)
            {
                // THE TASTING MENU: paid for up front; what is paid now is the tip on it
                silver = Mathf.Max(1, Mathf.RoundToInt(TastingMenuPrice * tip));
                int menuCourses = 1 + dining.CoursesSoFar + (drank || tea ? 1 : 0) + (shaved ? 1 : 0);
                if (menuCourses >= 5) why += ", the whole of the tasting menu";
            }
            else if (dining != null && dining.tasted)
            {
                tastingStayed++;
                if (tastingFree && (regular || Critic.Is(diner))) { stars += 0.25f; tastingGiven++; why += ", after a tasting plate on the house"; }       // ON THE HOUSE
                else { silver += 6; why += ", after a tasting plate while they waited"; }
            }
            if (music && tip > 0f) { silver += 2; musicTips += 2; }
            // TWO HOSTS: every other plate is the apprentice's
            bool bySecond = SecondAtPost && served % 2 == 1;
            if (SecondAtPost && host != null)
            {
                try { TallyCount(bySecond); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the tally behind the bar: " + e, 81223678); }
            }
            if (bySecond)
            {
                why += ", served by " + apprentice.LabelShort;
                if (apprentice.skills != null) apprentice.skills.Learn(SkillDefOf.Social, 60f, false, false);
            }
            try { JarNote(price * tip * 0.1f, bySecond ? apprentice.LabelShort : host == null ? null : host.LabelShort, dining == null ? null : dining.cookName); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the tips jar: " + e, 81223449); }
            if (loyaltyCard && regular && !feast)
            {
                try
                {
                    int stamps = Regulars.Stamp(diner);
                    if (stamps > 0 && stamps % Regulars.CardFull == 0)
                    {
                        silver = Mathf.Max(0, Mathf.RoundToInt(price * tip * 2f));
                        why += ", on the house: plate " + stamps + " on their card";
                        if (Rand.Chance(0.5f)) Regulars.Befriend(this, diner);
                    }
                    else if (stamps % Regulars.CardFull == Regulars.CardFull - 1) why += ", one stamp short of a plate on the house";
                    if (stamps == Regulars.GoldAt)
                        Messages.Message(diner.LabelShort + " has filled a third card at " + Label + " and now holds a gold card: the next seat ahead of any queue, and once a season a friend of means brought along.", new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the loyalty card: " + e, 81223421); }
            }
            if (IllTalk && !feast && !rival && host != null && illFaction != null && diner.Faction == illFaction)
            {
                silver = Mathf.Max(0, Mathf.RoundToInt(price * tip));
                why += ", on the house to make amends";
                illUntil = 0; illFaction = null;
                Messages.Message(host.LabelShort + " put " + diner.LabelShort + "'s plate on the house at " + Label + ", to make amends for the one their people complained of. Word of that has gone back to town too, and the bad talk has stopped.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            if (request) silver += wantReward;
            bool cashNow = runTabs && regular && !feast && !request && Regulars.CashOnly(diner);
            bool onTab = runTabs && regular && !feast && !request && !cashNow;
            if (cashNow) why += ", paid in advance, as they do now";
            if (cashNow)
            {
                try { Regulars.MakingRight(diner, stars, this); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] making it right: " + e, 81223625); }
            }
            int settled = 0;
            if (onTab)
            {
                int owed = Regulars.Tab(diner);
                if (owed > 0)
                {
                    int due = owed;
                    if (carryTabs && !slateDay) due = Mathf.Max(0, owed - Mathf.Clamp(tabLimit, 50, 500) / 2);       // TABS THAT CARRY
                    if (due > 0)
                    {
                        settled = Mathf.RoundToInt(due * (stars >= 4f ? 1.2f : 1f));
                        Regulars.AddTab(diner, -due);
                        Pay(settled);
                    }
                    if (slateDay) why += ", their slate cleared for settling up day";
                    if (carryTabs && due < owed) why += ", with " + (owed - due) + " silver left running on their tab";
                }
                int room = Mathf.Max(0, Mathf.Clamp(tabLimit, 50, 500) - Regulars.Tab(diner));
                int cash = Mathf.Max(0, silver - room);
                if (silver - cash > 0) Regulars.AddTab(diner, silver - cash);
                if (cash > 0) { Pay(cash); why += ", with " + cash + " silver paid down, being past the limit of their tab"; }
                Regulars.SetCarried(diner, carryTabs && Regulars.Tab(diner) > 0);
            }
            else if (Reviewers.Drowned(diner)) why += ", and paid in nothing but sea water";
            else if (UnderwaterGuests.Applies(Map) && diner.Faction != null && UnderwaterGuests.IsSeaPeople(diner.Faction))
            {
                PayInSea(silver);           // PEARLS FOR SILVER
                why += silver >= SeaCoin.PearlWorth ? ", and paid in pearls" : ", and paid in shells and sea glass";
            }      // THE DROWNED REVIEWER (Reviewers.cs)
            else Pay(silver);
            served++;
            try { Milestone(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the plates milestone: " + e, 81223596); }
            try { FirstCoin(diner); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the good-luck coin: " + e, 81223555); }
            if (firstYear < 0) { firstYear = GenLocalDate.Year(Map); firstDoy = GenLocalDate.DayOfYear(Map); firstDish = def; }
            BarProgress.Served(this);
            bool critic = Critic.Is(diner);
            try { if (!feast && quality >= (int)QualityCategory.Masterwork) Ringed(); }      // RING OF THE HOUSE
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ring of the house: " + e, 81223835); }
            try { if (stars >= 5f) FrameFirst(0, diner); if (critic) FrameFirst(1, diner); if (feast) FrameFirst(2, diner); }      // WALL OF FIRSTS
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the wall of firsts: " + e, 81223828); }
            bool wasOnScroll = BarProgress.OnScroll(dishName);      // READING THE SCROLL: before this plate's own name is written
            if (!dishName.NullOrEmpty())
            {
                why = " \"" + dishName + "\"" + why;
                BarWorld world = BarWorld.Get;
                if (world != null && world.Fame(dishName))
                {
                    reputation = Mathf.Min(100f, reputation + 2f);
                    Messages.Message(diner.LabelShort + " ate \"" + dishName + "\" at " + Label + ", and will be telling people about it.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            try
            {
                string by = dining == null ? null : dining.cookName;
                if (dining != null && !dining.fanOf.NullOrEmpty())
                {
                    stars = Mathf.Min(5f, stars + 0.5f);
                    int extra = Mathf.Max(1, Mathf.RoundToInt(value * 0.2f));
                    Pay(extra);
                    why += ", having asked for anything by " + dining.fanOf + " (" + extra + " silver left on top)";
                    Pawn praised = null;
                    foreach (Pawn c in Map.mapPawns.FreeColonistsSpawned) if (c.LabelShort == dining.fanOf) { praised = c; break; }
                    ThoughtDef askedFor = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_AskedForByName");
                    if (praised != null && askedFor != null && praised.needs != null && praised.needs.mood != null) praised.needs.mood.thoughts.memories.TryGainMemory(askedFor);
                    try { CookBow(praised, diner); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the cook comes out: " + e, 81223582); }
                }
                else if (!dishName.NullOrEmpty() && !by.NullOrEmpty()) why += ", cooked by " + by;
                // READING THE SCROLL: the plate has a name they read while they waited
                if (dining != null && dining.readScroll && wasOnScroll) { stars = Mathf.Min(5f, stars + 0.5f); why += ", a name they had read on the scroll"; }
                if (!dishName.NullOrEmpty() && !by.NullOrEmpty() && stars >= 5f && !rival) Praise(by);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cook's name in the review: " + e, 81223464); }
            try
            {
                BarWorld scrollWorld = BarWorld.Get;
                string scrollCook = dining == null ? null : dining.cookName;
                // THE DINER SIGNS TOO (FameScroll.cs): the critic or a magnate who gives five stars signs beside the name
                bool signs = stars >= 5f && (critic || purse == Diners.Magnate);
                if (scrollWorld != null && !dishName.NullOrEmpty())
                    if (scrollWorld.FameNote(dishName, (scrollCook.NullOrEmpty() ? "" : "cooked by " + scrollCook + ", ") + "eaten by " + diner.LabelShort + " at " + Label + ", " + stars.ToString("0.#") + " stars" + (setDriver != null && setDriver.flight && setDriver.flightFish != null ? ", in a flight of " + setDriver.flightFish.label + " nose to tail" : "") + (signs ? BarWorld.SignedMark + diner.LabelShort + (critic ? ", the critic" : ", a magnate") : "")) && signs)
                        Messages.Message(diner.LabelShort + (critic ? ", the critic," : ", a magnate,") + " has signed the scroll of names beside \"" + dishName + "\". A signed name is worth two points of beauty.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] who ate it: " + e, 81223468); }
            try
            {
                // THE COOK-OFF (BarProgress.cs): a plate of the fish of the day by one of the two is a vote
                BarWorld offWorld = BarWorld.Get;
                if (offWorld != null && offWorld.CookOffOn && ofDay && !feast && dining != null) offWorld.CookOffVote(dining.cookName, stars, this);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cook-off's vote: " + e, 81223587); }
            try
            {
                string praised = dining == null ? null : dining.cookName;
                DayCook(praised);       // TEA FOR THE COOK
                if (stars >= 5f && !feast && dishName.NullOrEmpty() && !praised.NullOrEmpty() && Rand.Chance(0.33f))
                {
                    why += ", compliments to " + praised;
                    if (praisedTonight == null) praisedTonight = new List<string>();
                    praisedTonight.Add(praised);       // CALLED TO THE COUNTER
                    Followed(praised);                 // THE COOK'S FOLLOWING
                    List<Pawn> staff = Map.mapPawns.FreeColonistsSpawned;
                    for (int i = 0; i < staff.Count; i++)
                    {
                        Pawn c = staff[i];
                        if (c == null || c.LabelShort != praised) continue;
                        ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_Complimented");
                        if (th != null && c.needs != null && c.needs.mood != null) c.needs.mood.thoughts.memories.TryGainMemory(th);
                        if (c.skills != null) c.skills.Learn(SkillDefOf.Cooking, 250f, false, false);
                        MoteMaker.ThrowText(c.DrawPos, Map, "Compliments from the bar", new Color(1f, 0.95f, 0.7f), 3.5f);
                        CookBow(c, diner);
                        break;
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] compliments to the cook: " + e, 81223550); }
            string voiced = Diners.Voice(diner, stars, false, dear < 0f);
            Review(stars, diner.LabelShort + (critic ? " (" + Reviewers.Byline(diner) + ")" : "") + ": " + stars.ToString("0.#") + " stars for " + q.GetLabel() + " " + def.label + why + "." + voiced, critic ? Critic.WeightOf(diner) : rival ? Rival.Weight : 1);
            try { if (!rival) GuestBook.Heard(Map, diner, def, stars, voiced, dining == null ? null : dining.cookName); }      // (THE COOK IN THE BOOK)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the guest book: " + e, 81223424); }
            try
            {
                if (stars >= 5f && !feast && !rival && BarMap.Of(Map).Follow(this, diner))
                    MoteMaker.ThrowText(diner.DrawPos, Map, "Will come back to " + Label, new Color(1f, 0.93f, 0.7f), 4f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a bar's following: " + e, 81223427); }
            try
            {
                int talkNow = GenLocalDate.DayOfYear(Map);
                if (stars >= 5f && !feast && !rival && TalkDish == null && talkDay != talkNow && Rand.Chance(0.25f))
                {
                    talkDay = talkNow;
                    talkDef = def;
                    talkUntil = Find.TickManager.TicksGame + Day * 3;
                    talkBig = true;
                    nextDiners = Math.Min(nextDiners, Find.TickManager.TicksGame + Day / 2);
                    Messages.Message("What " + diner.LabelShort + " said about the " + def.label + " at " + Label + " has been heard in town. A larger party will come soon, and one of them will want that dish: have one in the stock.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] word of mouth: " + e, 81223422); }
            if (rival)
            {
                Rival.Done();
                try { Rival.Point(this, false); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the feud with the rival: " + e, 81223413); }
                Messages.Message(diner.LabelShort + " was paid by " + Rival.Name() + " to sit at " + Label + " and find fault. It is said afterwards, when the review is already out. A host good with people might have seen it in time.", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
            }
            if (stars <= 1f && !feast && !rival && !BanquetOn)
            {
                try { Complain(diner, def, why); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the complaint book: " + e, 81223638); }
            }
            if (stars <= 1f && !feast && !rival && !critic && !BanquetOn && !IllTalk && Rand.Chance(0.33f))
            {
                illUntil = Find.TickManager.TicksGame + Day;
                illFaction = diner.Faction;
                Messages.Message(diner.LabelShort + "'s one star at " + Label + " is being repeated in town. For a day seats will fill slower"
                    + (illFaction != null ? ", unless one of " + illFaction.Name + " sits down while a host is at the bar: their plate will be on the house, and that will be repeated instead." : "."), new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
            }
            if (critic) Critic.Verdict(this, diner, stars, q.GetLabel() + " " + def.label);
            try { if (regular && stars >= 4f) LockIn(diner); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lock-in: " + e, 81223454); }
            try { if (fanTonight && !fansNightMade && stars >= 4.5f && Regulars.Welcome(this, diner, def)) fansNightMade = true; }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] followers' night: " + e, 81223506); }
            if (stars >= 5f) fiveTick = Find.TickManager.TicksGame;      // CLOSING DRINK
            if (stars >= 5f && !feast) fiveRegular = regular ? diner : null;      // TOAST TO THE REGULAR
            try
            {
                BarWorld kw = BarWorld.Get;
                if (kittens > 0 && stars >= 4f && kw != null && Regulars.Gold(diner) && !kw.lifers.Contains(diner))
                {
                    try { KittenGoes(diner); }      // KITTENS ON THE MAP
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a kitten carried off: " + e, 81223826); }
                    kittens = Mathf.Max(0, kittens - 1);
                    kw.lifers.Add(diner);
                    if (grownNames != null && grownYears != null && !grownNames.Contains(diner.LabelShort)) { grownNames.Add(diner.LabelShort); grownYears.Add(GenLocalDate.Year(Map)); }      // THE KITTEN GROWS UP: not this year
                    try { if (diner.Faction != null && diner.Faction != Faction.OfPlayer) diner.Faction.TryAffectGoodwillWith(Faction.OfPlayer, 8, false, false); }
                    catch (Exception) { }
                    Find.LetterStack.ReceiveLetter("A kitten for " + diner.LabelShort, diner.LabelShort + ", who holds a gold card at " + Label + ", asked after the kitten in the box behind the bar and has been given it.\n\nThey are a regular for life now: no bad evening will lose them."
                        + (diner.Faction != null && diner.Faction != Faction.OfPlayer ? " " + diner.Faction.Name + " has heard of it, and thinks the better of the colony." : ""), LetterDefOf.PositiveEvent, new LookTargets(this));
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a kitten for a regular: " + e, 81223553); }
            try { Regulars.Reviewed(this, diner, stars, def); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a regular's review: " + e, 81223382); }
            try
            {
                if (known && stars >= 5f && host != null && Regulars.Is(diner))
                {
                    Regulars.Sooner(diner, 60000);
                    ThoughtDef saw = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_SawThemOut");
                    if (saw != null && host.needs != null && host.needs.mood != null) host.needs.mood.thoughts.memories.TryGainMemory(saw, diner);
                    MoteMaker.ThrowText(host.DrawPos, Map, "Sees " + diner.LabelShort + " to the door", new Color(1f, 0.95f, 0.7f), 3.5f);
                    try { WalkOut(diner); }         // THE REAL WALK
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the real walk: " + e, 81223727); }
                    // A WORD AT THE DOOR
                    if (wordFaction == null && diner.Faction != null && diner.Faction != Faction.OfPlayer && !diner.Faction.HostileTo(Faction.OfPlayer) && Rand.Chance(1f / 6f))
                    {
                        wordFaction = diner.Faction; wordFrom = diner.LabelShort; wordDue = GenDate.DaysPassed + 1;
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] seeing a regular out: " + e, 81223544); }
            if (host != null && host.skills != null) host.skills.Learn(SkillDefOf.Social, secondHands ? 120f : 60f, false, false);
            try { SoloPlate(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a host in their own right: " + e, 81223668); }
            if (apprentice != null && apprentice.Spawned && apprentice.Map == Map && apprentice.skills != null) apprentice.skills.Learn(SkillDefOf.Social, 25f, false, false);
            try { Graduate(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] an apprentice graduating: " + e, 81223440); }
            MoteMaker.ThrowText(diner.DrawPos, Map, stars.ToString("0.#") + " stars, " + (onTab ? silver + " on the tab" + (settled > 0 ? ", " + settled + " settled" : "") : silver + " silver"), new Color(1f, 0.9f, 0.45f), 3.5f);
            if (request)
            {
                Find.LetterStack.ReceiveLetter("The request is answered",
                    diner.LabelShort + " was the one who sent word to " + Label + ". They ate the " + def.label + " slowly, said very little, and left " + wantReward + " silver on the bar beside the price of it.",
                    LetterDefOf.PositiveEvent, new LookTargets(this));
                reputation = Mathf.Min(100f, reputation + 5f);
                wantDef = null;
                nextRequest = Find.TickManager.TicksGame + Rand.Range(4 * Day, 8 * Day);
            }
            if (feast && BanquetOn && BanquetComplete) EndBanquet(Find.TickManager.TicksGame);
        }

        // What the markup does to a review.
        public static float MarkupStars(float markup, bool pauper)
        {
            float m = pauper ? markup + 0.2f : markup;
            if (m > 1.6f) return -1f;
            if (m > 1.25f) return -0.5f;
            if (markup <= 0.85f) return 0.5f;
            return 0f;
        }

        // Nobody served them, or there was nothing left when their turn came.
        public void Walkout(Pawn diner, bool empty)
        {
            if (diner == null) return;
            walkouts++;
            try { GuestBook.Scrawl(Map, diner); }       // A PAGE TORN OUT
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a scrawl in the guest book: " + e, 81223640); }
            if (BanquetOn) { banquetStars += empty ? 2f : 1f; banquetPlates++; }
            int weight = Critic.Is(diner) ? Critic.WeightOf(diner) : Rival.Is(diner) ? Rival.Weight : 1;
            if (Rival.Is(diner)) Rival.Done();
            if (empty) Review(2f, diner.LabelShort + ": 2 stars. There was nothing left." + Diners.Voice(diner, 2f, false, false), weight);
            else Review(1f, diner.LabelShort + ": 1 star. Nobody served them." + Diners.Voice(diner, 1f, true, false), weight);
            if (weight > 1) Critic.Verdict(this, diner, empty ? 2f : 1f, null);
            try { Regulars.Reviewed(this, diner, empty ? 2f : 1f); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a regular walking out: " + e, 81223384); }
            if (Spawned) MoteMaker.ThrowText(diner.DrawPos, Map, empty ? "Nothing left" : "Left unserved", new Color(1f, 0.5f, 0.4f), 3.5f);
        }

        void Review(float stars, string line) { Review(stars, line, 1); }

        // weight: how many ordinary reviews this one is worth to the bar's name (a critic's is worth five).
        void Review(float stars, string line, int weight)
        {
            reviews++;
            starSum += stars;
            try
            {
                if (stars >= 5f && teacher != null && !teacher.Dead && teacher != host && teacher.Faction == Faction.OfPlayer && teacher.needs != null && teacher.needs.mood != null)
                {
                    ThoughtDef proud = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PupilPraised");
                    if (proud != null) teacher.needs.mood.thoughts.memories.TryGainMemory(proud);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a teacher's pride: " + e, 81223531); }
            if (AnniversaryOn) weight *= 2;
            if (stars >= 5f && Time.realtimeSinceStartup >= nextShamisen)
            {
                nextShamisen = Time.realtimeSinceStartup + 20f;
                Sound("OS_Bar_Shamisen");
            }
            float d = stars - 3f;
            for (int k = 0; k < weight; k++)
            {
                if (d > 0f) reputation += d * 1.6f * (1f - reputation / 130f);
                else reputation += d * 2.2f;
            }
            reputation = Mathf.Clamp(reputation, 0f, 100f);
            lastReviews.Add(line);
            while (lastReviews.Count > LedgerReviews) lastReviews.RemoveAt(0);
        }

        // ---- the ledger's entries
        void Sold(ThingDef def, int taste, bool met)
        {
            int soldOn = GenLocalDate.DayOfYear(Map);
            if (lastDefs == null) lastDefs = new List<ThingDef>();
            if (lastCounts == null) lastCounts = new List<int>();
            if (soldOn != lastDay) { lastDay = soldOn; lastDefs.Clear(); lastCounts.Clear(); }
            if (def != null)
            {
                int sold = lastDefs.IndexOf(def);
                if (sold < 0) { lastDefs.Add(def); lastCounts.Add(1); }
                else if (sold < lastCounts.Count) lastCounts[sold]++;
            }
            if (soldLog == null) soldLog = new DayLog();
            soldLog.Add(def, 1);
            int at = soldDefs.IndexOf(def);
            while (soldCounts.Count < soldDefs.Count) soldCounts.Add(0);
            if (at < 0) { soldDefs.Add(def); soldCounts.Add(1); } else soldCounts[at]++;
            while (tasteAsked.Count < 6) tasteAsked.Add(0);
            while (tasteUnmet.Count < 6) tasteUnmet.Add(0);
            taste = Mathf.Clamp(taste, 0, 5);
            tasteAsked[taste]++;
            if (!met) tasteUnmet[taste]++;
        }

        // One of the bar's own sounds, from where it stands. A sound that is missing is not played.
        public void Sound(string defName)
        {
            if (!Spawned) return;
            try
            {
                SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail(defName);
                if (sd != null) sd.PlayOneShot(new TargetInfo(Position, Map));
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a sound at the bar: " + e, 81223393); }
        }

        // Silver that comes to the bar from outside its own trade.
        public void FeudGift(int silver) { Pay(silver); }

        // The host's day off. Worked notes that this colonist served a plate today and gives back how many days
        // running that makes; Evenings only reads the count (nought once they have had a day away).
        int Worked(Pawn p)
        {
            if (p == null) return 0;
            int today = Find.TickManager.TicksGame / Day;
            for (int i = shiftIds.Count - 1; i >= 0; i--)
                if (shiftDays[i] < today - 1) { shiftIds.RemoveAt(i); shiftRuns.RemoveAt(i); shiftDays.RemoveAt(i); }
            int at = shiftIds.IndexOf(p.thingIDNumber);
            if (at < 0) { shiftIds.Add(p.thingIDNumber); shiftRuns.Add(1); shiftDays.Add(today); return 1; }
            if (shiftDays[at] != today)
            {
                shiftDays[at] = today;
                shiftRuns[at]++;
                if (shiftRuns[at] == SmileDays + 1 && p.Faction == Faction.OfPlayer)
                    Messages.Message(p.LabelShort + " has served at " + Label + " " + shiftRuns[at] + " days running and is tired of smiling. A day away from the bar would set them right.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
            }
            return shiftRuns[at];
        }

        public int Evenings(Pawn p)
        {
            if (p == null || shiftIds == null) return 0;
            int at = shiftIds.IndexOf(p.thingIDNumber);
            if (at < 0 || shiftDays[at] < Find.TickManager.TicksGame / Day - 1) return 0;
            return shiftRuns[at];
        }

        public string EveningsLine(Pawn p)
        {
            int n = Evenings(p);
            if (n <= 0) return p.LabelShort + " is fresh.";
            if (n > SmileDays) return p.LabelShort + " has served " + n + " days running and is tired of smiling (half a star off).";
            return p.LabelShort + " has served " + n + (n == 1 ? " day" : " days") + " running" + (n == SmileDays ? ": one more and the smile wears thin." : ".");
        }

        // PEARLS FOR SILVER (SeaCoin.cs): the takings in the sea's own coin, counted as silver in the ledger
        void PayInSea(int silver)
        {
            Sound("OS_Bar_Coins");
            earned += silver;
            int day = Find.TickManager.TicksGame / Day;
            if (takingsDay < 0 || dayTakings.Count == 0) { takingsDay = day; dayTakings.Clear(); dayTakings.Add(0); }
            while (takingsDay < day) { takingsDay++; dayTakings.Add(0); }
            while (dayTakings.Count > LedgerDays) dayTakings.RemoveAt(0);
            dayTakings[dayTakings.Count - 1] += silver;
            List<Thing> coin = SeaCoin.Change(silver);
            for (int i = 0; i < coin.Count; i++) GenPlace.TryPlaceThing(coin[i], InteractionCell, Map, ThingPlaceMode.Near);
        }

        void Pay(int silver)
        {
            Sound("OS_Bar_Coins");
            earned += silver;
            int day = Find.TickManager.TicksGame / Day;
            if (takingsDay < 0 || dayTakings.Count == 0) { takingsDay = day; dayTakings.Clear(); dayTakings.Add(0); }
            while (takingsDay < day) { takingsDay++; dayTakings.Add(0); }
            while (dayTakings.Count > LedgerDays) dayTakings.RemoveAt(0);
            dayTakings[dayTakings.Count - 1] += silver;
            try { if (BarProgress.StrongboxNear(this)) { boxSilver += silver; return; } }      // THE STRONGBOX
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the strongbox: " + e, 81223817); }
            while (silver > 0)
            {
                Thing s = ThingMaker.MakeThing(ThingDefOf.Silver);
                s.stackCount = Mathf.Min(silver, s.def.stackLimit);
                silver -= s.stackCount;
                GenPlace.TryPlaceThing(s, InteractionCell, Map, ThingPlaceMode.Near);
            }
        }

        // ---- what the player sees
        public static string Standing(float rep)
        {
            return rep < 10f ? "unknown" : rep < 30f ? "spoken of" : rep < 55f ? "well liked" : rep < 80f ? "sought out" : "famous";
        }

        public override string GetInspectString()
        {
            var sb = new StringBuilder();
            string b = base.GetInspectString();
            if (!b.NullOrEmpty()) sb.AppendLine(b);
            if (!open) sb.AppendLine("Shut.");
            else if (host == null) sb.AppendLine("Open, but it has no host. Pick one.");
            else if (!Hours) sb.AppendLine("Open from " + openHour + "h to " + closeHour + "h. Host: " + host.LabelShort + ".");
            else if (!HostAvailable) sb.AppendLine("Open, but " + host.LabelShort + " cannot serve just now.");
            else sb.AppendLine("Open. Host: " + host.LabelShort + ".");
            if (open && host != null)
            {
                string manner = null;
                try { manner = HostManner(); } catch (Exception) { }
                if (manner != null) sb.AppendLine("Host's manner: " + manner + ".");
            }
            if (host != null && Evenings(host) >= SmileDays - 1) sb.AppendLine(EveningsLine(host));
            if (Spawned && shine > 0 && shineDay >= Find.TickManager.TicksGame / Day) sb.AppendLine("Closed up properly: the next " + shine + (shine == 1 ? " review" : " reviews") + (Shining ? " today" : " at the next opening") + " gain half a star.");
            if (CornerOn) sb.AppendLine("The first seat is the regulars' corner.");
            if (DayOffToday) sb.AppendLine("Shut today: the bar's day off. Tomorrow's first " + (3 + doorNotes) + " diners will be seated at once" + (doorNotes > 0 ? " (" + doorNotes + (doorNotes == 1 ? " note" : " notes") + " left under the door)." : "."));
            if (musician != null && BarProgress.ShamisenRank(this) >= 0 && !Tuned) sb.AppendLine("The bar's shamisen has not been tuned today: it plays a grade worse until the musician tunes it.");
            if (musician != null) sb.AppendLine("Musician: " + musician.LabelShort + (MusicNow ? " (playing " + (BarProgress.ShamisenRank(this) < 0 ? "a battered shamisen of their own" : "the bar's shamisen, " + ((QualityCategory)BarProgress.ShamisenRank(this)).GetLabel()) + ": diners wait " + MusicPct + "% longer)" : " (plays from " + MusicFrom + "h while somebody is seated)") + ". Tips for the playing: " + musicTips + " silver.");
            if (apprentice != null) sb.AppendLine(covering ? host.LabelShort + " is standing in for " + apprentice.LabelShort + "." : "Apprentice: " + apprentice.LabelShort + ".");
            int dishes = 0;
            if (Spawned) { List<Thing> stock = Stock(); for (int i = 0; i < stock.Count; i++) dishes += stock[i].stackCount; }
            sb.AppendLine("Dishes in stock: " + dishes + (dishes == 0 ? " (keep dishes within the ring)" : ""));
            try { if (Spawned) sb.AppendLine(RoomLine()); } catch (Exception) { }
            if (LineageLine() != null) sb.AppendLine(LineageLine() + (nextMaster > 0 && teacher != null && teacher != host ? " The master visits in " + (Mathf.Max(0, nextMaster - Find.TickManager.TicksGame) / (float)Day).ToString("0.#") + " days." : ""));
            if (BarProgress.HerbShelfNear(this))
            {
                bool warm = BarProgress.HerbShelfWarm(this);
                if (!warm) sb.AppendLine("The herb shelf is frozen and gives nothing: stand it indoors, in a room kept above freezing.");
                else if (!HerbsWatered) sb.AppendLine("The herbs on the shelf have drooped: they are watered when the bar is open with its host about.");
                else if (Map.mapTemperature.OutdoorTemp < 0f) sb.AppendLine("It is freezing out, and the herbs are kept warm indoors: a sprig still goes on every plate.");
            }
            if (lateOn && !BarProgress.LanternNear(this)) sb.AppendLine("The late shift has no lantern to be found by: half the night owls stay in bed. Put a bar lantern by the bar.");
            if (returnUntil >= 0) sb.AppendLine("Asked to return the master's visit: a dish its host cooked, set in the teacher's bar's ring, within " + (Mathf.Max(0, returnUntil - Find.TickManager.TicksGame) / 60000f).ToString("0.#") + " days.");
            if (BarProgress.CakeStandNear(this)) sb.AppendLine(InReach(CakeName) != null ? "A pressed cake is on the stand" + (weddingStage >= 1 ? ", for the wedding." : ".") : "The cake stand is empty.");
            if (patronFish != null && !patronName.NullOrEmpty() && Find.TickManager.TicksGame <= patronFishUntil) sb.AppendLine(patronName + " asked after the " + patronFish.label + ": " + patronFishN + " of 5 plates, " + ((patronFishUntil - Find.TickManager.TicksGame) / (float)Day).ToString("0.#") + " days left.");
            if (patronFriendUntil > Find.TickManager.TicksGame && !patronName.NullOrEmpty()) sb.AppendLine("A friend of " + patronName + " is expected: the next diner of means.");
            if (ScreenNear()) sb.AppendLine("The painted screen hides the kitchen" + (DirtSeen() >= 6 ? ": " + DirtSeen() + " pieces of filth behind it that the diners do not see" + (screenHidDay == GenDate.DaysPassed && screenHid > 0 ? " (" + screenHid + (screenHid == 1 ? " plate" : " plates") + " spared today)" : "") + ". The inspector will." : "."));
            else if (DirtSeen() >= 6) sb.AppendLine("The floor is dirty where diners can see it (" + DirtSeen() + " pieces of filth in the ring): half a star off every plate until it is under six.");
            if (tallyDay == GenDate.DaysPassed && tallyA != null && tallyB != null && tallyHost + tallySecond > 0) sb.AppendLine("Today's tally: " + tallyA.LabelShort + " " + tallyHost + ", " + tallyB.LabelShort + " " + tallySecond + ".");
            if (branchOf != null && branchOf.Spawned) sb.AppendLine("A branch of " + branchOf.Label + ".");
            else
            {
                List<Building_SushiBar> mine = Branches();
                if (mine.Count > 0)
                {
                    string names = "";
                    for (int i = 0; i < mine.Count; i++) names += (i > 0 ? ", " : "") + mine[i].Label;
                    sb.AppendLine((mine.Count == 1 ? "Branch: " : "Branches: ") + names + ".");
                }
            }
            if (reopenDay == GenDate.DaysPassed) sb.AppendLine(ReopenNow ? "Reopening night: the regulars are here to see the new room." : "Reopening night is this evening, from 17h.");
            if (toldStayed + toldLeft > 0) sb.AppendLine("Told the wait at the door: " + toldStayed + " stayed, " + toldLeft + " went without hard feelings.");
            if (queue.Count > 0) sb.AppendLine("Queue: " + queue.Count + " waiting for a seat. The last of them has about " + Mathf.CeilToInt(QueueWait(queue.Count - 1) / 41.67f) + " minutes to wait.");
            if (milestoneTold < MilestoneAt.Length) sb.AppendLine("The next mark is " + MilestoneAt[milestoneTold] + " plates served" + (milestoneTold > 0 ? " (beauty +" + (5 * milestoneTold) + " from marks passed)." : "."));
            else sb.AppendLine("Every mark in plates served is passed (beauty +" + (5 * milestoneTold) + ").");
            if (houseCups > 0) sb.AppendLine("The house's own bottle: " + houseCups + (houseCups == 1 ? " cup" : " cups") + " left, for five-star diners (they tip a fifth more).");
            if (candleDay == GenDate.DaysPassed) sb.AppendLine("A birthday candle was lit at the counter today: everyone else's plate is a quarter of a star better.");
            if (BarProgress.OldIronNear(this) != null) sb.AppendLine("An old iron hangs in sight of the bar: the whale's flesh is half a star better here, and the first diner of the day is told its story" + (ironDay == GenDate.DaysPassed ? " (told today)." : "."));
            if (LeviathanSea.WatchedToday(Map)) sb.AppendLine("The Devil Whale went by today and people came out to watch: seats fill half as fast again.");
            if (LeviathanSea.OmenOver(Map)) sb.AppendLine("A wail has been heard from the deep: diners are uneasy and wait half as long.");
            sb.AppendLine("Reputation: " + reputation.ToString("0") + " (" + Standing(reputation) + ")" + (reviews > 0 ? ", " + (starSum / reviews).ToString("0.0") + " stars over " + reviews + " reviews" : ""));
            sb.AppendLine("Served: " + served + ", walked out: " + walkouts + ", taken: " + earned + " silver");
if (BarProgress.FishOfDay != null)
            {
                string specimenNote = "";
                if (specimenDay == GenDate.DaysPassed) specimenNote = " (the specimen of the day has been served)";
                else
                {
                    Thing shown = SpecimenOfDay();
                    CompFishGrade shownGrade = shown == null ? null : shown.TryGetComp<CompFishGrade>();
                    if (shownGrade != null) specimenNote = " (specimen of the day in store: " + FishGrade.Words(shownGrade.grade, shownGrade.look) + "; the first to have it pays double)";
                }
                sb.AppendLine("Fish of the day: " + BarProgress.FishOfDay.label + specimenNote);
            }
            string seasonLine = Spawned ? BarProgress.SeasonLine(Map) : null;
            if (seasonLine != null) sb.AppendLine(seasonLine);
            if (house != null) sb.AppendLine("Dish of the house: " + house.label + ", streak " + houseStreak + " (+" + Mathf.RoundToInt((HouseFactor - 1f) * 100f) + "% on its price)");
            if (happyLength > 0) sb.AppendLine((HappyNow ? "HAPPY HOUR now: " : "Happy hour: ") + happyStart + "h to " + Mathf.Min(closeHour, happyStart + happyLength) + "h, prices at " + Mathf.RoundToInt(happyMarkup * 100f) + "%");
            if (markup != 1f || offMenu.Count > 0) sb.AppendLine("Menu: prices at " + Mathf.RoundToInt(markup * 100f) + "%" + (offMenu.Count > 0 ? ", " + offMenu.Count + " dishes off it" : ""));
            if (following != null && following.Count > 0) sb.AppendLine("Its own following: " + following.Count + (following.Count == 1 ? " diner" : " diners") + " who come here by choice" + (Eldest != null ? " (" + Eldest.LabelShort + " the longest)" : ""));
            if (TalkDish != null) sb.AppendLine("Talked about in town: the " + talkDef.label + ". Somebody will come for it.");
            if (tankFedDay >= 0 && Spawned && BarProgress.TankNear(this))
                sb.AppendLine(TankFed ? "The tank has been fed today (" + fedRun + " of 7 days running towards fat fish)." : TankStarved ? "The tank has not been fed for " + (GenDate.DaysPassed - tankFedDay) + " days: the fish are listless. It needs " + FeedScraps + " fish trimmings in the stock ring and a host."
                    : "The tank has not been fed today (" + FeedScraps + " fish trimmings from the stock ring, by the host, " + (feedHour >= 0 ? "at " + feedHour + "h, as a show for those seated)." : "when the bar is open)."));
            if (Sister != null) sb.AppendLine("Sister bar: " + Sister.Label + " (a full queue is sent over; followers are left be).");
            for (int i = 0; i < spoken.Count && i < spokenBy.Count; i++)
                if (spoken[i] != null && spokenBy[i] != null) sb.AppendLine("Spoken for in the tank: the " + spoken[i].def.label + ", for " + spokenBy[i].LabelShort + ".");
            if (cutRun >= 2) sb.AppendLine("Prices cut " + cutRun + " days running. If another bar here does the same for three days, the town will call it a price war.");
            if (!barName.NullOrEmpty() && ClosedWhy() != null) sb.AppendLine("Under the name: " + ClosedWhy() + ".");
            if (apologyHost != null) sb.AppendLine(apologyHost.LabelShort + " is away apologising in person: back in " + Mathf.Max(1, Mathf.CeilToInt((apologyUntil - Find.TickManager.TicksGame) / 2500f)) + " hours.");
            if (IllTalk) sb.AppendLine("A one-star review is being repeated in town: seats fill slower for " + Mathf.Max(1, Mathf.CeilToInt((illUntil - Find.TickManager.TicksGame) / 2500f)) + " more hours" + (illFaction != null ? " (a plate on the house for one of " + illFaction.Name + " would end it)." : "."));
            if (heldUntil > Find.TickManager.TicksGame) sb.AppendLine("A seat is being held for a party that booked." + (PartyRead ? " The host reads it: " + ReadWord + "." : ""));
            if (verdictDish != null && verdictDay == GenDate.DaysPassed && !verdictUsed && host != null) sb.AppendLine(host.LabelShort + " ate the " + verdictDish.label + " before service and can speak for it: half a star for the first diner given one.");
            if (BarProgress.SnackBowlNear(this))
            {
                Thing bowlStock = InReach(SnackName);
                sb.AppendLine("Snack bowl: " + (bowlStock == null ? "empty" : bowlStock.stackCount + (bowlStock.stackCount == 1 ? " portion" : " portions") + " in reach") + ". Offered down the queue " + bowlOffers + (bowlOffers == 1 ? " time." : " times."));
            }
            if (Spawned && BarProgress.SeasonIndex(Map) == 3) sb.AppendLine(BrazierWarm ? "The brazier is burning: diners seated out of doors do not mind the cold." : "The brazier is cold (a log of wood a day from the ring, by the host).");
            if (ChimeOn) sb.AppendLine("The wind chime is ringing: diners waiting are a fifth more patient this hour.");
            if (stolenCoin != null) sb.AppendLine("The framed coin was stolen: it will turn up with the next trader to come here.");
            if (GrownHere) sb.AppendLine(grownBy + "'s grown cat is in a basket on the counter: a quarter star on every plate tonight.");
            if (giftAt.IsValid && GiftLying() != null) sb.AppendLine("A dead rat lies on the floor, the cat's present: half a star off every plate until it is cleaned up.");
            if (boxSilver > 0) sb.AppendLine("In the strongbox: " + boxSilver + " silver (emptied at closing).");
            if (platesFled > 0) sb.AppendLine("Plates that got up and left: " + platesFled);
            if (pacedPlates + rushedPlates > 0) sb.AppendLine("Courses paced by the clock: " + pacedPlates + "; rushed: " + rushedPlates);
            if (menusSold > 0) sb.AppendLine("Tasting menus sold: " + menusSold + " (" + TastingMenuPrice + " silver each, up front)");
            if (snackDrinks > 0) sb.AppendLine("Drinks sold with bar snacks: " + snackDrinks + " (" + snackDrinkSilver + " silver).");
            if (wordFaction != null && wordDue >= 0) sb.AppendLine((wordFrom.NullOrEmpty() ? "A regular" : wordFrom) + " spoke of the bar at home: a party of " + wordFaction.Name + " may come tomorrow.");
            if (cornerTag != null) sb.AppendLine("The corner has a brass tag: " + cornerTag.LabelShort + " (" + tagVisits + (tagVisits == 1 ? " visit" : " visits") + " drawn by it).");
            if (BarProgress.CushionNear(this)) sb.AppendLine(CornerOn ? "The corner has its cushion (" + cushionSeconds + (cushionSeconds == 1 ? " second plate" : " second plates") + " so far)." : "A cushion is kept for the regulars' corner, but the corner is not being kept (see the menu).");
            if (BarProgress.RotaBoardNear(this)) sb.AppendLine(rota == 0 || apprentice == null ? "The rota board is blank: set a rota on the menu." : "The rota is on the door (" + favCame + (favCame == 1 ? " regular" : " regulars") + " drawn by it)." + (favGuest != null ? " " + favGuest.LabelShort + " is on the way." : ""));
            if (stoolSaves > 0 || BarProgress.StandbyStoolNear(this)) sb.AppendLine(BarProgress.StandbyStoolNear(this) ? "A folding stool stands by for a late party (" + stoolSaves + (stoolSaves == 1 ? " booking" : " bookings") + " saved)." : "The folding stool is gone (" + stoolSaves + " saved).");
            if (!houseSeat.NullOrEmpty()) sb.AppendLine("The last seat has a brass plate: " + houseSeat + (HouseSeatKept ? ". It is kept for them this evening." : "."));
            if (weddingStage == 1) sb.AppendLine("A wedding is booked: " + weddingGuests + " guests from " + BookHour + "h, and a legendary centrepiece.");
            else if (weddingStage == 2) sb.AppendLine("THE WEDDING: " + weddingServed + "/" + weddingGuests + " fed, centrepiece " + (weddingCake ? "served" : "not yet") + ".");
            if (!patronName.NullOrEmpty()) sb.AppendLine("Patron: " + patronName + " (" + patronEvenings + (patronEvenings == 1 ? " perfect evening" : " perfect evenings") + ")");
            if (LateShiftNow) sb.AppendLine("THE LATE SHIFT, until " + LateShiftEnd + "h: prices at 150%, a thin crowd");
            if (exportDef != null) sb.AppendLine("Export order: " + exportCount + " " + ExportWhat + " for " + (exportFaction == null ? "a buyer" : exportFaction.Name) + ", " + exportPay + " silver (" + (Mathf.Max(0, exportUntil - Find.TickManager.TicksGame) / (float)Day).ToString("0.#") + " days left)");
            if (wantDef != null)
            {
                int left = wantUntil - Find.TickManager.TicksGame;
                sb.AppendLine("Request: " + RequestLabel() + ", for " + wantReward + " silver more (" + (left / (float)Day).ToString("0.#") + " days left)");
            }
            if (banquetStage == 1) sb.AppendLine("A banquet is asked for: " + BanquetCourses(false) + ", " + banquetPer + " plates of each, for " + banquetPay + " silver. Accept or decline.");
            else if (banquetStage == 2) sb.AppendLine("Banquet booked, in " + (Mathf.Max(0, banquetAt - Find.TickManager.TicksGame) / (float)Day).ToString("0.#") + " days: " + BanquetCourses(false) + ", " + banquetPer + " plates of each.");
            else if (banquetStage == 3) sb.AppendLine("THE BANQUET: " + BanquetCourses(true) + ".");
            if (banquetStage >= 1 && banquetFish != null) sb.AppendLine("The magnate asks for " + banquetFish.label + (banquetStage == 3 ? ": " + banquetFishPlates + "/" + banquetPer + " plates" : ", " + banquetPer + " plates of it"));
            if (banquetStage >= 1 && banquetDrinks) sb.AppendLine("The magnate asks for a drink with every plate" + (banquetStage == 3 ? ": " + banquetDry + " without so far" : ""));
            sb.AppendLine("Seats: " + SeatedCount() + " of " + SeatCount + " have a stool" + (BarProgress.LanternNear(this) ? ", lantern" : "") + (BarProgress.TankNear(this) ? ", fish tank" : ""));
            string next = BarProgress.NextLine();
            if (next != null) sb.AppendLine(next);
            for (int i = 0; i < seats.Count; i++)
                if (seats[i] != null) sb.AppendLine("At the bar: " + seats[i].LabelShort + " (" + (Critic.Is(seats[i]) ? "THE CRITIC, " : "") + (Regulars.Is(seats[i]) ? "a regular, " : "") + Diners.Describe(seats[i]) + (PointedAt(seats[i]) == null ? "" : ", pointed at the " + PointedAt(seats[i]).label) + ")");
            if (queue.Count > 0) sb.AppendLine("Queueing for a seat: " + queue.Count);
            if (Spawned && soldOutDay == GenLocalDate.DayOfYear(Map)) sb.AppendLine("Sold out today (reputation +1.5).");
            if (Spawned && pourSake && HotSake) sb.AppendLine("Winter, and a fire in the ring: the sake is warmed. Waits count a quarter shorter and nobody makes a scene.");
            Building_TrophyBoard trophy = BarProgress.TrophyNear(this);
            if (trophy != null) sb.AppendLine("On the trophy board: " + trophy.What + ". Good plates lift the bar's name a little more.");
            if (goldSeatNames != null && goldSeatNames.Count > 0) sb.AppendLine("Seats with a brass plate: " + string.Join(", ", goldSeatNames.ToArray()));
            if (Rattled) sb.AppendLine("The host " + (rattledWhy.NullOrEmpty() ? "had a bad day" : rattledWhy) + " today and is rattled: the first long wait tonight costs half a star more. A cup of tea before opening would settle them.");
            if (Collected) sb.AppendLine("The host has had their tea and is collected: the first long wait tonight costs no stars.");
            if (Spawned && steadyCook != null && steadyDay == GenDate.DaysPassed && !steadyUsed) sb.AppendLine(steadyCook.LabelShort + " has had tea and is collected: their first dish today cannot come out below good.");
            if (Spawned && keepMatcha && InReach(MatchaName) != null) sb.AppendLine("The matcha is kept for the tea ceremony: raw dishes are not dusted with it.");
            if (Spawned && teaCeremony && InReach(TeaSetName) != null) sb.AppendLine(SetQuality(InReach(TeaSetName)) >= (int)QualityCategory.Excellent ? "Jade tea set of rare workmanship in reach: the tea ceremony is worth two stars." : "Jade tea set in reach: the tea ceremony is worth a star and a half (two, were the set excellent or better).");
            if (Spawned && BarProgress.ScrollNear(this)) sb.AppendLine("The scroll of names is in sight: every diner starts half a star up.");
            if (Spawned && BarProgress.NorenNear(this)) sb.AppendLine(NorenUp ? "Noren hung: the first " + (NorenGrace / 60) + " seconds of every diner's wait do not count." : "Noren inside: it is hung when the counter is set out at opening, and does nothing until then.");
            if (Spawned && soldStreak >= 2 && soldOutDay >= 0 && (soldOutDay == GenLocalDate.DayOfYear(Map) || soldOutDay == (GenLocalDate.DayOfYear(Map) + 59) % 60))
                sb.AppendLine("Sold out " + soldStreak + " days running" + (soldStreak >= 3 ? ": the place you cannot get into (five at the door, one a magnate)." : " (three makes it the place you cannot get into)."));
            if (earlyStage == 2) sb.AppendLine("Queued early after yesterday's sell-out: " + earlySeated + " of " + earlyCount + " seated (all within the first hour doubles it).");
            else if (earlyStage == 1) sb.AppendLine("Sold out: people will be at the door an hour before the next opening.");
            if (LimitOn && Spawned) sb.AppendLine("Limited run: " + limitDef.label + ", " + limitN + " a day at a quarter more (" + (LimitGone ? "gone for today" : LimitLeft + " left today") + ").");
            if (TwoSigns) sb.AppendLine("Two signboards: one shows the fish of the day and the other the dish of the house (8% more).");
            if (SignOfDay) sb.AppendLine("Signboard: shows the fish of the day, " + BarProgress.FishOfDay.label + ", while a dish of it is in stock.");
            if (house != null && BarProgress.SignNear(this)) sb.AppendLine("Signboard: shows the " + house.label + " (seats fill " + Mathf.RoundToInt((SignDraw - 1f) * 100f) + "% faster)");
            if (HotDay) sb.AppendLine("Over 30C today: diners want cold plates, and mind a stew or anything grilled.");
            if (heldBack > 0) sb.AppendLine("Old plates held back from the critic and magnates: " + heldBack + ".");
            if (flight || flightsSold > 0) sb.AppendLine("Tasting flights sold: " + flightsSold + (flight ? "" : " (not offered now)") + (pairings > 0 ? ", " + pairings + " of them paired with sake" : ""));
            try
            {
                // THE BAR POURS EVERYTHING
                var poured = new List<string>();
                for (int k = 0; k < BarDrinks.Count; k++) if (PouredOf(k) > 0) poured.Add(PouredOf(k) + " " + BarDrinks.Plural[k]);
                if (poured.Count > 0) sb.AppendLine("Poured: " + string.Join(", ", poured.ToArray()));
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drinks poured, inspect: " + e, 81223803); }
            if (setA != null && setB != null) sb.AppendLine("Set menu: " + setA.label + " and " + setB.label + (SetOfSeason ? ", THE SET OF THE SEASON: full price, taken twice as often (" : " at 90% (") + setsSold + " sold)");
            {
                BarWorld bw = BarWorld.Get;
                if (AnniversaryOn) sb.AppendLine("The bar's anniversary: half price by custom, and every review counts double." + (AnnivDish == null ? "" : annivPlateYear == GenLocalDate.Year(Map) ? " The house's first dish has been served." : " The house's first dish, " + AnnivDish.label + ", is asked for today (masterwork or better)."));
                if (bw != null && bw.birthday != null && bw.birthdayBar == this) sb.AppendLine("Birthday today: " + bw.birthday.LabelShort + (bw.birthday.Spawned ? " (here)" : " (expected from " + PartyHour + "h)"));
            }
            if (Spawned && nextInspection > 0 && reputation >= 30f)
            {
                int dirt, off;
                Faults(out dirt, out off);
                sb.AppendLine("Inspector in " + (Mathf.Max(0, nextInspection - Find.TickManager.TicksGame) / (float)Day).ToString("0.#") + " days. Now: " + dirt + " filth (3 forgiven), " + off + " spoiling." + (cleanNow ? " Clean bill held." : ""));
            }
            if (festivalStage == 1) sb.AppendLine("Festival night tonight, from " + FestivalHour + "h.");
            if (festivalStage == 2 && stallSold > 0) sb.AppendLine("The stall outside has sold " + stallSold + (stallSold == 1 ? " plate" : " plates") + " tonight (" + stallSilver + " silver).");
            if (festivalStage == 2) sb.AppendLine("FESTIVAL NIGHT (the dish: " + Diners.TasteLabel(FestivalStyle) + ", counted twice): " + festivalPlates + " plates, " + (festivalPlates > 0 ? (festivalStars / festivalPlates).ToString("0.0") : "no") + " stars on average (4 plates and 4.5 for fireworks)");
            if (Regulars.Bottles() > 0) sb.AppendLine("Bottles kept behind the bar for regulars: " + Regulars.Bottles());
            if (Spawned && BarProgress.ShelfBottlesNear(this) >= Building_BottleShelf.Following) sb.AppendLine("Bottle shelf: the place has a following, and seats fill 10% faster.");
            if (Spawned && BarProgress.CaseRank(this) > 0) sb.AppendLine("A plate on show in the display case: seats fill " + (BarProgress.CaseRank(this) * 3) + "% faster.");
            if (Spawned && LuckyDraw > 1f) sb.AppendLine("Lucky cat: seats fill " + Mathf.RoundToInt((LuckyDraw - 1f) * 100f) + "% faster" + (LuckyDraw > 1.15f ? " (doubled by the living one)" : " (a living cat would double it)"));
            if (Spawned && BarProgress.MopBucketNear(this)) sb.AppendLine("Mop and bucket: closing up takes half as long, and the ring is mopped as the bar works.");
            if (cat != null && BarProgress.CatBowlNear(this)) sb.AppendLine(MouserOn ? "The cat is fed and mousing: food in the ring keeps a tenth longer, and the inspector overlooks one piece of filth." : "The cat's bowl is empty (one fish trimming a day from the ring, by the host).");
            if (WornNow) sb.AppendLine(wornWho.LabelShort + " is worn out by yesterday's rushing: the first plate will be slow.");
            if (JourneymanOn) sb.AppendLine(journeyman.LabelShort + " is a host in their own right (" + SoloPlates + " plates served alone).");
            else if (soloPlates > 0 && soloFor != null && (soloFor == apprentice || (covering && soloFor == host))) sb.AppendLine(soloFor.LabelShort + " has served " + soloPlates + " of " + SoloPlates + " plates alone.");
            if (sweeps > 0 && apprentice != null) sb.AppendLine("The apprentice closes up: " + sweeps + (sweeps == 1 ? " night" : " nights") + " so far.");
            if (hangPawn != null) sb.AppendLine(hangPawn.LabelShort + " wants a stew the morning after the lock-in: " + (HasStew() ? "there is one in reach." : "none in reach."));
            if (kittens > 0) sb.AppendLine("Kittens in the box behind the bar: " + kittens + " (a gold-card regular who eats well will ask for one).");
            if (cat != null) sb.AppendLine("The bar's cat: " + cat.LabelShort + (CatNear ? " (near; one diner in four is charmed)" : " (away)"));
            if (bookings > 0) sb.AppendLine("Booked for this evening (from " + BookHour + "h): " + bookings + (bookings == 1 ? " seat" : " seats") + (bookName.NullOrEmpty() ? "" : ", the " + bookName + " party" + (bookWish > 0 ? ", who asked for " + WishLabel(bookWish) : "")));
            int tabs = Regulars.TabTotal();
            if (runTabs || tabs > 0) sb.AppendLine("Regulars' tabs: " + tabs + " silver owed" + (runTabs ? (carryTabs ? " (carrying, a tenth a season)" : "") : " (no new tabs)"));
            Pawn plant = Rival.Spotted(this);
            if (plant != null) sb.AppendLine("Something is off about " + plant.LabelShort + ": they are making notes and have not looked at the menu.");
            string regs = Regulars.Names();
            if (regs != null) sb.AppendLine("Regulars: " + regs);
            if (lastReviews.Count > 0) sb.AppendLine("Last review: " + lastReviews[lastReviews.Count - 1]);
            return sb.ToString().TrimEndNewlines();
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer) yield break;
            if (openIcon == null) openIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/BarOpen", false) ?? BaseContent.BadTex;
            if (hostIcon == null) hostIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/BarHost", false) ?? BaseContent.BadTex;
            if (familyIcon == null) familyIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/StaffMeal", false) ?? BaseContent.BadTex;
            if (houseCups <= 0 && BarProgress.ShelfNear(this))
            {
                yield return new Command_Action
                {
                    defaultLabel = "Set aside a house bottle",
                    defaultDesc = "Take one bottle of sake from the bar's stock and stand it on the shelf as the house's own. A diner who gives five stars is poured a cup from it and tips a fifth more. Ten cups to the bottle.",
                    icon = familyIcon,
                    action = delegate { SetHouseBottle(); }
                };
            }
            if (Spawned && BarProgress.TankNear(this))
            {
                // FEEDING AS A SHOW
                yield return new Command_Action
                {
                    defaultLabel = feedHour >= 0 ? "Feeding hour: " + feedHour + "h" : "Feeding hour: none",
                    defaultDesc = "Set the hour the host feeds the tank. With an hour set, the diners seated then watch the fish come up (a good memory, and half a star), and a visiting child is let to throw the food in. With none, the tank is fed as soon as the bar is open.",
                    icon = hostIcon,
                    action = delegate
                    {
                        var opts = new List<FloatMenuOption>();
                        opts.Add(new FloatMenuOption("None (as soon as the bar is open)", delegate { feedHour = -1; }));
                        for (int h = openHour; h < closeHour; h++)
                        {
                            int hh = h;
                            opts.Add(new FloatMenuOption(hh + "h", delegate { feedHour = hh; }));
                        }
                        Find.WindowStack.Add(new FloatMenu(opts));
                    }
                };
            }
            if (IllTalk && host != null && apologyHost == null)
            {
                // AN APOLOGY IN PERSON
                yield return new Command_Action
                {
                    defaultLabel = "Send the host to apologise",
                    defaultDesc = host.LabelShort + " goes to say sorry in person for the plate that is being talked of. The bad talk ends at once, but the bar has no host for half a day (an apprentice covers if there is one).",
                    icon = familyIcon,
                    action = delegate { Apologise(); }
                };
            }
            if (Rival.PoachBackReady(this))
            {
                yield return new Command_Action
                {
                    defaultLabel = "Poach their cook",
                    defaultDesc = Rival.Name() + " is losing the feud, and its cook knows it. For " + Rival.PoachBackSilver + " silver (lying unforbidden on this map) a skilled cook of theirs comes over and works here for " + Rival.GuestCookDays + " days as one of the colony, then goes home. The rival loses standing for it. Once a feud.",
                    icon = familyIcon,
                    action = delegate { Rival.PoachBack(this); }
                };
            }
            if (CardReady)
            {
                BarWorld cardWorld = BarWorld.Get;
                yield return new Command_Action
                {
                    defaultLabel = "Send a card",
                    defaultDesc = cardWorld.missed.LabelShort + "'s birthday went by without their plate. Send them a card and a plate from the stock by pod (" + CardSilver + " silver; their usual is sent if the bar has it). They come back within a few days and the missed birthday is forgiven. " + Mathf.Max(0, 7 - (GenDate.DaysPassed - cardWorld.missedDay)) + " days left to send it.",
                    icon = familyIcon,
                    action = delegate { SendCard(); }
                };
            }
            if (OutingReady)
            {
                if (outingIcon == null) outingIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/StaffOuting", false) ?? BaseContent.BadTex;
                yield return new Command_Action
                {
                    defaultLabel = "Staff outing",
                    defaultDesc = "It is the bar's day off. Send the host and the apprentice fishing together: recreation and a good memory for both now, and in four hours their catch is set down at the bar. That fish is tomorrow's fish of the day, and a dish made of it tips double and a quarter. They are not walked to the water; it is taken as done.",
                    icon = outingIcon,
                    action = delegate { Outing(); }
                };
            }
            if (inspectionWarned && CloseDef != null)
            {
                if (scrubIcon == null) scrubIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/ScrubDown", false) ?? BaseContent.BadTex;
                yield return new Command_Action
                {
                    defaultLabel = "Scrub down",
                    defaultDesc = "The inspector is expected. Send the host, or the apprentice if the host is not free, to scrub the bar's ring now: every piece of filth in it is cleared. Food going off in the ring still has to be carried out.",
                    icon = scrubIcon,
                    action = delegate { ScrubNow(); }
                };
                yield return new Command_Action
                {
                    defaultLabel = "Clear the ring",
                    defaultDesc = "The inspector is expected. Have the nearest free hauler carry every stack of food going off in the bar's ring to a stockpile outside it. Nothing is forbidden or thrown away; stacks no outside stockpile takes are left, and you are told how many.",
                    icon = scrubIcon,
                    action = delegate
                    {
                        try { ClearRing(); }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] clearing the ring: " + e, 81223604); }
                    }
                };
            }
            yield return new Command_Toggle
            {
                defaultLabel = "Family meal",
                defaultDesc = "In the hour before the bar opens (" + (openHour - 1) + "h), the host and the apprentice are sent to eat a staff meal from the stock ring. A host who has eaten one is fed by the house and serves a third faster. When both eat, both remember it gladly. Keep staff meals within the ring.",
                icon = familyIcon,
                isActive = () => familyMeal,
                toggleAction = delegate { familyMeal = !familyMeal; }
            };
            yield return new Command_Toggle
            {
                defaultLabel = "Open",
                defaultDesc = "While the bar is open, from " + openHour + "h to " + closeHour + "h, visitors, traders and caravan people come and sit at it, and its host is called over to serve them from the dishes lying within the ring. They pay in silver, tip for a good dish, and leave a review that moves the bar's reputation.",
                icon = openIcon,
                isActive = () => open,
                toggleAction = delegate { open = !open; }
            };
            if (setCondiments)
                yield return new Command_Toggle
                {
                    defaultLabel = "Tasting plates on the house",
                    defaultDesc = "A regular or the critic who is given a tasting plate while they wait is not charged for it. They say so in the review and think a quarter star the better of the place. The sides on the plate are still used up. Everyone else pays six silver as before.",
                    icon = hostIcon ?? BaseContent.BadTex,
                    isActive = delegate { return tastingFree; },
                    toggleAction = delegate { tastingFree = !tastingFree; }
                };
            if (SeatCount >= 5 && apprentice != null)
                yield return new Command_Toggle
                {
                    defaultLabel = "Second host",
                    defaultDesc = "The apprentice serves beside the host, at a post two cells along the bar. With both there the seats fill half as fast again, and every other plate counts as the apprentice's in the tips jar. Both are kept from other work while there are diners. Not on the late shift.",
                    icon = hostIcon ?? BaseContent.BadTex,
                    isActive = delegate { return twoHosts; },
                    toggleAction = delegate { twoHosts = !twoHosts; }
                };
            if (SeatCount >= 5 && apprentice != null)
                yield return new Command_Action
                {
                    defaultLabel = postPicked ? "Second post: picked" : "Second post",
                    defaultDesc = "Choose where the second host stands. Click a cell that can be stood on, within four cells of the host's post, and not a seat. Left alone, the post is two cells along the bar from the host's. The post in use is edged in pale blue while the bar is selected.",
                    icon = hostIcon ?? BaseContent.BadTex,
                    action = delegate
                    {
                        var opts = new List<FloatMenuOption>();
                        opts.Add(new FloatMenuOption("Pick a cell", delegate
                        {
                            var tp = new TargetingParameters();
                            tp.canTargetLocations = true; tp.canTargetPawns = false; tp.canTargetBuildings = false; tp.canTargetItems = false;
                            tp.validator = delegate(TargetInfo t) { return t.Map == Map && PostOk(t.Cell); };
                            Find.Targeter.BeginTargeting(tp, delegate(LocalTargetInfo t)
                            {
                                if (!PostOk(t.Cell)) { Messages.Message("The second host cannot stand there: it must be standable, within four cells of the host's post, and not a seat.", MessageTypeDefOf.RejectInput, false); return; }
                                postPick = t.Cell; postPicked = true;
                            });
                        }));
                        if (postPicked) opts.Add(new FloatMenuOption("Back to the usual place", delegate { postPicked = false; }));
                        Find.WindowStack.Add(new FloatMenu(opts));
                    }
                };
            List<Building_SushiBar> olderBars = OlderBars();
            if (olderBars.Count > 0)
                yield return new Command_Action
                {
                    defaultLabel = "Move the house here",
                    defaultDesc = "This bar has served nobody yet. It can take over a bar on this map that has: its name, host, reputation, reviews, ledger and menu all come here, and the old bar is taken down (what it was built of is given back). The old bar must be empty. It cannot be undone.",
                    icon = nameIcon ?? BaseContent.BadTex,
                    action = delegate
                    {
                        var opts = new List<FloatMenuOption>();
                        List<Building_SushiBar> from = OlderBars();
                        for (int i = 0; i < from.Count; i++)
                        {
                            Building_SushiBar old = from[i];
                            opts.Add(new FloatMenuOption(old.Label + " (reputation " + old.reputation.ToString("0") + ", " + old.served + " plates served)", delegate
                            {
                                Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("Move the house from " + old.Label + " to this bar? The old bar is taken down and this one carries on as it. This cannot be undone.", delegate
                                {
                                    try { MoveHouseFrom(old); }
                                    catch (Exception e) { Log.Error("[Open Seas] moving the house: " + e); }
                                }, true));
                            }));
                        }
                        if (opts.Count > 0) Find.WindowStack.Add(new FloatMenu(opts));
                    }
                };
            if (olderBars.Count > 0 && branchOf == null)
                yield return new Command_Action
                {
                    defaultLabel = "Open as a branch",
                    defaultDesc = "This bar has served nobody yet. It can open as a branch of a bar on this map that has: it takes that bar's name with a word added (harbour if it stands by water, else east, west, north or south of the first), and starts with half its reputation. The first bar stays as it is. The branch keeps its own book and needs its own host.",
                    icon = nameIcon ?? BaseContent.BadTex,
                    action = delegate
                    {
                        var opts = new List<FloatMenuOption>();
                        List<Building_SushiBar> from = OlderBars();
                        for (int i = 0; i < from.Count; i++)
                        {
                            Building_SushiBar first = from[i];
                            if (first.branchOf != null) continue;
                            opts.Add(new FloatMenuOption(first.Label + " (reputation " + first.reputation.ToString("0") + "; the branch starts at " + (first.reputation * 0.5f).ToString("0") + ")", delegate
                            {
                                try { BranchFrom(first); }
                                catch (Exception e) { Log.Error("[Open Seas] opening a branch: " + e); }
                            }));
                        }
                        if (opts.Count == 0) opts.Add(new FloatMenuOption("No bar here can take a branch (a branch cannot have one of its own)", null));
                        Find.WindowStack.Add(new FloatMenu(opts));
                    }
                };
            yield return new Command_Action
            {
                defaultLabel = host == null ? "Pick a host" : "Host: " + host.LabelShort,
                defaultDesc = "The colonist who serves at this bar. They go on with their own work and are called to the bar when somebody sits down. Diners like a host who is good with people (Social 8, better still 14).",
                icon = hostIcon,
                action = delegate { PickHost(); }
            };
            if (host != null)
                yield return new Command_Action
                {
                    defaultLabel = apprentice == null ? "Pick an apprentice" : (covering ? "Standing in for: " : "Apprentice: ") + apprentice.LabelShort,
                    defaultDesc = "A second colonist for this bar. They take it over whenever the host cannot serve - asleep, drafted, hurt, away - and hand it back afterwards, and they learn a little Social from every plate the host serves.",
                    icon = hostIcon,
                    action = delegate { PickApprentice(); }
                };
            yield return new Command_Action
            {
                defaultLabel = musician == null ? "Pick a musician" : "Musician: " + musician.LabelShort,
                defaultDesc = "A colonist with a passion for art, to play at this bar of an evening. From " + MusicFrom + "h, while somebody is seated, they stand by the bar and play: diners wait longer without minding (15% on the musician's own battered shamisen, 15% to 50% on a shamisen built on a stand by the bar, by its quality), each tipped plate brings two silver more, and the musician learns a little Artistic.",
                icon = hostIcon,
                action = delegate { PickMusician(); }
            };
            if (StandByDef != null && (host != null || apprentice != null || musician != null))
            {
                var standBy = new Command_Action
                {
                    defaultLabel = "Stand by",
                    defaultDesc = "Send the host, the apprentice and the musician to their places now, to wait for the next diners. Diners who find the host already waiting at the counter, and the staff in their places, think better of the bar. Any other colonist can be sent too: select them and right-click the bar.",
                    icon = hostIcon,
                    action = delegate { StaffStandBy(); }
                };
                if (!open) standBy.Disable("The bar is closed.");
                else if (AnySeated) standBy.Disable("Diners are already seated.");
                yield return standBy;
            }
            if (menuIcon == null) menuIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/BarMenu", false) ?? BaseContent.BadTex;
            yield return new Command_Action
            {
                defaultLabel = "Menu",
                defaultDesc = "Choose which dishes this bar offers and what it charges. A dish taken off the menu is left in the stock. Dear plates earn more and are reviewed worse; cheap ones the other way.",
                icon = menuIcon,
                action = delegate { Find.WindowStack.Add(new Dialog_BarMenu(this)); }
            };
            yield return new Command_Action
            {
                defaultLabel = "Hours: " + openHour + "h-" + closeHour + "h",
                defaultDesc = "Choose when the bar opens and shuts. Opening before 12h brings the lunch crowd (fuller, 85% prices); staying open past 22h brings the late crowd (quieter, 125% prices).",
                icon = BarStyle.ClockIcon,
                action = delegate { Find.WindowStack.Add(new Dialog_BarHours(this)); }
            };
            if (ledgerIcon == null) ledgerIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/BarLedger", false) ?? BaseContent.BadTex;
            if (heldUntil > Find.TickManager.TicksGame)
                yield return new Command_Action
                {
                    defaultLabel = "Give the held seat away",
                    defaultDesc = (PartyRead ? "THE HOST'S READ: " + ReadWord + ".\n\n" : "") + "A seat is being held for a party that booked and has not come. Give it to whoever is first in the queue. If the party never comes, the seat has earned for the hour. If they are only late, they find it gone: the booking is lost and they leave a one-star review that counts double. There are " + queue.Count + " in the queue.",
                    icon = ledgerIcon,
                    action = delegate { GiveHeldSeat(); }
                };
            yield return new Command_Action
            {
                defaultLabel = "Booking book",
                defaultDesc = "Tonight's and the coming days' bookings in one place: seats booked by name, weddings, banquets, the festival, birthdays and anniversaries, with what each has asked for and whether the stock would answer it.",
                icon = ledgerIcon,
                action = delegate { Find.WindowStack.Add(new Dialog_BookingBook(this)); }
            };
            yield return new Command_Action
            {
                defaultLabel = "Ledger",
                defaultDesc = "The bar's book: takings by day, what has sold, which tastes diners asked for and which went unmet, and the last twenty reviews in full.",
                icon = ledgerIcon,
                action = delegate { Find.WindowStack.Add(new Dialog_BarLedger(this)); }
            };
            int owedHere = 0;
            try { owedHere = Regulars.TabHere(Map); } catch (Exception) { }
            if (owedHere > 0)
            {
                if (tabsIcon == null) tabsIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/BarTabs", false) ?? BaseContent.BadTex;
                yield return new Command_Action
                {
                    defaultLabel = "Call in the tabs",
                    defaultDesc = "The regulars now on this map owe " + owedHere + " silver between them. Ask for it and each pays at once, without the fifth more they add when they settle of their own accord. One in five will take offence and stop being a regular.",
                    icon = tabsIcon,
                    action = delegate { Regulars.CallIn(this); }
                };
            }
            if (exportDef != null)
            {
                if (exportIcon == null) exportIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/BarExport", false) ?? BaseContent.BadTex;
                int ready = ExportReady();
                var send = new Command_Action
                {
                    defaultLabel = cratePacked ? "Send for the crate" : "Send the order",
                    defaultDesc = (exportFaction == null ? "A buyer" : exportFaction.Name) + " has ordered " + exportCount + " " + exportDef.label + " for " + exportPay + " silver. " + ready + " are within the bar's stock ring now. " + (Mathf.Max(0, exportUntil - Find.TickManager.TicksGame) / (float)Day).ToString("0.#") + " days are left.",
                    icon = exportIcon,
                    action = delegate
                    {
                        try { ShipExport(); }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] sending an export order: " + e, 81223437); }
                    }
                };
                if (!cratePacked && ready < exportCount) send.Disable("Only " + ready + " of " + exportCount + " " + ExportWhat + " are within the bar's stock ring.");
                yield return send;
            }
            if (nameIcon == null) nameIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/BarName", false) ?? BaseContent.BadTex;
            yield return new Command_Action
            {
                defaultLabel = "Rename",
                defaultDesc = "Give this bar a name of its own. Letters, reviews and the ledger use it.",
                icon = nameIcon,
                action = delegate { Find.WindowStack.Add(new Dialog_NameBar(this)); }
            };
            if (following != null && following.Count >= FansNeeded)
            {
                if (fansIcon == null) fansIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/FollowersNight", false) ?? BaseContent.BadTex;
                var fans = new Command_Action
                {
                    defaultLabel = "Followers' night",
                    defaultDesc = "Hold an evening for the bar's own following (" + following.Count + " of them). Until the day is over they are seated before almost anybody, a follower's tip is doubled, and the first of them to give four and a half stars or more becomes a regular. Once a season.",
                    icon = fansIcon,
                    action = delegate
                    {
                        fansNightDay = GenDate.DaysPassed;
                        fansNightTick = Find.TickManager.TicksGame;
                        fansNightMade = false;
                        Messages.Message("Tonight is followers' night at " + Label + ": word has gone to the " + following.Count + " who come here by choice.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                    }
                };
                int since = fansNightTick < 0 ? FansEvery : Find.TickManager.TicksGame - fansNightTick;
                if (FansNight) fans.Disable("It is tonight.");
                else if (since < FansEvery) fans.Disable("Once a season: " + Mathf.CeilToInt((FansEvery - since) / 60000f) + " more days.");
                yield return fans;
            }
            List<int> unmet = Unmet();
            if (unmet.Count > 0)
            {
                if (orderIcon == null) orderIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/BarOrder", false) ?? BaseContent.BadTex;
                string wants = "";
                for (int i = 0; i < unmet.Count; i++) wants += (i > 0 ? ", " : "") + Diners.TasteLabel(unmet[i]);
                yield return new Command_Action
                {
                    defaultLabel = "Cook to order",
                    defaultDesc = "Diners are waiting for what the stock does not have: " + wants + ". This puts one dish for each of them at the top of the bills of the nearest counter or stove that can make it.",
                    icon = orderIcon,
                    action = delegate { CookToOrder(); }
                };
                if (HostAvailable)
                {
                    if (rushIcon == null) rushIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/BarRush", false) ?? BaseContent.BadTex;
                    yield return new Command_Action
                    {
                        defaultLabel = "Rush it",
                        defaultDesc = "Order the same dishes, and send " + host.LabelShort + " from the bar to cook them at once. Nobody is served while the host is away, so everyone at the bar waits. The host goes only if they can cook at that table and the fish is in reach.",
                        icon = rushIcon,
                        action = delegate
                        {
                            try { RushOrder(); }
                            catch (Exception e) { Log.ErrorOnce("[Open Seas] rushing an order: " + e, 81223432); }
                        }
                    };
                }
            }
            Pawn plant = Rival.Spotted(this);
            if (plant != null)
            {
                if (doorIcon == null) doorIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/BarDoor", false) ?? BaseContent.BadTex;
                yield return new Command_Action
                {
                    defaultLabel = "Show " + plant.LabelShort + " the door",
                    defaultDesc = host.LabelShort + " has seen this kind before: " + plant.LabelShort + " was sent by a rival bar to eat here and write a one-star review that counts as three. Send them off before the plate goes out and there is no review at all, and the other diners think the better of the bar.",
                    icon = doorIcon,
                    action = delegate { ShowTheDoor(plant); }
                };
            }
            if (banquetStage == 1)
            {
                if (yesIcon == null) yesIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/BanquetYes", false) ?? BaseContent.BadTex;
                if (noIcon == null) noIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/BanquetNo", false) ?? BaseContent.BadTex;
                string asked = "A magnate wants the bar for an evening: " + BanquetCourses(false) + ", " + banquetPer + " plates of each, from " + BanquetHour + "h on the second evening after you accept. " + banquetPay + " silver over the price of the plates if every course is served and the reviews average four stars; a heavy loss of reputation if not.";
                yield return new Command_Action
                {
                    defaultLabel = "Accept banquet",
                    defaultDesc = asked,
                    icon = yesIcon,
                    action = delegate { AcceptBanquet(); }
                };
                yield return new Command_Action
                {
                    defaultLabel = "Decline banquet",
                    defaultDesc = asked + "\n\nDeclining costs nothing.",
                    icon = noIcon,
                    action = delegate { DeclineBanquet(); }
                };
            }
        }

        // The style each seated, unserved diner wants and the stock cannot give them (one entry a diner).
        List<int> Unmet()
        {
            var list = new List<int>();
            if (!Spawned || BanquetOn) return list;
            List<Thing> stock = null;
            for (int i = 0; i < seats.Count; i++)
            {
                Pawn p = seats[i];
                if (p == null || !p.Spawned || p.jobs == null) continue;
                JobDriver_DineAtBar d = p.jobs.curDriver as JobDriver_DineAtBar;
                if (d == null || !d.Unserved) continue;
                int taste = Diners.Taste(p);
                if (taste == Diners.Any) continue;
                if (stock == null) stock = Stock();
                bool have = false;
                for (int k = 0; k < stock.Count; k++) if (Diners.StyleOf(stock[k].def) == taste) { have = true; break; }
                if (!have) list.Add(taste);
            }
            return list;
        }

        // THE DINNER BELL: a plate somebody is waiting for lies outside the ring; the host fetches it.
        int bellAt = -99999;
        // RUNNER: who fetches a plate at the bell. The apprentice, if there is one, awake and free on this map and not
        // already hauling or cooking; otherwise the host as before (if not already hauling or cooking).
        Pawn Runner()
        {
            Pawn a = apprentice;
            if (a != null && !a.Dead && a.Spawned && a.Map == Map && !a.Downed && !a.Drafted && !a.InMentalState && a.Awake()
                && a.CurJobDef != JobDefOf.HaulToCell && a.CurJobDef != JobDefOf.DoBill && !(a.needs != null && a.needs.food != null && a.needs.food.Starving))
                return a;
            if (host.CurJobDef == JobDefOf.HaulToCell || host.CurJobDef == JobDefOf.DoBill) return null;
            return host;
        }

        void DinnerBell()
        {
            if (!Spawned || !open || !HostAvailable) return;
            int now = Find.TickManager.TicksGame;
            if (now - bellAt < 600) return;
            Pawn runner = Runner();      // RUNNER: the apprentice fetches it if free, so the host stays at the counter
            if (runner == null) return;
            if (!BarProgress.DinnerBellNear(this)) return;
            List<int> unmet = Unmet();
            if (unmet.Count == 0) return;
            Map map = Map;
            Thing best = null;
            float bestD = 40f * 40f;
            List<Thing> all = map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver);
            for (int i = 0; i < all.Count; i++)
            {
                Thing t = all[i];
                if (t == null || !t.Spawned || !Dishes.IsDish(t.def) || t.def.defName == CakeName || offMenu.Contains(t.def)) continue;
                if (!unmet.Contains(Diners.StyleOf(t.def)) || t.IsForbidden(Faction.OfPlayer)) continue;
                float d = t.Position.DistanceToSquared(Position);
                if (d <= StockRadius * StockRadius || d >= bestD) continue;
                if (!runner.CanReserveAndReach(t, PathEndMode.ClosestTouch, Danger.Some)) continue;
                best = t; bestD = d;
            }
            if (best == null) return;
            IntVec3 put = IntVec3.Invalid;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(Position, 3.9f, true))
            {
                if (!c.InBounds(map) || !c.Standable(map) || c.GetFirstItem(map) != null) continue;
                if (!runner.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                put = c; break;
            }
            if (!put.IsValid) return;
            Job job = JobMaker.MakeJob(JobDefOf.HaulToCell, best, put);
            job.count = 1;
            job.haulMode = HaulMode.ToCellNonStorage;
            job.playerForced = true;
            if (!runner.jobs.TryTakeOrderedJob(job, JobTag.Misc)) return;
            bellAt = now;
            try { RangFor(best); }      // RUNG TOO OFTEN
            catch (Exception e) { Log.ErrorOnce("[Open Seas] rung too often: " + e, 81223838); }
            Sound("OS_Bar_HandBell");
            MoteMaker.ThrowText(best.DrawPos, map, "Order up!", new Color(1f, 0.9f, 0.5f), 3.5f);
            MoteMaker.ThrowText(runner.DrawPos, map, runner == host ? "Coming" : "Running for it", new Color(0.9f, 0.9f, 0.9f), 3.5f);
        }

        void RushOrder()
        {
            orderedAt = null;
            CookToOrder();
            Building_WorkTable table = orderedAt;
            if (table == null || !HostAvailable) return;
            Job job = null;
            foreach (WorkGiverDef wg in DefDatabase<WorkGiverDef>.AllDefsListForReading)
            {
                if (wg == null || wg.fixedBillGiverDefs == null || !wg.fixedBillGiverDefs.Contains(table.def)) continue;
                WorkGiver_Scanner scanner = wg.Worker as WorkGiver_Scanner;
                if (scanner == null) continue;
                if (wg.workType != null && host.WorkTypeIsDisabled(wg.workType)) continue;
                job = scanner.JobOnThing(host, table, true);
                if (job != null) break;
            }
            if (job == null)
            {
                Messages.Message(host.LabelShort + " cannot cook that at the " + table.LabelShort + " now: they are not able to, or what it needs is not in reach. The order stands for the cooks.", new LookTargets(table), MessageTypeDefOf.RejectInput, false);
                return;
            }
            job.playerForced = true;
            host.jobs.TryTakeOrderedJob(job, JobTag.Misc);
            rusher = host; rushedAt = Find.TickManager.TicksGame;
            try { CountRush(host); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] rush fatigue: " + e, 81223670); }
            if (!covering && apprentice != null && Fit(apprentice, Map))
            {
                Pawn cook = host; host = apprentice; apprentice = cook; covering = true; secondHands = true;
                Messages.Message(cook.LabelShort + " has left " + Label + " to cook the order. " + host.LabelShort + " serves in their place, more slowly, and learns the faster for it.", new LookTargets(cook), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            Messages.Message(host.LabelShort + " has left " + Label + " to cook the order. Nobody is served until they are back.", new LookTargets(host), MessageTypeDefOf.NeutralEvent, false);
        }

        void CookToOrder()
        {
            List<int> unmet = Unmet();
            int placed = 0;
            string where = null;
            for (int i = 0; i < unmet.Count; i++)
            {
                try
                {
                    Building_WorkTable table;
                    RecipeDef recipe = RecipeFor(unmet[i], out table);
                    if (recipe == null || table == null) continue;
                    Bill_Production bill = null;
                    for (int k = 0; k < table.billStack.Count; k++)
                    {
                        Bill_Production b = table.billStack[k] as Bill_Production;
                        if (b != null && b.recipe == recipe && b.repeatMode == BillRepeatModeDefOf.RepeatCount && !b.suspended) { bill = b; break; }
                    }
                    bool oursNew = bill == null;
                    if (bill != null) bill.repeatCount++;
                    else
                    {
                        bill = recipe.MakeNewBill() as Bill_Production;
                        if (bill == null) continue;
                        bill.repeatMode = BillRepeatModeDefOf.RepeatCount;
                        bill.repeatCount = 1;
                        table.billStack.AddBill(bill);
                    }
                    NoteOrder(bill, oursNew);       // TIDY ORDERS
                    int at = table.billStack.IndexOf(bill);
                    if (at > 0) table.billStack.Reorder(bill, -at);
                    placed++;
                    orderedAt = table;
                    where = table.LabelShort;
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] cooking to order: " + e, 81223398); }
            }
            if (placed > 0) Messages.Message(placed + (placed == 1 ? " dish has" : " dishes have") + " been ordered for " + Label + (placed == 1 ? " at the " + where : "") + ".", new LookTargets(this), MessageTypeDefOf.TaskCompletion, false);
            else Messages.Message("No counter or stove on this map can make what they are waiting for.", new LookTargets(this), MessageTypeDefOf.RejectInput, false);
        }

        // TRIMMINGS ON ORDER: the trimmings the map's open bills want, when the map has too few; null otherwise.
        public static string TrimmingsLine(Map map)
        {
            if (map == null) return null;
            bool ordering = false;
            foreach (Building_SushiBar b in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                if (b != null && b.standing > 0) { ordering = true; break; }
            if (!ordering) return null;
            ThingDef scraps = DefDatabase<ThingDef>.GetNamedSilentFail(Cooking.ScrapsName);
            if (scraps == null) return null;
            int need = 0, bills = 0;
            foreach (Building_WorkTable table in map.listerBuildings.AllBuildingsColonistOfClass<Building_WorkTable>())
            {
                if (table == null || table.billStack == null) continue;
                for (int k = 0; k < table.billStack.Count; k++)
                {
                    Bill_Production bill = table.billStack[k] as Bill_Production;
                    if (bill == null || bill.suspended || bill.recipe == null || bill.recipe.ingredients == null) continue;
                    int times = bill.repeatMode == BillRepeatModeDefOf.RepeatCount ? bill.repeatCount : 1;
                    if (times <= 0) continue;
                    for (int i = 0; i < bill.recipe.ingredients.Count; i++)
                    {
                        IngredientCount ing = bill.recipe.ingredients[i];
                        if (ing == null || ing.filter == null || !ing.filter.Allows(scraps)) continue;
                        need += Mathf.Max(1, ing.CountRequiredOfFor(scraps, bill.recipe)) * times;
                        bills++;
                        break;
                    }
                }
            }
            if (need <= 0) return null;
            int have = 0;
            List<Thing> lying = map.listerThings.ThingsOfDef(scraps);
            for (int i = 0; i < lying.Count; i++) have += lying[i].stackCount;
            if (have >= need) return null;
            return "Fish trimmings for the open bills (" + bills + (bills == 1 ? " bill" : " bills") + "): " + need + " wanted, " + have + " on the map, " + (need - have) + " SHORT. Clean more fish.";
        }

        // SHOPPING LIST: what fish the next standing order will need, against what the map has; null if nothing.
        public string ShoppingLine()
        {
            if (!Spawned || standing <= 0 || !open || lastDefs == null || lastDefs.Count == 0) return null;
            List<Thing> stock = Stock();
            List<ThingDef> allFish = FishTiers.AllFish;
            Dictionary<ThingDef, int> need = new Dictionary<ThingDef, int>();
            int any = 0;
            for (int i = 0; i < lastDefs.Count; i++)
            {
                ThingDef dish = lastDefs[i];
                if (dish == null || offMenu.Contains(dish)) continue;
                int have = 0;
                for (int k = 0; k < stock.Count; k++) if (stock[k].def == dish) have += stock[k].stackCount;
                int shortBy = OrderOf(dish) - have;
                if (shortBy <= 0) continue;
                Building_WorkTable table;
                RecipeDef recipe = RecipeMaking(dish, out table);
                if (recipe == null || recipe.ingredients == null) continue;
                for (int k = 0; k < recipe.ingredients.Count; k++)
                {
                    IngredientCount ing = recipe.ingredients[k];
                    if (ing == null || ing.filter == null) continue;
                    ThingDef first = null; int kinds = 0;
                    for (int f = 0; f < allFish.Count; f++)
                        if (ing.filter.Allows(allFish[f])) { if (first == null) first = allFish[f]; kinds++; }
                    if (first == null) continue;
                    int count = Mathf.Max(1, ing.CountRequiredOfFor(first, recipe)) * shortBy;
                    if (kinds == 1) { int was; need.TryGetValue(first, out was); need[first] = was + count; }
                    else any += count;
                }
            }
            if (any == 0 && need.Count == 0) return null;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            bool lacking = false;
            foreach (KeyValuePair<ThingDef, int> kv in need)
            {
                int live;
                int inStore = Building_CatchBoard.Count(Map, kv.Key, out live);
                if (sb.Length > 0) sb.Append(", ");
                sb.Append(kv.Value + " " + kv.Key.label + " (" + inStore + " in store" + (inStore < kv.Value ? ", SHORT" : "") + ")");
                if (inStore < kv.Value) lacking = true;
            }
            if (any > 0)
            {
                int total = 0, live;
                for (int f = 0; f < allFish.Count; f++) total += Building_CatchBoard.Count(Map, allFish[f], out live);
                if (sb.Length > 0) sb.Append(", ");
                sb.Append(any + " of any fish (" + total + " in store" + (total < any ? ", SHORT" : "") + ")");
                if (total < any) lacking = true;
            }
            return "Shopping for " + Label + "'s standing orders: " + sb + (lacking ? ". Bring up what is short before five." : ". All in store.");
        }

        // STAFF MEAL ON STANDING ORDER: two staff meals in reach, or a bill for what is missing.
        void StaffMealOrder()
        {
            if (!familyMeal || !open) return;
            ThingDef meal = DefDatabase<ThingDef>.GetNamedSilentFail("OS_StaffMeal");
            if (meal == null) return;
            int have = 0;
            List<Thing> meals = InReachAll("OS_StaffMeal");
            for (int i = 0; i < meals.Count; i++) have += meals[i].stackCount;
            int shortBy = 2 - have;
            if (shortBy <= 0) return;
            Building_WorkTable table;
            RecipeDef recipe = RecipeMaking(meal, out table);
            if (recipe == null || table == null) return;
            for (int k = 0; k < table.billStack.Count; k++)
            {
                Bill_Production b = table.billStack[k] as Bill_Production;
                if (b == null || b.recipe != recipe || b.repeatMode != BillRepeatModeDefOf.RepeatCount || b.suspended) continue;
                if (b.repeatCount < shortBy) b.repeatCount = shortBy;
                return;
            }
            Bill_Production bill = recipe.MakeNewBill() as Bill_Production;
            if (bill == null) return;
            bill.repeatMode = BillRepeatModeDefOf.RepeatCount;
            bill.repeatCount = shortBy;
            table.billStack.AddBill(bill);
            Messages.Message(Label + "'s standing orders: " + shortBy + (shortBy == 1 ? " staff meal" : " staff meals") + " ordered for the family meal.", new LookTargets(table), MessageTypeDefOf.SilentInput, false);
        }

        // STANDING ORDERS RESPECT THE LIMIT: what the morning order keeps of a dish. The limited dish is never
        // kept above the day's run.
        public int OrderOf(ThingDef dish)
        {
            int par = ParOf(dish);
            if (LimitOn && dish == limitDef && par > limitN) return limitN;
            return par;
        }

        // ---- standing orders
        // ORDERS MESSAGE BY DISH: the morning's orders in one line (the first few), or one to a line (most <= 0).
        public string OrderList(int most)
        {
            if (orderLines == null || orderLines.Count == 0) return "nothing";
            if (most <= 0) return string.Join("\n", orderLines.ToArray());
            var first = new List<string>();
            for (int i = 0; i < orderLines.Count && i < most; i++) first.Add(orderLines[i]);
            return string.Join("; ", first.ToArray()) + (orderLines.Count > most ? "; and " + (orderLines.Count - most) + " more (the whole list is on the menu, under Standing orders)" : "");
        }

        void StandingOrders()
        {
            int day = GenLocalDate.DayOfYear(Map);
            if (standing <= 0 || standingDay == day || GenLocalDate.HourOfDay(Map) < 5) return;
            standingDay = day;
            try { StaffMealOrder(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the staff meal on standing order: " + e, 81223548); }
            if (!open || banquetStage >= 2 || lastDefs == null || lastDefs.Count == 0 || lastDay == day) return;
            List<Thing> stock = Stock();
            int plates = 0, kinds = 0, cannot = 0;
            bool trimmed = false;
            if (orderLines == null) orderLines = new List<string>();
            orderLines.Clear();
            orderLinesDay = GenDate.DaysPassed;
            for (int i = 0; i < lastDefs.Count; i++)
            {
                ThingDef dish = lastDefs[i];
                if (dish == null || offMenu.Contains(dish)) continue;
                int have = 0;
                for (int k = 0; k < stock.Count; k++) if (stock[k].def == dish) have += stock[k].stackCount;
                int shortBy = OrderOf(dish) - have;
                if (shortBy <= 0) continue;
                Building_WorkTable table;
                RecipeDef recipe = RecipeMaking(dish, out table);
                if (recipe == null || table == null) { cannot++; continue; }
                Bill_Production bill = null;
                for (int k = 0; k < table.billStack.Count; k++)
                {
                    Bill_Production b = table.billStack[k] as Bill_Production;
                    if (b != null && b.recipe == recipe && b.repeatMode == BillRepeatModeDefOf.RepeatCount && !b.suspended) { bill = b; break; }
                }
                if (bill != null)
                {
                    // STANDING ORDERS RESPECT THE LIMIT: a bill left asking for more of the limited dish is cut back
                    if (LimitOn && dish == limitDef && bill.repeatCount > shortBy) { bill.repeatCount = shortBy; trimmed = true; }
                    if (bill.repeatCount >= shortBy) continue;
                    plates += shortBy - bill.repeatCount;
                    orderLines.Add((shortBy - bill.repeatCount) + " more " + dish.label + " at the " + table.LabelShort + " (" + shortBy + " on its bill now)");
                    bill.repeatCount = shortBy;
                }
                else
                {
                    bill = recipe.MakeNewBill() as Bill_Production;
                    if (bill == null) { cannot++; continue; }
                    bill.repeatMode = BillRepeatModeDefOf.RepeatCount;
                    bill.repeatCount = shortBy;
                    table.billStack.AddBill(bill);
                    plates += shortBy;
                    orderLines.Add(shortBy + " " + dish.label + " at the " + table.LabelShort);
                }
                kinds++;
            }
            if (plates > 0) Messages.Message(Label + "'s standing orders: " + plates + (plates == 1 ? " plate" : " plates") + " of " + kinds + (kinds == 1 ? " dish" : " dishes") + " ordered from the kitchen, to keep " + standing + " of each that sold: " + OrderList(3) + "." + (cannot > 0 ? " " + cannot + " could not be ordered: nothing here can make them now." : ""), new LookTargets(this), MessageTypeDefOf.TaskCompletion, false);
            if (trimmed) Messages.Message(Label + "'s standing orders: the kitchen's bill for " + limitDef.label + " has been cut back to the day's limited run of " + limitN + ".", new LookTargets(this), MessageTypeDefOf.SilentInput, false);
            if (plates > 0) return;
            else if (cannot > 0) Messages.Message(Label + "'s standing orders: no counter or stove on this map can make what sold yesterday.", new LookTargets(this), MessageTypeDefOf.RejectInput, false);
        }

        // The recipe that makes this dish and can be used now, at the nearest work table that has it.
        public RecipeDef RecipeMaking(ThingDef dish, out Building_WorkTable table)
        {
            table = null;
            RecipeDef best = null;
            float bestDist = float.MaxValue;
            foreach (Building b in Map.listerBuildings.allBuildingsColonist)
            {
                Building_WorkTable t = b as Building_WorkTable;
                if (t == null || !t.Spawned || t.def.AllRecipes == null) continue;
                float dist = t.Position.DistanceToSquared(Position);
                if (dist >= bestDist) continue;
                List<RecipeDef> recipes = t.def.AllRecipes;
                for (int i = 0; i < recipes.Count; i++)
                {
                    RecipeDef r = recipes[i];
                    if (r == null || r.products == null || r.products.Count == 0 || !r.AvailableNow || r.products[0].thingDef != dish) continue;
                    best = r; table = t; bestDist = dist;
                    break;
                }
            }
            return best;
        }

        // The cheapest dish of this style that can be made now, and the nearest work table that makes it.
        public RecipeDef RecipeFor(int style, out Building_WorkTable table)
        {
            table = null;
            RecipeDef best = null;
            float bestDist = float.MaxValue, bestValue = float.MaxValue;
            foreach (Building b in Map.listerBuildings.allBuildingsColonist)
            {
                Building_WorkTable t = b as Building_WorkTable;
                if (t == null || !t.Spawned || t.def.AllRecipes == null) continue;
                float dist = t.Position.DistanceToSquared(Position);
                List<RecipeDef> recipes = t.def.AllRecipes;
                for (int i = 0; i < recipes.Count; i++)
                {
                    RecipeDef r = recipes[i];
                    if (r == null || r.products == null || r.products.Count == 0 || !r.AvailableNow) continue;
                    ThingDef made = r.products[0].thingDef;
                    if (!Dishes.IsDish(made) || Diners.StyleOf(made) != style || offMenu.Contains(made)) continue;
                    float value = made.BaseMarketValue;
                    // the nearest table first; at one table, the plainest dish
                    if (dist < bestDist || (dist == bestDist && value < bestValue)) { best = r; table = t; bestDist = dist; bestValue = value; }
                }
            }
            return best;
        }

        void ShowTheDoor(Pawn plant)
        {
            if (plant == null || !Rival.Is(plant) || plant.jobs == null) return;
            Rival.Done();
            try { Rival.Point(this, true); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the feud with the rival: " + e, 81223414); }
            for (int i = 0; i < seats.Count; i++) if (seats[i] == plant) seats[i] = null;
            if (plant.jobs.curDriver is JobDriver_DineAtBar) plant.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
            reputation = Mathf.Min(100f, reputation + 3f);
            Sound("OS_Bar_Bell");
            Messages.Message((host != null ? host.LabelShort : "The host") + " showed " + plant.LabelShort + " the door, politely and in front of everybody. " + Rival.Name() + "'s money has been wasted.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        static bool Fit(Pawn p, Map map)
        {
            if (p == null || p.Dead || !p.Spawned || p.Map != map || p.Downed || p.Drafted || p.InMentalState) return false;
            if (!p.Awake()) return false;
            if (p.needs != null && p.needs.food != null && p.needs.food.Starving) return false;
            return true;
        }

        // The apprentice takes the bar when the host cannot, and gives it back when the host can and nobody is sitting.
        public int RotaDay { get { return Spawned ? GenLocalDate.DayOfYear(Map) % 5 : 0; } }
        public bool RotaWants { get { return rota != 0 && apprentice != null && (rota & (1 << RotaDay)) != 0; } }

        void StandIn()
        {
            if (apprentice == null) { covering = false; secondHands = false; return; }
            if (host == null) { host = apprentice; apprentice = null; covering = false; secondHands = false; return; }
            if (!covering) secondHands = false;
            // SECOND PAIR OF HANDS: the host (now in the apprentice's place) is still at the stove
            if (secondHands)
            {
                Job cooking = apprentice.Spawned ? apprentice.CurJob : null;
                if (cooking != null && cooking.playerForced && cooking.def == JobDefOf.DoBill) return;
                secondHands = false;
            }
            bool hostFit = Fit(host, Map), otherFit = Fit(apprentice, Map);
            if (!covering && !hostFit && otherFit && open && Hours)
            {
                Pawn was = host; host = apprentice; apprentice = was; covering = true;
                Messages.Message(host.LabelShort + " has taken over " + Label + " while " + apprentice.LabelShort + " cannot serve.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
            }
            else if (covering && otherFit && !AnySeated && (!RotaWants || !hostFit))
            {
                Pawn was = host; host = apprentice; apprentice = was; covering = false;
            }
            else if (!covering && RotaWants && hostFit && otherFit && !AnySeated)
            {
                // THE SWAP ROTA: it is the apprentice's day
                Pawn was = host; host = apprentice; apprentice = was; covering = true;
                Messages.Message("By the rota, " + host.LabelShort + " serves at " + Label + " today and " + apprentice.LabelShort + " has the day away from the counter.", new LookTargets(this), MessageTypeDefOf.SilentInput, false);
            }
        }

        // RIGHT-CLICK: the selected colonist is made the host or the apprentice here, as the Host and Apprentice
        // buttons make them (and taken off any other bar's staff on the map first).
        public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn selPawn)
        {
            foreach (FloatMenuOption o in base.GetFloatMenuOptions(selPawn)) yield return o;
            if (selPawn == null || Faction != Faction.OfPlayer || !selPawn.IsColonistPlayerControlled) yield break;
            Pawn who = selPawn;
            // STAND BY
            if (StandByDef != null)
            {
                if (!open) yield return new FloatMenuOption("Cannot stand by: " + Label + " is closed", null);
                else if (AnySeated) yield return new FloatMenuOption("Cannot stand by: diners are already seated", null);
                else if (OnStandBy(who)) yield return new FloatMenuOption(who.LabelShort + " is standing by", null);
                else
                {
                    IntVec3 post = StandByPost(who);
                    if (!post.IsValid) yield return new FloatMenuOption("Cannot stand by: no free place by " + Label + " that " + who.LabelShort + " can reach", null);
                    else yield return new FloatMenuOption("Stand by at " + Label, delegate { StandBy(who); });
                }
            }
            if (host == who)
            {
                yield return new FloatMenuOption("Stop hosting " + Label, delegate { host = null; covering = false; });
                yield break;
            }
            int social = who.skills == null ? 0 : who.skills.GetSkill(SkillDefOf.Social).Level;
            yield return new FloatMenuOption("Host " + Label + " (Social " + social + ")", delegate
            {
                Unstaff(who);
                host = who; covering = false;
                if (apprentice == who) apprentice = null;
            });
            if (apprentice == who) yield return new FloatMenuOption("Stop being apprentice at " + Label, delegate { apprentice = null; covering = false; });
            else if (host != null) yield return new FloatMenuOption("Become apprentice at " + Label, delegate { Unstaff(who); apprentice = who; covering = false; });
        }

        // ---- STAND BY: staff (or anybody) waiting in their places before the diners come
        static JobDef standByDef;
        public static JobDef StandByDef { get { if (standByDef == null) standByDef = DefDatabase<JobDef>.GetNamedSilentFail("OS_StandByBar"); return standByDef; } }
        public const int ReadyWindow = 2500;        // diners seated within the hour after the first still find them ready
        public int readyHostUntil = -1, readyStaffUntil = -1, readyStaffCount;

        bool IsSeatCell(IntVec3 c)
        {
            for (int i = 0; i < SeatCount; i++) if (SeatCell(i) == c) return true;
            return false;
        }

        // where this pawn stands by: the host at the counter, the apprentice at the second post, anyone else close by
        public IntVec3 StandByPost(Pawn p)
        {
            if (!Spawned || p == null) return IntVec3.Invalid;
            Map map = Map;
            if (p == host && p.CanReach(InteractionCell, PathEndMode.OnCell, Danger.Some)) return InteractionCell;
            if (p == apprentice)
            {
                IntVec3 second = SecondPost;
                if (second.IsValid && p.CanReach(second, PathEndMode.OnCell, Danger.Some)) return second;
            }
            IntVec3 post = InteractionCell;
            var taken = new List<IntVec3>();
            foreach (Pawn o in map.mapPawns.FreeColonistsSpawned)
                if (o != p && o.CurJobDef == StandByDef && o.CurJob != null && o.CurJob.targetA.Thing == this) taken.Add(o.CurJob.targetB.Cell);
            IntVec3 best = IntVec3.Invalid; float bestD = 9999f;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(post, 4.9f, false))
            {
                if (!c.InBounds(map) || !c.Standable(map) || c.Fogged(map) || c == post || IsSeatCell(c) || taken.Contains(c)) continue;
                if (c.GetFirstPawn(map) != null && c.GetFirstPawn(map) != p) continue;
                if (c.GetRoom(map) != post.GetRoom(map)) continue;
                float d = c.DistanceToSquared(post);
                if (d >= bestD || !p.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                best = c; bestD = d;
            }
            return best;
        }

        public bool OnStandBy(Pawn p)
        {
            return p != null && p.CurJobDef != null && p.CurJobDef == StandByDef && p.CurJob.targetA.Thing == this;
        }

        bool ReadyAtPost(Pawn p)
        {
            if (!OnStandBy(p)) return false;
            JobDriver_StandByBar d = p.jobs.curDriver as JobDriver_StandByBar;
            return d != null && d.atPost;
        }

        public bool StandBy(Pawn p)
        {
            if (p == null || StandByDef == null || !p.Spawned || p.Map != Map || p.Downed || p.Drafted) return false;
            IntVec3 post = StandByPost(p);
            if (!post.IsValid) return false;
            Job j = JobMaker.MakeJob(StandByDef, this, post);
            j.playerForced = true;
            return p.jobs.TryTakeOrderedJob(j, JobTag.Misc);
        }

        // the host, the apprentice and the musician, all at once
        void StaffStandBy()
        {
            var sent = new List<string>();
            Pawn[] staff = { host, apprentice, musician };
            for (int i = 0; i < staff.Length; i++)
            {
                Pawn p = staff[i];
                if (p == null || sent.Contains(p.LabelShort) || p.Dead || !Fit(p, Map)) continue;
                if (OnStandBy(p) || StandBy(p)) sent.Add(p.LabelShort);
            }
            if (sent.Count == 0) Messages.Message("Nobody of " + Label + "'s staff can stand by now.", new LookTargets(this), MessageTypeDefOf.RejectInput, false);
            else Messages.Message(string.Join(", ", sent.ToArray()) + (sent.Count == 1 ? " is" : " are") + " standing by at " + Label + ".", new LookTargets(this), MessageTypeDefOf.SilentInput, false);
        }

        // A diner is being seated: who was ready for them? The first arrivals start the hour in which later ones
        // find the staff still ready.
        void ReadyAtSeat(Pawn diner)
        {
            JobDriver_DineAtBar d = diner == null || diner.jobs == null ? null : diner.jobs.curDriver as JobDriver_DineAtBar;
            if (d == null) return;
            int now = Find.TickManager.TicksGame;
            bool hostNow = host != null && ReadyAtPost(host);
            int staffNow = 0;
            foreach (Pawn o in Map.mapPawns.FreeColonistsSpawned)
                if (o != host && ReadyAtPost(o)) staffNow++;
            if (hostNow) readyHostUntil = now + ReadyWindow;
            if (staffNow > 0) { readyStaffUntil = now + ReadyWindow; readyStaffCount = Math.Max(readyStaffCount, staffNow); }
            d.hostReady = hostNow || now < readyHostUntil;
            d.staffReady = Math.Max(staffNow, now < readyStaffUntil ? readyStaffCount : 0);
            if (now >= readyStaffUntil && staffNow == 0) readyStaffCount = 0;
        }

        // a colonist taken on here leaves any other bar's staff on this map
        void Unstaff(Pawn who)
        {
            if (Map == null) return;
            foreach (Building_SushiBar other in Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (other == null || other == this) continue;
                if (other.apprentice == who) { other.apprentice = null; other.covering = false; }
                if (other.host == who) { other.host = null; other.covering = false; }
            }
        }

        void PickApprentice()
        {
            var opts = new List<FloatMenuOption>();
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                Pawn who = p;
                if (who == host) continue;
                int social = who.skills == null ? 0 : who.skills.GetSkill(SkillDefOf.Social).Level;
                opts.Add(new FloatMenuOption(who.LabelShort + " (Social " + social + ")", delegate { apprentice = who; covering = false; }));
            }
            if (apprentice != null) opts.Add(new FloatMenuOption("Nobody", delegate { apprentice = null; covering = false; }));
            if (opts.Count == 0) opts.Add(new FloatMenuOption("There is nobody to pick", null));
            Find.WindowStack.Add(new FloatMenu(opts));
        }

        void PickHost()
        {
            var opts = new List<FloatMenuOption>();
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                Pawn who = p;
                int social = who.skills == null ? 0 : who.skills.GetSkill(SkillDefOf.Social).Level;
                opts.Add(new FloatMenuOption(who.LabelShort + " (Social " + social + ")", delegate { host = who; covering = false; if (apprentice == who) apprentice = null; }));
            }
            if (host != null) opts.Add(new FloatMenuOption("Nobody", delegate { host = null; }));
            if (opts.Count == 0) opts.Add(new FloatMenuOption("There is nobody to pick", null));
            Find.WindowStack.Add(new FloatMenu(opts));
        }

        public override void DrawExtraSelectionOverlays()
        {
            base.DrawExtraSelectionOverlays();
            GenDraw.DrawRadiusRing(Position, StockRadius);
            var cells = new List<IntVec3>();
            for (int i = 0; i < SeatCount; i++) { IntVec3 c = SeatCell(i); if (c.IsValid && c.InBounds(Map)) cells.Add(c); }
            if (cells.Count > 0) GenDraw.DrawFieldEdges(cells, new Color(1f, 0.85f, 0.4f));
            // PICK THE SECOND POST: the post in use, edged in pale blue
            if (SeatCount >= 5 && apprentice != null && twoHosts)
            {
                IntVec3 post = SecondPost;
                if (post.IsValid && post != InteractionCell) GenDraw.DrawFieldEdges(new List<IntVec3> { post }, new Color(0.6f, 0.85f, 1f));
            }
        }
    }

    // A box to type the bar's name into.
    // The long bar can be laid out only where a bar has made its name already.
    public class PlaceWorker_LongBar : PlaceWorker
    {
        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            if (map == null) return true;
            float best = -1f;
            try
            {
                foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                    if (bar != null && bar.reputation > best) best = bar.reputation;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] placing the long bar: " + e, 81223433); return true; }
            if (best >= Building_SushiBar.LongBarName) return true;
            return best < 0f ? "A long bar needs a sushi bar on this map that has made its name first (reputation " + Building_SushiBar.LongBarName.ToString("0") + ")."
                : "No bar here is well enough known yet: reputation " + best.ToString("0") + " of " + Building_SushiBar.LongBarName.ToString("0") + ".";
        }
    }

    public class Dialog_NameBar : Window
    {
        Building_SushiBar bar;
        string text;

        public Dialog_NameBar(Building_SushiBar bar)
        {
            this.bar = bar;
            text = bar.barName ?? "";
            doCloseX = true;
            forcePause = true;
            absorbInputAroundWindow = true;
            closeOnClickedOutside = true;
        }

        public override Vector2 InitialSize { get { return new Vector2(380f, 204f); } }

        static readonly string[] nameFirst = { "Blue", "Quiet", "Salt", "Silver", "Drowned", "Lantern", "Low Tide", "Nine Fathom", "Patient", "Bright", "Old", "Laughing", "Black Pearl", "Morning", "Last", "Honest" };
        static readonly string[] nameLast = { "Heron", "Anchor", "Knife", "Tide", "Mackerel", "Lantern", "Oyster", "Gull", "Current", "Net", "Crab", "Whale", "Counter", "Reef", "Diver", "Kelp" };
        static readonly string[] nameHouse = { "House", "Counter", "Table", "Kitchen", "Bar" };

        // A made-up name: "The Salt Heron", "Kelp and Knife", or a cook's "Ana's Counter".
        string Suggest()
        {
            int kind = Rand.Range(0, 4);
            if (kind == 0 && bar.Map != null)
            {
                Pawn best = null;
                foreach (Pawn p in bar.Map.mapPawns.FreeColonistsSpawned)
                    if (p.skills != null && (best == null || p.skills.GetSkill(SkillDefOf.Cooking).Level > best.skills.GetSkill(SkillDefOf.Cooking).Level)) best = p;
                if (best != null) return best.LabelShort + "'s " + nameHouse.RandomElement();
            }
            if (kind == 1)
            {
                string a = nameLast.RandomElement(), b = nameLast.RandomElement();
                if (a != b) return a + " and " + b;
            }
            string first = nameFirst.RandomElement(), last = nameLast.RandomElement();
            if (first == last) last = "Tide" == last ? "Heron" : "Tide";
            return "The " + first + " " + last;
        }

        public override void DoWindowContents(Rect inRect)
        {
            if (bar == null || bar.Destroyed) { Close(); return; }
            Text.Font = GameFont.Small;
            Widgets.Label(new Rect(0f, 0f, inRect.width, 28f), "The bar's name (leave it empty for none):");
            text = Widgets.TextField(new Rect(0f, 34f, inRect.width, 30f), text ?? "");
            if (text.Length > 40) text = text.Substring(0, 40);
            Widgets.CheckboxLabeled(new Rect(0f, 72f, inRect.width, 26f), "Show the name over the bar", ref bar.showName);
            if (Widgets.ButtonText(new Rect(0f, inRect.height - 36f, 120f, 36f), "Suggest"))
            {
                try { text = Suggest(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] suggesting a name for the bar: " + e, 81223425); }
            }
            if (Widgets.ButtonText(new Rect(inRect.width - 120f, inRect.height - 36f, 120f, 36f), "OK"))
            {
                string name = text.Trim();
                bar.barName = name.Length == 0 ? null : name;
                Close();
            }
        }
    }

    // The bar's menu: the markup, and a tick for each dish it offers.
    public class Dialog_BarMenu : Window
    {
        // A heading in the menu: a little space, then the words in grey-blue capitals.
        static void MenuHead(Listing_Standard l, string heading) { BarStyle.Head(l, heading); }

        protected override float Margin { get { return 0f; } }

        public static Color Accent(Building_SushiBar bar)
        {
            return bar != null && bar.HouseColourNow > 0 ? Building_SushiBar.HouseColours[bar.HouseColourNow] : BarStyle.DefaultAccent;
        }

        Building_SushiBar bar;
        List<ThingDef> dishes = new List<ThingDef>();
        Vector2 scroll;

        public Dialog_BarMenu(Building_SushiBar bar)
        {
            this.bar = bar;
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading) if (Dishes.IsDish(d)) dishes.Add(d);
            dishes.Sort(delegate(ThingDef a, ThingDef b) { return a.BaseMarketValue.CompareTo(b.BaseMarketValue); });
            doCloseButton = true;
            doCloseX = true;
            absorbInputAroundWindow = false;
            closeOnClickedOutside = true;
        }

        public override Vector2 InitialSize { get { return new Vector2(600f, 720f); } }

        public override void DoWindowContents(Rect inRect)
        {
            if (bar == null || bar.Destroyed) { Close(); return; }
            var count = new Dictionary<ThingDef, int>();
            if (bar.Spawned)
            {
                // everything in reach, on the menu or off it
                Map map = bar.Map;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(bar.Position, Building_SushiBar.StockRadius, true))
                {
                    if (!c.InBounds(map)) continue;
                    List<Thing> here = c.GetThingList(map);
                    for (int i = 0; i < here.Count; i++)
                    {
                        Thing t = here[i];
                        if (t == null || !Dishes.IsDish(t.def) || t.IsForbidden(Faction.OfPlayer)) continue;
                        int n; count.TryGetValue(t.def, out n); count[t.def] = n + t.stackCount;
                    }
                }
            }
            inRect = BarStyle.Frame(inRect, "The menu", bar.Label + "  -  " + (bar.open ? "open " + bar.openHour + "h to " + bar.closeHour + "h" : "closed") + ", prices at " + Mathf.RoundToInt(bar.markup * 100f) + "%", Accent(bar));
            Rect body = new Rect(inRect.x, inRect.y, inRect.width, inRect.height - 50f);
            if (menuHeight <= 0f) menuHeight = 1600f + dishes.Count * 26f;
            Rect view = new Rect(0f, 0f, body.width - 18f, menuHeight);
            Widgets.BeginScrollView(body, ref scroll, view);
            var l = new Listing_Standard();
            l.maxOneColumn = true;
            l.Begin(view);
            Text.Font = GameFont.Small;
            MenuHead(l, "Hours");
            if (bar.host != null) l.Label("Host: " + bar.EveningsLine(bar.host), -1f, (TipSignal?)new TipSignal("A host can smile through five days running. From the sixth, every review of their service is half a star worse until they have one day without serving a plate: shut the bar for a day, or let the apprentice cover."));
            l.Label("Hours: " + bar.openHour + "h to " + bar.closeHour + "h" + (bar.openHour < Building_SushiBar.LunchUntil ? "  (lunch until 12h: fuller, 85% prices)" : "") + (bar.closeHour > Building_SushiBar.LateFrom ? "  (late from 22h: quieter, 125% prices)" : ""));
            BarStyle.Hours(l.GetRect(38f), bar, bar.openHour, bar.closeHour);
            l.Gap(4f);
            {
                IntRange hours = new IntRange(bar.openHour, bar.closeHour);
                Widgets.IntRange(l.GetRect(32f), 81223752, ref hours, Building_SushiBar.EarliestOpen, 24, null, 4);
                if (hours.min != bar.openHour || hours.max != bar.closeHour)
                {
                    bar.openHour = Mathf.Clamp(hours.min, Building_SushiBar.EarliestOpen, 20);
                    bar.closeHour = Mathf.Clamp(hours.max, bar.openHour + 4, 24);
                }
            }
            try
            {
                // TANK CAPACITY (TankCount.cs)
                int tankTaken, tankPlaces, tankFish;
                if (TankCount.By(bar, out tankTaken, out tankPlaces, out tankFish))
                {
                    bool tankEmpty = tankFish == 0, tankFull = tankTaken >= tankPlaces;
                    Color tankWas = GUI.color;
                    if (tankEmpty || tankFull) GUI.color = new Color(1f, 0.8f, 0.35f);
                    l.Label("Tanks by the bar: " + tankFish + " fish in " + tankTaken + " of " + tankPlaces + " places"
                        + (tankEmpty ? ". EMPTY: nothing for a diner to point at, and no live fish for the cook." : tankFull ? ". FULL: the next live catch has nowhere to go." : "."));
                    GUI.color = tankWas;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] tank capacity on the menu: " + e, 81223657); }
            {
                int to = bar.DaysToDayOff;
                l.Label("Day off: " + (bar.restEvery < 3 ? "none" : "every " + bar.restEvery + " days" + (to == 0 ? " (today)" : to == 1 ? " (tomorrow)" : to > 1 ? " (in " + to + " days)" : "")), -1f, (TipSignal?)new TipSignal("On its day off the bar is shut all day and the host rests, which also breaks a run of days that has tired them of smiling. The day after, the first three diners are seated at once. A banquet, wedding or festival opens the bar regardless."));
                int rest = Mathf.RoundToInt(l.Slider(bar.restEvery < 3 ? 2f : bar.restEvery, 2f, 7f));
                bar.restEvery = rest < 3 ? 0 : rest;
            }
            if (bar.apprentice != null || bar.rota != 0)
            {
                l.Label("Rota: the apprentice's days of the five-day week (today is day " + (bar.RotaDay + 1) + ")", -1f, (TipSignal?)new TipSignal("On a ticked day the apprentice serves and the host has the day away from the counter; they change places when nobody is seated. A host or apprentice who serves no more than five days running never tires of smiling. With no day ticked there is no rota."));
                for (int d = 0; d < 5; d++)
                {
                    bool on = (bar.rota & (1 << d)) != 0, was = on;
                    l.CheckboxLabeled("    Day " + (d + 1) + (d == bar.RotaDay ? " (today)" : ""), ref on, null);
                    if (on != was) bar.rota = on ? bar.rota | (1 << d) : bar.rota & ~(1 << d);
                }
            }
            if (bar.happyStart < bar.openHour) bar.happyStart = bar.openHour;
            if (bar.happyStart > bar.closeHour - 1) bar.happyStart = bar.closeHour - 1;
            MenuHead(l, "Prices");
            float stars = Building_SushiBar.MarkupStars(bar.markup, false);
            l.Label("Prices: " + Mathf.RoundToInt(bar.markup * 100f) + "% of a plate's worth" + (stars < 0f ? " (reviews lose " + (-stars).ToString("0.#") + " stars)" : stars > 0f ? " (reviews gain half a star)" : ""));
            bar.markup = Mathf.Round(l.Slider(bar.markup, 0.7f, 2f) * 20f) / 20f;
            int end = Mathf.Min(bar.closeHour, bar.happyStart + bar.happyLength);
            l.Label(bar.happyLength <= 0 ? "Happy hour: none" : "Happy hour: " + bar.happyStart + "h to " + end + "h, prices at " + Mathf.RoundToInt(bar.happyMarkup * 100f) + "% (seats fill half as fast again)");
            bar.happyLength = Mathf.RoundToInt(l.Slider(bar.happyLength, 0f, 4f));
            if (bar.happyLength > 0)
            {
                bar.happyStart = Mathf.RoundToInt(l.Slider(bar.happyStart, bar.openHour, bar.closeHour - 1));
                bar.happyMarkup = Mathf.Round(l.Slider(bar.happyMarkup, 0.5f, 1f) * 20f) / 20f;
            }
            MenuHead(l, "Drinks and sides");
            l.CheckboxLabeled("Pour drinks with the plate (one a diner, from the stock ring)", ref bar.pourSake, "Charged at twice its worth; a diner with a drink tips a third more. Each diner is poured what they like best of what is in reach: their taste, the drink's quality, how it goes with the plate and their purse all count. A fine pour lifts the review, a poor one drags it down; a drink that suits the plate, or their favourite, adds a quarter star. One in twelve who drinks alcohol makes a scene, which costs half a star. Children, teetotallers and those whose creed forbids it are not poured alcohol.");
            try
            {
                // THE BAR POURS EVERYTHING: strike a kind off the drinks list
                if (bar.pourSake)
                    for (int k = 0; k < BarDrinks.Count; k++)
                    {
                        if (!BarDrinks.Present(k)) continue;
                        bool on = !bar.DrinkOff(k);
                        bool was = on;
                        int n = bar.PouredOf(k);
                        l.CheckboxLabeled("      " + BarDrinks.Plural[k].CapitalizeFirst() + (n > 0 ? "  (" + n + " poured)" : ""), ref on, "Pour " + BarDrinks.Plural[k] + " when it is the diner's best choice.");
                        if (on != was) { if (on) bar.offDrinks.Remove(k); else if (!bar.offDrinks.Contains(k)) bar.offDrinks.Add(k); }
                    }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drinks list: " + e, 81223804); }
            l.CheckboxLabeled("Pour tea for diners without sake (one pot a diner, from the stock ring)", ref bar.pourTea, "Charged at twice its worth; a diner with tea tips a little more, and nobody makes a scene. Paupers always take tea; the rest take it when there is no sake, or half the time.");
            l.CheckboxLabeled("Serve a soup course (one pot of fish stock a diner, from the stock ring)", ref bar.soupCourse, "The host sets a cup of clear stock before each seated diner. Nothing is charged for it. The review is half a star better, and the diner's wait is counted from the cup, not from sitting down. None at a banquet or a wedding.");
            l.CheckboxLabeled("Set out sides (one a plate, from the stock ring)", ref bar.setCondiments, "Wasabi and soy with raw dishes, grated radish with fried, a cut citron with grilled, scallion with stew. A dish served with its side gains half a star and is charged for it at twice its worth. Grand dishes take none.");
            l.CheckboxLabeled("Make tea for great guests", ref bar.teaCeremony, "A host with Social 10 and Artistic 6 makes tea for a magnate or the critic before the plate, from a pot in the stock ring: the service takes four times as long, the review is a star better, and one such guest in three stays for a second dish." + (bar.CeremonyHost ? "" : "\n\nThe present host has not the skills for it."));
            l.CheckboxLabeled("Keep the matcha for the tea ceremony", ref bar.keepMatcha, "Raw dishes are not dusted with matcha; what there is in the stock ring is kept for the host to whisk for great guests. For a bar that has little.");
            l.CheckboxLabeled("Offer a tasting flight", ref bar.flight, "A wealthy diner, a magnate or the critic takes a flight half the time when the stock has three different plates of one style (differing in dish, fish or quality). All three are eaten and charged at 95% of their worth, and the review judges the best of the three.");
            l.CheckboxLabeled("Offer the tasting menu", ref bar.tastingMenu, "A wealthy diner, a magnate or the critic takes the tasting menu when fish stock is in reach and the condiment set can make a tasting plate: " + Building_SushiBar.TastingMenuPrice + " silver up front for a tasting plate at once, the soup, the plate, the drink and shaved ice whatever the weather. At the end they pay only their tip.");
            l.CheckboxLabeled("Sell breakfast before " + Building_SushiBar.BreakfastUntil + "h (rice porridge or a staff meal from the stock ring)", ref bar.breakfast, "If the bar opens before " + Building_SushiBar.BreakfastUntil + "h, paupers and diners of ordinary means served before then are given a staff meal instead of a dish, with tea if the bar pours it. It is charged at the meal's worth and nobody tips, but each breakfast's review counts double toward the bar's reputation." + (bar.openHour >= Building_SushiBar.BreakfastUntil ? "\n\nThis bar opens too late for it." : "") + (bar.breakfasts > 0 ? "\n\nBreakfasts sold: " + bar.breakfasts + "." : ""));
            MenuHead(l, "Regulars");
            l.CheckboxLabeled("Stamp regulars' cards", ref bar.loyaltyCard, "Every tenth plate a regular eats is on the house: nothing is charged for it, they leave double their tip, and half the time one of the party they came with becomes a regular too.");
            l.CheckboxLabeled("Let regulars run a tab", ref bar.runTabs, "A regular's plate goes on their tab. Next visit they settle the last one, with a fifth more if that visit is worth four stars. A regular who is lost never pays.");
            if (bar.runTabs)
            {
                l.Label("The most a regular may owe: " + bar.tabLimit + " silver" + (bar.tabLimit >= 300 ? " (generous: regulars with a tab come back sooner)" : ""), -1f, (TipSignal?)new TipSignal("A plate dearer than the room left on a regular's tab goes on the tab up to this limit, and the rest is paid on the spot. At 300 or more the limit is a draw in itself: regulars who may run a tab come back a sixth sooner. A tab is at risk until it is settled, and one left a season is written off."));
                bar.tabLimit = Mathf.RoundToInt(l.Slider(Mathf.Clamp(bar.tabLimit, 50, 500), 50f, 500f) / 10f) * 10;
                l.CheckboxLabeled("Let tabs carry", ref bar.carryTabs, "A regular settles only what they owe past half the limit (" + (bar.tabLimit / 2) + " silver) at each visit, and the rest runs on. A tenth is added to a running tab each season. More is owed and more comes in, in time: but a tab left a season is still written off, and it will be a bigger one.");
            }
if (l.ButtonText(bar.Sister != null ? "Sister bar: " + bar.Sister.Label + " (click to change)" : "Declare a sister bar"))
            {
                // SISTER BARS
                var sisters = new List<FloatMenuOption>();
                foreach (Building_SushiBar candidate in bar.Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                {
                    if (candidate == null || candidate == bar || !candidate.Spawned) continue;
                    Building_SushiBar pick = candidate;
                    sisters.Add(new FloatMenuOption(pick.Label, delegate { bar.SetSister(pick); }));
                }
                if (bar.Sister != null) sisters.Add(new FloatMenuOption("End the sisterhood", delegate { bar.SetSister(null); }));
                if (sisters.Count == 0) sisters.Add(new FloatMenuOption("There is no other bar on this map", null));
                Find.WindowStack.Add(new FloatMenu(sisters));
            }
            l.CheckboxLabeled("Lock the door for a regular at closing", ref bar.lockIn, "Once an evening, a regular who finishes a plate of four stars or better in the last hour is let stay after the door is shut. Two bottles of sake go, off the books. Their tab is waved away (reputation +1.5) or doubled, on a toss; one who owes nothing may leave some silver. Host and regular know each other from then on, the host remembers it gladly, and is tired next morning." + (bar.lockIns > 0 ? "\n\nLock-ins so far: " + bar.lockIns + "." : ""));
            MenuHead(l, "Bookings and occasions");
            l.CheckboxLabeled("Take bookings", ref bar.takeBookings, "Some mornings a seat or two is booked for the evening, from 17h. Those who booked are seated first and tip a third more. A booking the bar cannot seat by closing is a bad review.");
            l.CheckboxLabeled("Keep the first seat for regulars", ref bar.regularsCorner, "The bar's first seat becomes the regulars' corner (it needs three seats or more; not during a banquet or a wedding). No stranger is sat there. A regular in the queue is sat there at once, and one who is about is sat without waiting. A regular served there tips a quarter more. The seat stands empty when no regular is about.");
            l.CheckboxLabeled("Pay the tips jar in real silver", ref bar.realJar, "The staff tips jar (a tenth of every tip) is on paper unless this is ticked. With it, at closing the silver is really taken from the takings lying by the bar and each share is put down by that person's own bed: richer bedrooms and gladder staff, for a little less income. If the takings have been hauled away already, there is less to share.");
            if (l.ButtonText("House colour: " + Building_SushiBar.HouseColourNames[bar.HouseColourNow] + "  (click to change; a crest on the noren and lantern, and the name over the door)")) bar.houseColour = (bar.HouseColourNow + 1) % Building_SushiBar.HouseColours.Length;
            l.CheckboxLabeled("Numbered tickets for the queue (needs a waiting bench)", ref bar.tickets, "Only the first two in the line wait at the bench. The rest hold a numbered ticket: they wander, keep their place, wait three times as long before giving up, and are called back when they are second in line.");
            l.CheckboxLabeled("Set out the counter at opening", ref bar.setOut, "At the opening hour the host sets out the counter, a short job (half as long with an apprentice). Nobody is seated until it is done, or until the opening hour is over.");
            l.CheckboxLabeled("The host eats before service", ref bar.hostPlate, "Once a day, when the bar is open and the host is at it, the host eats the plainest plate in the stock. They are then fed by the house (a third faster at serving) and in a better mood for a day, more so for a better plate. It costs the bar that plate. A host who has had a staff meal does not take one.");
            l.CheckboxLabeled("Take a deposit on bookings", ref bar.takeDeposit, "About one booked evening in eight, a party does not turn up, and a seat is held empty for an hour for nothing. With a deposit the bar is paid a little when that happens (15 silver and a quarter of its reputation), but people book half as often.");
            l.CheckboxLabeled("Keep the festivals", ref bar.holdFestival, "On the 8th, 23rd, 38th and 53rd days of the year (spring thaw, midsummer, harvest, midwinter) the bar holds a festival evening: visitors keep coming, seats fill twice as fast, a lantern counts double, and a good night ends in fireworks and a better name.");
            l.CheckboxLabeled("Late shift, 22h to 2h (needs an apprentice)", ref bar.lateShift, "With an apprentice, the bar stays open from 22h (or its closing hour, if later) until 2h, and the apprentice takes over as host for it if they are awake: give them a night schedule. Seats fill at half the pace, plates are charged half as much again, and sake makes a scene one time in four.");
            l.CheckboxLabeled("Let a stray cat in", ref bar.catWelcome, "Five fish trimmings left under the open sky within twelve cells of the bar may bring a stray cat, which stays for nothing. While it is near the bar one diner in four gives half a star more.");
            MenuHead(l, "The kitchen");
            l.CheckboxLabeled("Cook a pointed-at fish to order", ref bar.cookPointed, "When a diner points at a fish in the tank and there is no dish of it, the bar puts one plate of it on the nearest counter's bills, at the top, to be made of that fish only. A cook still has to make it before the diner's patience runs out.");
            try
            {
                // SIDES SWITCHBOARD
                l.Label("Handed out unasked (and how often this season):", -1f, (TipSignal?)new TipSignal("Each of these uses something up from the stock ring. Untick one and the bar keeps that stock back: the diner goes without it, and without the star it would have earned."));
                for (int side = 0; side < Building_SushiBar.SideCount; side++)
                {
                    bool on = bar.Side(side), was = on;
                    l.CheckboxLabeled("   " + Building_SushiBar.SideNames[side] + ": " + bar.SideUsed(side), ref on);
                    if (on != was) bar.sidesOff ^= 1 << side;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sides switchboard: " + e, 81223660); }
            l.Label("Standing orders: " + (bar.standing <= 0 ? "off" : "keep " + bar.standing + " of each dish that sold"), -1f, (TipSignal?)new TipSignal("Each morning at five the bar orders from the nearest counter or stove whatever it is short of, among the dishes it sold on the last day it sold anything. Dishes taken off the menu are not ordered." + (bar.orderLinesDay >= 0 && bar.orderLines != null && bar.orderLines.Count > 0 ? "\n\nOrdered " + (bar.orderLinesDay == GenDate.DaysPassed ? "this morning" : (GenDate.DaysPassed - bar.orderLinesDay) + " days ago") + ":\n" + bar.OrderList(0) : "")));
            bar.standing = Mathf.RoundToInt(l.Slider(bar.standing, 0f, 8f));
            MenuHead(l, "The dishes");
            if (l.ButtonText("Dish of the house: " + (bar.house == null ? "none" : bar.house.LabelCap + ", streak " + bar.houseStreak + " (+" + Mathf.RoundToInt((bar.HouseFactor - 1f) * 100f) + "%)")))
            {
                var opts = new List<FloatMenuOption>();
                opts.Add(new FloatMenuOption("None", delegate { bar.SetHouse(null); }));
                for (int i = 0; i < dishes.Count; i++)
                {
                    ThingDef pick = dishes[i];
                    opts.Add(new FloatMenuOption(pick.LabelCap, delegate { bar.SetHouse(pick); }));
                }
                Find.WindowStack.Add(new FloatMenu(opts));
            }
            if (l.ButtonText("Limited run: " + (bar.limitDef == null ? "none" : (string)bar.limitDef.LabelCap + ", " + (bar.limitN < 2 ? "pick how many below" : bar.limitN + " a day (a quarter dearer; the last one sold is a sell-out)"))))
            {
                var lim = new List<FloatMenuOption>();
                lim.Add(new FloatMenuOption("None (no limited dish)", delegate { bar.limitDef = null; }));
                for (int i = 0; i < dishes.Count; i++)
                {
                    ThingDef only = dishes[i];
                    lim.Add(new FloatMenuOption(only.LabelCap, delegate { bar.limitDef = only; if (bar.limitN < 2) bar.limitN = 3; bar.limitSold = 0; }));
                }
                Find.WindowStack.Add(new FloatMenu(lim));
            }
            if (bar.limitDef != null) bar.limitN = Mathf.RoundToInt(l.Slider(Mathf.Max(2, bar.limitN), 2f, 8f));
            if (l.ButtonText("Set menu, first plate: " + (bar.setA == null ? "none" : (string)bar.setA.LabelCap)))
            {
                var first = new List<FloatMenuOption>();
                first.Add(new FloatMenuOption("None (no set menu)", delegate { bar.setA = null; bar.setB = null; }));
                for (int i = 0; i < dishes.Count; i++)
                {
                    ThingDef one = dishes[i];
                    if (one != bar.setB) first.Add(new FloatMenuOption(one.LabelCap, delegate { bar.setA = one; }));
                }
                Find.WindowStack.Add(new FloatMenu(first));
            }
            if (bar.setA != null && l.ButtonText("Set menu, second plate: " + (bar.setB == null ? "pick one" : (string)bar.setB.LabelCap + (bar.SetOfSeason ? "  (the set of the season: full price; eight diners in ten take it)" : "  (the pair at 90%; four diners in ten take it; both of the season's style: full price, eight in ten)"))))
            {
                var second = new List<FloatMenuOption>();
                for (int i = 0; i < dishes.Count; i++)
                {
                    ThingDef two = dishes[i];
                    if (two != bar.setA) second.Add(new FloatMenuOption(two.LabelCap, delegate { bar.setB = two; }));
                }
                Find.WindowStack.Add(new FloatMenu(second));
            }
            string seasonLine = BarProgress.SeasonLine(bar.Map);
            if (seasonLine != null) l.Label(seasonLine + ".");
            l.Label("Each plate of the house dish served lifts its price by 2%, up to 50%. Opening without one halves the streak; naming another starts again.");
            l.Gap(8f);
            l.Label("On offer (what each diner wants is in brackets; the number is how many are in reach; then how many were made and sold in three days; on the right, how many the standing orders keep):");
            if (l.ButtonText("Match yesterday: keep of each dish what it sold on the last day (" + (bar.lastDefs == null ? 0 : bar.lastDefs.Count) + " dishes sold)")) bar.MatchYesterday();
            for (int i = 0; i < dishes.Count; i++)
            {
                ThingDef d = dishes[i];
                bool was = !bar.offMenu.Contains(d), on = was;
                int n; count.TryGetValue(d, out n);
                Rect row = l.GetRect(24f);
                BarStyle.Stripe(row, i);
                int taste = Diners.StyleOf(d);
                BarStyle.Line(new Rect(row.x + 2f, row.y + 7f, 10f, 10f), BarStyle.TasteColour(taste));
                Rect tick = new Rect(row.x + 18f, row.y, row.width - 150f, 24f);
                Color rowWas = GUI.color;
                GUI.color = !on ? new Color(0.55f, 0.55f, 0.58f) : n > 0 ? BarStyle.Cream : BarStyle.Muted;
                Widgets.CheckboxLabeled(tick, d.LabelCap + "  (" + Diners.TasteLabel(taste) + ")  x" + n + SellThrough.Line(bar, d), ref on);
                GUI.color = rowWas;
                TooltipHandler.TipRegion(tick, d.description + "\n\nMade and sold: plates of this dish made in the colony's kitchens and sold at this bar over the last three days. \"Over\" means far more is made than sells.");
                // PAR LEVELS: this dish's own number for the standing orders
                bool own = bar.HasPar(d);
                int par = bar.ParOf(d);
                if (Widgets.ButtonText(new Rect(row.xMax - 128f, row.y, 24f, 24f), "-")) bar.SetPar(d, own ? par - 1 : -1);
                Text.Anchor = TextAnchor.MiddleCenter;
                Rect parRect = new Rect(row.xMax - 102f, row.y, 76f, 24f);
                Widgets.Label(parRect, own ? "keep " + par : "auto");
                Text.Anchor = TextAnchor.UpperLeft;
                TooltipHandler.TipRegion(parRect, (bar.LimitOn && bar.limitDef == d ? "On a limited run: never more than " + bar.limitN + " are ordered. " : "") + "How many of this dish the standing orders keep. Auto follows the slider (" + bar.standing + "). 0: never ordered. Only used while the standing orders slider is above nothing.");
                if (Widgets.ButtonText(new Rect(row.xMax - 24f, row.y, 24f, 24f), "+")) bar.SetPar(d, own ? Mathf.Min(12, par + 1) : Mathf.Max(1, bar.standing));
                l.Gap(2f);
                if (on != was) { if (on) bar.offMenu.Remove(d); else bar.offMenu.Add(d); }
            }
            menuHeight = Mathf.Max(400f, l.CurHeight + 20f);
            l.End();
            Widgets.EndScrollView();
        }

        float menuHeight;
    }

    // The bar's book, to be read.
    public class Dialog_BarLedger : Window
    {
        Building_SushiBar bar;
        Vector2 scroll;
        float height = 900f;

        public Dialog_BarLedger(Building_SushiBar bar)
        {
            this.bar = bar;
            doCloseButton = true;
            doCloseX = true;
            absorbInputAroundWindow = false;
            closeOnClickedOutside = true;
        }

        public override Vector2 InitialSize { get { return new Vector2(680f, 740f); } }

        // A heading in grey and the lines under it; nothing at all if there are no lines (the rival's
        // heading is still shown for its button alone).
        static void Section(Listing_Standard l, string heading, List<string> lines)
        {
            if (lines.Count == 0 && heading != "The rival") return;
            BarStyle.Head(l, heading);
            Color was = GUI.color;
            GUI.color = BarStyle.Cream;
            for (int i = 0; i < lines.Count; i++) l.Label("  " + lines[i]);
            GUI.color = was;
            l.Gap(6f);
        }

        protected override float Margin { get { return 0f; } }

        static Color RepColour(float rep) { return rep < 20f ? BarStyle.Bad : rep < 50f ? BarStyle.Warn : BarStyle.Good; }

        // THE LEDGER'S FACE: five figures in a row, then the reputation as a gauge
        void Summary(Listing_Standard l)
        {
            Rect top = l.GetRect(62f);
            float gap = 8f, w = (top.width - gap * 4f) / 5f;
            float avg = bar.reviews > 0 ? bar.starSum / bar.reviews : 0f;
            BarStyle.Chip(new Rect(top.x, top.y, w, top.height), bar.reputation.ToString("0"), "reputation", RepColour(bar.reputation));
            Rect starChip = new Rect(top.x + (w + gap), top.y, w, top.height);
            BarStyle.Panel(starChip, new Color(0f, 0f, 0f, 0f));
            BarStyle.Stars(new Rect(starChip.x + 8f, starChip.y + 8f, starChip.width - 16f, 22f), avg);
            TextAnchor anchor = Text.Anchor;
            GameFont font = Text.Font;
            Color was = GUI.color;
            Text.Anchor = TextAnchor.MiddleCenter;
            Text.Font = GameFont.Tiny;
            GUI.color = BarStyle.Muted;
            Widgets.Label(new Rect(starChip.x, starChip.y + 34f, starChip.width, 24f), bar.reviews > 0 ? avg.ToString("0.0") + " over " + bar.reviews + " reviews" : "no reviews yet");
            GUI.color = was;
            Text.Anchor = anchor;
            Text.Font = font;
            BarStyle.Chip(new Rect(top.x + 2f * (w + gap), top.y, w, top.height), bar.served.ToString(), "plates served", BarStyle.Cream);
            BarStyle.Chip(new Rect(top.x + 3f * (w + gap), top.y, w, top.height), bar.earned.ToString(), "silver taken", BarStyle.Gold);
            BarStyle.Chip(new Rect(top.x + 4f * (w + gap), top.y, w, top.height), bar.walkouts.ToString(), "walked out", bar.walkouts > 0 ? BarStyle.Bad : BarStyle.Good);
            l.Gap(6f);
            BarStyle.Gauge(l.GetRect(20f), bar.reputation / 100f, RepColour(bar.reputation), "Reputation " + bar.reputation.ToString("0") + " of 100: " + Building_SushiBar.Standing(bar.reputation));
            l.Gap(6f);
        }

        // REVIEWERS: who writes, for whom, and what they last made of a bar
        void ReviewersTable(Listing_Standard l)
        {
            List<Reviewer> all = Reviewers.All;
            if (all.Count == 0) return;
            BarStyle.Head(l, "The reviewers");
            for (int i = 0; i < all.Count; i++)
            {
                Reviewer r = all[i];
                Reviewers.Preset s = Reviewers.PresetOf(r);
                Rect card = l.GetRect(46f);
                Color stripe = r.state == 2 ? BarStyle.Good : r.state == 1 ? BarStyle.Warn : new Color(BarStyle.Sea.r, BarStyle.Sea.g, BarStyle.Sea.b, 0.5f);
                BarStyle.Panel(card, stripe);
                GameFont font = Text.Font;
                Color was = GUI.color;
                Text.Font = GameFont.Small;
                GUI.color = BarStyle.Gold;
                Widgets.Label(new Rect(card.x + 10f, card.y + 3f, card.width - 130f, 22f), (r.pawn == null ? "(nobody)" : r.pawn.LabelShort) + ", " + s.title);
                Text.Font = GameFont.Tiny;
                GUI.color = BarStyle.Muted;
                Widgets.Label(new Rect(card.x + 10f, card.y + 24f, card.width - 130f, 20f), s.paper + "  -  counts as " + s.weight + "  -  " + Reviewers.Status(r) + (r.state != 0 && r.wants != null ? ", wants the " + r.wants.label : ""));
                if (r.lastStars >= 0f)
                {
                    BarStyle.Stars(new Rect(card.xMax - 112f, card.y + 6f, 100f, 18f), r.lastStars);
                    Widgets.Label(new Rect(card.xMax - 112f, card.y + 26f, 106f, 18f), (r.lastBar ?? "") + ", " + r.lastStars.ToString("0.#"));
                }
                else
                {
                    Widgets.Label(new Rect(card.xMax - 112f, card.y + 14f, 106f, 18f), "not yet reviewed");
                }
                TooltipHandler.TipRegion(card, s.about + (r.pawn != null && r.pawn.Faction != null ? "\n\nOf " + r.pawn.Faction.Name + "." : "") + (r.visits > 0 ? "\n\nVisits so far: " + r.visits + "." : ""));
                GUI.color = was;
                Text.Font = font;
                l.Gap(4f);
            }
        }

        void ReviewCard(Listing_Standard l, string line, int i)
        {
            string who, rest;
            float stars;
            if (!BarStyle.SplitReview(line, out who, out stars, out rest)) { Color w0 = GUI.color; GUI.color = BarStyle.Cream; l.Label("  " + line); GUI.color = w0; return; }
            GameFont font = Text.Font;
            Text.Font = GameFont.Small;
            float textW = l.ColumnWidth - 130f;
            float h = Mathf.Max(44f, Text.CalcHeight(rest, textW) + 26f);
            Rect card = l.GetRect(h);
            BarStyle.Panel(card, stars >= 4f ? BarStyle.Good : stars >= 3f ? BarStyle.Warn : BarStyle.Bad);
            BarStyle.Stars(new Rect(card.x + 10f, card.y + 8f, 100f, 18f), stars);
            Color was = GUI.color;
            Text.Font = GameFont.Tiny;
            GUI.color = BarStyle.Muted;
            Widgets.Label(new Rect(card.x + 10f, card.y + 26f, 110f, 18f), stars.ToString("0.#") + " stars");
            Text.Font = GameFont.Small;
            GUI.color = BarStyle.Gold;
            Widgets.Label(new Rect(card.x + 120f, card.y + 3f, textW, 22f), who);
            GUI.color = BarStyle.Cream;
            Widgets.Label(new Rect(card.x + 120f, card.y + 23f, textW, h - 24f), rest);
            GUI.color = was;
            Text.Font = font;
            l.Gap(4f);
        }

        // The regulars' cards, as a table: a line of headings, then a row for each regular.
        static readonly string[] cardHeads = new string[] { "Regular", "Usual", "Stamps", "Tab", "Bottle", "Birthday" };
        static readonly float[] cardWidths = new float[] { 0.20f, 0.30f, 0.12f, 0.15f, 0.09f, 0.14f };

        static int cardSort = -1;           // SORT THE CARDS: the column sorted by, or -1

        void CardsTable(Listing_Standard l)
        {
            List<string[]> rows = Regulars.Cards(cardSort, GenLocalDate.DayOfYear(bar.Map));
            if (rows.Count == 0) return;
            BarStyle.Head(l, "The regulars' cards");
            Color was = GUI.color;
            GUI.color = BarStyle.Muted;
            Text.Font = GameFont.Tiny;
            l.Label("A birthday is a day of the year; today is day " + (GenLocalDate.DayOfYear(bar.Map) + 1) + ". Click a heading to sort.");
            Text.Font = GameFont.Small;
            GUI.color = was;
            CardRow(l.GetRect(22f), cardHeads, true, false);
            for (int i = 0; i < rows.Count; i++) CardRow(l.GetRect(22f), rows[i], false, i % 2 == 1);
        }

        void CardRow(Rect row, string[] cells, bool heading, bool shaded)
        {
            BarStyle.Stripe(row, shaded ? 1 : 0);
            Color was = GUI.color;
            GUI.color = heading ? BarStyle.Gold : BarStyle.Cream;
            TextAnchor anchorWas = Text.Anchor;
            Text.Anchor = TextAnchor.MiddleLeft;
            bool wrapWas = Text.WordWrap;
            Text.WordWrap = false;
            float x = row.x + 4f;
            for (int c = 0; c < cells.Length && c < cardWidths.Length; c++)
            {
                float wide = (row.width - 8f) * cardWidths[c];
                Rect cell = new Rect(x, row.y, wide - 4f, row.height);
                if (heading)
                {
                    Widgets.DrawHighlightIfMouseover(cell);
                    Widgets.Label(cell, (cells[c] + (cardSort == c ? " *" : "")).Truncate(cell.width));
                    TooltipHandler.TipRegion(cell, cardSort == c ? "Sorted by this column. Click to go back to the usual order (biggest tab first)." : "Click to sort by this column.");
                    if (Widgets.ButtonInvisible(cell)) cardSort = cardSort == c ? -1 : c;
                }
                else Widgets.Label(cell, cells[c].Truncate(cell.width));
                if (!heading && Mouse.IsOver(cell)) TooltipHandler.TipRegion(cell, cardHeads[c] + ": " + cells[c]);
                x += wide;
            }
            Text.WordWrap = wrapWas;
            Text.Anchor = anchorWas;
            GUI.color = was;
        }

        public override void DoWindowContents(Rect inRect)
        {
            if (bar == null || bar.Destroyed) { Close(); return; }
            inRect = BarStyle.Frame(inRect, "The ledger", bar.Label + "  -  " + Building_SushiBar.Standing(bar.reputation), Dialog_BarMenu.Accent(bar));
            Rect body = new Rect(inRect.x, inRect.y, inRect.width, inRect.height - 50f);
            Rect view = new Rect(0f, 0f, body.width - 18f, height);
            Widgets.BeginScrollView(body, ref scroll, view);
            var l = new Listing_Standard();
            l.maxOneColumn = true;
            l.Begin(view);
            Text.Font = GameFont.Small;
            try { Summary(l); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ledger's summary: " + e, 81223753); }
            if (bar.Map != null && l.ButtonText("Open the cellar book")) Find.WindowStack.Add(new Dialog_CellarBook(bar.Map));        // CELLAR BOOK FROM THE BAR

            // The house, the staff, the rival and the regulars, each under its own heading; a heading with
            // nothing under it is not shown.
            var houseLines = new List<string>();
            if (bar.LineageLine() != null) houseLines.Add(bar.LineageLine() + (bar.lineageLeft > 0 ? " The next " + bar.lineageLeft + " plates are served on that name." : ""));
            try
            {
                // FAMILY TREE
                List<string> tree = bar.FamilyTree();
                if (tree != null) { houseLines.Add("The line of the house:"); for (int ti = 0; ti < tree.Count; ti++) houseLines.Add("      " + tree[ti]); }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the family tree: " + e, 81223688); }
            if (bar.house != null) houseLines.Add("Dish of the house: " + bar.house.label + ", a streak of " + bar.houseStreak + ", which lifts its price by " + Mathf.RoundToInt((bar.HouseFactor - 1f) * 100f) + "%.");
            if (bar.firstYear >= 0) houseLines.Add("First plate served on day " + (bar.firstDoy + 1) + " of the year " + bar.firstYear + ". The anniversary is kept each year on that day: half price, and reviews count double.");
            if (bar.rushTotal > 0) houseLines.Add("Orders the host left the bar to rush: " + (bar.rushDay == GenDate.DaysPassed ? bar.rushCount : 0) + " today, " + bar.rushTotal + " in all (more than " + Building_SushiBar.RushMost + " in a day wears the host out for the next morning).");
            { string garnishLine = bar.GarnishLine(); if (garnishLine != null) houseLines.Add(garnishLine); }
            if (bar.owlBottles + bar.owlTeas > 0) houseLines.Add("Bottles opened for night owls: " + bar.owlBottles + " (" + bar.owlAfterMidnight + " after midnight)" + (bar.owlTeas > 0 ? "; " + bar.owlTeas + " asked and had to take tea." : "."));
            if (bar.tastingSold > 0) houseLines.Add("Tasting plates sold: " + bar.tastingSold + ", and " + Mathf.Min(bar.tastingStayed, bar.tastingSold) + " of those diners stayed to be served (" + (100f * Mathf.Min(bar.tastingStayed, bar.tastingSold) / bar.tastingSold).ToString("0") + "%); " + (Mathf.Max(0, bar.tastingStayed - bar.tastingGiven) * 6) + " silver from the plates" + (bar.tastingGiven > 0 ? ", and " + bar.tastingGiven + " given on the house." : "."));
            if (bar.pauperPickles > 0) houseLines.Add("Dishes of pickles given to a thin purse as the whole garnish, and not billed: " + bar.pauperPickles + ".");
            if (bar.icedSakes > 0) houseLines.Add("Cups of sake poured over ice on hot days: " + bar.icedSakes + (bar.iceCups > 0 ? " (" + bar.iceCups + " cups left in the block that is started)." : "."));
            if (bar.icedTeas > 0) houseLines.Add("Pots of tea poured over ice in summer: " + bar.icedTeas + ".");
            if (!bar.wonLine.NullOrEmpty()) houseLines.Add("Won from another bar. " + bar.wonLine);
            if (!bar.lostLine.NullOrEmpty()) houseLines.Add("Lost to another bar. " + bar.lostLine);
            if (bar.Eldest != null) houseLines.Add("Longest-standing follower: " + bar.Eldest.LabelShort + ". On followers' night they propose the toast.");      // THE FOLLOWER'S SEAT
            Section(l, "The house", houseLines);

            var staffLines = new List<string>();
            if (bar.jarSilver >= 0.05f || bar.jarNames.Count > 0) staffLines.Add("Tips jar tonight: " + bar.jarSilver.ToString("0.#") + " silver so far, between " + bar.jarNames.Count + " of the staff.");
            if (!bar.jarLine.NullOrEmpty()) staffLines.Add("Last tips jar: " + bar.jarLine + ".");
            string praise = bar.PraiseLine();
            if (praise != null) staffLines.Add("Cooks named in five-star reviews: " + praise + "." + (bar.fanOf != null ? " An admirer of " + bar.fanOf + " is expected." : ""));
            Section(l, "The staff", staffLines);
            try { ReviewersTable(l); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the reviewers in the ledger: " + e, 81223754); }
            try
            {
                // THE BAR POURS EVERYTHING
                var drinkLines = new List<string>();
                int total = 0;
                for (int k = 0; k < BarDrinks.Count; k++) total += bar.PouredOf(k);
                for (int k = 0; k < BarDrinks.Count; k++)
                {
                    int n = bar.PouredOf(k);
                    if (n > 0) drinkLines.Add(BarDrinks.Plural[k].CapitalizeFirst() + ": " + n + " poured (" + Mathf.RoundToInt(100f * n / Mathf.Max(1, total)) + "%)" + (bar.DrinkOff(k) ? ", struck off the list now" : ""));
                }
                if (drinkLines.Count > 0) Section(l, "The drinks", drinkLines);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drinks in the ledger: " + e, 81223805); }

            var rivalLines = new List<string>();
            if (Rival.LedgerLine() != null) rivalLines.Add(Rival.LedgerLine());
            string poachLine = Rival.PoachLine();
            if (Rival.GuestCookLine() != null) rivalLines.Add(Rival.GuestCookLine());
            if (rivalLines.Count > 0 || poachLine != null)
            {
                Section(l, "The rival", rivalLines);
                if (poachLine != null && l.ButtonText(poachLine)) Rival.PayBonus(bar);
            }

            var regularLines = new List<string>();
            if (Regulars.TabTotal() > 0) regularLines.Add("Owed on regulars' tabs: " + Regulars.TabTotal() + " silver.");
            if (Regulars.DebtLine() != null) regularLines.Add(Regulars.DebtLine());
            if (bar.roundsPoured > 0) regularLines.Add("Rounds stood for the bar from a kept bottle: " + bar.roundsPoured + ".");
            BarWorld giftWorld = BarWorld.Get;
            if (giftWorld != null && (giftWorld.birthdaysKept > 0 || giftWorld.birthdaysMissed > 0))
                regularLines.Add("Regulars' birthdays (all bars): " + giftWorld.birthdaysKept + " kept, " + giftWorld.birthdaysMissed + " missed, " + giftWorld.giftsLeft + (giftWorld.giftsLeft == 1 ? " gift" : " gifts") + " left in thanks" + (giftWorld.giftOwed != null && giftWorld.giftOwed.Count > 0 ? ", " + giftWorld.giftOwed.Count + " still to come" : "") + ".");
            if (bar.heldBack > 0) regularLines.Add("Plates of old fish held back from the critic and magnates, a fresher one sent instead: " + bar.heldBack + ".");
            Section(l, "The regulars", regularLines);
            List<string> complaintLines = bar.ComplaintLines();
            if (complaintLines.Count > 0) Section(l, "The complaint book", complaintLines);
            try
            {
                // THE REMINDER
                string noteLine = Regulars.ReminderLine();
                if (noteLine != null && l.ButtonText(noteLine)) Regulars.SendReminder(bar);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the reminder: " + e, 81223626); }
            try
            {
                // LAPSED REGULARS
                string lapsedLine = Regulars.LapsedLine(bar);
                if (lapsedLine != null && l.ButtonText(lapsedLine)) Regulars.WriteTo(bar);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lapsed regulars: " + e, 81223629); }
            try { CardsTable(l); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] The ledger could not draw the regulars' cards: " + e, 81223489); }
            Color headWas = GUI.color;
            BarStyle.Head(l, "Takings, day by day (today on the right)");
            if (bar.dayTakings.Count == 0) { GUI.color = BarStyle.Muted; l.Label("  Nothing yet."); GUI.color = headWas; }
            else
            {
                int best = 0;
                for (int i = 0; i < bar.dayTakings.Count; i++) if (bar.dayTakings[i] > best) best = bar.dayTakings[i];
                BarStyle.Columns(l.GetRect(96f), bar.dayTakings);
                GUI.color = BarStyle.Gold;
                l.Label("  Best day of these: " + best + " silver.");
                GUI.color = headWas;
            }

            BarStyle.Head(l, "Sold, most first");
            if (bar.soldDefs.Count == 0) { GUI.color = BarStyle.Muted; l.Label("  Nothing yet."); GUI.color = headWas; }
            else
            {
                var order = new List<int>();
                for (int i = 0; i < bar.soldDefs.Count && i < bar.soldCounts.Count; i++) order.Add(i);
                order.Sort(delegate(int a, int b) { return bar.soldCounts[b].CompareTo(bar.soldCounts[a]); });
                int most = order.Count > 0 ? Mathf.Max(1, bar.soldCounts[order[0]]) : 1;
                for (int k = 0; k < order.Count; k++)
                {
                    ThingDef d = bar.soldDefs[order[k]];
                    if (d == null) continue;
                    int taste = Diners.StyleOf(d);
                    Rect row = l.GetRect(22f);
                    BarStyle.Stripe(row, k);
                    BarStyle.Line(new Rect(row.x + 4f, row.y + 6f, 10f, 10f), BarStyle.TasteColour(taste));
                    GUI.color = BarStyle.Cream;
                    Widgets.Label(new Rect(row.x + 20f, row.y + 1f, row.width * 0.55f - 20f, 22f), (d.LabelCap + "  (" + Diners.TasteLabel(taste) + ")").Truncate(row.width * 0.55f - 20f));
                    GUI.color = headWas;
                    BarStyle.Gauge(new Rect(row.x + row.width * 0.55f, row.y + 3f, row.width * 0.45f - 4f, 16f), bar.soldCounts[order[k]] / (float)most, BarStyle.TasteColour(taste), bar.soldCounts[order[k]] + " sold");
                }
            }

            BarStyle.Head(l, "What diners came wanting");
            bool any = false;
            int row2 = 0;
            for (int t = 0; t < bar.tasteAsked.Count && t < 6; t++)
            {
                if (bar.tasteAsked[t] == 0) continue;
                any = true;
                int unmet = t < bar.tasteUnmet.Count ? bar.tasteUnmet[t] : 0;
                int asked = bar.tasteAsked[t];
                bool short_ = t != Diners.Any && unmet * 3 > asked;
                Rect row = l.GetRect(22f);
                BarStyle.Stripe(row, row2++);
                BarStyle.Line(new Rect(row.x + 4f, row.y + 6f, 10f, 10f), BarStyle.TasteColour(t));
                GUI.color = short_ ? BarStyle.Warn : BarStyle.Cream;
                Widgets.Label(new Rect(row.x + 20f, row.y + 1f, row.width * 0.4f - 20f, 22f), Diners.TasteLabel(t).CapitalizeFirst() + (short_ ? ": stock more" : ""));
                GUI.color = headWas;
                if (t == Diners.Any) BarStyle.Gauge(new Rect(row.x + row.width * 0.4f, row.y + 3f, row.width * 0.6f - 4f, 16f), 1f, BarStyle.TasteColour(t), asked + " diners, happy with anything");
                else BarStyle.Gauge(new Rect(row.x + row.width * 0.4f, row.y + 3f, row.width * 0.6f - 4f, 16f), (asked - unmet) / (float)asked, short_ ? BarStyle.Warn : BarStyle.Good, asked + " diners, " + unmet + " went without");
            }
            if (!any) { GUI.color = BarStyle.Muted; l.Label("  Nobody yet."); GUI.color = headWas; }

            BarStyle.Head(l, "The last reviews, newest first");
            if (bar.lastReviews.Count == 0) { GUI.color = BarStyle.Muted; l.Label("  None yet."); GUI.color = headWas; }
            for (int i = bar.lastReviews.Count - 1; i >= 0; i--) ReviewCard(l, bar.lastReviews[i], i);
            height = Mathf.Max(400f, l.CurHeight + 20f);
            l.End();
            Widgets.EndScrollView();
        }
    }

    // Runs the bars of one map, and knows who is a guest there and who has eaten already.
    public class BarMap : MapComponent
    {
        const int Again = 45000;            // a diner does not come back sooner than this
        Dictionary<int, int> dined = new Dictionary<int, int>();

        public List<Building_SushiBar> bars = new List<Building_SushiBar>();
        static readonly string[] ticketNames = { "Any", "Raw", "Fried", "Grilled", "Stew", "Grand" };
        static Material[] ticketMat;
        static Material ringMat;            // RING ON THE TICKET
        static Material courseMat;          // COURSES ON THE TICKET: the pip
        static Material barBack, barGood, barMid, barBad;

        public BarMap(Map map) : base(map) { }

        // The tickets over waiting diners, for the map on screen.
        List<Thing> plates = new List<Thing>();             // dishes of masterwork quality or better lying on this map
        static List<ThingDef> dishDefs;
        static Material rimMat, glowMat;

        void FindPlates()
        {
            if (dishDefs == null)
            {
                dishDefs = new List<ThingDef>();
                foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading) if (Dishes.IsDish(d)) dishDefs.Add(d);
            }
            plates.Clear();
            for (int i = 0; i < dishDefs.Count; i++)
            {
                List<Thing> all = map.listerThings.ThingsOfDef(dishDefs[i]);
                for (int k = 0; k < all.Count; k++)
                {
                    CompQuality q = all[k] == null ? null : all[k].TryGetComp<CompQuality>();
                    if (q != null && q.Quality >= QualityCategory.Masterwork) plates.Add(all[k]);
                }
            }
        }

        void DrawPlates()
        {
            if (plates.Count == 0) return;
            if (rimMat == null)
            {
                rimMat = MaterialPool.MatFrom("OpenSeas/Cooking/PlateRim", ShaderDatabase.Transparent);
                glowMat = MaterialPool.MatFrom("OpenSeas/Cooking/PlateGlow", ShaderDatabase.MoteGlow);
            }
            CellRect view = Find.CameraDriver.CurrentViewRect;
            float y = AltitudeLayer.ItemImportant.AltitudeFor() + 0.01f;
            for (int i = 0; i < plates.Count; i++)
            {
                Thing t = plates[i];
                if (t == null || t.Destroyed || !t.Spawned || t.Map != map || !view.Contains(t.Position) || t.Position.Fogged(map)) continue;
                CompQuality q = t.TryGetComp<CompQuality>();
                if (q == null) continue;
                Vector3 at = t.DrawPos;
                float size = t.def.graphicData == null ? 1f : Mathf.Max(t.def.graphicData.drawSize.x, t.def.graphicData.drawSize.y);
                if (q.Quality >= QualityCategory.Legendary)
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z), Quaternion.identity, new Vector3(size * 1.7f, 1f, size * 1.7f)), glowMat, 0);
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y + 0.002f, at.z), Quaternion.identity, new Vector3(size * 1.2f, 1f, size * 1.2f)), rimMat, 0);
            }
        }

        // The fireworks: each burst a place, a colour and the moment it went up.
        const float BurstLife = 1.5f;
        static Material[] burstMats;
        readonly List<Vector3> burstAt = new List<Vector3>();
        readonly List<float> burstBorn = new List<float>();
        readonly List<int> burstKind = new List<int>();
        int burstNext;

        public void Burst(Vector3 at) { Burst(at, burstNext++ % 3); }

        // FIREWORKS FOR A WEDDING: a burst of a chosen colour (0 red, 1 gold, 2 blue, 3 white)
        public void Burst(Vector3 at, int kind)
        {
            burstAt.Add(at); burstBorn.Add(Time.realtimeSinceStartup); burstKind.Add(Mathf.Clamp(kind, 0, 3));
            while (burstAt.Count > 24) { burstAt.RemoveAt(0); burstBorn.RemoveAt(0); burstKind.RemoveAt(0); }
        }

        void DrawBursts()
        {
            if (burstAt.Count == 0) return;
            if (burstMats == null)
                burstMats = new Material[]
                {
                    MaterialPool.MatFrom("OpenSeas/Cooking/FireworkRed", ShaderDatabase.MoteGlow),
                    MaterialPool.MatFrom("OpenSeas/Cooking/FireworkGold", ShaderDatabase.MoteGlow),
                    MaterialPool.MatFrom("OpenSeas/Cooking/FireworkBlue", ShaderDatabase.MoteGlow),
                    MaterialPool.MatFrom("OpenSeas/Cooking/FireworkWhite", ShaderDatabase.MoteGlow)
                };
            float now = Time.realtimeSinceStartup;
            float y = AltitudeLayer.MetaOverlays.AltitudeFor();
            for (int i = burstAt.Count - 1; i >= 0; i--)
            {
                float k = (now - burstBorn[i]) / BurstLife;
                if (k >= 1f || k < 0f) { burstAt.RemoveAt(i); burstBorn.RemoveAt(i); burstKind.RemoveAt(i); continue; }
                float open = 1f - (1f - k) * (1f - k);              // fast at first, then hanging
                float size = Mathf.Lerp(0.8f, 6f, open);
                float alpha = k < 0.35f ? 1f : 1f - (k - 0.35f) / 0.65f;
                Material m = FadedMaterialPool.FadedVersionOf(burstMats[burstKind[i]], alpha);
                Vector3 at = burstAt[i];
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z - 0.6f * k), Quaternion.identity, new Vector3(size, 1f, size)), m, 0);
            }
        }

        // The gold seal on every certificate whose bar's last inspection was clean.
        static Material sealMat;
        static ThingDef certDef;
        static bool certLooked;
        // LANTERN LIT: a warm glow over each lantern by a bar on its late shift
        static Material lateGlowMat;
        void DrawLateLanterns()
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_BarLantern");
            if (def == null) return;
            List<Thing> lanterns = null;
            CellRect view = Find.CameraDriver.CurrentViewRect;
            foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (bar == null || !bar.Spawned || !bar.lateOn) continue;
                if (lanterns == null) lanterns = map.listerThings.ThingsOfDef(def);
                for (int i = 0; i < lanterns.Count; i++)
                {
                    Thing t = lanterns[i];
                    if (t == null || !t.Spawned || !view.Contains(t.Position) || t.Position.Fogged(map) || !t.Position.InHorDistOf(bar.Position, BarProgress.DecorRadius)) continue;
                    if (lateGlowMat == null) lateGlowMat = MaterialPool.MatFrom("OpenSeas/Cooking/FestivalGlow", ShaderDatabase.MoteGlow, new Color(1f, 0.78f, 0.42f, 0.8f));
                    float size = 2.6f + 0.25f * Mathf.Sin(Time.realtimeSinceStartup * 1.3f + t.thingIDNumber);
                    Vector3 at = t.DrawPos; at.y = AltitudeLayer.MoteOverhead.AltitudeFor();
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.identity, new Vector3(size, 1f, size)), lateGlowMat, 0);
                }
            }
        }
        void DrawTankFish()
        {
            List<ThingDef> tds = BarProgress.TankDefs();
            CellRect view = Find.CameraDriver.CurrentViewRect;
            float y = AltitudeLayer.BuildingOnTop.AltitudeFor() + 0.02f;
            float time = Time.realtimeSinceStartup;
            for (int d = 0; d < tds.Count; d++)
            {
                List<Thing> tanks = map.listerThings.ThingsOfDef(tds[d]);
                for (int i = 0; i < tanks.Count; i++)
                {
                    Thing tank = tanks[i];
                    if (tank == null || !tank.Spawned || !view.Contains(tank.Position) || tank.Position.Fogged(map)) continue;
                    CellRect rect = tank.OccupiedRect();
                    Vector3 mid = tank.DrawPos;
                    float rx = Mathf.Max(0.18f, rect.Width * 0.5f - 0.3f), rz = Mathf.Max(0.14f, rect.Height * 0.5f - 0.32f);
                    int shown = 0;
                    // THE TANK AT FEEDING TIME: how far into the corner the fish are (0 none, 1 all the way)
                    float rush = 0f;
                    int nowTick = Find.TickManager.TicksGame;
                    for (int b = 0; b < bars.Count; b++)
                    {
                        Building_SushiBar fb = bars[b];
                        if (fb == null || !fb.Spawned || fb.feedRush <= nowTick || !tank.Position.InHorDistOf(fb.Position, BarProgress.DecorRadius)) continue;
                        int left = fb.feedRush - nowTick, gone = Building_SushiBar.RushTicks - left;
                        rush = Mathf.Max(rush, Mathf.Clamp01(Mathf.Min(left, gone) / 60f));
                    }
                    Vector3 corner = new Vector3(mid.x + rx * 0.85f, y, mid.z + rz * 0.7f);
                    if (rush > 0f)
                    {
                        if (!bubbleLooked) { bubbleLooked = true; if (ContentFinder<Texture2D>.Get("OpenSeas/Cooking/TankBubble", false) != null) bubbleMat = MaterialPool.MatFrom("OpenSeas/Cooking/TankBubble", ShaderDatabase.Transparent); }
                        if (bubbleMat != null)
                            for (int b = 0; b < 4; b++)
                            {
                                float up = Mathf.Repeat(time * (0.5f + b * 0.13f) + b * 0.29f, 1f);
                                float size = (0.07f + b * 0.015f) * rush;
                                Vector3 bp = new Vector3(corner.x - 0.12f + b * 0.07f + Mathf.Sin(time * 3f + b) * 0.02f, y + 0.01f, corner.z - 0.12f + up * 0.3f);
                                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(bp, Quaternion.identity, new Vector3(size, 1f, size)), bubbleMat, 0);
                            }
                    }
                    foreach (IntVec3 c in rect)
                    {
                        List<Thing> here = c.GetThingList(map);
                        for (int k = 0; k < here.Count && shown < 6; k++)
                        {
                            Thing t = here[k];
                            if (t == null || t.def.category != ThingCategory.Item || FishTiers.Of(t.def) < 0 || t.def.graphic == null) continue;
                            Material m = t.def.graphic.MatSingle;
                            CompFishGrade g = t.TryGetComp<CompFishGrade>();
                            if (g != null) m = FishGrade.VariantNow(m, g.look);
                            if (m == null) continue;
                            float phase = (t.thingIDNumber % 97) * 0.37f, pace = 0.35f + (t.thingIDNumber % 5) * 0.06f;
                            float a = time * pace + phase;
                            Vector3 at = new Vector3(mid.x + Mathf.Cos(a) * rx, y + shown * 0.001f, mid.z + Mathf.Sin(a * 1.3f) * rz);
                            bool left = Mathf.Sin(a) > 0f;          // heading the way it is going
                            if (rush > 0f)
                            {
                                Vector3 to = new Vector3(corner.x - 0.1f - (shown % 3) * 0.13f + Mathf.Sin(time * 5f + phase) * 0.04f, at.y, corner.z - (shown / 3) * 0.14f + Mathf.Cos(time * 4f + phase) * 0.03f);
                                at = Vector3.Lerp(at, to, rush);
                                if (rush > 0.5f) left = false;      // all noses to the food
                            }
                            Graphics.DrawMesh(left ? MeshPool.plane10Flip : MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.identity, new Vector3(0.5f, 1f, 0.5f)), m, 0);
                            if (Building_SushiBar.Spoken(t, null))
                            {
                                if (!tagLooked) { tagLooked = true; if (ContentFinder<Texture2D>.Get("OpenSeas/Cooking/SpokenTag", false) != null) tagMat = MaterialPool.MatFrom("OpenSeas/Cooking/SpokenTag", ShaderDatabase.Transparent); }
                                if (tagMat != null) Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x + 0.12f, at.y + 0.0005f, at.z + 0.2f), Quaternion.identity, new Vector3(0.3f, 1f, 0.3f)), tagMat, 0);
                            }
                            shown++;
                        }
                    }
                }
            }
        }
        static Material bubbleMat;      // THE TANK AT FEEDING TIME: a bubble rising where the food went in
        static bool bubbleLooked;
        static Material tagMat;         // RESERVED IN THE TANK: the paper tag over a fish that is spoken for
        static bool tagLooked;

        // SEASONAL DRESS FOR THE BAR
        static readonly string[] dressNames = { "Spring", "Summer", "Fall", "Winter" };
        static Material[] dressMats;

        // THE DISPLAY CASE (DisplayCase.cs): the plate on show, drawn small inside the glass.
        void DrawCases()
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Building_DisplayCase.DefName);
            if (def == null) return;
            List<Thing> all = map.listerThings.ThingsOfDef(def);
            if (all.Count == 0) return;
            CellRect view = Find.CameraDriver.CurrentViewRect;
            float y = AltitudeLayer.BuildingOnTop.AltitudeFor() + 0.01f;
            for (int i = 0; i < all.Count; i++)
            {
                Building_DisplayCase c = all[i] as Building_DisplayCase;
                if (c == null || !c.Spawned || !view.Contains(c.Position) || c.Position.Fogged(map)) continue;
                Thing t = c.Shown;
                if (t == null || t.Graphic == null) continue;
                Material m = t.Graphic.MatSingle;
                if (m == null) continue;
                Vector3 at = c.DrawPos;
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z + 0.05f), Quaternion.identity, new Vector3(0.55f, 1f, 0.55f)), m, 0);
            }
        }

        // HOUSE COLOURS: the nearest coloured bar's crest on each noren and lantern.
        static Material[] crestMats;
        static readonly string[] crestOn = { "OS_Noren", "OS_BarLantern" };
        void DrawCrests()
        {
            bool any = false;
            for (int b = 0; b < bars.Count && !any; b++) if (bars[b] != null && bars[b].HouseColourNow > 0) any = true;
            if (!any) return;
            if (crestMats == null)
            {
                crestMats = new Material[Building_SushiBar.HouseColours.Length];
                if (ContentFinder<Texture2D>.Get("OpenSeas/Cooking/HouseCrest", false) != null)
                    for (int i = 1; i < crestMats.Length; i++) crestMats[i] = MaterialPool.MatFrom("OpenSeas/Cooking/HouseCrest", ShaderDatabase.Transparent, Building_SushiBar.HouseColours[i]);
            }
            CellRect view = Find.CameraDriver.CurrentViewRect;
            float y = AltitudeLayer.BuildingOnTop.AltitudeFor() + 0.02f;
            for (int k = 0; k < crestOn.Length; k++)
            {
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(crestOn[k]);
                if (def == null) continue;
                List<Thing> things = map.listerThings.ThingsOfDef(def);
                for (int t = 0; t < things.Count; t++)
                {
                    Thing th = things[t];
                    if (th == null || !th.Spawned || !view.Contains(th.Position) || th.Position.Fogged(map)) continue;
                    int colour = 0;
                    float nearest = 9999f;
                    for (int b = 0; b < bars.Count; b++)
                    {
                        Building_SushiBar bar = bars[b];
                        if (bar == null || !bar.Spawned) continue;
                        float dist = th.Position.DistanceTo(bar.Position);
                        if (dist <= BarProgress.DecorRadius && dist < nearest) { nearest = dist; colour = bar.HouseColourNow; }
                    }
                    if (colour <= 0 || crestMats[colour] == null) continue;
                    Vector3 at = th.DrawPos;
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z + (k == 0 ? 0.05f : -0.05f)), Quaternion.identity, new Vector3(0.3f, 1f, 0.3f)), crestMats[colour], 0);
                }
            }
        }

        // THE TROPHY BOARD: the mounted fish, over its board, in the colours of its look.
        static Material[] trophyMats;
        static ThingDef trophyDef;
        static bool trophyLooked;
        void DrawTrophies()
        {
            if (!trophyLooked) { trophyLooked = true; trophyDef = DefDatabase<ThingDef>.GetNamedSilentFail(Building_TrophyBoard.DefName); }
            if (trophyDef == null) return;
            List<Thing> boards = map.listerThings.ThingsOfDef(trophyDef);
            if (boards.Count == 0) return;
            if (trophyMats == null)
            {
                trophyMats = new Material[]
                {
                    MaterialPool.MatFrom("OpenSeas/Cooking/TrophyFish", ShaderDatabase.Transparent, new Color(0.72f, 0.78f, 0.84f)),
                    MaterialPool.MatFrom("OpenSeas/Cooking/TrophyFish", ShaderDatabase.Transparent, new Color(0.96f, 0.95f, 0.9f)),
                    MaterialPool.MatFrom("OpenSeas/Cooking/TrophyFish", ShaderDatabase.Transparent, new Color(0.95f, 0.62f, 0.9f)),
                    MaterialPool.MatFrom("OpenSeas/Cooking/TrophyFish", ShaderDatabase.Transparent, new Color(0.24f, 0.24f, 0.28f))
                };
            }
            CellRect view = Find.CameraDriver.CurrentViewRect;
            float y = AltitudeLayer.BuildingOnTop.AltitudeFor() + 0.01f;
            for (int i = 0; i < boards.Count; i++)
            {
                Building_TrophyBoard b = boards[i] as Building_TrophyBoard;
                if (b == null || !b.Spawned || !b.Mounted || !view.Contains(b.Position) || b.Position.Fogged(map)) continue;
                int k = b.look == FishGrade.Pale ? 1 : b.look == FishGrade.Rainbow ? 2 : b.look == FishGrade.Blackened ? 3 : 0;
                Vector3 at = b.DrawPos;
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z + 0.08f), Quaternion.identity, new Vector3(0.8f, 1f, 0.8f)), trophyMats[k], 0);
            }
        }

        // THE GOLD CARD'S SEAT: a brass plate at each seat a gold-card regular has named.
        static Material brassMat;
        static bool brassTried;
        void DrawBrassPlates()
        {
            if (!brassTried)
            {
                brassTried = true;
                if (ContentFinder<Texture2D>.Get("OpenSeas/Cooking/BrassPlate", false) != null) brassMat = MaterialPool.MatFrom("OpenSeas/Cooking/BrassPlate", ShaderDatabase.Transparent);
            }
            if (brassMat == null) return;
            CellRect view = Find.CameraDriver.CurrentViewRect;
            float y = AltitudeLayer.FloorEmplacement.AltitudeFor() + 0.02f;
            for (int b = 0; b < bars.Count; b++)
            {
                Building_SushiBar bar = bars[b];
                if (bar == null || !bar.Spawned || bar.goldSeats == null) continue;
                for (int i = 0; i < bar.goldSeats.Count; i++)
                {
                    IntVec3 c = bar.goldSeats[i];
                    if (!c.InBounds(map) || !view.Contains(c) || c.Fogged(map)) continue;
                    Vector3 at = c.ToVector3Shifted();
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z - 0.36f), Quaternion.identity, new Vector3(0.45f, 1f, 0.45f)), brassMat, 0);
                }
            }
        }

        // CLOSED SIGN: a small board on the counter of a bar that is shut.
        static Material closedMat;
        static bool closedTried;
        void DrawClosed()
        {
            if (!closedTried)
            {
                closedTried = true;
                if (ContentFinder<Texture2D>.Get("OpenSeas/Cooking/ClosedSign", false) != null) closedMat = MaterialPool.MatFrom("OpenSeas/Cooking/ClosedSign", ShaderDatabase.Transparent);
            }
            if (closedMat == null) return;
            CellRect view = Find.CameraDriver.CurrentViewRect;
            float y = AltitudeLayer.BuildingOnTop.AltitudeFor() + 0.011f;
            for (int b = 0; b < bars.Count; b++)
            {
                Building_SushiBar bar = bars[b];
                if (bar == null || !bar.Spawned || !view.Contains(bar.Position) || bar.Position.Fogged(map)) continue;
                if (bar.open && bar.Hours) continue;
                if (bar.AnySeated) continue;
                Vector3 at = bar.DrawPos;
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z + 0.05f), Quaternion.identity, new Vector3(0.6f, 1f, 0.6f)), closedMat, 0);
            }
        }

        void DrawDress()
        {
            if (dressMats == null)
            {
                dressMats = new Material[dressNames.Length];
                for (int i = 0; i < dressNames.Length; i++)
                    dressMats[i] = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/Dress_" + dressNames[i], false) == null ? null : MaterialPool.MatFrom("OpenSeas/Cooking/Dress_" + dressNames[i], ShaderDatabase.Transparent);
            }
            Season season = GenLocalDate.Season(map);
            int k = season == Season.Spring ? 0 : season == Season.Summer || season == Season.PermanentSummer ? 1 : season == Season.Fall ? 2 : season == Season.Winter || season == Season.PermanentWinter ? 3 : -1;
            if (k < 0 || dressMats[k] == null) return;
            CellRect view = Find.CameraDriver.CurrentViewRect;
            float y = AltitudeLayer.BuildingOnTop.AltitudeFor() + 0.012f;
            for (int b = 0; b < bars.Count; b++)
            {
                Building_SushiBar bar = bars[b];
                if (bar == null || !bar.Spawned || !view.Contains(bar.Position) || bar.Position.Fogged(map)) continue;
                IntVec2 sz = bar.RotatedSize;
                Vector3 at = bar.DrawPos;
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x + sz.x * 0.5f - 0.25f, y, at.z + sz.z * 0.5f + 0.2f), Quaternion.identity, new Vector3(0.8f, 1f, 0.8f)), dressMats[k], 0);
            }
        }

        // SPRING AND AUTUMN: a string of five paper lights over each bar that is keeping a festival, in the night's colour.
        static Material[] festMats;
        void DrawFestivalLights()
        {
            CellRect view = Find.CameraDriver.CurrentViewRect;
            float y = AltitudeLayer.MetaOverlays.AltitudeFor();
            float t = Time.realtimeSinceStartup;
            foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                if (bar == null || !bar.Spawned || !bar.FestivalNow || !view.Contains(bar.Position)) continue;
                if (festMats == null)
                {
                    festMats = new Material[4];
                    for (int k = 0; k < 4; k++) festMats[k] = MaterialPool.MatFrom("OpenSeas/Cooking/FestivalGlow", ShaderDatabase.MoteGlow, Building_SushiBar.FestivalColours[k]);
                }
                Material m = festMats[bar.FestivalKind];
                Vector3 at = bar.DrawPos;
                for (int i = 0; i < 5; i++)
                {
                    float x = at.x + (i - 2) * 0.7f;
                    float sag = 0.12f * (2 - Mathf.Abs(i - 2));            // the string hangs lowest in the middle
                    float z = at.z + 1.35f - sag + 0.04f * Mathf.Sin(t * 1.3f + i * 1.1f);
                    float size = 0.55f + 0.04f * Mathf.Sin(t * 2.1f + i * 0.7f);
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.identity, new Vector3(size, 1f, size)), m, 0);
                }
            }
        }

        static Material giltMat;
        void DrawCertificates()
        {
            if (!certLooked) { certLooked = true; certDef = DefDatabase<ThingDef>.GetNamedSilentFail(Building_BarCertificate.DefName); }
            if (certDef == null) return;
            List<Thing> certs = map.listerThings.ThingsOfDef(certDef);
            if (certs.Count == 0) return;
            if (sealMat == null) sealMat = MaterialPool.MatFrom("OpenSeas/Cooking/CertificateSeal", ShaderDatabase.Transparent);
            CellRect view = Find.CameraDriver.CurrentViewRect;
            float y = AltitudeLayer.BuildingOnTop.AltitudeFor() + 0.01f;
            for (int i = 0; i < certs.Count; i++)
            {
                Thing t = certs[i];
                if (t == null || !t.Spawned || !view.Contains(t.Position) || t.Position.Fogged(map)) continue;
                Vector3 at = t.DrawPos;
                Building_SushiBar certBar = Building_BarCertificate.BarOf(t);
                if (certBar != null && certBar.cleanBills >= Building_BarCertificate.GiltAt)
                {
                    // TEN CLEAN BILLS: the gilt frame, under the seal
                    if (giltMat == null) giltMat = MaterialPool.MatFrom("OpenSeas/Cooking/CertificateGilt", ShaderDatabase.Transparent);
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y - 0.005f, at.z), Quaternion.identity, Vector3.one), giltMat, 0);
                }
                if (certBar == null || !certBar.cleanNow) continue;
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z), Quaternion.identity, Vector3.one), sealMat, 0);
            }
        }

        // The kept bottles on every bottle shelf: one for each keeper, three to a shelf, in three glazes by turns.
        static Material[] bottleMats;
        static ThingDef shelfDef;
        static bool shelfLooked;
        void DrawShelves()
        {
            if (!shelfLooked) { shelfLooked = true; shelfDef = DefDatabase<ThingDef>.GetNamedSilentFail(Building_BottleShelf.DefName); }
            if (shelfDef == null) return;
            List<Thing> shelves = map.listerThings.ThingsOfDef(shelfDef);
            if (shelves.Count == 0) return;
            int n = Building_BottleShelf.Shown();
            if (n <= 0) return;
            if (bottleMats == null)
                bottleMats = new Material[]
                {
                    MaterialPool.MatFrom("OpenSeas/Cooking/ShelfBottle", ShaderDatabase.Transparent, new Color(0.55f, 0.75f, 0.6f)),
                    MaterialPool.MatFrom("OpenSeas/Cooking/ShelfBottle", ShaderDatabase.Transparent, new Color(0.9f, 0.86f, 0.74f)),
                    MaterialPool.MatFrom("OpenSeas/Cooking/ShelfBottle", ShaderDatabase.Transparent, new Color(0.5f, 0.62f, 0.85f))
                };
            CellRect view = Find.CameraDriver.CurrentViewRect;
            float y = AltitudeLayer.BuildingOnTop.AltitudeFor() + 0.01f;
            for (int i = 0; i < shelves.Count; i++)
            {
                Thing t = shelves[i];
                if (t == null || !t.Spawned || !view.Contains(t.Position) || t.Position.Fogged(map)) continue;
                Vector3 at = t.DrawPos;
                for (int k = 0; k < n; k++)
                {
                    float x = at.x - 0.24f + 0.24f * (k % 3);
                    float z = at.z + (k < 3 ? 0.2f : -0.2f);
                    // NAME TAGS ON THE BOTTLES: a bottle with two pours or fewer left leans
                    Quaternion lean = Regulars.BottleLeft(k) <= 2 ? Quaternion.AngleAxis(24f, Vector3.up) : Quaternion.identity;
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(x, y, z), lean, new Vector3(0.22f, 1f, 0.36f)), bottleMats[k % 3], 0);
                }
            }
        }

        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map) return;
            try { DrawPlates(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the rims of the best dishes: " + e, 81223452); }
            try { DrawBursts(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the fireworks: " + e, 81223484); }
            try { DrawFestivalLights(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the festival lights: " + e, 81223616); }
            try { DrawCertificates(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the certificate's seal: " + e, 81223481); }
            try { DrawTrophies(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the trophy boards: " + e, 81223635); }
            try { DrawLateLanterns(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the lit lanterns: " + e, 81223687); }
            try { DrawTankFish(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the fish in the tanks: " + e, 81223510); }
            try { DrawShelves(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the kept bottles: " + e, 81223474); }
            try { DrawCases(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the display cases: " + e, 81223560); }
            if (bars.Count == 0) return;
            try { DrawCrests(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the house crests: " + e, 81223575); }
            try { DrawBrassPlates(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the brass plates: " + e, 81223631); }
            try { DrawClosed(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the closed sign: " + e, 81223566); }
            try { DrawDress(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the bar's seasonal dress: " + e, 81223557); }
            try { DrawTickets(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the order tickets: " + e, 81223390); }
            try { DrawSigns(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the signboards: " + e, 81223406); }
        }

        // A PAINTED STAR: the stars as pictures under the name, the word of the evening under them. False if the
        // pictures are not there, so the caller can fall back on the asterisks.
        static Texture2D starTex, starHalfTex;
        static bool starLooked;
        bool DrawStars(Building_SushiBar bar, Vector2 screen)
        {
            if (!starLooked)
            {
                starLooked = true;
                starTex = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/StarGold", false);
                starHalfTex = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/StarHalf", false);
            }
            if (starTex == null || starHalfTex == null) return false;
            int halves = bar.HalfStars;
            int shown = (halves + 1) / 2;
            const float size = 12f, gap = 1f;
            float wide = shown * size + (shown - 1) * gap;
            float x = screen.x - wide / 2f, y = screen.y + 9f;
            Color was = GUI.color;
            GUI.color = bar.open ? Color.white : new Color(0.6f, 0.6f, 0.6f, 0.9f);
            for (int i = 0; i < shown; i++)
            {
                bool half = i == shown - 1 && halves % 2 == 1;
                GUI.DrawTexture(new Rect(x + i * (size + gap), y, size, size), half ? starHalfTex : starTex);
            }
            GUI.color = was;
            string word = bar.UnderWord();
            if (word == null) word = bar.ClosedWhy();        // THE CLOSED SIGN
            if (word != null) GenMapUI.DrawThingLabel(screen + new Vector2(0f, 28f), word, bar.open ? new Color(1f, 0.82f, 0.35f) : new Color(0.6f, 0.6f, 0.6f));
            return true;
        }

        // The name over the door of every named bar, when the camera is near enough to read it.
        public override void MapComponentOnGUI()
        {
            if (Find.CurrentMap != map || bars.Count == 0) return;
            // THE GOLD CARD'S SEAT: the name on each brass plate, read from close to
            try
            {
                if ((int)Find.CameraDriver.CurrentZoom <= (int)CameraZoomRange.Closest)
                    for (int b = 0; b < bars.Count; b++)
                    {
                        Building_SushiBar plateBar = bars[b];
                        if (plateBar == null || !plateBar.Spawned || plateBar.goldSeats == null) continue;
                        for (int i = 0; i < plateBar.goldSeats.Count && i < plateBar.goldSeatNames.Count; i++)
                        {
                            IntVec3 c = plateBar.goldSeats[i];
                            if (!c.InBounds(map) || c.Fogged(map)) continue;
                            Vector3 under = c.ToVector3Shifted();
                            under.z -= 0.5f;
                            Vector2 plateAt = Find.Camera.WorldToScreenPoint(under) / Prefs.UIScale;
                            plateAt.y = UI.screenHeight - plateAt.y;
                            GenMapUI.DrawThingLabel(plateAt, plateBar.goldSeatNames[i], new Color(0.95f, 0.82f, 0.45f));
                        }
                    }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the names on the brass plates: " + e, 81223632); }
            // CHALKED PRICE: today's price of the dish of the house, under each signboard
            try
            {
                ThingDef signDef = (int)Find.CameraDriver.CurrentZoom <= (int)CameraZoomRange.Close ? DefDatabase<ThingDef>.GetNamedSilentFail("OS_BarSign") : null;
                List<Thing> signs = signDef == null ? null : map.listerThings.ThingsOfDef(signDef);
                for (int s = 0; signs != null && s < signs.Count; s++)
                {
                    Thing sign = signs[s];
                    if (sign == null || !sign.Spawned || sign.Position.Fogged(map)) continue;
                    Building_SushiBar near = null;
                    float nearest = 9999f;
                    for (int b = 0; b < bars.Count; b++)
                    {
                        Building_SushiBar bar = bars[b];
                        if (bar == null || !bar.Spawned || bar.house == null) continue;
                        float dist = sign.Position.DistanceTo(bar.Position);
                        if (dist <= BarProgress.DecorRadius && dist < nearest) { nearest = dist; near = bar; }
                    }
                    if (near == null || !near.open) continue;
                    Vector3 under = sign.DrawPos;
                    under.z -= 0.45f;
                    Vector2 at = Find.Camera.WorldToScreenPoint(under) / Prefs.UIScale;
                    at.y = UI.screenHeight - at.y;
                    GenMapUI.DrawThingLabel(at, near.ChalkPrice + " silver", near.HappyCheap ? new Color(1f, 0.9f, 0.3f) : new Color(0.92f, 0.92f, 0.88f));
                    if (near.LimitOn)
                    {
                        // LIMITED ON THE SIGN
                        under.z -= 0.3f;
                        Vector2 at2 = Find.Camera.WorldToScreenPoint(under) / Prefs.UIScale;
                        at2.y = UI.screenHeight - at2.y;
                        int left = near.LimitLeft;
                        GenMapUI.DrawThingLabel(at2, near.limitDef.label + ": " + (near.LimitGone || left <= 0 ? "gone" : left == 1 ? "last one" : left + " left"), left <= 1 ? new Color(1f, 0.6f, 0.4f) : new Color(0.92f, 0.92f, 0.88f));
                    }
                    if (!near.cookOfMonth.NullOrEmpty())
                    {
                        // COOK OF THE MONTH
                        under.z -= 0.3f;
                        Vector2 at3 = Find.Camera.WorldToScreenPoint(under) / Prefs.UIScale;
                        at3.y = UI.screenHeight - at3.y;
                        GenMapUI.DrawThingLabel(at3, "Cook of the month: " + near.cookOfMonth, new Color(1f, 0.95f, 0.7f));
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the chalked price: " + e, 81223572); }
            try
            {
                if ((int)Find.CameraDriver.CurrentZoom > (int)CameraZoomRange.Middle) return;
                for (int i = 0; i < bars.Count; i++)
                {
                    Building_SushiBar bar = bars[i];
                    if (bar == null || !bar.Spawned || !bar.showName || bar.barName.NullOrEmpty()) continue;
                    if (bar.Position.Fogged(map)) continue;
                    Vector3 over = bar.DrawPos;
                    over.z += bar.def.size.z * 0.5f + 0.55f;
                    Vector2 screen = Find.Camera.WorldToScreenPoint(over) / Prefs.UIScale;
                    screen.y = UI.screenHeight - screen.y;
                    GenMapUI.DrawThingLabel(screen, bar.barName, bar.NameColour);
if (!DrawStars(bar, screen))
                        GenMapUI.DrawThingLabel(screen + new Vector2(0f, 15f), bar.UnderName(), bar.open ? new Color(1f, 0.82f, 0.35f) : new Color(0.6f, 0.6f, 0.6f));
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the bars' names: " + e, 81223426); }
            // THE PATRON'S SEAT: reserved, by name
            try
            {
                if ((int)Find.CameraDriver.CurrentZoom > (int)CameraZoomRange.Middle) return;
                for (int i = 0; i < bars.Count; i++)
                {
                    Building_SushiBar bar = bars[i];
                    if (bar == null || !bar.Spawned || bar.patronName.NullOrEmpty() || bar.BanquetOn) continue;
                    Thing stool = BarProgress.PatronSeatNear(bar);
                    if (stool == null || stool.Position.Fogged(map)) continue;
                    Vector3 over = stool.DrawPos;
                    over.z -= 0.55f;
                    Vector2 screen = Find.Camera.WorldToScreenPoint(over) / Prefs.UIScale;
                    screen.y = UI.screenHeight - screen.y;
                    GenMapUI.DrawThingLabel(screen, "Reserved: " + bar.patronName, new Color(1f, 0.82f, 0.35f));
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the patron's seat: " + e, 81223533); }
            // NAME ON THE CORNER: the brass tag under the first seat
            try
            {
                for (int i = 0; i < bars.Count; i++)
                {
                    Building_SushiBar bar = bars[i];
                    if (bar == null || !bar.Spawned || bar.cornerTag == null || !bar.CornerOn) continue;
                    IntVec3 seat = bar.SeatCell(0);
                    if (!seat.IsValid || !seat.InBounds(map) || seat.Fogged(map)) continue;
                    Vector3 over = seat.ToVector3Shifted();
                    over.z -= 0.55f;
                    Vector2 screen = Find.Camera.WorldToScreenPoint(over) / Prefs.UIScale;
                    screen.y = UI.screenHeight - screen.y;
                    GenMapUI.DrawThingLabel(screen, bar.cornerTag.LabelShort + "'s corner", new Color(0.92f, 0.78f, 0.4f));
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the corner's tag: " + e, 81223726); }
            // QUEUE NUMBER: each queuer's place in the line, over their head
            try
            {
                if ((int)Find.CameraDriver.CurrentZoom > (int)CameraZoomRange.Middle) return;
                for (int i = 0; i < bars.Count; i++)
                {
                    Building_SushiBar bar = bars[i];
                    if (bar == null || !bar.Spawned || bar.queue == null) continue;
                    for (int q = 0; q < bar.queue.Count; q++)
                    {
                        Pawn p = bar.queue[q];
                        if (p == null || !p.Spawned || p.Map != map || p.Position.Fogged(map)) continue;
                        Vector3 over = p.DrawPos;
                        over.z += 0.95f;
                        Vector2 screen = Find.Camera.WorldToScreenPoint(over) / Prefs.UIScale;
                        screen.y = UI.screenHeight - screen.y;
                        GenMapUI.DrawThingLabel(screen, "#" + (q + 1), new Color(1f, 0.93f, 0.7f));
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the queue's numbers: " + e, 81223517); }
        }

        // The dish of the house, painted on every signboard that stands by a bar which has one.
        static readonly Dictionary<ThingDef, Material> signMats = new Dictionary<ThingDef, Material>();
        static readonly Dictionary<ThingDef, Material> pointMats = new Dictionary<ThingDef, Material>();   // fish, for the tickets

        void DrawSigns()
        {
            ThingDef signDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_BarSign");
            if (signDef == null) return;
            List<Thing> signs = map.listerThings.ThingsOfDef(signDef);
            if (signs.Count == 0) return;
            float y = AltitudeLayer.BuildingOnTop.AltitudeFor();
            for (int s = 0; s < signs.Count; s++)
            {
                Thing sign = signs[s];
                if (sign == null || !sign.Spawned) continue;
                ThingDef shown = null;
                Building_SushiBar shownBar = null;
                float nearest = 9999f;
                for (int b = 0; b < bars.Count; b++)
                {
                    Building_SushiBar bar = bars[b];
                    if (bar == null || !bar.Spawned) continue;
                    ThingDef shows = bar.dayInStock && BarProgress.FishOfDay != null ? BarProgress.FishOfDay : bar.house;
                    if (shows == null) continue;
                    float dist = sign.Position.DistanceTo(bar.Position);
                    if (dist <= BarProgress.DecorRadius && dist < nearest) { nearest = dist; shown = shows; shownBar = bar; }
                }
                // TWO SIGNS: any board but the oldest by this bar shows the dish of the house
                if (shownBar != null && shownBar.house != null && shown != shownBar.house)
                {
                    for (int o = 0; o < signs.Count; o++)
                    {
                        Thing other = signs[o];
                        if (other == null || other == sign || !other.Spawned || other.thingIDNumber >= sign.thingIDNumber) continue;
                        if (!other.Position.InHorDistOf(shownBar.Position, BarProgress.DecorRadius)) continue;
                        shown = shownBar.house;
                        break;
                    }
                }
                if (shown == null || shown.uiIcon == null) continue;
                Material m;
                if (!signMats.TryGetValue(shown, out m) || m == null)
                {
                    m = MaterialPool.MatFrom(new MaterialRequest(shown.uiIcon, ShaderDatabase.Transparent));
                    signMats[shown] = m;
                }
                Vector3 at = sign.DrawPos;
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z + 0.13f), Quaternion.identity, new Vector3(0.38f, 1f, 0.38f)), m, 0);
                // LIMITED ON THE SIGN: the limited dish, small in the corner, while any is left
                if (shownBar != null && shownBar.LimitOn && !shownBar.LimitGone && shownBar.limitDef != shown && shownBar.limitDef.uiIcon != null)
                {
                    Material lm;
                    if (!signMats.TryGetValue(shownBar.limitDef, out lm) || lm == null)
                    {
                        lm = MaterialPool.MatFrom(new MaterialRequest(shownBar.limitDef.uiIcon, ShaderDatabase.Transparent));
                        signMats[shownBar.limitDef] = lm;
                    }
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x + 0.2f, y + 0.01f, at.z + 0.3f), Quaternion.identity, new Vector3(0.2f, 1f, 0.2f)), lm, 0);
                }
            }
        }

        static Material knifeMat;
        void DrawTickets()
        {
            if (ticketMat == null)
            {
                ticketMat = new Material[ticketNames.Length];
                for (int i = 0; i < ticketNames.Length; i++) ticketMat[i] = MaterialPool.MatFrom("OpenSeas/Cooking/Ticket_" + ticketNames[i], ShaderDatabase.MetaOverlay);
                barBack = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.08f, 0.08f, 0.1f, 0.85f));
                barGood = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.45f, 0.85f, 0.4f));
                barMid = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.95f, 0.8f, 0.3f));
                barBad = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.95f, 0.35f, 0.3f));
            }
            float y = AltitudeLayer.MetaOverlays.AltitudeFor();
            for (int b = 0; b < bars.Count; b++)
            {
                Building_SushiBar bar = bars[b];
                if (bar == null || !bar.Spawned) continue;
                for (int i = 0; i < bar.seats.Count; i++)
                {
                    Pawn p = bar.seats[i];
                    if (p == null || !p.Spawned || p.jobs == null) continue;
                    JobDriver_DineAtBar d = p.jobs.curDriver as JobDriver_DineAtBar;
                    if (d != null && d.FinePlate && p.Position == bar.SeatCell(i))
                    {
                        // RING ON THE TICKET: the gold ring over one who is eating a masterwork
                        if (ringMat == null) ringMat = MaterialPool.MatFrom("OpenSeas/Cooking/PlateRim", ShaderDatabase.MetaOverlay);
                        Vector3 ra = p.DrawPos;
                        Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(ra.x, y, ra.z + 1.0f), Quaternion.identity, new Vector3(0.6f, 1f, 0.6f)), ringMat, 0);
                        continue;
                    }
                    if (d == null || !d.Unserved || p.Position != bar.SeatCell(i)) continue;
                    Vector3 at = p.DrawPos;
                    int taste = Mathf.Clamp(Diners.Taste(p), 0, ticketMat.Length - 1);
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z + 1.05f), Quaternion.identity, new Vector3(0.78f, 1f, 0.78f)), ticketMat[taste], 0);
                    if (bar.CookAtWork)
                    {
                        // THE KNIFE ON THE TICKET
                        if (knifeMat == null) knifeMat = MaterialPool.MatFrom("OpenSeas/Cooking/Ticket_Knife", ShaderDatabase.MetaOverlay);
                        Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x + 0.3f, y + 0.012f, at.z + 1.28f), Quaternion.identity, new Vector3(0.34f, 1f, 0.34f)), knifeMat, 0);
                    }
                    int had = d.CoursesSoFar;
                    if (had > 0)
                    {
                        if (courseMat == null) courseMat = SolidColorMaterials.SimpleSolidColorMaterial(new Color(0.95f, 0.78f, 0.25f));
                        for (int c = 0; c < had; c++)
                            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x - 0.24f + c * 0.16f, y + 0.01f, at.z + 0.62f), Quaternion.identity, new Vector3(0.11f, 1f, 0.11f)), courseMat, 0);
                    }
                    if (d.pointed != null && d.pointed.uiIcon != null)
                    {
                        Material pm;
                        if (!pointMats.TryGetValue(d.pointed, out pm) || pm == null)
                        {
                            pm = MaterialPool.MatFrom(new MaterialRequest(d.pointed.uiIcon, ShaderDatabase.MetaOverlay));
                            pointMats[d.pointed] = pm;
                        }
                        Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x + 0.36f, y + 0.003f, at.z + 1.36f), Quaternion.identity, new Vector3(0.46f, 1f, 0.46f)), pm, 0);
                    }
                    float left = Mathf.Clamp01(1f - d.Waited / (float)Mathf.Max(1, bar.PatienceAt(p.Position)));
                    const float w = 0.8f, h = 0.09f;
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y + 0.001f, at.z + 0.58f), Quaternion.identity, new Vector3(w + 0.05f, 1f, h + 0.05f)), barBack, 0);
                    Material fill = left > 0.5f ? barGood : left > 0.25f ? barMid : barBad;
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x - w * 0.5f * (1f - left), y + 0.002f, at.z + 0.58f), Quaternion.identity, new Vector3(Mathf.Max(0.01f, w * left), 1f, h)), fill, 0);
                }
            }
        }

        public static BarMap Of(Map map) { return map.GetComponent<BarMap>(); }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % 250 != 7) return;
            try
            {
                BarProgress.KeepTanks(map);
                BarProgress.KeepIce(map);
                IceCutting.KeepIceHouse(map);
                foreach (Building_SushiBar mb in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                    if (mb != null && mb.Spawned) mb.KeepMice();
                FindPlates();
                bars.Clear();
                foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                    if (bar != null && bar.Spawned) bars.Add(bar);
                for (int i = 0; i < bars.Count; i++) bars[i].BarTick();
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] running the sushi bars: " + e, 81223372); }
        }

        public void Dined(Pawn p) { dined[p.thingIDNumber] = Find.TickManager.TicksGame; }

        // This diner gave this bar five stars: with another bar on the map to choose from, it is this one they follow.
        public const int FollowMost = 30;

        public bool Follow(Building_SushiBar bar, Pawn diner)
        {
            if (bar == null || diner == null) return false;
            if (bars.Count < 2)
            {
                // FOLLOWERS WITH ONE BAR: the second five stars makes a follower of them
                if (bar.fiveOnce == null) bar.fiveOnce = new List<int>();
                if (bar.following != null && bar.following.Contains(diner)) return false;
                if (!bar.fiveOnce.Contains(diner.thingIDNumber))
                {
                    bar.fiveOnce.Add(diner.thingIDNumber);
                    while (bar.fiveOnce.Count > 60) bar.fiveOnce.RemoveAt(0);
                    return false;
                }
                bar.fiveOnce.Remove(diner.thingIDNumber);
            }
            for (int i = 0; i < bars.Count; i++)
            {
                Building_SushiBar o = bars[i];
                if (o == null || o.following == null) continue;
                o.following.RemoveAll(delegate(Pawn f) { return f == null || f.Dead || f.Destroyed; });
                if (o != bar) o.following.Remove(diner);
            }
            if (bar.following == null) bar.following = new List<Pawn>();
            if (bar.following.Contains(diner)) return false;
            bar.following.Add(diner);
            while (bar.following.Count > FollowMost) bar.following.RemoveAt(0);
            return true;
        }

        // The other bar this guest follows, if it is open for them now.
        Building_SushiBar Elsewhere(Building_SushiBar bar, Pawn p)
        {
            for (int i = 0; i < bars.Count; i++)
            {
                Building_SushiBar o = bars[i];
                if (o == null || o == bar || !o.Spawned || !o.open || !o.Hours || o.following == null) continue;
                if (o.following.Contains(p)) return o;
            }
            return null;
        }

        public static bool IsGuest(Pawn p)
        {
            if (p == null || !p.Spawned || p.Dead || p.Downed || p.RaceProps == null || !p.RaceProps.Humanlike) return false;
            if (p.Faction == null || p.Faction == Faction.OfPlayer || p.Faction.HostileTo(Faction.OfPlayer)) return false;
            if (p.IsPrisoner || p.HostFaction != null || p.InMentalState || p.jobs == null) return false;
            if (!p.Awake()) return false;
            return p.GetLord() != null;
        }

        public int GuestCount()
        {
            int n = 0;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++) if (IsGuest(all[i])) n++;
            return n;
        }

        // Somebody visiting who has not eaten at a bar lately and can walk to this seat.
        // THE REGULARS' CORNER: a regular among the visitors who is not eating and has not eaten lately.
        public Pawn PickRegular(Building_SushiBar bar, IntVec3 seat)
        {
            int now = Find.TickManager.TicksGame;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!IsGuest(p) || !Regulars.Is(p) || p.jobs.curDriver is JobDriver_DineAtBar) continue;
                int last;
                if (dined.TryGetValue(p.thingIDNumber, out last) && now - last < Again) continue;
                if (!p.CanReach(seat, PathEndMode.OnCell, Danger.Some)) continue;
                return p;
            }
            return null;
        }

        public Pawn PickGuest(Building_SushiBar bar, IntVec3 seat)
        {
            int now = Find.TickManager.TicksGame;
            var able = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!IsGuest(p) || p.jobs.curDriver is JobDriver_DineAtBar) continue;
                int last;
                if (!bar.BanquetOn && dined.TryGetValue(p.thingIDNumber, out last) && now - last < Again) continue;
                if (!p.CanReach(seat, PathEndMode.OnCell, Danger.Some)) continue;
                if (!bar.BanquetOn && bars.Count > 1 && Elsewhere(bar, p) != null && !Rand.Chance(0.2f)) continue;
                able.Add(p);
            }
            if (able.Count == 0) return null;
            // the better the bar is known, the more often it is the rich who come to it
            float rep = bar.reputation;
            return able.RandomElementByWeight(delegate(Pawn p) { return (1f + Diners.Purse(p) * rep / 40f) * (bar.following != null && bar.following.Contains(p) ? (bar.FansNight ? 60f : 4f) : 1f); });
        }
    }

    // A visitor at the bar: walk to the seat, wait to be served, eat, pay.
    public class JobDriver_DineAtBar : JobDriver
    {
        int waited, serving, quality;
        float value;
        bool request;
        ThingDef dish, fish;
        string dishName;
        public ThingDef envy;               // RING ON THE TICKET: the dish they saw beside them and want
        public bool envyMet;                // and they were given it
        public bool FinePlate { get { return dish != null && quality >= (int)QualityCategory.Masterwork; } }
        public ThingDef pointed;            // the fish in the tank they pointed at, if they did
        bool ready;                         // its dish has been seen in the stock
        public bool corner;                 // THE REGULARS' CORNER: sat in the seat kept for regulars
        public bool booked;                 // they had a reservation
        public int wish;                    // what the booking asked for (a style, or Building_SushiBar.WishDay)
        public string wishName;             // and in whose name
        public bool late;                   // they sat down after last orders
        public bool tookSet;                // they were served the set menu: two plates
        public bool ceremony;               // the host made tea for them before the plate
        bool ceremonyAsked;
        public bool flight;                 // they were served a tasting flight: three plates
        public ThingDef flightFish;         // FLIGHT OF ONE FISH: and all three were of this fish
        public bool breakfast;              // what they were served was the breakfast
        public string cookName;             // who cooked their plate, for the tips jar
        public bool snacked;                // BAR SNACKS: they have had the snack while they waited
        public bool readScroll;             // READING THE SCROLL: they read it while they waited
        public bool tasted;                 // TASTING PLATE: they were sold one while they waited
        public bool menu;                   // THE TASTING MENU: they took it, and paid up front
        public List<int> courseAt = new List<int>();     // COURSE PACING: the tick of each course
        bool menuAsked;
        public bool sawShow;                // THE COUNTER SHOW: they watched the host cook a rushed order
        public bool liveCut;                // their plate was cut from live fish
        public bool inked;                  // INK: their plate was black with squid ink
        public int specimen = FishGrade.Ordinary;   // what grade of fish their plate was cut from, when it is worth telling
        public string fanOf;                // they asked for anything by this cook, and got it
        public string roundFrom;            // a regular poured them a cup from a kept bottle: whose
        public bool matcha;                 // their ceremony was whisked from matcha
        public int CoursesSoFar { get { return (soup ? 1 : 0) + (tasted ? 1 : 0) + (snacked ? 1 : 0); } }     // COURSES ON THE TICKET
        public bool miso;                   // MISO: and it was miso soup
        public bool misoAged;               // MISO CROCK: of aged miso
        public bool soup;                   // they were given a cup of stock before the plate
        bool soupAsked;
        bool norenAsked;

        public Building_SushiBar Bar { get { return job.targetA.Thing as Building_SushiBar; } }
        public int Waited { get { return waited; } }
        public bool Unserved { get { return dish == null; } }

        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        public bool hostReady;              // STAND BY: the host was at the counter, waiting, when they came
        public int staffReady;              // and so many more of the staff were in their places

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref hostReady, "hostReady");
            Scribe_Values.Look(ref staffReady, "staffReady");
            Scribe_Values.Look(ref waited, "waited");
            Scribe_Values.Look(ref serving, "serving");
            Scribe_Values.Look(ref quality, "quality");
            Scribe_Values.Look(ref value, "value");
            Scribe_Values.Look(ref request, "request");
            Scribe_Defs.Look(ref dish, "dish");
            Scribe_Defs.Look(ref fish, "fish");
            Scribe_Values.Look(ref dishName, "dishName");
            Scribe_Defs.Look(ref pointed, "pointed");
            Scribe_Defs.Look(ref envy, "envy");
            Scribe_Values.Look(ref envyMet, "envyMet");
            Scribe_Values.Look(ref booked, "booked");
            Scribe_Values.Look(ref corner, "corner");
            Scribe_Values.Look(ref wish, "wish");
            Scribe_Values.Look(ref wishName, "wishName");
            Scribe_Values.Look(ref late, "late");
            Scribe_Values.Look(ref tookSet, "tookSet");
            Scribe_Values.Look(ref ceremony, "ceremony");
            Scribe_Values.Look(ref ceremonyAsked, "ceremonyAsked");
            Scribe_Values.Look(ref soup, "soup");
            Scribe_Values.Look(ref miso, "miso");
            Scribe_Values.Look(ref misoAged, "misoAged");
            Scribe_Values.Look(ref cookName, "cookName");
            Scribe_Values.Look(ref specimen, "specimen", FishGrade.Ordinary);
            Scribe_Values.Look(ref liveCut, "liveCut");
            Scribe_Values.Look(ref inked, "inked");
            Scribe_Values.Look(ref tasted, "tasted");
            Scribe_Values.Look(ref readScroll, "readScroll");
            Scribe_Values.Look(ref snacked, "snacked");
            Scribe_Values.Look(ref fanOf, "fanOfCook");
            Scribe_Values.Look(ref roundFrom, "roundFrom");
            Scribe_Values.Look(ref matcha, "matcha");
            Scribe_Values.Look(ref flight, "flight");
            Scribe_Defs.Look(ref flightFish, "flightFish");
            Scribe_Values.Look(ref breakfast, "breakfast");
            Scribe_Values.Look(ref soupAsked, "soupAsked");
            Scribe_Values.Look(ref menu, "menu");
            Scribe_Values.Look(ref menuAsked, "menuAsked");
            Scribe_Collections.Look(ref courseAt, "courseAt", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && courseAt == null) courseAt = new List<int>();
            Scribe_Values.Look(ref norenAsked, "norenAsked");
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);

            Toil wait = ToilMaker.MakeToil("OS_DineWait");
            wait.tickAction = delegate
            {
                Building_SushiBar bar = Bar;
                if (bar == null) { EndJobWith(JobCondition.Incompletable); return; }
                pawn.rotationTracker.FaceTarget(job.targetA);
                if (!norenAsked)
                {
                    norenAsked = true;
                    try { if (BarProgress.NorenNear(bar) && bar.NorenUp) waited -= Building_SushiBar.NorenGrace; }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the noren: " + e, 81223458); }
                }
                if (bar.CounterShow)
                {
                    // THE COUNTER SHOW: nobody minds the wait while the host cooks in sight
                    if (!sawShow) { sawShow = true; MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, "Watching it made", new Color(0.9f, 0.9f, 0.8f), 3.5f); }
                    if (pawn.needs != null && pawn.needs.joy != null) pawn.needs.joy.GainJoy(0.00012f, JoyKindDefOf.Social);
                }
                else if (!bar.CookAtWork || pawn.IsHashIntervalTick(2)) waited++;        // THE KNIFE ON THE TICKET: half speed while a cook is at it
                if (!bar.open || waited > bar.PatienceAt(pawn.Position))
                {
                    bar.Walkout(pawn, false);
                    EndJobWith(JobCondition.Incompletable);
                    return;
                }
                if (!readScroll && waited % 60 == 15 && waited > bar.PatienceAt(pawn.Position) / 4)
                {
                    // READING THE SCROLL
                    try
                    {
                        if (BarProgress.ScrollToRead(bar))
                        {
                            readScroll = true;
                            waited -= bar.PatienceAt(pawn.Position) / 3;
                            MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, "Reading the scroll of names", new Color(0.9f, 0.9f, 0.8f), 3.5f);
                        }
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] reading the scroll: " + e, 81223589); }
                }
                if (!menuAsked)
                {
                    menuAsked = true;               // THE TASTING MENU: asked once, as they sit
                    try { menu = bar.TakesMenu(pawn); if (menu) { tasted = true; courseAt.Add(Find.TickManager.TicksGame); } }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the tasting menu: " + e, 81223736); }
                }
                if (!snacked && waited % 60 == 30 && waited > bar.PatienceAt(pawn.Position) * 2 / 3)
                {
                    try { if (bar.BarSnack(pawn)) { snacked = true; courseAt.Add(Find.TickManager.TicksGame); waited -= bar.PatienceAt(pawn.Position) / 3; } }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] bar snacks: " + e, 81223545); }
                }
                if (!tasted && waited % 60 == 0 && waited > bar.PatienceAt(pawn.Position) / 2)
                {
                    try { if (bar.TastingPlate(pawn)) { tasted = true; courseAt.Add(Find.TickManager.TicksGame); bar.tastingSold++; waited -= bar.PatienceAt(pawn.Position) / 3; } }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a tasting plate: " + e, 81223521); }
                }
                if (!bar.HostAtPost) return;
                if (bar.WornNow && waited < 300) return;              // RUSH FATIGUE: yesterday's rushing tells on the first plate
                if (bar.secondHands && !bar.JourneymanOn && waited < 300) return;     // the apprentice alone is slower (A HOST IN THEIR OWN RIGHT: not once they have made it)
                // one who pointed at a fish gives the kitchen time to cook it
                if (pointed != null && !ready && waited < bar.PatienceAt(pawn.Position) * 3 / 4)
                {
                    if (waited % 60 != 0 || bar.DishOf(pointed) == null) return;
                    ready = true;
                }
                if (!ceremonyAsked)
                {
                    ceremonyAsked = true;
                    try { ceremony = bar.BeginCeremony(pawn); matcha = ceremony && bar.lastMatcha; }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the tea ceremony: " + e, 81223419); }
                }
                if (!soupAsked)
                {
                    soupAsked = true;
                    try { soup = !ceremony && bar.BeginSoup(pawn, menu); if (soup) { courseAt.Add(Find.TickManager.TicksGame); waited = 0; miso = bar.lastSoupMiso; misoAged = bar.lastSoupAged; } }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the soup course: " + e, 81223447); }
                }
                if (++serving < bar.ServeTicksNow * (ceremony ? 4 : 1)) return;
                if (bar.Serve(pawn, out dish, out quality, out value, out request, out fish)) { courseAt.Add(Find.TickManager.TicksGame); envyMet = envy != null && dish == envy; if (quality >= (int)QualityCategory.Masterwork) { try { bar.Envy(pawn, dish); } catch (Exception e) { Log.ErrorOnce("[Open Seas] the ring on the ticket: " + e, 81223558); } } dishName = bar.lastName; cookName = bar.lastCook; specimen = bar.lastGrade; liveCut = bar.lastLive; inked = bar.lastInked; fanOf = bar.lastFan; tookSet = bar.lastSet; breakfast = bar.lastBreakfast; flight = bar.lastFlight; flightFish = flight ? bar.lastFlightFish : null; ReadyForNextToil(); }
                else
                {
                    bar.Walkout(pawn, true);
                    EndJobWith(JobCondition.Incompletable);
                }
            };
            wait.defaultCompleteMode = ToilCompleteMode.Never;
            wait.handlingFacing = true;
            yield return wait;

            Toil eat = ToilMaker.MakeToil("OS_DineEat");
            eat.tickAction = delegate { pawn.rotationTracker.FaceTarget(job.targetA); };
            eat.defaultCompleteMode = ToilCompleteMode.Delay;
            eat.defaultDuration = Building_SushiBar.EatTicks;
            eat.WithProgressBarToilDelay(TargetIndex.B);
            eat.handlingFacing = true;
            yield return eat;

            Toil pay = ToilMaker.MakeToil("OS_DinePay");
            pay.initAction = delegate
            {
                Building_SushiBar bar = Bar;
                if (bar != null && bar.Spawned) bar.Finished(pawn, dish, quality, value, waited, request, fish, dishName);
            };
            pay.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return pay;
        }
    }

    // The host: go and stand behind the bar for as long as anybody is sitting at it.
    public class JobDriver_TendBar : JobDriver
    {
        int idle;

        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
            Toil tend = ToilMaker.MakeToil("OS_TendBar");
            tend.tickAction = delegate
            {
                Building_SushiBar bar = job.targetA.Thing as Building_SushiBar;
                if (bar == null || !bar.open || (bar.host != pawn && !(bar.apprentice == pawn && bar.SecondWanted))) { EndJobWith(JobCondition.Succeeded); return; }
                pawn.rotationTracker.FaceTarget(job.targetA);
                if (bar.AnySeated) idle = 0;
                else if (++idle > 240) EndJobWith(JobCondition.Succeeded);
            };
            tend.defaultCompleteMode = ToilCompleteMode.Never;
            tend.handlingFacing = true;
            yield return tend;
        }
    }

    // STAND BY: a colonist goes to their place at the bar (B) and waits there for the first diners. When somebody
    // sits down it ends by itself, so the host is called to serve and the musician to play as before; the bar
    // remembers who was ready (Building_SushiBar.ReadyAtSeat), and the diners think the better of it.
    public class JobDriver_StandByBar : JobDriver
    {
        public bool atPost;
        int stood;
        public const int MostTicks = 30000;     // half a day, then they give it up

        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref atPost, "atPost");
            Scribe_Values.Look(ref stood, "stood");
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
            Toil wait = ToilMaker.MakeToil("OS_StandByBar");
            wait.initAction = delegate { atPost = true; };
            wait.tickAction = delegate
            {
                Building_SushiBar bar = job.targetA.Thing as Building_SushiBar;
                pawn.rotationTracker.FaceTarget(job.targetA);
                if (++stood % 60 != 0) return;
                if (bar == null || !bar.Spawned || !bar.open) { EndJobWith(JobCondition.Succeeded); return; }
                if (bar.AnySeated) { EndJobWith(JobCondition.Succeeded); return; }      // they are here: to work
                if (stood > MostTicks) { EndJobWith(JobCondition.Succeeded); return; }
                if (pawn.needs != null && ((pawn.needs.food != null && pawn.needs.food.Starving) || (pawn.needs.rest != null && pawn.needs.rest.CurCategory == RestCategory.Exhausted)))
                    EndJobWith(JobCondition.InterruptForced);
            };
            wait.defaultCompleteMode = ToilCompleteMode.Never;
            wait.handlingFacing = true;
            yield return wait;
        }
    }

    // Closing up: the host goes to their post and wipes the bar down.
    public class JobDriver_CloseUp : JobDriver
    {
        public const int Work = 600;

        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
            Toil wipe = ToilMaker.MakeToil("OS_CloseUp");
            wipe.tickAction = delegate { pawn.rotationTracker.FaceTarget(job.targetA); };
            wipe.defaultCompleteMode = ToilCompleteMode.Delay;
            Building_SushiBar mopBar = job.targetA.Thing as Building_SushiBar;
            wipe.defaultDuration = mopBar != null && BarProgress.MopBucketNear(mopBar) ? Work / 2 : Work;       // MOP AND BUCKET
            wipe.WithProgressBarToilDelay(TargetIndex.A);
            wipe.handlingFacing = true;
            yield return wipe;
            Toil done = ToilMaker.MakeToil("OS_ClosedUp");
            done.initAction = delegate
            {
                Building_SushiBar bar = job.targetA.Thing as Building_SushiBar;
                if (bar != null && bar.Spawned) bar.ClosedUp(pawn);
            };
            done.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return done;
        }
    }

    // OPENING UP: go to the post and set out the counter.
    // THE COOK COMES OUT: A the bar, B where to stand, C the diner. Walk out, face the diner, bow, go back to the day.
    public class JobDriver_TakeBow : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
            Toil bow = ToilMaker.MakeToil("OS_TakeBow");
            bow.tickAction = delegate
            {
                Pawn d = job.targetC.Thing as Pawn;
                if (d != null && d.Spawned) pawn.rotationTracker.FaceTarget(d); else pawn.rotationTracker.FaceTarget(job.targetA);
            };
            bow.defaultCompleteMode = ToilCompleteMode.Delay;
            bow.defaultDuration = 150;
            bow.handlingFacing = true;
            yield return bow;
            Toil done = ToilMaker.MakeToil("OS_BowTaken");
            done.initAction = delegate
            {
                Building_SushiBar bar = job.targetA.Thing as Building_SushiBar;
                if (bar != null && bar.Spawned) bar.BowTaken(pawn, job.targetC.Thing as Pawn);
            };
            done.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return done;
        }
    }

    // THE MASTER WALKS IN: the teacher walks to a seat at the pupil's bar, sits and eats, and stands up to be heard.
    public class JobDriver_MasterSits : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
            Toil sit = ToilMaker.MakeToil("OS_MasterSits");
            sit.tickAction = delegate
            {
                pawn.rotationTracker.FaceTarget(job.targetA);
                if (pawn.needs != null && pawn.needs.joy != null) pawn.needs.joy.GainJoy(0.00015f, JoyKindDefOf.Gluttonous);
            };
            sit.defaultCompleteMode = ToilCompleteMode.Delay;
            sit.defaultDuration = 420;
            sit.handlingFacing = true;
            yield return sit;
            Toil done = ToilMaker.MakeToil("OS_MasterStands");
            done.initAction = delegate
            {
                Building_SushiBar bar = job.targetA.Thing as Building_SushiBar;
                if (bar != null && bar.Spawned) bar.MasterSat(pawn);
            };
            done.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return done;
        }
    }

    // THE REAL WALK: the host walks a regular to the door (B), stands a moment, and walks back to the post (C).
    public class JobDriver_SeeOut : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
            Toil bow = ToilMaker.MakeToil("OS_SeeOutBow");
            bow.initAction = delegate { MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, "Come again", new Color(1f, 0.95f, 0.7f), 2.5f); };
            bow.defaultCompleteMode = ToilCompleteMode.Delay;
            bow.defaultDuration = 90;
            yield return bow;
            yield return Toils_Goto.GotoCell(TargetIndex.C, PathEndMode.OnCell);
        }
    }

    public class JobDriver_OpenUp : JobDriver
    {
        public const int Work = 420;

        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
            Toil set = ToilMaker.MakeToil("OS_OpenUp");
            set.initAction = delegate
            {
                Building_SushiBar bar = job.targetA.Thing as Building_SushiBar;
                if (bar != null && bar.HelpedOpening) ticksLeftThisToil = Work / 2;
            };
            set.tickAction = delegate { pawn.rotationTracker.FaceTarget(job.targetA); };
            set.defaultCompleteMode = ToilCompleteMode.Delay;
            set.defaultDuration = Work;
            set.WithProgressBarToilDelay(TargetIndex.A);
            set.handlingFacing = true;
            yield return set;
            Toil done = ToilMaker.MakeToil("OS_OpenedUp");
            done.initAction = delegate
            {
                Building_SushiBar bar = job.targetA.Thing as Building_SushiBar;
                if (bar != null && bar.Spawned) bar.SetOutDone(pawn);
            };
            done.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return done;
        }
    }

    // The house musician: go and stand by the bar and play for as long as anybody is sitting at it.
    public class JobDriver_PlayAtBar : JobDriver
    {
        int idle;

        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
            Toil play = ToilMaker.MakeToil("OS_PlayAtBar");
            play.tickAction = delegate
            {
                Building_SushiBar bar = job.targetA.Thing as Building_SushiBar;
                if (bar == null || !bar.open || !bar.Hours || bar.musician != pawn) { EndJobWith(JobCondition.Succeeded); return; }
                pawn.rotationTracker.FaceTarget(job.targetA);
                if (pawn.skills != null) pawn.skills.Learn(SkillDefOf.Artistic, 0.03f);
                if (bar.AnySeated) idle = 0;
                else if (++idle > 600) EndJobWith(JobCondition.Succeeded);
            };
            play.defaultCompleteMode = ToilCompleteMode.Never;
            play.handlingFacing = true;
            yield return play;
        }
    }

    // THE LOCK-IN, SHOWN: sit at the bar (target A) on a cell (target B) until the bar's lock-in is over.
    public class JobDriver_LockInSit : JobDriver
    {
        static readonly string[] words = { "One more", "To the house", "...and then", "Ha!", "Another?", "Do not tell anyone", "It is late" };

        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
            Toil sit = ToilMaker.MakeToil("OS_LockInSit");
            sit.tickAction = delegate
            {
                Building_SushiBar bar = job.targetA.Thing as Building_SushiBar;
                if (bar == null || Find.TickManager.TicksGame >= bar.lockUntil) { EndJobWith(JobCondition.Succeeded); return; }
                pawn.rotationTracker.FaceTarget(job.targetA);
                if (pawn.IsHashIntervalTick(420) && pawn.Map != null)
                    MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, words[Rand.Range(0, words.Length)], new Color(1f, 0.9f, 0.7f), 3f);
            };
            sit.defaultCompleteMode = ToilCompleteMode.Never;
            sit.handlingFacing = true;
            yield return sit;
        }
    }

    // What each diner is like. Both come from who the person is (their id), so they are the same on every visit and
    // need no saving.
    public static class Diners
    {
        public const int Any = 0, Raw = 1, Fried = 2, Grilled = 3, Stew = 4, Grand = 5;
        public const int Pauper = 0, Ordinary = 1, Wealthy = 2, Magnate = 3;
        static readonly string[] tasteLabel = { "anything", "raw fish", "something fried", "something grilled", "a stew", "a grand dish" };
        static readonly string[] purseLabel = { "pauper", "ordinary means", "wealthy", "magnate" };
        static readonly float[] priceFactor = { 0.6f, 1f, 1.5f, 2.4f };
        static readonly float[] tipFactor = { 0.5f, 1f, 1.25f, 2f };

        // NIGHT OWLS: one visitor in four.
        public static bool NightOwl(Pawn p) { return p != null && Hash(p, 61) < 250; }

        static int Hash(Pawn p, int salt)
        {
            uint h = unchecked((uint)(p.thingIDNumber + salt * 7919) * 2654435761u);
            h ^= h >> 15;
            return (int)(h % 1000u);
        }

        public static int Taste(Pawn p)
        {
            if (p == null) return Any;
            int h = Hash(p, 1);
            return h < 250 ? Any : h < 520 ? Raw : h < 660 ? Fried : h < 800 ? Grilled : h < 920 ? Stew : Grand;
        }

        // One in fifty is a magnate. Whoever does a caravan's trading is at least wealthy.
        public static int Purse(Pawn p)
        {
            if (p == null) return Ordinary;
            BarWorld goldWorld = BarWorld.Get;
            if (goldWorld != null && goldWorld.magnateIds != null && goldWorld.magnateIds.Contains(p.thingIDNumber)) return Magnate;
            int h = Hash(p, 2);
            int purse = h < 220 ? Pauper : h < 780 ? Ordinary : h < 980 ? Wealthy : Magnate;
            if (purse < Wealthy && p.trader != null && p.trader.traderKind != null) purse = Wealthy;
            return purse;
        }

        // Which taste a dish answers.
        public static int StyleOf(ThingDef d)
        {
            if (d == null || d.defName == null) return Any;
            string n = d.defName;
            if (n.StartsWith("OS_Dish_Signature") || n == "OS_Dish_Omakase") return Grand;
            int special = Specialties.Style(d);       // SEA SPECIALTIES: a steak is grilled, a chowder is a stew
            if (special >= 0) return special;
            if (n == "OS_Dish_Tempura" || n == "OS_Dish_Karaage") return Fried;
            if (n == "OS_Dish_GrilledFish" || n == "OS_Dish_GrilledFrame") return Grilled;
            if (n == "OS_Dish_FishStew" || n == "OS_Dish_Hotpot") return Stew;
            // VE SUSHI'S TRAYS (Integration.cs)
            if (n == "VCE_Sushi_Gourmet") return Grand;
            if (n == "VCE_DeepFriedSushi") return Fried;
            return Raw;
        }

        // ---- what they say. A line for the review, in the diner's own voice: by how many stars, and now and then by
        // their purse or their taste. band: 0 walked out, 1 bad (to 2 stars), 2 middling (to 3.5), 3 good (to 4.5), 4 the best.
        static readonly string[][] said =
        {
            new[] { "I have waited less for a ship.", "I counted the ceiling boards. Twice.", "Nobody so much as looked up.", "I could have caught my own by now.", "A fine bar to sit at, if sitting is what you came for.", "My stomach wrote this review." },
            new[] { "I have had better from a bucket.", "The fish deserved an apology.", "I ate it. I will say that much.", "Somebody should tell the cook the sea is right there.", "It was food in the sense that it was on a plate.", "I am told it is an acquired taste. I have not acquired it.", "The rice was the best of it, and the rice was not good." },
            new[] { "It was fine. I have said so twice now.", "A plate of fish. No more, no less.", "I would not cross a bay for it, but I would cross a road.", "Nothing wrong with it that I could name.", "Decent. The host tried.", "I have eaten worse and paid more.", "It filled the hole." },
            new[] { "I would come again, and I do not say that lightly.", "Clean knife work, and the fish was fresh.", "A good plate, honestly made.", "Better than it has any right to be out here.", "I finished it before I meant to.", "The host knew what they were about.", "I have told two people already." },
            new[] { "I sat for a while afterwards and did not want to talk.", "I will be thinking about that plate in the winter.", "Whoever cut that fish should never do anything else.", "I did not know it could taste like that.", "I have eaten in cities, and I say: this.", "My mother made it this way, and she was not this good.", "Do not tell anyone. I want a seat next time." },
        };
        static readonly string[] saidPauper = { "And I could afford it, which I did not expect.", "A week's wage, and I do not regret it.", "They did not look at my boots once." };
        static readonly string[] saidMagnate = { "I have paid ten times as much for half as good.", "My own cook will be hearing about this.", "I may buy the place." };
        static readonly string[] saidDear = { "At that price I expected the fish to sing.", "Good, but I felt my purse get lighter as I chewed." };

        public static string Voice(Pawn p, float stars, bool walkedOut, bool dear)
        {
            int band = walkedOut ? 0 : stars <= 2f ? 1 : stars <= 3.5f ? 2 : stars <= 4.5f ? 3 : 4;
            string line = said[band].RandomElement();
            if (dear && band >= 1 && band <= 3 && Rand.Chance(0.5f)) line = saidDear.RandomElement();
            else if (band >= 3 && Rand.Chance(0.3f))
            {
                int purse = Purse(p);
                if (purse == Pauper) line = saidPauper.RandomElement();
                else if (purse == Magnate) line = saidMagnate.RandomElement();
            }
            return " \"" + line + "\"";
        }

        public static string TasteLabel(int taste) { return tasteLabel[Mathf.Clamp(taste, 0, tasteLabel.Length - 1)]; }
        public static string PurseLabel(int purse) { return purseLabel[Mathf.Clamp(purse, 0, purseLabel.Length - 1)]; }
        public static float PriceFactor(int purse) { return priceFactor[Mathf.Clamp(purse, 0, 3)]; }
        public static float TipFactor(int purse) { return tipFactor[Mathf.Clamp(purse, 0, 3)]; }

        public static string Describe(Pawn p)
        {
            int t = Taste(p);
            return (t == Any ? "will eat anything" : "wants " + TasteLabel(t)) + ", " + PurseLabel(Purse(p));
        }
    }

    // GOOD-LUCK COIN: what is written on the frame.
    public class CompLuckCoin : ThingComp
    {
        public string bar = "", diner = "", date = "";
        public bool first = true;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref bar, "osCoinBar", "");
            Scribe_Values.Look(ref diner, "osCoinDiner", "");
            Scribe_Values.Look(ref date, "osCoinDate", "");
            Scribe_Values.Look(ref first, "osCoinFirst", true);
        }

        public string Written
        {
            get
            {
                if (bar.NullOrEmpty()) return "A coin in a frame. Nothing is written on it.";
                return (first ? "The first silver taken at " : "Silver taken at ") + bar + (date.NullOrEmpty() ? "" : ", " + date) + (diner.NullOrEmpty() ? "." : ", from " + diner + ".");
            }
        }

        public override string CompInspectStringExtra() { return Written; }
        public override string GetDescriptionPart() { return Written; }
    }

    // WALL OF FIRSTS: what is written on a framed first.
    public class CompFramedFirst : ThingComp
    {
        public int kind;
        public string bar = "", diner = "", date = "";
        static readonly string[] what = { "A newspaper clipping: the first five-star review of ", "A critic's calling card, left on the counter of ", "The handwritten menu of the first banquet at " };

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref kind, "osFirstKind");
            Scribe_Values.Look(ref bar, "osFirstBar", "");
            Scribe_Values.Look(ref diner, "osFirstDiner", "");
            Scribe_Values.Look(ref date, "osFirstDate", "");
        }

        public string Written
        {
            get
            {
                if (bar.NullOrEmpty()) return "A frame with nothing in it yet.";
                int k = kind < 0 || kind >= what.Length ? 0 : kind;
                return what[k] + bar + (date.NullOrEmpty() ? "" : ", " + date) + (diner.NullOrEmpty() ? "." : (k == 2 ? ", for " : ", by ") + diner + ".");
            }
        }

        public override string TransformLabel(string label)
        {
            int k = kind < 0 || kind >= what.Length ? 0 : kind;
            return k == 0 ? "framed review" : k == 1 ? "framed critic's card" : "framed banquet menu";
        }
        public override string CompInspectStringExtra() { return Written; }
        public override string GetDescriptionPart() { return Written; }
    }

    // THE ANNIVERSARY EVENING: what is cut into the bar's brass plaque.
    public class CompPlaque : ThingComp
    {
        public string bar = "", date = "";

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref bar, "osPlaqueBar", "");
            Scribe_Values.Look(ref date, "osPlaqueDate", "");
        }

        public string Written
        {
            get { return bar.NullOrEmpty() ? "A brass plaque with nothing cut into it yet." : bar + ". First plate served on " + date + "."; }
        }

        public override string CompInspectStringExtra() { return Written; }
        public override string GetDescriptionPart() { return Written; }
    }
}
