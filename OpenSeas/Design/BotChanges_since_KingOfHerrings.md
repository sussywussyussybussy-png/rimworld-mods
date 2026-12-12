# Bot changes since the King of Herrings (review, 2026-12-07)

Source: `D:\RimWorldModsRepo`, branch `origin/cooking-update`, compared with `main` (`b4155e9`, the
"visual overhaul of the Driller and King of Herrings" brief). The bot is a cloud Claude session. It made
432 commits from 12-06 16:58 to 12-07 11:07 and paused itself after "round 400", as you told it to.
Its notes are in `OpenSeas/Design/CookingBacklog.md` on that branch.

## Review findings

1. **None of this is in the zip or in your installed mod.** `rimworld-mods-main.zip` is the `main` branch,
   and the bot never merged anything into `main`. The zip has the same files as `main`, and the installed
   `Mods\OpenSeas` folder is almost the same as `main` too.
2. **The branch does not compile.** A test build (csc, as in `Source/build.sh`, built in the scratchpad
   only) stops with 16 errors in 6 places:
   - `Carcass.cs:375`: `JobDefOf.UseItem` does not exist (from `a0e9423`, carcasses)
   - `SushiBar.cs:7003, 7009`: `IncidentCategoryDefOf.FactionArrival` does not exist (from `dad8167`, the first sushi bar commit)
   - `SushiBar.cs:9552`: `dining` is used before it is declared (from `0c2db45`, rushed order reviewed better)
   - `SushiBar.cs:9694, 9706, 9716`: the same `dining` problem (from `ff657ab`, the counter show)
   - `SushiBar.cs:9968`: `house` is declared twice in the same scope (from `0c01900`, booked parties become households)
   - `SushiBar.cs:11790, 11802, 11813`: a `string`/`TaggedString` ternary that C# 5 can't type (from `dd678c1`, the limited run)
   The compiler may report more errors once these are fixed. The bot says itself that it "cannot build or
   run the game", so **all of this is untested.**
3. **Size.** 294 files changed, +41,529 / -155 lines. `SushiBar.cs` alone has 13,580 lines. The cooking
   defs (`Cooking.xml`, 7,024 lines, and `Carcass.xml`) are only in `Source/staged/files/Defs`, so they need
   the new DLL before they can go live.
4. **Leftover file.** `Source/AudioGen/cloud/__pycache__/DishPolishRest.cpython-313.pyc` was committed by mistake.
5. **Boss files changed in both places.** `Defs/Driller.xml`, `Defs/Envoy.xml` and `Defs/CareyLoot.xml`
   were changed in the live `Defs` folder as well as in `staged`.

## About "since the King of Herrings"

The King of Herrings itself (`Envoy.cs`, `Defs/Envoy.xml`) was already in your first commit (`8c823f7`,
12-06 04:31). The bot's first King of Herrings commit is `74b473f` (12-06 17:04, the three-phase boss
fight). Only one bot commit is older than that: `102c659`, the Ripsaw boring diagonally. It is listed
below anyway, so this file covers every commit the bot made.

## All 432 commits, grouped (oldest first in each group; times are UTC)

## Fixes and housekeeping (corrections to the bot's own earlier commits, backlog edits) (14 commits)

- `4caa838` 12-06 18:02 — Backlog renumbered
- `f71a451` 12-06 19:02 — Backlog: renumber the ideas
- `f8c2fc4` 12-06 19:12 — Bar audio: no standing offset in the plucked string
- `e52a478` 12-06 19:37 — Sushi bar: tidy the inspector's header comment
- `8e1a6dd` 12-06 23:05 — Art script: the certificate imports math itself
- `eebcec9` 12-06 23:23 — Backlog: drop a wrong note on iced tea
- `167f45c` 12-06 23:55 — Backlog: round numbers after the leviathan round
- `ab52371` 12-07 00:19 — Sushi bar: the shopping list calls the catch board's count by its right name
- `39b7fff` 12-07 03:40 — Sushi bar: a display case for the best plate; remove a duplicate cat bowl def
- `7119fd0` 12-07 08:14 — Tidy orders: unmade cook-to-order plates come off the bills when nobody waits
- `08e26aa` 12-07 09:39 — Startup check: correct the header comment
- `8bfcf0a` 12-07 10:21 — Cancellation list: rename the stand-in regular's field, which clashed with an existing one
- `e978937` 12-07 10:23 — Reminder cards: use the smithy's working sound, a name the game is sure to have
- `1859cc2` 12-07 10:41 — A word at the door: put the walk's catch back with its try

## Bosses, carcasses and boss visuals (6 commits)

- `102c659` 12-06 16:58 — Ripsaw: bore diagonally, eight directions in all
- `74b473f` 12-06 17:04 — King of Herrings: a real three-phase boss fight
- `a0e9423` 12-06 17:13 — Leviathan carcasses and sashimi: whale, Feeder, Driller, King of Herrings
- `bfe41e2` 12-06 17:15 — Carcasses for the Beachcomber, God and Mother Carey
- `a7becae` 12-06 17:43 — Driller visual overhaul: old, scarred, chipped saw, grinding chain, gills, debris
- `fe20769` 12-06 17:48 — King of Herrings visual overhaul: crown, mirror scales, sliding sheen, phase looks

## Leviathan / Devil Whale (31 commits)

