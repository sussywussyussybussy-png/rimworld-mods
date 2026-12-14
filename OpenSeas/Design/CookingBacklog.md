# Cooking update: progress and backlog

Branch: `cooking-update`. Work is done by a cloud session that cannot build or run the game, so everything
below is **untested in the game** until it is built locally.

## Where to pick up next
**The loop RESUMED on 8 December, on top of the user's own work** (16 commits: the six compile errors fixed;
fish as proper animals with rarities, counterparts and hunting methods; a dish for every sea creature
(Specialties.cs); seven reviewers (Reviewers.cs); underwater diners; the sushi bar room; restyled bar windows;
Vanilla Expanded as one kitchen). Read the header block of a file of theirs before touching it, and build on
their systems rather than beside them. The user asked for **creativity and bizarre ideas**: the backlog at the
bottom now starts with a batch of stranger ones; keep adding odd ones each round alongside the ordinary.

**COMPILE FOR REAL before every commit:** `sh OpenSeas/Source/cloud-build.sh` (mono's mcs, C# 5, against the
RimWorld 1.7 reference assemblies, the .NET 10 reference pack and Harmony, fetched from NuGet into /tmp/os-ref
the first time). It must end "Compilation succeeded". It catches what parsing missed (a DefOf field that does
not exist: use DefDatabase<...>.GetNamed; a local used before it is declared or declared twice; a string /
TaggedString ternary: cast LabelCap to string).

**PAUSED for the art overhaul (9 Dec):** the user asked for a complete visual overhaul, every creature its own drawing and then the home gifts and items; the feature rounds wait until it is done. Work from `Design/Redesign.md` first (look-alike creatures made into new animals: kind, behaviour and art, one floor a round), then `Design/ArtOverhaul.md`. Next free ErrorOnce id 81224378 (PitWays.cs took 81224373 to 81224377). When it is finished, the pigeon loft resumes at round 1115.

**State at round 1114:** the cesspit runs to round 1114. Below the unbottom there are new strata every ten rounds
(lost property 630, bathhouse 640, theatre 650, clockworks 660, observatory 670 `PitStars.cs`, nursery 680
`PitNursery.cs`, post office 690 `PitPost.cs`, fairground 700 `PitFair.cs`, menagerie 710 `PitMenagerie.cs`, finished
in 719 with the last parade), each grown for nine rounds. The drowned railway station (`PitStation.cs`) was started in
720: departures boards tell the hour the train comes in, once a dive; 721 added platform tickets (porter crabs hand them out, the guard shark punches them), 722 the tea room at four and a whistle fish kettle at the bar, 723 the night mail gives a mailbag and a season ticket, 724 riding the train with a ticket (souvenir snow globes), 725 ever-coal from coal eels (glows and warms a room at home), 726 turning a signal ray to green brings the train early, 727 lost luggage found by following a tail-lamp snail, 728 the station cat, finished in 729 with trainspotting (every station on the line, a framed map of the line) (ideas in Cesspit.md, round 720). (Check `PitBiomes.cs` for a key before planning a stratum:
the salt cathedral and the upside-down sea already existed.) The drowned lighthouse (`PitLighthouse.cs`) was started in 730: spiral stairs
going down to the lamp, whose beam dazzles the hunters once a dive; 731 the keeper's log (an entry a dive, read at home), 732 lens glass from lens jellies (rainbows at the bar), 733 the wrecker angler's false light (cannot fool divers who saw the lamp; its lure lights a room), 734 the lightkeeper shows a diver to trim the wick (the beam every hour), 735 fog (hunters see half as far, stairs found only by lowing foghorn cods), 736 a lighthouse lamp at home (lens glass + false light; its beam dazzles enemies at night), 737 wick octopuses light stairs in fog and leave wick-lights, 738 counting the steps behind a stair eel (always one more), finished in 739 with the keeper relieved of duty (twelve log entries: a telescope, and home lamps sweep further). The drowned lido (`PitLido.cs`) was started in 740: diving boards over pools of AIR (a new terrain PitLandmarks.IsAir counts), and diving in; 741 the lifeguard keeps hunters off the pools, and its whistle, 742 deckchairs from deckchair crabs, 743 closing time at six (a bell, the lifeguard off duty, a drain shark), 744 the café at eleven and jelly ices at the bar, 745 chlorine rays glide over divers and clean off stings and lampreys, 746 turnstile eels let in divers with a ticket from the drowned station (and spill the coin box) and hold the rest, 747 the wave machine at three (swells of air carry everyone in a pool to the far end; mullets surf), 748 the drain shark holds the lost property (wedding rings and one thing lost from an earlier stratum), finished in 749 with the diving gala (eight dives off the boards ever, scored by costume mullets: a gala cup, and the lifeguard keeps the pools after closing). The drowned department store (`PitStore.cs`) was started in 750: shop carpet, escalators that run down only (a diver standing at one is carried to another, a floor further down, and a voice calls what is on it; the deepest floor ever is kept in PitLog.storeDeepest), seven creatures (mannequin crab, hatbox snail, price-tag squid / lift-operator angler, fur-coat cuttle, floorwalker shark (hunter) / the grotto seal, rare); 751 the lift (the lift-operator angler takes a diver up a floor, the only way up; from the ground floor to the roof garden, tea), 752 the grotto seal's presents (wrapped, opened at home; coal for the naughty), 753 posing with mannequin crabs by day and passing for a coat beside fur-coat cuttles by night (hunters skip a still diver among the coats), 754 the bargain bin on the bargain basement (a free find once a dive) and a specials board at the sushi bar from a price-tag squid, 755 the floorwalker's badge (carried, floorwalker sharks leave a diver alone) and the grotto seal's sack (three presents, and the colony is sad), 756 hatboxes from hatbox snails (a good hat inside), 757 a bin on every deep floor (change, lids, a fruitcake, a return from another stratum, and a bin with no bottom), 758 lift music on the tannoy at eleven at night (hunters calm, floorwalkers sway), finished in 759 with the closing-down sale (the first ride down to the floor with no bottom: every light on, the fish line the aisles, a till for home that rings itself up for a little silver every day). The drowned planetarium (`PitPlanetarium.cs`) was started in 760: planetarium carpet, star projectors (a diver by one looks up and sees one of 24 constellations of a sky that never was, kept in PitLog.skySeen), seven creatures (usher crab, dome jelly, orrery fish / projector octopus, meteor eel, blackout shark (hunter) / the crater whale, rare), 761 wishing on meteor eels (an inspiration if one is to be had), 762 usher crabs show divers to tip-up seats (a nap, rest) and a dome jelly over the sushi bar, 763 the celestial globe of the sky that never was (given at six constellations seen; shows those seen; stars at the bar by how many), 764 the crater whale is the moon (a mood, and blackout sharks do not hunt while it is there), 765 a piece of the moon from the crater whale (a glowing, beautiful stone for home), 766 the seven o'clock show (a constellation's story told from the dome; it counts as seen), 767 a projector lens from the projector octopus (stars on the ceiling for whoever sleeps in that room), 768 orrery fish go round a still diver (the sun of a small system: a mood and recreation); finished in 769 with the twenty-fifth constellation (all 24 seen: the projectors draw a new one in the shape of the colonist who looked up most, and name it after them; it shows on the globe) (the finale might be all 24 constellations seen, and one named after a colonist). The drowned ballroom (`PitBallroom.cs`) was started in 770: ballroom parquet, chandeliers (a diver under one has a dance, with another diver under a chandelier if there is one, else a waltz crab, sequin fish, tango squid or masquerade cuttle, else alone; one of 16 dances, kept on the colony's dance card, PitLog.danceCard), seven creatures (waltz crab, chandelier jelly, sequin fish / tango squid, masquerade cuttle, cutting-in shark (hunter) / the wallflower whale, rare), 771 the cutting-in shark cuts in on two divers dancing at night (one whirled across the floor, the other dances with the shark, which will not hunt them that dive), 772 the band (a number every hour from four seasonal sets, slow and fast by turns; no new hunts start during a slow number), 773 masquerade masks from masquerade cuttles (carried, on any layer: each hunter is fooled for an hour, once a dive), 774 midnight (a chandelier creaks, then comes down: crushes what is under it, leaves cut-glass drops, OS_PitChandelierDrops, for something at home later), 775 a chandelier at home (30 drops and 30 steel, Furniture; hung overhead, walk-under; an evening mood for its room, ErrorOnce 81224154), 776 asking the wallflower whale to dance (once a dive; +8; its dance card, OS_PitWallflowerCard: carried, a diver dancing alone is never alone; PitLog.wallflowerDances), 777 the gilt mirrors (four hung on the walls by PitBallroom at the start of a dive, OS_PitFeature_GiltMirror; a diver sees themselves dancing with a dead colonist, their love at home, or a stranger; PitStage.Mourned made public), 778 the dinner dance (a drowned chandelier by a sushi bar: +0.04 and +0.004 a dance on the card; ErrorOnce 81224155); finished in 779 with the last waltz (all sixteen dances on the card: a seventeenth nobody wrote, a mood for everyone, and the band's gramophone for home, OS_PitGramophone, recreation of an evening; PitLog.lastWaltz; ErrorOnce 81224156). The drowned launderette (`PitLaunderette.cs`) was started in 780: launderette lino, washing machines (a diver at one opens it, once a machine a dive, and finds one of 16 socks: an odd sock, kept in PitLog.socksOdd, or the other of one already kept, a pair at last, PitLog.socksPaired), seven creatures (odd-sock crab, suds jelly, lint fish / spin-cycle squid, ironing ray, tumble shark (hunter) / the dryer seal, rare), 781 do not wake the dryer seal (warm to stand near; too close and it wakes and hunts; PitMapMemory.dryerNear, since sealNear was taken), 782 pressed by an ironing ray (worn clothes mended a quarter, +2, sometimes a small burn), 783 the spin cycle (every three hours, everything near a machine is stunned; a gurgle the hour before), 784 the sock drawer (given with the first pair, OS_PitSockDrawer: lists the pairs; warm socks on a cold morning, staged by pairs; PitLog.sockDrawer; ErrorOnce 81224158), 785 a pair for you (every four days, of a morning, someone in the drawer's room gives a pair to another colonist: an opinion memory, OS_PitThought_GiftSocks, +10 for fifteen days), 786 a warm towel from under the sleeping dryer seal (three looks warm beside it; three in ten it stirs and wakes; OS_PitWarmTowel, used: no hypothermia, +4; ErrorOnce 81224159), 787 a service wash (five silver at an opened machine: worn clothes whole and untainted, +3), 788 one short of a pair (an odd-sock crab's body pairs one of the colony's odd socks at once, PitKeepsakes) and a suds jelly by a sushi bar's sink (+0.05; ErrorOnce 81224160).; finished in 789 with every sock paired (all sixteen paired at least once, PitLog.allPaired: every machine stops, a letter, +6 for everyone, and the launderette's last basket, OS_PitLaundryBasket: every morning at seven everything every colonist on its map wears is mended a tenth and untainted; ErrorOnce 81224161). The drowned school (`PitSchool.cs`) was started in 790: classroom floorboards, blackboards (one of 16 questions a dive; a diver at a board has a go, right by Intellectual: a gold star, PitLog.goldStars, lessonsLearned, +3 and learning; wrong: -1, and a little learning), seven creatures (chalk crab, pencil fish, hopscotch snail / truant squid, prefect cuttle, headmaster shark (hunter) / the lollipop whale, rare), 791 detention (a school bell hung by a wall at the start of a dive; rung once a dive, every hunter stops and none hunts for an hour), 792 the register (at nine, once a dive, every diver answers "present"; up to three of the colony's dead are called and pencil fish answer for them; OS_PitThought_Register +1/+3), 793 the crossing (while the lollipop whale lives, no hunter starts after a diver within 6 cells of it, PitSchool.SeenAcross in PitHunt; first time each diver: OS_PitThought_SeenAcross +2, mem.crossed), 794 the school report (the colony's third gold star gives OS_PitSchoolReport, Building_PitSchoolReport: inspect shows stars, lessons and a teacher's remark; at eight each morning its room reads it, OS_PitThought_SchoolReport +1/+2/+4; PitLog.schoolReport; ErrorOnce 81224163), 795 the new pupil (when detention ends one hunter stays a pupil for the dive, mem.pupils, never hunting, PitSchool.Pupil in PitHunt; a pupil within 4 cells of a diver at a blackboard whispers the answer, +20%), 796 parents' evening (at eight at night the headmaster shark sits at a desk for two hours, hunting no one, PitSchool.Interviewing; a diver who sits across from it hears the report read back, OS_PitThought_ParentsEvening -1 or +3), 797 sports day (at eleven the divers race by MoveSpeed and luck, a lone diver races the hopscotch snail and loses 15%; the winner gets OS_PitRosette, PitLog.rosettes shown on the school report, +4; the rest +1), 798 the school play (at six every diver is handed one of 16 parts, an hour when nothing hunts, PitSchool.Play hush in PitHunt; the truant squid plays the King of the Deep; applause by best Artistic, OS_PitThought_SchoolPlay +1/+3/+6, 400 Artistic xp). finished in 799 with the last day of term (all sixteen lessons learned: the school lets out for good, nothing hunts on its layer again, PitSchool.Holiday; the leavers' book OS_PitLeaversBook, Building_PitLeaversBook, home time at four: +2 and 200 Intellectual; ErrorOnce 81224164). The drowned greenhouse (`PitGreenhouse.cs`) was started in 800: terracotta greenhouse tiles, potting benches (OS_PitFeature_PottingBench, new art; a diver at one takes a seed packet once a dive, one of 16 Seeds, one the colony lacks if any: PitLog.seedPackets, +2, 400 Plants xp), seven creatures (potting crab, greenfly jelly, ladybird snail / hawkmoth squid, nightshade cuttle, thorn shark (hunter) / the orchid whale, rare), ErrorOnce 81224165; 801 the gardener's shed (OS_PitFeature_GardenShed, new art, placed by a wall at dive start; knock once a dive for one of 16 pieces of advice, PitLog.shedAdvice, +2, 300 Plants xp; at night nothing hunts within 3 cells of its lit window, PitGreenhouse.ByTheShed in PitHunt); 802 the seed tray (the first seed packet brings OS_PitSeedTray, Building_PitSeedTray home; every 3 days at seven the next packet comes up: one of 16 Sprouts, 8 berries, +2 for its room; PitLog.seedTray, seedsSprouted; ErrorOnce 81224166); 803 in the pink (while the orchid whale lives on the layer hunters see half as far, PitGreenhouse.Pink in PitHunt beside the fog; first time a dive, +3 for every diver, mem.pinkSeen); 804 the sunflowers (six OS_PitFeature_Sunflower, new art, stood up at dive start; when anything starts hunting they all turn to face it, a warning naming it, once per hunter, mem.sunflowerTurned; divers near one -1); 805 sunflower seeds (a diver at a sunflower picks its head once a dive: 10 OS_PitSunflowerSeeds, a joy snack; but while anything is hunting, a diver who has heard the shed's advice 14 leaves it, one who has not cuts it anyway, -3, and the hunter turns on them; ErrorOnce 81224167); 806 a garnish from the seed tray (a sushi bar with the seed tray in stock radius: +0.04, +0.004 a sprouted packet, at most +0.1, the review names one of 16 Garnishes; PitGreenhouse.Garnish, ErrorOnce 81224168); 807 the potting crab's packet (butchered, half the time a seed packet the colony lacks, PitGreenhouse.CrabPacket from PitKeepsakes; the first may bring the seed tray); 808 ladybirds and greenfly (a ladybird snail within 1.5 cells climbs on a diver once a dive, +2, and their bench packet is two; where greenfly jellies outnumber ladybird snails a packet is eaten through half the time; mem.ladybirdLucky); finished in 809 with the gardener (every piece of advice heard, the next knock opens the shed all the way: the gardener comes out, +6/+3, the watering can OS_PitWateringCan, Building_PitWateringCan, at six every plant within 6 cells grows 5%; from then on nothing hunts on the greenhouse layer, PitGreenhouse.InBloom; PitLog.gardenerMet; ErrorOnce 81224169). The drowned cinema (`PitCinema.cs`) was started in 810: cinema carpet, rows of velvet seats (OS_PitFeature_CinemaSeats, new art; a diver who sits watches the film nobody made, one of 16 a dive, one the colony has not seen if any: PitLog.filmsSeen, +3, recreation), seven creatures (popcorn crab, ices jelly, reel snail / newsreel squid, usherette cuttle, late show shark (hunter) / the silver screen whale, rare), ErrorOnce 81224170; 811 the usherette's torch (an usherette cuttle within 3 cells shows a diver to a seat once a dive, +2; while at a row of seats nothing hunts them, PitCinema.Seated in PitHunt; mem.shownToSeat); 812 the interval (at three, once a dive, the lights come up: every hunt stops and none starts for half an hour, PitCinema.Interval hush in PitHunt; with ices jellies about every diver gets OS_PitIcesTub, a snack, new art; +2; mem.interval, intervalUntil); 813 the projection room (a diver within 1.5 cells of a reel snail, once a dive, changes the reel: a new film, one the colony has not seen if any, and every diver may watch again; +2, 300 Crafting xp; mem.reelChanged); 814 the late show (at eleven at night, once a dive, a new film for three hours and everyone may watch again; while it runs a late show shark never starts after a diver at a row of seats, PitCinema.InTheirSeat in PitHunt; divers seated when it starts +3; mem.lateShow, lateShowUntil); 815 larger than life (a diver within 6 cells and in sight of the silver screen whale, once a dive each, watches three films on its flank, unseen ones first, all counted as seen; joy and +4; mem.whaleWatched); 816 popcorn (a diver at a row of seats with a popcorn crab within 2 cells, once a dive each: three OS_PitPopcorn, a snack, new art, +1; or three times in ten the crab, a scratch, -2; mem.popcorn; ErrorOnce 81224171); 817 the newsreel (at night, once a dive, a newsreel squid within 5 cells of a diver plays three headlines about the colony: its days, numbers, best hand, oldest, wealth, creatures and films seen, its dead; +3 for every diver; mem.newsreel); 818 a reel to take home (the diver who changes the reel keeps the old one, OS_PitFilmReel, new art; a butchered reel snail gives one half the time, PitCinema.SnailReel in PitKeepsakes; PitLog.reelsTaken); finished in 819 with the end (all sixteen films seen: the seventeenth, about the colony, its cast list the colonists, plays to an empty house, a letter, +6/+3 for everyone; the projector for home, OS_PitHomeProjector, Building_PitHomeProjector, new art: of an evening a film in its room, recreation, more for every reel of film on the map; nothing hunts in the cinema again, PitCinema.TheEnd in PitHunt; PitLog.theEnd; ErrorOnce 81224172). The drowned toyshop (`PitToyshop.cs`) was started in 820: toyshop boards, toy shelves (OS_PitFeature_ToyShelf, new art; a diver at one winds a tin toy once a dive, one of 16 Toys, one the colony has not wound if any: PitLog.toysWound, +3, recreation; mem.shelfNear, toyWound), seven creatures (tin soldier crab, marble jelly, spinning top snail / jack-in-the-box squid, puppet cuttle, nutcracker shark (hunter) / the teddy seal, rare), ErrorOnce 81224173; 821 the rocking horse (OS_PitFeature_RockingHorse, new art, stood by a wall at dive start; a diver at it rides it once a dive, one of 12 Rides, and comes back a day older or younger; +4 and recreation; mem.horsePlaced, horseNear, horseRidden); 822 the dolls' house (OS_PitFeature_DollsHouse, new art, stood by a wall at dive start; a diver at it looks in once a dive and sees up to three colonists at home, tiny, in the room they are in, doing what they are doing, and something small that waves; +2, or -1 if nobody is home; mem.dollsPlaced, dollsNear, dollsLooked); 823 picked (the first diver within 2 cells of the teddy seal, once a dive, picks it; it leaves a teddy, OS_PitTeddy, Building_PitTeddy, new art, +5; at home everyone asleep in its room at night sleeps soundly, +3; mem.teddyPicked; ErrorOnce 81224174); 824 jack-in-the-box (at night each jack-in-the-box squid springs once a dive at a diver within 2 cells: frozen 90 ticks, -2; every hunter within 12 cells looks round and half of them come; mem.jackSprung); 825 a nut for the nutcracker (a diver carrying sunflower seeds or any raw fruit, vegetable or seed food within 3 cells of a nutcracker shark gives it one: it stops and cracks it, and for an hour starts after nobody, PitToyshop.Cracking in PitHunt; +2 the first time a dive; mem.nutcracking, nutFed); 826 an escort (by day a diver within 2 cells of a tin soldier crab is saluted once a dive and escorted for an hour: no hunter starts after them, PitToyshop.Escorted in PitHunt; +2; mem.escorted, escortGiven); 827 the penny arcade (OS_PitFeature_FortuneTeller, new art, a brass octopus in a glass case, stood by a wall at dive start; a diver with silver at it pays one coin, once a dive, for one of 16 Fortunes about a colonist at home or themselves, +2 or, for the six ominous ones, -1; the clockwork mouse toy now brings back one silver; mem.fortunePlaced, fortuneNear, fortuneTold; its thought is OS_PitThought_ArcadeFortune, since OS_PitThought_Fortune is the post office's); 828 marbles (by day a diver within 1.5 cells of a marble jelly, once a dive: half the time slips, stunned 120 ticks, -1; else a lucky marble, OS_PitLuckyMarble, new art, +2; a diver carrying one is not startled by a jack-in-the-box squid, PitToyshop.Lucky; mem.marbled). Finished in 829 with closing time (all sixteen toys wound: the toymaker, an old hermit crab wearing a dolls' house, comes down the stairs, every toy winds down, a letter, +6/+3 for everyone; the toyshop's music box, OS_PitToyshopMusicBox, Building_PitToyshopMusicBox, new art, of an evening recreation in its room; nothing hunts in the toyshop again, PitToyshop.Closed in PitHunt; PitLog.toyshopClosed; ErrorOnce 81224175. Names checked: the drowned clockworks already own OS_PitMusicBox, Building_PitMusicBox, PitMusicBox.png and the art function musicbox, so the toyshop's are all prefixed Toyshop). The drowned bakery (`PitBakery.cs`) was started in 830: bakery flagstones, bread ovens (OS_PitFeature_BakersOven, new art; a diver at one opens it once a dive and takes out a loaf, one of 16 Loaves, one the colony has not tasted if any: PitLog.loavesTasted, OS_PitDrownedLoaf, a simple meal, new art, +3; mem.ovenNear, ovenOpened), seven creatures (crusty crab, dough jelly, bun snail / yeast squid, flour cuttle, rolling pin shark (hunter) / the wedding cake whale, rare), ErrorOnce 81224176; 831 a baker's dozen (every thirteenth oven the colony opens, PitLog.ovensOpened, a tray of 13 bread rolls comes out behind the loaf, OS_PitBakersRoll, new art, and +4 for every diver on the layer); 832 bread at the bar (a sushi bar with a drowned loaf or bread roll in stock radius: +0.04, +0.003 a loaf tasted, at most +0.1, the review names the loaf; PitBakery.Bread, ErrorOnce 81224177; the loaf and roll are not pit fish, since CesspitFish.IsPitFish keys on the Fish_Pit_ prefix); 833 cutting the cake (once a dive, two divers both within 3 cells of the wedding cake whale cut it together: a slice each, OS_PitWeddingCakeSlice, new art; each thinks the better of the other, OS_PitThought_CakeWithMe, +12 opinion for 20 days; OS_PitThought_CutTheCake +4, or +8 for a couple, and a couple among the divers is chosen first; mem.cakeCut); 834 flour footprints (at night a flour cuttle within 2 cells floures a diver once a dive, for an hour and a half, -1; a rolling pin shark sees a floured diver from twice as far, PitBakery.Floured in PitHunt's sight check; mem.floured, flourDusted); 835 the yeast squid's breath (at night a yeast squid within 2 cells of a diver carrying drowned loaves or bread rolls, once a dive, makes every stack of them double, at most 13 more each; +2; a diver with no bread is only sniffed at; mem.yeastBreathed); 836 sticky buns (by day a bun snail within 1.5 cells of a diver, once a dive, gives them two OS_PitStickyBun, a sweet, new art, +2; the glaze takes the flour off a floured diver and ends their white footprints; mem.bunPicked); 837 rising dough (by day, when a hunting creature comes within 4 cells of a diver within 2 cells of a dough jelly, the jelly rises under them: the hunters close by give up the hunt, and for an hour none starts after that diver, PitBakery.Lifted in PitHunt; each jelly once a dive; +3; mem.doughRisen, doughLifted); 838 crumbs (by day a diver carrying bread within 2 cells of a crusty crab, once a dive, crumbles one bun, roll or loaf for them, and the crabs lead them to a hidden oven: OpenOven again, an untasted loaf if any, counted for the baker's dozen; +2; mem.crumbsGiven). Finished in 839 with the last loaf (all sixteen loaves tasted: the baker, a great grey octopus in a white apron, comes up from the cellar and shuts every oven, a letter, +6/+3 for everyone, OS_PitThought_TheBaker; the baker's sourdough starter, OS_PitSourdoughCrock, Building_PitSourdoughCrock, new art: every morning at six a fresh drowned loaf beside it unless three are there, which the sushi bar's bread bonus can use; nothing hunts in the bakery again, PitBakery.Shut in PitHunt; PitLog.bakeryShut; ErrorOnce 81224178). The drowned photographer's studio (`PitStudio.cs`) was started in 840: studio boards (OS_PitStudioBoards), portrait cameras (OS_PitFeature_PortraitCamera, new art; a diver at one sits for a portrait once a dive, and a photograph comes out already developed: of the diver, as they never were, one of 16 Portraits, one the colony has not been given if any: PitLog.portraitsTaken, OS_PitPhotograph, new art, +3; mem.cameraNear, satForPortrait), seven creatures (tripod crab, flashbulb jelly, sepia snail / negative squid, darkroom cuttle, shutter shark (hunter) / the sepia whale, rare), ErrorOnce 81224179; 841 the flash (by day each flashbulb jelly goes off once a dive when a diver comes within 3 cells: the diver stunned 60 ticks, every wild creature within 8 cells stunned 300 and any hunting gives up; OS_PitThought_Flashbulb -1, or +2 if a hunter was dazzled; mem.flashGone); 842 the darkroom (at night a darkroom cuttle within 2 cells of a diver carrying a photograph, once a dive, fixes it: the photograph becomes a framed portrait, OS_PitFramedPortrait, minified, Beauty 18, new art; PitLog.portraitsFramed; +2; mem.photoFixed); 843 an old photograph (a diver within 6 cells and in sight of the sepia whale, once a dive, is for a moment inside an old photograph: with a colonist who died, PitStage.Mourned, +4, or else as a child by their childhood backstory, +3; OS_PitThought_OldPhotograph; mem.sepiaSeen); 844 the group photograph (by day, once a dive, when every diver on the layer, at least two, is within 5 cells of the same tripod crab: a long exposure, each stunned 120 ticks; each gets a photograph, +3, and an opinion memory of every other, OS_PitThought_InThePhotoWithMe +5 for 10 days; PitLog.groupPhotos; mem.groupTaken); 845 in the flash (a flash does not blind the shutter shark: a jelly's flash skips it, and after any flash, a jelly's or a portrait sat for at night, every shutter shark sees twice as far for 1500 ticks, PitStudio.InTheFlash in PitHunt's sight check; mem.shutterUntil; note that day and night life only meet in the changeover hours, which is why a night portrait counts); 846 vintage (by day a sepia snail within 1.5 cells of a diver, once a dive, fades the lowest-quality thing they wear: quality +1, 15% of its hit points gone; +1; mem.sepiaFaded); 847 in negative (at night a negative squid within 2 cells of a diver, once a dive, turns them into a negative for an hour: no hunter but a shutter shark starts after them, PitStudio.InNegative in PitHunt; -1; mem.negativeTurned, inverted); 848 a face on the wall (framed portraits within a sushi bar's stock radius: +0.03, +0.02 for each frame after the first, at most +0.1, the review names a portrait; PitStudio.Faces, ErrorOnce 81224180). Finished in 849 with the photographer (all sixteen portraits given: an old anglerfish with a flashbulb lure and a lens for an eye comes out from under the cloth and takes one last photograph of the whole colony, the living and the dead; a letter, +6/+3, OS_PitThought_ThePhotographer; its camera for home, OS_PitStudioCamera, Building_PitStudioCamera, new art: every three days at six in the evening it goes off by itself, everyone awake in its room +2, OS_PitThought_SatForTheCamera, and a photograph beside it unless three are there; nothing hunts in the studio again, PitStudio.PackedUp in PitHunt; PitLog.studioPacked; ErrorOnce 81224181). The drowned grand hotel (`PitHotel.cs`) was started in 850: lobby carpet (OS_PitHotelCarpet), front desks (OS_PitFeature_FrontDesk, new art: a brass bell and a board of room keys; a diver at one rings for service once a dive and is left a key, one of 16 Rooms, one the colony does not hold if any, PitLog.roomKeys, OS_PitRoomKey, new art; through the keyhole on the fob they see into a room that is not on the layer; +2; mem.deskNear, bellRungFor), seven creatures (bellhop crab, room-service jelly, doorman snail / sleepwalker squid, chambermaid cuttle, do-not-disturb shark (hunter) / the honeymoon whale, rare), ErrorOnce 81224182; 851 room service (by day a room-service jelly within 2 cells of a diver carrying a room key, once a dive, lifts its dome: a fine meal, or a lavish one for a diver carrying three keys or more, with a card naming a room; +2; mem.roomServed); 852 turndown (at night a chambermaid cuttle within 2 cells, once a dive, gives a pillow chocolate, OS_PitPillowChocolate, new art, +2, and a do-not-disturb sign: for an hour the do-not-disturb shark does not start after them, PitHotel.NotDisturbed in PitHunt; mem.turnedDown, dndHung); 853 sleepwalkers (at night a sleepwalker squid within 2 cells of an undrafted diver, once a dive, leads them eyes shut 12-25 cells away; on arriving or being woken they wake rested, +0.3 rest, having stood a moment in a room that is there, with its key: a second way to the keys; +2; mem.sleepwalked, sleepwalkTo; ErrorOnce 81224183); 854 ringing twice (a diver who has rung, gone away from the desks and come back rings again, once a dive: a complaint; by day the nearest bellhop crab within 30 brings 12 berries and an apology, +2 OS_PitThought_Complimentary; by night the nearest do-not-disturb shark within 40 hunts, unless the diver wears a do-not-disturb sign; mem.deskLeft, rangTwice; ErrorOnce 81224184); 855 the doorman (by day a doorman snail within 2 cells of a diver who has a hunter within 10 holds the revolving door, once a dive each snail: every hunter within 10 of the snail is stunned 240 ticks, its hunt ended, and for an hour it starts after nobody, PitHotel.Spun in PitHunt; +3 OS_PitThought_HeldTheDoor; mem.doorHeld, doorSpun; ErrorOnce 81224185); 856 the honeymoon whale (a diver within 5 of it, once a dive, a holiday mood, OS_PitThought_Honeymoon stage 0 +2; two lovers there together, once a dive: stage 1 +6 each, OS_PitThought_HoneymoonWithMe +10 opinion, a do-not-disturb sign for 2 hours, and the key to Room 40, the honeymoon suite; mem.honeymooned, holidayMood); 857 the guest book (ringing for service signs the diver in, PitLog.guestBook "name|room", ever; the line above is the last guest, or, 40%, a colonist who died, PitStage.Mourned, checked in and never checked out: OS_PitThought_GuestBook stage 1 +3, else stage 0 +1); 858 lost luggage (by day a bellhop crab within 2 cells, once a dive, puts down a suitcase: one piece of clothing, quality Good, from Luggage; the tag a stranger's, Guests, stage 0 +1, or, 40%, a colonist who died, stage 1 +3; mem.luggageGiven). 859 check-out, the hotel finished (all 16 room keys held: the night manager, a silver grouper, presents the bill, paid in keys, every room key divers carry is taken; every hunt ends; OS_PitThought_CheckedOut +6 there, +3 elsewhere; a letter; the bell from the desk, OS_PitServiceBell, Building_PitServiceBell, new art: every evening at 19 it rings and a fine meal is served beside it, a lavish one every 7th, unless 2 are there, and everyone awake in its room has OS_PitThought_DinnerIsServed +2; keys osServiceBellDay, osServiceBellMeals; PitHotel.CheckedOut hushes PitHunt; PitLog.hotelCheckedOut; ErrorOnce 81224186). The drowned roller rink (`PitRink.cs`, round 860, key "Rink", floor OS_PitRinkMaple, feature OS_PitFeature_SkateHire with art, rare Fish_Pit_MirrorballWhale; day: roller crab, disco-ball jelly, organist snail; night: couples-skate squid, skate-key cuttle, speed-skate shark, hunter 3/7; PitHunt tick hook ErrorOnce 81224187): 860 skate hire (a diver who waits at a skate-hire counter 2 looks, once a dive, is handed a pair of skates: one of 16 Pairs, a fresh one if any, PitLog.skatesHired, OS_PitRinkSkates, new art, +2 OS_PitThought_LacedUp; mem.counterNear, skatesFor); 861 the couples' skate (at night two divers both carrying skates within 3 cells of a couples-skate squid, once a dive, lovers preferred: OS_PitThought_CouplesSkate stage 0 +3, stage 1 +6 for lovers, OS_PitThought_SkatedWithMe +8 opinion; PitRink.Skates(p) counts skates carried; mem.couplesSkated); 862 outskated (the first time a dive the speed-skate shark would start after a diver carrying skates it does not: they race a lap and the diver wins; for an hour it leaves them alone, PitRink.Outskated in PitHunt; +3 OS_PitThought_Outskated; mem.outskated, lapUntil); 863 the skate key (at night a skate-key cuttle within 2 cells, once a dive, mends the diver's most worn apparel or weapon in hand, below 95%, to whole; +1 OS_PitThought_Tightened; mem.keyTightened); 864 their song (by day an organist snail within 4 cells, once a dive, plays the diver's song, one of Tunes named for their childhood backstory; recreation +0.3; +3 OS_PitThought_TheirSong; PitLog.songsPlayed "name|tune", ever, for the finale; mem.songPlayed); 865 the hokey-cokey (by day 2+ divers within 5 cells of a disco-ball jelly, once a dive: every diver within 10 has +3 OS_PitThought_HokeyCokey and for an hour every hunter on the layer sees half as far, PitRink.Dazzled in PitHunt's sight; mem.hokeyDone, hokeyUntil); 866 the race (by day a roller crab within 2 cells of a diver carrying skates, once a dive, races them a lap; the diver wins with chance moving x 0.6, at most 0.85: an enamel speed-skating badge, OS_PitSpeedBadge, new art, PitLog.racesWon, OS_PitThought_RollerRace stage 1 +3; else stage 0 +1; mem.raced); 867 the wrong way round (each tick the rink notes each diver's cell and which way round the map's centre they moved, 2+ cells; the speed-skate shark does not start after a diver going clockwise, PitRink.WrongWayRound in PitHunt; the first save a dive +2 OS_PitThought_WrongWay; mem.rinkLast, rinkWay, wrongWay); 868 the mirrorball whale (a diver within 8 of it, once a dive: every diver within 8 has recreation filled and +4 OS_PitThought_LastDance, every fish in a mental state within 12 recovers; mem.mirrorballDanced; ErrorOnce 81224188). 869 the last skate, the rink finished (all 16 pairs hired: the organ plays every song in PitLog.songsPlayed, every hunt ends, OS_PitThought_LastSkate +6 there, +3 elsewhere, a letter, the rink's little mirrorball, OS_PitMirrorball, Building_PitMirrorball, new art: every evening at 20 everyone awake in its room gains recreation 0.25 and +2 OS_PitThought_UnderTheMirrorball; keys osMirrorballDay, osMirrorballNights; PitRink.Closed hushes PitHunt; PitLog.rinkClosed; ErrorOnce 81224189). The drowned ice-cream parlour (`PitParlour.cs`, round 870, key "Parlour", floor OS_PitParlourTiles, feature OS_PitFeature_IceCreamCounter with art, rare Fish_Pit_NeapolitanWhale; day: sundae crab, wafer jelly, sprinkle snail; night: brain-freeze squid, scoop cuttle, knickerbocker shark, hunter 3/7; PitHunt tick hook ErrorOnce 81224190): 870 a scoop (a diver who waits at an ice-cream counter 2 looks, once a dive, is handed a cone: one of 16 Flavours, a fresh one if any, PitLog.flavoursTasted, OS_PitIceCream, a sweet, new art, +3 OS_PitThought_NewFlavour; mem.tubNear, scoopFor); 871 brain freeze (at night a brain-freeze squid within 3 cells, once a dive, stuns the diver 90 ticks and every hunter within 6 of them 400; OS_PitThought_BrainFreeze stage 0 -1, stage 1 +2 if a hunter was caught; mem.frozen; ErrorOnce 81224191); 872 hundreds and thousands (by day a diver within 1.5 of a sprinkle snail, once a dive, is speckled for half a day, 30000 ticks: the knickerbocker shark sees them half as far, PitParlour.Sprinkled in PitHunt's seen; +1 OS_PitThought_Sprinkled; mem.sprinkledBy, sprinkledUntil); 873 the sundae (by day 3 or more divers within 4 cells of a sundae crab at once, once a dive, are brought a sundae: 2 cones each, +4 OS_PitThought_Sundae, +6 opinion OS_PitThought_SundaeWithMe of each other; mem.sundaeShared); 874 smoothed over (at night a hurt diver within 2 cells of a scoop cuttle, once a dive, has every open wound healed by 6, +2 OS_PitThought_SmoothedOver; mem.smoothed); 875 a cone for the shark (when the knickerbocker shark would turn on a diver carrying an OS_PitIceCream it eats one cone instead and leaves them be for 15000 ticks; PitParlour.ConedOff per pair in PitHunt after WrongWayRound; mem.sharkFedUntil); 876 the wafer's choice (by day a diver who has had their counter scoop and comes within 2 of a wafer jelly, once a dive, gets a second scoop, a fresh flavour if any, Scoop(p, at, map, byWafer); mem.wafered); 877 three ways (a diver within 6 of the neapolitan whale, once a dive: every hunter is dealt a stripe in turn, strawberry RecoverFromState, vanilla stunned 1500, chocolate nothing; divers near get 3 cones, +3 OS_PitThought_Neapolitan; mem.neapolitanDone; ErrorOnce 81224192); 878 the float (a diver who has had both the counter scoop and the wafer scoop and waits at the counter 2 looks again, once a dive, floats for 2500 ticks: PitParlour.Floating per diver in PitHunt after ConedOff; +2 OS_PitThought_Float; mem.floatNear, floated, floatUntil). 879 the last flavour, the parlour finished (when PitLog.flavoursTasted holds all 16, the next diver on the layer: every diver there a cone, every hunt ends, OS_PitThought_LastFlavour stage 1 +6 there and stage 0 +3 elsewhere, a letter, and OS_PitSodaFountain for home, Building_PitSodaFountain with new art: at hour 15 a float for everyone awake in its room, joy 0.2 Gluttonous and +2 OS_PitThought_FromTheFountain, keys osSodaFountainDay and osSodaFountainAfternoons; PitLog.parlourClosed, PitParlour.Closed hush in PitHunt before PitRink.Closed; ErrorOnce 81224193). The drowned barber's shop (`PitBarber.cs`, round 880, key "Barber", floor OS_PitBarberLino, feature OS_PitFeature_BarberChair with art, rare Fish_Pit_HotTowelWhale; day: lather crab, pole jelly, moustache-wax snail; night: strop squid, quiff cuttle, cut-throat shark, hunter 3/7; PitHunt tick hook ErrorOnce 81224194): 880 a haircut (a diver who sits by a barber's chair 2 looks, once a dive, has their hair cut: one of 16 Styles, a fresh one if any, PitLog.stylesCut; their HairDef really changes, at random among styles that suit their gender, never Bald; a barber's lollipop OS_PitLollipop, a sweet, new art; +3 OS_PitThought_FreshCut; mem.chairNear, cutFor); 881 in the mirror (a hunting cut-throat shark within 9 of a diver, once a dive per diver: its hunt ends, stunned 240, +1 OS_PitThought_SawItComing; mem.mirrorWarned; ErrorOnce 81224195); 882 the strop (at night a diver with a melee weapon within 2 of a strop squid, once a dive: CompQuality one better, or full HP if legendary or no quality; mem.stropped; ErrorOnce 81224196); 883 a close shave (by day a diver within 1.5 of a lather crab, once a dive, is lathered until the first hunter turns on them: it slides off, stunned 180, the lather gone; PitBarber.Slippery per pair in PitHunt after Floating; +2 OS_PitThought_CloseShave; mem.latherFor, lathered); 884 the hot towel (a diver within 6 of the hot-towel whale, once a dive: divers within 6 get +0.4 rest and +3 OS_PitThought_HotTowel, every hunter's hunt ends and it is stunned 900; mem.towelled; ErrorOnce 81224197); 885 the quiff (at night a diver who has had their haircut this dive and comes within 2 of a quiff cuttle, once a dive: "The Quiff", Styles[12], counts in PitLog.stylesCut, hair restyled again, +2 OS_PitThought_LookingSharp; mem.quiffed); 886 waxed to points (by day a diver within 1.5 of a moustache-wax snail, once a dive: +2 OS_PitThought_Waxed; every awake colonist within 12 gets +0.1 joy and +5 opinion OS_PitThought_FineMoustache of them; moustache if p.style.beardDef is not NoBeard, else eyebrows; mem.waxed); 887 up the pole (a pole jelly with a hunter within 3 and a diver within 12, once a dive per jelly: the hunt ends, stunned 2500; mem.poleUsed; ErrorOnce 81224198); 888 next! (a diver who has had their haircut, gets up, and sits by a chair 2 looks again, once a dive, is spun round for a second cut, a fresh style if any, Haircut(p, c, map, again); turnNear set to -1 at the first cut until they leave the chair; mem.turnNear, turned); 889 the last customer, the shop finished (when PitLog.stylesCut holds all 16, the next diver on the layer: every hunt ends, OS_PitThought_LastCustomer stage 1 +6 there and stage 0 +3 elsewhere, a letter, and OS_PitBarberPole for home, Building_PitBarberPole with new art: at hour 8 everyone awake in its room gets 0.15 joy and +2 OS_PitThought_SmartenedUp, keys osBarberPoleDay and osBarberPoleMornings; PitLog.barberClosed, PitBarber.Closed hush in PitHunt before PitParlour.Closed; ErrorOnce 81224199). The drowned chemist's shop (`PitChemist.cs`, round 890, key "Chemist", floor OS_PitChemistBoards, feature OS_PitFeature_DispensingCounter with art, rare Fish_Pit_ApothecaryWhale; day: pill crab, carboy jelly, cough-drop snail; night: leech squid, pestle cuttle, poison shark, hunter 3/7; PitHunt tick hook ErrorOnce 81224200): 890 a remedy (a diver who waits at a dispensing counter 2 looks, once a dive, is given one of 16 Remedies, a fresh one if any, PitLog.remediesGiven; OS_PitRemedy, a tonic with Chemical joy, new art; +3 OS_PitThought_Dispensed; mem.dispenseNear, dispensedFor; note mem.bellNear is the hotel's); 891 the leech (at night a diver with toxic buildup, food poisoning or any isBad makesSickThought hediff within 2 of a leech squid, once a dive: each loses 0.3 severity, +1 OS_PitThought_Leeched; a diver with nothing to draw is not marked; mem.leeched); 892 ground down (a hunter within 3 of a pestle cuttle with a diver within 12, once a dive per cuttle: hunt ends and it never turns again this dive, PitChemist.Blunted per hunter in PitHunt after Slippery; mem.pestleUsed, ground; ErrorOnce 81224201); 893 a clear head (by day a diver within 1.5 of a cough-drop snail with a bad non-social mood memory, once a dive: the worst one is removed, +1 OS_PitThought_ClearHead; a diver with none is not marked; mem.cleared); 894 in a pool of colour (by day a diver within 2 of a carboy jelly, once a dive, is green for 30000 ticks: hunters see them half as far, PitChemist.Tinted in PitHunt's seen after Sprinkled; mem.tinted, tintedUntil); 895 the right drawer (a diver within 6 of the apothecary whale, once a dive: each diver within 6 gets a remedy, a fresh one if any, added to PitLog.remediesGiven, an OS_PitRemedy, +4 OS_PitThought_RightDrawer; mem.rightDrawer); 896 your weight and your fortune (by day a diver within 1.5 of a pill crab, once a dive, gets a card: weight in stones from StatDefOf.Mass and one of 8 Fortunes, which comes true: +0.3 rest, +0.3 joy or an OS_PitRemedy; +2 OS_PitThought_WeightAndFortune, as OS_PitThought_Fortune was taken; mem.weighed); 897 the night bell (at night a diver with rest below 0.35 within 1.5 of a dispensing counter, once a dive: +0.5 rest, +2 OS_PitThought_SleepingDraught; mem.draught). Run the checks with $S/checks.sh (it exits non-zero on a bad XML, a duplicate defName or a duplicate save key) and commit only after it prints CHECKS-OK; 898 the carboys at dusk (once a dive at hour 18 every diver on the layer gets a random colour: red +0.3 joy, green +0.3 rest, blue nothing more; OS_PitThought_CarboyLight stage 0/1/2, +2/+2/+3; mem.carboyDusk). 899 the finale: when all 16 remedies are given (PitLog.remediesGiven) the last prescription is collected (PitChemist.LastPrescription: hunts end, OS_PitThought_LastPrescription +6 there/+3 elsewhere, a letter, PitLog.chemistClosed, PitChemist.Closed hush in PitHunt before PitBarber.Closed) and a diver is given OS_PitCarboy (Building_PitCarboy: every evening at hour 18 everyone awake in its room gets a random colour as at dusk; keys osCarboyDay, osCarboyEvenings; art carboy()). The chemist's shop is finished. 900 began the drowned tailor's shop (`PitTailor.cs`, key "Tailor", feature OS_PitFeature_CuttingTable, floor OS_PitTailorBoards, rare Fish_Pit_BoltWhale; by day PinCrab, TapeJelly, ThimbleSnail; by night ShearsSquid, ChalkCuttle, NeedleShark 3/7; PitHunt tick hook ErrorOnce 81224203): 900 a fitting (wait FittingLooks at a cutting table, once a dive (mem.fittingNear, fittedFor): one of 16 Suits "suit|for whom", fresh first (PitLog.suitsMeasured), is let out for the diver; their worst-worn apparel is mended to full and made one quality better below Masterwork; OS_PitThought_Fitted +3); 901 a chalk line (at night a chalk cuttle within ChalkReach draws a circle ChalkRadius round a diver, once a dive each cuttle (mem.chalkUsed, chalkAt, chalkUntil): hunters within ChalkStop recover, and PitTailor.Chalked skips the pair in PitHunt while the diver stays inside; OS_PitThought_ChalkLine +2; 81224204); 902 pinned by its shadow (a hunter within PinReach of pin crabs while a diver is within PinWatch is stunned PinStun per crab, up to PinMost; once a dive per hunter (mem.pinnedDown); the hunt goes on; 81224205); 903 measured (by day a tape-measure jelly within TapeReach measures a diver once a dive (mem.tapeMeasured), stable numbers from Rand.PushState; their fitting this dive comes at the first look and raises quality MeasuredSteps (2) up to Masterwork; OS_PitThought_Measured +1); 904 the dummies (once a dive (mem.dummiesSet) an OS_PitTailorsDummy is spawned near each cutting table, up to DummiesMost; a hunter within DummyReach of one and DummyWatch of a diver recovers and the dummy is destroyed; art TailorsDummy in FEATURES; 81224206); 905 the three-way mirror (after each fitting, OS_PitThought_ThreeWayMirror stage by MirrorStage, the average apparel quality, -1/+2/+4/+6; mem.mirrorUntil (save key osTripledUntil) for MirrorTicks, PitTailor.Tripled seen *= MirrorSight in PitHunt); 906 a seam (at night a shears squid within ShearsReach tends every TendableNow hediff of a diver at SeamQuality, once a dive (mem.stitchedUp); OS_PitThought_Stitched +2; 81224207); 907 a thimble (by day a thimble snail within ThimbleReach gives a diver a thimble once a dive (mem.thimbled); the needle shark then will not start after them, PitTailor.Thimbled per pair in PitHunt; OS_PitThought_Thimble +1). 908 the bolt whale unrolling (divers within WhaleReach of it, once a dive (mem.boltUnrolled): a length of cloth each from Lengths (hyperweave 5%, devilstrand, synthread, else cloth) and a suit measured each, fresh first; OS_PitThought_Unrolled +3). 909 the finale: when all 16 suits are measured (PitLog.suitsMeasured) the last suit is collected (PitTailor.LastSuit: hunts end, everything the diver wears mended to full and one quality better up to Legendary, OS_PitThought_LastSuit +6 there/+3 elsewhere, a letter, PitLog.tailorClosed, PitTailor.Closed hush in PitHunt before PitChemist.Closed; 81224208) and a diver is given OS_PitHomeDummy (Building_PitHomeDummy: every morning at hour 7 everyone awake in its room has their worst-worn garment mended DressMend (10%) and OS_PitThought_Dressed +2; keys osHomeDummyDay, osHomeDummyMornings; art homedummy(), drawn from the TailorsDummy feature). The tailor's shop is finished. 910 began the drowned bandstand (`PitBandstand.cs`, key "Bandstand", feature OS_PitFeature_Bandstand (3 a layer), floor OS_PitParkLawn, rare Fish_Pit_EuphoniumWhale; by day CornetCrab, SheetMusicJelly, BenchSnail; by night BatonSquid, CymbalCuttle, TubaShark 3/7; PitHunt tick hook ErrorOnce 81224209): 910 a tune (wait RequestLooks at a bandstand, once a dive each (mem.requestNear, requestedBy): one of 16 Tunes "tune|what it is", fresh first (PitLog.tunesHeard), and every colonist on the layer gets TuneJoy and OS_PitThought_ATune +3); 911 the crash (at night a cymbal cuttle with a hunter within CrashReach and a diver within CrashWatch stuns every hunter within CrashReach CrashStun, once a dive each cuttle (mem.crashUsed); 81224210); 912 in time (at night a baton squid gives every diver within BatonReach the hediff OS_PitInTime, MoveSpeed +0.8 for 5000 ticks (HediffCompProperties_Disappears), once a dive each squid (mem.batonUsed)); 913 oom-pah (a hunting tuba shark within OompahHear of a diver: a ThreatSmall message pointing at it and OS_PitInTime, once a dive each diver (mem.oompahHeard)); 914 sheet music (by day a sheet-music jelly within PageReach leaves a diver OS_PitSheetMusic (art sheetmusic()) and teaches the colony a tune, fresh first (PitLog.tunesHeard), once a dive each diver (mem.sheetGiven)); 915 closing time (once a dive at GatesHour 19 (mem.gatesLocked, gatesUntil): all hunts end and PitBandstand.GatesShut hushes PitHunt for GatesTicks; OS_PitThought_LockedIn +2; 81224211); 916 a fanfare (by day FanfareCrabs cornet crabs within FanfareReach of a diver, once a dive (mem.fanfarePlayed): a random possible inspiration via InspirationHandler.TryStartInspiration, and OS_PitThought_Fanfare +3; 81224212); 917 the euphonium whale's song (a diver within WhaleReach, once a dive (mem.euphoniumSang): all hunts end, every diver SongRest and SongJoy and OS_PitThought_Euphonium +4, a fresh tune learned per diver near; 81224213); 918 a plaque (by day a park-bench snail within PlaqueReach, once a dive each diver (mem.plaqueRead): PlaqueRest rest and a plaque naming one of the colony's dead (the best-liked if OpinionOf >= PlaqueFond) or a stranger; OS_PitThought_Plaque stages +1/+3/+5; 81224214; the boathouse was dropped: the parlour's float already lifts a diver out of reach). 919 the finale: when all 16 tunes are heard (PitLog.tunesHeard) the last tune is played (PitBandstand.LastTune: hunts end, divers' recreation filled, OS_PitThought_LastTune +6 there/+3 elsewhere, a letter, PitLog.bandstandClosed, PitBandstand.Closed hush in PitHunt before GatesShut and PitTailor.Closed; 81224215) and a diver is given OS_PitHomeBandstand (Building_PitHomeBandstand: every evening at hour 19 it plays a tune and everyone awake in its room gets EveningJoy and OS_PitThought_EveningTune +2; keys osHomeBandstandDay, osHomeBandstandEvenings; art homebandstand(), drawn from the Bandstand feature). The bandstand is finished. 920 began the drowned telephone exchange (`PitExchange.cs`, key "Exchange", feature OS_PitFeature_Switchboard, floor OS_PitExchangeLino, rare Fish_Pit_TrunkCallWhale; by day JackCrab, CordJelly, BakeliteSnail; by night DialSquid, LampCuttle, PartyLineShark 3/7; PitHunt tick hook ErrorOnce 81224216): 920 a call put through (wait CallLooks at a switchboard, once a dive each (mem.callNear, calledFor): one of 16 Calls "who rang|what they said", fresh first (PitLog.callsPut); CallJoy and OS_PitThought_PutThrough +3); 921 crossed lines (a hunter within CordReach of a cord jelly and CordWatch of a diver recovers and is sent on a Goto job to a cell at least WrongWay from the diver, once a dive each jelly (mem.crossedUsed); 81224217); 922 hold the line (at night a hunter within HoldReach of a dial squid and HoldWatch of a diver recovers and PitExchange.OnHold skips it in PitHunt for HoldTicks, once a dive each squid (mem.holdUsed, holdUntil); 81224218); 923 the lamps (at night a diver within LampReach of a lamp cuttle, once a dive each cuttle (mem.lampUsed): every hidden ambusher within LampShow is revealed (PitAmbush.Reveal) and every hunter or ambusher there named in a ThreatSmall message with LookTargets; 81224219); 924 a call home (by day a bakelite snail within SnailReach, once a dive each diver (mem.calledHome): the colonist on another map with the best OpinionOf the diver answers; OS_PitThought_CallHome stage 0 diver +3, stage 1 the one at home +3; nobody home, it rings and rings); 925 listening in (PitExchange.Listening multiplies seen in PitHunt for the party-line shark only: ListenQuiet 0.5 for a drafted diver, ListenLoud 1.5 otherwise; a ThreatSmall warning the first time one hunts in a dive (mem.listenWarned)); 926 somewhere better (PitExchange.JackCrabs: a diver within JackReach 1.5 of a jack crab with a hunter within JackDanger 12 is teleported, Notify_Teleported, to a reachable cell within JackHop 30 and at least JackClear 20 from every hunter; once a dive each crab, mem.jackUsed; 81224220); 927 the engaged tone (PutThrough sets mem.engagedUntil for EngagedTicks 2500; PitExchange.Engaged, a per-pair skip in PitHunt after OnHold, true while the diver is within EngagedStay 3 of a switchboard); 928 the trunk call (a diver within WhaleReach 6 of the trunk-call whale, once a dive (mem.trunkCalled): a call put through for every diver on the layer, Pick, CallJoy, OS_PitThought_PutThrough, engagedUntil). 929 THE LAST CALL, the exchange finished (all 16 PitLog.callsPut: hunts on the layer end, recreation filled, OS_PitThought_LastCall +3/+6, a letter, a minified OS_PitHomeTelephone (Building_PitHomeTelephone: rings at RingHour 12, the nearest awake colonist in its room picks up; a colonist who is away (best OpinionOf) rings to talk, both get OS_PitThought_HomeCall +2; else one of the old calls; keys osHomeTelephoneDay/osHomeTelephoneCalls; art hometelephone()); PitLog.exchangeClosed (osPitLogExchangeClosed); PitExchange.Closed hush in PitHunt before PitBandstand.Closed; 81224221). 930 began the drowned printing works (`PitPrinter.cs`, key "Printworks", feature OS_PitFeature_PrintingPress (3 a layer, drawSize 2), floor OS_PitPrintworksBoards, rare Fish_Pit_BroadsheetWhale; by day TypeCrab, InkJelly, GalleySnail; by night PressSquid, ProofCuttle, GuillotineShark 3/7; PitHunt tick hook ErrorOnce 81224222): 930 a headline printed (stand at a press PressLooks 3, once a dive each (mem.pressNear, pressedBy): one of 16 Headlines "HEADLINE|what it said underneath", fresh first (PitLog.headlinesPrinted); PrintJoy and OS_PitThought_Printed +3; index 15 is THE WATER IS GOING DOWN); 931 look out (PitPrinter.LookOut: a hunter within TypeWatch 14 of a diver who is within TypeReach 4 of a type crab, once a dive each crab (mem.typeUsed): PitAmbush.Reveal, a ThreatSmall message naming it, and OS_PitForewarned (MoveSpeed +0.6, 2500 ticks); 81224223); 932 blacked out (a diver within InkReach 2 of an ink jelly, once a dive each jelly (mem.inkUsed): mem.inkUntil for InkTicks 5000, PitPrinter.Inked multiplies seen by InkSight 0.4 in PitHunt; OS_PitThought_Inked -1); 933 the presses running (at night a diver within ClankCover 6 of a press squid: PitPrinter.Clanked multiplies seen by ClankSight 0.6 in PitHunt; a *clank* mote now and then); 934 a page of set type (by day a diver within GalleyReach 1.5 of a galley snail, once a dive each snail (mem.galleyUsed): Intellectual >= GalleySkill 4 reads a headline (Pick, counts in PitLog.headlinesPrinted, OS_PitThought_Printed); below it a misread from Misreads, GalleyJoy); 935 in tomorrow's paper (at night a diver within ProofReach 3 of a proof cuttle, once a dive each cuttle (mem.proofUsed), reads NAME HOME SAFE in mirror writing: OS_PitProofed, IncomingDamageFactor 0.5 for 2500 ticks; 81224224); 936 straight lines (PitPrinter.OnTheLine multiplies seen in PitHunt for the guillotine shark only: 0 off its row/column/diagonal (LineSlack 1), StraightSight 1.4 on one, then a seen <= 0 skip; a ThreatSmall warning the first time one hunts in a dive (mem.lineWarned)); 937 stop press (once a dive (mem.stopPressed) at StopHour 23 with a diver on the layer: every hunt ends and each hunter is sent (Goto) to the nearest press; a late headline (Pick, counts in PitLog.headlinesPrinted); 81224225); 938 the broadsheet (a diver within WhaleReach 6 of the broadsheet whale, once a dive (mem.broadsheetRead): a headline for every diver on the layer, Pick, PrintJoy, OS_PitThought_Printed). 939 THE LAST EDITION, the printing works finished (all 16 PitLog.headlinesPrinted: hunts on the layer end, recreation filled, OS_PitThought_LastEdition +3/+6, a letter, a minified OS_PitHomePress (Building_PitHomePress: at PrintHour 8 prints a headline about a random colonist at home from Stories; that colonist gets OS_PitThought_InThePaper +2, everyone awake in its room OS_PitThought_MorningPaper +2; keys osHomePressDay/osHomePressEditions; art homepress() reuses the PrintingPress feature); PitLog.printworksClosed (osPitLogPrintworksClosed); PitPrinter.Closed hush in PitHunt before PitExchange.Closed; 81224226). 940 began the drowned waxworks (`PitWaxworks.cs`, key "Waxworks", feature OS_PitFeature_WaxFigure (6 a layer), floor OS_PitWaxworksCarpet, rare Fish_Pit_EffigyWhale; by day WickCrab, DripJelly, SealSnail; by night MouldSquid, LikenessCuttle, CurtainShark 3/7; PitHunt tick hook ErrorOnce 81224227): 940 a figure named (stand at a figure FigureLooks 2, once a dive each (mem.figureNear, figuredBy): one of 16 Figures "name|what the card says", fresh first (PitLog.figuresNamed); NameJoy and OS_PitThought_Named +3; index 15 is The Last Figure, whose face was never finished); 941 stock still (a diver not moving within StillReach 2 of a figure for StillTicks 300 (mem.stillSince; told once a dive, mem.stillTold): PitWaxworks.Still, a per-pair skip in PitHunt after Engaged, for every hunter but the curtain shark); 942 a likeness (at night a hunter within LikeWatch 15 of a diver within LikeReach 3 of a likeness cuttle, once a dive each cuttle (mem.likenessUsed): every hunter within LikeWatch of the diver RecoverFromState and Goto a cell near the cuttle at least LikeLead 12 from the diver; OS_PitThought_MyFace -1; 81224228); 943 behind the curtain (PitWaxworks.Candlelit, a per-pair skip in PitHunt after Still: the curtain shark will not start a hunt on a diver within CandleReach 4 of a wick crab; a ThreatSmall warning the first time one hunts in a dive (mem.curtainWarned)); 944 soft wax (once a dive (mem.softDone) at SoftHour 13 with a diver on the layer: every hunter gets OS_PitWaxed (MoveSpeed x0.5, 5000 ticks); for SoftTicks 5000 (mem.softUntil) PitWaxworks.Still is off; 81224229); 945 set in plaster (at night a hunter within MouldReach 3 of a mould squid with a diver within MouldWatch 12, once a dive each squid (mem.mouldUsed): stunned CastStun 1500; 81224230); 946 the glass eyes (PitWaxworks.EyesTurn, called in PitHunt right after a hunt starts (ErrorOnce 81224231): a diver within EyesReach 6 of a wax figure gets OS_PitForewarned (the printing works' hediff) and a message); 947 the seal (by day a diver within SnailReach 1.5 of a seal snail with a wax figure within SealReach 8, once a dive each snail (mem.sealUsed): a figure named, Pick, counts in PitLog.figuresNamed, OS_PitThought_Named); 948 the effigy (a diver within WhaleReach 6 of the effigy whale, once a dive (mem.effigySeen): a figure named for every diver on the layer, Pick, NameJoy, OS_PitThought_Named). The drip jelly is still only scenery (an idea for later). 949 THE LAST FIGURE, the waxworks finished (all 16 PitLog.figuresNamed: hunts on the layer end, recreation filled, OS_PitThought_LastFigure +3/+6, a letter, a minified OS_PitHomeFigure of the first diver there (Building_PitHomeFigure.SetSubject keeps their thingIDNumber and name, Label "little wax NAME"; at WatchHour 20 everyone awake in its room gets OS_PitThought_WaxLikeness stage 0 (+2), or stage 1 (+4) if the one it is of is dead; keys osHomeFigureDay/Evenings/SubjectId/SubjectName; art homefigure() reuses the WaxFigure feature); PitLog.waxworksClosed (osPitLogWaxworksClosed); PitWaxworks.Closed hush in PitHunt before PitPrinter.Closed; 81224232). 950 began the drowned fire station (`PitFireStation.cs`, key "FireStation", feature OS_PitFeature_FireEngine (3 a layer, drawSize 2), floor OS_PitFireStationTiles, rare Fish_Pit_EngineWhale; by day HydrantCrab, HelmetJelly, BucketSnail; by night HoseSquid, EmberCuttle, AlarmShark 3/7; PitHunt tick hook ErrorOnce 81224233): 950 a rescue thanked (stand at an engine (Reach 2) EngineLooks 2, once a dive each (mem.engineNear, thankedBy): one of 16 Rescues "who|how" from the day book, fresh first (PitLog.rescuesThanked); ThankJoy and OS_PitThought_Thanked +3; index 15 is the last call-out, the night the water came). Round 951 built the brass pole (PitFireStation.DownThePole, mem.poleSlid, ErrorOnce 81224234). Round 952 built the alarm bell (PitFireStation.BellGoes, called from PitHunt when a hunt starts, mem.alarmRung, ErrorOnce 81224235). Round 953 built the hose (PitFireStation.Hoses, mem.hoseUsed, ErrorOnce 81224236). Round 954 built the ember (PitFireStation.Embers, mem.emberNear and warmedBy, OS_PitThought_Warmed, ErrorOnce 81224237). Round 955 built the ladder (PitFireStation.Ladders and UpTheLadder, a per-pair skip in PitHunt, mem.ladderUsed and ladderUntil, ErrorOnce 81224238). Round 956 built the hydrant (PitFireStation.Hydrants, mem.hydrantOpened, floodAt and floodUntil, OS_PitWading, ErrorOnce 81224239). Round 957 built the helmet jelly and the bucket snail together (PitFireStation.Helmets and Buckets, mem.helmeted and bucketPassed, OS_PitHelmeted, OS_PitThought_BucketChain, ErrorOnce 81224240). Round 958 built the engine whale (PitFireStation.EngineWhale, mem.engineWhaleSeen). Round 959 finished the fire station with the last rescue (PitFireStation.LastRescue and Closed, the hush in PitHunt before PitWaxworks.Closed, PitLog.fireStationClosed, Building_PitHomeFireBell: the roll call at 7 with OS_PitThought_FireBell, and the alarm by itself for a fire in the home area, ErrorOnce 81224241, art homefirebell()). Round 960 started **the drowned pawnshop** (`PitPawnshop.cs`, key "Pawnshop", floor OS_PitPawnshopBoards, feature OS_PitFeature_PawnCounter with art 'PawnCounter', 3 a layer; 16 Pledges "what|why", PitLog.pledgesRedeemed; mem.pawnNear and redeemedBy (a counterNear already existed); OS_PitThought_Redeemed; tick hook ErrorOnce 81224242; creatures: by day ticket crab, ledger snail, three-ball jelly; by night grille eel, tallow cuttle, broker shark (hunts, 3/7); rare pledge whale). Round 961 built the grille (PitPawnshop.Grille, mem.grilleBit, ErrorOnce 81224243). Round 962 built the broker's eye (PitPawnshop.Worth and Priced, a seen multiplier in PitHunt after PitPrinter.OnTheLine, mem.brokerValued). Round 963 built the ledger snail (PitPawnshop.LedgerSnails and Became, mem.redeemedWhat and ledgerRead, OS_PitThought_WhatBecame). Round 964 built the tallow cuttle (PitPawnshop.CandleEnds: coins nobody stooped for, mem.tallowUsed, ErrorOnce 81224244; not a reveal, since the 923 lamp cuttle already does that). Round 965 built the back room (PitPawnshop.BackRoom, after BackRoomAfter 8 pledges, mem.backRoomOpened, OS_PitThought_BackRoom, ErrorOnce 81224245). Round 966 built the three balls (PitPawnshop.ThreeBalls, mem.juggleSeen, OS_PitThought_Juggled, ErrorOnce 81224246). Round 967 built the ticket crabs (PitPawnshop.InPawn, mem.ticketUsed, ErrorOnce 81224247). Round 968 built the pledge whale (PitPawnshop.PledgeWhale, mem.pledgeWhaleSeen). Round 969 finished the pawnshop with the last pledge (PitPawnshop.LastPledge and Closed, the hush in PitHunt before PitFireStation.Closed, PitLog.pawnshopClosed, Building_PitHomeKeys: locks up at 22 with OS_PitThought_LockedUp, and every 15 days leaves 20-60 silver on the hook; ErrorOnce 81224248, art homekeys()). Round 970 started **the drowned bowling alley** (`PitLanes.cs`, key "Lanes", floor OS_PitLanesMaple, feature OS_PitFeature_BowlingLane with art 'BowlingLane', 3 a layer; 16 Games "whose|what they needed", PitLog.gamesFinished; mem.laneNear and bowledBy; OS_PitThought_LastFrame; tick hook ErrorOnce 81224249; creatures: by day tenpin crab, ball snail, shoe jelly; by night gutter eel, score cuttle, strike shark (hunts, 3/7); rare perfect-game whale; pin crab and chalk cuttle were already taken by the tailor's). Round 971 built the gutter (PitLanes.Gutters, mem.gutterUsed, ErrorOnce 81224250). Round 972 built the strike (PitLanes.Strikes, mem.pinsDown, ErrorOnce 81224251). Round 973 built the ball return (PitLanes.BallReturn, mem.returnedTo, OS_PitThought_CameBack, ErrorOnce 81224252). Round 974 built the scoreboard (PitLanes.ColonyScore and Scoreboard, mem.scoredBy, OS_PitThought_OnTheBoard in three stages). Round 975 built hired shoes (PitLanes.Shoes and Shod, a seen multiplier in PitHunt after PitPawnshop.Priced, mem.shodBy, OS_PitShod, ErrorOnce 81224253). Round 976 built the strike shark rolling past a moving diver (PitLanes.RollPastThem, mem.rolledAt, ErrorOnce 81224254). Round 977 built the perfect-game whale (PitLanes.PerfectGame, mem.perfectSeen). Round 978 built setting up (PitLanes.SetUp, mem.pinsSet). Round 979 finished the bowling alley with the last game (PitLanes.LastGame and Closed, the hush in PitHunt before PitPawnshop.Closed, PitLog.lanesClosed, OS_PitThought_LastGame in two stages, Building_PitHomeSkittles OS_PitHomeSkittles: at 19 every evening, with two or more awake in its room, a game of skittles, PlayJoy 0.15, OS_PitThought_Skittles (+2, +3 for a new house record, which it keeps and saves); ErrorOnce 81224255, art homeskittles()). Round 980 started **the drowned cottage hospital** (`PitHospital.cs`, key "Hospital", floor OS_PitHospitalLino, feature OS_PitFeature_WardBed with art 'WardBed', 3 a layer; 16 Patients "who|what they were in for", PitLog.patientsDischarged; mem.bedNear and dischargedBy; OS_PitThought_Discharged; tick hook ErrorOnce 81224256; creatures: by day bedpan crab, thermometer snail, bandage jelly; by night drip eel, starch cuttle, night-sister shark (hunts, 3/7); rare linen whale). Round 981 built screens (PitHospital.Screens and Screened, a seen multiplier in PitHunt after PitLanes.Shod: a hurt diver within ScreenReach 1.9 of a ward bed is seen x0.25; mem.screenedFor). Round 982 built the night sister looking in (PitHospital.LooksInOnThem and LooksIn, a per-pair skip in PitHunt after PitFireStation.UpTheLadder; mem.tuckedIn; OS_PitThought_TuckedIn; ErrorOnce 81224257). Skip these, they repeat what is built: tending wounds (the tailor's shears squid, 906), easing sickness (the chemist's leech squid, 891), warming hypothermia (the ember cuttle, 954). Round 983 built bound up (PitHospital.BindUp, mem.boundUp, hediff OS_PitBandaged: painFactor 0.5, totalBleedFactor 0.5, 15000 ticks; ErrorOnce 81224258). Round 984 built off duty (PitHospital.ReadTheChart, GoesOff and OffDuty, a per-pair skip in PitHunt after PitHospital.LooksIn; mem.offDutyAt and offDutyDone; ErrorOnce 81224259). Round 985 built visiting hours (PitHospital.Visiting, a hush in PitHunt before PitLanes.Closed, at VisitHour 15; VisitingHours, mem.visitBell and visitedBy, OS_PitThought_Visited, 6 berries; ErrorOnce 81224260). Round 986 built put under (PitHospital.PutUnder, mem.dripUsed, HediffDefOf.Anesthetic on the hunter; ErrorOnce 81224261; the drip eel giving back rest or blood was dropped, the ball snail does it, 973). Round 987 built the linen whale (PitHospital.LinenWhale, mem.linenSeen). Dropped as repeats: the starch cuttle's starched-and-pressed buff (the launderette's OS_PitThought_Pressed and the tailor's OS_PitThought_SmartenedUp). Round 988 built the night round (PitHospital.NightRound, mem.shownTheWay, a Goto beside the nearest ward bed; ErrorOnce 81224262). Round 989 finished the hospital with the last patient (PitHospital.LastPatient and Closed, the hush in PitHunt before PitLanes.Closed, PitLog.hospitalClosed, OS_PitThought_LastPatient in two stages, Building_PitHomeNightLamp OS_PitHomeNightLamp with a glower: at 23 every night everyone asleep in its room gets OS_PitThought_LookedInOn (+2) and the hurt among them LampRest 0.1 rest; ErrorOnce 81224263, art homenightlamp()). Round 990 started **the drowned weather station** (`PitWeather.cs`, key "Weather", floor OS_PitWeatherBoards, feature OS_PitFeature_InstrumentScreen with art 'InstrumentScreen', 3 a layer; 16 Forecasts "for whom|what it said", PitLog.forecastsRead; mem.stationNear and readOutBy; OS_PitThought_ReadOut; tick hook ErrorOnce 81224264; creatures: by day barometer crab, rain-gauge snail, windsock jelly; by night isobar eel, cloud cuttle, squall shark (hunts, 3/7); rare rainbow whale). The museum was considered for 990 and dropped (the aquarium's curator ray). Round 991 built it came true (PitWeather.CameTrue, Weathers per forecast, Find.AnyPlayerHomeMap weatherManager.TransitionTo, mem.forecastTrue; ErrorOnce 81224265). Round 992 built the glass falling (PitWeather.GlassFalling and StormComing, a sight multiplier in PitHunt after PitRink.Dazzled, FallTicks 2500, FallSight 0.4; mem.barometerFell and fallUntil). Round 993 built the windsock (PitWeather.Windsock, mem.pointedBy, a Goto SockRun 12 cells straight away from the nearest hunter; ErrorOnce 81224266). Round 994 built the cloud (PitWeather.Cloud and InTheMist, a seen multiplier in PitHunt after PitHospital.Screened, MistReach 3, MistSight 0.5; mem.mistedBy). Round 995 built the shipping forecast (PitWeather.ShippingForecast at ShippingHours 5 and 17, mem.shippingHeard by day*100+hour, OS_PitThought_ShippingForecast, a gale warning pointing at a hunting squall shark; the isobar eel's line was dropped as too close to the tailor's chalk line, 901). Round 996 built the rainbow whale (PitWeather.RainbowWhale, mem.rainbowSeen; it also turns the home map Clear; ErrorOnce 81224267). Round 997 built the chart (PitWeather.Chart, mem.chartDrawn, a ThreatSmall message with every hunter as look targets). Round 998 built the anemometer (PitWeather.Gust at GustHour 11, GustReach 6 of an instrument screen, hediff OS_PitWithTheCurrent MoveSpeed +0.5 for 3000 ticks, mem.gustHeard by day; ErrorOnce 81224268). Round 999 finished the weather station with the last forecast (PitWeather.LastForecast and Closed, the hush in PitHunt before PitHospital.Closed, PitLog.weatherClosed, OS_PitThought_LastForecast in two stages, Building_PitHomeBarometer OS_PitHomeBarometer: at 7 every morning everyone awake in its room gets OS_PitThought_SetFair (+2), and every 10 days, if the weather at home is not clear, it clears; ErrorOnce 81224269, art homebarometer()). Round 1000 started **the drowned town hall** (`PitTownHall.cs`, key "TownHall", floor OS_PitTownHallParquet, feature OS_PitFeature_Noticeboard with art 'Noticeboard', 3 a layer; 16 Notices "what|for whom", PitLog.noticesRead; mem.noticeNear and postedBy; OS_PitThought_NoticeRead; the first notice ever read makes the stopped clock strike once; tick hook ErrorOnce 81224270; creatures: by day stamp crab, ballot snail, bunting jelly; by night ribbon eel, minute cuttle, mayor shark (hunts, 3/7); rare chain-of-office whale). Round 1001 built the council vote (PitTownHall.CouncilVotes: ayes = divers standing + ballot snails within VoteCount 10, noes = hunters; carried adjourns every hunter, once a dive, mem.voteCast; lost waits VoteCool 2500, mem.voteAt; ErrorOnce 81224271). Round 1002 built approved (PitTownHall.Stamps and Approved, a per-pair skip in PitHunt after PitHospital.OffDuty, only for the mayor shark; hediff OS_PitApproved 6000 ticks; OS_PitThought_Approved; mem.stampedBy; ErrorOnce 81224272). Round 1003 built the ribbon (PitTownHall.Ribbon and Applause, a hush in PitHunt after PitWeather.Closed; mem.ribbonCut and applauseUntil; RibbonHush 1500; OS_PitThought_Ribbon two stages; ErrorOnce 81224273). Round 1004 built the minutes (PitTownHall.Minutes: a diver within 2 of a minute cuttle, once a dive, if any business is on the record; items from postedBy, voteCast/voteAt, stampedBy, ribbonCut; 0.05 joy an item up to 0.25; OS_PitThought_Minutes +2, or +4 at three items; mem.minutesRead; no ErrorOnce). Round 1005 built the town clock (PitTownHall.WindClock and Strike: a diver in postedBy by a board for WindLooks 3 checks winds it, mem.windNear, clockWound, clockHour; OS_PitThought_WoundClock +3; each new hour stuns every hunter 60 ticks a stroke, 1 to 12; ErrorOnce 81224274). Round 1006 built the fete (PitTownHall.Fete: PartyHour 14, once a dive, needs a living bunting jelly, every awake diver; PartyJoy 0.2, PartyFood 0.15; OS_PitThought_Fete +3, or +5 with PartyCrowd 3; mem.buntingParty; no ErrorOnce). Round 1007 built the chain-of-office whale (PitTownHall.ChainWhale: within WhaleReach 6, once a dive, mem.chainSeen; every diver Picks a notice, adds it to postedBy; every mayor shark RecoverFromState; ErrorOnce 81224275). Round 1008 built the register (PitTownHall.Register: an APPROVED diver within Reach of a noticeboard signs, once ever; PitLog.registerIds and registerNames; SignJoy 0.1; OS_PitThought_Signed +2; no ErrorOnce). Round 1009 finished the town hall with the freedom of the town (PitTownHall.Freedom when PitLog.noticesRead reaches 16: hunters recover, joy filled, OS_PitThought_FreedomOfTheTown +6/+3, the letter names the register and the divers there as freemen; PitLog.townHallClosed; Closed, a hush in PitHunt after Applause; Building_PitHomeTownClock OS_PitHomeTownClock, art hometownclock(): at noon OS_PitThought_Noon, +3 for names in the register, +2 otherwise; ErrorOnce 81224276). Round 1010 started the drowned motor garage (`PitGarage.cs`, Key "Garage", PumpDef OS_PitFeature_PetrolPump, floor OS_PitGarageConcrete, whale Fish_Pit_CharabancWhale; 16 Jobs "whose car|what it needed"; Whose(i), Needed(i), Pick(), DoJob(); PitLog.jobsDone; mem.pumpNear and servicedBy; OS_PitThought_JobDone; tick hook 81224277; creatures SpannerCrab, SumpSnail, InnerTubeJelly; DipstickEel, GoggleCuttle, TowTruckShark (3/7); CharabancWhale; d1010.py; pump art in _feature). Round 1011 built the oil trail (PitGarage.OilTrail: a hunter within SlickReach 1.9 of a sump snail is stunned SkidStun 240, then SkidCool 1500 per hunter, mem.skidAt; first skid a dive messaged, mem.oilSkid; ErrorOnce 81224278). Round 1012 built tightened up (PitGarage.Tighten: a spanner crab within 1.9 of a diver, once a dive each, mem.tightenedBy; hediff OS_PitTightened 6000 ticks, ArmorRating_Sharp and _Blunt +0.15; ErrorOnce 81224279). Round 1013 built afloat (PitGarage.FloatUp: a downed diver within 1.9 of an inner-tube jelly, once a dive, mem.floatedUp; hediff OS_PitAfloat 2500 ticks, painFactor 0.3, Consciousness +0.3, Moving +0.5, which should un-down most pain or blood-loss downs; ErrorOnce 81224280). Round 1014 built towed away (PitGarage.TowAway and FarCell: a hunting tow-truck shark within HookReach 1.5 of a downed diver moves the diver 6 to 12 cells, to the sampled cell furthest from the standing divers, and itself beside them (Position plus Notify_Teleported), stuns itself TowStun 120, TowCool 3000 per shark, mem.towedAt; OS_PitTightened divers cannot be hooked; ErrorOnce 81224281). Round 1015 built the goggles (PitGarage.Goggles, a seen multiplier in PitHunt after PitWeather.InTheMist: at night, a diver within GoggleReach 4 of a goggle cuttle, seen x0.45; GogglesShine message once a dive with a hunter within 14, mem.gogglesShone; no ErrorOnce). Round 1016 built the annual test (PitGarage.Test: a diver in servicedBy at a pump for TestLooks 2 more, once a dive, mem.testNear and testedBy; six TestItems each on chance 0.55 + 0.04 x avg(Construction, Crafting), max 0.98; OS_PitThought_Test stage 1 +4 pass, stage 0 -1 fail; PitLog.testsPassed names; no ErrorOnce). Round 1017 built the works outing (PitGarage.Outing: within WhaleReach 6, once a dive, mem.charabancSeen; every diver Picks a job, joins servicedBy; every tow-truck shark RecoverFromState; ErrorOnce 81224282). Round 1018 built checking the level (PitGarage.Dipstick: a dipstick eel within 1.9 of a diver, once a dive each, mem.dipstickedBy; the lowest of food, rest and joy, if under DipMin 0.3, +DipTopUp 0.25; no ErrorOnce). Round 1019 finished the garage with the last job (PitGarage.LastJob when PitLog.jobsDone reaches 16: hunters recover, joy filled, OS_PitThought_LastSlate +6/+3 (OS_PitThought_LastJob is the garage's), a letter; PitLog.garageClosed; Closed, a hush in PitHunt after PitTownHall.Closed; Building_PitHomePumpGlobe OS_PitHomePumpGlobe, a glower, art homepumpglobe(): at DuskHour 18 OS_PitThought_Forecourt, +3 for names in PitLog.testsPassed, +2 otherwise; ErrorOnce 81224283). Round 1020 started the drowned boatyard (`PitBoatyard.cs`, Key "Boatyard", SlipDef OS_PitFeature_Slipway, Reach 2.5, floor OS_PitBoatyardPlanking, whale Fish_Pit_FigureheadWhale; 16 Boats "name|built for whom"; Name(i), ForWhom(i), Pick(), Launch(); PitLog.boatsLaunched; mem.slipNear and launchedBy; OS_PitThought_Launched; tick hook 81224284; creatures CaulkingCrab, TarSnail, SailJelly; KeelEel, PlumbLineCuttle, AdzeShark (3/7); FigureheadWhale; d1020.py; slipway art in _feature). Round 1021 built under sail (PitBoatyard.UnderSail and AwayFrom: a standing diver within SailReach 2 of a sail jelly with a hunter within SailThreat 8, once a dive each, mem.sailedBy, is moved 6 to 10 cells to the sampled cell furthest from the hunter, Position plus Notify_Teleported; ErrorOnce 81224285). Round 1022 built pitch (PitBoatyard.Pitch: a hunter within PitchReach 1.9 of a tar snail gets hediff OS_PitTarred 1500 ticks, Moving -0.5, the hediff is its own cooldown; first a dive messaged, mem.pitchStuck; ErrorOnce 81224286). Round 1023 built a shaving (PitBoatyard.Shaving: a hunting adze shark within ShaveReach 1.5 of a diver: a random worn apparel loses ShaveFrac 0.2 of max HP, never below 1; shark stunned ShaveStun 120; ShaveCool 2500 per diver, mem.shavedAt; ErrorOnce 81224287). Round 1024 built showing true (PitBoatyard.ShowTrue: a diver within PlumbReach 2 of a plumb-line cuttle, once a dive each, mem.trueBy; hediff OS_PitTrue 5000 ticks, ShootingAccuracyPawn +0.02; not 'see every hunter', which the isobar eel's chart at the weather station already does; ErrorOnce 81224288). Round 1025 built the launching party (PitBoatyard.LaunchParty: PartyHour 11, once a dive, mem.launchParty; PartyCrowd 2 awake divers within PartyReach 6 of a slipway; they launch a boat together, counting in PitLog.boatsLaunched; PartyJoy 0.2; OS_PitThought_LaunchParty +4; no ErrorOnce). Round 1026 built the figurehead whale (PitBoatyard.Figurehead: within WhaleReach 6, once a dive, mem.figureheadSeen; every diver Picks a boat, joins launchedBy; every adze shark RecoverFromState; ErrorOnce 81224289). Round 1027 built caulked behind (PitBoatyard.Caulk and SealedBehind: a caulking crab within 1.9 of a diver, once a dive each, mem.caulkedBy; hediff OS_PitCaulked 3000 ticks; a per-pair skip in PitHunt after PitTownHall.Approved for any hunter further than CaulkGap 6; not mending apparel, which the launderette and tailor already do; ErrorOnce 81224290). Round 1028 built an even keel (PitBoatyard.EvenKeel: a colonist diver in any mental break within 2.5 of a keel eel, once a dive each, mem.keeledBy, recovers, OS_PitThought_EvenKeel +3; ErrorOnce 81224291; the steam box idea is kept for another stratum). Round 1029 finished the boatyard with the last launch (PitBoatyard.LastLaunch when PitLog.boatsLaunched holds all 16: hunters recover, joy filled, OS_PitThought_LastLaunch +6/+3, PitLog.lastLaunchCrew, PitLog.boatyardClosed and a Closed hush in PitHunt after PitGarage.Closed; Building_PitHomeShipInBottle OS_PitHomeShipInBottle, TideHour 6, OS_PitThought_HighWater +3 crew / +2; art homeshipinbottle(); ErrorOnce 81224292). Round 1030 started a new stratum, the drowned watermill (`PitMill.cs`, Key "Mill", StonesDef OS_PitFeature_Millstones, floor OS_PitMillFlagstones, whale Fish_Pit_WaterwheelWhale; 16 Sacks "whose grain|what it was for"; PitLog.sacksGround; mem.stonesNear and groundBy; OS_PitThought_Ground; creatures from the scratch d1030.py: MillstoneCrab, SackSnail, ChaffJelly by day, MillraceEel, HopperCuttle and the hunting SluiceShark (3/7) by night, the rare WaterwheelWhale; feature art 'Millstones' in CesspitArt._feature; tick hook ErrorOnce 81224293). Round 1031 built in the chaff (PitMill.Chaff and InTheChaff: a hunter within 2 of a chaff jelly, once a dive each, recovers and cannot start a hunt for ChaffHold 1500 ticks, mem.chaffUntil and chaffShown, a per-hunter skip in PitHunt after PitBoatyard.SealedBehind; ErrorOnce 81224294). Round 1032 built with the race (PitMill.Race: a millrace eel within 1.9 of a diver, once a dive each, mem.racedBy; hediff OS_PitInTheRace 2500 ticks, Moving +0.35; ErrorOnce 81224295). Round 1033 built the crab turns the stone (PitMill.CrabTurns: a diver in groundBy still within Reach of the millstones with a millstone crab within 1.9, once a dive each, mem.crabTurned, grinds a second sack through Grind with a lead-in; not teeth, PitChemist.Blunted already does that, and not a memory, PitChemist's cough-drop snail; no new ErrorOnce). Round 1034 built a trickle (PitMill.Trickle: a hopper cuttle within 1.9 of a diver, once a dive each, mem.trickledBy; hediff OS_PitTrickleFed 6000 ticks, hungerRateFactor 0.4, the first hunger-rate hediff in the mod; ErrorOnce 81224296). Round 1035 built the sluice (PitMill.Sluice: a hunting sluice shark, SluiceCool 2500 each, mem.sluicedAt, pulls a standing diver it can see 3 to 7 cells off to about 2 cells from it, a teleport; divers with OS_PitInTheRace are immune; ErrorOnce 81224297). Round 1036 built the miller's dinner hour (PitMill.Dinner at DinnerHour 13, once a dive, mem.millDinner: any diver within 6 of the millstones, one is enough, gets food +0.3 of max, rest +0.1 and OS_PitThought_MillDinner +3; every sluice shark's sluicedAt is set to now, so none can pull for SluiceCool; no new ErrorOnce). Round 1037 built the waterwheel whale (PitMill.Wheel, the whale pattern: within 6, mem.wheelSeen, every diver grinds a sack into sacksGround and groundBy, sluice sharks recover; ErrorOnce 81224298). Round 1038 built collected after all (PitMill.Tagged, by day: a sack snail within 1.9 of a diver, once a dive each, mem.taggedBy, carries a COLLECTED tag for a sack not yet in sacksGround, which it adds; OS_PitThought_Collected +2; no new ErrorOnce). Round 1039 finished the watermill with the last sack (PitMill.LastSack when PitLog.sacksGround holds all 16: hunters recover, joy and food filled, OS_PitThought_LastSack +6/+3, PitLog.millCrew, PitLog.millClosed and a Closed hush in PitHunt after PitBoatyard.Closed; Building_PitHomeCornDolly OS_PitHomeCornDolly, rustles at PitMill.DinnerHour 13, OS_PitThought_HarvestHome +3 crew / +2; art homecorndolly(); ErrorOnce 81224299). Round 1040 started a new stratum, the drowned pottery (`PitPottery.cs`, Key "Pottery", KilnDef OS_PitFeature_BottleKiln, floor OS_PitPotteryBrick, whale Fish_Pit_BottleKilnWhale; 16 Pots "whose order|what it was for"; PitLog.potsFired; mem.kilnNear and firedBy; OS_PitThought_Fired; creatures from the scratch d1040.py: ClayCrab, GlazeSnail, SlipJelly by day, ThrowingEel, SaggerCuttle and the hunting KilnShark (3/7) by night, the rare BottleKilnWhale; feature art 'BottleKiln' in CesspitArt._feature; tick hook ErrorOnce 81224300). Round 1041 built glazed (PitPottery.Glaze, by day: a glaze snail within 1.5 of a diver, once a dive each, mem.glazedBy; hediff OS_PitGlazed 30000 ticks, ComfyTemperatureMin -12 and ComfyTemperatureMax +12, the first temperature-comfort hediff in the mod, long enough to come home with; ErrorOnce 81224301). Round 1042 built a handprint (PitPottery.Handprint, by day: a clay crab within 1.9 of a diver, once ever each by name, PitLog.handprints; OS_PitThought_Handprint +2; the finale's home gift should give its better stage to names in handprints, as the boatyard did for lastLaunchCrew; not a decoy print, which the studio's negative already is; no new ErrorOnce). Round 1043 built caked (PitPottery.Cake and Caked: any wild FishPawn but a slip jelly within 2 of one gets OS_PitSlipCaked, 2500 ticks, Sight -0.3, the hediff as cooldown; a seen multiplier ×0.5 in PitHunt after PitGarage.Goggles; mem.slipCaked for the first kiln shark's message; ErrorOnce 81224302). Round 1044 built centred (PitPottery.Centre: a throwing eel within 1.9 of a diver, once a dive each, mem.centredBy; hediff OS_PitCentred 30000 ticks, WorkSpeedGlobal +0.15, the first work-speed hediff in the mod, long enough to come home with; ErrorOnce 81224303). Round 1045 built in the sagger (PitPottery.Sagger: a sagger cuttle within 1.9 of a diver, once a dive each, mem.saggeredBy; hediff OS_PitInSagger 6000 ticks, ArmorRating_Heat +0.5; ErrorOnce 81224304). Round 1046 built the kiln's breath (PitPottery.Heat: a hunting kiln shark, HeatCool 1200 each, mem.heatAt, burns every standing diver within 3 for 3, all at once; divers with OS_PitInSagger are skipped; mem.heatShown for the first message; ErrorOnce 81224305). Round 1047 built sitting up with the kiln (PitPottery.NightFiring at FiringHour 22, once a dive, mem.nightFiring: any diver within 6 of a kiln, one is enough; a pot fired into potsFired, joy +0.2, rest +0.15, OS_PitThought_NightFiring +4; kiln sharks recover; ErrorOnce 81224306). Round 1048 built the bottle-kiln whale (PitPottery.KilnWhale, the whale pattern: within 6, mem.whaleKilnSeen, every diver fires a pot into potsFired and firedBy, kiln sharks recover; ErrorOnce 81224307). Round 1049 finished the pottery with the last firing (PitPottery.LastFiring when PitLog.potsFired holds all 16: hunters recover, joy filled, OS_PitThought_LastFiring +6/+3, PitLog.potteryClosed and a Closed hush in PitHunt after PitMill.Closed; Building_PitHomeHandprintJug OS_PitHomeHandprintJug, warm at WarmHour 7, OS_PitThought_WarmJug +3 for names in PitLog.handprints / +2; art homehandprintjug(); ErrorOnce 81224308). Round 1050 started a new stratum, the drowned smithy (`PitSmithy.cs`, Key "Smithy", AnvilDef OS_PitFeature_Anvil, floor OS_PitSmithyCobbles, whale Fish_Pit_ShireWhale; 16 Slates "whose job|what it was"; PitLog.slatesDone; mem.anvilNear and smithedBy; OS_PitThought_Smithed; creatures from the scratch d1050.py: AnvilCrab, BellowsJelly, HorseshoeSnail by day, TongsEel, QuenchCuttle and the hunting FarrierShark (3/7) by night, the rare ShireWhale; feature art 'Anvil' in CesspitArt._feature; tick hook ErrorOnce 81224309). Round 1051 built luck (PitSmithy.Luck and Lucky, by day: a horseshoe snail within 1.9 of a diver, once a dive each, mem.luckyBy; hediff OS_PitLucky 20000 ticks; a per-pair skip in PitHunt after PitMill.InTheChaff that works on any cesspit layer and removes the hediff the first time it is used; ErrorOnce 81224310). Round 1052 built the ring (PitSmithy.Ring, by day: an anvil crab within 1.9 of a diver, once a dive each, mem.rungBy; every anvil rings back with a mote, every farrier shark alive answers with a clang; the message looks at the nearest unworked anvil, else the nearest shark; information only; ErrorOnce 81224311). Round 1053 built the bellows (PitSmithy.Bellows, called from Smith: a bellows jelly within 5 of the anvil when a job is done gives OS_PitThought_Bellows +4 and an inspiration, Inspired_Creativity if it can occur, else any that can; ErrorOnce 81224312). Round 1054 built the tongs (PitSmithy.Tongs, by night: a hunting farrier shark within 2.5 of a tongs eel with a colonist within 8 is stunned 360 ticks; each shark every 3000 ticks, mem.tongsAt; first hold of a dive messaged, mem.tongsShown; PitSmithy now has Hunting(); ErrorOnce 81224313). Round 1055 built the quench (PitSmithy.Quench and Quenched, by night: a quench cuttle within 1.9 of a diver, once a dive each, mem.quenchedBy; removes OS_PitScald and Heatstroke; hediff OS_PitQuenched 6000 ticks; a seen multiplier 0.4 against farrier sharks only, in PitHunt after Caked; the farrier shark's danger at 1056 should spare quenched divers; ErrorOnce 81224314). Round 1056 built shod, the farrier shark's danger (PitSmithy.Shoe and Shod, by night: a hunting, unstunned farrier shark within 1.5 of a diver, each shark every 2500 ticks, mem.shoeAt; hediff OS_PitHotShod 3000 ticks (OS_PitShod is the bowling alley's shoes), Moving -0.25; seen x1.6 by farrier sharks only, in PitHunt after Quenched; quenched divers are spared; first shoeing of a dive messaged, mem.shoeShown; ErrorOnce 81224315). Round 1057 built half-day closing (PitSmithy.HalfDay at ClosingHour 12, once a dive, mem.halfDay, with any colonist on the layer: OS_PitHotShod removed from everyone; divers within 6 of an anvil get joy +0.25 and OS_PitThought_HalfDay +3; ErrorOnce 81224316). Round 1058 built the shire whale (PitSmithy.Shire, within WhaleReach 6, once a dive, mem.shireSeen: every colonist does a job, a slate each into slatesDone, smithedBy; OS_PitHotShod removed; farrier sharks recover; ErrorOnce 81224317). Round 1059 built the last job, the smithy's finale (PitSmithy.LastJob when PitLog.slatesDone reaches 16: hunters recover, joy filled, PitLog.smithyClosed and smithyCrew, OS_PitThought_LastSlate +6/+3 (OS_PitThought_LastJob is the garage's), a letter, a minified OS_PitHomeHorseshoe to the first diver; PitSmithy.Closed a hush in PitHunt after PitPottery.Closed; Building_PitHomeHorseshoe at DoorHour 6, OS_PitThought_Horseshoe +3 for smithyCrew / +2; art homehorseshoe(); ErrorOnce 81224318). Round 1060 started a new stratum, the drowned brewery (`PitBrewery.cs`, Key "Brewery", CaskDef OS_PitFeature_Cask, floor OS_PitBreweryFlags, whale Fish_Pit_VatWhale; 16 Casks "whose|what it was for"; PitLog.casksTapped; mem.caskNear and tappedBy; OS_PitThought_Tapped; creatures from the scratch d1060.py: CaskCrab, FrothJelly, MaltSnail by day, BungEel, CopperCuttle and the hunting DraymanShark (3/7) by night, the rare VatWhale; feature art 'Cask' in CesspitArt._feature; tick hook ErrorOnce 81224319). Round 1061 built rolled up (PitBrewery.Roll, by day: a cask crab within 1.9 of a diver, once a dive each, mem.rolledBy; 3 vanilla Beer into their inventory or at their feet; ErrorOnce 81224320). Round 1062 built a good head (PitBrewery.Froth, by day: a froth jelly within 1.9 of a diver, once a dive each, mem.frothedBy; hediff OS_PitGoodCheer 20000 ticks, MentalBreakThreshold -0.06; ErrorOnce 81224321). Round 1063 built malt (PitBrewery.Malt, by day: a malt snail within 1.9 of a diver, once a dive each, mem.maltedBy; food +0.2, joy +0.1, OS_PitThought_Malt +2; no new ErrorOnce; memory-clearing, grief-softening and social pairs were already taken by the chemist, the lost property and the bakery). Round 1064 built bunged (PitBrewery.Bung, by night: a bung eel within 1.9 of a diver who needs air, once a dive each, mem.bungedBy; hediff OS_PitBunged 8000 ticks with a PitGear modExtension, air +3000, read by CesspitBody.Gear; the first hediff to carry PitGear air; ErrorOnce 81224322; bleeding was already the hospital's bandage jelly). Round 1065 built on the boil (PitBrewery.Boil, by night: a copper cuttle within 1.9 of a diver, once a dive each, mem.copperedBy; removes OS_PitChill; hediff OS_PitOnTheBoil 10000 ticks with PitGear warm +12; ErrorOnce 81224323). Round 1066 built hauled off, the drayman shark's danger (PitBrewery.Haul, by night: a hunting, unstunned drayman shark within 1.5 of a diver, each shark every 3000 ticks, mem.haulAt; the diver is moved 7 cells away from the nearest other colonist and the shark beside them; a diver in mem.tappedBy is spared; PitBrewery has Hunting(); ErrorOnce 81224324). Round 1067 built the beanfeast (PitBrewery.Beanfeast at FeastHour 19, once a dive, mem.beanfeast, with an awake diver within 6 of a cask: a cask tapped for the log, food +0.3, joy +0.3, OS_PitThought_Beanfeast +4, drayman sharks recover; named a beanfeast because OS_PitThought_HarvestHome is the mill's; ErrorOnce 81224325). Round 1068 built the vat whale (PitBrewery.VatWhale, within WhaleReach 6, once a dive, mem.vatSeen: every colonist taps a cask, a cask each into casksTapped, tappedBy so the drayman cannot lift them, TapJoy and OS_PitThought_Tapped; drayman sharks recover; ErrorOnce 81224326). Round 1069 built the last cask, the brewery's finale (PitBrewery.LastCask when PitLog.casksTapped reaches 16: hunters recover, joy filled, PitLog.breweryClosed and breweryCrew, OS_PitThought_LastCask +6/+3, a letter, a minified OS_PitHomeTankard to the first diver; PitBrewery.Closed a hush in PitHunt after PitSmithy.Closed; Building_PitHomeTankard at ToastHour 19, OS_PitThought_Toast +3 for breweryCrew / +2; art hometankard(); ErrorOnce 81224327). Round 1070 started a new stratum, the drowned dairy (`PitDairy.cs`, Key "Dairy", PressDef OS_PitFeature_CheesePress, floor OS_PitDairyTiles, whale Fish_Pit_HerdWhale; 16 Cheeses "whose|what it was for"; PitLog.cheesesUnwrapped; mem.cheesePressNear (pressNear is the printworks') and unwrappedBy; OS_PitThought_Unwrapped; creatures from the scratch d1070.py: ChurnCrab, CreamJelly, CurdSnail by day, WheyEel, ButterCuttle and the hunting MilkmaidShark (3/7) by night, the rare HerdWhale; feature art 'CheesePress' in CesspitArt._feature; tick hook ErrorOnce 81224328). Round 1071 built the butter comes (PitDairy.Churn, by day: a churn crab within 1.9 of a diver, once a dive each, mem.churnedBy; 1500 Cooking XP and OS_PitThought_ButterCame +2; ErrorOnce 81224329). Round 1072 built the cream of the crop (PitDairy.Cream, by day: a cream jelly within 1.9 of a diver, once a dive each, mem.creamedBy; hediff OS_PitCreamOfTheCrop 30000 ticks, SocialImpact +0.2, the first SocialImpact hediff; ErrorOnce 81224330). Round 1073 built set firm (a curd snail sets a diver firm: OS_PitSetFirm, PainShockThreshold +0.2, 20000 ticks, curdedBy). Round 1074 built it slips away (a whey eel at night removes AlcoholHigh and Hangover, rest +0.2, OS_PitThought_SlippedAway, wheyedBy). Round 1075 built smooth as butter (a butter cuttle at night removes a diver's worst negative social memory, OS_PitThought_SmoothAsButter, butteredBy). Round 1076 built milked dry (the milkmaid shark's danger: rest -0.3 and OS_PitMilkedDry, per-shark cooldown milkedAt; divers with OS_PitSetFirm are spared; PitDairy now has Hunting()). Round 1077 built the milking hour (MilkingHour 5, mem.milkingDone, OS_PitThought_MilkingHour, a cheese for the log, milkmaid sharks recover). Round 1078 built the herd whale (WhaleReach 6, mem.herdSeen, every colonist unwraps a cheese and joins unwrappedBy, milkmaid sharks recover). Round 1079 built the last cheese, the dairy's finale (PitDairy.LastCheese when PitLog.cheesesUnwrapped reaches 16: hunters recover, joy filled, PitLog.dairyClosed and dairyCrew, OS_PitThought_LastCheese, a letter, and OS_PitHomeCheeseDome for home, Building_PitHomeCheeseDome at LunchHour 13 giving OS_PitThought_CheeseDome; PitDairy.Closed hushes PitHunt; art homecheesedome). The dairy is finished. Round 1080 started a new stratum, the drowned ropewalk (`PitRopewalk.cs`, Key "Ropewalk", floor OS_PitRopewalkBoards, feature OS_PitFeature_RopeCoil with art in CesspitArt, 16 Coils, PitLog.coilsLaidOut, mem.ropeCoilNear and laidOutBy, OS_PitThought_LaidOut; creatures HempCrab, TwineJelly, OakumSnail by day, HawserEel, KnotCuttle, RopemakerShark (hunter 3/7) by night, rare BellWhale; tick hook ErrorOnce 81224338). Round 1081 built spinning a yarn (a hemp crab by day: Social XP 1000 and OS_PitThought_SpunAYarn for the diver, OS_PitThought_HeardAYarn and joy for colonists within 8, spunBy). Round 1082 built bundled (a twine jelly by day: OS_PitBundled, CarryingCapacity +40 for 30000 ticks, boundBy). Round 1083 built sealed tight (an oakum snail by day resets the rot of every rottable thing a diver carries, OS_PitThought_SealedTight, sealedBy; divers with nothing to seal are passed by). Round 1084 built hauled in (a hawser eel at night teleports a downed colonist within 2.5 to beside the nearest standing colonist, OS_PitThought_HauledIn, hauledInBy; ropewalk tick now has a night branch). Round 1085 built a knot to remember by (a knot cuttle at night: OS_PitKnotToRemember, GlobalLearningFactor +0.3 for 30000 ticks, knottedBy). Round 1086 built wound up (the ropemaker shark's danger: OS_PitWoundUp, moving and manipulation -0.3 for 1500 ticks, per-shark cooldown woundUpAt; divers with OS_PitKnotToRemember slip out; PitRopewalk now has Hunting()). Round 1087 built knocking-off time (KnockOffHour 18, mem.knockedOff, OS_PitThought_KnockingOff, a coil for the log, ropemaker sharks recover). Round 1088 built the bell whale (WhaleReach 6, mem.bellSeen, every colonist lays out a coil and joins laidOutBy, ropemaker sharks recover). Round 1089 built the last coil, the ropewalk's finale (PitRopewalk.LastCoil when PitLog.coilsLaidOut reaches 16: hunters recover, joy filled, PitLog.ropewalkClosed and ropewalkCrew, OS_PitThought_LastCoil, a letter, and OS_PitHomeGateBell for home, Building_PitHomeGateBell at KnockOffHour 18 giving OS_PitThought_GateBell; PitRopewalk.Closed hushes PitHunt; art homegatebell). The ropewalk is finished. Round 1090 started a new stratum, the drowned apiary (`PitApiary.cs`, Key "Apiary", floor OS_PitApiaryPaths, feature OS_PitFeature_Skep with art in CesspitArt, 16 Jars, PitLog.jarsOpened, mem.skepNear and jarOpenedBy, OS_PitThought_JarOpened; creatures CombCrab, SmokeJelly, PropolisSnail by day, DroneEel, SwarmCuttle, QueenShark (hunter 3/7) by night, rare HiveWhale; tick hook ErrorOnce 81224348). Round 1091 built busy as a bee (a comb crab by day: OS_PitBusyAsABee, ConstructionSpeed +0.3 for 30000 ticks, combBuiltBy). Round 1092 built smoked (a smoke jelly by day: OS_PitSmoked 20000 ticks, PitApiary.Smoked seen x0.4 vs the queen shark in PitHunt, queen sharks hunting within 10 recover, smokedBy). Round 1093 built polished (a propolis snail by day: OS_PitPolished, PawnBeauty +1 for 30000 ticks, polishedBy). Round 1094 built the hum (a drone eel at night: OS_PitPollinated, PlantHarvestYield +0.15 for 30000 ticks, joy +0.05, hummedBy; the apiary tick now has a night branch). Round 1095 built gathered in (a swarm cuttle at night moves up to 12 loose items within 10 to beside the diver, despawn and respawn, OS_PitThought_GatheredIn, gatheredBy). Round 1096 built stung all over (the queen shark's danger: OS_PitStungAllOver, pain +0.15 and Sight -0.15 for 3000 ticks, per-shark cooldown stungAt; divers with OS_PitSmoked are spared; PitApiary now has Hunting()). Round 1097 built telling the bees (TellHour 10, mem.toldBees, OS_PitThought_ToldTheBees, a jar for the log, stings removed, queen sharks recover). Round 1098 built the hive whale (WhaleReach 6, mem.hiveSeen, every colonist opens a jar, stings soothed, queen sharks recover). Round 1099 built the last jar, the apiary's finale (PitApiary.LastJar when PitLog.jarsOpened reaches 16: hunters recover, joy filled, PitLog.apiaryClosed and apiaryCrew, OS_PitThought_LastJar, a letter, and OS_PitHomeLittleSkep for home, Building_PitHomeLittleSkep at TellHour 10 giving OS_PitThought_LittleSkep; PitApiary.Closed hushes PitHunt; art homelittleskep). The apiary is finished. Round 1100 started a new stratum, the drowned canal lock (`PitCanal.cs`, Key "Canal", floor OS_PitTowpath, feature OS_PitFeature_LockGate with art in CesspitArt, 16 Boats, PitLog.boatsThrough, mem.gateNear and boatThroughBy, OS_PitThought_LetThrough; creatures WindlassCrab, SluiceJelly, PuddleSnail by day, LeggerEel, TillerCuttle, PaddleShark (hunter 3/7) by night, rare PaintedWhale; tick hook ErrorOnce 81224358). Round 1101 built put your back into it (a windlass crab by day: OS_PitBackIntoIt, MiningSpeed +0.25 for 30000 ticks, windlassBy). Round 1102 built bracing (a sluice jelly by day: rest +0.25, OS_PitThought_Braced +2, bracedBy). Round 1103 built puddled (a puddle snail by day: OS_PitClayPoultice, InjuryHealingFactor +0.3 for 30000 ticks, puddledBy; the pottery's glaze already covers temperature and the hospital bleeding). Round 1104 built legged through (a legger eel at night: OS_PitLeggedThrough, SmoothingSpeed +0.4 for 30000 ticks, leggedBy; the canal tick now has a night branch). Round 1105 built a hip on the tiller (a tiller cuttle at night: OS_PitHipOnTheTiller, CookSpeed +0.3 for 30000 ticks, steeredBy). Round 1106 built dragged under (the paddle shark's danger: OS_PitSluiceDragged, breathing -0.15, moving -0.1, pain 0.1 for 3000 ticks, DragCool 3000 per shark in mem.draggedAt; a diver in mem.bracedBy kicks free). Round 1107 built the keeper's horn (OpenHour 9, mem.lockOpened, OS_PitThought_KeepersHorn, a boat for the log, dragged-under removed, paddle sharks recover; the home gift at 1109 can use OpenHour, which no home gift uses yet). Round 1108 built the painted whale (WhaleReach 6, mem.paintedSeen, every colonist works a boat through, dragged-under removed, paddle sharks recover). Round 1109 built the last boat, the canal lock's finale (PitCanal.LastBoat when PitLog.boatsThrough reaches 16: hunters recover, joy filled, PitLog.canalClosed and canalCrew, OS_PitThought_LastBoat, a letter, and OS_PitHomeLockHorn for home, Building_PitHomeLockHorn at OpenHour 9 giving OS_PitThought_LockHorn; PitCanal.Closed hushes PitHunt; art homelockhorn). The canal lock is finished. Round 1110 started a new stratum, the drowned pigeon loft (`PitLoft.cs`, Key "Loft", floor OS_PitLoftBoards, feature OS_PitFeature_Dovecote with art in CesspitArt, 16 Birds, PitLog.birdsHome, mem.loftNear and birdClockedBy, OS_PitThought_ClockedIn; creatures GritCrab, DownJelly, RingSnail by day, CooingEel, BasketCuttle, PeregrineShark (hunter 3/7) by night, rare HomingWhale; tick hook ErrorOnce 81224368). Round 1111 built quick at the corn (a grit crab by day: OS_PitPecking, EatingSpeed +0.3 for 30000 ticks, grittedBy; the loft tick now has a day branch). Round 1112 built soft as down (a down jelly by day: OS_PitSoftAsDown, RestRateMultiplier +0.2 for 30000 ticks, featheredBy). Round 1113 built a fancier's hands (a ring snail by day: OS_PitFanciersHands, TameAnimalChance and TrainAnimalChance +0.15 for 30000 ticks, ringedBy). Round 1114 built called home (a cooing eel at night: recreation +0.1, OS_PitThought_CalledHome +3 for two days, carried to everyone awake within 8, cooedBy; the loft tick now has a night branch). Next for the pigeon loft, one a round: the basket cuttle (at night), the peregrine shark's danger, the fancier's hour, the homing whale, then the finale at 1119, the last bird, and something from the loft for home. Check each against what the earlier strata already do (stats used so far include ConstructionSpeed, MiningSpeed, SmoothingSpeed, CookSpeed, EatingSpeed, RestRateMultiplier, TameAnimalChance, TrainAnimalChance, InjuryHealingFactor, PawnBeauty, PlantHarvestYield, the comfy temperatures and bleeding). Check each against what the earlier strata already do before building it (ErrorOnce from 81224378). Note: CesspitArt.OUT is relative, so render art from OpenSeas, not from Source/AudioGen/cloud. A new stratum still means: clone a floor, a PitBiome, a rare, a PitHunt hook, a feature and its art, GenStep and MapGen, memory fields, creatures by addc. Free ErrorOnce ids start at
81224378 (81224373 to 81224377 went to PitWays.cs in the redesign).

**Next: PART 8, THE CESSPIT (from round 521 on), in `Design/Cesspit.md`.** Since 8 December every round is a
cesspit round (the user's brief is copied there): build the top item of its "To build" list, strike it, log it
under its "Done", add ideas. Leviathan rounds and the Part 6 backlog below are paused.

1. **Specimens: fish in grades, and the grade shows.** DONE (see "Part 7 step 1" below). Follow-ups worth a
   round each if time allows, any time: the fisher's skill moving the roll; a letter for a legendary catch;
   the catch board and the bar's menu naming a legendary specimen; diners paying more for a dish of one.
2. **Leviathans: keep adding improvements.** At least three rounds. Read `Source/Leviathan*.cs` and
   `Defs/Leviathan.xml` first, write the ideas down here as a short ranked list, build the best one each
   round. One round each, then go on to step 3; come back for more leviathan rounds between later steps.
3. **Refine aspects of the sushi bar.** At least three rounds of refining what is there rather than adding:
   re-read a feature, fix what is unclear, clumsy or likely wrong, tidy its messages and tooltips.
4. **All the fishable fish as animals.** Every fish that can be caught (`FishTiers.AllFish`, sashimi
   excepted) also swims as a pawn: an animal kind per fish, made at startup in code (no list by hand) or in
   XML if that cannot be done safely, spawning in the waters that list the fish, drawn with the fish's own
   picture, graded as specimens are, and giving that fish (not meat) of its own grade and look when
   butchered (`CompFishGrade.nextGrade/nextLook` are there for this). Several rounds.
5. **Then back to Part 6**, the sushi bar's backlog at the bottom, for ever, as before (it resumes at
   round 128, "Talk of the town board").

Leviathan ideas, ranked (build the top one, strike it, add one):

1. ~~**Old iron.**~~ Done in round 160.
2. ~~**Ambergris.**~~ Done in round 140.
3. ~~**The omen on the board.**~~ Done in round 150.
4. ~~**Ambergris traders.**~~ Done in round 170.
5. ~~**Whale watchers.**~~ Done in round 180.
6. ~~**Pull the iron.**~~ Done in round 190.
7. ~~**Scent of the whale.**~~ Done in round 200.
8. ~~**The watchers' tale.**~~ Done in round 210.
9. ~~**The iron at the bar.**~~ Done in round 220.
10. ~~**Ambergris on the water.**~~ Done in round 230.
11. ~~**The song at night.**~~ Done in round 240.
12. ~~**The iron remembers.**~~ Done in round 250.
13. ~~**The slick.**~~ Done in round 260.
14. ~~**Answering the song.**~~ Done in round 270.
15. ~~**The circle counted.**~~ Done in round 280.
16. ~~**Fishing the slick.**~~ Done in round 290.
17. ~~**The whale answers back.**~~ Done in round 300.
18. ~~**The counted circle told.**~~ Done in round 310.
19. ~~**The slick drifts.**~~ Done in round 320.
20. ~~**The horn handed on.**~~ Done in round 330.
21. ~~**The trader's own tale.**~~ Done in round 340.
22. ~~**Gathered off the sand.**~~ Done in round 350.
23. ~~**The call across the water.**~~ Done in round 360.
24. ~~**Word sent ahead.**~~ Done in round 370.
25. ~~**The scraper's nose.**~~ Done in round 380.
26. ~~**The call at sea.**~~ Done in round 390.
27. ~~**The horn at the board.**~~ Done in round 400.
28. ~~**Following the nose.**~~ Done in round 410.

29. ~~**The spared ship's wake.**~~ Done in round 420.
30. ~~**The horn at the board's cost.**~~ Done in round 430.
31. ~~**The nose goes to sea.**~~ Done in round 440.
32. ~~**The wake's catch at the bar.**~~ Done in round 450.
33. ~~**The horn that was not blown.**~~ Done in round 460.
34. ~~**The slick in the soup.**~~ Done in round 470.
35. ~~**The whale's own table.**~~ Done in round 480.
36. ~~**Mending the nets.**~~ Done in round 490.
37. ~~**The whale-oil lamp.**~~ Done in round 500.
38. ~~**The whale's plate, returned.**~~ Done in round 510.
39. ~~**The tooth on the net.**~~ Done in round 520.
40. **The lamp that answers.** On a night the Devil Whale passes, every whale-oil lamp on the map flares at the same
    moment its call is heard, and the whale turns a little towards the brightest; a bar whose lamp it turned to is
    left a gift on the shore by morning (a whale-oil jar, a scale, or a fish that should not be this far up).
41. **The whale's chair.** The scarred whale's scale, set on the whale's stool in place of a plate, keeps the
    stool warm between passings: a diner at the next stool talks to it as if to a neighbour, and the whale, passing,
    surfaces just off that bar's shore to look, close enough that the whole counter stands up.
42. **The barnacle that grows.** A giant barnacle hung behind a bar is not quite dead: kept within sight of the sea
    (or a show tank) it grows a little each season, its beauty rising, and one quiet night it opens and lets out a
    tiny pale fish that no book names, worth a fortune to the right diner.
(Dropped: "the whale remembers the bar". Its sashimi only exists once it is dead, so there is no whale left
to remember.)

The Part 6 text that follows is kept as it was for when step 5 comes.

**Part 6, round 521: the top idea in the backlog at the bottom** (it is "The house bottle on the shelf"). Rounds 1 to
520 (diner types, menu board, fish of the day, regulars, the critic, sake, the ledger, live fish, order
tickets, wasabi and soy, the banquet, leftover scraps, bar sounds, happy hour, dish of the house, catch board,
named dishes, the regular's usual, the rival's diner, the seasonal menu, tea, the tab, reviews with a voice, the bar's name, the tank on show, the ice box, cook to order, the queue, garnishes, bottled soy, the apprentice, banquet extras, reservations, the host's patter, fish stock, staff perks, the cat at the back door, art polish for the dishes, bar murmur, last orders, opening hours, the set menu, the house signboard, sold out, the dive list and dishes on the board, signed by the cook, the hall of fame, a regular's birthday, the kept bottle, the rival's name, the health inspector, seasonal fish, festival night, the tea ceremony, drinkable tea, calling in the tabs, the loyalty card, word of mouth, the guest book, the name over the door, two bars two crowds, the pointed fish on the ticket, the show tank, the ice box says so, ice cutting, standing orders, rushing the order, the waiting bench, the long bar, the kitchen planter, pickles, the soy cask, export orders, the late shift, graduation, the patron, the wedding party, bookings by name, no-shows, the host's day off, greeting at the door, bones, the soup course, the family meal, the staff tips jar, the cat's bowl, the lucky cat, art polish for the rest, quality on the plate, kitchen sounds, the house musician, the lock-in, closing up, the bar's day off, the breakfast trade, the tasting flight, the set of the season, the sign of the day, the noren, the queue for tomorrow, the limited run, the board alert, the prep list, the cook's name in the review, the rival cooks, who ate it, the lost dishes, the birthday gift, the bar's anniversary, the bottle shelf, a round for the bar, the new rival, the poached cook, the certificate on the wall, closing clean, season on the fish, first of the season, the proper fireworks, the festival dish, the tea set, matcha, the tea break, iced tea, the bad debts, the credit limit,
cards on the ledger, the gold card,
the talk on the board,
bad word of mouth,
signed pages,
reading the book,
stars under the name,
poaching the crowd,
followers' night,
the pointed-at fish to order,
the fish they did not get,
feeding time,
tank fish swim,
freshness on the plate,
cold chain alert,
the ice house,
shaved ice,
the shopping list,
par levels by dish,
second pair of hands,
cooked in front of you,
menu to read,
queue number,
move the house,
two hosts,
picked this morning,
the herb shelf,
pickled fish,
tasting plate,
vintage,
cellar book,
courier,
house label,
night owls,
lineage,
master's visit,
the patron's seat,
patron's gift,
wedding cake,
couple come back,
booking book,
same table,
walk-in list,
confirmed bookings,
staff meal,
swap rota,
regulars' corner,
seeing them out,
bar snacks,
bone broth,
miso,
courses on the ticket,
staff meal on standing order,
closing drink,
cook's name on the review,
real coins in the jar,
mouser,
kitten for a regular,
good-luck coin,
art polish, the small things,
seasonal dress,
ring on the ticket,
display case,
simmer and pour,
dinner bell,
shamisen,
more tunes,
lock-in, shown,
hangover breakfast,
opening up,
apprentice sweeps,
closed sign,
staff outing,
rice porridge,
caravan send-off,
flight of one fish,
pairing,
more fried and stewed dishes,
season's change,
chalked price,
two signs,
anniversary evening,
curtain in, curtain out,
house colours,
numbered tickets,
Sell-out streak,
Limited on the sign,
Standing orders respect the limit,
Waters on the board,
Cook alert,
Prep at dawn,
Dive slip,
The cook comes out,
Cook of the month,
The cook-off,
Taught by the rival,
The diner signs too,
Reading the scroll,
Reserved for the bar,
Past its best,
Birthday candle,
A card from the bar,
Anniversary plate,
Ten thousand plates,
Name tags on the bottles,
The house bottle,
The toast,
Round in return,
The rival's menu,
Rivals on the scroll,
Poaching back,
Loyal to the house,
The inspector eats,
Ten clean bills,
Clear the ring,
Mop and bucket,
Season filter on bills,
Season calendar,
Firsts on the board,
Last of the season,
Fireworks for a wedding,
Watching the fireworks,
Festival stall,
Spring and autumn,
Quality on the tea set,
Ceremony for regulars,
Matcha for the ceremony only,
Matcha sweets,
Tea for the cook,
Rattled,
Hot sake,
Shaved ice,
Making it right,
The reminder,
Tabs that carry,
Settling up day,
Sort the cards,
Lapsed regulars,
The gold card's seat,
A friend's first order,
Fisher's eye,
The trophy board,
Specimen of the day,
An apology in person,
The complaint book,
The book's first page,
A page torn out,
The cook in the book,
A reading corner,
A painted star,
The closed sign,
A price war,
Sister bars,
The follower's seat,
Followers with one bar,
The knife on the ticket,
Tidy orders,
Who got it,
Reserved in the tank,
Feeding as a show,
Fat fish,
Clear glass,
The tank at feeding time,
Yesterday's fish,
Catch of the hour,
Rescue the catch,
Tank capacity,
Sawdust,
Ice for the drinks,
Sides switchboard,
Hot day, cold plates,
Dive order from the list,
Yesterday's sales on the board,
Sell-through,
Orders message by dish,
Graduation,
Who served you,
The counter show,
Rush fatigue,
Reading the menu,
Chalked specials,
Told the wait,
Take a number,
Reopening night,
Branch, not move,
Pick the second post,
Rivalry behind the bar,
Kitchen garden tally,
Wilted,
Named herbs,
Winter herbs,
The crock,
Pickles on the side,
Tasting plate tally,
On the house,
Two-year set,
Cask label,
Cellar book from the bar,
Low stock marks,
The crate,
Courier's word,
Asked for by name,
Startup check,
Sake first,
Lantern lit,
Family tree,
Teacher's knife,
The master walks in,
Pupil returns the visit,
The patron sits,
Empty chair,
The screen's room,
Patron's letters,
Cake stand,
Leftover slices,
Seats for two,
The first child,
Booking alert,
Turn a booking down,
Household's seat,
Word from the household,
Reading the party,
Standby stool,
Cancellation list,
Reminder cards,
The last plates,
The host's verdict,
The apprentice's regulars,
Rota on the door,
Corner cushion,
Name on the corner,
The real walk,
A word at the door,
Snack and a drink,
Snack bowl on the counter,
Carried by hand,
Stock for the cold,
Miso crock,
Miso-glazed fish,
Tasting menu,
Course pacing,
Trimmings on order,
Second helping,
The good bottle,
Toast to the regular,
Called to the counter,
The cook's following,
Swallowed whole,
The fish that orders,
The drowned reviewer,
Pearls for silver,
The mimic on the plate,
The grudge,
Eel choir,
Ink,
The strongbox,
Saving up,
A present from the cat,
Kittens,
The kitten grows up,
Kittens on the map,
Wall of firsts,
Stolen luck,
Art polish, the furniture,
Stack pictures,
The chime rings,
Brazier warmth,
The envied plate runs out,
Ring of the house,
Card in the case,
Stale showpiece,
Kettle on,
Last pour,
Runner,
Rung too often,
Tuned by hand,
A string breaks,
A request from the floor,
Wedding tune,
Lamp turned down,
The third chair,
The regular's morning,
Sworn off,
First through the door,
Salt at the door,
A hundred nights,
Broom by the door,
Read the notes,
Back in five minutes,
The one that got away,
Outing, acted out,
Egg on top,
Invalid's bowl,
Packed lunch,
Welcome back,
Whole fish, whole table,
The cook explains,
Tea pairing,
Sommelier,
Shared pot,
Lemon on the side,
Last of the season,
Seasonal regular,
Rubbed out,
Price war,
Sign at the gate,
Painted by hand,
Year plates,
The founder's toast,
Curtain folded,
Late hang,
Crest on the plate,
Livery,
Ticket in the pocket,
Lost ticket,
Streak on the sign,
The magnate's table,
The losing bidder,
Chalk the day's catch,
Leftover limited plates,
Order sheet,
Nearest water,
Tick it off,
Alert to the cook,
Met in time,
Carry it up,
Prep before a banquet,
Slip remembered,
Slip to a boat,
Applause,
Shy cooks,
Two months running,
The runner-up,
Cook-off crowd,
The trophy ladle,
The trick shows,
Kitchen talk,
Signed in gold,
The second plate signs,
Asked for by name,
Scroll in the queue,
Release at closing,
Reserve the masterworks,
Serve it first,
Staff eat the stragglers,
Blow it out,
Candles in stock,
What the card said,
Belated candle,
The first diner returns,
Anniversary menu card,
The thousandth diner,
Tally on the counter,
Refill,
Dusty bottle) are done. Part 6 goes
on for ever: each round, take the top idea from the backlog, build it fully (code, defs, art, sound, "to check
locally" notes here), strike it from the list, add at least two new ideas, re-rank, commit, push. Read the
code the idea touches first (`Source/SushiBar.cs`, `Source/BarProgress.cs`, `Source/Cooking.cs`,
`Source/CatchBoard.cs`) and model new work on what is there: saved fields with defaults that leave old saves
alone, a line on the inspect pane, a control on `Dialog_BarMenu` or a gizmo, a header comment in the file.

Tooling note for cloud runs: `apt-get update && apt-get install -y mono-mcs`, then
`cd OpenSeas/Source && mcs --parse -langversion:5 *.cs` checks syntax and C# 5 only (not the game API).
The painted art CAN be seen in the cloud: the `*Art.cs` files use no game types, so compile them with a small
`Main` that calls e.g. `DrillerArt.Skin()` and dumps each `FeederTex` (W, H, RGBA bytes), run it with `mono`,
and turn the dump into a PNG with Pillow (`mcs -langversion:5 Harness.cs DrillerArt.cs LeviathanArt.cs FeederArt.cs`).

## Done
- **Part 4, diagonal ripsaw boring** (`Source/DrillerSaw.cs`).
  - `Lanes` picks one of eight directions in 45 degree sectors. On a diagonal `side` is zero.
  - `Encode`/`Decode`: codes 0-7 unchanged (old saves), 8-11 are the diagonals (+x+z, +x-z, -x+z, -x-z).
  - New helpers `Ripsaw.Diagonal`, `Ripsaw.Face`, `Ripsaw.StepCells`. Each diagonal step cuts the cell ahead
    and the two cells either side of the step.
  - Preview strip, trail, disc and `EndCell` follow the diagonal. The bearer faces east or west on a diagonal.
  - One addition to the stopping rules: a diagonal run also stops if both corner cells of a step held, so the
    bearer never squeezes between two unbreakable corners.
  - To check locally: build; bore in all eight directions through rock; check the preview matches what is cut;
    queue a second run during a first; load an old save with a bore job under way; bore diagonally at the map edge.

- **Part 1, the King of Herrings boss fight** (`Source/Envoy.cs`, `EnvoyDraw.cs`, new `EnvoyMusic.cs`, `Defs/Envoy.xml`).
  - No flee timer. It fights until dead, or until nobody has hurt it for `Envoy.DisengageTicks` (10000). Hurt
    while leaving, it turns back. `MaxHp` raised from 2400 to 9000.
  - Three phases by health (above 66%, above 33%, below), each opened by `Mode.Roar` (roar, shake, message).
  - Attacks, all marked on the water first: lash (wider and harder each phase, twice in phase 3), toll (wider,
    longer stun), crest-ray barrage (3/5/7 rays, two volleys in phase 3), coil and crush (phase 2+), herring
    schools (phase 2+, 2 then 4), long toll that stops time round its head for 420 ticks (phase 3).
  - `EnvoyMusic`: the score and the roar are synthesized at run time on a background thread (no audio files),
    mixed like `FeederMusic`; opens up and rises in pitch by phase.
  - Letters, inspect string and the `OS_Envoy` description updated. Peaceful route untouched.
  - To check locally: build; attack it and watch all three phases (dev: damage it to 60% and 30%); each
    telegraph shows and matches what gets hit; the music starts, changes by phase and stops on death or flight;
    the roar is heard; stop attacking for 10000 ticks and it leaves; save and load mid-fight (schools, time stop,
    phase survive); balance of damage numbers and the 9000 health; an old save with it mid-fight.

- **Part 2 round 2a, carcasses for the Devil Whale, Feeder, Driller and King of Herrings.**
  - New `Source/Carcass.cs`: `LeviathanCarcass` (a building holding a list of loot defs and counts),
    `Carcass.Open/Place/Close` (loot is written into the open carcass instead of dropped), `Carcass.Lie`,
    carving (Carve gizmo and right-click, the game's UseItem job with `useDuration`), spill on carve, deconstruct
    or destruction, and `CarcassMap` which draws each carcass as a strip in the creature's own body texture.
  - `CarcassTex` accessors added to `LeviathanDrawer`, `FeederDrawer`, `DrillerDraw`, `EnvoyDraw`.
  - Death code rewired in `Leviathan.cs` (carcass laid at tick 300 of dying, heart inside), `Feeder.cs`,
    `FeederLoot.cs`, `Driller.cs`, `Envoy.cs`. Letters point at the carcass. `Tsunami.cs` leaves carcasses alone.
  - Defs in `Source/staged/files/Defs/Carcass.xml` (needs the new DLL): four carcasses, four sashimi.
  - Art: `Textures/OpenSeas/Sashimi/*.png`, `Textures/OpenSeas/Carcass/Carve.png`, made in the cloud by
    `Source/AudioGen/cloud/SashimiArt.py` (Pillow; PowerShell is not available there).
  - To check locally: run `Source/staged/install.ps1` after building; kill each of the four (dev tools) and see
    the carcass appear where it died, in its skin, the right way round (head end, Feeder hammer, Driller saw);
    the letter jumps to it; Carve gizmo sends a colonist and after the long job the loot and sashimi appear;
    deconstruct and destroying it give the same; a tsunami and item drift leave it alone; save and load with a
    carcass on the map; sashimi can be eaten, cooked as meat, and rots.

- **Part 2 round 2b, the Beachcomber, God and Mother Carey.**
  - `Carcass.cs`: quad-type specs for `Crab` (his back's skin, by `variant`) and `God` (his shell at 0.4 scale).
  - `CrabFight.cs`/`CrabLoot.cs`: the Beachcomber's remains go into `OS_Carcass_Crab`; if he died in his shell the
    separate cast-shell building is not left (its 60 chitin is in the carcass), the hoard is still scattered.
  - `GodItems.cs DropLoot`: God leaves `OS_Carcass_God` (labelled "God's shell") with his loot in it. The old
    letter said there was no body; it now says the shell is left.
  - `CareyLoot.cs`: Mother Carey's existing body no longer expires after fifteen days, and gives
    `OS_Sashimi_Gull` when taken apart. `Defs/CareyLoot.xml` description updated (text only).
  - To check locally: as round 2a for the Beachcomber (both in and out of his shell) and God (first and second
    death); the crab carcass faces the way he faced; Mother Carey's body stays past fifteen days and gives sashimi.

- **Part 3 round 3a, ingredients, dishes and quality** (new `Source/Cooking.cs`, `Main.cs` registers the patch).
  - `FishTiers`: every fish from any mod (Fish_*, anything a biome lists as a catch, anything in a fish category)
    plus the sashimi, ranked common/fine/rare/legendary by price; freshness from rot progress.
  - Twelve dishes with `CompQuality` and `CompDish`: nigiri, sashimi platter, grilled fish, fish stew, tempura,
    and seven signature leviathan dishes. Recipes take any fish (added to the recipe filters at startup).
  - Quality: cook's skill, then moved by tier and freshness and capped by tier (postfix on
    `GenRecipe.MakeRecipeProducts`). Quality sets a mood thought (`OS_AteDish`, `OS_AteSignatureDish`),
    nutrition and price (`StatPart_DishQuality` added to MarketValue and Nutrition at startup).
  - New workbench `OS_SushiCounter`. Defs in `Source/staged/files/Defs/Cooking.xml`; art in
    `Textures/OpenSeas/Cooking` from `Source/AudioGen/cloud/CookingArt.py`.
  - To check locally: the log line "[Open Seas] cooking: N kinds of fish ..." lists sensible counts; the counter
    can be built and its bills list all twelve recipes; stoves list grilled fish, stew and tempura; any fish is
    accepted; a dish gets a quality and it changes with fish tier and freshness; eating gives the thought;
    price and nutrition change with quality (check the stat explanation); dishes of different quality do not
    stack together; the vanilla quality price factor on top of mine is not absurd (I could not check the IL).

- **Part 3 round 3b, the sushi bar** (new `Source/SushiBar.cs`; defs appended to `Source/staged/files/Defs/Cooking.xml`).
  - `Building_SushiBar` (`OS_SushiBar`, 3x1): host behind it (interaction cell), three seats in front. Stock is
    every unforbidden dish within 6.9 cells. Buttons: Open (toggle) and Pick a host (menu of colonists).
  - `BarMap` (map component) runs each bar every 250 ticks: in opening hours (10h to 22h), with stock and a host
    who is up, visitors (any non-hostile humanlike of another faction that belongs to a lord: guests, traders,
    caravans) are given `OS_DineAtBar`; the host is given `OS_TendBar`.
  - A diner waits up to 2000 ticks, is served after 150 ticks of the host being within 2.9 cells of his cell,
    eats for 450, then pays: the dish's market value x (1.1 to 2.0 by reputation), plus a tip by stars.
  - Review, 1 to 5 stars: quality, wait, host's Social (8, 14), room impressiveness (indoors only), signature
    dish. Reviews move reputation 0 to 100. Unserved diners walk out with one star.
  - Diner parties: from a small reputation up, the game's own `VisitorGroup` incident is called every 1.1 to 3.2
    days (by reputation) if no guests are on the map.
  - Special requests from reputation 15: a named dish at a named quality within six days, reward on top of the
    price; the first diner seated while one is in stock takes it. A lapsed request costs 2 reputation.
  - Art: `SushiBar.png`, `BarOpen.png`, `BarHost.png` from `Source/AudioGen/cloud/SushiBarArt.py`.
  - To check locally: the bar can be built and rotated, and the seat cells (yellow edges) are on the side away
    from the host; pick a host, put dishes on a shelf in the ring; when visitors or a trader caravan are on the
    map they sit, the host walks over, a dish leaves the stock, silver appears by the host's cell and the text
    mote shows stars and silver; the diner goes back to what the visit was doing afterwards (traders still
    trade, visitors still leave); closing the bar or removing the host makes seated diners walk out; inspect
    string numbers; dev: set reputation high and wait for a request letter and a diner party; save and load
    with a diner seated; no errors with a mod such as Hospitality.

- **Part 3 round 3c, progression and selling** (new `Source/BarProgress.cs`, edits in `SushiBar.cs`, `Main.cs`).
  - `BarWorld` (game component) counts plates served by all bars. `OS_Dish_Make_Chirashi` opens at 10 plates and
    `OS_Dish_Make_Omakase` at 30 (postfix on `RecipeDef.AvailableNow`), with a letter. Signature dishes stay
    gated by needing their leviathan's sashimi.
  - Research `OS_FineDining` (600) opens three pieces of furniture: `OS_BarStool` (any sittable thing on a seat
    cell: patience x1.5, short waits forgiven), `OS_BarLantern` (within 5.9 cells: +0.5 stars), `OS_FishTank`
    (storage for fish only, narrowed at startup by `BarSetup`; fish in it never age; within 5.9 cells of a bar
    diners pay x1.15).
  - Selling: postfix on `TraderKindDef.WillTrade` so every trader buys `OS_Dish_*`.
  - Seat cells now only need to be walkable (a stool is not "standable").
  - To check locally: the two recipes are absent from the counter's bill list until 10 and 30 plates, then a
    letter comes and they appear; the research shows in the tree without overlapping another project
    (`researchViewX/Y` are a guess) and unlocks the three buildings; a diner walks onto a stool and sits; the
    tank's storage tab lists fish only and fish in it stay at full freshness; every trader lists dishes in the
    sell column; the log's patch notes list the two "sushi bar:" lines.

- **Part 5 round 5a, the Driller, scrappy and old** (`Source/DrillerArt.cs`, `DrillerDraw.cs`, description text).
  - Body: dulled, blotched, pitted hide; six patches of pale regrown skin with ridged edges; healed gashes and a
    three-claw rake; crusts of big barnacles with coral; five broken teeth and three rusted harpoons with rope in
    its back; fins torn differently each side (`Tear`); frayed fin webs; silt in the folds; one cloudy eye with a
    scar through it; a fifth of its pores dead and a quarter dim; second dorsal fin shortened, a bite in the first.
  - Saw: chipped edges, tip snapped at a slant, rust streaks, pits, four cracks grown over, a collar of new bone
    where it once broke, wedged stones, barnacles at the root, one feeler bitten short.
  - Teeth: the strip is now eight mismatched places over `TeethPeriod` (4) cells: long, short, missing, rusted
    black, a stump, regrown white and crooked, short, chipped.
  - Drawer: the chain runs in surges and catches and jumps (smooth only flat out); gill slits flutter; flakes
    and silt puffs are shed from the flanks (drawn only, Unity's random numbers); the cloudy eye is dim.
  - Checked in the cloud by rendering the textures (see the tooling note). Not checked: anything in `DrillerDraw`.
  - To check locally: build; summon the Driller; body, saw and teeth look as described and the teeth still sit
    on the blade's edge; the cloudy eye's dim glow is on the same side as the cloudy eye in the texture; gill
    slits sit on the painted gills and follow the body's sway; specks appear at the flanks and do not flood the
    screen at charge speed; the chain's stutter reads as grinding, not as lag; its carcass still draws.

- **Part 5 round 5b, the King of Herrings, regal** (`Source/EnvoyArt.cs`, `EnvoyDraw.cs`).
  - Body (192x2048): mirror scales, lapis back with gold flecks, oil-colour edges, a second row of small flank
    lights, and a crown on the brow (chased gold band, red stone, five gold points with lit beads).
  - Rays repainted (48x256): a red spine, a translucent ribbed web, a flag paling to gold; `rayGlow` is the
    lit parts only. Oars the same, longer and wider.
  - Three overlay strips (`sheen`, `iris`, `pulse`, 48x256 each, tiling along the body) drawn on a new
    `hullMesh` that follows the hull's width, as `MoteGlow` with `mainTextureScale`/`Offset`: sheen slides
    with its swimming, iris creeps the other way, pulses run head to tail along the flank lights.
  - Crest: nine rays rooted on the crown, each with its own ripple speed and wavelength, with the glow pass.
  - Phases: body tint (blue at 2, blood at 3), iris stronger, pulse colour and speed (pale blue 0.11, violet
    0.34, red 0.8 strips a second), crest never flatter than 0.2 per phase and 14% longer per phase.
  - Checked in the cloud by rendering the textures. Not checked: anything in `EnvoyDraw`.
  - To check locally: build; it looks as described at peace; the overlays sit inside the hull and do not
    show as a rectangle (if they do, the MoteGlow shader ignores texture scale: tell the next run); pulses run
    head to tail; damage it past 66% and 33% and the look changes each time; the crest rays spring from the
    crown and do not cross the head; its carcass still draws; frame rate with it on screen.

- **Part 6 round 1, diner types** (`Source/SushiBar.cs`, new static class `Diners`).
  - Taste (anything 25%, raw 27%, fried 14%, grilled 14%, stew 12%, grand 8%) and purse (pauper 22%, ordinary
    56%, wealthy 20%, magnate 2%; a caravan's trader is at least wealthy), both hashed from the pawn's id, so
    the same every visit and nothing to save.
  - `Serve`: a dish to their taste if stocked; paupers take the cheapest, wealthy and magnates the dearest.
  - `Finished`: +0.5 stars for a match, -0.5 for a miss; price x0.6/1/1.5/2.4 and tip x0.5/1/1.25/2 by purse.
  - `BarMap.PickGuest` weights guests by purse and reputation. Taste and purse show as a text mote on
    sitting and as "At the bar:" lines in the inspect string.
  - To check locally: a diner sitting shows "wants ..., ..." over their head; stock only stew and see the
    reviews of non-stew diners say "though they wanted ..."; a pauper takes the cheapest dish; the same
    visitor shows the same taste on a second visit.

- **Part 6 round 2, the menu board** (`Source/SushiBar.cs`: fields `markup`, `offMenu`, `Dialog_BarMenu`).
  - Menu button on the bar opens a window: a markup slider (70% to 200%, steps of 5) and a tick per dish with
    its style and how many are in reach. Off-menu dishes are left out of `Stock()`.
  - `MarkupStars`: above 125% -0.5 stars, above 160% -1 (paupers 20 points sooner, magnates never), 85% or
    less +0.5. Price is multiplied by the markup.
  - Icon `Textures/OpenSeas/Cooking/BarMenu.png` (script appended to `SushiBarArt.py`).
  - To check locally: the window opens and scrolls; the slider and ticks hold after closing and after a
    save and load; a dish taken off is not served; reviews mention "dear at the price" above 125%.

- **Part 6 round 3, fish of the day** (`Source/Cooking.cs`, `BarProgress.cs`, `SushiBar.cs`).
  - `CompDish.fish`: the fish most of a dish was made of, set in `Dishes.Judge`, saved, kept on split, and
    dishes of different fish do not stack (`AllowStackWith`). Shown on the dish's inspect line.
  - `BarWorld.fishOfDay`/`fishDay`: picked each day while a home map has a bar (never sashimi, common fish
    three times as likely as rare), with a message. `BarProgress.IsFishOfDay`.
  - A diner served a dish of that fish: +0.5 stars, tip doubled. `Serve` and `Finished` carry the fish.
  - To check locally: a new dish says "Made of ..."; two dishes of different fish do not merge on a shelf
    (and shelves do not fill with one-plate stacks to an annoying degree: if they do, say so); the message
    comes each morning once a bar exists; a dish of the day's fish gets the review line and a bigger tip;
    dishes cooked before this update still serve and stack with each other.

- **Part 6 round 4, regulars** (`Source/BarProgress.cs`: `BarWorld.regulars`, static class `Regulars`; hooks in `SushiBar.cs`).
  - A five-star diner has a 50% chance to become a regular (six at most). They are added to the world's
    forcefully kept pawns (found by reflection: property `ForcefullyKeptPawns`, else field
    `pawnsForcefullyKeptAsWorldPawns`).
  - `Regulars.Arrive` (a 25% chance each bar tick while open with stock): a regular who is a world pawn, two
    days since last seen, is spawned beside a visiting guest of their own faction and added to that guest's lord.
  - A regular: +0.5 stars, tip x1.5; four stars or more brings the next diner party within half a day; two
    stars or fewer, or a walkout, and they stop being a regular.
  - Inspect string lists regulars and marks one at the bar.
  - To check locally (this round leans on game internals more than most): a five-star diner sometimes gives the
    "new regular" message; after they leave the map they still exist (dev: world pawns list); when their
    faction next visits they walk in with the party, dine, and LEAVE with the party; no errors when the
    party's lord ends; a regular whose faction turns hostile is dropped; save and load with regulars both on
    the map and off it.

- **Part 6 round 5, the critic** (`Source/BarProgress.cs`: `BarWorld.critic`/`nextCritic`/`plaques`, static class `Critic`; hooks in `SushiBar.cs`).
  - From reputation 60, every 10 to 15 days (first one 4 to 8 days after a bar first ticks) one visiting guest
    is named the critic by letter. `Critic.Tick` hands them to the bar, which seats them first.
  - `Review` now takes a weight; the critic's review and walkout count five times. `Critic.Verdict` sends a
    letter by stars; at 4.5 or more it drops a minified `OS_CriticPlaque` at the bar.
  - `Critic.PlaquesNear`: each plaque within 5.9 cells of a bar adds 10% to every plate's price, up to three.
  - A critic who leaves the map unseated costs 3 reputation.
  - Def `OS_CriticPlaque` appended to `Source/staged/files/Defs/Cooking.xml`; art `CriticPlaque.png`.
  - To check locally: dev: set a bar's reputation to 60+, wait for visitors and the letter; the critic is
    seated first; the review letter matches the stars; the plaque appears minified, can be installed, and
    raises prices (compare silver per plate with and without); the critic leaving unfed gives the message.

- **Part 6 round 6, sake** (`Source/SushiBar.cs`: `Sake()`, `pourSake`; defs appended to `Source/staged/files/Defs/Cooking.xml`).
  - `OS_Sake` (a drug def modelled on beer from memory: AlcoholHigh, AlcoholTolerance, CompProperties_Drug)
    and recipe `OS_BrewSake` at the Brewery: 10 rice, 5 bottles, no fermenting.
  - In `Finished`: if the bar pours sake and a bottle is in the stock ring, one is used (paupers 40% of the
    time): price + twice the bottle's worth, tip x1.33, and a 1 in 12 chance of a scene (-0.5 stars).
  - A tick box on the menu window turns pouring off. Art `Sake.png`.
  - To check locally: NO RED ERRORS on load from the sake def (it was written without the game's beer def to
    hand: if `Ingest_Beer`, `Recipe_Brewing`, `DrugBase` or a field name is wrong, tell the next run the error
    text); the Brewery lists "brew sake"; colonists drink it as beer; a diner with sake in reach pays more
    and the review says "with sake"; the menu tick box stops it.

- **Part 6 round 7, the ledger** (`Source/SushiBar.cs`: `Dialog_BarLedger`, `Sold`, saved lists on the bar).
  - Ledger button opens a scrolling window: takings for the last ten days (`dayTakings`, rolled in `Pay`),
    plates sold per dish (`soldDefs`/`soldCounts`), tastes asked and unmet (`tasteAsked`/`tasteUnmet`, with a
    hint when a third or more went without), and the last twenty reviews (`lastReviews` now keeps 20).
  - Icon `BarLedger.png`.
  - To check locally: the window opens, scrolls to the end, and its numbers match what was served; a bar from
    an older save opens it without error (new lists start empty); numbers survive save and load.

- **Part 6 round 8, live fish** (`Source/Cooking.cs`: `FishTiers.Live`, `LiveRot`, `CompDish.live`; `BarProgress.KeepTanks`).
  - A tank now holds a fish's rot progress at -3000 (it was held at 0). `FishTiers.Live` is rot below -1, so a
    fish is live in the tank and for about 3000 ticks at room temperature after leaving it (frozen: for good).
  - `Dishes.Judge`: a dish whose fish were all live gets +1 quality step before the tier cap; `CompDish.live`
    is saved and the inspect line says "Made of live ...". The tank's description says so.
  - To check locally: a fish in the tank shows a spoil time slightly over its full time and no errors (its
    rot progress is negative: watch for odd inspect text); cook from the tank and the dish says "live" and is
    usually a step better than the same cook makes from a shelf; sashimi dishes are unaffected.

- **Part 6 round 9, order tickets** (`Source/SushiBar.cs`: `BarMap.MapComponentUpdate`, `DrawTickets`).
  - Over each seated, unserved diner: a ticket icon for their taste (six textures `Ticket_*.png`, drawn with
    `ShaderDatabase.MetaOverlay`) and a patience bar (solid colour quads; green, yellow under half, red under
    a quarter). `BarMap` keeps its list of bars from the last tick so nothing is searched per frame.
  - To check locally: tickets appear over waiting diners only, sit above the head and do not hide the pawn;
    the bar runs down and the diner walks out as it empties; nothing is drawn for a map not on screen; frame
    rate is unchanged.

- **Part 6 round 10, wasabi and soy** (`Source/SushiBar.cs`: `Condiments`, `InReach`, `setCondiments`, the
  block in `Finished`; defs at the foot of `Source/staged/files/Defs/Cooking.xml`).
  - Two crops, `OS_Plant_Wasabi` (9 days, sowing skill 6, yield 4) and `OS_Plant_Soy` (5 days, yield 8), both
    behind Fine dining; harvests `OS_WasabiRoot` and `OS_Soybeans` (plain resources, not food); recipe
    `OS_MakeCondimentSets` at the sushi counter (4 roots + 8 beans = 4 `OS_CondimentSet`).
  - A set in the stock ring goes out with each raw-style dish: +0.5 stars, charged at twice its worth, noted
    in the review. A menu checkbox turns it off.
  - The plant defs are written from memory of the game's rice and cotton plants. To check locally: no red
    errors on load (above all `PlantMatter`, `Manufactured`, `sowResearchPrerequisites`, `purpose`); both
    crops appear in a growing zone's plant list after the research and not before; they grow, look right at
    all sizes (two looks each, no immature texture) and harvest to the right items; the recipe shows at the
    counter; a nigiri served with a set in reach says "with wasabi and soy" and uses one set; a grilled
    fish does not.

- **Part 6 round 11, the banquet** (`Source/SushiBar.cs`: `Banquet`, `AcceptBanquet`, `DeclineBanquet`,
  `BeginBanquet`, `EndBanquet`, `BanquetOwed`, `Invite`; icons `BanquetYes.png`, `BanquetNo.png`).
  - At reputation 40 or more, every week or two, a letter offers a banquet: three styles (a grand course is
    possible from reputation 70), 2 plates of each (3 from reputation 75), a fee of about 400 + 12 x
    reputation. Accept and Decline buttons appear on the bar for two days.
  - Accepted, it starts at 18h on the second evening after. A visitor group is called; every free seat is
    filled each bar tick; guests may eat again and again; `Serve` picks the course most still owed; tastes are
    ignored (a plate that is not an owed course loses half a star). Critics, regulars and ordinary parties stay
    away meanwhile.
  - It ends when all courses are served or at closing. Success (all courses, mean of the evening's stars 4 or
    more, walkouts counted as 1 or 2 stars): the fee and +10 reputation. Failure: -15 reputation.
  - To check locally: the offer letter and the two buttons; the inspect pane's lines at each stage; the
    party arrives at 18h on the right day; guests keep sitting down until the courses are done; the success
    and failure letters; a save and load in the middle of each stage; that an evening with too few visitors
    can still be finished (guests re-dining should cover it); nothing odd if the bar is shut or has no host
    on the night (it should simply fail).

- **Part 6 round 12, leftover scraps** (`Source/Cooking.cs`: `Cooking.Scraps`, `ScrapsName`, the end of
  `MakeProducts_Post`; defs at the foot of `Source/staged/files/Defs/Cooking.xml`).
  - Any recipe that makes a dish also yields `OS_FishScraps` when its best fish is fine or better: 1 for
    fine, 2 for rare, 3 for legendary. Scraps are raw food (bad raw, rot in a day and a half), are left out of
    the fish tiers so they cannot be cooked into a dish or kept in a tank, and count as bait for the Gull
    because `CareyLoot.IsBait` matches "Fish" in the def name.
  - `OS_MakeStaffMeal` (stoves, campfire, sushi counter): 4 scraps + a little raw plant food = one
    `OS_StaffMeal`, a simple meal with no dish comp, so no bar sells it.
  - To check locally: no red errors on load (`OS_FishScraps` overrides its parent's comps with
    `Inherit="False"`); cooking a dish of fine fish drops scraps beside the dish and of common fish drops
    none; scraps are not offered as an ingredient in dish bills or accepted by the fish tank; the staff meal
    recipe shows and works; colonists eat staff meals as simple meals.

- **Part 6 round 13, bar sounds** (`Source/SushiBar.cs`: `Sound`, called from `Pay`, `Seat`, `BeginBanquet`;
  `Source/AudioGen/cloud/BarAudio.py`; `Sounds/OpenSeas/Bar/*.wav`; three SoundDefs at the foot of
  `Source/staged/files/Defs/Cooking.xml`).
  - `OS_Bar_Coins` (three takes) when silver lands, `OS_Bar_Bell` (two) when a diner sits, `OS_Bar_Gong`
    when the critic sits and when a banquet begins. Positional, from the bar's cell. Sounds can be made in
    the cloud with Python's `wave` module alone (32 kHz, 16 bit, stereo, as the mod's others); they cannot
    be listened to here, so their levels are guesses.
  - The art polish half of this idea was not done; it stays in the backlog.
  - To check locally: each sound plays at the right moment and from the bar (quieter when the camera is far
    off); none is too loud or harsh over the game's own sound (volumes are in the defs: 38-46, 30-36,
    60-66); the coins do not become tiresome on a busy evening (if so, lower `maxVoices` or the volume).

- **Part 6 round 14, happy hour** (`Source/SushiBar.cs`: `happyStart`, `happyLength`, `happyMarkup`,
  `HappyNow`, `PriceNow`; three sliders on `Dialog_BarMenu`).
  - A stretch of 1 to 4 hours inside opening hours with its own price (50% to 100%). While it runs that
    price replaces the menu's (for the charge and for the review's view of the price), and the chance of a
    free seat filling is half as much again. Off by default; none during a banquet.
  - To check locally: the three sliders on the menu (length 0 hides the other two); the inspect pane's
    happy-hour line, and "HAPPY HOUR now" in the hours set; plates served then are charged at its price
    and reviews say "a bargain at happy hour" at 85% or less; old saves load with it off.

- **Part 6 round 15, dish of the house** (`Source/SushiBar.cs`: `house`, `houseStreak`, `houseDay`,
  `HouseFactor`, `SetHouse`, `HouseCheck`; a button on `Dialog_BarMenu`; a line on the ledger and inspect pane).
  - One dish per bar; each plate of it served adds 1 to a streak (to 25), and the plate's price is lifted
    2% a step (the lift is applied before the step is added). Once each day, at the first tended bar tick
    in opening hours, the streak is halved if none is in stock. Changing the dish resets the streak.
  - To check locally: the button and its float menu on the menu window (the window got taller: check that
    it still scrolls to the last dish); streak grows and the price with it; the halving message on a day
    without the dish; save and load keep the dish and streak.

- **Part 6 round 16, catch board** (`Source/CatchBoard.cs`: `Building_CatchBoard`, `Dialog_CatchBoard`; def
  `OS_CatchBoard` at the foot of the staged Cooking.xml, in Furniture, 25 wood, no research; art
  `CatchBoard.png`, `CatchBoardRead.png`).
  - Inspect pane: fish of the day and the count of fish in store by tier. Read button: a window listing the
    fish of the day and whether any is in store, each tier's kinds with counts and how many are live, and
    each bar's request, banquet (offered, booked or under way with progress) and dish of the house. The
    window re-reads the map every 120 ticks. Fogged things are not counted.
  - To check locally: it can be built from Furniture; the counts match the stores (try fish in a tank for
    "live"); the window updates while open and closes if the board is destroyed; the inspect pane does not
    slow the game on a map with a great many fish stacks.

- **Part 6 round 17, named dishes** (`Source/Cooking.cs`: `CompDish.name`, `TransformLabel`, `Dishes.Name`,
  the end of `Dishes.Judge`; `Source/SushiBar.cs`: `lastName`, the eight-argument `Finished`, the dine job's
  `dishName`; `Source/BarProgress.cs`: `BarWorld.famed`, `Fame`).
  - A dish judged masterwork or better gets a name from two word lists ("The Quiet Tide", "Nine Lanterns").
    The name shows in its label and inspect text, is saved, follows a split, and keeps it from stacking
    with any dish of another name (so named dishes mostly lie singly). The cook is not in the name: the
    judging hook does not receive the cook.
  - A bar serving a name not among the last thirty served gains 2 reputation, with a message, and every
    review of a named plate quotes the name.
  - To check locally: a masterwork dish shows its name on the map label and inspect pane; named dishes do
    not merge into one stack; the review and message quote the name; reputation moves once per name; an
    old save's dishes load unnamed without errors.

- **Part 6 round 18, the regular's usual** (`Source/BarProgress.cs`: `BarWorld.regularUsual`,
  `Regulars.Usual`, the four-argument `Regulars.Reviewed`; `Source/SushiBar.cs`: `Serve`, `Finished`, `Seat`).
  - The dish of the five-star review that makes a regular is their usual (kept as a def name beside the
    regulars list; a regular from an older save gets theirs from their next review of 4.5 stars or more).
    A regular takes it whenever it is in stock (not at a banquet), and it adds half a star and a quarter to
    the tip. It shows in the Regulars line, in the "new regular" message and over their head on sitting.
    The fish it was made of is not remembered, only the dish.
  - To check locally: a new regular's message names the dish; next visit they take it over a dearer plate;
    the review says "and given their usual"; a save from before this round loads with its regulars intact
    and no usuals; losing a regular (a review of 2 or less) leaves the lists in step (no errors after).

- **Part 6 round 19, the rival's diner** (`Source/BarProgress.cs`: `Rival`, `BarWorld.rival`, `nextRival`;
  `Source/SushiBar.cs`: `Seat`, `Finished`, `Walkout`, `ShowTheDoor`, the gizmo and inspect line; icon
  `BarDoor.png`).
  - From reputation 60, when the timer is due (first after 6 to 10 days, then every 12 to 18), each diner
    who sits has a 3 in 10 chance of being the rival's (never the critic, a regular, or at a banquet). Their
    review is 1 star with weight 3, and a message says who they were afterwards.
  - While they sit unserved, a host with Social 8 at their post spots them: the inspect pane says so and a
    "Show <name> the door" button appears. It ends their meal with no review, +3 reputation.
  - To check locally: with dev mode set reputation high and wait, or lower the timer; the inspect line and
    button appear only with a skilled host at the bar and vanish once the plate is served; the button sends
    the diner off without an error and they are not seated again at once; the one-star review moves
    reputation three times as far as an ordinary one.

- **Part 6 round 20, the seasonal menu** (`Source/BarProgress.cs`: `SeasonStyle`, `SeasonLine`;
  `Source/SushiBar.cs`: `seasonStyle`, lines in `BarTick`, `Finished`, the inspect pane and menu;
  `Source/CatchBoard.cs`).
  - Spring grilled, summer raw, fall fried, winter stew (the season is read by its name, so permanent
    summer and winter count). A dish of that style gains half a star (", in season"). Shown on the bar's
    pane, the menu window and the catch board; a message at each change while the bar is open.
  - To check locally: the "In season" line is right for the map's season and hemisphere; the review says
    "in season" for a matching dish only; the message appears once when the season turns (dev mode: skip
    days); no message on first load of an old save.

- **Part 6 round 21, tea** (`Source/SushiBar.cs`: `Tea`, `pourTea`, the drink block in `Finished`, a menu
  checkbox; defs `OS_Plant_Tea`, `OS_TeaLeaves`, `OS_TeaPot`, `OS_BrewTea` at the foot of the staged
  Cooking.xml; art `TeaPlant/`, `TeaLeaves.png`, `TeaPot.png`).
  - Tea bush (6 days, yield 8, behind Fine dining); 8 leaves brew 2 pots at a stove or the sushi counter.
    The pot is a plain item, not a drink colonists can take. A pot in the stock ring is poured for a pauper
    always, and for others when there is no sake or half the time: charged at twice its worth, tip x1.15.
    A diner has tea or sake, never both.
  - To check locally: no red errors on load; the bush sows after the research and harvests leaves; the
    recipe shows at stoves and the counter; reviews say "with a pot of tea" and a pot is used; with both
    tea and sake in reach, paupers take tea and the rest are split.

- **Part 6 round 22, the tab** (`Source/BarProgress.cs`: `BarWorld.regularTab`, `Regulars.Tab`, `AddTab`,
  `TabTotal`; `Source/SushiBar.cs`: `runTabs`, the payment block in `Finished`, a menu checkbox, lines on the
  inspect pane and ledger).
  - Off by default. With it on, a regular's plate (not a request, not at a banquet) goes on their tab; at
    their next meal they pay off what they owed before, x1.2 if that meal is 4 stars or more, and the new
    plate goes on the tab. A lost regular's tab is never paid (a message says how much). Tabs belong to
    the regular, not to one bar: any bar with tabs on collects.
  - To check locally: with tabs on, a regular's mote says "on the tab" and no silver drops; next visit a
    payment drops with "settled"; the totals on the pane and ledger match; turning tabs off leaves old
    tabs owed but never collected (known: they are only settled while tabs are on).

- **Part 6 round 23, reviews with a voice** (`Source/SushiBar.cs`: `Diners.Voice` and its phrase tables;
  called from `Finished` and `Walkout`).
  - Every review line ends with a quoted sentence: about forty phrases in five bands (walked out, bad,
    middling, good, the best), with a few for paupers, magnates and a dear price. Nothing else changes.
  - To check locally: the ledger's reviews and the "Last review" line on the pane end in a quote that fits
    the stars; long lines still wrap inside the ledger window and do not overrun the inspect pane.

- **Part 6 round 24, the bar's name** (`Source/SushiBar.cs`: `barName`, the `Label` override, the Rename
  gizmo, `Dialog_NameBar`; icon `BarName.png`).
  - A Rename button opens a small window with a text field (40 characters, empty for none). The name
    replaces the building's label everywhere, since letters, reviews, the ledger and the catch board all
    use `Label`.
  - To check locally: the window opens, takes typing (the game is paused while it is open) and OK saves;
    the name shows on the inspect pane title, in a review message and on the ledger's heading; it survives
    save and load; clearing it restores "sushi bar".

- **Part 6 round 25, the tank on show** (`Source/BarProgress.cs`: `TankFish`; `Source/SushiBar.cs`: the
  block in `Seat`, `PointedAt`, `DishOf`, lines in `Serve` and `Finished`, `JobDriver_DineAtBar.pointed`).
  - One diner in four seated at a bar with fish in a tank within reach points at one kind. Until three
    quarters of their patience is gone the host does not serve them unless a dish made of that fish is in
    the stock (looked for every 60 ticks); such a dish is the one they get, for a whole star. After that
    they eat as usual. Known: the "long wait" half-star can still be taken off a diner who waited for
    their fish, so the net is often half a star.
  - To check locally: the mote and the pane say what was pointed at; cooking a dish of that fish while
    they wait gets it served to them at once with the review line; with no such dish they are served
    late but do not walk out; not at a banquet.

- **Part 6 round 26, the ice box** (`Source/BarProgress.cs`: `KeepIce`, `IceFactor`, `BarSetup.Fill`; called
  from `BarMap.MapComponentTick`; def `OS_IceBox` at the foot of the staged Cooking.xml; art `IceBox.png`).
  - A 2x1 unpowered store (50 wood, Furniture, no research, three stacks a cell) that takes fish,
    leviathan flesh and trimmings. Every 250 ticks half of the rot the cell's temperature would have added
    is taken off whatever lies in it (using `GenTemperature.RotRateAtTemperature`), so things in it rot at
    half pace. Live fish are left alone.
  - To check locally: it builds and its storage tab lists only fish; a fish in it shows the same "days
    until rot" text as outside (the game's own text does not know about the box) but lasts twice as long
    by the clock; nothing odd in a freezing room (rate 0: untouched).

- **Part 6 round 27, cook to order** (`Source/SushiBar.cs`: `Unmet`, `CookToOrder`, `RecipeFor`, the gizmo;
  icon `BarOrder.png`).
  - The button is on the bar (not on the ticket) while a seated, unserved diner wants a style the stock
    lacks. For each such diner it finds the nearest colonist work table with an available recipe for a
    dish of that style that is on the menu (the plainest at that table), adds 1 to an existing
    count-mode bill for it or makes a new "do 1 time" bill, and moves the bill to the top. Not at a
    banquet. A finished one-off bill is left on the table at 0, as the game leaves them.
  - To check locally: the button appears and vanishes at the right times; the bill lands at the top of the
    right table and a cook takes it; pressing it twice for the same diner adds a second (it does not
    know what is already ordered); locked recipes (chirashi, omakase) are not ordered before they are
    earned; `BillStack.Reorder` and `RecipeDef.MakeNewBill` exist under those names.

- **Part 6 round 28, the queue** (`Source/SushiBar.cs`: `queue`, `queued`, `queueDay`, `QueueTidy`, the
  seating loop at the end of `BarTick`).
  - With every seat taken, a guest who would have sat joins a queue (up to 4) at half the usual chance per
    bar tick. Queuers are walked to within a few cells of the bar (a forced Goto, repeated if they drift
    more than 7 cells off), take free seats before anyone else, and give up after 2500 ticks (-0.5
    reputation, a mote). The first time each day the queue reaches 3, the next visitor party is brought
    forward to within half a day, with a message. No queue at a banquet.
  - To check locally: with three diners seated and more visitors about, people gather near the bar and the
    pane counts them; a freed seat goes to the first of them; visitors forced to walk over do not get
    stuck or break their group's leaving (watch a group whose visit ends while some queue); save and load
    with a queue standing.

- **Part 6 round 29, garnishes** (`Source/SushiBar.cs`: `Side`, `sideDef`, `sideSaid`, the sides block in
  `Finished`; nine defs and three recipes at the foot of the staged Cooking.xml, written by a template so the
  three sets are alike; art in `RadishPlant/`, `CitronPlant/`, `ScallionPlant/` and six item textures).
  - Radish (5 days) for fried dishes, citron (8 days) for grilled, scallion (3 days) for stew: each crop is
    behind Fine dining, harvests to a plain resource, and 4 of it make 4 garnishes at a stove or the
    counter. A garnish in the stock ring goes out with each dish of its style: +0.5 stars, charged at
    twice its worth. Wasabi and soy work as before through the same code. Grand dishes take no side. The
    menu's one "Set out sides" switch governs all four.
  - To check locally: no red errors from the nine new defs; the three crops sow, grow and harvest; the
    three recipes show; a tempura served with grated radish in reach says "with grated radish" and uses
    one; a raw dish still uses a condiment set and not a garnish.

- **Part 6 round 30, bottled soy** (defs `OS_SoySauce`, `OS_BrewSoy`, `OS_MakeCondimentSetsBottled` at the foot
  of the staged Cooking.xml; `Source/BarProgress.cs`: `WillTrade_Post`; art `SoySauce.png`).
  - 20 soybeans brew 5 bottles (slow: 2400 work, Cooking 5) at a brewery or the sushi counter. A bottle is
    worth 9, never rots, and every trader buys it. A second condiment recipe takes 4 wasabi roots and 1
    bottle for 6 sets (the bean recipe is kept). No cask building: it is a bench recipe, not a slow
    ferment.
  - To check locally: both recipes show; traders of every kind list soy sauce to buy from you; the bottled
    condiment recipe is chosen by cooks when bottles are in reach.

- **Part 6 round 31, the apprentice** (`Source/SushiBar.cs`: `apprentice`, `covering`, `Fit`, `StandIn`,
  `PickApprentice`, a gizmo, an inspect line).
  - A second colonist per bar. Each bar tick in opening hours, if the host is not fit (as `HostAvailable`
    judges it) and the apprentice is, the two swap fields (`host` is always whoever is serving) and
    `covering` is set; when the first host is fit again and no one is seated they swap back. The
    apprentice gains 25 Social XP for each plate the host serves while on the map. The bar's hours are
    not changed by having one.
  - To check locally: pick an apprentice, draft or put the host to bed in opening hours and the
    apprentice is called to the bar with a message; undraft and, once seats are empty, the host is back;
    reviews use the Social of whoever served; save and load while covering.

- **Part 6 round 32, banquet extras** (`Source/SushiBar.cs`: `banquetFish`, `banquetDrinks`,
  `banquetFishPlates`, `banquetDry`, `BanquetWishes`, additions to `Banquet`, `BeginBanquet`, `EndBanquet`,
  `Finished` and the inspect pane).
  - With an offer, 4 in 10 (reputation 55+) the magnate names a fish (not a leviathan's, not legendary) and
    4 in 10 (50+) asks for a drink with every plate. Meeting the fish wish (`banquetPer` plates made
    mainly of it) adds half the fee; no plate without sake or tea adds a quarter. Missing a wish costs
    only that. A successful banquet averaging 4.75 stars also leaves gold (fee / 40, 10 to 60).
  - To check locally: the offer letter lists the wishes; the pane counts them during the banquet; the
    success letter says which were met and the fee paid matches; the gold appears by the bar; a banquet
    saved before this round still finishes cleanly.

### Part 6 round 33, reservations
`Source/SushiBar.cs` only (header "RESERVATIONS"). A bar with reputation 20 or more, open, with a host and
"Take bookings" ticked on the menu, may be sent one or two bookings in the morning (from two hours before
opening until 17h) for that evening. From 17h (`BookHour`) to closing the next diners to sit are the ones who
booked: the seating chance is 1 while a booking is open, a party is sent for if nobody is visiting, the diner
is marked `booked` and tips a third more (never less than a small tip), with ", at the seat they had booked"
in the review line. A booking nobody sat down for by closing (or by the next day) is a 1.5 star review each
and a message. No bookings are taken once a banquet is accepted for the day. The ledger line in the idea was
not built: the count is on the bar's inspect pane instead.

To check locally (untested; restart RimWorld after building):
- An old save loads with no errors; "Take bookings" is ticked on the menu of each bar.
- With reputation 20+, some mornings give "A seat is booked at ... for this evening, from 17h"; the inspect
  pane shows "Booked for this evening (from 17h): N".
- From 17h a visitor is seated at once, the count drops, and their review line ends "at the seat they had
  booked" with a bigger tip. With no visitors on the map a party arrives soon after 17h.
- Close the bar or take the host away for the evening: at closing a 1.5 star review per booking and the
  "not honoured" message, and the reputation drops.
- Accept a banquet: no booking message that morning.

### Part 6 round 34, the host's patter
`Source/SushiBar.cs` only (header "THE HOST'S PATTER"). In `Finished`: a host with the Kind trait gives half
the diners half a star (", with a kind word from the host"); an Abrasive host costs half of them half a star
(", though the host was sharp with them"); the Beauty trait adds a tenth to tips per degree (ugly hosts lose
nothing); a passion for Social adds a tenth, a burning one a fifth. Traits are looked up by def name ("Kind",
"Abrasive", "Beauty") so a missing one does nothing. The bar keeps `hostServed`/`hostTimes` for `patterHost`:
after three servings to the same regular the host knows them (a message says so); from then that regular's
waits count half, the review says "given their usual before they asked", and the usual's tip bonus is 1.5
instead of 1.25. A new host starts from nothing; while the apprentice stands in, nothing is counted or known
and the host's memory waits. The inspect pane has a "Host's manner:" line.

To check locally (untested; restart RimWorld after building):
- An old save loads with no errors.
- Make a Kind colonist the host: about half the reviews carry "with a kind word from the host" and the
  inspect pane reads "Host's manner: kind (...)". Same with Abrasive, Beautiful/Pretty and a Social passion.
- Serve one regular three times with the same host: the "knows ... by now" message, then "given their usual
  before they asked" when their usual is served, and "knows 1 regular" on the inspect pane.
- Change the host: the line goes. Let the apprentice stand in and back: the host still knows them after.
- Trait def names ("Kind", "Abrasive", "Beauty") were written from memory: if a line never shows, check them.

### Part 6 round 35, fish stock
`Source/staged/files/Defs/Cooking.xml`: `OS_FishStock` (a pot, rots in 5 days, sells for 7), `OS_SimmerStock`
(ten trimmings make two pots, at a stove or campfire, Cooking 4) and `OS_Dish_Make_FishStewStock` (the stew
recipe plus one pot of stock). `Source/Cooking.cs`: `Cooking.StockName`, and `Dishes.Judge` lifts a dish with
stock among its ingredients one quality step after the fish's own cap (so a common fish can go one above its
cap this way, up to legendary). Art: `Textures/OpenSeas/Cooking/FishStock.png` (`fish_stock()` in
SushiBarArt.py). There are no bones in the mod, so stock is made of trimmings only.

To check locally (untested; restart RimWorld after building, and run install.ps1 for the defs):
- No red errors on load for `OS_FishStock`, `OS_SimmerStock`, `OS_Dish_Make_FishStewStock` (the stock is a
  `ResourceBase` item with a rottable comp and `tickerType` Rare, written from memory).
- A stove has "simmer fish stock" and "make fish stew with stock"; ten trimmings give two pots.
- The same cook and fish make a stew one quality step better with stock than without; the pot is used up.
- Stock left out rots away after about five days and keeps in a freezer.

### Part 6 round 36, staff perks
`Source/staged/files/Defs/Cooking.xml`: the staff meal now gives the hediff `OS_FedByTheHouse` (half a day,
CookSpeed +15%) through an `IngestionOutcomeDoer_GiveHediff`, and `OS_FedByTheHouseThought`
(`ThoughtWorker_Hediff`, +4 mood) goes with it. `Source/SushiBar.cs` (header "STAFF PERKS"): `HostFed` and
`ServeTicksNow`: a fed host takes 100 ticks over a plate instead of 150, and "Host's manner:" on the inspect
pane says so. Nobody is told to eat a staff meal before opening: the player sees to that (food restrictions
or just leaving them by the kitchen).

To check locally (untested; restart RimWorld after building, and run install.ps1 for the defs):
- No red errors on load for `OS_FedByTheHouse` and `OS_FedByTheHouseThought` (the hediff, its Disappears
  comp, the CookSpeed offset and the ingestion outcome were written from memory).
- A colonist who eats a staff meal has "fed by the house" on the health tab with time left, +4 mood, and a
  higher cooking speed on the stats card.
- A fed host: the inspect pane reads "Host's manner: fed by the house (serves a third faster)" and plates
  come out visibly quicker. It wears off after half a day.

### Part 6 round 37, the cat at the back door
`Source/SushiBar.cs` only (header "THE CAT AT THE BACK DOOR"). `CatCheck` runs from `BarTick` once a day (after
6h): if the bar is open, "Let a stray cat in" is ticked, the bar has no cat and five or more fish trimmings lie
unroofed within twelve cells, one chance in four that a cat (PawnKindDef "Cat", player faction) is spawned on
the trimmings, five of them vanish, and a letter says so. The bar keeps the cat (`cat`, saved by reference).
While `CatNear` (within twelve cells, alive, on the map) one review in four gets half a star and ", with the
bar's cat asleep by the door". A dead or sold cat frees the place after fifteen days. There is no vermin in the
mod, so the cat keeps nothing clear: it charms diners instead. Inspect pane: "The bar's cat: ...".

To check locally (untested; restart RimWorld after building):
- An old save loads with no errors; "Let a stray cat in" is ticked on each bar's menu.
- Drop 5+ trimmings outdoors near the bar and wait some days: the letter, a tame cat of the colony standing
  there, five trimmings gone. Trimmings under a roof bring nothing.
- With the cat near the bar some reviews carry the cat line; zone the cat far away and they stop ("away").
- Only one cat per bar; kill or sell it and no new one comes for fifteen days.
- `PawnGenerator.GeneratePawn(kind, Faction.OfPlayer)` for an animal and `IntVec3.Roofed(map)` are from memory.

### Part 6 round 38, art polish for the dishes
`Source/AudioGen/cloud/DishPolish.py` (new): paints the five plain dishes and the seven leviathan dishes again
with the functions in CookingArt.py and, before shrinking, lights each one (a lamp from the upper left, a
darker rim, relief between colours, a soft glaze and a shadow under the plate). The twelve PNGs in
`Textures/OpenSeas/Cooking/` are replaced at the same size (256) and the same names, so no def changes. Run
DishPolish.py after CookingArt.py if the dishes are ever repainted. Not done: Chirashi, Omakase, the counter
and the bar's own art (still flat).

To check locally (art only; no build needed, restart RimWorld):
- Nigiri, sashimi platter, grilled fish, fish stew, tempura and the seven signature dishes look shaded, not
  flat, on the ground, on shelves and in the bill menu, and the shadow does not look cut off at the edge.

### Part 6 round 39, bar murmur
`Source/AudioGen/cloud/BarAudio.py`: `murmur()` (seven buzzing voices through wandering resonances, in syllable
and turn rhythm; `Murmur1/2.wav`, 6 s) and `pluck()`/`shamisen()` (a plucked-string phrase, `Shamisen1.wav`),
run from an `if __name__` block at the foot. Defs `OS_Bar_Murmur` and `OS_Bar_Shamisen` in Cooking.xml.
`Source/SushiBar.cs` (header "BAR MURMUR"): `Murmur()` from `BarTick` plays the murmur every 5.5 s of real
time while two or more seats are taken; `Review` plays the shamisen on five stars, at most once in 20 s. The
host calling orders was not built (no way to make a voice say words here).

To check locally (untested; restart RimWorld after building, and run install.ps1 for the defs):
- With two diners seated and the camera near the bar, a low talking sound that carries on without a gap or a
  pile-up at speed 1 and at speed 3, and stops within six seconds of the seats emptying.
- A five-star review plays the shamisen phrase once.
- The sounds were made blind: say if the murmur is too loud (22 to 26), too buzzy or not like voices, and if
  the shamisen sounds like a guitar; the numbers are in BarAudio.py and the two SoundDefs.

### Part 6 round 40, last orders
`Source/SushiBar.cs` only (header "LAST ORDERS"). `LastOrders()` from `BarTick`: at 21:30 (half an hour before
`CloseHour`), once a day (`lastOrdersDay`, saved), an open bar with a host rings `OS_Bar_Bell` and, if anyone
is seated or visiting, says "Last orders at ...". A diner seated while `LastOrdersNow` has `late` set on the
driver (saved); if they finish their dish before the bar shuts the tip is a quarter more (at least a small
one) and the review says ", squeezed in before closing".

To check locally (untested; restart RimWorld after building):
- An old save loads with no errors.
- At 21:30 with visitors about: the bell and the message, once. Shut or hostless bars stay silent.
- A diner seated after 21:30 and served before 22h: the review ends "squeezed in before closing" and the tip
  is bigger; one whose plate comes after 22h gets no bonus.
- `GenLocalDate.DayPercent(Map)` is from memory.

### Part 6 round 41, opening hours
`Source/SushiBar.cs` only (header "OPENING HOURS"). The constants `OpenHour`/`CloseHour` are gone: each bar has
`openHour` (6 to 20) and `closeHour` (at least four hours later, at most 24), saved, default 10 and 22, set by
two sliders at the top of the menu. `HourCrowd`/`HourPrice`: before 12h seats fill a third faster and plates
pay 85%; from 22h seats fill at 0.6 and plates pay 125% (not at a banquet). Bookings need a bar open at 17h
and until 19h or later; banquet offers need one open at 18h and until 20h or later (`BanquetHours`). Happy
hour, last orders, bookings and the banquet all follow the bar's own closing hour. The idea's "richer/poorer
diners" is done through price and crowd, not by changing who comes.

To check locally (untested; restart RimWorld after building):
- An old save loads with 10h to 22h on every bar and behaves as before.
- Set 6h to 14h: diners are seated in the morning, the price paid before noon is lower, last orders ring at
  13:30, no booking message comes, no banquet is offered, and the happy hour slider stays inside the hours.
- Set 14h to 24h: after 22h seats fill slowly and plates pay more; the bar shuts at midnight and diners leave.
- With a banquet already accepted, do not shorten the hours past 18h: the party would find the bar shut (not
  guarded against).

### Part 6 round 42, the set menu
`Source/SushiBar.cs` only (header "THE SET MENU"). Two buttons on the menu pick `setA` and `setB` (saved; "None"
clears both). In `Serve`, a diner with no request, pointed fish, usual or banquet has four chances in ten of
the set when both dishes are in the stock: both plates are used up, `quality` is the worse of the two, `value`
is nine tenths of the two together, and `lastSet` is copied to the driver's `tookSet`. `Finished` then adds
", the set menu with X, judged by the worse plate", the second plate's nutrition and a sale of it in the
ledger. The taste, house dish and fish-of-the-day rules look at the first plate only. `setsSold` is on the
inspect pane.

To check locally (untested; restart RimWorld after building):
- An old save loads with no errors and no set menu.
- Pick two dishes; with both in stock some diners take one of each at once, pay less than the two apart, and
  the review names the set and follows the worse plate's quality. The inspect pane counts sets sold.
- With only one of the two in stock nobody gets the set. A banquet ignores it.
- The second button only shows once a first plate is picked, and neither list offers the other's dish.

### Part 6 round 43, the house signboard
Def `OS_BarSign` in Cooking.xml (a plain Building, 30 wood, Furniture tab), art `BarSign.png` (`bar_sign()` in
SushiBarArt.py). `BarProgress.SignNear`; `Building_SushiBar.SignDraw` multiplies the seating chance by 1.15 plus
0.02 for each step of the house dish's streak when a sign stands within six cells and the bar has a dish of
the house; a line on the inspect pane. `BarMap.DrawSigns` (from `MapComponentUpdate`) draws the house dish's
icon on the panel of each sign (the nearest bar with a house dish within six cells). The idea's "diners with a
taste for that style" was not built: the sign simply fills seats faster.

To check locally (untested; restart RimWorld after building, and run install.ps1 for the defs):
- The signboard is on the Furniture tab and builds; no red errors for `OS_BarSign`.
- By a bar with a dish of the house the panel shows that dish, sitting inside the pale panel (if it is off
  centre or too big, the numbers are 0.13 and 0.38 in `DrawSigns`); change the house dish and it changes;
  with none the panel is empty.
- The bar's inspect pane reads "Signboard: shows the ... (seats fill N% faster)" and N grows with the streak.
- `MaterialPool.MatFrom(new MaterialRequest(def.uiIcon, ShaderDatabase.Transparent))` is modelled on
  GhostShip.cs; `AltitudeLayer.BuildingOnTop` is from memory.

### Part 6 round 44, sold out
`Source/SushiBar.cs` only (header "SOLD OUT"). `SoldOut(def, dayFish)` is called from `Finished` for every
plate: it counts today's plates of the house dish and of the fish of the day (`houseToday`, `dayFishToday`,
reset by `soldDay`), and when the third or later of either has just been served in opening hours, not at a
banquet, and the stock holds no more of it, the bar sells out once that day (`soldOutDay`): reputation +1.5,
a "Sold out" mote, the bell, a message and an inspect line. The stock is looked at when the diner has
finished eating, so a plate cooked in the meantime cancels it.

To check locally (untested; restart RimWorld after building):
- An old save loads with no errors.
- Set a dish of the house, stock exactly three, serve them: after the third is eaten the mote, the bell, the
  message and +1.5 reputation; nothing more that day. Two plates only: nothing.
- The same with three dishes made of the fish of the day.
- A set menu's second plate is not counted (only the first plate reaches the count).

### Part 6 round 45, the dive list and dishes on the board (two ideas in one)
`Source/CatchBoard.cs` (header "THE DIVE LIST AND THE DISHES"): `Building_CatchBoard.Wanted(map, out dive, out
cook)`. To dive for: the fish of the day when none is in store; a banquet's wished-for fish when none is in
store. To cook: a request no plate in the bar's stock answers; the plates a booked or running banquet still
lacks, course by course; a dish of the house with none in the stock. The full board opens with those two lines
(or "Nothing is wanted..."), the inspect pane shows them in brief, and under each bar the board now counts its
stock by style and warns for each seated diner whose style is missing. `BanquetOwed` and `Wanted(Thing)` on
the bar became public for it.

To check locally (untested; restart RimWorld after building):
- With no fish of the day in store the board (pane and Read window) says "To dive for: ... (the fish of the
  day)"; catch one and the line goes.
- A request at a bar shows under "To cook" until a plate of it at the asked quality lies in the ring.
- A booked banquet lists the plates still missing per course and the magnate's fish if there is none.
- Each bar has a "...'s stock: N raw, N fried, ..." line, and a seated diner who wants a style with none in
  stock gets a warning line.

### Part 6 round 46, signed by the cook
`Source/Cooking.cs` (header "SIGNED BY THE COOK"): the postfix on `GenRecipe.MakeRecipeProducts` now also takes
`object[] __args` and uses the first Pawn among the arguments as the cook, so the parameter's real name does
not matter. `Cooking.Signed` puts the cook's short name on a newly named dish (`CompDish.cook`, saved `osCook`,
in the label, in stacking and splitting), counts it in `BarWorld.namers`/`namerCount` (`Named`), and gives the
cook `OS_NamedADish` (+4, two days), or on every fifth `OS_MasterOfTheBoard` (+8, eight days) and a message.
No title is written on the pawn; the thought and the message are the "title".

To check locally (untested; restart RimWorld after building, and run install.ps1 for the defs):
- The startup note still says "cooking: fish tiers and freshness set a dish's quality" (not FAILED): if
  Harmony rejects `__args` on this postfix the whole cooking patch is off, and that is the thing to look at.
- A masterwork or legendary dish reads `nigiri "The Quiet Tide" by <cook>`; the cook has "made a dish worth
  a name". Old named dishes without a cook still read as before and still stack with each other.
- The fifth named dish from one cook: the message and "known for my dishes".

### Part 6 round 47, the hall of fame
`Source/FameScroll.cs` (new): `Building_FameScroll` (inspect pane: how many names and the latest three; Read
gizmo: all of `BarWorld.famed`, newest first, in a message box) and `StatPart_FameScroll` (+1 beauty a name,
up to 30; added to the Beauty stat from `Dishes.Init`). Def `OS_FameScroll` (20 wood, 15 cloth, Furniture);
art `FameScroll.png` (`fame_scroll()` in SushiBarArt.py). If the project file lists sources one by one, add
FameScroll.cs to it.

To check locally (untested; restart RimWorld after building, and run install.ps1 for the defs):
- The scroll builds from the Furniture tab; no red errors for `OS_FameScroll`.
- With no named dish served yet it says nothing is written; after a bar serves a named dish the name is on
  the pane and in Read, and the scroll's Beauty on its stats card is 4 plus the number of names.
- The room's beauty may lag until the scroll is moved or the save reloaded (the beauty grid is cached); say
  if that matters and the scroll can poke the grid when a name is added.

### Part 6 round 48, a regular's birthday
`Source/BarProgress.cs`: `BarWorld.birthday`, `birthdayBar`, `birthdayDay`, `birthdayCalled` (saved);
`Regulars.BirthdayOf` (a day 0 to 59 made from the pawn's id, so nothing is stored per regular),
`BirthdayToday`, `Bring` (the regular walks in with any visiting party, their own faction first) and `Befriend`
(one of their lord's people becomes a regular). `Source/SushiBar.cs` (header "A REGULAR'S BIRTHDAY"):
`Birthday(now)` from `BarTick`: the morning letter, the party sent for at `PartyHour` (17h, or three hours
before an early closing) through `Invite(Faction)`, the regular brought in, and the day closed off with a
message if they never ate. In `Finished` the birthday plate is +0.5 star, tip doubled, and if it was their usual
`Befriend` runs. Inspect line "Birthday today: ...". The first open bar with a host to look that morning gets
the booking.

To check locally (untested; restart RimWorld after building):
- An old save loads with no errors.
- Hard to wait for: with dev mode, make a regular and advance days; on their day (id mod 60) the letter comes
  in the morning, a visitor party arrives at 17h and the regular with it, the review says "on their birthday"
  and the tip is doubled. Serving their usual gives a second "new regular" message for a friend.
- If the regular's faction is hostile or gone, another faction's party comes and the regular still joins it.
- Not serving them: the "gone by" message at closing, no other loss.
- `IncidentParms.faction` on VisitorGroup, `lord.ownedPawns` and `Faction.defeated` are from memory.

### Part 6 round 49, the kept bottle
`Source/BarProgress.cs`: `BarWorld.bottleKeepers` (saved by reference; anyone no longer a regular drops out),
`Regulars.HasBottle`, `KeepBottle`, `Bottles`; `Arrive` lets a regular with a bottle back after two thirds of
the usual time away. `Source/SushiBar.cs` (header "THE KEPT BOTTLE"), in `Finished`: a regular who has just
had sake from the stock, made no scene, and for whom there is a second bottle in the ring buys it one time in
three (charged at twice its worth, the bottle is used up, a message). From then their drink is poured from
their own bottle: nothing leaves the stock, the drink is still charged, tea is not offered, no scene, and one
pour in eight is the last. The kept bottles belong to the colony's bars as a whole, not to one bar. Inspect
line "Bottles kept behind the bar for regulars: N".

To check locally (untested; restart RimWorld after building):
- An old save loads with no errors.
- A regular drinking sake with two or more bottles in the ring: sooner or later the message, two bottles
  gone from the stock and a bigger bill that visit.
- Next visits: the review says "with sake from their own bottle behind the bar", no bottle leaves the stock,
  they still pay for the drink; eventually "(the last of it)" and they go back to the stock's bottles.
- Lose that regular (a bad meal): the count on the inspect pane drops.

### Part 6 round 50, the rival's name
`Source/BarProgress.cs` (comment "THE RIVAL'S NAME" in `Rival`): `BarWorld.rivalName`, `rivalStanding` (60),
`feudWon`, `feudLost`, `feudOver` (saved); `Rival.Name()` (made the first time a diner is sent), `LedgerLine()`,
`Point(bar, won)`. Showing the diner the door is a point won and six off the rival's standing; a landed review
is a point lost and four on. Three won, more won than lost and the bar's reputation above the rival's standing:
the feud ends with a letter and 400 + 50 a point in silver at the bar, and no more diners are sent. Three lost
and two behind: minus five reputation, the next visitors two days later, the count starts again. The ledger
shows the line; the two old messages name the rival. The idea's "for a season" became a count of points.

To check locally (untested; restart RimWorld after building):
- An old save loads; the ledger has no rival line until the first rival diner sits down.
- Show three rival diners the door with reputation above the rival's standing: the letter, the silver, the
  ledger line changes to "The feud is over", and no rival diner comes again.
- Let three reviews land: the losing letter, reputation down five, the count back to nought.

### Part 6 round 51, the health inspector
`Source/SushiBar.cs` only (header "THE HEALTH INSPECTOR"). `Inspection(now)` from `BarTick`: an open bar with
reputation 30 or more is inspected every 13 to 17 days (the first after 10 to 15), with a letter a day
before. `Faults(out filth, out spoiling)` counts filth and food past fresh within the stock ring. Clean (three
pieces of filth forgiven, nothing spoiling): +3 reputation, `cleanBills++`, and `cleanNow` gives one review in
five half a star until the next visit. Otherwise a fine (40 a piece over three, 60 a spoiling stack, 400 at
most) is taken from unforbidden silver on the map, the unpaid part costs reputation at 1 per 40, and 3 more
are lost. The inspect pane shows the days left and the faults as they stand. Not built: an inspector pawn,
the tank lid, and a plaque building (the clean bill is a count and a flag).

To check locally (untested; restart RimWorld after building):
- An old save loads; a bar with reputation 30+ shows "Inspector in N days. Now: ..." on its pane.
- A day before: the warning letter. With a clean ring: the clean-bill letter, +3 reputation, and now and
  then a review "under a clean bill of health".
- Leave filth and a rotting stack in the ring: the findings letter, silver gone from the stores, reputation
  down; with no silver the loss of reputation is bigger.
- `CompRottable.Stage`, `RotStage.Fresh` and `ThingCategory.Filth` are from memory.

### Part 6 round 52, seasonal fish
`Source/Cooking.cs` (header "SEASONAL FISH"): `FishTiers.BestSeason(def)` (0 to 3 from the def name's letters;
-1 for legendary fish and non-fish) and `InSeason(def, season)` (+1 best, -1 in the opposite season, else 0).
`Dishes.Judge` has a three-argument form taking the cook's map and moves the quality by the main fish's
season before the tier cap. `BarProgress.SeasonIndex(map)`. The catch board lists the fish at their best and
the poor ones (ten names each, then "and N more"). So about a quarter of the fish are best in any season, not
two kinds as the idea said: with fish from other mods a fixed two would be lost in the crowd.

To check locally (untested; restart RimWorld after building):
- The catch board's Read window lists "At their best this season" and "Poor this season" and the lists
  change with the season; in a biome with no seasons neither line shows.
- The same cook makes a dish of a best-in-season fish about one step better than of an ordinary one, and of
  a poor one a step worse (dev mode: cook several of each and compare).
- A recipe finished by something with no pawn (none in this mod) would simply ignore the season.

### Part 6 round 53, festival night
`Source/SushiBar.cs` only (header "FESTIVAL NIGHT"). `Festival(now)` from `BarTick`: on days 22 and 52 of the
year (`FestivalDate`) a bar that is open with a host, reputation 20, "Keep the festivals" ticked and no
banquet booked gets a morning letter (`festivalStage` 1); from `FestivalHour` (16h, or the opening hour, or
four hours before closing) the festival is on (stage 2): the gong, a visitor party sent for whenever nobody
is visiting (at most every 5000 ticks), seating chance doubled, a lantern worth a whole star with a review
line, plates and stars counted. At closing: four plates and an average of 4.5 give +4 reputation, the gong,
a letter and ten bursts of glow and sparks over the bar (`fireworks`, one per bar tick); otherwise a
message. The fireworks are made of the game's own glow and spark flecks, with no sound of their own.

To check locally (untested; restart RimWorld after building):
- An old save loads; "Keep the festivals" is ticked on the menu.
- Dev mode to day 23 of the year (the 8th of the second quadrum): the letter in the morning, the gong at
  16h, visitors arriving, "FESTIVAL NIGHT: ..." on the pane, lantern reviews "under the festival lanterns".
- A good night: at closing the letter and the bursts over the bar; a poor one: the message only.
- `FleckMaker.ThrowLightningGlow` and `ThrowMicroSparks` signatures are from memory; say if the fireworks
  are too faint to notice, and proper firework art and a bang can be made.

### Part 6 round 54, the tea ceremony
`Source/SushiBar.cs` only (header "THE TEA CEREMONY"). `CeremonyHost` (Social 10, Artistic 6),
`BeginCeremony(guest)`: called once by the dining driver as the host begins to serve; for the critic or a
magnate, with "Make tea for great guests" ticked and a pot of tea in the ring, the pot is used, a mote
says "<host> makes tea", and the driver's `ceremony` flag makes the service four times as long. In
`Finished` the review is a star better with a line naming the host, no second tea is poured, and one time
in three a second dish is taken with `Serve` on the spot: its value is added to the bill, it is counted as
sold, and the review names it (the stars are still the first plate's).

To check locally (untested; restart RimWorld after building):
- An old save loads; the tick box is on the menu and its tooltip says if the host lacks the skills.
- A host with Social 10 and Artistic 6, tea in the ring, and a magnate (dev mode: wait for a "magnate"
  diner) or the critic: the mote, a visibly longer service, one pot gone, the review "after <host> had made
  tea for them" a star up, and sometimes "and stayed for a second dish".
- No tea in the ring, a lesser host, or a banquet: service as before.
- The guest's patience still runs during the long service: say if magnates walk out mid-ceremony.

### Part 6 round 55, drinkable tea
Defs only, in Cooking.xml (comment "DRINKABLE TEA"). The bar's pot `OS_TeaPot` is untouched, so the bar's tea
cannot be broken by this. New: `OS_TeaCup` (a joy food modelled on the game's chocolate: Fluid, never for
nutrition, joy 0.12, Rest +0.04, gives `OS_TeaCalm`), the hediff `OS_TeaCalm` (10000 ticks, no stat change)
with `OS_TeaCalmThought` (+3 mood), and the recipe `OS_PourTea` (one pot into three cups at a stove,
campfire or sushi counter). Art `TeaCup.png` (`tea_cup()` in SushiBarArt.py). No code.

To check locally (untested; run install.ps1 for the defs and restart RimWorld; no build needed):
- No red errors on load for `OS_TeaCup`, `OS_TeaCalm`, `OS_TeaCalmThought`, `OS_PourTea`. These were written
  without the game's own defs to compare with: the likeliest faults are `IngestionOutcomeDoer_OffsetNeed`
  (its `need`/`offset` fields), the empty hediff stage, and a ResourceBase item with an `ingestible` block.
- A stove has "pour cups of tea"; one pot gives three cups.
- Colonists drink a cup for recreation ("Drinking cup of green tea"), get "calm from tea" on the health tab,
  +3 mood and a nudge of rest. A forced "Drink" order works from the right-click menu.
- Cups are not poured at the bar: the bar still wants pots.

### Part 6 round 56, calling in the tabs
`Source/BarProgress.cs`: `Regulars.TabHere(map)` and `Regulars.CallIn(bar)` (comment "CALLING IN THE TABS").
`Source/SushiBar.cs`: a "Call in the tabs" gizmo on the bar, shown only while regulars on the map owe
something; icon `BarTabs.png` (`icon_tabs()` in SushiBarArt.py). Each regular on the map pays their tab at
once (silver at the bar, counted in the takings), without the fifth more; each has one chance in five of
taking offence and being struck off the regulars, with a message.

To check locally (untested; restart RimWorld after building):
- With "Let regulars run a tab" on and a regular who owes present on the map, the button is on the bar with
  the sum in its tooltip; with nobody owing it is not there.
- Press it: the silver appears, the ledger's tabs line falls, and now and then a regular is lost.

### Part 6 round 57, the loyalty card
`Source/BarProgress.cs`: `BarWorld.cardOf`/`cardStamps` (saved; kept in step by `Regulars.Stamp`, which also
throws away the cards of lost regulars), `Regulars.CardFull = 10`. `Source/SushiBar.cs` (header "THE LOYALTY
CARD"): in `Finished`, with "Stamp regulars' cards" ticked (default on), each non-banquet plate a regular eats
is a stamp; on every tenth the bar takes only twice the tip, the review says "on the house", and half the
time `Regulars.Befriend` makes one of their party a regular (the idea's "friend next time" happens at once
instead). The ninth plate's review says they are one short. `Befriend`'s message no longer speaks of a
birthday, since both features use it.

To check locally (untested; restart RimWorld after building):
- An old save loads; the tick box is on the menu.
- Feed one regular ten plates over their visits (dev mode helps): plate 9 says "one stamp short", plate 10
  "on the house" with only a tip paid (possibly nothing if the stars earn no tip), and sometimes a new
  regular from their party.
- With a tab running, the free plate adds only the tip to the tab.

### Part 6 round 58, word of mouth
`Source/SushiBar.cs` (header "WORD OF MOUTH"): `talkDef`, `talkUntil`, `talkDay`, `talkBig` (saved), `TalkDish`
(clears the talk after three days), `TalkPoints`. In `Finished`, after the review: a five-star plate (not a
banquet's, not a rival's) is heard in town a quarter of the time, once a day at most; `nextDiners` is pulled in
to half a day and `Invite` gives the visitor incident `TalkPoints` points so the party is larger. In `Serve`
the first non-regular picks the talked-about dish if it is in stock; in `Finished` they add half a star for it
or take half off without it, and the talk ends. A line on the bar's inspect pane says what is talked about.

To check locally (untested; restart RimWorld after building):
- After a five-star review a message sometimes says it was heard in town, and the inspect pane names the dish.
- The next party called is bigger than usual (if it is not, `parms.points` is not what sizes a visitor group in
  this version: tell the next session).
- The first non-regular seated gets that dish and the review says they came for it; with none in stock the
  review says so and loses half a star. The inspect line then goes.

### Part 6 round 59, the guest book
New `Source/GuestBook.cs`: `GuestBook` (`Heard`, `Flush`, `Entries`, `Today`, `Beauty`) and `Building_GuestBook`
(inspect pane, Read button). `Source/BarProgress.cs`: `BarWorld.guestBook`, `bookLine`, `bookStars`, `bookDay`
(saved). `Source/SushiBar.cs`: `Finished` keeps the diner's words (`voiced`) and passes them to
`GuestBook.Heard` (not a rival's). `Source/FameScroll.cs`: `StatPart_FameScroll` also gives the book a point of
beauty per ten entries, up to ten. `Source/staged/files/Defs/Cooking.xml`: `OS_GuestBook` (Furniture, 25 wood,
10 cloth). Art: `Textures/OpenSeas/Cooking/GuestBook.png` (`guest_book()` in `SushiBarArt.py`).
The day's best is only written in when the next review comes in on a later day, or when the book is selected
or read; days are counted from the game's start (`GenDate.DaysPassed`), not by the map's local midnight.

To check locally (untested; restart RimWorld after building; run `install.ps1` for the new def):
- The guest book is under Furniture and draws as an open book on a stand.
- With one built, a review of four stars or more shows as "Today's best so far" on its inspect pane; a better
  one later the same day replaces it; next day it is under "Latest" and in the Read window.
- With no book on the map nothing is kept. An old save loads.
- After ten entries the book's beauty stat shows "Pages written in: +1".

### Part 6 round 60, the name over the door
`Source/SushiBar.cs` (header "THE NAME OVER THE DOOR"): `Building_SushiBar.showName` (saved, default on);
`BarMap.MapComponentOnGUI` draws each named bar's name with `GenMapUI.DrawThingLabel` above the bar when the
camera is at Middle zoom or closer (grey when the bar is shut); `Dialog_NameBar` has a "Show the name over the
bar" tick and a Suggest button (`Suggest()`: "The Salt Heron", "Kelp and Knife", "<best cook>'s Counter").

To check locally (untested; restart RimWorld after building):
- A named bar shows its name just above it on the map; it goes when zoomed far out, when the tick is off, and
  when the bar has no name. If the label sits in the wrong place the screen-point sum in `MapComponentOnGUI` is
  wrong (it copies `GenMapUI.LabelDrawPosFor`): tell the next session where it drew.
- Suggest fills the box with a different name each press; only OK keeps it. The window's buttons do not overlap.

### Part 6 round 61, two bars, two crowds
`Source/SushiBar.cs` (header "TWO BARS, TWO CROWDS"): `Building_SushiBar.following` (saved by reference, nulls
dropped on load); `BarMap.Follow` (called from `Finished` on a five-star plate that is not a banquet's or a
rival's; only with two or more bars on the map; one bar per diner; thirty per bar), `BarMap.Elsewhere`, and in
`BarMap.PickGuest` a follower of another open bar is passed over four times in five while a bar's own
followers weigh four times as much. Inspect line "Its own following". The idea said "named bar"; it works for
unnamed bars too.

To check locally (untested; restart RimWorld after building):
- With one bar nothing changes and no following line shows.
- With two bars, a five-star diner shows "Will come back to ..." and the bar's inspect pane counts them; on
  their next visit they mostly sit at that bar while it is open, and at the other when it is shut.
- Save and load keeps the counts (visitors who have left the map for good may drop out: that is expected).

### Part 6 round 62, the pointed fish on the ticket
`Source/SushiBar.cs` (header "THE POINTED FISH ON THE TICKET"): `BarMap.DrawTickets` draws the pointed-at
fish's `uiIcon` (materials cached in `pointMats`, MetaOverlay shader) on the top right corner of the ticket; in
`Finished` a plate cut from the fish they pointed at loses nothing for the wait ("worth the wait" in the review
if it was a long one).

To check locally (untested; restart RimWorld after building):
- A diner who points at a tank fish has its picture on the corner of their ticket; others have the plain ticket.
  If the picture is too big, too small or off the corner, the numbers are the 0.36/1.36 offset and 0.46 scale.
- Make such a diner wait a long time, then serve a dish of that fish: no "after a long wait", and "worth the
  wait" instead. A dish of another fish still takes the penalty.

### Part 6 round 63, the show tank
`Source/staged/files/Defs/Cooking.xml`: `OS_ShowTank` (a copy of `OS_FishTank`: 3x1, 120 steel, 3 components,
10 gold, beauty 30, a `CompProperties_Glower`; same research). `Source/BarProgress.cs` (header "THE SHOW TANK"):
`ShowTankName`, `ShowTankNear`, `TankDefs()` (both tanks; `TankNear`, `TankFish`, `KeepTanks` and `BarSetup` now
cover both), `ShowCrowd`, `BarWorld.shownFish` (saved). `Source/SushiBar.cs`: pointing chance 0.5 with a show
tank in reach (0.25 without); in `BarTick`, a few times a day while open, a fish of tier Rare or better in a
show tank that has not drawn a crowd yet calls a visitor group and sends a letter (the idea said "legendary",
but that tier is leviathan flesh, which no tank holds). Art: `ShowTank.png` (`show_tank()` in `SushiBarArt.py`).

To check locally (untested; restart RimWorld after building; run `install.ps1` for the new def):
- The show tank is under Furniture after the Fine Dining research, is 3x1, glows, and takes fish only.
- Fish in it stay live (rot does not climb) and the bar's plate price rises as with a fish tank.
- With one by a bar, about half of diners point at a fish.
- Put a rare fish in: within a couple of hours of the bar being open a letter comes and visitors arrive; the
  same kind never does it twice.

### Part 6 round 64, the ice box says so
`Source/Cooking.cs`: `Cooking.Patch` adds a Harmony postfix (`RotInspect_Post`, header "THE ICE BOX SAYS SO")
on `CompRottable.CompInspectStringExtra`; a spawned live fish gets a "Live: ..." line (worded for in the tank
or just out of it) and anything in an `OS_IceBox` cell gets "On ice: keeps twice as long here." The startup
notes say whether the method was found.

To check locally (untested; restart RimWorld after building):
- The startup log's Open Seas notes include "fish in a tank or an ice box say so when selected".
- Select a fish in a tank, a fish just hauled out of one, and a fish in the ice box: each has its line under
  the game's own spoilage line; a fish on an ordinary shelf has none. No red errors when selecting any food.

### Part 6 round 65, ice cutting
New `Source/IceCutting.cs`: `IceCutting` (`Freezing`, `Shore`, constants), `Building_IceSaw` ("Cut ice" button
with a colonist picker, disabled unless the outdoor temperature is below zero), `JobDriver_CutIce` (walk to
the nearest water cell within 40 of the saw, 1900 ticks, 15 blocks placed by the pawn).
`Source/BarProgress.cs`: `IcedFactor = 0.25`, `Iced(box)`, `KeepIce` uses it for everything but the ice itself;
`BarSetup` lets the ice box take blocks. `Source/Cooking.cs`: the "On ice" inspect line now says twice or four
times. `Source/staged/files/Defs/Cooking.xml`: `OS_IceSaw` (Furniture, 30 wood, 25 steel), `OS_CutIce` job,
`OS_IceBlock` (ResourcesRaw, stack 30, `CompProperties_Rottable` 4 days, `rotDestroys`). Art: `IceBlock.png`,
`IceSaw.png` (`ice_block()`, `ice_saw()` in `SushiBarArt.py`). The water is not checked for being frozen
over, only the outdoor temperature; any water cell (sea, river, marsh) will do.

To check locally (untested; restart RimWorld after building; run `install.ps1` for the new defs):
- The ice saw is under Furniture; its button is greyed out above freezing with the reason shown.
- Below freezing: pick a colonist, they walk to the nearest water, saw with a progress bar, and 15 blocks
  appear. The job stops if it thaws.
- Blocks say they spoil (melt) in about 4 days in the warm and never when frozen, and vanish at the end
  (if the game objects to a rottable non-food thing, tell the next session).
- The ice box accepts blocks (new boxes by default; on old ones tick it in the storage tab). With a block in
  it, a fish there says "On cut ice: keeps four times as long".

### Part 6 round 66, standing orders
`Source/SushiBar.cs` (header "STANDING ORDERS"): `standing` (slider on the menu, 0 to 8, 0 is off),
`standingDay`, `lastDay`, `lastDefs` (saved; `Sold` keeps the list of dishes sold on the last day of sales),
`StandingOrders()` (from `BarTick`, once a day from 5h: for each such dish still on the menu and short in the
stock, a counted bill for the shortfall at the nearest table found by `RecipeMaking`, or an existing counted
bill raised to the shortfall), one message. The bills are ordinary: the cook still needs the fish.

To check locally (untested; restart RimWorld after building):
- The menu has the slider and the window still fits (its height grew by 60).
- Set it to 3, sell two kinds of dish, and next morning at 5h a message lists the plates ordered and the bills
  are on the counter. With stock already at 3 nothing is ordered. Off the menu, not ordered.
- A day with no sales changes nothing; the day after still orders from the last day that had sales.

### Part 6 round 67, rush the order
`Source/SushiBar.cs` (header "RUSH THE ORDER"): a "Rush it" button beside "Cook to order" while there is an
unmet taste and the host is available; `RushOrder()` calls `CookToOrder()` (which now notes the table in
`orderedAt`), then asks each `WorkGiverDef` whose `fixedBillGiverDefs` holds that table for
`JobOnThing(host, table, true)` and gives the host the job as a forced order (so `CallHost` leaves them be
until it is done). A message says if the host cannot. Art: `BarRush.png` (`icon_rush()` in `SushiBarArt.py`).
It is a player's button, not automatic: the idea's "when no cook is free" is left to the player's eye.

To check locally (untested; restart RimWorld after building):
- With a diner waiting for a style not in stock, "Rush it" shows beside "Cook to order" with its own icon.
- Pressing it puts the bill at the top, the host walks to the counter and cooks it, and goes back to the bar
  afterwards; diners' patience bars keep running meanwhile.
- With a host who cannot cook (work type disabled) or no fish in store, a message says so and the bill stays.

### Part 6 round 68, the waiting bench
`Source/staged/files/Defs/Cooking.xml`: `OS_WaitingBench` (Furniture, 2x1, 35 wood, 15 cloth, Standable so
queuers can stand at it). `Source/BarProgress.cs`: `BenchNear(bar)`. `Source/SushiBar.cs` (header "THE WAITING
BENCH"): in `QueueTidy`, with a bench in reach the queue gathers within a cell of the bench, gives up after
twice `QueueFor`, and each queuer is once poured tea (needs the "pour tea" setting, a pot in reach and the host
tending): 2 to 5 silver through `Pay`, their wait restarts, and one pot is used per three cups (`benchCups`,
saved; `queueTea` is not saved, so a reload may pour someone a second cup). Art: `WaitingBench.png`
(`waiting_bench()` in `SushiBarArt.py`).

To check locally (untested; restart RimWorld after building; run `install.ps1` for the new def):
- The bench is under Furniture, 2x1, and pawns can walk over and stand on it.
- Fill the bar so a queue forms: with a bench near, queuers walk to it instead of standing by the seats, and
  stay about twice as long before "Gave up queueing".
- With tea in the stock ring: "Tea while they wait" pops up once for each queuer, a few silver are taken, and a
  pot goes for every third cup.

### Part 6 round 69, the long bar
`Source/staged/files/Defs/Cooking.xml`: `OS_SushiBarLong` (a copy of `OS_SushiBar`: 5x1, 260 wood, 80 steel,
90 cloth, 20 gold, the extra place worker). `Source/SushiBar.cs` (header "THE LONG BAR"): `SeatCount` is now
the def's longer side (never under 3), `LongBarName = 50`, `PlaceWorker_LongBar` (a bar on the map must have
that reputation). Art: `SushiBarLong.png` (`bar_long()` in `SushiBarArt.py`). The host still stands at the one
interaction cell behind the middle; patience and serving are per seat as before. Code that names the def
`OS_SushiBar` by string was not found, but anything that did would miss the long bar: grep if something does
not apply to it.

To check locally (untested; restart RimWorld after building; run `install.ps1` for the new def):
- The long bar is under Production; with no bar at reputation 50 on the map it cannot be placed and says why.
- Once placed and built it seats five (inspect: "Seats: n of 5"), draws five tickets, and all five diners are
  served; the three-seat bar is unchanged. Rotated, the seats are on the side away from the host.
- A banquet or festival at the long bar fills all five seats.

### Part 6 round 70, the kitchen garden
XML and art only, no C#. `Source/staged/files/Defs/Cooking.xml`: `OS_BarPlanter` (the game's
`Building_PlantGrower`, 2x1, fertility 1.3, sow tag `OS_BarPlanter`, a `CompProperties_Glower` with
`overlightRadius` 1.9 so it grows indoors unpowered; Furniture, after Fine Dining; 40 wood, 20 steel, 10
cloth), and the tag added to the sow tags of all six bar crops (wasabi, soy, tea, radish, citron, scallion).
Art: `BarPlanter.png` (`bar_planter()` in `SushiBarArt.py`). The idea's "faster under a lantern" became the
planter's own lamp and richer earth.

To check locally (untested; restart RimWorld; run `install.ps1` for the defs):
- The planter is under Furniture after the research; selecting it offers the six crops and no others, and
  they can still be sown in the ground and in hydroponics as before.
- Indoors in a dark room the plants in it grow (their inspect pane shows full light). If they say "too dark",
  the unpowered glower is not lighting them: tell the next session.
- Plants draw over the box, not under it.

### Part 6 round 71, pickles
`Source/staged/files/Defs/Cooking.xml`: `OS_Pickles` (no rot) and `OS_MakePickles` (3 radish roots and 3
scallion stalks make 8; stoves and the sushi counter; Fine Dining). `Source/SushiBar.cs` (header "PICKLES"):
in `Finished`, when `Side` finds nothing for the dish's style and "set condiments" is on, a dish of
`OS_Pickles` in reach goes out instead: +0.25 star (before the rounding to halves), its worth twice over on
the bill, one used. Art: `Pickles.png` (`pickles()` in `SushiBarArt.py`). There is no crock building: the
crock is the item.

To check locally (untested; restart RimWorld after building; run `install.ps1` for the defs):
- The recipe is on the stoves and the counter and takes both crops; the product does not rot.
- With pickles in the stock ring and no proper side for a dish's style, the review says "with a dish of
  pickles" and one is used; with the proper side there, that is used and the pickles are left alone.

### Part 6 round 72, the soy cask
New `Source/SoyCask.cs`: `Building_SoyCask : Building_Storage` (rare tick; `aged` saved as `osAged`; after
`AgeTicks` = 15 days with soy in it, every `OS_SoySauce` stack in it becomes `OS_AgedSoy`; inspect line).
`Source/SushiBar.cs`: `Side` offers `OS_CondimentSetAged` before the plain set for raw dishes, and `Finished`
gives it a whole star. `Source/BarProgress.cs`: traders take aged soy too. `Source/staged/files/Defs/Cooking.xml`:
`OS_SoyCask` (Furniture, 1x1, 70 wood, 10 steel, holds bottled soy only, `tickerType` Rare), `OS_AgedSoy`
(worth 27), `OS_CondimentSetAged` (the plain set's picture, tinted), `OS_MakeCondimentSetsAged` (counter).
Art: `SoyCask.png`, `AgedSoy.png` (`soy_cask()`, `aged_soy()` in `SushiBarArt.py`). The idea's "beans and
salt" became bottled soy, which the colony already brews.

To check locally (untested; restart RimWorld after building; run `install.ps1` for the defs):
- The cask is under Furniture after Fine Dining and accepts only soy sauce; its inspect line counts days.
- Dev mode: speed 15 days on (or lower `AgeTicks` for a test build): the bottles become aged soy with a
  message, and are hauled out since the cask will not hold them.
- The counter makes aged sets from aged soy; a raw dish served with one says "soy aged a season in the cask"
  and gets a star; with both kinds in reach the aged one goes first.
- A trader who does not normally buy it will take aged soy.

### Part 6 round 73, export orders
`Source/SushiBar.cs` (header "EXPORT ORDERS"): `exportDef`, `exportFaction`, `exportCount`, `exportPay`,
`exportUntil`, `nextExport` (saved); `Exports(now)` from `BarTick` (reputation 25; first order 6 to 12 days
after the bar first ticks with this code, then every 14 to 21 days; soy sauce, aged soy, sake or pickles,
10 to 30, at 1.6 times worth, 8 days), `ExportReady()`, `ShipExport()` (takes the goods from the stock ring,
`Pay`, reputation +2, goodwill +8, `Invite(buyer)`), a "Send the order" button (greyed with the count while
short), an inspect line. Art: `BarExport.png` (`icon_export()` in `SushiBarArt.py`). Dishes are not ordered,
only things that keep; the goods vanish rather than being carried off by anyone.

To check locally (untested; restart RimWorld after building):
- An old save loads. At reputation 25 a letter comes within twelve days (dev: set `nextExport` low).
- The button shows greyed with "Only n of N"; with enough in the stock ring it sends: goods gone, silver
  paid as takings, a message, goodwill with that faction up by 8, and usually their visitors arrive.
- Left alone for eight days the order lapses with a message and nothing is lost.

### Part 6 round 74, two shifts
`Source/SushiBar.cs` (header "THE LATE SHIFT"): `lateShift` (menu tick), `lateOn` (both saved),
`LateShiftEnd = 2`, `LateShiftNow`, `LateShift()` (from `BarTick` before `StandIn`: host and apprentice
change places at the start if the apprentice is fit and nobody is seated, and back at the end). `Hours` is
true during the late shift, `HourCrowd` 0.5, `HourPrice` 1.5, sake scenes 1 in 4. Inspect line.
Not looked at: the evening events that end "at closing" (booking deadlines, festival, banquet, birthday) still
end at `closeHour`; the late shift is plain service after them. Sold-out counters and the like turn over at
midnight in the middle of the shift.

To check locally (untested; restart RimWorld after building):
- With an apprentice and the tick on, the bar's inspect pane says THE LATE SHIFT after 22h and the bar seats
  people until 2h; the apprentice becomes host if awake (message), and the two change back afterwards.
- Late plates cost half as much again; with the tick off, or no apprentice, the bar shuts as before.
- Nothing odd at midnight: seated diners are still served, and the bar opens as usual next morning.

### Part 6 round 75, graduation
`Source/BarProgress.cs`: `BarWorld.graduate`, `graduateRep`, `graduated` (saved). `Source/SushiBar.cs` (header
"GRADUATION"): `GraduateAt = 10`, `Graduate()` (called after the plate that teaches the apprentice; the bar
needs reputation 20; one offer at a time, once per pawn; a letter), `OpenForGraduate(map)` (from `SpawnSetup`
of a newly built bar with no host: the graduate becomes its host, is taken off other bars on that map, and the
bar starts at `graduateRep`, half the teacher's; a letter). An apprentice already at Social 10 is offered a
bar on the first plate served after this update.

To check locally (untested; restart RimWorld after building):
- An old save loads. With an apprentice at Social 10 (dev mode) and the bar at reputation 20, the next plate
  served brings the "An apprentice is ready" letter, once.
- Build a second bar (short or long): it opens with that colonist as host and half the first bar's
  reputation, a letter says so, and the first bar's apprentice slot is empty.
- Moving or rebuilding a bar while no offer stands changes nothing.

### Part 6 round 76, the magnate returns
`Source/SushiBar.cs` (header "THE PATRON"): `patronName`, `patronEvenings` (saved). In `EndBanquet`, a
complete banquet at 4.75 stars or better makes the magnate the bar's patron (a made-up name) or adds an
evening to theirs; a failed one loses them; while there is a patron `nextBanquet` is fifteen days on. In
`Banquet`, a patron's offer has their name in the letter and a fee times `1 + 0.25 * patronEvenings` (at most
2.5). The banquet's end letters carry a paragraph about the patron; inspect line "Patron". The patron is a
name and not a pawn (the idea said a named pawn): the party is still the game's visitors.

To check locally (untested; restart RimWorld after building):
- An old save loads. After a perfect banquet the success letter names a patron, and the bar's inspect pane
  shows them.
- Fifteen days later the offer letter is titled with their name and the fee is a quarter higher; decline or
  ignore it and they ask again later as any magnate would, still as patron.
- Fail one of their banquets: the failure letter says they are no longer the patron and the line goes.

### Part 6 round 77, the wedding party
`Source/SushiBar.cs` (header "THE WEDDING PARTY"): `weddingStage`, `weddingDay`, `weddingGuests`,
`weddingServed`, `weddingStars`, `weddingCake`, `nextWedding` (saved); `Wedding(now)` from `BarTick` (offer in
the morning at reputation 45, three days ahead, every 20 to 28 days; begins at `BookHour` with two `Invite`
calls; ends at `closeHour` with a fee of `WeddingFee`, nothing, or a loss of name), `WeddingNow` (seats fill at
once), `WeddingAt()` (so plates at any bar on the map count), lines in `Finished` (count, stars, the first
legendary plate is the centrepiece), two inspect lines. No bookings are taken that day. The day is kept as a
day of the year (0 to 59), as the festival's is. The "centrepiece" is any legendary dish, not a new dish.

To check locally (untested; restart RimWorld after building):
- An old save loads. At reputation 45 a wedding letter comes some morning (dev: set `nextWedding` to 0).
- On the evening visitors arrive, every seat fills, the inspect pane counts "n/N fed", reviews say "at the
  wedding", and the first legendary plate is announced as the centrepiece.
- At closing one of three letters comes and the fee is paid only for all guests plus centrepiece.
- With the bar shut at 17h that day the party leaves and the name drops a little.

### Part 6 round 78, booked by name
`Source/SushiBar.cs` (header "BOOKED BY NAME"): `bookName`, `bookWish` (saved), `WishDay = 6`, `WishLabel`;
`Bookings` picks a name and a wish (a style, or the fish of the day three times in ten when there is one) and
says so in its message; `Seat` hands the wish to the first booked diner (`JobDriver_DineAtBar.wish`,
`wishName`, saved); `Serve` gives them a dish that answers it when the stock has one (after a request and a
pointed-at fish, before the talked-of dish and the usual); `Finished` doubles the tip when it was answered and
says which way it went. Inspect line names the party. The diner is whoever sits down first; no pawn is made.

To check locally (untested; restart RimWorld after building):
- The morning booking message names a party and a wish; the inspect pane repeats it.
- That evening the first booked diner is served a dish of the wished style if one is in stock, the review
  says "as asked when booking" and the tip is larger; with none in stock the review says what they asked for.
- A second booking the same evening has the plain booking bonus only.

### Part 6 round 79, no-shows
`Source/SushiBar.cs` (header "NO-SHOWS"): `heldUntil`, `takeDeposit` (saved; a menu tick). In `Bookings`, when
the booked evening begins there is a 1 in 8 chance that one booking is struck off and the last seat is held
empty for 2500 ticks (the seating loop in `BarTick` skips it); when the hour is up a message says nobody came
and, with a deposit, `Pay` gets 15 plus a quarter of the reputation. A deposit halves the chance of a booking
in the morning. Inspect line while the seat is held. The held seat is always the last one, which may already
have somebody in it: then nothing is held and only the message comes.

To check locally (untested; restart RimWorld after building):
- The menu has "Take a deposit on bookings" and still fits (30 taller).
- Some booked evening (1 in 8; dev: force it), the last seat stays empty from 17h for an hour while others
  fill, the inspect pane says a seat is held, then the message comes, with silver if the deposit is on.
- No 1.5 star "We booked" review comes for the no-show.

### Part 6 round 80, the host's day off

Done. Each bar remembers, for every colonist who serves at it, how many days running they have served at least
one plate (`shiftIds`, `shiftRuns`, `shiftDays`; `Worked` called from `Finished`, `Evenings`, `EveningsLine`).
From the sixth day running every review of that host is half a star worse ("from a host tired of smiling"), and
a message says so the first time. One day without serving a plate clears it: shut the bar, or let the
apprentice cover. The late shift counts for whoever stands it. The menu has a "Host:" line with the count and
the inspect pane shows it from the fourth day. Code only, in `Source/SushiBar.cs`.

To check locally: build, restart RimWorld; open a bar six days running with the same host and see the menu line
count up, the message on the sixth day, and reviews saying "from a host tired of smiling"; shut the bar a day
and see the host "fresh" again; save and load mid-run and see the count kept.

### Part 6 round 81, greeting at the door

Done. When a seat comes free and a regular the host knows (three plates served) is waiting further back in the
queue, the host meets them and they have the seat ahead of the rest (`Greet` in the seating loop of `BarTick`).
Their review is half a star better ("met at the door by the host"). Everyone else in the queue saw it
(`greetSaw`, `SawGreeting`): for that visit four and a half stars makes them a regular for certain, instead of
five stars and a coin toss (`Regulars.Reviewed` in `BarProgress.cs`). Not saved. Code only.

To check locally: build, restart RimWorld; with a known regular and a full bar, wait for a queue with the
regular not first and see the "Met at the door" text, the regular seated first, the review line, and a queuer
who then eats a 4.5-star plate becoming a regular.

### Part 6 round 82, bones

Done. A dish made of fish (not of boss sashimi) leaves a fish frame on the board with it: always for fine fish
and better, half the time for common fish (`Cooking.Frame`, `OS_FishFrame`). Five frames simmer into two pots
of stock, twice what trimmings give (`OS_SimmerFrames`). Two frames grill into a grilled fish frame
(`OS_GrillFrames`, `OS_Dish_GrilledFrame`, worth 8): a bar dish that paupers pick as the cheapest plate and
that nobody else takes while anything better is in stock. Art: `FishFrame.png`, `GrilledFrame.png`.

To check locally: build, run install.ps1, restart RimWorld; make nigiri from fine fish and see a frame drop
with it; simmer five frames into two pots; grill frames and stock them at a bar beside other dishes, and see
paupers order the frame and others leave it; check a frame is not offered as a fish in dish recipes.

### Part 6 round 83, the soup course

Done. A menu tick, "Serve a soup course" (`soupCourse`, off by default): once the host is at their post each
seated diner is given a cup of clear stock, one pot of fish stock from the stock ring, nothing charged
(`BeginSoup`; the driver's `soup`, `soupAsked`). The review is half a star better ("after a cup of clear
stock") and the diner's wait counter starts again from the cup. None at a banquet, a wedding, or with the tea
ceremony. Code only, in `Source/SushiBar.cs`.

To check locally: build, restart RimWorld; put fish stock in the stock ring, tick the box, and see the text over
a seated diner, a pot gone per diner, the review line, and no cup when the stock runs out; save and load with a
diner mid-wait.

### Part 6 round 84, the family meal

Done. A "Family meal" toggle on the bar (`familyMeal`, `familyDay`, `FamilyMeal` in `BarTick`, `InReachAll`).
In the hour before opening the host and the apprentice are each given an Ingest job on a staff meal in the stock
ring (skipping the drafted, the asleep and those on forced jobs), so the host is fed by the house that day.
When both are sent they each get the memory `OS_FamilyMeal` (+4, one day; new def in `Cooking.xml`). A message
says when there was nothing to eat. The memory is given when they are sent, not when they finish eating.

To check locally: build, run install.ps1, restart RimWorld; put two staff meals in the ring, turn the toggle on,
and at the hour before opening see both walk over and eat, the host "fed by the house", and the thought on
both; with no meal in reach see the message once that day.

### Part 6 round 85, the staff tips jar

Done. A tenth of each tip is counted into a jar (on paper; takings are untouched). Each plate sold is a share
for its server and one for its cook: every dish now records its cook (`CompDish.madeBy`, set in
`Cooking.MakeProducts_Post`; carried by `lastCook` and the driver's `cookName`). When the bar is shut and empty
the jar is split by plates among those still in the colony (`JarNote`, `JarShare`), each gets the memory
`OS_TipsJar` (+2, or +5 for a share of 10 silver or more), and a message and the ledger show the split.
Dishes cooked before this round have no cook, so only the server shares in those.

To check locally: build, run install.ps1, restart RimWorld; cook dishes with one colonist, serve with another,
and after closing see the message, both memories, and the two ledger lines; save and load mid-evening.

### Part 6 round 86, the cat's bowl

Done. `OS_CatBowl` (new `Source/CatBowl.cs`, `Building_CatBowl : Building_Storage`, rare tick; 10 wood, no
research): a 1x1 store for fish trimmings only. Within twelve cells of a bar that has a cat and with trimmings
in it, a cat more than six cells away is walked back to it, and once a day the cat eats one trimming. Fifteen
fed days running bring two kittens (none while the colony has six cats); a missed day restarts the count.
Art: `CatBowl.png`.

To check locally: build, run install.ps1, restart RimWorld; with a bar cat, build the bowl near the bar, fill
it, and see the cat walked back when it strays, the "Fed at the bowl" text daily, the inspect count, and (dev
mode, fast forward) kittens on day fifteen. Check the stray-cat lure still works with trimmings in a bowl
outdoors.

### Part 6 round 87, the lucky cat

Done. `OS_LuckyCat` (80 silver, 10 wood, Fine Dining research; a plain building with art `LuckyCat.png`). One
within six cells of a bar fills its seats a tenth faster, a fifth if the bar also has a living cat
(`LuckyDraw` in `SushiBar.cs`, `BarProgress.LuckyCatNear`); the inspect pane says which.

To check locally: build, run install.ps1, restart RimWorld; build the statue by a bar and see the inspect
line, with and without a bar cat.

### Part 6 round 88, art polish for the rest

Done. `Source/AudioGen/cloud/DishPolishRest.py` gives the same lighting pass (lamp, rim, relief, glaze, and a
shadow for dishes only) to Chirashi, Omakase, the three garnishes, the grilled frame, the sushi counter and
both bars. It works on pictures of any shape and always starts from the unlit pictures kept in
`Source/AudioGen/cloud/unlit/`, so it can be run again safely. Art only; no code or defs.

To check locally: restart RimWorld and look at those dishes and the counter and bars in game; the counter and
bars are lit at 80% strength and have no painted shadow.

### Part 6 round 89, quality on the plate

Done. Masterwork dishes lying on the map have a thin gold ring with a glint drawn round them; legendary ones
the ring and a soft golden light (`BarMap.FindPlates` every 250 ticks, `BarMap.DrawPlates` each frame for
dishes in view; `PlateRim.png`, `PlateGlow.png`). It is an overlay drawn by the map component, not a second
graphic on the dish, so the dish defs are unchanged. Carried dishes have no ring.

To check locally: build, restart RimWorld; dev-spawn a masterwork and a legendary dish and see the ring and
the light, that they sit over the dish (also on a shelf or in a stack of three in the ice box), and that the
ring is 1.2 cells wide and does not look crowded in a stockpile.

### Part 6 round 90, kitchen sounds

Done. Two looping clips from `BarAudio.py` (`knife`, `sizzle`; `Sounds/OpenSeas/Bar/Knife1.wav`,
`Sizzle1.wav`) and two sustained SoundDefs, `OS_Kitchen_Knife` and `OS_Kitchen_Sizzle`. The dish recipes'
base now plays the knife (nigiri, platter, chirashi, omakase, the leviathan dishes); grilled fish, tempura,
grilled frames and the staff meal play the pan; the two stews keep the game's cooking sound. Defs and sounds
only, nobody could listen to them here.

To check locally: run install.ps1, restart RimWorld; make nigiri and tempura and listen: that each loops
without a click, stops when the cook stops, and is not too loud beside the game's own sounds (volumes 16 and
13 in the SoundDefs). If a SoundDef errors on load, the `sustain` fields are the ones written from memory.

### Part 6 round 91, the house musician

Done. A "Pick a musician" button on the bar lists colonists with a passion for Artistic (`musician`,
`PickMusician`, `CanPlay`). From 17h (and on the late shift), while the bar is open and someone is seated, the
musician is given the new job `OS_PlayAtBar` (`JobDriver_PlayAtBar`) on a cell within three of the bar
(`CallMusician`). While they play (`MusicNow`): the shamisen phrase repeats every 4.2 real seconds (`Tune`),
diners' patience is a quarter longer (`PatienceAt`), a quarter of the wait is forgiven in the review, each
tipped plate pays two silver more (`musicTips`), and the musician learns Artistic. Inspect line added.

To check locally: build, run install.ps1, restart RimWorld; pick a musician, seat a diner after 17h, and see
them walk over and stand playing, hear the phrase repeat, see the inspect line and tips count, and see them
leave ten seconds after the seats empty or at closing.

### Part 6 round 92, the lock-in

Done, as a menu tick and not a gizmo, and settled in one moment and not staged as an hour of sitting.
"Lock the door for a regular at closing" (`lockIn`, `lockDay`, `lockIns`; `LockIn` from `Finished`): once an
evening a regular who finishes a plate of four stars or better in the last hour stays on. Two sake go; their
tab is waved away (reputation +1.5) or doubled on a toss, or with no tab they may leave 10 to 25 silver; host
and regular know each other from then on; the host gets the memory `OS_LockIn` (+6, two days) and loses a
quarter of their rest.

To check locally: build, run install.ps1, restart RimWorld; tick the box, keep sake in the ring, serve a
regular a good plate in the last hour and see the message, the sake gone, the tab changed, the host's memory
and lower rest; and that it happens once a day only.

### Part 6 round 93, closing up

Done. Between closing and 4h, once the seats are empty, the host is given the new job `OS_CloseUp`
(`JobDriver_CloseUp`, 600 ticks at their post; `CloseUp` in `BarTick`, once per night). Finishing it removes
all filth within the stock ring and makes the first three reviews of the next opening half a star better
(`ClosedUp`, `shine`, `shineDay`, `Shining` in `Finished`). An interrupted job gives nothing. Inspect line added.

To check locally: build, run install.ps1, restart RimWorld; let the bar close and see the host wipe down
(progress bar), filth in the ring vanish, the inspect line, and the review text on the first three plates next
day; draft the host mid-job and see no bonus.

### Part 6 round 94, the bar's day off

Done. There are no weekdays, so the menu has a "Day off" slider: none, or every 3rd to 7th day (`restEvery`,
`DayOffOn`, `DayOffToday`, `DaysToDayOff`). On that day `Hours` is false all day (no late shift, no bookings),
unless a banquet, wedding or festival falls on it. The day after, the first three walk-in diners are seated at
once (`missDay`, `missLeft` in the seating loop; "Missed the place"). Since no plate is served, it also clears
the host's tired-of-smiling run. Inspect line and menu label added; menu 50 taller.

To check locally: build, restart RimWorld; set every 3 days, and on the day off see no diners seated, the
inspect line, the host free; next day three diners seated at once with the text; book a banquet onto a day off
and see the bar open for it.

### Part 6 round 95, the breakfast trade

Done. Menu tick "Sell breakfast before 9h" (`breakfast`, `BreakfastNow`, `breakfasts`). Before 9h a pauper or
a diner of ordinary means is served a staff meal from the stock ring instead of a dish (top of `Serve`,
`lastBreakfast`, the driver's `breakfast`), with tea if the bar pours it. `FinishBreakfast` is its own short
path, called from the top of `Finished`: charged at the meal's worth times the menu's prices plus tea, no tip,
3.5 stars adjusted for host, tea and wait, and the review has weight 2. It touches none of the dish systems.

To check locally: build, restart RimWorld; open a bar at 6h with staff meals and tea in the ring, tick the box,
and see poor diners given breakfast before 9h, a small payment, the review line, and normal service after 9h
and for wealthy diners.

### Part 6 round 96, the tasting flight

Done. Menu tick "Offer a tasting flight" (`flight`, `flightsSold`, `lastFlight`, the driver's `flight`). In
`Serve`, a wealthy diner, magnate or the critic with no other claim on a plate takes a flight half the time
when `Flight(stock)` finds three different stacks of one style (finest three of the style whose best is
finest; never the grilled frame). All three are consumed and charged at 95%; quality, fish, name and cook are
the best plate's, and `Finished` says "a tasting flight of three, judged by the best". Inspect line added.

To check locally: build, restart RimWorld; stock three different raw dishes (or one dish in three qualities),
tick the box, and see a wealthy diner take all three, pay for three, and the review line; and that ordinary
diners never do.

### Part 6 round 97, the set of the season

Done. `SetOfSeason` in `SushiBar.cs`: true when both set plates are of the season's style, or one is and the
game has fewer than two dishes of that style (fried and stew have one each, so autumn and winter need only one
plate). Then the set is taken eight times in ten instead of four and sold at 100% instead of 90% (`Serve`), and
the review, inspect pane and menu button say "the set of the season". Code only.

To check locally: build, restart RimWorld; in summer set nigiri and sashimi platter as the set and see the
inspect line and menu text change, the set taken more often and charged in full; change one plate to tempura
and see it go back to 90%.

### Part 6 round 98, the sign of the day

Done. `dayInStock` (set every bar tick from the stock), `SignOfDay`, and `BarMap.DrawSigns` now paints the fish
of the day on a signboard within six cells while a dish of that fish is in stock (also for a bar with no dish
of the house), and the dish of the house otherwise. In `Finished`, a diner whose taste the dish does not meet
but who was served the fish of the day under such a sign gains half a star ("having come for the fish on the
sign") instead of losing it. Inspect line added. Code only.

To check locally: build, restart RimWorld; with a signboard by the bar, cook a dish from the fish of the day
and stock it: the sign shows the fish; sell the last one and it goes back; check the review line on a diner
who wanted another style.

### Part 6 round 99, the noren

Done. `OS_Noren` (10 wood, 40 cloth, Fine Dining; walk-through, art `Noren.png`). A diner seated at a bar with
one within six cells has the first 300 ticks of their wait uncounted (`NorenGrace`; `norenAsked` in the wait
toil of `JobDriver_DineAtBar`; `BarProgress.NorenNear`). Diners do not really walk in from the map edge on a
clock, so the idea's "wait counted from the curtain" became this head start. Inspect line added. The two other
noren ideas in the list (dyed with the bar's colour; hung and taken in with the hours) were struck as covered
or not worth a round each.

To check locally: build, run install.ps1, restart RimWorld; build a noren near the bar, see pawns walk through
it and stand drawn over it, the inspect line, and diners a little slower to lose patience.

### Part 6 round 100, the queue for tomorrow

Done. `SoldOut` arms it (`earlyDay`, `earlyStage`); `EarlyQueue` in `BarTick` (before the hours gate) puts up to
three visitors already on the map into the queue in the hour before opening, their queue wait counted from
opening; the queue-seating branch counts them (`earlyIds`, `earlySeated`); at one hour after opening, all
seated means another +1.5 reputation and a message, otherwise a neutral message. Skipped on the day off or
when no visitor is about. Inspect lines added. Code only.

To check locally: build, restart RimWorld; sell out of the house dish (three sold, none left), and next day
with visitors on the map before opening see them queue with the text and the message, be seated first at
opening, and the result message an hour later, both ways.

### Part 6 round 101, the limited run

Done. One dish per bar may be limited to 2 to 8 plates a day (menu button and slider; `limitDef`, `limitN`,
`limitDay`, `limitSold`, `LimitOn`, `LimitLeft`, `LimitGone`). Each plate of it is priced a quarter higher and
the review says "one of only N made today". After the Nth, `Stock()` leaves the dish out until the next day
(not during a banquet) and `DeclareSoldOut` (split out of `SoldOut`) rings the sell-out once a day, which also
arms the queue for tomorrow. Inspect line added; menu 60 taller. Code only.

To check locally: build, restart RimWorld; limit nigiri to 2 a day with ten in stock, sell two, and see the
price, the review text, the sell-out message, nigiri no longer served that day, and served again next day.

### Part 6 round 102, the board alert

Done. The catch board has an Alert tick box (a toggle on its gizmos, off by default, saved). While it is on the
board looks at its "to dive for" list every 250 ticks (the def now has tickerType Rare) and, when a fish comes onto
the list that was not there at the last look, sends a neutral letter naming the fish, its tier, why it is wanted
(fish of the day or a magnate's wish) and where it swims: the biomes whose fish lists name it
(`FishTiers.Where`, filled in `FishTiers.Ensure`), this map's own biome first. Sashimi cuts say they come off a
great creature. With several boards on a map only the first ticked one writes. Code: `CatchBoard.cs` (`alert`,
`alertSeen`, `DiveFish`, `TickRare`, `ExposeData`), `Cooking.cs` (`waters`, `Where`), `Cooking.xml` (tickerType).

To check locally: build, run install.ps1, restart RimWorld. A board built before this update may not tick until it
is rebuilt (tickerType is read when the thing is made and registered; a reload of the save should register it, but
check). Tick Alert with no fish of the day in store: a letter should come within a few seconds with the biome
names. Bring one up, wait for the next day's fish: a new letter. Untick: none. Save and load with it ticked.

### Part 6 round 103, the prep list

Done. The catch board has a Prep list button. One press turns its "to cook" list into bills: one plate of a
requested dish no plate answers, one plate of a dish of the house with none in the stock, and the plates a booked
or running banquet lacks by style. Each is a do-X-times bill of its own at the top of the nearest counter or stove
to its bar that can make it (`Building_SushiBar.RecipeMaking` and `RecipeFor`, now public). The board keeps the
bills it wrote (`prepBills`, saved by reference); on its rare tick `TidyPrep` deletes those that are finished and,
once the "to cook" list is empty, the rest. Pressing again while its bills stand adds nothing. A board taken down
leaves its bills as plain bills. Code: `CatchBoard.cs` (`PrepList`, `PrepBill`, `TidyPrep`, `DeSpawn`), art
`PrepList.png` (`prep_list` in SushiBarArt.py).

To check locally: build, run install.ps1, restart RimWorld. With a dish of the house out of stock or a request
standing, press Prep list: a bill should appear at the top of the nearest table. Cook it and carry it into the
ring: the bill should go within a few seconds. Known soft spot: a plate cooked but not yet carried into the ring
still counts as missing, so pressing again in that gap orders a second. Save and load with prep bills standing
(the bills are saved by reference; check for no load errors).

### Part 6 round 104, the cook's name in the review

Done. A diner who eats a named dish whose cook is known says "cooked by X" in the review. The bar counts five-star
reviews per cook (`praiseNames`, `praiseFives`, `Praise`); every third sets `fanOf` for three days. The next
ordinary diner (no usual, not critic or rival, no banquet) is then served a plate with `madeBy` equal to that cook,
a named one first (`Serve`, `lastFan`, the driver's `fanOf`). The admirer adds half a star, leaves a fifth of the
plate's worth on top, and the cook on the map gains `OS_AskedForByName` (+6, 4 days, stacks to 3). The ledger lists
the cooks and says when an admirer is expected. Code: `SushiBar.cs`; def in `Cooking.xml`.

To check locally: build, run install.ps1, restart RimWorld. Serve named (masterwork or better) dishes and read the
reviews for "cooked by". After three five-star ones for one cook a message should come; keep a plate of theirs in
the ring and the next plain diner's review should say they asked for anything by the cook. Cooks are matched by
short name, so two colonists with the same short name share a count. Old saves load with empty lists.

### Part 6 round 105, the rival cooks

Done. Where two free colonists on a home map have each made a named dish (`BarWorld.namers`), they keep score.
Once a day (`BarWorld.RivalCooks`, from `GameComponentTick`, `cooksDay`) the leader gains the thought
`OS_CookAhead` (+3, 1.2 days, renewed daily) and the one behind the hediff `OS_CookDrive` (CookSpeed +0.1, 72000
ticks, renewed daily). Level scores give neither. The catch board's full reading has a line with both names and
counts (`BarWorld.CooksLine`). Code: `BarProgress.cs`, `CatchBoard.cs`; defs in `Cooking.xml`.

To check locally: build, run install.ps1, restart RimWorld. With two cooks who have each made a masterwork dish
and unequal counts, wait for the next day: the leader's Needs tab should show "ahead at the board" and the other's
Health tab "driven at the board". Read the catch board for the score line. Make the counts level: both should lapse
within a day or so.

### Part 6 round 106, who ate it

Done. The scroll of names keeps a note beside each name: who cooked it, who ate it, at which bar, and the stars
(`BarWorld.famedNote`, parallel to `famed`, written by `FameNote` from `Finished` the first time the name is
served; `NoteOf`). The scroll's Read button shows the notes; names from before this update have none. A scroll with
ten names or more within six cells of a bar (`BarProgress.ScrollNear`, `ScrollNames`) starts every diner there half
a star up, said in the review and on the bar's and the scroll's inspect panes. Code: `BarProgress.cs`,
`SushiBar.cs`, `FameScroll.cs`.

To check locally: build, run install.ps1, restart RimWorld. Serve a named dish and press Read on the scroll: the
newest line should carry cook, diner, bar and stars. With ten names and the scroll within six cells of a bar,
reviews should say "in sight of the scroll of names" and come out half a star higher. Load an old save with names
already on the scroll: no errors, old names without notes.

### Part 6 round 107, the lost dishes

Done. A named dish that is eaten by anyone outside a bar's service (`CompDish.PostIngested`) or destroyed once its
rot has run out (`CompDish.PostDestroy`, Vanish with RotProgress past TicksToRotStart) is reported to
`BarWorld.Lost`. A name already served, or already lost, is ignored. The last twelve lost names are kept with how
they went (`lost`, `lostNote`, `lostCount`), a message says so, and every third costs every bar on a home map two
reputation. The scroll's Read button lists them in grey under the served names; its inspect pane counts them.
Code: `Cooking.cs`, `BarProgress.cs`, `FameScroll.cs`.

To check locally: build, run install.ps1, restart RimWorld. Have a colonist eat a named dish: a message, and a grey
line on the scroll. Let one rot (dev mode can speed rot): the same, "left to rot". The third should take 2
reputation off each bar. Check that serving a named dish at the bar does NOT report it lost, and that a named dish
destroyed some other way (burnt, sold) is not reported either. The grey relies on rich text in the message box.

### Part 6 round 108, the birthday gift

Done. A regular whose birthday plate was their usual is put on `BarWorld.giftOwed`. The next time they finish a
plate at any bar (`Building_SushiBar.BirthdayGift`, from `Finished`) they leave a present at the bar's interaction
cell by their faction's tech level: Jade 6, Pemmican 30 or herbal medicine 4 (medieval and below); Beer 5,
Chocolate 10 or medicine 2 (industrial); components 2, glitterworld medicine 1 or gold 8 (spacer and above); 40
silver if none of those defs exist. The world counts `birthdaysKept`, `birthdaysMissed` and `giftsLeft`, shown on
the ledger. Code: `SushiBar.cs`, `BarProgress.cs`.

To check locally: build, run install.ps1, restart RimWorld. On a regular's birthday serve their usual; on their
next visit a present should appear by the bar with a message. Let a birthday go by unserved: the ledger's "missed"
goes up. Old saves start the counts at zero.

### Part 6 round 109, the bar's own anniversary

Done. A bar stores the day of the year and the year of its first plate (`firstDoy`, `firstYear`, set in
`Finished`; a bar already serving takes its next plate's day). On that day in any later year `AnniversaryOn` is
true: `Anniversary` (from `BarTick`) sends a letter in the morning, then from the party hour sends for visitors
once and brings in every regular not on the map (`Regulars.Bring`). Prices are halved in `Finished` with a note in
the review, and `Review` doubles its weight. The inspect pane and the ledger say so. Code: `SushiBar.cs`.

To check locally: build, run install.ps1, restart RimWorld. Serve a plate, then (dev mode) advance a year to the
same day: a letter in the morning, regulars arriving from the party hour, takings at half, reputation moving twice
as fast per review. The bar must be set open that day. Regulars only walk in once some visitor group is on the map.

### Part 6 round 110, the bottle shelf

Done. `OS_BottleShelf` (1x1, 40 wood, Fine Dining research, class `Building_BottleShelf` in the new
`BottleShelf.cs`). `BarMap.DrawShelves` draws one tinted bottle per kept-bottle regular on every shelf, up to six,
three to a tier. Each bottle is +2 beauty on the shelf (`StatPart_FameScroll`). With three or more shown, a bar
within six cells fills seats a tenth faster (`BarProgress.ShelfBottlesNear`, beside `LuckyDraw`), said on the bar's
and the shelf's inspect panes; the shelf also names the keepers. Art: `BottleShelf.png`, `ShelfBottle.png`
(`bottle_shelf` in SushiBarArt.py).

To check locally: build, run install.ps1, restart RimWorld. Build the shelf near a bar: empty at first. When
regulars have bottles kept, bottles should appear on it in place (check they sit on the two tiers and are not drawn
under the shelf: the altitude is BuildingOnTop). Beauty of the shelf may only refresh after it is moved or the map
reloaded. With three bottles the bar's inspect pane should show the following line.

### Part 6 round 111, a round for the bar

Done. In `Finished`, a wealthy-or-richer regular drinking from their kept bottle has a one in four chance, when
other diners are seated, to pour a round: every other seated diner's driver gets `roundFrom` (saved), the bottle is
finished (`Regulars.KeepBottle(diner, false)`, so it leaves the bottle shelf), the bell rings and a message says
so. Each of those diners gives half a star more in their own review ("after a cup poured by X"). The bar counts
`roundsPoured`, shown on the ledger. Code: `SushiBar.cs`.

To check locally: build, run install.ps1, restart RimWorld. It needs a wealthy regular with a kept bottle eating
while others sit, so it is rare; with dev mode, seat several diners and serve the regular last-but-one. Look for
the message, the reviews that follow, and the bottle gone from the shelf.

### Part 6 round 112, the new rival

Done. Winning a feud now records `BarWorld.feudEndTick` and counts `rivalsBeaten`. Fifteen days later, when a
diner sits at a bar of reputation 60 or more, `Rival.NewRival` starts another feud: a new name, standing
60 + 10 per rival beaten (at most 95), points reset, first diner in 3 to 6 days, and a letter. The host's Social
needed to tell a rival's diner is `Rival.SpotNeed`: 8, then 10, 12, at most 14. The ledger line says how many
rivals have been seen off and the Social needed. A feud won before this update is noted at the next seating and
the fifteen days run from then. Code: `BarProgress.cs`.

To check locally: build, run install.ps1, restart RimWorld. Win a feud (or load a save with one won), wait
fifteen days with the bar at 60+: a "new rival" letter. Check the ledger line, and that a host with Social 8 or 9
no longer gets the show-the-door button against the second rival.

### Part 6 round 113, the poached cook

Done. When a rival's review lands and the rival then leads the feud, `Rival.Poach` has a one in two chance to make
an offer to the best cook on the bar's map (Cooking 6 or more): `BarWorld.poached`, two days, price 150 + 10 per
Cooking level, with a letter. The bar's ledger shows a button under the rival line; `Rival.PayBonus` takes that
much unforbidden silver from the map (`Rival.Spend`) and gives the cook `OS_CookBonus` (+8, 6 days). If the two
days pass (`Rival.PoachTick` from `BarWorld.GameComponentTick`) the cook gets `OS_CookTempted` (-8, 8 days).
Code: `BarProgress.cs`, one ledger line in `SushiBar.cs`; defs in `Cooking.xml`.

To check locally: build, run install.ps1, restart RimWorld. Let a rival's diner eat and review while the rival
leads: half the time a letter. Open the ledger, press the bonus button with enough silver: silver gone, mood up.
Try it with too little silver (a refusal message), and let one lapse (mood down after two days).

### Part 6 round 114, the certificate on the wall

Done. `OS_BarCertificate` (class `Building_BarCertificate` in the new `BarCertificate.cs`; minifiable, no
designation category, so it can only be earned). On a bar's next clean bill with `certGiven` false, `Inspection`
drops one boxed at the bar. Installed within six cells of a bar it shows that bar's `cleanBills` and `cleanRun`
(clean bills in a row, new). While the bar's `cleanNow` is true, `BarMap.DrawCertificates` draws a gold seal over
it and it is +6 beauty (`StatPart_FameScroll`); after a failed inspection the seal is the dull grey one in the base
texture. A fine that comes after three or more clean bills in a row is halved, with a message; any fine resets the
run. Art: `Certificate.png`, `CertificateSeal.png` (`certificate` in SushiBarArt.py).

To check locally: build, run install.ps1, restart RimWorld. Pass an inspection: a boxed certificate by the bar and
a message. Install it near the bar: gold seal drawn on the frame in the right place, inspect text with the counts.
Fail an inspection: seal dull. Bars with clean bills from before this update get the certificate at their next
clean bill and start their run from zero. Check the minified item installs like other furniture.

### Part 6 round 115, closing clean

Done. Round 93's closing-up already wiped the ring's filth, but only the host did it. Now `Scrubber()` picks the
host or, if they are not fit or free, the apprentice, and `CloseUp` uses it. While `inspectionWarned` is true (from
the inspector's letter until the visit) the bar has a Scrub down button (`ScrubNow`): the same job, forced, at any
hour while nobody is seated. When a scrub finishes with the inspector expected, `ClosedUp` reports what is left:
all clear, or how many stacks of food are going off in the ring. Icon `ScrubDown.png` (`scrub_down` in
SushiBarArt.py). Code: `SushiBar.cs`.

To check locally: build, run install.ps1, restart RimWorld. After the "Inspector tomorrow" letter the bar should
show Scrub down; press it with filth in the ring: the host walks over, wipes for ten seconds, filth gone, a message.
Draft or down the host and press again: the apprentice goes. Leave rotting food in the ring: the message names it.

### Part 6 round 116, season on the fish

Done. The existing postfix on `CompRottable.CompInspectStringExtra` (`Cooking.RotInspect_Post`) now also adds, for
any raw fish (`FishTiers.Of` 0 or more), a line from `Cooking.SeasonOf`: its tier, and "In season now", "Out of
season" or "Best in <season>", from `FishTiers.BestSeason`/`InSeason` and `BarProgress.SeasonIndex`. Sashimi cuts
and other seasonless fish say so. The label is not changed (inspect pane only). Code: `Cooking.cs`.

To check locally: build, run install.ps1, restart RimWorld. Select a stack of raw fish lying on the map: the pane
should show the tier and season line under the rot lines, and agree with the catch board's "at their best this
season" list. It only shows for spawned fish, not ones carried or in a trade window.

### Part 6 round 117, first of the season

Done. `BarWorld.FirstOfSeason(map, fish)` is true the first time in a season (year:season:defName, last sixty
kept in `firstOf`) that a dish of a fish at its best this season is served at any bar. In `Finished` that triples
the tip (at least 0.3 of the price), adds a point of reputation, a note in the review and a message. A rival's
diner does not count. Code: `BarProgress.cs`, `SushiBar.cs`.

To check locally: build, run install.ps1, restart RimWorld. Serve a dish made of a fish the catch board lists as
at its best this season: message and "the first ... of the season" in the review, once. A second plate of the same
fish that season: nothing. A different in-season fish: again once.

### Part 6 round 118, the proper fireworks

Done. The festival's fireworks no longer use the game's micro sparks. `BarMap.Burst(pos)` records a burst (place,
real time, colour by turns; not saved, at most 24), and `BarMap.DrawBursts` (from `MapComponentUpdate`) draws
each as a painted texture with the MoteGlow shader at the MetaOverlays altitude, growing from 0.8 to 6 cells over
1.5 real seconds and fading through `FadedMaterialPool`. `Festival` calls it once per firework with the new sound
`OS_Bar_Firework` (thump and crackle, two clips). The lightning glow on the ground is kept. Art:
`FireworkRed/Gold/Blue.png` (`fireworks` in SushiBarArt.py); sound: `Firework1/2.wav` (`firework` in BarAudio.py).

To check locally: build, run install.ps1, restart RimWorld. Hold a festival night with enough plates at four and a
half stars, or in dev mode set the bar's `fireworks` to 10: ten bursts over the bar in three colours, each with a
bang. Things to look at: that the bursts glow rather than show a dark square (MoteGlow with a faded material is
untried), their size against the bar, and the sound's loudness against the bell.

### Part 6 round 119, the festival dish

Done. `FestivalStyle` is grilled for the midsummer festival (day of year under 30) and stew for midwinter;
`FestivalDish(def)` is true for a dish of that style on the night. In `Finished` such a plate is priced a quarter
dearer with a note in the review, and counts as two plates (stars twice) in `festivalPlates`/`festivalStars`. The
morning letter names the dish and the bar's pane shows it during the night. Code: `SushiBar.cs`.

To check locally: build, run install.ps1, restart RimWorld. On a festival night serve the named style: reviews say
"the festival's dish", the plate count on the pane goes up by two, takings are higher. Two such plates at 4.5
stars should now be enough for the fireworks.

### Part 6 round 120, the tea set

Done. `OS_TeaSet` (jade tea set, stack of one, not used up) and the recipe `OS_CarveTeaSet` (30 jade, Crafting 6,
at a crafting spot or sculptor's table, Fine Dining research). In `Finished`, a ceremony with a set in the bar's
ring (`InReach(TeaSetName)`) gives a star and a half instead of one, says "in the jade set", and the host learns
300 Artistic experience. The bar's pane says when a set is in reach and the ceremony is on. Art: `TeaSet.png`
(`tea_set` in SushiBarArt.py). Vanilla has no porcelain, so it is jade only.

To check locally: build, run install.ps1, restart RimWorld. Check the bill appears at a crafting spot and the
sculptor's table and makes one set. Put it in a stockpile in the bar's ring with the ceremony on and a host who
can make it; serve a magnate or the critic: the review should say "in the jade set". The set must not be consumed.

### Part 6 round 121, matcha

Done. `OS_Matcha` (does not deteriorate, stack 75) and the recipe `OS_GrindMatcha` (6 tea leaves to 3, at a stove
or the sushi counter, Fine Dining). `BeginCeremony` takes a measure of matcha before a pot (`lastMatcha`, the
driver's `matcha`), and a whisked ceremony is worth half a star more on top of the ceremony and the tea set.
`Side` for a raw dish offers aged soy first, then a dusting of matcha (0.75 star), then the plain set (0.5). A
pot of tea still works for the ceremony when there is no matcha. Art: `Matcha.png` (`matcha` in SushiBarArt.py).

To check locally: build, run install.ps1, restart RimWorld. Grind matcha, put it in the ring. With sides set out,
raw dishes should go out "with a dusting of matcha" and use one each (so a ring with matcha in it stops using the
plain wasabi sets on raw dishes until the matcha is gone). A ceremony should say "whisked matcha" and use one.

### Part 6 round 122, the tea break

Done. `TeaBreak` (from `BarTick`): in the hour before opening, once a day, the host is ordered to drink an
`OS_TeaCup` lying in the ring (after the family meal: it waits while the host's job is Ingest). When the host is
then seen with the `OS_TeaCalm` hediff, `collectedDay` is set. In `Finished`, the first wait over 1200 ticks that
day costs no stars and the review says so (`Collected`, `collectedUsed`). The bar's pane shows it. No cup in the
ring: nothing happens that day. Code: `SushiBar.cs`. (Only the host, not the cook: the wait is the host's.)

To check locally: build, run install.ps1, restart RimWorld. Leave cups of green tea (poured from a pot, the
colonists' kind) in the ring: an hour before opening the host walks over and drinks one, "Collected" floats up,
the pane says so. Make a diner wait long: no star lost, once. Check it does not fight with the family meal.

### Part 6 round 123, iced tea

Done. In `Finished`, a diner given a pot of tea in summer (`BarProgress.SeasonIndex` 1) at a bar with an
`OS_IceBlock` in its ring has it poured over ice: the review says so, the tip is as for sake (x1.33 through
`drank`), `icedTeas` counts it for the ledger, and one time in four a block is used up. The new recipe
`OS_PourIcedTea` (a pot and a block at a stove or the counter) fills four cups, at any time of year. Code:
`SushiBar.cs`; def in `Cooking.xml`.

To check locally: build, run install.ps1, restart RimWorld. In summer keep cut ice in the bar's ring (an ice box
in the ring will do) and pour tea: reviews should say "with tea poured over ice". Check the new bill makes four cups.

### Part 6 round 124, the bad debts

Done. Once a day (`BarWorld.GameComponentTick`) `Regulars.BadDebts` writes off the tab of any regular not on a
map who has not come for fifteen days (`regularSeen`): the tab is zeroed, added to `BarWorld.writtenOff`, the
regular goes on `cashOnly`, and a message says so. In `Finished` such a regular is not put on the tab again (their
plate is paid at once) and the review says "paid in advance, as they do now". The ledger has a line with the
total written off and who pays in advance. Code: `BarProgress.cs`, `SushiBar.cs`.

To check locally: build, run install.ps1, restart RimWorld. With tabs on, let a regular with a tab stay away
fifteen days (dev mode: advance time): a message, the ledger line, and at their next visit silver is paid at once.

### Part 6 round 125, the credit limit

Done. `tabLimit` (50 to 500, default 200, saved) with a slider on the menu under "Let regulars run a tab" (shown
only while tabs are on; the menu's scroll height grew by 50). In `Finished` the part of a plate's price past the
room left on the regular's tab is paid in silver at once, with a note in the review. `GenerousTabs` (tabs on,
limit 300 or more) shortens the time before a regular who may run a tab comes again by a sixth
(`Regulars.Arrive`). Since a tab is settled at each visit, the limit in practice caps what one visit may put on it.
Code: `SushiBar.cs`, `BarProgress.cs`.

To check locally: build, run install.ps1, restart RimWorld. Turn tabs on: the slider appears and moves in tens.
Set it to 50 and serve a regular a dear plate: part on the tab, part paid, said in the review. Set 300+: the label
says generous. The sooner return is hard to see; trust the ledger's visit days over a few weeks.

### Part 6 round 126, cards on the ledger

Done. The ledger has a table of the regulars, drawn above the takings: one row each with the usual, the
stamps on the card (of 10), the tab ("pays first" for one whose debt was written off, "clear" for none),
whether a bottle is kept, and the birthday as a day of the year, with today's day in the heading. Whoever
owes most is first, then whoever has most stamps. `Regulars.Cards()` and `Regulars.StampsOn(p)` in
`BarProgress.cs` only read; `Dialog_BarLedger.CardsTable` and `CardRow` in `SushiBar.cs` draw. Nothing
new is saved. No defs, art or sound.

To check locally: open the ledger of a bar with regulars and see the table, the columns lined up and
long dish names cut short with a tooltip on hover; a bar with no regulars shows no table; a regular with
a written-off debt reads "pays first"; the window still scrolls to the last review.

### Part 6 round 127, the gold card

Done. A regular with thirty stamps (three cards filled) holds a gold card; a message says so on the
thirtieth plate. In a queue they have the next seat before anybody, ahead of the host's greeting
(`GoldInQueue`). Once a season (15 days), when they are seated, one of the party they came with is a
friend of means (`Regulars.GoldGuest`, `GoldSeated`): that pawn's id goes into `BarWorld.magnateIds`
(the last 12 are kept), `Diners.Purse` reads it and returns Magnate, and the friend goes to the head of
the queue. `goldIds`/`goldTicks` on `BarWorld` remember when each gold regular last brought someone.
The ledger's table reads "gold, N" in the stamps column. The existing banquet "patron" is a different
thing and is untouched, so the idea's word "patron" was not used. Needs the loyalty card ticked. No
defs, art or sound.

To check locally: with the loyalty card on, get a regular to 30 stamps (dev: edit the save's cardStamps)
and see the message; fill the bar so a queue forms with that regular in it and see them seated first;
see the "brought along" message when they sit, the friend described as a magnate and seated next, and
no second friend within 15 days; an old save loads without errors (three new lists).

### Part 7 step 1, specimens

Done. `Source/FishGrade.cs` (new). Every caught fish and every sea creature is one of seven grades (trash,
poor, ordinary, good, excellent, prize, legendary; 6/16/44/20/9/4/1 in a hundred) with a look for each
grade but ordinary: scarred or sickly; nicked or dull; glossy; vivid; gilded or sapphire; pale, rainbow or
blackened. The look is painted onto a copy of the creature's own picture at run time (`Repaint`: a blit to
a render texture, read back, recoloured pixel by pixel, slashes and blotches added), so it works for any
mod's fish. Items: `CompFishGrade` is added to every fish def at startup (`Attach`); label, inspect line,
stacks only with its like, price by grade (`GetStatFactor`), repainted picture printed over the plain one
on the ground (`PostPrintOnto`); `Dishes.Judge` moves a dish a step or two by `FishGrade.MeanGrade`.
Creatures: hediff `OS_FishGrade` (`Hediff_FishGrade`, def in `staged/files/Defs/Cooking.xml`) given in a
postfix on `Pawn.SpawnSetup` to aquatic animals (`SeaCreatures.IsAquatic`), stages scale meat, value and
damage taken; drawn through a postfix on every `PawnRenderNodeWorker.GetMaterial`, as `Ghostly.cs` does,
with the repainting done in `FishGrade.MainThread` (called from `ShipFleet` `GameComponentUpdate`).

To check locally (all of it is unverified): the startup log says how many kinds of fish come in grades;
caught fish show "(poor, nicked)" and the like, stack only with their like, and are priced by grade; a
graded fish on the ground looks different from a plain one and the overlay sits exactly on it (if the
fish's def turns its picture at random on the ground, the overlay will be askew: say so and it will be
fixed); sea animals show "specimen (legendary, rainbow)" in the health tab and are drawn so, alive and as
corpses, with no error spam and no stutter when many surface at once; a legendary one gives about twice
the meat; old saves load, their fish all ordinary. Dev: spawn a few dozen of one sea animal to see the looks.

### Part 7 step 2 round 1, the Devil Whale's wake

Done. `LeviathanSea.wakeUntil` (saved) is set in `End()` by `StartWake()`: one day after an unprovoked
pass, two if it rose, three if it died there. While `AnyWake()` is true `FishGrade.RollGrade` takes the
better of two rolls. A message when it leaves; `WakeLine()` on the catch board counts the hours.

To check locally: dev-summon the whale, let it pass; see the message, the catch board's line, and that
fish caught in the next day are noticeably better graded; the wake ends on time and survives save/load.

### Part 7 step 2 round 2, pilot fish

Done (this was "Barnacle fish"). Two or three gilded fish of one random kind swim at the passing Devil
Whale's flank (`SetPilots`, `PilotPos`, drawn by `LeviathanDrawer.DrawPilots` with the fish item's own
picture). A player's swimmer or boat within 2.6 cells of one takes it (`PilotCheck`, `TakePilot`): 3 to 6
fish of that kind, prize (1 in 5 legendary), into their inventory or the water; 1 chance in 3 the whale
rises. `pilotLeft`, `pilotSide`, `pilotFish` are saved. None under the sea.

To check locally: dev-summon the whale; see the small gold fish keeping pace beside it (if their picture
points the wrong way or is too small, say so); bring a boat or swimmer to them without crossing ahead of
the head; get the fish and the message; sometimes it rises. No fish drawn once it rises or dives.

### Part 7 step 2 round 3, the omen

Done (this was "Whale song before the storm"). The storm's roll no longer calls `Arrive()` at once: it
calls `Omen(tick)`, which plays the wail, shows a message and sets `omenAt` (saved) 2500 to 5000 ticks on;
`MapComponentTick` calls `Arrive()` when that comes, storm or no storm, unless it has been slain meanwhile.
Dev summons are not delayed.

To check locally: with the leviathan setting high and a storm on, wait for the message and the far wail,
then see it arrive one to two hours later; save and load between the two and see it still come.

### Part 7 step 3 round 1, the ledger tidied

Done. The ledger's dozen loose lines are grouped under headings in `Dialog_BarLedger`: THE HOUSE (dish of
the house, first plate, iced tea), THE STAFF (tips jar, last jar, cooks praised), THE RIVAL (its line and
the bonus button), THE REGULARS (tabs, bad debts, rounds, birthdays, then the cards table), TAKINGS. A
heading with nothing under it is not shown (`Section`). Nothing new is counted or saved.

To check locally: open the ledger of a young bar (few headings) and an old one (all of them); the poach
button still works; the window still scrolls to the last review.

### Part 7 step 3 round 2, the menu tidied

Done. `Dialog_BarMenu`'s controls are sorted under headings (`MenuHead`): HOURS, PRICES, DRINKS AND SIDES,
REGULARS, BOOKINGS AND OCCASIONS, THE KITCHEN, THE DISHES. Every control is the same line it was, moved;
the scroll height is 200 more for the headings.

To check locally: open the menu; every tick and slider that was there still is and still works; the list
scrolls to the last dish with a little room to spare (if it is cut off, raise `1260f`).

### Part 7 step 3 round 3, specimens at the bar

Done. `CompDish.grade` (saved as `osSpecimen`; set in `Dishes.Judge`) is Legendary, Prize or Trash when
the mean grade of the fish in the dish is 5.5 or more, 4.5 or more, or 0.75 or less; else Ordinary. It is
in the dish's inspect text, and dishes of different grades do not stack. `Serve` passes it on
(`lastGrade`, the driver's `specimen`), and `Finished` adds a star and 50% on the price for legendary,
half a star and 20% for prize, and takes half a star for trash, with words in the review.

To check locally: cook from a stack of legendary fish (dev: spawn fish until one is) and see the dish say
so; serve it and see the review's words and the higher price; ordinary dishes unchanged; old saves load.

### Part 7 step 4 round 1, swimming fish

Done. Decision: not a generated animal def per fish (defs made in code after loading need corpses, hashes
and bodies made by hand and cannot be tested here) but ONE kind, `OS_Fish`, whose every pawn is some
catchable fish. `Source/FishSwim.cs` (new): `FishPawn : Pawn` holds `fish` (saved), chosen in `SpawnSetup`
by `FishSwim.Pick(map)` from the map's own fish if `FishTiers.SwimsHere` finds any (else any fish),
weighted 6 / 3 / 1.2 / 0.3 by tier; its labels are the fish's; `ButcherProducts` gives only that fish,
half its meat amount in number (1 to 40), carrying the pawn's grade and look. Drawing: where the kind's
plain picture (`Textures/OpenSeas/Cooking/SwimFish.png`) would be drawn, `FishGrade.Part_Post` puts the
fish item's own material (`FishSwim.Base`), then the specimen's look. `SeaLife.Build` lists the kind as
common, weight 2.5, shoals of 2 to 4, so `Surfacing` brings them up. Defs (race on the Snake body, kind)
in `staged/files/Defs/Cooking.xml`.

To check locally: startup has no red errors about `OS_Fish` (the race is the riskiest part: the Snake
body, `useMeatFrom` Cobra, one life stage); on a sea map fish surface in small shoals, named for real
fish ("tuna"), drawn with the fish item's picture, swimming and keeping to water; the health tab shows
the specimen; kill and butcher one and get that fish, of its grade, and no meat or leather; save and load
keeps what fish each is. Dev: spawn pawn kind "fish". Known gaps: every fish is the same size; a shoal
is mixed kinds; the corpse's label may still say "fish corpse".

### Part 7 step 4 round 2, shoals, announcements and the board

Done. A shoal is one fish: `FishSwim.Pick` gives the same fish to every `FishPawn` that reaches the same
map in the same tick. A prize or legendary one is announced when it comes up (`Announce`, from
`FishPawn.SpawnSetup`). The catch board has a line of what is swimming now, with the best specimen of
each kind (`SwimmingLine`).

To check locally: a shoal that surfaces is all one kind; dev-spawn fish until a prize one appears and see
the message; the catch board's line matches what is on the map and goes when they dive.

### Part 7 step 4 round 3, taking the swimming fish

Done. `FishSwimMap` (a MapComponent in `FishSwim.cs`, every 60 ticks): a `FishPawn` with a Hunt
designation is scooped alive by any player humanlike or vehicle within 2.2 cells (its `ButcherProducts`
at full efficiency into their inventory, else on the ground by them), and a `FishPawn`'s corpse lying in
sea water, not forbidden, is taken aboard the same way at 0.8. A mote says what was taken. Hunters can
still shoot a marked fish as any animal. Nets are unchanged (they do not catch `FishPawn`s).

To check locally: mark a swimming fish for hunting; a hunter on shore or deck shoots it; sail or swim
within two cells of a marked fish and it is in the hold as fish of its grade; a shot fish floating out
of reach is picked up by a passing boat; forbidding the corpse stops that.

### Part 6 round 128, the talk of the town on the board

Done. The catch board has a line for each bar with a dish being talked about in town: the dish, the bar,
how long the talk has left (`talkUntil`), and how many plates of it are in store, or a warning if none.

To check locally: get a five-star plate to start the talk (a quarter of the time); the board shows the
line with hours counting down and the right plate count; it goes when somebody has come for the dish.

### Part 6 round 129, bad word of mouth

Done. `illUntil`, `illFaction` (saved) and `IllTalk` on the bar. In `Finished`, a one-star review (not a
feast, banquet, critic or the rival's diner) is repeated in town one time in three: for a day the seating
chance is x0.6. While it lasts, a diner of the same faction served with a host at the bar has the plate
on the house (the tip still paid) and the talk ends. Messages for both; a line in the bar's inspect text.

To check locally: force one-star reviews (stale fish, high prices) until the message comes; seats fill
slower for a day; seat one of the same faction with a host present and see the comp and the talk end.

### Round 130 (leviathan round), the Devil Whale's record

Done. `OceanWorld` counts `whaleSeen` (in `Arrive`), `whaleRisen` (`Provoke`), `whaleDriven` (`Wounded`)
and `whalePilots` (`TakePilot`), all saved. The catch board shows `LeviathanSea.RecordLine()` once it has
come at least once, and `PilotLine()` while it passes with pilot fish. Counts start from this update.

To check locally: summon it, let it pass, provoke it, drive it off; the board's line counts each.

### Part 6 round 131, signed pages

Done. In `GuestBook.cs`: a line said by the critic or a magnate is stored with the prefix "[sealed] "
(`Seal`, `Signed`). In `Heard` a sealed line of four stars or more takes the day's page from an unsealed
one; like against like, the better stars win. `Flush` drops the oldest unsealed entry when the book is
over a hundred. `Beauty` counts a sealed entry as three. The stand's inspect text counts the sealed pages.
Nothing new is saved (the mark is in the entry's text).

To check locally: serve the critic or a magnate four stars or better on a day with a guest book; next
day the entry begins "[sealed]"; the entries count and beauty on the stand follow.

### Part 6 round 132, reading the book

Done, as a passing glance and not a job. `Building_GuestBook.TickRare` (the def now has `tickerType`
Rare): a free colonist within 3 cells, awake and not drafted, reads once a day at most (1 in 4 each rare
tick): +0.08 joy, a mote, and for those with Cooking 6 or more the thought `OS_ReadGuestBook` (+3, a day).
The idea's "a line about their own dish" was dropped: entries do not record the cook.

To check locally: a guest book with entries by a path colonists use; "Reads the guest book" floats over
one now and then; a cook has the mood. A book built before this update may not tick until rebuilt.

### Part 6 round 133, stars under the name

Done. `Building_SushiBar.UnderName()` gives "* * * *" (one star per 20 reputation, 1 to 5) and one word
for tonight (banquet, wedding, festival, anniversary, birthday, happy hour); `BarMap` draws it 15 pixels
under the name with `GenMapUI.DrawThingLabel`. Stars are asterisks because the game's font may lack a
star glyph. Nothing saved.

To check locally: name a bar and show its name; the stars follow reputation; the word appears at happy
hour and on a festival day; the two lines do not overlap at the zoom levels where the name is shown.

### Part 6 round 134, poaching the crowd

Done. `PoachCrowd()` in `BarTick`: an open bar whose `PriceNow` is at most 0.8 of another bar's on the
same map takes the newest of that bar's `following`, once a day (`crowdDay`, saved). A message, and
`wonLine` / `lostLine` (saved) shown under THE HOUSE in each ledger. It compares the menu's price slider,
not single dishes: the bars have one price level each. `BarMap.bars` is now public.

To check locally: two bars on a map, one with a following (five-star diners); set the other's prices a
fifth lower; one follower a day changes sides, with the message and both ledger lines.

### Part 6 round 135, followers' night

Done. A "Followers' night" button on a bar with 10 or more in `following`, once a season (`FansEvery`).
It sets `fansNightDay` (saved, with `fansNightTick` and `fansNightMade`); while `FansNight` holds,
`PickGuest` weighs a follower 60 times a stranger (not strictly every seat), a follower's tip is doubled
in `Finished`, and the first follower to give 4.5 stars or more is made a regular by the new
`Regulars.Welcome`. The line under the bar's name reads "followers' night". Art:
`Textures/OpenSeas/Cooking/FollowersNight.png` (`followers_night()` in `SushiBarArt.py`).

To check locally: two bars on a map; get one a following of ten (dev: many five-star diners); press the
button; that day its seats fill with followers, their tips are doubled ("on followers' night" in the
review), one becomes a regular; the button then counts down fifteen days.

### Part 6 round 136, the pointed-at fish, cooked to order

Done (named apart from the older "cook to order" button, which is for styles). `PointOrders()` in
`BarTick`: for each seated unserved diner with a `PointedAt` fish and no `DishOf` it, once a diner, a
one-plate bill of the diner's style (raw if none) goes to the top of the nearest table that can make it
(`RecipeFor`), its `ingredientFilter` disallowing every other fish in `FishTiers.AllFish`. A mote and a
message. Menu tick `cookPointed` (saved, default on) under THE KITCHEN. Not done: the knife on the ticket.

To check locally: a stocked tank by the bar; when a diner points and there is no dish of that fish, a
bill appears at the top of the counter's list with only that fish allowed, and a cook makes it; turn the
tick off and nothing is ordered. Check that the bill's filter really restricts the fish (the recipe's own
fixed ingredients must still be allowed).

### Part 6 round 137, the fish they did not get

Done. In `Finished`: a diner with a `PointedAt` fish whose plate was of another fish loses half a star
("and not the X they pointed at"), unless a host is there and `Sake()` finds a bottle (sake poured, one
in reach): then one bottle is used, on the house, and the half star is kept. It does not track who the
fish was sold to; any plate that is not of their fish counts.

To check locally: a tank by the bar, a diner who points, and only dishes of other fish in stock; the
review says so and loses half a star; with sake poured and a host, a bottle goes and the star stays.

### Part 6 round 138, feeding time

Done, without a job. `FeedTanks()` in `BarTick`: once a day, open, host there, tank in reach
(`BarProgress.TankNear`), 3 `OS_FishScraps` in the stock ring are used and `tankFedDay` (saved) is set.
`TankFed`: half the diners add half a star. `TankStarved` (3 days unfed): half a star off every review
and the tank's price lift is lost. A line in the bar's inspect text. Changed from the idea: a quarter
star became half a star half the time (stars go in halves), and starved fish are listless rather than no
longer live (the tanks' rot-holding is per map, not per bar).

To check locally: a bar with a stocked tank and trimmings in the ring: "Feeding time" floats once a day
and three trimmings go; take the trimmings away for three days and reviews say "listless", prices lose
the tank's lift; put them back and the message says the fish are lively again.

### Part 6 round 139, tank fish swim

Done. `BarMap.DrawTankFish()` (called from `MapComponentUpdate` before the bars check): for each tank
def (`BarProgress.TankDefs`) in view, each fish stack in its cells is drawn as one half-cell quad of the
fish item's own material, with its specimen look (`FishGrade.VariantNow`), moving on a slow loop over the
tank and flipped to face the way it goes. Six at most a tank. The painted fish on the tank's own picture
are still there underneath.

To check locally: put two kinds of fish in a tank; two small fish of those kinds swim over it; a graded
one shows its look; they stay inside the tank's outline (if they stray or sit under the glass, the loop
size and the altitude in `DrawTankFish` are the two numbers to change).

### Round 140 (leviathan round), ambergris

Done. New item `OS_Ambergris` (Cooking.xml; art `Ambergris.png` from `ambergris()` in SushiBarArt.py).
`LeviathanSea.LeaveAmbergris()` is called from `StartWake()` when the whale neither rose nor died: one time
in two it places 6 to 12 in open, unfogged sea water within 28 cells of the sea's centre, with a message
that points at it. Never under the sea (`Under`). At the bar (`Finished` in SushiBar.cs) a wealthy diner, a
magnate or the critic, not at a banquet, uses one from the stock ring (`InReach`) and the review is a star
better, "finished with a shaving of ambergris".

To check locally: summon the whale and let it pass untouched a few times; about half the time a lump is
left in the water and the message jumps to it. Haul it near a bar, serve a wealthy diner: one is used and
the review says so. Check that an item placed on deep water can be reached and hauled at all; if not, it
needs placing next to the shore or scooping like the swimming fish.

### Part 6 round 141, freshness on the plate

Done. `CompDish.age` (saved "osAge", -1 on old dishes) is set in `Dishes.Judge`: the rot progress, in
days, of the oldest ingredient of the dish's main fish. `CompDish.MadeOf()` words it ("live mackerel",
"mackerel landed that day", "day-old cod", "two-day-old cod") and the inspect pane uses it.
`PreAbsorbStack` keeps the oldest age on a merged stack and drops "live" unless both were. Frozen fish
does not age, so it reads younger than it is. At the bar `Serve` sets `lastLive`, the diner's driver keeps
`liveCut`, and `Finished` adds "cut from live <fish>" to the review, with a floating line three times in
ten.

To check locally: cook one dish from tank fish, one from fresh fish and one from fish left out two days;
select each and read "Made of". Serve the live one at a bar and read the review. Dishes cooked before this
update say only the fish, as before.

### Part 6 round 142, cold chain alert

Done. New file `Source/ColdChain.cs`: `Alert_ColdChain` (the game finds alerts by class, nothing to
register). Every 250 ticks `Look()` goes over the player's home maps and collects: tanks, show tanks and
ice boxes that hold fish and carry a Deconstruct or Uninstall designation; ice boxes holding fish with no
roof while the outdoor temperature is over 15; and live fish (`FishTiers.Live`) off a tank and off ice,
somewhere warm enough to rot, with rot progress past half of `-LiveRot`. The explanation counts each
kind. High priority.

To check locally: mark a stocked tank for deconstruction (alert appears, click jumps to it; cancel and it
goes within a few seconds). Build an ice box outdoors in summer with fish on it. Take a live fish out of
a tank and drop it on the floor: the alert should appear after about half an hour of game time. Not
checked: whether the half-way mark matches how fast live fish really run down.

### Part 6 round 143, the ice house

Done, without marking a room: in `IceCutting.cs`, `InIceHouse(block)` is true for a block of ice that is
roofed, on stone (`Stone`: rough rock, `_Smooth`, `Flagstone*`, `Tile*` but not gold or silver), in a
room that is not outdoors, and not in an ice box. `KeepIceHouse(map)` runs next to `BarProgress.KeepIce`
(every 250 ticks) and takes back four fifths of the melt (`HouseFactor` 0.2). `IceHouseLine` is added to
the inspect pane by `Cooking.RotInspect_Post`: the pace and the days left at the room's temperature now.

To check locally: put blocks on a stone floor under a roof indoors and others on wood; the first say "In
an ice house" and their days-left falls five times slower. A block in an ice box still says the ice box
line. Check modded stone floors: only the defName patterns above count as stone.

### Part 6 round 144, shaved ice

Done, as something made at the counter when the plate is finished, not as an item with a bill. In
`Finished` (SushiBar.cs): when it is over 25 outdoors and not a banquet, with `RawBerries` (two or more)
and a block of ice in reach (`InReach`), the diner gets shaved ice: two berries are used, and a block is
used for every ten bowls (`shaveLeft`, saved). Half a star, "and shaved ice with berries after, on a hot
day" in the review, three silver on the bill, and the tip is half as much again (at least 10 percent
first). No toggle: forbid the ice or the berries to stop it.

To check locally: in summer over 25C put berries and an ice block by an open bar; each review mentions
the shaved ice, berries drop by two a diner and a block goes every ten diners. Below 25C nothing happens.

### Part 6 round 145, the shopping list

Done. `Building_SushiBar.ShoppingLine()` repeats the reckoning of `StandingOrders` without placing bills:
for each dish that sold and is short of the standing number it takes the recipe (`RecipeMaking`) and, for
every ingredient whose filter allows any fish, adds `CountRequiredOfFor` times the shortfall: under the
fish's own name if the filter allows just one kind, under "any fish" otherwise. Each is set beside
`Building_CatchBoard.Count` for the map, and marked SHORT if there is less. The catch board adds one line per bar
after the swimming line.

To check locally: set standing orders to 3, sell a few dishes, let stock run down, and read the catch
board: the line names the fish and counts. Empty the store of fish: it says SHORT. Not checked: whether
the counts read sensibly for recipes that take fish by nutrition and not by number.

### Part 6 round 146, par levels by dish

Done. On the bar: `parDefs`/`parN` (saved, kept in step on load), `ParOf(dish)` (own number or the
slider's), `SetPar`, `HasPar`, `MatchYesterday()`; `lastCounts` beside `lastDefs` counts each dish sold
on the last selling day (`Sold`). `StandingOrders` and `ShoppingLine` use `ParOf(dish) - have`. On the
menu each dish row is now drawn by hand: the tick box on the left, then "-", "auto" or "keep N", "+" on
the right; a "Match yesterday" button above the rows. The slider stays the master switch: at nothing, no
orders are placed whatever the rows say. The morning message still says "to keep N of each" with the
slider's number.

To check locally: open the menu; rows should line up with a minus, a number and a plus at the right edge
and still tick on and off, with the dish description as tooltip. Set one dish to keep 5 and another to
0, slider at 2: next morning's bills ask for 5, none, and 2 of the rest. Press Match yesterday after a
day's trade. Old saves: every dish starts on auto.

### Part 6 round 147, second pair of hands

Done. `secondHands` (saved) on the bar. In `RushOrder`, once the host has taken the forced cooking job,
an apprentice who is `Fit` changes places with them at once (`covering = true; secondHands = true`) with
its own message. `StandIn` leaves them changed while the cook's current job is a player-forced `DoBill`;
after that the usual covering rule gives the bar back when nobody is sitting. In the diner's wait toil
nobody is served before 300 ticks of waiting while `secondHands` is set. In the review code the one
serving learns 120 Social a plate, not 60.

To check locally: with an apprentice set, press "Rush it": the message names the apprentice, they walk
to the post and serve, a little slower; when the dish is cooked and the seats are empty the host is host
again. Not checked: whether the forced job reads as `DoBill` for the whole cook (hauling ingredients is
part of the same job in the base game, so it should).

### Part 6 round 148, cooked in front of you

Done. The bar keeps `rusher` (a saved reference) and `rushedAt`, set in `RushOrder` when the host takes
the cooking job. In `Finished`, the first plate whose `cookName` is the rusher's short name, served
within 7500 ticks of the rush, clears `rusher`; if their Cooking is 8 or more it is half a star and the
review says "made by <name>'s own hand while they waited". It cannot tell that plate from an older one by
the same cook that happens to be served first.

To check locally: with a host of Cooking 8 or more, rush an order and read the review of the diner who
gets that plate. With a host under 8 nothing is added.

### Part 6 round 149, menu to read

Done. New building `OS_MenuStand` (Cooking.xml, Furniture, 25 wood; art `MenuStand.png` from
`menu_stand()` in SushiBarArt.py). `BarProgress.MenuStandNear(bar)` is the usual `Near` check (within the
decor radius of the bar, not of the bench). In `Finished`, a diner whose taste was not met and who would
have lost half a star loses nothing when a stand is near, and the review says "having read the menu and
chosen from it (they had hoped for ...)". `Sold` still records the taste as unmet. Nobody walks to the
stand to read it: it works by being there.

To check locally: build a menu stand by a bar, stock only one style, and read the reviews of diners who
wanted another: no "though they wanted", no half star lost. Check the stand's picture and that it can be
built from the Furniture tab.

### Round 150 (leviathan round), the omen on the board

Done (the list's third idea; "Old iron" was passed over again because it is picture work on the whale).
`LeviathanSea.OmenOn`, `OmenOver(map)` and `OmenLine()` in Leviathan.cs. The catch board adds the line
after the wake line. `Building_SushiBar.PatienceAt` halves patience while the omen is on, and the bar's
inspect pane says so. The omen lasts one to two hours (as set in `Omen`), so this is a short squeeze.

To check locally: summon the storm that calls the whale, and in the hour or two before it comes read the
catch board and select a bar; diners already waiting give up sooner.

### Part 6 round 151, queue number

Done. `BarMap.MapComponentOnGUI` has a second pass that draws "#n" over each pawn in every bar's
`queue` (same zoom limit as the bars' names). `Building_SushiBar.QueueWait(place)`: nothing if a seat is
free for them, otherwise 750 ticks for every full bar of people ahead, plus one sitting. The inspect pane
adds "Queue: N waiting for a seat. The last of them has about M minutes to wait." (ticks / 41.67).

To check locally: fill a bar so a queue forms; numbers sit over the queuers' heads and move up as people
are seated; the selected bar gives the count and the wait. Check the number does not sit on top of the
pawn's own name label (it is drawn above the head, the name below the feet).

### Part 6 round 152, move the house

Done, for any bar that has served nothing (not only a long one). `OlderBars()` lists the map's bars with
`served > 0`; the gizmo "Move the house here" shows when there is one, opens a float menu of them, then a
confirmation. `MoveHouseFrom(old)` refuses if the old bar has anyone seated or queueing; otherwise it
copies every instance field declared on `Building_SushiBar` by reflection (all but `seats`, `queue`,
`queued`, `queueTea`), then destroys the old bar with `DestroyMode.Deconstruct`. Regulars and gold cards
live on `BarWorld`, so they need no moving.

To check locally: build a long bar beside an established bar, press the button on the new one, confirm:
the new bar has the name, host, reputation, ledger and menu settings; the old one is gone and its
materials dropped. Then run a day's trade and watch the log for errors: a field that should not have
been carried (a timer, a seat-sized list on a bar of another length) would show up here. This is the
least certain part.

### Part 6 round 153, two hosts

Done. `twoHosts` (saved), toggled by the "Second host" gizmo on a bar of five seats with an apprentice.
`SecondWanted`, `SecondPost` (two cells along `Rotation.RighthandCell` from the interaction cell, either
side, else the host's own cell), `SecondAtPost`, `CallSecond()` (from `CallHost`, gives the apprentice
the `OS_TendBar` job at the second post). `JobDriver_TendBar` no longer ends for the apprentice while
`SecondWanted`. Seats fill at 1.5 times the chance while `SecondAtPost`. In `Finished` every other plate
(`served % 2 == 1`) is the apprentice's: named in the review, credited in `JarNote`, 60 Social learnt.
"Twice as fast" in the idea became "seats fill half as fast again", since serving itself takes no time.

To check locally: long bar, host and apprentice, toggle on: when diners sit both walk to the bar, the
apprentice two cells along; the tips jar's split names both. Check the second post is behind the bar
and not on a diner's side or inside a wall (if the bar faces the other way the offset may be wrong).

### Part 6 round 154, picked this morning

Done. New file `Source/Picked.cs`: `CompPicked` (`pickedTick`, saved "osPicked"; set when the thing is
made; a merged stack keeps the oldest; a split keeps the stack's; inspect line "Picked today") and
`Picked.Fresh` (within 60000 ticks) and `Picked.Carry`. Cooking.xml gives the comp to `OS_RadishRoot`,
`OS_CitronFruit`, `OS_ScallionStalks` and the three `OS_Garnish_*`. `Cooking.MakeProducts_Post` calls
`Carry`, so a garnish takes the harvest time of the oldest root that went into it. At the bar a garnish
that is `Fresh` is worth a whole star, not half, and the review adds "picked this morning". Wasabi, aged
soy and matcha are not part of this.

To check locally: harvest radish, grate it and get it to the bar the same day: the review says "picked
this morning" and the garnish says "Picked today" when selected. Leave some a day: the usual half star.
Check that the six defs still load with the added comps block (red errors at startup otherwise), and
that old stacks in a save simply count as old.

### Part 6 round 155, the herb shelf

Done. New building `OS_HerbShelf` (Cooking.xml, Furniture, 30 wood; a free-standing shelf, not wall
mounted; art `HerbShelf.png` from `herb_shelf()`). `BarProgress.HerbShelfNear`. On the bar: `herbDay`
(saved), `WaterHerbs()` in `BarTick` beside `FeedTanks` (once a day while open, in hours, host
available; a floating word, no job), `HerbsFresh` (watered today or yesterday). In `Finished` a fresh
shelf adds a quarter star and "with a sprig from the shelf" to every plate. The inspect pane says when
the herbs have drooped.

To check locally: build the shelf by an open bar: "Herbs watered" floats once a day and reviews carry the
sprig. Close the bar for three days: the pane says the herbs have drooped and reviews stop mentioning it
until the next watering.

### Part 6 round 156, pickled fish

Done, as a dish and a recipe, without a crock building or salt (there is no salt item). Cooking.xml:
`OS_Dish_Pickled` (10 silver; its own comps list with `Inherit="False"` so its rottable is 30 days:
forbiddable, ingredients, food-poisonable, rottable, quality, dish) and `OS_Dish_Make_Pickled` (0.5
nutrition of any fish, Cooking 3, at the counter and the stoves; its name starts `OS_Dish_` so
`Cooking.cs` opens its first ingredient to every fish). Art `PickledFish.png` from `pickled_fish()`. In
`Serve` a pauper takes a pickled dish first if the stock has one. In `Finished` a pauper who got it gives
half a star more ("the pickled fish they came for") and the tip is doubled, at least a tenth.

To check locally: the def loads (the replaced comps list is the risk: a red error at startup, or a dish
that cannot be forbidden or has no ingredients line, means the list needs matching to MealBase's). Cook
one, check it says 30 days, serve it to a pauper and read the review.

### Part 6 round 157, tasting plate

Done, with two sides, not three (there are no pickles as a side yet). `Building_SushiBar.TastingPlate`
needs `setCondiments`, a host about, no banquet, and two different things among grated radish, citron,
scallion and the condiment set in reach; it uses one of each. The diner's wait toil calls it once
(`tasted`, saved) when they have waited over half their patience, and takes a third of their patience
off `waited`. `Finished` adds six silver and the words. A walkout after it pays nothing.

To check locally: stock sides but no dishes, seat a diner and wait: at half patience "A tasting plate"
floats, two sides go, and they sit longer; put a dish out and the bill is six silver more.

### Part 6 round 158, vintage soy

Done. Cooking.xml: `OS_VintageSoy` ("two-year soy", 81 silver, nine times a bottle of soy) and the cask's
fixed storage filter now also allows `OS_AgedSoy` (its default settings still take only plain soy, so
aged soy is hauled out unless the player ticks it). SoyCask.cs: `aged2` (saved) and `TurnVintage()` in
`TickRare`: aged soy in the cask becomes two-year soy after a second fifteen days, with a message; the
inspect pane shows the second clock or how to start it. `BarProgress` lets every trader take it. At the
bar (`Finished`) the critic or a magnate has a bottle opened from stock in reach: a star and a half,
"could speak of nothing but the two-year soy". There is no two-year condiment set: the bottle itself is
what is served. Art `VintageSoy.png` (`vintage_soy()`).

To check locally: allow aged soy in a cask's storage tab, put some in, and use dev mode to pass fifteen
days: two-year soy appears. Existing casks keep their old settings, with the new box unticked. Put a
bottle by the bar and serve the critic.

### Part 6 round 159, the cellar book

Done. New file `Source/CellarBook.cs`: `Dialog_CellarBook(map)`, read again every 120 ticks. `Lines`
lists every `Building_SoyCask` with `StateLine()` (new, in SoyCask.cs: bottles of soy and of aged soy
and the days each has left), then the map's count and worth of soy, aged soy, two-year soy, sake, tea
leaves, tea pots, matcha, both condiment sets, pickled fish, ice blocks (and how many lie in an ice
house) and ambergris. Opened by a new "Cellar book" gizmo on the soy cask (`GetGizmos`). There are no
crocks yet, and sake and tea do not age, so only the casks have clocks.

To check locally: select a cask, press Cellar book, compare the counts with the stockpiles. Counts are
of things lying on the map, forbidden or not; what pawns carry is left out.

### Round 160 (leviathan round), old iron

Done. `LeviathanDrawer.DrawOldIron` (called for the scarred whale after its burning wounds are drawn)
draws up to six harpoons standing out of its back behind the eyes, leaning left and right by turns: one
for each `OceanWorld.whaleDriven` and one for every two `whaleRisen`, at least one. Picture
`Textures/OpenSeas/Leviathan/OldIron.png` (from `old_iron()` in SushiBarArt.py), loaded once into a
cutout material. Only harpoons on the surfaced, solid part of the body are drawn.

To check locally: drive the whale off, and when the scarred one comes back look at its back as it
surfaces: rusted harpoons behind the head. Check their size and that they sit on the body, not beside it
or under it (the height offset and the sideways offset are guesses).

### Part 6 round 161, the courier

Done. On the bar: `courier` (saved reference), `courierUntil`. "Send the order" (`ShipExport`) now calls
`CallCourier()`: a pawn of the buying faction (`f.RandomPawnKind()`, `PawnGenerator.GeneratePawn`) is
spawned at a map entry cell that can reach the bar and given a `LordJob_VisitColony` whose chill spot is
the bar's interaction cell. `CourierCheck` (from `Exports`, every bar tick) hands the order over when
they are inside the stock ring (`ShipExportNow(true)`, which does not also invite a party), reports a
short order, and falls back to `ShipExportNow(false)` if the courier is dead, downed, gone or a day late.
No courier possible: the old instant sending. They take nothing physical: the goods vanish and the
silver arrives as before. As a visitor they are a guest, so the bar may seat them.

To check locally: get an export order, stock it, press Send the order: a visitor walks in to the bar,
"Order collected" floats, silver is paid, and they idle and leave like any visitor. Risks: the
`LordJob_VisitColony` constructor's arguments differ between game versions (a compile error would show
it), and a lone visitor's chill spot may be moved by the game away from the bar.

### Part 6 round 162, the house label

Done. New file `Source/HouseLabel.cs`: `CompHouseLabel` (`house`, `steps`; label prefix, no stacking
across houses or steps, market value x(1 + 0.1 x steps), inspect line) attached in code to `OS_SoySauce`,
`OS_AgedSoy`, `OS_VintageSoy` and `OS_Sake`. `HouseLabel.Mark` (from `Cooking.MakeProducts_Post`) labels
a bottle with the best-reputed named bar on the cook's map, steps = reputation / 20. `HouseLabel.Carry`
keeps the label through both ageings in the cask. Export orders do not yet ask for a house by name.

ALSO FIXED, a fault from the specimens round (Part 7 step 1): `FishGrade.Patch` called `Attach()` from
the mod's constructor, before any def exists. That woke `FishTiers` early, so it would have counted no
fish and kept that answer: no fish graded, and worse, every fish of tier -1 for the whole kitchen.
`Attach()` is now called from a new `[StaticConstructorOnStartup]` class `FishGradeSetup` (bottom of
FishGrade.cs), with `HouseLabel.Attach()`.

To check locally: at startup the log says "[Open Seas] specimens: N kinds of fish come in grades." with
N well above zero. Name a bar, brew soy and sake: bottles read "<bar name> soy sauce", are worth more
with the bar's reputation, and aged soy from the cask keeps the name. Bottles from before stay plain and
do not stack with labelled ones.

### Part 6 round 163, night owls

Done. `Diners.NightOwl(p)`: a fixed one-in-four roll per pawn (`Hash(p, 61) < 250`). `WakeOwls()` runs
from `LateShift()` each bar tick while the late shift is on: visiting night owls have rest kept at 0.55
or more, and one asleep in a `LayDown` job is got up, so they count as guests again and the bar's own
seating picks them up. In `Finished`, a night owl on the late shift is named in the review, the tip is
at least a tenth and half as much again, and the host gets the memory `OS_NightOwlTip` (Cooking.xml, +2
for a day, stacks to three). They are not made to order sake first: the usual chance of sake applies.

To check locally: late shift on, a visitor party on the map at 23h: about one in four stay up and come
to the bar; reviews say "a night owl glad to find a light on" and the late host has the thought. Watch
that woken visitors do not just lie down again in a loop (rest is topped up to stop that).

### Part 6 round 164, lineage

Done. ("Closing up", which stood above this in the list, was struck without a round: it was built long
ago as CLOSING UP and CLOSING CLEAN.) `BarWorld.graduateTeacher` and `graduateHouse` are set where the
graduate is named (the teaching bar's host and name) and handed to the new bar in `OpenForGraduate`:
`teacher` (saved reference), `teacherHouse`, `lineageLeft` = 10. `LineageLine()` gives "Of the house of
<bar> (<teacher>)." for the inspect pane and the ledger's house section. In `Finished` the first ten
plates are a quarter star up with the line in the review, and a review of five stars gives the teacher
(alive, a colonist, not themselves the host) the memory `OS_PupilPraised` (+3, a day, stacks to three).
The "follower of the teacher's bar tries the pupil's" part became the ten plates on the teacher's name.

To check locally: graduate an apprentice (Social 10 at a bar of reputation 20), build them a bar: its
pane says of whose house it is, the first ten reviews mention it, and a five-star review gives the
teacher the thought. A graduate offered a bar before this update has no teacher recorded.

### Part 6 round 165, the master's visit

Done, without a colonist sitting down (colonists cannot be diners). `nextMaster` (saved) and
`MasterVisit(now)` in `BarTick`: first visit ten to fifteen days after the bar learns it has a teacher,
then every fourteen to seventeen. It needs the bar open, in hours, host at post, no banquet, and the
teacher a colonist, spawned on the map, awake and fit. The best-quality dish in `Stock()` is used; stars
are 3 + 0.5 per quality step above normal. Four or more: pupil's reputation +3, the teacher's bar
(host is the teacher, or its name is `teacherHouse`) +2, a good letter. Less: pupil -1 and a letter with
the teacher's words. The inspect pane says how many days until the visit.

To check locally: on a graduate's bar, set dev time forward to the visit with an excellent dish in stock
and without one; read both letters and the two bars' reputations.

### Part 6 round 166, the patron's seat

Done. New building `OS_PatronSeat` (Cooking.xml, Furniture: 30 wood, 20 cloth, 5 gold, beauty 12; art
`PatronSeat.png` from `patron_seat()`). `BarProgress.PatronSeatNear(bar)` returns the stool within the
decor radius. In `Finished`, during a banquet at a bar with a patron and a stool, each course is half a
star up ("with the patron in their own seat"). `BarMap.MapComponentOnGUI` draws "Reserved: <patron>"
under the stool on other days. Nobody sits on it: the party still takes the bar's own seats.

To check locally: build it by a bar with a patron: the label shows; at the patron's next banquet the
reviews carry the words and the half star. By a bar with no patron nothing shows.

### Part 6 round 167, the patron's gift

Done. `PatronGift()` is called from the banquet's end when the patron's count of perfect evenings goes
up. At three: `OS_PaintedScreen` (Cooking.xml: 2x1, beauty 45, worth 420, minifiable, no designation
category so it cannot be built; art `PaintedScreen.png` from `painted_screen()`) is made, minified and
placed by the bar. At six: sixty gold is placed by the bar (the idea's "pay for the long bar's gold").
The banquet's letter carries the words. A patron lost and replaced starts again from one.

To check locally: with a patron at two perfect evenings, run a third perfect banquet: a boxed screen
lies by the bar and can be installed; at the sixth, gold. Check the screen's picture at its 2x1 size.

### Part 6 round 168, the wedding cake

A new dish, the pressed sushi cake (`OS_Dish_PressedCake`, recipe `OS_Dish_Make_PressedCake` at the sushi
counter: Cooking 8, 1500 work, 2.25 nutrition of fish and 0.6 of raw plant food). It is never on the menu:
`Stock()` passes over it. In `Finished`, when no cake is cut and it is a wedding (once a day, `cakeDay`) or
the diner is a birthday guest, one cake within reach is used up and `cakeSlices` becomes 4; each diner
served while slices are left gets one, worth +1 star (", and a slice of the cake"). The idea asked for three
kinds of fish; the recipe does not enforce that (any fish will do).

Check locally: the recipe shows on the sushi counter and takes any fish; a finished cake is not offered to
ordinary diners; start a wedding with a cake in reach of the bar and see the message and four +1 star
serves; the same on a regular's birthday; save and load with slices left.

### Part 6 round 169, the couple come back

When a wedding is a success, `Regulars.Couple(bar)` takes two guests of one faction still on the map for the
pair and writes both into the regulars' book (`BarWorld.coupleA/coupleB/coupleDay/coupleWed/coupleCalled`,
saved); the success letter names them. `Regulars.OtherHalf(p)` gives the partner. In `Finished` a plate for
one while the other is on the map is +0.5 star, and on the anniversary both tip double. `CoupleVisit()` (from
BarTick, after Wedding) sends for visitors of their faction at the party hour on that day of later years and
brings both in with `Regulars.Bring`. Not built: sitting side by side and a shared set menu.

Check locally: after a successful wedding the letter names two guests and both show in the regulars' table;
when both are on the map a plate says "here with their other half"; a year on (or set coupleDay with dev
tools) the anniversary letter comes, both arrive, and the tip is doubled; save and load keeps the pair.

### Round 170 (leviathan round), ambergris traders

New file `Source/AmbergrisTrade.cs`. `AmbergrisOffers` (a map component, checked every 2500 ticks): when a
trader on foot or a trade ship in orbit is present and there is ambergris on the map that is not forbidden, a
letter offers 2.5 times its market value for all of it, for a day or until the trader leaves; then none for
15 days (`offerUntil`, `nextOffer`, `offerFrom`, saved). `CompAmbergris` (added to `OS_Ambergris` in XML)
gives each stack the order "Sell all the ambergris" while the offer stands: all stacks go and silver is put
down at the stack. Perfume: `OS_Perfume` (recipe `OS_Perfume_Make`, two ambergris at the crafting spot),
used with `CompUseEffect_Perfume`: +0.35 recreation and the memory `OS_Perfumed` (+6 for six days); the
bottle is used up. Art `Perfume.png`.

Check locally: with ambergris in a stockpile and a caravan trader or orbital trader present the letter comes
within an hour; the order shows on the stack with the right sum; selling removes every unforbidden stack and
drops the silver; the offer lapses when the trader leaves; no second offer for 15 days; the perfume recipe is
on the crafting spot; a colonist can be told to put the perfume on (right click), gets the thought, and one
bottle is gone; save and load during an offer.

### Part 6 round 171, the booking book

New file `Source/BookingBook.cs`: `Dialog_BookingBook(bar)`, opened by a new "Booking book" order on the bar
(next to the ledger, with the ledger's icon). `Building_SushiBar.BookingLines()` writes it: the stock (plates,
legendary plates, a pressed cake), tonight's named booking and its wish, the wedding (plates still needed,
centrepiece, cake), the banquet in any stage with the magnate's asks, the festival (on, or within five days),
tonight's birthday with whether the usual is in stock, regulars' birthdays in the next five days, the
couple's anniversary within five days, and the export order. Read-only, nothing saved.

Check locally: the order shows on the bar and opens the window; with nothing booked it says so; each kind of
booking shows its lines with sensible numbers (book a wedding and a banquet with dev tools); the window
keeps up while open; closing the bar's map closes it.

### Part 6 round 172, the same table

In `SushiBar.cs`: fields `tableName`, `tableWish`, `tableEvenings`, `tableDue`, `households` (saved). In
`Finished`, where a booked wish is judged: a named party whose wish was met is remembered and due back in 6
to 14 days; `tableEvenings` counts the evenings; at three the name joins `households` (message, reputation
+2). A wish not met forgets a party that is not yet a household. In `Bookings`, on a day the bar takes
bookings and the party is due, the booking is theirs (same name, same wish; the fish of the day falls back
to raw if there is none), with a message; more than 15 days overdue and they are forgotten. A household's
plate tips x1.5. The booking book shows who means to come back and the list of households.

Check locally: grant a named booking's wish, then (dev: skip days) the same name books again with the same
wish and the message shows; three granted evenings make the household message; a household's review says
"a household that always books here"; failing the wish before that ends it; save and load keeps it all.

### Part 6 round 173, the walk-in list

In `SushiBar.cs`: fields `heldLate`, `gaveUntil` (saved). In `Bookings`, when the booked party is called, one
roll: under 0.125 a no-show as before; under 0.25 the party is only late (`heldLate`, seat held an hour,
`BookedNow` is false meanwhile, and they are booked as usual when the hour is up, with a message). While a
seat is held the bar has the order "Give the held seat away" (`GiveHeldSeat`): the hold is dropped and
`gaveUntil` set. When that hour is up: a no-show gives a "right call" message (deposit kept as before); a
late party loses the booking and leaves a 1-star review of weight 2.

Check locally: on booked evenings a seat is held about one time in four; the order shows only while it is
held and frees the last seat for the queue; both outcomes give their message an hour later; a late party
whose seat was kept sits as a booked party afterwards; save and load during a hold.

### Part 6 round 174, confirmed bookings

In `SushiBar.cs`, `Bookings`: fields `confirmDay`, `confirmed` (saved). From noon (before the booking hour)
on a day with a booking, once: a host with Social 8+ sends word; 1 in 8 one seat cancels now (message); if
seats remain the booking is confirmed (message), and that evening the no-show and late-party roll is skipped,
so no seat is held. The booking book says whether tonight's booking is confirmed.

Check locally: with a Social 8+ host a booking gives the confirmed message at noon and no seat is ever held
that evening; now and then the cancel message comes instead; with a weaker host nothing changes; the booking
book line; save and load between noon and the evening.

### Part 6 round 175, the host's plate

A staff meal item and the "fed by the house" hediff already existed (STAFF PERKS), so this round is the
other half of the idea: with "The host eats before service" ticked on the menu (`hostPlate`, off by default;
`hostPlateDay`), `HostPlate()` in BarTick has a host who is not yet fed eat the lowest-quality plate in
`Stock()` once a day while the bar is open: the plate is used up, the host gets `OS_FedByTheHouse` (so serves
a third faster, not the tenth of the idea, to match the existing perk) and the memory `OS_HostPlate` with a
stage by the plate's quality (+2, +4 from good, +7 from masterwork).

Check locally: the checkbox is on the menu; with it on, soon after opening one plate goes, the mote and
message show, the host has the hediff and the thought at the right stage; nothing is taken when the host has
had a staff meal; only once a day; with an empty stock it waits and takes the first plate that appears.

### Part 6 round 176, the swap rota

In `SushiBar.cs`: field `rota` (a bitmask, saved), `RotaDay` (day of the year modulo 5), `RotaWants`. On the
menu, under the hours, five tick boxes (shown when there is an apprentice) mark the apprentice's days. In
`StandIn`: on an apprentice's day, when nobody is seated and both are fit, host and apprentice change places
(`covering = true`, the same swap as standing in), with a quiet message; on the host's days the existing
branch changes them back; if the one whose day it is cannot serve, the other covers. Note: while the
apprentice serves by rota the bar is "covering", so the host's patter (regulars known) rests with the host.

Check locally: tick boxes show with an apprentice and keep their state; on a ticked day the two swap once
the seats are empty and swap back the next unticked day; days-running counts on the menu behave (neither
reaches six with a sensible rota); downing the day's server makes the other take over; save and load.

### Part 6 round 177, the regulars' corner

In `SushiBar.cs`: `regularsCorner` (menu tick box "Keep the first seat for regulars", saved, off by default)
and `CornerOn` (needs three seats; not in a banquet or wedding). In the seating loop seat 0 is then handled
apart: a regular in the queue is taken out and sat there, else `BarMap.PickRegular` finds a regular among the
visitors who has not eaten lately; nobody else is ever sat there. The diner's driver gets `corner` (saved) and
in `Finished` tips x1.25 ("in the regulars' corner"). The inspect pane says the corner is kept.

Check locally: with the box ticked strangers never take the first seat even with a queue; a regular who
arrives is sat there at once, also from the queue; the review line and bigger tip; with two seats the option
does nothing; during a banquet or wedding the seat is used as normal.

### Part 6 round 178, seeing them out

In `Finished`, after `Regulars.Reviewed`: if the plate made five stars, the host knows the diner (`known`)
and the diner is a regular, `Regulars.Sooner(diner, 60000)` (new, in BarProgress.cs) moves their last visit
back a day so they return a day sooner, the host gains the memory `OS_SawThemOut` (+3 for a day, stacks to
three) and a line of text shows over the host. The host does not actually walk to the door.

Check locally: serve a known regular a five-star plate: the text over the host, the host's thought, and the
regular back after about a day instead of two; nothing for strangers or for lower scores.

### Part 6 round 179, bar snacks

New item `OS_BarSnacks` (keeps ten days) and recipe `OS_MakeBarSnacks` (four trimmings make four portions, at
the sushi counter, stoves or a campfire); art `BarSnacks.png`. In `SushiBar.cs`: `SnackName`, `SnackPrice`
(4), `BarSnack(diner)`; in the diner's driver a seated diner past two thirds of their patience takes one
portion from the stock ring, once (`snacked`, saved): the bar is paid 4 silver and a third of the patience
is given back. No host is needed; not in a banquet.

Check locally: the recipe shows and makes four; with snacks in the stock ring and a slow kitchen, waiting
diners show "Bar snacks +4", one portion goes, silver arrives, and they wait longer before walking out;
each diner only once; no snacks in reach changes nothing.

### Round 180 (leviathan round), whale watchers

In `Leviathan.cs`: `Watchers()` (every 500 ticks while `mode == Passing` and not under), `watched` (ids, not
saved), `watchDay` (saved), `WatchedToday(map)`. Colonists and visitors who are awake, not downed, drafted or
in a mental state, and under open sky gain +0.02 recreation each time and, once a passing, the memory
`OS_WatchedWhale` (+5 for three days) with a line of text; one message for the passing. In `SushiBar.cs` the
seating chance is x1.5 on a day the whale was watched, with a line in the inspect pane. Simplified from the
idea: "a view of the sea" is taken as being out of doors, and every bar on the map has the busy day.

Check locally: when the Devil Whale passes without rising, people outside show "Watching the whale" once,
have the thought and gain recreation; indoors nothing; provoke it and the watching stops; the bar's inspect
pane has the line that day and seats fill faster; after a reload mid-passing the motes may show once more
(the thought does not stack).

### Part 6 round 181, broth for the sick

New file `Source/Broth.cs`: `BrothRounds`, a map component, every 2000 ticks gives one patient (in bed,
needing medical rest, the colony's own or in its care, without the hediff) a pot of `OS_FishStock` that lies
unforbidden within 12 cells of the bed: the pot is used up and the patient gets `OS_WarmBroth` for a day
(ImmunityGainSpeed +0.08; the thought `OS_WarmBrothThought`, +4). Nobody carries the pot: it is taken from
where it lies. The idea's "tending bonus" is built as faster immunity, not better tend quality.

Check locally: a sick or wounded colonist in bed with fish stock stockpiled within 12 cells gets "Warm
broth", the hediff with a day's timer and the thought, and one pot is gone; no second pot while it lasts;
healthy sleepers get none; forbidden pots are left; prisoners and guests in the colony's beds get it too.

### Part 6 round 182, miso

New item `OS_Miso` (keeps 60 days) and recipe `OS_MakeMiso` (1.0 nutrition of raw plant food makes four
tubs, 1600 work, Cooking 5, at a stove or campfire); art `Miso.png`. It is a recipe, not a crock that
ferments over days. In `SushiBar.cs`, `BeginSoup` uses one tub with the pot of stock when miso is in reach
(`lastSoupMiso`; the driver keeps `miso`, saved); in `Finished` miso soup is +1 star instead of +0.5, and
when the outdoor temperature is under 5 degrees the diner tips x1.2. The cellar book counts miso and stock.

Check locally: the recipe shows on stoves and makes four; with the soup course ticked and both stock and
miso in the ring, diners show "A bowl of miso soup", one of each is used, and the review gives the whole
star; in the cold the review says so and the tip is larger; with no miso the soup course is as before.

### Part 6 round 183, courses on the ticket

In `SushiBar.cs`: the driver's `CoursesSoFar` (soup, tasting plate, bar snack). `BarMap.DrawTickets` draws a
small gold pip under the ticket for each (`courseMat`, a plain colour). In `Finished`, after the drink:
courses = the plate + CoursesSoFar + a drink or tea + shaved ice; three or more (not in a banquet) is a
tasting: tip x1.5 and ", a tasting of N courses" in the review. The ticket shows pips, not words: it is a
drawn picture and there is no room on it for a list.

Check locally: a waiting diner who has had the soup shows one pip under the ticket, two with a tasting
plate or a snack; a diner with soup and a drink and a plate gets "a tasting of three courses" and the
larger tip; a plate alone or with one extra does not; pips sit sensibly under the ticket (offsets guessed).

### Part 6 round 184, staff meal on standing order

In `SushiBar.cs`: `StaffMealOrder()`, called from `StandingOrders` once a morning (before the checks about
yesterday's sales, so it runs even when nothing sold). With the family meal on and the bar open, if fewer
than two `OS_StaffMeal` are in reach, a counted bill for the difference is added at the nearest work table
that can make them (or an existing counted bill there is raised to it), with a quiet message.

Check locally: family meal on, standing orders slider above 0, no staff meals by the bar: after 5h a bill
for two staff meals appears on the nearest stove and the message shows; with one meal in reach the bill is
for one; with two, nothing; an existing staff meal bill is not duplicated.

### Part 6 round 185, the closing drink

In `SushiBar.cs`: `fiveTick` (set in `Finished` on a five-star review), `drinkDay`, both saved;
`ClosingDrink()` called from `ClosedUp`. After the night's wipe-down, if the day sold out or a five-star
review came in the last 50000 ticks, host and apprentice are both on the map, and a bottle of `OS_Sake` is
in reach: one bottle is used, both get the memory `OS_ClosingDrink` (+6 for a day), the apprentice gains 400
Social experience, and a quiet message shows. Once a night.

Check locally: an evening with a five-star review (or a sell-out), sake in the ring and an apprentice: when
the closing-up job finishes the message shows, a bottle is gone, both have the thought, and the apprentice's
Social has moved; an ordinary evening gives none; no apprentice or no sake gives none; only one a night.

### Part 6 round 186, the cook's name on the review

In `Finished`, just before the review is written: a five-star plate of an unnamed dish (not at a banquet),
with a cook's name on the diner's job (`cookName`), one time in three adds ", compliments to X" to the
review. A free colonist on the map with that short name gets the memory `OS_Complimented` (+4 for a day,
stacks to three), 250 Cooking experience and a line of text over them.

Check locally: five-star reviews of ordinary dishes sometimes end "compliments to X" in the ledger; that
cook has the thought and the text shows over them; named dishes and banquet plates never do; a cook who has
left the map is still named but nothing else happens.

### Part 6 round 187, real coins in the jar

In `SushiBar.cs`: `realJar` (menu tick "Pay the tips jar in real silver", saved, off by default). In
`JarShare`, when ticked, `TakeFromTill(jar)` destroys up to that much silver lying within four cells of the
bar's interaction cell and lowers `earned` and the ledger's day by it; each share (rounded down) is placed
as silver at the sharer's own bed (or where they stand), and each gets the larger stage of `OS_TipsJar`.
If no silver is found nothing is shared and the jar line says so.

Check locally: with the box ticked and the takings left by the bar, at closing silver goes from the pile,
appears by each sharer's bed, the message says "in coin from the takings", and the ledger's day is lower
by the same; with the takings hauled off first, the shares are smaller or none; unticked, as before.

### Part 6 round 188, the mouser

New building `OS_CatBowl` (Furniture, 5 wood; art `CatBowl.png`) and `BarProgress.CatBowlNear`. In
`SushiBar.cs`: `bowlDay` (saved), `FeedBowl()` in BarTick (once a day while open, the host uses one fish
trimming from the ring), `MouserOn` (the bar's cat alive and on the map, a bowl near, fed today or
yesterday), `KeepMice()` (called for each bar from the map's 250-tick step: food in the stock ring has a
tenth of its spoiling undone), and `Faults` counts one piece of filth fewer. Lines in the inspect pane.

Check locally: the bowl builds; with the bar's cat and trimmings in the ring "…'s bowl is filled" shows
once a day; the inspect pane says the cat is mousing; food in the ring lasts about a tenth longer; an
inspection with exactly one piece of filth passes; without trimmings for two days the line says the bowl
is empty and the effects stop.

### Part 6 round 189, a kitten for a regular

In `SushiBar.cs`: `bowlFeeds`, `kittens` (saved). `FeedBowl` counts the bowls filled; at twenty the bar has a
kitten (two at most; a message; a line in the inspect pane). Kittens are a number, not pawns. In `Finished`,
a gold-card regular served four stars or more while a kitten waits is given it: they join `BarWorld.lifers`
(saved), their faction gains 8 goodwill, and a letter says so. `Regulars.Reviewed` no longer drops a lifer
on a review of two stars or less.

Check locally: after twenty days of bowl-filling the kitten message shows and the pane counts one; a
gold-card regular's next good plate gives the letter, the count drops, goodwill moves; a later two-star
plate does not lose that regular; a third kitten does not come while two wait.

### Round 190 (leviathan round), pull the iron

In `Carcass.cs`: `CompOldIron` (seen, risen, driven; saved; an "Engraved: ..." line in the inspect pane and
the description) and `LeviathanCarcass.PullIron`, called from `Spill`: a scarred Devil Whale's carcass, when
carved or broken open, also gives one `OS_OldIronTrophy` (in Cooking.xml: a 2x1 minifiable building, beauty
70, market value 950, cannot be built), boxed, with the world's record of the whale copied onto it, and a
message. Art `Textures/OpenSeas/Leviathan/OldIronTrophy.png` (drawn by `old_iron_trophy()` in SushiBarArt.py).

Check locally: kill the scarred Devil Whale and carve its carcass: a boxed "old iron" lies with the rest
and the message shows; installed it is 2x1 with the engraving line and numbers that match the record on the
catch board; an unscarred whale's carcass gives none; breaking the carcass open gives it too.

### Part 6 round 191, the good-luck coin

In `SushiBar.cs`: `coinMade`, `coinSeason` (saved); `FirstCoin(diner)` from `Finished` after `served++`
makes one `OS_LuckCoin` per bar (boxed, by the bar) with `CompLuckCoin` filled in (bar, diner, date, whether
it was really the first plate); `CoinLuck()` in BarTick gives reputation +1 once per 15 days while a framed
coin is within the decor radius (`BarProgress.LuckCoinNear`). The def is in Cooking.xml (1x1, minifiable,
beauty 8, cannot be built); art `LuckCoin.png`.

Check locally: a new bar's first paid plate gives the message and a boxed framed coin; installed near the
bar its pane reads "The first silver taken at ..., day N of the year Y, from X."; an old bar gets one on
its next plate, worded as a coin from today's takings; after 15 days the +1 message shows; only one coin a
bar ever (moving the house carries the flag).

### Part 6 round 192, art polish for the small things

New script `Source/AudioGen/cloud/DishPolishSmall.py`, which uses `shade()` from DishPolishRest.py at strength
0.9 with the soft shadow, on sixteen small pictures: SoySauce, AgedSoy, VintageSoy, Sake, TeaPot, Pickles,
FishStock, FishScraps, FishFrame, StaffMeal, PickledFish, Miso, BarSnacks, PressedCake, Perfume, Ambergris.
The pictures as they were are now in `unlit/`, and the pass always starts from those. Art only; no code or
defs. (The idea's "frame" is taken as the fish frame.)

Check locally: the sixteen items look a little rounder and sit on a soft shadow, in stockpiles and in the
trade window; none has a visible box or halo around it at the game's zoom levels.

### Part 6 round 193, seasonal dress for the bar

In `SushiBar.cs`, `BarMap.DrawDress()` (called before `DrawTickets`): for each bar in view, one of four
ornament pictures is drawn at its upper right corner by the map's season (`GenLocalDate.Season`; permanent
summer and winter use those two). Art: `Dress_Spring.png` (blossom), `Dress_Summer.png` (wind chime),
`Dress_Fall.png` (maple), `Dress_Winter.png` (brazier), from `bar_dress()` in SushiBarArt.py. The bar's own
picture is not changed; the ornament is drawn over it. Nothing saved.

Check locally: each bar shows the ornament of the season at its corner, in every rotation, and it changes
when the season does; it sits sensibly against the bar (offset and size are guessed: +half the bar's width
less a quarter, +half its depth plus a fifth, 0.8 cells); it does not draw in fog or over the menu windows.

### Part 6 round 194, the ring on the ticket

A diner eating a masterwork or legendary plate has the gold plate ring drawn over their head while they eat (`BarMap.DrawTickets`, `ringMat`, `JobDriver_DineAtBar.FinePlate`). When such a plate is served, the unserved diners on either side say "The same for me" and remember the dish (`Envy`, driver `envy`); at their turn `EnvyPick` gives them the best plate of that dish in the stock, after a faction request and a pointed-at fish but before their own taste. If they get it (`envyMet`) the tip is a quarter more and the review line says "the same as their neighbour's". None left: they order as usual. Not at a banquet. Check: serve a masterwork plate to a diner between two waiting ones; the ring shows over the eater (the height, z+1.0, is a guess), both neighbours throw the text and are then served the same dish if stocked; save and load mid-meal keeps `envy`.

### Part 6 round 195, the display case

`OS_DisplayCase` (`Source/DisplayCase.cs`, `Building_DisplayCase`, an `IThingHolder`): a glass case within six cells of a bar. The gizmo "Show the best plate" takes the finest plate from the nearest bar's stock into the case (at once, nobody carries it); nothing ages inside. `BarProgress.CaseRank/CaseDraw`: seats fill 3% faster per quality step (awful 3% to legendary 21%), best case only; a line in the bar's inspect pane. "Take the plate out", or breaking or moving the case, sets the plate down beside it. `BarMap.DrawCases` draws the plate inside the glass. Also fixed in this round: round 188 had added a second `OS_CatBowl` def when the cat's bowl (`Building_CatBowl`) already existed; the duplicate def and its picture are gone, and the mouser now works off the original bowl (its description says so). Check: build the case (Furniture, after fine dining), show a plate, see it drawn in the glass and the inspect line on the bar; leave it some days and take it out unspoiled; deconstruct a full case and the plate drops; save and load with a plate inside; no "duplicate def OS_CatBowl" error at start, and the mouser still works with the original bowl.

### Part 6 round 196, simmer and pour

`BarAudio.py` gained `simmer` (a 3 second loop: low rolling water and rising bubbles) and `pour` (two takes, about a second: a stream that climbs in pitch as the cup fills). New sounds `Sounds/OpenSeas/Bar/Simmer1.wav`, `Pour1.wav`, `Pour2.wav`; new defs `OS_Kitchen_Simmer` (sustained, the working sound of fish stew, stew from stock, the stock pot, simmered frames and miso, in place of the game's cooking sound) and `OS_Bar_Pour` (played in `Finished` when a diner has tea or sake with their plate). Check: listen to all three files (they were made blind: levels and character are guesses); cook a stew and hear the loop join without a click; serve a diner with sake or tea in reach and hear the pour.

### Part 6 round 197, the dinner bell

`OS_DinnerBell` (Furniture; `BarProgress.DinnerBellNear`) within six cells of a bar. `DinnerBell()` in the bar's tick: when a seated diner waits for a style the stock ring lacks (`Unmet`) and a plate of that style lies outside the ring within forty cells, the bell sounds (`OS_Bar_HandBell`, `HandBell1.wav` from `BarAudio.py`), "Order up!" shows over the plate and the host is given the game's hauling job to bring it to a free cell by the bar. One fetch at a time (ten seconds apart), not while the host is cooking a bill. Check: bell by the bar, a diner waiting for, say, a stew; cook the stew at a stove more than seven cells off; the host should leave, carry it back and serve it. Things to watch: the host carries one plate; nobody is served while they walk; listen to the bell (made blind); the hauling job with `HaulMode.ToCellNonStorage` is the game's own but untested here.

### Part 6 round 198, the shamisen

`OS_Shamisen`: a building with a quality (Furniture, after fine dining, Construction 5, wood and leather; it can be moved boxed). `BarProgress.ShamisenRank` finds the best one within six cells; `Building_SushiBar.MusicPct` turns it into how much longer diners wait while the musician plays: awful 15%, poor 20, normal 25, good 30, excellent 35, masterwork 42, legendary 50. Changed from the idea: the musician is not stopped from playing without one (that would have silenced bars in old saves); they play "a battered shamisen of their own" at 15%, down from the old flat quarter. The part of the wait forgiven in the review is still a quarter. The inspect pane and the musician button say which instrument and how much. Check: a musician with no shamisen (15%), then build one and read the inspect pane; the art `Shamisen.png`; the leather cost uses `Leather_Plain`.

### Part 6 round 199, more tunes

`BarAudio.py` gained `tune` and `more_tunes`: `Shamisen2.wav` (slow), `Shamisen3.wav` (bright, an octave up) and `ShamisenFestival1.wav` (a dance in a brighter scale). `OS_Bar_Shamisen` now has three phrases and never plays the same one twice running; the new `OS_Bar_ShamisenFestival` is played by `Tune` every other phrase while a festival is on, and never otherwise. The gap between phrases went from 4.2 to 4.6 seconds, as the slow phrase is four seconds long. Check: listen to the three files (made blind); an evening with the musician should not repeat a phrase back to back; on a festival night the dance alternates with the others.

### Round 200 (leviathan round), the scent of the whale

`LeviathanSea.Perfumed` (the `OS_Perfumed` memory on a swimmer, or on any of a boat's crew by `ShipSpawner.CrewOf`). In `TakePilot` the chance of being noticed is one in six instead of one in three; in `PickTarget` a perfumed one scores half as far again (chosen later); in `StartCircling` a fresh, ordinary fight against a perfumed target is a fifth shorter, with a message. The scarred whale ignores all of it. The idea spoke of pilot fish attacking: they do not attack in this mod, so the scent works on the whale's notice instead. The perfume's description says so.

Check:
- wear perfume, take a pilot fish several times: noticed about one time in six, and the message says "They smell of ambergris";
- provoke the whale with a perfumed swimmer and an unperfumed one equally near: it turns on the other;
- a fight against a perfumed target ends sooner, with the message; the scarred whale's does not;
- a boat with a perfumed crew member counts (`CrewOf` on a colony boat).

### Part 6 round 201, the lock-in, shown

`LockIn` now sets `lockGuest`, `lockSeat` and `lockUntil` (an hour and a little), and `StageLockIn` in the bar's tick, once the regular has left the dining job, gives them the new job `OS_LockInSit` (`JobDriver_LockInSit`) back on their seat and the host the same job at the post. Both sit facing the bar until `lockUntil`, with a few words thrown as text. Not saved: loading mid-way ends it. The lights are not lowered. Check: get a lock-in (the menu's tick, a regular, four stars in the last hour, sake in reach); the regular should sit down again and the host stay for about an hour, then both leave; the regular is a visitor, so watch that their group does not walk off the map without them or drag them away at once, and that a host with a forced job is left alone.

### Part 6 round 202, hangover breakfast

`LockIn` sets `hangPawn` (the host) and `hangDay` (tomorrow), both saved, and warns if there is no stew in reach. `HangoverBreakfast` in the bar's tick: from 6h next day, when that pawn is up and on the map, the first stew-style dish in the stock ring is used up; rest +0.25 (what the late night cost), fed by its nutrition, memory `OS_HangoverStew` (+5, a day), a message. No stew: nothing, and it lapses at midnight. The inspect pane carries the reminder. The eating is not acted out (as with the host's plate). Check: after a lock-in the warning or the inspect line; next morning with a fish stew in the ring the stew goes and the host's rest jumps; without one nothing happens and the line is gone the day after.

### Part 6 round 203, opening up

Menu tick "Set out the counter at opening" (`setOut`, on by default, so existing bars get it). `OpenUp` from the bar's tick: during the opening hour, if the counter is not set today (`setOutDay`), the host is given `OS_OpenUp` (`JobDriver_OpenUp`, 420 ticks at the post, 210 with a fit apprentice on the map) and `SetOutPending` stops the bar's tick before anybody is seated. `SetOutDone` records the day and says so. It cannot hold the bar past the opening hour, and does not apply with somebody seated, at a banquet, or with a host who cannot reach the post or is on a forced job (asked once only). Check: at the opening hour the host walks to the post, a progress bar runs, "Counter set" shows and diners start to come; with an apprentice the bar is half as long (the bar's fill may look wrong, as the time is cut after it starts); a bar whose host sleeps through the opening hour opens as before; a bar open past midnight is not held up at midnight.

### Part 6 round 204, the apprentice sweeps

`Scrubber` now tries the apprentice before the host, so the nightly `CloseUp` (and "Scrub down") goes to the apprentice when they are fit and free, and the host is left to go to bed. In `ClosedUp`, when the apprentice did it they learn Cooking (120) and Social (80), and `sweeps` (saved) counts the nights for the inspect pane. Not built: the two sharing the job. Check: a bar with an apprentice, after closing the apprentice (not the host) walks to the post and wipes down; their skills tick up; the inspect pane counts; draft the apprentice at closing and the host does it as before.

### Part 6 round 205, the closed sign

`BarMap.DrawClosed` draws `ClosedSign.png` on the counter of any bar that is switched off, on its day off or outside its hours (not while somebody still sits there). On the day off, once for each hour the bar would have been open, a note may be left (`doorNotes`, five at most, chance 0.1 + reputation/250, a mote says so); next day `missLeft` is three plus the notes. The inspect pane counts them; they clear after the day after. Check: the board shows at night and on the day off and goes at opening (its place and size on the counter are a guess); on a day off notes appear through the day and the inspect line counts them; next day that many are seated at once.

### Part 6 round 206, the staff outing

Gizmo "Staff outing" on the bar on its day off before 14h, with a fit host and apprentice (`OutingReady`, `Outing`): both gain recreation (+0.4) and the memory `OS_StaffOuting` (+5, four days). It is not acted out. `OutingBack` (bar's tick, four hours on): one kind of fish (weighted to common), 4 plus one per five levels of Animals between the two, set down at the post; `BarWorld.outingFish` makes it the next day's fish of the day (with its own message) and `BarProgress.StaffCaughtToday` raises the of-the-day tip from double to double and a quarter. Once a day off. Check: the button only shows on a day off with both staff; four hours later the fish and message; next morning the fish of the day is that kind; a plate of it tips more; the button picture `StaffOuting.png`.

### Part 6 round 207, rice porridge

`OS_RicePorridge` (a simple meal, keeps one day) and `OS_MakeRicePorridge` (stove or campfire, Cooking 3: six `RawRice`, one `OS_FishStock`, one `OS_Pickles` make four bowls; the simmer sound). In `Serve` the breakfast is a bowl of porridge when one is in reach, else the staff meal as before (`lastPorridge`); `FinishBreakfast` gives a whole star more for porridge and says so. The menu's breakfast tick names both. Check: the recipe shows on the stove and takes the three ingredients; with breakfast ticked and porridge in the ring before 9h, an ordinary diner is served it and the review says "a bowl of rice porridge"; it rots after a day; `RicePorridge.png`.

### Part 6 round 208, the caravan send-off

`SendOff` in the bar's tick (bar open, in hours, host at hand, before 9h): for each colonist in a `LordJob_FormAndSendCaravan` lord on the map without the hediff `OS_RoadBreakfast`, one porridge, else staff meal, else the cheapest plate in stock is used up; they are fed and given the hediff (two days; `OS_RoadBreakfastThought`, +5, valid on the road). A message counts them. Not acted out. Check: form a caravan before 9h with the bar open (opening hour early enough) and food in the ring: the message, the food gone, the hediff on each traveller, the mood on the world map; reform after 9h and nothing happens; note the Stock() fallback can use a good plate if that is all there is.

### Part 6 round 209, the flight of one fish

`OneFish` picks, within a style, the finest three stacks that share a fish; `Flight` prefers them to a mixed three unless the mixed flight's best plate is two grades finer. `Serve` records `lastFlightFish`, the driver keeps `flightFish` (saved), and `Finished` gives one more star, words the review "a tasting flight of three, all <fish>, nose to tail", and adds "in a flight of <fish> nose to tail" to the hall of fame note when the best plate's name is first famed. Check: tick flights, stock three raw plates of one fish and three mixed ones, serve a wealthy diner until a flight comes: it should be the one-fish three, a star up, with the review line; with only mixed plates the flight is as before.

### Round 210 (leviathan round), the watchers' tale

`LeviathanSea.Tale` (from `Watchers`, for each new watcher): the first watcher of a friendly or neutral faction in a day gives that faction goodwill +4 with a message, and the faction is listed (`taleFactions`, `taleDays`, saved). `AskAfter` (map tick, every 500): the first humanlike trader of a listed faction on the map on a later day asks about the whale: a letter, 30 to 60 silver put down beside them, and the faction comes off the list.

Check:
- visitors out of doors while the whale passes: one message and +4 goodwill for their faction, once;
- a trade caravan from that faction on a later day: the letter and the silver; a second caravan gets nothing;
- visitors who are still on the map the same day do not trigger it; save and load between the two.

### Part 6 round 211, the pairing

In `Finished`, when a flight's diner is poured sake from the bar (not their own bottle, not tea), `paired` is set: the review says "each plate with its own small cup of sake", there is no scene and no second bottle that visit, the tip is doubled (at least a tenth before doubling), and the critic adds half a star and a point of reputation. `pairings` (saved) shows on the inspect pane beside the flights. One bottle is used, as before. Check: flights and sake both ticked, sake in reach, a wealthy diner takes a flight: the review line and a bigger tip; the critic's line; the count on the inspect pane.

### Part 6 round 212, more fried and stewed dishes

`OS_Dish_Karaage` ("fried fish bites", with `OS_Dish_Make_Karaage`, a copy of the tempura recipe) and `OS_Dish_Hotpot` ("fish hotpot", with `OS_Dish_Make_Hotpot`, a copy of the stew-with-stock recipe: it needs a pot of fish stock). `Diners.StyleOf` counts them as fried and stew. Because the recipes are named `OS_Dish_...`, `Cooking.Init` gives them every fish as the others get. The hotpot does not take miso (miso has no nutrition, and the dish recipes count by nutrition), so it is a fish hotpot, not a miso one. Art `Karaage.png`, `Hotpot.png`. Check: both recipes on the stove taking any fish; the dishes have quality; a diner wanting "something fried" is served the bites; a flight of three fried or three stews can now form with fewer fish kinds.

### Part 6 round 213, the season's change

`SeasonChange` in the bar's tick notices when `BarProgress.SeasonStyle` changes (`seenStyle`, saved; the first look after loading an old save only records it) and says so once, with a word about the set menu. `seasonDay` marks that day; in `Finished` the first regular who took the set of the season that day pays a token coin only (`price` and `tip` zeroed, so one silver plus any extras), reputation +1.5, goodwill +3 with their faction, a message; `seasonTreated` stops a second. Check: on the first day of a season the message at each bar; with a set of the season's style on the menu and a regular taking it, the free set and its message, once; nothing on other days.

### Part 6 round 214, the chalked price

`Building_SushiBar.ChalkPrice` (the house dish's base worth x the reputation factor x the menu or happy-hour price x the hour's price) is drawn by `BarMap.MapComponentOnGUI` as "N silver" under each signboard near an open bar with a house dish, at the closest zoom steps; yellow when `HappyCheap` (a happy hour cheaper than the menu's price), and then `SignDraw` is 5% more. Check: a sign by a bar with a house dish shows the number when zoomed in, and it changes at lunch, late and in the happy hour (yellow); the number is a guide (normal quality, no tips or diner's purse); its place under the sign (0.45 cells down) is a guess.

### Part 6 round 215, two signs

`BarProgress.SignsNear` counts the boards by a bar; `Building_SushiBar.TwoSigns` is true with two or more, a house dish and a fish of the day in stock. Then `BarMap.DrawSigns` has the oldest board (lowest id) show the fish of the day and any other show the dish of the house, and `SignDraw` is multiplied by 1.08. An inspect line says so. Check: two signboards by one bar with a house dish and a plate of the fish of the day in stock: one shows the fish, the other the dish; take the fish plate away and both show the dish; the inspect pane's percentage rises.

### Part 6 round 216, the anniversary evening

The bar already kept its anniversary (half price, regulars called, reviews double). Added: in `Finished` a regular's first plate that evening is on the house (`annivFed`, not saved; price zeroed, so a token coin) and the rest stay half price; `MakePlaque` (once, `plaqueMade` saved, when the anniversary is first announced) drops a boxed `OS_FoundingPlaque` with `CompPlaque` (the bar's name and the day of its first plate); with a plaque within six cells every anniversary review is half a star better. Art `FoundingPlaque.png`. Check: on the bar's anniversary the plaque and its message, the text on it; a regular's first plate free and second half price; hang the plaque and the review says "under the bar's plaque"; a bar whose anniversary already passed in the save gets its plaque on the next one.

### Part 6 round 217, curtain in, curtain out

`norenOut` (saved, true by default). `SetOutDone` hangs the curtain; `ClosedUp` outside hours takes it in; `NorenUp` (always true with the opening tick off) gates the noren's five seconds in the diner's wait; `NorenWatch` at 4h takes half a point of reputation, with a message, from an open bar with a noren whose curtain is still out. Not built as separate jobs (they are folded into opening up and closing up), and the curtain is not drawn differently when in. Check: with a noren, after closing up the inspect pane says "Noren inside"; after the opening job "Noren hung"; skip closing up (draft the staff) and at 4h the message; a host who misses the opening hour leaves it inside for the day, which may feel harsh: untick "Set out the counter at opening" to switch all this off.

### Part 6 round 218, house colours

`houseColour` (saved) is stepped by a button on the menu through none, red, gold, green, sky, violet, white. `BarMap.DrawCrests` draws `HouseCrest.png` tinted in the nearest coloured bar's colour on every `OS_Noren` and `OS_BarLantern` within six cells, and the bar's name over the door is drawn in `NameColour`. The noren and lantern pictures are not dyed. Check: pick a colour on the menu; a small round crest appears on the noren and lantern (size 0.3, its place is a guess) and the name changes colour; two bars with two colours; "none" removes both.

### Part 6 round 219, numbered tickets

Menu tick "Numbered tickets for the queue" (`tickets`, saved). In `QueueTidy`, with a bench, queuers third in line and later are not herded back to the bench and wait three times the plain time before giving up; on reaching first or second place they are called once ("Number up!", the hand bell, `ticketCalled`) and herded as before. Check: bench, tick on, a queue of four or more: the first two stay at the bench, the others walk about with "#3", "#4" over them and keep their place; when a seat frees and they move up, the call and the walk back; the hand bell sound def comes from the dinner bell round.

### Round 220 (leviathan round), the iron at the bar

Built: `BarProgress.OldIronNear`, a block in `Finished` (after the ambergris), `ironDay` (saved), an inspect
line, and a paragraph on the old iron's description. Check:
- Install an old iron within six cells of a bar. The bar's inspect pane should say so.
- The first diner of the day should get half a star more, with "told the story of the old iron" and the
  engraving's numbers in the review, and "The story of the iron" over the host. Only once a day.
- A devil's cut, or a plate cut from the whale's sashimi, should get half a star more under the iron.

### Part 6 round 221, sell-out streak

Built: `soldStreak` (saved), counted in `DeclareSoldOut`; `EarlyQueue` brings five and makes the first a
magnate (through `BarWorld.magnateIds`) from the third day of a streak; an inspect line. Check:
- Sell out three days running (a limited dish of two a day is the quick way). The third day should give the
  "three days running" message, and the inspect pane should count the streak from the second day.
- Next morning five should be at the door (if the queue has room), the first with the magnate note over
  them, and they should pay and review as a magnate.
- Miss a day and sell out again: the count should start from one.

### Part 6 round 222, limited on the sign

Built: a corner icon in `BarMap.DrawSigns`, a second chalk line in `MapComponentOnGUI`, `LastBid` used where
the limited plate is counted in `Finished`. Check:
- With a signboard by a bar and a limited run set, the sign should show the limited dish small in its top
  right corner and "<dish>: 3 left" under the chalked price, counting down to "last one" and then "gone" (the
  corner icon goes when none is left). The offsets are guesses.
- Have the last plate go to a wealthy diner or magnate with someone else seated and nobody richer at the
  counter: the price should be doubled, with "outbid the room" in the review and a note over the bar.
- No sign, nobody else seated, or a poorer diner: no bid.

### Part 6 round 223, standing orders respect the limit

Built: `OrderOf` (the par, capped at the limited run), used by `StandingOrders` and `ShoppingLine`; an existing
bill for the limited dish is cut back; a line in the dish's par tip on the menu. Check:
- Standing orders at 6, a limited run of 3 on a dish that sold yesterday: at five the bill for it should ask
  for 3 less what is in stock, not 6. Other dishes are ordered as before.
- Leave a repeat bill of 6 for the limited dish on the table: it should be cut to the run with a quiet message.
- The catch board's shopping list should count fish for the capped number.

### Part 6 round 224, waters on the board

Built: two blocks in `Building_CatchBoard.Lines` (CatchBoard.cs) using `DiveFish` and `FishTiers.Where`.
Check:
- Open the catch board's full reading with a fish on the "to dive for" list: an indented line under it should
  say where it swims, this map's waters first.
- With fish at their best this season, up to five indented lines under that list should say where each swims.
- The reading should still fit its window (it is nine lines longer at most).

### Part 6 round 225, cook alert

Built: `cookAlert`, `cookSeen` (saved) and `CookAlert` in CatchBoard.cs, run from `TickRare`; a "Cook alert"
toggle beside "Alert". Check:
- Tick "Cook alert" on a catch board, then have a diner ask for a dish no plate answers: within a few seconds
  a letter "To cook: ..." should name the dish and the bar. It should not come again while the line stays.
- A banquet course that is short should be told once, not again each time a plate is cooked for it.
- With two boards ticked only one letter should come.

### Part 6 round 226, prep at dawn

Built: `dawnPrep`, `dawnDay` (saved), a "Prep at dawn" toggle, `LoosePlates`, and `PrepList(bool dawn)` in
CatchBoard.cs. Check:
- Tick "Prep at dawn" with something on the "to cook" list overnight: at five the bills should appear with a
  "Prep at dawn" message. With nothing to cook, or the board's bills still standing, nothing is said.
- Cook a requested dish and leave it on the kitchen floor out of the bar's ring, then press Prep list: it
  should not be ordered again, and the message should say it is waiting to be carried up.
- A banquet course partly cooked but not carried up should be ordered only for what is still missing.

### Part 6 round 227, dive slip

Built: a "Dive slip" button on the catch board, `DiveSlip` and `SendDiver` in CatchBoard.cs. It sends the
chosen colonist to the nearest sea water with the list; it does not press Dive for them (which floor, and
whether they can breathe, is still the Dive button's question). Check:
- With a fish on the "to dive for" list, press "Dive slip" and pick a colonist: they should walk to the nearest
  sea water, with the fish named over their head and in a message. The Dive button should then show on them.
- With an empty list the button should be greyed with its reason.
- On a map with no sea water in reach, a message should say so.

### Part 6 round 228, the cook comes out

Built: `CookBow`, `BowTaken`, `JobDriver_TakeBow` in SushiBar.cs; JobDef `OS_TakeBow` and social thought
`OS_MetTheCook` in Cooking.xml. Called for an admirer's plate and for "compliments to" in a five-star review.
The host and apprentice do not take bows. Check:
- With the cook idle, wandering or at leisure within twenty-five cells when an admirer eats or a review sends
  compliments: the cook should walk to the bar, face the diner for a few seconds, and "X takes a bow" should
  show over the bar. The diner's social tab should show "came out to take a bow" +8 towards the cook.
- A cook who is working, drafted, asleep or far away should not move.
- The cook should go back to their day afterwards, with no errors about the job.

### Part 6 round 229, cook of the month

Built: `monthNames`, `monthFives`, `monthOf`, `cookOfMonth`, `cookOfMonthFives` (saved), `MonthRoll` (from
`BarTick` every 2500 ticks and from `Praise`), a chalk line in `MapComponentOnGUI`, a note on `PraiseLine`,
thought `OS_CookOfTheMonth` (+6 for 15 days). Only named dishes' five-star mentions count, as `Praise` does.
Check:
- Have a cook named in five-star reviews during a quadrum. When the quadrum turns: a message, the thought on
  the cook, "Cook of the month: X" under the price on the bar's sign, and the name in the ledger's staff lines.
- A quadrum with no mentions should clear the name from the sign.
- An old save should start counting from the current quadrum with no winner.

### Round 230 (leviathan round), ambergris on the water

Built: `scentOn`, `scentAt` (saved), `PourScent`, a bend in the Passing steer and a skip in `InPath`
(Leviathan.cs); `CompUseEffect_Perfume` tries `PourScent` first (AmbergrisTrade.cs); the perfume's description.
Nothing is drawn on the water. Check:
- With the whale passing in peace, have a swimmer, or someone on a deck afloat, use a bottle of perfume: the
  "poured on the sea" message, no perfume mood on them, and the bottle gone.
- The whale should bend away from that place as it nears it and still leave the map at the far side. A boat
  within nine cells of the place should not provoke it even if the whale's lane crosses it.
- On land, or with no whale passing, or once it has risen, the bottle should be worn as before.

### Part 6 round 231, the cook-off

Built: the cook-off in `BarWorld` (BarProgress.cs: `CallCookOff`, `CookOffVote`, `CookOffEnd`, `CookOffLine`,
saved), a vote in `Finished` (SushiBar.cs), a "Cook-off" button and a score line on the catch board, thoughts
`OS_CookOffWon` and `OS_CookOffLost`. Simpler than the idea: once a quadrum, not a season; no diner is served
one plate of each. For two days the first three plates of the fish of the day by each cook eaten at any bar
are the votes. Check:
- With two rival cooks and a fish of the day, the board's "Cook-off" button should be live; otherwise greyed
  with the reason. Calling it sends a letter.
- Have each cook make plates of the fish of the day and see them eaten at a bar: a score note over the bar,
  and the running score in the board's full reading.
- After three judged plates each (or two days) a letter gives the result; the winner has "won the cook-off"
  (+8), the loser "lost the cook-off" (-3) and the cook's drive. No second cook-off the same quadrum.

### Part 6 round 232, taught by the rival

Built: `Teach` and `AtLooseEnd` in `BarWorld` (BarProgress.cs), `teachDay` (saved), social thought
`OS_ShownATrick` (+6 each way, ten days). Check:
- With two rival cooks at different scores, both idle or at leisure in a room with a stove or butcher-style
  cooking table: within a few in-game hours a message, motes over both, Cooking experience for the one
  behind, and "a trick shared in the kitchen" in both social tabs.
- It should not happen twice in a day, nor when either is working, asleep or drafted, nor with scores level.

### Part 6 round 233, the diner signs too

Built: `FameNote` now says whether it wrote, `FameSigned`, `SignedMark` (BarProgress.cs); the signature in the
note and a message (SushiBar.cs, `Finished`); the beauty and the inspect count (FameScroll.cs). Only the first
plate of a name is noted, so only that diner can sign. Check:
- Serve the first plate of a named dish to the critic or a magnate for five stars: a message, and the
  scroll's Read should end that line "signed by X, the critic" (or "a magnate").
- The scroll's inspect pane should count the signature and its beauty should be one more than its names.
- An ordinary diner, or fewer than five stars, should not sign.

### Part 6 round 234, reading the scroll

Built: `readScroll` on the diner's job (saved), a block in the waiting toil, half a star in `Finished`;
`BarProgress.ScrollToRead` and `OnScroll`. They do not ask for a named dish: a plate whose name was already on
the scroll simply pleases them more. Check:
- With a fame scroll (one name or more) within six cells of a bar, keep a seated diner waiting: at a quarter
  of their patience "Reading the scroll of names" should show and their patience bar step back by a third.
- Serve them a plate with a name already on the scroll (a second plate of a named stack): half a star more
  and "a name they had read on the scroll". The first plate of a new name should not get it.

### Part 6 round 235, reserved for the bar

Built: `CompDish.released` (saved), `Reserved`, a "Reserved for the bar" toggle and an inspect note on named
dishes; a Harmony postfix `Cooking.WillEat_Post` on `FoodUtility.WillEat(Pawn, Thing, ...)`. Check:
- The startup log's list of patches should say "cooking: named dishes are reserved for the bar" (if it says
  WillEat was not found, the reservation does nothing).
- With only a named dish in the larder, a hungry colonist should not eat it by themselves; a right-click
  "consume" order should still work. A bar should still serve it.
- Untick the toggle on the dish: colonists should eat it. A released and a reserved plate of the same name
  should not stack.

### Part 6 round 236, past its best

Built: a new file `Source/PastBest.cs` with `Alert_PastBest` (the game finds alert classes by itself). Check:
- Let a named dish sit unrefrigerated until under a quarter of its freshness is left: the alert "Named dish
  past its best" should show, its tip naming the dish, where it lies and about how many hours it has.
- Clicking should jump to it. Freezing it, serving it or eating it should clear the alert within a few seconds.
- No alert for unnamed dishes, or for a frozen named dish.

### Part 6 round 237, birthday candle

Built: `candleDay` (saved), `Candle` (from `BarTick`, once a second), a quarter star in `Finished`, an inspect
line. The glow is the game's own fire glow fleck, small. The candle burns from when the birthday guest sits,
not only while they eat, and the quarter star is for everyone reviewed at that bar later that day. Check:
- On a regular's birthday, when they sit at the counter: "A candle for the birthday" once, and a small warm
  glow pulsing over them until their plate is finished.
- Other diners' reviews that day should carry "with a birthday candle lit at the counter" and a quarter star.
  The birthday guest's own review should not.

### Part 6 round 238, a card from the bar

Built: `BarWorld.missed`, `missedDay`, `missedBar`, `cardDue`, `cardCalled` (saved); `CardReady`, `SendCard`,
`CardAnswer` and a "Send a card" order on the bar (SushiBar.cs); `Rival.Spend` made public. Only the latest
missed birthday can be mended. Check:
- Miss a regular's birthday: the bar that was booked should show "Send a card" for seven days.
- Press it with forty silver in the stores and a plate in the stock: the silver and one plate go (their usual
  if it is there), with a message. With no plate or too little silver it should refuse and take nothing.
- One to three days later, in opening hours, visitors should be sent for and the regular should walk in with
  them: a message, reputation +1, and the ledger's missed count one lower.

### Part 6 round 239, anniversary plate

Built: `firstDish`, `annivPlateYear` (saved), `AnnivDish`; a message in `Anniversary`, a block in `Finished`,
a longer inspect line. A bar that sold its first plate before this round falls back on its dish of the house.
Check:
- A new bar's first sale sets its first dish. On its anniversary a message names that dish and the inspect
  pane asks for it.
- Serve it that day at masterwork or better: a message, reputation +2, and the fame scroll gains
  "<dish>, the house's first, N years on" with who ate it. A second such plate that day adds nothing.
- Below masterwork, or another dish, writes nothing.

### Round 240 (leviathan round), the song at night

Built: `songDue` (saved), set in `StartWake` after a peaceful passing, `Song` from the map tick (Leviathan.cs);
sound `OS_Leviathan_Song` with a generated clip `Sounds/OpenSeas/Leviathan/Song1.wav`
(`Source/AudioGen/cloud/WhaleSong.py`); thoughts `OS_WhaleDreamGood` and `OS_WhaleDreamBad`. Every roofed
sleeper on the map dreams, not only those near the shore. Check:
- Let the whale pass without rising. Between 1h and 4h on the next night: the far call (listen to it: it was
  made blind), a message, and "dreamt of the whale" +3 on colonists asleep indoors; -3 on nervous, volatile
  or wimp colonists. Nothing for those awake or sleeping outside.
- It should happen once. A passing in which the whale rose should bring no song.

### Part 6 round 241, ten thousand plates

Built: `milestoneTold` (saved), `MilestoneAt`, `Milestone` in `Finished` (SushiBar.cs); the bar's beauty in
`StatPart_FameScroll` (FameScroll.cs); `Regulars.MostNow` in place of the fixed six (BarProgress.cs). The marks
are 100, 500, 1000 and 5000, not ten thousand. A bar already past a mark gets its letter at its next plate.
The game keeps beauty in a grid, so the bar's new beauty may only show after a reload. Check:
- At a bar's 100th plate: a letter, the bar's beauty stat +5 with "Plates served" in its breakdown, and the
  inspect pane naming 500 as the next mark.
- With one mark passed a seventh regular should be able to form (before, never more than six).

### Part 6 round 242, name tags on the bottles

Built: `BarWorld.bottleLeft` (saved), `Regulars.PourFromBottle`, `BottleLeft`, `BottleSync` (BarProgress.cs);
the own-bottle pour in `Finished` counts down instead of rolling one in eight; the shelf's inspect pane and
`DrawShelves` (the lean). It is the inspect pane, not a hover, that names the keepers. Check:
- A regular who keeps a bottle: the shelf's inspect pane should say "Name (8 pours left)" and count down each
  time they drink from it; the eighth pour's review says "the last of it" and the bottle goes.
- With two pours or fewer left the bottle on the shelf should be drawn leaning (the angle is a guess).
- An old save's kept bottles should read 4 pours left.

### Part 6 round 243, the house bottle

Built: `houseCups` (saved), `SetHouseBottle`, a "Set aside a house bottle" order (shown with a bottle shelf
within six cells and no house bottle standing), a block in `Finished`, inspect lines on the bar and the
shelf; `BarProgress.ShelfNear`. The house bottle is not drawn on the shelf. Check:
- With a shelf by the bar and sake in the stock, press the order: one sake goes and the bar's inspect pane
  says ten cups are left. With no sake it refuses.
- Each five-star review should say they were poured a cup, tip a fifth more, and count the cups down; after
  the tenth a message says the bottle is finished and the order comes back.

### Part 6 round 244, the toast

Built: `Toast` (called where the round is poured in `Finished`), thoughts `OS_BarToast` (+3 mood, a day) and
`OS_ToastedWith` (+3 opinion of the host, ten days). The idea said one opinion point; three is the smallest
that shows. Check:
- When a wealthy regular pours a round from their own bottle with the host at the bar: "A toast!" over the
  host, "a toast at the bar" on the host, "raised a cup together" towards the host on each seated diner, and
  the pourer's review says the host raised a cup with them.
- With the host away from their post, the round is poured as before with no toast.

### Part 6 round 245, round in return

Built: `ReturnRound`, called in `Finished` just before the tip is worked out. Check:
- After a regular pours a round (their bottle is then finished), a diner who had a cup and gives five stars
  should, about one time in three, buy the regular's next bottle: a message, one sake out of the stock, the
  shelf showing the regular's bottle again at eight pours, the silver paid, and a line in the review.
- With no sake in the stock, or pouring sake switched off, nothing happens.

### Part 6 round 246, the rival's menu

Built: `Rival.Style`, `StyleName`, `StyleBeaten` (BarProgress.cs), called from `Finished` for five-star plates
not eaten by the rival's own diner; the ledger's rival line names the style. The style is fixed by the
rival's name, so nothing new is saved. Check:
- With a feud running, the ledger should say what the rival is known for. A five-star review of a dish of
  that style should end "better than X does its own ..." and the rival's standing should fall by two.
- Other styles, lower stars, or a feud that is over: nothing.

### Part 6 round 247, rivals on the scroll

Built: `BarWorld.beatenRivals` (saved), added when a feud is won (BarProgress.cs); the scroll's Read, inspect
count and beauty (FameScroll.cs). Check:
- Win a feud: the scroll's Read should end with "At the foot, the rivals seen off:" and the rival's name,
  the score and the bar; the inspect pane should count it and the scroll's beauty should be three higher.
- A save with feuds already won shows none of the old ones (they were not kept).

### Part 6 round 248, poaching back

While the colony is ahead in a feud (more of the rival's people seen off than bad reviews landed), the bar has an order, "Poach their cook": for 400 silver lying unforbidden on the map a skilled cook of the rival's (Cooking 10 to 14, at least a minor passion) walks in from the map edge and works as one of the colony for 15 days, then drops what they carry and goes home. The rival loses 8 standing the day they leave it. Once a feud; the ledger's rival section counts the days left. Code: `Rival.PoachBackReady`, `PoachBack`, `GuestCookTick`, `GuestCookLine` in `BarProgress.cs` (`BarWorld.guestCook`, `guestCookUntil`, `poachedBack`); gizmo and ledger line in `SushiBar.cs`. Check: with a feud at 1 to 0 the order shows; without the silver it refuses; the cook arrives as a colonist with the skill, cooks, and leaves on day 15 with a message (a cook away with a caravan leaves when back); the order does not return until the next rival; save and load in between.

### Part 6 round 249, loyal to the house

A cook paid a bonus to stay a second time becomes loyal to the house: a letter says so, they get a 60 day pride (`OS_LoyalToTheHouse`, +3), and no further bonus is ever needed for them. When the rival next tries the best cook and that cook is loyal, the offer is sent back unopened with a message, the pride is renewed, and the rival asks nobody here again for the rest of that feud. Code: `BarWorld.bonusOnce`, `loyalCooks`, `loyalTold`; `Rival.PayBonus` and `Rival.Poach` in `BarProgress.cs`; the thought in `Cooking.xml`. Check: pay one cook two bonuses over two offers, the letter and thought come on the second; lose another feud point, the refusal message shows once and no offer stands in the ledger; a new rival may try once again; save and load in between.

### Round 250 (leviathan round), the iron remembers

Built: `ironKnown`, `ironAt`, `ironBest`, `ironLoop`, `ironTurn` (saved), set in `Arrive` when an
`OS_OldIronTrophy` is mounted on the map and the whale is not the scarred one; one slow circle to seaward in
`Passing` at the nearest point of its course to the iron (Leviathan.cs); thought `OS_WatchedWhaleKin` (+8, five
days) given by `Watchers` in place of `OS_WatchedWhale` on such a pass. Check:
- With an old iron mounted, bring a whale by (dev: the leviathan arrival). At its nearest point to the iron it
  slows and turns one full circle (about 860 ticks, radius guessed at 8 to 9 cells), with a message, then goes
  on and leaves. Watch that the circle stays in the sea and does not carry it over land or off the map edge;
  the turn rate 0.42 degrees a tick and the speed are guesses.
- Watchers under open sky get "watched the Devil Whale circle" +8 in place of the +5.
- No iron, an iron still minified, the scarred whale, or a pass under the sea: no circle, the old thought.
- Boats in the path during the circle still provoke it as before. Save and load mid-circle.

### Part 6 round 251, the inspector eats

After a clean bill the inspector stays for a plate without saying who they are: the first visiting diner to finish a plate at the bar afterwards (not a colonist, the critic, the rival's diner or a feast guest) is revealed as the inspector. At four stars or better they write a line on the certificate (its inspect text counts them), the review says so, and the next inspection is put back five days; below four stars a neutral message and nothing more. A failed inspection clears the wait. Code: `inspectorDue`, `inspectorPlates`, `InspectorAte` in `SushiBar.cs` (set in `Inspection`, called in `Finished`); the line in `BarCertificate.cs`. Check: pass an inspection, serve the next visitor four stars: message, review line, "Inspector in" on the bar moves five days out, certificate shows the line; serve under four: neutral message only; only one diner per clean bill; save and load in between.

### Part 6 round 252, ten clean bills

At a bar's tenth clean bill a letter says so, the certificate by it gets a gilt frame drawn over the wooden one (new art `Textures/OpenSeas/Cooking/CertificateGilt.png`, made by `certificate_gilt` in `SushiBarArt.py` from the certificate's own texture), and from then on the inspector's warning letter comes seven days ahead in place of one (so the Scrub down button is there all week). The idea said "skip one warning"; built as a standing week's notice. Code: `Building_BarCertificate.GiltAt`, the certificate's inspect line; `Inspection` and `BarMap.DrawCertificates` in `SushiBar.cs`. Check: set `cleanBills` to 9 and pass an inspection: the letter, the gilt frame on the certificate (look at how it sits on the wooden frame, it was drawn blind; it stays when the seal goes dull), the next warning letter reads "Inspector in 7 days"; a bar under ten bills is warned a day ahead as before.

### Part 6 round 253, clear the ring

While the inspector is expected, a second button beside Scrub down, "Clear the ring": every stack of food in the bar's ring that is no longer fresh is carried by the nearest free hauler, one after the other, to the nearest free stockpile cell outside the ring that accepts it. Nothing is forbidden or destroyed; stacks no outside stockpile takes (or the hauler cannot reach) are left and the message counts them. Only stockpile zones are looked at, not shelves. Code: `ClearRing` and the gizmo in `SushiBar.cs`. Check: with the warning letter out and a rotting stack in the ring, press it: a colonist hauls it to a stockpile outside the ring, several stacks are queued in turn and each goes to its own cell; with no outside stockpile that accepts it the refusal message; with nothing going off the "nothing" message; the bar's inspect line "Now: ... going off" drops to 0 after.

### Part 6 round 254, mop and bucket

A new 1x1 building, the mop and bucket (`OS_MopBucket`, 20 wood and 5 cloth, Furniture; art `MopBucket.png` by `mop_bucket` in `SushiBarArt.py`). Within six cells of a bar: closing up and Scrub down take half as long (`JobDriver_CloseUp`), and while the bar is open one piece of filth in the ring is cleared every two hours (`Mop` in BarTick, `mopAt` saved), which stands in for "filth builds half as fast" since the dirt is the game's own. The bar's inspect text says so. Code: `BarProgress.MopBucketNear`; `Mop` in `SushiBar.cs`; def in `Cooking.xml`. Check: the bucket builds from Furniture and looks right; with it by the bar the closing-up bar fills in half the time; drop filth in the ring with the bar open and one piece goes about every two hours, none while closed; without the bucket nothing changes.

### Part 6 round 255, season filter on bills

A dish bill's own window (any recipe of this mod, `OS_...`) has a tick box at the top right, "Fish in season only". With it ticked the cook is offered only fish at their best in the map's season; fish of other seasons are refused where the game asks whether an ingredient is allowed. Other ingredients and legendary fish (no season) are untouched; a map with no season ignores the box. Ticked bills are saved by load id in the world. Code: new `SeasonBills.cs` (Harmony postfixes on `Bill.IsFixedOrAllowedIngredient(Thing)` and `Dialog_BillConfig.DoWindowContents`, registered from `Cooking.Patch`); `BarWorld.seasonBills`. Check: the startup log line "dish bills have a 'fish in season only' box"; open a dish bill's details: the box sits top right clear of the title and the close X (position guessed); tick it with only out-of-season fish in stock: the bill reports no ingredients; add a fish in season: it is cooked; the tick survives save and load; other mods' bills show no box.

### Part 6 round 256, season calendar

The catch board's Read window has a button at its top right, "Season calendar", that swaps to a second page (and "The board" swaps back): four columns, spring to winter, each with the dish style in fashion and every fish at its best then, with the fish poor then in grey beneath; the map's present season is marked "(now)" in gold. The window widens to 760 for the page. Code: `Dialog_CatchBoard.calendar`, `DrawCalendar` in `CatchBoard.cs`. Check: the button is clear of the close X; four columns fit without clipping and scroll if long; each fish appears once under "at their best" and once under "poor" two seasons on; the marked season matches the board's own season line; swapping back restores the board.

### Part 6 round 257, firsts on the board

The catch board's season section has a new line naming every in-season fish whose "first of the season" plate has not been served this year (all of them, not a shortened list), each marked "(in store)" when some is already in stock; when all have been served it says so. The remembered firsts were raised from 60 to 200 so a long fish list does not forget this season's. Code: `BarWorld.FirstPending` in `BarProgress.cs`; the line in `Building_CatchBoard.Lines` (`CatchBoard.cs`). Check: at the start of a season every best fish is listed; serve the first plate of one (triple tip as before) and it leaves the list within a couple of seconds of reading; fish in stock show "(in store)"; the next season lists the new ones.

### Part 6 round 258, last of the season

In the last three days before the season turns, a dish of a fish at its best this season is a farewell plate: half a star more (five at most) and the review says "the last X of the season". A regular who gets one takes that dish as their usual from then on, with a message. Not at a feast. Code: `BarProgress.SeasonEnding`, `Regulars.SetUsual` in `BarProgress.cs`; the block in `Finished` (`SushiBar.cs`). Check: three days before a season change serve an in-season fish: the review line and the half star; four days before: nothing; a regular so served shows the dish as their usual in the regulars list and asks for it next visit; a fish not in season gets nothing.

### Part 6 round 259, fireworks for a wedding

A wedding that is a success (all guests fed, centrepiece served) with a mean of four and a half stars ends under ten bursts over the bar in white and gold; the letter says so. If the couple became regulars that night, `BarWorld.coupleFireworks` is set and their anniversary visits tip two and a half times in place of double, the review saying they still talk about the fireworks. Code: `whiteWorks` (saved), the block in `Wedding`, the colour choice in `Festival`, `BarMap.Burst(at, kind)` and a fourth burst material in `SushiBar.cs`; new art `FireworkWhite.png` (`firework_white` in `SushiBarArt.py`, the gold burst whitened). Check: a successful wedding at 4.5 stars or more: ten bursts alternating white and gold with the firework sound, the letter's line; under 4.5: none; a festival after it is back to red, gold and blue; the couple's anniversary review and tip.

### Round 260 (leviathan round), the slick

Built: `slickDay` (saved, set in `PourScent`), `SlickAt`, `DrawSlick` from `MapComponentUpdate` (Leviathan.cs);
`CompFishGrade.fresh` and `PostSpawnSetup` (FishGrade.cs); art `Textures/OpenSeas/Leviathan/Slick.png`
(`Source/AudioGen/cloud/SlickArt.py`). The slick lasts until midnight of the day poured, not only for the pass.
Check:
- Pour perfume on the sea during a passing: a pale sheen 18 cells across lies there, turning slowly, until
  midnight (look at it: the art and the altitude, `AltitudeLayer.Filth`, are guesses; it may sit under or over
  the water's own shader, or over boats).
- A fish caught and first set down within nine cells of the pouring that day is one grade finer than rolled
  (hard to see on one fish: catch a dozen in and a dozen out and compare). Fish split from a stack, bought, or
  butchered from a swimming fish are not changed. Fish that merge into a stack on landing are not changed.
- Next day: no sheen, no bonus. Save and load with the slick down.

### Part 6 round 261, watching the fireworks

At the first burst of a display (festival or wedding) everyone not hostile who is out of doors, awake, on their feet and within thirty cells of the bar gets "watched the fireworks" (+3 for two days), and a message counts them. Colonists not drafted, not on a forced job, not dining at the bar and not closing up stop for about five seconds facing the bar, then resume their job. "Within sight" is built as unroofed and within thirty cells, with no line-of-sight test. Code: `WatchFireworks` in `SushiBar.cs` (called from `Festival` when the first of ten bursts goes); thought `OS_WatchedFireworks` in `Cooking.xml`. Check: on a good festival night colonists in the yard pause and face the bar, then carry on with what they were doing (watch that an interrupted hauler does not drop what it carries for good); the thought on them and on guests outside; nobody indoors gets it; once per display.

### Part 6 round 262, festival stall

A new 1x1 building, the festival stall (`OS_FestivalStall`, 40 wood and 15 cloth, Furniture; art `FestivalStall.png` by `festival_stall` in `SushiBarArt.py`). Within twelve cells of a bar, on a festival night while the evening is on, every half hour one plate of the festival's style is taken from the bar's stock and paid for at the bar's price times 1.25, with a floating note over the stall. No pawn comes, no seat, no review, and it does not count toward the fireworks. The bar's inspect text and the closing message give the stall's tally. Code: `BarProgress.StallNear`; `Stall`, `stallAt`, `stallSold`, `stallSilver` in `SushiBar.cs` (from `Festival`). Check: the stall builds and looks right; on a festival night with grilled (midsummer) or stew (midwinter) plates in stock one goes every half hour and the takings rise; with none of that style nothing sells; on an ordinary night nothing sells; the diners' festival dishes are not starved (the stall takes the first such plate in stock, so keep enough).

### Part 6 round 263, spring and autumn

Two more festival nights: the spring thaw on the 8th day of the year (dish: raw) and the harvest on the 38th (dish: fried), run exactly like midsummer (23rd, grilled) and midwinter (53rd, stews); letters, the stall, the fireworks and the festival dish all follow the night's kind. While a festival is on, five paper lights are drawn in a sagging string over the bar in the night's colour (pale green, red, amber, ice blue), swaying a little. Code: `FestivalDate`, `FestivalIndex`, `FestivalName`, `FestivalColours`, `FestivalKind`, `FestivalStyle` and `BarMap.DrawFestivalLights` in `SushiBar.cs`; art `FestivalGlow.png` (`festival_glow` in `SushiBarArt.py`), tinted by the material. Check: on days 8 and 38 the morning letter names the festival and the dish style is raw or fried in the bar's inspect text; the lights appear over the bar from the festival hour to closing in the right colour for each of the four (their place, 1.35 cells above the bar's centre, and size are guesses); the old two festivals are unchanged.

### Part 6 round 264, quality on the tea set

The jade tea set now has a quality (CompQuality on `OS_TeaSet`, from the carver's Crafting; sets from before count as normal). An excellent set or better adds a further half star to the ceremony (two in all) and the review says "a jade set of rare workmanship". A legendary set has a fixed name of its own (two words picked by its id, such as "the Still Rain"): the review uses it, and the first ceremony made with it writes the name, the bar and the host on the fame scroll, with a message. Code: `SetQuality`, `SetTitle` and the ceremony block in `Finished` (`SushiBar.cs`); `BarWorld.namedSets`; the scroll's text in `FameScroll.cs`; def and description in `Cooking.xml`. Check: a newly carved set shows a quality; old sets load without errors and read normal; dev-set one to excellent: the ceremony gives two stars and the bar's inspect line says so; legendary: the name in the review, the message once, the line on the scroll's Read text.

### Part 6 round 265, ceremony for regulars

With a jade tea set in reach, each visit of a regular is counted as the host turns to them, and on the fifth the host makes them the tea ceremony as for a critic or magnate (it needs tea or matcha; without, the offer waits for the next visit). Once for each regular, with a message; from then on that regular's tip is a tenth larger for good. "Fifth visit running" is built as the fifth counted visit, with no reset for gaps. Code: `Regulars.TeaVisit`, `TeaGiven`, `TeaHonoured` and `BarWorld.teaIds`, `teaVisits`, `teaHonoured` in `BarProgress.cs`; `BeginCeremony` and the tip line in `Finished` (`SushiBar.cs`). Check: tea ceremony on in the menu, a host able to make it, a tea set and a pot of tea in reach: a regular's fifth visit gets the ceremony (the review says so, stars as for any ceremony) and the message; their later tips are a tenth up; they are not given it again; without the set nothing is counted.

### Part 6 round 266, matcha for the ceremony only

A tick box on the bar's menu, "Keep the matcha for the tea ceremony" (off by default, saved): with it on, raw dishes are not dusted with matcha and take the bar's other sides as if there were none, so what matcha there is goes to the ceremony. The bar's inspect text says so while matcha is in reach. Code: `keepMatcha` in `SushiBar.cs` (the side choice, the menu, the inspect line). Check: with matcha and wasabi in reach and the box off a raw dish is "with a dusting of matcha"; with it on the same dish takes wasabi and soy and the matcha count does not drop; the ceremony still whisks matcha; the box survives save and load.

### Part 6 round 267, matcha sweets

A new item, the matcha sweet (`OS_MatchaSweet`, art `MatchaSweet.png` by `matcha_sweet` in `SushiBarArt.py`), made four at a time at the sushi counter from two matcha and rice (`OS_MakeMatchaSweets`, Fine Dining). With sweets in the bar's reach, a diner giving four stars or more is offered one after the plate: it is used up, added to the bill at twice the bar's price for its value, the tip is a twentieth larger, and the review says "and a matcha sweet after". Not at a feast or for the rival's diner. No menu toggle: keep the sweets out of reach to stop it. Code: `SweetName` and the block at the tip in `Finished` (`SushiBar.cs`); defs in `Cooking.xml`. Check: the recipe shows at the counter and makes four (the rice count is by volume, as the other rice recipes: see what it really takes); a four star diner uses one sweet and pays more; a three star diner is not offered one.

### Part 6 round 268, tea for the cook

The bar counts each day whose plates its diners ate (by the cook's name on the plate). In the hour before opening the cook who made most of yesterday's is sent to drink a cup of green tea from the ring, after the host's; once calm (`OS_TeaCalm`) they are collected, with a message, and the first dish they cook that day is raised to good if it would have come out lower ("A steady hand" floats over them). A host who is also that cook needs only their own cup. A cook not on the map, or no second cup, and nothing happens that day. Code: `DayCook`, `RollCooks`, `CookTea`, `SteadyDish` and their fields in `SushiBar.cs`; the call in `Cooking.cs` where a dish is judged. Check: serve several plates by one cook, next day before opening with two tea cups in the ring: host and cook each drink one, the message, the bar's inspect line; the cook's first dish with poor fish comes out good, the second does not; the cap by fish tier is deliberately ignored for that one dish; save and load between.

### Part 6 round 269, rattled

A host who that day is seen drafted, bleeding, or in a social fight is rattled for the evening: the first long wait of the night costs half a star more than it would and the review says who was not themselves and why. One wait a night. A host collected by the tea break that day is not rattled. The bar's inspect text says when the host is rattled, why, and that tea would settle them. "Hurt" is built as bleeding when the bar looks; the bar only notices what is going on at its own ticks. Code: `Rattle`, `Rattled`, `rattledDay`, `rattledUsed`, `rattledWhy` and the wait line in `Finished` (`SushiBar.cs`). Check: draft the host for a few seconds in the morning: the inspect line; that evening the first diner kept waiting long loses the extra half star with the review line, the second does not; with a tea cup in the ring before opening the host drinks and the line goes; next day it is clear.

### Round 270 (leviathan round), answering the song

Built: `songAnswered`, `calmPass` (saved), `Answer` from `Song`, read in `Arrive` and `InPath` (Leviathan.cs);
item `OS_ShellHorn` with recipe `OS_CarveShellHorn` (25 wood, crafting spot or sculpting table, Crafting 4; art
`ShellHorn.png` by `shell_horn` in `SushiBarArt.py`); sound `OS_Leviathan_Horn` with a generated clip
`Sounds/OpenSeas/Leviathan/Horn1.wav` (`Source/AudioGen/cloud/ShellHorn.py`); thought `OS_AnsweredSong`. The
horn is carved of wood, since the mod has no great shell item. Check:
- Carve a horn. Let a whale pass in peace; on the next night between 1h and 4h keep a colonist awake outdoors
  within fifteen cells of the horn (or carrying it): the horn note after the song (listen to it: it was made
  blind), the floating text, the message, "answered the whale" +4 on them.
- Nobody outdoors, or no horn near: the song as before, no answer.
- The next whale to pass: a boat must be nearer its path to provoke it (about three tenths nearer). The one
  after that is back to normal. The scarred whale is unchanged. Save and load between the answer and the pass.
- The horn's picture is rough: look at it in the game and say if it should be redrawn.

### Part 6 round 271, hot sake

In winter (the map's season), a bar with a fuelled campfire or fuelled stove, or a powered electric stove, within its stock ring warms its sake: while it pours sake and has a bottle in reach every diner's wait counts a quarter shorter, a diner poured sake has "with sake warmed at the fire" in the review, and none of them makes a scene. The bar's inspect text says so. Only the three vanilla defs (`Campfire`, `FueledStove`, `ElectricStove`) are looked for. Code: `HotSake` and the lines at the wait and the pour in `Finished` (`SushiBar.cs`). Check: winter, a lit campfire within 6.9 cells, sake in the ring and pouring on: the inspect line; reviews say warmed; no "(and made a scene)" over many diners; let the fire burn out or wait for spring and it stops.

### Part 6 round 272, shaved ice

A new item, shaved ice (`OS_ShavedIce`, melts in a day, keeps in the ice box or cold; art `ShavedIce.png` by `shaved_ice` in `SushiBarArt.py`), made six cups at a time at the sushi counter from one ice block and one citron (`OS_ShaveIce`). In summer, with a cup in the bar's reach, one is sold after the plate to a pauper or an ordinary purse at the bar's plain price for it, and it gives back the star lost to a long wait or the half lost to a wait (five at most); the review says so. Not at a feast or for the rival's diner. Code: `IceName` and the block before the tip in `Finished` (`SushiBar.cs`); defs in `Cooking.xml`. Check: the recipe at the counter (see what it takes of each: counts are by the game's volume rule); the cups melt in a day outside an ice box; in summer a pauper kept waiting gets the review line and the star back; a wealthy diner is not offered one; no sale outside summer.

### Part 6 round 273, making it right

A regular who pays in advance (their tab was written off) and gives five stars three visits running offers to pay the debt back: a box with two buttons. "Take the silver": the bar is paid what was written off for them (fifty where the sum was never recorded, as for debts from before this round), the written-off total falls, and they may run a tab again. "Wave it away": they may run a tab again all the same and are a friend of the house for good, a fifth more on every tip and a line in their reviews. A visit under five stars resets the count. Code: `Regulars.MakingRight`, `HouseFriend`, the per-regular debt record in `BadDebts`, and `BarWorld.debtIds`, `debtAmts`, `rightIds`, `rightRuns`, `houseFriends` in `BarProgress.cs`; the calls in `Finished` (`SushiBar.cs`). Check: write off a tab (dev: leave a regular away fifteen days), serve them five stars three times: the box on the third; each button's message and effect (the ledger's "paying in advance" list loses the name; tabs run again; the friend's review line and tip); closing the box with neither button leaves them paying in advance with the count reset.

### Part 6 round 274, the reminder

Ten days into an unpaid tab the ledger offers a button under the regulars, "Send NAME a polite note about their tab" (10 silver from the map for the runner; the longest-standing tab first; one note a tab). For five days after, that regular comes with the first party of their own people to visit, whatever their usual gap, and settles as regulars do on arriving; the tab is not written off while the note is out. "Within three days" is built as "with their people's next visit inside five days", since regulars only arrive with visitors of their faction. Code: `Regulars.Reminded`, `ReminderFor`, `ReminderLine`, `SendReminder`, `BarWorld.remIds`, `remTicks` and the two guards in `BadDebts` and the visit loop (`BarProgress.cs`); the ledger button in `SushiBar.cs`. Check: a regular with a tab away ten days: the button; without ten silver it refuses; sent, the message; when their faction next visits they come along and the tab is paid; the write-off at fifteen days does not fire inside the five days and does after if they never came.

### Part 6 round 275, tabs that carry

Built: a "Let tabs carry" tick box on the menu under the tab limit (`carryTabs`). With it a regular settles only what is past half the limit at each visit (the four-star fifth is paid on that part) and the review says what was left running. Whoever leaves owing is noted in `BarWorld.carryIds`; once every fifteen days `Regulars.Interest` adds a tenth, rounded up, to each such tab, with one message. The write-off is unchanged and takes the interest with it. Inspect line says "carrying, a tenth a season".
Check: tick the box with a limit of 200: a regular owing 150 settles 50 and leaves 100 plus the new plate; fifteen days on the message comes and the tab is a tenth larger; untick and the next visit settles the lot; old saves load with the box off.

### Part 6 round 276, settling up day

Built: `Regulars.SettlingDay(map)` (the fifteenth day of a quadrum) and `SettleNotice` (one morning message if anything is owed, `BarWorld.settleTold`). That day `Arrive` brings every regular with a tab along with visitors of their faction whatever their gap; in `Finished` such a regular settles the whole tab even where tabs carry, tips a fifth more (`slateDay`), and the review says the slate was cleared. Deviation: "asked in" still needs visitors of their own faction on the map, as all regulars' visits do.
Check: on day 15 of a quadrum with tabs owed the message shows once; a regular with a tab arrives with their faction's visitors though they came recently; with tabs carrying they still settle the lot and the tip is larger; `GenLocalDate.DayOfQuadrum` compiles.

### Part 6 round 277, sort the cards

Built: the headings of the regulars' table on the ledger are buttons (`Dialog_BarLedger.cardSort`, static, not saved). `Regulars.Cards(sort, today)` sorts by name, usual, most stamps, biggest tab, kept bottle first, or next birthday counted on from today; the sorted heading is marked with a star and a second click returns to the old order. Ties fall back to the old order.
Check: each heading sorts as said; birthday sort puts today's or the next one first and wraps the year; the highlight and tooltip show on the headings; clicking again restores biggest-tab-first.

### Part 6 round 278, lapsed regulars

Built: `Regulars.Lapsed` (nothing owing, fifteen days away) marks the name on the ledger's cards "(lapsed)", or "(written to)". A ledger button has the map's best cook write to the one longest away (`WriteTo`, `BarWorld.noteIds`; free, once per absence, no job is run: the letter is simply sent). In `Finished` `CameBack` spends the note: tip a quarter more and a line in the review. Deviation: the note does not summon them alone; like all regulars they come with the next visitors of their own faction.
Check: a regular with no tab fifteen days away shows "(lapsed)"; the button names the best cook and the regular; after it the card says "(written to)" and the button moves to the next; on their next plate the tip is larger and the review says so, once.

### Part 6 round 279, the gold card's seat

Built: `goldSeatIds/goldSeats/goldSeatNames` on the bar and `GoldSeat(diner)` in `Finished` before the tip. The seat a gold-card regular first eats at with the card is named theirs (message; at most eight a bar, oldest dropped); eating there again is half a star better. `BarMap.DrawBrassPlates` draws `BrassPlate.png` at the foot of each named seat's cell, the name is drawn under it at the closest zoom, and the inspect text lists the names. Deviation: the regular picks the seat by sitting in it; the player does not choose.
Check: a regular with thirty stamps gets the message on their next plate and the plate shows at that cell (offset and altitude are guesses); in that seat again the review gains half a star and says so; in another seat it does not; the name label shows only zoomed right in; old saves load.

### Round 280 (leviathan round), the circle counted

Built: `LeviathanSea.CircleDone`, called in `Passing` where the slow circle off the iron's shore ends. Colonists who watched the passing are noted on the iron (`CompOldIron.circleIds`, `circles`). The first who had watched a circle before says so: a mote and a message, `countedBy` is set, the iron's inspect text gains a line, and `GetStatOffset` gives it +15 beauty from then on.

Check:
- with an old iron mounted, two passings each watched by the same colonist through the circle: the message comes on the second, once only;
- the iron's inspect text shows the line with the name and the count of circles, and the count rises on later circles;
- the iron's beauty is 15 higher (`ThingComp.GetStatOffset` compiles on this game version; the map's beauty may need the iron reinstalled or a reload to show it);
- old saves with an iron load.

### Part 6 round 281, a friend's first order

Built: `goldFriend`/`goldFriendDish` on the bar, set in `GoldSeated` from the regular's usual. Where the order is picked the friend takes that dish if it is in stock (mote: "I'll have what they have"). `FriendOrdered`, called from `Regulars.Reviewed`, makes a five-star plate of it certain to make them a regular (no coin toss; the cap on regulars still holds).
Check: a gold-card regular's friend is served the regular's usual when it is in stock; at five stars they become a regular every time; with another dish or fewer stars the old rules apply; the mote does not repeat if the order is picked more than once.

### Part 6 round 282, fisher's eye

Built: new `Source/FisherEye.cs`: Harmony prefix, postfix and finalizer on `FishingUtility.GetCatchesFor` (found by name, arguments read by position), registered in `Cooking.Patch`. The prefix sets `FishGrade.fisher`; `FishGrade.RollOnce` then weights the roll by that pawn's Animals skill (at 20: trash a fifth, poor three fifths, prize doubled, legendary half as many again). The postfix sends a message naming a colonist who lands a legendary fish. Other sources of fish roll as before.
Check: the startup note says the catch method was found (the name `GetCatchesFor` and its `List<Thing>` result are from memory); `__args` works with the Harmony in use; a level 20 fisher lands visibly fewer trash and more prize fish over a few dozen catches; a legendary catch gives the message once; no fisher is left remembered after an error.

### Part 6 round 283, the trophy board

Built: new `Source/TrophyBoard.cs` (`Building_TrophyBoard`, def `OS_TrophyBoard`, 40 wood and 2 gold, Furniture). Its button mounts one legendary fish lying unforbidden within twelve cells (no hauling job); "Take the fish down" discards it. `CompFishGrade.caughtBy` (saved, kept through splits, part of stacking) is set by `FisherEye` on a colonist's legendary catch and shown on the board. `BarProgress.TrophyNear`: a mounted board within six cells gives +0.1 reputation per plate of four stars or better, and a line in the bar's inspect text. `BarMap.DrawTrophies` draws `TrophyFish.png` tinted pale, rainbow-pink, blackened or silver over the board. Art: `TrophyBoard.png`, `TrophyFish.png`.
Check: the board builds; with a legendary fish near, the button mounts it and the stack loses one; the fish draws over the board in the right tint (size and offset are guesses, art drawn blind); inspect text names the fish and the fisher; the bar's reputation rises a little faster with it near; legendary fish caught by different colonists do not stack together.

### Part 6 round 284, specimen of the day

Built: `SpecimenOfDay()` on the bar finds a raw fish of the day's kind, prize or legendary, unforbidden in reach. In `Finished`, the first diner each day (`specimenDay`) to have a dish of the fish of the day while one lies there is served from it: one specimen is used up, the silver is doubled, reputation +1, the next party comes within half a day, with a message and a line in the review. The bar's inspect text says when a specimen is in store or has been served. Deviation: the note is on the bar's inspect text, not drawn on the menu board.
Check: with a prize fish of the day's kind by the bar the inspect line shows; the first dish of that fish eaten doubles the pay and takes one raw specimen; a second that day does not; none during a banquet.

### Part 6 round 285, an apology in person

Built: a gizmo "Send the host to apologise" while bad talk lasts and the bar has a host. `Apologise` ends the talk at once and takes the host off the bar for 30,000 ticks (`apologyHost`, `apologyUntil`, saved); `ApologyBack` in `BarTick` restores them and puts whoever covered back as apprentice. Inspect line while away. Deviation: the host is not walked off the map; they just stop being the bar's host for half a day, and the player could assign another by hand.
Check: after a one-star review the button shows; pressing it clears the bad-talk line and the host; an apprentice takes over if there is one; half a day on the host is back with a message and the apprentice is apprentice again; saving and loading while away works.

### Part 6 round 286, the complaint book

Built: `Complain(diner, dish, why)` in `Finished` for an honest one-star review (not a rival's, not a banquet): an entry with day, diner, dish and a cause read from the review's wording (the wait, not what they wanted, the host's manner, else the dish). Lists `complaints/complaintCauses/complaintDays`, last thirty, saved. The third of one cause inside fifteen days gives a caution message with what would mend it. `ComplaintLines()` feeds a new ledger section "The complaint book": the season's tally and the last six entries.
Check: a one-star plate adds an entry and the section appears; the cause matches the review; three alike within fifteen days give the message once; a rival's plant is not entered; old saves load with an empty book.

### Part 6 round 287, the book's first page

Built: `BarWorld.firstPage` (saved), set in `GuestBook.Flush` with the first entry ever written (an older book takes its oldest surviving entry). It heads the Read window and the book's inspect text and is not lost when the book fills. `GuestBook.ReadOut`, called from the bar's `Anniversary` with the letter, gives a message with the words and the new thought `OS_FirstPageRead` (+3, three days) to every colonist on a map with a guest book.
Check: the first entry shows as "First page" in the inspect text once there are two entries, and heads the Read window; on the bar's anniversary the message comes and colonists have the thought; an old save's book adopts its oldest entry.

### Part 6 round 288, a page torn out

Built: `GuestBook.Scrawl(map, diner)` from the bar's `Walkout`: one walkout in four on a map with a guest book scrawls a line (`BarWorld.scrawls`, at most three, saved), with a message. Each takes four from `GuestBook.Beauty()`. The scrawls show in the book's inspect text and at the top of the Read window. A button on the book, "Have a page torn out", needs a bar on the map whose host has Social 8 (`TearOut`): one scrawl goes and that bar loses a point of reputation.
Check: walkouts now and then scrawl and the book's beauty drops; the button shows only while there is a scrawl; without a Social 8 host it refuses; with one the scrawl goes and the bar's reputation falls by one.

### Part 6 round 289, the cook in the book

Built: `GuestBook.Heard` takes the cook's name (from the diner's job, `cookName`) and the entry ends "(cooked by X)". `OwnEntries`/`FoundOwn` with `BarWorld.ownIds/ownCounts` (saved): a colonist reading the book in passing who has an entry of their own they have not found before gets the new thought `OS_FoundOwnName` (+6, two days) and a different mote. Old entries have no cook and are not counted. The match is by short name, so two colonists of one name share entries.
Check: a new entry ends with the cook's name; that cook, walking by the book, gets the thought once per new entry and not again on later readings; other readers get the old behaviour.

### Round 290 (leviathan round), fishing the slick

Built: `LeviathanSea.SlickOn` and `SlickLine()`, shown on the catch board with the wake line: where the slick is and the hours left of the day. In `FisherEye.cs`, a guarded Harmony postfix (`Cells_Post`) on `WorkGiver_Fish.PotentialWorkCellsGlobal`: while a slick lies on the map and the listed fishing cells include some within it, only those are offered. Deviation: "prefers" is built as "is offered only", so if the slick's cells cannot be fished for another reason the fisher finds no work there that day.

Check:
- the startup note says the fishing work giver's cells were found (`RimWorld.WorkGiver_Fish` and `PotentialWorkCellsGlobal` are names from memory; if not found nothing changes);
- pour perfume on water inside a fishing zone: the catch board shows the slick line, and fishers fish within nine cells of it;
- with the slick outside every fishing zone fishers fish as before;
- fishers do not stand idle while the slick lies in a zone (if they do, the filter should be loosened).

### Part 6 round 291, a reading corner

Built: in `Cooking.xml` a `JobDef` and `JoyGiverDef`, both `OS_ReadGuestBookSit`, using the game's `JobDriver_SitFacingBuilding` and `JoyGiver_InteractBuildingSitAdjacent` (as the chess table does): with a chair in a cell next to the guest book, colonists sit and read it for about an hour as meditative recreation. In `GuestBook.cs` one sitting there always counts as a reader (the thoughts come without the one-in-four chance), and `VisitorLine` adds an entry once a day from a visitor passing within three cells while a chair stands by the book. Deviation: visitors do not sit; they write in passing.
Check: the two defs load without errors (class and field names are from memory of the game's chess defs); with a chair beside the book colonists choose "reading the guest book" for recreation and gain joy; a visitor adds a line at most once a day; without a chair nothing changes.

### Part 6 round 292, a painted star

Built: `BarMap.DrawStars` in `MapComponentOnGUI` draws `StarGold.png`/`StarHalf.png` (12 px, centred) under a named bar's name, counted in halves by `HalfStars` (reputation / 10, between 2 and 10), greyed when shut, with tonight's word (`UnderWord`) on the line below; the asterisks remain as a fallback if the textures are missing. `StarCheck` in `BarTick` with `starsShown` (saved): a newly gained whole star plays `OS_Bar_StarChime` (`StarChime1.wav`, made by `StarChime.py`) and sends a message. Note the half-star count rounds differently from the old whole-star line at some reputations.
Check: the stars draw centred under the name at the right height and size (offsets are guesses; art and sound made blind); a half star shows at e.g. reputation 50; the word sits below without overlapping; raising reputation past a multiple of 20 gives the chime and message once; loading a save does not chime.

### Part 6 round 293, the closed sign

Built: `ClosedWhy()` on the bar (cached for a hundred ticks): "shut", "day off", "opens at Nh", "host away", "no host" or "sold out", or null when it is serving. `DrawStars` and the old `UnderName` show it where the evening's word goes when there is no occasion, and the inspect text has a line for a named bar.
Check: under a named bar's name the right words show for each case (toggle open, set a day off, wait for closing, empty the ring, remove the host); an occasion's word still wins; "sold out" clears within a couple of seconds of restocking.

### Part 6 round 294, a price war

Built: `PriceWar()` in `BarTick`, once a day per bar: `cutRun` counts the days running that the bar's markup was lower than the day before (`markupWas`, `priceDay`, all saved). Two bars on one map each at three or more lose three reputation apiece with a message, and both runs reset. An inspect line warns from the second day. "Undercutting each other" is read as "both cutting their own price day after day"; the bars' prices are not compared with one another.
Check: lower two bars' markup on each of three days: the message comes on the third day and each loses three reputation; one bar alone cutting does nothing; a day without a cut resets that bar's count.

### Part 6 round 295, sister bars

Built: `sister` on the bar (saved by reference, kept on both; `Sister`, `SetSister`). A menu button opens a float menu of the map's other bars, or ends the sisterhood. `PoachCrowd` skips a sister. Where a queuer would give up, they join the sister's queue instead when she is open, in hours, not at a banquet and has room, with a mote and no reputation loss. Inspect line on both. The guest book is already one book for the colony, so nothing was needed there.
Check: declare sisters from one bar's menu and both inspect texts say so; a cheaper sister no longer takes followers; fill one bar's queue and wait: the one who would give up walks into the other's queue; destroying one bar frees the other; save and load keeps the link.

### Part 6 round 296, the follower's seat

Built: `Eldest` (the first living entry of `following`), named in the ledger's house section and the inspect text. In `Finished` with followers' night: when the eldest follower has eaten on that night (`toastDay`), a mote and message, and for 2,500 ticks (`toastUntil`) every plate finished at the bar tips a tenth more, with "after the toast" in the review. Deviation: the toast comes when they finish their plate, not when they sit down.
Check: with a following, the ledger names the longest-standing one; on followers' night their plate triggers the toast once; plates in the next hour show a larger tip and the words; the hour ends on time.

### Part 6 round 297, followers with one bar

Built: in `BarMap.Follow`, a lone bar no longer refuses followers: the first five-star review from a diner is noted in `fiveOnce` (ids, last sixty, saved) and the second makes them one of the following. Two or more bars behave as before. Followers come back only if they are kept as world pawns by something else or visit again by chance; nothing new keeps them.
Check: on a one-bar map a diner's second five-star plate gives the "Will come back" mote and the following count rises; at ten, followers' night is offered; with two bars one review is still enough.

### Part 6 round 298, the knife on the ticket

Built: `CookAtWork` on the bar (cached sixty ticks): true while a free colonist within the ring (plus two cells) is on a `DoBill` job whose recipe makes a dish. While it is true, `JobDriver_DineAtBar` counts the wait every other tick, and `DrawTickets` draws `Ticket_Knife.png` on the corner of each unserved diner's ticket. Deviation: there is no per-order "cut to order" in the mod, so the knife shows on every waiting ticket while anybody is cooking for the bar, not only on the ticket whose dish it is.
Check: with a cook working a dish bill beside the bar, waiting diners' tickets show the knife (offset and size are guesses, art drawn blind) and they wait about twice as long before walking out; when the cook stops the knife goes within a second.

### Part 6 round 299, tidy orders

Built: `CookToOrder` notes each bill it touches (`NoteOrder`; `orderBills/orderAdded/orderOurs`, not saved). `TidyOrders` in `BarTick`: once no seated diner is unserved, what the bar added and nobody made is taken back off each bill, and a bill the bar itself created that is left at nothing is deleted from the counter, with a quiet message. Player-made bills are only reduced by what the bar added. The pointed-at-fish and standing-order bills are not tracked.
Check: press Cook to order with a diner waiting, then let them be served from elsewhere or walk out: the bill's count drops back and a bill the button created disappears; a bill of your own with the same recipe keeps its own count; a cook midway through the order is not interrupted badly when the bill goes.

### Round 300 (leviathan round), the whale answers back

Built: `hornBlower` (set in `Answer`, saved) and `calmCall` (500 ticks, set in `Arrive` for a calm pass). In `Passing`, while the whale is at the surface, the count runs down and `CallBack` plays the song once: colonists out of doors get `OS_HeardWhaleCall` (+3, two days), the one who blew the horn gets `OS_WhaleAnsweredBack` (+10, eight days) wherever they are on the map, with a mote and a message. A whale provoked out of `Passing` before then does not call.

Check:
- answer the song with a shell horn, then wait for the next Devil Whale: about 500 ticks into its passing the song plays once and the message comes;
- the blower has the strong thought, others outdoors the small one, those indoors nothing;
- a scarred whale, or one attacked early, does not call;
- saving between the answer and the pass keeps the blower.

### Part 6 round 301, who got it

Built: `WhoGotIt(diner, fish, pointedAt)` in `Finished` where the pointed-at fish is weighed. When a diner eats the last dish of a fish that another seated, unserved diner pointed at, the pair is noted (`gotFrom/gotBy`, not saved). When the one who pointed then eats something else, the review names who got it, and each has the new social thought `OS_TookMyFish` (-5 opinion, one day) about the other.
Check: seat two diners, one pointing at a fish with a single dish of it in stock; serve it to the other: the pointer's later review names them and both have the opinion thought; with two dishes of that fish nothing is noted; the existing "sorry" sake for a missed pointed fish still happens.

### Part 6 round 302, reserved in the tank

Built: a fish a waiting diner pointed at is spoken for. `Reserve` (in `BarTick`) picks the smallest stack of that fish in a tank by the bar and puts it in the static `spokenFor`; `Building_SushiBar.Spoken(thing, bill)` is asked first thing in `SeasonBills.Allowed_Post` (the postfix on `Bill.IsFixedOrAllowedIngredient`), and says no for every bill but the ones in `pointBills`, which `PointOrders` fills with the bills it orders for pointed-at fish. The stack is let go the next time the bar looks once the diner is served or gone, and during a banquet. `BarMap.DrawTankFish` draws a paper tag (`SpokenTag.png`) over the fish; the bar's text has a "Spoken for in the tank" line; a "Spoken for" mote goes up once. Nothing is saved. ErrorOnce id 81223651.
Check: a diner points at a fish in the tank: "Spoken for" floats over the tank, a tag swims with one fish, and the bar's text names fish and diner. A cook with another bill that could use that fish leaves that stack alone (and takes another stack of it if there is one); the "ordered" bill for the pointed-at fish still uses it. After the diner is served or walks out the tag goes and the stack is free again within one bar tick. The whole stack is held, not one fish of it: see that this is no nuisance with big stacks. The reserve only works if the patch on `Bill.IsFixedOrAllowedIngredient` went in (the same one the "fish in season only" box needs). Hauling and eating raw are not stopped, only bills.

### Part 6 round 303, feeding as a show

Built: `feedHour` on the bar (saved; -1 is none), set from a new "Feeding hour" button shown on a bar with a tank (a float menu of the bar's open hours). With an hour set `FeedTanks` waits for it; when the tank is then fed, `FeedingShow` gives every seated diner `OS_WatchedFeeding` (+3, a day) and lists them in `showSaw` so that `Finished` gives them the fed-tank half star for certain; the first seated child not of the colony gets `OS_ThrewTheFood` (+8, three days) instead, with a mote and a line in the message. Nobody seated: fed without a show. The bar's text names the hour. ErrorOnce id 81223652.
Check: the button appears only with a tank near; the menu lists the open hours. With an hour set the tank is not fed before it, and is fed at the first bar tick after it with a host and trimmings. Seated diners get the memory and their reviews say "having watched the tank fed". A visiting child (Biotech) throws the food in; `Pawn.DevelopmentalStage` is used, see that it compiles without Biotech active. If the hour set is later than the diners usually come, the tank goes unfed most of the day: check the starved warning still behaves.

### Part 6 round 304, fat fish

Built: `fedRun` on the bar (saved) counts days running the tank was fed (in `FeedTanks`; a missed day starts it again). At seven `Fatten` lifts every fish stack in the tanks by the bar that is not legendary and not `fattened` (new saved flag on `CompFishGrade`, part of the stacking test, carried on a split, said in the fish's text) one grade, rolls a look for it, and starts the count again. A message counts them; the bar's text shows "n of 7 days running". ErrorOnce id 81223653.
Check: feed a tank seven days running: on the seventh feeding the message comes, the fish in it are a grade better with new looks, and their text says "Fattened in the tank". A second week does nothing to the same fish but fattens ones put in since. Skipping a day starts the count at 1. Fattened and lean fish of the same grade and look do not stack. Fish lying in the tank are drawn by the bar's own tank drawing, so the look should change at once; if a stack drawn on the ground keeps its old look until the map section redraws, say so.

### Part 6 round 305, clear glass

Built: art only. `tank()` and `show_tank()` in `SushiBarArt.py` no longer paint fish into the water; they lay faint arcs of light on it instead (nine in the fish tank, thirteen and a little brighter in the show tank). `FishTank.png` and `ShowTank.png` were made again from them. No code or defs changed.
Check: both tanks show clear water with gravel, weed and a soft ripple, and no painted fish; an empty tank looks empty; a stocked one shows only the real fish swimming over it. See that the ripple is neither lost nor too loud at the game's zoom.

### Part 6 round 306, the tank at feeding time

Built: `feedRush` on the bar (not saved), set in `FeedTanks` to 300 ticks ahead. In `BarMap.DrawTankFish` each tank works out `rush` from the bars by it (eased over the first and last 60 ticks); the drawn fish are pulled from their rounds to a huddle at the far right corner with a little jostle and all face the food, and four bubbles (`TankBubble.png`, new) rise there. Picture only.
Check: when "Feeding time" floats over the bar, the fish in the tanks by it crowd into one corner for about five seconds of game time, bubbles rise there, and then they drift back to their rounds without a jump. Paused, they hold still in the corner. The corner and the bubble size are guessed: say if the fish leave the glass or the bubbles are too big or small. A tank by no bar is not touched.

### Part 6 round 307, yesterday's fish

Built: in `Serve`, once a single plate is settled on, a critic or a magnate whose plate's fish was three days landed or more when cooked (`CompDish.age >= StaleDays`) is given instead the freshest dish of the same fish in the stock that was cooked under three days (the same kind of dish first). `heldBack` (saved) counts them: a line in the ledger's regulars section and in the bar's text, and a mote over the bar. ErrorOnce id 81223654.
Check: with an old plate and a fresh plate of the same fish in the ring, the critic or a magnate gets the fresh one ("The fresher plate for ..."), the old plate is still there afterwards, and the count goes up in the ledger and on the bar. With no fresher dish of that fish they are served the old one as before. Ordinary diners are not affected. A pointed-at or asked-for dish is swapped too if it is old: say if a request should be left alone.

### Part 6 round 308, catch of the hour

Built: `CompDish.boat` (saved, carried on a split, lost by a stack that takes a plate without it), set in `Dishes.Judge` when the dish's main fish was under an hour towards rotting and not all live. `MadeOf` says "mackerel straight off the boat". At the bar `Serve` notes the diner in `boatFor` and `Finished` adds a quarter star and ", the fish straight off the boat" to the review (not at a banquet).
Check: fish landed and cooked within the hour makes a dish whose text says "straight off the boat"; the diner who gets it gives a quarter star more and the review says so. A dish of tank fish says "live" as before and not this. Fish frozen at once also counts, however old (the hour is read off rot): say if that is wrong. Flights and sets do not carry it.

### Part 6 round 309, rescue the catch

Built: `Alert_ColdChain.OutOfWater(thing)` and `Rescue(thing)` in `ColdChain.cs`, and a "Back in the tank" button from `CompFishGrade.CompGetGizmosExtra` on any live fish lying out of a tank or ice box. `Rescue` finds the nearest empty cell of a colony tank or show tank whose storage takes the fish (an ice box only if no tank has room), picks the nearest free colonist who hauls and can reach both, and gives them `HaulAIUtility.HaulToCellStorageJob` as an order. It says so, or says there is no room or nobody. ErrorOnce id 81223655.
Check: select a live fish lying on the floor: the button is there (not on a fish in a tank, nor on one that is no longer live). Click it: the nearest hauler drops what they are doing and carries it to the nearest tank cell that is empty. With every tank full it goes to an ice box; with those full too, the message says so. The button is on every live fish out of the water, not only those the alert points at: say if that is too much. Only empty cells are used, never a part-full stack.

### Round 310 (leviathan round), the counted circle told

- Built: once the kin's circle has been counted (`CompOldIron.countedBy`), the host's daily story of the old iron at the bar (in `Finished`) has it in it, and the diner who hears it, if of another faction, has that faction remembered on the map (`AmbergrisOffers.toldFactions`, saved; `Tell`). A trader on foot of a told faction makes the ambergris offer from eight days after the last one instead of fifteen (`ToldSooner`) and pays a tenth more (`offerTold`, `ToldOver`: 2.75 times the price); the letter says why. Trade ships are as before.
- Check: with a counted iron near the bar and a host, the first diner of the day hears the story with "and of its kin that circle offshore" in the review; if they are of another faction a message names it, once per faction. A caravan trader of that faction then offers for ambergris lying in the colony when the last offer is eight or more days old, at the higher price, and the letter says so; a trader of another faction still waits fifteen days and pays two and a half times. Only the one diner who is told the story each day counts.

### Part 6 round 311, tank capacity

Built: new file `TankCount.cs`: `TankCount.Of(tank, ...)` and `TankCount.By(bar, ...)` count places taken (a place is one stack; `maxItemsInCell` to a cell), places in all and fish; `CompTankCount` (added to `OS_FishTank` and `OS_ShowTank` in `Cooking.xml` by `compClass`) puts "Holds n fish in a of b places" on the tank, with "(full)" or "(empty)". The bar's menu has a line under the hours for all tanks in reach, amber and worded as a warning when empty or full. ErrorOnce ids 81223656, 81223657.
Check: a tank's text gives the count and it moves as fish go in and out; three stacks to a cell is what the game allows (if `maxItemsInCell` is not honoured by the game version, the places are wrong). The menu line shows only with a tank in reach, turns amber with EMPTY when no fish are in any of them and FULL when every place is taken. The comp is declared with a bare `<li><compClass>`: see that the defs load without an error about CompProperties.

### Part 6 round 312, sawdust

Built: in `IceCutting.cs`, `WoodIn(room)` (by `Room.ContainedThings(ThingDefOf.WoodLog)`), `Packed(block)`, `PackedFactor` 0.1, `PackWood` 20. `KeepIceHouse` looks each room up once and takes nine tenths of the warmth's melting off a packed block instead of four fifths; `IceHouseLine` says packed or how much more wood is wanted, and gives the days left at the right pace. The wood is not used. ErrorOnce id 81223658.
Check: blocks in an ice house with under 20 wood in the room say a fifth of the pace and how much wood is missing; with 20 or more they say packed, a tenth, and about twice the days. Take the wood out and it goes back. `Room.ContainedThings(ThingDef)` is from memory: see that it compiles. Only vanilla wood logs count.

### Part 6 round 313, ice for the drinks

Built: `SakeOverIce()` on the bar: with the outdoor temperature over 25 and either a started block (`iceCups` left) or a block of cut ice in reach (one is taken and gives twenty cups), sake that is not warmed at a fire is poured over ice: a quarter star and ", with sake over ice on a hot day" in the review. `icedSakes` and `iceCups` are saved; the ledger's house section counts the cups. Paired flight cups are not iced. ErrorOnce id 81223659.
Check: on a day over 25C with a block of cut ice in the ring, a diner who drinks sake gets it over ice, the review says so with a quarter star more, one block disappears at the first cup and no more for the next nineteen. Under 25C, or with a fire warming the sake, or with no ice, it is plain sake. The ledger line shows the count and the cups left. A started block's cups are kept through a cool spell and do not melt: say if they should.

### Part 6 round 314, sides switchboard

Built: `sidesOff` (a bit for each of six extras, saved), `sideUsed` and `sideSeason` (counts for the season, saved, started again every fifteen days), `Side(i)`, `SideUse(i)`, `SideUsed(i)`, `SideNames`. Each of the six sites asks `Side` before taking stock and counts with `SideUse`: shaved ice, ambergris, the drink for the fish they did not get, iced tea, the two-year soy, sake over ice (the last two are more than the idea listed). The menu has a heading and six ticks under "Cook a pointed-at fish to order", each with its count. ErrorOnce id 81223660.
Check: the six ticks show on the menu with counts that rise as each is handed out and go back to 0 when the season turns. Untick one: that stock is no longer taken and the review does not mention it (for the pointed-at fish, the half star comes off instead of a drink). The menu is seven lines longer: see that nothing falls off the bottom of the window. The idea asked for one row; these are six lines, because the names are long.

### Part 6 round 315, hot day, cold plates

Built: `HotDay` (over 30C outdoors), `HotPlate(def)` (stew and grilled styles), `HotNotice` in `BarTick` (once a day, a message and a mote), `hotFor`. In `Serve`, where a diner chooses for themselves, a taste for stew or grilled becomes raw on a hot day and hot plates are left out while a cold one is in the stock; a diner handed a hot plate anyway (and who did not ask for it) takes half a star off in `Finished`. The bar's text has a line while it is hot. ErrorOnce id 81223661.
Check: on a day over 30C the message comes once when the bar is open; diners take sashimi, chirashi, fried or grand plates while there are any and leave stews and grilled fish in the ring; with only hot plates in the ring they eat one and the review says "a hot plate on a day too hot for one" with half a star off. A dish asked for by name is not marked down. The idea said "the menu board says so that morning": it is a message and the bar's own text, not a line on a board. Fried dishes count as fine in the heat: say if they should not.

### Part 6 round 316, dive order from the list

Built: on the catch board, `ShortSwimming()` (the wild `FishPawn`s on the map whose fish is on the "to dive for" list, in sight and not yet marked) and `MarkShort()`, behind a new button "Send for what is short" beside the dive slip. It gives each a hunt designation and says how many and which kinds. Greyed, with the reason, when the list is empty or none is swimming. ErrorOnce id 81223662.
Check: with the fish of the day missing from the store and a shoal of it swimming, the button is live and says how many; pressed, each of those fish gets the hunt mark and hunters go for them. Fish of other kinds are left. With none swimming the button is grey. The gizmo counts the swimming fish every frame the board is selected: say if a big map stutters with the board selected.

### Part 6 round 317, yesterday's sales on the board

Built: the bar counts plates sold by fish, today's (`fishNow`, `fishNowN`) and yesterday's (`fishWas`, `fishWasN`), turned over by `FishDayTurn` on `fishDay`; all saved. `SoldFish(fish)` is called in `Finished`; `FishSalesLine()` gives "sold yesterday, by fish: 4 tuna (12 in store), 2 cod (none in store)", most sold first, eight kinds at most, the store read from the map's resource counter. The catch board adds that line under each bar that sold anything. ErrorOnce ids 81223663, 81223664.
Check: sell some plates, wait a day, and read the catch board: under the bar is the line with yesterday's fish and counts, each with what is in store now. A day with no sales leaves no line; a day skipped (bar shut two days) clears it. "In store" is the game's resource count, which only counts fish in stockpiles and storage: fish in a tank should count, see that they do. Flights and sets count once, by their first fish. A list entry whose fish def has gone (a mod removed) is skipped.

### Part 6 round 318, sell-through

Built: new file `SellThrough.cs`: `DayLog` (counts by def and day, three days kept, saved with `Scribe_Deep`), `SellThrough.Made(dish)` (called at the top of `Dishes.Judge`, into `BarWorld.madeLog`) and `SellThrough.Line(bar, dish)`. The bar has `soldLog`, filled in `Sold`. Each dish's row on the menu ends "made 9, sold 4", with "(over)" when three or more over and less than half sold; the heading and tooltip explain it. The menu's scroll height is raised by 250 for the lines the last rounds added. ErrorOnce ids 81223665, 81223666.
Check: make and sell some plates: the menu rows show the counts, and they drop off after three days. A dish made in plenty and hardly sold says "(over)". Made is the whole colony's (every map, every bar, and plates eaten at home too); sold is this bar's own: say if made should be per map. Long rows may run into the par buttons at the right: see that the text is not cut badly. Old saves load with empty logs.

### Part 6 round 319, orders message by dish

Built: `orderLines` and `orderLinesDay` on the bar (saved), filled in `StandingOrders` with a line for each dish ordered ("3 sashimi at the sushi counter", or "2 more ... (5 on its bill now)" where a bill was raised). `OrderList(n)` joins them; the morning's message ends with the first three and "and n more", and the tip on the menu's "Standing orders" line carries the whole list and when it was written. ErrorOnce: none new.
Check: at five in the morning with standing orders on, the message names dishes and tables; the menu's Standing orders line, hovered, shows the full list under its explanation, "this morning" or "n days ago". A message cannot carry a tooltip in the game, so the full list is on the menu and not on the message itself, as the idea asked: say if a letter would be better. A morning with nothing to order clears the list.

### Round 320 (leviathan round), the slick drifts

- Built: `slickAt`, `slickDir`, `stainAt`, `stainDay` on `LeviathanSea` (saved); `SlickPos`, `StainOn`. `PourScent` gives the slick a heading; `Drift` (every 250 ticks from `MapComponentTick`) moves it 0.03 of a cell along it while the next cell is sea, turns it back at the map's edge, and where it would leave the sea stops it and stains that shore cell with a message. `Stain` gives colonists within 2.9 cells `OS_StainedSand` (+3, a day; new in `Cooking.xml`) for that day and the next. `SlickAt`, `SlickLine` and `DrawSlick` use where the slick is now; the stain is drawn as a small still patch. The whale still shuns `scentAt`, where the bottle went in. ErrorOnce id 81223667.
- Check: pour perfume during a pass: over the day the sheen moves a few cells in one direction (about seven from morning to midnight), the catch board's coordinates follow, and fish landed near where it is now are the finer ones. When it reaches land it stops, a message points at the shore, a pale patch lies there until the end of the next day, and a colonist walking by gets "walked on ambergris sand". The heading is random, not the game's wind (which has no direction). A save with a slick already poured keeps it where it was until it starts to drift.

### Part 6 round 321, graduation

Built: `soloFor`, `soloPlates`, `journeyman` on the bar (saved), `SoloPlate()` called in `Finished` where the server learns: it counts plates served while `covering`. At 200 the one covering becomes the bar's `journeyman`, a letter says so, and `twoHosts` is switched on at a bar of five seats. `JourneymanOn` lifts the 300 tick slowness of SECOND PAIR OF HANDS and, while `SecondWanted` is true, adds a quarter star ("with two hosts behind the bar"). The bar's text shows the count, then the standing. ErrorOnce id 81223668.
Check: an apprentice covering for the host has "n of 200 plates alone" on the bar; at 200 the letter comes once. After it, when the host rushes an order the stand-in serves without the wait, and at a long bar with Second host on the reviews carry the quarter star. A new apprentice starts from nothing and the bonus stops until they make it too. The idea said "six seats or more": the longest bar has five, so it is five. GRADUATION and TWO HOSTS already existed; this round is the 200 plates and what they earn, not a second copy of either. The quarter star is given while both are called to the bar, not strictly while both stand at their posts.

### Part 6 round 322, who served you

Built: `standIn`, `standServed`, `standTimes` on the bar (saved) and `StandTidy`: a second memory of regulars, the stand-in's own. `Knows` and `Served` use it while `covering` (they used to answer no and do nothing then), with its own "knows ... by now too" message at three servings. `Finished` adds ", served by NAME, the apprentice, standing in" to the review of a plate served while covering (without "the apprentice" once they are a host in their own right). The host's lists are not touched while they are away.
Check: with the apprentice covering, reviews name them. A regular served three times by the stand-in gets the message and from then the halved wait and the better tip from them; back with the host, the host's own knowing is as it was, and the other way round. Change the apprentice and the stand-in's memory starts again. The known-regulars count in the bar's text is still the host's only.

### Part 6 round 323, the counter show

Built: `CounterShow` on the bar (cached sixty ticks): the `rusher` is on the map, doing a bill, within 6.9 cells of the bar, and left to rush under 7,500 ticks ago. In `JobDriver_DineAtBar` a waiting diner's `waited` does not rise while it is true; they gain a little joy (if they have the need), a "Watching it made" mote goes up once (`sawShow`, not saved), and `Finished` adds ", having watched it made at the counter". ErrorOnce id 81223669.
Check: rush an order at a counter within six cells of the bar: seated, unserved diners show "Watching it made" and their patience does not run down until the host leaves the counter; the review says so. At a counter further away nothing changes. While the wait stands still, the things in the driver that go by `waited % 60` can fire every tick: they are all guarded by once-only flags as far as I could see, but watch for a note or message repeating fast during a show.

### Part 6 round 324, rush fatigue

Built: `rushDay`, `rushCount`, `rushTotal`, `wornDay`, `wornWho` on the bar (saved); `CountRush` from `RushOrder`; `WornNow`. The fourth rush in a day sets the host worn for the next day, with a message. Next day, while that pawn is the host, the diner's wait holds service back until 300 ticks, and the first review ends the weariness and says so. The ledger's house section and the bar's text show it. ErrorOnce id 81223670.
Check: rush four orders in one day: the message comes at the fourth. Next day the first diner is served no sooner than 300 ticks in and the review says "slowly, from a host worn out by yesterday's rushing"; the second diner is served as usual. With the apprentice behind the bar that morning nothing is slow, and the weariness lapses at midnight. The ledger shows today's count and the total. The rush is counted for whoever is the host at the moment of leaving (the true host; a stand-in does not rush).

### Part 6 round 325, reading the menu

Built: `BarProgress.MenuStand(bar)`; on the bar `menuGoing`, `menuRead` (not saved) and `ReadMenu`, called for each queuer in `QueueTidy`. One in four looks sends a queuer who has not read to a cell by the stand (a Goto); once the walk is over and they are within 2.9 cells of it, a mote names what they picked from the stock and they are moved up the queue behind earlier readers. ErrorOnce id 81223671.
Check: with a menu stand by the bar and a queue, queuers walk to the stand one after another, "Reads the menu: the ..." floats over each, and readers are seated before those who have not read. Without a stand nothing changes. The idea said "stand reading it for a moment" and "served a little sooner": they do not stand for a set time (the walk is the reading), and it is their seat that comes sooner, not the plate. The tidy may walk a reader back to the bench at its next look. Queuers holding a numbered ticket beyond the second place are not sent.

### Part 6 round 326, chalked specials

Built: `CompMenuStand` (in `TankCount.cs`, added to `OS_MenuStand` in `Cooking.xml` by `compClass`): selected, the stand gives the fish of the day and each nearby bar's dish of the house, with whether a plate is ready. On the bar, `Special(list)` and `specialFor`: in `Serve`, a diner choosing for themselves at a bar with a stand takes the special two times in three when there is one among what they would choose from; `Finished` adds ", the special chalked on the menu stand". ErrorOnce ids 81223672, 81223673.
Check: select the stand: the chalked lines are there and change with the fish of the day and the house dish. With a plate of the fish of the day in the stock, most ordinary diners take it and the review says so. Paupers (cheapest) and the wealthy (dearest) choose as before; only the ones who chose at random are led by the stand. On a hot day a special that is a stew is passed over like any hot plate. The comp is declared with a bare `<li><compClass>`, as the tank's is.

### Part 6 round 327, told the wait

Built: `ToldWait(joiner, now)` where somebody joins the queue, `toldStayed`, `toldLeft` (saved). The wait is taken as `QueueWait` plus 250 ticks for each one ahead in the line; over 1250 and with a host there, the joiner is told. Regulars and those with an even id stay, with their joining time put 1250 ticks ahead so they queue that much longer; the rest are taken off the queue at once with a mote and no loss of reputation. The bar's text counts both. ErrorOnce id 81223674.
Check: fill the bar and the queue: the fourth to join is told ("Told 36 minutes: will wait" or "... another day"). One who goes leaves no "Gave up queueing" and the reputation does not drop; one who stays waits longer than the others before giving up. With no host nobody is told. With the queue's limit of four it is only ever the fourth who is told: say if the third should be too. The same people are always the patient ones (it goes by their id), which a player may notice.

### Part 6 round 328, take a number

Built: `LookRound(p)` for each ticket holder in `QueueTidy` (those past second in line, with tickets ticked and a bench), `ticketLooked`, `sightNames`. One look in five, or whenever they are more than twelve cells from the bar, they are sent (a Goto) to stand by a fish tank, show tank, scroll of names, guest book or trophy board within twelve cells of the bar, with a mote naming it; strayed and with no sight to go to, they are walked back to the bar. In `Finished`, one who looked round gets a quarter star and a phrase. ErrorOnce id 81223675.
Check: with numbered tickets on, a bench, and a queue of three or more, the third and fourth walk between the sights near the bar ("Number in hand: goes to look at the ...") and do not leave the twelve cells; their number is still called when they come up to second. Their review, once they have eaten, says "having looked round the place with a number in hand". NUMBERED TICKETS already let them wander; this round gives the wandering a radius, things to look at and a small reward. They only stand by the sight: they do not use it (no reading the book as a job).

### Part 6 round 329, reopening night

Built: `reopenDay`, `reopenTold`, `oldPlace` on the bar (saved), set in `MoveHouseFrom` (the same day, or the next if the move was after closing); `ReopenNow` (that day from 17h); `ReopenNotice` in `BarTick` (one message); the seating chance is half as much again while it lasts; in `Finished` a regular gets a quarter star and one of six lines about the old place, the same line for the same regular. The bar's text says when it is. ErrorOnce id 81223676.
Check: move the house in the morning: the bar's text says "Reopening night is this evening"; at 17h the message comes, seats fill faster, and regulars' reviews end with "come to see the new room, and ...". Next day all is as usual. Moved after closing, it is the following evening. The move copies every field of the old bar onto the new one first, so the three new fields are set after the copy: see that the day is not overwritten by the old bar's.

### Round 330 (leviathan round), the horn handed on

Built:
- `Leviathan.cs`: `callers` (saved list of colonists who know the call), `Voices`, `Teach(blower)` called from
  `Answer()`. A colonist the whale has answered back, on answering the song again, teaches one awake colonist
  out of doors within six cells: a child first, else the newest arrival. In `CallBack()` the blower joins
  `callers` and every other caller on the map gets `OS_WhaleAnsweredBack` too. In `Arrive`, two voices or more
  make the calm whale call after 300 ticks, not 500.
- `Cooking.xml`: `OS_LearnedCall` (+5 for 5 days).

Check:
- Answer a song, let the answered whale pass and call back; then answer the next song with a child standing
  near: the child learns the call (mote, message, thought).
- With two who know the call on the map, the next calm whale calls back sooner and both get the thought.
- Save and load keeps the list; a dead caller drops off it without error.
- `Pawn.DevelopmentalStage` and `RecordDefOf.TimeAsColonistOrColonyAnimal` compile on your version.

### Part 6 round 331, branch, not move

Built:
- `SushiBar.cs`: `branchOf` (saved reference), `BranchWord`, `Branches()`, `BranchFrom`, the "Open as a branch"
  button beside "Move the house here". A bar that has served nobody may open as a branch of one that has:
  the first bar's name plus "harbour" (water within five cells) or a compass word, half its reputation,
  its own book from then on. Inspect lines on both bars. `MoveHouseFrom` carries the branches to the new counter.

Check:
- Build a second bar: both "Move the house here" and "Open as a branch" show; branching names it
  "<first> east" (or harbour by water) at half the reputation, and the first bar is untouched.
- The branch's pane says "A branch of ..."; the first bar's says "Branch: ...". Save and load keeps it.
- Take down the first bar: the branch carries on with no error and no branch line.
- A branch is not offered as the parent of another branch.

### Part 6 round 332, pick the second post

Built:
- `SushiBar.cs`: `postPick`, `postPicked` (saved), `PostOk`, used first in `SecondPost`; a "Second post" button
  (menu: "Pick a cell" by targeter, "Back to the usual place"); the post in use edged pale blue in
  `DrawExtraSelectionOverlays` when two hosts is on.

Check:
- On a five seat bar with an apprentice: "Second post" shows; picking a cell moves the second host there and
  the blue edge follows. Cells that are seats, the host's post, unstandable or over four cells off are refused.
- `TargetingParameters.validator` taking a `TargetInfo`, and the two argument `BeginTargeting`, compile.
- Build on the picked cell: the usual post is used again. Save and load keeps the pick.

### Part 6 round 333, rivalry behind the bar

Built:
- `SushiBar.cs`: `tallyDay`, `tallyHost`, `tallySecond`, `tallyA`, `tallyB` (saved), `TallyCount` in `Finished`
  while both hosts serve, `TallySettle` in `BarTick` the day after: six plates or more and a lead of two gives
  the one ahead +3 and the one behind -3 for a day; friends (20 or better each way) both get +2 instead.
  Running tally on the inspect pane.
- `Cooking.xml`: `OS_AheadBehindBar`, `OS_BehindBehindBar`, `OS_TallyBetweenFriends`.

Check:
- Two hosts serving a busy day: the pane shows "Today's tally"; next morning a message and the two thoughts.
- Two hosts who are friends: both get the friendly thought and nobody the penalty.
- Note: with plates alternating, the tally only drifts apart when one of them is away from their post for part
  of the day, so most days end level and nothing is said. That is intended, but say if it is too rare.

### Part 6 round 334, kitchen garden tally

Built:
- `SushiBar.cs`: `garnishAll`, `garnishPicked` (saved lists of four, by season), `GarnishCount` where the side
  is set out in `Finished`, `GarnishLine()` in the ledger's house lines: per season, picked that morning out
  of all set out, and the share over the whole.

Check:
- Serve plates with sides, some harvested that day: the ledger line reads e.g. "summer 3 of 7 (43% of all 7
  set out)". Old saves load with the lists empty and no error.
- Note: every side set out is counted, wasabi and soy included, so the share reads low for a bar serving
  mostly raw fish. Say if only plant garnishes should count.

### Part 6 round 335, wilted

Built:
- `Picked.cs`: `WiltTicks` (three days), `Picked.Wilted`, `Picked.Hold`; the inspect string says "Gone limp".
- `SushiBar.cs`: a wilted side earns a quarter star, not a half, with "gone limp" in the review.
- `BarProgress.cs`: the ice box's storage now takes every def with `CompPicked`; `KeepIce` holds the clock of
  anything in a box that is past its first day (also when the box is frozen).

Check:
- A garnish left on a shelf four days reads "Gone limp" and is reviewed as such; one kept in an ice box from
  day two does not wilt however long it stays.
- The ice box's storage tab lists the garnish crops and garnishes. Existing ice boxes keep their old storage
  settings, so the new things may need ticking on by hand in boxes already built.
- "Picked today" still runs out after one day inside an ice box.

### Part 6 round 336, named herbs

Built:
- `SushiBar.cs`: `HerbName(style)`; the herb shelf's sprig in `Finished` is named by the dish's style (shiso
  with raw and grand dishes, mitsuba with stew and hotpot, sansho leaf with grilled and fried), and a diner
  whose taste matches the plate gives half a star for it, not a quarter ("the right herb for it").

Check:
- With a watered herb shelf: reviews read "with a sprig of shiso from the shelf" and so on by dish.
- A diner with a taste for stew, served stew, gets the doubled quarter star and the extra words.

### Part 6 round 337, winter herbs

Built:
- `BarProgress.cs`: `HerbShelfWarm(bar)` (any herb shelf by the bar where the air is at or above freezing).
- `SushiBar.cs`: `HerbsFresh` also needs a warm shelf; `HerbsWatered`; the inspect pane says the shelf is
  frozen, or drooped, or (when it freezes outside) that the herbs are kept warm indoors.

Check:
- In winter with the shelf in an unheated room: no sprig in reviews, and the pane says it is frozen.
- Heat the room: sprigs again at once, and the pane says the herbs are kept warm indoors.

### Part 6 round 338, the crock

Built:
- `PicklingCrock.cs` (new): `Building_PicklingCrock`, a one cell store for fish. After five days up to twelve
  dead fish in it become `OS_Dish_Pickled` (normal quality), set down beside it; fish does not rot in it.
- `Cooking.xml`: `OS_PicklingCrock` (40 granite blocks, 10 wood; Furniture; needs OS_FineDining).
- `BarProgress.cs`: the crock's storage is filled with every fish at startup, as the ice box's is.
- `SushiBarArt.py`, `Textures/OpenSeas/Cooking/PicklingCrock.png`: the crock.

Check:
- The crock builds, takes fish, and its pane counts down; after five days pickled fish appears beside it.
- More than twelve fish in it: twelve are pickled and the rest start a new five days.
- The pickled fish carries its fish as an ingredient and is served at the bar as the cooked kind is.
- One fish makes one dish here (the stove recipe goes by nutrition): say if that is too generous.
- The art was drawn blind.

### Part 6 round 339, pickles on the side

Built:
- `SushiBar.cs`: where the dish of pickles goes out in `Finished`, a pauper gives the full half star for it,
  is not billed for it, and the review says "the pickles were garnish enough"; `pauperPickles` (saved) and a
  ledger line. The rest of the idea (the pickles themselves) was already PICKLES.

Check:
- A pauper served a plate with no proper side in reach but pickles: half a star, the words, nothing on the
  bill for the pickles, and the ledger line counts it. Anyone else is as before.

### Round 340 (leviathan round), the trader's own tale

Built:
- `AmbergrisTrade.cs`: `TraderTale()` (every 2500 ticks beside `Check`), `nextTale`, `taleAsked`. A trader on
  foot of a told faction, asked once a visit, brings word one time in three (not within ten days of the last):
  a "Word of the kin" letter saying where they were seen.
- `Leviathan.cs`: `kinWord` (saved), `WhaleAbout`; while the word stands the storm roll for the whale is at 9
  days mean, not 18; spent in `Arrive`.

Check:
- Tell a visitor's faction of the circle at the bar, then have a trader caravan of that faction arrive: about
  one visit in three brings the letter. No second letter while the word stands or within ten days.
- With the word standing the whale comes noticeably sooner in storms; after it arrives the roll is as before.
- `LookTargets.Invalid` on a letter shows no jump button and does not error.

### Part 6 round 341, tasting plate tally

Built:
- `SushiBar.cs`: `tastingSold` (counted in the driver when a tasting plate is sold), `tastingStayed` (counted in
  `Finished` when such a diner pays), both saved; one ledger line with the share and the silver.

Check:
- Keep diners waiting with tasting plates on: the ledger line appears and its numbers follow what happened.
- The silver shown is six a plate for those who stayed, which is how the plate is billed (with the meal);
  one who walked out after a tasting plate paid nothing for it. Say if they should pay on the spot instead.

### Part 6 round 342, on the house

Built:
- `SushiBar.cs`: `tastingFree` toggle ("Tasting plates on the house", shown while condiments are set),
  `tastingGiven`; in `Finished` a regular or the critic who had a tasting plate is not charged the six silver,
  gives a quarter star more and says so; the ledger's tasting line takes the given plates off the silver.

Check:
- Toggle on, keep a regular waiting until they get a tasting plate: the review says "on the house", no six
  silver on the bill, and the ledger line counts it. A stranger still pays.
- The stars are added where the bill is made up: check the quarter star still reaches the review.

### Part 6 round 343, two-year set

Built:
- `Cooking.xml`: `OS_CondimentSetVintage` (30 silver) and `OS_MakeCondimentSetsVintage` at the sushi counter
  (four wasabi roots and one two-year soy make six).
- `SushiBar.cs`: `TwoYearSetName`; in `Finished` a wealthy diner or magnate with a raw dish is given a two-year
  set before any other (a star and a half, 60 silver on the bill); the bottle is not poured on top of it.

Check:
- The recipe shows at the sushi counter and makes six sets from a bottle of two-year soy.
- A wealthy diner with a raw dish gets the set and the words; an ordinary diner gets the aged or plain set.
- A critic who is not wealthy still gets the pour from the bottle; a magnate with a set does not get both.

### Part 6 round 344, cask label

Built:
- `HouseLabel.cs`: `CompHouseLabel.cask` (saved; in the label, stacking, split, carry and inspect string).
- `SoyCask.cs`: `caskName` (saved), `Stamp`, the "Name the cask" button, `Dialog_NameCask`; soy that turns in
  a named cask is labelled "(name, year)"; two-year soy keeps its aged soy's label.
- `SushiBar.cs`: the pour of two-year soy quotes the cask label in the review.

Check:
- Name a cask; the next aged soy from it reads e.g. "aged soy (Old Cedar, 5503)" and does not stack with
  unlabelled aged soy. Its two-year soy keeps the same label.
- A critic poured that two-year soy: the review ends "from the cask Old Cedar, 5503".
- Old saves: bottles with no cask label stack as they did.

### Part 6 round 345, cellar book from the bar

Built:
- `SushiBar.cs`: `UseNote(thing)` called at all 37 places the bar splits one off a stack to use it; `usedToday`,
  `usedWas`, `usedDay`, `UsedYesterday` (not saved); a "Cellar book" button at the top of the ledger.
- `CellarBook.cs`: `Keeps(defName)`; `Lines` ends with "Used yesterday:" and a line per bar and kept thing
  with how long the map's store lasts at that pace.

Check:
- The ledger's "Cellar book" button opens the window. After a full day of service the window lists what the
  bar used yesterday (sets, sake, tea, stock, pickled fish and so on) with days of store left.
- The button is a full width listing button under the ledger's title: say if it should be smaller.
- The notes are lost on loading, so the section is empty until a day has passed.

### Part 6 round 346, low stock marks

Built:
- `CellarBook.cs`: `Mark`, `SetMark`, `ShortLine`; a row of "- 5" / "+ 5" buttons for each kept thing at the
  foot of the window; an "In store" line below its mark is drawn red with the mark beside it.
- `BarProgress.cs`: `BarWorld.cellarMarks` (saved dictionary).
- `CatchBoard.cs`: "The cellar is short of ..." line.

Check:
- Open the cellar book, set a mark above what is in store: the line turns red at once and the catch board
  gains the line; bring the mark down or the stock up and both clear.
- Marks survive save and load. The rows sit inside the scroll view: check they are not cut off.

### Part 6 round 347, the crate

Built:
- `SushiBar.cs`: `cratePacked`, `exportCrate` (saved), `PackCrate`, `CrateOk`, `CrateLost`, `CrateBack`. "Send
  the order" packs the goods into an `OS_ExportCrate` at the host's cell (host must be there), then calls the
  courier; the courier (or the runner) takes the crate. A crate destroyed or off the map loses the order and a
  point of reputation; a lapsed order opens the crate and puts the goods back.
- `Cooking.xml`: `OS_ExportCrate`. `SushiBarArt.py`, `Textures/OpenSeas/Cooking/ExportCrate.png`.

Check:
- With an order ready and the host at the bar, "Send the order" leaves a crate and calls the courier; when
  they reach the ring the crate goes and the silver is paid.
- Burn the crate before they arrive: the order is lost with a message. Haul it to a stockpile: it is still
  collected (the courier need only reach the bar).
- Let a packed order lapse: the goods come back where the crate stood.
- The art was drawn blind.

### Part 6 round 348, courier's word

Built:
- `SushiBar.cs`: `lastCourier`, `courierWord` (saved), `CourierSays`. A courier who collects at 20h or later (or
  before 5h) carries a bad word; if they then eat at the bar and give four stars or more it becomes a good
  one. The faction's next export order is a fifth smaller or bigger, once, and its letter says why.

Check:
- Send for the courier late so they collect after 20h: the message appears and that faction's next order is
  smaller with the line in its letter.
- A courier who sits down afterwards and gives four stars: the review says so and the next order is bigger.
- Orders are still clamped to five at least and one stack at most.

### Part 6 round 349, asked for by name

Built:
- `SushiBar.cs`: `exportHouse`, `houseSent` (saved), `ExportFits`, `ExportHouseNote`, `ExportWhat`. Shipping
  labelled bottles notes the house against the buyer; their next order for soy, aged soy or sake asks for that
  house's bottles only (if a bar of that name stands) at a fifth more. Readiness, packing and shipping count
  only fitting bottles; the letter, pane, board and button name the house.

Check:
- Name a bar, bottle soy under its name, fill an export order with it. That faction's next bottle order
  reads e.g. "10 Salt Heron soy sauce (bottles under that name only...)" and pays more.
- Unlabelled bottles in the ring do not count toward it; labelled ones do.
- Rename the bar afterwards: old-name bottles still fill an order asking for the old name only while a bar of
  that name stands; otherwise the order is a plain one.

### Round 350 (leviathan round), gathered off the sand

Built:
- `Leviathan.cs`: `Scrape()` (every 250 ticks beside `Stain`), `scrapeTicks`, `scraper`, `scrapedDay` (saved).
  On the day the slick comes ashore a colonist standing still within a cell and a half of the stain for 2500
  ticks scrapes one lump of `OS_Ambergris` out of it; the stain is removed and the slick does not land again.
  The landing message says how.

Check:
- Pour perfume, let the slick drift ashore, draft a colonist onto the stain: the percentage mote counts up
  and after about an hour a lump appears, the stain is no longer drawn, and nobody gets the stained sand
  thought afterwards.
- Walk them off half way: the count starts again. The next day the stain cannot be scraped.
- There is no work order for this: it is done by standing there. Say if a proper job is wanted.

### Part 6 round 351, startup check

Built:
- `StartupCheck.cs` (new): one `[Open Seas] cooking, startup check:` log line at startup with the counts of
  fish, dishes, dish recipes and kinds of sushi bar; a warning naming whichever is zero.

Check:
- Start the game and read the log: the line is there and its counts look right (two kinds of bar).
- It runs in a static constructor on startup; if `FishTiers.AllFish` is not ready that early the fish count
  would read nought and warn wrongly. Say if it does and it will be moved to the first map load.

### Part 6 round 352, sake first

Built:
- `SushiBar.cs`: in `Finished`, with the night owl's tip on the late shift: a bottle of sake from reach (twice
  its price on the bill, half a star, said in the review), else tea if there is a pot (said, not charged);
  `owlBottles`, `owlAfterMidnight`, `owlTeas` (saved) and a ledger line.

Check:
- Late shift with sake in reach and a night owl served: the review has the bottle, the bill is larger by
  twice a bottle's price (before the tip), and the ledger counts it, with "after midnight" before 6h.
- With no sake but a tea pot: the review says they took tea.
- The bottle is asked for when the plate is finished and reviewed, not on sitting down: the words say
  "before any plate" but nothing is drawn earlier.

### Part 6 round 353, lantern lit

Built:
- `SushiBar.cs`: `BarMap.DrawLateLanterns` (a breathing amber glow over each bar lantern in reach of a bar whose
  late shift is on); `WakeOwls` keeps only half the night owls up when the bar has no lantern; a pane line
  saying so.

Check:
- On the late shift a lantern by the bar glows; when the shift ends the glow goes.
- Without a lantern the pane warns, and fewer night owls stay up.
- The glow uses the festival glow picture with the glow shader: check its size and brightness look right,
  and that it does not sit over the wrong layer.

### Part 6 round 354, family tree

Built:
- `SushiBar.cs`: `AllBars`, `TaughtBy`, `TreeUnder`, `FamilyTree()`; the ledger's house lines show "The line of
  the house:" with every bar of the line indented by generation, its reputation and host, this bar marked.
- `BarProgress.cs`: `BarWorld.threeHouses` (saved). `FameScroll.cs`: "The houses of three generations".

Check:
- Graduate an apprentice to a bar of their own: both bars' ledgers show the two-line tree.
- A third generation writes the line on the fame scroll once, with a message.
- The tree is worked out each time the ledger draws: with many bars watch for a stutter.
- A teacher's bar that was renamed is still found through its host; one that was taken down drops out and
  the pupil's bar becomes the top of what is left.

### Part 6 round 355, teacher's knife

Built:
- `TeachersKnife.cs` (new): `CompTeachersKnife` (teacher, name; label, inspect string, `PrePreTraded`, `Give`).
- `SushiBar.cs`: the knife is given in `OpenForGraduate`; a quarter star in `Finished` while one is in reach.
- `Cooking.xml`: `OS_TeachersKnife` (400 silver), `OS_KnifeSold` (-8 for ten days).
- `SushiBarArt.py`, `Textures/OpenSeas/Cooking/TeachersKnife.png`.

Check:
- Graduate an apprentice and build their bar: a knife labelled "NAME's teacher's knife" lies at it, with a
  message; plates there read "cut with the knife NAME handed on".
- Sell it to a trader: the teacher gets the bad thought and a message.
- `ThingComp.PrePreTraded(TradeAction, Pawn, ITrader)` must exist with that signature on your version: if it
  does not compile, say so and the sale will be detected another way.
- The art was drawn blind.

### Part 6 round 356, the master walks in

Built:
- `SushiBar.cs`: `MasterVisit` now sets the plate aside and calls `MasterSend` (an ordered job to a free seat, or
  a cell by the host's post); `MasterSat`, `MasterLate` (judged anyway after three hours), `MasterJudge` (the
  old judging and letter); `masterSitting`, `masterDish`, `masterQ`, `masterSince` (saved);
  `JobDriver_MasterSits` (walk, sit 420 ticks facing the bar with joy, stand).
- `Cooking.xml`: JobDef `OS_MasterSits`.

Check:
- When the master's visit falls due the teacher walks to the pupil's bar, sits about ten game minutes, gets
  food and recreation, and the letter comes when they stand.
- Draft the teacher at that moment, or wall the bar off: the letter comes at once (or within three hours).
- The seat is not reserved against diners: a diner may be seated on the same stool while the master walks
  over; they would then share the cell. Say if that shows.

### Part 6 round 357, pupil returns the visit

Built:
- `SushiBar.cs`: `returnDue`, `returnUntil` (saved); set in `MasterJudge` after a good visit; `ReturnVisit` in
  `BarTick`: a letter fifteen days later, then five days in which a dish the pupil cooked, found in the
  teacher's bar's ring, is taken and judged by its quality. A pane line while the asking stands.
- `Cooking.xml`: `OS_PupilReturned` (+6 for twenty days).

Check:
- After a master's visit of four stars or more, fifteen days on the letter comes; a masterwork by the pupil
  placed in the teacher's ring gives both the thought and the second letter.
- A dish cooked by anyone else there is not taken. Lesser plates give the smaller outcomes.
- The cook is matched by short name (`CompDish.madeBy`), so two colonists of the same name would both count.

### Part 6 round 358, the patron sits

Built:
- `SushiBar.cs`: `patronPawn` (saved); in `Seat`, at a patron's banquet the first guest seated is sent to the
  patron's stool (the bar seat is still held for them) and marked; in `Finished` their review is a whole
  star better (the half everyone gets and a half of their own) and names them.

Check:
- A patron's banquet with a patron's seat by the bar: the first guest walks to the stool, the mote shows,
  and they eat there; the rest sit at the bar. Their review names the patron.
- The dining job is aimed at the stool's cell: check they face sensibly and that the plate and progress
  bar draw at the stool, not at the bar seat they hold.
- Without a patron's seat nothing changes.

### Part 6 round 359, empty chair

Built:
- `SushiBar.cs`: `hadPatronSeat`, `chairSlight` (saved), `ChairWatch` in `BarTick`; the booking letter says why;
  every banquet plate is half a star down in `Finished` while the slight stands; spent when the banquet ends.

Check:
- With a patron and a patron's seat, deconstruct the seat: the message comes once. The next booking letter
  mentions it and that banquet's reviews carry the words and the half star.
- After that banquet the slight is gone. A bar that never had a seat is not slighted.
- Moving the seat by reinstalling it also counts as taking it away, if a bar tick falls while it is carried.

### Round 360 (leviathan round), the call across the water

Built:
- `Leviathan.cs`: `calledAway` (saved), `CallAcross()` every 2500 ticks. At dusk a caller awake out of doors at
  home and a caller away with a player caravan both get `OS_CallAcrossWater`; once a journey for each
  traveller (cleared when they are back on the map); one traveller an evening; not while a whale is here.
- `Cooking.xml`: `OS_CallAcrossWater` (+4 for three days).

Check:
- With two colonists who know the call (round 330), send one off in a caravan; at dusk with the other out of
  doors the message comes and both have the thought. No second call until the traveller has come home.
- `Pawn.GetCaravan()` and `Caravan.IsPlayerControlled` compile (`using RimWorld.Planet` was added if missing).
- The idea said "away at sea": any caravan of the colony's counts, by land or water.

### Part 6 round 361, the screen's room

Built:
- `SushiBar.cs`: `ScreenNear()` (an `OS_PaintedScreen` within six cells), `DirtSeen()` (filth in the stock
  ring), both cached 250 ticks; in `Finished` six or more pieces of filth cost half a star unless the screen
  stands, when `screenHid` counts the plates spared today; a line in the banquet's letter when the party
  dined with the screen standing; inspect string lines for a hidden kitchen and for a dirty floor.

Check:
- NEW PENALTY: a bar with six or more pieces of filth in its ring now loses half a star a plate. Check this
  is not too hard on an ordinary bar mid-service; the mop and bucket and the scrub order both help.
- With the patron's screen installed within six cells the penalty goes, and the inspect string counts plates
  spared. The inspector still counts the filth.
- The banquet letter mentions the screen when the evening was a success.

### Part 6 round 362, patron's letters

Built:
- `SushiBar.cs`: `PatronPost(now)` from BarTick: a letter every four to seven days while the bar has a
  patron and no banquet is offered or on. Three kinds: asking after a fish sold yesterday or today
  (`patronFish`, five plates in three days for +1.5 reputation), sending a friend (`patronFriendUntil`, the
  next wealthy diner or better pays half as much again and is named), or warning of the critic when
  `BarWorld.nextCritic` is within three days. `PatronPostPlate` in `Finished` just after the price is set.
  Inspect string lines for the fish asked after and the friend expected. All saved.

Check:
- With a patron (dev: finish a banquet at 4.75 stars) letters come between banquets; each kind reads well.
- The fish asked after counts plates on the inspect string and pays out at five; lapses after three days.
- The friend's plate is half as much again (the multiplier goes on before the later price adjustments).
- The critic warning's days match when the critic in fact comes.

### Part 6 round 363, cake stand

Built:
- `Cooking.xml`: `OS_CakeStand` (1x1 building, steel and silver, Fine Dining research, beauty 8).
- `BarProgress.cs`: `CakeStandNear`.
- `SushiBar.cs`: `CakeShown`, `cakeShownDay` (saved), `CakeStandWatch()` in BarTick: on a booked wedding's day,
  bar open and before 17h, a shown cake calls visitors once (`Invite()`) with a message. In `Finished`, until
  the cake is cut that day, plates outside the wedding party get a quarter star. Inspect string line.
- Art: `cake_stand()` in `SushiBarArt.py`, `Textures/OpenSeas/Cooking/CakeStand.png` (made blind).

Check:
- The stand builds from Furniture and its texture looks right at 1.1 cells (it is drawn empty; the cake is
  not drawn on it, and stays in storage).
- Book a wedding (dev), keep a pressed cake in reach and the stand near: on the day, after opening, the
  message comes and visitors arrive; plates before 17h say "with the wedding cake on its stand to look at".

### Part 6 round 364, leftover slices

Built:
- `SushiBar.cs`: `LeftoverSlices()` in BarTick beside `CloseUp`: with `cakeSlices` left, hours over and no
  one seated, the host then the apprentice get `OS_LeftoverSlice`, a message names them, the rest is thrown out.
- `Cooking.xml`: `OS_LeftoverSlice` (+3 for a day).

Check:
- Cut a cake late (a birthday regular as the last diner): at closing the message comes and the staff have
  the thought. `Hours` and `AnySeated` read as expected here (slices are not taken mid-service).
- Slices no longer carry over to the next day's diners: confirm that is wanted.

### Part 6 round 365, seats for two

Built:
- `SushiBar.cs`: `PairFor`, `PairSeat`, `pairsSeated` (saved). In the queue's seating, a couple's half at the
  head of the queue with the other half on the map as a guest is seated only when a seat beside the free one
  is free too, and then both sit at once; otherwise they wait and the first non-couple in the queue takes
  the seat. In `Finished`, a couple in neighbouring seats get a quarter star ("side by side").
- NOT built: the shared plate order. Each still orders their own plate.

Check:
- With the bar's couple both on the map and one queueing: they sit in neighbouring seats together, with the
  message; with only one free seat they wait and others are seated past them.
- The other half sits even if they never queued (they are seated straight from wherever they are): check
  the walk to the seat looks right and `Seat` copes with a guest who was not queueing.
- The corner seat and a seat held for a booking are never taken as the second seat.

### Part 6 round 366, the first child

Built:
- `BarProgress.cs`: `BarWorld.coupleChildMet` (saved; cleared when a new couple is made).
- `SushiBar.cs`: in `Finished`, on `coupleA`'s plate with both halves on the map and 120 days since the
  wedding: `childBill` (half the dish's value, added once the price is set), a matcha sweet used for +0.5
  star or -0.25 without one, and a first-time letter. The child is not a pawn.

Check:
- Dev: set `coupleWed` back (or wait two years): the letter comes on the couple's next visit together, the
  review line reads well, the bill is larger by the half portion, and a matcha sweet is used.
- If the main diner then also gets a matcha sweet at the tip, two sweets go in one sitting: fine if stocked.
- An exception between the child's block and the price would leave `childBill` for the next plate; it is
  only set a few lines of plain code before, so this should not happen.

### Part 6 round 367, booking alert

Built:
- `SushiBar.cs`: `BookingShort()`: what today's wedding, a banquet within a day or a booked birthday still
  wants from the stock (plates against guests, a legendary centrepiece, plates per course style, the
  magnate's fish, a pressed cake).
- New `BookingAlert.cs`: `Alert_Booking` (high priority), looked over every 250 ticks, jumps to the bars.

Check:
- The alert shows on a wedding day with too few plates or no legendary dish and goes once stocked; likewise
  within a day of a banquet and on a booked birthday with no cake.
- The banquet's fish is counted through `CompIngredients`; if the bar's dishes record their fish another way
  the "nothing made of" line will show wrongly: compare with how the banquet itself counts `banquetFishPlates`.
- The magnate's drinks wish is not checked by the alert.

### Part 6 round 368, turn a booking down

Built:
- `SushiBar.cs`: `CanRefuseWedding`/`RefuseWedding` (before the wedding's day, reputation -1) and
  `CanRefuseTable`/`RefuseTable` (before the named party is due, reputation -0.5, the party forgotten).
- `BookingBook.cs`: a button for each under the lines, with a confirmation.

Check:
- `Dialog_MessageBox.CreateConfirmation(text, action, destructive, title)` compiles with four arguments in
  your version (later versions add optional ones).
- With a wedding booked the button shows until the day itself; after refusing, the book no longer lists it
  and the next wedding is asked for in its usual time. Likewise the named party.
- "A named booking" here is the returning party of THE SAME TABLE; tonight's ordinary booked seats cannot be
  refused.

### Part 6 round 369, household's seat

Built:
- `SushiBar.cs`: `houseSeat` (saved), `HouseSeatKept`; the last seat is skipped in the seating loop from
  opening until the booking hour on an evening that household has booked; a quarter more tip in `Finished`;
  an inspect string line.
- `BookingBook.cs`: a "Named seat" button with a float menu of the bar's regular households.

Check:
- With a regular household (three evenings met), the button lists them; on their booked evening the last
  seat stays empty before 17h and the household's review says "at their own seat".
- The brass plate is not drawn on the map; it is only told of in the inspect string.
- The `name` captured in the float menu's loop is declared inside the loop, so each option has its own.

### Round 370 (leviathan round), word sent ahead

Built:
- `Leviathan.cs`: `WordAhead()` every 2500 ticks: while `kinWord` stands and no whale is about, at dusk a
  colonist out of doors with a shell horn to hand blows it; `songAnswered` is set, so the whale that comes
  passes calm and calls back to the blower; the blower learns the call. `KinLine()` for the catch board.
- `CatchBoard.cs`: the kin line, after the omen line.

Check:
- After a trader's tale sets the word (round 340), the catch board says so; at dusk with a horn about the
  message comes and the board's line changes. The next whale is calm (`calmPass`) and calls back.
- The idea said "from the shore": any colonist out of doors with a horn counts, as for answering the song.

### Part 6 round 371, word from the household

Built:
- `SushiBar.cs`: `sentBy`, `sentName`, `sentCount` (saved). In `Bookings`, a new name's booking comes on a
  household's word one time in four, with a message. In `Finished`, that party tips half as much again. Two
  lines in the booking book.

Check:
- With a regular household, some new bookings say who sent them; their reviews carry "sent by the ...
  household" and the tip is larger. The booking book counts parties sent.
- The tip line sits inside the block for diners who booked with a wish (`dining.wish > 0`); a booked party
  always has a wish as far as I can see, but confirm the line shows.

### Part 6 round 372, reading the party

Built:
- `SushiBar.cs`: `PartyRead`, `ReadWord`, `readTold` (saved), `ReadParty()` in BarTick: with a Social 10 host
  at the post and half the held hour gone, a message says whether the party is late or not coming; the
  held-seat order's description and the inspect string say it from then on.

Check:
- Hold a seat (a booking whose party does not arrive at 17h): after half an hour of game time the message
  comes with a Social 10 host at the post, and not with a lesser one. What it says matches what happens when
  the hour is up.
- A confirmed booking (the host sent word at noon) never holds a seat, so there is nothing to read then.

### Part 6 round 373, standby stool

Built:
- `Cooking.xml`: `OS_StandbyStool` (wood and cloth, Fine Dining, Furniture).
- `BarProgress.cs`: `StandbyStoolNear`.
- `SushiBar.cs`: `stoolDay`, `stoolSaves` (saved). In `Bookings`, a late party whose seat was given away is
  kept when the stool is near (message, visitors called); in `Finished`, booked diners that evening lose
  half a star. Inspect string line.
- Art: `standby_stool()`, `Textures/OpenSeas/Cooking/StandbyStool.png` (made blind).

Check:
- Give a held seat away when the party is only late (round 372's read tells you): with the stool near the
  booking stands and the party's reviews carry the stool line; without it, the one-star review as before.
- The stool is not sat on and is not drawn opened out.

### Part 6 round 374, cancellation list

Built:
- `SushiBar.cs`: `cancelGuest` (saved by reference), `standInDay`, `standInCalled`, `standIns`. `OfferCancelled`
  from the noon cancellation picks a regular who is out in the world; `StandInComes` in `Bookings` brings
  them from an hour before the booking hour with `Regulars.Bring`, calling visitors once if none are about.
  Two lines in the booking book.

Check:
- A world pawn saved by `Scribe_References` loads back (the regular is kept by the world's pawns as
  regulars are).
- Force a noon cancellation (Social 8 host, one in eight): the message names a regular, and that evening
  they arrive with the visitors and dine. With no visitors able to come the offer lapses with no error.
- The offer is made by the host without asking; the idea said "may offer".

### Part 6 round 375, reminder cards

Built:
- `Cooking.xml`: `OS_ReminderCard` and `OS_MakeReminderCards` (crafting spot, five logs for six cards).
- `SushiBar.cs`: `CardName`, `cardsSent` (saved), `SendCards()`; at noon a host under Social 8 with enough
  cards in reach confirms by card. A line in the booking book.
- Art: `reminder_card()`, `Textures/OpenSeas/Cooking/ReminderCard.png` (made blind).

Check:
- The recipe shows at the crafting spot (`effectWorking` Smith and `soundWorking` Recipe_Smith are the
  smithy's; change them if the def errors on load).
- With a Social under 8 host, a booking and cards in the ring: at noon the cards are used and the booking is
  confirmed (or cancels then). The cards must be one stack of at least as many as the bookings.
- Made from wood only; the idea also said paper, which the game has not.

### Part 6 round 376, the last plates (family meal)

Built:
- `SushiBar.cs`: `LastPlates()` in BarTick, once a closing: plates in the stock whose time to rot is less
  than the hours until opening are eaten by the host and the apprentice, one each, soonest first; each is
  fed (+0.5 food) and gets `OS_LastPlates`. `lastPlatesDay`, `lastPlatesEaten` saved.
- `Cooking.xml`: `OS_LastPlates` (+3 for a day).
- Named "the last plates", since "family meal" is already the meal before service. The idea's second host
  and cook are not included: host and apprentice only.

Check:
- Leave a nearly spoiled plate in the stock at closing: the message comes once, the plate is gone, the staff
  are fed and have the thought. Frozen stock is never taken. Nothing happens on a night with nothing to save.
- The look is made once a night at the first tick after the seats empty; a plate that turns later that
  night is not caught.

### Part 6 round 377, the host's verdict

Built:
- `SushiBar.cs`: `verdictDish`, `verdictDay`, `verdictUsed` (saved), set in `HostPlate`; in `Finished` the
  first diner that day given the same kind of dish, with the host at the post and not at a banquet, gets
  half a star. An inspect string line until it is used.

Check:
- With "The host eats before service" ticked: after the host's plate the inspect string names the dish; the
  first diner served that dish has the line in the review, and no second diner does.
- The host eats the plainest plate, so the dish they can speak for is the plainest in the stock.

### Part 6 round 378, the apprentice's regulars

Built:
- The idea as written was already there (the stand-in's own memory, WHO SERVED YOU, also holds on rota days).
  Added the regular's side: `KnownToBoth`, `bothKnown`, `bothSecond` (saved). In `Finished` a regular known
  to host and second alike gets a quarter star and a first-time message; the host's line in the bar's text
  counts the second's known regulars while they serve and those known to both.

Check:
- Let the apprentice serve a regular three times on rota days whom the host also knows: the message comes
  once, and reviews from that regular carry "known to both behind the bar" under either server.
- Saved lists of world pawns by reference: null entries after load are harmless (`Contains` only).

### Part 6 round 379, rota on the door

Built:
- `Cooking.xml`: `OS_RotaBoard` (wood, Fine Dining, Furniture).
- `BarProgress.cs`: `RotaBoardNear`.
- `SushiBar.cs`: `Favours(r)`, `RotaDoor()` in BarTick (once a day, one in four, a regular out in the world
  who favours today's server is brought), `favGuest`/`favDay`/`favCalled`/`favCame` saved; a tenth more tip
  in `Finished` from a regular served by the one they favour; an inspect string line.
- Art: `rota_board()`, `Textures/OpenSeas/Cooking/RotaBoard.png` (made blind).

Check:
- With a rota set, the board near and regulars who know one server better: some days a regular arrives with
  the message; their review says "having seen on the board who was serving".
- `Favours` reads the host's and the stand-in's lists as they stand: while the apprentice serves (rota day or
  covering) "mine" is the stand-in's list.
- The board does not write the names or the days on the map; it is one drawn picture.

### Round 380 (leviathan round), the scraper's nose

Built:
- `Leviathan.cs`: `scrapers` (saved; whoever finishes a scrape is added), `Nose()` every 2500 ticks: on a
  slick day the first scraper awake out of doors gets a note and a message with the slick's bearing from
  them; `NoseLine()` gives the live bearing for the catch board. `noseDay`, `nosePawn` saved.
- `CatchBoard.cs`: the nose line under the slick's line.

Check:
- Scrape a stain (round 350) with a colonist; on the next slick day they say which way it lies, and the
  catch board carries the line, which changes as the slick drifts or they walk.
- The bearing takes +z as north and +x as east, as the map is drawn.

### Part 6 round 381, corner cushion

Built:
- `Cooking.xml`: `OS_CornerCushion` (cloth, Fine Dining, Furniture, standable).
- `BarProgress.cs`: `CushionNear`.
- `SushiBar.cs`: in `Finished`, a regular in the corner with the cushion about has their wait counted half,
  and one time in five takes a second plate of the same dish from the stock at the bar's price;
  `cushionSeconds` (saved); an inspect string line.
- Art: `corner_cushion()`, `Textures/OpenSeas/Cooking/CornerCushion.png` (made blind).

Check:
- The cushion is a building of its own within six cells, not on the stool (two buildings cannot share the
  cell): confirm that reads acceptably, or it wants redoing as part of the stool.
- A corner regular's review now and then carries the second plate, a second dish leaves the stock and the
  bill is about double.
- The wait a diner will bear before walking out is unchanged; only how the wait is judged.

### Part 6 round 382, name on the corner

Built:
- `SushiBar.cs`: `cornerWho`/`cornerPlates` (saved), `cornerTag`, `CornerPlate` in `Finished` (the tag at ten
  plates, a tenth more tip for the tagged regular), `CornerTagVisit` in BarTick (once a day, one in six, the
  tagged regular is brought if visitors are on the map), the tag drawn under the first seat by `BarMap`
  beside the patron's seat, an inspect string line.

Check:
- A regular's tenth plate in the corner gives the message; the label "X's corner" shows under seat one at
  middle zoom or closer while the corner is kept, and does not collide with the stool's own label.
- The tagged regular's corner reviews say "under their own name". Now and then they arrive on their own
  with the message.
- A reference to a world pawn in a saved list: after load, dead or dropped regulars are tidied away.

### Part 6 round 383, the real walk

Built:
- `Cooking.xml`: JobDef `OS_SeeOut`.
- `SushiBar.cs`: `JobDriver_SeeOut` (go to the door cell, stand 90 ticks, go back to the post), `DoorCell()`
  (the nearest door of the bar's room within twelve cells, on the room's side; else a cell five or six off),
  `WalkOut()` called where the host sees a regular out; `walksOut` saved.

Check:
- A known regular's five-star plate sends the host to the door and back; meanwhile nobody is served
  (`HostAtPost` is false) unless a second host is posted. If that stalls service too much, shorten the walk.
- `TryTakeOrderedJob` interrupts whatever the host was doing; the host's usual job at the bar picks up again
  afterwards (check they return to serving and do not wander).
- `Building_Door`, `GenAdj.CardinalDirections`, `ThingRequestGroup.BuildingArtificial` compile.
- The diner is not made to walk with them: the host goes to the door alone as the diner leaves.

### Part 6 round 384, a word at the door

Built:
- `SushiBar.cs`: `wordFaction`, `wordFrom`, `wordDue`, `wordsKept` (saved). Set one time in six where a
  regular is seen out; `WordAtDoor(now)` in BarTick calls a party of that faction (`Invite`) an hour after
  opening the next day, with a message. An inspect string line while the word stands.

Check:
- After a seeing-out, sometimes the inspect string says a party may come tomorrow, and next day an hour
  after opening visitors of that faction arrive with the message.
- `Invite(Faction)` returns true when it managed to call a group; if it returns false nothing is said.
- The idea's "arrives a day early" is told as an extra party the next day; the faction's own next visit is
  not moved.

### Part 6 round 385, snack and a drink

Built:
- `SushiBar.cs`: in `BarSnack`, a diner taking the snack also takes sake (else tea) if the bar pours it and
  has it in reach: one is used and paid for at twice its market value. `snackDrinks`, `snackDrinkSilver`
  saved; an inspect string line.

Check:
- With bar snacks and sake in reach and "pour sake" on: a waiting diner's note reads "Bar snacks and sake
  +N", the silver comes in and a bottle leaves the stock. With pouring off, the snack alone as before.
- A whole pot of tea goes for one snack's drink, as it does with a plate.
- Stock of sake will run down faster on a slow night: watch whether a bottle a snack is too greedy.

### Part 6 round 386, snack bowl on the counter

Built:
- `Cooking.xml`: `OS_SnackBowl` (wood, Fine Dining, Furniture).
- `BarProgress.cs`: `SnackBowlNear`.
- `SushiBar.cs`: in `QueueTidy`, with the bowl near and the host free, a queuer who has not had a portion
  has one chance in ten each look of being given one (`BarSnack`), which resets their wait; `queueSnack`
  (not saved, left out of the house move), `bowlOffers` saved; an inspect string line with portions left.
- Art: `snack_bowl()`, `Textures/OpenSeas/Cooking/SnackBowl.png` (made blind).

Check:
- With a queue, the bowl and snacks in reach: queuers get "Bar snacks +4" notes now and then and stay
  longer; none without the bowl. The bar's text counts portions.
- The count of portions is on the bar's text, not on the bowl itself (the bowl is a plain building).
- How often `QueueTidy` runs sets how fast the bowl goes round: one in ten a look may want tuning.

### Part 6 round 387, carried by hand

Built:
- `Broth.cs`: `Carry()` picks the nearest free colonist who does doctoring and gives them `OS_CarryBroth`;
  `JobDriver_CarryBroth` (reserve and fetch one pot, carry it to the bed, stand 120 ticks, hand it over: the
  warm broth, a social memory for the patient, a little Social for the carrier). The old "by itself" delivery
  remains only when nobody can carry.
- `Cooking.xml`: JobDef `OS_CarryBroth`, social ThoughtDef `OS_BroughtBroth` (+6 opinion, ten days, up to three).

Check:
- It compiles: `Toils_Haul.StartCarryThing`, `CanReserveAndReach`, `IsCurrentJobPlayerInterruptible`,
  `WorkTypeIsDisabled`, `pawn.Reserve(target, job, 1, 1, null, errorOnFailed)`.
- With a patient in bed, a pot of fish stock within twelve cells and a doctor idle: the doctor fetches the
  pot and carries it over; the patient gets the hediff and an opinion of the doctor. With every doctor busy
  tending or drafted, the pot still arrives by itself as before.
- It is an ordered job, not a WorkGiver on the doctoring work type: it will not show in the work tab's
  tooltips and takes a doctor off low jobs (hauling, cleaning) to do it.

### Part 6 round 388, stock for the cold

Built:
- `Broth.cs`: `Cold()` in the broth round: a colonist with hypothermia, under a roof, up and awake, with a
  pot of fish stock within six cells drinks it: hypothermia falls by 0.08 and `OS_HotStock` is added.
- `Cooking.xml`: HediffDef `OS_HotStock` (six hours, comfortable minimum temperature eight degrees lower).

Check:
- `HediffDefOf.Hypothermia` compiles. A chilled colonist coming indoors near a pot gets the note, the
  message and the hediff, and the pot is used; not again for six hours.
- "By the door" is any roofed cell within six of a pot: a pot in the freezer counts if they stand near it.

### Part 6 round 389, miso crock

Built:
- New `MisoCrock.cs`: `Building_MisoCrock` (a store for `OS_Miso`; ten tubs become `OS_AgedMiso` every ten
  days, set down beside it; miso does not go off in it).
- `Cooking.xml`: `OS_MisoCrock`, `OS_AgedMiso` (worth 14, keeps 120 days).
- `SushiBar.cs`: `AgedMisoName`, `lastSoupAged`, the driver's `misoAged` (saved); `BeginSoup` takes aged
  miso first; in `Finished` aged miso soup is a star and a half.
- Art: `miso_crock()`, `aged_miso()`: `MisoCrock.png`, `AgedMiso.png` (made blind).

Check:
- The crock's storage takes only miso (the filter is in the def). Ten days on, aged miso is set down beside
  it with the message, and the inspect string counts down.
- With aged miso and stock in a bar's ring and the soup course on: "A bowl of aged miso soup", and the
  review has a star and a half for it.
- Aged miso set down beside the crock needs a stockpile that takes it (it is in Manufactured).

### Round 390 (leviathan round), the call at sea

Built:
- `Leviathan.cs`: `deckCalm`, `deckUsed` (both saved), `DeckCall(ship)`, called from `InPath`; `deckCalm`
  cleared in `End`. A colony ship with a caller aboard is passed by once a voyage.
- `Cooking.xml`: thought `OS_CalledFromDeck` (+5, four days) for everybody aboard.

Check:
- A colony ship in the passing whale's way with a caller in its crew: the horn sounds, the message comes,
  and the whale does not rise for that ship. Without a caller it rises as before.
- The same ship is not spared from a second whale unless it has left the map in between.
- Striking the whale from the spared ship still provokes it. The scarred whale takes no notice of the call.
- `ShipSpawner.CrewOf` gives the people aboard a player ship (it is used the same way by `Perfumed`).

### Part 6 round 391, miso-glazed fish

Built:
- `Cooking.xml`: recipe `OS_Dish_Make_GrilledFishMiso` at the sushi counter (a fish and a tub of young or aged
  miso; Cooking 5) making grilled fish.
- `Cooking.cs`: `CompDish.glazed` (saved, kept on split, stacks only with its like, label "miso-glazed");
  `Judge` sets it and gives one quality step for miso as it does for stock (one step, not two).

Check:
- The recipe shows at the counter, takes a fish and a tub, and the dish is labelled "miso-glazed grilled fish"
  and comes out a step finer than plain grilled fish of the same fish and cook.
- Glazed and plain grilled fish do not stack. The bar serves the glazed one as grilled (its style).

### Part 6 round 392, the tasting menu

Built:
- `SushiBar.cs`: `tastingMenu` (menu tick box), `menusSold` (inspect line), `TastingMenuPrice` 60, `TakesMenu`;
  `BeginSoup(diner, menu)`; the driver's `menu`, `menuAsked` (saved). A wealthy diner, magnate or critic pays
  sixty up front, has the tasting plate at once, the soup whether or not it is ticked, and shaved ice in any
  weather; at the end pays only the tip reckoned on sixty.
- Deviation: the drink is not forced; it comes as it would for anyone.

Check:
- With the box ticked, stock in reach and the condiment set on, a wealthy diner shows "Takes the tasting
  menu" and sixty silver drops at once; the tasting plate comes straight away.
- They are not charged the six silver for the tasting plate nor three for the ice; the end payment is small.
- Ordinary and pauper diners are not offered it.

### Part 6 round 393, course pacing

Built:
- `SushiBar.cs`: the driver's `courseAt` (saved) notes the tick of the tasting plate, soup, snack and plate;
  `PaceTicks` 1500, `pacedPlates`, `rushedPlates` (inspect line). Three courses within 1500 ticks: half a
  star off. With a bar clock near: never rushed, and half a star on for three or more courses.
- `BarProgress.BarClockNear`; `Cooking.xml` building `OS_BarClock`; art `bar_clock()` (`BarClock.png`, blind).

Check:
- A diner given tasting plate, snack and plate in quick succession reads "the courses rushed one on another".
- With a bar clock within six cells the same diner reads "the courses paced by the clock" instead.
- Diners of one or two courses are untouched; banquets are untouched.

### Part 6 round 394, trimmings on order

Built:
- `SushiBar.cs`: static `TrimmingsLine(map)`: while any bar has standing orders, adds up the fish trimmings
  wanted by every open bill at any work table whose recipe takes them, against the trimmings on the map, and
  says how many are short (nothing when there are enough).
- `CatchBoard.cs`: the line under the shopping lists.
- Deviation: it counts all open bills that take trimmings, not only those the standing orders placed.

Check:
- With standing orders on, a staff meal bill of 4 and no trimmings: the catch board shows the line with the
  shortfall; with plenty of trimmings it shows nothing.
- `IngredientCount.CountRequiredOfFor` gives a sensible count for trimmings (they are counted by nutrition).

### Part 6 round 395, second helping

Built:
- `Cooking.cs`: the cooking postfix calls `Building_SushiBar.StaffCooked(cook)` when a staff meal is made.
- `SushiBar.cs`: `staffCook` (saved); in `FamilyMeal`, with three or more staff meals in the ring, that cook
  (not host or apprentice; free, fit, the colony's) is sent to eat one too, with a message, and shares the
  family meal memory with whichever of host and apprentice sat down.

Check:
- Cook three staff meals with a third colonist, turn the family meal on: an hour before opening the cook is
  sent to eat as well, and the message names them.
- With two meals only, or the host as the cook, nothing new happens.

### Part 6 round 396, the good bottle

Built:
- `MisoCrock.cs`: the crock's names, time and batch are now virtual properties; `Building_SakeRack` is the
  crock for sake (a year, sixty days; six bottles at a time) making `OS_AgedSake`.
- `SushiBar.cs`: `ClosingDrink` takes aged sake first; over it the memory is `OS_ClosingDrinkAged` (+10 for
  two days), the apprentice learns more Social, and the message calls it the good bottle.
- `Cooking.xml`: `OS_SakeRack`, `OS_AgedSake` (worth 40; drunk as sake), `OS_ClosingDrinkAged`.
- Art: `sake_rack()`, `aged_sake()` (`SakeRack.png`, `AgedSake.png`, blind).
- Deviation: no tie to the aged soy; the rack is its own building.

Check:
- The miso crock still works as before (its text now reads "ageing"), and the rack takes only sake.
- Sixty days on, aged sake appears beside the rack. A closing drink with aged sake in the ring uses it.

### Part 6 round 397, toast to the regular

Built:
- `SushiBar.cs`: `fiveRegular` (set in `Finished` when a regular's plate makes five stars), `toasted`,
  `toastGreeted` (saved). The closing drink is raised to that regular by name (the message says so); from
  then on they are known at this bar whoever hosts (wait halved), and the first such review says "greeted by
  name, after the toast".
- Deviation: the toast is to the latest five-star regular of the evening, not the only one.

Check:
- A regular's five-star plate, then a closing drink: the message names them. On their next visit with the
  apprentice hosting, the review reads "greeted by name, after the toast".

### Part 6 round 398, called to the counter

Built:
- `SushiBar.cs`: `praisedTonight` (saved) notes each "compliments to"; `CalledOut()` from `ClosedUp`: a cook
  complimented three or more times that evening is called to the counter (message, note), diners still
  seated applaud, reputation +1. Cleared at each closing.
- `Cooking.xml`: thought `OS_CalledToCounter` (+8, two days).
- Deviation: the cook is not walked to the bar.

Check:
- Three compliments to one cook in an evening (compliments come a third of the time on five-star plates of
  unnamed dishes): at closing the message, the note, and reputation up by one.

### Part 6 round 399, the cook's following

Built:
- `SushiBar.cs`: `followNames`, `followN` (saved), `Followed` (counted with each compliment; message at ten),
  `FollowedToday`; `PatienceAt` a quarter longer on a day a followed cook's plate has gone out; reviews add
  "glad to hear X was in the kitchen".
- Deviation: every diner is more patient on such a day, not only the followers; the day starts counting
  once the first of that cook's plates has been reviewed.

Check:
- After a cook's tenth compliment the message comes; on a later day, once one of their plates is reviewed,
  diners wait longer and reviews mention them.

### Round 400 (leviathan round), the horn at the board

Built:
- `Leviathan.cs`: `hornChosen` (saved), `CanChooseHorn`, `ChooseHorn`, `ShoreNear`, `HornOrder` (every 250
  ticks while someone is chosen). At dusk the chosen colonist takes a shell horn into their pack, walks to the
  nearest shore cell and blows it, as WORD SENT AHEAD does; `WordAhead` lets nobody else blow it meanwhile;
  the board's kin line names the chosen one.
- `CatchBoard.cs`: "Blow the horn" order (a list of free colonists) while the word stands and no horn has
  been blown.

Check:
- With a trader's word of the kin standing, the button shows; choosing someone gives the message, and the
  board's line names them. At dusk they fetch a horn (`JobDefOf.TakeInventory`), walk to the shore
  (`JobDefOf.Goto`) and blow it; the whale that comes passes calm.
- The order is dropped when the word lapses or the horn is blown; nobody else blows it while it stands.

**The loop stopped here, after round 400, at the user's order.**

### Part 6 round 401, swallowed whole

Built:
- New `Swallowed.cs`: `Swallowed.Belly`, called from `FishPawn.ButcherProducts` (FishSwim.cs). A butchered
  fish animal may have swallowed something (1 in 25 common up to 1 in 3 legendary): silver, a smaller fish
  whole, a little gold, or rarely `OS_SwallowedRing`; a message says what.
- `SushiBar.cs`: `RingReturned` (in Finished, `ringsReturned` saved): a ring in the stock ring is given to the
  next regular to sit: a star better, reputation +3, and `OS_RingReturned` (+30 opinion of the host, 60 days).
- `Cooking.xml`: `OS_SwallowedRing`, `OS_RingReturned`. Art `swallowed_ring()` (`SwallowedRing.png`, blind).
- New `Source/cloud-build.sh`: a real compile for cloud sessions (this round compiled clean with it).

Check:
- Butcher a stack of rare fish animals (dev: spawn and kill): now and then a message "Inside the ... was ...".
- A ring in the bar's ring, a regular seated: the message, the review's line, the opinion of the host.

### Part 6 round 402, the fish that orders

Built:
- `BarProgress.LegendaryInShowTank`; `SushiBar.cs` `FishOrders` (from the bar's tick), `fishOrderDay`,
  `glowUntil`, `glowFish`, `glowCannibal` (saved). Once a day in opening hours a legendary fish in a show
  tank by the bar taps the glass and is fed a plate from the stock (its own kind half the time when there is
  one). It glows for a day: patience a third longer, reviews a quarter star better; after eating its own kind
  the glow is sickly and reviews are half a star worse.

Check:
- A legendary fish item in a show tank by an open bar with a host and plates in stock: within a day the
  "Tap. Tap. Tap." note, the message, a plate gone, flashes at the tank (`FleckMaker.ThrowLightningGlow`).
- Reviews that day carry the glowing line; patience bars run longer.

### Part 6 round 403, the drowned reviewer

Built:
- `Reviewers.cs`: an eighth preset, "the drowned one" of "the tide's own ledger" (`DrownedPreset`, `Drowned`):
  only picks bars on sea maps, only arrives 19h to 5h, leaves sea water filth where they stand while visiting,
  and a five-star verdict sets `ReviewerWorld.stormSpared`; `TurnStorm` then clears the next rain or storm on
  a home map with a letter.
- `SushiBar.cs`: the drowned one is not charged ("paid in nothing but sea water").

Check:
- An existing save gains the eighth reviewer quietly; the ledger's roster shows eight.
- On a sea map their letter comes; they only walk in after dark; puddles (`Filth_Water`) follow them.
- A five-star night, then a rainy spell: the letter "The sea keeps its word" and the weather clears.

### Part 6 round 404, pearls for silver

Built:
- New `SeaCoin.cs`: `SeaCoin.Change`, `TradeFactor`, `StatPart_SeaCoin` (added to MarketValue at startup): the
  sea's coin is worth three times its face to a trader of a sea people and a quarter to anybody else, only
  while trading.
- `SushiBar.cs`: `PayInSea`; diners of a sea people at a bar on the sea floor pay in pearls (60), tide shells
  (5) and sea glass (1), counted in the ledger as silver ("and paid in pearls").
- `Cooking.xml`: `OS_SeaGlass`, `OS_TideShell`, `OS_SeaPearl`. Art `sea_coin()` (three textures, blind).

Check:
- At an underwater bar, sea-people diners leave shells and glass (and pearls on dear plates) at the counter.
- Trade with a sea people's trader: the coins sell at triple; with land traders at a quarter; the price
  explanation shows the line. Off-trade the market value is the face value.

### Part 6 round 405, the mimic on the plate

Built:
- `Cooking.cs`: `CompDish.restless` (saved, split, stacks only with its like, label "restless"): set in `Judge`
  when an ingredient fish is a phantom or has a self-healing counterpart (mutant, hardy).
- `SushiBar.cs`: `PlatesWalk` (hourly from the bar's tick), `platesFled` (saved, inspect line): one chance in
  eight an hour that a restless plate in the stock ring becomes a live wild fish animal of its fish.

Check:
- Cook a dish from a mutant, hardy or phantom fish: it reads "restless ...". Put it by a bar: within some
  hours the plate is gone and a live fish animal is on the floor (`PawnGenerator.GeneratePawn(kind, null)`).
- Whether a fish animal spawned on dry floor behaves sensibly (it is meant to flop for the water).

### Part 6 round 406, the grudge

Built:
- New `Grudge.cs`: `GrudgeWorld` (counts dishes cooked per fish kind and cook, saved), `Grudge.Cooked` (from the
  cooking postfix), `Grudge.Tick` (every 250 ticks): once fifty of a kind are cooked, a wild legendary fish
  animal of that kind on a home map attacks whoever cooked most of them, within forty cells, with a letter the
  first time; `Grudge.Line` on the catch board names who it is after.

Check:
- Dev: cook many dishes of one fish (or lower `Threshold`), spawn a legendary fish animal of it: the letter,
  then it goes for that cook (`JobDefOf.AttackMelee`) when it can reach them; the catch board line.

### Part 6 round 407, eel choir

Built:
- `BarProgress.Choir`: counts glowing fish (luminous, rainbow, stormborn) in the show tanks by a bar.
- `SushiBar.cs`: `ChoirOn`, `Choir` (hourly from the bar's tick), `choirTold`: three or more glowing fish hum
  at night (20h to 5h): patience a quarter longer, half the reviews a quarter star better with a line, a
  flash at the tank, and sleepers within ten cells get `OS_EelDream` (four strange dreams, good or bad).
- `Cooking.xml`: `OS_EelDream`.

Check:
- Three glowing fish items in a show tank by a bar, a night: the message, flashes, the review line; a bed
  near the tank gives one of the dreams.

### Part 6 round 408, ink

Built:
- New `Ink.cs`: `Ink.FromBody` (from `FishPawn.ButcherProducts` and `FishGrade.Butcher_Post`): squid, octopus,
  cuttlefish, kraken, nautilus, or a bloated creature, give squid ink when butchered; `Ink.Loves` (fixed per
  person).
- `Cooking.cs`: `CompDish.inked` (label "ink-black", +25% price in `StatPart_DishQuality`); `Cooking.xml`:
  `OS_SquidInk`, recipe `OS_Dish_Make_InkNigiri` at the sushi counter.
- `SushiBar.cs`: `lastInked`, the driver's `inked`; in `Finished` a reviewer or critic loves (+1) or hates (-1)
  the black plate, others +0.25. Art `squid_ink()` (`SquidInk.png`, blind).

Check:
- Butcher a squid or octopus (whatever the loaded mods call them): ink in the products. The recipe at the
  counter; the dish reads "ink-black nigiri" and its price explanation shows x1.25.

### Part 6 round 409, the strongbox

Built: an iron strongbox (OS_Strongbox, 40 steel). Kept within six cells of a sushi bar, the takings go into it as they are paid instead of onto the floor by the counter. When the bar is wiped down for the night the box is emptied beside itself for the haulers. The real tips jar is paid from the box first, then the floor. The bar's text says how much silver is in the box. Takings in sea coin still go on the floor.
Check: build a strongbox near the bar, serve a few diners; no silver should appear by the counter, the bar's text should show "In the strongbox: N silver", and after closing the silver should appear beside the box. With the real tips jar, the jar should be paid without the takings going missing.

### Round 410 (leviathan round), following the nose

Built:
- `Leviathan.cs`: `Following(p)`, `FollowedCatch(p, got)`, `noseLumps`/`noseLumpDay` (saved), `NoseLumpsADay` = 2.
  The colonist who smelt the slick today (THE SCRAPER'S NOSE), fishing within ten cells of it, lands every fish a
  grade finer (on top of the slick's own step), and one catch in three brings up a lump of ambergris on the line
  (two a day at most). The board's nose line counts the lumps.
- `FisherEye.cs`: `Catches_Post` calls `FollowedCatch` for the colonist fishing.

Check:
- With a slick on the water and a scraper who has smelt it, have that colonist fish near it: "Following the
  nose" over them, fish a grade finer than another colonist's slick catch, and now and then "Ambergris on the
  line" with a lump beside them. No more than two lumps a day.

### Part 6 round 411, saving up

Built: with the real tips jar on, each member of staff keeps count of the coin put down by their bed (savedNames, savedSums, saved). At a hundred silver they spend it: a hundred is taken from beside their bed (if fewer than fifty are still there, the haulers took it and the count starts again) and in its place lies a small piece of clothing bought for themselves, or three times in ten a small sculpture (minified), of trader quality. A message names it; memory OS_BoughtWithTips (+4, 6 days).
Check: tick "Pay the tips jar in real silver", forbid the silver by a cook's bed, and run nights until a hundred has gone their way: the silver drops by a hundred and an item lies by the bed, with the message and the mood.

### Part 6 round 412, a present from the cat

Built: a mousing bar cat (THE MOUSER) leaves a dead rat (OS_Filth_DeadRat, a filth on the vanilla BaseFilth parent, art DeadRat.png) on the floor near the bar one morning in four (checked once a day between 3h and 6h). While it lies there every plate loses half a star ("a dead rat on the floor by the counter") and the bar's text says so; it is cleaned like any filth and the inspector counts it. The first colonist within two cells of it gets OS_CatPresent (+2, a day) and a note.
Check: a cat that is mousing; after a few nights, a message about the present and a rat on the floor; plates lose half a star until it is cleaned; whoever walks by first smiles.

### Part 6 round 413, kittens

Built: the kittens already came from KITTEN FOR A REGULAR (a kitten every twenty bowls, given to a gold-card regular who eats well, who becomes a regular for life). Now that regular tips a sixth more ever after (in Finished, beside the other regulars' tips), and one visit in three asks after the bar cat by name, the kitten's mother, or if she is gone says how the kitten has grown, in the review.
Check: give a kitten to a gold-card regular; on their later visits the tip is larger, and some reviews mention the cat.

### Part 6 round 414, the kitten grows up

Built: once a year (by the year on this map), the first time a regular for life who holds one of the bar's kittens is served, they have brought the grown cat in a basket. For eight hours every plate gets a quarter star ("charmed by X's grown cat in a basket on the counter"), with a message and a line in the bar's text. The year the kitten is given does not count, so the first visit with the cat is the next year. The mention in reviews was done in round 413.
Check: with a lifer regular from an earlier year, their first plate of the year brings the message, and every plate for the next eight hours gets the quarter star.

### Part 6 round 415, kittens on the map

Built: when the bar cat has a kitten (KITTEN FOR A REGULAR), a newborn cat of the colony's (PawnGenerationRequest with a fixed age of 0.01 years) is set down by the bar and listed in kittenPawns (saved). It eats like any colony animal. While one is within the cat's range, a diner the bar cat has not charmed is charmed by it one time in four (+0.25, "a kitten tumbling about under the stools"). When a regular is given a kitten, one of them is despawned and passed to the world in the regular's faction, carried off in a basket. A kitten that dies or leaves the colony takes one off the box's count.
Check: feed the bar cat twenty days; a kitten appears by the bar, is fed with the colony's animals, and sometimes charms a diner. Give it to a gold-card regular: the kitten vanishes from the map with the letter.

### Part 6 round 416, wall of firsts

Built: OS_FramedFirst (a framed thing like the good-luck coin, boxed, CompFramedFirst with what, bar, diner and date; label "framed review", "framed critic's card" or "framed banquet menu"). Each bar frames, once each (framedFirsts bits, saved), its first five-star plate, the first plate eaten by the critic and the first banquet plate. BarProgress.Frames counts the framed coin, the founding plaque and these within six cells; three or more give a regular's plate half a star ("under the bar's history on the wall"). Art FramedFirst.png.
Check: a five-star plate, a critic and a banquet each put a boxed frame by the bar once, with the right label and text; hang three framed things by the bar and regulars' reviews gain the half star.

### Part 6 round 417, stolen luck

Built: the rival's paid diner, one visit in two, reaches for the framed coin hanging within six cells (Pocket, from Finished). A host at their post catches them with a chance of (0.3 + 0.03 x Social) x Sight; otherwise the coin is despawned, boxed and kept (stolenCoin, deep-saved), with a message. The next pawn trader of another faction on the map gets it in their inventory, so it is for sale with their goods (CoinForSale, every 2500 ticks from BarTick), with a message. The bar's text says while it is missing.
Check: with the framed coin hung and a rival's diner at the bar, sometimes the host catches them; otherwise the coin vanishes and turns up for sale with the next trader caravan.

### Part 6 round 418, art polish, the furniture

Built: Source/AudioGen/cloud/DishPolishFurniture.py, the lighting pass of DishPolishRest.py's shade() at strength 0.85 and with no shadow, on ten pieces of the bar's furniture: MenuStand, HerbShelf, PatronSeat, PaintedScreen, CatBowl, LuckCoin, LuckyCat, BarLantern, and the newer FramedFirst and Strongbox. The pictures as they were are kept in unlit/, and every run lights from those, so it can be run again. Art only. If SushiBarArt.py repaints FramedFirst or Strongbox, copy the new picture into unlit/ and run this again.
Check: restart RimWorld; the ten pieces look lit from the upper left with a darker rim, no painted shadow.

### Part 6 round 419, stack pictures

Built: Source/AudioGen/cloud/StackPictures.py makes Sake/, SoySauce/ and FishStock/ folders beside the single pictures, each with X_a (one), X_b (two) and X_c (three, the ones behind smaller and darker). OS_Sake, OS_SoySauce and OS_FishStock now use Graphic_StackCount on those folders: one bottle or pot for a single one, three for a full stack, two between. The single pictures are kept as they were. Art and defs only.
Check: a stack of one sake shows one bottle, a half stack two, a full stack (25) three; the same for soy (50) and stock (25). The icons in menus should still show one.

### Round 420 (leviathan round), the spared ship's wake

Built:
- `Leviathan.cs`: `wakeShips`, `wakeDay`, `wakeTold` (saved); `DeckCall` adds the spared ship; `WakeShipFor(p)`,
  `WakeCatch(p, got)`. For the rest of the day, a colonist fishing within eight cells of the ship (or one of its
  crew) brings up a second fish of the same kind with one catch in four, set down beside them; a message the first
  time, a note each time. ("A quarter quicker" is done as a quarter more fish, which comes to the same.)
- `FisherEye.cs`: `Catches_Post` calls `WakeCatch` beside `FollowedCatch`.

Check:
- Have someone who knows the call aboard a colony ship in the whale's path; once it is spared, fish near that
  ship: now and then "Fish in the ship's wake" and a second fish beside the fisher. The next day it stops.

### Part 6 round 421, the chime rings

Built: in summer, while the bar is open, once an hour, if the map's wind speed is 0.6 or more, one hour in three the bar's wind chime rings (ChimeRings from BarTick; chimeUntil saved): sound OS_Bar_WindChime (two takes, WindChime1/2.wav from the new Source/AudioGen/cloud/WindChime.py), a note over the bar, and for that hour PatienceAt is a fifth longer. The bar's text says so while it rings.
Check: a windy summer day with the bar open; now and then the chime sounds, "The chime rings in the wind" shows, and the bar's text mentions it.

### Part 6 round 422, brazier warmth

Built: in winter, once a day while the bar is open, the host feeds the bar's brazier a log of wood from the stock ring (Brazier from BarTick; brazierDay saved). While it burns (that day and the next, in winter), a diner seated at a bar whose room is out of doors loses no stars to the cold, however cold ("warm by the brazier in the cold"); too warm and indoor rooms count as before. The bar's text says in winter whether the brazier is burning or cold.
Check: an outdoor bar in winter with wood in the ring: "The brazier is fed" once a day, and reviews say "warm by the brazier in the cold" instead of shivering. Take the wood away and the cold counts again after a day.

### Part 6 round 423, the envied plate runs out

Built: a diner who wanted the same as their neighbour (RING ON THE TICKET) and was not given it is put out: OS_EnviedRunOut (-2, half a day), a tenth off the tip, and the review says so. If the host is at their post and there are bar snacks in the ring, the host comes over with a word and a snack (one used, a note over the host) and none of that happens. Not at a feast.
Check: a masterwork plate served beside an unserved diner, with only one such dish in stock; the neighbour's review says "put out that the dish beside them had run out", or with snacks and the host there, "consoled by the host with a word and a snack".

### Part 6 round 424, ring of the house

Built: each masterwork or legendary plate eaten (not at a banquet) counts toward the day (Ringed from Finished; ringDay, ringCount). At the third the bar is "on song" (songDay): a note and a message, and when it is closed up that night a message counts the ringed plates. The next day, an hour before opening, one regular who is not on the map is brought early (EarlyBird, Regulars.Bring; songEarlyDay), with a message. All saved.
Check: serve three masterwork plates in a day: "On song" and the message; closing says so; the next morning a regular arrives an hour before opening.

### Part 6 round 425, card in the case

Built: dishes now remember the day they were cooked (CompDish.madeOn, set beside madeBy when cooked, kept through splitting). The display case's inspect pane reads a card: the dish, who cooked it and the day (old plates only say what they are). OS_PlateOnShow (+3, situational, ThoughtWorker_PlateOnShow in DisplayCase.cs) lifts the cook's mood while a plate of theirs is on show in a case on their map.
Check: cook a plate, show it in a display case: the case's text shows "The card says: ... cooked by X, day N of the year Y", and X has "my plate is on show" until it is taken out.

### Part 6 round 426, stale showpiece

Built: the display case remembers when its plate was put in (shownAt, saved; a plate from an older save counts from load). After fifteen days the plate is stale: its Rank is 0, so it adds nothing to filling the seats, the case's text says so (and before that, how many days are left), and the first time a message asks for a new plate. Showing a plate again starts afresh.
Check: show a plate and pass fifteen days: the case's text counts down, then says it draws nobody, with one message; take it out and show another and the seats fill faster again.

### Part 6 round 427, kettle on

Built: BarAudio.py gains kettle() (a breathy whistle rising from 900 to 2200 Hz over 1.4 seconds, lifted off the heat) and whisk() (bristle noise in strokes about nine a second, panned back and forth); Kettle1.wav and Whisk1.wav. OS_Bar_Kettle plays when a diner is poured tea (in place of the pour) and when the tea ceremony begins with tea; OS_Bar_Whisk when it begins with matcha. Sound only.
Check: serve a diner who takes tea: a kettle whistle; a tea ceremony with matcha in reach: the whisk. If either is too loud or shrill, lower its volumeRange in Cooking.xml.

### Part 6 round 428, last pour

Built: a bar that pours sake watches its reach (LastPour, every BarTick; hadSake, sakeOut saved). While open, when there was sake in reach and now is none, "That is the last of the sake" over the host (or the bar) and a message. Until sake is in reach again, the catch board's "to cook" list (CatchBoard.Wanted) has the line "a brew of sake (the last bottle at X has been poured)".
Check: a bar pouring sake with one bottle left: when it is poured the note and message appear, and the catch board lists the brew until a new bottle is put in reach.

### Part 6 round 429, runner

Built: Runner() picks who fetches a plate when the dinner bell rings: the apprentice if awake, free on the map, not drafted, starving or already hauling or cooking; otherwise the host as before. DinnerBell searches, reserves and gives the haul job to that runner ("Running for it" over the apprentice), so the host stays at the counter.
Check: a bar with a dinner bell and an apprentice; a plate a diner waits for finished at a far stove: the bell rings and the apprentice, not the host, carries it up.

### Round 430 (leviathan round), the horn at the board's cost

Built:
- `Leviathan.cs`: `hornMissed`, `hornMissDay`, `hornWatchDay`, `hornWhy` (saved). `HornOrder` notes the reason the
  chosen colonist could not blow the horn in the dusk window (away, downed, drafted, not in their right mind,
  asleep, no horn, no shore), and when dusk passes (22h) without it, counts a missed dusk. At two, a message, and
  the kin line on the board says so with the reason. `HornStalled`, `HandHornOn` (the best other colonist: awake,
  free, nearest a horn). `ChooseHorn` starts the count again.
- `CatchBoard.cs`: "Hand the horn on" beside "Blow the horn" once the order has stalled.

Check:
- With the kin's word standing, choose a colonist and keep them drafted through two dusks: the message and the
  board line ("drafted"); "Hand the horn on" passes the order to someone else, who blows it the next dusk.

### Part 6 round 431, rung too often

Built: each dinner-bell ring is counted against the cook of the plate (CompDish.madeBy) for the day (bellDay, bellNames, bellCounts). Every dish cooked on the map adds its cook to the bars' cooksToday (DishCooked, from the cooking postfix in Cooking.cs). At a cook's fifth ring in a day, if no other cook has cooked a dish that day, they get OS_RunOffFeet (-3, half a day) and "Run off their feet" over them. All saved.
Check: one cook only, a dinner bell, five plates finished far from the bar in a day: at the fifth ring the cook is run off their feet. With a second cook cooking that day, nothing.

### Part 6 round 432, tuned by hand

Built: before the house musician first plays on a day, if there is a shamisen within six cells of the bar, they walk to it (a Goto job beside it) and tune it ("Tunes the shamisen"; tunedDay saved), then go and play. Until it is tuned, MusicPct reads the shamisen a grade worse (awful plays as the battered one, 15%). If they cannot reach it they play it untuned. The inspect pane says when it is out of tune. A late shift playing on past midnight plays a grade worse until the next evening's tuning.
Check: a musician and a shamisen by the bar: at the first playing of the evening they go to the stand first with "Tunes the shamisen"; the bar's text shows the wait percentage of the full grade after.

### Part 6 round 433, a string breaks

Built: the first time each day the musician is playing (Snap, from Tune; playDay), one day in thirty a string snaps ("Twang!", snapDay). With cloth in the bar's reach one is used and the playing goes on; without, the musician's job is ended and CallMusician sends nobody for the rest of the day (snapStopped), with a message. For the rest of the day one diner in three (not at a feast) says in the review they were laughing about the string. Saved.
Check: hard to see at 1 in 30; with dev tools, run days with a musician: the "Twang!" note, then either the cloth used and music on, or the music stopping until the next day; reviews mention it.

### Part 6 round 434, a request from the floor

Built: while the musician is playing, a gold-card diner (not at a feast) asks one time in three for the slow tune (Shamisen2) or the bright one (Shamisen3): the request is played at the next phrase (OS_Bar_ShamisenSlow / _Bright, new sound defs on the existing clips) with "The slow tune, for X" over the musician, and that diner tips a tenth more with a line in the review. One request at a time, not saved.
Check: a gold-card regular served while the musician plays: sometimes their review says they asked for a tune, and the note shows over the musician as that phrase plays.

### Part 6 round 435, wedding tune

Built: BarAudio.py's wedding_tune() writes ShamisenWedding1.wav, a slow stately phrase in the bright scale; sound OS_Bar_ShamisenWedding. When the first plate of a wedding party is served (weddingServed reaches 1) and the musician is playing, it is played at once with "The wedding tune" over the musician (weddingTuneDay saved); while the wedding is on, Tune plays it turn about with the usual phrases.
Check: book a wedding with a musician playing: at the first wedding plate the wedding phrase and the note; through the evening it comes round every other phrase.

### Part 6 round 436, lamp turned down

Built: Building_SushiBar.LockedIn (a lock-in guest kept on and its hour not over). BarMap.DrawLockDim draws every bar lantern within six cells of such a bar under a dark veil of its own shape (its own texture tinted near-black at 60%); DrawLateLanterns draws no glow for it; DrawDress skips its seasonal ornament. Pictures only.
Check: a lock-in with a lantern by the bar: the lantern looks turned down and the season's ornament on the bar is gone until the regular leaves; with the late shift on, no glow while the door is locked.

### Part 6 round 437, the third chair

Built: when a lock-in is staged (StageLockIn), ThirdChair asks the apprentice too, if awake, on this map and free (not drafted, downed, out of their mind or on a forced job): they are given the same sitting job (OS_LockInSit) at a free cell within four of the bar's post, learn 300 Social and lose a quarter of their rest, with "Asked to sit too" over them.
Check: a lock-in with the apprentice about: three sit at the bar for the hour; the apprentice's Social rises a little and they are tired the next morning.

### Part 6 round 438, the regular's morning

Built: LockIn remembers the regular (morningGuest, morningDay, morningCalled, saved). The next day at the opening hour, if they are not on the map, they are brought back (Regulars.Bring) with a message (MorningCall in BarTick). At that day's serving they are given a stew from the stock if there is one (in Serve); served a stew, the plate counts five stars and they pay double ("pale, over a bowl of stew the morning after"). The next day it lapses.
Check: after a lock-in, keep a stew in the bar's stock: the regular comes at opening, is served the stew, the review is five stars and the takings double.

### Part 6 round 439, sworn off

Built: SushiBar.cs `lockDays`/`swornUntil`/`Sworn`/`SwearOff()`: each lock-in notes the day; the third in seven days clears the list, untick the menu's lock-in box for fifteen days with a message, and LockIn does nothing while sworn. The tick's tooltip says how many days are left. Saved.
Check: lock a regular in three nights running; the third should send the "sworn off it for a season" message and untick the box; ticking it again should not lock anyone in until fifteen days pass.

### Round 440 (leviathan round), the nose goes to sea
Built: Leviathan.cs `noseShip`/`ShipCarrying`/`NoseGizmos`: a scraper aboard a colony ship (on its deck map) now
smells the slick from the deck, bearing given from the ship, with a message and a note over the ship; the catch
board's nose line says "from the deck of ..."; ShipFleet.Gizmos gives that ship a "Steer for the slick" gizmo for
the day while that colonist is aboard (PirateShips.Sail to the slick, clamped to the map).
Check: put a colonist who has scraped the stained sand aboard a ship's deck on a slick day; the message should come
from the deck, and the ship's "Steer for the slick" button should sail her to it.

### Part 6 round 441, first through the door

Built: SushiBar.cs `freshDay`/`firstIn`/`firstInDay`/`firstInUsed`/`FirstIn`: SetOutDone marks the day fresh; the first diner seated after it (not at a banquet) gets a "First through the door" note and half a star in their review, once a day. The inspect pane names them. Saved.
Check: after the host sets out the counter, the first diner to sit should show the note and the review should say "first through the door with everything fresh"; the second diner should not.

### Part 6 round 442, salt at the door

Built: new item `OS_SeaSalt` (art SeaSalt.png) and recipe `OS_BoilSeaSalt` (no ingredients, 10 pinches, at any stove or campfire). SushiBar.cs `saltDay`/`saltUsed`/`SaltAtDoor()` (in SetOutDone, uses one pinch of sea salt or another mod's salt in reach) and `SaltSoftens` (after the review's clamp: the day's first review of two stars or less, not a rival's or a banquet's, is half a star better). Inspect pane line. Saved.
Check: boil sea salt at a stove, keep some near the bar; at opening a "Salt at the door" note should show and one pinch go; the first poor review that day should read "though the salt at the door took the edge off it".

### Part 6 round 443, a hundred nights

Built: SushiBar.cs `keyHolder`/`keyFor`/`keyNights`/`keyDay`, `GiveKey` (in ClosedUp, counting each apprentice's own nights; an old save credits the bar's sweeps so far) and `KeyOpens` (in SetOutDone). Thoughts `OS_GivenTheKey` (+8, 15 days) and `OS_KeyOpened` (+3, a day, for the late host). A letter at the hundredth night; the inspect pane's sweeps line counts towards the key and names who holds it. Saved.
Check: an apprentice with 100 closings should get the letter and the memory; when the host is asleep at opening and the key holder stands in and sets out the counter, the "with their own key" message and the host's memory should appear.

### Part 6 round 444, broom by the door

Built: new furniture `OS_Broom` (10 wood; class `Building_Broom`, drawn real-time; art Broom.png and its mirror Broom_Shut.png). `BarProgress.BroomNear`; JobDriver_CloseUp's wipe takes two thirds as long with a broom near (after the mop and bucket's halving). The broom's Graphic switches to Broom_Shut while the nearest bar within six cells is closed or out of hours, checked every 250 ticks.
Check: build a broom by the bar; it should lean right during opening hours and left after closing; closing up should take visibly less time.

### Part 6 round 445, read the notes

Built: SushiBar.cs `noteHopes`/`noteHours`/`noteBy`/`notesRead`/`hopeDay`, `WriteNote` (each note under the door gets an hour, a writer, and one in three a hoped-for dish), `NotesToRead`, `ReadNotes` (a dialog from a "Read the notes" gizmo the day after the day off) and `NoteHoped` in the pricing (a quarter more for a hoped-for dish, that day, once read). Cleared with the note count. Saved.
Check: give the bar a day off with a good name; the next day a "Read the notes (n)" gizmo should show the notes; a plate of a named dish should pay a quarter more with the note line in its review.

### Part 6 round 446, back in five minutes

Built: SushiBar.cs `BackInFive` (the rusher is the host, nobody covering, the host away from the post, within 7500 ticks of the rush), `BarMap.DrawBackInFive` (art BackInFive.png, a chalk clock slate on the counter), the diner's wait counts every second tick under it (every fourth with a cook also at work), and an inspect line.
Check: rush an order with no apprentice; the slate should hang on the counter while the host is away and go when they are back; diners should last about twice as long before walking out.

### Part 6 round 447, the one that got away

Built: SushiBar.cs `storyUntil`/`storyFish`/`StoryOn`, in OutingBack (one outing in five: no fish, no fish of the day, a message and an "It was THIS big" note); tip ×1.1 for seven days while the host is at the post; one review in four mentions the story with a growing size; inspect line. Saved.
Check: take staff outings until one comes back empty; the message should name the fish; for a week tips should run a tenth higher and some reviews should mention "the one that got away".

### Part 6 round 448, outing, acted out

Built: JobDef `OS_StaffFish` and `JobDriver_StaffFish` (goto a shore cell, face the water, small Meditative recreation, a word now and then, until the bar's outBack); SushiBar.cs `ShoreFor` (two adjacent standable cells beside water within fifty cells of the bar that both can reach; one shared cell if that is all there is), `WaterBeside`, `Shore`, `Watery`; Outing() hands each of the two the job. No water in reach: as before.
Check: start a staff outing on a day off with water near the bar; the host and apprentice should walk to the shore and stand side by side facing it with "Bite!" and the like over their heads, and walk off when the four hours are up.

### Part 6 round 449, egg on top

Built: SushiBar.cs `EggInReach()` (an unfertilized egg of any kind, unforbidden, in the stock radius) and FinishBreakfast: a porridge breakfast uses one up for half a star, the egg's nutrition, its worth on the bill, and a "Crack" note.
Check: keep chicken eggs by the bar with breakfast and porridge on; an early diner's breakfast review should say "with an egg cracked on top" and the egg stack should drop by one.

### Round 450 (leviathan round), the wake's catch at the bar
Built: Leviathan.cs `wakeKinds`/`wakeKindDay`/`WakeKindToday` (WakeCatch remembers the kind landed double in a
spared ship's wake, for the day; saved); SushiBar.cs Finished: a dish cut from that kind of fish, served the same
day at a bar on the map, is "of ... from the wake of the whale": a quarter star, half for the critic ("which the
critic wrote down"). Not at a feast.
Check: on a day a ship is spared by the call at sea, fish near her until a catch comes double; a dish of that fish
served that day should carry the wake line and be a quarter star better (half for the critic).

### Part 6 round 451, invalid's bowl

Built: SushiBar.cs `invalidPawn`/`invalidDay`/`invalidAt`, `InvalidBowl()` in BarTick (before opening, the host walks a bowl of rice porridge to the worst-off colonist in a hospital bed; at the bedside the bowl is used up: fed, hediff `OS_InvalidBowl` (InjuryHealingFactor ×1.3 for a day), thought `OS_InvalidBowlThought` (+4, two days), message). Dropped after an hour if the host does not arrive. Saved.
Check: put an injured colonist in a hospital bed, keep rice porridge by the bar; in the hours before opening the host should walk over with "A bowl for ..." and the patient should get the hediff and the memory.

### Part 6 round 452, packed lunch

Built: SushiBar.cs `packLunch` (menu tick "Pack a lunch for caravans", on by default; saved) and `PackLunch(p)` in SendOff: each traveller given breakfast for the road also gets the least-worth dish in the stock ring (not the cake) in their inventory; the send-off message counts the lunches.
Check: form a caravan before the breakfast hour with dishes in the bar's ring; each traveller should leave with one dish in their inventory and the message should say how many lunches were packed.

### Part 6 round 453, welcome back

Built: SushiBar.cs `awayPawns`/`awayAt` (not saved) and `WelcomeBack()` in BarTick: it lists the colonists in the colony's caravans every call; those who were on the list and are now spawned on the bar's map, with the bar open, in hours and the host fit, are each fed the plainest dish on the house (up to the bar's seats), with thought `OS_WelcomeBack` (+5, two days) and a "Welcome back" note; one message. A stale list (bar not watching) is only refreshed.
Check: send a caravan out and bring it home while the bar is open with dishes in stock; the returning colonists should each get a "Welcome back" note, the memory and a fuller belly, and the till should not move.

### Part 6 round 454, whole fish, whole table

Built: SushiBar.cs `wholeFor`, `WholeTable()` in ClosedUp (the day's fish sales are one kind only, four plates or more: reputation +1, a note and a message, once per day's sales); BarProgress.cs `BarWorld.wholeFish` (saved), used when the fish of the day is next picked, after the staff's outing catch: "by popular demand".
Check: sell only one kind of fish (four or more plates) in an evening; at closing the host should announce "The ... is finished!" and the next day's fish of the day should be that fish, by popular demand.

### Part 6 round 455, the cook explains

Built: SushiBar.cs `CookExplains(diner, cookName)` in Finished's flight branch: for a flight of one fish, the colonist who cooked it (found by name; fit, not on a bill or an ordered job) comes out (a Goto beside the diner unless they are the host or apprentice), learns 200 Social, notes over both; the review says "the cook ... came out to name the cuts" and the tip is ×1.1 (`cookCame`).
Check: have a flight of one fish served while its cook is idle on the map; the cook should walk to the diner with "Names the cuts", and the review should say so.

### Part 6 round 456, tea pairing

Built: SushiBar.cs `teaPaired`/`teaPairings`/`NoDrinker` (DrugDesire below zero, the teetotaler): in Finished's tea branch, a pauper or teetotaler taking a flight with matcha and an ice block also in reach uses up a matcha and gets "each plate with its own small cup of tea: matcha, green, and iced"; tip ×1.5 (half the sake pairing's doubling); the critic adds a quarter star. Counted on the flights line of the inspect pane. Saved.
Check: with a tea pot, matcha and a block of ice by the bar and flights on, a teetotaler (or pauper) taking a flight should get the three-tea line in their review and a larger tip; a matcha should be used up.

### Part 6 round 457, sommelier

Built: SushiBar.cs `pairFor`/`pairPoured`/`sakeHand`/`SakeHandReady`/`NameSakeHand` (SakeHandPours 20): a sake pairing poured while the apprentice is at the second post (not covering) counts as theirs; at twenty a message and a "Name the sake hand" gizmo; once named, their pairings add half a star ("poured by the sake hand") and 150 Social. Inspect lines; saved.
Check: with an apprentice at the second post and flights paired with sake, after twenty pairings the gizmo should appear; once named, a pairing's review should say "poured by the sake hand" and be half a star better.

### Part 6 round 458, shared pot

Built: SushiBar.cs `SharePot(diner)` in Finished (a fish hotpot finished with two or more seated: every other seated diner already served is flagged), JobDriver_DineAtBar `sharedPot`/`sharedBy` (saved) and `HasPlate`; a flagged diner's own review is half a star better ("given a bowl of ...'s hotpot"); the hotpot eater tips a tenth more per neighbour and their review says how many. Not at a feast.
Check: seat three diners, serve two of them, then let the third finish a fish hotpot; the other two should show "A bowl of hotpot" and their reviews should be half a star better, and the hotpot eater's tip larger.

### Part 6 round 459, lemon on the side

Built: SushiBar.cs `lemons` (saved, inspect line) and Finished: a fried-style dish (not a flight or a set) served with an `OS_Garnish_Citron` in reach uses one up, is judged one quality grade better for the stars, and the review begins "with citron squeezed over it at the bar"; a "Squeeze of citron" note.
Check: with cut citron garnish by the bar, a diner served tempura or karaage should get the citron line and a better review, and a garnish should be used up.

### Round 460 (leviathan round), the horn that was not blown
Built: Leviathan.cs `silentPass`/`tornNets` (saved), `SilentTarget` (a random colony fishing net, else the water
nearest a random colonist) and `TearNets` (colony nets within 4.5 cells of the head are destroyed, a note each, one
message). In Arrive: with the traders' word standing and the song unanswered (not under the sea, not scarred, not a
dev summon through a cell) the pass goes through that point and a message says the whale remembers the silence.
Check: get a trader's word of the kin and do not blow the horn; when the whale comes it should cross through or near
the colony's nets, tear the ones within reach of its head, and say so.

### Part 6 round 461, last of the season

Built: BarProgress.cs `LastDayOfSeason` (the season a day on differs from today's), `NextSeasonName`, `SeasonDishes`, and SeasonLine's "Today only: the last of ... till ..., at a quarter more" on the catch board; SushiBar.cs Finished's price: a dish of the in-season style on that day sells ×1.25 with the review line. Not at a feast.
Check: on the last day of a season (dev: advance to it), the catch board's season line should add the "Today only" note, and an in-season-style dish should charge a quarter more and say "the last of the grilled fish till summer" (or the like).

### Part 6 round 462, seasonal regular

Built: BarProgress.cs `FirstDayOfSeason`; SushiBar.cs `seasonRegs`/`seasonFrom` (saved), `NoteSeasonal` in Finished (a regular served on a season's first day: "Same time next season"), `SeasonalCall` in BarTick (on the next season's first day, with the bar open, in hours and the host fit: a party is invited if nobody is visiting, the regular is brought in with them, and a message; the date lapses either way).
Check: serve a regular on the first day of a season; on the first day of the next one, during opening hours, they should arrive with a visiting party and the "as they said they would" message.

### Part 6 round 463, rubbed out

Built: SushiBar.cs `houseOut` (set in BarTick from the stock ring beside HouseCheck) and `RubbedOut`; BarMap's chalked price is drawn grey with a red line through it and "sold out" under it while the house dish is out; a walk-in (not a regular) served at a bar with a signboard meanwhile loses a quarter star ("having come for the ... on the sign and found it sold out").
Check: let the dish of the house run out while open with a signboard by the bar; the price under the sign should be struck through with "sold out" under it, and a non-regular's review should mention it; once a plate is back the strike goes.

### Part 6 round 464, price war

Built: SushiBar.cs `priceWarDay`/`priceWarDays`/`PriceUnderWorth`/`RivalPriceWar()` in BarTick (named apart from the existing colony-bars PRICE WAR): during the feud, a bar with a signboard whose chalked house price is below the dish's base worth takes a point off the rival's standing once a day while open; a message on the first day of each run; an inspect line counts the run. Saved.
Check: during a feud, set the menu price low enough that the chalked price is under the house dish's worth; once a day the rival's standing (ledger) should fall by one, with a message on the first day.

### Part 6 round 465, sign at the gate

Built: BarProgress.cs `GateSign(bar)` (the nearest unroofed signboard beyond six cells and within forty of the bar that no bar holds within its own six) and `GateReach`; SushiBar.cs `GateSign` property: with the bar's own signboard and not already TWO SIGNS, SignDraw gets ×1.04; BarMap.DrawSigns draws the dish of the house on the gate sign; inspect line.
Check: build a second signboard out of doors 10-40 cells from the bar (the first one by the bar); it should show the dish of the house and the inspect pane should say "A sign at the gate ... (4% more)".

### Part 6 round 466, painted by hand

Built: SushiBar.cs `paintKey`/`painter` (saved), `PaintKey` (the map's year and season), `Painted`, `BestArtist` (Artistic 8+, fit, free), `NearSign`, `RepaintSign` (the artist walks to the board, learns Artistic, gains OS_PaintedSign +4 for a week; mote and message); the "Repaint the sign" gizmo (once a season, disabled with a reason if no artist); SignDraw ×1.03 while painted; inspect line naming the painter. Cooking.xml: thought OS_PaintedSign.
Check: with a signboard by an open bar and a colonist of Artistic 8+, the gizmo shows; clicking sends them to the board and the inspect pane says "repainted by hand this season by ... (3% more)"; the gizmo comes back when the season turns.

### Part 6 round 467, year plates

Built: CompPlaque `years` (saved), `Redraw`, `PostPrintOnto` (a row of brass studs under the plaque, one a year, ten at most) and its text; SushiBar.cs `OwnPlaque` (the plaque within six cells cut with the bar's name, or any), `PlaqueYears`, `Institution` (five or more), `AddYearPlate` in Anniversary (mote; a message at five); after the review's clamp a walk-in's review at an institution never ends below two stars; inspect line.
Check: dev-mode a bar past its second anniversary with its plaque hung near: studs should appear under the plaque and its inspect text should count them; with five, a bad walk-in review should read "but it is an institution".

### Part 6 round 468, the founder's toast

Built: SushiBar.cs `founder` (the host when the first plate is paid for; saved, kept if they die) and `toastYear`; `FoundersToast` in Anniversary from the party hour, once a year: the founder at the bar's map and awake gets OS_FoundersToast (+12 for a week) and a mote, nobody else; away, the room toasts their empty stool; dead, a glass is poured out on the counter; inspect line names the founder. Cooking.xml: thought OS_FoundersToast.
Check: a new bar's inspect pane names its founder after the first plate; on the anniversary (dev: set the date) the founder should get "toasted as the founder" in the evening; send them on a caravan and the message should toast the empty stool instead.

### Part 6 round 469, curtain folded

Built: SushiBar.cs `Building_Noren` (OS_Noren's thingClass now, drawn RealtimeOnly): while the nearest bar within six cells has its noren in (`!NorenUp`), it draws as its bare rod (Noren_In) and DrawCrests skips its crest; BarMap `DrawNorenBundle` lays the folded curtain (NorenBundle) on the counter of a bar with a noren near and taken in. Art: `noren_folded()` in SushiBarArt.py (Noren_In cut from Noren.png, NorenBundle drawn). Cooking.xml: OS_Noren thingClass and drawerType.
Check: with a noren by a bar, after closing the noren should become a bare rod with a folded indigo bundle on the counter's left; setting the counter out at opening should hang it again. Existing norens on old saves change class on load (should be fine for a plain Building).

### Round 470 (leviathan round), the slick in the soup
Built: Leviathan.cs `breathedPots`/`breathedDay` (saved), `StockSimmered` (from Cooking.MakeProducts_Post: fish stock
made on a map with the slick on the water today and a colony sushi bar with water within ten cells adds its pots to the
count; a message once a day) and `Breathe` (spends one). Cooking.cs: Dishes.Judge spends one for a stew made with stock
(a step finer again, CompDish `breathed`, saved, stacks apart, labelled "ambergris-breathed"). SushiBar.cs: `lastBreathed`
on Serve, the dining driver's `breathed`, and in the review +0.5 star ("the broth breathed on by ambergris") or +0.75
from the critic ("named it at the first sip").
Check: on a slick day with a bar by the water, simmer fish stock: a message should say it is breathed on; then cook a
stew with stock: it should be labelled "ambergris-breathed" and a step finer; served at the bar, the review says so.

### Part 6 round 471, late hang

Built: SushiBar.cs `LateHangDue` (set out ticked, curtain in, bar open and in its hours, a noren within six cells), `NorenThing`, `LateHanger` (host, else apprentice, else the nearest free colonist, fit and able to reach it), `SendLateHang`, `LateHang` (norenOut = true, a note); the "Hang the curtain" gizmo (disabled with a reason if nobody can); `JobDriver_HangNoren` (walk to the noren, five seconds with a progress bar, then hang). Cooking.xml: JobDef OS_HangNoren.
Check: let the host sleep through opening with a noren by the bar; in its hours the bar should offer "Hang the curtain"; clicking sends the host to the noren, a progress bar fills, "Curtain hung (late)" appears, the noren's bare rod turns back into the curtain and the inspect line says it is hung.

### Part 6 round 472, crest on the plate

Built: SushiBar.cs `lastCrests` (saved, kept aligned with `lastReviews`; -1 for reviews from before) and `CrestOf(i)`; each review written down keeps the bar's house colour then; the ledger's ReviewCard draws a small tinted crest (HouseCrest.png, or a coloured box) at the card's top right with a tooltip; the hall of fame note for a dish's first serving adds "under the <colour> crest".
Check: give a bar a house colour on the menu, let a few diners review, open the ledger: their cards should carry a crest of that colour; change the colour and newer cards should differ while the older keep theirs. A named dish's first serving on the scroll should read "at <bar> under the red crest".

### Part 6 round 473, livery

Built: SushiBar.cs BarMap `DrawLivery` and `Apron` (per frame: for each bar with a house colour and not locked in, an apron tinted in that colour is drawn over the host while HostAtPost and over the apprentice while SecondAtPost; facing south full width, east/west narrower, not from behind, only standing). Art: `livery_apron()` in SushiBarArt.py, Livery_Apron.png (near-white to take the tint).
Check: give a bar a house colour and watch the host at the post: a coloured apron over their front; turn them away and it should not show. The altitude (+0.022 over the pawn) is a guess: if the apron hides under their clothes or covers the head, it wants moving.

### Part 6 round 474, ticket in the pocket

Built: SushiBar.cs `ticketShopped` (not saved) and `ShopNear` (a non-hostile visiting trader who can trade now, else the colony's OrbitalTradeBeacon, within 25 cells of the bar); in LookRound a ticket holder near the bar, one time in four, walks to it instead of a sight ("looks over X's wares, buys nothing"); in Finished their wait is halved and the review says "having had a look at what was for sale while they waited". Not at a banquet.
Check: with a trade caravan (or a trade beacon) near a busy bar with a bench and numbered tickets, a ticket holder should wander to the trader with that note, and their review should carry the line.

### Part 6 round 475, lost ticket

Built: SushiBar.cs `ticketLost` (id to tick, not saved) and `ticketsLost` (saved, inspect line); in QueueTidy when a number is called one in twenty is lost: the bell rings, "Number up! ...nobody comes", and they walk off 10-18 cells; they are skipped while lost and after 3600 ticks taken out of the queue with no reputation lost ("The place passes on"); the seating waits for a lost one at the front of the line for that minute. Not at a banquet.
Check: with numbered tickets and a long queue, now and then a called number gets the "nobody comes" note, the diner walks away, and a minute later the next is seated with no reputation lost; the inspect pane counts them.

### Part 6 round 476, streak on the sign

Built: SushiBar.cs `StreakRunning` (the sell-out streak while it is alive: sold out today or yesterday, two days or more) and `StreakDraw` (+1% a day past the third, up to +10%), folded into SignDraw; BarMap.MapComponentOnGUI chalks "sold out N days running" over each signboard by an open bar on a live streak (from close zoom); the inspect pane's streak line says what the sign adds.
Check: sell out two days running with a signboard by the bar: the chalk line appears over the sign; at five days the inspect pane should say the sign draws 2% more.

### Part 6 round 477, the magnate's table

Built: SushiBar.cs `magnateDay`/`magnateName`/`magnateTold`/`magnateTake` (saved); `MagnateBooks` after the review's clamp (a magnate's four stars or more while the sell-out streak is three or more books the counter for an evening 3-5 days on, with a letter); `MagnateTableNow` (that day, open, in hours, from the booking hour, no banquet or wedding) makes the seating chance certain and every plate double, the review saying "at the magnate X's private sitting"; `MagnateTable` in BarTick (a message and a note when it starts, the takings when it is over); inspect line.
Check: on a three-day sell-out streak, the magnate in the early queue who gives four stars should send "The magnate's table" letter; on the day, from 17h, every seat fills, the prices double and the reviews say so; the next day a message gives the takings.

### Part 6 round 478, the losing bidder

Built: SushiBar.cs `promiseTo`/`promiseDay`/`promiseCalled` (saved); `Promise` when the limited run's last plate is sold (the richest other seated diner by purse is promised the first tomorrow: note, message); `PromiseCall` in BarTick (next day, open and in hours: brought back with a visiting group if gone, put at the front of the queue, a note); in Finished the promised diner's plate is a star better if it is the first limited plate of the day, else a quarter star worse; the promise lapses with the day.
Check: set a limited run of two, seat three diners of different purses, sell both: the richest left unserved should get "Promised the first one tomorrow"; next day at opening they should be first in line and, served the limited dish first, get the star line in the review.

### Part 6 round 479, chalk the day's catch

Built: SushiBar.cs `RefreshDayInStock` (BarTick's sign-of-the-day check, made a method); in Finished, a plate of the fish of the day re-checks the stock at once and, when the last is gone, a note says it is wiped off the sign; BarMap.MapComponentOnGUI chalks "today: <fish>" under each signboard by an open bar while a dish of it is in stock (above the limited line).
Check: with the fish of the day cooked and in the bar's ring, zoom in on the signboard: "today: <fish>" under the price; serve the last plate of it and the line should vanish at once with "The <fish> wiped off the sign".

### Round 480 (leviathan round), the whale's own table
Built: SushiBar.cs `wakeServed`/`whaleStool`/`whalePlateDay`/`whaleFedTold` (saved); `WakeServed` in the wake's review
line (at ten, a letter: the last stool is set apart for the whale); `WhaleStoolKept` skips that seat in the walk-in
seating (not at a banquet or wedding); `WhaleTable` in BarTick (on a day the whale arrives, with the bar open, one dish
from the stock is set at the stool; the next morning it is gone, a message, and LeviathanSea `fedAtTable` is set);
inspect lines. Leviathan.cs `passDay` (set in Arrive) and `fedAtTable` (saved): fed, the omen's odds are a third
better and LeaveAmbergris leaves its lump for certain; a pass uses it up.
Check: serve ten wake-of-the-whale plates: the letter, and the last seat stays empty; on the whale's day a plate goes
from the ring to the stool with a note; next morning "the plate is gone"; the next pass leaves ambergris. (The critic and
regulars are seated by their own code and might still take the whale's stool.)

### Part 6 round 481, leftover limited plates

Built: SushiBar.cs `leftoverN`/`leftoverDay` (saved), `CountLeftovers` in ClosedUp (plates of the limited dish in the ring, counted directly since Stock hides a sold-out run), `LeftoverToday`; in Finished the first that many limited plates sold the next day are "one of yesterday's run, at the plain price": no quarter more, no "one of only", not counted against the fresh run (so no sell-out, bid or promise from them); inspect line.
Check: set a limited run of three, cook five, sell three and close up: next day the inspect pane says two left over; the first two sold carry "one of yesterday's run" at the plain price, and the day's three-plate run still follows.

### Part 6 round 482, order sheet

Built: SushiBar.cs `orderDefs`/`orderWant` (saved; filled in StandingOrders beside orderLines: each dish ordered and how many the orders keep in all) and `OrderSheet()`: from five until the bar opens, the inspect pane shows "Order sheet: <dish> have/want (ready), ..." counted live against the stock ring, ending "All ready." when every dish is there.
Check: with standing orders on and dishes sold yesterday, select the bar at six in the morning: the order sheet lists each ordered dish with 0/N, the counts rise as the kitchen cooks and carry them to the ring, and the sheet is gone once the bar opens.

### Part 6 round 483, nearest water

Built: Cooking.cs `FishTiers.NearestWater` (outward search over the world grid from the map's tile, up to 3000 tiles, for a tile whose primary biome lists the fish; names a settlement there if any, the biome's waters, the tiles off and about how many days' sail at five tiles a day; kept per fish, map and day); CatchBoard.cs WATERS ON THE BOARD appends "; nearest: ..." to a wanted fish that does not swim here.
Check: with a wanted fish (the fish of the day, say) that this map's waters do not list, read the catch board: its line should end with "nearest: <biome> waters, N tiles off, about M days' sail".

### Part 6 round 484, tick it off

Built: CatchBoard.cs `TickOff` (static, not saved: today's wanted fish, registered in DiveFish, and who landed each); FisherEye.Catches_Post calls `TickOff.Landed` (a "Ticked off the board" note over the fisher, once a fish); the board's reading adds "TICKED OFF: <fish> (landed by X)" or "(came in)" for a wanted fish that is now on the map by other means.
Check: with the fish of the day wanted and missing, read the board, then have a colonist land one: a note over them, and the board's reading moves it from the dive list to "TICKED OFF: ... (landed by them)". Buy one from a trader instead and it reads "(came in)".

### Part 6 round 485, alert to the cook

Built: CatchBoard.cs `BestCook` (highest Cooking among free colonists awake, fit, undrafted, able to cook) and `DishOf` (the dish a "to cook" line names: a bar's dish of the house, or what was asked for there); in CookAlert the best cook gets a "To cook: <line>" note and the letter says they were told; the letter's look targets are the work table that can make the dish (by RecipeMaking) and the cook, else the board.
Check: tick the board's cook alert and let a bar's dish of the house run out: the letter should jump to the stove or counter that makes it and to the best cook, who has a "To cook" note over them.

### Part 6 round 486, met in time

Built: CatchBoard.cs `toldAt`/`toldLine` (not saved: lines the cook alert's letter told, keyed as cookSeen is, and when); in CookAlert, a told line gone from the list within 7500 ticks calls `MetInTime`: a quiet message "Met in time: <line>, answered by <cook on a plate of that dish in the bar's stock, or the kitchen>", and the bar named in the line gains 0.5 reputation.
Check: with the cook alert on, let a dish of the house run out, then have it cooked and carried to the ring within three hours: a quiet "Met in time" message naming the cook, and the bar's reputation up half a point.

### Part 6 round 487, Carry it up

Plates the prep list finds cooked but lying outside every bar's ring, and that a bar needs (its dish of the house, its request, or a style its banquet is short of), are now carried up as soon as the list is drawn, at the button or at dawn. The bar's apprentice goes if fit; failing that, the host goes, but only while the counter is empty. Each plate is set on a free, standable cell inside that bar's ring, nearest the bar first and never on its front step. A note over the carrier says what they are carrying up and where, and the prep list's message counts the plates sent for. A plate already in a bar's stock no longer makes the same dish count as waiting loose, too. (CatchBoard.cs: Claim, Able, Carrier, CarryUp; in PrepList.)

### Part 6 round 488, Prep before a banquet

With prep at dawn ticked on the catch board, booking a banquet now presses the prep list for that banquet at once instead of waiting until five. Its courses go on the bills straight away: the plates per course, less what is already in the bar's stock or cooked and lying loose, and the loose ones are carried up. This happens even while other prep bills stand, and nothing but the banquet is written. A message says the board has not waited for dawn. (CatchBoard.cs: BanquetBooked, PrepList with a bar; SushiBar.cs: called from AcceptBanquet.)

### Part 6 round 489, Slip remembered

The colonist given the dive slip is now remembered as holding it for the rest of that day (not saved). When they land a fish the dive list asked for, or come up from the sea floor carrying one in hand or in their pack, they gain "brought up what was asked for" (OS_SlipBroughtUp, +4 for a day). A note says so over them, and a message names them and the fish. The slip is then spent. A slip handed out while already on the sea floor counts too. (CatchBoard.cs: TickOff.Slip, SlipMet, Surfaced, in Landed and SendDiver; Diving.cs: Cross calls Surfaced on the way up; Cooking.xml: OS_SlipBroughtUp.)

### Round 490 (leviathan round), mending the nets
Built: Leviathan.cs TearNets leaves a whale-torn net (OS_WhaleTornNet) on the deck where each torn net stood, and the
first message says it can be mended. Fishing\Defs\FishingNet.xml: OS_WhaleTornNet and OS_WhaleMendedNet (items, art
NetTorn.png and NetMended.png from SushiBarArt.py net_torn/net_mended), the recipe OS_MendWhaleTornNet (torn net and
ten cloth, 3000 work, Crafting; crafting spot and tailoring benches), and the building OS_FishingNet_WhaleMended (from
the base net, now named OS_FishingNetBase; costs one mended net). FishingNet.cs `WhaleMended`, `Cap` (sixty, used by
Put, Full and the inspect line), and TakeAll lifts each hauled stack a grade (up to prize). ShipFishing.cs NetsOf finds
the whale-mended nets too, and the caravan's net line sums their real capacity.
Check: let the whale tear a net (no horn blown): a whale-torn net lies on the deck; mend it at a crafting spot; build
the whale-mended net at the rail; its inspect pane reads "/ 60" and "Whale-mended"; haul it in: the fish are a grade
up. (Only with Vehicle Framework, as the nets are. The plain net is in the architect as before; the whale-mended one
shows there too, and needs the mended net to finish.)

### Part 6 round 491, Slip to a boat

When none of the fish on the dive slip swims in this map's waters, the slip now names the nearest of the colony's ships on the map (one with a deck), and the diver walks to its side. When they arrive, the board's next look puts them aboard onto its deck, and a message names the ship and where the first fish does swim (the nearest water, as the board reads it). A diver already on a deck is just told to sail; with no ship here, the slip says so and still names the water. An order not reached within two hours is dropped. Not saved. (CatchBoard.cs: SlipToBoat, NearestShip, Aboard from TickRare; in SendDiver.)

### Part 6 round 492, Applause

The bar now keeps, for the day, the stars each diner gave (not saved). When a cook takes a bow, everyone seated turns to face them, and each who gave four stars or more today claps, with a mote; so does the diner the bow is for, if they are still nearby. The cook gains a new mood memory, OS_TookABow: +2 with no claps and one more per clap, up to +6 (stacking to three, the later ones at half). Three claps or more also gets a message. (SushiBar.cs: NoteStars after the post-clamp lines, Clapper, Applause in BowTaken; Cooking.xml: OS_TookABow.)

### Part 6 round 493, Shy cooks

A cook with a shy or abrasive trait (Abrasive, or a shy trait from a trait mod: Recluse, Introvert, Shy) no longer comes out to take a bow when an admirer or a five-star compliment would call them. The host, if at hand, makes their excuses with a note over them ("X sends apologies from the kitchen"), and the diner's review now says the cook "would not be drawn from the kitchen". With no bow there is no applause and no social memory for the diner. (SushiBar.cs: ShyTraits, ShyCook; CookBow now gives back a line, added to the review at both of its calls.)

### Part 6 round 494, Two months running

A cook who is a bar's cook of the month two quadrums in a row now gets a portrait hung by the bar: a small framed picture (OS_CookPortrait, beauty 12, art CookPortrait.png), set on a free cell within a few steps of the bar. If there is no free cell, it is left beside the bar, uninstalled, to be put where one likes. Each cook's portrait is made once per bar (saved). An admirer who comes asking for anything by a cook with a portrait tips a tenth more, and the review says the portrait hangs by the bar. (SushiBar.cs: portraits, HasPortrait, HangPortrait in MonthRoll, Building_CookPortrait; Cooking.xml: OS_CookPortrait; SushiBarArt.py: cook_portrait.)

### Part 6 round 495, The runner-up

When the month is rolled and a cook came second to the cook of the month by a single five-star mention, the runner-up now takes it hard. They gain a rivalry memory towards the winner (OS_RunnerUpRivalry, opinion -8 for fifteen days), with a mote and a message. For the next quadrum they also cook 15% faster at the bar's nearest cooking counter or stove (chosen then, within forty cells), through a stat part on CookSpeed whose explanation reads "Second by one, and proving a point". Saved. (SushiBar.cs: runnerUp, runnerUntil, runnerTable, RunnerUp and RunnerAt in MonthRoll, StatPart_RunnerUp; Cooking.cs: added at startup; Cooking.xml: OS_RunnerUpRivalry.)

### Part 6 round 496, Cook-off crowd

While a cook-off is being judged, word is out: the parties that come for each bar on the map come a fifth sooner. A diner eating the fish of the day cooked by one of the two rivals now says whose plate it was over their head ("Judging: I had X's, N stars"), so the room can keep its own score. (BarProgress.cs: BarWorld.InCookOff; SushiBar.cs: in CallDiners, and beside the cook-off's vote in Finished.)

### Part 6 round 497, The trophy ladle

The winner of a cook-off is now given the trophy ladle (OS_TrophyLadle, beauty 10, art TrophyLadle.png): a silver ladle on a little stand with the score engraved, set down on a free cell by the bar nearest them, or left uninstalled beside it. There is one ladle. When the other cook wins a later cook-off it changes hands, the engraving is redone and the count of changes is kept; a holder who wins again keeps it, with the new score engraved. A lost or destroyed ladle is made again at the next win, and a draw leaves it where it is. Its label names the holder. (BarProgress.cs: BarWorld.ladle, GiveLadle from CookOffEnd; SushiBar.cs: Building_TrophyLadle; Cooking.xml: OS_TrophyLadle; SushiBarArt.py: trophy_ladle.)

### Part 6 round 498, The trick shows

The cook who was shown a trick by the rival now carries it into their next named dish to be written on the scroll of names: its line reads "cooked by X after a trick of Y's". The teacher shares in the praise: a good memory (OS_TrickOnTheScroll, +4 for four days), a little Cooking learned, a note over them and a message. The trick is then spent, and a new one shown before it is used replaces it. Saved. (BarProgress.cs: trickTo, trickFrom, set in Teach, TrickFor, TrickShown; SushiBar.cs: in Finished's scroll note; Cooking.xml: OS_TrickOnTheScroll.)

### Part 6 round 499, Kitchen talk

Two rival cooks who have shared three tricks (the same two, whichever showed which) now stop being rivals for a quadrum, with a letter. The one ahead is no longer proud and the one behind is no longer driven (a drive already given is taken off), and the catch board's score line says they are talking, not keeping score, with the days left. A dish either of them cooks while the other is in the same room comes out a step finer one time in five, with a "kitchen talk" note. The count starts again after. Saved. (BarProgress.cs: trickPair, trickCount, truceA, truceB, truceUntil, SharedTrick from Teach, Truce in RivalCooks and CooksLine, KitchenTalk; Cooking.cs: called after a dish is judged.)

### Round 500 (leviathan round), the whale-oil lamp
Built: Cooking.xml OS_WhaleOil (a jar, art WhaleOil.png from SushiBarArt.py whale_oil), the recipe OS_RenderWhaleOil
(two nutrition of OS_Sashimi_Whale, Cooking, at a campfire or a stove) and the thought OS_DreamtOfTheDeep (+4, a day);
OS_BarLantern's thingClass is now Building_BarLantern (SushiBar.cs: `oilUntil` saved, `OilLit`, the "Fill with whale
oil" order taking the nearest jar on the map for fifteen days, more on top when filled again; inspect line).
Building_SushiBar `OilLampNear`, `OilLampCall` (in LateShift beside WakeOwls: once a late shift, nextDiners pulled to
now, a message), `OilDream` (in Finished before NoteStars: served from 20h to 5h under it). BarMap.DrawLateLanterns
draws an oil lamp's glow blue-green, slower and wider.
Check: render whale oil at a stove from the whale's sashimi; select a paper lantern by a bar and fill it; its pane
counts the days; on the late shift the glow is blue-green and a party is called at once with the message; a diner
served after 20h has the dream and the note. (The lantern by an old save keeps working: only its class changed.)

### Part 6 round 501, Signed in gold

In the scroll's Read window, a name the critic signed is now written in gold (a magnate's signature stays in ink). The first signature ever made on the scroll, by the critic or a magnate, earns it a seal: red wax with a gold rim and a fish pressed in (ScrollSeal.png), printed on the scroll itself and named in gold at the head of the reading. A message says so when it is pressed. The seal is kept after that name scrolls off the last thirty; an older save takes its seal from the first signed note still on the scroll. Saved. (FameScroll.cs: CriticSigned, Seal, Signed, Reseal, Print; BarProgress.cs: BarWorld.sealName; SushiBar.cs: called when a signature is written; SushiBarArt.py: scroll_seal.)

### Part 6 round 502, The second plate signs

A name on the scroll whose first plate was eaten by an ordinary diner can now still be signed. The critic or a magnate who later eats a plate of the same name for five stars signs beside it: the note gains ", signed by X, the critic (or a magnate), on a later plate", worth two points of beauty like any signature, in gold in the reading if it is the critic's, and the seal if it is the scroll's first. A message says so. Once signed, a name is not signed again. (BarProgress.cs: BarWorld.LateSign; SushiBar.cs: in Finished's scroll note, when the note was already written.)

### Part 6 round 503, Asked for by name

A diner at a bar with the scroll of names in its reach has now read it while they waited. If a plate of a name written on it is in the stock, they ask for it, and are served it before any other plate whatever their taste: a signed name first, then the newest on the scroll, then the finest plate of it. Only a request the bar is answering comes before it. Not for the critic, a rival's plant or a reviewer who wrote ahead, and not at a banquet. A note over them names what they asked for. (SushiBar.cs: ScrollPick, in Serve; BarProgress.cs: ScrollInReach.)

### Part 6 round 504, Scroll in the queue

Those queueing within eight cells of a scroll of names, with a clear line of sight to it, now read it while they wait. They get a note the first time ("Reading the scroll"), and they wait half as long again before giving up, on top of what a bench or a numbered ticket gives. A scroll with nothing written on it holds nobody. Not saved. (SushiBar.cs: queueRead, ScrollsInSight, ReadsScroll; in QueueTidy.)

### Part 6 round 505, Release at closing

A new tick on the bar's menu, "Release fading named plates at closing". With it ticked, when the bar is closed up for the night, every named plate in its stock ring that is still reserved for the bar and would spoil within a day is released by itself (as its own "Reserved for the bar" toggle does), so the staff eat it rather than lose it to rot. A message counts them and names the dishes. Eaten at home, such a name still goes under "never served" on the scroll. Saved. (SushiBar.cs: releaseAtClose, ReleaseFading in ClosedUp, the menu tick.)

### Part 6 round 506, Reserve the masterworks

A second tick on the bar's menu, "Reserve the masterworks". With it ticked, every dish of masterwork quality or better lying in the bar's stock ring is kept for the bar the way a named one is, named or not: the colony's people, prisoners and animals will not choose it for a meal, though it can still be hauled, sold, served or eaten on a direct order. A named plate the player released stays released, and a plate carried out of the ring is the colony's again. Saved. (SushiBar.cs: reserveMasters, MasterKept, the menu tick; Cooking.cs: in WillEat_Post.)

### Part 6 round 507, Serve it first

When a bar picks a plate by the diner's taste and purse, a named plate that is past its best (under a quarter of its freshness left and still going off, as the "Named dish past its best" alert counts it) among the plates that suit them is now served before any other, the most faded first, with a "Served in time" note over the diner. The past-its-best alert therefore usually clears itself in opening hours. Requests, booked wishes, regulars' usuals and the like still come first. (SushiBar.cs: FadingNamed, in Serve's choice by taste.)

### Part 6 round 508, Staff eat the stragglers

Whatever the menu says, when the bar is closed up, a named plate in its stock ring with under a tenth of its freshness left (and still going off) is now released by itself and marked a straggler. It is offered to the host: if they are fit, can reach it and are under nine-tenths fed, they are sent to eat it then and there. Eaten by the host or any of the colony's own, a straggler is not written on the scroll as never served ("The last of ..." note instead); one left to rot still is. A message names the plates. (Cooking.cs: CompDish.straggler, saved, stacking and splitting, in PostIngested; SushiBar.cs: Stragglers in ClosedUp, before the menu's release.)

### Part 6 round 509, Blow it out

When the birthday regular finishes their plate at a bar where their candle was lit that day, the candle is blown out
(BlowOut, SushiBar.cs): a puff of smoke, "Blown out!" over them, everyone else seated turns to face them, and each
friend at the counter (opinion of ten or more, or one of the guest's own people) leaves a five-silver coin on the bill,
paid in with the takings. The guest gets OS_BlewOutTheCandle (+3, +5 with one friend, +7 with two or more) and a message.

### Round 510 (leviathan round), the whale's plate, returned
One morning in ten that the plate left at the whale's stool is found gone, it is back instead (PlateReturned in
WhaleTable, SushiBar.cs; `platesReturned` saved, counted in the inspect pane), washed by the sea, set down on the
stool's cell with one of: one or two sea pearls; a shard of the scarred whale's scale (new curio OS_ScarredScale,
300 silver, beauty 8, art ScarredScale.png from SushiBarArt.py scarred_scale); or 4 to 10 of a fish that some other
biome lists as a catch and this map's does not, the best tier of those (FishTiers.FromOtherWaters, Cooking.cs), in a
puddle of water filth. The whale is fed all the same. A message says what came back.
Check: with a whale stool kept, let a plate be left on a pass day; next morning, one time in ten (dev mode helps:
reload the morning) the plate is back with a gift on the stool cell and the message names it; the pane counts it.

### Part 6 round 511, Candles in stock

The birthday candle now needs a candle (OS_BirthdayCandle, art BirthdayCandle.png from SushiBarArt.py birthday_candle):
four are made at a crafting spot from five raw meat or five chemfuel (OS_Make_BirthdayCandles) and kept in the stock
ring. Candle (SushiBar.cs) takes one from the stock when it is first lit for the day; with none in reach, once that day
(noCandleDay, saved): "No candle?" over the guest, a message, OS_NoBirthdayCandle (-3, two days), no candle bonus for
the counter and nothing to blow out. The prep list names a booked birthday with no candle in reach.

### Part 6 round 512, What the card said

The card after a missed birthday is now written by the host (or the colonist with the best Social; CardWriter), and
the sending message quotes it (CardLine): stiff lines under Social 5, a kind card to 9, a fine card from 10, and one the
regular keeps from 15. A fine card is answered in half a day to two days in place of one to three, and the regular who
comes back on it tips half again that visit (BarWorld.cardSocial, cardTipFor, saved; "For the card" note). The writer
learns a little Social.

### Part 6 round 513, Belated candle

A regular who comes back after the bar's card is owed their candle (BarWorld.belated, belatedBar, belatedDay,
belatedLit, saved; set in CardAnswer). Seated at the counter of that bar, a candle is taken from its stock and lit for
them (BelatedCandle from Candle: "A candle, a day late", the glow). When they finish it is blown out as on the day
(BlowOut: the counter turns, friends leave a coin) and the review is a quarter-star better, "laughing about a birthday
candle a day late". No candle in stock: no fuss, no candle. The debt lapses after three days.

### Part 6 round 514, The first diner returns

The bar remembers who ate its first plate (firstDiner, saved; kept as a world pawn via Regulars.Keep, now public). On
each anniversary evening, if alive and not here, they are brought with the visitors (FirstDinerCalled in Anniversary;
firstDinerYear) and a message names them; a colonist first diner is simply noted as here. Their plate that day is a full
star better and goes on the scroll of names as "<dish>, for the bar's first diner, N years on", written in gold in the
Read window (BarWorld.GoldMark; FameScroll.cs). Only bars whose first plate comes after this update remember one.

### Part 6 round 515, Anniversary menu card

On the bar's anniversary each signboard by it chalks "N years" in gold under the price (AnnivYears; BarMap
MapComponentOnGUI), and the fish of the day gives its line up to "since day one: <first dish>" (AnnivDish: the first
dish sold, or the dish of the house for older bars). The bar's inspect pane says the sign is chalked for it.

### Part 6 round 516, The thousandth diner

Whoever eats the plate that reaches one of the bar's marks (100th, 500th, 1000th, 5000th; MarkPlateNext) eats free:
charged only the tip, "The Nth plate!" over them, a message, half a star more on the review. Once the plate is counted
and the milestone letter has raised the room for regulars, a non-colonist who is not one already is made a regular
on the spot (Regulars.Welcome) if there is room, with a message. Feast plates do not take the mark.

### Part 6 round 517, Tally on the counter

A bar past its first mark of plates has a notch cut into the lacquer along its diners' edge, at the left end, one per
mark passed (milestoneTold), turning with the bar (Building_SushiBar.Print with Printer_Plane; art BarTally.png from
SushiBarArt.py bar_tally). Milestone marks the map mesh dirty so a new notch shows at once.

### Part 6 round 518, Refill

A regular pouring the last of their kept bottle buys the next one on that visit if there is sake in the stock: one
bottle taken from the stock and charged with the drink at twice its worth, a message, and the new bottle takes the old
one's place on the shelf, full (Regulars.BottleLeftOf, RefillBottle in BarProgress.cs; in Finished). No sake in stock:
finished as before. A round poured from the bottle still finishes it.

### Part 6 round 519, Dusty bottle

A kept bottle not poured from for fifteen days gathers dust (BarWorld.bottlePoured, bottleWord, saved and kept in step
with the keepers by BottleSync and DropBottle; Regulars.Dusty, Dust from BarTick every 2500 ticks): drawn greyer on the
shelf, ", dusty" in the shelf's pane, and its keeper is sent word (a message). Over three days they are brought to an
open bar with visitors, and coming (or a pour, or a refill) wipes the dust off. Otherwise the bottle is given up to the
house: its pours added to that bar's house cups, with a message. Older bottles count from now.

### Round 520 (leviathan round), the tooth on the net
A whale-mended net now and then (one haul in eight with ten fish or more in it) brings up something of the whale's
(Building_FishingNet.Relic in TakeAll, FishingNet.cs): a whale's tooth, a scrap of scarred hide or a giant barnacle
(OS_WhaleTooth, OS_WhaleHide, OS_WhaleBarnacle in Cooking.xml: minifiable art, beauty 10, 260 silver; art
WhaleTooth/WhaleHide/WhaleBarnacle.png from SushiBarArt.py whale_relics), packed, with a message. Hung within reach
of a bar on the host's side (BarProgress.WhaleRelicBehind), one diner in three with no fading plate to be served first
orders the dish of the house in front of it, "to be brave" (in the choice of dish); the bar's pane names it.
Check: with a whale-mended net (round 490) fishing, haul it until a relic comes up (dev: spawn OS_WhaleTooth); install
it behind a bar's counter, on the host's side; with the house dish in stock, about a third of diners take it with
the note. On the diners' side it does nothing.

### Cloud bar round (13 Dec), the house bottle on the shelf
While a bar within six cells keeps a house bottle (houseCups), a bottle shelf shows it standing at its front:
bigger than the regulars' bottles, clear glass with a paper seal tied with red cord over the stopper, and the
sake drawn to the level of the cups left (a tenth lower with each cup). Three layers (HouseBottleGlass, -Sake,
-Front), drawn by BarMap.DrawHouseBottle; Building_BottleShelf.HouseBar finds the bar.
Files: Source/SushiBar.cs, Source/BottleShelf.cs, Source/AudioGen/cloud/PitArt_SushiBar.py (housebottle),
Textures/OpenSeas/Cooking/HouseBottleGlass.png, HouseBottleSake.png, HouseBottleFront.png

### Cloud bar round (13 Dec), aged for the house
Setting aside a house bottle takes a bottle of aged sake (OS_AgedSake) from the stock before a plain one: fifteen
cups instead of ten, and the five-star diner it is poured for tips a quarter more instead of a fifth. The review,
the bar's and shelf's inspect lines and the gizmo say so, and on the shelf its sake is drawn darker. Saved as
houseAged; reset when the bottle is finished.
Files: Source/SushiBar.cs, Source/BottleShelf.cs

### Cloud bar round (13 Dec), a toast to the cook
When a regular stands the bar a round and the host drinks with them, and the pourer's plate was cooked by the
bar's cook of the month, the round is drunk to the cook: "To the cook!" over the host, the review says so, and
the cook has OS_BarToastedCook (+4 for a day) wherever they are on any map.
Files: Source/SushiBar.cs (Toast), Defs Cooking.xml

### Cloud bar round (13 Dec), toasts remembered
The bar counts the toasts its host drinks with the house (toastsDrunk, saved; the ledger's regulars section shows
it). At the tenth a message says the host is known as "a host who drinks with the house", and the bar's inspect
pane carries the title with their name (toastHost, saved).
Files: Source/SushiBar.cs

### Cloud bar round (13 Dec), a bottle for the host
A magnate who gives five stars (not at a banquet, not a rival) buys the host a bottle one time in seven or so
(15%): twice a bottle's worth on the bill, OS_BarHostBottle (+5 for three days) for the host, "A bottle for the
host!" over them, and the bottle joins the house's own cups (ten more, or a new house bottle if a shelf is in
reach; with no shelf the host keeps it). ErrorOnce 81241005.
Files: Source/SushiBar.cs (BottleForHost), Defs Cooking.xml

### Cloud bar round (13 Dec), thanked next visit
When a diner buys a regular's next bottle in return for a round, the pair is remembered (BarWorld.thanksOwed and
thanksTo, saved). The first time both are seated at one of the colony's bars together, whichever finishes a plate
first: OS_BarThankedForBottle both ways (social, +8 opinion for 30 days), "Thank you!" over the regular, a message,
and a line in the review. The ledger counts bottles thanked for and still to be. ErrorOnce 81241006.
Files: Source/SushiBar.cs (ThankedNextVisit, ReturnRound), Source/BarProgress.cs (BarWorld), Defs Cooking.xml

### Cloud bar round (13 Dec), the rival changes its menu
Every five-star plate of the rival's own style (Rival.StyleBeaten, two off its standing) is also counted
(BarWorld.rivalStyleLost). At ten points the rival gives the style up and takes one of the other three
(rivalStyleShift, added to the style its name gives; from then on Style, StyleBeaten and the ledger use the new
one). A letter says so. For a quadrum the town talks of the colony's bars for the old style: any plate of it, at
any score, is thought a quarter star better ("the stews the town comes here for since The Jade Carp gave it up"),
and the ledger's rival line says how many days are left. A new rival starts afresh. ErrorOnce 81241008.
Files: Source/BarProgress.cs (Rival: MenuChanged, OldStyle; BarWorld), Source/SushiBar.cs (Finished)

### Cloud bar round (13 Dec), the rival's sign
When a feud is won, the rival sends its own signboard with the purse: OS_RivalSign (Building_RivalSign, not
buildable, minified, Beauty 12, 2x1), packed at the bar's interaction cell. It remembers the rival's name, the score
and the bar that won: its label is "sign of The Jade Carp" and its inspect pane says "Taken down from The Jade Carp,
seen off 4 to 1 by the sushi bar." The feud letter mentions it. Art: BarArt_RivalSign.py (Cooking/RivalSign.png,
256x128: dark lacquer, gold brushed name, a carp roundel, a red paper lantern). ErrorOnce 81241010.
Files: Source/RivalSign.cs (new), Source/BarProgress.cs (feud end), Defs Cooking.xml

### Cloud bar round (13 Dec), spying on the rival
While a feud runs and no report is fresh, the bar has a gizmo "Ask a regular to eat at The Jade Carp" (one of the
regulars, by turns): 60 silver lying unforbidden on the map. A letter brings word: the rival's standing to a
decimal and the dish it is pushing (a random OS_Dish_ of its own style). For five days the ledger's rival line
keeps the standing to a decimal and names the regular and the dish, and a five-star plate of that very dish at the
colony's bars takes one point more off the rival (three in all). Saved (BarWorld.spyUntil, spyBy, spyDish).
Files: Source/BarProgress.cs (Rival: Spy, SpyFor, SpyFresh; StyleBeaten, LedgerLine), Source/SushiBar.cs (gizmo)

### Cloud bar round (13 Dec), name over the door
With a cook loyal to the house (BarWorld.loyalCooks) among the colonists, the bar has a gizmo "Name the kitchen"
(a float menu of the loyal cooks; "Rename the kitchen" once named). The bar remembers the name (kitchenOf, saved)
and its inspect pane says "Over the kitchen door: the kitchen of Okoro". Plates that cook made for this bar are a
quarter star better ("from the kitchen of Okoro"; not for banquets or the rival's people), the cook has
OS_KitchenNamed (+5 for ten days), and a cook whose name comes down for another's has OS_KitchenNameTaken (-6 for
ten days). ErrorOnce 81241012.
Files: Source/SushiBar.cs (NameKitchen, KitchenNamed, LoyalCooks; gizmo, inspect, Finished), Defs Cooking.xml

### Cloud bar round (13 Dec), ready for the visit
In the last six hours before an inspection, if the ring has no filth at all and nothing going off (Faults), a quiet
message says the bar is ready for the inspector, once (readyTold, saved; reset when the inspection is held or put
back), and the host has OS_BarReadyForVisit (+3 for a day). ErrorOnce 81241013.
Files: Source/SushiBar.cs (ReadyForVisit, Inspection), Defs Cooking.xml

### Cloud bar round (13 Dec), a rival comes to eat
Eight to eleven days after a feud is won (before the next rival takes notice), the beaten bar's owner comes to eat:
the first outside visitor to finish a plate at any of the colony's bars after that turns out to have been them
(ownerDue, ownerOf, saved; dropped if nobody eats within thirty days). Five stars from them adds "its owner ate here
after, and gave five stars" to their line at the foot of the fame scroll, with a letter, and rivalsPraised doubles
that line's beauty (+3). Fewer stars: a message only. ErrorOnce 81241014.
Files: Source/BarProgress.cs (Rival.OwnerAte, BarWorld fields, feud end), Source/SushiBar.cs (review), Source/FameScroll.cs

### Cloud bar round (13 Dec), asked to stay
On the poached cook's last day (one day before their fifteen are up), if their mood is half or better, a message box
asks whether to keep them for good for 600 silver more (it must be lying unforbidden on the map). Kept: they stay as
one of the colony (OS_BarAskedToStay, +6 for ten days), "Staying!" over them, cooksKept counts. Turned down, or not
enough silver: they go home the next day as before, and say a kind word in town: the best bar's name +2, the
rival's standing -2. Asked once a guest cook (stayAsked, stayRefused, saved). ErrorOnce 81241016.
Files: Source/BarProgress.cs (AskToStay, KeepCook, KindWord, GuestCookTick, PoachBack), Defs Cooking.xml

### Cloud bar round (13 Dec), the cook's old recipe
The poached cook brings the rival's style as it was the day they came (guestStyle, guestFrom). While they work here a
plate of that style they cooked is half a star better ("cooked by Mei the way they do it at The Jade Carp"), and one
a colony cook on the same map made is a quarter better ("learnt from Mei"); that cook has learnt it (taughtCooks,
taughtStyles). Afterwards, for good, a plate of that style by a cook who learnt it is an eighth of a star better; a
guest cook asked to stay keeps their own way at that rate. The ledger's guest cook line names the style. All saved.
ErrorOnce 81241017.
Files: Source/BarProgress.cs (Rival.OldRecipe, Taught, PoachBack, KeepCook, GuestCookLine), Source/SushiBar.cs (review)

### Cloud bar round (13 Dec), the loyal cook vouches
While a cook loyal to the house (paid a bonus twice) is on a bar's map, a colony cook with less Cooking who sends out a
plate there gains 120 more Cooking experience for it (vouchedPlates counts, saved). And the rival's offers go past the
newer cooks: if the best cook on the map is not loyal but a loyal one is there, the offer goes to the loyal cook, who
turns it down as before. The ledger's rival section says who vouches. ErrorOnce 81241020.
Files: Source/BarProgress.cs (Rival.Vouch, LoyalOn, VouchLine, Poach), Source/SushiBar.cs (review, ledger)

### Cloud bar round (13 Dec), the inspector's usual
When the inspector writes their third line on the certificate, the dish they ate becomes their usual (inspectorUsual,
saved), with a message. On inspection day, if that dish is in the bar's stock ring and there is a fault, one is let
go (a stack going off first, else one piece of filth over the three forgiven), which can make a clean bill of it;
usualKept counts. The certificate's inspect text names the usual. ErrorOnce 81241021.
Files: Source/SushiBar.cs (InspectorAte, Inspection), Source/BarCertificate.cs

### Cloud bar round (13 Dec), word from the inspector
When the inspector writes a line on the certificate, they tell the next bar along: for five days (inspectorWordUntil)
diners are called a third sooner, and the first outside diner each day says the inspector sent them and tips 15% more
("sent by the inspector, who had a word with them"). The certificate's inspect text shows the days left and counts
the diners sent (inspectorSentDay, inspectorSent). All saved.
Files: Source/SushiBar.cs (InspectorAte, CallDiners, Finished), Source/BarCertificate.cs

### Cloud bar round (13 Dec), running low
While a catch board's alert is ticked, once a day from 6h the first such board on the map looks over the sides each
bar on the map sets out in its stock ring (condiment set, radish, citron, scallion, matcha, pickles) and names any
down to its last three, bar by bar, in a caution message (lowDay, saved). None at all is not told. Also struck 18, 49
and 50, which were already built (rounds 1662, 1671, 1672). ErrorOnce 81241022.
Files: Source/CatchBoard.cs (RunningLow, TickRare)

### Cloud bar round (13 Dec), season box on the prep list
A "Season box" toggle on the catch board (prepSeason, saved). With it on, every dish bill the prep list writes on a
map with seasons is ticked "fish in season only" as it is written, and the press's message says so and names the
plates that will wait for a fish to come into season: those whose recipe takes fish, with fish of it lying on the
map but none of them allowed now. ErrorOnce 81241024.
Files: Source/CatchBoard.cs (SeasonBox, PrepBill, PrepList, gizmos)

### Cloud bar round (13 Dec), in store on the calendar
On the catch board's season calendar page, in the column of the season the map is in, each fish at its best shows how
many lie on the map (not forbidden) beside its name, "(12 in store)", and those with none are marked "(none in store)"
in orange, so the fishers know what to go for.
Files: Source/CatchBoard.cs (Dialog_CatchBoard.DrawCalendar)

### Cloud bar round (13 Dec), next season's notice
For the last three days of a season the catch board's reading gains a line: "Coming in 2 days, with summer: raw fish
into fashion, and at their best: ..." naming the style about to come into fashion and the fish at their best next
season that are not at their best now (BarProgress.DaysToNextSeason). ErrorOnce 81241025.
Files: Source/BarProgress.cs (DaysToNextSeason), Source/CatchBoard.cs (Lines)

### Cloud bar round (13 Dec), farewell on the board
For the last three days of a season the catch board gains a line: "Last of the season (half a star more on a plate of
one till the season turns): ..." naming each fish now at its best that will not be next season, with how many of each
are in store. Shown beside the next season's notice. No new ErrorOnce; it sits inside the season block's try.
Files: Source/CatchBoard.cs (Lines)

### Cloud bar round (13 Dec), best of the tank
A dish bill's window has a second tick box under "Fish in season only": "Finest fish first". With it on, the bill's
ingredient check passes over any fish below the best grade in stock that the bill would take. That is the best grade
lying unforbidden on the map, allowed by the bill's filter (and in season, if that box is ticked too) and not spoken
for by a waiting diner. It is worked out again every 250 ticks per bill. Legendary fish count; untick them in the
bill's filter to keep them back. finestBills is saved in BarWorld. ErrorOnce 81241028.
Files: Source/SeasonBills.cs, Source/BarProgress.cs (BarWorld fields)

### Cloud bar round (13 Dec), all the firsts
When the first plate of the last fish still waiting for its first this season is served, so that every fish at its
best that season has had one, the colony gets a letter. Every bar on the colony's maps gains a point of reputation,
and the fame scroll gets a line, "Every first of the summer, year 5503 (6 fish)". Each line is worth 2 beauty to the
scroll. The inspect pane counts the lines, and the Read window lists them. Once a season; seasons with fewer than two
such fish do not count. BarWorld.allFirsts is saved. ErrorOnce 81241029.
Files: Source/BarProgress.cs (CheckAllFirsts), Source/SushiBar.cs (after the first of the season), Source/FameScroll.cs

### Cloud bar round (13 Dec), the first is saved
A stack of any fish whose first of the season is still to be served has a button, "Keep for the first plate" (the
fish's own icon). With it on, no bill takes that fish except the mod's own dishes (OS_ recipes), so a colonist's meal
does not use it up. The mark is per fish, season and year, and lapses by itself once the first plate is served.
BarWorld.keptFirst is saved. ErrorOnce 81241032 and 81241033.
Files: Source/SeasonBills.cs (Gizmos_Post on ThingWithComps.GetGizmos; Allowed_Post), Source/BarProgress.cs

### Cloud bar round (13 Dec), kept for next year
A regular whose usual is a dish of a seasonal fish can come back for it. If the usual was set in an earlier year (the
last of the season sets one), and they are served it on the first day of that fish's season, the review gives half a
star more. They also get "kept for next year" (+8 mood for six days), a line in the guest book in their own words, a
"Same as last year" mote and a message. Once a year per regular. When each usual was set is now noted
(BarWorld.usualSince); usuals set before this count as old. usualSince and keptYear are saved. GuestBook.Note writes a
line directly. ErrorOnce 81241034 and 81241035.
Files: Source/SushiBar.cs (KeptForNextYear), Source/BarProgress.cs (Regulars.SetUsual, UsualSince), Source/GuestBook.cs,
Defs Cooking.xml (OS_KeptForNextYear)

### Cloud bar round (13 Dec), the children's fireworks
A child of the colony who watches the fireworks over a bar gets "saw the fireworks!" (+6 mood for four days) in place
of the ordinary "watched the fireworks" (+3, two days), and is noted. At the next day's turn, each noted child still
about gains 3 growth points, and a message says they have talked of nothing else. Growth points are Biotech's age
tracker field, found by name; without it nothing happens. fireworkKids and fireworkKidsDay are saved in BarWorld.
ErrorOnce 81241037 and 81241038.
Files: Source/SushiBar.cs (WatchFireworks), Source/BarProgress.cs (KidSaw, KidsTalk), Defs Cooking.xml
(OS_WatchedFireworksChild)

### Cloud bar round (13 Dec), the festival year
Each festival's fireworks (won at four plates and 4.5 stars) are noted against the year, at any of the colony's bars.
When all four of one year have had fireworks (spring thaw, midsummer, harvest, midwinter), the colony gets a letter.
The bar that set off the fourth gains 5 reputation, and the fame scroll gets "The festival year 5503: fireworks at
all four", worth 3 beauty. The scroll's inspect pane counts these lines and its Read window lists them. festYear,
festMask and festivalYears are saved. ErrorOnce 81241039.
Files: Source/BarProgress.cs (FestivalFireworks), Source/SushiBar.cs (Festival), Source/FameScroll.cs

### Cloud bar round (13 Dec), somebody at the stall
On a festival night, a free apprentice is sent to stand at the festival stall. Free means not covering, awake, not
drafted or downed, not in a mental state, and not on a player-forced job, asleep or dining. They walk to a free cell
beside it and wait there for about half an hour, and are sent again if they wander off. While they are within 3 cells
of the stall, it sells every 20 minutes in place of every half hour, and they learn 25 Social XP per sale.
ErrorOnce 81241040.
Files: Source/SushiBar.cs (StallManned, Festival)

### Cloud bar round (13 Dec), stall on market day
While a trade caravan is on the map, the festival stall sells to its people, festival or not. That's one plate an hour:
the cheapest dish in the bar's stock that is not a grand one, at the bar's plain price, without the festival's quarter.
Only while the bar is open and in its hours, and not on a festival, banquet or wedding night. Nobody is seated or
reviews it. There is a mote at the stall, and the inspect pane counts plates and silver. marketSold and marketSilver
are saved. ErrorOnce 81241041.
Files: Source/SushiBar.cs (MarketStall)

### Cloud bar round (13 Dec), sweets for the children
A visiting child who finishes a plate is given a matcha sweet free, whatever the stars, if there is one in the bar's
reach. They get "given a sweet" (+5 mood for three days) and a mote. The grown-ups of the same party (same lord) who
finish after tip a tenth more ("and their child was given a sweet"). A child never gets the ordinary paid sweet.
Which parties had a sweet is kept for the evening only. sweetsGiven is saved and shown in the inspect pane.
Files: Source/SushiBar.cs (Finished, at the matcha sweets), Defs Cooking.xml (OS_GivenASweet)

### Cloud bar round (13 Dec), a box to take home
A magnate who is given a matcha sweet after their plate also buys a box of six to take away, if six more are in the
bar's reach. Each sweet sells at the same doubled price as the one after the plate, and the review says so. The first
box each season gives the bar a point of reputation, with a message. boxesSold and boxSeason are saved, and the
inspect pane counts the boxes. ErrorOnce 81241043.
Files: Source/SushiBar.cs (SweetBox; Finished, at the matcha sweets)

### Cloud bar round (13 Dec), cold sake in summer
In summer, a bar with an iced ice box (one holding a block of ice) in its reach serves its sake chilled, unless the
sake went over ice for a hot day. The review says "with the sake chilled in the ice box, the summer way", and a
wealthy or magnate diner tips a tenth more for it. chilledSakes is saved and counted in the inspect pane.
ErrorOnce 81241044.
Files: Source/SushiBar.cs (ChilledSake; Finished, at the pour and the tip)

### Cloud bar round (13 Dec), lights on the lanterns

Backlog 37. While a festival night is on, the bar asks every paper lantern within six cells to take the night's colour (FestiveLanterns, from Festival every 250 ticks): the lantern's real glower turns pale green, red, amber or ice blue (Building_BarLantern.Festive and Relight; festiveUntil, festiveKind saved), a soft glow of the same colour breathes over it (BarMap.DrawFestiveLanterns, drawn with the string of festival lights), and it is worth +4 beauty while lit (StatPart_FameScroll, "Lit for the festival"), so the room is finer until closing. The lantern now ticks rarely; at the first rare tick after the festival lets it go it goes back to its own warm light. The first time each night a message counts the lanterns lit. The festival letter says so. ErrorOnce 81241045 and 81241046. Not tested in game.

### Cloud bar round (13 Dec), the cook's cup

Backlog 47. Each day the top cook is collected by their tea before opening (both ways: sent for a cup, or host and cook in one), the bar counts the run (CupStreak; cupStreakName, cupStreak, cupStreakDay, saved). At five days running the cook asks for a cup of their own (cookCup, with a message); a different cook who makes their own run of five takes it over. At every opening after that (CooksCup, from CookTea, once a day at the opening hour) the cook, if on the map, is glad of it when there is tea in the ring (OS_CooksCup, +3 for a day), and the first opening there is none they mind (OS_CooksCupMissed, -2 for a day, with a message), once until the tea is back. ErrorOnce 81241048. Not tested in game.

### Cloud bar round (13 Dec), chalked on the sign

Backlog 75. Every fourth bar tick the bar looks whether a specimen of the day is in store and not yet served with a signboard by it (specimenChalked). While it is, the signboard's chalked price has a star in front of it ("* 24 silver"), and the fish of the day's line in the inspect pane says so. Wealthy guests and magnates are drawn to it: at each tidy of the queue, the first of them who is waiting, not at its head, and has not been moved for it before is brought to the front ("Saw the star on the sign"), so the first to have the specimen is likeliest one of them. ErrorOnce 81241049 and 81241050. Not tested in game.

### Cloud bar round (13 Dec), friends at the door

Backlog 55, in part. A friend of the house (Regulars.HouseFriend, whose tab was waved away) is no longer kept waiting behind strangers: at each tidy of the queue (FriendsFirst, in QueueTidy), a friend with a stranger ahead of them is brought up to stand before the first stranger, behind any regulars and friends already at the front, with a mote ("A friend of the house: waved up the queue"). Once a visit for each (friendWaved). Not done: the stool found for them anywhere in reach when the bar is full, which wants the seating itself changed. ErrorOnce 81241052. Not tested in game.

### Cloud bar round (13 Dec), the one that got away

Backlog 71. When a colonist lands a catch (FisherEye.Catches_Post) and their Animals, the skill fishing goes by here, is 8 or more, there is a chance (4% at 8, half a percent more for every level past it) that they had something far better on the line first and lost it (GotAway.Catch, CatchBoard.cs): a mote ("The one that got away"), a memory (OS_TheOneThatGotAway, +1 for two days: it was this big), and for the rest of the day the catch board carries a NEAR MISS line naming the fisher and what they landed instead. Not saved, as the board's ticks are not. ErrorOnce 81241053 and 81241054. Not tested in game.

### Cloud bar round (13 Dec), teaching the eye

Backlog 72. When a colonist lands a catch with a prize fish in it (FishGrade.Prize or better; FisherEye.TeachEye, from Catches_Post), they gain 600 Animals experience, the skill fishing goes by here (1200 for a legendary), with a mote ("Learned what to look for"); one other colonist within six cells, awake and on their feet, learns a third as much ("Watched it landed"). ErrorOnce 81241056. Not tested in game.

### Cloud bar round (13 Dec), admiring the trophy

Backlog 73. A diner waiting in the queue within six cells and in sight of a mounted trophy board (one within twenty cells of the bar; TrophiesInSight, AdmiresTrophy, in QueueTidy) passes the time looking at it: they wait a third as long again before giving up (TrophyPatience 1.35, not on top of the scroll's half), with a mote the first time each sitting ("Admiring the ..."). At that first look, one in ten asks who caught it: if the colonist named on the board is on the map they are pleased (OS_TrophyAskedAbout, +3 for two days), with a mote and a message, at most once a day for the bar. ErrorOnce 81241057. Not tested in game.

### Cloud bar round (13 Dec), back in an hour

Backlog 91. A bar that is sold out while a cook is at work on its bills at a bench in the ring now says "more coming" under its name instead of "sold out", and the inspect pane says the stock is out but more plates are on the way. While it does, seated diners and those queueing wait half as long again (1.5x) before they give up. When the cook stops and the ring is still empty it goes back to "sold out". In ClosedWhy, PatienceAt and QueueTidy; ErrorOnce 81241058-60. Not tested in game.

### Cloud bar round (13 Dec), the certificate travels

Backlog 17. A certificate now remembers the bar it was first hung by. A gilt one (ten clean bills at home), installed within six cells of a second bar, counts half its home's clean bills there for a season (fifteen days), with a message when it goes up. The bar's CleanBillsCounted (its own bills plus the borrowed half) is what the gilt frame and the inspector's week of warning go by, so a new bar can open with the old one's name. The certificate's text says how many it brings and for how long. Taken home it is only home's again. Fields homeBar, homeBills, carriedTo, carriedUntil (saved); set on installing (SpawnSetup). ErrorOnce 81241074-75. Not tested in game.

### Cloud bar round (13 Dec), the slop pail

Backlog 19. A new 1x1 building, the slop pail (`OS_SlopPail`, 15 steel, Furniture, beauty -3; art `SlopPail.png` and `SlopPailEmpty.png` by `AudioGen/cloud/SlopPailArt.py`), drawn full or empty. Within twelve cells of a sushi bar: Clear the ring tips the food going off in the ring into the pail (a new job, `OS_TipSlop`: fetch the stack, carry it to the pail, tip it in) before anything goes to a stockpile, as far as the pail's room goes (ten nutrition). Whoever closes up does the same with the night's food going off, queued after closing, unasked. Tame animals of the colony that eat meat, within twelve cells, hungry (food under 75%) and able to reach it (a pen's fence counts) walk to the pail and eat from it ("slurp"; a message the first time). The slop sours away by 0.5 a day. Code: `BarSlopPail.cs` (Building_SlopPail, JobDriver_TipSlop); `StaleInRing`, `ClearRing` and `ClosedUp` in `SushiBar.cs`; defs in `Cooking.xml`. ErrorOnce 81241081-84. Not tested in game.

### Cloud bar round (13 Dec), the apprentice's bucket

Backlog 22. With the mop and bucket by an open bar, an apprentice with nothing to do (wandering or waiting, within twenty cells, the colony's, awake, fit, not drafted, not standing in, food and rest over a quarter, able to clean) picks up the mop by themselves, at most once every two hours a bar: a new job, `OS_ApprenticeMop`, walks them to a free spot in the ring and mops for 900 ticks with a progress bar. Every 225 ticks of it each diner sat at the bar and awake (up to three) talks to them: 40 Social experience a diner, and now and then a line floats over a diner ("Missed a bit.", "Put your back into it."). At the end up to three pieces of filth within two cells of the spot are gone. The job stops if the bar shuts or the apprentice has to stand in. The mop and bucket's inspect line says so when the bar has an apprentice. Code: `BarApprenticeMop.cs` (ApprenticeMop, JobDriver_ApprenticeMop), called from `Mop` in `SushiBar.cs`; the JobDef in `Cooking.xml`. ErrorOnce 81241088-89. Not tested in game.

### Cloud bar round (13 Dec), the wedding photograph

Backlog 31. A wedding at the bar that ends under fireworks (four and a half stars and more) now leaves a wedding photograph (`OS_WeddingPhotograph`, beauty 10, worth 60, minifiable; art `WeddingPhotograph.png` by `Source/tools/cesspit-art/art_weddingphoto.py`): a small frame of black lacquer with a gold fillet on a stand, and in it the bar at night with the couple and their families under white and gold fireworks, faded at the edges like an old print. It is set down packed beside the bar with a message, for the colony to place. It stands rather than hangs (no wall mounting). Its inspect text names the couple and the day ("The wedding of A and B, 5th of Aprimay, 5502, under the fireworks."). The couple are the bar's couple when the wedding made them regulars; otherwise the first two guests of one faction still on the map; with no pair, the photograph is "of a couple whose names nobody wrote down". On the couple's anniversary, one of them who eats at the bar with their own photograph in the bar's reach tips a fifth more ("finding their wedding photograph still up by the bar"). Code: `BarWeddingPhoto.cs` (Building_WeddingPhotograph, WeddingPhoto.Leave and Tip), called from the end of the wedding and the anniversary tip in `SushiBar.cs`; the def in `Cooking.xml`. ErrorOnce 81241096-97. Not tested in game.

### Cloud bar round (13 Dec), fireworks to order

Backlog 32. A crate of fireworks (`OS_FireworksCrate`, stack of 5, worth 45, flammable; art `FireworksCrate.png` by `Source/tools/cesspit-art/art_fireworkscrate.py`: a slatted crate packed in straw with paper rockets in red, gold, white and blue standing up in it, a red burst stencilled on its side) is made at the crafting spot (`OS_FireworksCrate_Make`: 10 chemfuel, 5 cloth, 4 wood, 1800 work, Crafting). With one in the bar's reach (`StockRadius`), the fireworks after a festival night (four plates or more) or a successful wedding go up at four stars in place of four and a half, and one crate is used (`CrateForFireworks`, `UseCrate` in `SushiBar.cs`). A night of four and a half stars needs no crate and leaves it in stock. The letter says when it was the bar's own crate; the "no fireworks" message names the crate as the other way; the inspect text says when one is in stock. A wedding whose fireworks came from the crate also leaves its wedding photograph. The festival year counts a crate's fireworks like any other. ErrorOnce 81241106 (festival), 81241107 (wedding). Two new ideas added to the backlog: 301 (the finale) and 302 (a crate gone up). Build: compilation succeeded, 8 warnings. Not tested in game.

### Cloud bar round (13 Dec), a chipped cup

Backlog 40. A tea ceremony made in the jade set (`OS_TeaSet` in the bar's reach) by a host whose Artistic is under 9, or whose mood is under three tenths, may chip a cup (`ChipCup` in `SushiBar.cs`, called in `Finished` with the ceremony). The chance is 4% for each point of Artistic short of 9 (12% at the ceremony's least, Artistic 6), and 20% more in a foul mood. The set drops one quality (never below awful), with a message naming the host and how ("in a temper", or "with a hand not yet steady enough for it"). A legendary set chipped loses its name with its quality. The fame scroll keeps the old entry, and the host takes it hard: `OS_Bar_ChippedNamedSet`, -8 for five days (`Cooking.xml`). Chipped cups are counted (`cupsChipped`, saved) and shown in the inspect pane beside the tea set line. ErrorOnce 81241114. Two new ideas added to the backlog: 303 (mended with gold) and 304 (the steady hand). Build: compilation succeeded, 8 warnings. Not tested in game.

### Cloud bar round (13 Dec), their own cup

Backlog 41. A regular who has been given the tea ceremony (`Regulars.TeaHonoured`) now has a cup of their own in the jade set. On each later visit the host pours them tea from the pot unasked. This happens when tea is in reach, a jade set (`OS_TeaSet`) is in the bar's ring and they have no bottle of their own behind the bar. Ordinary tea comes by the usual chance; this tea always comes, worth what the tea is worth plus half a star (`OwnCupStars`), and the review says it was "poured unasked into their own cup in the jade set" (in `Finished`, `SushiBar.cs`). The regulars' list marks them "(own cup)" after their name (`Regulars.Cards`, `BarProgress.cs`). Cups poured are counted (`ownCups`, saved) and shown in the inspect pane. ErrorOnce 81241117. Two new ideas added to the backlog: 305 (the cup on its hook) and 306 (a cup for the friend). Build: compilation succeeded, 8 warnings. Not tested in game.

### Cloud bar round (13 Dec), tea for the apprentice

Backlog 48. In the hour before opening, after the host's tea break and the day's cook's cup, the apprentice is sent for a third cup if one is in the bar's reach (`ApprenticeTea`, called from `CookTea`, `SushiBar.cs`). Once the tea has them calm (`OS_TeaCalm`), they learn from the host half as fast again for the rest of the day: the Social they take from every plate the host serves goes from 25 to 37.5 (`ApprenticeTeaLearn`, `ApprenticeTaught`). An apprentice who is also the day's top cook drinks the cook's cup once and has both. Not while the apprentice is standing in for the host. A message, an "All ears" note over them, and the apprentice's inspect line says they have had their tea and counts the cups (`apprenticeTeas`). Saved: `apprenticeTeaDay`, `apprenticeTaughtDay`, `apprenticeTeas`, `apprenticeTeaPending`. ErrorOnce 81241123. Also fixed thirteen struck items whose strike read "~~**X**~~" in place of their own names. Two new ideas added: 307 (the apprentice pours) and 308 (a cup left out). Build: compilation succeeded, 8 warnings. Not tested in game.

### Cloud bar round (13 Dec), syrup on the ice

Backlog 53. The shaved ice was a citron cup for plain tastes only. Now there is berry syrup (OS_BerrySyrup), boiled from
ten berries into four jars at the counter, a stove or a campfire, which keeps fifteen days. In summer, with a jar
in the bar's reach beside the ice, the cup goes out red: it is offered to every purse, the well-off too, and it sells
for twice the price; one jar to a cup. The review says it was red with berry syrup, the bar's pane says when the
ice will go out red, and the ledger counts the red cups (syrupCups, saved as osSyrupCups). The rest of the ice is as
before: the temper cooled over a long wait, not at a feast, not for the rival's diner. New art: BerrySyrup.png (a
stoppered jar under a paper cap tied with string, a drip down the side, berries at its foot;
art_berrysyrup.py). ErrorOnce 81241128 (the pane line). New ideas 309 (the syrup of the season) and 310 (the
child's red cup). Not tested in game.

### Cloud bar round (13 Dec), the warming pot

Backlog 51. Before, the sake was warmed only in winter, and only with a campfire or a lit stove in the bar's stock
ring. Now there is a sake warming pot (OS_SakeWarmingPot), a small three-legged iron stand built from 25 steel. It
has a little wood fire in its belly and a copper bowl of hot water on top, the flasks standing in it. With wood in it
and within the stock ring, it warms the sake on any cold day: in winter, or whenever it is under 5 degrees out of
doors, whatever the season (Building_SushiBar.WarmingPot, checked first in HotSake). It burns two logs a day and holds
twelve, and glows a little while it has fuel. Everything hot sake does then applies: waits a quarter shorter, nobody
making a scene, the review. The bar's pane says when it is the pot warming the sake. New art: SakeWarmingPot.png
(art_sakewarmingpot.py). ErrorOnce 81241133. New ideas 311 (the pot for a guest) and 312 (warm stones). Not tested in
game.

### Cloud bar round (13 Dec), the helmet and the ear

The Old Jaw's helmet and the Listener's ear were trophies that did nothing at a bar, the only two of the nine. Now
the helmet in a bar's reach makes every diner think 0.2 stars better of the place, and a critic or a newspaper
reviewer who stands in front of it cannot bring themselves to give less than three stars (weighed after the other
trophies in the review). The Listener's ear carries the music: while the musician plays, diners wait half as
much longer again for it (in MusicPct, so the pane's figure shows it). While nobody plays, the room is so quiet that
diners put their own ears to it and hear the hollow moon: +0.3 stars. Both are named in the review and in the bar's
pane. ErrorOnce 81241135-39. Not tested in game.

### Cloud bar round (13 Dec), the ice seller's bell

Backlog 54. The festival stall stood idle all summer except on festival nights and market days, and shaved ice only went
out after a seated plate. Now, on a summer afternoon (noon to six), with the stall in the yard and a cup of shaved ice
in the bar's reach, the stall rings its bell (the bar's bell sound) and sells a cup to somebody passing, one an hour,
while the bar is open and in its hours (Building_SushiBar.IceBell, from the bar's tick). It sells at the bar's price
for a thing of its worth; with a jar of berry syrup in reach the cup goes out red at twice that, using the jar, as at
the counter (it counts towards syrupCups). Nobody is seated and nobody reviews it. Not on a festival night, at a
banquet or a wedding. A note over the stall says what it took; the pane counts the cups and the silver
(iceBellSold and iceBellSilver, saved as osIceBellSold and osIceBellSilver). ErrorOnce 81241142. New idea 313 (the
ice for the children). Not tested in game.

### Cloud bar round (13 Dec), paid by post

Backlog 58. A regular sent the polite note who did not come in its five days had their tab written off with
everybody else's at the next day's check. Now the note buys ten days more (Regulars.PostDays): the tab is not written
off while the silver may be on its way (Regulars.Posting, checked in BadDebts). If a trade caravan of the regular's
own faction comes to a map with an open bar in that time, the tab is settled from it (Regulars.PostFor, from the
bar's PostTick once an hour): nine tenths of it is paid into the bar, a tenth kept by the trader for the carrying,
and a message says so. The note is then spent. If no trader of theirs comes, the tab is written off as before. The
pane counts tabs paid by post and the silver (postPaid and postSilver, saved as osPostPaid and osPostSilver).
ErrorOnce 81241143. New idea 314 (the trader's letter). Not tested in game.

### Cloud bar round (13 Dec), the friend brings a guest

Backlog 56. A friend of the house (one who offered to make a written-off tab right) was worth a fifth more on their
tips and a line in their reviews, and nothing else. Now, once a season at each bar, when a friend of the house sits
down with somebody new in their party (not a regular, not a critic, not the gold card's own guest), that somebody is
their guest. They are put first in the queue, with a message, and when seated they order whatever the friend's usual
is, if it is in stock ("whatever they're having"). If the guest gives four stars or more they are a regular at once,
without the five stars and the toss of a coin anybody else needs, and their usual is their friend's
(Building_SushiBar.HouseFriendSeated after GoldSeated; HouseGuestDone, called from Regulars where regulars are made).
Not at a banquet. The pane counts the guests who stayed on. Saved: osHouseGuest, osHouseGuestDish,
osHouseGuestSeason, osHouseGuestsWon. ErrorOnce 81241144-45. New idea 315 (the guest's own guest). Not tested in
game.

### Cloud bar round (13 Dec), the runner's news

Backlog 57. The runner who takes a polite note about a tab now comes back with word of the town. Everybody is talking
of one kind of dish: raw fish, something fried, grilled, a stew or a grand dish, weighted 3:2:2:2:1. The next day the
diners who would eat anything (a quarter of them) want that kind, so it really is the likeliest order of the day, and
a plate of it is "just what they wanted" for them. The catch board shows it the day before ("tomorrow everybody wants
...") and on the day. A second note before then replaces the news. Saved on BarWorld as newsTaste and newsDay.
RunnerNews, NewsTaste and NewsLine are in BarProgress.cs; Diners.Taste reads NewsTaste. ErrorOnce 81241146 (the news)
and 81241147 (the board line). Idea 316. Not tested in game.

### Cloud bar round (13 Dec), the slate on the wall

Backlog 59. A tab slate (OS_TabSlate, a chalk slate on a little easel, 20 wood, furniture) within six cells of a bar
chalks up the running tabs by name, largest first; its inspect pane lists the top five (CompTabSlate). A guest who is
not a regular tips 1.15 times as much (SlateTip), not wanting their own name up there. Once an hour the bar looks at the
top name (SlateTick): if the same regular has stood at the top for a whole season, they hear of it and settle the
lot, wherever they are, with a message. Saved on the bar: osSlateTopId, osSlateTopSince, osSlateShamed, osSlateSilver,
osSlateTips; a pane line. Regulars.TopTabs and TabSlateNear in BarProgress.cs. ErrorOnce 81241150 (the tip), 81241151
(the tick), 81241152 (the inspect lines). Idea 317. Not tested in game.

### Cloud bar round (13 Dec), interest waived

Backlog 60. Where tabs carry, the ledger has a button under the reminder to let one regular off a season's interest: the
one whose carried tab has stood longest, the button naming the silver it saves them. For fifteen days (WaiveDays) the
season's interest is not written up on their tab (they stay on the carried list), they come back after two thirds of
their usual gap (Arrive), and at their next visit the review says so, with a quarter star more (ThankWaived, once).
Once a season each. Saved on BarWorld as waiveIds, waiveTill and waiveSay. ErrorOnce 81241153 (the button), 81241154
(the thanks). Idea 318. Not tested in game.

### Cloud bar round (13 Dec), word of the lapsed

Backlog 66. A lapsed regular brought back by the cook's note (CameBack) who gives four stars or more, once the stars are
settled at the end of the visit, tells another lapsed regular about it: the one longest away who has not been written
to is marked curious, as if the cook had written (the cards show "written to"), and comes hungry with the next of
their people, tipping a quarter more, like any written-to regular. One word per return, not saved
(Regulars.WordOfLapsed, cameBackId). ErrorOnce 81241157. Idea 319. Not tested in game.

### Cloud bar round (13 Dec), the card in the hand

Backlog 64. Clicking a regular's row among the ledger's cards opens their card (Dialog_RegularCard). It shows their
best review as stars, their visits and the silver they have spent, both on the tab and in cash. Under that come their
usual, stamps, tab, kept bottle, birthday, when they went on the books and when they are next expected. That last is
worked out from their last visit and how long they stay away at this bar (Regulars.AwayFor, which Arrive now uses as
well); it says "here now", "lapsed" or "the note has gone" where those fit. Each plate a regular eats is noted after
the review (Regulars.CardNote; saved in BarWorld.card*). A new visit is a plate more than half a day after the last.
Cards of those no longer regulars are thrown away. Regulars from before this have "before the bar kept cards" and
start counting at their next plate. ErrorOnce 81241158/59. Idea 320. Not tested in game.

### Cloud bar round (13 Dec), the leviathan moriawase

A board of three leviathans (OS_Dish_Signature_Moriawase), made at either sushi counter by a cook of Cooking 12 from
a quarter of any leviathan's meat in each of three portions. The board keeps which meats went into it
(CompIngredients), and a board of three different leviathans is the real thing. Whoever eats it gets a taste of
each leviathan on it: the gift of that leviathan's raw dish, cut to a quarter of a day. A gift of that kind already
running is left alone, and the single dishes' own messages are held back. They also get a memory scaled by how many
leviathans there were (+4, +7 or +10 for a day and a half). At a bar, Serve notes the board's leviathans for the diner
and the review gives 0.35 stars for each, naming them. The first board of three a bar serves raises its name by 6,
and the Steeple Crab's bell rings once for each leviathan on it. A diner asks for it only once three leviathans have
been slain. Texture: art_moriawase.py. ErrorOnce 81241162-64. Idea 321. Not tested in game.

### Cloud bar round (13 Dec), the board in order

What was wrong: the leviathan moriawase named its leviathans in whatever order the cook had happened to pick up the meat, and nothing about the board remembered which of them had fallen first.

What is there now:
- Each leviathan's record keeps the tick it was first slain (`firstSlainTick`, saved; -1 for one slain before this was kept).
- The board's review and the message when it is eaten name its leviathans in the order they fell: older kills of unknown date first, in the usual order, then by date.
- A regular served a board of two leviathans or more knows the story and asks for it laid out so: a quarter star more (`OrderStars`), and the review says which fell first.

Builds clean. Not tested in game.

### Cloud bar round (13 Dec), leviathan bushi

What was wrong: leviathan meat rots like any other, and a leviathan comes up rarely, so most of the year the bar had nothing of one to show.

What is there now:
- `OS_PitLeviathanBushi`: any leviathan, filleted, simmered, smoked and left to bloom until it is hard as wood. It keeps all year (no rot; it deteriorates slowly if left outside).
- `OS_PitMake_LeviathanBushi` at the sushi counter: half a portion of any leviathan makes ten blocks. Cooking 10, 4000 work. The block keeps which leviathan it was (CompIngredients).
- At the bar (PitLeviathanDishes.Shave, in Finished beside the honey): a block in the stock ring is shaved over a plate, one block a plate, never over a leviathan's own dish, the moriawase or a feast. Worth 0.2 stars (`BushiStars`), and the review names the leviathan.
- Texture Cooking/LeviathanBushi.png (art_bushi.py). ErrorOnce 81241169.

Builds clean. Not tested in game.

### Cloud bar round (13 Dec), bushi of the year

Was: leviathan bushi shaved over a plate was the same whichever year its leviathan fell.
Now: bushi shaved while any leviathan on its board was slain within the year is the year's bushi, chalked up on the menu stand, a quarter star more (PitLeviathanDishes.OfTheYear, inside Shave). A leviathan slain in more than one year (first slaying over a year before its last) gets the diner's verdict on which year's was better, seeded on the slaying so it holds steady. Backlog 323 struck; idea 324 added.

### Cloud bar round (13 Dec), the steady hand

Was: a host could chip the jade set at any ceremony for ever, however many they had made cleanly.
Now: every ceremony in the jade set counts toward the host's run (SushiBar.cs SteadyCount, in ChipCup), and a chipped cup starts it again. At fifty running the host has a steady hand for good: ChipCup never chips for them again, a message says so, and the inspect pane names the steady hands on the map. Runs and steady hands saved per bar (osSteadyIds, osSteadyRuns, osSteadyHands). Backlog 304 struck; idea 325 added.

### Cloud bar round (13 Dec), leviathan hirezake

Was: hot sake was hot sake, and nothing of a leviathan went into a cup.
Now: toasted leviathan fins (OS_PitLeviathanFin; OS_PitMake_LeviathanFin at the sushi counter, a quarter portion of any of the nine leviathans makes eight, Cooking 8; they keep, no rot) are dropped into the cup when either bar pours sake warmed at the fire: the cup lidded, the fumes lit with a match and burned off blue, half a star more (PitLeviathanDishes.Hirezake, hooked in the hot-sake branch of Finished), one fin a cup, the review naming the leviathan (CompIngredients). Texture Cooking/LeviathanFin.png (art_leviathanfin.py). Idea 326 added.

### Cloud bar round (13 Dec), the bushi plane

Was: leviathan bushi was shaved one block a plate, and the bar had nothing better to shave it with than a knife.
Now: a bushi plane (OS_PitBushiPlane) can be made at either smithy (OS_PitMake_BushiPlane: 25 steel, 8 wood and a tenth of a portion of any of the nine leviathans for the bone of its knob and sole; Crafting 6, Smithing). Kept in the stock ring with the bushi, it means a block lasts two plates instead of one (PitLeviathanDishes.Shave counts the plates per bar; the count is not saved, so a reload costs at most one flake). The review says the bushi was planed paper-thin, and the diner takes OS_PitThought_BushiCurl (+2, a day; ErrorOnce 81241180). Texture Cooking/BushiPlane.png (art_bushiplane.py). Backlog 324 struck; idea 327 added.

### Cloud bar round (13 Dec), the fin re-steeped

Was: a hirezake fin went into one cup and was thrown away after it.
Now: four diners in ten given hirezake ask for tsugizake, the cup topped up hot over the same fin (PitLeviathanDishes.Hirezake, which now takes the diner; Building_SushiBar.Tsugizake). It pours another sake from the stock ring, paid at half a snack sake's price (its market value), with a quarter star more and a mote over the diner. It does nothing if there is no sake in reach or the diner won't drink it. ErrorOnce 81241183. Backlog 326 struck; idea 328 added.

### Cloud bar round (13 Dec), the steady hand's cup

Was: a steady hand only kept the host from chipping a cup; the apprentice learned nothing from it.
Now: at a ceremony in the jade set made by a host with a steady hand, an apprentice within twelve cells of the bar who has not a steady hand of their own pours, and the host takes the shaking cup out of their hands and finishes it (SushiBar.ShowPour, after ChipCup). The ceremony counts twice toward the apprentice's own run (SteadyCount), they learn Artistic (+150), and they remember being shown (OS_Bar_ShownThePour, +3, a day). The review says so, and the inspect pane counts the pours shown (poursShown, saved as osPoursShown). ErrorOnce 81241186. Backlog 325 struck; idea 329 added.

### Cloud bar round (13 Dec), the bones of the board

Was: the stick cards of a leviathan moriawase went out with the plate.
Now: every moriawase a bar serves is counted (Building_SushiBar.boardsServed, saved as osBoardsServed, in PitLeviathanDishes.PlatterReview). At 25 boards the stick cards fill a jar (OS_PitBoardJar), which is put down by the bar with a message. Kept in the stock ring, the jar is something a curious guest asks to see: one diner in five, not at a feast, is shown it, a quarter star more, and the review counts the cards (PitLeviathanDishes.Jar). The festival stall half of the idea is not done. Texture Cooking/BoardJar.png (art_boardjar.py). ErrorOnce 81241187, 81241188. Backlog 322 struck (in part); idea 330 added.

### Cloud bar round (13 Dec), the plane passed down

Was: a bushi plane was the same in any hand, however long it had been drawn and by whom.
Now: the plane keeps count (CompBushiPlane, PitBushiPlane.cs, saved on the plane as osPlaneTotal, osPlaneHands, osPlaneNames, osPlaneTold) of every plate shaved with it and of whose hand drew it: the bar's host when the plate went out. At 100 plates it is worn to the hand of whoever drew it most, with a message, and again if that changes. In that cook's hand it shaves a quarter star better (PitLeviathanDishes.Hand, from Shave); in anyone else's the review says whose plane it was. The inspect pane shows the count, then whose hand it is worn to. ErrorOnce 81241191. Backlog 327 struck; idea 331 added.

### Cloud bar round (13 Dec), the fin saved for a friend

Was: a leviathan fin went into one cup and was done with, whoever was or was not at the bar that night.
Now: a regular poured hirezake who does not take tsugizake may, one time in two, fish the fin out and ask for it to be kept back dry for a friend who is not there that night (a regular or a colonist, opinion 20 or more each way, not within twelve cells of the bar, no fin already waiting). The bar keeps it, saved (Building_SushiBar.keptFins, osKeptFins, class KeptFin in PitKeptFin.cs), for three days and six fins at most. The next time that friend is poured hot sake at the bar, the fin goes into their cup whether or not there is a fin in stock: hirezake's stars and half a star more, the review naming who kept it back and what leviathan it was, and a memory each (OS_PitThought_FinKeptForMe +3, OS_PitThought_FinPassedOn +2). ErrorOnce 81241194, 81241195. Backlog 328 struck; idea 332 added.

### Cloud bar round (13 Dec), the jar at the festival

Was: the jar of stick cards (the bones of the board) was only something a curious diner was shown at the bar; the festival half of the idea was not done.
Now: kept in the stock ring on a festival night, the jar is set out on the stall. When the night is over, if the stall sold anything, the passers-by who stopped read the cards (as many as bought, up to the number of boards), and the bar's name rises 1.5 more on a night of fireworks, 0.75 on a night without, with a message (PitLeviathanDishes.JarAtFestival, from the end of SushiBar.Festival). ErrorOnce 81241198. Backlog 330 struck (and with it the rest of 322); idea 333 added.

### Cloud bar round (13 Dec), the plane left to the apprentice

Was: a bushi plane worn to a cook's hand stayed theirs after they died or left, and nobody else could ever shave as well with it.
Now: the plane remembers the cook it is worn to (saved, osPlaneHand). When that cook has died or left the colony, the next plate shaved with it passes it to the bar's apprentice, if there is one: everyone else's count is wiped, and the plane is set fifty plates short of worn, so it wears to the new hand in fifty plates, not a hundred (CompBushiPlane.PassOn, HeirPlates). A message says so. The first plate shaved after is reviewed in the old cook's name and shaves a quarter star better, as if in the old hand (TakeHeirFrom, osPlaneHeirFrom). Backlog 331 struck; idea 334 added.

### Cloud bar round (13 Dec), the fin that went round

Backlog 332. A fin kept back for a friend (328) who never came within three days, or died, was simply thrown out. Now it
goes back to the one who kept it, dry and curled with a note from the host, and waits three days more
(PitKeptFin.cs: KeptFin.back, saved). The next time they are poured hot sake at that bar
(PitLeviathanDishes.FinWentRound, from Hirezake) they give it to a stranger at the counter: somebody within twelve cells
they neither like nor dislike much, no kin or lover, a visitor before a colonist. The stranger has it in their cup, the
two take a social memory of each other (OS_PitThought_FinFromStranger, +8 opinion for 20 days) and the evening is a
quarter star better. With nobody at the bar to give it to they pocket it. ErrorOnce 81241199. Not tested in the game.

### Cloud bar round (13 Dec), a card for the jar

Backlog 333. The bar now remembers who it has served a leviathan moriawase (Building_SushiBar.boardEaters, saved, the
last forty; PitCardInJar.cs), since every name goes on the board's stick card. When the jar of stick cards stands on the
festival stall (330), each visitor on the map who once ate a board there may find their own name on a card (one in two,
two at most a night), and the festival message names them. The next plate such a visitor is served at that bar within
half a day has a seat kept for them and half a star more (PitLeviathanDishes.FoundName, from the review). ErrorOnce
81241202, 81241203. Not tested in the game.

### Cloud bar round (13 Dec), the plane's own name

Backlog 334. The bushi plane now counts how often it has passed on to an apprentice (CompBushiPlane.passes, saved). Once
it has passed twice, the third cook it wears to chalks a name on its side (one of twelve, the same for the same plane,
saved), with a message; the inspect string and the reviews call it by name. When a named plane is drawn by its own hand,
one plate in ten, a visiting cook at the bar (not of the colony, Cooking 6 or better, within fifteen cells, once each)
asks to try it: the bar's name rises a point and the visitor takes a social memory of the cook
(OS_PitThought_TriedThePlane, +10 opinion for 30 days), with a message (PitLeviathanDishes.Visitor). ErrorOnce 81241206.
Not tested in the game.

### Cloud bar round (13 Dec), the cup handed on

Backlog 329. An apprentice shown the pour by a steady host (325) is now remembered with the name of who showed them
(Building_SushiBar.shownIds/shownBy, saved; BarHandedCup.cs). When they reach a steady hand of their own (SteadyCount),
the host who showed them gives them a cup from the jade set to keep, with a message; it hangs by the set with their name
(cupNames, saved, listed in the inspect pane). The first ceremony they then make in the jade set as host (firstAlone,
saved) is worth half a star more, the review saying they poured into their own cup first, for luck. ErrorOnce 81241207.
Not tested in the game.

### Cloud bar round (13 Dec), the fin's own cup

Backlog 335. Each bar now remembers who has had a kept fin in their cup (328, finGot) and who has given their own on to a
stranger (332, finGave), saved. The evening a diner completes both, the host lacquers a lidded sake cup for them and puts
it on the shelf with their name (finCupIds/finCupNames, saved; listed in the inspect pane). From then on every hirezake
poured for them at that bar, from a kept fin or the stock ring, goes into that cup: a quarter star more, and the review
says so (PitFinCup.cs). ErrorOnce 81241210. Not tested in the game.

### Cloud bar round (13 Dec), two cups, one fin

Backlog 339. A diver poured hirezake into their own cup (335) while another with a cup of their own at that bar is at
the counter may, one time in two and once a day at a bar, have the burned fin lifted into the other's cup for a second
pour: a quarter star more, and the two think better of each other (OS_PitThought_TwoCupsOneFin, social +10, 30 days;
PitFinCup.Share). Not tested in the game.

### Cloud bar round (13 Dec), Pele's tears on the counter

Backlog 337. Taking apart Pele's tears on the lava field (or their night twin) now gives 2 to 5 OS_PeleTears, a new
item: black glass drops that glow faintly ember-red (CompGlower, radius 2.5). A bar with some in its reach has a dish
of them on the counter: from 18:00 to 06:00 the review mentions it, and one diner in two asks about it and is told the
story, a quarter star more (PitPeleTears.cs; in Finished after the scroll). The inspect pane says so. ErrorOnce
81241217. Not tested in the game.

### Cloud bar round (13 Dec), the cup that waits

Backlog 338. A diner with their own lacquered hirezake cup (335) who dies, or is gone from every list of the living
the game keeps: on the first evening after (19:00-22:00, the bar open) the host fills the cup, sets it on the counter
by an empty stool with the lid off and a fin in it, and lights it. Everyone humanlike at the counter (within 12 cells,
not hostile) takes OS_PitThought_CupThatWaits (-3, three days); a message tells it; the cup goes on the shelf turned
down, never used again (finCupDone, saved osFinCupDone, shown in the inspect pane). One cup an evening across the
colony's bars. PitFinCup.Waits, from BarWorld's tick every thousand ticks. ErrorOnce 81241221. Not tested in
the game.

### Cloud bar round (13 Dec), spicule glass

Backlog 340. Taking apart a spicule drift in the sponge cathedral (or its night twin) gives 3-6 OS_Spicules, a new item
(a bundle of glass needles). Twelve of them make OS_SpiculeGlasses at a fueled or electric smithy (Crafting 4, 1500
work): a pair of little sake glasses, fibres running up through the glass. A bar with some in its reach pours its cold
sake into them (sake over ice, or chilled in the ice box): a quarter star more, and the review says they rang when
tapped and the glass was grown, not blown. The inspect pane says so. PitSpiculeGlass.cs, from Finished. ErrorOnce
81241223. Not tested in the game.

### Cloud bar round (13 Dec), the ash glaze

Backlog 336. Taking apart an ash drift on the lava field (or its night twin) gives 2-4 OS_PitAsh, a new item (a bag of
ash). Ten bags make OS_AshGlaze at a crafting spot (Crafting 4, 800 work), a jar of celadon glaze. At a tea ceremony in
the jade set (after ChipCup), with a jar in the bar's reach and the set not yet glazed, the host glazes the cups: the
set rises a quality (not past legendary), one jar is used, a message. A glazed set stays glazed (glazedSets, saved
osGlazedSets, by thing id), and each ceremony in it after says the green came from the pit's lava field.
PitAshGlaze.cs. ErrorOnce 81241226. Not tested in the game.

### Cloud bar round (13 Dec), mended with gold

Backlog 303. A chipped cup in the jade set is remembered with the quality the set fell from (chipSetIds, chipSetWas,
saved, by thing id; the best of it if chipped twice). At the next ceremony in that set, before the pour, a host of
Artistic 8 or more with 5 gold in the bar's reach mends it with lacquer and gold: the gold is used, the set has its
quality back (and a legendary set its name, which is always the same for the set), a message, a little Artistic. A
mended set (mendedSets, saved) says so at every ceremony after, and a legendary one mended is worth half a star more,
the gold seam in the review. Done at the bar before the pour, as the ash glaze is, not as a crafting job. Inspect
line. BarGoldMend.cs. ErrorOnce 81241227. Not tested in the game.

### Cloud bar round (13 Dec), the slayer at the counter

Backlog 341. When a cesspit leviathan is slain, the colonist on that layer whose attack at it was the latest (within
2500 ticks) is remembered as its slayer, by id and name, on its record (slayerId, slayerName, saved). When a dish of
that leviathan is served at either sushi bar and its slayer is up and about within 8 cells of the bar, the diner asks
how it was done and the slayer tells them: half a star more, the review says so, the slayer remembers telling it
(OS_Bar_ToldTheSlaying, +3, a day) and learns a little Social. The first time each slayer tells it, a message
(slayerTold, saved). PitSlayer.cs. ErrorOnce 81241232, 81241233. Not tested in the game.

### Cloud bar round (13 Dec), the slayer's toast

Backlog 342. On the day a year (or two, or more) from a leviathan's first slaying, the pit bar drinks to whoever slew
it: every diner served there that day is a little happier with the evening (0.3 star) and the review says so. The first
time on each such day, the bar's name rises a point, the slayer (if on the bar's map) remembers it (OS_Bar_SlayersToast,
+5, two days), and a message; the day is kept in PitLeviathans.barServed. The slayer is named if known; one slain before
slayers were kept is drunk to as "the divers who slew it". PitSlayer.Toast. ErrorOnce 81241236. Not tested in the game.

### Cloud bar round (13 Dec), a hunter of the deep

Backlog 343. Every slaying's slayer is now kept (PitLeviathans.hunts, "colonist id:leviathan", saved); a colonist who
has slain two different leviathans is a hunter of the deep, and a message says so the day they become one. At either
bar, a dish reviewed with a hunter up and about within ten cells: the diners stood up when they came in (a quarter star,
and the review says so); the first time each day at each bar the hunter remembers it (OS_Bar_StoodFor, +4, a day) and
the bar's name rises half a point. A trader on the bar's map while a hunter is on it asks after them by name, once per
trader (OS_Bar_AskedAfter, +3, two days, and a message). PitSlayer.Hunter, Kills, Asked. ErrorOnce 81241237. Not tested
in the game.

### Cloud bar round (13 Dec), the place laid

Backlog 344. When a leviathan's slayer has died (found among the dead world pawns or the corpses on any map), the next
dish of that leviathan reviewed at the pit bar comes with a place laid beside it at the counter, a plate and a cup and
the stool pulled out: 0.4 star, and the review says so; every person within twelve cells of the bar remembers it
(OS_Bar_PlaceLaid, +3, a day), and a message. Once for each slayer: PitLeviathanRecord.placeLaid, saved, and cleared
when a new slayer is recorded. PitSlayer.PlaceLaid and DeadNow. ErrorOnce 81241242. Not tested in the game.

### Cloud bar round (13 Dec), the story bought

Backlog 345. When a slayer tells how it was done at the counter (backlog 341), a trader of another faction, not hostile,
within twelve cells of the bar buys the story to tell at other fires: 60 to 120 silver at the slayer's feet, the
leviathan heard of in that faction's settlements (five goodwill with it), and a message. Once for each trader
("Story:trader id" in PitLeviathans.barServed). PitSlayer.Bought, from PitSlayer.Review (ErrorOnce 81241232). Not tested
in the game.

### Cloud bar round (13 Dec), the eye in brine

Backlog 346. The first time each cesspit leviathan is slain, one of its eyes is put up in a jar of brine where it fell (OS_PitLeviathanEyeJar, a PitEyeJar that keeps the leviathan's name, so it reads "eye of the Lantern Thief in brine"), with a message to keep it by the pit bar. At the pit bar between 20h and 5h, with the jar in the bar's reach, a diner notices it turn to follow the host (0.3): diners of a hard nature (psychopath, bloodlust, steadfast or iron-willed) are thrilled, +0.2 stars and OS_Bar_EyeThrilled (+3); soft ones (nervous, volatile, kind, wimp) are unsettled, -0.1 and OS_Bar_EyeUnsettled (-3); anyone else goes by their id, so a diner always takes it the same way. PitEyeInBrine.cs; art_eyejar.py; ErrorOnce 81241247 (PitLeviathans.cs), 81241248 (SushiBar.cs). Not tested in game.

### Cloud bar round (13 Dec), the bowl of the deep

Backlog 348. OS_PitMake_DeepBowl at the pit counter: three helpings of leviathan (0.1 each, any of the nine), work 6000, Cooking 10, make six OS_PitDeepBowl (with CompIngredients). At the pit bar only, not at a feast, with a bowl in reach a diner is brought one (0.4) and it is used up. If three or more different leviathans went in, it is the bowl of the deep: +0.6 stars, and OS_PitDeepBowlWarmth for a day (pain x0.7, ComfyTemperatureMin -10, MentalBreakThreshold -0.04), with a message the first time. With fewer it is only a good stock: +0.15, and the review says it wants three. The review names the leviathans in the order they fell. PitDeepBowl.cs; art_deepbowl.py; ErrorOnce 81241253 (SushiBar.cs). Not tested in game.

### Cloud bar round (13 Dec), the pot for a guest

Backlog 311. On a freezing evening (outdoors below 0) with the warming pot lit in a bar's reach, the first regular served there that evening came in cold: they are sat nearest the pot and given the first flask, +0.25 stars, the review says so, and OS_Bar_PotForAGuest (+3, two days). Once an evening per bar, at either bar, not at a feast; not saved. BarPotForGuest.cs; ErrorOnce 81241254 (SushiBar.cs). Not tested in game.

### Cloud bar round (13 Dec), warm stones

- **312, warm stones** (BarWarmStones.cs; hooked into the room's warmth in SushiBar.cs beside the brazier, ErrorOnce 81241257). On a cold evening (17:00 to 05:00) with the warming pot lit in reach, the first diner seated out of doors who would feel the cold has the host heat stones in the pot and wrap them for the outdoor seats: two of the pot's own fuel, once an evening a bar, and a message. For the rest of the evening no outdoor diner minds the cold ("warm on hot stones wrapped in cloth"). A pot with under two fuel cannot spare them. Not saved. Not tested in game.

### Cloud bar round (13 Dec), the ice for the children

- **313, the ice for the children** (BarIceForChildren.cs; hooked into the ice seller's bell in SushiBar.cs, ErrorOnce 81241262). When the festival stall's bell would ring on a summer afternoon, if guests' children (a party's, DevelopmentalStage.Child) are within 25 cells of the stall, the bell rings for them first: a cup of shaved ice each, free (up to four, as many as are in reach), joy +0.2 for each child, reputation +1.5, and a message. Nothing is sold that hour. Once a season per bar. Not saved. Not tested in game.

### Cloud bar round (13 Dec), the night of the deep

- **347, the night of the deep** (BarNightOfTheDeep.cs; hooks in PitLeviathans.cs at the slaying, ErrorOnce 81241265, in Building_SushiBar.Hours, and in the review after the slayer's toast, ErrorOnce 81241266). At a slaying, every colonist up on that layer is remembered as having been there ("Deep:..." keys in PitLeviathans.barServed, let go after three days). The pit bar keeps its doors open past closing until 03:00 the night after (not saved). One of those divers reviewed at the pit bar within a day gets the best seat and the first plate: +0.5 stars, OS_Bar_NightOfTheDeep +4 for a day, and +0.5 to the bar's name for each diver, once each; a message for the first. The toast and the bar's fame that night were already PitLeviathanDishes.Abroad. Not tested in game.

### Cloud bar round (14 Dec), the hall of the deep

- **349, the hall of the deep** (BarHallOfTheDeep.cs; in the review before the Old Jaw's helmet, ErrorOnce 81241271, and in the bar's text, 81241272). Three or more of the nine leviathans' trophies in one bar's reach make a hall of the deep: +0.3 stars for every diner, +0.1 for each past three (+0.9 with all nine), and the review counts them. The first time a bar shows each new number from three up, its name rises by 1 ("Hall:<bar>:<n>" in PitLeviathans.barServed); all nine, the whole deep, raises it by 3 more, once. A message each time. Not tested in game.

### Cloud bar round (14 Dec), the trophy's night

- **350, the trophy's night** (BarTrophyNight.cs; in the review after the slayer at the counter, ErrorOnce 81241273). A year to the day after a leviathan was first slain (firstSlainTick), and every year after, a bar with its trophy in reach keeps the night: that leviathan's dishes +0.5 stars and the review says how many years; the first served there that day raises the bar's name by 1 with a message ("Anniv:<bar>:<leviathan>:<year>"). Its slayer reviewed there that day is stood a drink by everyone: +0.5 stars, joy +0.3, OS_Bar_StoodADrink +5 for a day, a message, once. The half-price part of the idea was left out (the bar has no per-dish price hook that is safe to touch). Not tested in game.

### Cloud bar round (14 Dec), named on the board

- **352, named on the board** (BarNamedDish.cs; in the review after the trophy's night, ErrorOnce 81241278). The first time a leviathan's slayer is reviewed at a bar eating one of its dishes, the board names the dish after them ("Named:<bar>:<leviathan>:<name>" in barServed): OS_Bar_DishNamedForMe +4 for two days, the bar's name +1, a message. Ever after every diner served that leviathan's dishes there reads the name: +0.2 stars, and the review calls the dish by it. The cook's Cooking 15 and the free meal were left out (no cook is known at review time, and no safe price hook). Not tested in game.

### Cloud bar round (14 Dec), the leviathan stock

Backlog 351. The pit bar's leviathan stock (OS_PitDeepBowl, from backlog 348) already remembered whose bones went into it. Now any bowl of it served at the pit bar counts as a dish of each of those leviathans for the bar's first-serving fame: for each one the bar has never served before, its name rises by FirstFame (4), once, under the same "<bar id>:<leviathan>" key the leviathans' own dishes use. So a dish of that leviathan served later gives no first fame again, and a stock served after its dish gives none. One message names them all, and the review adds "and it was the first taste of ... this bar has given anyone, if only in a stock". ErrorOnce 81241283. Not a new ingredient and not a soup at any bar, as first written: the bowl of the deep already was that stock, at the pit bar only.

### Cloud bar round (14 Dec), the stock carried up

Backlog 353 (PitDeepBowl.cs). A bowl of the pit bar's leviathan stock carried up out of the cesspit and put in reach of any other sushi bar is served there too, with the same chance (0.4) as at the pit bar: half the stars (Up 0.5; 0.3 for the full bowl of the deep, 0.075 for a thin stock), the warmth hediff the same, and the review says it was "carried up out of the pit to be served here". The first taste of each leviathan in it counts at that bar as well (backlog 351). The first time, a message: the diners at that counter want to know where it came from. The pit bar's own first-bowl message is kept for the pit bar. No new ErrorOnce (the call in SushiBar.cs keeps 81241253). Not tested in game.

### Cloud bar round (14 Dec), the slayer's bowl

Backlog 355 (PitDeepBowl.cs). A diner served any bowl of the leviathan stock, at any bar, who struck the last blow on one of the leviathans whose bones went into it (PitLeviathanRecord.slayerId) tastes which fat is theirs: a quarter star more (SlayerStars, not halved off the pit bar, on top of the full or thin stock), a line in the review naming the leviathan, and OS_Bar_SlayersBowl (+4, a day). Slayer of two in one bowl: both named, the same quarter star. The first time, a message. ErrorOnce 81241290. Not tested in game.

### Cloud bar round (14 Dec), the two of them together

Backlog 319 (Regulars.Together in BarProgress.cs; BarWorld.toldPairs, saved; the call in SushiBar.cs after the lapsed regulars' return). WORD OF THE LAPSED now remembers who told whom ("told id:teller id"). When the told regular is next served, if the one who told them is on the same map, alive and about, they take the stool beside them: half a star (TogetherStars), "on the stool beside <teller>, who had told them to come"; and the teller, served at any bar the same day, gets the same half star once, "on the stool beside <told>, whom they had told about the place". The pair is forgotten when the told one next eats, together or not. The first time, a message. Not at a feast. ErrorOnce 81241295. Not tested in game.

### Cloud bar round (14 Dec), the stock pot that never empties

Backlog 358 (PitDeepBowl.Pot; PitLeviathans.masterStock, saved). Whenever a bowl of the leviathan stock is served, the bones of each leviathan in it go into the pit counter's master stock, once each, in order; every bowl after that remembers all of them, so a bowl made from one leviathan counts every leviathan in the pot for the bowl of the deep (three), the first tastes and the slayer's bowl. A message when new bones go in (once the pot holds more than one). From five, every bowl is the legendary stock: LegendStars (0.3) more, halved when carried up, and the review says how many leviathans deep it is; the first time, a message. ErrorOnce 81241300. Not tested in game.

### Cloud bar round (14 Dec), the patient's bowl

Backlog 356 (PitPatientsBowl.cs: a MapComponent every 2500 ticks, and JobDriver_CarryDeepBowl; OS_CarryDeepBowl, OS_PitPatientsBowl, OS_PitThought_PatientsBowl in CesspitLeviathans.xml; PitDeepBowl.Remembers). A bowl of the deep within 16 cells of a sickbed is carried to a colonist lying in it who needs medical rest, by a free colonist who does doctoring, the way the fish stock is (Broth.cs). They hold it while the patient drinks (300 ticks). For a day the patient's injuries heal faster (x1.25), with a social memory of who brought it (+5 mood, +8 opinion) and Medicine 80 for the carrier. If the bowl remembers three leviathans (the master stock counts), the patient has the warmth of the bowl of the deep too. Once a day each (not while the healing lasts); nobody to carry it, nothing happens. The first time, a message. ErrorOnce 81241305/06. Not tested in game.

### Cloud bar round (14 Dec), the Zodiac Ray's dishes

The first summoned leviathan's dishes, made to be eaten before her fight the way a potion is before a boss (PitLeviathanDishes.RayAte, StarRead, Chart; CesspitLeviathans.xml). Zodiac hoshi-zukuri (raw, at either sushi counter): slices laid out on black slate in her constellation. It gives OS_PitStarRead for a day: her stars do half as much damage and stun half as long (in ZodiacRay.EveryTick), and research +0.15. Comet kushiyaki (counter or stove): her wing edge on one long skewer. It gives OS_PitCometFoot for a day, move speed +0.4. Both count as hers, and the hoshi-zukuri is her taste on the moriawase. Her star chart by the counter is worth +0.4 stars after dark, when the diners pick out its constellations, and +0.15 by day. It counts for the hall of the deep (whose texts now give the number of trophies, not "nine") and for the trophy's night. ErrorOnce 81241310/11. Not tested in game.

### Cloud bar round (14 Dec), the Other's dishes

The second summoned leviathan's dishes, like the Zodiac Ray's taken before its fight (PitLeviathanDishes.OtherAte, Unreflected, OtherFace; CesspitLeviathans.xml). Kagami-zukuri (raw, at either sushi counter): two mirrored fans of its flesh with a seam of sesame. It gives OS_PitUnreflected for a day: the Other watches the eater only when no other diver is there, its echo stops following them (TheOther.Watched, EveryTick), and mental break threshold -0.05. Silverskin tempura (counter or stove, with sea salt) gives OS_PitSilverskin for a day: sharp armour +0.15. Both count as its own, and the kagami-zukuri is its taste on the moriawase. Its face by the counter: every diner sees their own face (+0.15 stars), and one in eight sees someone else's behind it and turns round to nobody (+0.5, with a message once a day at a bar). It counts for the hall of the deep and the trophy's night. ErrorOnce 81241314/15. Not tested in game.

### Cloud bar round (14 Dec), the bowl at the graveside
Backlog 357 (PitSlayer.Graveside, from PitLeviathanMap every 2500 ticks on a home map). On the day a year (or two, or
more) from a leviathan's first slaying, if its slayer lies dead in a grave on that map and a bowl of the deep with that
leviathan's bones in it is there, unforbidden, the colonist up and about with the best opinion of the slayer carries
one bowl out and sets it on the grave: the bowl is used up, every colonist on the map remembers it
(OS_Bar_GravesideBowl, +4, two days), every sushi bar on the map gains a point of name, and a message. Once a year for
each leviathan ("Grave:leviathan:years" in PitLeviathans.barServed). ErrorOnce 81241324. New idea added: 359, the
grave kept.

### Cloud bar round (14 Dec), the grudge trophy
Backlog 296 (BarGrudgeJaw.cs; the hook in FishPawn.Kill). A legendary wild fish whose grudge was announced
(GrudgeWorld.told), killed on a home map, leaves its jaw: OS_GrudgeJaw (Building_GrudgeJaw, minified where it died), a
jaw mounted on a plaque with a brass plate naming the fish and the cook who had cooked most of its kind. By a sushi bar
(the best jaw in reach) every diner thinks 0.25 stars better of it, 0.15 more if the hunted cook made the dish, and the
review tells it; the first review under each jaw raises the bar's name by 1.5 ("GrudgeJaw:<id>" in
PitLeviathans.barServed) with a message. The bar's text says so. Art: tools/cesspit-art/art_grudgejaw.py. ErrorOnce
81241329-81241331. New idea added: 360, the jaw that bites back.

### Cloud bar round (14 Dec), the finale
Backlog 301 (SushiBar.cs: finaleWorks, CratesInReach, the festival's end and Festival). On a festival night of four
plates and 4.5 stars or more, with two or more crates of fireworks in the bar's reach (counted by stack), two are used
and the fireworks are a finale: 20 bursts in place of 10, everyone near stopping to watch at the first, and at the end
eight at once in a ring over the bar with the gong; the bar's name rises by 6 in place of 4, and a letter says so. The
bar's text says when a finale is ready. Weddings clear the flag. ErrorOnce 81241335. New idea added: 361, the finale
remembered.

### Cloud bar round (14 Dec), a crate gone up

Backlog 302. A crate of fireworks reached by fire or a blast goes off where it lies: bursts, the bang, a stun and a bad memory for anyone within three cells, and the bar it was stocked for has a story for its next festival. ErrorOnce 81241340/41.

### Cloud bar round (14 Dec), the jaw that bites back

Backlog 360. A grudge jaw clacks shut in a night thunderstorm, scares whoever is nearest, and reminds the cook it hunted, if they have gone on cooking its kind. ErrorOnce 81241345.

### Cloud bar round (14 Dec), a cup left out

Backlog 308 (BarCupLeftOut.cs): the honoured regular's own cup is set out on the counter the evening after they are gone for good, and the regulars who see it drink to them together. Idea 364 added.

### Cloud bar round (14 Dec), rubbed off the slate

Backlog 317 (BarRubbedOff.cs): a full settling at the bar is rubbed off in front of everyone, and the other names on the slate pay a little down. Idea 365 added.

### Cloud bar round (14 Dec), settling up lanterns

Backlog 62 (BarSettlingLanterns.cs): lanterns on settling up day make the evening a small festival, an hour longer, a quarter star better, the stall open to the guests. Idea 366 added.

### Cloud bar round (14 Dec), the runner gets it wrong

Backlog 316. One runner's note in ten (BarRunnerGossip.GossipIn) brings only gossip: the word of the town goes on the board as ever, but on the day nobody is in fact asking for it (Regulars.NewsTaste gives -1). The morning after, the board says it was only gossip, and the first bar to tick judges the cook once: a plate of that kind sold anyway gives its cook OS_GossipSoldAnyway (+2, 2 days); otherwise a plate of that kind still in a bar's stock ring gives its cook OS_GossipPotForNobody (-2, 2 days). BarWorld newsGossip/newsSold/newsCook/newsJudged, saved as osNewsGossip/osNewsSold/osNewsCook/osNewsJudged. ErrorOnce 81241368. Idea 367 added.
369. ~~**The card lost.**~~ Done 14 Dec (cloud): BarCardLost.cs. A keeper of a gold-stamped card who dies on the colony's land has it found on them: it is put up behind the bar in a little frame, and the regulars who knew them take a sad memory and a better opinion of the bar for keeping it.
370. **The letter answered.** A bar that has had three letters from one regular may write back: the host writes, the next trader of their people takes it, and that regular's next visit comes a few days sooner, and they bring the letter with them to show.
371. **The slate framed.** A bar whose slate has read PAID UP three times keeps a chalk copy of the words framed over the door: a new visitor's first meal there is a quarter star kinder, and a regular who lets their tab run past the limit under it is quietly asked to step outside and think about it.

372. ~~**The empty stool's plate.**~~ Done 14 Dec (cloud): BarStoolKept.cs. On the anniversary of a cup left out, if no regular comes to sit on the kept stool, the host leaves a small plate of whatever that regular ordered most at it; the dishwasher who clears it at close gets a quiet thought, and a stranger who eats it is put out by the regulars for a week.

373. **The frame's anniversary.** On the day a year after a gold card was framed, the host takes it down, dusts it and sets it on the counter for the evening; a diner who asks whose it was is told, and a regular who knew them orders their usual in their name.

374. **The plate's recipe kept.** A host who has set the empty stool's plate three years running writes the dish down on a card and pins it by the kept stool: a cook who makes that dish on the anniversary cooks it a quality better, and a new regular who orders it is told whose it was and takes it as their own usual.
375. **The crate's rescuer lights the first.** A colonist who got a crate out of the fire is asked to light the first rocket of the next festival night with a crate in stock: the crowd counts them down, and the night's fame rises a quarter point more for the story told over it.
376. **A lantern not brought back.** A lantern taken home on the lantern walk that does not come back the next morning means its regular has had a bad night: their people are asked after by the next trader, and if the regular comes again within the season they bring the lantern mended and a dish of their own cooking for the house.
377. ~~**The glow cup.**~~ Done 14 Dec (cloud): BarGlowCup.cs. Not from the drowned garden but from the moonlit hollow: the moon thorn's sloes now come up as moon sloes (OS_PitMoonSloes, still eaten raw), and ten boiled make four jars of glow syrup (OS_PitGlowSyrup, which glows on the shelf). After dark (19h to 5h), with glow syrup and ice in reach and no other cup going out, one diner in two has a glow cup at triple the ice's price: a quarter star more, a blue glow on the counter, and a memory of the lanterns ringed with light (+4, half a day). The pane says when it can go out and how many have. New idea 380.
378. ~~**The jar runs dry.**~~ Done 14 Dec (cloud): BarJarRunsDry.cs. In winter, at a bar that keeps the red cup's jar, a child who comes to the ice with the jar empty and no berry syrup in reach is given a cup of ice with a single raw berry on top, at the ice's own price and worth a quarter star (one ice and one berry used; a message the first time, a mote each time). The bar writes the child down (berryOwed, saved). In spring their first cup of syrup, shelf or jar, goes out on the house and is worth a quarter star more, and the review says why. The pane counts the berry cups and the children owed. New idea 381.
379. ~~**The fishmonger comes back.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (Second, WinterCrate). A fishmonger turned down for a grudge jaw comes back sixty days later in the afternoon with 1600 silver (twice his first offer) and his own story: a jaw he bought from a trader that hung over his slab through every storm and never clacked, and his customers laughed at him for a season. Sell, or turn him down again: the bar's name rises again, and he gives up and sends a crate of his best fish every winter (24 of one of the five dearest sea fish that are not the pit's, a winter morning, a message). The jaw's pane says so. Saved on the jaw. New idea 382.
380. ~~**The thorn-cutter's cup.**~~ Done 14 Dec (cloud): BarThornCutter.cs. Every moon thorn thicket taken apart on the hollow is counted for the colonist who took it apart (the one whose job it was, or the nearest; BarWorld.thornIds and thornCuts, saved). Whoever has cut the most, three or more, is the thorn-cutter's apprentice, and a message says so when it changes hands. The first glow cup of a night while the apprentice is at the bar (the diner, or awake within twelve cells) is poured for them too, on the house: one more jar and one more ice, the glow cup's memory, a mote, and the diner whose cup it was hears why and tips 0.15 more. If the apprentice is the diner, their cup is not left to curiosity and not charged. The pane names the apprentice, the count and whether tonight's cup has gone. New idea 383.
381. ~~**The berry kept back.**~~ Done 14 Dec (cloud): BarBerryKeptBack.cs. One owed the first of the spring's syrup (BarJarRunsDry.cs) who is no longer a child when they come back in spring asks for the berry cup instead: with ice and a berry in reach the host pours a cup of ice with a single berry on top, on the house, worth half a star; the debt is struck off and a message says so. That day (berryDay, saved) every child at the bar who has shaved ice gets a berry on top too, one berry each while they last, worth a tenth of a star. The pane counts the berry cups asked for again. New idea 384.
382. ~~**The fishmonger's slab.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (Sketch). Under the ice in the fishmonger's first winter crate is his pencil drawing of his slab with the grudge jaw drawn hanging over it and "next year?" under it (OS_FishmongerSketch, a small framed picture, minified by the crate, a message). Hung within the bar's reach, with the jaw kept, one diner in two has been to his town and laughs: the review is a tenth of a star better, and two hundredths more for every storm the jaw has clacked through since the sketch came, to 0.3 in all, and says why. The jaw's line mentions it. Saved on the jaw (osSketchGiven, osSketchClacks). New idea 385.
383. ~~**The thorn-cutter's gloves.**~~ Done 14 Dec (cloud): BarThornCutter.cs (GlovesDearer, GlovesHandedOn). When the apprentice is overtaken, a message says the old apprentice has brought their torn gloves to the bar, and they hang by the glow syrup (BarWorld.glovesHung and glovesFrom, saved). While they hang, every glow cup that is charged costs 4 silver more, and the review says why. The first time after dark that the old apprentice and the new are both at a bar (the diner, or awake within twelve cells), the gloves are handed on: a memory for the new apprentice (OS_PitThornGloves, +5 for three days), a mote, a message, and the count of pairs handed on (saved). If the old apprentice is gone for good the gloves go on hanging. The pane says whether they hang and how many pairs have been handed on. New idea 386.
384. ~~**The berry bush by the door.**~~ Done 14 Dec (cloud): BarBerryBush.cs. One grown up who asks for the berry cup for old times' sake promises a cutting of the berry bush from home; two days later their people pass and plant it themselves in bare earth (fertility 0.5 or more, under the sky) within six cells of the bar, a wild berry bush at 15% grown, with a message, or take it home again if there is none. Once it bears, a child with a cup of shaved ice picks their berry off it before any from the larder (also on the berry cup's day): the cup is free and worth 0.3 of a star, up to four children a day, and the first time a message says so. If the bush is cut or dies that is the end of it. The pane says whether a cutting is promised, how the bush is growing and how many cups it has topped. New idea 387.
385. ~~**The fishmonger's visit.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (Visit, Laughed). Once his drawing has come, one summer evening a year (17 to 19 o'clock, one check in 40 from the bar's tick) the fishmonger comes to eat in his good coat, sits under the jaw and orders the fish he sent, paying 80 silver on the counter (a message). He stays seven hours. If the jaw clacks while he is there (Storm: a stormy night), he goes over backwards laughing until he cries and pays double, 160 silver more, "for the show"; the bar's name rises by 2, and from then on the drawing's laugh in the review is worth twice as much (to 0.45) and says why. The jaw's line mentions his visit. Saved on the jaw (osVisitYear, osVisitUntil, osVisitLaughed). ErrorOnce 81241476. New idea 388.
386. ~~**The gloves on the wall.**~~ Done 14 Dec (cloud): BarThornCutter.cs (GlovesFramed, FrameStory, FrameMemoryFor). The pair that goes round remembers who has worn it (BarWorld.gloveNames). When it has been handed on three times, four apprentices having worn it, it goes up on the wall over the glow syrup for good instead of being handed on, with every wearer's name burnt into the frame (BarWorld.framedNames, glovesFramed; a message), and the new apprentice starts a new pair. Only one pair is framed. From then on every apprentice not named on it takes OS_PitThornFrame (+3, two days) when their cup is poured, and one glow-cup diner in three asks whose names they are and gives a review 0.1 better, saying why. The pane lists the names. ErrorOnce 81241479. New idea 389.
387. ~~**The children's harvest.**~~ Done 14 Dec (cloud): BarBerryBush.cs (ChildrenHarvest, HarvestJarFor, HarvestCup). Every child who picks a berry off the bush by the door is remembered by name (the first six, osBushPickers). One autumn day a year (9 to 16 o'clock), if the bush is bearing and children have picked from it, they pick the whole bush bare (back to a picked bush's growth) and the host boils the berries into the children's jar with their names on the label: half the bush's yield and two cups, 4 to 12 (a message). Any diner the ice would not otherwise go out to gets a cup from it, red with berry, while it lasts: a child for nothing and a quarter star better; a grown diner at the syrup cup's price, told whose berries they were, a quarter star better and a tip of 0.2. The pane shows the jar and its names. ErrorOnce 81241486, 81241487. New idea 390.
390. ~~**The names on the bush.**~~ Done 14 Dec (cloud): BarBerryBush.cs (RibbonTied, RibbonCupFor, RibbonCup). A child who picked from the bush by the door and comes back grown (an adult of the same name, after the first children's harvest), if the bush still stands, asks to be shown it and ties a ribbon on it with their name: a message, a mote, half a star better. Every autumn after that, the children's harvest keeps a cup of the jar back for each name on a ribbon (the harvest message says whose), and the next time that grown picker comes it is poured for them over shaved ice, ahead of any season syrup, at a syrup cup's price: half a star better, and they tip 10 silver on top of the bill. The pane lists the ribbons and the cups kept back. Saved on the bar (osBushRibbons, osRibbonKept). ErrorOnce 81241500. New idea 393.
393. ~~**The ribbon that fades.**~~ Done 14 Dec (cloud): BarBerryBush.cs (RibbonsFade, RibbonSeenAgain, RibbonBack). Every ribbon remembers the year its name last came back (ribbonSeen, saved). At the children's harvest, ribbons not come back for three autumns are faded white, and a dialog asks: leave them (ribbonFaded, saved; the cup still kept) or take them down into the drawer behind the counter (ribbonDrawer, saved; no cup). A faded name that comes back ties a new ribbon over it (+0.25 star). A drawer name that comes back is given its ribbon, ties it on again if the bush stands, and stands the cup to everyone at the bar: 6 silver more for each other person within 10 cells (8 at most), +0.5 star, OS_TheRibbonRound (+3, a day) for all of them. The pane lists the faded and the drawer.
396. ~~**The bush's own birthday.**~~ Done 14 Dec (cloud): BarBerryBush.cs (BushBirthday, BirthdayBerry, EarlyRibbon). The bar keeps the day of the year the bush was planted (a bush planted before this counts from the day it is first seen). On that day each year, after 18:00, the host hangs a paper lantern in it (a message with its age); that night every name on a ribbon served at the bar is given a berry off it for nothing (+0.3 stars, OS_TheBushsBirthday +3 for two days). A child who picks from it on its birthday is told whose ribbons those are, and the first each year asks for one of their own and ties a little one on low down; when they come back grown to tie their ribbon it is still there (+0.25 stars more). The pane shows the day, the lantern and the little ribbons. Saved per bar (osBushDay, osBushYear, osLanternYear, osBirthdayGiven, osEarlyRibbons, osEarlyAskedYear). ErrorOnce 81241536. New idea 399.
399. ~~**The lantern left lit.**~~ Done 14 Dec (cloud): BarBerryBush.cs (LanternLeft, LeftBerry). When the bush's birthday night is over, up to three names on ribbons who did not come send word by a passing trader, and the host leaves the lantern lit for them that night and the next (a message naming them). One served before it burns out finds their berry waiting on the counter in a twist of paper (the birthday's own +0.3 stars and memory). When it burns out the host eats the rest at closing (a message), and tells each of them so the next time they are served: +0.15 stars and OS_TheBerryEatenForMe (+2, a day). The pane shows the lantern left lit. Saved per bar (osLanternLeftUntil, osLanternLeftYear, osLanternLeftFor, osBerryEatenFor). ErrorOnce 81241557. New idea 402.
402. ~~**The cutting goes travelling.**~~ Done 14 Dec (cloud): BarBerryBush.cs (CuttingTravels, TravellersBerry). A name on a ribbon, not in the drawer, who has not come back for 2 years or more may one day (8% a day, once a bar) send by a trader a dried berry from a bush of their own grown from the bar's (a message). The host plants its seed in a pot on the counter; 6 days later it takes (75%) or does not. If it takes, it goes by the window, and 12 days later its first berry is kept for one of the children who picked off the big bush (any child if none is left). The next time they are served: +0.35 stars and OS_TheTravellersBerry (+3, two days), a message. The pane shows the pot and then the second bush. Saved per bar (osTravelFrom, osTravelLeft, osPotDue, osPotTook, osBearDue, osSecondFor, osSecondGiven). ErrorOnce 81241585. New idea 405.
405. ~~**The traveller's note answered.**~~ Done 14 Dec (cloud): BarBerryBush.cs (TravellerHome, HomeRound). When the first berry off the little bush is given, the child writes back to the traveller and the host gives the letter to the next trader (a message). 15 days later, after dark, the traveller comes home for one night (a message). Their ribbon is retied: seen this year, no longer faded. They sit by the window beside the little bush, and the host stands everyone served that night a berry cup from both bushes: +0.2 stars and OS_TheTravellerHome (+3, a day). The pane says so. Saved per bar (osNoteSent, osHomeDay, osHomeNight, osHomeCups). ErrorOnce 81241606. New idea 408.
408. ~~**A cutting goes back with them.**~~ Done 14 Dec (cloud): BarBerryBush.cs (CuttingGoesBack, GrandchildTold). The morning after the traveller's night home they take a cutting off the little bush in wet moss (a message). 60 days later a trader brings their letter with a pressed leaf off the hedge it grew into round their door; the host frames it by the door. After that every ribbon tied (a grown picker's, or a child's little one years too early) is told the bush has a grandchild: OS_TheBushsGrandchild (+2, a day), and a grown picker's ribbon +0.15 stars. The pane shows the cutting gone and the leaf. Saved per bar (osCuttingBack, osLeafDue, osLeafFramed, osGrandTold). ErrorOnce 81241609. New idea 409.
409. ~~**The hedge's first berries come back.**~~ Done 14 Dec (cloud): BarBerryBush.cs (HedgeBerries, HedgeCup). The autumn after the leaf is framed, on the day of the children's harvest, a trader brings a little jar of berries off the far hedge with the traveller's name on its label. The host pours it into the children's jar: 3 more cups, and the harvest message says so. Every cup of that year's jar tastes of three bushes (+0.1 stars). Each child whose name is on the label, served from it, is told whose berries are in it: OS_TheHedgesBerries (+2, a day). The pane says so, and keeps the washed jar on the shelf after. Saved per bar (osLeafYear, osHedgeYear, osHedgeTold). ErrorOnce 81241618. New idea 410.
410. ~~**The jar goes back full.**~~ Done 14 Dec (cloud): BarBerryBush.cs (JarGoesBack, JarChildBerry). The spring after the hedge's berries came (9:00 to 16:00), the children who were told whose berries were in the jar (or else that year's pickers) fill the traveller's washed little jar with syrup off the big bush. It takes 2 cups out of the children's jar if any are left, otherwise it is boiled fresh. They write their names round it, and it goes back by trader (a message). The next summer a trader brings a child of the traveller's house (a message): they pick a berry off the bush by the door like any child of the bar and tie a little ribbon on. All that day every child served picks theirs alongside them: +0.15 stars and OS_TheTravellersChild (+3, a day). The pane shows the jar gone back, then the little ribbon. Saved per bar (osJarSentYear, osHedgeJarNames, osJarChildDay, osJarChildCups). ErrorOnce 81241628. New idea 412.
412. ~~**The two houses' children write.**~~ Done 14 Dec (cloud): BarChildrensLetters.cs (LettersTick, LetterReadOut, LettersPane). Starting the season after the traveller's child has been, a letter comes once a season (10:00 to 15:00, a check in 6) from the children of the far house. It holds something pressed off their hedge: a flower in spring, a leaf in summer, a dried berry in autumn, a budded twig in winter. The host pins it behind the counter, and the message names the colony's children who are writing back. The first child served that day reads it out: +0.2 stars, and everyone within 10 cells of the bar, the reader too, gets OS_TheLetterReadOut (+2, a day). The pane counts the letters and what was pressed in them, and names who read the last one. Saved per bar (osLetterSeason, osLetterDay, osLettersPinned, osLetterPressed, osLetterReadBy). ErrorOnce 81241694. New idea 421.
421. ~~**The pen friend comes.**~~ Done 14 Dec (cloud): BarChildrensLetters.cs (PenFriendTick, PenFriendStory, in LettersPane). Each child who reads a letter out is remembered by id (kidsReaders). The summer one of them is grown, in the early evening (16:00 to 19:00, a check in 6, once a summer), a young adult of the far house comes in with a trader and asks for them by name. The two sit under the pinned letters all evening with the old letters laid out between them (a message). The grown reader gets OS_PenFriendCame (+6, three days). Every diner served that evening gets the story in their review (+0.05 stars); the reader's own review is about the talking. Each reader's pen friend comes once (penCame). The pane names those whose pen friends have come. Saved per bar (osLetterReaders, osPenCame, osPenNames, osPenDay, osPenFor, osPenYear). ErrorOnce 81241711. New idea 423.
423. ~~**The letters go home.**~~ Done 14 Dec (cloud): BarChildrensLetters.cs (LettersHomeTick, LettersHomeStory, HomePane, in LettersPane). When a grown reader whose pen friend came is gone (no longer a free colonist anywhere), the host takes down every pinned letter, ties them in a bundle with a ribbon, and in the early evening (16:00 to 19:00, a check in 6) sends them back by a trader going the far house's way. A last letter goes on top, from the newest reader still a child, else from the host (a message). No more letters or pen friends come after that. The next season, in the day (10:00 to 15:00, a check in 6), a trader leaves a pressed thing off the far hedge in a fold of blank paper, and the host pins it up alone where the bundle was (a message). Readers still at the colony get OS_TheLettersCameHome (+4, three days), and every diner served that day is told what it is (+0.1 stars). The pane says so ever after. Saved per bar (osHomeFor, osHomeWriter, osHomeBundle, osHomeKey, osHomeReturn, osHomeDay). ErrorOnce 81241729. New idea 425.
425. ~~**The pressed thing's place.**~~ Done 14 Dec (cloud): BarChildrensLetters.cs (PlaceTick, PlaceStory, in HomePane). Every year after the pressed thing came back, on the same day of the year, in the morning (8:00 to 12:00, a check in 4, once a year), it is straightened on its pin and the frame round the pale square dusted (a message). The host does it until the child who wrote the last letter is grown and at the colony (found by id, osHomeWriterId, or else by name); from then on they do it, and get OS_ThePressedThingTended (+3, a day). Every diner served that day is told the whole of it, from the berry by the door to the blank fold of paper (+0.1 stars and a line in the review). The pane counts the years it has been tended and names who did it last. Saved per bar (osHomeWriterId, osPlaceYear, osPlaceTended, osPlaceBy, osPlaceDay). ErrorOnce 81241738. New idea 426.
426. **The far hedge's cutting.** The spring after the one who wrote the last letter first tends the pressed thing's place, a trader brings a rooted cutting off the far hedge wrapped in wet sacking, with no letter. It is planted by the door beside the bar's own berry bush. When it first flowers, its first flower is pressed and sent back the other way, with no letter either.
427. ~~**The whole deep.**~~ Done 14 Dec (cloud): BarHallOfTheDeep.cs (All, Milestone, Fame, Line), BarTrophyNight.cs (AllTrophies). The hall of the deep counted only the first eleven leviathans' trophies; the Hoardmother's beak and the thirty-odd after it hung on a bar's wall for nothing. Every leviathan's trophy counts now (the same list the trophy's night keeps, the Bishop's mitre the newest). So that a wall of fifty is not fifty stars, the bonus stops at 1.5 (0.3 at three, 0.1 more each), and the bar's name rises by 1 only at the milestones (3, 5, 8, 12, 16, 20, 25, 30, 40) and by 3 more at all of them, with a message. The bar's text says how many of how many are in reach, and the next milestone. New idea 428.
428. ~~**The empty hook.**~~ Done 14 Dec (cloud): BarHallOfTheDeep.cs (Hook, Choose, Filled, HookKey, in Review and Line), BarTrophyNight.cs (TrophyOf). A hall of the deep keeps an empty hook on its wall with a leviathan's name chalked under it: the last trophy still missing once only one is, and before that the most recently slain leviathan whose trophy isn't in the bar's reach. Every diner reviewed there asks about it (+0.05 stars, and the review names it). The first time that trophy comes into reach, the hook is filled and the bar's name rises by 1. If its slayer is on the map, the room stands them a drink (joy +0.3, OS_Bar_StoodADrink). Then the hook moves on to the next. The bar's text names the hook. Kept in PitLeviathans.barServed (Hook:, Hooked:). New idea 429.
429. ~~**The chalk left.**~~ Done 14 Dec (cloud): BarHallOfTheDeep.cs (Chalk, Names, CanCook, Done, SetDone, Night, ChalkLine, in Review and Line). Once the whole deep is on a bar's walls, the chalked names under the hooks stay. Each evening from 17:00, the first review at the bar has the night's cook go over the next name in fresh chalk, reading it out (the leviathans in the book's order). The cook is whoever at the colony can cook and has started without finishing, else the newest who can cook. Every diner reviewed that evening hears the name read out (+0.05 stars). The first night, and the night the last name is done, a message. That night the cook remembers it (OS_Bar_TellsTheDeep, +5, three days) and the bar's name rises by 1. Ever after, while one who can tell the story of every one is on the map, each diner reviewed there is told one of them (+0.05 stars, the leviathan named). The bar's text names the tellers and the cook's count. Kept in PitLeviathans.barServed (Chalk:, ChalkNight:). New idea 430.
430. ~~**The story asked for.**~~ Done 14 Dec (cloud): BarHallOfTheDeep.cs (Heard, SetHeard, Asked, in Chalk and ChalkLine). A teller of the deep now tells each diner the leviathans' stories in the book's order, never one twice until they have heard them all. A diner who has heard every one and is reviewed at the bar on the anniversary of the day they heard the first (every year after, to the day) asks for that one again by name. The teller tells it slower, and the diner puts them right on one detail and is right. That diner gets +0.15 stars instead of a story, remembers it (OS_Bar_TheStoryAskedFor, +4, two days), and a message comes, once a year for each diner. The bar's text counts the diners who have heard every one. Review now takes the diner. Kept in PitLeviathans.barServed (Heard:, Asked:). New idea 431.
431. ~~**The story told back.**~~ Done 14 Dec (cloud): BarHallOfTheDeep.cs (TellerBack, in Review). From the year after a diner first puts a teller right, while they are on the map, a new diner (one who has heard none of the stories) is told the first story by them at the counter instead of by the teller, who sits on their stool and listens and corrects nothing (+0.1 stars instead of +0.05; the story counts as heard). The first time at each bar, a message, and they remember it (OS_Bar_TheStoryToldBack, +5, three days). Kept as "ToldBack:<bar>:<id>".
432. ~~**The stool kept.**~~ Done 14 Dec (cloud): BarHallOfTheDeep.cs (StoolNight, in Review). The night a story is first told back is now kept too ("ToldBackOn:<bar>:<id>:<day>:<name>"). Once that diner is gone (no longer a free colonist anywhere), on each anniversary of that night, the first newcomer at the bar is told the first story by the teller, facing the empty stool, and is sat beside it (+0.15 stars instead of +0.05; the story counts as heard). The first such night each year, a message, and the teller remembers it (OS_Bar_TheStoolKept, +4, three days). Kept as "StoolKept:<bar>:<year>". Only stories told back from now on are kept this way: earlier ones have no night on record. New idea 433.
433. **The newcomer's own stool.** The newcomer who was sat beside the empty stool comes back on the same night the next year, and the year after, and on the third year they are given the empty stool itself, and from then on it is theirs; the one telling that night tells them the first story again, and they tell it back before the end.
391. ~~**The apprentice's first fish.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (FirstFish, FirstFishNight). Two winters after the apprentice became the fishmonger's man, the crate holds one more fish, wrapped on its own and labelled in his hand: the first he ever caught himself, a modest sea fish. The host chooses (a dialog) to have it cooked for the counter that night or put in the larder. Cooked, it goes out from six to midnight, and he stands under the jaw and tells its story, no longer afraid: every diner reviewed under the jaw that night is 0.4 stars better, the first of them raises the bar's name by 1 (a message), and the jaw's line remembers it. Saved on the jaw (osSwornYear, osFirstFishYear, osFirstFishFrom, osFirstFishUntil, osFirstFishDiners). ErrorOnce 81241507. New idea 394.
394. ~~**The apprentice's own stall.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (Stall, StallCrate, StallArgument). Two winters after his first fish, the fishmonger's man comes with the crate to say he has a stall of his own in the next town and asks for a drawing of the jaw to hang over it. The host chooses (a dialog): the colonist with the best Artistic draws it (Artistic +400, the bar's name +1), or not this year (he asks once more the next winter, then lets it be). Given, from the next winter a second crate of 12 comes from his stall with the old shop's (a good middling sea fish, below the master's top five), and one diner in three under the jaw argues which slab is better (+0.15 stars). The pane says so. Saved on the jaw (osStallYear, osStallAsked, osStallAsks, osStallCrateYear, osStallArgued). ErrorOnce 81241520. New idea 397.
397. ~~**Two slabs, one jaw.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (Tasting, TastingVote, Tasted). Once both crates have come three winters running (each crate now remembers its fish), the old fishmonger and his man come together one summer evening, between 17:00 and 19:00, and sit side by side under the jaw. Until midnight, every diner reviewed under the jaw tastes a piece from each crate and votes (+0.2 stars). At midnight the votes are counted. The loser buys the round: 12 silver a vote, at least 60, left on the counter, split in halves on a draw. The bar's name rises by 1. The jaw clacks once with no storm. A tally is kept, and a diner arguing which slab is better brings it up (+0.05 stars more). There is a tasting every summer after that, and the pane shows the tally. Saved on the jaw (osStallRun, osMasterFish, osManFish, osTastingYear, osTastingUntil, osTastingMaster, osTastingMan, osMasterWins, osManWins, osTastingDraws). ErrorOnce 81241539. New idea 400.
400. ~~**The rematch nobody asked for.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (Rematch, Verdict, Sulking). Once one of them has won three tastings running, the other comes one winter morning (7:00 to 11:00) with REMATCH chalked on his crate. A whole fish each, cut at the counter, the host to judge alone (a dialog). The bar's name rises by 1. The loser sulks under the jaw until midnight over something hot on the house, and every diner reviewed under the jaw meanwhile enjoys it (+0.1 stars). The next summer's tasting is the best-attended of all: +0.1 stars a vote, twice the round, and the bar's name +1 more. Given to the challenger, the run is broken; given to the champion, it goes on, with no second challenge until it breaks. The pane keeps the host's verdicts. Saved on the jaw (osLastWinner, osWinRun, osRematchAsked, osRematchYear, osSulkUntil, osSulker, osRematchMaster, osRematchMan, osCrowdNext, osTastingCrowd). ErrorOnce 81241566. New idea 403.
403. ~~**The two knives on the wall.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (KnivesUp, Knives, Notched). Once the host has given a rematch to each of them once, the two give the bar the knives they cut with, crossed under the jaw on driftwood (a message); every diner reviewed under the jaw sees them (+0.05 stars). Whoever gives up the old pruning knife after that cuts their notches with one of the two, for luck (BarThornCutter.KnifeTo), and for 7 days their dishes reviewed under the jaw are cut so clean they get +0.12 stars more. The pane's tasting line shows the knives. Saved on the jaw (osKnivesUp) and BarWorld (osLuckName, osLuckUntil). ErrorOnce 81241594. New idea 406.
406. ~~**The knives go to the apprentices.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (Retire, HeirDish, SecondApprentice, SecondNight). Two winters after the knives went up, the crate comes with only his man: the old fishmonger has stopped coming (a message). His man gives the old knife to the youngest colonist of 13 or over who can cook, and hangs his own alone where the two were crossed; no more tastings or rematches, and the tally stays on the pane. The bar's name rises by 1. The young cook's dishes under the jaw are cut with the old knife from then on (+0.08 stars). Their first is served to the man on the house: at 4 stars or more he nods and goes home pleased (the bar's name +1); below that he says nothing, and they may try again after the next crate. The winter after a good plate, a second apprentice carries the crate with him, bigger by half again from then on, and the bar's name rises by 1.5. She sits under the jaw unasked for her supper, and every diner reviewed in those 6 hours enjoys it (+0.1 stars). Saved on the jaw (osKnivesYear, osRetired, osHeirName, osHeirTried, osHeirGood, osSecondYear, osSecondUntil). ErrorOnce 81241625. New idea 411.
411. ~~**The old man's last crate.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (LastNote, LastSupper, SupperClack, SupperQuiet, LastSupperNight). The winter after the second apprentice first came, the crate has a note in the old fishmonger's own hand: he would like one more supper under that jaw. The next summer (20 days at least after the note, an evening, 17:00 to 19:00) he comes on his man's arm and stays 7 hours; the young cook cuts, the second apprentice serves, and every diner reviewed meanwhile gets +0.15 stars. That one night the jaw may clack over him in any weather (one check in 60, every 250 ticks): he laughs until he cries, every colonist at the bar remembers it (OS_TheOldMansLaugh, +5, two days), the bar's name rises by 3, and he leaves the bar his slab's name, painted over the counter (+0.1 stars every review from then on). A quiet night, he goes home content and the bar's name rises by 1. The pane says which. Saved on the jaw (osNoteYear, osNoteAt, osSupperYear, osSupperUntil, osSupperLaughed, osSlabLeft). ErrorOnce 81241637. New idea 413.
413. ~~**The slab over the counter.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (Scales, Weighed). The winter after the old man's last supper (whether or not the jaw clacked), the crate comes with a black band round the lid, carried by his man and the girl. He has died in the autumn, and they bring his brass scales off the slab to hang over the counter, under his slab's name if he left it, under the jaw if not. The bar's name rises by 2 (a message). From then on the first fish a cook cuts each day is weighed on them first, and that diner's review says what it weighed, in lb and oz, and by whose scales (+0.2 stars). The crates keep coming under his man's mark, and the pane says so. Saved on the jaw (osScalesYear, osScalesDay). ErrorOnce 81241644. New idea 414.
414. ~~**The girl's own slab.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (GirlsSlab, GirlsCrate, Argued). Two winters after the scales went up, the second apprentice comes alone with the crate. She has her own slab by the sea, and her first fish (one of the best on the slabs but the very best) is weighed on the old man's scales with the bar watching; she leaves it for the house. Every colonist gets OS_HerFirstFishWeighed (+4, two days) and the bar's name rises by 1.5. Every winter after, her own crate of 12 comes alongside his man's, with a letter in each arguing whose fish is better (five letters in turn). On any winter day after, the first diner reviewed is asked to settle it and says hers or his; the tally is kept (+0.15 stars). The pane tells of it. Saved on the jaw (osGirlYear, osGirlDay, osGirlLetters, osGirlHers, osGirlHis). ErrorOnce 81241653. New idea 415.
415. ~~**The tasting at the bar.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (Blind, BlindNight, Blinded, BlindLine). Once the diners' tally of hers against his reaches 10, the two of them come to the bar together one winter evening (5-7pm) with one fish each (both left for the house). For 7 hours every diner served gets a piece of each, unlabelled, and votes with the bones (+0.3 stars). Then the votes are counted, with the host's casting vote on a tie. Every colonist gets OS_TheBlindTasting (+3, two days), the bar's name rises by 2, and the loser hangs the winner's name under the scales for a year (+0.1 stars, said in every review). The pane tells of it before, during and after. Saved on the jaw (osBlindYear, osBlindUntil, osBlindHers, osBlindHis, osBlindWinner, osNameUntil). ErrorOnce 81241660. New idea 416.
416. ~~**The name taken down.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (TakeDown, TakenNight, TakenDone, TakenLine). On the first winter evening (5-7pm) after the year under the scales is up, the loser comes in person to take the winner's name down and stays to eat. The host serves them the winner's fish without saying whose (one fish for the house). For 5 hours every diner served watches their plate (+0.2 stars). If they clear it (70%), the diners tell them out loud whose fish it was, the card goes into the drawer under the counter, every colonist gets OS_TheNameTakenDown (+3, a day), the bar's name rises by 1 and the winner sends one more fish with the crate. If they leave some, nobody says anything, the name rises by 0.5 and they take the card home. The pane tells of it during and after. Saved on the jaw (osTakenYear, osTakenUntil, osTakenDone). ErrorOnce 81241669. New idea 417.
417. ~~**The drawer under the counter.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (Drawer, DrawerNight, DrawerShut, DrawerLine). Once the winner's card is in the drawer, on an evening (6-8pm) every winter after, the bar's oldest regular asks to see the cards. The host lays them along the counter: the winner's name, the old man's slab's name if he left it, the girl's first fish weighed if she brought one, and every year's card since. For 4 hours every diner served reads them (+0.15 stars, +0.02 more per card, at most +0.3). When the night is over, the youngest at the bar who can cook writes that year's card, from a list of eight year-stories taken in turn, and puts it in. They get OS_TheYearsCard (+4, two days), and the bar's name rises by 0.5. The pane shows the cards out, then the count and whose hand the last is in. Saved on the jaw (osDrawerYear, osDrawerUntil, osDrawerCards, osDrawerWriter). ErrorOnce 81241678. New idea 418.
418. ~~**The one who asks.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (Asker, AskerGone, SetAsker, in Drawer and DrawerShut). The jaw remembers which regular asks to see the cards (by id and name; the oldest regular, the first winter). The winter they are no longer among the bar's regulars (lapsed, dead or gone), nobody asks at six and the cards stay in the drawer (a message), until at nine the next-oldest regular clears their throat at the end of the counter and asks instead; the cards are out for three hours. That year's card is about the one who used to ask, and the youngest cook leaves a space a card wide after it at the end of the row (drawerSpaces, in the card list and the pane line). Saved on the jaw (osDrawerAskerId, osDrawerAskerName, osDrawerQuiet, osDrawerFor, osDrawerSpaces). New idea 422.
422. ~~**The space filled.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (SpaceFilled, SpaceNight, in DrawerShut, CardList and DrawerLine). Each space left in the row now remembers whose it is and the year it was left (spaceNames, spaceYears). Two winters or more after, on a winter evening (5 to 7pm, a check in 3 an evening, at most one a winter, not on a night the cards are out), a grandchild of the one who used to ask comes in with a trader, sees the space and asks why it is there. The host tells them and gives them a blank card and the pen; what they write (five cards in turn) goes into the space, and the bar's name rises by 1 (a message). For 5 hours every diner served reads that card first (+0.2 stars, the card quoted in the review), and every colonist on the map gets OS_TheSpaceFilled (+3, two days). The card list and the pane count the spaces filled. Saved on the jaw (osSpaceNames, osSpaceYears, osSpaceFilled, osSpaceUntil, osSpaceYear, osSpaceTried, osSpaceLast, osSpaceLastFor). ErrorOnce 81241720. New idea 424.
424. **The grandchild who asks.** The winter after a grandchild fills a space, they come again with the trader, and again the winter after, until they are among the bar's regulars. When the one who asks now is gone, it is the grandchild, not the next-oldest regular, who asks at six, and nobody has to sit through a quiet evening; the year's card is written in two hands, the youngest cook's and theirs.
392. ~~**The thorn-cutter's knife.**~~ Done 14 Dec (cloud): BarThornCutter.cs (KnifeAtToast, KnifeTo, KnifeGiveUp, KnifeCut). The winter toast remembers whose name it went to and how many winters running (BarWorld.toastName/toastRun, saved). The name toasted three winters running, at the bar that night, with nobody holding the knife, is given the bar's old pruning knife (knifeHolder/knifeName/knifeYear, saved; OS_PitThornKnife +4, six days; a message). Every thicket they cut gives 2 sloes more, and one cut in three takes a thicket within three cells apart in the same stroke. After three winters, at the toast, they give it up and the player chooses who among the colonists there who have cut the thorn (most cuts first, five at most), or they keep it a winter more. Dead or gone, it goes back on its nail and the count starts again. The pane says who has it.
395. ~~**The knife's notches.**~~ Done 14 Dec (cloud): BarThornCutter.cs (Notch, KnifeNotchesSeen). A thorn-cutter who gives the knife up cuts a notch in its handle for each winter they had it (winters kept past the giving-up count). A glow-cup diner who sees the holder at the bar counts them: +0.02 tip a notch (to +0.24) and +0.015 joy a notch (to +0.2), sitting over the cup longer. When the next notches will not fit (12 to a handle), the host has a new handle fitted and the old one goes in the frame beside the gloves (a message); a diner asking about the frames then hears of it too (+0.05 stars). The pane counts the notches. Saved on BarWorld (osKnifeNotches, osKnifeHandles, osKnifeKept). ErrorOnce 81241527. New idea 398.
398. ~~**The blade outlives them all.**~~ Done 14 Dec (cloud): BarThornCutter.cs (RetireBlade, BladeCup, NotchLeader). The bar now keeps who cut how many notches across every handle. When the third handle is framed the blade, worn thin as a leaf, is retired and hung bare across the two frames (a message), and a new blade fitted so the knife goes on. From then on the first glow cup of every winter, after dark, is cut with the old blade (one jar of glow) by the name with the most notches, or by the host in their name if they are not there, and goes on the house to the oldest regular at the bar (the diner if none): +0.25 joy and OS_PitBladeCup (+4, three days). A diner asking about the frames hears of the blade (+0.1 stars). The pane shows it. Saved on BarWorld (osNotchesBy, osBladeHung, osBladeYear, osBladeCups). ErrorOnce 81241548. New idea 401.
401. ~~**The whetstone's turn.**~~ Done 14 Dec (cloud): BarThornCutter.cs (WhetstoneAsked, Honed, WhetPane). Once the old blade is hung, the name with the most notches, at the bar on a glow-cup night with Crafting 12, asks for the whetstone under the counter (a message, OS_PitWhetstone +3, three days). From then on, whenever the knife changes hands (and once on the day the stone is given, if somebody holds the knife), the keeper hones it first. For 15 days a thicket cut with it loses no sloes at all (2 more sloes on top of the knife's own, "*a fresh edge*"). After three honings the stone cracks clean across and goes up under the old blade. A diner asking about the frames then hears of it too (+0.05 stars). If the keeper is gone, the next notch leader can ask. The pane shows the stone. Saved on BarWorld (osWhetKeeper, osWhetName, osHonedUntil, osHones, osStoneHung). ErrorOnce 81241575. New idea 404.
404. ~~**The stone's two halves.**~~ Done 14 Dec (cloud): BarThornCutter.cs (StoneMended, CutOnMended), BarGlowCup.cs. When the whetstone cracks, its halves now go one each to the keeper and to whoever held the knife that night, if those are two people; otherwise the stone goes up under the blade as before. The first winter night both are at the bar after dark, they set the halves together on the counter under the old blade (a message, OS_PitStoneMended +3, two days, for each). Every glow cup that night is cut on the mended stone and takes no jar of glow. The pane and the frame story tell of it. Saved on BarWorld (osHalfA, osHalfB, osMendedYear, osMendedNight, osMendedCups). ErrorOnce 81241603. New idea 407.
407. ~~**The halves for the grandchildren.**~~ Done 14 Dec (cloud): BarThornCutter.cs (HalfInherited, HeirsCup). When a keeper of half the cracked whetstone dies, at most once a day the bar looks for a child of the colony and gives the half to the one the dead keeper had the highest opinion of (halfHeir, halfHeirOf, saved). It waits if there is no child. The next winter night the child and the other keeper are both at the bar, the halves are set together as before, and the child gets the first glow cup of the night on the house, with sugar on top (OS_PitFirstCupOnTheStone, +4, 3 days; recreation +0.2). Built, not tested in the game.
420. **The child's own notch.** The winter a child who inherited a half of the whetstone grows up, they come to the bar with it on the first night of winter and ask to cut the first notch of their own on the knife's newest handle, beside the name of the one whose half it was. The thorn-cutter that year lets them, and that handle's notches count for both names.
388. ~~**The fishmonger's apprentice.**~~ Done 14 Dec (cloud): BarGrudgeJaw.cs (Apprentice, Fled, Sworn). In any winter after the year the fishmonger laughed, his crate comes on the back of his apprentice, who will not sit under the jaw; the host chooses (a dialog) to seat him under it or by the door. By the door he eats and goes, and comes again next winter. Under it he sits out a six-hour supper: if the jaw clacks over him first (a stormy night) he bolts with his bowl in his hands, the regulars laugh (the bar's name +1), and he must try again next winter; if he stays to the end he is the fishmonger's man for life and every crate from then on is half as big again (36 fish), carried in by him. The jaw's line tells it. Saved on the jaw (osLaughYear, osApprenticeYear, osApprenticeUntil, osApprenticeSworn, osApprenticeFled). ErrorOnce 81241496. New idea 391.
389. ~~**The second frame.**~~ Done 14 Dec (cloud): BarThornCutter.cs (SecondFrame, FramesLit, WinterToast). The pair after the framed one goes round too, and after three more hand-ons it goes up beside the first with its own names burnt in (a message). From then on the first glow cup of each night costs one jar more, for the glow cup left lit on the shelf between the frames all night, and while it burns a glow-cup diner asks about the names one cup in two instead of one in three. On the first night of every winter, after dark, the whole bar toasts whichever name on either frame has cut the most moon thorn: to their face if they are at the bar (OS_PitThornToast, +5, three days), to their name if they are away, and with a cup poured out on the counter if they are gone. Apprentices on either frame no longer take the frame memory. The pane shows both frames, the lit cup and the toast. Saved on BarWorld (osFramedNames2, osGlovesFramed2, osFramesLitNight, osThornToastYear). ErrorOnce 81241499. New idea 392.

### Cloud bar round (14 Dec), the child's red cup

Backlog 310. A visiting child given shaved ice red with berry syrup takes OS_TheRedCup (+4, 6 days), and their faction is written down with the year (BarWorld redCupFactions/redCupYears, saved as osRedCupFactions/osRedCupYears; 12 at most). In a later year, in summer, the first diner of that faction served at any bar asks for it: red ice in reach gives +0.5 star, +0.25 tip (carried down by the bar's redCupTip) and a message; none gives -0.25 star. Either way the entry is spent. Idea 368 added.

### Cloud bar round (14 Dec), the card kept back

Backlog 320. A regular whose card shows BarKeptCard.KeptAt (fifty, not a hundred: a visit is half a day or more apart) visits is given a card of their own to keep: a message, OS_TheCardKept (+5, 10 days). Kept cards are seated ahead of any queue (GoldInQueue). For KeptSeen (5000) ticks after a keeper is seated at a bar (keptSeenAt, not saved), a new diner there is keen in Regulars.Reviewed (4.5 stars, certain). BarWorld.keptCards saved as osKeptCards, tidied with the cards. ErrorOnce 81241371. Idea 369 added.

### Cloud bar round (14 Dec), the trader's letter

Backlog 314. A tab paid by post (PostTick) brings a letter (LetterSent: letterFrom, letterFaction, letterDay, saved as osLetterFrom/osLetterFaction/osLetterDay; a quiet message). The first diner of that faction (not the writer) served at that bar that day or the next is read it in the review (LetterRead): +0.25 star, the review names the writer, a mote. The backlog's "a little more patient" is a review bonus here, since PatienceAt is by seat. ErrorOnce 81241374. Idea 370 added.

### Cloud bar round (14 Dec), the slate's last name

Backlog 365. When a regular's settling up leaves Regulars.TabTotal() at nothing, the host writes PAID UP across the slate for PaidUpDays (7): a message and a mote, and that regular's meal is paid in cash (no new tab). While it stands, every diner reviewed at that bar gets +0.25 star (PaidUpSeen). The first regular to put a meal on a tab there under it is ribbed (OS_ChaffedUnderPaidUp, -1, a day) and it comes down (PaidUpBroken). paidUpUntil saved as osPaidUpUntil. ErrorOnce 81241377, 81241378. Idea 371 added.

### Cloud bar round (14 Dec), the stool kept

Backlog 364. When a cup is left out (BarCupLeftOut.Tick), the bar keeps its middle stool (SeatCount/2) for that regular for StoolKeptDays (15). Seat() runs StoolKeptSeat first: a non-regular put there is moved to the nearest other open seat (SeatOpen, reachable) with a mote and a message once a day; if there is none they sit. Every StoolKeptYear (60) days after, a regular seated on it is stood a drink (OS_StoolKeptToast +4, two days; joy +0.15) with a message. An inspect line says whose stool it is. Saved as osStoolKeptFor/Seat/Day/Toast. ErrorOnce 81241382, 81241383. Idea 372 added.

### Cloud bar round (14 Dec), the card lost

Backlog 369. When Regulars.Tidy strikes off a dead regular who held a gold card (BarWorld.keptCards) and their body is on one of the colony's home maps (MapHeld.IsPlayerHome), BarCardLost.Gone frames it at the bar on that map, or the colony's first bar: the name goes on the bar's cardsFramed (saved, osCardsFramed; listed on the pane), every living regular with an opinion of them above nothing takes OS_TheCardFramed (-2, five days, stacks to three), and the bar's reputation rises 0.5 for each, up to 2. A cremated body (no MapHeld) is not framed. ErrorOnce 81241386. Idea 373 added.

### Cloud bar round (14 Dec), the empty stool's plate

Backlog 372. When a gone regular's cup goes out, BarCupLeftOut.Gone keeps their usual (BarWorld.goneUsual, saved, osGoneUsual, the last twenty) and StoolKeptStart picks it up for the kept stool (stoolKeptUsual). On an anniversary of the cup, if no regular has sat on the stool by 20:00, StoolPlateTick (from the bar's tick) sets a small plate of that usual at it, with a message and a mote. A stranger the seating puts there eats it: OS_AteTheEmptyPlate (-3, seven days) for them, and OS_AteTheEmptyPlateSocial (-10 opinion, seven days) towards them from every regular within 14 cells. A regular who sits there eats it, which is what it was for. Otherwise whoever closes up clears it untouched and takes OS_ClearedTheEmptyPlate (+1, two days). Saved: osStoolKeptUsual, osStoolPlateDay, osStoolPlateDone. The pane says when the plate is out. ErrorOnce 81241392/93. Idea 374 added.

### Cloud bar round (14 Dec), the crate that did not go up

Backlog 362 (BarCrateSaved.cs): a colonist carrying a crate of fireworks near a fire has got it out, and takes a good memory; that evening the regulars at the bar each stand them a drink and think the better of them. New idea 375.

### Cloud bar round (14 Dec), the lantern walk home

Backlog 366 (BarLanternWalk.cs): the regulars who settle their slate under the lanterns walk home together at closing with a lantern each, and the lanterns come back on the step the next morning with silver in one. New idea 376.

### Cloud bar round (14 Dec), the syrup of the season

Backlog 309 (BarSeasonSyrup.cs): citron syrup for the spring ice, and an agave syrup that keeps a year and stands in for the others. New idea 377.

### Cloud bar round (14 Dec), the red cup's own jar

Backlog 368 (BarRedCupJar.cs): a jar of berry syrup kept back for the children after the red cup has been asked for three times. New idea 378.

### Cloud bar round (14 Dec), a jaw for the fishmonger

Backlog 363 (BarGrudgeJaw.cs): a grudge jaw that has clacked on three stormy nights is asked after by a fishmonger. Sell it, or keep it and be liked the better for it. New idea 379.

### Cloud bar round (14 Dec), the glow cup

Backlog 377 (BarGlowCup.cs, CookingGlowCup.xml): moon sloes from the hollow's thorn, boiled into a syrup that glows, poured on shaved ice after dark for the curious at triple. New idea 380.

### Cloud bar round (14 Dec), the jar runs dry

Backlog 378 (BarJarRunsDry.cs): a single berry on the ice for a child in winter when the red cup's jar is empty, and the first of the spring's syrup poured for them on the house. New idea 381.

### Cloud bar round (14 Dec), the fishmonger comes back

Backlog 379 (BarGrudgeJaw.cs, Second and WinterCrate): the fishmonger comes back with twice the offer and a story of a jaw that never clacked; turned down twice, he sends a crate of his best fish every winter. New idea 382.

### Cloud bar round (14 Dec), the thorn-cutter's cup

Backlog 380 (BarThornCutter.cs): the moon thorn is counted for whoever cuts it, and the one who has cut the most is the thorn-cutter's apprentice, poured the first glow cup of the night on the house while the diner hears why and tips more. New idea 383.

### Cloud bar round (14 Dec), the berry kept back

Backlog 381 (BarBerryKeptBack.cs): one owed the spring's syrup who has grown up since asks for the winter's berry cup instead, poured on the house, and every child at the bar that day gets a berry on their ice. New idea 384.

### Cloud bar round (14 Dec), the fishmonger's slab

Backlog 382 (BarGrudgeJaw.cs, Sketch): the fishmonger's drawing of his slab with the jaw drawn over it and "next year?" comes in his first winter crate; hung by the jaw, those who know his town laugh, more for every storm it clacks through. New idea 385.

### Cloud bar round (14 Dec), the thorn-cutter's gloves

Backlog 383 (BarThornCutter.cs): the overtaken apprentice's torn gloves hang by the glow syrup and make every charged glow cup 4 silver dearer, until the old apprentice and the new are at a bar together after dark and the gloves are handed on, with a memory for the new one. New idea 386.

### Cloud bar round (14 Dec), the berry bush by the door

Backlog 384 (BarBerryBush.cs): the one who asked for the berry cup again has a cutting of the bush from home planted by the bar; when it bears, children pick their own berry off it for their ice, and those cups are free. New idea 387.

### Cloud bar round (14 Dec), the fishmonger's visit

Backlog 385 (BarGrudgeJaw.cs, Visit): once his drawing has come, the fishmonger comes to eat under the jaw one summer evening and pays for the fish he sent; if the jaw clacks while he is there he laughs until he cries, pays double, and the drawing's laugh is worth twice as much from then on. New idea 388.

### Cloud bar round (14 Dec), the gloves on the wall

Backlog 386 (BarThornCutter.cs): the thorn-cutter's gloves remember who has worn them; after four apprentices they go up on the wall over the syrup in a frame with all their names burnt in, apprentices since like the bar the better for it, and diners who ask about the names review it better. New idea 389.

### Cloud bar round (14 Dec), the children's harvest

Backlog 387 (BarBerryBush.cs): the children who picked their berries off the bush by the door pick the whole bush one autumn day, and the berries go into a jar with their names on the label: free cups for any child, and a tip from any grown diner told whose berries they were. New idea 390.

### Cloud bar round (14 Dec), the fishmonger's apprentice

Backlog 388 (BarGrudgeJaw.cs, Apprentice): once the fishmonger has laughed under the jaw, his winter crate comes on his nervous apprentice's back; seat the lad under the jaw and, if it does not clack over him before his supper is done, he is the fishmonger's man for life and the crates are half as big again; if it does, he bolts, the regulars laugh, and he tries again next winter. New idea 391.

### Cloud bar round (14 Dec), the second frame

Backlog 389 (BarThornCutter.cs, SecondFrame): the next pair of thorn gloves goes up beside the first; a glow cup burns between the two frames every night (one jar), diners ask about them more often while it does, and on the first night of winter the whole bar toasts whichever name on them has cut the most moon thorn. New idea 392.

### Cloud bar round (14 Dec), the names on the bush

Backlog 390 (BarBerryBush.cs, RibbonTied): a child who picked from the bush by the door comes back grown, ties a ribbon on it with their name, and from then on a cup of the children's jar is kept back for them every autumn, poured when they next come, for a 10-silver tip. New idea 393.

### Cloud bar round (14 Dec), the apprentice's first fish

Backlog 391 (BarGrudgeJaw.cs, FirstFish): two winters after he became the fishmonger's man, the apprentice puts the first fish he ever caught in the crate; cooked for the counter, it goes out that night while he stands under the jaw and tells its story, and every diner under the jaw likes the house the better for it. New idea 394.

### Cloud bar round (14 Dec), the thorn-cutter's knife

Backlog 392 (BarThornCutter.cs, KnifeAtToast): the name the bar toasts on the first night of winter three winters running is given the old pruning knife there and then; with it every moon thorn they cut gives two more sloes and one in three takes the next thicket with it; three winters on they give it up to whoever the player chooses for them. New idea 395 (the knife's notches). Built, not tested in the game.

### Cloud bar round (14 Dec), the ribbon that fades

Backlog 393 (BarBerryBush.cs, RibbonsFade): ribbons whose names stay away three autumns fade white; the host leaves them or keeps them in the drawer; a name that comes back for its ribbon from the drawer ties it on again and stands everyone at the bar a cup. New idea 396 (the bush's own birthday). Built, not tested in the game.

### Cloud bar round (14 Dec), the apprentice's own stall

Backlog 394 (BarGrudgeJaw.cs, Stall): two winters after his first fish the fishmonger's man has his own stall in the next town and asks for a drawing of the jaw to hang over it; drawn for him, a second, smaller crate comes from his stall every winter after, and diners who know both towns argue which slab is better. New idea 397 (two slabs, one jaw). Built, not tested in the game.

### Cloud bar round (14 Dec), the knife's notches

Backlog 395 (BarThornCutter.cs, Notch, KnifeNotchesSeen): the one giving the knife up notches its handle, a winter a notch; glow-cup diners who see the knife used count the notches and tip and linger for them; a full handle (12) is replaced and framed beside the gloves. New idea 398 (the blade outlives them all). Built, not tested in the game.

### Cloud bar round (14 Dec), the bush's own birthday

Backlog 396 (BarBerryBush.cs, BushBirthday, BirthdayBerry, EarlyRibbon): the bar remembers the day the bush was planted; on it a paper lantern is hung after dark and every name on a ribbon gets a berry for nothing; a child picking that day is told whose ribbons they are and the first asks for a little one of their own, which is still there when they come back grown. New idea 399 (the lantern left lit). Built, not tested in the game.

### Cloud bar round (14 Dec), two slabs, one jaw

Backlog 397 (BarGrudgeJaw.cs, Tasting, TastingVote, Tasted): once both crates have come three winters running, the old fishmonger and his man hold a tasting under the jaw one summer evening. Until midnight, every diner under the jaw tastes both fish and votes. The loser buys the round, and the jaw clacks once without a storm. The tally is kept, the regulars bring it up, and there is a tasting every summer. New idea 400 (the rematch nobody asked for). Built, not tested in the game.

### Cloud bar round (14 Dec), the blade outlives them all

Backlog 398 (BarThornCutter.cs, RetireBlade, BladeCup): notches are kept per name; the third framed handle retires the thin blade across the frames, and the first glow cup of each winter is cut with it by the notch leader and sent on the house to the oldest regular at the bar. New idea 401 (the whetstone's turn). Built, not tested in the game.

### Cloud bar round (14 Dec), the lantern left lit

Backlog 399 (BarBerryBush.cs, LanternLeft, LeftBerry): after the bush's birthday, up to three absent ribbon names send word, and the lantern is left lit two nights with their berries waiting on the counter; whoever comes in time gets theirs, and the rest are eaten for them at closing and told so next time, which they like nearly as well. New idea 402 (the cutting goes travelling). Built, not tested in the game.

### Cloud bar round (14 Dec), the rematch nobody asked for

Backlog 400 (BarGrudgeJaw.cs, Rematch, Verdict, Sulking): three tasting wins running bring a winter-morning challenge chalked on the crate. The host judges a fish from each alone. The loser sulks under the jaw over something hot on the house until midnight (diners enjoy it), and the next summer's tasting is the best-attended of all (more stars a vote, twice the round, more fame). The run is broken if the challenger has it. New idea 403 (the two knives on the wall). Built, not tested in the game.

### Cloud bar round (14 Dec), the whetstone's turn

Backlog 401 (BarThornCutter.cs, WhetstoneAsked, Honed): once the blade is hung, the notch leader with Crafting 12 asks for the old whetstone. The keeper hones the knife each time it changes hands, and for 15 days after it loses no sloes on the thorn. After three honings the stone cracks and goes up under the blade, where diners asking about the frames hear of it. New idea 404 (the stone's two halves). Built, not tested in the game.

### Cloud bar round (14 Dec), the cutting goes travelling

Backlog 402 (BarBerryBush.cs, CuttingTravels, TravellersBerry): a ribbon name gone two years or more sends a dried berry from a bush of their own, far off, grown from the bar's. Its seed is planted in a pot on the counter and, if it takes, becomes a little second bush by the window, whose first berry is kept for a child who picked off the big one. New idea 405 (the traveller's note answered). Built, not tested in the game.

### Cloud bar round (14 Dec), the two knives on the wall

Backlog 403 (BarGrudgeJaw.cs, KnivesUp, Knives, Notched): once each fishmonger has been given a rematch, their two cutting knives go up crossed under the jaw (more stars for every diner there), and whoever next gives up the old pruning knife cuts their notches with one of them for luck, their dishes cut cleaner for a week after. New idea 406 (the knives go to the apprentices). Built, not tested in the game.

### Cloud bar round (14 Dec), the stone's two halves

Backlog 404 (BarThornCutter.cs, StoneMended, CutOnMended; BarGlowCup.cs): the cracked whetstone's halves go to its keeper and to the knife's holder. The first winter night both are at the bar, they set them together under the old blade, and every glow cup that night is cut on the mended stone and spares its jar of glow. New idea 407 (the halves for the grandchildren). Built, not tested in the game.

### Cloud bar round (14 Dec), the traveller's note answered

Backlog 405 (BarBerryBush.cs, TravellerHome, HomeRound): when the first berry off the second bush is given, the child writes to the traveller. 15 days later the traveller comes home for one night, reties their ribbon and sits by the little bush, and the host stands everyone served that night a berry cup from both bushes. New idea 408 (a cutting goes back with them). Built, not tested in the game.

### Cloud bar round (14 Dec), the halves for the grandchildren

Backlog 407 (BarThornCutter.cs, HalfInherited, HeirsCup): when one of the two keepers of the cracked whetstone's halves dies, their half goes to the child of the colony they were fondest of. The next winter night that child and the other keeper set the halves together, and the child is given the first glow cup cut on the mended stone, on the house, with a little sugar on top. New idea 420 (the child's own notch). Built, not tested in the game.

### Cloud bar round (14 Dec), the two houses' children write

Backlog 412 (BarChildrensLetters.cs): once the traveller's child has been, the children of the bar and of the far house write to each other. A letter comes once a season with a flower, leaf, dried berry or budded twig off the far hedge pressed in it. The host pins it behind the counter, and the first child at the bar that day reads it out while the bar goes quiet. New idea 421 (the pen friend comes). Built, not tested in the game.

### Cloud bar round (14 Dec), the one who asks

Backlog 418 (BarGrudgeJaw.cs): the regular who asks to see the drawer's cards every winter is remembered. When they stop coming, the next winter nobody asks at six, and the drawer stays shut, until at nine the next-oldest regular clears their throat and asks instead. That year's card is about the one who used to ask, and a space a card wide is left after it in the row. New idea 422 (the space filled). Built, not tested in the game.

### Cloud bar round (14 Dec), the pen friend comes

Backlog 421 (BarChildrensLetters.cs): every child who reads a letter out at the bar is remembered. The summer one of them is grown, a young adult of the far house, one of the children who wrote, comes in with a trader one evening and asks for them by name at the counter. The two sit under the pinned letters all evening with the old letters laid out between them, and every diner served that evening goes home with the story. New idea 423 (the letters go home). Built, not tested in the game.

### Cloud bar round (14 Dec), the space filled

Backlog 422 (BarGrudgeJaw.cs): each space left in the drawer's row of cards remembers whose it is and when it was left. Two winters or more on, a grandchild of the one who used to ask comes in with a trader one winter evening, sees the space and asks about it, and writes a card into it. Every diner that evening reads that card first, and the colony remembers the night. New idea 424 (the grandchild who asks). Built, not tested in the game.

### Cloud bar round (14 Dec), the letters go home

Backlog 423 (BarChildrensLetters.cs): once a grown reader whose pen friend came is gone, the host sends every pinned letter back to the far house in a bundle with a ribbon, with a last letter from the newest child reader on top. The letters stop. The next season a pressed thing comes back with no letter at all and is pinned up alone where they were; the readers still here remember it, and the diners that day are told. New idea 425 (the pressed thing's place). Built, not tested in the game.

### Cloud bar round (14 Dec), the pressed thing's place

Backlog 425 (BarChildrensLetters.cs): every year on the day the pressed thing came back, it is straightened on its pin and its frame dusted, by the host until the one who wrote the last letter is grown and here, and by them after; the diners that day are told the whole of it. New idea 426 (the far hedge's cutting). Built, not tested in the game.

### Cloud bar round (14 Dec), the whole deep

Backlog 427 (BarHallOfTheDeep.cs, BarTrophyNight.cs): every leviathan's trophy counts toward the hall of the deep, not only the first eleven; the bonus is capped at 1.5 stars and the bar's name rises at milestones instead of at every trophy. New idea 428.

### Cloud bar round (14 Dec), the empty hook

Backlog 428 (BarHallOfTheDeep.cs, BarTrophyNight.cs): a hall of the deep keeps an empty hook chalked with the name of the trophy it is still waiting for. Diners ask about it. The first time that trophy is brought in, the bar's name rises and the room stands its slayer a drink. New idea 429 (the chalk left).

### Cloud bar round (14 Dec), the chalk left

Backlog 429 (BarHallOfTheDeep.cs): when the whole deep is on a bar's walls, a new cook goes over the chalked names under the hooks, one a night, reading each out, and diners hear it. When they have done every one, they remember it, the bar's name rises, and from then on they tell diners the leviathans' stories. New idea 430 (the story asked for).

### Cloud bar round (14 Dec), the story asked for

Backlog 430 (BarHallOfTheDeep.cs): a teller tells each diner the stories in order, never one twice; on the anniversary of the first, a diner who has heard every one asks for it again by name and puts the teller right on one detail. New idea 431 (the story told back).

### Cloud bar round (14 Dec), the story told back

Backlog 431 (BarHallOfTheDeep.cs): a year after a diner first puts a teller right, they tell the first story to newcomers at the counter while the teller sits on their stool and listens. New idea 432 (the stool kept).

### Cloud bar round (14 Dec), the stool kept

Backlog 432 (BarHallOfTheDeep.cs): when the one who first told a story back is gone, on the anniversary of that night the teller tells the first newcomer the first story facing their empty stool, and sits the newcomer beside it. New idea 433 (the newcomer's own stool).

## To do, in order
1. Part 6: backlog rounds, for ever.

## Backlog of ideas (Part 6)
Ranked. Build the top one fully, strike it, add new ones each round.
1. ~~**The house bottle on the shelf.**~~ Done 13 Dec (cloud). The house's own bottle is drawn on the shelf, larger and with a paper
    seal, its level falling as the cups go.
2. ~~**Aged for the house.**~~ Done 13 Dec (cloud). A vintage or aged bottle set aside as the house's own gives fifteen cups and a
    quarter more on the tip instead of a fifth.
3. ~~**A toast to the cook.**~~ Done 13 Dec (cloud). If the cook of the pourer's plate is the cook of the month, the toast is to them:
    the cook gets the mood as well, wherever they are.
4. ~~**Toasts remembered.**~~ Done 13 Dec (cloud). The ledger counts toasts drunk, and the tenth earns the host a title in the bar's
    inspect line ("a host who drinks with the house").
5. ~~**Thanked next visit.**~~ Done 13 Dec (cloud). A regular whose bottle was bought for them thanks whoever bought it if both are at
    the bar again: a social memory both ways, and the buyer may become a regular's friend.
6. ~~**A bottle for the host.**~~ Done 13 Dec (cloud). A magnate who gives five stars sometimes buys the host a bottle instead: the
    host's mood for three days, and the bottle joins the house's own cups.
7. ~~**The rival changes its menu.**~~ Done 13 Dec (cloud). A rival whose standing has fallen ten points by its own style gives it up
    and takes another: a letter says so, and the colony's bar is talked of for the old one for a quadrum.
8. ~~**Spying on the rival.**~~ Done 13 Dec (cloud). A regular can be asked (a gizmo, a little silver) to eat at the rival's and report:
    for five days the ledger shows the rival's standing to a decimal and which dish it is pushing.
9. ~~**The rival's sign.**~~ Done 13 Dec (cloud). A rival seen off sends its old signboard with the purse: a decoration to hang by the
    bar, worth beauty, with its name and the score in its description.
10. ~~**A rival comes to eat.**~~ Done 13 Dec (cloud). A quadrum after a feud ends, the old rival's owner comes as an ordinary diner: five
    stars from them is written on the scroll beside their bar's name and doubles its beauty there.
11. **Asked to stay.** On the poached cook's last day, if their mood has been good, a letter offers to keep them for good for more silver; refusing sends them home with a kind word for the bar.
12. **The cook's old recipe.** A poached cook brings one dish style from the rival: while they work here, plates of that style score a little higher, and a colonist cook who works beside them keeps half of it after they leave.
13. **Name over the door.** A cook loyal to the house can be given the bar's sign: a gizmo adds "kitchen of NAME" under the bar's label, their plates there score a little higher, and they take it hard if another cook is named instead.
14. **The loyal cook vouches.** While a loyal cook works the bar, a new colonist cook with less skill learns Cooking a little faster there, and is never the one the rival picks.
15. **The inspector's usual.** An inspector who has written three lines on the certificate asks for the same dish each time: have it on the board on inspection day and one fault is overlooked.
16. **Word from the inspector.** After a line on the certificate, the inspector tells the next bar along: for five days one extra diner a day comes saying the inspector sent them, and tips a little more.
17. **The certificate travels.** A gilt certificate moved to a second bar counts half its clean bills there for a season, so a new bar opens with some of the old one's name with the inspector.
18. ~~**The spotless year.**~~ Done in round 1662. Four clean bills inside one year with no fine between them: a message at the last, and the bar's diners are a little less put out by a long wait for the rest of the year.
19. **The slop pail.** A small pail building by the back door: food cleared from the ring goes into it in place of a stockpile, and the cat or a pen animal within reach eats from it.
20. **Ready for the visit.** When the ring has no filth and nothing going off on the eve of the inspection, a quiet message says so once, and the host goes into the day a little calmer.
11. ~~**Asked to stay.**~~ Done 13 Dec (cloud). On the poached cook's last day, if their mood has been good, a letter offers to keep them for good for more silver; refusing sends them home with a kind word for the bar.
12. ~~**The cook's old recipe.**~~ Done 13 Dec (cloud). A poached cook brings one dish style from the rival: while they work here, plates of that style score a little higher, and a colonist cook who works beside them keeps half of it after they leave.
13. ~~**Name over the door.**~~ Done 13 Dec (cloud). A cook loyal to the house can be given the bar's sign: a gizmo adds "kitchen of NAME" under the bar's label, their plates there score a little higher, and they take it hard if another cook is named instead.
14. ~~**The loyal cook vouches.**~~ Done 13 Dec (cloud). While a loyal cook works the bar, a new colonist cook with less skill learns Cooking a little faster there, and is never the one the rival picks.
15. ~~**The inspector's usual.**~~ Done 13 Dec (cloud). An inspector who has written three lines on the certificate asks for the same dish each time: have it on the board on inspection day and one fault is overlooked.
16. ~~**Word from the inspector.**~~ Done 13 Dec (cloud). After a line on the certificate, the inspector tells the next bar along: for five days one extra diner a day comes saying the inspector sent them, and tips a little more.
17. ~~**The certificate travels.**~~ Done 13 Dec (cloud). A gilt certificate moved to a second bar counts half its clean bills there for a season, so a new bar opens with some of the old one's name with the inspector.
18. ~~**The spotless year.**~~ Done in round 1662. Four clean bills inside one year with no fine between them: a message at the last, and the bar's diners are a little less put out by a long wait for the rest of the year.
19. ~~**The slop pail.**~~ Done 13 Dec (cloud). A small pail building by the back door: food cleared from the ring goes into it in place of a stockpile, and the cat or a pen animal within reach eats from it.
20. ~~**Ready for the visit.**~~ Done 13 Dec (cloud). When the ring has no filth and nothing going off on the eve of the inspection, a quiet message says so once, and the host goes into the day a little calmer.
21. ~~**Wet floor.**~~ Done in round 1500. For an hour after the mop has been round, a diner walking in may slip (a small stumble and a laugh from the bar, no injury): a short good memory for those who saw it and a short bad one for the one who slipped.
22. ~~**The apprentice's bucket.**~~ Done 13 Dec (cloud). With a mop and bucket by the bar, an apprentice with nothing to do mops by themselves and learns a little Social from the regulars who talk to them as they work.
23. ~~**Season box on the prep list.**~~ Done 13 Dec (cloud). Bills the catch board's prep list writes are ticked "fish in season only" by themselves when the board's own toggle says so, and the list notes which plates wait for a fish to come into season.
24. ~~**Best of the tank.**~~ Done 13 Dec (cloud). A second tick box on a dish bill, "finest fish first": among allowed fish the cook reaches for the highest grade in stock before the nearest.
25. ~~**In store on the calendar.**~~ Done 13 Dec (cloud). On the calendar page each fish at its best this season shows how many are in store beside its name, and those with none are marked so the fishers know what to go for.
26. ~~**Next season's notice.**~~ Done 13 Dec (cloud). Three days before the season turns the board gains a line naming the fish about to come into their best and the style about to come into fashion.
27. ~~**All the firsts.**~~ Done 13 Dec (cloud). Serving the first plate of every fish of a season before it ends is a feat: a letter, a point of reputation at each bar, and a line on the fame scroll with the year and season.
28. ~~**The first is saved.**~~ Done 13 Dec (cloud). A gizmo on a stack of in-season fish whose first is still pending, "keep for the first plate": cooks will not use it for anything but a bar order, so the triple tip is not lost to a colonist's lunch.
29. ~~**Farewell on the board.**~~ Done 13 Dec (cloud). In a season's last three days the catch board names the fish about to go out and how many of each are in store, under "last of the season".
30. ~~**Kept for next year.**~~ Done 13 Dec (cloud). A regular whose usual is a seasonal fish and who is served it on the first day of its season the year after says so: a strong good memory and a note in the guest book.
31. ~~**The wedding photograph.**~~ Done 13 Dec (cloud). After a wedding under fireworks the couple leave a small framed picture: a wall item for the bar, worth a little beauty, whose inspect text names them and the day.
32. ~~**Fireworks to order.**~~ Done 13 Dec (cloud). A crate of fireworks can be made at the crafting spot; with one in the bar's stock on a festival or wedding night the bursts go up at four stars in place of four and a half, and the crate is used.
33. ~~**The children's fireworks.**~~ Done 13 Dec (cloud). A child of the colony who watches the fireworks takes a stronger memory and, the next day, a little growth: they talk of nothing else.
34. **Fireworks seen from the sea.** Crew on a boat within sight of the bar when the fireworks go up get the memory too, and a visiting ship that saw them sends its people ashore to the bar the next evening.
35. ~~**Somebody at the stall.**~~ Done 13 Dec (cloud). With the apprentice free on a festival night they stand at the stall: sales come every twenty minutes in place of thirty and the apprentice learns a little Social from each.
36. ~~**Stall on market day.**~~ Done 13 Dec (cloud). When a trade caravan is on the map the stall sells one ordinary plate an hour to its people at the plain price, festival or not.
37. ~~**Lights on the lanterns.**~~ Done 13 Dec (cloud). On a festival night every bar lantern within six cells glows in the night's colour too, and each one lit adds a little to the beauty of the room until closing.
38. ~~**The festival year.**~~ Done 13 Dec (cloud). Keeping all four festivals in one year with fireworks at each is a feat: a letter at the fourth, a line on the fame scroll, and the bar's name rises by five.
39. **The set is asked for.** Once a legendary tea set is on the scroll, now and then a visitor comes for the ceremony alone, asking for the set by name: no dish, a good fee, and a point of reputation.
40. ~~**A chipped cup.**~~ Done 13 Dec (cloud). A ceremony made by a host with low Art or in a foul mood may chip a cup: the set drops a quality, with a message, and a host who chips a named set takes it hard.
41. ~~**Their own cup.**~~ Done 13 Dec (cloud). A regular who has had the ceremony has a cup of their own in the jade set: the regulars list marks them, and on each later visit the host pours them tea from the pot unasked, half a star, if there is tea.
42. **Ceremony day.** Once a season the host may hold the ceremony for all honoured regulars at once (a gizmo): they are invited for one evening, the tea is poured for each, and the bar's name rises a point for every one who came.
43. ~~**Running low.**~~ Done 13 Dec (cloud). When a side the bar sets out (wasabi, soy, matcha, pickles) is down to its last three in the stock ring the board alert names it once a day, so it can be made before it runs out.
44. ~~**The last of the matcha.**~~ Done in round 1620. The diner who gets the very last matcha in the bar's reach is told so by the host: a small good memory for them, and a message to the colony that there is none left.
45. **Sweets for the children.** A child who comes in with a family party is given a matcha sweet without charge when there is one: the parents tip a little more and the child remembers the bar.
46. **A box to take home.** A magnate who had a matcha sweet may buy a box of six to take away, if the bar has them: a tidy sale, and word of the bar travels (a point of reputation, once a season).
47. **The cook's cup.** A cook who has had tea before opening five days running asks for their own cup: a small lasting good mood while tea is in the ring at opening, and a small bad one the first day it is not.
48. **Tea for the apprentice.** With a third cup in the ring the apprentice drinks too, and for that evening learns from the host half as fast again.
49. ~~**A word from a regular.**~~ Done in round 1671. A regular seated while the host is rattled notices and says something kind: the host is steadied for the rest of the night, and the regular's bond with the bar grows.
50. ~~**The apprentice steps in.**~~ Done in round 1672. When the host is rattled and there is an apprentice, the apprentice takes the first long wait of the night themselves: no extra half star, and a little Social learnt.
51. **The warming pot.** A small pot stand for the counter that keeps sake warm without a fire in the ring, in any cold weather (outdoors under 5 degrees), burning a little wood a day.
52. **Cold sake in summer.** In summer a bar with an ice block in its ice box serves its sake chilled: the review says so, and diners with rich purses tip a little more for it.
53. **Syrup on the ice.** With a jar of berry syrup (a new small recipe from berries) in reach the shaved ice goes out red: every purse is offered it, and it sells for double.
54. **The ice seller's bell.** With the festival stall in the yard, shaved ice is sold from it on any summer afternoon to passers-by, a cup an hour, with a small bell sound.
55. **Friends at the door.** A friend of the house is never kept in the queue: they are seated before strangers, and a full bar finds them a stool at the end if there is one free anywhere within reach.
56. **The friend brings a guest.** Once a season a friend of the house brings somebody new, who orders what the friend orders and becomes a regular after one good visit in place of the usual run.
57. **The runner's news.** The runner who carries a note comes back with word of the town: the catch board gains a line for a day naming which kind of diner is most likely tomorrow.
58. **Paid by post.** A regular reminded who cannot come within the five days sends the silver by the next trader of their people: the tab is settled without a visit, less a tenth for the trader.
59. **The slate on the wall.** A small chalk slate building by the bar lists the running tabs by name; guests who read it tip a little more, and a regular whose name is top of it for a season is embarrassed into settling.
60. **Interest waived.** A button in the ledger waives a season's interest for one regular: they come back sooner for a season and say so in their next review.
45. ~~**Sweets for the children.**~~ Done 13 Dec (cloud). A child who comes in with a family party is given a matcha sweet without charge when there is one: the parents tip a little more and the child remembers the bar.
46. ~~**A box to take home.**~~ Done 13 Dec (cloud). A magnate who had a matcha sweet may buy a box of six to take away, if the bar has them: a tidy sale, and word of the bar travels (a point of reputation, once a season).
47. ~~**The cook's cup.**~~ Done 13 Dec (cloud). A cook who has had tea before opening five days running asks for their own cup: a small lasting good mood while tea is in the ring at opening, and a small bad one the first day it is not.
48. ~~**Tea for the apprentice.**~~ Done 13 Dec (cloud). With a third cup in the ring the apprentice drinks too, and for that evening learns from the host half as fast again.
49. ~~**A word from a regular.**~~ Done in round 1671. A regular seated while the host is rattled notices and says something kind: the host is steadied for the rest of the night, and the regular's bond with the bar grows.
50. ~~**The apprentice steps in.**~~ Done in round 1672. When the host is rattled and there is an apprentice, the apprentice takes the first long wait of the night themselves: no extra half star, and a little Social learnt.
51. ~~**The warming pot.**~~ Done 13 Dec (cloud). A small pot stand for the counter that keeps sake warm without a fire in the ring, in any cold weather (outdoors under 5 degrees), burning a little wood a day.
52. ~~**Cold sake in summer.**~~ Done 13 Dec (cloud). In summer a bar with an ice block in its ice box serves its sake chilled: the review says so, and diners with rich purses tip a little more for it.
53. ~~**Syrup on the ice.**~~ Done 13 Dec (cloud). With a jar of berry syrup (a new small recipe from berries) in reach the shaved ice goes out red: every purse is offered it, and it sells for double.
54. ~~**The ice seller's bell.**~~ Done 13 Dec (cloud).
55. ~~**Friends at the door.**~~ Done in part 13 Dec (cloud): the queue, not the stool. A friend of the house is never kept in the queue: they are seated before strangers, and a full bar finds them a stool at the end if there is one free anywhere within reach.
56. ~~**The friend brings a guest.**~~ Done 13 Dec (cloud).
57. ~~**The runner's news.**~~ Done 13 Dec (cloud).
58. ~~**Paid by post.**~~ Done 13 Dec (cloud).
59. ~~**The slate on the wall.**~~ Done 13 Dec (cloud).
60. ~~**Interest waived.**~~ Done 13 Dec (cloud).
61. ~~**The clean slate drink.**~~ Done in round 1627. A regular who clears their slate on settling up day is stood a cup of sake if one is in reach: a good memory for them, and they come back sooner next quadrum.
62. ~~**Settling up lanterns.**~~ Done 14 Dec (cloud): BarSettlingLanterns.cs. Lanterns in reach on settling up day: open an hour past closing, reviews +0.25 star under them, the stall sells to guests from five with no trader, a message once a day.
63. ~~**Find a regular.**~~ Done in round 1588. A small text box over the regulars' table filters the rows by name or usual as it is typed.
64. ~~**The card in the hand.**~~ Done 13 Dec (cloud).
65. **The note in the post.** The cook really writes the note: a short job at the bar's counter with a brush, a little Social experience, and the letter leaves with the next caravan or visitor of that faction.
66. ~~**Word of the lapsed.**~~ Done 13 Dec (cloud).
67. **Keeping the seat.** While a gold-card regular is on the map their named seat is held for them: nobody else is seated there until they have eaten or left.
68. **Polish the brass.** The brass plates dull over a season; a colonist cleaning near the bar polishes them, and polished plates add a little beauty at each named seat.
69. **Two at the counter.** A gold-card regular and the friend they brought are seated side by side when two neighbouring seats are free, and each review is a quarter star better for the company.
70. **The friend's thanks.** A friend made a regular by their first order leaves a small gift of silver for the gold-card regular's tab, and says who it is for.
71. ~~**The one that got away.**~~ Done 13 Dec (cloud). Now and then a skilled fisher hooks something better than they land: a mote and a memory, and the catch board notes the day's near miss.
72. ~~**Teaching the eye.**~~ Done 13 Dec (cloud). A fisher who lands a prize or legendary fish gains a burst of Animals experience, and one watching from close by a little too.
73. ~~**Admiring the trophy.**~~ Done 13 Dec (cloud). Diners waiting for a seat near a mounted trophy pass the time looking at it: the wait counts for less, and one in ten asks who caught it, which pleases that colonist if they are on the map.
74. **The fisher's wall.** Three trophy boards mounted by one bar, each a different look, make a set: the ledger names it and visiting parties come a little more often.
75. ~~**Chalked on the sign.**~~ Done 13 Dec (cloud). While a specimen of the day is in store the signboard chalks a star beside the price, and wealthy guests are drawn to that bar first.
76. **Shown at the counter.** The host carries the specimen of the day to the counter before cutting it: a short job, and every seated diner who sees it thinks a quarter star better of their own plate.
77. **The apology walked.** The host sent to apologise really leaves: they walk to the map's edge, are gone the half day, and walk back in, tired but glad of it.
78. **A gift with the apology.** If a fine dish or a bottle of sake is in reach when the host goes to apologise they take it along: the complaining faction's goodwill rises a little as well.
79. ~~**A clean month.**~~ Done in round 1587. Thirty days with nothing new in the complaint book is noted on the ledger, and the staff share a small good mood for it.
80. **Answering the book.** Each entry in the complaint book can be answered once: a small sum of silver is sent, and half the time that diner comes back willing to try the bar again.
81. **The writer returns.** Whoever wrote the first page, if they are still alive and come again, is recognised at the door: their plate is on the house and they write a second line beneath the first.
82. **A book filled.** When the guest book reaches a hundred entries it is bound and shelved as an item of some value, and a fresh book begins with the old first page copied in.
83. **Answered in the margin.** Instead of tearing the page out, a host with Social 12 may answer a scrawl in the margin: the beauty comes back, no reputation is lost, and readers of the book are amused.
84. ~~**Minding the book.**~~ Done in round 1557. While a host is at the bar within six cells of the guest book, a walkout thinks better of scrawling in it.
85. **The cook's own page.** The ledger's staff section counts each cook's entries in the guest book, and the one with most is named the book's favourite.
86. **Read aloud to the kitchen.** A host who reads an entry naming another cook tells them of it if they are on the map: the cook gets half the mood without going to the book.
87. **A lamp for the reader.** A lantern within two cells of the reading chair makes an evening's reading count half again as much, and readers stay to the end of the hour.
88. ~~**Reading together.**~~ Done in round 1595. Two chairs by the guest book let two colonists read at once; doing so they talk about what is written and think better of each other.
89. ~~**A star lost.**~~ Done in round 1499. Losing a whole star is marked too: a quiet message, the staff are a little low for a day, and winning it back within a season is remembered gladly.
90. ~~**Stars on the ledger.**~~ Done in round 1514. The ledger's heading draws the same gold stars beside the reputation number, with the points still needed for the next half star.
91. ~~**Back in an hour.**~~ Done 13 Dec (cloud). A bar that is sold out with a cook at work on its bills shows "more coming" instead, and queueing guests wait half as long again before giving up.
92. ~~**The shutters.**~~ Done in round 1567. A bar that is shut or on its day off is drawn with wooden shutters across the counter instead of only the small closed sign.
93. **A truce on prices.** After a price war the ledger offers a truce: both bars hold their markup for five days, and if they do the lost reputation comes back.
94. **The dearest in town.** A bar whose markup has risen three days running while its reviews stayed at four stars or better is talked of as worth it: wealthy guests come first to that bar.
95. **A shared board.** Sister bars may share stock: a diner at one whose wish is not in its ring is served from the sister's, carried over by her host if both hosts are at work.
96. **Sisters' night.** Once a season sister bars hold a joint evening: both are half price for regulars of either, and each gains a point of reputation for every five plates served between them.
97. **A cup for the toast.** If sake is in reach when the toast is proposed, a bottle is opened for the room: the toast lasts two hours and everyone seated has a good memory of it.
98. **The second longest.** If the longest-standing follower is not on the map on followers' night, the next one who is takes the toast in their name.
99. **Followers remembered.** A follower's faction's visitors now and then include that follower again, the way regulars come: one in three visits, so a lone bar's following is seen as well as counted.
100. **The following on the ledger.** The ledger lists the bar's following by name with the day each joined, and marks those who have since become regulars.
101. **Watching the knife.** A diner seated within three cells of the cook at work watches them: joy for the diner, and a quarter star if the cook's skill is twelve or more.
102. **Whose order it is.** The cook at work is making the dish the longest-waiting diner's taste asks for when the bill allows it, and that ticket alone glows.
103. **Orders on the ledger.** The ledger shows what is on order for the bar right now: each dish, the counter it is at, and whether a cook has started it.
104. ~~**Tidy the pointed fish.**~~ Done in round 1543. The bill made for a pointed-at fish is taken off too when that diner leaves unserved, and the fish stays in the tank.
105. **Yours next time.** A diner whose pointed-at fish went to somebody else is promised it: on their next visit a dish of that fish is held back for them if one is in stock, and the grudge is forgotten.
106. **The host steps in.** A host with Social 10 notices when two diners want the same last fish and gives it to the one who pointed, offering the other a cup of sake instead.
107. **One fish off the stack.** When a fish is spoken for and it lies in a stack of several, one is split off into its own place in the tank so the rest stay free for the kitchen.
108. **Do not touch.** A colonist who would haul away or eat raw a fish that is spoken for leaves it be, the same as the cooks do.
109. **The bell for feeding.** A minute before the feeding hour the bar's bell is rung: diners in the queue are seated first if there is room, and colonists at leisure nearby stroll over to watch.
110. **The big one takes it.** At a feeding show the best specimen in the tank is named in the message, and the diner who pointed at that fish is the more pleased with it.
111. ~~**Thin fish.**~~ Done in round 1661. A tank left starved for a week does the opposite of fattening: the fish in it drop a specimen grade, once, and say so.
112. **The fat one on the slate.** A fattened fish that is made the specimen of the day is written on the slate as "tank-fattened", and its plate tips a little more.
113. **Light on the water.** The ripple on a tank is drawn live by the bar's map drawing: two faint bands that drift slowly across the water, brighter on a show tank with its lamp.
114. **An empty tank says so.** A tank by a bar with no fish in it for a day gets a line in the bar's text and takes nothing from prices, but a diner who looks at it gives no half star for the tank either.
115. **A splash for the food.** At the moment the tank is fed a small splash and a soft plop are heard at the tank, and the trimmings are seen for a second on the water before the fish take them.
116. **Shy of the glass.** When a colonist or diner stands right against a tank, the fish drawn in it keep to the far side until they have gone.
117. ~~**The old plate goes cheap.**~~ Done in round 1644. A dish held back from the critic or a magnate is marked down: the next pauper or ordinary diner to take it pays a third less and does not mind its age.
118. ~~**Oldest first for the house.**~~ Done in round 1560. The staff meal and the host's plate before service take the oldest dish in the ring first, so the fresh ones are left for the diners.
119. **Off the boat on the slate.** While a dish straight off the boat stands in the stock, the slate says "landed this hour" under the specimen of the day, and one more walk-in comes for it.
120. **The fisher is thanked.** When a plate straight off the boat earns five stars, the review names the colonist who landed the fish as well as the cook, and the fisher is pleased for a day.
121. **Rescue them all.** The cold chain alert's own text gets a button: every live fish it lists is sent back to a tank in one click, each by the nearest free hauler.
122. **Top up the stack.** "Back in the tank" also uses a part-full stack of the same fish, grade and look in a tank when no cell is empty.
123. **A full tank on the catch board.** The catch board says when every tank on the map is full, so the fishers are not sent for live fish that will only lie out.
124. **Room for the pointed-at.** When the tanks by a bar are full and a rare fish is landed, the commonest stack in them is the one the game is told to take out first for the kitchen.
125. **Straw will do.** Hay packs an ice house as well as wood does: 40 hay in the room counts the same as 20 wood.
126. **The ice house on the cellar book.** The cellar book's line for cut ice says how many of the housed blocks are packed, and how many days the soonest to melt has left.
127. **The started block melts.** Cups left in a block the bar has started for the drinks are lost at the end of the day unless the bar has an ice box in its ring.
128. **Ice on the slate.** On a hot day with ice at the bar the slate says "sake over ice today", and one walk-in in five who would have passed comes in for it.
129. **What the sides cost.** The ledger's house section adds up what the extras handed out this season were worth at market price, beside what they earned in tips.
130. **Sides for the right purse.** Each extra on the switchboard can be set to "everyone", "wealthy and up" or "off", so paupers are not given the ambergris nor magnates left without the shaved ice.
131. ~~**Cold day, hot plates.**~~ Done in round 1653. Under freezing the other way round: diners ask for stew, hotpot and anything off the grill, and a raw plate with nothing warm to go with it loses a quarter star.
132. **The heat on standing orders.** On a day over 30C the morning's standing orders leave out stews and grilled dishes and order that many more raw plates instead.
133. **Alive, please.** A tick beside "Send for what is short": the marked fish are only scooped alive, never shot, so they go to the tank and not the larder.
134. **The shoal called in.** When the board's alert is on and a shoal of a fish on the "to dive for" list comes up, the letter says so and offers the mark in one click.
135. **A week of demand.** The catch board's full reading has a page with each bar's sales by fish over the last seven days, a row a fish, so a run on one kind is seen before the store is empty.
136. **Short against demand.** A fish a bar sold three or more plates of yesterday, with none in store today, goes on the board's "to dive for" list by itself.
137. **Par follows sell-through.** A button under "Match yesterday": set each dish's par to what it sold a day on average over the last three, rounded up, and to nothing for a dish marked "over".
138. **Thrown away.** The bar counts dishes that rot or are destroyed in its stock ring, by dish; the ledger lists them for the season beside what was sold.
139. **Jump to the table.** The standing-orders message, clicked, goes to the table that was given the most plates that morning instead of to the bar.
140. **Orders unmade by noon.** At noon the bar looks at the morning's orders: any still wholly unmade is named in one message, with the table, so a cook can be found before the evening.
141. **Their own regulars.** A host in their own right who covers the bar is known to the regulars: the host's memory of faces does not wait for the host, and diners they served alone often ask for them by name.
142. **The apron handed over.** When an apprentice becomes a host in their own right, the host gives them an apron of their own: a small ceremony at closing, a good memory for both, and a line in the guest book.
143. **Asked for by name.** A regular who is known to the stand-in but not to the host sometimes waits for the stand-in's day on the rota, and comes then rather than the day before.
144. **Both faces on the card.** A regular's card in the ledger says who at the bar knows them: the host, the stand-in, or both.
145. **A hand for the cook.** When a rushed plate cooked in sight of the bar earns five stars, every diner who watched it made tips a tenth more, and the host is pleased for a day.
146. ~~**The best seat.**~~ Done in round 1596. The seat nearest the counter where the host cooks is the one the wealthy and the critic take first when it is free.
147. **A lie-in.** A host worn out by rushing who is given the morning off (the apprentice's day on the rota, or a late opening) is fresh by the evening: the slow plate is forgiven.
148. **Rushes on the ticket.** The order ticket of a diner whose plate is being rushed shows a small running figure, so it is seen at a glance which wait the host has gone to end.
149. **Their mind made up.** A diner who read the menu in the queue orders the dish they picked there if it is still in the stock when they sit, and the wait for it counts three quarters.
150. **A queue at the stand.** Only one queuer reads the menu at a time; a second who comes up waits a step behind, and the mote says "waits for the menu".
151. **Chalk your own.** A button on the menu stand to chalk a special by hand: any dish on the menu, for the day, in place of the house dish; it sells as the special does and the count is kept.
152. **Rubbed out.** When the last plate of a chalked special is sold, the host rubs it off the stand: a note over the stand, and no diner is led to ask for what is gone.
153. **Come back at eight.** One who is told the wait and goes is given a time: they are first in the queue if they come again that evening after the hour named, and the bar keeps the promise or loses a point.
154. ~~**A longer bench, a longer queue.**~~ Done in round 1654. With two benches by the bar the queue may be six long instead of four, and the wait told at the door is the true one for the fifth and sixth.
155. ~~**Signs the book while waiting.**~~ Done in round 1568. A ticket holder who goes to look at the guest book leaves a line in it about the wait, kind or not by how long it has been.
156. **Points from the queue.** A ticket holder looking at the tank picks their fish there and then: when they sit, it is already pointed at and, if the bar cooks to order, already ordered.
157. **Something from the old place.** When the house moves, one thing is carried over by hand at the reopening: the host hangs the old noren or sets the old bell on the new bar, with a note, and the regulars' line is about that.
158. **A new room, a new look.** The first critic to visit after the house has moved writes of the new room: beauty within the bar's ring counts double in that one review.
159. **Word from the first house.** A regular of the first bar who eats at its branch says how it compares
    in their review; a branch that out-stars the first house for a quadrum is told so.
160. **Sent over from the first house.** A branch that runs out of a fish the first bar has in stock may
    have a plate's worth carried over by a hauler, once a day.
161. **Pick the host's post.** The same for the host: a bar against a wall may have its host stand at either
    end, chosen by clicking, with the plates passed along.
162. **Passing the plates.** With the second post more than two cells from the host, plates are passed hand to
    hand: a small mote between the two, and the far seats are served a moment later.
163. **The slower hand.** The tally leans on skill: the second host takes the next plate only if their
    Cooking or Social is within four of the host's, else the host takes two in three.
164. **Tally on the wall.** A chalk tally board beside the bar shows the week's plates for each of the two,
    and a diner now and then remarks on who is ahead.
165. **The gardener's due.** Whoever harvested a garnish served "picked this morning" is named in the review
    and gets a small lift when it earns four stars or more.
166. **Out of season.** A garnish served in winter that was picked that morning (from a heated room) is
    remarked on: a quarter star and a line in the review.
167. **Revived in water.** A limp garnish stood in a bowl of water by the bar for half a day is crisp again,
    once: it counts as plain, not wilted, and cannot be revived twice.
168. **Use the old first.** The host sets out the oldest garnish in reach that is not yet limp before a fresh
    one, unless the diner is a critic, who gets the freshest.
169. **Three pots.** The herb shelf shows which of its three herbs were used most this quadrum, and one used
    on ten plates in a day is picked bare: no sprig of that herb until the next watering.
170. **The wrong herb.** A critic notices a plate sent out with no herb when the shelf has drooped: no
    penalty for others, a quarter star off from the critic, and a line saying what was missing.
171. **Frost kills.** A herb shelf left frozen three days running loses its pots: it must be replanted (a
    short job for a grower, with ten radish or scallion) before it gives anything again.
172. **By the window.** A herb shelf within two cells of a window or under open sky by day grows faster: its
    watering lasts three days, not two.
173. **Old brine.** A crock that has turned out three batches without being emptied has a seasoned brine:
    its pickled fish is good quality, not normal, and the pane says so.
174. **Crock in the cellar.** A crock standing between 0 and 10 degrees pickles in four days, not five; above
    30 it takes seven and the pane warns of it.
175. **A second dish of pickles.** A pauper who liked the pickles asks for another dish to take away; given
    (if two or more are in reach) they come back within three days and bring somebody with them.
176. **Pickles for the queue.** With a crock of pickles in reach, those waiting longest in the queue are
    handed a dish: their wait is forgiven as a tasting plate's is, at a pickle's cost.
177. **Paid on the spot.** A tasting plate is paid for when it is set down, not with the meal, so one who
    walks out afterwards has still paid their six silver.
178. **The tasting plate that sold the meal.** A diner whose tasting plate was of the fish of the day orders
    that fish when their turn comes, if there is a plate of it, and says why in the review.
179. **The critic notices the bill.** A critic given anything on the house writes that they were, and their
    review counts for half as much reputation either way: they cannot be seen to be bought.
180. **A round for the queue.** A button, once a day: everyone queueing is given a tasting plate on the
    house at once, their waits forgiven, at the cost of the sides.
181. **Keep the bottle back.** A tick on the menu: two-year soy is never made into sets below a count the
    player names, so the critic's bottle is not cooked away by a bill left on repeat.
182. **The set is noticed.** A wealthy diner given a two-year set tells their caravan: the next trader of
    that faction asks to buy a bottle of two-year soy at twice its price.
183. **A good year.** A cask that stood its whole season between 5 and 15 degrees makes a good year: the
    label says so and the bottle is worth a fifth more.
184. **The cask in the ledger.** The cellar book lists each named cask with the years it has bottled and how
    many bottles of each are still in store.
185. **Running low.** When the store of a kept thing a bar used yesterday will not last two days at that
    pace, the bar's pane says which, once a day, and the cellar book marks the line.
186. **A week of it.** The cellar book keeps seven days of each bar's use, saved, and shows the week's
    average beside yesterday's so one feast day does not frighten the cook.
187. **Bill to the mark.** A button beside a mark sets a "do until you have X" bill for that thing at the
    nearest bench that makes it, where one exists.
188. **Short by tomorrow.** A thing whose store, at yesterday's pace of use, will fall below its mark before
    tomorrow night is drawn amber, not red, and the board says "will be short of".
189. **Carried out by hand.** The courier walks to the crate itself, picks it up and carries it to the map's
    edge, so it can be seen going and can be waylaid on the way out.
190. **The house's mark on the crate.** A crate packed at a named bar shows the name on its label, and a
    buyer who receives three marked crates orders a size larger at a better price.
191. **A seat kept for the courier.** While a courier is on the way, the bar holds one seat free for them
    and serves them next whatever the queue, so the good word is not left to chance.
192. **The same face.** A faction whose courier was fed well sends the same courier next time; by their
    third run they are a regular, with a usual, and the order comes every six days, not eight.
193. **A standing order.** A faction that has asked for a house by name three times running makes it a
    standing order: the same bottles every ten days without a letter, until one is missed.
194. **Counterfeit.** Now and then a trader offers bottles under your house's name that you never filled;
    buying them out (or exposing them, with a named cask's label) protects the price of the real ones.
195. **Missing art check.** The startup check also counts the cooking textures it could not find and names
    the first five, so a blind-drawn picture that was never copied over is seen in the log.
196. **Check from the menu.** A button in the mod's settings runs the startup check again and shows its line
    in a message, for after a hot reload of defs.
197. ~~**The owl's corner.**~~ Done in round 1619. Night owls take the seat furthest from the door when it is free, and two of them
    side by side share the bottle: one bottle, both pleased.
198. ~~**Last bottle.**~~ Done in round 1558. When a night owl takes the last bottle in reach the host is told at once, and the
    pane shows "out of sake for the late shift" until more is brought.
199. **Trim the wick.** A lit lantern burns a little wood each late shift (one log a night from the ring);
    with none it gutters out at midnight and the pane says so.
200. **Seen from the road.** A lit lantern within sight of the map's edge draws one extra late visitor a
    night: somebody passing who was not coming here at all.
201. **The founder's portrait.** A house of three generations may hang its founder's portrait: a wall
    piece naming them, worth a quarter star to anyone of the line's regulars.
202. **Visiting the line.** Once a season the hosts of a line of two bars or more on one map eat together at
    the first house, closed to the public for the evening: a mood lift for each, and the pupils learn.
203. **The knife comes home.** If the pupil's bar is taken down or the pupil dies, the knife is carried back
    to the teacher's bar by whoever is nearest, and counts there.
204. **Sharpened by the teacher.** On the master's visit the teacher sharpens the knife if it is in reach:
    for the next twenty plates it is worth half a star, not a quarter.
205. **The room goes quiet.** While the master sits, diners at the bar wait without losing patience and
    whoever is seated beside them reviews half a star more generously if the master nods.
206. **A seat held for the master.** On the day the visit is due the best seat is kept empty from opening
    until they have come, marked with a small folded card.
207. **Carried by hand.** The pupil carries the plate to the teacher's bar themselves (a hauling job with
    the dish), and the teacher must be at their post to receive it.
208. **Every year.** After the first returned visit the two keep it up: once a year on that day each cooks
    for the other, and three years running is written on the fame scroll.
209. **The patron's toast.** Half way through their banquet the patron stands and says a few words: everyone
    seated gets a small lift, and the host a larger one if the evening is going well.
210. **Patron's usual.** The patron's first plate at each banquet is the same dish as their first perfect
    evening, if there is one in stock; having it ready is worth another half star from them.
211. **A better chair.** Replacing the patron's seat with one of excellent quality or better before the
    banquet turns the slight into a compliment: half a star up, and the patron says so.
212. **The patron's cushion.** The patron leaves a cushion on their seat after a third perfect evening: an
    item that lies on the stool, worth a little beauty, and its theft is a slight like the chair's.
213. **Screen moved.** A patron who gave the screen notices if it is not standing near the bar at their next banquet, and asks after it in the evening's letter (no penalty the first time, a quarter star the second).
214. **Sawdust on the floor.** A bag of sawdust (from the ripsaw's borings) scattered by the host at opening: filth in the ring counts for half with the diners that day.
215. **Answering the patron.** A "Write back" button after a patron's letter: the host spends an hour at the bar writing, and the next banquet's fee is a tenth higher. Unanswered letters do nothing.
216. **The friend's word.** The patron's friend, if served four stars or better, is named in the next banquet's letter as having spoken well of the bar; under three stars the patron's fee drops a tenth.
217. **Cake on the stand, drawn.** While a pressed cake is shown, the stand draws it under the dome (a second texture), and an empty dome otherwise.
218. **Stand for the birthday.** With the stand near, a regular's birthday cake is shown the day before: the regular comes for certain on the day, where otherwise they come by chance.
219. **A slice kept back.** A toggle on the bar: keep the last slice of any cake for the house, so the staff always get one even on a busy night (three slices go out instead of four).
220. ~~**Cake for the dishwasher.**~~ Done in round 1643. Whoever did the closing scrub that night gets a leftover slice ahead of the apprentice.
221. **One plate between two.** The couple seated side by side may order a platter between them: one platter from the stock feeds both, each reviews it, and it is paid for once at half as much again.
222. **Couples of the colony.** Two colonists who are lovers or married and both eat at the bar on the same evening are seated side by side when two neighbouring seats are free, and each gets a small mood lift for it.
223. **The child grows.** Each year after the first visit the child's portion grows: a half, then three quarters, then a full plate with a review of its own at five years, signed "the couple's eldest".
224. **A stool for the child.** A small high stool (a building) by the bar: with it standing the child sits and the parents' plates lose nothing when there is no sweet.
225. ~~**Alert the day before.**~~ Done in round 1610. The booking alert also shows from noon the day before a wedding, at low priority, so the cook has a night to answer it.
226. ~~**Drinks in the alert.**~~ Done in round 1639. The booking alert counts what there is to pour against a banquet that asked for a drink with every plate.
227. **Recommend another house.** When a wedding is turned down and the colony has a second bar with the hours for it, the couple are sent there instead and nothing is lost.
228. **Refuse the banquet late.** A booked banquet can be called off up to a day before for a quarter of what failing it costs, and the patron (if any) takes it as one imperfect evening rather than leaving.
229. **The plate on the map.** The household's brass plate is drawn as a small label under the last seat when the bar is selected, as the patron's reserved seat is.
230. **A second plate.** A bar of five seats or more may give a second household the seat next to the last, so two households can each have their own.
231. **Thanks to the household.** When a party sent by a household has an evening of four stars or better, the household hears of it: on their next visit they tip a tenth more, and say why.
232. **A poor word.** A party sent by a household that leaves under three stars tells them so: the household's next booking comes a few days later than it would have.
233. ~~**Read sooner.**~~ Done in round 1640. A host with Social 15 reads the party after a quarter of the hour, and one with Social 18 as soon as the seat is held.
234. **Send a runner.** With an apprentice free, an order on a held seat sends them to the map's edge to look for the party: they come back in a few minutes knowing which it is, whatever the host's Social.
235. **Stool put out.** While the standby stool is in use for a late party it is drawn opened out beside the last seat, and folded again at closing.
236. ~~**A drink while they wait.**~~ Done in round 1559. With sake or tea in reach, a late party put on the stool is poured one on the house and loses only a quarter star.
237. **The stand-in's thanks.** A regular who came on the cancellation list and had four stars or better remembers it: their next ordinary visit comes sooner and they tip a tenth more that once.
238. **Ask first.** A tick on the menu, "Offer cancelled evenings to regulars": off, the host leaves a cancelled evening empty, for a bar that wants the quiet.
239. **Cards with the label.** Reminder cards made while the bar has a house label carry it: a party sent one tips a twentieth more, "having the card to keep".
240. **A card for the regulars.** Once a quadrum the host may send a card to every regular out in the world: each is a little likelier to visit in the next five days. One card each.
241. ~~**The cook at the table.**~~ Done in round 1628. Whoever cooked most of the day's plates is asked to the last plates as well, and gets the thought with the staff.
242. **Nothing wasted.** A week of closings in which nothing in the bar's ring rotted earns the bar a line on the ledger and a point of reputation: "a careful house".
243. **Choose the host's plate.** On the menu, beside "The host eats before service", a choice of which dish they eat (plainest, finest, or the dish of the day), so the verdict can be aimed.
244. **The apprentice tastes too.** With an apprentice, both eat before service and the apprentice's dish earns a quarter star for its first diner when the apprentice is at the second post.
245. **Handing over.** At the swap on a rota day the outgoing server tells the incoming one who is in: regulars already seated when the two change places count as served by both that day.
246. **The second's favourite.** The regular the apprentice has served most asks after them when the host is on, and tips a tenth more on the apprentice's days.
247. **The board read by strangers.** A first-time diner who reads the rota board and comes back on the same server's day within ten days becomes a regular a serving sooner.
248. **Swap on request.** From the rota board, a "swap today" order: the two change places for this one day without touching the rota, once a week.
249. **Cushion on the stool.** The corner cushion becomes a choice on the corner's bar stool (a cushioned stool, built from a stool and cloth), so it sits where it belongs and is drawn there.
250. **Second plate, something else.** A regular staying for a second plate takes a different dish of the style they like when the stock has one, and says which they liked better.
251. **The tag handed on.** When the tagged regular has not come for thirty days the tag is taken down with a small sad note, and the next regular to reach ten plates has it.
252. **Polish the brass.** The closing scrub polishes the corner's tag and the household's plate: the next day their first plates each carry a quarter star, "the brass shining".
253. **Seen out together.** The regular being seen out walks to the door at the host's side (their leaving job waits for the host), and the two stop there a moment facing each other.
254. **The apprentice holds the bar.** While the host walks a regular out, an apprentice in the room steps to the post unasked and serves until the host is back.
255. **Who sent you.** A diner of a party that came on a regular's word says so in their review, and if they leave four stars or better the regular who spoke for the bar is told, and comes back a day sooner.
256. **The door bell.** A small bell on the door (a buildable): the host seeing a regular out rings it, and everyone seated thinks a little better of a house that sees its guests off.
257. ~~**A second round.**~~ Done in round 1529. A diner who had a drink with their snack and then waits half their patience again orders another, at the same price, and is a little merrier when the plate comes (a quarter star).
258. ~~**Dry snacks only.**~~ Done in round 1528. A tick on the menu to keep drinks for the plate: snacks then sell alone, for a bar short of sake.
259. ~~**The bowl says how full.**~~ Done in round 1515. The snack bowl has its own text when selected (portions in reach of its bar) and is drawn empty when there are none.
260. **Refill order.** When the bowl is down to five portions a counted bill for bar snacks is topped up at the nearest counter, as the staff meal is on standing order.
261. **Broth as doctoring work.** The carrying becomes a proper WorkGiver on the Doctor work type, so it obeys priorities and can be forced by right-click on the patient.
262. **Warm from the stove.** Broth carried from a pot lying within three cells of a lit stove is hot: the patient's lift lasts half as long again.
263. **A pot on the stove.** A pot of stock lying within two cells of a lit stove or campfire is kept hot: drunk for the cold it takes off half as much chill again.
264. **Stock for the road.** A caravan that sets out in freezing weather with pots of fish stock packed drinks one a day between them, and its members' cold tolerance is a little better on the road.
265. **Three-year miso.** Aged miso put back in the crock for thirty days more becomes old miso, black and rare: two stars in the soup, and traders pay well for it.
266. **The crock in the cold.** A miso crock in a room under ten degrees turns its miso in eight days rather than ten, and one over thirty degrees takes fourteen.
267. ~~**The glaze asked for.**~~ Done in round 1609. A diner whose taste is grilled and who is served miso-glazed fish says so in the review: a quarter star more, and a line about the glaze.
268. **Sweet glaze.** With matcha sweets' sugar in the stock, the glaze can be a sweet miso glaze: the same step, and children at the bar ask for it by name.
269. **The menu card.** A written menu card on the counter (crafted, like the reminder cards) lists the tasting menu: with one there, an ordinary diner may save up and take it once, tipping well.
270. **Menu of the season.** The tasting menu's plate is taken from the fish in season when there is one in stock, and the review says so: a quarter star.
271. ~~**The clock strikes.**~~ Done in round 1580. A bar clock chimes the hour softly while the bar is open; at the closing hour it chimes twice, and the last diners know to finish (patience is not lost to the closing).
272. ~~**Slow food.**~~ Done in round 1542. A diner whose trait is patient (or who is a regular) does not mind being rushed; an impatient one minds it twice as much.
273. **Cleaning on order.** When trimmings are short, a "clean fish for trimmings" bill can be added from the catch board's line with one click.
274. **Bones for the stock.** Fish frames left over from grilling go into fish stock as well as trimmings, half a pot more for every frame.
275. **The cook's own dish.** At the family meal with the cook there, the cook may bring a dish of their own invention: a staff meal of better quality, and the host tries it on the menu that night.
276. ~~**Leftovers for the cat.**~~ Done in round 1579. A staff meal left over after the family meal feeds the bar cat in place of the bowl that day.
277. **Aged sake on the menu.** A magnate may ask for a cup of the aged sake with the plate: priced at three times a plain cup, and a quarter star.
278. **The cellar book's year.** The cellar book counts down the sake rack's year as it does the casks, and warns a day before the bottles come out.
279. **The toasted regular's seat.** A regular who has been toasted three times is offered the named seat (the house seat) when it is free, without the player choosing.
280. **Toast returned.** A toasted regular now and then brings a bottle of sake from home on their next visit, left with the host for the closing drink.
281. **The bow remembered.** A cook called to the counter five times is spoken of by name in the trader's tales: visiting traders ask after them, and a caravan may bring a gift of fine fish for them.
282. ~~**Shy cook.** A cook with a shy or reclusive trait called to the counter is mortified instead: a small bad memory, and the applause is the same.~~ Dropped: round 493 already keeps shy cooks in the kitchen.
283. **The cook's day off.** On a day the followed cook is sick, away or resting, a few diners leave the queue on hearing it, and the board says so.
284. **Followers by name.** The guest book lists, under a followed cook, the three diners who have complimented them most.
285. **The ring's story.** A ring given back is engraved: the regular tells the bar who lost it and where, and the guest book keeps the tale; three rings given back and the bar is known as "the house that gives back the sea's things".
286. **Bottle in a belly.** Very rarely a fish has swallowed a stoppered bottle with a note: a map to a spot of sea where the next dive brings up a chest.
287. **The fish's favourite.** The fish that orders remembers which dish it liked best (the one it was fed on its brightest day) and taps for it by name on the board; feeding it that dish makes the glow last two days.
288. **The tank's tantrum.** A legendary fish that is not fed three days running splashes the water out of its tank: filth all round it and one diner soaked.
289. **What the drowned one left.** After a visit from the drowned reviewer a seashell or a tarnished coin from a wreck is found on the stool where they sat; three of them make a charm against drowning.
290. **The sea's bad review.** A one-star night from the drowned one and the sea is sulky: the next fishing trip from that map lands nothing but weed for a day.
291. **The pearl necklace.** Twelve sea pearls strung at a crafting spot make a necklace (apparel) that sea-people diners notice: they tip a fifth more to a host wearing it.
292. **Glass for the windows.** Two hundred sea glass melted at a smithy make a stained window for the bar room: beauty, and the light through it is green.
293. **Caught again.** A fish that got up off a plate and is caught again is "twice-caught": its dish is worth double, and diners tell the tale.
294. **The plate that waits.** A restless plate served to a diner before it gets up gives them a start: half a star off, or a whole star more if their taste is raw ("it was still moving").
295. **Making peace.** A cook with a grudge on them who releases a live fish of that kind back into the sea (a new "Release" order on a fish item at the shore) is forgiven: the grudge drops for a year.
296. ~~**Grudge trophy.** The legendary fish that held a grudge, when killed, leaves a jaw trophy for the bar wall naming the cook it hunted; diners love the story.~~ Done 14 Dec (cloud): BarGrudgeJaw.cs, OS_GrudgeJaw.
297. **The choir's conductor.** A colonist with music skill who sits by the humming tank at night "conducts" it: the hum turns sweet and every dream that night is a good one.
298. **Out of tune.** A sickly or scarred fish put in with the choir spoils it: the dreams that night are all bad and the diners say the tank "groaned".
299. **Ink letters.** A pot of squid ink and a cook with the artistic touch write the menu board in ink: menus written so are read by diners further off, and the queue grows.
300. **The ink fight.** A frenzied or ferocious inky creature hurt in melee squirts ink: everyone next to it is blinded for a few seconds (a short hediff that cuts sight).
301. ~~**The finale.** Two crates of fireworks in stock on a festival night of four and a half stars make a finale: twenty bursts in place of ten, the last all at once, and the bar's name rises by six in place of four.~~ Done 14 Dec (cloud): SushiBar.cs, finaleWorks.
302. ~~**A crate gone up.**~~ Done 14 Dec (cloud): the crate is its own thing class (Thing_FireworksCrate, BarCrateWentUp.cs) and goes off at the first touch of flame or a blast, before it can burn away: three bursts a crate in the stack (twelve at most), stuns everyone within three cells for 90 ticks, OS_CrateWentUp (-3, a day) for people; in a bar's reach, that bar's next festival is "the one where the crate went up", +1 name, once.
303. ~~**Mended with gold.**~~ Done 13 Dec (cloud).
304. ~~**The steady hand.**~~ Done 13 Dec (cloud).
305. **The cup on its hook.** The honoured regulars' own cups hang on a little rack drawn beside the jade set, one hook each; a regular who lapses has their cup turned down on its hook until they come back.
306. **A cup for the friend.** A regular with their own cup who brings the friend of a gold card has the friend poured tea from the same set, a quarter star more for both.
307. **The apprentice pours.** An apprentice who has had tea before opening ten days running may pour the ceremony themselves on a night the host is away: the same as the host's, less a quarter star, and a good deal of Social for them.
308. ~~**A cup left out.**~~ Done 14 Dec (cloud): BarCupLeftOut.cs. A regular with their own cup who dies or is struck off for good (not by joining) leaves their cup in BarWorld.cupsOut; from the next evening (17-23) a bar with the jade set and a regular within 14 cells sets it out: OS_CupLeftOut (-2, 3 days) for every regular there, and each thinks better of the others (OS_CupLeftOutTogether, +6 opinion, 15 days). Forgotten after 15 days if nobody came.
309. ~~**The syrup of the season.**~~ Done 14 Dec (cloud): BarSeasonSyrup.cs, OS_CitronSyrup and OS_AgaveSyrup (boiled at the counter or a stove: six citrons or ten agave fruit to four jars). In spring the shaved ice goes out, but only with syrup on it: citron first (yellow, a quarter star more to a diner whose taste is raw: "they like it sour"), then agave. In summer agave stands in when the berry jars are gone (amber; the ice bell takes it too). Agave keeps 60 days. Every cup at double. The red cup still wants berry. Counted with the berry cups (citronCups, agaveCups saved). The glow-garden syrup is left over as 377.
310. ~~**The child's red cup.**~~ Done 14 Dec (cloud): BarRedCup.cs; OS_TheRedCup (+4) for the child, and their people come asking for it in a later summer. A visiting child given shaved ice red with syrup remembers it as the best thing of the visit, and the party comes back in the next summer asking for it.
311. ~~**The pot for a guest.**~~ Done 13 Dec (cloud).
312. ~~**Warm stones.**~~ Done 13 Dec (cloud).
313. ~~**The ice for the children.**~~ Done 13 Dec (cloud).
314. ~~**The trader's letter.**~~ Done 14 Dec (cloud): BarTradersLetter.cs; the first of their people served that day or the next is read it, a quarter star better (in the review: the bar's patience is by seat, not by diner). A tab paid by post comes with a few lines from the regular, read out at the bar: the first diner of their people that day is told how they are getting on, and is a little more patient for it.
315. **The guest's own guest.** A regular won as a friend of the house's guest brings somebody of their own the next season, and the chain is remembered in the ledger: who brought whom, back to the first friend.
316. ~~**The runner gets it wrong.**~~ Done 14 Dec (cloud): BarRunnerGossip.cs; the morning-after line on the board, OS_GossipSoldAnyway (+2) or OS_GossipPotForNobody (-2) for the cook. One time in ten the runner's news is only gossip: the board says so the morning after, and the cook who made a pot of it for nobody takes a small bad memory, or a small good one if it sold anyway.
317. ~~**Rubbed off the slate.**~~ Done 14 Dec (cloud): BarRubbedOff.cs. A regular who settles a tab of 20 silver or more in full asks for their name rubbed off (OS_RubbedOffTheSlate, +2, a day); every other regular on the map with a tab running pays a tenth of it down on the spot (1 to 40 silver each). Once a day at each bar.
318. **The waiver remembered.** A regular let off a season's interest who later becomes a friend of the house brings it up at the toast: the bar's name rises a point, once.
319. ~~**The two of them together.**~~ Done 14 Dec (cloud), the teller's half star at any bar that day. A lapsed regular told by another who comes in with them on the same evening takes the stool beside them: half a star each for the company.
320. ~~**The card kept back.**~~ Done 14 Dec (cloud): BarKeptCard.cs, at fifty visits; OS_TheCardKept (+5), seated first, and whoever sees it shown is keen. A regular whose card shows a hundred visits is given a card of their own to keep, the bar's name stamped on it in gold: they show it at any bar of the colony's and are seated first there too, and a guest who sees it asks how to get one.
321. ~~**The board in order.**~~ Done 13 Dec (cloud).
322. ~~**The bones of the board.**~~ Done 13 Dec (cloud), but not the festival stall.
323. ~~**Bushi of the year.**~~ Done 13 Dec (cloud).
324. ~~**The bushi plane.**~~ Done 13 Dec (cloud).
325. ~~**The steady hand's cup.**~~ Done 13 Dec (cloud).
326. ~~**The fin re-steeped.**~~ Done 13 Dec (cloud).
327. ~~**The plane passed down.**~~ Done 13 Dec (cloud). A bushi plane that has shaved a hundred plates is worn to the hand of whoever drew it most: they shave a quarter star better with it, and if the plane passes to another cook the review says whose plane it was.
328. ~~**The fin saved for a friend.**~~ Done 13 Dec (cloud). A regular given hirezake on a night their friend is not at the bar may ask for the fin to be kept back dry: the next evening the friend comes, it goes into their cup, half a star more for them and a small memory for both.
329. ~~**The cup handed on.**~~ Done 13 Dec (cloud).
330. ~~**The jar at the festival.**~~ Done 13 Dec (cloud). The jar of stick cards can be carried to a festival and set out on the stall: guests at the stall read the cards, and the bar's name rises a little more than it would for the festival alone.
331. ~~**The plane left to the apprentice.**~~ Done 13 Dec (cloud). When the cook a bushi plane is worn to leaves the colony or dies, the plane passes to their apprentice if they have one: it is worn to the new hand in fifty plates, not a hundred, and the first plate shaved with it is reviewed in the old cook's name.
332. ~~**The fin that went round.**~~ Done 13 Dec (cloud).
333. ~~**A card for the jar.**~~ Done 13 Dec (cloud).
334. ~~**The plane's own name.**~~ Done 13 Dec (cloud).
335. ~~**The fin's own cup.**~~ Done 13 Dec (cloud). A regular who has been given a kept fin (328) and then gives one on themselves (332) is offered hirezake in a cup kept for it at the bar, lidded in lacquer: a quarter star, and the cup is lent to nobody else.
336. ~~**The ash glaze.**~~ Done 13 Dec (cloud).
337. ~~**Pele's tears on the counter.**~~ Done 13 Dec (cloud). A dish of Pele's tears set on a bar's counter catches the lamplight: at night it is a small light of its own, and a diner who asks what they are is told, and the evening is a little better for the story.
338. ~~**The cup that waits.**~~ Done 13 Dec (cloud).
339. ~~**Two cups, one fin.**~~ Done 13 Dec (cloud). Two diners who each have their own cup (335) and are at the bar the same night may ask for one fin between them: it goes in one cup, burns, and is moved to the other for the second pour (tsugizake for two), a quarter star each and a good opinion of each other.
340. ~~**Spicule glass.**~~ Done 13 Dec (cloud).
341. ~~**The slayer at the counter.**~~ Done 13 Dec (cloud). The colonist who struck the last blow at a leviathan is its slayer: when its dish is served with them by the bar, the diner asks how it was done and they tell it, half a star more.
342. ~~**The slayer's toast.**~~ Done 13 Dec (cloud).
343. ~~**A hunter of the deep.**~~ Done 13 Dec (cloud).
344. ~~**The place laid.**~~ Done 13 Dec (cloud).
345. ~~**The story bought.**~~ Done 13 Dec (cloud).
346. ~~**The eye in brine.**~~ Done 13 Dec (cloud).
347. ~~**The night of the deep.**~~ Done 13 Dec (cloud).
348. ~~**The bowl of the deep.**~~ Done 13 Dec (cloud).
349. ~~**The hall of the deep.**~~ Done 14 Dec (cloud). Three or more leviathans' trophies in one bar's reach: a hall of the deep, more stars for each, and the bar's name rises the first time it shows each new number.
350. ~~**The trophy's night.**~~ Done 14 Dec (cloud), without the half price.
351. ~~**The leviathan stock.**~~ Done 14 Dec (cloud), on the bowl of the deep's stock (backlog 348) rather than a new ingredient: any bowl of it, of one leviathan or three, counts as each one's first serving at that bar.
352. ~~**Name the dish.**~~ Done 14 Dec (cloud), without the cook's skill or the free meal.
353. ~~**The stock carried up.**~~ Done 14 Dec (cloud), with the same chance as at the pit bar rather than with the soup course.
354. ~~**Broth for the sick bay.**~~ Moved to 356, made smaller. A bowl of the deep fed to a colonist in a medical bed by whoever is tending them: the warmth for a day and a little faster healing, once a day; the patient remembers who brought it.
355. ~~**The slayer's bowl.**~~ Done 14 Dec (cloud), not halved when carried up: it is the slayer's tongue, not the bar's. When a leviathan's slayer is served a bowl of the deep with that leviathan's bones in it, they taste which fat is theirs: a quarter star more, a line in the review, and a good memory.
356. ~~**The patient's bowl.**~~ Done 14 Dec (cloud): carried by a doctor, as the broth is; injury healing x1.25 for a day, the warmth only if it is the bowl of the deep. (Was 354, made smaller.) The bowl of the deep can be carried to a colonist in a medical bed as a meal by whoever is tending them; eaten in bed it gives the warmth and a little faster healing (a day's hediff); once a day.
357. ~~**The bowl at the graveside.**~~ Done 14 Dec (cloud): carried by whoever thought most of the slayer, all colonists on the map remember it, every bar on the map gains a point. A bowl of the stock with the bones of a leviathan in it, set on the grave of the colonist who slew it, at the anniversary: the bar's name rises a little and everyone who sees it remembers them.
358. ~~**The stock pot that never empties.**~~ Done 14 Dec (cloud): the bones go in when a bowl is served, not made, and the legendary bowl is a third of a star better. The pit counter keeps a master stock going: each time a new leviathan falls and its bones go in, the stock gets one step deeper (a bowl of it remembers every leviathan ever added), up to a cap; after five, the bowl is legendary.
359. **The grave kept.** A slayer's grave that has had the bowl set on it three years running grows a little cairn of the leviathan's smaller bones; a visitor who sees it asks who lies there, and the bar's name rises when they are told.
360. ~~**The jaw that bites back.**~~ Done 14 Dec (cloud): in a thunderstorm, at night, once a night (one bar check in twelve), the best grudge jaw by a bar clacks shut: the nearest person within six cells is stunned a second and takes OS_JawClacked (-2, half a day); the cook it hunted, if on the map and they have cooked more of its kind since it died, takes OS_JawKnowsMe (-3, two days). Nothing lets a fish go, so leaving its kind alone stands in for releasing one. Jaws now keep their fish's def (older jaws: no cook memory).
361. **The finale remembered.** A child who watched a finale asks every festival after whether there will be another; the first festival night of the next year with two crates in stock, a colonist who was a child at the first finale lights the first rocket, and the bar's name rises a point more.
362. ~~**The crate that did not go up.**~~ Done 14 Dec (cloud): BarCrateSaved.cs. A colonist seen carrying a crate of fireworks with a fire within six cells has got it out: OS_GotTheCrateOut (+5, six days) and a message at once. That evening (18 to 23, the same day or the next), the first bar they stand within fourteen cells of with a regular there cheers them: each regular (up to six) stands them a drink (OS_StoodADrinkForTheCrate, +2 each, stacking at 0.75) and a little joy (0.05 each, 0.3 at most), and thinks the better of them (OS_CrateSaverRespected, social +6, twenty days). Kept in BarWorld (osCrateSaver, osCrateSaverName, osCrateSavedDay).
363. ~~**A jaw for the fishmonger.**~~ Done 14 Dec (cloud): BarGrudgeJaw.Fishmonger. A grudge jaw counts the stormy nights it clacks (osClacks). After three, a fishmonger passing the bar one afternoon asks for it, once: "a jaw that bites back", 800 silver. Selling takes the jaw and its story away. Keeping it raises the bar's name 2, and every review under it is 0.1 star better ("the jaw the house would not sell to the fishmonger"). The bar's text says it is not for sale, or how many storms it has clacked in. New idea 379.
364. ~~**The stool kept.**~~ Done 14 Dec (cloud): BarStoolKept.cs. The stool where a regular's cup was left out is not sat on by strangers for a season: a diner who takes it is told whose it was and moves along, and a regular who sits there on purpose on the anniversary is stood a drink by the house.
365. ~~**The slate's last name.**~~ Done 14 Dec (cloud): BarPaidUp.cs. The settling regular pays that meal in cash; diners at that bar get +0.25 star for the week; the first new tab gets OS_ChaffedUnderPaidUp (-1) and takes PAID UP down.
366. ~~**The lantern walk home.**~~ Done 14 Dec (cloud): BarLanternWalk.cs. Every regular who settles their slate under the settling up lanterns is remembered for the evening; at closing, if any did, they go home together with a lantern each (a message naming them, OS_LanternWalkHome +3 for a day to those still on the map), and the lanterns are out for the night (saved). From six the next morning they are back on the step, with 4 silver a lantern and up to 10 over in one of them.
367. **The runner's own taste.** A runner whose word turned out to be gossip twice is known at the bar for it: the board marks their news "(that runner again)", and the cook may let it pass; a runner who has been right five times running is trusted, and their news sells a quarter star better.
368. ~~**The red cup's own jar.**~~ Done 14 Dec (cloud): BarRedCupJar.cs. Once the red cup has been asked for three times at a bar (counted there, whether it went out or not), the host keeps a jar back under the counter: once a day a jar of berry syrup goes from the stock into it, up to three cups. A child at the bar has their ice poured red from it in any season, with ice in reach and nothing on the shelf, at double. The pane says how many cups are left. A colony child counts as well as a visiting one. New idea 378.
**The box that is light by morning.** Now and then, if a colonist with a low opinion of the host passes the strongbox in the night, a little silver is missing at closing, and the bar's text names no one, only says "the box was light".
**Coins that crawl home.** Sea coin left lying on the floor for two days slowly creeps a cell a day toward the nearest water, and is lost if it reaches it.
**Wearing it to work.** A cook who bought a piece of clothing with their tips and wears it behind the counter is noticed by the regulars: a small tip more from each regular who saw them buy nothing else all season.
**The sculpture that watches the till.** A small sculpture bought with tips and set within six cells of the bar is thought to bring luck: the first diner each night tips a little more, and if it is ever sold the staff are put out.
**The rat on the menu.** A dead rat left by the cat that nobody cleans for a whole day is, one night in ten, quietly served by a desperate apprentice as "river fish": a diner who eats it has a story for ever after, good or bad on a coin toss.
**The cat's audience.** A diner who sees the cat lay a present on the floor before them gives it a name of their own; the cat answers to it on their visits and they tip a little more.
**The kitten comes home.** A regular for life who dies or is lost leaves word with their faction, and in time a grown cat walks in at the back door alone and sits by the bowl: the bar has its cat back, and the staff are sad and glad at once.
**Cat tax.** Each regular who holds one of the bar's kittens sends a small tin of fish once a season, addressed to the mother; it arrives with a trader or a visitor and goes in the stock ring.
**Two cats, one counter.** When a grown kitten in a basket and the bar's own cat are both there, one night in five they fight: a dish is knocked off the counter (lost) and every diner laughs (a tenth more tip that evening).
**The cat show.** Once three regulars hold kittens, the bar can hold a cat show night from the menu: each brings their cat, the bar cat judges, and the winner's household is honoured.
**The kitten in the fish tank.** A kitten left near a show tank with live fish in it now and then falls in: a splash, a wet and furious kitten, the diners in fits, and one live fish gone from the tank.
**The kitten that picks.** A kitten that has grown up by the bar without being given away chooses one diner on its own: it follows them out to the edge of the map, and their faction sends a letter asking whether they may keep it.
**Frames that fall.** A framed first hung on a wall shaken by a raid's explosions, an earthquake or the whale's passing can fall: the glass breaks, the frame is ruined, and the bar's staff are put out until it is replaced by the next of its kind.
**The wall of lasts.** The last plate eaten by a regular who has died is framed too, by the staff unasked: a black frame that makes the room quieter, and a regular who sees it eats a little slower.
**The coin's new owner.** A stolen framed coin that nobody buys back is hung, so a trader later says, in the rival's own bar: from then the rival's paid diners come twice as often until it is bought back.
**Luck walks out.** For the days the framed coin is missing, small accidents happen at the bar: a plate dropped here, a bottle cracked there, one a day, until it hangs again.
**Lamp-lit by night.** After dark the bar's lantern really lights its furniture: a warm glow drawn over everything within three cells of a lit lantern, and diners seated in it stay a little longer.
**The painted screen's picture changes.** Each season the painted screen shows a different scene (cherry blossom, waves, red leaves, snow), and a diner who has seen all four mentions it in a review.
**The bottle that won't stack.** One sake bottle in fifty is the brewer's mistake, a bottle with a fish sealed inside: it never stacks with the others, and a magnate pays ten times for it.
**Tins on the shelf.** Stack pictures for the rest of the bar's goods: pickles in jars, miso in tubs, tea in tins, so a well-stocked bar looks it from across the room.
**The chime in a storm.** In a gale the chime clatters instead of ringing: diners are less patient, and if nobody takes it down (an order on the bar) a tube breaks and the bar wears a broken chime until autumn.
**The chime that rings with no wind.** On a still summer night, once a season, the chime rings by itself at the hour a regular died: whoever is at the bar is unsettled, and the next plate served is that regular's usual, whether ordered or not.
**Roasting at the brazier.** A diner warming at the brazier now and then asks to roast a skewer of fish over it themselves: a raw fish from the ring, a little silver, and a fine time had.
**The brazier draws strays.** On the coldest nights the burning brazier draws a stray animal or a lost traveller to the edge of the bar's light; fed, they may stay.
**The plate swapped.** A diner with a legendary plate beside one who wanted it and was refused may, if they are kind (a kind trait or a high opinion), push it across to them: both remember the evening, and the house gains for it.
**The last piece.** When only one of a dish is left and two diners want it, the host stages a game of rock-paper-scissors at the counter: the loser laughs and tips anyway.
**Off song.** Three plates of awful quality in one evening and the bar is "off song": the cook is ashamed, and the next morning the host finds a rival's mocking note pushed under the door.
**The song is heard.** A bar on song three nights in a week hears an actual song: a passing traveller sings at the door for a plate, and the diners that hour are charmed.
**Fingerprints on the glass.** Children and the curious leave smudges on the display case: it needs a wipe each day, or the plate in it counts a step lower for drawing diners.
**The plate that wins.** Two display cases by one bar, two cooks' plates: once a season the diners vote with their tips, and the winning cook's card gets a gold star drawn on it for good.
**The plate grows a legend.** A plate left in the case for a whole year without being changed is no longer stale but famous: diners come to see "the plate that never spoils", and it draws twice what it did when new.
**The showpiece is eaten.** A hungry diner who waits too long now and then breaks the case open and eats the plate on show: the glass is broken, the cook is outraged, and the diner leaves a huge tip out of shame.
**The kettle left on.** A host called away while the kettle is on (drafted, a raid, a mental break) leaves it whistling: after an hour it boils dry, the pot is ruined and a small fire may start behind the counter.
**The kettle's song.** A kettle of fine quality whistles a little tune of its own; a diner with a musical bent hums along and tips more.
**The dregs.** When the last of the sake is gone, a desperate regular asks for the dregs at the bottom of the empty bottles: the host may scrape together one cup, which the regular remembers fondly or with a headache.
**Sake from the sea.** A bottle of sake washed up on the shore (one in a while after a ship is wrecked nearby) is unlabelled and of unknown age: poured at the bar it is either sublime or vinegar.
**Runner's legs.** An apprentice who has run for fifty plates is fast on their feet for good (a small move speed lift while the bar is open), and says so proudly at closing.
**The runner trips.** A runner carrying a plate across a wet or dirty floor now and then trips: the plate is spilled (lost) and the diners laugh, which is worth a little to everyone but the runner.
**The bell rope.** A cook run off their feet three days in a week strings a bell rope from the stove to the bar: the bell rings by itself from the kitchen, and plates come up a little faster without the host leaving.
**The bell goes missing.** A cook who has been run off their feet too often hides the dinner bell one night; the host finds it in the morning in the fish tank.
**Tuned by ear.** A musician with Artistic 15 or more tunes so well that the shamisen plays a grade better than it is that evening, and a diner with a good ear says so in the review.
**The shamisen that tunes itself.** A legendary shamisen left by the bar overnight is found in tune every morning, though nobody touched it; the musician will not play it after dark.
**Strung with fish gut.** A shamisen restrung with a fish's gut (trimmings in reach instead of cloth) sounds strange and wet: diners are divided, half delighted and half appalled.
**The broken string as a keepsake.** A diner who heard the string snap asks to keep it; their faction later sends it back framed, a small piece of art to hang by the bar.
**A song of their own.** A regular for life who has asked for tunes ten times has one written for them: the musician plays it whenever they sit down, and they never leave before it ends.
**The heckler.** A drunk diner (two bottles or more) shouts for a tune the musician does not know; the musician improvises, and on a good Artistic roll the whole bar sings along.
**The first dance.** At a wedding with the musician playing and room on the floor, the couple get up and dance between plates: the guests clap, and every plate served while they dance is a quarter star better.
**The tune follows them home.** A couple married at the bar hum the wedding tune for a season after; on their anniversary they ask the musician for it, and tip as they did that night.
**Seen through the shutters.** A passer-by (any visitor still on the map) who sees the lamp turned down and voices inside tells their faction: the next visitors of that faction ask, with a wink, whether the bar is "open late tonight".
**The lamp left down.** If the host forgets to turn the lamp up after a lock-in (one morning in five), the bar opens dim: fewer diners in the first hour, until someone notices.
**What was said at the lock-in.** Now and then the regular lets slip a secret at the lock-in (a rival bar's weakness, where a rare fish runs, a raid being planned): the host, or the apprentice if they sat too, remembers it, and it appears as a line on the catch board.
**The apprentice drinks too much.** An apprentice at their first lock-in may not know their limit: one in three wakes with a hangover and burns the first dish of the next morning.
**Two pale faces.** If the host is also eating their hangover breakfast when the regular comes back for their stew, they sit together in silence: both are a little better for it, and the next lock-in comes sooner.
**Never again.** One regular in five swears, over the morning stew, never to be locked in again: they will not be for a season, and tell the bar so in their review.
**The pledge on the wall.** While the host is sworn off, a chalk tally of days appears by the door (a drawn overlay); regulars who see it tip a little for the host's resolve, and a rival who sees it laughs.
**The lock-in that wasn't.** A regular who is refused a lock-in while the host is sworn off sleeps in the bar's doorway instead and wakes stiff; they come back the next night just to complain, and tip anyway.
**The queue at the noren.** Diners who arrive while the counter is still being set out wait in a line by the door instead of wandering; the longer the line, the happier the host is to see it, and the first of them is the first through the door.
**Last through the door.** The last diner seated before closing gets the scraps of the good stuff: a free extra plate of whatever is left, and a memory of the bar winding down around them.
**The door remembers.** A diner who has been first through the door five times is a "morning regular": they turn up at opening hour, unasked, and wait outside for the curtain.
**Salt over the shoulder.** A host who drops a plate throws a pinch of sea salt over their left shoulder if any is in reach: the next plate they carry can't be dropped, and a superstitious diner who sees it tips a silver.
**The salt-pan wife.** Boiling sea salt a hundred times draws a quiet woman with a salt rake to the shore once a season; she trades coarse grey salt for fish scraps, and leaves a tiny salt figure of whoever cooked the most that season on the counter.
**The key on a string.** The key holder wears the bar's key round their neck: drawn as a small brass glint on the pawn, and a raider who downs them takes it, so the bar won't open until it's got back.
**Two keys.** A bar whose host and apprentice both hold keys has a spare cut at a smithy for 20 steel; the spare can be hung on the founding plaque, and a lost key is never a closed day again.
**The broom flies.** On a night the bar is shut and a strong wind blows, the broom by the door falls over with a clatter (a sound and a note); a colonist who passes stands it up again, and the bar's first diner next day says "someone's coming to visit" - and a visitor does, within three days.
**Sweeping out bad luck.** After a night with a one-star review, the apprentice sweeps the step towards the door before opening: the next day's first review can't be worse than three stars.
**Answering a note.** A note that names a dish can be answered: pin a plate of it under the closed sign on the next day off, and the writer comes for it, eats it on the step, and leaves silver and a drawing of a fish.
**The same hand.** One writer leaves notes on three days off running; on the fourth, they are the bar's first diner, nervous, and become a regular on the spot.
**The slate lies.** If the host is away more than an hour behind the back-in-five slate, a diner chalks "LIAR" under the clock; the slate keeps the word until it is wiped at closing, and regulars find it funny (a quarter star) while strangers do not.
**Somebody minds the bar.** A cat left alone with the back-in-five slate sits on the counter in the host's place: waiting diners pet it, and nobody walks out while it sits there.
**It comes back.** A week after the one that got away, a fish of that very kind turns up on the bar's own line, enormous, with a hook still in its lip: whoever lands it gets a memory, and the host stops telling the story for good.
**Rival anglers.** A regular who hears the story of the one that got away three times goes out after it themselves, and comes back a day later claiming they caught it: they tip in fish for a week.
**Rods on the wall.** Two fishing rods hung within six cells of the bar (a cheap wooden furniture piece) mean the outing's catch is one fish bigger, and the rods are drawn missing from their pegs while the staff are out.
**Something on the line.** One outing in ten, while they stand at the water, the apprentice hooks something that pulls them in: a splash, a wet memory, and whatever the sea gave up (a bottle, an old boot, a lump of ambergris) on the shore.
**Double yolk.** One egg in twenty cracked over porridge has two yolks: the diner calls it luck, tips a silver, and the host's next egg breakfast that day is free of charge to whoever asks.
**The hen by the counter.** A chicken penned within six cells of the bar lays straight into the bar's reach; on mornings it has laid, the porridge is "today's egg" and half a star better again.
**Get-well plate.** Regulars who hear a colonist is laid up leave a small coin or a folded paper crane on the counter for them; the host delivers the lot with the morning bowl, and the patient's memory is doubled.
**The doctor's discount.** A doctor who treats a colonist who was brought the invalid's bowl that day eats at the bar for half price that evening, and the bar's reputation ticks up with the clinic's.
**A note in the lunch box.** One packed lunch in five has a note from the host tucked in it; the traveller who eats it on the road gets a memory of home, and a homesick or lonely traveller is cheered twice over.
**The empty boxes come home.** A caravan that returns brings its empty lunch boxes back to the bar: stacked by the counter, they count as a decoration for a week ("well travelled"), and a regular asks where they've been.
**Tales from the road.** A returning caravan colonist who was welcomed back sits on at the bar for an hour telling stories: diners seated in that hour tip a tenth more, and one of them asks to join the next caravan.
**The road dish.** A caravan that visited a settlement brings home a taste of it: the bar's next fish of the day is cooked "in the style of" that faction's name for a week, and the critic is either charmed or appalled.
**The bones on the board.** After a whole-fish night, the fish's cleaned skeleton is hung on the catch board for a day (a drawn overlay): diners who see it order that fish first, and the cat stares at it until it is taken down.
**One more of everything.** A night when every diner ordered a different dish earns the opposite: the host announces "the whole menu, once", reputation +1, and the cook who made the most of them gets a memory of a frantic, perfect night.
**The cook gets it wrong.** A cook with Social below 4 who comes out to name the cuts mixes them up: the diner laughs (no tip bonus) but a gourmet among the diners corrects them, and the cook learns Cooking from the shame of it.
**Cheek and collar.** A diner who has heard the cook explain three flights asks for "the cheek" by name: the bar's next fish flight is served with the cheek set aside for them, a half star more and a story.
**Tea leaves read.** A diner who has had the three-tea pairing turns the last cup over and reads the leaves: a random small fortune in the review, and one in ten fortunes comes true within the week (a visitor, a fish, a rain).
**The fourth cup.** With a fourth tea in reach (Brewing Expanded's, or a hot ginger infusion), the flight's tea pairing gets a fourth cup "for the road": the diner takes it with them and remembers the bar on their next caravan stop.
**The sake hand's cup.** A sake hand keeps their own cup behind the bar; at closing on a night they poured five pairings, they drink one from it with the host (a small shared memory), and the cup is drawn on the counter for the rest of the night.
**Blind tasting.** Once a season a regular challenges the sake hand to name three sakes blind: Social decides; a win is a gold-card regular for life and a story, a loss is a round on the house.
**The last ladle.** When a shared hotpot goes round and comes back with one ladle left, the host offers it to the quietest diner at the bar: a shy or lonely diner who takes it becomes a regular on the spot.
**Strangers' pot.** A hotpot that is shared between diners of two different factions makes the factions' goodwill tick up by one, and the bar's ledger records it as "a pot between peoples".
**Pips in the plate.** One squeeze in twelve lands a pip on the plate: a fussy diner (a noble, the critic) knocks a quarter star off, but a child or a regular plants it by the door, and a citron sapling comes up there next spring.
**Citron hands.** A host who has squeezed fifty citrons smells of it for good: their diners' patience is a little longer ("it smells like summer at the counter") and the cat won't sit on their lap.
**Wake for the season.** On the night the season turns, the bar holds a small wake for the outgoing style: the last plate of it is set on the counter uneaten with a candle, and every diner who sees it is a little sentimental (patience up), until the host eats it at closing.
**First of the season.** The first plate of the new season's style the next morning is rung in with the bell: whoever eats it gets a memory "first of the summer's raw fish", and a regular who misses it sulks for a day.
**Four seasons, four plates.** A regular who has kept four seasonal dates in a row is given a "four seasons" card: their next visit is a four-plate menu, one of each style, and they never pay for the fourth.
**The season's toast.** Seasonal regulars who arrive together on the same first day raise a cup to the season at the counter: everyone seated drinks, sake runs down by one bottle, and every review that hour mentions the toast.
**Chalk dust.** A host who has rubbed out the sign's price ten times has chalk on their sleeves for good: drawn as a faint white smudge, and diners who notice ask what's good today (the apprentice's dish gets ordered more).
**The sold-out queue.** A walk-in who came for a sold-out dish of the house can wait for it: they sit on with a cup of tea (free) until a plate comes out of the kitchen, and if it does within two hours they forgive everything and tip double.
**The rival undercuts back.** Three days into a price war the rival answers: its standing stops falling and one of its regulars' reviews at the colony's bar says "it's cheaper at ...", until the colony's price comes back up or the rival's falls below half.
**Loss leader.** A dish chalked below its worth draws a crowd: on price-war days, one visitor party in three is bigger by one, and they order the cheap dish first and the dear one second.
**Arrow on the sign.** A gate sign draws a small chalk arrow pointing toward its bar; visitors who pass it walk to the bar first, before wandering, and are seated a little sooner.
**Defaced.** A raid that passes the gate sign may scrawl on it: until a colonist cleans it (a job), it draws custom away instead (-4%), and the next rival diner smirks about it in their review.
**The wrong fish.** An artist of Artistic 8-10 who repaints the sign has a one-in-six chance to paint the wrong fish: diners who come for it find a mackerel where the sign said tuna, and a few of them laugh so hard they tip anyway (+1 tip each, -0.1 star).
**Sign-painter's rivalry.** If another faction's bar (the rival) is known to the colony, a repainted sign makes the rival repaint theirs within three days; the message reports their lettering is worse, and the colony's draw gets a further 1% for the season out of spite.
**Polishing the studs.** The year plates tarnish: once a season someone must polish them (a short job by the plaque). Unpolished, they draw dull green, and an institution with tarnished plates loses its floor until they shine again.
**The time capsule.** On the tenth year plate the host buries a box under the bar with the menu of the first night in it; on the twentieth (or if the bar is ever destroyed) it is dug up and read aloud, and everyone in the room gains a memory of the old days.
**The founder's stool.** The stool the founder sat on to eat their own first staff meal is remembered: nobody else sits on it on the anniversary, and a guest who does (a stranger who did not know) is shushed and stands, a little ashamed (-0.25 star, and a funny note).
**Ghost of the founder.** If the founder is dead, on the anniversary there is a one-in-four chance that at the stroke of midnight the bar serves one plate to no one: a dish is taken from the ring, set at the empty end of the counter, and in the morning it is gone. The host is unsettled; the bar's name grows a little stranger (+1 reputation).
**Wind in the noren.** On a windy day (the weather's wind speed) a hung noren flaps: it draws swaying, and one diner in ten pauses under it with their eyes closed, enjoying the breeze, and comes to the counter a little happier (+0.1 star, "the curtain in the wind").
**The noren thief.** A noren left hung overnight (the host forgot to take it in) may be stolen by a passing trader or a raccoon-like wild animal; it turns up weeks later hanging over another faction's settlement gate, and the colony can ask for it back with a gift.
**The pot that remembers.** A stock pot (the cauldron of the kitchen) that has once simmered breathed stock keeps a trace of it in the iron: one stew in twenty made from its stock ever after is faintly "breathed" again, unbidden, and a cook who notices it sniffs the pot and stares out to sea.
**Soup for the sea.** On the day the whale passes, the host can carry a bowl of the bar's best stew to the shore and pour it in (a gizmo): the colony loses the bowl, and the whale, if it rises within the day, rises a little further out than it would have.
**Crooked curtain.** A curtain hung late in a hurry hangs crooked (drawn tilted): it still counts, but a guest with the Tidy or perfectionist streak straightens it on the way in and is in a better mood for it; the host is a little embarrassed.
**The curtain as a clock.** Regulars on the map who see the curtain go up (within sight of the noren) set off for the bar at once: a late hang brings the regulars in a rush, a small wave of three at once.
**Crest collector.** A regular who has eaten under three different house colours at the colony's bars (it keeps count) asks, on their next visit, for a plate "under the crest I have not seen": if the bar wears a colour new to them they tip double; the hall of fame calls them a connoisseur of colours.
**Colour clash.** Two of the colony's bars wearing the same house colour within forty cells of each other confuse the walk-ins: one in ten sits at the wrong one, grumbles about the walk (-0.25 star), and the inspect pane of both suggests a different colour.
**Laundry day.** Livery gets dirty: after a busy night (twenty plates) the apron draws stained, and a diner who notices a stained apron on a critic's night costs the bar a quarter star, until the host washes it (a short job at a washing spot or any water) the next morning.
**The apron passed down.** When an apprentice graduates, the host ties their own apron on them at the counter: a strong good memory for both, and the graduate's future bar starts with the old bar's colour by default.
**Bought something after all.** One browsing ticket holder in five does buy something from the trader (a trinket, silver changing hands between the two factions) and turns up to the bar wearing it: the review calls them "showing off a new hat" and they tip a little less, having spent it.
**The trader's lunch.** A trader whose wares were browsed by three ticket holders in a day comes to the bar themselves before leaving: they jump the queue (the host lets them, trade is trade) and pay in goods instead of silver, a random item worth the plate.
**Found ticket.** A lost ticket is dropped where the diner walked off: a scrap on the floor. A colonist who cleans it up reads the number aloud for nothing; but a child of the colony who finds it keeps it, and on the next busy night uses it to sit down ahead of the queue, to everyone's outrage and amusement.
**The ticket that came back.** A diner who lost their ticket returns a day later, sheepish, holding it out: the host seats them first that day out of pity, and their review, whatever the plate, ends "and they remembered me".
**Chalk thief.** A rival's diner (the rival's man in the colony) who passes a sign with a streak on it rubs the number out one night in five: the streak goes on, but the sign reads "sold out ? days running" until the host chalks it again the next morning (a short job), and draws nothing extra that day.
**Streak ends badly.** The first day after a streak of five or more ends with stock left over, the sign's chalk is wiped clean by the host with a sigh, and the leftover dishes are given to the colony at supper "from the streak that ended": a small good memory for everyone who eats one.
**The magnate's whim.** At the private sitting the magnate sends one plate back for no reason at all; serving them the same dish again, untouched, from the ring (the host plays along) earns a laugh and a silver bar's tip; serving a different one earns a frown.
**Gatecrasher.** A colonist who walks into the bar's room during the magnate's private sitting may be invited to sit by the magnate's party (one in three): a strong good memory of an evening above their station, and they come back talking about it for days.
**The promise broken twice.** A promised diner who is let down (given something else) tells the town: the next day's limited run sells a plate fewer before word gets round, and the board says "one fewer, for the promise".
**Bidding war.** If two promised diners are owed the same first plate (two bars, or two days running), they arrive together and bid for it at the counter: the winner pays triple, the loser storms out and becomes a regular of the rival.
**Chalk drawing.** A host with Artistic 6 or more draws the fish of the day on the sign instead of writing it: the line is replaced by a tiny chalk fish drawn over the board, and walk-ins come a little faster for it (+2%), but a drawing of a legendary fish is so good that someone steals the board's slate.
**Yesterday's chalk.** If the fish of the day changes while yesterday's is still chalked (the host did not come to the bar that morning), the sign reads yesterday's fish; a diner who comes for it and finds the other is put out (-0.25 star) and the review says "the sign was a day behind".
**Seat for the drowned.** A bar that has lost a colonist to the sea (drowned, or taken by the whale) keeps their usual dish chalked on a little card at the end of the counter; once a year on that day a plate of it is set down and the room falls quiet for a moment (every diner present gets a small solemn memory).
**The empty stool's draw.** Walk-ins who see a stool kept empty at a busy bar are curious: one in five asks who it is for, hears about the whale, and tips a little more for the story.
**Day-old discount board.** Leftover limited plates are chalked on the sign as "yesterday's, half price" and draw the bar's paupers: one pauper in three who would not have come sits down for one, grateful (+0.25 star).
**The cook's shame.** A cook whose limited dish is left over three days running is quietly embarrassed (a small bad memory) and cooks one fewer the next day without being told; a run that sells out the day after lifts it.
**The order spiked.** The order sheet is a real slip of paper speared on a spike by the counter (drawn on the bar at dawn); a cook who finishes the whole sheet before opening tears it off with a flourish and gets a small good memory ("cleared the sheet").
**Short order.** If the bar opens with the sheet not all ready, the first diner who wants a missing dish waits while it is called through to the kitchen: their wait counts double, but a cook who brings it out within the hour gets the diner's tip directly.
**Expedition order.** From the nearest-water line the board offers "Send for it": a caravan of two with a rod sets out to that tile and comes back with a crate of the fish on ice, days later; the bar's next sitting of it is "brought from N tiles away" and pays a third more.
**Message in a bottle.** One morning in thirty a bottle washes up with a note from a settlement whose waters hold a fish the colony wants: they will trade a crate of it for a dish of the house, delivered by the next caravan.
**First to the board.** The colonist who ticks off the fish of the day three days in a week earns a nickname on the board ("the Net", "Old Hook"), shown beside their name in the ticked-off line, and a small good memory when it is given.
**Wrong fish, proudly.** A colonist who lands a fish no one wanted but that is rare walks it to the board anyway: it is pinned up under the dive list as "not asked for, but look at it", and the bar's next diner of that fish hears the story.
**The cook's reply.** A cook given the note who is in a bad mood shouts back (a mote, "Again?!") and their next dish is a grade worse; one in a good mood shouts "On it!" and the dish is ready a little faster.
**Bell to the kitchen.** A small hand bell built by the board rings when the cook alert fires: every cook within earshot (twenty cells) stops idling and the first to the stove gets the bill, and the bell's ring is heard even by sleeping cooks, who grumble.
**Missed it.** A told line still on the list after a whole day costs the bar a quarter point and writes, in the bar's ledger, "the kitchen did not answer the board"; three in a week and the host sulks (a small bad memory).
**Kitchen record.** The board keeps the fastest answer to a told line (in hours) with the cook's name; beating it gets a note ("a new kitchen record!") and a small good memory, and the record is read on the board.
**Hot hands.** A plate carried up by the host instead of the apprentice is noticed by the next diner served from it ("the host brought it up themselves"), a small lift to the review; the apprentice, sent too often, starts grumbling that they are a porter now.
**Dropped on the stairs.** A carrier with poor Manipulation sometimes drops a plate on the way up (a 5% chance per plate, more on stairs and rough floor): it is ruined, the stain stays, and the next prep list orders it again with a dry note ("mind the step").
**The banquet countdown.** From booking to the hour, the board reads a countdown under the banquet line ("2 days 5 hours; 7 of 12 plates ready"), and when it is short with under six hours left the line turns red and the cook alert rings again.
**Tasting plate.** The night before a banquet, the cook sets aside one plate of each course for the host to taste; a host with a good palate (Cooking 10+) may send one back to be cooked again, raising that course's quality floor for the banquet.
**The slip pinned up.** A spent dive slip is pinned to the board with the diver's name and the fish, and the board keeps the last five; the board's reading lists them as "slips brought home".
**Slip with a bonus.** A booked banquet's magnate, hearing the fish they asked for came up on a slip, tips the diver directly (a few silver in their pack) and asks for them by name at the banquet.
**Mended at the bar.** The host, on a slow afternoon, can sit at the counter and mend a whale-torn net themselves: the bar stays open, the diners watch, and the mended net carries the bar's crest on its float.
**The net's name.** A whale-mended net is named on its first haul by the colonist who hauls it ("Old Bite", "Second Chance"), and the catch board reads the best haul each named net has brought in.
**The ship's own slip.** A ship that sets sail with a slip holder aboard carries the slip on its caravan: on reaching a sea tile where the wanted fish swims, its nets are set for it, and a letter says "the slip's fish is in these waters".
**The captain's grumble.** A colonist ordered aboard by the slip who is the ship's usual pilot grumbles if the fish is more than ten days' sail away ("all that for a fish?"), and smiles if it is under two.
**Standing ovation.** If every seat is full and every one of them claps, the diners stand: the bar's reputation rises a point, the cook's bow memory becomes "a standing ovation" (+10), and the night is written in the hall of fame.
**The heckler.** A diner who gave one star that day, still seated at a bow, boos instead (a mote): the cook's memory is soured a step, and a hot-tempered cook may walk over and have words.
**A note through the hatch.** A shy cook who is praised three times in a week sends a folded note out instead of a bow: the diner it reaches gets a warmer memory than a bow would give, and keeps the note (a small item) as a keepsake.
**Coaxed out.** A host with high Social can coax a shy cook out once a season (a 25% chance at each refusal): the bow is clumsy, the room claps all the harder, and the cook's memory is the strongest the bow can give.
**The portrait's eyes.** A cook whose portrait hangs by the bar, cooking within sight of it, works a little more carefully (a small quality nudge); a cook who has never been painted and works beside it gets a small envious memory.
**Portrait defaced.** A rival's plant who sits near a portrait may draw a moustache on it: the portrait's beauty drops until a crafter cleans it, and the painted cook, when they see it, is furious.
**Rematch.** A runner-up who wins the next quadrum outright gets a gloating memory and the old winner a sour one; the sign's chalk reads "and this time it was not close".
**Kitchen silence.** While a runner-up and the cook of the month are in the same kitchen, neither chats with the other (no social interactions between them at the stove), and anyone else cooking there feels the chill (a small bad memory).
**Betting on the cook-off.** Diners who come during a cook-off may put a few silver on one cook (a mote, "my money's on X"); the bar holds the pot, and when it is settled, those who backed the winner leave a happier review the next time they come.
**The neutral palate.** A critic who happens to come during a cook-off is asked to judge one plate of each: their two reviews count double, and the loser may blame "the critic's tongue" in a sulky mote.
**Polishing the ladle.** The ladle's holder now and then stops to polish it (a short joy job by it); a ladle left unpolished for a quadrum tarnishes (less beauty), and the rival may point that out.
**Soup from the ladle.** Once a season the holder may serve a bowl of broth with the trophy ladle itself: the diner who gets it tells everyone, and the bar's reputation rises a point.
**The trick returned.** A pupil whose trick-dish reaches the scroll may, the next time both are at a loose end, show the teacher a trick of their own back: a smaller lesson, but the two of them become friends (a lasting opinion bonus).
**Trade secret.** A cook with the Greedy trait who is shown a trick keeps it to themselves: the scroll line reads "cooked by X" with no credit, and the teacher, finding out, holds a grudge.
**A dish of two hands.** During kitchen talk, a named dish cooked by one while the other is in the room is named for both ("X and Y's eel") and goes on the scroll with both names, the only kind that can.
**The truce breaks.** If one of the two wins a cook-off against the other during the truce, it ends at once, with a sour memory for the loser ("I thought we were past this").
**Moths to the lamp.** Pale moths gather at a whale-oil lamp on warm nights (a drawn flutter of motes); a diner who sits under them for a whole meal leaves with a moth on their shoulder, and the next diner asks if that is part of the service.
**The lamp gutters.** In its last two days the whale-oil flame gutters and flickers green to amber; a host who notices refills it at once if a jar is in the colony, or sulks a little if none is left.
**A second seal.** The scroll's tenth signature earns a second seal beside the first (a gold one), and with both the scroll is worth five more beauty and is named "the sealed scroll" in its label.
**Gold leaf.** A crafter with the scroll in reach may gild a name by hand (a job, a little gold): a gilded name in the reading is gold like the critic's, and the cook who made it, reading it, is quietly delighted.
**Counter-signed.** A name signed once may be counter-signed by the other kind (a critic beside a magnate, or the other way round): "counter-signed" names are worth three points, and the cook who made it is told by letter.
**The forged signature.** A rival's plant, seated at the bar, may sign the scroll falsely as "the critic" (a one-in-ten chance at five stars): it reads in gold like the real thing until the real critic's next visit, when it is struck through and the bar loses a point.
**Sold out of a legend.** A diner who asks for a name off the scroll that is not in the stock is disappointed (a mote, "no ... today?"), and asks for it to be put by; the next plate of that name cooked goes on the order sheet with their name on it.
**The scroll's price.** A plate asked for by name off the scroll sells a fifth dearer, and the diner does not mind: "you pay for the story".
**Read aloud.** A queuer with a high Social skill reads the scroll aloud: everyone else within earshot in the queue waits as if they had read it too, and the host, if the names are their own dishes, blushes (a small good memory).
**Arguments over the scroll.** Two queuers reading the scroll together may argue about which name is best (a social fight one time in thirty); the bar's host has to step in, and the loser leaves the queue.
**The staff's verdict.** A released named plate eaten at home is not wholly lost: the colonist who eats it gives it a home review ("too good for us"), written under the name in grey on the scroll, and it counts half as lost.
**Midnight feast.** If three or more named plates are released at one closing, the staff hold a midnight feast at the bar (a short gathering after hours): a shared good memory, and the host is tired in the morning.
**The glass dome.** A masterwork kept for the bar sits under a little glass dome on the counter (drawn over it): diners who see it ask about it, and the plate under the dome spoils at half speed.
**Temptation.** A hungry colonist with low self-control (the Gourmand trait) who walks past a reserved masterwork may snatch it anyway (a one-in-ten chance when starving): the host is furious, the gourmand is delighted.
**Last call for a legend.** When the past-its-best alert names a dish in a bar's stock during opening hours, the host calls it out ("last plates of ...!"): the next walk-in who hears it orders it whatever their taste, and pays a tenth less.
**Fading on the menu.** The menu board chalks a fading named plate in a smaller hand with "today only", and a diner who orders it leaves a review line about "catching it just in time".
**The host's tasting notes.** A host who eats a straggler writes a line about it in the ledger ("still good at the end, the rice gone hard"), and the cook who made it reads it and learns a little.
**Fought over.** If two staff are at the bar when a straggler is let go, they may play a quick game for it (a coin toss mote): the winner eats it, the loser is a little put out.
**The wish.** Blowing out the candle, the guest makes a wish: a word over their head, and a day or so later something
    small comes true at the bar (the fish they love turns up in the catch, a friend visits, the rain stops).
**The candle stub.** The blown-out candle is kept: a stub on the shelf behind the bar, one per birthday, and a
    regular who sees their own stub there when they sit down smiles about it.
~~**A pearl in the soup.**~~ Done in round 1476. Now and then a diner served the house dish finds a sea pearl in it: a cry over their
    head, they keep it, and their review is a full star better; their tab is not touched.
**Fish from away on the menu.** A dish made from a fish that does not swim in these waters is chalked up as
    "from away": diners who have never seen it pay half again and talk about it, but a regular who likes the
    usual eyes it with suspicion.
**The candle's colour.** Candles take the colour of what they were made from (tallow cream, paraffin white, or dyed
    with a pinch of a flower); a regular has a favourite colour, and lit in it the birthday counts for a quarter-star more.
**Two candles for an old regular.** A regular of more than two years' standing gets a candle for each year at the bar
    on their birthday: the counter glows, the stock is used up faster, and the tip doubles again.
**The card on the mantel.** A regular who answered a fine card keeps it: when they visit, now and then a note says
    they took it out to show someone at the counter, and that someone orders what the card's plate was.
**Cards for everyone.** On the bar's anniversary the host can write a card to every regular at once (a gizmo, a
    day's work at a table, ten silver each): those who come that week tip a little more and bring a friend.
**The candle that will not go out.** One birthday in twenty the candle is a trick one: the guest blows and it
    lights again, three times, the whole counter laughing harder each time, and every review there that night is better.
**Somebody else's birthday too.** If two diners at the counter share the day of the year as their birthday (any two,
    not only regulars), the host notices: one candle between them, and they leave as friends.
**The first diner's stool.** Once the first diner has come back twice, the stool they sat at on the first night is
    marked with a small brass tag: anyone who sits there reads it, and the first diner always gets it if free.
**The last plate.** The bar also remembers the last plate it served before a long closing (a raid, a move, a season
    shut): when it opens again, the diner who had that plate is invited back to have the first.
**Chalk it yourself.** The host can be told to chalk a line of their own on the sign (a short text box on the bar):
    diners read it as they pass, and a line with a fish's name in it sells that fish a little more that day.
**The sign remembers.** Every anniversary leaves a tally scratch on the signboard's edge; a sign with five or more
    is worth a little beauty and newcomers trust the bar sooner (they come a little earlier in the evening).
**The mark plate on the wall.** The plate the mark diner ate from is not washed but framed: a wall piece naming the
    diner and the number, worth a little beauty, and the diner smiles at it whenever they sit within sight of it.
**Counting down.** From ten plates short of a mark the host chalks the count on the sign ("7 to the 500th"), and
    diners hurry in: visitors on the map come to the bar sooner while the countdown is up.
**Initials in the wood.** A regular of a year's standing may carve their initials into the counter (once each): small
    marks along the host's edge, and a regular who sits beside their own initials tips a little more.
**Sanding it down.** A bar can be refinished (a gizmo, steel and a day's work): the notches and initials are gone,
    the bar is more beautiful, and the regulars who carved there are a little put out.
**The empties.** Finished kept bottles are not thrown out but lined up on a high shelf behind the bar: each is a
    little beauty, and a regular who sees ten of their own empties there is proud of it (a good memory).
**A bottle for a friend.** A regular may buy a bottle in another regular's name: it appears on the shelf with the
    friend's tag, and the friend, next time they come, is told who left it and likes them the better for it.
**The dust read aloud.** A host with spare time wipes the dust off a bottle themselves (a job at the shelf): it buys
    the keeper a week more, and the host, reading the name tag, sends a kind word that brings them sooner.
**Bottles of the dead.** A keeper who dies leaves their bottle on the shelf, tied with a black ribbon: it is never
    poured, it is worth more beauty, and on the day they died the regulars at the counter raise a cup to it.
**Brave enough.** A diner who ordered the house dish "to be brave" and liked it (four stars or more) asks for it by
    name next time, and a timid diner (a pauper, or one with a nervous trait) who did so takes a good memory home.
**Show and tell.** A child of the colony who sees a whale relic behind the bar spends their next free hour staring at
    it and learns a little Intellectual, and asks the host where it came from (a note).