- `1ee469c` 12-06 23:37 — Devil Whale: the wake
- `2af06c9` 12-06 23:39 — Devil Whale: pilot fish
- `d165298` 12-06 23:40 — Devil Whale: the omen
- `c06a160` 12-06 23:55 — Devil Whale: its record and its pilot fish on the catch board
- `f22ed83` 12-07 00:10 — Leviathan: a whale that passes in peace may leave ambergris
- `4d62f87` 12-07 00:28 — Leviathan: the omen is on the catch board and at the bar
- `8d0be98` 12-07 00:49 — Leviathan: the scarred whale carries the old iron in its back
- `784dd04` 12-07 01:08 — Leviathan: traders bid for ambergris, and perfume is made of it
- `94f6c81` 12-07 03:08 — Leviathan: people stop to watch the whale pass
- `1a0612a` 12-07 03:29 — Leviathan: an old harpoon is cut from the scarred whale's carcass
- `dbb439d` 12-07 03:49 — Leviathan: the whale knows the smell of ambergris perfume
- `876ff60` 12-07 04:03 — Leviathan: visitors who watch the whale carry the tale home
- `9db073f` 12-07 04:15 — Leviathan: an old iron by the sushi bar is a talking point
- `8b38d26` 12-07 04:34 — Leviathan: perfume poured on the sea turns the passing whale aside
- `2ddfd41` 12-07 04:54 — Leviathan: the whale is heard far off the night after a peaceful passing
- `2f97d08` 12-07 05:11 — Leviathan: a passing whale circles off a shore where the old iron hangs
- `d04e9c5` 12-07 05:31 — Leviathan: the perfume's slick shows on the sea and betters the fish landed in it
- `568ad8c` 12-07 05:52 — Leviathan: answer the night song on a shell horn; the next whale is slower to anger
- `e45ef2b` 12-07 06:11 — The circle counted: a colonist who twice watches the whale circle the iron says so
- `bab08cf` 12-07 06:31 — Fishing the slick: the catch board shows it and fishers go to it
- `a61ac46` 12-07 08:16 — The whale answers back: the answered whale calls once as it passes
- `1821c13` 12-07 08:38 — The counted circle told: a faction told at the bar asks after the ambergris sooner
- `1b34d52` 12-07 08:58 — The slick drifts: it moves over the day and stains the shore it touches
- `e3c051e` 12-07 09:09 — The horn handed on: a colonist the whale answered teaches the call, and the shore has two voices
- `ce39c32` 12-07 09:19 — The trader's own tale: a told faction's trader brings word of the kin, and the whale comes sooner
- `b1491ba` 12-07 09:37 — Gathered off the sand: the stained sand can be scraped for a lump of ambergris the day it lands
- `4a46160` 12-07 09:57 — The call across the water: a caller at home and one away with a caravan answer each other at dusk
- `f32c975` 12-07 10:13 — Word sent ahead: while the traders' word of the kin stands, a shell horn blown at dusk makes the coming whale pass calm
- `78ba34a` 12-07 10:33 — The scraper's nose: a colonist who has scraped the stained sand smells a slick and says which way it lies
- `2462907` 12-07 10:55 — The call at sea: a colony ship with a caller aboard is passed by, once a voyage
- `97912f6` 12-07 11:07 — The horn at the board: the catch board names who blows the horn from the shore at dusk; loop paused after round 400

## Fish: specimens, grades and swimming fish (11 commits)

- `51c8a15` 12-06 23:36 — Specimens: fish and sea creatures come in grades, and the grade shows
- `c728dfe` 12-06 23:43 — Sushi bar: specimens at the bar
- `242461b` 12-06 23:46 — Swimming fish: every catchable fish also swims
- `6f2facd` 12-06 23:46 — Swimming fish: shoals of one kind, fine ones announced, listed on the catch board
- `06c2e24` 12-06 23:49 — Swimming fish: marked for hunting, they can be scooped by swimmers and boats
- `fff9b90` 12-07 00:54 — Sushi bar: bottles carry the house's name; fish grades attach on time
- `1af9456` 12-07 06:15 — Fisher's eye: the Animals skill of whoever lands a fish moves its grade
- `674e3cd` 12-07 06:18 — The trophy board: mount a legendary specimen by the bar
- `eb3224e` 12-07 06:18 — Specimen of the day: the first diner to have it pays double and tells the town
- `9ab1912` 12-07 08:25 — Fat fish: a week of feeding puts a specimen grade on the tank's fish, once
- `97429be` 12-07 08:51 — Dive order from the list: the catch board marks the swimming fish that are short

## Catch board, ledger, books and record-keeping (38 commits)

- `2115b9c` 12-06 18:03 — Sushi bar: the ledger
- `9453331` 12-06 18:21 — A catch board listing the colony's fish and what the bars are waiting for
- `4babc17` 12-06 19:25 — Catch board: what to dive for, what to cook, and each bar's stock by style
- `3e99394` 12-06 19:53 — Sushi bar: a guest book
- `9f45b66` 12-06 22:44 — Catch board: the board alert
- `b3377bb` 12-06 22:45 — Catch board: the prep list
- `c953c13` 12-06 22:51 — Fame scroll: who ate it
- `cb9c66c` 12-06 22:53 — Fame scroll: the lost dishes
- `884e33f` 12-06 23:29 — Sushi bar: cards on the ledger
- `1ad2fec` 12-06 23:41 — Sushi bar: the ledger tidied under headings
- `eae1c37` 12-06 23:51 — Sushi bar: the talk of the town on the catch board
- `20da040` 12-06 23:56 — Guest book: signed pages
- `5f4261e` 12-06 23:58 — Guest book: colonists read it in passing
- `40d3667` 12-07 00:19 — Sushi bar: the catch board lists what standing orders will need
- `a85531e` 12-07 00:47 — Cellar book: one window for what is ageing and in store
- `9210008` 12-07 04:22 — Catch board: the full reading says where wanted and in-season fish swim
- `7258340` 12-07 04:24 — Catch board: a cook alert for new lines on the to-cook list
- `623f313` 12-07 04:26 — Catch board: prep at dawn, and cooked plates not yet carried up are not ordered twice
- `de9e77c` 12-07 04:27 — Catch board: a dive slip sends a chosen colonist to the water
- `4ad6b90` 12-07 04:36 — Catch board: a cook-off between the two rival cooks, judged by diners' stars
- `52b54cf` 12-07 04:39 — Fame scroll: the critic or a magnate signs beside a five-star name
- `7689901` 12-07 05:04 — Fame scroll: rivals seen off are written at its foot
- `06049e1` 12-07 05:22 — Season calendar: a second page on the catch board's Read window
- `ef3ecd1` 12-07 06:23 — The complaint book: one-star reviews kept with their cause on the ledger
- `0a5d1e0` 12-07 06:24 — The book's first page: kept for good and read out on the bar's anniversary
- `4cff5d9` 12-07 06:25 — The book's first page: the anniversary reading and its thought
- `6afd83e` 12-07 06:27 — A page torn out: walkouts scrawl in the guest book until a host removes it
- `7bf528d` 12-07 06:28 — The cook in the book: entries name the cook, who is glad to find them
- `3914373` 12-07 06:33 — A reading corner: a chair by the guest book makes reading it a recreation
- `5def2a8` 12-07 08:53 — Yesterday's sales on the board: what each bar sold by fish, against the store
- `7728a4d` 12-07 08:55 — Sell-through: made and sold over three days beside each dish on the menu
- `669104f` 12-07 09:13 — Kitchen garden tally: the ledger counts garnishes picked that morning by season
- `aac7d3a` 12-07 09:20 — Tasting plate tally: the ledger counts tasting plates sold and how many of those diners stayed
- `7691455` 12-07 09:27 — Cellar book from the bar: opens from the ledger and shows what each bar used yesterday
- `c196659` 12-07 09:29 — Low stock marks: a mark per kept thing in the cellar book; red below it, and on the catch board
- `e2b3b72` 12-07 09:39 — Startup check: one log line counting the fish, dishes, recipes and bars the mod found
- `a405db1` 12-07 09:45 — Family tree: the ledger shows a bar's whole line; three generations go on the fame scroll
- `a97bec6` 12-07 11:03 — Trimmings on order: the catch board says how many fish trimmings the bills are short

## Kitchen, ingredients, storage and dishes (61 commits)

- `7028be9` 12-06 17:22 — Cooking: fish tiers, freshness, quality dishes and the sushi counter
- `a96a8b5` 12-06 17:35 — Bar progression: learned dishes, fine dining furniture, fish tank, selling
- `f5328fb` 12-06 18:05 — Live fish: straight from the tank makes a better dish
- `dd28664` 12-06 18:13 — Cooking: fish trimmings from fine dishes, and a staff meal made of them
- `3f701e7` 12-06 18:41 — Sushi bar: diners point at a fish in the tank and wait for it
- `fdcaa37` 12-06 18:44 — An ice box: fish kept in it rot at half the pace
- `192b811` 12-06 18:53 — Sushi bar: radish, citron and scallion garnishes for fried, grilled and stewed dishes
- `a611d69` 12-06 18:54 — Bottled soy sauce: brewed from soybeans, sold to any trader, used for condiment sets
- `2d0f476` 12-06 19:04 — Cooking: fish stock from trimmings, and a finer stew made with it
- `fd1ace9` 12-06 19:10 — Cooking art: the dishes lit and shaded
- `25d8751` 12-06 19:27 — Cooking: a named dish is signed by its cook
- `f275471` 12-06 19:39 — Cooking: every fish has a season at its best and one when it is poor
- `adfb3a7` 12-06 19:45 — Cooking: cups of green tea for the colony's own table
- `9cdd29f` 12-06 19:59 — Sushi bar: a show tank
- `5ba3cf9` 12-06 20:00 — Cooking: fish in a tank or an ice box say so when selected
- `90c4cf5` 12-06 20:02 — Cooking: cut ice in the cold for the ice box
- `045dc44` 12-06 20:11 — Cooking: a kitchen planter for the bar's crops
- `5d4b32d` 12-06 20:13 — Sushi bar: pickles, a side for any style
- `f2aad89` 12-06 20:15 — Cooking: a soy cask that ages bottled soy
- `8ba512d` 12-06 22:03 — Cooking: fish frames, stock from bones, grilled frame snack
- `7a25568` 12-06 22:15 — Cooking art: the rest of the dishes, the counter and the bars lit
- `873d7b7` 12-06 22:17 — Cooking: a gold ring on masterwork dishes, a glow on legendary ones
- `9fd496e` 12-06 22:19 — Cooking: kitchen sounds, a knife on the board and oil in the pan
- `393016c` 12-06 22:49 — Cooking: the rival cooks
- `a9282f2` 12-06 23:08 — Cooking: season on the fish
- `42a206c` 12-07 00:05 — Sushi bar: feeding time for the tank
- `1140972` 12-07 00:06 — Sushi bar: the fish in a tank are drawn swimming
- `e7830a3` 12-07 00:15 — Ice cutting: ice kept under a roof on stone lasts five times as long
- `f36492a` 12-07 00:27 — Sushi bar: a menu stand, so nobody is let down by what is in stock
- `ef48b37` 12-07 00:37 — Sushi bar: a garnish picked the same day counts double
- `fbfd4a2` 12-07 00:39 — Sushi bar: a herb shelf puts a sprig on every plate
- `e90440f` 12-07 00:41 — Sushi bar: pickled fish, a cheap dish that keeps thirty days
- `bd3eeb4` 12-07 00:45 — Soy cask: aged soy left a second season becomes two-year soy
- `e102ae4` 12-07 03:11 — Kitchen: fish stock for patients in bed
- `3e2efe3` 12-07 03:13 — Kitchen: miso, and miso soup at the bar
- `f79bc8e` 12-07 03:25 — Sushi bar: a fed bar cat keeps vermin off the stock
- `3a016f4` 12-07 03:33 — Art: the lighting pass for ingredients, bottles and small goods
- `5387164` 12-07 04:05 — Cooking: fried fish bites and a fish hotpot
- `7746abe` 12-07 04:44 — Cooking: named dishes are reserved for the bar unless released
- `b3c6f9b` 12-07 04:46 — Cooking: an alert for a named dish past its best
- `77bd965` 12-07 08:23 — Reserved in the tank: a pointed-at fish is kept out of other bills
- `7ff3d22` 12-07 08:27 — Clear glass: the tank pictures without painted fish, a ripple of light instead
- `a1b08d6` 12-07 08:29 — The tank at feeding time: the drawn fish rush to one corner, bubbles rise
- `f299277` 12-07 08:32 — Yesterday's fish: the critic and magnates get the fresher plate of the same fish
- `6cd2eb9` 12-07 08:34 — Catch of the hour: a dish of fish landed within the hour is straight off the boat
- `94ce19a` 12-07 08:36 — Rescue the catch: a live fish out of the water can be sent back to a tank
- `f503f3c` 12-07 08:40 — Tank capacity: a tank says what it holds, and the menu warns when full or empty
- `42670d8` 12-07 08:42 — Sawdust: wood stacked in an ice house packs the blocks, a tenth of the pace
- `5df747c` 12-07 08:44 — Ice for the drinks: sake over ice on hot days, a block to twenty cups
- `2d31dcb` 12-07 09:14 — Wilted: a garnish over three days from the field is limp, and the ice box holds the clock
- `22bceaa` 12-07 09:14 — Named herbs: the sprig is shiso, mitsuba or sansho by dish, doubled for a matching taste
- `17b4b23` 12-07 09:16 — Winter herbs: a frozen herb shelf gives nothing; a heated room keeps it going
- `bd6b3c1` 12-07 09:17 — The crock: a pickling crock turns fish into pickled fish in five days with no cook
- `f94af8c` 12-07 09:18 — Pickles on the side: to a pauper a dish of pickles is the whole garnish, and not billed
- `0057b4b` 12-07 09:23 — Two-year set: a condiment set of two-year soy for every wealthy diner's raw dish
- `6200498` 12-07 09:25 — Cask label: a soy cask can be named, and its soy carries the name and year
- `d27a925` 12-07 10:07 — Booking alert: an alert names what a wedding, banquet or birthday booking still wants from the bar's stock
- `363fafb` 12-07 10:49 — Carried by hand: a doctor carries the broth for the sick to the bedside
- `d35da34` 12-07 10:51 — Stock for the cold: a chilled colonist coming indoors drinks a pot of fish stock and warms up faster
- `04c1d3c` 12-07 10:53 — Miso crock: a crock ages miso over ten days, and aged miso makes the soup a star and a half
- `5ec5eb6` 12-07 11:00 — Miso-glazed fish: grilled at the counter with a tub of miso, a step finer

## Sushi bar: diners, staff, bookings, regulars, events and the room (271 commits)

- `dad8167` 12-06 17:30 — Sushi bar: diners, hosts, payment, tips, reviews, reputation and requests
- `814ade6` 12-06 17:51 — Sushi bar: diners have tastes and purses
- `959cda8` 12-06 17:54 — Sushi bar: a menu with a markup and dishes on or off offer
- `d2dcdb1` 12-06 17:57 — Fish of the day: dishes remember their fish, daily fashion, double tips
- `b8f334a` 12-06 17:58 — Sushi bar: regulars who are remembered and come back
- `791b644` 12-06 18:00 — Sushi bar: the critic's visit and the plaque
- `a780f7b` 12-06 18:02 — Sushi bar: sake, brewed from rice and poured with the plate
- `d31c1a7` 12-06 18:06 — Sushi bar: order tickets and patience bars over waiting diners
- `d1b78f9` 12-06 18:09 — Sushi bar: wasabi and soy crops, condiment sets served with raw dishes
- `ce24be7` 12-06 18:11 — Sushi bar: a magnate's banquet, three courses on a booked evening
- `6b6c90c` 12-06 18:15 — Sushi bar: coins, a bell and a gong
- `65c4e62` 12-06 18:16 — Sushi bar: happy hour, with its own price and fuller seats
- `cb76ac5` 12-06 18:19 — Sushi bar: a dish of the house, with a streak that lifts its price
- `b0624b3` 12-06 18:23 — Dishes of masterwork quality get names, and bars that serve them are talked of
- `19f6279` 12-06 18:25 — Sushi bar: a regular's usual dish
- `d84f083` 12-06 18:27 — Sushi bar: a rival's paid diner, and showing them the door
- `ba9195a` 12-06 18:29 — Sushi bar: a style of dish in season, by the time of year
- `36bec9a` 12-06 18:31 — Sushi bar: tea, grown, brewed by the pot and poured for diners without sake
- `9b47ba3` 12-06 18:34 — Sushi bar: regulars can run a tab
- `90d075a` 12-06 18:36 — Sushi bar: reviews end with a line in the diner's own words
- `79be7bc` 12-06 18:38 — Sushi bar: a name of its own
- `f9cd40e` 12-06 18:47 — Sushi bar: a cook-to-order button for what waiting diners want
- `fafa624` 12-06 18:50 — Sushi bar: a queue for seats when the bar is full
- `74f834d` 12-06 18:56 — Sushi bar: an apprentice who stands in when the host cannot serve
- `05c3478` 12-06 18:58 — Sushi bar: the magnate's wishes for a banquet, and a gift for a perfect one
- `3b723c3` 12-06 19:00 — Sushi bar: reservations for the evening
- `63fc86c` 12-06 19:02 — Sushi bar: the host's patter
- `83020a3` 12-06 19:06 — Sushi bar: staff fed by the house cook and serve faster
- `c911ab1` 12-06 19:08 — Sushi bar: a stray cat at the back door
- `fd7f916` 12-06 19:12 — Sushi bar: the room's murmur and a shamisen for five stars
- `fce6e4e` 12-06 19:14 — Sushi bar: last orders
- `0c8209a` 12-06 19:16 — Sushi bar: each bar keeps its own opening hours
- `01d79a8` 12-06 19:18 — Sushi bar: a set menu of two plates
- `67b9943` 12-06 19:21 — Sushi bar: a signboard that shows the dish of the house
- `a9cc954` 12-06 19:23 — Sushi bar: selling out of the house dish or the fish of the day
- `2455227` 12-06 19:29 — Sushi bar: a scroll of the named dishes the bars have served
- `7263be9` 12-06 19:31 — Sushi bar: a regular's birthday
- `df899ca` 12-06 19:33 — Sushi bar: a regular's bottle kept behind the bar
- `06db04b` 12-06 19:35 — Sushi bar: the rival bar has a name, a standing and a feud to win or lose
- `a7db8d0` 12-06 19:37 — Sushi bar: the health inspector
- `26b9b56` 12-06 19:41 — Sushi bar: festival nights at midsummer and midwinter
- `4cb7223` 12-06 19:43 — Sushi bar: the host makes tea for a magnate or the critic
- `21411d8` 12-06 19:47 — Sushi bar: call in the regulars' tabs
- `04034e8` 12-06 19:49 — Sushi bar: a loyalty card for regulars
- `3f190f2` 12-06 19:51 — Sushi bar: word of mouth
- `21a4805` 12-06 19:55 — Sushi bar: the name over the door
- `db267f5` 12-06 19:57 — Sushi bar: each bar builds its own following
- `523ace8` 12-06 19:57 — Sushi bar: the pointed-at fish on the order ticket
- `444f014` 12-06 20:03 — Sushi bar: standing orders
- `9ad80f4` 12-06 20:05 — Sushi bar: the host can rush an order
- `ff2d7e4` 12-06 20:07 — Sushi bar: a waiting bench for the queue
- `3c91b55` 12-06 20:09 — Sushi bar: a long bar with five seats
- `aad04f9` 12-06 20:17 — Sushi bar: export orders from friendly factions
- `74e4415` 12-06 20:19 — Sushi bar: a late shift run by the apprentice
- `0419809` 12-06 20:21 — Sushi bar: an apprentice graduates to a bar of their own
- `d9067d7` 12-06 20:23 — Sushi bar: a perfect banquet makes the magnate a patron
- `a09a528` 12-06 20:25 — Sushi bar: a wedding party
- `67070d0` 12-06 20:27 — Sushi bar: bookings carry a name and a wish
- `4304e15` 12-06 20:29 — Sushi bar: no-shows and deposits on bookings
- `c6867c1` 12-06 21:59 — Sushi bar: the host's day off
- `388fb8c` 12-06 22:00 — Sushi bar: greeting at the door
- `8adf49b` 12-06 22:05 — Sushi bar: the soup course
- `b02a7e9` 12-06 22:07 — Sushi bar: the family meal
- `1b994ed` 12-06 22:09 — Sushi bar: the staff tips jar
- `09da850` 12-06 22:11 — Sushi bar: the cat's bowl
- `783574a` 12-06 22:13 — Sushi bar: the lucky cat
- `94cd2d2` 12-06 22:21 — Sushi bar: the house musician
- `85fc55d` 12-06 22:23 — Sushi bar: the lock-in
- `ec194d3` 12-06 22:25 — Sushi bar: closing up
- `5bc1f89` 12-06 22:27 — Sushi bar: a day off for the bar
- `1620d78` 12-06 22:29 — Sushi bar: the breakfast trade
- `b9860ea` 12-06 22:31 — Sushi bar: the tasting flight
- `bb75ffb` 12-06 22:33 — Sushi bar: the set of the season
- `b56d469` 12-06 22:35 — Sushi bar: the sign of the day
- `01f90c4` 12-06 22:37 — Sushi bar: the noren
- `f4b7a29` 12-06 22:39 — Sushi bar: the queue for tomorrow
- `dd678c1` 12-06 22:41 — Sushi bar: the limited run
- `c3085ca` 12-06 22:47 — Sushi bar: the cook's name in the review
- `2dffcde` 12-06 22:56 — Sushi bar: the birthday gift
- `8b01cd6` 12-06 22:58 — Sushi bar: the bar's own anniversary
- `69f3877` 12-06 22:59 — Sushi bar: the bottle shelf
- `1f9c68e` 12-06 23:00 — Sushi bar: a round for the bar
- `b583993` 12-06 23:01 — Sushi bar: a new rival
- `ed09a6e` 12-06 23:03 — Sushi bar: the poached cook
- `ab06a82` 12-06 23:05 — Sushi bar: the certificate on the wall
- `c79afb7` 12-06 23:07 — Sushi bar: closing clean
- `5ff0796` 12-06 23:11 — Sushi bar: first of the season
- `8f3f359` 12-06 23:13 — Sushi bar: proper fireworks
- `e5bc691` 12-06 23:14 — Sushi bar: the festival dish
- `4e701ea` 12-06 23:17 — Sushi bar: the jade tea set
- `1d372ee` 12-06 23:19 — Sushi bar: matcha
- `fc474ac` 12-06 23:21 — Sushi bar: the tea break
- `cf10d7f` 12-06 23:23 — Sushi bar: iced tea
- `3e0ac2d` 12-06 23:25 — Sushi bar: the bad debts
- `c9028c7` 12-06 23:27 — Sushi bar: the credit limit
- `95d80aa` 12-06 23:31 — Sushi bar: the gold card
- `7a12580` 12-06 23:42 — Sushi bar: the menu tidied under headings
- `f885e88` 12-06 23:53 — Sushi bar: bad word of mouth
- `0c0622d` 12-06 23:59 — Sushi bar: stars and tonight's occasion under the bar's name
- `bbf8093` 12-07 00:00 — Sushi bar: poaching the crowd
- `e2a942b` 12-07 00:01 — Sushi bar: followers' night
- `bb398d7` 12-07 00:02 — Sushi bar: a pointed-at fish is cooked to order
- `b160e85` 12-07 00:03 — Sushi bar: the fish they did not get
- `28d5b08` 12-07 00:11 — Sushi bar: a dish says how fresh its fish was
- `b05c04f` 12-07 00:13 — Sushi bar: an alert when kept fish is about to be lost
- `d0a0cc8` 12-07 00:16 — Sushi bar: shaved ice with berries on a hot day
- `a215d0d` 12-07 00:21 — Sushi bar: each dish has its own number for the standing orders
- `f14d0c6` 12-07 00:23 — Sushi bar: the apprentice serves while the host rushes an order
- `0c2db45` 12-07 00:24 — Sushi bar: a rushed order by a skilled host is reviewed better
- `69d9c88` 12-07 00:30 — Sushi bar: queuers carry their place in the line over their heads
- `9809d5c` 12-07 00:33 — Sushi bar: a new bar can take over an old bar's house
- `55954f7` 12-07 00:35 — Sushi bar: a long bar can have the apprentice serve beside the host
- `31c97bd` 12-07 00:43 — Sushi bar: a tasting plate of sides for a diner kept waiting
- `e4e9962` 12-07 00:51 — Sushi bar: an export order is collected by a courier
- `527c2ea` 12-07 00:55 — Sushi bar: night owls stay up for the late shift
- `383c2dc` 12-07 00:57 — Sushi bar: a graduate's bar remembers whose house it came from
- `661af5d` 12-07 00:58 — Sushi bar: the teacher visits a graduate's bar once a season
- `239b5bd` 12-07 00:59 — Sushi bar: a seat kept for the bar's patron
- `7150ddc` 12-07 01:00 — Sushi bar: the patron sends presents
- `f3ca337` 12-07 01:03 — Sushi bar: the wedding cake
- `7b102f0` 12-07 01:05 — Sushi bar: the wedding couple come back as regulars
- `5360919` 12-07 01:09 — Sushi bar: the booking book
- `0c01900` 12-07 01:11 — Sushi bar: booked parties come back and become households
- `e4dbd01` 12-07 01:13 — Sushi bar: give a held seat to the queue, at a risk
- `df11892` 12-07 01:15 — Sushi bar: a skilled host confirms bookings at noon
- `146054f` 12-07 02:58 — Sushi bar: the host eats a plate before service
- `fa1e5a5` 12-07 03:00 — Sushi bar: a rota for host and apprentice
- `73db36d` 12-07 03:02 — Sushi bar: a seat kept for regulars
- `9a26786` 12-07 03:03 — Sushi bar: the host sees a known regular to the door
- `00bf82b` 12-07 03:06 — Sushi bar: bar snacks for diners kept waiting
- `6e0f3ac` 12-07 03:15 — Sushi bar: courses shown on the ticket, and tastings
- `1532de5` 12-07 03:16 — Sushi bar: standing orders bill staff meals for the family meal
- `53f69c6` 12-07 03:18 — Sushi bar: host and apprentice share a bottle after a good evening
- `9905443` 12-07 03:21 — Sushi bar: five-star reviews sometimes name the cook
- `b5a6af3` 12-07 03:23 — Sushi bar: the tips jar can be paid in real silver
- `5d37753` 12-07 03:27 — Sushi bar: the bar cat has kittens, given to gold-card regulars
- `35a1cbf` 12-07 03:31 — Sushi bar: the first silver is framed for luck
- `6575d36` 12-07 03:35 — Sushi bar: an ornament of the season at the bar's corner
- `4ad1ec7` 12-07 03:38 — Sushi bar: the gold ring over a fine plate, and neighbours who want the same
- `09e8e08` 12-07 03:41 — Sushi bar: a simmer loop for the pots and a pour for tea and sake
- `ed69b87` 12-07 03:43 — Sushi bar: a dinner bell that sends the host for a waited-for plate
- `5f1ecc8` 12-07 03:45 — Sushi bar: a shamisen on a stand whose quality sets how long diners wait
- `6a83d45` 12-07 03:47 — Sushi bar: three more shamisen phrases, one for festival nights
- `70f6a72` 12-07 03:51 — Sushi bar: the lock-in is staged, with the regular and host sitting on
- `5925b9a` 12-07 03:53 — Sushi bar: a stew for the host the morning after a lock-in
- `31112fe` 12-07 03:55 — Sushi bar: the host sets out the counter at opening
- `a245e33` 12-07 03:56 — Sushi bar: the apprentice closes up and learns from it
- `5fee2a9` 12-07 03:58 — Sushi bar: a closed board on the counter, and notes under the door on the day off
- `6b4a97c` 12-07 03:59 — Sushi bar: a staff outing on the day off brings back tomorrow's fish of the day
- `5c00c99` 12-07 04:00 — Sushi bar: rice porridge, a proper breakfast
- `d776c4d` 12-07 04:01 — Sushi bar: breakfast for a caravan before it leaves
- `e96ff0f` 12-07 04:02 — Sushi bar: a tasting flight of one fish, nose to tail
- `7ba92fa` 12-07 04:04 — Sushi bar: a tasting flight paired with sake, a cup to a plate
- `6305b91` 12-07 04:06 — Sushi bar: the season's change, and the first set of the season on the house
- `18f18d0` 12-07 04:06 — Sushi bar: today's price chalked under the signboard
- `ce10222` 12-07 04:08 — Sushi bar: a second signboard shows the other thing and adds to the draw
- `6d4de6a` 12-07 04:09 — Sushi bar: a founding plaque and regulars on the house at the anniversary
- `3628e68` 12-07 04:10 — Sushi bar: the noren is hung at opening and carried in at closing
- `61bef0e` 12-07 04:11 — Sushi bar: house colours, with a crest on the noren and lantern
- `4de79c9` 12-07 04:13 — Sushi bar: numbered tickets let the back of the queue wander
- `d48cb6f` 12-07 04:17 — Sushi bar: a sell-out streak brings five to the door and a magnate
- `dfc3adb` 12-07 04:19 — Sushi bar: the limited dish on the sign, and a bid for the last plate
- `d4a4dd5` 12-07 04:21 — Sushi bar: standing orders never exceed the limited run
- `2dbce32` 12-07 04:30 — Sushi bar: a praised cook walks out and takes a bow
- `bd6fb3f` 12-07 04:32 — Sushi bar: cook of the month, chalked on the sign
- `91e2451` 12-07 04:38 — Rival cooks: the leader sometimes shows the other a trick
- `f6a6a6f` 12-07 04:42 — Sushi bar: a waiting diner reads the scroll of names
- `22c96b7` 12-07 04:48 — Sushi bar: a candle at the birthday guest's place
- `d54c9ea` 12-07 04:50 — Sushi bar: a card and a plate mend a missed birthday
- `eb2e636` 12-07 04:52 — Sushi bar: the house's first dish, asked for on the anniversary
- `cad18a2` 12-07 04:56 — Sushi bar: milestones by plates served
- `c730b0b` 12-07 04:58 — Bottle shelf: counted pours, keepers named, a low bottle leans
- `f0f68cc` 12-07 04:58 — Sushi bar: a house bottle poured for five-star diners
- `f8d10d4` 12-07 04:59 — Sushi bar: the host joins a round with a toast
- `46793ae` 12-07 05:00 — Sushi bar: a diner poured a cup may buy the regular's next bottle
- `278ee38` 12-07 05:03 — Sushi bar: each rival is known for a style, and beating it there hurts
- `c003183` 12-07 05:08 — Poaching back: hire the rival's cook for a season while winning the feud
- `4382486` 12-07 05:09 — Loyal to the house: a cook paid twice turns offers down alone
- `4647705` 12-07 05:13 — The inspector eats: a plate after a clean bill, a line on the certificate
- `ed673a3` 12-07 05:15 — Ten clean bills: a gilt frame and a week's notice from the inspector
- `3f54f04` 12-07 05:17 — Clear the ring: haul food going off out of the bar's ring before the inspector
- `84f7e4c` 12-07 05:19 — Mop and bucket: quicker closing up, the ring mopped while the bar is open
- `c22145e` 12-07 05:21 — Season filter on bills: a 'fish in season only' box on dish bills
- `97b1682` 12-07 05:24 — Firsts on the board: in-season fish whose first plate is still to be served
- `48df092` 12-07 05:26 — Last of the season: a farewell plate in a season's last three days
- `dccd96c` 12-07 05:29 — Fireworks for a wedding: white and gold bursts after a fine wedding
- `f777f38` 12-07 05:33 — Watching the fireworks: those out of doors stop to look and remember it
- `dfcee34` 12-07 05:35 — Festival stall: sells the festival's dish to passers-by on festival nights
- `2746d3d` 12-07 05:37 — Spring and autumn festivals, and coloured lights over the bar on festival nights
- `3b187ab` 12-07 05:39 — Quality on the tea set: finer sets are worth more, legendary ones are named
- `c19a317` 12-07 05:40 — Ceremony for regulars: the jade set comes out on a regular's fifth visit
- `40c2f10` 12-07 05:42 — Matcha for the ceremony only: a menu tick box keeps it off raw dishes
- `8ffdb5d` 12-07 05:45 — Matcha sweets: a dessert offered after a four star plate
- `64b2080` 12-07 05:47 — Tea for the cook: yesterday's busiest cook is collected before opening
- `4c1f7ed` 12-07 05:49 — Rattled: a host shaken that day makes the first long wait cost more
- `cbb901c` 12-07 05:53 — Hot sake: a fire in the ring warms the sake in winter
- `c22457a` 12-07 05:55 — Shaved ice: a summer sweet that cools a temper over a wait
- `20cf814` 12-07 05:57 — Making it right: a regular offers to pay back a written-off tab
- `4e1143c` 12-07 05:58 — The reminder: a polite note brings a regular back to settle a tab
- `80c7b2b` 12-07 06:00 — Tabs that carry: regulars settle past half the limit, interest each season
- `2509a80` 12-07 06:01 — Settling up day: regulars clear their slates on the last day of a quadrum
- `659be98` 12-07 06:04 — Sort the cards: click a heading of the regulars' table to sort by it
- `8d0eeb9` 12-07 06:06 — Lapsed regulars: marked on the cards, and a cook may write to them
- `7496664` 12-07 06:09 — The gold card's seat: a named seat with a brass plate, half a star better
- `3a09dad` 12-07 06:13 — A friend's first order: the gold-card regular's friend has their usual
- `26f2d38` 12-07 06:21 — An apology in person: the host ends bad talk, at the cost of half a day away
- `b80ff22` 12-07 07:58 — A painted star: gold star pictures under the bar's name, and a chime for a new one
- `2c99562` 12-07 08:00 — The closed sign: a named bar that is not serving says why under its name
- `a3ff7c7` 12-07 08:03 — A price war: two bars cutting prices three days running both lose face
- `4e9db87` 12-07 08:05 — Sister bars: two bars share their queue's overflow and leave each other's followers be
- `1be9776` 12-07 08:07 — The follower's seat: the longest-standing follower proposes a toast
- `ac92544` 12-07 08:09 — Followers with one bar: a lone bar wins a follower on the second five stars
- `e9076db` 12-07 08:12 — The knife on the ticket: diners wait longer while a cook is seen at work
- `ada67f9` 12-07 08:18 — Who got it: a diner whose pointed-at fish went to another names them
- `3dc1f78` 12-07 08:24 — Feeding as a show: a set feeding hour, diners watch, a child throws the food in
- `826f1b6` 12-07 08:47 — Sides switchboard: a tick on the menu for each extra the bar hands out, with counts
- `70ceddc` 12-07 08:49 — Hot day, cold plates: over 30C diners pass over stews and the grill
- `bcd2e7f` 12-07 08:57 — Orders message by dish: the morning's standing orders named dish by dish and table
- `4ec77ca` 12-07 08:59 — A host in their own right: 200 plates served alone make the apprentice a second host
- `37630f0` 12-07 09:00 — Who served you: reviews name the stand-in, who keeps their own memory of regulars
- `ff657ab` 12-07 09:01 — The counter show: diners watch the host cook a rushed order and do not mind the wait
- `fddfd60` 12-07 09:02 — Rush fatigue: a host who rushes more than three orders is slow with the next day's first plate
- `f9d9033` 12-07 09:03 — Reading the menu: queuers walk to the menu stand, pick, and move up the queue
- `7de47ce` 12-07 09:04 — Chalked specials: the menu stand shows the day's specials and leads diners to them
- `4df2010` 12-07 09:05 — Told the wait: a queuer facing over half an hour decides at once, without hard feelings
- `b833f2a` 12-07 09:06 — Take a number: ticket holders look round the sights within twelve cells of the bar
- `b90be87` 12-07 09:07 — Reopening night: the regulars come to see the new room after the house moves
- `c3ed332` 12-07 09:10 — Branch, not move: a new bar may open as a branch of the first, at half its reputation
- `0e3444d` 12-07 09:11 — Pick the second post: choose the second host's cell by clicking, edged in blue when selected
- `f983a18` 12-07 09:12 — Rivalry behind the bar: host and second host keep a daily tally of plates
- `c67a5b4` 12-07 09:21 — On the house: tasting plates free to regulars and the critic, by a toggle
- `7c461b1` 12-07 09:31 — The crate: export orders are packed into a crate the courier collects; a lost crate is a lost order
- `0b0ba7d` 12-07 09:33 — Courier's word: a courier fed well or kept past dark changes the size of the next order
- `da28b2a` 12-07 09:35 — Asked for by name: a buyer who had a house's bottles orders that house's only, and pays more
- `10050f4` 12-07 09:41 — Sake first: a night owl on the late shift asks for a bottle, or takes tea
- `d87fe85` 12-07 09:43 — Lantern lit: the bar lantern glows on the late shift, and night owls need it to find the bar
- `bcd66b8` 12-07 09:47 — Teacher's knife: handed to a graduate; a quarter star in reach, and the teacher is hurt if it is sold
- `aa122e6` 12-07 09:49 — The master walks in: the teacher walks to the pupil's bar and sits before the visit is judged
- `83d8605` 12-07 09:51 — Pupil returns the visit: a season after a good master's visit the pupil cooks for the teacher's bar
- `792652c` 12-07 09:53 — The patron sits: the first of a patron's banquet party takes the patron's seat and is served there
- `750a00f` 12-07 09:55 — Empty chair: a patron whose seat is taken away starts the next banquet half a star down
- `1c6cc78` 12-07 09:59 — The screen's room: diners see a dirty floor unless the patron's painted screen hides the kitchen
- `a8248b3` 12-07 10:00 — Patron's letters: the patron writes between banquets, asking after a fish, sending a friend or warning of the critic
- `77d64dd` 12-07 10:01 — Cake stand: a glass stand that shows the pressed cake off on a wedding day and draws visitors in
- `a9bd164` 12-07 10:02 — Leftover slices: cake not handed out by closing goes to the host and the apprentice
- `141816b` 12-07 10:03 — Seats for two: the bar's couple wait for two neighbouring seats and sit down together
- `da153d6` 12-07 10:05 — The first child: two years on, the bar's couple bring a child who eats a half portion and judges the sweets
- `c94d153` 12-07 10:09 — Turn a booking down: a booked wedding or a returning party can be refused politely from the booking book
- `3f87124` 12-07 10:11 — Household's seat: a regular household can be given the bar's last seat as their own
- `dc1d8bf` 12-07 10:14 — Word from the household: a regular household sends new parties to the bar, who tip kindly on their first evening
- `18269bf` 12-07 10:16 — Reading the party: a Social 10 host can tell a late party from a no-show after half the held hour
- `1fd64df` 12-07 10:19 — Standby stool: a folding stool by the bar saves a late party's booking when their seat was given away
- `a09a66e` 12-07 10:21 — Cancellation list: a cancelled booking's evening is offered to a regular out in the world, who comes in the party's place
- `482103a` 12-07 10:23 — Reminder cards: wooden cards let a host of any Social skill confirm the evening's bookings at noon
- `c5e6bd1` 12-07 10:25 — The last plates: after closing the staff eat what would not keep until opening
- `13cbda6` 12-07 10:26 — The host's verdict: a host who ate a dish before service earns half a star from the first diner given the same
- `4484d28` 12-07 10:29 — The apprentice's regulars: a regular known to both host and second thinks the better of the house
- `effcb67` 12-07 10:31 — Rota on the door: a board shows who serves which day, and regulars who favour today's server come for it
- `06add60` 12-07 10:35 — Corner cushion: a regular in the corner waits easier and now and then stays for a second plate
- `c498f45` 12-07 10:37 — Name on the corner: a regular's tenth plate in the corner puts their name on a brass tag there
- `2445201` 12-07 10:39 — The real walk: the host really walks a regular to the door and back when seeing them out
- `7d415f3` 12-07 10:41 — A word at the door: a regular seen out speaks of the bar at home, and a party of their people comes next day
- `34faf18` 12-07 10:44 — Snack and a drink: a diner who takes bar snacks takes sake or tea with them at once
- `7e77274` 12-07 10:46 — Snack bowl on the counter: with a bowl near, the host offers bar snacks down the queue
- `7289c6c` 12-07 11:01 — Tasting menu: sixty silver up front for the full run of courses
- `3c522f9` 12-07 11:02 — Course pacing: rushed courses cost half a star; a bar clock paces them
- `cf9a621` 12-07 11:03 — Second helping: the staff meals' cook is called to the family meal
- `bf15319` 12-07 11:05 — The good bottle: a sake rack ages sake a year, and the closing drink takes it first
- `1d3db40` 12-07 11:05 — Toast to the regular: the closing drink names the five-star regular, who is known thereafter
- `6c78bdf` 12-07 11:06 — Called to the counter: a cook complimented three times in an evening takes a bow at closing
- `2211edd` 12-07 11:06 — The cook's following: a cook complimented ten times makes diners more patient on their days
